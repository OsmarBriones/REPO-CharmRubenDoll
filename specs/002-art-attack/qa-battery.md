# QA battery: Art Attack (CharmRubenDoll)

Deploy: Pockets, CharmCore and CharmRubenDoll are in the r2modman `Debug` profile (compare hashes with the builds). Restart the game first.

## Quick start with debug mode
Set `DebugMode = true` in the `Debug` section of `BepInEx/config/com.osmar.CharmRubenDoll.cfg` (off by default). When a level starts, a Ruben Doll is placed on the floor about 2.5 m in front of you; the log then also shows the detailed lines. Any level works. To get another one at any moment, set `SpawnNow = true` in the same section while a level is running.

## Single player
- [ ] Log shows `Charm registered: Ruben Doll - Art Attack` and `CharmRubenDoll 1.0.0 loaded!`, with no Harmony errors.
- [ ] Doll pocketed, hit a monster by swinging an artistic valuable (for example a Fish): the log shows the damage boosted to 3 times, the value lost, and the doll loses 5%.
- [ ] Throw an artistic valuable into a monster: same result.
- [ ] Without the doll, or with a non-artistic valuable: no boost, no log line, no bag.
- [ ] Hitting does not drop a bag; killing the monster drops exactly one, near it, worth 2 times the total lost (compare with the log).
- [ ] Finish the monster with a gun or another object after art hits: the bag still drops.
- [ ] A valuable destroyed by the hit counts everything it was worth.
- [ ] A total above $5,000 gives the medium bag, above $10,000 the big one.
- [ ] The bag can be carried and extracted; its value counts.
- [ ] A monster that comes back after dying starts from zero.
- [ ] Doll broken by its own wear: later hits are normal.

## Held description
- [ ] Hold the Ruben Doll: the name and description appear at the bottom, readable, not covering the inventory slots; they fade when you let go.
- [ ] Change the settings it mentions on the host: the sentence follows.

## Settings
- [ ] `DamageMultiplier = 1`: normal damage, the bag still drops. `MoneyMultiplier = 0`: boost, no bag.
- [ ] Add another valuable to `ArtisticValuables` and restart: it now counts. Empty list: nothing counts.
- [ ] Charm `Enabled = false` or CharmCore `Enabled = false`: no effect and no wear.

## Multiplayer (host and client)
- [ ] A client carries the doll and hits a monster: damage boosted, doll worn, one bag, same value on both machines.
- [ ] A client throws the valuable: it counts for the client.
- [ ] Host without the doll, client with it, host swings the art: no boost.
- [ ] Host settings override the client's.

Log patterns: `Charm registered`, `Art Attack`, `threw`, `could not`, `Exception`.
