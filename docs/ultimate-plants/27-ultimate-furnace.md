# Entity Anatomy: `UltimateFurnace` (Ultimate Firnace)

* **Plant Index (`TravelUnlocks`):** `27` (`PlantType.UltimateFurnace = 5004`)
* **Travel Mode Modifiers:** Weak `UltiBuff` = `54` (*Perseverance Aura* / `坚毅灵光`) | Strong `UltiBuff` = `55` (*Vitality Surge* / `生机翻涌`)
* **Evolution Recipe:** `SuperFurnace` (Firnurse / `超级小松炉`, `PlantType = 1234`, fused from `PineFurnace` [Firnace / `小松炉`, `PlantType = 35`] absorbing `LotusAloes` [Aloe Alba / `芦荟医师`, `PlantType = 1227`]) + `ThornsAloes` (Snowmold Aloe / Snowthorn Aloe / `雪棘芦荟`, enum `PlantType.ThronsAloes = 1409`, fused from `Thorns` + `WaterAloes`) — ordered fusion (`SuperFurnace` absorbs `ThornsAloes`) *(CN: `究极小松炉`; EN community/wiki aliases: Ultimate Pine Furnace / Ultimate Enhanced Small Pine Stove)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `PineFurnace` $\rightarrow$ `AdvancedFurnuce` $\rightarrow$ `SuperFurnace` $\rightarrow$ `UltimateFurnace` *(note exact DLL spelling `AdvancedFurnuce`)*
* **Sub-Species & Related Classes:** **No sub-species** exist for `UltimateFurnace` in `Assembly-CSharp.dll` (`PlantType = 5004`). The intermediate `AdvancedFurnuce` class backs the temporary high-heat furnace variants (`SpruceFurnace = 1223`, `ShulkFurnace = 1224`, `IceFurnace = 1225`, `WaterFurnace = 1226`, `BambooFurnace = 1265`, `ThornsFurnace = 1480`, `TumbleFurnace = 1481`, `SwordFurnace = 1482`, `ShieldFurnace = 1483`) generated via `PineFurnace.mixDic`. `LotusAloes` (`PlantType = 1227`) and `ThornsAloes` (`PlantType.ThronsAloes = 1409`) are the Aloe-line fusion materials for `SuperFurnace` and `UltimateFurnace`, respectively. *(Note: `Bullet_lunarEssence` [`BulletType = 247`] belongs to the Lunar/Star plant family and is unrelated to `UltimateFurnace`'s essence mechanic.)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Base furnace tier (Firnace / 小松炉, PlantType = 35)
    public class PineFurnace : Plant
    {
        public Dictionary<PlantType, PlantType> mixDic { get; set; } // Maps absorbable snowfield plants -> AdvancedFurnuce PlantTypes

        public virtual void Awake();
        public virtual void AttributeEvent();                        // Periodic 3s ice-block melting & single-tile thermal protection
        public void MixAward(Plant plant);                           // Rewards/conversion handler when absorbing a plant into high-heat form
    }

    // Intermediate high-heat tier (高热小松炉 variants; note exact DLL spelling: AdvancedFurnuce)
    public class AdvancedFurnuce : PineFurnace
    {
        public PlantType type { get; set; }                          // PlantType of the absorbed fuel plant / variant

        public virtual void Awake();
        public virtual void AttributeEvent();                        // 3x3 high-heat burn tick, sun return & burn-duration countdown
        public virtual void OnAfterInitText();                       // Initializes live burn-timer / status readout
        public string _OnAfterInitText_b__3_0();                     // Delegate formatting live in-world status text
    }

    // Immediate base tier (Firnurse / 超级小松炉, PlantType = 1234)
    public class SuperFurnace : AdvancedFurnuce
    {
        public float timer { get; set; }                             // Internal cadence timer for periodic healing/aura pulses

        public virtual void Start();
        public virtual void Near(int column, int row);               // Evaluates 3x3 aura coverage & neighboring tile interactions
        public virtual void GetShield(float value);                  // Shield acquisition hook on the furnace unit
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow); // Re-syncs 3x3 aura on Glove move
        public virtual void AttributeEvent();                        // Periodic 3x3 thermal protection, ice melting & thaw-attribution tick
        public void MixUpdate();                                     // Updates fusion/absorption state of nearby or underlying plants
        public virtual void Update();
        public virtual void ShootUpdate();                           // Drives periodic aura/essence discharge cycle
        public virtual void AnimShoot();                             // Animation event executing the 3x3 pulse effect
    }

    // Ultimate tier (Ultimate Firnace / 究极小松炉, PlantType = 5004)
    public class UltimateFurnace : SuperFurnace
    {
        public GameObject es1 { get; set; }                          // Visual orb indicator for backup essence slot 1
        public GameObject es2 { get; set; }                          // Visual orb indicator for backup essence slot 2
        public GameObject es3 { get; set; }                          // Visual orb indicator for backup essence slot 3
        public int _essenceCount { get; set; }                       // Backing field for stored backup essences (0..3)
        public int EssenceCount { get; set; }                        // Property syncing _essenceCount with es1/es2/es3 visibility

        public virtual void Near(int column, int row);               // 3x3 aura evaluation & 5x5 UltimateFurnace mutual-exclusion check
        public void EssenceUpdate();                                 // Async loop generating +1 backup essence every 15s (7.5s w/ UltiBuff.55)
        public virtual void InfluenceByIceShroom();                  // Immediately grants +1 backup essence upon Ice-shroom activation
        public virtual void AttributeEvent();                        // Infinite-burn 3s periodic Essence pulse trigger
        public virtual void OnFixedUpdate();                         // Monitors 3x3 emergency thresholds (frozen, <34% HP, >66% curse, full orbs)
        public void DropEssence();                                   // Consumes 1 backup essence and immediately deploys an Essence burst
        public virtual void AnimShoot();                             // Executes Essence burst: ice dmg, +10 snow charge, heal/shield, thaw/unsilence
    }

    // Fusion material for SuperFurnace: Aloe Alba (芦荟医师, PlantType = 1227)
    public class LotusAloes : Plant
    {
        public virtual void Awake();
        public virtual void AttributeEvent();
        public void AnimShoot();
        public virtual void OnAfterInitText();
        public virtual void InfluenceByIceShroom();
        public string _OnAfterInitText_b__3_0();
    }

    // Fusion material for UltimateFurnace: Snowmold Aloe / Snowthorn Aloe (雪棘芦荟, PlantType.ThronsAloes = 1409)
    public class ThornsAloes : Thrower
    {
        public GameObject blackBall { get; set; }

        public virtual void PlantShootUpdate();
        public virtual Bullet Shoot1();
        public virtual void OnAfterInitText();
        public virtual void InfluenceByIceShroom();
        public bool _Shoot1_b__2_0(Plant a);
        public string _OnAfterInitText_b__3_0();
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Snowfield Furnace Lineage (`PineFurnace` $\rightarrow$ `AdvancedFurnuce` $\rightarrow$ `SuperFurnace`):**
   * **`PineFurnace` (*Firnace* / `小松炉`, `PlantType = 35`):** An aerial/hovering snowfield guardian plant that does not consume ground space. It protects its own tile against snowfield freezing (cutting freeze duration by 75% and melting ice blocks every 3 seconds for bonus sun via `AttributeEvent()`), and uses `mixDic` + `MixAward(Plant)` to absorb underlying snowfield plants into temporary high-heat `AdvancedFurnuce` forms.
   * **`AdvancedFurnuce` (note exact DLL typo):** Represents the temporary high-heat furnace variants (`SpruceFurnace`, `ShulkFurnace`, `IceFurnace`, `WaterFurnace`, `BambooFurnace`, `ThornsFurnace`, `TumbleFurnace`, `SwordFurnace`, `ShieldFurnace`). Expands thermal protection to a **3×3** zone while burning (`type` tracks the absorbed variant; `OnAfterInitText()` displays remaining duration), generates sun returns, and reverts to base `PineFurnace` once its burn timer expires.
   * **`SuperFurnace` (*Firnurse* / `超级小松炉`, `PlantType = 1234`):** Formed by fusing `PineFurnace` with `LotusAloes` (*Aloe Alba* / `芦荟医师`, `1227`). Upgrades the furnace into a sustained 3×3 healer/charger (`timer`, `ShootUpdate()`, `AnimShoot()`, `MixUpdate()`), synchronizes its coverage across Glove relocations (`OnMove(...)`, `Near(int, int)`), and causes zombie-thawed frozen plants within its aura to count as plant-thawed.
2. **Infinite Burn, 3×3 Protection & 5×5 Placement Limit (`Near`, `AttributeEvent`, `AnimShoot`):**
   * Introduced in v3.9 (`SuperFurnace` + `ThornsAloes`, replacing an earlier scrapped test recipe using Water-Bamboo as `究极冬笋松炉`), **`UltimateFurnace`** (*Ultimate Firnace* / `究极小松炉`) eliminates finite fuel decay completely (**infinite burn duration**).
   * It protects all allied plants in a **3×3** tile radius, while enforcing a **5×5 mutual-exclusion zone** around itself (`Near(int column, int row)`) so no second `UltimateFurnace` can be planted within 2 tiles in any direction.
   * **Regular Essence Pulse (every 3 seconds via `AttributeEvent()` / `AnimShoot()`):**
     * Deals melting damage to ice blocks in range.
     * Grants **+10 energy charges** to snowfield plants in its 3×3 zone.
     * Restores **100 HP** to all protected plants in range.
     * Grants **+100 shield** specifically to snowfield plants in range.
     * Cleanses **frozen / frosted / silenced** statuses from **1** affected plant inside its 3×3 aura.
3. **Backup Essence Reserves & Emergency Auto-Drop (`es1`–`es3`, `EssenceCount`, `EssenceUpdate`, `InfluenceByIceShroom`, `OnFixedUpdate`, `DropEssence`):**
   * `UltimateFurnace` maintains up to **3 stored backup essences**, backed by `_essenceCount` / `EssenceCount` and visualized as three floating orb GameObjects (`es1`, `es2`, `es3`).
   * **Generation:** `EssenceUpdate()` (compiled with an internal async state machine `_EssenceUpdate_d__8`) passively generates **+1 backup essence every 15 seconds** up to the cap of 3. Triggering an Ice-shroom invokes `InfluenceByIceShroom()`, **immediately granting +1 backup essence**.
   * **Emergency Auto-Deployment (`OnFixedUpdate`, `DropEssence`):** Every physics tick, `OnFixedUpdate()` scans protected plants in the 3×3 aura and immediately calls `DropEssence()` to expend a backup essence and unleash an extra Essence burst whenever any of the following conditions are met:
     1. Any protected plant is **frozen / encased in ice**;
     2. Any protected plant drops below **34% HP**;
     3. Any protected plant exceeds a **66% curse ratio** (`诅咒比例 > 66%`);
     4. Stored backup essences reach the **maximum cap of 3** (automatically discharging rather than wasting generation).
4. **Travel Mode Modifiers (`UltiBuff.54` & `UltiBuff.55`):**
   * **Weak Modifier (`UltiBuff.54` — *Perseverance Aura* / `坚毅灵光`, BWIKI `UltiBuffs.054`):**
     * Whenever an Essence pulse from `UltimateFurnace` lands/executes (`AnimShoot()` / `DropEssence()`), every protected plant in its 3×3 range gains a **+0.2% increase to its maximum toughness cap** (scaled from base toughness; refreshes per round and stacks across pulses during a round).
   * **Strong Modifier (`UltiBuff.55` — *Vitality Surge* / `生机翻涌`, BWIKI `UltiBuffs.055`):**
     * **Doubles (`2×`)** Essence HP healing (`100` $\rightarrow$ `200`) and snowfield-plant shield restoration (`100` $\rightarrow$ `200`).
     * Expands per-pulse freeze/silence cleansing from **1 plant $\rightarrow$ 3 plants** simultaneously.
     * **Doubles (`2×`)** passive backup essence generation speed inside `EssenceUpdate()` (`15s` $\rightarrow$ `7.5s` per orb).
5. **Harmony Modding Hook Tips:**
   * **Essence Output & Buff Scaling:** Prefix/Postfix `UltimateFurnace.AnimShoot()` to customize the 100 HP heal, 100 snow-plant shield, +10 snowfield energy charge, cleanse target count (1 vs. 3), or the +0.2% max-toughness bonus without requiring `UltiBuff.54`/`55`.
   * **Backup Essence Economy & Triggers:** Patch `UltimateFurnace.EssenceCount` setter or `UltimateFurnace.DropEssence()` to adjust orb consumption, trigger custom visual effects on `es1`/`es2`/`es3`, or keep reserves full. Patch `UltimateFurnace.OnFixedUpdate()` to modify the `< 34%` HP or `> 66%` curse emergency deployment thresholds, and patch `InfluenceByIceShroom()` to alter Ice-shroom orb generation.
   * **Bypassing the 5×5 Spacing Restriction:** Intercept `UltimateFurnace.Near(int, int)` (or placement validation checks querying `PlantType.UltimateFurnace = 5004`) if you want to allow overlapping `UltimateFurnace` auras. When inspecting or patching the intermediate base class, preserve the exact DLL spelling `AdvancedFurnuce` (and `PlantType.ThronsAloes` when referencing the Snowmold Aloe enum value `1409`).

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
