[h1]AXEBOT AI (슈퍼 잘라봇 전용 AI 애드온)[/h1]

[url=https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339]SpireAdvisor[/url]를 통해 [url=https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626]슈퍼 잘라봇 (Super Axebot)[/url]의 실시간 AI 수 추천 및 완전 자동 플레이([b]F10[/b])를 지원하는 전용 애드온입니다.

STS2 [b]v0.114.0[/b] 및 공개 베타 [b]v0.115.0+[/b](SpireAdvisor v1.8.0 / v1.9.0+)을 지원합니다.

[h1]내장 AI 모델 (v0.3.0 — 19M 대형 모델 업그레이드!)[/h1]
[list]
[*][b]SUPERAXEBOT-19m-v24119-ema.pt[/b] — 기존 4M 모델에서 파라미터 규모를 4.75배 키운 [b]19M SpireNet 트랜스포머 모델[/b]로 전면 교체! [b]슈퍼 잘라봇 v0.1.45[/b](배리어 피해 흡수 개편, 태초의 용광로 22종 파츠 연동, 합체 프로토콜 리워크, 압축 팔 턴당 1회 제한 등 모든 밸런스 패치 반영) 환경에서 [b]7.93억 샘플[/b]을 강화학습했습니다.
[*][b]실전 성능 (v0.1.45 기준)[/b]: 승천 0 약 [b]89.4%[/b] 승률, 승천 10(A10) 200판 Greedy EMA 실전 승률 [b]56.5%[/b] (113/200승, 평균 44.6층 — 이전 v0.2.0 4M 모델 대비 [b]+20.5%p[/b] 대폭 상승!).
[*][b]무설정 자동 업그레이드[/b] — 구독 후 게임만 실행하면 새 19M 모델이 자동 동기화되며, 이전 v0.2.0의 구버전 4M 모델 파일도 자동으로 정리됩니다. SpireAdvisor 원본 파일은 건드리지 않습니다.
[*][b]바닐라 캐릭터 완벽 공존[/b] — 기존 바닐라 6캐릭터 모델과 충돌 없이 게임 내에서 자동 핫스왑됩니다.
[/list]

[h1]v0.3.0 주요 갱신사항[/h1]
[list]
[*]내장 AI 모델을 4M(v34697) → [b]19M(v24119, 7.93억 샘플, v0.1.45 대응)[/b]으로 대형 업그레이드.
[*]A10 200판 Greedy 실전 승률 [b]36.0%(38.3층) → 56.5%(44.6층)[/b] 달성.
[*]v0.2.0에서 업그레이드 시 기존 [b]SUPERAXEBOT-4m-ema.pt[/b] 자동 정리 기능 추가.
[*]GitHub에 v0.1.45 / 19M AI 기준 4종 티어표(카드·팔 부품·유물·보스 디스크) 최신 갱신.
[/list]

[h1]슈퍼 잘라봇 전용 브리지 기능[/h1]
[list]
[*][b]휴식처 팔 개조 완벽 연동[/b] — 자동 플레이(F10) 시 휴식처에서 AI가 스스로 팔 부품을 선택·장착하며, 수동 플레이 시에는 기존 개조 공방 UI를 그대로 쓰고 닫는 즉시 회복/강화 추천으로 이어집니다.
[*][b]부품 획득 & 무기 획득 연출 대응[/b] — 자동 플레이 중 부품 3택 화면과 보스 디스크 "무기 획득!" 연출에서 멈추지 않고 자연스럽게 진행합니다.
[/list]

[h1]필수 모드[/h1]
[list]
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3845124339]SpireAdvisor — AI 决策顾问 & 自动打牌 (AI Advisor & Auto-Play)[/url]
[*][url=https://steamcommunity.com/sharedfiles/filedetails/?id=3851812626]슈퍼 잘라봇 (Super Axebot)[/url] (v0.1.45+ 권장, 선행 모드 BaseLib)
[/list]

[h1]AI 티어표 & 크레딧[/h1]
[list]
[*]v0.1.45 최신 AI A10 티어표 및 소스: https://github.com/skbyunea413-beep/STS2-SuperAxebot-Advisor
[*]YuuLuo님의 [b]SpireNet / SpireAdvisor[/b] 기반으로 제작되었습니다.
[/list]
