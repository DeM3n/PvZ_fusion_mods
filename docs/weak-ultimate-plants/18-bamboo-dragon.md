# Entity Anatomy: `BambooDragon` (Dragonbreath Torcher)

* **AdvBuff Pair Index:** `18` (`AdvBuff 36` / `37` — Non-Shop Odyssey Line; plus Ascend modifier `AdvBuff 12023`)
* **PlantType IDs:** `BambooDragon` (`979`, *Dragonbreath Torcher*) | Sub-Species: `DragonPot` (`5005`, *Pyroboros Pot*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `BambooDragon` *(Dragonbreath Torcher)*: `300` HP | `200` base attack dmg (`4s` attack interval) | `550` Sun | `90s` CD
  * `DragonPot` *(Pyroboros Pot)*: `300` HP | `1,800` attack dmg (`0s` attack interval — passive buff & periodic detonation carrier) | `575` Sun | `90s` CD
* **Travel Mode Modifiers (`AdvBuff`, Game v4.1):**
  * **`AdvBuff 36` (*Explosive Breath*):** Unlocks **Pyroboros Pot** (`DragonPot`) sub-species. `Dragonbreath Torcher`: Explosion Frequency `×2`; `Pyroboros Pot`: Speed boost duration `×2`.
  * **`AdvBuff 37` (*Heat Momentum*):** `Dragonbreath Torcher`: Each zombie hit by Dragonbreath Torcher's fire breath increases the damage of the next hit of that same attack by `+1%`, stacking up to `+400%`; `Pyroboros Pot`: Triggers **Cherry Bomb** and **Jalapeno** effects every `4s`.
  * **`AdvBuff 12023` (*Ascend: Conflagration*):** `Dragonbreath Torcher`'s attacks additionally release **Jalapeno** effects in all lanes *(Odyssey Ascend buff paired to `PlantType.BambooDragon` in v4.1 runtime data)*.
* **Evolution Recipe (`BaseOfUltimatePlants`):**
  * `BambooDragon` (`979`): `Firecracker` (`222`) + `CherryBomb` (`2`) + `Jalapeno` (`16`) *(Base seeds in `MixData.BaseOfUltimatePlants`: `CherryBomb (2)` + `Jalapeno (16)` + `Firecracker (222)`).*
  * `DragonPot` (`5005`): `BambooDragon` (`979`) + `Pot` (`27`) *(unlocked by `AdvBuff 36`; Base seeds in `MixData.BaseOfUltimatePlants`: `CherryBomb (2)` + `Jalapeno (16)` + `Firecracker (222)` + `Pot (27)`).*
* **Inheritance Chain:**
  * Primary flame-breath attacker (`BambooDragon`): `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `BambooDragon`
  * Sub-species explosive carrier pot (`DragonPot`): `Plant` $\rightarrow$ `Pot` $\rightarrow$ `CherryPot` $\rightarrow$ `DragonPot` *(branches into the `Pot` / `CherryPot` carrier hierarchy rather than inheriting `Shooter` / `BambooDragon`)*
* **Sub-Species & Helper Classes:** `DragonPot` *(Pyroboros Pot)*, `CherryPot` *(immediate pot base class, `PlantType.CherryPot` = `1243`)*, `FireLine` *(flame-stream `MonoBehaviour`)*, `FlyingDragon` *(summoned flying-dragon `MonoBehaviour`)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Primary Weak-Ultimate tier (Dragonbreath Torcher — PlantType.BambooDragon [979])
    public class BambooDragon : Shooter
    {
        public GameObject fireLinePrefab { get; set; }     // Prefab instantiated into FireLine during flame breath
        public GameObject flyingDragonPrefab { get; set; } // Prefab spawned by SummonFlying()
        public FireLine fireLine { get; set; }             // Active flame-stream controller for the current attack
        public SortingGroup particle { get; set; }         // Render-order sorting group for breath VFX
        public int hitCount { get; set; }                  // Per-attack zombie hit counter driving AdvBuff 37 (+1%/hit up to +400%)

        public void StartShooting();                       // Begins flame breath stream and initializes attack state
        public virtual GameObject SearchZombie();          // Scans lane for valid targets to initiate fire breath
        public virtual void FixedUpdate();                 // Advances flame-breath ticks, hit momentum, and explosion cadence
        public void EndShooting();                         // Terminates active FireLine and resets per-attack hitCount
        public void SummonFlying();                        // Spawns flyingDragonPrefab (FlyingDragon) sweeping explosive summon
    }

    // Flame-stream visual & hitbox controller spawned from BambooDragon.fireLinePrefab
    public class FireLine : MonoBehaviour
    {
        public float fadeTime { get; set; }                // Fade-out duration once breath ends
        public List<GameObject> fireArray { get; set; }    // Ordered flame segments spanning the lane
        public float speed { get; set; }                   // Propagation speed of the fire beam
        public bool auto { get; set; }                     // Whether the beam auto-manages its lifecycle

        public void InitFireLine();                        // Initializes fireArray segments along the lane
        public void Start();
        public void FixedUpdate();                         // Advances flame segment movement and damage ticks
        public void Fade();                                // Triggers Fading() coroutine on breath completion
        public IEnumerator Fading();                       // Smoothly fades out fireArray before destruction
        public void Die();                                 // Tears down and destroys the FireLine object
    }

    // Flying explosive dragon summon spawned by BambooDragon.SummonFlying()
    public class FlyingDragon : MonoBehaviour
    {
        public Plant plant { get; set; }                   // Owning BambooDragon plant reference
        public Board board { get; set; }                   // Active Board reference
        public int status { get; set; }                    // Flight/attack phase state machine index
        public float speed { get; set; }                   // Horizontal flight velocity
        public float moreX { get; set; }                   // Horizontal X-offset / overshoot parameter
        public Animator anim { get; set; }                 // Dragon flight/attack animator
        public bool attack { get; set; }                   // Active attack/detonation flag
        public SortingGroup sortingGroup { get; set; }     // Layer sorting for aerial rendering

        public void Awake();
        public void PositionUpdate();                      // Advances aerial trajectory across the lane
        public void Update();
        public void FixedUpdate();                         // Drives flight state transitions and explosive hits
        public void Die();                                 // Despawns the flying dragon after completing its pass
    }

    // Immediate base tier for DragonPot (Cherry Pot — PlantType.CherryPot [1243])
    public class CherryPot : Pot
    {
        public virtual void RecoverAll(bool real);         // Restores HP to supported/synergized plants upon explosive trigger
    }

    // Sub-species explosive carrier pot (Pyroboros Pot — PlantType.DragonPot [5005]; unlocked by AdvBuff 36)
    public class DragonPot : CherryPot
    {
        public SortingGroup head { get; set; }             // Dragon-head visual sorting group
        public HashSet<PlantType> moreAdds { get; set; }   // High-tier/fire-fusion PlantTypes receiving enhanced moreAdd bonus
        public HashSet<PlantType> addTypes { get; set; }   // Standard eligible PlantTypes receiving nomalAdd bonus
        public HashSet<Plant> addPlants { get; set; }      // Active plant instances currently buffed by this pot
        public float nomalAdd { get; set; }                // Standard damage multiplier bonus (exact IL2CPP spelling: nomalAdd)
        public float moreAdd { get; set; }                 // Enhanced damage multiplier bonus for moreAdds types
        public float damageUpdater { get; set; }           // Periodic timer triggering UpdateDamage() / PierdUpdate()
        public float jalaCD { get; set; }                  // Cooldown timer for Jalapeno lane-fire triggers (4s under AdvBuff 37)
        public float cherryCD { get; set; }                // Cooldown timer for Cherry Bomb AoE triggers (4s under AdvBuff 37)

        public virtual void Awake();
        public virtual void Start();
        public virtual void OnCreate(int theColumn, int theRow);
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow);
        public virtual void DieEventMustExecute(DieReason reason); // Unconditional cleanup of addPlants buff state on removal
        public void PierdUpdate();                                 // Periodic aura scan refreshing buffed plants (exact IL2CPP spelling: PierdUpdate)
        public void UpdateDamage();                                // Recomputes and applies nomalAdd / moreAdd damage bonuses
        public virtual void OnUpdate(float dt);                    // Ticks damageUpdater, jalaCD, and cherryCD (4s dual blasts under AdvBuff 37)
        public virtual void InfluenceByJalapeno();                 // Reacts to Jalapeno flame waves (triggers recovery & AddSpeed buffs)
        public virtual void RecoverAll(bool real);                 // Heals supported fusions and dispatches explosive-synergy procs
        public void AddSpeed(Plant plant, float value, int during); // Grants stackable attack-speed boost (duration ×2 under AdvBuff 36)
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Continuous Flame-Breath Stream & Hit Momentum (`StartShooting`, `EndShooting`, `FireLine`, `hitCount`, `AdvBuff 37`):**
   * `BambooDragon` inherits `Shooter` (`300` HP, `200` base attack damage, `4s` `attackInterval`, `550` Sun, `90s` CD) and detects lane targets via `SearchZombie()`.
   * On firing, `StartShooting()` spawns and binds `fireLinePrefab` into `fireLine` (`Il2Cpp.FireLine : MonoBehaviour`), projecting segmented lane flames (`fireArray`, `speed`, `InitFireLine()`) until `EndShooting()` invokes `FireLine.Fade()` / `Fading()`.
   * **`AdvBuff 37` (*Heat Momentum*)** turns dense zombie waves into a scaling damage engine via `BambooDragon.hitCount`: every zombie hit during a single fire-breath attack increases the damage of the next hit of that same attack by **`+1%`**, stacking up to **`+400%`** before resetting at the end of the burst.
2. **Flying Dragon Summons, Doubled Blasts & Ascend Conflagration (`SummonFlying`, `FlyingDragon`, `AdvBuff 36` & `12023`):**
   * `SummonFlying()` instantiates `flyingDragonPrefab` (`Il2Cpp.FlyingDragon : MonoBehaviour`), which sweeps across the lane (`PositionUpdate()`, `FixedUpdate()`) using its state machine (`status`, `attack`, `speed`, `moreX`) to trigger explosive strikes.
   * **`AdvBuff 36` (*Explosive Breath*)** doubles (**`×2`**) `Dragonbreath Torcher`'s explosion frequency.
   * **`AdvBuff 12023` (*Ascend: Conflagration*)** further empowers `Dragonbreath Torcher` so that its attacks additionally release **Jalapeno** lane-fire effects across **all lanes**.
3. **Pyroboros Pot Sub-Species — Explosive Buff Carrier (`DragonPot : CherryPot`, `AdvBuff 36` & `37`):**
   * Unlocked by **`AdvBuff 36` (*Explosive Breath*)** and fused from `BambooDragon` + `Pot` (`575` Sun, `300` HP, `1,800` attack damage, `0s` attack interval, `90s` CD; `PlantType.DragonPot` = `5005`).
   * **Distinct Carrier Hierarchy:** `DragonPot` inherits **`Il2Cpp.CherryPot : Pot`** (not `Shooter` / `BambooDragon`), combining `Pot` placement/movement lifecycle (`OnCreate`, `OnMove`, `DieEventMustExecute`) with `CherryPot.RecoverAll(bool)` and `JalaPot`-style Jalapeno reactivity (`InfluenceByJalapeno()`).
   * **Tiered Damage Aura & Stackable Speed Buffs (`addTypes`, `moreAdds`, `addPlants`, `nomalAdd`, `moreAdd`, `PierdUpdate`, `UpdateDamage`, `AddSpeed`):**
     * Tracks eligible plants in `addTypes` / `moreAdds` and active buffed instances in `addPlants`, periodically reconciling buffs via `PierdUpdate()` and `UpdateDamage()` (driven by `damageUpdater`) to grant `nomalAdd` or enhanced `moreAdd` damage bonuses (such as `+30%` damage to Cherry Bomb / Jalapeno fusions). Note the exact IL2CPP identifiers `nomalAdd` and `PierdUpdate`.
     * When struck by Cherry Bomb / Jalapeno triggers (`InfluenceByJalapeno()`, `RecoverAll(bool)`), heals seated fusions and calls `AddSpeed(Plant plant, float value, int during)` to apply a stackable attack-speed boost.
     * **`AdvBuff 36` (*Explosive Breath*)** doubles (**`×2`**) the `during` duration of `DragonPot`'s speed boost.
   * **Periodic Dual-Detonation Loop (`OnUpdate`, `cherryCD`, `jalaCD`, `AdvBuff 37`):**
     * `OnUpdate(float dt)` ticks both `cherryCD` and `jalaCD`.
     * **`AdvBuff 37` (*Heat Momentum*)** causes `Pyroboros Pot` to automatically trigger **Cherry Bomb** and **Jalapeno** effects (`1,800` base damage) every **`4s`**, creating a self-sustaining loop that continuously damages zombies while re-triggering its own healing and stacked `AddSpeed(...)` buffs.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Dragonbreath Torcher / Pyroboros Pot Odyssey modifiers (verified against Game v4.1 runtime dump)
bool hasExplosiveBreath = Lawnf.TravelAdvanced((AdvBuff)36);    // Unlocks DragonPot; Torcher blast freq x2; Pot speed boost duration x2
bool hasHeatMomentum    = Lawnf.TravelAdvanced((AdvBuff)37);    // Torcher +1%/hit up to +400%; Pot Cherry+Jalapeno every 4s
bool hasConflagration   = Lawnf.TravelAdvanced((AdvBuff)12023); // Ascend: Conflagration — Torcher attacks release all-lane Jalapenos

// Distinguish Dragonbreath Torcher (Shooter hierarchy) vs Pyroboros Pot (CherryPot : Pot hierarchy)
if (plant.thePlantType == PlantType.BambooDragon)
{
    var torcher = plant.TryCast<BambooDragon>();
    if (torcher != null)
    {
        int currentMomentumHits = torcher.hitCount;
        FireLine activeBeam     = torcher.fireLine;
        // Hook BambooDragon.StartShooting / FixedUpdate / EndShooting / SummonFlying
    }
}
else if (plant.thePlantType == PlantType.DragonPot)
{
    // Note: DragonPot inherits Il2Cpp.CherryPot (: Pot), NOT BambooDragon / Shooter
    var pot = plant.TryCast<DragonPot>();
    if (pot != null)
    {
        float baseBonus  = pot.nomalAdd; // Exact IL2CPP property spelling
        float extraBonus = pot.moreAdd;
        float cherryCd   = pot.cherryCD;
        float jalaCd     = pot.jalaCD;
        // Hook DragonPot.OnUpdate / UpdateDamage / PierdUpdate / InfluenceByJalapeno / RecoverAll / AddSpeed
    }
}
```

* **Key Harmony Hook Targets:** `BambooDragon.StartShooting`, `BambooDragon.EndShooting`, `BambooDragon.FixedUpdate`, `BambooDragon.SummonFlying`, `FireLine.FixedUpdate`, `FlyingDragon.FixedUpdate`, `DragonPot.OnUpdate`, `DragonPot.UpdateDamage`, `DragonPot.PierdUpdate`, `DragonPot.InfluenceByJalapeno`, `DragonPot.RecoverAll`, `DragonPot.AddSpeed`, `DragonPot.DieEventMustExecute`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
