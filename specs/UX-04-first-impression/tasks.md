# UX-04 tasks

- [x] T001 쓰러진 이유: SurvivalStats·ColdExposure·GameOverController·SurvivalConfig·GameOverUI
- [x] T002 조작법 카드: MenuConfig·GameSession.ShowGuide·TitleMenuUI·GuideCardUI·PauseMenuUI
- [x] T003 Island 씬 연결(HUD/Pause 오브젝트에 GuideCardUI 추가 — config·root·font·조작 목록은 PauseMenuUI와 같게, PauseMenuUI.guideCard), 콘솔 에러 0건
- [x] T004 측정(2026-12-14, 플레이 모드 상태 값, `Application.runInBackground = true`, 입력은 `InputSystem.QueueStateEvent`):
  - 기준 1: `ShowGuide = true` + Island 다시 불러오기 → 카드 열림, `timeScale` 0, PlayerMover 꺼짐. [시작하기] onClick → 닫힘, `timeScale` 1, 조작 켜짐. 다시 `Show(true)` → Enter → 닫힘, `timeScale` 1. 에디터에서 Island 바로 플레이 때는 카드 없음
  - 기준 2: Save → `PendingSave = Load()` → 다시 불러오기(이어하기 경로) → 카드 없음. Esc → 메뉴 열림 → [조작법] → 카드 열림·`timeScale` 0 그대로 → Esc → 카드만 닫히고 메뉴 그대로 → [계속하기] → `timeScale` 1
  - 기준 3: `Restore(0, 0.5)` → 굶주림으로 쓰러짐, `LastDamageCause` Hunger, 화면 "1일째에 쓰러졌다" / "배고픔에 쓰러졌다.". [처음부터] → 카드 없음, 원인 None → `TakeDamage(1, Cold)`(ColdExposure가 부르는 것과 같은 호출) → "추위에 쓰러졌다."
  - 캡처: `Unity/Temp/McpShots/UX04_card_gameview.png`, `UX04_pause_card_1920x1080.png`·`UX04_pause_card_1279x719.png`, `UX04_gameover_hunger_1279x719.png`, `UX04_gameover_cold_1920x1080.png`
  - 측정 뒤 손질: 카드 상자를 불투명하게(뒤 메뉴 버튼이 비침), Esc 메뉴에서 열면 버튼 글 [돌아가기](`MenuConfig.guideCloseText`) — 빌드에서 확인
  - 콘솔 에러 0건(MCP 캡처 때마다 나는 Unity 내부 "PlayerLoop ... called recursively" 5건은 지우고 다시 컴파일해 0건 — NOM-04와 같은 현상)
- [x] T005 `.gitignore`에 `/Builds/`, Windows 64bit 빌드(59.6초·317MB), 실행 확인 10항목 모두 통과 → `build-check.md`
- [x] T006 HANDOFF 갱신, 커밋
