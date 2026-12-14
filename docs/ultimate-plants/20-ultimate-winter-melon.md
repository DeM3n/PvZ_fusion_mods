# Entity Anatomy: `UltimateWinterMelon` (Maelonstrom / Ultimate Winter Melon)

* **Plant Index (`TravelUnlocks`):** `20` (`TravelUnlocks.UltimateWinterMelon = 20`)
* **PlantType Enum:** `PlantType.UltimateWinterMelon = 957` | Sub-species: `PlantType.UltimateIceDoom = 981`
* **Localized Names:** **Maelonstrom** (*Ultimate Winter Melon*) | Chinese: **究极冰神西瓜** (*究极冰神西瓜投手*)
* **Travel Mode Modifiers:** Weak `UltiBuff` = `40` *(Concentrated Bombardment / `集中轰炸`)* | Strong `UltiBuff` = `41` *(Single-Minded Focus / `聚精会神`)*
* **Evolution Recipe:** `WinterMelon` (**Winter Melon** / `冰瓜`) + `PortalMelon` (**Portal-pult** / **Chrono-Melon** / `超时空西瓜投手`) *(unordered fusion; toggleable with `UltimateIceDoom` via ordered recipes)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `UltimateWinterMelon`
* **Sub-Species & Related Classes:**
  * `UltimateWinterCloud` (`MonoBehaviour`) implements the singleton summoned **Ice God Nebula / Winter Cloud** (`冰神星云`) weather controller spawned via `UltimateWinterCloud.SetCloud(bool melonSputter)`.
  * `Bullet_winterMelon_ultimate` (`Bullet` $\rightarrow$ `Bullet_cabbage` $\rightarrow$ `Bullet_winterMelon_ultimate`) implements the cryo-portal melon projectile and its **Eternal Nova (`永寂新星`)** mini black-hole spawn fields (`existBlackHole`, `theBlackHole`, `holePrefab`).
  * `UltimateIceDoom` (`Plant` $\rightarrow$ `UltimateIceDoom`, `PlantType.UltimateIceDoom = 981`, **Ultimate Frost-God Doom-shroom** / `究极冰神毁灭菇`) is the toggleable sub-species (`UltimateWinterMelon` + `DoomShroom` $\rightarrow$ `UltimateIceDoom`; `UltimateIceDoom` + `Melonpult` $\rightarrow$ `UltimateWinterMelon`) that shares Modifiers `40` and `41` via `MixData.BaseOfUltimatePlants`.
  * **Separate Ice-Series Plants (NOT sub-species of `UltimateWinterMelon`):** `UltimateIceShroom` (`PlantType.UltimateIceShroom = 992`, *Cold Silence Ice-shroom* / `冷寂寒冰菇`) with its sub-species `UltimateIceShroom2` (`PlantType.UltimateIceShroom2 = 995`, *Annihilation Ice-shroom* / `寂灭寒冰菇`), and `UltimateSnowGatlingPuff` (`PlantType.UltimateSnowGatlingPuff = 987`, *Ultimate Ice Gatling Puff* / `究极寒冰小喷菇`) with its sub-species `UltimateSunGatlingPuff`, belong to independent Weak-Ultimate evolution lines with their own modifiers.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Ultimate tier: Maelonstrom / 究极冰神西瓜 (PlantType.UltimateWinterMelon = 957)
    public class UltimateWinterMelon : Shooter
    {
        public GameObject stage2 { get; set; }            // Visual attachment enabled at Stage 2 (> 50 charge)
        public GameObject stage3_1 { get; set; }          // Visual attachment part 1 enabled at Stage 3 (> 100 charge)
        public GameObject stage3_2 { get; set; }          // Visual attachment part 2 enabled at Stage 3 (> 100 charge)
        public bool summoning { get; set; }               // Guards against overlapping cloud-summon animations

        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow); // Refreshes MelonPot state on Glove move
        public virtual void OnCreate(int theColumn, int theRow); // Initializes tile state & MelonPot synergy
        public virtual void Start();
        public void TrySummon();                          // Player-triggered Nebula summon check (> 50 charge, costs 30)
        public void AnimSummon();                         // Animation event callback invoking UltimateWinterCloud.SetCloud(...)
        public void UpdateStage();                        // Toggles stage2 / stage3_1 / stage3_2 visuals from current charge
        public virtual void PlantShootUpdate();           // High-cadence (~0.35s) firing loop
        public void ExtraShoot();                         // Secondary / bonus volley firing routine
        public virtual Bullet Shoot1();                   // Primary Bullet_winterMelon_ultimate launcher
        public ValueTuple<Il2CppStructArray<float>, Plant> FindUmbrella(Vector2 startPosition); // Locates allied Emerald/Cabbage Umbrella for lob relay
        public bool CheckZombie(Zombie zombie);           // Target validity predicate
        public virtual void OnAfterInitText();            // Binds live floating charge-counter text
        public string _OnAfterInitText_b__15_0();
    }

    // Summoned weather controller: Ice God Nebula / 冰神星云
    public class UltimateWinterCloud : MonoBehaviour
    {
        public UltimateWinterCloud Instance { get; set; } // Active board singleton (only 1 Nebula may exist at once)
        public bool raised { get; set; }                  // True when summoned at Stage 3 (> 100 charge): doubles melon barrage output
        public PlantStatus theStatus { get; set; }        // Inherited status flags from the summoning plant
        public bool melonSputter { get; set; }            // Inherited MelonPot splash/portal enhancement flag
        public Board board { get; set; }
        public float shootTimer { get; set; }             // Cadence timer for falling Bullet_winterMelon_ultimate projectiles
        public float timer { get; set; }                  // Elapsed active lifetime (first 5s drives UltiBuff.40 focus targeting)
        public float maxTimer { get; set; }               // Total cloud lifetime (~10s)
        public Zombie targetZombie { get; set; }          // Lowest-HP focus target tracked under UltiBuff.40 (集中轰炸)
        public bool lianxie { get; set; }                 // True when Eternal Nova (永寂新星) synergy with UltimateCorn is active

        public void Awake();
        public void Update();
        public static void SetCloud(bool melonSputter);   // Spawns or refreshes the singleton cloud across the board
    }

    // Primary cryo-portal melon projectile (BulletType.Bullet_winterMelon_ultimate)
    public class Bullet_winterMelon_ultimate : Bullet_cabbage
    {
        public bool existBlackHole { get; set; }          // True when carrying an Eternal Nova mini black-hole seed
        public GameObject theBlackHole { get; set; }      // Active spawned mini black-hole instance
        public GameObject holePrefab { get; set; }        // Prefab for Eternal Nova mini black hole

        public virtual void Awake();
        public virtual void InitData();                   // Configures damage, splash radius (UltiBuff.41), and synergy flags
        public virtual void HitLand();
        public virtual void HitZombie(Zombie z);          // Applies Chill/Cryo, 4x frozen bonus, teleport spread & charge gain
    }

    // Toggleable sub-species: Ultimate Frost-God Doom-shroom / 究极冰神毁灭菇 (PlantType.UltimateIceDoom = 981)
    public class UltimateIceDoom : Plant
    {
        public GameObject targetPrefab { get; set; }      // Reticle / target indicator prefab
        public List<GameObject> bodies { get; set; }      // Stage body visuals / spacetime ice-stream segments
        public GameObject portalIn { get; set; }          // Paired cryo-portal entry object
        public GameObject portalOut { get; set; }         // Paired cryo-portal exit object
        public int targetColumn { get; set; }
        public int targetRow { get; set; }
        public int _dmg { get; set; }                     // Base explosion / ice-stream damage value

        public virtual void Start();
        public virtual bool OnCrash();
        public virtual void AttributeEvent();
        public void SetTarget(int theColumn, int theRow);
        public void AnimPortal();                         // Spawns vertical portal pairs & spacetime ice streams (compressed to 1 col by UltiBuff.40)
        public void AnimPreExplode();
        public bool LevelUp();                            // Advances energy tier / stable form upgrade
        public void Explode(int theColumn, int theRow);   // Full-screen cryo-ash detonation (3,600 base ash damage)
        public void ActionOnZombie(Zombie zombie);        // Applies teleport status, execution checks & UltiBuff.41 boss %HP damage
        public void UpdateSprite();
        public virtual bool TryUseCard(PlantType thePlantType, ref Plant plant); // Consumes Doom-shroom cards to trigger LevelUp()
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Rapid Cryo-Portal Barrage, Umbrella Relay & Melon Pot Synergy (`PlantShootUpdate`, `Shoot1`, `ExtraShoot`, `FindUmbrella`, `OnCreate`, `OnMove`):**
   * Unlike `WinterMelon` and `PortalMelon` (which inherit from `Thrower` $\rightarrow$ `Melonpult`), `UltimateWinterMelon` inherits directly from `Shooter` and drives its own rapid firing loop (`PlantShootUpdate()`, ~`0.35s` interval) against targets validated by `CheckZombie(Zombie zombie)`.
   * Each `Shoot1()` launches a `Bullet_winterMelon_ultimate` (`300` base damage, `1.11`-tile no-falloff circular splash) that applies Chill + `20` Cryo Points before damage calculation, deals **`4×` direct damage** to Frozen zombies, and propagates Chrono-Portal teleportation effects. `ExtraShoot()` handles bonus volley emissions.
   * Because it does not inherit from `Thrower`, `UltimateWinterMelon` implements its own `FindUmbrella(Vector2 startPosition)` returning `ValueTuple<Il2CppStructArray<float>, Plant>` to locate allied relay umbrellas (such as **Emerald Umbrella** / `绿宝石伞`) for flattened-arc, damage-stacking projectile relays.
   * `OnCreate(int theColumn, int theRow)` and `OnMove(...)` detect whether the plant sits on a **Melon Pot (`MelonPot`)**, upgrading its Chrono-Portal spread (hitting a teleported zombie inflicts `1.5s` teleport status on **`3`** nearby non-teleported zombies instead of `2`) and forwarding `melonSputter = true` when summoning `UltimateWinterCloud`.
2. **3-Stage Charge Growth & Ice God Nebula Summon (`stage2`, `stage3_1`, `stage3_2`, `UpdateStage`, `TrySummon`, `AnimSummon`, `UltimateWinterCloud`):**
   * Every direct `Bullet_winterMelon_ultimate` hit accumulates `+1` energy/charge, rendered live via `OnAfterInitText()` / `_OnAfterInitText_b__15_0()`, while `UpdateStage()` switches visual stage objects:
     * **Stage 1 (`≤ 50` charge):** Standard high-speed cryo-portal melon barrage.
     * **Stage 2 (`> 50` charge — activates `stage2`):** Unlocks manual clicking (`TrySummon()`, guarded by `summoning`), spending **`30` charge** to trigger `AnimSummon()` $\rightarrow$ `UltimateWinterCloud.SetCloud(bool melonSputter)`.
     * **Stage 3 (`> 100` charge — activates `stage3_1` & `stage3_2`):** Summons an upgraded Nebula (`UltimateWinterCloud.raised = true`) with **doubled (`2×`) falling-melon density**.
   * `UltimateWinterCloud` operates as a board singleton (`Instance`, only one Nebula active at a time): it spawns on the left edge of the lawn, drifts rightward over `maxTimer` (`10s`), and continuously rains `Bullet_winterMelon_ultimate` projectiles across the battlefield on `shootTimer`.
3. **Travel Mode Modifiers (`UltiBuff.40` & `UltiBuff.41`):**
   * **Weak Modifier (`UltiBuff.40` — *Concentrated Bombardment* / `集中轰炸`):**
     * **On `UltimateWinterMelon`:** During the first **`5s`** of an `UltimateWinterCloud` summon, the Nebula locks onto the lowest-HP zombie (`targetZombie`) and focuses its falling-melon barrage into the **3 columns surrounding that target**, drastically boosting hit efficiency and kill confirmation.
     * **On `UltimateIceDoom`:** Compresses spawned cryo-portals into a single pair in one column while **doubling (`2×`)** total spacetime ice-stream output (e.g., `10 / 20 / 50` streams across upgrade tiers).
   * **Strong Modifier (`UltiBuff.41` — *Single-Minded Focus* / `聚精会神`):**
     * **On `UltimateWinterMelon`:** Multiplies direct `Bullet_winterMelon_ultimate` damage by **`6×`** while reducing its splash radius by **`50%`**, pivoting Maelonstrom into a single-target/boss shredder. Additionally, Boss and Leader zombies immune to teleportation still take **`1%` of their current HP per `1s` of attempted teleport duration**.
     * **On `UltimateIceDoom`:** Applies the same teleport-immunity percent-HP conversion against Boss/Leader zombies alongside amplified focused burst output.
4. **Golden Cross-Plant Synergy — Eternal Nova (`永寂新星` / `UltimateWinterCloud.lianxie`):**
   * Pairing `UltimateWinterMelon` with **`UltimateCorn`** (*Paradox Kernel-pult* / `究极超时空玉米`) enables the **Eternal Nova (`永寂新星`)** synergy (`UltimateWinterCloud.lianxie = true`).
   * While `lianxie` is active, every melon dropped by `UltimateWinterCloud` receives a massive damage multiplier (`6×`) and carries a mini black-hole seed (`Bullet_winterMelon_ultimate.existBlackHole` / `theBlackHole` / `holePrefab`), while `UltimateCorn` fires pure ultimate black-hole seeds whose singularities no longer absorb `Bullet_winterMelon_ultimate` shots.
5. **Toggleable Sub-Species: `UltimateIceDoom` (`究极冰神毁灭菇`, `PlantType.UltimateIceDoom = 981`):**
   * Fused via ordered recipe `UltimateWinterMelon` + `DoomShroom` (and convertible back via `UltimateIceDoom` + `Melonpult`); inherits both `UltiBuff.40` and `UltiBuff.41` via `MixData.BaseOfUltimatePlants`.
   * Combines full-screen `3,600` cryo-ash detonations (`Explode`) with paired vertical portals (`portalIn`, `portalOut`, `AnimPortal`) that fire spacetime ice streams (`bodies`) applying/executing teleported zombies (`ActionOnZombie`).
   * Feeding `DoomShroom` seed cards triggers `TryUseCard(...)` $\rightarrow$ `LevelUp()` / `UpdateSprite()`, upgrading its energy tier and transitioning between unstable and stable forms (`稳定的究极冰神毁灭菇`).
6. **Clarification on Separate Ice-Series Ultimate Plants:**
   * **`UltimateIceShroom` (`PlantType.UltimateIceShroom = 992`, *Cold Silence Ice-shroom* / `冷寂寒冰菇`) & `UltimateIceShroom2` (`PlantType.UltimateIceShroom2 = 995`, *Annihilation Ice-shroom* / `寂灭寒冰菇`):** Independent Weak-Ultimate Ice-shroom branch (`IceShroom` + `IceDoom`) centered on extreme-cold stacks (`cnt`/`limit`) and damage-triggered chains (`OnZombieTakeDamage`/`FromTo`), with its own Weak-Ultimate modifier (`悬冰百丈`). **Not** sub-species of `UltimateWinterMelon`.
   * **`UltimateSnowGatlingPuff` (`PlantType.UltimateSnowGatlingPuff = 987`, *Ultimate Ice Gatling Puff* / `究极寒冰小喷菇`) & `UltimateSunGatlingPuff`:** Independent Weak-Ultimate Puff-shroom branch (`PuffShroom` + `SnowGatling`) with its own Weak-Ultimate modifiers (`势如破竹` / `冻彻心扉`). **Not** sub-species of `UltimateWinterMelon`.

---

## 3. Harmony Modding & Casting Notes

```csharp
// Safe runtime casting for PlantType.UltimateWinterMelon (957) and sub-species UltimateIceDoom (981)
if (plant.thePlantType == PlantType.UltimateWinterMelon)
{
    var winterMelon = plant.TryCast<UltimateWinterMelon>();
    if (winterMelon != null && !winterMelon.summoning)
    {
        winterMelon.TrySummon();
    }
}
else if (plant.thePlantType == PlantType.UltimateIceDoom)
{
    var iceDoom = plant.TryCast<UltimateIceDoom>();
    if (iceDoom != null)
    {
        iceDoom.LevelUp();
    }
}

// Inspecting or modifying the active singleton Nebula (UltimateWinterCloud)
var cloud = UltimateWinterCloud.Instance;
if (cloud != null)
{
    bool isStage3 = cloud.raised;
    bool isEternalNova = cloud.lianxie;
}
```

* **High-Value Patch Targets:**
  * `UltimateWinterMelon.TrySummon()` / `AnimSummon()` — adjust charge threshold (`50` / `100`), summon cost (`30`), or enable automatic Nebula summoning.
  * `UltimateWinterMelon.Shoot1()` / `ExtraShoot()` / `FindUmbrella(Vector2)` — modify rapid-fire volley logic or customize umbrella relay targeting.
  * `UltimateWinterCloud.SetCloud(bool)` / `UltimateWinterCloud.Update()` — extend Nebula duration (`maxTimer`), accelerate rain cadence (`shootTimer`), toggle Stage 3 (`raised`), force `lianxie` (Eternal Nova), or retune `UltiBuff.40` focus targeting (`targetZombie`).
  * `Bullet_winterMelon_ultimate.InitData()` / `HitZombie(Zombie)` — rebalance `UltiBuff.41` (`6×` damage vs. `-50%` splash radius), boss teleport-immunity `%HP` damage, or Eternal Nova `holePrefab` black-hole spawns.
  * `UltimateIceDoom.TryUseCard(PlantType, ref Plant)` / `AnimPortal()` / `Explode(int, int)` / `ActionOnZombie(Zombie)` — customize Doom-shroom card upgrades (`LevelUp`), portal compression (`UltiBuff.40`), or teleport execution thresholds.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
