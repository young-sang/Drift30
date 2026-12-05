# WIN-01 tasks

- [x] T001 WinterConfig·WinterCycle
- [x] T002 SurvivalStats.TakeDamage, ColdExposure
- [x] T003 Campfire 남은 시간 방식 + 겨울 배율
- [x] T004 HandHarvestable 남은 시간 방식 + 겨울 멈춤, HandHarvestData.pausesInWinter(열매·잔가지 덤불 켬)
- [x] T005 WinterTintUI·ColdWarningUI·DayBannerUI·DayClockUI·FloatingMessageUI
- [x] T006 `Data/WinterConfig.asset`, 장면 연결(Systems에 WinterCycle, Player에 ColdExposure, NightOverlay에 WinterTint(맨 아래)·ColdEdge(맨 위))
- [x] T007 측정(날짜를 하루 끝으로 옮겨 새벽을 자연스럽게 넘김): 4일 징조·색조 0.08 / 5일 색조 0.16·혼잣말 "바람이 차가워졌어." / 6일 "6일째" 뒤 "겨울이 왔다", 시계 "새벽 · 겨울", 모닥불 배율 2·덤불 멈춤 켜짐 / 겨울 낮 보호 밖 7.4초에 체력 -0.74(0.1/초), 테두리 켜짐 / 모닥불 2칸 곁 3초 체력 변화 없음·테두리 꺼짐·남은 시간 6초 줄어듦(2배) / 겨울 밤 3.2초에 -1.58(0.5/초) / 열매 덤불 남은 시간 180 그대로, 건초는 줄어듦 / 8일 상태 AfterWinter, 색조·테두리·"겨울" 사라짐, 모닥불 배율 1, 열매 덤불 다시 줄기 시작, 20일도 AfterWinter. 콘솔 에러·경고 0건. save.json은 `Temp/McpShots`에 백업 후 되돌림
- [ ] 확인 못 함: 홀수 크기 창 캡처, 저장 → 이어하기(상태는 날짜로 다시 계산하므로 코드상으로만 확인)
- [ ] (덤, 범위 밖) `Restore`로 시각을 옮기면 시계 아래 글자가 바뀌지 않음(측정 중 밤에 "새벽 · 겨울"로 보임) — 평소 흐름에서는 시간대가 바뀔 때 고쳐짐
