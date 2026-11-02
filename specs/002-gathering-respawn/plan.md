# Implementation Plan: 002 채집·자원 재생성

**Branch**: `002-gathering-respawn` | **Date**: 2026-11-02 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/002-gathering-respawn/spec.md` (근거: `docs/design/002-gathering-respawn.md` 확정본)

## Summary

자원 한 자리를 `ResourceNode`(상태·타격 수)로 만들고, 자원 종류별 수치는 `ResourceNodeData` SO 6개에 둔다.
플레이어의 `ResourceGatherer`가 `Physics2D.OverlapCircle`(반경 1.2칸)로 가장 가까운 채집 가능 노드를 고르고,
Input System `Interact`(E)를 누르면 채집해 `TemporaryStash`(임시 보관함)에 넣는다. 다시 열리는 노드는
`ResourceRespawner`가 `재생성 시간 × SurvivalConfig.resourceRespawnMultiplier` 뒤에 되돌린다. UI(E 표시, 머리 위
글자, 왼쪽 위 보관함 글자)는 로직의 C# event만 구독한다. 자원 25개는 프리팹 6종으로 `Island` 씬에 배치하고,
가려짐은 URP 2D 렌더러의 Y축 정렬로 처리한다.

## Technical Context

**Language/Version**: C# (Unity 6000.6.7f1)

**Primary Dependencies**: URP 2D 17.6.0, Input System 1.20.1, uGUI 2.0(Legacy `Text` + 동적 폰트). 새 패키지 없음

**Storage**: N/A (자원 상태 저장은 009)

**Testing**: 플레이 테스트 + MCP 콘솔 에러 0건 + MCP `execute_code`로 채집·재생성·충돌 직접 실행 측정, 1920×1080·홀수 창 렌더링

**Target Platform**: Windows PC, 기준 해상도 1920×1080

**Project Type**: 2D 데스크톱 게임 (Unity 단일 프로젝트 `Unity/`)

**Performance Goals**: 60fps. 감지는 프레임당 OverlapCircle 1번(노드 25개라 부담 없음)

**Constraints**: 수치는 SO에, 참조는 `[SerializeField] private`, `FindObjectOfType` 금지, Input System만 사용, 새 스프라이트는 `_padded` 시트

**Scale/Scope**: 스크립트 12개, SO 에셋 16개(아이템 8 + 자원 6 + 설정 2, 곡괭이는 피드백 ② 1차), 프리팹 6개, 씬 1개 수정

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| 원칙 | 확인 | 결과 |
| --- | --- | --- |
| I. 기획서가 근거 | 모든 규칙·수치가 확정된 세부 기획서 002에서 옴. **단, 나무·돌 재생성 없음·돌 2개 고정·나무 8그루는 GAME_SPEC 5-2·5-3과 다름** → 세부 기획서 "GAME_SPEC 수정 제안"을 사용자에게 전달, 병합 전 사용자가 GAME_SPEC을 고쳐야 함 | ⚠️ 조건부 통과 (Complexity Tracking) |
| II. 수치는 데이터 에셋에 | 획득량·타격·재생성은 `ResourceNodeData`, 감지 반경·연타 간격·디버그 도끼·연출 값은 `GatheringConfig`, 하루 길이·재생성 배율은 `SurvivalConfig` | ✅ |
| III. 단순하고 분리된 구조 | 노드 상태 / 재생성 / 노드 그림 / 감지·채집 / 보관함 / UI 3종을 스크립트별로 분리. UI는 event 구독. 참조는 SerializeField, 노드 탐색은 물리 쿼리 | ✅ |
| IV. 확장 대비 | 재생성 시간에 `SurvivalConfig.resourceRespawnMultiplier` 배율을 곱함. 하루 길이도 SurvivalConfig에서 읽어 난이도 에셋 교체로 바뀜. TimeManager는 008 | ✅ |
| V. MCP 작업 규율 | 스크립트 변경 뒤 콘솔 확인, 씬·프리팹 저장 후 변경 목록 보고, 001 오브젝트는 Player에 컴포넌트 추가만 | ✅ |
| VI. AI 역할과 승인 | 세부 기획서 확정(2026-11-02) 뒤 연속 진행. GAME_SPEC은 고치지 않고 제안만 | ✅ |

**기존 스크립트**: `PlayerMover`, `PlayerWalkVisual`, `CameraFollow`, `PixelCameraSizer`, `PlayerMovementConfig`, `CameraConfig` — 수정하지 않는다.

## Project Structure

### Documentation (this feature)

```text
specs/002-gathering-respawn/
  plan.md, research.md, data-model.md, quickstart.md, checklists/requirements.md, tasks.md
```

contracts/는 만들지 않는다. 외부에 공개하는 인터페이스가 없는 게임 내부 기능이다.

### Source Code

```text
Unity/Assets/
  Scripts/
    Data/
      ItemData.cs              # SO: 이름·아이콘 (003 이후 필드 추가)
      ResourceNodeData.cs      # SO: 드롭 아이템·개수, 필요 도구, 타격 수, 재생성
      GatheringConfig.cs       # SO: 감지 반경, 연타 간격, 디버그 돌도끼, 연출 값
      SurvivalConfig.cs        # SO: 하루 길이, 자원 재생성 배율 (004에서 생존 수치 추가)
    Gathering/
      ResourceNode.cs          # 노드 상태(채집 가능/빈)·남은 타격, event
      ResourceRespawner.cs     # 빈 상태 → 시간 × 배율 뒤 복구
      ResourceNodeVisual.cs    # 상태별 그림 교체, 맞을 때 흔들림
      ResourceGatherer.cs      # (플레이어) 감지·대상 선택·E 입력·도구 확인
    Inventory/
      TemporaryStash.cs        # 임시 보관함 (003에서 교체)
    UI/
      GatherPromptUI.cs        # 대상 위 "E"
      FloatingTextUI.cs        # 머리 위 "+2 나뭇가지" / "도끼가 필요하다"
      StashDebugText.cs        # 왼쪽 위 보관함 한 줄
  Data/
    SurvivalConfig.asset, GatheringConfig.asset
    Items/      Item_Branch·Stone·Fiber·Berry·Coconut·Log·StoneAxe.asset
    Resources/  Node_Bush·RockPile·GrassTuft·BerryBush·PalmTree·BigTree.asset
  Art/Sprites/Resources/       # 고쳐 만든 야자수·그루터기·빈 덤불 등
  Prefabs/Resources/           # Bush·RockPile·GrassTuft·BerryBush·PalmTree·BigTree.prefab
  Scenes/Island.unity          # Resources 부모 아래 노드 25개, Player에 ResourceGatherer·TemporaryStash, HUD Canvas
```

**Structure Decision**: 001과 같은 기능 영역별 폴더. 노드의 로직·재생성·그림을 한 프리팹 안 컴포넌트 3개로 나눠
재난(011)이 재생성만 바꾸거나 저장(009)이 상태만 읽을 수 있게 한다. `Data/Resources` 폴더 이름은 Unity 특수 폴더
`Resources`와 겹치므로 실제로는 `Data/ResourceNodes`로 한다.

### 씬 구성 (MCP로 수행)

```text
Island
  Grid (Sea·Ground·Beach)             # 변경 없음
  ResourceNodes                       # 새 부모. 노드 25개 (종류별 이름 + 번호)
    BigTree_01 ...                    # ResourceNode, ResourceRespawner, ResourceNodeVisual, Collider
  Player                              # + ResourceGatherer, TemporaryStash (기존 컴포넌트 수정 없음)
  HUD (Canvas, Screen Space Overlay)  # GatherPrompt, FloatingTexts, StashDebugText
  Main Camera, Global Light 2D        # 변경 없음
```

## Complexity Tracking

| Violation | Why Needed | Simpler Alternative Rejected Because |
| --- | --- | --- |
| 원칙 I: 세부 기획서가 GAME_SPEC 5-2(돌 1~2·240초, 통나무 1일 재생성)·5-3(나무 4~6그루)과 다름 | 사용자가 피드백 ①에서 "나무는 그루터기로 남아 다시 자라지 않음", "돌도 안 생김", "돌 2개 고정"을 직접 결정 | GAME_SPEC대로 구현하면 확정된 세부 기획서와 다름. 수치는 SO라 GAME_SPEC 반영 결과가 달라져도 에셋 값만 바꾸면 됨. 병합 전 사용자가 GAME_SPEC을 고치는 것으로 해소 |
