# Implementation Plan: SUR-01

**Branch**: `sur-01-survival-stats` | **Date**: 2026-11-20 | **Spec**: [spec.md](spec.md)

- 데이터: `Data/SurvivalConfig`(max 100, hungerDecay 0.125, starveDamage 1, healthRegen 0.1, regenThreshold 50, warning 20, blink 0.5, hungerMultiplier·damageMultiplier·regenMultiplier 1, 게이지 지름·간격·여백·색, 빨리 감기 배속 1·5·20).
- 로직(Survival/): `SurvivalStats`(Player, Time.deltaTime이라 빨리 감기에 따라감), `GameSpeed`(Keyboard F1~F3, 게임 오버 중에는 무시), `GameOverController`(Died → timeScale 0, 조작 컴포넌트 끄기, 버틴 시간 = Time.timeSinceLevelLoad, Restart = 씬 다시 불러오기 + timeScale 1).
- UI: `SurvivalGaugesUI`(오른쪽 위, 원 그림을 코드로 만듦, 숫자·이름, 깜빡임은 unscaled), `GameSpeedUI`는 게이지 UI가 함께 그림, `GameOverUI`(전체 어둡게 덮는 판이 아래 UI 클릭을 막음, Enter).
- 씬: Player에 SurvivalStats, `Systems`(GameSpeed·GameOverController), HUD에 SurvivalGauges·GameOver.
