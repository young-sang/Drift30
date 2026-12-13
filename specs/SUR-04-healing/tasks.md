# SUR-04 tasks

- [x] T001 ItemData.healthRestore, SurvivalStats.Heal·IsHealthFull
- [x] T002 HeldItem.UseOnPlayer·HealOne, Healed·HealRefused event
- [x] T003 SurvivalConfig 문구 2줄, FloatingMessageUI 구독, HeldItemCursorUI 플레이어 클릭 교체
- [x] T004 에셋: Item_Bandage, Recipe_Bandage, CraftingConfig.handRecipes(맨 아래), SaveCatalog 자동 등록 확인(17개)
- [x] T005 측정(2026-12-13, 상태 값): 마른 풀 0이면 붕대 제작 불가, 6개 → 붕대 2·마른 풀 0 / 체력 100에서 쓰기 거절·붕대 2 그대로·"다친 데가 없어." / -40 뒤 60 → 85·붕대 1·"좀 낫네." / 90에서 쓰면 100(넘침 버림)·마지막 1개라 커서 비움 / 열매: 배고픔 68.8 → 80.8·"배가 좀 찼어."·체력 변화 없음 / 붕대 3개 Capture → JSON 왕복 → PendingSave로 씬 다시 불러오기 뒤 붕대 3. 제작 목록 캡처 1920×1080(`Temp/McpShots/SUR04_craft_1920.png`)·1365×767(`SUR04_craft_1365x767.png`). 깨끗한 플레이 시작·씬 다시 불러오기 모두 콘솔 에러 0건(경고 1건은 CHAR-02 `PlayerDirectionalAnimation`의 Animator 컨트롤러 없음). save.json은 쓰지 않음
- [ ] 확인 못 함: 실제 마우스로 플레이어 클릭 — Island의 `HeldItemCursorUI.playerRenderers`가 그림 없는 옛 렌더러(`Ribbon Visual`·`Carrying Body`)라 지금은 클릭 판정이 안 된다. CHAR-02 T009에서 리그 렌더러로 바꿔야 함(씬은 CHAR-02 담당)
- [x] T006 그림 요청서 `docs/art/requests/Drift30_ItemBandage.md` + artloop 요청 (들어오면 격자 시트 확인 뒤 아이콘 교체)
