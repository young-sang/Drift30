# 「표류 30일」 AI 활용 개발 전략

- 작성: 유영상 · 최종 수정: 2026-11-02
- 함께 보는 문서: `docs/GAME_SPEC.md` (기획안)

---

## 1. 결론

AI 활용 전략은 세 가지 요소를 겹쳐 쓰는 것이다.

- **SDD(스펙 주도 개발):** 무엇을 만들지 고정한다.
- **하이퍼 애자일:** 기능 하나를 반나절 안에 끝내는 초단기 반복으로 속도를 낸다.
- **Unity MCP:** AI가 에디터까지 직접 다룬다.

| 요소 | 역할 | 도구 | 내가 하는 일 |
| --- | --- | --- | --- |
| SDD | 기능마다 스펙 → 계획 → 태스크를 문서로 만든 뒤 구현해, AI가 기획에서 벗어나지 않게 함 | GitHub Spec Kit + Claude Code | 스펙 검토·승인 |
| 하이퍼 애자일 | 기능 하나 = 반복 하나(2~4시간). 매 반복이 플레이 가능한 결과로 끝남 | Git 브랜치, 플레이 테스트 | 플레이로 수용 판정, 다음 기능 선택 |
| Unity MCP | AI가 스크립트뿐 아니라 씬·게임오브젝트·컴포넌트·콘솔까지 다룸 | MCP for Unity (무료 오픈소스) | 에디터에서 결과 확인, 아트 리소스 준비 |

> "하이퍼 애자일"은 조사해 본 결과 정해진 방법론 이름이 아니었다. 이 문서에서는 **"AI 에이전트로 반복 주기를 몇 주에서 몇 시간으로 줄인 애자일"**로 정의해서 쓴다.

## 2. Unity MCP 선택

무료이고 기능이 충분한 **MCP for Unity (CoplayDev)**를 기본으로 쓴다. 공식 Unity MCP는 Unity AI 베타 구독이나 체험판과 Unity Cloud 연결이 필요해서, 체험 기간이 끝나면 과제 중간에 끊길 수 있다.

| 항목 | MCP for Unity (CoplayDev) — 추천 | Unity MCP (공식) |
| --- | --- | --- |
| 비용 | 무료, MIT 라이선스 | Unity AI 오픈 베타. 체험판 또는 구독 필요 |
| 요구 사항 | Unity 2021.3 LTS 이상, Python 3.12+, uv | Unity 6 이상, AI Assistant 패키지, Unity Cloud 연결 |
| 설치 | Package Manager에서 Git URL로 추가. Claude Code는 Auto-Setup 지원 | Project Settings → AI → Unity MCP에서 Bridge 시작 후 클라이언트 연결 승인 |
| 주요 기능 | 씬·게임오브젝트·컴포넌트·에셋·스크립트 관리, 콘솔 읽기, 메뉴 실행, 스크립트 검증(validate_script) | 씬·게임오브젝트·스크립트·콘솔·빌드 설정, 커스텀 도구 등록 |
| 지원 클라이언트 | Claude Code, Claude Desktop, Cursor, VS Code Copilot, Windsurf | Claude Code, Cursor, Windsurf, VS Code Copilot, Claude Desktop 등 |
| 주의 | 커뮤니티 프로젝트라 버전마다 도구 이름이 바뀔 수 있음 | 베타라 기능이 예고 없이 바뀔 수 있음(공식 안내) |

MCP를 쓰면 씬 구성, 컴포넌트 부착, 인스펙터 값 입력, 콘솔 에러 확인을 AI가 맡는다. 섬 Tilemap도 AI가 그려 보니 충분히 쓸 만했다. 그래서 맵 작업도 AI에게 맡긴다. 내가 직접 할 일은 기획서 수정, 스펙 승인, 플레이 테스트다(4-1).

## 3. SDD 적용

GitHub Spec Kit의 네 단계(Spec → Plan → Tasks → Implement)를 기능 하나마다 한 번씩 돌린다. 각 단계는 Markdown 문서를 남기고, 다음 단계의 AI는 그 문서를 읽고 일한다.

| Spec Kit 명령 | 만드는 문서 | 「표류 30일」에서 담을 내용 | 실행 시점 |
| --- | --- | --- | --- |
| `/speckit.constitution` | constitution.md | 프로젝트 헌법: Unity 버전, 코딩 규칙, SO 원칙, MCP 검증 의무 | 처음 한 번 |
| `/speckit.specify` | spec.md | 기능의 사용자 시나리오, 수용 기준, 기획안의 수치 | 기능마다 |
| `/speckit.clarify` | spec.md 보강 | 스펙의 빈칸을 AI가 질문으로 채움 (예: 인벤토리가 가득 찼을 때는?) | 기능마다(선택) |
| `/speckit.plan` | plan.md | 스크립트·SO·프리팹 구성, 다른 시스템과의 이벤트 연결 | 기능마다 |
| `/speckit.tasks` | tasks.md | 구현 순서대로 나눈 체크리스트(코드 + MCP 에디터 작업 + 검증) | 기능마다 |
| `/speckit.analyze` | (보고) | spec·plan·tasks 사이의 모순 점검 | 구현 직전(선택) |
| `/speckit.implement` | 코드·씬 변경 | tasks.md를 순서대로 수행, MCP로 씬 구성과 콘솔 확인 | 기능마다 |

명령 이름은 Spec Kit 버전에 따라 다를 수 있으므로, 설치 후 Claude Code에서 `/` 목록을 확인한다. 스펙의 근거는 기획안이다. specify 단계에서는 새로 상상하지 말고 기획안의 해당 표를 인용하라고 지시한다.

```text
Drift30/                             ← Git 저장소 루트, Claude Code 작업 폴더
├─ CLAUDE.md                         ← Claude Code가 자동으로 읽는 프로젝트 규칙
├─ .specify/memory/constitution.md   ← 프로젝트 헌법 (Spec Kit이 생성)
├─ docs/GAME_SPEC.md                 ← 기획안 (스펙의 근거)
├─ docs/AI_STRATEGY.md               ← 이 문서
├─ specs/001-player-movement/        ← 기능 하나 = 폴더 하나 = 브랜치 하나
│   ├─ spec.md
│   ├─ plan.md
│   └─ tasks.md
├─ specs/002-gathering-respawn/
└─ Unity/                            ← Unity 프로젝트 (Assets, Packages, ProjectSettings)
```

## 4. 하이퍼 애자일 사이클

기능 하나를 스펙부터 커밋까지 2~4시간 안에 끝내는 것이 목표다. 내가 직접 하는 일은 **스펙 승인**과 **플레이 테스트** 두 가지뿐이다.

```mermaid
flowchart LR
    A["스펙 작성·승인<br/>(specify · clarify)<br/>👤 나"] --> B["계획·태스크<br/>(plan · tasks)"]
    B --> C["구현<br/>(implement + MCP)"]
    C --> D["자동 검증<br/>콘솔 에러 0건"]
    D -- 콘솔 에러 → AI가 수정 --> C
    D --> E{"플레이 테스트<br/>수용 기준 통과?<br/>👤 나"}
    E -- 미달 --> C
    E -- 통과 --> F["커밋·병합<br/>기능 브랜치 → main"]
    F -- 다음 기능 --> A
```

콘솔 에러는 AI가 MCP로 직접 읽고 고치므로 내가 전달할 필요가 없다. 플레이 테스트에서 기획 자체가 틀렸다고 판단되면 구현이 아니라 spec.md부터 고친다.

- **타임박스:** 4시간 안에 못 끝내면 기능을 더 작게 쪼갠다.
- **항상 플레이 가능:** main 브랜치는 언제나 실행되는 상태를 유지한다. 기능은 브랜치에서 만들고, 통과한 것만 병합한다.
- **회고 3줄:** 병합할 때마다 잘된 점, 막힌 점, constitution에 추가할 규칙을 적는다. 다음 반복이 그만큼 똑똑해지고, 보고서 자료도 된다.

### 4-1. 역할 분담과 승인 지점 (2026-11-02 결정)

수업의 AI 사용에는 제한도 공개 의무도 없다. 그래서 AI에게 최대한 맡기고, 사람은 **방향(기획서)**과 **판정(승인 두 번)**만 쥔다.

| 작업 | 담당 | 비고 |
| --- | --- | --- |
| 큰 틀 기획서 `docs/GAME_SPEC.md` 수정 | 👤 나 | AI는 직접 고치지 않는다. 바꿀 필요가 보이면 바꿀 문장을 제안만 한다 |
| 세부 기획서 `docs/design/NNN-*.md` | 🤖 AI 초안 → 👤 **피드백 ①** | 내가 "확정"이라고 하기 전에는 spec 이후로 넘어가지 않는다 |
| spec·plan·tasks·구현·콘솔 에러 수정 | 🤖 AI | 확정된 세부 기획서를 옮겨 중간에 멈추지 않고 진행한다 |
| 맵·레벨 디자인 (Tilemap, 자원 배치) | 🤖 AI | 결과를 그림으로 보여 주고, 마음에 안 들면 다시 요청한다 |
| 수치 밸런스 (SO 에셋 값) | 🤖 AI | 큰 틀에 없는 새 수치는 세부 기획서에 🆕로 표시해 피드백 ①에서 확인 |
| 플레이 테스트 | 👤 **피드백 ②** | AI가 제시한 절차 3~5개로 확인. 기획이 바뀌면 세부 기획서부터 고친다 |
| 회고 `specs/NNN-*/retro.md` | 🤖 AI 초안 → 👤 확인 | 병합 직전에 작성 |
| 커밋·main 병합 | 🤖 AI | 플레이 테스트 통과를 내가 말한 뒤에만 병합한다 |

삭제, 범위 밖 파일 수정, 보안·시스템 설정 변경은 담당과 관계없이 먼저 묻는다(헌법 V).

### 4-1-1. 한 단계의 흐름

```text
🤖 세부 기획서 초안 (docs/design/NNN-*.md)
  → 👤 피드백 ① (읽고 의견 → AI 수정, "확정"까지 반복)
  → 🤖 /speckit-specify → plan → tasks → implement → 콘솔 에러 0건
  → 👤 피드백 ② (플레이 테스트 → AI 수정, "통과"까지 반복)
  → 🤖 retro.md → 커밋 → main 병합
```

피드백 ①은 파일을 열어 읽는 대신 **세션 안에서 AI와 대화로** 한다. AI는 초안을 md로 저장한 뒤, 핵심 내용을 채팅에 보여 주고 결정할 질문을 선택지(추천 포함)로 묻는다. 답할 때마다 AI가 md와 피드백 기록을 고치고 바뀐 부분만 다시 보여 준다. md 파일은 결과를 남기는 기록이다.

단계 = 6장 백로그 한 줄(001~012)이다. 세부 기획서는 게임 관점(무엇을, 어떤 느낌으로, 몇 칸·몇 초)으로 쓰고, spec.md는 그것을 Spec Kit 형식으로 옮긴 개발용 문서다.

### 4-2. 회고 파일 `retro.md`

기능 폴더마다 하나씩 둔다. AI 활용 과정의 증빙이자 다음 반복의 개선 자료다.

```markdown
# NNN 기능명 회고

- 기간: YYYY-MM-DD ~ YYYY-MM-DD, 소요 약 N시간
- 🤖 AI가 한 일: (스크립트·씬·에셋 작업 요약)
- 👤 내가 한 일: (스펙 승인, 플레이 테스트, 기획서 수정 등)
- 잘된 점:
- 막힌 점: (AI가 틀린 부분, 다시 시킨 횟수 포함)
- 헌법·CLAUDE.md에 추가할 규칙:
```

## 5. 환경 세팅

처음 한 번만 하면 되는 작업이다. 끝에 "씬에 빈 오브젝트를 만들어줘"가 에디터에 반영되면 준비가 끝난 것이다.

- [ ] Unity Hub에서 **Universal 2D(URP)** 템플릿, 위치 `D:\01_Program\00_Project\Drift30`, 프로젝트 이름 `Unity`로 프로젝트 만들기 (Unity 6 LTS)
- [ ] `Drift30` 폴더를 Git 저장소로 만들기 (`git init`). Unity용 .gitignore는 미리 넣어 두었다.
- [ ] Python 3.12 이상과 uv 설치하기. MCP for Unity와 Spec Kit에 모두 필요하다.
- [ ] Unity Package Manager에서 Git URL로 MCP for Unity 추가하기. 주소는 저장소 README의 최신 주소를 쓴다.
- [ ] MCP for Unity 창에서 Claude Code Auto-Setup을 실행하고, Claude Code에서 `/mcp`로 연결 확인하기
- [ ] 프로젝트 루트에서 `specify init . --ai claude`로 Spec Kit 초기화하기. 옵션 이름은 버전에 따라 다를 수 있어 `specify init --help`로 확인한다.
- [x] 기획안을 `docs/GAME_SPEC.md`로 저장하기
- [ ] `/speckit.constitution`을 실행하고, 아래 초안을 넣어 프로젝트 헌법 만들기

```markdown
# 표류 30일 프로젝트 헌법

## 기준
- Unity 6 LTS, URP 2D, C#. 입력은 (Input System / 기존 Input Manager 중 하나)만 쓴다.
- 기획과 수치의 유일한 근거는 docs/GAME_SPEC.md다. 스펙에 없는 기능은 만들지 않고 제안만 한다.

## 코드 원칙
- 수치는 코드에 직접 쓰지 않고 ScriptableObject(ItemData, RecipeData, ResourceNodeData, SurvivalConfig)에 둔다.
- 참조는 [SerializeField] private 필드로 연결하고 FindObjectOfType는 쓰지 않는다.
- 로직과 UI를 분리한다. 로직이 C# event로 알리고 UI가 구독한다.
- 스크립트 하나에 책임 하나. 주석은 한글로, 이유 위주로 쓴다.

## 확장 대비 원칙 (난이도·재난)
- TimeManager는 하루 시작·밤 시작 등 시간 이벤트를 C# event로 알린다. 시간에 반응하는 기능은 이 이벤트를 구독한다.
- 생존 수치 감소 속도와 자원 재생성 시간에는 배율(multiplier) 값을 두고, 외부에서 일시적으로 바꿀 수 있게 한다.
- 난이도는 SurvivalConfig 에셋을 바꿔 끼우는 것으로 구현할 수 있어야 한다.

## MCP 작업 원칙
- 스크립트를 바꾼 뒤에는 반드시 콘솔을 읽고, 에러가 0건이 될 때까지 고친다.
- 씬과 프리팹을 고친 뒤에는 저장하고, 무엇을 바꿨는지 목록으로 보고한다.
- 태스크 범위 밖의 오브젝트와 에셋은 건드리지 않는다. 삭제는 먼저 물어본다.

## 완료 기준
- 모든 기능은 spec.md의 수용 기준을 플레이로 확인할 수 있어야 한다.
- 구현이 끝나면 사람이 확인할 플레이 테스트 절차를 3~5개 제시한다.
```

## 6. 기능 백로그

기획안의 제작 순서를 한 반복에 끝낼 수 있는 크기의 기능 12개로 쪼갰다. 번호가 곧 `specs/` 폴더 번호이고, 위에서부터 차례로 진행한다. 001~009로 기본 게임을 완성한 뒤 010~011에서 난이도·재난을 넣고, 마지막 012에서 재난까지 포함해 밸런스를 한 번에 맞춘다.

| 번호 | 기능 | 스펙에 인용할 기획안 항목 | AI가 MCP로 할 에디터 작업 | 내가 확인할 수용 기준 |
| --- | --- | --- | --- | --- |
| 001 | 플레이어 이동·카메라 | 5-1 기본 전제 | 플레이어 오브젝트, Rigidbody2D·Collider, 카메라 추적 연결 | 8방향 이동 속도가 같고, 바다로 나갈 수 없음 |
| 002 | 채집·자원 재생성 | 5-2 자원 | 자원 SO 6종·프리팹 생성, 맵에 배치 | E키로 채집되고, 정해진 시간 뒤 다시 생김 |
| 003 | 인벤토리·UI | 5-2 자원 | Canvas와 슬롯 UI 구성 | 같은 아이템은 쌓이고, 가득 차면 더 안 주움 |
| 004 | 생존 수치·게임 오버 | 5-4 생존 수치 | SurvivalConfig 에셋, 수치 바 UI, 게임 오버 패널 | 수치가 표대로 줄고, 체력 0이면 게임 오버 |
| 005 | 먹기·마시기·샘물 | 5-4, 5-2 | 샘물 오브젝트 배치 | 열매·코코넛·샘물로 표의 만큼 회복 |
| 006 | 제작 시스템 | 5-3 제작 아이템 | 제작법 SO 11종 생성, 제작 UI | 재료가 있을 때만 만들어지고 재료가 빠짐 |
| 007 | 설치물(모닥불·거처·빗물받이) | 5-3 제작 아이템 | 설치물 프리팹, Point Light 2D | 원하는 칸에 설치되고 효과가 동작함 |
| 008 | 낮/밤·체온·잠 | 5-5 낮/밤, 5-4 | Global Light 2D 연결, TimeManager 오브젝트 | 밤에 어두워지고, 모닥불 옆에서 체온이 회복됨 |
| 009 | 구조 봉화·엔딩·저장 | 5-6 엔딩 | 엔딩 화면 구성 | 20배속으로 세 가지 결말이 모두 나오고, 이어하기가 됨 |
| 010 | 난이도 프리셋 | 7-2, 5-7 | 쉬움/보통/어려움 SurvivalConfig 에셋, 시작 화면 선택 UI | 난이도에 따라 감소 속도가 달라짐 |
| 011 | 재난 이벤트 2~3종 | 7-3 재난 후보 | 재난 매니저 오브젝트, 징조 연출(하늘색·문구) | 정해진 날짜에 예고 후 재난이 오고, 대비하면 버틸 수 있음 |
| 012 | 사운드·밸런스·빌드 | 5-7 조정 포인트, 7-4 밸런스 목표 | AudioSource 연결, 빌드 설정 확인 | 게이지가 대부분 30~60%에 머물고, exe로 끝까지 플레이됨 |

001을 시작하기 전에 Tilemap으로 섬(바다·모래·풀)을 직접 그려 둔다. 그래야 AI가 충돌체와 자원 배치를 실제 맵에 맞출 수 있다.

## 7. 위험과 대응

SDD는 작은 작업에는 문서가 과하다는 비판이 있다(Thoughtworks Birgitta Böckeler, 2025). 그래서 스펙은 가볍게 쓰고, 작은 수정에는 SDD를 건너뛴다.

| 위험 | 증상 | 대응 |
| --- | --- | --- |
| SDD 문서 과부하 | 작은 기능에도 수용 기준이 수십 개, 검토할 Markdown이 코드보다 많아짐 | spec.md는 수용 기준 5개 이내로 제한. 버그 수정과 수치 조정은 스펙 없이 바로 요청 |
| 스펙을 무시하는 AI | 기존 코드가 있는데 중복 클래스를 만들거나 헌법을 과하게 적용 | `/speckit.analyze`로 구현 전 점검, plan.md에 "기존 스크립트 목록"을 항상 포함 |
| MCP 불안정 | 연결이 끊기거나, 도구 이름이 버전마다 바뀜 | 연결이 안 되면 스크립트만 AI가 쓰고 에디터 작업은 절차를 받아 직접 하는 방식으로 전환. 패키지 버전은 고정 |
| MCP가 씬을 망가뜨림 | 오브젝트 삭제, 컴포넌트 값 덮어쓰기 | 기능마다 브랜치에서 작업하고, 문제가 생기면 브랜치를 버림. 헌법에 "삭제는 먼저 물어본다" 적용 |
| 컨텍스트 소진 | 대화가 길어지면 앞의 규칙을 놓침 | 기능마다 새 세션 시작. 필요한 내용은 spec·plan·tasks 문서에 이미 있음 |
| 확장 시 대공사 | 난이도·재난을 넣을 때 기존 스크립트를 대량 수정 | 헌법의 "확장 대비 원칙"을 001부터 지킴 |
| 과제 규정 | AI 사용 범위나 공개 의무 위반 | 확인 결과 제한 없음(2026-11-02). 그래도 specs/ 폴더와 retro.md를 남겨 "AI 활용 과정" 증빙으로 쓴다 |
| 이해 부족 | 발표·질의응답에서 코드 설명을 못 함 | 병합 전에 핵심 스크립트 설명을 요청하고 회고에 한 줄로 요약 |

## 8. 출처

- [Unity AI Open Beta: How to get started with MCP](https://unity.com/blog/unity-ai-mcp-how-to-get-started) — Unity 블로그, 2026년 5월
- [Unity MCP overview](https://docs.unity3d.com/Packages/com.unity.ai.assistant@2.0/manual/unity-mcp-overview.html) — Unity 문서
- [MCP for Unity (CoplayDev) README](https://glama.ai/mcp/servers/@CoplayDev/unity-mcp/blob/e3e5485d3904b94962b8cd821d3ad353c02c1ec3/README.md)
- [GitHub Spec Kit](https://github.github.com/spec-kit/)
- [GitHub Spec Kit: A Guide to Spec-Driven AI Development](https://intuitionlabs.ai/articles/spec-driven-development-spec-kit)
- [Understanding Spec-Driven-Development: Kiro, spec-kit, and Tessl](https://www.martinfowler.com/articles/exploring-gen-ai/sdd-3-tools.html) — Birgitta Böckeler, 2025년 10월
- [바이브 코딩 vs 사양 주도 개발](https://www.itworld.co.kr/article/4168198) — ITWorld, 2026년 5월
