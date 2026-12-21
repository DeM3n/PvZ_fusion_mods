#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(SynergyIconPreview.SynergyIconPreviewMod), "Synergy Icon Preview", "1.1.2", "DeM3n")]
[assembly: MelonGame("LanPiaoPiao", "PlantsVsZombiesRH")]

namespace SynergyIconPreview
{
    public class SynergyIconPreviewMod : MelonMod
    {
        private static MelonPreferences_Category? _cfg;
        private static MelonPreferences_Entry<bool>? _enabled;
        private static MelonPreferences_Entry<bool>? _dumpComboBuffIds;
        private static MelonPreferences_Entry<float>? _plantScale;
        private static MelonPreferences_Entry<float>? _offsetX;
        private static MelonPreferences_Entry<float>? _offsetY;

        internal static bool IsEnabled => !_compatDisabled && (_enabled?.Value ?? true);
        internal static bool DumpComboBuffIds => _dumpComboBuffIds?.Value ?? false;
        internal static float PlantScale => _plantScale?.Value ?? 0.65f;
        internal static float OffsetX => _offsetX?.Value ?? 0.72f;
        internal static float OffsetY => _offsetY?.Value ?? 0f;

        // Track extra spawned GameObjects (Left plant) per host UI component InstanceID so we always clean up cleanly
        internal static readonly Dictionary<int, GameObject> ExtraPreviews = new();

        // Verified AdvBuff integer IDs (3000..3010) -> (Left Plant, Right Plant)
        internal static readonly Dictionary<int, (PlantType Left, PlantType Right)> ExactIdPairs = new()
        {
            // 3000: Eternal Bulwark — Cherrizilla + Obsidian Tall-nut
            [3000] = (PlantType.UltimateChomper, PlantType.UltimateTallNut),
            // 3001: Magnetar + Helios Cabbage
            [3001] = (PlantType.UltimateStar, PlantType.UltimateCabbage),
            // 3002: Gatling Cherrybomber + Infernal Squashwood
            [3002] = (PlantType.UltimateGatling, PlantType.UltimateTorch),
            // 3003: Magnetar + Selene Cabbage
            [3003] = (PlantType.UltimateStar, PlantType.UltimateLunarCabbage),
            // 3004: Maelonstrom + Cosmo-pult
            [3004] = (PlantType.UltimateWinterMelon, PlantType.UltimateCorn),
            // 3005: Vulcannon + Epic Twin Inferno-nut
            [3005] = (PlantType.UltimateExplodeCannon, PlantType.UltimateJalaNut),
            // 3006: Cherrybomber Drone + Epic Gatling Frenzy-shroom
            [3006] = (PlantType.UltimateGatlingBlover, PlantType.GatlingDoomScaredy),
            // 3007: Photon Splitter + Atomheart Plantern
            [3007] = (PlantType.UltimateLanternSplit, PlantType.UltimatePlantern),
            // 3008: Litter-pult + SP Gatling Icicle-shroom
            [3008] = (PlantType.UltimateMelonPuff, PlantType.UltimateSnowGatlingPuff),
            // 3009: Doominator + Napalm-shroom
            [3009] = (PlantType.UltimateFume, PlantType.UltimateSpring),
            // 3010: Infernal Sparkwood + SP Phoenix Threepeater
            [3010] = (PlantType.UltimateStarTorch, PlantType.SuperThreePeater_sp),
        };

        private static bool _isApplyingDualPreview;
        private static bool _hasDumpedComboBuffs;
        private static bool _hasCheckedComboDrift;
        private static bool _compatDisabled;
        private static readonly HashSet<string> _loggedOnce = new();

        internal static void LogErrorOnce(string key, string message)
        {
            if (_loggedOnce.Add(key))
                MelonLogger.Error($"[SynergyIconPreview] {message}");
        }

        internal static void LogWarnOnce(string key, string message)
        {
            if (_loggedOnce.Add(key))
                MelonLogger.Warning($"[SynergyIconPreview] {message}");
        }

        internal static bool IsFatalCompatException(Exception ex)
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
                LogErrorOnce($"compat_{key}", $"Disabled mod due to game version incompatibility in {context} ({ex.GetType().Name}): {ex.Message}");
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
                    MelonLogger.Error($"[SynergyIconPreview][COMPAT BROKEN] Missing method: {type.Name}.{methodName} (game v{gameVer})");
                }
            }

            CheckMethod(typeof(TravelStoreWindow), nameof(TravelStoreWindow.SetType));
            CheckMethod(typeof(TravelStoreWindow), nameof(TravelStoreWindow.Clear));
            CheckMethod(typeof(AlmanacBuffMenu), nameof(AlmanacBuffMenu.InitComboBuffs));
            CheckMethod(typeof(AlmanacBuffMenu), nameof(AlmanacBuffMenu.OnCardClick));
            CheckMethod(typeof(TravelBuffOptionButton), nameof(TravelBuffOptionButton.SetBuff));
            CheckMethod(typeof(TravelBuffOptionButton), nameof(TravelBuffOptionButton.Clear));
            CheckMethod(typeof(TravelLookBuff), nameof(TravelLookBuff.SetBuff));
            CheckMethod(typeof(TravelLookBuff), nameof(TravelLookBuff.Clear));

            if (missing == 0)
                LoggerInstance.Msg($"SynergyIconPreview v1.1.2 initialized (Game v{gameVer}, {ExactIdPairs.Count} synergy pairs, all 8 hooks verified).");
            else
                LoggerInstance.Warning($"SynergyIconPreview v1.1.2 initialized with {missing} missing hook(s) on Game v{gameVer} — game update may have changed UI classes.");
        }

        public override void OnInitializeMelon()
        {
            _cfg = MelonPreferences.CreateCategory("SynergyIconPreview", "Synergy Icon Preview");
            _enabled = _cfg.CreateEntry("Enabled", true, "Enable dual-plant preview for Synergy Modifiers");
            _dumpComboBuffIds = _cfg.CreateEntry("DumpComboBuffIds", false, "Dump all Almanac Combo/Synergy AdvBuff IDs to UserData/SynergyComboBuffs_Dump.txt");
            _plantScale = _cfg.CreateEntry("PlantScale", 0.65f, "Scale multiplier for each of the two plants in the preview box");
            _offsetX = _cfg.CreateEntry("OffsetX", 0.72f, "Horizontal separation (in plant-scale units) between the two plants");
            _offsetY = _cfg.CreateEntry("OffsetY", 0.0f, "Vertical offset (in plant-scale units) for both plants");

            RunStartupSelfCheck();
        }

        internal static void CleanupExtra(int hostId)
        {
            if (ExtraPreviews.TryGetValue(hostId, out var extra))
            {
                if (extra != null)
                {
                    extra.SetActive(false);
                    UnityEngine.Object.Destroy(extra);
                }
                ExtraPreviews.Remove(hostId);
            }
        }

        internal static bool TryResolvePair(Il2CppSystem.Object? buffObj, out PlantType left, out PlantType right)
        {
            left = default;
            right = default;
            int? advId = TryGetAdvBuffId(buffObj);
            if (advId.HasValue && ExactIdPairs.TryGetValue(advId.Value, out var exact))
            {
                left = exact.Left;
                right = exact.Right;
                return true;
            }
            return false;
        }

        internal static int? TryGetAdvBuffId(Il2CppSystem.Object? buffObj)
        {
            if (buffObj == null) return null;
            try
            {
                var il2cppType = buffObj.GetIl2CppType();
                if (il2cppType != null && (il2cppType.Name == "AdvBuff" || il2cppType.FullName == "AdvBuff"))
                {
                    return (int)buffObj.Unbox<AdvBuff>();
                }
            }
            catch { }
            return null;
        }

        private static float MeasureWorldWidth(GameObject obj)
        {
            try
            {
                var renderers = obj.GetComponentsInChildren<SpriteRenderer>(true);
                if (renderers != null && renderers.Length > 0)
                {
                    bool hasBounds = false;
                    Bounds combined = default;
                    foreach (var r in renderers)
                    {
                        if (r == null || !r.enabled || r.sprite == null) continue;
                        if (!hasBounds)
                        {
                            combined = r.bounds;
                            hasBounds = true;
                        }
                        else
                        {
                            combined.Encapsulate(r.bounds);
                        }
                    }
                    if (hasBounds && combined.size.x > 0.001f)
                        return combined.size.x;
                }
            }
            catch { }
            return 0f;
        }

        internal static void PositionDualPlants(GameObject? leftObj, GameObject? rightObj, bool useAlmanacLocalScale = false)
        {
            float scale = PlantScale;

            // Scale both plants first so measured bounds reflect their final visual size
            float leftUnit = 1f;
            float rightUnit = 1f;
            if (leftObj != null)
            {
                var orig = leftObj.transform.localScale;
                leftUnit = Mathf.Max(1f, Mathf.Abs(orig.x));
                leftObj.transform.localScale = orig * scale;
            }
            if (rightObj != null)
            {
                var orig = rightObj.transform.localScale;
                rightUnit = Mathf.Max(1f, Mathf.Abs(orig.x));
                rightObj.transform.localScale = orig * scale;
            }

            // AlmanacBuffMenu already separates cleanly via localScale-based localPosition
            if (useAlmanacLocalScale)
            {
                if (leftObj != null)
                {
                    var t = leftObj.transform;
                    var p = t.localPosition;
                    t.localPosition = new Vector3(p.x - OffsetX * leftUnit, p.y + OffsetY * leftUnit, p.z - 0.01f);
                }
                if (rightObj != null)
                {
                    var t = rightObj.transform;
                    var p = t.localPosition;
                    t.localPosition = new Vector3(p.x + OffsetX * rightUnit, p.y + OffsetY * rightUnit, p.z + 0.01f);
                }
                return;
            }

            // In-game menus (TravelStoreWindow, TravelLookBuff, TravelBuffOptionButton):
            // Measure actual rendered world-space width so separation works identically regardless of Canvas/UI scale
            float wLeft = leftObj != null ? MeasureWorldWidth(leftObj) : 0f;
            float wRight = rightObj != null ? MeasureWorldWidth(rightObj) : 0f;
            float avgWorldWidth = (wLeft > 0f && wRight > 0f) ? (wLeft + wRight) * 0.5f : Mathf.Max(wLeft, wRight);

            if (avgWorldWidth > 0.001f)
            {
                // 0.35 of average plant width * (OffsetX / 0.72f) => clean side-by-side separation inside the grass box
                float worldShiftX = avgWorldWidth * 0.35f * (OffsetX / 0.72f);
                float worldShiftY = avgWorldWidth * 0.35f * (OffsetY / 0.72f);

                if (leftObj != null)
                {
                    var t = leftObj.transform;
                    var p = t.position;
                    t.position = new Vector3(p.x - worldShiftX, p.y + worldShiftY, p.z - 0.01f);
                }
                if (rightObj != null)
                {
                    var t = rightObj.transform;
                    var p = t.position;
                    t.position = new Vector3(p.x + worldShiftX, p.y + worldShiftY, p.z + 0.01f);
                }
            }
            else
            {
                // Fallback if no SpriteRenderers found
                if (leftObj != null)
                {
                    var t = leftObj.transform;
                    var p = t.localPosition;
                    t.localPosition = new Vector3(p.x - OffsetX * leftUnit, p.y + OffsetY * leftUnit, p.z - 0.01f);
                }
                if (rightObj != null)
                {
                    var t = rightObj.transform;
                    var p = t.localPosition;
                    t.localPosition = new Vector3(p.x + OffsetX * rightUnit, p.y + OffsetY * rightUnit, p.z + 0.01f);
                }
            }
        }

        internal static void CheckComboBuffDrift(AlmanacBuffMenu menu)
        {
            if (_hasCheckedComboDrift || menu.comboBuffs == null || menu.cardInfos == null) return;
            _hasCheckedComboDrift = true;

            try
            {
                var foundIds = new HashSet<int>();
                foreach (var card in menu.comboBuffs)
                {
                    if (card == null || !menu.cardInfos.ContainsKey(card)) continue;
                    var info = menu.cardInfos[card];
                    if (info == null) continue;

                    int? advId = TryGetAdvBuffId(info.buff);
                    if (!advId.HasValue) continue;

                    foundIds.Add(advId.Value);
                    if (!ExactIdPairs.ContainsKey(advId.Value))
                    {
                        string desc = (info.description ?? "").Replace("\r", "").Replace("\n", " | ");
                        LogWarnOnce($"new_synergy_{advId.Value}", $"[UPDATE DETECTED] Unmapped Synergy AdvBuff {advId.Value} found (ShowPlant={info.plantType}): {desc}");
                    }
                }

                if (foundIds.Count > 0)
                {
                    foreach (int expectedId in ExactIdPairs.Keys)
                    {
                        if (!foundIds.Contains(expectedId))
                            LogWarnOnce($"missing_synergy_{expectedId}", $"[COMPAT WARNING] Expected Synergy AdvBuff {expectedId} no longer present in Almanac comboBuffs.");
                    }
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("combo_drift_check", $"ComboBuff drift check failed: {ex.Message}");
            }
        }

        internal static void DumpComboBuffsToFile(AlmanacBuffMenu menu)
        {
            if (!DumpComboBuffIds || _hasDumpedComboBuffs) return;
            _hasDumpedComboBuffs = true;

            try
            {
                var sb = new StringBuilder();
                sb.AppendLine("=== AlmanacBuffMenu.comboBuffs Dump ===");
                sb.AppendLine($"Timestamp: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
                sb.AppendLine();

                int count = 0;
                if (menu.comboBuffs != null && menu.cardInfos != null)
                {
                    foreach (var card in menu.comboBuffs)
                    {
                        if (card == null || !menu.cardInfos.ContainsKey(card)) continue;
                        var info = menu.cardInfos[card];
                        if (info == null) continue;

                        int? advId = TryGetAdvBuffId(info.buff);
                        string idStr = advId.HasValue ? advId.Value.ToString() : (info.buff?.ToString() ?? "null");
                        string desc = (info.description ?? "").Replace("\r", "").Replace("\n", " | ");

                        string line = $"[AdvBuff {idStr}] ShowPlant={info.plantType} | Desc={desc}";
                        sb.AppendLine(line);
                        MelonLogger.Msg("[SynergyDump] " + line);
                        count++;
                    }
                }

                string userDataDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "UserData");
                Directory.CreateDirectory(userDataDir);
                string dumpPath = Path.Combine(userDataDir, "SynergyComboBuffs_Dump.txt");
                File.WriteAllText(dumpPath, sb.ToString(), new UTF8Encoding(false));

                MelonLogger.Msg($"[SynergyDump] Exported {count} combo buffs to: {dumpPath}");
            }
            catch (Exception ex)
            {
                MelonLogger.Warning($"[SynergyDump] Failed to dump combo buffs: {ex}");
            }
        }

        // =========================================================================
        // 1. Odyssey Shop: TravelStoreWindow (BaseWindow)
        // =========================================================================
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ApplyStoreDualPreviewCore(TravelStoreWindow instance, Il2CppSystem.Object buff)
        {
            int hostId = instance.GetInstanceID();
            CleanupExtra(hostId);

            if (!TryResolvePair(buff, out var left, out var right)) return;

            _isApplyingDualPreview = true;
            try
            {
                // Remove the default EndoFlame preview spawned by TravelStoreWindow.SetType
                // because BaseWindow.SetPlant does not destroy the existing `show` object.
                if (instance.show != null)
                {
                    instance.show.SetActive(false);
                    UnityEngine.Object.Destroy(instance.show);
                    instance.show = null;
                }

                var leftObj = instance.SetPlant(left);
                if (leftObj == null) return;

                instance.show = null;
                ExtraPreviews[hostId] = leftObj;

                var rightObj = instance.SetPlant(right);
                PositionDualPlants(leftObj, rightObj);
            }
            finally
            {
                _isApplyingDualPreview = false;
            }
        }

        [HarmonyPatch(typeof(TravelStoreWindow), nameof(TravelStoreWindow.Clear))]
        private static class Patch_TravelStoreWindow_Clear
        {
            private static void Prefix(TravelStoreWindow __instance)
            {
                if (__instance != null)
                    CleanupExtra(__instance.GetInstanceID());
            }
        }

        [HarmonyPatch(typeof(TravelStoreWindow), nameof(TravelStoreWindow.SetType))]
        private static class Patch_TravelStoreWindow_SetType
        {
            private static void Postfix(TravelStoreWindow __instance, Il2CppSystem.Object buff)
            {
                if (!IsEnabled || _isApplyingDualPreview || __instance == null) return;

                try
                {
                    ApplyStoreDualPreviewCore(__instance, buff);
                }
                catch (Exception ex)
                {
                    HandleException("store_settype", "TravelStoreWindow.SetType", ex);
                }
            }
        }

        // =========================================================================
        // 2. Almanac: AlmanacBuffMenu (InitComboBuffs dumper + OnCardClick preview)
        // =========================================================================
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void HandleAlmanacInitCore(AlmanacBuffMenu instance)
        {
            CheckComboBuffDrift(instance);
            DumpComboBuffsToFile(instance);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ApplyAlmanacDualPreviewCore(AlmanacBuffMenu instance, AlmanacCardUI card)
        {
            int hostId = instance.GetInstanceID();
            CleanupExtra(hostId);

            if (instance.cardInfos == null || !instance.cardInfos.ContainsKey(card)) return;
            var info = instance.cardInfos[card];
            if (info == null) return;

            if (!TryResolvePair(info.buff, out var left, out var right)) return;

            _isApplyingDualPreview = true;
            try
            {
                if (instance.tempShow != null)
                {
                    UnityEngine.Object.Destroy(instance.tempShow);
                    instance.tempShow = null;
                }

                instance.SetPlant(instance.axis, left);
                var leftObj = instance.tempShow;
                if (leftObj == null) return;

                instance.tempShow = null;
                ExtraPreviews[hostId] = leftObj;

                instance.SetPlant(instance.axis, right);
                var rightObj = instance.tempShow;

                PositionDualPlants(leftObj, rightObj, useAlmanacLocalScale: true);
            }
            finally
            {
                _isApplyingDualPreview = false;
            }
        }

        [HarmonyPatch(typeof(AlmanacBuffMenu), nameof(AlmanacBuffMenu.InitComboBuffs))]
        private static class Patch_AlmanacBuffMenu_InitComboBuffs
        {
            private static void Postfix(AlmanacBuffMenu __instance)
            {
                if (_compatDisabled || __instance == null) return;

                try
                {
                    HandleAlmanacInitCore(__instance);
                }
                catch (Exception ex)
                {
                    HandleException("almanac_init", "AlmanacBuffMenu.InitComboBuffs", ex);
                }
            }
        }

        [HarmonyPatch(typeof(AlmanacBuffMenu), nameof(AlmanacBuffMenu.OnCardClick))]
        private static class Patch_AlmanacBuffMenu_OnCardClick
        {
            private static void Postfix(AlmanacBuffMenu __instance, AlmanacCardUI card)
            {
                if (!IsEnabled || _isApplyingDualPreview || __instance == null || card == null) return;

                try
                {
                    ApplyAlmanacDualPreviewCore(__instance, card);
                }
                catch (Exception ex)
                {
                    HandleException("almanac_onclick", "AlmanacBuffMenu.OnCardClick", ex);
                }
            }
        }

        // =========================================================================
        // 3. In-game Pick Buff & Look Buff: TravelBuffOptionButton + TravelLookBuff
        // =========================================================================
        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ApplyDualOptionButtonCore(TravelBuffOptionButton instance, Il2CppSystem.Object? buff)
        {
            int hostId = instance.GetInstanceID();
            CleanupExtra(hostId);

            if (!TryResolvePair(buff, out var left, out var right)) return;

            _isApplyingDualPreview = true;
            try
            {
                if (instance.show != null)
                {
                    UnityEngine.Object.Destroy(instance.show);
                    instance.show = null;
                }

                instance.SetPlant(left);
                var leftObj = instance.show;
                if (leftObj == null) return;

                instance.show = null;
                ExtraPreviews[hostId] = leftObj;

                instance.SetPlant(right);
                var rightObj = instance.show;

                PositionDualPlants(leftObj, rightObj);
            }
            finally
            {
                _isApplyingDualPreview = false;
            }
        }

        private static void ApplyDualOptionButton(TravelBuffOptionButton? instance, Il2CppSystem.Object? buff)
        {
            if (!IsEnabled || _isApplyingDualPreview || instance == null) return;

            try
            {
                ApplyDualOptionButtonCore(instance, buff);
            }
            catch (Exception ex)
            {
                HandleException("opt_setbuff", "TravelBuffOptionButton.SetBuff", ex);
            }
        }

        [HarmonyPatch(typeof(TravelBuffOptionButton), nameof(TravelBuffOptionButton.Clear))]
        private static class Patch_TravelBuffOptionButton_Clear
        {
            private static void Prefix(TravelBuffOptionButton __instance)
            {
                if (__instance != null)
                    CleanupExtra(__instance.GetInstanceID());
            }
        }

        [HarmonyPatch(typeof(TravelBuffOptionButton), nameof(TravelBuffOptionButton.SetBuff))]
        private static class Patch_TravelBuffOptionButton_SetBuff
        {
            private static void Postfix(TravelBuffOptionButton __instance, Il2CppSystem.Object buff)
            {
                ApplyDualOptionButton(__instance, buff);
            }
        }

        // TravelLookBuff overrides SetBuff & Clear in Il2Cpp, so it must be patched explicitly
        [HarmonyPatch(typeof(TravelLookBuff), nameof(TravelLookBuff.Clear))]
        private static class Patch_TravelLookBuff_Clear
        {
            private static void Prefix(TravelLookBuff __instance)
            {
                if (__instance != null)
                    CleanupExtra(__instance.GetInstanceID());
            }
        }

        [HarmonyPatch(typeof(TravelLookBuff), nameof(TravelLookBuff.SetBuff))]
        private static class Patch_TravelLookBuff_SetBuff
        {
            private static void Postfix(TravelLookBuff __instance, Il2CppSystem.Object buff)
            {
                ApplyDualOptionButton(__instance, buff);
            }
        }
    }
}
