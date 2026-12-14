# Entity Anatomy: `UltimateCattail` (Prometheus Liontail)

* **Plant Index (`TravelUnlocks`):** `21` (`PlantType.UltimateCattail = 958`)
* **Travel Mode Modifiers:** Weak `UltiBuff` = `42` (*Scorching Beam* / `炙热射线`) | Strong `UltiBuff` = `43` (*True Samadhi Fire* / `三昧真火`)
* **Evolution Recipe:** `FireCattail` (Flame Cattail / `火焰猫尾草`, `PlantType = 1069`, fused from Cattail + Jalapeno) + `CherryJalapeno` (Bambomb / `樱桃辣椒`, `PlantType = 1179`, fused from Cherry Bomb + Jalapeno) *(CN: `究极爆焱猫尾草`)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `CattailGirl` $\rightarrow$ `CattailPlant` $\rightarrow$ `UltimateCattail`
* **Sub-Species & Related Classes:** `UltimateFireSeaShroom` (`PlantType.UltimateFireSeaShroom = 996`; EN: *Prometheus Sea-shroom* / CN: `究极爆焱海蘑菇`) inherits `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `UltimateFireSeaShroom`, shares the `ChargeByFire(int)` fire-charging hook, and shares Modifiers `42` and `43` via `MixData.BaseOfUltimatePlants`. `Bullet_ultimateCattail` (`BulletType.Bullet_ultimateCattail = 180`) implements Prometheus Liontail's homing explosive fireball projectile. *(Note: Other Cattail classes—`CattailLour` [`926`, Magic Cattail], `HypnoCattailGirl` [`993`, Mesmer Cattail], `IceCattail` [`1068`], and `SniperCattail` [`1478`]—are separate Cattail lines that do **not** share Modifiers `42` or `43`. Likewise, `UltimateSeaShroom` [`PlantType = 960`, `TravelUnlocks = 22`] is an independent Ultimate plant archetype with its own Modifiers `44` & `45`, distinct from `UltimateFireSeaShroom` [`996`].)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Base Cattail targeting tier (provides full-screen anti-air target acquisition)
    public class CattailGirl : Shooter
    {
        public virtual Bullet Shoot1();
        public virtual Bullet Shoot2();
        public virtual GameObject SearchZombie();
        public virtual bool SearchUniqueZombie(Zombie zombie);
        public virtual void DieEventMustExecute(DieReason reason);
    }

    // Immediate base tier (Cattail / 香蒲, PlantType = 1067)
    public class CattailPlant : CattailGirl
    {
        public virtual Bullet Shoot1();
    }

    // Fusion material 1 (Flame Cattail / 火焰猫尾草, PlantType = 1069)
    public class FireCattail : CattailPlant
    {
        public virtual Bullet Shoot1();
    }

    // Ultimate tier (Prometheus Liontail / 究极爆焱猫尾草, PlantType = 958)
    public class UltimateCattail : CattailPlant
    {
        public Transform laserFrom { get; set; }     // Anchor transform where the ±15° sweeping Heatbeam originates

        public virtual void AttributeEvent();        // Periodic tick managing laser sweep / Heatbeam damage & state
        public virtual void ChargeByFire(int value); // Adds fire-energy charge & heals on Cherry Bomb / Jalapeno events
        public void AnimLaserUp();                   // Animation event initiating the piercing Heatbeam burst
        public void AnimLaserOver();                 // Animation event ending the Heatbeam and returning to normal fire
        public virtual Bullet Shoot1();              // Fires dual homing explosive fireballs (Bullet_ultimateCattail)
        public virtual void OnAfterInitText();       // Initializes live in-world energy stack counter readout
        public string _OnAfterInitText_b__6_0();     // Delegate formatting the live energy counter text
    }

    // Homing explosive fireball projectile fired by UltimateCattail (BulletType = 180)
    public class Bullet_ultimateCattail : Bullet
    {
        public Transform tail { get; set; }          // Trailing flame/visual tail transform updated during flight

        public virtual void Awake();
        public virtual void Update();
        public virtual void HitZombie(Zombie zombie); // 3x3 AoE fireball detonation, Enflamed debuff, slight knockback
        public virtual void HitLand();
    }

    // Sub-species aquatic variant (Prometheus Sea-shroom / 究极爆焱海蘑菇, PlantType = 996) — shares Modifiers 42 & 43
    public class UltimateFireSeaShroom : Shooter
    {
        public int thisCount { get; set; }           // Charge stacks accumulated during the current round/wave (capped per round)
        public int current { get; set; }             // Total persistent charge stacks scaling damage and visual size
        public int rest { get; set; }                // Remainder energy progress toward the next stack increment

        public virtual void Awake();
        public virtual void ChargeByFire(int count); // Adds charge from Cherry Bomb / Jalapeno fire blasts (+60)
        public virtual Bullet Shoot1();              // Fires flat-lane explosive Enflamed shots scaled by total charge
        public virtual void OnAfterInitText();       // Initializes live stack/charge counter text
        public string _OnAfterInitText_b__6_0();     // Delegate formatting the stack/charge counter display
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Full-Screen Homing Fireball Barrage (`Shoot1`, `Bullet_ultimateCattail`):**
   * Inheriting `CattailGirl` $\rightarrow$ `CattailPlant`, Prometheus Liontail is an aquatic Pool Ultimate plant (`300` base toughness, `500` Sun card cost / `550` Sun fusion cost) with full-screen homing acquisition (`SearchZombie`) that prioritizes flying/aerial zombies.
   * Every **0.5 seconds**, `Shoot1()` launches **2 homing fireballs** (`BulletType.Bullet_ultimateCattail = 180`, `Bullet_ultimateCattail` with flame trail `tail`). On impact (`HitZombie(Zombie)`), each fireball detonates in a **3×3 area**, dealing **300 base damage**, inflicting the **Enflamed** (`红温`) debuff, applying slight knockback (~0.1 tiles), and granting **+1 energy stack** per attack cycle.
2. **Fire-Synergy Energy Pool & Piercing Heatbeam (`ChargeByFire`, `laserFrom`, `AnimLaserUp`, `AnimLaserOver`, `AttributeEvent`, `OnAfterInitText`):**
   * Current energy stacks are displayed live via `OnAfterInitText()` / `_OnAfterInitText_b__6_0()`. In addition to passive attack charging, whenever Prometheus Liontail is hit by or affected by **Cherry Bomb** or **Jalapeno** fire/explosive effects, the engine invokes `ChargeByFire(int value)`—instantly granting burst energy (**+60 energy** and restoring **60 toughness** in current EN/v3.1+ balance; **+20 energy / +20 HP** in earlier CN balance sheets).
   * Upon reaching the energy threshold (**240 stacks** in current balance; **100 stacks** in earlier builds), it consumes all stored energy and triggers `AnimLaserUp()`, unleashing an infinite-piercing, anti-air **Heatbeam** anchored at `laserFrom` for **3 seconds** (cannot gain energy while firing).
   * During the burst, `AttributeEvent()` sweeps the beam up and down across **±15°** in front of the plant, ticking every **0.15 seconds** for heavy AoE fire damage (**1,800 damage/tick**, up to **36,000 total** in current EN wiki specs; **300 AoE damage/tick** in earlier builds) while applying **Enflamed** and halved knockback before `AnimLaserOver()` resets back to normal fireball volleys.
3. **Travel Mode Modifiers (`UltiBuff.42` & `UltiBuff.43`):**
   * **Weak Modifier (`UltiBuff.42` — *Scorching Beam* / `炙热射线` — Almanac Entry 1: *"Heat damage frequency ×2"*):**
     * *On `UltimateCattail`:* **Doubles (`2×`)** Heatbeam laser damage tick frequency during the 3-second sweeping burst, doubling total burst DPS and crowd-clearing output.
     * *On `UltimateFireSeaShroom`:* **Triples (`3×`)** the damage bonus contributed by its accumulated total charge (`current`).
   * **Strong Modifier (`UltiBuff.43` — *True Samadhi Fire* / `三昧真火` — Almanac Entry 2: *"Regular shots' damage ×3"*):**
     * *On `UltimateCattail`:* **Triples (`3×`)** regular homing fireball (`Bullet_ultimateCattail`) damage (`300` $\rightarrow$ `900` per fireball before other buffs).
     * *On `UltimateFireSeaShroom`:* Shared effect — **triples (`3×`)** its flat-lane explosive projectile damage.
4. **Aquatic Sub-Species (`UltimateFireSeaShroom` — *Prometheus Sea-shroom* / `究极爆焱海蘑菇`):**
   * `UltimateFireSeaShroom` (`PlantType.UltimateFireSeaShroom = 996`, introduced in v3.8) is an aquatic cross-stage sub-species linked to the `UltimateCattail` modifier pool (`UltiBuff.42` & `43`) via `MixData.BaseOfUltimatePlants`.
   * Unlike Prometheus Liontail's homing attacks, it inherits directly from `Shooter` and fires **flat-lane** (`平射`) explosive projectiles via `Shoot1()` that knock back and apply **Enflamed** (`红温`).
   * **Persistent Stack Growth (`ChargeByFire`, `thisCount`, `current`, `rest`):** Affected by Cherry Bomb or Jalapeno explosions via `ChargeByFire(int count)` (**+60 charge**), it converts incoming fire energy into scaling stacks (`thisCount` tracks stacks gained in the current round—capped at **100 stacks per round**—while `current` persists across waves/rounds and `rest` stores remainder charge). Higher `current` stacks progressively increase both its attack power (tripled by `UltiBuff.42`) and physical sprite scale.
5. **Harmony Modding Hook Tips:**
   * **Energy & Heatbeam Control:** Prefix/Postfix `UltimateCattail.ChargeByFire(int value)` to amplify or customize Cherry Bomb/Jalapeno charging (and healing), or hook `AnimLaserUp()` / `AnimLaserOver()` and `AttributeEvent()` to modify the Heatbeam sweep angle, duration, tick cadence, or trigger threshold without requiring `UltiBuff.42`.
   * **Fireball Customization:** Patch `UltimateCattail.Shoot1()` or `Bullet_ultimateCattail.HitZombie(Zombie)` to adjust splash radius, knockback strength, Enflamed application, or fireball damage independently of `UltiBuff.43`.
   * **Sub-Species Coverage (`UltimateFireSeaShroom`):** Because `UltimateFireSeaShroom` (`996`) inherits from `Shooter` rather than `CattailPlant`, mods targeting Index `21` must explicitly inspect both `PlantType.UltimateCattail` (`958`) and `PlantType.UltimateFireSeaShroom` (`996`). Patch `UltimateFireSeaShroom.ChargeByFire(int count)` or manipulate `thisCount` / `current` / `rest` to bypass the 100-stack per-round cap or pre-seed cross-round scaling.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
