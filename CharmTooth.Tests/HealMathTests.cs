using CharmTooth.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmTooth.Tests;

[TestClass]
public class HealMathTests
{
	[DataTestMethod]
	[DataRow(100f, 20f, 100, 20)]
	[DataRow(500f, 20f, 100, 100)]
	[DataRow(250f, 20f, 100, 50)]
	[DataRow(30f, 20f, 100, 6)]
	[DataRow(1f, 20f, 100, 1)]
	[DataRow(10000f, 20f, 100, 100)]
	public void HealAmount_IsTheRateTimesTheValue(float value, float rate, int missing, int expected)
	{
		Assert.AreEqual(expected, HealMath.HealAmount(value, rate, missing));
	}

	[DataTestMethod]
	[DataRow(500f, 20f, 30, 30)]
	[DataRow(500f, 20f, 1, 1)]
	[DataRow(100f, 20f, 50, 20)]
	public void HealAmount_NeverExceedsMissingHealth(float value, float rate, int missing, int expected)
	{
		Assert.AreEqual(expected, HealMath.HealAmount(value, rate, missing));
	}

	[DataTestMethod]
	[DataRow(0f, 20f, 50)]
	[DataRow(-50f, 20f, 50)]
	[DataRow(500f, 0f, 50)]
	[DataRow(500f, -1f, 50)]
	[DataRow(float.NaN, 20f, 50)]
	[DataRow(500f, float.NaN, 50)]
	[DataRow(500f, 20f, 0)]
	[DataRow(500f, 20f, -5)]
	public void HealAmount_IsZeroWithNothingToHeal(float value, float rate, int missing)
	{
		Assert.AreEqual(0, HealMath.HealAmount(value, rate, missing));
	}

	[TestMethod]
	public void HealAmount_HugeValuesDoNotOverflow()
	{
		Assert.AreEqual(100, HealMath.HealAmount(float.MaxValue, 100f, 100));
		Assert.AreEqual(HealMath.MaxHeal, HealMath.HealAmount(float.MaxValue, 100f, int.MaxValue));
	}

	[DataTestMethod]
	[DataRow(20, 20f, 500f, 100f)]
	[DataRow(10, 20f, 500f, 50f)]
	[DataRow(1, 20f, 500f, 5f)]
	[DataRow(1, 30f, 500f, 4f)]
	[DataRow(20, 20f, 60f, 60f)]
	public void ValueEaten_IsWhatTheHealthIsWorth(int healed, float rate, float current, float expected)
	{
		Assert.AreEqual(expected, HealMath.ValueEaten(healed, rate, current));
	}

	[DataTestMethod]
	[DataRow(0, 20f, 500f)]
	[DataRow(-3, 20f, 500f)]
	[DataRow(10, 0f, 500f)]
	[DataRow(10, float.NaN, 500f)]
	[DataRow(10, 20f, 0f)]
	public void ValueEaten_IsZeroWithNothingEaten(int healed, float rate, float current)
	{
		Assert.AreEqual(0f, HealMath.ValueEaten(healed, rate, current));
	}

	[DataTestMethod]
	[DataRow(100, 20)]
	[DataRow(20, 20)]
	[DataRow(7, 7)]
	[DataRow(1, 1)]
	[DataRow(0, 0)]
	[DataRow(-5, 0)]
	public void HeadHeal_IsTwentyLimitedByMissingHealth(int missing, int expected)
	{
		Assert.AreEqual(expected, HealMath.HeadHeal(missing));
	}
}
