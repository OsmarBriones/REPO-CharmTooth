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
				"Hold a food valuable and press [interact] to eat it. You heal 5 HP for every $100 it is worth.",
				HeartyBiteText.Describe(5f));
		}

		[TestMethod]
		public void Describe_ShowsNothingWhenThePowerIsOff()
		{
			Assert.IsNull(HeartyBiteText.Describe(0f));
		}
	}
}
