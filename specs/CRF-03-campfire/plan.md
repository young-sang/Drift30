# Implementation Plan: CRF-03

**Branch**: `crf-03-campfire` | **Date**: 2026-11-20 | **Spec**: [spec.md](spec.md)

- 데이터: `CampfireData`(burnSeconds 480, lightRadius 3, lightFeather 1, burning/out 그림, 깜빡임 크기·빠르기), `Item_Campfire`(이름·아이콘), `Recipe_Campfire`(통나무 4·나뭇가지 2·마른 풀 2, 놓을 프리팹 `Prefabs/Campfire`).
- 로직: `NightLight`(정적 목록, 땅 위치·반경·가장자리) — 모닥불 외 횃불 등도 같은 목록을 쓴다. `Campfire`(Start에서 불 붙임, Time.time으로 꺼짐, 꺼지면 그림 바꾸고 빛 빼기).
- 화면: `Shaders/NightOverlay.shader`(UI 덮개 투명도를 빛 타원 안에서 0으로, 가장자리 smoothstep). `NightOverlayUI`가 빛마다 땅 위 원의 화면 타원(가로·세로 반지름)을 구해 화면 비율 좌표로 넘김(최대 8개).
- 씬: 프리팹(Workbench와 같은 구조 + Campfire), 임시 그림(코드로 그림), 나무 +2·나뭇가지 +2.
