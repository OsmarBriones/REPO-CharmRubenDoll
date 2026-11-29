using CharmRubenDoll.Domain;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmRubenDoll.Tests;

[TestClass]
public class ArtRulesTests
{
	[TestMethod]
	public void ParseNames_TrimsDropsEmptyAndIgnoresCase()
	{
		var names = ArtRules.ParseNames("  Valuable Museum Fish ,, valuable museum TOOTH ,  ");
		Assert.AreEqual(2, names.Count);
		Assert.IsTrue(names.Contains("VALUABLE MUSEUM FISH"));
		Assert.IsTrue(names.Contains("Valuable Museum Tooth"));
	}

	[DataTestMethod]
	[DataRow(null)]
	[DataRow("")]
	[DataRow("   ")]
	[DataRow(" , , ")]
	public void ParseNames_EmptyInputGivesEmptySet(string? list)
	{
		Assert.AreEqual(0, ArtRules.ParseNames(list).Count);
	}

	[TestMethod]
	public void ParseNames_DuplicatesCollapse()
	{
		Assert.AreEqual(1, ArtRules.ParseNames("A, a, A ").Count);
	}

	[DataTestMethod]
	[DataRow("Valuable Museum Fish(Clone)", "Valuable Museum Fish")]
	[DataRow("  Valuable Museum Fish (Clone) ", "Valuable Museum Fish")]
	[DataRow("Valuable Museum Fish", "Valuable Museum Fish")]
	[DataRow(null, "")]
	public void CleanName_StripsCloneSuffix(string? input, string expected)
	{
		Assert.AreEqual(expected, ArtRules.CleanName(input));
	}

	[TestMethod]
	public void IsListed_MatchesClonesAndIgnoresCase()
	{
		var names = ArtRules.ParseNames("Valuable Museum Fish, Valuable Manor Ocarina");
		Assert.IsTrue(ArtRules.IsListed(names, "Valuable Museum Fish(Clone)"));
		Assert.IsTrue(ArtRules.IsListed(names, "valuable manor ocarina"));
		Assert.IsFalse(ArtRules.IsListed(names, "Valuable Museum RubenDoll(Clone)"));
		Assert.IsFalse(ArtRules.IsListed(names, ""));
		Assert.IsFalse(ArtRules.IsListed(names, null));
	}

	[DataTestMethod]
	[DataRow(8, 3f, 24)]
	[DataRow(5, 3f, 15)]
	[DataRow(5, 1.5f, 8)]
	[DataRow(8, 1f, 8)]
	[DataRow(8, 0.5f, 8)]
	[DataRow(0, 3f, 0)]
	public void BoostedDamage_MultipliesAndNeverWeakens(int damage, float multiplier, int expected)
	{
		Assert.AreEqual(expected, ArtRules.BoostedDamage(damage, multiplier));
	}

	[DataTestMethod]
	[DataRow(600f, 480f, false, 120f)]
	[DataRow(600f, 600f, false, 0f)]
	[DataRow(600f, 700f, false, 0f)]
	[DataRow(120f, 20f, true, 120f)]
	public void ValueLost_CountsEverythingWhenTheValuableIsDestroyed(float before, float after, bool destroyed, float expected)
	{
		Assert.AreEqual(expected, ArtRules.ValueLost(before, after, destroyed));
	}

	[DataTestMethod]
	[DataRow(600f, 2f, 1200)]
	[DataRow(115f, 2f, 230)]
	[DataRow(101f, 1.5f, 152)]
	[DataRow(0f, 2f, 0)]
	[DataRow(600f, 0f, 0)]
	public void BagValue_PaysTheMultipleOfTheLostValue(float lost, float multiplier, int expected)
	{
		Assert.AreEqual(expected, ArtRules.BagValue(lost, multiplier));
	}

	[DataTestMethod]
	[DataRow(1, "Small")]
	[DataRow(5000, "Small")]
	[DataRow(5001, "Medium")]
	[DataRow(10000, "Medium")]
	[DataRow(10001, "Big")]
	public void BagFor_UsesTheGameThresholds(int value, string expected)
	{
		Assert.AreEqual(expected, ArtRules.BagFor(value).ToString());
	}

	[TestMethod]
	public void Pool_AddsPerMonsterAndPaysOnce()
	{
		ArtPool pool = new ArtPool();
		pool.Add(1, 100f);
		pool.Add(2, 40f);
		Assert.AreEqual(150f, pool.Add(1, 50f));
		Assert.AreEqual(150f, pool.Take(1));
		Assert.AreEqual(0f, pool.Take(1));
		Assert.AreEqual(40f, pool.Take(2));
	}

	[TestMethod]
	public void Pool_IgnoresEmptyLossesAndForgetsOnClear()
	{
		ArtPool pool = new ArtPool();
		Assert.AreEqual(0f, pool.Add(1, 0f));
		Assert.AreEqual(0f, pool.Add(1, -5f));
		pool.Add(1, 10f);
		pool.Clear();
		Assert.AreEqual(0f, pool.Take(1));
	}
}
