# CRF-04 plan

| 파일 | 역할 |
| --- | --- |
| `World/Workbench.cs` (새) | 놓인 제작대 표시. 정적 Active 목록(NightLight와 같은 방식), [E] 표시 높이 |
| `Player/WorkbenchUser.cs` (새) | 가장 가까운 제작대 찾기, E로 열고 닫기, 멀어지면·쓰러지면 닫기. `NearestChanged`·`OpenChanged` 이벤트 |
| `UI/CraftingPanelUI.cs` | 제작법 목록 선택(왼쪽/제작대)과 "항상 펼침·가운데" 배치 옵션 — 같은 줄 그리기 재사용 |
| `UI/WorkbenchWindowUI.cs` (새) | 창 바탕·제목, OpenChanged에 따라 보이기 |
| `UI/WorkbenchPromptUI.cs` (새) | 가장 가까운 제작대 위 [E] |
| `UI/PauseMenuUI.cs` | 제작대 창이 열려 있으면 Esc로 창만 닫기 |
| `Data/CraftingConfig.cs` | workbenchRecipes, workbenchReach 2, 문구 |
| 데이터 | `Item_Plank`·`Item_StoneBrick`, `Recipe_Plank`·`Recipe_StoneBrick`, SaveCatalog에 아이템 추가 |
| 프리팹·씬 | Workbench 프리팹에 `Workbench`, Player에 `WorkbenchUser`, HUD에 창·[E] |

입력: E는 `Keyboard.current.eKey`(Esc와 같은 방식, Input System). 창이 열려도 이동·휘두르기는 그대로.
