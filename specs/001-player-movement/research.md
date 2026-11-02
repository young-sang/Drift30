# Research: 001 플레이어 이동·카메라

## R1. 이동 방식

- **Decision**: `Rigidbody2D`(Dynamic, 중력 0, 회전 고정)의 `linearVelocity`를 FixedUpdate에서 `입력 × 속도`로 직접 설정. 입력 벡터는 길이가 1을 넘으면 정규화.
- **Rationale**: 가감속 없음(FR-003)을 가장 단순하게 만족하고, 충돌·미끄러짐은 물리 엔진이 처리. 키보드 대각선 (1,1)은 길이 1.41이라 정규화해야 같은 속도(FR-002). 스틱 입력은 1 이하라 그대로 둬도 됨. Unity 6에서 `velocity`는 `linearVelocity`로 바뀜(MCP 리플렉션으로 확인).
- **Alternatives**: `MovePosition`(Kinematic) — 해안선 미끄러짐을 직접 계산해야 해서 제외. `AddForce` — 가감속이 생겨 제외.

## R2. 바다 충돌과 미끄러짐

- **Decision**: `Sea` Tilemap에 `TilemapCollider2D`(`compositeOperation = Merge`) + `CompositeCollider2D`(Polygons) + `Rigidbody2D`(Static). 플레이어는 `CircleCollider2D` 반지름 0.3, 마찰 0 `PhysicsMaterial2D`.
- **Rationale**: `Sea`에는 물 타일만 있고(3,520칸, 땅과 겹침 0 — MCP로 확인) 타일 충돌 방식이 Grid라 칸 단위로 정확히 막힘. Composite로 칸 사이 이음매를 없애 모서리에 걸리지 않게 함. 원형 + 마찰 0이면 비스듬히 밀 때 미끄러짐. Unity 6에서 `usedByComposite` 대신 `compositeOperation`(리플렉션 확인).
- **Alternatives**: 칸마다 박스 충돌(Composite 없음) — 이음매에 걸리는 문제. 사각형 충돌체 — 오목한 모서리에서 끼기 쉬움.

## R3. 픽셀 퍼펙트 화면

- **Decision**: URP 2D `PixelPerfectCamera`, Assets PPU 16, 기준 해상도 = (가로 칸 수 × 16) × (가로 칸 수 × 9/16 × 16) = 384×216. `PixelCameraSizer`가 `CameraConfig`에서 값을 읽어 시작 시 적용. Grid Snapping은 `UpscaleRenderTexture`를 쓰지 않고 None으로 두고, 카메라 위치는 `PixelPerfectCamera.RoundToPixel`로 맞춘다.
- **Rationale**: 1920×1080 ÷ 384×216 = 정확히 5배 → 번짐 없음(FR-007). 화면 칸 수를 SO 값 하나로 바꿀 수 있음(사용자 피드백: "나중에 바뀔 가능성 높음").
- **Alternatives**: 직교 크기만 6.75로 맞추기 — 해상도가 바뀌면 배율이 깨짐. Upscale Render Texture — 가장 깔끔하지만 카메라 부드러운 이동이 1픽셀 단위로 뚝뚝 끊겨 보여 제외(필요하면 플레이 테스트 뒤 전환).

- **피드백 ② 수정 (2026-11-02)**: 게임 화면에만 검은 가로줄이 보였다. Kenney 시트는 타일 사이 간격이 없어서, 화면 세로 픽셀이 홀수(Game 뷰 343)이면 반 픽셀 어긋나 아래 타일의 진한 테두리가 섞인다. 또 Game 뷰가 1080p보다 작으면 1배율이 되어 24칸이 아니라 약 43칸이 보였다. → Grid Snapping을 `UpscaleRenderTexture`(기준 해상도로 그린 뒤 늘림), Crop Frame을 `StretchFill`(창 크기와 무관하게 같은 범위)로 바꾸고, `PixelCameraSizer`가 세로 픽셀을 항상 짝수로 맞춘다. 미리보기로 15칸(세로 135, 홀수)에서 줄이 다시 생기고 136으로 맞추면 사라짐을 확인했다. 화면 범위는 사용자 선택으로 12칸(192×108, 1080p에서 10배).

- **피드백 ② 2차 수정 (2026-11-02)**: "프레임이 떨어지는 느낌". Upscale Render Texture는 원본 1픽셀(1080p에서 화면 10픽셀) 단위로만 움직여, 64픽셀/초 이동이 60fps에서 1픽셀·2픽셀 걸음으로 고르지 않게 보였다. → Grid Snapping·Crop Frame을 None으로 되돌렸다. 카메라를 화면 픽셀에 맞추는 방법도 시험했지만 홀수 창에서는 오프셋과 무관하게 줄이 생겨 효과가 없었다. **최종 해결**: 원인인 "간격 없는 시트"를 고쳤다. TinyBattle·TinyTown·TinyDungeon 시트마다 각 16×16 칸 바깥으로 가장자리 픽셀을 1픽셀씩 늘려 붙인(extrude) 사본 `<팩>_tilemap_padded.png`(18×18 칸, 같은 스프라이트 이름)를 만들고, Tile 에셋 29개와 플레이어 그림을 사본으로 바꿨다. 창 5종(홀수 포함) × 임의 카메라 위치 15회 렌더링에서 줄 0회.

## R4. 카메라 추적과 경계

- **Decision** (피드백 ② 후): `CameraFollow`가 LateUpdate에서 대상 위치로 바로 옮긴 뒤(지연 없음), 카메라 반쪽 크기(직교 크기 × 화면비)만큼 안쪽으로 줄인 경계 안으로 Clamp. 경계는 `Sea` Tilemap의 `CompressBounds()` 후 `localBounds`를 월드 좌표로 바꿔 시작 시 계산. 지도가 화면보다 작은 축은 지도 가운데에 고정.
- **Rationale**: FR-008·FR-009. 맵을 다시 그려도 경계를 손볼 필요 없음. 플레이어 Rigidbody2D를 Interpolate로 두면 LateUpdate 추적이 떨리지 않음.
- **Alternatives**: Cinemachine + Confiner2D — 새 패키지 추가 금지 조건으로 제외.

## R5. 걷기 표현

- **Decision**: 그림은 자식 `Visual`에 두고 `PlayerWalkVisual`이 `PlayerMover.CurrentVelocity`를 읽어 처리. 가로 속도 부호로 `flipX`, 걷는 동안 `y = 높이 × |sin(π × 빈도 × t)|`(빈도 4 → 초당 4번 튐), 결과를 1/16유닛(1픽셀) 단위로 반올림. 멈추면 y = 0과 시간 초기화.
- **Rationale**: 충돌체·Rigidbody가 있는 부모는 그대로 두고 그림만 움직여 물리와 분리. 1픽셀 반올림으로 픽셀 아트가 번지지 않음.
- **Alternatives**: Animator 클립 — 프레임이 한 장뿐이라 과함.

## R6. 입력

- **Decision**: `InputActionReference`(템플릿 `InputSystem_Actions` → `Player/Move`)를 `[SerializeField] private`로 받아 OnEnable/OnDisable에서 Enable/Disable.
- **Rationale**: 템플릿 `Move`에 WASD·방향키·게임패드 스틱이 이미 묶여 있음(파일로 확인). `PlayerInput` 컴포넌트보다 의존이 명시적.
- **Alternatives**: `PlayerInput` + SendMessage — 문자열 메서드 이름에 의존해 제외.

## R7. 시작 위치

- **Decision**: 씬에서 Player를 (31.5, 15.5)에 배치. 셀 (31,15)은 주변 3×3이 모두 모래인 칸 중 모래 중심에 가장 가까운 칸.
- **Rationale**: 위치는 레벨 데이터라 코드가 아니라 씬에 둔다.
- **구현 중 수정**: 처음에는 모래 88칸의 평균 위치 (31.2, 13.6) → (31.5, 13.5)로 정했으나, 모래사장이 활 모양이라 그 자리가 모래 사이 풀밭이었다(렌더링으로 확인). 실제 모래 칸 기준으로 다시 골랐다.
