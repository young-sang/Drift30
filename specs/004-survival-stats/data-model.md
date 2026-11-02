# Data Model: 004 생존 수치·게임 오버

## SurvivalConfig (기존 에셋에 추가)

| 필드 | 값 | 근거 |
| --- | --- | --- |
| maxValue | 100 | GAME_SPEC 5-1 |
| hungerDecayPerSecond | 0.125 | 5-4 |
| thirstDecayPerSecond | 0.175 | 5-4 |
| temperatureDayGainPerSecond | 0.5 | 5-4 |
| temperatureNightLossPerSecond | 0.8 | 5-4 |
| zeroStatDamagePerSecond | 1 | 5-4 |
| healthRegenPerSecond | 0.1 | 5-4 |
| healthRegenThreshold | 50 | 5-4 |
| warningThreshold | 20 | 5-4 |
| warningFlashInterval | 0.5초 | 세부 기획서 004 |
| hungerMultiplier, thirstMultiplier, temperatureMultiplier, healthRegenMultiplier | 1.0 | 6장 |
| debugTimeScales | [1, 5, 20] | 5-1 |

## SurvivalStats (런타임, Player)

- `Health`, `Hunger`, `Thirst`, `Temperature` (0~maxValue), `IsNight`(기본 false), `ElapsedSeconds`, `IsDead`
- `GetValue(StatType)`; event `Changed`, `Died`

## StatType

`Health`, `Hunger`, `Thirst`, `Temperature`
