# Entity Anatomy: `UltimateTorch` (Inferno-squorch)

* **Plant Index (`TravelUnlocks`):** `3`
* **Travel Mode Modifiers:** Weak `UltiBuff` = `6` | Strong `UltiBuff` = `7`
* **Evolution Recipe:** Infernowood (`TorchWood` + 2× Jalapeño) + Chilli Squash (Squash + Jalapeño)
* **Inheritance Chain:** `Plant` $\rightarrow$ `TorchWood` $\rightarrow$ `SquashTorch` $\rightarrow$ `UltimateTorch` $\rightarrow$ `UltimateStarTorch`
* **Sub-Species & Related Classes:** `UltimateStarTorch` (Infernostar / `究极火爆星炬`, fused via `UltimateTorch` + Starfruit) inherits directly from `UltimateTorch` and shares Modifiers `6` and `7` via `MixData.BaseOfUltimatePlants`.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Intermediate base tier adding ignited-projectile counting and squash spawning to TorchWood
    public class SquashTorch : TorchWood
    {
        public int fireTimes { get; set; }                  // Tracks ignited projectile count toward next summon

        public virtual void OnTriggerEnter2D(Collider2D collision);
        public virtual bool SummonPlant(int dmg);           // Attempts to spawn a squash unit; returns false if blocked
    }

    // Ultimate tier (Inferno-squorch / 究极火爆窝炬)
    public class UltimateTorch : SquashTorch
    {
        public List<ValueTuple<float, float>> cherryBoosts { get; set; } // Timed (boost, duration) stack for cherry synergy
        public Dictionary<BulletType, ValueTuple<int, int, BulletType, int>> _TorchDic_k__BackingField { get; set; }
        public Dictionary<BulletType, ValueTuple<int, int, BulletType, int>> TorchDic { get; set; } // BulletType conversion & damage table

        public virtual void Awake();                        // Initializes TorchDic mappings
        public virtual void OnUpdate();                     // Ticks down active cherryBoosts timers
        public float GetCherryBoost();                      // Aggregates current cherry damage multiplier
        public virtual void AttributeEvent();               // Applies Odyssey/Travel modifier state
        public virtual void OnTriggerEnter2D(Collider2D collision);
        public virtual bool SummonPlant(int dmg);           // Spawns Chilli Squash (or burns lane with UltiBuff.7)
        public virtual void DieEvent(DieReason reason);     // Deathrattle: triggers lane-wide Jalapeño blast
    }

    // Sub-species star variant (Inferno-squorch + Starfruit = Infernostar / 究极火爆星炬)
    public class UltimateStarTorch : UltimateTorch
    {
        public Dictionary<BulletType, ValueTuple<int, int, BulletType, int>> _TorchDic_k__BackingField { get; set; }
        public Dictionary<BulletType, ValueTuple<int, int, BulletType, int>> TorchDic { get; set; } // Star-conversion lookup table

        public virtual void Awake();                        // Initializes star-focused TorchDic mappings
        public virtual void OnTriggerEnter2D(Collider2D collision);
        public virtual bool SummonPlant(int dmg);           // Spawns Spicy Starfruit instead of Chilli Squash
        public void FireStar(Bullet bullet);                // Converts passing bullets into homing explosive stars (2x dmg)
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Dictionary-Driven Projectile Ignition & Transformation (`TorchDic`, `Awake`, `OnTriggerEnter2D`):**
   * Populates `TorchDic` during `Awake()`, mapping each supported incoming `BulletType` to a 4-tuple `(int, int, BulletType, int)` governing its transformed projectile type, damage scaling, and ignition counter weight.
   * When projectiles enter the collider (`OnTriggerEnter2D`), standard peas are ignited, explosive cherry bullets (such as from Cherrybomber, Gatling Cherrybomber, and Cherrizilla) are converted into bouncing explosive **Chilli Squash** projectiles, blazing/scorched peas receive 2× damage amplification, and Crimson Lotus / Fire Queen sun projectiles gain 4× damage plus sun drops on hit.
2. **Timed Cherry Synergy Stacking (`cherryBoosts`, `OnUpdate`, `GetCherryBoost`):**
   * Maintains a list of timed `(float, float)` boost entries in `cherryBoosts`, ticking down durations in `OnUpdate()` and computing the active aggregate bonus via `GetCherryBoost()` to amplify explosive cherry interactions.
3. **Projectile-Threshold Chilli Squash Summoning (`fireTimes`, `SummonPlant`):**
   * Inherits `fireTimes` from `SquashTorch` to count ignited/thawed projectiles. Upon reaching its threshold (base 20 projectiles), `SummonPlant(int dmg)` resets the counter and spawns a **Chilli Squash** on a valid empty tile ahead.
   * **Weak Modifier (`UltiBuff.6` — *Get Twice the Result with Half the Effort* / `事半功倍`):** Halves the projectile requirement needed to trigger `SummonPlant` (down to 10/11 projectiles) and accelerates Chilli Squash production.
   * **Strong Modifier (`UltiBuff.7` — *No Squash Wasted* / `窝红温了`):** Whenever `SummonPlant(int dmg)` cannot find an open tile to place a Chilli Squash (returns `false`), it automatically unleashes a lane-wide Jalapeño fire wave burning all zombies in the row.
4. **Jalapeño Deathrattle (`DieEvent`):**
   * Upon being eaten, destroyed, or removed (`DieEvent(DieReason reason)`), Inferno-squorch detonates a full-lane Jalapeño explosion dealing 1,800 Cremator damage and thawing any chilled or frozen zombies in its lane.
5. **Star Sub-Species (`UltimateStarTorch` — Infernostar):**
   * Fusing Inferno-squorch with Starfruit produces **Infernostar** (`究极火爆星炬`), which overrides `TorchDic` and introduces `FireStar(Bullet bullet)` to convert compatible passing projectiles into full-screen homing, anti-air explosive star projectiles with 2× damage.
   * Overrides `SummonPlant(int dmg)` to spawn a **Spicy Starfruit** (`火爆杨桃`) after reaching its ignited-projectile threshold (base 51 projectiles), while retaining the Jalapeño deathrattle and inheriting Modifiers `6` and `7`.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
