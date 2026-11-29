using CharmRubenDoll.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmRubenDoll.Tests
{
	[TestClass]
	public class ArtAttackTextTests
	{
		[TestMethod]
		public void Describe_NamesTheDamageAndTheBag()
		{
			Assert.AreEqual(
				"Your artistic valuables hit monsters for 3x damage. A slain monster drops a money bag worth 2x the value your art lost hitting it.",
				ArtAttackText.Describe(3f, 2f));
		}

		[TestMethod]
		public void Describe_LeavesOutTheBagWhenItIsOff()
		{
			Assert.AreEqual("Your artistic valuables hit monsters for 3x damage.", ArtAttackText.Describe(3f, 0f));
		}

		[TestMethod]
		public void Describe_LeavesOutTheDamageWhenThereIsNoBoost()
		{
			Assert.AreEqual(
				"Hit monsters with artistic valuables. A slain monster drops a money bag worth 2x the value your art lost hitting it.",
				ArtAttackText.Describe(1f, 2f));
		}

		[TestMethod]
		public void Describe_ShowsNothingWhenThePowerIsOff()
		{
			Assert.IsNull(ArtAttackText.Describe(1f, 0f));
		}
	}
}
