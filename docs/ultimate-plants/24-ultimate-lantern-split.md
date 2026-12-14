# Entity Anatomy: `UltimateLanternSplit` (Photon Splitter)

* **Plant Index (`TravelUnlocks`):** `24` (`PlantType.UltimateLanternSplit = 984`)
* **Travel Mode Modifiers:** Weak `UltiBuff` = `48` (*Capacitor Sail* / `蓄能帆`) | Strong `UltiBuff` = `49` (*Energy Compensation* / `能源补偿`)
* **Evolution Recipe:** `LanternSplit` (Split Beam / `流光中继射手`, `PlantType.LanternSplit = 1382`, fused from `SplitPea` [`1090`] + `Plantern` [`20`] / `LanternPea` [`1373`] line) + `PortalPea` (Chrono Pea / `超时空豌豆射手`, `PlantType.PortalPea = 1208`) *(CN: `究极流光射手`, also commonly called `究极流光裂荚`)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `LanternPea` $\rightarrow$ `UltimateLanternSplit`
* **Sub-Species & Related Classes:** `UltimateGarlicSplit` (`PlantType.UltimateGarlicSplit = 989`; EN: *Axion Orbiter* / CN: `究极影蚀射手`, early/community aliases `究极影噬裂荚射手` / `究极暗物质射手`, form-switched via `UltimateLanternSplit` + `Garlic` [`29`] / `Plantern` [`20`]) inherits `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `UltimateGarlicSplit` and shares Modifiers `48` and `49` via `MixData.BaseOfUltimatePlants`. Supporting runtime types include `LanternPea.Target` (laser-lock target pair), `UltimateLanternSplit.DamageLine` (relay beam segment & periodic singularity detonator), `LanternLaser` (beam visual controller), `BlackHole_split : BlackHole` (mini singularity spawned by `DamageLine` / split-black-hole interactions), and `Bullet_shadow_poison : Bullet_pierce` (`BulletType.Bullet_shadow_poison = 210`, Axion Orbiter's infinite-pierce homing corrosive projectile).

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Base Lumos-laser shooter tier (流光豌豆, PlantType = 1373)
    public class LanternPea : Shooter
    {
        public LineRenderer laserPrefab { get; set; }     // Beam LineRenderer prefab for zombie locks & ally charging
        public List<Target> targets { get; set; }         // Active locked zombie targets and their beam renderers
        public int TargetCount { get; }                   // Maximum simultaneous laser targets

        public virtual void Awake();
        public virtual void AttributeEvent();             // Periodic 0.5s Lumos-level energy accumulation (base cap 1,000)
        public virtual void Update();
        public void StartShoot();
        public virtual void ActionOnZombie(Zombie zombie, int damage); // Per-tick beam impact hook
        public IEnumerator AttackZombie(Target target);   // Continuous 0.2s energy-scaled laser attack coroutine
        public IEnumerator ChargePlant(Plant plant);      // Continuous 0.1s Lumos energy relay coroutine to target ally
        public virtual void PlantShootUpdate();
        public virtual GameObject SearchZombie();
        public bool HasAnyTarget();
        public Zombie GetNearestAvailableZombie(Target currentTarget);
        public virtual bool OnClicked(Mouse mouse);       // Manual click handler to retarget relay / self-attack
        public void EndShoot();
        public bool CheckZombie(Zombie zombie);
        public virtual void OnAfterInitText();            // Initializes live in-world Lumos energy readout
        public virtual bool Shootable();
        public bool CheckPlant(Plant plant);              // Validates eligible energy-relay recipient plants
        public string _OnAfterInitText_b__18_0();         // Delegate formatting the live energy counter text

        // Active zombie-lock + beam pairing
        public class Target
        {
            public LineRenderer laser { get; set; }
            public Zombie zombie { get; set; }
        }
    }

    // Fusion material tier: Split Beam (流光中继射手, PlantType = 1382)
    public class LanternSplit : LanternPea
    {
        public int TargetCount { get; }                   // Expanded multi-target beam lock count
    }

    // Ultimate tier: Photon Splitter (究极流光射手, PlantType = 984)
    public class UltimateLanternSplit : LanternPea
    {
        public Stack<DamageLine> lines { get; set; }      // Active relay/damage laser segments linking to target tiles

        public virtual void ActionOnZombie(Zombie zombie, int damage); // Applies Chronoshift/Teleport & 3x3 Plantern synergies
        public virtual bool OnClicked(Mouse mouse);       // Enters manual target-selection mode on click
        public virtual void SetTargetByMouse(Mouse mouse);// Locks onto an allied relay recipient (or self for zombie beams)
        public virtual void DieEventMustExecute(DieReason reason); // Tears down all active DamageLine segments via Die()
        public void CreateLineAndUpdateIt();              // Instantiates & links DamageLine segments along relay path
        public virtual void OnFixedUpdate();              // Advances DamageLine timers, continuous beam hits & blasts

        // Linked laser-beam segment with periodic AoE damage & mini black-hole explosions
        public class DamageLine
        {
            public int column { get; set; }
            public DamageLine leftLine { get; set; }
            public DamageLine rightLine { get; set; }
            public Plant plant { get; set; }
            public GameObject holePrefab { get; set; }    // Mini BlackHole_split prefab spawned by Explode()
            public GameObject gameObject { get; set; }
            public LineRenderer r { get; set; }
            public float damageInterval { get; set; }
            public float explodeInterval { get; set; }
            public float damageTimer { get; set; }
            public float explodeTimer { get; set; }
            public float StartTimer { get; set; }
            public float Speed { get; }

            public void CreateLineObject(LineRenderer prefab);
            public void OnFixedUpdate(float deltaTime);
            public void SimpleDamage();                   // Periodic beam-crossing damage tick
            public void Explode();                        // Periodic singularity / spatial-blast detonation
            public void Die();                            // Destroys LineRenderer & unlinks neighbors
        }
    }

    // Beam visual fade / tint controller
    public class LanternLaser : MonoBehaviour
    {
        public SpriteRenderer spriteRenderer { get; set; }
        public Color color { get; set; }

        public void Awake();
        public void Update();
    }

    // Mini split-black-hole singularity variant
    public class BlackHole_split : BlackHole
    {
        public virtual void Start();
        public virtual void FixedUpdate();
        public virtual void AnimDesotry();
    }

    // Sub-species variant: Axion Orbiter (究极影蚀射手, PlantType = 989) — shares Modifiers 48 & 49
    public class UltimateGarlicSplit : Shooter
    {
        public virtual void Awake();
        public virtual Bullet Shoot1();                   // Primary forward firing routine (Bullet_shadow_poison)
        public virtual Bullet Shoot2();                   // Rear-head firing routine (+2 backward shots w/ UltiBuff.49)
        public virtual BulletType GetBulletType();        // Returns BulletType.Bullet_shadow_poison (210)
        public virtual GameObject SearchZombie();
    }

    // Infinite-pierce homing corrosive projectile fired by UltimateGarlicSplit (BulletType = 210)
    public class Bullet_shadow_poison : Bullet_pierce
    {
        public BlackHole holePrefab { get; set; }         // Black-hole interaction / orbit reference
        public float range { get; set; }                  // Corrosive aura radius (+50% w/ UltiBuff.48)

        public virtual void InitData();
        public virtual void SetPenetrationTime();         // Configures continuous 0.02s piercing tick cadence
        public virtual void HitZombie(Zombie zombie);
        public virtual void Update();
        public void AttackZombies();                      // Deals AoE tick damage & applies Garlic Poison stacks
        public virtual void FixedUpdate();
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Lumos Energy Pool & Continuous Multi-Target Lasers (`LanternPea`, `AttackZombie`, `ActionOnZombie`):**
   * Inheriting directly from `LanternPea`, `UltimateLanternSplit` passively absorbs Lumos energy every **0.5 seconds** in `AttributeEvent()` equal to its tile's current **Light Level** (base storage cap **1,000**, displayed live via `OnAfterInitText()` / `_OnAfterInitText_b__18_0()`).
   * Every attack or relay pulse consumes `1 + 10% × CurrentEnergy`. When engaging zombies (`AttackZombie(Target)` every **0.2 seconds**), laser damage scales directly with the energy consumed, while `UltimateLanternSplit.ActionOnZombie(Zombie, int)` overrides the base hook to inflict `PortalPea`'s **Chronoshift / Teleport** debuff (`传送状态`).
   * **3×3 Plantern Matrix Synergies:** When attacking within a 3×3 radius of an `UltimatePlantern` (*Atomheart Plantern* / `究极路灯花`), Photon Splitter taps its stored energy to add **Chill/Freeze** buildup and a **~0.74-tile radial blast** dealing **50% laser damage**. When within 3×3 of a `GoldThreePlantern` (*Golden Three-Plantern* / `摇钱三线路灯花`), laser damage scales multiplicatively with its Light Level and Odyssey economy bonuses.
2. **Manual Energy Relay & Linked `DamageLine` Web (`OnClicked`, `SetTargetByMouse`, `ChargePlant`, `DamageLine`, `BlackHole_split`):**
   * Clicking Photon Splitter (`OnClicked(Mouse)`) lets the player bind it via `SetTargetByMouse(Mouse)` to an eligible allied recipient (`CheckPlant(Plant)`): another `UltimateLanternSplit` ahead in the same lane, an `UltimatePlantern`, or a `GoldThreePlantern` (clicking itself switches back to direct zombie-beam targeting).
   * Once linked, `ChargePlant(Plant)` streams Lumos energy every **0.1 seconds**, while `CreateLineAndUpdateIt()` builds a stack (`lines`) of doubly-linked `DamageLine` segments (`leftLine` / `rightLine`, stepped across columns). During `OnFixedUpdate()`, each `DamageLine` ticks `SimpleDamage()` on `damageInterval` and triggers `Explode()` on `explodeInterval` to detonate spatial blasts / `BlackHole_split` (`holePrefab`) singularities along the beam. `DieEventMustExecute(DieReason)` ensures all `DamageLine` objects are cleanly dismantled via `Die()` upon death.
   * **Synergy Combo — *Supernova Explosion* (`超新星爆炸`):** Distinct from its two core Travel Mode Modifiers (`48`/`49`), pairing `UltimateLanternSplit` with `UltimatePlantern` unlocks the combo modifier allowing cross-lane energy relays, raising `UltimatePlantern`'s cap to **100,000**, triggering high-frequency Overcharge above **10,000**, and collapsing into a full-board singularity at **100,000** for 100× screen-wide ash explosions.
3. **Travel Mode Modifiers (`UltiBuff.48` & `UltiBuff.49`):**
   * **Weak Modifier (`UltiBuff.48` — *Capacitor Sail* / `蓄能帆`):**
     * *On `UltimateLanternSplit`:* Raises maximum Lumos energy storage from **1,000 → 2,000** (and up to **10,000** when upgraded to Tier 2), massively increasing burst scaling per consumed 10% chunk and sustained relay output.
     * *On `UltimateGarlicSplit`:* Expands `Bullet_shadow_poison.range` (corrosive aura damage radius) by **+50%**.
   * **Strong Modifier (`UltiBuff.49` — *Energy Compensation* / `能源补偿`):**
     * *On `UltimateLanternSplit`:* Boosts Lumos energy relay efficiency by **+50%**, plus an additional **+250%** (total **+300% / 4×** transfer efficiency) whenever the recipient ally holds **< 1,000** energy—rapidly jump-starting allied Photon Splitters and Atomheart Planterns.
     * *On `UltimateGarlicSplit`:* Enables the rear Split-Pea head (`Shoot2()`) to fire **+2 additional backward `Bullet_shadow_poison` projectiles** per attack cycle, providing full-board rear coverage.
4. **Corrosive Homing Sub-Species (`UltimateGarlicSplit` — *Axion Orbiter* / `究极影蚀射手`):**
   * Switching/fusing `UltimateLanternSplit` with `Garlic` (`PlantType.Garlic = 29`) produces `UltimateGarlicSplit` (`PlantType.UltimateGarlicSplit = 989`), which inherits directly from `Shooter` (bypassing `LanternPea`'s energy-relay laser architecture) while still sharing Modifiers `48` and `49` via `MixData.BaseOfUltimatePlants`.
   * Instead of single-target Chronoshift beams, `Shoot1()` (and `Shoot2()` with `UltiBuff.49`) launches `Bullet_shadow_poison` (`BulletType.Bullet_shadow_poison = 210`), a full-board homing, **infinite-pierce** projectile (`Bullet_pierce`) that ticks `AttackZombies()` every **0.02 seconds** in `FixedUpdate()`, dealing continuous corrosive damage and stacking **+1 Garlic Poison** per tick (notably without diverting zombie lanes).
   * **Black-Hole Orbital Synergy:** Unlike normal bullets that get consumed by `BlackHole` singularities (e.g., from `UltimateCorn` / *Paradox Kernel-pult*), `Bullet_shadow_poison` projectiles captured by a black hole's gravity **orbit around the singularity** instead of being absorbed, turning the black hole into a shredding kill-zone and applying **30 Garlic Poison stacks** upon detonation.
5. **Harmony Modding Hook Tips:**
   * **Beam Damage & Relay Tuning (`UltimateLanternSplit`):** Prefix/Postfix `LanternPea.AttributeEvent()` to customize Lumos energy gain/caps, `UltimateLanternSplit.ActionOnZombie(Zombie, int)` to adjust Chronoshift/3×3 Plantern burst scaling, or `UltimateLanternSplit.DamageLine.SimpleDamage()` / `Explode()` to modify beam-line DPS and `BlackHole_split` detonation cadence.
   * **Custom Relay Routing:** Patch `LanternPea.CheckPlant(Plant)` or `UltimateLanternSplit.SetTargetByMouse(Mouse)` to allow cross-row or arbitrary ally energy linking without requiring the *Supernova Explosion* combo modifier.
   * **Sub-Species Coverage (`UltimateGarlicSplit`):** Because `UltimateGarlicSplit` inherits from `Shooter` rather than `LanternPea` or `UltimateLanternSplit`, any Harmony patch targeting the Index `24` archetype must explicitly cover both `PlantType.UltimateLanternSplit` (`984`) and `PlantType.UltimateGarlicSplit` (`989`). Hook `UltimateGarlicSplit.Shoot1()` / `Shoot2()` to alter volley counts, or `Bullet_shadow_poison.InitData()` / `AttackZombies()` to tune `range`, tick damage, and Garlic Poison stacking.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
