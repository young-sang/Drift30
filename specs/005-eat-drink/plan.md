# Implementation Plan: 005 먹기·마시기·샘물

**Branch**: `005-eat-drink` | **Date**: 2026-11-02 | **Spec**: [spec.md](spec.md)

## Summary

- `ItemData`에 회복량 3개, `SurvivalStats.Restore(StatType, amount)`, `Inventory.RemoveFromSlot(index, count)`를 더한다.
- `ItemConsumer`(Player)가 칸 번호를 받아 먹기를 처리하고 `Consumed` event를 낸다.
- 가방 칸은 `IPointerClickHandler`·`IPointerEnter/ExitHandler`로 클릭·마우스 올림을 `InventoryWindowUI`에 알리고, 창이 `ItemConsumer.Consume`과 설명 글자를 처리한다.
- 샘물은 E 대상이 되어야 하므로 채집 대상을 `Interactable`(추상 기반: 거리, 가능 여부, E 표시 위치 — 연못은 플레이어 쪽 가장자리)로 일반화한다. `ResourceNode`와 새 `WaterSource`가 이를 상속하고, `ResourceGatherer`가 대상 종류에 따라 채집 또는 마시기를 한다(`Drank` event).
- 떠오르는 글자는 `Consumed`·`Drank`를 구독한다. 효과 문장은 `ItemEffectText`(정적 도우미)가 만든다.

## Technical Context

C# (Unity 6000.6.7f1), uGUI 이벤트 시스템(004에서 추가한 `EventSystem`) + HUD `GraphicRaycaster`, Input System. 테스트는 `execute_code` 직접 실행 + 화면 캡처 + 플레이 테스트.

## Constitution Check

| 원칙 | 확인 | 결과 |
| --- | --- | --- |
| I | 회복량은 GAME_SPEC 5-4와 같음. 가득이어도 먹기, 클릭 먹기, 샘물 1곳은 세부 기획서 결정 | ✅ |
| II | 회복량은 `ItemData`, 한 모금 양은 `SurvivalConfig`, 감지 반경은 기존 `GatheringConfig` | ✅ |
| III | 먹기 로직(`ItemConsumer`) / 칸 입력(`InventorySlotUI`) / 창(`InventoryWindowUI`) / 샘물(`WaterSource`) 분리, UI는 event 구독 | ✅ |
| IV | 가뭄(011)은 `WaterSource.IsAvailable`을 끄는 것으로 붙일 수 있다 | ✅ |
| V·VI | 콘솔 확인, 확정 뒤 연속 진행 | ✅ |

## Project Structure

```text
Unity/Assets/Scripts/
  Data/ItemData.cs                 # + hungerRestore, thirstRestore, healthRestore
  Data/SurvivalConfig.cs           # + springSipThirst (25)
  Gathering/Interactable.cs        # 새: 추상 기반 (DistanceTo, IsAvailable, GetPromptAnchor)
  Gathering/ResourceNode.cs        # Interactable 상속
  Gathering/WaterSource.cs         # 새: 연못 영역, 가장자리까지 거리
  Gathering/ResourceGatherer.cs    # 대상 Interactable, 샘물이면 마시기, Drank event
  Survival/SurvivalStats.cs        # + Restore
  Inventory/Inventory.cs           # + RemoveFromSlot
  Inventory/ItemConsumer.cs        # 새: 칸 먹기, Consumed event
  UI/ItemEffectText.cs             # 새: "+12 배고픔 +20 갈증" 문장
  UI/InventorySlotUI.cs            # + 클릭·마우스 올림 알림
  UI/InventoryWindowUI.cs          # + 먹기 호출, 설명 글자
  UI/GatherPromptUI.cs             # 대상 Interactable
  UI/FloatingTextUI.cs             # + Consumed·Drank
Unity/Assets/Scenes/Island.unity   # Spring 오브젝트(연못 위 트리거), Player에 ItemConsumer, 창에 설명 글자, HUD GraphicRaycaster
```

## Complexity Tracking

없음.
