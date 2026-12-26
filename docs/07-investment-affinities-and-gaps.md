# Technical Documentation: Investment Mode Affinities & Missing-Plant Gap Audit

This document catalogs the **18 Investment Mode Affinities** (`Il2Cpp.SynergyType` `1`–`18`) in **Plants vs. Zombies Fusion (Game v4.1)**, audited directly from a live runtime dump (`SynergyDump.json`, generated locally via [WeakUltiDumper.cs](../tools/WeakUltiDumper/WeakUltiDumper.cs)) of `SynergyManager._plantSynergies` and `SynergyManager.GetAllPlantsBySynergy(...)`.

It specifically identifies every **Strong-Ultimate** (shop-unlocked, 28 lines) and **Weak-Ultimate** (non-shop Odyssey, 26 lines + sub-species + SP variants) plant that currently has **no Investment Mode Affinity**, and documents the engine hooks needed to assign them to existing affinities or add custom ones.

---

## 1. Key Finding: The `PlantType 977` Cutoff

In Game v4.1, `SynergyManager.InitializePlantSynergies()` registers exactly **74 plants** across all 18 Affinities:
* **Highest registered `PlantType`:** `977` (`UltimateJalapeno`).
* **100% of plants added after `PlantType 977` (`978..999` and `5000..5010`) have ZERO affinities.**
* Prior to `977`, only **two** Odyssey lines were omitted from the beginning: `UltimateKelp` (`941`) and `DeathChomper` (`956`), plus `UltimateRedLunar` (`302`).
* As a result, **38 Odyssey plant entities** currently lack any Affinity (**15** Strong-Ultimate + **23** Weak-Ultimate/SP), and **`#6 Cold Core`** currently has **only 1 plant** (`UltimateSpruce`).

---

## 2. Complete Catalog of All 18 Vanilla Affinities (Game v4.1)

| `SynergyType` ID | Native Name | Registered Plants | Category / Theme Notes |
| :---: | :--- | :---: | :--- |
| **`1`** | **Forest Protectors** | `14` | Day / Lawn origin (`UltimateChomper`, `UltimateGatling`, `UltimateBigGatling`, `UltimateBigChomper`, `UltimateSunflower`, `DoomGatling`, `SuperSunNut`, `NuclearDoomCherry`, etc.) |
| **`2`** | **Fungal Colony** | `11` | Night / Mushroom origin (`UltimateFume`, `UltimateGloom`, `UltimateHypno`, `HypnoEmperor`, `SnowGatlingPuff`, `SuperHypnoDoom`, `GatlingDoomScaredy`, etc.) |
| **`3`** | **River Raiders** | `14` | Pool / Water / Aquatic & Jalapeno-torch lines (`UltimateTorch`, `UltimateTallNut`, `UltimateJalapeno`, `SuperThreePeater`, `ObsidianSpike`, `CattailLour`, `IFVPumpkin`, `SuperCaltrop`, `SuperJalaNut`, etc.) |
| **`4`** | **Tactician Squad** | `15` | Fog / Plantern / Magnet / Pumpkin lines (`UltimateStarTorch`, `UltimatePlantern`, `UltimateHypnoPumpkin`, `UltimatePumpkin`, `UltimateSeaShroom`, `LaserUmbrella`, `IFVIronPuff`, `UltimateMagnet`, `PinkOnion`, `IFVStar`, etc.) |
| **`5`** | **Hilltop Defenders** | `11` | Roof / Lobbed / Umbrella / Pot lines (`UltimateMelon`, `UltimateCannon`, `UltimateSpring`, `UltimateExplodeCannon`, `SolarPot`, `EmeraldUmbrella`, `LaserUmbrella`, etc.) |
| **`6`** | **Cold Core** | **`1`** | **Snowfield origin — critically underpopulated** (only `UltimateSpruce` `947`; missing `UltimateBamboo` `980`, `UltimateHugeNut` `997`, `UltimateFurnace` `5004`, etc.) |
| **`7`** | **Galaxy Guardians** | `7` | Cosmic / Star / Solar-Lunar / Portal lines (`UltimateStar`, `UltimateBlover`, `UltimateCabbage`, `UltimateLunarCabbage`, `UltimateCorn`, `UltimatePortalNut`, `UltimateWinterMelon`) |
| **`8`** | **Trigger Happy** | `11` | Rapid-fire / barrage / high attack-frequency lines |
| **`9`** | **Demolitionists** | `19` | Explosive / Cherry / Doom / Cannon lines |
| **`10`** | **Magnetrons** | `12` | Magnetic System (`MagnetSystem`) lines |
| **`11`** | **Solar Consortium** | `12` | Sun & Coin economy lines |
| **`12`** | **Bulwarks** | `7` | High-HP defensive wall / chomper tank lines |
| **`13`** | **Precision Piercers** | `4` | Piercing / sniper lines (`UltimateFume`, `UltimateBigSniper`, `SuperThreePeater`, `UltimateCactus`) |
| **`14`** | **Razorwires** | `3` | Spikerock / Caltrop lines (`ObsidianSpike`, `ObsidianWallNut`, `SuperCaltrop`) |
| **`15`** | **Cryonicists** | `10` | Ice / Chill / Freeze lines |
| **`16`** | **Lingering Attackers** | `5` | Poison / DoT / lingering field lines |
| **`17`** | **Fireworkers** | `9` | Fire / Enflamed / Jalapeno lines |
| **`18`** | **Necromancers** | `4` | Hypno-summon lines (`HypnoEmperor`, `HypnoQueen`, `SuperHypnoDoom`, `GoldHypnoDoom`) |

*(Note: `UltimateCactus` `933` is also present in the 74 registered plants with `Tactician Squad, Cryonicists, Precision Piercers`.)*

---

## 3. Strong-Ultimate Plants Missing Affinities (15 Entities)

### 3.1. Entire Line Missing (5 Lines — 9 Entities)

| `TravelUnlocks` Index | `PlantType` (ID) | In-Game Name | Anatomy Reference |
| :---: | :--- | :--- | :--- |
| **`14`** | `UltimateKelp` (`941`) | Krakerbillion *(Kelptain Goldbeard)* | [14-ultimate-kelp.md](ultimate-plants/14-ultimate-kelp.md) |
| **`14`** *(sub)* | `UltimatePresentKelp` (`5003`) | Krakerbiller | [14-ultimate-kelp.md](ultimate-plants/14-ultimate-kelp.md) |
| **`24`** | `UltimateLanternSplit` (`984`) | Photon Splitter | [24-ultimate-lantern-split.md](ultimate-plants/24-ultimate-lantern-split.md) |
| **`24`** *(sub)* | `UltimateGarlicSplit` (`989`) | Axion Orbiter | [24-ultimate-lantern-split.md](ultimate-plants/24-ultimate-lantern-split.md) |
| **`25`** | `UltimateHelmetGatling` (`985`) | Giga-Football Gatling | [25-ultimate-helmet-gatling.md](ultimate-plants/25-ultimate-helmet-gatling.md) |
| **`25`** *(sub)* | `UltimatePortalSniper` (`986`) | Ultimate Time-Space Sniper | [25-ultimate-helmet-gatling.md](ultimate-plants/25-ultimate-helmet-gatling.md) |
| **`26`** | `UltimateHugeNut` (`997`) | Basalt-nut *(Obsidian Jugger-nut)* | [26-ultimate-huge-nut.md](ultimate-plants/26-ultimate-huge-nut.md) |
| **`27`** | `UltimateFurnace` (`5004`) | Ultimate Firnace | [27-ultimate-furnace.md](ultimate-plants/27-ultimate-furnace.md) |

### 3.2. Primary Plant Has Affinities, Sub-Species Missing (6 Entities)

| `TravelUnlocks` Index | Missing Sub-Species (`PlantType`) | Primary Plant's Existing Affinities |
| :---: | :--- | :--- |
| **`11`** | `UltimateRedLunar` (`302`) — *Blood Moon Cabbage* | `UltimateCabbage` (*Galaxy Guardians, Solar Consortium, Trigger Happy*) / `UltimateLunarCabbage` (*Galaxy Guardians, Trigger Happy*) |
| **`13`** | `UltimateCornFume` (`991`) — *Lava-shroom* | `UltimateSpring` (*Hilltop Defenders, Fireworkers, Lingering Attackers*) |
| **`16`** | `UltimateBamboo` (`980`) — *Boreal Bamblock* | `UltimateSpruce` (*Cold Core, Cryonicists*) |
| **`20`** | `UltimateIceDoom` (`981`) — *Ultimate Frost-God Doom-shroom* | `UltimateWinterMelon` (*Galaxy Guardians, Cryonicists, Trigger Happy*) |
| **`21`** | `UltimateFireSeaShroom` (`996`) — *Prometheus Sea-shroom* | `UltimateCattail` (*Fireworkers*) |
| **`23`** | `UltimateJalaPuff` (`990`) — *Cryolina Puff* | `UltimateJalapeno` (*River Raiders, Bulwarks*) |

---

## 4. Weak-Ultimate Plants Missing Affinities (23 Entities)

### 4.1. Entire Line Missing (9 Lines — 15 Entities)

| `AdvBuff` Pair Index | `PlantType` (ID) | In-Game Name | Anatomy Reference |
| :---: | :--- | :--- | :--- |
| **`14`** | `DeathChomper` (`956`) | Grim Arbiter | [14-death-chomper.md](weak-ultimate-plants/14-death-chomper.md) |
| **`14`** *(sub)* | `DeathMine` (`983`) | Wicked Undertater | [14-death-chomper.md](weak-ultimate-plants/14-death-chomper.md) |
| **`18`** | `BambooDragon` (`979`) | Dragonbreath Torcher | [18-bamboo-dragon.md](weak-ultimate-plants/18-bamboo-dragon.md) |
| **`18`** *(sub)* | `DragonPot` (`5005`) | Pyroboros Pot | [18-bamboo-dragon.md](weak-ultimate-plants/18-bamboo-dragon.md) |
| **`19`** | `UltimateIceShroom` (`992`) | Avalanche-shroom | [19-ultimate-ice-shroom.md](weak-ultimate-plants/19-ultimate-ice-shroom.md) |
| **`19`** *(sub)* | `UltimateIceShroom2` (`995`) | Oblivion-shroom | [19-ultimate-ice-shroom.md](weak-ultimate-plants/19-ultimate-ice-shroom.md) |
| **`20`** | `HypnoCattailGirl` (`993`) | Mesmer Cattail *(Water)* | [20-hypno-cattail-girl.md](weak-ultimate-plants/20-hypno-cattail-girl.md) |
| **`20`** *(sub)* | `HypnoCattailGirl_land` (`994`) | Mesmer Cattail *(Land)* | [20-hypno-cattail-girl.md](weak-ultimate-plants/20-hypno-cattail-girl.md) |
| **`21`** | `SuperHurricaneBlover` (`998`) | Quetzalcoatl Blover | [21-super-hurricane-blover.md](weak-ultimate-plants/21-super-hurricane-blover.md) |
| **`22`** | `MagicSnowPea2` (`5001`) *(+ base `MagicSnowPea` `1443`)* | SP Cryomancer Pea | [22-magic-snow-pea.md](weak-ultimate-plants/22-magic-snow-pea.md) |
| **`23`** | `EndPumpiner` (`5002`) | Ender Pumpkin Chest | [23-end-pumpiner.md](weak-ultimate-plants/23-end-pumpiner.md) |
| **`24`** | `MagnetSquashNut` (`5008`) | Gravi-nut | [24-magnet-squash-nut.md](weak-ultimate-plants/24-magnet-squash-nut.md) |
| **`25`** | `BigDoomNut` (`5009`) | Titan Doom-nut | [25-big-doom-nut.md](weak-ultimate-plants/25-big-doom-nut.md) |
| **`25`** *(sub)* | `LongDoomCaltrop` (`5010`) | Titan Doom Spikerock | [25-big-doom-nut.md](weak-ultimate-plants/25-big-doom-nut.md) |

### 4.2. Primary Plant Has Affinities, Sub-Species or SP Variant Missing (8 Entities)

> [!WARNING]
> **SP Upgrade Regression:** Weak-Ultimate SP evolutions added before ID `977` (`01` `UltimateDoomGatling` `971` / `UltimateDoomScaredy` `972`, `02` `UltimateSunNut` `963` / `UltimateJalaNut` `969`) retained their base Affinities, whereas the three SP lines added after ID `977` (`04`, `05`, `09`) **lose all Affinities upon upgrading to SP**!

| `AdvBuff` Pair Index | Missing Variant (`PlantType`) | Kind | Base Plant's Existing Affinities |
| :---: | :--- | :---: | :--- |
| **`04`** | `SuperThreePeater_sp` (`999`) | SP | `SuperThreePeater` (*River Raiders, Fireworkers, Precision Piercers*) |
| **`04`** | `FlyingThreePeater_sp` (`5000`) | SP | `FlyingThreePeater` (*River Raiders, Fireworkers*) |
| **`05`** | `UltimateSnowGatlingPuff` (`987`) | SP | `SnowGatlingPuff` (*Fungal Colony, Cryonicists*) |
| **`05`** | `UltimateSunGatlingPuff` (`988`) | SP | `SunGatlingPuff` (*Fungal Colony, Solar Consortium, Trigger Happy*) |
| **`09`** | `SuperHypnoDoom_sp` (`5006`) | SP | `SuperHypnoDoom` (*Fungal Colony, Necromancers, Demolitionists*) |
| **`09`** | `GoldHypnoDoom_sp` (`5007`) | SP | `GoldHypnoDoom` (*Fungal Colony, Necromancers, Solar Consortium*) |
| **`10`** | `GoldThreePlantern` (`982`) | Sub | `GoldThreeTorch` (*River Raiders, Solar Consortium*) |
| **`16`** | `SuperCaltropPot` (`978`) | Sub | `SuperCaltrop` (*River Raiders, Razorwires*) |

---

## 5. Modding Architecture Notes (Extending Existing vs. Custom Affinities)

### 5.1. Adding Missing Plants to Existing Affinities (`SynergyType 1..18`)

The cleanest extension path is a Harmony **Postfix** on `SynergyManager.InitializePlantSynergies()`:

```csharp
[HarmonyPatch(typeof(SynergyManager), nameof(SynergyManager.InitializePlantSynergies))]
internal static class Patch_SynergyInit
{
    private static void Postfix(SynergyManager __instance)
    {
        // Example: Restore SP Phoenix Threepeater affinities
        __instance.AddPlantSynergy(PlantType.SuperThreePeater_sp, (SynergyType)3);  // River Raiders
        __instance.AddPlantSynergy(PlantType.SuperThreePeater_sp, (SynergyType)17); // Fireworkers
        __instance.AddPlantSynergy(PlantType.SuperThreePeater_sp, (SynergyType)13); // Precision Piercers

        // Example: Populate #6 Cold Core with newer Snowfield Ultimates
        __instance.AddPlantSynergy(PlantType.UltimateBamboo,  (SynergyType)6);  // Cold Core
        __instance.AddPlantSynergy(PlantType.UltimateBamboo,  (SynergyType)12); // Bulwarks
        __instance.AddPlantSynergy(PlantType.UltimateHugeNut, (SynergyType)6);  // Cold Core
        __instance.AddPlantSynergy(PlantType.UltimateHugeNut, (SynergyType)12); // Bulwarks
        __instance.AddPlantSynergy(PlantType.UltimateFurnace, (SynergyType)6);  // Cold Core
    }
}
```

**Important Verification Checklist When Adding Plants to Existing Affinities:**
1. **`AddPlantSynergy(PlantType, SynergyType)`:** Populates both `_plantSynergies` and `_allSynergies`, so `GetPlantSynergies`, `GetAllPlantsBySynergy`, `UpdateActiveSynergies`, and [AffinityHudTFT](../src/AffinityHudTFT/AffinityDataCollector.cs) pick them up automatically.
2. **Runtime Buff Effects (`BaseSynergyData`):** Most `BaseSynergyData` subclasses check `SynergyManager.Instance.IsSynergyActive(...)` / `GetPlantSynergies(plant.thePlantType)` or `plantsContained`. Check whether `TravelMgr.SynergysData[st].plantsContained` also needs updating on `OnBoardStart` if any specific affinity filters plants by `plantsContained`.
3. **Max Count UI (`BaseSynergyData.GetMaxCount()`):** Some `BaseSynergyData` implementations hardcode `GetMaxCount()` rather than reading `_allSynergies[st].Count` — verify if you want the denominator in vanilla tooltips updated too.

### 5.2. Creating a Brand-New Custom Affinity (`SynergyType >= 19`)

Adding a wholly new Affinity requires hooking all 4 layers:
1. **Plant Registration (`SynergyManager.InitializePlantSynergies`):** Register plants against `(SynergyType)19` via `AddPlantSynergy(...)`.
2. **Tier & Gameplay Data (`TravelMgr.SynergysData`):** Insert a custom `BaseSynergyData` entry for `(SynergyType)19` defining tier thresholds (`GetAllData()` → `List<SynergyLevelData>`), `GetMaxCount()`, and board hooks (`OnBoardStart` / `OnBoardEnd`, or Harmony hooks checking `SynergyManager.Instance.GetSynergyPlantCount((SynergyType)19)`).
3. **Localization & Display (`SynergyDisplay` / `TravelSynergyMenu`):** Because `(SynergyType)19` has no entry in `global-metadata.dat`'s enum table, patch name formatting (`SynergyDisplay.GetText` / `TravelSynergyMenu`) and cache a display name (in `AffinityHudTFT`, `AffinityDataCollector.CacheName((SynergyType)19, "Custom Name")`).
4. **Tier Effect Balancing:** Decide thresholds (`ActiveCount`) based on total assigned plant count (e.g., `2 / 4 / 6` for a 6–8 plant custom affinity).

---

Back: [05. Synergy Modifiers & Trait Synergy Architecture](05-synergy-modifiers.md) | [06. Weak-Ultimate Plant Series](06-weak-ultimate-plants-and-modifiers.md) | Index: [Documentation Home](README.md)
