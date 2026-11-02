# 표류 30일 (Drift30) 프로젝트 헌법

## Core Principles

### I. 스펙이 유일한 근거

- 기획과 수치의 유일한 근거는 `docs/GAME_SPEC.md`다.
- 스펙에 없는 기능은 만들지 MUST NOT 하며, 필요해 보이면 제안만 한다.

이유: 개인 과제 일정 안에서 범위가 늘어나는 것을 막고, 모든 구현을 기획서에 비추어 검증하기 위해서다.

### II. 수치는 데이터 에셋에

- 게임 수치는 코드에 직접 쓰지 MUST NOT 하며, ScriptableObject(`ItemData`, `RecipeData`,
  `ResourceNodeData`, `SurvivalConfig`)에 둔다.

이유: 밸런스 조정과 난이도 교체를 코드 수정 없이 에셋 교체로 끝내기 위해서다.

### III. 단순하고 분리된 구조

- 참조는 `[SerializeField] private` 필드로 연결한다. `FindObjectOfType` 계열은 쓰지 MUST NOT 한다.
- 로직과 UI를 분리한다. 로직이 C# `event`로 알리고 UI가 구독한다.
- 스크립트 하나에 책임 하나만 둔다.
- 주석은 한글로, 무엇보다 이유 위주로 쓴다.

이유: 씬 의존을 명시적으로 드러내고, AI가 만든 코드도 사람이 읽고 고칠 수 있게 하기 위해서다.

### IV. 확장 대비 (난이도·재난)

- `TimeManager`는 하루 시작·밤 시작 등 시간 이벤트를 C# `event`로 알린다. 시간에 반응하는 기능은
  이 이벤트를 구독 MUST 한다.
- 생존 수치 감소 속도와 자원 재생성 시간에는 배율(multiplier) 값을 두고, 외부에서 일시적으로 바꿀 수
  있게 한다.
- 난이도는 `SurvivalConfig` 에셋을 바꿔 끼우는 것으로 구현할 수 있어야 MUST 한다.

이유: 난이도·재난(GAME_SPEC 6~7장)은 기본 게임 이후에 추가하지만, 그때 기존 코드를 뜯어고치지 않기
위해 이 세 확장 지점은 처음부터 지킨다.

### V. MCP 작업 규율

- 스크립트를 바꾼 뒤에는 반드시 Unity 콘솔을 읽고, 에러가 0건이 될 때까지 고친다.
- 씬과 프리팹을 고친 뒤에는 저장하고, 무엇을 바꿨는지 목록으로 보고한다.
- 태스크 범위 밖의 오브젝트와 에셋은 건드리지 MUST NOT 한다. 삭제는 먼저 사용자에게 묻는다.

이유: 에디터를 직접 조작하는 AI 작업의 결과를 사람이 추적하고 되돌릴 수 있게 하기 위해서다.

### VI. AI 역할과 승인 지점

- 사용자 승인은 두 번이다. ① `spec.md` 승인 ② 플레이 테스트 통과. `spec.md`가 승인되기 전에는
  `/speckit-plan` 이후 단계로 진행하지 MUST NOT 한다. 승인 뒤의 plan·tasks·구현·콘솔 수정은 AI가
  멈추지 않고 이어서 진행한다.
- `docs/GAME_SPEC.md`는 사용자만 수정한다. AI는 이 파일을 고치지 MUST NOT 하며, 바꿀 문장을
  제안만 한다.
- 맵·레벨 디자인과 ScriptableObject 수치 입력은 AI가 한다. 기획서에 없는 수치는 제안하고,
  사용자가 기획서에 반영한 다음에 쓴다.
- 커밋은 AI가 한다. `main` 병합은 사용자가 플레이 테스트 통과를 말한 뒤에만 MUST 한다.
- 병합 직전에 `specs/NNN-*/retro.md` 회고를 작성한다. 형식은 `docs/AI_STRATEGY.md` 4-2를 따른다.

이유: 수업의 AI 사용에 제한이 없으므로 AI 자율성은 최대로 하되, 방향(기획서)과 판정(승인 두 번)은
사람이 쥐어 결과를 추적하고 책임지기 위해서다.

## 기술 기준

- 엔진: Unity 6 LTS (6000.6.7f1), URP 2D, 언어 C#.
- 입력: Input System 패키지(`com.unity.inputsystem`)만 쓴다. 기존 Input Manager(`Input.GetAxis` 등)는
  쓰지 않는다.
- Unity 프로젝트는 저장소의 `Unity/` 하위 폴더에 둔다.
- 에디터 연동은 MCP for Unity(CoplayDev)를 쓴다.

## 개발 흐름과 완료 기준

- 기능 하나 = `specs/` 폴더 하나 = Git 브랜치 하나. 통과한 기능만 `main`에 병합한다.
- 모든 기능은 `spec.md`의 수용 기준을 플레이로 확인할 수 있어야 한다.
- 구현이 끝나면 사람이 확인할 플레이 테스트 절차를 3~5개 제시한다.
- 진행 상황이 바뀌면 `docs/HANDOFF.md`의 "현재 상태"와 "다음 할 일"을 갱신한다.

## Governance

- 이 헌법은 다른 작업 관행보다 우선한다. 런타임 작업 지침은 루트 `CLAUDE.md`를 따르되, 충돌하면
  헌법이 우선한다.
- 개정은 `/speckit-constitution`으로 하고, 바뀐 내용과 이유를 Sync Impact Report에 남긴다.
- 버전은 시맨틱 버저닝을 따른다. 원칙 삭제·재정의는 MAJOR, 원칙·섹션 추가나 실질적 확장은 MINOR,
  문구 정리는 PATCH.
- `/speckit-plan`의 Constitution Check와 병합 전 검토에서 위 원칙 준수 여부를 확인한다. 예외가
  필요하면 plan.md에 이유를 적는다.

**Version**: 1.1.0 | **Ratified**: 2026-11-02 | **Last Amended**: 2026-11-02
