using System;

namespace CharmTooth.Domain
{
	/// <summary>Game-free rules of Hearty Bite: how much a bite heals and how much of the valuable it eats. Unit tested.</summary>
	internal static class HealMath
	{
		/// <summary>Most health points one bite can heal; the game clamps to the player's maximum anyway.</summary>
		internal const int MaxHeal = 10000;

		/// <summary>
		/// Health points one bite heals: <paramref name="hpPerHundredDollars"/> for every $100 of <paramref name="value"/>, rounded to the
		/// nearest whole point (halves go up) and at least 1, but never more than the <paramref name="missingHealth"/> the player lacks.
		/// 0 when there is nothing to heal, no value, or no rate.
		/// </summary>
		internal static int HealAmount(float value, float hpPerHundredDollars, int missingHealth)
		{
			if (missingHealth <= 0 || float.IsNaN(value) || float.IsNaN(hpPerHundredDollars) || !(value > 0f) || !(hpPerHundredDollars > 0f))
			{
				return 0;
			}

			double points = value / 100.0 * hpPerHundredDollars;
			int whole = points >= MaxHeal ? MaxHeal : (int)Math.Round(points, MidpointRounding.AwayFromZero);
			if (whole < 1)
			{
				whole = 1;
			}

			return Math.Min(whole, missingHealth);
		}

		/// <summary>Health points eating a bomb thrower's head heals (the head has no health or value of its own).</summary>
		internal const int BombHeadHeal = 20;

		/// <summary>Health points a bite on a bomb head heals: <see cref="BombHeadHeal"/>, never more than the <paramref name="missingHealth"/> the player lacks, 0 when none is missing.</summary>
		internal static int HeadHeal(int missingHealth)
		{
			return missingHealth <= 0 ? 0 : Math.Min(BombHeadHeal, missingHealth);
		}

		/// <summary>
		/// Dollars a bite takes from a valuable: what <paramref name="healed"/> health points are worth at <paramref name="hpPerHundredDollars"/>
		/// per $100, rounded up so a bite is never free, and never more than the valuable still has. 0 when nothing was healed.
		/// </summary>
		internal static float ValueEaten(int healed, float hpPerHundredDollars, float currentValue)
		{
			if (healed <= 0 || float.IsNaN(hpPerHundredDollars) || !(hpPerHundredDollars > 0f) || !(currentValue > 0f))
			{
				return 0f;
			}

			double cost = Math.Ceiling(healed * 100.0 / hpPerHundredDollars);
			return (float)Math.Min(cost, currentValue);
		}
	}
}
