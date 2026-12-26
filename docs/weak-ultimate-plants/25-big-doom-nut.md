# Entity Anatomy: `BigDoomNut` (Titan Doom-nut)

* **AdvBuff Pair Index:** `25` (`AdvBuff 50` / `51` — Non-Shop Odyssey Line)
* **PlantType IDs:** `BigDoomNut` (`5009`, *Titan Doom-nut*) | Sub-Species: `LongDoomCaltrop` (`5010`, *Titan Doom Spikerock*) | Rolling Entity Class: `BigDoomNutBall` *(inherits `BigWallNut`)*
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `BigDoomNut` *(Titan Doom-nut)*: `64,000` HP | `1,800` base attack dmg (`0` attack interval — rolling boulder & death detonation) | `350` Sun | `50s` CD
  * `LongDoomCaltrop` *(Titan Doom Spikerock)*: `64,000` HP | `320` base attack dmg (`1s` attack interval) | `400` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`, Game v4.1):**
  * **`AdvBuff 50` (*Hyper-Mass*):** Doubles `Titan Doom-nut`'s damage (`×2`) and halves damage taken (`×0.5`). `Titan Doom Spikerock` (`LongDoomCaltrop`) shares both effects.
  * **`AdvBuff 51` (*Spirit of Embers*):** Unlocks **Titan Doom Spikerock** (`LongDoomCaltrop`). Allows `Titan Doom-nut` to stay on the field and spawn rolling Titan Doom-nuts (`BigDoomNutBall`) every `25s`, accelerating by `0.5s` when an **Ember**-afflicted zombie dies in this lane; gives `Titan Doom Spikerock` a `5%` chance to gain `1` growth stack when an **Ember**-afflicted zombie dies in this lane.
* **Evolution Recipe (`BaseOfUltimatePlants`):**
  * `BigDoomNut` (`5009`): `2 × WallNut (3)` + `2 × DoomShroom (11)` *(Twin Doom-nut fusion line)*.
  * `LongDoomCaltrop` (`5010`): `2 × WallNut (3)` + `2 × DoomShroom (11)` + `Caltrop (17)` *(adds `Caltrop` / Spikeweed to `BigDoomNut`; unlocked by `AdvBuff 51` *Spirit of Embers*)*.
* **Inheritance Chain:**
  * Primary: `Plant` $\rightarrow$ `WallNut` $\rightarrow$ `BigDoomNut`
  * Rolling Entity: `BigWallNut` $\rightarrow$ `BigDoomNutBall`
  * Sub-Species: `Plant` $\rightarrow$ `Caltrop` $\rightarrow$ `LongDoomCaltrop`
* **Sub-Species / Related Classes:** `LongDoomCaltrop` *(Titan Doom Spikerock)*, `BigDoomNutBall` *(rolling Titan Doom-nut spawned by `BigDoomNut` and trappable by `LongDoomCaltrop`)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Wall-nut defensive base)
    public class WallNut : Plant
    {
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
        public virtual void ReplaceSprite();
        public virtual void OnTriggerStay2D(Collider2D collision);
        public virtual void FixedUpdate();
    }

    // Primary Weak-Ultimate tier (Titan Doom-nut — PlantType.BigDoomNut [5009])
    public class BigDoomNut : WallNut
    {
        public int summonEnergy { get; set; }                      // Energy / charge counter driving resident roller spawning
        public float residentScale { get; set; }                   // Target scale while staying resident on the field (AdvBuff 51)
        public float departureDuration { get; set; }               // Animation duration before departing as a rolling BigDoomNutBall
        public float summonDuration { get; set; }                  // Total duration of a resident roller-summon animation cycle
        public float summonMoment { get; set; }                    // Normalized/elapsed timestamp within summonDuration when SpawnRoller fires
        public BigDoomNutBall bowlingPrefab { get; set; }          // Prefab instantiated when spawning a rolling Titan Doom-nut
        public BigDoomNutDamageArt damageArt { get; set; }         // Visual damage-state controller synced to current HP
        public Vector3 restScale { get; set; }                     // Baseline resting transform scale on the tile
        public Vector3 departureStartScale { get; set; }           // Initial scale captured when beginning departure transition
        public float energyTime { get; set; }                      // Elapsed timer toward the 25s resident summon interval (accelerated -0.5s on Ember deaths)
        public float departureTime { get; set; }                   // Elapsed timer through departureDuration
        public float summonTime { get; set; }                      // Elapsed timer through the active summonDuration animation
        public int LimDamage { get; }                              // Per-hit incoming damage cap
        public bool HasChargedStrike { get; }                      // Whether charged-strike damage mitigation is currently active

        public static int ApplyChargedStrikeReduction(int damage); // Static damage-reduction helper for charged-strike mitigation
        public void OnEnable();                                    // Registers lane/zombie-death event listeners (OnZombieDeath)
        public void OnDisable();                                   // Unregisters event listeners on disable/destroy
        public virtual void Start();                               // Initializes rest/resident scale, timers, and visual art state
        public virtual void OnAfterInitText();                     // Configures dynamic runtime HUD/tooltip text
        public virtual void ReplaceSprite();                       // Updates BigDoomNutDamageArt / crack visuals from current HP
        public virtual int ModifyDamageBeforeRedirect(int damage); // Applies Hyper-Mass (AdvBuff 50) halving, charged-strike reduction, and LimDamage before redirect
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
        public virtual void Crashed(int level, int soundID, Zombie zombie); // Handles vehicle/Gargantuar crush impacts
        public virtual void DieEvent(DieReason reason);            // Triggers death cleanup and ExplodeOnDeath
        public static void ExplodeOnDeath(Plant plant, DieReason reason); // Shared Doom-shroom death detonation logic
        public virtual void OnUpdate(float dt);                    // Advances departure sequence or 25s resident roller-summon cycle (AdvBuff 51)
        public void OnZombieDeath(Object value);                   // AdvBuff 51: accelerates energyTime by 0.5s when an Ember-afflicted zombie dies in this lane
        public virtual bool OnClicked(Mouse mouse);                // Handles player click interaction (manual launch / summon trigger)
        public void Resize(Vector3 scale);                         // Smoothly updates transform scale and colliders during departure/residence
        public void SpawnRoller(bool departing);                   // Instantiates bowlingPrefab (BigDoomNutBall) and calls Initialize(this, departing)
        public string _OnAfterInitText_b__20_0();                  // Compiler-generated dynamic text formatter lambda
    }

    // Rolling Titan Doom-nut projectile/bowling entity spawned by BigDoomNut
    public class BigDoomNutBall : BigWallNut
    {
        public int maxGrowthStacks { get; set; }                   // Hard cap on rolling growth stacks
        public int earlyGrowthStackLimit { get; set; }             // Early-phase growth stack threshold
        public float baseRollSpeed { get; set; }                   // Baseline horizontal rolling velocity
        public float rollSlowdownPerStack { get; set; }            // Roll speed reduction applied per accumulated growth stack
        public int growthDamagePercent { get; set; }               // Percent roll-damage bonus granted per growth stack
        public double growthInterval { get; set; }                 // Interval between rolling growth ticks
        public int crushContactDamage { get; set; }                // Periodic crush damage dealt/taken during sustained zombie contact
        public double crushContactInterval { get; set; }           // Cooldown between crush-contact ticks per zombie
        public BigDoomNutDamageArt damageArt { get; set; }         // Visual damage-state controller for the rolling boulder
        public HashSet<Zombie> growthTargets { get; set; }         // Zombies currently contributing to rolling growth checks
        public Dictionary<Zombie, double> nextCrushContactHits { get; set; } // Per-zombie next-hit timestamps for crush contact
        public Vector3 launchScale { get; set; }                   // Scale captured at launch from BigDoomNut
        public int growthStacks { get; set; }                      // Current rolling growth stack count
        public double nextGrowthTime { get; set; }                 // Next game-time timestamp eligible for a growth stack tick
        public long recoilPercentRemainder { get; set; }           // Fixed-point remainder accumulator for percentage recoil damage
        public long recoilHalfRemainder { get; set; }              // Fixed-point remainder accumulator for halved recoil (AdvBuff 50)
        public bool resolvingDeath { get; set; }                   // Re-entrancy guard during ResolveRollingDeath / DieEvent
        public bool restoredTrapGrowth { get; set; }               // True when growth stacks were restored after LongDoomCaltrop trapping/deserialization
        public int LimDamage { get; }                              // Per-hit incoming damage cap
        public bool CanRollHit { get; }                            // True while the ball is actively rolling and eligible to strike zombies
        public int TrappedGrowthStacks { get; }                    // Effective growth stacks reported to LongDoomCaltrop trap storage

        public void RestoreGrowthForTrap(int stacks);              // Restores growthStacks when loaded/caught inside a LongDoomCaltrop trap
        public void TakeCrushContactDamage(Zombie source);         // Applies gated crush-contact recoil/damage against a contacted zombie
        public void Initialize(BigDoomNut owner, bool departing);  // Copies owner state/scale/HP and launches rolling physics
        public virtual void TryBeDisable(float timer, bool force); // Handles disable/stun resistance while rolling
        public virtual void Round();                               // Rolling physics/rotation step
        public virtual int GetRollDamage();                        // Computes rolling impact damage (base + growthStacks * growthDamagePercent, x2 with AdvBuff 50)
        public virtual int ModifyDamageBeforeRedirect(int damage); // Applies Hyper-Mass (AdvBuff 50) halving and LimDamage before redirect
        public virtual bool Instead(int damage);                   // Checks damage interception/substitution rules
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
        public virtual void ReplaceSprite();                       // Syncs BigDoomNutDamageArt crack visuals to HP
        public virtual void Tick(float dt);                        // Per-frame rolling growth, slowdown, and crush-contact update
        public void ResolveRollingDeath();                         // Finalizes boulder destruction cleanly with resolvingDeath guard
        public virtual void DieEvent(DieReason reason);            // Triggers Doom detonation on death
        public virtual void DamageRollTarget(Zombie zombie, int damage); // Deals computed roll damage to a struck zombie
        public virtual void OnRollHit(Zombie zombie);              // Entry point on colliding with a zombie while rolling
    }

    // Sub-species (Titan Doom Spikerock — PlantType.LongDoomCaltrop [5010]; unlocked by AdvBuff 51)
    public class LongDoomCaltrop : Caltrop
    {
        public int MaxStacks { get; set; }                         // Maximum attainable growth stacks
        public int GrowthShield { get; set; }                      // Shield value granted per growth stack
        public float VehicleGraceDuration { get; set; }            // Post-crush grace window against repeated vehicle hits
        public float InitialSizeMultiplier { get; set; }           // Starting width/size multiplier before growth stacks
        public List<LongDoomNutTrap> traps { get; set; }           // Active trapped rolling-nut entries held on the spikes
        public int appliedStacks { get; set; }                     // Growth stacks already applied to visuals/colliders
        public bool appliedTrait { get; set; }                     // Tracks whether Odyssey modifier/trait state has been synced
        public int shownStorage { get; set; }                      // Cached storage usage value displayed in UI/art
        public LongDoomCaltropArt art { get; set; }                // Procedural multi-tile spikerock visual/compression controller
        public HashSet<BigWallNut> releasedBalls { get; set; }     // Recently released rolling nuts ignored briefly to prevent instant re-catch
        public HashSet<BigWallNut> restoringBalls { get; set; }    // Rolling nuts currently being restored from save data
        public Il2CppReferenceArray<Collider2D> contactColliders { get; set; } // Dynamic colliders spanning expanded CellWidth/GroundWidth
        public Il2CppStructArray<bool> contactEnabled { get; set; }            // Per-collider enablement mask synced during RefreshProtection/RefreshGrowth
        public BoxCollider2D clickArea { get; set; }               // Click hitbox resized to match current grown width
        public float releaseTime { get; set; }                     // Elapsed animation timer during ReleaseBalls()
        public bool releasedAtPeak { get; set; }                   // Whether trapped balls were ejected at the peak of the release animation
        public int forwardedDamageDepth { get; set; }              // Recursion depth guard when forwarding damage to/from trapped balls
        public bool resolvingBallDeath { get; set; }               // Re-entrancy guard when a trapped ball dies
        public bool wasCovered { get; set; }                       // Tracks whether the spikerock was previously shielded by caught balls
        public float vehicleGraceRemaining { get; set; }           // Remaining seconds of VehicleGraceDuration immunity
        public Dictionary<IDamageMaker, int> hammerFrames { get; set; } // Per-attacker frame guard deduplicating multi-collider hammer hits
        public string pendingBallSave { get; set; }                // Serialized JSON payload of trapped balls awaiting post-load restoration
        public int LimDamage { get; }                              // Per-hit incoming damage cap
        public bool HasCaughtBalls { get; }                        // True if traps contains at least one active rolling nut
        public bool BlocksDirectDamage { get; }                    // True when caught balls intercept direct damage to the spikerock
        public float SpikeCompression { get; }                     // Visual/mechanical spike compression ratio under trapped balls
        public int Stacks { get; }                                 // Current accumulated growth stacks
        public int StorageCapacity { get; }                        // Total rolling-nut storage slots derived from current growth
        public int UsedStorage { get; }                            // Sum of StorageCost() across currently trapped balls
        public float CellWidth { get; }                            // Logical tile span of the grown spikerock
        public float GroundWidth { get; }                          // World-space width covered by contactColliders and clickArea
        public Il2CppReferenceArray<Collider2D> Cols { get; }      // Active collider array accessor

        public static int StorageCost(BigWallNut ball);            // Computes storage slots required to trap a given rolling nut
        public static int EquivalentDoomStacks(BigWallNut ball);   // Converts a trapped ball's growth into equivalent Doom stacks
        public void OnEnable();                                    // Subscribes to zombie-death events (OnZombieDeath)
        public void OnDisable();                                   // Unsubscribes event listeners
        public virtual void OnCreate(int column, int row);         // Placement hook initializing grid footprint & traps
        public virtual void Start();                               // Initializes art, colliders, service registration, and growth state
        public void EnsureService();                               // Guarantees the board-level trap/caltrop service is active
        public virtual void Tick(float dt);                        // Updates vehicle grace timer, release sequence, and trapped ball states
        public bool TryCatch(BigWallNut ball);                     // Checks storage capacity & release cooldown before calling Catch()
        public bool Catch(BigWallNut ball, bool restored);         // Impales/stores a rolling nut inside traps and refreshes protection
        public void ValidateStorage();                             // Prunes dead/invalid trap entries and reconciles UsedStorage
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow); // Relocates spikerock and trapped balls on board move
        public void Forget(LongDoomNutTrap trap);                  // Removes a trap entry once released or destroyed
        public void RememberReleased(BigWallNut ball);             // Adds a ball to releasedBalls so it clears the spikerock without re-catching
        public void RefreshProtection();                           // Updates BlocksDirectDamage, collider flags, and art compression
        public virtual bool OnClicked(Mouse mouse);                // Player click interaction triggering ReleaseBalls()
        public virtual void TakeDamage(int damage, IDamageMaker source, DamageType type, PlantType reportType, bool fix);
        public void TakeBallDamage(int damage, IDamageMaker source, DamageType type, PlantType reportType, bool fix); // Routes damage to/through trapped balls
        public virtual void Crashed(int level, int soundID, Zombie zombie); // Handles vehicle crush with VehicleGraceDuration
        public void TakeHammerDamage(int damage, IDamageMaker source);      // Handles Gargantuar/hammer hits with hammerFrames deduplication
        public void PrepareWheel(SavePlantData snapshot);          // Prepares serialized wheel/trapped-ball state for spawning/switching
        public virtual void ReadyToAttack();                       // Caltrop target acquisition across expanded contactColliders
        public virtual void AnimAttack();                          // Animation-triggered spike strike across lane footprint
        public void ReleaseBalls();                                // Ejects all trapped rolling nuts back down the lane
        public virtual void DieEvent(DieReason reason);            // Releases/cleans up traps and executes Doom death detonation
        public void Grow();                                        // Increments growth stacks (up to MaxStacks), grants GrowthShield, and widens footprint
        public virtual void GetShield(float value);                // Adds shield points (e.g., from Grow())
        public void RefreshGrowth();                               // Rebuilds collider span, StorageCapacity, and LongDoomCaltropArt from Stacks
        public virtual int ModifyDamageBeforeRedirect(int damage); // Applies Hyper-Mass (AdvBuff 50) halving and LimDamage before redirect
        public virtual void OnAfterInitText();                     // Configures dynamic runtime HUD/tooltip text (stacks, storage)
        public virtual void OnAttack(Zombie zombie);               // Per-zombie spike hit callback (320 base dmg, x2 with AdvBuff 50)
        public virtual void KillCar();                             // Destroys rolling vehicles contacting the spikerock
        public void OnZombieDeath(Object value);                   // AdvBuff 51: 5% chance to call Grow() when an Ember-afflicted zombie dies in this lane
        public virtual void BeforeSerialized(SavePlantData data);  // Serializes trapped balls into pendingBallSave / SavePlantData
        public virtual void AfterDeserialized(SavePlantData data); // Restores saved growth stacks and schedules RestoreBalls(json)
        public void RestoreBalls(string json);                     // Re-instantiates saved LongDoomSavedBall entries from JSON
        public static float SavedBallWidth(LongDoomSavedBall entry); // Computes horizontal offset width for a serialized trapped ball
        public IEnumerator CatchRestored(BigWallNut ball, Vector3 offset); // Coroutine re-catching restored balls at saved offsets
        public static bool TrySwitch(CreatePlant creator, Board board, int column, int row, PlantType seed, TravelRoguePlantData materialData, ref Plant result); // Handles fusion/switching into LongDoomCaltrop
        public bool _Tick_b__47_1(BigWallNut b);                   // Compiler-generated predicate inside Tick(float)
        public string _OnAfterInitText_b__70_0();                  // Compiler-generated dynamic text formatter lambda
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Departing Boulder vs. Resident Spawner (`BigDoomNut`, `SpawnRoller`, `OnUpdate`, `OnZombieDeath`, `AdvBuff 51`):**
   * `BigDoomNut` (`5009`, `64,000` HP, `1,800` base damage, `350` Sun, `50s` CD) bridges defensive `WallNut` mechanics with a rolling Doom boulder (`bowlingPrefab` $\rightarrow$ `BigDoomNutBall`).
   * At baseline, `OnUpdate(float dt)` drives `departureTime` across `departureDuration` (interpolating scale from `departureStartScale` via `Resize(Vector3)`) and calls `SpawnRoller(departing: true)` to launch the Titan Doom-nut down the lane.
   * **`AdvBuff 51` (*Spirit of Embers*)** lets `BigDoomNut` **remain resident on the field** (scaled via `residentScale` / `restScale`) and automatically call `SpawnRoller(departing: false)` every **`25s`** (`energyTime` $\rightarrow$ `summonTime` / `summonMoment` / `summonDuration`). Subscribed in `OnEnable()` / `OnDisable()`, `OnZombieDeath(Object)` **accelerates the summon timer by `0.5s`** whenever an **Ember**-afflicted zombie dies in the same lane. `OnClicked(Mouse)` exposes manual click interaction.
2. **Hyper-Mass Scaling, Damage Mitigation & Doom Death Explosion (`ModifyDamageBeforeRedirect`, `ApplyChargedStrikeReduction`, `ExplodeOnDeath`, `AdvBuff 50`):**
   * `BigDoomNut`, `BigDoomNutBall`, and `LongDoomCaltrop` all implement `LimDamage` and override `ModifyDamageBeforeRedirect(int)` (with `BigDoomNut` additionally checking `HasChargedStrike` / `ApplyChargedStrikeReduction(int)`). Upon destruction, `DieEvent(DieReason)` triggers Doom-shroom detonation via the shared static `BigDoomNut.ExplodeOnDeath(Plant, DieReason)`.
   * **`AdvBuff 50` (*Hyper-Mass*)** **doubles outgoing damage (`×2`) and halves incoming damage taken (`×0.5`)** on `Titan Doom-nut`, its spawned `BigDoomNutBall` rollers, and `Titan Doom Spikerock` (`LongDoomCaltrop`).
3. **Rolling `BigDoomNutBall` Growth, Slowdown & Crush Contact (`BigDoomNutBall : BigWallNut`):**
   * Spawned via `Initialize(BigDoomNut owner, bool departing)`, `BigDoomNutBall` rolls forward in `Round()` / `Tick(float dt)` and strikes zombies through `OnRollHit(Zombie)` $\rightarrow$ `DamageRollTarget(Zombie, int)` using `GetRollDamage()` whenever `CanRollHit` is true.
   * Engaging zombies (`growthTargets`) increments `growthStacks` on `growthInterval` (`nextGrowthTime`) up to `earlyGrowthStackLimit` / `maxGrowthStacks`, scaling roll damage via `growthDamagePercent` while reducing forward velocity by `rollSlowdownPerStack` from `baseRollSpeed`.
   * Sustained contact triggers `TakeCrushContactDamage(Zombie)` gated per zombie via `nextCrushContactHits`, `crushContactDamage`, and `crushContactInterval`, with exact fractional recoil tracking (`recoilPercentRemainder`, `recoilHalfRemainder`) and safe teardown via `ResolveRollingDeath()` (`resolvingDeath`). When trapped and restored by `LongDoomCaltrop`, stack counts sync through `TrappedGrowthStacks`, `restoredTrapGrowth`, and `RestoreGrowthForTrap(int)`.
4. **Titan Doom Spikerock — Growth Stacks, Rolling-Nut Trap Storage & Damage Forwarding (`LongDoomCaltrop : Caltrop`, `AdvBuff 51`):**
   * Unlocked by **`AdvBuff 51` (*Spirit of Embers*)**, `LongDoomCaltrop` (`5010`, `64,000` HP, `320` base damage, `1s` attack interval, `400` Sun, `50s` CD) extends `Caltrop` by fusing `Caltrop (17)` onto the `BigDoomNut` line (with placement/switching handled through `TrySwitch(...)` and `OnCreate(int, int)`).
   * **Growth & Footprint Expansion (`Grow`, `GetShield`, `RefreshGrowth`, `OnZombieDeath`):** Accumulating `Stacks` (capped at `MaxStacks`) grants `GrowthShield` via `GetShield(float)` and dynamically widens `CellWidth`, `GroundWidth`, `contactColliders`, `clickArea`, and `StorageCapacity` in `RefreshGrowth()`. Under **`AdvBuff 51` (*Spirit of Embers*)**, `OnZombieDeath(Object)` provides a **`5%` chance** to trigger `Grow()` (`+1` growth stack) whenever an **Ember**-afflicted zombie dies in the same lane.
   * **Rolling-Nut Storage & Release (`TryCatch`, `Catch`, `ReleaseBalls`, `OnClicked`):** Passing `BigWallNut` / `BigDoomNutBall` entities are intercepted by `TryCatch(BigWallNut)` $\rightarrow$ `Catch(BigWallNut, bool)` into `traps` (`List<LongDoomNutTrap>`) based on `StorageCost(BigWallNut)` vs. `StorageCapacity` / `UsedStorage` (with `EquivalentDoomStacks(BigWallNut)` evaluating trapped Doom-nut strength). While `HasCaughtBalls` is active, `BlocksDirectDamage` and `RefreshProtection()` route incoming hits through `TakeBallDamage(...)` (guarded by `forwardedDamageDepth` and `resolvingBallDeath`). Clicking the spikerock (`OnClicked(Mouse)`) executes `ReleaseBalls()` and records ejected rollers in `releasedBalls` (`RememberReleased`) so they launch cleanly without being immediately re-trapped; save/load persistence preserves trapped balls via `BeforeSerialized` / `AfterDeserialized` $\rightarrow$ `RestoreBalls(string)` and `CatchRestored(...)`.
   * **Anti-Vehicle & Hammer Protection (`Crashed`, `KillCar`, `TakeHammerDamage`):** `KillCar()` destroys enemy vehicles while `vehicleGraceRemaining` (`VehicleGraceDuration`) prevents instant multi-hit vehicle shreds, and `hammerFrames` deduplicates per-frame hammer strikes across its expanded `contactColliders`.

---

## 3. Modding Snippets & Harmony Hook Targets

```csharp
// Check Titan Doom-nut / Titan Doom Spikerock Odyssey modifiers (verified against Game v4.1 runtime dump)
bool hasHyperMass      = Lawnf.TravelAdvanced((AdvBuff)50); // Damage x2, damage taken halved (shared by Spikerock)
bool hasSpiritOfEmbers = Lawnf.TravelAdvanced((AdvBuff)51); // Unlocks LongDoomCaltrop; 25s roller spawn (-0.5s/Ember kill); 5% Spikerock growth/Ember kill

// Inspect live BigDoomNut / LongDoomCaltrop instances
if (plant.thePlantType == PlantType.BigDoomNut)
{
    var titanNut = plant.TryCast<BigDoomNut>();
    if (titanNut != null)
    {
        float energyProgress = titanNut.energyTime;
        // Hook BigDoomNut.SpawnRoller / OnUpdate / OnZombieDeath / ModifyDamageBeforeRedirect
    }
}
else if (plant.thePlantType == PlantType.LongDoomCaltrop)
{
    var doomSpike = plant.TryCast<LongDoomCaltrop>();
    if (doomSpike != null)
    {
        int stacks = doomSpike.Stacks;
        int used   = doomSpike.UsedStorage;
        int cap    = doomSpike.StorageCapacity;
        // Hook LongDoomCaltrop.TryCatch / ReleaseBalls / Grow / OnZombieDeath / TakeBallDamage
    }
}
```

* **Key Harmony Hook Targets:**
  * `BigDoomNut`: `SpawnRoller`, `OnUpdate`, `OnZombieDeath`, `ModifyDamageBeforeRedirect`, `ApplyChargedStrikeReduction`, `ExplodeOnDeath`, `OnClicked`.
  * `BigDoomNutBall`: `Initialize`, `GetRollDamage`, `OnRollHit`, `DamageRollTarget`, `TakeCrushContactDamage`, `Tick`, `ModifyDamageBeforeRedirect`, `ResolveRollingDeath`.
  * `LongDoomCaltrop`: `TryCatch`, `Catch`, `ReleaseBalls`, `Grow`, `RefreshGrowth`, `OnZombieDeath`, `OnAttack`, `TakeBallDamage`, `ModifyDamageBeforeRedirect`, `Crashed`, `KillCar`, `TrySwitch`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
