# Technical Documentation: Weak-Ultimate Plant Series & `AdvBuff` Modifier System

This document provides a technical reference for the **Weak-Ultimate (Non-Shop Odyssey) Plant Series** in Plants vs. Zombies Fusion (**verified against Game v4.1** runtime dump & `Assembly-CSharp.dll`).

> [!IMPORTANT]
> **Distinction from Strong-Ultimate Plants ([03-ultimate-plants-and-modifiers.md](03-ultimate-plants-and-modifiers.md)):**
> * **Strong-Ultimate (Epic / Shop-Unlocked, 28 lines):** Must be unlocked in the Odyssey Shop (`TravelUnlocks 0..27`) before fusing; modifiers live in **`Il2Cpp.UltiBuff` (`0..55`)** and are queried via `Lawnf.TravelUltimate((UltiBuff)id)`. Per-plant anatomy lives in [docs/ultimate-plants/](ultimate-plants/README.md).
> * **Weak-Ultimate (Non-Shop Odyssey, 26 lines):** Can be fused directly without purchasing a shop recipe unlock; modifiers live in **`Il2Cpp.AdvBuff` (`0..51`)** (plus **SP Evolution** unlocks in **`AdvBuff 7000..7004`**) and are queried via `Lawnf.TravelAdvanced((AdvBuff)id)`. Per-plant anatomy lives in [docs/weak-ultimate-plants/](weak-ultimate-plants/README.md).

---

## 1. Architectural Representation in Code

Inside `Assembly-CSharp.dll` (verified at runtime on Game v4.1):
1. **Modifier Pool (`TravelMgr.GetAllNormalUltimatePlantBuffID()`):** Returns the exact 52-entry set **`AdvBuff 0..51`** — exactly **2 modifiers per Weak-Ultimate line** across 26 plant families (`Index 0..25`).
2. **Index Parity Formula:**
   $$\text{Modifier Slot A} = \text{WeakPlantIndex} \times 2$$
   $$\text{Modifier Slot B} = \text{WeakPlantIndex} \times 2 + 1$$
   > Unlike `UltiBuff`, where Slot A is strictly Weak and Slot B is strictly Strong, Weak-Ultimate sub-species unlocks may appear on either Slot A (e.g., `AdvBuff 8` unlocks Phoenix Drone, `AdvBuff 14` unlocks Aegis Umbrella) or Slot B (e.g., `AdvBuff 5` unlocks Twin Inferno-nut, `AdvBuff 11` unlocks Gatling Sunburst-shroom). Always check the exact `AdvBuff` ID in Section 2.
3. **SP Evolution Block (`AdvBuff 7000..7004` & `TravelDictionary.SpPlants`):** Five Weak-Ultimate lines (`01`, `02`, `04`, `05`, `09`) have dedicated **SP Evolution** modifiers (`7000..7004`) unlocking 10 SP `PlantType` variants (`UltimateDoomGatling`, `UltimateDoomScaredy`, `UltimateSunNut`, `UltimateJalaNut`, `SuperThreePeater_sp`, `FlyingThreePeater_sp`, `UltimateSnowGatlingPuff`, `UltimateSunGatlingPuff`, `SuperHypnoDoom_sp`, `GoldHypnoDoom_sp`). SP variants automatically inherit both `AdvBuff` modifiers from their parent Weak-Ultimate line.
4. **Runtime Query & Mutation:**
```csharp
// Check whether a Weak-Ultimate modifier or SP Evolution is active
bool hasPiercingFlame = Lawnf.TravelAdvanced((AdvBuff)8);
bool hasSpPhoenix     = Lawnf.TravelAdvanced((AdvBuff)7002);

// Grant or remove at runtime via TravelMgr
TravelMgr.Instance.GetNormalBuff((AdvBuff)8);
TravelMgr.Instance.RemoveNormalBuff((AdvBuff)8);
```

---

## 2. Complete Index Mapping Table for All 26 Weak-Ultimate Lines (`AdvBuff 0..51`)

Verified directly from `TravelMgr.GetAllNormalUltimatePlantBuffID()` and `TravelDictionary.advancedBuffsText` on **Game v4.1**:

| Index | Primary Class (`PlantType`) | In-Game Name *(Sub-Species)* | `AdvBuff` Slot A (`2n`) | `AdvBuff` Slot B (`2n + 1`) | SP `AdvBuff` | Entity Anatomy |
| :---: | :--- | :--- | :--- | :--- | :---: | :--- |
| **`00`** | `HypnoEmperor` (`900`) | Empress-shroom *(Enchantress-shroom)* | **`0`** — *Call to Arms* *(unlocks sub; summon 30s→10s)* | **`1`** — *Elite Corps* *(summons Odyssey Zombies)* | — | [00-hypno-emperor.md](weak-ultimate-plants/00-hypno-emperor.md) |
| **`01`** | `DoomGatling` (`907`) | Gatling Doom *(Gatling Frenzy-shroom)* | **`2`** — *Overclock* *(unlocks sub; no rest after Doom Shell)* | **`3`** — *Overkill* *(Ultimate Doom Shell every 4th shot)* | **`7000`** | [01-doom-gatling.md](weak-ultimate-plants/01-doom-gatling.md) |
| **`02`** | `SuperSunNut` (`905`) | Twin Solar-nut *(Twin Inferno-nut)* | **`4`** — *Photosynthesis* *(click 500→200 Sun; Inferno heal ×2)* | **`5`** — *Hematopoiesis* *(unlocks sub; hit loss 50→10; click 200 HP)* | **`7001`** | [02-super-sun-nut.md](weak-ultimate-plants/02-super-sun-nut.md) |
| **`03`** | `ObsidianSpike` (`906`) | Obsidian Spikerock *(Obsidian Spike-nut)* | **`6`** — *Path of Pain* *(unlocks sub; damage ×5)* | **`7`** — *Skin of Steel* *(95% DMG reduction)* | — | [03-obsidian-spike.md](weak-ultimate-plants/03-obsidian-spike.md) |
| **`04`** | `SuperThreePeater` (`919`) | **Phoenix Threepeater** *(Phoenix Drone)* | **`8`** — *Piercing Flame* *(unlocks sub; infinite pierce + Enflamed blasts)* | **`9`** — *Melting Point* *(Enflamed bonus 50%→150%; ignited shots inflict)* | **`7002`** | [04-super-three-peater.md](weak-ultimate-plants/04-super-three-peater.md) |
| **`05`** | `SnowGatlingPuff` (`908`) | Gatling Icicle-shroom *(Gatling Sunburst-shroom)* | **`10`** — *Shattershot* *(infinite pierce + diagonal split ×5)* | **`11`** — *Icebreaker* *(unlocks sub; frozen/immune dmg 4×→12×)* | **`7003`** | [05-snow-gatling-puff.md](weak-ultimate-plants/05-snow-gatling-puff.md) |
| **`06`** | `SolarPot` (`936`) | Radiant Pot *(Solar Lily)* | **`12`** — *Penny Pincher* *(Silver→Gold upgrade capped at 8k)* | **`13`** — *Solar Economy* *(overflow coins → Sun at 2:1)* | — | [06-solar-pot.md](weak-ultimate-plants/06-solar-pot.md) |
| **`07`** | `EmeraldUmbrella` (`916`) | **Midas Umbrella** *(Aegis Umbrella)* | **`14`** — *Smart Shield* *(unlocks sub; auto-Ultimate near zombies)* | **`15`** — *Home Run* *(Midas damage boost 100%→300%)* | — | [07-emerald-umbrella.md](weak-ultimate-plants/07-emerald-umbrella.md) |
| **`08`** | `CattailLour` (`926`) | Aristocattail *(Thunder Bunnyon)* | **`16`** — *Drone Master* *(drone dmg ×3; Bunnyon un-nerfed 60 shots)* | **`17`** — *Needlework* *(unlocks sub; Aristocattail ×5 / Bunnyon ×3)* | — | [08-cattail-lour.md](weak-ultimate-plants/08-cattail-lour.md) |
| **`09`** | `SuperHypnoDoom` (`928`) | Calamity-shroom *(Avarice-shroom)* | **`18`** — *Controlled Fusion* *(unlocks sub; craterless Doom blasts)* | **`19`** — *Detonation Arsenal* *(Gargantuar Doom Imps; +1,000 pts/Boss)* | **`7004`** | [09-super-hypno-doom.md](weak-ultimate-plants/09-super-hypno-doom.md) |
| **`10`** | `GoldThreeTorch` (`932`) | Money-Making Three-peater Torchwood *(Plantern)* | **`20`** — *Tycoon* *(+1% boosted carrier dmg per 1,000 Money)* | **`21`** — *Good Fortune Streak* *(unlocks Plantern; coin splash dmg)* | — | [10-gold-three-torch.md](weak-ultimate-plants/10-gold-three-torch.md) |
| **`11`** | `LaserUmbrella` (`937`) | Pharos Umbrella *(Boreas Umbrella)* | **`22`** — *Crystal Dynamo* *(unlocks sub; cap ×10, regen ×20, Boreas ×4)* | **`23`** — *Energy Focus* *(Pharos ×3/×10 & 2s CD; Boreas 1s Freeze)* | — | [11-laser-umbrella.md](weak-ultimate-plants/11-laser-umbrella.md) |
| **`12`** | `IFVIronPuff` (`942`) | Buck-shroom Squad *(Buck-strike Squadron)* | **`24`** — *Deadeye* *(Sniper headshot 1/5s; Squadron dmg ×3)* | **`25`** — *Shell Shock* *(unlocks sub; flak knockback ×2, dmg ×3)* | — | [12-ifv-iron-puff.md](weak-ultimate-plants/12-ifv-iron-puff.md) |
| **`13`** | `UltimateMagnet` (`944`) | Tesla Magnet *(Dyson Magnet)* | **`26`** — *Flux Drive* *(unlocks sub; range ×2; Dyson metal CD halved)* | **`27`** — *Magnetomania* *(absorb 3 metals, ×3 vs Giga Nut; Dyson heal ×3)* | — | [13-ultimate-magnet.md](weak-ultimate-plants/13-ultimate-magnet.md) |
| **`14`** | `DeathChomper` (`956`) | Grim Arbiter *(Wicked Undertater)* | **`28`** — *Certain Doom* *(unlocks sub; guaranteed seed packet drop)* | **`29`** — *Eldritch Link* *(Zombie Soul damage transfer ×2)* | — | [14-death-chomper.md](weak-ultimate-plants/14-death-chomper.md) |
| **`15`** | `NuclearDoomCherry` (`959`) | Big Bang Cherry *(Big Crunch Squash)* | **`30`** — *Lingering Fallout* *(Particle Soup duration 7s→10s)* | **`31`** — *Chain Reaction* *(unlocks sub; 12× Cosmic Debris proc)* | — | [15-nuclear-doom-cherry.md](weak-ultimate-plants/15-nuclear-doom-cherry.md) |
| **`16`** | `SuperCaltrop` (`970`) | Cornveyor Weed *(Cornposter Pot)* | **`32`** — *Stickier Butter* *(unlocks sub; Butter stun duration ×3)* | **`33`** — *Slide Show* *(continuous right slide; Pot butter 50%→100%)* | — | [16-super-caltrop.md](weak-ultimate-plants/16-super-caltrop.md) |
| **`17`** | `IFVPumpkin` (`935`) | **Multi-function Pumpkin** *(Omni / Multi-function Starfruit)* | **`34`** — *Magnetic Shield* *(on-entry 30× shield; Starfruit +0.5% Atk/cnt)* | **`35`** — *Mag-Tech* *(counts 2× toward Magnetic System)* | — | [17-ifv-pumpkin.md](weak-ultimate-plants/17-ifv-pumpkin.md) |
| **`18`** | `BambooDragon` (`979`) | Dragonbreath Torcher *(Pyroboros Pot)* | **`36`** — *Explosive Breath* *(unlocks sub; blast freq ×2 / boost ×2)* | **`37`** — *Heat Momentum* *(+1% ramping breath up to 400%; Pot 4s blasts)* | — | [18-bamboo-dragon.md](weak-ultimate-plants/18-bamboo-dragon.md) |
| **`19`** | `UltimateIceShroom` (`992`) | Avalanche-shroom *(Oblivion-shroom)* | **`38`** — *Cold Front* *(unlocks sub; +100 energy; Oblivion dmg ×2)* | **`39`** — *Frozen Horizon* *(Avalanche radius ×2; Oblivion CD halved)* | — | [19-ultimate-ice-shroom.md](weak-ultimate-plants/19-ultimate-ice-shroom.md) |
| **`20`** | `HypnoCattailGirl` (`993`) | Mesmer Cattail *(Land/Water)* | **`40`** — *Arcane Prowess* *(ability CD halved, radius +0.5 tiles)* | **`41`** — *Lovebite* *(summoned zombies deal +30% true bite dmg)* | — | [20-hypno-cattail-girl.md](weak-ultimate-plants/20-hypno-cattail-girl.md) |
| **`21`** | `SuperHurricaneBlover` (`998`) | Quetzalcoatl Blover | **`42`** — *Weathering Gale* *(Dizzy bonus 20%→40%; reduces DR by 10)* | **`43`** — *Swift Winds* *(Blover spawning CD 10s→3s)* | — | [21-super-hurricane-blover.md](weak-ultimate-plants/21-super-hurricane-blover.md) |
| **`22`** | `MagicSnow` (`5001` `MagicSnowPea2`) | SP Cryomancer Pea | **`44`** — *Hat Trick* *(+10% dmg/ricochet; Lv2 ricochet ×3)* | **`45`** — *Spellbound* *(ricochet targets highest-HP boss; Lv2 +10% vuln)* | — | [22-magic-snow-pea.md](weak-ultimate-plants/22-magic-snow-pea.md) |
| **`23`** | `EndPumpiner` (`5002`) | Ender Pumpkin Chest | **`46`** — *Salvage Scavenger* *(stores metals to heal lowest-HP Mecha-nut)* | **`47`** — *Large Ender Chest* *(doubles per-slot stack cap for all chests)* | — | [23-end-pumpiner.md](weak-ultimate-plants/23-end-pumpiner.md) |
| **`24`** | `MagnetSquashNut` (`5008`) | Gravi-nut | **`48`** — *I Love Slamming* *(targeting range becomes whole row)* | **`49`** — *I Love Attracting* *(only attacks after absorbing 30 projectiles)* | — | [24-magnet-squash-nut.md](weak-ultimate-plants/24-magnet-squash-nut.md) |
| **`25`** | `BigDoomNut` (`5009`) | Titan Doom-nut *(Titan Doom Spikerock)* | **`50`** — *Hyper-Mass* *(damage ×2, damage taken halved)* | **`51`** — *Spirit of Embers* *(unlocks Spikerock; spawns rolling nuts /25s)* | — | [25-big-doom-nut.md](weak-ultimate-plants/25-big-doom-nut.md) |

---

## 3. SP Evolution Modifiers (`AdvBuff 7000..7004`)

| `AdvBuff` ID | Enum Name | Unlocks (`TravelDictionary.SpPlants`) | Upgrade Catalyst |
| :---: | :--- | :--- | :--- |
| **`7000`** | `UltimateDoomGatling` | `UltimateDoomGatling` (`971`) & `UltimateDoomScaredy` (`972`) | `Doom-shroom` |
| **`7001`** | `UltimateSunNut` | `UltimateSunNut` (`963`) & `UltimateJalaNut` (`969`) | `Wall-nut` |
| **`7002`** | `SuperThreePeater_sp` | `SuperThreePeater_sp` (`999`) & `FlyingThreePeater_sp` (`5000`) | `Jalapeno` |
| **`7003`** | `UltimateSnowGatlingPuff` | `UltimateSnowGatlingPuff` (`987`) & `UltimateSunGatlingPuff` (`988`) | `Peashooter` |
| **`7004`** | `SuperHypnoDoom_sp` | `SuperHypnoDoom_sp` (`5006`) & `GoldHypnoDoom_sp` (`5007`) | `Doom-shroom` |

---

## 4. Documented Entity Anatomy Directory (`docs/weak-ultimate-plants/`)

* **[Weak-Ultimate Plant Anatomy Directory](weak-ultimate-plants/README.md)**
  * [00. `HypnoEmperor` (Empress-shroom)](weak-ultimate-plants/00-hypno-emperor.md)
  * [01. `DoomGatling` (Gatling Doom)](weak-ultimate-plants/01-doom-gatling.md)
  * [02. `SuperSunNut` (Twin Solar-nut)](weak-ultimate-plants/02-super-sun-nut.md)
  * [03. `ObsidianSpike` (Obsidian Spikerock)](weak-ultimate-plants/03-obsidian-spike.md)
  * [04. `SuperThreePeater` (Phoenix Threepeater)](weak-ultimate-plants/04-super-three-peater.md)
  * [05. `SnowGatlingPuff` (Gatling Icicle-shroom)](weak-ultimate-plants/05-snow-gatling-puff.md)
  * [06. `SolarPot` (Radiant Pot)](weak-ultimate-plants/06-solar-pot.md)
  * [07. `EmeraldUmbrella` (Midas Umbrella)](weak-ultimate-plants/07-emerald-umbrella.md)
  * [08. `CattailLour` (Aristocattail)](weak-ultimate-plants/08-cattail-lour.md)
  * [09. `SuperHypnoDoom` (Calamity-shroom)](weak-ultimate-plants/09-super-hypno-doom.md)
  * [10. `GoldThreeTorch` (Money-Making Three-peater Torchwood)](weak-ultimate-plants/10-gold-three-torch.md)
  * [11. `LaserUmbrella` (Pharos Umbrella)](weak-ultimate-plants/11-laser-umbrella.md)
  * [12. `IFVIronPuff` (Buck-shroom Squad)](weak-ultimate-plants/12-ifv-iron-puff.md)
  * [13. `UltimateMagnet` (Tesla Magnet)](weak-ultimate-plants/13-ultimate-magnet.md)
  * [14. `DeathChomper` (Grim Arbiter)](weak-ultimate-plants/14-death-chomper.md)
  * [15. `NuclearDoomCherry` (Big Bang Cherry)](weak-ultimate-plants/15-nuclear-doom-cherry.md)
  * [16. `SuperCaltrop` (Cornveyor Weed)](weak-ultimate-plants/16-super-caltrop.md)
  * [17. `IFVPumpkin` (Multi-function / Omni Pumpkin)](weak-ultimate-plants/17-ifv-pumpkin.md)
  * [18. `BambooDragon` (Dragonbreath Torcher)](weak-ultimate-plants/18-bamboo-dragon.md)
  * [19. `UltimateIceShroom` (Avalanche-shroom)](weak-ultimate-plants/19-ultimate-ice-shroom.md)
  * [20. `HypnoCattailGirl` (Mesmer Cattail)](weak-ultimate-plants/20-hypno-cattail-girl.md)
  * [21. `SuperHurricaneBlover` (Quetzalcoatl Blover)](weak-ultimate-plants/21-super-hurricane-blover.md)
  * [22. `MagicSnow` (SP Cryomancer Pea)](weak-ultimate-plants/22-magic-snow-pea.md)
  * [23. `EndPumpiner` (Ender Pumpkin Chest)](weak-ultimate-plants/23-end-pumpiner.md)
  * [24. `MagnetSquashNut` (Gravi-nut)](weak-ultimate-plants/24-magnet-squash-nut.md)
  * [25. `BigDoomNut` (Titan Doom-nut)](weak-ultimate-plants/25-big-doom-nut.md)

---

Back: [05. Synergy Modifiers & Trait Synergy Architecture](05-synergy-modifiers.md) | Index: [Documentation Home](README.md)
