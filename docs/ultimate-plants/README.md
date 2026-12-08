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
| `09` | [09-ultimate-hypno.md](09-ultimate-hypno.md) | `UltimateHypno` | Charmatron | `18` (Weak) / `19` (Strong) |
| `17` | [17-ultimate-big-chomper.md](17-ultimate-big-chomper.md) | `UltimateBigChomper` | Titan Angler Maw | `34` (Weak) / `35` (Strong) |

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
