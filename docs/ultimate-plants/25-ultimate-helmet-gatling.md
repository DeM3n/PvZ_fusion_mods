# Entity Anatomy: `UltimateHelmetGatling` (Ultimate Black Football Gatling)

* **Plant Index (`TravelUnlocks`):** `25` (`PlantType.UltimateHelmetGatling = 985`)
* **Plant Type (`PlantType`):** `UltimateHelmetGatling` (`985`) | Sub-Species `UltimatePortalSniper` (`986`, runtime class `PortalSniper`) | Fusion Base `HelmetGatling` (`1306`) & `IronPea` (`1020`) | C# Base Tiers `SuperGatling` (`1168`) & `SuperSnowGatling` (`1165`)
* **In-Game Identifier:** Ultimate Black Football Gatling *(Ultimate Black Olive Machine Gun / Giga-Football Gatling / CN: `究极黑橄榄机枪射手`, nicknamed `橄榄大哥`)*
* **Travel Mode Modifiers:** Weak `UltiBuff` = `50` (*Rapid Burst* / `极速爆发`) | Strong `UltiBuff` = `51` (*Precision Shooting* / `精准射击`)
* **Evolution Recipe:** `HelmetGatling` (Gatling All-Star / `橄榄机枪射手`, `PlantType = 1306`) + `IronPea` (Buckethead Peashooter / `铁桶豌豆射手`, `PlantType = 1020`) — unlocked via Odyssey recipe draw (`700` Sun direct seed / `500` Sun fusion)
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `SuperSnowGatling` $\rightarrow$ `SuperGatling` $\rightarrow$ `UltimateHelmetGatling`
* **Sub-Species & Related Classes:**
  * **Toggleable Odyssey Sub-Species:** `UltimatePortalSniper` (`PlantType.UltimatePortalSniper = 986`; runtime class `Il2Cpp.PortalSniper : SniperPea`; EN: *Ultimate Time-Space Sniper* / CN: `究极超时空狙击射手`), switched from `UltimateHelmetGatling` using **Time-Space Shard** (`超时空碎片`) and **Football Helmet** (`橄榄帽`), shares Modifiers `50` and `51` via `MixData.BaseOfUltimatePlants` with sniper-specific headshot effects.
  * **Shared-Modifier `SuperGatling` Family:** Modifiers `50` (*Rapid Burst*) and `51` (*Precision Shooting*) also apply across the `SuperSnowGatling` / `SuperGatling` lineage (`SuperSnowGatling` `1165`, `SuperGatling` `1168`, `CherrySuperGatling` `1331`, `SuperGatlingPumpkin` `1407`, `SuperGatlingBlover` `1471`, `SuperGatlingPeaMine` `1432`, `SuperHypnoGatling` `1292`, `SuperNutShooter` `1423`, plus non-`SuperSnowGatling` siblings `SuperThreeGatling` `1271`, `SuperGatlingFume` `1445`, and `SuperGatlingGloom` `1484`).
  * **Projectiles & Movement:** `Bullet_helmetPea_black` (`BulletType = 204`), `Bullet_helmetPea_black_fire` (`205`), `Bullet_helmetPea_black_big` (`241`), and `MoveWay_superGatling`.
  * **Non-Sub-Species Distinction:** `UltimateDoomGatling` (`PlantType = 971`, Weak Ultimate with its own modifiers), `UltimateSniperGatling` (`PlantType = 309`, Abyss/SP Sniper Gatling), and `UltimateMinigun` (`PlantType = 301`, Abyss/SP Rotary Cannon) inherit directly from `Shooter` and are **separate plant classes**, not sub-species of `UltimateHelmetGatling`.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Grandparent tier providing core multi-shot / overdrive gatling storm machinery
    public class SuperSnowGatling : Shooter
    {
        public SuperGatlingBlover followed { get; set; } // Paired aerial SuperGatlingBlover drone following this unit
        public float timer { get; set; }                 // Active overdrive/ultimate storm remaining duration (5s)

        public virtual void SuperShoot(float timer);     // Enters overdrive storm: heals 1x toughness, grants invuln & scatter fire
        public void SuperShoot2(float timer);            // Secondary overdrive/burst volley entry point
        public virtual Bullet Shoot1();                  // Primary firing loop (6-shot volley; 2% proc per bullet, 6% w/ UltiBuff.50)
        public virtual BulletType GetBulletType();       // Selects projectile BulletType for standard & storm shots
        public virtual void Update();
        public virtual void ShootingUpdate();            // Drives 0.02s steel-storm overdrive bullet emission while timer > 0
        public virtual void PlantShootUpdate();
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix); // Grants damage immunity during active storm
        public virtual void Crashed(int level, int soundID, Zombie zombie); // Grants crush immunity during active storm
        public virtual void AttributeEvent();            // Periodic plant trait / metal-plant attribute evaluation
        public void SuperShoot(float angle, float speed, float x, float y, BulletMoveWay mw, int dmg); // Spawns individual angled storm projectile
    }

    // Immediate base tier (Super Gatling / Pea-Storm Commando, PlantType = 1168)
    public class SuperGatling : SuperSnowGatling
    {
        public virtual BulletType GetBulletType();
    }

    // Ultimate tier (Ultimate Black Football Gatling / 究极黑橄榄机枪射手, PlantType = 985)
    public class UltimateHelmetGatling : SuperGatling
    {
        public virtual BulletType GetBulletType();       // Returns BulletType.Bullet_helmetPea_black (204) / big variant
        public virtual void AttributeEvent();            // Metal/iron plant & Ultimate trait tick
    }

    // Fusion recipe ingredient (Gatling All-Star / 橄榄机枪射手, PlantType = 1306)
    public class HelmetGatling : Shooter
    {
        public virtual BulletType GetBulletType();       // Returns BulletType.Bullet_helmetPea (168)
    }

    // Toggleable Odyssey sub-species (Ultimate Time-Space Sniper / 究极超时空狙击射手, PlantType = 986) — shares Modifiers 50 & 51
    public class PortalSniper : SniperPea
    {
        public virtual void Start();                     // Registers GameEvent.OnPlantShoot listener for sniper-formation combo triggers
        public virtual void DieEventMustExecute(DieReason reason); // Unregisters global plant-shoot listener on death
        public void OnPlantShoot(Object obj);            // Increments inherited Plant.attributeCount (0..7 -> 0) on other non-PortalSniper slow SniperPea shots and queues firing animation (~0.233s later)
        public virtual Bullet Shoot1();                  // Fires normal shot or up-to-6-hit combo loop (each hit increments SniperPea.attackCount; breaks early without retargeting if target dies/null)
        public virtual void AttackZombie(Zombie zombie, int damage, DamageType theDamageType); // 900 dmg (1,000,000 MaxDamage on every 6th attackCount headshot) + 4s temporal teleport
    }

    // Paired aerial drone class referenced by SuperSnowGatling.followed (PlantType = 1471)
    public class SuperGatlingBlover : SuperSnowGatling
    {
        public virtual BulletType GetBulletType();
        public virtual void Start();
        public void SearchUpdate();
        public virtual void UpdateAttackCountDown();
        public virtual void OnUpdate();
    }

    // Signature black football-iron projectiles & super-gatling scatter movement
    public class Bullet_helmetPea_black : Bullet_ironPea
    {
        public virtual void HitZombie(Zombie zombie);    // Knockback, Type-2 armor shred, and Red Football Zombie fear
    }

    public class Bullet_helmetPea_black_big : Bullet_pierce
    {
        public virtual void SetPenetrationTime();        // Configures multi-hit pierce count (up to 10 ticks per 0.2s)
        public virtual void HitZombie(Zombie zombie);    // Piercing heavy knockback hit (10x ATK, Gods Evolution "Dense")
        public virtual void HitLand();
        public virtual void OnDeath();                   // Bursts into 180-degree forward spray of 20% ATK black football peas
    }

    public class MoveWay_superGatling : BaseBulletMovement
    {
        public virtual void PositionUpdate();            // Angled storm trajectory (straightened by UltiBuff.51)
        public virtual void ShadowUpdate();
        public virtual void UpdateHitFilter();
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Armored Six-Shot Iron-Football Barrage (`GetBulletType`, `AttributeEvent`, `Bullet_helmetPea_black`):**
   * **Ultimate Black Football Gatling** (*究极黑橄榄机枪射手*, introduced in v3.6) is a **Metal/Iron Plant** (`铁植物`, handled via `AttributeEvent()`) with **4,000 base toughness** that fires **6 black football-iron peas per 1.5s volley** ($80 \times 6 = 480$ base damage per volley).
   * Although fused in-game from `HelmetGatling` (`1306`) + `IronPea` (`1020`), in code it subclasses `SuperGatling` $\rightarrow$ `SuperSnowGatling` so it directly inherits the full Super Gatling overdrive engine while overriding `GetBulletType()` to emit `BulletType.Bullet_helmetPea_black` (`204`, class `Bullet_helmetPea_black : Bullet_ironPea`).
   * Each `Bullet_helmetPea_black.HitZombie(Zombie)` combines Iron Pea and Football Pea traits: slight zombie knockback, bonus Type-2 (handheld) armor-breaking damage equal to the armor's HP, and a **Fear** debuff forcing Red Football Zombies to turn around and flee. Passing bullets through high-tier torches (Super Torch, `UltimateTorch`, or `UltimateStar` torch) converts them into `BulletType.Bullet_helmetPea_black_fire` (`205`) with a **`4×` damage multiplier**.
2. **Steel-Storm Overdrive & Invulnerability (`SuperSnowGatling.SuperShoot`, `ShootingUpdate`, `TakeDamage`, `Crashed`):**
   * Inherited from `SuperSnowGatling`, every normal projectile fired by `Shoot1()` carries a **2% probability** to trigger `SuperShoot(float timer)` (default `timer = 5f`).
   * Entering overdrive immediately **restores 1× maximum toughness** (full 4,000 HP heal), activates **5 seconds of complete damage immunity** (`TakeDamage(...)`) and **crush immunity** (`Crashed(...)`), and drives `ShootingUpdate()` to emit **3 black football-iron peas every 0.02s** via `SuperShoot(angle, speed, x, y, mw, dmg)` using `MoveWay_superGatling`.
   * The inherited `SuperGatlingBlover followed` field supports pairing an aerial `SuperGatlingBlover` (`1471`) drone over `SuperSnowGatling`-derived ground shooters.
   * **Evolution Variant (`Bullet_helmetPea_black_big` — *Dense* / `质变-致密`):** Under Gods/Purgatory evolution upgrades, overdrive replaces the 0.02s scatter storm with giant piercing shells (`BulletType.Bullet_helmetPea_black_big = 241`, `Bullet_helmetPea_black_big : Bullet_pierce`) fired every `0.2s` (minimum 26 shells) at `10×` base ATK; each shell pierces indefinitely (`SetPenetrationTime()`), knocks back and deals up to 10 hits (every `0.2s`), and detonates via `OnDeath()` into a 180° forward fan of `20%` ATK black football peas.
3. **Travel Mode Modifiers (`UltiBuff.50` & `UltiBuff.51`):**
   * **Weak Modifier (`UltiBuff.50` — *Rapid Burst* / `极速爆发`, BWIKI `UltiBuffs.051`):**
     * **Gatling Line (`UltimateHelmetGatling` & `SuperGatling` family):** **Triples (`×3`)** the probability of triggering ultimate overdrive (`2%` $\rightarrow$ **`6%`** per normal bullet). On `SuperGatlingPeaMine` (`1432`), additionally upgrades its projectiles into explosive potato rounds (which trade explosion for `4×` damage through `UltimateTorch`).
     * **Sniper Line (`UltimatePortalSniper` / `PortalSniper` & lock-on SniperPeas):** Immediately fires **1 bonus follow-up attack** whenever a headshot triggers.
   * **Strong Modifier (`UltiBuff.51` — *Precision Shooting* / `精准射击`, BWIKI `UltiBuffs.052`):**
     * **Gatling Line (`UltimateHelmetGatling` & `SuperGatling` family):** **Doubles (`×2`)** bullet damage during overdrive and **eliminates wide random bullet scatter**, locking `SuperShoot(...)` / `MoveWay_superGatling` trajectories onto a concentrated straight forward line. On `SuperGatlingGloom` (`1484`), additionally grants **homing** to its projectiles.
     * **Sniper Line (`UltimatePortalSniper` / `PortalSniper` & lock-on SniperPeas):** Reduces the shot count required to trigger a headshot by **`-3`**.
4. **Toggleable Sub-Species (`UltimatePortalSniper` / `PortalSniper` — *Ultimate Time-Space Sniper* / `究极超时空狙击射手`):**
   * Switched from `UltimateHelmetGatling` via **Time-Space Shard** (`超时空碎片`) and **Football Helmet** (`橄榄帽`), with enum ID `PlantType.UltimatePortalSniper = 986` mapped to runtime class `Il2Cpp.PortalSniper : SniperPea` (inheriting from `SniperPea` rather than `SuperGatling`, while sharing Modifiers `50` and `51` via `MixData.BaseOfUltimatePlants`).
   * Base stats: **`300` HP**, **`900` damage every `3s`** (`DamageType.Shieldless`) with a **4-second temporal teleport/stasis** effect in `AttackZombie(...)`, and standard `SniperPea` headshots every **`6` shots** (`SniperPea.attackCount % 6 == 0`, reduced to `3` with `UltiBuff.51`) dealing **`1,000,000` `DamageType.MaxDamage`**.
   * **Verified 8-Shot Coordinated 6-Hit Mechanics (`Start` / `OnPlantShoot` / `Shoot1`):**
     * Registers on `GameEvent.OnPlantShoot` in `Start()` (unregistered in `DieEventMustExecute`) and tracks shots in inherited **`Plant.attributeCount`** (`0` $\rightarrow$ `7` $\rightarrow$ `0`).
     * **Strict slow-SniperPea filter:** Only increments `attributeCount` when **other non-`PortalSniper` slow `SniperPea` subclasses** shoot (`SniperPea`, `FireSniper`, `GarlicSniper`, `SniperChomper`, `StarSniper`, `SniperScaredy`). Both self-shots and shots from **other `PortalSniper` instances** are ignored (`attributeCount` unchanged), as are non-`SniperPea` fast/special snipers (`DoomSniper` `0.3s`, `SniperCattail` `1.5s`, `UltimateSniperGatling`, `UltimateBigSniper`, `SniperPuff`).
     * **Deferred execution & early-break caveat:** When the 8th qualifying shot wraps `attributeCount` from `7` $\rightarrow$ `0`, `OnPlantShoot` does **not** call `AttackZombie` synchronously — it triggers the firing animation, and **`PortalSniper.Shoot1()` executes ~`0.233s` later** running the up-to-6-hit `AttackZombie` loop. Each landed hit increments `SniperPea.attackCount` (`+1` toward headshot), but vanilla `Shoot1()` **does not retarget**: if `targetZombie` dies or becomes `null` during the `0.233s` windup or mid-volley, the remaining hits of the 6-hit combo are dropped.
5. **Non-Sub-Species Gatling Distinctions:**
   * `UltimateDoomGatling` (`PlantType = 971`, `Shooter` base) is a separate Weak Ultimate plant (*Doom Gatling*) with its own dedicated modifiers (`枕戈待旦` / `核能威慑`), unrelated to `UltiBuff.50`/`51`.
   * `UltimateSniperGatling` (`PlantType = 309`, `Shooter` base, with `LimDamage` and `wallnutSprite`) and `UltimateMinigun` (`PlantType = 301`, `Shooter` base, with `damageMultiplier`) are separate Abyss/SP-series shooters rather than sub-species of `UltimateHelmetGatling`.
6. **Harmony Modding Hook Tips:**
   * **Overdrive Trigger Rate, Duration & Spread:** Patch `SuperSnowGatling.Shoot1()` to adjust the `2%` / `6%` proc threshold, `SuperSnowGatling.SuperShoot(float timer)` to modify storm duration or full-HP heal, and `SuperSnowGatling.SuperShoot(float angle, float speed, float x, float y, BulletMoveWay mw, int dmg)` to alter storm bullet angle spread, speed, or damage. Filter `if (__instance.thePlantType == PlantType.UltimateHelmetGatling)` so changes do not unintentionally hit all `SuperSnowGatling` subclasses (`SuperGatling`, `SuperGatlingPeaMine`, `SuperGatlingPumpkin`, etc.).
   * **Invulnerability & Projectile Effects:** Hook `SuperSnowGatling.TakeDamage(...)` / `Crashed(...)` to alter storm invincibility, `UltimateHelmetGatling.GetBulletType()` to swap ammo types, or `Bullet_helmetPea_black.HitZombie(Zombie)` / `Bullet_helmetPea_black_big.OnDeath()` to tune knockback, armor shred, fear, or giant-shell shrapnel.
   * **Sub-Species Parity & Combo Hooking:** Because `UltimatePortalSniper` (`986`) uses runtime class `Il2Cpp.PortalSniper : SniperPea` instead of inheriting from `UltimateHelmetGatling`, mods targeting the full Index `25` archetype must separately patch `PortalSniper` (checking `plant.thePlantType == PlantType.UltimatePortalSniper`). Note that `OnPlantShoot(Object)` only increments `attributeCount` (`7` $\rightarrow$ `0`) and triggers the shoot animation; the actual 6-hit `AttackZombie` loop executes ~`0.233s` later inside `PortalSniper.Shoot1()`. To detect or retarget 6-hit combos reliably, track the `attributeCount` `7` $\rightarrow$ `0` wrap in `OnPlantShoot` and consume it in `PortalSniper.Shoot1()` rather than assuming `AttackZombie` runs synchronously inside `OnPlantShoot`.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
