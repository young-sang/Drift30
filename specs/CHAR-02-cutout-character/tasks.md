# 플레이어 캐릭터 다시 만들기 구현 태스크

## 준비

- [x] T001 확정 기획, 기존 플레이어 에셋 삭제, 브랜치 `docs/design/CHAR-02-cutout-character.md`

## 그림

- [x] T002 전신 시안(앞·옆·뒤) 요청·생성 → 사용자 확인(v2, 2026-12-08) `docs/art/requests/Drift30_RibbonTurnaround.md`
- [x] T003 부위: 시트를 새로 받지 않고 확정 시안을 잘라 씀 `tools/artloop/rig_cut.py` (옆 몸통·치마만 따로 받아 가려진 곳 보강)
- [x] T004 부위 자르기·관절 기준점(`docs/art/guides/ribbon_rig_layout.json`) `tools/artloop/` → `Unity/Assets/Art/Sprites/Player/Ribbon/`

## US1 · 서기·걷기

- [x] T005 [US1] 리그 프리팹 조립(3방향) 및 서 있는 모습 확인 → 사용자 확인(2026-12-13) `Unity/Assets/Art/Sprites/Player/Ribbon/RibbonRig.prefab` (조립 본문 `tools/artloop/unity/ribbon_rig_build.cs.txt`, PPU 632 = 키 190px, 부위 사이 빈틈 메우기 `rig_cut.py` seal)
- [x] T006 [US1] 서기·걷기 클립 3방향 → 사용자 확인(2026-12-13) `Unity/Assets/Art/Sprites/Player/Ribbon/Clips/`, `RibbonRig.controller` (키 값 `tools/artloop/unity/ribbon_clips_build.cs.txt`)

## US2 · 동작과 도구

- [x] T007 [US2] 줍기·채집·휘두르기 클립 (2026-12-13, 키 값 `tools/artloop/unity/ribbon_actions_build.cs.txt`, 왼·오 뜯기는 같은 `SideGather`, 손 뼈대 `Tool` 칸)
- [x] T008 [US2] `PlayerDirectionalAnimation` 방향 반전·리그 전환, `PlayerToolCarry` 손 뼈대 도구 (휘두르기는 3방향 모두 `HoldOverride`, `ToolCarryPoses` 삭제)
- [x] T009 [US2] Island `Player` 연결 (2026-12-13: `Ribbon Visual` 스케일 1, 옛 SpriteRenderer·Animator·`Carrying Body`·`Held Tool` 제거, `RibbonRig` 자식, `HeldCursor` 플레이어 판정 = 리그 몸통·치마·머리)

## 검증

- [ ] T010 15상태 × 도구 조합, 1920×1080·홀수 창, 콘솔 에러 0건 `Unity/Temp/McpShots` — 일부 확인(2026-12-13): 서기·옆 왼쪽 반전+도끼, 실제 휘두르기 흐름(옆), 앞 휘두르기·뒤 줍기 자세, 1279×719, 에러 0건. 남은 것: 사용자 플레이 테스트(피드백 ②)
- [x] T011 작업 상태 기록 `docs/HANDOFF.md`
