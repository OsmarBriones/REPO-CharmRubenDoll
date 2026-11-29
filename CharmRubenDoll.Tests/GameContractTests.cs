using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace CharmRubenDoll.Tests;

/// <summary>
/// Tier 2: every game member the mod patches or reads still exists with the shape the code expects. The game's
/// assembly is read as plain metadata (nothing is loaded), so a game update that renames or removes something fails
/// here with a clear message instead of silently breaking the mod. Skipped when the game is not installed.
/// </summary>
[TestClass]
public class GameContractTests
{
	private static readonly Dictionary<string, TypeShape> Types = LoadTypes();

	private sealed class TypeShape
	{
		internal HashSet<string> Fields { get; } = new HashSet<string>();

		internal HashSet<string> Methods { get; } = new HashSet<string>();
	}

	// ---- Harmony targets ----

	[TestMethod]
	public void ImpactDetector_HasTheCollisionCallback()
	{
		RequireMethod("PhysGrabObjectImpactDetector", "OnCollisionStay", 1);
	}

	[TestMethod]
	public void EnemyHealth_HasTheHurtAndDeathMethods()
	{
		RequireMethod("EnemyHealth", "Hurt", 2);
		RequireMethod("EnemyHealth", "DeathImpulseRPC", 1);
	}

	// ---- Members we read or write ----

	[TestMethod]
	public void Hit_HasTheMembersItReads()
	{
		RequireField("PhysGrabObjectImpactDetector", "isValuable");
		RequireField("PhysGrabObjectImpactDetector", "valuableObject");
		RequireField("PhysGrabObjectImpactDetector", "physGrabObject");
		RequireField("PhysGrabObject", "dead");
		RequireField("PhysGrabObject", "playerGrabbing");
		RequireField("PhysGrabObject", "lastPlayerGrabbing");
		RequireField("PhysGrabber", "playerAvatar");
		RequireField("PlayerAvatar", "deadSet");
		RequireField("EnemyRigidbody", "enemy");
		RequireField("ValuableObject", "dollarValueCurrent");
	}

	[TestMethod]
	public void Monster_HasTheMembersItReads()
	{
		RequireField("EnemyHealth", "enemy");
		RequireField("EnemyHealth", "dead");
		RequireField("EnemyHealth", "deadImpulse");
		RequireField("EnemyHealth", "healthCurrent");
		RequireField("Enemy", "HasHealth");
		RequireField("Enemy", "Health");
		RequireField("Enemy", "CenterTransform");
	}

	[TestMethod]
	public void MoneyBag_HasTheMembersItUses()
	{
		RequireField("AssetManager", "instance");
		RequireField("AssetManager", "surplusValuableSmall");
		RequireField("AssetManager", "surplusValuableMedium");
		RequireField("AssetManager", "surplusValuableBig");
		RequireField("ValuableObject", "dollarValueOverride");
		RequireMethod("SemiFunc", "RunIsLevel", 0);
		RequireMethod("SemiFunc", "IsMultiplayer", 0);
		RequireMethod("SemiFunc", "IsMasterClientOrSingleplayer", 0);
	}

	// ---- Helpers ----

	private static void RequireMethod(string type, string method, int parameterCount)
	{
		TypeShape shape = RequireType(type);
		Assert.IsTrue(shape.Methods.Contains(method + "/" + parameterCount), $"{type}.{method}({parameterCount} parameters) was not found in the game assembly.");
	}

	private static void RequireField(string type, string field)
	{
		TypeShape shape = RequireType(type);
		Assert.IsTrue(shape.Fields.Contains(field), $"{type}.{field} was not found in the game assembly.");
	}

	private static TypeShape RequireType(string type)
	{
		if (Types.Count == 0)
		{
			Assert.Inconclusive("The game assembly was not found. Install the game or set REPO_GAME_DIR to run the contract tests.");
		}

		Assert.IsTrue(Types.TryGetValue(type, out TypeShape? shape), $"Type {type} was not found in the game assembly.");
		return shape!;
	}

	private static Dictionary<string, TypeShape> LoadTypes()
	{
		Dictionary<string, TypeShape> types = new Dictionary<string, TypeShape>();
		string root = Environment.GetEnvironmentVariable("REPO_GAME_DIR") ?? @"C:\Program Files (x86)\Steam\steamapps\common\REPO";
		string path = Path.Combine(root, "REPO_Data", "Managed", "Assembly-CSharp.dll");
		if (!File.Exists(path))
		{
			return types;
		}

		using FileStream stream = File.OpenRead(path);
		using PEReader peReader = new PEReader(stream);
		MetadataReader reader = peReader.GetMetadataReader();
		foreach (TypeDefinitionHandle handle in reader.TypeDefinitions)
		{
			TypeDefinition definition = reader.GetTypeDefinition(handle);
			if (!definition.GetDeclaringType().IsNil || reader.GetString(definition.Namespace).Length != 0)
			{
				continue;
			}

			TypeShape shape = new TypeShape();
			foreach (FieldDefinitionHandle field in definition.GetFields())
			{
				shape.Fields.Add(reader.GetString(reader.GetFieldDefinition(field).Name));
			}

			foreach (MethodDefinitionHandle method in definition.GetMethods())
			{
				MethodDefinition methodDefinition = reader.GetMethodDefinition(method);
				int parameters = methodDefinition.GetParameters().Count(parameter => reader.GetParameter(parameter).SequenceNumber > 0);
				shape.Methods.Add(reader.GetString(methodDefinition.Name) + "/" + parameters);
			}

			types[reader.GetString(definition.Name)] = shape;
		}

		return types;
	}
}
