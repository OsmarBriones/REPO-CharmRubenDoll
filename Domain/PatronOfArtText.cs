using System.Globalization;

namespace CharmRubenDoll.Domain
{
	/// <summary>The sentence the player reads while holding the valuable, built from the settings in force.</summary>
	internal static class PatronOfArtText
	{
		internal static string? Describe(float lossReductionPercent)
		{
			if (lossReductionPercent <= 0f)
			{
				return null;
			}

			return lossReductionPercent >= 100f
				? "Your other artistic valuables lose no value when used."
				: $"Your other artistic valuables lose {Number(lossReductionPercent)}% less value when used.";
		}

		private static string Number(float value) => value.ToString("0.##", CultureInfo.InvariantCulture);
	}
}
