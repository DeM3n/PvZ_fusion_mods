# Entity Anatomy: `UltimateKelp` (Krakerbillion / Kelptain Goldbeard)

* **Plant Index (`TravelUnlocks`):** `14` (`TravelUnlocks.UltimateKelp = 14`)
* **PlantType Enum:** `PlantType.UltimateKelp = 941` | Base Tier: `PlantType.SuperKelp = 1066` | Sub-Species: `PlantType.UltimatePresentKelp = 5003`
* **Travel Mode Modifiers:** Weak `UltiBuff` = `28` *(Sea Richness / `厚积薄发`)* | Strong `UltiBuff` = `29` *(Ody-Discount / `打折券`; v3.9 rework: Surprise in the Box / `匣中惊喜`)*
* **Evolution Recipe:** `SuperKelp` (Stygian Kelp / Krakerberus / `超级水草`, fused from `Tanglekelp` + `ThreePeater` + `Squash`) + `TwinMarigold` (Twin Marigold / `双子金盏花`, fused from 2× `Marigold`) *(CN: `究极贪欲水草`; EN: **Krakerbillion** / **Kelptain Goldbeard**)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `Tanglekelp` $\rightarrow$ `SquashKelp` $\rightarrow$ `SuperKelp` $\rightarrow$ `UltimateKelp`
* **Sub-Species & Related Classes:**
  * `UltimatePresentKelp` (`PlantType.UltimatePresentKelp = 5003`; CN: `究极贪欲盒草` / EN: **Krakerbiller**, fused via `UltimateKelp` + `PresentZombie` / Zombie-box / `僵尸盲盒`) is a **land-tile sub-species** that inherits `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `ThreePeater` $\rightarrow$ `UltimatePresentKelp` rather than `SuperKelp`, while sharing Modifiers `28` and `29` via `MixData.BaseOfUltimatePlants`.
  * `Bullet_goldSquashKelp` (`BulletType.Bullet_goldSquashKelp = 115`, inheriting `Bullet` $\rightarrow$ `Bullet_squash` $\rightarrow$ `Bullet_squashKelp` $\rightarrow$ `Bullet_goldSquashKelp`) implements the bouncing golden kelp-squash projectiles fired by both `UltimateKelp` and `UltimatePresentKelp`.
  * `KelpEffect` (`EffectType.Kelp = 7`, inheriting `BaseEffect` $\rightarrow$ `ZombieEffect` $\rightarrow$ `KelpEffect`) implements the Tangled (`水草值`) soft-control status effect applied on kelp hits (`Zombie.SetKelped`).

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Root aquatic grabber providing underwater drag state & target detection
    public class Tanglekelp : Plant
    {
        public Vector2 range { get; set; }
        public Transform grab { get; set; }
        public Transform main { get; set; }
        public SortingGroup grabSort { get; set; }

        public virtual void Awake();
        public virtual void Crashed(int level, int soundID, Zombie zombie);
        public virtual void FixedUpdate();
        public virtual void GrabUpdate();
        public virtual void Grab();
        public virtual void GrabPrepare();
        public virtual void DieEventMustExecute(DieReason reason);
        public virtual IEnumerator Moving();
        public virtual void SetWaterSplat(Vector2 position, Vector2 scale);
    }

    // Intermediate squash-kelp fusion adding leap-smash grab animation
    public class SquashKelp : Tanglekelp
    {
        public virtual void GrabPrepare();
        public void AnimSquash();
        public virtual IEnumerator Moving();
    }

    // Immediate base tier (Stygian Kelp / 超级水草, PlantType.SuperKelp = 1066)
    public class SuperKelp : SquashKelp
    {
        public virtual void Update();           // Drives three-lane ranged firing cadence
        public virtual void AnimShoot();        // Fires 3 bouncing Bullet_squashKelp projectiles across adjacent lanes
        public virtual GameObject SearchZombie(); // Scans current & adjacent rows for valid targets
    }

    // Ultimate tier (Krakerbillion / Kelptain Goldbeard / 究极贪欲水草, PlantType.UltimateKelp = 941)
    public class UltimateKelp : SuperKelp
    {
        public virtual void Start();            // Initializes UltimateKelp state and dynamic text hooks
        public virtual void GrabUpdate();       // Overrides Tanglekelp drag loop for repeatable (infinite) aquatic grabs
        public virtual void AnimShoot();        // Fires 3 bouncing golden Bullet_goldSquashKelp projectiles
        public virtual IEnumerator Moving();    // Coroutine driving drag/leap-smash movement without self-destruction
        public virtual void OnAfterInitText();  // Binds dynamic floating status text after Plant.InitText()
        public string _OnAfterInitText_b__4_0(); // Compiler-generated text provider lambda for live status display
    }

    // Sub-species land variant (Krakerbiller / 究极贪欲盒草, PlantType.UltimatePresentKelp = 5003)
    public class UltimatePresentKelp : ThreePeater
    {
        public virtual void Start();            // Initializes land-variant state & zombie-death event hooks
        public virtual void OnFixedUpdate();    // Periodic timer (~5s) spawning gilded Gold Box zombies (ZombieType.DollGold)
        public virtual BulletType GetBulletType(); // Returns BulletType.Bullet_goldSquashKelp (115)
        public virtual Bullet Shoot1();         // Launches 3-lane bouncing golden kelp-squash volley
        public void OnZombieDeath(Zombie zombie); // Tracks gilded/bounty zombie deaths for bonus Odyssey points
        public virtual void OnAfterInitText();  // Binds dynamic floating status text after Plant.InitText()
        public string _OnAfterInitText_b__5_0(); // Compiler-generated text provider lambda for live status display
    }

    // Bouncing kelp-squash projectile fired by SuperKelp (BulletType.Bullet_squashKelp = 32)
    public class Bullet_squashKelp : Bullet_squash
    {
        public virtual void HitZombie(Zombie zombie);
        public virtual void HitLand();
        public virtual void AttackZombie();
    }

    // Golden kelp-squash projectile fired by UltimateKelp & UltimatePresentKelp (BulletType.Bullet_goldSquashKelp = 115)
    public class Bullet_goldSquashKelp : Bullet_squashKelp
    {
        public virtual void AttackZombie();     // Applies Gilded state (Zombie.SetGold) + Tangle points & 1x1 bounce AoE
    }

    // Tangled soft-control status effect applied by kelp attacks (EffectType.Kelp = 7)
    public class KelpEffect : ZombieEffect
    {
        public float duration { get; set; }
        public GameObject kelp { get; set; }
        public bool SoftControl { get; }
        public EffectType EffectType { get; }

        public virtual void OnStart();
        public virtual void OnUpdate();
        public virtual void OnRemove();
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Infinite Aquatic Dragging & Repeatable Grab Loop (`GrabUpdate`, `Moving`):**
   * Standard `Tanglekelp` and `SuperKelp` consume themselves (or have a hard grab limit) after dragging an approaching zombie underwater. `UltimateKelp` overrides both `GrabUpdate()` and the `Moving()` coroutine so it can **repeatedly drag an unlimited number of encroaching zombies underwater** (rate-limited by grab cooldown, e.g., up to once per second) without sacrificing itself, while preserving `SquashKelp`'s squash-leap visual behavior and aquatic placement.
2. **Three-Lane Golden Kelp Squash Projectiles, Gilded Debuff & Tangle Points (`AnimShoot`, `Bullet_goldSquashKelp`, `KelpEffect`):**
   * Inheriting `SuperKelp`'s three-lane `Update()` / `SearchZombie()` targeting, `UltimateKelp.AnimShoot()` fires **3 bouncing `Bullet_goldSquashKelp` projectiles** (`BulletType.Bullet_goldSquashKelp = 115`)—one down its own lane and one each into the immediately adjacent upper and lower lanes (40 base damage × 3 per volley; base firing interval adjusted from 3s to 5s in v3.9).
   * Each `Bullet_goldSquashKelp` bounces forward along the lane (every ~1.66 tiles after initial impact), dealing 1×1 AoE squash damage via `AttackZombie()` while applying two status systems:
     * **Gilded / Golden Fountain (`Zombie.isGold` / `Zombie.SetGold()`):** Turns hit zombies golden. When a gilded zombie dies, it yields **3× bonus Odyssey points / coins** (tracked against the per-round cap via `Board.currentRoundPoint` / `Board.GetPoint(...)`, up to `2,000` extra points per round by default). Gilded zombies killed in water lanes can also spawn greedy kelp seedlings (`贪欲水草苗`) when an `UltimateKelp` is present.
     * **Tangle System (`KelpEffect` / `EffectType.Kelp = 7` / `Zombie.SetKelped`):** Increments `Zombie.kelpTimes` (Tangle Points / `水草值`) and slows targets (`Zombie.kelpSpeed`). Each application inflicts bonus Max-HP percentage damage scaling with accumulated Tangle Points (`6–10`: 1%, `11–15`: 3%, `16–29`: 5%, `30+`: 100% Max-HP execute).
3. **Live Floating Status Text (`Start`, `OnAfterInitText`, `_OnAfterInitText_b__4_0`):**
   * Both `UltimateKelp` and `UltimatePresentKelp` override `Plant.OnAfterInitText()` to bind a compiler-generated `Func<string>` delegate (`_OnAfterInitText_b__4_0()` / `_OnAfterInitText_b__5_0()`) polled by `Plant.UpdateText()`, rendering live in-world telemetry (such as current point-scaled speed/bonus metrics or round points farmed).
4. **Travel Mode Modifiers (`UltiBuff.28` & `UltiBuff.29`):**
   * **Weak Modifier (`UltiBuff.28` — *Sea Richness* / `厚积薄发`):**
     * **Current / Reworked behavior (`UltiBuffs.028-2`):** Scales attack/action speed from accumulated Odyssey points—every **1,000 points** increases the speed of both `UltimateKelp` (`究极贪欲水草`) and `UltimatePresentKelp` (`究极贪欲盒草`) by **`+1%`** (scaling doubled in v3.9 alongside the base interval shift from 3s to 5s).
     * **Legacy / v2.4 behavior (`UltiBuffs.028-1`):** Every 1,000 points/coins increased plant base attack damage by `+5%` (capped at `+300%`–`+400%`).
   * **Strong Modifier (`UltiBuff.29` — *Ody-Discount* / `打折券` $\rightarrow$ v3.9 *Surprise in the Box* / `匣中惊喜`):**
     * **Classic / Economy behavior (`UltiBuffs.029-1` — *Ody-Discount* / `打折券`):** Reduces Odyssey shop modifier prices by **30%** (computed in `TravelStore.SetCost` / `GetBaseCost` as `0.7 × basePrice + 1`).
     * **v3.9 Rework (`UltiBuffs.029-2` — *Surprise in the Box* / `匣中惊喜`):** Grants a chance to drop `UltimateKelp` seed packets when planting Surprise-boxes or Imitaters and `UltimatePresentKelp` seed packets when planting Zombie-boxes (`PresentZombie`), while **doubling** bonus points gained from defeating bounty/gilded zombies and **doubling** the per-round golden zombie point cap.
5. **Land Sub-Species Variant (`UltimatePresentKelp` — *Krakerbiller* / `究极贪欲盒草`):**
   * Introduced in v3.9 as `PlantType.UltimatePresentKelp = 5003` (recipe: `UltimateKelp` + `PresentZombie` / Zombie-box / `僵尸盲盒`), **Krakerbiller** adapts the Krakerbillion kit onto **land tiles** by inheriting from `ThreePeater` instead of `SuperKelp` / `Tanglekelp` (trading away underwater dragging while keeping low-profile land placement).
   * Overrides `GetBulletType()` and `Shoot1()` to fire the same 3-lane bouncing `Bullet_goldSquashKelp` projectiles (`BulletType.Bullet_goldSquashKelp = 115`).
   * Overrides `OnFixedUpdate()` to periodically (every **5 seconds**) spawn a **non-hypnotized, gilded Gold Box Zombie** (`ZombieType.DollGold = 22`) behind/near itself, creating a high-risk, high-reward economy loop tracked via `OnZombieDeath(Zombie zombie)` to farm extra Odyssey points from slain gilded spawns.
   * Linked to `UltimateKelp` via `MixData.BaseOfUltimatePlants`, sharing both `UltiBuff.28` and `UltiBuff.29`.
6. **Harmony Modding Hook Tips:**
   * **Grab Cooldown & Target Filtering:** Prefix/Postfix `UltimateKelp.GrabUpdate()` or `UltimateKelp.Moving()` to adjust aquatic grab cadence, extend grab reach (`Tanglekelp.range`), or filter boss/vehicle drag eligibility.
   * **Golden Projectile & Bounty Economy:** Patch `Bullet_goldSquashKelp.AttackZombie()` to customize gilded application (`Zombie.SetGold()`), bounce AoE damage, or Tangle Point increments (`Zombie.SetKelped(time, land)`), and inspect `Board.thePoints` / `Board.currentRoundPoint` / `Board.GetPoint(...)` to uncap or rescale per-round point farming.
   * **Shop Discount & Modifier Checks:** Query `Lawnf.TravelUltimate((UltiBuff)28)` (Sea Richness) and `Lawnf.TravelUltimate((UltiBuff)29)` (Ody-Discount / Surprise in the Box), or patch `TravelStore.SetCost(TravelStoreWindow)` / `TravelStore.GetBaseCost(Object)` to tune the 30% discount formula.
   * **Sub-Species Inheritance Caution:** Because `UltimatePresentKelp` (`5003`) inherits from **`ThreePeater`** rather than `UltimateKelp` / `SuperKelp`, a `plant.TryCast<UltimateKelp>()` check will return `null` for Krakerbiller! Mods targeting the full UltimateKelp family must explicitly check both `PlantType.UltimateKelp` (`941`) and `PlantType.UltimatePresentKelp` (`5003`), and hook `UltimatePresentKelp.OnFixedUpdate()` / `OnZombieDeath(Zombie)` separately if tuning its `DollGold` summon cadence or death-bounty payouts.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
