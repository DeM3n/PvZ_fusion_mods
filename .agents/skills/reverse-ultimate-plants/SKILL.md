---
name: reverse-ultimate-plants
description: >-
  Automated batch loop to reverse-engineer and document PvZ Fusion Ultimate Plants
  (indices 00-27) from lib/Game/Assembly-CSharp.dll into docs/ultimate-plants/
  and update docs/03-ultimate-plants-and-modifiers.md + docs/ultimate-plants/README.md.
  Use when the user asks to auto-reverse, batch-document, or loop through remaining
  Ultimate plants.
---

# Automated Reverse-Engineering Loop for Ultimate Plants

This skill automates the repetitive per-plant reverse-engineering pipeline so the user never has to prompt one plant at a time.

## Prerequisites
- `lib/Game/Assembly-CSharp.dll` exists in the workspace.
- `tools/dump-plants.ps1` and `tools/DumpUltimatePlants.cs` exist in `tools/`.
- Reference template: `docs/ultimate-plants/01-ultimate-gatling.md`.

## Automated Loop Procedure

### Step 1: Identify Undocumented Plants
1. List existing files in `docs/ultimate-plants/` (`00-*.md` through `27-*.md`).
2. Compare against the 28-plant `TravelUnlocks` table in `docs/03-ultimate-plants-and-modifiers.md` (Section 3.2).
3. Build the queue of missing indices (or restrict to the subset/count requested by the user, e.g., next 5 plants or all remaining).

### Step 2: Pre-Extract Exact DLL Signatures
Run the offline metadata dumper for the queued plants:
```powershell
powershell -ExecutionPolicy Bypass -File tools/dump-plants.ps1 --index <N>
```
(Or run `--all --out docs/ultimate-plants` once to generate skeleton files for all missing plants — it automatically skips existing files.)

### Step 3: Batch Fan-Out with Parallel Subagents (4–5 plants per batch)
Process the queue in batches of **4–5 plants** at a time. For each plant in the current batch, call `invoke_subagent` (`TypeName: "self"`) in parallel with:
- **Role:** `Plant Reverser (<ClassName>)`
- **Prompt instructions:**
  1. Provide the exact `Plant Index`, `ClassName`, `Weak UltiBuff (index*2)`, `Strong UltiBuff (index*2+1)`, and the dumped C# class signature from `tools/dump-plants.ps1`.
  2. Instruct the subagent to use `search_web` (both English and Chinese PvZ Fusion wiki queries if helpful) to verify:
     - Localized in-game English name (and Chinese name if helpful).
     - Exact fusion recipe / evolution line base.
     - Weak (`index*2`) and Strong (`index*2+1`) Odyssey/Travel modifier effects.
     - Any sub-species variants and what their methods/properties do.
  3. Instruct the subagent to write `docs/ultimate-plants/<NN>-<slug>.md` matching the exact structure and quality of `docs/ultimate-plants/01-ultimate-gatling.md` (Metadata header, annotated C# signature block, Core Mechanics Breakdown, footer links).
  4. **Important:** Tell the subagent NOT to edit `docs/03-ultimate-plants-and-modifiers.md` or `docs/ultimate-plants/README.md` (to prevent parallel edit conflicts). Instead, return a structured summary containing:
     - `index`, `class_name`, `file_name`, `in_game_name`, `evolution_base`, `weak_mod_summary`, `strong_mod_summary`, `sub_species_notes`.

End the turn and wait reactively for all subagents in the batch to report back.

### Step 4: Aggregate & Update Shared Index Files
After the batch completes:
1. Update `docs/ultimate-plants/README.md` with the newly created files (sorted by index `00`–`27`).
2. Update `docs/03-ultimate-plants-and-modifiers.md`:
   - Fill in the catalog row(s) in Section 2 (replace `[TBD]` with verified in-game name, evolution line base, and Dual Modifiers summary).
   - Link the new `.md` file in Section 3.2 (Index Mapping Table) and Section 4 (Entity Anatomy list).

### Step 5: Loop Until Done
- If more plants remain in the queue, proceed immediately to the next batch (Step 3 → Step 4) without asking the user to prompt again.
- Once all queued plants are complete, present a concise summary table of everything documented.
