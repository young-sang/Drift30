# Feature Specification: CRF-02 제작대

**Feature Branch**: `crf-02-workbench` | **Created**: 2026-11-20 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/CRF-02-workbench.md` (2026-11-20 확정)

## User Scenarios & Testing

### User Story 1 - 밧줄을 꼰다 (P1)
왼쪽 목록 [밧줄]: 마른 풀 3 → 밧줄 2개. 인벤토리에 들어간다.

### User Story 2 - 제작대를 만들어 고른 칸에 놓는다 (P1)
왼쪽 목록 [제작대]: 통나무 3 + 돌 2 + 밧줄 2. [만들기]를 누르면 반투명 미리보기가 마우스가 가리키는 칸을 따라다닌다(놓을 수 있으면 초록, 없으면 빨강). 왼쪽 클릭: 손 닿는 거리(1.5칸) 안이면 바로, 멀면 곧장 걸어가 닿으면 놓는다. 놓이는 순간 재료가 빠지고 "+1 제작대". 우클릭·걷는 중 이동 키 → 취소(재료 그대로). 2초 넘게 다가가지 못하면 그만두고 "갈 수 없다". 놓인 제작대는 지나갈 수 없고 치울 수 없다.

### Edge Cases
- 바다·나무·돌무더기·건초·떨어진 아이템·다른 제작대·플레이어와 겹치는 칸은 빨강.
- UI 위에서 누른 클릭은 놓기로 받지 않는다.

## Requirements
- **FR-001**: `Item_Rope`·`Recipe_Rope`(결과 2), `Item_Workbench`(이름·아이콘)·`Recipe_Workbench`(놓을 프리팹).
- **FR-002**: `RecipeData.placePrefab`. `Crafter`가 놓는 제작법이면 `PlayerPlacer`에 넘기고, 놓는 순간 재료를 뺀다.
- **FR-003**: `PlayerPlacer`(미리보기·칸 맞춤·놓기 판정·걸어가기·취소), `PlacementConfig`(거리·막힘 시간·색·안내), `PlayerMover` 자동 이동.
- **FR-004**: 제작대 프리팹(1칸 충돌, 그림 가로 1.5칸), 테스트 섬 나무 1그루 추가.
- **FR-005**: 제작대 곁에서 보는 방식·제작대 제작법·치우기는 하지 않는다.

## Success Criteria
- 세부 기획서 7장 수용 기준 5개, 콘솔 0건.
