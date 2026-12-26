---
name: reverse-weak-ultimate-plants
description: >-
  Automated batch loop to reverse-engineer and document PvZ Fusion Weak-Ultimate
  (Non-Shop Odyssey) Plants (AdvBuff Pair indices 00-25, AdvBuff 0-51 + SP 7000-7004)
  from lib/Game/Assembly-CSharp.dll and tools/WeakUltiDumper/WeakUltiDump.json
  into docs/weak-ultimate-plants/ and update docs/06-weak-ultimate-plants-and-modifiers.md
  + docs/weak-ultimate-plants/README.md. Use when the user asks to auto-reverse,
  batch-document, or loop through Weak-Ultimate plants.
---

# Automated Reverse-Engineering Loop for Weak-Ultimate Plants

This skill automates the per-plant reverse-engineering pipeline for the **26 Weak-Ultimate (Non-Shop Odyssey) plant lines** (`AdvBuff 0..51` + SP `AdvBuff 7000..7004`).

## Prerequisites
- `lib/Game/Assembly-CSharp.dll` exists in the workspace.
- `tools/dump-weak-ultimate.ps1` and `tools/DumpWeakUltimatePlants.cs` exist in `tools/`.
- Runtime dump `tools/WeakUltiDumper/WeakUltiDump.json` exists (generated via `WeakUltiDumper.dll` for exact v4.1 `AdvBuff` descriptions, `PlantData_Default` stats, and `MixData.BaseOfUltimatePlants` base seed lists).
- Reference templates:
  - `docs/weak-ultimate-plants/04-super-three-peater.md` (with SP evolution)
  - `docs/weak-ultimate-plants/07-emerald-umbrella.md` (with sub-species)
  - `docs/weak-ultimate-plants/17-ifv-pumpkin.md` (cross-line sharing)

## Automated Loop Procedure

### Step 1: Identify Undocumented Weak-Ultimate Plants
1. List existing files in `docs/weak-ultimate-plants/` (`00-*.md` through `25-*.md`).
2. Compare against the 26-line `AdvBuff 0..51` table in `docs/06-weak-ultimate-plants-and-modifiers.md` (Section 2).
3. Build the queue of missing `AdvBuff` Pair indices (`00`..`25`).

### Step 2: Pre-Extract Exact DLL Signatures + Runtime Dump Packet
For each batch of **4–5 plants**, run:
1. `powershell -ExecutionPolicy Bypass -File tools/dump-weak-ultimate.ps1 --index <N>` to extract exact C# class signatures (immediate base tier + primary class + sub-species + SP variants).
2. Extract matching `advBuffs` (`2n`, `2n+1`, and optional `7000..7004`), `plantStats`, and `baseOfUltimatePlants` from `tools/WeakUltiDumper/WeakUltiDump.json`.

### Step 3: Batch Fan-Out with Parallel Subagents (4–5 plants per batch)
For each plant in the current small batch, call `invoke_subagent` (`TypeName: "self"`) in parallel with:
- **Role:** `Weak-Ulti Reverser (<ClassName>)`
- **Prompt instructions:**
  1. Provide the exact `AdvBuff Pair Index`, `ClassName`, `PlantType` IDs, exact `AdvBuff 2n / 2n+1` (+ optional SP `7000..7004`) verbatim text from `WeakUltiDump.json`, exact `PlantData_Default` stats, `BaseOfUltimatePlants` seed lists, and the dumped C# class signature from `tools/dump-weak-ultimate.ps1`.
  2. Instruct the subagent to use `search_web` only when needed to verify fusion recipe names or non-obvious gameplay mechanics from the PvZ Fusion wiki (preferring Game v4.1 runtime dump truth whenever wiki info is outdated).
  3. Instruct the subagent to write `docs/weak-ultimate-plants/<NN>-<slug>.md` matching the exact structure and quality of `04-super-three-peater.md` / `07-emerald-umbrella.md` / `17-ifv-pumpkin.md` (Metadata header with `AdvBuff Pair Index`, annotated C# signature block, Core Mechanics Breakdown, Modding Snippets & Hook Targets, footer links).
  4. **Important:** Tell the subagent NOT to edit `docs/weak-ultimate-plants/README.md`, `docs/06-weak-ultimate-plants-and-modifiers.md`, or `docs/README.md` (to prevent parallel edit conflicts). Return a short structured confirmation summary instead.

End the turn and wait reactively for all subagents in the batch to finish.

### Step 4: Aggregate & Update Shared Index Files
After each batch completes:
1. Update `docs/weak-ultimate-plants/README.md` marking the newly completed files as **Done** with clickable links.
2. Update `docs/06-weak-ultimate-plants-and-modifiers.md` (Section 2 & Section 4) with links to the new `.md` files.

### Step 5: Loop Until All 26 Lines Are Complete
Proceed batch by batch (4–5 plants at a time) until all 26 files (`00`–`25`) are documented, then update `docs/README.md` count to `26/26`.
