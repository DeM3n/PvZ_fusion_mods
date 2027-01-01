#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;

namespace PvZModTools;

public static class CheckCompat
{
    private static int _broken;
    private static int _warnings;

    public static int Main(string[] args)
    {
        string dllPath = args.Length > 0 ? args[0] : Path.Combine("lib", "Game", "Assembly-CSharp.dll");
        if (!File.Exists(dllPath))
        {
            Console.Error.WriteLine($"[BROKEN] DLL not found: {dllPath}");
            return 1;
        }

        Console.WriteLine($"Checking mod compatibility against: {dllPath}");
        Console.WriteLine(new string('=', 60));

        using var fs = File.OpenRead(dllPath);
        using var pe = new PEReader(fs);
        var r = pe.GetMetadataReader();

        // Index all Il2Cpp types
        var types = new Dictionary<string, TypeDefinition>(StringComparer.Ordinal);
        foreach (var th in r.TypeDefinitions)
        {
            var td = r.GetTypeDefinition(th);
            if (r.GetString(td.Namespace) == "Il2Cpp")
                types[r.GetString(td.Name)] = td;
        }

        bool HasMethod(string typeName, string methodName) =>
            types.TryGetValue(typeName, out var td) &&
            td.GetMethods().Any(mh => r.GetString(r.GetMethodDefinition(mh).Name) == methodName);

        bool HasProp(string typeName, string propName) =>
            types.TryGetValue(typeName, out var td) &&
            td.GetProperties().Any(ph => r.GetString(r.GetPropertyDefinition(ph).Name) == propName);

        bool HasEnumMember(string enumName, string memberName) =>
            types.TryGetValue(enumName, out var td) &&
            td.GetFields().Any(fh => r.GetString(r.GetFieldDefinition(fh).Name) == memberName);

        List<int> GetEnumValues(string enumName)
        {
            var vals = new List<int>();
            if (!types.TryGetValue(enumName, out var td)) return vals;
            foreach (var fh in td.GetFields())
            {
                var fd = r.GetFieldDefinition(fh);
                if (r.GetString(fd.Name) == "value__") continue;
                var ch = fd.GetDefaultValue();
                if (!ch.IsNil)
                    vals.Add(r.GetBlobReader(r.GetConstant(ch).Value).ReadInt32());
            }
            return vals;
        }

        void RequireMethod(string mod, string typeName, string methodName)
        {
            if (HasMethod(typeName, methodName))
                Console.WriteLine($"  [OK]     {typeName}.{methodName}()");
            else
            {
                _broken++;
                Console.WriteLine($"  [BROKEN] [{mod}] Missing method: {typeName}.{methodName}()");
            }
        }

        void RequireProp(string mod, string typeName, string propName)
        {
            if (HasProp(typeName, propName))
                Console.WriteLine($"  [OK]     {typeName}.{propName}");
            else
            {
                _broken++;
                Console.WriteLine($"  [BROKEN] [{mod}] Missing property: {typeName}.{propName}");
            }
        }

        void RequirePlantType(string mod, string plantTypeName)
        {
            if (!HasEnumMember("PlantType", plantTypeName))
            {
                _broken++;
                Console.WriteLine($"  [BROKEN] [{mod}] Missing PlantType.{plantTypeName}");
            }
        }

        // 1. CharmatronAutoFeed
        Console.WriteLine("\n[1] CharmatronAutoFeed");
        RequireProp("CharmatronAutoFeed", "BoardEntity", "plants");
        RequirePlantType("CharmatronAutoFeed", "UltimateHypno");
        RequireProp("CharmatronAutoFeed", "UltimateHypno", "mag2");
        RequireProp("CharmatronAutoFeed", "UltimateHypno", "mag3");
        RequireMethod("CharmatronAutoFeed", "UltimateHypno", "UseItem");
        RequireProp("CharmatronAutoFeed", "Bucket", "theBucketType");
        RequireMethod("CharmatronAutoFeed", "Bucket", "AutoStorage");
        RequireMethod("CharmatronAutoFeed", "Bucket", "Die");
        RequireMethod("CharmatronAutoFeed", "TravelMgr", "StrongUltiPlantBuffUnlock");
        RequireMethod("CharmatronAutoFeed", "Lawnf", "TravelUltimate");

        // 2. UltimateBigChomperFix
        Console.WriteLine("\n[2] UltimateBigChomperFix");
        RequirePlantType("UltimateBigChomperFix", "UltimateBigChomper");
        RequireMethod("UltimateBigChomperFix", "PlantDataManager", "Init");
        RequireProp("UltimateBigChomperFix", "PlantDataManager", "PlantData_Default");
        RequireMethod("UltimateBigChomperFix", "PlantDataManager", "GetPlantData");
        RequireMethod("UltimateBigChomperFix", "UltimateBigChomper", "Chomp");
        RequireMethod("UltimateBigChomperFix", "UltimateBigChomper", "Awake");
        RequireMethod("UltimateBigChomperFix", "UltimateBigChomper", "Tick");
        RequireMethod("UltimateBigChomperFix", "UltimateBigChomper", "OnMove");
        RequireProp("UltimateBigChomperFix", "BigChomper", "ChompRange");
        RequireMethod("UltimateBigChomperFix", "CreatePlant", "AdjustLightLevel");

        // 3. SynergyIconPreview
        Console.WriteLine("\n[3] SynergyIconPreview");
        RequireMethod("SynergyIconPreview", "TravelStoreWindow", "SetType");
        RequireMethod("SynergyIconPreview", "TravelStoreWindow", "Clear");
        RequireProp("SynergyIconPreview", "BaseWindow", "show");
        RequireMethod("SynergyIconPreview", "BaseWindow", "SetPlant");
        RequireMethod("SynergyIconPreview", "AlmanacBuffMenu", "InitComboBuffs");
        RequireMethod("SynergyIconPreview", "AlmanacBuffMenu", "OnCardClick");
        RequireMethod("SynergyIconPreview", "AlmanacBuffMenu", "SetPlant");
        RequireProp("SynergyIconPreview", "AlmanacBuffMenu", "comboBuffs");
        RequireProp("SynergyIconPreview", "AlmanacBuffMenu", "cardInfos");
        RequireProp("SynergyIconPreview", "AlmanacBuffMenu", "tempShow");
        RequireProp("SynergyIconPreview", "AlmanacBuffMenu", "axis");
        RequireMethod("SynergyIconPreview", "TravelBuffOptionButton", "SetBuff");
        RequireMethod("SynergyIconPreview", "TravelBuffOptionButton", "Clear");
        RequireMethod("SynergyIconPreview", "TravelBuffOptionButton", "SetPlant");
        RequireProp("SynergyIconPreview", "TravelBuffOptionButton", "show");
        RequireMethod("SynergyIconPreview", "TravelLookBuff", "SetBuff");
        RequireMethod("SynergyIconPreview", "TravelLookBuff", "Clear");

        string[] synergyPlants =
        {
            "UltimateChomper", "UltimateTallNut",
            "UltimateStar", "UltimateCabbage", "UltimateLunarCabbage",
            "UltimateGatling", "UltimateTorch",
            "UltimateWinterMelon", "UltimateCorn",
            "UltimateExplodeCannon", "UltimateJalaNut",
            "UltimateGatlingBlover", "GatlingDoomScaredy",
            "UltimateLanternSplit", "UltimatePlantern",
            "UltimateMelonPuff", "UltimateSnowGatlingPuff",
            "UltimateFume", "UltimateSpring",
            "UltimateStarTorch", "SuperThreePeater_sp"
        };
        int brokenBeforePlants = _broken;
        foreach (var p in synergyPlants) RequirePlantType("SynergyIconPreview", p);
        if (_broken == brokenBeforePlants)
            Console.WriteLine($"  [OK]     All {synergyPlants.Length} Synergy PlantType enum entries present");

        // 4. LaserPumpkinOmniInherit
        Console.WriteLine("\n[4] LaserPumpkinOmniInherit");
        RequireProp("LaserPumpkinOmniInherit", "BoardEntity", "plants");
        RequirePlantType("LaserPumpkinOmniInherit", "IFVPumpkin");
        RequirePlantType("LaserPumpkinOmniInherit", "UltimatePumpkin");
        RequirePlantType("LaserPumpkinOmniInherit", "CherryUltimatePumpkin");
        RequireMethod("LaserPumpkinOmniInherit", "MagnetSystem", "MagnetSystemUpdate");
        RequireMethod("LaserPumpkinOmniInherit", "MagnetSystem", "GetPlants");
        RequireProp("LaserPumpkinOmniInherit", "MagnetSystem", "systems");
        RequireProp("LaserPumpkinOmniInherit", "MagnetSystem", "plants");
        RequireMethod("LaserPumpkinOmniInherit", "Plant", "UpdateMagnetCount");
        RequireProp("LaserPumpkinOmniInherit", "Plant", "magnetCount");
        RequireMethod("LaserPumpkinOmniInherit", "Plant", "GetShield");
        RequireProp("LaserPumpkinOmniInherit", "Plant", "theShieldHealth");
        RequireMethod("LaserPumpkinOmniInherit", "UltimatePumpkin", "Samer");
        RequireMethod("LaserPumpkinOmniInherit", "SuperPumpkin", "Start");
        RequireMethod("LaserPumpkinOmniInherit", "Board", "StartNextRound");
        RequireProp("LaserPumpkinOmniInherit", "TravelMgr", "AdvBuffData");
        RequireMethod("LaserPumpkinOmniInherit", "TravelMgr", "GetNormalBuff");
        RequireMethod("LaserPumpkinOmniInherit", "TravelMgr", "RemoveNormalBuff");
        RequireMethod("LaserPumpkinOmniInherit", "Lawnf", "TravelAdvanced");

        // 5. AffinityHudTFT
        Console.WriteLine("\n[5] AffinityHudTFT");
        RequireMethod("AffinityHudTFT", "SynergyDisplay", "Start");
        RequireMethod("AffinityHudTFT", "SynergyDisplay", "UpdateText");
        RequireMethod("AffinityHudTFT", "SynergyDisplay", "OnPointerClick");
        RequireMethod("AffinityHudTFT", "SynergyDisplay", "GetText");
        RequireProp("AffinityHudTFT", "SynergyDisplay", "content");
        RequireProp("AffinityHudTFT", "SynergyDisplay", "text");
        RequireProp("AffinityHudTFT", "SynergyDisplay", "leftButton");
        RequireProp("AffinityHudTFT", "SynergyDisplay", "rightButton");
        RequireMethod("AffinityHudTFT", "SynergyManager", "UpdateActiveSynergies");
        RequireMethod("AffinityHudTFT", "SynergyManager", "GetAllSynergyTypes");
        RequireMethod("AffinityHudTFT", "SynergyManager", "GetSynergyPlantCount");
        RequireMethod("AffinityHudTFT", "SynergyManager", "GetPlantsBySynergy");
        RequireMethod("AffinityHudTFT", "SynergyManager", "GetAllPlantsBySynergy");
        RequireProp("AffinityHudTFT", "TravelMgr", "SynergysData");
        RequireMethod("AffinityHudTFT", "TravelMgr", "GetText");
        RequireMethod("AffinityHudTFT", "BaseSynergyData", "GetAllData");
        RequireMethod("AffinityHudTFT", "BaseSynergyData", "GetMaxCount");
        RequireProp("AffinityHudTFT", "SynergyLevelData", "ActiveCount");
        RequireProp("AffinityHudTFT", "SynergyLevelData", "Description");
        RequireMethod("AffinityHudTFT", "SynergyNode", "InitNode");
        RequireProp("AffinityHudTFT", "SynergyNode", "synergyType");
        RequireProp("AffinityHudTFT", "SynergyNode", "synergyTitle");
        RequireProp("AffinityHudTFT", "GameAPP", "spritePrefab");
        RequireProp("AffinityHudTFT", "GameAPP", "resourcesManager");

        // 6. InvestmentAffinityExpanded
        Console.WriteLine("\n[6] InvestmentAffinityExpanded");
        RequireMethod("InvestmentAffinityExpanded", "SynergyManager", "InitializePlantSynergies");
        RequireMethod("InvestmentAffinityExpanded", "SynergyManager", "AddPlantSynergy");
        RequireMethod("InvestmentAffinityExpanded", "SynergyManager", "UpdateActiveSynergies");
        RequireMethod("InvestmentAffinityExpanded", "SynergyManager", "GetAllSynergyTypes");
        RequireProp("InvestmentAffinityExpanded", "SynergyManager", "_plantSynergies");
        RequireProp("InvestmentAffinityExpanded", "SynergyManager", "_activeSynergies");
        RequireProp("InvestmentAffinityExpanded", "SynergyManager", "_allSynergies");
        RequireMethod("InvestmentAffinityExpanded", "BaseSynergyData", "GetSynergyType");
        RequireMethod("InvestmentAffinityExpanded", "BaseSynergyData", "GetAllData");
        RequireMethod("InvestmentAffinityExpanded", "BaseSynergyData", "GetData");
        RequireMethod("InvestmentAffinityExpanded", "BaseSynergyData", "GetMaxCount");
        RequireMethod("InvestmentAffinityExpanded", "BaseSynergyData", "OnBoardEnd");
        RequireMethod("InvestmentAffinityExpanded", "BaseBuffData", "OnBoardStart");
        RequireProp("InvestmentAffinityExpanded", "TravelMgr", "SynergysData");
        RequireProp("InvestmentAffinityExpanded", "TravelData", "advBuffs");
        RequireMethod("InvestmentAffinityExpanded", "Lawnf", "TravelAdvanced");
        RequireMethod("InvestmentAffinityExpanded", "SynergyDisplay", "GetText");
        RequireMethod("InvestmentAffinityExpanded", "SynergyNode", "InitNode");
        RequireMethod("InvestmentAffinityExpanded", "UltimateCactus", "StartShooting");
        RequireMethod("InvestmentAffinityExpanded", "UltimateCactus", "StopShooting");
        RequireMethod("InvestmentAffinityExpanded", "UltimateCactus", "Shoot2");
        RequireMethod("InvestmentAffinityExpanded", "UltimateCattail", "AnimLaserUp");
        RequireMethod("InvestmentAffinityExpanded", "UltimateCattail", "AnimLaserOver");
        RequireMethod("InvestmentAffinityExpanded", "UltimateCattail", "AttributeEvent");
        RequireMethod("InvestmentAffinityExpanded", "UltimateCattail", "ChargeByFire");
        RequireMethod("InvestmentAffinityExpanded", "UltimateIceDoom", "AnimPortal");
        RequireMethod("InvestmentAffinityExpanded", "UltimateIceDoom", "Explode");
        RequireMethod("InvestmentAffinityExpanded", "UltimateIceDoom", "ActionOnZombie");
        RequireMethod("InvestmentAffinityExpanded", "SuperSnowGatling", "SuperShoot");
        RequireProp("InvestmentAffinityExpanded", "SuperSnowGatling", "timer");
        RequireMethod("InvestmentAffinityExpanded", "PortalSniper", "OnPlantShoot");
        RequireMethod("InvestmentAffinityExpanded", "PortalSniper", "Shoot1");
        RequireMethod("InvestmentAffinityExpanded", "PortalSniper", "AttackZombie");
        RequireProp("InvestmentAffinityExpanded", "Plant", "attributeCount");
        RequireMethod("InvestmentAffinityExpanded", "Zombie", "TakeDamage");
        RequireMethod("InvestmentAffinityExpanded", "Zombie", "SetCold");
        RequireMethod("InvestmentAffinityExpanded", "Zombie", "AddfreezeLevel");
        RequireProp("InvestmentAffinityExpanded", "Zombie", "TotalAllHealth");
        RequireProp("InvestmentAffinityExpanded", "Zombie", "beforeDying");
        RequireProp("InvestmentAffinityExpanded", "Zombie", "theStatus");
        RequireMethod("InvestmentAffinityExpanded", "Plant", "TakeDamage");
        RequireMethod("InvestmentAffinityExpanded", "TravelStore", "Start");
        RequireProp("InvestmentAffinityExpanded", "TravelStore", "refreshCount");
        RequireProp("InvestmentAffinityExpanded", "TravelData", "extraRefreshCount");
        RequireProp("InvestmentAffinityExpanded", "TravelData", "pointsBonus");
        RequireProp("InvestmentAffinityExpanded", "TravelData", "moreLuckyStrike");
        RequireMethod("InvestmentAffinityExpanded", "TravelData", "AddDamage");
        RequireMethod("InvestmentAffinityExpanded", "TravelData", "GetDamageMultiplier");
        RequireProp("InvestmentAffinityExpanded", "Board", "maxSun");
        RequireProp("InvestmentAffinityExpanded", "Board", "maxMoney");
        RequireProp("InvestmentAffinityExpanded", "Board", "sunEfficiency");
        RequireProp("InvestmentAffinityExpanded", "Board", "moneyEfficiency");
        RequireProp("InvestmentAffinityExpanded", "Board", "bulletStrikeP");
        RequireProp("InvestmentAffinityExpanded", "Board", "zombieArray");
        RequireProp("InvestmentAffinityExpanded", "TravelMgr", "luckyStrike");
        RequireProp("InvestmentAffinityExpanded", "TravelMgr", "damageAmplification");
        RequireMethod("InvestmentAffinityExpanded", "ParticleManager", "SetParticle");
        RequireProp("InvestmentAffinityExpanded", "ParticleManager", "Instance");

        string[] expandedPlants =
        {
            "UltimateCactus", "UltimateCattail", "UltimateIceDoom", "UltimateHelmetGatling", "UltimatePortalSniper",
            "SuperThreePeater_sp", "FlyingThreePeater_sp", "UltimateSnowGatlingPuff", "UltimateSunGatlingPuff",
            "SuperHypnoDoom_sp", "GoldHypnoDoom_sp", "UltimateCornFume", "UltimateBamboo", "UltimateFireSeaShroom",
            "UltimateJalaPuff", "GoldThreePlantern", "SuperCaltropPot", "UltimateKelp", "UltimatePresentKelp",
            "UltimateLanternSplit", "UltimateGarlicSplit", "UltimateHugeNut", "UltimateFurnace",
            "DeathChomper", "DeathMine", "BambooDragon", "DragonPot", "UltimateIceShroom", "UltimateIceShroom2",
            "HypnoCattailGirl", "HypnoCattailGirl_land", "SuperHurricaneBlover", "MagicSnowPea2",
            "EndPumpiner", "MagnetSquashNut", "BigDoomNut", "LongDoomCaltrop"
        };
        int brokenBeforeExpanded = _broken;
        foreach (var p in expandedPlants) RequirePlantType("InvestmentAffinityExpanded", p);
        if (_broken == brokenBeforeExpanded)
            Console.WriteLine($"  [OK]     All {expandedPlants.Length} InvestmentAffinityExpanded PlantType enum entries present");

        // 7. UltimatePortalSniperFix
        Console.WriteLine("\n[7] UltimatePortalSniperFix");
        RequirePlantType("UltimatePortalSniperFix", "UltimatePortalSniper");
        RequireMethod("UltimatePortalSniperFix", "PortalSniper", "OnPlantShoot");
        RequireMethod("UltimatePortalSniperFix", "PortalSniper", "Shoot1");
        RequireMethod("UltimatePortalSniperFix", "PortalSniper", "AttackZombie");
        RequireMethod("UltimatePortalSniperFix", "SniperPea", "SearchZombie");
        RequireMethod("UltimatePortalSniperFix", "SniperPea", "SearchUniqueZombie");
        RequireProp("UltimatePortalSniperFix", "SniperPea", "attackCount");
        RequireProp("UltimatePortalSniperFix", "Plant", "attributeCount");
        RequireProp("UltimatePortalSniperFix", "Plant", "targetZombie");
        RequireMethod("UltimatePortalSniperFix", "Zombie", "SetPortaled");
        RequireMethod("UltimatePortalSniperFix", "Zombie", "TakeDamage");
        RequireProp("UltimatePortalSniperFix", "Zombie", "theHealth");
        RequireProp("UltimatePortalSniperFix", "Zombie", "theFirstArmorHealth");
        RequireProp("UltimatePortalSniperFix", "Zombie", "theSecondArmorHealth");
        RequireProp("UltimatePortalSniperFix", "Zombie", "theStatus");
        RequireProp("UltimatePortalSniperFix", "Zombie", "beforeDying");
        RequireMethod("UltimatePortalSniperFix", "Entity", "HasBuff");
        RequireMethod("UltimatePortalSniperFix", "Entity", "RemoveBuff");
        RequireProp("UltimatePortalSniperFix", "Board", "zombieArray");
        RequireMethod("UltimatePortalSniperFix", "Lawnf", "TravelUltimate");

        // 8. Silent Drift Checks (Enum Sizes / ID Blocks)
        Console.WriteLine("\n[8] Silent Drift Checks (Enums & ID Blocks)");
        var ultiVals = GetEnumValues("UltiBuff");
        if (ultiVals.Count == 56)
            Console.WriteLine($"  [OK]     UltiBuff count = {ultiVals.Count} (28 Ultimate plants)");
        else
        {
            _warnings++;
            Console.WriteLine($"  [WARN]   UltiBuff count changed: expected 56, found {ultiVals.Count} (new Ultimate plants added?)");
        }

        var adv3000 = GetEnumValues("AdvBuff").Where(v => v >= 3000 && v < 4000).OrderBy(v => v).ToList();
        if (adv3000.Count == 11 && adv3000.First() == 3000 && adv3000.Last() == 3010)
            Console.WriteLine($"  [OK]     AdvBuff Synergy block (3000..3010) = {adv3000.Count} entries");
        else
        {
            _warnings++;
            Console.WriteLine($"  [WARN]   AdvBuff 3000-block changed: found {adv3000.Count} entries ({string.Join(", ", adv3000)}) — update SynergyIconPreview.ExactIdPairs!");
        }

        Console.WriteLine(new string('=', 60));
        Console.WriteLine($"Result: {_broken} BROKEN, {_warnings} WARNING(S)");
        return _broken > 0 ? 1 : 0;
    }
}
