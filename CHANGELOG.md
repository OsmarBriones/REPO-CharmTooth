# Changelog

## [Unreleased]

### Changed
- Runtime hygiene pass: no static game references, no scene-wide search, level state cleared when the level ends, fewer allocations and less per-frame work. No behaviour change.

### Added
- Holding the Tooth shows what it does at the bottom of the screen, with the settings the host chose.
- Hearty Bite: while the Tooth is pocketed, pressing E with a valuable in hand takes a bite: you heal 20 HP per $100 of its value, never more than the health you are missing, and the valuable loses the same amount of value (it is not destroyed until it falls under 15% of its original value). The Tooth wears 20% per bite.
- The same press on a held small monster (very light or light) eats it whole: it dies and you heal as much health as it had.
- The same press on the head the Cleanup Crew sends (while it spawns or rolls toward you) eats it: you heal 20 HP, the head is switched off and its explosion is cancelled.
- Setting `HealPerHundredDollars` (0 to 100).
- `Debug.DebugMode` (off by default): puts the Tooth on the floor at the start of each level and writes detailed logs.
