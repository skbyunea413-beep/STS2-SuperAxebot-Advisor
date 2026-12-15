# AXEBOT AI (`SuperAxebotAdvisor`)

<p align="center">
  <img src="workshop/image.png" alt="AXEBOT AI" width="260"/>
</p>

**Real-time RL AI advisor & hands-free Auto-Play add-on for [Super Axebot](https://github.com/skbyunea413-beep/STS2-SuperAxebot) powered by [SpireAdvisor](https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339) / [SpireNet](https://github.com/YuuLuo/spirenet).**

- **Steam Workshop**: https://steamcommunity.com/sharedfiles/filedetails/?id=3854232465

## AI Tier Lists (A10 · 200 Games · Model `19M v24119` · Super Axebot `v0.1.45`)

Empirical tier lists measured from **200 full Ascension 10 greedy EMA runs** (**`56.5%`** win rate — `113/200`, **`44.6`** mean floor) using the bundled **`19M v24119`** model (**793M training samples**), jumping **`+20.5%p`** over `v0.2.0`'s 4M model (`36.0%`, `38.3` floor) on the exact same 200 A10 seeds even after all `v0.1.32–v0.1.45` balance nerfs.

### 01. Collectible Cards (85)
![Super Axebot Cards Tier List](docs/tierlist/tierlist_01_cards.png)

### 02. Arm Parts (22)
![Super Axebot Arm Parts Tier List](docs/tierlist/tierlist_02_arm_parts.png)

### 03. Relics (11)
![Super Axebot Relics Tier List](docs/tierlist/tierlist_03_relics.png)

### 04. Boss Discs (9)
![Super Axebot Boss Discs Tier List](docs/tierlist/tierlist_04_boss_discs.png)

## Changelog

### `v0.3.0` (2026-12-15)
- **Major Model Upgrade (`4M v34697` → `19M v24119`)**: Upgraded the bundled neural network to the **19M-parameter SpireNet EMA model** (`SUPERAXEBOT-19m-v24119-ema.pt`, FP16, `37.2 MB`, `793M` training samples) fully trained on **Super Axebot `v0.1.45`** (Barrier damage absorption, Primordial Furnace full 22-part synergy, Combine Protocol rework, Crusher Arm once-per-turn cap, and all `v0.1.32–v0.1.45` balance tuning).
- **Massive A10 Performance Leap**: **A10 Greedy EMA `56.5%`** (`113/200`, `44.6` mean floor — **`+20.5%p`** over `v0.2.0`), **A0 `~89.4%`** (`94.7%` rolling).
- **Automatic Stale-Model Cleanup**: `SyncBundledModels()` now automatically removes the superseded `SUPERAXEBOT-4m-ema.pt` on startup when upgrading from `v0.2.0` so subscribers immediately run the new `19M` model with zero manual steps.
- **Updated A10 AI Tier Lists**: Refreshed all 4 category tier list infographics (`Cards`, `Arm Parts`, `Relics`, `Boss Discs`) for `v0.1.45` / `19M v24119`.

### `v0.2.0` (2026-12-11)
- Initial Steam Workshop & GitHub release with bundled `4M v34697` model (`1.14B` samples, `v0.1.31`), zero-config `SpireAdvisor v1.8/v1.9+` in-memory shim, and Campfire Modify / Part Draw / Weapon Get AutoPlay bridge.

## Features
- **Bundled Trained 19M RL Model (`SUPERAXEBOT-19m-v24119-ema.pt`)**: Trained on **793M samples** specifically for **Super Axebot `v0.1.45`**, achieving **`~89.4%` A0** and **`56.5%` A10 greedy** win rates.
- **Zero-Config Steam Workshop Support**: Automatically syncs the bundled `.pt` weights (and cleans up older bundled `4M` weights on upgrade), merged Axebot + vanilla vocab (`v0.114.0` / `v0.115.0+`), and an in-memory `SpireAdvisor` inference shim (`server/axebot_patch.py`) — **never modifies SpireAdvisor's Workshop files** and survives SpireAdvisor updates cleanly.
- **All 6 Vanilla Characters Keep Working**: Automatically hot-swaps between `SUPERAXEBOT-19m-v24119-ema.pt` and your vanilla SpireNet models.
- **Full Super Axebot Campfire & Cutscene Bridge**:
  - Hands-free Campfire **Modify** arm docking during AutoPlay (`F10`), while preserving the full visual Godot Workshop during manual play.
  - Skips the blocking 3-card Part Draw overlay during AutoPlay.
  - Pauses AutoPlay cleanly during Boss Disc **Weapon Get!** animations.

## Required Mods
1. **[SpireAdvisor — AI 决策顾问 & 自动打牌 (AI Advisor & Auto-Play)](https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339)** (`v1.8.0+`, `v1.9.0` recommended for STS2 `v0.115.0+`)
2. **[Super Axebot](https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626)** (`v0.1.45+`)
3. **[BaseLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3737335127)** (`v3.2.0+`)

## Manual Installation (GitHub Release)
1. Download `AXEBOT-AI-v0.3.0.zip` from [Releases](https://github.com/skbyunea413-beep/STS2-SuperAxebot-Advisor/releases).
2. Extract the `SuperAxebotAdvisor/` folder into `<Slay the Spire 2>/mods/`.
3. Launch STS2 with **BaseLib**, **Super Axebot**, **SpireAdvisor**, and **AXEBOT AI** enabled.

## Credits
- Powered by **[SpireNet / SpireAdvisor](https://github.com/YuuLuo/spirenet)** by YuuLuo.
- Character mod & RL training by **nagis**.
