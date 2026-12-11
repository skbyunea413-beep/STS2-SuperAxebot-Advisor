[h1]AXEBOT AI（超级巨斧机器人专属 AI 扩展）[/h1]

通过 [url=https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339]SpireAdvisor[/url] 为 [url=https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626]超级巨斧机器人 (Super Axebot)[/url] 提供实时 AI 决策建议与全自动打牌（[b]F10[/b]）功能。

支持 STS2 [b]v0.114.0[/b] 与公测版 [b]v0.115.0+[/b]（搭配 SpireAdvisor v1.8.0 / v1.9.0+）。

[h1]内置 AI 模型[/h1]
[list]
[*][b]SUPERAXEBOT-4m-ema.pt (v34697)[/b] — 基于 SpireNet 架构、经过 [b]11.4 亿样本（约 114 万局）[/b]强化学习训练的超级巨斧机器人专属模型，开箱即用。
[*][b]实战表现（v0.1.31）[/b]：进阶 0 胜率约 [b]81%[/b]，进阶 10（A10）贪心策略胜率约 [b]36%–50%[/b]。
[*][b]零配置订阅即玩[/b] — 自动同步权重、合并词表与内存级推理桥接，不修改 SpireAdvisor 原文件，兼容后续更新。
[*][b]兼容原版 6 角色[/b] — 与原版 SpireNet 模型自动热切换，互不干扰。
[/list]

[h1]专属机制适配[/h1]
[list]
[*][b]营火手臂改造适配[/b] — 开启自动打牌（F10）时 AI 自动选择并装配怪物手臂；手动游玩时保留完整改造工坊界面，关闭后立即推荐回血/锻造。
[*][b]部件抽取与 Boss 光盘演出适配[/b] — 自动处理部件三选一界面，并在 Boss 光盘“获得武器！”演出期间自动等待，防止卡住。
[/list]

[h1]前置必需 Mod[/h1]
[list]
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339]SpireAdvisor — AI 决策顾问 & 自动打牌 (AI Advisor & Auto-Play)[/url]
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626]超级巨斧机器人 (Super Axebot)[/url]（及其前置 BaseLib）
[/list]

[h1]致谢与开源[/h1]
[list]
[*]基于 YuuLuo 的 [b]SpireNet / SpireAdvisor[/b] 构建。
[*]GitHub: https://github.com/skbyunea413-beep/STS2-SuperAxebot-Advisor
[/list]
