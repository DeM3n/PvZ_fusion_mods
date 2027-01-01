#nullable enable
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Reflection;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace AffinityHudTFT
{
    internal enum AffinityVisualTier
    {
        Inactive = 0,
        Bronze = 1,
        Silver = 2,
        Gold = 3,
        Diamond = 4,
        ImperialJade = 5
    }

    internal static class ProceduralSprites
    {
        private static bool _initialized;

        internal static Sprite[] HexSprites { get; } = new Sprite[6];
        internal static Sprite? ObsidianBannerSprite { get; private set; }
        internal static Sprite? ObsidianBannerHoverSprite { get; private set; }
        internal static Sprite? JadeBannerSprite { get; private set; }
        internal static Sprite? JadeBannerHoverSprite { get; private set; }
        internal static Sprite? JadeRefractionSprite { get; private set; }
        internal static Sprite? CrystalStarSprite { get; private set; }
        internal static Sprite? RoundedPillSprite { get; private set; }
        internal static Sprite? RoundedBorderSprite { get; private set; }
        internal static Sprite? TooltipBgSprite { get; private set; }
        internal static Sprite? ShimmerSprite { get; private set; }
        internal static Sprite? CircleDotSprite { get; private set; }

        private static readonly Dictionary<int, Sprite> _emblemCache = new();
        private static readonly List<UnityEngine.Object> _keepAlive = new();
        private static bool _embeddedEmblemsLoaded;

        internal static void EnsureInitialized()
        {
            if (_initialized) return;
            _initialized = true;

            LoadEmbeddedEmblems();

            HexSprites[(int)AffinityVisualTier.Inactive] = CreateHexSprite(AffinityVisualTier.Inactive);
            HexSprites[(int)AffinityVisualTier.Bronze] = CreateHexSprite(AffinityVisualTier.Bronze);
            HexSprites[(int)AffinityVisualTier.Silver] = CreateHexSprite(AffinityVisualTier.Silver);
            HexSprites[(int)AffinityVisualTier.Gold] = CreateHexSprite(AffinityVisualTier.Gold);
            HexSprites[(int)AffinityVisualTier.Diamond] = CreateHexSprite(AffinityVisualTier.Diamond);
            HexSprites[(int)AffinityVisualTier.ImperialJade] = CreateHexSprite(AffinityVisualTier.ImperialJade);

            ObsidianBannerSprite = CreateGradientBannerSprite(
                new Color(0.047f, 0.067f, 0.090f, 0.96f),
                new Color(0.067f, 0.098f, 0.129f, 0.90f),
                new Color(0.047f, 0.067f, 0.090f, 0.72f),
                new Color(1f, 1f, 1f, 0.16f));

            ObsidianBannerHoverSprite = CreateGradientBannerSprite(
                new Color(0.075f, 0.110f, 0.149f, 0.98f),
                new Color(0.106f, 0.157f, 0.204f, 0.95f),
                new Color(0.075f, 0.110f, 0.149f, 0.82f),
                new Color(1f, 1f, 1f, 0.34f));

            JadeBannerSprite = CreateGradientBannerSprite(
                new Color(0.020f, 0.078f, 0.086f, 0.98f),
                new Color(0.039f, 0.196f, 0.165f, 0.94f),
                new Color(0.031f, 0.110f, 0.094f, 0.86f),
                new Color(0.431f, 0.906f, 0.718f, 0.42f));

            JadeBannerHoverSprite = CreateGradientBannerSprite(
                new Color(0.031f, 0.118f, 0.125f, 0.99f),
                new Color(0.055f, 0.267f, 0.220f, 0.96f),
                new Color(0.043f, 0.157f, 0.133f, 0.90f),
                new Color(0.655f, 0.953f, 0.816f, 0.64f));

            JadeRefractionSprite = CreateJadeRefractionSprite(96);
            CrystalStarSprite = CreateCrystalStarSprite(32);

            RoundedPillSprite = CreateRoundedRectSprite(48, 48, 9f, 1.5f,
                Color.white, new Color(1f, 1f, 1f, 0.95f), fillInterior: true);

            RoundedBorderSprite = CreateRoundedRectSprite(48, 48, 10f, 1.6f,
                Color.clear, Color.white, fillInterior: false);

            TooltipBgSprite = CreateRoundedRectSprite(64, 64, 14f, 1.8f,
                new Color(0.043f, 0.067f, 0.090f, 0.985f),
                new Color(1f, 1f, 1f, 0.24f),
                fillInterior: true);

            ShimmerSprite = CreateShimmerSprite(64, 32);
            CircleDotSprite = CreateCircleSprite(20);
        }

        internal static Sprite GetHexSprite(AffinityVisualTier tier)
        {
            EnsureInitialized();
            return HexSprites[(int)tier];
        }

        private static void LoadEmbeddedEmblems()
        {
            if (_embeddedEmblemsLoaded) return;
            _embeddedEmblemsLoaded = true;

            try
            {
                var asm = Assembly.GetExecutingAssembly();
                using var resStream = asm.GetManifestResourceStream("AffinityHudTFT.Resources.affinity-icons.bin");
                if (resStream == null) return;

                using var deflate = new DeflateStream(resStream, CompressionMode.Decompress);
                using var ms = new MemoryStream();
                deflate.CopyTo(ms);
                ms.Position = 0;

                using var br = new BinaryReader(ms);
                byte m0 = br.ReadByte(), m1 = br.ReadByte(), m2 = br.ReadByte(), m3 = br.ReadByte();
                if (m0 != (byte)'A' || m1 != (byte)'F' || m2 != (byte)'T' || m3 != (byte)'1') return;

                int count = br.ReadUInt16();
                int size = br.ReadUInt16();
                int pixelCount = size * size;

                for (int i = 1; i <= count; i++)
                {
                    byte[] alphaBytes = br.ReadBytes(pixelCount);
                    if (alphaBytes.Length < pixelCount) break;

                    var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
                    var pixels = new Il2CppStructArray<Color32>(pixelCount);
                    for (int p = 0; p < pixelCount; p++)
                        pixels[p] = new Color32(255, 255, 255, alphaBytes[p]);

                    tex.SetPixels32(pixels);
                    _emblemCache[i] = FinishSprite(tex);
                }
            }
            catch (Exception ex)
            {
                MelonLoader.MelonLogger.Warning($"[AffinityHudTFT] Failed to load embedded emblems, falling back to procedural SDF: {ex.Message}");
            }
        }

        internal static Sprite GetEmblemSprite(int synergyId)
        {
            EnsureInitialized();
            if (_emblemCache.TryGetValue(synergyId, out var cached) && cached != null)
                return cached;

            var sprite = CreateVectorEmblemSprite(synergyId);
            _emblemCache[synergyId] = sprite;
            return sprite;
        }

        internal static Color GetTierCountBgColor(AffinityVisualTier tier) => tier switch
        {
            AffinityVisualTier.Bronze => new Color(0.259f, 0.153f, 0.086f, 0.90f),
            AffinityVisualTier.Silver => new Color(0.165f, 0.212f, 0.259f, 0.92f),
            AffinityVisualTier.Gold => new Color(0.282f, 0.208f, 0.055f, 0.94f),
            AffinityVisualTier.Diamond => new Color(0.094f, 0.204f, 0.290f, 0.94f),
            AffinityVisualTier.ImperialJade => new Color(0.024f, 0.306f, 0.231f, 0.96f),
            _ => new Color(0.110f, 0.141f, 0.173f, 0.88f),
        };

        internal static Color GetTierBorderColor(AffinityVisualTier tier) => tier switch
        {
            AffinityVisualTier.Bronze => new Color(0.804f, 0.522f, 0.290f, 0.45f),
            AffinityVisualTier.Silver => new Color(0.769f, 0.839f, 0.902f, 0.48f),
            AffinityVisualTier.Gold => new Color(0.980f, 0.800f, 0.082f, 0.58f),
            AffinityVisualTier.Diamond => new Color(0.647f, 0.953f, 0.988f, 0.78f),
            AffinityVisualTier.ImperialJade => new Color(0.431f, 0.906f, 0.718f, 0.88f),
            _ => new Color(0.580f, 0.639f, 0.722f, 0.20f),
        };

        internal static Color GetTierCountTextColor(AffinityVisualTier tier) => tier switch
        {
            AffinityVisualTier.Bronze => new Color(1f, 0.824f, 0.651f, 1f),
            AffinityVisualTier.Silver => new Color(0.945f, 0.961f, 0.976f, 1f),
            AffinityVisualTier.Gold => new Color(0.996f, 0.941f, 0.541f, 1f),
            AffinityVisualTier.Diamond => Color.white,
            AffinityVisualTier.ImperialJade => new Color(0.925f, 0.992f, 0.961f, 1f),
            _ => new Color(0.580f, 0.639f, 0.722f, 1f),
        };

        internal static Color GetEmblemTint(AffinityVisualTier tier) => tier switch
        {
            AffinityVisualTier.Inactive => new Color(0.60f, 0.66f, 0.74f, 0.95f),
            AffinityVisualTier.Bronze => new Color(0.14f, 0.07f, 0.02f, 0.96f),
            AffinityVisualTier.Silver => new Color(0.09f, 0.13f, 0.17f, 0.96f),
            AffinityVisualTier.Gold => new Color(0.17f, 0.10f, 0.00f, 0.96f),
            AffinityVisualTier.Diamond => new Color(0.05f, 0.09f, 0.15f, 0.96f),
            AffinityVisualTier.ImperialJade => new Color(0.012f, 0.118f, 0.082f, 0.97f),
            _ => Color.white
        };

        // =========================================================================
        // Texture -> Sprite helpers
        // =========================================================================
        private static Sprite FinishSprite(Texture2D tex, Vector4 border = default)
        {
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.filterMode = FilterMode.Bilinear;
            tex.hideFlags = HideFlags.DontUnloadUnusedAsset;
            tex.Apply(false, false);

            var sprite = Sprite.Create(
                tex,
                new Rect(0f, 0f, tex.width, tex.height),
                new Vector2(0.5f, 0.5f),
                100f,
                0u,
                SpriteMeshType.FullRect,
                border);
            sprite.hideFlags = HideFlags.DontUnloadUnusedAsset;
            _keepAlive.Add(tex);
            _keepAlive.Add(sprite);
            return sprite;
        }

        // Pointy-top hexagon signed distance field (radius = distance from center to flat side)
        private static float HexSdf(float px, float py, float r)
        {
            // Pointy top: rotate 90deg -> flat-top formula uses (|y|, |x|)
            float ax = MathF.Abs(px);
            float ay = MathF.Abs(py);
            // Dot with normal (sqrt(3)/2, 0.5)
            float d = MathF.Max(ax * 0.8660254f + ay * 0.5f, ay) - r;
            return d;
        }

        private static Sprite CreateHexSprite(AffinityVisualTier tier)
        {
            const int size = 96;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Il2CppStructArray<Color32>(size * size);

            float half = size * 0.5f;
            float outerR = size * 0.42f;
            float innerR = outerR - 4.5f;
            float bevelR = outerR - 8.0f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) - half;
                    float dy = (y + 0.5f) - half;

                    // Swap dx/dy so vertices point top & bottom (TFT style pointy-top hex)
                    float dOuter = HexSdf(dy, dx, outerR);
                    float alpha = Clamp01(0.5f - dOuter);
                    if (alpha <= 0.001f)
                    {
                        pixels[y * size + x] = new Color32(0, 0, 0, 0);
                        continue;
                    }

                    // Diagonal gradient t: 0 at top-left, 1 at bottom-right
                    float t = Clamp01(((dx / outerR) - (dy / outerR)) * 0.35f + 0.5f);
                    Color baseCol = EvaluateHexGradient(tier, t, dx, dy, outerR);

                    float dInner = HexSdf(dy, dx, innerR);
                    float dBevel = HexSdf(dy, dx, bevelR);

                    // Outer metallic stroke rim
                    if (dInner > -1.0f)
                    {
                        float rimBlend = Clamp01(dInner + 0.5f);
                        Color rimCol = GetHexRimColor(tier, t);
                        baseCol = Color.Lerp(baseCol, rimCol, rimBlend);
                    }
                    // Subtle inner facet ring
                    else if (MathF.Abs(dBevel) < 1.3f)
                    {
                        float ringStrength = tier == AffinityVisualTier.ImperialJade ? 0.64f
                            : (tier == AffinityVisualTier.Diamond ? 0.58f : 0.24f);
                        float ringAlpha = (1f - MathF.Abs(dBevel) / 1.3f) * ringStrength;
                        baseCol = Color.Lerp(baseCol, Color.white, ringAlpha);
                    }

                    // Imperial Jade 6-wedge crystal facets & translucent glassy center table
                    if (tier == AffinityVisualTier.ImperialJade && dInner <= -1.0f)
                    {
                        float tableR = outerR * 0.62f;
                        float dTable = HexSdf(dy, dx, tableR);
                        if (dTable > 0f)
                        {
                            // 6 angular wedges around outer bevel for cut-jade refraction
                            float ang = MathF.Atan2(dy, dx); // radians [-pi, pi]
                            float deg = ang * (180f / MathF.PI) + 90f;
                            if (deg < 0f) deg += 360f;
                            int wedge = ((int)(deg / 60f)) % 6;
                            if (wedge == 0 || wedge == 5)
                                baseCol = Color.Lerp(baseCol, new Color(0.996f, 0.976f, 0.765f, 1f), 0.28f);
                            else if (wedge == 1 || wedge == 4)
                                baseCol = Color.Lerp(baseCol, new Color(0.655f, 0.953f, 0.816f, 1f), 0.18f);
                            else
                                baseCol = Color.Lerp(baseCol, new Color(0.008f, 0.173f, 0.133f, 1f), 0.26f);
                        }
                        else
                        {
                            // Glassy translucent bright heart so dark engraved emblem pops cleanly
                            float distFromSpot = MathF.Sqrt(
                                (dx + outerR * 0.10f) * (dx + outerR * 0.10f) +
                                (dy - outerR * 0.14f) * (dy - outerR * 0.14f));
                            float sheen = Clamp01(1f - distFromSpot / (outerR * 0.76f));
                            baseCol = Color.Lerp(baseCol, new Color(0.941f, 0.992f, 0.980f, 1f), sheen * 0.56f);
                        }

                        if (MathF.Abs(dTable) < 1.15f)
                        {
                            float tAlpha = (1f - MathF.Abs(dTable) / 1.15f) * 0.52f;
                            baseCol = Color.Lerp(baseCol, Color.white, tAlpha);
                        }
                    }

                    // Prismatic inner crystalline sheen
                    if (tier == AffinityVisualTier.Diamond && dBevel < 0f)
                    {
                        baseCol = Color.Lerp(baseCol, Color.white, 0.34f);
                    }

                    // Slight dark inner bevel depth on non-diamond / non-jade
                    if (tier != AffinityVisualTier.Diamond && tier != AffinityVisualTier.ImperialJade && dInner < 0f && dBevel > 0f)
                    {
                        baseCol = Color.Lerp(baseCol, Color.black, 0.14f);
                    }

                    baseCol.a = alpha;
                    pixels[y * size + x] = (Color32)baseCol;
                }
            }

            tex.SetPixels32(pixels);
            return FinishSprite(tex);
        }

        private static Color EvaluateHexGradient(AffinityVisualTier tier, float t, float dx, float dy, float r)
        {
            switch (tier)
            {
                case AffinityVisualTier.Inactive:
                    return Color.Lerp(new Color(0.17f, 0.21f, 0.25f, 1f), new Color(0.09f, 0.11f, 0.14f, 1f), t);
                case AffinityVisualTier.Bronze:
                    return MultiLerp(t,
                        new Color(0.875f, 0.604f, 0.384f, 1f),
                        new Color(0.659f, 0.384f, 0.204f, 1f),
                        new Color(0.420f, 0.224f, 0.102f, 1f));
                case AffinityVisualTier.Silver:
                    return MultiLerp(t,
                        new Color(0.953f, 0.969f, 0.984f, 1f),
                        new Color(0.659f, 0.722f, 0.784f, 1f),
                        new Color(0.400f, 0.463f, 0.525f, 1f));
                case AffinityVisualTier.Gold:
                    return MultiLerp(t,
                        new Color(1.000f, 0.945f, 0.600f, 1f),
                        new Color(0.918f, 0.702f, 0.031f, 1f),
                        new Color(0.604f, 0.392f, 0.016f, 1f));
                case AffinityVisualTier.Diamond:
                {
                    // Prismatic multi-stop holographic rainbow sweep
                    float u = Clamp01(((dx / r) * 0.55f - (dy / r) * 0.45f) * 0.55f + 0.5f);
                    return MultiLerp5(u,
                        new Color(0.647f, 0.953f, 0.988f, 1f), // cyan
                        new Color(0.976f, 0.659f, 0.831f, 1f), // pink
                        new Color(0.996f, 0.941f, 0.541f, 1f), // pale gold
                        new Color(0.576f, 0.773f, 0.992f, 1f), // sky blue
                        new Color(0.769f, 0.710f, 0.992f, 1f)); // lavender
                }
                case AffinityVisualTier.ImperialJade:
                {
                    // Variant B: Prismatic Glass Imperial Jade (aqua -> imperial emerald -> chartreuse gold -> deep viridian)
                    float u = Clamp01(((dx / r) * 0.52f - (dy / r) * 0.48f) * 0.56f + 0.5f);
                    return MultiLerp5(u,
                        new Color(0.600f, 0.965f, 0.894f, 1f), // #99F6E4 aqua jade
                        new Color(0.204f, 0.827f, 0.600f, 1f), // #34D399 bright emerald
                        new Color(0.851f, 0.976f, 0.616f, 1f), // #D9F99D chartreuse jade-gold
                        new Color(0.063f, 0.725f, 0.506f, 1f), // #10B981 imperial emerald
                        new Color(0.024f, 0.373f, 0.275f, 1f)); // #065F46 deep viridian
                }
                default:
                    return Color.gray;
            }
        }

        private static Color GetHexRimColor(AffinityVisualTier tier, float t) => tier switch
        {
            AffinityVisualTier.Inactive => new Color(0.29f, 0.35f, 0.42f, 1f),
            AffinityVisualTier.Bronze => Color.Lerp(new Color(0.93f, 0.68f, 0.45f, 1f), new Color(0.55f, 0.30f, 0.14f, 1f), t),
            AffinityVisualTier.Silver => Color.Lerp(new Color(0.96f, 0.98f, 1.00f, 1f), new Color(0.55f, 0.63f, 0.70f, 1f), t),
            AffinityVisualTier.Gold => Color.Lerp(new Color(1.00f, 0.96f, 0.72f, 1f), new Color(0.78f, 0.54f, 0.05f, 1f), t),
            AffinityVisualTier.Diamond => Color.white,
            AffinityVisualTier.ImperialJade => MultiLerp(t,
                new Color(1.000f, 1.000f, 1.000f, 1f),  // platinum white
                new Color(0.655f, 0.953f, 0.816f, 1f),  // pale jade mint
                new Color(0.992f, 0.902f, 0.541f, 1f)), // champagne gold
            _ => Color.gray
        };

        private static Sprite CreateGradientBannerSprite(Color left, Color mid, Color right, Color borderCol)
        {
            const int w = 256;
            const int h = 64;
            const float radius = 12f;
            const float border = 1.6f;

            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Il2CppStructArray<Color32>(w * h);

            float hw = w * 0.5f;
            float hh = h * 0.5f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float px = (x + 0.5f) - hw;
                    float py = (y + 0.5f) - hh;
                    float d = RoundedBoxSdf(px, py, hw - 1f, hh - 1f, radius);
                    float alpha = Clamp01(0.5f - d);
                    if (alpha <= 0.001f)
                    {
                        pixels[y * w + x] = new Color32(0, 0, 0, 0);
                        continue;
                    }

                    float u = (float)x / (w - 1);
                    Color fill = u < 0.68f
                        ? Color.Lerp(left, mid, u / 0.68f)
                        : Color.Lerp(mid, right, (u - 0.68f) / 0.32f);

                    float borderMask = Clamp01((d + border) * 1.1f);
                    // Fade border softly on right edge
                    Color b = borderCol;
                    b.a *= Mathf.Lerp(1f, 0.55f, u);
                    Color col = Color.Lerp(fill, new Color(
                        Mathf.Lerp(fill.r, b.r, b.a),
                        Mathf.Lerp(fill.g, b.g, b.a),
                        Mathf.Lerp(fill.b, b.b, b.a),
                        Mathf.Max(fill.a, b.a)), borderMask);

                    col.a *= alpha;
                    pixels[y * w + x] = (Color32)col;
                }
            }

            tex.SetPixels32(pixels);
            return FinishSprite(tex, new Vector4(16f, 16f, 16f, 16f));
        }

        private static Sprite CreateRoundedRectSprite(int w, int h, float radius, float borderWidth, Color fillCol, Color borderCol, bool fillInterior)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Il2CppStructArray<Color32>(w * h);

            float hw = w * 0.5f;
            float hh = h * 0.5f;

            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float px = (x + 0.5f) - hw;
                    float py = (y + 0.5f) - hh;
                    float d = RoundedBoxSdf(px, py, hw - 1f, hh - 1f, radius);
                    float outerA = Clamp01(0.5f - d);
                    if (outerA <= 0.001f)
                    {
                        pixels[y * w + x] = new Color32(0, 0, 0, 0);
                        continue;
                    }

                    float borderMask = Clamp01((d + borderWidth) * 1.2f);
                    Color col;
                    if (fillInterior)
                    {
                        col = Color.Lerp(fillCol, new Color(
                            Mathf.Lerp(fillCol.r, borderCol.r, borderCol.a),
                            Mathf.Lerp(fillCol.g, borderCol.g, borderCol.a),
                            Mathf.Lerp(fillCol.b, borderCol.b, borderCol.a),
                            Mathf.Max(fillCol.a, borderCol.a)), borderMask);
                    }
                    else
                    {
                        col = borderCol;
                        col.a *= borderMask;
                    }

                    col.a *= outerA;
                    pixels[y * w + x] = (Color32)col;
                }
            }

            tex.SetPixels32(pixels);
            float slice = MathF.Ceiling(radius + 2f);
            return FinishSprite(tex, new Vector4(slice, slice, slice, slice));
        }

        private static Sprite CreateShimmerSprite(int w, int h)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false);
            var pixels = new Il2CppStructArray<Color32>(w * h);

            for (int y = 0; y < h; y++)
            {
                float ny = (float)y / h;
                for (int x = 0; x < w; x++)
                {
                    float nx = (float)x / w;
                    // Tilted bright streak across center
                    float center = 0.5f + (ny - 0.5f) * 0.35f;
                    float dist = MathF.Abs(nx - center);
                    float a = Clamp01(1f - dist / 0.28f);
                    a = a * a * 0.28f;
                    pixels[y * w + x] = (Color32)new Color(1f, 1f, 1f, a);
                }
            }

            tex.SetPixels32(pixels);
            return FinishSprite(tex);
        }

        private static Sprite CreateCircleSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Il2CppStructArray<Color32>(size * size);
            float half = size * 0.5f;
            float r = half - 1.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) - half;
                    float dy = (y + 0.5f) - half;
                    float d = MathF.Sqrt(dx * dx + dy * dy) - r;
                    float a = Clamp01(0.5f - d);
                    pixels[y * size + x] = (Color32)new Color(1f, 1f, 1f, a);
                }
            }

            tex.SetPixels32(pixels);
            return FinishSprite(tex);
        }

        /// <summary>
        /// Circularly-feathered crystal refraction sheen disc inscribed strictly inside the hexagon
        /// so rotating it simulates glossy Imperial Jade internal refraction with zero rim bleed.
        /// </summary>
        private static Sprite CreateJadeRefractionSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Il2CppStructArray<Color32>(size * size);
            float half = size * 0.5f;
            float maxR = size * 0.355f; // Safely inside hex apothem (~0.42 * size) at all rotation angles

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float dx = (x + 0.5f) - half;
                    float dy = (y + 0.5f) - half;
                    float dist = MathF.Sqrt(dx * dx + dy * dy);
                    float radialMask = Clamp01(1f - MathF.Pow(dist / maxR, 2.2f));
                    if (radialMask <= 0.002f)
                    {
                        pixels[y * size + x] = new Color32(0, 0, 0, 0);
                        continue;
                    }

                    // Diagonal crystal light band + warm jade-gold secondary edge
                    float bandDist = MathF.Abs(dy * 0.92f - dx * 0.38f) / maxR;
                    float band = Clamp01(1f - bandDist / 0.42f);
                    band = band * band;

                    Color tint = Color.Lerp(
                        new Color(0.941f, 0.992f, 0.980f, 1f), // crystal jade-white
                        new Color(0.996f, 0.941f, 0.541f, 1f), // warm chartreuse-gold
                        Clamp01((dx / maxR) * 0.5f + 0.5f));

                    float alpha = band * radialMask * 0.58f;
                    tint.a = alpha;
                    pixels[y * size + x] = (Color32)tint;
                }
            }

            tex.SetPixels32(pixels);
            return FinishSprite(tex);
        }

        /// <summary>
        /// Anti-aliased 4-point crystal star sparkle sprite used for Imperial Jade corner sparkles & drifting banner motes.
        /// </summary>
        private static Sprite CreateCrystalStarSprite(int size)
        {
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Il2CppStructArray<Color32>(size * size);
            float half = size * 0.5f;
            float r = half - 1.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = MathF.Abs((x + 0.5f) - half) / r;
                    float ny = MathF.Abs((y + 0.5f) - half) / r;
                    // Concave 4-point star (astroid curve: x^0.55 + y^0.55 <= 1)
                    float starVal = MathF.Pow(nx, 0.56f) + MathF.Pow(ny, 0.56f);
                    float starAlpha = Clamp01((1.0f - starVal) * 3.8f);
                    float coreGlow = Clamp01(1f - MathF.Sqrt(nx * nx + ny * ny) * 1.45f);
                    float a = Clamp01(MathF.Max(starAlpha, coreGlow * coreGlow * 0.72f));
                    pixels[y * size + x] = (Color32)new Color(1f, 1f, 1f, a);
                }
            }

            tex.SetPixels32(pixels);
            return FinishSprite(tex);
        }

        // =========================================================================
        // 18 Minimalist TFT-style Vector Emblems (64x64 anti-aliased SDF)
        // Coordinates normalized to [-1, 1] with y pointing UP
        // =========================================================================
        private static Sprite CreateVectorEmblemSprite(int synergyId)
        {
            const int size = 64;
            var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            var pixels = new Il2CppStructArray<Color32>(size * size);
            float half = size * 0.5f;
            float scale = size * 0.38f;

            for (int y = 0; y < size; y++)
            {
                float ny = ((y + 0.5f) - half) / scale;
                for (int x = 0; x < size; x++)
                {
                    float nx = ((x + 0.5f) - half) / scale;
                    float d = EvaluateEmblemSdf(synergyId, nx, ny);
                    // Convert normalized distance to pixel-space AA
                    float a = Clamp01(0.5f - d * (scale * 0.65f));
                    pixels[y * size + x] = (Color32)new Color(1f, 1f, 1f, a);
                }
            }

            tex.SetPixels32(pixels);
            return FinishSprite(tex);
        }

        private static float EvaluateEmblemSdf(int id, float x, float y)
        {
            // Custom Affinity #19 (Overchargers): Twin Overcharge Lightning Bolts + Halo Ring
            if (id == 19)
            {
                float b1 = SegmentSdf(x, y, 0.02f, 0.82f, -0.34f, 0.04f) - 0.13f;
                float b2 = SegmentSdf(x, y, -0.34f, 0.04f, 0.08f, 0.04f) - 0.11f;
                float b3 = SegmentSdf(x, y, 0.08f, 0.04f, -0.26f, -0.82f) - 0.13f;
                float mainBolt = MathF.Min(b1, MathF.Min(b2, b3));

                float e1 = SegmentSdf(x, y, 0.48f, 0.60f, 0.18f, -0.02f) - 0.095f;
                float e2 = SegmentSdf(x, y, 0.18f, -0.02f, 0.50f, -0.02f) - 0.085f;
                float e3 = SegmentSdf(x, y, 0.50f, -0.02f, 0.22f, -0.64f) - 0.095f;
                float echoBolt = MathF.Min(e1, MathF.Min(e2, e3));

                return MathF.Min(mainBolt, echoBolt);
            }

            // Semantic mappings verified from Assembly-CSharp SynergyType enum:
            // 9 = Demolitionists (Bomb), 10 = Magnetrons (Magnet), 12 = Bulwarks (Shield),
            // 14 = Razorwires (Crossed Spikes), 15 = Cryonicists (Snowflake),
            // 17 = Fireworkers (Burst Star), 18 = Necromancers (Skull)
            // 1..8, 11, 13, 16: distinct botanical/tactical TFT emblems
            int slot = ((id - 1) % 18 + 18) % 18 + 1;
            switch (slot)
            {
                case 9: // Demolitionists: Bomb + Fuse + Spark
                {
                    float body = CircleSdf(x + 0.05f, y + 0.14f, 0.56f);
                    float cap = BoxSdf(x + 0.05f, y - 0.44f, 0.20f, 0.11f);
                    float fuse = SegmentSdf(x, y, 0.02f, 0.52f, 0.46f, 0.78f) - 0.07f;
                    float spark1 = SegmentSdf(x, y, 0.36f, 0.80f, 0.74f, 0.80f) - 0.055f;
                    float spark2 = SegmentSdf(x, y, 0.55f, 0.60f, 0.55f, 0.96f) - 0.055f;
                    return MathF.Min(MathF.Min(body, cap), MathF.Min(fuse, MathF.Min(spark1, spark2)));
                }
                case 10: // Magnetrons: U-Magnet
                {
                    float ring = MathF.Abs(CircleSdf(x, y + 0.08f, 0.50f)) - 0.15f;
                    float bottomArc = MathF.Max(ring, y + 0.08f);
                    float leftArm = BoxSdf(x + 0.50f, y - 0.25f, 0.15f, 0.36f);
                    float rightArm = BoxSdf(x - 0.50f, y - 0.25f, 0.15f, 0.36f);
                    float uShape = MathF.Min(bottomArc, MathF.Min(leftArm, rightArm));
                    // Cut tiny gap for pole tips
                    float gap = BoxSdf(x, y - 0.43f, 0.78f, 0.045f);
                    return MathF.Max(uShape, -gap);
                }
                case 12: // Bulwarks: Heater Shield
                {
                    float ax = MathF.Abs(x);
                    float top = y - 0.74f;
                    float sides = ax - 0.66f;
                    float bottomCurve = (ax * 0.92f - y * 0.65f) - 0.52f;
                    float shield = MathF.Max(MathF.Max(top, sides), MathF.Max(bottomCurve, -y - 0.86f));
                    // Inner crest cutout
                    float inner = MathF.Max(MathF.Abs(x) - 0.14f, MathF.Abs(y - 0.05f) - 0.34f);
                    float crossH = MathF.Max(MathF.Abs(x) - 0.34f, MathF.Abs(y - 0.16f) - 0.12f);
                    float emblem = MathF.Min(inner, crossH);
                    return MathF.Max(shield, -emblem * 0.85f);
                }
                case 14: // Razorwires: Crossed Spikes / Caltrop Star
                {
                    float s1 = DiamondSdf(x, y, 0.86f, 0.22f);
                    float s2 = DiamondSdf(y, x, 0.86f, 0.22f);
                    float rx = (x + y) * 0.7071f;
                    float ry = (y - x) * 0.7071f;
                    float s3 = DiamondSdf(rx, ry, 0.72f, 0.16f);
                    float s4 = DiamondSdf(ry, rx, 0.72f, 0.16f);
                    return MathF.Min(MathF.Min(s1, s2), MathF.Min(s3, s4));
                }
                case 15: // Cryonicists: 6-point Snowflake
                {
                    float d = SegmentSdf(x, y, 0f, -0.82f, 0f, 0.82f) - 0.095f;
                    float c60 = 0.5f, s60 = 0.8660254f;
                    float x1 = x * c60 - y * s60, y1 = x * s60 + y * c60;
                    float x2 = x * c60 + y * s60, y2 = -x * s60 + y * c60;
                    d = MathF.Min(d, SegmentSdf(x1, y1, 0f, -0.82f, 0f, 0.82f) - 0.095f);
                    d = MathF.Min(d, SegmentSdf(x2, y2, 0f, -0.82f, 0f, 0.82f) - 0.095f);
                    d = MathF.Min(d, CircleSdf(x, y, 0.24f));
                    return d;
                }
                case 17: // Fireworkers: 8-ray Burst Flame
                {
                    float ang = MathF.Atan2(y, x);
                    float r = MathF.Sqrt(x * x + y * y);
                    float petals = 0.56f + 0.30f * MathF.Cos(ang * 6f);
                    float star = r - petals;
                    float hole = CircleSdf(x, y, 0.20f);
                    return MathF.Max(star, -hole);
                }
                case 18: // Necromancers: Stylized Skull
                {
                    float cranium = CircleSdf(x, y - 0.18f, 0.56f);
                    float jaw = BoxSdf(x, y + 0.44f, 0.34f, 0.26f) - 0.08f;
                    float skull = MathF.Min(cranium, jaw);
                    float eyeL = CircleSdf(x + 0.22f, y - 0.14f, 0.14f);
                    float eyeR = CircleSdf(x - 0.22f, y - 0.14f, 0.14f);
                    float nose = TriangleSdf(x, y + 0.12f, 0.11f);
                    return MathF.Max(skull, -MathF.Min(MathF.Min(eyeL, eyeR), nose));
                }
                case 1: // Forest / Botanical Leaf
                {
                    float rx = (x + y) * 0.7071f;
                    float ry = (y - x) * 0.7071f;
                    float leaf = MathF.Max(CircleSdf(rx, ry + 0.48f, 0.92f), CircleSdf(rx, ry - 0.48f, 0.92f));
                    float vein = SegmentSdf(x, y, -0.62f, -0.62f, 0.42f, 0.42f) - 0.055f;
                    return MathF.Max(leaf, -vein);
                }
                case 2: // River / Triple Wave
                {
                    float w1 = MathF.Abs(y - 0.38f - 0.14f * MathF.Sin(x * 4.5f)) - 0.10f;
                    float w2 = MathF.Abs(y - 0.00f - 0.14f * MathF.Sin(x * 4.5f)) - 0.10f;
                    float w3 = MathF.Abs(y + 0.38f - 0.14f * MathF.Sin(x * 4.5f)) - 0.10f;
                    float waves = MathF.Min(w1, MathF.Min(w2, w3));
                    return MathF.Max(waves, MathF.Abs(x) - 0.76f);
                }
                case 3: // Sunburst / Radiant
                {
                    float core = CircleSdf(x, y, 0.38f);
                    float ang = MathF.Atan2(y, x);
                    float r = MathF.Sqrt(x * x + y * y);
                    float rays = MathF.Max(r - 0.84f, 0.48f - r);
                    float rayMask = MathF.Cos(ang * 8f) - 0.35f;
                    float raySdf = MathF.Max(rays, -rayMask * 0.35f);
                    return MathF.Min(core, raySdf);
                }
                case 4: // Lightning Bolt
                {
                    float s1 = SegmentSdf(x, y, 0.20f, 0.80f, -0.26f, 0.06f) - 0.15f;
                    float s2 = SegmentSdf(x, y, -0.26f, 0.06f, 0.24f, 0.06f) - 0.13f;
                    float s3 = SegmentSdf(x, y, 0.24f, 0.06f, -0.22f, -0.80f) - 0.15f;
                    return MathF.Min(s1, MathF.Min(s2, s3));
                }
                case 5: // Crosshair / Precision
                {
                    float ring = MathF.Abs(CircleSdf(x, y, 0.56f)) - 0.10f;
                    float hLine = MathF.Max(MathF.Abs(y) - 0.07f, MathF.Abs(x) - 0.84f);
                    float vLine = MathF.Max(MathF.Abs(x) - 0.07f, MathF.Abs(y) - 0.84f);
                    float centerGap = CircleSdf(x, y, 0.22f);
                    float cross = MathF.Max(MathF.Min(hLine, vLine), -centerGap);
                    return MathF.Min(ring, MathF.Min(cross, CircleSdf(x, y, 0.12f)));
                }
                case 6: // Crown / Royal
                {
                    float baseBar = BoxSdf(x, y + 0.44f, 0.68f, 0.18f);
                    float p1 = TriangleSdf(x + 0.46f, y + 0.04f, 0.42f);
                    float p2 = TriangleSdf(x, y - 0.06f, 0.50f);
                    float p3 = TriangleSdf(x - 0.46f, y + 0.04f, 0.42f);
                    return MathF.Min(baseBar, MathF.Min(p1, MathF.Min(p2, p3)));
                }
                case 7: // Mushroom Cap
                {
                    float cap = MathF.Max(CircleSdf(x, y - 0.05f, 0.68f), -y - 0.02f);
                    float stem = BoxSdf(x, y + 0.36f, 0.28f, 0.34f) - 0.06f;
                    float spot1 = CircleSdf(x + 0.26f, y - 0.34f, 0.12f);
                    float spot2 = CircleSdf(x - 0.22f, y - 0.26f, 0.10f);
                    return MathF.Min(MathF.Max(cap, -MathF.Min(spot1, spot2)), stem);
                }
                case 8: // Flame / Pyro
                {
                    float outer = CircleSdf(x, y + 0.16f, 0.56f);
                    float tip = TriangleSdf(x, y - 0.28f, 0.56f);
                    float flame = MathF.Min(outer, tip);
                    float inner = CircleSdf(x, y + 0.26f, 0.23f);
                    return MathF.Max(flame, -inner);
                }
                case 11: // Crescent Moon / Night
                {
                    float full = CircleSdf(x + 0.08f, y, 0.68f);
                    float cut = CircleSdf(x - 0.28f, y - 0.14f, 0.56f);
                    return MathF.Max(full, -cut);
                }
                case 13: // Sword / Striker
                {
                    float rx = (x + y) * 0.7071f;
                    float ry = (y - x) * 0.7071f;
                    float blade = DiamondSdf(rx, ry - 0.18f, 0.16f, 0.74f);
                    float guard = BoxSdf(rx, ry + 0.34f, 0.38f, 0.09f);
                    float grip = BoxSdf(rx, ry + 0.58f, 0.09f, 0.22f);
                    return MathF.Min(blade, MathF.Min(guard, grip));
                }
                default: // 16: Prism Diamond / Star
                {
                    float outer = DiamondSdf(x, y, 0.78f, 0.78f);
                    float inner = DiamondSdf(x, y, 0.34f, 0.34f);
                    return MathF.Min(MathF.Max(outer, -DiamondSdf(x, y, 0.52f, 0.52f)), inner);
                }
            }
        }

        // =========================================================================
        // Primitive 2D SDF math helpers
        // =========================================================================
        private static float CircleSdf(float x, float y, float r) => MathF.Sqrt(x * x + y * y) - r;

        private static float BoxSdf(float x, float y, float bx, float by)
        {
            float dx = MathF.Abs(x) - bx;
            float dy = MathF.Abs(y) - by;
            float outD = MathF.Sqrt(MathF.Max(dx, 0f) * MathF.Max(dx, 0f) + MathF.Max(dy, 0f) * MathF.Max(dy, 0f));
            float inD = MathF.Min(MathF.Max(dx, dy), 0f);
            return outD + inD;
        }

        private static float RoundedBoxSdf(float x, float y, float bx, float by, float r)
            => BoxSdf(x, y, bx - r, by - r) - r;

        private static float DiamondSdf(float x, float y, float rx, float ry)
            => (MathF.Abs(x) / rx + MathF.Abs(y) / ry - 1f) * MathF.Min(rx, ry);

        private static float TriangleSdf(float x, float y, float r)
        {
            float ax = MathF.Abs(x);
            float d1 = (ax * 0.8660254f + y * 0.5f) - r * 0.5f;
            float d2 = -y - r * 0.5f;
            return MathF.Max(d1, d2);
        }

        private static float SegmentSdf(float px, float py, float ax, float ay, float bx, float by)
        {
            float pax = px - ax, pay = py - ay;
            float bax = bx - ax, bay = by - ay;
            float denom = bax * bax + bay * bay;
            float h = denom > 1e-6f ? Clamp01((pax * bax + pay * bay) / denom) : 0f;
            float dx = pax - bax * h;
            float dy = pay - bay * h;
            return MathF.Sqrt(dx * dx + dy * dy);
        }

        private static float Clamp01(float v) => v < 0f ? 0f : (v > 1f ? 1f : v);

        private static Color MultiLerp(float t, Color a, Color b, Color c)
            => t < 0.5f ? Color.Lerp(a, b, t * 2f) : Color.Lerp(b, c, (t - 0.5f) * 2f);

        private static Color MultiLerp5(float t, Color c0, Color c1, Color c2, Color c3, Color c4)
        {
            float s = t * 4f;
            if (s < 1f) return Color.Lerp(c0, c1, s);
            if (s < 2f) return Color.Lerp(c1, c2, s - 1f);
            if (s < 3f) return Color.Lerp(c2, c3, s - 2f);
            return Color.Lerp(c3, c4, s - 3f);
        }
    }
}
