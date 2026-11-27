# SUR-03 plan

- 먼저 장면(`Island.unity`)·프리팹에서 `DarknessDanger`·`DarknessWarningUI` 컴포넌트와 그 UI 오브젝트를 MCP로 지운다(스크립트를 먼저 지우면 Missing Script가 남음).
- `SurvivalStats`에서 `darkness` 필드·구독·회복 조건을 뺀다. `TorchBurner` 주석의 DarknessDanger 언급을 고친다.
- 스크립트 2개(+ .meta)를 지우고, `SurvivalConfig`의 어둠 필드·속성·OnValidate 줄을 지운다(에셋의 남은 직렬화 값은 Unity가 다음 저장 때 버림).
- `TimeConfig.asset`의 `nightBrightness`를 0으로.
- 확인: 콘솔 0건, 밤으로 시각을 옮겨 불빛 밖에서 체력 변화 없음·회복됨, 1920×1080 캡처로 깜깜한 밤과 횃불 빛.
