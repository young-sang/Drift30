# 인수인계 (HANDOFF)

claude.ai 대화(2026-10-27 ~ 11-02)에서 정리한 내용을 Claude Code 세션으로 이어가기 위한 문서다. 새 세션은 이 문서부터 읽는다.

## 지금까지 결정된 것

| 항목 | 결정 | 근거 문서 |
| --- | --- | --- |
| 게임 | 「표류」 2.5D(평평한 3D 땅 + 2D 그림, 고정 카메라) 생존, 끝없이 오래 버티기(체력 0 = 게임 오버). 30일 결말·구조 봉화는 2026-11-19 뺌 | GAME_SPEC 1~4장, SYS-01·SYS-03 |
| 하루 길이 | **240초(4분)** — 2026-12-15 사용자 요청으로 절반(`TimeConfig.lengthMultiplier` 0.5, 원값 480은 그대로). 하루 단위 감각 유지: 배고픔·추위 배율 2, 재생성 배율 0.5, 모닥불 240·연료 +60·최대 240·줄어듦 120, 횃불 120초. 한 판 약 36분. 새벽마다 자동 저장 | GAME_SPEC 5-1(480)과 다름 — 문장 고치기 제안 필요 |
| 세부 수치 | 자원 6종+샘물, 제작 10종, 생존 수치 4종(체온 포함), 엔딩 3종 | GAME_SPEC 5장 |
| 난이도·재난 | 기본 게임(001~009) 완성 후 추가. 단, 확장 지점 3가지는 처음부터 지킨다 | GAME_SPEC 6~7장 |
| 개발 방식 | SDD(GitHub Spec Kit) + 하이퍼 애자일(기능 1개 = 2~4시간 반복) + Unity MCP | AI_STRATEGY 1~4장 |
| Unity MCP | MCP for Unity (CoplayDev, 무료·MIT). 공식 Unity MCP는 구독 필요해서 제외 | AI_STRATEGY 2장 |
| 백로그 | 2026-11-19 되감은 뒤로는 번호 대신 영역 ID(SYS·ACT·GAT·INV·CRF·FIX·SUR)로 한 단계씩 기획한다. 기본 먼저, 넓히기는 나중 | `docs/design/*.md` |
| 입력 방식 | Input System 패키지만 사용 (템플릿 기본 포함, 2026-11-02 결정) | CLAUDE.md, 헌법 |
| 아트 | 손그림 2.5D(기준 `docs/images/Drift30_2p5D_DarkTerrainAtlas.png`). 그림은 다른 도구가 만들고 Claude가 Unity에 연결한다 | AGENTS.md, CLAUDE.md |
| 폴더 구조 | `Drift30/` 루트에 문서·specs, Unity 프로젝트는 `Drift30/Unity/` | AI_STRATEGY 3장 |
| AI 역할·피드백 | 단계마다 AI가 세부 기획서(`docs/design/`) 초안 → 피드백 ① → 확정 후 AI가 구현까지 → 플레이 테스트 피드백 ②. GAME_SPEC은 사용자만 수정, 맵·밸런스·커밋·병합은 AI. 기능마다 `retro.md` (2026-11-02 결정, 헌법 v2.0.0) | AI_STRATEGY 4-1·4-1-1·4-2, CLAUDE.md |
| 과제 규정 | 수업의 AI 사용 제한·공개 의무 없음 (2026-11-02 확인) | AI_STRATEGY 7장 |

## 아직 정하지 않은 것

- [x] 세계와 거점을 합치는 방식 → **안 2(잠든 생물 위를 다니는 작은 거점)** (2026-11-27 사용자 결정, DIR-01 4-1)
- [x] 폭풍철 → 거대 생물(맵)이 이동하며 지나가는 곳에 따라 계절·폭풍이 생김. 생물은 자다 깨다 하고, 플레이어는 경로를 읽기만 함. 거점은 플레이어가 따로 만들고 고치기·지키기만(먹이기 없음) (2026-11-27, DIR-01 4-1-1)
- [x] 거점 → 일단은 생물 위의 나무·돌 등 자원으로 짓는 거점, 처음엔 고정(짓기·고치기·지키기), 움직이기는 나중 (2026-11-27, DIR-01 4-2)
- [x] 첫 위협 → 겨울(생물이 깨어 추운 곳으로 걸어 들어감), 징조는 세상에 보이는 것 하나(땅 울림·차가운 하늘·혼잣말) (2026-11-27, DIR-01 4-2)
- [ ] DIR-01 4-2 나머지: 하루·밤의 의미, 배고픔 말고 죽는 이유(겨울 추위로 체온 부활?), 저장·영구 죽음, 제목
- [ ] 재난 이벤트 2~3종 최종 선택 (010~011 진행 전) — DIR-01 이후로는 날씨가 아니라 생물의 상태에서 고른다

## 현재 상태

- **2026-12-15 플레이 테스트 전부 통과 → main 병합, 새 빌드.** 사용자가 `docs/PLAYTEST-2026-12-14.md` ①~⑬을 모두 통과시켰다. 기능 11개(CHAR-02, SUR-04, JRN-01, NOM-01~04, UX-04, END-01, SYS-04, THR-01) 회고를 `specs/*/retro.md`에 쓰고 `char-02-cutout-character`를 main에 병합했다. Windows 빌드 `Builds/Drift30_20261215/Drift30.exe`(빌드 에러·경고 0, 다른 폴더로 복사해 실행 확인). 기말 보고서 초안 `docs/report/02_기말프로젝트_최종보고서_유영상.docx`(커밋 안 함). 커밋 안 된 남의 변경(식물 그림 4장 PNG 교체, URP·ProjectSettings 자동 변경, `_Recovery/`)은 그대로 두었다 — 빌드에는 그림 4장이 작업 트리 상태로 들어갔다.
- **2026-12-15 THR-01 사흘마다 찾아오는 들개 구현 — 같은 브랜치 `char-02-cutout-character`(사이드 세션).** 세부 기획서 `docs/design/THR-01-visiting-beast.md`(확정 `b7e37fc`), `specs/THR-01-visiting-beast/`. 3·6·9…일째 해질녘 "…어디선가 으르렁거리는 소리가 나." → 밤 시작에 플레이어에게서 10칸 넘게 떨어진 해변 칸에 들개 한 마리(`Prefabs/Beast.prefab`). 떠나지 않고 낮에도 쫓는다(플레이어 속도 × 0.8 = 3.2), 방문 날마다 한 마리 더(최대 4). 1칸 안이면 닿자마자 한 번, 그 뒤 2초마다 체력 −15·혼잣말 "앗!". 켜진 모닥불 3칸(`WinterConfig.ProtectionRadius` 참조) 안에는 못 들어오고 둘레를 돈다. 쓰러짐 "짐승에게 쓰러졌다."(`DamageCause.Beast`, enum 끝). 손 제작 돌창(나뭇가지 2·조약돌 1·밧줄 1, `Tool.Spear` enum 끝, 손 칸) — 들개는 `Choppable`(requiredTool = Spear)이라 스페이스 순서(줍기 → 뜯기 → 든 도구에 맞는 대상)는 그대로, 돌도끼·곡괭이·횃불일 때 들개만 가까우면 "창이 있어야 해."(🆕 문구, `ToolUseConfig`). 3번 찌르면 죽고 고기(배고픔 +25, 한 칸 10)·가죽(한 칸 10, 첫 줍기 "질긴 가죽이야. 언젠가 쓸모가 있겠지.")이 떨어진다. 들개가 살아 있으면 은신처·천 텐트에서 "밖에 뭔가 있어. 잘 수 없어."(거두기는 그대로). 저장 `SaveData.BeastCount`(옛 저장 = 0), 이어하면 같은 수가 새로 먼 곳에 나타남. 수치·문구·그림은 `Data/BeastConfig.asset`, 로직 `World/BeastSpawner`(Systems)·`World/Beast`, event `Growled`·`Spawned`·`Bitten`·`Killed`. **남의 파일 고침**: `PlayerToolCarry`(enum·spear 그림), `ToolUseConfig`, `SurvivalStats`·`SurvivalConfig`(원인 하나), `ShelterUser`(잠 막기), `SaveData`·`SaveManager`, `FloatingMessageUI`(구독 둘), `CraftingConfig.handRecipes` 끝 한 줄, SaveCatalog 자동 등록, Island 씬(Systems에 BeastSpawner, 빈 `Beasts` 부모, 참조 연결). MCP로 수용 기준 1~5 확인(상태 값, `specs/THR-01-visiting-beast/tasks.md`), 콘솔 에러 0건. 그림은 Codex v1 5장을 사용자가 모두 승인(12-15)해 교체 끝: `Art/Sprites/Drift30_BeastWalk.png`(4프레임)·`Drift30_BeastBite.png`(3프레임, 0.69배로 줄여 걷기와 크기 맞춤)·`Drift30_ItemMeat.png`·`Drift30_ItemHide.png`·`Drift30_StoneSpear.png`. 걷기 시트의 희미한 점은 지웠다. 임시 그림 `Art/Sprites/Temp/Temp_Beast*`·`Temp_ItemMeat/Hide`·`Temp_StoneSpear`는 이제 안 쓰임(지우기는 물어본 뒤).
- **2026-12-15 SYS-04 생물 컨셉 덜어내기 구현 — 같은 브랜치 `char-02-cutout-character`(사이드 세션).** 세부 기획서 `docs/design/SYS-04-one-hour-trim.md`(확정 `1dca618`), `specs/SYS-04-one-hour-trim/`. 게임은 다시 GAME_SPEC 1장의 난파 표류자 무인도 생존이고, 한 판은 약 1시간(9일째 구조선 엔딩)이다. 바뀐 한 판 흐름: 1~3일 준비 → 4~6일 징조(날씨 혼잣말 "바람 냄새가 달라졌어.") → 7~8일 겨울 → 9일 새벽 "수평선에 배가 보여! 해변으로 가야 해." → 시작 자리에서 가장 먼 해변 칸의 구조 표식(깃발 그림 `Drift30_RescueFlag.png`, 사용자 승인) → [E] 배 부르기 → "N일 만에 섬을 떠났다". **지운 것**: `GroundShake.cs`(Systems의 컴포넌트)와 플레이어·`FloatingMessageUI` 참조, `JourneyStage.Moving`(나머지 enum 값은 숫자 고정 — 에셋이 정수로 저장), `WinterConfig` 흔들림 값, 틈 그림·원본·요청서. 겨울 날짜(7~8·23~25·40~43)와 바퀴 길이는 그대로. 코드 이름(`WinterCycle`·`JourneyStage`·`DeepRift`·`EndingConfig`)은 참조 보존을 위해 그대로. 옛 저장 파일 이어하기 문제 없음(단계·표식은 저장하지 않음). DIR-01·DIR-02·JRN-01·END-01에 "SYS-04에서 덜어냄" 표시, PLAYTEST ⑨·⑫ 고침. MCP로 수용 기준 1~5 확인, 콘솔 에러 0건.
- **2026-12-14 세션 마무리 — 9개 기능이 브랜치 `char-02-cutout-character`에 구현되어 사용자 플레이 테스트만 기다린다. `main`에는 아직 아무것도 병합하지 않았다(지금 main = 옛 캐릭터·엔딩 없음).** 기능: CHAR-02, SUR-04, JRN-01, NOM-01, NOM-02, NOM-03, NOM-04, UX-04, END-01. 한 판 흐름: 1~3일 준비(도구·제작대·모닥불·섬유·은신처) → 4~5일 징조 → 6일 땅 흔들림 → 7~8일 겨울 → 9일 깊은 곳(틈) 열림 → 재우면 엔딩. AI가 에디터에서 ①~⑪ 한 판을 함수 호출로 돌려 모두 통과(결과는 `docs/PLAYTEST-2026-12-14.md` 끝), 그때 찾은 제작대 창·손 목록 재료 겹침은 NOM-04 세션이 고침(`7bf5247`, `e0d02e3`). 보관한 사이드 세션: CHAR-02·SUR-04·JRN-01·NOM-01·NOM-02·UX-04. 남은 세션: NOM-03·NOM-04(그림 승인 대기), END-01(테스트 대기). 알려진 것: `SurvivalGaugesUI.cs:95` NullReferenceException이 플레이 중 Game 창 크기를 바꿀 때 4번 났다는 보고(재현 안 됨).
- **2026-12-14 END-01 깊은 곳과 엔딩 최소판 구현 — 같은 브랜치 `char-02-cutout-character`(사이드 세션).** 세부 기획서 `docs/design/END-01-deep-place-ending.md` 확정(커밋 `63052bf`), `specs/END-01-deep-place-ending/`. 9일째 새벽(첫 겨울이 지나간 날) 혼잣말 "…어디선가 숨소리가 들려. 땅 깊은 곳에서."와 함께 시작 자리에서 가장 먼 땅에 2칸 폭 '틈'(`Prefabs/DeepRift.prefab`, BoxCollider라 걸어 들어가거나 물건을 놓을 수 없음)이 생긴다. 새 `DeepRift`(Systems): `TimeManager.DayStarted`에서 Day ≥ `EndingConfig.openDay`면 놓고, 자리는 `IslandBuilder.Layout`(시드)에서 계산 — 가로로 붙은 땅 2칸, 두 칸 가운데가 모든 자원과 1.5칸 이상, **남쪽(카메라 쪽) 3칸 안에 나무 없음**(측정 중 나무에 가려 안 보여 더한 조건, `clearSouth` 🆕, 시드 50개 모두 조건 만족), 그중 시작 칸에서 가장 먼 것. 새 저장 값 없음, 이어하기·9일째 이후 시작은 첫 DayStarted에서 혼잣말 없이 조용히 놓음. 틈 곁 E(`WorkbenchUser.RiftIsTarget` — 제작대·은신처보다 가까우면 틈, 손 거리 2) → [E] "재우기"(`WorkbenchPromptUI`) → 새 `EndingController`(Systems)가 시간 멈춤·조작 끔(Esc 메뉴 `PauseMenuUI`도 끔) → 새 `EndingUI`(HUD/Ending) 확인 창 "생물을 재운다? 돌아올 수 없다." [재운다] [그만둔다](Esc = 그만둔다, LateUpdate에서 읽어 Esc 메뉴가 같이 열리지 않음). [재운다] → `SaveSystem.Delete()` → 덮개 + 4줄이 실제 시간으로 한 줄씩("…N일 만에 생물을 떠났다") → [제목으로](Enter도). 수치·문구는 `Data/EndingConfig.asset`. 여정(WinterCycle)은 건드리지 않음. **남의 파일 고침**: `WorkbenchUser`(틈 분기)·`WorkbenchPromptUI`(틈 [E])·`FloatingMessageUI`(구독 하나), Island 씬(Systems에 DeepRift·EndingController, HUD/Ending 추가, 참조 연결만). MCP 측정으로 수용 기준 1~5 확인(상태 값 + 캡처 `Unity/Temp/McpShots/END01_*.png`), 콘솔 에러 0건(측정 중 MCP 캡처의 PlayerLoop 재귀 경고는 Unity 내부). 그림: Codex v1(`docs/images/inbox/Drift30_DeepRift_v1.png`, 시트 `Unity/Temp/McpShots/END01_art_v1_sheet.png`) 사용자 승인(2026-12-14) → `Art/Sprites/Drift30_DeepRift.png`에 덮어씀(PPU 928 = 불투명 폭 2칸, 기준점 바닥 가운데). 캡처 `Unity/Temp/McpShots/END01_rift_v1_1920x1080.png`·`END01_rift_v1_1279x719.png`.
- **2026-12-14 UX-04 첫인상 최소판 구현 — 같은 브랜치 `char-02-cutout-character`(사이드 세션).** 세부 기획서 `docs/design/UX-04-first-impression.md` 확정, `specs/UX-04-first-impression/`. ① 조작법 카드: 제목 [새로 시작]이 `GameSession.ShowGuide`를 켜면 섬에서 `GuideCardUI`(HUD/Pause 오브젝트에 붙임)가 시간을 멈추고 카드(조작 키 6줄 + 힌트 + 첫날 할 일 5줄 + [시작하기])를 띄운다. [시작하기]·Enter·Esc로 닫으면 시간이 흐른다. 이어하기·[처음부터](다시 하기)·에디터에서 Island 바로 플레이 때는 안 나온다. Esc 메뉴에 [조작법](버튼 4개로 다시 배치) → 같은 카드, 버튼은 [돌아가기], 닫으면 Esc 메뉴. 문구는 `MenuConfig`(`GuideKey[]`·`guideTasks` 등). 키 안내를 코드와 대조해 초안을 고침: 휘두르기는 좌클릭이 아니라 스페이스, 좌클릭 = 물건 집기·땅에 놓기·나를 눌러 먹기, 우클릭 = 칸의 도구를 손에 들기, 할 일 1 "돌" → "조약돌". ② 쓰러진 이유: `SurvivalStats.DamageCause`(None·Hunger·Cold)·`LastDamageCause`, `TakeDamage(amount, cause)`, `GameOverController.Cause` → 게임 오버 "N일째에 쓰러졌다" 아래 "배고픔에 쓰러졌다."/"추위에 쓰러졌다."(`SurvivalConfig`). ③ Windows 빌드 `Builds/Drift30_20261214/`(git 제외, `.gitignore` `/Builds/`), 결과 `specs/UX-04-first-impression/build-check.md`. **남의 파일 고침**: `SurvivalStats`(SUR-04)·`ColdExposure`(JRN-01, 호출 인자 하나)·`GameOverController`·`GameOverUI`·`PauseMenuUI`·`TitleMenuUI`·`SaveSystem`(GameSession 칸 하나)·Island 씬(HUD/Pause에 GuideCardUI 추가·PauseMenuUI.guideCard 연결, 저장하며 NOM-03이 없앤 `WorkbenchWindowUI.offset` 남은 값 2줄이 지워짐). MCP 측정으로 수용 기준 1~3 확인(상태 값), 콘솔 에러 0건.
- **2026-12-14 NOM-04 천 텐트(텐트 3단계) 구현 — 같은 브랜치 `char-02-cutout-character`(사이드 세션).** 세부 기획서 `docs/design/NOM-04-cloth-tent.md` 확정, `specs/NOM-04-cloth-tent/`. **코드 수정 없음** — NOM-01 은신처 구조에 데이터만 더함: `Item_ClothTent`(id `cloth_tent`, 한 칸 1, `useCount` 15, `plantPrefab` = `Prefabs/ClothTent.prefab`, 처음 펼침 "이건 오래 쓰겠어."), `Data/ShelterData_ClothTent.asset`(거둠 "텐트를 챙겼어.", 해짐 "텐트가 해졌어.", 나머지는 은신처와 같음), `Prefabs/ClothTent.prefab`(Shelter.prefab 복제, SaveTag "ClothTent"), `Recipe_ClothTent`(판자 4·천 6·밧줄 3·말뚝 4 → 인벤토리). 기능은 임시 은신처와 같은 잠(×20·자는 동안 추위 없음)뿐, 보온·방습·보관함 없음. **남의 파일 고침**: `CraftingConfig.workbenchRecipes` 맨 아래 한 줄(제작대 창 6줄 — NOM-03 세션에 알림), SaveCatalog 자동 등록. 재료 4개가 제작대 창 줄에서 잘려(NOM-03 발견) 사용자 결정 "넘어가는 것은 창을 아래로 넓히기"로 `CraftingPanelUI`(한 줄 3개, 넘치면 다음 줄 + 그 칸만 아래로 길어짐, `RowHeightOf`·`ListHeight`)·`WorkbenchWindowUI.Layout`(높이 = `ListHeight`) 고침. 이어서 재료 3개 줄도 세 번째 재료가 단추에 깔려(메인 세션 테스트, 사용자 요청) 한 줄 재료 수를 단추 왼쪽 폭으로 계산하게 고침(지금 2개). 왼쪽 손 목록도 펼칠 때만 줄바꿈 + 그 줄만 한 단 길어져 다음 칸 위에 겹침(접힌 칸은 정사각 그대로). 그림 임시 = 임시 은신처 그림(땅·아이콘). MCP 측정으로 수용 기준 1~3과 임시 은신처 3밤 회귀 확인(상태 값), 콘솔 에러 0건. 그림 v1 두 장 사용자 승인(2026-12-15) → `Art/Sprites/Drift30_ClothTent.png`(크기 표 1.5칸)·`Drift30_ItemClothTent.png`로 교체, [E] 1.84·막대 1.62(지붕 위).
- **2026-12-14 NOM-03 베틀·천·말뚝 구현 — 같은 브랜치 `char-02-cutout-character`(사이드 세션).** 세부 기획서 `docs/design/NOM-03-loom-cloth.md` 확정, `specs/NOM-03-loom-cloth/`. 제작대 창 맨 아래 베틀(판자 4·나뭇가지 6·밧줄 3 → `Item_Loom`, 인벤토리로 들어옴)·말뚝(통나무 1 → 2, `Item_Stake`). 베틀은 은신처처럼 커서에 들고 칸을 클릭해 놓는다(`plantPrefab` = `Prefabs/Loom.prefab`, 제작대 프리팹 복제 + `Workbench.source = Loom` + SaveTag "Loom"). 놓으면 거둘 수 없다. 처음 놓으면 "이제 천을 짤 수 있겠어."(차례 기다림, `ItemData.firstPlaceLine` + `FirstFindTracker.FirstPlaced`, 키 `placed:loom`으로 처음 얻은 목록에 저장). 베틀 곁 2칸 E → 씬 `HUD/LoomWindow`(제작대 창 복제, source = Loom) "베틀" 창에서 실 4 → 천 1(`Item_Cloth`, `CraftingConfig.loomRecipes`). 제작대·베틀·은신처 중 더 가까운 쪽이 E를 받는다(베틀도 `Workbench` 컴포넌트라 기존 규칙 그대로). 창 로직 공유: `CraftingPanelUI.RecipeSource.Loom`(enum 맨 끝), `CraftingConfig.RecipesFor/ReachFor/TitleFor`, `WorkbenchWindowUI.source`(연 시설의 목록일 때만 보임). 제작대 창이 줄이 늘며(NOM-04 천 텐트까지 6줄) 플레이어를 가려, **사용자 결정으로 제작대·베틀 창을 화면 오른쪽 가운데로 옮김**: `CraftingConfig.stationWindowRightMargin` 24·`stationWindowTopReserve` 170(오른쪽 위 HUD)·`stationWindowBottomReserve` 130(인벤토리 줄), 남은 세로 공간 가운데에 두고 넘치면 창을 줄인다(`WorkbenchWindowUI`의 `offset`·`topMargin` 칸은 없앰). 1920×1080·1279×719 캡처로 캐릭터·HUD·인벤토리와 안 겹침 확인(`Unity/Temp/McpShots/NOM03_window_right_*.png`). 남은 문제: 천 텐트 줄은 재료 4개라 4번째가 [만들기] 단추 밑에 잘림(NOM-04에 알림). 지금 제작대는 만들자마자 놓기로 들어가는 방식(`Recipe_Workbench.placePrefab`)이라 베틀과 다르다(제작대는 그대로 둠). **남의 파일 고침**: `ItemData`(칸 하나), `PlayerPlacer`(`LastPlacedItem`), `FirstFindTracker`(event 하나·`placer` 참조), `FloatingMessageUI`(구독 하나), `WorkbenchUser`(거리·`Current`), 씬(LoomWindow 추가·FirstFindTracker.placer). 저장 코드 변경 없음. 그림 4장(놓인 베틀 1.2칸·베틀·천·말뚝 아이콘) v1 사용자 승인(2026-12-15) 후 `Art/Sprites/`에 적용. MCP 측정으로 수용 기준 1~4 확인(상태 값), 콘솔 에러 0건.
- **2026-12-14 NOM-02 식물 섬유·실 구현 — 같은 브랜치 `char-02-cutout-character`(사이드 세션).** 세부 기획서 `docs/design/NOM-02-plant-fiber.md` 확정, `specs/NOM-02-plant-fiber/`. 새 채집 대상 섬유풀(`Prefabs/FiberGrass.prefab`, `Data/HandHarvest/Node_FiberGrass`): 맨손 스페이스로 식물 섬유 ×2, 120초 뒤 다시 자람, 겨울엔 멈춤. 처음 뜯으면 "질긴 풀이네. 꼬면 실이 되겠어.". 섬 생성 `ResourceKind.FiberGrass`(enum 맨 끝), 초원 0.2·숲 0.1·최소 6(시드 50개 통과). 손 제작 목록 맨 아래 식물 섬유 ×3 → 실 ×1(`Recipe_Thread`), 실은 지금 쓸 곳 없음. 실을 처음 만들면 "실 완성!" 뒤 차례로 "이걸로 뭘 짤 수 있을 텐데…" — UX-01(제작은 혼잣말 없음)은 그대로 두고 `ItemData.firstCraftLine` + `FirstFindTracker.FirstCrafted`를 따로 둠. 밧줄은 그대로(마른 풀 3 → 2), 끈 없음. **남의 파일 고침**: `ItemData`(칸 하나), `FirstFindTracker`(event 하나), `FloatingMessageUI`(구독 하나), `IslandGenConfig.cs`(enum 하나). 저장 코드 변경 없음. 주의: 섬 생성 비율이 바뀌어 같은 시드라도 배치가 달라져 **이전 save.json은 이어하기가 어긋날 수 있다**(생성 순번 기준). 그림: 섬유풀 `Drift30_FiberGrass.png`(0.5칸), 밑동 `Drift30_FiberGrassCut.png`(0.45칸), 아이콘 `Drift30_ItemPlantFiber.png`·`Drift30_ItemThread.png` — 후보(밑동 v2·섬유 v2·실 v4) 사용자 승인(2026-12-14) 후 교체. MCP 측정으로 수용 기준 1~4 확인(상태 값), 콘솔 에러 0건.
- **2026-12-14 NOM-01 임시 은신처(텐트 1단계) 구현 — 같은 브랜치 `char-02-cutout-character`(사이드 세션).** 세부 기획서 `docs/design/NOM-01-temp-shelter.md` 확정, `specs/NOM-01-temp-shelter/`. 제작대 창에서 나뭇가지 6·마른 풀 10·밧줄 2 → 임시 은신처(한 칸 1개). 커서에 들고 칸 클릭 → 걸어가서 펼침(씨앗 심기 경로 재사용: 아이템 `plantPrefab` = `Prefabs/Shelter.prefab`). 은신처 곁(제작대 거리 2칸) E: 해질녘·밤 = 잠(이동 끔·추위 없음·`Time.timeScale` ×20, 새벽 `PhaseStarted(Dawn)`에 저절로 깸 — 자동 저장보다 먼저라 닳은 값이 저장에 들어감, 깨면 `GameSpeed.Current`로 돌아감, 자는 중 F1~F3이 바꿔도 잠 배율로 되돌림), 새벽·낮 = 거두기(꽉 차면 "짐이 꽉 찼어."). 제작대와 둘 다 가까우면 더 가까운 쪽, [E] 칸 오른쪽에 "자기"/"거두기". 3밤 자면 무너짐. 남은 횟수는 인벤토리·손 칸 막대(`WearBar`, `ItemData.useCount`·`HasWear`·`WearMax`로 횃불과 함께)와 펼친 은신처 위 막대(`ShelterWearUI`). 자는 화면 = `SleepOverlayUI`(덮개 + "잠들었다…", 움직임 없음). 수치·문구는 `Data/ShelterData.asset`(가죽·천 텐트는 SO·아이템·프리팹만 더하면 됨), 쓸 수 있는 횟수는 `Item_Shelter.useCount`(횃불 `burnSeconds`와 같은 자리). 저장: `PlacedSave.Used`(펼친 것), 칸 `Used`(접은 것). **남의 파일 고침**: `WorkbenchUser`(E를 가까운 쪽에), `ColdExposure`(JRN-01 담당, `sleeper` 필드 하나), `PlayerPlacer`(`LastPlacedUsed`), `FloatingMessageUI`·`WorkbenchPromptUI`·`WearBar`·`ItemData`·`SaveData`·`SaveManager`. Island 씬: Player에 `ShelterUser`, HUD에 `ShelterWear`·`SleepOverlay` 추가와 참조 연결만. MCP 측정으로 수용 기준 1~5 확인(상태 값), 콘솔 0건. 그림 v1 두 장(`docs/images/inbox/Drift30_TempShelter_v1.png`·`Drift30_ItemTempShelter_v1.png`, 시트 `Unity/Temp/McpShots/NOM01_art_v1_sheet.png`) 사용자 승인(2026-12-14) → `Art/Sprites/Drift30_TempShelter.png`(1.3칸)·`Drift30_ItemTempShelter.png`로 교체, [E]·막대 높이를 지붕 위로 맞춤.
- **2026-12-13 JRN-01 생물의 여정 구현 — 같은 브랜치 `char-02-cutout-character`(사이드 세션).** 세부 기획서 `docs/design/JRN-01-creature-journey.md` 확정, `specs/JRN-01-creature-journey/`. 여정 한 바퀴 = 잠듦 3 → 징조 2(색조) → 이동 1 → 겨울 → 잠듦 3 → 징조 2(색조 없음) → 이동 1 → 조용한 곳 2, 겨울 2→3→4일·추위 ×1.0→1.25→1.5, 3바퀴째부터 18일 바퀴 되풀이(겨울 7~8·23~25·40~43·58~61일). 단계 목록은 `WinterConfig.legs`(`JourneyLeg`: 종류 `JourneyStage`·바퀴별 날 수·색조·새벽 혼잣말)에 데이터로 있고, 에셋·클래스 이름은 장면 참조를 지키려고 `WinterConfig`·`WinterCycle` 그대로. 조용한 곳은 `JourneyStage.Quiet` — 폭풍은 새 종류를 더해 그 칸을 바꾸면 된다. 이동 날 흔들림 = 새 `GroundShake`(Systems 오브젝트, 하루 시각 기준 45초마다 4초, 2초 전 "또 온다…")가 정적 `IsShaking`·`MoveSpeedFactor`(0.4)를 두고 `PlayerMover`·`PlayerToolUse`·`PlayerPickup`(뜯기 포함)이 읽는다. **Player 오브젝트는 바꾸지 않음**(스크립트 세 줄만). "겨울이 지나갔다" 알림(`DayBannerUI`), 새벽 혼잣말은 `WinterCycle.DawnLineSpoken`. 새 저장 값 없음(날짜·시각에서 다시 계산). 조용한 곳 앞 징조 혼잣말 2줄("땅이 또 울려… 이번엔 어디로 가는 걸까." / "바람이 잔잔해. 춥지는 않을 것 같아.")은 기획서에 없던 문구라 AI가 지었다. MCP 측정으로 수용 기준 1~5 확인, 콘솔 0건.
- **2026-12-13 SUR-04 체력 회복(붕대) 구현 — 같은 브랜치 `char-02-cutout-character`(사이드 세션).** 세부 기획서 `docs/design/SUR-04-healing.md` 확정, `specs/SUR-04-healing/`. 붕대 = 마른 풀 3 → 1, 체력 +25, 배고픔 0, 한 칸 10(`Item_Bandage`·`Recipe_Bandage`, 왼쪽 기본 제작 목록 맨 아래). `ItemData.healthRestore`·`IsHealing`, `SurvivalStats.Heal`·`IsHealthFull`, `HeldItem.UseOnPlayer`(먹을 수 있으면 먹고 아니면 감기)·`HealOne`(체력 가득이면 줄이지 않고 `HealRefused`), 문구 "좀 낫네."/"다친 데가 없어."는 `SurvivalConfig`. 씬 수정 없음. MCP 측정으로 수용 기준 1~5 확인(상태 값). 아이콘은 임시로 밧줄 그림, 새 그림 요청서 `docs/art/requests/Drift30_ItemBandage.md`. CHAR-02 T009 뒤 다시 측정해 플레이어 클릭 판정(새 리그 렌더러)까지 확인, 콘솔 0건. 붕대 그림 v1 사용자 승인 → `Art/Sprites/Drift30_ItemBandage.png`로 아이콘·땅 그림 교체.
- **2026-12-07 플레이어 캐릭터 다시 만들기(CHAR-02) 시작 — 브랜치 `char-02-cutout-character`(main에서).** 사용자 결정으로 `Unity/Assets/Art/Sprites/Player/` 안을 전부 지웠다(리본 프레임 그림·컷아웃·도구 자세표 `ToolCarryPoses`·옛 캐릭터 2종, 643파일 70MB, 커밋 전). 리본 원본 시트(`docs/images/Drift30_RibbonCastaway_*`, inbox 리본 시트), 리본 안내 시트·요청서도 지웠다. 디자인 기준 그림 `docs/images/Drift30_RibbonRig_Idle.png`·`Walk.png`는 남겼다. Codex의 `codex/ribbon-cutout-walk` 브랜치는 버리기로 함(브랜치 자체는 남아 있음). **지금 Island를 플레이하면 플레이어가 안 보이고 `PlayerToolCarry.Awake`에서 NullReference가 난다** — 새 리그를 붙이면 없어진다. 세부 기획서 `docs/design/CHAR-02-cutout-character.md` **확정**(2026-12-07), `specs/CHAR-02-cutout-character/`. 전신 시안 v1·v2 생성(`docs/images/inbox/Drift30_RibbonTurnaround_v*.png`, v2는 배경을 먹선 기준 채우기로 지운 `_v2_clean`) → v2 확정(2026-12-08, `docs/art/guides/Drift30_RibbonTurnaround_master.png`). 부위는 시안을 그대로 잘라 만든다: `tools/artloop/rig_cut.py parts`(경계 `ribbon_rig_cuts.json`, 결과 `Unity/Assets/Art/Sprites/Player/Ribbon/{Front,Side,Back}/` 15·15·14장 + 관절 `docs/art/guides/ribbon_rig_layout.json`), `stress`(시험 자세), `assemble`(재조립 확인). 옆모습 몸통·치마는 팔에 가려진 곳이 넓어 그 부위만 따로 받아(`docs/art/requests/Drift30_RibbonSideBody.md` → `docs/art/guides/Drift30_RibbonSideBody.png`) 윤곽과 몸통 뒤쪽 밑그림으로 쓴다(`ribbon_rig_cuts.json`의 `rig.underlay`). **T005 리그 프리팹 사용자 확인(2026-12-13)**: `Unity/Assets/Art/Sprites/Player/Ribbon/RibbonRig.prefab` = SortingGroup 루트 / `Front`·`Side`·`Back`(하나만 켬) / `Hips` / 부위 뼈대 계층(부위 오브젝트 = 뼈대, 스프라이트 기준점 = 관절), `Sprites-Default`, PPU 632(1920×1080에서 키 190px, 1279×719에서 127px), 원점 = 발바닥 가운데, 기울기·스케일 없음. 시안과 1:1 비교에서 앞·뒤 윤곽 차이 0.5% 이하. 다각형 경계 사이 빈틈은 `rig_cut.py`의 `seal`(맞닿은 뒤 부위에 붙임)로 메웠다. 조립 본문 `tools/artloop/unity/ribbon_rig_build.cs.txt`(MCP execute_code로 실행, 부위를 다시 자르면 다시 실행). **T006 서기·걷기 사용자 확인(2026-12-13)**: `Ribbon/Clips/{Front,Side,Back}{Idle,Walk}.anim` + `RibbonRig.controller`(기존 상태 이름 그대로, 기본 `FrontIdle`, 프리팹 루트 Animator에 연결). 클립이 `m_IsActive`로 방향 모습을 바꿔 켠다. 서기 2초(몸통 5px 오르내림, 묶은 머리 늦게), 걷기 0.8초(옆: 허벅지 ±24°·무릎·팔 반대 흔들기, 앞·뒤: 다리 번갈아 들기·엉덩이 쏠림). 키 값은 `tools/artloop/unity/ribbon_clips_build.cs.txt` 표에 있다(plan의 "리그 데이터 에셋" 대신, 코드 컴파일 없이 다시 만들 수 있게). 미리보기 `Unity/Temp/McpShots/char02_walk_preview.gif`·`char02_walk_strip.png`. **T007~T009 끝(2026-12-13, 사용자 플레이 테스트 전)**: 줍기·채집·휘두르기 클립(`tools/artloop/unity/ribbon_actions_build.cs.txt`, 왼·오 뜯기는 `SideGather` 공유), 손 뼈대 `Tool` 칸(앞 ForearmL 순서 12·뒤 ForearmR·옆 ForearmL). `PlayerDirectionalAnimation`은 `flipRoot`(리그 루트) 좌우 반전, `PlayerToolCarry`는 `Tool` 칸에 그림만 끼움, `PlayerToolUse` 휘두르기는 3방향 모두 `HoldOverride`, `ToolCarryPoses` 삭제. Island `Player/Ribbon Visual`(기울기 50°, 스케일 1)에 `RibbonRig`를 붙였고 옛 그림 부품은 지웠다. 플레이어가 다시 보이고 `PlayerToolCarry.Awake` NullReference 없음, 콘솔 0건. **휘두르기 다시 짬(2026-12-13, 사용자 확정)**: 두 손 가로 후려치기(어깨 옆에 세움 → 허리 높이로 가로질러 찍음 → 반대쪽), 자세 5개 끊어 치기(계단식 키), 평소 도끼 머리는 위. 도끼 각도별 그림 3장 `Ribbon/Tools/Drift30_StoneAxe{Side,Edge,Toward}.png`을 칸의 `ToolView` 값(클립 키)으로 `PlayerToolCarry.stoneAxeViews`에서 골라 끼움, 찍는 순간 궤적 그림 `Drift30_SwingTrail.png`(0.62~0.92). 커밋 `013ba60`.
- 2026-12-07 아트 루프: `docs/art/ART_BIBLE.md`(그림 기준 확정)와 `tools/artloop/artloop.py`(요청서 → Codex `$imagegen` → `docs/images/inbox/`). 식물 그림 6장을 굵은 먹선으로 다시 그렸다(PNG만 교체, 미커밋). main의 `SpriteSizeTable` 방식에서 크기가 맞는지는 아직 확인 전. 바이블 11장 5번: 캐릭터 동작은 그림으로 그리지 않고 부위 키프레임으로만 만든다.

- 나무 타격 시 수관의 여러 높이와 위치에서 잎이 시차를 두고 떨어진다. 돌 타격 시 앞쪽과 옆쪽 외곽의 여러 지점에서 작은 조각이 가까운 지면으로 튄다. 대상마다 전체 범위를 담은 256×256 프레임 6장의 시트를 한 번 재생한다.

- Belisa Plumilla Manual의 고전적인 펜글씨를 참고해 일차·시간대용 한글 글꼴 `Unity/Assets/Art/Drift30-PenJournal-Regular.ttf`를 추가했다. Noto Serif KR 기반이며 1920×1080과 1279×719 미리보기에서 확인했다. Unity 화면 적용 전이다.

- 날짜·시간대처럼 짧은 문구용 보조 글꼴 `Unity/Assets/Art/Drift30-TideNotes-Regular.ttf`를 추가했다. 얇은 획에 작은 굴곡을 주고 숫자 폭을 통일했다. 1920×1080 및 1279×719 미리보기로 확인했다.

- 인벤토리·제작 메뉴·상태 표시용 한글 글꼴 `Unity/Assets/Art/Drift30-Logbook-Regular.ttf`를 추가했다. Noto Sans KR의 획을 다듬은 SIL OFL 변형이며, 완성형 한글 11,172자와 기본 영문·숫자를 지원한다.

- 나무 모닥불을 장작 `Drift30_CampfireWoodBase.png`와 불꽃 `Drift30_CampfireWoodFlame.png`으로 분리했다. 두 스프라이트의 캔버스와 Unity 피벗을 맞췄다.

- 점화된 손 횃불을 `Unity/Assets/Art/Sprites/Drift30_Torch.png`에 투명 단일 Sprite로 추가했다. LIT-01 장착·아이콘 연결 전이다.

- 인벤토리용 재 아이템 그림 `Drift30_ItemAsh.png`를 투명 단일 Sprite로 추가했다. 재 아이템 데이터 연결 전이다.

- 꺼진 장작 모닥불의 재와 탄 장작 조각을 `Drift30_CampfireWoodOut.png`로 추가했다. 점화 Sprite와 1345×1169 캔버스 및 피벗을 공유한다. Island 연결 전이다.

- 나무 판자와 돌벽돌을 1254×1254 투명 단일 Sprite인 `Drift30_ItemPlank.png`와 `Drift30_ItemStoneBrick.png`로 추가했다. 아이템 데이터 연결 전이다.

- 심은 직후 어린 묘목과 이후 자란 묘목 Sprite인 `Drift30_CoastalSeedling.png`와 `Drift30_CoastalSapling.png`를 추가했다. Island 연결 전이다.

- 잔가지 덤불의 채집 전후 Sprite인 `Drift30_TwigBush.png`와 `Drift30_TwigBushPicked.png`를 추가했다. Island 연결 전이다.

- 날개 달린 식재용 나무 씨앗을 Drift30_TreeSeed.png로 만들고 Item_TreeSeed의 바닥 외형과 인벤토리 아이콘에 연결했다.

- 베리를 딴 뒤의 덤불 스프라이트를 `Unity/Assets/Art/Sprites/Drift30_BerryBushPicked.png`에 추가했다. Island 상태 전환 연결 전이다.

- 장작 모닥불의 장작을 고정하고 불꽃 윗부분만 흔들리는 8프레임 반복 애니메이션을 `Unity/Assets/Art/Sprites/CampfireWoodMotion/CampfireWoodAnimated.prefab`에 추가했다. Unity에서 프레임 전환과 반복 연결을 샘플링했다. Island 배치 전이다.

- 돌 테두리 없이 장작만 교차해 쌓은 점화 모닥불 변형 `Drift30_CampfireWood.png`를 추가했다. Island 배치 전이다.

- 모닥불 점화·소등 스프라이트 `Drift30_Campfire.png`와 `Drift30_CampfireOut.png`를 추가했다. 736×640 투명 캔버스와 돌 밑동, Unity 피벗을 공유한다. Island 배치 전이다.

- TIM-01 항해 시계 가장자리에 시간대별 색 띠 `Drift30_ClockPhaseInlay.png`를 적용했다. 현재 시간대의 기호와 글자도 각 띠의 색과 맞춘다. Island에서 네 시간대 전환, 1920×1080 Game 뷰와 1279×719 시계 격리 렌더, 콘솔 오류 0건을 확인했다.

- TIM-01 시계 아래에 현재 시간대 한글 표시를 추가했다. 새벽·낮·해질녘·밤 구간을 화면에는 각각 새벽·아침·저녁·밤으로 표시한다.

- TIM-01 시계를 황동 케이스와 검푸른 다이얼의 항해 시계로 교체했다. 구간 시작 눈금과 해·달 기호의 위치는 실제 시간 경계에 맞추며, 현재 시간대 기호가 밝아진다. 바늘은 바깥쪽을 돌고 날짜는 중앙에 표시된다.

- TIM-01 시계의 시간대 띠를 공용 종이 질감 `Drift30_ClockBand.png`와 저채도 톤으로 교체했다. 시간대 구간은 기존 TimeConfig 경계로 그린다.

- TIM-01 시계에 날짜용 유목 원판 `Drift30_ClockDial.png`와 황동 바늘을 연결했다. 시간대 고리는 차분한 황토·적갈색·청회색으로 조정했고, 날짜는 밝은 크림색으로 표시한다.

- TIM-01 시계용 `Drift30_ClockFrame.png`와 `Drift30_ClockHand.png`를 `Unity/Assets/Art/Sprites/`에 추가했다. 두 파일 모두 256×256 투명 PNG와 중앙 피벗의 단일 Sprite 설정을 갖춘다. 바늘은 캔버스 중앙에서 위로 뻗는다. Island 적용 전이다.

- 베리와 당근 아이템 스프라이트를 `Drift30_ItemBerry.png`와 `Drift30_ItemCarrot.png`로 추가했다. 아이템 데이터 연결 전이다.

- 채집 전 베리 덤불 스프라이트를 `Unity/Assets/Art/Sprites/Drift30_BerryBush.png`에 추가했다. Island 적용 전이다.

- 잎을 중간 크기로 조정한 땅에 묻힌 당근 아트 `Unity/Assets/Art/Sprites/Drift30_PlantedCarrot.png`를 추가했다. Island 배치 전이다.

### 단계 진행 (Claude, 2026-11-22 기준, 로컬 main = UX-01 병합, 원격 main = `24f6cf1` — push 전)

| 단계 | 내용 | 상태 |
| --- | --- | --- |
| SYS-01·02·03 | 끝없는 생존으로 목표 변경, 기능 되감기, 2.5D 섬(50칸 시험 섬)·이동 | 병합 |
| ACT-01 | 스페이스로 도구 휘두르기(도끼 → 나무, 곡괭이 → 돌무더기) | 병합 |
| GAT-01·02 | 나무·돌무더기 캐면 통나무·돌 떨어짐, 건초 뜯기(마른 풀), 나뭇가지·조약돌 줍기 | 병합 |
| INV-01 | 아래 12칸 인벤토리, 스페이스로 줍기 | 병합 |
| CRF-01 | 왼쪽 제작 목록(아이콘 칸, 마우스 올리면 펼침): 돌도끼·곡괭이 | 병합 |
| INV-02 | 우클릭으로 도구를 손 전용 칸에 들기·내려놓기, 손·모자·옷·가방 칸(손만 동작) | 병합 |
| CRF-02 | 밧줄(마른 풀 3 → 2), 제작대(통나무 3·돌 2·밧줄 2)를 마우스로 고른 칸까지 걸어가 놓기. 제작대 제작법은 비어 있음 | 병합 |
| FIX-01 | 앞·뒤 휘두르기에 든 도구 얹기, 끌어서 버리기, 놓기 중 우클릭 겹침, "도끼가 필요하다" | 병합 |
| SUR-01 | 배고픔·체력, 게임 오버·다시 하기, F1~F3 빨리 감기, 오른쪽 위 둥근 게이지(그림 적용) | 병합 |
| FOD-01 | 열매 덤불·먹기, 모든 아이템 커서에 들기(칸 클릭: 들기·놓기·합치기·바꾸기, 플레이어 클릭: 먹기, 땅 클릭: 버리기) | 병합 |
| TIM-01 | 480초 하루(새벽·낮·해질녘·밤), 밤 어둠 막(UI는 밝음), 항해 시계, "N일째"·"해가 진다", `TimeManager` 시간 이벤트 | 병합 |
| CRF-03 | 모닥불(기본 목록, 통나무 4·나뭇가지 2·마른 풀 2), 480초 타며 밤에 둘레 3칸 밝힘, 다 타면 재 | 병합 |
| RES-01 | 열매 덤불·잔가지 덤불 재생성, 나무를 베면 씨앗(0~2개) → 심기 → 새싹 → 어린 나무 → 2일 뒤 나무, `RegrowthConfig` 배율 | 병합 |
| (정리) | 인벤토리·장비 칸 그림(`Drift30_InventorySlot`) 적용, CLAUDE.md 규칙 정리 | 병합 |
| MAP-01 | 시작할 때 시드로 32×24 섬 생성(해변·숲·초원·돌밭), 구역 밀도 + 최소 보장, 시드 50개 보장 통과 | 병합 |
| SAV-01 | 시작 화면(이어하기·새로 시작), 새벽 자동 저장 + Esc 메뉴 [저장], 섬의 바뀐 것까지 이어하기, 쓰러지면 저장 삭제 | 병합 |
| SUR-02 | 밤의 위험: 불빛 밖 어둠에 3초 있으면 -50, 3초마다 또 -50(2대면 쓰러짐), 붉은 테두리, 밤 밝기 0.02 | 병합 |
| CRF-04 | 제작대 곁 E로 제작대 창(나무 판자 = 통나무 4, 돌벽돌 = 돌 3), [E] 안내, E·Esc·멀어지면 닫힘 | 병합 |
| (정리) | 판자·돌벽돌 그림 연결, 끌어서 버린 아이템이 안 보이고 저장 안 되던 버그(MAP-01 이후, 꺼진 시험 섬 묶음 아래 생성) 수정 | 병합 |
| LIT-01 | 모닥불 연료(나뭇가지 +120초, 최대 480, 걸어가서 넣기), 남은 240초부터 불꽃·빛 줄어듦(장작은 그대로), 다 타면 재 떨구고 사라짐, 횃불(왼쪽 목록, 손에 들 때만 240초, 빛 2칸, 남은 시간 막대) | 병합 |
| (정리) | 넓히기 전 에셋 기반: `SaveCatalog` 자동 맞춤(새 `ItemData`·`SaveTag` 프리팹 자동 등록, 빈·겹친 id 에러), `Data/SpriteSizeTable`(그림마다 불투명 부분 가로 칸 수 → PPU 계산, 새 그림은 맨 아래 가운데 자동 기준점, 기존 15장 화면 크기 그대로 옮김), UI 그림은 `Art/Sprites/UI/`, 규칙은 `AGENTS.md` | 병합 |
| UX-01 | 화면 피드백: 스페이스 대상 1.3배 밝히기, 이번 판에서 처음 얻을 때만 혼잣말(저장에 남김), 말 차례(대답은 끊고 들어옴, 끊긴 혼잣말은 다시), 안내 문구를 반말 혼잣말로(숫자 없음), 인벤토리·장비 칸 이름, 글꼴(말·시계 = PenJournal, 나머지 = Logbook) | 병합 |
| UX-02 | 손맛: 처음 만든 코드 움직임(포물선·눌림·작아짐·자라나기·불꽃·점 조각)은 피드백 ②로 모두 뺌. 나무·돌무더기를 도구로 맞힐 때 다른 도구가 그린 효과 시트(잎이 수관에서 떨어짐, 돌 조각이 외곽에서 내려앉음)를 한 번 재생(`HitEffect`·`SpriteSheetPlayer`·`HitEffectData`). 소리는 다음 | 병합 |
| UX-03 | 안전망(범위를 줄임): 테스트용 빨리 감기 F1~F3를 에디터에서만(빌드에서는 무반응·배속 표시 없음). 플레이 중 재컴파일 때 `InteractionHighlighter` 에러 방지 | 병합 |

- 단계마다 `docs/design/<ID>.md`(피드백 기록)와 `specs/<ID>/`(spec·plan·tasks·quickstart·retro)가 있다.
- 회고에서 제안한 CLAUDE.md 규칙과 GAME_SPEC 변경 제안(CRF-02 밧줄·제작대 등)은 사용자 결정을 기다린다.

### 아트 작업 기록 (다른 도구)

- SUR-01 생존 HUD에 쓸 공용 원형 유목 테두리 `Drift30_SurvivalGaugeFrame.png`와 생명력·배고픔 아이콘 `Drift30_HealthIcon.png`, `Drift30_HungerIcon.png`를 `Unity/Assets/Art/Sprites/`에 추가했다. 테두리는 중앙이 투명하며 세 그림 모두 단일 Sprite로 준비했다. Island 적용 전이다.

- 공용 도구 휘두르기용 정면·후면 빈손 프레임을 방향별 8장 제작했다. 기존 발 위치를 기준으로 640×672에 정렬해 `RibbonSwingFront`와 `RibbonSwingBack`에 `*ToolSwing_Empty_01~08.png`로 저장했다. `docs/images/Drift30_RibbonCastaway_*ToolSwing_Empty*.png`에 미리보기와 시트가 있다. 장착 도구 합성과 클립 연결은 다음 단계다.

- 하단 인벤토리·장비 칸에 사용할 `Unity/Assets/Art/Sprites/Drift30_InventorySlot.png`를 제작했다. 제작 목록의 유목 테두리와 어두운 올리브색을 맞춘 144×144 투명 PNG이며, 9-slice 설정을 포함한다. Island 적용 전이다.

- 마른 풀을 꼬아 만든 밧줄을 Unity/Assets/Art/Sprites/Drift30_Rope.png에 투명 단일 Sprite로 추가했다. 제작 UI 적용 전이다.

- 밧줄로 묶은 통나무와 조약돌로 구성한 작업대 스프라이트를 `Unity/Assets/Art/Sprites/Drift30_Workbench.png`에 추가했다. Island 배치 전이다.

- CRF-01의 Island 왼쪽 제작 목록에 어두운 올리브색 종이와 유목 테두리의 9-slice 그림 `Drift30_CraftingBoard.png`를 적용했다. 제작 줄과 단추에 같은 그림을 쓰며, 재료가 부족해도 수량과 이름을 읽을 수 있도록 줄의 투명도를 조정했다. 1920×1080·1279×719 화면, 두 도구 제작 후 버튼 비활성화, 콘솔 오류 0건을 확인했다.

- Island 장착용 곡괭이 스프라이트를 돌 머리의 좌우 폭을 늘린 줄 없는 v4 이미지로 교체했다.

- 채집 뒤 남는 마른 풀 밑동을 `Unity/Assets/Art/Sprites/Drift30_DryFiberGrassCut.png`에 추가했다. Island 적용 전이다.

- 붉은 리본 캐릭터의 맨손 채집 아트 시험본을 좌·우·정면·후면으로 각각 제작했다. `docs/images/Drift30_RibbonCastaway_{Left,Right,Front,Back}Gather*.png`에 방향별 핵심 자세 4개와 중간 자세 4개의 투명 4×2 시트(칸당 480×640) 및 준비 자세로 복귀하는 0.85초 APNG를 저장했다. Unity 적용 전이다.

- 섬유 아이템의 황토빛과 갈라진 잎끝을 반영하고 중앙 줄기를 위로 길게 뻗은 채집 전 풀숲 스프라이트를 `Unity/Assets/Art/Sprites/Drift30_DryFiberGrass.png`에 추가했다. Island 적용 전이다.

- 섬유 채집용 거친 풀숲 스프라이트를 `Unity/Assets/Art/Sprites/Drift30_FiberGrass.png`에 추가했다. Island 채집 노드 적용 전이다.

- 낮고 넓은 풀 포기 변형을 `Unity/Assets/Art/Sprites/Drift30_GrassTuftCompact.png`에 추가했다. Island 배치 전이다.

- 기존 측면 돌도끼를 기준으로 붉은 리본 캐릭터의 정면·후면 내려치기 아트 시험본을 추가했다. `docs/images/Drift30_RibbonCastaway_FrontSwing*.png`와 `docs/images/Drift30_RibbonCastaway_BackSwing*.png`에 방향별 핵심 자세 4개와 중간 자세 4개의 투명 시트 및 대기 복귀를 포함한 0.85초 APNG를 저장했다. Unity 적용 전이다.

- 정면 줍기와 같은 순서와 재생 시간으로 오른쪽 측면·후면 줍기 아트 시험본을 추가했다. 방향별 핵심 자세 4개와 중간 자세 4개이며, `docs/images/Drift30_RibbonCastaway_SidePickup*.png`와 `docs/images/Drift30_RibbonCastaway_BackPickup*.png`에 0.85초 APNG와 투명 4×2 시트를 저장했다. Unity 적용 전이다.

- 채집용 통나무와 채광 드롭 돌 조각을 `Unity/Assets/Art/Sprites/`의 Drift30_Log.png와 Drift30_StoneChunk.png에 개별 투명 Sprite로 추가했다.

- 해안 나무와 짝을 이루는 그루터기 스프라이트를 `Unity/Assets/Art/Sprites/Drift30_CoastalStump.png`에 추가했다. Island 벌목 연결 전이다.

- 붉은 리본 캐릭터의 정면 줍기 아트 시험본을 만들었다. 핵심 자세 4개와 중간 자세 4개를 정렬해 `docs/images/Drift30_RibbonCastaway_FrontPickupSheet.png`(4×2, 칸당 400×640)와 `docs/images/Drift30_RibbonCastaway_FrontPickup.png`(0.85초, 1회 재생)로 저장했다. Unity 적용 전이다.

- 돌무더기 곡괭이 타격 반응을 `Unity/Assets/Art/Sprites/StonePileHit.prefab`에 추가했다. `Hit` 트리거로 약 0.22초간 좌우로 떨리고 높이가 복귀한다. Island 채집 이벤트 연결 전이다.

- 해안 나무의 도끼 타격 반응을 `Unity/Assets/Art/Sprites/CoastalTreeHit.prefab`에 추가했다. `Hit` 트리거로 약 0.32초 동안 뿌리 기준점을 중심으로 흔들린다. Unity 키프레임 샘플링과 1920×1080·1279×719 격리 렌더를 확인했다. Island 채집 이벤트 연결 전이다.

- ART-03의 8프레임 측면 휘두르기를 Island의 ACT-01 스페이스 바 동작에 연결했다. 돌도끼와 곡괭이는 같은 몸 동작을 사용하고 손에 표시하는 도구만 바뀐다. 정면·후면은 기존 회전 모션을 사용한다.

- 조약돌·나뭇가지·마른 풀 아이템 3종을 `Unity/Assets/Art/Sprites/`에 개별 투명 PNG와 단일 Sprite 설정으로 추가했다. 마른 풀은 Drift30_CutGrass.png이며, 서 있는 풀 포기 시안은 별도 파일로 보관한다. Island 적용 전이다.

- ART-03 돌도끼질의 오른쪽 측면 핵심 자세 4개를 docs/images/Drift30_AxeSwing_KeyPoses.png에 저장했다. 준비, 들어 올림, 타격, 팔로스루 순서다. 중간 자세 4개를 추가하고 오른쪽 측면 8프레임 반복 미리보기 docs/images/Drift30_AxeSwing_SidePreview.png를 만들었다.

- Island의 붉은 리본 플레이어에 돌도끼·곡괭이 휴대 대기와 걷기를 연결했다. Play 모드에서 Ribbon Visual의 Player Tool Carry → Equipped Tool로 선택한다. 양쪽 도구의 방향별 프레임, 장착 전환, 1920×1080·1279×719 렌더와 콘솔 오류 0건을 확인했다. 플레이 피드백으로 손잡이 피벗을 기준으로 두 도구의 장착 크기를 약 42% 키웠다.

- Island에 붉은 리본 플레이어를 복구했다. 기존 Player/Move 입력과 해안 충돌을 사용하며, 앞·뒤·옆의 걷기와 대기 6종을 전환한다. 왼쪽은 옆 스프라이트를 반전하고 정지하면 마지막 방향을 유지한다. 측면 걷기는 실제 이동 속도에 비례하며, 기본 속도에서 1.33배로 재생한다.

- 독립 돌무더기 스프라이트를 `Unity/Assets/Art/Sprites/Drift30_StonePile.png`에 추가했다. Unity 단일 Sprite 설정을 준비했으며 Island 적용 전이다.

- 수관이 양쪽으로 퍼지고 줄기가 완만하게 굽은 독립 해안 나무 스프라이트를 `Unity/Assets/Art/Sprites/Drift30_CoastalTree.png`에 추가했다. 1024×1536 투명 PNG이며 Island 적용 전이다.

- 붉은 리본의 후면 걷기·후면 대기·오른쪽 ¾ 대기를 `Unity/Assets/Art/Sprites/Player/RibbonBackSidePreview/` 시험 씬에 추가했다. 각각 8프레임이며 걷기는 0.8초, 대기는 2.4초 반복이다. Unity Play 모드에서 프레임 순서와 반복, 1920×1080·1279×719 렌더, 콘솔 오류 0건을 확인했다.

- 붉은 리본 정면 걷기와 대기 스프라이트를 `Unity/Assets/Art/Sprites/Player/RibbonFrontPreview/`에 추가했다. 독립 시험 씬에서 왼쪽은 대기(눈 깜빡임 포함 2.4초), 오른쪽은 걷기(0.8초)다. Unity Play 모드에서 두 클립의 8개 프레임 순서와 루프, 두 해상도 렌더, 콘솔 오류 0건을 확인했다.

- 붉은 리본 캐릭터의 새 8프레임 걷기 시트를 `Unity/Assets/Art/Sprites/Player/RibbonWalkPreview/`에 독립 시험 씬으로 추가했다. 10 FPS, 0.8초 반복이며 Unity Play 모드에서 프레임 순서와 루프 복귀, 1920×1080·1279×719 렌더, 콘솔 오류 0건을 확인했다.

- 정면 표류 정비공 시험 프리팹을 `Unity/Assets/Art/Sprites/Player/SalvageMechanicFront/`에 추가했다. 대기 2.4초, 걷기 0.8초이며 정면 아래 방향의 실제 이동 0.48유닛마다 양발이 한 주기를 돈다. 1920×1080·1279×719 조립 렌더와 대기→걷기→대기 전환을 확인했다. 반복 미리보기는 `docs/images/Drift30_SalvageMechanicFront.png`(왼쪽 대기, 오른쪽 걷기). Island에는 적용 전이다.

- 첨부한 붉은 리본 캐릭터로 `RibbonCastawayRig` 프리팹을 추가했다. 기존 17개 관절을 복제하고 골반에 시트의 전신 스프라이트를 연결했다. 팔·다리 자세는 프레임에 포함된다. `Locomotion` 0 = 대기 8장(1초), 1 = 걷기 9장(0.8초). Unity에서 전체 프레임, 상태 전환, 1920×1080과 1279×719 렌더, 콘솔 오류 0건을 확인했다. Island 적용 전 독립 프리팹이다.

- `Unity/Assets/Art/Sprites/Player/CastawayMotionRig/`에 17개 Transform으로 구성한 오른쪽 측면 리그 시험본을 추가했다. 캐릭터 에셋 정리 이후 870e977에서 관절과 독립 클립을 복원했으며 `Locomotion` 0은 대기(1초), 1은 걷기(0.8초)다. 스프라이트를 붙이기 전인 작업용 프리팹이며 Island의 Player에는 연결하지 않았다.

- 등대지기 콘셉트로 정면·오른쪽 측면·후면 대기 및 걷기 루프를 제작했다. `docs/images/Drift30_LighthouseKeeper_*.png`에 반복 미리보기(APNG)와 투명 스프라이트 시트(`*Sheet.png`)를 저장했다. 대기는 1.8초, 걷기는 0.8초이며 Unity 플레이어 적용 전 아트 시험본이다.

- 사용자 확정 표류 정비공 외형 기준은 `docs/images/Drift30_Mechanic_DesignReference.png`다. 각진 큰 머리, 굵고 불규칙한 먹선, 단순한 황토색 구명조끼와 허리 스패너를 따른다. Island에서 재생하는 걷기 시험본은 v2다.

- 표류 정비공의 걷기 8프레임을 교체했다. 두 손과 두 부츠의 실루엣을 벌리고 소매·부츠 명암을 달리했다. 수정 시트와 반복 미리보기는 `docs/images/Drift30_Mechanic_WalkSheet_v2.png`, `docs/images/Drift30_Mechanic_WalkPreview_v2.png`다. Island에서 1920×1080과 1279×719 렌더링을 확인했다.

- 새 표류 정비공의 오른쪽 측면 걷기 시험본을 만들었다. 투명 8프레임 시트는 `docs/images/Drift30_Mechanic_WalkSheet.png`, 10 FPS 반복 미리보기는 `docs/images/Drift30_Mechanic_WalkPreview.png`다. 두 반주기의 팔·다리 자세가 비슷해 좌우 교대가 약하다. Island의 Player에 Mechanic 프리팹을 시험 연결했다. 10 FPS 걷기, 왼쪽 반전, 위아래 이동 시 마지막 좌우 방향 유지, 정지 시 걷기 두 번째 프레임을 사용한다. Unity에서 8개 프레임과 0.8초 반복, 1920×1080·1279×719 렌더링을 확인했다.

- 붉은 리본과 겹치마의 여자 캐릭터를 `Unity/Assets/Art/Sprites/Player/RibbonCastawayFront/`에 정면 심볼 시험 에셋으로 추가했다. 기존 선원 시험과 같은 6개 슬롯과 `Locomotion` 0·1·2로 대기·걷기·달리기를 재생한다. 격리된 Unity에서 세 클립의 심볼 교체를 확인했다. 움직이는 미리보기는 `docs/images/Drift30_RibbonCastaway_Front.png`.
  - 플레이 피드백으로 정면 보행의 8자 발끝과 바깥으로 뻗는 팔을 보정했다. 발끝이 카메라를 향하는 정면 다리 4종과 몸 가까이 움직이는 팔 4종으로 교체하고 좌우 발 간격을 좁혔다. `Island`가 참조하는 프리팹과 클립을 같은 파일에서 갱신했다.
  - 후속 피드백으로 머리를 키우고 몸통과 팔다리를 줄였으며, 굵은 먹선과 단순한 색면으로 정면 그림 12개를 다시 그렸다. 걷기·달리기에 착지 시 몸통 압축, 반동, 머리의 지연과 기울기를 추가했다. 지지발 높이는 유지하고, 들린 무릎과 팔은 자세별 그림으로 교체한다. 격리된 Unity에서 세 클립과 1920×1080·1279×719 조립 미리보기를 검증했다.
- 정면 심볼 애니메이션 시험 에셋을 `Unity/Assets/Art/Sprites/Player/DeckhandSymbolsFront/`에 추가했다. 머리·몸통과 양팔·양다리 슬롯의 스프라이트를 키프레임마다 교체한다. 12개 심볼과 대기(눈 깜빡임)·걷기·달리기 루프가 들어 있고 기존과 같은 `Locomotion` 값 0·1·2를 쓴다. 격리된 에디터에서 세 클립의 심볼 교체를 확인했다. 미리보기는 `docs/images/Drift30_Deckhand_FrontSymbols.png`. 플레이어 적용 여부는 정면 시험 피드백 후 결정한다.
- 표류 선원 1번의 짧은 비율과 분리 파츠를 `Unity/Assets/Art/Sprites/Player/DeckhandPuppet/`에 Unity 프리팹으로 준비했다. 정면 `Front`·오른쪽 측면 `Side`·후면 `Back`마다 14개 파츠, 대기·걷기·달리기 루프와 Controller가 있다. 세 방향 모두 같은 관절 경로를 쓰며, `Locomotion` 값 0·1·2로 동작을 선택한다. 왼쪽은 측면 프리팹 전체를 X축 반전한다. 루트 원점은 골반에 있고 256 PPU로 제작했다.
- 격리된 Unity 6.6 에디터에서 9개 클립과 관절 경로를 확인했다. 조립 미리보기는 `docs/images/Drift30_Deckhand_PuppetPreview.png`(왼쪽부터 정면·측면·후면, 위부터 대기·걷기·달리기). 실제 Player 교체와 입력 연결은 게임 적용 작업에서 진행한다.
- 2026-11-19 아트 기준 확정: `docs/images/Drift30_2p5D_DarkTerrainAtlas.png`를 신규 에셋의 공통 색감·질감 레퍼런스로 지정했다. `AGENTS.md`에 규칙을 기록했고, `Unity/Assets/Art/Tiles/DarkTerrain/`에 바닥 재질 6종을 개별 Sprite로 추가했다.

- 표류 선원 1번의 모자·망토 없는 버전을 `Unity/Assets/Art/Sprites/Player/Deckhand/`에 준비했다. `PlayerWalkVisual`의 방향별 배열에 순서대로 연결할 수 있는 정면·후면·오른쪽 각 4장(0번 대기), 256 PPU와 기존 기준점으로 맞춘 투명 스프라이트다. 비교용 원본은 `docs/images/Drift30_Deckhand_WalkSheet.png`.
- 2026-11-19 결정: 앞으로 ChatGPT로 제작하는 시각 게임 에셋은 `docs/images/Drift30_Castaway_Concepts.png`를 기본 아트 레퍼런스로 사용한다. 제작 규칙은 `AGENTS.md`의 "ChatGPT 게임 에셋 아트 기준"에 기록했다.
- 문서 준비 완료: `CLAUDE.md`, `docs/GAME_SPEC.md`, `docs/AI_STRATEGY.md`, `docs/ASSET_RESEARCH.md`, `.gitignore`
- 2026-11-02 완료: `git init -b main`(커밋 전), Python 3.12.10·uv 0.12.19 확인, Spec Kit CLI 1.2.6 설치 후 `specify init --here --integration claude --script ps` 실행 (`.claude/skills/speckit-*`, `.specify/` 생성)
  - Spec Kit 최신 버전은 `--ai` 대신 `--integration`을 쓰고, 명령 이름이 `/speckit.constitution`이 아니라 `/speckit-constitution`(하이픈)이다.
  - `specify` 실행 파일은 `C:\Users\test\.local\bin`에 있고 아직 PATH에 없다 (`uv tool update-shell`로 추가 가능).
- 2026-11-02 완료: Unity 6000.6.7f1, Universal 2D 템플릿으로 `Unity/` 프로젝트 생성 (URP 17.6.0, 템플릿 기본으로 `com.unity.inputsystem` 1.20.1 포함)
- 2026-11-02 완료: MCP for Unity 패키지(`#main`, 서버 `mcpforunityserver==10.3.0`) 설치, Claude Code `/mcp`에서 `UnityMCP` ✔ Connected
  - **포트는 8765를 쓴다.** 8080은 다른 프로젝트(FirstPetabyte Spring Boot)가 쓰고 있어서 충돌했다.
  - Configure 버튼으로 주소가 갱신되지 않아 `claude mcp add --transport http -s local UnityMCP http://127.0.0.1:8765/mcp`로 직접 등록했다.
- 2026-11-02 완료: 첫 커밋(`4c76b00`), MCP 최종 확인(`SampleScene`에 빈 오브젝트 `MCP_ConnectionTest` 생성 성공, 콘솔 에러 0건 — 씬은 저장하지 않음), 헌법 v1.0.0 생성(`.specify/memory/constitution.md`)
- 2026-11-02 완료: 아트 팩 Kenney Tiny 4종 결정·임포트, `CREDITS.md` 생성
  - 콘솔에 Burst JIT DLL이 Windows Smart App Control에 막혔다는 경고가 뜬다. 에러는 아니고 다시 컴파일하면 사라진다. 보안 설정은 건드리지 않는다.
- 2026-11-02 완료: 섬 맵 (`Assets/Scenes/Island.unity`) — AI가 생성하고 사용자가 2차안으로 확정
  - 지도 64×48칸(밖으로 바다 6칸 더), 땅 약 1,070칸. 1칸 = 1유닛
  - `Grid` 아래 Tilemap 3장: `Sea`(바다·물가, 001에서 충돌체 붙일 곳), `Ground`(풀), `Beach`(남쪽 모래사장, 봉화 설치 판정용)
  - 샘물 연못 3×3칸: 동쪽 내륙 셀 (44~46, 27~29). `Sea` Tilemap에 포함되어 있다
  - 사용 타일은 `Assets/Art/Tiles/`의 Tile 에셋 29종. `Main Camera`(직교 크기 25, 섬 전체가 보이는 위치)와 `Global Light 2D` 포함
  - (해결) `SampleScene`의 저장 안 된 MCP 테스트 오브젝트는 2026-11-02 폐기하고 씬을 닫았다
  - 맵 크기·모래사장·샘물 위치는 아직 `GAME_SPEC.md`에 없다 → 001 스펙 작성 때 AI가 추가할 문장을 제안하고 사용자가 기획서에 반영
- 2026-11-02 001 구현: 스크립트 `Assets/Scripts/{Data,Player,CameraSystem}/` 6개, 설정 에셋 `Assets/Data/PlayerMovementConfig.asset`·`CameraConfig.asset`, `Sea`에 충돌체, `Player`(시작 31.5, 15.5), `Main Camera`에 Pixel Perfect Camera(192×108 = 1080p에서 가로 12칸, 정수 배율)
  - 피드백 ② 1차(2026-11-02): 화면 24칸 → 12칸, 게임 화면의 검은 가로줄 수정(간격 없는 타일 시트 + 홀수 해상도 문제 → 기준 해상도로 그린 뒤 늘리고 세로 픽셀은 항상 짝수). 이제 창 크기와 상관없이 같은 범위가 보인다. Game 뷰 비율이 16:9가 아니면 양옆·위아래에 검은 여백이 생기는 건 정상
  - 피드백 ② 2차(2026-11-02): 카메라 지연 제거(플레이어에 붙음). 1차의 "늘리기" 방식이 화면을 10픽셀 단위로 끊어 움직여 프레임 저하처럼 보여 되돌림. 검은 줄은 여백 사본 시트(`*_tilemap_padded.png`)로 근본 해결 → **새 타일은 `_padded` 시트에서 고를 것** (ASSET_RESEARCH)
  - 콘솔의 "More than one global light" 오류는 `SampleScene`이 `Island`와 함께 열려 있어서였다. 사용자 동의로 `SampleScene`을 저장 없이 닫았다(테스트 오브젝트 `MCP_Test`, `MCP_ConnectionTest` 폐기, 2026-11-02). 이후 플레이 모드 콘솔 오류·경고 0건
  - MCP 팁: Unity 오브젝트에 `??`를 쓰면 안 된다(가짜 null). Unity 창에 포커스가 없으면 플레이 모드 시간이 멈춘다
- 2026-11-02 002 채집·자원 재생성 (2026-11-02 main 병합)
  - 세부 기획서 확정: 자원 25개(큰 나무 8·돌무더기 4·덤불 4·풀숲 4·열매 덤불 3·야자수 2). **큰 나무는 그루터기로 남고 다시 자라지 않음, 돌무더기는 한 번만(2개 고정)**, 덤불류·야자수 코코넛만 재생성. 감지 1.2칸, E 연타 0.3초
  - 이 결정에 맞춰 GAME_SPEC 2·5-2·5-3·5-7·7-1을 고쳤다(2026-11-02, 사용자 지시로 AI가 수정). 곡괭이가 제작 아이템 11번째로 들어감
  - 스크립트 12개 `Scripts/{Data,Gathering,Inventory,UI}/`, SO `Data/Items/`(8, 곡괭이 포함)·`Data/ResourceNodes/`(6)·`GatheringConfig`·`SurvivalConfig`(하루 길이 480·재생성 배율), 프리팹 `Prefabs/Resources/` 6종, 씬 `ResourceNodes` 아래 25개 + `HUD` 캔버스, Player에 `ResourceGatherer`·`TemporaryStash`
  - 그림: 시트 칸을 한 장씩 따로 PNG로 뽑아 `Art/Sprites/Resources/`에 둠(검은 줄 없음). 야자수·그루터기는 시트 팔레트로 직접 그림. 정렬 기준점은 밑동 0.5칸 위(플레이어 그림이 가운데 기준점이라 맞춤)
  - `Renderer2D` 정렬을 Custom Axis (0,1,0)로 바꿈(나무 뒤로 가면 가려짐)
  - 돌도끼·곡괭이(006) 전에는 `GatheringConfig`의 "Debug Has Stone Axe"·"Debug Has Pickaxe"로 시험. 인벤토리(003)에서 `TemporaryStash`와 왼쪽 위 글자를 교체
  - 피드백 ② 1차: 게임 창 위 경고는 Game 뷰 Free Aspect 홀수 해상도 때문(Pixel Perfect Camera 에디터 경고) → Game 뷰를 Full HD로 고정. 돌무더기는 곡괭이·3타격으로 변경. ⚠️ 006에서 곡괭이 제작법에 돌을 넣으면 돌을 영영 못 얻음
  - MCP 팁: 스크립트를 바꾼 뒤 Unity 창에 포커스가 없으면 다시 불러오기가 끝나지 않아 MCP 연결이 끊긴다 → Unity 창을 한 번 클릭. `execute_code`는 codedom(C# 6)만 된다(튜플·Roslyn 안 됨). 화면 오버레이 UI는 카메라 렌더 캡처에 안 찍힌다
- 2026-11-02 003 인벤토리·UI (2026-11-02 main 병합)
  - 세부 기획서 확정: 가방 12칸, 스택 자원 20·도구 1, 다 들어갈 때만 채집("가방이 가득 찼다"), **Tab으로 여닫는 가운데 4×3 창**(연 동안 시간·이동 계속), 도구는 가방에 있어야 사용
  - 스크립트: `InventoryConfig`, `Inventory`(전부 아니면 없음), `DebugStartingTools`(디버그 체크 도구를 시작 때 지급 — 006에서 지움), `InventoryWindowUI`, `InventorySlotUI`. `TemporaryStash`·`StashDebugText` 삭제
  - 입력 `Player/Inventory`(Tab, 게임패드 Select) 추가. 아이콘 8개 `Art/Sprites/Items/`(열매는 직접 그림). 창 모습 `docs/images/003_inventory_window.png`
  - MCP 팁: 플레이 모드에서 `EditorApplication.isPaused = true; EditorApplication.Step();` 뒤 `manage_camera screenshot`(카메라 지정 없이)을 하면 화면 오버레이 UI까지 찍힌다
- 2026-11-02 004 생존 수치·게임 오버 (2026-11-02 main 병합)
  - 세부 기획서 확정: GAME_SPEC 5-4 그대로. 체온은 008 전까지 "늘 낮"(100 유지), 디버그 배속 F1/F2/F3 = 1x/5x/20x를 008에서 앞당김, 바는 왼쪽 위(체력·배고픔·갈증·체온), 게임 오버 다시 하기는 버튼 + Enter
  - 스크립트: `SurvivalStats`(수치·밤 여부·지난 시간, Changed·Died), `GameOverController`(timeScale 0·조작 끄기·씬 다시 불러오기), `DebugTimeScale`, `StatBarUI`, `GameOverUI`, `TimeScaleIndicatorUI`. `SurvivalConfig`에 수치·배율 4개·경고·배속 목록 추가
  - 씬: `GameSystems` 오브젝트, `EventSystem`(버튼용), HUD에 바·배속 표시·게임 오버 화면. 입력 `Player/DebugSpeed1~3`(F1~F3), Enter는 기존 `UI/Submit`
  - **Build Settings를 바꿨다**: `Island`를 0번(켜짐)으로 추가, 템플릿 `SampleScene`은 지우지 않고 빌드에서만 끔. 다시 하기가 씬 번호로 다시 불러오기 때문
  - 아무것도 안 하면 671게임초(20배속 약 34초) 뒤 게임 오버. 화면 `docs/images/004_survival_bars.png`
  - 008 연결 지점: `SurvivalStats.IsNight`를 TimeManager가 바꾸면 밤 체온 감소가 켜진다
- 2026-11-02 005 먹기·마시기·샘물 (2026-11-02 main 병합)
  - 세부 기획서 확정: 가방 창에서 음식 칸 **클릭**으로 먹기(열매 배고픔 +12, 코코넛 배고픔 +10·갈증 +20), **가득이어도 먹고 마실 수 있음**(넘친 양 버림, 머리 위 글자는 회복량 그대로), 샘물은 동쪽 연못 1곳(한 모금 갈증 +25, 무한)
  - 구조: E 대상을 `Interactable`(추상)로 일반화 — `ResourceNode`와 새 `WaterSource`가 상속, `ResourceGatherer`가 대상 종류에 따라 채집/마시기. 연못은 가장자리까지 거리로 고르고, E 표시도 플레이어 쪽 가장자리에 띄움
  - 새 스크립트: `Interactable`, `WaterSource`, `ItemConsumer`, `ItemEffectText`. `ItemData` 회복량 3개, `SurvivalStats.Restore`, `Inventory.RemoveFromSlot`, `SurvivalConfig.springSipThirst`
  - 씬: `Spring`(연못 위 3×3 트리거, 중심 45.5, 28.5), 가방 창 아래 설명 글자, **HUD에 `GraphicRaycaster` 추가** — 004 게임 오버 버튼도 그동안 마우스로는 안 눌렸을 것(Enter는 됨)
  - 화면 `docs/images/005_eat_drink.png`
- 2026-11-02 006 제작 시스템 (2026-11-02 main 병합)
  - 세부 기획서 확정: 제작법 11종(GAME_SPEC 5-3, 곡괭이 = 나뭇가지 3 + 섬유 2), Tab으로 가방 오른쪽에 제작 목록, 즉시 제작, 물병은 샘에서 E로 채움(덜 찬 물병 우선, 모두 가득이면 한 모금)·클릭으로 갈증 +30·빈 물병 유지, 붕대 체력 +25
  - 스크립트: `RecipeData`, `Crafter`(CanCraft·TryCraft, `IsNearCampfire`는 007이 켬), `RecipeRowUI`, `CraftingWindowUI`. `Inventory`는 사본에서 빼기·넣기를 시험하는 `TryExchange`(전부 아니면 없음)와 칸별 `Charges`(물병) 추가. `ItemData`에 종류(5-7)·물 담기 필드
  - **`DebugStartingTools`와 `GatheringConfig`의 디버그 도구 필드를 지웠다** — 이제 도구는 제작으로만 얻는다
  - 에셋: 아이템 17개(새 9개, 아이콘은 물병·빗물받이는 Farm 시트, 나머지 7개는 직접 그림), 제작법 `Data/Recipes/` 11개. 씬: `HUD/BagAndCrafting`(가방 + 제작 창), Player에 `Crafter`
  - 백로그 006 줄을 "제작법 SO 11종"으로 고쳤다. 화면 `docs/images/006_crafting.png`
- 2026-11-08 007 설치물 (2026-11-08 main 병합)
  - 세부 기획서 확정: 가방에서 설치물 클릭 → 마우스 칸 미리보기(초록/빨강) → 왼쪽 클릭 놓기·오른쪽 클릭/Esc 취소, 플레이어 2칸 안 땅만. 다시 줍기 없음. 모닥불 480초·나뭇가지 +120초(최대 480)·꺼지면 남고 다시 붙음·3칸 안 체온 +2·빛·구운 열매. 거처 2×2 천막(걸어 들어감, 안이면 밤 체온 감소 없음). 빗물받이 240초마다 1회분(최대 2), E는 샘물 규칙
  - 스크립트: `PlaceablesConfig`, `PlacementController`, `PlacementPreview`, `Campfire`, `CampfireVisual`(Point Light 2D), `RainCollector`, `Shelter`, `EnvironmentSensor`. `SurvivalStats` 체온 규칙(모닥불 → 밤·거처 → 낮), `SurvivalConfig`에 모닥불 체온·**"늘 밤" 디버그(`Debug Always Night`)**
  - 에셋: 그림 `Art/Sprites/Placeables/`(모닥불 3장·빗물받이·32×32 천막), 프리팹 `Prefabs/Placeables/` 3개. 씬: `Placeables` 부모, `PlacementPreview`, Player에 PlacementController·EnvironmentSensor
  - **MCP 팁: 세션 시작 때 Unity MCP 서버가 꺼져 있으면 이 세션의 연결이 실패한 채 남는다.** 서버를 켠 뒤 `/mcp`에서 Reconnect 하거나, 임시로 `http://127.0.0.1:8765/mcp`에 JSON-RPC(initialize → tools/call)를 직접 보내 작업할 수 있다
  - 화면 `docs/images/007_placeables.png`(전역 조명을 낮춰 모닥불 빛 확인)
- 2026-11-08 008 낮/밤·체온·쉬기 (2026-11-08 main 병합)
  - 세부 기획서 확정(피드백 ①로 **잠을 없앰**): 하루 480초 새벽 0~40·낮 40~280·해질녘 280~340·밤 340~480, 밝기 0.3→1.0 / 1.0 / 1.0→0.15 / 0.15. 1일째 새벽 시작. 야외 체온 해질녘 -0.4·밤 -0.8. 텐트 안 E로 쉬기(체력 +0.5/초, 배고픔 2배, 움직이면 끝). 횃불 클릭 240초·반경 4칸. 오른쪽 위 "N일째 · 시간대" + 남은 막대, 가운데 "N일째"·"해가 진다" 2초
  - **GAME_SPEC 7곳을 사용자 지시("확정, GAME_SPEC도")로 AI가 고쳤다**: 5-1 전체 플레이, 5-3 거처, 5-4 체온·체력·아래 문장, 5-5 아래 문장·해질녘
  - 스크립트: 새 `DayNight/TimeManager`(DayStarted·PhaseChanged·NightStarted event, `Advance`로 건너뛰기), `DayNightLighting`, `TorchHolder`, `Survival/ShelterRest`, UI `DayClockUI`·`DayBannerUI`·`TorchTimerUI`·`RestOverlayUI`. `SurvivalStats`는 `IsNight`·`ElapsedSeconds` 대신 시간대를 구독, `Shelter`는 `Interactable`이 됨, `GameOverController`는 `TimeManager.Day`
  - **밝기는 감마 값으로 보고 Linear로 바꿔 넣는다** — 프로젝트가 Linear 색 공간이라 세기 0.15를 그대로 넣으면 약 42% 밝기로 보여 밤이 어둡지 않았다
  - 측정(`execute_code`): 시간대 경계·날짜·이벤트 순서, 체온 해질녘 -4/10초·밤 -8/10초·낮 +5/10초, 쉬기 100초 체력 40→90·배고픔 80→55, 갈증 0이면 체력 감소, 거처 밖으로 나가면 쉬기 끝, 횃불 240초·두 번째 "이미 들고 있다"·다 타면 꺼짐, 게임 오버 "5일째"가 화면 날짜와 같음. 콘솔 0건
  - 화면 `docs/images/008_night_torch.png`(밤, 횃불·모닥불). 카메라는 1칸 = Full HD 160px이라 횃불 4칸이 화면 대부분을 밝힌다
- 2026-11-08 ART-01 아트 리디자인 시안 (브랜치 `art-01-redesign`, 게임에는 아직 적용 안 함)
  - 기획서 `docs/design/ART-01-art-redesign.md`(초안, 피드백 9차까지 기록). **교체는 009까지 기능을 끝낸 뒤 한 번에** (사용자 결정)
  - 그림체 확정: Kenney 16px·32px 픽셀을 버리고 **SVG 손그림**(굵기 변하는 잉크선, 자동 초승달 그늘·빛, 어두운 녹색 바탕 + 자홍 발광 강조). 픽셀 도형 쌓기 1~2차, 평범한 SVG 3차는 탈락
  - 자원 새 모습 확정: 나뭇가지=유목 더미, 섬유=억새 무리, 열매=열매 덩굴, 통나무=뒤틀린 고목, 돌=이끼 바위, 코코넛=굽은 야자수. GAME_SPEC 5-2 "채집 대상" 이름 반영은 사용자 동의함, 문장은 기획서 Q3(사용자가 고침)
  - 생성기 `tools/artgen/`: `gen_svg.py`(캐릭터·자원·설치물), `gen_tiles.py`(바다·모래·풀 듀얼 그리드 16종 + 변형), `gen_icons.py`(아이콘 17, Unity 이름과 같음), `gen_ui.py`(9-slice UI, 테두리 `ui/borders.txt`), 미리보기 `render_svg.py`·`preview_tiles.py`. 실행은 `uv run --no-project --with resvg-py --with pillow --with numpy python tools/artgen/<파일>`
  - 결과 `docs/images/art/v4/` (미리보기 `preview_camp_day/night.png`, `preview_ground.png`, `preview_ui_hud.png` 등)
  - 2026-11-08 추가: 샘물 연못, 플레이어 4방향 걷기(4프레임), 바다 물결(4프레임), 게임 오버 화면 — `gen_anim.py`. **교체 목록의 그림은 모두 준비됨**. 008에서 거처가 2×2 천막(걸어 들어감)이 됐으므로 교체 때 거처 그림 크기·입구를 맞출 것
- 2026-11-09 009 구조 봉화·엔딩·저장 (2026-11-09 main 병합)
  - 세부 기획서 확정(Q1~Q5 모두 추천안): 봉화 2×2·해변 모래 칸만·계속 타오름·빛 5칸. 30일째 밤 끝 → 봉화 있으면 배 연출 5초 뒤 "구조되었다·생존 30일·제작 N회", 없으면 "배가 섬을 지나쳐 갔다". 2일째부터 새벽마다 `save.json` 자동 저장(전부: 날짜·위치·수치·가방·자원·설치물·횃불·제작 횟수), 결말 나면 저장 삭제. 섬 위 시작 화면 [새로 시작][이어하기]. 게임 오버 [마지막 새벽부터][처음부터], 저장 유지. F4 = 다음 시간대로
  - **GAME_SPEC 5-6 게임 오버 문장을 사용자 지시("확정, GAME_SPEC도")로 AI가 고쳤다**
  - **브랜치: 이 폴더가 아트 세션의 `art-01-redesign`이었는데, 사용자 허락으로 main에서 `009-ending-save`를 만들어 바꿨다.** 아트 작업은 그 브랜치에 그대로 있다
  - 스크립트: 새 `Save/`(SaveData·SaveFile·GameSaver·StartRequest), `Ending/`(EndingController·RescueCutscene), `Placeable`, `RescueBeacon`, `DebugPhaseSkip`, `SaveConfig`, UI `TitleScreen`·`EndingUI`·`SaveIndicatorUI`. `TimeManager`에 마지막 날·`FinalNightEnded`·`SkipToNextPhase`·`LoadElapsed`, 각 컴포넌트에 상태 넣기 메서드. `GameOverController`는 `ContinueFromSave`/`RestartNew`/`ReturnToTitle`
  - 에셋: 그림 `RescueBeacon_A/B`(32×32)·`RescueShip`(48×32, 밤에도 보이게 Unlit 재질), 프리팹 `RescueBeacon`, 설치물 프리팹 4개에 `Placeable`, `Data/SaveConfig.asset`, 입력 `Player/DebugSkipPhase`(F4)
  - **해변 = `Beach` 타일맵(풀 위에 덧그린 남쪽 모래사장 88칸)이다.** 처음에 "풀이 없는 모래"로 잘못 판정해 해변이 0칸이었다
  - 측정: 해변 2×2만 봉화 가능, 2일째 새벽 저장 → 상태를 바꾼 뒤 불러오기 왕복 일치(날짜·위치·수치·가방·횃불·제작·자원 25개·설치물 3개), 30일째 끝 구조·표류, [처음으로]→시작 화면, 게임 오버 두 버튼. 콘솔 0건. 테스트 저장 파일은 지웠다
  - F4 건너뛰기는 시계만 옮긴다(모닥불 연료·자원 재생성·생존 수치는 그동안 흐르지 않음)
  - MCP 팁: Unity 창이 뒤에 있으면 플레이 프레임이 돌지 않는다. `Application.runInBackground = true`를 실행하면 돈다. 에디터 일시정지 중에 시작한 코루틴은 멈춘 채 남을 수 있다
  - 화면 `docs/images/009_title.png`, `docs/images/009_rescue.png`
- 2026-11-10 ART-01 아트 교체 적용 (2026-11-10 플레이 테스트 통과, main 병합)
  - 사용자 지시: "아트 브랜치를 main에 합치면서, 브랜치에 있던 그림으로 아트를 바꿔 줘". 010~012는 뒤로 미룸. 세부 기획서는 2026-11-08 상태로 되돌려 둠(초안)
  - 그림: `docs/images/art/v4` → `Art/Sprites/{Resources,Placeables,Items,Player}`, `Art/Tiles/Island/Sprites`, `Art/UI`. 기존 PNG는 덮어써서 GUID(프리팹·SO 참조) 유지. **1칸 = 256px, PPU 256, Bilinear·밉맵**, 기준점은 기존 규칙(그림 밑동에서 0.5칸 위). UI는 PPU 200(2배 해상도) + `borders.txt` 9-slice
  - 유목 더미는 시안이 한 장이라 채집 후(`Bush_Empty`)는 같은 그림을 30% 투명도로 만들었다. 봉화는 점화 그림 한 장만 씀. 구조선·시작/결말 화면·저장 표시는 시안이 없어 그대로
  - 바닥: 데이터 타일맵 `Sea`·`Ground`·`Beach`는 그리기만 끄고 충돌체·해변 판정 그대로. 반 칸 어긋난 그림 타일맵 `SeaDisplay`(-30)·`SandDisplay`(-20)·`GrassDisplay`(-10)를 `Grid`의 `DualGridDisplay`가 굽는다(컴포넌트 메뉴 **Bake**, 지도를 고치면 다시 굽기). 타일 묶음 `Data/DualGridTileSet.asset`, 바다는 물결 4프레임 `AnimatedTile`(0.4초). 샘물 3×3 칸은 `drawAsGrass`로 풀을 깔고 연못 그림(`Spring/Visual`)을 올림
  - 카메라: Pixel Perfect Camera 제거, `PixelCameraSizer` → `CameraSizer`(GUID 유지)가 창 비율에 맞춰 가로 12칸 직교 크기를 정함
  - 플레이어 `PlayerWalkVisual`: 정면·뒷모습·옆모습(왼쪽은 뒤집기) × 4프레임, `PlayerMovementConfig.walkFrameInterval` 0.15초(튀기 값 삭제). 모닥불 3프레임 0.15초. 새 `RainCollectorVisual`(물 있으면 찬 그림)
  - UI: 창·칸·제작 줄·단추(SpriteSwap 3상태)·바 틀/채움·수치 아이콘(이름 글자 대신)·하루 시계 막대·게임 오버 제목 띠
  - 확인: 1920×1080·1279×719 렌더에서 타일 줄 없음, 플레이 모드 시작 화면·가방/제작·밤 야영지·게임 오버 캡처(`Unity/Temp/McpShots/`), 콘솔 0건
  - MCP 팁: 세션의 UnityMCP 연결이 실패해도 서버가 켜져 있으면 스크래치 스크립트로 `http://127.0.0.1:8765/mcp`에 JSON-RPC를 보내 작업할 수 있다(이번 세션 방식)
- 2026-11-18 콘텐츠 기획·CNT-01 맵 생성 되감기 (사용자 지시)
  - main은 ART-01 병합 직후 상태로 되돌림(`CONTENT-plan.md` 초안 커밋을 revert). CNT-01 브랜치의 기획서·GAME_SPEC 수정·spec·섬 자동 생성 구현·바이옴 그림은 main에 들어간 적 없음
  - 1차 시도 전체는 태그 `archive/cnt-01-v1`(`a0e6e07`)에 보관(로컬만, 원격 브랜치는 삭제). 필요하면 `git show archive/cnt-01-v1:경로`로 꺼내 쓴다
  - 원칙: 넓히기 전에 기본을 먼저 탄탄히 한다
- 2026-11-19 목표를 '끝없이 오래 버티기'로 바꿈 (사용자 결정, GAME_SPEC은 사용자 지시로 AI가 반영)
  - 30일 결말(구조·표류)과 구조 봉화를 뺌, 기록(최고 날수 등)은 두지 않음, 게임 오버 화면의 '버틴 일수'도 뺌, 제목 「표류」
  - 다시 생기지 않는 큰 나무·돌무더기 문제는 맵 생성 단계에서 다시 정함
  - 코드 반영은 SYS-01(아래)
- 2026-11-19 SYS-01 끝없는 생존 전환 (2026-11-19 플레이 테스트 통과, main 병합)
  - 세부 기획서 `docs/design/SYS-01-endless-survival.md` 확정(Q1 봉화·결말 파일 삭제, Q2 `survivalDays` 삭제, Q3 게임 오버는 제목·버튼만). 구현 중 시작 화면 부제도 없앰
  - `TimeManager`는 날짜 한도 없음(`FinalNightEnded`·`IsFinished` 제거). 삭제: `EndingController`·`RescueCutscene`·`EndingUI`·`RescueBeacon` 스크립트, 봉화 아이템·제작법·프리팹·그림 4장, 씬의 `HUD/Ending`·`RescueShip`·게임 오버 날수 글자·시작 부제. `GameSaver.DeleteSave`·`GameOverController.ReturnToTitle`도 쓰는 곳이 없어 지움. `Crafter.recipes` 10개
  - `ItemData.requiresBeach`·`Beach` 타일맵은 남겨 둠(쓰는 아이템 없음). 제작 횟수는 저장 형식 때문에 남겨 둠
  - 측정: 32일째까지 흘려 결말 없음·새벽 저장 31회, 게임 오버 창(제목·버튼 2개) → [마지막 새벽부터]로 32일째 새벽 복귀, 봉화가 든 예전 저장은 봉화만 빠지고 불러옴, 콘솔 0건. 캡처 `Unity/Temp/McpShots/sys01_title.png`·`sys01_gameover.png`. 측정용 저장 파일은 지웠다(⚠️ 에디터 저장 파일을 덮어썼으므로 이전 플레이 저장은 남아 있지 않음)
- MCP for Unity Git URL: `https://github.com/CoplayDev/unity-mcp.git?path=/MCPForUnity#main` (버전 고정 시 `#v태그`). 설정은 Window → MCP for Unity → Configure All Detected Clients

- 2026-11-19 SYS-02 맵과 이동만 남기기 (2026-11-19 플레이 테스트 통과, main 병합)
  - 사용자 결정: 기능을 다 걷어내고 맵과 이동만 남긴 뒤 하나씩 다시 쌓는다. 지우기 전 main(`f30b026`)은 로컬 태그 `archive/full-v1`
  - 남은 것: 스크립트 8개(`PlayerMover`·`PlayerWalkVisual`·`CameraFollow`·`CameraSizer`·`DualGridDisplay`, 설정 `PlayerMovementConfig`·`CameraConfig`·`DualGridTileSet`), 씬 최상위 `Main Camera`·`Global Light 2D`(1.0 고정)·`Grid`·`Player`, 그림은 섬 타일·플레이어만, 입력은 `Player/Move`만
  - 지운 것: 나머지 스크립트 전부, `Prefabs`, 아이템·제작법·자원 데이터와 설정 5개, 자원·설치물·아이템·UI·연못 그림, 씬의 기능 오브젝트 7개. 샘물 연못 3×3칸은 풀로 덮음(`drawAsGrass` 비움, Bake)
  - ⚠️ 타일을 바꾼 뒤 `Sea`의 CompositeCollider2D에 옛 연못 충돌이 남았다. `TilemapCollider2D`를 껐다 켜고 `GenerateGeometry()`로 다시 만들어 해결 → 타일맵 충돌 칸을 바꾸면 경로 수를 확인할 것
  - 측정: 바다 쪽으로 걸으면 해안에서 멈춤, 옛 연못 자리를 지나감, E·Tab·F4 무반응, 콘솔 0건. 캡처 `Unity/Temp/McpShots/sys02_1920x1080.png`·`sys02_1279x719.png`·`sys02_shore.png`(타일 줄 없음)
  - 작업 폴더에 내가 만들지 않은 새 그림이 있다(`Art/Sprites/Player/Castaway_Idle_ThreeQuarter.png`, `docs/images/Drift30_*`). 건드리지 않고 커밋에서 뺐다

- 2026-11-19 SYS-03 2.5D 맵 전환 (2026-11-19 플레이 테스트 통과, main 병합)
  - 사용자 결정: 3D 땅 위에 2D 그림을 올리는 2.5D. 평평한 땅 + 텍스처, 카메라 각도 고정, 테스트 섬 땅 50칸, 바닥 풀·흙·마른 풀, 캐릭터 `DeckhandPuppet`, 해안선은 칸 모양, 발밑 흐린 그림자. GAME_SPEC 1·3장과 CLAUDE.md를 2.5D로 고침(사용자 지시)
  - 렌더러: `Settings/UniversalRP_Renderer.asset`(3D Universal Renderer)이 기본. `Renderer2D` 삭제. 땅·그림은 모두 Unlit, 조명 오브젝트 없음
  - 섬: `Data/TestIslandMap.asset`(`IslandMap`, 글자 격자 `~ g d y`) → `Island`의 `IslandGround`(ExecuteAlways)가 켜질 때 땅 메시·가중치 텍스처·바다 면·해안 BoxCollider 38개를 만든다(씬에 저장 안 함, 우클릭 **Rebuild**). 셰이더 `Shaders/IslandGround.shader`(월드 4칸 반복, 칸당 1픽셀 쌍선형 섞기)
  - 선원: `Player`(Rigidbody·Capsule, Y·회전 고정) + `PlayerMover`(X·Z 4칸/초) + `PlayerPuppetVisual`(정면·측면·후면, 왼쪽은 측면 뒤집기, `Locomotion` 0/1, `Puppet` 묶음을 카메라 기울기 50°만큼 기울임, 배율 1.32 = 키 약 1.2칸, 발 높이 0.26) + `Shadow`(코드로 만든 타원 PNG, 0.8×0.4칸, 40%)
  - 카메라: `CameraConfig`(기울기 50·화각 30·가로 12칸), `CameraFollow`가 화면 비율로 거리를 구해 바로 따라감. `CameraSizer` 삭제
  - ⚠️ `DarkTerrain` 텍스처가 이음새 없는 그림이 아니라 4칸마다 이음선이 보였다 → 쓰는 3장(`DarkGrass`·`SandySoil`·`DryGrass`)을 거울 반복(Mirror)으로 임시 처리. 대칭 무늬가 남으니 이음새 없는 텍스처로 다시 만들 것
  - ⚠️ 2D 그림 재질은 `Sprites-Default`(내장)를 써야 3D 렌더러에서 그려진다. URP 2D `Sprite-Unlit-Default`는 안 보였다
  - ⚠️ 퍼펫 얼굴·머리 모양이 다른 게임의 유명 캐릭터와 매우 닮았다. 공개 과제라면 독창적인 모습으로 다시 그리는 것을 권함
  - 측정: A로 왼쪽 해안에서 막힘·옆모습 뒤집기, W 후면·S 정면, 멈추면 대기(`Locomotion` 0), 카메라 추적, 콘솔 0건, Missing Script 0. 캡처 `Unity/Temp/McpShots/sys03_*.png`(1920×1080·1279×719 렌더)

- 2026-11-19 CHAR-01 주인공을 `RibbonCastawayFront`(붉은 리본·겹치마 표류자, 정면 전용)로 교체 (브랜치 `char-01-ribbon-castaway`, 플레이 테스트 대기)
  - `PlayerPuppetVisual`: 옆·뒷모습 퍼펫 칸이 비어 있으면 정면으로 대신한다. 옆·뒷모습이 생기면 `side`·`back`에 연결만 하면 된다
  - 새 퍼펫 실제 키 0.83칸 → `PlayerMovementConfig.puppetScale` 1.44(키 약 1.2칸), `puppetFootOffset` 0.249
  - 예전 `DeckhandPuppet`·`DeckhandSymbolsFront`는 씬에서 연결을 끊었고 파일은 남아 있다(다른 게임 캐릭터와 닮아 쓰지 않기로 함)
  - 측정: D·W 걷기(`Locomotion` 1, Walk), 멈추면 Idle, 콘솔 0건. 캡처 `Unity/Temp/McpShots/char01_*.png`

## 다음 할 일 (순서대로)

- **(제출, 2026-12-15) 남은 것:** 커밋 안 된 식물 그림 4장을 커밋할지 사용자 결정 → GitHub push(원격 main은 11-27 상태) → 저장소 Public 전환(사용자) → 시크릿 창에서 주소 확인 → 사이버캠퍼스에 빌드(379MB, 넘으면 Drive 링크)·보고서·주소 제출. 아래 기능별 "플레이 테스트 → retro → 병합" 항목은 이번에 모두 끝났다.
- **THR-01 들개: 플레이 테스트**(`docs/PLAYTEST-2026-12-14.md` ⑬) → retro → 다른 기능과 함께 병합.
- **SYS-04 생물 컨셉 덜어내기: 플레이 테스트**(`docs/PLAYTEST-2026-12-14.md` ⑨·⑫ — F3 ×20으로 9일째 → 먼 해변의 깃발 → E [그만둔다] → 저장·이어하기 같은 자리 → [배를 부른다] → 엔딩 → [이어하기] 없음) → retro → 다른 기능과 함께 병합. GAME_SPEC 제안: 1장은 그대로 맞고, "끝 없음" 문장만 "9일째 구조선 엔딩(약 1시간)"으로 바꾸기를 제안(사용자 결정).
- **(마감 전 최우선, 2026-12-14 정리) 사용자 플레이 테스트 → 한꺼번에 병합.** `docs/PLAYTEST-2026-12-14.md` ①~⑫를 한 판으로 해 보고 결과를 메인 세션에 알린다. "전부 통과"면 기능마다 `specs/*/retro.md`를 쓰고 main에 병합(같은 브랜치라 한꺼번에). 병합 뒤 Windows 빌드를 다시 만든다(지금 빌드 `Builds/Drift30_20261214/`는 NOM-03 이후 수정·END-01이 빠짐). 같이 정할 것: 그림 승인(NOM-03 4장, NOM-04 2장), `productName` 'Unity', 게임 오버 버튼 '처음부터', 붕대 재료(GAME_SPEC 섬유 3 vs 지금 마른 풀 3), GAME_SPEC 1·2장 "끝 없음" 문장 변경 제안(END-01 세션 보고: "생물의 여정을 버티다 깊은 곳에서 생물을 재우면 내리는 엔딩 1개(첫 겨울 뒤 9일째부터 가능)").
- 그다음 기획 후보(DIR-02): B③ 짐의 한계, 짐승·사냥·가죽 텐트, C 폭풍, D 탐험, E 나머지(소리·설정·제목).

- END-01 깊은 곳과 엔딩: 플레이 테스트(F3 ×20으로 9일째까지 → 혼잣말·틈 찾기 → E [그만둔다] → 저장·이어하기 같은 자리 → E [재운다] → 엔딩 글 → [제목으로] → [이어하기] 없음) → retro → 병합. GAME_SPEC 1·2장 "끝 없음" 문장 변경 제안은 사용자 결정 대기.

- UX-04 첫인상 최소판: 플레이 테스트(제목 [새로 시작] → 카드 → Enter → Esc [조작법] → 배고픔·추위로 쓰러짐 이유) → retro → 병합. 제출은 `Builds/Drift30_20261214/Drift30.exe`(다른 기능을 고친 뒤에는 다시 빌드). 남은 것: 창 제목·저장 폴더가 `productName` "Unity"(`DefaultCompany/Unity`)로 나옴 — 바꾸면 저장 폴더가 바뀌므로 사용자 결정 필요.

- NOM-04 천 텐트: 그림 교체 끝 → 플레이 테스트(제작 → 펼치기 → 밤에 자기 → 낮에 거두기 → 저장·이어하기) → retro → 병합.
- NOM-03 베틀·천·말뚝: 그림 적용 끝(2026-12-15). 플레이 테스트 → retro → 병합. 다음 단계 NOM-04 천 텐트.
- NOM-02 식물 섬유·실: 플레이 테스트(섬유풀 찾기 → 뜯기 → 실 꼬기 → 저장·이어하기) → retro → 병합.
- NOM-01 임시 은신처: 플레이 테스트(제작 → 펼치기 → 밤에 자기 → 낮에 거두기 → 3밤째 무너짐) → retro → 병합. 자는 중 Esc [저장]은 깨어 있는 상태로 저장된다(이어하면 밤에 깨어 있음, 기획서에 없던 경우라 그대로 둠).

- JRN-01 생물의 여정: 사용자 플레이 테스트(6일 흔들림, 7일 겨울, 9일 "겨울이 지나갔다", 12~16일 색조 없는 징조·이동·조용한 곳) → retro → 병합.

- SUR-04 붕대: 플레이 테스트 → retro → 병합.

- **2026-12-13 완성도 로드맵 확정: `docs/design/DIR-02-completion-roadmap.md`.** 엔딩 목표 = 생물의 여정을 버티며 몸의 깊은 곳에 다다라 생물에게 무언가를 해 멈추게 하고 내려서 떠난다(엔딩 1개). 순서 A 뼈대(회복·겨울 되풀이) → B 거점 → C 폭풍 → D 탐험 → F 깊은 곳·엔딩 → E 마감. **마감까지 2일(2026-12-15 무렵)**: 낼 수 있는 상태 지키기(CHAR-02가 T009까지 못 가면 `main`으로 제출) → A① 체력 회복 → A② 겨울 되풀이 → 남으면 B① 발판. CHAR-02 T005~T006은 사이드 세션에서 진행 중.

- CHAR-02: T001~T009 끝(2026-12-13) → **사용자 플레이 테스트(피드백 ②)**: 걷기 발 미끄러짐(옆 0.6초 주기, 보폭 작음), 휘두르기·줍기·뜯기 자세, 도구 손잡이 위치. 통과하면 회고 `specs/CHAR-02-cutout-character/retro.md` → main 병합. 키 값은 `tools/artloop/unity/*.cs.txt` 표를 고쳐 MCP execute_code로 다시 실행.

- Island에서 나무와 돌을 각각 타격해 수관 전체에서 잎이 흩어져 내려오고, 돌조각이 여러 외곽 지점에서 가까운 지면에 닿는지 확인한다.

- UI 글꼴을 적용할 때 설명에는 Drift30 Logbook, 날짜·시간대에는 Drift30 Pen Journal을 연결하고 작은 안내 문구의 줄바꿈과 세 자리 일차 표시를 확인한다.

- 분리한 모닥불을 적용할 때 같은 위치에 배치하고 장작이 불꽃 밑부분을 가리도록 렌더링 순서를 설정한다.

- 묘목을 적용할 때 심은 직후에서 성장 단계로 바뀌는 지면 접점을 확인한다.

- 잔가지 덤불을 채집 노드에 연결하면 상태 전환 시 밑동 위치를 확인한다.

- 플레이 테스트에서 나무 씨앗의 바닥 외형, 인벤토리 아이콘, 심기를 확인한다.

- 베리 덤불을 적용할 때 채집 전후의 밑동 위치와 화면 크기를 확인한다.

- Island에 장작 모닥불을 배치할 때 `CampfireWoodAnimated` 프리팹의 반복 동작과 게임 크기에서의 가독성을 확인한다.

- 장작 모닥불을 채택하면 Island에서 장작 실루엣과 바닥 기준점을 확인한다.

- 모닥불을 적용할 때 점화·소등 스프라이트를 교체해 밑동 고정과 게임 내 가독성을 확인한다.

- TIM-01 시계 그림을 연결할 때 바늘의 아래쪽 끝이 회전 중 중앙에 고정되는지 확인한다.

- 베리와 당근 아이템 스프라이트를 채택하면 인벤토리 슬롯에서 표시 크기를 확인한다.

- 베리 덤불을 적용할 때 기존 채집 노드의 화면 크기와 열매 대비를 확인한다.

- 당근 아트를 채택하면 지면 접점과 화면 크기를 확인한다.

### 기획 (Claude, 우선순위)

**2026-11-27 핵심 방향 확정(사용자): `docs/design/DIR-01-core-direction.md`.** 핵심 재미 = ① 징조를 읽고 준비해 그 준비가 통했을 때의 쾌감 ② 세계 규칙에서 드러나는 기괴한 분위기. 세계 = 잠든 거대 생물의 몸(뒤척임·숨·꿈이 지형·바람·이상한 것을 부름), 거점 = 걸어 다니는 거대한 존재(짓고·몰고·먹이고·고침). 조건: 자유로운 생존, 굶지마 시스템 그대로 금지(정신력·계절 순환), 이동·탐험이 재미 축. 아래 1번의 정착·폭풍철 결정은 이것으로 대체(폭풍철은 충돌). 기존 기틀 비교(살릴 것·손볼 것·충돌·안 1/2 차이)는 DIR-01 7장. **같은 날 사용자 결정: 결합 방식 = 안 2(작은 거점), 밤 어둠 피해(SUR-02) 없앰(코드 제거는 별도 단계), 폭풍철은 사용자 구상이 있어 충돌 판정 보류. 이어서 구체화(DIR-01 4-1-1): 거대 생물 위에서 생활하며 따로 만든 움직이는 거점으로 탐험, 생물(맵)이 자다 깨다 하며 이동 → 지형·계절·폭풍이 바뀜, 경로는 읽기만, 거점은 고치기·지키기(먹이기 없음). 이어서 거점 = 나무·돌로 짓는 고정 거점(이동은 나중), 첫 위협 = 겨울(추운 곳으로 걸어 들어감), 징조 = 세상에 보이는 것 하나. 세부 기획서 `docs/design/WIN-01-first-winter.md` 초안 작성, 질문 6개 답 받음(어둠 피해는 따로 먼저 없앰, 겨울은 한 번만) 이어서 첫 거점 = 움막 대신 **나무 발판형**(1×1칸씩 깔고 위에 시설을 올림, 크기 제한 없음, 따뜻함과 관계없음)이고, 형태는 **높이 있는 낮은 단**(나중에 다리를 달아 이동하기 위해)으로 정함. 발판은 WIN-01에서 빼서 별도 "첫 거점" 단계로 만듦. WIN-01은 겨울만 다룸(보호는 모닥불 3칸, 새 설치물·새 그림 없음) — **WIN-01 확정(2026-11-27)**. 선행 단계 `docs/design/SUR-03-remove-darkness-damage.md` 초안 작성: 어둠 타격·회복 멈춤·붉은 테두리 없앰, 스크립트 `DarknessDanger`·`DarknessWarningUI`와 어둠 값 지움, 밤 밝기 0.02 → 0(위협은 아니지만 횃불 없이는 활동 못 하는 장애) — **SUR-03 확정·구현 완료(브랜치 `sur-03-remove-darkness-damage`). 구현 뒤 사용자 피드백 2차로 체력 자연 회복도 없앰(회복 수단은 당분간 없음, 이후 단계에서 정함, GAME_SPEC 5-4 체력 줄과 다름). 2026-11-28 플레이 테스트 통과, retro 작성, main 병합 완료**. 순서: SUR-03 → WIN-01 구현 → 첫 거점 단계(세부 기획서 필요, 발판 그림 요청 포함). **2026-11-28 WIN-01 구현 완료(브랜치 `win-01-first-winter`): `WinterConfig`·`WinterCycle`(날짜로 상태 계산, 저장 값 추가 없음)·`ColdExposure`·`WinterTintUI`·`ColdWarningUI`, 모닥불·덤불을 남은 시간 방식으로 바꿔 겨울 배율·멈춤을 받음. 2026-12-05 플레이 테스트 통과, retro 작성, main 병합 완료. 다음: "첫 거점" 단계 세부 기획서(낮은 단 나무 발판, 재료 초안 통나무 1 + 밧줄 1, 크기 제한 없음, 따뜻함과 무관, 발판 그림 요청표 포함).**

기본 순환(모으기 → 만들기 → 먹고 버티기 → 해질녘 불 준비 → 밤에 불 곁에서 버티기 → 다음 날, 자원 재생성)과 섬 생성·저장은 완성. 남은 것:

0. 넓히기 전 사용자 경험 묶음(2026-11-22 결정, 한 묶음씩): ~~UX-01 피드백~~ 완료 → ~~UX-02 손맛~~ 완료(맞힘 효과 그림만, 코드 연출은 거절됨) → ~~UX-03 안전망~~ 완료(F1~F3 숨기기만) → **나무 뒤 가림**(넓히기 직전). 미룸(2026-11-22 사용자 결정): 소리(계획에서 일단 뺌, 붙일 신호는 `Choppable.Hit`·`PlayerPickup.PickedUp`·`HandHarvestable.Harvested`·`PlayerPlacer.Placed`·`CampfireFueler.Fueled`), 위험 예고(불빛·배고픔), 쓰러진 이유, 첫날 조작 안내

1. 넓히기 방향 정하기(돌 모닥불·돌 부족 포함, LIT-01 Q3-2) — **진행 중(2026-11-26)**: 사용자 진단 "필수 생존 요소만 있고 이 게임이어야 하는 이유·목적이 없다". 조수·표류물·일지 같은 '섬에서 겪는 일' 추가는 "이런 방향이 아니다"로 거절, 목적 후보(섬 떠나기·섬에서 섬으로·진실 찾기·정착) 중 **정착 = 섬을 단계별로 일궈 살 곳으로 만들기**를 골랐다. 단, 평화로운 꾸미기가 아니라 "필요에 의해 밭을 가꾸고, 방어를 갖추고, 다양한 준비를 하는" 분위기 — **정착과 생존이 어우러지는 것**이 이상향(사용자 말). 정착을 강요하는 뼈대 압박은 **다가오는 계절**(그 계절엔 야생 먹을거리가 줄고 버티기 힘들어 밭·저장·거처가 필요, 습격은 나중에 계절 안에 얹음)로 정함. 계절은 **폭풍철**(겨울은 굶지마와 같아지고, 건기는 갈증부터 되살려야 해서 뺌). 아직 정할 것: 계절 주기 길이, 폭풍철에 무엇이 힘들어지는지의 세부, 진척의 모양(이정표 목록·집 단계 등), 영구 죽음과의 관계. 제안 순서(기본 먼저): ① 폭풍철 달력과 폭풍철의 압박 → ② 밭(당근 그림 있음) → ③ 저장·비 막는 거처 → ④ 폭풍철 습격. **이어서 사용자가 되물음(같은 날)**: "계절만으로는 굶지마와 다를 게 없다", 세부 위협 목록보다 "큰 콘셉트, 재미를 한 줄로"를 먼저 찾자. 남길 감정은 **"이만큼 일궜다"(성장의 뿌듯함) 하나**로 정함("간신히 버텼다"는 빼도 된다). 생존 압박은 일구기의 이유이지 감정의 정점이 아니다. 폭풍철·바다는 이 한 줄 아래에서 다시 고를 수단으로 보류. **한 줄 콘셉트 확정: "죽지 않기 위해서 일군다."**(사용자 문장, 후보 "섬이 내게 요구하는 만큼, 나는 섬을 일군다"와 같은 뜻). 새 기능은 "무엇이 죽음을 부르나(섬의 요구) → 그걸 막으려 무엇을 일구나(정착) → 일군 것이 눈에 보이나(뿌듯함)"로 판단한다
2. 모닥불 연료 넣기·구운 열매, 당근(그림 있음), 모자·옷·가방 칸
3. 체온·갈증 → 계절 단계에서 다시 검토(사용자 결정 2026-11-21)
4. 난이도·재난(GAME_SPEC 6~7장)

GAME_SPEC 변경 제안 대기(사용자): 5-5 밤 밝기 0.02·"불빛 밖은 어둠: 3초 뒤부터 3초마다 체력 -50", 1장 제외 범위에서 "랜덤 맵 생성" 빼기·제작 범위 "시작할 때 생성되는 섬 1개", 3장 저장 "새벽마다 자동 저장 + Esc 메뉴 저장", 5-6 "처음부터(저장 삭제, 영구 죽음)".

알려진 현상: `SurvivalGaugesUI` NullReference는 플레이 중 스크립트를 다시 컴파일할 때만 생긴다(에디터 전용, LIT-01에서 원인 확인).

돌 부족: 돌무더기가 다시 안 생겨 돌벽돌은 섬 전체 2개 정도. 돌을 많이 쓰는 제작법을 넣을 때 다시 본다(CRF-04 Q1-3).

새 월드 그림 연결 순서: `Art/Sprites/`에 넣으면 1칸 폭으로 들어온다 → `Data/SpriteSizeTable`에 가로 칸 수를 적는다(배율·PPU는 손대지 않음) → 땅에 묻혀 보이게 하려면 Keep Pivot으로 기준점을 조금 올린다. 손에 드는 도구 그림(돌도끼·곡괭이·횃불)은 아직 표 밖이다.

아트 후속 작업: 재·판자·돌벽돌·횃불·장작/불꽃 분리 그림은 연결 끝(LIT-01). 꺼진 장작 모닥불 `Drift30_CampfireWoodOut.png`는 "다 타면 사라짐" 규칙이라 지금은 쓰지 않는다(돌 모닥불을 만들 때 후보).

### 아트 확인 (다른 도구 기록, ✅ = 적용 끝)

- ✅ 생존 HUD 그림을 적용할 때 원형 채움이 테두리에 가려지지 않는지, 아이콘과 숫자가 함께 읽히는지 확인한다.

- 인벤토리 슬롯 그림을 적용할 때 일반 칸과 장비 칸의 아이콘·수량·빈 칸 이름이 잘 보이는지 확인한다.

- ✅ 밧줄을 제작 UI에 적용할 때 아이콘 크기에서 꼬임과 고리가 읽히는지 확인한다.

- ✅ 작업대를 채택하면 Island에서 지형 대비, 다리의 바닥 기준점, 실제 표시 크기를 확인한다.

- ✅ Island에서 돌도끼·곡괭이 제작 UI의 가독성과 재료 충족 시 만들기 전환을 확인한다.

- ✅ Island에서 새 곡괭이를 장착하고 대기·걷기·휘두르기 중 손잡이 위치와 돌 머리 가독성을 확인한다.

- ✅ 마른 풀숲을 적용할 때 채집 전후 스프라이트의 밑동 위치와 크기를 확인한다.

- ✅ 채집 전 마른 풀숲을 섬유 노드에 적용할 때 기존 섬유 아이템과 외형이 이어지는지 확인한다.

- 거친 풀숲을 채택하면 기존 섬유 채집 노드에서 화면 크기와 지형 대비를 확인한다.

- 낮은 풀 포기를 채택하면 Island 지형에서 크기와 색 대비를 확인한다.

- ✅ 통나무와 돌 조각을 적용할 때 채집 표시 크기와 채광 드롭 연결을 확인한다.

- ✅ 해안 나무와 그루터기를 채택하면 벌목 전후 뿌리 기준점과 표시 크기를 확인한다.

- ✅ 돌무더기 타격 모션을 채택하면 곡괭이 채집 성공 이벤트에서 `Hit`를 재생하도록 연결한다.

- ✅ 해안 나무 타격 모션을 채택하면 채집 성공 이벤트에서 `Hit`를 재생하도록 연결한다.

- ✅ 자원 스프라이트 3종을 채택하면 지형 위에서 표시 크기와 마른 풀의 바닥 배치를 확인한다.

- ✅ ART-03의 정면과 후면에도 공용 휘두르기 클립을 추가한다. `FIX-01`의 빈손 프레임에 프레임별 손잡이 위치·각도와 앞뒤 표시 순서를 맞추고, 측면과 같이 현재 장착한 도구 스프라이트를 표시한다.

- ✅ ART-02 플레이 테스트에서 돌도끼·곡괭이의 몸 옆 휴대 자세와 좌우 전환을 검토한다.

- ✅ 돌무더기를 채택하면 Island 지형 위에서 표시 크기와 바닥 기준점을 확인한다.

- 해안 나무를 채택하면 Island 지형에서 크기와 뿌리 기준점을 확인한 뒤 배치한다.

- 붉은 리본 후면 걷기·대기와 옆 대기 시험 씬에서 좌우 발 교대, 후면 대기의 머리 움직임, 옆 대기의 눈 깜빡임을 확인한다.

- 붉은 리본 정면 시험 씬에서 좌우 발 교대와 대기 눈 깜빡임을 확인한다.

- Island 플레이 테스트에서 실제 이동 중 발 미끄러짐과 방향 전환을 확인한다.

- 새 정면 정비공을 채택할 경우 플레이어 복구 단계에서 연결하고, 나머지 이동 방향의 아트와 전환을 제작한다.

- 붉은 리본 리그를 채택한다면 테스트 씬에서 발 높이와 반복 연결을 확인한 뒤 플레이어 적용 여부를 결정한다.

- 측면 리그를 채택한다면 새 캐릭터의 파츠를 관절에 붙이고 대기·보행 전환과 착지를 확인한다.

- 등대지기를 플레이어 후보로 채택한다면 세 방향 대기·걷기 루프를 비교한 뒤 Unity에서 별도로 적용하고 전환을 확인한다.

Island에서 수정한 정비공의 팔·다리 교대가 게임 크기에서도 읽히는지, 정지 전환이 자연스러운지 플레이 테스트한다.

신규 지형 제작 시 확정 시트와 DarkTerrain 에셋을 사용한다. 2.5D 씬 적용 시 반복 경계와 지형 전환을 확인한다.

1. ~~환경 세팅~~ 완료
2. ~~헌법 생성~~ 완료 (v1.0.0)
3. ~~Tilemap 섬 그리기~~ 완료 (`Assets/Scenes/Island.unity`, 그림 `docs/images/island_v2.png`)
4. ~~001 플레이어 이동·카메라~~ 완료 (2026-11-02 main 병합, 회고 `specs/001-player-movement/retro.md`, 캐릭터 `TinyDungeon_112`)
5. ~~002 채집·자원 재생성~~ 완료 (2026-11-02 main 병합, 회고 `specs/002-gathering-respawn/retro.md`)
6. ~~003 인벤토리·UI~~ 완료 (2026-11-02 main 병합, 회고 `specs/003-inventory-ui/retro.md`)
7. ~~004 생존 수치·게임 오버~~ 완료 (2026-11-02 main 병합, 회고 `specs/004-survival-stats/retro.md`)
8. ~~005 먹기·마시기·샘물~~ 완료 (2026-11-02 main 병합, 회고 `specs/005-eat-drink/retro.md`)
9. ~~006 제작 시스템~~ 완료 (2026-11-02 main 병합, 회고 `specs/006-crafting/retro.md`)
10. ~~007 설치물(모닥불·거처·빗물받이)~~ 완료 (2026-11-08 main 병합, 회고 `specs/007-placeables/retro.md`)
11. ~~008 낮/밤·체온·쉬기~~ 완료 (2026-11-08 main 병합, 회고 `specs/008-day-night/retro.md`)
12. ~~009 구조 봉화·엔딩·저장~~ 완료 (2026-11-09 main 병합, 회고 `specs/009-ending-save/retro.md`). 이것으로 기본 게임(001~009) 완성
13. ~~ART-01 아트 교체~~ 완료 (2026-11-10 main 병합, 회고 `specs/ART-01-art-redesign/retro.md`). 쓰지 않게 된 Kenney 에셋(`Art/Kenney`, `Art/Tiles/TinyBattle`·`TinyTown`, 바닥 데이터 타일맵이 아직 참조)은 남아 있음 — 삭제는 사용자에게 먼저 묻기
14. ~~SYS-01 끝없는 생존 전환~~ 완료 (2026-11-19 main 병합, 회고 `specs/SYS-01-endless-survival/retro.md`)
15. ~~SYS-02 맵과 이동만 남기기~~ 완료 (2026-11-19 main 병합, 회고 `specs/SYS-02-core-reset/retro.md`)
16. ~~SYS-03 2.5D 맵 전환~~ 완료 (2026-11-19 main 병합, 회고 `specs/SYS-03-2p5d-map/retro.md`)
17. **다음 단계 기획** (다음) — 실제 섬 설계, 이음새 없는 바닥 텍스처, 기능 다시 쌓기(예전 코드는 태그 `archive/full-v1`)
18. 뒤로 미룸: 010 난이도 · 011 재난 · 012 사운드·밸런스·빌드 (근거 GAME_SPEC 6~7장, 백로그 AI_STRATEGY 6장)

## 새 세션 첫 메시지 예시

```text
docs/HANDOFF.md를 읽고 지금 상태를 요약해 줘. 그다음 "다음 할 일" 1번 환경 세팅을 같이 진행하자.
```
