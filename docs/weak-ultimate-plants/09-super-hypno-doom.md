# Entity Anatomy: `SuperHypnoDoom` (Calamity-shroom)

* **AdvBuff Pair Index:** `09` (`AdvBuff 18` / `19` — Non-Shop Odyssey Line)
* **PlantType IDs:** `SuperHypnoDoom` (`928`) | Sub-Species: `GoldHypnoDoom` (`938`) | SP Variants: `SuperHypnoDoom_sp` (`5006`), `GoldHypnoDoom_sp` (`5007`)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `SuperHypnoDoom` *(Calamity-shroom)*: `300` HP | `3600` dmg | instant (`0s` interval) | `325` Sun | `90s` CD
  * `GoldHypnoDoom` *(Avarice-shroom)*: `300` HP | `3600` dmg | instant (`0s` interval) | `275` Sun | `90s` CD
  * `SuperHypnoDoom_sp` *(SP Calamity-shroom)*: `300` HP | `7200` dmg | instant (`0s` interval) | `450` Sun | `90s` CD
  * `GoldHypnoDoom_sp` *(SP Avarice-shroom)*: `300` HP | `7200` dmg | instant (`0s` interval) | `400` Sun | `90s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 18` (*Controlled Fusion*):** Unlocks **Avarice-shroom** (`GoldHypnoDoom`) sub-species. `Calamity-shroom`: all Doom-shroom explosions become craterless *(also applies to SP variants)*.
  * **`AdvBuff 19` (*Detonation Arsenal*):** Summoned Gargantuars from Doom-shroom / Calamity-shroom lose HP on smash to summon Imp Zombies that trigger Doom explosions; killing a Cursed Boss from Greed-shroom / Avarice-shroom grants `+1000` total Odyssey Points. Advanced forms share these effects, and Obsidian Imp explosions ignore damage reduction *(also applies to SP variants)*.
  * **`AdvBuff 7004` (*SP Evolution*):** Unlocks **SP Calamity-shroom** (`SuperHypnoDoom_sp`, via `Disillusion-shroom` / `SuperHypnoDoom` + `DoomShroom`) and **SP Avarice-shroom** (`GoldHypnoDoom_sp`, via `Greed-shroom` / `GoldHypnoDoom` + `DoomShroom`); inherits the original conversion recipe between Calamity-shroom and Avarice-shroom.
* **Evolution Recipe (`BaseOfUltimatePlants`):**
  * `SuperHypnoDoom` (`928`): `HypnoShroom` (`8`) + `2 × DoomShroom` (`11`) *(i.e., Hypno-Doom fusion + `DoomShroom`)*
  * `GoldHypnoDoom` (`938`): `HypnoShroom` (`8`) + `2 × DoomShroom` (`11`) + `Marigold` (`31`) *(sub-species conversion with `Marigold`)*
  * `SuperHypnoDoom_sp` (`5006`): `HypnoShroom` (`8`) + `3 × DoomShroom` (`11`) *(`SuperHypnoDoom` + `DoomShroom`)*
  * `GoldHypnoDoom_sp` (`5007`): `HypnoShroom` (`8`) + `3 × DoomShroom` (`11`) + `Marigold` (`31`) *(`GoldHypnoDoom` + `DoomShroom`, or `SuperHypnoDoom_sp` + `Marigold`)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `DoomShroom` $\rightarrow$ `SuperHypnoDoom` $\rightarrow$ `SuperHypnoDoom_sp` *(and sibling sub-species branch `Plant` $\rightarrow$ `GoldHypnoDoom` $\rightarrow$ `GoldHypnoDoom_sp`)*
* **Sub-Species & SP Classes:** `GoldHypnoDoom`, `SuperHypnoDoom_sp`, `GoldHypnoDoom_sp`

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Doom-shroom) providing detonation lifecycle and tile cleanup
    public class DoomShroom : Plant
    {
        public virtual void OnCreate(int theColumn, int theRow);
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow);
        public void DestroyDoomCaltrops(int column, int row);
        public virtual void Start();
        public virtual void AnimExplode(); // Animation event triggering Doom blast & crater placement
        public virtual bool OnCrash();
    }

    // Primary Weak-Ultimate tier (Calamity-shroom)
    public class SuperHypnoDoom : DoomShroom
    {
        public ZombieType ZombieType { get; } // Summoned hypnotized Gargantuar ZombieType

        public virtual void AnimExplode();        // Executes 3600-dmg Doom blast (craterless under AdvBuff 18) & summon
        public virtual void Effect(Zombie zombie); // Applies post-blast / hypnotized summon logic to target zombie
    }

    // Sub-species variant (Avarice-shroom; unlocked by AdvBuff 18; inherits directly from Plant, not DoomShroom)
    public class GoldHypnoDoom : Plant
    {
        public bool IsSpCurse { get; } // False on base GoldHypnoDoom; overridden true on GoldHypnoDoom_sp

        public virtual void Crashed(int level, int soundID, Zombie zombie);
        public virtual void Awake();
        public virtual void AttributeEvent();                               // Triggers Avarice-shroom curse/summon event
        public virtual void Effect(Zombie zombie);                          // Applies curse / conversion logic to zombie
        public void TurnZombie(Zombie zombie, ZombieType zombieType);       // Converts a zombie into a target ZombieType
    }

    // SP Evolution tier (SP Calamity-shroom; unlocked by AdvBuff 7004 via + DoomShroom)
    public class SuperHypnoDoom_sp : SuperHypnoDoom
    {
        public ZombieType ZombieType { get; } // Upgraded SP summoned Gargantuar ZombieType

        public virtual void AnimExplode();         // Executes 7200-dmg SP Doom detonation & summon
        public virtual void Effect(Zombie zombie); // SP per-zombie blast/summon effect
        public void ZombieUpdate(Zombie zombie);   // Per-tick update handler for SP summoned zombies
    }

    // SP Sub-species tier (SP Avarice-shroom; unlocked by AdvBuff 7004 via + DoomShroom or Marigold conversion)
    public class GoldHypnoDoom_sp : GoldHypnoDoom
    {
        public bool IsSpCurse { get; } // Marks SP-tier Cursed Boss conversion & bonus rules

        public virtual void Effect(Zombie zombie); // Enhanced SP Avarice-shroom curse/reward effect
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Calamity-shroom Detonation & Summon (`SuperHypnoDoom : DoomShroom`, `AnimExplode`, `Effect`, `ZombieType`):**
   * `SuperHypnoDoom` subclasses `DoomShroom` as a single-use instant explosive (`3600` base damage, `325` Sun, `90s` CD). When its detonation animation fires `AnimExplode()`, it deals massive area Doom damage and spawns an allied hypnotized Gargantuar identified by the `ZombieType` property, applying per-target logic via `Effect(Zombie)`.
   * With **`AdvBuff 18` (*Controlled Fusion*)**, all Doom-shroom explosions triggered by Calamity-shroom (and its SP form) become **craterless**, preventing tile lockouts on high-tempo Odyssey boards.
   * With **`AdvBuff 19` (*Detonation Arsenal*)**, summoned Gargantuars sacrifice HP when smashing to spawn Imp Zombies that trigger Doom explosions on detonation; Obsidian Imp explosions explicitly **ignore damage reduction**.
2. **Avarice-shroom Sub-Species & Zombie Conversion (`GoldHypnoDoom : Plant`, `AttributeEvent`, `TurnZombie`, `IsSpCurse`):**
   * Unlocked via **`AdvBuff 18` (*Controlled Fusion*)** by adding `Marigold` (`275` Sun, `50` Sun cheaper than `SuperHypnoDoom`).
   * **Inheritance Distinction:** Unlike `SuperHypnoDoom`, `GoldHypnoDoom` inherits directly from **`Plant`** rather than `DoomShroom`. Instead of `AnimExplode()`, it drives its delayed activation through `Awake()` and `AttributeEvent()`, applying curses via `Effect(Zombie)` and mutating enemy units in-place through `TurnZombie(Zombie, ZombieType)` to spawn/convert Cursed Boss and Odyssey zombies for high-reward farming.
   * With **`AdvBuff 19` (*Detonation Arsenal*)**, defeating a Cursed Boss produced by the Greed-shroom / Avarice-shroom line grants **`+1000` total Odyssey Points** *(shared across advanced and SP forms)*.
3. **SP Calamity-shroom (`SuperHypnoDoom_sp`, `AdvBuff 7004`):**
   * Unlocked via **`AdvBuff 7004` (*SP Evolution*)** by fusing an additional `DoomShroom` onto `SuperHypnoDoom` (`450` Sun, `90s` CD).
   * Doubles base explosion damage from **`3600` → `7200`**, overrides `ZombieType`, `AnimExplode()`, and `Effect(Zombie)`, and introduces `ZombieUpdate(Zombie)` to manage ongoing behavior on its SP-tier summoned Gargantuar(s). Automatically inherits both **`AdvBuff 18`** (craterless blasts) and **`AdvBuff 19`** (Doom Imp spawns & DR-ignoring Obsidian Imp explosions).
4. **SP Avarice-shroom (`GoldHypnoDoom_sp`, `IsSpCurse`, `AdvBuff 7004`):**
   * Unlocked via **`AdvBuff 7004` (*SP Evolution*)** by upgrading `GoldHypnoDoom` with `DoomShroom` (or converting `SuperHypnoDoom_sp` with `Marigold`, inheriting the original conversion recipe; `400` Sun, `90s` CD, `7200` base damage stat).
   * Subclasses `GoldHypnoDoom`, flips `IsSpCurse` to enable SP-tier Cursed Boss rules, and overrides `Effect(Zombie)` while retaining `TurnZombie(Zombie, ZombieType)` and inheriting **`AdvBuff 18`** and **`AdvBuff 19`** (`+1000` Odyssey Points per Cursed Boss kill).

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Weak-Ultimate modifiers and SP unlock via Lawnf.TravelAdvanced
bool hasControlledFusion  = Lawnf.TravelAdvanced((AdvBuff)18);
bool hasDetonationArsenal = Lawnf.TravelAdvanced((AdvBuff)19);
bool hasSpEvolution       = Lawnf.TravelAdvanced((AdvBuff)7004);

// Detect any member of the Calamity-shroom / Avarice-shroom family
bool isHypnoDoomFamily = plant.thePlantType is PlantType.SuperHypnoDoom
    or PlantType.GoldHypnoDoom
    or PlantType.SuperHypnoDoom_sp
    or PlantType.GoldHypnoDoom_sp;

// Branch safely by inheritance hierarchy (SuperHypnoDoom : DoomShroom vs GoldHypnoDoom : Plant)
if (plant.TryCast<SuperHypnoDoom>() is { } calamity)
{
    ZombieType summoned = calamity.ZombieType;
}
else if (plant.TryCast<GoldHypnoDoom>() is { } avarice)
{
    bool spCurse = avarice.IsSpCurse;
}
```

* **Key Harmony Hook Targets:** `SuperHypnoDoom.AnimExplode`, `SuperHypnoDoom.Effect`, `SuperHypnoDoom_sp.AnimExplode`, `SuperHypnoDoom_sp.ZombieUpdate`, `GoldHypnoDoom.AttributeEvent`, `GoldHypnoDoom.TurnZombie`, `GoldHypnoDoom.Effect`, `GoldHypnoDoom_sp.Effect`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
