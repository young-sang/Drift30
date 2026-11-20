# Implementation Plan: CRF-02

**Branch**: `crf-02-workbench` | **Date**: 2026-11-20 | **Spec**: [spec.md](spec.md)

- 데이터: `RecipeData.placePrefab`. `PlacementConfig`(reach 1.5, stuckSeconds 2, 초록·빨강 색, "갈 수 없다"·"여기에는 놓을 수 없다"). `Item_Rope`(Drift30_Rope), `Item_Workbench`(Drift30_Workbench, 아이콘만), `Recipe_Rope`, `Recipe_Workbench`. `CraftingConfig.handRecipes`에 두 제작법 추가.
- 로직:
  - `Crafter.TryCraft`: 놓는 제작법이면 재료만 확인하고 `placer.Begin(recipe)`. `Crafter.TryConsume(recipe)`: 놓는 순간 재료를 빼고 `Crafted`.
  - `PlayerPlacer`(Player): 상태 없음/미리보기/걸어가기. 마우스 → 카메라 광선 → y=0 평면 → 칸. 판정 = 지도 땅 + 칸 상자 안 충돌체 없음 + 건초·떨어진 아이템 없음. 걸어가기는 `PlayerMover.SetAutoMove`, 손 이동 입력이 있으면 취소. 막힘은 거리가 줄지 않은 시간으로 잰다.
  - `PlayerMover`: 자동 이동 방향(있으면 입력 대신), `HasMoveInput`.
- 월드: `Prefabs/Workbench`(BoxCollider 1×1×1, Visual SpriteRenderer Sprites-Default + CameraFacingSprite). 미리보기는 같은 프리팹을 충돌 끄고 색만 바꿔 쓴다. 놓인 것은 `Props/Placed` 아래.
- UI: `FloatingMessageUI`가 `PlayerPlacer.Failed(string)`도 받음.
- 씬: Player에 `PlayerPlacer`, Crafter·Mover 연결, 나무 1그루 추가(5.5, 6.5).

| 원칙 | 결과 |
| --- | --- |
| II 수치는 SO | ✅ PlacementConfig·RecipeData |
| III 로직은 신호, UI는 구독 | ✅ |
| 참조는 SerializeField | ✅ |
