using CharmTooth.Domain;
using CharmTooth.Net;
using UnityEngine;

namespace CharmTooth
{
	/// <summary>
	/// Hearty Bite, owner side: while the Tooth is pocketed, pressing E (the game's Interact key) with a valuable in hand
	/// eats it. The bite heals the owner (health is owner-only) and asks the host to take the eaten value from the valuable
	/// (<see cref="BiteHost"/>). The Tooth wears by <c>WearPercent</c> per bite.
	/// </summary>
	internal sealed class HeartyBite : MonoBehaviour
	{
		/// <summary>How long a valuable stays on the "just bitten" list: its new value takes a moment to arrive, and a second press before then would heal from the old value.</summary>
		private const float EatenMemorySeconds = 0.5f;

		internal ToothCharm Charm { get; set; } = null!;

		private void Update()
		{
			if (Charm == null || !Charm.IsActive || !SemiFunc.InputDown(InputKey.Interact))
			{
				return;
			}

			TryEat();
		}

		private void TryEat()
		{
			PlayerController? controller = PlayerController.instance;
			PhysGrabber? grabber = PhysGrabber.instance;
			PlayerAvatar? avatar = PlayerAvatar.instance;
			if (controller == null || grabber == null || avatar == null || avatar.playerHealth == null)
			{
				return;
			}

			bool debug = Charm.DebugMode;
			if (controller.InputDisableTimer > 0f || avatar.isDisabled)
			{
				if (debug) Charm.LogDebug("Hearty Bite: E ignored, input is disabled or the player is dead");
				return;
			}

			PhysGrabObject? held = grabber.grabbed ? grabber.grabbedPhysGrabObject : null;
			if (held == null)
			{
				return;
			}

			ValuableObject? valuable = held.GetComponent<ValuableObject>();
			if (valuable == null)
			{
				if (debug) Charm.LogDebug($"Hearty Bite: E pressed holding {held.name}, which is not a valuable");
				return;
			}

			int key = BiteHost.KeyOf(held);
			Charm.Recent.Prune(Time.time);
			if (Charm.Recent.Contains(key, Time.time))
			{
				if (debug) Charm.LogDebug($"Hearty Bite: {held.name} (key {key}) was just bitten, wait for its value to update");
				return;
			}

			PlayerHealth health = avatar.playerHealth;
			int amount = HealMath.HealAmount(valuable.dollarValueCurrent, Charm.HealPerHundredDollars.Value, health.maxHealth - health.health);
			if (amount <= 0)
			{
				if (debug) Charm.LogDebug($"Hearty Bite: nothing to heal with {held.name} worth {valuable.dollarValueCurrent:0} (health {health.health}/{health.maxHealth}), the valuable is kept");
				return;
			}

			if (!Charm.IsReady)
			{
				if (debug) Charm.LogDebug("Hearty Bite: the Tooth is not ready");
				return;
			}

			Charm.Recent.TryAdd(key, Time.time, EatenMemorySeconds);
			if (debug) Charm.LogDebug($"Hearty Bite: eating {held.name} (key {key}, value {valuable.dollarValueCurrent:0}), healing {amount} ({health.health}/{health.maxHealth})");

			// Order matters: the request goes out while the Tooth is still active; the wear that follows may break it.
			Charm.SendToHost(ToothCharm.EatAction, key, amount);
			Charm.TryUse();
			health.Heal(amount, true);
		}
	}
}
