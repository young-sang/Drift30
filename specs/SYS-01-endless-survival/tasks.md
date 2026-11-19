# Tasks: SYS-01 끝없는 생존 전환

**Tests**: 자동 테스트 코드는 만들지 않는다(헌법). MCP 콘솔 확인과 `execute_code` 직접 실행.

경로는 `Unity/Assets/` 기준.

## Phase 1: 스크립트

- [x] T001 `TimeManager` 마지막 날 분기·`FinalNightEnded`·`IsFinished` 제거, `SurvivalConfig.survivalDays` 제거
- [x] T002 `TimeScaleIndicatorUI` 결말 구독 제거, `GameOverUI` 날수 줄 제거, `PlaceablesConfig` 봉화 값 제거, 주석 정리
- [x] T003 스크립트 삭제: `EndingController`, `RescueCutscene`, `EndingUI`, `RescueBeacon`

## Phase 2: 에셋

- [x] T004 `SaveConfig.items`에서 봉화 빼기, 에셋 삭제: `Item_RescueBeacon`, `Recipe_11_RescueBeacon`, `Prefabs/Placeables/RescueBeacon`, 그림 `RescueBeacon_A/B`·`RescueShip`·`Icon_RescueBeacon`

## Phase 3: Unity (MCP 연결 필요)

- [x] T005 씬: 결말 창·구조선·결말 컴포넌트 삭제, 제작 목록 빈 칸 제거, 게임 오버 날수 Text 삭제, 시작 화면 제목 "표류". Missing Script 0
- [x] T006 컴파일·콘솔 0건, `execute_code`로 30일 밤 넘기기·31일 저장/불러오기·제작 10종 측정, 화면 캡처(1920×1080, 홀수 창)
- [x] T007 HANDOFF 갱신, 플레이 테스트 절차, 커밋
