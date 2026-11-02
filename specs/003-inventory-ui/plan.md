# Implementation Plan: 003 인벤토리·UI

**Branch**: `003-inventory-ui` | **Date**: 2026-11-02 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/003-inventory-ui/spec.md` (근거: `docs/design/003-inventory-ui.md` 확정본)

## Summary

002의 `TemporaryStash`를 12칸 `Inventory`(로직)로 바꾼다. `Inventory`는 "전부 아니면 없음" 넣기(`CanAdd`/`TryAdd`)와
`Has`/`GetCount`를 제공하고 칸이 바뀌면 event로 알린다. `ResourceGatherer`는 마지막 타격 전에 `CanAdd`로 자리를 확인하고,
도구는 `Inventory.Has`로 확인한다. 디버그 도구는 `DebugStartingTools`가 시작할 때 가방에 넣는다. 화면은 Tab으로 여닫는
`InventoryWindowUI`(4×3, 칸 표시는 `InventorySlotUI`)가 event를 구독해 그린다. 입력은 `InputSystem_Actions`의 Player 맵에
`Inventory` 동작(Tab, 게임패드 Select)을 추가한다.

## Technical Context

**Language/Version**: C# (Unity 6000.6.7f1)

**Primary Dependencies**: URP 2D 17.6.0, Input System 1.20.1, uGUI 2.0(Legacy `Text`, `Image`, `GridLayoutGroup`). 새 패키지 없음

**Storage**: N/A (가방 저장은 009)

**Testing**: 플레이 테스트 + MCP 콘솔 에러 0건 + `execute_code`로 넣기·가득 참·도구 확인 직접 실행, UI는 카메라 기준 캔버스로 바꿔 렌더링

**Target Platform**: Windows PC, 1920×1080

**Project Type**: 2D 데스크톱 게임 (Unity 단일 프로젝트 `Unity/`)

**Performance Goals**: 칸이 바뀔 때만 그 칸을 다시 그린다(매 프레임 갱신 없음)

**Constraints**: 수치는 SO에, 참조는 `[SerializeField] private`, `FindObjectOfType` 금지, Input System만, 새 스프라이트는 개별 PNG 또는 `_padded` 시트

**Scale/Scope**: 새 스크립트 6개(`InventoryConfig`, `Inventory`, `DebugStartingTools`, `InventoryWindowUI`, `InventorySlotUI`, 그리고 수정 3개), 삭제 2개(`TemporaryStash`, `StashDebugText`), 아이콘 8개, 입력 동작 1개

## Constitution Check

| 원칙 | 확인 | 결과 |
| --- | --- | --- |
| I. 기획서가 근거 | 모든 규칙·수치가 확정된 세부 기획서 003에서 옴. GAME_SPEC과 충돌 없음(5-7 ItemData "최대 스택" 필드를 채움) | ✅ |
| II. 수치는 데이터 에셋에 | 칸 수·열·칸 크기·간격·깜빡임·문구는 `InventoryConfig`, 최대 스택은 `ItemData` | ✅ |
| III. 단순하고 분리된 구조 | 가방 로직 / 디버그 도구 지급 / 창 여닫기 / 칸 표시 분리. UI는 `Inventory.SlotChanged` 구독 | ✅ |
| IV. 확장 대비 | 시간과 무관. 해당 없음 | ✅ |
| V. MCP 작업 규율 | 스크립트 변경 뒤 콘솔 확인, 삭제 대상(임시 보관함 스크립트·HUD 글자)은 확정 기획서에 명시되어 승인됨 | ✅ |
| VI. AI 역할과 승인 | 세부 기획서 확정 뒤 연속 진행 | ✅ |

## Project Structure

```text
Unity/Assets/
  Scripts/
    Data/ItemData.cs               # + maxStack
    Data/InventoryConfig.cs        # 새 SO: 칸 수, 열 수, 칸 크기, 간격, 깜빡임, 가득 참 문구
    Inventory/Inventory.cs         # 새: 12칸 로직 (TemporaryStash 대체)
    Inventory/DebugStartingTools.cs# 새: 디버그 체크된 도구를 시작 때 지급
    Gathering/ResourceGatherer.cs  # 가방 사용, 마지막 타격 전 자리 확인, InventoryFull event
    UI/FloatingTextUI.cs           # 가득 참 문구 구독
    UI/InventoryWindowUI.cs        # 새: Tab 여닫기, 칸 표시 생성·갱신
    UI/InventorySlotUI.cs          # 새: 아이콘·개수·깜빡임
    (삭제) Inventory/TemporaryStash.cs, UI/StashDebugText.cs
  Data/InventoryConfig.asset
  Art/Sprites/Items/               # 아이콘 8개 (16×16 개별 PNG)
  Settings/InputSystem_Actions.inputactions   # Player/Inventory 추가
  Scenes/Island.unity              # Player: Inventory·DebugStartingTools, HUD: InventoryWindow, StashText 삭제
```

`ResourceNode`는 고치지 않는다. 마지막 타격 확인은 기존 `HitsLeft == 1`로 한다.

## Complexity Tracking

없음.
