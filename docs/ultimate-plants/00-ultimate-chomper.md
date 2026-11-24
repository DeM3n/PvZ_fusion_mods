# Entity Anatomy: `UltimateChomper` (Cherrizilla)

* **Plant Index (`TravelUnlocks`):** `0`
* **Travel Mode Modifiers:** Weak `UltiBuff` = `0` | Strong `UltiBuff` = `1`
* **Inheritance Chain:** `Attacker` $\rightarrow$ `Chomper` $\rightarrow$ `SuperChomper` $\rightarrow$ `UltimateChomper` $\rightarrow$ `GarlicUltimateChomper`
* **Sub-Species Inheritance:** `GarlicUltimateChomper` inherits directly from `UltimateChomper` (overriding `AnimShoot()`) and shares Modifiers `0` and `1` via `MixData.BaseOfUltimatePlants`.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Base tier (Chewzilla) providing bite-shoot loop and per-hit damage cap
    public class SuperChomper : Chomper
    {
        public BulletType shootType { get; set; }
        public float timer { get; set; }
        public int LimDamage { get; set; } // Maximum damage accepted per single hit

        public virtual void BiteEvent();
        public virtual void Bite(Zombie zombie);
        public virtual void AnimShoot();
        public virtual void LimHealth();
        public virtual void DecreaseHealth();
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
    }

    // Ultimate tier (Cherrizilla)
    public class UltimateChomper : SuperChomper
    {
        // Sustain, Undead safeguard, and Synergy state
        public bool eatRecover { get; set; }     // Enables bite/devour healing state
        public bool chomperUndead { get; set; }  // True while locked at 1 HP (Undead active)
        public float undeadTimer { get; set; }   // Remaining duration of active Undead window
        public float undeadCD { get; set; }      // Cooldown timer before Undead can trigger again
        public bool Legendary { get; set; }      // Synergy flag (e.g., uncapped healing / Legendary link)

        // Combat & Projectile Routines
        public virtual void BiteEvent();
        public virtual void Bite(Zombie zombie);
        public virtual void AnimShoot();
        public virtual bool OnStarUp();          // Star evolution trigger (Star Cherrizilla burst mode)
        public void SuperShoot();                // High-volume explosive cherry barrage
        public void CheatShoot();
        public IEnumerator Shooting();
        public IEnumerator Shooting2();

        // Survivability & Health Management
        public virtual void Recover(float health, DamageType damageType, bool particle, bool continuous);
        public virtual void LimHealth();
        public virtual void DecreaseHealth();
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
        public virtual void OnAfterInitText();
    }

    // Sub-species variant (Garlic + Cherrizilla)
    public class GarlicUltimateChomper : UltimateChomper
    {
        public virtual void AnimShoot();
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Dual Attack Loop (AoE Bite + Explosive Cherry Projectiles):**
   * `BiteEvent()` and `Bite(Zombie)` bite targets inside the front detection range (`ChompRange` / `ChomperSearchZombie`) without entering a long vanilla chew lock. Non-boss zombies below the execution threshold are instantly devoured, while high-HP / boss targets take heavy scaling bite damage.
   * `AnimShoot()` fires explosive cherry projectiles down the lane alongside melee bites.
2. **Sustain, Cherry-Blast Healing & Overheal Management:**
   * `Recover(...)` restores large amounts of health on bite/devour (`eatRecover`) and also heals the plant when hit by cherry explosions (which it is immune to).
   * `LimHealth()` and `DecreaseHealth()` enforce maximum toughness and overheal decay, while the `Legendary` flag lifts healing/stat restrictions when paired with eligible synergy plants.
3. **Damage Capping & Anti-Crush (`LimDamage` & `TakeDamage`):**
   * Inherits `LimDamage` from `SuperChomper` so no single hit can exceed a fixed fraction of its toughness, and resists crushing attacks by taking fixed damage and knocking back heavy zombies.
4. **Undead / 1-HP Lock Safeguard (`chomperUndead`, `undeadTimer`, `undeadCD`):**
   * When lethal damage would reduce HP below `1` and `undeadCD <= 0`, `TakeDamage(...)` activates `chomperUndead = true` for `undeadTimer` seconds, locking HP at `1` so the plant can recover through biting instead of dying immediately.
5. **Star Evolution Burst (`OnStarUp`, `SuperShoot`):**
   * Triggering `OnStarUp()` elevates Cherrizilla into its Star form, unleashing rapid-fire explosive cherry barrages via `SuperShoot()` / `Shooting()` / `Shooting2()`.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
