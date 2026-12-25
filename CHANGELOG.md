# Changelog

All notable changes to **Plants vs. Zombies Fusion - Mods** are documented here.

> **For maintainers:** Before pushing a new `vX.Y.Z` tag, add a matching `## [vX.Y.Z] - YYYY-MM-DD` section below. GitHub Actions automatically uses that section as the GitHub Release notes.

## [Unreleased]

### Added
- *(Nothing yet)*

### Fixed
- *(Nothing yet)*

## [v1.5.0] - 2026-12-25

> **Game Compatibility:** Built for **PvZ Fusion v4.1+** (MelonLoader v0.7.4 / .NET 6).
> Still playing an older PvZ Fusion version (< v4.1)? Download **[v1.3.0](https://github.com/DeM3n/PvZ_fusion_mods/releases/tag/v1.3.0)** instead.

### Added
- **Affinity HUD TFT (`v1.1.1`):** New mod replacing the plain text Investment Mode affinity banner with a Teamfight Tactics style display on the left side of the screen:
  - Five badge tiers across inactive gray, bronze, silver, gold, and animated prismatic diamond for the highest threshold.
  - Dedicated monochrome icons for all 18 Investment Mode affinities packed inside `AffinityHudTFT.dll`.
  - Hover panel displaying the affinity name, unlocked count over maximum count, summary line, per-threshold effects from game data, and a grid of unlocked and locked plant icons.
  - Collapse toggle to a single hexagon column, bottom arrow pagination, and dedicated screen space overlay rendering above lawn plants and seed card labels.
  - Configurable scale, position, row limit, collapse state, and visual options in `UserData/MelonPreferences.cfg` under `[AffinityHudTFT]`.

## [v1.4.0] - 2026-12-21

> **Game Compatibility:** Built for **PvZ Fusion v4.1+** (MelonLoader v0.7.4 / .NET 6).
> Still playing an older PvZ Fusion version (< v4.1)? Download **[v1.3.0](https://github.com/DeM3n/PvZ_fusion_mods/releases/tag/v1.3.0)** instead.

### Fixed (PvZ Fusion v4.1 Compatibility)
- **Charmatron Auto Feed (`v1.0.10`):** Updated `BoardEntity.plantArray` → `BoardEntity.plants` to fix the per-frame crash on PvZ Fusion v4.1.
- **Titan Angler Maw Fix (`v1.2.6`):** Updated `UltimateBigChomper.Update` → `UltimateBigChomper.Tick` hook and migrated `BoardEntity.plantArray` → `BoardEntity.plants` for devour AoE heal/shield and Full-Board Lumos.
- **Laser Pumpkin Omni Inherit (`v1.2.3`):** Updated `BoardEntity.plantArray` → `BoardEntity.plants` in `Samer()` conversion and `StartNextRound()` hooks.

### Improved (Anti-Spam Error Guards)
- **All 4 Mods (`CharmatronAutoFeed v1.0.10`, `UltimateBigChomperFix v1.2.6`, `LaserPumpkinOmniInherit v1.2.3`, `SynergyIconPreview v1.1.2`):** Added `[MethodImpl(NoInlining)]` compatibility circuit breakers and once-only error logging so future game updates never spam `Latest.log` or lag the game.

## [v1.3.0] - 2026-12-14

> **Game Compatibility:** Last release for **PvZ Fusion < v4.1**.

### Added
- **Laser Pumpkin Omni Inherit (`v1.2.1`):** New mod allowing **Laser Pumpkin** (`UltimatePumpkin`) and **Chaser Pumpkin** (`CherryUltimatePumpkin`) to inherit **Omni Pumpkin**'s (`IFVPumpkin`) two Odyssey modifiers:
  - Magnetic System **"Counts as 2"** (`磁能科技`).
  - **On-Entry Magnetic Shield** (`磁力护盾`) plus preserving existing shield when converted by `Samer()`.
- Completed reverse-engineering anatomy docs for all 28/28 Ultimate Plants.

## [v1.2.2] - 2026-12-11

### Fixed
- **Synergy Icon Preview (`v1.1.1`):** Fixed leftover placeholder `EndoFlame` preview remaining behind dual-plant icons in the Odyssey Shop (`TravelStoreWindow`).

## [v1.2.1] - 2026-12-10

### Fixed
- **Titan Angler Maw Fix (`v1.2.4`):** Improved Odyssey modifier detection so `RangeMultiplier` activates reliably across Odyssey, Sandbox, and Custom Levels.

## [v1.2.0] - 2026-12-09

### Added
- **Synergy Icon Preview (`v1.1.0`):** New mod replacing the placeholder `EndoFlame` icon on all 11 Odyssey Synergy Modifiers with live side-by-side previews of both paired plants in the Almanac, Odyssey Shop, Buff Selection, and Look Modifiers menus.
- Added startup compatibility self-checks for all mods and the `tools/check-compat.ps1` verification tool.

### Changed
- **Titan Angler Maw Fix:** Set default `DevourHealScale` to `0.02` (2% of swallowed zombie HP).

## [v1.1.0] - 2026-12-08

### Added
- **Titan Angler Maw Fix & Rework (`v1.2.1`):** New mod adding `+4,000` base Max HP, innate 6×5 Devour AoE Heal/Cursed-cleanse/Overheal-to-Shield (50% Max HP cap), 2× range modifier fix, and Full-Board Lumos upgrade.

### Fixed
- **Titan Angler Maw Fix (`v1.2.1`):** Fixed crash caused by patching `DieEventMustExecute` and refined shield cap & Cursed cleansing priority.
- **Charmatron Auto Feed (`v1.0.7`):** Hardened lifecycle null checks and runtime symbol resolution.

## [v1.0.6] - 2026-11-17

### Added
- **Charmatron Auto Feed (`v1.0.6`):** Initial release — automatically feeds dropped metallic buckets/helmets to Charmatron up to Level 2 (or Level 3 with its Odyssey modifier unlocked).
- Multi-mod repository structure and automated GitHub Actions release packaging.
