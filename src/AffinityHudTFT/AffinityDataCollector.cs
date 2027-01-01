#nullable enable
using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using Il2Cpp;
using Il2CppInterop.Runtime;

namespace AffinityHudTFT
{
    internal sealed class AffinityTierInfo
    {
        public int Threshold { get; init; }
        public string RawDescription { get; init; } = "";
        public string DisplayDescription { get; set; } = "";
    }

    internal sealed class AffinityEntry
    {
        public SynergyType Type { get; init; }
        public string DisplayName { get; set; } = "";
        public string SummaryDescription { get; set; } = "";
        public int ActiveCount { get; init; }
        public int MaxCount { get; init; }
        public int ActiveLevelIndex { get; init; } // -1 = inactive
        public AffinityVisualTier VisualTier { get; init; }
        public List<AffinityTierInfo> Levels { get; } = new();
        public List<PlantType> UnlockedPlants { get; } = new();
        public List<PlantType> LockedPlants { get; } = new();
    }

    internal static class AffinityDataCollector
    {
        private static readonly Dictionary<SynergyType, string> _localizedNameCache = new();
        private static readonly Regex RichTagRegex = new("<.*?>", RegexOptions.Compiled);
        private static readonly Regex TrailingParenRegex = new(@"\s*[\(（][^\)）]*[\)）]\s*$", RegexOptions.Compiled);
        private static readonly Regex NameCountRegex = new(@"^(.+?)\s*[\(（]\s*(\d+)(?:\s*/\s*\d+)?\s*[\)）]\s*$", RegexOptions.Compiled);
        private static readonly Regex LeadingStatRegex = new(@"^\s*([+\-]?\d+(?:\.\d+)?)\s*(%|％|s|sec|x|×)?\s+([A-Za-z][A-Za-z0-9\-]*)", RegexOptions.Compiled);
        private static readonly Regex ShortStatPhraseRegex = new(@"^\s*([+\-]?\d+(?:\.\d+)?)\s*(%|％|s|sec|x|×)?\s+(.+?)\s*\.?\s*$", RegexOptions.Compiled);
        private static bool _loggedNameDiagnostics;

        // Vanilla Game v4.1 max thresholds for SynergyType 1..18 (+ #19 Overchargers = 5).
        // Any threshold strictly above the vanilla max ascends to ImperialJade (Tier 5),
        // while vanilla thresholds preserve their exact original Bronze -> Silver -> Gold -> Diamond colors.
        private static readonly Dictionary<int, int> VanillaMaxThresholds = new()
        {
            [1]  = 14, // Forest Protectors
            [2]  = 11, // Fungal Colony
            [3]  = 14, // River Raiders
            [4]  = 15, // Tactician Squad
            [5]  = 11, // Hilltop Defenders
            [6]  = 1,  // Cold Core
            [7]  = 7,  // Galaxy Guardians
            [8]  = 11, // Trigger Happy
            [9]  = 19, // Demolitionists
            [10] = 12, // Magnetrons
            [11] = 10, // Solar Consortium
            [12] = 7,  // Bulwarks
            [13] = 4,  // Precision Piercers
            [14] = 3,  // Razorwires
            [15] = 10, // Cryonicists
            [16] = 5,  // Lingering Attackers
            [17] = 9,  // Fireworkers
            [18] = 4,  // Necromancers
            [19] = 5,  // Overchargers (custom)
        };

        internal static bool IsImperialJadeThreshold(SynergyType type, int threshold)
            => VanillaMaxThresholds.TryGetValue((int)type, out int vanillaMax) && threshold > vanillaMax;

        internal static void CacheName(SynergyType type, string? rawName)
        {
            if (type == SynergyType.None || string.IsNullOrWhiteSpace(rawName)) return;
            string cleaned = CleanName(rawName);
            if (IsUsableName(cleaned))
                _localizedNameCache[type] = cleaned;
        }

        internal static void ClearNameCache() => _localizedNameCache.Clear();

        /// <summary>
        /// Parses SynergyDisplay.text.text to harvest exact game-displayed localized names.
        /// </summary>
        internal static void LearnNamesFromVanillaText(string? rawText, List<AffinityEntry> entries)
        {
            if (string.IsNullOrWhiteSpace(rawText) || entries.Count == 0) return;

            try
            {
                string plain = RichTagRegex.Replace(rawText, "");
                var lines = plain.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                var parsedPairs = new List<(string Name, int Count, string ThresholdSig)>();
                for (int i = 0; i < lines.Length; i++)
                {
                    string line = lines[i].Trim();
                    var m = NameCountRegex.Match(line);
                    if (!m.Success) continue;

                    string name = m.Groups[1].Value.Trim();
                    if (!int.TryParse(m.Groups[2].Value, out int count)) continue;

                    string sig = "";
                    if (i + 1 < lines.Length)
                    {
                        string next = lines[i + 1].Trim();
                        if (next.Contains('/'))
                        {
                            sig = NormalizeThresholdSig(next);
                            i++;
                        }
                    }

                    if (IsUsableName(name))
                        parsedPairs.Add((name, count, sig));
                }

                var matchedEntries = new HashSet<SynergyType>();
                foreach (var parsed in parsedPairs)
                {
                    AffinityEntry? match = null;

                    if (!string.IsNullOrEmpty(parsed.ThresholdSig))
                    {
                        int countSigMatches = 0;
                        AffinityEntry? candidate = null;
                        foreach (var e in entries)
                        {
                            if (matchedEntries.Contains(e.Type)) continue;
                            if (e.ActiveCount == parsed.Count && BuildThresholdSig(e.Levels) == parsed.ThresholdSig)
                            {
                                countSigMatches++;
                                candidate = e;
                            }
                        }
                        if (countSigMatches == 1) match = candidate;
                    }

                    if (match == null && !string.IsNullOrEmpty(parsed.ThresholdSig))
                    {
                        int sigMatches = 0;
                        AffinityEntry? single = null;
                        foreach (var e in entries)
                        {
                            if (matchedEntries.Contains(e.Type)) continue;
                            if (BuildThresholdSig(e.Levels) == parsed.ThresholdSig)
                            {
                                sigMatches++;
                                single = e;
                            }
                        }
                        if (sigMatches == 1) match = single;
                    }

                    if (match != null)
                    {
                        matchedEntries.Add(match.Type);
                        string cleanParsed = CleanName(parsed.Name);
                        if (IsUsableName(cleanParsed))
                        {
                            CacheName(match.Type, cleanParsed);
                            match.DisplayName = cleanParsed;
                        }
                    }
                }
            }
            catch { }
        }

        internal static List<AffinityEntry> Collect(string? vanillaBannerText)
        {
            var result = new List<AffinityEntry>();

            var mgr = SynergyManager.Instance;
            var dataMap = TravelMgr.SynergysData;
            if (mgr == null && dataMap == null) return result;

            var allTypes = new List<SynergyType>();
            try
            {
                var mgrTypes = mgr?.GetAllSynergyTypes();
                if (mgrTypes != null && mgrTypes.Count > 0)
                {
                    for (int i = 0; i < mgrTypes.Count; i++)
                    {
                        var st = mgrTypes[i];
                        if (st != SynergyType.None && !allTypes.Contains(st))
                            allTypes.Add(st);
                    }
                }
            }
            catch { }

            if (allTypes.Count == 0 && dataMap != null)
            {
                try
                {
                    foreach (var kv in dataMap)
                    {
                        if (kv.Key != SynergyType.None && !allTypes.Contains(kv.Key))
                            allTypes.Add(kv.Key);
                    }
                }
                catch { }
            }

            foreach (var st in allTypes)
            {
                BaseSynergyData? synData = null;
                try
                {
                    if (dataMap != null && dataMap.ContainsKey(st))
                        synData = dataMap[st];
                }
                catch { }

                int activeCount = 0;
                try { activeCount = mgr != null ? mgr.GetSynergyPlantCount(st) : 0; } catch { }

                var unlocked = new List<PlantType>();
                var unlockedSet = new HashSet<int>();
                try
                {
                    var list = mgr?.GetPlantsBySynergy(st);
                    if (list != null)
                    {
                        for (int i = 0; i < list.Count; i++)
                        {
                            var pt = list[i];
                            if (unlockedSet.Add((int)pt))
                                unlocked.Add(pt);
                        }
                    }
                }
                catch { }

                if (activeCount == 0 && unlocked.Count > 0)
                    activeCount = unlocked.Count;

                var allPlants = new List<PlantType>();
                var allSet = new HashSet<int>();
                try
                {
                    var list = mgr?.GetAllPlantsBySynergy(st);
                    if (list != null)
                    {
                        for (int i = 0; i < list.Count; i++)
                        {
                            var pt = list[i];
                            if (allSet.Add((int)pt))
                                allPlants.Add(pt);
                        }
                    }
                }
                catch { }

                if (allPlants.Count == 0 && unlocked.Count > 0)
                    allPlants.AddRange(unlocked);

                var levels = new List<AffinityTierInfo>();
                try
                {
                    var rawLevels = synData?.GetAllData();
                    if (rawLevels != null)
                    {
                        for (int i = 0; i < rawLevels.Count; i++)
                        {
                            var lv = rawLevels[i];
                            if (lv == null) continue;
                            string desc = (lv.Description ?? "").Trim();
                            levels.Add(new AffinityTierInfo
                            {
                                Threshold = lv.ActiveCount,
                                RawDescription = desc,
                                DisplayDescription = desc
                            });
                        }
                    }
                }
                catch { }

                levels.Sort((a, b) => a.Threshold.CompareTo(b.Threshold));

                int maxCount = 0;
                try { if (synData != null) maxCount = synData.GetMaxCount(); } catch { }
                if (maxCount <= 0)
                    maxCount = Math.Max(allPlants.Count, levels.Count > 0 ? levels[^1].Threshold : activeCount);

                int activeLevelIdx = -1;
                for (int i = 0; i < levels.Count; i++)
                {
                    if (activeCount >= levels[i].Threshold)
                        activeLevelIdx = i;
                }

                var visualTier = MapLevelToVisualTier(st, activeLevelIdx, levels);

                var entry = new AffinityEntry
                {
                    Type = st,
                    DisplayName = ResolveDisplayName(st),
                    ActiveCount = activeCount,
                    MaxCount = maxCount,
                    ActiveLevelIndex = activeLevelIdx,
                    VisualTier = visualTier
                };

                entry.Levels.AddRange(levels);
                entry.UnlockedPlants.AddRange(unlocked);
                foreach (var pt in allPlants)
                {
                    if (!unlockedSet.Contains((int)pt))
                        entry.LockedPlants.Add(pt);
                }

                FormatSummaryAndDeduplicateTier0(entry);
                result.Add(entry);
            }

            // Harvest translated names from vanilla banner text ONLY for unambiguous matches
            LearnNamesFromVanillaText(vanillaBannerText, result);

            if (!_loggedNameDiagnostics && result.Count > 0)
            {
                _loggedNameDiagnostics = true;
                try
                {
                    var parts = new List<string>(result.Count);
                    foreach (var e in result)
                        parts.Add($"#{(int)e.Type}={e.DisplayName}({e.ActiveCount}/{e.MaxCount})");
                    MelonLoader.MelonLogger.Msg($"[AffinityHudTFT] Resolved {result.Count} affinities: {string.Join(", ", parts)}");
                }
                catch { }
            }

            bool hideInactive = AffinityHudMod.HideInactiveAffinities;
            bool showZero = AffinityHudMod.ShowZeroCountAffinities;

            result.RemoveAll(e =>
            {
                if (hideInactive && e.ActiveLevelIndex < 0) return true;
                if (!showZero && e.ActiveCount <= 0) return true;
                return false;
            });

            // TFT Sorting: highest visual tier -> highest count -> highest active level -> type id
            result.Sort((a, b) =>
            {
                int cmp = ((int)b.VisualTier).CompareTo((int)a.VisualTier);
                if (cmp != 0) return cmp;
                cmp = b.ActiveCount.CompareTo(a.ActiveCount);
                if (cmp != 0) return cmp;
                cmp = b.ActiveLevelIndex.CompareTo(a.ActiveLevelIndex);
                if (cmp != 0) return cmp;
                return ((int)a.Type).CompareTo((int)b.Type);
            });

            return result;
        }

        /// <summary>
        /// Separates the general affinity mechanic from Tier 0 (e.g. threshold 2) into SummaryDescription
        /// so Tier 0 displays concise scaling stats matching Tiers 1..N without repeating the base explanation.
        /// Preserves any extra unique effect text if Tier 0 introduces one.
        /// </summary>
        private static void FormatSummaryAndDeduplicateTier0(AffinityEntry entry)
        {
            if (entry.Levels.Count < 2) return;

            string raw0 = entry.Levels[0].RawDescription;
            string raw1 = entry.Levels[1].RawDescription;
            if (string.IsNullOrWhiteSpace(raw0) || string.IsNullOrWhiteSpace(raw1)) return;

            string plain0 = RichTagRegex.Replace(raw0, "").Trim();
            string plain1 = RichTagRegex.Replace(raw1, "").Trim();

            // If Tier 0 is already as short as Tier 1, no summary extraction needed
            if (plain0.Length <= plain1.Length + 12) return;

            // Pattern A: Tier 1 starts with "<num><unit> <keyword>" (e.g., "200% Base DMG, 0.5s Cooldown" or "40% Speed Boost")
            var m1 = LeadingStatRegex.Match(plain1);
            if (m1.Success)
            {
                string unit1 = m1.Groups[2].Value;
                string keyword1 = m1.Groups[3].Value;

                // Try matching "<num><unit> <keyword>" inside Tier 0 (case-insensitive)
                string unitPat = string.IsNullOrEmpty(unit1) ? "" : Regex.Escape(unit1);
                var statIn0 = Regex.Match(
                    plain0,
                    $@"([+\-]?\d+(?:\.\d+)?)\s*{unitPat}\s+{Regex.Escape(keyword1)}\b",
                    RegexOptions.IgnoreCase);

                if (statIn0.Success)
                {
                    int idx = statIn0.Index;

                    // Sub-case A1: Mechanic sentence followed by scaling stat tail
                    // e.g. "When a plant of this affinity attacks, ... Cherry in each row, 100% Base DMG, 1s cooldown."
                    // Check if the character before the match is a clause boundary (comma, period, colon, newline, paren)
                    string beforeRaw = plain0.Substring(0, idx);
                    string beforeTrim = beforeRaw.TrimEnd();
                    bool isClauseBoundary = beforeTrim.Length >= 15 &&
                        (beforeTrim.EndsWith(".") || beforeTrim.EndsWith(",") || beforeTrim.EndsWith(":") ||
                         beforeTrim.EndsWith(";") || beforeTrim.EndsWith("。") || beforeTrim.EndsWith("，") ||
                         beforeTrim.EndsWith("：") || beforeRaw.Contains('\n'));

                    if (isClauseBoundary)
                    {
                        string summary = beforeTrim.TrimEnd(',', ':', ';', '，', '：', '-', ' ').Trim();
                        if (!summary.EndsWith(".") && !summary.EndsWith("。") && !summary.EndsWith("!"))
                            summary += ".";

                        string tail = plain0.Substring(idx).Trim().TrimEnd('.');
                        if (!string.IsNullOrWhiteSpace(tail))
                        {
                            entry.SummaryDescription = summary;
                            entry.Levels[0].DisplayDescription = tail;
                            return;
                        }
                    }

                    // Sub-case A2: Single descriptive sentence embedding the Tier-0 stat
                    // e.g. L0 = "Plants of this affinity gain a 20% speed boost."
                    //      L1 = "40% Speed Boost"
                    var fullPhrase1 = ShortStatPhraseRegex.Match(plain1);
                    if (fullPhrase1.Success)
                    {
                        string label1 = fullPhrase1.Groups[3].Value.Trim();
                        var fullIn0 = Regex.Match(
                            plain0,
                            $@"([+\-]?\d+(?:\.\d+)?)\s*{unitPat}\s+{Regex.Escape(label1)}",
                            RegexOptions.IgnoreCase);

                        if (fullIn0.Success)
                        {
                            string num0 = fullIn0.Groups[1].Value;
                            string concise0 = $"{num0}{unit1} {label1}".Trim();

                            // Keep any extra sentence after the matched stat phrase (unique Tier-0 bonus)
                            string after = plain0.Substring(fullIn0.Index + fullIn0.Length).Trim();
                            string extra = after.TrimStart('.', ',', ';', ' ').Trim();

                            // Build clean generalized summary without repeating the specific Tier-0 number
                            string prefix = plain0.Substring(0, fullIn0.Index);
                            // Fix article "a/an" before removed number if needed
                            string generalized = (prefix + label1.ToLowerInvariant()).Trim();
                            generalized = Regex.Replace(generalized, @"\s{2,}", " ");
                            if (!generalized.EndsWith(".") && !generalized.EndsWith("。"))
                                generalized += ".";

                            entry.SummaryDescription = generalized;
                            entry.Levels[0].DisplayDescription = string.IsNullOrEmpty(extra)
                                ? concise0
                                : $"{concise0}, {extra}";
                            return;
                        }
                    }
                }
            }

            // Pattern B: Multi-line or multi-sentence Tier 0 where first sentence is the mechanic and last sentence/line is concise scaling
            int splitPos = plain0.IndexOf('\n');
            if (splitPos > 10 && splitPos < plain0.Length - 4)
            {
                string first = plain0.Substring(0, splitPos).Trim();
                string rest = plain0.Substring(splitPos + 1).Trim();
                if (rest.Length <= plain1.Length + 24)
                {
                    entry.SummaryDescription = first;
                    entry.Levels[0].DisplayDescription = rest;
                }
            }
        }

        internal static AffinityVisualTier MapLevelToVisualTier(SynergyType type, int levelIndex, List<AffinityTierInfo> levels)
        {
            if (levelIndex < 0 || levels == null || levels.Count == 0 || levelIndex >= levels.Count)
                return AffinityVisualTier.Inactive;

            if (VanillaMaxThresholds.TryGetValue((int)type, out int vanillaMax))
            {
                if (levels[levelIndex].Threshold > vanillaMax)
                    return AffinityVisualTier.ImperialJade;

                int vanillaCount = 0;
                for (int i = 0; i < levels.Count; i++)
                {
                    if (levels[i].Threshold <= vanillaMax)
                        vanillaCount++;
                }

                if (vanillaCount > 0)
                    return MapLevelToVisualTier(levelIndex, vanillaCount);
            }

            return MapLevelToVisualTier(levelIndex, levels.Count);
        }

        internal static AffinityVisualTier MapLevelToVisualTier(int levelIndex, int totalLevels)
        {
            if (levelIndex < 0 || totalLevels <= 0) return AffinityVisualTier.Inactive;
            if (levelIndex >= totalLevels - 1) return AffinityVisualTier.Diamond;
            if (totalLevels <= 2) return AffinityVisualTier.Gold;
            if (totalLevels == 3)
                return levelIndex == 0 ? AffinityVisualTier.Bronze : AffinityVisualTier.Gold;
            if (totalLevels == 4)
                return levelIndex switch
                {
                    0 => AffinityVisualTier.Bronze,
                    1 => AffinityVisualTier.Silver,
                    2 => AffinityVisualTier.Gold,
                    _ => AffinityVisualTier.Diamond
                };
            if (totalLevels == 5)
                return levelIndex switch
                {
                    0 => AffinityVisualTier.Bronze,
                    1 => AffinityVisualTier.Silver,
                    2 => AffinityVisualTier.Silver,
                    3 => AffinityVisualTier.Gold,
                    _ => AffinityVisualTier.Diamond
                };

            // 6+ thresholds (e.g., 2/4/6/10/14/19)
            float ratio = (float)levelIndex / (totalLevels - 1);
            if (ratio <= 0.25f) return AffinityVisualTier.Bronze;
            if (ratio <= 0.50f) return AffinityVisualTier.Silver;
            return AffinityVisualTier.Gold;
        }

        private static string ResolveDisplayName(SynergyType type)
        {
            if (_localizedNameCache.TryGetValue(type, out var cached) && IsUsableName(cached))
                return cached;

            // Custom affinity #19 from InvestmentAffinityExpanded
            if ((int)type == 19)
            {
                _localizedNameCache[type] = "Overchargers";
                return "Overchargers";
            }

            // 1. Read REAL native IL2CPP enum name straight from global-metadata.dat
            // (NOTE: Never call SynergyDisplay.GetText here — that method formats the entire
            // active banner starting with "Demolitionists(19)", NOT an individual SynergyType name!)
            string? nativeName = null;
            try
            {
                var il2cppType = Il2CppType.Of<SynergyType>();
                var boxed = Il2CppSystem.Enum.ToObject(il2cppType, (int)type);
                if (boxed != null)
                {
                    nativeName = Il2CppSystem.Enum.GetName(il2cppType, boxed);
                    if (string.IsNullOrWhiteSpace(nativeName))
                        nativeName = boxed.ToString();
                }
            }
            catch { }

            string cleanedNative = CleanName(nativeName);
            if (IsUsableName(cleanedNative))
            {
                _localizedNameCache[type] = cleanedNative;
                return cleanedNative;
            }

            // 2. Managed enum name fallback (works for single-word names: Demolitionists, Magnetrons, Bulwarks...)
            try
            {
                string managed = CleanName(type.ToString());
                if (IsUsableName(managed))
                {
                    _localizedNameCache[type] = managed;
                    return managed;
                }
            }
            catch { }

            return $"Affinity #{(int)type}";
        }

        private static string CleanName(string? raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return "";

            string plain = RichTagRegex.Replace(raw, "")
                .Replace("\u200B", "")
                .Replace("\uFEFF", "")
                .Replace("\u00A0", " ");

            var lines = plain.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (lines.Length == 0) return "";

            string firstLine = lines[0].Trim();
            firstLine = TrailingParenRegex.Replace(firstLine, "").Trim();
            // Replace underscores with spaces if any raw enum name uses underscores (e.g. Forest_Protectors)
            if (firstLine.Contains('_'))
                firstLine = firstLine.Replace('_', ' ').Trim();

            return firstLine;
        }

        private static bool IsUsableName(string? s)
        {
            if (string.IsNullOrWhiteSpace(s)) return false;
            if (s.StartsWith("EnumValue", StringComparison.OrdinalIgnoreCase)) return false;
            if (s.Contains("AsmResolver", StringComparison.OrdinalIgnoreCase)) return false;
            if (int.TryParse(s, out _)) return false;
            return true;
        }

        private static string BuildThresholdSig(List<AffinityTierInfo> levels)
        {
            if (levels.Count == 0) return "";
            var parts = new string[levels.Count];
            for (int i = 0; i < levels.Count; i++)
                parts[i] = levels[i].Threshold.ToString();
            return string.Join("/", parts);
        }

        private static string NormalizeThresholdSig(string raw)
        {
            var parts = raw.Split(new[] { '/', '>', '›', ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var nums = new List<string>();
            foreach (var p in parts)
            {
                if (int.TryParse(p, out int n))
                    nums.Add(n.ToString());
            }
            return string.Join("/", nums);
        }
    }
}
