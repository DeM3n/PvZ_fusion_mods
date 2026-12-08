# Entity Anatomy: `UltimateStar` (Astrofruit / Ultimate Starfruit Emperor)

* **Plant Index (`TravelUnlocks`):** `4`
* **Travel Mode Modifiers:** Weak `UltiBuff` = `8` *(Power of Stars / 众星之力)* | Strong `UltiBuff` = `9` *(Meteor Shower / 流星雨)*
* **Evolution Recipe:** Super Starfruit / Meteofruit (`Starfruit` + `Plantern` + `Magnet-shroom`) + Magneto-cactus (`Magnet-shroom` + `Cactus`)
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `StarFruit` $\rightarrow$ `UltimateStar`
* **Sub-Species & Related Classes:** `UltimateStarBlover` (Astrover / 究极五叶草, `UltimateStar` + Blover) shares Modifiers `8` and `9` via `MixData.BaseOfUltimatePlants`; `UltimateStarTorch` is a related Starfruit + Torchwood hybrid class.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Base Starfruit shooter providing multi-directional star projectile firing and target acquisition
    public class StarFruit : Shooter
    {
        public virtual Bullet Shoot1();
        public virtual void SetBullet(Transform _transform, BulletMoveWay theMovingWay);
        public virtual BulletType GetBulletType();
        public virtual GameObject SearchZombie();
    }

    // Ultimate tier (Astrofruit / Ultimate Starfruit Emperor / 究极杨桃大帝)
    public class UltimateStar : StarFruit
    {
        public Transform star3 { get; set; }             // Transform anchor for tier-3 star / meteor spawn
        public GameObject star3Prefab { get; set; }      // Prefab for upgraded stellar / meteor projectile

        public virtual bool OnStarUp();                  // Star evolution trigger
        public void AnimStarUpShoot();                   // Animation event firing callback during Star-up burst
        public void SetIFVStars(int damage, Vector2 center, float distance); // Radial star burst spawner around impact center
        public virtual Bullet Shoot1();                  // Primary star projectile firing entry point
        public virtual void Update();                    // Per-frame update driving periodic meteor / stellar timers
        public virtual BulletType GetBulletType();       // Resolves Ultimate star bullet variant
        public int GetBulletDamage();                    // Computes dynamic damage from light level, magnetic network, and modifiers
        public virtual void SetBullet(Transform _transform, BulletMoveWay theMovingWay); // Configures homing/directional star trajectory
        public virtual GameObject SearchZombie();        // Full-screen target acquisition prioritizing aerial zombies
        public virtual void PlantShootUpdate();          // Firing cadence loop (accelerated by UltiBuff.9)
    }

    // Sub-species wind/orbital variant (Astrofruit + Blover = Astrover / 究极五叶草)
    public class UltimateStarBlover : StarBlover
    {
        public float accTimer { get; set; }              // Acceleration duration timer for captured star projectiles

        public virtual void SetAccelerateTime();         // Configures / refreshes star acceleration window
        public virtual void AddDamage(Bullet_star star); // Amplifies damage on captured/orbiting star bullets
        public virtual void StarsUpdate();               // Updates orbiting star trajectories and release behavior
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Full-Screen Homing Star Volley & Anti-Air Priority (`SearchZombie`, `PlantShootUpdate`, `Shoot1`, `SetBullet`, `GetBulletType`):**
   * Overrides `StarFruit.SearchZombie()` and `SetBullet(...)` to fire full-screen homing Ultimate star projectiles (`GetBulletType()`).
   * Prioritizes airborne targets (such as Zomppelins and Kirov units), building magnetic/anti-air interference stacks to bring down flying zombies rapidly.
2. **Dynamic Light & Magnetic Damage Scaling (`GetBulletDamage`):**
   * `GetBulletDamage()` dynamically scales each star's damage using two battlefield synergies:
     * **Illumination Bonus:** Gains `+20` projectile damage per Plantern light level on its tile (subject to a base cap of `300` without `UltiBuff.8`).
     * **Magnetic Network Bonus:** Gains `+5%` projectile damage for every magnetic plant (including itself) connected in the same magnetic system.
3. **Periodic Ultimate Meteor & Radial Star Burst (`Update`, `SetIFVStars`, `star3`, `star3Prefab`):**
   * `Update()` tracks the periodic 20-second Ultimate Meteor strike, calling down a massive meteor that deals heavy area-of-effect damage (`1800` damage across a 7.5-tile radius).
   * On impact or special trigger, `SetIFVStars(int damage, Vector2 center, float distance)` scatters a dense radial burst of Ultimate star projectiles outward from `center`, utilizing `star3` and `star3Prefab` for the enhanced stellar spawns.
4. **Star Evolution Burst (`OnStarUp`, `AnimStarUpShoot`):**
   * Triggering `OnStarUp()` elevates Astrofruit into its Star-up state, invoking `AnimStarUpShoot()` via animation events to unleash an empowered volley.
5. **Travel Mode Modifiers & Golden Synergy (`UltiBuff.8`, `UltiBuff.9`):**
   * **Weak Modifier (`UltiBuff.8` — Power of Stars / 众星之力):** Doubles base star bullet damage and removes the projectile damage ceiling in `GetBulletDamage()`.
   * **Strong Modifier (`UltiBuff.9` — Meteor Shower / 流星雨):** Reduces the firing interval in `PlantShootUpdate()` down to `0.5s`, dramatically increasing sustained star output.
   * **Cross-Plant Synergy (Star-Sun Unity / 星神合一):** When both `UltimateStar` and `UltimateCabbage` (Solar Deity Cabbage) have all modifiers unlocked and at least 10 of each are planted, summoned mini-suns remain permanently active and call down combined Solar Deity Meteors every 3 seconds.
6. **Sub-Species & Related Classes (`UltimateStarBlover`, `UltimateStarTorch`):**
   * **`UltimateStarBlover` (Astrover / 究极五叶草):** Fusing `UltimateStar` with Blover produces a `StarBlover` sub-species that inherits Modifiers `8` and `9`. It manages captured star projectiles via `accTimer`, `SetAccelerateTime()`, `AddDamage(Bullet_star star)`, and `StarsUpdate()`, amplifying orbiting stars while trading away standard full-screen homing.
   * **`UltimateStarTorch`:** A related Starfruit + Torchwood Ultimate hybrid class within the broader Starfruit series.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
