# Entity Anatomy: `LaserUmbrella` (Pharos Umbrella)

* **AdvBuff Pair Index:** `11` (`AdvBuff 22` / `23` — Non-Shop Odyssey Line)
* **PlantType IDs:** `LaserUmbrella` (`937`, *Pharos Umbrella*) | Sub-Species: `IceLaserUmbrella` (`975`, *Boreas Umbrella*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `LaserUmbrella` *(Pharos Umbrella)*: `1,000` HP | `300` dmg | `1.0s` interval | `275` Sun | `50s` CD
  * `IceLaserUmbrella` *(Boreas Umbrella)*: `1,000` HP | `80` dmg | `0.5s` interval | `325` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 22` (*Crystal Dynamo*):** Unlocks **Boreas Umbrella** (`IceLaserUmbrella`) sub-species. For `Pharos Umbrella`: Energy Limit `×10`, Recovery Speed `×20`, Healing Speed `×2`. For `Boreas Umbrella`: Scatter Mode damage increases linearly up to `×4`, and Focus Mode damage is `×4`.
  * **`AdvBuff 23` (*Energy Focus*):** For `Pharos Umbrella`: Normal Attack Damage `×3`, Explosion Damage `×10`, Attack Interval shifted to `2.0s`. For `Boreas Umbrella`: Cryo-beam in Focus Mode applies Freeze for `1s`.
* **Evolution Recipe (`BaseOfUltimatePlants`):** `LanternUmbrella` + `Cactus` / Plantern Umbrella line (Base seeds: `Cactus` + `Umbrellaleaf` + `2 × Plantern`; `+ IceShroom` for `IceLaserUmbrella`).
* **Inheritance Chain:** `Plant` $\rightarrow$ `Umbrellaleaf` $\rightarrow$ `CornUmbrella` $\rightarrow$ `LanternUmbrella` $\rightarrow$ `LaserUmbrella` *(and sibling `CornUmbrella` $\rightarrow$ `IceLaserUmbrella`)*
* **Sub-Species Classes:** `IceLaserUmbrella` *(Boreas Umbrella)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Lantern Umbrella) providing grid illumination and stored energy pool
    public class LanternUmbrella : CornUmbrella
    {
        public float recoverEnergyTimer { get; set; }     // Periodic energy regeneration timer
        public int maxEnergy { get; set; }                // Stored energy cap (×10 on Pharos with AdvBuff 22)
        public GameObject lanternLight { get; set; }      // Plantern-derived illumination object
        public ParticleLease lanternLightLease { get; set; }
        public Renderer lightRenderer { get; set; }
        public Vector3 lightPos { get; set; }
        public ParticleSystem par { get; set; }

        public virtual void Awake();
        public virtual void BlockEffect(Zombie zombie);   // Umbrella bounce/deflect defense
        public virtual void Start();
        public void UseEnergy(int cost);                  // Consumes stored energy
        public virtual int GetDamage(int damage);         // Computes effective damage
        public virtual void Tick(float dt);
        public void RecoverEnergyUpdate(float dt);        // Regenerates energy (×20 speed with AdvBuff 22)
        public virtual void DieEventMustExecute(DieReason reason);
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow);
        public virtual void OnCreate(int theColumn, int theRow);
        public virtual void OnAfterInitText();
    }

    // Primary Weak-Ultimate tier (Pharos Umbrella)
    public class LaserUmbrella : LanternUmbrella
    {
        public List<Channel> zombieChannels { get; set; } // Active offensive laser channels locked onto zombies
        public List<Channel> plantChannels { get; set; }  // Active support/relay channels linked to friendly plants
        public GameObject theLightPrefab { get; set; }    // Beam visual prefab per Channel
        public GameObject ballPrefab { get; set; }        // Central light orb prefab
        public GameObject lightBall { get; set; }         // Active central light orb instance
        public bool main { get; set; }                    // Primary hub flag within a linked laser network
        public int maxTarget { get; set; }                // Max simultaneous beam targets
        public float explodeTimer { get; set; }           // Cooldown timer for light explosions
        public float healTimer { get; set; }              // Friendly-plant healing tick timer
        public IEnumerable<Channel> AllChannel { get; }   // Unified iterator over zombieChannels + plantChannels

        public Channel CreateChannel(ChannelType channelType); // Allocates an offensive or friendly-link Channel
        public virtual void Start();
        public virtual void Tick(float dt);
        public virtual void TickInactive(float dt);
        public virtual void OnFixedUpdate();
        public virtual void DieEventMustExecute(DieReason reason); // Tears down channels, links, and light orb
        public void Explode(Vector2 position, int row);            // AoE light blast (×10 dmg with AdvBuff 23)
        public virtual void PlantShootUpdate(float dt);            // Attack cadence (1.0s → 2.0s with AdvBuff 23)
        public void SearchZombieUpdate();                          // Acquires zombie beam targets
        public bool CheckZombie(Zombie zombie);                    // Validates existing zombie channel target
        public void AttackZombie();                                // Fires beam damage (×3 dmg with AdvBuff 23)
        public void UpdateLight(float dt);                         // Syncs beam visuals and lightBall state
        public bool AddZombie(Zombie zombie);                      // Attaches zombie to zombieChannels
        public void HealUpdate(float dt);                          // Heals linked plants (×2 speed with AdvBuff 22)
        public void SearchPlant();                                 // Scans nearby friendly plants for linking
        public bool CheckPlant(Plant plant);                       // Validates existing friendly plant link
        public bool AddPlant(Plant plant);                         // Attaches friendly plant to plantChannels
        public virtual void Connected(Plant plant);                // Callback when linked to a plant/node
        public virtual void DisConnected();                        // Callback when link is severed
    }

    // Sub-species cryo-beam variant (Pharos Umbrella + Ice-shroom = Boreas Umbrella; unlocked by AdvBuff 22)
    // Note: Inherits directly from CornUmbrella rather than LanternUmbrella / LaserUmbrella.
    public class IceLaserUmbrella : CornUmbrella
    {
        public GameObject lanternShine { get; set; }
        public GameObject lightPrefab { get; set; }                    // Cryo-beam LineRenderer prefab
        public Dictionary<int, LineRenderer> lineRenderers { get; set; } // Pooled cryo-beam renderers by ID
        public Dictionary<Zombie, float> zombieCheckings { get; set; } // Per-zombie continuous beam lock timers
        public GameObject lanternLight { get; set; }
        public Vector3 lightPos { get; set; }

        public virtual void BlockEffect(Zombie zombie);   // Umbrella bounce/deflect defense
        public virtual void Tick(float dt);
        public void LightUpdate(float dt);                // Updates cryo-beam geometry and zombieCheckings ramp
        public void AnimShoot();                          // Applies Scatter/Focus cryo-beam damage & 1s Freeze
        public List<Zombie> GetZombies();                 // Collects and orders eligible targets in range
        public virtual GameObject SearchZombie();         // Primary target acquisition
        public LineRenderer GetLineRenderer(int id);      // Fetches or spawns pooled LineRenderer for beam id
        public virtual void OnAfterInitText();
        public virtual void Start();
        public virtual void DieEventMustExecute(DieReason reason);
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow);
        public virtual void OnCreate(int theColumn, int theRow);
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Lantern Energy Pool & Illumination (`LanternUmbrella`: `maxEnergy`, `RecoverEnergyUpdate`, `UseEnergy`):**
   * `LaserUmbrella` inherits `LanternUmbrella`'s Plantern-based grid illumination (`lanternLight`, `lanternLightLease`, `lightRenderer`, maintained across `OnCreate`/`OnMove`) and stored energy economy (`maxEnergy`, `recoverEnergyTimer`, `UseEnergy(int)`).
   * **`AdvBuff 22` (*Crystal Dynamo*)** scales `Pharos Umbrella`'s energy cap by `×10` and boosts `RecoverEnergyUpdate(float)` speed by `×20`, sustaining continuous beam output and network healing under heavy pressure.
2. **Dual-Channel Laser Network, Explosions & Healing (`LaserUmbrella`: `zombieChannels`, `plantChannels`, `AttackZombie`, `Explode`, `HealUpdate`):**
   * Manages two beam registries — `zombieChannels` (offensive beams up to `maxTarget`, maintained by `SearchZombieUpdate` / `CheckZombie` / `AddZombie`) and `plantChannels` (support links maintained by `SearchPlant` / `CheckPlant` / `AddPlant`, with `Connected(Plant)` / `DisConnected()` hooks and `main` hub state), exposed jointly via `AllChannel` and created via `CreateChannel(ChannelType)`.
   * `PlantShootUpdate(float)` triggers `AttackZombie()` (`300` base dmg, `1.0s` base interval), `Explode(Vector2, int)` detonates AoE light blasts on `explodeTimer`, and `HealUpdate(float)` periodically restores HP to linked friendly plants on `healTimer`.
   * **`AdvBuff 22` (*Crystal Dynamo*)** doubles `HealUpdate(float)` healing speed (`×2`).
   * **`AdvBuff 23` (*Energy Focus*)** converts `Pharos Umbrella` into a heavy burst platform: `AttackZombie()` damage is multiplied `×3`, `Explode(Vector2, int)` damage is multiplied `×10`, and attack interval shifts from `1.0s` → `2.0s`.
3. **Boreas Umbrella Sub-Species — Scatter & Focus Cryo-Beams (`IceLaserUmbrella`: `AnimShoot`, `LightUpdate`, `zombieCheckings`):**
   * Unlocked by **`AdvBuff 22` (*Crystal Dynamo*)** by fusing `IceShroom` into the line (`325` Sun, `1,000` HP, `80` base dmg, `0.5s` interval).
   * Rather than subclassing `LaserUmbrella` or `LanternUmbrella`, `IceLaserUmbrella` inherits directly from `CornUmbrella` and runs its own pooled `LineRenderer` cryo-beam pipeline (`lineRenderers`, `GetLineRenderer(int)`) plus a per-target lock duration map (`zombieCheckings: Dictionary<Zombie, float>`).
   * `GetZombies()` / `SearchZombie()`, `LightUpdate(float)`, and `AnimShoot()` drive both **Scatter Mode** (multi-target beams) and **Focus Mode** (concentrated single-target cryo-beam).
   * **`AdvBuff 22` (*Crystal Dynamo*)** ramps Scatter Mode damage linearly up to `×4` (tracked over continuous lock time) and boosts Focus Mode damage to `×4`.
   * **`AdvBuff 23` (*Energy Focus*)** empowers Focus Mode cryo-beams to inflict a `1s` Freeze on hit.
4. **Umbrella Defense & Guaranteed Cleanup (`BlockEffect`, `DieEventMustExecute`):**
   * Both `LaserUmbrella` (via `LanternUmbrella`) and `IceLaserUmbrella` preserve `CornUmbrella` umbrella knockback/deflect behavior via `BlockEffect(Zombie)`.
   * Both override `DieEventMustExecute(DieReason)` so active `Channel` beams, `lineRenderers`, `lightBall`, and `lanternLight` objects are always released on death, shoveling, or fusion replacement.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Pharos / Boreas Umbrella Odyssey modifiers
bool hasCrystalDynamo = Lawnf.TravelAdvanced((AdvBuff)22);
bool hasEnergyFocus   = Lawnf.TravelAdvanced((AdvBuff)23);

// Distinguish Pharos vs Boreas Umbrella
// Important: IceLaserUmbrella inherits CornUmbrella, NOT LaserUmbrella!
if (plant.thePlantType == PlantType.LaserUmbrella)
{
    var pharos = plant.TryCast<LaserUmbrella>();
    // Inspect pharos.maxEnergy, pharos.maxTarget, pharos.zombieChannels, pharos.plantChannels
}
else if (plant.thePlantType == PlantType.IceLaserUmbrella)
{
    var boreas = plant.TryCast<IceLaserUmbrella>();
    // Inspect boreas.zombieCheckings, boreas.lineRenderers
}
```

* **Key Harmony Hook Targets:** `LanternUmbrella.RecoverEnergyUpdate`, `LaserUmbrella.AttackZombie`, `LaserUmbrella.Explode`, `LaserUmbrella.HealUpdate`, `LaserUmbrella.PlantShootUpdate`, `IceLaserUmbrella.AnimShoot`, `IceLaserUmbrella.LightUpdate`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
