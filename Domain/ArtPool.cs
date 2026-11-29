using System.Collections.Generic;

namespace CharmRubenDoll.Domain
{
	/// <summary>The value art has lost against each monster that is still alive, by an id of the monster.</summary>
	internal sealed class ArtPool
	{
		private readonly Dictionary<int, float> lostByMonster = new Dictionary<int, float>();

		/// <summary>Adds lost value to a monster's pool and returns the new total.</summary>
		internal float Add(int monster, float valueLost)
		{
			lostByMonster.TryGetValue(monster, out float total);
			if (valueLost > 0f)
			{
				total += valueLost;
				lostByMonster[monster] = total;
			}

			return total;
		}

		/// <summary>Returns a monster's total and forgets it, so it is paid only once.</summary>
		internal float Take(int monster)
		{
			if (!lostByMonster.TryGetValue(monster, out float total))
			{
				return 0f;
			}

			lostByMonster.Remove(monster);
			return total;
		}

		internal void Clear()
		{
			lostByMonster.Clear();
		}
	}
}
