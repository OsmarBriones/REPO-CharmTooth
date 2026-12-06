using CharmTooth.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmTooth.Tests
{
	[TestClass]
	public class HeartyBiteTextTests
	{
		[TestMethod]
		public void Describe_UsesTheSettingsInForce1()
		{
			Assert.AreEqual(
				"Eat valuables (20 HP per $100) or small monsters (all their health) with [interact].",
				HeartyBiteText.Describe(20f));
		}

		[TestMethod]
		public void Describe_ShowsNothingWhenThePowerIsOff()
		{
			Assert.IsNull(HeartyBiteText.Describe(0f));
		}
	}
}
