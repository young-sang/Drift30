# Feature Specification: ACT-01 도구 휘두르기(나무·돌)

**Feature Branch**: `act-01-tool-swing` | **Created**: 2026-11-19 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/ACT-01-tool-swing.md` (2026-11-19 확정)

## User Scenarios & Testing

### User Story 1 - 맞는 도구로 대상을 휘두른다 (P1)

`PlayerToolCarry`에 돌도끼를 장착하고 나무에서 1.2칸 안에서 스페이스 바를 누르면, 나무 쪽으로 돌아서서 0.45초 동안 도구를 들어 올렸다 내려친다(임시: 손의 도구 그림 회전). 0.3초에 `Hit`. 곡괭이·돌무더기도 같다. 휘두르는 동안 이동하지 않는다.

1. **Given** 돌도끼, 나무 근처, **When** 스페이스, **Then** 한 번 휘두르고 `Hit(나무)`가 한 번 난다.
2. **Given** 곡괭이, 돌무더기 근처, **When** 스페이스, **Then** 같은 방식.
3. **Given** 멀거나 짝이 다르거나 맨손, **When** 스페이스, **Then** 아무 일도 없다.

### Edge Cases

- 스페이스를 누르고 있어도 한 번만. 휘두르는 중 누른 입력은 버린다.
- 두 대상이 다 가까우면 짝 맞는 것 중 가장 가까운 대상.

## Requirements

- **FR-001**: 입력 동작 `Player/Use`(Keyboard space).
- **FR-002**: `ToolUseConfig` SO: 감지 거리 1.2, 들어 올림 0.2·내려침 0.1·복귀 0.15초, 타격 0.3초, 임시 회전 각도.
- **FR-003**: `Choppable`(필요 도구) + CapsuleCollider(나무 0.35, 돌 0.4).
- **FR-004**: `PlayerToolUse`: 판정·휘두르기·`SwingStarted`/`Hit`/`SwingEnded` event, 휘두르는 동안 `PlayerMover` 끄기.
- **FR-005**: `PlayerToolCarry`에 장착 도구 읽기와 휘두르기 각도 더하기, `PlayerDirectionalAnimation`에 대상 쪽 보기.

## Success Criteria

- 세부 기획서 7장 수용 기준 5개 통과, 콘솔 0건.
