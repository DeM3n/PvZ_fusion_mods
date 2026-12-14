# Entity Anatomy: `UltimateSpring` (Napalm-shroom / Vulcan-shroom)

* **Plant Index (`TravelUnlocks`):** `13`
* **PlantType Enum:** `PlantType.UltimateSpring = 940` | Sub-Species: `PlantType.UltimateCornFume = 991` | Code Base Tier: `PlantType.MelonFume = 1196`
* **Travel Mode Modifiers:** Weak `UltiBuff` = `26` *(Calm and Collected / `气定神闲`)* | Strong `UltiBuff` = `27` *(Zombie Tried to Swim in Lava / `僵尸试图在火海中游泳`)*
* **Evolution Recipe:** `FireMelon` (Summer Melon / `火瓜`, `PlantType.FireMelon = 1149`, fused from Melon-pult + Jalapeño) + `HelmetFume` (Football-shroom / `橄榄大喷菇`, `PlantType.HelmetFume = 1160`, fused from Fume-shroom + Magnet-shroom + Bucket + Rugby Helmet) *(CN: `究极火神弹弹菇`; inherits C# charging logic from `MelonFume` [Spring Melon / `西瓜弹弹菇`] even though `MelonFume` is not a direct recipe ingredient)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `Thrower` $\rightarrow$ `Melonpult` $\rightarrow$ `MelonFume` $\rightarrow$ `UltimateSpring`
* **Sub-Species & Related Classes:** `UltimateCornFume` (`PlantType.UltimateCornFume = 991`; EN: *Lava-shroom* / CN: `究极火神黏黏菇`, toggleable via `UltimateSpring` + `Cornpult` [Kernel-pult] and back via `Melonpult`) inherits `Plant` $\rightarrow$ `CornFume` $\rightarrow$ `UltimateCornFume`, shares Modifiers `26` and `27` via `MixData.BaseOfUltimatePlants`, and commands nearby `UltimateSpring` units via `WantSpringShoot(...)`; projectiles are implemented by `Bullet_springMelon` (`BulletType.Bullet_springMelon = 111`) and `Bullet_springMelon_obsidian` (`BulletType.Bullet_springMelon_obsidian = 222`); `Ulti_spring` (`Il2Cpp.Ulti_spring : Plant`) is an empty legacy/unused stub class with no `PlantType` entry; `Il2CppGameLevel.RogueShooting.UltimateSpring : BaseConfig` holds its Rogue Shooting / Evolution config.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Spring Melon / 西瓜弹弹菇, PlantType.MelonFume = 1196) providing idle charge-timer scaling
    public class MelonFume : Melonpult
    {
        public float timer { get; set; }                // Accumulated idle charge duration (seconds)

        public virtual void Awake();
        public virtual BulletType GetBulletType();
        public virtual void AttributeEvent();
        public virtual void OnUpdate();
        public virtual void TimerUpdate();              // Advances idle charge timer while not firing
        public virtual void PlantShootUpdate();         // Evaluates firing cadence & range checks
        public virtual void UniqueEffect(Bullet bullet); // Applies charge multiplier & special traits to spawned melon
        public virtual bool CheckRange(Zombie zombie);  // Validates whether a target zombie is within attack range (~4 tiles)
        public virtual void OnAfterInitText();          // Binds dynamic charge-status text readout
        public int GetBulletDamage();                   // Computes charge-scaled projectile damage from timer
        public string _OnAfterInitText_b__9_0();        // Delegate backing OnAfterInitText() HUD readout
    }

    // Ultimate tier (Napalm-shroom / Vulcan-shroom / 究极火神弹弹菇, PlantType.UltimateSpring = 940)
    public class UltimateSpring : MelonFume
    {
        public virtual BulletType GetBulletType();      // Selects Bullet_springMelon (111) or Bullet_springMelon_obsidian (222)
        public virtual void UniqueEffect(Bullet bullet); // Configures charged napalm payload, armor-piercing & manual bonus
        public virtual void TimerUpdate();              // Drives Ultimate charge accumulation (scaled by UltiBuff.26)
        public virtual void SetTargetByMouse(Mouse mouse); // Captures clicked board coordinates for manual launch
        public void ShootByMouse(Vector2 pos);          // Launches a napalm melon toward arbitrary full-board coordinates
        public virtual bool OnClicked(Mouse mouse);     // Enters Cob Cannon-style manual crosshair targeting on click
        public void AnimShootByMouse();                 // Animation callback executing manual shot launch
    }

    // Projectile base tier (Summer Melon projectile, BulletType.Bullet_fireMelon = 86)
    public class Bullet_fireMelon : Bullet_melon
    {
        public virtual void HitLand();
        public virtual void HitZombie(Zombie zombie);
    }

    // Primary Napalm / Vulcan Spring Melon projectile (火神弹弹西瓜子弹, BulletType.Bullet_springMelon = 111)
    public class Bullet_springMelon : Bullet_fireMelon
    {
        public virtual void HitLand();                  // Ground impact splash & fire-sea trigger
        public virtual void HitZombie(Zombie zombie);   // Armor-piercing direct hit, Enflamed status, & fire-sea spawn
        public void ExtraDamage(Zombie originalZombie); // Splits into secondary homing napalm melons & applies splash damage
        public virtual void RotateUpdate();             // Per-frame projectile spin/arc rotation update
    }

    // Obsidian Spring Melon variant projectile (黑曜石弹弹西瓜子弹, BulletType.Bullet_springMelon_obsidian = 222)
    public class Bullet_springMelon_obsidian : Bullet_springMelon
    {
        public virtual void HitLand();                  // Enhanced obsidian/elemental-reaction ground detonation & splash
    }

    // Sub-species base tier (Kernel-Fume / 黏黏菇, PlantType.CornFume = 1346)
    public class CornFume : Plant
    {
        public virtual bool OnClicked(Mouse mouse);
        public virtual void AnimShoot();
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
        public virtual List<Zombie> GetZombies();
    }

    // Sub-species variant (Napalm-shroom + Kernel-pult = Lava-shroom / 究极火神黏黏菇, PlantType.UltimateCornFume = 991)
    public class UltimateCornFume : CornFume
    {
        public int count { get; set; }                  // Stored charge / heat counter accumulated from nearby fire plants
        public CancellationTokenSource cancellationTokenSource { get; set; } // Cancels async volley coordination on teardown

        public virtual void Awake();
        public virtual void AttributeEvent();           // Periodic passive charge/heat accumulation tick
        public virtual bool OnClicked(Mouse mouse);     // Triggers manual Lava Butter launch & 3x3 Napalm-shroom alpha strike
        public virtual void AnimShoot();                // Animation callback firing Lava Butter & dispatching WantSpringShoot()
        public void WantSpringShoot(List<Zombie> zombies, CancellationTokenSource cancel); // Commands nearby UltimateSpring units to fire
        public virtual List<Zombie> GetZombies();       // Selects highest-HP target zombies across same and adjacent lanes
        public virtual void OnAfterInitText();          // Binds charge/heat status readout
        public string _OnAfterInitText_b__8_0();        // Delegate backing OnAfterInitText() readout
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Idle Charge Accumulation & Burst Damage Scaling (`MelonFume.timer`, `TimerUpdate`, `CheckRange`, `GetBulletDamage`):**
   * `UltimateSpring` inherits `MelonFume`'s core idle-charging state machine (`timer`, `OnUpdate()`, `PlantShootUpdate()`, `CheckRange(Zombie)`, `GetBulletDamage()`, and `OnAfterInitText()`).
   * After firing, Napalm-shroom enters a brief rest period (~1.5s) before charging up whenever no zombie is within its autonomous ~4-tile lane range. As `timer` climbs (up to **30 seconds** by default), the next shot's damage multiplies linearly according to:
     $$\text{Damage Multiplier} = 1 + 0.5 \times t$$
   * Attack-speed buffs accelerate both autonomous firing cadence and charge build-up, while `OnAfterInitText()` displays live charge progress on the unit.
2. **Full-Board Manual Crosshair Targeting (`OnClicked`, `SetTargetByMouse`, `ShootByMouse`, `AnimShootByMouse`):**
   * Clicking an `UltimateSpring` enters Cob Cannon-style manual aiming via `OnClicked(Mouse)` and `SetTargetByMouse(Mouse)`.
   * Confirming a tile triggers `ShootByMouse(Vector2 pos)` $\rightarrow$ `AnimShootByMouse()`, launching the charged napalm melon to **any coordinate on the lawn** regardless of the 4-tile autonomous range.
   * Manually aimed launches resolve lane hit detection using the targeted row and receive a **2× damage multiplier** on top of the accumulated charge multiplier, turning Napalm-shroom into a precision boss-burst artillery piece.
3. **Armor-Piercing Splitting Napalm & Obsidian Projectiles (`GetBulletType`, `UniqueEffect`, `Bullet_springMelon`, `Bullet_springMelon_obsidian`):**
   * `GetBulletType()` selects `BulletType.Bullet_springMelon` (`111`, `Bullet_springMelon : Bullet_fireMelon`) under normal conditions, and switches to `BulletType.Bullet_springMelon_obsidian` (`222`, `Bullet_springMelon_obsidian : Bullet_springMelon`) during Obsidian / **Elemental Reaction** (`元素反应`) synergies.
   * **`Bullet_springMelon`:** Inherits from `Bullet_fireMelon` and adds `RotateUpdate()` plus `ExtraDamage(Zombie originalZombie)`. Direct hits (`HitZombie(Zombie)`) **completely ignore all zombie armor**, inflict the **Enflamed** (`红温`) debuff, and summon a scorching **Sea of Fire** (inferno zone) on the tile for **2.5 seconds** (dealing rapid tick damage, ~10% of main hit damage per 0.02s). Simultaneously, `ExtraDamage(Zombie)` splits the impact into **2 secondary homing napalm melons** that strike nearby zombies with splash damage.
   * **`Bullet_springMelon_obsidian`:** Subclasses `Bullet_springMelon` and overrides `HitLand()` to deliver enhanced Obsidian ground-detonation splash effects when triggered by Elemental Reaction or high-tier obsidian synergies.
4. **Travel Mode Modifiers (`UltiBuff.26`, `UltiBuff.27`):**
   * **Weak Modifier (`UltiBuff.26` — *Calm and Collected* / `气定神闲`):** Triples (**3×**) Napalm-shroom's charge gain rate and maximum charge capacity—raising the damage scaling formula from $(1 + 0.5t)$ (30s cap) to **$(1 + 1.5t)$** (up to **90 seconds** max charge, drastically raising peak single-shot burst). Shared with sub-species `UltimateCornFume`, tripling (**3×**) its charge and heat capacity cap. *(Historical note: in earlier versions prior to v2.6, this modifier slot was `高瞻远瞩`, extending autonomous attack range to the full lane.)*
   * **Strong Modifier (`UltiBuff.27` — *Zombie Tried to Swim in Lava* / `僵尸试图在火海中游泳`):** Doubles (**2×**) the duration of the Sea of Fire / inferno zone spawned by the main napalm projectile from **2.5 seconds $\rightarrow$ 5 seconds**. Shared with sub-species `UltimateCornFume`, tripling (**3×**) its projectile and flame damage.
5. **Commander Sub-Species (`UltimateCornFume` — *Lava-shroom* / `究极火神黏黏菇`) & Legacy Stub (`Ulti_spring`):**
   * **`UltimateCornFume` (`PlantType.UltimateCornFume = 991`):** Created by fusing `UltimateSpring` + `Cornpult` (Kernel-pult) and freely toggleable back to `UltimateSpring` by fusing with `Melonpult`. Unlike `UltimateSpring`, it inherits from `CornFume : Plant` rather than `MelonFume`, and shares `UltiBuff.26` and `UltiBuff.27` via `MixData.BaseOfUltimatePlants`.
   * Rather than acting as a solo lobber, `UltimateCornFume` passively builds `count` (charge/heat) from nearby fire plants in `AttributeEvent()`. When clicked (`OnClicked(Mouse)` $\rightarrow$ `AnimShoot()`), it lobs **Lava Butter** (immobilizing butter + fiery Jalapeño burst) at priority zombies picked by `GetZombies()` and invokes `WantSpringShoot(List<Zombie> zombies, CancellationTokenSource cancel)` to command **all `UltimateSpring` instances in a 3×3 area** to fire coordinated alpha-strike volleys at the highest-HP zombies in its lane and adjacent lanes.
   * **`Ulti_spring` (`Il2Cpp.Ulti_spring : Plant`):** Empty legacy/unused stub class with no fields, methods, or `PlantType` enum entry—ignore it when targeting Napalm-shroom at runtime.
6. **Harmony Modding Hook Targets:**
   * **Charge Rate & Cap Manipulation:** Prefix/Postfix `UltimateSpring.TimerUpdate()` or modify `MelonFume.timer` directly (or patch `MelonFume.GetBulletDamage()`) to tune idle charge speed, bypass the 30s/90s cap, or prevent charge reset after firing.
   * **Automated Full-Board Strikes:** Call `UltimateSpring.ShootByMouse(Vector2 pos)` directly or patch `UltimateSpring.OnClicked(Mouse)` / `SetTargetByMouse(Mouse)` to automate precision 2× manual targeting without player clicks.
   * **Projectile Splitting & Inferno Zones:** Patch `UltimateSpring.GetBulletType()` / `UniqueEffect(Bullet)` to force `BulletType.Bullet_springMelon_obsidian` (`222`) on every shot, or patch `Bullet_springMelon.HitZombie(Zombie)`, `HitLand()`, and `ExtraDamage(Zombie)` to adjust split counts, armor-piercing damage, or Sea of Fire duration.
   * **Sub-Species & Commander Coverage:** Because `UltimateCornFume` inherits from `CornFume` rather than `UltimateSpring`, mods targeting the Napalm-shroom family should check both `PlantType.UltimateSpring` (`940`) and `PlantType.UltimateCornFume` (`991`); patch `UltimateCornFume.WantSpringShoot(...)` or `AttributeEvent()` to customize alpha-strike coordination.
   * **Modifier State Checks:** Query `Lawnf.TravelUltimate((UltiBuff)26)` (*Calm and Collected* / 3× charge scaling & cap) and `Lawnf.TravelUltimate((UltiBuff)27)` (*Zombie Tried to Swim in Lava* / 5s Sea of Fire).

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
