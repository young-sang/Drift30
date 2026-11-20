# Feature Specification: FIX-01 알려진 문제 정리

**Feature Branch**: `fix-01-known-issues` | **Created**: 2026-11-20 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/FIX-01-known-issues.md` (2026-11-20 확정)

## User Scenarios & Testing
1. 돌도끼·곡괭이를 들고 위·아래로 휘둘러도 든 도구가 그대로 보인다(앞·뒤 빈손 그림 + 도구 얹기).
2. 인벤토리 칸을 끌어 칸 줄 밖에 놓으면 한 칸 통째로 플레이어 발밑에 한 더미로 떨어지고 다시 주울 수 있다.
3. 제작대 놓기 중 우클릭은 취소만 한다.
4. 손 닿는 대상에 맞는 도구가 없으면 "도끼가 필요하다"/"곡괭이가 필요하다".

## Requirements
- **FR-001**: `ToolCarryPoses`에 앞·뒤 휘두르기 프레임(빈손 그림, 손잡이 위치·각도, 몸 뒤에 그릴지) 추가, `PlayerToolUse`가 앞·뒤에서도 든 도구 그림을 쓰게.
- **FR-002**: `InventoryBarUI` 끌기(아이콘 따라옴) → 칸 줄 밖에서 놓으면 `ItemDropper`가 `Inventory.TakeAll` 후 `WorldItem.Spawn`(개수 포함).
- **FR-003**: `PlayerEquipment`·`InventoryBarUI`·`EquipmentBarUI` 우클릭은 `PlayerPlacer.IsPlacing`이면 무시.
- **FR-004**: `PlayerToolUse`가 대상은 있는데 도구가 안 맞으면 `ToolMissing(Tool)` → `FloatingMessageUI`. 문구는 `ToolUseConfig`.

## Success Criteria
- 세부 기획서 7장 수용 기준 5개, 콘솔 0건.
