using CharmCore.Api;
using CharmTooth.Domain;
using CharmTooth.Net;

namespace CharmTooth
{
	/// <summary>Hearty Bite: press E on a held valuable to eat it and heal.</summary>
	internal sealed class ToothCharm : Charm
	{
		internal const string PrefabName = "Valuable Museum Tooth";

		/// <summary>Name of the request the owner sends to the host when a bite happens.</summary>
		internal const string EatAction = "eat";

		internal ToothCharm()
			: base("Tooth", "Tooth - Hearty Bite", defaultWearPercent: 20f, defaultCooldownSeconds: null, PrefabName)
		{
			HealPerHundredDollars = AddSetting("HealPerHundredDollars", 20f, 0f, 100f, "Health points one bite heals for every $100 of the valuable's current value (rounded to the nearest point, at least 1). The valuable loses the same amount of value, so a bite only takes what it heals. 0 means eating heals nothing.");
		}

		public override string? Description => HeartyBiteText.Describe(HealPerHundredDollars.Value);

		/// <summary>Health points per $100 of the valuable's value (0 to 100).</summary>
		internal CharmSetting HealPerHundredDollars { get; }

		/// <summary>Valuables the local player has just eaten (short-lived), so a second E press cannot heal twice.</summary>
		internal RecentKeys Recent { get; } = new RecentKeys();

		protected override void OnDeactivated()
		{
			Recent.Clear();
		}

		protected override void OnLevelEnded()
		{
			Recent.Clear();
		}

		protected override void OnHostRequest(PlayerAvatar sender, string action, object[] args)
		{
			if (action == EatAction)
			{
				BiteHost.HandleEat(this, sender, args);
			}
			else
			{
				LogDebug($"Host: ignored unknown request '{action}'");
			}
		}
	}
}
