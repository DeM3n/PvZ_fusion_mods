# Plants vs. Zombies Fusion - Modding Documentation (Developers)

This directory contains technical reverse-engineering documentation, API references, and build instructions for **Plants vs. Zombies Fusion** built on **Unity Il2Cpp**.

> Looking to download and use the mods? Return to the **[Player Guide](../README.md)**.

---

## Technical Documentation Suite

The documentation suite provides technical references for reverse engineering and developing mods targeting the game using **MelonLoader** (.NET 6.0):

1. **[01. Environment Setup & Reverse Engineering](01-getting-started.md)**
   * Architectural analysis of the Unity Il2Cpp runtime.
   * Restoring interop assemblies from `MelonLoader/Il2CppAssemblies/`.
   * Inspecting internal classes and methods with DnSpy / ILSpy.
   * Project configuration for .NET 6.0 Class Libraries.

2. **[02. Game Architecture & Il2Cpp Interop](02-game-architecture.md)**
   * Native C++ memory representation and managed proxy objects.
   * Strict type casting conventions: `TryCast<T>()` versus managed `as`.
   * Accessing match state via the `Board.Instance` singleton.
   * Entity lifecycle validation (`dying`, `waitingDestory`).
   * Framerate preservation via tick rate throttling (4 Hz) and attribute caching.

3. **[03. Ultimate Plant Series & Modifier System](03-ultimate-plants-and-modifiers.md)**
   * Complete reference catalog of the Ultimate plant series across all evolution trees.
   * Assembly code names mapped to in-game plant identities.
   * Travel Mode modifier query system: `Lawnf.TravelUltimate((UltiBuff)id)` and 28-plant index mapping table.

4. **[04. Auxiliary Systems: Zombies, Buckets & Lawnf Utilities](04-other-entities.md)**
   * Zombie hierarchy: `Zombie` class, `ZombieType` enumeration, health, and status effects.
   * Dropped metallic items: `Bucket` class, `BucketType`, `UseItem()`, and `AutoStorage()`.
   * Central static utility functions in `Lawnf`.

5. **[05. Synergy Modifiers & Trait Synergy Architecture](05-synergy-modifiers.md)**
   * 2-Plant Odyssey Synergy Modifiers (`AdvBuff` / `BaseBuff<AdvBuff>`), prerequisite checks (`TravelMgr`), shop pricing (`TravelStore`), and runtime ID dumper snippets.
   * Distinction from the 18-trait `SynergyManager` / `SynergyType` system (`BaseSynergyData`).

6. **[06. Weak-Ultimate Plant Series & `AdvBuff` Modifiers](06-weak-ultimate-plants-and-modifiers.md)**
   * Complete index of the 26 non-shop Odyssey (**Weak-Ultimate**) plant lines (`AdvBuff 0..51`) and 5 SP Evolution unlocks (`AdvBuff 7000..7004`), verified against Game v4.1.
   * Per-plant entity anatomy under **[Weak-Ultimate Plant Anatomy (`docs/weak-ultimate-plants/`)](weak-ultimate-plants/README.md)** (indexed `00`–`25`, 26/26 documented).

7. **[07. Investment Mode Affinities and Missing-Plant Gap Audit](07-investment-affinities-and-gaps.md)**
   * Complete Game v4.1 catalog of all 18 `SynergyType` Investment Mode Affinities (`SynergyManager._plantSynergies`, 74 registered plants up to `PlantType 977`).
   * Full audit of all 38 Strong-Ultimate, Weak-Ultimate, and SP entities missing Affinities.
   * Finalized expansion roster and custom affinity 19 specification in **[Investment Mode Affinity Expansion Plan](investment-affinity-expansion-plan.md)**.

8. **[Ultimate Plant Entity Anatomy (`docs/ultimate-plants/`)](ultimate-plants/README.md)**
   * Per-plant decompiled class signatures from `Assembly-CSharp.dll`, inheritance hierarchies, and internal mechanics breakdowns for all 28 shop-unlocked Strong-Ultimate plants (indexed `00`–`27`, 28/28 documented).

---

## Mod Catalog (Technical)

This repository is structured as a multi-project solution (`../PvZ_fusion_mods.sln`) to maintain independent mod modules:

* **[Charmatron Auto Feed (`src/CharmatronAutoFeed`)](../src/CharmatronAutoFeed/CharmatronAutoFeed.cs):**
  * *Version:* 1.0.10 (Author: DeM3n).
  * *Description:* Automatically locates and feeds metallic items (e.g., buckets) to Charmatron (`UltimateHypno`) instances requiring charge.
  * *Implementation:* Implements 4 Hz tick throttling, lifecycle null-checking, startup symbol self-check, once-only compatibility circuit breaker, and Modifier 19 detection to dynamically enforce Level 2 versus Level 3 saturation limits.
* **[UltimateBigChomper Fix (`src/UltimateBigChomperFix`)](../src/UltimateBigChomperFix/UltimateBigChomperFix.cs):**
  * *Version:* 1.2.6 (Author: DeM3n).
  * *Description:* Fixes the bugged 2× range modifier, upgrades the 5×5 Lumos modifier to full-board, adds `+4000` base `maxHealth`, and adds an innate AoE devour heal/Cursed-cleanse/shield passive.
  * *Implementation:* Uses Harmony `Prefix`/`Postfix` hooks on `PlantDataManager.Init`, `UltimateBigChomper.Chomp`, `UltimateBigChomper.Tick`, `BigChomper.ChompRange`, and `CreatePlant.AdjustLightLevel`, with startup self-checks and per-feature compatibility circuit breakers.
* **[Synergy Icon Preview (`src/SynergyIconPreview`)](../src/SynergyIconPreview/SynergyIconPreview.cs):**
  * *Version:* 1.1.2 (Author: DeM3n).
  * *Description:* Replaces the default `EndoFlame` preview on all 11 Odyssey Synergy Modifiers (`AdvBuff 3000`–`3010`) with side-by-side live previews of both paired plants.
  * *Implementation:* Hooks `TravelStoreWindow`, `AlmanacBuffMenu`, `TravelBuffOptionButton`, and `TravelLookBuff`, with automatic scale/bounds-based spacing, runtime combo-buff drift detection, and once-only compatibility guards.
* **[Laser Pumpkin Omni Inherit (`src/LaserPumpkinOmniInherit`)](../src/LaserPumpkinOmniInherit/LaserPumpkinOmniInherit.cs):**
  * *Version:* 1.2.3 (Author: DeM3n).
  * *Description:* Lets Laser Pumpkin (`UltimatePumpkin`) and Chaser Pumpkin (`CherryUltimatePumpkin`) inherit Omni Pumpkin's (`IFVPumpkin`) Odyssey modifiers (Magnetic System count-as-2 and On-Entry Magnetic Shield + shield preservation on `Samer()`).
  * *Implementation:* Hooks `MagnetSystem.MagnetSystemUpdate`, `TravelMgr.GetNormalBuff`/`RemoveNormalBuff`, `SuperPumpkin.Start`, `UltimatePumpkin.Samer`, and `Board.StartNextRound`, with once-only compatibility guards.
* **[Affinity HUD TFT (`src/AffinityHudTFT`)](../src/AffinityHudTFT/AffinityHudMod.cs):**
  * *Version:* 1.1.2 (Author: DeM3n).
  * *Description:* Replaces the plain text Investment Mode affinity banner with a left-side Teamfight Tactics style display, hover plant grid, and 19 monochrome icons packed in `affinity-icons.bin`.
  * *Implementation:* Hooks `SynergyDisplay.Start`, `SynergyDisplay.UpdateText`, `SynergyDisplay.OnPointerClick`, `SynergyNode.InitNode`, and `SynergyManager.UpdateActiveSynergies`.
* **[Investment Affinity Expanded (`src/InvestmentAffinityExpanded`)](../src/InvestmentAffinityExpanded/InvestmentAffinityExpandedMod.cs):**
  * *Version:* 1.0.0 (Author: DeM3n).
  * *Description:* Registers 35 missing Odyssey plants into affinities 1 through 18, gates all 10 SP plants behind their SP Evolution unlock (`AdvBuff 7000` through `7004`), and adds custom affinity 19 Overchargers for 5 ability-driven Ultimate plants.
  * *Implementation:* Registers `OverchargersSynergyData` via `ClassInjector`, hooks `SynergyManager.InitializePlantSynergies`, `SynergyManager.UpdateActiveSynergies`, and `SynergyManager.GetAllSynergyTypes`, and hooks per-plant ability methods on `UltimateCactus`, `UltimateCattail`, `UltimateIceDoom`, `SuperSnowGatling`, `PortalSniper`, and `Zombie.TakeDamage`.

---

## Build Instructions

### Method 1: Local Batch Script
Run the automated build script from the repository root:
```cmd
build.bat
```

### Method 2: .NET CLI
Compile the entire solution in Release configuration:
```bash
dotnet build PvZ_fusion_mods.sln -c Release
```
Compiled output assemblies are placed in `src/<ModName>/bin/Release/<ModName>.dll`.

---

## Contributing

The catalog in [03-ultimate-plants-and-modifiers.md](03-ultimate-plants-and-modifiers.md) maintains `[TBD]` markers for unverified localized in-game names and travel mode modifier mappings. Contributions refining these entries or adding new mod modules are welcome via pull requests.
