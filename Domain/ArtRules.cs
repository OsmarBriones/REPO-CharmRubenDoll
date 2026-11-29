using System;
using System.Collections.Generic;

namespace CharmRubenDoll.Domain
{
	/// <summary>The three money bags the game has.</summary>
	internal enum BagSize
	{
		Small,
		Medium,
		Big,
	}

	/// <summary>The pure rules of Art Attack: what counts as art, how much harder it hits and what a slain monster pays.</summary>
	internal static class ArtRules
	{
		/// <summary>The game uses the medium bag for values above this, and the small one up to it.</summary>
		internal const int MediumBagAbove = 5000;

		/// <summary>The game uses the big bag for values above this.</summary>
		internal const int BigBagAbove = 10000;

		private const string CloneSuffix = "(Clone)";

		/// <summary>Reads a comma-separated list of prefab names: trimmed, empty entries dropped, case ignored.</summary>
		internal static HashSet<string> ParseNames(string? list)
		{
			HashSet<string> names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
			if (list == null || string.IsNullOrWhiteSpace(list))
			{
				return names;
			}

			foreach (string part in list.Split(','))
			{
				string name = part.Trim();
				if (name.Length > 0)
				{
					names.Add(name);
				}
			}

			return names;
		}

		/// <summary>The prefab name behind a spawned object's name.</summary>
		internal static string CleanName(string? objectName)
		{
			return (objectName ?? string.Empty).Replace(CloneSuffix, string.Empty).Trim();
		}

		internal static bool IsListed(HashSet<string> names, string? objectName)
		{
			string clean = CleanName(objectName);
			return clean.Length > 0 && names.Contains(clean);
		}

		/// <summary>Damage of a hit with art, in whole health points. A multiplier below 1 never weakens the hit.</summary>
		internal static int BoostedDamage(int damage, float multiplier)
		{
			if (damage <= 0 || !(multiplier > 1f))
			{
				return damage;
			}

			return (int)Math.Round(damage * (double)multiplier, MidpointRounding.AwayFromZero);
		}

		/// <summary>Value a valuable lost in one hit. A destroyed valuable lost everything it was still worth.</summary>
		internal static float ValueLost(float before, float after, bool destroyed)
		{
			float lost = destroyed ? before : before - after;
			return lost > 0f ? lost : 0f;
		}

		/// <summary>Whole dollars of the bag for a total of lost value; 0 means no bag.</summary>
		internal static int BagValue(float valueLost, float moneyMultiplier)
		{
			if (!(valueLost > 0f) || !(moneyMultiplier > 0f))
			{
				return 0;
			}

			return (int)Math.Round(valueLost * (double)moneyMultiplier, MidpointRounding.AwayFromZero);
		}

		/// <summary>The bag the game itself would use for this value.</summary>
		internal static BagSize BagFor(int value)
		{
			if (value > BigBagAbove)
			{
				return BagSize.Big;
			}

			return value > MediumBagAbove ? BagSize.Medium : BagSize.Small;
		}
	}
}
