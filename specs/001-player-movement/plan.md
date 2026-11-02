# Implementation Plan: 001 플레이어 이동·카메라

**Branch**: `001-player-movement` | **Date**: 2026-11-02 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `specs/001-player-movement/spec.md` (근거: `docs/design/001-player-movement.md` 확정본)

## Summary

`Island` 씬에 플레이어를 추가해 Input System `Move` 입력으로 Rigidbody2D를 8방향 4칸/초로 움직인다.
`Sea` Tilemap에 TilemapCollider2D + CompositeCollider2D를 붙여 바다·물가·연못을 막고, 마찰 0인 원형
충돌체로 해안선을 미끄러지게 한다. 카메라는 URP `PixelPerfectCamera`(16 PPU, 가로 12칸 = 192×108, Upscale Render Texture + Stretch Fill)로
기준 해상도로 그린 뒤 창에 맞춰 늘리고, 별도 스크립트가 SmoothDamp(0.15초)로 따라가며 `Sea` Tilemap 경계로 위치를
제한한다. 수치는 ScriptableObject 두 개(`PlayerMovementConfig`, `CameraConfig`)에 둔다.

## Technical Context

**Language/Version**: C# (Unity 6000.6.7f1)

**Primary Dependencies**: URP 2D 17.6.0(PixelPerfectCamera), Input System 1.20.1, 2D Tilemap. 새 패키지 없음(Cinemachine 쓰지 않음)

**Storage**: N/A

**Testing**: 플레이 테스트(헌법 "완료 기준": 수용 기준을 플레이로 확인) + MCP 콘솔 에러 0건 + MCP 플레이 모드 위치 측정

**Target Platform**: Windows PC, 기준 해상도 1920×1080

**Project Type**: 2D 데스크톱 게임 (Unity 단일 프로젝트 `Unity/`)

**Performance Goals**: 60fps, 픽셀 떨림 없음

**Constraints**: 수치는 SO에, 참조는 `[SerializeField] private`, `FindObjectOfType` 금지, Input System만 사용

**Scale/Scope**: 스크립트 5개, SO 에셋 2개, 씬 1개 수정

## Constitution Check

*GATE: Must pass before Phase 0 research. Re-check after Phase 1 design.*

| 원칙 | 확인 | 결과 |
| --- | --- | --- |
| I. 기획서가 근거 | 모든 값·동작이 확정된 세부 기획서 001에서 옴. 범위 밖 항목(채집·달리기 등) 없음 | ✅ |
| II. 수치는 데이터 에셋에 | 속도·튀기·충돌 크기·화면 칸 수·카메라 지연을 SO 2개에 둠. 시작 위치는 씬 배치(데이터) | ✅ |
| III. 단순하고 분리된 구조 | 이동 / 걷기 표현 / 카메라 추적 / 카메라 화면 크기를 스크립트별로 분리, 참조는 SerializeField | ✅ |
| IV. 확장 대비 | 이번 기능은 시간·생존 수치와 무관. 이동 속도 배율은 지금 필요 없어 두지 않음 | ✅ (해당 없음) |
| V. MCP 작업 규율 | 스크립트 변경 후 콘솔 확인, 씬 저장 후 변경 목록 보고, `SampleScene`은 건드리지 않음 | ✅ |
| VI. AI 역할과 승인 | 세부 기획서 확정됨 → 피드백 ②까지 연속 진행. GAME_SPEC 수정 없음 | ✅ |

**기존 스크립트 목록**: 없음 (`Assets/Welcome/Welcome2DScript.cs`는 템플릿 안내용이라 무관)

**새 SO 종류에 대한 메모**: 헌법 II가 예로 든 SO 4종(ItemData 등)은 생존·아이템용이다. 플레이어·카메라
수치는 어디에도 속하지 않아 `PlayerMovementConfig`, `CameraConfig`를 새로 둔다(원칙 II의 취지 그대로).

## Project Structure

### Documentation (this feature)

```text
specs/001-player-movement/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── checklists/requirements.md
└── tasks.md             # /speckit-tasks에서 생성
```

contracts/는 만들지 않는다. 외부에 공개하는 인터페이스가 없는 게임 내부 기능이다.

### Source Code

```text
Unity/Assets/
├── Scripts/
│   ├── Data/
│   │   ├── PlayerMovementConfig.cs   # SO: 이동 속도, 튀기 높이·빈도, 충돌 반지름
│   │   └── CameraConfig.cs           # SO: 화면 가로 칸 수, 따라가기 지연
│   ├── Player/
│   │   ├── PlayerMover.cs            # 입력 → Rigidbody2D 속도 (로직)
│   │   └── PlayerWalkVisual.cs       # 좌우 뒤집기 + 통통 튀기 (표현)
│   └── CameraSystem/
│       ├── CameraFollow.cs           # SmoothDamp 추적 + Tilemap 경계 제한
│       └── PixelCameraSizer.cs       # CameraConfig → PixelPerfectCamera 기준 해상도
├── Data/
│   ├── PlayerMovementConfig.asset
│   └── CameraConfig.asset
├── Physics/
│   └── PlayerNoFriction.physicsMaterial2D
└── Scenes/Island.unity               # Player 추가, Sea 충돌체, Main Camera 구성
```

**Structure Decision**: 기능 영역별 폴더(Data/Player/CameraSystem). `Camera` 대신 `CameraSystem`으로
이름 지어 `UnityEngine.Camera`와 헷갈리지 않게 한다. 별도 asmdef는 만들지 않는다(기본 Assembly-CSharp).

### 씬 구성 (MCP로 수행)

```text
Island
├── Grid
│   ├── Sea      + TilemapCollider2D(Merge) + CompositeCollider2D(Polygons) + Rigidbody2D(Static)
│   ├── Ground
│   └── Beach
├── Player (31.5, 15.5)  Rigidbody2D(Dynamic, 중력 0, 회전 고정, Interpolate, Continuous)
│   │                    CircleCollider2D(반지름 0.3, 발 쪽 오프셋, 마찰 0 재질), PlayerMover
│   └── Visual           SpriteRenderer(Tiny Dungeon 캐릭터, Order 10), PlayerWalkVisual
├── Main Camera          PixelPerfectCamera(16 PPU), PixelCameraSizer, CameraFollow(target=Player, bounds=Sea)
└── Global Light 2D
```

## Complexity Tracking

위반 없음.
