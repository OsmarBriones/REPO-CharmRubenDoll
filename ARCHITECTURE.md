# CharmRubenDoll Architecture

A Charm mod (layer 3 of the PocketCharms family): one valuable, one power. It depends on **Pockets** (storage) and **CharmCore** (registry, wear, host settings, debug mode).

## The power: Art Attack

While a player carries the Ruben Doll in a pocket, an artistic valuable that player swings or throws into a monster deals `DamageMultiplier` times the damage (default 3). The value the valuable loses in that hit is remembered for the monster; when the monster dies it drops a money bag worth `MoneyMultiplier` times that total (default 2). The doll wears `WearPercent` (default 5%) for each boosted hit.

### How the game resolves the hit (host only)

`PhysGrabObjectImpactDetector.OnCollisionStay` runs on the master (or alone). For a valuable that hits a monster hard enough it computes the damage (5 x break level 1 to 3 x the valuable's mass, times the monster's `objectHurtMultiplier`), calls `EnemyHealth.Hurt`, and then `BreakHeavy` on the valuable.

1. **Prefix (`ArtAttack.Begin`).** Cheap checks first (host, valuable, the other collider tagged `Enemy`), then: charm enabled, valuable listed as art, monster has health, and a doll carrier responsible. It records the value before the hit.
2. **`EnemyHealth.Hurt` prefix (`BoostDamage`).** Only for the monster of the current hit, multiplies the damage and marks the hit as landed.
3. **Finalizer (`ArtAttack.End`).** For a landed hit: value lost = before minus after, or everything it was worth if the hit destroyed it (the game destroys a valuable under 15% of its original value). It goes into `ArtPool` under the monster, and the doll wears.
4. **`EnemyHealth.DeathImpulseRPC` postfix (`MonsterDied`).** On the host, takes the monster's total, and spawns the game's surplus bag (small up to 5,000, medium above, big above 10,000, the thresholds of `ExtractionPoint.SpawnTaxReturn`) half a metre above the monster, with `dollarValueOverride` set to the value (`PhotonNetwork.InstantiateRoomObject`, or `Instantiate` alone).

**Who is responsible:** a player currently holding the valuable who carries a doll; if nobody holds it, `lastPlayerGrabbing` (the game remembers the thrower for 3 s). If somebody else holds it, the thrower does not count.

- `RubenDollCharm : Charm` registers the prefab `Valuable Museum RubenDoll`, wear 5%, no cooldown, `DamageMultiplier` and `MoneyMultiplier`.
- `Domain/ArtRules.cs`, `Domain/ArtPool.cs` and `Domain/ArtAttackText.cs` are game-free and unit tested.

## Configuration

| Key | Type | Range | Default | Notes |
|-----|------|-------|---------|-------|
| `DamageMultiplier` | float | 1 to 10 | 3 | `AddSetting`, host-synchronised. |
| `MoneyMultiplier` | float | 0 to 10 | 2 | `AddSetting`, host-synchronised. 0 = no bag. |
| `WearPercent` | float, percent | CharmCore range | 5 | Charged to the doll per boosted hit (times the global wear multiplier). |
| `ArtisticValuables` | string list | n/a | the seven small `Valuable Museum` exhibits (Cool brain, Fish, GoldFish, GoldTooth, SilverFish, Toast, Tooth) and `Valuable Manor Ocarina` | Plain `Bind` in section `Charm.RubenDoll`, read once at startup, only the host's copy is used. |

## Hooks

| Target | Why |
|--------|-----|
| `PhysGrabObjectImpactDetector.OnCollisionStay` (prefix, finalizer) | note an art hit and measure the value it loses |
| `EnemyHealth.Hurt` (prefix) | boost the damage of that hit |
| `EnemyHealth.DeathImpulseRPC` (postfix) | drop the money bag |

Checked, with the members read, by `CharmRubenDoll.Tests/GameContractTests.cs`.

## Decisions

- **The bag drops on death, not on the hit** (owner's decision): hits only add to it.
- **The value is kept per monster** until it dies or the level ends. A monster that despawns alive keeps its total for when it comes back.
- **Any killing blow pays**, including one from another player or weapon.
- **Value is measured on the valuable**, so protection that stops the loss (for example the Diamond) also means no money for that hit; the damage boost and the doll's wear still apply.
- **Wear per boosted hit**, applied after the hit is resolved.
- The effect replaces Patron of Art (less wear for pocketed art), removed before any release.

## Debug mode

Provided by CharmCore: `Debug.DebugMode` (off by default) places the doll on the floor at the start of each level and enables `Charm.LogDebug`. This charm logs each boosted hit (damage before and after, monster health), the value lost and remembered, and each bag dropped.

## Known limits

- Not verified in game: the build, unit tests and contract tests prove the arithmetic and that the members exist, not the patches' behaviour, the bag spawn or multiplayer.
- Only collisions of the valuable with a monster count; the artistic valuables listed are all tiny (mass 0.5), so a strong hit is 8 damage before the boost.
- Monsters the game does not let objects hurt (for example the Tick) are never hit, so they drop nothing.
- Looked up by exact prefab name; a game update that renames a prefab needs a mod update.
- The artistic list is not synchronised; the host's file decides.

## Held description

`RubenDollCharm.Description` returns `Domain/ArtAttackText.Describe`; CharmCore shows it while the valuable is held. Needs a CharmCore build that has `Charm.Description`.

## Runtime hygiene
Checked against `RepoKit/references/runtime-hygiene.md`:
1. Lifetime of references: ok. `ArtPool` and the art cache hold only ids and numbers; both are cleared in `OnLevelEnded`. The current hit holds game objects only for the duration of one collision callback. The static field on the plugin holds the effect object, not a game object.
2. Work frequency: attention. The prefix runs for every collision callback in the level; for everything but a valuable touching a monster it returns after a host check, a field read and a tag comparison.
3. Allocations: ok. Nothing is allocated until art touches a monster; then the doll lookup allocates what `CharmsApi.CarriedBy` allocates, and a `Hit` object, per callback while they touch.
4. UI: not applicable.
5. Patches: three, each exits early and catches its own exceptions.
Not verified in game (build and unit tests only).
