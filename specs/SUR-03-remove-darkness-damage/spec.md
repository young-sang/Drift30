# SUR-03 밤 어둠 피해 없애기 — spec

근거: `docs/design/SUR-03-remove-darkness-damage.md` (확정 2026-11-27).

- FR-1 밤에 불빛 밖에 있어도 어둠 타격이 없다.
- FR-2 어둠 속 체력 회복 멈춤이 없다(배고픔 조건만 본다).
- FR-3 붉은 어둠 경고 테두리가 뜨지 않는다.
- FR-4 밤 밝기(`TimeConfig.nightBrightness`)는 0이다. 밤 덮개·모닥불·횃불 빛은 그대로다.
- FR-5 어둠 피해 스크립트(`DarknessDanger`, `DarknessWarningUI`)와 `SurvivalConfig`의 어둠 값을 지운다.

수용 기준: 세부 기획서 7장 1~5.
