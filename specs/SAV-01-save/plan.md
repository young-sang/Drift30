# Implementation Plan: SAV-01

**Branch**: `sav-01-save` | **Date**: 2026-11-21 | **Spec**: [spec.md](spec.md)

- 저장 형식: 시드(생성 최종 시드), 날·시각, 플레이어(위치·배고픔·체력), 인벤토리(아이템 id·개수), 손·전용 칸, 커서, 생성 자원 상태(순번·맞은 수·다 캠·뜯김·남은 재생 시간, 목록에 없는 순번 = 없어짐), 땅 아이템 전부(id·개수·위치), 놓은 것(프리팹 id·위치·남은 타는 시간·지난 날 수·맞은 수).
- 불러오기 순서: IslandBuilder(Awake, 순서 −100)가 저장 시드로 섬 생성 → SaveManager.Start(순서 −50)가 생성 자원 상태·땅 아이템·놓은 것·플레이어·인벤토리·시간을 덮어씀 → TimeManager.Start가 그 날로 시작.
- 자동 저장: TimeManager.DayStarted(불러온 그 새벽은 건너뜀). 죽으면 SurvivalStats.Died에서 저장 삭제.
- 시작 화면: 새 씬 `Title`(빌드 0), 섬 씬 빌드 1. `GameSession.PendingSave`로 넘김. 섬 씬을 바로 켜면 새 섬.
- Esc 메뉴: 시간 멈춤(이전 배속 기억), 조작 끄기, 놓기 미리보기(꺼진 SaveTag)는 저장에서 뺌.
