# Implementation Plan: SYS-01 끝없는 생존 전환

**Branch**: `sys-01-endless-survival` | **Date**: 2026-11-19 | **Spec**: [spec.md](spec.md)

## Summary

- **시간**: `TimeManager.Advance`에서 마지막 날 분기(`Day >= SurvivalDays`)를 지우고 `FinalNightEnded`·`IsFinished`를 없앤다. `SurvivalConfig.survivalDays`와 접근자를 지운다.
- **결말 제거**: 스크립트 `EndingController`·`RescueCutscene`·`EndingUI`·`RescueBeacon`을 지운다. `TimeScaleIndicatorUI`에서 `EndingController` 참조·구독을 지운다. 주석에 남은 "결말·30일" 설명을 고친다(`GameSaver`, `TitleScreen`, `GameOverController`).
- **봉화 제거**: `PlaceablesConfig`의 봉화 필드를 지운다. 에셋 `Item_RescueBeacon`, `Recipe_11_RescueBeacon`, 프리팹 `RescueBeacon`, 그림 4장을 지운다. `SaveConfig.items`와 씬의 제작 목록에서 빈 칸이 남지 않게 뺀다.
- **화면**: `GameOverUI`에서 `dayLabel`·`dayFormat`을 지우고 씬의 날수 Text 오브젝트를 지운다. 시작 화면 제목 Text를 "표류"로 바꾼다.
- **씬(MCP)**: `EndingController`·`RescueCutscene` 컴포넌트(또는 오브젝트), 결말 창, 구조선 오브젝트를 지우고 Missing Script가 없는지 확인한다.

## Constitution Check

| 원칙 | 확인 | 결과 |
| --- | --- | --- |
| I | GAME_SPEC 1·5-1·5-3·5-6(2026-11-19 사용자 결정)을 따름. 🆕는 세부 기획서에서 확정 | ✅ |
| II | 새 수치 없음. 쓰지 않는 값은 지움 | ✅ |
| III | 로직·UI 분리 유지(게임 오버 event → UI) | ✅ |
| IV | `DayStarted`·`NightStarted` event와 배율 값은 그대로. 난이도는 SurvivalConfig 교체로 그대로 | ✅ |
| V·VI | 콘솔 확인, 확정 뒤 연속 진행. 삭제는 Q1에서 사용자 승인 | ✅ |

## Complexity Tracking

없음.
