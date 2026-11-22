# UX-01 plan

- 말하기: `FloatingMessageUI`(씬 연결 유지)를 말 대기열로 바꾼다. `Say(text, interrupt)`. 수치는 새 SO `SpeechConfig`(기본·글자당·최대 시간, 떠오름, 흐려짐, 대기 수).
- 처음 얻음: 로직 `FirstFindTracker`(플레이어)가 `PlayerPickup.PickedUp`·`Crafter.Crafted`를 구독해 id 집합을 기억하고 `FirstFound(ItemData)`를 알린다. 말은 `ItemData.firstFindLine`. 저장은 `SaveData.FoundItems`(옛 저장은 빈 목록).
- 대상 밝히기: `PlayerPickup.PeekTarget()`·`PlayerToolUse.PeekTarget()`로 지금 고를 대상을 계산만 하고, `InteractionHighlighter`가 그 대상 SpriteRenderer들에 MaterialPropertyBlock `_Color` 1.3배를 건다(Sprites-Default의 _Color 곱). 밝기는 줍기 거리와 함께 `InventoryConfig.highlightBrightness`에 둔다.
- 이름: `ItemNameTooltipUI`(라벨 하나) + 칸마다 `SlotHover`(마우스 들어옴·나감). Inventory/EquipmentBarUI가 칸을 만들 때 붙인다.
- 글꼴: 각 UI의 `font` 필드와 씬의 Text에 Logbook/PenJournal 지정, 말 라벨에 Outline.
- 문구: 각 SO 값 교체, `CraftingConfig.craftedManyFormat` 추가.
