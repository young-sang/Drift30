# SUR-04 tasks

- [x] T001 ItemData.healthRestore, SurvivalStats.Heal·IsHealthFull
- [x] T002 HeldItem.UseOnPlayer·HealOne, Healed·HealRefused event
- [x] T003 SurvivalConfig 문구 2줄, FloatingMessageUI 구독, HeldItemCursorUI 플레이어 클릭 교체
- [x] T004 에셋: Item_Bandage, Recipe_Bandage, CraftingConfig.handRecipes(맨 아래), SaveCatalog 자동 등록 확인(17개)
- [x] T005 측정(2026-12-13, 상태 값): 마른 풀 0이면 붕대 제작 불가, 6개 → 붕대 2·마른 풀 0 / 체력 100에서 쓰기 거절·붕대 2 그대로·"다친 데가 없어." / -40 뒤 60 → 85·붕대 1·"좀 낫네." / 90에서 쓰면 100(넘침 버림)·마지막 1개라 커서 비움 / 열매: 배고픔 68.8 → 80.8·"배가 좀 찼어."·체력 변화 없음 / 붕대 3개 Capture → JSON 왕복 → PendingSave로 씬 다시 불러오기 뒤 붕대 3. 제작 목록 캡처 1920×1080(`Temp/McpShots/SUR04_craft_1920.png`)·1365×767(`SUR04_craft_1365x767.png`). 깨끗한 플레이 시작·씬 다시 불러오기 모두 콘솔 에러 0건(경고 1건은 CHAR-02 `PlayerDirectionalAnimation`의 Animator 컨트롤러 없음). save.json은 쓰지 않음
- [x] T005b 다시 측정(CHAR-02 T009 `53405bd`·`094cc9b` 뒤): 위 결과 모두 같음(60 → 85, 가득이면 거절, 90 → 100, 열매 68.8 → 80.8, 이어하기 뒤 붕대 3). 플레이어 클릭 판정 `IsOnPlayer`: 리그 렌더러 9개(보이는 것 3), 몸 가운데·몸통 화면점 true, 400px 옆 false. 1920×1080 캡처 `Temp/McpShots/SUR04_craft_1920_after_T009.png`. 콘솔 에러·경고 0건
- [x] T006 그림 요청서 `docs/art/requests/Drift30_ItemBandage.md` + artloop 요청 → v1 사용자 승인(2026-12-13) → `Art/Sprites/Drift30_ItemBandage.png`(자동 크기 규칙으로 가져옴), `Item_Bandage`의 땅 그림 = 이 그림, 아이콘 칸은 비워 땅 그림을 씀(판자·돌벽돌과 같은 방식). 칸 크기 확인은 T009 뒤 1920×1080 캡처에 아이콘을 얹은 미리보기(`Temp/McpShots/SUR04_bandage_icon_mock.png`)로 함 — 2026-12-14 게임 안 캡처로 다시 확인: 제작 목록·인벤토리 칸(개수 4)·땅 위 모두 새 그림(`Temp/McpShots/SUR04_bandage_icon_ingame_1920.png`). 콘솔 에러 0건
