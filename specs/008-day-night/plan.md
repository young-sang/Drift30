# Implementation Plan: 008 낮/밤·체온·쉬기

**Branch**: `008-day-night` | **Date**: 2026-11-08 | **Spec**: [spec.md](spec.md)

## Summary

- `SurvivalConfig`에 시간대 경계(새벽 끝 40·낮 끝 280·해질녘 끝 340)·밝기(0.3/1.0/0.15)·해질녘 체온 감소 0.4·쉬기(체력 +0.5, 배고픔 ×2)를 더한다.
- `TimeManager`(GameSystems)가 스케일된 시간으로 경과를 세고 `Day`·`Phase`·`PhaseRemaining01`·`Brightness`를 내며, `DayStarted(int)`·`PhaseChanged(DayPhase)`·`NightStarted` event를 낸다. 첫 알림은 Start에서 낸다(1일째 새벽).
- `DayNightLighting`(Global Light 2D)이 매 프레임 `Brightness`를 전역 조명 세기로 옮긴다.
- `SurvivalStats`는 `IsNight` 대신 `TimeManager.PhaseChanged`를 구독해 시간대를 들고, 체온 규칙에 해질녘을 더한다. `IsResting`이면 체력 +0.5(피해 중이면 없음)·배고픔 ×2. `ElapsedSeconds`는 없앤다.
- 쉬기: `Shelter`가 `Interactable`이 되어 E 대상이 된다(안에 있을 때만, 거리 0). `ShelterRest`(Player)가 쉬기를 켜고 끄며, 이동 입력·거처 밖·비활성화로 끝낸다. `ResourceGatherer`는 Shelter면 `ShelterRest.Toggle`.
- 횃불: `ItemData`에 들고 다니는 빛(초·반경)을 더하고, `TorchHolder`(Player, 자식 Point Light 2D)가 켜기·남은 시간·꺼짐을 맡는다. `InventoryWindowUI`는 빛 아이템을 클릭하면 `TorchHolder.TryLight`.
- UI: `DayClockUI`(오른쪽 위 글자·막대), `DayBannerUI`(가운데 2초, unscaled), `TorchTimerUI`(생존 바 아래), `RestOverlayUI`(쉬는 중 어둡게). `FloatingTextUI`는 `TorchHolder.Feedback` 구독. `GameOverController`는 `TimeManager.Day`를 쓴다. "×N" 표시는 아래로 내린다.

## Constitution Check

| 원칙 | 확인 | 결과 |
| --- | --- | --- |
| I | 시간대·밝기·체온·횃불 240은 GAME_SPEC 5-3·5-4·5-5(008 반영본). 반경 4·2초·쉬기 수치는 세부 기획서 🆕 | ✅ |
| II | 수치는 `SurvivalConfig`·`ItemData`. 문구는 UI 컴포넌트 필드 | ✅ |
| III | 시간 / 조명 / 체온 / 쉬기 / 횃불 / 표시 분리, UI는 event·상태 읽기 | ✅ |
| IV | 시간 이벤트 event, 체온 배율 유지 — 재난(011)이 구독·배율로 붙는다 | ✅ |
| V·VI | 콘솔 확인, 확정 뒤 연속 진행 | ✅ |

## Project Structure

```text
Unity/Assets/Scripts/
  Data/SurvivalConfig.cs          # + 시간대·밝기·해질녘·쉬기
  Data/ItemData.cs                # + carriedLightSeconds, carriedLightRadius
  DayNight/TimeManager.cs         # 새
  DayNight/DayNightLighting.cs    # 새
  DayNight/TorchHolder.cs         # 새
  Survival/ShelterRest.cs         # 새
  Survival/SurvivalStats.cs       # 시간대 구독, 해질녘, 쉬기
  Survival/GameOverController.cs  # 날짜 = TimeManager.Day
  Placement/Shelter.cs            # Interactable
  Gathering/ResourceGatherer.cs   # Shelter → 쉬기
  UI/DayClockUI.cs, DayBannerUI.cs, TorchTimerUI.cs, RestOverlayUI.cs  # 새
  UI/InventoryWindowUI.cs, FloatingTextUI.cs  # 횃불
```

## Complexity Tracking

없음.
