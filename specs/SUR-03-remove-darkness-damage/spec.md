# SUR-03 밤 어둠 피해·자연 회복 없애기 — spec

근거: `docs/design/SUR-03-remove-darkness-damage.md` (확정 2026-11-27).

- FR-1 밤에 불빛 밖에 있어도 어둠 타격이 없다.
- FR-2 체력 자연 회복이 없다(밤낮·배고픔과 관계없이 체력이 저절로 차지 않는다). 피드백 2차
- FR-3 붉은 어둠 경고 테두리가 뜨지 않는다.
- FR-4 밤 밝기(`TimeConfig.nightBrightness`)는 0이다. 밤 덮개·모닥불·횃불 빛은 그대로다.
- FR-5 어둠 피해 스크립트(`DarknessDanger`, `DarknessWarningUI`)와 `SurvivalConfig`의 어둠 값, 자연 회복 값(`healthRegen`, `regenThreshold`, `regenMultiplier`)을 지운다.

수용 기준: 세부 기획서 7장 1~5.
