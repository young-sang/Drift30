# Data Model: 003 인벤토리·UI

## ItemData (SO, 필드 추가)

| 필드 | 형 | 값 |
| --- | --- | --- |
| maxStack | int (≥1) | 자원 6종 20, 돌도끼·곡괭이 1 |
| icon | Sprite | `Art/Sprites/Items/Icon_*.png` |

## InventoryConfig (SO, 1개)

| 필드 | 기본값 | 근거 |
| --- | --- | --- |
| slotCount | 12 | Q1 |
| columns | 4 | Q4-2 |
| slotSize | 80 (1080p 픽셀) | 기획서 4장 |
| slotSpacing | 8 | 기획서 4장 |
| flashDuration | 0.3초 | 기획서 4장 |
| inventoryFullText | "가방이 가득 찼다" | 기획서 5장 |

## Inventory (런타임)

- 칸 배열 `Slot { ItemData Item; int Count; }` × slotCount
- `CanAdd(item, amount)`, `TryAdd(item, amount)` → bool (전부 아니면 없음), `Has(item)`, `GetCount(item)`, `GetSlot(index)`
- event `SlotChanged(int index)`

## ResourceGatherer event (변경)

- `Gathered(ItemData, int)`, `ToolMissing(ResourceNodeData)`, **`InventoryFull(ItemData)`** 추가
