# 표류 30일 (Drift30) — Claude 작업 규칙

## 세션 시작 시
- 새 세션이면 먼저 `docs/HANDOFF.md`를 읽고 현재 진행 상황과 다음 할 일을 파악한다.
- 기획과 수치의 유일한 근거는 `docs/GAME_SPEC.md`다.
- 개발 방식(SDD + 하이퍼 애자일 + Unity MCP)은 `docs/AI_STRATEGY.md`를 따른다.
- 사용자는 한국어로 대화하며 공손한 말투를 선호한다. 답변은 한국어로 한다.

## 프로젝트
- 2.5D(3D 땅 + 2D 그림) 생존 시뮬레이션, 개인 과제 (21조 유영상).
- Unity 6 LTS, URP(기본 3D Renderer), C#. Unity 프로젝트는 `Unity/` 하위 폴더에 있다.
- 입력 방식: Input System 패키지(`com.unity.inputsystem`)만 쓴다. 기존 Input Manager(`Input.GetAxis` 등)는 쓰지 않는다.
- 개발 환경: Windows, Claude Code + MCP for Unity(CoplayDev) + GitHub Spec Kit.

## 코드 원칙
- 수치는 코드에 직접 쓰지 않고 ScriptableObject(ItemData, RecipeData, ResourceNodeData, SurvivalConfig)에 둔다.
- 참조는 [SerializeField] private 필드로 연결하고 FindObjectOfType는 쓰지 않는다.
- 로직과 UI를 분리한다. 로직이 C# event로 알리고 UI가 구독한다.
- 스크립트 하나에 책임 하나. 주석은 한글로, 이유 위주로 쓴다.

## 확장 대비 원칙 (난이도·재난)
- TimeManager는 하루 시작·밤 시작 등 시간 이벤트를 C# event로 알린다.
- 생존 수치 감소 속도와 자원 재생성 시간에는 배율(multiplier) 값을 둔다.
- 난이도는 SurvivalConfig 에셋을 바꿔 끼우는 것으로 구현할 수 있어야 한다.

## 작업 방식
- 기능 하나 = specs/ 폴더 하나 = Git 브랜치 하나. 통과한 기능만 main에 병합한다.
- 스크립트를 바꾼 뒤에는 MCP로 콘솔을 읽고 에러가 0건이 될 때까지 고친다.
- 태스크 범위 밖의 파일·오브젝트·에셋은 건드리지 않는다. 삭제는 먼저 물어본다.
- 구현이 끝나면 사용자가 확인할 플레이 테스트 절차를 3~5개 제시한다.
- 진행 상황이 바뀌면 `docs/HANDOFF.md`의 "현재 상태"와 "다음 할 일"을 갱신한다.
- 화면·렌더링은 목표 해상도(1920×1080)와 홀수 크기 창 두 가지로 렌더링해 확인한다. MCP 스크린샷은 `output_folder`를 `Temp/McpShots`로 지정한다 (001 회고).
- 새 시각 에셋은 `AGENTS.md`의 아트 기준(`docs/images/Drift30_2p5D_DarkTerrainAtlas.png`, `Drift30_Castaway_Concepts.png`)을 따른다 (SYS-03).

## AI 역할과 승인 지점 (자세한 표는 `docs/AI_STRATEGY.md` 4-1)
- 기획은 두 층이다. 큰 틀 `docs/GAME_SPEC.md`(사용자만 수정) + 단계별 세부 기획서 `docs/design/NNN-*.md`(AI가 초안, 사용자가 확정).
- 사용자 피드백은 두 번이다. ① 세부 기획서 ② 플레이 테스트.
- 단계 시작 = 세부 기획서 초안 작성(`docs/design/_TEMPLATE.md` 형식). 사용자가 "확정"이라고 하기 전에는 `/speckit-specify` 이후로 넘어가지 않는다.
- 피드백 ①은 세션 안에서 대화로 한다. 사용자가 파일을 열어 읽지 않아도 되게, 초안을 저장한 뒤 핵심 내용(목표·규칙·🆕 수치·수용 기준)을 채팅에 보여 주고, 결정할 질문은 AskUserQuestion으로 선택지와 추천을 붙여 묻는다. 답을 받을 때마다 md 파일과 "피드백 기록"을 고치고, 바뀐 부분만 다시 보여 준다.
- 확정 뒤 spec·plan·tasks·구현·콘솔 수정은 멈추지 않고 이어서 진행한다. spec.md는 세부 기획서를 옮긴 것이라 따로 승인받지 않는다.
- `docs/GAME_SPEC.md`는 AI가 고치지 않는다. 바꿀 필요가 보이면 바꿀 문장을 제안만 한다.
- 맵·레벨 디자인과 SO 수치 입력은 AI가 한다. 큰 틀에 없는 새 수치는 세부 기획서에 🆕로 표시해 피드백 ①에서 확인받는다.
- 커밋은 AI가 한다. main 병합은 사용자가 플레이 테스트 통과를 말한 뒤에만 한다.
- 병합 직전에 `specs/NNN-*/retro.md` 회고 초안을 쓴다 (형식은 AI_STRATEGY 4-2).
