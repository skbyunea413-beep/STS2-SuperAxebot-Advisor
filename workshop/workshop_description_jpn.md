[h1]AXEBOT AI（スーパーアックスボット専用 AI アドオン）[/h1]

[url=https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339]SpireAdvisor[/url] を通じて [url=https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626]スーパーアックスボット (Super Axebot)[/url] のリアルタイム AI ガイドと完全オートプレイ（[b]F10[/b]）を有効にする専用アドオンです。

STS2 [b]v0.114.0[/b] および公開ベータ [b]v0.115.0+[/b]（SpireAdvisor v1.8.0 / v1.9.0+）に対応しています。

[h1]同梱 AI モデル（v0.3.0 — 19M 大型モデルへ刷新！）[/h1]
[list]
[*][b]SUPERAXEBOT-19m-v24119-ema.pt[/b] — 従来の 4M モデルから 4.75 倍規模の [b]19M パラメータ SpireNet Transformer[/b] へ刷新！[b]スーパーアックスボット v0.1.45[/b]（バリアダメージ吸収化、太初の溶鉱炉の全 22 パーツ適用、合体プロトコルリワーク、圧縮アームのターン 1 回制限など最新バランス完全対応）で [b]7.93 億サンプル[/b]を強化学習しました。
[*][b]実戦スコア（v0.1.45 基準）[/b]：アセンション 0 勝率 約 [b]89.4%[/b]、アセンション 10（A10）200 戦 Greedy EMA 実測勝率 [b]56.5%[/b]（113/200 勝、平均 44.6 階 — v0.2.0 の 4M モデル比 [b]+20.5%p[/b] 大幅向上！）。
[*][b]手動パッチ不要＆自動アップグレード[/b] — 更新後に起動するだけで新 19M モデルが同期され、旧 v0.2.0 の 4M モデルも自動で整理されます。SpireAdvisor 本体のファイルは一切変更しません。
[*][b]バニラ全 6 キャラと共存[/b] — 既存のバニラモデルとゲーム内で自動ホットスワップされます。
[/list]

[h1]v0.3.0 主な更新内容[/h1]
[list]
[*]同梱モデルを 4M（v34697）から [b]19M（v24119・7.93 億サンプル・v0.1.45 完全対応）[/b]へ大型アップグレード。
[*]A10 200 戦 Greedy 勝率が 36.0%（38.3 階）から [b]56.5%（44.6 階）[/b]へ大幅上昇。
[*]起動時に旧 [b]SUPERAXEBOT-4m-ema.pt[/b] を自動クリーンアップする処理を追加。
[*]GitHub にて v0.1.45 / 19M AI 版の 4 種ティア表（カード・アームパーツ・レリック・ボスディスク）を公開。
[/list]

[h1]専用ブリッジ機能[/h1]
[list]
[*][b]休憩所「改造」完全対応[/b] — オートプレイ（F10）時は AI が自動でアームパーツを選択・装着。手動プレイ時は通常の改造工房 UI をそのまま使え、閉じた直後に回復・強化の推奨へ切り替わります。
[*][b]パーツ抽選・武器獲得演出対応[/b] — オートプレイ中のパーツ選択やボスディスク「武器獲得！」演出をスムーズに処理します。
[/list]

[h1]必須 MOD[/h1]
[list]
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339]SpireAdvisor — AI 决策顾问 & 自动打牌 (AI Advisor & Auto-Play)[/url]
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626]スーパーアックスボット (Super Axebot)[/url]（v0.1.45+ 推奨、および前提 MOD BaseLib）
[/list]

[h1]ティア表・クレジット[/h1]
[list]
[*]最新 A10 AI ティア表・ソースコード：https://github.com/skbyunea413-beep/STS2-SuperAxebot-Advisor
[*]YuuLuo 氏の [b]SpireNet / SpireAdvisor[/b] をベースに制作しています。
[/list]
