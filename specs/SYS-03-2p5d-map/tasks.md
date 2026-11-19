# Tasks: SYS-03 2.5D 맵 전환

**Tests**: 자동 테스트 코드는 만들지 않는다(헌법). MCP 콘솔 확인과 `execute_code` 직접 실행.

경로는 `Unity/Assets/` 기준.

## Phase 1: 렌더러·지도

- [x] T001 Universal Renderer 에셋 만들고 URP 에셋 기본 렌더러로 지정
- [x] T002 `IslandMap` SO, `IslandGround`, 셰이더 `Drift30/IslandGround`, 에셋 `Data/TestIslandMap`

## Phase 2: 플레이어·카메라

- [x] T003 `PlayerMover` 3D, `PlayerPuppetVisual`, 그림자 그림, `CameraConfig`·`CameraFollow` 원근

## Phase 3: 씬·정리

- [x] T004 씬 재구성(`Island`, `Player`, 카메라), 예전 오브젝트 삭제
- [x] T005 예전 파일 삭제(Q1), `CameraSizer`·`PlayerWalkVisual` 삭제

## Phase 4: 확인

- [x] T006 컴파일·콘솔 0건, 이동·방향·충돌·카메라 측정, 1920×1080·홀수 창 캡처
- [x] T007 HANDOFF 갱신, 플레이 테스트 절차, 커밋
