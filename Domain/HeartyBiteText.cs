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
				: $"Hold a food valuable and press [interact] to eat it. You heal {Number(healPerHundredDollars)} HP for every $100 it is worth.";
		}

		private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
	}
}
