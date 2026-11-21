# Implementation Plan: RES-01

**Branch**: `res-01-regrowth` | **Date**: 2026-11-21 | **Spec**: [spec.md](spec.md)

- 데이터: `RegrowthConfig`(regrowMultiplier 1, saplingGrowDays 2), `ResourceNodeData.seedItem`·`seedChances[0.25,0.5,0.25]`, `ItemData.plantPrefab`, `Item_TreeSeed`(임시 그림), `Node_TwigBush`(나뭇가지 2, 120초, 임시 그림), `Node_BerryBush.regrows = true`.
- 로직: `HandHarvestable`가 재생성 시간에 배율. `ResourceNode` 씨앗 굴리기. `HeldItem.ConsumeOne`. `PlayerPlacer` 심기 모드(HeldItem.Changed 구독, 심을 수 있는 것을 들면 미리보기 시작·내려놓으면 취소, 심은 뒤 남으면 이어서). `Sapling`(정적 목록, `Init(TimeManager, RegrowthConfig, 나무 프리팹, 부모)`, DayStarted로 날 수, 칸이 비면 나무로). `SaplingTender`가 `PlayerPlacer.Placed`를 받아 Init. `PlayerPlacer.CanPlaceAt`이 묘목 칸도 막음.
- 프리팹: `Prefabs/CoastalTree`(TreeBody + 그림), `Prefabs/Sapling`(그림 + Sapling, 충돌 없음).
- 씬: 잔가지 덤불 2곳, 덤불·건초에 RegrowthConfig, SaplingTender, 참조 연결.
