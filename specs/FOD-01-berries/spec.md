# Feature Specification: FOD-01 열매 먹기

**Feature Branch**: `fod-01-berries` | **Created**: 2026-11-20 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/FOD-01-berries.md` (2026-11-20 확정)

## User Scenarios & Testing
1. 열매 덤불(테스트 섬 1곳)에서 스페이스 → 열매 2개, 덤불은 빈 모습으로 남고 다시 열리지 않는다.
2. 아무 인벤토리 칸을 클릭 → 그 칸이 통째로 커서에 들림. 빈 칸 클릭 = 놓기, 같은 아이템 = 합치기, 다른 아이템 = 바꾸기, 우클릭 = 원래 칸으로, 땅 클릭 = 발밑에 버림.
3. 열매를 든 채 플레이어 클릭 → 하나 먹음(배고픔 +12, 가득이어도 먹음), "+12 배고픔", 남은 것은 커서에.

## Requirements
- **FR-001**: `ItemData.hungerRestore`, `HandHarvestData.regrows`(끄면 다시 안 열림), `Item_Berry`, `Node_BerryBush`.
- **FR-002**: `HeldItem`(커서에 든 칸: 들기·놓기·합치기·바꾸기·되돌리기·버리기·먹기, `Changed`·`Ate`), `Inventory.SetSlot`, `ItemDropper.Drop(item, count)`.
- **FR-003**: `HeldItemCursorUI`(아이콘·개수가 커서를 따라옴, 땅·플레이어 클릭, 우클릭), `InventoryBarUI` 칸 클릭, `EquipmentBarUI` 우클릭 되돌리기, `CraftingPanelUI`·`Crafter`가 커서에 든 재료도 셈, `FloatingMessageUI` "+12 배고픔".

## Success Criteria
- 세부 기획서 7장 수용 기준 5개, 콘솔 0건.
