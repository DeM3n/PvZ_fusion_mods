# Entity Anatomy: `UltimateMagnet` (Tesla Magnet)

* **AdvBuff Pair Index:** `13` (`AdvBuff 26` / `27` — Non-Shop Odyssey Line)
* **PlantType IDs:** `UltimateMagnet` (`944`, *Tesla Magnet*) | Sub-Species: `UltimateSunMagnet` (`974`, *Dyson Magnet*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `UltimateMagnet` *(Tesla Magnet)*: `300` HP | `300` dmg | `0` attackInterval *(driven by tick/orbit cycle)* | `375` Sun | `50s` CD
  * `UltimateSunMagnet` *(Dyson Magnet)*: `300` HP | `0` dmg | `25s` produceInterval | `275` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 26` (*Flux Drive*):** Unlocks **Dyson Magnet** (`UltimateSunMagnet`) sub-species. For `Tesla Magnet`: Attack Range `×2`. For `Dyson Magnet`: Metal Production CD halved (`25s` → `12.5s`).
  * **`AdvBuff 27` (*Magnetomania*):** For `Tesla Magnet`: Absorbs `3` Metal Objects at once, and deals `×3` damage to **Giga Trident-nut Zombies** or **Giga Football-nut Zombies**. For `Dyson Magnet`: Heal amount `×3`, and extra Metal Object production limit scales from `3 + (n/m)/4` → `3 + (n/m)/3`.
* **Evolution Recipe (`BaseOfUltimatePlants`):** `CherryMagnet` + `LanternMagnet` *(Cherry-magnet + Lumina Magnet)* (Base seeds: `2 × Magnetshroom` + `CherryBomb` + `Plantern`; `+ SunFlower` for `UltimateSunMagnet`).
* **Inheritance Chain:** `Plant` $\rightarrow$ `Magnetshroom` $\rightarrow$ `LanternMagnet` $\rightarrow$ `UltimateMagnet` *(and sibling `Plant` $\rightarrow$ `Magnetshroom` $\rightarrow$ `SunMagnetShroom` $\rightarrow$ `UltimateSunMagnet`)*
* **Sub-Species Classes:** `UltimateSunMagnet` *(Dyson Magnet)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Lumina Magnet) linking Plantern Lumos scaling to Magnet-shroom attraction
    public class LanternMagnet : Magnetshroom
    {
        public ParticleSystem lightShine { get; set; }                  // Plantern Lumos visual aura

        public virtual void Awake();
        public virtual void MagnetUpdate();                             // Base magnetic pull update loop
        public virtual void SetRange();                                 // Computes Lumos-scaled attraction range
        public virtual Bucket AttrackItem(GameObject item, int theRow); // Pulls a metal item / bucket into magnetic hold
    }

    // Primary Weak-Ultimate tier (Tesla Magnet)
    public class UltimateMagnet : LanternMagnet
    {
        public float period { get; set; }                               // Orbit / magnetic attack cycle period
        public List<AttrackedBucket> buckets { get; set; }              // Actively attracted & orbiting metal objects
        public List<AttrackedBucket> bullets { get; set; }              // Queued metal objects promoted to launched projectiles

        public virtual void SetRange();                                 // Sets attack/attraction radius (×2 with AdvBuff 26)
        public virtual void SearchZombieWithIron();                     // Scans in-range zombies for strippable metal gear
        public virtual bool MoreAttrack(Zombie zombie);                 // Checks multi-pull eligibility (up to 3 metals with AdvBuff 27)
        public void BucketsUpdate(float dt);                            // Updates orbiting buckets & transitions them to bullets
        public void AddToBullets(AttrackedBucket bucket);               // Promotes an absorbed metal object into the projectile queue
        public void Shoot(AttrackedBucket bucket);                      // Launches a metal projectile (×3 dmg vs Giga Trident-nut / Giga Football-nut with AdvBuff 27)
        public void ShootingAttrackVoid();                              // Handles firing/fallback attack behavior when firing attracted metal
        public virtual Bucket AttrackItem(GameObject item, int theRow); // Intercepts/absorbs metal objects into buckets
        public virtual void AttributeEvent();                           // Recalculates runtime attributes when Lumos / AdvBuff state updates
        public virtual void DieEventMustExecute(DieReason reason);      // Guaranteed cleanup of tracked buckets/bullets on death or replacement
        public virtual void Tick(float dt);                             // Per-frame tick driving BucketsUpdate and magnetic search cadence
    }

    // Sub-species solar-magnetic support variant (Tesla Magnet + Sunflower = Dyson Magnet; unlocked by AdvBuff 26)
    // Note: Inherits from SunMagnetShroom rather than LanternMagnet / UltimateMagnet.
    public class UltimateSunMagnet : SunMagnetShroom
    {
        public virtual void Tick(float dt);                             // Per-frame tick driving metal production cooldown (halved with AdvBuff 26)
        public virtual void AttributeEvent();                           // Re-evaluates production CD, heal multiplier, and metal cap
        public virtual void AnimProduce();                              // Animation callback spawning Metal Objects up to (3 + (n/m)/4) or (3 + (n/m)/3)
        public IEnumerator SunRepair();                                 // Coroutine repairing/healing allied plants (heal ×3 with AdvBuff 27)
        public bool _SunRepair_b__3_0(Plant a);                         // Compiler-generated predicate filtering eligible heal targets in SunRepair()
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Lumos-Scaled Range & Magnetic Pull (`LanternMagnet`, `UltimateMagnet`: `SetRange`, `SearchZombieWithIron`, `MoreAttrack`, `AttrackItem`):**
   * `UltimateMagnet` extends `LanternMagnet`, inheriting Plantern-driven illumination (`lightShine`) and Lumos-responsive range calculations via `SetRange()` and `AttributeEvent()`.
   * During `Tick(float)`, `SearchZombieWithIron()` scans eligible metal-bearing zombies in range, `MoreAttrack(Zombie)` controls simultaneous multi-object attraction, and `AttrackItem(GameObject, int)` registers captured metal objects into `buckets` (`List<AttrackedBucket>`).
   * **`AdvBuff 26` (*Flux Drive*)** doubles `Tesla Magnet`'s attack range (`×2`) inside `SetRange()`.
   * **`AdvBuff 27` (*Magnetomania*)** raises absorption capacity to **3 Metal Objects at once** per pull cycle via `MoreAttrack(Zombie)` / `SearchZombieWithIron()`.
2. **Metal Orbit-to-Projectile Pipeline & Anti-Giga-Nut Burst (`buckets`, `bullets`, `BucketsUpdate`, `AddToBullets`, `Shoot`, `ShootingAttrackVoid`):**
   * Rather than simply discarding absorbed iron on a long cooldown, `UltimateMagnet` drives an active cycle timed by `period`: `BucketsUpdate(float)` manages absorbed items in `buckets`, promotes them through `AddToBullets(AttrackedBucket)` into `bullets`, and fires them back at zombies via `Shoot(AttrackedBucket)` / `ShootingAttrackVoid()` (`300` base damage).
   * **`AdvBuff 27` (*Magnetomania*)** triples `Shoot(AttrackedBucket)` damage (`×3`) specifically against **Giga Trident-nut Zombies** and **Giga Football-nut Zombies**, turning `Tesla Magnet` into a dedicated anti-heavy counter.
   * `DieEventMustExecute(DieReason)` guarantees that any in-flight or orbiting `AttrackedBucket` instances are cleanly released if the plant is eaten, shoveled, or upgraded.
3. **Dyson Magnet Sub-Species — Metal Production & Plant Repair (`UltimateSunMagnet`: `AnimProduce`, `SunRepair`, `AttributeEvent`):**
   * Unlocked by **`AdvBuff 26` (*Flux Drive*)** by adding `SunFlower` to the line (`275` Sun, `300` HP, `25s` base `produceInterval`).
   * Unlike `UltimateMagnet`, `UltimateSunMagnet` subclasses `SunMagnetShroom` (a sibling branch under `Magnetshroom`) rather than `LanternMagnet`. It focuses on economy and sustain rather than direct projectile damage (`attackDamage = 0`).
   * `AnimProduce()` periodically generates Metal Objects on the lawn to feed magnetic setups, while `SunRepair()` (filtering targets via `_SunRepair_b__3_0(Plant)`) heals nearby allied plants.
   * **`AdvBuff 26` (*Flux Drive*)** halves `Dyson Magnet`'s metal production cooldown (`25s` → `12.5s`).
   * **`AdvBuff 27` (*Magnetomania*)** triples `SunRepair()` healing (`×3`) and raises the extra Metal Object production limit from `3 + (n/m)/4` → `3 + (n/m)/3` (scaling with the Magnetic System ratio per Dyson Magnet).
4. **Related Special `AdvBuff` Note (`AdvBuff 12034` — *Transmutation*):**
   * Outside the primary `26`/`27` pair, `UltimateMagnet` (`944`) is also paired with special modifier **`AdvBuff 12034`** (*Transmutation*: gains iron items from zombies on every pull, even if they carry none), which directly fuels `buckets` / `Shoot(AttrackedBucket)` throughput on non-metal waves.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Tesla / Dyson Magnet Odyssey modifiers
bool hasFluxDrive    = Lawnf.TravelAdvanced((AdvBuff)26);
bool hasMagnetomania = Lawnf.TravelAdvanced((AdvBuff)27);

// Distinguish Tesla Magnet vs Dyson Magnet
// Important: UltimateSunMagnet inherits SunMagnetShroom, NOT UltimateMagnet!
if (plant.thePlantType == PlantType.UltimateMagnet)
{
    var tesla = plant.TryCast<UltimateMagnet>();
    // Inspect tesla.period, tesla.buckets.Count, tesla.bullets.Count
}
else if (plant.thePlantType == PlantType.UltimateSunMagnet)
{
    var dyson = plant.TryCast<UltimateSunMagnet>();
    // Hook AnimProduce / SunRepair / AttributeEvent
}
```

* **Key Harmony Hook Targets:** `UltimateMagnet.SetRange`, `UltimateMagnet.SearchZombieWithIron`, `UltimateMagnet.MoreAttrack`, `UltimateMagnet.BucketsUpdate`, `UltimateMagnet.Shoot`, `UltimateMagnet.AttributeEvent`, `UltimateSunMagnet.AnimProduce`, `UltimateSunMagnet.SunRepair`, `UltimateSunMagnet.AttributeEvent`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
