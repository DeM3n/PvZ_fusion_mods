# Entity Anatomy: `UltimateSpruce` (Boreal Lifereaver)

* **Plant Index (`TravelUnlocks`):** `16` (`PlantType.UltimateSpruce = 947`)
* **Travel Mode Modifiers:** Weak `UltiBuff` = `32` (*Delayed Flying Blade* / `延时飞刃`) | Strong `UltiBuff` = `33` (*Eternal Vitality* / `生机永驻`)
* **Evolution Recipe:** `SuperSpruce` (Spruce Supershooter / `超级云杉`, `PlantType = 1220`, fused from `SpruceShooter` + Water Aloe + Steel-leaf via `WaterSpruce`) + `LotusSpruce` (Snowbloom Spruce / `莲花云杉`, `PlantType = 1221`, fused from `SpruceShooter` + `IceLotus` / Snow Lotus) *(CN: `究极云杉`)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `UltimateSpruce`
* **Sub-Species & Related Classes:** `UltimateBamboo` (`PlantType.UltimateBamboo = 980`; EN: *Boreal Bamblock* / CN: `究极冬笋路障`, switched/fused via `UltimateSpruce` + `Bamboo` [Bamblock / `冬笋路障`]) inherits `Plant` $\rightarrow$ `Bamboo` $\rightarrow$ `UltimateBamboo` and shares Modifiers `32` and `33` via `MixData.BaseOfUltimatePlants`. `Bullet_shulkLeaf_ultimate` (`BulletType.Bullet_shulkLeaf_ultimate = 142`) implements Boreal Lifereaver's spinning homing sawblade projectile. *(Note: `BambooDragon` [`PlantType.BambooDragon = 979`; CN: `烈焰竹龙` / EN: Fiery Bamboo Dragon, inheriting `Shooter`] is a separate Adventure/Odyssey plant with its own fire-breath/flying-dragon kit and sub-species `烈焰盘龙盆` — it is **not** a sub-species of `UltimateSpruce` and does not share Modifiers `32` or `33`.)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Fusion material 1: Spruce Supershooter (超级云杉, PlantType = 1220)
    public class SuperSpruce : WaterSpruce
    {
        public SpriteRenderer leaf { get; set; }

        public virtual Bullet Shoot1();
        public virtual void UpdateText();
    }

    // Fusion material 2: Snowbloom Spruce (莲花云杉, PlantType = 1221)
    public class LotusSpruce : Plant
    {
        public float recoverTimer { get; set; }

        public virtual void Awake();
        public void AnimShoot();
        public virtual void AttributeEvent();
        public virtual void Update();
        public virtual void Charge();
        public void Recover();
        public virtual void OnAfterInitText();
        public string _OnAfterInitText_b__7_0();
    }

    // Ultimate tier (Boreal Lifereaver / 究极云杉, PlantType = 947)
    public class UltimateSpruce : Shooter
    {
        public virtual void Awake();                  // Initializes immunities (freeze/silence) and status hooks
        public void StealHealth();                    // Health-siphoning / vitality-transfer routine
        public virtual Bullet Shoot1();               // Fires spinning homing sawblade (Bullet_shulkLeaf_ultimate)
        public virtual void AttributeEvent();         // Periodic 5s energy discharge -> 3x3 AoE healing & shielding
        public virtual void OnAfterInitText();        // Initializes live in-world energy readout
        public virtual void InfluenceByIceShroom();   // Grants +15 energy upon Ice-shroom activation
        public string _OnAfterInitText_b__4_0();      // Delegate formatting the live energy counter text
    }

    // Spinning homing sawblade projectile fired by UltimateSpruce (BulletType = 142)
    public class Bullet_shulkLeaf_ultimate : Bullet_pierce
    {
        public Transform sprite { get; set; }         // Visual spinning blade transform

        public virtual void Awake();
        public virtual void SetPenetrationTime();     // Configures high-frequency continuous pierce cadence
        public virtual void MoveDieUpdate(Vector2 currentPosition); // Enforces 5s (or 15s w/ UltiBuff.32) lifespan
        public virtual void HitZombie(Zombie zombie); // Switches into full-board ground homing, chills & feeds energy
        public virtual void Update();
        public virtual void FixedUpdate();
    }

    // Base defensive contact-execution plant (Bamblock / 冬笋路障, PlantType = 39)
    public class Bamboo : Plant
    {
        public virtual void Start();
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
        public virtual void ReplaceSprite();
        public void OnTriggerStay2D(Collider2D collision);
        public virtual void CrashWithZombie(Zombie zombie, float x);
        public virtual bool Instead(int theDamage);
    }

    // Sub-species variant (Boreal Bamblock / 究极冬笋路障, PlantType = 980) — shares Modifiers 32 & 33
    public class UltimateBamboo : Bamboo
    {
        public int storedDamage { get; set; }         // Deferred incoming damage pool drained gradually over time

        public virtual void Awake();                  // Initializes 8,000 toughness, crush/freeze/silence immunities
        public virtual void AttributeEvent();         // Periodic 1.5s regen restoring 10% max HP & 10% shield
        public virtual void Recover(float health, DamageType damageType, bool particle, bool continuous);
        public virtual void GetShield(float value);
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix); // Buffers damage into storedDamage
        public virtual void FixedUpdate();            // Bleeds storedDamage gradually (1/3 rate w/ UltiBuff.32)
        public virtual void CrashWithZombie(Zombie zombie, float x); // Executes zombies < 10x toughness for 1/10 zombie HP
        public virtual void Charge();                 // Cold/blizzard trigger restoring 1% toughness HP
        public virtual void InfluenceByIceShroom();   // Clears accumulated storedDamage back to 0 on Ice-shroom
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Homing Cryo Sawblade Barrage (`Shoot1`, `Bullet_shulkLeaf_ultimate`):**
   * Despite evolving from `SuperSpruce` (`SpruceShooter` $\rightarrow$ `WaterSpruce` $\rightarrow$ `SuperSpruce`) + `LotusSpruce`, `UltimateSpruce` inherits directly from `Shooter` and is fully immune to freezing and silencing (`Awake()`).
   * Every ~1.5 seconds, `Shoot1()` launches a spinning cryo sawblade (`BulletType.Bullet_shulkLeaf_ultimate = 142`, `Bullet_shulkLeaf_ultimate`). Upon hitting a zombie (`HitZombie(Zombie)`), the blade locks into full-board ground homing for **5 seconds** (`MoveDieUpdate`), ticking every **0.02 seconds** (`FixedUpdate`) for **60 damage**, applying **Chill Level 1** and **1 Cryo/Freeze point**, and feeding **+1 energy** back to its parent `UltimateSpruce`.
2. **Cold-Synergy Energy Pool & 3×3 AoE Sustain (`AttributeEvent`, `StealHealth`, `InfluenceByIceShroom`, `OnAfterInitText`):**
   * Boreal Lifereaver accumulates energy from both projectile hits (+1 per blade tick) and cold-biome/ice effects: **+1 energy** from snowballs or snow tridents, **+15 energy** from Ice-shroom activations via `InfluenceByIceShroom()`, and **+60 energy** from blizzards. Current charge is displayed live via `OnAfterInitText()` / `_OnAfterInitText_b__4_0()`.
   * Every 5 seconds, `AttributeEvent()` (paired with its `StealHealth()` vitality-siphoning routine) checks if accumulated energy exceeds the activation threshold (`> 50` / `> 60`). When triggered, it consumes stored energy to distribute **healing** (`0.7 × Energy / PlantCountIn3x3`) and **shield** (`0.3 × Energy / PlantCountIn3x3`) across all friendly plants in a 3×3 radius around itself.
3. **Travel Mode Modifiers (`UltiBuff.32` & `UltiBuff.33`):**
   * **Weak Modifier (`UltiBuff.32` — *Delayed Flying Blade* / `延时飞刃`):**
     * *On `UltimateSpruce`:* Triples (`×3`) `Bullet_shulkLeaf_ultimate` active duration from **5 seconds → 15 seconds**, dramatically increasing concurrent sawblades on screen, freeze buildup, DPS, and energy generation.
     * *On `UltimateBamboo`:* Reduces the gradual `storedDamage` HP-drain rate in `FixedUpdate()` to **1/3**, vastly extending frontline survival against massive damage spikes.
   * **Strong Modifier (`UltiBuff.33` — *Eternal Vitality* / `生机永驻`):**
     * *On `UltimateSpruce`:* Removes the 3×3 plant-count division penalty on `AttributeEvent()` healing and shielding so every surrounding plant receives the full unattenuated **0.7× energy heal** and **0.3× energy shield** (preventing efficiency decay in dense formations).
     * *On `UltimateBamboo`:* **Doubles (`2×`)** toughness HP and shield regeneration efficiency during its periodic `AttributeEvent()` / `Recover(...)` / `GetShield(...)` pulses.
4. **Defensive Sub-Species (`UltimateBamboo` — *Boreal Bamblock* / `究极冬笋路障`):**
   * Switching/fusing Boreal Lifereaver with `Bamboo` (Bamblock / `冬笋路障`) creates `UltimateBamboo` (`PlantType.UltimateBamboo = 980`), a **8,000-toughness** frontline wall immune to freezing, silencing, and crushing (`Awake()`).
   * **Contact Execution (`CrashWithZombie`):** Whenever a zombie contacts Boreal Bamblock, if the zombie's HP is below **10×** Boreal Bamblock's toughness, it is **instantly executed** at the cost of **1/10 of that zombie's HP** dealt to Boreal Bamblock.
   * **Deferred Damage Bleed & Ice-Shroom Purge (`TakeDamage`, `FixedUpdate`, `InfluenceByIceShroom`):** `TakeDamage(...)` buffers incoming damage into `storedDamage` rather than deducting HP immediately; `FixedUpdate()` bleeds `storedDamage` out over time (accelerating at high debt, or slowed to 1/3 by `UltiBuff.32`). Triggering an Ice-shroom invokes `InfluenceByIceShroom()`, **instantly resetting `storedDamage` to `0`**.
   * **Rapid Self-Regen (`AttributeEvent`, `Recover`, `GetShield`, `Charge`):** Every 1.5 seconds, automatically restores **10% max HP** and **10% max HP shield** (when below 1× max toughness; accelerated by `UltiBuff.33`), plus **1% toughness HP** on freeze/blizzard triggers (`Charge()`). Its rapid HP/shield cycling also synergizes with board-wide HP-delta listeners such as `UltimateBigGatling.OnPlantInjued`.
5. **Harmony Modding Hook Tips:**
   * **Projectile Lifespan & Energy Loop:** Prefix/Postfix `UltimateSpruce.Shoot1()` or `Bullet_shulkLeaf_ultimate.MoveDieUpdate(Vector2)` / `HitZombie(Zombie)` to customize sawblade duration, tick rate, freeze buildup, or energy gain per hit.
   * **3×3 Healing & Shield Scaling:** Patch `UltimateSpruce.AttributeEvent()` or `UltimateSpruce.StealHealth()` to adjust the energy discharge threshold, 70%/30% heal-to-shield split, or 3×3 radius without requiring `UltiBuff.33`.
   * **Sub-Species Coverage (`UltimateBamboo`):** Because `UltimateBamboo` inherits from `Bamboo` rather than `UltimateSpruce`, mods targeting the Index `16` archetype must explicitly handle both `PlantType.UltimateSpruce` (`947`) and `PlantType.UltimateBamboo` (`980`). Patch `UltimateBamboo.TakeDamage(...)` / `FixedUpdate()` to tune `storedDamage` bleed speed, or `InfluenceByIceShroom()` to control debt clearing. Do **not** lump `BambooDragon` (`979`) into this family, as it is an independent plant class (`Shooter`).

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
