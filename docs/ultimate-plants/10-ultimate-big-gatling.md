# Entity Anatomy: `UltimateBigGatling` (Apeacalypse Minigun)

* **Plant Index (`TravelUnlocks`):** `10`
* **Plant Type (`PlantType`):** `UltimateBigGatling` (`927`) | Base `BigGatling` (`1161`) | Sub-Species `UltimateBigSniper` (`946`)
* **In-Game Identifier:** Apeacalypse Minigun *(Gatling Black Rock Turret / Titan Apeacalypse Turret / `究极机枪炮台` / `究极熔岩机枪炮台`)*
* **Travel Mode Modifiers:** Weak `UltiBuff` = `20` (*Stopping Force* / `阻冲之`) | Strong `UltiBuff` = `21` (*Berserker* / `狂战士`)
* **Evolution Recipe:** `BigGatling` (Gatling Pea Turret / `机枪豌豆炮台`, a 2-tile Titan fusion built from 2× Repeater + Threepeater + Jicamagicker / `融合洋芋`) + **Unstable Obsidian** (`黑曜石辣椒` / `黑曜石辣椒菇`, fused from Ice-shroom + Jalapeno)
* **Inheritance Chain:** `Plant` $\rightarrow$ `Attacker` $\rightarrow$ `Shooter` $\rightarrow$ `BigGatling` $\rightarrow$ `UltimateBigGatling`
* **Sub-Species & Related Classes:** `UltimateBigSniper` (Titan Apeacalypse Railgun / `究极激光炮台`, fused from the sniper branch) shares Modifiers `20` and `21` via `MixData.BaseOfUltimatePlants` while inheriting directly from `Shooter`; `BigGatlingRaised` (`StateMachineBehaviour`) triggers turret barrel raise completion; `Ulti_bigGatling` is a minimal auxiliary `Shooter` stub. *(Note: `UltimateSniperGatling` (`309`), `UltimateMinigun` (`301`), `UltimateDoomGatling`, and `UltimateHelmetGatling` (Index `25`) are separate plant classes and not sub-species of `UltimateBigGatling`.)*

---

## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)

```csharp
namespace Il2Cpp
{
    // Immediate base tier (Gatling Pea Turret / 机枪豌豆炮台)
    public class BigGatling : Shooter
    {
        public float attackSpeed { get; set; }
        public float multiplier { get; set; }
        public int shootCount { get; set; }

        public virtual void PlantShootUpdate();
        public virtual void Update();
        public virtual void ModifyAttackSpeed();
        public void Raised();
        public virtual Bullet Shoot1();
    }

    // Ultimate tier (Apeacalypse Minigun / 究极机枪炮台)
    public class UltimateBigGatling : BigGatling
    {
        public ParticleSystem shootFire { get; set; }
        public ParticleSystem shootFire2 { get; set; }
        public Color startColor1 { get; set; }
        public Color startColor2 { get; set; }
        public Color endColor1 { get; set; }
        public Color endColor2 { get; set; }
        public CancellationTokenSource CancellationTokenSource { get; set; }

        public virtual void Awake();
        public virtual void Start();
        public virtual void DieEventMustExecute(DieReason reason);
        public void OnPlantInjued(Object obj);            // Board-wide plant HP-delta listener (note DLL typo "Injued")
        public void StartBigShoot();                      // Initiates cold-flame overdrive barrage at full energy
        public void MoreShoot(CancellationTokenSource token);
        public void OnBigShoot();                         // Overdrive tick handler (flames, lane waves & rapid fire)
        public void CheckCollidersInSector();             // Forward ±15° cone AoE hit detection during overdrive
        public void EndBigShoot();                        // Exits overdrive, resets energy (or refunds 50k w/ UltiBuff.21)
        public void GetEnergy(int value);                 // Accumulates energy toward overdrive threshold (150,000 cap)
        public virtual void ModifyAttackSpeed();          // Adjusts firing cadence from accumulated energy / state
        public void ShootInterval();
        public virtual void PlantShootUpdate();
        public virtual Bullet Shoot1();
        public void Shoot();
        public virtual void OnAfterInitText();            // Updates live energy / status text readout
        public void _Awake_b__7_0();
        public string _OnAfterInitText_b__22_0();
    }

    // Animator state helper invoking BigGatling.Raised() on exit
    public class BigGatlingRaised : StateMachineBehaviour
    {
        public virtual void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex);
    }

    // Lightweight auxiliary shooter stub
    public class Ulti_bigGatling : Shooter
    {
        public virtual Bullet Shoot1();
    }

    // Sub-species laser turret (Titan Apeacalypse Railgun / 究极激光炮台) — shares Modifiers 20 & 21
    public class UltimateBigSniper : Shooter
    {
        public float ExtraLaserAngleOffset { get; set; }  // ±15° split-beam angle offset when refracting via Plantern
        public float LaserRangeMultiplier { get; set; }
        public Transform headPos { get; set; }
        public GameObject laserPrefab { get; set; }
        public Transform laserStart { get; set; }
        public SortingGroup lasershoot2 { get; set; }
        public GameObject laser2 { get; set; }
        public List<LineRenderer> allLasers { get; set; }
        public float angle { get; set; }
        public float maxAngle { get; set; }
        public int BerzerkerThreshold { get; }            // Low-HP threshold (500 HP) for Berserker defense/damage boost
        public int BerzerkerImmuneThreshold { get; }      // Damage immunity threshold (< 1,000 dmg) when Berserker active

        public virtual void OnUpdate();
        public virtual void OnCreate(int theColumn, int theRow);
        public virtual void OnMove(int originalColumn, int originalRow, int newColumn, int newRow);
        public virtual void OnFixedUpdate();
        public virtual void PlantShootUpdate();
        public int GetAttackDamage();
        public float CalculateBaseDamage();
        public float ApplyLowHealthBonus(float dmg);
        public float ApplyUltimateBuffs(float dmg);
        public void ConsumeHealthIfHigh();
        public virtual int GetDamage(int damage);
        public virtual Bullet Shoot1();
        public void DrawLines();
        public void DrawLine(Vector2 start, Vector2 end, bool isExtra, GameObject prefab);
        public void FadeLine();
        public void KillLine(bool quick);
        public virtual void DieEventMustExecute(DieReason reason);
        public void RestShoots();
        public void AnimShoot2Start();
        public void AnimShoot2ing();
        public void HitZombies(Vector2 startPositon, float angle, PlantType hitType);
        public void LookAtTargetPlant();
        public float CalculateAngle(Vector2 targetPosition);
        public float ClampAngle(float angle, float maxAngle);
        public bool CanHitZombie(Zombie zombie);
        public virtual GameObject SearchZombie();
        public virtual bool Instead(int theDamage);
        public virtual bool OnClicked(Mouse mouse);
        public virtual void SetTargetByMouse(Mouse mouse);
        public void ValidateTargetPlant();
        public void __n__0(int originalColumn, int originalRow, int newColumn, int newRow);
    }
}
```

---

## 2. Core Mechanics Breakdown

1. **Titan Turret Ramp-Up & Barrel Deployment (`BigGatling`, `BigGatlingRaised`, `ModifyAttackSpeed`, `ShootInterval`):**
   * Inherits the 2-tile Titan turret framework from `BigGatling` (Gatling Pea Turret), which tracks fired volleys in `shootCount` to progressively scale `attackSpeed` and `multiplier` across sustained firing (`ModifyAttackSpeed()`, `PlantShootUpdate()`, `Update()`). When the deployment animation finishes, `BigGatlingRaised.OnStateExit(...)` invokes `BigGatling.Raised()` to unlock full turret firing.
   * `UltimateBigGatling` carries 8,000 base HP, triggers simultaneous Ice-shroom and Jalapeno blasts upon creation, and overrides `ModifyAttackSpeed()`, `PlantShootUpdate()`, and `Shoot1()` (paired with `Shoot()` and `ShootInterval()`) to fire piercing, knockback-enabled obsidian peas whose cadence accelerates as accumulated energy passes milestones (e.g., 50,000 and 100,000 energy).
2. **Board-Wide HP-Delta Energy System (`OnPlantInjued`, `GetEnergy`, `Awake`, `OnAfterInitText`):**
   * Reflecting the v3.6+ rework of Apeacalypse Minigun, `UltimateBigGatling` registers an event listener during `Awake()` (via `_Awake_b__7_0()`, cleaned up in `DieEventMustExecute(DieReason)`) so `OnPlantInjued(Object obj)` monitors health changes across friendly plants on the board—converting both self-bleed HP drain (which stops dropping HP below 500 while continuing to generate energy per shot) and board-wide plant healing/HP deltas into charge via `GetEnergy(int value)` up to a **150,000** cap.
   * `OnAfterInitText()` and `_OnAfterInitText_b__22_0()` drive the dynamic in-world text display showing accumulated energy.
3. **Cold-Flame Overdrive Barrage & Sector AoE (`StartBigShoot`, `MoreShoot`, `OnBigShoot`, `CheckCollidersInSector`, `EndBigShoot`):**
   * Reaching the 150,000 energy cap triggers `StartBigShoot()`, launching a cancellable async overdrive sequence managed by `CancellationTokenSource` (`MoreShoot(CancellationTokenSource)`), which is safely cancelled if the turret dies (`DieEventMustExecute`).
   * During overdrive (`OnBigShoot()`), the twin muzzle particle systems (`shootFire`, `shootFire2`) transition across `startColor1`/`endColor1` and `startColor2`/`endColor2` to unleash a sustained ~8-second **cold-flame breath** evaluated by `CheckCollidersInSector()` across a forward $\pm 15^\circ$ cone (dealing 36× base attack every 0.3s), periodically releasing lane-wide **Black Pepper Soul** waves (Jalapeno fire + Ice-shroom freeze + 1,000 HP lane heal) while weaving rapid-fire obsidian bullets until `EndBigShoot()` concludes the barrage.
4. **Travel Mode Modifiers (`UltiBuff.20` & `UltiBuff.21`):**
   * **Weak Modifier (`UltiBuff.20` — *Stopping Force* / `阻冲之`):** Triples (`×3`) `UltimateBigGatling`'s obsidian bullet damage, knockback strength, and cold-flame overdrive damage (and likewise grants `×3` laser damage to `UltimateBigSniper`).
   * **Strong Modifier (`UltiBuff.21` — *Berserker* / `狂战士`):** Immediately **refunds 50,000 energy** whenever `UltimateBigGatling` finishes its overdrive barrage, and at upgraded potency adds **20% true damage** (ignoring damage reduction) to its cold-flame attacks. On `UltimateBigSniper`, grants scaling low-HP defense, full immunity to damage instances `< 1,000` at `≤ 500` HP (`BerzerkerThreshold` / `BerzerkerImmuneThreshold`), and `×2` damage when upgraded.
5. **Sub-Species Railgun Variant (`UltimateBigSniper` — Titan Apeacalypse Railgun):**
   * Fusing into the sniper branch produces **Titan Apeacalypse Railgun** (`究极激光炮台`), which inherits directly from `Shooter` rather than `UltimateBigGatling` yet shares Modifiers `20` and `21` via `MixData.BaseOfUltimatePlants`.
   * Preserves the classic self-bleed / low-HP Berserker scaling loop (`ConsumeHealthIfHigh()`, `ApplyLowHealthBonus(float)`, `ApplyUltimateBuffs(float)`) with infinite-pierce anti-air pulse lasers (`DrawLines()`, `HitZombies(...)`), and supports manual click-targeting (`OnClicked`, `SetTargetByMouse`, `LookAtTargetPlant`, `ValidateTargetPlant`) onto Ultimate Plantern or Cash Threepeater Plantern to refract into three $\pm 15^\circ$ beams (`ExtraLaserAngleOffset`) with chill and AoE blast effects.
6. **Harmony Modding Hook Tips:**
   * **Energy & Overdrive Loop:** Prefix/Postfix `UltimateBigGatling.GetEnergy(int value)` to scale charge speed or alter cap behavior, and hook `UltimateBigGatling.OnPlantInjued(Object obj)` (note the exact method spelling `Injued`) to filter or amplify board-wide injury/heal triggers.
   * **Overdrive Balance & Sector AoE:** Patch `StartBigShoot()`, `CheckCollidersInSector()`, or `EndBigShoot()` to customize overdrive thresholds, cone damage/radius, or the `UltiBuff.21` 50,000-energy refund.
   * **Fire Rate & Sub-Species Parity:** Hook `UltimateBigGatling.ModifyAttackSpeed()` / `Shoot1()` for obsidian turret cadence changes. Because `UltimateBigSniper` inherits from `Shooter` rather than `UltimateBigGatling`, mods targeting the full archetype should separately patch `UltimateBigSniper.ApplyUltimateBuffs(float)` / `ApplyLowHealthBonus(float)` / `ConsumeHealthIfHigh()`.

---

Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)
