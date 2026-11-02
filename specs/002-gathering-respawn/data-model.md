# Data Model: 002 채집·자원 재생성

## ItemData (SO)

| 필드 | 형 | 설명 |
| --- | --- | --- |
| id | string | `branch`, `stone`, `fiber`, `berry`, `coconut`, `log`, `stone_axe`, `pickaxe` |
| displayName | string | 나뭇가지·돌·섬유·열매·코코넛·통나무·돌도끼·곡괭이 |
| icon | Sprite | 003에서 사용. 지금은 비워도 됨 |

GAME_SPEC 5-7의 나머지 필드(종류, 최대 스택, 회복량, 설치 프리팹)는 003~007에서 추가한다.

## ResourceNodeData (SO, 6개)

| 필드 | 형 | 검증 |
| --- | --- | --- |
| displayName | string | |
| dropItem | ItemData | 필수 |
| dropMin / dropMax | int | 1 ≤ min ≤ max |
| requiredTool | ItemData | null = 맨손 |
| toolMissingText | string | 도구가 없을 때 문구 ("도끼가 필요하다" / "곡괭이가 필요하다") |
| hitsRequired | int | ≥ 1 |
| respawns | bool | false면 한 번만 |
| respawnSeconds | float | ≥ 0 |
| respawnDays | float | ≥ 0 |
| vanishWhenDepleted | bool | true면 다 캐면 사라짐(돌무더기), false면 남은 모습(그루터기·빈 덤불) |

| 에셋 | drop | min~max | 도구 | 타격 | respawns | 초 | 일 | 사라짐 |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| Node_Bush | 나뭇가지 | 2~2 | - | 1 | ✔ | 120 | 0 | |
| Node_RockPile | 돌 | 2~2 | 곡괭이 | 3 | | 0 | 0 | ✔ |
| Node_GrassTuft | 섬유 | 2~2 | - | 1 | ✔ | 120 | 0 | |
| Node_BerryBush | 열매 | 2~2 | - | 1 | ✔ | 180 | 0 | |
| Node_PalmTree | 코코넛 | 1~1 | - | 1 | ✔ | 0 | 1 | |
| Node_BigTree | 통나무 | 2~2 | 돌도끼 | 3 | | 0 | 0 | |

## GatheringConfig (SO, 1개)

| 필드 | 기본값 | 근거 |
| --- | --- | --- |
| detectRadius | 1.2 | 기획서 4-2 |
| gatherCooldown | 0.3 | 기획서 4-2 |
| debugHasStoneAxe | false | 기획서 Q5 |
| stoneAxe | Item_StoneAxe | 디버그 체크가 대신하는 도구 |
| debugHasPickaxe | false | 피드백 ② 1차 |
| pickaxe | Item_Pickaxe | 디버그 체크가 대신하는 도구 |
| floatingTextDuration | 1.0 | 기획서 4-2 "1초" |
| floatingTextRise | 0.75 (칸) | 연출 세부 |
| hitShakeDuration / hitShakeAmplitude | 0.2초 / 1픽셀(0.0625) | 연출 세부 "살짝" |
| promptHeight | 1.2 (칸, 노드 밑동 위) | E 표시 위치 |

## SurvivalConfig (SO, 1개 — 004에서 확장)

| 필드 | 기본값 | 근거 |
| --- | --- | --- |
| dayLengthSeconds | 480 | GAME_SPEC 5-1 |
| resourceRespawnMultiplier | 1.0 (최소 0.01) | GAME_SPEC 6장 |

## ResourceNode 상태

```text
Available --채집(타격 수 도달)--> Depleted --(respawns) 시간 x 배율--> Available
                                    |
                                    +--(respawns 아님) 영구 Depleted (그루터기 / 사라짐)
```

- Available에서만 감지된다. 타격이 남았으면 상태는 그대로이고 `Hit` event만 낸다.
- event: `Hit`, `Depleted`, `Restored`.
- 사라지는 노드는 Depleted 동안 충돌체를 끈다. 남는 노드(그루터기·빈 덤불·코코넛 없는 야자수)는 충돌체를 유지한다.

## TemporaryStash

- `Dictionary<ItemData, int>` + 처음 들어온 순서 목록. `Add(item, count)`, `GetCount(item)`, `event Changed`.

## ResourceGatherer event

- `TargetChanged(ResourceNode 또는 null)`, `Gathered(ItemData, int)`, `ToolMissing(ResourceNodeData)` — 문구는 자원 데이터에서 읽는다.
