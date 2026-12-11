[h1]AXEBOT AI[/h1]

Adds full real-time AI recommendations and hands-free Auto-Play ([b]F10[/b]) for [url=https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626]Super Axebot[/url] through [url=https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339]SpireAdvisor[/url].

Supports STS2 [b]v0.114.0[/b] and Public Beta [b]v0.115.0+[/b] (with SpireAdvisor v1.8.0 / v1.9.0+).

[h1]Included AI Model[/h1]
[list]
[*][b]SUPERAXEBOT-4m-ema.pt (v34697)[/b] — Reinforcement Learning neural network trained on [b]1.14 billion samples[/b] (~1.14M full runs) on the SpireNet architecture.
[*][b]Benchmark Performance (v0.1.31)[/b]: ~81% win rate at Ascension 0, ~36%–50% greedy win rate at Ascension 10.
[*][b]Zero Manual Setup[/b] — Just subscribe and launch the game! The add-on automatically registers the bundled weights, merged vocabulary, and an in-memory SpireAdvisor inference bridge without modifying SpireAdvisor's files.
[*][b]Vanilla-Safe[/b] — All 6 vanilla STS2 characters continue working normally with automatic model hot-swapping.
[/list]

[h1]Super Axebot Bridge Features[/h1]
[list]
[*][b]Campfire Arm Modification[/b] — Automatically picks and docks monster arm parts hands-free when Auto-Play (F10) is enabled; keeps the full custom Workshop UI during manual play and refreshes AI recommendations right after you close it.
[*][b]Part Draw & Weapon Get Handling[/b] — Smoothly handles 3-card Part Draw rewards and waits cleanly for Boss Disc "WEAPON GET!" animations during Auto-Play.
[/list]

[h1]Required Mods[/h1]
[list]
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339]SpireAdvisor — AI 决策顾问 & 自动打牌 (AI Advisor & Auto-Play)[/url]
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626]Super Axebot[/url] (and its dependency BaseLib)
[/list]

[h1]Source & Credits[/h1]
[list]
[*]Built on [b]SpireNet / SpireAdvisor[/b] by YuuLuo.
[*]GitHub: https://github.com/skbyunea413-beep/STS2-SuperAxebot-Advisor
[/list]
