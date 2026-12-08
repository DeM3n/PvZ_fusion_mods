# Entity Anatomy: `UltimateGloom` (Oblivion-shroom)

* **Plant Index (`TravelUnlocks`):** `5`
* **Travel Mode Modifiers:** Weak `UltiBuff` = `10` | Strong `UltiBuff` = `11`
* **Evolution Recipe:** `IceGloom` (Cryoom-shroom) + Doomicle-shroom *(CN: 寒冰忧郁菇 + 超级大喷菇 $\rightarrow$ 究极忧郁菇)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `GloomShroom` $\rightarrow$ `IceGloom` $\rightarrow$ `UltimateGloom`
* **Sub-Species & Related Classes:** **Atomheart Plantern** (*究极路灯花*) is an alternate Plantern sub-species linked to `UltimateGloom` (form-switchable in-game), sharing Modifiers `10` and `11` via `MixData.BaseOfUltimatePlants`.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Cryoom-shroom) providing 3x3 icy spore AoE and Cryo buildup
    public class IceGloom : GloomShroom
    {
        public virtual void AttackZombie(); // 3x3 AoE icy spore pulse applying chill and Cryo Points
        public virtual Bullet Shoot1();     // Base frosty gloom spore attack
    }

    // Ultimate tier (Oblivion-shroom)
    public class UltimateGloom : IceGloom
    {
        public void CheckDie();                                                                                           // Evaluates lethal-state / deathrattle trigger checks
        public virtual void AttributeEvent();                                                                             // Applies attribute and modifier state updates
        public virtual bool OnStarUp();                                                                                   // Star evolution trigger (enables recursive starburst volleys)
        public void StarShoot(Vector2 center, int depth, bool spread);                                                    // Recursive radial spore-burst emitter around a center point
        public virtual Bullet Shoot1();                                                                                   // Primary firing entry point (initial ring + 8-way secondary bursts)
        public void AttackZombie2(Il2CppStructArray<Vector2> vectors, float range);                                       // Multi-center AoE sweep across impact vectors within range
        public virtual void DieEvent(DieReason reason);                                                                   // On-death craterless Ice-Doom burst (1,000,000 dmg with Weak UltiBuff 10)
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix); // Explosion immunity & 10,000-damage absorption counter (Strong UltiBuff 11)
        public virtual void OnAfterInitText();                                                                            // Initializes live UI/overhead status text callback
        public string _OnAfterInitText_b__8_0();                                                                          // Lambda formatting live status readout (e.g., absorbed explosion damage)
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Two-Stage Cryo Spore Barrage (`Shoot1`, `AttackZombie2`):**
   * `Shoot1()` releases an initial ring of icy spores around Oblivion-shroom, followed by secondary 8-directional spore detonations.
   * `AttackZombie2(Il2CppStructArray<Vector2> vectors, float range)` performs multi-point AoE damage sweeps around each detonation vector within `range`, continuously stacking Cryo/freeze buildup and slowing nearby zombies.
2. **Craterless Ice-Doom Deathrattle (`DieEvent`, `CheckDie`):**
   * When destroyed or removed, `DieEvent(DieReason reason)` triggers a full-screen Ice-Doom freeze and explosion effect **without leaving a crater** on the lawn.
   * **Weak Modifier (`UltiBuff.10` — *Silent Oblivion / 万籁俱寂*):** Increases the on-death burst damage to **1,000,000**, instantly vaporizing almost all non-boss zombies on screen while bypassing Jack-in-the-Box Zombie bomb triggers.
3. **Explosion Immunity & Retaliatory Doom Blast (`TakeDamage`, `OnAfterInitText`):**
   * **Strong Modifier (`UltiBuff.11` — *Fight Fire with Fire / 以暴制暴*):** Overrides `TakeDamage(...)` to grant **explosion damage immunity** and accumulate incoming explosion damage into an internal counter (tracked via `OnAfterInitText` / `_OnAfterInitText_b__8_0`).
   * Every **10,000** explosion damage absorbed releases a full **Doom-shroom explosion** and resets the stored damage counter to `0`.
4. **Star Evolution Recursive Burst (`OnStarUp`, `StarShoot`):**
   * Triggering `OnStarUp()` elevates Oblivion-shroom into its Star form, unlocking `StarShoot(Vector2 center, int depth, bool spread)` to emit cascading radial spore bursts across multiple recursion depths.
5. **Atomheart Plantern Sub-Species Synergy:**
   * Oblivion-shroom can switch forms with its Plantern sub-species, **Atomheart Plantern** (*究极路灯花*), which deals $3\times5$ Lumos-scaled cryo damage, refracts laser beams, and inherits Modifier `10` (scaling its on-death Lumos burst to 30 levels) and Modifier `11`.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
