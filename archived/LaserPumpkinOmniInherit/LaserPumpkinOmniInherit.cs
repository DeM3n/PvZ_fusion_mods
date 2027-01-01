#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(PvZMod.LaserPumpkinOmniInheritMod), "LaserPumpkinOmniInherit", "1.2.3", "DeM3n")]
[assembly: MelonGame(null, null)]

namespace PvZMod
{
    /// <summary>
    /// Lets Laser Pumpkin (UltimatePumpkin) and Chaser Pumpkin (CherryUltimatePumpkin) inherit
    /// Omni Pumpkin's (IFVPumpkin / 多功能南瓜) two Odyssey modifiers:
    ///   1. 磁能科技 (Counts as 2 in Magnetic System): each Laser/Chaser Pumpkin adds +1 magnetCount.
    ///   2. 磁力护盾 (On-Entry Magnetic Shield): preserves old shield on Samer() conversion and grants
    ///      100 * magnetCount shield to connected magnetic plants when a Laser/Chaser Pumpkin enters.
    /// </summary>
    public class LaserPumpkinOmniInheritMod : MelonMod
    {
        private static MelonLogger.Instance? log;
        private static MelonPreferences_Entry<bool>? prefEnabled;
        private static MelonPreferences_Entry<bool>? prefIncludeChaser;
        private static MelonPreferences_Entry<bool>? prefInheritMagnetCount;
        private static MelonPreferences_Entry<bool>? prefPreserveShieldOnConvert;
        private static MelonPreferences_Entry<bool>? prefInheritOnEntryShield;
        private static MelonPreferences_Entry<int>? prefShieldPerMagnet;
        private static MelonPreferences_Entry<bool>? prefReapplyShieldOnNextRound;
        private static MelonPreferences_Entry<int>? prefMagnetBuffId;
        private static MelonPreferences_Entry<int>? prefShieldBuffId;

        private static bool buffsScanned;
        private static int? magnetCountBuffId;
        private static int? shieldBuffId;

        private static bool inMagnetUpdate;
        private static bool observedVanillaDouble;
        private static readonly Dictionary<IntPtr, (int vanilla, int boosted)> appliedMagnetCounts = new();

        private static readonly List<(Plant plant, IntPtr ptr, float readyAt)> pendingEntryShields = new();
        private static readonly HashSet<IntPtr> handledEntryPtrs = new();
        private static readonly HashSet<string> loggedOnce = new();
        private static readonly HashSet<string> loggedErrorsOnce = new();
        private static bool compatDisabled;

        private static List<(int col, int row, int shield)>? samerOmniSnapshots;
        private static HashSet<IntPtr>? samerExistingTargetPtrs;

        internal static bool Enabled => !compatDisabled && (prefEnabled?.Value ?? true);
        internal static bool IsValid(Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase? obj)
            => !ReferenceEquals(obj, null) && obj.Pointer != IntPtr.Zero;

        internal static bool IsTarget(PlantType t)
            => t == PlantType.UltimatePumpkin || ((prefIncludeChaser?.Value ?? true) && t == PlantType.CherryUltimatePumpkin);

        private static void LogOnce(string key, string msg)
        {
            if (loggedOnce.Add(key))
                log?.Msg(msg);
        }

        private static void LogErrorOnce(string key, string msg)
        {
            if (loggedErrorsOnce.Add(key))
                log?.Error($"[LaserPumpkinOmniInherit] {msg}");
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

        private static void HandleException(string key, string context, Exception ex)
        {
            if (IsFatalCompatException(ex))
            {
                compatDisabled = true;
                LogErrorOnce($"compat_{key}", $"Disabled mod due to game version incompatibility in {context} ({ex.GetType().Name}): {ex.Message}");
            }
            else
            {
                LogErrorOnce(key, $"{context} error: {ex.Message}");
            }
        }

        public override void OnInitializeMelon()
        {
            log = LoggerInstance;
            var cfg = MelonPreferences.CreateCategory("LaserPumpkinOmniInherit", "Laser Pumpkin Omni Inherit");
            prefEnabled = cfg.CreateEntry("Enabled", true, "Master switch");
            prefIncludeChaser = cfg.CreateEntry("IncludeChaserPumpkin", true, "Also apply to Chaser Pumpkin (CherryUltimatePumpkin)");
            prefInheritMagnetCount = cfg.CreateEntry("InheritMagnetSystemCount", true, "Laser/Chaser Pumpkins count as 2 in Magnetic System when Omni's modifier is active");
            prefPreserveShieldOnConvert = cfg.CreateEntry("PreserveShieldOnConversion", true, "Keep Omni Pumpkin's existing shield when converted by Samer()");
            prefInheritOnEntryShield = cfg.CreateEntry("InheritOnEntryShield", true, "Trigger Omni's on-entry Magnetic Shield (100 * magnetCount) when Laser/Chaser Pumpkin enters");
            prefShieldPerMagnet = cfg.CreateEntry("ShieldPerMagnetPlant", 100, "Shield per magnetic plant count on entry");
            prefReapplyShieldOnNextRound = cfg.CreateEntry("ReapplyShieldOnNextRound", false, "Also re-trigger on-entry shield on Board.StartNextRound");
            prefMagnetBuffId = cfg.CreateEntry("OmniMagnetCountBuffId", -1, "Override AdvBuff ID for count-as-2 (-1 = auto)");
            prefShieldBuffId = cfg.CreateEntry("OmniShieldBuffId", -1, "Override AdvBuff ID for shield (-1 = auto)");

            LoggerInstance.Msg("LaserPumpkinOmniInherit v1.2.3 initialized.");
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            buffsScanned = false;
            observedVanillaDouble = false;
            appliedMagnetCounts.Clear();
            pendingEntryShields.Clear();
            handledEntryPtrs.Clear();
            samerOmniSnapshots = null;
            samerExistingTargetPtrs = null;
            loggedOnce.Clear();
        }

        public override void OnUpdate()
        {
            if (compatDisabled || pendingEntryShields.Count == 0)
                return;

            try
            {
                OnUpdateCore();
            }
            catch (Exception ex)
            {
                HandleException("onupdate", "OnUpdate", ex);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void OnUpdateCore()
        {
            float now = Time.time;
            for (int i = pendingEntryShields.Count - 1; i >= 0; i--)
            {
                var (plant, ptr, readyAt) = pendingEntryShields[i];
                if (now < readyAt && now >= readyAt - 10f)
                    continue;

                pendingEntryShields.RemoveAt(i);
                if (IsValid(plant) && !plant.dying && !plant.waitingDestory)
                    GrantOnEntryShield(plant, "on_entry");
            }
        }

        // ---------------- AdvBuff discovery (IFVPumpkin = Omni Pumpkin) ----------------

        private static void EnsureOmniBuffsScanned()
        {
            if (buffsScanned)
                return;

            var dict = TravelMgr.AdvBuffData;
            if (dict == null || dict.Count == 0)
                return;

            buffsScanned = true;
            magnetCountBuffId = null;
            shieldBuffId = null;

            var found = new List<(int id, string desc)>();
            foreach (var kvp in dict)
            {
                var b = kvp.Value;
                if (!IsValid(b) || b.ShowType != PlantType.IFVPumpkin)
                    continue;

                int id = (int)kvp.Key;
                string desc = b.Description ?? "";
                if (string.IsNullOrWhiteSpace(desc) && IsValid(TravelMgr.Instance))
                {
                    try
                    {
                        var boxed = Il2CppSystem.Enum.ToObject(Il2CppInterop.Runtime.Il2CppType.Of<AdvBuff>(), id);
                        desc = TravelMgr.Instance.GetText(boxed) ?? "";
                    }
                    catch { }
                }

                desc = desc.Replace("\r", "").Replace("\n", " | ");
                found.Add((id, desc));
                log?.Msg($"Found IFVPumpkin AdvBuff #{id}: \"{desc}\"");
            }

            foreach (var (id, desc) in found)
            {
                if (desc.IndexOf("护盾", StringComparison.Ordinal) >= 0 ||
                    desc.IndexOf("shield", StringComparison.OrdinalIgnoreCase) >= 0)
                    shieldBuffId ??= id;
                else
                    magnetCountBuffId ??= id;
            }

            // If IFVPumpkin has 2 buffs and only one matched, the other is the remaining buff.
            if (found.Count == 2)
            {
                if (shieldBuffId != null && magnetCountBuffId == null)
                    magnetCountBuffId = found[0].id == shieldBuffId ? found[1].id : found[0].id;
                else if (magnetCountBuffId != null && shieldBuffId == null)
                    shieldBuffId = found[0].id == magnetCountBuffId ? found[1].id : found[0].id;
            }

            log?.Msg($"Classified IFVPumpkin modifiers -> MagnetCountBuffId={magnetCountBuffId?.ToString() ?? "?"}, ShieldBuffId={shieldBuffId?.ToString() ?? "?"}");
        }

        private static bool IsAdvBuffActive(int id)
        {
            if (Lawnf.TravelAdvanced((AdvBuff)id))
                return true;

            var list = TravelMgr.Instance?.data?.advBuffs;
            if (list != null)
            {
                for (int i = 0; i < list.Count; i++)
                    if ((int)list[i] == id)
                        return true;
            }
            return false;
        }

        private static bool IsMagnetCountBuffActive(int omniCount, int uniqueCount, int vanillaCount)
        {
            if (!(prefInheritMagnetCount?.Value ?? true))
                return false;

            if (omniCount > 0 && vanillaCount >= uniqueCount + omniCount)
                observedVanillaDouble = true;

            int cfgId = prefMagnetBuffId?.Value ?? -1;
            if (cfgId >= 0)
                return IsAdvBuffActive(cfgId);

            EnsureOmniBuffsScanned();
            if (magnetCountBuffId.HasValue && IsAdvBuffActive(magnetCountBuffId.Value))
                return true;

            return observedVanillaDouble;
        }

        private static bool IsShieldBuffActive()
        {
            if (!(prefInheritOnEntryShield?.Value ?? true) || (prefShieldPerMagnet?.Value ?? 100) <= 0)
                return false;

            int cfgId = prefShieldBuffId?.Value ?? -1;
            if (cfgId >= 0)
                return IsAdvBuffActive(cfgId);

            EnsureOmniBuffsScanned();
            return shieldBuffId.HasValue && IsAdvBuffActive(shieldBuffId.Value);
        }

        // ---------------- 1. Magnetic System "counts as 2" ----------------

        internal static void BeforeMagnetSystemUpdate()
        {
            if (compatDisabled || inMagnetUpdate || appliedMagnetCounts.Count == 0)
                return;

            try
            {
                BeforeMagnetSystemUpdateCore();
            }
            catch (Exception ex)
            {
                HandleException("before_mag", "BeforeMagnetSystemUpdate", ex);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void BeforeMagnetSystemUpdateCore()
        {
            if (MagnetSystem.plants == null)
                return;

            var plants = MagnetSystem.plants;
            for (int i = 0; i < plants.Count; i++)
            {
                var p = plants[i];
                if (IsValid(p) && appliedMagnetCounts.TryGetValue(p.Pointer, out var prev) && p.magnetCount == prev.boosted)
                    p.magnetCount = prev.vanilla;
            }
        }

        internal static void AfterMagnetSystemUpdate()
        {
            if (inMagnetUpdate || !Enabled || !(prefInheritMagnetCount?.Value ?? true))
                return;

            inMagnetUpdate = true;
            try
            {
                AfterMagnetSystemUpdateCore();
            }
            catch (Exception ex)
            {
                HandleException("after_mag", "AfterMagnetSystemUpdate", ex);
            }
            finally { inMagnetUpdate = false; }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void AfterMagnetSystemUpdateCore()
        {
            appliedMagnetCounts.Clear();
            var systems = MagnetSystem.systems;
            if (systems == null)
                return;

            for (int s = 0; s < systems.Count; s++)
            {
                var sys = systems[s];
                if (sys == null || sys.Count == 0)
                    continue;

                var unique = new List<Plant>(sys.Count);
                var seen = new HashSet<IntPtr>();
                int omniCount = 0, targetCount = 0;

                for (int i = 0; i < sys.Count; i++)
                {
                    var p = sys[i];
                    if (!IsValid(p) || !seen.Add(p.Pointer))
                        continue;
                    unique.Add(p);
                    if (p.thePlantType == PlantType.IFVPumpkin) omniCount++;
                    else if (IsTarget(p.thePlantType)) targetCount++;
                }

                if (targetCount == 0)
                    continue;

                int vanilla = unique[0].magnetCount;
                if (!IsMagnetCountBuffActive(omniCount, unique.Count, vanilla))
                    continue;

                // Skip if vanilla already counted targets as 2
                if (vanilla >= unique.Count + omniCount + targetCount)
                    continue;

                for (int i = 0; i < unique.Count; i++)
                {
                    var p = unique[i];
                    int oldVal = p.magnetCount;
                    int newVal = oldVal + targetCount;
                    p.UpdateMagnetCount(newVal);
                    if (p.magnetCount != newVal)
                        p.magnetCount = newVal;
                    appliedMagnetCounts[p.Pointer] = (oldVal, newVal);
                }

                LogOnce($"mag_{unique.Count}_{omniCount}_{targetCount}_{vanilla}",
                    $"MagnetSystem boost: unique={unique.Count}, omni={omniCount}, targets={targetCount} -> magnetCount {vanilla} -> {vanilla + targetCount}");
            }
        }

        internal static void RefreshMagnetSystem()
        {
            if (!Enabled || inMagnetUpdate)
                return;

            try
            {
                RefreshMagnetSystemCore();
            }
            catch (Exception ex)
            {
                HandleException("refresh_mag", "RefreshMagnetSystem", ex);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void RefreshMagnetSystemCore()
        {
            EnsureOmniBuffsScanned();
            if (IsValid(Board.Instance) && MagnetSystem.plants != null && MagnetSystem.plants.Count > 0)
                MagnetSystem.MagnetSystemUpdate();
        }

        // ---------------- 2. On-Entry Shield & Samer() Conversion ----------------

        internal static void QueueEntryShield(Plant plant)
        {
            if (!Enabled || !(prefInheritOnEntryShield?.Value ?? true))
                return;

            try
            {
                QueueEntryShieldCore(plant);
            }
            catch (Exception ex)
            {
                HandleException("queue_shield", "QueueEntryShield", ex);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void QueueEntryShieldCore(Plant plant)
        {
            if (!IsValid(plant) || !IsTarget(plant.thePlantType))
                return;

            if (handledEntryPtrs.Add(plant.Pointer))
                pendingEntryShields.Add((plant, plant.Pointer, Time.time + 0.05f));
        }

        private static void GrantOnEntryShield(Plant entering, string reason)
        {
            if (!IsShieldBuffActive())
                return;

            var recipients = new List<Plant>();
            var seen = new HashSet<IntPtr>();
            var connected = MagnetSystem.GetPlants(entering);
            if (connected != null)
            {
                for (int i = 0; i < connected.Count; i++)
                {
                    var p = connected[i];
                    if (IsValid(p) && !p.dying && !p.waitingDestory && seen.Add(p.Pointer))
                        recipients.Add(p);
                }
            }
            if (seen.Add(entering.Pointer))
                recipients.Add(entering);

            int magnetCount = entering.magnetCount > 0 ? entering.magnetCount : Math.Max(1, recipients.Count);
            int shield = (prefShieldPerMagnet?.Value ?? 100) * magnetCount;
            if (shield <= 0)
                return;

            for (int i = 0; i < recipients.Count; i++)
            {
                recipients[i].GetShield(shield);
                recipients[i].UpdateText();
            }

            log?.Msg($"Magnetic Shield ({reason}): {entering.thePlantType} granted +{shield} ({magnetCount} magnet) to {recipients.Count} plant(s).");
        }

        internal static void OnStartNextRound()
        {
            if (!Enabled || !(prefReapplyShieldOnNextRound?.Value ?? false))
                return;

            try
            {
                OnStartNextRoundCore();
            }
            catch (Exception ex)
            {
                HandleException("next_round", "OnStartNextRound", ex);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void OnStartNextRoundCore()
        {
            if (!IsShieldBuffActive())
                return;

            var plants = Board.Instance?.boardEntity?.plants;
            if (plants == null)
                return;

            for (int i = 0; i < plants.Count; i++)
            {
                var p = plants[i];
                if (IsValid(p) && !p.dying && !p.waitingDestory && IsTarget(p.thePlantType))
                    GrantOnEntryShield(p, "next_round");
            }
        }

        internal static void BeforeSamer()
        {
            if (!Enabled)
                return;

            try
            {
                BeforeSamerCore();
            }
            catch (Exception ex)
            {
                HandleException("before_samer", "BeforeSamer", ex);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void BeforeSamerCore()
        {
            var plants = Board.Instance?.boardEntity?.plants;
            if (plants == null)
                return;

            samerOmniSnapshots = new List<(int, int, int)>();
            samerExistingTargetPtrs = new HashSet<IntPtr>();

            for (int i = 0; i < plants.Count; i++)
            {
                var p = plants[i];
                if (!IsValid(p))
                    continue;
                if (IsTarget(p.thePlantType))
                    samerExistingTargetPtrs.Add(p.Pointer);
                else if (p.thePlantType == PlantType.IFVPumpkin)
                    samerOmniSnapshots.Add((p.thePlantColumn, p.thePlantRow, Math.Max(0, p.theShieldHealth)));
            }
        }

        internal static void AfterSamer()
        {
            if (!Enabled || samerOmniSnapshots == null || samerExistingTargetPtrs == null)
                return;

            try
            {
                AfterSamerCore();
            }
            catch (Exception ex)
            {
                samerOmniSnapshots = null;
                samerExistingTargetPtrs = null;
                HandleException("after_samer", "AfterSamer", ex);
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void AfterSamerCore()
        {
            if (samerOmniSnapshots == null || samerExistingTargetPtrs == null)
                return;

            var plants = Board.Instance?.boardEntity?.plants;
            if (plants == null)
                return;

            for (int i = 0; i < plants.Count; i++)
            {
                var p = plants[i];
                if (!IsValid(p) || !IsTarget(p.thePlantType) || samerExistingTargetPtrs.Contains(p.Pointer))
                    continue;

                foreach (var (col, row, oldShield) in samerOmniSnapshots)
                {
                    if (p.thePlantColumn != col || p.thePlantRow != row)
                        continue;

                    if ((prefPreserveShieldOnConvert?.Value ?? true) && oldShield > p.theShieldHealth)
                    {
                        p.GetShield(oldShield - p.theShieldHealth);
                        if (p.theShieldHealth < oldShield)
                            p.theShieldHealth = oldShield;
                        p.UpdateText();
                        log?.Msg($"Preserved {oldShield} shield onto converted {p.thePlantType} at ({col}, {row}).");
                    }

                    QueueEntryShield(p);
                    break;
                }
            }

            samerOmniSnapshots = null;
            samerExistingTargetPtrs = null;
        }
    }

    [HarmonyPatch(typeof(MagnetSystem), nameof(MagnetSystem.MagnetSystemUpdate))]
    internal static class MagnetSystemUpdatePatch
    {
        [HarmonyPrefix] private static void Prefix() => LaserPumpkinOmniInheritMod.BeforeMagnetSystemUpdate();
        [HarmonyPostfix] private static void Postfix() => LaserPumpkinOmniInheritMod.AfterMagnetSystemUpdate();
    }

    [HarmonyPatch(typeof(TravelMgr), nameof(TravelMgr.GetNormalBuff))]
    internal static class TravelMgrGetBuffPatch
    {
        [HarmonyPostfix] private static void Postfix() => LaserPumpkinOmniInheritMod.RefreshMagnetSystem();
    }

    [HarmonyPatch(typeof(TravelMgr), nameof(TravelMgr.RemoveNormalBuff))]
    internal static class TravelMgrRemoveBuffPatch
    {
        [HarmonyPostfix] private static void Postfix() => LaserPumpkinOmniInheritMod.RefreshMagnetSystem();
    }

    [HarmonyPatch(typeof(SuperPumpkin), nameof(SuperPumpkin.Start))]
    internal static class SuperPumpkinStartPatch
    {
        [HarmonyPostfix] private static void Postfix(SuperPumpkin __instance) => LaserPumpkinOmniInheritMod.QueueEntryShield(__instance);
    }

    [HarmonyPatch(typeof(UltimatePumpkin), nameof(UltimatePumpkin.Samer))]
    internal static class UltimatePumpkinSamerPatch
    {
        [HarmonyPrefix] private static void Prefix() => LaserPumpkinOmniInheritMod.BeforeSamer();
        [HarmonyPostfix] private static void Postfix() => LaserPumpkinOmniInheritMod.AfterSamer();
    }

    [HarmonyPatch(typeof(Board), nameof(Board.StartNextRound))]
    internal static class BoardStartNextRoundPatch
    {
        [HarmonyPostfix] private static void Postfix() => LaserPumpkinOmniInheritMod.OnStartNextRound();
    }
}
