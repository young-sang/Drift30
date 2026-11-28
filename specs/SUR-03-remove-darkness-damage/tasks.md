# SUR-03 tasks

- [x] T001 장면·프리팹에서 DarknessDanger·DarknessWarningUI 컴포넌트(와 경고 UI 오브젝트) 제거
- [x] T002 SurvivalStats 어둠 참조 제거, TorchBurner 주석 고침
- [x] T003 DarknessDanger.cs·DarknessWarningUI.cs 삭제, SurvivalConfig 어둠 값 제거
- [x] T004 TimeConfig.nightBrightness 0
- [x] T005 측정: 콘솔 에러·경고 0건(MCP 자체 WebSocket 경고만). 밤(400초, 밝기 0)에 불빛 밖에서 9초 동안 체력 50 → 50.9(타격 없음·회복됨), 붉은 테두리 없음. 불빛 없을 때 화면 완전히 깜깜, 시험용 NightLight(3칸)를 켜면 둘레만 보임. save.json 백업·되돌림. 홀수 크기 창 캡처는 하지 못함(Game 창 크기를 MCP로 바꾸지 못함)
- [x] T006 (피드백 2차) 체력 자연 회복 없앰: SurvivalStats 회복 분기·SurvivalConfig 값 3개·에셋 줄 지움. 측정: 배고픔 90·체력 50에서 2.5초 뒤 체력 50(그대로), 배고픔 0이면 7초쯤 뒤 체력 47.8(굶주림 피해 그대로). 콘솔 에러·경고 0건. save.json 백업·되돌림
- [ ] (덤, 범위 밖) 시각을 `Restore`로 옮기면 시계 아래 글자가 "새벽"으로 남음 — 이번 변경과 무관, 기록만
