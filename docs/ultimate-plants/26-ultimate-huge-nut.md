# Entity Anatomy: `UltimateHugeNut` (Basalt-nut / Obsidian Jugger-nut)

* **Plant Index (`TravelUnlocks`):** `26` (`PlantType.UltimateHugeNut = 997`)
* **Travel Mode Modifiers:** Weak `UltiBuff` = `52` (*Obsidian Chain-Link* / `玄锁连营`) | Strong `UltiBuff` = `53` (*Ice-Quenched & Fire-Tempered* / `冰淬火炼`)
* **Evolution Recipe:** `HugeWallNut` (**Fortness Nut** / **Fortress Nut** / `堡垒坚果`, fused from `Wall-nut` + `Tall-nut` + `Wall-nut` via **Fusion Potato** / `融合洋芋`) + `ObsidianJalapeno` (**Spicicle** / `黑曜石辣椒菇`, `PlantType = 1173`, fused from `Ice-shroom` + `Jalapeno`) *(CN: `究极堡垒坚果`)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `WallNut` $\rightarrow$ `UltimateHugeNut`
* **Sub-Species & Related Classes:** **None** — `UltimateHugeNut` is a standalone primary archetype (`原种`) with no sub-species inheriting from it or linked via `MixData.BaseOfUltimatePlants`. `HugeWallNut` (**Fortness Nut** / `堡垒坚果`) is its Titan-class fusion base (inheriting `Plant` $\rightarrow$ `WallNut` $\rightarrow$ `HugeWallNut`, rather than serving as `UltimateHugeNut`'s runtime superclass), and `ObsidianJalapeno` (**Spicicle** / `黑曜石辣椒菇`, `PlantType = 1173`) is its fusion catalyst. *(Note: `UltimateMachineNut` [`PlantType.UltimateMachineNut = 310`; CN: `究极机械坚果`] is a completely separate **Mystery Red-Card / special** defensive plant in the `301–311` special block inheriting directly from `WallNut` — it is **not** a sub-species of `UltimateHugeNut` and does **not** inherit Modifiers `52` or `53`.)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (WallNut defensive wall framework)
    public class WallNut : Plant
    {
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
        public virtual void ReplaceSprite();
        public virtual void OnTriggerStay2D(Collider2D collision);
        public virtual void FixedUpdate();
    }

    // Ultimate tier (Basalt-nut / Obsidian Jugger-nut / 究极堡垒坚果, PlantType = 997)
    public class UltimateHugeNut : WallNut
    {
        public float cd { get; set; }                                             // Internal cooldown timer (0.02s) throttling HP-change energy triggers
        public float temperMultiplier { get; set; }                               // Dynamic tempering damage multiplier (boosted +10% for 3s per ice/fire hit, stackable)
        public int tempNeedCount { get; set; }                                    // Energy threshold required to discharge a Tempering blast (default: 300)
        public HashSet<PlantType> ObsidianPlants { get; set; }                    // Whitelist of Obsidian-family (and Dark-Steel / 玄钢) PlantTypes tracked on the board
        public int LimDamage { get; }                                             // Per-hit incoming damage cap (1,000 max damage per instance)
        public int TemperDamage { get; }                                          // Computed Tempering AoE damage (0.1% of total current HP of all Obsidian plants * temperMultiplier; 2x w/ UltiBuff.53)
        public int ObsidianTypes { get; }                                         // Count of distinct Obsidian-family plant species currently on the lawn (drives UltiBuff.52 mitigation)

        public void GetMultiplier(float value);                                   // Applies timed (+3s stackable) boost to temperMultiplier
        public virtual void InfluenceByJalapeno();                                // Jalapeno fire hook: boosts temperMultiplier by +10% for 3s
        public virtual void InfluenceByIceShroom();                               // Ice-shroom freeze hook: boosts temperMultiplier by +10% for 3s
        public virtual void Awake();                                              // Initializes 64,000 toughness, LimDamage cap, and Titan wall attributes
        public virtual void OnFixedUpdate();                                      // Ticks internal cooldown (cd) and timed temperMultiplier stacks
        public virtual void Start();                                              // Registers global Obsidian combat/health event listeners
        public virtual void DieEventMustExecute(DieReason reason);                // Mandatory cleanup unregistering global event listeners on death/removal
        public void OnZombieTakeDamage(DamageInfo data);                          // Global listener (Event 5): Obsidian plant hitting a zombie generates 300 energy (no CD)
        public void OnPlantTakeDamage(Object obj);                                // Global listener (Event 15): Obsidian plant taking damage generates energy = raw HP change (0.02s CD)
        public void OnPlantRecover(Object obj);                                   // Global listener (Event 16): Obsidian plant healing generates energy = heal amount (0.02s CD)
        public virtual void AttributeEvent();                                     // Periodic self-regeneration (1,500 HP / 15s) and Obsidian board-state refresh
        public virtual void ReplaceSprite();                                      // Updates Titan wall damage-stage sprites
        public void GetEnergy(int value, Vector2 position, bool hasCD);           // Splits incoming energy across all UltimateHugeNut instances (min 1 each) and attempts discharge
        public bool TryUseEnergy(Vector2 position, bool hasCD);                   // Consumes tempNeedCount (300) energy if available and triggers CreateTemp()
        public void CreateTemp(Vector2 position);                                 // Spawns 1.11-tile (150 px) TemperExplode blast at target position dealing TemperDamage
        public int GetValue(int value);                                           // Converts raw damage/heal deltas into Tempering energy credits
        public virtual void OnAfterInitText();                                    // Initializes live in-world energy / tempering HUD readout
        public string _OnAfterInitText_b__26_0();                                 // Delegate formatting the live overhead status readout
    }

    // Fusion material base (Fortness Nut / 堡垒坚果) — separate WallNut subclass (not UltimateHugeNut's C# parent)
    public class HugeWallNut : WallNut
    {
        public int LimDamage { get; }

        public virtual void Awake();
        public virtual void AttributeEvent();
        public void CheckNut();                                                   // Counts nut-family plants on the lawn to scale damage resistance (10 / (x + 10), min 1/3)
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
    }

    // Separate Mystery Red-Card / special defensive entity (究极机械坚果, PlantType = 310) — NOT a sub-species of UltimateHugeNut
    public class UltimateMachineNut : WallNut
    {
        public int LimDamage { get; }                                             // Per-hit incoming damage cap (1,000)

        public virtual bool Instead(int theDamage);                               // Board-wide damage interception for allied plants
        public virtual void Start();
        public virtual void DieEventMustExecute(DieReason reason);
        public void OnPlantRecover(Object obj);                                   // Amplifies healing from non-nut plants by 10x
        public virtual void LimHealth();
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Titan Toughness, Per-Hit Cap & Passive Regeneration (`Awake`, `LimDamage`, `AttributeEvent`, `ReplaceSprite`):**
   * Introduced in v3.8 as an Odyssey-exclusive Strong Ultimate plant (`525` Sun fusion cost, `90s` cooldown), **Basalt-nut** (*Obsidian Jugger-nut* / `究极堡垒坚果`) enters the board with **64,000 maximum toughness** (`Awake()`), a tall/titan defensive profile, and a **1,000 per-hit incoming damage cap** (`LimDamage`).
   * `AttributeEvent()` drives passive periodic regeneration of **1,500 HP every 15 seconds** while refreshing tracked Obsidian board state, and `ReplaceSprite()` updates its multi-stage cracking visuals.
2. **Obsidian-Family Whitelist & HP-Scaled Tempering Damage (`ObsidianPlants`, `ObsidianTypes`, `TemperDamage`):**
   * `ObsidianPlants` (`HashSet<PlantType>`) maintains the whitelist of Obsidian-family plants recognized by `UltimateHugeNut`, encompassing plants fused directly or indirectly from Obsidian/Spicicle materials (such as `ObsidianTallNut`, `ObsidianPotatoNut`, `UltimateJalapeno`, `ObsidianWheat`, etc.) as well as **Dark-Steel (`玄钢`)** plants.
   * `TemperDamage` calculates the offensive AoE payload dynamically from the **sum of current HP of all whitelisted Obsidian-family plants on the lawn**:
     $$\text{TemperDamage} = \left(\sum_{p \in \text{Obsidian}} \text{HP}_{\text{current}}(p)\right) \times 0.1\% \times \text{temperMultiplier}$$
   * Because damage scales directly with total current Obsidian HP across the entire lawn, pairing `UltimateHugeNut` with high-HP tanks (such as `UltimateTallNut` with `UltiBuff.17` 3× HP or `UltimateJalapeno`) and percent-based healers turns the frontline into a high-DPS sub-carry engine.
   * `ObsidianTypes` counts the number of **distinct** Obsidian-family species currently planted on the lawn to drive Weak Modifier `UltiBuff.52` (`玄锁连营`).
3. **Global Event Hooks & Tempering Energy Loop (`Start`, `OnZombieTakeDamage`, `OnPlantTakeDamage`, `OnPlantRecover`, `GetEnergy`, `TryUseEnergy`, `CreateTemp`):**
   * Upon spawning (`Start()`), `UltimateHugeNut` subscribes to three global combat/health events (unregistered safely inside `DieEventMustExecute(DieReason)`):
     * **Obsidian Attack (`OnZombieTakeDamage(DamageInfo)` — Event 5):** Whenever a whitelisted Obsidian plant damages a zombie, it generates **300 energy** with **no cooldown** (`hasCD = false`).
     * **Obsidian HP Delta (`OnPlantTakeDamage(Object)` — Event 15 & `OnPlantRecover(Object)` — Event 16):** Whenever a whitelisted Obsidian plant takes damage (measured **before** damage reduction/caps) or recovers HP, `GetValue(int)` converts the raw delta 1:1 into energy, subject to a **`0.02s` internal trigger cooldown** (`cd`, `hasCD = true`, decremented in `OnFixedUpdate()`).
   * **Energy Distribution & AoE Discharge (`GetEnergy`, `TryUseEnergy`, `CreateTemp`, `tempNeedCount`):** Generated energy is **evenly divided** among all active `UltimateHugeNut` instances on the lawn (each guaranteed at least `1` energy per trigger). Whenever an instance holds at least `tempNeedCount` (**300 energy**), `TryUseEnergy(Vector2 position, bool hasCD)` randomly selects a charged unit, consumes 300 energy, and calls `CreateTemp(Vector2 position)` to detonate a **`1.11`-tile (`150 px`) radius** `TemperExplode` shockwave at the triggering zombie or plant location dealing `TemperDamage` to all zombies inside. Live energy status is surfaced overhead via `OnAfterInitText()` / `_OnAfterInitText_b__26_0()`.
4. **Elemental Quenching Amplification (`InfluenceByJalapeno`, `InfluenceByIceShroom`, `GetMultiplier`, `temperMultiplier`):**
   * Whenever `UltimateHugeNut` is affected by a **Jalapeno** fire wave (`InfluenceByJalapeno()`) or an **Ice-shroom** freeze pulse (`InfluenceByIceShroom()`), it calls `GetMultiplier(float value)` to increase `temperMultiplier` by **`+10%` for `3` seconds**.
   * Multiple fire and ice triggers **stack**, creating explosive burst windows alongside board-wide fire/ice support plants (such as `UltimateJalapeno` / Cryolina Reaper).
5. **Travel Mode Modifiers (`UltiBuff.52` & `UltiBuff.53`):**
   * **Weak Modifier (`UltiBuff.52` — *Obsidian Chain-Link* / `玄锁连营`, BWIKI `UltiBuffs.052`):**
     * While at least one `UltimateHugeNut` is on the lawn, all Obsidian-family plants gain final damage reduction scaling with `ObsidianTypes` (the number of distinct Obsidian plant species currently planted):
       $$\text{Final Damage Reduction} = 10\% + 50\% \times \left(\frac{\text{ObsidianTypes}}{\text{Total Obsidian Plant Species}}\right)$$
     * Crucially, this final damage reduction does **not** reduce the pre-mitigation HP-change value logged by `OnPlantTakeDamage`, preserving full Tempering energy generation.
   * **Strong Modifier (`UltiBuff.53` — *Ice-Quenched & Fire-Tempered* / `冰淬火炼`, BWIKI `UltiBuffs.053`):**
     * Directly **doubles (`2×`)** the `TemperDamage` output of every `CreateTemp(Vector2)` Tempering blast. *(Note: this reuses the Chinese modifier name `冰淬火炼` previously held by `UltimateTallNut` before v2.6 moved elemental healing into `UltimateTallNut`'s base kit.)*
6. **Non-Sub-Species Distinction (`HugeWallNut` & `UltimateMachineNut`):**
   * **`HugeWallNut` (Fortness Nut / `堡垒坚果`):** Serves as the in-game Titan fusion base (requiring `Wall-nut + Tall-nut + Wall-nut` catalyzed by **Fusion Potato** / `融合洋芋`) and scales its own damage mitigation via `CheckNut()` (`10 / (x + 10)`, floored at `1/3`), but in C# both `HugeWallNut` and `UltimateHugeNut` inherit independently from `WallNut`.
   * **`UltimateMachineNut` (`PlantType.UltimateMachineNut = 310`; CN: `究极机械坚果`):** Belongs to the `301–311` **Mystery Red-Card / special** plant block (`WallNut` $\rightarrow$ `UltimateMachineNut`), featuring 64,000 HP, `LimDamage = 1,000`, board-wide damage redirection (`Instead(int)`), 10× healing amplification from non-nut healers (`OnPlantRecover(Object)`), and a zombie counterpart (`UltimateMachineNutZombie : SuperMachineNutZombie`). It is **not** a sub-species of `UltimateHugeNut` and does **not** share Modifiers `52` or `53`.
7. **Harmony Modding Hook Tips:**
   * **Tuning Tempering DPS & Multiplier:** Postfix `UltimateHugeNut.get_TemperDamage` to scale or cap Tempering AoE output directly, or Prefix `UltimateHugeNut.GetMultiplier(float)` to modify the `+10%` / `3s` fire-and-ice quenching stacks.
   * **Customizing Energy Economy & Throttling:** Adjust `tempNeedCount` (default `300`) or `cd` (`0.02s`), Prefix `UltimateHugeNut.GetEnergy(int, Vector2, bool)` with `hasCD = false` to remove the HP-change cooldown throttle, or Postfix `UltimateHugeNut.GetValue(int)` to amplify energy earned from healing/damage events.
   * **Expanding Obsidian Synergy (`ObsidianPlants` / `ObsidianTypes`):** Add custom `PlantType` entries to `ObsidianPlants` (or Postfix `UltimateHugeNut.get_ObsidianTypes`) to make non-Obsidian plants contribute to `UltiBuff.52` (`玄锁连营`) mitigation and Tempering energy events.
   * **Programmatic Tempering Blasts:** Call `CreateTemp(Vector2 position)` directly to spawn a Tempering explosion at any world coordinate without consuming energy, or Prefix `TryUseEnergy(Vector2, bool)` to intercept or redirect Tempering discharges.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
