# Implementation Plan: SYS-02 맵과 이동만 남기기

**Branch**: `sys-02-core-reset` | **Date**: 2026-11-19 | **Spec**: [spec.md](spec.md)

## Summary

- **순서**: 씬을 먼저 정리하고(컴포넌트가 살아 있을 때 지워야 Missing Script가 남지 않음) 그다음 스크립트·에셋을 지운다.
- **씬(MCP)**: 최상위 기능 오브젝트 7개 삭제, `Player`·`Main Camera`·`Global Light 2D`의 기능 컴포넌트·자식(횃불 빛 등) 삭제, 빛 1.0. 연못 칸 타일 교체, `drawAsGrass` 비우기, `DualGridDisplay` Bake.
- **파일**: `Scripts`에서 남길 8개 외 삭제, `Prefabs` 폴더, `Data/Items`·`Recipes`·`ResourceNodes`와 설정 5개, `Art/Sprites/{Items,Placeables,Resources}`, `Art/UI`, 연못 그림 삭제. 입력 설정은 JSON에서 `Player/Move`와 그 바인딩만 남긴다.
- **확인**: 컴파일·콘솔, 플레이 모드 이동·충돌·카메라, 1920×1080·홀수 창 렌더.

## Constitution Check

| 원칙 | 확인 | 결과 |
| --- | --- | --- |
| I | GAME_SPEC 4장 1번 범위로 되돌림. 사용자 결정·🆕는 세부 기획서에서 확정 | ✅ |
| II | 남는 수치는 `PlayerMovementConfig`·`CameraConfig` SO 그대로 | ✅ |
| III | 남는 스크립트는 하나에 책임 하나 그대로 | ✅ |
| IV | 확장 지점(TimeManager event·배율)은 낮밤을 다시 넣을 때 다시 만든다(코드는 태그에 있음) | ✅ |
| V·VI | 콘솔 확인, 확정 뒤 연속 진행. 삭제는 세부 기획서에서 사용자 승인 | ✅ |

## Complexity Tracking

없음.
