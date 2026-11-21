# Feature Specification: SAV-01 저장·이어하기

**Feature Branch**: `sav-01-save` | **Created**: 2026-11-21 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/SAV-01-save.md` (2026-11-21 확정)

## User Scenarios & Testing
1. 새벽마다 자동, Esc 메뉴 [저장]으로 저장 → "저장됨". `save.json` 하나.
2. 시작 화면(「표류」, [이어하기](저장 있을 때), [새로 시작](저장 있으면 확인)).
3. 이어하기: 같은 시드 섬 + 바뀐 것(자원 상태·떨어진 아이템·제작대·모닥불·묘목·자란 나무), 날짜·시각, 플레이어 위치·배고픔·체력, 인벤토리·손 칸·커서.
4. Esc 메뉴: [계속하기] [저장] [시작 화면으로](확인), 열려 있는 동안 시간 멈춤.
5. 쓰러지면 저장 삭제, [처음부터] = 새 섬.

## Requirements
- **FR-001**: `SaveData`(형식 번호), `SaveSystem`(JsonUtility, persistentDataPath/save.json), `GameSession`(시작 화면 → 섬 씬 전달), `SaveCatalog`(아이템 id·프리팹 id).
- **FR-002**: `SaveTag`(생성 순번 또는 놓은 프리팹 id), `SaveManager`(모으기·되살리기·새벽 자동 저장·죽으면 삭제·`Saved`).
- **FR-003**: 상태 되살리기 함수: `ResourceNode`, `HandHarvestable`, `Campfire`, `Sapling`, `TimeManager`, `SurvivalStats`, `PlayerEquipment`, `HeldItem`, `IslandBuilder`(저장 시드).
- **FR-004**: `Title` 씬·`TitleMenuUI`, `PauseMenuUI`, `SaveNoticeUI`, 게임 오버 단추 "처음부터".

## Success Criteria
- 세부 기획서 7장 수용 기준 5개, 콘솔 0건.
