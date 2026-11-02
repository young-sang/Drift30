# Research: 003 인벤토리·UI

## R1. 넣기 — 전부 아니면 없음

- Decision: `CanAdd(item, amount)`가 같은 아이템 칸의 남은 자리 + 빈 칸 수 × 최대 스택으로 계산하고, `TryAdd`는 `CanAdd`가 참일 때만 실제로 채운다.
- Rationale: 기획서 Q3 "다 들어갈 때만". 부분 넣기가 없어 상태가 단순하다.

## R2. 채집과 가득 참

- Decision: `ResourceGatherer`는 타격 전에 "이번이 마지막 타격인가"(`ResourceNode.HitsLeft == 1`)를 보고, 그렇다면 `CanAdd(drop, DropMax)`를 확인한다. 실패하면 타격하지 않고 `InventoryFull`을 낸다.
- Rationale: 얻는 개수는 마지막 타격에서 정해지므로 그 전에 막아야 자원이 사라지지 않는다. 최대치로 확인해 굴림 결과와 상관없이 넘치지 않게 한다(지금 자원은 모두 최소=최대).

## R3. Tab 입력

- Decision: `InputSystem_Actions.inputactions`의 Player 맵에 Button 동작 `Inventory`(바인딩 `<Keyboard>/tab`, `<Gamepad>/select`)를 JSON으로 추가하고 `InputActionReference`로 받는다. `WasPressedThisFrame()`으로 한 번 누름만 처리한다.
- Rationale: Input System만 쓰는 헌법 규칙. 기존 동작은 건드리지 않는다.

## R4. 창 그리기

- Decision: 기존 `HUD`(Screen Space Overlay, 1920×1080 기준 스케일) 아래 `InventoryWindow` 패널. 칸은 `GridLayoutGroup`(열 4, 칸 80, 간격 8)에 `InventorySlotUI` 원본을 시작할 때 칸 수만큼 복제한다. 아이콘은 `Image`(Preserve Aspect, 픽셀 그대로), 개수는 Legacy `Text` + 외곽선.
- Rationale: 칸 수를 SO에서 바꿔도 씬을 다시 만들 필요가 없다.

## R5. 아이콘

- Decision: 16×16 개별 PNG를 `Art/Sprites/Items/`에 만든다. 통나무·돌도끼·곡괭이는 Tiny Town 아이템 칸, 돌·섬유·열매는 002 자원 그림(돌무더기·풀숲·열매)에서, 나뭇가지·코코넛은 같은 팔레트로 그린다. 필터 Point, 압축 없음.
