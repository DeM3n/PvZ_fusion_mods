# Entity Anatomy: `HypnoEmperor` (Empress-shroom)

* **AdvBuff Pair Index:** `00` (`AdvBuff 0` / `1` — Non-Shop Odyssey Line)
* **PlantType IDs:** `HypnoEmperor` (`900`, *Empress-shroom*) | Sub-Species: `HypnoQueen` (`917`, *Enchantress-shroom*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `HypnoEmperor` *(Empress-shroom)*: `300` HP | `0` base attack dmg | `0s` base attack/produce interval *(periodic summon timer driven by `Tick(float)`: `30s` base → `10s` with `AdvBuff 0`)* | `150` Sun | `50s` CD
  * `HypnoQueen` *(Enchantress-shroom)*: `300` HP | `0` base attack dmg | `0s` base attack/produce interval *(periodic summon timer driven by `Tick(float)`: `30s` base → `10s` with `AdvBuff 0`)* | `225` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 0` (*Call to Arms*):** Unlocks **Enchantress-shroom** (`HypnoQueen`) sub-species. Reduces the periodic summon interval for both `Empress-shroom` and `Enchantress-shroom` from `30s` → `10s`.
  * **`AdvBuff 1` (*Elite Corps*):** Enables both `Empress-shroom` and `Enchantress-shroom` to summon **Odyssey Zombies** into their allied summon roster.
* **Evolution Recipe (`BaseOfUltimatePlants`):** `HypnoShroom` (`8`) + `HypnoShroom` (`8`) → `HypnoEmperor` (`900`); `HypnoEmperor` + `CherryBomb` (`2`) → `HypnoQueen` (`917`) *(Base seeds: `2 × HypnoShroom`; `+ CherryBomb` for `HypnoQueen`)*.
* **Inheritance Chain:** `Plant` $\rightarrow$ `HypnoEmperor` $\rightarrow$ `HypnoQueen`
* **Sub-Species Classes:** `HypnoQueen` *(Enchantress-shroom)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Primary Weak-Ultimate tier (Empress-shroom)
    public class HypnoEmperor : Plant
    {
        public int restHealth { get; set; }             // Remaining bite-trigger / hypnosis resilience counter
        public Action<Zombie> onSummon { get; set; }    // Callback invoked whenever a charmed zombie is summoned

        public virtual void Start();                    // Initializes summon state, timers, and restHealth
        public virtual void AttributeEvent();           // Executes Empress-shroom periodic / special attribute trigger
        public virtual void Tick(float dt);             // Advances summon cooldown (30s base -> 10s with AdvBuff 0)
        public virtual void Summon();                   // Selects summon pool (expanded with Odyssey Zombies via AdvBuff 1) and spawns allies
        public void SetZombie(ZombieType waterZombie, List<ZombieType> landZombies, int row); // Lane-aware aquatic vs. land zombie spawn dispatcher
        public void Summon_skin();                      // Cosmetic / skin-variant summon helper
        public virtual void DieEvent(DieReason reason); // On-death retaliation / hypnosis / mushroom-spawn trigger
    }

    // Sub-species explosive/enhanced variant (Empress-shroom + Cherry Bomb = Enchantress-shroom; unlocked by AdvBuff 0)
    public class HypnoQueen : HypnoEmperor
    {
        public virtual void Summon();                   // Overridden summon routine with Enchantress-shroom pool & AdvBuff 1 Odyssey scaling
        public virtual void DieEvent(DieReason reason); // Overridden death effect incorporating Cherry Bomb explosive traits
        public virtual void AttributeEvent();           // Overridden attribute behavior for the Enchantress-shroom sub-species
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Multi-Use Hypnosis & Resilience (`Start`, `restHealth`, `AttributeEvent`, `DieEvent`):**
   * Unlike a single-use `HypnoShroom`, `HypnoEmperor` inherits directly from `Plant` and remains on the lawn (`300` base HP) while tracking multi-use bite/hypnosis triggers via `restHealth` (charming biting zombies repeatedly before expiring, up to its trigger limit).
   * `AttributeEvent()` handles special trait/trigger updates, while `DieEvent(DieReason)` fires the Empress-shroom's on-death fallback effect when destroyed or eaten.
2. **Periodic Allied Zombie Summoning (`Tick`, `Summon`, `SetZombie`, `onSummon`, `Summon_skin`):**
   * `Tick(float dt)` drives the periodic summoning cadence (`30s` default) and invokes `Summon()` (or `Summon_skin()` for skin variants) once ready.
   * `SetZombie(ZombieType waterZombie, List<ZombieType> landZombies, int row)` inspects the target lane type to dispatch either the designated `waterZombie` on aquatic lanes or a selection from `landZombies` on ground lanes, invoking the `onSummon` (`Action<Zombie>`) hook for every spawned allied unit.
   * **`AdvBuff 0` (*Call to Arms*)** cuts the `Tick` / summon interval from `30s` → `10s` (tripling summon throughput) for both `HypnoEmperor` and `HypnoQueen`.
   * **`AdvBuff 1` (*Elite Corps*)** expands the candidate zombie pools passed into `SetZombie(...)` inside `Summon()` so both tiers can deploy high-tier **Odyssey Zombies**.
3. **Enchantress-shroom Sub-Species (`HypnoQueen`):**
   * Unlocked by **`AdvBuff 0` (*Call to Arms*)** and fused by adding `CherryBomb` (`2`) onto `HypnoEmperor` (`225` Sun, `300` HP, `50s` CD).
   * Inherits `HypnoEmperor`'s `Tick(float)`, `restHealth`, `SetZombie(...)`, and `onSummon` plumbing, while overriding `Summon()`, `AttributeEvent()`, and `DieEvent(DieReason)` to layer Cherry-Bomb-infused offensive/explosive behavior and upgraded summon logic on top of the Empress-shroom chassis.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Empress-shroom / Enchantress-shroom Odyssey modifiers
bool hasCallToArms = Lawnf.TravelAdvanced((AdvBuff)0); // Unlocks HypnoQueen + summon 30s -> 10s
bool hasEliteCorps = Lawnf.TravelAdvanced((AdvBuff)1); // Enables Odyssey Zombies in summon pool

// Distinguish Empress-shroom vs Enchantress-shroom and attach a summon listener
if (plant.thePlantType == PlantType.HypnoEmperor)
{
    var empress = plant.TryCast<HypnoEmperor>();
    // Hook Summon / SetZombie / Tick / DieEvent, or inspect empress.restHealth
}
else if (plant.thePlantType == PlantType.HypnoQueen)
{
    var enchantress = plant.TryCast<HypnoQueen>();
    // Hook HypnoQueen.Summon / AttributeEvent / DieEvent
}
```

* **Key Harmony Hook Targets:** `HypnoEmperor.Tick`, `HypnoEmperor.Summon`, `HypnoEmperor.SetZombie`, `HypnoEmperor.DieEvent`, `HypnoQueen.Summon`, `HypnoQueen.AttributeEvent`, `HypnoQueen.DieEvent`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
