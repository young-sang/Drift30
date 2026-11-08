# Tasks: 007 설치물

**Tests**: 자동 테스트 코드는 만들지 않는다(헌법). MCP 콘솔 확인과 `execute_code` 직접 실행. data-model은 spec Key Entities와 plan으로 대신한다.

경로는 `Unity/Assets/` 기준.

## Phase 1: 데이터·설치물 로직

- [ ] T001 `ItemData` 설치 프리팹·칸 크기, `PlaceablesConfig`, `SurvivalConfig.debugAlwaysNight`
- [ ] T002 `Interactable.GetPromptDetail`, `Campfire`, `CampfireVisual`, `RainCollector`, `Shelter`
- [ ] T003 `EnvironmentSensor`, `SurvivalStats` 체온 규칙(모닥불·거처·늘 밤)

## Phase 2: 놓기·E 처리·UI

- [ ] T004 `PlacementController`, `PlacementPreview`
- [ ] T005 `ResourceGatherer` 모닥불 연료·빗물받이, `Feedback` event
- [ ] T006 `InventoryWindowUI` 설치물 클릭, `GatherPromptUI` 상세 글자, `FloatingTextUI` Feedback

## Phase 3: Unity (MCP 연결 필요)

- [ ] T007 컴파일·콘솔 0건
- [ ] T008 설치물 그림(모닥불 켜짐 2장·꺼짐, 빗물받이, 2×2 천막), 프리팹 3개, `PlaceablesConfig` 에셋, ItemData 연결
- [ ] T009 씬: Player에 PlacementController·EnvironmentSensor, 미리보기 오브젝트, `Placeables` 부모
- [ ] T010 `execute_code`로 놓기 판정·모닥불 연료·체온·구운 열매·거처·빗물받이 측정, 화면 캡처
- [ ] T011 HANDOFF 갱신, 플레이 테스트 절차, 커밋
