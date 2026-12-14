# END-01 tasks

- [x] T001 `EndingConfig` SO + 에셋
- [x] T002 `DeepRift`(자리 계산·열림 event) + 틈 프리팹(임시 그림)
- [x] T003 `EndingController`(확인·엔딩·저장 지움·제목으로)
- [x] T004 `WorkbenchUser`·`WorkbenchPromptUI` 틈 분기, `FloatingMessageUI` 열림 혼잣말
- [x] T005 `EndingUI`(확인 창·엔딩 글 차례로·[제목으로])
- [x] T006 Island 씬 연결, 콘솔 0건
- [x] T007 그림 요청서 `docs/art/requests/Drift30_DeepRift.md` + artloop → v1 `docs/images/inbox/Drift30_DeepRift_v1.png`, 격자 시트 `Unity/Temp/McpShots/END01_art_v1_sheet.png` → 사용자 승인(2026-12-14) → `Art/Sprites/Drift30_DeepRift.png`에 덮어씀(PPU 928, 기준점 바닥 가운데), 캡처 `Temp/McpShots/END01_rift_v1_1920x1080.png`·`END01_rift_v1_1279x719.png`, 콘솔 에러 0건
- [x] T008 MCP 측정(2026-12-14, 상태 값, `Application.runInBackground = true`):
  - 기준 1: 1일째 open=False, `Restore(8, 끝 1초 전)` → 8일째 open=False → 9일째 새벽 open=True, 혼잣말 표시. 틈 (7, 21.5), 시작 (16.5, 3.5), 거리 약 20칸
  - 기준 2: `RiftIsTarget`=True, [E] "재우기" 캡처. RequestConfirm → timeScale 0·PlayerMover/PauseMenuUI 꺼짐, 확인 창 캡처 → [그만둔다] → timeScale 1·조작 켜짐
  - 기준 5: Capture → JSON → PendingSave로 다시 불러오기 → 9일째, 같은 자리(7, 21.5), 틈 1개, 혼잣말 없음
  - 기준 3: [재운다] → IsOver, 저장 지워짐, 줄 차례로(중간 캡처), 마지막 "9일 만에 생물을 떠났다" + [제목으로]
  - 기준 4: [제목으로] → Title 씬, 버튼은 [새로 시작]뿐, HasSave=False
  - 캡처 `Temp/McpShots/END01_rift_gameview2.png`·`END01_confirm_1920.png`·`END01_ending_mid.png`·`END01_ending_1920x1080.png`·`END01_ending_1279x719.png`(Game 창 크기 잠시 바꿨다 되돌림). 첫 측정에서 틈이 남쪽 나무에 가려 `clearSouth` 조건을 더함(`END01_rift_gameview.png`)
  - save.json은 `Temp/McpShots/save_backup_END01.json`으로 백업 후 되돌림. 콘솔 에러 0건
- [x] T009 HANDOFF 갱신, 커밋
