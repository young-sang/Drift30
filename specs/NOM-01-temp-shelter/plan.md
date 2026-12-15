# NOM-01 plan

- 데이터
  - `ShelterData`(새 SO): 아이템, 잠 시간 배율 20, 안내 "자기"/"거두기", 문구(잠들었다…·잘 잤다.·은신처를 챙겼어.·짐이 꽉 찼어.·은신처가 무너졌어.), 덮개 진하기.
  - `ItemData.useCount`(새 칸): 쓸 수 있는 횟수(임시 은신처 3). `HasWear`·`WearMax`로 횃불(초)과 함께 묶어 `WearBar`가 둘 다 그린다. 있으면 한 칸 1개.
  - 에셋: `Item_Shelter`(아이콘 임시 = 밧줄, 땅 그림 임시 = 제작대), `Recipe_Shelter`, `CraftingConfig.workbenchRecipes` 맨 아래, `ShelterData`, `Prefabs/Shelter.prefab`(제작대 프리팹 모양 + `Shelter` + `SaveTag` "Shelter").
- 로직
  - `World/Shelter`: 펼친 은신처 하나. 정적 목록, 닳은 횟수(`Used`), `[E]`·막대 위치.
  - `Player/ShelterUser`: 가까운 은신처 찾기, `Use()` = 시간대로 자기/거두기, 잠(이동 끔·시간 배율·새벽 `PhaseStarted(Dawn)`에 깸 — `DayStarted`의 자동 저장보다 먼저 불려 닳은 값이 저장에 들어감), 부서짐, 쓰러지면 잠 끝. E 키는 읽지 않는다.
  - `WorkbenchUser`(고침): E를 누르면 제작대와 은신처 중 더 가까운 쪽. 자는 동안 E 무시.
  - `PlayerPlacer`(고침): 커서에서 쓴 것의 닳은 값을 `LastPlacedUsed`로 남겨, `ShelterUser`가 `Placed`에서 은신처에 넘긴다.
  - `ColdExposure`(고침, JRN-01 담당): 자는 중이면 추위 없음.
  - `SaveData.PlacedSave.Used` + `SaveManager` 저장·복원.
- UI
  - `WorkbenchPromptUI`(고침): 더 가까운 대상 위에 [E] + "자기"/"거두기". 자는 동안 숨김.
  - `SleepOverlayUI`(새): 자는 동안 어두운 덮개 + 글자. 자식은 실행 때 만든다.
  - `ShelterWearUI`(새): 펼친 은신처마다 머리 위 막대(`WearBar`).
  - `FloatingMessageUI`(고침): `ShelterUser.Said` 구독.
- 씬(MCP): Player에 `ShelterUser`, HUD에 `SleepOverlayUI`·`ShelterWearUI`, 기존 컴포넌트의 새 참조 연결.
- 확인: 콘솔 0건, 플레이 모드 상태 값으로 수용 기준 1~5, 1920×1080·홀수 창 캡처.
