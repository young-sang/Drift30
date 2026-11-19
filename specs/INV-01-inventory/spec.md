# Feature Specification: INV-01 인벤토리(줍기·아래 칸 줄)

**Feature Branch**: `inv-01-inventory` | **Created**: 2026-11-19 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/INV-01-inventory.md` (2026-11-19 확정)

## User Scenarios & Testing

### User Story 1 - 스페이스로 주워 아래 칸에 쌓는다 (P1)

손이 닿는 거리(1.2칸)에 떨어진 아이템이 있으면 스페이스 바로 가장 가까운 것 하나를 줍는다(휘두르기보다 먼저). 화면 아래 가운데 12칸 줄에 아이콘과 개수(2 이상)로 쌓인다. 같은 아이템은 같은 칸, 20을 넘으면 다음 빈 칸. 가득 차면 줍지 않고 "인벤토리가 가득 찼다".

1. **Given** 통나무 2개, **When** 스페이스 두 번, **Then** 첫 칸 통나무 2.
2. **Given** 떨어진 아이템 없음 + 도끼 + 나무 근처, **When** 스페이스, **Then** 휘두른다.
3. **Given** 12칸이 모두 다른 아이템/가득, **When** 줍기, **Then** 땅에 남고 안내.

## Requirements

- **FR-001**: `InventoryConfig`(칸 12·줍는 거리 1.2·칸 72px·사이 6px·깜빡 0.3초·가득 문구), `ItemData`에 아이콘·최대 스택(20).
- **FR-002**: `Inventory`(칸 배열, 다 들어갈 때만 넣기, `Changed`), `PlayerPickup`(가까운 `WorldItem` 줍기, `PickedUp`·`Full`), `PlayerToolUse`는 줍기를 먼저 시도.
- **FR-003**: `InventoryBarUI`(아래 12칸, 아이콘·개수·깜빡임), `FloatingMessageUI`(머리 위 안내).

## Success Criteria

- 세부 기획서 7장 수용 기준 5개, 1920×1080·홀수 창, 콘솔 0건.
