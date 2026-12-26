# Entity Anatomy: `GoldThreeTorch` (Money-Making Three-peater Torchwood)

* **AdvBuff Pair Index:** `10` (`AdvBuff 20` / `21` — Non-Shop Odyssey Line; `TravelAdvanture.GoldThreeTorch`)
* **PlantType IDs:** `GoldThreeTorch` (`932`) | Sub-Species: `GoldThreePlantern` (`982`, *Money-Making Three-peater Plantern*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `GoldThreeTorch` *(Money-Making Three-peater Torchwood)*: `300` HP | `0` base attack dmg | `575` Sun | `50s` CD
  * `GoldThreePlantern` *(Money-Making Three-peater Plantern)*: `300` HP | `0` base attack dmg | `425` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`, Game v4.1):**
  * **`AdvBuff 20` (*Tycoon*):** `Money-Making Three-peater Torchwood`: Each `1,000` Money increases boosted projectile carrier damage by `1%`. `Money-Making Three-peater Plantern` shares the above effect.
  * **`AdvBuff 21` (*Good Fortune Streak*):** Unlocks **Money-Making Three-peater Plantern** (`GoldThreePlantern`) sub-species. `Money-Making Three-peater Torchwood`'s coin bullets deal splash damage like Fire Peas.
* **Evolution Recipe (`BaseOfUltimatePlants`):** `ThreeTorch` (`ThreePeater` + `TorchWood`) + `GoldMagnet` (`Marigold` + `Magnetshroom`) = `GoldThreeTorch` (Base seeds: `ThreePeater (14)` + `TorchWood (18)` + `Marigold (31)` + `Magnetshroom (25)`; `+ Plantern (20)` for `GoldThreePlantern`).
* **Inheritance Chain:**
  * `GoldThreeTorch`: `Plant` $\rightarrow$ `TorchWood` $\rightarrow$ `GoldThreeTorch`
  * `ThreeGoldPlantern` *(implements `PlantType.GoldThreePlantern`)*: `Plant` $\rightarrow$ `Plantern` $\rightarrow$ `ThreePlantern` $\rightarrow$ `ThreeGoldPlantern`
* **Sub-Species Classes:** `ThreeGoldPlantern` *(note the swapped word order vs. `PlantType.GoldThreePlantern`; there is no `Il2Cpp.GoldThreePlantern` class in `Assembly-CSharp.dll`)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Torchwood) providing projectile collision interception and ignition eligibility checks
    public class TorchWood : Plant
    {
        public virtual void OnTriggerEnter2D(Collider2D collision); // Detects passing friendly projectiles
        public bool CheckFire(Bullet bullet);                       // Validates whether an incoming bullet can be ignited/converted
    }

    // Primary Weak-Ultimate tier (Money-Making Three-peater Torchwood; PlantType.GoldThreeTorch = 932)
    public class GoldThreeTorch : TorchWood
    {
        public virtual void OnTriggerEnter2D(Collider2D collision); // Intercepts friendly projectiles and delegates to FireBullet
        public void FireBullet(Bullet bullet);                      // Converts an incoming bullet into a 3-lane Gold + Silver coin volley
        public void SetBullet(int theRow, BulletType theBulletType, float theDamage, float speed, BulletMoveWay theMoveWay, float offset); // Spawns each lane-shifted coin bullet with scaled damage/trajectory
    }

    // Immediate base tier for sub-species (Three-peater Plantern; PlantType.ThreePlantern = 1379)
    public class ThreePlantern : Plantern
    {
        public Transform shoot3 { get; set; }                       // Three-way emitter/beam anchor transform

        public virtual void DieEventMustExecute(DieReason reason);  // Unconditional light-grid cleanup on death/removal
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow); // Re-registers illumination when moved
        public virtual void OnCreate(int theColumn, int theRow);    // Registers illumination grid on placement
    }

    // Sub-species variant (Money-Making Three-peater Plantern; implements PlantType.GoldThreePlantern = 982; unlocked by AdvBuff 21)
    public class ThreeGoldPlantern : ThreePlantern
    {
        public GameObject laserPrefab { get; set; }                 // Prefab for split money-making laser beams

        public virtual void DieEventMustExecute(DieReason reason);  // Unconditional light & beam cleanup on removal
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow); // Updates light-level coverage on move
        public virtual void OnCreate(int theColumn, int theRow);    // Initializes Plantern illumination & buff hooks
        public float GetDamageAmplification();                      // Computes total carrier damage multiplier (light level + AdvBuff 20 Tycoon bonus)
        public virtual void OnAfterInitText();                      // Binds live tooltip/status text updater
        public string _OnAfterInitText_b__5_0();                    // Compiler-generated delegate formatting dynamic status text
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Three-Lane Coin Projectile Conversion (`OnTriggerEnter2D`, `FireBullet`, `SetBullet`):**
   * `GoldThreeTorch` overrides `TorchWood.OnTriggerEnter2D(Collider2D)` to intercept eligible straight-line projectiles (filtered through `TorchWood.CheckFire(Bullet)`) and passes them to `FireBullet(Bullet)`.
   * Each converted shot is split via `SetBullet(int theRow, BulletType theBulletType, float theDamage, float speed, BulletMoveWay theMoveWay, float offset)` into a 3-lane currency spread: **1 central Gold Coin** (`200%` of the source projectile's damage, continuing straight down the center lane) and **2 Silver Coins** (`100%` of the source projectile's damage each, shifting into the upper and lower adjacent lanes via `BulletMoveWay`).
   * Because `SetBullet` propagates scaled `theDamage` and `speed` directly from the incoming projectile carrier, `GoldThreeTorch` acts as a high-leverage force multiplier for high-damage straight-line shooters behind it.
2. **Tycoon Wealth Scaling (`AdvBuff 20` — *Tycoon*):**
   * Grants **`+1%` boosted projectile carrier damage per `1,000` Money** currently accumulated.
   * Shared by both `GoldThreeTorch` (applied when scaling converted coin damage inside `FireBullet` / `SetBullet`) and `ThreeGoldPlantern` (returned via `GetDamageAmplification()`), allowing coin-heavy Odyssey economies to scale damage continuously.
3. **Fire-Pea Coin Splash & Sub-Species Unlock (`AdvBuff 21` — *Good Fortune Streak*):**
   * Upgrades `GoldThreeTorch`'s converted coin bullets to deal **Fire-Pea-style AoE splash damage** on impact, eliminating its single-target weakness against dense waves.
   * Unlocks the **`GoldThreePlantern`** (`982`) sub-species (*Money-Making Three-peater Plantern*), obtained by fusing `Plantern (20)` into the line (`425` Sun, `300` HP, `50s` CD).
4. **Money-Making Three-peater Plantern Sub-Species (`ThreeGoldPlantern` / `PlantType.GoldThreePlantern`):**
   * **Separate Hierarchy & Swapped Class Name:** Unlike `GoldThreeTorch` (which inherits `TorchWood`), `PlantType.GoldThreePlantern` (`982`) does **not** share `GoldThreeTorch` and has **no `Il2Cpp.GoldThreePlantern` class** in `Assembly-CSharp.dll`. Its prefab runs **`Il2Cpp.ThreeGoldPlantern`** (`Plant` $\rightarrow$ `Plantern` $\rightarrow$ `ThreePlantern` $\rightarrow$ `ThreeGoldPlantern`).
   * **Illumination & Laser-Split Amplification (`laserPrefab`, `GetDamageAmplification`, `OnCreate`, `OnMove`, `DieEventMustExecute`):** Provides wide Plantern illumination managed across placement, relocation, and unconditional removal (`OnCreate` / `OnMove` / `DieEventMustExecute`), splits linked laser beams into three money-generating beams using `laserPrefab`, and exposes its combined illumination + `AdvBuff 20` (*Tycoon*) damage multiplier through `GetDamageAmplification()`.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Money-Making Three-peater Torchwood / Plantern Odyssey modifiers
bool hasTycoon            = Lawnf.TravelAdvanced((AdvBuff)20);
bool hasGoodFortuneStreak = Lawnf.TravelAdvanced((AdvBuff)21);

// Distinguish primary Torchwood vs. Plantern sub-species
// Note: PlantType.GoldThreePlantern (982) maps to Il2Cpp.ThreeGoldPlantern (swapped name)
if (plant.thePlantType == PlantType.GoldThreeTorch)
{
    var goldTorch = plant.TryCast<GoldThreeTorch>();
    // Hook FireBullet / SetBullet to adjust coin split count, damage multipliers, or splash flags
}
else if (plant.thePlantType == PlantType.GoldThreePlantern)
{
    var goldPlantern = plant.TryCast<ThreeGoldPlantern>();
    float amp = goldPlantern != null ? goldPlantern.GetDamageAmplification() : 1f;
}
```

* **Key Harmony Hook Targets:** `GoldThreeTorch.OnTriggerEnter2D`, `GoldThreeTorch.FireBullet`, `GoldThreeTorch.SetBullet`, `ThreeGoldPlantern.GetDamageAmplification`, `ThreeGoldPlantern.OnCreate`, `ThreeGoldPlantern.DieEventMustExecute`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
