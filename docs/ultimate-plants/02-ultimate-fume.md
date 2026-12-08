# Entity Anatomy: `UltimateFume` (Doominator-shroom)

* **Plant Index (`TravelUnlocks`):** `2`
* **Travel Mode Modifiers:** Weak `UltiBuff` = `4` (*Bone-chilling Wind*) | Strong `UltiBuff` = `5` (*Three Feet of Cold*)
* **Evolution Recipe:** `IceDoomFume` (Doomicle-shroom) + `IceHypno` (Cryonic-shroom)
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `IceDoomFume` $\rightarrow$ `UltimateFume`
* **Sub-Species & Related Classes:** `DoomCactus` (Doominactus / Thornminator, inheriting `Cactus` $\rightarrow$ `UltimateCactus` $\rightarrow$ `DoomCactus`) is a swap-compatible sub-species sharing Modifiers `4` and `5` via `MixData.BaseOfUltimatePlants`; `UltimatePoisonFume` is a separate `Shooter`-derived toxic fume class (not an `UltimateFume` subclass).

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Doomicle-shroom / 超级大喷菇: Fume-shroom + Ice-shroom + Doom-shroom)
    public class IceDoomFume : Shooter
    {
        public virtual Bullet Shoot1();
        public virtual GameObject SearchZombie();
    }

    // Ultimate tier (Doominator-shroom / 究极大喷菇)
    public class UltimateFume : IceDoomFume
    {
        public ParticleSystem particle { get; set; }     // Primary continuous cryo-fume stream VFX
        public ParticleSystem particle2 { get; set; }    // Secondary/enhanced fume stream VFX
        public EmissionModule emission { get; set; }     // Emission controller for primary particle stream
        public EmissionModule emission2 { get; set; }    // Emission controller for secondary particle stream

        public virtual void Awake();
        public virtual void PlantShootUpdate();          // Per-frame target detection and continuous stream tick
        public virtual GameObject SearchZombie();        // Full-lane zombie acquisition without range cap
        public void EnableParticle();                    // Activates fume particle emission modules
        public void DisableParticle();                   // Halts fume particle emission when lane is clear
        public void AttackZombie2();                     // Secondary / high-frequency fume damage tick
        public void AttackZombie();                      // Primary lane-wide piercing cryo-fume attack
        public IEnumerator StarAttack();                 // Star-evolution burst attack coroutine
        public virtual bool OnStarUp();                  // Star evolution trigger
        public void TrySetMindControl(Zombie zombie);    // Conditional low-HP hypnotization check (<50% HP)
        public void SmallDoom(Zombie z);                 // Triggers localized mini-doom blast on hypnotized target
    }

    // Sub-species variant (Doominator-shroom + Cactus = Doominactus / Thornminator, toggleable via Fume-shroom)
    public class DoomCactus : UltimateCactus
    {
        public List<bool> bools { get; set; }            // Per-angle/burst state tracking for fan barrage

        public virtual void Awake();
        public virtual BulletType GetBulletType();
        public virtual void OnCreate(int theColumn, int theRow); // Triggers entry fan barrage ("Doominactus's Wrath")
        public void InitBool();
        public virtual Bullet Shoot1();                  // Primary infinite-pierce cryo doom spike
        public virtual Bullet Shoot2();                  // Secondary / anti-air spike volley
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Continuous Infinite-Range Cryo Fume Stream (`PlantShootUpdate`, `SearchZombie`, `AttackZombie`, `AttackZombie2`):**
   * Unlike standard ranged fume plants, `UltimateFume` overrides `SearchZombie()` and `PlantShootUpdate()` to emit a continuous, unlimited-range stream of piercing cryo fumes across its entire lane.
   * `EnableParticle()` and `DisableParticle()` toggle `particle` / `particle2` (and their `emission` / `emission2` modules) dynamically whenever targets enter or clear the lane, while `AttackZombie()` and `AttackZombie2()` deliver rapid periodic lane-wide damage that extinguishes *Enflamed* states and stacks Cryo Points to chill and freeze zombies solid.
2. **Low-HP Hypnotization & Mini-Doom Detonation (`TrySetMindControl`, `SmallDoom`):**
   * On attack ticks, `TrySetMindControl(Zombie zombie)` rolls a chance to convert non-immune zombies below 50% HP into allied hypnotized *Frost Tall-nut Sentinel* units (bosses and Obsidian Gargantuars are excluded).
   * Whenever hypnotization succeeds, `SmallDoom(Zombie z)` detonates a localized doom explosion centered on the converted zombie's tile, dealing heavy area splash damage (3× base attack) to surrounding enemies.
3. **Star Evolution Barrage (`OnStarUp`, `StarAttack`):**
   * Activating `OnStarUp()` elevates Doominator-shroom into its Star form and launches the `StarAttack()` coroutine for sustained high-intensity cryo-doom barrages.
4. **Odyssey Travel Mode Modifiers (`UltiBuff.4` & `UltiBuff.5`):**
   * **Weak Modifier (`UltiBuff.4` — *Bone-chilling Wind* / 凛风刺骨):** Triples Doominator-shroom's attack speed ($\times 3$) and triples Doominactus's (`DoomCactus`) attack damage ($\times 3$).
   * **Strong Modifier (`UltiBuff.5` — *Three Feet of Cold* / 三尺之寒):** Causes any zombie to suffer massive percentage damage equal to **30% of its current HP** every time it thaws (unfreezes), pairing synergistically with rapid Cryo Point stacking against high-HP waves and bosses.
5. **Sub-Species & Related Fume Classes (`DoomCactus`, `UltimatePoisonFume`):**
   * Fusing Doominator-shroom with Cactus converts it into **Doominactus** (`DoomCactus`, inheriting `UltimateCactus`), a toggleable sub-species that fires infinite-pierce cryo doom spikes, prioritizes flying zombies, and triggers a wide fan barrage on entry (`OnCreate`). Using a Fume-shroom switches it back to `UltimateFume`.
   * `UltimatePoisonFume` (toxic/shadow fume variant) exists as a separate `Shooter`-derived class in `Assembly-CSharp.dll` rather than a subclass of `UltimateFume`.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
