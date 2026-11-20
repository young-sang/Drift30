# Feature Specification: CRF-03 모닥불

**Feature Branch**: `crf-03-campfire` | **Created**: 2026-11-20 | **Status**: Ready (세부 기획서 확정본을 옮김)

**Input**: `docs/design/CRF-03-campfire.md` (2026-11-20 확정)

## User Scenarios & Testing
1. 왼쪽 기본 목록 [모닥불]: 통나무 4 + 나뭇가지 2 + 마른 풀 2. 제작대처럼 미리보기 → 걸어가서 놓기.
2. 놓은 모닥불은 480초 타며 밤 덮개에 둘레 3칸(+1칸 부드럽게)을 뚫는다. 다 타면 재 그림, 빛 없음, 자리는 그대로.
3. 테스트 섬에 나무 +2그루, 나뭇가지 +2개.

## Requirements
- **FR-001**: `CampfireData`(타는 시간·빛 반경·가장자리·그림), `Item_Campfire`·`Recipe_Campfire`, `CraftingConfig` 목록 추가.
- **FR-002**: `Campfire`(게임 시간으로 타고 꺼짐, 깜빡임), `NightLight`(빛 목록).
- **FR-003**: `NightOverlayUI`가 빛 목록을 화면 좌표로 바꿔 `Drift30/NightOverlay` 셰이더에 넘김.
- **FR-004**: 연료·체온·제작대 창은 하지 않는다.

## Success Criteria
- 세부 기획서 7장 수용 기준 5개, 콘솔 0건.
