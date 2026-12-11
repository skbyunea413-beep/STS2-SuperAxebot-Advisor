# AXEBOT AI (`SuperAxebotAdvisor`)

**Real-time RL AI advisor & hands-free Auto-Play add-on for [Super Axebot](https://github.com/skbyunea413-beep/STS2-SuperAxebot) powered by [SpireAdvisor](https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339) / [SpireNet](https://github.com/YuuLuo/spirenet).**

- **Steam Workshop**: https://steamcommunity.com/sharedfiles/filedetails/?id=3854232465

## Features
- **Bundled Trained RL Model (`v34697`, 4M EMA)**: Trained on **1.14B samples (~1.14M games)** specifically for Super Axebot (`v0.1.30+` / `v0.1.31`), achieving **~81% A0** and **~36–50% A10** win rates.
- **Zero-Config Steam Workshop Support**: Automatically syncs the bundled `.pt` weights, merged Axebot + vanilla vocab (`v0.114.0` / `v0.115.0+`), and an in-memory `SpireAdvisor` inference shim (`server/axebot_patch.py`) — **never modifies SpireAdvisor's Workshop files** and survives SpireAdvisor updates cleanly.
- **All 6 Vanilla Characters Keep Working**: Automatically hot-swaps between `SUPERAXEBOT-4m-ema.pt` and your vanilla SpireNet models.
- **Full Super Axebot Campfire & Cutscene Bridge**:
  - Hands-free Campfire **Modify** arm docking during AutoPlay (`F10`), while preserving the full visual Godot Workshop during manual play.
  - Skips the blocking 3-card Part Draw overlay during AutoPlay.
  - Pauses AutoPlay cleanly during Boss Disc **Weapon Get!** animations.

## Required Mods
1. **[SpireAdvisor — AI 决策顾问 & 自动打牌 (AI Advisor & Auto-Play)](https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339)** (`v1.8.0+`, `v1.9.0` recommended for STS2 `v0.115.0+`)
2. **[Super Axebot](https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626)** (`v0.1.30+`)
3. **[BaseLib](https://steamcommunity.com/sharedfiles/filedetails/?id=3737335127)** (`v3.2.0+`)

## Manual Installation (GitHub Release)
1. Download `AXEBOT-AI-v0.2.0.zip` from [Releases](https://github.com/skbyunea413-beep/STS2-SuperAxebot-Advisor/releases).
2. Extract the `SuperAxebotAdvisor/` folder into `<Slay the Spire 2>/mods/`.
3. Launch STS2 with **BaseLib**, **Super Axebot**, **SpireAdvisor**, and **AXEBOT AI** enabled.

## Credits
- Powered by **[SpireNet / SpireAdvisor](https://github.com/YuuLuo/spirenet)** by YuuLuo.
- Character mod & RL training by **nagis**.
