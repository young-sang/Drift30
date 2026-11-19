# Feature Specification: SYS-02 맵과 이동만 남기기

**Feature Branch**: `sys-02-core-reset`

**Created**: 2026-11-19

**Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: 확정된 세부 기획서 `docs/design/SYS-02-core-reset.md` (2026-11-19 확정)

## User Scenarios & Testing *(mandatory)*

### User Story 1 - 섬을 걸어 다니기만 한다 (Priority: P1)

플레이하면 시작 화면 없이 섬 위(31.5, 15.5)에 플레이어가 서 있고 화면에 UI가 없다. WASD·방향키로 8방향 이동하고 방향에 맞는 걷기 그림이 나온다. 카메라는 가로 12칸으로 따라오고 지도 끝을 넘지 않는다. 바다에는 못 들어가고, 예전 샘물 연못 자리는 풀밭이다.

**Acceptance Scenarios**:

1. **Given** 플레이 시작, **When** 첫 화면, **Then** 섬과 플레이어만 보인다.
2. **Given** 해안, **When** 바다 쪽으로 걸으면, **Then** 막힌다.
3. **Given** (44~46, 27~29), **When** 걸어 들어가면, **Then** 풀밭이라 지나갈 수 있다.

### Edge Cases

- E·Tab·F1~F4는 입력 설정에 없어 아무 일도 없다.
- 남은 스크립트가 지운 스크립트를 참조하지 않아야 한다(컴파일 확인).

## Requirements *(mandatory)*

- **FR-001**: 남기는 스크립트는 `PlayerMover`, `PlayerWalkVisual`, `CameraFollow`, `CameraSizer`, `DualGridDisplay`, `PlayerMovementConfig`, `CameraConfig`, `DualGridTileSet`뿐이다.
- **FR-002**: 씬에서 `GameSystems`, `ResourceNodes`, `Placeables`, `PlacementPreview`, `HUD`, `EventSystem`, `Spring`을 지우고, `Player`·`Main Camera`·`Global Light 2D`에서 남기지 않는 컴포넌트를 지운다. 빛 밝기는 1.0 고정.
- **FR-003**: 연못 3×3칸을 `Sea`에서 빼고 `Ground`에 풀을 칠하고, `DualGridDisplay.drawAsGrass`를 비운 뒤 다시 굽는다.
- **FR-004**: 프리팹, 데이터 에셋(아이템·제작법·자원·설정 5개), 지운 기능의 그림(자원·설치물·아이템·UI·연못)을 지운다.
- **FR-005**: `InputSystem_Actions`에 `Player/Move`만 남긴다.
- **FR-006**: 지우기 전 상태는 태그 `archive/full-v1`에 둔다.

## Success Criteria *(mandatory)*

- **SC-001**: 세부 기획서 7장 수용 기준 5개를 통과한다.
- **SC-002**: 1920×1080과 홀수 크기 창 렌더에서 타일 줄이 없다.
