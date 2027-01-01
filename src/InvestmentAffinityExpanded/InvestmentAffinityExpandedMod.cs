#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(InvestmentAffinityExpanded.InvestmentAffinityExpandedMod), "InvestmentAffinityExpanded", "1.1.0", "DeM3n")]
[assembly: MelonGame(null, null)]

namespace InvestmentAffinityExpanded
{
    public class InvestmentAffinityExpandedMod : MelonMod
    {
        private static MelonLogger.Instance? _log;
        private static MelonPreferences_Entry<bool>? _prefEnabled;
        private static MelonPreferences_Entry<bool>? _prefSpVariants;
        private static MelonPreferences_Entry<bool>? _prefSubSpecies;
        private static MelonPreferences_Entry<bool>? _prefStrongUltis;
        private static MelonPreferences_Entry<bool>? _prefWeakUltis;
        private static MelonPreferences_Entry<bool>? _prefOverchargers;
        private static MelonPreferences_Entry<bool>? _prefExpandedMilestones;
        private static MelonPreferences_Entry<bool>? _prefRequireSpUnlock;
        private static MelonPreferences_Entry<bool>? _prefLogOverchargers;
        private static MelonPreferences_Entry<bool>? _prefLogMilestones;

        private static bool _compatDisabled;
        private static readonly HashSet<string> _loggedOnce = new();

        internal static bool Enabled => !_compatDisabled && (_prefEnabled?.Value ?? true);
        internal static bool EnableSpVariants => _prefSpVariants?.Value ?? true;
        internal static bool EnableMissingSubSpecies => _prefSubSpecies?.Value ?? true;
        internal static bool EnableStrongUltimates => _prefStrongUltis?.Value ?? true;
        internal static bool EnableWeakUltimates => _prefWeakUltis?.Value ?? true;
        internal static bool EnableOverchargers => _prefOverchargers?.Value ?? true;
        internal static bool EnableExpandedMilestones => _prefExpandedMilestones?.Value ?? true;
        internal static bool RequireSpUnlockForAffinity => _prefRequireSpUnlock?.Value ?? true;
        internal static bool LogOverchargersProcs => _prefLogOverchargers?.Value ?? false;
        internal static bool LogExpandedMilestones => _prefLogMilestones?.Value ?? false;

        internal static void LogInfo(string msg) => _log?.Msg(msg);

        internal static bool IsValid(Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase? obj)
            => !ReferenceEquals(obj, null) && obj.Pointer != IntPtr.Zero;

        internal static void LogOnce(string key, string msg)
        {
            if (_loggedOnce.Add(key))
                _log?.Msg(msg);
        }

        internal static void LogErrorOnce(string key, string msg)
        {
            if (_loggedOnce.Add($"err_{key}"))
                _log?.Error($"[InvestmentAffinityExpanded] {msg}");
        }

        private static bool IsFatalCompatException(Exception ex)
        {
            for (Exception? cur = ex; cur != null; cur = cur.InnerException)
            {
                if (cur is MissingMemberException or TypeLoadException or BadImageFormatException or MethodAccessException or FieldAccessException)
                    return true;
            }
            return false;
        }

        internal static void HandleException(string key, string context, Exception ex)
        {
            if (IsFatalCompatException(ex))
            {
                _compatDisabled = true;
                LogErrorOnce($"compat_{key}", $"Disabled mod due to game incompatibility in {context} ({ex.GetType().Name}): {ex.Message}");
            }
            else
            {
                LogErrorOnce(key, $"{context} error: {ex.Message}");
            }
        }

        public override void OnInitializeMelon()
        {
            _log = LoggerInstance;

            var cfg = MelonPreferences.CreateCategory("InvestmentAffinityExpanded", "Investment Mode Affinity Expanded");
            _prefEnabled      = cfg.CreateEntry("Enabled", true, "Master switch");
            _prefSpVariants   = cfg.CreateEntry("EnableSpVariants", true, "Group 1: Restore affinities for 6 SP Weak-Ultimate variants");
            _prefSubSpecies   = cfg.CreateEntry("EnableMissingSubSpecies", true, "Group 2: Assign affinities to 7 missing Sub-Species");
            _prefStrongUltis  = cfg.CreateEntry("EnableStrongUltimates", true, "Group 3: Assign affinities to 8 missing Strong-Ultimate plants");
            _prefWeakUltis       = cfg.CreateEntry("EnableWeakUltimates", true, "Group 4: Assign affinities to 14 missing Weak-Ultimate plants");
            _prefOverchargers       = cfg.CreateEntry("EnableOverchargersAffinity", true, "Custom Affinity #19 (Overchargers): Sequential Double Cast & Ability DMG Bonus");
            _prefExpandedMilestones = cfg.CreateEntry("EnableExpandedMilestones", true, "Add 1 expanded Imperial Jade capstone milestone to 17 vanilla affinities (all except Magnetrons)");
            _prefRequireSpUnlock    = cfg.CreateEntry("RequireSpUnlockForAffinity", true, "Require SP Evolution unlock (AdvBuff 7000-7004) before SP plants contribute to Affinities");
            _prefLogOverchargers    = cfg.CreateEntry("DebugLogOverchargers", false, "Debug: log to MelonLoader console whenever Overchargers (#19) Double Cast activates");
            _prefLogMilestones      = cfg.CreateEntry("DebugLogExpandedMilestones", false, "Debug: log expanded milestone top-ups & Cold Core Glacial Pulses to MelonLoader console");

            RunStartupSelfCheck();
            ApplyPatches();

            LoggerInstance.Msg("InvestmentAffinityExpanded v1.1.0 initialized.");
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            OverchargersAffinity.ResetRuntimeState();
            ExpandedMilestones.ResetRuntimeState();
            ColdCoreAffinity.ResetRuntimeState();
        }

        public override void OnUpdate()
        {
            if (!Enabled)
                return;

            try
            {
                if (EnableOverchargers)
                {
                    OverchargersAffinity.EnsureSynergyDataRegistered();
                    OverchargersAffinity.ProcessDelayedActions();
                }

                if (EnableExpandedMilestones)
                {
                    ColdCoreAffinity.Tick();
                }
            }
            catch (Exception ex)
            {
                HandleException("onupdate", "OnUpdate", ex);
            }
        }

        private void RunStartupSelfCheck()
        {
            string gameVer = "unknown";
            try { gameVer = Application.version; } catch { }

            int missing = 0;
            void Check(Type type, string methodName, Type[]? paramTypes = null)
            {
                var m = paramTypes == null
                    ? AccessTools.Method(type, methodName)
                    : AccessTools.Method(type, methodName, paramTypes);
                if (m == null)
                {
                    missing++;
                    _log?.Warning($"[InvestmentAffinityExpanded][COMPAT] Missing symbol: {type.Name}.{methodName} (Game v{gameVer})");
                }
            }

            Check(typeof(SynergyManager), nameof(SynergyManager.InitializePlantSynergies));
            Check(typeof(SynergyManager), nameof(SynergyManager.AddPlantSynergy));
            Check(typeof(SynergyManager), nameof(SynergyManager.UpdateActiveSynergies));
            Check(typeof(SynergyManager), nameof(SynergyManager.GetAllSynergyTypes));
            Check(typeof(BaseSynergyData), nameof(BaseSynergyData.GetAllData));
            Check(typeof(BaseSynergyData), nameof(BaseSynergyData.GetSynergyType));
            Check(typeof(BaseSynergyData), nameof(BaseSynergyData.GetMaxCount));
            Check(typeof(UltimateCactus), nameof(UltimateCactus.StartShooting));
            Check(typeof(UltimateCactus), nameof(UltimateCactus.StopShooting));
            Check(typeof(UltimateCactus), nameof(UltimateCactus.Shoot2));
            Check(typeof(UltimateCattail), nameof(UltimateCattail.AnimLaserUp));
            Check(typeof(UltimateCattail), nameof(UltimateCattail.AnimLaserOver));
            Check(typeof(UltimateCattail), nameof(UltimateCattail.AttributeEvent));
            Check(typeof(UltimateIceDoom), nameof(UltimateIceDoom.AnimPortal));
            Check(typeof(UltimateIceDoom), nameof(UltimateIceDoom.Explode));
            Check(typeof(SuperSnowGatling), nameof(SuperSnowGatling.SuperShoot), new[] { typeof(float) });
            Check(typeof(PortalSniper), nameof(PortalSniper.AttackZombie));
            Check(typeof(PortalSniper), nameof(PortalSniper.OnPlantShoot));
            Check(typeof(PortalSniper), nameof(PortalSniper.Shoot1));
            Check(typeof(Zombie), nameof(Zombie.TakeDamage));
            Check(typeof(Plant), nameof(Plant.TakeDamage));
            Check(typeof(TravelStore), nameof(TravelStore.Start));

            if (missing == 0)
                _log?.Msg($"[InvestmentAffinityExpanded] Startup self-check passed (Game v{gameVer}, all core symbols verified).");
            else
                _log?.Warning($"[InvestmentAffinityExpanded] Startup self-check found {missing} missing symbol(s) on Game v{gameVer}.");
        }

        private void ApplyPatches()
        {
            PatchSafe(typeof(SynergyManager), nameof(SynergyManager.InitializePlantSynergies), null,
                postfix: nameof(Patch_InitializePlantSynergies_Postfix));
            PatchSafe(typeof(SynergyManager), nameof(SynergyManager.UpdateActiveSynergies), null,
                prefix: nameof(Patch_UpdateActiveSynergies_Prefix),
                postfix: nameof(Patch_UpdateActiveSynergies_Postfix),
                finalizer: nameof(Patch_UpdateActiveSynergies_Finalizer));
            PatchSafe(typeof(SynergyManager), nameof(SynergyManager.GetAllSynergyTypes), null,
                postfix: nameof(Patch_GetAllSynergyTypes_Postfix));

            // Vanilla UI text cleanup for (SynergyType)19 -> "Overchargers"
            PatchSafe(typeof(SynergyDisplay), nameof(SynergyDisplay.GetText), null,
                postfix: nameof(Patch_SynergyDisplay_GetText_Postfix));
            PatchSafe(typeof(SynergyNode), nameof(SynergyNode.InitNode), null,
                postfix: nameof(Patch_SynergyNode_InitNode_Postfix));

            // Overchargers Plant #1: UltimateCactus (933)
            PatchSafe(typeof(UltimateCactus), nameof(UltimateCactus.StartShooting), null,
                postfix: nameof(Patch_UltimateCactus_StartShooting_Postfix));
            PatchSafe(typeof(UltimateCactus), nameof(UltimateCactus.StopShooting), null,
                postfix: nameof(Patch_UltimateCactus_StopShooting_Postfix));
            PatchSafe(typeof(UltimateCactus), nameof(UltimateCactus.Shoot2), null,
                postfix: nameof(Patch_UltimateCactus_Shoot2_Postfix));

            // Overchargers Plant #2: UltimateCattail (958)
            PatchSafe(typeof(UltimateCattail), nameof(UltimateCattail.AnimLaserUp), null,
                postfix: nameof(Patch_UltimateCattail_AnimLaserUp_Postfix));
            PatchSafe(typeof(UltimateCattail), nameof(UltimateCattail.AnimLaserOver), null,
                postfix: nameof(Patch_UltimateCattail_AnimLaserOver_Postfix));
            PatchSafe(typeof(UltimateCattail), nameof(UltimateCattail.AttributeEvent), null,
                prefix: nameof(Patch_UltimateCattail_AttributeEvent_Prefix),
                finalizer: nameof(Patch_UltimateCattail_AttributeEvent_Finalizer));

            // Overchargers Plant #3: UltimateIceDoom (981)
            PatchSafe(typeof(UltimateIceDoom), nameof(UltimateIceDoom.AnimPortal), null,
                prefix: nameof(Patch_UltimateIceDoom_Enter),
                postfix: nameof(Patch_UltimateIceDoom_AnimPortal_Postfix),
                finalizer: nameof(Patch_UltimateIceDoom_Exit));
            PatchSafe(typeof(UltimateIceDoom), nameof(UltimateIceDoom.Explode), null,
                prefix: nameof(Patch_UltimateIceDoom_Enter),
                postfix: nameof(Patch_UltimateIceDoom_Explode_Postfix),
                finalizer: nameof(Patch_UltimateIceDoom_Exit));
            PatchSafe(typeof(UltimateIceDoom), nameof(UltimateIceDoom.ActionOnZombie), null,
                prefix: nameof(Patch_UltimateIceDoom_Enter),
                finalizer: nameof(Patch_UltimateIceDoom_Exit));

            // Overchargers Plant #4: UltimateHelmetGatling (985)
            PatchSafe(typeof(SuperSnowGatling), nameof(SuperSnowGatling.SuperShoot), new[] { typeof(float) },
                prefix: nameof(Patch_SuperSnowGatling_SuperShootTimer_Prefix));
            PatchSafe(typeof(SuperSnowGatling), nameof(SuperSnowGatling.SuperShoot),
                new[] { typeof(float), typeof(float), typeof(float), typeof(float), typeof(BulletMoveWay), typeof(int) },
                prefix: nameof(Patch_SuperSnowGatling_StormBullet_Prefix));

            // Overchargers Plant #5: UltimatePortalSniper (986)
            PatchSafe(typeof(PortalSniper), nameof(PortalSniper.OnPlantShoot), null,
                prefix: nameof(Patch_PortalSniper_OnPlantShoot_Prefix),
                postfix: nameof(Patch_PortalSniper_OnPlantShoot_Postfix));
            PatchSafe(typeof(PortalSniper), nameof(PortalSniper.Shoot1), null,
                prefix: nameof(Patch_PortalSniper_Shoot1_Prefix),
                finalizer: nameof(Patch_PortalSniper_Shoot1_Finalizer));
            PatchSafe(typeof(PortalSniper), nameof(PortalSniper.AttackZombie), null,
                prefix: nameof(Patch_PortalSniper_AttackZombie_Prefix),
                postfix: nameof(Patch_PortalSniper_AttackZombie_Postfix));

            // Shared Zombie.TakeDamage scaling for Overchargers, Cold Core (#6), & Lingering Attackers (#16)
            PatchSafe(typeof(Zombie), nameof(Zombie.TakeDamage), null,
                prefix: nameof(Patch_Zombie_TakeDamage_Prefix));

            // Global damage reduction hook for Cold Core (#6) Capstone (3/3)
            PatchSafe(typeof(Plant), nameof(Plant.TakeDamage), null,
                prefix: nameof(Patch_Plant_TakeDamage_Prefix));

            // Tactician Squad (#4) Capstone (20/20) TravelStore reroll top-up
            PatchSafe(typeof(TravelStore), nameof(TravelStore.Start), null,
                postfix: nameof(Patch_TravelStore_Start_Postfix));

            // Dynamic concrete BaseSynergyData subclass patches for all 18 expanded capstone milestones
            ExpandedMilestones.ApplyConcreteSynergyPatches(HarmonyInstance);
        }

        private void PatchSafe(Type targetType, string methodName, Type[]? paramTypes,
            string? prefix = null, string? postfix = null, string? finalizer = null)
        {
            try
            {
                var target = paramTypes == null
                    ? AccessTools.Method(targetType, methodName)
                    : AccessTools.Method(targetType, methodName, paramTypes);
                if (target == null)
                {
                    _log?.Warning($"[InvestmentAffinityExpanded] Skipped patch {targetType.Name}.{methodName} (method not found).");
                    return;
                }

                HarmonyMethod? pre = prefix != null ? new HarmonyMethod(typeof(InvestmentAffinityExpandedMod), prefix) : null;
                HarmonyMethod? post = postfix != null ? new HarmonyMethod(typeof(InvestmentAffinityExpandedMod), postfix) : null;
                HarmonyMethod? fin = finalizer != null ? new HarmonyMethod(typeof(InvestmentAffinityExpandedMod), finalizer) : null;
                HarmonyInstance.Patch(target, prefix: pre, postfix: post, finalizer: fin);
            }
            catch (Exception ex)
            {
                _log?.Warning($"[InvestmentAffinityExpanded] Failed patching {targetType.Name}.{methodName}: {ex.Message}");
            }
        }

        // =========================================================================
        // 1. SynergyManager Registration Postfix
        // =========================================================================

        private static void Patch_InitializePlantSynergies_Postfix(SynergyManager __instance)
        {
            if (!Enabled || !IsValid(__instance))
                return;

            try
            {
                ApplyAffinityRegistrations(__instance);
            }
            catch (Exception ex)
            {
                HandleException("syn_init", "InitializePlantSynergies", ex);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ApplyAffinityRegistrations(SynergyManager mgr)
        {
            int addedLinks = 0;
            int addedPlants = 0;

            var mappings = AffinityTable.ExistingAffinityMappings;
            for (int i = 0; i < mappings.Length; i++)
            {
                var m = mappings[i];
                if (!IsGroupEnabled(m.Group))
                    continue;

                var pt = (PlantType)m.PlantTypeId;
                bool plantHadAnyAdded = false;
                for (int s = 0; s < m.SynergyIds.Length; s++)
                {
                    var st = (SynergyType)m.SynergyIds[s];
                    if (AddIfMissing(mgr, pt, st))
                    {
                        addedLinks++;
                        plantHadAnyAdded = true;
                    }
                }
                if (plantHadAnyAdded)
                    addedPlants++;
            }

            int overchargersAdded = 0;
            if (EnableOverchargers)
            {
                OverchargersAffinity.EnsureSynergyDataRegistered();
                EnsureOverchargersManagerBuckets(mgr);

                var stOver = AffinityTable.OverchargersType;
                for (int i = 0; i < AffinityTable.OverchargersPlantIds.Length; i++)
                {
                    var pt = (PlantType)AffinityTable.OverchargersPlantIds[i];
                    if (AddIfMissing(mgr, pt, stOver))
                        overchargersAdded++;
                }

                // Double-ensure _allSynergies[19] contains all 5 plants in case AddPlantSynergy did not insert them
                EnsureOverchargersManagerBuckets(mgr);
            }

            LogOnce("syn_init_summary",
                $"[InvestmentAffinityExpanded] Registered +{addedLinks} affinity link(s) across {addedPlants} missing Odyssey plant(s), plus {overchargersAdded} plant(s) in #19 Overchargers.");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void EnsureOverchargersManagerBuckets(SynergyManager mgr)
        {
            if (!Enabled || !EnableOverchargers || !IsValid(mgr))
                return;

            var stOver = AffinityTable.OverchargersType;

            var activeDict = mgr._activeSynergies;
            if (activeDict != null && !activeDict.ContainsKey(stOver))
            {
                activeDict[stOver] = new Il2CppSystem.Collections.Generic.List<PlantType>();
            }

            var allDict = mgr._allSynergies;
            if (allDict != null)
            {
                if (!allDict.ContainsKey(stOver) || allDict[stOver] == null)
                {
                    allDict[stOver] = new Il2CppSystem.Collections.Generic.List<PlantType>();
                }
                var list = allDict[stOver];
                for (int i = 0; i < AffinityTable.OverchargersPlantIds.Length; i++)
                {
                    var pt = (PlantType)AffinityTable.OverchargersPlantIds[i];
                    if (!list.Contains(pt))
                        list.Add(pt);
                }
            }
        }

        private static bool _overchargersHiddenForUpdate;

        private static void Patch_UpdateActiveSynergies_Prefix(SynergyManager __instance, ref Il2CppSystem.Collections.Generic.List<PlantType> currentPlants)
        {
            _overchargersHiddenForUpdate = false;
            if (!Enabled || !IsValid(__instance))
                return;

            try
            {
                if (RequireSpUnlockForAffinity && currentPlants != null)
                {
                    currentPlants = FilterUnlockedSpPlants(currentPlants);
                }

                if (!EnableOverchargers)
                    return;

                OverchargersAffinity.EnsureSynergyDataRegistered();

                // Vanilla UpdateActiveSynergies clears/re-seeds _activeSynergies for enum values 1..18 only.
                // Temporarily hide #19 from _plantSynergies so vanilla runs cleanly without KeyNotFoundException,
                // then restore #19 and populate _activeSynergies[19] in Postfix.
                var plantSyn = __instance._plantSynergies;
                if (plantSyn != null)
                {
                    var stOver = AffinityTable.OverchargersType;
                    for (int i = 0; i < AffinityTable.OverchargersPlantIds.Length; i++)
                    {
                        var pt = (PlantType)AffinityTable.OverchargersPlantIds[i];
                        if (plantSyn.ContainsKey(pt))
                        {
                            var list = plantSyn[pt];
                            if (list != null)
                                list.Remove(stOver);
                        }
                    }
                    _overchargersHiddenForUpdate = true;
                }
            }
            catch (Exception ex)
            {
                HandleException("update_syn_pre", "UpdateActiveSynergies.Prefix", ex);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static Il2CppSystem.Collections.Generic.List<PlantType> FilterUnlockedSpPlants(Il2CppSystem.Collections.Generic.List<PlantType> input)
        {
            var filtered = new Il2CppSystem.Collections.Generic.List<PlantType>();

            for (int i = 0; i < input.Count; i++)
            {
                var pt = input[i];
                if (AffinityTable.TryGetRequiredSpAdvBuff(pt, out int reqBuff))
                {
                    if (!IsSpEvolutionUnlocked(reqBuff))
                        continue;
                }

                if (!filtered.Contains(pt))
                    filtered.Add(pt);
            }

            // Ensure SP pairs whose SP Evolution AdvBuff (7000..7004) IS unlocked are included
            var rules = AffinityTable.SpUnlockRules;
            for (int i = 0; i < rules.Length; i++)
            {
                var r = rules[i];
                if (!IsSpEvolutionUnlocked(r.SpAdvBuffId))
                    continue;

                var p1 = (PlantType)r.PrimaryPlantId;
                var p2 = (PlantType)r.SecondaryPlantId;
                if (!filtered.Contains(p1)) filtered.Add(p1);
                if (!filtered.Contains(p2)) filtered.Add(p2);
            }

            return filtered;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool IsSpEvolutionUnlocked(int spAdvBuffId)
        {
            var adv = (AdvBuff)spAdvBuffId;
            try
            {
                var tm = TravelMgr.Instance;
                if (IsValid(tm) && IsValid(tm!.data) && tm.data.advBuffs != null)
                {
                    return tm.data.advBuffs.Contains(adv);
                }
            }
            catch { }

            try
            {
                return Lawnf.TravelAdvanced(adv);
            }
            catch
            {
                return false;
            }
        }

        [HarmonyPriority(HarmonyLib.Priority.First)]
        private static void Patch_UpdateActiveSynergies_Postfix(SynergyManager __instance, Il2CppSystem.Collections.Generic.List<PlantType> currentPlants)
        {
            if (!Enabled || !IsValid(__instance))
                return;

            try
            {
                if (EnableOverchargers)
                {
                    RestoreOverchargersPlantLinks(__instance);
                    EnsureOverchargersManagerBuckets(__instance);

                    var activeDict = __instance._activeSynergies;
                    if (activeDict != null)
                    {
                        var stOver = AffinityTable.OverchargersType;
                        var activeList = activeDict[stOver];
                        if (activeList == null)
                        {
                            activeList = new Il2CppSystem.Collections.Generic.List<PlantType>();
                            activeDict[stOver] = activeList;
                        }
                        else
                        {
                            activeList.Clear();
                        }

                        if (currentPlants != null)
                        {
                            for (int i = 0; i < currentPlants.Count; i++)
                            {
                                var pt = currentPlants[i];
                                if (AffinityTable.IsOverchargersPlant(pt) && !activeList.Contains(pt))
                                    activeList.Add(pt);
                            }
                        }
                    }
                }

                ExpandedMilestones.RefreshActiveCapstoneCache(__instance);
            }
            catch (Exception ex)
            {
                HandleException("update_syn_post", "UpdateActiveSynergies.Postfix", ex);
            }
        }

        private static void Patch_UpdateActiveSynergies_Finalizer(SynergyManager __instance)
        {
            if (!_overchargersHiddenForUpdate || !IsValid(__instance))
                return;

            try
            {
                RestoreOverchargersPlantLinks(__instance);
            }
            catch { }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void RestoreOverchargersPlantLinks(SynergyManager mgr)
        {
            _overchargersHiddenForUpdate = false;
            var plantSyn = mgr._plantSynergies;
            if (plantSyn == null)
                return;

            var stOver = AffinityTable.OverchargersType;
            for (int i = 0; i < AffinityTable.OverchargersPlantIds.Length; i++)
            {
                var pt = (PlantType)AffinityTable.OverchargersPlantIds[i];
                if (!plantSyn.ContainsKey(pt) || plantSyn[pt] == null)
                {
                    plantSyn[pt] = new Il2CppSystem.Collections.Generic.List<SynergyType>();
                }
                var list = plantSyn[pt];
                if (!list.Contains(stOver))
                    list.Add(stOver);
            }
        }

        private static void Patch_GetAllSynergyTypes_Postfix(ref Il2CppSystem.Collections.Generic.List<SynergyType> __result)
        {
            if (!Enabled || !EnableOverchargers || __result == null)
                return;

            try
            {
                var stOver = AffinityTable.OverchargersType;
                if (!__result.Contains(stOver))
                    __result.Add(stOver);
            }
            catch (Exception ex)
            {
                HandleException("get_all_types", "GetAllSynergyTypes", ex);
            }
        }

        private static bool IsGroupEnabled(ExpansionGroup g) => g switch
        {
            ExpansionGroup.SpVariants => EnableSpVariants,
            ExpansionGroup.MissingSubSpecies => EnableMissingSubSpecies,
            ExpansionGroup.StrongUltimates => EnableStrongUltimates,
            ExpansionGroup.WeakUltimates => EnableWeakUltimates,
            _ => true
        };

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool AddIfMissing(SynergyManager mgr, PlantType pt, SynergyType st)
        {
            var existing = mgr.GetPlantSynergies(pt);
            if (existing != null)
            {
                for (int i = 0; i < existing.Count; i++)
                {
                    if (existing[i] == st)
                        return false;
                }
            }

            mgr.AddPlantSynergy(pt, st);
            return true;
        }

        // =========================================================================
        // 2. Vanilla UI Display Name Patches for (SynergyType)19 -> "Overchargers"
        // =========================================================================

        private static void Patch_SynergyDisplay_GetText_Postfix(ref string __result)
        {
            if (!Enabled || !EnableOverchargers || string.IsNullOrEmpty(__result))
                return;

            // Vanilla formats enum name via ToString(), producing "19(" or "19 (" for custom enum ID 19
            if (__result.Contains("19"))
            {
                __result = ReplaceCustomEnumLabel(__result);
            }
        }

        private static string ReplaceCustomEnumLabel(string text)
        {
            var lines = text.Split('\n');
            bool changed = false;
            for (int i = 0; i < lines.Length; i++)
            {
                string trimmed = lines[i].TrimStart();
                if (trimmed.StartsWith("19(", StringComparison.Ordinal) ||
                    trimmed.StartsWith("19 (", StringComparison.Ordinal) ||
                    trimmed.StartsWith("19（", StringComparison.Ordinal) ||
                    trimmed.StartsWith("<color", StringComparison.Ordinal) && trimmed.Contains(">19(", StringComparison.Ordinal))
                {
                    lines[i] = lines[i].Replace("19(", AffinityTable.OverchargersName + "(")
                                       .Replace("19 (", AffinityTable.OverchargersName + " (")
                                       .Replace("19（", AffinityTable.OverchargersName + "（");
                    changed = true;
                }
            }
            return changed ? string.Join("\n", lines) : text;
        }

        private static void Patch_SynergyNode_InitNode_Postfix(SynergyNode __instance)
        {
            if (!Enabled || !EnableOverchargers || !IsValid(__instance))
                return;

            try
            {
                if (__instance.synergyType == AffinityTable.OverchargersType && IsValid(__instance.synergyTitle))
                {
                    string cur = __instance.synergyTitle.text ?? "";
                    if (cur.Contains("19"))
                        __instance.synergyTitle.text = cur.Replace("19", AffinityTable.OverchargersName);
                }
            }
            catch (Exception ex)
            {
                HandleException("synnode", "SynergyNode.InitNode", ex);
            }
        }

        // =========================================================================
        // 4. Overchargers Per-Plant Gameplay Hooks
        // =========================================================================

        private static void Patch_UltimateCactus_StartShooting_Postfix(UltimateCactus __instance)
        {
            if (!Enabled || !EnableOverchargers) return;
            try { OverchargersAffinity.OnCactusStartShooting(__instance); }
            catch (Exception ex) { HandleException("cactus_start", "UltimateCactus.StartShooting", ex); }
        }

        private static void Patch_UltimateCactus_StopShooting_Postfix(UltimateCactus __instance)
        {
            if (!Enabled || !EnableOverchargers) return;
            try { OverchargersAffinity.OnCactusStopShooting(__instance); }
            catch (Exception ex) { HandleException("cactus_stop", "UltimateCactus.StopShooting", ex); }
        }

        private static void Patch_UltimateCactus_Shoot2_Postfix(UltimateCactus __instance, Bullet __result)
        {
            if (!Enabled || !EnableOverchargers) return;
            try { OverchargersAffinity.OnCactusShoot2Postfix(__instance, __result); }
            catch (Exception ex) { HandleException("cactus_shoot2", "UltimateCactus.Shoot2", ex); }
        }

        private static void Patch_UltimateCattail_AnimLaserUp_Postfix(UltimateCattail __instance)
        {
            if (!Enabled || !EnableOverchargers) return;
            try { OverchargersAffinity.OnCattailLaserUp(__instance); }
            catch (Exception ex) { HandleException("cattail_up", "UltimateCattail.AnimLaserUp", ex); }
        }

        private static void Patch_UltimateCattail_AnimLaserOver_Postfix(UltimateCattail __instance)
        {
            if (!Enabled || !EnableOverchargers) return;
            try { OverchargersAffinity.OnCattailLaserOver(__instance); }
            catch (Exception ex) { HandleException("cattail_over", "UltimateCattail.AnimLaserOver", ex); }
        }

        private static void Patch_UltimateCattail_AttributeEvent_Prefix()
        {
            if (Enabled && EnableOverchargers)
                OverchargersAffinity.EnterCattailAttributeEvent();
        }

        private static void Patch_UltimateCattail_AttributeEvent_Finalizer()
        {
            OverchargersAffinity.ExitCattailAttributeEvent();
        }

        private static void Patch_UltimateIceDoom_Enter()
        {
            if (Enabled && EnableOverchargers)
                OverchargersAffinity.EnterIceDoomAbility();
        }

        private static void Patch_UltimateIceDoom_Exit()
        {
            OverchargersAffinity.ExitIceDoomAbility();
        }

        private static void Patch_UltimateIceDoom_AnimPortal_Postfix(UltimateIceDoom __instance)
        {
            if (!Enabled || !EnableOverchargers) return;
            try { OverchargersAffinity.OnIceDoomAnimPortalPostfix(__instance); }
            catch (Exception ex) { HandleException("icedoom_portal", "UltimateIceDoom.AnimPortal", ex); }
        }

        private static void Patch_UltimateIceDoom_Explode_Postfix(UltimateIceDoom __instance, int theColumn, int theRow)
        {
            if (!Enabled || !EnableOverchargers) return;
            try { OverchargersAffinity.OnIceDoomExplodePostfix(__instance, theColumn, theRow); }
            catch (Exception ex) { HandleException("icedoom_explode", "UltimateIceDoom.Explode", ex); }
        }

        private static void Patch_SuperSnowGatling_SuperShootTimer_Prefix(SuperSnowGatling __instance, ref float timer)
        {
            if (!Enabled || !EnableOverchargers) return;
            try { OverchargersAffinity.OnHelmetGatlingSuperShootTimerPrefix(__instance, ref timer); }
            catch (Exception ex) { HandleException("gatling_timer", "SuperSnowGatling.SuperShoot(float)", ex); }
        }

        private static void Patch_SuperSnowGatling_StormBullet_Prefix(SuperSnowGatling __instance, ref int dmg)
        {
            if (!Enabled || !EnableOverchargers) return;
            try { OverchargersAffinity.OnHelmetGatlingStormBulletPrefix(__instance, ref dmg); }
            catch (Exception ex) { HandleException("gatling_dmg", "SuperSnowGatling.SuperShoot(storm)", ex); }
        }

        private static void Patch_PortalSniper_OnPlantShoot_Prefix(PortalSniper __instance, out int __state)
        {
            __state = -1;
            if (!Enabled || !EnableOverchargers) return;
            try { OverchargersAffinity.OnPortalSniperPlantShootPrefix(__instance, out __state); }
            catch (Exception ex) { HandleException("sniper_onshoot_pre", "PortalSniper.OnPlantShoot", ex); }
        }

        private static void Patch_PortalSniper_OnPlantShoot_Postfix(PortalSniper __instance, int __state)
        {
            if (!Enabled || !EnableOverchargers || __state <= 0) return;
            try { OverchargersAffinity.OnPortalSniperPlantShootPostfix(__instance, __state); }
            catch (Exception ex) { HandleException("sniper_onshoot_post", "PortalSniper.OnPlantShoot", ex); }
        }

        private static void Patch_PortalSniper_Shoot1_Prefix(PortalSniper __instance, out bool __state)
        {
            __state = false;
            if (!Enabled || !EnableOverchargers) return;
            try { OverchargersAffinity.OnPortalSniperShoot1Prefix(__instance, out __state); }
            catch (Exception ex) { HandleException("sniper_shoot1_pre", "PortalSniper.Shoot1", ex); }
        }

        private static void Patch_PortalSniper_Shoot1_Finalizer(bool __state)
        {
            OverchargersAffinity.OnPortalSniperShoot1Finalizer(__state);
        }

        private static void Patch_PortalSniper_AttackZombie_Prefix(PortalSniper __instance, ref int damage, out bool __state)
        {
            __state = false;
            if (!Enabled || !EnableOverchargers) return;
            try { OverchargersAffinity.OnPortalSniperAttackPrefix(__instance, ref damage, out __state); }
            catch (Exception ex) { HandleException("sniper_pre", "PortalSniper.AttackZombie", ex); }
        }

        private static void Patch_PortalSniper_AttackZombie_Postfix(PortalSniper __instance, Zombie zombie, int damage, DamageType theDamageType, bool __state)
        {
            if (!Enabled || !EnableOverchargers || !__state) return;
            try { OverchargersAffinity.OnPortalSniperAttackPostfix(__instance, zombie, damage, theDamageType, __state); }
            catch (Exception ex) { HandleException("sniper_post", "PortalSniper.AttackZombie", ex); }
        }

        private static void Patch_Zombie_TakeDamage_Prefix(ref int theDamage, PlantType reportType)
        {
            if (!Enabled) return;
            try
            {
                if (EnableOverchargers)
                    OverchargersAffinity.OnZombieTakeDamagePrefix(ref theDamage, reportType);

                if (EnableExpandedMilestones)
                {
                    ExpandedMilestones.OnZombieTakeDamagePrefix(ref theDamage, reportType);
                    ColdCoreAffinity.OnZombieTakeDamagePrefix(ref theDamage);
                }
            }
            catch (Exception ex) { HandleException("zombie_dmg", "Zombie.TakeDamage", ex); }
        }

        private static void Patch_Plant_TakeDamage_Prefix(ref int damage)
        {
            if (!Enabled || !EnableExpandedMilestones) return;
            try { ColdCoreAffinity.OnPlantTakeDamagePrefix(ref damage); }
            catch (Exception ex) { HandleException("plant_dmg", "Plant.TakeDamage", ex); }
        }

        private static void Patch_TravelStore_Start_Postfix(TravelStore __instance)
        {
            if (!Enabled || !EnableExpandedMilestones) return;
            try { ExpandedMilestones.OnTravelStoreStartPostfix(__instance); }
            catch (Exception ex) { HandleException("store_start", "TravelStore.Start", ex); }
        }
    }
}
