# THR-01 tasks

- [x] T001 그림 요청서 5장(`docs/art/requests/Drift30_BeastWalk.md`·`Drift30_BeastBite.md`·`Drift30_ItemMeat.md`·`Drift30_ItemHide.md`·`Drift30_StoneSpear.md`) + artloop → v1 5장 `docs/images/inbox/`
- [x] T002 코드: `BeastConfig`, `Beast`, `BeastSpawner`, `Tool.Spear`, `DamageCause.Beast`, `ShelterUser` 잠 막기, `SaveData.BeastCount`, `FloatingMessageUI` 구독, `ToolUseConfig.needSpearMessage`
- [x] T003 에셋: Item_Meat·Item_Hide·Item_StoneSpear, Recipe_StoneSpear(손 목록 끝), BeastConfig.asset, Prefabs/Beast.prefab, 씬 연결, 임시 그림 `Art/Sprites/Temp/Temp_Beast*`·`Temp_ItemMeat/Hide`·`Temp_StoneSpear`
- [x] T004 콘솔 에러 0건 (측정 중 `PlayerToolUse.cs:126` NullReference 1건은 측정 코드가 대상 없이 휘두르기를 부른 것 — 게임 경로에서는 일어나지 않음. PlayerLoop 재귀 경고는 MCP 캡처 때 Unity 내부)
- [x] T005 측정(2026-12-15, 플레이 모드, 상태 값):
  - 기준 1: 2일째 해질녘·밤 없음(alive 0). 3일째 해질녘 으르렁 혼잣말 → 밤 시작 프레임에 (6.5, 13.5) 해변 칸, 플레이어에게서 14.9칸 → 다가옴. 6일째 밤 21.2칸에 나타남, 9일째 해질녘 으르렁. 최대: Spawn 5번 → 4마리
  - 기준 2: 1칸 안에서 t=17.91·19.91·21.91·23.91·26.07·28.07·30.07에 −15씩(85→0), 쓰러짐 원인 Beast, 게임 오버 "짐승에게 쓰러졌다." (`Temp/McpShots/THR01_gameover_ui.png`)
  - 기준 3: 돌창만 들개를 대상으로 고름(돌도끼·곡괭이·횃불 = 대상 없음 → "창이 있어야 해."). 실제 `Swing` 코루틴 3번 → struck 1·2·3 → 죽음, 고기·가죽이 ±0.2칸에 떨어짐. 주우면 각 1(한 칸 최대 10), 가죽 첫 줍기 혼잣말, 고기 먹기 47.7 → 72.7. 켜진 모닥불 1칸 옆 플레이어 → 들개는 모닥불에서 3.000칸에 멈추고 물지 않음 (`THR01_campfire_1920x1080.png`·`THR01_campfire_1279x719.png`)
  - 기준 4: 밤 + 들개 1 → `ShelterUser.Use` 거절 "밖에 뭔가 있어. 잘 수 없어.", 죽인 뒤 같은 호출로 잠(timeScale 20)
  - 기준 5: 들개 2 → Capture → JSON → PendingSave로 씬 다시 → 2마리. `BeastCount` 지운 옛 JSON → 0마리, 에러 없음 (`Temp/McpShots/THR01_capture*.json`)
  - 측정 중 고침: 프레임 간격이 길면 한 걸음이 플레이어를 지나쳐 겹쳐 섬 → 걸음을 멈출 자리까지 남은 거리로 자름
  - save.json `Temp/McpShots/save_backup_THR01.json`으로 백업 후 되돌림
- [x] T006 그림 v1 격자 시트 `Unity/Temp/McpShots/THR01_art_v1_sheet.png` → 2026-12-15 사용자가 5장 모두 승인.
- [x] T008 교체: `Art/Sprites/Drift30_BeastWalk.png`(칸 444×245 ×4, 알파 ≤ 40 점과 프레임 밖 점 지움)·`Drift30_BeastBite.png`(물기 개가 걷기보다 약 1.45배 크게 그려져 0.69배로 줄임, 칸 500×245 ×3), 둘 다 PPU 400·기준점 (0.5, 0.049) 발 아래. `Drift30_ItemMeat/Hide.png`(1254 정사각, PPU 1536), `Drift30_StoneSpear.png`(PPU 2164/1.2, 기준점 (0.5, 0.25)). BeastConfig 프레임·Beast.prefab 기본 그림·Item_Meat/Hide/StoneSpear·PlayerToolCarry.spear 연결. 캡처 `Unity/Temp/McpShots/THR01_art_1920x1080.png`·`THR01_art_1279x719.png`, 콘솔 0건. 임시 그림 `Art/Sprites/Temp/Temp_Beast*`·`Temp_ItemMeat/Hide`·`Temp_StoneSpear`는 이제 안 쓰임(지우기는 물어본 뒤)
- [x] T007 HANDOFF·PLAYTEST ⑬ 갱신, 커밋
