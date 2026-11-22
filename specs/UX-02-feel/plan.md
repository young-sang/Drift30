# UX-02 plan

- `FeelConfig`(수치·Sprites-Default 재질·카메라 설정), `FeelTween`(그림 하나의 눌림·자라나기·포물선·작아짐, 원래 모습 기억·끝나면 복원, 새 움직임은 앞 것을 끊음).
- 떨어지기: `WorldItem.PlayDrop(from, feel)` — `ResourceNode.DropItems`(밑동에서), `ItemDropper`(플레이어 발밑에서). 그림(Visual)만 움직이고 루트는 놓일 자리.
- 줍기: `WorldItem.Collect(feel)` — 목록에서 빼고 그림이 작아진 뒤 없앰. 저장 불러오기의 Collect는 그대로 바로 없앰.
- 뜯기·맞히기·조각: 프리팹 컴포넌트 `NodeFeel`이 `Choppable.Hit`·`ResourceNode.Harvested`·`HandHarvestable.Harvested`를 구독. 조각은 `ChipBurst`(그림 없으면 점).
- 놓기·심기: 플레이어 `PlaceFeel`이 `PlayerPlacer.Placed` 구독 → 루트 Grow.
- 연료: `Campfire`의 불꽃 크기 계산에 연료 직후 배율을 곱함.
- 소리 자리: 위 신호를 그대로 쓴다(새로 만든 신호 없음 — `PlayerPlacer.Placed`가 이미 있었음).
