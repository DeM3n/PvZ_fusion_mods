# Plants vs. Zombies Fusion - Mods

Quality-of-life and balance mods for **Plants vs. Zombies Fusion** (built for **MelonLoader**).

---

## Compatibility

| PvZ Fusion Version | Recommended Mod Release |
| :--- | :--- |
| **v4.1+** | **[Latest Release](../../releases/latest)** (`v1.4.0+`) |
| **Older versions (< v4.1)** | **[v1.3.0](../../releases/tag/v1.3.0)** |

> [!NOTE]
> Previous releases stay available under **[Releases](../../releases)** — players on older game versions can download `v1.3.0` anytime. See **[CHANGELOG.md](CHANGELOG.md)** for full release history.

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

### 1. Titan Angler Maw Fix & Rework (`UltimateBigChomperFix.dll` — v1.2.6)

Reworks **Titan Angler Maw** *(Tyrannoflora Lux)* so it plays like a real 2-tile frontline Titan instead of a fragile gimmick plant:

* **+4,000 Base Max HP:** Boosts its base health so it can survive on the frontline while digesting zombies.
* **New Innate Passive — Devour AoE Heal & Shield *(No Modifier Required)*:**
  * Every time Titan Angler Maw swallows a non-boss zombie, it heals all nearby plants in a **5×5 area around its 2-tile body** (6×5 tiles total), scaled off the swallowed zombie's HP (default **2%**).
  * **Cursed Cleansing Priority:** Healing always prioritizes cleansing **Cursed** status and restoring missing HP first.
  * **Overheal to Shield:** Any leftover healing beyond a plant's Max HP is converted into **Shield**, capped at **50% of that plant's Max HP**.
* **2× Range Modifier Bug Fix:** Fixes the broken Odyssey/Travel range modifier so unlocking it properly doubles Titan Angler Maw's bite/devour range.
* **Full-Board Lumos Upgrade:** Expands its 5×5 Lumos Level modifier to illuminate the **entire lawn**.

#### Player Settings (`UserData/MelonPreferences.cfg` → `[UltimateBigChomperFix]`)
| Setting | Default | What it does |
| :--- | :---: | :--- |
| `BonusMaxHealth` | `4000` | Extra base Max HP added to Titan Angler Maw |
| `DevourHealEnabled` | `true` | Enable/disable the devour AoE heal & shield passive |
| `DevourHealScale` | `0.02` | % of swallowed zombie HP converted to AoE heal (`0.02` = 2%) |
| `OverhealToShieldRatio` | `1.0` | Conversion rate from leftover healing to Shield (`1.0` = 100%) |
| `DevourHealGridRadius` | `2` | Tile radius around its 2-tile body (`2` = 6×5 area) |
| `RangeMultiplier` | `2.0` | Range multiplier when the range modifier is unlocked |
| `FullBoardLumosEnabled` | `true` | Expand the 5×5 Lumos modifier to cover the whole lawn |

---

### 2. Charmatron Auto Feed (`CharmatronAutoFeedMetalObject.dll` — v1.0.10)

* **Automatic Bucket Feeding:** Automatically collects dropped metallic buckets and helmets on the lawn and feeds them to **Charmatron** (and **Charmatron Pumpkin**) whenever they need charge.
* **Smart Charge Cap:** Stops at **Level 2** by default, and automatically upgrades to **Level 3** once its Odyssey modifier is unlocked.

---

### 3. Synergy Icon Preview (`SynergyIconPreview.dll` — v1.1.2)

Replaces the generic placeholder **EndoFlame** preview on **Odyssey Synergy Modifiers** with a side-by-side live preview of **both paired plants** required by each synergy:

![Synergy Icon Preview](assets/synergy-icon-preview.png)

* **Works Everywhere Modifiers Appear:** Automatically displays dual-plant previews in the **Almanac** (Synergy/Combo Modifiers), **Odyssey Shop**, and **In-Game Buff Selection & Look Modifiers** menus.
* **All 11 Odyssey Synergy Modifiers Supported:** Covers every Synergy Modifier (`Eternal Bulwark`, `Astral Convergence`, `Total Firepower`, `Celestial Beacon`, `Event Horizon`, `Heaven's Wrath`, and all remaining pairs).
* **Customizable Layout:** Easily tweak plant size and horizontal/vertical spacing in `MelonPreferences.cfg`.

#### Player Settings (`UserData/MelonPreferences.cfg` → `[SynergyIconPreview]`)
| Setting | Default | What it does |
| :--- | :---: | :--- |
| `Enabled` | `true` | Enable/disable dual-plant Synergy Modifier previews |
| `PlantScale` | `0.65` | Scale multiplier for each of the two plants in the preview box |
| `OffsetX` | `0.72` | Horizontal separation between the left and right plant |
| `OffsetY` | `0.0` | Vertical offset for both plants |
| `DumpComboBuffIds` | `false` | Export Almanac Synergy Modifier IDs to `UserData/SynergyComboBuffs_Dump.txt` (for debugging/updates) |

---

### 4. Laser Pumpkin Omni Inherit (`LaserPumpkinOmniInherit.dll` — v1.2.3)

**Laser Pumpkin** (`UltimatePumpkin`) and **Chaser Pumpkin** (`CherryUltimatePumpkin`) inherit both of **Omni Pumpkin**'s (`IFVPumpkin` / *多功能南瓜*) Odyssey modifiers:

* **Magnetic System "Counts as 2" (`磁能科技`):** Every connected Laser/Chaser Pumpkin adds `+1` extra `magnetCount` (counting as **2**) to its entire Magnetic System network via `MagnetSystem.MagnetSystemUpdate` → `Plant.UpdateMagnetCount(int)`.
* **Magnetic Shield "On Entry" (`磁力护盾`):**
  * **Preserves Existing Shield on Conversion:** When `UltimatePumpkin.Samer()` converts an Omni Pumpkin into a Laser Pumpkin, the old Omni Pumpkin's remaining shield is preserved on the new Laser Pumpkin.
  * **Triggers On-Entry Shield:** Whenever a Laser/Chaser Pumpkin enters the lawn (planted, fused, converted, or reloaded on a new stage), it grants `100 × magnetCount` shield to all magnetic plants in its connected Magnetic System.
  * **Optional Next-Round Re-Apply:** Set `ReapplyShieldOnNextRound = true` to also re-trigger on `Board.StartNextRound`.

#### Player Settings (`UserData/MelonPreferences.cfg` → `[LaserPumpkinOmniInherit]`)
| Setting | Default | What it does |
| :--- | :---: | :--- |
| `Enabled` | `true` | Master switch |
| `IncludeChaserPumpkin` | `true` | Also apply to Chaser Pumpkin (`CherryUltimatePumpkin`) |
| `InheritMagnetSystemCount` | `true` | Count Laser/Chaser Pumpkins as 2 in Magnetic System when Omni's modifier is active |
| `PreserveShieldOnConversion` | `true` | Keep Omni Pumpkin's remaining shield when converted by `Samer()` |
| `InheritOnEntryShield` | `true` | Trigger Omni's on-entry Magnetic Shield when Laser/Chaser Pumpkin enters |
| `ShieldPerMagnetPlant` | `100` | Shield per magnetic plant count on entry (`100 × magnetCount`) |
| `ReapplyShieldOnNextRound` | `false` | Also re-trigger on-entry shield on `Board.StartNextRound` |
| `OmniMagnetCountBuffId` | `-1` | Override `AdvBuff` ID for count-as-2 (`-1` = auto) |
| `OmniShieldBuffId` | `-1` | Override `AdvBuff` ID for shield (`-1` = auto) |

---

### 5. Affinity HUD TFT

`AffinityHudTFT.dll` v1.2.0 replaces the plain text affinity banner in Investment Mode with a Teamfight Tactics style heads-up display on the left side of the screen.

| Affinity list | Hover panel |
| :---: | :---: |
| ![Affinity HUD list](assets/affinity-hud-tft-list.png) | ![Affinity HUD hover panel](assets/affinity-hud-tft-hover.png) |

* **Six tier badges.** Each affinity row shows a hexagon badge with a dark monochrome icon and a plant count box. Standard thresholds progress through inactive gray, bronze, silver, gold, and prismatic diamond up to the vanilla maximum. Any expanded capstone threshold above the vanilla maximum ascends to Imperial Jade, which sorts above diamond and animates rotating internal crystal refraction with twinkling corner stars and drifting banner motes.
* **Custom icons.** All 18 Investment Mode affinities and custom affinity 19 Overchargers from `InvestmentAffinityExpanded.dll` have dedicated monochrome icons packed inside the mod file. The list sorts active rows by tier and plant count, and each row highlights the current threshold in its progression strip.
* **Hover panel.** Moving the cursor over a row opens a panel to the right. The panel shows the affinity name, the unlocked count over the maximum count, a summary line, every threshold effect from game data, and a grid of plant icons. Unlocked plants appear in full color with a green corner dot, and the panel dims locked plants. Clicking a row opens `TravelSynergyMenu`.
* **Collapse and pages.** The top toggle button collapses the list into a single column of hexagons so the display stays clear of seed cards. When more affinities are active than fit on one page, bottom arrow buttons switch between pages.
* **Overlay rendering.** The display renders on a dedicated screen space overlay canvas above lawn plants, flame particles, and seed card cost numbers. The display hides when `TravelSynergyMenu` opens.

#### Player settings

Edit `[AffinityHudTFT]` in `UserData/MelonPreferences.cfg` after running the game once.

| Setting | Default | What it does |
| :--- | :---: | :--- |
| `Enabled` | `true` | This setting turns the Affinity HUD on or off. |
| `HudScale` | `1.0` | This setting scales the display between 0.5 and 2.0. |
| `OffsetX` | `14.0` | This setting shifts the display from the left edge in 1920 by 1080 canvas pixels. |
| `OffsetY` | `-125.0` | This setting shifts the display from the top edge in 1920 by 1080 canvas pixels, and negative values move it down. |
| `StartCollapsed` | `false` | This setting starts the display collapsed to a single hexagon column. |
| `HideInactiveAffinities` | `false` | This setting hides affinities that have not reached their first threshold. |
| `ShowZeroCountAffinities` | `false` | This setting includes affinities with zero unlocked plants in the list. |
| `PrismaticAnimation` | `true` | This setting animates the color shift on diamond badges and the rotating crystal refraction and twinkling motes on Imperial Jade badges. |
| `ShowPlantIconsInTooltip` | `true` | This setting shows the plant icon grid at the bottom of the hover panel. |
| `MaxVisibleRows` | `10` | This setting limits how many affinity rows appear per page before pagination starts. |

---

### 6. Investment Affinity Expanded

`InvestmentAffinityExpanded.dll` v1.1.0 assigns Investment Mode affinities to 35 Odyssey plants that PvZ Fusion v4.1 leaves unassigned, adds 1 expanded capstone milestone to 17 vanilla affinities, enforces SP Evolution unlock checks for SP plants, and adds custom affinity 19 Overchargers.

* **Expanded affinity pool.** The mod registers 35 missing Odyssey plants into existing affinities 1 through 18. The four groups cover 6 SP variants, 7 sub-species, 8 Strong-Ultimate plants, and 14 Weak-Ultimate plants. Every added plant counts toward threshold progression and receives live affinity buffs during a match.
* **Expanded capstone milestones.** Seventeen vanilla affinities (all except Magnetrons) gain 1 higher capstone threshold matched to their expanded plant pool. A dynamic pool guard hides any capstone whose threshold exceeds the registered pool when a plant group toggle is disabled. Cold Core threshold 3 adds a global 25 percent independent damage boost, 15 percent global damage reduction, and a 20 second Glacial Pulse that chills and damages all zombies.
* **SP Evolution unlock rule.** All 10 SP plants in `TravelDictionary.SpPlants` require their SP Evolution unlock from `AdvBuff 7000` through `7004` before they contribute to an affinity. Buying regular Weak-Ultimate modifiers alone no longer counts locked SP plants.
* **Custom affinity 19 Overchargers.** Five ability-driven Ultimate plants belong to Overchargers: `UltimateCactus`, `UltimateCattail`, `UltimateIceDoom`, `UltimateHelmetGatling`, and `UltimatePortalSniper`. Reaching thresholds 2, 3, and 5 grants a 35 percent, 65 percent, or 100 percent chance to trigger a second consecutive ability cast. The same thresholds add a 30 percent, 60 percent, or 100 percent ability damage bonus.
* **Sequential execution.** Second casts run back to back instead of spawning simultaneous bullet waves. `UltimateHelmetGatling` doubles overdrive duration from 5 seconds to 10 seconds. `UltimateCactus` measures the first burst duration and stops the second burst after the same duration. `UltimateCattail` queues a second Heatbeam 0.15 seconds after `AnimLaserOver`. `UltimateIceDoom` queues a second portal or explosion wave after 0.35 seconds. `UltimatePortalSniper` queues a follow-up strike after 0.15 seconds on a live target.

#### Player settings

Edit `[InvestmentAffinityExpanded]` in `UserData/MelonPreferences.cfg` after running the game once.

| Setting | Default | What it does |
| :--- | :---: | :--- |
| `Enabled` | `true` | This setting turns the mod on or off. |
| `EnableSpVariants` | `true` | This setting registers affinities for the 6 missing SP Weak-Ultimate variants. |
| `EnableMissingSubSpecies` | `true` | This setting registers affinities for the 7 missing sub-species. |
| `EnableStrongUltimates` | `true` | This setting registers affinities for the 8 missing Strong-Ultimate plants. |
| `EnableWeakUltimates` | `true` | This setting registers affinities for the 14 missing Weak-Ultimate plants. |
| `EnableOverchargersAffinity` | `true` | This setting enables custom affinity 19 Overchargers. |
| `EnableExpandedMilestones` | `true` | This setting adds 1 expanded Imperial Jade capstone milestone to 17 vanilla affinities (all except Magnetrons). |
| `RequireSpUnlockForAffinity` | `true` | This setting blocks all 10 SP plants from contributing until their `AdvBuff 7000` through `7004` SP Evolution is unlocked. |
| `DebugLogOverchargers` | `false` | This setting logs Overchargers Double Cast activations to the MelonLoader console. |
| `DebugLogExpandedMilestones` | `false` | This setting logs expanded milestone top-ups and Cold Core Glacial Pulses to the MelonLoader console. |

---

### 7. Ultimate Portal Sniper Fix

`UltimatePortalSniperFix.dll` v1.0.1 fixes two vanilla bugs in `UltimatePortalSniper` that drop 6-hit combo shots and freeze invincible zombies in stasis.

* **Smart retargeting on 6-hit combos.** In vanilla, `PortalSniper.Shoot1` runs 0.233 seconds after 8 shots from other slow `SniperPea` plants reset `Plant.attributeCount` to 0. If `targetZombie` dies before or during the volley, the 6-hit loop stops early and loses the remaining hits. The mod replaces invalid targets before `Shoot1` begins and retargets leftover hits onto live zombies until all 6 hits fire. Retargeted hits still increment `SniperPea.attackCount` for the 1,000,000 damage headshot and apply Odyssey modifiers `UltiBuff.50` and `UltiBuff.51`.
* **Invincible stasis guard.** Every hit in `PortalSniper.AttackZombie` applies 4 seconds of `EffectType.Portal` stasis. If a zombie enters an invincible animation state such as `Paper_losePaper` on Newspaper or DoomPaper zombies, repeated hits freeze that animation and trap the zombie in invincibility. The mod blocks `Zombie.SetPortaled` and clears active `EffectType.Portal` when a zombie is in an invincible state or takes 0 combined health and armor damage.
* **Invincible target skip.** `UltimatePortalSniper` skips invincible zombies during `SniperPea.SearchUniqueZombie`, `SniperPea.SearchZombie`, and mid-combo hits. The mod skips any zombie that takes 0 real damage for 1.5 seconds. The skip ends early when the zombie changes to a non-invincible status.

#### Player settings

Edit `[UltimatePortalSniperFix]` in `UserData/MelonPreferences.cfg` after running the game once.

| Setting | Default | What it does |
| :--- | :---: | :--- |
| `Enabled` | `true` | This setting turns the mod on or off. |
| `EnableComboSmartRetarget` | `true` | This setting retargets dead, null, or invincible zombies so the 8-shot combo completes all 6 hits. |
| `EnableIFrameStasisGuard` | `true` | This setting blocks and removes `EffectType.Portal` on invincible zombies and zero-damage hits. |
| `EnableIFrameTargetSkip` | `true` | This setting makes `UltimatePortalSniper` skip invincible zombies when selecting targets. |
| `IFrameSkipSeconds` | `1.5` | This setting controls how many seconds `UltimatePortalSniper` skips a zombie after a zero-damage hit. |
| `DebugLog` | `false` | This setting prints retarget, stasis guard, and target skip events to the MelonLoader console. |
| `DebugLogFile` | `false` | This setting writes debug logs to `UserData/UltimatePortalSniperFix.log`. |

---

## For Modders & Developers

Interested in how these mods work or want to build your own? Check out the **[Modding Documentation & Build Guide](docs/README.md)**.
