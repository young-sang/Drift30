# NOM-02 plan

- 데이터
  - `Item_PlantFiber`(id `plant_fiber`, 한 칸 20, 처음 얻음 혼잣말), `Item_Thread`(id `thread`, 한 칸 20). 그림 임시: 섬유 = 마른 풀 그림, 실 = 밧줄 그림.
  - `Node_FiberGrass`(`HandHarvestData`): 섬유 ×2, 120초, 다시 자람, `pausesInWinter` 켬. 자란 그림 = `Drift30_FiberGrass`, 밑동 임시 = 마른 풀 밑동.
  - `Recipe_Thread`: 식물 섬유 ×3 → 실 ×1. `CraftingConfig` 기본 목록(손 제작) 맨 아래.
  - `Prefabs/FiberGrass.prefab`: `Hay.prefab`과 같은 모양(`CameraFacingSprite` + `HandHarvestable` + Visual), 데이터만 `Node_FiberGrass`.
  - `IslandGenConfig`: `ResourceKind.FiberGrass`(enum 맨 끝에 더함 — 저장된 에셋의 숫자가 안 바뀌게), 초원 비율 0.2·숲 0.1, 최소 6, 원천 = FiberGrass 프리팹.
  - `SpriteSizeTable`: `Drift30_FiberGrass` 폭 0.5칸(건초 0.43과 비슷한 키).
- 실 첫 제작 혼잣말 (UX-01과 부딪힘 처리)
  - UX-01 규칙 "제작으로 얻은 것은 혼잣말 없음"(`firstFindLine`)은 그대로 둔다. 대신 `ItemData`에 따로 `firstCraftLine` 칸을 둔다.
  - `FirstFindTracker.HandleCrafted`: 이번 판에 처음 얻은 결과물이고 `firstCraftLine`이 있으면 새 event `FirstCrafted`.
  - `FloatingMessageUI`: `FirstCrafted`를 "처음 얻음"과 같은 차례 기다림(`Say(line, false)`)으로 띄운다. 제작 대답 "실 완성!"은 끊고 들어가는 대답이라 먼저 뜨고, 혼잣말은 그다음 차례에 뜬다(구독 순서와 상관없이 — 혼잣말이 먼저 떴다면 대답이 끊고 들어가며 혼잣말을 맨 앞에 다시 세운다).
  - 처음 얻은 목록(`found`)은 줍기·제작이 같이 쓰므로, 실을 먼저 주웠다면(지금은 불가) 제작 혼잣말도 하지 않는다. 저장에 남아 이어하기 뒤에도 되풀이하지 않는다.
- 저장: 코드 변경 없음. 생성 자원은 `IslandBuilder`가 `SaveTag`를 붙이고, `SaveManager`가 `HandHarvestable`의 준비·남은 시간을 저장한다. 새 아이템은 `SaveCatalogSync`가 자동 등록.
  - 주의: 섬 생성 비율이 바뀌어 같은 시드도 배치가 달라진다. 이전 저장(생성 순번 기준)은 이어하기가 어긋날 수 있다.
- 확인: 콘솔 0건, 시드 50개 보장(에디터에서 `IslandGenerator` 직접 호출), 플레이 모드 상태 값으로 수용 기준 1~4, 1920×1080·홀수 창 캡처.
