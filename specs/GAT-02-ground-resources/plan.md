# Implementation Plan: GAT-02

**Branch**: `gat-02-ground-resources` | **Date**: 2026-11-20 | **Spec**: [spec.md](spec.md)

- 그림: 뜯기 시트 4장(1920×1280, 4×2, 프레임 480×640)을 잘라 첫 프레임 키로 PPU·발 기준점을 맞춘다(INV-01 방식). 클립 0.6초, 애니메이터 상태 `FrontGather`·`BackGather`·`LeftGather`·`RightGather`.
- 데이터: `HandHarvestData`(Data/HandHarvest/Node_DryGrass), 아이템 3종(Data/Items).
- 로직: `HandHarvestable`(정적 목록, `IsReady`, `Harvest()`, 시간이 되면 다시 자람), `PlayerPickup`이 떨어진 아이템이 없으면 가까운 자란 건초를 고른다. 타이밍은 `InventoryConfig`에 뜯기 길이·뜯는 순간.
- 씬: `Props` 아래 건초 3(마른 풀 칸), 나뭇가지 4, 조약돌 3(`WorldItem`).

| 원칙 | 결과 |
| --- | --- |
| II 수치는 SO | ✅ |
| III 로직·그림 분리, 신호 | ✅ |
