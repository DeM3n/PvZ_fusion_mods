# Entity Anatomy: `UltimateSeaShroom` (Scylla Leviathan)

* **Plant Index (`TravelUnlocks`):** `22` (`TravelUnlocks.UltimateSeaShroom = 22`)
* **PlantType Enum:** `PlantType.UltimateSeaShroom = 960` | Fusion Materials: `PlantType.BigSeaShroom = 1175` (`SuperSeaShroom`), `PlantType.PuffSeaShroom = 1302` (`PuffSeaShroom`)
* **Travel Mode Modifiers:** Weak `UltiBuff` = `44` *(Deep-Sea Dread / `深海恐惧`)* | Strong `UltiBuff` = `45` *(Swarm Attack / `群体出动`)*
* **Evolution Recipe:** `SuperSeaShroom` (`PlantType.BigSeaShroom = 1175`; EN: **Kraken-shroom** / CN: `海妖菇`, fused from `Tanglekelp` + `SeaShroom` + `Tanglekelp` with Jicamagicker / `融合洋芋` in the center) + `PuffSeaShroom` (`PlantType.PuffSeaShroom = 1302`; EN: **Minnow-shroom** / *Sardine-shroom* / CN: `海蘑菇群`, fused from `SeaShroom` + `PuffShroom`) *(CN: `究极海妖菇`; EN: **Scylla Leviathan**)*
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `UltimateSeaShroom`
* **Sub-Species & Related Classes:**
  * `UltimateSeaShroom` has **no** separate `PlantType` sub-species in `Assembly-CSharp.dll`; instead, it implements **4 in-place combat forms** via its nested enum `UltimateSeaShroom.Status` (`Default`, `Ice`, `Hypno`, `Doom`), toggled by playing Ice-shroom, Hypno-shroom, or Doom-shroom cards onto it (`TryUseCard` $\rightarrow$ `ChangeStatus`).
  * `Tentacle` (`Tentacle : MonoBehaviour`) implements the autonomous **Floating Tangler** (`漂浮缠绕蘑菇` / `海蘑眷族`) entity dispatched by `UltimateSeaShroom` to drag zombies into water (tracked on victims via `Zombie.tentacle`).
  * `Bullet_seaShroom` (`BulletType.Bullet_seaShroom = 182`, inheriting `Bullet` $\rightarrow$ `Bullet_squash` $\rightarrow$ `Bullet_seaShroom`) implements the bouncing sea-shroom projectile fired by `Shoot1()` that splashes into water to charge `UltimateSeaShroom`.
  * `KelpEffect` (`EffectType.Kelp = 7`, inheriting `BaseEffect` $\rightarrow$ `ZombieEffect` $\rightarrow$ `KelpEffect`) implements the Tangled (`水草值`) debuff applied during knockback/aquatic interactions.
  * *(Disambiguation — `UltimateFireSeaShroom`: `PlantType.UltimateFireSeaShroom = 996` [CN: `究极爆焱海蘑菇`, inheriting `Shooter` and overriding `ChargeByFire(int)`] is **not** a sub-species of `UltimateSeaShroom` and does **not** share Modifiers `44` or `45`. It is the aquatic sub-species of `UltimateCattail` [Index `21`, `PlantType.UltimateCattail = 958`, CN: `究极爆焱猫尾草`], sharing Modifiers `42` and `43`.)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Fusion material 1: Kraken-shroom (海妖菇, PlantType.BigSeaShroom = 1175)
    public class SuperSeaShroom : Shooter
    {
        public SortingGroup handGroup { get; set; }
        public GameObject hand { get; set; }

        public virtual void Awake();
        public virtual Bullet Shoot1();
        public virtual void PlantShootUpdate();
        public virtual void FixedUpdate();
        public void GrabUpdate();
        public virtual void AttributeEvent();
        public void AnimGrab();
    }

    // Fusion material 2: Minnow-shroom / Sardine-shroom (海蘑菇群, PlantType.PuffSeaShroom = 1302)
    public class PuffSeaShroom : SmallPuff
    {
        public List<Transform> shoots { get; set; }
        public List<GameObject> head { get; set; }

        public virtual void Awake();
        public virtual void AttributeEvent();
        public virtual Bullet Shoot1();
    }

    // Ultimate tier (Scylla Leviathan / 究极海妖菇, PlantType.UltimateSeaShroom = 960)
    public class UltimateSeaShroom : Shooter
    {
        public enum Status
        {
            Default = 0,
            Ice = 1,
            Hypno = 2,
            Doom = 3
        }

        public List<GameObject> heads { get; set; }        // Head visual rig elements toggled per form
        public List<GameObject> tentacles { get; set; }    // Standard tentacle visual rig elements
        public List<GameObject> iceTentacles { get; set; } // Ice-form tentacle visual rig elements
        public Status status { get; set; }                 // Active combat form (Default / Ice / Hypno / Doom)
        public Transform stem { get; set; }
        public SortingGroup g { get; set; }

        public virtual void Awake();                       // Initializes 8,000 HP, crush/freeze/fire-seal immunities
        public virtual void AttributeEvent();              // Periodic 15s cycle: AoE knockback & Tentacle dispatch
        public void AnimKnockBack();                       // Animation event triggering radial knockback & KelpEffect stacks
        public virtual Bullet Shoot1();                    // Primary attack: 1x (or 3x w/ UltiBuff.45) Bullet_seaShroom
        public void EatSeaShroom(int count);               // Consumes fed Sea-shrooms (+4 charge per Sea-shroom)
        public virtual bool Instead(int theDamage);        // Charge-based damage negation & Hypno-form damage redirect
        public virtual int GetDamage(int damage);          // Per-hit damage cap (200 default; 20 in Status.Ice)
        public void ChangeStatus(PlantType thePlantType, bool eat); // Transitions status, heals 1,000 HP, swaps visuals
        public virtual Bullet Shoot2();                    // Secondary discharge / Floating Tangler launch helper
        public virtual void OnAfterInitText();             // Binds live floating charge/status readout after InitText()
        public virtual bool TryUseCard(PlantType thePlantType, ref Plant plant); // Intercepts Ice/Hypno/Doom cards
        public string _OnAfterInitText_b__15_0();          // Compiler-generated text delegate for live UI readout
    }

    // Autonomous Floating Tangler (漂浮缠绕蘑菇 / 海蘑眷族) spawned by UltimateSeaShroom
    public class Tentacle : MonoBehaviour
    {
        public Board board { get; set; }
        public int waterRow { get; set; }                  // Row index of nearest water destination tile
        public Vector3 waterPosition { get; set; }         // World position of nearest water drag destination
        public int damage { get; set; }
        public Zombie targetZombie { get; set; }           // Currently targeted zombie (cross-linked via Zombie.tentacle)
        public bool grab { get; set; }
        public Status status { get; set; }                 // Inherits parent UltimateSeaShroom.Status at spawn
        public UltimateSeaShroom plant { get; set; }       // Back-reference to owning UltimateSeaShroom for charge refund
        public int count { get; set; }                     // Remaining grabs (1 base; 3 w/ UltiBuff.44)
        public Animator anim { get; set; }
        public float timer { get; set; }
        public float speed { get; set; }
        public bool eat { get; set; }                      // True when triggered directly by card-eat (e.g., Doom form)
        public PlantType FromType { get; }

        public void Awake();
        public void Grab();                                // Drags targetZombie into water or deals % Max-HP boss damage
        public void GetNearestWaterBox(int currentRow, int currentColumn); // Resolves nearest aquatic tile for dragging
        public void GrabOver();                            // Completes drag, refunds charge (+10 w/ UltiBuff.44), decrements count
        public void Update();                              // Drives homing travel, targeting, and drag state machine
        public bool CheckZombie2(Zombie zombie);           // Secondary target eligibility filter
        public bool CheckZombie(Zombie zombie);            // Primary target eligibility filter
    }

    // Bouncing Sea-shroom projectile launched by Shoot1() (BulletType.Bullet_seaShroom = 182)
    public class Bullet_seaShroom : Bullet_squash
    {
        public Transform spriteObject { get; set; }

        public virtual void Awake();
        public virtual void JumpLand();                    // Drops into water after hitting a zombie, granting +1 charge
        public virtual void FixedUpdate();
    }

    // Tangled soft-control status effect applied by aquatic/knockback hits (EffectType.Kelp = 7)
    public class KelpEffect : ZombieEffect
    {
        public float duration { get; set; }
        public GameObject kelp { get; set; }
        public bool SoftControl { get; }
        public EffectType EffectType { get; }

        public virtual void OnStart();
        public virtual void OnUpdate();
        public virtual void OnRemove();
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Aquatic Titan Durability, Damage Capping & Knockback (`Awake`, `GetDamage`, `Instead`, `AnimKnockBack`):**
   * **Scylla Leviathan** (`PlantType.UltimateSeaShroom = 960`) is an aquatic frontline powerhouse with **8,000 toughness**, **300 damage per 1.5s** baseline attack, and innate immunity to freezing, fire-sealing, and instant crushing (`Awake()`).
   * **Per-Hit Damage Cap (`GetDamage`):** Caps incoming single-hit damage at **200** by default (crushing vehicles/bosses likewise deal at most 200 damage and are repelled ~0.75 tiles rightward). Switching to `Status.Ice` tightens this cap dramatically from **200 $\rightarrow$ 20**.
   * **Charge Mitigation & Damage Redirection (`Instead`):** Intercepts incoming damage—consuming accumulated charge to reduce damage down to `1`, or (while in `Status.Hypno`) offloading damage taken onto hypnotized zombies across the board.
   * **Periodic Knockback & Tangle Wave (`AttributeEvent`, `AnimKnockBack`, `KelpEffect`):** Every **15 seconds**, `AttributeEvent()` triggers `AnimKnockBack()` to push nearby zombies back while stacking Tangled (`水草值` / `KelpEffect`, `EffectType.Kelp = 7`), slowing targets and enabling Tangle-threshold percentage HP damage.
2. **Sea-Shroom Volley, Feeding & Charge Economy (`Shoot1`, `Bullet_seaShroom`, `EatSeaShroom`, `OnAfterInitText`):**
   * **Primary Volley (`Shoot1`):** Fires `Bullet_seaShroom` (`BulletType.Bullet_seaShroom = 182`) every ~1.5s. Upon hitting a zombie, the projectile bounces/drops into the water via `Bullet_seaShroom.JumpLand()`, feeding **`+1` charge** back to `UltimateSeaShroom` (and lane-sharing charge across `UltimateSeaShroom` instances).
   * **Direct Card Feeding (`Mouse.TryEatSeashroom` $\rightarrow$ `EatSeaShroom`):** Planting a standard `SeaShroom` card directly onto `UltimateSeaShroom` feeds it immediately via `EatSeaShroom(int count)`, granting **`+4` charge** per Sea-shroom (and synergizing with Sea-shroom producers like `PuffSeaShroom`).
   * **Live Readout (`OnAfterInitText`):** Binds `_OnAfterInitText_b__15_0()` to render current charge/status telemetry directly above the plant.
3. **Autonomous Floating Tangler Summons (`Shoot2`, `AttributeEvent`, `Tentacle`):**
   * Whenever accumulated charge reaches threshold ($\ge 2$ points, consuming 2 charge) or on its 15-second `AttributeEvent()` cycle, `UltimateSeaShroom` dispatches a **`Tentacle`** (Floating Tangler / `漂浮缠绕蘑菇` / `海蘑眷族`).
   * `Tentacle.Update()` locks onto a valid target (`CheckZombie` / `CheckZombie2`), resolves the closest aquatic destination via `GetNearestWaterBox(int currentRow, int currentColumn)`, and executes `Grab()` $\rightarrow$ `GrabOver()` to drag normal zombies into water for an instant drown—or inflict heavy **Max-HP percentage damage** against bosses/leaders that cannot be dragged.
   * Active grabs cross-link the victim through `Zombie.tentacle` and retain a direct reference to `UltimateSeaShroom plant` so successful drowns can refund energy back to the caster.
4. **In-Place 4-Form Card Switching (`TryUseCard`, `ChangeStatus`, `UltimateSeaShroom.Status`):**
   * Rather than evolving into distinct `PlantType` sub-species, `UltimateSeaShroom.TryUseCard(PlantType thePlantType, ref Plant plant)` intercepts specific mushroom seed packets and delegates to `ChangeStatus(PlantType thePlantType, bool eat)`, restoring **1,000 HP** and switching `status` (swapping `heads`, `tentacles`, and `iceTentacles` visuals):
     * **`Status.Default` (`0`):** Baseline Scylla Leviathan (`200` per-hit damage cap).
     * **`Status.Ice` (`1` — *Ice Form* / `寒冰形态`, via `IceShroom` card):** Activates `iceTentacles`, compresses `GetDamage(int)`'s single-hit cap from **200 $\rightarrow$ 20**, and grants protective **300 HP shields** to plants in its lane on attacks/ice interactions.
     * **`Status.Hypno` (`2` — *Hypno Form* / `魅惑形态`, via `HypnoShroom` card):** Dispatched `Tentacle` summons pull hypnotized zombies into water to convert them into hypnotized **Cherry Submarines** (`CherrySubmarine`), while `Instead(int)` transfers incoming damage taken by `UltimateSeaShroom` onto hypnotized zombies on the board.
     * **`Status.Doom` (`3` — *Doom Form* / `毁灭形态`, via `DoomShroom` card):** Immediately launches a special card-triggered Doom `Tentacle` (`eat = true`) that homes in on the **highest-HP zombie on the entire board**, dealing **50% Max HP** damage and detonating a craterless Doom-shroom explosion.
5. **Travel Mode Modifiers (`UltiBuff.44` & `UltiBuff.45`):**
   * **Weak Modifier (`UltiBuff.44` — *Deep-Sea Dread* / `深海恐惧`):**
     * Triples (`×3`) `Tentacle` grab capacity (`Tentacle.count`: `1` $\rightarrow$ `3` grabs, or `3×` damage against non-draggable bosses/leaders).
     * Grants **`+10` charge** to `Tentacle.plant` for every zombie successfully dragged into water/drowned, creating a self-sustaining Tentacle loop.
   * **Strong Modifier (`UltiBuff.45` — *Swarm Attack* / `群体出动`):**
     * Upgrades `UltimateSeaShroom.Shoot1()` to fire **3 `Bullet_seaShroom` projectiles** simultaneously per volley (up from 1), tripling ranged output and accelerating splash-to-charge generation across the lane.
6. **Harmony Modding Hook Tips:**
   * **Volley & Charge Tuning:** Prefix/Postfix `UltimateSeaShroom.Shoot1()` or `Bullet_seaShroom.JumpLand()` to customize multi-shot projectile spread, base damage, or charge gained per splash; patch `EatSeaShroom(int count)` to alter the `+4` charge value from Sea-shroom feeding.
   * **Damage Cap & Redirection:** Patch `UltimateSeaShroom.GetDamage(int damage)` to adjust the `200` / `20` per-hit cap per `status`, or hook `UltimateSeaShroom.Instead(int theDamage)` to tweak charge-burn damage reduction and Hypno-form zombie meat-shielding.
   * **Card Form Switching:** Prefix `UltimateSeaShroom.TryUseCard(PlantType, ref Plant)` or Postfix `ChangeStatus(PlantType, bool)` to add custom mushroom forms, modify the `1,000 HP` heal on form switch, or enable zero-cost form cycling.
   * **Floating Tangler AI:** Patch `Tentacle.CheckZombie(Zombie)` / `Grab()` / `GrabOver()` to override boss grab immunity, alter `Tentacle.count` (default `1`, or `3` under `Lawnf.TravelUltimate((UltiBuff)44)`), or rescale the `+10` drown charge refund.
   * **Family Scope Caution:** Do **not** bundle `PlantType.UltimateFireSeaShroom` (`996`, `UltimateFireSeaShroom`) into `UltimateSeaShroom` patches—it inherits `ChargeByFire(int)` and belongs to the **`UltimateCattail`** archetype (Index `21`, `UltiBuff.42` & `UltiBuff.43`).

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
