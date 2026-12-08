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

### 1.4. Known 2-Plant Synergy Modifiers Catalog

| Synergy Modifier | Paired Ultimate Plants (Require Weak + Strong on Both) | Core Effect |
| :--- | :--- | :--- |
| **I Am Legend** (*我是传奇*) | `UltimateChomper` (Cherrizilla) + `UltimateTallNut` (Obsidian Tall-Nut) | Sets `UltimateChomper.Legendary = true` (AoE bite + uncapped HP/overheal); grants Obsidian Tall-Nut **+90% damage reduction**. |
| **Full Firepower** (*火力全开*) | `UltimateGatling` (Gatling Cherrybomber) + `UltimateTorch` (Infernal Squashwood) | Fires additional sin-wave super cherry volleys; cherry shots passing through Torchwood amplify and stack explosion/burn damage. |
| **Starlight Unity** (*星神合一*) | `UltimateStar` (Magnetar) + `UltimateCabbage` / `UltimateSpruce` (Helios) | Infinite sun duration, 5× sun damage scaling, and periodic solar meteors. |
| **Star & Moon Amulet** (*星月护符*) | `UltimateStar` + `UltimateLunarCabbage` (Selene) | Permanent moon locks onto the highest-HP target with beam bombardment and moonlight-empowered shots. |
| **Eternal Supernova** (*永寂新星*) | `UltimateWinterMelon` (Nebula Maelstrom) + `UltimateCorn` (Quantum McCornic) | Doubles nebula melon damage with mini black-hole seeds; guarantees black-hole corn shots triggering chain implosions. |
| **Infinite Firepower** (*无限火力*) | `UltimateGatlingBlover` (Cherrybomber Drone) + `UltimateDoomScared` | Shares energy between both plants, dynamically scaling projectile count and overcap damage multipliers. |
| **Power Gives Hope** (*力量会给予希望*) | `UltimateExplodeCannon` (Vulcannon) + `UltimateHugeNut` (Twin Inferno-Nut) | Empowers loaded cannons for massive board-clearing burst explosions. |
| **Elemental Reaction** (*元素反应*) | `UltimateFume` + `UltimateSpring` | Triggers chained elemental reactions across attacks. |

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
