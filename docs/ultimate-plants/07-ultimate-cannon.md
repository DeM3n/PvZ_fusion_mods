# Entity Anatomy: `UltimateCannon` (Cob-livion Cannon)

* **Plant Index (`TravelUnlocks`):** `7` (`PlantType.UltimateCannon = 915`)
* **Travel Mode Modifiers:** Weak `UltiBuff` = `14` (*Center Blast* / `中心爆破`) | Strong `UltiBuff` = `15` (*Speed is of the Essence* / `兵贵神速`)
* **Evolution Recipe:** `IceCannon` (Cryo-cannon / `寒冰加农炮`, fused from Cob Cannon + Ice-shroom) + Apocaly-shroom (`寒冰毁灭菇`, fused from Ice-shroom + Doom-shroom) *(CN: 究极加农炮 / 究极冷寂加农炮)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `CobCannon` $\rightarrow$ `UltimateCannon`
* **Sub-Species & Related Classes:** `UltimateMelonCannon` (`PlantType.UltimateMelonCannon = 964`; CN: `究极冷寂榴弹炮` / EN: *Ultimate Cold Silence Howitzer*, fused via `UltimateCannon` + Melon-pult) inherits `Plant` $\rightarrow$ `CobCannon` $\rightarrow$ `MelonCannon` $\rightarrow$ `UltimateMelonCannon` and shares Modifiers `14` and `15` via `MixData.BaseOfUltimatePlants`. `Ulti_iceCannon` (`Il2Cpp.Ulti_iceCannon : Plant`) is an empty legacy/unused stub class with no `PlantType` entry. *(Note: `UltimateCabbageCannon` = `966` / `究极爆破迫击炮` inherits from `Thrower` $\rightarrow$ `CabbageCannon` and is the sub-species of index `18` `UltimateExplodeCannon` [Vulcannon], not `UltimateCannon`.)*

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

    // Ultimate tier (Cob-livion Cannon / 究极冷寂加农炮)
    public class UltimateCannon : CobCannon
    {
        public virtual void StartShoot();    // Initiates manual Icy Doom cob launch sequence on target click
        public virtual void FirstLoad();     // Configures initial armed/reload state upon placement
        public virtual void AnimShoot();     // Animation callback spawning the Icy Doom cob (Bullet_ultimateCannon)
        public virtual void Update();        // Per-frame update loop driving autonomous secondary turret logic
        public void SubShootUpdate();        // Evaluates cooldown and targets for the side Icy Kernel turret
        public virtual void AnimSubShoot();  // Animation callback firing dual Icy Kernels (Bullet_ultimateKernal)
    }

    // Titan base tier for melon artillery (Melon Cannon / 西瓜榴弹炮)
    public class MelonCannon : CobCannon
    {
        public virtual void AnimShoot();
        public virtual BulletType GetBulletType();
        public virtual void AttributeEvent();
    }

    // Sub-species variant (Cob-livion Cannon + Melon-pult = Ultimate Cold Silence Howitzer / 究极冷寂榴弹炮)
    public class UltimateMelonCannon : MelonCannon
    {
        public virtual BulletType GetBulletType(); // Selects cluster cryo-melon shell (Bullet_melonCannon2)
        public virtual void StartShoot();          // Initiates multi-shell cluster howitzer barrage
    }

    // Cluster artillery projectile backing UltimateMelonCannon
    public class Bullet_melonCannon2 : Bullet_cannon
    {
        public GameObject subMelonPrefab { get; set; } // Prefab for drone-dispersed mini cryo-melon sub-shells

        public virtual bool CannonEffect();            // Triggers aerial cluster split & freeze/permanent-slow impact
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Manual Icy Doom Cob Barrage & Ice Infusion (`StartShoot`, `AnimShoot`, `FirstLoad`):**
   * Inherits `CobCannon`'s manual crosshair targeting (`avaliable`, `firstLoad`, `StartShoot()`, `AnimShoot()`), requiring the player to click the loaded cannon (or fuse onto its left/back tile) to launch an **Icy Doom Cob** (`BulletType.Bullet_ultimateCannon = 84`).
   * On impact, the main shell deals **1,800 ash damage** in a 3×3 (~1.48-tile radius) center blast plus a **global full-screen attack** dealing **1,800 + 30% max HP damage** to every zombie on the lawn and freezing them for **5 seconds** (extinguishing *Enflamed*). All attacks from Cob-livion Cannon deal **4× damage** to frozen zombies.
   * Detonation also triggers **Ice Infusion** across the board, automatically converting eligible plants into their Ice-shroom fusion variants; each infused plant releases an extra global ice pulse (+20 damage to all zombies and refreshes freeze). Using Fertilizer instantly re-arms the cannon.
2. **Autonomous Secondary Side Turret (`Update`, `SubShootUpdate`, `AnimSubShoot`):**
   * Unlike standard `CobCannon`, `UltimateCannon` overrides `Update()` to run `SubShootUpdate()`, powering an independent side turret that fires even while the main cannon is reloading.
   * Every ~1.5 seconds, `AnimSubShoot()` launches dual **Icy Kernels** (`BulletType.Bullet_ultimateKernal = 85`, 360 base damage, 10s chill + 10 Cryo Points per hit, dealing 4× damage against frozen targets), providing steady lane-level crowd control and DPS between manual strikes.
3. **Odyssey Travel Mode Modifiers (`UltiBuff.14` & `UltiBuff.15`):**
   * **Weak Modifier (`UltiBuff.14` — *Center Blast* / `中心爆破`):** Multiplies Cob-livion Cannon's main blast center explosion damage (within 1.48-tile radius of impact) by **4×** (raising base impact damage from **1,800 → 7,200**). Shared with sub-species `UltimateMelonCannon`, multiplying its shell damage by **4×**.
   * **Strong Modifier (`UltiBuff.15` — *Speed is of the Essence* / `兵贵神速`):** Reduces reload time to **1/3** (from 36s / 35s down to **12 seconds**). Shared with `UltimateMelonCannon`, lowering its reload time to 12 seconds as well.
4. **Howitzer Sub-Species (`UltimateMelonCannon` — *Ultimate Cold Silence Howitzer* / `究极冷寂榴弹炮`):**
   * Fusing Cob-livion Cannon with Melon-pult converts it into `UltimateMelonCannon` (`PlantType.UltimateMelonCannon = 964`), which inherits from `MelonCannon` rather than `UltimateCannon` and can be freely swapped back and forth (resetting reload to 35s while preserving minimum cooldown).
   * Overrides `GetBulletType()` and `StartShoot()` to fire **4 heavy cluster shells** (`BulletType.Bullet_melonCannon2 = 187`, `Bullet_melonCannon2`), which aerial drones split via `CannonEffect()` / `subMelonPrefab` into **36–40 smaller cryo shells** raining onto zombies (prioritizing marked/targeted zones). Each shell deals **1,800 ash damage**, applies a **5-second freeze**, and permanently slows hit zombies (`-0.005×` per mini-shell, stacking up to heavy slow).
5. **Harmony Modding Hook Tips:**
   * **Auto-Fire / Target Interception:** Patch `UltimateCannon.StartShoot()` or `UltimateCannon.AnimShoot()` (and inspect `CobCannon.avaliable`) to automate targeting, duplicate launches, or modify main-shell spawn behavior.
   * **Reload & Cooldown Tuning:** Patch `UltimateCannon.FirstLoad()` or `CobCannon.AttributeEvent()` to customize initial arming state or reload progression outside `UltiBuff.15`.
   * **Side-Turret Scaling:** Patch `UltimateCannon.SubShootUpdate()` or `UltimateCannon.AnimSubShoot()` to adjust passive Icy Kernel firing cadence or projectile effects without altering manual main-cannon triggers.
   * **Sub-Species Coverage:** Because `UltimateMelonCannon` inherits from `MelonCannon` rather than `UltimateCannon`, mods targeting the Cob-livion Cannon family should explicitly check both `PlantType.UltimateCannon` (`915`) and `PlantType.UltimateMelonCannon` (`964`) (and avoid confusing it with `UltimateCabbageCannon` = `966`, which belongs to `UltimateExplodeCannon` at index `18`).

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
