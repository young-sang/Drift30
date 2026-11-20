# Implementation Plan: TIM-01

**Branch**: `tim-01-day-night` | **Date**: 2026-11-20 | **Spec**: [spec.md](spec.md)

- 데이터: `Data/TimeConfig`(dayLength 480, dawnEnd 40, dayEnd 280, duskEnd 340, dawnStartBrightness 0.3, nightBrightness 0.15, nightColor 남색, lengthMultiplier 1, 구간 색, 시계 96px, 문구·표시 시간).
- 로직(Time/): `TimeManager` — Time.deltaTime으로 하루 시각을 늘리고 구간이 바뀌면 이벤트, 새벽마다 Day+1. `Brightness`는 구간 안에서 선형.
- UI: `NightOverlayUI`(따로 둔 Screen Space Overlay 캔버스, 정렬 순서를 HUD보다 낮게 → 땅·그림만 덮음, 색 = 밤 색, 투명도 = 1 - 밝기), `DayClockUI`(구간마다 Radial 채움 이미지를 시작 각도만큼 돌려 고리 색, 바늘 회전, 가운데 날짜, 그림 칸은 비워 두면 코드 원), `DayBannerUI`(가운데 글자, 흐려짐), `GameOverUI`가 `TimeManager.Day`로 문구.
- 씬: Systems에 TimeManager, NightOverlay 캔버스, HUD에 시계·알림, 참조 연결.
