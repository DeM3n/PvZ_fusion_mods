# Ultimate Plant Entity Anatomy & Decompiled Class Signatures

This directory contains per-plant low-level reverse-engineering references for the **28 Ultimate Plants** in Plants vs. Zombies Fusion. Each file is prefixed with its `TravelUnlocks` plant index (`00` to `27`) for direct 1-to-1 alignment with the index mapping table in [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md#32-index-mapping-table-for-all-28-ultimate-plants).

---

## Documented Plants

| Index | File | Code Identifier | In-Game Name | Modifiers (`UltiBuff`) |
| :---: | :--- | :--- | :--- | :---: |
| `00` | [00-ultimate-chomper.md](00-ultimate-chomper.md) | `UltimateChomper` | Cherrizilla | `0` (Weak) / `1` (Strong) |
| `09` | [09-ultimate-hypno.md](09-ultimate-hypno.md) | `UltimateHypno` | Charmatron | `18` (Weak) / `19` (Strong) |
| `17` | [17-ultimate-big-chomper.md](17-ultimate-big-chomper.md) | `UltimateBigChomper` | Titan Angler Maw | `34` (Weak) / `35` (Strong) |

---

## File Structure Convention

When documenting an additional Ultimate plant, create `<NN>-<plant-name>.md` (where `<NN>` is the zero-padded `TravelUnlocks` index from `00` to `27`) containing:
1. **Metadata header:** Plant index, Weak/Strong `UltiBuff` IDs, inheritance chain, and sub-species variants.
2. **Decompiled Class Signature:** Exact properties and methods from `Assembly-CSharp.dll`.
3. **Core Mechanics Breakdown & Modding Snippets:** Key state flags, hooks, and runtime checks.

---

Back: [03. Ultimate Plant Series & Modifier System](../03-ultimate-plants-and-modifiers.md) | Index: [Return to README.md](../../README.md)
