# Entity Anatomy: `NuclearDoomCherry` (Big Bang Cherry)

* **AdvBuff Pair Index:** `15` (`AdvBuff 30` / `31` — Non-Shop Odyssey Line; `TravelAdvanture.NuclearDoomCherry`)
* **PlantType IDs:** `NuclearDoomCherry` (`959`) | Sub-Species: `NuclearSquash` (`965`, *Big Crunch Squash*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `NuclearDoomCherry` *(Big Bang Cherry)*: `300` HP | `3,600` base attack dmg | `425` Sun | `90s` CD
  * `NuclearSquash` *(Big Crunch Squash)*: `300` HP | `3,600` base attack dmg | `325` Sun | `90s` CD
* **Travel Mode Modifiers (`AdvBuff`):**
  * **`AdvBuff 30` (*Lingering Fallout*):** Increases `Big Bang Cherry` and `Big Crunch Squash`'s **Particle Soup** (`RadiationEffect`) initial duration from `7s` → `10s`.
  * **`AdvBuff 31` (*Chain Reaction*):** Unlocks **Big Crunch Squash** (`NuclearSquash`) sub-species. Grants explosive and doom projectiles a small chance to transform into **Cosmic Debris** (`Bullet_nuclear`) dealing `12×` damage when they hit zombies.
* **Evolution Recipe (`BaseOfUltimatePlants`):** `DoomCherry` (*Black Cherry*) + `CherryBomb` (Base seeds: `2 × CherryBomb` (`2`) + `DoomShroom` (`11`); `+ Squash` (`13`) for `NuclearSquash`).
* **Inheritance Chain:** `Plant` $\rightarrow$ `NuclearDoomCherry` | `Plant` $\rightarrow$ `Squash` $\rightarrow$ `NuclearSquash`
* **Sub-Species / Related Classes:** `NuclearSquash` *(Big Crunch Squash)*, `RadiationEffect` *(Particle Soup zone)*, `Bullet_nuclear` *(Cosmic Debris / nuclear piercing projectile)*, `BoardAction`

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Primary Weak-Ultimate tier (Big Bang Cherry — instant nuclear detonation + Particle Soup)
    public class NuclearDoomCherry : Plant
    {
        public GameObject radiationPrefab { get; set; } // Visual prefab passed to BoardAction.CreateRadiation

        public virtual void Awake();                                           // Initializes nuclear cherry & radiation prefab
        public virtual void Crashed(int level, int soundID, Zombie zombie);    // Triggers early detonation if crushed/smashed
        public virtual void AttributeEvent();                                  // Animation detonation callback: massive AoE blast + spawns Particle Soup
    }

    // Sub-species squash variant (Big Crunch Squash; unlocked by AdvBuff 31)
    public class NuclearSquash : Squash
    {
        public GameObject radiationPrefab { get; set; } // Particle Soup visual prefab spawned on slam
        public Vector2 Range { get; }                   // Expanded nuclear crush/detection area override

        public virtual void Awake();                    // Initializes squash state & radiation prefab
        public virtual void AttackZombie();             // Overrides Squash slam to unleash 3,600-dmg nuclear blast + Particle Soup
    }

    // Persistent "Particle Soup" radiation field spawned on detonation (tracked per Board)
    public class RadiationEffect
    {
        public static Dictionary<Board, RadiationEffect> active { get; set; } // Active Particle Soup zone per Board
        public Board board { get; set; }
        public Vector2 position { get; set; }
        public float radius { get; set; }
        public int damage { get; set; }
        public PlantType fromType { get; set; }
        public ParticleLease visual { get; set; }
        public float damageTimer { get; set; }
        public CancellationTokenSource lifetime { get; set; }
        public float Remaining { get; set; }            // Remaining Particle Soup duration (7s base, 10s with AdvBuff 30)
        public bool Completed { get; set; }

        public RadiationEffect(Board board, Vector2 position, float radius, int damage, PlantType fromType, float duration, ParticleLease visual);
        public UniTask RunAsync(CancellationToken token); // Async lifetime loop driving radiation ticks
        public void Step(float dt);                       // Periodic DoT & radiation zone tick
        public void Stop();                               // Terminates active Particle Soup effect & releases visual
    }

    // Piercing "Cosmic Debris" nuclear projectile (BulletType.Bullet_nuclear = 181; boosted by AdvBuff 31)
    public class Bullet_nuclear : Bullet_pierce
    {
        public virtual void SetPenetrationTime();       // Configures piercing count / duration
        public virtual void HitZombie(Zombie zombie);   // High-damage nuclear piercing hit on zombies
        public virtual void HitLand();                  // Ground impact / detonation cleanup
    }

    // BoardAction helper spawning Particle Soup zones
    public class BoardAction
    {
        public RadiationEffect CreateRadiation(GameObject prefab, Vector3 position, int damage, PlantType fromType, float extraTime);
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Instant Nuclear Detonation & Crush Fail-Safe (`NuclearDoomCherry.AttributeEvent`, `Crashed`):**
   * `NuclearDoomCherry` (`425` Sun, `300` HP, `90s` CD) inherits directly from `Plant` as an instant-use explosive hybrid of `DoomCherry` (*Black Cherry*) and `CherryBomb`.
   * On its fuse animation event (`AttributeEvent()`), or prematurely if flattened by a Gargantuar/Zomboni (`Crashed(int, int, Zombie)`), it detonates for `3,600` base damage across a wide nuclear blast radius and spawns a persistent **Particle Soup** radiation zone via `BoardAction.CreateRadiation(radiationPrefab, ...)`.
2. **Particle Soup Radiation Field (`RadiationEffect`, `BoardAction.CreateRadiation`):**
   * Unlike transient explosions, both `NuclearDoomCherry` and `NuclearSquash` leave behind a `RadiationEffect` managed asynchronously via `RunAsync(CancellationToken)` and ticked in `Step(float dt)`, with active zones indexed per board in `RadiationEffect.active`.
   * **`AdvBuff 30` (*Lingering Fallout*)** extends the Particle Soup initial duration from `7s` → `10s` (adding `extraTime` when `CreateRadiation` initializes or extends the zone), dramatically increasing sustained area denial and DoT output.
3. **Big Crunch Squash Sub-Species (`NuclearSquash`):**
   * Unlocked by **`AdvBuff 31` (*Chain Reaction*)** and fused with `Squash` (`325` Sun — `100` Sun cheaper than `NuclearDoomCherry`, `300` HP, `90s` CD).
   * Inherits `Squash`'s proximity-leap targeting (`SquashUpdate`, `GetNearestZombie`, `MoveToZombie`), overrides `Range` for wider nuclear acquisition/impact coverage, and overrides `AttackZombie()` to trigger the `3,600`-damage nuclear crush explosion and deploy a **Particle Soup** (`RadiationEffect`) field upon landing.
4. **Cosmic Debris Chain Reaction (`AdvBuff 31`, `Bullet_nuclear`):**
   * Alongside unlocking `NuclearSquash`, **`AdvBuff 31` (*Chain Reaction*)** empowers explosive and doom projectiles across the board with a small chance upon hitting zombies to transform into **Cosmic Debris** (`BulletType.Bullet_nuclear`, `Bullet_nuclear : Bullet_pierce`) dealing `12×` damage, creating massive cross-synergy with cherry/doom projectile builds.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Big Bang Cherry / Big Crunch Squash Odyssey modifiers
bool hasLingeringFallout = Lawnf.TravelAdvanced((AdvBuff)30);
bool hasChainReaction    = Lawnf.TravelAdvanced((AdvBuff)31);

// Distinguish Big Bang Cherry vs Big Crunch Squash
if (plant.thePlantType == PlantType.NuclearDoomCherry)
{
    var cherry = plant.TryCast<NuclearDoomCherry>();
    // Hook AttributeEvent / Crashed to alter blast radius, damage, or radiationPrefab
}
else if (plant.thePlantType == PlantType.NuclearSquash)
{
    var squash = plant.TryCast<NuclearSquash>();
    // Hook AttackZombie / get_Range to modify nuclear slam behavior
}

// Inspect or extend an active Particle Soup zone on the current Board
if (RadiationEffect.active != null && RadiationEffect.active.TryGetValue(Board.Instance, out var radiation))
{
    radiation.Remaining += 5f; // Extend active Particle Soup duration by 5s
}
```

* **Key Harmony Hook Targets:** `NuclearDoomCherry.AttributeEvent`, `NuclearDoomCherry.Crashed`, `NuclearSquash.AttackZombie`, `BoardAction.CreateRadiation`, `RadiationEffect.Step`, `Bullet_nuclear.HitZombie`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
