# JRN-01 tasks

- [x] T001 WinterConfig 단계 목록(`JourneyLeg[]`)·바퀴별 추위 배율·흔들림 값·겨울 끝 문구, 에셋 값 저장(옛 omenStartDay·omenDays·winterDays·omenLines는 뺌)
- [x] T002 WinterCycle 바퀴·단계 계산(`Locate`), `DawnLineSpoken`·`WinterStarted`·`WinterEnded`·`StageChanged(JourneyStage)`, `Lap`·`ColdMultiplier`
- [x] T003 GroundShake(정적 `IsShaking`·`MoveSpeedFactor`, event `Warned`·`ShakingChanged`), Island `Systems`에 붙임
- [x] T004 PlayerMover 속도 × 배율, PlayerToolUse·PlayerPickup.TryPickupNearest 흔들리는 동안 막음 (Player 오브젝트는 그대로)
- [x] T005 ColdExposure × 바퀴 배율, DayBannerUI 겨울 끝 알림, FloatingMessageUI 새벽 혼잣말·흔들림 예고(`groundShake` 참조 연결), DayClockUI 형 맞춤
- [x] T006 측정(플레이 모드, 날짜를 하루 끝으로 옮겨 새벽을 넘김, 이벤트를 콘솔에 적어 확인):
  - 날짜 계산 1~45일: 겨울 7~8·23~25·40~43, 4·5바퀴째 겨울 58~61·76~79(18일 바퀴 되풀이)
  - 6일: 새벽 "땅이 걷기 시작했어." / t=39 "또 온다…" / t=41~45 흔들림(4초), 흔들리는 동안 이동 속도 1.6(평소 4, ×0.4), `TryPickupNearest` true를 돌려주고 줍기 시작 안 함
  - 7일: Winter, 색조 0.24, 모닥불 ×2, 덤불 멈춤, `WinterStarted`
  - 9일: Asleep, `WinterEnded` → 화면 "겨울이 지나갔다" (캡처)
  - 12·13일: 색조 0인 징조 + 혼잣말 2줄 / 14일 이동 / 15일 조용한 곳 + "…조용하네. 잠깐 쉬어 가는 걸까." / 17일 Asleep, 바퀴 2·추위 ×1.25
  - 23일 겨울 낮 보호 밖 체력 -0.125/초, 40일 -0.150/초(바퀴 3, ×1.5)
  - 저장 → 이어하기(Capture → `GameSession.PendingSave` → 씬 다시 불러오기): 6일 흔들림 중 → 이동·흔들림 그대로, 24일 → 겨울·×1.25, 32일 → 조용한 곳
  - 콘솔 에러·경고 0건. save.json(매 새벽 자동 저장)은 `Temp/McpShots/save_backup_JRN01.json`에 백업 후 되돌림
  - 캡처: `Temp/McpShots/JRN01_day9_winter_end_1920.png`, `JRN01_day6_shake_warn_line_1920.png`, 홀수 `JRN01_day6_1279x719.png`(카메라 렌더라 UI 없음)
- [ ] 확인 못 함: 흔들림 중 스페이스로 휘두르기가 막히는 것은 입력을 흉내 내지 않아 코드로만 확인(`PlayerToolUse.Update` 첫 줄). "또 온다…" 캡처는 같은 문구를 `Say`로 다시 띄워 찍음(실제 예고 발생은 로그로 확인)
