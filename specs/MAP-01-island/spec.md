# Feature Specification: MAP-01 섬 생성

**Feature Branch**: `map-01-island-gen` | **Created**: 2026-11-21 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/MAP-01-island.md` (2026-11-21 확정)

## User Scenarios & Testing
1. 새 게임(처음·다시 하기)마다 새 시드로 32×24 섬. 같은 시드 = 같은 섬. 시드는 콘솔 로그에만.
2. 하나로 이어진 섬, 바다에서 2칸 안쪽 해변(마른 풀), 안쪽은 숲·초원(풀)·돌밭(흙). 남쪽 해변에서 시작.
3. 구역 밀도·비율로 자원, 최소 보장(나무 8·돌무더기 4·열매 덤불 4·잔가지 덤불 4·건초 6·나뭇가지 6·조약돌 6), 시작 4칸 안 나뭇가지 4·조약돌 3, 간격 1.5칸, 실패 시 시드 바꿔 최대 20번.

## Requirements
- **FR-001**: `IslandGenConfig`(크기·잡음·구역 기준·구역 규칙·최소·시작 보장·간격·배율·고정 시드·자원 종류별 프리팹/아이템).
- **FR-002**: `IslandGenerator`(순수 C#, 시드 → `IslandLayout`: 글자 지도·구역·시작 칸·배치 목록).
- **FR-003**: `IslandBuilder`(켜질 때 생성 → `IslandMap` 사본에 글자 지도 → `IslandGround.SetMap`, 자원 놓기, 플레이어 시작 자리, 시험 섬 소품 끄기, 시드 로그).
- **FR-004**: `IslandMap.SetRows`, `IslandGround.Map·SetMap`, `PlayerPlacer`가 `IslandGround.Map`을 읽음.
- **FR-005**: 장식 풀·샘·시작 화면·저장은 하지 않는다.

## Success Criteria
- 세부 기획서 7장 수용 기준 5개, 콘솔 0건.
