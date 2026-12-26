# Entity Anatomy: `UltimateIceShroom` (Avalanche-shroom)

* **AdvBuff Pair Index:** `19` (`AdvBuff 38` / `39` — Non-Shop Odyssey Line)
* **PlantType IDs:** `UltimateIceShroom` (`992`, *Avalanche-shroom*) | Sub-Species: `UltimateIceShroom2` (`995`, *Oblivion-shroom*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `UltimateIceShroom` *(Avalanche-shroom)*: `300` HP | `300` base attack dmg (`1.5s` attack interval) | `275` Sun | `50s` CD
  * `UltimateIceShroom2` *(Oblivion-shroom)*: `300` HP | `300` base attack dmg (`0s` default attack interval — attribute/event-driven cadence) | `325` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`, Game v4.1):**
  * **`AdvBuff 38` (*Cold Front*):** Unlocks **Oblivion-shroom** (`UltimateIceShroom2`) sub-species. Grants `Avalanche-shroom` **`+100` Initial Energy**, and doubles (`×2`) `Oblivion-shroom`'s damage.
  * **`AdvBuff 39` (*Frozen Horizon*):** Doubles (`×2`) `Avalanche-shroom`'s attack radius, and halves (`÷2`) `Oblivion-shroom`'s attack interval.
* **Evolution Recipe (`BaseOfUltimatePlants`):**
  * `UltimateIceShroom` (`992`): `IceDoom` (`DoomShroom` + `IceShroom`, `200` Sun) + `IceShroom` (`75` Sun) *(Base seeds in `MixData.BaseOfUltimatePlants`: `DoomShroom (11)` + `2 × IceShroom (10)`).*
  * `UltimateIceShroom2` (`995`): `UltimateIceShroom` + `DoomShroom` *(unlocked by `AdvBuff 38`; `325` Sun in `PlantData_Default`; Base seeds in `MixData.BaseOfUltimatePlants`: `2 × DoomShroom (11)` + `2 × IceShroom (10)`).*
* **Inheritance Chain:**
  * Primary (`UltimateIceShroom`): `Plant` $\rightarrow$ `UltimateIceShroom`
  * Sub-species (`UltimateIceShroom2`): `Plant` $\rightarrow$ `UltimateIceShroom2` *(direct sibling subclass of `Plant`, NOT a subclass of `UltimateIceShroom`)*
* **Sub-Species Classes:** `UltimateIceShroom2` *(Oblivion-shroom)*

> [!NOTE]
> **Localization Disambiguation (*Oblivion-shroom*):** `UltimateIceShroom2` (`995`) is the Weak-Ultimate sub-species localized as **Oblivion-shroom** in Game v4.1 (`AdvBuff 38` / `39`). It is completely distinct from the Strong-Ultimate **`UltimateGloom`** (`910`, `UltiBuff 10` / `11` — see [03-ultimate-plants-and-modifiers.md](../03-ultimate-plants-and-modifiers.md)), which was localized as *Oblivion-shroom* in older translations and renamed to **Shroomageddon** in Game v4.1.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Primary Weak-Ultimate tier (Avalanche-shroom — PlantType.UltimateIceShroom [992])
    public class UltimateIceShroom : Plant
    {
        public GameObject spark { get; set; } // Visual frost/avalanche discharge VFX reference
        public int cnt { get; set; }          // Live energy / charge stack counter (+100 initial energy with AdvBuff 38)
        public int limit { get; set; }        // Energy threshold / cap governing charge scaling and discharge behavior

        public virtual void Awake();                   // Initializes plant state, limit, and starting energy cnt (+100 under AdvBuff 38)
        public virtual void AttributeEvent();          // Periodic/attribute trigger evaluating zombies in range via _AttributeEvent_b__4_0
        public float GetMultiplier(float a);           // Computes damage/scaling multiplier from parameter a (energy/stack scaling)
        public void AnimShoot();                       // Animation-keyframe cryo attack callback (300 base dmg, 1.5s interval; 2× radius with AdvBuff 39)
        public virtual void DieEvent(DieReason reason);// Death-triggered cryo/doom release or state cleanup
        public virtual void OnAfterInitText();         // Hooks dynamic floating counter text onto the plant via _OnAfterInitText_b__8_0
        public float _AttributeEvent_b__4_0(Zombie z); // Compiler-generated target-scoring lambda invoked inside AttributeEvent
        public string _OnAfterInitText_b__8_0();       // Compiler-generated text-formatter lambda returning live energy/cnt display string
    }

    // Sub-species variant (Oblivion-shroom — PlantType.UltimateIceShroom2 [995]; unlocked by AdvBuff 38)
    public class UltimateIceShroom2 : Plant
    {
        public virtual void Start();                             // Initializes Oblivion-shroom and subscribes OnZombieTakeDamage to board damage events
        public virtual void AttributeEvent();                    // Core attack/trigger callback (300 base dmg, ×2 with AdvBuff 38; interval halved with AdvBuff 39)
        public void OnZombieTakeDamage(DamageInfo info);         // Reactive board damage listener intercepting zombie damage events
        public void FromTo(Vector2 from, Vector2 to, int row);   // Projects directional cryo-doom effect/strike from `from` to `to` along lane `row`
        public virtual void DieEventMustExecute(DieReason reason);// Unconditional cleanup & event unsubscription when destroyed, shoveled, or removed
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Energy-Scaled Cryo Barrage & Live HUD Counter (`UltimateIceShroom.cnt`, `limit`, `GetMultiplier`, `OnAfterInitText`):**
   * `UltimateIceShroom` (*Avalanche-shroom*, `275` Sun, `300` HP, `50s` CD) inherits directly from `Plant` and tracks an internal energy/stack count in `cnt` bounded by `limit`, surfaced dynamically on the plant through `OnAfterInitText()` (`_OnAfterInitText_b__8_0`).
   * Its damage/effect scaling passes through `GetMultiplier(float a)` and fires on a `1.5s` base attack cadence via `AnimShoot()` (`300` base attack damage) paired with `spark` discharge VFX.
   * **`AdvBuff 38` (*Cold Front*)** seeds `Avalanche-shroom` with **`+100` Initial Energy** upon placement (`Awake()`), letting it immediately scale up without waiting to build baseline charge.
2. **Radius-Wide Cryo Targeting & Deathrattle (`AttributeEvent`, `AnimShoot`, `DieEvent`, `AdvBuff 39`):**
   * `AttributeEvent()` scans and prioritizes candidate zombie targets using its compiler-generated selector `_AttributeEvent_b__4_0(Zombie z)` to drive avalanche/freezing triggers across its area of effect.
   * **`AdvBuff 39` (*Frozen Horizon*)** doubles (`×2`) `Avalanche-shroom`'s attack radius, substantially widening its freeze/damage envelope across adjacent lanes.
   * Overrides `DieEvent(DieReason)` for final cryo-doom release/cleanup when destroyed.
3. **Oblivion-shroom Sub-Species (`UltimateIceShroom2 : Plant`, `AdvBuff 38` & `39`):**
   * Unlocked by **`AdvBuff 38` (*Cold Front*)** and fused with an additional `DoomShroom` (`325` Sun, `300` HP, `50s` CD).
   * **Separate Sibling Class:** Unlike `Plant` subclasses that inherit their primary Weak-Ultimate form, `UltimateIceShroom2` inherits `Il2Cpp.Plant` directly — it does not share `UltimateIceShroom`'s `cnt`/`limit`/`spark` fields and runs its own event-driven architecture (`PlantData_Default.attackInterval = 0`).
   * **Reactive Damage Listening & Point-to-Point Projection (`Start`, `OnZombieTakeDamage`, `FromTo`, `AttributeEvent`, `DieEventMustExecute`):**
     * Registers `OnZombieTakeDamage(DamageInfo)` during `Start()` to react to damage inflicted on zombies across the board, and unconditionally unregisters/cleans up inside `DieEventMustExecute(DieReason)` so removal or shoveling leaves no stale delegates.
     * Uses `FromTo(Vector2 from, Vector2 to, int row)` and `AttributeEvent()` to launch directional cryo-doom strikes (`300` base damage) between coordinates along lane `row`.
     * **`AdvBuff 38` (*Cold Front*)** doubles (`×2`) `Oblivion-shroom`'s damage, while **`AdvBuff 39` (*Frozen Horizon*)** halves (`÷2`) its attack interval — combining for a `4×` sustained DPS multiplier when both Odyssey modifiers are active.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Avalanche-shroom / Oblivion-shroom Odyssey modifiers (verified against Game v4.1 runtime dump)
bool hasColdFront     = Lawnf.TravelAdvanced((AdvBuff)38); // Unlocks Oblivion-shroom; Avalanche +100 energy; Oblivion dmg x2
bool hasFrozenHorizon = Lawnf.TravelAdvanced((AdvBuff)39); // Avalanche radius x2; Oblivion attack interval halved

// Distinguish Avalanche-shroom vs Oblivion-shroom (both inherit Plant directly, NOT each other)
if (plant.thePlantType == PlantType.UltimateIceShroom)
{
    var avalanche = plant.TryCast<UltimateIceShroom>();
    if (avalanche != null)
    {
        int currentEnergy = avalanche.cnt;
        int energyLimit   = avalanche.limit;
        // Hook UltimateIceShroom.GetMultiplier / AnimShoot / AttributeEvent / DieEvent
    }
}
else if (plant.thePlantType == PlantType.UltimateIceShroom2)
{
    // Note: UltimateIceShroom2 inherits Il2Cpp.Plant directly, NOT UltimateIceShroom
    var oblivion = plant.TryCast<UltimateIceShroom2>();
    if (oblivion != null)
    {
        // Hook UltimateIceShroom2.AttributeEvent / OnZombieTakeDamage / FromTo / DieEventMustExecute
    }
}
```

* **Key Harmony Hook Targets:** `UltimateIceShroom.Awake`, `UltimateIceShroom.GetMultiplier`, `UltimateIceShroom.AnimShoot`, `UltimateIceShroom.AttributeEvent`, `UltimateIceShroom.DieEvent`, `UltimateIceShroom2.AttributeEvent`, `UltimateIceShroom2.OnZombieTakeDamage`, `UltimateIceShroom2.FromTo`, `UltimateIceShroom2.DieEventMustExecute`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
