# UX-01 tasks

- [x] T001 SpeechConfig + FloatingMessageUI 말 대기열(대답 끊기·처음 얻음 대기·길이별 시간·떠오름)
- [x] T002 ItemData.firstFindLine, FirstFindTracker, SaveData.FoundItems 저장·불러오기
- [x] T003 PeekTarget(줍기·뜯기·휘두르기) + InteractionHighlighter
- [x] T004 ItemNameTooltipUI + SlotHover(인벤토리·장비 칸)
- [x] T005 문구 교체(말 목록), craftedManyFormat
- [x] T006 글꼴 지정(Island·Title), 말 라벨 테두리
- [x] T007 씬·데이터 연결, MCP 측정, 콘솔 0건

측정 결과 (2026-11-22):
- 대상 표시: 곁의 조약돌이 PeekTarget·밝힘 대상, `_Color` 1.3. 캡처에서 밝힌 조약돌 평균 (115,102,89) / 다른 조약돌 (88,78,68) ≈ 1.3배. 맨손 + 나무 곁 = 표시 없음, 돌도끼를 들면 나무가 1.3배.
- 처음 얻음: 새로 시작해 첫 조약돌 → "작은 조약돌. 모아 두자."(1.98초), 두 번째 조약돌 → 인벤토리 2개, 말 없음. Capture().FoundItems = [pebble], JSON 왕복 같음, 예전 저장(필드 없음)은 빈 목록.
- 말 차례: 처음 얻음 말 4개 → 1개 표시 + 대기 2개(가장 오래된 것 버림). 대답 "더는 못 들겠어."는 바로 끊고 들어감. 측정 중 끊긴 혼잣말이 사라지는 것을 발견 → 대기열 맨 앞에 다시 세우게 고침. 재측정: 대답 → "통나무다…" → "씨앗이야…" 순(t=1.5 → 7.1초).
- 칸 이름: 조약돌 칸에 올리면 칸 위 가운데 "조약돌"(Logbook), 빈 칸은 안 뜸, 장비 4칸에도 연결.
- 글꼴: Island의 font 필드 10곳·씬 글자 4곳, Title 1곳. 머리 위 말·시계 = PenJournal(말에 어두운 테두리), 나머지 Logbook. 1920×1080 캡처를 잘라 확인.
- 콘솔 에러·경고 0건. 측정 전 save.json 백업 → 측정 뒤 되돌림.
- 확인 못 한 것: 밤 모닥불 곁에서의 밝힘 구분, 홀수 크기 창(화면 위 UI는 캡처 경로가 달라 사용자 플레이 테스트로).
