# Entity Anatomy: `UltimateExplodeCannon` (Vulcannon)

* **Plant Index (`TravelUnlocks`):** `18` (`PlantType.UltimateExplodeCannon = 953`)
* **Travel Mode Modifiers:** Weak `UltiBuff` = `36` (*Exploding Popcorn* / `爆米花`) | Strong `UltiBuff` = `37` (*Thermonuclear Detonations* / *Overload* / `超载`)
* **Evolution Recipe:** `FireCannon` (Pyro-cannon / `火焰加农炮`, `PlantType = 1122`, fused from Cob Cannon + Jalapeno) + `CherryJalapeno` (Bambomb / `樱桃辣椒`, `PlantType = 1179`, fused from Cherry Bomb + Jalapeno) *(CN: 究极爆破加农炮)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `CobCannon` $\rightarrow$ `UltimateExplodeCannon`
* **Sub-Species & Related Classes:** `UltimateCabbageCannon` (`PlantType.UltimateCabbageCannon = 966`; CN: `究极爆破迫击炮` / EN: *Ultimate Blast Mortar*, fused via `UltimateExplodeCannon` + Cabbage-pult, switchable between Cabbage-pult and Kernel-pult cards) inherits `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `Thrower` $\rightarrow$ `CabbageCannon` $\rightarrow$ `UltimateCabbageCannon` and shares Modifiers `36` and `37` via `MixData.BaseOfUltimatePlants`. Supporting projectiles/entities include `CannonExplodeSplat` (exploding popcorn kernels), `Bullet_cannon_jalaNut` (`BulletType = 192`, synergy volley shell with `UltimateJalaNut` / SP Twin Inferno-nut), and `Bullet_cabbage_explode` (`BulletType = 188`, `UltimateCabbageCannon` mortar projectile).

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Cob Cannon / 玉米加农炮) providing 2-tile manual artillery & reload state
    public class CobCannon : Plant
    {
        public bool avaliable { get; set; } // True when cannon is loaded and ready for manual targeting
        public bool firstLoad { get; set; } // Tracks initial load / arming state on spawn

        public virtual void Awake();
        public virtual void Start();
        public virtual void FirstLoad();
        public virtual void StartShoot();
        public virtual void AttributeEvent();
        public virtual void AnimShoot();
        public void ShootSound();
        public void Shoop();
    }

    // Ultimate tier (Vulcannon / 究极爆破加农炮)
    public class UltimateExplodeCannon : CobCannon
    {
        public virtual void AnimShoot(); // Animation callback launching Bullet_ultimateExplodeCannon (166)
        public void ReadySuperShoot();   // Arms synergy barrage state (Power Gives Hope / UltimateJalaNut feed)
        public void SuperShoot();        // Initiates synchronized zero-reload aerial synergy volley
        public void AnimShoot2();        // Animation callback spawning Bullet_cannon_jalaNut (192)
    }

    // Sub-species base tier (Cabbage Mortar / 卷心菜迫击炮, PlantType = 1342)
    public class CabbageCannon : Thrower
    {
        public virtual BulletType GetBulletType();
        public Vector2 GetPositon(Vector2 v);
        public virtual Zombie ThrowerSearchZombie();
        public virtual bool DetactiveEnermy();
        public virtual Bullet Shoot1();
    }

    // Sub-species variant (Vulcannon + Cabbage-pult = Ultimate Blast Mortar / 究极爆破迫击炮, PlantType = 966)
    public class UltimateCabbageCannon : CabbageCannon
    {
        public virtual BulletType GetBulletType();    // Returns BulletType.Bullet_cabbage_explode (188)
        public virtual Zombie ThrowerSearchZombie();  // Multi-lane forward 3-row target acquisition
        public virtual Bullet Shoot1();               // Autonomous multi-target explosive mortar volley
    }

    // Secondary popcorn kernel entity spawned by Vulcannon impacts
    public class CannonExplodeSplat : MonoBehaviour
    {
        public int row { get; set; }
        public int damage { get; set; }
        public PlantType fromType { get; set; }
        public Rigidbody2D rb { get; set; }
        public Board board { get; set; }

        public void Awake();
        public void FixedUpdate();
        public void Update();
    }

    // Synergy aerial projectile fired via SuperShoot() / AnimShoot2() (BulletType = 192)
    public class Bullet_cannon_jalaNut : Bullet_cannon
    {
        public GameObject prefab { get; set; }

        public virtual bool CannonEffect(); // Triggers giant fire meteor / full-screen Jalapeno & implosion waves
    }

    // Explosive lobbed cabbage projectile backing UltimateCabbageCannon (BulletType = 188)
    public class Bullet_cabbage_explode : Bullet_cabbage
    {
        public virtual void HitZombie(Zombie zombie);
        public virtual void HitLand();
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Manual Incendiary Shell, Explosive Fusion & Flamin' Pop Kernels (`AnimShoot`, `CannonExplodeSplat`):**
   * Inherits `CobCannon`'s manual crosshair targeting (`avaliable`, `firstLoad`, `StartShoot()`), with a **35–36s reload cycle** (35s recharge + ~1s breech-load animation; Fertilizer instantly re-arms the cannon).
   * `AnimShoot()` launches a volcanic explosive cob (`BulletType.Bullet_ultimateExplodeCannon = 166`) dealing **3,600 ash damage** in a 3×3 (~1.5-tile radius) blast and inflicting the **Enflamed** (`红温`) debuff on hit zombies.
   * **Explosive Fusion Aura:** Eligible plants within the ~1.5-tile impact radius are automatically infused/fused with **Cherry Bomb** or **Jalapeno** powers (prioritizing Cherry Bomb fusion first, falling back to Jalapeno effects if incompatible).
   * **Flamin' Pop Kernels (`CannonExplodeSplat`):** Striking zombies spawns at least **6 explosive popcorn kernels** (scaling upward with the number of zombies caught in the blast) along the impact lane; each landing kernel triggers a secondary cherry-style AoE detonation for **50% of main shell damage (1,800 base)**.
2. **Synergy Super-Barrage (`ReadySuperShoot`, `SuperShoot`, `AnimShoot2`, `Bullet_cannon_jalaNut`):**
   * Supports the late-game **Power Gives Hope** / **Heaven's Wrath** (`力量会给予希望`) link synergy with **SP Twin Inferno-nut** (`PlantType.UltimateJalaNut = 969` / `究极火焰帝果`).
   * Manually feeding an `UltimateJalaNut` to an armed Vulcannon invokes `ReadySuperShoot()` / `SuperShoot()`, instantly reloading and firing all eligible Vulcannons on the board via `AnimShoot2()` using `Bullet_cannon_jalaNut` (`BulletType = 192`).
   * Accumulating synergy launches (every 8 Inferno-nut shells fired) summons a giant flaming meteor through `Bullet_cannon_jalaNut.CannonEffect()`, unleashing repeated full-screen Jalapeno fire waves and implosive radiation rings that Enflame and devastate the entire lawn.
3. **Odyssey Travel Mode Modifiers (`UltiBuff.36` & `UltiBuff.37`):**
   * **Weak Modifier (`UltiBuff.36` — *Exploding Popcorn* / `爆米花`):** Multiplies the explosion damage of `CannonExplodeSplat` popcorn kernels spawned by Vulcannon (and its sub-species) by **3×** (CN wiki / current balance; listed as **5×** on earlier EN wiki revisions).
   * **Strong Modifier (`UltiBuff.37` — *Thermonuclear Detonations* / *Overload* / `超载`):** When Vulcannon's main shell directly strikes a **Cherry Bomb** or **Jalapeno** on the lawn, it triggers a massive thermonuclear chain detonation (`Bullet_cannon.FireDoomAction`):
     * **Hit Cherry Bomb:** Unleashes **10 consecutive Cherry Bomb blasts** around the impact zone, each dealing `shell damage × 18`.
     * **Hit Jalapeno:** Unleashes **10 consecutive full-lane Jalapeno fire waves** across the lawn, each dealing `shell damage × 18`.
4. **Autonomous Mortar Sub-Species (`UltimateCabbageCannon` — *Ultimate Blast Mortar* / `究极爆破迫击炮`):**
   * Fusing Vulcannon with **Cabbage-pult** transforms it into `UltimateCabbageCannon` (`PlantType.UltimateCabbageCannon = 966`), inheriting from `Thrower` $\rightarrow$ `CabbageCannon` instead of `CobCannon`, with immunity to Freeze, Ice-Seal, and Fire-Seal. Players can toggle freely between `UltimateExplodeCannon` and `UltimateCabbageCannon` using Kernel-pult / Cabbage-pult seed cards.
   * Replaces manual aiming with autonomous **3-row forward targeting** (`ThrowerSearchZombie()`), firing up to **10 explosive cabbages** (`BulletType.Bullet_cabbage_explode = 188`, `Bullet_cabbage_explode`) per volley at a **0.75s attack interval** (300 base damage per shell, small AoE splash + **Enflamed**).
   * Inherits both Modifiers `36` (*Exploding Popcorn* — boosts derived popcorn damage) and `37` (*Overload* — grants a **10% chance per volley** to remove the 10-target projectile cap and fire uncapped shells at all targets while simultaneously triggering Cherry Bomb and Jalapeno ash effects).
5. **Harmony Modding Hook Tips:**
   * **Manual Shot & Overload Interception:** Patch `UltimateExplodeCannon.AnimShoot()` to customize main-shell launches or auto-fire behavior, and hook `Bullet_cannon.FireDoomAction(Vector2 center, int damage)` to inspect or scale *Thermonuclear Detonations* (`UltiBuff.37`) blasts.
   * **Popcorn Kernel Scaling:** Patch `CannonExplodeSplat.FixedUpdate()` or `Update()` (checking `fromType == PlantType.UltimateExplodeCannon`) to adjust popcorn trajectory, count, or damage independently of `UltiBuff.36`.
   * **Synergy Volley Triggers:** Patch `UltimateExplodeCannon.ReadySuperShoot()`, `SuperShoot()`, or `AnimShoot2()` (and `Bullet_cannon_jalaNut.CannonEffect()`) to programmatically trigger or modify the Inferno-nut meteor barrage without manually dragging an `UltimateJalaNut`.
   * **Sub-Species Coverage:** Because `UltimateCabbageCannon` (`966`) inherits from `CabbageCannon : Thrower` rather than `CobCannon`, mods scanning for the Vulcannon archetype must explicitly check both `PlantType.UltimateExplodeCannon` (`953`) and `PlantType.UltimateCabbageCannon` (`966`) (and avoid assuming a `CobCannon` cast succeeds for the mortar variant).

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
