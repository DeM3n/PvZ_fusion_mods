# Entity Anatomy: `ObsidianSpike` (Obsidian Spikerock)

* **AdvBuff Pair Index:** `03` (`AdvBuff 6` / `7` — Non-Shop Odyssey Line)
* **PlantType IDs:** `ObsidianSpike` (`906`) | Sub-Species: `ObsidianWallNut` (`931`, *Obsidian Spike-nut*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `ObsidianSpike` *(Obsidian Spikerock / Spikesidian)*: `8,000` HP | `300` base attack dmg (`1s` interval) | `650` Sun | `50s` CD
  * `ObsidianWallNut` *(Obsidian Spike-nut)*: `16,000` HP | `0` base attack dmg *(thorn counter-damage via `OnEat` / `GetDamage`)* | `575` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 6` (*Path of Pain*):** Unlocks **Obsidian Spike-nut** (`ObsidianWallNut`) sub-species. Multiplies damage of both `Obsidian Spikerock` and `Obsidian Spike-nut` by `5×`.
  * **`AdvBuff 7` (*Skin of Steel*):** Grants `95%` DMG Reduction to both `Obsidian Spikerock` and `Obsidian Spike-nut`.
* **Evolution Recipe (`BaseOfUltimatePlants`):** `Spikeicicle` (`IceShroom` + `SpikeRock`) + `Hearthrock` (`Jalapeno` + `SpikeRock`) = `ObsidianSpike` (Base seeds: `IceShroom (10)` + `Jalapeno (16)` + `2 × SpikeRock (1060)`; `+ WallNut (3)` for `ObsidianWallNut`).
* **Inheritance Chain:**
  * `ObsidianSpike`: `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Caltrop` $\rightarrow$ `SpikeRock` $\rightarrow$ `ObsidianSpike`
  * `ObsidianWallNut`: `Plant` $\rightarrow$ `WallNut` $\rightarrow$ `ObsidianWallNut`
* **Sub-Species Classes:** `ObsidianWallNut` *(Obsidian Spike-nut)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Spikerock) providing walkable spike attacks and vehicle/smash durability handling
    public class SpikeRock : Caltrop
    {
        public virtual void FixedUpdate();                                      // Per-tick spike attack & ground collision loop
        public virtual void OnAttack(Zombie zombie);                            // Deals ground-spike damage to zombies on tile
        public UniTask Blood(Zombie zombie);                                    // Async hit-feedback effect on struck zombies
        public void SpriteUpdate();                                             // Updates spike visual damage stage sprites
        public virtual void KillCar();                                          // Pops Zomboni / Catapult vehicles passing over tile
        public virtual void Crashed(int type, int soundID, Zombie zombie);      // Handles vehicle / Gargantuar crush impact
    }

    // Primary Weak-Ultimate tier (Obsidian Spikerock / Spikesidian)
    public class ObsidianSpike : SpikeRock
    {
        public virtual void Awake();                                            // Initializes 8,000 HP pool, resistances, and passive state
        public virtual void AttributeEvent();                                   // Periodic passive regeneration / attribute upkeep tick
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix); // Applies damage mitigation (including AdvBuff 7 95% DR)
        public virtual void OnAttack(Zombie zombie);                            // Executes Obsidian spike hits (5x damage under AdvBuff 6)
    }

    // Sub-species defensive tank/thorn variant (ObsidianSpike + WallNut = Obsidian Spike-nut; unlocked by AdvBuff 6)
    public class ObsidianWallNut : WallNut
    {
        public int LimDamage { get; }                                           // Per-instance incoming damage cap (1,000 max per hit)

        public virtual void Awake();                                            // Initializes 16,000 HP wall stats & instant-kill immunity
        public virtual void AttributeEvent();                                   // Periodic passive self-healing tick
        public virtual int GetDamage(int damage);                               // Computes scaled damage values (thorn/mitigation evaluation)
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix); // Enforces LimDamage cap + AdvBuff 7 95% DMG Reduction
        public virtual bool OnEat(Zombie zombie);                               // Reflects thorn damage onto biting zombies (5x under AdvBuff 6)
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Ground-Spike DPS & Vehicle Suppression (`ObsidianSpike.OnAttack`, `SpikeRock.KillCar`, `SpikeRock.Crashed`):**
   * `ObsidianSpike` inherits `SpikeRock : Caltrop`, remaining a walkable ground hazard that pops wheeled vehicles via `KillCar()`, survives crush events via `Crashed(...)`, and strikes zombies standing on its tile inside `OnAttack(Zombie)` using its `300` base attack stat (`1s` interval in Game v4.1 `PlantData_Default`).
   * **`AdvBuff 6` (*Path of Pain*)** multiplies `ObsidianSpike`'s damage output by `5×` inside `OnAttack(Zombie)` while also unlocking the `ObsidianWallNut` sub-species fusion.
2. **Passive Regeneration & High-DR Durability (`AttributeEvent`, `TakeDamage`):**
   * Both `ObsidianSpike` (`8,000` HP) and `ObsidianWallNut` (`16,000` HP) override `AttributeEvent()` for periodic passive self-healing (regenerating HP on a fixed interval without external healers) and override `TakeDamage(...)` to filter incoming damage.
   * **`AdvBuff 7` (*Skin of Steel*)** injects **`95%` DMG Reduction** into `TakeDamage(...)` on both `ObsidianSpike` and `ObsidianWallNut`, drastically reducing chip damage from high-wave Odyssey zombies and bosses.
3. **Obsidian Spike-nut Sub-Species & Damage Cap Architecture (`ObsidianWallNut`):**
   * Unlocked by **`AdvBuff 6`** and fused with `WallNut` (`575` Sun, `16,000` HP). Unlike sub-species that inherit directly from their parent Weak-Ultimate class, `ObsidianWallNut` inherits from **`WallNut`** so it physically blocks zombies and intercepts bite callbacks via `OnEat(Zombie)`.
   * **`LimDamage` + `TakeDamage` Stacking:** Exposes `LimDamage` to cap any single incoming hit (e.g., `1,000` per damage instance), preventing single-hit nukes or heavy Gargantuar/boss smashes from deleting it; combined with **`AdvBuff 7` (*Skin of Steel*, `95%` DR)**, even capped hits are reduced to minimal actual HP loss.
   * **Thorn Counter-Attack (`OnEat`, `GetDamage`):** Has `0` standard attack damage in `PlantData_Default` because it does not fire on an attack timer; instead, biting zombies trigger `OnEat(Zombie)` and receive heavy counter-damage scaled via `GetDamage(int)` (likewise multiplied by `5×` when **`AdvBuff 6`** is active).

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Obsidian Spikerock / Spike-nut Odyssey modifiers
bool hasPathOfPain  = Lawnf.TravelAdvanced((AdvBuff)6);
bool hasSkinOfSteel = Lawnf.TravelAdvanced((AdvBuff)7);

// Distinguish Obsidian Spikerock (SpikeRock hierarchy) vs Obsidian Spike-nut (WallNut hierarchy)
if (plant.thePlantType == PlantType.ObsidianSpike)
{
    var spike = plant.TryCast<ObsidianSpike>();
    // Hook OnAttack / TakeDamage / AttributeEvent
}
else if (plant.thePlantType == PlantType.ObsidianWallNut)
{
    var spikeNut = plant.TryCast<ObsidianWallNut>();
    int perHitCap = spikeNut.LimDamage;
    // Hook OnEat / GetDamage / TakeDamage / AttributeEvent
}
```

* **Key Harmony Hook Targets:** `ObsidianSpike.OnAttack`, `ObsidianSpike.TakeDamage`, `ObsidianSpike.AttributeEvent`, `ObsidianWallNut.OnEat`, `ObsidianWallNut.GetDamage`, `ObsidianWallNut.TakeDamage`, `ObsidianWallNut.get_LimDamage`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
