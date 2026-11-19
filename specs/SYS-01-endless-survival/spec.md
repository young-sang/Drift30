# Feature Specification: SYS-01 끝없는 생존 전환

**Feature Branch**: `sys-01-endless-survival`

**Created**: 2026-11-19

**Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: 확정된 세부 기획서 `docs/design/SYS-01-endless-survival.md` (2026-11-19 확정)

## User Scenarios & Testing *(mandatory)*

### User Story 1 - 30일이 지나도 날이 계속 온다 (Priority: P1)

30일째 밤이 끝나면 결말 없이 31일째 새벽이 오고 "Day 31"이 뜬다. 날짜에 위 한도가 없다. 게임이 끝나는 길은 체력 0(게임 오버) 하나다.

**Acceptance Scenarios**:

1. **Given** 30일째 밤, **When** 밤이 끝나면(F4로 건너뛰어도), **Then** 결말 화면 없이 "Day 31"이 뜨고 조작이 그대로 된다.
2. **Given** 31일째 이후, **When** 새벽이 오면, **Then** 자동 저장되고 [마지막 새벽부터]로 그날 새벽부터 이어진다.

---

### User Story 2 - 구조 봉화와 결말이 없다 (Priority: P1)

제작 창에 구조 봉화가 없다(10종). 봉화·구조선·결말 화면에 쓰던 스크립트·프리팹·그림·에셋과 씬 오브젝트를 지운다.
봉화가 놓인 예전 저장을 이어하면 봉화만 빠지고 나머지는 그대로 불러온다(재료 반환 없음).

**Acceptance Scenarios**:

1. **Given** 가방·제작 창, **When** 제작 목록을 보면, **Then** 10종이고 구조 봉화가 없다.
2. **Given** 봉화가 들어 있는 저장 파일, **When** 이어하면, **Then** 오류 없이 불러오고 봉화만 없다.

---

### User Story 3 - 제목과 게임 오버 화면 (Priority: P2)

시작 화면 제목은 "표류". 게임 오버 화면은 "게임 오버" 제목과 [마지막 새벽부터] [처음부터] 버튼만 보이고 날수 문구는 없다.

**Acceptance Scenarios**:

1. **Given** 플레이 시작, **When** 시작 화면이 뜨면, **Then** 제목이 "표류"다.
2. **Given** 체력 0, **When** 게임 오버 창이 뜨면, **Then** 날수 문구 없이 제목과 버튼 두 개만 있고 둘 다 동작한다.

### Edge Cases

- 30일째 밤 끝과 체력 0이 같은 순간: 게임 오버만 난다(결말이 없으므로 다툼 없음).
- 저장 아이템 목록에 빈 칸이 남으면 불러오기에서 오류가 날 수 있다 → `SaveConfig` 목록에서 봉화를 지운다.
- `Beach` 타일맵과 `ItemData.requiresBeach` 판정은 이번 범위에서 그대로 둔다(쓰는 아이템이 없을 뿐).

## Requirements *(mandatory)*

- **FR-001**: `TimeManager`는 날짜를 한도 없이 진행한다. `FinalNightEnded`, `IsFinished`를 없앤다.
- **FR-002**: `SurvivalConfig.survivalDays`를 없앤다.
- **FR-003**: `EndingController`, `RescueCutscene`, `EndingUI`, `RescueBeacon` 스크립트와 봉화 프리팹·그림(`RescueBeacon_A/B`, `RescueShip`, `Icon_RescueBeacon`)·`Item_RescueBeacon`·`Recipe_11_RescueBeacon`, 씬의 결말 창·구조선·결말 컴포넌트를 지운다.
- **FR-004**: `PlaceablesConfig`의 봉화 값(빛 반경·문구)을 없앤다. `SaveConfig`·제작 목록에서 봉화를 뺀다.
- **FR-005**: `TimeScaleIndicatorUI`는 결말 구독을 없앤다.
- **FR-006**: 시작 화면 제목 "표류". 게임 오버 화면의 날수 줄을 없앤다(`GameOverUI.dayLabel`·`dayFormat` 제거).
- **FR-007**: 제작 횟수(`Crafter.CraftCount`)와 저장 형식은 그대로 둔다.

## Success Criteria *(mandatory)*

- **SC-001**: 세부 기획서 7장 수용 기준 5개를 모두 통과한다.
- **SC-002**: 컴파일·플레이 모드 콘솔 에러 0건, 씬에 Missing Script 없음.
