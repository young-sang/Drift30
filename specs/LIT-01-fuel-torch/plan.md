# LIT-01 plan

| 파일 | 역할 |
| --- | --- |
| `Inventory/Inventory.cs` | `Slot.Used`(닳은 초), 한 개를 칸째로 꺼내기·넣기(`TakeOneSlot`·`TryPutSlotAt`·`TryAddSlot`) |
| `Inventory/PlayerEquipment.cs` | 칸을 `Inventory.Slot`으로 저장, `GetUsed`·`AddUsed`·`BurnOutHand` |
| `Inventory/HeldItem.cs`, `ItemDropper.cs`, `World/WorldItem.cs`, `Player/PlayerPickup.cs` | 커서·땅·줍기에서 Used 유지 |
| `Data/ItemData.cs` | `burnSeconds` (들고 있으면 닳는 시간) |
| `Data/TorchData.cs` (새), `Player/TorchBurner.cs` (새) | 손에 든 횃불 닳기·빛(플레이어 `NightLight`) |
| `Player/PlayerToolCarry.cs` | `Tool.Torch` 그림 |
| `Data/CampfireData.cs`, `World/Campfire.cs` | 연료·최대·줄어듦·다 타면 재 떨구고 사라짐 |
| `Player/CampfireFueler.cs` (새) | 커서 든 채 모닥불 클릭 → 걸어가서 넣기, `Fueled`·`Failed` |
| `UI/HeldItemCursorUI.cs` | 모닥불 클릭을 버리기보다 먼저 연료 넣기로 |
| `UI/InventoryBarUI.cs`·`EquipmentBarUI.cs` | 남은 시간 막대 |
| `UI/FloatingMessageUI.cs` | "+120초" |
| `Save/*` | 칸·땅 아이템 Used 저장 |
| 데이터 | `Item_Torch`·`Item_Ash`, `Recipe_Torch`, TorchData, SaveCatalog |
