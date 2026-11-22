# UX-03 tasks

- [x] T001 GameSpeed 에디터에서만 빨리 감기
- [x] T002 측정: 에디터 keysEnabled=true, F2 → timeScale 5·Changed 1회, F1 → 1. 빌드 조건(keysEnabled=false)에서 F3 → timeScale 1·Changed 0회(배속 표시 안 뜸). 콘솔 0건, save.json 백업·되돌림
- [x] T003 (덤) 플레이 중 다시 컴파일될 때 `InteractionHighlighter` ArgumentNull(블록이 비어 있음) → 쓰기 직전에 없으면 만들게 고침. 원인은 AI가 플레이 중인지 확인하지 않고 다시 컴파일한 것
