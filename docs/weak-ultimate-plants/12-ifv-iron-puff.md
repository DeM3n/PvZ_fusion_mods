# Entity Anatomy: `IFVIronPuff` (Buck-shroom Squad)

* **AdvBuff Pair Index:** `12` (`AdvBuff 24` / `25` — Non-Shop Odyssey Line)
* **PlantType IDs:** `IFVIronPuff` (`942`, *Buck-shroom Squad*) | Sub-Species: `IFVBlover` (`961`, *Buck-strike Squadron*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `IFVIronPuff` *(Buck-shroom Squad)*: `6,000` HP | `80` base attack dmg | `1s` attack interval | `0s` produce interval | `250` Sun | `50s` CD
  * `IFVBlover` *(Buck-strike Squadron)*: `6,000` HP | `80` base attack dmg | `0s` base attack/produce interval *(aerial barrage driven by spawned `IFVWingman` drone + `AnimBlow()`)* | `250` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`, Game v4.1):**
  * **`AdvBuff 24` (*Deadeye*):**
    * `Buck-shroom Squad` (`IFVIronPuff`): Expected Sniper headshot frequency increased to once every **`5s`**.
    * `Buck-strike Squadron` (`IFVBlover`): Attack damage **`×3`**.
  * **`AdvBuff 25` (*Shell Shock*):**
    * Unlocks **Buck-strike Squadron** (`IFVBlover`) sub-species.
    * `Buck-shroom Squad` (`IFVIronPuff`): Flak cannon knockback **`×2`**, attack damage **`×3`**.
    * `Buck-strike Squadron` (`IFVBlover`): Attack damage **`×3`**.
  * **Ascension Modifier (`AdvBuff 12011` — *Ascend: Ricochet*):** `Buck-shroom Squad` can no longer headshot, but its piercing sniper shots ricochet off lawn edges (like `SplitPea`) up to `(number of pierces + 2)` times.
* **Evolution Recipe (`BaseOfUltimatePlants`):** `IronPuff` / armored Puff-Pea-Bucket squad + `Magnetshroom` (`25`) → `IFVIronPuff` (`942`); `IFVIronPuff` + `Blover` (`22`) → `IFVBlover` (`961`) *(Base seeds: `3 × SmallPuff` (`6`) + `BucketPlant` (`224`) + `Peashooter` (`0`) + `Magnetshroom` (`25`); `+ Blover` (`22`) for `IFVBlover`)*.
* **Inheritance Chain:**
  * Primary: `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `IronPuff` $\rightarrow$ `IFVIronPuff`
  * Sub-Species: `Plant` $\rightarrow$ `Blover` $\rightarrow$ `IFVBlover` *(spawns `IFVWingman : MonoBehaviour`)*
* **Sub-Species & Companion Classes:** `IFVBlover` *(Buck-strike Squadron)*, `IFVWingman` *(mobile aerial attack-drone controller spawned by `IFVBlover`)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (armored iron-bucket Puff shooter)
    public class IronPuff : Shooter
    {
        public virtual Bullet Shoot1(); // Base straight-lane iron-puff shot
    }

    // Primary Weak-Ultimate tier (Buck-shroom Squad)
    public class IFVIronPuff : IronPuff
    {
        public float sniperTimer { get; set; }       // Cooldown tracker for independent sniper rifle shots
        public float pultTimer { get; set; }         // Cooldown tracker for anti-air / lobbed flak cannon
        public Transform shoot_pult { get; set; }    // Muzzle transform for flak / lobber turret
        public Transform shoot_sniper { get; set; }  // Muzzle transform for sniper rifle
        public SortingGroup heart { get; set; }      // Magnetic core SortingGroup
        public Transform heartTransform { get; set; }// Magnetic core transform rig
        public Transform pult { get; set; }          // Flak / lobber turret pivot transform
        public Zombie targetZombie2 { get; set; }    // Secondary lock-on target (flak / sniper)

        public virtual void Awake();                 // Initializes sub-turret rigs and timers
        public virtual Bullet Shoot1();              // Primary straight-lane armored shot (overrides IronPuff.Shoot1)
        public virtual Bullet Shoot2();              // Flak / lobber cannon shot fired from shoot_pult
        public void PierceZombie(Vector2 start, Vector2 target, int count, int damage, DamageType damageType); // Entry point for piercing sniper raycast / headshot check
        public UniTask PierceZombieRecursive(Vector2 start, Vector2 direction, float remainingDistance, int remainingPierce, DamageType damageType, int currentBounceCount, int maxPierceForBounce, int originalDamage, int hitCount); // Async recursive pierce & lawn-edge ricochet solver (AdvBuff 12011)
        public void FromTo(Vector2 from, Vector2 to);// Renders tracer / line visual between two world points
        public void AnimShoot3();                    // Animation event firing the 3rd squad weapon (sniper)
        public virtual void Tick(float dt);          // Master per-tick update dispatching auxiliary weapon timers
        public void PultUpdate(float dt);            // Drives pultTimer and anti-air / ground flak engagement
        public Zombie TryGetFlyingZombie();          // Scans for aerial zombies prioritized by the flak cannon
        public bool CheckAir(Zombie zombie);         // Validates whether a candidate zombie is an eligible flying target
        public void ExtraShootUpdate(float dt);      // Drives sniperTimer and autonomous sniper target acquisition
        public bool PultSearch();                    // Returns true if a valid flak/lobber target is in range
        public Zombie SniperSearch();                // Acquires cross-lawn target for the sniper rifle
        public bool CheckZombie(Zombie zombie);      // Shared target eligibility predicate
    }

    // Sub-species aerial variant (Buck-shroom Squad + Blover = Buck-strike Squadron; unlocked by AdvBuff 25)
    public class IFVBlover : Blover
    {
        public GameObject targetPrefab { get; set; } // Ground strike-reticle prefab for tile designation
        public GameObject wingmanPrefab { get; set; }// Attack-drone prefab (carries IFVWingman)
        public IFVWingman wingman { get; set; }      // Active spawned wingman drone bound to this unit

        public void SetWingman();                    // Instantiates & links wingman from wingmanPrefab
        public virtual void AnimBlow();              // Overrides Blover.AnimBlow() for gust / squadron launch behavior
    }

    // Companion mobile attack-drone MonoBehaviour operated by IFVBlover
    public class IFVWingman : MonoBehaviour
    {
        public Animator anim { get; set; }           // Drone animation controller
        public SortingGroup sortingGroup { get; set; }// Airborne render-order SortingGroup
        public Plant from { get; set; }              // Owning IFVBlover plant instance
        public Board board { get; set; }             // Active Board reference
        public List<Transform> shoots { get; set; }  // Multi-barrel muzzle transforms for aerial metal-pea barrages
        public Transform shadow { get; set; }        // Ground shadow transform tracking drone position
        public PlantType fromType { get; set; }      // Owner PlantType (PlantType.IFVBlover)
        public Vector2 shootRoad { get; set; }       // Firing trajectory / strafing vector
        public LayerMask zombieLayer { get; set; }   // LayerMask used to detect zombies under targetGrid
        public Vector2Int targetGrid { get; set; }   // Current destination tile (col, row) on the lawn
        public bool nearTarget { get; set; }         // True once the drone arrives over targetGrid
        public bool hasTarget { get; set; }          // True while a valid target tile/zombie lock is active

        public void Awake();
        public void Start();
        public void Update();
        public void FixedUpdate();
        public void SearchUpdate();                  // Scans the board for a new target tile when idle
        public void SetTarget(Vector2Int target);    // Directs the wingman drone to a specific lawn tile (autonomous or player command)
        public void PositionUpdate();                // Moves the drone smoothly toward targetGrid and updates shadow
        public void AnimShoot();                     // Animation event unleashing metal-pea volley from shoots
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Tri-Weapon Armored Squad Architecture (`IFVIronPuff`, `Shoot1`, `Shoot2`, `AnimShoot3`, `Tick`):**
   * Combining `3 × SmallPuff`, `BucketPlant`, `Peashooter`, and `Magnetshroom` produces a heavily armored `6,000` HP front/mid-line multi-role squad (`80` base dmg, `1s` base interval) anchored by a magnetic core (`heart` / `heartTransform`).
   * `Tick(float dt)` orchestrates three distinct weapon channels concurrently:
     1. **Straight-Lane Shooter (`Shoot1`):** Inherits `IronPuff : Shooter` firing cadence (`1s`) for sustained lane suppression.
     2. **Anti-Air / Lobbed Flak Cannon (`PultUpdate`, `PultSearch`, `TryGetFlyingZombie`, `CheckAir`, `Shoot2`):** Advances `pultTimer`, prioritizes airborne zombies via `TryGetFlyingZombie()` / `CheckAir(Zombie)`, and fires explosive/knockback flak shells from `shoot_pult` (`pult` rig).
     3. **Cross-Lawn Piercing Sniper (`ExtraShootUpdate`, `SniperSearch`, `AnimShoot3`, `PierceZombie`, `FromTo`):** Advances `sniperTimer`, acquires high-value targets via `SniperSearch()` / `CheckZombie(Zombie)`, draws tracer feedback via `FromTo(Vector2, Vector2)`, and resolves multi-target piercing hits with headshot rolls in `PierceZombie(...)`.
2. **Recursive Pierce & Ricochet Solver (`PierceZombieRecursive` — `AdvBuff 24`, `AdvBuff 25`, `AdvBuff 12011`):**
   * **`AdvBuff 24` (*Deadeye*):** Boosts `IFVIronPuff`'s expected sniper headshot proc cadence to **once every `5s`** (greatly increasing instant-kill / burst output against heavy threats).
   * **`AdvBuff 25` (*Shell Shock*):** Doubles `IFVIronPuff`'s **flak cannon knockback (`×2`)** and triples its **attack damage (`×3`)**, while unlocking `IFVBlover`.
   * **`AdvBuff 12011` (*Ascend: Ricochet*):** Disables sniper headshots and routes `PierceZombie(...)` into multi-bounce execution via `PierceZombieRecursive(...)`, tracking `remainingDistance`, `remainingPierce`, `currentBounceCount`, and `maxPierceForBounce` so shots bounce off lawn boundaries up to `(pierces + 2)` times.
3. **Buck-strike Squadron & Aerial Attack Drone (`IFVBlover` + `IFVWingman`):**
   * Unlocked by **`AdvBuff 25` (*Shell Shock*)** and fused by adding `Blover` (`22`) onto `IFVIronPuff` (`250` Sun, `6,000` HP, `50s` CD).
   * Unlike `IFVIronPuff`, `IFVBlover` inherits from **`Blover`** rather than `IronPuff` (`attackInterval = 0`), combining `AnimBlow()` gust utility with a persistent airborne attack drone (`IFVWingman`) spawned via `SetWingman()` and tracked on `wingman`.
   * `IFVWingman` operates independently on the board (`SearchUpdate()`, `SetTarget(Vector2Int)`, `PositionUpdate()`), flying across tiles toward `targetGrid` (automatically or via player-directed strike designation using `targetPrefab`) and firing multi-barrel metal-pea barrages from `shoots` inside `AnimShoot()`.
   * Both **`AdvBuff 24` (*Deadeye*)** and **`AdvBuff 25` (*Shell Shock*)** grant `Buck-strike Squadron` **`×3` attack damage** each (stacking to high burst damage when both modifiers are active).

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Buck-shroom Squad / Buck-strike Squadron Odyssey modifiers (Game v4.1)
bool hasDeadeye    = Lawnf.TravelAdvanced((AdvBuff)24);    // Sniper headshot ~5s / IFVBlover dmg x3
bool hasShellShock = Lawnf.TravelAdvanced((AdvBuff)25);    // Unlocks IFVBlover; Flak knockback x2 & dmg x3 / IFVBlover dmg x3
bool hasRicochet   = Lawnf.TravelAdvanced((AdvBuff)12011); // Ascend: Ricochet (no headshot, edge bounces = pierces + 2)

// Inspect or command Buck-shroom Squad vs. Buck-strike Squadron
if (plant.thePlantType == PlantType.IFVIronPuff)
{
    var squad = plant.TryCast<IFVIronPuff>();
    // Hook PierceZombie / PierceZombieRecursive / Shoot2 / PultUpdate / ExtraShootUpdate
    float sniperCd = squad.sniperTimer;
    float pultCd   = squad.pultTimer;
}
else if (plant.thePlantType == PlantType.IFVBlover)
{
    var squadron = plant.TryCast<IFVBlover>();
    if (squadron.wingman != null)
    {
        // Redirect the airborne IFVWingman attack drone to a specific grid coordinate (col, row)
        squadron.wingman.SetTarget(new Vector2Int(5, 2));
    }
}
```

* **Key Harmony Hook Targets:** `IFVIronPuff.PierceZombie`, `IFVIronPuff.PierceZombieRecursive`, `IFVIronPuff.Shoot1`, `IFVIronPuff.Shoot2`, `IFVIronPuff.PultUpdate`, `IFVIronPuff.ExtraShootUpdate`, `IFVBlover.SetWingman`, `IFVBlover.AnimBlow`, `IFVWingman.SetTarget`, `IFVWingman.AnimShoot`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
