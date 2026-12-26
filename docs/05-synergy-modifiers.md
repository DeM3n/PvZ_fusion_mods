# Technical Documentation: Synergy Modifiers & Trait Synergy Architecture

This document provides a technical reverse-engineering reference for **Synergy Modifiers** in Plants vs. Zombies Fusion (`Assembly-CSharp.dll`).

> [!IMPORTANT]
> Inside `Assembly-CSharp.dll`, there are **two distinct systems** associated with "Synergy":
> 1. **2-Plant Odyssey Synergy Modifiers (*连携词条*):** Special high-tier buffs in the Odyssey Shop that only unlock after collecting both the **Weak + Strong `UltiBuff`** modifiers of two paired Ultimate plants. Internally, these are stored under **`AdvBuff`** and implemented as `BaseBuff<AdvBuff>` subclasses in `Il2CppAdvBuffData`.
> 2. **Trait / Faction Synergies (`SynergyType` 1–18):** Board-count threshold synergies managed by `SynergyManager` and `BaseSynergyData` (similar to AutoChess traits).

---

## 1. 2-Plant Odyssey Synergy Modifiers (`AdvBuff` / `BaseBuff<AdvBuff>`)

### 1.1. Architectural Representation in Code

Unlike the 56 per-plant Weak/Strong modifiers (`UltiBuff`, indices `0..55`), 2-plant Synergy Modifiers are registered inside **`Il2Cpp.AdvBuff`** (232 total entries grouped by thousand-blocks) and managed by `TravelMgr`:

| `AdvBuff` ID Block | Entry Count | Range | Notes |
| :---: | :---: | :--- | :--- |
| `0` | 48 | `0` – `47` | Core Travel / Odyssey advanced buffs |
| `1000` | 23 | `1000` – `1022` | Extended advanced buffs |
| `2000` – `7000` | 49 | `2000..2010`, `3000..3010`, `4000..4007`, `5000..5004`, `6000..6009`, `7000..7003` | Category-grouped advanced buffs |
| `10000` | 20 | `10000` – `10019` | Special / event / high-tier buffs |
| `11000` | 2 | `11000` – `11001` | Special buffs |
| `12000` | 28 | `12000` – `12027` | 1-to-1 Ultimate plant special `AdvBuff` block (28 entries) |
| `13000` | 50 | `13000` – `13049` | Extended / Rogue / Curse / Random buff pool |
| `14000` | 4 | `14000` – `14003` | High-tier special / synergy block |
| `15000` | 8 | `15000` – `15007` | High-tier special / synergy block |

> [!NOTE]
> Because `AdvBuff` enum member names in the original assembly are localized/obfuscated, Il2CppInterop / AsmResolver emits placeholder names (`EnumValueAsmResolver...`). In MelonLoader mods, always cast by integer ID: `(AdvBuff)buffId`.

### 1.2. Decompiled Class Signatures (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Base runtime implementation for AdvBuff (subclasses live in namespace Il2CppAdvBuffData)
    public class BaseBuff<T0>
    {
        public List<Action> listenerRemovals { get; set; }
        public CancellationTokenSource runtimeCancellation { get; set; }
        public PlantType ShowType { get; }
        public T0 BuffType { get; }
        public string Description { get; }

        public virtual void OnBoardStart(Board board);
        public virtual void OnBoardLateStart(Board board);
        public virtual void OnSelect(Board board);
        public virtual void ReinforcePlant(Board board, Plant plant);
        public virtual void ReinforceZombie(Zombie zombie);
        public virtual void OnBoardEnd(Board board);
        public virtual void OnRemoved(Board board);
        public void Listen(GameEvent eventName, Action listener);
        public void ListenWithData(GameEvent eventName, Action<Object> listener);
        public void ListenOnZombieTakeDamage(Action<DamageInfo> listener);
    }

    public class TravelMgr : MonoBehaviour
    {
        public static TravelMgr Instance { get; }
        public TravelData data { get; set; }
        public Dictionary<AdvBuff, BaseBuff<AdvBuff>> AdvBuffData { get; set; }
        public Dictionary<SynergyType, BaseSynergyData> SynergysData { get; set; }

        // Pool generation & prerequisite checks (Weak + Strong unlock verification)
        public List<AdvBuff> GetAdvancedBuffPool(bool inStore);
        public bool WeakUltiPlantBuffUnlock(PlantType plantType);
        public bool StrongUltiPlantBuffUnlock(PlantType plantType);
        public int GetPlantBuffUnlockCount(PlantType plantType); // Returns 2 when both Weak & Strong are unlocked
        public int StrongUltiPlantBuffUnlockCount(PlantType plantType);

        // Runtime mutation
        public void GetNormalBuff(AdvBuff buff);
        public bool RemoveNormalBuff(AdvBuff buff);
        public string GetText(Object buff);
    }

    public class TravelStore : BaseMenu
    {
        public void InitBuffPool();
        public void InitBuffPoolForStore();
        public int GetBaseCost(Object buff);
        public void SetCost(TravelStoreWindow window);
        public void SelectBuff(TravelStoreWindow window);
    }
}
```

### 1.3. Unlock & Activation Flow

1. **Prerequisite Check:** `TravelMgr.GetAdvancedBuffPool(bool inStore)` evaluates whether both paired Ultimate plants have unlocked both their **Weak** and **Strong** `UltiBuff` modifiers (via `WeakUltiPlantBuffUnlock`, `StrongUltiPlantBuffUnlock`, or `GetPlantBuffUnlockCount(plantType) >= 2`).
2. **Odyssey Shop Listing:** `TravelStore.InitBuffPoolForStore()` and `GetBaseCost(Object buff)` expose eligible Synergy Modifiers in the shop (typically priced at 15,000 points; restricted in modes such as Cursed Purgatory).
3. **Runtime Effect:** Once selected (`TravelMgr.Instance.GetNormalBuff((AdvBuff)id)`), the corresponding `BaseBuff<AdvBuff>` instance hooks board lifecycle events (`OnBoardStart`, `ReinforcePlant`, `ListenOnZombieTakeDamage`) and/or toggles entity-level synergy flags (e.g., `UltimateChomper.Legendary`).

### 1.4. Verified 2-Plant Synergy Modifiers Catalog (`AdvBuff` `3000`–`3010`)

Verified directly from `AlmanacBuffMenu.comboBuffs` at runtime (all 11 Synergy Modifiers occupy **`AdvBuff` IDs `3000`–`3010`** and default to `ShowPlant = EndoFlame`):

| `AdvBuff` ID | Paired Plants (`PlantType`) | In-Game Plants & Core Effect |
| :---: | :--- | :--- |
| **`3000`** | `UltimateChomper` + `UltimateTallNut` | **Eternal Bulwark** (*Cherrizilla + Obsidian Tall-nut*): Removes Cherrizilla/Garlizilla max Toughness cap (`Legendary`); grants Obsidian Tall-nut/Obsidian Mine **90% damage reduction**. |
| **`3001`** | `UltimateStar` + `UltimateCabbage` | **Magnetar + Helios Cabbage**: With ≥6 of each, Mini Sun never disappears and keeps summoning Helios Meteors; Magnetars consume sun for bonus damage (single-lane). |
| **`3002`** | `UltimateGatling` + `UltimateTorch` | **Gatling Cherrybomber + Infernal Squashwood**: Spreads shots across 3 lanes in sin/cos waves; Jalapeño blasts gain Cherry Bomb properties; cherry shots scale with Gatling Cherrybomber count after passing through Infernal Squashwood. |
| **`3003`** | `UltimateStar` + `UltimateLunarCabbage` | **Magnetar + Selene Cabbage**: With ≥6 of each, Mini Moon never disappears and grants massive Lumos levels; Magnetars deal extra damage to the highest-HP zombie. |
| **`3004`** | `UltimateWinterMelon` + `UltimateCorn` | **Maelonstrom + Cosmo-pult**: Nebula Rift hail melons deal 6× damage and create Singularities; Cosmo-pult always lobs Ultimate Black Holes that detonate all Singularities on collapse. |
| **`3005`** | `UltimateExplodeCannon` + `UltimateJalaNut` | **Vulcannon + Epic Twin Inferno-nut**: Click a reloaded Vulcannon with Glove holding Epic Twin Inferno-nut to fire a sky volley; every 8th Inferno Shell calls an 80× Inferno Meteor. |
| **`3006`** | `UltimateGatlingBlover` + `GatlingDoomScaredy` | **Cherrybomber Drone + Epic Gatling Frenzy-shroom**: When stacked on the same tile, consecutive attacks ramp up projectile count per volley (decays when idle). |
| **`3007`** | `UltimateLanternSplit` + `UltimatePlantern` | **Photon Splitter + Atomheart Plantern**: Photon Splitter locks onto an Atomheart Plantern to charge it (>10k: brightness/damage/slow; 100k: black-hole screen wipe). |
| **`3008`** | `UltimateMelonPuff` + `UltimateSnowGatlingPuff` | **Litter-pult + SP Gatling Icicle-shroom**: When planted on the same tile, Icicle-shroom splits one extra time and both plants' projectiles inherit properties from each other. |
| **`3009`** | `UltimateFume` + `UltimateSpring` | **Doominator + Napalm-shroom**: Doominator spawns Obsidian Tall-nut Iceclaw Zombies; Napalm-shroom splits into an extra Obsidian Melon (+100% per ice/snow/fire plant) and unlocks Enflamed + Chill synergy. |
| **`3010`** | `UltimateStarTorch` + `SuperThreePeater_sp` | **Infernal Sparkwood + SP Phoenix Threepeater**: Infernal Sparkwood ignites the whole lawn on Spicy plant spawn; SP Phoenix Threepeater & Drone shots split into all lanes through Infernal Sparkwood. |

---

## 2. Modding Snippets & Runtime ID Dumper

### 2.1. Checking, Granting, and Removing Synergy Modifiers

```csharp
// Check whether an AdvBuff / Synergy Modifier is active
bool hasSynergy = Lawnf.TravelAdvanced((AdvBuff)buffId);

// Grant or remove directly via TravelMgr
TravelMgr.Instance.GetNormalBuff((AdvBuff)buffId);
TravelMgr.Instance.RemoveNormalBuff((AdvBuff)buffId);
```

### 2.2. Dumping Exact `AdvBuff` Integer IDs at Runtime

Because `lib/Game/Assembly-CSharp.dll` is an Il2CppInterop stub without runtime string values, you can log the exact integer ID → localized name/description mapping directly inside the game using MelonLoader:

```csharp
foreach (var kv in TravelDictionary.advancedBuffsText)
{
    int id = (int)kv.Key;
    if (id >= 10000) // Focus on high-ID special / Synergy blocks
    {
        MelonLogger.Msg($"[AdvBuff {id}] {kv.Value}");
    }
}
```

Or inspect `TravelMgr.Instance.AdvBuffData` directly to include `ShowType` and `Description`:

```csharp
foreach (var kv in TravelMgr.Instance.AdvBuffData)
{
    MelonLogger.Msg($"[AdvBuff {(int)kv.Key}] Plant={kv.Value.ShowType} | {kv.Value.Description}");
}
```

---

## 3. Separate System: Trait / Faction Synergies (`SynergyManager` & `SynergyType`)

Do not confuse 2-plant Odyssey Synergy Modifiers (`AdvBuff`) with **`SynergyManager`** and **`SynergyType`** (`1..18`):

* **`SynergyType` (`0..18`):** 18 board-trait synergy groups (`None = 0`, plus 18 concrete `BaseSynergyData` subclasses registered in `TravelMgr.Instance.SynergysData`).
* **Activation Mechanic:** Activated dynamically based on how many distinct/matching plants of a trait are currently present on the board, evaluated against tier thresholds (`SynergyLevelData.ActiveCount`, `Value`, `Value2`).
* **UI Components:** `TravelSynergyMenu`, `SynergyDisplay`, and `SynergyNode`.
* **Complete v4.1 Audit & Missing-Plant Gaps:** See [07. Investment Mode Affinities & Missing-Plant Gap Audit](07-investment-affinities-and-gaps.md) for the full 18-affinity catalog and all 38 Strong/Weak-Ultimate plants currently missing Affinities.

```csharp
namespace Il2Cpp
{
    public class SynergyLevelData
    {
        public int ActiveCount { get; set; }
        public string Description { get; set; }
        public float Value { get; set; }
        public float Value2 { get; set; }
    }

    public class BaseSynergyData : BaseBuffData
    {
        public HashSet<PlantType> plantsContained { get; set; }

        public virtual SynergyType GetSynergyType();
        public virtual List<SynergyLevelData> GetAllData();
        public virtual SynergyLevelData GetData();
        public virtual int GetMaxCount();
        public virtual void OnBoardStart(Board board);
        public virtual void OnBoardEnd(Board board);
    }

    public class SynergyManager : MonoBehaviour
    {
        public static SynergyManager Instance { get; }

        public void InitializePlantSynergies();
        public void UpdateActiveSynergies(List<PlantType> currentPlants);
        public List<SynergyType> GetActiveSynergies(bool all);
        public bool IsSynergyActive(SynergyType synergyType, ref List<PlantType> plants);
        public int GetSynergyLevel(SynergyType synergyType, Il2CppStructArray<int> thresholds);
        public int GetSynergyPlantCount(SynergyType synergyType);
        public List<PlantType> GetPlantsBySynergy(SynergyType synergyType);
        public List<PlantType> GetAllPlantsBySynergy(SynergyType synergyType);
    }
}
```

---

Back: [03. Ultimate Plant Series & Modifier System](03-ultimate-plants-and-modifiers.md) | [04. Auxiliary Systems](04-other-entities.md) | Index: [Documentation Home](README.md)
