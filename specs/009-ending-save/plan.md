# Implementation Plan: 009 구조 봉화·엔딩·저장

**Branch**: `009-ending-save` | **Date**: 2026-11-09 | **Spec**: [spec.md](spec.md)

## Summary

- **봉화**: `ItemData.requiresBeach`를 더하고 `PlacementController.CanPlace`가 봉화면 해변 칸만 허용한다. 프리팹 `RescueBeacon`(2×2, 불꽃 그림 2장, Light2D 반경 5, `RescueBeacon : Interactable` — 상세 글자 "구조 봉화").
- **설치물 이름표**: 모든 설치물 프리팹에 `Placeable`(어떤 ItemData인지)을 붙여 저장·결말 판정이 놓인 것을 알아본다.
- **마지막 날**: `SurvivalConfig.survivalDays = 30`. `TimeManager.Advance`는 마지막 날 밤이 끝나면 멈추고 `FinalNightEnded`를 낸다. `SkipToNextPhase()`(F4)와 `LoadElapsed()`(불러오기)를 연다.
- **결말**: `EndingController`(GameSystems)가 `FinalNightEnded`를 받아 봉화를 찾고, 조작을 끄고 timeScale 0, 구조면 `RescueCutscene`(카메라 이동·배 그림, unscaled 시간)을 돌린 뒤 `Ended(EndingType, days, crafts)`를 낸다. 저장을 지운다. `EndingUI`가 결과 창을 그린다.
- **저장**: `SaveData`(직렬화 클래스), `SaveFile`(JsonUtility + `Application.persistentDataPath`), `SaveConfig` SO(파일 이름·아이템 목록·문구). `GameSaver`(GameSystems)가 `DayStarted`(2일째부터)에 상태를 모아 쓰고 `Saved` event, `Load()`로 각 컴포넌트에 되돌린다. 각 컴포넌트는 상태를 넣는 메서드만 연다: `SurvivalStats.SetValues`, `Inventory.SetSlots`, `ResourceNode.LoadState`, `ResourceRespawner.LoadState`, `Campfire.SetFuel`, `RainCollector.LoadState`, `TorchHolder.LoadState`, `Crafter.CraftCount/SetCraftCount`.
- **시작 화면**: `TitleScreen`(HUD)이 시작 때 timeScale 0·조작 끄기, [새로 시작]/[이어하기]. 씬을 다시 불러온 뒤 바로 시작할 수 있게 `StartRequest`(static: 없음/새로/이어서)를 둔다. `GameOverUI`는 [마지막 새벽부터]/[처음부터]로 바꾼다.
- **표시**: `SaveIndicatorUI`("저장됨" 1초, unscaled), `DebugPhaseSkip`(F4, 입력 `Player/DebugSkipPhase`).

## Constitution Check

| 원칙 | 확인 | 결과 |
| --- | --- | --- |
| I | 봉화 재료·해변, 엔딩 3종, 새벽 저장은 GAME_SPEC. 크기·빛·연출·저장 범위·시작 화면은 세부 기획서 🆕 | ✅ |
| II | 수치는 `SurvivalConfig`(30일)·`SaveConfig`·`PlaceablesConfig`(봉화 빛·연출) | ✅ |
| III | 저장 수집/파일/불러오기, 결말 판정/연출/화면 분리. UI는 event 구독 | ✅ |
| IV | 결말 알림·저장 알림 event. 난이도(010)는 SurvivalConfig 교체로 그대로 | ✅ |
| V·VI | 콘솔 확인, 확정 뒤 연속 진행 | ✅ |

## Complexity Tracking

없음.
