#nullable enable
using Il2Cpp;

namespace InvestmentAffinityExpanded
{
    internal enum ExpansionGroup
    {
        SpVariants = 1,
        MissingSubSpecies = 2,
        StrongUltimates = 3,
        WeakUltimates = 4
    }

    internal readonly struct PlantAffinityMapping
    {
        public readonly ExpansionGroup Group;
        public readonly int PlantTypeId;
        public readonly string PlantName;
        public readonly int[] SynergyIds;

        public PlantAffinityMapping(ExpansionGroup group, int plantTypeId, string plantName, params int[] synergyIds)
        {
            Group = group;
            PlantTypeId = plantTypeId;
            PlantName = plantName;
            SynergyIds = synergyIds;
        }
    }

    /// <summary>
    /// Finalized Investment Mode Affinity expansion tables (PvZ Fusion v4.1):
    ///   - 35 missing Odyssey entities mapped to existing SynergyType 1..18
    ///   - 5 Ability-driven Ultimate plants mapped to custom SynergyType #19 (Overchargers)
    /// </summary>
    internal static class AffinityTable
    {
        // Vanilla SynergyType IDs (verified against Game v4.1 SynergyDump.json)
        internal const int ForestProtectors    = 1;
        internal const int FungalColony        = 2;
        internal const int RiverRaiders        = 3;
        internal const int TacticianSquad      = 4;
        internal const int HilltopDefenders    = 5;
        internal const int ColdCore            = 6;
        internal const int GalaxyGuardians     = 7;
        internal const int TriggerHappy        = 8;
        internal const int Demolitionists      = 9;
        internal const int Magnetrons          = 10;
        internal const int SolarConsortium     = 11;
        internal const int Bulwarks            = 12;
        internal const int PrecisionPiercers   = 13;
        internal const int Razorwires          = 14;
        internal const int Cryonicists         = 15;
        internal const int LingeringAttackers  = 16;
        internal const int Fireworkers         = 17;
        internal const int Necromancers        = 18;

        // Custom Affinity #19
        internal const int OverchargersId      = 19;
        internal const string OverchargersName = "Overchargers";
        internal static SynergyType OverchargersType => (SynergyType)OverchargersId;

        // SP Evolution unlock requirements (all 10 TravelDictionary.SpPlants -> required AdvBuff 7000..7004)
        // SP plants may only contribute to Affinities after their SP Evolution AdvBuff has been unlocked.
        internal readonly struct SpUnlockRule
        {
            public readonly int SpAdvBuffId;
            public readonly int PrimaryPlantId;
            public readonly int SecondaryPlantId;

            public SpUnlockRule(int spAdvBuffId, int primaryPlantId, int secondaryPlantId)
            {
                SpAdvBuffId = spAdvBuffId;
                PrimaryPlantId = primaryPlantId;
                SecondaryPlantId = secondaryPlantId;
            }
        }

        internal static readonly SpUnlockRule[] SpUnlockRules =
        {
            new(7000, 971, 972),   // UltimateDoomGatling + UltimateDoomScaredy
            new(7001, 963, 969),   // UltimateSunNut + UltimateJalaNut
            new(7002, 999, 5000),  // SuperThreePeater_sp + FlyingThreePeater_sp
            new(7003, 987, 988),   // UltimateSnowGatlingPuff + UltimateSunGatlingPuff
            new(7004, 5006, 5007), // SuperHypnoDoom_sp + GoldHypnoDoom_sp
        };

        internal static bool TryGetRequiredSpAdvBuff(PlantType pt, out int spAdvBuffId)
        {
            int id = (int)pt;
            for (int i = 0; i < SpUnlockRules.Length; i++)
            {
                var r = SpUnlockRules[i];
                if (r.PrimaryPlantId == id || r.SecondaryPlantId == id)
                {
                    spAdvBuffId = r.SpAdvBuffId;
                    return true;
                }
            }
            spAdvBuffId = 0;
            return false;
        }

        internal static readonly int[] OverchargersPlantIds =
        {
            933, // UltimateCactus
            958, // UltimateCattail
            981, // UltimateIceDoom
            985, // UltimateHelmetGatling
            986, // UltimatePortalSniper
        };

        internal static bool IsOverchargersPlant(PlantType pt)
        {
            int id = (int)pt;
            for (int i = 0; i < OverchargersPlantIds.Length; i++)
            {
                if (OverchargersPlantIds[i] == id)
                    return true;
            }
            return false;
        }

        internal static readonly PlantAffinityMapping[] ExistingAffinityMappings =
        {
            // Group 1: Missing Weak-Ultimate SP Variants (6 entities — inherit base affinities)
            new(ExpansionGroup.SpVariants, 999,  "SuperThreePeater_sp",     RiverRaiders, Fireworkers, PrecisionPiercers),
            new(ExpansionGroup.SpVariants, 5000, "FlyingThreePeater_sp",    RiverRaiders, Fireworkers),
            new(ExpansionGroup.SpVariants, 987,  "UltimateSnowGatlingPuff", FungalColony, Cryonicists),
            new(ExpansionGroup.SpVariants, 988,  "UltimateSunGatlingPuff",  FungalColony, SolarConsortium, TriggerHappy),
            new(ExpansionGroup.SpVariants, 5006, "SuperHypnoDoom_sp",       FungalColony, Necromancers, Demolitionists),
            new(ExpansionGroup.SpVariants, 5007, "GoldHypnoDoom_sp",        FungalColony, Necromancers, SolarConsortium),

            // Group 2: Missing Sub-Species whose primary plant already has affinities (7 entities; UltimateRedLunar excluded)
            new(ExpansionGroup.MissingSubSpecies, 991, "UltimateCornFume",      HilltopDefenders, Fireworkers, LingeringAttackers),
            new(ExpansionGroup.MissingSubSpecies, 980, "UltimateBamboo",        ColdCore, Bulwarks, Razorwires),
            new(ExpansionGroup.MissingSubSpecies, 981, "UltimateIceDoom",       GalaxyGuardians, Cryonicists, Demolitionists),
            new(ExpansionGroup.MissingSubSpecies, 996, "UltimateFireSeaShroom", TacticianSquad, Fireworkers, TriggerHappy),
            new(ExpansionGroup.MissingSubSpecies, 990, "UltimateJalaPuff",      RiverRaiders, Bulwarks),
            new(ExpansionGroup.MissingSubSpecies, 982, "GoldThreePlantern",     TacticianSquad, SolarConsortium),
            new(ExpansionGroup.MissingSubSpecies, 978, "SuperCaltropPot",       HilltopDefenders, Razorwires),

            // Group 3: Strong-Ultimate lines completely missing affinities (5 lines — 8 entities)
            new(ExpansionGroup.StrongUltimates, 941,  "UltimateKelp",          RiverRaiders, SolarConsortium),
            new(ExpansionGroup.StrongUltimates, 5003, "UltimatePresentKelp",   RiverRaiders, SolarConsortium, TriggerHappy),
            new(ExpansionGroup.StrongUltimates, 984,  "UltimateLanternSplit",  TacticianSquad, GalaxyGuardians, PrecisionPiercers),
            new(ExpansionGroup.StrongUltimates, 989,  "UltimateGarlicSplit",   GalaxyGuardians, PrecisionPiercers, LingeringAttackers),
            new(ExpansionGroup.StrongUltimates, 985,  "UltimateHelmetGatling", ForestProtectors, TriggerHappy),
            new(ExpansionGroup.StrongUltimates, 986,  "UltimatePortalSniper",  GalaxyGuardians, PrecisionPiercers),
            new(ExpansionGroup.StrongUltimates, 997,  "UltimateHugeNut",       Bulwarks, Razorwires),
            new(ExpansionGroup.StrongUltimates, 5004, "UltimateFurnace",       ColdCore),

            // Group 4: Weak-Ultimate lines completely missing affinities (9 lines — 14 entities)
            new(ExpansionGroup.WeakUltimates, 956,  "DeathChomper",           LingeringAttackers),
            new(ExpansionGroup.WeakUltimates, 983,  "DeathMine",             TacticianSquad),
            new(ExpansionGroup.WeakUltimates, 979,  "BambooDragon",          Fireworkers, Demolitionists),
            new(ExpansionGroup.WeakUltimates, 5005, "DragonPot",             HilltopDefenders, Fireworkers),
            new(ExpansionGroup.WeakUltimates, 992,  "UltimateIceShroom",     Demolitionists, Cryonicists),
            new(ExpansionGroup.WeakUltimates, 995,  "UltimateIceShroom2",    Cryonicists, LingeringAttackers),
            new(ExpansionGroup.WeakUltimates, 993,  "HypnoCattailGirl",      Necromancers, TriggerHappy),
            new(ExpansionGroup.WeakUltimates, 994,  "HypnoCattailGirl_land", Necromancers, TriggerHappy),
            new(ExpansionGroup.WeakUltimates, 998,  "SuperHurricaneBlover",  TacticianSquad, LingeringAttackers),
            new(ExpansionGroup.WeakUltimates, 5001, "MagicSnowPea2",         ForestProtectors, Cryonicists),
            new(ExpansionGroup.WeakUltimates, 5002, "EndPumpiner",           Bulwarks, Razorwires),
            new(ExpansionGroup.WeakUltimates, 5008, "MagnetSquashNut",       Magnetrons, Bulwarks),
            new(ExpansionGroup.WeakUltimates, 5009, "BigDoomNut",            Bulwarks, Razorwires),
            new(ExpansionGroup.WeakUltimates, 5010, "LongDoomCaltrop",       Bulwarks, Razorwires),
        };
    }
}
