#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using Il2Cpp;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace InvestmentAffinityExpanded
{
    /// <summary>
    /// Native IL2CPP subclass of BaseSynergyData registered via ClassInjector.
    /// Avoids patching empty/ICF-folded BaseSynergyData/BaseBuffData virtual stubs in GameAssembly.dll.
    /// </summary>
    public class OverchargersSynergyData : BaseSynergyData
    {
        public OverchargersSynergyData(IntPtr ptr) : base(ptr) { }

        public OverchargersSynergyData() : base(ClassInjector.DerivedConstructorPointer<OverchargersSynergyData>())
        {
            ClassInjector.DerivedConstructorBody(this);
        }

        public override SynergyType GetSynergyType() => AffinityTable.OverchargersType;

        public override Il2CppSystem.Collections.Generic.List<SynergyLevelData> GetAllData()
            => OverchargersAffinity.GetLevelsList();

        public override SynergyLevelData? GetData()
            => OverchargersAffinity.GetActiveLevelData();

        public override int GetMaxCount()
            => AffinityTable.OverchargersPlantIds.Length;

        public override void OnBoardStart(Board board)
            => OverchargersAffinity.ResetRuntimeState();

        public override void OnBoardEnd(Board board)
            => OverchargersAffinity.ResetRuntimeState();
    }

    /// <summary>
    /// Implements Custom Affinity #19 (Overchargers):
    ///   - Tiers (2 / 3 / 5): 35% / 65% / 100% chance to trigger a 2nd consecutive Ability cast
    ///     AND +30% / +60% / +100% Ability Damage Bonus.
    ///   - Roster: UltimateCactus (933), UltimateCattail (958), UltimateIceDoom (981),
    ///     UltimateHelmetGatling (985), UltimatePortalSniper (986).
    ///   - FPS-stable sequential execution with strict per-instance echo guards.
    /// </summary>
    internal static class OverchargersAffinity
    {
        private enum DelayedKind
        {
            CactusStartShooting,
            CactusStopShooting,
            CattailSecondLaser,
            IceDoomPortal,
            IceDoomExplode,
            PortalSniperStrike
        }

        private sealed class DelayedAction
        {
            public float ExecuteAt;
            public DelayedKind Kind;
            public Plant? Plant;
            public IntPtr PlantPtr;
            public int Col;
            public int Row;
            public Zombie? Zombie;
            public int Damage;
            public DamageType DamageType;
            public float Duration;
            public uint EchoToken;
        }

        private static OverchargersSynergyData? _synergyDataInstance;
        private static IntPtr _synergyDataPtr = IntPtr.Zero;
        private static bool _il2cppTypeRegistered;
        private static Il2CppSystem.Collections.Generic.List<SynergyLevelData>? _cachedLevels;

        private static readonly HashSet<IntPtr> _pendingEcho = new();
        private static readonly HashSet<IntPtr> _inEchoCast = new();
        private static readonly Dictionary<IntPtr, float> _echoExpireAt = new();
        private static readonly Dictionary<IntPtr, float> _cactusBurstStart = new();
        private static readonly Dictionary<IntPtr, uint> _cactusEchoToken = new();
        private static readonly Dictionary<IntPtr, (int Count, float ExpireAt)> _portalSniperArmedCombos = new();
        private static uint _nextEchoToken;
        private static readonly List<DelayedAction> _delayedQueue = new();

        private static int _cattailLaserDepth;
        private static int _iceDoomAbilityDepth;
        private static int _portalSniperComboDepth;
        private static bool _portalSniperComboEchoRolled;
        private static int _portalSniperComboEchoScheduled;
        private static PropertyInfo? _zombieColProp;
        private static bool _zombieColPropResolved;

        internal static IntPtr SynergyDataPtr => _synergyDataPtr;

        internal static void ResetRuntimeState()
        {
            _pendingEcho.Clear();
            _inEchoCast.Clear();
            _echoExpireAt.Clear();
            _cactusBurstStart.Clear();
            _cactusEchoToken.Clear();
            _portalSniperArmedCombos.Clear();
            _delayedQueue.Clear();
            _cattailLaserDepth = 0;
            _iceDoomAbilityDepth = 0;
            _portalSniperComboDepth = 0;
            _portalSniperComboEchoRolled = false;
            _portalSniperComboEchoScheduled = 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void EnsureSynergyDataRegistered()
        {
            if (!InvestmentAffinityExpandedMod.EnableOverchargers)
                return;

            var dict = TravelMgr.SynergysData;
            if (dict == null)
                return;

            if (!_il2cppTypeRegistered)
            {
                if (!ClassInjector.IsTypeRegisteredInIl2Cpp<OverchargersSynergyData>())
                {
                    ClassInjector.RegisterTypeInIl2Cpp<OverchargersSynergyData>();
                }
                _il2cppTypeRegistered = true;
            }

            var st = AffinityTable.OverchargersType;
            if (_synergyDataInstance == null || _synergyDataPtr == IntPtr.Zero)
            {
                _synergyDataInstance = new OverchargersSynergyData();
                _synergyDataPtr = _synergyDataInstance.Pointer;
            }

            if (!dict.ContainsKey(st) || dict[st] == null || dict[st].Pointer != _synergyDataPtr)
            {
                dict[st] = _synergyDataInstance;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static Il2CppSystem.Collections.Generic.List<SynergyLevelData> GetLevelsList()
        {
            if (_cachedLevels != null && _cachedLevels.Count == 3)
                return _cachedLevels;

            var list = new Il2CppSystem.Collections.Generic.List<SynergyLevelData>();
            list.Add(MakeLevel(2, 0.35f, 0.30f,
                "Plants of this affinity gain a 35% chance to chain a 2nd consecutive Ability cast and +30% Ability DMG."));
            list.Add(MakeLevel(3, 0.65f, 0.60f,
                "65% Double Cast Chance, +60% Ability DMG"));
            list.Add(MakeLevel(5, 1.00f, 1.00f,
                "100% Double Cast Chance, +100% Ability DMG"));

            _cachedLevels = list;
            return list;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static SynergyLevelData MakeLevel(int activeCount, float value, float value2, string description)
        {
            var lv = new SynergyLevelData();
            lv.ActiveCount = activeCount;
            lv.Value = value;
            lv.Value2 = value2;
            lv.Description = description;
            return lv;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static SynergyLevelData? GetActiveLevelData()
        {
            int count = GetActivePlantCount();
            var list = GetLevelsList();
            SynergyLevelData? active = null;
            for (int i = 0; i < list.Count; i++)
            {
                var lv = list[i];
                if (lv != null && count >= lv.ActiveCount)
                    active = lv;
            }
            return active;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static int GetActivePlantCount()
        {
            if (!InvestmentAffinityExpandedMod.Enabled || !InvestmentAffinityExpandedMod.EnableOverchargers)
                return 0;

            var mgr = SynergyManager.Instance;
            if (!InvestmentAffinityExpandedMod.IsValid(mgr))
                return 0;

            try
            {
                return mgr!.GetSynergyPlantCount(AffinityTable.OverchargersType);
            }
            catch
            {
                return 0;
            }
        }

        internal static bool TryGetActiveBonuses(out float doubleCastChance, out float abilityDmgBonus)
        {
            doubleCastChance = 0f;
            abilityDmgBonus = 0f;

            int count = GetActivePlantCount();
            if (count < 2)
                return false;

            if (count >= 5)
            {
                doubleCastChance = 1.00f;
                abilityDmgBonus = 1.00f;
            }
            else if (count >= 3)
            {
                doubleCastChance = 0.65f;
                abilityDmgBonus = 0.60f;
            }
            else
            {
                doubleCastChance = 0.35f;
                abilityDmgBonus = 0.30f;
            }
            return true;
        }

        private static bool RollDoubleCast(float chance)
        {
            if (chance <= 0f) return false;
            if (chance >= 1f) return true;
            return UnityEngine.Random.value <= chance;
        }

        private static void LogProc(string plantName, string detail)
        {
            if (!InvestmentAffinityExpandedMod.LogOverchargersProcs)
                return;

            int count = GetActivePlantCount();
            TryGetActiveBonuses(out float chance, out float dmgBonus);
            int chancePct = (int)Math.Round(chance * 100f);
            int dmgPct = (int)Math.Round(dmgBonus * 100f);
            InvestmentAffinityExpandedMod.LogInfo(
                $"[Overchargers] {plantName} ({count}/5 | {chancePct}% DC, +{dmgPct}% Ability DMG) -> {detail}");
        }

        private static bool IsInEcho(IntPtr ptr)
        {
            if (!_inEchoCast.Contains(ptr))
                return false;

            if (_echoExpireAt.TryGetValue(ptr, out float exp) && Time.time > exp)
            {
                _inEchoCast.Remove(ptr);
                _echoExpireAt.Remove(ptr);
                return false;
            }
            return true;
        }

        private static void MarkInEcho(IntPtr ptr, float timeoutSec)
        {
            _inEchoCast.Add(ptr);
            _echoExpireAt[ptr] = Time.time + timeoutSec;
        }

        private static void ClearInEcho(IntPtr ptr)
        {
            _inEchoCast.Remove(ptr);
            _echoExpireAt.Remove(ptr);
        }

        // =========================================================================
        // 1. UltimateCactus (933): StopShooting -> StartShooting + Shoot2 DMG boost
        // =========================================================================

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnCactusStartShooting(UltimateCactus cactus)
        {
            if (!InvestmentAffinityExpandedMod.IsValid(cactus) || cactus.thePlantType != PlantType.UltimateCactus)
                return;

            IntPtr ptr = cactus.Pointer;
            if (IsInEcho(ptr))
                return;

            _cactusBurstStart[ptr] = Time.time;

            if (TryGetActiveBonuses(out float chance, out _) && RollDoubleCast(chance))
            {
                _pendingEcho.Add(ptr);
                LogProc("UltimateCactus", "Double Cast rolled (2nd Super Skill burst queued on burst end)");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnCactusStopShooting(UltimateCactus cactus)
        {
            if (!InvestmentAffinityExpandedMod.IsValid(cactus) || cactus.thePlantType != PlantType.UltimateCactus)
                return;

            IntPtr ptr = cactus.Pointer;
            if (IsInEcho(ptr))
            {
                _cactusEchoToken.Remove(ptr);
                ClearInEcho(ptr);
                return;
            }

            float measuredDuration = 1.8f;
            if (_cactusBurstStart.TryGetValue(ptr, out float startTime))
            {
                _cactusBurstStart.Remove(ptr);
                float elapsed = Time.time - startTime;
                if (elapsed >= 0.3f && elapsed <= 4.0f)
                    measuredDuration = Math.Clamp(elapsed, 1.0f, 3.0f);
            }

            if (!_pendingEcho.Remove(ptr))
                return;

            if (cactus.dying || cactus.waitingDestory)
                return;

            _delayedQueue.Add(new DelayedAction
            {
                ExecuteAt = Time.time + 0.12f,
                Kind = DelayedKind.CactusStartShooting,
                Plant = cactus,
                PlantPtr = ptr,
                Duration = measuredDuration
            });
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnCactusShoot2Postfix(UltimateCactus cactus, Bullet? bullet)
        {
            if (!InvestmentAffinityExpandedMod.IsValid(cactus) || !InvestmentAffinityExpandedMod.IsValid(bullet))
                return;

            if (cactus.thePlantType != PlantType.UltimateCactus)
                return;

            if (TryGetActiveBonuses(out _, out float dmgBonus) && dmgBonus > 0f)
            {
                int cur = bullet!.Damage;
                if (cur > 0)
                    bullet.Damage = Math.Max(cur, (int)Math.Round(cur * (1f + dmgBonus)));
            }
        }

        // =========================================================================
        // 2. UltimateCattail (958): AnimLaserOver -> 2nd Heatbeam + AttributeEvent DMG
        // =========================================================================

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnCattailLaserUp(UltimateCattail cattail)
        {
            if (!InvestmentAffinityExpandedMod.IsValid(cattail) || cattail.thePlantType != PlantType.UltimateCattail)
                return;

            IntPtr ptr = cattail.Pointer;
            if (IsInEcho(ptr))
                return;

            if (TryGetActiveBonuses(out float chance, out _) && RollDoubleCast(chance))
            {
                _pendingEcho.Add(ptr);
                LogProc("UltimateCattail", "Double Cast rolled (2nd Heatbeam queued on beam end)");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnCattailLaserOver(UltimateCattail cattail)
        {
            if (!InvestmentAffinityExpandedMod.IsValid(cattail) || cattail.thePlantType != PlantType.UltimateCattail)
                return;

            IntPtr ptr = cattail.Pointer;
            if (IsInEcho(ptr))
            {
                ClearInEcho(ptr);
                return;
            }

            if (!_pendingEcho.Remove(ptr))
                return;

            if (cattail.dying || cattail.waitingDestory)
                return;

            _delayedQueue.Add(new DelayedAction
            {
                ExecuteAt = Time.time + 0.15f,
                Kind = DelayedKind.CattailSecondLaser,
                Plant = cattail,
                PlantPtr = ptr
            });
        }

        internal static void EnterCattailAttributeEvent() => _cattailLaserDepth++;
        internal static void ExitCattailAttributeEvent()
        {
            if (_cattailLaserDepth > 0) _cattailLaserDepth--;
        }

        // =========================================================================
        // 3. UltimateIceDoom (981): AnimPortal / Explode sequential wave + DMG boost
        // =========================================================================

        internal static void EnterIceDoomAbility() => _iceDoomAbilityDepth++;
        internal static void ExitIceDoomAbility()
        {
            if (_iceDoomAbilityDepth > 0) _iceDoomAbilityDepth--;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnIceDoomAnimPortalPostfix(UltimateIceDoom iceDoom)
        {
            if (!InvestmentAffinityExpandedMod.IsValid(iceDoom) || iceDoom.thePlantType != PlantType.UltimateIceDoom)
                return;

            IntPtr ptr = iceDoom.Pointer;
            if (IsInEcho(ptr))
                return;

            if (TryGetActiveBonuses(out float chance, out _) && RollDoubleCast(chance))
            {
                LogProc("UltimateIceDoom", "Double Cast triggered -> 2nd AnimPortal wave in 0.35s");
                _delayedQueue.Add(new DelayedAction
                {
                    ExecuteAt = Time.time + 0.35f,
                    Kind = DelayedKind.IceDoomPortal,
                    Plant = iceDoom,
                    PlantPtr = ptr
                });
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnIceDoomExplodePostfix(UltimateIceDoom iceDoom, int col, int row)
        {
            if (!InvestmentAffinityExpandedMod.IsValid(iceDoom) || iceDoom.thePlantType != PlantType.UltimateIceDoom)
                return;

            IntPtr ptr = iceDoom.Pointer;
            if (IsInEcho(ptr))
                return;

            if (TryGetActiveBonuses(out float chance, out _) && RollDoubleCast(chance))
            {
                LogProc("UltimateIceDoom", $"Double Cast triggered -> 2nd Explode wave at ({col},{row}) in 0.35s");
                _delayedQueue.Add(new DelayedAction
                {
                    ExecuteAt = Time.time + 0.35f,
                    Kind = DelayedKind.IceDoomExplode,
                    Plant = iceDoom,
                    PlantPtr = ptr,
                    Col = col,
                    Row = row
                });
            }
        }

        // =========================================================================
        // 4. UltimateHelmetGatling (985): FPS-stable timer*2 + storm bullet DMG
        // =========================================================================

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnHelmetGatlingSuperShootTimerPrefix(SuperSnowGatling gatling, ref float timer)
        {
            if (!InvestmentAffinityExpandedMod.IsValid(gatling) || gatling.thePlantType != PlantType.UltimateHelmetGatling)
                return;

            if (timer <= 0f)
                return;

            // Avoid compounding if already in overdrive
            if (gatling.timer > 0.1f)
                return;

            if (TryGetActiveBonuses(out float chance, out _) && RollDoubleCast(chance))
            {
                float oldTimer = timer;
                timer *= 2f;
                LogProc("UltimateHelmetGatling", $"Double Cast triggered -> Overdrive duration doubled ({oldTimer:0.0}s -> {timer:0.0}s)");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnHelmetGatlingStormBulletPrefix(SuperSnowGatling gatling, ref int dmg)
        {
            if (!InvestmentAffinityExpandedMod.IsValid(gatling) || gatling.thePlantType != PlantType.UltimateHelmetGatling)
                return;

            if (dmg <= 0)
                return;

            if (TryGetActiveBonuses(out _, out float dmgBonus) && dmgBonus > 0f)
            {
                dmg = Math.Max(dmg, (int)Math.Round(dmg * (1f + dmgBonus)));
            }
        }

        // =========================================================================
        // 5. UltimatePortalSniper (986): Headshot / 6-hit combo echo + DMG boost
        // =========================================================================
        // Runtime flow verified via PortalSniperProbe:
        //   OnPlantShoot increments attributeCount (0..7) on other slow SniperPea shots.
        //   On the 8th shot, attributeCount wraps 7 -> 0 and triggers the firing animation;
        //   ~0.233s later, PortalSniper.Shoot1() runs the up-to-6-hit AttackZombie loop.

        internal static void OnPortalSniperPlantShootPrefix(PortalSniper sniper, out int beforeAttrCount)
        {
            beforeAttrCount = -1;
            if (!InvestmentAffinityExpandedMod.IsValid(sniper) || sniper.thePlantType != PlantType.UltimatePortalSniper)
                return;

            beforeAttrCount = sniper.attributeCount;
        }

        internal static void OnPortalSniperPlantShootPostfix(PortalSniper sniper, int beforeAttrCount)
        {
            if (beforeAttrCount <= 0 || !InvestmentAffinityExpandedMod.IsValid(sniper) || sniper.thePlantType != PlantType.UltimatePortalSniper)
                return;

            if (sniper.attributeCount == 0)
            {
                IntPtr ptr = sniper.Pointer;
                float now = Time.time;
                int count = 0;
                if (_portalSniperArmedCombos.TryGetValue(ptr, out var existing) && now <= existing.ExpireAt)
                    count = existing.Count;

                _portalSniperArmedCombos[ptr] = (count + 1, now + 2.0f);
            }
        }

        internal static void OnPortalSniperShoot1Prefix(PortalSniper sniper, out bool isComboShoot)
        {
            isComboShoot = false;
            if (!InvestmentAffinityExpandedMod.IsValid(sniper) || sniper.thePlantType != PlantType.UltimatePortalSniper)
                return;

            IntPtr ptr = sniper.Pointer;
            if (!_portalSniperArmedCombos.TryGetValue(ptr, out var armed))
                return;

            if (Time.time > armed.ExpireAt || armed.Count <= 0)
            {
                _portalSniperArmedCombos.Remove(ptr);
                return;
            }

            if (armed.Count <= 1)
                _portalSniperArmedCombos.Remove(ptr);
            else
                _portalSniperArmedCombos[ptr] = (armed.Count - 1, armed.ExpireAt);

            isComboShoot = true;
            _portalSniperComboDepth++;
            if (_portalSniperComboDepth == 1)
            {
                _portalSniperComboEchoScheduled = 0;
                _portalSniperComboEchoRolled = !IsInEcho(ptr)
                    && TryGetActiveBonuses(out float chance, out _)
                    && RollDoubleCast(chance);
            }
        }

        internal static void OnPortalSniperShoot1Finalizer(bool isComboShoot)
        {
            if (!isComboShoot)
                return;

            if (_portalSniperComboDepth == 1 && _portalSniperComboEchoRolled && _portalSniperComboEchoScheduled > 0)
            {
                LogProc("UltimatePortalSniper", $"Double Cast triggered (6-hit combo) -> {_portalSniperComboEchoScheduled} echo strike(s) in 0.15s");
            }

            if (_portalSniperComboDepth > 0)
                _portalSniperComboDepth--;

            if (_portalSniperComboDepth == 0)
            {
                _portalSniperComboEchoRolled = false;
                _portalSniperComboEchoScheduled = 0;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnPortalSniperAttackPrefix(PortalSniper sniper, ref int damage, out bool isAbilityHit)
        {
            isAbilityHit = false;
            if (!InvestmentAffinityExpandedMod.IsValid(sniper) || sniper.thePlantType != PlantType.UltimatePortalSniper)
                return;

            // Echo strikes already carry the boosted finalDamage from the original hit
            if (IsInEcho(sniper.Pointer))
                return;

            // Ability hit = inside armed 6-hit combo Shoot1 OR headshot (damage > base attackDamage)
            isAbilityHit = _portalSniperComboDepth > 0 || (sniper.attackDamage > 0 && damage > sniper.attackDamage);
            if (!isAbilityHit || damage <= 0)
                return;

            if (TryGetActiveBonuses(out _, out float dmgBonus) && dmgBonus > 0f)
            {
                damage = Math.Max(damage, (int)Math.Round(damage * (1f + dmgBonus)));
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnPortalSniperAttackPostfix(PortalSniper sniper, Zombie? zombie, int finalDamage, DamageType damageType, bool isAbilityHit)
        {
            if (!isAbilityHit || !InvestmentAffinityExpandedMod.IsValid(sniper))
                return;

            IntPtr ptr = sniper.Pointer;
            if (IsInEcho(ptr))
                return;

            bool shouldEcho;
            if (_portalSniperComboDepth > 0)
            {
                shouldEcho = _portalSniperComboEchoRolled;
            }
            else
            {
                shouldEcho = TryGetActiveBonuses(out float chance, out _) && RollDoubleCast(chance);
            }

            if (shouldEcho)
            {
                if (_portalSniperComboDepth > 0)
                {
                    _portalSniperComboEchoScheduled++;
                }
                else
                {
                    LogProc("UltimatePortalSniper", $"Double Cast triggered (headshot) -> 2nd strike ({finalDamage} DMG) in 0.15s");
                }

                _delayedQueue.Add(new DelayedAction
                {
                    ExecuteAt = Time.time + 0.15f,
                    Kind = DelayedKind.PortalSniperStrike,
                    Plant = sniper,
                    PlantPtr = ptr,
                    Zombie = zombie,
                    Damage = finalDamage,
                    DamageType = damageType
                });
            }
        }

        // =========================================================================
        // Shared Zombie.TakeDamage scaling for Cattail Heatbeam & IceDoom Abilities
        // =========================================================================

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnZombieTakeDamagePrefix(ref int theDamage, PlantType reportType)
        {
            if (theDamage <= 0)
                return;

            bool matchCattail = _cattailLaserDepth > 0 && reportType == PlantType.UltimateCattail;
            bool matchIceDoom = _iceDoomAbilityDepth > 0 && reportType == PlantType.UltimateIceDoom;
            if (!matchCattail && !matchIceDoom)
                return;

            if (TryGetActiveBonuses(out _, out float dmgBonus) && dmgBonus > 0f)
            {
                theDamage = Math.Max(theDamage, (int)Math.Round(theDamage * (1f + dmgBonus)));
            }
        }

        // =========================================================================
        // Delayed Echo Queue Pump (runs from OnUpdate)
        // =========================================================================

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void ProcessDelayedActions()
        {
            if (_delayedQueue.Count == 0)
                return;

            float now = Time.time;
            for (int i = _delayedQueue.Count - 1; i >= 0; i--)
            {
                var act = _delayedQueue[i];
                if (now < act.ExecuteAt && now >= act.ExecuteAt - 10f)
                    continue;

                _delayedQueue.RemoveAt(i);
                ExecuteDelayedAction(act);
            }
        }

        private static bool IsUnityAlive(UnityEngine.Object? obj)
            => InvestmentAffinityExpandedMod.IsValid(obj) && obj != null;

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool IsZombieStrikeable(Zombie? z)
        {
            if (!IsUnityAlive(z))
                return false;

            try
            {
                var go = z!.gameObject;
                if (!IsUnityAlive(go) || !go.activeInHierarchy)
                    return false;

                if (z.beforeDying || z.theStatus == ZombieStatus.Dying || z.theHealth <= 0 || z.isMindControlled)
                    return false;

                // PortalSniper.AttackZombie -> Zombie.SetPortaled -> PortalEffect.OnStart accesses zombie.col.bounds
                if (!_zombieColPropResolved)
                {
                    _zombieColPropResolved = true;
                    _zombieColProp = typeof(Zombie).GetProperty("col", BindingFlags.Public | BindingFlags.Instance);
                }
                if (_zombieColProp != null)
                {
                    var colVal = _zombieColProp.GetValue(z) as UnityEngine.Object;
                    if (!IsUnityAlive(colVal))
                        return false;
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ExecuteDelayedAction(DelayedAction act)
        {
            var plant = act.Plant;
            if (!IsUnityAlive(plant) || plant!.dying || plant.waitingDestory)
                return;

            switch (act.Kind)
            {
                case DelayedKind.CactusStartShooting:
                {
                    var cactus = plant.TryCast<UltimateCactus>();
                    if (cactus == null) return;
                    float dur = act.Duration > 0.5f ? act.Duration : 1.8f;
                    uint token = ++_nextEchoToken;
                    _cactusEchoToken[act.PlantPtr] = token;
                    MarkInEcho(act.PlantPtr, dur + 1.5f);
                    LogProc("UltimateCactus", $"Executing 2nd Super Skill burst (auto-stop in {dur:0.00}s)");
                    cactus.StartShooting();
                    _delayedQueue.Add(new DelayedAction
                    {
                        ExecuteAt = Time.time + dur,
                        Kind = DelayedKind.CactusStopShooting,
                        Plant = cactus,
                        PlantPtr = act.PlantPtr,
                        EchoToken = token
                    });
                    break;
                }
                case DelayedKind.CactusStopShooting:
                {
                    if (!_cactusEchoToken.TryGetValue(act.PlantPtr, out uint activeToken) || activeToken != act.EchoToken)
                        return;
                    _cactusEchoToken.Remove(act.PlantPtr);
                    var cactus = plant.TryCast<UltimateCactus>();
                    if (cactus != null)
                        cactus.StopShooting();
                    ClearInEcho(act.PlantPtr);
                    LogProc("UltimateCactus", "2nd Super Skill burst ended cleanly");
                    break;
                }
                case DelayedKind.CattailSecondLaser:
                {
                    var cattail = plant.TryCast<UltimateCattail>();
                    if (cattail == null) return;
                    MarkInEcho(act.PlantPtr, 6f);
                    LogProc("UltimateCattail", "Executing 2nd Heatbeam via ChargeByFire(300)");
                    // Trigger authentic vanilla laser burst via ChargeByFire while preserving HP (no double heal)
                    int hpBefore = cattail.thePlantHealth;
                    cattail.ChargeByFire(300);
                    if (cattail.thePlantHealth > hpBefore)
                        cattail.thePlantHealth = hpBefore;
                    break;
                }
                case DelayedKind.IceDoomPortal:
                {
                    var iceDoom = plant.TryCast<UltimateIceDoom>();
                    if (iceDoom == null) return;
                    MarkInEcho(act.PlantPtr, 1.5f);
                    try { iceDoom.AnimPortal(); }
                    finally { ClearInEcho(act.PlantPtr); }
                    break;
                }
                case DelayedKind.IceDoomExplode:
                {
                    var iceDoom = plant.TryCast<UltimateIceDoom>();
                    if (iceDoom == null) return;
                    MarkInEcho(act.PlantPtr, 1.5f);
                    try { iceDoom.Explode(act.Col, act.Row); }
                    finally { ClearInEcho(act.PlantPtr); }
                    break;
                }
                case DelayedKind.PortalSniperStrike:
                {
                    var sniper = plant.TryCast<PortalSniper>();
                    if (!IsUnityAlive(sniper)) return;

                    Zombie? target = act.Zombie;
                    if (!IsZombieStrikeable(target))
                    {
                        target = null;
                        var foundGo = sniper!.SearchZombie();
                        if (IsUnityAlive(foundGo))
                            target = foundGo.GetComponent<Zombie>();
                    }

                    if (!IsZombieStrikeable(target))
                        return;

                    MarkInEcho(act.PlantPtr, 1f);
                    try { sniper!.AttackZombie(target, act.Damage, act.DamageType); }
                    finally { ClearInEcho(act.PlantPtr); }
                    break;
                }
            }
        }
    }
}
