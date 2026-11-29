# Changelog

## [Unreleased]

### Changed
- Runtime hygiene pass: no static game references, no scene-wide search, level state cleared when the level ends, fewer allocations and less per-frame work. No behaviour change.

### Added
- Holding the Tooth shows what it does at the bottom of the screen, with the settings the host chose.
- Hearty Bite: while the Tooth is pocketed, pressing E with a food valuable in hand eats it (the host destroys it) and heals 5 HP per $100 of its value; 20% wear per bite.
- Settings `HealPerHundredDollars`, `EatAtFullHealth` and the local `FoodNames` list.
- `Debug.DebugMode` (off by default): puts the Tooth on the floor at the start of each level and writes detailed logs.
