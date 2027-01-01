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
| `UltimateHelmetGatling` | `HelmetGatling` + `IronPea` (`SuperGatling` / `SuperSnowGatling` base) | Ultimate Black Football Gatling *(Giga-Football Gatling)* | **Dual Modifiers:**<br>• **Modifier 50 (`UltiBuff.50` - Weak / *Rapid Burst*):** Triples (`3×`) overdrive trigger chance (`2%` → `6%`/bullet) across `UltimateHelmetGatling` and the `SuperGatling` family; grants instant bonus shot on headshot for `UltimatePortalSniper`.<br>• **Modifier 51 (`UltiBuff.51` - Strong / *Precision Shooting*):** Doubles (`2×`) overdrive bullet damage and removes bullet scatter; reduces headshot shot threshold by `-3` on `UltimatePortalSniper`.<br>• Shares Modifiers `50`/`51` with `UltimatePortalSniper` (`PortalSniper`) and the `SuperSnowGatling`/`SuperGatling` lineage. |
| `UltimatePortalSniper` (`PortalSniper`) | `UltimateHelmetGatling` + Time-Space Shard (`SniperPea` base) | Ultimate Time-Space Sniper | **Inherited Modifiers:** Toggleable sub-species of `UltimateHelmetGatling` via `MixData.BaseOfUltimatePlants`. Inherits **Modifier 50** (instant bonus shot per headshot) and **Modifier 51** (`-3` shots to headshot); deals 900 dmg/3s (`1,000,000` `MaxDamage` headshot every 6 `attackCount`) with 4s teleport, counts 8 shots from other non-`PortalSniper` slow `SniperPea`s via `Plant.attributeCount` in `OnPlantShoot` (`7→0`), and executes the up-to-6-hit strike ~0.233s later inside `Shoot1()` (stops early without retargeting if `targetZombie` dies/`null`). |
| `UltimateLanternSplit` | `LanternSplit` + `PortalPea` (`LanternPea` base) | Photon Splitter | **Dual Modifiers:**<br>• **Modifier 48 (`UltiBuff.48` - Weak / *Capacitor Sail*):** Raises Lumos energy storage cap from `1,000` → `2,000` (up to `10,000` at Tier 2).<br>• **Modifier 49 (`UltiBuff.49` - Strong / *Energy Compensation*):** Boosts Lumos relay efficiency `+50%` (plus `+250%` when receiver has `< 1,000` energy).<br>• Core kit connects click-targeted `DamageLine` relay laser webs (`lines`/`CreateLineAndUpdateIt`) spawning `BlackHole_split`, and toggles into `UltimateGarlicSplit`. |
| `UltimateGarlicSplit` | `UltimateLanternSplit` + Garlic (`Shooter` base) | Axion Orbiter | **Inherited Modifiers:** Toggleable sub-species of `UltimateLanternSplit` via `MixData.BaseOfUltimatePlants`. Inherits **Modifier 48** (`+50%` `Bullet_shadow_poison.range` radius) and **Modifier 49** (`+2` backward `Shoot2()` shots); fires full-board homing infinite-pierce `Bullet_shadow_poison` that orbits black holes. |
| `UltimateBigGatling` | `BigGatling` (Gatling Pea Turret) + Unstable Obsidian | Apeacalypse Minigun *(Titan Apeacalypse Turret)* | **Dual Modifiers:**<br>• **Modifier 20 (`UltiBuff.20` - Weak / *Stopping Force*):** Triples (`3×`) obsidian bullet damage, knockback strength, and cold-flame overdrive damage.<br>• **Modifier 21 (`UltiBuff.21` - Strong / *Berserker*):** Refunds 50,000 energy immediately after overdrive ends (`EndBigShoot`), and at upgraded potency adds 20% true damage to cold-flame attacks.<br>• Core kit includes ramp-up fire rate (`BigGatling`), energy charging via `OnPlantInjued`/`GetEnergy`, and sector-sweep overdrive (`StartBigShoot`/`MoreShoot`/`CheckCollidersInSector`). |
| `UltimateSniperGatling` | Gatling + Sniper | [TBD] | [TBD] |
| `UltimateMinigun` | Rotary Cannon | [TBD] | [TBD] |
| `UltimateBigSniper` | `UltimateBigGatling` Sniper Branch (`Shooter`) | Titan Apeacalypse Railgun | **Inherited Modifiers:** Sub-species of `UltimateBigGatling` via `MixData.BaseOfUltimatePlants`. Inherits **Modifier 20** (3× laser damage) and **Modifier 21** (low-HP defense scaling, `< 1,000` hit immunity at `≤ 500` HP, and 2× upgraded damage); adds self-bleed scaling (`ConsumeHealthIfHigh`/`ApplyLowHealthBonus`) and Plantern mouse-targeted beam refraction. |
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
| `UltimateTallNut` | Ice Tall-nut + Fire Tall-nut (`TallNutFootball` base) | Obsidian Tall-nut | **Dual Modifiers:**<br>• **Modifier 16 (`UltiBuff.16` - Weak / *Stand Together*):** Enables `Instead(int theDamage)` at highest priority so Obsidian Tall-nut absorbs damage dealt to plants on the same and immediately adjacent left/right tiles.<br>• **Modifier 17 (`UltiBuff.17` - Strong / *Shield of the Century*):** Triples base maximum toughness upon planting (`32,000` → `96,000` HP).<br>• Core kit includes per-hit damage cap (`LimDamage`), global damage-sharing across all `GetUltimateTallNuts()` instances, and Ice-shroom/Jalapeño elemental healing (`InfluenceByIceShroom`). |
| `UltimateHugeNut` | `HugeWallNut` (Fortness Nut) + `ObsidianJalapeno` (`WallNut` base) | Basalt-nut *(Obsidian Jugger-nut)* | **Dual Modifiers:**<br>• **Modifier 52 (`UltiBuff.52` - Weak / *Obsidian Chain-Link*):** Reduces final damage taken by all `ObsidianPlants` by `10% + 50% × (ObsidianTypes / Total Obsidian Species)` without reducing Tempering energy credit.<br>• **Modifier 53 (`UltiBuff.53` - Strong / *Ice-Quenched & Fire-Tempered*):** Doubles (`2×`) Tempering AoE damage (`TemperDamage`) discharged by `CreateTemp(Vector2)`.<br>• Core kit has 64,000 HP, `LimDamage = 1,000`, global HP-change energy hooks (`OnZombieTakeDamage`/`OnPlantTakeDamage`/`OnPlantRecover`), and `InfluenceByJalapeno`/`InfluenceByIceShroom` `temperMultiplier` stacks. |
| `UltimatePotatoNut` (`ObsidianPotatoNut`) | `UltimateTallNut` + Potato Mine | Obsidian Mine-nut | **Inherited Modifiers:** Direct subclass of `UltimateTallNut` (`ObsidianPotatoNut : UltimateTallNut`). Inherits **Modifier 16** and **Modifier 17** via `MixData.BaseOfUltimatePlants`, joins the `GetUltimateTallNuts()` damage-sharing pool, and stores incoming damage via `Storge(int damage)` / `storgedDamage` to trigger Potato Mine explosions per 1,000 damage absorbed. |
| `UltimatePortalNut` | `UltimateCorn` + `WallNut` (`WallNut` base) | Astro-nut | **Inherited Modifiers:** Sub-species of `UltimateCorn` via `MixData.BaseOfUltimatePlants`. Inherits **Modifier 30** (enhanced absorbed-bullet damage conversion & black-hole damage reduction) and **Modifier 31** (2× black hole duration & scaling); combines 16,000 toughness, `LimDamage`, 3-second health rewind (`RecordHealth`/`Backtrack`), and shield-generating defensive black holes (`OpenBlackHole`/`OnGetBullet`). |
| `UltimateMachineNut` | Mystery Red-Card / Special `WallNut` (`PlantType = 310`) | Ultimate Machine-nut | **Separate Special Plant:** Inherits `WallNut` (`64,000` HP, `LimDamage = 1,000`, board-wide `Instead(int)`, 10× non-nut healing in `OnPlantRecover`); paired with `UltimateMachineNutZombie` and does not inherit `UltimateHugeNut`'s Modifiers `52`/`53`. |
| `UltimateSunNut` | `SuperSunNut` (Twin Solar-nut) SP Line (`WallNut` base) | SP Twin Solar-nut | **Separate Weak-Ultimate Line:** Inherits `WallNut` -> `SuperSunNut` -> `UltimateSunNut`; uses `SuperSunNut`'s own Weak-Ultimate modifiers (`无关痛痒` / `妙手回春`), not `UltimateSunflower`'s Modifiers `38`/`39`. |
| `UltimatePumpkin` | `SuperPumpkin` (Pumpkarrier) + Magneto-blover | Laser Pumpkin | **Dual Modifiers:**<br>• **Modifier 24 (`UltiBuff.24` - Weak / *Trinity*):** Increases orbiting wingman drone capacity from 1 to 3 (`littleFly`/`littleFly2`/`littleFly3`) and accelerates replenishment.<br>• **Modifier 25 (`UltiBuff.25` - Strong / *Laser Beam*):** Triples (`3×`) wingman (`UltimateLittleFly`) and Laser Drone (`UltimateFly`) attack damage, enables magnetic/Pumpklown trait sharing (`Samer`), and unlocks `CherryUltimatePumpkin`.<br>• Core kit spawns tile-bound `UltimateFly` drones in 3×3 airspace (`AttributeEvent`/`Supplement`) alongside roaming `UltimateLittleFly` anti-air wingmen (`CreateFly`/`GetFly`). |
| `CherryUltimatePumpkin` | `UltimatePumpkin` + Cherry Bomb | Chaser Pumpkin *(Blast Pumpkin)* | **Inherited Modifiers:** Direct subclass of `UltimatePumpkin`. Inherits **Modifier 24** and **Modifier 25** via `MixData.BaseOfUltimatePlants`; overrides `GetFly()` to deploy kamikaze `CherryLittleFly` drones (`Die()` AoE blast) and absorbs cherry explosions to heal. |

---

### 2.5. Melon & Cabbage Series

| Code Identifier (Class / Enum) | Evolution Line Base | In-Game Identifier | Associated Modifier / Buff Effect |
| :--- | :--- | :--- | :--- |
| `UltimateMelon` | `SuperMelon` (Salad-pult) + Garlic-pult | Wither-pult | **Dual Modifiers:**<br>• **Modifier 12 (`UltiBuff.12` - Weak Modifier):** Raises lane-wide spread-fire activation (`ExtraShoot`) from 42% to 100%.<br>• **Modifier 13 (`UltiBuff.13` - Strong Modifier):** Grants inherent Melon Pot splash amplification (2/3 direct damage as splash) without requiring a Melon Pot, and expands/uncaps poison stacking (including `UltimatePuff` / Decay-pult).<br>• Core kit includes shield-bypassing splitting Garlic Taco projectiles (`GetBulletType` / `UniqueEffect`), chain/spread firing (`ExtraShoot`), and garlic bite cap. |
| `UltimateWinterMelon` | `WinterMelon` + `PortalMelon` (`Shooter` base) | Maelonstrom | **Dual Modifiers:**<br>• **Modifier 40 (`UltiBuff.40` - Weak / *Concentrated Bombardment*):** During the first `5s` of an `UltimateWinterCloud` summon, locks onto the lowest-HP zombie (`targetZombie`) and focuses falling melons into the 3 columns around it.<br>• **Modifier 41 (`UltiBuff.41` - Strong / *Single-Minded Focus*):** Multiplies `Bullet_winterMelon_ultimate` direct damage by `6×` while halving splash radius, and deals `1%` current HP per `1s` attempted teleport to teleport-immune Boss/Leader zombies.<br>• Core kit includes 3-stage charge (`stage2`/`stage3_1`/`stage3_2`), singleton `UltimateWinterCloud` weather summon (`TrySummon`/`SetCloud`), and sub-species `UltimateIceDoom`. |
| `UltimateMelonCannon` | `UltimateCannon` + Melon-pult (`MelonCannon` base) | Ultimate Cold Silence Howitzer | **Inherited Modifiers:** Sub-species of `UltimateCannon` via `MixData.BaseOfUltimatePlants`. Inherits **Modifier 14** (4× cluster shell damage) and **Modifier 15** (reload time reduced to 12s); launches `Bullet_melonCannon2` splitting into 36–40 cryo sub-shells. |
| `UltimateCabbage` (`SolarCabbage`) | Sun Cabbage + Gold Cabbage (`Thrower` base) | Helios Cabbage *(Solar Deity Cabbage)* | **Dual Modifiers:**<br>• **Modifier 22 (`UltiBuff.22` - Weak / *Glittering*):** Grants excess-sun damage scaling (>15,000 Sun consumes `floor((sun - 15000) * 0.005)` Sun per shot for `20×` bonus damage) and Sun Cabbage bounce/effects; increases `LunarCabbage` Lumos scaling to `+300`/lvl.<br>• **Modifier 23 (`UltiBuff.23` - Strong / *Artificial Sun*):** Triples (`3×`) summoned Mini-Sun (`Solar`) global AoE tick damage (and triples `Lunar` global healing rate on `LunarCabbage`).<br>• **DLL Note:** Runtime MonoBehaviour class is `Il2Cpp.SolarCabbage` (no `Il2Cpp.UltimateCabbage` class exists); proximity bonuses are handled by `Leader_UltimateCabbage`. |
| `UltimateCabbageCannon` | `UltimateExplodeCannon` + Cabbage-pult (`CabbageCannon` base) | Ultimate Blast Mortar | **Inherited Modifiers:** Sub-species of `UltimateExplodeCannon` via `MixData.BaseOfUltimatePlants` (`Thrower` -> `CabbageCannon` -> `UltimateCabbageCannon`). Inherits **Modifier 36** (3× popcorn blast damage) and **Modifier 37** (10% chance per volley to fire uncapped all-target barrage + Cherry Bomb/Jalapeño ash blasts); autonomously targets 3 rows with up to 10 `Bullet_cabbage_explode` shells every 0.75s. |
| `UltimateLunarCabbage` (`LunarCabbage` / `RedLunarCabbage`) | `UltimateCabbage` + Plantern | Selene Cabbage *(Blood Moon Cabbage mutation)* | **Inherited Modifiers:** Subclasses of `SolarCabbage` (`LunarCabbage`, `RedLunarCabbage`). Inherit **Modifier 22** and **Modifier 23** via `MixData.BaseOfUltimatePlants`; scale with `lightLevel`, summon healing Moon (`CreateLunar`) or Blood Moon (`RedLunarCabbage`), and unlock `Lunar.God` mega-beam synergy. |
| `UltimateSpring` | `FireMelon` (Summer Melon) + `HelmetFume` (Football-shroom) (`MelonFume` base) | Napalm-shroom *(Vulcan-shroom)* | **Dual Modifiers:**<br>• **Modifier 26 (`UltiBuff.26` - Weak / *Calm and Collected*):** Triples (`3×`) idle charge gain rate and cap (`1 + 1.5t` up to 90s).<br>• **Modifier 27 (`UltiBuff.27` - Strong / *Zombie Tried to Swim in Lava*):** Doubles (`2×`) Sea of Fire duration from `2.5s` → `5s`.<br>• Core kit includes idle-charging burst damage (`TimerUpdate`), manual click aiming (`OnClicked`/`SetTargetByMouse`/`ShootByMouse`), and splitting `Bullet_springMelon` / `Bullet_springMelon_obsidian`. |
| `UltimateCornFume` | `UltimateSpring` + `Cornpult` (`CornFume` base) | Lava-shroom | **Inherited Modifiers:** Toggleable sub-species of `UltimateSpring` via `MixData.BaseOfUltimatePlants`. Inherits **Modifier 26** (3× charge/heat cap) and **Modifier 27** (3× projectile & flame damage); accumulates `count` from nearby fire plants (`AttributeEvent`) and commands 3×3 `UltimateSpring` alpha-strikes (`WantSpringShoot`). |
| `UltimateCorn` | `PortalCorn` (Chrono Kernel) + `3 × CornPuff` (`Cornpult` base) | Paradox Kernel-pult *(Quantum McCornics)* | **Dual Modifiers:**<br>• **Modifier 30 (`UltiBuff.30` - Weak / *Endless Greed*):** Universal projectile absorption with 80% damage conversion and `+33%` black hole damage.<br>• **Modifier 31 (`UltiBuff.31` - Strong / *Beyond Redemption*):** Doubles base & max black hole duration (`baseTime`/`maxTime`) and ramps damage `+2%`/s active.<br>• Core kit fires `Bullet_kernal_ultimate` and `Bullet_butter_portal` spawning `BlackHole` singularities, with sub-species `UltimatePortalNut`. |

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
| `UltimateBamboo` | `UltimateSpruce` + `Bamboo` (`Bamboo` base) | Boreal Bamblock | **Inherited Modifiers:** Toggleable sub-species of `UltimateSpruce` via `MixData.BaseOfUltimatePlants`. Inherits **Modifier 32** (cuts deferred `storedDamage` bleed speed to 1/3) and **Modifier 33** (2× periodic HP & shield regen); executes zombies `< 10×` toughness on contact (`CrashWithZombie`) and clears `storedDamage` on Ice-shroom (`InfluenceByIceShroom`). |
| `UltimateSpruce` | `SuperSpruce` + `LotusSpruce` (`Shooter` base) | Boreal Lifereaver | **Dual Modifiers:**<br>• **Modifier 32 (`UltiBuff.32` - Weak / *Delayed Flying Blade*):** Triples (`3×`) `Bullet_shulkLeaf_ultimate` homing sawblade lifetime (`5s` → `15s`).<br>• **Modifier 33 (`UltiBuff.33` - Strong / *Eternal Vitality*):** Removes 3×3 plant-count division decay on energy discharge (`AttributeEvent`), granting every nearby plant full 0.7× healing & 0.3× shield.<br>• Core kit siphons health/energy (`StealHealth`), fires piercing homing blades (`Shoot1`), and toggles into `UltimateBamboo`. |
| `UltimateBlover` | Blover | Ultimate Blover | [TBD] |
| `UltimateGatlingBlover` | `UltimateGatling` + Blover | Cherrybomber Drone | **Inherited Modifiers:** Aerial sub-species of `UltimateGatling` that does not occupy ground tiles and syncs firing interval (`coordination` / `UpdateInterval`) with plants underneath it. Inherits **Modifier 2** and **Modifier 3**. |
| `UltimateMagnet` | Magnet-shroom | Ultimate Magnet-shroom | [TBD] |
| `UltimateSunMagnet` | `SunMagnetShroom` (`Producer` base) | Dyson Magnet | **Separate Solar Support Line:** Inherits `Producer` -> `SunMagnetShroom` -> `UltimateSunMagnet`; spawns metal resources (`AnimProduce`) and continuously repairs mechanical plants via `SunRepair()`. Does not share `UltimateSunflower`'s Modifiers `38`/`39`. |
| `UltimateJalapeno` | `ObsidianJalapeno` (Spicicle) + `ObsidianJalapeno` (`Plant` base) | Cryolina Reaper | **Dual Modifiers:**<br>• **Modifier 46 (`UltiBuff.46` - Weak / *Slay the General*):** Raises soul-charge cap (`LimCount`) from `3` → `10` and grants `+1` charge in `OnZombieDeath` when a Mini-Boss/Leader zombie dies.<br>• **Modifier 47 (`UltiBuff.47` - Strong / *Obsidian Aegis*):** Whenever `RecoverAll(Plant)` consumes a charge to rescue/heal all plants (50% max HP + full-board Jalapeño & Ice-shroom surge), additionally grants `1s` of full invincibility.<br>• Core kit includes sub-species `UltimateJalaPuff` (`PlantType = 990`). |
| `UltimateJalaPuff` | `UltimateJalapeno` + `Puff-shroom` | Cryolina Puff *(Ultimate Obsidian Puff-Jalapeno)* | **Inherited Modifiers:** Direct subclass of `UltimateJalapeno`. Inherits **Modifier 46** and **Modifier 47** via `MixData.BaseOfUltimatePlants`; low-profile dense-plantable unit adding a mouse-retargetable lane flame shield (`shieldPrefab`/`shieldRow`/`UdpateSheildPosition`/`OnClicked`). |
| `UltimateIceShroom` / `UltimateIceShroom2` | Ice-shroom Weak-Ultimate Line (`Plant` base) | Cold Silence / Extinction Ice-shroom | **Separate Weak-Ultimate Line:** Independent Weak-Ultimate ice plants (`悬冰百丈`); do not inherit `UltimateWinterMelon`'s Modifiers `40`/`41`. |
| `UltimateIceDoom` | `UltimateWinterMelon` + `Doom-shroom` (`Plant` base) | Ultimate Frost-God Doom-shroom | **Inherited Modifiers:** Toggleable sub-species of `UltimateWinterMelon` via `MixData.BaseOfUltimatePlants`. Inherits **Modifier 40** (compresses cryo-portals into 1 column with `2×` spacetime ice-stream output) and **Modifier 41** (boss teleport-immunity HP damage); supports Doom-shroom card upgrades (`TryUseCard`/`LevelUp`). |
| `UltimateCannon` | `IceCannon` (Cryo-cannon) + Apocaly-shroom | Cob-livion Cannon | **Dual Modifiers:**<br>• **Modifier 14 (`UltiBuff.14` - Weak / *Center Blast*):** Multiplies main center impact explosion damage (3×3 zone) by `4×` (`1,800` → `7,200`).<br>• **Modifier 15 (`UltiBuff.15` - Strong / *Speed is of the Essence*):** Reduces reload cooldown to 1/3 (`36s`/`35s` → `12s`).<br>• Core kit includes manual cryo-doom cob barrages (`StartShoot`/`AnimShoot`), automatic periodic sub-shell firing (`SubShootUpdate`/`AnimSubShoot`), and toggleable `UltimateMelonCannon` sub-species. |
| `UltimateExplodeCannon` | `FireCannon` (Pyro-cannon) + `CherryJalapeno` (Bambomb) | Vulcannon | **Dual Modifiers:**<br>• **Modifier 36 (`UltiBuff.36` - Weak / *Exploding Popcorn*):** Multiplies `CannonExplodeSplat` popcorn blast damage by `3×`.<br>• **Modifier 37 (`UltiBuff.37` - Strong / *Thermonuclear Detonations* / *Overload*):** Hitting a Cherry Bomb or Jalapeño triggers `FireDoomAction` (10 consecutive Cherry blasts or 10 full-lane Jalapeño waves at `18×` shell damage).<br>• Core kit includes `UltimateJalaNut` meteor synergy (`ReadySuperShoot`/`SuperShoot`/`AnimShoot2`) and toggleable `UltimateCabbageCannon` sub-species. |
| `UltimateKelp` | `SuperKelp` (Stygian Kelp) + `TwinMarigold` | Krakerbillion *(Kelptain Goldbeard)* | **Dual Modifiers:**<br>• **Modifier 28 (`UltiBuff.28` - Weak / *Sea Richness*):** Scales attack/action speed from accumulated Odyssey points (`+1%` per 1,000 points, doubled in v3.9; legacy `+5%` damage/1,000 pts).<br>• **Modifier 29 (`UltiBuff.29` - Strong / *Ody-Discount* / *Surprise in the Box*):** Classic 30% Odyssey shop discount (`TravelStore.SetCost`); v3.9 adds seed-packet drops from Surprise/Zombie boxes and doubles gilded bounty point payouts & cap.<br>• Core kit drags aquatic zombies (`GrabUpdate`/`Moving`) and launches `Bullet_goldSquashKelp`; land sub-species `UltimatePresentKelp` (Krakerbiller) spawns gilded Gold Box zombies (`OnFixedUpdate`/`OnZombieDeath`). |
| `UltimatePresentKelp` | `UltimateKelp` + Zombie-box (`ThreePeater` base) | Krakerbiller | **Inherited Modifiers:** Land-tile sub-species of `UltimateKelp` via `MixData.BaseOfUltimatePlants`. Inherits **Modifier 28** and **Modifier 29**; fires 3-lane `Bullet_goldSquashKelp` shots (`Shoot1`) and spawns gilded Gold Box zombies (`ZombieType.DollGold`) every 5s. |
| `UltimateSunflower` | `TorchSunflower` + `GoldSunflower` (`Producer` base) | Princess Solarnova | **Dual Modifiers:**<br>• **Modifier 38 (`UltiBuff.38` - Weak / *Chain Reaction*):** Crimson Sun (`Bullet_ultimateSun`) impacts detonate nearby projectiles within `1.11` tiles (`150 px`), dealing `+10%` `attackDamage` AoE per detonated projectile.<br>• **Modifier 39 (`UltiBuff.39` - Strong / *Large Capacity*):** Triples (`3×`) max stored energy capacity (`4×` → `12× attackDamage`) and triples bonus Sun output from overflow absorbed bullets.<br>• Has no `MixData.BaseOfUltimatePlants` sub-species (`SolarSunflower` `304`, `UltimateSunNut` `963`, `UltimateSunMagnet` `974` are separate classes). |
| `UltimateCattail` | `FireCattail` + `CherryJalapeno` (`CattailPlant` base) | Prometheus Liontail | **Dual Modifiers:**<br>• **Modifier 42 (`UltiBuff.42` - Weak / *Scorching Beam*):** Doubles (`2×`) sweeping ±15° Heatbeam tick frequency (`AnimLaserUp`/`AnimLaserOver`).<br>• **Modifier 43 (`UltiBuff.43` - Strong / *True Samadhi Fire*):** Triples (`3×`) homing fireball (`Bullet_ultimateCattail`) base damage (`300` → `900`).<br>• Core kit charges from nearby fire/Enflamed events via `ChargeByFire(int)` and shares Modifiers `42`/`43` with aquatic sub-species `UltimateFireSeaShroom`. |
| `UltimateFireSeaShroom` | `UltimateCattail` Aquatic Branch (`Shooter` base) | Prometheus Sea-shroom | **Inherited Modifiers:** Aquatic sub-species of `UltimateCattail` via `MixData.BaseOfUltimatePlants` (not `UltimateSeaShroom`). Inherits **Modifier 42** (3× accumulated-charge `current` damage scaling) and **Modifier 43** (3× projectile damage); shares `ChargeByFire(int)`. |
| `UltimateSeaShroom` | `SuperSeaShroom` (`BigSeaShroom`) + `PuffSeaShroom` (`Shooter` base) | Scylla Leviathan | **Dual Modifiers:**<br>• **Modifier 44 (`UltiBuff.44` - Weak / *Deep-Sea Dread*):** Triples (`3×`) summoned `Tentacle` grab count (`1` → `3` or `3×` boss damage) and grants `+10` charge per drowned zombie.<br>• **Modifier 45 (`UltiBuff.45` - Strong / *Swarm Attack*):** Upgrades `Shoot1()` to fire `3` `Bullet_seaShroom` projectiles per volley.<br>• Features 4 in-place card-switched forms (`UltimateSeaShroom.Status`: `Default`, `Ice`, `Hypno`, `Doom`) via `TryUseCard`/`ChangeStatus` rather than a separate `PlantType` sub-species. |
| `UltimateFurnace` | `SuperFurnace` (Firnurse) + `ThornsAloes` (`PineFurnace` -> `AdvancedFurnuce` -> `SuperFurnace` base) | Ultimate Firnace *(Ultimate Pine Furnace)* | **Dual Modifiers:**<br>• **Modifier 54 (`UltiBuff.54` - Weak / *Perseverance Aura*):** Each Essence pulse permanently increases base toughness cap of protected 3×3 plants by `+0.2%` (stacking per round).<br>• **Modifier 55 (`UltiBuff.55` - Strong / *Vitality Surge*):** Doubles (`2×`) Essence HP heal (`100` → `200`) and snowfield shield (`100` → `200`), raises freeze/silence cleansing from `1` → `3` plants per pulse, and doubles backup essence generation speed (`15s` → `7.5s`).<br>• Core kit stores/drops up to 3 Essences (`es1`/`es2`/`es3`, `EssenceCount`, `EssenceUpdate`/`DropEssence`) and auto-forges nearby snowfield furnaces (`Near`/`MixUpdate`). |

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
| **7** | **`UltimateCannon`** | **14** | **15** | [07-ultimate-cannon.md](ultimate-plants/07-ultimate-cannon.md) |
| **8** | **`UltimateTallNut`** | **16** | **17** | [08-ultimate-tall-nut.md](ultimate-plants/08-ultimate-tall-nut.md) |
| **9** | **`UltimateHypno`** | **18** | **19** | [09-ultimate-hypno.md](ultimate-plants/09-ultimate-hypno.md) |
| **10** | **`UltimateBigGatling`** | **20** | **21** | [10-ultimate-big-gatling.md](ultimate-plants/10-ultimate-big-gatling.md) |
| **11** | **`UltimateCabbage`** (`SolarCabbage`) | **22** | **23** | [11-ultimate-cabbage.md](ultimate-plants/11-ultimate-cabbage.md) |
| **12** | **`UltimatePumpkin`** | **24** | **25** | [12-ultimate-pumpkin.md](ultimate-plants/12-ultimate-pumpkin.md) |
| **13** | **`UltimateSpring`** | **26** | **27** | [13-ultimate-spring.md](ultimate-plants/13-ultimate-spring.md) |
| **14** | **`UltimateKelp`** | **28** | **29** | [14-ultimate-kelp.md](ultimate-plants/14-ultimate-kelp.md) |
| **15** | **`UltimateCorn`** | **30** | **31** | [15-ultimate-corn.md](ultimate-plants/15-ultimate-corn.md) |
| **16** | **`UltimateSpruce`** | **32** | **33** | [16-ultimate-spruce.md](ultimate-plants/16-ultimate-spruce.md) |
| **17** | **`UltimateBigChomper`** | **34** | **35** | [17-ultimate-big-chomper.md](ultimate-plants/17-ultimate-big-chomper.md) |
| **18** | **`UltimateExplodeCannon`** | **36** | **37** | [18-ultimate-explode-cannon.md](ultimate-plants/18-ultimate-explode-cannon.md) |
| **19** | **`UltimateSunflower`** | **38** | **39** | [19-ultimate-sunflower.md](ultimate-plants/19-ultimate-sunflower.md) |
| **20** | **`UltimateWinterMelon`** | **40** | **41** | [20-ultimate-winter-melon.md](ultimate-plants/20-ultimate-winter-melon.md) |
| **21** | **`UltimateCattail`** | **42** | **43** | [21-ultimate-cattail.md](ultimate-plants/21-ultimate-cattail.md) |
| **22** | **`UltimateSeaShroom`** | **44** | **45** | [22-ultimate-sea-shroom.md](ultimate-plants/22-ultimate-sea-shroom.md) |
| **23** | **`UltimateJalapeno`** | **46** | **47** | [23-ultimate-jalapeno.md](ultimate-plants/23-ultimate-jalapeno.md) |
| **24** | **`UltimateLanternSplit`** | **48** | **49** | [24-ultimate-lantern-split.md](ultimate-plants/24-ultimate-lantern-split.md) |
| **25** | **`UltimateHelmetGatling`** | **50** | **51** | [25-ultimate-helmet-gatling.md](ultimate-plants/25-ultimate-helmet-gatling.md) |
| **26** | **`UltimateHugeNut`** | **52** | **53** | [26-ultimate-huge-nut.md](ultimate-plants/26-ultimate-huge-nut.md) |
| **27** | **`UltimateFurnace`** | **54** | **55** | [27-ultimate-furnace.md](ultimate-plants/27-ultimate-furnace.md) |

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
  * [07. `UltimateCannon` (Cob-livion Cannon)](ultimate-plants/07-ultimate-cannon.md)
  * [08. `UltimateTallNut` (Obsidian Tall-nut)](ultimate-plants/08-ultimate-tall-nut.md)
  * [09. `UltimateHypno` (Charmatron)](ultimate-plants/09-ultimate-hypno.md)
  * [10. `UltimateBigGatling` (Apeacalypse Minigun)](ultimate-plants/10-ultimate-big-gatling.md)
  * [11. `UltimateCabbage` / `SolarCabbage` (Helios Cabbage)](ultimate-plants/11-ultimate-cabbage.md)
  * [12. `UltimatePumpkin` (Laser Pumpkin)](ultimate-plants/12-ultimate-pumpkin.md)
  * [13. `UltimateSpring` (Napalm-shroom)](ultimate-plants/13-ultimate-spring.md)
  * [14. `UltimateKelp` (Krakerbillion)](ultimate-plants/14-ultimate-kelp.md)
  * [15. `UltimateCorn` (Paradox Kernel-pult)](ultimate-plants/15-ultimate-corn.md)
  * [16. `UltimateSpruce` (Boreal Lifereaver)](ultimate-plants/16-ultimate-spruce.md)
  * [17. `UltimateBigChomper` (Titan Angler Maw)](ultimate-plants/17-ultimate-big-chomper.md)
  * [18. `UltimateExplodeCannon` (Vulcannon)](ultimate-plants/18-ultimate-explode-cannon.md)
  * [19. `UltimateSunflower` (Princess Solarnova)](ultimate-plants/19-ultimate-sunflower.md)
  * [20. `UltimateWinterMelon` (Maelonstrom)](ultimate-plants/20-ultimate-winter-melon.md)
  * [21. `UltimateCattail` (Prometheus Liontail)](ultimate-plants/21-ultimate-cattail.md)
  * [22. `UltimateSeaShroom` (Scylla Leviathan)](ultimate-plants/22-ultimate-sea-shroom.md)
  * [23. `UltimateJalapeno` (Cryolina Reaper)](ultimate-plants/23-ultimate-jalapeno.md)
  * [24. `UltimateLanternSplit` (Photon Splitter)](ultimate-plants/24-ultimate-lantern-split.md)
  * [25. `UltimateHelmetGatling` (Ultimate Black Football Gatling)](ultimate-plants/25-ultimate-helmet-gatling.md)
  * [26. `UltimateHugeNut` (Basalt-nut)](ultimate-plants/26-ultimate-huge-nut.md)
  * [27. `UltimateFurnace` (Ultimate Firnace)](ultimate-plants/27-ultimate-furnace.md)

Next: [Technical Documentation: Auxiliary Systems: Zombies, Buckets & Lawnf Utilities](04-other-entities.md)
