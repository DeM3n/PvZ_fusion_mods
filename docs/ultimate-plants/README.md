# Ultimate Plant Entity Anatomy & Decompiled Class Signatures

This directory contains per-plant low-level reverse-engineering references for the **28 Ultimate Plants** in Plants vs. Zombies Fusion. Each file is prefixed with its `TravelUnlocks` plant index (`00` to `27`) for direct 1-to-1 alignment with the index mapping table in [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md#32-index-mapping-table-for-all-28-ultimate-plants).

---

## Documented Plants

| Index | File | Code Identifier | In-Game Name | Modifiers (`UltiBuff`) |
| :---: | :--- | :--- | :--- | :---: |
| `00` | [00-ultimate-chomper.md](00-ultimate-chomper.md) | `UltimateChomper` | Cherrizilla | `0` (Weak) / `1` (Strong) |
| `01` | [01-ultimate-gatling.md](01-ultimate-gatling.md) | `UltimateGatling` | Gatling Cherrybomber | `2` (Weak) / `3` (Strong) |
| `02` | [02-ultimate-fume.md](02-ultimate-fume.md) | `UltimateFume` | Doominator-shroom | `4` (Weak) / `5` (Strong) |
| `03` | [03-ultimate-torch.md](03-ultimate-torch.md) | `UltimateTorch` | Inferno-squorch | `6` (Weak) / `7` (Strong) |
| `04` | [04-ultimate-star.md](04-ultimate-star.md) | `UltimateStar` | Astrofruit | `8` (Weak) / `9` (Strong) |
| `05` | [05-ultimate-gloom.md](05-ultimate-gloom.md) | `UltimateGloom` | Oblivion-shroom | `10` (Weak) / `11` (Strong) |
| `06` | [06-ultimate-melon.md](06-ultimate-melon.md) | `UltimateMelon` | Wither-pult | `12` (Weak) / `13` (Strong) |
| `07` | [07-ultimate-cannon.md](07-ultimate-cannon.md) | `UltimateCannon` | Cob-livion Cannon | `14` (Weak) / `15` (Strong) |
| `08` | [08-ultimate-tall-nut.md](08-ultimate-tall-nut.md) | `UltimateTallNut` | Obsidian Tall-nut | `16` (Weak) / `17` (Strong) |
| `09` | [09-ultimate-hypno.md](09-ultimate-hypno.md) | `UltimateHypno` | Charmatron | `18` (Weak) / `19` (Strong) |
| `10` | [10-ultimate-big-gatling.md](10-ultimate-big-gatling.md) | `UltimateBigGatling` | Apeacalypse Minigun | `20` (Weak) / `21` (Strong) |
| `11` | [11-ultimate-cabbage.md](11-ultimate-cabbage.md) | `UltimateCabbage` (`SolarCabbage`) | Helios Cabbage | `22` (Weak) / `23` (Strong) |
| `12` | [12-ultimate-pumpkin.md](12-ultimate-pumpkin.md) | `UltimatePumpkin` | Laser Pumpkin | `24` (Weak) / `25` (Strong) |
| `13` | [13-ultimate-spring.md](13-ultimate-spring.md) | `UltimateSpring` | Napalm-shroom | `26` (Weak) / `27` (Strong) |
| `14` | [14-ultimate-kelp.md](14-ultimate-kelp.md) | `UltimateKelp` | Krakerbillion *(Kelptain Goldbeard)* | `28` (Weak) / `29` (Strong) |
| `15` | [15-ultimate-corn.md](15-ultimate-corn.md) | `UltimateCorn` | Paradox Kernel-pult | `30` (Weak) / `31` (Strong) |
| `16` | [16-ultimate-spruce.md](16-ultimate-spruce.md) | `UltimateSpruce` | Boreal Lifereaver | `32` (Weak) / `33` (Strong) |
| `17` | [17-ultimate-big-chomper.md](17-ultimate-big-chomper.md) | `UltimateBigChomper` | Titan Angler Maw | `34` (Weak) / `35` (Strong) |
| `18` | [18-ultimate-explode-cannon.md](18-ultimate-explode-cannon.md) | `UltimateExplodeCannon` | Vulcannon | `36` (Weak) / `37` (Strong) |
| `19` | [19-ultimate-sunflower.md](19-ultimate-sunflower.md) | `UltimateSunflower` | Princess Solarnova | `38` (Weak) / `39` (Strong) |
| `20` | [20-ultimate-winter-melon.md](20-ultimate-winter-melon.md) | `UltimateWinterMelon` | Maelonstrom | `40` (Weak) / `41` (Strong) |
| `21` | [21-ultimate-cattail.md](21-ultimate-cattail.md) | `UltimateCattail` | Prometheus Liontail | `42` (Weak) / `43` (Strong) |
| `22` | [22-ultimate-sea-shroom.md](22-ultimate-sea-shroom.md) | `UltimateSeaShroom` | Scylla Leviathan | `44` (Weak) / `45` (Strong) |
| `23` | [23-ultimate-jalapeno.md](23-ultimate-jalapeno.md) | `UltimateJalapeno` | Cryolina Reaper | `46` (Weak) / `47` (Strong) |
| `24` | [24-ultimate-lantern-split.md](24-ultimate-lantern-split.md) | `UltimateLanternSplit` | Photon Splitter | `48` (Weak) / `49` (Strong) |
| `25` | [25-ultimate-helmet-gatling.md](25-ultimate-helmet-gatling.md) | `UltimateHelmetGatling` | Ultimate Black Football Gatling | `50` (Weak) / `51` (Strong) |
| `26` | [26-ultimate-huge-nut.md](26-ultimate-huge-nut.md) | `UltimateHugeNut` | Basalt-nut *(Obsidian Jugger-nut)* | `52` (Weak) / `53` (Strong) |
| `27` | [27-ultimate-furnace.md](27-ultimate-furnace.md) | `UltimateFurnace` | Ultimate Firnace | `54` (Weak) / `55` (Strong) |

---

## File Structure Convention

When documenting an additional Ultimate plant, create `<NN>-<plant-name>.md` (where `<NN>` is the zero-padded `TravelUnlocks` index from `00` to `27`) containing:
1. **Metadata header:** Plant index, Weak/Strong `UltiBuff` IDs, inheritance chain, and sub-species variants.
2. **Decompiled Class Signature:** Exact properties and methods from `Assembly-CSharp.dll`.
3. **Core Mechanics Breakdown & Modding Snippets:** Key state flags, hooks, and runtime checks.

### Automated Signature Extraction (`tools/dump-plants.ps1`)

You can auto-generate the metadata header and exact C# class signatures directly from `lib/Game/Assembly-CSharp.dll`:

```powershell
# Print signature for a single plant by index (0..27)
powershell -ExecutionPolicy Bypass -File tools/dump-plants.ps1 --index 1

# Generate skeleton Markdown files for all remaining undocumented Ultimate plants
powershell -ExecutionPolicy Bypass -File tools/dump-plants.ps1 --all --out docs/ultimate-plants
```

---

Back: [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md) | Index: [Return to README.md](../../README.md)
