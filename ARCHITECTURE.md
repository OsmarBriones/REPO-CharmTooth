# CharmTooth Architecture

A Charm mod (layer 3 of the PocketCharms family): one valuable, one power. It depends on **Pockets** (storage) and **CharmCore** (registry, wear, cooldown display, host settings, debug mode).

## The power: Hearty Bite

While the Tooth is pocketed, pressing E while holding any valuable or a small monster takes a bite. A valuable loses the value the owner healed (the game destroys it under 15% of its original value); a monster is eaten whole and the host heals the owner with its health.

- `ToothCharm : Charm` registers the prefab name `Valuable Museum Tooth`, the defaults (wear 20%, no cooldown) and any extra host-synced settings.
- `HeartyBite` (a `MonoBehaviour` on the plugin object, owner side) polls `SemiFunc.InputDown(InputKey.Interact)` while `Charm.IsActive`. The held object is `PhysGrabber.instance.grabbedPhysGrabObject` while `PhysGrabber.grabbed`. It needs a `ValuableObject` (or a small monster, see below), computes the heal from its current value and the missing health (`HealMath.HealAmount`, nothing when full), then sends `SendToHost("eat", key, healed)`, calls `Charm.TryUse()` (wear) and `PlayerHealth.Heal(amount, true)`. A short-lived set of bitten keys (0.5 s) stops a double press from healing twice from the same, not yet updated, value.
- `Net/BiteHost` (host side, self-contained so Gold Tooth can mirror it) handles `OnHostRequest`: it finds the valuable (Photon view id in multiplayer; the sender's held valuable alone, where view ids are 0), checks it is not dead, not pocketed (`PocketsApi.IsPocketed`) and in the sender's `PhysGrabObject.playerGrabbing`; then it computes the value the healed health is worth (`HealMath.ValueEaten`, with the host's rate) and calls `PhysGrabObjectImpactDetector.Break(value, position, breakLevelLight, true)`, the game's own routine: the value drops on every machine, the loss number floats up, and under 15% of the original value the game destroys the valuable.
- `Domain/HealMath` (heal amount, value eaten) is game-free and unit tested.

## Small monsters

`SmallMonsters.HealthOf` accepts a held object that has an `EnemyRigidbody` whose `Enemy.Type` is `VeryLight` or `Light` and whose `EnemyHealth` is alive. The owner only checks that some health is missing, sends `SendToHost("eat", key, 0)` and wears the Tooth; it does not heal. The host (`BiteHost.EatMonster`) reads `EnemyHealth.healthCurrent` (only the host knows it), kills the monster with `EnemyHealth.Hurt(1000000, ...)` (the large number beats any damage resistance) and heals the sender with `PlayerHealth.HealOther(health, true)`, which reaches the owner's machine. If the monster is still alive after the hit the sender is not healed.

## Bomb thrower head

Players know this enemy as the Cleanup Crew; `EnemyBombThrower` is its internal name in the game code.

`BombHeads.EdibleHead` accepts a held object that has an `EnemyBombThrowerHead` whose `currentState` is `Spawn` or `Active` (not `Disabled` or `Explode`). The head is the ball the Bomb Thrower detaches and sends after the players; it explodes after a few seconds. The owner heals a fixed 20 HP (`HeadHeal`, limited by the missing health) and sends `SendToHost("eat", key, amount)`; the host makes the sender let go (`PhysGrabber.OverrideGrabRelease`) and calls `EnemyBombThrowerHead.UpdateState(State.Disabled)`, which the game replicates to everyone. The thrower grows a new head later. The amount sent is ignored for a head.

## Settings

| Setting | Type | Range | Default | Notes |
|---|---|---|---|---|

No cooldown. Heal = value / 100 * rate, rounded half up, at least 1 when both are above 0, never more than the health the player is missing. Value eaten = healed * 100 / rate, rounded up, never more than the valuable has.

## Decisions

- The valuable is not destroyed: the bite uses the game's break routine with a forced loss, so eating shows the usual floating loss number and a nearly eaten valuable breaks by the game's own 15% rule. Any valuable can be eaten; there is no food list.
- The owner heals and wears locally and does not wait for the host: health is owner-only. If the host rejects a request (modified client, race), the owner has healed for nothing; the host is the authority on the valuable only.
- At full health, with a valuable worth 0 or with a rate of 0 nothing happens and nothing is lost: the heal (and so the cost) is 0.
- The host does not trust the heal amount beyond its own rate: it takes at most what that amount is worth, never more than the valuable has.

## Game members used

`SemiFunc.InputDown`, `InputKey.Interact`, `PlayerController.InputDisableTimer`, `PhysGrabber.instance/grabbed/grabbedPhysGrabObject/OverrideGrabRelease`, `PhysGrabObject.playerGrabbing/dead/photonView/impactDetector`, `PhysGrabObjectImpactDetector.Break/breakLevelLight`, `ValuableObject.dollarValueCurrent`, `PlayerAvatar.instance/playerHealth/physGrabber/isDisabled`, `PlayerHealth.health/maxHealth/Heal`. Checked by `CharmTooth.Tests/GameContractTests.cs`.

## Debug mode

Provided by CharmCore: the `Debug.DebugMode` setting (off by default) places the valuable on the floor at the start of each level and enables `Charm.LogDebug` output.

## Known limits

- Looked up by exact prefab name; a game update that renames the prefab needs a mod update. 
- E may also be used by other things (other mods, an item the player holds); the bite triggers only with a valuable in hand.
- Not verified in game: the E press while holding, the host release plus destroy of a held valuable for a remote client, and the heal effect.

## Held description

`ToothCharm.Description` returns `Domain/HeartyBiteText.Describe`; CharmCore shows it while the valuable is held. Needs a CharmCore build that has `Charm.Description`.

## Runtime hygiene

Checked against `RepoKit/references/runtime-hygiene.md`, item by item (not verified in game; build and unit tests only).

1. Lifetime of references: fixed. The static `BiteHost.Pending` dictionary (held `PhysGrabObject`s) is removed. Alone, the host now resolves the key by comparing it with the sender's held valuable (the request is only valid for the held one anyway); in multiplayer it uses `PhotonView.Find`. The recently-eaten state moved from the `HeartyBite` component to `ToothCharm.Recent` (ids and times only) and is cleared in `OnDeactivated` and `OnLevelEnded`.
2. Work frequency: `Update` returns at once while the charm is inactive, and the "recently eaten" prune now runs only on an E press instead of every frame. ok otherwise (no scans).
3. Allocations: fixed. `RecentKeys.Prune` reuses a buffer instead of allocating a list. Debug lines that interpolate strings are guarded with a debug-mode check. No LINQ, `Find...` or new collections in per-frame code.
4. UI: not applicable, this mod touches no UI.
5. Patches: not applicable, this mod has no Harmony patches.
