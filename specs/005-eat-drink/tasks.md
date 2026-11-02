# Tasks: 005 먹기·마시기·샘물

**Tests**: 자동 테스트 코드는 만들지 않는다(헌법). MCP 콘솔 확인과 `execute_code` 직접 실행. data-model은 plan의 구조에 포함(필드 추가뿐).

경로는 `Unity/Assets/` 기준.

## Phase 1: Foundational

- [x] T001 `ItemData` 회복량 3개, `SurvivalConfig.springSipThirst`, `SurvivalStats.Restore`, `Inventory.RemoveFromSlot`

## Phase 2: US1 — 먹기

- [x] T002 `Inventory/ItemConsumer.cs` — 칸 먹기, Consumed
- [x] T003 `UI/ItemEffectText.cs`, `InventorySlotUI` 클릭·마우스 올림, `InventoryWindowUI` 먹기·설명
- [x] T004 `FloatingTextUI` Consumed 구독

## Phase 3: US2 — 샘물

- [x] T005 `Gathering/Interactable.cs`, `ResourceNode` 상속, `WaterSource.cs`
- [x] T006 `ResourceGatherer`·`GatherPromptUI` 대상 일반화, 마시기·Drank, `FloatingTextUI` Drank 구독

## Phase 4: 씬·검증

- [x] T007 콘솔 0건, 열매·코코넛 회복량 입력, Spring 오브젝트, ItemConsumer, 설명 글자, GraphicRaycaster
- [x] T008 `execute_code`로 먹기·가득 먹기·비음식 클릭·샘물 거리·마시기·바닷가 측정, 화면 캡처
- [x] T009 HANDOFF 갱신, 플레이 테스트 절차, 커밋
