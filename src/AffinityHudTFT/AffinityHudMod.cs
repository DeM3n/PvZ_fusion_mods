#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(AffinityHudTFT.AffinityHudMod), "Affinity HUD TFT", "1.2.0", "DeM3n")]
[assembly: MelonGame("LanPiaoPiao", "PlantsVsZombiesRH")]

namespace AffinityHudTFT
{
    public class AffinityHudMod : MelonMod
    {
        private static MelonPreferences_Category? _cfg;
        private static MelonPreferences_Entry<bool>? _enabled;
        private static MelonPreferences_Entry<float>? _hudScale;
        private static MelonPreferences_Entry<float>? _offsetX;
        private static MelonPreferences_Entry<float>? _offsetY;
        private static MelonPreferences_Entry<bool>? _startCollapsed;
        private static MelonPreferences_Entry<bool>? _hideInactiveAffinities;
        private static MelonPreferences_Entry<bool>? _showZeroCountAffinities;
        private static MelonPreferences_Entry<bool>? _prismaticAnimation;
        private static MelonPreferences_Entry<bool>? _showPlantIconsInTooltip;
        private static MelonPreferences_Entry<int>? _maxVisibleRows;

        internal static bool IsEnabled => !_compatDisabled && (_enabled?.Value ?? true);
        internal static float HudScale => _hudScale?.Value ?? 1.0f;
        internal static float OffsetX => _offsetX?.Value ?? 14f;
        internal static float OffsetY => _offsetY?.Value ?? -125f;
        internal static bool StartCollapsed => _startCollapsed?.Value ?? false;
        internal static bool HideInactiveAffinities => _hideInactiveAffinities?.Value ?? false;
        internal static bool ShowZeroCountAffinities => _showZeroCountAffinities?.Value ?? false;
        internal static bool PrismaticAnimation => _prismaticAnimation?.Value ?? true;
        internal static bool ShowPlantIconsInTooltip => _showPlantIconsInTooltip?.Value ?? true;
        internal static int MaxVisibleRows => _maxVisibleRows?.Value ?? 10;

        private static bool _compatDisabled;
        private static readonly HashSet<string> _loggedOnce = new();
        internal static readonly AffinityHudController Controller = new();

        internal static void LogErrorOnce(string key, string message)
        {
            if (_loggedOnce.Add(key))
                MelonLogger.Error($"[AffinityHudTFT] {message}");
        }

        internal static bool IsFatalCompatException(Exception ex)
        {
            for (Exception? cur = ex; cur != null; cur = cur.InnerException)
            {
                if (cur is MissingMemberException or TypeLoadException or BadImageFormatException
                    or MethodAccessException or FieldAccessException)
                    return true;
            }
            return false;
        }

        internal static void HandleException(string key, string context, Exception ex)
        {
            if (IsFatalCompatException(ex))
            {
                _compatDisabled = true;
                LogErrorOnce($"compat_{key}", $"Disabled mod due to game version incompatibility in {context} ({ex.GetType().Name}): {ex.Message}");
                Controller.Dispose();
            }
            else
            {
                LogErrorOnce(key, $"{context} error: {ex.Message}");
            }
        }

        private void RunStartupSelfCheck()
        {
            string gameVer = "unknown";
            try { gameVer = Application.version; } catch { }

            int missing = 0;
            void CheckMethod(Type type, string methodName)
            {
                if (AccessTools.Method(type, methodName) == null)
                {
                    missing++;
                    MelonLogger.Error($"[AffinityHudTFT][COMPAT BROKEN] Missing method: {type.Name}.{methodName} (game v{gameVer})");
                }
            }

            CheckMethod(typeof(SynergyDisplay), nameof(SynergyDisplay.Start));
            CheckMethod(typeof(SynergyDisplay), nameof(SynergyDisplay.UpdateText));
            CheckMethod(typeof(SynergyDisplay), nameof(SynergyDisplay.OnPointerClick));
            CheckMethod(typeof(SynergyNode), nameof(SynergyNode.InitNode));
            CheckMethod(typeof(SynergyManager), nameof(SynergyManager.UpdateActiveSynergies));

            if (missing == 0)
                LoggerInstance.Msg($"AffinityHudTFT v1.2.0 initialized (Game v{gameVer}, all 5 hooks verified).");
            else
                LoggerInstance.Warning($"AffinityHudTFT v1.2.0 initialized with {missing} missing hook(s) on Game v{gameVer}.");
        }

        public override void OnInitializeMelon()
        {
            _cfg = MelonPreferences.CreateCategory("AffinityHudTFT", "Affinity HUD TFT");
            _enabled = _cfg.CreateEntry("Enabled", true, "Enable TFT-style Affinity HUD in Investment Mode");
            _hudScale = _cfg.CreateEntry("HudScale", 1.0f, "Overall HUD scale (0.5 - 2.0)");
            _offsetX = _cfg.CreateEntry("OffsetX", 14f, "Horizontal offset from left edge (1920x1080 Canvas pixels)");
            _offsetY = _cfg.CreateEntry("OffsetY", -125f, "Vertical offset from top edge (1920x1080 Canvas pixels, negative goes down)");
            _startCollapsed = _cfg.CreateEntry("StartCollapsed", false, "Start collapsed to compact hex rail");
            _hideInactiveAffinities = _cfg.CreateEntry("HideInactiveAffinities", false, "Hide affinities that have not reached their first threshold");
            _showZeroCountAffinities = _cfg.CreateEntry("ShowZeroCountAffinities", false, "Also show affinities with 0 unlocked plants");
            _prismaticAnimation = _cfg.CreateEntry("PrismaticAnimation", true, "Enable animated visual effects on Diamond and Imperial Jade affinities");
            _showPlantIconsInTooltip = _cfg.CreateEntry("ShowPlantIconsInTooltip", true, "Show mini plant icon grid inside the hover tooltip");
            _maxVisibleRows = _cfg.CreateEntry("MaxVisibleRows", 10, "Maximum number of affinity rows shown at once");

            RunStartupSelfCheck();
        }

        public override void OnSceneWasUnloaded(int buildIndex, string sceneName)
        {
            Controller.Dispose();
        }

        public override void OnUpdate()
        {
            if (!IsEnabled) return;

            try
            {
                Controller.Tick();
            }
            catch (Exception ex)
            {
                HandleException("on_update", "OnUpdate", ex);
            }
        }

        // =========================================================================
        // Harmony Patches
        // =========================================================================

        [HarmonyPatch(typeof(SynergyDisplay), nameof(SynergyDisplay.Start))]
        private static class Patch_SynergyDisplay_Start
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            private static void Postfix(SynergyDisplay __instance)
            {
                if (!IsEnabled || __instance == null) return;
                try
                {
                    Controller.Attach(__instance);
                }
                catch (Exception ex)
                {
                    HandleException("display_start", "SynergyDisplay.Start", ex);
                }
            }
        }

        [HarmonyPatch(typeof(SynergyDisplay), nameof(SynergyDisplay.UpdateText))]
        private static class Patch_SynergyDisplay_UpdateText
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            private static void Postfix(SynergyDisplay __instance)
            {
                if (!IsEnabled || __instance == null) return;
                try
                {
                    Controller.OnVanillaTextUpdated(__instance);
                }
                catch (Exception ex)
                {
                    HandleException("display_updatetext", "SynergyDisplay.UpdateText", ex);
                }
            }
        }

        [HarmonyPatch(typeof(SynergyManager), nameof(SynergyManager.UpdateActiveSynergies))]
        private static class Patch_SynergyManager_UpdateActiveSynergies
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            private static void Postfix()
            {
                if (!IsEnabled || !Controller.IsAlive) return;
                try
                {
                    Controller.Refresh();
                }
                catch (Exception ex)
                {
                    HandleException("mgr_update", "SynergyManager.UpdateActiveSynergies", ex);
                }
            }
        }

        [HarmonyPatch(typeof(SynergyNode), nameof(SynergyNode.InitNode))]
        private static class Patch_SynergyNode_InitNode
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            private static void Postfix(SynergyNode __instance)
            {
                if (!IsEnabled || __instance == null) return;
                try
                {
                    if (__instance.synergyTitle != null && !string.IsNullOrWhiteSpace(__instance.synergyTitle.text))
                        AffinityDataCollector.CacheName(__instance.synergyType, __instance.synergyTitle.text);
                }
                catch { }
            }
        }

        [HarmonyPatch(typeof(TravelSynergyMenu), nameof(TravelSynergyMenu.Awake))]
        private static class Patch_TravelSynergyMenu_Awake
        {
            [MethodImpl(MethodImplOptions.NoInlining)]
            private static void Postfix(TravelSynergyMenu __instance)
            {
                if (IsEnabled) Controller.TrackOpenSynergyMenu(__instance);
            }
        }
    }
}
