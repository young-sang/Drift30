# Feature Specification: CRF-01 제작(도구)

**Feature Branch**: `crf-01-crafting` | **Created**: 2026-11-20 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/CRF-01-crafting.md` (2026-11-20 확정)

## User Scenarios & Testing

### User Story 1 - 왼쪽 목록에서 도구를 만든다 (P1)
화면 왼쪽에 돌도끼(나뭇가지 2 + 조약돌 1)·곡괭이(나뭇가지 2 + 조약돌 2) 줄이 항상 보인다. 재료가 있으면 [만들기]를 눌러 재료가 빠지고 도구가 인벤토리에 들어온다. 재료가 없으면 줄이 흐리고 모자란 수가 빨갛다. 인벤토리가 가득 차면 만들지 않고 안내. 만들면 머리 위 "+1 돌도끼".

## Requirements
- **FR-001**: `RecipeData`(결과·개수·재료), `CraftingConfig`(왼쪽 목록 제작법·줄 크기), 도구 아이템 2종(최대 1, 도구 종류).
- **FR-002**: `Inventory.CountOf`·`TryRemove`, `Crafter`(만들 수 있는지·만들기·`Crafted`·`Full`).
- **FR-003**: `CraftingPanelUI`(왼쪽 목록, 인벤토리 변화 구독), `FloatingMessageUI` 제작 안내, EventSystem(마우스).
- **FR-004**: 도구 들기는 하지 않는다(인스펙터 그대로).

## Success Criteria
- 세부 기획서 7장 수용 기준 5개, 콘솔 0건.
