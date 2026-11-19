# Implementation Plan: CRF-01

**Branch**: `crf-01-crafting` | **Date**: 2026-11-20 | **Spec**: [spec.md](spec.md)

- 데이터: `Data/Recipes/Recipe_StoneAxe`·`Recipe_Pickaxe`, `Data/CraftingConfig`, `Item_StoneAxe`·`Item_Pickaxe`(그림 `Drift30_StoneAxe`·`Drift30_Pickaxe`, 최대 1).
- 로직: `Inventory`에 개수 세기·빼기(뒤 칸부터). `Crafter`(Player): 재료 확인 → 빼고 결과 넣기, 결과가 안 들어가면 재료를 되돌리고 `Full`.
- UI: `HUD/CraftingPanel`(왼쪽 가운데) 줄마다 아이콘·이름·재료(아이콘+가진/필요)·[만들기] 버튼. `Inventory.Changed`로 다시 그림. `FloatingMessageUI`가 `Crafter.Crafted`("+1 돌도끼")·`Full`도 받음. `EventSystem` + `InputSystemUIInputModule`(기본 UI 동작).

| 원칙 | 결과 |
| --- | --- |
| II 수치·제작법은 SO | ✅ |
| III 로직은 신호, UI는 구독·버튼만 | ✅ |
