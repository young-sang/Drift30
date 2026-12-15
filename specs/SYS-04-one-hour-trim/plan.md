# SYS-04 plan

- `JourneyStage`에서 `Moving`을 빼되 나머지 값의 숫자를 고정한다(Asleep 0, Omen 1, Winter 3, Quiet 4). `WinterConfig.asset`이 단계 종류를 정수로 저장하므로 숫자가 밀리면 겨울이 조용한 곳으로 바뀐다.
- `WinterConfig`: 이동 칸 두 개를 지우고 앞 징조를 2→3일로. 흔들림 값·`ShakeWarnLine` 삭제. 바퀴 길이 3+3+(2/3/4)+3+3+2로 이전과 같다. 색조 세기는 마지막 값 되풀이라 6일째도 0.16(징조 색조).
- `GroundShake.cs` 삭제, 플레이어 3곳·`FloatingMessageUI` 참조 삭제, Island 씬의 GroundShake 오브젝트는 Unity에서 지운다.
- 엔딩은 이름을 바꾸지 않는다(`DeepRift`·`EndingConfig`·`riftPrefab` 등 씬·프리팹·에셋 참조를 그대로 쓰려고). `DeepRift.FindSpot`에 "바다와 맞닿은 땅" 조건을 넣고, 조건을 다 지키는 자리 → 해변만 지키는 자리 → 아무 땅 순으로 고른다. 폭은 에셋에서 1칸.
- 프리팹 `DeepRift.prefab`: 그림을 구조 표식 임시 그림으로, 콜라이더 1칸. 임시 그림은 `Drift30_RescueFlag.png`(artloop 결과가 오면 격자 시트 승인 뒤 덮어씀).
- 저장: 단계·흔들림·표식은 저장하지 않으므로(날짜로 다시 계산) 옛 저장 파일에 영향 없음. 확인만 한다.
