using System.Globalization;

namespace CharmTooth.Domain
{
	/// <summary>The sentence the player reads while holding the valuable, built from the settings in force.</summary>
	internal static class HeartyBiteText
	{
		internal static string? Describe(float healPerHundredDollars)
		{
			return healPerHundredDollars <= 0f
				? null
				: $"Hold a valuable or a small monster and press [interact] to eat it. A valuable heals {Number(healPerHundredDollars)} HP for every $100 of its value you eat; a monster is eaten whole and heals as much as it had.";
		}

		private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
	}
}
