#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using MelonLoader;
using Il2Cpp;
using UnityEngine;

[assembly: MelonInfo(typeof(PvZMod.CharmatronAutoFeedMod), "CharmatronAutoFeedMetalObject", "1.0.10", "DeM3n")]
[assembly: MelonGame(null, null)]

namespace PvZMod
{
    public class CharmatronAutoFeedMod : MelonMod
    {
        private float scanTimer = 0f;
        private float modCheckTimer = 0f;
        private bool cachedHasStrongMod = false;
        private PlantType resolvedHypnoType = PlantType.UltimateHypno;
        private readonly HashSet<string> loggedOnce = new();
        private bool compatDisabled = false;

        private void LogErrorOnce(string key, string message)
        {
            if (loggedOnce.Add(key))
                LoggerInstance.Error($"[CharmatronAutoFeed] {message}");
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

        private void RunStartupSelfCheck()
        {
            string gameVer = "unknown";
            try { gameVer = Application.version; } catch { }

            int missing = 0;
            if (AccessTools.Property(typeof(BoardEntity), nameof(BoardEntity.plants)) == null) { missing++; LoggerInstance.Error($"[COMPAT BROKEN] Missing BoardEntity.plants (Game v{gameVer})"); }
            if (AccessTools.Property(typeof(UltimateHypno), nameof(UltimateHypno.mag2)) == null) { missing++; LoggerInstance.Error($"[COMPAT BROKEN] Missing UltimateHypno.mag2 (Game v{gameVer})"); }
            if (AccessTools.Property(typeof(UltimateHypno), nameof(UltimateHypno.mag3)) == null) { missing++; LoggerInstance.Error($"[COMPAT BROKEN] Missing UltimateHypno.mag3 (Game v{gameVer})"); }
            if (AccessTools.Method(typeof(UltimateHypno), nameof(UltimateHypno.UseItem)) == null) { missing++; LoggerInstance.Error($"[COMPAT BROKEN] Missing UltimateHypno.UseItem (Game v{gameVer})"); }
            if (AccessTools.Method(typeof(Bucket), nameof(Bucket.AutoStorage)) == null) { missing++; LoggerInstance.Error($"[COMPAT BROKEN] Missing Bucket.AutoStorage (Game v{gameVer})"); }
            if (AccessTools.Method(typeof(TravelMgr), nameof(TravelMgr.StrongUltiPlantBuffUnlock)) == null) { missing++; LoggerInstance.Error($"[COMPAT BROKEN] Missing TravelMgr.StrongUltiPlantBuffUnlock (Game v{gameVer})"); }

            if (missing == 0)
                LoggerInstance.Msg($"Charmatron Auto Feed Mod v1.0.10 initialized (Game v{gameVer}, PlantType={resolvedHypnoType}, all 6 symbols verified).");
            else
                LoggerInstance.Warning($"Charmatron Auto Feed Mod v1.0.10 initialized with {missing} missing symbol(s) on Game v{gameVer}.");
        }

        public override void OnInitializeMelon()
        {
            // Resolve PlantType by name at runtime to survive enum index shifts across game updates
            if (!Enum.TryParse<PlantType>("UltimateHypno", out var parsedType))
            {
                LoggerInstance.Warning("[COMPAT WARNING] PlantType.UltimateHypno could not be parsed by name; using compiled default.");
            }
            else
            {
                resolvedHypnoType = parsedType;
            }

            RunStartupSelfCheck();
        }

        private bool CheckStrongModifier()
        {
            try
            {
                // Prefer TravelMgr lookup by PlantType to avoid hardcoded UltiBuff index dependency
                var travelMgr = TravelMgr.Instance;
                if (travelMgr != null)
                {
                    return travelMgr.StrongUltiPlantBuffUnlock(resolvedHypnoType);
                }

                // Fallback to legacy UltiBuff index 19 if TravelMgr.Instance is unavailable
                return Lawnf.TravelUltimate((UltiBuff)19);
            }
            catch (Exception ex)
            {
                LogErrorOnce("check_strong_mod", $"CheckStrongModifier error: {ex.Message}");
                return false;
            }
        }

        public override void OnUpdate()
        {
            if (compatDisabled)
                return;

            try
            {
                OnUpdateCore();
            }
            catch (Exception ex) when (IsFatalCompatException(ex))
            {
                compatDisabled = true;
                LogErrorOnce("compat_fatal_onupdate", $"Disabled mod due to game version incompatibility ({ex.GetType().Name}): {ex.Message}");
            }
            catch (Exception ex)
            {
                LogErrorOnce("onupdate_error", $"OnUpdate error: {ex.Message}");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private void OnUpdateCore()
        {
            var board = Board.Instance;
            if (board == null || board.boardEntity == null)
                return;

            float dt = Time.deltaTime;
            scanTimer += dt;
            modCheckTimer += dt;

            // Cache strong modifier every 2.5s (only changes between rounds)
            if (modCheckTimer >= 2.5f)
            {
                modCheckTimer = 0f;
                cachedHasStrongMod = CheckStrongModifier();
            }

            // Throttle execution to 4 Hz (every 0.25s)
            if (scanTimer < 0.25f)
                return;

            scanTimer = 0f;

            var plantList = board.boardEntity.plants;
            if (plantList == null || plantList.Count == 0)
                return;

            // Find first Charmatron (or subclass) needing charge using runtime IL2CPP type check
            UltimateHypno? targetHypno = null;

            for (int i = 0; i < plantList.Count; i++)
            {
                var plant = plantList[i];
                if (plant == null || plant.dying || plant.waitingDestory)
                    continue;

                var hypno = plant.TryCast<UltimateHypno>();
                if (hypno != null)
                {
                    // Level cap: Lv3 with strong modifier, otherwise Lv2
                    bool isFull = cachedHasStrongMod
                        ? (hypno.mag3 != null && hypno.mag3.activeInHierarchy)
                        : ((hypno.mag2 != null && hypno.mag2.activeInHierarchy) ||
                           (hypno.mag3 != null && hypno.mag3.activeInHierarchy));

                    if (!isFull)
                    {
                        targetHypno = hypno;
                        break;
                    }
                }
            }

            // Short-circuit: skip if no plant needs charge
            if (targetHypno == null)
                return;

            var buckets = UnityEngine.Object.FindObjectsOfType<Bucket>();
            if (buckets == null || buckets.Length == 0)
                return;

            for (int b = 0; b < buckets.Length; b++)
            {
                var bucket = buckets[b];
                if (bucket == null)
                    continue;

                try
                {
                    // Feed via UseItem, fallback to AutoStorage using target's runtime PlantType
                    bool accepted = targetHypno.UseItem(bucket.theBucketType, bucket);
                    if (!accepted)
                    {
                        bucket.transform.position = targetHypno.transform.position;
                        accepted = bucket.AutoStorage(targetHypno.thePlantType);
                    }

                    if (accepted)
                    {
                        LoggerInstance.Msg($"[Charmatron] Consumed {bucket.theBucketType} (StrongMod: {cachedHasStrongMod})");
                        bucket.Die();
                        break;
                    }
                }
                catch (Exception ex)
                {
                    LogErrorOnce("feed_bucket", $"Feed error: {ex.Message}");
                }
            }
        }
    }
}
