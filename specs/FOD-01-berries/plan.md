# Implementation Plan: FOD-01

**Branch**: `fod-01-berries` | **Date**: 2026-11-20 | **Spec**: [spec.md](spec.md)

- 데이터: `ItemData.hungerRestore`(0이면 못 먹음), `HandHarvestData.regrows`, `Item_Berry`(임시 그림 `Temp_Berry.png`를 코드로 만듦, 최대 20, 배고픔 12), `Node_BerryBush`(열매 2, 다시 안 열림, 임시로 건초 그림 + 초록 빛), `SurvivalConfig.ateFormat`.
- 로직: `HeldItem`(Inventory/) — 칸 번호 기억, PickUp/PlaceAt/ReturnToOrigin/DropAll/EatOne. 먹기는 `SurvivalStats.AddHunger`. `Crafter`는 재료 수에 커서 몫을 더하고, 만들 때 커서에 든 재료를 먼저 인벤토리로 되돌린다.
- UI: `HeldItemCursorUI` — 커서 아이콘, 화면 UI가 아닌 곳 왼쪽 클릭이면 플레이어 그림 범위(SpriteRenderer.bounds와 광선)면 먹기, 아니면 버리기. UI 밖 우클릭은 되돌리기. `InventoryBarUI` 왼쪽 클릭 = 들기/놓기, 들고 있을 때 우클릭 = 되돌리기(들기 대신), 들고 있을 때 끌기 안 함. `EquipmentBarUI` 들고 있을 때 우클릭 = 되돌리기.
- 씬: 열매 덤불 1곳, Player에 HeldItem, HUD에 커서 UI, 참조 연결.
