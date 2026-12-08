# Entity Anatomy: `UltimateGatling` (Gatling Cherrybomber)

* **Plant Index (`TravelUnlocks`):** `1`
* **Travel Mode Modifiers:** Weak `UltiBuff` = `2` | Strong `UltiBuff` = `3`
* **Evolution Recipe:** `SuperCherryShooter` (Cherrybomber) + `CherryGatling` (Cherry Gatling)
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `SuperCherryShooter` $\rightarrow$ `UltimateGatling`
* **Sub-Species & Related Classes:** `UltimateGatlingBlover` (Cherrybomber Drone) shares Modifiers `2` and `3` via `MixData.BaseOfUltimatePlants`; `Leader_UltimateGatling` handles proximity-based leader buffs.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Cherrybomber) providing explosive cherry shots and cherry-blast immunity
    public class SuperCherryShooter : Shooter
    {
        public virtual Bullet Shoot1();
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
    }

    // Ultimate tier (Gatling Cherrybomber)
    public class UltimateGatling : SuperCherryShooter
    {
        public virtual void Start();
        public virtual bool OnStarUp();    // Star evolution trigger (burst barrage mode)
        public void CheatShoot();
        public IEnumerator Shooting();     // Multi-shot explosive cherry volley coroutine
        public virtual Bullet Shoot1();    // Primary firing entry point
        public void CurseShoot();          // Secondary/cursed projectile firing routine
    }

    // Sub-species aerial variant (Gatling Cherrybomber + Blover = Cherrybomber Drone)
    public class UltimateGatlingBlover : Shooter
    {
        public float coordination { get; set; } // Attack-interval sync factor with plant beneath it

        public virtual void Awake();
        public virtual void Start();
        public virtual void PlantShootUpdate();
        public virtual Bullet Shoot1();
        public virtual void AttributeEvent();
        public void UpdateInterval();           // Recalculates firing interval from coordination
        public virtual void DieEventMustExecute(DieReason reason);
    }

    // Proximity synergy helper for Gatling Cherrybomber formations
    public class Leader_UltimateGatling
    {
        public static void UpdateLeaderBonus(int theColumn, int theRow);
        public static int CountNearbyGatlings(int theColumn, int theRow);
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Multi-Shot Explosive Cherry Barrage (`Shoot1`, `Shooting`):**
   * Fires a rapid volley of explosive cherry projectiles down its lane via `Shoot1()` / `Shooting()`, with each impact dealing heavy 3×3 splash damage.
   * `CurseShoot()` handles specialized/cursed volley firing, while `CheatShoot()` provides rapid-fire/override volley execution.
2. **Cherry-Blast Immunity (`SuperCherryShooter.TakeDamage`):**
   * Inherits `TakeDamage(...)` from `SuperCherryShooter`, granting immunity to cherry bomb explosions thrown or triggered by zombies.
3. **Star Evolution Burst (`OnStarUp`):**
   * Triggering `OnStarUp()` elevates Gatling Cherrybomber into its Star form, unleashing enhanced rapid-fire explosive barrages.
4. **Aerial Drone Sub-Species (`UltimateGatlingBlover`):**
   * Fusing with Blover converts it into **Cherrybomber Drone**, a floating unit that does not occupy the ground tile and dynamically synchronizes its attack interval (`coordination` / `UpdateInterval()`) with plants underneath it.
5. **Leader Proximity Bonus (`Leader_UltimateGatling`):**
   * `CountNearbyGatlings(int theColumn, int theRow)` and `UpdateLeaderBonus(int theColumn, int theRow)` evaluate neighboring Gatling units around a tile to apply formation-based bonuses.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
