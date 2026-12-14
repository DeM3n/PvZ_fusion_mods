# Entity Anatomy: `UltimateCorn` (Paradox Kernel-pult / Quantum McCornics)

* **Plant Index (`TravelUnlocks`):** `15` (`PlantType.UltimateCorn = 943`)
* **Travel Mode Modifiers:** Weak `UltiBuff` = `30` (*Endless Greed* / `无尽贪婪`) | Strong `UltiBuff` = `31` (*Beyond Redemption* / `万劫不复`)
* **Evolution Recipe:** `PortalCorn` (Chrono Kernel / `超时空玉米投手`, `PlantType.PortalCorn = 1210`) + `3 × CornPuff` (Popcorn-pult / `小玉米投手 × 3`, `PlantType.CornPuff = 1203`) *(CN: 究极超时空玉米 / 究极超时空玉米投手)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `Thrower` $\rightarrow$ `Cornpult` $\rightarrow$ `UltimateCorn`
* **Sub-Species & Related Classes:** `UltimatePortalNut` (`PlantType.UltimatePortalNut = 945`; EN: *Astro-nut* / CN: `究极超时空坚果`, fused via `UltimateCorn` + `WallNut`) inherits `Plant` $\rightarrow$ `WallNut` $\rightarrow$ `UltimatePortalNut` and shares Modifiers `30` and `31` via `MixData.BaseOfUltimatePlants`. `Bullet_butter_portal` spawns the `BlackHole` (`BlackHole_split`) singularity controller. *(Disambiguation: `UltimateCornFume` [`PlantType = 991`, `UltimateCornFume : CornFume`, CN: `究极火神黏黏菇`, with `WantSpringShoot`] is a sub-species of index `13` `UltimateSpring` [Modifiers `26`/`27`], not `UltimateCorn`; `UltimatePortalSniper` [`PlantType = 986`, runtime class `PortalSniper : SniperPea`, CN: `究极超时空狙击射手`] is a sub-species of index `25` `UltimateHelmetGatling` (Modifiers `50`/`51`). Similarly, `Bullet_ultimateKernal` [`BulletType = 85`] belongs to index `7` `UltimateCannon`'s side turret, and `Bullet_corn_ulti` [`160`, `: Bullet_garlicKernal`] / `Bullet_corn_ulti2` [`215`] / `Bullet_butter_ulti` [`161`] / `Bullet_butter_ulti2` [`214`] belong to the garlic-splitting `UltimateMelon` / `UltimateMelonPuff` family at index `6`.)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Kernel-pult / 玉米投手) providing dual-slot kernel/butter lobbing & pot hooks
    public class Cornpult : Thrower
    {
        public virtual void OnCreate(int theColumn, int theRow);
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow);
        public virtual BulletType GetBulletType();
        public virtual BulletType GetBulletType2();
        public virtual void PlantShootUpdate();
    }

    // Ultimate tier (Paradox Kernel-pult / Quantum McCornics / 究极超时空玉米)
    public class UltimateCorn : Cornpult
    {
        public virtual BulletType GetBulletType();       // Primary lobbed shot (shrinking quantum butter / Bullet_kernal_ultimate)
        public virtual BulletType GetBulletType2();      // Secondary special shot (portal black-hole projectile / Bullet_butter_portal)
        public virtual void UniqueEffect2(Bullet bullet); // Configures spawned secondary projectile to deploy an Ultimate Black Hole
    }

    // Secondary portal butter projectile spawning the BlackHole entity on impact
    public class Bullet_butter_portal : Bullet_butter
    {
        public GameObject holePrefab { get; set; } // Prefab instantiated to create the BlackHole singularity

        public virtual bool CheckZombie(Zombie zombie);
        public virtual void HitLand();
        public virtual void HitZombie(Zombie zombie);
    }

    // Ultimate Black Hole singularity spawned by UltimateCorn and UltimatePortalNut
    public class BlackHole : MonoBehaviour
    {
        public int _row { get; set; }
        public int shootLevel { get; set; }
        public PlantType fromType { get; set; }         // Tracks owner (UltimateCorn vs UltimatePortalNut)
        public int theDamage { get; set; }              // Stored / accumulated collapse explosion damage
        public bool main { get; set; }
        public bool gold { get; set; }
        public bool nut { get; set; }                   // True when opened by UltimatePortalNut
        public SortingGroup g { get; set; }
        public Action<Bullet> onGetBullet { get; set; } // Callback invoked when a bullet is absorbed (e.g., Astro-nut shield gen)
        public float timer { get; set; }
        public float existTime { get; set; }
        public Animator anim { get; set; }
        public ParticleSystem particle { get; set; }
        public bool dying { get; set; }
        public LayerMask zombieLayer { get; set; }
        public LayerMask bulletLayer { get; set; }
        public float maxTime { get; set; }              // Hard cap on singularity lifetime (doubled by UltiBuff.31)
        public float baseTime { get; set; }             // Initial duration before bullet-absorption extensions
        public bool lianxie { get; set; }
        public bool garlic { get; set; }
        public float damageMultiplier { get; set; }     // Lifetime-scaled damage multiplier (scaled by UltiBuff.30 / UltiBuff.31)
        public float totalTime { get; set; }            // Cumulative active elapsed time driving collapse radius & scaling
        public List<GameObject> zombiePreviews { get; set; }
        public float dt { get; set; }
        public int Row { get; set; }

        public void Awake();
        public void OnDestroy();
        public virtual void Start();
        public virtual void Update();
        public virtual void FixedUpdate();
        public void AttrackUpdate();                    // Pulls zombies and eligible projectiles toward singularity center
        public void AttackUpdate();                     // Periodic singularity tick damage
        public void OnTriggerStay2D(Collider2D collision);
        public void OnTriggerExit2D(Collider2D collision);
        public void Die();                              // Initiates collapse detonation upon expiration
        public virtual void AnimDesotry();              // Animation callback cleaning up the collapsed singularity
    }

    // Sub-species defensive variant (UltimateCorn + WallNut = Astro-nut / 究极超时空坚果)
    public class UltimatePortalNut : WallNut
    {
        public BlackHole blackHolePrefab { get; set; }
        public GameObject holeVision { get; set; }
        public int BulletDamageToShieldPersent { get; set; } // Conversion ratio from absorbed bullet damage to shield
        public int RecordDuring { get; set; }                // Time-rewind history window (seconds)
        public int RecordTimesPerSecond { get; set; }
        public Queue<ValueTuple<int, int>> records { get; set; } // Rolling (HP, shield) snapshots for Backtrack()
        public int loseSheildCount { get; set; }
        public float blackHoleCD { get; set; }
        public bool autoMode { get; set; }
        public List<BlackHole> blackHoles { get; set; }
        public int LimDamage { get; }                        // Per-hit damage cap (e.g., 1,000)

        public virtual void OnFixedUpdate();
        public void Backtrack();                             // Rewinds HP/shield to 3s earlier with brief invulnerability
        public void OpenBlackHole();                         // Activates defensive Ultimate Black Hole
        public void OnGetBullet(Bullet bullet);              // Converts absorbed bullets into shield value
        public void RecordHealth();                          // Pushes current HP/shield snapshot into records
        public virtual void DecreateShield(int value);
        public virtual int GetDamage(int damage);
        public virtual void Die(DieReason reason);
        public virtual bool OnClicked(Mouse mouse);          // Manual trigger / toggle for black hole activation
        public virtual void OnAfterInitText();
        public virtual void OnTriggerStay2D(Collider2D collision);
        public string _OnAfterInitText_b__21_0();
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Dual-Slot Quantum Butter & Singularity Lobbing (`GetBulletType`, `GetBulletType2`, `UniqueEffect2`):**
   * Inherits `Thrower` $\rightarrow$ `Cornpult`'s two-projectile lobbing architecture (`PlantShootUpdate()`, `Shoot1()`, `Shoot2()`), along with `Cornpult.OnCreate` / `OnMove` hooks for Butter Pot / Corn Pot synergy.
   * **Primary Shot (`GetBulletType()` — 75% base chance):** Lobs quantum shrinking butter (`BulletType.Bullet_kernal_ultimate = 140`), shrinking non-shrunk zombies down to **0.7× size and HP**, stalling regular targets, and instantly eliminating Imps.
   * **Secondary Shot (`GetBulletType2()` + `UniqueEffect2(Bullet)` — 25% base chance, boosted to 50% on Corn/Butter Pot):** Launches a portal butter shell (`Bullet_butter_portal`, `BulletType.Bullet_butter_portal = 120`) configured via `UniqueEffect2(Bullet)` so that on impact (`HitZombie` / `HitLand`) its `holePrefab` spawns an **Ultimate Black Hole** (`BlackHole`).
2. **Ultimate Black Hole Absorption & Collapse (`BlackHole`):**
   * Spawned singularities last **2 seconds** initially (`baseTime`) and run `AttrackUpdate()` + `OnTriggerStay2D()` to pull in zombies and absorb nearby projectiles (`bulletLayer`), banking their damage into `theDamage`.
   * Each absorbed projectile extends the black hole's active duration by **+2 seconds** up to a default cap of **10 seconds** (`maxTime`).
   * Upon expiration (`Die()`), the singularity collapses into a Cherry-Bomb-sized ash explosion dealing the accumulated stored damage (doubling the explosion radius if `totalTime` exceeds **7.5 seconds**) and slowing surviving zombies.
3. **Odyssey Travel Mode Modifiers (`UltiBuff.30` & `UltiBuff.31`):**
   * **Weak Modifier (`UltiBuff.30` — *Endless Greed* / `无尽贪婪`):**
     * *Classic behavior (v2.5):* Allows the Ultimate Black Hole to absorb **all** projectiles within range, including both plant and zombie projectiles.
     * *Reworked behavior (v3.8+):* After universal bullet absorption was integrated into the baseline Ultimate Black Hole, this modifier raises absorbed-bullet damage conversion to **80%**, boosts `UltimateCorn`'s black hole damage by **+33%**, and enhances damage reduction when `UltimatePortalNut` opens its black hole.
   * **Strong Modifier (`UltiBuff.31` — *Beyond Redemption* / `万劫不复`):**
     * *Classic behavior (v2.5):* Greatly expands the gravitational attraction range of the Ultimate Black Hole.
     * *Reworked behavior (v3.8+):* **Doubles** both the base duration and maximum lifetime (`baseTime` / `maxTime`) of Ultimate Black Holes and scales singularity damage upward over time (**+2% per second active** via `damageMultiplier` / `totalTime`).
4. **Defensive Sub-Species (`UltimatePortalNut` — *Astro-nut* / `究极超时空坚果`):**
   * Fusing `UltimateCorn` with `WallNut` creates `UltimatePortalNut` (`PlantType.UltimatePortalNut = 945`), inheriting from `WallNut` rather than `UltimateCorn` and sharing Modifiers `30` and `31` via `MixData.BaseOfUltimatePlants`.
   * Combines **16,000 toughness**, a per-hit damage cap (`LimDamage`), crush resistance, and a rolling health-history buffer (`RecordHealth()` $\rightarrow$ `records` $\rightarrow$ `Backtrack()`) that rewinds fatal damage back 3 seconds with temporary invulnerability.
   * Can manually (`OnClicked`) or automatically (`autoMode`) invoke `OpenBlackHole()` (`blackHolePrefab`), binding `BlackHole.onGetBullet` to `OnGetBullet(Bullet)` so absorbed projectiles convert into shield stacks (`BulletDamageToShieldPersent`) while benefiting from `UltiBuff.30` and `UltiBuff.31`.
5. **Harmony Modding Hook Tips:**
   * **Shot Selection & Singularity Rate:** Patch `UltimateCorn.GetBulletType()`, `UltimateCorn.GetBulletType2()`, or `Cornpult.PlantShootUpdate()` to tune the 75%/25% quantum-butter vs. black-hole ratio or force guaranteed black-hole shots.
   * **Singularity Scaling & Absorption:** Patch `UltimateCorn.UniqueEffect2(Bullet)` to alter projectile properties before impact, or patch `BlackHole.AttrackUpdate()`, `BlackHole.AttackUpdate()`, and `BlackHole.Die()` to customize pull radius, lifetime caps (`maxTime`), damage multipliers (`damageMultiplier`), and collapse explosions (filtering via `BlackHole.fromType` or `BlackHole.nut`).
   * **Sub-Species & Naming Pitfalls:** Mods targeting the `UltimateCorn` modifier family should check both `PlantType.UltimateCorn` (`943`) and `PlantType.UltimatePortalNut` (`945`). Do **not** lump `UltimateCornFume` (`991`, sub-species of index `13` `UltimateSpring`) or `UltimatePortalSniper` (`986`, sub-species of index `25` `UltimateHelmetGatling`) into index `15`, and note that `Bullet_ultimateKernal` (`85`) belongs to `UltimateCannon` (index `7`) while `Bullet_corn_ulti` (`160`) / `Bullet_corn_ulti2` (`215`) belong to the garlic-splitting `UltimateMelon` family (index `6`).

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
