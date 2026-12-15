# NOM-04 tasks

- [x] T001 에셋: Item_ClothTent, Recipe_ClothTent, CraftingConfig.workbenchRecipes 한 줄, ShelterData_ClothTent, Prefabs/ClothTent.prefab, SaveCatalog 자동 등록 확인
- [x] T002 콘솔 에러 0건
- [x] T003 측정(2026-12-14, 플레이 모드 상태 값, `Application.runInBackground = true`):
  - 기준 1: 제작대 목록 6줄(맨 아래 Recipe_ClothTent). 천 5면 제작 불가, 6이면 제작 → 칸 0에 cloth_tent 1(닳은 값 0), 재료 0
  - 기준 2: 칸 → 커서 → 놓기 미리보기 → 놓기 → ClothTent(data = ShelterData_ClothTent) 펼침, 혼잣말 "이건 오래 쓰겠어.". 새벽 [E] "거두기" → "텐트를 챙겼어."·인벤토리 1. 다시 펼쳐 밤 [E] "자기" → 잠(timeScale 20, SleepingData = 천 텐트) → 2일째 새벽 깸("잘 잤다."), 닳은 값 1, 펼친 막대 14/15(0.933)
  - 기준 3: 닳은 값 14(막대 1/15)에서 자면 3일째 새벽 "잘 잤다." → "텐트가 해졌어.", 텐트 사라짐. 펼친 천 텐트(7)·접은 천 텐트(5)·펼친 임시 은신처(2) Capture → JSON → PendingSave로 씬 다시 불러오기 뒤 셋 다 그대로(`Temp/McpShots/NOM04_capture.json`)
  - 회귀: 이어서 임시 은신처(닳은 2)에서 자면 4일째 새벽 "은신처가 무너졌어."(3밤), 천 텐트 7 그대로
  - 캡처: `Temp/McpShots/NOM04_tent_1920x1080.png`·`NOM04_tent_1279x719.png`(카메라 렌더), `NOM04_tent_gameview_ui.png`(UI 포함 — [E] 거두기·막대 8/15·인벤토리 칸 막대)
  - save.json은 `Temp/McpShots/save_backup_NOM04.json`으로 백업 후 되돌림. 콘솔 에러 0건
- [x] T004 그림 요청서 `docs/art/requests/Drift30_ClothTent.md`·`Drift30_ItemClothTent.md` + artloop 요청 → v1 두 장(`docs/images/inbox/Drift30_ClothTent_v1.png`·`Drift30_ItemClothTent_v1.png`), 격자 시트 `Unity/Temp/McpShots/NOM04_art_v1_sheet.png`(임시 은신처와 나란히, 160px = 1칸) → **사용자 확인 대기**. 승인되면 `Art/Sprites/`로 옮겨 교체, [E]·막대 높이 맞춤
- [x] T005 HANDOFF 갱신, 커밋
- [x] T006 제작대 창 재료 4개 잘림(NOM-03 세션 발견) → 사용자 결정 "넘어가는 것은 창을 아래로 넓히기": `CraftingPanelUI` 한 줄에 재료 3개, 4개째부터 다음 줄 → 그 칸만 재료 한 줄(약 32px)만큼 아래로 길어짐(아이콘·이름·[만들기]는 위쪽 72px에 그대로). `RowHeightOf`·`ListHeight`(static), `WorkbenchWindowUI.Layout` 높이를 `ListHeight`로. 제작대 창 높이 582. 캡처 `Temp/McpShots/NOM04_window_4ingredients_ui.png`(1920×1080)·`_crop.png`. 콘솔 에러 0건(MCP 캡처 때 난 PlayerLoop 재귀 경고는 Unity 내부, 지운 뒤 다시 컴파일해 0건)
- [x] T007 제작대 창 재료 3개 줄도 세 번째 재료가 [만들기] 단추 밑에 깔림(메인 세션 한 판 테스트 `run07_zoom_rows.png`, 사용자 요청) → 한 줄 재료 수를 단추 왼쪽 폭으로 계산(`IngredientsPerLine`: 패널 폭 − 결과 칸 − 단추 92 − 틈 6, 재료 하나 70.5 → 지금 2개). 넘치면 다음 줄 + 그 칸만 길어짐. 줄바꿈은 항상 펼친 창(제작대·베틀)에만, 왼쪽 손 목록은 접힌 칸이 정사각이라 그대로(손 목록 제작대·모닥불 줄의 세 번째 재료 겹침은 남음). 제작대 창 높이 647(임시 은신처·베틀·천 텐트 칸이 한 줄씩 길어짐). 캡처 `Temp/McpShots/NOM04_window_fix_1920.png`·`NOM04_window_fix_1279x719.png`(Game 창 크기 잠시 바꿨다 되돌림) + `_crop`. 콘솔 에러·경고 0건
- [x] T008 왼쪽 손 목록도 펼쳤을 때 제작대·모닥불(재료 3개) 줄의 세 번째 재료가 단추에 겹침 → 사용자 요청: 펼칠 때만 같은 방식으로 줄바꿈하고 그 줄만 한 단(32px) 길어짐. 접힌 칸은 정사각 그대로, 목록 자리도 그대로 — 펼친 칸이 다음 칸 위에 겹쳐 그려진다(마우스를 올리면 맨 뒤 형제로). 칸 내용은 위 기준으로 놓아 높이가 바뀌어도 자리 그대로. 캡처 `Temp/McpShots/NOM04_hand_fix_1920(_crop).png`·`NOM04_hand_fix_1279x719(_crop).png`·`NOM04_hand_campfire_1279x719(_crop).png`. 재료가 모자란 줄은 흐려(알파 0.45) 펼친 칸 아래 다음 칸 아이콘이 조금 비친다. 콘솔 에러 0건(측정 중 `SurvivalGaugesUI.cs:95` NullReference 4건 — 이번 변경과 무관한 파일, 따로 남김)
- [x] T009 그림 v1 사용자 승인(2026-12-15, 메인 세션 전달 "그림 두 묶음 다 승인할게") → `Art/Sprites/Drift30_ClothTent.png`(가져오기 설정 = 임시 은신처 그림, 크기 표 1.5칸 → PPU 832·기준점 자동 밑동)·`Drift30_ItemClothTent.png`(가져오기 설정 = 임시 은신처 아이콘). `ClothTent.prefab` Visual 교체, `Item_ClothTent` 땅 그림 = 아이콘. 그림 꼭대기(기둥 끝)가 임시 은신처보다 0.10 높아 [E] 1.62 → 1.84·막대 1.38 → 1.62(처음 1.72·1.48은 막대가 등마루에 겹쳐 올림). 캡처 `Temp/McpShots/NOM04_art_v1_ingame_1920(_crop).png`·`NOM04_art_v1_ingame_1279x719(_crop).png`. 콘솔 에러 0건, save.json 백업·복원
