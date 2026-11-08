# Implementation Plan: 007 설치물(모닥불·거처·빗물받이)

**Branch**: `007-placeables` | **Date**: 2026-11-08 | **Spec**: [spec.md](spec.md)

## Summary

- `ItemData`에 설치 프리팹·칸 크기(GAME_SPEC 5-7)를 더하고, 수치는 새 `PlaceablesConfig` SO에 둔다.
- `PlacementController`(Player)가 놓기 모드를 맡는다: UI/Point로 마우스 칸을 구하고, 타일맵(땅·모래·바다)과 `Physics2D.OverlapBox`로 놓을 수 있는지 판단해 `PreviewChanged` event를 낸다. UI/Click으로 놓고, UI/RightClick·UI/Cancel(Esc)로 취소한다. 미리보기 그림은 `PlacementPreview`가 그린다.
- 설치물: `Campfire`·`RainCollector`는 `Interactable`을 상속해 E 대상이 되고, `Shelter`는 2×2 트리거 영역. 공통으로 `GetPromptDetail()`(남은 시간·고인 양)을 E 표시에 붙인다.
- `EnvironmentSensor`(Player)가 매 프레임 불 붙은 모닥불 3칸 안·거처 안을 찾아 `SurvivalStats.IsNearFire/IsSheltered`와 `Crafter.IsNearCampfire`를 갱신한다.
- `SurvivalStats` 체온 규칙: 모닥불 근처 +2 → 아니면 밤(디버그 "늘 밤" 포함)에 거처 밖 -0.8×배율, 거처 안 0 → 낮 +0.5.
- `ResourceGatherer`의 E 처리에 모닥불(연료 넣기)·빗물받이(샘물 규칙) 분기를 더하고, 짧은 안내는 `Feedback(string)` event로 낸다.

## Constitution Check

| 원칙 | 확인 | 결과 |
| --- | --- | --- |
| I | 효과 수치는 GAME_SPEC 5-3·5-4. 놓기 방식·거처 크기·꺼진 모닥불·빗물받이 규칙·놓는 거리·연료 최대는 세부 기획서 결정 | ✅ |
| II | 수치는 `PlaceablesConfig`·`SurvivalConfig`(늘 밤)·`ItemData`(프리팹·크기) | ✅ |
| III | 놓기 판단 / 미리보기 / 각 설치물 / 주변 감지 / 체온 계산 분리. UI는 event·상태 읽기 | ✅ |
| IV | 밤 여부는 008 TimeManager가 `SurvivalStats.IsNight`로, 모닥불 꺼짐(폭풍)은 `Campfire.Extinguish`로 붙일 수 있게 연다 | ✅ |
| V·VI | 콘솔 확인, 확정 뒤 연속 진행 | ✅ |

## Project Structure

```text
Unity/Assets/Scripts/
  Data/ItemData.cs                 # + placeablePrefab, footprint
  Data/PlaceablesConfig.cs         # 새
  Data/SurvivalConfig.cs           # + debugAlwaysNight
  Placement/PlacementController.cs # 새: 놓기 모드
  Placement/PlacementPreview.cs    # 새: 미리보기 그림
  Placement/Campfire.cs            # 새 (Interactable)
  Placement/CampfireVisual.cs      # 새: 불꽃 깜빡임·꺼짐 그림·빛
  Placement/RainCollector.cs       # 새 (Interactable)
  Placement/Shelter.cs             # 새
  Survival/EnvironmentSensor.cs    # 새
  Survival/SurvivalStats.cs        # 체온 규칙
  Gathering/Interactable.cs        # + GetPromptDetail
  Gathering/ResourceGatherer.cs    # + 모닥불·빗물받이, Feedback
  UI/GatherPromptUI.cs             # + 상세 글자
  UI/InventoryWindowUI.cs          # 설치물 클릭 → 놓기
  UI/FloatingTextUI.cs             # + Feedback
Unity/Assets/Prefabs/Placeables/   # Campfire, RainCollector, Shelter
Unity/Assets/Art/Sprites/Placeables/
```

## Complexity Tracking

없음.
