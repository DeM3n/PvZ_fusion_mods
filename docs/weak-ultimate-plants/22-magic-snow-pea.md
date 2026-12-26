# Entity Anatomy: `MagicSnow` (SP Cryomancer Pea)

* **AdvBuff Pair Index:** `22` (`AdvBuff 44` / `45` — Non-Shop Odyssey Line)
* **PlantType IDs:** `MagicSnowPea2` (`5001`, *SP Cryomancer Pea*) | Regular / Base Variant (shared class): `MagicSnowPea` (`1443`, *Cryomancer Pea*)
* **Base Stats (`PlantData_Default`, Game v4.1):**
  * `MagicSnowPea2` *(SP Cryomancer Pea)*: `300` HP | `40` dmg (`1.5s` attack interval) | `275` Sun | `50s` CD
  * `MagicSnowPea` *(Cryomancer Pea, regular tier)*: `300` HP | `40` dmg (`1.5s` attack interval) | `275` Sun | `7.5s` CD
* **Travel Mode Modifiers (`AdvBuff`, Game v4.1):**
  * **`AdvBuff 44` (*Hat Trick*):** *SP Cryomancer Pea* — Every time `Cryomancer Pea`'s projectile ricochets, its damage increases by **`+10%`**. At **Level 2**, ricochet amount **`×3`**.
  * **`AdvBuff 45` (*Spellbound*):** *SP Cryomancer Pea* — `Cryomancer Pea`'s projectiles prioritize targeting **bosses with the highest HP** when ricocheting. At **Level 2**, zombies hit by ricocheting projectiles take **`+10%` extra damage**.
  * **Paired Ascension Modifier (`AdvBuff 12016` — *Ascend: Decryption*, `pairPlantType = MagicSnowPea2`):** Spawning zombies are cursed with `3` stacks of Decryption Magic; each wave, the highest-HP zombie gains `100` stacks (`+100%` damage taken per stack, spreading to nearby zombies upon death).
* **Evolution / Acquisition Notes (`MixData.BaseOfUltimatePlants`):**
  * `MagicSnowPea2` (`5001`) has **no** multi-seed entry in `MixData.BaseOfUltimatePlants` and is **not** part of the `TravelDictionary.SpPlants` catalyst table (`AdvBuff 7000..7004`). It is an Odyssey SP-tier variant of `MagicSnowPea` (`1443`) sharing the same `Il2Cpp.MagicSnow` component, differentiated by `thePlantType` (`5001` vs `1443`) and `50s` vs `7.5s` seed cooldown.
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `MagicSnow`
* **Sub-Species / Related Classes:** No separate plant subclass (`MagicSnowPea` `1443` and `MagicSnowPea2` `5001` both instantiate `MagicSnow`). No dedicated `Bullet_magicSnow*` class exists in `Assembly-CSharp.dll`; projectiles are dispatched via `GetBulletType()` / `Shoot1()` using core `Bullet` / `Bullet_magicTrack` (`BulletType.Bullet_magicTrack = 20`) ricochet & tracking infrastructure.

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Shared Weak-Ultimate / SP Shooter class used by both:
    //   - PlantType.MagicSnowPea  (1443, Cryomancer Pea)
    //   - PlantType.MagicSnowPea2 (5001, SP Cryomancer Pea)
    public class MagicSnow : Shooter
    {
        public GameObject weakSign { get; set; }     // Prefab visual indicator for the non-empowered / base state
        public GameObject strongSign { get; set; }   // Prefab visual indicator for the SP / empowered state

        public virtual void Start();                 // Initializes plant state and toggles weakSign / strongSign visuals
        public virtual Bullet Shoot1();              // Primary attack fire hook spawning ricocheting Cryomancer projectiles (1.5s interval, 40 base dmg)
        public virtual BulletType GetBulletType();   // Resolves the BulletType prefab instantiated during Shoot1()
    }

    // Related homing/magic projectile class in Assembly-CSharp.dll (no dedicated Bullet_magicSnow* subclass exists)
    public class Bullet_magicTrack : Bullet
    {
        public virtual void HitZombie(Zombie zombie); // Applies projectile hit, ricochet damage scaling, and target retargeting
        public virtual void HitLand();                // Ground impact cleanup
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Dual-PlantType `MagicSnow` Architecture (`MagicSnowPea` `1443` vs `MagicSnowPea2` `5001`):**
   * Both regular *Cryomancer Pea* (`PlantType.MagicSnowPea = 1443`, `7.5s` CD) and *SP Cryomancer Pea* (`PlantType.MagicSnowPea2 = 5001`, `50s` CD) share identical base combat stats (`300` HP, `40` attack damage, `1.5s` fire interval, `275` Sun) and run on the single `Il2Cpp.MagicSnow : Shooter` class.
   * On instantiation, `Start()` configures the prefab's `weakSign` and `strongSign` visual markers to distinguish operating tier/empowerment state, while `GetBulletType()` and `Shoot1()` override `Shooter`'s firing pipeline to emit Cryomancer's ricocheting projectiles.
2. **Ricochet Damage Scaling & Triple-Bounce Escalation (`AdvBuff 44` — *Hat Trick*):**
   * `MagicSnow.Shoot1()` spawns projectiles that chain across multiple zombies via ricochet (`Bullet` hit-count / bounce tracking).
   * **`AdvBuff 44` (*Hat Trick*)** compounds projectile damage by **`+10%` per ricochet**, turning later bounces in dense waves into high-multiplier hits.
   * At **Level 2**, `Hat Trick` multiplies the **ricochet count by `×3`**, dramatically extending per-shot bounce chains and exponentially amplifying the cumulative `+10%`-per-bounce scaling.
3. **Boss-Priority Retargeting & Vulnerability Debuff (`AdvBuff 45` — *Spellbound*) + *Ascend: Decryption* (`AdvBuff 12016`):**
   * **`AdvBuff 45` (*Spellbound*)** alters ricochet target selection so bouncing projectiles **prioritize bosses with the highest HP**, converting crowd-ricochet chains into concentrated single-target boss DPS.
   * At **Level 2**, every zombie struck by a ricocheting projectile suffers a **`+10%` extra damage taken** vulnerability debuff, synergizing directly with high-bounce `Hat Trick` chains and board-wide DPS.
   * In Odyssey runs that also roll `AdvBuff 12016` (*Ascend: Decryption*, explicitly paired to `MagicSnowPea2` in `TravelMgr`), the highest-HP target per wave receives massive damage-amplification stacks (`100` stacks = `+100%` per stack, spreading on death), pairing naturally with *Spellbound*'s highest-HP boss prioritization.

---

## 3. Modding Snippets & Harmony Hook Targets

```csharp
// Check SP Cryomancer Pea Odyssey modifiers (verified against Game v4.1 runtime dump)
bool hasHatTrick   = Lawnf.TravelAdvanced((AdvBuff)44);    // +10% dmg per ricochet; Lv2: ricochet amount x3
bool hasSpellbound = Lawnf.TravelAdvanced((AdvBuff)45);    // Ricochets prioritize highest-HP boss; Lv2: +10% dmg taken
bool hasDecryption = Lawnf.TravelAdvanced((AdvBuff)12016); // Ascend: Decryption (paired to MagicSnowPea2)

// Distinguish regular Cryomancer Pea (1443) vs SP Cryomancer Pea (5001) sharing Il2Cpp.MagicSnow
if (plant.thePlantType == PlantType.MagicSnowPea || plant.thePlantType == PlantType.MagicSnowPea2)
{
    var cryo = plant.TryCast<MagicSnow>();
    if (cryo != null)
    {
        bool isSp = plant.thePlantType == PlantType.MagicSnowPea2;
        GameObject activeBadge = isSp ? cryo.strongSign : cryo.weakSign;
        // Hook MagicSnow.Shoot1 (Postfix) to inspect/modify spawned Bullet damage, maxHitCount, or hitCount
        // Hook MagicSnow.GetBulletType to swap projectile BulletType
    }
}
```

* **Key Harmony Hook Targets:** `MagicSnow.Shoot1`, `MagicSnow.GetBulletType`, `MagicSnow.Start`, `Bullet_magicTrack.HitZombie`, `Bullet.HitZombie`, `Bullet.TrackUpdate`.

---

Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)
