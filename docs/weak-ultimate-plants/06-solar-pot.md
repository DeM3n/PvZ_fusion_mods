# Entity Anatomy: `SolarPot` (Radiant Pot)

* **AdvBuff Pair Index:** `06` (`AdvBuff 12` / `13` — Non-Shop Odyssey Line)
* **PlantType IDs:** `SolarPot` (`936`, *Radiant Pot*) | Aquatic Counterpart: `SolarLily` (`950`, *Solar Lily* / *Radiant Pad*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `SolarPot` *(Radiant Pot)*: `300` HP | `0` attack dmg | `15s` base produce interval *(dynamically scales down to `3s` at low Sun)* | `475` Sun | `50s` CD
  * `SolarLily` *(Solar Lily / Radiant Pad)*: `300` HP | `0` attack dmg | `15s` base produce interval | `475` Sun | `50s` CD
* **Travel Mode Modifiers (`AdvBuff`, Game v4.1):**
  * **`AdvBuff 12` (*Penny Pincher*):** Caps the coin upgrade cost from **Silver Pots** (`SilverPot`, `1136`) to **Golden Pots** (`GoldPot`, `1137`) at **8,000 Coins** (`8k`).
  * **`AdvBuff 13` (*Solar Economy*):** Coins exceeding the maximum coin capacity (`Board.maxMoney`) are automatically converted into **Sun** at a **2:1** ratio (`2` overflow Coins → `1` Sun).
* **Evolution Recipe (`BaseOfUltimatePlants`):** `Pot` (`27`) + `Marigold` (`31`) → `SilverPot` (`1136`) → *(Coin upgrade)* `GoldPot` (`1137`) + `SunFlower` (`1`) → `SolarPot` (`936`) *(Base seeds in `MixData.BaseOfUltimatePlants`: `SunFlower (1)` + `Marigold (31)` + `Pot (27)` for both `SolarPot (936)` and `SolarLily (950)`).*
* **Inheritance Chain:**
  * Land carrier: `Plant` $\rightarrow$ `Pot` $\rightarrow$ `MoneyPot` $\rightarrow$ `SolarPot`
  * Aquatic carrier (`PlantType.SolarLily` = `950`): `Plant` $\rightarrow$ `LilyPad` $\rightarrow$ `SolarPad` *(no `Il2Cpp.SolarLily` class exists in `Assembly-CSharp.dll`)*
* **Related Carrier Classes:** `MoneyPot` *(shared base class for `SilverPot` / `GoldPot` and parent of `SunPot`)*, `SolarPad` *(dedicated water-lane C# class backing `PlantType.SolarLily`)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (shared by SilverPot [1136] and GoldPot [1137]; inherits Pot carrier mechanics)
    public class MoneyPot : Pot
    {
        public virtual void Tick(float dt);           // Advances production timers and pot carrier upkeep
        public virtual void MarigoldUpdate(float dt); // Coin-production timer tick for Marigold-line pots
        public IEnumerator Bright();                  // Flash / glow coroutine played right before payout
        public virtual void Produce();                // Spawns Silver/Gold coin payouts
    }

    // Primary Weak-Ultimate tier (Radiant Pot — PlantType.SolarPot [936])
    public class SolarPot : MoneyPot
    {
        public virtual void Produce();                           // Outputs combined Sun + Coin payout (50 Sun & 300 Coins)
        public virtual void MarigoldUpdate(float dt);            // Dynamic Sun-scaled production cadence (clamped 3s..15s)
        public virtual void DieEventMustExecute(DieReason reason); // Unconditional cleanup of carrier / economy state on removal
    }

    // Aquatic counterpart class (Solar Lily / Radiant Pad — backs PlantType.SolarLily [950]; no Il2Cpp.SolarLily class exists)
    public class SolarPad : LilyPad
    {
        public void Produce();                                   // Water-lane Radiant Sun + Coin payout
        public virtual void Tick(float dt);                      // Advances aquatic carrier & production timers
        public virtual void ProducerUpdate(float dt);            // Dynamic Sun-scaled production loop mirroring SolarPot.MarigoldUpdate
        public IEnumerator Bright();                             // Pre-payout glow coroutine
        public virtual void MixUpdate();                         // Handles LilyPad-based terrain/fusion updates on water tiles
        public virtual void DieEventMustExecute(DieReason reason); // Unconditional aquatic carrier cleanup on removal
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Silver → Gold → Radiant Carrier Progression (`MoneyPot` → `SolarPot`):**
   * `SilverPot` (`1136`, `25` Sun, `25s` interval) and `GoldPot` (`1137`, `9,999` Sun sentinel cost, `90s` CD) have no separate C# subclasses in `Assembly-CSharp.dll` — both run on `Il2Cpp.MoneyPot : Pot`.
   * Upgrading a `SilverPot` into a `GoldPot` with Coins normally escalates sharply per pot on the lawn; **`AdvBuff 12` (*Penny Pincher*)** caps that upgrade cost at **`8,000` Coins (`8k`)**, making mass Radiant Pot setups economical in Odyssey runs.
   * Fusing `SunFlower` (`1`) onto a `GoldPot` produces `SolarPot` (`936`, *Radiant Pot*), inheriting `Pot` / `MoneyPot` carrier placement and Golden Pot ultimate-trigger synergy for the plant seated on top.
2. **Dynamic Sun-Scaled Economy (`MarigoldUpdate`, `Produce`, `Bright`):**
   * `SolarPot.Produce()` generates both **Sun and Coins** (`50` Sun + `300` Coins per cycle), heralded by `MoneyPot.Bright()`.
   * Rather than using a flat `15s` timer, `SolarPot.MarigoldUpdate(float dt)` dynamically adjusts the payout interval according to current Sun reserves ($\text{interval} = \operatorname{clamp}(\text{CurrentSun} / 1000,\; 3\text{s},\; 15\text{s})$) — accelerating up to **5× faster** (`3s`) when Sun is scarce and settling at the `15s` `produceInterval` ceiling when Sun is abundant.
   * `DieEventMustExecute(DieReason)` ensures carrier/economy bookkeeping is cleaned up unconditionally regardless of how the pot is destroyed, shoveled, or overwritten.
3. **Overflow Coin-to-Sun Conversion (`AdvBuff 13` — *Solar Economy*):**
   * When **`AdvBuff 13`** is active, any Coins gained beyond `Board.maxMoney` (tracked through `Board.GetMoney(float)` / `Board.theMoney`) are automatically converted into **Sun** at a **2:1** rate (`2` excess Coins → `1` Sun), turning capped-out coin farms into continuous Sun income.
4. **Aquatic Counterpart Implementation (`PlantType.SolarLily` → `Il2Cpp.SolarPad`):**
   * `PlantType.SolarLily` (`950`) shares identical `PlantData_Default` stats (`300` HP, `15s` produce interval, `475` Sun, `50s` CD) and `BaseOfUltimatePlants` ingredients (`SunFlower`, `Marigold`, `Pot`) with `SolarPot`, serving as the water-tile / terrain-shifted counterpart (*Solar Lily* / *Radiant Pad*).
   * In `Assembly-CSharp.dll`, there is **no `Il2Cpp.SolarLily` class**; instead, `PlantType.SolarLily` is backed by **`Il2Cpp.SolarPad : LilyPad`**, which reimplements `Produce()`, `Tick(float)`, `ProducerUpdate(float)`, `Bright()`, `MixUpdate()`, and `DieEventMustExecute(DieReason)` on top of the `LilyPad` water-carrier base rather than `Pot` / `MoneyPot`.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Radiant Pot Odyssey modifiers (verified against Game v4.1 runtime dump)
bool hasPennyPincher = Lawnf.TravelAdvanced((AdvBuff)12); // SilverPot -> GoldPot upgrade capped at 8,000 Coins
bool hasSolarEconomy = Lawnf.TravelAdvanced((AdvBuff)13); // Overflow Coins beyond Board.maxMoney -> Sun (2:1)

// Distinguish land Radiant Pot (SolarPot) vs aquatic Solar Lily (backed by SolarPad)
if (plant.thePlantType == PlantType.SolarPot)
{
    var radiantPot = plant.TryCast<SolarPot>();
    // Hook SolarPot.Produce / SolarPot.MarigoldUpdate / SolarPot.DieEventMustExecute
}
else if (plant.thePlantType == PlantType.SolarLily)
{
    // Note: PlantType.SolarLily (950) uses Il2Cpp.SolarPad (: LilyPad), NOT SolarPot
    var solarPad = plant.TryCast<SolarPad>();
    // Hook SolarPad.Produce / SolarPad.ProducerUpdate / SolarPad.MixUpdate
}

// Inspect current Board economy state (Coin cap & Sun reserves)
Board board = Board.Instance;
if (board != null)
{
    int currentMoney = board.theMoney;
    int moneyCap     = board.maxMoney;
    int currentSun   = board.theSun;
}
```

* **Key Harmony Hook Targets:** `SolarPot.Produce`, `SolarPot.MarigoldUpdate`, `SolarPot.DieEventMustExecute`, `MoneyPot.Tick`, `SolarPad.Produce`, `SolarPad.ProducerUpdate`, `SolarPad.MixUpdate`, `SolarPad.DieEventMustExecute`, `Board.GetMoney`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
