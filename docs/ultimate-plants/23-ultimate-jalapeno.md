# Entity Anatomy: `UltimateJalapeno` (Cryolina Reaper)

* **Plant Index (`TravelUnlocks`):** `23` (`PlantType.UltimateJalapeno = 977`)
* **Travel Mode Modifiers:** Weak `UltiBuff` = `46` (*Slay the General* / `斩将祭旗`) | Strong `UltiBuff` = `47` (*Obsidian Aegis* / `黑曜护体`)
* **Evolution Recipe:** `ObsidianJalapeno` (Spicicle / `黑曜石辣椒菇`, `PlantType = 1173`, fused from `Ice-shroom` + `Jalapeno`) + `ObsidianJalapeno` (Spicicle) *(CN: `究极黑曜石辣椒菇`)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `UltimateJalapeno` $\rightarrow$ `UltimateJalaPuff`
* **Sub-Species & Related Classes:** `UltimateJalaPuff` (`PlantType.UltimateJalaPuff = 990`; CN: `究极黑曜石小辣椒菇`, switched/fused via `UltimateJalapeno` + `Puff-shroom`) inherits directly from `UltimateJalapeno` and shares Modifiers `46` and `47` via `MixData.BaseOfUltimatePlants`. `ObsidianJalapeno` (`PlantType.ObsidianJalapeno = 1173`; EN: *Spicicle* / CN: `黑曜石辣椒菇`) is the direct fusion material. *(Note: `UltimateJalaNut` [`PlantType.UltimateJalaNut = 969`; EN: **Epic Twin Inferno-nut** / CN: `究极火焰帝果`, inheriting `Plant` $\rightarrow$ `WallNut` $\rightarrow$ `SuperJalaNut` (`968`) $\rightarrow$ `UltimateJalaNut`] is a **separate SP/Epic Ultimate plant** from the Sun-Nut / Flame Emperor Nut lineage with its own modifiers and `AdvBuff 3005` synergy with `UltimateExplodeCannon` — it is **not** a sub-species of `UltimateJalapeno` and does **not** inherit Modifiers `46` or `47`. Likewise, `PuffJalapeno` [`PlantType = 1384`] is a standalone low-tier `Plant` fusion.)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Fusion material: Spicicle / Unstable Obsidian (黑曜石辣椒菇, PlantType = 1173)
    public class ObsidianJalapeno : Plant
    {
        public virtual void Awake();
        public virtual void AttributeEvent();
        public virtual void Update();
        public virtual bool Instead(int theDamage);       // Absorbs board-wide damage for non-redirecting plants
        public virtual void DieEvent(DieReason reason);   // Releases combined Jalapeno + Ice-shroom deathrattle
    }

    // Ultimate tier (Cryolina Reaper / 究极黑曜石辣椒菇, PlantType = 977)
    public class UltimateJalapeno : Plant
    {
        public int count { get; set; }                    // Current stored soul charges (starts at 1; cap 3, or 10 w/ UltiBuff.46)

        public virtual void Awake();                      // Initializes 64,000 toughness, freeze immunity, and status hooks
        public virtual void Start();                      // Grants initial soul charge and registers OnZombieDeath listener
        public virtual void LimCount();                   // Clamps count to max cap (3 base, 10 with UltiBuff.46)
        public void GetEnergy(int max);                   // Advances soul-energy progress toward next charge (per 500 zombie deaths)
        public virtual void DieEvent(DieReason reason);   // Triggers full-board fire-and-ice deathrattle
        public virtual void DieEventMustExecute(DieReason reason); // Mandatory cleanup (unregisters event listeners)
        public virtual void OnDeath();                    // Final death callback
        public virtual void RecoverAll(Plant _plant);     // Consumes 1 charge: rescues dying plant, heals lawn 50% (+1s invuln w/ UltiBuff.47), triggers ice+fire waves
        public void OnZombieDeath(Object value);          // Global zombie death handler (tracks kills & leader deaths w/ UltiBuff.46)
        public virtual void OnAfterInitText();            // Initializes live in-world soul-charge readout
        public string _OnAfterInitText_b__10_0();         // Delegate formatting the live charge counter text
    }

    // Sub-species variant (究极黑曜石小辣椒菇, PlantType = 990) — inherits UltimateJalapeno & shares Modifiers 46 & 47
    public class UltimateJalaPuff : UltimateJalapeno
    {
        public GameObject shieldPrefab { get; set; }      // Prefab for the deployable row-bound protective shield
        public SortingGroup shield { get; set; }          // Active spawned shield visual instance
        public int shieldRow { get; set; }                // Target lane index currently guarded by the shield

        public virtual void Awake();                      // Initializes low-profile / dense-plantable Puff sub-species properties
        public virtual void AttributeEvent();             // Periodic sub-species shield & status tick
        public virtual void OnFixedUpdate();              // Continuous physics-tick shield update
        public virtual void Start();                      // Spawns initial shield and configures starting charge/row
        public virtual void LimCount();                   // Enforces sub-species charge cap (scaled by UltiBuff.46)
        public void UdpateSheildPosition();               // Repositions shield SortingGroup onto shieldRow (note DLL spelling)
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow); // Syncs shield state after Glove relocation
        public virtual void OnDeath();                    // Sub-species death handling & shield teardown
        public virtual void DieEventMustExecute(DieReason reason); // Mandatory cleanup ensuring shield & listeners are destroyed
        public virtual bool OnClicked(Mouse mouse);       // Enters mouse lane-selection mode when clicked
        public void DontSet();                            // Cancels pending mouse row retargeting
        public virtual void SetTargetByMouse(Mouse mouse);// Reassigns shieldRow to the clicked lane and updates shield position
        public virtual void RecoverAll(Plant plant);      // Sub-species rescue/heal trigger (inherits UltiBuff.47 invincibility)
    }

    // Separate SP plant lineage — NOT a sub-species of UltimateJalapeno (Epic Twin Inferno-nut / 究极火焰帝果, PlantType = 969)
    public class SuperJalaNut : WallNut
    {
        public virtual void Awake();
        public virtual void AttributeEvent();
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
        public virtual void LimHealth();
        public virtual void Recover(float health, DamageType damageType, bool particle, bool continuous);
        public virtual void SummonAndRecover();
    }

    public class UltimateJalaNut : SuperJalaNut
    {
        public float coolTime { get; set; }

        public void GetEnergy(int value);
        public virtual void FixedUpdate();
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
        public virtual void SummonAndRecover();
        public virtual void OnAfterInitText();
        public string _OnAfterInitText_b__5_0();
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Soul-Charge Accumulation (`count`, `LimCount`, `GetEnergy`, `OnZombieDeath`, `OnAfterInitText`):**
   * **Cryolina Reaper** (*究极黑曜石辣椒菇*, named after *Carolina Reaper* + *cryo* and styled after *Minecraft*'s Crying Obsidian) is an Odyssey-exclusive guardian plant boasting **64,000 toughness**, **freeze immunity**, and **3,600 ash damage**.
   * Upon planting (`Start()`), it enters the lawn with **1 soul charge** (`count = 1`), capped at **3 charges** by default via `LimCount()` and displayed live over the plant via `OnAfterInitText()` / `_OnAfterInitText_b__10_0()`.
   * `OnZombieDeath(Object value)` listens to global zombie deaths on either side of the field and invokes `GetEnergy(int max)`: every **500 zombie deaths** awards **+1 soul charge** (clamped by `LimCount()`).
2. **Board-Wide Fatal Rescue & Fire-Ice Surge (`RecoverAll`, `DieEvent`, `OnDeath`):**
   * Whenever any plant on the lawn is about to suffer fatal damage (dropping to 1 HP / lethal threshold) while Cryolina Reaper holds at least 1 soul charge (`count > 0`), `RecoverAll(Plant _plant)` consumes **1 charge** to trigger a board-wide "saving grace" (*名刀司命*) rescue:
     * Prevents the dying plant's death (leaving it alive at `1 HP` prior to healing).
     * Restores **50% of maximum HP** to all plants across the lawn.
     * Unleashes a **Jalapeno** fire wave across every row (**3,600 ash damage**, ignoring damage reduction) simultaneously with a full-board **Ice-shroom** freeze pulse.
   * **Deathrattle (`DieEvent`, `DieEventMustExecute`, `OnDeath`):** If Cryolina Reaper itself is destroyed, `DieEvent(DieReason)` unleashes a final full-lawn Jalapeno + Ice-shroom surge while `DieEventMustExecute(DieReason)` guarantees listener cleanup even under forced removals.
3. **Travel Mode Modifiers (`UltiBuff.46` & `UltiBuff.47`):**
   * **Weak Modifier (`UltiBuff.46` — *Slay the General* / `斩将祭旗`, BWIKI `UltiBuffs.047`):**
     * Raises the soul-charge cap in `LimCount()` from **3 $\rightarrow$ 10**.
     * Grants **+1 soul charge** directly inside `OnZombieDeath(Object)` whenever a **Mini-Boss / Leader zombie** (`领袖僵尸`, excluding Ultimate Alpha Squad) is defeated.
     * Shared identically by `UltimateJalaPuff`.
   * **Strong Modifier (`UltiBuff.47` — *Obsidian Aegis* / `黑曜护体`, BWIKI `UltiBuffs.048`):**
     * Whenever `RecoverAll(Plant)` consumes a charge to save and heal plants on the board, additionally grants **1 second of complete invincibility** (immunity to all damage as well as instant-kill crushing) to all healed plants.
     * Shared identically by `UltimateJalaPuff`.
4. **Compact Shield-Row Sub-Species (`UltimateJalaPuff` — `究极黑曜石小辣椒菇`):**
   * Introduced in v3.6 as a direct subclass (`UltimateJalaPuff : UltimateJalapeno`, `PlantType = 990`), obtained by switching/fusing `UltimateJalapeno` with **Puff-shroom** (`小喷菇`).
   * Retains the low-profile (`低矮`) and dense-planting (`合理密植`, stackable per tile) traits of Puff-shroom while inheriting Cryolina Reaper's soul-charge system, fire-and-ice rescue bursts (`RecoverAll(Plant)`), and both Odyssey Modifiers (`UltiBuff.46` & `47`).
   * **Interactive Row Shield (`shieldPrefab`, `shield`, `shieldRow`, `UdpateSheildPosition`, `OnClicked`, `SetTargetByMouse`):** Spawns a lane-bound protective shield (`SortingGroup shield`) anchored to `shieldRow` and driven by `AttributeEvent()` / `OnFixedUpdate()`. Clicking the plant invokes `OnClicked(Mouse)` to enter targeting mode, allowing the player to assign a protected lane via `SetTargetByMouse(Mouse)` (repositioning the visual via `UdpateSheildPosition()`, or aborting via `DontSet()`). Moving the plant with the Glove fires `OnMove(...)` to resynchronize shield coordinates, and `DieEventMustExecute(DieReason)` cleans up the spawned shield upon death.
5. **Non-Sub-Species Distinction (`UltimateJalaNut` — *Epic Twin Inferno-nut* / `究极火焰帝果`):**
   * Despite sharing the `UltimateJala*` naming prefix, `UltimateJalaNut` (`PlantType = 969`) inherits from `Plant` $\rightarrow$ `WallNut` $\rightarrow$ `SuperJalaNut` (`968`, *Twin Inferno-nut* / `火焰帝果`) rather than `UltimateJalapeno`.
   * It belongs to the Sun-Nut / Flame Emperor Nut family, charges `GetEnergy(int value)` / `coolTime` to unleash giant flaming bowling nuts via `SummonAndRecover()`, participates in the `AdvBuff 3005` (*Power Gives Hope*) meteor synergy with `UltimateExplodeCannon` (Vulcannon), and does **not** share `UltiBuff.46` or `UltiBuff.47`.
6. **Harmony Modding Hook Tips:**
   * **Charge Economy & Cap Customization:** Prefix/Postfix `UltimateJalapeno.LimCount()` (and `UltimateJalaPuff.LimCount()`) to alter the base/buffed soul-charge cap, or patch `UltimateJalapeno.GetEnergy(int)` / `OnZombieDeath(Object)` to lower the 500-kill threshold or grant charges on custom zombie types.
   * **Rescue Trigger & Invincibility Tuning:** Patch `UltimateJalapeno.RecoverAll(Plant)` (and override `UltimateJalaPuff.RecoverAll(Plant)`) to customize the 50% heal ratio, add/remove the 1-second invincibility window without `UltiBuff.47`, or intercept rescue triggers before `count` is decremented.
   * **Sub-Species Shield Automation:** Because `UltimateJalaPuff` inherits directly from `UltimateJalapeno`, runtime `plant.TryCast<UltimateJalapeno>()` checks match both `977` and `990` (while `UltimateJalaNut` `969` is properly excluded). To programmatically move `UltimateJalaPuff`'s shield lane without mouse clicks, set `shieldRow` and invoke `UdpateSheildPosition()` (preserving the exact DLL typo `UdpateSheildPosition`).

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
