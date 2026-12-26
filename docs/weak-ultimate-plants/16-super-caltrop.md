# Entity Anatomy: `SuperCaltrop` (Cornveyor Weed)

* **AdvBuff Pair Index:** `16` (`AdvBuff 32` / `33` — Non-Shop Odyssey Line)
* **PlantType IDs:** `SuperCaltrop` (`970`, *Cornveyor Weed*) | Sub-Species: `SuperCaltropPot` (`978`, *Cornposter Pot*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `SuperCaltrop` *(Cornveyor Weed)*: `300` HP | `40` dmg (`1.5s` attack interval) | `350` Sun | `50s` CD
  * `SuperCaltropPot` *(Cornposter Pot)*: `300` HP | `300` dmg (`0s` attack interval — timer-driven `butterPrefab` spawns) | `375` Sun | `7.5s` CD
* **Travel Mode Modifiers (`AdvBuff`, Game v4.1):**
  * **`AdvBuff 32` (*Stickier Butter*):** Unlocks **Cornposter Pot** (`SuperCaltropPot`) sub-species. Triples (`×3`) the Butter stun duration applied by both `Cornveyor Weed` and `Cornposter Pot`.
  * **`AdvBuff 33` (*Slide Show*):** `Cornveyor Weed` makes zombies standing on it continuously slide to the right; `Cornposter Pot` increases the Butter proc chance granted to the plant placed above it from `50%` → `100%`.
* **Evolution Recipe (`BaseOfUltimatePlants`):**
  * `SuperCaltrop` (`970`): `Butterweed` (`Caltrop` + `Cornpult`) + `Squashweed` (`Caltrop` + `Squash`) *(Base seeds in `MixData.BaseOfUltimatePlants`: `2 × Caltrop (17)` + `Cornpult (28)` + `Squash (13)`).*
  * `SuperCaltropPot` (`978`): `SuperCaltrop` + `Pot` *(unlocked by `AdvBuff 32`; Base seeds: `2 × Caltrop (17)` + `Cornpult (28)` + `Squash (13)` + `Pot (27)`).*
* **Inheritance Chain:**
  * Primary ground hazard (`SuperCaltrop`): `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Caltrop` $\rightarrow$ `SuperCaltrop`
  * Sub-species carrier pot (`SuperCaltropPot`): `Plant` $\rightarrow$ `Pot` $\rightarrow$ `SuperCaltropPot` *(branches into the `Pot` carrier hierarchy rather than inheriting `Caltrop` / `SuperCaltrop`)*
* **Sub-Species Classes:** `SuperCaltropPot` *(Cornposter Pot)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Spikeweed ground-hazard attacker)
    public class Caltrop : Attacker
    {
        public float range { get; set; }
        public float NextAttackInterval { get; }
        public Il2CppReferenceArray<Collider2D> Cols { get; }

        public virtual void Tick(float dt);
        public virtual void ReadyToAttack();
        public void OnTriggerEnter2D(Collider2D collision);
        public virtual void KillCar();
        public virtual void Crashed(int level, int soundID, Zombie zombie);
        public virtual void AnimAttack();
        public virtual void OnAttack(Zombie zombie);
    }

    // Primary Weak-Ultimate tier (Cornveyor Weed — PlantType.SuperCaltrop [970])
    public class SuperCaltrop : Caltrop
    {
        public virtual void AnimAttack();                                                                                        // Deals 40 base spike damage per 1.5s cycle with knockback & periodic Butter stun (×3 duration with AdvBuff 32)
        public void OnTriggerStay2D(Collider2D collision);                                                                       // Per-physics-step zombie contact handler; drives continuous rightward sliding under AdvBuff 33 (Slide Show)
        public virtual void TakeDamage(int damage, IDamageMaker damageFrom, DamageType damageType, PlantType reportType, bool fix); // Caps/mitigates incoming heavy & Gargantuar smash damage
        public void OnTriggerEnter2D(Collider2D collision);                                                                      // Entry trigger detection for zombies and vehicles stepping onto the tile
        public virtual void Crashed(int level, int soundID, Zombie zombie);                                                      // Overrides Caltrop crush handling for vehicles / Gargantuars
    }

    // Sub-species carrier pot variant (Cornposter Pot — PlantType.SuperCaltropPot [978]; unlocked by AdvBuff 32)
    public class SuperCaltropPot : Pot
    {
        public GameObject butterPrefab { get; set; }             // Prefab for leaping butter-squash / butter projectile (300 base damage)
        public float timer { get; set; }                         // Cooldown accumulator ticked inside Tick(float dt)

        public virtual void Tick(float dt);                      // Advances timer to spawn butterPrefab and maintains carrier Butter-chance buff (50% → 100% with AdvBuff 33)
        public virtual void DieEventMustExecute(DieReason reason); // Unconditional cleanup of carrier / buff state upon destruction or removal
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Ground-Spike Strikes, Knockback & Butter Stun (`Caltrop` → `SuperCaltrop.AnimAttack`, `AdvBuff 32`):**
   * Inherits `Caltrop : Attacker` ground-tile targeting (`range`, `NextAttackInterval`, `Cols`, `Tick`, `ReadyToAttack`), striking zombies passing over its tile every `1.5s` for `40` base damage via `SuperCaltrop.AnimAttack()`.
   * Each strike applies knockback and periodically inflicts a **Butter stun** (every 3 hits), combining `Butterweed` crowd control with `Squashweed` disruption.
   * **`AdvBuff 32` (*Stickier Butter*)** multiplies the Butter stun duration applied by both `Cornveyor Weed` and `Cornposter Pot` by **`×3`**.
2. **Continuous Conveyor Pushback (`OnTriggerEnter2D`, `OnTriggerStay2D`, `AdvBuff 33`):**
   * Overrides `OnTriggerEnter2D(Collider2D)` for initial contact detection and adds `OnTriggerStay2D(Collider2D)` to continuously act on zombies occupying the tile.
   * **`AdvBuff 33` (*Slide Show*)** turns `Cornveyor Weed` into a true conveyor lane stall: any zombie standing on it **continuously slides to the right** inside `OnTriggerStay2D`, preventing slow or stalled waves from ever advancing past the tile.
3. **Crush Mitigation & Ground Immunity (`TakeDamage`, `Crashed`):**
   * Because it sits on the `Caltrop` ground layer, standard zombies walk over `SuperCaltrop` without biting it.
   * Overrides both `Caltrop.Crashed(int, int, Zombie)` and `TakeDamage(...)` to cap/mitigate vehicle crushes and Gargantuar smashes rather than allowing instant single-hit destruction, making it a resilient frontline stall anchor.
4. **Cornposter Pot Sub-Species (`SuperCaltropPot : Pot`, `AdvBuff 32` & `33`):**
   * Unlocked by **`AdvBuff 32` (*Stickier Butter*)** and fused from `SuperCaltrop` + `Pot` (`375` Sun, `300` HP, `7.5s` CD, `300` attack damage).
   * **Distinct Carrier Hierarchy:** `SuperCaltropPot` inherits **`Il2Cpp.Pot`** (not `Caltrop` / `SuperCaltrop`), functioning as a roof-compatible carrier pot that hosts another plant above it rather than a ground spikeweed.
   * **Seated-Plant Butter Amplification & Leaping Butter-Squashes (`Tick`, `timer`, `butterPrefab`, `DieEventMustExecute`):**
     * Grants the plant placed on top of it a **`50%` Butter proc chance** by default — elevated to **`100%`** by **`AdvBuff 33` (*Slide Show*)**, enabling guaranteed butter/synergy triggers on late-game pult/catapult carriers.
     * `Tick(float dt)` advances `timer` to periodically spawn `butterPrefab` (leaping butter-squash projectiles dealing `300` base damage and stunning zombies, also gaining **`×3`** Butter stun duration from **`AdvBuff 32`**).
     * `DieEventMustExecute(DieReason)` ensures unconditional cleanup of carrier state when the pot is destroyed, shoveled, or replaced.

---

## 3. Modding Snippets & Hook Targets

```csharp
// Check Cornveyor Weed / Cornposter Pot Odyssey modifiers (verified against Game v4.1 runtime dump)
bool hasStickierButter = Lawnf.TravelAdvanced((AdvBuff)32); // Unlocks SuperCaltropPot + 3x Butter stun duration
bool hasSlideShow      = Lawnf.TravelAdvanced((AdvBuff)33); // Continuous right slide (Weed) / 50% -> 100% Butter chance (Pot)

// Distinguish Cornveyor Weed (Caltrop hierarchy) vs Cornposter Pot (Pot hierarchy)
if (plant.thePlantType == PlantType.SuperCaltrop)
{
    var weed = plant.TryCast<SuperCaltrop>();
    if (weed != null)
    {
        float attackRange = weed.range;
        // Hook SuperCaltrop.AnimAttack / OnTriggerStay2D / TakeDamage / Crashed
    }
}
else if (plant.thePlantType == PlantType.SuperCaltropPot)
{
    // Note: SuperCaltropPot inherits Il2Cpp.Pot, NOT SuperCaltrop / Caltrop
    var pot = plant.TryCast<SuperCaltropPot>();
    if (pot != null)
    {
        float spawnTimer = pot.timer;
        GameObject prefab = pot.butterPrefab;
        // Hook SuperCaltropPot.Tick / DieEventMustExecute
    }
}
```

* **Key Harmony Hook Targets:** `SuperCaltrop.AnimAttack`, `SuperCaltrop.OnTriggerStay2D`, `SuperCaltrop.OnTriggerEnter2D`, `SuperCaltrop.TakeDamage`, `SuperCaltrop.Crashed`, `SuperCaltropPot.Tick`, `SuperCaltropPot.DieEventMustExecute`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
