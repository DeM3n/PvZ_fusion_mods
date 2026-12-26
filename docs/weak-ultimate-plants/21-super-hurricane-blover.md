# Entity Anatomy: `SuperHurricaneBlover` (Quetzalcoatl Blover)

* **AdvBuff Pair Index:** `21` (`AdvBuff 42` / `43` — Non-Shop Odyssey Line)
* **PlantType IDs:** `SuperHurricaneBlover` (`998`, *Quetzalcoatl Blover*) | Immediate Base Tier: `HurricaneBlover` (`1420`, *Cyclover*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `SuperHurricaneBlover` *(Quetzalcoatl Blover)*: `300` HP | `0` base attack dmg (`3s` attack interval — hurricane pushback, Dizzy vulnerability & Blover spawning) | `300` Sun | `30s` CD
  * `HurricaneBlover` *(Cyclover, base tier)*: `300` HP | `0` base attack dmg (`3s` attack interval) | `200` Sun | `7.5s` CD
* **Travel Mode Modifiers (`AdvBuff`, Game v4.1):**
  * **`AdvBuff 42` (*Weathering Gale*):** Increases `Quetzalcoatl Blover`'s **Dizzy** effect incoming damage bonus from `20%` → `40%`, and causes its attacks to reduce zombie DR (Damage Reduction) value by `10`.
  * **`AdvBuff 43` (*Swift Winds*):** Reduces `Quetzalcoatl Blover`'s passive `Blover` spawning cooldown from `10s` → `3s`.
* **Evolution Recipe (`BaseOfUltimatePlants`):**
  * `SuperHurricaneBlover` (`998`): `HurricaneBlover` (`Blover` + `Blover`) + `Blover` *(Base seeds in `MixData.BaseOfUltimatePlants`: `3 × Blover (22)`).*
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `HurricaneBlover` $\rightarrow$ `SuperHurricaneBlover`
* **Sub-Species Classes:** None *(single Weak-Ultimate tier; builds on the permanent `HurricaneBlover` / `Shooter` base rather than single-use `Blover`)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Cyclover — PlantType.HurricaneBlover [1420], permanent wind-blowing Shooter)
    public class HurricaneBlover : Shooter
    {
        public bool blowed { get; set; }                           // Active hurricane blow state toggled across AnimStartBlow / AnimEndBlow
        public SortingGroup particle { get; set; }                 // Wind/hurricane VFX SortingGroup synced to the plant's row layer

        public virtual void DieEventMustExecute(DieReason reason); // Unconditional cleanup of active wind state & VFX upon destruction/removal
        public virtual bool SearchUniqueZombie(Zombie zombie);     // Custom Shooter target filter for triggering wind cycles
        public virtual void AnimStartBlow();                       // Animation event opening the blow window & activating hurricane VFX
        public void Blow();                                        // Triggers the primary wind burst
        public void AnimEndBlow();                                 // Animation event closing the blow window and resetting blowed
        public virtual void OnFixedUpdate();                       // Physics-step loop dispatching BlowUpdate() while blowing
        public virtual void BlowUpdate();                          // Per-tick hurricane sweep applying knockback/wind push to filtered zombies
        public bool _BlowUpdate_b__8_0(Zombie z);                  // Compiler-generated predicate filtering target zombies in BlowUpdate()
    }

    // Primary Weak-Ultimate tier (Quetzalcoatl Blover — PlantType.SuperHurricaneBlover [998])
    public class SuperHurricaneBlover : HurricaneBlover
    {
        public virtual void Awake();                               // Initializes Quetzalcoatl Blover state & AttributeEvent Blover-spawn timer
        public virtual void AttributeEvent();                      // Periodic passive callback spawning a Blover (10s base CD -> 3s with AdvBuff 43)
        public virtual void AnimStartBlow();                       // Overrides base blow start for enhanced multi-lane wind & initial target sweep
        public virtual void BlowUpdate();                          // Per-tick hurricane knockback, Dizzy damage-amp debuff (20% -> 40%), and -10 DR shred (AdvBuff 42)
        public bool _AnimStartBlow_b__2_0(Zombie z);               // Compiler-generated zombie filter predicate inside AnimStartBlow()
        public bool _BlowUpdate_b__3_0(Zombie z);                  // Compiler-generated zombie filter predicate inside BlowUpdate()
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Permanent `Shooter`-Based Hurricane Architecture (`HurricaneBlover` → `SuperHurricaneBlover`):**
   * Rather than inheriting the consumable single-use `Blover` class, `HurricaneBlover` (`1420`) and `SuperHurricaneBlover` (`998`) inherit `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter`.
   * On a `3s` attack interval (`attackDamage = 0` — utility/debuff scaling rather than raw projectile damage), `SearchUniqueZombie(Zombie)` detects qualifying ground or airborne threats and triggers the animation-driven blow cycle (`AnimStartBlow()` $\rightarrow$ `Blow()` / `OnFixedUpdate()` $\rightarrow$ `BlowUpdate()` $\rightarrow$ `AnimEndBlow()`), maintaining its active state via `blowed` and visual layer via `particle` (`SortingGroup`), with guaranteed teardown in `DieEventMustExecute(DieReason)`.
2. **Hurricane Knockback, Dizzy Vulnerability & DR Shred (`AnimStartBlow`, `BlowUpdate`, `AdvBuff 42`):**
   * `SuperHurricaneBlover` overrides `AnimStartBlow()` (using predicate `_AnimStartBlow_b__2_0`) and `BlowUpdate()` (using predicate `_BlowUpdate_b__3_0`) to unleash sustained multi-lane hurricanes that knock zombies back and inflict the **Dizzy** vulnerability debuff (particularly lethal against airborne/bounced targets), amplifying incoming damage taken by affected zombies by **`+20%`** at baseline.
   * **`AdvBuff 42` (*Weathering Gale*)** doubles the **Dizzy** incoming damage bonus from **`20%` → `40%`** and causes `Quetzalcoatl Blover`'s attacks to **reduce zombie DR (Damage Reduction) value by `10`**, turning it into a premier late-game Odyssey defense-shredding support against high-DR Bosses and armored waves.
3. **Autonomous `Blover` Spawning (`Awake`, `AttributeEvent`, `AdvBuff 43`):**
   * Initialized in `Awake()`, `SuperHurricaneBlover` leverages `Plant.AttributeEvent()` as a periodic passive trigger to automatically spawn **Blover** plants onto the board every **`10s`** at baseline, providing continual board-wide anti-air disruption and fusion/sacrifice fuel.
   * **`AdvBuff 43` (*Swift Winds*)** slashes the `Blover` spawning cooldown inside `AttributeEvent()` from **`10s` → `3s`** (`>3.3×` spawn cadence), sustaining near-continuous Blover triggers across high-pressure Odyssey stages.

---

## 3. Modding Snippets & Harmony Hook Targets

```csharp
// Check Quetzalcoatl Blover Odyssey modifiers (verified against Game v4.1 runtime dump)
bool hasWeatheringGale = Lawnf.TravelAdvanced((AdvBuff)42); // Dizzy bonus 20% -> 40% + attacks reduce DR value by 10
bool hasSwiftWinds     = Lawnf.TravelAdvanced((AdvBuff)43); // Blover spawning CD 10s -> 3s

// Inspect a live Quetzalcoatl Blover instance
if (plant.thePlantType == PlantType.SuperHurricaneBlover)
{
    var quetz = plant.TryCast<SuperHurricaneBlover>();
    if (quetz != null)
    {
        bool isBlowing = quetz.blowed;
        // Hook SuperHurricaneBlover.BlowUpdate for Dizzy / DR-shred tweaks
        // Hook SuperHurricaneBlover.AttributeEvent for Blover spawning cadence
    }
}
```

* **Key Harmony Hook Targets:** `SuperHurricaneBlover.BlowUpdate`, `SuperHurricaneBlover.AnimStartBlow`, `SuperHurricaneBlover.AttributeEvent`, `SuperHurricaneBlover.Awake`, `HurricaneBlover.SearchUniqueZombie`, `HurricaneBlover.OnFixedUpdate`, `HurricaneBlover.DieEventMustExecute`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
