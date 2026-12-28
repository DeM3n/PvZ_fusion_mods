#nullable enable
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Runtime.CompilerServices;
using System.Text;
using HarmonyLib;
using Il2Cpp;
using MelonLoader;
using UnityEngine;

[assembly: MelonInfo(typeof(WeakUltiDumper.WeakUltiDumperMod), "WeakUltiDumper", "1.0.4", "DeM3n")]
[assembly: MelonGame(null, null)]

namespace WeakUltiDumper
{
    /// <summary>
    /// Zero-extra-dependency MelonLoader runtime dumper for Weak-Ultimate / Sub-Odyssey plants.
    /// Uses ONLY System.Private.CoreLib + MelonLoader + Il2Cpp game assemblies (identical refs to working mods).
    /// </summary>
    public class WeakUltiDumperMod : MelonMod
    {
        private const string WorkspaceDumpPath = @"d:\PvZMod\tools\WeakUltiDumper\WeakUltiDump.json";
        private const string WorkspaceSynergyDumpPath = @"d:\PvZMod\tools\WeakUltiDumper\SynergyDump.json";

        private static MelonLogger.Instance? _log;
        private static bool _initialDumpDone;
        private static bool _almanacDumpDone;
        private static bool _synergyDumpDone;
        private static int _lastLoggedPopulated = -1;
        private static float _nextPollTime;
        private static string _lastScene = "";
        private static List<Dictionary<string, object?>>? _cachedAlmanacWeakUlti;
        private static List<Dictionary<string, object?>>? _cachedAlmanacStrongUlti;

        public override void OnInitializeMelon()
        {
            _log = LoggerInstance;
            try
            {
                var initCards = AccessTools.Method(typeof(AlmanacBuffMenu), nameof(AlmanacBuffMenu.InitCards));
                if (initCards != null)
                {
                    HarmonyInstance.Patch(initCards, postfix: new HarmonyMethod(typeof(WeakUltiDumperMod), nameof(OnAlmanacInitCardsPostfix)));
                }
            }
            catch (Exception ex)
            {
                _log?.Warning($"[WeakUltiDumper] Optional AlmanacBuffMenu.InitCards hook skipped: {ex.Message}");
            }

            try
            {
                var initSyn = AccessTools.Method(typeof(SynergyManager), nameof(SynergyManager.InitializePlantSynergies));
                if (initSyn != null)
                {
                    HarmonyInstance.Patch(initSyn, postfix: new HarmonyMethod(typeof(WeakUltiDumperMod), nameof(OnSynergyInitPostfix)));
                }
            }
            catch (Exception ex)
            {
                _log?.Warning($"[WeakUltiDumper] Optional SynergyManager.InitializePlantSynergies hook skipped: {ex.Message}");
            }

            _log?.Msg("[WeakUltiDumper] v1.0.4 initialized. Waiting for TravelDictionary / SynergyManager / SynergysData (18/18)...");
        }

        public override void OnSceneWasLoaded(int buildIndex, string sceneName)
        {
            _lastScene = sceneName ?? "";
            _nextPollTime = Time.realtimeSinceStartup + 0.5f;
        }

        public override void OnUpdate()
        {
            if (_initialDumpDone && _synergyDumpDone)
                return;

            if (Time.realtimeSinceStartup < _nextPollTime)
                return;

            _nextPollTime = Time.realtimeSinceStartup + 0.5f;

            try
            {
                if (!_initialDumpDone)
                    PollAndDumpCore();
                if (!_synergyDumpDone)
                    PollSynergyDumpCore();
            }
            catch (Exception ex)
            {
                _log?.Warning($"[WeakUltiDumper] Poll wait error: {ex.Message}");
            }
        }

        private static void OnSynergyInitPostfix(SynergyManager __instance)
        {
            if (_synergyDumpDone || __instance == null)
                return;

            try
            {
                if (CountPopulatedSynergyData() >= 18)
                    PerformSynergyDump(__instance, "InitializePlantSynergies");
            }
            catch (Exception ex)
            {
                _log?.Warning($"[WeakUltiDumper] Synergy postfix dump error: {ex.Message}");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static int CountPopulatedSynergyData()
        {
            var dataMap = TravelMgr.SynergysData;
            if (dataMap == null || dataMap.Count == 0)
                return 0;

            int populated = 0;
            foreach (var kv in dataMap)
            {
                if (kv.Key == SynergyType.None || kv.Value == null)
                    continue;
                try
                {
                    var lvls = kv.Value.GetAllData();
                    if (lvls != null && lvls.Count > 0)
                        populated++;
                }
                catch { }
            }
            return populated;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void PollSynergyDumpCore()
        {
            var mgr = SynergyManager.Instance;
            if (mgr == null)
                return;

            int mapCount = mgr._plantSynergies?.Count ?? 0;
            int allCount = mgr._allSynergies?.Count ?? 0;
            if (mapCount == 0 && allCount == 0)
            {
                try { mgr.InitializePlantSynergies(); } catch { }
                mapCount = mgr._plantSynergies?.Count ?? 0;
                allCount = mgr._allSynergies?.Count ?? 0;
            }

            if (mapCount == 0 && allCount == 0)
                return;

            // Wait until all 18 BaseSynergyData entries in TravelMgr.SynergysData have tier descriptions loaded
            int populated = CountPopulatedSynergyData();
            if (populated < 18)
            {
                if (populated != _lastLoggedPopulated)
                {
                    _lastLoggedPopulated = populated;
                    _log?.Msg($"[WeakUltiDumper] Waiting for SynergysData tiers ({populated}/18 loaded; enter Investment Mode if still < 18)...");
                }
                return;
            }

            PerformSynergyDump(mgr, "poll_all_18_tiers");
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void PerformSynergyDump(SynergyManager mgr, string trigger)
        {
            if (_synergyDumpDone)
                return;
            _synergyDumpDone = true;

            string gameVer = "unknown";
            try { gameVer = Application.version; } catch { }

            var root = new Dictionary<string, object?>
            {
                ["meta"] = new Dictionary<string, object?>
                {
                    ["gameVersion"] = gameVer,
                    ["trigger"] = trigger,
                    ["scene"] = _lastScene,
                    ["timestampUtc"] = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture)
                }
            };

            root["synergies"] = SafeSection("synergies", () =>
            {
                var list = new List<Dictionary<string, object?>>();
                var dataMap = TravelMgr.SynergysData;
                var allTypes = mgr.GetAllSynergyTypes();
                var seen = new HashSet<int>();

                var orderedTypes = new List<SynergyType>();
                if (allTypes != null)
                {
                    for (int i = 0; i < allTypes.Count; i++)
                    {
                        var st = allTypes[i];
                        if (st != SynergyType.None && seen.Add((int)st))
                            orderedTypes.Add(st);
                    }
                }
                if (dataMap != null)
                {
                    foreach (var kv in dataMap)
                    {
                        if (kv.Key != SynergyType.None && seen.Add((int)kv.Key))
                            orderedTypes.Add(kv.Key);
                    }
                }
                orderedTypes.Sort((a, b) => ((int)a).CompareTo((int)b));

                for (int tIdx = 0; tIdx < orderedTypes.Count; tIdx++)
                {
                    var st = orderedTypes[tIdx];
                    string nativeName = ResolveSynergyName(st);
                    var plants = new List<Dictionary<string, object?>>();
                    var plantSet = new HashSet<int>();

                    var allPlants = mgr.GetAllPlantsBySynergy(st);
                    if (allPlants != null)
                    {
                        for (int i = 0; i < allPlants.Count; i++)
                        {
                            var pt = allPlants[i];
                            if (plantSet.Add((int)pt))
                            {
                                plants.Add(new Dictionary<string, object?>
                                {
                                    ["plantType"] = pt.ToString(),
                                    ["plantTypeId"] = (int)pt
                                });
                            }
                        }
                    }

                    var levels = new List<Dictionary<string, object?>>();
                    int maxCount = plants.Count;
                    string dataClass = "";
                    if (dataMap != null && dataMap.ContainsKey(st))
                    {
                        var synData = dataMap[st];
                        if (synData != null)
                        {
                            try { dataClass = synData.GetIl2CppType()?.FullName ?? ""; } catch { }
                            try { maxCount = synData.GetMaxCount(); } catch { }
                            var rawLevels = synData.GetAllData();
                            if (rawLevels != null)
                            {
                                for (int i = 0; i < rawLevels.Count; i++)
                                {
                                    var lv = rawLevels[i];
                                    if (lv == null) continue;
                                    levels.Add(new Dictionary<string, object?>
                                    {
                                        ["activeCount"] = lv.ActiveCount,
                                        ["description"] = lv.Description ?? "",
                                        ["value"] = lv.Value,
                                        ["value2"] = lv.Value2
                                    });
                                }
                            }
                        }
                    }

                    SortByIntKey(plants, "plantTypeId");
                    list.Add(new Dictionary<string, object?>
                    {
                        ["synergyTypeId"] = (int)st,
                        ["name"] = nativeName,
                        ["dataClass"] = dataClass,
                        ["maxCount"] = maxCount,
                        ["plantCount"] = plants.Count,
                        ["levels"] = levels,
                        ["plants"] = plants
                    });
                }

                return list;
            });

            root["plantSynergies"] = SafeSection("plantSynergies", () =>
            {
                var list = new List<Dictionary<string, object?>>();
                var dict = mgr._plantSynergies;
                if (dict != null)
                {
                    foreach (var kv in dict)
                    {
                        var synList = new List<Dictionary<string, object?>>();
                        if (kv.Value != null)
                        {
                            for (int i = 0; i < kv.Value.Count; i++)
                            {
                                var st = kv.Value[i];
                                synList.Add(new Dictionary<string, object?>
                                {
                                    ["synergyTypeId"] = (int)st,
                                    ["name"] = ResolveSynergyName(st)
                                });
                            }
                        }
                        list.Add(new Dictionary<string, object?>
                        {
                            ["plantType"] = kv.Key.ToString(),
                            ["plantTypeId"] = (int)kv.Key,
                            ["synergies"] = synList
                        });
                    }
                }
                SortByIntKey(list, "plantTypeId");
                return list;
            });

            string json = SimpleJson.Serialize(root);
            var utf8NoBom = new UTF8Encoding(false);

            try
            {
                string userDataDir = Path.Combine(Directory.GetCurrentDirectory(), "UserData");
                Directory.CreateDirectory(userDataDir);
                string userDataPath = Path.Combine(userDataDir, "SynergyDump.json");
                File.WriteAllText(userDataPath, json, utf8NoBom);
                _log?.Msg($"[WeakUltiDumper] Synergy dump complete ({trigger}) -> {userDataPath}");
            }
            catch (Exception ex)
            {
                _log?.Warning($"[WeakUltiDumper] Failed writing UserData SynergyDump: {ex.Message}");
            }

            try
            {
                string? wsDir = Path.GetDirectoryName(WorkspaceSynergyDumpPath);
                if (!string.IsNullOrEmpty(wsDir) && Directory.Exists(wsDir))
                {
                    File.WriteAllText(WorkspaceSynergyDumpPath, json, utf8NoBom);
                    _log?.Msg($"[WeakUltiDumper] Also mirrored to workspace -> {WorkspaceSynergyDumpPath}");
                }
            }
            catch (Exception ex)
            {
                _log?.Warning($"[WeakUltiDumper] Could not mirror SynergyDump to workspace: {ex.Message}");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static string ResolveSynergyName(SynergyType st)
        {
            try
            {
                var il2cppType = Il2CppInterop.Runtime.Il2CppType.Of<SynergyType>();
                var boxed = Il2CppSystem.Enum.ToObject(il2cppType, (int)st);
                if (boxed != null)
                {
                    string? name = Il2CppSystem.Enum.GetName(il2cppType, boxed);
                    if (string.IsNullOrWhiteSpace(name))
                        name = boxed.ToString();
                    if (!string.IsNullOrWhiteSpace(name) && !name.StartsWith("EnumValue", StringComparison.OrdinalIgnoreCase))
                        return name;
                }
            }
            catch { }

            string fallback = st.ToString();
            return fallback.StartsWith("EnumValue", StringComparison.OrdinalIgnoreCase)
                ? $"Affinity #{(int)st}"
                : fallback;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void PollAndDumpCore()
        {
            int advCount = TravelMgr.AdvBuffData?.Count ?? 0;
            int textCount = TravelDictionary.advancedBuffsText?.Count ?? 0;
            int pairCount = TravelDictionary.AdvBuffPlantPairs?.Count ?? 0;

            if (advCount == 0 && textCount == 0 && pairCount == 0)
                return;

            _initialDumpDone = true;
            PerformDump("auto_ready");
        }

        private static void OnAlmanacInitCardsPostfix(AlmanacBuffMenu __instance)
        {
            if (_almanacDumpDone || __instance == null)
                return;

            try
            {
                _cachedAlmanacWeakUlti = ReadAlmanacCardList(__instance, __instance.weakUltiBuffs);
                _cachedAlmanacStrongUlti = ReadAlmanacCardList(__instance, __instance.strongUltiBuffs);
                _almanacDumpDone = true;
                _initialDumpDone = true;
                PerformDump("almanac_buff_menu");
            }
            catch (Exception ex)
            {
                _log?.Warning($"[WeakUltiDumper] Almanac dump error: {ex.Message}");
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static List<Dictionary<string, object?>> ReadAlmanacCardList(
            AlmanacBuffMenu menu,
            Il2CppSystem.Collections.Generic.List<AlmanacCardUI>? cards)
        {
            var result = new List<Dictionary<string, object?>>();
            if (cards == null || menu.cardInfos == null)
                return result;

            for (int i = 0; i < cards.Count; i++)
            {
                var card = cards[i];
                if (card == null) continue;
                if (!menu.cardInfos.TryGetValue(card, out var info) || info == null) continue;

                var entry = new Dictionary<string, object?>
                {
                    ["order"] = i,
                    ["plantType"] = info.plantType.ToString(),
                    ["plantTypeId"] = (int)info.plantType,
                    ["buff"] = DescribeBoxedObject(info.buff),
                    ["description"] = info.description ?? ""
                };
                result.Add(entry);
            }
            return result;
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static void PerformDump(string trigger)
        {
            string gameVer = "unknown";
            try { gameVer = Application.version; } catch { }

            var root = new Dictionary<string, object?>
            {
                ["meta"] = new Dictionary<string, object?>
                {
                    ["gameVersion"] = gameVer,
                    ["trigger"] = trigger,
                    ["scene"] = _lastScene,
                    ["timestampUtc"] = DateTime.UtcNow.ToString("O", CultureInfo.InvariantCulture)
                }
            };

            // 1. TravelDictionary.allStrongUltimtePlant
            root["allStrongUltimatePlants"] = SafeSection("allStrongUltimatePlants", () =>
            {
                var list = new List<Dictionary<string, object?>>();
                var src = TravelDictionary.allStrongUltimtePlant;
                if (src != null)
                {
                    for (int i = 0; i < src.Count; i++)
                    {
                        var pt = src[i];
                        list.Add(new Dictionary<string, object?>
                        {
                            ["index"] = i,
                            ["plantType"] = pt.ToString(),
                            ["plantTypeId"] = (int)pt
                        });
                    }
                }
                return list;
            });

            // 2. TravelDictionary.SpPlants (via reflection to avoid Il2CppSystem.Core ref)
            root["spPlants"] = SafeSection("spPlants", () =>
            {
                var list = new List<Dictionary<string, object?>>();
                var src = GetStaticProp(typeof(TravelDictionary), "SpPlants");
                foreach (var item in EnumerateReflected(src))
                {
                    if (item is PlantType pt)
                    {
                        list.Add(new Dictionary<string, object?>
                        {
                            ["plantType"] = pt.ToString(),
                            ["plantTypeId"] = (int)pt
                        });
                    }
                }
                SortByIntKey(list, "plantTypeId");
                return list;
            });

            // 3. TravelDictionary.AdvBuffPlantPairs (skip PlantInfo/ValueTuple to avoid Il2CppInterop value_box crash)
            root["advBuffPlantPairs"] = SafeSection("advBuffPlantPairs", () =>
            {
                var list = new List<Dictionary<string, object?>>();
                var pairs = TravelDictionary.AdvBuffPlantPairs;
                var texts = TravelDictionary.advancedBuffsText;
                if (pairs != null)
                {
                    foreach (var kv in pairs)
                    {
                        int id = (int)kv.Key;
                        string text = "";
                        if (texts != null && texts.TryGetValue(kv.Key, out var t) && t != null)
                            text = t;

                        list.Add(new Dictionary<string, object?>
                        {
                            ["advBuffId"] = id,
                            ["plantType"] = kv.Value.ToString(),
                            ["plantTypeId"] = (int)kv.Value,
                            ["text"] = text
                        });
                    }
                }
                SortByIntKey(list, "advBuffId");
                return list;
            });

            // 5. TravelMgr.AdvBuffData + TravelDictionary.advancedBuffsText merged
            root["advBuffs"] = SafeSection("advBuffs", () =>
            {
                var map = new Dictionary<int, Dictionary<string, object?>>();
                var data = TravelMgr.AdvBuffData;
                var texts = TravelDictionary.advancedBuffsText;
                var pairs = TravelDictionary.AdvBuffPlantPairs;
                var curseIds = ReadIntEnumSet(GetStaticProp(typeof(TravelDictionary), "CurseBuffs"));
                var randomIds = ReadIntEnumSet(GetStaticProp(typeof(TravelDictionary), "RandomBuffs"));

                if (data != null)
                {
                    foreach (var kv in data)
                    {
                        int id = (int)kv.Key;
                        var b = kv.Value;
                        string? showName = null;
                        int? showId = null;
                        string desc = "";
                        string cls = "";
                        if (b != null)
                        {
                            try { showName = b.ShowType.ToString(); showId = (int)b.ShowType; } catch { }
                            try { desc = b.Description ?? ""; } catch { }
                            try { cls = b.GetIl2CppType()?.FullName ?? ""; } catch { }
                        }

                        map[id] = new Dictionary<string, object?>
                        {
                            ["id"] = id,
                            ["showType"] = showName,
                            ["showTypeId"] = showId,
                            ["buffClass"] = cls,
                            ["description"] = desc,
                            ["dictText"] = null,
                            ["pairPlantType"] = null,
                            ["pairPlantTypeId"] = null,
                            ["isCurse"] = curseIds.Contains(id),
                            ["isRandom"] = randomIds.Contains(id)
                        };
                    }
                }

                if (texts != null)
                {
                    foreach (var kv in texts)
                    {
                        int id = (int)kv.Key;
                        if (!map.TryGetValue(id, out var entry))
                        {
                            entry = new Dictionary<string, object?>
                            {
                                ["id"] = id,
                                ["showType"] = null,
                                ["showTypeId"] = null,
                                ["buffClass"] = null,
                                ["description"] = null,
                                ["dictText"] = null,
                                ["pairPlantType"] = null,
                                ["pairPlantTypeId"] = null,
                                ["isCurse"] = curseIds.Contains(id),
                                ["isRandom"] = randomIds.Contains(id)
                            };
                            map[id] = entry;
                        }
                        entry["dictText"] = kv.Value ?? "";
                    }
                }

                if (pairs != null)
                {
                    foreach (var kv in pairs)
                    {
                        int id = (int)kv.Key;
                        if (map.TryGetValue(id, out var entry))
                        {
                            entry["pairPlantType"] = kv.Value.ToString();
                            entry["pairPlantTypeId"] = (int)kv.Value;
                        }
                    }
                }

                var list = new List<Dictionary<string, object?>>(map.Count);
                foreach (var entry in map.Values)
                    list.Add(entry);
                SortByIntKey(list, "id");
                return list;
            });

            // 6. TravelMgr.Instance.GetAllNormalUltimatePlantBuffID()
            root["normalUltimatePlantBuffIds"] = SafeSection("normalUltimatePlantBuffIds", () =>
            {
                var ids = new List<int>();
                var mgr = TravelMgr.Instance;
                if (mgr != null)
                {
                    var m = AccessTools.Method(typeof(TravelMgr), "GetAllNormalUltimatePlantBuffID");
                    var set = m?.Invoke(mgr, null);
                    foreach (int id in ReadIntEnumSet(set))
                        ids.Add(id);
                }
                ids.Sort();
                return ids;
            });

            // 7. MixData.BaseOfUltimatePlants
            root["baseOfUltimatePlants"] = SafeSection("baseOfUltimatePlants", () =>
            {
                var list = new List<Dictionary<string, object?>>();
                var src = MixData.BaseOfUltimatePlants;
                if (src != null)
                {
                    foreach (var kv in src)
                    {
                        var subs = new List<Dictionary<string, object?>>();
                        if (kv.Value != null)
                        {
                            for (int i = 0; i < kv.Value.Count; i++)
                            {
                                var sub = kv.Value[i];
                                subs.Add(new Dictionary<string, object?>
                                {
                                    ["plantType"] = sub.ToString(),
                                    ["plantTypeId"] = (int)sub
                                });
                            }
                        }
                        list.Add(new Dictionary<string, object?>
                        {
                            ["basePlantType"] = kv.Key.ToString(),
                            ["basePlantTypeId"] = (int)kv.Key,
                            ["subSpecies"] = subs
                        });
                    }
                }
                SortByIntKey(list, "basePlantTypeId");
                return list;
            });

            // 7. PlantDataManager.PlantData_Default for relevant plants (>= 900 or special; skip ValueTuple _recipes)
            root["plantStats"] = SafeSection("plantStats", () =>
            {
                var list = new List<Dictionary<string, object?>>();
                var src = PlantDataManager.PlantData_Default;
                if (src != null)
                {
                    foreach (var kv in src)
                    {
                        int id = (int)kv.Key;
                        if (id < 900 && id != 302 && id != 304 && id != 310)
                            continue;
                        var d = kv.Value;
                        if (d == null) continue;
                        list.Add(new Dictionary<string, object?>
                        {
                            ["plantType"] = kv.Key.ToString(),
                            ["plantTypeId"] = id,
                            ["maxHealth"] = d.maxHealth,
                            ["attackDamage"] = d.attackDamage,
                            ["attackInterval"] = d.attackInterval,
                            ["produceInterval"] = d.produceInterval,
                            ["cost"] = d.cost,
                            ["cd"] = d.cd
                        });
                    }
                }
                SortByIntKey(list, "plantTypeId");
                return list;
            });

            // 10. AlmanacBuffMenu tab lists (populated if user opens Buff Almanac)
            root["almanacWeakUltiBuffs"] = _cachedAlmanacWeakUlti;
            root["almanacStrongUltiBuffs"] = _cachedAlmanacStrongUlti;

            string json = SimpleJson.Serialize(root);
            var utf8NoBom = new UTF8Encoding(false);

            try
            {
                string userDataDir = Path.Combine(Directory.GetCurrentDirectory(), "UserData");
                Directory.CreateDirectory(userDataDir);
                string userDataPath = Path.Combine(userDataDir, "WeakUltiDump.json");
                File.WriteAllText(userDataPath, json, utf8NoBom);
                _log?.Msg($"[WeakUltiDumper] Dump complete ({trigger}) -> {userDataPath}");
            }
            catch (Exception ex)
            {
                _log?.Warning($"[WeakUltiDumper] Failed writing UserData dump: {ex.Message}");
            }

            try
            {
                string? wsDir = Path.GetDirectoryName(WorkspaceDumpPath);
                if (!string.IsNullOrEmpty(wsDir) && Directory.Exists(wsDir))
                {
                    File.WriteAllText(WorkspaceDumpPath, json, utf8NoBom);
                    _log?.Msg($"[WeakUltiDumper] Also mirrored to workspace -> {WorkspaceDumpPath}");
                }
            }
            catch (Exception ex)
            {
                _log?.Warning($"[WeakUltiDumper] Could not mirror to workspace path: {ex.Message}");
            }
        }

        private static int GetIntKey(Dictionary<string, object?> d, string key)
            => d.TryGetValue(key, out var v) && v is int i ? i : 0;

        private static void SortByIntKey(List<Dictionary<string, object?>> list, string key)
            => list.Sort((a, b) => GetIntKey(a, key).CompareTo(GetIntKey(b, key)));

        private static object? GetStaticProp(Type type, string propName)
        {
            var p = AccessTools.Property(type, propName);
            return p?.GetValue(null);
        }

        private static List<object?> EnumerateReflected(object? collection)
        {
            var items = new List<object?>();
            if (collection == null) return items;
            var getEnum = AccessTools.Method(collection.GetType(), "GetEnumerator");
            if (getEnum == null) return items;
            var enumerator = getEnum.Invoke(collection, null);
            if (enumerator == null) return items;

            var enumType = enumerator.GetType();
            var moveNext = AccessTools.Method(enumType, "MoveNext");
            var currentProp = AccessTools.Property(enumType, "Current");
            if (moveNext == null || currentProp == null) return items;

            while (moveNext.Invoke(enumerator, null) is bool ok && ok)
            {
                items.Add(currentProp.GetValue(enumerator));
            }
            return items;
        }

        private static HashSet<int> ReadIntEnumSet(object? collection)
        {
            var set = new HashSet<int>();
            var items = EnumerateReflected(collection);
            for (int i = 0; i < items.Count; i++)
            {
                var item = items[i];
                if (item == null) continue;
                try { set.Add(Convert.ToInt32(item, CultureInfo.InvariantCulture)); } catch { }
            }
            return set;
        }

        private static object? SafeSection(string name, Func<object?> fn)
        {
            try
            {
                return fn();
            }
            catch (Exception ex)
            {
                _log?.Warning($"[WeakUltiDumper] Section '{name}' failed: {ex.Message}");
                return new Dictionary<string, object?> { ["error"] = ex.Message };
            }
        }

        [MethodImpl(MethodImplOptions.NoInlining)]
        private static Dictionary<string, object?>? DescribeBoxedObject(Il2CppSystem.Object? obj)
        {
            if (obj == null) return null;
            string typeName = "";
            string str = "";
            int? intVal = null;
            try { typeName = obj.GetIl2CppType()?.FullName ?? ""; } catch { }
            try { str = obj.ToString() ?? ""; } catch { }
            try { intVal = Il2CppSystem.Convert.ToInt32(obj); } catch { }

            return new Dictionary<string, object?>
            {
                ["type"] = typeName,
                ["intValue"] = intVal,
                ["stringValue"] = str
            };
        }
    }

    internal static class SimpleJson
    {
        public static string Serialize(object? value)
        {
            var sb = new StringBuilder(65536);
            WriteValue(sb, value, 0);
            sb.Append('\n');
            return sb.ToString();
        }

        private static void WriteIndent(StringBuilder sb, int depth)
        {
            for (int i = 0; i < depth; i++)
                sb.Append("  ");
        }

        private static void WriteValue(StringBuilder sb, object? value, int depth)
        {
            if (value == null)
            {
                sb.Append("null");
                return;
            }
            if (value is string s)
            {
                WriteString(sb, s);
                return;
            }
            if (value is bool b)
            {
                sb.Append(b ? "true" : "false");
                return;
            }
            if (value is int i)
            {
                sb.Append(i.ToString(CultureInfo.InvariantCulture));
                return;
            }
            if (value is long l)
            {
                sb.Append(l.ToString(CultureInfo.InvariantCulture));
                return;
            }
            if (value is float f)
            {
                sb.Append(float.IsNaN(f) || float.IsInfinity(f) ? "null" : f.ToString("G", CultureInfo.InvariantCulture));
                return;
            }
            if (value is double d)
            {
                sb.Append(double.IsNaN(d) || double.IsInfinity(d) ? "null" : d.ToString("G", CultureInfo.InvariantCulture));
                return;
            }
            if (value is Dictionary<string, object?> dict)
            {
                if (dict.Count == 0)
                {
                    sb.Append("{}");
                    return;
                }
                sb.Append("{\n");
                int idx = 0;
                foreach (var kv in dict)
                {
                    WriteIndent(sb, depth + 1);
                    WriteString(sb, kv.Key);
                    sb.Append(": ");
                    WriteValue(sb, kv.Value, depth + 1);
                    if (++idx < dict.Count) sb.Append(',');
                    sb.Append('\n');
                }
                WriteIndent(sb, depth);
                sb.Append('}');
                return;
            }
            if (value is List<Dictionary<string, object?>> listObj)
            {
                if (listObj.Count == 0)
                {
                    sb.Append("[]");
                    return;
                }
                sb.Append("[\n");
                for (int idx = 0; idx < listObj.Count; idx++)
                {
                    WriteIndent(sb, depth + 1);
                    WriteValue(sb, listObj[idx], depth + 1);
                    if (idx + 1 < listObj.Count) sb.Append(',');
                    sb.Append('\n');
                }
                WriteIndent(sb, depth);
                sb.Append(']');
                return;
            }
            if (value is List<int> listInt)
            {
                sb.Append('[');
                for (int idx = 0; idx < listInt.Count; idx++)
                {
                    if (idx > 0) sb.Append(", ");
                    sb.Append(listInt[idx].ToString(CultureInfo.InvariantCulture));
                }
                sb.Append(']');
                return;
            }

            WriteString(sb, value.ToString() ?? "");
        }

        private static void WriteString(StringBuilder sb, string s)
        {
            sb.Append('"');
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                switch (c)
                {
                    case '"': sb.Append("\\\""); break;
                    case '\\': sb.Append("\\\\"); break;
                    case '\b': sb.Append("\\b"); break;
                    case '\f': sb.Append("\\f"); break;
                    case '\n': sb.Append("\\n"); break;
                    case '\r': sb.Append("\\r"); break;
                    case '\t': sb.Append("\\t"); break;
                    default:
                        if (c < 0x20)
                            sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                        else
                            sb.Append(c);
                        break;
                }
            }
            sb.Append('"');
        }
    }
}
