# Technical Documentation: Ultimate Plant Series & Modifier System

This document provides a technical reference for the **Ultimate Plant Series** in Plants vs. Zombies Fusion, mapping internal assembly types and enumerations to in-game representations, and detailing the associated **Travel Mode Modifiers / Buffs**.

---

## 1. Architectural Representation in Code

Inside `Assembly-CSharp.dll`:
1. **Type Definition:** Each Ultimate plant has a discrete enumeration constant in `PlantType` (typically prefixed with `Ultimate` or `Ulti_`).
2. **Entity Class:** Most Ultimate plants inherit directly from `Plant` or `Shooter` (e.g., `UltimateHypno`, `UltimateGatling`, `UltimateChomper`).
3. **Evolution Configuration (`BaseConfig`):** Evolution lines inherit from `BaseConfig`, exposing `Role`, `Buffs`, and `ReinforcePlant()` methods.

### Inspecting an Ultimate Plant Instance:
```csharp
if (plant.thePlantType == PlantType.UltimateHypno)
{
    var hypno = plant.TryCast<UltimateHypno>();
    if (hypno != null)
    {
        // Execute plant-specific operations
    }
}
```

---

## 2. Comprehensive Ultimate Plant Reference Catalog

> [!NOTE]
> Fields marked with **`[TBD]`** represent entries pending verification of their localized in-game names or specific travel mode modifier mappings.

### 2.1. Hypno & Scaredy Series

| Code Identifier (Class / Enum) | Evolution Line Base | In-Game Identifier | Associated Modifier / Buff Effect |
| :--- | :--- | :--- | :--- |
| `UltimateHypno` | Hypno-shroom / Scaredy | Charmatron | **Dual Modifiers:**<br>• **Modifier 18 (`UltiBuff.18` - Weak Modifier):** Base potency upgrade enhancing hypno bullet effectiveness and charming mechanics.<br>• **Modifier 19 (`UltiBuff.19` - Strong Modifier):** Unlocks the **Level 3** charge tier (`mag3`). Without Modifier 19, charge capacity is restricted to **Level 2** (`mag2`). Consumes metallic buckets via `UseItem()`. |
| `UltimateHypnoDoom` | Hypno + Doom-shroom | [TBD] | [TBD] |
| `UltimateDoomScared` | Scaredy + Doom-shroom | [TBD] | [TBD] |
| `UltimateHypnoPumpkin` | `UltimateHypno` + Pumpkin | Charmatron Pumpkin | **Inherited Modifiers:** Sub-species of `UltimateHypno`. Directly inherits both **Modifier 18** and **Modifier 19** from the base Charmatron archetype. |

---

### 2.2. Peashooter & Sniper Series

| Code Identifier (Class / Enum) | Evolution Line Base | In-Game Identifier | Associated Modifier / Buff Effect |
| :--- | :--- | :--- | :--- |
| `UltimateGatling` | `SuperCherryShooter` (Cherrybomber) + `CherryGatling` | Gatling Cherrybomber | **Dual Modifiers:**<br>• **Modifier 2 (`UltiBuff.2` - Weak Modifier):** Enhances explosive cherry bullet damage / blast potency.<br>• **Modifier 3 (`UltiBuff.3` - Strong Modifier):** Unlocks advanced multi-lane / high-output cherry barrage scaling.<br>• Core kit includes 4-shot 3×3 explosive cherry volleys (`Shoot1` / `Shooting`), cherry-blast immunity (`SuperCherryShooter.TakeDamage`), Star burst (`OnStarUp`), and leader proximity synergy (`Leader_UltimateGatling`). |
| `UltimateHelmetGatling` | Gatling + Helmet | [TBD] | [TBD] |
| `UltimateBigGatling` | Large-frame Gatling | [TBD] | [TBD] |
| `UltimateSniperGatling` | Gatling + Sniper | [TBD] | [TBD] |
| `UltimateMinigun` | Rotary Cannon | [TBD] | [TBD] |
| `UltimateBigSniper` | Heavy Sniper Pea | [TBD] | [TBD] |
| `UltimateDoomGatling` | Gatling + Doom-shroom | [TBD] | [TBD] |

---

### 2.3. Chomper Series

| Code Identifier (Class / Enum) | Evolution Line Base | In-Game Identifier | Associated Modifier / Buff Effect |
| :--- | :--- | :--- | :--- |
| `UltimateChomper` | `SuperChomper` (Chewzilla) + Cherry Chomper | Cherrizilla *(Ultimate Chomper)* | **Dual Modifiers:**<br>• **Modifier 0 (`UltiBuff.0` - Weak Modifier):** Base potency and sustain/bite enhancement.<br>• **Modifier 1 (`UltiBuff.1` - Strong Modifier):** Advanced combat and survivability scaling.<br>• Core kit includes AoE melee biting (`BiteEvent`), explosive cherry projectiles (`AnimShoot` / `SuperShoot`), per-hit damage capping (`LimDamage`), cherry-explosion self-healing (`Recover`), and a 1-HP Undead safeguard (`chomperUndead`). |
| `UltimateBigChomper` | `BigChomper` (Giant Chomper) + Angler Chomper | Titan Angler Maw *(Tyrannoflora Lux)* | **Dual Modifiers:**<br>• **Modifier 34 (`UltiBuff.34` - Weak Modifier):** Base potency, devour, and Lumos/digestion enhancement.<br>• **Modifier 35 (`UltiBuff.35` - Strong Modifier):** Advanced devouring, lure, and combat scaling.<br>• Core kit includes multi-zombie/Gargantuar swallowing (`BigChomper.Chomp` / `CheckBoss`), post-swallow lane-pulling (`SwallowEvent`), Lumos aura state (`add`), reposition handling (`OnMove`), and crush-resistant `TakeDamage`. |
| `GarlicUltimateChomper` | Garlic + `UltimateChomper` | Garlic Cherrizilla | **Inherited Modifiers:** Sub-species of `UltimateChomper` (inherits directly from `UltimateChomper` and overrides `AnimShoot()`). Automatically inherits **Modifier 0** and **Modifier 1** from the base Cherrizilla archetype. |

---

### 2.4. Nut & Defense Series

| Code Identifier (Class / Enum) | Evolution Line Base | In-Game Identifier | Associated Modifier / Buff Effect |
| :--- | :--- | :--- | :--- |
| `UltimateTallNut` | Tall-Nut | Ultimate Tall-Nut | [TBD] |
| `UltimateHugeNut` | Giant Wall-Nut | [TBD] | [TBD] |
| `UltimatePotatoNut` | Potato Mine + Nut | [TBD] | [TBD] |
| `UltimatePortalNut` | Portal Nut | [TBD] | [TBD] |
| `UltimateMachineNut` | Mechanized Nut | [TBD] | [TBD] |
| `UltimateSunNut` | Sunflower + Wall-Nut | [TBD] | [TBD] |

---

### 2.5. Melon & Cabbage Series

| Code Identifier (Class / Enum) | Evolution Line Base | In-Game Identifier | Associated Modifier / Buff Effect |
| :--- | :--- | :--- | :--- |
| `UltimateMelon` | `SuperMelon` (Salad-pult) + Garlic-pult | Wither-pult | **Dual Modifiers:**<br>• **Modifier 12 (`UltiBuff.12` - Weak Modifier):** Raises lane-wide spread-fire activation (`ExtraShoot`) from 42% to 100%.<br>• **Modifier 13 (`UltiBuff.13` - Strong Modifier):** Grants inherent Melon Pot splash amplification (2/3 direct damage as splash) without requiring a Melon Pot, and expands/uncaps poison stacking (including `UltimatePuff` / Decay-pult).<br>• Core kit includes shield-bypassing splitting Garlic Taco projectiles (`GetBulletType` / `UniqueEffect`), chain/spread firing (`ExtraShoot`), and garlic bite cap. |
| `UltimateWinterMelon` | Winter Melon | Ultimate Winter Melon | [TBD] |
| `UltimateMelonCannon` | Melon + Cannon | [TBD] | [TBD] |
| `UltimateCabbage` | Cabbage-pult | Ultimate Cabbage-pult | [TBD] |
| `UltimateCabbageCannon` | Cabbage Cannon | [TBD] | [TBD] |
| `UltimateLunarCabbage` | Lunar Cabbage | [TBD] | [TBD] |

---

### 2.6. Fume & Gloom Series

| Code Identifier (Class / Enum) | Evolution Line Base | In-Game Identifier | Associated Modifier / Buff Effect |
| :--- | :--- | :--- | :--- |
| `UltimateFume` | `IceDoomFume` (Doomicle-shroom) + `IceHypno` | Doominator-shroom | **Dual Modifiers:**<br>• **Modifier 4 (`UltiBuff.4` - Weak Modifier):** Triples Doominator-shroom attack speed (3×) and triples `DoomCactus` (Doominactus) damage (3×).<br>• **Modifier 5 (`UltiBuff.5` - Strong Modifier):** Zombies take 30% of their current HP as damage whenever they thaw.<br>• Core kit includes continuous infinite-range piercing cryo fume (`AttackZombie` / `AttackZombie2`), <50% HP hypnotization (`TrySetMindControl`), mini-doom blasts (`SmallDoom`), and Star burst (`OnStarUp` / `StarAttack`). |
| `UltimatePoisonFume` | Toxic Fume-shroom | [TBD] | [TBD] |
| `UltimateGloom` | `IceGloom` (Cryoom-shroom) + `IceDoomFume` | Oblivion-shroom | **Dual Modifiers:**<br>• **Modifier 10 (`UltiBuff.10` - Weak Modifier):** Boosts craterless on-death Ice-Doom explosion (`DieEvent`) to 1,000,000 damage (vaporizes non-bosses without triggering Jack-in-the-Box blasts).<br>• **Modifier 11 (`UltiBuff.11` - Strong Modifier):** Grants explosion immunity in `TakeDamage(...)` and absorbs explosion damage, triggering a full Doom explosion every 10,000 damage absorbed.<br>• Core kit includes 8-directional cryo spore barrages (`Shoot1` / `AttackZombie2`), Star radial bursts (`OnStarUp` / `StarShoot`), and sub-species **Atomheart Plantern**. |

---

### 2.7. Elemental & Specialized Series

| Code Identifier (Class / Enum) | Evolution Line Base | In-Game Identifier | Associated Modifier / Buff Effect |
| :--- | :--- | :--- | :--- |
| `UltimateTorch` | `SquashTorch` (Infernowood) + Chilli Squash | Inferno-squorch | **Dual Modifiers:**<br>• **Modifier 6 (`UltiBuff.6` - Weak Modifier):** Halves the ignited-projectile threshold (`fireTimes`) required to summon a Chilli Squash.<br>• **Modifier 7 (`UltiBuff.7` - Strong Modifier):** When `SummonPlant(...)` finds no empty tile, unleashes a lane-wide Jalapeño fire wave.<br>• Core kit includes dictionary-driven projectile ignition (`TorchDic` / `OnTriggerEnter2D`), timed cherry synergy (`cherryBoosts` / `GetCherryBoost`), and 1,800-damage lane Jalapeño deathrattle (`DieEvent`). |
| `UltimateStar` | Super Starfruit (Meteofruit) + Magneto-cactus | Astrofruit | **Dual Modifiers:**<br>• **Modifier 8 (`UltiBuff.8` - Weak Modifier):** Doubles base star projectile damage and removes the bullet damage cap.<br>• **Modifier 9 (`UltiBuff.9` - Strong Modifier):** Reduces attack interval down to 0.5s.<br>• Core kit includes full-screen anti-air homing stars (`SearchZombie` / `SetBullet`), light-level & magnetic-network scaling (`GetBulletDamage`), 20s Ultimate Meteor (`SetIFVStars`), and sub-species `UltimateStarBlover` (Astrover). |
| `UltimateStarTorch` | `UltimateTorch` + Starfruit | Infernostar | **Inherited Modifiers:** Sub-species of `UltimateTorch` (`UltimateStarTorch : UltimateTorch`). Inherits **Modifier 6** and **Modifier 7**; overrides `TorchDic` and adds `FireStar(Bullet)` to convert bullets into 2×-damage homing anti-air explosive stars and summons Spicy Starfruits. |
| `UltimateHolyStar` | Celestial Star | [TBD] | [TBD] |
| `UltimateCactus` | Cactus | Ultimate Cactus | [TBD] |
| `UltimateBamboo` | Fusion Bamboo | Ultimate Bamboo | [TBD] |
| `UltimateSpruce` | Spruce Shooter | Ultimate Spruce | [TBD] |
| `UltimateBlover` | Blover | Ultimate Blover | [TBD] |
| `UltimateGatlingBlover` | `UltimateGatling` + Blover | Cherrybomber Drone | **Inherited Modifiers:** Aerial sub-species of `UltimateGatling` that does not occupy ground tiles and syncs firing interval (`coordination` / `UpdateInterval`) with plants underneath it. Inherits **Modifier 2** and **Modifier 3**. |
| `UltimateMagnet` | Magnet-shroom | Ultimate Magnet-shroom | [TBD] |
| `UltimateSunMagnet` | Solar Magnet | [TBD] | [TBD] |
| `UltimateJalapeno` | Jalapeno | Ultimate Jalapeno | [TBD] |
| `UltimateIceShroom` / `IceShroom2` | Ice-shroom | Ultimate Ice-shroom | [TBD] |
| `UltimateIceDoom` | Ice-shroom + Doom | [TBD] | [TBD] |
| `UltimateCannon` | Cob Cannon | Ultimate Cob Cannon | [TBD] |
| `UltimateSunflower` | Sunflower | Ultimate Sunflower | [TBD] |

---

## 3. Travel Mode Modifiers & Dual Modifier Architecture

In the Travel/Adventure game mode, gameplay modifications are enumerated under `UltiBuff` and evaluated through static helper routines:

```csharp
bool isBuffActive = Lawnf.TravelUltimate((UltiBuff)buffIndex);
```

### 3.1. Mathematical Architecture: Weak vs. Strong Modifiers

The internal game engine pairs exactly **two modifiers** to each of the 28 registered Ultimate plants in `TravelUnlocks` (indices 0 to 27):
* **Weak Modifier (Tier 1):** Unlocks base utility, attack enhancement, or preliminary passive effects.
* **Strong Modifier (Tier 2):** Unlocks advanced combat mechanics, secondary forms, or extra level caps.

Because there are 28 Ultimate plants and 56 total `UltiBuff` constants (indices 0 to 55), the engine maps them via direct index parity:

$$\text{Weak Modifier ID} = \text{PlantIndex} \times 2$$
$$\text{Strong Modifier ID} = \text{PlantIndex} \times 2 + 1$$

### 3.2. Index Mapping Table for All 28 Ultimate Plants

| Plant Index (`TravelUnlocks`) | Plant Name | Weak Modifier (`UltiBuff`) | Strong Modifier (`UltiBuff`) | Entity Anatomy & Signatures |
| :---: | :--- | :---: | :---: | :--- |
| **0** | **`UltimateChomper`** | **0** | **1** | [00-ultimate-chomper.md](ultimate-plants/00-ultimate-chomper.md) |
| **1** | **`UltimateGatling`** | **2** | **3** | [01-ultimate-gatling.md](ultimate-plants/01-ultimate-gatling.md) |
| **2** | **`UltimateFume`** | **4** | **5** | [02-ultimate-fume.md](ultimate-plants/02-ultimate-fume.md) |
| **3** | **`UltimateTorch`** | **6** | **7** | [03-ultimate-torch.md](ultimate-plants/03-ultimate-torch.md) |
| **4** | **`UltimateStar`** | **8** | **9** | [04-ultimate-star.md](ultimate-plants/04-ultimate-star.md) |
| **5** | **`UltimateGloom`** | **10** | **11** | [05-ultimate-gloom.md](ultimate-plants/05-ultimate-gloom.md) |
| **6** | **`UltimateMelon`** | **12** | **13** | [06-ultimate-melon.md](ultimate-plants/06-ultimate-melon.md) |
| 7 | `UltimateCannon` | 14 | 15 | `[TBD]` |
| 8 | `UltimateTallNut` | 16 | 17 | `[TBD]` |
| **9** | **`UltimateHypno`** | **18** | **19** | [09-ultimate-hypno.md](ultimate-plants/09-ultimate-hypno.md) |
| 10 | `UltimateBigGatling` | 20 | 21 | `[TBD]` |
| 11 | `UltimateCabbage` | 22 | 23 | `[TBD]` |
| 12 | `UltimatePumpkin` | 24 | 25 | `[TBD]` |
| 13 | `UltimateSpring` | 26 | 27 | `[TBD]` |
| 14 | `UltimateKelp` | 28 | 29 | `[TBD]` |
| 15 | `UltimateCorn` | 30 | 31 | `[TBD]` |
| 16 | `UltimateSpruce` | 32 | 33 | `[TBD]` |
| **17** | **`UltimateBigChomper`** | **34** | **35** | [17-ultimate-big-chomper.md](ultimate-plants/17-ultimate-big-chomper.md) |
| 18 | `UltimateExplodeCannon` | 36 | 37 | `[TBD]` |
| 19 | `UltimateSunflower` | 38 | 39 | `[TBD]` |
| 20 | `UltimateWinterMelon` | 40 | 41 | `[TBD]` |
| 21 | `UltimateCattail` | 42 | 43 | `[TBD]` |
| 22 | `UltimateSeaShroom` | 44 | 45 | `[TBD]` |
| 23 | `UltimateJalapeno` | 46 | 47 | `[TBD]` |
| 24 | `UltimateLanternSplit` | 48 | 49 | `[TBD]` |
| 25 | `UltimateHelmetGatling` | 50 | 51 | `[TBD]` |
| 26 | `UltimateHugeNut` | 52 | 53 | `[TBD]` |
| 27 | `UltimateFurnace` | 54 | 55 | `[TBD]` |

### 3.3. Case Study: Charmatron (`UltimateHypno`) Modifiers
* **Plant Index:** 9 (`TravelUnlocks.UltimateHypno`).
* **Modifier 18 (`(UltiBuff)18` - Weak):** Evaluated by the engine via `Lawnf.TravelUltimate((UltiBuff)18)` or `TravelMgr.Instance.WeakUltiPlantBuffUnlock(PlantType.UltimateHypno)`. Enhances base charm attack mechanics.
* **Modifier 19 (`(UltiBuff)19` - Strong):** Evaluated via `Lawnf.TravelUltimate((UltiBuff)19)` or `TravelMgr.Instance.StrongUltiPlantBuffUnlock(PlantType.UltimateHypno)`. Enables the third charge level (`mag3`), permitting Level 3 saturation. Default saturation limit is Level 2 (`mag2`).

### 3.4. Sub-Species Variants & Modifier Inheritance

In PvZ Fusion, core Ultimate plants frequently have **Sub-Species (Sub-Ultimate variants)** resulting from secondary plant fusions (e.g., combining an Ultimate plant with Pumpkin, Garlic, or Cherry):

* **Archetype Linking (`MixData.BaseOfUltimatePlants`):**
  The engine maintains an internal association table (`BaseOfUltimatePlants`) in `MixData` that maps secondary sub-species back to their primary Ultimate root:
  $$\text{Sub-Species (e.g., UltimateHypnoPumpkin)} \xrightarrow{\text{BaseOfUltimatePlants}} \text{Primary Archetype (UltimateHypno)}$$

* **Shared Modifier Application:**
  Any Weak or Strong modifier unlocked for the primary Ultimate archetype (e.g., Modifier 18 and Modifier 19 for `UltimateHypno`) **automatically applies to all corresponding sub-species variants** (such as `UltimateHypnoPumpkin`).

* **Implementation Guidelines for Mod Developers:**
  When implementing automation, scanning routines, or stat modifiers, targeting only the primary `PlantType` enumeration will inadvertently ignore sub-species variants active on the board:


---

## 4. Entity Anatomy & Decompiled Class Signatures

Detailed per-plant class signatures (from `Assembly-CSharp.dll`), inheritance hierarchies, and internal mechanics breakdowns are organized individually under **`docs/ultimate-plants/`** (one file per Ultimate plant, indexed `00`–`27`):

* **[Ultimate Plant Anatomy Directory](ultimate-plants/README.md)**
  * [00. `UltimateChomper` (Cherrizilla)](ultimate-plants/00-ultimate-chomper.md)
  * [01. `UltimateGatling` (Gatling Cherrybomber)](ultimate-plants/01-ultimate-gatling.md)
  * [02. `UltimateFume` (Doominator-shroom)](ultimate-plants/02-ultimate-fume.md)
  * [03. `UltimateTorch` (Inferno-squorch)](ultimate-plants/03-ultimate-torch.md)
  * [04. `UltimateStar` (Astrofruit)](ultimate-plants/04-ultimate-star.md)
  * [05. `UltimateGloom` (Oblivion-shroom)](ultimate-plants/05-ultimate-gloom.md)
  * [06. `UltimateMelon` (Wither-pult)](ultimate-plants/06-ultimate-melon.md)
  * [09. `UltimateHypno` (Charmatron)](ultimate-plants/09-ultimate-hypno.md)
  * [17. `UltimateBigChomper` (Titan Angler Maw)](ultimate-plants/17-ultimate-big-chomper.md)

Next: [Technical Documentation: Auxiliary Systems: Zombies, Buckets & Lawnf Utilities](04-other-entities.md)
