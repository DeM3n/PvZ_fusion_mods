# Entity Anatomy: `UltimateSunflower` (Princess Solarnova)

* **Plant Index (`TravelUnlocks`):** `19` (`TravelUnlocks.UltimateSunflower = 19`)
* **PlantType Enum:** `PlantType.UltimateSunflower = 954`
* **Travel Mode Modifiers:** Weak `UltiBuff` = `38` (*Chain Reaction* / `连锁反应`) | Strong `UltiBuff` = `39` (*Large Capacity* / `大容量`)
* **Evolution Recipe:** `TorchSunflower` (*Torchflower* / `火炬向日葵`, `PlantType = 1304`, fused from Sunflower + Torchwood) + `GoldSunflower` (*Gold Sunflower* / `金向日葵`, `PlantType = 1188`, upgraded from Silver Sunflower via Golden Bean) *(CN: 究极向日葵)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `Producer` $\rightarrow$ `UltimateSunflower`
* **Sub-Species & Related Classes:**
  * `UltimateSunflower` has **no direct C# subclasses** and no standard `MixData.BaseOfUltimatePlants` sub-species sharing Modifiers `38` and `39` in `Assembly-CSharp.dll`.
  * **Supporting Projectile:** `Bullet_ultimateSun` (`BulletType.Bullet_ultimateSun = 165`, inheriting `Bullet` $\rightarrow$ `Bullet_pierce` $\rightarrow$ `Bullet_ultimateSun`) implements Princess Solarnova's Crimson Sun (`赤阳`) piercing-explosive shot and `UltiBuff.38` chain-detonation blast.
  * **Related Special/Unleashed Variant (Separate Plant):** `SolarSunflower` (`PlantType.SolarSunflower = 304`, EN: *Enlightened Solarnova*) sits in the `300–311` special/unleashed `PlantType` block and inherits directly from `Producer` (not `UltimateSunflower`); it functions as an unleashed full-lawn 3×3 solar-bomb producer rather than a standard `UltimateSunflower` sub-species.
  * **Distinct Sun-Themed Ultimates (NOT Sub-Species of `UltimateSunflower`):**
    * `UltimateSunNut` (`PlantType.UltimateSunNut = 963`, CN: `究极阳光帝果` / EN: *SP Twin Solar-nut*) inherits `WallNut` $\rightarrow$ `SuperSunNut` $\rightarrow$ `UltimateSunNut` and uses `SuperSunNut`'s dedicated Weak-Ultimate modifiers (*Scratch* / `无关痛痒` and *Rejuvenation* / `妙手回春`), not `UltiBuff.38`/`39`.
    * `UltimateSunMagnet` (`PlantType.UltimateSunMagnet = 974`, EN: *Dyson Magnet* / CN: `究极阳光磁力菇`) inherits `Producer` $\rightarrow$ `SunMagnetShroom` $\rightarrow$ `UltimateSunMagnet`, serving as a magnetic-solar support unit that spawns metal resources and heals mechanical plants (`SunRepair()`).
    * `UltimateSunGatlingPuff` (`PlantType.UltimateSunGatlingPuff = 988`, EN: *Gatling Solaricle-shroom* / CN: `阳光机枪小喷菇`) inherits `Shooter` $\rightarrow$ `UltimateSnowGatlingPuff` $\rightarrow$ `UltimateSunGatlingPuff` (fused from Gatling Icicle-shroom + Sunflower) and inherits `UltimateSnowGatlingPuff`'s Odyssey buffs (`CheckBuff()`), not `UltimateSunflower`'s.
    * `Ulti_sunNut` and `Ulti_solarPot` exist in `Assembly-CSharp.dll` only as empty stub subclasses of `Plant` (no declared properties or methods).

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier providing periodic sun-production timers and brightness coroutines
    public class Producer : Plant
    {
        public virtual void Update();
        public virtual void ProducerUpdate();
        public virtual IEnumerator SunBright();
        public virtual void ProduceSun();
        public virtual void ProduceSunWithNoSound();
    }

    // Ultimate tier: Princess Solarnova / 究极向日葵 (PlantType.UltimateSunflower = 954)
    public class UltimateSunflower : Producer
    {
        public GameObject blink { get; set; }     // Closed-eye visual overlay toggled when switching active/storing states

        public virtual bool SuperSkill();         // Golden Bean / toggle trigger switching between Eyes Open (firing) and Eyes Closed (storing)
        public virtual void ProduceSun();         // Produces 50 Sun every 3s and melts friendly straight-line bullets within ~1.5 tiles
        public void SunAction(int value);         // Converts absorbed projectile damage into stored energy or overflow Sun (scaled by UltiBuff.39)
        public void Shoot(int damage);            // Launches Bullet_ultimateSun (165) dealing accumulated energy damage
        public virtual void OnAfterInitText();    // Initializes floating HUD text displaying current stored energy
        public string _OnAfterInitText_b__5_0();  // Dynamic text formatter callback for energy readout
    }

    // Crimson Sun ("赤阳") projectile fired by UltimateSunflower.Shoot(int damage) (BulletType = 165)
    public class Bullet_ultimateSun : Bullet_pierce
    {
        public Transform tail { get; set; }       // Visual flame/solar trail transform

        public virtual void SetPenetrationTime();
        public void Explode(Vector2 center, int damage, float range); // AoE solar blast & UltiBuff.38 nearby-bullet chain detonation
        public virtual void HitZombie(Zombie zombie);
        public virtual void HitLand();
        public virtual void Awake();
        public virtual void Update();
    }

    // Related unleashed/special variant: Enlightened Solarnova (PlantType.SolarSunflower = 304; separate Producer subclass)
    public class SolarSunflower : Producer
    {
        public virtual void Start();
        public void AnimLand();
        public virtual void ProduceSun();
        public bool CheckZombie(Zombie zombie);
        public bool TryGetZombie(ref Zombie zombie);
        public virtual bool SuperSkill();
        public void SuperShoot();                 // Full-lawn solar bomb barrage targeting valid zombies
        public int FireBullets();
        public bool _SuperShoot_b__6_0(Zombie z);
    }

    // Separate SP/Weak-Ultimate defensive line: SP Twin Solar-nut / 究极阳光帝果 (PlantType.UltimateSunNut = 963; NOT a sub-species)
    public class UltimateSunNut : SuperSunNut
    {
        public void GetEnergy(int value);
        public virtual void SummonAndRecover();
        public virtual void OnAfterInitText();
        public string _OnAfterInitText_b__2_0();
    }

    // Separate magnetic-solar support line: Dyson Magnet / 究极阳光磁力菇 (PlantType.UltimateSunMagnet = 974; NOT a sub-species)
    public class UltimateSunMagnet : SunMagnetShroom
    {
        public virtual void Update();
        public virtual void AttributeEvent();
        public virtual void AnimProduce();
        public IEnumerator SunRepair();           // Continuously repairs mechanical plants (e.g., Mecha-Nut)
        public bool _SunRepair_b__3_0(Plant a);
    }

    // Sub-species of UltimateSnowGatlingPuff (NOT UltimateSunflower): Gatling Solaricle-shroom (PlantType.UltimateSunGatlingPuff = 988)
    public class UltimateSunGatlingPuff : UltimateSnowGatlingPuff
    {
        public virtual BulletType GetBulletType();
        public virtual Bullet Shoot2();
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Rapid Sun Production & Friendly Bullet Smelting (`ProduceSun`, `SunAction`):**
   * `UltimateSunflower` overrides `Producer.ProduceSun()` to generate **50 Sun every 3 seconds** while inheriting `TorchSunflower`'s bullet-smelting mechanic over a **1.5-tile radius**.
   * On each production cycle, straight-flying friendly plant projectiles within range are incinerated and fed into `SunAction(int value)`:
     * **Energy Conversion:** While below the energy cap, each absorbed projectile adds energy equal to its damage (`1 damage = 1 energy`, displayed above the plant via `OnAfterInitText()` / `_OnAfterInitText_b__5_0()`).
     * **Base Energy Cap & Sun Overflow:** Default maximum stored energy is **`4 × attackDamage`** (`4 × 1,800 = 7,200` base). Once energy hits the cap, additional absorbed projectiles overflow directly into bonus Sun (`15` Sun per bullet; `5` Sun in older/closed-state revisions).
2. **Eyes-Open vs. Eyes-Closed State Toggle (`blink`, `SuperSkill`, `Shoot`):**
   * Invoking `SuperSkill()` (feeding a **Golden Bean** for `$3,000` coins, or toggling via Coffee Bean depending on build localization) switches Princess Solarnova between two operating modes, visually represented by activating/deactivating the `blink` `GameObject`:
     * **Eyes Closed / Blink (`合目`):** Suspends firing so Princess Solarnova purely accumulates sun and banks absorbed projectile energy up to her storage cap.
     * **Eyes Open (`睁眼`):** Whenever stored energy exceeds her base attack threshold (`attackDamage = 1,800`), she expends all accumulated energy and calls `Shoot(int damage)` to launch a single concentrated **Crimson Sun (`赤阳`)** projectile (`Bullet_ultimateSun`, `BulletType = 165`) carrying damage equal to the consumed energy.
3. **Crimson Sun Projectile (`Bullet_ultimateSun`):**
   * `Bullet_ultimateSun` extends `Bullet_pierce` with a trailing visual transform (`tail`), configurable pierce count (`SetPenetrationTime()`), and localized AoE detonation via `Explode(Vector2 center, int damage, float range)` on `HitZombie(Zombie)` / `HitLand()`.
4. **Odyssey Travel Mode Modifiers (`UltiBuff.38` & `UltiBuff.39`):**
   * **Weak Modifier (`UltiBuff.38` — *Chain Reaction* / `连锁反应`):** When Princess Solarnova's Crimson Sun (`Bullet_ultimateSun`) strikes a zombie, `Explode(...)` detonates all other nearby projectiles within a **1.11-tile (`150 px`) radius**, causing each detonated projectile to deal an extra **10% of `UltimateSunflower`'s `attackDamage`** as AoE splash damage around the impact zone.
   * **Strong Modifier (`UltiBuff.39` — *Large Capacity* / `大容量`):** Triples (**`3×`**) `UltimateSunflower`'s maximum stored energy capacity (from `4 × attackDamage` to `12 × attackDamage`, e.g., `7,200` $\rightarrow$ `21,600` base) **and** triples (**`3×`**) the bonus Sun output produced when absorbed bullets overflow past the energy cap.
5. **Related Solar Classes & Non-Sub-Species Distinction (`SolarSunflower`, `UltimateSunNut`, `UltimateSunMagnet`, `UltimateSunGatlingPuff`):**
   * **`SolarSunflower` (`304`, *Enlightened Solarnova*):** An unleashed/special Producer variant (`800` Sun cost, `300` HP, `50` Sun / `3s`, `1,800` damage, `3×3` full-lawn solar bombs via `SuperShoot()` / `FireBullets()`). It inherits `Producer` directly rather than `UltimateSunflower`.
   * **`UltimateSunNut` (`963`, *SP Twin Solar-nut* / `究极阳光帝果`):** SP upgrade of `SuperSunNut` (`905`) sharing `SuperSunNut`'s Weak-Ultimate modifiers (`无关痛痒` / `妙手回春`), not `UltiBuff.38`/`39`.
   * **`UltimateSunMagnet` (`974`, *Dyson Magnet* / `究极阳光磁力菇`):** High-tier `SunMagnetShroom` evolution featuring resource generation (`AnimProduce()`) and continuous mechanical-plant healing (`SunRepair()`).
   * **`UltimateSunGatlingPuff` (`988`, *Gatling Solaricle-shroom* / `阳光机枪小喷菇`):** Sub-species of `UltimateSnowGatlingPuff` (`987`), inheriting that shooter's Odyssey buffs via `CheckBuff()`.
6. **Harmony Modding Hook Tips:**
   * **Energy Storage & Overflow Scaling:** Patch `UltimateSunflower.SunAction(int value)` (Prefix/Postfix) to adjust the bullet-to-energy conversion ratio, modify the `4×`/`12×` energy cap, or boost overflow Sun generation without unlocking `UltiBuff.39`.
   * **Auto-Toggle & Zero-Cost State Switching:** Patch `UltimateSunflower.SuperSkill()` to toggle `blink` / firing mode for free or automatically swap from storing to firing when a Boss/Gargantuar enters the lane.
   * **Crimson Sun Firing & Chain-Reaction Tuning:** Patch `UltimateSunflower.Shoot(int damage)` to alter launch thresholds or fire multiple Crimson Sun orbs, and hook `Bullet_ultimateSun.Explode(Vector2 center, int damage, float range)` to tune the `1.11`-tile (`150 px`) *Chain Reaction* (`UltiBuff.38`) radius or `10%` per-bullet splash multiplier.
   * **Clean Archetype Filtering:** When scanning the board for `UltimateSunflower` (`UltiBuff.38`/`39`) targets, match `plant.thePlantType == PlantType.UltimateSunflower` (`954`) and cast via `plant.TryCast<UltimateSunflower>()`. Do **not** conflate `UltimateSunNut` (`963`), `UltimateSunMagnet` (`974`), `UltimateSunGatlingPuff` (`988`), or `SolarSunflower` (`304`) with `UltimateSunflower`—they belong to separate class hierarchies and modifier pools.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
