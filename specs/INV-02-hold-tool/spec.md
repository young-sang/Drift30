# Feature Specification: INV-02 만든 도구 손에 들기

**Feature Branch**: `inv-02-hold-tool` | **Created**: 2026-11-20 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/INV-02-hold-tool.md` (2026-11-20 확정)

## User Scenarios & Testing

### User Story 1 - 도구를 우클릭해 손에 든다 (P1)
맨손으로 시작한다. 인벤토리의 돌도끼·곡괭이를 우클릭하면 그 칸이 비고 손 전용 칸으로 옮겨지며 캐릭터가 그 도구를 든다. 손 칸에 다른 도구가 있었다면 방금 빈 인벤토리 칸으로 간다. 재료 칸 우클릭은 아무 일도 없다.

### User Story 2 - 손 칸을 우클릭해 내려놓는다 (P1)
손 칸 우클릭 → 도구가 인벤토리 빈 칸으로 돌아가고 맨손. 인벤토리가 가득이면 내려놓지 않고 "인벤토리가 가득 찼다".

### User Story 3 - 전용 칸 4개가 보인다 (P2)
인벤토리 12칸 오른쪽(24px 띄움)에 손·모자·옷·가방 칸. 두 묶음을 합쳐 화면 아래 가운데. 이번에는 손만 동작, 나머지는 흐린 글자만 있는 빈 틀.

## Requirements
- **FR-001**: `ItemData`에 들어갈 전용 칸(`EquipSlot`: None·Hand·Hat·Clothes·Bag). 돌도끼·곡괭이 = Hand.
- **FR-002**: `PlayerEquipment`(전용 칸 상태, 들기·내려놓기, `Changed`·`Full`). 휘두르기·줍기·채집 중에는 무시.
- **FR-003**: `PlayerToolCarry`의 인스펙터 도구 칸을 없애고 손 칸의 도구 종류를 따른다.
- **FR-004**: `InventoryBarUI` 우클릭 → 들기, `EquipmentBarUI` 우클릭 → 내려놓기, `FloatingMessageUI`가 `PlayerEquipment.Full`도 받음.
- **FR-005**: 새 수치(간격 24px, 칸 이름)는 `InventoryConfig`.

## Success Criteria
- 세부 기획서 7장 수용 기준 5개, 콘솔 0건.
