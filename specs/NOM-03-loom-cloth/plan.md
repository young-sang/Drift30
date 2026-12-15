# NOM-03 plan

- 데이터
  - `Item_Loom`(id `loom`, 한 칸 1, `plantPrefab` = Loom, 처음 놓음 "이제 천을 짤 수 있겠어.", 그림 임시 = 제작대), `Item_Cloth`(id `cloth`, 20, 임시 = 실 그림), `Item_Stake`(id `stake`, 20, 임시 = 판자 그림).
  - `Recipe_Loom`(판자 4·나뭇가지 6·밧줄 3 → 베틀 1, 놓기 프리팹 없음 = 인벤토리로), `Recipe_Cloth`(실 4 → 천 1), `Recipe_Stake`(통나무 1 → 말뚝 2).
  - `CraftingConfig`: `workbenchRecipes`에 베틀·말뚝 맨 아래, 새 `loomRecipes`(천)·`loomTitle` "베틀"·`loomReach` 2. `RecipesFor`·`TitleFor`·`ReachFor`(목록 종류별).
  - `Prefabs/Loom.prefab`: Workbench.prefab 복제, `Workbench.source = Loom`, `SaveTag` "Loom".
- 놓는 방식: 기획서 "만들면 인벤토리에 들어오고 커서에 들고 놓는다"를 따라 은신처(NOM-01)와 같은 `plantPrefab` 길을 쓴다. 지금 제작대는 제작법의 `placePrefab`으로 만들자마자 놓기로 들어가는 방식이라 다르다(제작대는 그대로 둠).
- 로직 (창 로직 공유)
  - `CraftingPanelUI.RecipeSource`에 `Loom` 추가(맨 끝 — 씬에 저장된 숫자가 안 바뀌게).
  - `Workbench`: `source`(어느 목록 창을 여는지). 베틀도 같은 컴포넌트.
  - `WorkbenchUser`: 거리를 `config.ReachFor(bench.Source)`로, 지금 연 것 `Current`.
  - `WorkbenchWindowUI`: `source` 칸. 연 것의 목록이 같을 때만 보인다. 제목 = `TitleFor`. 씬에 베틀 창을 하나 더 둔다(제작대 창 복제).
  - 처음 놓음 혼잣말: `ItemData.firstPlaceLine`, `PlayerPlacer.LastPlacedItem`, `FirstFindTracker.FirstPlaced`(키 `placed:<id>`, 처음 얻은 목록과 같이 저장), `FloatingMessageUI`가 차례 기다림으로 띄움.
- 저장: 코드 변경 없음(SaveTag 놓인 것·처음 얻은 목록).
- 확인: 콘솔 0건, 플레이 모드 상태 값으로 수용 기준 1~4, 1920×1080·홀수 창 캡처.
