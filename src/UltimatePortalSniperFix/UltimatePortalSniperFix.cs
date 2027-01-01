#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(UltimatePortalSniperFix.UltimatePortalSniperFixMod), "UltimatePortalSniperFix", "1.0.1", "DeM3n")]
[assembly: MelonGame(null, null)]

namespace UltimatePortalSniperFix
{
    /// <summary>
    /// Fixes & QoL enhancements for UltimatePortalSniper (PortalSniper, PlantType 986):
    ///   1. Option 2A - Smart Retargeting for the 8-shot coordinated 6-hit combo:
    ///      - Retargets before Shoot1 if targetZombie died/became null during the ~0.233s windup.
    ///      - Completes all 6 hits when a target dies mid-volley by retargeting live zombies
    ///        (preserving attackCount progression & 1,000,000 MaxDamage headshots + UltiBuff 50/51).
    ///   2. Proposal 1 - Zero-Damage & I-Frame Stasis Guard:
    ///      - Prevents SetPortaled (and clears EffectType.Portal) when a zombie is in an I-frame
    ///        animation state (e.g. Paper_losePaper) or took 0 real damage, eliminating perma-stasis soft-locks.
    ///   3. Proposal 2 - Temporary I-Frame Target Skipping:
    ///      - PortalSniper skips I-framed zombies (and zombies that just took 0 damage for 1.5s)
    ///        during SearchUniqueZombie / SearchZombie and mid-combo AttackZombie retargeting.
    ///   4. Built-in debug logger (console + fix_test.log) for easy runtime verification.
    /// </summary>
    public class UltimatePortalSniperFixMod : MelonMod
    {
        private const int ComboHitTarget = 6;
        private const int HeadshotDamage = 1000000;
        private const string DefaultLogFilePath = @"UserData\UltimatePortalSniperFix.log";

        private static MelonLogger.Instance? _log;
        private static MelonPreferences_Entry<bool>? _prefEnabled;
        private static MelonPreferences_Entry<bool>? _prefSmartRetarget;
        private static MelonPreferences_Entry<bool>? _prefIFrameStasisGuard;
        private static MelonPreferences_Entry<bool>? _prefIFrameTargetSkip;
        private static MelonPreferences_Entry<float>? _prefIFrameSkipSeconds;
        private static MelonPreferences_Entry<bool>? _prefDebugLog;
        private static MelonPreferences_Entry<bool>? _prefDebugLogFile;

        private static bool _compatDisabled;
        private static readonly HashSet<string> _loggedOnce = new();

        // Armed 6-hit combos per PortalSniper instance (armed when attributeCount wraps >0 -> 0 in OnPlantShoot)
        private static readonly Dictionary<IntPtr, (int Count, float ExpireAt)> _armedCombos = new();

        // Temporary skip window for zombies that just took 0 real damage (hidden/unknown I-frames),
        // storing the status at mark time so skip clears immediately when the zombie exits that status.
        private static readonly Dictionary<IntPtr, (float Until, ZombieStatus MarkedStatus)> _iframeSkipUntil = new();

        // Rate-limiter for skip log spam (max 1 log per zombie per 1.0s)
        private static readonly Dictionary<IntPtr, float> _lastSkipLogAt = new();

        // Re-entrancy / context stacks
        private static int _comboShootDepth;
        private static int _comboHitsLanded;
        private static int _inModCompletionDepth;
        private static int _inPortalSniperAttackDepth;
        private static IntPtr _currentAttackZombiePtr;
        private static float _currentAttackBeforeHp;
        private static bool _currentAttackTakeDamageSeen;
        private static int _inCustomSearchDepth;

        private static PropertyInfo? _zombieColProp;
        private static bool _zombieColPropResolved;

        internal static bool Enabled => !_compatDisabled && (_prefEnabled?.Value ?? true);
        internal static bool EnableSmartRetarget => _prefSmartRetarget?.Value ?? true;
        internal static bool EnableIFrameStasisGuard => _prefIFrameStasisGuard?.Value ?? true;
        internal static bool EnableIFrameTargetSkip => _prefIFrameTargetSkip?.Value ?? true;
        internal static float IFrameSkipSeconds => Math.Clamp(_prefIFrameSkipSeconds?.Value ?? 1.5f, 0.25f, 5.0f);
        internal static bool DebugLog => _prefDebugLog?.Value ?? false;
        internal static bool DebugLogFile => _prefDebugLogFile?.Value ?? false;

        private struct AttackContextState
        {
            public bool Tracked;
            public bool Skipped;
            public Zombie? Target;
            public float BeforeAllHp;
            public ZombieStatus BeforeStatus;
            public bool HadPortalBefore;
            public IntPtr PrevZombiePtr;
            public float PrevBeforeHp;
            public bool PrevTakeDamageSeen;
        }

        private struct Shoot1State
        {
            public bool IsArmedCombo;
            public int BeforeAttackCount;
        }

        public override void OnInitializeMelon()
        {
            _log = LoggerInstance;

            var cfg = MelonPreferences.CreateCategory("UltimatePortalSniperFix", "UltimatePortalSniper Fixes & QoL");
            _prefEnabled           = cfg.CreateEntry("Enabled", true, "Master switch");
            _prefSmartRetarget     = cfg.CreateEntry("EnableComboSmartRetarget", true, "Option 2A: Retarget dead/null/I-framed zombies so the 8-shot combo completes all 6 hits");
            _prefIFrameStasisGuard = cfg.CreateEntry("EnableIFrameStasisGuard", true, "Proposal 1: Block/remove Portal stasis on I-framed zombies or 0-damage hits to prevent soft-locks");
            _prefIFrameTargetSkip  = cfg.CreateEntry("EnableIFrameTargetSkip", true, "Proposal 2: Skip I-framed zombies during PortalSniper targeting so shots & headshots are not wasted");
            _prefIFrameSkipSeconds = cfg.CreateEntry("IFrameSkipSeconds", 1.5f, "Seconds to skip a zombie after it takes 0 real damage from PortalSniper");
            _prefDebugLog          = cfg.CreateEntry("DebugLog", false, "Log PortalSniper combo retargets, I-frame blocks, and skips to MelonLoader console");
            _prefDebugLogFile      = cfg.CreateEntry("DebugLogFile", false, "Also write debug logs to UserData\\UltimatePortalSniperFix.log");

            if (DebugLogFile)
            {
                try
                {
                    string? dir = Path.GetDirectoryName(DefaultLogFilePath);
                    if (!string.IsNullOrEmpty(dir))
                        Directory.CreateDirectory(dir);
                    File.WriteAllText(DefaultLogFilePath,
                        $"=== UltimatePortalSniperFix v1.0.1 started at {DateTime.Now:yyyy-MM-dd HH:mm:ss} ==={Environment.NewLine}");
                }
                catch { }
            }

            RunStartupSelfCheck();
            ApplyPatches();

            WriteDebug($"UltimatePortalSniperFix v1.0.1 initialized (Retarget={EnableSmartRetarget}, StasisGuard={EnableIFrameStasisGuard}, TargetSkip={EnableIFrameTargetSkip}, SkipSec={IFrameSkipSeconds:0.0}s).");
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            ResetRuntimeState();
        }

        private static void ResetRuntimeState()
        {
            _armedCombos.Clear();
            _iframeSkipUntil.Clear();
            _lastSkipLogAt.Clear();
            _comboShootDepth = 0;
            _comboHitsLanded = 0;
            _inModCompletionDepth = 0;
            _inPortalSniperAttackDepth = 0;
            _currentAttackZombiePtr = IntPtr.Zero;
            _currentAttackBeforeHp = 0f;
            _currentAttackTakeDamageSeen = false;
            _inCustomSearchDepth = 0;
        }

        private static bool IsValid(Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase? obj)
            => !ReferenceEquals(obj, null) && obj.Pointer != IntPtr.Zero;

        private static bool IsUnityAlive(UnityEngine.Object? obj)
        {
            if (!IsValid(obj)) return false;
            try { return obj != null; }
            catch { return false; }
        }

        private static string ShortPtr(IntPtr ptr)
            => (ptr.ToInt64() & 0xFFFF).ToString("X4");

        private static string DescribePlant(Plant? p)
        {
            if (!IsValid(p)) return "null";
            try { return $"{p!.thePlantType}@{ShortPtr(p.Pointer)}[c{p.thePlantColumn},r{p.thePlantRow}]"; }
            catch { return $"Plant@{ShortPtr(p!.Pointer)}"; }
        }

        private static string DescribeZombie(Zombie? z)
        {
            if (!IsValid(z)) return "null";
            try
            {
                float allHp = GetCombinedHealth(z!);
                return $"{z!.theZombieType}@{ShortPtr(z.Pointer)}[r{z.theZombieRow},hp={z.theHealth:0},allHp={allHp:0},dying={z.beforeDying},st={z.theStatus}]";
            }
            catch { return $"Zombie@{ShortPtr(z!.Pointer)}"; }
        }

        private static void WriteDebug(string msg)
        {
            if (!DebugLog && !DebugLogFile)
                return;

            string line = $"[{Time.time:0.000}] [PortalSniperFix] {msg}";
            if (DebugLog)
                _log?.Msg(line);

            if (DebugLogFile)
            {
                try
                {
                    string? dir = Path.GetDirectoryName(DefaultLogFilePath);
                    if (!string.IsNullOrEmpty(dir))
                        Directory.CreateDirectory(dir);
                    File.AppendAllText(DefaultLogFilePath, line + Environment.NewLine);
                }
                catch { }
            }
        }

        private static void LogErrorOnce(string key, string msg)
        {
            if (_loggedOnce.Add(key))
                _log?.Error($"[UltimatePortalSniperFix] {msg}");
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
                _compatDisabled = true;
                LogErrorOnce($"compat_{key}", $"Disabled mod due to game incompatibility in {context} ({ex.GetType().Name}): {ex.Message}");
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
            void Check(Type type, string methodName)
            {
                if (AccessTools.Method(type, methodName) == null)
                {
                    missing++;
                    _log?.Warning($"[UltimatePortalSniperFix][COMPAT] Missing symbol: {type.Name}.{methodName} (Game v{gameVer})");
                }
            }

            Check(typeof(PortalSniper), nameof(PortalSniper.OnPlantShoot));
            Check(typeof(PortalSniper), nameof(PortalSniper.Shoot1));
            Check(typeof(PortalSniper), nameof(PortalSniper.AttackZombie));
            Check(typeof(SniperPea), nameof(SniperPea.SearchZombie));
            Check(typeof(SniperPea), nameof(SniperPea.SearchUniqueZombie));
            Check(typeof(Zombie), nameof(Zombie.SetPortaled));
            Check(typeof(Zombie), nameof(Zombie.TakeDamage));
            Check(typeof(Entity), nameof(Entity.HasBuff));
            Check(typeof(Entity), nameof(Entity.RemoveBuff));
            Check(typeof(Lawnf), nameof(Lawnf.TravelUltimate));

            if (missing == 0)
                _log?.Msg($"[UltimatePortalSniperFix] Startup self-check passed (Game v{gameVer}, all 10 symbols verified).");
            else
                _log?.Warning($"[UltimatePortalSniperFix] Startup self-check found {missing} missing symbol(s) on Game v{gameVer}.");
        }

        private void ApplyPatches()
        {
            PatchSafe(typeof(PortalSniper), nameof(PortalSniper.OnPlantShoot),
                prefix: nameof(Prefix_OnPlantShoot),
                postfix: nameof(Postfix_OnPlantShoot));

            PatchSafe(typeof(PortalSniper), nameof(PortalSniper.Shoot1),
                prefix: nameof(Prefix_Shoot1),
                postfix: nameof(Postfix_Shoot1),
                finalizer: nameof(Finalizer_Shoot1));

            PatchSafe(typeof(PortalSniper), nameof(PortalSniper.AttackZombie),
                prefix: nameof(Prefix_AttackZombie),
                postfix: nameof(Postfix_AttackZombie),
                finalizer: nameof(Finalizer_AttackZombie));

            PatchSafe(typeof(Zombie), nameof(Zombie.SetPortaled),
                prefix: nameof(Prefix_ZombieSetPortaled));

            PatchSafe(typeof(Zombie), nameof(Zombie.TakeDamage),
                prefix: nameof(Prefix_ZombieTakeDamage));

            PatchSafe(typeof(SniperPea), nameof(SniperPea.SearchUniqueZombie),
                postfix: nameof(Postfix_SearchUniqueZombie));

            PatchSafe(typeof(SniperPea), nameof(SniperPea.SearchZombie),
                postfix: nameof(Postfix_SearchZombie));
        }

        private void PatchSafe(Type type, string methodName, string? prefix = null, string? postfix = null, string? finalizer = null)
        {
            try
            {
                var target = AccessTools.Method(type, methodName);
                if (target == null)
                {
                    _log?.Error($"[UltimatePortalSniperFix] Missing method {type.Name}.{methodName}");
                    return;
                }

                HarmonyInstance.Patch(
                    target,
                    prefix: prefix != null ? new HarmonyMethod(typeof(UltimatePortalSniperFixMod), prefix) : null,
                    postfix: postfix != null ? new HarmonyMethod(typeof(UltimatePortalSniperFixMod), postfix) : null,
                    finalizer: finalizer != null ? new HarmonyMethod(typeof(UltimatePortalSniperFixMod), finalizer) : null);
            }
            catch (Exception ex)
            {
                HandleException($"patch_{type.Name}_{methodName}", $"Patch {type.Name}.{methodName}", ex);
            }
        }

        // =========================================================================
        // Helpers: Health, I-Frame classification, Target validation & search
        // =========================================================================

        private static float GetCombinedHealth(Zombie z)
        {
            if (!IsValid(z)) return 0f;
            float hp = Math.Max(0f, z.theHealth);
            float a1 = Math.Max(0f, z.theFirstArmorHealth);
            float a2 = Math.Max(0f, z.theSecondArmorHealth);
            return hp + a1 + a2;
        }

        private static bool IsKnownIFrameStatus(ZombieStatus st)
        {
            return st switch
            {
                ZombieStatus.Paper_losePaper => true,
                ZombieStatus.Miner_digging => true,
                ZombieStatus.Miner_rising => true,
                ZombieStatus.Pol_jump => true,
                ZombieStatus.Dolphinrider_jump => true,
                ZombieStatus.Polo_jump => true,
                ZombieStatus.Polo_bigJump => true,
                ZombieStatus.SnowMonster_jump => true,
                ZombieStatus.HorseBoss_jump => true,
                ZombieStatus.Imp_fly => true,
                ZombieStatus.Imp_Land => true,
                ZombieStatus.Bungi_wating => true,
                ZombieStatus.Bungi_down => true,
                ZombieStatus.Bungi_up => true,
                ZombieStatus.Legion_fall => true,
                ZombieStatus.Legion_summon => true,
                ZombieStatus.Legion_bigSummon => true,
                ZombieStatus.Spider_raising => true,
                ZombieStatus.Raised => true,
                ZombieStatus.HorseBoss_enter => true,
                ZombieStatus.HorseBoss_summon => true,
                _ => false
            };
        }

        private static bool IsInTempIFrameSkip(Zombie z)
        {
            if (!IsValid(z)) return false;
            IntPtr zombiePtr = z.Pointer;
            if (!_iframeSkipUntil.TryGetValue(zombiePtr, out var entry))
                return false;

            if (Time.time >= entry.Until)
            {
                _iframeSkipUntil.Remove(zombiePtr);
                return false;
            }

            // Early exit: if the zombie transitioned to a different non-I-frame status (e.g. Default -> Paper_angry),
            // clear the temporary skip immediately so PortalSniper can resume attacking without waiting out 1.5s.
            ZombieStatus current = z.theStatus;
            if (current != entry.MarkedStatus && !IsKnownIFrameStatus(current))
            {
                _iframeSkipUntil.Remove(zombiePtr);
                WriteDebug($"[IFrameGuard] Cleared early skip on {DescribeZombie(z)} (status exited {entry.MarkedStatus}->{current})");
                return false;
            }

            return true;
        }

        private static bool ShouldSkipIFrameTarget(Zombie? z)
        {
            if (!IsValid(z)) return false;
            if (IsKnownIFrameStatus(z!.theStatus))
            {
                // If another plant (e.g. StarSniper) broke armor while an older 4s Portal stasis was still active,
                // clear EffectType.Portal right away so the zombie isn't stuck waiting out the old stasis in Paper_losePaper.
                if (EnableIFrameStasisGuard)
                    TryRemovePortalBuff(z, $"pre-existing Portal cleared while in {z.theStatus}");
                return true;
            }
            return IsInTempIFrameSkip(z);
        }

        private static void MarkTempIFrameSkip(Zombie z, string reason)
        {
            if (!IsValid(z)) return;
            float dur = IFrameSkipSeconds;
            ZombieStatus st = z.theStatus;
            _iframeSkipUntil[z.Pointer] = (Time.time + dur, st);
            WriteDebug($"[IFrameGuard] Marked {DescribeZombie(z)} skipped for {dur:0.0}s (markedStatus={st}, {reason})");
        }

        private static void TryRemovePortalBuff(Zombie z, string reason)
        {
            if (!IsValid(z)) return;
            try
            {
                if (z.HasBuff(EffectType.Portal))
                {
                    z.RemoveBuff(EffectType.Portal);
                    WriteDebug($"[IFrameGuard] Removed EffectType.Portal from {DescribeZombie(z)} ({reason})");
                }
            }
            catch (Exception ex)
            {
                HandleException("remove_portal", "Entity.RemoveBuff(Portal)", ex);
            }
        }

        private static void LogSkipRateLimited(PortalSniper sniper, Zombie z, string source)
        {
            if (!DebugLog && !DebugLogFile) return;
            float now = Time.time;
            if (_lastSkipLogAt.TryGetValue(z.Pointer, out float last) && now - last < 1.0f)
                return;

            _lastSkipLogAt[z.Pointer] = now;
            WriteDebug($"[TargetSkip:{source}] {DescribePlant(sniper)} skipped I-framed {DescribeZombie(z)}");
        }

        private static bool IsZombieStrikeable(Zombie? z, bool respectIFrameSkip)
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

                if (respectIFrameSkip && EnableIFrameTargetSkip && ShouldSkipIFrameTarget(z))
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

        private static Zombie? FindBestTarget(PortalSniper sniper, IntPtr excludePtr = default)
        {
            if (!IsValid(sniper))
                return null;

            // 1. Try vanilla SearchZombie first (respects SearchUniqueZombie & SearchZombie postfixes)
            if (_inCustomSearchDepth == 0)
            {
                _inCustomSearchDepth++;
                try
                {
                    var go = sniper.SearchZombie();
                    if (IsUnityAlive(go))
                    {
                        var z = go.GetComponent<Zombie>();
                        if (IsZombieStrikeable(z, respectIFrameSkip: true) && z!.Pointer != excludePtr)
                            return z;
                    }
                }
                catch { }
                finally
                {
                    _inCustomSearchDepth--;
                }
            }

            // 2. Fallback scan of Board.Instance.zombieArray (closest to house = smallest X)
            try
            {
                var board = Board.Instance;
                if (!IsValid(board)) return null;
                var list = board.zombieArray;
                if (list == null) return null;

                Zombie? best = null;
                float bestX = float.MaxValue;

                int count = list.Count;
                for (int i = 0; i < count; i++)
                {
                    var z = list[i];
                    if (!IsZombieStrikeable(z, respectIFrameSkip: true))
                        continue;
                    if (z!.Pointer == excludePtr)
                        continue;

                    // Prefer zombies that vanilla SearchUniqueZombie also accepts
                    bool accepted = true;
                    if (_inCustomSearchDepth == 0)
                    {
                        _inCustomSearchDepth++;
                        try { accepted = sniper.SearchUniqueZombie(z); }
                        catch { accepted = true; }
                        finally { _inCustomSearchDepth--; }
                    }
                    if (!accepted)
                        continue;

                    float x = z.transform.position.x;
                    if (x < bestX)
                    {
                        bestX = x;
                        best = z;
                    }
                }

                return best;
            }
            catch
            {
                return null;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool HasUltiBuff(int buffId)
        {
            try { return Lawnf.TravelUltimate((UltiBuff)buffId); }
            catch { return false; }
        }

        private static bool IsPortalSniper(Plant? p)
            => IsValid(p) && p!.thePlantType == PlantType.UltimatePortalSniper;

        // =========================================================================
        // Harmony Patches
        // =========================================================================

        private static void Prefix_OnPlantShoot(PortalSniper __instance, out int __state)
        {
            __state = -1;
            if (!Enabled || !IsPortalSniper(__instance))
                return;

            try { __state = __instance.attributeCount; }
            catch (Exception ex) { HandleException("onplantshoot_pre", "PortalSniper.OnPlantShoot", ex); }
        }

        private static void Postfix_OnPlantShoot(PortalSniper __instance, Il2CppSystem.Object obj, int __state)
        {
            if (!Enabled || __state < 0 || !IsPortalSniper(__instance))
                return;

            try
            {
                int after = __instance.attributeCount;
                if (__state > 0 && after == 0)
                {
                    IntPtr ptr = __instance.Pointer;
                    float now = Time.time;
                    int count = 0;
                    if (_armedCombos.TryGetValue(ptr, out var existing) && now <= existing.ExpireAt)
                        count = existing.Count;

                    _armedCombos[ptr] = (count + 1, now + 2.0f);

                    string shooterDesc = "unknown";
                    if (IsValid(obj))
                    {
                        var p = obj.TryCast<Plant>();
                        if (IsValid(p)) shooterDesc = DescribePlant(p);
                    }
                    WriteDebug($"[ComboArmed] {DescribePlant(__instance)} attrCnt:{__state}->0 by {shooterDesc} (queued={count + 1})");
                }
                else if (after != __state)
                {
                    string shooterDesc = "unknown";
                    if (IsValid(obj))
                    {
                        var p = obj.TryCast<Plant>();
                        if (IsValid(p)) shooterDesc = DescribePlant(p);
                    }
                    WriteDebug($"[ComboStack] {DescribePlant(__instance)} attrCnt:{__state}->{after} by {shooterDesc}");
                }
            }
            catch (Exception ex)
            {
                HandleException("onplantshoot_post", "PortalSniper.OnPlantShoot", ex);
            }
        }

        private static void Prefix_Shoot1(PortalSniper __instance, out Shoot1State __state)
        {
            __state = default;
            if (!Enabled || !IsPortalSniper(__instance))
                return;

            try
            {
                __state.BeforeAttackCount = __instance.attackCount;

                IntPtr ptr = __instance.Pointer;
                if (_armedCombos.TryGetValue(ptr, out var armed))
                {
                    if (Time.time > armed.ExpireAt || armed.Count <= 0)
                    {
                        _armedCombos.Remove(ptr);
                    }
                    else
                    {
                        if (armed.Count <= 1) _armedCombos.Remove(ptr);
                        else _armedCombos[ptr] = (armed.Count - 1, armed.ExpireAt);

                        __state.IsArmedCombo = true;
                        _comboShootDepth++;
                        if (_comboShootDepth == 1)
                            _comboHitsLanded = 0;

                        // Option 2A (Pre-retarget): fix 0/6 drops when targetZombie died or became null during 0.233s windup
                        if (EnableSmartRetarget && !IsZombieStrikeable(__instance.targetZombie, respectIFrameSkip: true))
                        {
                            var oldDesc = DescribeZombie(__instance.targetZombie);
                            var fresh = FindBestTarget(__instance);
                            if (fresh != null)
                            {
                                __instance.targetZombie = fresh;
                                WriteDebug($"[2A:PreRetarget] {DescribePlant(__instance)} target before combo Shoot1 was {oldDesc} -> swapped to {DescribeZombie(fresh)}");
                            }
                            else
                            {
                                WriteDebug($"[2A:PreRetarget] {DescribePlant(__instance)} target before combo Shoot1 was {oldDesc} -> no valid live non-I-frame target on board");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                HandleException("shoot1_pre", "PortalSniper.Shoot1", ex);
            }
        }

        private static void Postfix_Shoot1(PortalSniper __instance, Shoot1State __state)
        {
            if (!Enabled || !__state.IsArmedCombo || !EnableSmartRetarget || !IsPortalSniper(__instance))
                return;

            try
            {
                int landed = _comboHitsLanded;
                if (landed >= ComboHitTarget)
                {
                    WriteDebug($"[ComboDone] {DescribePlant(__instance)} vanilla completed {landed}/{ComboHitTarget} hits (atkCnt:{__state.BeforeAttackCount}->{__instance.attackCount})");
                    return;
                }

                int remaining = ComboHitTarget - landed;
                WriteDebug($"[2A:CompleteCombo] {DescribePlant(__instance)} vanilla landed {landed}/{ComboHitTarget} hits -> completing {remaining} remaining hit(s) with smart retarget");

                int headshotReq = HasUltiBuff(51) ? 3 : 6;
                bool hasRapidBurst = HasUltiBuff(50);
                int extraCompleted = 0;
                int bonusHeadshotShots = 0;

                _inModCompletionDepth++;
                try
                {
                    for (int i = 0; i < remaining; i++)
                    {
                        Zombie? target = __instance.targetZombie;
                        if (!IsZombieStrikeable(target, respectIFrameSkip: true))
                        {
                            target = FindBestTarget(__instance);
                        }

                        if (!IsZombieStrikeable(target, respectIFrameSkip: true))
                        {
                            WriteDebug($"  [2A:Stop] No more valid live non-I-frame targets after {landed + extraCompleted}/{ComboHitTarget} hits");
                            break;
                        }

                        __instance.targetZombie = target;
                        __instance.attackCount++;
                        bool isHeadshot = __instance.attackCount > 0 && (__instance.attackCount % headshotReq == 0);
                        int dmg = isHeadshot ? HeadshotDamage : Math.Max(1, __instance.attackDamage);
                        DamageType dmgType = isHeadshot ? DamageType.MaxDamage : DamageType.Shieldless;

                        WriteDebug($"  [2A:Hit {landed + extraCompleted + 1}/{ComboHitTarget}] target={DescribeZombie(target)} dmg={dmg} ({dmgType}, atkCnt={__instance.attackCount}, HS={isHeadshot})");
                        __instance.AttackZombie(target, dmg, dmgType);
                        extraCompleted++;

                        // Preserve UltiBuff.50 (Rapid Burst: 1 immediate bonus attack on headshot)
                        if (isHeadshot && hasRapidBurst)
                        {
                            Zombie? bonusTarget = IsZombieStrikeable(target, respectIFrameSkip: true) ? target : FindBestTarget(__instance);
                            if (IsZombieStrikeable(bonusTarget, respectIFrameSkip: true))
                            {
                                __instance.targetZombie = bonusTarget;
                                __instance.attackCount++;
                                int bonusDmg = Math.Max(1, __instance.attackDamage);
                                bonusHeadshotShots++;
                                WriteDebug($"  [2A:RapidBurstBonus] target={DescribeZombie(bonusTarget)} dmg={bonusDmg} (atkCnt={__instance.attackCount})");
                                __instance.AttackZombie(bonusTarget, bonusDmg, DamageType.Shieldless);
                            }
                        }
                    }

                    // Clean up targetZombie if final target died
                    if (!IsZombieStrikeable(__instance.targetZombie, respectIFrameSkip: false))
                        __instance.targetZombie = null;
                }
                finally
                {
                    _inModCompletionDepth--;
                }

                WriteDebug($"[ComboSummary] {DescribePlant(__instance)} total={landed + extraCompleted}/{ComboHitTarget} (vanilla={landed}, retargeted={extraCompleted}, bonus50={bonusHeadshotShots}, atkCnt:{__state.BeforeAttackCount}->{__instance.attackCount})");
            }
            catch (Exception ex)
            {
                HandleException("shoot1_post", "PortalSniper.Shoot1", ex);
            }
        }

        private static void Finalizer_Shoot1(Shoot1State __state)
        {
            if (__state.IsArmedCombo)
            {
                if (_comboShootDepth > 0) _comboShootDepth--;
                if (_comboShootDepth == 0) _comboHitsLanded = 0;
            }
        }

        private static bool Prefix_AttackZombie(PortalSniper __instance, ref Zombie zombie, int damage, DamageType theDamageType, out AttackContextState __state)
        {
            __state = default;
            if (!Enabled || !IsPortalSniper(__instance))
                return true;

            try
            {
                // Mid-combo I-frame retarget (e.g. Hit 1 broke Newspaper -> Hit 2 arrives while Paper_losePaper)
                if (EnableIFrameTargetSkip && _comboShootDepth > 0 && _inModCompletionDepth == 0 && IsValid(zombie) && ShouldSkipIFrameTarget(zombie))
                {
                    var oldZ = zombie;
                    var fresh = FindBestTarget(__instance, excludePtr: oldZ.Pointer);
                    if (fresh != null)
                    {
                        WriteDebug($"[2A+P2:MidComboRetarget] {DescribePlant(__instance)} redirected hit from I-framed {DescribeZombie(oldZ)} -> {DescribeZombie(fresh)}");
                        zombie = fresh;
                        __instance.targetZombie = fresh;
                    }
                    else
                    {
                        WriteDebug($"[P2:MidComboSkip] {DescribePlant(__instance)} skipped wasted hit on I-framed {DescribeZombie(oldZ)} (no other valid target)");
                        __state.Skipped = true;
                        return false;
                    }
                }

                if (_comboShootDepth > 0 && _inModCompletionDepth == 0)
                    _comboHitsLanded++;

                if (!IsValid(zombie))
                    return true;

                __state.Tracked = true;
                __state.Target = zombie;
                __state.BeforeAllHp = GetCombinedHealth(zombie);
                __state.BeforeStatus = zombie.theStatus;
                try { __state.HadPortalBefore = zombie.HasBuff(EffectType.Portal); } catch { }

                __state.PrevZombiePtr = _currentAttackZombiePtr;
                __state.PrevBeforeHp = _currentAttackBeforeHp;
                __state.PrevTakeDamageSeen = _currentAttackTakeDamageSeen;

                _inPortalSniperAttackDepth++;
                _currentAttackZombiePtr = zombie.Pointer;
                _currentAttackBeforeHp = __state.BeforeAllHp;
                _currentAttackTakeDamageSeen = false;
            }
            catch (Exception ex)
            {
                HandleException("attack_pre", "PortalSniper.AttackZombie", ex);
            }

            return true;
        }

        private static void Postfix_AttackZombie(PortalSniper __instance, Zombie zombie, int damage, DamageType theDamageType, AttackContextState __state)
        {
            if (!Enabled || !__state.Tracked || !EnableIFrameStasisGuard)
                return;

            try
            {
                var target = __state.Target ?? zombie;
                if (!IsValid(target))
                    return;

                float afterAllHp = GetCombinedHealth(target);
                float dealt = __state.BeforeAllHp - afterAllHp;
                ZombieStatus afterStatus = target.theStatus;

                // Case 1: Zombie is now in a known I-frame transition state (e.g. Hit 1 broke Newspaper -> Paper_losePaper)
                if (IsKnownIFrameStatus(afterStatus))
                {
                    TryRemovePortalBuff(target, $"status transitioned {__state.BeforeStatus}->{afterStatus}");
                }
                // Case 2: Hit dealt 0 real damage to an alive zombie (unknown/hidden I-frame!)
                else if (dealt <= 0.01f && !target.beforeDying && target.theHealth > 0 && target.theStatus != ZombieStatus.Dying)
                {
                    TryRemovePortalBuff(target, $"0 real damage dealt (allHp={__state.BeforeAllHp:0}->{afterAllHp:0}, dmg={damage})");
                    if (EnableIFrameTargetSkip)
                        MarkTempIFrameSkip(target, $"0 real damage from {DescribePlant(__instance)} (dmg={damage}, type={theDamageType})");
                }
            }
            catch (Exception ex)
            {
                HandleException("attack_post", "PortalSniper.AttackZombie", ex);
            }
        }

        private static void Finalizer_AttackZombie(AttackContextState __state)
        {
            if (!__state.Tracked)
                return;

            if (_inPortalSniperAttackDepth > 0)
                _inPortalSniperAttackDepth--;
            _currentAttackZombiePtr = __state.PrevZombiePtr;
            _currentAttackBeforeHp = __state.PrevBeforeHp;
            _currentAttackTakeDamageSeen = __state.PrevTakeDamageSeen;
        }

        private static void Prefix_ZombieTakeDamage(Zombie __instance)
        {
            if (_inPortalSniperAttackDepth > 0 && IsValid(__instance) && __instance.Pointer == _currentAttackZombiePtr)
            {
                _currentAttackTakeDamageSeen = true;
            }
        }

        private static bool Prefix_ZombieSetPortaled(Zombie __instance, float timer)
        {
            if (!Enabled || !EnableIFrameStasisGuard || !IsValid(__instance))
                return true;

            try
            {
                // Always block Portal stasis while a zombie is in a known I-frame animation state
                if (IsKnownIFrameStatus(__instance.theStatus))
                {
                    WriteDebug($"[P1:BlockPortal] Blocked SetPortaled({timer:0.0}s) on {DescribeZombie(__instance)} (known I-frame status={__instance.theStatus})");
                    return false;
                }

                // Block Portal stasis if zombie is currently in the 0-damage I-frame skip window
                if (IsInTempIFrameSkip(__instance))
                {
                    WriteDebug($"[P1:BlockPortal] Blocked SetPortaled({timer:0.0}s) on {DescribeZombie(__instance)} (in temp I-frame skip window)");
                    return false;
                }

                // If called from PortalSniper.AttackZombie AFTER TakeDamage already ran and dealt 0 damage
                if (_inPortalSniperAttackDepth > 0 && __instance.Pointer == _currentAttackZombiePtr && _currentAttackTakeDamageSeen)
                {
                    float nowHp = GetCombinedHealth(__instance);
                    if (nowHp >= _currentAttackBeforeHp - 0.01f && !__instance.beforeDying && __instance.theHealth > 0)
                    {
                        WriteDebug($"[P1:BlockPortal] Blocked SetPortaled({timer:0.0}s) on {DescribeZombie(__instance)} (0 real damage before SetPortaled)");
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                HandleException("setportaled_pre", "Zombie.SetPortaled", ex);
            }

            return true;
        }

        private static void Postfix_SearchUniqueZombie(SniperPea __instance, Zombie zombie, ref bool __result)
        {
            if (!Enabled || !EnableIFrameTargetSkip || !__result || !IsPortalSniper(__instance))
                return;

            try
            {
                if (IsValid(zombie) && ShouldSkipIFrameTarget(zombie))
                {
                    __result = false;
                    var ps = __instance.TryCast<PortalSniper>();
                    if (ps != null)
                        LogSkipRateLimited(ps, zombie, "SearchUniqueZombie");
                }
            }
            catch (Exception ex)
            {
                HandleException("searchunique_post", "SniperPea.SearchUniqueZombie", ex);
            }
        }

        private static void Postfix_SearchZombie(SniperPea __instance, ref GameObject? __result)
        {
            if (!Enabled || !EnableIFrameTargetSkip || _inCustomSearchDepth > 0 || !IsPortalSniper(__instance))
                return;

            try
            {
                if (!IsUnityAlive(__result))
                    return;

                var z = __result!.GetComponent<Zombie>();
                if (!IsValid(z) || !ShouldSkipIFrameTarget(z))
                    return;

                var ps = __instance.TryCast<PortalSniper>();
                if (ps == null)
                    return;

                LogSkipRateLimited(ps, z, "SearchZombie");
                var alt = FindBestTarget(ps, excludePtr: z.Pointer);
                __result = alt != null ? alt.gameObject : null;
            }
            catch (Exception ex)
            {
                HandleException("searchzombie_post", "SniperPea.SearchZombie", ex);
            }
        }
    }
}
