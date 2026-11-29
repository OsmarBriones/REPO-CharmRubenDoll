using System.Globalization;

namespace CharmRubenDoll.Domain
{
	/// <summary>The sentence the player reads while holding the valuable, built from the settings in force.</summary>
	internal static class ArtAttackText
	{
		internal static string? Describe(float damageMultiplier, float moneyMultiplier)
		{
			bool hitsHarder = damageMultiplier > 1f;
			bool pays = moneyMultiplier > 0f;
			if (!pays)
			{
				return hitsHarder ? $"Your artistic valuables hit monsters for {Number(damageMultiplier)}x damage." : null;
			}

			const string bag = "The monster drops a money bag when it dies.";
			return hitsHarder
				? $"Your artistic valuables hit monsters for {Number(damageMultiplier)}x damage. " + bag
				: "Hit monsters with artistic valuables. " + bag;
		}

		private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
	}
}
