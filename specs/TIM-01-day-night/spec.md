# Feature Specification: TIM-01 낮과 밤

**Feature Branch**: `tim-01-day-night` (`fod-01-berry-art` 위에서 시작) | **Created**: 2026-11-20 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/TIM-01-day-night.md` (2026-11-20 확정)

## User Scenarios & Testing
1. 1일째 새벽에서 시작, 새벽 40·낮 240·해질녘 60·밤 140초(빨리 감기를 따름). 새벽마다 날짜 +1.
2. 밝기 새벽 0.3→1, 낮 1, 해질녘 1→0.15, 밤 0.15. 땅·그림만 어둡고 UI는 밝다.
3. 오른쪽 위 시계(시간대 색 고리·바늘·날짜) + 게이지. 새벽 "N일째", 해질녘 "해가 진다"(2초).
4. 게임 오버 "N일째에 쓰러졌다".

## Requirements
- **FR-001**: `TimeConfig`(구간·밝기·색·배율·문구·시계), `TimeManager`(`DayStarted(int)`·`PhaseStarted(Phase)`·`DuskStarted`·`NightStarted`).
- **FR-002**: `NightOverlayUI`(HUD 아래 화면 덮개), `DayClockUI`, `DayBannerUI`, `GameOverUI` 날짜.
- **FR-003**: 체온·모닥불 빛·저장은 하지 않는다.

## Success Criteria
- 세부 기획서 7장 수용 기준 5개, 콘솔 0건.
