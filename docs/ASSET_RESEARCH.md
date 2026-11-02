# 무료 아트 리소스 조사

조사일: 2026-10-27. 라이선스는 팩마다 다르므로 받기 전에 각 페이지에서 반드시 다시 확인한다.

## 사이트

| 사이트 | 라이선스 | 장점 | 주의 |
| --- | --- | --- | --- |
| [Kenney](https://kenney.nl) | CC0 (표기 불필요, 상업 가능) | 같은 시리즈끼리 스타일 통일. Tiny 시리즈(Town, Farm, Dungeon)는 16x16 탑다운용 | 단순하고 귀여운 스타일 |
| [itch.io 무료 에셋](https://itch.io/game-assets/top-rated/tag-pixel-art/tag-unity) | 팩마다 다름 | 인디 팩이 가장 많고 별점·평가 수로 거를 수 있음 | 평가 적은 팩은 품질 편차 큼 |
| [OpenGameArt](https://opengameart.org) | 작품마다 다름 | 양이 많고 라이선스 필터 가능 | 품질 들쭉날쭉. 표기 없이 쓰려면 CC0만 |
| [CraftPix 무료](https://craftpix.net/freebies/) | CraftPix 라이선스 (상업 가능) | 완성도 높음 | 재배포·재판매 금지 |
| [Unity Asset Store 무료](https://assetstore.unity.com) | Asset Store 라이선스 | Unity에 바로 임포트 | Unity 프로젝트 안에서만 |
| [Game-icons.net](https://game-icons.net) | CC BY 3.0 (표기 필요) | 아이콘 4,000개+, 인벤토리 아이콘용 | 픽셀 아트 아님 |

## 「표류 30일」 추천 팩

| 팩 | 평가 | 라이선스 | 맞는 이유 |
| --- | --- | --- | --- |
| [Sprout Lands (Cup Nooble)](https://cupnooble.itch.io/sprout-lands-asset-pack) | 4.9 / 363명 | 무료판 비상업만, 표기 필요 | 풀·물 타일, 캐릭터 애니메이션. 과제용으로 충분 |
| [Pixel Art Top Down - Basic (Cainos)](https://cainos.itch.io/pixel-art-top-down-basic) | 4.9 / 228명 | 상업 가능, 표기 불필요 | Unity 전용(URP 지원), 32x32, 소품 48종. 바닷가 타일 없음 |
| Ninja Adventure (pixel-boy, itch.io) | 인기 팩 | CC0로 알려짐(확인 필요) | 타일·캐릭터·아이템·사운드·음악 일체, 캠핑 업데이트 |
| [Tiny Swords (Pixel Frog)](https://pixelfrog-assets.itch.io) | 2026 itch.io 무료 스프라이트 1위 | 팩 페이지에서 확인 | 물 위의 섬 지형 타일 → 무인도 표현에 적합 |
| Kenney Tiny Town / Roguelike | 널리 쓰임 | CC0 | 스타일 통일 쉬움, 보충용 |

- 과제 제출만 생각하면 Sprout Lands, 공개·판매 가능성까지 생각하면 Ninja Adventure 또는 Kenney를 중심 팩으로.
- 평가가 적거나 AI 생성 표시가 있는 팩은 피한다 (예: zYn Survival Pixel Pack — 유료, 1점/1명, AI 생성 표시).

## 최종 선택 (2026-11-02)

**Kenney Tiny 시리즈**를 중심 팩으로 쓴다. 모두 16×16, CC0(표기 불필요, 상업 가능)이고 화풍이 같아 섞어 써도 된다. 라이선스는 2026-11-02에 각 페이지에서 다시 확인했다.

| 팩 | 쓰는 곳 |
| --- | --- |
| [Tiny Battle](https://kenney.nl/assets/tiny-battle) | 바다·모래 해안·풀 섬 지형, 연못(샘물 후보) |
| [Tiny Farm](https://kenney.nl/assets/tiny-farm) | 나뭇가지·통나무·열매·덤불·돌·나무, 도구 |
| [Tiny Town](https://kenney.nl/assets/tiny-town) | 풀·흙길 타일, 나무, 도끼·병 등 도구 아이콘 |
| [Tiny Dungeon](https://kenney.nl/assets/tiny-dungeon) | 플레이어 캐릭터, 아이템 보충 |

- 보충 후보: [Light Masks](https://kenney.nl/assets/light-masks)(밤 조명), [Pixel UI Pack](https://kenney.nl/assets/pixel-ui-pack) 또는 [UI Pack - Pixel Adventure](https://kenney.nl/assets/ui-pack-pixel-adventure)(UI).
- 알려진 빈칸: 캐릭터가 한 장짜리라 걷기 애니메이션이 없다(이동 시 좌우 뒤집기·흔들림으로 대신). 야자수·코코넛, 모닥불, 빗물받이, 구조 봉화는 미리보기에서 확인하지 못했다 → 받은 뒤 확인하고, 없으면 색 네모나 직접 수정으로 대체.
- 임포트 (2026-11-02): `Unity/Assets/Art/Kenney/<팩>/<팩>_tilemap.png`(간격 없는 packed 시트)와 `License.txt`만 넣었다. Sprite Multiple, PPU 16, Point, Uncompressed, 밉맵 끔, 16×16 격자로 잘라 스프라이트 이름은 `<팩>_000`부터. 개별 타일 PNG와 Tiled 파일은 넣지 않았다.
- **여백 사본 시트 (2026-11-02)**: packed 시트는 타일 사이 간격이 없어 홀수 해상도 창에서 옆 타일 테두리가 섞여 검은 줄이 생겼다. 그래서 각 칸 바깥으로 가장자리 픽셀을 1픽셀 늘려 붙인 `<팩>_tilemap_padded.png`(18×18 칸, 스프라이트 이름은 원본과 같음)를 만들어 쓴다. 지금 TinyBattle·TinyTown·TinyDungeon이 있고, **새 Tile·스프라이트는 `_padded` 시트에서 고른다.** 다른 팩을 쓰기 시작하면 같은 방식으로 사본을 만든다.
- 받은 시트를 보니 야자수·코코넛·모닥불·빗물받이·봉화는 없다. 색 네모나 기존 그림 수정으로 대체한다.
- 다른 후보(Ninja Adventure, Tiny Swords, Sprout Lands)는 비교 후 제외했다.

## 사용 규칙

- 팩 하나를 중심으로 고른다. 16x16과 32x32, 다른 화풍을 섞지 않는다.
- 픽셀 아트 임포트 설정: Pixels Per Unit = 타일 크기, Filter Mode = Point, Compression = None.
- 사용한 팩은 `CREDITS.md`에 이름·작가·링크·라이선스를 기록한다.
- 처음에는 색깔 네모로 기능을 먼저 만들고, 그림은 나중에 교체해도 된다.

## 출처

- [Best Free 2D Sprites, Pixel Art and Tilesets for Games (2026) — Cinevva](https://app.cinevva.com/guides/free-2d-sprites-tilesets)
- [9 Free 2D Game Asset Sites (2025 Update) — GameDev.net](https://gamedev.net/tutorials/visual-arts/9-free-2d-game-asset-sites-2025-update-r4657)
