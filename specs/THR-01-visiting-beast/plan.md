# THR-01 plan

- 데이터: `BeastConfig` SO(간격·최대 수·거리·속도 비율·물기·맞힐 횟수·문구·프레임·프리팹·고기/가죽). 모닥불 막음 반경은 `WinterConfig.ProtectionRadius`를 참조해 다시 쓴다. 속도는 `PlayerMovementConfig.MoveSpeed × 0.8`.
- 로직
  - `World/BeastSpawner`(장면 한 개): `TimeManager.DuskStarted`(방문 날이면 `Growled`), `NightStarted`(방문 날이면 `Spawn`). `Spawned`·`Bitten`·`Killed` event, `AliveCount`, `Restore(count)`(SaveManager가 부름). 죽으면 고기·가죽을 `WorldItem.Spawn`.
  - `World/Beast`(프리팹): 플레이어 쪽으로 땅 위 직선 이동(바다 칸·켜진 모닥불 반경은 밀어냄), 1칸 안에서 2초마다 `SurvivalStats.TakeDamage(15, Beast)`. `Choppable`(requiredTool = Spear)의 `Hit`을 받아 맞은 수를 세고, 3번이면 `Died`. 그림은 걷기·물기 프레임을 넘기는 SpriteRenderer(진행 방향으로 flipX).
- 연결
  - `PlayerToolCarry.Tool.Spear`(맨 끝에 더함, 에셋은 정수로 저장), 손 그림 칸 하나 더. `ToolUseConfig.needSpearMessage`.
  - `SurvivalStats.DamageCause.Beast`(맨 끝), `SurvivalConfig.fellBeastText`.
  - `ShelterUser`: `[SerializeField] BeastSpawner beasts` — 잘 수 있는 때라도 살아 있으면 `Said(blocked)`.
  - `SaveData.BeastCount`, `SaveManager`가 Capture/Apply.
  - `FloatingMessageUI`: `Growled`(차례 기다림)·`Bitten`(대답) 구독.
- 에셋: Item_Meat·Item_Hide·Item_StoneSpear, Recipe_StoneSpear(손 목록 끝), BeastConfig.asset, Prefabs/Beast.prefab, 장면에 BeastSpawner. SaveCatalog는 SaveCatalogSync가 자동 등록.
- 그림: 요청서 5장(걷기·물기 시트, 고기·가죽 아이콘, 돌창) → artloop. 오기 전엔 임시 그림(`Art/Sprites/Temp/`).
