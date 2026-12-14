# END-01 plan

- `EndingConfig`(Data, 새 SO `Data/EndingConfig.asset`): 열리는 날 9, 열림 혼잣말, 자원과 떨어질 거리 1.5, 틈 폭 2칸, 틈 프리팹, E 거리, [E] 동작 글자, 확인 문구·단추 글자, 엔딩 글 3줄 + "{0}일 만에 생물을 떠났다", [제목으로], 줄 사이 시간, 제목 씬 이름.
- `DeepRift`(World, 새, Systems 오브젝트): `TimeManager.DayStarted`를 받아 Day ≥ 열리는 날이면 틈을 놓는다. 첫 DayStarted(시작·이어하기)에서는 혼잣말 없이 조용히 놓고, 열리는 날 새벽을 지나며 열릴 때만 event `Opened(string line)`. 자리는 `IslandBuilder.Layout`(시드로 다시 만들어짐)에서 계산: 가로로 붙은 땅 칸 두 개, 두 칸 가운데가 모든 자원과 1.5칸 이상, 남쪽 3칸 안에 나무 없음(가림 방지, 측정 중 추가), 시작 칸에서 가장 먼 것(없으면 거리 조건 없이 가장 먼 것). 정적 계산 함수 `FindSpot(layout, config)`. `IsOpen`·`Spot`·`DistanceTo(Vector3)`(두 칸 선분까지의 땅 위 거리)·`PromptPoint`.
- 틈 프리팹 `Prefabs/DeepRift.prefab`: 루트(BoxCollider 2×1칸 — 걸어 들어가지 못하고 놓기도 막힘) + 그림 자식(Sprites-Default, 기울기는 다른 설치물과 같게). 그림은 임시 → 승인 뒤 교체.
- `EndingController`(Survival, 새): `RequestConfirm()` — 시간 멈춤·조작 끔(Esc 메뉴 `PauseMenuUI`도 이 목록으로 꺼서 Esc가 엔딩 창에만 가게), event `ConfirmOpened`. `Cancel()` 되돌림. `Confirm()` — `SaveSystem.Delete()`, `GameSpeed.Lock()`, `IsOver`, event `Ended(int day)`. `ToTitle()` — 제목 씬.
- `WorkbenchUser` 고침: `[SerializeField] DeepRift rift`, `[SerializeField] EndingController ending`, `RiftIsTarget`(틈이 열렸고 손 거리 안이며 제작대·은신처보다 가까움), E가 그쪽이면 `ending.RequestConfirm()`. `WorkbenchPromptUI` 고침: 틈이 대상이면 틈 위에 [E] + "재우기".
- `EndingUI`(UI, 새, HUD에): 확인 창(문구 + [재운다] [그만둔다], Enter = 재운다? → 아님, Esc = 그만둔다) + 엔딩 판(덮개, 줄이 `Time.unscaledDeltaTime`으로 차례로 나타남, 마지막에 [제목으로]). 게임 오버 화면과 같은 MenuWidgets 틀.
- `FloatingMessageUI` 고침: `DeepRift.Opened` 구독 하나(차례 기다림).
- 저장 코드 변경 없음. GAME_SPEC 변경 없음.
- 확인: 콘솔 0건, `Restore(8, 끝 직전)`으로 9일째 새벽 넘기기, E 확인 창, [그만둔다]/[재운다], 엔딩 글·날짜, 제목 [이어하기] 없음, Capture → PendingSave 이어하기 뒤 같은 자리, 1920×1080·홀수 창 캡처.
