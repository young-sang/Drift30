# Feature Specification: GAT-02 건초·나뭇가지·조약돌

**Feature Branch**: `gat-02-ground-resources` | **Created**: 2026-11-20 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/GAT-02-ground-resources.md` (2026-11-20 확정)

## User Scenarios & Testing

### User Story 1 - 땅의 나뭇가지·조약돌을 줍는다 (P1)
섬에 나뭇가지 4개·조약돌 3개가 놓여 있고 스페이스로 줍는다. 조약돌은 돌멩이와 다른 칸.

### User Story 2 - 건초를 맨손으로 벤다 (P1)
건초 3개. 떨어진 아이템이 가까이 없을 때 스페이스 → 보는 방향의 뜯는 동작 → 마른 풀 2개가 바로 인벤토리. 건초는 밑동으로 바뀌고 120초 뒤 다시 자란다. 가득 차면 베지 않고 안내.

## Requirements
- **FR-001**: 아이템 `Item_Twig`·`Item_Pebble`·`Item_DryGrass`(최대 20).
- **FR-002**: `HandHarvestData`(얻는 아이템·개수 2·다시 자라는 시간 120·자란/벤 그림·크기), `HandHarvestable`(목록·벰·다시 자람).
- **FR-003**: `PlayerPickup`: 떨어진 아이템 > 건초 > (없으면 false → 휘두르기). 건초는 방향별 뜯기 동작, 뜯는 순간 인벤토리.
- **FR-004**: 뜯기 클립 4방향, `PlayerDirectionalAnimation`에 좌우 따로 고르는 재생.

## Success Criteria
- 세부 기획서 7장 수용 기준 5개, 콘솔 0건.
