# Implementation Plan: ACT-01 도구 휘두르기

**Branch**: `act-01-tool-swing` | **Date**: 2026-11-19 | **Spec**: [spec.md](spec.md)

## Summary

- 입력: `InputSystem_Actions`에 `Player/Use`(Button, `<Keyboard>/space`).
- 데이터: `ToolUseConfig`(Data/ToolUseConfig.asset).
- 대상: `Choppable`(RequiredTool), 씬 `Props/Tree`(돌도끼)·`Props/StonePile`(곡괭이)에 CapsuleCollider.
- 로직: `PlayerToolUse` — `Use` 눌림 → 장착 도구와 짝 맞는 `Choppable`을 `Physics.OverlapSphere`로 찾아 가장 가까운 것 → `PlayerDirectionalAnimation.Face`로 돌아서기, `PlayerMover` 끄기, 코루틴으로 `PlayerToolCarry.SwingAngle` 곡선(들어 올림 → 내려침 → 복귀), 타격 시각에 `Hit`, 끝나면 이동 켜기.
- 그림: ART-03 애니메이션이 오면 `SwingAngle` 대신 애니메이션 재생으로 바꾼다.

## Constitution Check

| 원칙 | 결과 |
| --- | --- |
| I GAME_SPEC 5-2 도구 짝, 🆕는 세부 기획서에서 확정 | ✅ |
| II 수치는 `ToolUseConfig` | ✅ |
| III 판정·휘두르기는 로직, 흔들림 등 반응은 `Hit` 구독으로 나중에 | ✅ |
| V·VI 콘솔 확인, 확정 뒤 연속 진행 | ✅ |
