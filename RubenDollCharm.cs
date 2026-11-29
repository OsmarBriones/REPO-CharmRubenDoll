using CharmCore.Api;
using CharmRubenDoll.Domain;

namespace CharmRubenDoll
{
	/// <summary>
	/// Art Attack: artistic valuables swung or thrown by the carrier hit monsters harder, and a slain monster drops a money
	/// bag for the value those valuables lost hitting it.
	/// </summary>
	internal sealed class RubenDollCharm : Charm
	{
		internal const string PrefabName = "Valuable Museum RubenDoll";

		internal RubenDollCharm()
			: base("RubenDoll", "Ruben Doll - Art Attack", defaultWearPercent: 5f, defaultCooldownSeconds: null, PrefabName)
		{
			DamageMultiplier = AddSetting("DamageMultiplier", 3f, 1f, 10f, "How many times more damage an artistic valuable deals to a monster when a Ruben Doll carrier hits it (3 = triple damage, 1 = no boost). The doll wears by WearPercent for each such hit.");
			MoneyMultiplier = AddSetting("MoneyMultiplier", 2f, 0f, 10f, "When a monster dies, it drops a money bag worth this many times the value artistic valuables lost hitting it (2 = double, 0 = no bag).");
		}

		public override string? Description => ArtAttackText.Describe(DamageMultiplier.Value, MoneyMultiplier.Value);

		/// <summary>Damage multiplier of an art hit (1 to 10).</summary>
		internal CharmSetting DamageMultiplier { get; }

		/// <summary>Bag value per dollar of art value lost (0 to 10).</summary>
		internal CharmSetting MoneyMultiplier { get; }

		/// <summary>The effect, so the level-end hook can reach what it remembers.</summary>
		internal ArtAttack? Attack { get; set; }

		/// <summary>Forgets the value remembered for the monsters of the level and the name cache.</summary>
		protected override void OnLevelEnded()
		{
			Attack?.Clear();
		}
	}
}
