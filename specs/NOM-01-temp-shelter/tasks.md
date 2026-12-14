# NOM-01 tasks

- [x] T001 ItemData.useCount·HasWear·WearMax, WearBar 일반화(횃불 초·은신처 횟수), ShelterData SO
- [x] T002 Shelter·ShelterUser, WorkbenchUser(E를 가까운 쪽에)·PlayerPlacer(`LastPlacedUsed`)·ColdExposure(자는 중 추위 없음) 고침
- [x] T003 저장(PlacedSave.Used, SaveManager 저장·복원)
- [x] T004 UI: WorkbenchPromptUI(정사각 [E] 칸 오른쪽에 "자기"/"거두기" 글자를 실행 때 만듦), SleepOverlayUI, ShelterWearUI, FloatingMessageUI
- [x] T005 에셋: Item_Shelter(id `shelter`, 쓸 수 있는 횟수 3, 한 칸 1, 아이콘·땅 그림 임시 = 밧줄, `plantPrefab` = Shelter), Recipe_Shelter(나뭇가지 6·마른 풀 10·밧줄 2), CraftingConfig.workbenchRecipes 맨 아래, ShelterData, `Prefabs/Shelter.prefab`(그림 임시 = 제작대, SaveTag `Shelter`), SaveCatalog 자동 등록 확인
- [x] T006 씬 연결(MCP, 2026-12-14): Player에 ShelterUser, WorkbenchUser·ColdExposure·FloatingMessageUI 새 참조, HUD에 `ShelterWear`(WorkbenchPrompt 앞)·`SleepOverlay`(GameOver 앞). 씬 diff는 추가만, CHAR-02 값 그대로. 콘솔 에러 0건
- [x] T007 측정(2026-12-14, 플레이 모드 상태 값, `Application.runInBackground = true`):
  - 기준 1: 마른 풀 9면 제작 불가, 10이면 제작 → 칸 0에 은신처 1(닳은 값 0), 재료 0
  - 펼치기: 칸 → 커서 → 놓기 미리보기 자동 시작 → 놓기(`PlaceNow`) → 1칸에 펼침, 커서 비움
  - 기준 3: 새벽에 은신처 곁 → [E] 안내 "E" + "거두기", E 대상 = 은신처. 거두면 "은신처를 챙겼어."·인벤토리 1. 다시 펼침. 제작대와 둘 다 손 닿는 거리: 은신처 1.39·제작대 1.77이면 은신처, 은신처 1.80·제작대 1.36이면 제작대(창 열기)
  - 기준 4: 인벤토리 꽉 참(통나무 240) → 거두지 않음·"짐이 꽉 찼어."
  - 기준 2: 겨울 7일째(추위 ×1.0) 밤, 깨어 있으면 추위 노출. 잠들면 timeScale 20·이동 끔·덮개 + "잠들었다…"·추위 노출 false. 밤 348 → 446초 동안 체력 95.05 그대로, 배고픔 90.81 → 78.59. 8일째 새벽에 저절로 깸 → timeScale 1·이동 켬·덮개 꺼짐·닳은 횟수 1, 새벽 자동 저장 save.json에 Shelter `Used: 1`(깨기가 저장보다 먼저)
  - 기준 5: 닳은 값 2에서 자면 9일째 새벽 "잘 잤다."(바로) → "은신처가 무너졌어."(이어서), 은신처 사라짐. 펼친 것(닳은 2)·접은 것(닳은 1) Capture → JSON → PendingSave로 씬 다시 불러오기 뒤 둘 다 그대로
  - 캡처: `Temp/McpShots/NOM01_shelter_1920.png`(1920×1080, [E] 거두기·인벤토리 막대 2/3·펼친 막대 1/3), `NOM01_shelter_1279x719.png`(홀수 창), `NOM01_sleep_1920.png`(카메라 렌더라 덮개 UI 없음 — 덮개는 상태 값으로 확인). 펼친 막대가 제작대 임시 그림 윗면에 겹쳐 얇아 보여 칸 120×100·높이 1.18로 키움
  - save.json은 `Temp/McpShots/save_backup_NOM01.json`으로 백업 후 되돌림. 콘솔 에러 0건
- [x] T008 그림 요청서 `docs/art/requests/Drift30_TempShelter.md`·`Drift30_ItemTempShelter.md` + artloop 요청 → v1 두 장(`docs/images/inbox/`), 격자 시트 `Unity/Temp/McpShots/NOM01_art_v1_sheet.png` → v1 사용자 승인(2026-12-14) → `Art/Sprites/Drift30_TempShelter.png`(크기 표 1.3칸, 기준점 자동 = 밑동 가운데)·`Drift30_ItemTempShelter.png`(자동 1칸, `Item_Shelter` 땅 그림 = 아이콘). `Shelter.prefab` Visual 교체, [E] 높이 1.3 → 1.62·막대 1.18 → 1.38(지붕 위로). 캡처 `Temp/McpShots/NOM01_art_v1_ingame2_1920.png`·`NOM01_art_v1_ingame_1279x719.png`, 콘솔 0건
- [x] T009 HANDOFF 갱신, 커밋
