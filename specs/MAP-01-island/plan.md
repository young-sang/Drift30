# Implementation Plan: MAP-01

**Branch**: `map-01-island-gen` | **Date**: 2026-11-21 | **Spec**: [spec.md](spec.md)

- 데이터: `IslandGenConfig`(+ `ResourceKind` 열거형: Tree·StonePile·BerryBush·TwigBush·Hay·Twig·Pebble). 종류별로 프리팹(나무·돌무더기·덤불·건초) 또는 아이템(나뭇가지·조약돌)을 잇는다.
- 생성(World/IslandGenerator, 순수 C#, `System.Random(seed)` + 시드로 옮긴 Perlin):
  1. 높이 = 잡음 × 가중치 + (1 − 타원 거리), 기준 넘으면 땅. 둘레 2칸은 바다.
  2. 가장 큰 땅 덩어리만 남기고, 바깥 바다와 이어지지 않은 물 칸은 땅으로 메움.
  3. 바다에서 2칸 안 = 해변(y), 안쪽은 구역 잡음으로 숲(g)·초원(g)·돌밭(d).
  4. 시작 칸 = 남쪽 해변에서 가운데에 가까운 칸.
  5. 시작 보장(나뭇가지·조약돌) → 구역 밀도·비율 → 최소 보장 순으로 배치, 간격 1.5칸.
  6. 보장 실패면 시드 + 1로 다시(최대 20번).
- 세우기(World/IslandBuilder): `IslandMap` 사본 `SetRows` → `IslandGround.SetMap`, 프리팹·땅 아이템 생성(부모 Props/Generated), 플레이어 이동, `Props/TestIsland`(옛 시험 소품) 끄기, `Debug.Log("섬 시드 N")`.
- 프리팹: 씬의 돌무더기·건초·열매 덤불·잔가지 덤불로 `Prefabs/StonePile`·`Hay`·`BerryBush`·`TwigBush`(나무는 RES-01의 `CoastalTree`).
- 씬: 옛 소품을 `Props/TestIsland`로 묶음(지우지 않음), `Systems`에 IslandBuilder.
