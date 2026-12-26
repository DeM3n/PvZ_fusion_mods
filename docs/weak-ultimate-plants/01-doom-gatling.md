# Entity Anatomy: `DoomGatling` (Gatling Doom)

* **AdvBuff Pair Index:** `01` (`AdvBuff 2` / `3` — Non-Shop Odyssey Line)
* **PlantType IDs:** `DoomGatling` (`907`) | Sub-Species: `GatlingDoomScaredy` (`930`) | SP Variants: `UltimateDoomGatling` (`971`), `UltimateDoomScaredy` (`972`, class `UltimateDoomScared`)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `DoomGatling` *(Gatling Doom)*: `300` HP | `300` dmg | `1.5s` interval | `525` Sun | `50s` CD
  * `GatlingDoomScaredy` *(Gatling Frenzy-shroom)*: `300` HP | `300` dmg | `1.5s` interval | `450` Sun | `50s` CD
  * `UltimateDoomGatling` *(SP Gatling Doom)*: `300` HP | `300` dmg | `1.5s` interval | `650` Sun | `50s` CD
  * `UltimateDoomScaredy` *(SP Gatling Frenzy-shroom)*: `300` HP | `300` dmg | `1.5s` interval | `575` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 2` (*Overclock*):** Unlocks **Gatling Frenzy-shroom** (`GatlingDoomScaredy`) sub-species. `Gatling Doom` no longer rests after firing an Ultimate Doom Shell *(also applies to SP variants)*.
  * **`AdvBuff 3` (*Overkill*):** `Gatling Doom` now fires an Ultimate Doom Shell every 4th shot; `Gatling Frenzy-shroom` shares this effect *(also applies to SP variants)*.
  * **`AdvBuff 7000` (*SP Evolution*):** Unlocks **SP Gatling Doom** (`UltimateDoomGatling`) and **SP Gatling Frenzy-shroom** (`UltimateDoomScaredy` / class `UltimateDoomScared`) — upgrade in-place with `DoomShroom` (*Doom-shroom*).
  * **2-Plant Synergy (`AdvBuff 3006`):** Paired with `UltimateGatlingBlover` (*Cherrybomber Drone*) + `GatlingDoomScaredy` (*Gatling Frenzy-shroom*) — when stacked on the same tile, consecutive attacks ramp up projectile count per volley (decays when idle).
* **Evolution Recipe (`BaseOfUltimatePlants`):** `GatlingPea` + `DoomShroom` (Base seeds: `4 × Peashooter` + `DoomShroom`; `+ ScaredyShroom` for `GatlingDoomScaredy`; `+ DoomShroom` for SP `UltimateDoomGatling` / `UltimateDoomScaredy`).
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `DoomGatling` *(and `Shooter` $\rightarrow$ `UltimateDoomGatling`; sub-species branch `ScaredyDoom` $\rightarrow$ `GatlingDoomScaredy` $\rightarrow$ `UltimateDoomScared`)*
* **Sub-Species & SP Classes:** `GatlingDoomScaredy`, `UltimateDoomGatling`, `UltimateDoomScared` *(maps to `PlantType.UltimateDoomScaredy`)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Primary Weak-Ultimate tier (Gatling Doom)
    public class DoomGatling : Shooter
    {
        public int doomTimes { get; set; } // Shot counter tracking Ultimate Doom Shell cadence

        public virtual Bullet Shoot1();    // Fires Doom volley & triggers Ultimate Doom Shell / post-shell rest
    }

    // Sub-species variant (Gatling Doom + Scaredy-shroom = Gatling Frenzy-shroom; unlocked by AdvBuff 2)
    public class GatlingDoomScaredy : ScaredyDoom
    {
        public int doomTimes { get; set; } // Shot counter shared with Overkill (AdvBuff 3) 4th-shot shell cycle
        public float timer { get; set; }   // Internal firing/frenzy pacing timer

        public virtual Bullet Shoot1();    // Frenzy-shroom Doom volley & Ultimate Doom Shell cadence
    }

    // SP Evolution tier (DoomGatling + Doom-shroom = SP Gatling Doom; unlocked by AdvBuff 7000)
    public class UltimateDoomGatling : Shooter
    {
        public virtual Bullet Shoot1();    // Enhanced SP Doom Gatling volley (inherits AdvBuff 2 & 3)
    }

    // SP Sub-species tier (PlantType.UltimateDoomScaredy; unlocked by AdvBuff 7000)
    public class UltimateDoomScared : GatlingDoomScaredy
    {
        public float coordination { get; set; } // Synergy/consecutive-attack ramp accumulator (decays while idle)

        public virtual void ScaredEvent();                             // Overrides ScaredyDoom proximity/frenzy reaction
        public virtual void PlantShootUpdate(float dt);                // Per-tick shoot & coordination update loop
        public virtual Bullet Shoot1();                                // Primary SP Frenzy-shroom volley
        public Bullet SetBullet(Vector3 offset, int bonusDamage);      // Spawns offset spread projectile with bonus damage
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Doom Shell Cycle & Rest Removal (`DoomGatling.doomTimes`, `Shoot1`):**
   * `DoomGatling` fires rapid Doom projectile volleys (`300` base dmg, `1.5s` interval) and increments `doomTimes` inside `Shoot1()` to cycle into an **Ultimate Doom Shell**; by default it pauses to rest after firing an Ultimate Doom Shell.
   * With **`AdvBuff 2` (*Overclock*)**, the post-shell rest period is removed completely for sustained fire *(also applies to SP variants)*.
   * With **`AdvBuff 3` (*Overkill*)**, the `doomTimes` threshold shortens so an **Ultimate Doom Shell** fires every 4th shot *(shared across `DoomGatling`, `GatlingDoomScaredy`, and both SP variants)*.
2. **Frenzy-shroom Sub-Species (`GatlingDoomScaredy : ScaredyDoom`, `doomTimes`, `timer`, `Shoot1`):**
   * Unlocked via **`AdvBuff 2` (*Overclock*)** and fused with `ScaredyShroom` (`450` Sun — `75` Sun cheaper than `DoomGatling`).
   * Inherits `ScaredyDoom`'s Frenzy-shroom behavior while maintaining its own `doomTimes` counter and `timer` inside `Shoot1()`, and shares **`AdvBuff 3` (*Overkill*)** for 4th-shot Ultimate Doom Shells.
3. **SP Evolution Upgrades (`UltimateDoomGatling`, `UltimateDoomScared`, `AdvBuff 7000`):**
   * Unlocked via **`AdvBuff 7000` (*SP Evolution*)** by upgrading `DoomGatling` or `GatlingDoomScaredy` in-place with `DoomShroom` (`650` Sun / `575` Sun).
   * Both SP variants automatically inherit **`AdvBuff 2`** and **`AdvBuff 3`**.
   * **Type-Name Mapping Quirk:** `PlantType.UltimateDoomScaredy` (`972`) is backed by class **`Il2Cpp.UltimateDoomScared`** (without the trailing `y`), which subclasses `GatlingDoomScaredy`.
4. **SP Volley Ramp, Offset Projectiles & Synergy (`UltimateDoomScared.coordination`, `PlantShootUpdate`, `SetBullet`, `ScaredEvent`, `AdvBuff 3006`):**
   * `UltimateDoomScared` overrides `ScaredEvent()`, `PlantShootUpdate(float dt)`, and `Shoot1()`, and exposes `SetBullet(Vector3 offset, int bonusDamage)` to emit multi-offset projectiles with additive bonus damage.
   * The `coordination` float tracks consecutive firing ramp-up and idle decay, tying directly into **2-Plant Synergy `AdvBuff 3006`** (*Cherrybomber Drone* `UltimateGatlingBlover` + *Gatling Frenzy-shroom* `GatlingDoomScaredy` / `UltimateDoomScaredy`), which scales projectile count per volley when both are stacked on the same tile.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Weak-Ultimate modifiers, SP unlock, and 2-plant Synergy via Lawnf.TravelAdvanced
bool hasOverclock   = Lawnf.TravelAdvanced((AdvBuff)2);
bool hasOverkill    = Lawnf.TravelAdvanced((AdvBuff)3);
bool hasSpEvolution = Lawnf.TravelAdvanced((AdvBuff)7000);
bool hasDroneCombo  = Lawnf.TravelAdvanced((AdvBuff)3006);

// Detect any member of the Gatling Doom family
bool isDoomGatlingFamily = plant.thePlantType is PlantType.DoomGatling
    or PlantType.GatlingDoomScaredy
    or PlantType.UltimateDoomGatling
    or PlantType.UltimateDoomScaredy;

// Note: PlantType.UltimateDoomScaredy (972) maps to class Il2Cpp.UltimateDoomScared
if (plant.thePlantType == PlantType.UltimateDoomScaredy)
{
    var spScaredy = plant.TryCast<UltimateDoomScared>();
    float ramp = spScaredy.coordination;
}
```

* **Key Harmony Hook Targets:** `DoomGatling.Shoot1`, `GatlingDoomScaredy.Shoot1`, `UltimateDoomGatling.Shoot1`, `UltimateDoomScared.Shoot1`, `UltimateDoomScared.PlantShootUpdate`, `UltimateDoomScared.SetBullet`, `UltimateDoomScared.ScaredEvent`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
