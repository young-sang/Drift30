# NOM-03 tasks

- [x] T001 코드: RecipeSource.Loom(enum 맨 끝), CraftingConfig(loomRecipes·loomTitle·loomReach·RecipesFor/TitleFor/ReachFor), Workbench.source, WorkbenchUser(시설별 거리·Current), WorkbenchWindowUI(source·제목·topMargin), ItemData.firstPlaceLine, PlayerPlacer.LastPlacedItem, FirstFindTracker.FirstPlaced(키 `placed:<id>`), FloatingMessageUI 구독(차례 기다림)
- [x] T002 에셋: Item_Loom(id `loom`, 한 칸 1, plantPrefab = Loom, 처음 놓음 "이제 천을 짤 수 있겠어.", 그림 임시 = 제작대)·Item_Cloth(id `cloth`, 20, 임시 = 실 그림)·Item_Stake(id `stake`, 20, 임시 = 판자 그림), Recipe_Loom(판자 4·나뭇가지 6·밧줄 3)·Recipe_Cloth(실 4 → 1)·Recipe_Stake(통나무 1 → 2), CraftingConfig(제작대 목록 맨 아래 베틀·말뚝, loomRecipes = 천), `Prefabs/Loom.prefab`(제작대 복제, source = Loom, SaveTag "Loom"). SaveCatalog 자동 등록 확인(아이템 3·프리팹 Loom)
- [x] T003 씬: `HUD/LoomWindow`(WorkbenchWindow 복제, WorkbenchWindowUI·CraftingPanelUI source = Loom), Player FirstFindTracker.placer 연결. 씬 diff는 추가만. 콘솔 에러 0건
- [x] T004 측정(2026-12-14, 플레이 모드 상태 값, `Application.runInBackground = true`):
  - 기준 1: 판자 3·나뭇가지 6·밧줄 3이면 못 만듦, 판자 4면 베틀 1이 인벤토리 칸 0에(재료 0). 칸 → 커서 → 놓기 미리보기 자동 → 놓기(`PlaceNow`) → (14,3) 칸에 베틀, 커서 비움. `Shelter` 없음(거두기 경로 없음), E 대상은 창 열기뿐. 첫 놓기 혼잣말 "이제 천을 짤 수 있겠어." 표시, 처음 얻은 목록에 `placed:loom`. 이어하기 뒤 두 번째 베틀을 놓아도 혼잣말 없음
  - 기준 2: 베틀 곁 E 대상 = 베틀 → 베틀 창만 열림(제작대 창 닫힘), 제목 "베틀"·줄 "천". 실 3이면 단추 꺼짐, 4면 천 1(실 0). 천 제작법은 손·제작대 목록에 없음. 베틀(x 14.5)·제작대(x 17.5) 사이: 플레이어 15.9면 베틀, 16.2면 제작대(Rigidbody 위치로 옮겨 실제 Update로 확인 → 제작대 창만 열림)
  - 기준 3: 제작대 창 줄 = 판자·돌벽돌·임시 은신처·베틀·말뚝. 통나무 1 → 말뚝 2(통나무 0), 한 칸 최대 20
  - 기준 4: 천 1·말뚝 2·베틀 아이템 1·놓인 베틀·제작대 Capture → JSON → PendingSave로 씬 다시 불러오기 → 모두 그대로, `placed:loom` 남음
  - E 키 흉내(InputSystem 상태 이벤트)는 Game 뷰 포커스가 없어 먹지 않아, E 처리와 같은 동작(current = Nearest + OpenChanged)을 리플렉션으로 불렀다
  - 발견: 제작대 창이 5줄(472px)로 늘어 제목이 화면 위로 6px 잘림 → `topMargin` 16px로 화면 안으로 내림. 대신 창이 플레이어를 거의 가린다(사용자 확인 필요)
  - 캡처: `Unity/Temp/McpShots/NOM03_loom_window.png`(1920×1080 베틀 창), `NOM03_workbench_1920-1.png`(1920×1080 제작대 창, 고친 뒤), `NOM03_loom_1279x719.png`(홀수 창, 카메라 렌더라 UI 없음). 덤불·건초 Visual 스케일 1.0 정상
  - save.json은 `Unity/Temp/McpShots/save_backup_NOM03.json`으로 백업 후 되돌림
- [x] T005 그림 요청서 `Drift30_Loom.md`·`Drift30_ItemLoom.md`·`Drift30_ItemCloth.md`·`Drift30_ItemStake.md` + artloop(하나씩 차례로) → 후보 `Loom_v1`·`ItemLoom_v1`·`ItemCloth_v3`·`ItemStake_v1`(`docs/images/inbox/`), 격자 시트 `Unity/Temp/McpShots/NOM03_art_v1_sheet.png`(제작대 참고 포함) — **사용자 확인 대기**(확인 전까지 임시 그림). `ItemCloth_v1`(캐릭터 걷기)·`v2`(장화)는 같은 시각 다른 곳에서 생성된 그림이 섞여 회수된 것으로 쓰지 않음(파일은 지우지 않음)
- [x] T006 HANDOFF 갱신, 커밋
- [x] T007 (사용자 결정 2026-12-14) 제작대·베틀 창을 화면 오른쪽 가운데로: `CraftingConfig` 자리 값 3개(오른쪽 여백 24, 위 예약 170, 아래 예약 130), 남은 세로 공간 가운데·넘치면 줄임. 6줄(천 텐트 포함) 창 550px이 1920×1080에서 x 1536~1896, y 245~795(아래 기준)로 HUD·인벤토리·캐릭터와 안 겹침. 1279×719에서도 확인. 캡처 `NOM03_window_right_1920.png`·`NOM03_window_right_1279x719.png`(Game 뷰 해상도는 1920×1080으로 되돌림). 콘솔 0건, save.json 되돌림
- [x] T008 그림 v1 사용자 승인(2026-12-15) → `Art/Sprites/Drift30_Loom.png`(크기 표 1.2칸, 기준점 자동 = 밑동 가운데)·`Drift30_ItemLoom.png`·`Drift30_ItemCloth.png`(후보 v3)·`Drift30_ItemStake.png`(아이콘 3장은 자동 1칸, 은신처 아이콘과 같은 방식: 아이템 땅 그림 = 아이콘). `Loom.prefab` Visual 교체, [E] 높이 1.3 → 1.38(윗가로대 위). 캡처 `Temp/McpShots/NOM03_art_v1_ingame_1920.png`(베틀 창·인벤토리 아이콘)·`NOM03_art_v1_crop.png`·`NOM03_art_v1_ingame_1279x719.png`, 콘솔 0건, save.json 되돌림
- [x] T009 (사용자 요청 2026-12-15) 베틀 [E] 높이 1.38 → 1.55: 기둥·틀 꼭대기 위에 떠서 그림과 안 겹침. 캡처 `Temp/McpShots/NOM03_loom_prompt_1920.png`(확대 `NOM03_loom_prompt_crop.png`)·`NOM03_loom_prompt_1279x719.png`, 콘솔 0건, save.json 되돌림
