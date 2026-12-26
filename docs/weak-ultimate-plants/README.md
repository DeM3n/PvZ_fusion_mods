# Weak-Ultimate Plant Entity Anatomy & Decompiled Class Signatures

This directory contains per-plant low-level reverse-engineering references for the **26 Weak-Ultimate (Non-Shop Odyssey) Plants** in Plants vs. Zombies Fusion (verified against **Game v4.1** runtime dump & `Assembly-CSharp.dll`).

Unlike the 28 shop-unlocked Strong-Ultimate plants in [docs/ultimate-plants/](../ultimate-plants/README.md) (`TravelUnlocks 0..27`, `UltiBuff 0..55`), Weak-Ultimate plants do **not** require unlocking in the Odyssey Shop before fusing, and their paired modifiers live in **`Il2Cpp.AdvBuff` (`0..51`)** plus **SP Evolution unlocks (`AdvBuff 7000..7004`)**.

Each file is prefixed with its Weak-Ultimate line index (`00` to `25`) matching the parity formula `AdvBuff = 2 × Index` and `2 × Index + 1` in [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md).

---

## Catalog Status (26 / 26 Documented)

| Index | Status | File | Primary Class (`PlantType`) | In-Game Name | Modifiers (`AdvBuff`) | SP `AdvBuff` |
| :---: | :---: | :--- | :--- | :--- | :---: | :---: |
| `00` | **Done** | [00-hypno-emperor.md](00-hypno-emperor.md) | `HypnoEmperor` (`900`) | Empress-shroom | `0` / `1` | — |
| `01` | **Done** | [01-doom-gatling.md](01-doom-gatling.md) | `DoomGatling` (`907`) | Gatling Doom | `2` / `3` | `7000` |
| `02` | **Done** | [02-super-sun-nut.md](02-super-sun-nut.md) | `SuperSunNut` (`905`) | Twin Solar-nut | `4` / `5` | `7001` |
| `03` | **Done** | [03-obsidian-spike.md](03-obsidian-spike.md) | `ObsidianSpike` (`906`) | Obsidian Spikerock | `6` / `7` | — |
| `04` | **Done** | [04-super-three-peater.md](04-super-three-peater.md) | `SuperThreePeater` (`919`) | Phoenix Threepeater | `8` / `9` | `7002` |
| `05` | **Done** | [05-snow-gatling-puff.md](05-snow-gatling-puff.md) | `SnowGatlingPuff` (`908`) | Gatling Icicle-shroom | `10` / `11` | `7003` |
| `06` | **Done** | [06-solar-pot.md](06-solar-pot.md) | `SolarPot` (`936`) | Radiant Pot | `12` / `13` | — |
| `07` | **Done** | [07-emerald-umbrella.md](07-emerald-umbrella.md) | `EmeraldUmbrella` (`916`) | Midas Umbrella | `14` / `15` | — |
| `08` | **Done** | [08-cattail-lour.md](08-cattail-lour.md) | `CattailLour` (`926`) | Aristocattail | `16` / `17` | — |
| `09` | **Done** | [09-super-hypno-doom.md](09-super-hypno-doom.md) | `SuperHypnoDoom` (`928`) | Calamity-shroom | `18` / `19` | `7004` |
| `10` | **Done** | [10-gold-three-torch.md](10-gold-three-torch.md) | `GoldThreeTorch` (`932`) | Money-Making Three-peater Torchwood | `20` / `21` | — |
| `11` | **Done** | [11-laser-umbrella.md](11-laser-umbrella.md) | `LaserUmbrella` (`937`) | Pharos Umbrella | `22` / `23` | — |
| `12` | **Done** | [12-ifv-iron-puff.md](12-ifv-iron-puff.md) | `IFVIronPuff` (`942`) | Buck-shroom Squad | `24` / `25` | — |
| `13` | **Done** | [13-ultimate-magnet.md](13-ultimate-magnet.md) | `UltimateMagnet` (`944`) | Tesla Magnet | `26` / `27` | — |
| `14` | **Done** | [14-death-chomper.md](14-death-chomper.md) | `DeathChomper` (`956`) | Grim Arbiter | `28` / `29` | — |
| `15` | **Done** | [15-nuclear-doom-cherry.md](15-nuclear-doom-cherry.md) | `NuclearDoomCherry` (`959`) | Big Bang Cherry | `30` / `31` | — |
| `16` | **Done** | [16-super-caltrop.md](16-super-caltrop.md) | `SuperCaltrop` (`970`) | Cornveyor Weed | `32` / `33` | — |
| `17` | **Done** | [17-ifv-pumpkin.md](17-ifv-pumpkin.md) | `IFVPumpkin` (`935`) | Multi-function Pumpkin *(Omni Pumpkin)* | `34` / `35` | — |
| `18` | **Done** | [18-bamboo-dragon.md](18-bamboo-dragon.md) | `BambooDragon` (`979`) | Dragonbreath Torcher | `36` / `37` | — |
| `19` | **Done** | [19-ultimate-ice-shroom.md](19-ultimate-ice-shroom.md) | `UltimateIceShroom` (`992`) | Avalanche-shroom | `38` / `39` | — |
| `20` | **Done** | [20-hypno-cattail-girl.md](20-hypno-cattail-girl.md) | `HypnoCattailGirl` (`993`) | Mesmer Cattail | `40` / `41` | — |
| `21` | **Done** | [21-super-hurricane-blover.md](21-super-hurricane-blover.md) | `SuperHurricaneBlover` (`998`) | Quetzalcoatl Blover | `42` / `43` | — |
| `22` | **Done** | [22-magic-snow-pea.md](22-magic-snow-pea.md) | `MagicSnow` (`5001` `MagicSnowPea2`) | SP Cryomancer Pea | `44` / `45` | — |
| `23` | **Done** | [23-end-pumpiner.md](23-end-pumpiner.md) | `EndPumpiner` (`5002`) | Ender Pumpkin Chest | `46` / `47` | — |
| `24` | **Done** | [24-magnet-squash-nut.md](24-magnet-squash-nut.md) | `MagnetSquashNut` (`5008`) | Gravi-nut | `48` / `49` | — |
| `25` | **Done** | [25-big-doom-nut.md](25-big-doom-nut.md) | `BigDoomNut` (`5009`) | Titan Doom-nut | `50` / `51` | — |

---

## Automated Signature Extraction (`tools/dump-weak-ultimate.ps1`)

Extract metadata headers and exact C# class signatures directly from `lib/Game/Assembly-CSharp.dll`:

```powershell
# Print signature for a single Weak-Ultimate line by index (0..25)
powershell -ExecutionPolicy Bypass -File tools/dump-weak-ultimate.ps1 --index 4

# Generate skeleton Markdown files for all remaining undocumented Weak-Ultimate plants
powershell -ExecutionPolicy Bypass -File tools/dump-weak-ultimate.ps1 --all --out docs/weak-ultimate-plants
```

---

Back: [06. Weak-Ultimate Plant Series & AdvBuff Modifiers](../06-weak-ultimate-plants-and-modifiers.md) | Index: [Documentation Home](../README.md)
