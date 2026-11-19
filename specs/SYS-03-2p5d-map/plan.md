# Implementation Plan: SYS-03 2.5D 맵 전환

**Branch**: `sys-03-2p5d-map` | **Date**: 2026-11-19 | **Spec**: [spec.md](spec.md)

## Summary

- **렌더러**: `Settings`에 Universal Renderer 에셋을 만들어 URP 에셋의 기본 렌더러로 바꾼다.
- **지도 데이터**: `IslandMap`(SO) — 행 문자열 배열(위가 북쪽), 바닥 텍스처 3장, 텍스처 반복 칸 수(4), 바다 색. 칸 (x, z)의 월드 중심은 (x+0.5, 0, z+0.5).
- **땅 그리기**: `IslandGround`(ExecuteAlways)가 켜질 때 ① 땅 칸만 사각형으로 이은 메시 ② 칸당 1픽셀 가중치 텍스처(R 풀·G 흙·B 마른 풀, 바다 칸은 이웃 땅 값으로 채워 경계가 어두워지지 않게, Bilinear) ③ 섬보다 넓은 바다 면(y −0.01) ④ 바다 칸 중 땅과 맞닿은 칸마다 BoxCollider(높이 2)를 만든다. 생성물은 저장하지 않는다(HideFlags.DontSave).
- **셰이더**: `Drift30/IslandGround` Unlit HLSL — 월드 xz/4로 세 텍스처를 읽고, 가중치 텍스처(uv = xz/지도 크기)로 섞는다.
- **플레이어**: Rigidbody(회전·Y 고정) + CapsuleCollider. `PlayerMover`는 입력 (x, y) → 속도 (x, 0, y)·4. `PlayerPuppetVisual`이 퍼펫 3개 중 하나만 켜고 측면은 왼쪽일 때 X 뒤집기, Animator `Locomotion` 0/1. 그림 묶음은 카메라 기울기만큼 X축 회전. 그림자는 땅에 눕힌 타원 스프라이트(코드로 만든 PNG). 퍼펫·그림자 재질은 Sprite-Unlit-Default.
- **카메라**: `CameraConfig`(기울기 50·화각 30·보이는 폭 12). `CameraFollow`가 LateUpdate에서 가로 화각으로 거리 d = (폭/2)/tan(가로화각/2)를 구해 대상 뒤 위쪽에 놓는다. `CameraSizer`는 없앤다.
- **씬**: `Grid`·`Global Light 2D` 삭제, `Island`(IslandGround) 추가, `Player` 재구성.

## Constitution Check

| 원칙 | 확인 | 결과 |
| --- | --- | --- |
| I | GAME_SPEC 1·3장(2026-11-19 반영) 따름. 🆕 수치는 세부 기획서에서 확정 | ✅ |
| II | 지도·텍스처 반복·바다 색은 `IslandMap`, 카메라 값은 `CameraConfig`, 이동은 `PlayerMovementConfig` | ✅ |
| III | 지도 데이터/땅 생성/이동/퍼펫 표현/카메라 분리 | ✅ |
| IV | 시간·배율 확장 지점은 낮밤을 다시 넣을 때 | ✅ |
| V·VI | 콘솔 확인, 확정 뒤 연속 진행. 삭제는 Q1 승인 | ✅ |

## Complexity Tracking

| 항목 | 이유 |
| --- | --- |
| 손으로 쓴 HLSL 셰이더 1개 | Shader Graph를 코드로 만들기 어렵고, 세 텍스처 섞기는 짧은 Unlit 셰이더로 충분 |
