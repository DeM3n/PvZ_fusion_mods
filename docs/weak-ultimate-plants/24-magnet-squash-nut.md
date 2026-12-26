# Entity Anatomy: `MagnetSquashNut` (Gravi-nut)

* **AdvBuff Pair Index:** `24` (`AdvBuff 48` / `49` — Non-Shop Odyssey Line)
* **PlantType IDs:** `MagnetSquashNut` (`5008`, *Gravi-nut*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `MagnetSquashNut` *(Gravi-nut)*: `4,000` HP | `1,800` attack dmg (`0` fixed attack interval — projectile-absorption triggered jump-slam) | `250` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`, Game v4.1):**
  * **`AdvBuff 48` (*I Love Slamming*):** Expands `Gravi-nut`'s targeting range to an **entire row** (`wholeRow = true` in `StrikeProjectile` / `GetProjectileTarget`).
  * **`AdvBuff 49` (*I Love Attracting*):** Raises `Gravi-nut`'s attack threshold so it **only attacks after absorbing `30` projectiles** (`MaxBulletCount` cap increased to `30`, banking a massive 30-projectile volley per jump-slam).
* **Evolution Recipe (`BaseOfUltimatePlants`):**
  * `MagnetSquashNut` (`5008`): `Squash-nut` (`WallNut` + `Squash`) + `Mag-nut` / `Magnet-nut` (`WallNut` + `Magnetshroom`) *(Base seeds in `MixData.BaseOfUltimatePlants`: `Squash (13)` + `2 × WallNut (3)` + `Magnetshroom (25)`).*
* **Inheritance Chain:** `Plant` $\rightarrow$ `WallNut` $\rightarrow$ `MagnetSquashNut`
* **Sub-Species Classes:** None *(single Weak-Ultimate tier)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (defensive nut wall with tiered damage sprites and contact handling)
    public class WallNut : Plant
    {
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
        public virtual void ReplaceSprite();
        public virtual void OnTriggerStay2D(Collider2D collision);
        public virtual void FixedUpdate();
    }

    // Primary Weak-Ultimate tier (Gravi-nut — PlantType.MagnetSquashNut [5008])
    public class MagnetSquashNut : WallNut
    {
        public float attractRange { get; set; }                        // Magnetic absorption radius pulling nearby friendly projectiles (~1.5 tiles base)
        public float attackRange { get; set; }                         // Baseline zombie targeting radius when wholeRow (AdvBuff 48) is inactive
        public float impactRange { get; set; }                         // Splash/AoE radius applied on projectile slam impact
        public float projectileHeight { get; set; }                    // Vertical apex height used for orbiting and arcing slam trajectories
        public float orbitRadius { get; set; }                         // Orbital radius at which absorbed StoredProjectile objects circle the plant
        public Vector2 projectileSpread { get; set; }                  // Random/spread airOffset vector fanning out simultaneous projectile arcs
        public int maxBulletCount { get; set; }                        // Base projectile storage cap before launching a jump-slam volley
        public List<StoredProjectile> projectiles { get; set; }        // Active queue of absorbed projectiles orbiting Gravi-nut
        public Dictionary<Zombie, int> assignedTargets { get; set; }   // Per-zombie reservation counter distributing volley strikes evenly across targets
        public Transform body { get; set; }                            // Visual body transform animated through takeoff, apex, fall, and crash
        public Il2CppReferenceArray<SpriteRenderer> nutBodies { get; set; } // Layered nut sprite renderers swapped in ReplaceSprite() across HP tiers
        public bool jumping { get; set; }                              // True while airborne in a jump-slam cycle (temporarily suspends ground blocking)
        public bool launched { get; set; }                             // Tracks whether the stored volley has been dispatched during the active jump
        public float jumpStartTime { get; set; }                       // Jump cycle takeoff timestamp/offset
        public float jumpPeakTime { get; set; }                        // Jump cycle apex timing marker (JumpPeak)
        public float jumpFallTime { get; set; }                        // Jump cycle descent timing marker (JumpFall)
        public float jumpCrashTime { get; set; }                       // Jump cycle impact timing marker (AnimCrash)
        public float jumpDuration { get; set; }                        // Total duration of the jump-slam animation/state cycle
        public JumpCycle jumpCycle { get; set; }                       // Active JumpCycle state shared with async StrikeProjectile tasks
        public int StoredBulletCount { get; }                          // Current count of stored projectiles orbiting the plant
        public int MaxBulletCount { get; }                             // Effective absorption threshold (scales to 30 when AdvBuff 49 is active)

        public virtual void Awake();                                   // Initializes projectile/target collections, timing parameters, and base state
        public virtual void ReplaceSprite();                           // Updates damage-tier sprites across nutBodies
        public virtual void OnFixedUpdate();                           // Physics tick: calls SearchBullet() and initiates StartJump() when ready
        public virtual void OnAfterInitText();                         // Binds live overhead counter label via _OnAfterInitText_b__28_0()
        public void SearchBullet();                                    // Scans within attractRange, captures eligible friendly bullets via CreateProjectile()
        public virtual void OnUpdate(float dt);                        // Per-frame tick updating orbiting visuals and UpdateJumpCycle(jumpCycle)
        public virtual void OnTriggerStay2D(Collider2D collision);     // Overrides WallNut contact logic to account for airborne (jumping) window
        public void StartJump();                                       // Begins the airborne jump-slam cycle once StoredBulletCount meets threshold
        public void AnimCrash();                                       // Slam landing event (jumpCrashTime) resolving crush impact
        public void JumpPeak();                                        // Apex event dispatching stored projectiles as async StrikeProjectile UniTasks
        public void JumpFall();                                        // Descent phase transition
        public void EndJump();                                         // Concludes jump cycle, clears jumping/launched, restores grounded blocking
        public virtual void DieEventMustExecute(DieReason reason);     // Unconditional cleanup calling ClearProjectiles() on destruction/removal
        public void ClearProjectiles();                                // Destroys/clears orbiting StoredProjectile objects and resets target reservations
        public GameObject CreateProjectile(Bullet bullet);             // Strips an absorbed Bullet into an orbiting visual GameObject layered by row
        public void UpdateJumpCycle(JumpCycle cycle);                  // Advances JumpCycle phase progression across takeoff/peak/fall/crash
        public Vector3 GetProjectilePosition(Vector3 start, Vector3 aim, Vector3 airOffset, float time); // Evaluates parabolic flight position at time
        public UniTask StrikeProjectile(GameObject projectile, Board flightBoard, int damage, PlantType fromType, Vector3 attackCenter, int attackRow, bool wholeRow, JumpCycle cycle, Vector3 airOffset, CancellationToken token); // Async task flying one projectile to its target and detonating via CrashProjectile()
        public Zombie GetProjectileTarget(Board flightBoard, Vector3 center, int row, bool wholeRow, bool reserve); // Picks a valid zombie (in attackRange or full row if wholeRow) and reserves it in assignedTargets
        public void CrashProjectile(Board flightBoard, Zombie target, int damage, PlantType fromType); // Applies AoE slam impact (impactRange) and calls ReleaseTarget()
        public void ReleaseTarget(Zombie target);                      // Decrements/clears a zombie's reservation in assignedTargets
        public static bool IsProjectileTarget(Zombie zombie);          // Static eligibility filter for targetable zombies
        public static void SetProjectileLayer(GameObject projectile, int row); // Assigns lane-correct rendering layer to orbiting/launched projectiles
        public string _OnAfterInitText_b__28_0();                      // Compiler-generated text delegate displaying StoredBulletCount / MaxBulletCount
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Magnetic Projectile Absorption & Orbital Storage (`SearchBullet`, `CreateProjectile`, `StoredBulletCount` / `MaxBulletCount`):**
   * Despite inheriting `WallNut` (`4,000` HP, `250` Sun, `50s` CD), `MagnetSquashNut` operates with `attackInterval = 0` and instead charges its attacks by harvesting nearby friendly straight-shooting projectiles.
   * On every `OnFixedUpdate()`, `SearchBullet()` scans within `attractRange` (~1.5 tiles at baseline), absorbs qualifying projectiles via `CreateProjectile(Bullet)` (stripping their original bullet properties and placing their visuals into orbit at `orbitRadius` and `projectileHeight`), and tracks the live charge in `projectiles` (`StoredBulletCount`), rendered to the player via `OnAfterInitText()` / `_OnAfterInitText_b__28_0()`.
   * **`AdvBuff 49` (*I Love Attracting*)** raises `MaxBulletCount` so `Gravi-nut` **only attacks after absorbing `30` projectiles** (up from its baseline threshold), converting rapid-fire backlines into massive 30-hit synchronized squash volleys while keeping Gravi-nut grounded longer between jumps.
2. **Airborne Jump-Slam Cycle & Distributed `UniTask` Volley (`StartJump`, `JumpPeak`, `StrikeProjectile`, `GetProjectileTarget`, `CrashProjectile`):**
   * Once `StoredBulletCount` reaches `MaxBulletCount` and a valid target (`IsProjectileTarget`) exists, `StartJump()` launches Gravi-nut into its timed jump cycle (`jumpStartTime` $\rightarrow$ `jumpPeakTime` $\rightarrow$ `jumpFallTime` $\rightarrow$ `jumpCrashTime`, stepped in `OnUpdate(float)` / `UpdateJumpCycle(JumpCycle)`).
   * Because `jumping` is `true` while airborne, `OnTriggerStay2D(Collider2D)` temporarily suspends physical wall-blocking during the brief hop before `EndJump()` restores grounded posture.
   * At apex (`JumpPeak()`), each stored projectile is dispatched via an async `UniTask` (`StrikeProjectile(...)`) traveling along `GetProjectilePosition(...)` with `projectileSpread` (`airOffset`). `GetProjectileTarget(..., reserve: true)` tracks allocations in `assignedTargets` so the volley spreads evenly across zombies in range rather than overkilling a single zombie, and `CrashProjectile(...)` delivers `1,800`-base-damage AoE crush impacts (`impactRange`) before calling `ReleaseTarget(Zombie)`.
3. **Whole-Row Targeting Expansion (`AdvBuff 48` — *I Love Slamming*):**
   * At baseline, `GetProjectileTarget` restricts slam selection to `attackRange` around `MagnetSquashNut`.
   * **`AdvBuff 48` (*I Love Slamming*)** passes `wholeRow = true` into `StrikeProjectile(...)` and `GetProjectileTarget(...)`, expanding Gravi-nut's targeting reach across the **entire lane**, allowing front-line or mid-lane Gravi-nuts to rain `1,800`-damage squash slams onto backline threats and incoming waves anywhere in the row.
4. **Unconditional Teardown (`DieEventMustExecute`, `ClearProjectiles`):**
   * If `MagnetSquashNut` is destroyed, eaten, or shoveled mid-charge or mid-volley, `DieEventMustExecute(DieReason)` invokes `ClearProjectiles()` and cancels active `StrikeProjectile` tokens so no orphaned orbiting projectile GameObjects or stale `assignedTargets` entries remain.

---

## 3. Modding Snippets & Harmony Hook Targets

```csharp
// Check Gravi-nut Odyssey modifiers (verified against Game v4.1 runtime dump)
bool hasILoveSlamming   = Lawnf.TravelAdvanced((AdvBuff)48); // Targeting range becomes a whole row
bool hasILoveAttracting = Lawnf.TravelAdvanced((AdvBuff)49); // Only attacks after absorbing 30 projectiles

// Inspect or tune a live Gravi-nut instance
if (plant.thePlantType == PlantType.MagnetSquashNut)
{
    var gravi = plant.TryCast<MagnetSquashNut>();
    if (gravi != null)
    {
        int stored = gravi.StoredBulletCount;
        int cap    = gravi.MaxBulletCount;
        bool inAir = gravi.jumping;
        // Hook MagnetSquashNut.SearchBullet to filter/expand absorbed bullet types
        // Hook MagnetSquashNut.CrashProjectile to scale slam AoE damage or add status effects
    }
}
```

* **Key Harmony Hook Targets:** `MagnetSquashNut.SearchBullet`, `MagnetSquashNut.CreateProjectile`, `MagnetSquashNut.StartJump`, `MagnetSquashNut.JumpPeak`, `MagnetSquashNut.StrikeProjectile`, `MagnetSquashNut.GetProjectileTarget`, `MagnetSquashNut.CrashProjectile`, `MagnetSquashNut.AnimCrash`, `MagnetSquashNut.OnTriggerStay2D`, `MagnetSquashNut.DieEventMustExecute`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
