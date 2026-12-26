# Entity Anatomy: `HypnoCattailGirl` (Mesmer Cattail)

* **AdvBuff Pair Index:** `20` (`AdvBuff 40` / `41` — Non-Shop Odyssey Line)
* **PlantType IDs:** `HypnoCattailGirl` (`993`, *Mesmer Cattail* — Aquatic) | Land Variant: `HypnoCattailGirl_land` (`994`, *Mesmer Cattail* — Terrestrial)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `HypnoCattailGirl` *(Water)*: `300` HP | `300` dmg | `1.5s` interval | `200` Sun | `90s` CD
  * `HypnoCattailGirl_land` *(Land)*: `300` HP | `300` dmg | `1.5s` interval | `200` Sun | `90s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 40` (*Arcane Prowess*):** Halves `Mesmer Cattail`'s active ability cooldown and expands the ability radius by `+0.5` tiles.
  * **`AdvBuff 41` (*Lovebite*):** Hypnotized zombies spawned by `Mesmer Cattail`'s ability deal an additional `30%` true damage that ignores damage reduction when biting.
* **Evolution Recipe (`BaseOfUltimatePlants`):** `CattailGirl` (`252`) + `HypnoShroom` (`8`) → `HypnoCattailGirl` (`993`, Water) / `HypnoCattailGirl_land` (`994`, Land).
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `CattailGirl` $\rightarrow$ `HypnoCattailGirl` $\rightarrow$ `HypnoCattailGirl_land`
* **Variant Classes:** `HypnoCattailGirl_land` *(Terrestrial / Land Form)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Cattail Girl) providing cross-lane homing target search & dual-shot hooks
    public class CattailGirl : Shooter
    {
        public virtual Bullet Shoot1();
        public virtual Bullet Shoot2();
        public virtual GameObject SearchZombie();
        public virtual bool SearchUniqueZombie(Zombie zombie);
        public virtual void DieEventMustExecute(DieReason reason);
    }

    // Primary Weak-Ultimate tier (Mesmer Cattail — Aquatic form, PlantType 993)
    public class HypnoCattailGirl : CattailGirl
    {
        public SkeletonAnimation spineAnim { get; set; }     // Spine skeletal animation controller
        public MaterialPropertyBlock mpb { get; set; }       // Per-instance shader block for brightness/flash updates
        public MeshRenderer meshRenderer { get; set; }       // Spine mesh renderer targeted by SetBrightness
        public SkeletonUtilityBone skillBone { get; set; }   // Spine bone anchor tracking active-ability cast origin
        public float idleTimer { get; set; }                 // Idle state / ability-cadence timer
        public bool canExplde { get; set; }                  // Exact DLL spelling (sic); guards explosion/skill trigger state

        public virtual void Awake();                         // Binds Spine SkeletonAnimation, MeshRenderer/MPB, and TrackEntry callbacks
        public virtual void SetBrightness(float b);          // Writes brightness/highlight scalar into mpb on meshRenderer
        public virtual void OnUpdate(float dt);              // Per-frame Spine state, idleTimer, and cooldown tick
        public virtual void PlantShootUpdate(float dt);      // Firing cadence controller (1.5s base interval)
        public virtual bool Shootable();                     // Guards whether Mesmer Cattail is currently able to fire
        public virtual void OnFixedUpdate();                 // Fixed-step update loop
        public void SpineShoot();                            // Spine animation event bridge dispatching Shoot1 / Shoot2
        public virtual Bullet Shoot1();                      // Primary homing projectile spawn (300 base dmg)
        public virtual Bullet Shoot2();                      // Secondary volley projectile spawn
        public virtual bool OnClicked(Mouse mouse);          // Click handler initiating active-ability targeting mode
        public virtual void SetTargetByMouse(Mouse mouse);   // Resolves mouse-selected target tile/position and casts active ability
        public virtual void DieEventMustExecute(DieReason reason); // Unconditional removal/death cleanup
        public void _Awake_b__5_0(TrackEntry entry);         // Spine TrackEntry callback registered in Awake()
        public void _Awake_b__5_1(TrackEntry entry);         // Secondary Spine TrackEntry callback registered in Awake()
        public void _DieEventMustExecute_b__17_0(Plant p);   // Plant-predicate/callback closure invoked during death teardown
    }

    // Terrestrial / Land variant (Mesmer Cattail — Land form, PlantType 994)
    public class HypnoCattailGirl_land : HypnoCattailGirl
    {
        public virtual void DieEventMustExecute(DieReason reason); // Land-variant death/removal teardown
        public virtual Bullet Shoot1();                            // Land-variant primary shot override
        public virtual Bullet Shoot2();                            // Land-variant secondary shot override
        public void _DieEventMustExecute_b__0_0(Plant p);          // Land-variant teardown Plant closure
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Spine Skeletal Rig & Shader Brightness Pipeline (`spineAnim`, `skillBone`, `mpb`, `meshRenderer`, `SetBrightness`):**
   * Unlike standard Unity `Animator`-driven plants, `HypnoCattailGirl` renders via a **Spine** `SkeletonAnimation` (`spineAnim`) and tracks its cast origin through a `SkeletonUtilityBone` (`skillBone`).
   * `Awake()` binds two Spine `TrackEntry` delegates (`_Awake_b__5_0`, `_Awake_b__5_1`) to synchronize animation completion/transitions with attack and skill logic, while `SetBrightness(float)` pushes shader brightness values via `MaterialPropertyBlock` (`mpb`) onto `meshRenderer` without instantiating per-plant materials.
2. **Homing Volley & Spine-Driven Firing (`PlantShootUpdate`, `Shootable`, `SpineShoot`, `Shoot1`, `Shoot2`):**
   * Inherits `CattailGirl`'s cross-lane homing target acquisition (`SearchZombie()`, `SearchUniqueZombie(Zombie)`), firing `300`-damage attacks on a `1.5s` base interval (`200` Sun, `300` HP, `90s` CD).
   * `PlantShootUpdate(float)` checks `Shootable()` before triggering Spine attack animations; projectile spawning is bridged from the Spine timeline through `SpineShoot()` into `Shoot1()` and `Shoot2()`.
3. **Click-Targeted Mesmerizing Ability & `AdvBuff` Scaling (`OnClicked`, `SetTargetByMouse`, `idleTimer`, `canExplde`):**
   * Clicking the plant enters interactive targeting via `OnClicked(Mouse)` and resolves the player-chosen target location in `SetTargetByMouse(Mouse)`, unleashing Mesmer Cattail's AoE mesmerizing ability that spawns hypnotized zombies to fight for the lawn.
   * **`AdvBuff 40` (*Arcane Prowess*):** Halves the active ability cooldown and increases the ability's AoE radius by `+0.5` tiles.
   * **`AdvBuff 41` (*Lovebite*):** Grants hypnotized zombies spawned by her ability an extra `30%` true damage (bypassing zombie damage reduction) on every bite.
4. **Aquatic vs. Terrestrial Twin Forms (`HypnoCattailGirl` & `HypnoCattailGirl_land`):**
   * Both `HypnoCattailGirl` (`993`, Water) and `HypnoCattailGirl_land` (`994`, Land) share identical `PlantData_Default` stats (`300` HP / `300` dmg / `1.5s` / `200` Sun / `90s` CD), identical `BaseOfUltimatePlants` fusion ingredients (`CattailGirl` + `HypnoShroom`), and the same `HypnoCattailGirl` Spine animation, click-targeting, and `AdvBuff 40`/`41` pipeline.
   * `HypnoCattailGirl_land` subclasses `HypnoCattailGirl` directly and overrides only `Shoot1()`, `Shoot2()`, and `DieEventMustExecute(DieReason)` (with its own `Plant` closure `_DieEventMustExecute_b__0_0`) to adapt firing and teardown behavior for land tiles.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Mesmer Cattail Odyssey modifiers
bool hasArcaneProwess = Lawnf.TravelAdvanced((AdvBuff)40); // Ability CD halved, radius +0.5 tiles
bool hasLovebite      = Lawnf.TravelAdvanced((AdvBuff)41); // Ability-spawned hypno zombies deal +30% true bite dmg

// Match both Water (993) and Land (994) variants via inheritance or PlantType
if (plant.thePlantType == PlantType.HypnoCattailGirl ||
    plant.thePlantType == PlantType.HypnoCattailGirl_land)
{
    var mesmer = plant.TryCast<HypnoCattailGirl>();
    if (mesmer != null)
    {
        // Note exact DLL spelling: canExplde (without 'o')
        bool armed = mesmer.canExplde;
        float idle = mesmer.idleTimer;
        mesmer.SetBrightness(1.2f);
    }
}
```

* **Key Harmony Hook Targets:** `HypnoCattailGirl.OnClicked`, `HypnoCattailGirl.SetTargetByMouse`, `HypnoCattailGirl.SpineShoot`, `HypnoCattailGirl.Shoot1`, `HypnoCattailGirl.Shoot2`, `HypnoCattailGirl.PlantShootUpdate`, `HypnoCattailGirl.DieEventMustExecute`, `HypnoCattailGirl_land.Shoot1`, `HypnoCattailGirl_land.Shoot2`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
