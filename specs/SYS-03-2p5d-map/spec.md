# Feature Specification: SYS-03 2.5D 맵 전환

**Feature Branch**: `sys-03-2p5d-map`

**Created**: 2026-11-19

**Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: 확정된 세부 기획서 `docs/design/SYS-03-2p5d-map.md` (2026-11-19 확정)

## User Scenarios & Testing *(mandatory)*

### User Story 1 - 비스듬히 내려다본 3D 섬 (Priority: P1)

플레이하면 원근 카메라(기울기 50°, 화각 30°)가 땅 50칸짜리 테스트 섬을 비스듬히 내려다본다. 바닥은 풀·흙·마른 풀 텍스처가 칸 경계에서 부드럽게 섞이고, 해안선은 칸 모양으로 또렷하며, 둘레는 어두운 물빛 바다다.

**Acceptance Scenarios**:

1. **Given** 플레이 시작, **When** 첫 화면, **Then** 섬이 원근으로 보이고 위쪽 땅이 멀어 보인다.
2. **Given** 바닥 경계, **When** 가까이 보면, **Then** 풀·흙·마른 풀은 섞이고 바다 경계는 칸 모양이다.

---

### User Story 2 - 2D 선원이 땅 위를 걷는다 (Priority: P1)

WASD·방향키로 땅 평면에서 8방향 4칸/초로 걷는다. `DeckhandPuppet`이 방향(정면·후면·측면, 왼쪽은 뒤집기)에 맞게 바뀌고, 움직이면 걷기, 멈추면 대기. 발밑에 흐린 타원 그림자. 바다로 나갈 수 없고 카메라가 지연 없이 따라온다.

**Acceptance Scenarios**:

1. **Given** 섬 위, **When** 위·아래·좌·우·대각선으로 걸으면, **Then** 방향에 맞는 퍼펫이 걷기 동작을 하고, 멈추면 대기한다.
2. **Given** 해안, **When** 바다 쪽으로 걸으면, **Then** 막힌다.

### Edge Cases

- 대각선 이동은 가로·세로 중 큰 쪽으로 방향 그림을 고른다(같으면 옆모습).
- 창 비율이 바뀌어도 플레이어 위치에서 가로 약 12칸이 보인다.

## Requirements *(mandatory)*

- **FR-001**: URP 렌더러를 기본(3D) Universal Renderer로 바꾸고 `Renderer2D`를 지운다.
- **FR-002**: `IslandMap` SO(글자 격자: `~` 바다, `g` 풀, `d` 흙, `y` 마른 풀)와 지형 텍스처 3종으로 `IslandGround`가 땅 메시(땅 칸만)·바다 면·해안 충돌 상자를 만든다.
- **FR-003**: 땅 셰이더는 Unlit, 텍스처를 월드 좌표 4칸 반복으로 깔고, 칸당 1픽셀 가중치 텍스처(쌍선형)로 종류를 섞는다.
- **FR-004**: `PlayerMover`는 Rigidbody(3D)로 X·Z 평면 이동, `PlayerPuppetVisual`이 퍼펫 방향·`Locomotion`을 정한다. 그림은 카메라 기울기만큼 기울인다. 발밑 그림자 스프라이트.
- **FR-005**: `CameraFollow`는 원근 카메라를 기울기·화각·보이는 폭(12칸)으로 배치해 바로 따라간다. `CameraConfig`에 값을 둔다.
- **FR-006**: 섬 타일 그림·Kenney 타일·`DualGridDisplay`·`DualGridTileSet`·`CameraSizer`·`PlayerWalkVisual`·예전 플레이어 그림·`Deckhand` 낱장을 지운다.

## Success Criteria *(mandatory)*

- **SC-001**: 세부 기획서 7장 수용 기준 5개를 통과한다.
- **SC-002**: 1920×1080과 홀수 크기 창에서 콘솔 에러 0건.
