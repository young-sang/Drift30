# Tasks: SYS-02 맵과 이동만 남기기

**Tests**: 자동 테스트 코드는 만들지 않는다(헌법). MCP 콘솔 확인과 `execute_code` 직접 실행.

경로는 `Unity/Assets/` 기준.

## Phase 1: 씬 (MCP)

- [x] T001 최상위 오브젝트 7개 삭제, `Player`·`Main Camera`·`Global Light 2D` 기능 컴포넌트·자식 삭제, 빛 1.0
- [x] T002 연못 칸 타일 교체(`Sea` 빼기·`Ground` 풀), `drawAsGrass` 비우기, Bake, 씬 저장

## Phase 2: 파일

- [x] T003 스크립트 삭제(남길 8개 외), 프리팹·데이터 에셋·그림 삭제
- [x] T004 `InputSystem_Actions`에 `Player/Move`만 남기기

## Phase 3: 확인

- [x] T005 컴파일·콘솔 0건, Missing Script 0, 플레이 모드 이동·충돌·카메라 측정, 1920×1080·홀수 창 렌더
- [ ] T006 HANDOFF 갱신, 플레이 테스트 절차, 커밋
