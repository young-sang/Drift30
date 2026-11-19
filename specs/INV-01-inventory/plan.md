# Implementation Plan: INV-01 인벤토리

**Branch**: `inv-01-inventory` | **Date**: 2026-11-19 | **Spec**: [spec.md](spec.md)

## Summary

- 데이터: `InventoryConfig`(Data/InventoryConfig.asset), `ItemData.icon`·`maxStack`. 통나무·돌 그림을 새 그림(`Drift30_Log`·`Drift30_StoneChunk`)으로 교체.
- 로직: `Inventory`(Player) — 칸 = (ItemData, 개수), `CanAdd`/`TryAdd`(전부 들어갈 때만), `Changed(int 칸)`. `WorldItem`은 켜질 때 정적 목록에 등록(FindObjectOfType 없이 가까운 것 찾기), `Count`. `PlayerPickup` — 가장 가까운 `WorldItem`(1.2칸)을 넣고 없앰, 못 넣으면 `Full`. `PlayerToolUse.Update`는 `pickup.TryPickupNearest()`가 참이면 휘두르지 않는다.
- UI: Screen Space Overlay Canvas(1920×1080 기준 CanvasScaler) `HUD` → `InventoryBar`(아래 가운데, 12칸 HorizontalLayout) 칸마다 테두리·아이콘·개수(legacy Text, 한글 OS 대체 글꼴). `FloatingMessageUI`가 `PlayerPickup.Full`을 받아 플레이어 머리 위 화면 좌표에 1.2초 띄움.
- 임시 칸 그림: 반투명 어두운 바탕 + 진한 갈색 테두리(Unity 기본 UI 스프라이트). 칸 그림이 오면 교체.

## Constitution Check

| 원칙 | 결과 |
| --- | --- |
| II 수치는 `InventoryConfig`·`ItemData` | ✅ |
| III 로직(Inventory·PlayerPickup)은 event, UI는 구독만 | ✅ |
