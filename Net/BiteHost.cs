using CharmTooth.Domain;
using Photon.Pun;
using Pockets.Api;
using UnityEngine;

namespace CharmTooth.Net
{
	/// <summary>
	/// Host side of Hearty Bite, and the identification of a valuable or monster across machines. Self-contained so the Gold Tooth mod can mirror it.
	/// Only the host may change a valuable's value, so the owner sends the valuable's key and the health it healed, and the host checks the
	/// bite is legitimate (the sender carries the Tooth, the valuable is not pocketed, the sender is holding it) before taking the value away.
	/// </summary>
	internal static class BiteHost
	{
		/// <summary>Damage a bite deals to a monster it eats: far more than any monster has, so its damage resistance cannot save it.</summary>
		private const int KillDamage = 1000000;

		/// <summary>Opaque key of a valuable: the Photon view id in multiplayer, the Unity instance id alone (where every view id is 0).</summary>
		internal static int KeyOf(PhysGrabObject grabObject)
		{
			return SemiFunc.IsMultiplayer() ? grabObject.photonView.ViewID : grabObject.gameObject.GetInstanceID();
		}

		/// <summary>
		/// Finds the valuable behind a key without holding any game object statically. In multiplayer the key is a Photon view id.
		/// Alone it is an instance id, and the only valuable the request may concern is the one the sender is holding, so that one is compared.
		/// </summary>
		private static PhysGrabObject? Resolve(PlayerAvatar sender, int key)
		{
			if (SemiFunc.IsMultiplayer())
			{
				PhotonView view = PhotonView.Find(key);
				return view != null ? view.GetComponent<PhysGrabObject>() : null;
			}

			PhysGrabber? holder = sender.physGrabber;
			PhysGrabObject? held = holder != null && holder.grabbed ? holder.grabbedPhysGrabObject : null;
			return held != null && held.gameObject.GetInstanceID() == key ? held : null;
		}

		/// <summary>Runs on the host (or alone). Validates the request and takes the eaten value away from the valuable.</summary>
		internal static void HandleEat(ToothCharm charm, PlayerAvatar sender, object[] args)
		{
			if (args.Length < 2 || args[0] is not int key || args[1] is not int healed)
			{
				charm.LogDebug("Host: eat request without a valuable key and a heal amount, ignored");
				return;
			}

			PhysGrabObject? grabObject = Resolve(sender, key);
			if (grabObject == null)
			{
				charm.LogDebug($"Host: eat request for key {key} ignored, the valuable was not found");
				return;
			}

			ValuableObject? valuable = grabObject.GetComponent<ValuableObject>();
			EnemyBombThrowerHead? head = valuable == null ? BombHeads.EdibleHead(grabObject) : null;
			EnemyHealth? monster = valuable == null && head == null ? SmallMonsters.HealthOf(grabObject) : null;
			if (valuable == null && head == null && monster == null)
			{
				charm.LogDebug($"Host: eat request ignored, {grabObject.name} is neither a valuable, a bomb head nor a small monster");
				return;
			}

			if (grabObject.dead || (valuable != null && PocketsApi.IsPocketed(valuable)))
			{
				charm.LogDebug($"Host: eat request ignored, {grabObject.name} is already gone or pocketed");
				return;
			}

			PhysGrabber? grabber = sender.physGrabber;
			if (grabber == null || !grabObject.playerGrabbing.Contains(grabber))
			{
				charm.LogDebug($"Host: eat request ignored, the sender is not holding {grabObject.name}");
				return;
			}

			if (head != null)
			{
				// The sender lets go first (the vanilla way for the host to make a player release), then the head is switched off
				// before it can explode; the thrower grows a new one later. The owner heals itself with a fixed amount.
				grabber.OverrideGrabRelease(-1);
				head.UpdateState(EnemyBombThrowerHead.State.Disabled);
				charm.LogDebug($"Host: {grabObject.name} (key {key}) eaten, its explosion is cancelled");
				return;
			}

			if (monster != null)
			{
				EatMonster(charm, sender, grabObject, monster);
				return;
			}

			PhysGrabObjectImpactDetector? detector = grabObject.impactDetector;
			float eaten = HealMath.ValueEaten(Mathf.Clamp(healed, 0, HealMath.MaxHeal), charm.HealPerHundredDollars.Value, valuable!.dollarValueCurrent);
			if (detector == null || eaten <= 0f)
			{
				charm.LogDebug($"Host: eat request ignored, nothing to take from {grabObject.name}");
				return;
			}

			charm.LogDebug($"Host: {grabObject.name} (key {key}) loses {eaten:0} of {valuable.dollarValueCurrent:0}");

			// The game's own break routine: the value drops on every machine, the floating loss number shows,
			// and under 15% of its original value the valuable is destroyed.
			detector.Break(eaten, grabObject.transform.position, detector.breakLevelLight, true);
		}

		/// <summary>
		/// Eats a small monster whole: it is killed with the game's own damage routine and the sender is healed with the health it had.
		/// Only the host knows a monster's current health, so the host heals the sender (<c>HealOther</c> reaches the owner's machine).
		/// </summary>
		private static void EatMonster(ToothCharm charm, PlayerAvatar sender, PhysGrabObject grabObject, EnemyHealth monster)
		{
			int health = Mathf.Clamp(monster.healthCurrent, 0, HealMath.MaxHeal);
			if (health <= 0 || sender.playerHealth == null)
			{
				charm.LogDebug($"Host: eat request ignored, {grabObject.name} has no health to give");
				return;
			}

			monster.Hurt(KillDamage, Vector3.zero);
			if (monster.healthCurrent > 0)
			{
				charm.LogDebug($"Host: {grabObject.name} resisted and was not eaten");
				return;
			}

			charm.LogDebug($"Host: {grabObject.name} eaten whole, healing the sender {health}");
			sender.playerHealth.HealOther(health, true);
		}
	}
}
