# Entity Anatomy: `EmeraldUmbrella` (Midas Umbrella)

* **AdvBuff Pair Index:** `07` (`AdvBuff 14` / `15` — Non-Shop Odyssey Line; `TravelAdvanture.EmeraldUmbrella`)
* **PlantType IDs:** `EmeraldUmbrella` (`916`) | Sub-Species: `RedEmeraldUmbrella` (`923`, *Aegis Umbrella*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `EmeraldUmbrella` *(Midas Umbrella)*: `4,000` HP | `0` base attack dmg | `425` Sun | `90s` CD
  * `RedEmeraldUmbrella` *(Aegis Umbrella)*: `4,000` HP | `80` dmg | `625` Sun | `90s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 14` (*Smart Shield*):** Unlocks **Aegis Umbrella** (`RedEmeraldUmbrella`) sub-species. Both `Midas Umbrella` and `Aegis Umbrella` automatically activate their Ultimate when zombies approach.
  * **`AdvBuff 15` (*Home Run*):** Raises `Midas Umbrella`'s lobbed-projectile damage amplification from `+100%` → `+300%`.
* **Evolution Recipe (`BaseOfUltimatePlants`):** `SuperUmbrella` + `GoldUmbrella` / Garlic-Cabbage-Marigold Umbrella line (Base seeds: `2 × Umbrellaleaf` + `Marigold` + `Garlic` + `Cabbagepult`; `+ Melonpult` for `RedEmeraldUmbrella`).
* **Inheritance Chain:** `Plant` $\rightarrow$ `Umbrellaleaf` $\rightarrow$ `CornUmbrella` $\rightarrow$ `MoneyUmbrella` $\rightarrow$ `SuperUmbrella` $\rightarrow$ `EmeraldUmbrella` $\rightarrow$ `RedEmeraldUmbrella`
* **Sub-Species Classes:** `RedEmeraldUmbrella` *(Aegis Umbrella / Ruby Leaf)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Super Umbrella) providing gold/silver zombie conversion and block effects
    public class SuperUmbrella : MoneyUmbrella
    {
        public virtual void ConvertZombie(Zombie zombie, float goldRatio, float silverRatio);
        public virtual void BlockEffect(Zombie zombie);
    }

    // Primary Weak-Ultimate tier (Midas Umbrella / Emerald Leaf)
    public class EmeraldUmbrella : SuperUmbrella
    {
        public virtual void OnTriggerEnter2D(Collider2D collision); // Intercepts lobbed bullets / zombie projectiles
        public virtual void FixedUpdate();                          // Periodic trigger/conversion maintenance
        public void ConvertUpdate();                                // Auto-activation & coin conversion tick
        public virtual void ConvertZombie(Zombie zombie, float goldRatio, float silverRatio);
        public void AdjustBulletSpeed(Bullet bullet);               // Re-arcs deflected/bounced friendly shells
        public Plant GetEmeraldUmbrella();                          // Finds partner EmeraldUmbrella for relay/chain
        public void ReinforceBullet(Bullet bullet, int theRow);     // Applies Home Run (+100% / +300%) damage boost
        public virtual int GetDamage(int damage);                   // Computes amplified projectile damage
        public Zombie UmbrellaSearchZombie();                       // Target selection for redirected shells
    }

    // Sub-species tank/reflect variant (Midas Umbrella + Melon-pult = Aegis Umbrella; unlocked by AdvBuff 14)
    public class RedEmeraldUmbrella : EmeraldUmbrella
    {
        public virtual void OnTriggerEnter2D(Collider2D collision); // Intercepts & reflects hostile projectiles
        public virtual void Block(Bullet bullet);                   // Deflects/reflects incoming enemy bullets
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix); // 90% damage reduction + garlic bite cap
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Lobbed-Projectile Relay & Amplification (`OnTriggerEnter2D`, `ReinforceBullet`, `GetDamage`, `AdjustBulletSpeed`):**
   * Intercepts friendly catapult/lobbed projectiles passing through its hitbox, re-arcs them via `AdjustBulletSpeed(Bullet)` toward targets chosen by `UmbrellaSearchZombie()` (or chains to another `GetEmeraldUmbrella()`), and amplifies damage via `ReinforceBullet(Bullet, int)` / `GetDamage(int)`.
   * **`AdvBuff 15` (*Home Run*)** triples that amplification from `100%` → `300%`.
2. **Midas Economy & Automatic Ultimate (`ConvertUpdate`, `ConvertZombie`, `FixedUpdate`):**
   * Deflecting hostile projectiles (basketballs, explosive cherries) and knocking back nearby zombies generates silver/gold coin economy via `ConvertZombie(Zombie, float, float)`.
   * **`AdvBuff 14` (*Smart Shield*)** automates Ultimate activation inside `ConvertUpdate()` / `FixedUpdate()` whenever zombies enter proximity (no manual click required).
3. **Aegis Umbrella Sub-Species (`RedEmeraldUmbrella`):**
   * Unlocked by **`AdvBuff 14`** and fused with `Melonpult` (`625` Sun, `4,000` HP).
   * Inherits `EmeraldUmbrella` directly, overriding `TakeDamage(...)` for `90%` global damage reduction (stacking with Garlic bite redirection/capping) and `Block(Bullet)` to reflect hostile projectiles back at zombies rather than juggling friendly shots.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Midas / Aegis Umbrella Odyssey modifiers
bool hasSmartShield = Lawnf.TravelAdvanced((AdvBuff)14);
bool hasHomeRun     = Lawnf.TravelAdvanced((AdvBuff)15);

// Distinguish Midas vs Aegis Umbrella
if (plant.thePlantType == PlantType.EmeraldUmbrella)
{
    var midas = plant.TryCast<EmeraldUmbrella>();
    // Hook GetDamage / ReinforceBullet / ConvertUpdate
}
else if (plant.thePlantType == PlantType.RedEmeraldUmbrella)
{
    var aegis = plant.TryCast<RedEmeraldUmbrella>();
    // Hook Block / TakeDamage
}
```

* **Key Harmony Hook Targets:** `EmeraldUmbrella.ReinforceBullet`, `EmeraldUmbrella.GetDamage`, `EmeraldUmbrella.ConvertUpdate`, `RedEmeraldUmbrella.Block`, `RedEmeraldUmbrella.TakeDamage`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
