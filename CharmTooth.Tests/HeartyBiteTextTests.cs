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
				"Press [interact] while holding food to eat it: heals 5 HP per $100.",
				HeartyBiteText.Describe(5f));
		}

		[TestMethod]
		public void Describe_ShowsNothingWhenThePowerIsOff()
		{
			Assert.IsNull(HeartyBiteText.Describe(0f));
		}
	}
}
