# Implementation Plan: 004 생존 수치·게임 오버

**Branch**: `004-survival-stats` | **Date**: 2026-11-02 | **Spec**: [spec.md](spec.md)

## Summary

`SurvivalConfig`에 생존 수치 값을 더하고, 플레이어의 `SurvivalStats`가 매 프레임(스케일된 시간) 수치를 바꿔 `Changed`·`Died`
event를 낸다. `GameOverController`가 `Died`를 받아 `Time.timeScale = 0`, 지정한 조작 컴포넌트를 끄고 `GameOverUI`를 연다.
다시 하기는 배속을 1로 돌리고 활성 씬을 다시 불러온다. `StatBarUI` 4개가 `Changed`를 구독해 바와 경고 깜빡임을 그린다.
`DebugTimeScale`이 F1~F3으로 `Time.timeScale`을 바꾸고 `TimeScaleIndicatorUI`가 "×N"을 보인다.

## Technical Context

**Language/Version**: C# (Unity 6000.6.7f1) · **Dependencies**: URP 2D, Input System 1.20.1, uGUI 2.0 · **Storage**: N/A

**Testing**: 플레이 테스트 + 콘솔 0건 + `execute_code`로 수치 변화·게임 오버·다시 하기 측정, 화면 캡처(일시 정지 → Step → Game 뷰 캡처)

**Constraints**: 수치는 SO, `[SerializeField] private` 참조, `FindObjectOfType` 금지, Input System만(디버그 키·Enter도 입력 동작으로)

## Constitution Check

| 원칙 | 확인 | 결과 |
| --- | --- | --- |
| I. 기획서가 근거 | 수치·규칙은 GAME_SPEC 5-4·5-6과 같음. 디버그 배속(5-1)은 008에서 앞당긴 것으로 세부 기획서에 기록 | ✅ |
| II. 수치는 데이터 에셋에 | 모든 수치·배율·배속 목록은 `SurvivalConfig` | ✅ |
| III. 단순하고 분리된 구조 | 수치 계산 / 게임 오버 처리 / 배속 / 바 표시 / 게임 오버 화면 / 배속 표시를 나눔. UI는 event 구독 | ✅ |
| IV. 확장 대비 | 배율 4개를 SurvivalConfig에, 밤 여부는 외부(008 TimeManager)가 바꾸는 속성. 난이도는 SurvivalConfig 교체 | ✅ |
| V. MCP 작업 규율 | 콘솔 확인, 씬 저장·변경 목록 보고 | ✅ |
| VI. AI 역할과 승인 | 확정 뒤 연속 진행 | ✅ |

## Project Structure

```text
Unity/Assets/
  Scripts/
    Data/SurvivalConfig.cs           # + 생존 수치·배율·경고·디버그 배속
    Survival/SurvivalStats.cs        # 새: 수치 4개 계산, Changed·Died
    Survival/GameOverController.cs   # 새: 시간 멈춤, 조작 끄기, 다시 시작
    Survival/DebugTimeScale.cs       # 새: F1~F3 배속
    UI/StatBarUI.cs                  # 새: 바 하나(채움·경고 깜빡임)
    UI/GameOverUI.cs                 # 새: 게임 오버 화면, 버튼·Enter
    UI/TimeScaleIndicatorUI.cs       # 새: "×N" 표시
  Settings/InputSystem_Actions.inputactions  # Player/DebugSpeed1~3 (F1~F3), UI/Submit(Enter)은 기존 사용
  Scenes/Island.unity                # Player: SurvivalStats, GameSystems: GameOverController·DebugTimeScale, HUD: 바·게임 오버·배속 표시, EventSystem
```

## Complexity Tracking

없음.
