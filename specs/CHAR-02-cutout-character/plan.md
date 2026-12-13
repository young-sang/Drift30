# 플레이어 캐릭터 다시 만들기 구현 계획

## 기술 구성

Unity 6 · URP · C#. 컷아웃 리그는 SpriteRenderer 부위 15개를 뼈대 Transform 계층에 붙인 프리팹이다(앞·옆·뒤 3벌을 한 루트 아래 두고 방향에 맞는 것만 켠다). 애니메이션은 Transform 회전·위치·sortingOrder 키프레임 클립이며, Animator 하나가 15상태를 기존 이름 그대로 가진다. 부위 재질은 내장 `Sprites-Default`.

## 구현 상세

- 그림: `docs/art/requests/`에 전신 시안 요청서 → `tools/artloop/artloop.py` → 사용자 확인 → 부위 시트 요청서(시안 첨부) → 자르기 도구가 칸별로 잘라 색표로 고정하고 관절 기준점을 맞춰 `Unity/Assets/Art/Sprites/Player/Ribbon/`에 저장.
- 리그: 에디터 스크립트로 프리팹을 조립한다(뼈대 위치는 부위의 관절 기준점에서 계산).
- 클립: 에디터 스크립트로 키프레임을 만든다(손으로 다시 만들 수 있게 값은 코드 상수가 아닌 리그 데이터 에셋에 둔다).
- 코드: `PlayerDirectionalAnimation`은 SpriteRenderer.flipX 대신 리그 루트의 좌우 반전과 방향별 리그 켜기를 한다. `PlayerToolCarry`는 위치표 대신 손 뼈대에 도구 SpriteRenderer를 붙이고, 빈손이면 끈다.
- Island의 Player 아래 `Ribbon Visual`을 새 리그로 바꾸고 Play 모드에서 상태·도구·콘솔을 검사한다.

## 헌법 확인

기존 입력·이동·동작 시간 보존, 수치는 데이터 에셋, SerializeField 참조, 표현과 로직 분리.
