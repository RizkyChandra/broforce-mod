# Broforce Sandbox

An in-game sandbox / cheat menu for **Broforce** (v1.0.3148, Unity 2017.4.7f1) running
under **MelonLoader v0.5.7** (Mono).

## Features

| Control | Effect |
|---------|--------|
| **F1**  | Toggle the on-screen menu |
| **F2**  | God mode (player heroes take no damage) |
| **F3**  | Infinite lives (lives kept topped up to 99) |
| **F4**  | Infinite specials (special ammo refilled every frame) |
| **F5**  | Always Hero on/off (every spawn becomes your chosen bro) |
| Menu: `< Name >` | Cycle which hero "Always Hero" forces |
| Button: Switch all players to it now | Live-swaps current heroes via `HeroController.ChangeBro` |
| Button: Give $5000 | Adds dollars via `PlayerInventory.AddDollars` |
| Button: All bros steroids | `HeroController.AllBrosUseSteroids()` |
| Button: Spawn facehugger at P1 | `Map.SpawnFaceHugger` above player 1 |

Toggles persist between sessions in `UserData/MelonPreferences.cfg`
(category `BroforceSandbox`). All cheats apply to **all local co-op players**, not just
player 1.

## How it works

- **God mode** — a Harmony patch (`GodModePatch`) over every
  `Damage(int, DamageType, float, float, int, MonoBehaviour, float, float)` override in
  the `TestVanDammeAnim` hierarchy. The prefix skips the original only when
  `__instance.player != null` (true for player heroes, false for mooks), so mooks still
  take damage. As a backstop it also sets `HeroController.forceInvulnerability`.
- **Lives / specials** are enforced per-frame in `OnUpdate` against
  `HeroController.players[]` (clean static API: `SetLives`, `GetPlayerLives`,
  `IsPlaying`; `TestVanDammeAnim.AddSpecialAmmo`/`IsAmmoFull`).
- **Always Hero** sets the static field `HeroController.alwaysChooseHero` each frame.
  `HeroController.GetHeroType` returns that value verbatim (unless it is `None`/`Random`),
  so every spawn/respawn/rescue becomes the chosen `HeroType` (0..51). Setting it back to
  `HeroType.None` restores the normal rescue cycle. "Switch now" additionally calls
  `HeroController.ChangeBro` to swap the live hero immediately. Note: per the game's logic,
  map-`forcedBros`, deathmatch and procedural/hardcore modes still override this.

## Building

No .NET SDK is required — `build.ps1` uses the Roslyn `csc.exe` shipped with Visual
Studio (falls back to the framework `csc`).

```powershell
pwsh -File .\build.ps1
```

This compiles `BroforceSandbox.dll` and copies it into the game's `Mods/` folder.

### Important: target framework

The mod is compiled with `/nostdlib+ /noconfig` against the **game's own .NET 3.5 BCL**
(`Broforce_beta_Data/Managed/mscorlib.dll`, `System.dll`, `System.Core.dll`). This is
required: compiling against the default .NET 4.x BCL makes Roslyn emit constructs the
game's Mono runtime does not have — `System.Array.Empty<T>()` (used for empty `params`
arrays, e.g. every `GUILayout` call) and `IteratorStateMachineAttribute` (on `yield`
iterators) — which throw `MissingMethodException` / `TypeLoadException` at runtime and
break Harmony patching.

## Verifying

Launch `Broforce_beta.exe`; `MelonLoader/Latest.log` should show `1 Mod loaded` and
`Broforce Sandbox loaded. Press F1 for the menu.` with no `ERROR` lines. In a level,
press F1 and toggle the cheats.
