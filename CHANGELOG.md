# Changelog

This file records changes to the Plants vs. Zombies Fusion mods.

Before pushing a new `vX.Y.Z` tag, add a matching `## [vX.Y.Z], YYYY-MM-DD` section below. GitHub Actions copies that section into the GitHub Release notes.

## [Unreleased]

### Deprecated
- **Laser Pumpkin Omni Inherit.** Moved `LaserPumpkinOmniInherit` to `archived/LaserPumpkinOmniInherit/` and removed it from `PvZ_fusion_mods.sln`, `build.bat`, `tools/CheckCompat.cs`, and future GitHub Release packages. Current PvZ Fusion versions already include Omni Pumpkin modifier inheritance in the base game, so shipping this mod in new bundles is redundant and risks stacking duplicate magnetic count or shield effects. Players on older game versions can still download the DLL from [v1.7.0](https://github.com/DeM3n/PvZ_fusion_mods/releases/tag/v1.7.0) or [v1.3.0](https://github.com/DeM3n/PvZ_fusion_mods/releases/tag/v1.3.0).

## [v1.7.0], 2027-01-01

This release targets PvZ Fusion v4.1 and newer on MelonLoader v0.7.4 and .NET 6. Players on game versions older than v4.1 should download [v1.3.0](https://github.com/DeM3n/PvZ_fusion_mods/releases/tag/v1.3.0).

### Added
- **Ultimate Portal Sniper Fix v1.0.1.** This mod fixes two vanilla bugs in `UltimatePortalSniper` that drop combo shots and lock invincible zombies in stasis.
  - **Combo overkill and dropped hits.** After 8 shots from other slow `SniperPea` plants reset `Plant.attributeCount` to 0, `PortalSniper.Shoot1` runs after a 0.233 second animation delay and stops its 6-hit loop as soon as `targetZombie` dies or becomes null. Before `Shoot1` begins, the mod replaces any dead, null, or invincible target. If a target dies during the volley, the mod retargets the remaining hits onto live zombies until all 6 hits fire. Each retargeted hit advances `SniperPea.attackCount` toward the 1,000,000 damage headshot and respects Odyssey modifiers `UltiBuff.50` and `UltiBuff.51`.
  - **Invincible stasis soft-lock.** `PortalSniper.AttackZombie` applies 4 seconds of `EffectType.Portal` stasis on every hit. When a zombie enters an invincible animation state such as `Paper_losePaper` on Newspaper or DoomPaper zombies, repeated hits freeze the animation so the zombie never leaves invincibility and never takes damage. The mod blocks `Zombie.SetPortaled` and removes active `EffectType.Portal` whenever a zombie enters an invincible state or takes 0 combined health and armor damage.
  - **Invincible target skip.** `UltimatePortalSniper` skips zombies in known invincible states inside `SniperPea.SearchUniqueZombie`, `SniperPea.SearchZombie`, and mid-combo hits. The mod skips any zombie that takes 0 real damage for 1.5 seconds. The skip ends early as soon as the zombie changes to a non-invincible status.
  - Players can configure each fix under `[UltimatePortalSniperFix]` in `UserData/MelonPreferences.cfg`.
- **Investment Affinity Expanded v1.1.0.** Seventeen vanilla affinities except Magnetrons gain 1 expanded capstone threshold matched to the expanded plant pool. Cold Core threshold 3 adds a 25 percent global damage boost, 15 percent global damage reduction, and a 20 second Glacial Pulse.
- **Affinity HUD TFT v1.2.0.** Any threshold above the vanilla maximum uses the sixth tier Imperial Jade badge. Imperial Jade sorts above diamond and animates rotating crystal refraction with corner stars and drifting motes.

### Fixed
- **Investment Affinity Expanded v1.1.0.** Overchargers now detects `UltimatePortalSniper` 6-hit combos by tracking the `Plant.attributeCount` reset in `PortalSniper.OnPlantShoot` and consuming it when `PortalSniper.Shoot1` fires 0.233 seconds later. The mod also stops double damage scaling on echoed `UltimatePortalSniper` strikes.

## [v1.6.0], 2026-12-28

This release targets PvZ Fusion v4.1 and newer on MelonLoader v0.7.4 and .NET 6. Players on game versions older than v4.1 should download [v1.3.0](https://github.com/DeM3n/PvZ_fusion_mods/releases/tag/v1.3.0).

### Added
- **Investment Affinity Expanded v1.0.0.** This mod assigns Investment Mode affinities to 35 missing Odyssey plants across existing affinities 1 through 18. It also enforces SP Evolution unlock checks for all 10 SP plants and adds custom affinity 19 Overchargers.
  - Players can toggle each expansion group under `[InvestmentAffinityExpanded]` in `UserData/MelonPreferences.cfg`. The four groups cover 6 SP variants, 7 sub-species, 8 Strong-Ultimate plants, and 14 Weak-Ultimate plants.
  - All 10 SP plants in `TravelDictionary.SpPlants` require their SP Evolution unlock from `AdvBuff 7000` through `7004` before they count toward an affinity.
  - Custom affinity 19 Overchargers includes `UltimateCactus`, `UltimateCattail`, `UltimateIceDoom`, `UltimateHelmetGatling`, and `UltimatePortalSniper` with thresholds at 2, 3, and 5 plants. Reaching those thresholds grants a 35 percent, 65 percent, or 100 percent chance to trigger a second consecutive ability cast. The same thresholds add a 30 percent, 60 percent, or 100 percent ability damage bonus.
  - `InvestmentAffinityExpanded` registers `OverchargersSynergyData` as a native Il2Cpp subclass of `BaseSynergyData` through `ClassInjector`. The mod does not patch empty virtual stubs in `GameAssembly.dll`.
- **Affinity HUD TFT v1.1.2.** The display names custom affinity 19 as `Overchargers`. It packs a 96 by 96 monochrome twin-lightning icon into `affinity-icons.bin` as icon 19.
- **Compatibility checks and documentation.** `tools/CheckCompat.cs` checks all `InvestmentAffinityExpanded` hooks and plant types. `docs/investment-affinity-expansion-plan.md` records the expanded roster and Overchargers rules. `tools/WeakUltiDumper/WeakUltiDumper.cs` v1.0.4 waits for all 18 vanilla `TravelMgr.SynergysData` entries before writing its dump.

## [v1.5.0], 2026-12-25

This release targets PvZ Fusion v4.1 and newer on MelonLoader v0.7.4 and .NET 6. Players on game versions older than v4.1 should download [v1.3.0](https://github.com/DeM3n/PvZ_fusion_mods/releases/tag/v1.3.0).

### Added
- **Affinity HUD TFT v1.1.1.** This mod replaces the plain text affinity banner in Investment Mode with a Teamfight Tactics style display on the left side of the screen.
  - Each row shows a hexagon badge that progresses through inactive gray, bronze, silver, gold, and animated prismatic diamond for the highest threshold.
  - All 18 Investment Mode affinities use dedicated monochrome icons packed inside `AffinityHudTFT.dll`.
  - Hovering over a row opens a panel. The panel displays the affinity name, the unlocked count over the maximum count, a summary line, every threshold effect from game data, and a grid of unlocked and locked plant icons.
  - The top toggle collapses the display to a single hexagon column, and bottom arrows switch between pages. A dedicated screen space overlay renders the display above lawn plants and seed card cost numbers.
  - Players can configure scale, offset, row limit, collapse state, and animation options under `[AffinityHudTFT]` in `UserData/MelonPreferences.cfg`.

## [v1.4.0], 2026-12-21

This release targets PvZ Fusion v4.1 and newer on MelonLoader v0.7.4 and .NET 6. Players on game versions older than v4.1 should download [v1.3.0](https://github.com/DeM3n/PvZ_fusion_mods/releases/tag/v1.3.0).

### Fixed
- **Charmatron Auto Feed v1.0.10.** The mod migrates `BoardEntity.plantArray` to `BoardEntity.plants` to fix the per-frame crash on PvZ Fusion v4.1.
- **Titan Angler Maw Fix v1.2.6.** The mod moves its hook off `UltimateBigChomper.Update` onto `UltimateBigChomper.Tick`. It also migrates `BoardEntity.plantArray` to `BoardEntity.plants` for devour area healing, shield conversion, and full-board Lumos.
- **Laser Pumpkin Omni Inherit v1.2.3.** The mod migrates `BoardEntity.plantArray` to `BoardEntity.plants` inside the `Samer` conversion and `StartNextRound` hooks.

### Improved
- **Compatibility guards across four mods.** `CharmatronAutoFeed` v1.0.10, `UltimateBigChomperFix` v1.2.6, `LaserPumpkinOmniInherit` v1.2.3, and `SynergyIconPreview` v1.1.2 add `[MethodImpl(NoInlining)]` compatibility circuit breakers and once-only error logging so future game updates do not flood `Latest.log` or slow down the game.

## [v1.3.0], 2026-12-14

This is the last release for PvZ Fusion versions older than v4.1.

### Added
- **Laser Pumpkin Omni Inherit v1.2.1.** This mod lets Laser Pumpkin and Chaser Pumpkin inherit both Odyssey modifiers from Omni Pumpkin. The affected types are `UltimatePumpkin`, `CherryUltimatePumpkin`, and `IFVPumpkin`.
  - Each connected Laser Pumpkin or Chaser Pumpkin adds one extra `magnetCount` under the `磁能科技` modifier so it counts as two.
  - Each Laser Pumpkin or Chaser Pumpkin triggers the `磁力护盾` on-entry shield, and conversion in `Samer` preserves the existing shield from Omni Pumpkin.
- **Ultimate plant documentation.** Reverse-engineering reference files now cover all 28 Ultimate Plants.

## [v1.2.2], 2026-12-11

### Fixed
- **Synergy Icon Preview v1.1.1.** The mod removes the leftover placeholder `EndoFlame` preview behind dual-plant icons in the Odyssey Shop window `TravelStoreWindow`.

## [v1.2.1], 2026-12-10

### Fixed
- **Titan Angler Maw Fix v1.2.4.** The mod updates Odyssey modifier detection so `RangeMultiplier` activates in Odyssey, Sandbox, and Custom Levels.

## [v1.2.0], 2026-12-09

### Added
- **Synergy Icon Preview v1.1.0.** This mod replaces the placeholder `EndoFlame` icon on all 11 Odyssey Synergy Modifiers with live side-by-side previews of both paired plants in the Almanac, Odyssey Shop, Buff Selection, and Look Modifiers menus.
- **Compatibility verification.** All mods now run startup hook checks, and `tools/check-compat.ps1` verifies every hook against `Assembly-CSharp.dll`.

### Changed
- **Titan Angler Maw Fix.** Default `DevourHealScale` is now `0.02`, equal to 2 percent of the swallowed zombie health.

## [v1.1.0], 2026-12-08

### Added
- **Titan Angler Maw Fix and Rework v1.2.1.** This mod adds 4,000 base max health, fixes the double range modifier, and expands the Lumos upgrade to the whole board. It also adds an innate 6 by 5 tile devour area heal that cleanses Cursed and converts leftover healing to shield up to 50 percent of max health.

### Fixed
- **Titan Angler Maw Fix v1.2.1.** The mod removes the crashing `DieEventMustExecute` patch and corrects shield capping and Cursed cleansing order.
- **Charmatron Auto Feed v1.0.7.** The mod tightens lifecycle null checks and runtime symbol resolution.

## [v1.0.6], 2026-11-17

### Added
- **Charmatron Auto Feed v1.0.6.** This initial release collects dropped metallic buckets and helmets and feeds them to Charmatron up to Level 2, or Level 3 when its Odyssey modifier is unlocked.
- **Repository setup.** The repository now uses a multi-mod layout with GitHub Actions release packaging.
