# Feature Specification: GAT-01 채집(통나무·돌)

**Feature Branch**: `gat-01-gathering` | **Created**: 2026-11-19 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/GAT-01-gathering.md` (2026-11-19 확정)

## User Scenarios & Testing

### User Story 1 - 3번 치면 자원이 떨어진다 (P1)

돌도끼로 나무를 3번 치면 3번째에 통나무 2개가 나무 둘레 0.6~0.9칸 땅에 떨어지고 나무는 그루터기가 된다(다시 칠 수 없음, 충돌 반지름 0.3). 곡괭이로 돌무더기를 3번 치면 돌 2개가 떨어지고 돌무더기는 사라진다(충돌 없음). 1·2번째는 흔들리기만, 맞은 횟수는 떠났다 와도 이어진다.

1. **Given** 나무, **When** 도끼로 3번, **Then** 통나무 2개가 떨어지고 그루터기로 바뀐다.
2. **Given** 돌무더기, **When** 곡괭이로 3번, **Then** 돌 2개가 떨어지고 사라진다.
3. **Given** 그루터기, **When** 스페이스, **Then** 아무 일 없다.

### Edge Cases

- 떨어질 자리가 바다·다른 충돌체면 다른 각도로 다시 고른다.
- 줍기·개수 표시는 없다(다음 단계).

## Requirements

- **FR-001**: `ItemData`(id·이름·땅에 놓인 그림·크기), `ResourceNodeData`(타격 횟수·떨어뜨릴 아이템·개수·떨어지는 거리·다 캔 뒤 그림·다 캔 뒤 충돌 반지름).
- **FR-002**: `ResourceNode`가 `Choppable.Hit`을 세고, 다 차면 `WorldItem`을 떨어뜨리고 그루터기로 바꾸거나 없앤다.
- **FR-003**: `PlayerToolUse`는 꺼진 `Choppable`(그루터기)을 대상으로 고르지 않는다.
- **FR-004**: 통나무 땅 그림이 오기 전까지 임시 그림을 쓴다.

## Success Criteria

- 세부 기획서 7장 수용 기준 5개, 콘솔 0건.
