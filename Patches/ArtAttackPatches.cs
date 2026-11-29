using System;
using HarmonyLib;
using UnityEngine;

namespace CharmRubenDoll.Patches
{
	/// <summary>
	/// The game resolves a valuable hitting a monster inside <c>PhysGrabObjectImpactDetector.OnCollisionStay</c>: it hurts the
	/// monster and then takes value from the valuable. The prefix notes the hit, the finalizer closes it (also when the game
	/// code threw). Parameters are read by position so a renamed one cannot break the binding.
	/// </summary>
	[HarmonyPatch(typeof(PhysGrabObjectImpactDetector), "OnCollisionStay")]
	internal static class PhysGrabObjectImpactDetector_OnCollisionStay_Patch
	{
		[HarmonyPrefix]
		private static void Prefix(PhysGrabObjectImpactDetector __instance, Collision __0, out ArtAttack.Hit? __state)
		{
			__state = null;
			try
			{
				__state = CharmRubenDollPlugin.Attack?.Begin(__instance, __0);
			}
			catch (Exception exception)
			{
				CharmRubenDollPlugin.Logger.LogError($"Art Attack could not check a hit: {exception}");
			}
		}

		[HarmonyFinalizer]
		private static void Finalizer(ArtAttack.Hit? __state)
		{
			try
			{
				CharmRubenDollPlugin.Attack?.End(__state);
			}
			catch (Exception exception)
			{
				CharmRubenDollPlugin.Logger.LogError($"Art Attack could not finish a hit: {exception}");
			}
		}
	}

	/// <summary>Raises the damage of an art hit before the game applies it.</summary>
	[HarmonyPatch(typeof(EnemyHealth), "Hurt")]
	internal static class EnemyHealth_Hurt_Patch
	{
		[HarmonyPrefix]
		private static void Prefix(EnemyHealth __instance, ref int __0)
		{
			try
			{
				CharmRubenDollPlugin.Attack?.BoostDamage(__instance, ref __0);
			}
			catch (Exception exception)
			{
				CharmRubenDollPlugin.Logger.LogError($"Art Attack could not boost a hit: {exception}");
			}
		}
	}

	/// <summary>The moment a monster is really dead.</summary>
	[HarmonyPatch(typeof(EnemyHealth), "DeathImpulseRPC")]
	internal static class EnemyHealth_DeathImpulseRPC_Patch
	{
		[HarmonyPostfix]
		private static void Postfix(EnemyHealth __instance)
		{
			try
			{
				CharmRubenDollPlugin.Attack?.MonsterDied(__instance);
			}
			catch (Exception exception)
			{
				CharmRubenDollPlugin.Logger.LogError($"Art Attack could not drop the money bag: {exception}");
			}
		}
	}
}
