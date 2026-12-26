#nullable enable
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
using System.Text;

namespace PvZModTools;

internal sealed class WeakTypeProvider : ISignatureTypeProvider<string, object?>
{
    public string GetPrimitiveType(PrimitiveTypeCode typeCode) => typeCode switch
    {
        PrimitiveTypeCode.Void => "void",
        PrimitiveTypeCode.Boolean => "bool",
        PrimitiveTypeCode.Char => "char",
        PrimitiveTypeCode.SByte => "sbyte",
        PrimitiveTypeCode.Byte => "byte",
        PrimitiveTypeCode.Int16 => "short",
        PrimitiveTypeCode.UInt16 => "ushort",
        PrimitiveTypeCode.Int32 => "int",
        PrimitiveTypeCode.UInt32 => "uint",
        PrimitiveTypeCode.Int64 => "long",
        PrimitiveTypeCode.UInt64 => "ulong",
        PrimitiveTypeCode.Single => "float",
        PrimitiveTypeCode.Double => "double",
        PrimitiveTypeCode.String => "string",
        PrimitiveTypeCode.Object => "object",
        PrimitiveTypeCode.IntPtr => "IntPtr",
        PrimitiveTypeCode.UIntPtr => "UIntPtr",
        _ => typeCode.ToString()
    };

    public string GetTypeFromDefinition(MetadataReader reader, TypeDefinitionHandle handle, byte rawTypeKind)
        => CleanGenericTick(reader.GetString(reader.GetTypeDefinition(handle).Name));

    public string GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind)
        => CleanGenericTick(reader.GetString(reader.GetTypeReference(handle).Name));

    public string GetTypeFromSpecification(MetadataReader reader, object? genericContext, TypeSpecificationHandle handle, byte rawTypeKind)
        => reader.GetTypeSpecification(handle).DecodeSignature(this, genericContext);

    public string GetSZArrayType(string elementType) => $"{elementType}[]";
    public string GetArrayType(string elementType, ArrayShape shape) => $"{elementType}[{new string(',', Math.Max(0, shape.Rank - 1))}]";
    public string GetByReferenceType(string elementType) => $"ref {elementType}";
    public string GetPointerType(string elementType) => $"{elementType}*";
    public string GetPinnedType(string elementType) => elementType;
    public string GetModifiedType(string modifier, string unmodifiedType, bool isRequired) => unmodifiedType;
    public string GetGenericInstantiation(string genericType, ImmutableArray<string> typeArguments)
        => $"{genericType}<{string.Join(", ", typeArguments)}>";
    public string GetGenericMethodParameter(object? genericContext, int index) => $"TMethod{index}";
    public string GetGenericTypeParameter(object? genericContext, int index) => $"T{index}";
    public string GetFunctionPointerType(MethodSignature<string> signature) => "IntPtr";

    private static string CleanGenericTick(string name)
    {
        int idx = name.IndexOf('`');
        return idx >= 0 ? name[..idx] : name;
    }
}

public static class Program
{
    private sealed record WeakPlantEntry(
        int Index,
        string ClassName,
        string Slug,
        string InGameName,
        int? SpAdvBuff,
        string[] ExtraClasses);

    // Complete 26-line Weak-Ultimate catalog verified against TravelMgr.GetAllNormalUltimatePlantBuffID() (AdvBuff 0..51)
    private static readonly WeakPlantEntry[] WeakPlants =
    {
        new(0,  "HypnoEmperor",         "hypno-emperor",          "Empress-shroom",                       null, new[] { "HypnoQueen" }),
        new(1,  "DoomGatling",          "doom-gatling",           "Gatling Doom",                         7000, new[] { "GatlingDoomScaredy", "UltimateDoomGatling", "UltimateDoomScared" }),
        new(2,  "SuperSunNut",          "super-sun-nut",          "Twin Solar-nut",                       7001, new[] { "SuperJalaNut", "UltimateSunNut", "UltimateJalaNut" }),
        new(3,  "ObsidianSpike",        "obsidian-spike",         "Obsidian Spikerock",                   null, new[] { "ObsidianWallNut" }),
        new(4,  "SuperThreePeater",     "super-three-peater",     "Phoenix Threepeater",                  7002, new[] { "FlyingThreePeater", "SuperThreePeater_sp", "FlyingThreePeater_sp" }),
        new(5,  "SnowGatlingPuff",      "snow-gatling-puff",      "Gatling Icicle-shroom",                7003, new[] { "SunGatlingPuff", "UltimateSnowGatlingPuff", "UltimateSunGatlingPuff" }),
        new(6,  "SolarPot",             "solar-pot",              "Radiant Pot",                          null, new[] { "SolarPad" }),
        new(7,  "EmeraldUmbrella",      "emerald-umbrella",       "Midas Umbrella",                       null, new[] { "RedEmeraldUmbrella" }),
        new(8,  "CattailLour",          "cattail-lour",           "Aristocattail",                        null, new[] { "PinkOnion" }),
        new(9,  "SuperHypnoDoom",       "super-hypno-doom",       "Calamity-shroom",                      7004, new[] { "GoldHypnoDoom", "SuperHypnoDoom_sp", "GoldHypnoDoom_sp" }),
        new(10, "GoldThreeTorch",       "gold-three-torch",       "Money-Making Three-peater Torchwood",  null, new[] { "ThreeGoldPlantern" }),
        new(11, "LaserUmbrella",        "laser-umbrella",         "Pharos Umbrella",                      null, new[] { "IceLaserUmbrella" }),
        new(12, "IFVIronPuff",          "ifv-iron-puff",          "Buck-shroom Squad",                    null, new[] { "IFVBlover" }),
        new(13, "UltimateMagnet",       "ultimate-magnet",        "Tesla Magnet",                         null, new[] { "UltimateSunMagnet" }),
        new(14, "DeathChomper",         "death-chomper",          "Grim Arbiter",                         null, new[] { "DeathMine" }),
        new(15, "NuclearDoomCherry",    "nuclear-doom-cherry",    "Big Bang Cherry",                      null, new[] { "NuclearSquash" }),
        new(16, "SuperCaltrop",         "super-caltrop",          "Cornveyor Weed",                       null, new[] { "SuperCaltropPot" }),
        new(17, "IFVPumpkin",           "ifv-pumpkin",            "Multi-function Pumpkin (Omni Pumpkin)",null, new[] { "IFVStar" }),
        new(18, "BambooDragon",         "bamboo-dragon",          "Dragonbreath Torcher",                 null, new[] { "DragonPot" }),
        new(19, "UltimateIceShroom",    "ultimate-ice-shroom",    "Avalanche-shroom",                     null, new[] { "UltimateIceShroom2" }),
        new(20, "HypnoCattailGirl",     "hypno-cattail-girl",     "Mesmer Cattail",                       null, new[] { "HypnoCattailGirl_land" }),
        new(21, "SuperHurricaneBlover", "super-hurricane-blover", "Quetzalcoatl Blover",                  null, Array.Empty<string>()),
        new(22, "MagicSnow",            "magic-snow-pea",         "SP Cryomancer Pea",                    null, Array.Empty<string>()),
        new(23, "EndPumpiner",          "end-pumpiner",           "Ender Pumpkin Chest",                  null, Array.Empty<string>()),
        new(24, "MagnetSquashNut",      "magnet-squash-nut",      "Gravi-nut",                            null, Array.Empty<string>()),
        new(25, "BigDoomNut",           "big-doom-nut",           "Titan Doom-nut",                       null, new[] { "LongDoomCaltrop", "BigDoomNutBall" }),
    };

    private static readonly HashSet<string> GenericBaseTypes = new(StringComparer.Ordinal)
    {
        "Entity", "Plant", "Attacker", "Shooter", "MonoBehaviour", "Behaviour", "Component", "Object"
    };

    public static int Main(string[] args)
    {
        string dllPath = Path.Combine("lib", "Game", "Assembly-CSharp.dll");
        int? filterIndex = null;
        string? filterPlant = null;
        bool dumpAll = false;
        string? outDir = null;
        bool skipExisting = true;
        bool includeRelated = true;

        for (int i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--dll" when i + 1 < args.Length:
                    dllPath = args[++i];
                    break;
                case "--index" when i + 1 < args.Length && int.TryParse(args[i + 1], out int idx):
                    filterIndex = idx;
                    i++;
                    break;
                case "--plant" when i + 1 < args.Length:
                    filterPlant = args[++i];
                    break;
                case "--all":
                    dumpAll = true;
                    break;
                case "--out" when i + 1 < args.Length:
                    outDir = args[++i];
                    break;
                case "--overwrite":
                    skipExisting = false;
                    break;
                case "--no-related":
                    includeRelated = false;
                    break;
                case "--help":
                case "-h":
                    PrintUsage();
                    return 0;
            }
        }

        if (!File.Exists(dllPath))
        {
            Console.Error.WriteLine($"Error: DLL not found at '{dllPath}'.");
            return 1;
        }

        if (!dumpAll && filterIndex == null && string.IsNullOrEmpty(filterPlant))
        {
            PrintUsage();
            return 1;
        }

        using var fs = File.OpenRead(dllPath);
        using var pe = new PEReader(fs);
        var reader = pe.GetMetadataReader();
        var provider = new WeakTypeProvider();

        var typesByFullName = new Dictionary<string, (TypeDefinitionHandle Handle, string Namespace, string Name, string BaseFull, string BaseShort)>(StringComparer.Ordinal);
        foreach (var th in reader.TypeDefinitions)
        {
            var td = reader.GetTypeDefinition(th);
            var ns = reader.GetString(td.Namespace);
            var name = reader.GetString(td.Name);
            var full = string.IsNullOrEmpty(ns) ? name : $"{ns}.{name}";
            var (baseFull, baseShort) = GetBaseType(reader, td.BaseType);
            typesByFullName[full] = (th, ns, name, baseFull, baseShort);
        }

        var targets = new List<WeakPlantEntry>();
        if (dumpAll)
        {
            targets.AddRange(WeakPlants);
        }
        else if (filterIndex != null)
        {
            var match = WeakPlants.FirstOrDefault(p => p.Index == filterIndex.Value);
            if (match == null)
            {
                Console.Error.WriteLine($"Error: Weak-Ultimate plant index {filterIndex} not found (valid: 0..25).");
                return 1;
            }
            targets.Add(match);
        }
        else if (!string.IsNullOrEmpty(filterPlant))
        {
            var match = WeakPlants.FirstOrDefault(p => p.ClassName.Equals(filterPlant, StringComparison.OrdinalIgnoreCase));
            targets.Add(match ?? new WeakPlantEntry(-1, filterPlant, filterPlant.ToLowerInvariant(), "[TBD In-Game Name]", null, Array.Empty<string>()));
        }

        if (!string.IsNullOrEmpty(outDir))
            Directory.CreateDirectory(outDir);

        foreach (var target in targets)
        {
            string fullKey = $"Il2Cpp.{target.ClassName}";
            if (!typesByFullName.ContainsKey(fullKey))
            {
                Console.Error.WriteLine($"Warning: Type '{fullKey}' not found in {dllPath}.");
                continue;
            }

            string md = GenerateMarkdown(reader, provider, typesByFullName, target, includeRelated);

            if (!string.IsNullOrEmpty(outDir))
            {
                string fileName = target.Index >= 0
                    ? $"{target.Index:D2}-{target.Slug}.md"
                    : $"{target.Slug}.md";
                string outPath = Path.Combine(outDir, fileName);

                if (skipExisting && File.Exists(outPath))
                {
                    Console.WriteLine($"[SKIP] {outPath} already exists (use --overwrite to replace).");
                    continue;
                }

                File.WriteAllText(outPath, md, new UTF8Encoding(false));
                Console.WriteLine($"[OK] Wrote {outPath}");
            }
            else
            {
                Console.WriteLine(md);
            }
        }

        return 0;
    }

    private static string GenerateMarkdown(
        MetadataReader reader,
        WeakTypeProvider provider,
        Dictionary<string, (TypeDefinitionHandle Handle, string Namespace, string Name, string BaseFull, string BaseShort)> typesByFullName,
        WeakPlantEntry entry,
        bool includeRelated)
    {
        var sb = new StringBuilder();
        string fullKey = $"Il2Cpp.{entry.ClassName}";
        var info = typesByFullName[fullKey];

        var chain = new List<string> { info.Name };
        var curFull = info.BaseFull;
        while (!string.IsNullOrEmpty(curFull) && typesByFullName.TryGetValue(curFull, out var parent))
        {
            if (parent.Name is "Entity" or "MonoBehaviour" or "Behaviour" or "Component" or "Object")
                break;
            chain.Add(parent.Name);
            curFull = parent.BaseFull;
        }
        chain.Reverse();

        var extraOrdered = new List<(TypeDefinitionHandle Handle, string Namespace, string Name, string BaseFull, string BaseShort)>();
        var seenNames = new HashSet<string>(StringComparer.Ordinal) { entry.ClassName };

        if (includeRelated)
        {
            foreach (var extraName in entry.ExtraClasses)
            {
                if (seenNames.Add(extraName) && typesByFullName.TryGetValue($"Il2Cpp.{extraName}", out var extraInfo))
                    extraOrdered.Add(extraInfo);
            }

            foreach (var sub in typesByFullName.Values
                .Where(t => t.BaseFull == fullKey && t.Namespace == "Il2Cpp" && !t.Name.Contains('<') && !t.Name.Contains("ObjectCompilerGenerated"))
                .OrderBy(t => t.Name, StringComparer.Ordinal))
            {
                if (seenNames.Add(sub.Name))
                    extraOrdered.Add(sub);
            }
        }

        int buffA = entry.Index >= 0 ? entry.Index * 2 : -1;
        int buffB = entry.Index >= 0 ? entry.Index * 2 + 1 : -1;

        sb.AppendLine($"# Entity Anatomy: `{entry.ClassName}` ({entry.InGameName})");
        sb.AppendLine();
        if (entry.Index >= 0)
        {
            sb.AppendLine($"* **AdvBuff Pair Index:** `{entry.Index:D2}` (`AdvBuff {buffA}` / `{buffB}` — Non-Shop Odyssey Line)");
            string spPart = entry.SpAdvBuff.HasValue ? $" | SP Evolution `AdvBuff` = `{entry.SpAdvBuff.Value}`" : "";
            sb.AppendLine($"* **Travel Mode Modifiers:** `AdvBuff` = `{buffA}` & `{buffB}`{spPart}");
        }

        string chainText = string.Join(" $\\rightarrow$ ", chain.Select(c => $"`{c}`"));
        sb.AppendLine($"* **Inheritance Chain:** {chainText}");

        if (extraOrdered.Count > 0)
            sb.AppendLine($"* **Sub-Species / SP / Related Classes:** {string.Join(", ", extraOrdered.Select(r => $"`{r.Name}`"))}");

        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine("## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)");
        sb.AppendLine();
        sb.AppendLine("```csharp");
        sb.AppendLine("namespace Il2Cpp");
        sb.AppendLine("{");

        if (!string.IsNullOrEmpty(info.BaseFull)
            && typesByFullName.TryGetValue(info.BaseFull, out var parentInfo)
            && !GenericBaseTypes.Contains(parentInfo.Name))
        {
            sb.AppendLine("    // Immediate base tier");
            AppendClassSignature(sb, reader, provider, parentInfo.Handle, parentInfo.Name, parentInfo.BaseShort);
            sb.AppendLine();
        }

        sb.AppendLine("    // Primary Weak-Ultimate tier");
        AppendClassSignature(sb, reader, provider, info.Handle, info.Name, info.BaseShort);

        foreach (var extra in extraOrdered)
        {
            sb.AppendLine();
            sb.AppendLine($"    // Sub-species / SP / related class");
            AppendClassSignature(sb, reader, provider, extra.Handle, extra.Name, extra.BaseShort);
        }

        sb.AppendLine("}");
        sb.AppendLine("```");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine("## 2. Core Mechanics Breakdown");
        sb.AppendLine();
        sb.AppendLine("1. **[TBD]:** Add in-game behavior, `AdvBuff` modifier effects, and key Harmony hook targets.");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine("Back: [Weak-Ultimate Plant Anatomy Index](README.md) | [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md)");

        return sb.ToString();
    }

    private static void AppendClassSignature(
        StringBuilder sb,
        MetadataReader reader,
        WeakTypeProvider provider,
        TypeDefinitionHandle handle,
        string name,
        string baseShort)
    {
        var td = reader.GetTypeDefinition(handle);
        string baseClause = string.IsNullOrEmpty(baseShort) || baseShort == "Object" ? "" : $" : {baseShort}";
        sb.AppendLine($"    public class {name}{baseClause}");
        sb.AppendLine("    {");

        var props = new List<string>();
        foreach (var ph in td.GetProperties())
        {
            var pd = reader.GetPropertyDefinition(ph);
            var pName = reader.GetString(pd.Name);
            var sig = pd.DecodeSignature(provider, null);
            var accessors = pd.GetAccessors();
            string acc = (!accessors.Getter.IsNil, !accessors.Setter.IsNil) switch
            {
                (true, true) => "{ get; set; }",
                (true, false) => "{ get; }",
                (false, true) => "{ set; }",
                _ => "{ }"
            };
            props.Add($"        public {sig.ReturnType} {pName} {acc}");
        }

        var fields = new List<string>();
        foreach (var fh in td.GetFields())
        {
            var fd = reader.GetFieldDefinition(fh);
            var fName = reader.GetString(fd.Name);
            if (fName.StartsWith("NativeFieldInfoPtr_", StringComparison.Ordinal)
                || fName.StartsWith("NativeMethodInfoPtr_", StringComparison.Ordinal))
                continue;
            var fType = fd.DecodeSignature(provider, null);
            string staticMod = fd.Attributes.HasFlag(FieldAttributes.Static) ? "static " : "";
            fields.Add($"        public {staticMod}{fType} {fName};");
        }

        var methods = new List<string>();
        foreach (var mh in td.GetMethods())
        {
            var md = reader.GetMethodDefinition(mh);
            var mName = reader.GetString(md.Name);
            if (mName.StartsWith("get_", StringComparison.Ordinal)
                || mName.StartsWith("set_", StringComparison.Ordinal)
                || mName is ".ctor" or ".cctor")
                continue;

            var sig = md.DecodeSignature(provider, null);
            var paramNames = new Dictionary<int, string>();
            foreach (var ph in md.GetParameters())
            {
                var p = reader.GetParameter(ph);
                if (p.SequenceNumber > 0)
                    paramNames[p.SequenceNumber] = reader.GetString(p.Name);
            }

            var paramParts = new List<string>();
            for (int i = 0; i < sig.ParameterTypes.Length; i++)
            {
                string pName = paramNames.TryGetValue(i + 1, out var pn) && !string.IsNullOrEmpty(pn)
                    ? pn
                    : $"arg{i}";
                paramParts.Add($"{sig.ParameterTypes[i]} {pName}");
            }

            string access = (md.Attributes & MethodAttributes.MemberAccessMask) switch
            {
                MethodAttributes.Public => "public",
                MethodAttributes.Family => "protected",
                MethodAttributes.FamORAssem => "protected internal",
                MethodAttributes.Assembly => "internal",
                _ => "private"
            };
            string modifiers = "";
            if (md.Attributes.HasFlag(MethodAttributes.Static)) modifiers += "static ";
            else if (md.Attributes.HasFlag(MethodAttributes.Virtual)) modifiers += "virtual ";

            methods.Add($"        {access} {modifiers}{sig.ReturnType} {mName}({string.Join(", ", paramParts)});");
        }

        bool wroteSection = false;
        if (props.Count > 0)
        {
            foreach (var p in props) sb.AppendLine(p);
            wroteSection = true;
        }
        if (fields.Count > 0)
        {
            if (wroteSection) sb.AppendLine();
            foreach (var f in fields) sb.AppendLine(f);
            wroteSection = true;
        }
        if (methods.Count > 0)
        {
            if (wroteSection) sb.AppendLine();
            foreach (var m in methods) sb.AppendLine(m);
        }

        sb.AppendLine("    }");
    }

    private static (string Full, string Short) GetBaseType(MetadataReader reader, EntityHandle handle)
    {
        if (handle.IsNil) return ("", "");
        if (handle.Kind == HandleKind.TypeDefinition)
        {
            var td = reader.GetTypeDefinition((TypeDefinitionHandle)handle);
            var ns = reader.GetString(td.Namespace);
            var name = reader.GetString(td.Name);
            return (string.IsNullOrEmpty(ns) ? name : $"{ns}.{name}", name);
        }
        if (handle.Kind == HandleKind.TypeReference)
        {
            var tr = reader.GetTypeReference((TypeReferenceHandle)handle);
            var ns = reader.GetString(tr.Namespace);
            var name = reader.GetString(tr.Name);
            return (string.IsNullOrEmpty(ns) ? name : $"{ns}.{name}", name);
        }
        return ("", "");
    }

    private static void PrintUsage()
    {
        Console.WriteLine("Usage:");
        Console.WriteLine("  DumpWeakUltimatePlants --index <0..25> [--out <dir>] [--overwrite]");
        Console.WriteLine("  DumpWeakUltimatePlants --plant <ClassName> [--out <dir>] [--overwrite]");
        Console.WriteLine("  DumpWeakUltimatePlants --all [--out <dir>] [--overwrite]");
        Console.WriteLine("Options:");
        Console.WriteLine("  --dll <path>     Path to Assembly-CSharp.dll (default: lib/Game/Assembly-CSharp.dll)");
        Console.WriteLine("  --out <dir>      Write Markdown files to directory instead of stdout");
        Console.WriteLine("  --overwrite      Overwrite existing Markdown files when using --out");
        Console.WriteLine("  --no-related     Skip sub-species / SP / related classes");
    }
}
