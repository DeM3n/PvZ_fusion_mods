# Entity Anatomy: `CattailLour` (Aristocattail)

* **AdvBuff Pair Index:** `08` (`AdvBuff 16` / `17` — Non-Shop Odyssey Line)
* **PlantType IDs:** `CattailLour` (`926`, *Aristocattail*) | Sub-Species: `PinkOnion` (`973`, *Thunder Bunnyon*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `CattailLour` *(Aristocattail)*: `300` HP | `160` dmg | `1.5s` interval | `250` Sun | `50s` CD
  * `PinkOnion` *(Thunder Bunnyon)*: `300` HP | `100` dmg | `1.5s` interval | `350` Sun | `7.5s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 16` (*Drone Master*):** `Aristocattail` drone attack damage `×3`; `Thunder Bunnyon`'s summoned drone is no longer nerfed and fires `60` shots normally.
  * **`AdvBuff 17` (*Needlework*):** Unlocks **Thunder Bunnyon** (`PinkOnion`) sub-species. `Aristocattail` regular attack damage `×5`; `Thunder Bunnyon` attack damage `×3`.
* **Evolution Recipe (`BaseOfUltimatePlants`):** `CattailPlant` (`1067`, *Cattail*) + `Squalour` (`248`, *Nyan Squash*) → `CattailLour` (`926`); `CattailLour` + `ElectricOnion` (`34`, *Lightning Onion*) → `PinkOnion` (`973`) *(Base seeds: `CattailPlant` + `Squalour`; `+ ElectricOnion` for `PinkOnion`)*.
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `CattailGirl` $\rightarrow$ `CattailPlant` $\rightarrow$ `CattailLour` *(and parallel sub-species branch `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Prismflower` $\rightarrow$ `PinkOnion`)*
* **Sub-Species Classes:** `PinkOnion` *(Thunder Bunnyon)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Cattail) providing homing spike firing
    public class CattailPlant : CattailGirl
    {
        public virtual Bullet Shoot1();
    }

    // Primary Weak-Ultimate tier (Aristocattail)
    public class CattailLour : CattailPlant
    {
        public GameObject flyPrefab { get; set; }     // Drone prefab spawned on summon/supply
        public Transform flyPos { get; set; }         // Anchor transform for orbiting/deployed drones
        public bool skin { get; set; }                // Skin variant toggle
        public int flyCount { get; set; }             // Active summoned drone count
        public int maxShootCount { get; set; }        // Per-drone shot budget (60 shots normally)

        public virtual void AttributeEvent();         // Periodic / trait update hook
        public void Supply(bool onion);               // Summons or replenishes a drone (onion=true for Thunder Bunnyon summon)
        public void FlyUpdate(GameObject fly, bool onion); // Per-tick movement/lifecycle maintenance for a drone instance
        public void ShootUpdate(GameObject fly, ref float timer, ref int shootCount, bool onion); // Drone fire cadence, shot cap, and AdvBuff 16 scaling
        public virtual BulletType GetBulletType();    // Returns Aristocattail homing projectile type
        public virtual Bullet Shoot1();               // Primary homing volley (scaled ×5 by AdvBuff 17)
        public virtual void DieEventMustExecute(DieReason reason); // Unconditional drone cleanup on removal/death
        public Bullet Method_Private_Bullet_BulletMoveWay_byref___c__DisplayClass8_0_0(BulletMoveWay bulletMoveWay, ref __c__DisplayClass8_0 A_2); // Closure helper for volley projectile instantiation
    }

    // Base class for Thunder Bunnyon (Prismflower) providing multi-unit beam/link network
    public class Prismflower : Attacker
    {
        public GameObject prism { get; set; }

        public virtual void Awake();
        public virtual void AttributeEvent();
        public virtual void AttackOtherZombie(Zombie basicZombie, Vector2 center, int damage);
        public GameObject CreateLine(Vector2 startPosition, Vector2 endPosition, float width, int row);
        public void AnimShoot();
        public virtual void SearchZombieUpdate();
        public List<Plant> GetOtherPrismflowers();
        public bool _GetOtherPrismflowers_b__7_0(Plant n);
    }

    // Sub-species chain-lightning / drone-synergy variant (Aristocattail + Lightning Onion = Thunder Bunnyon; unlocked by AdvBuff 17)
    public class PinkOnion : Prismflower
    {
        public GameObject electric { get; set; }      // Chain-lightning / electric arc visual object
        public bool main { get; set; }                // Captain / primary node flag in linked PinkOnion formations

        public virtual void Start();                  // Initializes electric visuals and primary/captain state
        public void SetMain();                        // Elects or assigns this PinkOnion as the primary/captain node
        public virtual void AttributeEvent();         // Periodic lightning/drone trigger maintenance
        public virtual void SearchZombieUpdate();     // Target acquisition and linked-node attack dispatch
        public virtual void AttackOtherZombie(Zombie basicZombie, Vector2 center, int damage); // Chain-lightning propagation to nearby targets
        public IEnumerator Attacking(Zombie targetZombie, Vector2 center, int damage);         // Coroutine executing multi-target electric strikes
        public void ApplyDamage(Zombie zombie, int damage); // Applies strike damage (scaled ×3 by AdvBuff 17)
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Homing Volley & Regular Attack Scaling (`Shoot1`, `GetBulletType`):**
   * `CattailLour` inherits `CattailPlant` (`CattailGirl` $\rightarrow$ `Shooter`), firing cross-lane homing spikes (`160` base dmg, `1.5s` interval) via `Shoot1()` and `GetBulletType()`.
   * **`AdvBuff 17` (*Needlework*)** multiplies `Aristocattail`'s regular attack damage by **`×5`** (`160` → `800` base per shot before external buffs).
2. **Summoned Drone Swarm & `onion` Flag Coupling (`Supply`, `FlyUpdate`, `ShootUpdate`, `maxShootCount`, `DieEventMustExecute`):**
   * `CattailLour` manages autonomous combat drones instantiated from `flyPrefab` at `flyPos`, tracking active units in `flyCount` and per-drone shot limits in `maxShootCount`.
   * Each drone is ticked by `FlyUpdate(GameObject, bool onion)` and fires through `ShootUpdate(GameObject, ref float timer, ref int shootCount, bool onion)`. On removal or death, `DieEventMustExecute(DieReason)` ensures active drones are cleanly torn down.
   * Notice the explicit `bool onion` parameter threaded through `Supply(bool)`, `FlyUpdate(...)`, and `ShootUpdate(...)`: drones summoned by `Thunder Bunnyon` (`onion == true`) are throttled/nerfed by default compared to native `Aristocattail` drones.
   * **`AdvBuff 16` (*Drone Master*)** boosts `Aristocattail`'s drone attack damage by **`×3`** and lifts the `onion == true` nerf so `Thunder Bunnyon`'s summoned drone fires the full **`60` shots** normally.
3. **Thunder Bunnyon Sub-Species (`PinkOnion` on `Prismflower` Chassis):**
   * Unlocked by **`AdvBuff 17` (*Needlework*)** and fused with `ElectricOnion` (`34`, `350` Sun, `300` HP, `100` base dmg, `1.5s` interval, `7.5s` CD).
   * Rather than subclassing `CattailLour`, `PinkOnion` inherits **`Prismflower`** (`Attacker`), leveraging `GetOtherPrismflowers()` and `CreateLine(...)` alongside its `main` captain flag (`SetMain()`) and `electric` visual object to coordinate linked multi-unit lightning attacks.
   * `SearchZombieUpdate()` dispatches the `Attacking(Zombie, Vector2, int)` coroutine, chaining strikes across surrounding zombies via `AttackOtherZombie(...)` and applying damage through `ApplyDamage(Zombie, int)` — multiplied by **`×3`** under **`AdvBuff 17` (*Needlework*)** — while pairing with `CattailLour`'s drone routines (`onion == true`) for aerial fire support.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Aristocattail / Thunder Bunnyon Odyssey modifiers
bool hasDroneMaster = Lawnf.TravelAdvanced((AdvBuff)16); // Drone dmg ×3; Bunnyon drone un-nerfed (60 shots)
bool hasNeedlework  = Lawnf.TravelAdvanced((AdvBuff)17); // Unlocks PinkOnion; Aristocattail ×5 / Bunnyon ×3

// Distinguish Aristocattail vs Thunder Bunnyon (separate inheritance branches!)
if (plant.thePlantType == PlantType.CattailLour)
{
    var aristo = plant.TryCast<CattailLour>();
    // Inspect aristo.flyCount / aristo.maxShootCount, or call aristo.Supply(false)
}
else if (plant.thePlantType == PlantType.PinkOnion)
{
    var bunnyon = plant.TryCast<PinkOnion>();
    // Check bunnyon.main captain status, or hook ApplyDamage / AttackOtherZombie
}
```

* **Key Harmony Hook Targets:** `CattailLour.Shoot1`, `CattailLour.Supply`, `CattailLour.ShootUpdate`, `CattailLour.DieEventMustExecute`, `PinkOnion.SetMain`, `PinkOnion.AttackOtherZombie`, `PinkOnion.ApplyDamage`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
