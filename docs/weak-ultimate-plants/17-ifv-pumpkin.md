# Entity Anatomy: `IFVPumpkin` (Multi-function Pumpkin / Omni Pumpkin)

* **AdvBuff Pair Index:** `17` (`AdvBuff 34` / `35` — Non-Shop Odyssey Line; `TravelAdvanture.IFVPumpkin`)
* **PlantType IDs:** `IFVPumpkin` (`935`) | Sub-Species: `IFVStar` (`976`, *Multi-function Starfruit*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `IFVPumpkin` *(Multi-function / Omni Pumpkin)*: `8,000` HP | `0` attack dmg | `325` Sun | `50s` CD
  * `IFVStar` *(Multi-function Starfruit)*: `300` HP | `160` dmg | `1.5s` interval | `325` Sun | `7.5s` CD
* **Travel Mode Modifiers (`AdvBuff`, Game v4.1):**
  * **`AdvBuff 34` (*Magnetic Shield*):**
    * `Multi-function Pumpkin`, `Ultimate Laser Pumpkin` (`UltimatePumpkin`), and `Ultimate Magnet-boom Pumpkin` (`CherryUltimatePumpkin`): On entry, grants all plants in the connected Magnetic System a shield equal to **`30 × magnetCount`** *(rebalanced from `100 ×` in earlier versions)*.
    * `Multi-function Starfruit` (`IFVStar`): On entry, grants connected Magnetic System plants **`+0.5%` Attack per `magnetCount`**.
  * **`AdvBuff 35` (*Mag-Tech*):**
    * `Multi-function Pumpkin`, `Ultimate Laser Pumpkin`, `Ultimate Magnet-boom Pumpkin`, and `Multi-function Starfruit` each **count twice (`2×`)** toward the Magnetic System plant count (`magnetCount`).
* **Evolution Recipe (`BaseOfUltimatePlants`):** `MagnetPumpkin` + `Magnetshroom` (Base seeds: `Pumpkin` + `2 × Magnetshroom`; `+ StarFruit` for `IFVStar`).
* **Inheritance Chain:** `Plant` $\rightarrow$ `WallNut` $\rightarrow$ `Pumpkin` $\rightarrow$ `IFVPumpkin` *(sub-species `IFVStar` inherits `StarFruit`)*
* **Sub-Species & Cross-Line Sharing:** `IFVStar` *(Multi-function Starfruit)*; in Game v4.1, `UltimatePumpkin` and `CherryUltimatePumpkin` natively share both `AdvBuff 34` and `AdvBuff 35`.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Pumpkin protective shell)
    public class Pumpkin : WallNut
    {
    }

    // Primary Weak-Ultimate tier (Multi-function Pumpkin / Omni Pumpkin)
    public class IFVPumpkin : Pumpkin
    {
        public bool temp { get; set; }                  // Internal transient state flag

        public virtual void Tick(float dt);             // Periodic metal-heal / utility upkeep
        public virtual void Start();                    // Entry hook (triggers GiveMagnetShield if AdvBuff 34 active)
        public static void GiveMagnetShield(Plant source); // Grants connected Magnetic System shield scaling with magnetCount
        public virtual void DieEventMustExecute(DieReason reason); // Unconditional Magnetic System cleanup on removal
    }

    // Sub-species variant (Multi-function Pumpkin + Starfruit = Multi-function Starfruit)
    public class IFVStar : StarFruit
    {
        public virtual void Start();                    // Entry hook (applies +0.5% Attack per magnetCount with AdvBuff 34)
        public virtual void SetBullet(Transform _transform, BulletMoveWay theMovingWay); // Multi-type star projectile volley
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **All-in-One Magnetic Defensive Shell (`IFVPumpkin`, `Tick`, `Start`):**
   * `8,000` HP protective Pumpkin shell combining Magnet Pumpkin's iron-object consumption/self-healing, Jack-in-the-Box explosion immunity (protecting the plant inside), halving cherry-bomb damage, and early Digger Zombie surfacing.
   * Connects directly into the global **`MagnetSystem`** network (`MagnetSystem.systems` / `MagnetSystem.MagnetSystemUpdate`).
2. **Static Magnetic Entry Shield (`GiveMagnetShield(Plant source)` — `AdvBuff 34`):**
   * Exposes a `public static void GiveMagnetShield(Plant source)` helper invoked from `Start()` when **`AdvBuff 34` (*Magnetic Shield*)** is active, distributing shields across every plant in `source`'s connected Magnetic System (`30 × magnetCount` in Game v4.1).
   * Because it is `static` and accepts any `Plant source`, it is reused directly across `IFVPumpkin`, `UltimatePumpkin`, and `CherryUltimatePumpkin`.
3. **Magnetic System Double-Count (`AdvBuff 35` — *Mag-Tech*):**
   * When **`AdvBuff 35`** is active, `MagnetSystem.MagnetSystemUpdate()` counts each `IFVPumpkin`, `IFVStar`, `UltimatePumpkin`, and `CherryUltimatePumpkin` as **2 magnetic plants**, accelerating magnetic scaling for Astrofruit (`UltimateStar`), Charmatron (`UltimateHypno`), and shield/attack entry procs.
4. **Multi-Function Starfruit Sub-Species (`IFVStar`):**
   * Fused by combining `IFVPumpkin` with `StarFruit` (`325` Sun, `160` base dmg, `1.5s` interval).
   * Inherits `StarFruit` rather than `Pumpkin`, overrides `SetBullet(...)` for enhanced multi-variant star volleys, counts as `2` in Magnetic Systems under `AdvBuff 35`, and grants connected Magnetic System plants `+0.5%` Attack per `magnetCount` on entry under `AdvBuff 34`.
   * *Note:* `IFVBlover` (`961`) is **not** a sub-species of `IFVPumpkin` — it is `IFVIronPuff`'s aerial sub-species (*Buck-strike Squadron*, Index `12`, `AdvBuff 24`/`25`).

---

## 3. Modding Snippets & Hook Targets

```csharp
// Exact AdvBuff IDs verified from Game v4.1 runtime dump
bool hasMagneticShield = Lawnf.TravelAdvanced((AdvBuff)34);
bool hasMagTech        = Lawnf.TravelAdvanced((AdvBuff)35);

// Trigger Omni Pumpkin's magnetic shield manually for any Magnetic System member
if (hasMagneticShield && plant != null && !plant.dying)
{
    IFVPumpkin.GiveMagnetShield(plant);
}
```

* **Key Harmony Hook Targets:** `IFVPumpkin.Start`, `IFVPumpkin.GiveMagnetShield`, `IFVPumpkin.Tick`, `IFVStar.Start`, `IFVStar.SetBullet`, `MagnetSystem.MagnetSystemUpdate`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
