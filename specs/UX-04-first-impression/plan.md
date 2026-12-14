# UX-04 첫인상 최소판 — plan

| 파일 | 바꿀 것 |
| --- | --- |
| `Data/MenuConfig.cs` (+ `MenuConfig.asset`) | 카드 문구: 제목, 키 줄(`GuideKey[]` 키·설명), 힌트 한 줄, 할 일 제목, 할 일 5줄, [시작하기], Esc 메뉴 [조작법] |
| `Save/SaveSystem.cs` | `GameSession.ShowGuide` (제목 [새로 시작]이 켬, 카드가 한 번 보이면 끔) |
| `UI/TitleMenuUI.cs` | `StartNew`에서 `ShowGuide = true` |
| `UI/GuideCardUI.cs` (새) | 덮개 + 가운데 상자 + 키 두 줄 칸 + 할 일 + [시작하기]. `Show(bool pauseGame)` — 시작 때는 timeScale 0·조작 끔, Esc 메뉴에서는 이미 멈춰 있으므로 건드리지 않음. Enter·Esc·버튼으로 닫음. `Start`에서 `ShowGuide`면 띄움 |
| `UI/PauseMenuUI.cs` | [조작법] 버튼(버튼 4개로 다시 배치), 카드가 열려 있으면 Esc는 카드만 닫음, 카드가 열린 동안 메뉴를 열지 않음 |
| `Survival/SurvivalStats.cs` | `DamageCause { None, Hunger, Cold }`, `LastDamageCause`, `TakeDamage(amount, cause)` |
| `Survival/ColdExposure.cs` | `TakeDamage(..., DamageCause.Cold)` |
| `Survival/GameOverController.cs` | `Cause` 속성(쓰러진 순간 원인) |
| `Data/SurvivalConfig.cs` (+ asset) | `fellHungerText`·`fellColdText`, `CauseText(cause)` |
| `UI/GameOverUI.cs` | 날짜 줄 아래 원인 한 줄 |
| Island 씬 | HUD 아래 `GuideCard` 오브젝트(GuideCardUI: config·root·font·조작 목록 = PauseMenuUI와 같음), PauseMenuUI.guideCard 연결 |
| `.gitignore` | `/Builds/` |

로직 → UI 방향: `SurvivalStats`가 원인을 속성으로 들고 `Died` event로 알림 → `GameOverController.GameOver` → `GameOverUI`가 원인을 읽음.
