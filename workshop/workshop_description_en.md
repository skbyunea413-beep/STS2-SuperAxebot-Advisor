[h1]AXEBOT AI[/h1]

Adds full real-time AI recommendations and hands-free Auto-Play ([b]F10[/b]) for [url=https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626]Super Axebot[/url] through [url=https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339]SpireAdvisor[/url].

Supports STS2 [b]v0.114.0[/b] and Public Beta [b]v0.115.0+[/b] (with SpireAdvisor v1.8.0 / v1.9.0+).

[h1]Included AI Model (v0.3.0 — 19M Upgrade!)[/h1]
[list]
[*][b]SUPERAXEBOT-19m-v24119-ema.pt[/b] — Upgraded from 4M to a [b]19M-parameter SpireNet Transformer[/b] trained on [b]793M samples[/b] specifically for [b]Super Axebot v0.1.45[/b] (including all balance updates, Barrier damage absorption, Primordial Furnace full 22-part synergy, Combine Protocol rework, and Crusher Arm cap).
[*][b]Benchmark Performance (v0.1.45)[/b]: [b]~89.4%[/b] win rate at Ascension 0, [b]56.5%[/b] greedy win rate at Ascension 10 (113/200 wins, 44.6 mean floor — [b]+20.5%p[/b] over v0.2.0's 4M model!).
[*][b]Zero Manual Setup & Clean Auto-Upgrade[/b] — Just subscribe and launch the game! Automatically syncs the new 19M weights, removes the legacy v0.2.0 4M weights, and loads the merged vocabulary & in-memory bridge without touching SpireAdvisor's files.
[*][b]Vanilla-Safe[/b] — All 6 vanilla STS2 characters continue working normally with automatic model hot-swapping.
[/list]

[h1]What's New in v0.3.0[/h1]
[list]
[*]Upgraded bundled model from 4M (v34697) to [b]19M (v24119, 793M samples)[/b] fully trained on Super Axebot [b]v0.1.45[/b].
[*]A10 200-game Greedy EMA benchmark surged from 36.0% (38.3F) to [b]56.5% (44.6F)[/b].
[*]Added automatic cleanup of superseded [b]SUPERAXEBOT-4m-ema.pt[/b] files on startup so existing subscribers upgrade cleanly.
[*]Published updated 4-category AI A10 Tier Lists (Cards / Arm Parts / Relics / Boss Discs) on GitHub.
[/list]

[h1]Super Axebot Bridge Features[/h1]
[list]
[*][b]Campfire Arm Modification[/b] — Automatically picks and docks monster arm parts hands-free when Auto-Play (F10) is enabled; keeps the full custom Workshop UI during manual play and refreshes AI recommendations right after you close it.
[*][b]Part Draw & Weapon Get Handling[/b] — Smoothly handles 3-card Part Draw rewards and waits cleanly for Boss Disc "WEAPON GET!" animations during Auto-Play.
[/list]

[h1]Required Mods[/h1]
[list]
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339]SpireAdvisor — AI 决策顾问 & 自动打牌 (AI Advisor & Auto-Play)[/url]
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626]Super Axebot[/url] (v0.1.45+ recommended, with BaseLib)
[/list]

[h1]AI Tier Lists & Source[/h1]
[list]
[*]Full 4-category A10 AI Tier Lists & source: https://github.com/skbyunea413-beep/STS2-SuperAxebot-Advisor
[*]Built on [b]SpireNet / SpireAdvisor[/b] by YuuLuo.
[/list]
