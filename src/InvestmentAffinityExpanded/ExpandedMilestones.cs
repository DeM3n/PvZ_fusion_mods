#nullable enable
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2Cpp;
using UnityEngine;

namespace InvestmentAffinityExpanded
{
    internal readonly struct CapstoneMilestoneSpec
    {
        public readonly int SynergyId;
        public readonly int ActiveCount;
        public readonly float Value;
        public readonly float Value2;
        public readonly string Description;

        public CapstoneMilestoneSpec(int synergyId, int activeCount, float value, float value2, string description)
        {
            SynergyId = synergyId;
            ActiveCount = activeCount;
            Value = value;
            Value2 = value2;
            Description = description;
        }
    }

    /// <summary>
    /// Adds 1 expanded capstone milestone to each of the 18 vanilla Investment Mode affinities
    /// matching their expanded plant pools, with dynamic pool guards (never shows unreachable thresholds)
    /// and runtime secondary-stat hooks for affinities whose extra stats live outside Value/Value2.
    /// </summary>
    internal static class ExpandedMilestones
    {
        private static readonly Dictionary<int, CapstoneMilestoneSpec> Specs = new()
        {
            // Group A: Direct Value / Value2 scaling
            [AffinityTable.ForestProtectors]   = new(AffinityTable.ForestProtectors,   16, 4.5f,      0f,    "450% Independent DMG Boost"),
            [AffinityTable.RiverRaiders]       = new(AffinityTable.RiverRaiders,       19, 50f,       50f,   "50 Zombies, 5000% Base DMG"),
            [AffinityTable.HilltopDefenders]   = new(AffinityTable.HilltopDefenders,   14, 2.25f,     0f,    "300% Speed Boost"),
            [AffinityTable.TriggerHappy]       = new(AffinityTable.TriggerHappy,       17, 0.025f,    4.0f,  "0.025×Speed Boost, 4.0×Max Speed"),
            [AffinityTable.Demolitionists]     = new(AffinityTable.Demolitionists,     23, 300f,      0.01f, "30000% Base DMG, 0.01s Cooldown"),
            [AffinityTable.Bulwarks]           = new(AffinityTable.Bulwarks,           14, 1.8f,      0f,    "180% Max HP Boost"),
            [AffinityTable.PrecisionPiercers]  = new(AffinityTable.PrecisionPiercers,  8,  0.85f,     0f,    "85% DMG Reduction Penetration"),
            [AffinityTable.Razorwires]         = new(AffinityTable.Razorwires,         9,  0.60f,     0f,    "60% DMG Reduction"),
            [AffinityTable.Cryonicists]        = new(AffinityTable.Cryonicists,        15, 250f,      7.0f,  "250 Cryo Points, 700% DMG Boost"),
            [AffinityTable.Fireworkers]        = new(AffinityTable.Fireworkers,        15, 1.5f,      6.0f,  "150% Independent DMG Boost, 600% Enflamed DMG Boost"),
            [AffinityTable.Necromancers]       = new(AffinityTable.Necromancers,       8,  20f,       0f,    "2000% Base DMG"),

            // Group B: Primary Value/Value2 + secondary-stat runtime verification/top-up hooks
            [AffinityTable.FungalColony]       = new(AffinityTable.FungalColony,       15, 1.2f,      0f,    "80% Critical Hit Chance, 1200% Base DMG"),
            [AffinityTable.TacticianSquad]     = new(AffinityTable.TacticianSquad,     20, 4.0f,      0f,    "400% Point Bonus, 14 Free Rerolls"),
            [AffinityTable.GalaxyGuardians]    = new(AffinityTable.GalaxyGuardians,    11, 20f,       2.2f,  "2000% Base DMG, 220% DMG Boost, 6 Stacks"),
            [AffinityTable.SolarConsortium]    = new(AffinityTable.SolarConsortium,    16, 250000f,   0f,    "250000 Cap Increase, 500% Production Boost"),
            [AffinityTable.LingeringAttackers] = new(AffinityTable.LingeringAttackers, 10, 6.0f,      0f,    "300% Independent DMG Boost, 600% Base DMG"),

            // Group C: Custom gameplay implementation in ColdCoreAffinity.cs
            [AffinityTable.ColdCore]           = new(AffinityTable.ColdCore,           3,  0.25f,     0.15f, "Global +25% Independent DMG, +15% DMG Reduction, & 20s Glacial Pulse"),
        };

        private static readonly Dictionary<int, SynergyLevelData> _cachedLevelObjects = new();
        private static readonly HashSet<int> _patchedStoreIds = new();
        private static bool _concretePatchesApplied;
        private static int _activeCapstoneMask;
        private static bool _capstoneCacheValid;

        // Per-board tracking for Lingering Attackers (#16) fallback damage scaling if vanilla didn't apply TravelData.Damage_plant
        private static bool _lingeringNeedsFallbackDmg;
        private static readonly HashSet<int> _lingeringPlantIds = new();

        // Snapshot struct for OnBoardStart Prefix/Postfix delta detection (Group B)
        internal struct BoardStartSnapshot
        {
            public SynergyType SynergyType;
            public bool CapstoneActive;
            public float BoardCrit;
            public float MgrCrit;
            public float DataCrit;
            public int ExtraRefresh;
            public float PointsBonus;
            public int MaxSun;
            public int MaxMoney;
            public float SunEff;
            public float MoneyEff;
            public float MgrDmgAmp;
            public float DataDmgAmp;
            public int SampleLingeringPlantId;
            public float SampleLingeringDmgBefore;
        }

        internal static void ResetRuntimeState()
        {
            _patchedStoreIds.Clear();
            _lingeringNeedsFallbackDmg = false;
            _lingeringPlantIds.Clear();
            _activeCapstoneMask = 0;
            _capstoneCacheValid = false;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void RefreshActiveCapstoneCache(SynergyManager? mgr)
        {
            int mask = 0;
            if (InvestmentAffinityExpandedMod.Enabled &&
                InvestmentAffinityExpandedMod.EnableExpandedMilestones &&
                InvestmentAffinityExpandedMod.IsValid(mgr))
            {
                foreach (var kv in Specs)
                {
                    int id = kv.Key;
                    var spec = kv.Value;
                    try
                    {
                        var st = (SynergyType)id;
                        int pool = GetRegisteredPoolCount(mgr!, st);
                        if (pool >= spec.ActiveCount && mgr!.GetSynergyPlantCount(st) >= spec.ActiveCount)
                            mask |= (1 << id);
                    }
                    catch { }
                }
            }
            _activeCapstoneMask = mask;
            _capstoneCacheValid = true;
        }

        /// <summary>
        /// Patches GetAllData(), OnBoardStart(), and GalaxyGuardians.Star() directly on each concrete
        /// BaseSynergyData subclass in Assembly-CSharp. Never touches empty virtual stubs on BaseSynergyData.
        /// </summary>
        internal static void ApplyConcreteSynergyPatches(HarmonyLib.Harmony harmony)
        {
            if (_concretePatchesApplied)
                return;
            _concretePatchesApplied = true;

            int getAllDataPatched = 0;
            int onBoardStartPatched = 0;
            int starPatched = 0;

            var asm = typeof(BaseSynergyData).Assembly;
            Type[] allTypes;
            try { allTypes = asm.GetTypes(); }
            catch (ReflectionTypeLoadException rtle)
            {
                allTypes = Array.FindAll(rtle.Types, t => t != null)!;
            }

            var getAllPostfix = new HarmonyMethod(typeof(ExpandedMilestones), nameof(Patch_Concrete_GetAllData_Postfix));
            var boardStartPre = new HarmonyMethod(typeof(ExpandedMilestones), nameof(Patch_Concrete_OnBoardStart_Prefix));
            var boardStartPost = new HarmonyMethod(typeof(ExpandedMilestones), nameof(Patch_Concrete_OnBoardStart_Postfix));
            var starPre = new HarmonyMethod(typeof(ExpandedMilestones), nameof(Patch_GalaxyGuardians_Star_Prefix));

            for (int i = 0; i < allTypes.Length; i++)
            {
                var t = allTypes[i];
                if (t == null || t.IsAbstract || !t.IsSubclassOf(typeof(BaseSynergyData)))
                    continue;

                // Patch concrete GetAllData() override
                try
                {
                    var mGetAll = t.GetMethod(
                        nameof(BaseSynergyData.GetAllData),
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly,
                        null, Type.EmptyTypes, null);
                    if (mGetAll != null)
                    {
                        harmony.Patch(mGetAll, postfix: getAllPostfix);
                        getAllDataPatched++;
                    }
                }
                catch (Exception ex)
                {
                    InvestmentAffinityExpandedMod.LogErrorOnce($"patch_getall_{t.Name}", $"Failed patching {t.Name}.GetAllData: {ex.Message}");
                }

                // Patch concrete OnBoardStart(Board) override (for Group B delta verification/top-ups)
                try
                {
                    var mStart = t.GetMethod(
                        nameof(BaseBuffData.OnBoardStart),
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly,
                        null, new[] { typeof(Board) }, null);
                    if (mStart != null)
                    {
                        harmony.Patch(mStart, prefix: boardStartPre, postfix: boardStartPost);
                        onBoardStartPatched++;
                    }
                }
                catch (Exception ex)
                {
                    InvestmentAffinityExpandedMod.LogErrorOnce($"patch_start_{t.Name}", $"Failed patching {t.Name}.OnBoardStart: {ex.Message}");
                }

                // Patch Galaxy Guardians Star(float starDamage, float plantDamage, int addCount)
                try
                {
                    var mStar = t.GetMethod(
                        "Star",
                        BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly,
                        null, new[] { typeof(float), typeof(float), typeof(int) }, null);
                    if (mStar != null)
                    {
                        harmony.Patch(mStar, prefix: starPre);
                        starPatched++;
                    }
                }
                catch (Exception ex)
                {
                    InvestmentAffinityExpandedMod.LogErrorOnce($"patch_star_{t.Name}", $"Failed patching {t.Name}.Star: {ex.Message}");
                }
            }

            InvestmentAffinityExpandedMod.LogOnce("expanded_milestones_init",
                $"[InvestmentAffinityExpanded] Patched {getAllDataPatched} concrete synergy GetAllData(), {onBoardStartPatched} OnBoardStart(), and {starPatched} Galaxy.Star() method(s) for {Specs.Count} expanded capstone milestones.");
        }

        internal static bool IsCapstoneActive(int synergyId)
        {
            if (!InvestmentAffinityExpandedMod.Enabled || !InvestmentAffinityExpandedMod.EnableExpandedMilestones)
                return false;

            if (synergyId <= 0 || synergyId >= 31)
                return false;

            if (_capstoneCacheValid)
                return (_activeCapstoneMask & (1 << synergyId)) != 0;

            if (!Specs.TryGetValue(synergyId, out var spec))
                return false;

            var mgr = SynergyManager.Instance;
            if (!InvestmentAffinityExpandedMod.IsValid(mgr))
                return false;

            RefreshActiveCapstoneCache(mgr);
            return (_activeCapstoneMask & (1 << synergyId)) != 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int GetRegisteredPoolCount(SynergyManager mgr, SynergyType st)
        {
            try
            {
                var all = mgr.GetAllPlantsBySynergy(st);
                if (all != null && all.Count > 0)
                    return all.Count;
            }
            catch { }

            try
            {
                var dict = mgr._allSynergies;
                if (dict != null && dict.ContainsKey(st) && dict[st] != null)
                    return dict[st].Count;
            }
            catch { }

            return 0;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static SynergyLevelData GetOrCreateLevelData(CapstoneMilestoneSpec spec)
        {
            if (_cachedLevelObjects.TryGetValue(spec.SynergyId, out var cached) && InvestmentAffinityExpandedMod.IsValid(cached))
                return cached;

            var lv = new SynergyLevelData();
            lv.ActiveCount = spec.ActiveCount;
            lv.Value = spec.Value;
            lv.Value2 = spec.Value2;
            lv.Description = spec.Description;
            _cachedLevelObjects[spec.SynergyId] = lv;
            return lv;
        }

        // =========================================================================
        // 1. Concrete GetAllData() Postfix — Appends Capstone Milestone
        // =========================================================================

        private static void Patch_Concrete_GetAllData_Postfix(
            BaseSynergyData __instance,
            ref Il2CppSystem.Collections.Generic.List<SynergyLevelData>? __result)
        {
            if (!InvestmentAffinityExpandedMod.IsValid(__instance) || __result == null)
                return;

            try
            {
                AppendOrPruneCapstone(__instance, __result);
            }
            catch (Exception ex)
            {
                InvestmentAffinityExpandedMod.HandleException("milestone_getall", "ExpandedMilestones.GetAllData", ex);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void AppendOrPruneCapstone(BaseSynergyData data, Il2CppSystem.Collections.Generic.List<SynergyLevelData> list)
        {
            var st = data.GetSynergyType();
            int id = (int)st;
            if (!Specs.TryGetValue(id, out var spec))
                return;

            bool shouldInclude = InvestmentAffinityExpandedMod.Enabled && InvestmentAffinityExpandedMod.EnableExpandedMilestones;
            if (shouldInclude)
            {
                var mgr = SynergyManager.Instance;
                if (InvestmentAffinityExpandedMod.IsValid(mgr))
                {
                    int pool = GetRegisteredPoolCount(mgr!, st);
                    if (pool > 0 && pool < spec.ActiveCount)
                        shouldInclude = false;
                }
            }

            int existingIdx = -1;
            for (int i = 0; i < list.Count; i++)
            {
                var item = list[i];
                if (item != null && item.ActiveCount == spec.ActiveCount)
                {
                    existingIdx = i;
                    break;
                }
            }

            if (shouldInclude)
            {
                if (existingIdx < 0)
                {
                    list.Add(GetOrCreateLevelData(spec));
                }
            }
            else if (existingIdx >= 0)
            {
                list.RemoveAt(existingIdx);
            }
        }

        // =========================================================================
        // 2. Group B: Galaxy Guardians (#7) Star() Stack Cap Override (4 -> 6)
        // =========================================================================

        private static void Patch_GalaxyGuardians_Star_Prefix(ref int addCount)
        {
            if (!InvestmentAffinityExpandedMod.Enabled || !InvestmentAffinityExpandedMod.EnableExpandedMilestones)
                return;

            try
            {
                if (IsCapstoneActive(AffinityTable.GalaxyGuardians) && addCount < 6)
                {
                    int prev = addCount;
                    addCount = 6;
                    LogDebug($"#7 Galaxy Guardians (11): raised Star stack cap {prev} -> {addCount}");
                }
            }
            catch (Exception ex)
            {
                InvestmentAffinityExpandedMod.HandleException("galaxy_star", "GalaxyGuardians.Star", ex);
            }
        }

        // =========================================================================
        // 3. Group B: Concrete OnBoardStart() Delta Top-Up Hooks (#2, #4, #11, #16)
        // =========================================================================

        private static void Patch_Concrete_OnBoardStart_Prefix(BaseSynergyData __instance, Board board, out BoardStartSnapshot __state)
        {
            __state = default;
            if (!InvestmentAffinityExpandedMod.Enabled || !InvestmentAffinityExpandedMod.EnableExpandedMilestones)
                return;
            if (!InvestmentAffinityExpandedMod.IsValid(__instance) || !InvestmentAffinityExpandedMod.IsValid(board))
                return;

            try
            {
                CaptureBoardStartSnapshot(__instance, board, out __state);
            }
            catch (Exception ex)
            {
                InvestmentAffinityExpandedMod.HandleException("milestone_start_pre", "ExpandedMilestones.OnBoardStart.Prefix", ex);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void CaptureBoardStartSnapshot(BaseSynergyData syn, Board board, out BoardStartSnapshot snap)
        {
            snap = default;
            var st = syn.GetSynergyType();
            int id = (int)st;
            if (id != AffinityTable.FungalColony &&
                id != AffinityTable.TacticianSquad &&
                id != AffinityTable.SolarConsortium &&
                id != AffinityTable.LingeringAttackers)
                return;

            snap.SynergyType = st;
            snap.CapstoneActive = IsCapstoneActive(id);
            if (!snap.CapstoneActive)
                return;

            snap.BoardCrit = board.bulletStrikeP;
            snap.MaxSun = board.maxSun;
            snap.MaxMoney = board.maxMoney;
            snap.SunEff = board.sunEfficiency;
            snap.MoneyEff = board.moneyEfficiency;

            var tm = TravelMgr.Instance;
            if (InvestmentAffinityExpandedMod.IsValid(tm))
            {
                snap.MgrCrit = tm!.luckyStrike;
                snap.MgrDmgAmp = tm.damageAmplification;
                if (InvestmentAffinityExpandedMod.IsValid(tm.data))
                {
                    snap.ExtraRefresh = tm.data.extraRefreshCount;
                    snap.PointsBonus = tm.data.pointsBonus;
                    snap.DataCrit = tm.data.moreLuckyStrike;
                    snap.DataDmgAmp = tm.data.damageAmplification;

                    if (id == AffinityTable.LingeringAttackers)
                    {
                        var samplePt = PlantType.UltimateMelon;
                        snap.SampleLingeringPlantId = (int)samplePt;
                        try { snap.SampleLingeringDmgBefore = tm.data.GetDamageMultiplier(samplePt); } catch { }
                    }
                }
            }
        }

        private static void Patch_Concrete_OnBoardStart_Postfix(BaseSynergyData __instance, Board board, BoardStartSnapshot __state)
        {
            if (!__state.CapstoneActive || !InvestmentAffinityExpandedMod.IsValid(__instance) || !InvestmentAffinityExpandedMod.IsValid(board))
                return;

            try
            {
                ApplyBoardStartTopUps(__instance, board, __state);
            }
            catch (Exception ex)
            {
                InvestmentAffinityExpandedMod.HandleException("milestone_start_post", "ExpandedMilestones.OnBoardStart.Postfix", ex);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ApplyBoardStartTopUps(BaseSynergyData syn, Board board, BoardStartSnapshot snap)
        {
            int id = (int)snap.SynergyType;
            var tm = TravelMgr.Instance;
            bool hasTm = InvestmentAffinityExpandedMod.IsValid(tm);
            bool hasData = hasTm && InvestmentAffinityExpandedMod.IsValid(tm!.data);

            switch (id)
            {
                case AffinityTable.FungalColony:
                {
                    // #2 Fungal Colony (15): 80% Crit Chance (vanilla 11 = 60%), 1200% Base DMG AoE (vanilla 11 = 600%)
                    float dBoardCrit = board.bulletStrikeP - snap.BoardCrit;
                    float dMgrCrit = hasTm ? tm!.luckyStrike - snap.MgrCrit : 0f;
                    float dDataCrit = hasData ? tm!.data.moreLuckyStrike - snap.DataCrit : 0f;

                    if (dBoardCrit > 0.05f && dBoardCrit < 0.75f)
                    {
                        float add = 0.80f - dBoardCrit;
                        board.bulletStrikeP += add;
                        LogDebug($"#2 Fungal Colony (15): topped up board.bulletStrikeP by +{add:0.00} (vanilla added +{dBoardCrit:0.00})");
                    }
                    else if (dMgrCrit > 0.05f && dMgrCrit < 0.75f && hasTm)
                    {
                        float add = 0.80f - dMgrCrit;
                        tm!.luckyStrike += add;
                        LogDebug($"#2 Fungal Colony (15): topped up TravelMgr.luckyStrike by +{add:0.00} (vanilla added +{dMgrCrit:0.00})");
                    }
                    else if (dDataCrit > 0.05f && dDataCrit < 0.75f && hasData)
                    {
                        float add = 0.80f - dDataCrit;
                        tm!.data.moreLuckyStrike += add;
                        LogDebug($"#2 Fungal Colony (15): topped up TravelData.moreLuckyStrike by +{add:0.00} (vanilla added +{dDataCrit:0.00})");
                    }

                    // Ensure AoE blast damageMultiplier scales to 1200% (12.0f) if vanilla capped at 600% (6.0f)
                    var fungal = syn.TryCast<BaseSynergyDataPublicIncoSidaUnique>();
                    if (fungal != null)
                    {
                        float curMult = fungal.damageMultiplier;
                        if (curMult > 0.01f && curMult < 11.5f)
                        {
                            // Vanilla 11 uses either 6.0f (600%) or 0.6f depending on internal multiplier scale
                            float target = curMult >= 2.0f ? 12.0f : 1.2f;
                            if (target > curMult)
                            {
                                fungal.damageMultiplier = target;
                                LogDebug($"#2 Fungal Colony (15): raised damageMultiplier {curMult:0.##} -> {target:0.##}");
                            }
                        }
                    }
                    break;
                }

                case AffinityTable.TacticianSquad:
                {
                    // #4 Tactician Squad (20): +400% Point Bonus (vanilla 15 = +200%), 14 Free Rerolls (vanilla 15 = 8)
                    if (hasData)
                    {
                        float dPts = tm!.data.pointsBonus - snap.PointsBonus;
                        if (dPts > 0.05f && dPts < 3.8f)
                        {
                            float add = 4.0f - dPts;
                            tm.data.pointsBonus += add;
                            LogDebug($"#4 Tactician Squad (20): topped up pointsBonus by +{add:0.00} (vanilla added +{dPts:0.00})");
                        }

                        int dReroll = tm.data.extraRefreshCount - snap.ExtraRefresh;
                        if (dReroll > 0 && dReroll < 14)
                        {
                            int add = 14 - dReroll;
                            tm.data.extraRefreshCount += add;
                            LogDebug($"#4 Tactician Squad (20): topped up extraRefreshCount by +{add} (vanilla added +{dReroll})");
                        }
                    }
                    break;
                }

                case AffinityTable.SolarConsortium:
                {
                    // #11 Solar Consortium (16): +250,000 Cap Increase (or strictly above vanilla 10), +500% Production Boost (vanilla 10 = +200%)
                    int dSun = board.maxSun - snap.MaxSun;
                    int dMoney = board.maxMoney - snap.MaxMoney;
                    if (dSun >= 0 && dSun < 250000)
                    {
                        int addSun = 250000 - dSun;
                        board.maxSun += addSun;
                        LogDebug($"#11 Solar Consortium (16): topped up board.maxSun by +{addSun} (vanilla added +{dSun})");
                    }
                    if (dMoney >= 0 && dMoney < 250000)
                    {
                        int addMoney = 250000 - dMoney;
                        board.maxMoney += addMoney;
                        LogDebug($"#11 Solar Consortium (16): topped up board.maxMoney by +{addMoney} (vanilla added +{dMoney})");
                    }

                    float dSunEff = board.sunEfficiency - snap.SunEff;
                    float dMoneyEff = board.moneyEfficiency - snap.MoneyEff;
                    if (dSunEff > 0.05f && dSunEff < 4.8f)
                    {
                        float add = 5.0f - dSunEff;
                        board.sunEfficiency += add;
                        LogDebug($"#11 Solar Consortium (16): topped up board.sunEfficiency by +{add:0.00} (vanilla added +{dSunEff:0.00})");
                    }
                    if (dMoneyEff > 0.05f && dMoneyEff < 4.8f)
                    {
                        float add = 5.0f - dMoneyEff;
                        board.moneyEfficiency += add;
                        LogDebug($"#11 Solar Consortium (16): topped up board.moneyEfficiency by +{add:0.00} (vanilla added +{dMoneyEff:0.00})");
                    }
                    break;
                }

                case AffinityTable.LingeringAttackers:
                {
                    // #16 Lingering Attackers (10): +300% Independent DMG Boost (vanilla 5 = +100%), 600% Base DMG/s DoT (via Value=6.0)
                    _lingeringNeedsFallbackDmg = false;
                    _lingeringPlantIds.Clear();

                    var mgr = SynergyManager.Instance;
                    if (InvestmentAffinityExpandedMod.IsValid(mgr))
                    {
                        var plants = mgr!.GetAllPlantsBySynergy((SynergyType)AffinityTable.LingeringAttackers);
                        if (plants != null)
                        {
                            for (int i = 0; i < plants.Count; i++)
                                _lingeringPlantIds.Add((int)plants[i]);
                        }
                    }

                    bool handledViaTravelData = false;
                    if (hasData && snap.SampleLingeringPlantId > 0)
                    {
                        try
                        {
                            float after = tm!.data.GetDamageMultiplier((PlantType)snap.SampleLingeringPlantId);
                            float delta = after - snap.SampleLingeringDmgBefore;
                            if (delta > 0.1f)
                            {
                                handledViaTravelData = true;
                                if (delta < 2.8f)
                                {
                                    float add = 3.0f - delta;
                                    foreach (int pid in _lingeringPlantIds)
                                        tm.data.AddDamage((PlantType)pid, add);
                                    LogDebug($"#16 Lingering Attackers (10): topped up TravelData.AddDamage by +{add:0.00} across {_lingeringPlantIds.Count} plants");
                                }
                            }
                        }
                        catch { }
                    }

                    if (!handledViaTravelData)
                    {
                        // Vanilla applies Lingering Attackers independent DMG boost dynamically on hit;
                        // scale hits from Lingering Attackers plants by (1 + 3.0) / (1 + 1.0) = 2.0x in Zombie.TakeDamage Prefix.
                        _lingeringNeedsFallbackDmg = true;
                        LogDebug($"#16 Lingering Attackers (10): enabled dynamic 2.0x independent DMG top-up (+100% -> +300%) for {_lingeringPlantIds.Count} plants");
                    }
                    break;
                }
            }
        }

        // =========================================================================
        // 4. Tactician Squad (#4) TravelStore Reroll Fallback (+6 over vanilla 8 -> 14)
        // =========================================================================

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnTravelStoreStartPostfix(TravelStore store)
        {
            if (!InvestmentAffinityExpandedMod.Enabled || !InvestmentAffinityExpandedMod.EnableExpandedMilestones)
                return;
            if (!InvestmentAffinityExpandedMod.IsValid(store))
                return;
            if (!IsCapstoneActive(AffinityTable.TacticianSquad))
                return;

            int instId = store.GetInstanceID();
            if (!_patchedStoreIds.Add(instId))
                return;

            // If TravelData.extraRefreshCount was not already bumped by OnBoardStart, top up store.refreshCount directly
            // Vanilla 15 grants 8 free rerolls; Capstone 20 grants 14 (+6 extra).
            var tm = TravelMgr.Instance;
            int dataExtra = (InvestmentAffinityExpandedMod.IsValid(tm) && InvestmentAffinityExpandedMod.IsValid(tm!.data))
                ? tm.data.extraRefreshCount
                : 0;

            if (dataExtra < 14 && store.refreshCount >= 8 && store.refreshCount < 14)
            {
                int prev = store.refreshCount;
                store.refreshCount += 6;
                LogDebug($"#4 Tactician Squad (20): raised TravelStore.refreshCount {prev} -> {store.refreshCount}");
            }
        }

        // =========================================================================
        // 5. Lingering Attackers (#16) Fallback Independent DMG Scaling
        // =========================================================================

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnZombieTakeDamagePrefix(ref int theDamage, PlantType reportType)
        {
            if (!_lingeringNeedsFallbackDmg || theDamage <= 0)
                return;
            if (!_lingeringPlantIds.Contains((int)reportType))
                return;
            if (!IsCapstoneActive(AffinityTable.LingeringAttackers))
                return;

            // Vanilla tier 5 grants +100% (2.0x); Capstone 10 grants +300% (4.0x) -> apply 2.0x multiplier
            long scaled = (long)theDamage * 2L;
            theDamage = scaled > int.MaxValue ? int.MaxValue : (int)scaled;
        }

        private static void LogDebug(string msg)
        {
            if (InvestmentAffinityExpandedMod.LogExpandedMilestones)
                InvestmentAffinityExpandedMod.LogInfo($"[ExpandedMilestones] {msg}");
        }
    }
}
