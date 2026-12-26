# Entity Anatomy: `EndPumpiner` (Ender Pumpkin Chest)

* **AdvBuff Pair Index:** `23` (`AdvBuff 46` / `47` — Non-Shop Odyssey Line)
* **PlantType IDs:** `EndPumpiner` (`5002`, *Ender Pumpkin Chest*) | Immediate Base Tier: `Pumpiner` (`1410`, *Pumpkin Chest*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `EndPumpiner` *(Ender Pumpkin Chest)*: `16,000` HP | `0` base attack dmg (`0` attack interval; `0` produce interval — defensive shell & shared storage utility) | `400` Sun | `50s` CD
  * `Pumpiner` *(Pumpkin Chest, base tier)*: `8,000` HP | `0` base attack dmg | `250` Sun | `30s` CD
* **Travel Mode Modifiers (`AdvBuff`, Game v4.1):**
  * **`AdvBuff 46` (*Salvage Scavenger*):** `Ender Pumpkin Chest` can store dropped metal objects and consumes them to heal **Giga Mecha-nuts**, prioritizing the one with the lowest HP first.
  * **`AdvBuff 47` (*Large Ender Chest*):** Doubles the stack limit for each individual inventory slot across **all Pumpkin Chests** (`Pumpiner` and `EndPumpiner`).
* **Evolution Recipe (`BaseOfUltimatePlants`):**
  * `EndPumpiner` (`5002`): `Pumpiner` (*Pumpkin Chest*, `Pumpkin` + `Pumpkin`) + `PortalNut` (*Hyperspace Nut*, `WallNut` + `PortalPlant`) *(Base seeds in `MixData.BaseOfUltimatePlants`: `2 × Pumpkin (24)` + `WallNut (3)` + `PortalPlant (214)`).*
* **Inheritance Chain:** `Plant` $\rightarrow$ `Pumpiner` $\rightarrow$ `EndPumpiner`
* **Sub-Species Classes:** None *(single Weak-Ultimate tier in the `Pumpiner` / Pumpkin Chest storage-shell family)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Pumpkin Chest — PlantType.Pumpiner [1410], protective Pumpkin shell with card inventory)
    public class Pumpiner : Plant
    {
        public int MaxGridCount { get; set; }                                            // Maximum number of distinct item/card slots in the chest
        public List<PlantType> contains { get; set; }                                    // Ordered list of PlantType entries currently stored in this chest
        public Dictionary<PlantType, int> _PumpinerPlants_k__BackingField { get; set; }  // Compiler-generated backing field for PumpinerPlants
        public UnityEvent<PumpinerChestMenu> onOpenChest { get; set; }                   // Event fired when the chest UI (PumpinerChestMenu) is opened
        public bool gambling { get; set; }                                               // Tracks special chest interaction / draw state
        public Dictionary<PlantType, int> PumpinerPlants { get; set; }                   // Per-chest inventory map (PlantType -> stack count)

        public virtual void Start();                                                     // Initializes chest inventory state and UI bindings
        public virtual void Check();                                                     // Periodic/triggered board & contained-plant check (uses _Check_b__9_0)
        public bool SaveCard(CardUI card);                                               // Stores a seed card (CardUI) into the chest inventory
        public virtual bool Add(PlantType thePlantType, bool ignoreStack, bool fromPumpiner); // Inserts a PlantType into inventory (respecting slot & stack caps unless ignoreStack)
        public virtual bool OnClicked(Mouse mouse);                                      // Opens PumpinerChestMenu / triggers onOpenChest on player click
        public bool _Check_b__9_0(Plant a);                                              // Compiler-generated plant filter predicate inside Check()
    }

    // Primary Weak-Ultimate tier (Ender Pumpkin Chest — PlantType.EndPumpiner [5002])
    public class EndPumpiner : Pumpiner
    {
        public int stackCount { get; set; }                                              // Per-slot stack limit (doubled for all Pumpkin Chests by AdvBuff 47)
        public int MaxGridCount { get; set; }                                            // Overridden maximum slot count for the shared Ender Chest inventory
        public string key { get; set; }                                                  // Shared storage key linking all EndPumpiner instances to one persistent pool
        public PlantType lastPlacedPlant { get; set; }                                   // Tracks the most recently placed/deployed PlantType for automation
        public Dictionary<PlantType, int> PumpinerPlants { get; set; }                   // Shared Ender inventory map synced across all Ender Pumpkin Chests
        public int LimDamage { get; }                                                    // Per-hit damage cap mitigating burst/heavy hits against its 16,000 HP shell

        public virtual void Awake();                                                     // Early initialization binding the shared storage key and base chest fields
        public virtual void Start();                                                     // Registers instance with shared Ender storage & applies AdvBuff slot/stack rules
        public virtual bool Add(PlantType thePlantType, bool a, bool fromPumpiner);      // Routes added entries into shared Ender storage honoring stackCount & MaxGridCount
        public void OnRemove();                                                          // Handles removal/destruction cleanup while preserving the shared Ender pool
        public void AutoPlacePlant();                                                    // Automatically deploys a stored plant from inventory (updating lastPlacedPlant)
        public void ChangePlant();                                                       // Switches/cycles the active target PlantType for placement or retrieval
        public void GetCards();                                                          // Collects dropped seed cards (and dropped metal salvage under AdvBuff 46)
        public virtual void Check();                                                     // Periodic maintenance for shared storage, card/salvage pickup, & Giga Mecha-nut healing
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Pumpkin Chest Storage Shell Architecture (`Pumpiner` → `EndPumpiner`):**
   * Base `Pumpiner` (`1410`, `8,000` HP, `250` Sun) establishes the protective-shell-plus-inventory pattern: clicking the chest invokes `OnClicked(Mouse)` to open `PumpinerChestMenu` (firing `onOpenChest`), while `SaveCard(CardUI)` and `Add(PlantType, bool, bool)` deposit cards into `PumpinerPlants` / `contains` up to `MaxGridCount` slots.
   * Upgrading with `PortalNut` (`WallNut` + `PortalPlant`) yields `EndPumpiner` (`5002`), doubling durability to **`16,000` HP** (`400` Sun, `50s` CD) and exposing `LimDamage` as a per-hit damage cap that prevents single high-damage attacks from shredding the shell in one blow.
2. **Shared Cross-Field Ender Inventory & Auto-Deployment (`key`, `PumpinerPlants`, `OnRemove`, `AutoPlacePlant`, `ChangePlant`):**
   * Unlike base `Pumpiner` chests whose inventories are local to each plant, `EndPumpiner` binds its overridden `PumpinerPlants` dictionary via a shared storage `key` initialized in `Awake()` / `Start()`.
   * All `EndPumpiner` instances on the lawn read from and write to the same persistent inventory pool — if one chest is eaten or dug up, `OnRemove()` unregisters that instance without discarding stored items.
   * `GetCards()`, `AutoPlacePlant()` (tracking `lastPlacedPlant`), and `ChangePlant()` automate card vacuuming and deployment directly out of the shared chest inventory.
3. **Metal Salvage Harvesting & Giga Mecha-Nut Healing (`AdvBuff 46` — *Salvage Scavenger*):**
   * **`AdvBuff 46` (*Salvage Scavenger*)** expands `EndPumpiner`'s collection and maintenance loop (`GetCards()` / `Check()`) so it can also **store dropped metal objects** from defeated armored zombies.
   * Stored metal salvage is automatically expended to **heal Giga Mecha-nuts** on the board, **prioritizing the Giga Mecha-nut with the lowest HP first**, turning defensive frontline upkeep into a self-sustaining economy.
4. **Global Stack-Limit Doubling (`AdvBuff 47` — *Large Ender Chest*):**
   * **`AdvBuff 47` (*Large Ender Chest*)** doubles the **per-slot stack limit** (`stackCount` / `Add(...)` stack threshold) for **all Pumpkin Chests** across the field (benefiting both `EndPumpiner` and base `Pumpiner` instances), dramatically increasing card and salvage storage density without consuming additional lawn tiles.

---

## 3. Modding Snippets & Harmony Hook Targets

```csharp
// Check Ender Pumpkin Chest Odyssey modifiers (verified against Game v4.1 runtime dump)
bool hasSalvageScavenger = Lawnf.TravelAdvanced((AdvBuff)46); // Store dropped metal & heal lowest-HP Giga Mecha-nut
bool hasLargeEnderChest  = Lawnf.TravelAdvanced((AdvBuff)47); // Double per-slot stack limit for all Pumpkin Chests

// Inspect a live Ender Pumpkin Chest instance
if (plant.thePlantType == PlantType.EndPumpiner)
{
    var enderChest = plant.TryCast<EndPumpiner>();
    if (enderChest != null)
    {
        int slotCap   = enderChest.MaxGridCount;
        int stackCap  = enderChest.stackCount;
        int dmgCap    = enderChest.LimDamage;
        string poolId = enderChest.key;
        var inventory = enderChest.PumpinerPlants; // Shared Dictionary<PlantType, int>
        // Hook EndPumpiner.Add / GetCards / AutoPlacePlant / Check for custom storage or salvage logic
    }
}
```

* **Key Harmony Hook Targets:** `EndPumpiner.Add`, `EndPumpiner.GetCards`, `EndPumpiner.Check`, `EndPumpiner.AutoPlacePlant`, `EndPumpiner.ChangePlant`, `EndPumpiner.OnRemove`, `EndPumpiner.Start`, `Pumpiner.SaveCard`, `Pumpiner.OnClicked`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
