# Charm Tooth

Hearty Bite: while the Tooth is in your pocket, hold a valuable or a small monster and press E to eat it and heal.

> **Everyone in the lobby must install this mod, together with Pockets and CharmCore.** The power changes what your own character can do and its state shows on your inventory slot, so friends without the mods would see an empty slot and be unable to use the pocket.

## How to Use

1. Find the **Tooth** valuable and store it in a free inventory slot with [Pockets](https://thunderstore.io/c/repo/p/OsmarBriones/Pockets/) (grab it, press the slot key).
2. Pick up any valuable, or grab a small monster, and while holding it press **E**. A valuable is eaten bit by bit: you heal 20 health points for every $100 of its value you eat, and it loses exactly that much value. A monster is eaten whole: it dies and you heal as much health as it had. The head the Cleanup Crew sends after you can be eaten too, while it is rolling toward you: it heals 20 health points and never explodes. A bite at full health does nothing.
3. Take the valuable out of the pocket and the power stops.

Not sure what it does? Hold the Tooth and a short description appears at the bottom of the screen.

## Features

- **Hearty Bite:** valuables and small monsters become health. A valuable heals 20 points per $100 of its value, never more than the health you are missing, and loses that value (the game breaks it once it falls under 15% of its original value). A monster is eaten whole and heals as much health as it had. At full health nothing happens and nothing is lost.
- **It costs the Tooth:** each bite wears away 20% of its original value, and a worn-out Tooth breaks. Monsters count as small when the game classes them as very light or light. The Cleanup Crew grows a new head later.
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
- `WearPercent` (default `20`, 0 to 100): share of the Tooth's original value lost on each bite.
- `HealPerHundredDollars` (default `20`, 0 to 100): health points healed for every $100 of a valuable's current value (rounded to a whole number, at least 1). `0` makes eating valuables pointless, so the bite is refused.

Section `Debug`: `DebugMode` (default `false`) places a Tooth on the floor in front of you when a level starts (host or singleplayer) and writes extra log lines. For testing. `SpawnNow` (default `false`, needs `DebugMode`): set it to `true` while a level is running to place one right away; it switches itself back off.

## Issues & Bug Reports
The official way to report issues, suggest improvements, or submit feedback is by opening an issue on the official GitHub repository:
👉 [GitHub Issues](https://github.com/OsmarBriones/REPO-CharmTooth/issues)

## Credits
Developed by **Osmar Briones**
