# Tasks: 001 플레이어 이동·카메라

**Input**: `specs/001-player-movement/` (spec.md, plan.md, research.md, data-model.md, quickstart.md)

**Tests**: 자동 테스트 코드는 만들지 않는다(헌법: 플레이로 확인). 대신 MCP 콘솔 확인과 가상 키보드 측정.

경로는 모두 `Unity/Assets/` 기준. `[P]` = 다른 파일이라 동시에 해도 되는 작업.

## Phase 1: Setup

- [x] T001 폴더 만들기: `Scripts/Data`, `Scripts/Player`, `Scripts/CameraSystem`, `Data`, `Physics`

## Phase 2: Foundational (모든 스토리의 전제)

- [x] T002 [P] `Scripts/Data/PlayerMovementConfig.cs` — SO, data-model 필드·검증(OnValidate)
- [x] T003 [P] `Scripts/Data/CameraConfig.cs` — SO, data-model 필드·검증
- [x] T004 콘솔 에러 0건 확인 후 `Data/PlayerMovementConfig.asset`, `Data/CameraConfig.asset` 생성·값 입력(4 / 0.125 / 4 / 0.3, 24 / 0.15 → 피드백 ② 후 12, 지연 없음)
- [x] T005 [P] `Physics/PlayerNoFriction.physicsMaterial2D` (마찰 0, 반발 0)

## Phase 3: User Story 1 — 섬 위를 걸어 다닌다 (P1)

- [x] T006 [US1] `Scripts/Player/PlayerMover.cs` — Move 입력 → 정규화 → `linearVelocity`, `CurrentVelocity` 공개, 시작 시 충돌 반지름 적용
- [x] T007 [US1] `Scripts/Player/PlayerWalkVisual.cs` — flipX + 1픽셀 단위 통통 튀기
- [x] T008 [US1] 콘솔 에러 0건 확인
- [x] T009 [US1] `Island` 씬에 `Player`(31.5, 15.5) + Rigidbody2D·CircleCollider2D·PlayerMover, 자식 `Visual` + SpriteRenderer(Order 10)·PlayerWalkVisual 구성, 입력 액션 `Player/Move` 연결
- [x] T010 [US1] 가상 키보드로 직선·대각선 1초 이동 거리 측정(≈ 4), 키를 떼면 속도 0 확인

## Phase 4: User Story 2 — 바다로는 나갈 수 없다 (P1)

- [x] T011 [US2] `Sea`에 TilemapCollider2D(Merge) + CompositeCollider2D + Rigidbody2D(Static) 추가
- [x] T012 [US2] 가상 키보드로 해안선·연못 방향 이동 시 경계에서 멈춤과 비스듬히 밀 때 미끄러짐 측정

## Phase 5: User Story 3 — 카메라가 따라온다 (P2)

- [x] T013 [P] [US3] `Scripts/CameraSystem/PixelCameraSizer.cs` — CameraConfig → PixelPerfectCamera 기준 해상도
- [x] T014 [P] [US3] `Scripts/CameraSystem/CameraFollow.cs` — Tilemap 경계 Clamp (피드백 ② 후 지연 없이 붙어서)
- [x] T015 [US3] 콘솔 에러 0건 확인
- [x] T016 [US3] `Main Camera`에 PixelPerfectCamera(PPU 16)·PixelCameraSizer·CameraFollow(target=Player, bounds=Sea) 구성
- [x] T017 [US3] 플레이어를 네 모서리 근처로 옮겨 카메라 시야가 지도 안에 있는지 계산, 시작 화면 스크린샷

## Phase 6: Polish

- [x] T018 캐릭터 후보 3개(Tiny Dungeon 사람) 골라 각각 스크린샷 — 피드백 ②용
- [x] T019 씬 저장, 변경 목록 정리, 콘솔 에러·경고 최종 확인
- [x] T020 HANDOFF 갱신, 커밋, 플레이 테스트 절차 제시

## Dependencies

- T002·T003 → T004 → T006·T013·T014
- US1(T006~T010) → US2 측정(T012)은 플레이어가 있어야 함
- US3는 US1 이후(대상 Player 필요)

## 구현 메모 (2026-11-02)

- T010·T012: 가상 키보드로는 입력 연결(→ 키로 이동, 동쪽 해안에서 멈춤)만 확인했다. Unity 창에 포커스가 없으면 게임 시간이 멈추고 키 상태가 초기화돼 시간 측정이 흔들렸다. 그래서 속도·충돌은 물리를 직접 50스텝(1초) 돌려 측정했다: 직선·대각선 4방향 모두 4.000칸, 남쪽 바다·연못에서 멈춤, 연못 모서리에 비비면 미끄러져 돌아감, 키를 떼면 다음 스텝에 속도 0.
- T017: 지도 밖 네 모서리를 대상으로 카메라 위치를 계산해 시야가 모두 지도 안(`Sea` 경계 -6~70, -6~54)에 들어옴. 1080p 시야 24 × 13.5칸.
- 시작 위치를 (31.5, 13.5) → (31.5, 15.5)로 수정 (research R7).
