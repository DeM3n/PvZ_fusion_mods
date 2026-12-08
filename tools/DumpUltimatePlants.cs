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

internal sealed class SimpleTypeProvider : ISignatureTypeProvider<string, object?>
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
    {
        var td = reader.GetTypeDefinition(handle);
        return CleanGenericTick(reader.GetString(td.Name));
    }

    public string GetTypeFromReference(MetadataReader reader, TypeReferenceHandle handle, byte rawTypeKind)
    {
        var tr = reader.GetTypeReference(handle);
        return CleanGenericTick(reader.GetString(tr.Name));
    }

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
    private static readonly (int Index, string ClassName, string Slug)[] UltimatePlants =
    {
        (0,  "UltimateChomper",       "ultimate-chomper"),
        (1,  "UltimateGatling",       "ultimate-gatling"),
        (2,  "UltimateFume",          "ultimate-fume"),
        (3,  "UltimateTorch",         "ultimate-torch"),
        (4,  "UltimateStar",          "ultimate-star"),
        (5,  "UltimateGloom",         "ultimate-gloom"),
        (6,  "UltimateMelon",         "ultimate-melon"),
        (7,  "UltimateCannon",        "ultimate-cannon"),
        (8,  "UltimateTallNut",       "ultimate-tall-nut"),
        (9,  "UltimateHypno",         "ultimate-hypno"),
        (10, "UltimateBigGatling",    "ultimate-big-gatling"),
        (11, "UltimateCabbage",       "ultimate-cabbage"),
        (12, "UltimatePumpkin",       "ultimate-pumpkin"),
        (13, "UltimateSpring",        "ultimate-spring"),
        (14, "UltimateKelp",          "ultimate-kelp"),
        (15, "UltimateCorn",          "ultimate-corn"),
        (16, "UltimateSpruce",        "ultimate-spruce"),
        (17, "UltimateBigChomper",    "ultimate-big-chomper"),
        (18, "UltimateExplodeCannon", "ultimate-explode-cannon"),
        (19, "UltimateSunflower",     "ultimate-sunflower"),
        (20, "UltimateWinterMelon",   "ultimate-winter-melon"),
        (21, "UltimateCattail",       "ultimate-cattail"),
        (22, "UltimateSeaShroom",     "ultimate-sea-shroom"),
        (23, "UltimateJalapeno",      "ultimate-jalapeno"),
        (24, "UltimateLanternSplit",  "ultimate-lantern-split"),
        (25, "UltimateHelmetGatling", "ultimate-helmet-gatling"),
        (26, "UltimateHugeNut",       "ultimate-huge-nut"),
        (27, "UltimateFurnace",       "ultimate-furnace"),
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
        var provider = new SimpleTypeProvider();

        // Index all types in Il2Cpp namespace (and all namespaces for lookup)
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

        var targets = new List<(int Index, string ClassName, string Slug)>();
        if (dumpAll)
        {
            targets.AddRange(UltimatePlants);
        }
        else if (filterIndex != null)
        {
            var match = UltimatePlants.FirstOrDefault(p => p.Index == filterIndex.Value);
            if (string.IsNullOrEmpty(match.ClassName))
            {
                Console.Error.WriteLine($"Error: Plant index {filterIndex} not found (valid: 0..27).");
                return 1;
            }
            targets.Add(match);
        }
        else if (!string.IsNullOrEmpty(filterPlant))
        {
            var match = UltimatePlants.FirstOrDefault(p => p.ClassName.Equals(filterPlant, StringComparison.OrdinalIgnoreCase));
            if (!string.IsNullOrEmpty(match.ClassName))
            {
                targets.Add(match);
            }
            else
            {
                // Allow dumping arbitrary Il2Cpp class even if not in the 28 list
                targets.Add((-1, filterPlant, filterPlant.ToLowerInvariant()));
            }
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

            string md = GenerateMarkdown(reader, provider, typesByFullName, target.Index, target.ClassName, includeRelated);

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
        SimpleTypeProvider provider,
        Dictionary<string, (TypeDefinitionHandle Handle, string Namespace, string Name, string BaseFull, string BaseShort)> typesByFullName,
        int index,
        string className,
        bool includeRelated)
    {
        var sb = new StringBuilder();
        string fullKey = $"Il2Cpp.{className}";
        var info = typesByFullName[fullKey];

        // Inheritance chain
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

        // Direct subclasses in Il2Cpp
        var subclasses = typesByFullName.Values
            .Where(t => t.BaseFull == fullKey && t.Namespace == "Il2Cpp" && !t.Name.Contains('<'))
            .OrderBy(t => t.Name, StringComparer.Ordinal)
            .ToList();

        // Related classes (Leader_*, or other Il2Cpp classes starting with className)
        var related = includeRelated
            ? typesByFullName.Values
                .Where(t => t.Namespace == "Il2Cpp"
                    && !t.Name.Contains('<')
                    && !t.Name.Contains("ObjectCompilerGenerated")
                    && t.Name != className
                    && !subclasses.Any(s => s.Name == t.Name)
                    && (t.Name == $"Leader_{className}"
                        || (t.Name.StartsWith(className, StringComparison.Ordinal) && !t.Name.EndsWith("Strategy", StringComparison.Ordinal))))
                .OrderBy(t => t.Name, StringComparer.Ordinal)
                .ToList()
            : new();

        int weakBuff = index >= 0 ? index * 2 : -1;
        int strongBuff = index >= 0 ? index * 2 + 1 : -1;

        sb.AppendLine($"# Entity Anatomy: `{className}` ([TBD In-Game Name])");
        sb.AppendLine();
        if (index >= 0)
        {
            sb.AppendLine($"* **Plant Index (`TravelUnlocks`):** `{index}`");
            sb.AppendLine($"* **Travel Mode Modifiers:** Weak `UltiBuff` = `{weakBuff}` | Strong `UltiBuff` = `{strongBuff}`");
        }

        string chainText = string.Join(" $\\rightarrow$ ", chain.Select(c => $"`{c}`"));
        if (subclasses.Count > 0)
            chainText += " $\\rightarrow$ " + string.Join(" / ", subclasses.Select(s => $"`{s.Name}`"));
        sb.AppendLine($"* **Inheritance Chain:** {chainText}");

        if (subclasses.Count > 0 || related.Count > 0)
        {
            var relNames = subclasses.Select(s => $"`{s.Name}`").Concat(related.Select(r => $"`{r.Name}`"));
            sb.AppendLine($"* **Related / Sub-Species Classes:** {string.Join(", ", relNames)}");
        }
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine("## 1. Decompiled Class Signature (`Assembly-CSharp.dll`)");
        sb.AppendLine();
        sb.AppendLine("```csharp");
        sb.AppendLine("namespace Il2Cpp");
        sb.AppendLine("{");

        // Include immediate non-generic base class if useful (e.g., SuperCherryShooter, SuperChomper, BigChomper)
        if (!string.IsNullOrEmpty(info.BaseFull)
            && typesByFullName.TryGetValue(info.BaseFull, out var parentInfo)
            && !GenericBaseTypes.Contains(parentInfo.Name))
        {
            sb.AppendLine($"    // Immediate base tier");
            AppendClassSignature(sb, reader, provider, parentInfo.Handle, parentInfo.Name, parentInfo.BaseShort);
            sb.AppendLine();
        }

        // Main Ultimate class
        sb.AppendLine($"    // Ultimate tier");
        AppendClassSignature(sb, reader, provider, info.Handle, info.Name, info.BaseShort);

        // Subclasses
        foreach (var sub in subclasses)
        {
            sb.AppendLine();
            sb.AppendLine($"    // Sub-species variant");
            AppendClassSignature(sb, reader, provider, sub.Handle, sub.Name, sub.BaseShort);
        }

        // Related classes
        foreach (var rel in related)
        {
            sb.AppendLine();
            sb.AppendLine($"    // Related entity / helper");
            AppendClassSignature(sb, reader, provider, rel.Handle, rel.Name, rel.BaseShort);
        }

        sb.AppendLine("}");
        sb.AppendLine("```");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine("## 2. Core Mechanics Breakdown");
        sb.AppendLine();
        sb.AppendLine("1. **[TBD]:** Add in-game behavior, Weak/Strong modifier details, and key Harmony hook targets.");
        sb.AppendLine();
        sb.AppendLine("---");
        sb.AppendLine();
        sb.AppendLine("Back: [Ultimate Plant Anatomy Index](README.md) | [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md)");

        return sb.ToString();
    }

    private static void AppendClassSignature(
        StringBuilder sb,
        MetadataReader reader,
        SimpleTypeProvider provider,
        TypeDefinitionHandle handle,
        string name,
        string baseShort)
    {
        var td = reader.GetTypeDefinition(handle);
        string baseClause = string.IsNullOrEmpty(baseShort) || baseShort == "Object" ? "" : $" : {baseShort}";
        sb.AppendLine($"    public class {name}{baseClause}");
        sb.AppendLine("    {");

        // Properties (Il2CppInterop exposes native fields as C# properties)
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

        // Non-Il2Cpp-pointer fields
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

        // Methods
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
        Console.WriteLine("  DumpUltimatePlants --index <0..27> [--out <dir>] [--overwrite]");
        Console.WriteLine("  DumpUltimatePlants --plant <ClassName> [--out <dir>] [--overwrite]");
        Console.WriteLine("  DumpUltimatePlants --all [--out <dir>] [--overwrite]");
        Console.WriteLine("Options:");
        Console.WriteLine("  --dll <path>     Path to Assembly-CSharp.dll (default: lib/Game/Assembly-CSharp.dll)");
        Console.WriteLine("  --out <dir>      Write Markdown files to directory instead of stdout");
        Console.WriteLine("  --overwrite      Overwrite existing Markdown files when using --out");
        Console.WriteLine("  --no-related     Skip related classes (e.g., Leader_*, sub-variants)");
    }
}
