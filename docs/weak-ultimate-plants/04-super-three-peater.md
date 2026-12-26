# Entity Anatomy: `SuperThreePeater` (Phoenix Threepeater)

* **AdvBuff Pair Index:** `04` (`AdvBuff 8` / `9` — Non-Shop Odyssey Line; `TravelAdvanture.SuperThreePeater`)
* **PlantType IDs:** `SuperThreePeater` (`919`) | Sub-Species: `FlyingThreePeater` (`962`) | SP Variants: `SuperThreePeater_sp` (`999`), `FlyingThreePeater_sp` (`5000`)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `SuperThreePeater`: `300` HP | `160` dmg | `1.5s` interval | `650` Sun | `90s` CD
  * `FlyingThreePeater` *(Phoenix Drone)*: `300` HP | `160` dmg | `3.0s` interval | `750` Sun | `90s` CD
  * `SuperThreePeater_sp` *(SP Phoenix Threepeater)*: `300` HP | `180` dmg | `1.5s` interval | `775` Sun | `90s` CD
  * `FlyingThreePeater_sp` *(SP Phoenix Drone)*: `300` HP | `180` dmg | `3.0s` interval | `875` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 8` (*Piercing Flame*):** Unlocks **Phoenix Drone** (`FlyingThreePeater`) sub-species. `Phoenix Threepeater` & `Phoenix Drone` shots pierce infinitely and trigger Enflamed explosions on impact *(also applies to SP variants)*.
  * **`AdvBuff 9` (*Melting Point*):** Raises global Enflamed damage bonus from `50%` → `150%`, and allows regular ignited projectiles to inflict the Enflamed debuff *(also applies to SP variants)*.
  * **`AdvBuff 7002` (*SP Evolution*):** Unlocks **SP Phoenix Threepeater** (`SuperThreePeater_sp`) and **SP Phoenix Drone** (`FlyingThreePeater_sp`) — upgrade in-place with `Jalapeno`.
  * **2-Plant Synergy (`AdvBuff 3010`):** Paired with `UltimateStarTorch` (*Infernal Sparkwood*) — SP Phoenix Threepeater & Drone shots split across all lanes when passing through Infernal Sparkwood.
* **Evolution Recipe (`BaseOfUltimatePlants`):** `AshThreePeater` (`ThreePeater` + `2 × Jalapeno`) + `Jalapeno` (Base seeds: `ThreePeater` + `3 × Jalapeno`; `+ Blover` for `FlyingThreePeater`; `+ Jalapeno` for SP).
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `ThreePeater` $\rightarrow$ `SuperThreePeater` $\rightarrow$ `SuperThreePeater_sp` $\rightarrow$ `FlyingThreePeater_sp` *(and sibling `ThreePeater` $\rightarrow$ `FlyingThreePeater`)*
* **Sub-Species & SP Classes:** `FlyingThreePeater`, `SuperThreePeater_sp`, `FlyingThreePeater_sp`

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Threepeater) providing 3-lane projectile spawning
    public class ThreePeater : Shooter
    {
        public virtual Bullet Shoot1();
        public virtual Bullet ShootPea(Vector3 position, int row, BulletMoveWay moveWay);
        public virtual void ConfigureThreePeaterBullet(Bullet bullet);
        public void CancelExtraBullet();
        public void ExtraBullet();
        public virtual GameObject SearchZombie();
        public virtual BulletType GetBulletType();
    }

    // Primary Weak-Ultimate tier (Phoenix Threepeater)
    public class SuperThreePeater : ThreePeater
    {
        public virtual BulletType GetBulletType();     // Returns Phoenix flaming pea bullet type
        public virtual void DieEvent(DieReason reason); // Full-board Jalapeno deathrattle
        public virtual Bullet Shoot1();                // 3-lane flaming volley
    }

    // Sub-species aerial variant (Phoenix Threepeater + Blover = Phoenix Drone; unlocked by AdvBuff 8)
    public class FlyingThreePeater : ThreePeater
    {
        public virtual void Start();
        public virtual Bullet Shoot1();
        public void ShootUpper(float X, float Y, int row); // Upper-lane drone shot
        public void ShootLower(float X, float Y, int row); // Lower-lane drone shot
        public void ExtraBullet();
        public virtual BulletType GetBulletType();
        public virtual void DieEvent(DieReason reason);
        public virtual void DieEventMustExecute(DieReason reason);
    }

    // SP Evolution tier (SuperThreePeater + Jalapeno = SP Phoenix Threepeater; unlocked by AdvBuff 7002)
    public class SuperThreePeater_sp : SuperThreePeater
    {
        public virtual void Start();
        public virtual void Zhnahou8();                // On-entry battlecry (战吼) trigger
        public virtual void DieEvent(DieReason reason);
        public virtual Bullet Shoot1();                // Primary enhanced SP volley
        public virtual Bullet Shoot2();                // Secondary SP fire burst
        public void Shoot(int row);                    // Per-lane projectile helper
        public virtual GameObject SearchZombie();
    }

    // SP Drone variant (SP Phoenix Threepeater + Blover = SP Phoenix Drone; unlocked by AdvBuff 7002)
    public class FlyingThreePeater_sp : SuperThreePeater_sp
    {
        public virtual void DieEventMustExecute(DieReason reason);
        public virtual void Zhnahou8();                // On-entry battlecry (战吼) trigger
        public virtual void DieEvent(DieReason reason);
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Triple-Lane Phoenix Volley & Enflamed Debuff (`Shoot1`, `GetBulletType`):**
   * Fires 3-lane Phoenix flaming peas (`160` base dmg, `180` on SP) that apply **Enflamed** (baseline `+50%` vulnerability to non-Cryo damage; detonates in a 3×3 blast on death and spreads Enflamed).
   * With **`AdvBuff 8` (*Piercing Flame*)**, projectiles gain infinite pierce and detonate Enflamed explosions on each hit.
   * With **`AdvBuff 9` (*Melting Point*)**, the global Enflamed damage multiplier jumps from `+50%` → `+150%`, and standard torch-ignited projectiles also inflict Enflamed.
2. **Full-Board Jalapeno Deathrattle (`DieEvent`, `DieEventMustExecute`):**
   * When destroyed or removed, `DieEvent(DieReason)` triggers a full-lawn Jalapeno flame wave, clearing chill/freeze across all lanes.
   * Aerial variants (`FlyingThreePeater` and `FlyingThreePeater_sp`) also override `DieEventMustExecute(DieReason)` to clean up flight/tile-layer state unconditionally.
3. **Aerial Sub-Species (`FlyingThreePeater` — Phoenix Drone):**
   * Unlocked via **`AdvBuff 8`** and fused with `Blover`. Floats above ground plants without occupying the ground slot and fires lane-split volleys through `ShootUpper(...)` / `ShootLower(...)` / `ExtraBullet()`.
4. **SP Evolution & Entry Battlecry (`SuperThreePeater_sp`, `FlyingThreePeater_sp`, `Zhnahou8`):**
   * Unlocked via **`AdvBuff 7002`** by applying `Jalapeno` onto `SuperThreePeater` (or `FlyingThreePeater`).
   * Inherits both `AdvBuff 8` and `AdvBuff 9`, adds an on-entry battlecry (`Zhnahou8()`), raises base projectile damage to `180`, exposes multi-row `Shoot(int row)` / `Shoot2()` routines, and unlocks 2-plant Synergy **`AdvBuff 3010`** with `UltimateStarTorch`.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Weak-Ultimate modifiers and SP unlock via Lawnf.TravelAdvanced
bool hasPiercingFlame = Lawnf.TravelAdvanced((AdvBuff)8);
bool hasMeltingPoint  = Lawnf.TravelAdvanced((AdvBuff)9);
bool hasSpEvolution   = Lawnf.TravelAdvanced((AdvBuff)7002);

// Detect any member of the Phoenix Threepeater family
bool isPhoenixFamily = plant.thePlantType is PlantType.SuperThreePeater
    or PlantType.FlyingThreePeater
    or PlantType.SuperThreePeater_sp
    or PlantType.FlyingThreePeater_sp;
```

* **Key Harmony Hook Targets:** `SuperThreePeater.Shoot1`, `SuperThreePeater.DieEvent`, `FlyingThreePeater.Shoot1`, `SuperThreePeater_sp.Zhnahou8`, `SuperThreePeater_sp.Shoot2`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
