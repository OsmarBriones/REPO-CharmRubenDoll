using CharmRubenDoll.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmRubenDoll.Tests
{
	[TestClass]
	public class PatronOfArtTextTests
	{
		[TestMethod]
		public void Describe_UsesTheSettingsInForce1()
		{
			Assert.AreEqual(
				"Your other artistic valuables lose 50% less value when used.",
				PatronOfArtText.Describe(50f));
		}

		[TestMethod]
		public void Describe_UsesTheSettingsInForce2()
		{
			Assert.AreEqual(
				"Your other artistic valuables lose no value when used.",
				PatronOfArtText.Describe(100f));
		}

		[TestMethod]
		public void Describe_ShowsNothingWhenThePowerIsOff()
		{
			Assert.IsNull(PatronOfArtText.Describe(0f));
		}
	}
}
