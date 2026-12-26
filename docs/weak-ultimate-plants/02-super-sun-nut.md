# Entity Anatomy: `SuperSunNut` (Twin Solar-nut)

* **AdvBuff Pair Index:** `02` (`AdvBuff 4` / `5` — Non-Shop Odyssey Line)
* **PlantType IDs:** `SuperSunNut` (`905`) | Sub-Species: `SuperJalaNut` (`968`) | SP Variants: `UltimateSunNut` (`963`), `UltimateJalaNut` (`969`)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `SuperSunNut` *(Twin Solar-nut)*: `4000` HP | `0` dmg | `150` Sun | `50s` CD
  * `SuperJalaNut` *(Twin Inferno-nut)*: `4000` HP | `0` dmg | `225` Sun | `50s` CD
  * `UltimateSunNut` *(SP Twin Solar-nut)*: `4000` HP | `0` dmg | `200` Sun | `50s` CD
  * `UltimateJalaNut` *(SP Twin Inferno-nut)*: `4000` HP | `0` dmg | `275` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 4` (*Photosynthesis*):** `Twin Solar-nut` click cost `500` → `200` Sun; `Twin Inferno-nut` healing amount `×2` *(also applies to SP variants)*.
  * **`AdvBuff 5` (*Hematopoiesis*):** Unlocks **Twin Inferno-nut** (`SuperJalaNut`) sub-species. `Twin Solar-nut` toughness loss per hit reduced from `50` → `10`; `Twin Inferno-nut` click cost `500` → `200` HP *(also applies to SP variants)*.
  * **`AdvBuff 7001` (*SP Evolution*):** Unlocks **SP Twin Solar-nut** (`UltimateSunNut`) and **SP Twin Inferno-nut** (`UltimateJalaNut`) — upgrade in-place with `Wall-nut`.
  * **2-Plant Synergy (`AdvBuff 3005`):** Paired with `UltimateExplodeCannon` (*Vulcannon*) — click a reloaded Vulcannon with Glove holding `UltimateJalaNut` to fire a sky volley; every 8th Inferno Shell calls an `80×` Inferno Meteor.
* **Evolution Recipe (`BaseOfUltimatePlants`):** `SunNut` (`WallNut` + `SunFlower`) + `WallNut` (Base seeds: `WallNut` + `SunFlower` + `WallNut`; `+ Jalapeno` for `SuperJalaNut`; `+ WallNut` for `UltimateSunNut`; `+ WallNut + Jalapeno` for `UltimateJalaNut`).
* **Inheritance Chain:** `Plant` $\rightarrow$ `WallNut` $\rightarrow$ `SuperSunNut` $\rightarrow$ `UltimateSunNut` *(and sibling `WallNut` $\rightarrow$ `SuperJalaNut` $\rightarrow$ `UltimateJalaNut`)*
* **Sub-Species & SP Classes:** `SuperJalaNut`, `UltimateSunNut`, `UltimateJalaNut`

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Wall-nut) providing defensive wall health, sprite degradation, and collision hooks
    public class WallNut : Plant
    {
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
        public virtual void ReplaceSprite();
        public virtual void OnTriggerStay2D(Collider2D collision);
        public virtual void FixedUpdate();
    }

    // Primary Weak-Ultimate tier (Twin Solar-nut)
    public class SuperSunNut : WallNut
    {
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix); // Enforces per-hit toughness loss cap (50 -> 10 with AdvBuff 5)
        public virtual void SummonAndRecover(); // Click ability: spends Sun (500 -> 200 with AdvBuff 4) to heal & launch rolling Solar-nut
    }

    // Sub-species fiery variant (Twin Solar-nut + Jalapeno = Twin Inferno-nut; unlocked by AdvBuff 5)
    public class SuperJalaNut : WallNut
    {
        public virtual void Awake();
        public virtual void AttributeEvent();   // Spicy / Inferno trait event handling
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
        public virtual void LimHealth();        // Clamps / constrains health boundaries
        public virtual void Recover(float health, DamageType damageType, bool particle, bool continuous); // Healing pipeline (x2 with AdvBuff 4)
        public virtual void SummonAndRecover(); // Click ability: spends HP (500 -> 200 with AdvBuff 5) to launch rolling Inferno-nut
    }

    // SP Evolution tier (SuperSunNut + WallNut = SP Twin Solar-nut; unlocked by AdvBuff 7001)
    public class UltimateSunNut : SuperSunNut
    {
        public void GetEnergy(int value);       // Accumulates SP energy gauge toward enhanced attacks
        public virtual void SummonAndRecover(); // Enhanced SP click summon & recovery routine
        public virtual void OnAfterInitText();  // Binds dynamic in-world energy/status label
        public string _OnAfterInitText_b__2_0();
    }

    // SP Inferno variant (SuperJalaNut + WallNut / UltimateSunNut + Jalapeno = SP Twin Inferno-nut; unlocked by AdvBuff 7001)
    public class UltimateJalaNut : SuperJalaNut
    {
        public float coolTime { get; set; }     // Internal cooldown timer ticked in FixedUpdate

        public void GetEnergy(int value);       // Accumulates SP energy gauge
        public virtual void FixedUpdate();      // Ticks coolTime and SP Inferno update logic
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix);
        public virtual void SummonAndRecover(); // Enhanced SP Inferno click summon & recovery
        public virtual void OnAfterInitText();  // Binds dynamic in-world energy/status label
        public string _OnAfterInitText_b__5_0();
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Per-Hit Toughness Cap & Sun-Powered Summon (`SuperSunNut.TakeDamage`, `SummonAndRecover`):**
   * `SuperSunNut` acts as a `4000`-HP frontline wall with a flat per-hit damage cap inside `TakeDamage(...)`: toughness loss is capped at `50` per hit by default. With **`AdvBuff 5` (*Hematopoiesis*)**, this per-hit reduction tightens from `50` → `10`, drastically amplifying durability against heavy burst and multi-hit attacks.
   * Clicking the plant triggers `SummonAndRecover()`, spending `500` Sun (reduced to `200` Sun under **`AdvBuff 4` (*Photosynthesis*)**) to restore toughness and summon a rolling Giant Solar-nut down the lane.
2. **Inferno Sub-Species — HP-Cost Summon & Self-Healing (`SuperJalaNut` — Twin Inferno-nut):**
   * Unlocked via **`AdvBuff 5` (*Hematopoiesis*)** and fused by applying `Jalapeno` onto `SuperSunNut`. Note that `SuperJalaNut` branches directly off `WallNut` rather than subclassing `SuperSunNut`.
   * Swaps the Sun economy for a health-exchange loop: `SummonAndRecover()` consumes `500` HP (reduced to `200` HP with **`AdvBuff 5`**) to unleash rolling Inferno-nuts, while `Recover(float health, ...)` and `LimHealth()` regulate self-healing and health-cap constraints — with **`AdvBuff 4` (*Photosynthesis*)** doubling (`×2`) all healing received.
   * `Awake()` and `AttributeEvent()` wire up its spicy/fire defensive behavior alongside its custom `TakeDamage(...)` override.
3. **SP Evolution & Energy Counter (`UltimateSunNut`, `UltimateJalaNut`, `GetEnergy`, `OnAfterInitText`):**
   * Unlocked via **`AdvBuff 7001` (*SP Evolution*)** by upgrading `SuperSunNut` or `SuperJalaNut` in-place with `Wall-nut`. Both SP classes inherit `AdvBuff 4` and `AdvBuff 5` directly from their respective parent chains (`SuperSunNut` / `SuperJalaNut`).
   * Both SP variants add an energy gauge updated via `GetEnergy(int value)` and rendered on-plant via `OnAfterInitText()` (using the compiler-generated display delegates `_OnAfterInitText_b__2_0()` and `_OnAfterInitText_b__5_0()`).
   * `UltimateJalaNut` additionally maintains a per-instance `coolTime` property updated inside `FixedUpdate()` alongside dedicated `TakeDamage(...)` and `SummonAndRecover()` overrides.
4. **2-Plant Odyssey Synergy (`AdvBuff 3005` — Vulcannon + SP Twin Inferno-nut):**
   * When paired with `UltimateExplodeCannon` (*Vulcannon*), **`AdvBuff 3005`** enables clicking a reloaded Vulcannon while holding `UltimateJalaNut` with the Glove to unleash a coordinated sky volley, and every 8th Inferno Shell summons an `80×` Inferno Meteor.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Weak-Ultimate modifiers, SP unlock, and 2-plant Synergy via Lawnf.TravelAdvanced
bool hasPhotosynthesis = Lawnf.TravelAdvanced((AdvBuff)4);
bool hasHematopoiesis  = Lawnf.TravelAdvanced((AdvBuff)5);
bool hasSpEvolution    = Lawnf.TravelAdvanced((AdvBuff)7001);
bool hasVulcannonCombo = Lawnf.TravelAdvanced((AdvBuff)3005);

// Detect any member of the Twin Solar-nut / Twin Inferno-nut family
bool isSunNutFamily = plant.thePlantType is PlantType.SuperSunNut
    or PlantType.SuperJalaNut
    or PlantType.UltimateSunNut
    or PlantType.UltimateJalaNut;
```

* **Key Harmony Hook Targets:** `SuperSunNut.TakeDamage`, `SuperSunNut.SummonAndRecover`, `SuperJalaNut.Recover`, `SuperJalaNut.SummonAndRecover`, `UltimateSunNut.GetEnergy`, `UltimateSunNut.SummonAndRecover`, `UltimateJalaNut.GetEnergy`, `UltimateJalaNut.TakeDamage`, `UltimateJalaNut.SummonAndRecover`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
