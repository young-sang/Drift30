# NOM-02 tasks

- [x] T001 `ResourceKind.FiberGrass`(enum 맨 끝), `ItemData.firstCraftLine`, `FirstFindTracker.FirstCrafted`, `FloatingMessageUI` 구독(차례 기다림)
- [x] T002 에셋: Item_PlantFiber(id `plant_fiber`, 20, 처음 얻음 "질긴 풀이네. 꼬면 실이 되겠어.", 그림 임시 = 마른 풀)·Item_Thread(id `thread`, 20, 처음 만듦 "이걸로 뭘 짤 수 있을 텐데…", 그림 임시 = 밧줄)·Node_FiberGrass(×2, 120초, 겨울 멈춤, 밑동 임시 = 마른 풀 밑동)·Recipe_Thread(섬유 3 → 실 1)·CraftingConfig 손 제작 맨 아래·`Prefabs/FiberGrass.prefab`(Hay 복제)·IslandGenConfig(초원 0.2·숲 0.1·최소 6)·SpriteSizeTable(`Drift30_FiberGrass` 0.5칸). SaveCatalog 자동 등록 확인
- [x] T003 콘솔 에러 0건. 시드 1~50: 보장 50/50 통과, 섬유풀 6~8곳(평균 6.2), 모두 초원·숲
- [x] T004 측정(2026-12-14, 플레이 모드 상태 값, `Application.runInBackground = true`):
  - 기준 1: 섬유풀 6곳. 가장 외딴 섬유풀(다른 채집 대상과 3.19칸)에서 `TryPickupNearest` → 섬유 2, 밑동 그림, 남은 시간 120(처음 얻은 목록에 `plant_fiber`). 시간 ×30으로 다시 자람 확인. 겨울(`RegrowPaused`)에 뜯고 게임 시간 31.8초 → 남은 시간 120 그대로
  - 기준 2: 섬유 2면 실 못 만듦, 6이면 실 1(섬유 3 남음). 말: "실 완성!" → 다음 차례 "이걸로 뭘 짤 수 있을 텐데…" → 끝. 두 번째 제작은 혼잣말을 더하지 않음
  - 기준 3: 밧줄 제작법 = 마른 풀 ×3 → ×2 그대로. 섬유만 있으면 밧줄 못 만듦, 마른 풀 3 → 밧줄 2. 섬유를 쓰는 제작법은 `Recipe_Thread`뿐
  - 기준 4: 섬유 3·실 3·뜯은 섬유풀(남은 82.3초) Capture → JSON → PendingSave로 씬 다시 불러오기 → 섬유 3·실 3·섬유풀 6곳·뜯은 것 남은 77.6초(불러오는 동안 흐른 시간)·처음 얻은 목록에 `plant_fiber`·`thread`
  - 캡처: `Unity/Temp/McpShots/NOM02_fibergrass_1920-1.png`(1920×1080), `NOM02_fibergrass_1279x719.png`(홀수 창)
  - save.json은 `Unity/Temp/McpShots/save_backup_NOM02.json`으로 백업 후 되돌림(측정 중 파일이 사라져 있었음 — 30배속 중 쓰러져 지워진 것으로 보임)
- [x] T005 그림 요청서 `Drift30_FiberGrassCut.md`·`Drift30_ItemPlantFiber.md`·`Drift30_ItemThread.md` + artloop → 후보 `FiberGrassCut_v2`·`ItemPlantFiber_v2`·`ItemThread_v4`(`docs/images/inbox/`), 시트 `Unity/Temp/McpShots/NOM02_art_v1_sheet.png` → 사용자 승인(2026-12-14) → `Art/Sprites/Drift30_FiberGrassCut.png`(0.45칸, `Node_FiberGrass` 밑동)·`Drift30_ItemPlantFiber.png`·`Drift30_ItemThread.png`(아이템 `worldSprite`)로 교체. 게임 안 캡처 `Unity/Temp/McpShots/NOM02_art_ingame.png`(인벤토리 섬유·실·마른 풀·밧줄 구분, 제작 목록 실 아이콘)·`NOM02_art_ingame_1920.png`(밑동·섬유풀)·`NOM02_art_ingame_1279x719.png`. 같은 이름의 다른 v(캐릭터 그림)는 같은 시각 다른 곳에서 생성된 그림이 섞여 회수된 것으로 쓰지 않음
- [x] T006 HANDOFF 갱신, 커밋
