# 바닥 타일 미리보기: 듀얼 그리드로 섬 일부를 깔고 자원 그림을 올린다.
# 실행: uv run --no-project --with resvg-py --with pillow python tools/artgen/preview_tiles.py
# 결과: docs/images/art/v4/preview_ground.png (1920×1080), preview_tileset.png (경계 타일 목록)
import math
import os
import sys

from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from render_svg import SRC, render  # noqa: E402

ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
V4 = os.path.join(ROOT, "docs", "images", "art", "v4")
TILES = os.path.join(V4, "tiles")
T = 180  # 화면에서 한 칸 픽셀 (오브젝트 zoom 1.4 = 128단위×1.4 와 같은 크기)


TS = 256  # 타일 원본 크기


def load(name):
    return Image.open(os.path.join(TILES, name)).convert("RGBA")


def terrain(cx, cy):
    # 모서리 좌표의 땅 종류: 0 바다, 1 모래, 2 풀
    coast = 1.5 + 0.7 * math.sin(cx * 0.8 + 0.5)
    green = 2.9 + 0.8 * math.sin(cx * 0.55 + 2.0)
    if cy < coast:
        return 0
    if cy < green or (cx in (7, 8) and cy == 5):  # 풀밭 안 작은 모래 공터
        return 1
    return 2


def cfg_of(c, level):
    tl, tr, br, bl = (int(v >= level) for v in c)
    return tl | tr << 1 | br << 2 | bl << 3


def ground(cols=11, rows=6):
    im = Image.new("RGBA", (cols * TS, rows * TS))
    sea = [load("sea_0.png"), load("sea_1.png")]
    cache = {}
    for j in range(rows):
        for i in range(cols):
            x, y = i * TS, j * TS
            im.alpha_composite(sea[(i * 3 + j * 5) % 2], (x, y))
            c = (terrain(i, j), terrain(i + 1, j), terrain(i + 1, j + 1), terrain(i, j + 1))
            for layer, level, nvar in (("sand", 1, 2), ("grass", 2, 3)):
                k = cfg_of(c, level)
                if k == 0:
                    continue
                name = f"{layer}_15_{(i * 7 + j * 11) % nvar}.png" if k == 15 else f"{layer}_{k:02d}.png"
                if name not in cache:
                    cache[name] = load(name)
                im.alpha_composite(cache[name], (x, y))
    return im.resize((cols * T, rows * T), Image.LANCZOS)


def place(bg, items, zoom=1.4):
    cache = {}
    for n, x, bottom in sorted(items, key=lambda q: q[2]):
        if n not in cache:
            cache[n] = render(os.path.join(SRC, n + ".svg"), zoom=zoom)
        bg.alpha_composite(cache[n], (x, bottom - cache[n].height))


def night(day, lights):
    # URP 2D 조명 흉내: 전체를 어두운 청록으로 누르고, 불빛 반경 안은 원래 색 + 따뜻한 빛으로 되살린다.
    # 자홍 발광(열매·꼬투리)은 덜 어두워지게 남긴다.
    import numpy as np
    a = np.asarray(day.convert("RGB"), dtype=np.float32) / 255
    h, w, _ = a.shape
    out = a * np.array([0.22, 0.30, 0.38])
    mag = (a[..., 0] > 0.75) & (a[..., 1] < 0.45) & (a[..., 2] > 0.4)
    out[mag] = a[mag] * 0.85
    yy, xx = np.mgrid[0:h, 0:w]
    for lx, ly, radius, power in lights:
        t = np.clip(1 - np.hypot(xx - lx, (yy - ly) * 1.25) / radius, 0, 1) ** 1.6 * power
        warm = a * np.array([1.08, 0.92, 0.72]) + np.array([0.12, 0.05, 0.0])
        out = out + (warm - out) * t[..., None]
    return Image.fromarray((out.clip(0, 1) * 255).astype(np.uint8))


def main():
    base = ground().crop((0, 0, 1920, 1080))
    resources = [("res_palm", 1180, 470), ("res_driftwood", 560, 360), ("res_tree", 20, 760), ("res_tree", 1560, 900),
                 ("res_reeds", 700, 860), ("res_berry_vine", 1020, 1040), ("res_boulder", 1250, 820),
                 ("res_tree_stump", 330, 1010), ("char_player", 880, 700)]
    bg = base.copy()
    place(bg, resources)
    bg.convert("RGB").save(os.path.join(V4, "preview_ground.png"))

    # 설치물 배치: 해변에 봉화, 풀밭에 거처·모닥불·빗물받이
    camp = [("res_palm", 1180, 470), ("res_tree", 20, 760), ("res_tree", 1560, 900), ("res_berry_vine", 860, 1070),
            ("res_reeds", 120, 1060), ("obj_shelter", 380, 760), ("obj_campfire_0", 900, 820),
            ("obj_rain_collector_full", 560, 1050), ("char_player", 760, 800)]
    # 봉화는 모래 위에만 설치할 수 있어 아래쪽 모래 공터에 둔다
    day = base.copy()
    place(day, camp + [("obj_beacon", 1190, 990)])
    day.convert("RGB").save(os.path.join(V4, "preview_camp_day.png"))
    nt = base.copy()
    place(nt, camp + [("obj_beacon_lit", 1106, 990)])
    night(nt, [(985, 740, 330, 1.0), (1400, 600, 460, 0.95)]).save(os.path.join(V4, "preview_camp_night.png"))

    # 경계 타일 목록: 모래 층(바다 위), 풀 층(모래 위) 각 15종
    S = 128
    sheet = Image.new("RGBA", (16 * (S + 8) + 8, 2 * (S + 8) + 8), (0x10, 0x15, 0x12, 255))
    sea = Image.open(os.path.join(TILES, "sea_0.png")).convert("RGBA").resize((S, S))
    sand_full = Image.open(os.path.join(TILES, "sand_15_0.png")).convert("RGBA").resize((S, S))
    for row, (layer, under) in enumerate((("sand", [sea]), ("grass", [sea, sand_full]))):
        for k in range(1, 16):
            x, y = 8 + k * (S + 8), 8 + row * (S + 8)
            for u in under:
                sheet.alpha_composite(u, (x, y))
            sheet.alpha_composite(Image.open(os.path.join(TILES, f"{layer}_{k:02d}.png")).convert("RGBA").resize((S, S)), (x, y))
            ImageDraw.Draw(sheet).text((x + 4, y + 2), str(k), fill=(255, 255, 255, 200))
    sheet.save(os.path.join(V4, "preview_tileset.png"))
    print("preview done")


if __name__ == "__main__":
    main()
