#nullable enable
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(PvZMod.UltimateBigChomperFixMod), "UltimateBigChomperFix", "1.2.6", "DeM3n")]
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
        private static IntPtr trackedBoardPtr = IntPtr.Zero;
        private static readonly Dictionary<(int col, int row), int> activeFullBoardLumosTiles = new();
        private static readonly HashSet<string> loggedOnce = new();
        private static bool loggedRangeActiveThisScene = false;
        private static bool loggedModifierStateThisScene = false;
        private static bool baseHpCompatDisabled = false;
        private static bool devourHealCompatDisabled = false;
        private static bool rangeCompatDisabled = false;
        private static bool lumosCompatDisabled = false;

        internal static void LogErrorOnce(string key, string message)
        {
            if (loggedOnce.Add(key))
                MelonLogger.Error($"[UltimateBigChomperFix] {message}");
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
                    MelonLogger.Error($"[UltimateBigChomperFix][COMPAT BROKEN] Missing method: {type.Name}.{methodName} (Game v{gameVer})");
                }
            }

            CheckMethod(typeof(PlantDataManager), nameof(PlantDataManager.Init));
            CheckMethod(typeof(UltimateBigChomper), nameof(UltimateBigChomper.Chomp));
            CheckMethod(typeof(CreatePlant), nameof(CreatePlant.AdjustLightLevel));
            CheckMethod(typeof(UltimateBigChomper), nameof(UltimateBigChomper.Awake));
            CheckMethod(typeof(UltimateBigChomper), nameof(UltimateBigChomper.Tick));
            CheckMethod(typeof(UltimateBigChomper), nameof(UltimateBigChomper.OnMove));
            if (AccessTools.Property(typeof(BoardEntity), nameof(BoardEntity.plants)) == null)
            {
                missing++;
                MelonLogger.Error($"[UltimateBigChomperFix][COMPAT BROKEN] Missing property: BoardEntity.plants (Game v{gameVer})");
            }
            if (AccessTools.PropertyGetter(typeof(BigChomper), nameof(BigChomper.ChompRange)) == null)
            {
                missing++;
                MelonLogger.Error($"[UltimateBigChomperFix][COMPAT BROKEN] Missing getter: BigChomper.ChompRange (Game v{gameVer})");
            }

            if (missing == 0)
                LoggerInstance.Msg($"UltimateBigChomperFix v1.2.6 initialized (Game v{gameVer}, PlantType={resolvedType}, BonusHP=+{BonusMaxHealth}, RangeMult={RangeMultiplier}x, FullBoardLumos={FullBoardLumosEnabled}, DevourHealScale={DevourHealScale}, all 8 symbols verified).");
            else
                LoggerInstance.Warning($"UltimateBigChomperFix v1.2.6 initialized with {missing} missing symbol(s) on Game v{gameVer}.");
        }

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
        internal static float DevourHealScale => prefDevourHealScale?.Value ?? 0.02f;
        internal static float OverhealToShieldRatio => prefOverhealToShieldRatio?.Value ?? 1.0f;
        internal static int DevourHealGridRadius => prefDevourHealGridRadius?.Value ?? 2; // 2 = 5x5 around each tile (6x5 for 2-tile Titan)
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
            prefDevourHealScale = prefsCategory.CreateEntry("DevourHealScale", 0.02f, "Fraction of swallowed zombie HP converted to AoE heal (e.g. 0.02 = 2%)");
            prefOverhealToShieldRatio = prefsCategory.CreateEntry("OverhealToShieldRatio", 1.0f, "Conversion ratio from overheal HP to shield (e.g. 1.0 = 100%)");
            prefDevourHealGridRadius = prefsCategory.CreateEntry("DevourHealGridRadius", 2, "Tile radius around the 2-tile Titan footprint for devour AoE heal/shield (2 = 6x5 tiles)");

            RunStartupSelfCheck();
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            ultimateBigChomperCallDepth = 0;
            activeFullBoardLumosTiles.Clear();
            trackedBoardPtr = IntPtr.Zero;
            loggedRangeActiveThisScene = false;
            loggedModifierStateThisScene = false;

            // Ensure base health buff is applied even if PlantDataManager.Init ran before scene load
            ApplyBaseHealthBuff();
        }

        internal static bool IsValidIl2CppObject(Il2CppInterop.Runtime.InteropTypes.Il2CppObjectBase? obj)
        {
            return !ReferenceEquals(obj, null) && obj.Pointer != IntPtr.Zero;
        }

        internal static void ApplyBaseHealthBuff()
        {
            if (baseHpCompatDisabled)
                return;

            try
            {
                ApplyBaseHealthBuffCore();
            }
            catch (Exception ex) when (IsFatalCompatException(ex))
            {
                baseHpCompatDisabled = true;
                LogErrorOnce("compat_base_hp", $"Disabled BaseMaxHealth buff due to game incompatibility ({ex.GetType().Name}): {ex.Message}");
            }
            catch (Exception ex)
            {
                LogErrorOnce("base_hp_err", $"Failed to apply base maxHealth buff: {ex.Message}");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ApplyBaseHealthBuffCore()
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

            bool changed = false;
            if (defaultData != null && defaultData.maxHealth != targetMaxHealth)
            {
                defaultData.maxHealth = targetMaxHealth;
                changed = true;
            }

            if (currentData != null && !ReferenceEquals(currentData, defaultData) && currentData.maxHealth != targetMaxHealth)
            {
                currentData.maxHealth = targetMaxHealth;
                changed = true;
            }

            if (changed)
            {
                MelonLogger.Msg($"[UltimateBigChomperFix] Base maxHealth set to {targetMaxHealth} (original {capturedOriginalMaxHealth.Value} + {bonus}).");
            }
        }

        internal static void ApplyDevourHealAndShield(UltimateBigChomper chomper, long swallowedZombieHp)
        {
            if (devourHealCompatDisabled)
                return;

            try
            {
                ApplyDevourHealAndShieldCore(chomper, swallowedZombieHp);
            }
            catch (Exception ex) when (IsFatalCompatException(ex))
            {
                devourHealCompatDisabled = true;
                LogErrorOnce("compat_devour_heal", $"Disabled Devour Heal/Shield due to game incompatibility ({ex.GetType().Name}): {ex.Message}");
            }
            catch (Exception ex)
            {
                LogErrorOnce("devour_heal_err", $"Devour heal/shield error: {ex.Message}");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ApplyDevourHealAndShieldCore(UltimateBigChomper chomper, long swallowedZombieHp)
        {
            if (swallowedZombieHp <= 0)
                return;

            int healAmount = (int)Math.Round(swallowedZombieHp * DevourHealScale);
            if (healAmount <= 0)
                return;

            var board = Board.Instance;
            if (!IsValidIl2CppObject(board) || !IsValidIl2CppObject(board.boardEntity))
                return;

            var plants = board.boardEntity.plants;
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
            float shieldRatio = Math.Max(0f, OverhealToShieldRatio);

            for (int i = 0; i < plants.Count; i++)
            {
                var plant = plants[i];
                if (!IsValidIl2CppObject(plant) || plant.dying || plant.waitingDestory)
                    continue;

                if (plant.thePlantColumn < minCol || plant.thePlantColumn > maxCol ||
                    plant.thePlantRow < minRow || plant.thePlantRow > maxRow)
                    continue;

                int hpBefore = plant.thePlantHealth;
                int curseBefore = plant.shootingCurse;
                int shieldBefore = plant.theShieldHealth;

                // Always invoke Recover first so vanilla Cursed (shootingCurse) cleansing runs even at full HP
                bool showHealParticle = hpBefore < plant.thePlantMaxHealth || curseBefore > 0;
                plant.Recover(healAmount, DamageType.Normal, showHealParticle, false);

                // Do not convert to shield if the plant is still Cursed after Recover
                if (plant.shootingCurse > 0)
                    continue;

                int hpRestored = Math.Max(0, plant.thePlantHealth - hpBefore);
                int curseReduced = Math.Max(0, curseBefore - plant.shootingCurse);
                int shieldAddedByRecover = Math.Max(0, plant.theShieldHealth - shieldBefore);
                int overflow = Math.Max(0, healAmount - hpRestored - curseReduced - shieldAddedByRecover);

                if (overflow > 0 && shieldRatio > 0f)
                {
                    int shieldCap = plant.thePlantMaxHealth / 2;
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

        internal static void SyncBoardTracking()
        {
            var board = Board.Instance;
            IntPtr currentPtr = IsValidIl2CppObject(board) ? board.Pointer : IntPtr.Zero;
            if (currentPtr != trackedBoardPtr)
            {
                trackedBoardPtr = currentPtr;
                activeFullBoardLumosTiles.Clear();
            }
        }

        internal static bool HasUltimateBigChomperAt(int col, int row)
        {
            try
            {
                var board = Board.Instance;
                if (!IsValidIl2CppObject(board) || !IsValidIl2CppObject(board.boardEntity))
                    return false;

                var plants = board.boardEntity.plants;
                if (plants == null)
                    return false;

                for (int i = 0; i < plants.Count; i++)
                {
                    var plant = plants[i];
                    if (!IsValidIl2CppObject(plant))
                        continue;

                    if (plant.thePlantColumn == col && plant.thePlantRow == row &&
                        plant.TryCast<UltimateBigChomper>() != null)
                    {
                        return true;
                    }
                }
            }
            catch (Exception ex)
            {
                UltimateBigChomperFixMod.LogErrorOnce("has_chomper_at", $"HasUltimateBigChomperAt error: {ex.Message}");
            }
            return false;
        }

        internal static bool ShouldExpandLightLevel(int boxX, int boxY, int level, int range)
        {
            if (!FullBoardLumosEnabled || range < 2)
                return false;

            SyncBoardTracking();
            var key = (boxX, boxY);

            if (level > 0)
            {
                if (!IsLumosModifierActive())
                    return false;

                if (InUltimateBigChomperContext || HasUltimateBigChomperAt(boxX, boxY))
                {
                    activeFullBoardLumosTiles.TryGetValue(key, out int count);
                    activeFullBoardLumosTiles[key] = count + 1;
                    return true;
                }
                return false;
            }

            if (level < 0)
            {
                if (activeFullBoardLumosTiles.TryGetValue(key, out int count) && count > 0)
                {
                    if (count <= 1)
                        activeFullBoardLumosTiles.Remove(key);
                    else
                        activeFullBoardLumosTiles[key] = count - 1;
                    return true;
                }
            }

            return false;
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
                bool mgrWeak = false;
                bool mgrStrong = false;
                var travelMgr = TravelMgr.Instance;
                if (IsValidIl2CppObject(travelMgr))
                {
                    mgrWeak = travelMgr.WeakUltiPlantBuffUnlock(resolvedType);
                    mgrStrong = travelMgr.StrongUltiPlantBuffUnlock(resolvedType);
                }

                // Combine TravelMgr check with direct Lawnf.TravelUltimate(34/35) so Odyssey, Sandbox, and Custom Levels all work
                bool lawnfWeak = Lawnf.TravelUltimate((UltiBuff)34);
                bool lawnfStrong = Lawnf.TravelUltimate((UltiBuff)35);

                cachedWeakMod = mgrWeak || lawnfWeak;
                cachedStrongMod = mgrStrong || lawnfStrong;

                if (!loggedModifierStateThisScene && (cachedWeakMod || cachedStrongMod))
                {
                    loggedModifierStateThisScene = true;
                    MelonLogger.Msg($"Modifier active -> Weak={cachedWeakMod} (mgr={mgrWeak}, lawnf34={lawnfWeak}), Strong={cachedStrongMod} (mgr={mgrStrong}, lawnf35={lawnfStrong}), RangeMult={RangeMultiplier}x");
                }
            }
            catch (Exception ex)
            {
                LogErrorOnce("refresh_mod_cache", $"RefreshModifierCache error: {ex.Message}");
                cachedWeakMod = false;
                cachedStrongMod = false;
            }
        }

        internal static void ScaleChompRangeResult(BigChomper instance, ref float result)
        {
            if (rangeCompatDisabled)
                return;

            try
            {
                ScaleChompRangeResultCore(instance, ref result);
            }
            catch (Exception ex) when (IsFatalCompatException(ex))
            {
                rangeCompatDisabled = true;
                LogErrorOnce("compat_range_scale", $"Disabled ChompRange scaling due to game incompatibility ({ex.GetType().Name}): {ex.Message}");
            }
            catch (Exception ex)
            {
                LogErrorOnce("range_scale", $"BigChomper.get_ChompRange Postfix error: {ex.Message}");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void ScaleChompRangeResultCore(BigChomper instance, ref float result)
        {
            if (!IsValidIl2CppObject(instance) || instance.TryCast<UltimateBigChomper>() == null)
                return;

            if (IsRangeModifierActive())
            {
                float orig = result;
                result *= RangeMultiplier;

                if (!loggedRangeActiveThisScene)
                {
                    loggedRangeActiveThisScene = true;
                    MelonLogger.Msg($"BigChomper.get_ChompRange scaled -> orig={orig:F2}, result={result:F2} ({RangeMultiplier:F2}x)");
                }
            }
        }

        internal static void HandleAdjustLightLevel(int boxX, int boxY, int level, ref int range)
        {
            if (lumosCompatDisabled)
                return;

            try
            {
                HandleAdjustLightLevelCore(boxX, boxY, level, ref range);
            }
            catch (Exception ex) when (IsFatalCompatException(ex))
            {
                lumosCompatDisabled = true;
                LogErrorOnce("compat_lumos", $"Disabled Full-Board Lumos due to game incompatibility ({ex.GetType().Name}): {ex.Message}");
            }
            catch (Exception ex)
            {
                LogErrorOnce("adjust_light_err", $"AdjustLightLevel Prefix error: {ex.Message}");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void HandleAdjustLightLevelCore(int boxX, int boxY, int level, ref int range)
        {
            if (ShouldExpandLightLevel(boxX, boxY, level, range))
            {
                int fullBoardRange = GetFullBoardRange();
                if (range < fullBoardRange)
                {
                    range = fullBoardRange;
                }
            }
        }

        internal static long CaptureSwallowedZombieHp(UltimateBigChomper chomper, Zombie zombie)
        {
            if (devourHealCompatDisabled || !DevourHealEnabled)
                return 0;

            try
            {
                return CaptureSwallowedZombieHpCore(chomper, zombie);
            }
            catch (Exception ex) when (IsFatalCompatException(ex))
            {
                devourHealCompatDisabled = true;
                LogErrorOnce("compat_chomp_prefix", $"Disabled Devour Heal/Shield due to game incompatibility ({ex.GetType().Name}): {ex.Message}");
                return 0;
            }
            catch (Exception ex)
            {
                LogErrorOnce("chomp_prefix_err", $"Chomp Prefix error: {ex.Message}");
                return 0;
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static long CaptureSwallowedZombieHpCore(UltimateBigChomper chomper, Zombie zombie)
        {
            if (!IsValidIl2CppObject(chomper) || !IsValidIl2CppObject(zombie))
                return 0;

            // Only trigger devour heal for zombies that can actually be swallowed (exclude bosses)
            if (chomper.CheckBoss(zombie))
                return 0;

            long hp = zombie.CurrentAllHealth;
            if (hp <= 0)
                hp = zombie.theHealth;
            if (hp <= 0)
                hp = zombie.theMaxHealth;

            return hp;
        }

        internal static int GetFullBoardRange()
        {
            var board = Board.Instance;
            if (IsValidIl2CppObject(board))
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
    /// heals plants in a 6x5 area (5x5 around its 2-tile Titan footprint) scaled off the swallowed
    /// zombie's HP and converts overheal to shield up to (plant.maxHealth / 2).
    /// </summary>
    [HarmonyPatch(typeof(UltimateBigChomper), nameof(UltimateBigChomper.Chomp))]
    internal static class UltimateBigChomperChompPassivePatch
    {
        [HarmonyPrefix]
        private static void Prefix(UltimateBigChomper __instance, Zombie zombie, out long __state)
        {
            __state = UltimateBigChomperFixMod.CaptureSwallowedZombieHp(__instance, zombie);
        }

        [HarmonyPostfix]
        private static void Postfix(UltimateBigChomper __instance, long __state)
        {
            if (__state <= 0 || !UltimateBigChomperFixMod.DevourHealEnabled)
                return;

            UltimateBigChomperFixMod.ApplyDevourHealAndShield(__instance, __state);
        }
    }

    /// <summary>
    /// Fixes the bugged x2 range modifier on UltimateBigChomper by scaling BigChomper.ChompRange
    /// once whenever the range modifier is unlocked.
    /// </summary>
    [HarmonyPatch(typeof(BigChomper), nameof(BigChomper.ChompRange), MethodType.Getter)]
    internal static class BigChomperRangePatch
    {
        [HarmonyPostfix]
        private static void Postfix(BigChomper __instance, ref float __result)
        {
            UltimateBigChomperFixMod.ScaleChompRangeResult(__instance, ref __result);
        }
    }

    /// <summary>
    /// Expands UltimateBigChomper's 5x5 Lumos Level aura (range >= 2) to cover the entire board.
    /// Tracks active tiles so both +level (apply) and -level (move/death cleanup) calls match
    /// without patching base Plant.Die/DieEventMustExecute/OnDestroy.
    /// </summary>
    [HarmonyPatch(typeof(CreatePlant), nameof(CreatePlant.AdjustLightLevel))]
    internal static class CreatePlantAdjustLightLevelPatch
    {
        [HarmonyPrefix]
        private static void Prefix(int boxX, int boxY, int level, ref int range)
        {
            UltimateBigChomperFixMod.HandleAdjustLightLevel(boxX, boxY, level, ref range);
        }
    }

    // Track execution context on UltimateBigChomper's own methods using Prefix/Postfix (no Finalizer)

    [HarmonyPatch(typeof(UltimateBigChomper), nameof(UltimateBigChomper.Awake))]
    internal static class UltimateBigChomperAwakeContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix() => UltimateBigChomperFixMod.EnterContext();

        [HarmonyPostfix]
        private static void Postfix() => UltimateBigChomperFixMod.ExitContext();
    }

    [HarmonyPatch(typeof(UltimateBigChomper), nameof(UltimateBigChomper.Tick))]
    internal static class UltimateBigChomperTickContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix() => UltimateBigChomperFixMod.EnterContext();

        [HarmonyPostfix]
        private static void Postfix() => UltimateBigChomperFixMod.ExitContext();
    }

    [HarmonyPatch(typeof(UltimateBigChomper), nameof(UltimateBigChomper.OnMove))]
    internal static class UltimateBigChomperOnMoveContextPatch
    {
        [HarmonyPrefix]
        private static void Prefix() => UltimateBigChomperFixMod.EnterContext();

        [HarmonyPostfix]
        private static void Postfix() => UltimateBigChomperFixMod.ExitContext();
    }
}
