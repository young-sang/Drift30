# Implementation Plan: INV-02

**Branch**: `inv-02-hold-tool` | **Date**: 2026-11-20 | **Spec**: [spec.md](spec.md)

- 데이터: `EquipSlot` 열거형, `ItemData.equipSlot`, `InventoryConfig`에 전용 칸 간격·이름·빈 칸 글자 색과 묶음 폭 계산. `Item_StoneAxe`·`Item_Pickaxe` = Hand.
- 로직: `Inventory.TakeOne(index)`·`TryPutAt(index, item)`(빈 칸에만). `PlayerEquipment`(Player): 칸마다 ItemData 하나. `TryEquipFromInventory(index)`: 동작 중이면 무시 → 칸 아이템의 EquipSlot 확인 → 인벤토리에서 하나 빼고, 원래 든 것이 있으면 그 칸에 넣고, 새 것을 손에. `TryUnequip(slot)`: 인벤토리에 넣을 수 없으면 `Full`.
- `PlayerToolCarry`: `equippedTool` 필드 제거, `PlayerEquipment`의 손 칸 `ToolKind`를 읽음.
- UI: `InventoryBarUI` 칸에 우클릭 수신(정해진 칸 번호 전달), 묶음 가운데 정렬을 위해 왼쪽으로 밀기. `EquipmentBarUI`(HUD/EquipmentBar) 4칸, 빈 칸은 흐린 이름, 우클릭 → 내려놓기, 바뀌면 깜빡임.

| 원칙 | 결과 |
| --- | --- |
| II 수치는 SO | ✅ InventoryConfig |
| III 로직은 신호, UI는 구독·입력 전달만 | ✅ |
| 참조는 SerializeField | ✅ |
