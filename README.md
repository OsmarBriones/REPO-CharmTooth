# Charm Tooth

Hearty Bite: while the Tooth is in your pocket, hold any valuable and press E to eat it and heal.

> **Everyone in the lobby must install this mod, together with Pockets and CharmCore.** The power changes what your own character can do and its state shows on your inventory slot, so friends without the mods would see an empty slot and be unable to use the pocket.

## How to Use

1. Find the **Tooth** valuable and store it in a free inventory slot with [Pockets](https://thunderstore.io/c/repo/p/OsmarBriones/Pockets/) (grab it, press the slot key).
2. Pick up any valuable and, while holding it, press **E**. You take a bite: you heal 20 health points for every $100 of its value you eat, and the valuable loses exactly that much value. Bite again to keep healing; a valuable with almost nothing left (under 15% of its original value) breaks. The Tooth loses a little of its own value with every bite.
3. Take the valuable out of the pocket and the power stops.

Not sure what it does? Hold the Tooth and a short description appears at the bottom of the screen.

## Features

- **Hearty Bite:** valuables become health. A $500 valuable can heal 100 points in a single bite, or a few points at a time; you only eat what you heal, so at full health nothing happens and the valuable is kept.
- **It costs value:** every bite takes the dollars it healed from the valuable (the same $100 per 20 health points), so you can eat a valuable bit by bit or sacrifice a cheap one. The Tooth also wears away a share of its own value with each bite, and a worn-out Tooth breaks.
- **Everything is configurable:** wear and how much each $100 heals. The host's choices apply to everyone.

## Requirements
- [BepInEx Pack for R.E.P.O.](https://thunderstore.io/c/repo/p/BepInEx/BepInExPack/)
- [Pockets](https://thunderstore.io/c/repo/p/OsmarBriones/Pockets/)
- [CharmCore](https://thunderstore.io/c/repo/p/OsmarBriones/CharmCore/)

## Installation
1. Install through r2modman / Thunderstore Mod Manager (Pockets and CharmCore come with it), or place `CharmTooth.dll` next to `Pockets.dll` and `CharmCore.dll` in `BepInEx/plugins`. **All players need it.**
2. Launch the game once; the configuration file is created inside `BepInEx/config`.

## Configuration
Settings are in `com.osmar.CharmTooth.cfg` inside `BepInEx/config`, section `Charm.Tooth`. The host's choices apply to everyone.

- `Enabled` (default `true`): turn this charm on or off.
- `WearPercent` (default `20`): share of the Tooth's original value lost on each bite.
- `HealPerHundredDollars` (default `20`, 0 to 100): health points healed for every $100 of the valuable's current value. The valuable loses the same amount of value.

Section `Debug`: `DebugMode` (default `false`) places a Tooth on the floor in front of you when a level starts (host or singleplayer) and writes extra log lines. For testing. `SpawnNow` (default `false`, needs `DebugMode`): set it to `true` while a level is running to place one right away; it switches itself back off.

## Issues & Bug Reports
The official way to report issues, suggest improvements, or submit feedback is by opening an issue on the official GitHub repository:
👉 [GitHub Issues](https://github.com/OsmarBriones/REPO-CharmTooth/issues)

## Credits
Developed by **Osmar Briones**
