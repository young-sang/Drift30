# Tasks: 003 인벤토리·UI

**Input**: `specs/003-inventory-ui/` (spec.md, plan.md, research.md, data-model.md, quickstart.md)

**Tests**: 자동 테스트 코드는 만들지 않는다(헌법: 플레이로 확인). MCP 콘솔 확인과 `execute_code` 직접 실행.

경로는 `Unity/Assets/` 기준.

## Phase 1: Foundational

- [x] T001 `ItemData`에 maxStack, `Scripts/Data/InventoryConfig.cs` 추가
- [x] T002 `Scripts/Inventory/Inventory.cs` — 칸 배열, CanAdd/TryAdd(전부 아니면 없음), Has, GetCount, SlotChanged
- [x] T003 `InputSystem_Actions`에 `Player/Inventory`(Tab, Gamepad Select) 추가

## Phase 2: US1·US3·US4 — 가방 로직과 채집 연결

- [x] T004 `ResourceGatherer` — TemporaryStash → Inventory, 도구는 Inventory.Has, 마지막 타격 전 CanAdd, `InventoryFull` event
- [x] T005 `Scripts/Inventory/DebugStartingTools.cs` — 시작 때 디버그 체크된 도구 지급
- [x] T006 `FloatingTextUI` — 가득 참 문구 구독
- [x] T007 `TemporaryStash`, `StashDebugText` 삭제, 콘솔 0건

## Phase 3: US2 — 가방 창

- [x] T008 `Scripts/UI/InventorySlotUI.cs` — 아이콘·개수·깜빡임
- [x] T009 `Scripts/UI/InventoryWindowUI.cs` — Tab 여닫기, 칸 복제·갱신
- [x] T010 아이콘 8개(`Art/Sprites/Items/`), ItemData에 아이콘·maxStack 입력, `InventoryConfig` 에셋
- [x] T011 씬: Player에 Inventory·DebugStartingTools(기존 TemporaryStash 자리), HUD에 InventoryWindow 패널, StashText 삭제

## Phase 4: 검증

- [x] T012 `execute_code`로 쌓기·20 넘김·가득 참·도구 확인·창 여닫기 측정, 창 렌더링(1920×1080, `docs/images/003_inventory_window.png`). 홀수 창 렌더링은 Game 뷰를 Full HD로 고정해 둬서 하지 않음 — 플레이 테스트에서 창 크기를 바꿔 확인
- [x] T013 HANDOFF 갱신, 플레이 테스트 절차 제시, 커밋
