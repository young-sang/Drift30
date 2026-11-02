# Research: 002 채집·자원 재생성

## R1. E키 입력 — 템플릿 `Interact` 동작 재사용

- Decision: `InputSystem_Actions`의 `Player/Interact`(키보드 E, 게임패드 북쪽 버튼)를 `InputActionReference`로 받고 `WasPressedThisFrame()`으로 읽는다. 에셋은 고치지 않는다.
- Rationale: 템플릿 `Interact`에는 `Hold` 상호작용이 걸려 있어 `performed`는 0.4초 누른 뒤에야 온다. `WasPressedThisFrame()`은 상호작용과 무관하게 누른 순간을 알려 줘서 에셋 수정 없이 "한 번 누르면 한 번" 동작이 된다.
- Alternatives: 에셋에서 Hold 제거(공용 에셋 변경), 별도 액션 에셋(중복).
- 기획서와 차이: 세부 기획서는 게임패드 "서쪽 버튼"이라 적었지만 템플릿 기본이 북쪽 버튼(Y)이라 그대로 쓴다. 기획에 영향 없는 세부.

## R2. 감지 — OverlapCircle + 노드 컴포넌트 필터

- Decision: 플레이어 위치에서 `Physics2D.OverlapCircle(point, radius, ContactFilter2D, List<Collider2D>)`로 모은 뒤 `GetComponentInParent<ResourceNode>()`가 있고 `IsAvailable`인 것 중 가장 가까운 것을 고른다. 거리는 노드 기준점(밑동) 사이 거리.
- Rationale: GAME_SPEC 3장 그대로. 노드가 25개라 레이어를 새로 만들지 않고 컴포넌트로 거른다(프로젝트 설정 변경 없음). 덤불처럼 통과 가능한 노드는 트리거 콜라이더를 둬서 감지만 되게 한다(`ContactFilter2D.useTriggers = true`).
- Alternatives: 전용 레이어 + 마스크(설정 변경 필요, 이득 작음), 매 프레임 전체 노드 거리 계산(GAME_SPEC 방식과 다름).

## R3. 재생성 시간과 배율

- Decision: `ResourceNodeData`에 `respawns`(bool), `respawnSeconds`, `respawnDays`를 둔다. 실제 시간 = `(respawnSeconds + respawnDays × SurvivalConfig.dayLengthSeconds) × SurvivalConfig.resourceRespawnMultiplier`. 비게 되는 순간에 계산해 남은 시간을 줄여 간다(`Time.deltaTime`, 배속에 따름).
- Rationale: 큰 틀이 "1일"로 적은 값을 하루 길이 변경(밸런스 포인트 1)에 따라가게 한다. 배율은 원칙 IV.
- 배율 ≤ 0 방지: `SurvivalConfig.OnValidate`와 읽는 쪽에서 최소 0.01로 막는다.

## R4. 글자 표시 — uGUI Legacy Text

- Decision: Screen Space Overlay Canvas 하나에 Legacy `Text`(내장 `LegacyRuntime.ttf`)로 E 표시, 머리 위 글자, 보관함 글자를 그린다. 월드 위치는 `Camera.WorldToScreenPoint`로 옮긴다.
- Rationale: 동적 폰트라 Windows 한글 글꼴로 자동 대체되어 한국어가 바로 나온다. TextMeshPro는 한글 폰트 에셋 생성이 필요해 003(진짜 UI) 때 정한다.
- Alternatives: TMP + 한글 SDF(준비 시간 큼), 월드 스페이스 캔버스(픽셀 카메라와 크기 맞추기 번거로움).

## R5. 가려짐 — Y축 정렬

- Decision: `Renderer2D.asset`의 Transparency Sort Mode를 Custom Axis (0, 1, 0)로 하고, 자원 스프라이트 기준점을 밑동에 둔다. 플레이어 그림과 자원은 같은 Sorting Order에 둬서 Y로만 앞뒤가 정해진다. 플레이어 그림의 정렬 기준점도 발 쪽으로 맞춘다.
- Rationale: 탑다운 2D의 표준 방식. 코드 없이 렌더러 설정으로 끝난다.
- 주의: 렌더러 에셋 변경은 모든 씬에 적용되지만 타일맵은 Order가 낮아 영향 없음.

## R6. 그림

- Decision: Tiny Town·Farm 시트에서 덤불·풀숲·열매 덤불·돌무더기·큰 나무를 고른다. Farm 시트를 쓰면 001과 같은 방식으로 `_padded` 사본을 만든다. 시트에 없는 야자수·그루터기·빈 덤불·코코넛 없는 야자수는 기존 그림을 고쳐 `Art/Sprites/Resources/`에 만든다. 후보 비교 이미지를 플레이 테스트 때 보여 준다.

## R7. 돌도끼 확인

- Decision: `ResourceGatherer.HasTool(ItemData tool)` = `tool == null || (config.DebugHasStoneAxe && tool == config.StoneAxe)`. 006에서 인벤토리 보유 확인으로 바꾼다.
