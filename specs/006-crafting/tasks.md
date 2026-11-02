# Tasks: 006 제작 시스템

**Tests**: 자동 테스트 코드는 만들지 않는다(헌법). MCP 콘솔 확인과 `execute_code` 직접 실행. data-model은 plan의 구조와 spec Key Entities로 대신한다.

경로는 `Unity/Assets/` 기준.

## Phase 1: 데이터·가방·제작 로직

- [x] T001 `ItemData` 종류·물 담기 필드, `RecipeData.cs`
- [x] T002 `Inventory` — Slot.Charges, TryExchange(전부 아니면 없음), SetCharges, 물병 찾기
- [x] T003 `Crafter.cs` — CanCraft(재료·조건·자리), TryCraft, Crafted·CraftFailed

## Phase 2: 물병·붕대·디버그 제거

- [x] T004 `ItemConsumer` 물병 마시기, `ResourceGatherer` 샘에서 물병 채우기·BottleFilled
- [x] T005 `DebugStartingTools` 삭제, `GatheringConfig` 디버그 필드 삭제

## Phase 3: UI

- [x] T006 `RecipeRowUI`, `CraftingWindowUI`, `InventorySlotUI` 물병 횟수, `ItemEffectText` 물병, `FloatingTextUI` 제작·채우기
- [x] T007 콘솔 0건

## Phase 4: 에셋·씬·검증

- [x] T008 아이콘 9개, ItemData 9개(종류·스택·회복), 기존 8개 종류 입력, RecipeData 11개
- [x] T009 씬: Player에 Crafter, `BagAndCrafting` 부모 아래 가방·제작 창, 디버그 컴포넌트 제거
- [x] T010 `execute_code`로 제작(밧줄·곡괭이·돌도끼·붕대·물병·횃불 6종 직접 제작, 나머지 5종은 재료·조건 판단만)·모자람·가득·곡괭이→돌→돌도끼→통나무·붕대·물병 측정, 화면 캡처
- [x] T011 HANDOFF·AI_STRATEGY 백로그 006 "10종"→11종 갱신, 플레이 테스트 절차, 커밋
