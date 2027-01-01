# Investment Mode affinity expansion plan

This document records three changes implemented in `InvestmentAffinityExpanded.dll` v1.1.0 and `AffinityHudTFT.dll` v1.2.0 for PvZ Fusion v4.1:

1. Affinity assignments for 35 Odyssey plants that `SynergyManager._plantSynergies` leaves unassigned in Game v4.1, excluding `UltimateRedLunar` (302), plus an SP Evolution unlock gate for all 10 SP plants.
2. One expanded Imperial Jade capstone milestone for 17 vanilla affinities (all except `#10 Magnetrons`) matching their expanded pools, including custom gameplay hooks for `#6 Cold Core` threshold 3 and secondary-stat top-up hooks for `#2`, `#4`, `#7`, `#11`, and `#16`.
3. Custom affinity 19 Overchargers (`SynergyType = 19`), which grants sequential Double Cast and an ability damage bonus to 5 ability-driven Ultimate plants.

The vanilla baseline comes from [07-investment-affinities-and-gaps.md](07-investment-affinities-and-gaps.md) and the live Game v4.1 runtime dump (`SynergyDump.json`).

## 1. Vanilla affinities and pool counts

| ID | Affinity name (`Class`) | Thresholds | Verified Game v4.1 effect | Pool count (before to after) |
| :---: | :--- | :---: | :--- | :---: |
| 1 | Forest Protectors (`Synergy_前院守卫`) | 2/4/7/10/14 | Plants in this affinity gain +50% to +300% independent damage boost. | 14 to 16 (+2) |
| 2 | Fungal Colony (`Synergy_蘑菇岛`) | 2/4/6/8/11 | Grants 12% to 60% crit chance. Every 2,000 damage dealt blasts all zombies on the field for 60% to 600% base damage. | 11 to 15 (+4) |
| 3 | River Raiders (`Synergy_后院守卫`) | 2/4/6/8/11/14 | Every 600 down to 100 kills by plants in this affinity releases a full-screen Jalapeno for 100% to 2,000% base damage. | 14 to 19 (+5) |
| 4 | Tactician Squad (`Synergy_战术小队`) | 2/4/6/8/11/15 | Grants +10% to +200% global point bonus and +1 to +8 free rerolls per round. | 15 to 20 (+5) |
| 5 | Hilltop Defenders (`Synergy_屋顶守卫`) | 2/4/6/8/11 | Plants in this affinity gain +20% to +200% attack speed boost. | 11 to 14 (+3) |
| 6 | Cold Core (`Synergy_冰雪之地`) | 1 | Grants global freeze and glaciation immunity on Snow maps. | 1 to 3 (+2) |
| 7 | Galaxy Guardians (`Synergy_寰宇`) | 2/3/5/7 | Every 30 seconds summons a meteor for 100% to 800% damage and boosts all plants' attack by +40% to +120% (doubled for this affinity, up to 1 to 4 stacks). | 7 to 11 (+4) |
| 8 | Trigger Happy (`Synergy_爽快射击`) | 2/4/6/8/11 | Each shot adds +0.001x to +0.01x speed up to a cap of +0.3x to +2.25x base speed. | 11 to 17 (+6) |
| 9 | Demolitionists (`Synergy_爆破王`) | 2/4/6/10/14/19 | On dealing damage, launches 1 explosive Cherry per row for 100% to 10,000% damage on a 0.8s down to 0.01s cooldown. | 19 to 23 (+4) |
| 10 | Magnetrons (`Synergy_磁力科技`) | 2/4/6/8/10/12 | Hitting zombies charges an Ultimate Meteor for 80% to 1,600% base damage. | 12 to 13 (+1) |
| 11 | Solar Consortium (`Synergy_阳光财团`) | 2/4/6/8/10 | Raises global Sun and Coin caps by +10,000 to +500,000 and production by +40% to +200%. | 12 to 17 (+5) |
| 12 | Bulwarks (`Synergy_泰坦之躯`) | 2/3/5/7 | Plants in this affinity gain +15% to +60% max health. | 7 to 14 (+7) |
| 13 | Precision Piercers (`Synergy_百步穿杨`) | 2/4 | Plants in this affinity gain 10% to 30% damage reduction penetration against mini-bosses. | 4 to 8 (+4) |
| 14 | Razorwires (`Synergy_前线壁垒`) | 1/2/3 | Plants in this affinity gain 5% to 15% damage reduction. | 3 to 9 (+6) |
| 15 | Cryonicists (`Synergy_极致之冰`) | 3/5/7/10 | Dealing damage adds 10 to 100 Cryo points and deals +100% to +300% extra damage to frozen zombies. | 10 to 15 (+5) |
| 16 | Lingering Attackers (`Synergy_持续伤害`) | 2/3/5 | Grants +20% to +100% independent damage boost. Zombies take 50% to 200% base damage per second for each debuff. | 5 to 10 (+5) |
| 17 | Fireworkers (`Synergy_烈焰战士`) | 3/5/7/9 | Grants +10% to +50% independent damage boost. Enflamed adds +40% to +200% extra damage taken. | 9 to 15 (+6) |
| 18 | Necromancers (`Synergy_召唤师`) | 2/4 | When a hypnotized zombie dies, launches a charm spore in its row for 200% to 500% base damage. | 4 to 8 (+4) |
| 19 | Overchargers (custom) | 2/3/5 | Plants in this affinity gain a 35%, 65%, or 100% chance to chain a second consecutive ability cast and +30%, +60%, or +100% ability damage. | 0 to 5 (new) |

## 2. Plant affinity assignments for 35 Odyssey entities

### Group 1. Missing Weak-Ultimate SP variants (6 entities)

Each SP variant inherits the affinities of its base Weak-Ultimate plant.

| `PlantType` | ID | In-game name | Assigned affinities (`SynergyType`) |
| :--- | :---: | :--- | :--- |
| `SuperThreePeater_sp` | 999 | SP Phoenix Threepeater | 3 River Raiders, 17 Fireworkers, 13 Precision Piercers |
| `FlyingThreePeater_sp` | 5000 | SP Phoenix Drone | 3 River Raiders, 17 Fireworkers |
| `UltimateSnowGatlingPuff` | 987 | SP Gatling Icicle-shroom | 2 Fungal Colony, 15 Cryonicists |
| `UltimateSunGatlingPuff` | 988 | SP Gatling Sunburst-shroom | 2 Fungal Colony, 11 Solar Consortium, 8 Trigger Happy |
| `SuperHypnoDoom_sp` | 5006 | SP Calamity-shroom | 2 Fungal Colony, 18 Necromancers, 9 Demolitionists |
| `GoldHypnoDoom_sp` | 5007 | SP Avarice-shroom | 2 Fungal Colony, 18 Necromancers, 11 Solar Consortium |

### Group 2. Missing sub-species with covered primary plants (7 entities)

`UltimateRedLunar` (302) is excluded.

| `PlantType` | ID | In-game name | Assigned affinities (`SynergyType`) |
| :--- | :---: | :--- | :--- |
| `UltimateCornFume` | 991 | Lava-shroom | 5 Hilltop Defenders, 17 Fireworkers, 16 Lingering Attackers |
| `UltimateBamboo` | 980 | Boreal Bamblock | 6 Cold Core, 12 Bulwarks, 14 Razorwires |
| `UltimateIceDoom` | 981 | Ultimate Frost-God Doom-shroom | 7 Galaxy Guardians, 15 Cryonicists, 9 Demolitionists |
| `UltimateFireSeaShroom` | 996 | Prometheus Sea-shroom | 4 Tactician Squad, 17 Fireworkers, 8 Trigger Happy |
| `UltimateJalaPuff` | 990 | Cryolina Puff | 3 River Raiders, 12 Bulwarks |
| `GoldThreePlantern` | 982 | Money-Making Three-peater Plantern | 4 Tactician Squad, 11 Solar Consortium |
| `SuperCaltropPot` | 978 | Cornposter Pot | 5 Hilltop Defenders, 14 Razorwires |

### Group 3. Missing Strong-Ultimate lines (8 entities across 5 lines)

| `PlantType` | ID | In-game name | Assigned affinities (`SynergyType`) |
| :--- | :---: | :--- | :--- |
| `UltimateKelp` | 941 | Krakerbillion | 3 River Raiders, 11 Solar Consortium |
| `UltimatePresentKelp` | 5003 | Krakerbiller | 3 River Raiders, 11 Solar Consortium, 8 Trigger Happy |
| `UltimateLanternSplit` | 984 | Photon Splitter | 4 Tactician Squad, 7 Galaxy Guardians, 13 Precision Piercers |
| `UltimateGarlicSplit` | 989 | Axion Orbiter | 7 Galaxy Guardians, 13 Precision Piercers, 16 Lingering Attackers |
| `UltimateHelmetGatling` | 985 | Giga-Football Gatling | 1 Forest Protectors, 8 Trigger Happy |
| `UltimatePortalSniper` | 986 | Ultimate Time-Space Sniper | 7 Galaxy Guardians, 13 Precision Piercers |
| `UltimateHugeNut` | 997 | Basalt-nut | 12 Bulwarks, 14 Razorwires |
| `UltimateFurnace` | 5004 | Ultimate Firnace | 6 Cold Core |

### Group 4. Missing Weak-Ultimate lines (14 entities across 9 lines)

| `PlantType` | ID | In-game name | Assigned affinities (`SynergyType`) |
| :--- | :---: | :--- | :--- |
| `DeathChomper` | 956 | Grim Arbiter | 16 Lingering Attackers |
| `DeathMine` | 983 | Wicked Undertater | 4 Tactician Squad |
| `BambooDragon` | 979 | Dragonbreath Torcher | 17 Fireworkers, 9 Demolitionists |
| `DragonPot` | 5005 | Pyroboros Pot | 5 Hilltop Defenders, 17 Fireworkers |
| `UltimateIceShroom` | 992 | Avalanche-shroom | 9 Demolitionists, 15 Cryonicists |
| `UltimateIceShroom2` | 995 | Oblivion-shroom | 15 Cryonicists, 16 Lingering Attackers |
| `HypnoCattailGirl` | 993 | Mesmer Cattail (Water) | 18 Necromancers, 8 Trigger Happy |
| `HypnoCattailGirl_land` | 994 | Mesmer Cattail (Land) | 18 Necromancers, 8 Trigger Happy |
| `SuperHurricaneBlover` | 998 | Quetzalcoatl Blover | 4 Tactician Squad, 16 Lingering Attackers |
| `MagicSnowPea2` | 5001 | SP Cryomancer Pea | 1 Forest Protectors, 15 Cryonicists |
| `EndPumpiner` | 5002 | Ender Pumpkin Chest | 12 Bulwarks, 14 Razorwires |
| `MagnetSquashNut` | 5008 | Gravi-nut | 10 Magnetrons, 12 Bulwarks |
| `BigDoomNut` | 5009 | Titan Doom-nut | 12 Bulwarks, 14 Razorwires |
| `LongDoomCaltrop` | 5010 | Titan Doom Spikerock | 12 Bulwarks, 14 Razorwires |

## 3. SP Evolution unlock rule

In vanilla Investment Mode, buying a regular Weak-Ultimate modifier (`AdvBuff 0` through `51`) causes `TravelMgr.UpdateSynergies` to pass locked SP variants into `SynergyManager.UpdateActiveSynergies`. When `RequireSpUnlockForAffinity` is enabled, `InvestmentAffinityExpanded` filters `currentPlants` before vanilla counting runs. An SP plant only contributes after its SP Evolution `AdvBuff` is present in `TravelMgr.Instance.data.advBuffs`.

| Required SP Evolution (`AdvBuff`) | Gated SP plants |
| :---: | :--- |
| 7000 | `UltimateDoomGatling` (971), `UltimateDoomScaredy` (972) |
| 7001 | `UltimateSunNut` (963), `UltimateJalaNut` (969) |
| 7002 | `SuperThreePeater_sp` (999), `FlyingThreePeater_sp` (5000) |
| 7003 | `UltimateSnowGatlingPuff` (987), `UltimateSunGatlingPuff` (988) |
| 7004 | `SuperHypnoDoom_sp` (5006), `GoldHypnoDoom_sp` (5007) |

## 4. Custom affinity 19 Overchargers

### Tier scaling

| Active count | Double Cast chance (`Value`) | Ability damage bonus (`Value2`) | In-game tier description |
| :---: | :---: | :---: | :--- |
| 2 | 35% (0.35) | +30% (0.30) | Plants of this affinity gain a 35% chance to chain a 2nd consecutive Ability cast and +30% Ability DMG. |
| 3 | 65% (0.65) | +60% (0.60) | 65% Double Cast Chance, +60% Ability DMG |
| 5 | 100% (1.00) | +100% (1.00) | 100% Double Cast Chance, +100% Ability DMG |

### Roster and hooks

`UltimateWinterMelon` (957) is excluded because `UltimateWinterCloud.Instance` is a board singleton.

| `PlantType` | ID | Runtime class | In-game name | Sequential second cast hook | Ability damage bonus hook |
| :--- | :---: | :--- | :--- | :--- | :--- |
| `UltimateCactus` | 933 | `UltimateCactus` | Ultimate Cactus | Measures the first burst between `StartShooting` and `StopShooting` (clamped to 1.0s to 3.0s). After 0.12s, calls `StartShooting` again and schedules a token-guarded `StopShooting` after the measured duration. | `Shoot2` postfix scales the returned bullet damage by `(1 + dmgBonus)`. |
| `UltimateCattail` | 958 | `UltimateCattail` | Prometheus Liontail | Rolls on `AnimLaserUp`. After `AnimLaserOver` plus 0.15s, calls `ChargeByFire(300)` while restoring prior plant health so it triggers a second Heatbeam without double healing. | `Zombie.TakeDamage` prefix scales `UltimateCattail` damage inside `AttributeEvent`. |
| `UltimateIceDoom` | 981 | `UltimateIceDoom` | Ultimate Frost-God Doom-shroom | Postfixes on `AnimPortal` and `Explode(col, row)` schedule a second call 0.35s later under a per-instance echo guard. | `Zombie.TakeDamage` prefix scales `UltimateIceDoom` damage inside `AnimPortal`, `Explode`, and `ActionOnZombie`. |
| `UltimateHelmetGatling` | 985 | `UltimateHelmetGatling` (`SuperSnowGatling`) | Giga-Football Gatling | `SuperSnowGatling.SuperShoot(float timer)` prefix filtered to 985 doubles `timer` from 5.0s to 10.0s when overdrive starts. | `SuperSnowGatling.SuperShoot(angle, speed, x, y, mw, int dmg)` prefix filtered to 985 scales storm bullet `dmg` by `(1 + dmgBonus)`. |
| `UltimatePortalSniper` | 986 | `PortalSniper` (`SniperPea`) | Ultimate Time-Space Sniper | `OnPlantShoot` prefix/postfix detects `attributeCount` `7→0` wrap to arm the combo, `Shoot1` prefix/finalizer consumes it and rolls once for the volley, and `AttackZombie` postfix schedules follow-up strikes 0.15s later (for headshots or armed 6-hit combo hits). `IsZombieStrikeable` checks Unity lifetime, `beforeDying`, `ZombieStatus.Dying`, and `zombie.col` before striking or retargeting via `SearchZombie`. | `AttackZombie` prefix scales `damage` by `(1 + dmgBonus)` on non-echo headshots and armed 6-hit combo hits inside `Shoot1`. |

## 5. Implementation architecture

### Project layout

The mod lives in `src/InvestmentAffinityExpanded/`:

- `InvestmentAffinityExpanded.csproj` targets .NET 6.0 with MelonLoader, 0Harmony, Il2CppInterop.Runtime, Il2Cppmscorlib, Assembly-CSharp, UnityEngine.CoreModule, UnityEngine.UI, UnityEngine.UIModule, and Unity.TextMeshPro.
- `InvestmentAffinityExpandedMod.cs` defines MelonPreferences, startup symbol checks, Harmony patches, SP unlock filtering, and the compatibility circuit breaker.
- `AffinityTable.cs` stores the 35-plant expansion table, the 5 SP Evolution unlock rules, and the 5-plant Overchargers roster.
- `ExpandedMilestones.cs` dynamically patches `GetAllData()`, `OnBoardStart()`, and `GalaxyGuardians.Star()` on concrete `BaseSynergyData` subclasses to append the 17 Imperial Jade capstone milestones (all vanilla affinities except `#10 Magnetrons`) with dynamic pool guards and O(1) active-capstone bitmask caching.
- `ColdCoreAffinity.cs` implements the `#6 Cold Core` threshold 3 capstone effect (global +25% independent damage, +15% damage reduction, and 20-second Glacial Pulse).
- `OverchargersAffinity.cs` defines `OverchargersSynergyData` and the delayed sequential execution queue for all 5 Overchargers plants.

The project is registered in `PvZ_fusion_mods.sln`, `build.bat`, and `tools/CheckCompat.cs`.

### Il2Cpp and SynergyManager integration

- `OverchargersSynergyData` inherits from `BaseSynergyData` and registers through `ClassInjector.RegisterTypeInIl2Cpp<OverchargersSynergyData>()`. It overrides `GetSynergyType`, `GetAllData`, `GetData`, `GetMaxCount`, `OnBoardStart`, and `OnBoardEnd` without patching empty virtual stubs in `GameAssembly.dll`.
- `SynergyManager.InitializePlantSynergies` postfix adds all enabled mappings and creates buckets for key 19 in `_activeSynergies` and `_allSynergies`.
- `SynergyManager.UpdateActiveSynergies` prefix filters locked SP plants and temporarily removes key 19 from `_plantSynergies` so vanilla dictionary seeding for keys 1 through 18 runs without throwing `KeyNotFoundException`. A `HarmonyLib.Priority.First` postfix restores key 19 and counts active Overchargers plants before `AffinityHudTFT` refreshes.
- `SynergyManager.GetAllSynergyTypes` postfix appends key 19 so both vanilla menus and `AffinityHudTFT` display all 19 affinities.
- `SynergyDisplay.GetText` and `SynergyNode.InitNode` postfixes replace raw `"19"` labels with `"Overchargers"`.
- `AffinityHudTFT` v1.2.0 maps key 19 to `"Overchargers"` in `AffinityDataCollector.cs`, packs a 96 by 96 monochrome twin-lightning icon as emblem 19 in `src/AffinityHudTFT/Resources/affinity-icons.bin`, and renders any threshold strictly above each affinity's vanilla maximum as the 6th tier **Imperial Jade** (`AffinityVisualTier.ImperialJade = 5`) with rotating internal crystal refraction, twinkling corner stars, and drifting banner motes.

Back: [07. Investment Mode Affinities and Missing-Plant Gap Audit](07-investment-affinities-and-gaps.md) | Index: [Documentation Home](README.md)
