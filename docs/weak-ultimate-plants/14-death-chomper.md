# Entity Anatomy: `DeathChomper` (Grim Arbiter)

* **AdvBuff Pair Index:** `14` (`AdvBuff 28` / `29` — Non-Shop Odyssey Line)
* **PlantType IDs:** `DeathChomper` (`956`, *Grim Arbiter*) | Sub-Species: `DeathMine` (`983`, *Wicked Undertater*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `DeathChomper` *(Grim Arbiter)*: `300` HP | `1,800` dmg | `0s` interval *(event-triggered)* | `525` Sun | `50s` CD
  * `DeathMine` *(Wicked Undertater)*: `300` HP | `1,800` dmg | `0s` interval *(mine-triggered)* | `400` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 28` (*Certain Doom*):** Unlocks **Wicked Undertater** (`DeathMine`) sub-species. For both `Grim Arbiter` and `Wicked Undertater`: Seed packet drop is now guaranteed.
  * **`AdvBuff 29` (*Eldritch Link*):** For both `Grim Arbiter` and `Wicked Undertater`: Zombie Soul damage transfer `×2`.
* **Evolution Recipe (`BaseOfUltimatePlants`):** Doom-Chomper + Doom-Jalapeno line (Base seeds: `2 × DoomShroom` (`11`) + `Jalapeno` (`16`) + `Chomper` (`5`); `+ PotatoMine` (`4`) for `DeathMine`).
* **Inheritance Chain:** `Plant` $\rightarrow$ `DeathChomper` *(and sibling `Plant` $\rightarrow$ `PotatoMine` $\rightarrow$ `DeathMine`)*
* **Sub-Species Classes:** `DeathMine` *(Wicked Undertater)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Primary Weak-Ultimate tier (Grim Arbiter)
    // Note: Inherits directly from Plant rather than Chomper.
    public class DeathChomper : Plant
    {
        public virtual void Start();                     // Initializes Grim Arbiter state
        public virtual void AttributeEvent();            // Event/state-driven trigger hook
        public void Bite();                              // Initiates the bite/sacrifice animation sequence
        public void AnimBite();                          // Animation callback executing front-tile sacrifice & blast
        public static void KillPlant(Plant plant);       // Shared static helper killing a single friendly plant & rolling seed packet drop
        public static void KillPlants(List<Plant> plants); // Shared static batch helper sacrificing multiple friendly plants
        public bool _AnimBite_b__3_0(Plant p);           // Compiler-generated predicate filtering candidate plants in AnimBite()
    }

    // Sub-species area-sacrifice mine variant (Grim Arbiter + Potato Mine = Wicked Undertater; unlocked by AdvBuff 28)
    // Note: Inherits from PotatoMine rather than DeathChomper.
    public class DeathMine : PotatoMine
    {
        public virtual void Start();                     // Initializes PotatoMine-derived arming & state
        public virtual void Explode();                   // Overrides PotatoMine explosion (1,800 base dmg + area sacrifice)
        public virtual void DieEvent(DieReason reason);  // Death callback handling cleanup / detonation triggers
        public void Killing();                           // Executes 3x3 area friendly-plant sacrifice routine
        public static void SetVo(Plant plant, Vector2 center); // Computes/applies visual velocity/origin offset relative to detonation center
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Precision Front-Tile Plant Sacrifice & Execution (`DeathChomper`: `AttributeEvent`, `Bite`, `AnimBite`, `_AnimBite_b__3_0`):**
   * Unlike standard periodic attackers (`attackInterval = 0`), `DeathChomper` inherits directly from `Plant` and acts as a specialized execution/sacrifice trigger (`1,800` base attack damage, `525` Sun, `300` HP, `50s` CD).
   * When activated (`AttributeEvent()` / `Bite()`), its `AnimBite()` animation callback uses the predicate `_AnimBite_b__3_0(Plant)` to identify eligible friendly plant(s) directly in front of it and sacrifices them on demand.
   * Strategically, this lets players reliably proc high-impact friendly "on-death" abilities (such as burst explosions or battlefield buff plants) without relying on manual glove removal or waiting for zombies to chew through them.
2. **Shared Static Sacrifice Pipeline & Guaranteed Seed Drops (`KillPlant`, `KillPlants`, `AdvBuff 28`):**
   * Friendly-plant execution is centralized in the static helpers `DeathChomper.KillPlant(Plant)` and `DeathChomper.KillPlants(List<Plant>)`, which fire each victim's death hooks and roll its Seed Packet return drop.
   * **`AdvBuff 28` (*Certain Doom*)** removes drop RNG by guaranteeing (`100%`) the Seed Packet drop whenever `Grim Arbiter` or `Wicked Undertater` sacrifices a plant, enabling sustainable, repeatable on-death combo loops.
3. **Zombie Soul Damage Transfer (`AdvBuff 29` — *Eldritch Link*):**
   * Both `Grim Arbiter` and `Wicked Undertater` amplify lethal pressure through **Zombie Soul** damage transfer alongside their `1,800`-damage detonation/execution events.
   * **`AdvBuff 29` (*Eldritch Link*)** doubles (`×2`) Zombie Soul damage transfer for both `DeathChomper` and `DeathMine`.
4. **Wicked Undertater Sub-Species — `3×3` Area Sacrifice Mine (`DeathMine`: `Explode`, `DieEvent`, `Killing`, `SetVo`):**
   * Unlocked by **`AdvBuff 28` (*Certain Doom*)** by fusing `PotatoMine` (`4`) into the line (`400` Sun, `300` HP, `1,800` base dmg, `50s` CD).
   * Rather than subclassing `DeathChomper`, `DeathMine` inherits directly from `PotatoMine`, overriding `Explode()` and `DieEvent(DieReason)` to detonate and invoke `Killing()` across a `3×3` grid of surrounding friendly plants (using `SetVo(Plant, Vector2)` to orient per-plant sacrifice effects relative to the blast center).
   * While far riskier to place near core defenses than single-tile `Grim Arbiter`, `Wicked Undertater` enables simultaneous multi-plant on-death combos across an entire `3×3` cluster in a single detonation.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Grim Arbiter / Wicked Undertater Odyssey modifiers
bool hasCertainDoom  = Lawnf.TravelAdvanced((AdvBuff)28);
bool hasEldritchLink = Lawnf.TravelAdvanced((AdvBuff)29);

// Distinguish Grim Arbiter vs Wicked Undertater
// Important: DeathMine inherits PotatoMine, NOT DeathChomper!
if (plant.thePlantType == PlantType.DeathChomper)
{
    var arbiter = plant.TryCast<DeathChomper>();
    // Hook Bite / AnimBite / AttributeEvent (or static KillPlant / KillPlants)
}
else if (plant.thePlantType == PlantType.DeathMine)
{
    var undertater = plant.TryCast<DeathMine>();
    // Hook Explode / Killing / DieEvent / SetVo
}
```

* **Key Harmony Hook Targets:** `DeathChomper.AnimBite`, `DeathChomper.KillPlant`, `DeathChomper.KillPlants`, `DeathChomper.AttributeEvent`, `DeathMine.Explode`, `DeathMine.Killing`, `DeathMine.DieEvent`, `DeathMine.SetVo`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
