using System;
using MelonLoader;
using Il2Cpp;
using UnityEngine;

[assembly: MelonInfo(typeof(PvZMod.CharmatronAutoFeedMod), "CharmatronAutoFeedMetalObject", "1.0.7", "DeM3n")]
[assembly: MelonGame(null, null)]

namespace PvZMod
{
    public class CharmatronAutoFeedMod : MelonMod
    {
        private float scanTimer = 0f;
        private float modCheckTimer = 0f;
        private bool cachedHasStrongMod = false;
        private PlantType resolvedHypnoType = PlantType.UltimateHypno;

        public override void OnInitializeMelon()
        {
            // Resolve PlantType by name at runtime to survive enum index shifts across game updates
            if (Enum.TryParse<PlantType>("UltimateHypno", out var parsedType))
            {
                resolvedHypnoType = parsedType;
            }

            LoggerInstance.Msg($"Charmatron Auto Feed Mod v1.0.7 initialized (PlantType={resolvedHypnoType}).");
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
            catch
            {
                return false;
            }
        }

        public override void OnUpdate()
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

            var plantList = board.boardEntity.plantArray;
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
                    LoggerInstance.Error($"Feed error: {ex.Message}");
                }
            }
        }
    }
}
