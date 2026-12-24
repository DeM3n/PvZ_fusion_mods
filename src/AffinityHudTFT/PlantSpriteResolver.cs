#nullable enable
using System;
using System.Collections.Generic;
using Il2Cpp;
using UnityEngine;

namespace AffinityHudTFT
{
    internal static class PlantSpriteResolver
    {
        private static readonly Dictionary<int, Sprite?> _cache = new();

        internal static void ClearCache() => _cache.Clear();

        internal static Sprite? GetPlantSprite(PlantType plantType)
        {
            int key = (int)plantType;
            if (_cache.TryGetValue(key, out var cached))
            {
                if (cached != null) return cached;
                // Re-attempt if spritePrefab wasn't loaded earlier
            }

            Sprite? resolved = TryFromSpritePrefab(key)
                            ?? TryFromPreviewDict(plantType)
                            ?? TryFromPrefabDict(plantType);

            if (resolved != null)
                _cache[key] = resolved;

            return resolved;
        }

        private static Sprite? TryFromSpritePrefab(int idx)
        {
            try
            {
                var sprites = GameAPP.spritePrefab;
                if (sprites != null && idx >= 0 && idx < sprites.Length)
                {
                    var s = sprites[idx];
                    if (s != null) return s;
                }
            }
            catch { }
            return null;
        }

        private static Sprite? TryFromPreviewDict(PlantType plantType)
        {
            try
            {
                var rm = GameAPP.resourcesManager;
                if (rm != null && rm.plantPreviews != null && rm.plantPreviews.ContainsKey(plantType))
                {
                    var prefab = rm.plantPreviews[plantType];
                    if (prefab != null)
                        return ExtractBestSpriteFromPrefab(prefab);
                }
            }
            catch { }
            return null;
        }

        private static Sprite? TryFromPrefabDict(PlantType plantType)
        {
            try
            {
                var rm = GameAPP.resourcesManager;
                if (rm != null && rm.plantPrefabs != null && rm.plantPrefabs.ContainsKey(plantType))
                {
                    var prefab = rm.plantPrefabs[plantType];
                    if (prefab != null)
                        return ExtractBestSpriteFromPrefab(prefab);
                }
            }
            catch { }
            return null;
        }

        private static Sprite? ExtractBestSpriteFromPrefab(GameObject prefab)
        {
            try
            {
                var renderers = prefab.GetComponentsInChildren<SpriteRenderer>(true);
                if (renderers == null || renderers.Length == 0) return null;

                Sprite? best = null;
                float bestScore = -1f;

                foreach (var sr in renderers)
                {
                    if (sr == null || sr.sprite == null) continue;
                    string objName = sr.gameObject != null ? (sr.gameObject.name ?? "") : "";
                    if (objName.IndexOf("shadow", StringComparison.OrdinalIgnoreCase) >= 0) continue;

                    var rect = sr.sprite.rect;
                    float area = rect.width * rect.height;
                    // Prefer central body/head sprites with decent size
                    float bonus = 1f;
                    if (objName.IndexOf("body", StringComparison.OrdinalIgnoreCase) >= 0 ||
                        objName.IndexOf("head", StringComparison.OrdinalIgnoreCase) >= 0)
                        bonus = 1.5f;

                    float score = area * bonus;
                    if (score > bestScore)
                    {
                        bestScore = score;
                        best = sr.sprite;
                    }
                }

                return best;
            }
            catch
            {
                return null;
            }
        }
    }
}
