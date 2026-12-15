# SYS-04 tasks

- [x] T001 `JourneyStage` 값 고정(Asleep 0, Omen 1, Winter 3, Quiet 4)·`Moving` 삭제, `WinterConfig`(.cs/.asset) 이동 칸 두 개·흔들림 값 삭제, 징조 2→3일, 날씨 문구
- [x] T002 `GroundShake.cs`(+meta) 삭제, `PlayerMover`·`PlayerPickup`·`PlayerToolUse`·`FloatingMessageUI` 참조 삭제
- [x] T003 `DeepRift.FindSpot`에 해변(4방향 중 바다) 조건 — 규칙+해변 → 해변 → 아무 땅 순. `EndingConfig`(.cs/.asset) 구조선 문구·폭 1·[E] "배 부르기". 이름(`DeepRift`·`riftPrefab` 등)은 참조 보존 위해 그대로, 주석만 정리(`EndingUI`·`EndingController`·`WorkbenchUser`·`WorkbenchPromptUI`·`WinterCycle`)
- [x] T004 틈 그림·원본·요청서 삭제. 요청서 `docs/art/requests/Drift30_RescueFlag.md` + artloop → v1 `docs/images/inbox/Drift30_RescueFlag_v1.png`, 격자 시트 `Unity/Temp/McpShots/SYS04_art_v1_sheet.png` → 사용자 승인(2026-12-15, 1칸) → `Art/Sprites/Drift30_RescueFlag.png`(1031×1412, PPU 1031, 기준점 막대 밑동 (0.40, 0.02)), 프리팹 `DeepRift.prefab` 그림 교체·콜라이더 0.5×1.5×0.5
- [x] T005 Island 씬: GroundShake는 Systems 오브젝트의 컴포넌트였음 → 그 컴포넌트와 `FloatingMessageUI.groundShake` 참조만 빠짐(씬 diff 16줄 삭제). 콘솔 에러 0건
- [x] T006 MCP 측정(2026-12-15, `Application.runInBackground = true`, `TimeManager.Restore`):
  - 기준 4: `Locate(1~44)` → 징조 4~6·12~14·20~22·29~31·37~39, 겨울 7~8·23~25·40~43(이전과 같음), 조용한 곳 15~16·32~33
  - 기준 2: 6일째 stage=Omen, 색조 0.16, 흔들림 코드 없음
  - 기준 1: 새벽 혼잣말 표(위)와 엔딩 글 모두 날씨·배 문구. 코드·에셋·씬에 플레이어에게 보이는 "생물"·"땅이 걷"·"숨소리" 없음(grep)
  - 기준 3: 9일째 새벽 "수평선에 배가 보여! 해변으로 가야 해." → 표식 (23.5, 20.5) Beach 칸, 시작 (13, 3). 시드 50개 모두 해변·규칙 만족, 시작에서 최소 18칸. [E] 배 부르기(`RiftIsTarget`) → 확인 창(timeScale 0) → [그만둔다] → [배를 부른다] → 저장 지움 → 두 줄 + "9일 만에 섬을 떠났다" + [제목으로] → Title, 버튼 [새로 시작]뿐
  - 기준 5: 바꾸기 전 save.json(백업)을 Day 9·Day 6(옛 이동 날)으로 PendingSave → 에러 없음, 9일째 표식 1개 같은 시드 자리 Beach, 6일째 Omen
  - 캡처 `Unity/Temp/McpShots/SYS04_flag_1920x1080.png`·`SYS04_confirm_1920x1080.png`·`SYS04_ending_1920x1080.png`·`SYS04_ending_1279x719-1.png`(Game 창 크기 잠시 바꿨다 되돌림)
  - save.json은 `Temp/McpShots/save_backup_SYS04.json`으로 백업 후 되돌림. 콘솔 에러 0건(측정 중 MCP 캡처의 PlayerLoop 재귀 경고 5건은 지운 뒤 다시 컴파일해 0건)
- [x] T008 [E] 배 부르기 높이 1 → 1.8(`EndingConfig.asset` promptHeight, 메인 세션 요청). 깃발 꼭대기 위에 떠 그림과 겹치지 않음: `Unity/Temp/McpShots/SYS04_prompt_1920x1080.png`·`SYS04_prompt_1279x719.png`. 측정용 Game 창 크기 항목 "SYS04 odd" 지움. 콘솔 에러 0건
- [x] T007 문서 표시(DIR-01·DIR-02·JRN-01·END-01), PLAYTEST ⑨·⑫, HANDOFF, 커밋
