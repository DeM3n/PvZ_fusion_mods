#nullable enable
using System;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(PvZMod.UltimateBigChomperFixMod), "UltimateBigChomperFix", "1.2.0", "DeM3n")]
[assembly: MelonGame(null, null)]

namespace PvZMod
{
    public class UltimateBigChomperFixMod : MelonMod
    {
        private static PlantType resolvedType = PlantType.UltimateBigChomper;
        private static float lastBuffCheckTime = -10f;
        private static bool cachedWeakMod = false;
        private static bool cachedStrongMod = false;
        private static int ultimateBigChomperCallDepth = 0;
        private static int? capturedOriginalMaxHealth = null;

        private static MelonPreferences_Category? prefsCategory;
        private static MelonPreferences_Entry<int>? prefBonusMaxHealth;
        private static MelonPreferences_Entry<string>? prefRangeBuffSlot;
        private static MelonPreferences_Entry<float>? prefRangeMultiplier;
        private static MelonPreferences_Entry<bool>? prefFullBoardLumosEnabled;
        private static MelonPreferences_Entry<string>? prefLumosBuffSlot;
        private static MelonPreferences_Entry<bool>? prefDevourHealEnabled;
        private static MelonPreferences_Entry<float>? prefDevourHealScale;
        private static MelonPreferences_Entry<float>? prefOverhealToShieldRatio;
        private static MelonPreferences_Entry<int>? prefDevourHealGridRadius;

        internal static PlantType ResolvedType => resolvedType;
        internal static int BonusMaxHealth => prefBonusMaxHealth?.Value ?? 4000;
        internal static float RangeMultiplier => prefRangeMultiplier?.Value ?? 2.0f;
        internal static bool FullBoardLumosEnabled => prefFullBoardLumosEnabled?.Value ?? true;
        internal static bool DevourHealEnabled => prefDevourHealEnabled?.Value ?? true;
        internal static float DevourHealScale => prefDevourHealScale?.Value ?? 0.15f;
        internal static float OverhealToShieldRatio => prefOverhealToShieldRatio?.Value ?? 1.0f;
        internal static int DevourHealGridRadius => prefDevourHealGridRadius?.Value ?? 2; // 2 = 5x5 area
        internal static bool InUltimateBigChomperContext => ultimateBigChomperCallDepth > 0;

        public override void OnInitializeMelon()
        {
            if (Enum.TryParse<PlantType>("UltimateBigChomper", out var parsedType))
            {
                resolvedType = parsedType;
            }

            prefsCategory = MelonPreferences.CreateCategory("UltimateBigChomperFix", "UltimateBigChomper Fixes & Enhancements");
            prefBonusMaxHealth = prefsCategory.CreateEntry("BonusMaxHealth", 4000, "Flat bonus added to UltimateBigChomper base maxHealth");
            prefRangeBuffSlot = prefsCategory.CreateEntry("RangeBuffSlot", "Any", "Which UltiBuff slot activates x2 range: Weak (34), Strong (35), or Any");
            prefRangeMultiplier = prefsCategory.CreateEntry("RangeMultiplier", 2.0f, "ChompRange multiplier when the range modifier is unlocked");
            prefFullBoardLumosEnabled = prefsCategory.CreateEntry("FullBoardLumosEnabled", true, "Upgrade the 5x5 Lumos Level modifier to cover the entire board");
            prefLumosBuffSlot = prefsCategory.CreateEntry("LumosBuffSlot", "Any", "Which UltiBuff slot activates Full-Board Lumos: Weak (34), Strong (35), or Any");
            prefDevourHealEnabled = prefsCategory.CreateEntry("DevourHealEnabled", true, "Innate passive: heal plants in 5x5 area based on swallowed zombie HP, converting overheal into shield");
            prefDevourHealScale = prefsCategory.CreateEntry("DevourHealScale", 0.15f, "Fraction of swallowed zombie HP converted to AoE heal (e.g. 0.15 = 15%)");
            prefOverhealToShieldRatio = prefsCategory.CreateEntry("OverhealToShieldRatio", 1.0f, "Conversion ratio from overheal HP to shield (e.g. 1.0 = 100%)");
            prefDevourHealGridRadius = prefsCategory.CreateEntry("DevourHealGridRadius", 2, "Tile radius for devour AoE heal/shield (2 = 5x5 tiles)");

            LoggerInstance.Msg($"UltimateBigChomperFix v1.2.0 initialized (PlantType={resolvedType}, BonusHP=+{BonusMaxHealth}, RangeMult={RangeMultiplier}x, FullBoardLumos={FullBoardLumosEnabled}, DevourHealScale={DevourHealScale}).");
        }

        internal static void ApplyBaseHealthBuff()
        {
            try
            {
                int bonus = BonusMaxHealth;
                if (bonus == 0)
                    return;

                PlantDataManager.PlantData? defaultData = null;
                var defaults = PlantDataManager.PlantData_Default;
                if (defaults != null && defaults.ContainsKey(resolvedType))
                {
                    defaultData = defaults[resolvedType];
                }

                var currentData = PlantDataManager.GetPlantData(resolvedType);
                var source = defaultData ?? currentData;
                if (source == null)
                    return;

                if (capturedOriginalMaxHealth == null)
                {
                    capturedOriginalMaxHealth = source.maxHealth;
                }

                int targetMaxHealth = Math.Max(1, capturedOriginalMaxHealth.Value + bonus);

                if (defaultData != null)
                {
                    defaultData.maxHealth = targetMaxHealth;
                }

                if (currentData != null && !ReferenceEquals(currentData, defaultData))
                {
                    currentData.maxHealth = targetMaxHealth;
                }

                MelonLogger.Msg($"[UltimateBigChomperFix] Base maxHealth set to {targetMaxHealth} (original {capturedOriginalMaxHealth.Value} + {bonus}).");
            }
            catch (Exception ex)
            {
                MelonLogger.Error($"[UltimateBigChomperFix] Failed to apply base maxHealth buff: {ex.Message}");
            }
        }

        internal static void ApplyDevourHealAndShield(UltimateBigChomper chomper, long swallowedZombieHp)
        {
            try
            {
                if (swallowedZombieHp <= 0)
                    return;

                int healAmount = (int)Math.Round(swallowedZombieHp * DevourHealScale);
                if (healAmount <= 0)
                    return;

                var board = Board.Instance;
                if (board == null || board.boardEntity == null)
                    return;

                var plants = board.boardEntity.plantArray;
                if (plants == null || plants.Count == 0)
                    return;

                int centerCol = chomper.thePlantColumn;
                int centerRow = chomper.thePlantRow;
                int radius = DevourHealGridRadius;
                // Titan occupies 2 tiles horizontally: (centerCol, centerRow) and (centerCol + 1, centerRow)
                int minCol = centerCol - radius;
                int maxCol = centerCol + radius + 1;
                int minRow = centerRow - radius;
                int maxRow = centerRow + radius;
                int chomperBonusShieldCap = Math.Max(0, chomper.thePlantMaxHealth / 3);
                float shieldRatio = Math.Max(0f, OverhealToShieldRatio);

                for (int i = 0; i < plants.Count; i++)
                {
                    var plant = plants[i];
                    if (plant == null || plant.dying || plant.waitingDestory)
                        continue;

                    if (plant.thePlantColumn < minCol || plant.thePlantColumn > maxCol ||
                        plant.thePlantRow < minRow || plant.thePlantRow > maxRow)
                        continue;

                    int missingHp = Math.Max(0, plant.thePlantMaxHealth - plant.thePlantHealth);
                    int hpToHeal = Math.Min(healAmount, missingHp);
                    int overflow = healAmount - hpToHeal;

                    if (hpToHeal > 0)
                    {
                        plant.Recover(hpToHeal, DamageType.Normal, true, false);
                    }

                    if (overflow > 0 && shieldRatio > 0f)
                    {
                        int shieldCap = plant.thePlantMaxHealth + chomperBonusShieldCap;
                        int shieldRoom = Math.Max(0, shieldCap - plant.theShieldHealth);
                        if (shieldRoom > 0)
                        {
                            int shieldGain = (int)Math.Round(overflow * shieldRatio);
                            int actualShield = Math.Min(shieldGain, shieldRoom);
                            if (actualShield > 0)
                            {
                                plant.GetShield(actualShield);
                                if (plant.theShieldHealth > shieldCap)
                                {
                                    plant.theShieldHealth = shieldCap;
                                }
                                plant.UpdateText();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MelonLogger.Error($"[UltimateBigChomperFix] Devour heal/shield error: {ex.Message}");
            }
        }

        internal static void EnterContext() => ultimateBigChomperCallDepth++;

        internal static void ExitContext()
        {
            if (ultimateBigChomperCallDepth > 0)
                ultimateBigChomperCallDepth--;
        }

        internal static bool IsRangeModifierActive() => IsBuffSlotActive(prefRangeBuffSlot?.Value ?? "Any");

        internal static bool IsLumosModifierActive() => IsBuffSlotActive(prefLumosBuffSlot?.Value ?? "Any");

        private static bool IsBuffSlotActive(string slot)
        {
            float now = Time.time;
            if (now - lastBuffCheckTime >= 1.0f || now < lastBuffCheckTime)
            {
                lastBuffCheckTime = now;
                RefreshModifierCache();
            }

            string trimmed = slot.Trim();
            if (trimmed.Equals("Weak", StringComparison.OrdinalIgnoreCase))
                return cachedWeakMod;
            if (trimmed.Equals("Strong", StringComparison.OrdinalIgnoreCase))
                return cachedStrongMod;

            return cachedWeakMod || cachedStrongMod;
        }

        private static void RefreshModifierCache()
        {
            try
            {
                var travelMgr = TravelMgr.Instance;
                if (travelMgr != null)
                {
                    cachedWeakMod = travelMgr.WeakUltiPlantBuffUnlock(resolvedType);
                    cachedStrongMod = travelMgr.StrongUltiPlantBuffUnlock(resolvedType);
                    return;
                }

                // Fallback to PlantIndex 17 parity: Weak = 34, Strong = 35
                cachedWeakMod = Lawnf.TravelUltimate((UltiBuff)34);
                cachedStrongMod = Lawnf.TravelUltimate((UltiBuff)35);
            }
            catch
            {
                cachedWeakMod = false;
                cachedStrongMod = false;
            }
        }

        internal static int GetFullBoardRange()
        {
            var board = Board.Instance;
            if (board != null)
            {
                int maxDim = Math.Max(board.columnNum, board.rowNum);
                if (maxDim > 0)
                    return maxDim;
            }
            return 12;
        }
    }

    /// <summary>
    /// Applies +4000 base maxHealth buff to UltimateBigChomper when PlantDataManager initializes.
    /// </summary>
    [HarmonyPatch(typeof(PlantDataManager), nameof(PlantDataManager.Init))]
    internal static class PlantDataManagerInitPatch
    {
        [HarmonyPostfix]
        private static void Postfix()
        {
            UltimateBigChomperFixMod.ApplyBaseHealthBuff();
        }
    }

    /// <summary>
    /// Innate passive (no modifier required): when UltimateBigChomper devours a non-boss zombie,
    /// heals plants in a 5x5 area scaled off the swallowed zombie's HP and converts overheal to shield
    /// up to (plant.maxHealth + UltimateBigChomper.maxHealth / 3).
    /// </summary>
    [HarmonyPatch(typeof(UltimateBigChomper), nameof(UltimateBigChomper.Chomp))]
    internal static class UltimateBigChomperChompPassivePatch
    {
        [HarmonyPrefix]
        private static void Prefix(UltimateBigChomper __instance, Zombie zombie, out long __state)
        {
            __state = 0;
            if (__instance == null || zombie == null || !UltimateBigChomperFixMod.DevourHealEnabled)
                return;

            // Only trigger devour heal for zombies that can actually be swallowed (exclude bosses)
            if (__instance.CheckBoss(zombie))
                return;

            long hp = zombie.CurrentAllHealth;
            if (hp <= 0)
                hp = zombie.theHealth;
            if (hp <= 0)
                hp = zombie.theMaxHealth;

            __state = hp;
        }

        [HarmonyPostfix]
        private static void Postfix(UltimateBigChomper __instance, long __state)
        {
            if (__instance == null || __state <= 0 || !UltimateBigChomperFixMod.DevourHealEnabled)
                return;

            UltimateBigChomperFixMod.ApplyDevourHealAndShield(__instance, __state);
        }
    }

    /// <summary>
    /// Fixes the bugged x2 range modifier on UltimateBigChomper by scaling BigChomper.ChompRange
    /// whenever the range modifier is unlocked.
    /// </summary>
    [HarmonyPatch(typeof(BigChomper), nameof(BigChomper.ChompRange), MethodType.Getter)]
    internal static class BigChomperRangePatch
    {
        [HarmonyPostfix]
        private static void Postfix(BigChomper __instance, ref float __result)
        {
            if (__instance == null || __instance.TryCast<UltimateBigChomper>() == null)
                return;

            if (UltimateBigChomperFixMod.IsRangeModifierActive())
            {
                __result *= UltimateBigChomperFixMod.RangeMultiplier;
            }
        }
    }

    /// <summary>
    /// Expands UltimateBigChomper's 5x5 Lumos Level aura (range >= 2) to cover the entire board.
    /// Both +level (apply) and -level (move/death cleanup) calls receive the same full-board range.
    /// </summary>
    [HarmonyPatch(typeof(CreatePlant), nameof(CreatePlant.AdjustLightLevel))]
    internal static class CreatePlantAdjustLightLevelPatch
    {
        [HarmonyPrefix]
        private static void Prefix(int boxX, int boxY, int level, ref int range)
        {
            if (!UltimateBigChomperFixMod.InUltimateBigChomperContext || !UltimateBigChomperFixMod.FullBoardLumosEnabled)
                return;

            if (range >= 2 && UltimateBigChomperFixMod.IsLumosModifierActive())
            {
                int fullBoardRange = UltimateBigChomperFixMod.GetFullBoardRange();
                if (range < fullBoardRange)
                {
                    range = fullBoardRange;
                }
            }
        }
    }

    // Track execution context across UltimateBigChomper's lifecycle & move/death hooks
    // so only UltimateBigChomper's AdjustLightLevel calls are expanded to full-board.

    [HarmonyPatch(typeof(UltimateBigChomper), nameof(UltimateBigChomper.Awake))]
    internal static class UltimateBigChomperAwakeContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix() => UltimateBigChomperFixMod.EnterContext();

        [HarmonyFinalizer]
        private static void Finalizer() => UltimateBigChomperFixMod.ExitContext();
    }

    [HarmonyPatch(typeof(UltimateBigChomper), nameof(UltimateBigChomper.Update))]
    internal static class UltimateBigChomperUpdateContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix() => UltimateBigChomperFixMod.EnterContext();

        [HarmonyFinalizer]
        private static void Finalizer() => UltimateBigChomperFixMod.ExitContext();
    }

    [HarmonyPatch(typeof(UltimateBigChomper), nameof(UltimateBigChomper.OnMove))]
    internal static class UltimateBigChomperOnMoveContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix() => UltimateBigChomperFixMod.EnterContext();

        [HarmonyFinalizer]
        private static void Finalizer() => UltimateBigChomperFixMod.ExitContext();
    }

    [HarmonyPatch(typeof(Plant), nameof(Plant.Die))]
    internal static class PlantDieContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Plant __instance, out bool __state)
        {
            __state = __instance != null && __instance.TryCast<UltimateBigChomper>() != null;
            if (__state)
                UltimateBigChomperFixMod.EnterContext();
        }

        [HarmonyFinalizer]
        private static void Finalizer(bool __state)
        {
            if (__state)
                UltimateBigChomperFixMod.ExitContext();
        }
    }

    [HarmonyPatch(typeof(Plant), nameof(Plant.DieEventMustExecute))]
    internal static class PlantDieEventMustExecuteContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Plant __instance, out bool __state)
        {
            __state = __instance != null && __instance.TryCast<UltimateBigChomper>() != null;
            if (__state)
                UltimateBigChomperFixMod.EnterContext();
        }

        [HarmonyFinalizer]
        private static void Finalizer(bool __state)
        {
            if (__state)
                UltimateBigChomperFixMod.ExitContext();
        }
    }

    [HarmonyPatch(typeof(Plant), nameof(Plant.OnDestroy))]
    internal static class PlantOnDestroyContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix(Plant __instance, out bool __state)
        {
            __state = __instance != null && __instance.TryCast<UltimateBigChomper>() != null;
            if (__state)
                UltimateBigChomperFixMod.EnterContext();
        }

        [HarmonyFinalizer]
        private static void Finalizer(bool __state)
        {
            if (__state)
                UltimateBigChomperFixMod.ExitContext();
        }
    }
}
