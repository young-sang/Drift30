# SUR-02 plan

| 파일 | 역할 |
| --- | --- |
| `Survival/DarknessDanger.cs` (새) | 밤 + 불빛 밖 판정, 유예 시간, `InDanger`·`DangerChanged` 알림. 체력은 건드리지 않음 |
| `Survival/SurvivalStats.cs` | `darkness.InDanger`면 어둠 피해 더하고 회복 멈춤 |
| `Data/SurvivalConfig.cs` | darknessDamage 0.5, darknessGrace 3, darknessMultiplier 1, 테두리 색·깜빡임 |
| `UI/DarknessWarningUI.cs` (새) | 붉은 가장자리 그림(코드로 생성)을 화면 전체에, InDanger 동안 깜빡임 |
| `UI/UiShapes.cs` | 가장자리 그림(`Vignette`) 추가 |
| `TimeConfig.asset` | nightBrightness 0.08 |
| Island 씬 | Player에 DarknessDanger, HUD에 DarknessWarning(밤 덮개 바로 위, 게이지 아래) |

판정은 XZ 평면 거리 ≤ `NightLight.Radius`(밝은 원). 1칸 = 1유닛. 저장할 상태 없음(유예는 불러온 뒤 다시 잼).
