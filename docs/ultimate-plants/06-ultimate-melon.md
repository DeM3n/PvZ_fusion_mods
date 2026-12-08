# Entity Anatomy: `UltimateMelon` (Wither-pult)

* **Plant Index (`TravelUnlocks`):** `6`
* **Travel Mode Modifiers:** Weak `UltiBuff` = `12` | Strong `UltiBuff` = `13`
* **Evolution Recipe:** `SuperMelon` (Salad-pult / `超级投手`, fused from Cabbage-pult + Kernel-pult + Melon-pult) + Garlic-pult (`蒜瓜` / `蒜西瓜投手`, fused from Melon-pult + Garlic)
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `Thrower` $\rightarrow$ `SuperMelon` $\rightarrow$ `UltimateMelon` $\rightarrow$ `UltimatePuff`
* **Sub-Species & Related Classes:** `UltimatePuff` (Decay-pult / `究极小投手`, fused via `UltimateMelon` + Puff-shroom) inherits directly from `UltimateMelon` and shares Modifiers `12` and `13` via `MixData.BaseOfUltimatePlants`; `UltimateMelonCannon` (heavy artillery variant inheriting from `MelonCannon`) overrides firing logic to launch Ultimate Melon ordnance.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Intermediate base tier (Salad-pult / 超级投手) lobbing packed-salad projectiles over shields
    public class SuperMelon : Thrower
    {
        public virtual void Start();
        public virtual BulletType GetBulletType();
        public virtual void OnCreate(int theColumn, int theRow);
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow);
        public virtual void UniqueEffect(Bullet bullet);
    }

    // Ultimate tier (Wither-pult / 究极投手)
    public class UltimateMelon : SuperMelon
    {
        public bool skin { get; set; }                  // Tracks alternate skin / cosmetic state

        public virtual void Awake();
        public virtual BulletType GetBulletType();      // Selects Garlic Taco projectile type
        public virtual void OnCreate(int theColumn, int theRow);
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow);
        public virtual void UniqueEffect(Bullet bullet); // Applies impact splitting, poison/garlic stacks & splash scaling
        public void ExtraShoot();                       // Executes chain-fire (double-cast) & lane-wide spread volleys
    }

    // Sub-species stackable puff variant (Wither-pult + Puff-shroom = Decay-pult / 究极小投手)
    public class UltimatePuff : UltimateMelon
    {
        public virtual BulletType GetBulletType();      // Selects mini splitting Garlic Taco projectile type
        public bool CheckBuff();                        // Evaluates Odyssey modifier & same-tile co-planting buff state
    }

    // Related heavy artillery variant inheriting from MelonCannon
    public class UltimateMelonCannon : MelonCannon
    {
        public virtual BulletType GetBulletType();      // Selects Ultimate Melon artillery projectile type
        public virtual void StartShoot();               // Initiates heavy cannon firing sequence
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Splitting Garlic-Taco Projectiles (`GetBulletType`, `UniqueEffect`):**
   * Extends `SuperMelon` (Salad-pult) by overriding `GetBulletType()` and `UniqueEffect(Bullet bullet)` to lob **Garlic Taco** (`究极蒜果卷`) projectiles every 2 seconds (120 base damage with 1-tile decaying splash), bypassing shields and hitting underwater targets.
   * On impact, each projectile splits into three sub-projectiles—a Garlic Cabbage, a Garlic Kernel (25% chance to become toxic Garlic Butter), and a Garlic Melon—stacking Garlic/Poison values (`蒜值`) on hit zombies for scaling bonus damage (`+5 × stack`).
2. **Chain-Fire & Lane-Wide Spread Volleys (`ExtraShoot`):**
   * `ExtraShoot()` drives Wither-pult's signature multi-projectile RNG triggers: a 42% chance to chain-fire an additional throw and a 42% chance to trigger lane-wide spread-fire, launching projectiles simultaneously at every zombie in its lane (minimum 2).
   * **Weak Modifier (`UltiBuff.12` — *Spread-Fire Guaranteed* / `见者有份`):** Raises the spread-fire activation chance from 42% to **100%**, guaranteeing full-lane spread volleys on every attack.
3. **Tile Lifecycle, Melon Pot Synergy & Garlic Coating (`OnCreate`, `OnMove`, `Awake`, `skin`):**
   * Both `SuperMelon` and `UltimateMelon` hook `OnCreate(int theColumn, int theRow)` and `OnMove(int originalColumn, int originalRow, int newColumn, int newRow)` to register and update tile-bound state whenever the plant is placed or relocated with the Glove (including **Melon Pot** interaction, where planted units deal 2/3 of direct damage as splash damage).
   * **Strong Modifier (`UltiBuff.13` — *Ripe Melon Drops* / `瓜熟蒂落`):** Grants inherent Melon Pot (`瓜盆`) splash-damage synergy without requiring an underlying Melon Pot, while pairing with Garlic/Poison overclock scaling (`蒜毒骤发` on the puff sub-species, immediately triggering poison and raising/removing the Poison Value Cap).
   * Wither-pult also carries a garlic-coated defensive passive that caps incoming zombie bite damage to 15 and forces biting zombies to switch lanes. `skin` tracks cosmetic skin state initialized during `Awake()`.
4. **Stackable Puff Sub-Species (`UltimatePuff` — Decay-pult):**
   * Fusing Wither-pult with Puff-shroom creates **Decay-pult** (`究极小投手`), a low-profile unit that can be stacked up to 3 times on a single tile.
   * Inherits directly from `UltimateMelon` (retaining `ExtraShoot()` and Modifiers `12` & `13`), overrides `GetBulletType()` to lob mini splitting Garlic Taco projectiles that rapidly stack Clove Poison Points, and adds `CheckBuff()` to evaluate active Odyssey modifiers and co-tile synergies (such as `小小作战` when co-planted with Ultimate Ice Puff-shroom).
5. **Heavy Artillery Variant (`UltimateMelonCannon`):**
   * Inherits from `MelonCannon` rather than `Thrower`, overriding `GetBulletType()` and `StartShoot()` to fire heavy Ultimate Melon ordnance in cannon/artillery form.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
