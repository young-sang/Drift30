# Implementation Plan: FIX-01

**Branch**: `fix-01-known-issues` | **Date**: 2026-11-20 | **Spec**: [spec.md](spec.md)

- 1 앞·뒤 휘두르기: 시트(`docs/images/*ToolSwing_EmptySheet.png`, 4×2, 640×672)를 프레임으로 잘라 `RibbonSwingFront/Back/*_Empty_0N.png`. 기존 도끼 그림과 빈손 그림의 차이에서 도끼 위치·방향을 재서 프레임별 손잡이·각도를 정하고, `ToolCarryPoses.Frame.behindBody`로 몸 뒤에 그릴 프레임을 표시. `PlayerToolCarry`가 앞·뒤 휘두르기 몸 프레임을 빈손 그림으로 바꾸고 도구를 얹음.
- 2 버리기: `Inventory.TakeAll(index)`, `ItemDropper`(Player, 발밑 0.3~0.6칸·막힌 곳 피함), `WorldItem.Spawn` 개수, `InventoryBarUI` 끌기(IBeginDrag/IDrag/IEndDrag, 칸 줄 밖 판정).
- 3 우클릭: 장비·인벤토리 우클릭 처리에서 `PlayerPlacer.IsPlacing` 확인.
- 4 안내: `PlayerToolUse.ToolMissing`, `ToolUseConfig` 문구, `FloatingMessageUI` 구독.
