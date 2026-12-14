# Entity Anatomy: `SolarCabbage` / `UltimateCabbage` (Helios Cabbage / Solar Deity Cabbage)

* **Plant Index (`TravelUnlocks`):** `11` (`TravelUnlocks.UltimateCabbage = 11`)
* **PlantType Enum:** `PlantType.UltimateCabbage = 934` | Sub-species: `PlantType.UltimateLunarCabbage = 955`, `PlantType.UltimateRedLunar = 302`
* **Runtime Entity Class Warning:** There is **no** `Il2Cpp.UltimateCabbage` MonoBehaviour class in `Assembly-CSharp.dll`. At runtime, `PlantType.UltimateCabbage` (`934`) instantiates **`Il2Cpp.SolarCabbage`**, with sub-species **`Il2Cpp.LunarCabbage`** (`955`) and **`Il2Cpp.RedLunarCabbage`** (`302`).
* **Travel Mode Modifiers:** Weak `UltiBuff` = `22` *(Glittering / Golden Radiance / `金光闪闪`)* | Strong `UltiBuff` = `23` *(Artificial Sun / `人造太阳`)*
* **Evolution Recipe:** **Sun Cabbage** (`阳光卷心菜`, Cabbage-pult + Sunflower) + **Gold Cabbage** (`金卷心菜`, Cabbage-pult + Marigold)
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `Thrower` $\rightarrow$ `SolarCabbage` $\rightarrow$ `LunarCabbage` $\rightarrow$ `RedLunarCabbage`
* **Sub-Species & Related Classes:**
  * `LunarCabbage` (**Selene Cabbage** / `究极月亮神卷心菜`, ordered fusion `UltimateCabbage` + Plantern) and `RedLunarCabbage` (**Blood Moon Cabbage** / `究极血月神卷心菜`, 2% night-stage mutation of Selene Cabbage) inherit directly from `SolarCabbage` and share Modifiers `22` and `23` via `MixData.BaseOfUltimatePlants`.
  * `Leader_UltimateCabbage` handles proximity-based leader bonuses on tile creation/movement.
  * `Solar`, `SolarBomb`, `Lunar`, and `LunarLine` implement the summoned Mini-Sun, Solar Deity Meteor, Moon/Blood Moon, and synergy beam controllers.
  * `UltimateCabbageCannon` (`PlantType.UltimateCabbageCannon = 966`, inheriting `Thrower` $\rightarrow$ `CabbageCannon` $\rightarrow$ `UltimateCabbageCannon`) is a **separate heavy-mortar Ultimate plant** (*Ultimate Explosive Cabbage Mortar* / `究极爆破迫击炮`), not a sub-species of `SolarCabbage`.
  * `Ulti_lunaCabbage` and `Ulti_cabbageUmbrella` exist in `Assembly-CSharp.dll` only as empty stub subclasses of `Plant` (no declared properties or methods).

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier providing lobbed projectile targeting, flight arc, and umbrella interception
    public class Thrower : Shooter
    {
        public float flightTime { get; set; }

        public virtual void Awake();
        public virtual void SetShoot();
        public virtual bool CheckRange(Zombie zombie);
        public virtual Zombie ThrowerSearchZombie();
        public virtual bool DetactiveEnermy();
        public virtual void PlantShootUpdate();
        public static bool ThrowSearchZombie(Zombie zombie);
        public virtual Bullet ShootZombie(Zombie zombie);
        public Plant FindUmbrella(Vector2 startPosition);
        public virtual Bullet Shoot1();
        public void MelonShoot();
        public virtual Bullet Shoot2();
        public virtual void UniqueEffect2(Bullet bullet);
        public virtual void UniqueEffect(Bullet bullet);
        public virtual BulletType GetBulletType();
        public virtual BulletType GetBulletType2();
    }

    // Ultimate tier: Helios Cabbage / 究极太阳神卷心菜 (PlantType.UltimateCabbage = 934)
    public class SolarCabbage : Thrower
    {
        public SortingGroup back { get; set; }            // Background aura / layer sorting group
        public GameObject solarBombPrefab { get; set; }   // Prefab for spawned SolarBomb / Solar Deity Meteor

        public virtual void Awake();
        public virtual void AttributeEvent();             // Periodic 30s Mini-Sun (Solar) summoning cycle
        public virtual void UniqueEffect(Bullet bullet);  // Applies golden-sun bullet scaling, bounce & UltiBuff.22 excess-sun damage
        public virtual BulletType GetBulletType();        // Resolves Helios sun-cabbage projectile type
        public virtual bool SuperSkill();                 // Golden Bean ($1,000) active trigger: summons Mini-Sun or extends duration by 15s
        public virtual void OnCreate(int theColumn, int theRow); // Registers tile synergy & triggers Leader_UltimateCabbage
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow); // Refreshes pot & leader bonuses on Glove move
        public void SuperStart();                         // Ultimate skill animation start callback
        public void SuperEnd();                           // Ultimate skill animation end callback
    }

    // Sub-species variant: Selene Cabbage / 究极月亮神卷心菜 (PlantType.UltimateLunarCabbage = 955)
    public class LunarCabbage : SolarCabbage
    {
        public int lightLevel { get; set; }               // Current tile Lumos level used for bullet damage scaling
        public bool God { get; }                          // True when Magnetar + Selene Cabbage permanent-moon synergy is active

        public virtual void DieEventMustExecute(DieReason reason); // Cleans up Lunar/synergy state on removal
        public virtual void OnUpdate();                   // Per-frame light-level & synergy state maintenance
        public virtual void UniqueEffect(Bullet bullet);  // Applies Lumos-level damage scaling (+100/lvl base, +300/lvl with UltiBuff.22)
        public virtual BulletType GetBulletType();        // Resolves Selene lunar-cabbage projectile type
        public virtual void AttributeEvent();             // Periodic 30s Moon (Lunar) summoning cycle
        public virtual bool SuperSkill();                 // Golden Bean active trigger for Moon summon / extension
        public static void CreateLunar(Board board);      // Spawns or refreshes the singleton Lunar controller on the board
    }

    // Sub-species night mutation: Blood Moon Cabbage / 究极血月神卷心菜 (PlantType.UltimateRedLunar = 302)
    public class RedLunarCabbage : LunarCabbage
    {
        public virtual BulletType GetBulletType();        // Resolves Blood Moon projectile variant
    }

    // Proximity synergy helper for Solar/Lunar Cabbage formations
    public class Leader_UltimateCabbage
    {
        public static void UpdateLeaderBonus(int theColumn, int theRow);
        public static void UpdateSingleBox(int theColumn, int theRow);
    }

    // Summoned Mini-Sun field controller spawned by SolarCabbage
    public class Solar : MonoBehaviour
    {
        public Solar Instance { get; set; }
        public int damage { get; set; }
        public float deathTime { get; set; }
        public GameObject solarBomb { get; set; }
        public float timer { get; set; }
        public float timer2 { get; set; }
        public Vector2 targetPosition { get; set; }
        public bool arrived { get; set; }
        public ParticleSystem particleSystem1 { get; set; }
        public ParticleSystem particleSystem2 { get; set; }
        public Board board { get; set; }

        public void Awake();
        public void SetDamage();                          // Recalculates global tick damage (scaled by Helios count & UltiBuff.23)
        public bool God();                                // Checks Star-Sun Unity (星神合一) permanent-sun synergy
        public void Update();
    }

    // Solar Deity Meteor projectile controller (spawned via solarBombPrefab / Solar.solarBomb)
    public class SolarBomb : MonoBehaviour
    {
        public Board board { get; set; }
        public int row { get; set; }
        public int dmg { get; set; }
        public int count { get; set; }

        public void Awake();
        public void Start();
        public void SetStartPosition();
        public void Update();
        public void _Update_b__7_0(Zombie zombie);
    }

    // Summoned Moon / Blood Moon controller spawned via LunarCabbage.CreateLunar(Board)
    public class Lunar : MonoBehaviour
    {
        public Lunar Instance { get; set; }
        public bool red { get; set; }                     // True when RedLunarCabbage converts Moon into Blood Moon
        public Board board { get; set; }
        public float timer { get; set; }
        public float summonTimer { get; set; }
        public float lifeTimer { get; set; }
        public List<ZombieType> RedSummonZombies { get; set; }
        public bool God { get; }

        public void Awake();
        public void Init();
        public void Update();
        public void RecoverUpdate();                      // Global plant healing tick (disabled during Blood Moon; 3x with UltiBuff.23)
        public void LiveUpdate();                         // Lifetime decay (paused when Lunar.God is active)
        public void SummonUpdate();                       // Blood Moon zombie wave spawner on unprotected tiles
        public HashSet<Vector2Int> GetFreeBoxes();        // Finds "Moon Clearings" (tiles lacking a Lunar/RedLunar Cabbage in 3x3)
    }

    // Synergy beam renderer connecting Magnetars & Selene Cabbages to a permanent Moon
    public class LunarLine : MonoBehaviour
    {
        public LineRenderer lineRenderer { get; set; }
        public Plant plant { get; set; }
        public Lunar lunar { get; set; }
        public bool attack { get; set; }

        public void Awake();
        public void Start();
        public void Update();
        public void NormalUpdate();                       // Channels energy beam from plant to Lunar
        public void AttackUpdate();                       // Fires merged mega-beam at highest Max-HP zombie
    }

    // Separate heavy-mortar Ultimate plant (PlantType.UltimateCabbageCannon = 966; NOT a SolarCabbage subclass)
    public class UltimateCabbageCannon : CabbageCannon
    {
        public virtual BulletType GetBulletType();
        public virtual Zombie ThrowerSearchZombie();
        public virtual Bullet Shoot1();
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Sun-Charged Lobbed Projectiles & Pot Synergy (`GetBulletType`, `UniqueEffect`, `OnCreate`, `OnMove`):**
   * `SolarCabbage` extends `Thrower`, overriding `GetBulletType()` and `UniqueEffect(Bullet bullet)` to lob heavy sun-infused cabbages over shields that drop sun on hit and bounce onto nearby targets.
   * `OnCreate(int theColumn, int theRow)` and `OnMove(...)` synchronize tile-level interactions—including **Cabbage Pot / Radiant Pot** placement (reducing attack interval to `1.5s`) and proximity formation buffs via `Leader_UltimateCabbage.UpdateLeaderBonus(...)` / `UpdateSingleBox(...)`.
2. **Periodic Mini-Sun & Golden Bean Active Skill (`AttributeEvent`, `SuperSkill`, `SuperStart`, `SuperEnd`, `Solar`):**
   * Every `30s`, `AttributeEvent()` summons a singleton Mini-Sun (`Solar.Instance`) lasting `15s`. While active, `Solar.Update()` deals continuous global damage to all zombies on the board every `0.5s`, scaling with active Helios Cabbage count (`30 + 30 × SolarCabbage count`).
   * When total Sun exceeds `15,000`, each Mini-Sun damage tick consumes `250` Sun to **double (`2×`)** its damage while also boosting natural sun drops and doubling meteor output.
   * Feeding a **Golden Bean** (`1,000` coins) invokes `SuperSkill()` (animated via `SuperStart()` / `SuperEnd()`), immediately summoning a Mini-Sun if none is active or extending the existing Mini-Sun's `deathTime` by `15s`.
3. **Travel Mode Modifiers (`UltiBuff.22` & `UltiBuff.23`):**
   * **Weak Modifier (`UltiBuff.22` — *Glittering* / *Golden Radiance* / `金光闪闪`):**
     * **On `SolarCabbage` (Helios Cabbage):** Grants Sun Cabbage projectile effects (bouncing to zombies within 1 tile) and enables excess-sun damage conversion: when Sun `> 15,000` (effectively `> 15,199`), each shot consumes `floor((sun - 15000) * 0.005)` Sun and adds `consumedSun * 20` bonus damage to that projectile.
     * **On `LunarCabbage` / `RedLunarCabbage` (Selene / Blood Moon Cabbage):** Amplifies Lumos-level (`lightLevel`) bullet damage scaling from `+100` per level (cap `+500`) to **`+300` per `lightLevel`** (cap **`+1,500`** at level 5).
   * **Strong Modifier (`UltiBuff.23` — *Artificial Sun* / `人造太阳`):**
     * **On `SolarCabbage` (Helios Cabbage):** Triples (`3×`) the AoE tick damage dealt by the summoned Mini-Sun (`Solar.SetDamage()`, scaling up to `180 + 120 × SolarCabbage count` per `0.5s` tick in enhanced configurations).
     * **On `LunarCabbage` (Selene Cabbage):** Triples (`3×`) the global healing efficiency of `Lunar.RecoverUpdate()`, raising base healing to `150 × LunarCabbage count` HP/s across injured plants.
4. **Selene Cabbage & Blood Moon Mutation (`LunarCabbage`, `RedLunarCabbage`, `Lunar`):**
   * **`LunarCabbage` (Selene Cabbage / `究极月亮神卷心菜`, `PlantType.UltimateLunarCabbage = 955`):** Ordered fusion of Helios Cabbage + Plantern. Scales projectile damage with tile `lightLevel` (`+100`/lvl base, `+300`/lvl with `UltiBuff.22`) and calls `CreateLunar(Board)` every `30s` to summon a `15s` Moon (`Lunar.Instance`) that heals all injured plants every second (`RecoverUpdate()`—the lowest-HP% plant receives `3×` healing, and healing doubles if a `Solar` Mini-Sun is simultaneously active).
   * **`RedLunarCabbage` (Blood Moon Cabbage / `究极血月神卷心菜`, `PlantType.UltimateRedLunar = 302`):** Has a **2% mutation chance** when fusing Selene Cabbage on night stages. Overrides `GetBulletType()` and flips `Lunar.red = true`, transforming the Moon into a **Blood Moon** that disables plant healing and instead invokes `Lunar.SummonUpdate()` across unprotected "Moon Clearings" (`GetFreeBoxes()`, tiles without a Lunar/RedLunar Cabbage in a 3×3 area) to spawn empowered `RedSummonZombies` waves.
5. **Golden Cross-Plant Synergies (`Solar.God()`, `Lunar.God`, `SolarBomb`, `LunarLine`):**
   * **Star-Sun Unity (`星神合一` — `UltimateStar` + `SolarCabbage`):** With all modifiers for both plants unlocked and the required count fielded (10–12+ each), `Solar.God()` evaluates `true`, making the Mini-Sun permanent and periodically spawning `SolarBomb` (Solar Deity Meteors via `solarBombPrefab`) across the board for massive AoE damage and sun drops.
   * **Lunar-Star / Magnetar Synergy (`Lunar.God` / `LunarCabbage.God` / `LunarLine`):** With all Helios Cabbage and Magnetar/Astrofruit modifiers unlocked and at least 10 Magnetars + 10 Selene Cabbages on the board, the Moon becomes permanent (`LiveUpdate()` pauses decay) and every Magnetar and Selene Cabbage links to it via `LunarLine.NormalUpdate()`, merging into a concentrated mega-beam (`LunarLine.AttackUpdate()`) that melts the highest Max-HP zombie (`100 × channeling plants` every `0.02s`).
6. **Related & Stub Classes Clarification (`UltimateCabbageCannon`, `Ulti_lunaCabbage`, `Ulti_cabbageUmbrella`):**
   * **`UltimateCabbageCannon` (`PlantType.UltimateCabbageCannon = 966`):** Inherits from `CabbageCannon` (not `SolarCabbage`) and represents the separate heavy-mortar Ultimate branch (*Ultimate Explosive Cabbage Mortar* / `究极爆破迫击炮`).
   * **`Ulti_lunaCabbage` & `Ulti_cabbageUmbrella`:** Empty `Plant` subclasses in `Assembly-CSharp.dll` with no fields or methods; do not hook these expecting active Selene Cabbage or Helios Cabbage behavior.

---

## 3. Harmony Modding & Casting Notes

Because `PlantType.UltimateCabbage` (`934`) does **not** have an `Il2Cpp.UltimateCabbage` class, always target `SolarCabbage` (or its subclasses `LunarCabbage` / `RedLunarCabbage`) when casting or patching:

```csharp
// Safe runtime casting for PlantType.UltimateCabbage (934) and its sub-species
if (plant.thePlantType == PlantType.UltimateCabbage ||
    plant.thePlantType == PlantType.UltimateLunarCabbage ||
    plant.thePlantType == PlantType.UltimateRedLunar)
{
    var solar = plant.TryCast<SolarCabbage>();
    var lunar = plant.TryCast<LunarCabbage>(); // Non-null for Selene (955) & Blood Moon (302)
    if (lunar != null)
    {
        int lumos = lunar.lightLevel;
        bool isSynergyActive = lunar.God;
    }
}
```

* **High-Value Patch Targets:**
  * `SolarCabbage.UniqueEffect(Bullet)` / `LunarCabbage.UniqueEffect(Bullet)` — modify excess-sun consumption (`UltiBuff.22`), bounce behavior, or Lumos-level damage scaling.
  * `SolarCabbage.SuperSkill()` / `LunarCabbage.SuperSkill()` — override Golden Bean coin cost or summon extension duration.
  * `Solar.SetDamage()` / `Solar.God()` — customize Mini-Sun global DPS (`UltiBuff.23`) or lower the Star-Sun Unity plant count threshold.
  * `Lunar.RecoverUpdate()` / `Lunar.SummonUpdate()` / `Lunar.GetFreeBoxes()` — adjust Moon healing rates, toggle Blood Moon (`Lunar.red`), or control Blood Moon zombie spawns.
  * `Leader_UltimateCabbage.UpdateLeaderBonus(int, int)` — customize formation proximity buffs.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
