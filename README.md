# Plants vs. Zombies Fusion - Mods

Quality-of-life and balance mods for **Plants vs. Zombies Fusion** (built for **MelonLoader**).

---

## How to Install

1. Make sure **MelonLoader** is installed in your Plants vs. Zombies Fusion game folder.
2. Download the latest `.dll` files (or `PvZ_Fusion_Mods_All_*.zip`) from **[Releases](../../releases)**.
3. Copy the `.dll` mod file(s) you want into your game's `Mods/` folder.
4. Launch the game — mods load automatically!

> [!TIP]
> After running the game once, you can customize mod numbers and toggle features in `UserData/MelonPreferences.cfg` inside your game folder.

---

## Available Mods

### 1. Titan Angler Maw Fix & Rework (`UltimateBigChomperFix.dll` — v1.2.1)

Reworks **Titan Angler Maw** *(Tyrannoflora Lux)* so it plays like a real 2-tile frontline Titan instead of a fragile gimmick plant:

* **+4,000 Base Max HP:** Boosts its base health so it can survive on the frontline while digesting zombies.
* **New Innate Passive — Devour AoE Heal & Shield *(No Modifier Required)*:**
  * Every time Titan Angler Maw swallows a non-boss zombie, it heals all nearby plants in a **5×5 area around its 2-tile body** (6×5 tiles total), scaled off the swallowed zombie's HP (default **15%**).
  * **Cursed Cleansing Priority:** Healing always prioritizes cleansing **Cursed** status and restoring missing HP first.
  * **Overheal to Shield:** Any leftover healing beyond a plant's Max HP is converted into **Shield**, capped at **50% of that plant's Max HP**.
* **2× Range Modifier Bug Fix:** Fixes the broken Odyssey/Travel range modifier so unlocking it properly doubles Titan Angler Maw's bite/devour range.
* **Full-Board Lumos Upgrade:** Expands its 5×5 Lumos Level modifier to illuminate the **entire lawn**.

#### Player Settings (`UserData/MelonPreferences.cfg` → `[UltimateBigChomperFix]`)
| Setting | Default | What it does |
| :--- | :---: | :--- |
| `BonusMaxHealth` | `4000` | Extra base Max HP added to Titan Angler Maw |
| `DevourHealEnabled` | `true` | Enable/disable the devour AoE heal & shield passive |
| `DevourHealScale` | `0.15` | % of swallowed zombie HP converted to AoE heal (`0.15` = 15%) |
| `OverhealToShieldRatio` | `1.0` | Conversion rate from leftover healing to Shield (`1.0` = 100%) |
| `DevourHealGridRadius` | `2` | Tile radius around its 2-tile body (`2` = 6×5 area) |
| `RangeMultiplier` | `2.0` | Range multiplier when the range modifier is unlocked |
| `FullBoardLumosEnabled` | `true` | Expand the 5×5 Lumos modifier to cover the whole lawn |

---

### 2. Charmatron Auto Feed (`CharmatronAutoFeedMetalObject.dll` — v1.0.7)

* **Automatic Bucket Feeding:** Automatically collects dropped metallic buckets and helmets on the lawn and feeds them to **Charmatron** (and **Charmatron Pumpkin**) whenever they need charge.
* **Smart Charge Cap:** Stops at **Level 2** by default, and automatically upgrades to **Level 3** once its Odyssey modifier is unlocked.

---

## For Modders & Developers

Interested in how these mods work or want to build your own? Check out the **[Modding Documentation & Build Guide](docs/README.md)**.
