[h1]AXEBOT AI（超级巨斧机器人专属 AI 扩展）[/h1]

通过 [url=https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339]SpireAdvisor[/url] 为 [url=https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626]超级巨斧机器人 (Super Axebot)[/url] 提供实时 AI 决策建议与全自动打牌（[b]F10[/b]）功能。

支持 STS2 [b]v0.114.0[/b] 与公测版 [b]v0.115.0+[/b]（搭配 SpireAdvisor v1.8.0 / v1.9.0+）。

[h1]内置 AI 模型（v0.3.0 — 19M 大模型全面升级！）[/h1]
[list]
[*][b]SUPERAXEBOT-19m-v24119-ema.pt[/b] — 模型规模从 4M 升级至 [b]19M 参数 SpireNet Transformer[/b]（4.75 倍规模），针对 [b]超级巨斧机器人 v0.1.45[/b]（屏障抵伤改版、太初熔炉全 22 部件联动、合体协议重做、压缩臂每回合限 1 次等全部平衡调整）经过 [b]7.93 亿样本[/b]强化学习训练。
[*][b]实战表现（v0.1.45）[/b]：进阶 0 胜率约 [b]89.4%[/b]，进阶 10（A10）200 局贪心实测胜率 [b]56.5%[/b]（113/200 胜，平均 44.6 层 — 较 v0.2.0 的 4M 模型暴涨 [b]+20.5%p[/b]！）。
[*][b]零配置自动升级[/b] — 订阅更新后直接启动游戏即可自动同步 19M 新模型，并自动清理旧版 v0.2.0 的 4M 权重文件，不修改 SpireAdvisor 原文件。
[*][b]兼容原版 6 角色[/b] — 与原版 SpireNet 模型自动热切换，互不干扰。
[/list]

[h1]v0.3.0 更新日志[/h1]
[list]
[*]内置模型由 4M（v34697）全面升级至 [b]19M（v24119，7.93 亿样本，完整适配 v0.1.45）[/b]。
[*]A10 200 局贪心实测胜率由 36.0%（38.3 层）大幅提升至 [b]56.5%（44.6 层）[/b]。
[*]新增启动时自动清理旧版 [b]SUPERAXEBOT-4m-ema.pt[/b] 权重逻辑，老订阅用户无需手动删除。
[*]GitHub 同步更新 v0.1.45 / 19M AI 四大分类梯度榜（卡牌 / 手臂部件 / 遗物 / Boss 光盘）。
[/list]

[h1]专属机制适配[/h1]
[list]
[*][b]营火手臂改造适配[/b] — 开启自动打牌（F10）时 AI 自动选择并装配怪物手臂；手动游玩时保留完整改造工坊界面，关闭后立即推荐回血/锻造。
[*][b]部件抽取与 Boss 光盘演出适配[/b] — 自动处理部件三选一界面，并在 Boss 光盘“获得武器！”演出期间自动等待，防止卡住。
[/list]

[h1]前置必需 Mod[/h1]
[list]
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339]SpireAdvisor — AI 决策顾问 & 自动打牌 (AI Advisor & Auto-Play)[/url]
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626]超级巨斧机器人 (Super Axebot)[/url]（推荐 v0.1.45+，及其前置 BaseLib）
[/list]

[h1]梯度榜与开源[/h1]
[list]
[*]最新 A10 AI 梯度榜与源码：https://github.com/skbyunea413-beep/STS2-SuperAxebot-Advisor
[*]基于 YuuLuo 的 [b]SpireNet / SpireAdvisor[/b] 构建。
[/list]
