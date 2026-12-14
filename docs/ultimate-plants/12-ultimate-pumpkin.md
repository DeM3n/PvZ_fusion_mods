# Entity Anatomy: `UltimatePumpkin` (Laser Pumpkin)

* **Plant Index (`TravelUnlocks`):** `12`
* **PlantType Enum:** `PlantType.UltimatePumpkin = 911` | Sub-Species: `PlantType.CherryUltimatePumpkin = 922` | Aerial Drone Plant: `PlantType.UltimateFly = 912`
* **Travel Mode Modifiers:** Weak `UltiBuff` = `24` *(Trinity / `三位一体`)* | Strong `UltiBuff` = `25` *(Laser Beam / `镭射激光`)*
* **Evolution Recipe:** `SuperPumpkin` (Pumpkarrier / `超级南瓜`, fused from Pumpkin + Blover + Cactus) + Magneto-blover (`磁力三叶草`, fused from Magnet-shroom + Blover)
* **Inheritance Chain:** `Plant` $\rightarrow$ `WallNut` $\rightarrow$ `Pumpkin` $\rightarrow$ `BloverPumpkin` $\rightarrow$ `SuperPumpkin` $\rightarrow$ `UltimatePumpkin` $\rightarrow$ `CherryUltimatePumpkin`
* **Sub-Species & Related Classes:** `CherryUltimatePumpkin` (Chaser Pumpkin / Blast Pumpkin / `樱桃激光南瓜`, fused via `UltimatePumpkin` + Cherry Bomb) inherits directly from `UltimatePumpkin` and shares Modifiers `24` and `25` via `MixData.BaseOfUltimatePlants`; `UltimateLittleFly` and `CherryLittleFly` (inheriting from `LittleFly : MonoBehaviour`) implement the free-roaming wingman drones; `UltimateFly` (`PlantType.UltimateFly = 912`, inheriting from `CactusBlover`) is the hovering tile-bound Laser Drone plant spawned into the 3×3 airspace; `IFVPumpkin` (`PlantType.IFVPumpkin = 935`, inheriting directly from `Pumpkin`) is a separate armored/mechanized defensive pumpkin unrelated to the `BloverPumpkin` drone hierarchy.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Pumpkarrier / 超级南瓜) managing up to 3 orbiting wingmen
    public class SuperPumpkin : BloverPumpkin
    {
        public LittleFly littleFly { get; set; }        // Primary wingman slot (always spawned)
        public LittleFly littleFly2 { get; set; }       // Secondary wingman slot (unlocked via UltiBuff.24)
        public LittleFly littleFly3 { get; set; }       // Tertiary wingman slot (unlocked via UltiBuff.24)

        public virtual void Start();
        public void DelaySummon(float time);            // Schedules delayed wingman instantiation
        public virtual void AttributeEvent();           // Periodic aerial support / drone maintenance tick
        public virtual void DieEventMustExecute(DieReason reason); // Tears down active wingmen on death
        public virtual void CreateFly();                // Spawns orbiting wingman instances into littleFly slots
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow); // Syncs wingmen on Glove reposition
        public virtual GameObject GetFly();             // Resolves wingman prefab to instantiate
    }

    // Ultimate tier (Laser Pumpkin / 究极激光南瓜)
    public class UltimatePumpkin : SuperPumpkin
    {
        public GameObject fly { get; set; }             // Prefab/reference for spawned laser drone unit

        public void Samer();                            // Magnetic-system assimilation (同化) & trait sharing
        public virtual void AttributeEvent();           // Periodic 30s tick driving Supplement(), Samer(), & 3x3 aerial drone spawns
        public virtual void CreateFly();                // Instantiates UltimateLittleFly laser wingmen (1 default, 3 with UltiBuff.24)
        public void Supplement();                       // Replenishes missing wingmen and 3x3 airspace UltimateFly drones
        public virtual void DieEventMustExecute(DieReason reason); // Cleans up active wingmen when destroyed
        public virtual GameObject GetFly();             // Returns UltimateLittleFly laser wingman prefab
    }

    // Sub-species variant (Laser Pumpkin + Cherry Bomb = Chaser Pumpkin / Blast Pumpkin / 樱桃激光南瓜)
    public class CherryUltimatePumpkin : UltimatePumpkin
    {
        public virtual GameObject GetFly();             // Overrides wingman prefab to spawn CherryLittleFly kamikaze drones
        public virtual void AttributeEvent();           // Regenerates expended Chaser Drones once current batch detonates
    }

    // Summoned free-roaming laser wingman entity (UltimatePumpkin's orbiting drone)
    public class UltimateLittleFly : LittleFly
    {
        public LayerMask layerMask { get; set; }        // Physics layer filter for laser beam hit detection
        public bool small { get; set; }                 // Marks secondary/scaled wingman state

        public virtual void Awake();
        public virtual void Update();                   // Tracks targets and drives laser firing cadence
        public virtual void AnimShoot();                // Animation-triggered piercing laser attack callback
        public void AttackZombie(Zombie zombie);        // Applies 200-base laser damage (3x with UltiBuff.25) + trailing splash
        public virtual Zombie GetZombie();              // Acquires priority target (airborne first, then ground)
        public Zombie GetFlyingZombie();                // Scans specifically for airborne/flying zombie threats
        public bool CheckZombie(Zombie zombie);         // Validates target eligibility for laser lock-on
    }

    // Cherry sub-species homing kamikaze drone entity (Chaser Drone / 樱桃僚机)
    public class CherryLittleFly : UltimateLittleFly
    {
        public int dmg { get; set; }                    // Self-destruct Cherry Bomb explosion damage payload

        public virtual void Update();                   // Chases and locks onto target zombies (airborne priority)
        public virtual void Die();                      // Detonates on contact in an explosive cherry blast
    }

    // Hovering tile-bound Laser Drone plant (PlantType.UltimateFly = 912) spawned into 3x3 airspace
    public class UltimateFly : CactusBlover
    {
        public virtual Bullet Shoot1();                 // Fires 200-damage anti-air laser every 1.5s at flying zombies ahead
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Dual-Layer Drone Deployment (`CreateFly`, `GetFly`, `Supplement`, `AttributeEvent`, `fly`):**
   * `UltimatePumpkin` inherits `SuperPumpkin`'s three wingman slots (`littleFly`, `littleFly2`, `littleFly3`) and pairs two distinct drone layers:
     * **Free-Roaming Laser Wingmen (`UltimateLittleFly`):** Spawned via `CreateFly()` / `GetFly()`, these `MonoBehaviour` drones orbit and track targets across the lawn. `OnMove(...)` updates their anchor when the pumpkin is relocated with the Glove, and `DieEventMustExecute(DieReason reason)` cleans them up upon death.
     * **Hovering Airspace Laser Drones (`UltimateFly`, `PlantType.UltimateFly = 912`):** Every ~30 seconds, `AttributeEvent()` calls `Supplement()` to deploy a grid-bound **Laser Drone** (`UltimateFly : CactusBlover`) into an open aerial tile within a 3×3 area around the pumpkin (hovering above ground tiles without occupying ground space) and replenish missing wingmen. `UltimateFly.Shoot1()` fires 200-damage anti-air lasers every 1.5s at flying zombies ahead of it.
2. **Airborne-Priority Laser Targeting (`UltimateLittleFly`: `GetFlyingZombie`, `GetZombie`, `CheckZombie`, `AnimShoot`, `AttackZombie`):**
   * `UltimateLittleFly` extends `LittleFly` with airborne-first target acquisition: `GetZombie()` prioritizes aerial units via `GetFlyingZombie()` before falling back to eligible ground targets validated by `CheckZombie(Zombie)`.
   * On firing (`AnimShoot()` $\rightarrow$ `AttackZombie(Zombie)`), the wingman emits a laser beam (filtered by `layerMask`) approximately every 1 second, dealing `200` base damage across a 1×1 target zone plus 1 tile behind it. The `small` property distinguishes scaled/secondary wingmen instances.
3. **Magnetic System Assimilation & Trait Sharing (`Samer`):**
   * `Samer()` (`同化`) links `UltimatePumpkin` into the **Magnetic System**: when connected to magnetic pumpkin units (such as Pumpklown or Mechanized/Multi-functional Pumpkins / `多功能南瓜`), Laser Pumpkin shares their defensive traits (including Jack-in-the-Box explosion immunity and anti-miner utility) and periodically assimilates/converts a connected Multi-functional Pumpkin in the same magnetic network into another `UltimatePumpkin` (retaining the last remaining Multi-functional Pumpkin).
4. **Travel Mode Modifiers (`UltiBuff.24`, `UltiBuff.25`):**
   * **Weak Modifier (`UltiBuff.24` — *Trinity* / `三位一体`):** Increases orbiting wingman capacity from 1 to **3** (populating `littleFly2` and `littleFly3` in `CreateFly()` / `Supplement()`) and accelerates drone replenishment/production cadence. Applies identically to `CherryUltimatePumpkin`.
   * **Strong Modifier (`UltiBuff.25` — *Laser Beam* / `镭射激光`):** Multiplies wingman and Laser Drone attack damage by **3×** (boosting `UltimateLittleFly` / `UltimateFly` base laser damage from `200` to `600`, alongside armor-shredding effects on hit in newer balance revisions). Also enables Magnetic System / Pumpklown synergy inheritance and unlocks the `CherryUltimatePumpkin` sub-species in Odyssey runs.
5. **Sub-Species & Related Entities (`CherryUltimatePumpkin`, `CherryLittleFly`, `IFVPumpkin`):**
   * **`CherryUltimatePumpkin` (Chaser Pumpkin / Blast Pumpkin / `樱桃激光南瓜`, `PlantType.CherryUltimatePumpkin = 922`):** Fusing `UltimatePumpkin` with Cherry Bomb produces a sub-species inheriting Modifiers `24` and `25` via `MixData.BaseOfUltimatePlants`. It overrides `GetFly()` to deploy **`CherryLittleFly`** (Chaser Drone / `樱桃僚机`), which pursues zombies in `Update()` (prioritizing airborne enemies) and self-destructs in `Die()` for a Cherry Bomb explosion dealing `dmg`. Its overridden `AttributeEvent()` only reproduces a new batch of Chaser Drones once all currently active drones have been expended. Passively, Chaser Pumpkin absorbs explosive cherry damage to heal itself (analogous to Cherry-Nut).
   * **`IFVPumpkin` (Armed Pumpkin / `武装南瓜`, `PlantType.IFVPumpkin = 935`):** Inherits directly from `Pumpkin` (`Plant` $\rightarrow$ `WallNut` $\rightarrow$ `Pumpkin` $\rightarrow$ `IFVPumpkin`) with `bool temp`, `Start()`, `Update()`, and `DieEventMustExecute(DieReason)`. It is a separate armored/mechanized defensive pumpkin entity and is **not** part of the `BloverPumpkin` $\rightarrow$ `SuperPumpkin` $\rightarrow$ `UltimatePumpkin` drone hierarchy.
6. **Harmony Modding Hook Targets:**
   * **Drone Cap & Spawn Timing:** Postfix/Prefix `UltimatePumpkin.CreateFly` or `UltimatePumpkin.Supplement` to customize wingman counts (`littleFly`–`littleFly3`) or alter the 30s `UltimateFly` replenishment loop.
   * **Magnetic Network Assimilation:** Prefix `UltimatePumpkin.Samer` to inspect, accelerate, or suppress conversion of connected Multi-functional Pumpkins.
   * **Wingman Damage & Targeting:** Prefix/Postfix `UltimateLittleFly.AttackZombie(Zombie)` or `UltimateLittleFly.GetFlyingZombie()` to tune laser damage, armor shred, or target filters; patch `CherryLittleFly.Die()` or modify `CherryLittleFly.dmg` to scale Chaser Drone explosions.
   * **Modifier State Checks:** Query `Lawnf.TravelUltimate((UltiBuff)24)` (Trinity / 3 wingmen) and `Lawnf.TravelUltimate((UltiBuff)25)` (Laser Beam / 3× drone damage).

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
