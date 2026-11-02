# Tasks: 004 생존 수치·게임 오버

**Tests**: 자동 테스트 코드는 만들지 않는다(헌법). MCP 콘솔 확인과 `execute_code` 직접 실행.

경로는 `Unity/Assets/` 기준.

## Phase 1: Foundational

- [ ] T001 `SurvivalConfig`에 생존 수치·배율·경고·디버그 배속 필드
- [ ] T002 입력 에셋 Player 맵에 `DebugSpeed1~3`(F1~F3) 추가

## Phase 2: US1·US2 — 수치 계산과 바

- [ ] T003 `Scripts/Survival/SurvivalStats.cs` — 감소·체온·피해 합산·회복·클램프, Changed·Died
- [ ] T004 `Scripts/UI/StatBarUI.cs` — 채움 비율, 20 이하 깜빡임

## Phase 3: US3 — 게임 오버

- [ ] T005 `Scripts/Survival/GameOverController.cs` — Died → timeScale 0, 조작 끄기, 일수 계산, 다시 시작
- [ ] T006 `Scripts/UI/GameOverUI.cs` — 화면, 버튼·Enter(UI/Submit)

## Phase 4: US4 — 디버그 배속

- [ ] T007 `Scripts/Survival/DebugTimeScale.cs`, `Scripts/UI/TimeScaleIndicatorUI.cs`

## Phase 5: 씬·검증

- [ ] T008 콘솔 0건, SurvivalConfig 값 입력
- [ ] T009 씬: Player에 SurvivalStats, `GameSystems` 오브젝트(GameOverController·DebugTimeScale), HUD에 바 4개·배속 표시·게임 오버 화면, EventSystem
- [ ] T010 `execute_code`로 1초 변화·피해 합산·회복·게임 오버·다시 하기·배속 측정, 화면 캡처
- [ ] T011 HANDOFF 갱신, 플레이 테스트 절차, 커밋
