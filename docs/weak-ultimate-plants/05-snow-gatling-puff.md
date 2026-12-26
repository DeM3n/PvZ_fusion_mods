# Entity Anatomy: `SnowGatlingPuff` (Gatling Icicle-shroom)

* **AdvBuff Pair Index:** `05` (`AdvBuff 10` / `11` — Non-Shop Odyssey Line)
* **PlantType IDs:** `SnowGatlingPuff` (`908`) | Sub-Species: `SunGatlingPuff` (`929`) | SP Variants: `UltimateSnowGatlingPuff` (`987`), `UltimateSunGatlingPuff` (`988`)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `SnowGatlingPuff` *(Gatling Icicle-shroom)*: `300` HP | `20` dmg | `1.5s` interval | `175` Sun | `30s` CD
  * `SunGatlingPuff` *(Gatling Sunburst-shroom)*: `300` HP | `20` dmg | `1.5s` interval | `150` Sun | `50s` CD
  * `UltimateSnowGatlingPuff` *(SP Gatling Icicle-shroom)*: `300` HP | `40` dmg | `1.5s` interval | `200` Sun | `30s` CD
  * `UltimateSunGatlingPuff` *(SP Gatling Sunburst-shroom)*: `300` HP | `40` dmg | `1.5s` interval | `200` Sun | `30s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 10` (*Shattershot*):** `Gatling Icicle-shroom` & `Gatling Sunburst-shroom` icicles pierce infinitely and split into two diagonal icicles upon impact for the first `5` hits *(also applies to SP variants)*.
  * **`AdvBuff 11` (*Icebreaker*):** Unlocks **Gatling Sunburst-shroom** (`SunGatlingPuff`) sub-species. Raises `Gatling Icicle-shroom` damage multiplier against Frozen or Chill-immune zombies from `4×` → `12×` *(also applies to SP variants)*.
  * **`AdvBuff 7003` (*SP Evolution*):** Unlocks **SP Gatling Icicle-shroom** (`UltimateSnowGatlingPuff`) and **SP Gatling Sunburst-shroom** (`UltimateSunGatlingPuff`) — upgrade in-place with `Peashooter`.
  * **2-Plant Synergy (`AdvBuff 3008` — *Little Miracle*):** Paired with `UltimateMelonPuff` (*Litter-pult*) — when planted on the same tile as `SP Gatling Icicle-shroom`, the latter's projectiles split one additional time and both plants' normal and special projectiles inherit properties from each other's shots.
* **Evolution Recipe (`BaseOfUltimatePlants`):**
  * `SnowGatlingPuff` (`908`): `4 × Peashooter` + `IceShroom` + `SmallPuff`
  * `SunGatlingPuff` (`929`): `4 × Peashooter` + `IceShroom` + `SmallPuff` + `SunFlower` *(unlocked by `AdvBuff 11`)*
  * `UltimateSnowGatlingPuff` (`987`): `5 × Peashooter` + `IceShroom` + `SmallPuff` *(upgrade `SnowGatlingPuff` with `Peashooter`; unlocked by `AdvBuff 7003`)*
  * `UltimateSunGatlingPuff` (`988`): `5 × Peashooter` + `IceShroom` + `SunFlower` + `SmallPuff` *(upgrade `SunGatlingPuff` with `Peashooter`; unlocked by `AdvBuff 7003`)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `PeaSmallPuff` $\rightarrow$ `IcePuff` $\rightarrow$ `SnowGatlingPuff` *(sibling `Shooter` $\rightarrow$ `SunGatlingPuff`; SP branch `Shooter` $\rightarrow$ `UltimateSnowGatlingPuff` $\rightarrow$ `UltimateSunGatlingPuff`)*
* **Sub-Species & SP Classes:** `SunGatlingPuff`, `UltimateSnowGatlingPuff`, `UltimateSunGatlingPuff`

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Icicle-shroom) inheriting SmallPuff / PeaSmallPuff stacking framework
    public class IcePuff : PeaSmallPuff
    {
        public virtual Bullet Shoot1();
    }

    // Primary Weak-Ultimate tier (Gatling Icicle-shroom)
    public class SnowGatlingPuff : IcePuff
    {
        public bool skin { get; set; }                 // Skin / cosmetic variant state flag

        public virtual Bullet Shoot1();                // Rapid-fire icicle burst volley
    }

    // Sub-species variant (Gatling Sunburst-shroom; unlocked by AdvBuff 11)
    public class SunGatlingPuff : Shooter
    {
        public virtual Bullet Shoot1();                // Sun-infused icicle burst volley
    }

    // SP Evolution tier (SnowGatlingPuff + Peashooter = SP Gatling Icicle-shroom; unlocked by AdvBuff 7003)
    public class UltimateSnowGatlingPuff : Shooter
    {
        public virtual BulletType GetBulletType();     // Selects SP icicle bullet type (synergy/buff-aware)
        public virtual Bullet Shoot2();                // Secondary / special SP volley animation hook
        public bool CheckBuff();                       // Evaluates active AdvBuff / synergy state for SP shots
    }

    // SP Sub-species variant (SunGatlingPuff + Peashooter = SP Gatling Sunburst-shroom; unlocked by AdvBuff 7003)
    public class UltimateSunGatlingPuff : UltimateSnowGatlingPuff
    {
        public virtual BulletType GetBulletType();     // Overrides projectile type for SP Sunburst variant
        public virtual Bullet Shoot2();                // Secondary / special SP Sunburst volley
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Rapid-Fire Icicle Volley & Puff-Shroom Heritage (`IcePuff`, `SnowGatlingPuff.Shoot1`, `skin`):**
   * `SnowGatlingPuff` extends `IcePuff : PeaSmallPuff`, inheriting the Puff-shroom multi-plant tile-stacking framework while overriding `Shoot1()` to fire rapid-fire icicle volleys (`20` base dmg every `1.5s`) that deal `4×` baseline bonus damage to Frozen or Chill-immune zombies.
   * Exposes the `skin` boolean property to track alternate cosmetic/skin states on the primary Gatling Icicle-shroom entity.
2. **Piercing & Diagonal Shatter Splitting (`AdvBuff 10` — *Shattershot*):**
   * Upgrades icicles fired by both `SnowGatlingPuff` and `SunGatlingPuff` (plus their SP evolutions) to pierce infinitely and split into two diagonal icicles on each of their first `5` hits, turning single-lane rapid-fire bursts into multi-lane crowd-clearing barrages.
3. **Frozen/Immune Execution Scaling & Sunburst Sub-Species (`AdvBuff 11` — *Icebreaker*, `SunGatlingPuff`):**
   * Multiplies `Gatling Icicle-shroom` (and `SP Gatling Icicle-shroom`) damage against Frozen or Chill-immune zombies from `4×` → `12×`.
   * Unlocks **`SunGatlingPuff`** (`929`, *Gatling Sunburst-shroom*), which branches directly from `Shooter` with its own `Shoot1()` override (`20` base dmg, `1.5s` interval, `150` Sun, `50s` CD) and incorporates `SunFlower` into the fusion recipe for solar utility alongside rapid-fire bursts.
4. **SP Evolution & Shared-Tile Synergy (`AdvBuff 7003`, `AdvBuff 3008`, `UltimateSnowGatlingPuff`, `UltimateSunGatlingPuff`):**
   * Unlocked via **`AdvBuff 7003`** by applying `Peashooter` onto `SnowGatlingPuff` or `SunGatlingPuff`. Both SP classes sit on a dedicated `Shooter` $\rightarrow$ `UltimateSnowGatlingPuff` $\rightarrow$ `UltimateSunGatlingPuff` hierarchy, doubling base projectile damage from `20` → `40` (`200` Sun, `30s` CD) while inheriting both `AdvBuff 10` and `AdvBuff 11`.
   * `UltimateSnowGatlingPuff` adds `GetBulletType()`, `Shoot2()`, and `CheckBuff()` (with `UltimateSunGatlingPuff` overriding `GetBulletType()` and `Shoot2()`).
   * With 2-Plant Synergy **`AdvBuff 3008` (*Little Miracle*)**, stacking `UltimateMelonPuff` (*Litter-pult*) and `UltimateSnowGatlingPuff` on the same tile grants `+1` extra projectile split to `SP Gatling Icicle-shroom` and cross-inherits normal and special projectile properties between both plants.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Weak-Ultimate modifiers, SP unlock, and 2-plant synergy via Lawnf.TravelAdvanced
bool hasShattershot   = Lawnf.TravelAdvanced((AdvBuff)10);
bool hasIcebreaker    = Lawnf.TravelAdvanced((AdvBuff)11);
bool hasSpEvolution   = Lawnf.TravelAdvanced((AdvBuff)7003);
bool hasLittleMiracle = Lawnf.TravelAdvanced((AdvBuff)3008);

// Detect any member of the Gatling Icicle-shroom family
bool isSnowGatlingFamily = plant.thePlantType is PlantType.SnowGatlingPuff
    or PlantType.SunGatlingPuff
    or PlantType.UltimateSnowGatlingPuff
    or PlantType.UltimateSunGatlingPuff;
```

* **Key Harmony Hook Targets:** `SnowGatlingPuff.Shoot1`, `SunGatlingPuff.Shoot1`, `UltimateSnowGatlingPuff.GetBulletType`, `UltimateSnowGatlingPuff.Shoot2`, `UltimateSnowGatlingPuff.CheckBuff`, `UltimateSunGatlingPuff.Shoot2`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
