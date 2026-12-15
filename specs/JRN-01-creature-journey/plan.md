# JRN-01 plan

- `WinterConfig`(Data)를 넓힌다(에셋·장면 참조를 그대로 쓰려고 이름 유지): `JourneyStage` 열거(Asleep/Omen/Moving/Winter/Quiet), `JourneyLeg[]`(종류, 바퀴별 날 수 배열 — 마지막 값 되풀이, 색조 여부, 새벽 혼잣말 배열), 바퀴별 추위 배율 배열, 겨울 끝 알림 문구, 흔들림 값(간격 45·길이 4·예고 2·속도 0.4·예고 혼잣말). 옛 omenStartDay/omenDays/winterDays는 뺀다.
- `WinterCycle`(World): 날짜 → (바퀴, 단계 번호, 단계 안 날짜) 계산. `Current`(JourneyStage)·`Lap`·`ColdMultiplier`. event `StageChanged`, `DawnLine(string)`, `WinterStarted`, `WinterEnded`. 정적 `CampfireBurnRate`·`RegrowPaused`는 그대로.
- `GroundShake`(World, 새로, Systems 오브젝트): 이동 단계에서 `TimeManager.TimeOfDay`로 흔들림 구간을 계산(저장 없이 이어짐). 정적 `IsShaking`·`MoveSpeedFactor`, event `Warned(string)`·`ShakingChanged(bool)`.
- 플레이어(스크립트만, 오브젝트는 그대로): `PlayerMover` 속도 × `MoveSpeedFactor`, `PlayerToolUse`·`PlayerPickup.TryPickupNearest` 흔들리는 동안 막음.
- 기존 고침: `ColdExposure` 피해 × `ColdMultiplier`, `DayBannerUI` 겨울 끝 알림, `FloatingMessageUI` 새벽 혼잣말·흔들림 예고(새 `GroundShake` 참조), `DayClockUI` 이벤트 형 맞춤.
- 확인: 콘솔 0건, `Restore`로 날짜 옮겨 6·7·9·12~17·23·40일 상태, 흔들림 구간 속도·막힘, 저장 → 이어하기, 1920×1080·홀수 창 캡처.
