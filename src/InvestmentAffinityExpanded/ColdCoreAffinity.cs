#nullable enable
using System;
using System.Runtime.CompilerServices;
using Il2Cpp;
using UnityEngine;

namespace InvestmentAffinityExpanded
{
    /// <summary>
    /// Custom gameplay implementation for #6 Cold Core Capstone Milestone (3/3):
    ///   - Pool: UltimateSpruce (947), UltimateBamboo (980), UltimateFurnace (5004)
    ///   - Tier (1) [Vanilla]: Freeze & glaciation immunity on Snow maps
    ///   - Tier (3) [Capstone]: Global +25% Independent DMG, +15% DMG Reduction,
    ///     and every 20s unleashes a Glacial Pulse chilling and damaging all zombies.
    /// </summary>
    internal static class ColdCoreAffinity
    {
        private const float PulseIntervalSeconds = 20.0f;
        private const float GlobalDmgMultiplier = 1.25f;
        private const float GlobalTakenMultiplier = 0.85f;
        private const int MinPulseDamage = 300;
        private const int MaxPulseDamage = 4000;
        private const int MaxVfxPerPulse = 12;

        private static float _pulseTimer;
        private static bool _inGlacialPulse;

        internal static void ResetRuntimeState()
        {
            _pulseTimer = 0f;
            _inGlacialPulse = false;
        }

        internal static bool IsCapstoneActive()
            => ExpandedMilestones.IsCapstoneActive(AffinityTable.ColdCore);

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnZombieTakeDamagePrefix(ref int theDamage)
        {
            if (_inGlacialPulse || theDamage <= 0)
                return;
            if (!IsCapstoneActive())
                return;

            long scaled = (long)Math.Round(theDamage * (double)GlobalDmgMultiplier);
            if (scaled > int.MaxValue) scaled = int.MaxValue;
            theDamage = Math.Max(theDamage, (int)scaled);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void OnPlantTakeDamagePrefix(ref int damage)
        {
            if (damage <= 1)
                return;
            if (!IsCapstoneActive())
                return;

            int reduced = (int)Math.Round(damage * (double)GlobalTakenMultiplier);
            damage = Math.Max(1, reduced);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        internal static void Tick()
        {
            if (!IsCapstoneActive())
            {
                _pulseTimer = 0f;
                return;
            }

            var board = Board.Instance;
            if (!InvestmentAffinityExpandedMod.IsValid(board) || board!.over)
            {
                _pulseTimer = 0f;
                return;
            }

            float dt = Time.deltaTime;
            if (dt <= 0f || Time.timeScale <= 0f)
                return;

            _pulseTimer += dt;
            if (_pulseTimer < PulseIntervalSeconds)
                return;

            _pulseTimer -= PulseIntervalSeconds;
            TriggerGlacialPulse(board);
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void TriggerGlacialPulse(Board board)
        {
            var zombies = board.zombieArray;
            if (zombies == null || zombies.Count == 0)
                return;

            var pm = ParticleManager.Instance;
            bool hasPm = InvestmentAffinityExpandedMod.IsValid(pm);
            int affected = 0;
            int vfxSpawned = 0;

            _inGlacialPulse = true;
            try
            {
                // Snapshot count & walk backwards in case a zombie dies and mutates zombieArray
                for (int i = zombies.Count - 1; i >= 0; i--)
                {
                    if (i >= zombies.Count)
                        continue;

                    var z = zombies[i];
                    if (!IsPulseTargetable(z))
                        continue;

                    try
                    {
                        z!.SetCold(4.0f, 1, false);
                        z.AddfreezeLevel(20, 0);

                        if (hasPm && vfxSpawned < MaxVfxPerPulse)
                        {
                            try
                            {
                                pm!.SetParticle(ParticleType.SnowPeaSplat, z.ColliderCenter, z.Row, true, 1.15f);
                                vfxSpawned++;
                            }
                            catch { }
                        }

                        long hpShare = z.TotalAllHealth / 33L;
                        int dmg = (int)Math.Clamp(hpShare, MinPulseDamage, MaxPulseDamage);
                        z.TakeDamage(dmg, null, DamageType.Normal, PlantType.UltimateSpruce, false);
                        affected++;
                    }
                    catch { }
                }

                if (affected > 0 && hasPm)
                {
                    try
                    {
                        Vector2 center = new Vector2(
                            (board.boardMinX + board.boardMaxX) * 0.5f,
                            (board.boardMinY + board.boardMaxY) * 0.5f);
                        pm!.SetParticle(ParticleType.IceImpact, center, 0, true, 1.8f);
                        pm.SetParticle(ParticleType.ShockWave, center, 0, true, 1.6f);
                    }
                    catch { }
                }
            }
            finally
            {
                _inGlacialPulse = false;
            }

            if (affected > 0 && InvestmentAffinityExpandedMod.LogExpandedMilestones)
            {
                InvestmentAffinityExpandedMod.LogInfo(
                    $"[ColdCore (3/3)] Glacial Pulse chilled & struck {affected} zombie(s).");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static bool IsPulseTargetable(Zombie? z)
        {
            if (!InvestmentAffinityExpandedMod.IsValid(z) || z == null)
                return false;

            try
            {
                var go = z.gameObject;
                if (!InvestmentAffinityExpandedMod.IsValid(go) || go == null || !go.activeInHierarchy)
                    return false;

                if (z.beforeDying || z.theStatus == ZombieStatus.Dying || z.theHealth <= 0 || z.isMindControlled)
                    return false;

                return true;
            }
            catch
            {
                return false;
            }
        }
    }
}
