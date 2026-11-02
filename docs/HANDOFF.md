# 인수인계 (HANDOFF)

claude.ai 대화(2026-10-27 ~ 11-02)에서 정리한 내용을 Claude Code 세션으로 이어가기 위한 문서다. 새 세션은 이 문서부터 읽는다.

## 지금까지 결정된 것

| 항목 | 결정 | 근거 문서 |
| --- | --- | --- |
| 게임 | 「표류 30일」 2D 탑다운 생존, 30일 버티고 구조 봉화로 구조 | GAME_SPEC 1~4장 |
| 하루 길이 | 480초(8분), 굶지마와 동일. 30일 ≈ 4시간이라 새벽마다 자동 저장 | GAME_SPEC 5-1 |
| 세부 수치 | 자원 6종+샘물, 제작 10종, 생존 수치 4종(체온 포함), 엔딩 3종 | GAME_SPEC 5장 |
| 난이도·재난 | 기본 게임(001~009) 완성 후 추가. 단, 확장 지점 3가지는 처음부터 지킨다 | GAME_SPEC 6~7장 |
| 개발 방식 | SDD(GitHub Spec Kit) + 하이퍼 애자일(기능 1개 = 2~4시간 반복) + Unity MCP | AI_STRATEGY 1~4장 |
| Unity MCP | MCP for Unity (CoplayDev, 무료·MIT). 공식 Unity MCP는 구독 필요해서 제외 | AI_STRATEGY 2장 |
| 백로그 | 001~012 기능 순서 확정 | AI_STRATEGY 6장 |
| 폴더 구조 | `Drift30/` 루트에 문서·specs, Unity 프로젝트는 `Drift30/Unity/` | AI_STRATEGY 3장 |

## 아직 정하지 않은 것

- [ ] 입력 방식: Input System 패키지 / 기존 Input Manager 중 하나 → 정하면 `CLAUDE.md`와 헌법에 기록
- [ ] 아트 리소스 중심 팩 선택 → 후보는 `docs/ASSET_RESEARCH.md`
- [ ] 수업의 AI 사용 허용 범위·공개 의무 확인
- [ ] 재난 이벤트 2~3종 최종 선택 (010~011 진행 전)

## 현재 상태

- 문서 준비 완료: `CLAUDE.md`, `docs/GAME_SPEC.md`, `docs/AI_STRATEGY.md`, `docs/ASSET_RESEARCH.md`, `.gitignore`
- 2026-11-02 완료: `git init -b main`(커밋 전), Python 3.12.10·uv 0.12.19 확인, Spec Kit CLI 1.2.6 설치 후 `specify init --here --integration claude --script ps` 실행 (`.claude/skills/speckit-*`, `.specify/` 생성)
  - Spec Kit 최신 버전은 `--ai` 대신 `--integration`을 쓰고, 명령 이름이 `/speckit.constitution`이 아니라 `/speckit-constitution`(하이픈)이다.
  - `specify` 실행 파일은 `C:\Users\test\.local\bin`에 있고 아직 PATH에 없다 (`uv tool update-shell`로 추가 가능).
- 2026-11-02 완료: Unity 6000.6.7f1, Universal 2D 템플릿으로 `Unity/` 프로젝트 생성 (URP 17.6.0, 템플릿 기본으로 `com.unity.inputsystem` 1.20.1 포함)
- 2026-11-02 완료: MCP for Unity 패키지(`#main`, 서버 `mcpforunityserver==10.3.0`) 설치, Claude Code `/mcp`에서 `UnityMCP` ✔ Connected
  - **포트는 8765를 쓴다.** 8080은 다른 프로젝트(FirstPetabyte Spring Boot)가 쓰고 있어서 충돌했다.
  - Configure 버튼으로 주소가 갱신되지 않아 `claude mcp add --transport http -s local UnityMCP http://127.0.0.1:8765/mcp`로 직접 등록했다.
- 아직 하지 않은 것: 새 세션에서 "씬에 빈 오브젝트 만들기"로 MCP 최종 확인, 첫 커밋, constitution 생성
- MCP for Unity Git URL: `https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main` (버전 고정 시 `#v태그`). 설정은 Window → MCP for Unity → Configure All Detected Clients

## 다음 할 일 (순서대로)

1. **환경 세팅** — `docs/AI_STRATEGY.md` 5장 체크리스트 (남은 것: 아래 마지막 "확인" 한 줄과 첫 커밋)
   - Unity Hub → Universal 2D(URP) 템플릿, 위치 `D:\01_Program\00_Project\Drift30`, 이름 `Unity`
   - `Drift30`에서 `git init`
   - Python 3.12+와 uv 설치 → MCP for Unity 패키지 추가 → Claude Code Auto-Setup → `/mcp`로 연결 확인
   - `specify init . --ai claude` (옵션은 `specify init --help`로 확인)
   - 확인: Claude Code에서 "씬에 빈 오브젝트를 만들어줘"가 에디터에 반영되면 완료
2. **헌법 생성** — `/speckit.constitution`에 AI_STRATEGY 5장의 초안을 넣는다. 입력 방식 빈칸을 채운다.
3. **아트 팩 선택 후 Tilemap 섬 그리기** — 바다·모래·풀, 001 시작 전에 사람이 직접.
4. **001 플레이어 이동·카메라** — `/speckit.specify`로 첫 반복 시작.

## 새 세션 첫 메시지 예시

```text
docs/HANDOFF.md를 읽고 지금 상태를 요약해 줘. 그다음 "다음 할 일" 1번 환경 세팅을 같이 진행하자.
```
