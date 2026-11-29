# Changelog

## [Unreleased]

### Changed
- The power is now Art Attack. It replaces Patron of Art (less wear for pocketed artistic valuables), which was removed before any release.

### Added
- Art Attack: while the Ruben Doll is in your pocket, artistic valuables you swing or throw deal triple damage to monsters (`DamageMultiplier`), and a slain monster drops a money bag worth double the value they lost hitting it (`MoneyMultiplier`). The doll wears `WearPercent` for each boosted hit.
- `ArtisticValuables` list (read at startup, host only) with the small museum exhibits and the Ocarina by default.
- Holding the Ruben Doll shows what it does at the bottom of the screen, with the settings the host chose.
- `Debug.DebugMode` (off by default): puts the Ruben Doll on the floor at the start of each level and writes detailed logs.
