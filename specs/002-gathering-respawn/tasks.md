# Tasks: 002 채집·자원 재생성

**Input**: `specs/002-gathering-respawn/` (spec.md, plan.md, research.md, data-model.md, quickstart.md)

**Tests**: 자동 테스트 코드는 만들지 않는다(헌법: 플레이로 확인). 대신 MCP 콘솔 확인과 `execute_code` 직접 실행 측정.

경로는 모두 `Unity/Assets/` 기준. `[P]` = 다른 파일이라 동시에 해도 되는 작업.

## Phase 1: Setup

- [x] T001 폴더 만들기: `Scripts/Gathering`, `Scripts/Inventory`, `Scripts/UI`, `Data/Items`, `Data/ResourceNodes`, `Prefabs/Resources`, `Art/Sprites/Resources`

## Phase 2: Foundational (모든 스토리의 전제)

- [x] T002 [P] `Scripts/Data/ItemData.cs` — SO: id, displayName, icon
- [x] T003 [P] `Scripts/Data/ResourceNodeData.cs` — SO: data-model 필드·검증, 재생성 시간 계산 메서드(하루 길이·배율 인자)
- [x] T004 [P] `Scripts/Data/GatheringConfig.cs` — SO: 감지 반경, 연타 간격, 디버그 돌도끼, 문구, 연출 값
- [x] T005 [P] `Scripts/Data/SurvivalConfig.cs` — SO: 하루 길이, 자원 재생성 배율(최소 0.01)
- [x] T006 [P] `Scripts/Inventory/TemporaryStash.cs` — Add/GetCount/Entries, `Changed` event
- [x] T007 콘솔 에러 0건 확인 후 에셋 생성: 아이템 7개, 자원 6개(data-model 표 값), `GatheringConfig`, `SurvivalConfig`

## Phase 3: User Story 1 — 맨손으로 자원을 줍는다 (P1)

- [x] T008 [US1] `Scripts/Gathering/ResourceNode.cs` — 상태·남은 타격, `TryHit()` 결과(드롭 개수), `Hit`/`Depleted`/`Restored` event, 사라지는 노드 충돌체 끄기
- [x] T009 [US1] `Scripts/Gathering/ResourceNodeVisual.cs` — 상태별 스프라이트(가득/빈), 사라짐이면 렌더러 끄기, 맞을 때 흔들림
- [x] T010 [US1] `Scripts/Gathering/ResourceGatherer.cs` — OverlapCircle 감지, 가장 가까운 채집 가능 노드, `Interact` WasPressedThisFrame + 연타 간격, 도구 확인, 보관함 추가, `TargetChanged`/`Gathered`/`ToolMissing`
- [x] T011 [P] [US1] `Scripts/UI/GatherPromptUI.cs` — 대상 위 "E"
- [x] T012 [P] [US1] `Scripts/UI/FloatingTextUI.cs` — 머리 위 글자(위로 떠오르며 사라짐), 도구 없음 문구
- [x] T013 [P] [US1] `Scripts/UI/StashDebugText.cs` — 왼쪽 위 보관함 한 줄
- [x] T014 [US1] 콘솔 에러 0건 확인
- [x] T015 [US1] 스프라이트 고르기: 시트 후보 확인, 필요하면 TinyFarm `_padded` 사본, 고쳐 만든 그림(야자수·코코넛 없는 야자수·그루터기·빈 덤불·빈 열매 덤불·빈 풀숲), 기준점 밑동
- [x] T016 [US1] 프리팹 6종: 루트(밑동 위치) + ResourceNode·ResourceRespawner·ResourceNodeVisual, 막는 종류는 충돌체(Static), 통과 종류는 트리거
- [x] T017 [US1] `Island` 씬: `Player`에 ResourceGatherer·TemporaryStash 추가, HUD Canvas(E 표시·떠오르는 글자·보관함 글자) 구성·연결

## Phase 4: User Story 2 — 큰 나무는 돌도끼로 3번 (P1)

- [x] T018 [US2] 큰 나무 프리팹: 도구 필요·3타격·흔들림·그루터기 확인, 도구 없음 문구 연결
- [x] T019 [US2] `execute_code`로 디버그 도끼 끔/켬 각각 채집 결과 측정

## Phase 5: User Story 3 — 다시 열리는 자원 (P2)

- [x] T020 [US3] `Scripts/Gathering/ResourceRespawner.cs` — Depleted 구독, 시간 × 배율 뒤 `Restore()`, 한 번만 노드는 무시
- [x] T021 [US3] 콘솔 확인 후 재생성 시간 측정(덤불 120초, 배율 0.1 → 12초, 나무·돌 그대로)

## Phase 6: User Story 4 — 섬의 일부처럼 (P3)

- [x] T022 [US4] `Renderer2D` Transparency Sort Mode = Custom Axis (0,1,0), 플레이어 그림 정렬 기준 발 쪽, 자원 Sorting Order를 플레이어와 같게
- [x] T023 [US4] 자원 25개 배치(나무 8 북쪽 숲, 돌 4 서·북쪽 바닷가, 덤불 4·풀숲 4 섬 전체 + 시작 해변 근처 각 1, 열매 3 내륙·샘물 주변, 야자 2 남쪽 모래사장 가장자리). 땅 칸 위인지, 서로·플레이어 시작점과 겹치지 않는지 확인
- [x] T024 [US4] 충돌 확인(막는 종류 통과 0번, 통과 종류 막힘 없음)

## Phase 7: Polish

- [x] T025 플레이 모드 콘솔 에러·경고 0건, 1920×1080·홀수 창 스크린샷(`Temp/McpShots`), 배치 지도 이미지 `docs/images/002_resource_map.png`
- [x] T026 `docs/HANDOFF.md` 현재 상태·다음 할 일 갱신, 플레이 테스트 절차 제시, 커밋

## 피드백 ② 1차 (2026-11-02)

- [x] T027 Game 뷰 홀수 해상도 경고 → Game 뷰를 Full HD(1920×1080)로 고정
- [x] T028 세부 기획서·spec·data-model에 곡괭이 반영 (돌무더기 곡괭이·3타격, 도구별 문구)
- [x] T029 `ResourceNodeData.toolMissingText`, `GatheringConfig` 곡괭이 디버그 체크, `ResourceGatherer.ToolMissing(ResourceNodeData)`, `FloatingTextUI` 문구 출처 변경
- [x] T030 `Item_Pickaxe` 에셋, `Node_RockPile` 값 변경, 콘솔 0건, 돌무더기 도구 없음/3타격 측정
