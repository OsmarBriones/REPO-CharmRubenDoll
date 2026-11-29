# Charm Ruben Doll

Art Attack: while the Ruben Doll is in your pocket, your artistic valuables hit monsters much harder, and the monsters you wear down with them drop money when they die.

> **Everyone in the lobby must install this mod, together with Pockets and CharmCore.** The power changes what your own character can do and its state shows on your inventory slot, so friends without the mods would see an empty slot and be unable to use the pocket.

## How to Use

1. Find the **Ruben Doll** valuable and store it in a free inventory slot with [Pockets](https://thunderstore.io/c/repo/p/OsmarBriones/Pockets/) (grab it, press the slot key).
2. Attack a monster with an artistic valuable (swing it or throw it): museum exhibits such as the Fish, Gold Fish, Tooth, Gold Tooth, Silver Fish, Toast or Cool Brain, and the Ocarina. The hit does 3 times its usual damage.
3. As usual, the valuable loses value with every hit. When that monster dies, it drops a money bag worth twice what your art lost on it.
4. Take the Ruben Doll out of the pocket and the power stops.

Not sure what it does? Hold the Ruben Doll and a short description appears at the bottom of the screen.

## Features

- **Art Attack:** artistic valuables you swing or throw deal triple damage to monsters.
- **Cashing in:** every bit of value your art loses against a monster is remembered for that monster. Whoever finishes it off, and however, it drops one money bag worth double. Extract the bag like any other valuable.
- **The usual bags:** the bag is small up to $5,000, medium above that and big above $10,000.
- **It costs the doll:** each boosted hit wears away a share of the doll's own value, and a worn-out doll breaks. Value already remembered on a monster is still paid.
- **Only your attacks:** a teammate's art is not boosted unless they carry a Ruben Doll too.
- **Everything is configurable:** damage, money, wear and which valuables count as art. The host's choices apply to everyone.

## Requirements
- [BepInEx Pack for R.E.P.O.](https://thunderstore.io/c/repo/p/BepInEx/BepInExPack/)
- [Pockets](https://thunderstore.io/c/repo/p/OsmarBriones/Pockets/)
- [CharmCore](https://thunderstore.io/c/repo/p/OsmarBriones/CharmCore/)

## Installation
1. Install through r2modman / Thunderstore Mod Manager (Pockets and CharmCore come with it), or place `CharmRubenDoll.dll` next to `Pockets.dll` and `CharmCore.dll` in `BepInEx/plugins`. **All players need it.**
2. Launch the game once; the configuration file is created inside `BepInEx/config`.

## Configuration
Settings are in `com.osmar.CharmRubenDoll.cfg` inside `BepInEx/config`, section `Charm.RubenDoll`. The host's choices apply to everyone.

- `Enabled` (default `true`): turn this charm on or off.
- `WearPercent` (default `5`): share of the doll's original value lost on each boosted hit.
- `DamageMultiplier` (default `3`, from 1 to 10): how many times more damage an artistic hit deals. `1` means no boost.
- `MoneyMultiplier` (default `2`, from 0 to 10): the money bag is worth this many times the value your art lost. `0` means no bag.
- `ArtisticValuables` (text list): comma-separated names of the valuables that count as art. It is read when the game starts, so restart to apply changes, and only the host's list counts.

Section `Debug`: `DebugMode` (default `false`) places a Ruben Doll on the floor in front of you when a level starts (host or singleplayer) and writes extra log lines. For testing. `SpawnNow` (default `false`, needs `DebugMode`): set it to `true` while a level is running to place one right away; it switches itself back off.

## Issues & Bug Reports
The official way to report issues, suggest improvements, or submit feedback is by opening an issue on the official GitHub repository:
👉 [GitHub Issues](https://github.com/OsmarBriones/REPO-CharmRubenDoll/issues)

## Credits
Developed by **Osmar Briones**
