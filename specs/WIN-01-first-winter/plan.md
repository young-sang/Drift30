# WIN-01 plan

- `WinterConfig`(Data): 징조 시작일 4, 징조 일수 2, 겨울 일수 2, 날짜별 색조 세기, 색조 색, 혼잣말 2줄, 알림·시계 문구, 추위 피해(평소·밤), 보호 반경 3, 겨울 모닥불 배율 2, 테두리 색.
- `WinterCycle`(World): 날짜 → 상태(Asleep/Waking/Winter/AfterWinter). `StageChanged`, `OmenDay(int)` event. 다른 곳이 장면 참조 없이 읽도록 정적 값 `CampfireBurnRate`, `RegrowPaused`를 둔다(모닥불·덤불은 실행 중에 생겨 장면 참조를 받을 수 없음).
- `ColdExposure`(Player): 겨울이면 `Campfire.Active` 중 타는 것과의 XZ 거리로 보호를 보고, 밖이면 `SurvivalStats.TakeDamage`. `ExposedChanged` event.
- UI: `ColdWarningUI`(가장자리 `UiShapes.Vignette`, 정지 색), `WinterTintUI`(밤 덮개 아래 전체 색 덮개), `DayBannerUI`에 겨울 알림 이어 띄우기, `DayClockUI`에 "· 겨울", `FloatingMessageUI`에 징조 혼잣말.
- 기존 고침: `Campfire`·`HandHarvestable`을 절대 시각 대신 남은 시간을 줄여 가는 방식으로 바꿔 배율·멈춤을 받는다(저장 API `Remaining`/`RegrowRemaining`은 그대로). `HandHarvestData`에 `pausesInWinter`.
- 장면: MCP로 오브젝트·참조 연결, 에셋 값 입력.
- 확인: 콘솔 0건, 날짜를 `Restore`로 옮겨 4·5·6·8일 상태·색조·알림, 겨울 밖/모닥불 곁 체력, 모닥불 타는 속도, 덤불 멈춤, 1920×1080 캡처.
