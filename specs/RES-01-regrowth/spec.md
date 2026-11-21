# Feature Specification: RES-01 자원 재생성

**Feature Branch**: `res-01-regrowth` | **Created**: 2026-11-21 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/RES-01-regrowth.md` (2026-11-21 확정)

## User Scenarios & Testing
1. 열매 덤불 180초 뒤 다시 열림. 잔가지 덤불(2곳) 나뭇가지 2개, 120초 뒤 다시.
2. 나무를 다 베면 씨앗 0개 25%·1개 50%·2개 25%.
3. 씨앗을 커서에 들면 심기 미리보기, 땅 클릭 → 걸어가 심기(씨앗 1 빠짐). 버리기는 끌어서. 우클릭 되돌리기.
4. 묘목(지나갈 수 있음) → 2번째 새벽에 나무(플레이어가 칸에 있으면 비킬 때까지 미룸).

## Requirements
- **FR-001**: `HandHarvestable` 재생성 배율(`RegrowthConfig`), `Node_BerryBush.regrows` 켬, `Node_TwigBush`.
- **FR-002**: `ResourceNodeData.seedItem`·`seedChances`, `ResourceNode`가 씨앗도 떨어뜨림.
- **FR-003**: `ItemData.plantPrefab`, `PlayerPlacer` 심기 모드(커서의 씨앗을 따라 미리보기, 놓을 때 `HeldItem.ConsumeOne`), `HeldItemCursorUI`는 심을 수 있는 것의 땅 클릭을 버리기로 쓰지 않음.
- **FR-004**: `Sapling`(새벽마다 날 수, 다 자라면 나무 프리팹), `SaplingTender`(놓인 묘목에 TimeManager 연결), 나무 프리팹 `Prefabs/CoastalTree`.

## Success Criteria
- 세부 기획서 8장 수용 기준 5개, 콘솔 0건.
