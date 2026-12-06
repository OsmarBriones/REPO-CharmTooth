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
				"Hold a valuable and press [interact] to eat it. You heal 20 HP for every $100 of its value you eat.",
				HeartyBiteText.Describe(20f));
		}

		[TestMethod]
		public void Describe_ShowsNothingWhenThePowerIsOff()
		{
			Assert.IsNull(HeartyBiteText.Describe(0f));
		}
	}
}
