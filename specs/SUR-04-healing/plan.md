# SUR-04 plan

- `ItemData`: `healthRestore` 필드, `HealthRestore`·`IsHealing`. `IsFood`(배고픔)는 그대로.
- `SurvivalStats`: `Heal(float)`(죽었거나 0 이하면 무시), `IsHealthFull`.
- `HeldItem`: `UseOnPlayer()` = 먹을 수 있으면 `EatOne()`, 아니면 `HealOne()`. `HealOne()`은 체력이 가득이면 `HealRefused` event만 내고 줄이지 않는다. 감으면 `Healed(ItemData, float)` event.
- `HeldItemCursorUI`: 플레이어 클릭을 `held.EatOne()` → `held.UseOnPlayer()`.
- `SurvivalConfig`: `healedText` "좀 낫네.", `healthFullText` "다친 데가 없어.".
- `FloatingMessageUI`: `Healed`·`HealRefused`를 구독해 `Reply`로 띄운다(장면 참조는 이미 있는 `held`·`survivalConfig` 그대로 — 씬 수정 없음).
- 에셋(MCP): `Data/Items/Item_Bandage.asset`(아이콘 임시 = 밧줄 그림), `Data/Recipes/Recipe_Bandage.asset`(마른 풀 3 → 1), `CraftingConfig.handRecipes`에 추가, `SaveCatalog` 자동 등록 확인.
- 확인: 콘솔 0건, 플레이 모드 상태 값으로 수용 기준 2~5, 제작 목록 1920×1080·홀수 창 캡처.
