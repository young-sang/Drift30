# Implementation Plan: GAT-01 채집

**Branch**: `gat-01-gathering` | **Date**: 2026-11-19 | **Spec**: [spec.md](spec.md)

## Summary

- 데이터: `ItemData`(Item_Log·Item_Stone), `ResourceNodeData`(Node_CoastalTree·Node_StonePile) — `Data/Items`, `Data/ResourceNodes`.
- `ResourceNode`(TreeBody·StonePileBody): `Choppable.Hit` 구독 → 맞은 횟수 +1 → 다 차면 `Harvested` 신호, 떨어뜨리기, 다 캔 모습(그루터기 그림 교체·충돌 반지름 0.3·`Choppable` 끄기 / 그림이 없으면 그림 묶음과 대상을 없앰).
- `WorldItem`: 땅에 놓인 아이템 그림(`CameraFacingSprite`로 세움, 그림 아래끝이 땅에 닿게 올림). 줍기는 다음 단계.
- 떨어지는 자리: 무작위 각도 × 0.6~0.9칸, `Physics.CheckSphere`로 충돌체(해안 상자 포함) 위를 피해 최대 12번 다시 고름.

## Constitution Check

| 원칙 | 결과 |
| --- | --- |
| I GAME_SPEC 5-2 수치, 🆕는 세부 기획서에서 확정 | ✅ |
| II 수치는 `ResourceNodeData`·`ItemData` | ✅ |
| III 판정(Choppable)·채집(ResourceNode)·그림 반응(ChopHitAnimation) 분리 | ✅ |
