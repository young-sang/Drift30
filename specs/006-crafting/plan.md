# Implementation Plan: 006 제작 시스템

**Branch**: `006-crafting` | **Date**: 2026-11-02 | **Spec**: [spec.md](spec.md)

## Summary

- `RecipeData` SO 11개와 순서를 가진 `Crafter`(Player)가 제작 가능 여부(재료·조건·자리)를 판단하고 `Inventory.TryExchange`로 재료 빼기와 결과 넣기를 한 번에 한다.
- `Inventory`는 칸 배열 사본에서 빼기·넣기를 시험해 성공할 때만 반영한다(전부 아니면 없음). 칸에 `Charges`(물병 횟수)를 더한다.
- `ItemData`에 종류(GAME_SPEC 5-7)와 물 담기(최대 횟수·1회 갈증)를 더한다. `ItemConsumer`가 물병 마시기를, `ResourceGatherer`가 샘에서 물병 채우기를 한다.
- UI: 가방 창과 제작 창을 한 부모(`BagAndCrafting`, 가로 배치)로 묶어 Tab 하나로 연다. `CraftingWindowUI`가 줄(`RecipeRowUI`) 11개를 만들고 가방이 바뀔 때마다 갱신한다.
- `DebugStartingTools`와 `GatheringConfig`의 디버그 도구 필드를 지운다.

## Constitution Check

| 원칙 | 확인 | 결과 |
| --- | --- | --- |
| I | 제작법은 GAME_SPEC 5-3. 곡괭이 재료·물병 채우기 규칙·스택은 세부 기획서 결정 | ✅ |
| II | 재료·결과는 `RecipeData`, 스택·회복·물병 횟수는 `ItemData` | ✅ |
| III | 제작 판단(`Crafter`) / 가방 교환(`Inventory`) / 줄 표시(`RecipeRowUI`) / 목록(`CraftingWindowUI`) 분리, UI는 event 구독 | ✅ |
| IV | 모닥불 근처 여부는 `Crafter.IsNearCampfire`를 007이 바꾸는 속성으로 연다 | ✅ |
| V·VI | 삭제(`DebugStartingTools`)는 확정 기획서에 명시. 콘솔 확인, 연속 진행 | ✅ |

## Project Structure

```text
Unity/Assets/Scripts/
  Data/ItemData.cs            # + kind, maxCharges, chargeThirstRestore
  Data/RecipeData.cs          # 새
  Data/GatheringConfig.cs     # - 디버그 도구 필드
  Inventory/Inventory.cs      # + Slot.Charges, TryExchange, SetCharges, 물병 찾기
  Inventory/Crafter.cs        # 새: 제작법 목록, CanCraft, TryCraft, Crafted·CraftFailed
  Inventory/ItemConsumer.cs   # + 물병 마시기
  Inventory/DebugStartingTools.cs  # 삭제
  Gathering/ResourceGatherer.cs    # + 샘에서 물병 채우기, BottleFilled
  UI/ItemEffectText.cs        # + 물병 설명
  UI/InventorySlotUI.cs       # + 물병 남은 횟수 표시
  UI/RecipeRowUI.cs           # 새
  UI/CraftingWindowUI.cs      # 새
  UI/FloatingTextUI.cs        # + Crafted·CraftFailed·BottleFilled
Unity/Assets/Data/Items/      # + 9개 (밧줄·물병·횃불·붕대·모닥불·구운 열매·빗물받이·거처·구조 봉화)
Unity/Assets/Data/Recipes/    # 11개
Unity/Assets/Art/Sprites/Items/  # + 아이콘 9개
```

## Complexity Tracking

없음.
