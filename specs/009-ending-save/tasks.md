# Tasks: 009 구조 봉화·엔딩·저장

**Tests**: 자동 테스트 코드는 만들지 않는다(헌법). MCP 콘솔 확인과 `execute_code` 직접 실행.

경로는 `Unity/Assets/` 기준.

## Phase 1: 봉화·마지막 날

- [ ] T001 `ItemData.requiresBeach`, `PlacementController` 해변 판정, `Placeable`, `RescueBeacon`, `PlaceablesConfig` 봉화 값
- [ ] T002 `SurvivalConfig.survivalDays`, `TimeManager` 마지막 날·`FinalNightEnded`·`SkipToNextPhase`·`LoadElapsed`, `DebugPhaseSkip`(F4)

## Phase 2: 결말

- [ ] T003 `EndingController`, `RescueCutscene`, `EndingUI`, `Crafter` 제작 횟수

## Phase 3: 저장·시작 화면

- [ ] T004 `SaveData`, `SaveFile`, `SaveConfig`, `GameSaver`, 각 컴포넌트 상태 넣기 메서드
- [ ] T005 `StartRequest`, `TitleScreen`, `GameOverUI` 버튼 2개, `SaveIndicatorUI`

## Phase 4: Unity (MCP 연결 필요)

- [ ] T006 컴파일·콘솔 0건
- [ ] T007 그림(봉화 2장·배), 봉화 프리팹, 설치물 프리팹 4개에 `Placeable`, 에셋(`SaveConfig`, 봉화 ItemData), 입력 F4, 씬(GameSystems·HUD 화면 3개·참조)
- [ ] T008 `execute_code`로 해변 판정·결말 2종·게임 오버 버튼·저장/불러오기 왕복·F4 측정, 화면 캡처
- [ ] T009 HANDOFF 갱신, 플레이 테스트 절차, 커밋
