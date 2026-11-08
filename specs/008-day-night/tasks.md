# Tasks: 008 낮/밤·체온·쉬기

**Tests**: 자동 테스트 코드는 만들지 않는다(헌법). MCP 콘솔 확인과 `execute_code` 직접 실행. data-model은 spec Key Entities와 plan으로 대신한다.

경로는 `Unity/Assets/` 기준.

## Phase 1: 시간·체온

- [x] T001 `SurvivalConfig` 시간대·밝기·해질녘·쉬기 값, `ItemData` 들고 다니는 빛
- [x] T002 `TimeManager`, `DayNightLighting`
- [x] T003 `SurvivalStats` 시간대 구독·해질녘·쉬기, `GameOverController` 날짜

## Phase 2: 쉬기·횃불

- [x] T004 `Shelter`(Interactable), `ShelterRest`, `ResourceGatherer` 쉬기 분기
- [x] T005 `TorchHolder`, `InventoryWindowUI` 횃불 클릭, `FloatingTextUI` 안내

## Phase 3: UI

- [x] T006 `DayClockUI`, `DayBannerUI`, `TorchTimerUI`, `RestOverlayUI`

## Phase 4: Unity (MCP 연결 필요)

- [x] T007 컴파일·콘솔 0건
- [x] T008 씬: GameSystems에 TimeManager, Global Light에 DayNightLighting, Player에 ShelterRest·TorchHolder(빛), HUD 4개, ×N 위치, 참조 연결, 횃불 ItemData 값
- [x] T009 `execute_code`로 시간대 경계·날짜·밝기·체온(해질녘·밤)·쉬기·횃불 측정, 화면 캡처(밤·횃불·모닥불). 해질녘 캡처는 Linear 보정 전이라 쓰지 않음. 캡처에서 밤이 덜 어두운 것을 보고 밝기를 Linear로 바꿔 넣게 고침
- [x] T010 HANDOFF 갱신, 플레이 테스트 절차, 커밋
