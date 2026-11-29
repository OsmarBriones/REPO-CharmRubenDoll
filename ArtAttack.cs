using System.Collections.Generic;
using CharmCore.Api;
using CharmRubenDoll.Domain;
using Photon.Pun;
using UnityEngine;

namespace CharmRubenDoll
{
	/// <summary>
	/// Art Attack, on the host: when a Ruben Doll carrier hits a monster with an artistic valuable, the hit is boosted and the
	/// value the valuable loses is remembered for that monster. When the monster dies, it drops a money bag for that value.
	/// The game resolves these hits only on the master (or alone), inside one collision callback.
	/// </summary>
	internal sealed class ArtAttack
	{
		/// <summary>How far above the monster's centre the bag appears, in metres.</summary>
		private const float BagHeight = 0.5f;

		/// <summary>Most valuables remembered as art or not; the cache is dropped past this.</summary>
		private const int MaxCachedValuables = 512;

		private readonly RubenDollCharm charm;
		private readonly HashSet<string> artisticNames;
		private readonly Dictionary<int, bool> artistic = new Dictionary<int, bool>();
		private readonly ArtPool pool = new ArtPool();

		/// <summary>The collision being resolved right now, if it can be an art hit.</summary>
		private Hit? current;

		internal ArtAttack(RubenDollCharm charm, HashSet<string> artisticNames)
		{
			this.charm = charm;
			this.artisticNames = artisticNames;
		}

		/// <summary>One artistic valuable touching one monster while a doll carrier is responsible for it.</summary>
		internal sealed class Hit
		{
			internal Hit(ValuableObject valuable, PhysGrabObject grabObject, EnemyHealth monster, ValuableObject doll)
			{
				Valuable = valuable;
				GrabObject = grabObject;
				Monster = monster;
				Doll = doll;
				ValueBefore = valuable.dollarValueCurrent;
			}

			internal ValuableObject Valuable { get; }

			internal PhysGrabObject GrabObject { get; }

			internal EnemyHealth Monster { get; }

			internal ValuableObject Doll { get; }

			internal float ValueBefore { get; }

			/// <summary>True once the game really hurt the monster with this valuable.</summary>
			internal bool Landed { get; set; }
		}

		/// <summary>
		/// Before the game resolves a collision. Runs for every touching object of the level, so the checks that discard almost
		/// everything come first and nothing is allocated until a monster is touched by art.
		/// </summary>
		internal Hit? Begin(PhysGrabObjectImpactDetector detector, Collision collision)
		{
			current = null;
			if (!SemiFunc.IsMasterClientOrSingleplayer() || !detector.isValuable || !collision.transform.CompareTag("Enemy"))
			{
				return null;
			}

			ValuableObject valuable = detector.valuableObject;
			PhysGrabObject grabObject = detector.physGrabObject;
			if (!charm.IsEnabled || valuable == null || grabObject == null || grabObject.dead || !IsArt(valuable))
			{
				return null;
			}

			EnemyRigidbody body = collision.transform.GetComponent<EnemyRigidbody>();
			if (body == null || body.enemy == null || !body.enemy.HasHealth)
			{
				return null;
			}

			ValuableObject? doll = FindDoll(grabObject);
			if (doll == null)
			{
				return null;
			}

			current = new Hit(valuable, grabObject, body.enemy.Health, doll);
			return current;
		}

		/// <summary>Raises the damage of the current art hit.</summary>
		internal void BoostDamage(EnemyHealth monster, ref int damage)
		{
			Hit? hit = current;
			if (hit == null || hit.Monster != monster || damage <= 0 || monster.dead || monster.deadImpulse)
			{
				return;
			}

			int boosted = ArtRules.BoostedDamage(damage, charm.DamageMultiplier.Value);
			if (charm.DebugMode)
			{
				charm.LogDebug($"Art Attack: {hit.Valuable.name} hit for {damage}, boosted to {boosted} (monster health {monster.healthCurrent})");
			}

			damage = boosted;
			hit.Landed = true;
		}

		/// <summary>After the collision: remembers what the valuable lost against that monster and wears the doll.</summary>
		internal void End(Hit? hit)
		{
			current = null;
			if (hit == null || !hit.Landed || hit.Valuable == null)
			{
				return;
			}

			float lost = ArtRules.ValueLost(hit.ValueBefore, hit.Valuable.dollarValueCurrent, hit.GrabObject != null && hit.GrabObject.dead);
			float total = pool.Add(hit.Monster.GetInstanceID(), lost);
			if (charm.DebugMode)
			{
				charm.LogDebug($"Art Attack: {hit.Valuable.name} lost {lost:0} (from {hit.ValueBefore:0}); {total:0} remembered for this monster");
			}

			charm.WearValuable(hit.Doll, charm.WearPercent);
		}

		/// <summary>A monster died: it drops the bag for what art lost against it.</summary>
		internal void MonsterDied(EnemyHealth monster)
		{
			if (!SemiFunc.IsMasterClientOrSingleplayer() || !monster.dead)
			{
				return;
			}

			float lost = pool.Take(monster.GetInstanceID());
			int value = ArtRules.BagValue(lost, charm.MoneyMultiplier.Value);
			if (value <= 0 || !SemiFunc.RunIsLevel())
			{
				return;
			}

			Transform centre = monster.enemy != null && monster.enemy.CenterTransform != null ? monster.enemy.CenterTransform : monster.transform;
			Vector3 position = centre.position + Vector3.up * BagHeight;
			GameObject prefab = Prefab(ArtRules.BagFor(value));
			GameObject bag = SemiFunc.IsMultiplayer()
				? PhotonNetwork.InstantiateRoomObject("Valuables/" + prefab.name, position, Quaternion.identity, 0)
				: Object.Instantiate(prefab, position, Quaternion.identity);
			if (bag == null)
			{
				CharmRubenDollPlugin.Logger.LogWarning($"Art Attack could not create the money bag worth {value}.");
				return;
			}

			// Set before the bag reads its value; the game then sends it to the other players.
			bag.GetComponent<ValuableObject>().dollarValueOverride = value;
			if (charm.DebugMode)
			{
				charm.LogDebug($"Art Attack: monster died; {prefab.name} worth {value} dropped for {lost:0} of lost art value");
			}
		}

		/// <summary>Forgets everything about the level.</summary>
		internal void Clear()
		{
			current = null;
			pool.Clear();
			artistic.Clear();
		}

		private static GameObject Prefab(BagSize size)
		{
			AssetManager assets = AssetManager.instance;
			return size == BagSize.Big ? assets.surplusValuableBig
				: size == BagSize.Medium ? assets.surplusValuableMedium
				: assets.surplusValuableSmall;
		}

		/// <summary>
		/// The doll of whoever is attacking: a player holding the valuable, or the one who threw it (the game remembers them for
		/// a few seconds). Null when that player carries no doll.
		/// </summary>
		private ValuableObject? FindDoll(PhysGrabObject grabObject)
		{
			List<PhysGrabber> holders = grabObject.playerGrabbing;
			if (holders.Count == 0)
			{
				return DollOf(grabObject.lastPlayerGrabbing);
			}

			for (int index = 0; index < holders.Count; index++)
			{
				ValuableObject? doll = holders[index] != null ? DollOf(holders[index].playerAvatar) : null;
				if (doll != null)
				{
					return doll;
				}
			}

			return null;
		}

		private ValuableObject? DollOf(PlayerAvatar? player)
		{
			if (player == null || player.deadSet)
			{
				return null;
			}

			IReadOnlyList<ValuableObject> dolls = CharmsApi.CarriedBy(player, charm);
			return dolls.Count > 0 ? dolls[0] : null;
		}

		private bool IsArt(ValuableObject valuable)
		{
			int id = valuable.GetInstanceID();
			if (!artistic.TryGetValue(id, out bool known))
			{
				if (artistic.Count >= MaxCachedValuables)
				{
					artistic.Clear();
				}

				known = ArtRules.IsListed(artisticNames, valuable.gameObject.name);
				artistic[id] = known;
			}

			return known;
		}
	}
}
