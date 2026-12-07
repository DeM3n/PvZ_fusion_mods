# Entity Anatomy: `UltimateBigChomper` (Titan Angler Maw)

* **Plant Index (`TravelUnlocks`):** `17`
* **Plant Type (`PlantType`):** `UltimateBigChomper` (`951`) | Base `BigChomper` (`1174`)
* **Travel Mode Modifiers:** Weak `UltiBuff` = `34` | Strong `UltiBuff` = `35`
* **In-Game Identifier:** Titan Angler Maw *(Tyrannoflora Lux / Ultimate Big Chomper)*
* **Inheritance Chain:** `Attacker` $\rightarrow$ `Chomper` $\rightarrow$ `BigChomper` $\rightarrow$ `UltimateBigChomper`
* **Sub-Species Inheritance:** None (no derived subclasses in `Assembly-CSharp.dll`).

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Base Chomper state inherited by BigChomper & UltimateBigChomper
    public class Chomper : Attacker
    {
        public float swallowMaxCountDown { get; set; }
        public bool canToChew { get; set; }
        public virtual float ChompRange { get; set; }

        public virtual void Swallow();
        public virtual bool CheckZombie(Zombie zombie);
        public virtual void BiteEvent();
        public virtual void Chomp(Zombie zombie);
        public virtual void ChompBack();
        public virtual void ToChew();
    }

    // Titan base tier (Giant Chomper / Chomper Maw)
    public class BigChomper : Chomper
    {
        public override float ChompRange { get; set; } // Expanded devour detection range

        public virtual void Awake();
        public virtual void BiteEvent();               // Multi-target devour trigger
        public bool CheckBoss(Zombie zombie);          // Distinguishes bosses from swallowable heavy zombies
        public virtual void Chomp(Zombie zombie);      // Titanic devour execution & dynamic digestion scaling
    }

    // Ultimate tier (Titan Angler Maw / Tyrannoflora Lux)
    public class UltimateBigChomper : BigChomper
    {
        // Light-level / Lumos aura registration state
        public bool add { get; set; }

        // Lifecycle & Repositioning
        public virtual void Awake();
        public virtual void Update();
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow);

        // Combat, Devour & Lure Routines
        public void SwallowEvent();                    // Post-swallow / digestion lure event
        public virtual void Chomp(Zombie zombie);      // Enhanced devour routine
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Titanic Devour & Boss Filtering (`BigChomper.BiteEvent`, `CheckBoss`, `Chomp`):**
   * Inherits expanded `ChompRange` and multi-zombie swallowing from `BigChomper` (Giant Chomper), allowing it to devour groups of zombies—including Gargantuars—in a single gulp.
   * `CheckBoss(Zombie)` filters out non-swallowable boss entities so `Chomp(Zombie)` handles them with heavy bite damage rather than instant devouring.
   * Digestion duration (`swallowMaxCountDown`) scales dynamically with the combined toughness of swallowed zombies, and can be bypassed instantly with Fertilizer.
2. **Post-Swallow Lane Lure (`SwallowEvent`):**
   * Fusing `BigChomper` with Angler/Lantern Chomper adds a luring mechanic executed via `SwallowEvent()`, pulling zombies from adjacent rows into its lane after finishing a meal so they fall into its next devour cycle.
3. **Lumos / Light-Level State (`add`, `Awake`, `Update`):**
   * Tracks its Lumos / light-level contribution and active state through the `add` flag across `Awake()` and `Update()`, tying its digestion and utility into the board's light-level system.
4. **Repositioning Handler (`OnMove`):**
   * Overrides `OnMove(int originalColumn, int originalRow, int newColumn, int newRow)` to handle glove repositioning cleanly—updating tile/light-level state and supporting Giant Chomper's mid-bite reposition AoE devour behavior.
5. **Crush Immunity & Damage Mitigation (`TakeDamage`):**
   * Overrides `TakeDamage(...)` to resist crushing attacks and mitigate incoming lethal hazards while chewing or pulling waves.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
