# Feature Specification: SUR-01 생존 수치

**Feature Branch**: `sur-01-survival-stats` | **Created**: 2026-11-20 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/SUR-01-survival-stats.md` (2026-11-20 확정)

## User Scenarios & Testing
1. 오른쪽 위 둥근 게이지 2개(배고픔·체력). 배고픔 초당 -0.125, 0이면 체력 초당 -1, 배고픔 50 이상이면 체력 초당 +0.1. 20 이하면 0.5초마다 빨갛게 깜빡임.
2. 체력 0 → 시간 멈춤·조작 막힘, "쓰러졌다"·버틴 시간·[다시 하기](클릭·Enter) → 씬 처음부터.
3. F1·F2·F3 = 1·5·20배, 1배가 아니면 "×5"·"×20".

## Requirements
- **FR-001**: `SurvivalConfig`(감소·피해·회복·기준·배율), `SurvivalStats`(Hunger·Health, `Changed`·`Died`).
- **FR-002**: `GameSpeed`(F1~F3 → Time.timeScale, `Changed`), `GameOverController`(Died → 멈춤·조작 끄기, `Restart`).
- **FR-003**: `SurvivalGaugesUI`(코드로 만든 원, Filled Radial), `GameOverUI`, `GameSpeedUI` 표시.
- **FR-004**: 음식·갈증·체온·저장은 하지 않는다.

## Success Criteria
- 세부 기획서 7장 수용 기준 3개, 콘솔 0건.
