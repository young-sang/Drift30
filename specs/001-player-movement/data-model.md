# Data Model: 001 플레이어 이동·카메라

## PlayerMovementConfig (ScriptableObject)

에셋: `Assets/Data/PlayerMovementConfig.asset`

| 필드 | 형식 | 값 | 검증 | 근거 |
| --- | --- | --- | --- | --- |
| `moveSpeed` | float (칸/초) | 4 | > 0 | 세부 기획서 4장 |
| `bobHeight` | float (유닛) | 0.125 (2픽셀) | ≥ 0 | 세부 기획서 Q4 |
| `bobFrequency` | float (회/초) | 4 | > 0 | 세부 기획서 Q4 |
| `colliderRadius` | float (유닛) | 0.3 (지름 0.6칸) | 0.1 ~ 0.5 | 세부 기획서 4장 |

## CameraConfig (ScriptableObject)

에셋: `Assets/Data/CameraConfig.asset`

| 필드 | 형식 | 값 | 검증 | 근거 |
| --- | --- | --- | --- | --- |
| `visibleTilesWidth` | int (칸) | 12 | 8 ~ 64. 세로 픽셀은 코드가 항상 짝수로 맞춤 | 세부 기획서 Q2 (피드백 ②로 24 → 12) |
| `followSmoothTime` | float (초) | 0.15 | ≥ 0 (0이면 딱 붙음) | 세부 기획서 4장 |

픽셀 단위(PPU 16)는 아트 임포트 설정이라 SO가 아니라 `PixelPerfectCamera`의 Assets PPU에 둔다.

## 런타임 상태

| 소유 | 상태 | 설명 |
| --- | --- | --- |
| `PlayerMover` | `CurrentVelocity` (읽기 전용) | 이번 물리 프레임의 속도. 걷기 표현이 읽는다 |
| `PlayerWalkVisual` | 바라보는 방향, 걷기 경과 시간 | 가로 입력이 0이면 마지막 방향 유지, 멈추면 시간 0 |
| `CameraFollow` | 경계(Bounds), SmoothDamp 속도 | 경계는 시작 시 `Sea` Tilemap에서 한 번 계산 |

## 상태 변화 (걷기 표현)

```text
서 있음 --(속도 > 0.01)--> 걷는 중 (튀기 시작, 가로 부호로 뒤집기)
걷는 중 --(속도 ≤ 0.01)--> 서 있음 (y = 0, 시간 초기화, 방향 유지)
```
