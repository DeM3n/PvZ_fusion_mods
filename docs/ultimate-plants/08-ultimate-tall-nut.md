# Entity Anatomy: `UltimateTallNut` (Obsidian Tall-nut)

* **Plant Index (`TravelUnlocks`):** `8` (`PlantType.UltimateTallNut = 913`)
* **Travel Mode Modifiers:** Weak `UltiBuff` = `16` | Strong `UltiBuff` = `17`
* **Evolution Recipe:** Ice Tall-nut (`寒冰高坚果`, Tall-nut + Ice-shroom) + Fire Tall-nut (`火焰高坚果`, Tall-nut + Jalapeno) $\rightarrow$ **Obsidian Tall-nut** (`究极黑曜石高坚果`)
* **Inheritance Chain:** `Plant` $\rightarrow$ `WallNut` $\rightarrow$ `TallNutFootball` $\rightarrow$ `UltimateTallNut` $\rightarrow$ `ObsidianPotatoNut`
* **Sub-Species & Related Classes:** `ObsidianPotatoNut` (**Obsidian Mine-nut** / `究极黑曜石土豆坚果`, `PlantType.UltimatePotatoNut = 925`, form-switchable via `UltimateTallNut` + Potato Mine $\leftrightarrow$ + Tall-nut) inherits directly from `UltimateTallNut` and shares Modifiers `16` and `17` via `MixData.BaseOfUltimatePlants`. `BedRockTallNut` (**Bedrock Tall-nut** / `基岩高坚果`, `PlantType.BedRockTallNut = 308`) is a separate red-card/special defensive plant inheriting directly from `WallNut` (not an `UltimateTallNut` sub-species). `Ulti_tallNut` is an empty stub class inheriting directly from `Plant`.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier inheriting WallNut's defensive wall framework
    public class TallNutFootball : WallNut
    {
    }

    // Ultimate tier (Obsidian Tall-nut / 究极黑曜石高坚果)
    public class UltimateTallNut : TallNutFootball
    {
        public int LimDamage { get; }                                                                                     // Per-hit incoming damage cap (200 max damage per instance)

        public virtual void Awake();                                                                                      // Initializes base toughness (32,000 HP; 3x = 96,000 HP with Strong UltiBuff 17)
        public virtual void Crashed(int level, int soundID, Zombie zombie);                                               // Crush/vehicle impact override preventing instant-kill flattening
        public virtual void AttributeEvent();                                                                             // Periodic self-regeneration (1,500 HP / 15s) and attribute refresh
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix); // Enforces LimDamage cap and evenly divides damage across GetUltimateTallNuts()
        public virtual bool Instead(int theDamage);                                                                       // Intercepts damage for same-tile & adjacent left/right plants (Weak UltiBuff 16)
        public List<Plant> GetUltimateTallNuts();                                                                         // Collects all active UltimateTallNut & ObsidianPotatoNut instances on the lawn
        public virtual void InfluenceByIceShroom();                                                                       // Elemental recovery hook triggered by Ice-shroom (paired with Jalapeno healing)
    }

    // Sub-species variant (Obsidian Tall-nut + Potato Mine = Obsidian Mine-nut / 究极黑曜石土豆坚果)
    public class ObsidianPotatoNut : UltimateTallNut
    {
        public float storgedDamage { get; set; }                                                                          // Accumulated damage counter toward retaliatory Potato Mine blast (exact DLL spelling)

        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix); // Feeds incoming damage into Storge() alongside shared Obsidian damage handling
        public void Storge(int damage);                                                                                   // Accumulates damage and triggers local Potato Mine explosion per 1,000 damage (exact DLL spelling)
    }

    // Separate special/red-card defensive entity (Bedrock Tall-nut / 基岩高坚果) — NOT a sub-species of UltimateTallNut
    public class BedRockTallNut : WallNut
    {
        public virtual void ReplaceSprite();                                                                              // Updates Bedrock damage-stage sprite visuals
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix); // Near-100% damage reduction (~640,000 HP; bypassed mainly by curse/special effects)
    }

    // Empty stub class in Assembly-CSharp.dll (not the active UltimateTallNut controller)
    public class Ulti_tallNut : Plant
    {
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Per-Hit Damage Cap & Lawn-Wide Damage Sharing (`LimDamage`, `TakeDamage`, `GetUltimateTallNuts`):**
   * `LimDamage` caps single-instance incoming damage (200 max per hit under standard rules), nullifying heavy burst hits and one-shot attacks.
   * `TakeDamage(...)` queries `GetUltimateTallNuts()` to locate every active **Obsidian Tall-nut** and **Obsidian Mine-nut** on the board and **evenly divides the incoming damage** across all of them. Deploying multiple units scales effective frontline durability dramatically by pooling their health and regeneration together.
2. **Adjacent-Tile Damage Interception (`Instead`) — Weak Modifier (`UltiBuff.16`):**
   * **Weak Modifier (`UltiBuff.16` — *Stand Together / Through Thick and Thin* / `两肋插刀`):** Activates `Instead(int theDamage)` at highest priority, allowing Obsidian Tall-nut (and `ObsidianPotatoNut`) to absorb incoming damage directed at plants on the **same tile and the immediately adjacent left and right tiles**, shielding fragile attackers behind or beside it.
3. **Triple Toughness Scaling (`Awake`) — Strong Modifier (`UltiBuff.17`) & Synergy:**
   * **Strong Modifier (`UltiBuff.17` — *Shield of the Century* / `世纪之盾`):** Multiplies base maximum toughness by **3×** upon planting (`32,000` $\rightarrow$ `96,000` HP) for both `UltimateTallNut` and `ObsidianPotatoNut`, massively amplifying percentage-based healing synergies.
   * **Cross-Plant Synergy (*I Am Legend* / `我是传奇`):** When the gold synergy buff is unlocked and both `UltimateChomper` (Cherrizilla) and `UltimateTallNut` (or their sub-species) are simultaneously on the lawn, Obsidian Tall-nut receives an additional **90% damage reduction** (while Cherrizilla gains AoE bites and uncapped max HP).
4. **Elemental Recovery, Periodic Regen & Crush Immunity (`InfluenceByIceShroom`, `AttributeEvent`, `Crashed`):**
   * `AttributeEvent()` handles passive periodic healing (**1,500 HP every 15 seconds**) and attribute updates.
   * `InfluenceByIceShroom()` triggers burst healing from **Ice-shroom** effects (paired with **Jalapeno** healing triggers). *(Note: Originally the separate `冰淬火炼` / Ice & Fire Tempering modifier — 10,000 HP from Ice-shroom, full HP from Jalapeno — this elemental heal mechanic was adjusted and folded into the plant's base kit in v2.6 when `世纪之盾` took the Strong Modifier slot.)*
   * `Crashed(int level, int soundID, Zombie zombie)` prevents vehicle/Gargantuar crushing instant-kills (subjecting crushes to `LimDamage` instead), while its Tall-nut body blocks jumping/vaulting zombies and intercepts Balloon Zombies.
5. **Explosive Sub-Species (`ObsidianPotatoNut` — Obsidian Mine-nut):**
   * Fusing Obsidian Tall-nut with a Potato Mine transforms it into **Obsidian Mine-nut** (`究极黑曜石土豆坚果`, `PlantType.UltimatePotatoNut = 925`), and applying a Tall-nut converts it back.
   * Inherits directly from `UltimateTallNut` (sharing Modifiers `16` & `17` and participating in `GetUltimateTallNuts()` damage pooling). It trades anti-air/vault blocking for anti-Digger Zombie surfacing and offensive retaliation: `TakeDamage(...)` routes damage into `Storge(int damage)` (tracking total in `storgedDamage`), triggering a local Potato Mine blast for every **1,000 damage** accumulated.
6. **Distinction from `BedRockTallNut` & `Ulti_tallNut`:**
   * `BedRockTallNut` (`PlantType.BedRockTallNut = 308`, **Bedrock Tall-nut** / `基岩高坚果`) is an independent red-card/special defensive wall inheriting directly from `WallNut` (~640,000 HP, near-100% damage reduction, bypassed mainly by curses/special mechanics); it is **not** part of the `UltimateTallNut` inheritance tree or `UltiBuff.16`/`17` system.
   * `Ulti_tallNut` is an empty legacy/stub class directly under `Plant` and does not host `UltimateTallNut`'s runtime logic.
7. **Harmony Modding Hook Tips:**
   * **Single-check casting:** Because `ObsidianPotatoNut` inherits from `UltimateTallNut`, `plant.TryCast<UltimateTallNut>()` matches both `PlantType.UltimateTallNut` (`913`) and `PlantType.UltimatePotatoNut` (`925`).
   * **Tuning damage cap & pooling:** Postfix `UltimateTallNut.get_LimDamage` to alter the per-hit cap, or Prefix `UltimateTallNut.TakeDamage` / Postfix `UltimateTallNut.GetUltimateTallNuts` to customize lawn-wide damage sharing.
   * **Customizing interception & mine retaliation:** Prefix/Postfix `UltimateTallNut.Instead` to modify adjacent-tile absorption behavior, and hook `ObsidianPotatoNut.Storge` (note exact DLL typo `Storge` / `storgedDamage`) to adjust the 1,000-damage explosive threshold.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
