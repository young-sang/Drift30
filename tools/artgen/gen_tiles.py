# Drift30 바닥 타일 생성기 (4차 그림체).
# 실행: uv run --no-project --with resvg-py --with pillow --with numpy python tools/artgen/gen_tiles.py
#
# 구조 (Unity의 Sea·Beach·Ground Tilemap 3장과 같은 층 구조):
#   바다(맨 아래, 꽉 찬 타일) ← 모래 층(투명 + 모래) ← 풀 층(투명 + 풀)
# 모래·풀 층은 "듀얼 그리드" 16종: 타일 네 모서리가 그 땅인지(1)/아닌지(0)로 모양이 정해진다.
#   비트: 왼쪽위 1, 오른쪽위 2, 오른쪽아래 4, 왼쪽아래 8  → 0(없음) ~ 15(꽉 참)
# 경계는 모서리 값을 이중선형 보간한 값에 잡음을 더해 0.5 등고선으로 자른다.
# 잡음은 타일 가장자리에서 0이 되게 감싸서, 어떤 타일끼리 붙여도 경계가 가장자리 중점에서 만난다.
import io
import math
import os
import random
import sys

import numpy as np
import resvg_py
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from gen_svg import C, SVG_DIR, Svg, leaf_d, round_leaf_d  # noqa: E402

ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
OUT = os.path.join(ROOT, "docs", "images", "art", "v4", "tiles")
U = 128      # 타일 한 칸 = SVG 128단위
SS = 4       # 경계 계산은 4배(512px)에서 하고
OUTPX = 256  # 256px로 줄여 저장 (선이 부드러워진다)

G = {
    "grass": "#22372a", "grassD": "#1c3024", "grassL": "#2a4231",
    "lip": "#15221a", "rimG": "#3d6a4b",
    "sand": "#6c624b", "sandD": "#5f5641", "sandL": "#7a6f56", "ripple": "#544b3a", "wet": "#4e4635",
    "sea": "#123441", "seaD": "#0e2b37", "seaL": "#173e4b", "wave": "#2c6068", "waveL": "#76ab9e",
    "shallow": "#2a6466", "foam": "#b4d8ca",
}


def wrap(fn, x, y, r=36):
    # 가장자리에 걸친 요소는 반대편에도 찍어 이음매 없이 반복되게 한다
    for dx in (-U, 0, U):
        for dy in (-U, 0, U):
            if -r <= x + dx <= U + r and -r <= y + dy <= U + r:
                fn(x + dx, y + dy)


class Scatter:
    # 변형 타일끼리 붙여도 이음매가 없게: 가장자리 띠(EDGE) 안에 걸치는 요소는 모든 변형이
    # 같은 공통 씨앗으로 만들고, 안쪽 요소만 변형 씨앗으로 만든다.
    EDGE = 34

    def __init__(self, kind, variant):
        self.common = random.Random(f"{kind}-common")
        self.var = random.Random(f"{kind}-{variant}")

    def pos(self, n_common, n_var):
        out = []
        r = self.common
        while len(out) < n_common:  # 공통: 가장자리 띠 안에 있는 것만
            x, y = r.uniform(0, U), r.uniform(0, U)
            if min(x, y, U - x, U - y) < self.EDGE:
                out.append((x, y, r))
        k = 0
        r = self.var
        while k < n_var:  # 변형: 띠 밖 안쪽에만
            x, y = r.uniform(self.EDGE, U - self.EDGE), r.uniform(self.EDGE, U - self.EDGE)
            out.append((x, y, r))
            k += 1
        return out


def blob(s, x, y, rx, ry, col, op=1.0):
    s.raw(f'<ellipse cx="{x:.1f}" cy="{y:.1f}" rx="{rx:.1f}" ry="{ry:.1f}" fill="{col}" opacity="{op}" filter="url(#blur)"/>')


# ---------------- 바탕 질감 ----------------

def grass_base(variant):
    s = Svg(U, U, wobble=0)
    sc = Scatter("grass", variant)
    s.raw(f'<rect width="{U}" height="{U}" fill="{G["grass"]}"/>')
    for x, y, r in sc.pos(4, 2):
        rx, ry = r.uniform(14, 24), r.uniform(8, 13)
        wrap(lambda X, Y: blob(s, X, Y, rx, ry, G["grassD"]), x, y)
    for x, y, r in sc.pos(2, 1):
        rx, ry = r.uniform(10, 16), r.uniform(6, 9)
        wrap(lambda X, Y: blob(s, X, Y, rx, ry, G["grassL"], 0.8), x, y)
    for x, y, r in sc.pos(3, 1):  # 작은 둥근 잎
        a = r.uniform(-40, 40)
        wrap(lambda X, Y: s.shape(round_leaf_d(4.2), C["leafB"], C["leafBs"], C["leafBl"],
                                  tf=f"translate({X:.1f},{Y:.1f}) rotate({a:.0f})", ink=1.2, under=(0.5, 0.8),
                                  sh=(-1.2, -1.5), hl=(0.8, 1)), x, y)
    for x, y, r in sc.pos(4, 2):  # 풀 다발: 끝이 뾰족한 잎 3~4장
        n = r.randint(3, 4)
        blades = []
        for i in range(n):
            ang = -90 + (i - (n - 1) / 2) * 24 + r.uniform(-6, 6)
            blades.append((ang, r.uniform(9, 14), r.choice(("leafM", "leafF"))))

        def tuft(X, Y, blades=blades):
            for ang, L, tone in blades:
                side = math.cos(math.radians(ang))
                s.shape(leaf_d(L, 2.6, 1.6 if side >= 0 else -1.6), C[tone], C[tone + "s"], C[tone + "l"],
                        tf=f"translate({X:.1f},{Y:.1f}) rotate({ang:.1f})", ink=1.2, under=(0.5, 0.8),
                        sh=(-1.2, -1.6), hl=(0.8, 1))
        wrap(tuft, x, y)
    if variant == 2:  # 한 변형에만 분홍 꽃 한 송이
        s.raw(f'<circle cx="64" cy="60" r="2" fill="{C["magL"]}" stroke="{C["ink"]}" stroke-width="1"/>')
    return s.save(f"tiles/base_grass_{variant}.svg")


def sand_base(variant):
    s = Svg(U, U, wobble=0)
    sc = Scatter("sand", variant)
    s.raw(f'<rect width="{U}" height="{U}" fill="{G["sand"]}"/>')
    for x, y, r in sc.pos(3, 1):
        rx, ry = r.uniform(14, 24), r.uniform(7, 11)
        wrap(lambda X, Y: blob(s, X, Y, rx, ry, G["sandD"]), x, y)
    for x, y, r in sc.pos(2, 1):
        rx, ry = r.uniform(12, 18), r.uniform(6, 9)
        wrap(lambda X, Y: blob(s, X, Y, rx, ry, G["sandL"], 0.9), x, y)
    for x, y, r in sc.pos(4, 2):  # 바람 물결 자국
        w = r.uniform(8, 14)
        wrap(lambda X, Y: s.line(f"M {X-w:.1f},{Y:.1f} Q {X:.1f},{Y-3:.1f} {X+w:.1f},{Y:.1f}", G["ripple"], 1.3, op=0.8), x, y)
    for x, y, r in sc.pos(2, 1):  # 조약돌
        rx = r.uniform(2.2, 4.2)
        d = f"M {-rx:.1f},0 C {-rx:.1f},{-rx*0.8:.1f} {rx:.1f},{-rx*0.8:.1f} {rx:.1f},0 C {rx:.1f},{rx*0.7:.1f} {-rx:.1f},{rx*0.7:.1f} {-rx:.1f},0 Z"
        wrap(lambda X, Y: s.shape(d, C["stone"], C["stoneS"], C["stoneL"], tf=f"translate({X:.1f},{Y:.1f})",
                                  ink=1.2, under=(0.5, 0.8), sh=(-1.2, -1.2), hl=(0.8, 0.8)), x, y)
    return s.save(f"tiles/base_sand_{variant}.svg")


def sea_base(variant):
    s = Svg(U, U, wobble=0)
    sc = Scatter("sea", variant)
    s.raw(f'<rect width="{U}" height="{U}" fill="{G["sea"]}"/>')
    for x, y, r in sc.pos(3, 1):
        rx, ry = r.uniform(18, 26), r.uniform(8, 12)
        wrap(lambda X, Y: blob(s, X, Y, rx, ry, G["seaD"]), x, y)
    for x, y, r in sc.pos(2, 1):
        rx, ry = r.uniform(14, 20), r.uniform(6, 9)
        wrap(lambda X, Y: blob(s, X, Y, rx, ry, G["seaL"]), x, y)
    for x, y, r in sc.pos(3, 2):  # 물결 무늬: 굵은 호 + 위쪽만 밝은 가는 호
        w = r.uniform(8, 13)

        def wave(X, Y, w=w):
            s.line(f"M {X-w:.1f},{Y:.1f} Q {X:.1f},{Y-6:.1f} {X+w:.1f},{Y:.1f}", G["wave"], 2.6)
            s.line(f"M {X-w*0.5:.1f},{Y-2.2:.1f} Q {X:.1f},{Y-4.6:.1f} {X+w*0.4:.1f},{Y-2.6:.1f}", G["waveL"], 1.2, op=0.8)
        wrap(wave, x, y)
    return s.save(f"tiles/base_sea_{variant}.svg")


def render(path):
    data = resvg_py.svg_to_bytes(svg_path=path, zoom=SS)
    return np.asarray(Image.open(io.BytesIO(bytes(data))).convert("RGBA"), dtype=np.float32) / 255.0


# ---------------- 경계 ----------------

def smooth(t, a, b):
    t = np.clip((t - a) / (b - a), 0, 1)
    return t * t * (3 - 2 * t)


def field(cfg, X, Y, seed, fringe=0.0):
    tl, tr, br, bl = (cfg >> 0) & 1, (cfg >> 1) & 1, (cfg >> 2) & 1, (cfg >> 3) & 1
    u, v = X / U, Y / U
    f = tl * (1 - u) * (1 - v) + tr * u * (1 - v) + br * u * v + bl * (1 - u) * v
    r = random.Random(seed)
    p = [r.uniform(0, 6.28) for _ in range(6)]
    n = (0.6 * np.sin(2 * np.pi * X / 70 + p[0]) * np.sin(2 * np.pi * Y / 60 + p[1])
         + 0.4 * np.sin(2 * np.pi * (X + Y) / 48 + p[2]))
    if fringe:
        n = n + fringe * np.sin(2 * np.pi * X / 22 + p[3]) * np.sin(2 * np.pi * Y / 20 + p[4])
    win = smooth(X, 0, 18) * smooth(U - X, 0, 18) * smooth(Y, 0, 18) * smooth(U - Y, 0, 18)
    return f + 0.24 * win * n


def hexc(h, a=1.0):
    h = h.lstrip("#")
    return np.array([int(h[0:2], 16) / 255, int(h[2:4], 16) / 255, int(h[4:6], 16) / 255]), a


def over(dst, rgb, alpha, mask):
    # 미리 곱한 알파로 덮어 그린다
    a = (mask.astype(np.float32) * alpha)[..., None]
    dst[..., :3] = rgb * a + dst[..., :3] * (1 - a)
    dst[..., 3:] = a + dst[..., 3:] * (1 - a)


def over_tex(dst, tex, mask):
    a = (mask.astype(np.float32) * tex[..., 3])[..., None]
    dst[..., :3] = tex[..., :3] * a + dst[..., :3] * (1 - a)
    dst[..., 3:] = a + dst[..., 3:] * (1 - a)


def finish(pm):
    a = pm[..., 3:]
    rgb = np.where(a > 0, pm[..., :3] / np.maximum(a, 1e-6), 0)
    im = Image.fromarray((np.concatenate([rgb, a], -1) * 255).clip(0, 255).astype(np.uint8), "RGBA")
    return im.resize((OUTPX, OUTPX), Image.LANCZOS)


def grid():
    t = (np.arange(U * SS) + 0.5) / SS
    return np.meshgrid(t, t)


def sd_of(F):
    gy, gx = np.gradient(F, 1 / SS)
    return (F - 0.5) / np.maximum(np.hypot(gx, gy), 0.004)


def grass_layer(cfg, tex):
    X, Y = grid()
    seed = 100 + cfg
    F = lambda dx=0, dy=0: field(cfg, X + dx, Y + dy, seed, fringe=0.0)  # noqa: E731
    F0 = F()
    inside = F0 > 0.5
    sd = sd_of(F0)
    pm = np.zeros(F0.shape + (4,), np.float32)
    over(pm, *hexc("#000000", 0.38), (F(-2, -6) > 0.5) & ~inside)          # 아래로 드리운 그림자
    over_tex(pm, tex, inside)
    over(pm, *hexc(G["rimG"], 0.8), inside & (F(-2.5, -3) < 0.5))          # 왼쪽 위 빛 테
    lip = inside & (F(0, 7) < 0.5)                                          # 아래쪽 흙 두께
    over(pm, *hexc(G["lip"]), lip)
    over(pm, *hexc(C["ink"]), inside & (F(0, 7) >= 0.5) & (F(0, 8.6) < 0.5))
    over(pm, *hexc(C["ink"]), (sd > -2.0) & (sd < 0.6))                    # 바깥 잉크선
    return finish(pm)


def sand_layer(cfg, tex):
    X, Y = grid()
    seed = 300 + cfg
    F0 = field(cfg, X, Y, seed)
    inside = F0 > 0.5
    sd = sd_of(F0)
    pm = np.zeros(F0.shape + (4,), np.float32)
    near = F0 > 0.3  # 경계에서 먼 잔물결 골짜기에 거품 조각이 생기지 않게
    dash2 = (np.sin(X * 0.11 - Y * 0.07) + 0.6 * np.sin((X + Y) * 0.05)) > -0.2
    over(pm, *hexc(G["shallow"], 0.6), (sd > -6) & (sd <= 0) & near)               # 얕은 물빛
    over(pm, *hexc(G["foam"], 0.9), (sd > -8.5) & (sd < -5.5) & near)              # 첫 파도 거품 (끊김 없이)
    over(pm, *hexc(G["foam"], 0.4), (sd > -14.5) & (sd < -12.8) & dash2 & near)    # 먼 거품 (길게 끊긴 줄)
    over_tex(pm, tex, inside)
    over(pm, *hexc(G["wet"], 0.55), inside & (sd < 7))                      # 젖은 모래
    over(pm, *hexc(C["ink"]), (sd > -1.6) & (sd < 0.5))
    return finish(pm)


def main():
    os.makedirs(OUT, exist_ok=True)
    grass_tex = [render(grass_base(v)) for v in (0, 1, 2)]
    sand_tex = [render(sand_base(v)) for v in (0, 1)]
    sea_tex = [render(sea_base(v)) for v in (0, 1)]
    for i, t in enumerate(sea_tex):
        Image.fromarray((t * 255).astype(np.uint8)).resize((OUTPX, OUTPX), Image.LANCZOS).save(os.path.join(OUT, f"sea_{i}.png"))
    for cfg in range(1, 16):
        grass_layer(cfg, grass_tex[0]).save(os.path.join(OUT, f"grass_{cfg:02d}.png"))
        sand_layer(cfg, sand_tex[0]).save(os.path.join(OUT, f"sand_{cfg:02d}.png"))
    # 꽉 찬 타일은 변형을 여러 장 둬서 반복 무늬를 숨긴다
    for i, t in enumerate(grass_tex):
        grass_layer(15, t).save(os.path.join(OUT, f"grass_15_{i}.png"))
    for i, t in enumerate(sand_tex):
        sand_layer(15, t).save(os.path.join(OUT, f"sand_15_{i}.png"))
    print("tiles ->", OUT)


if __name__ == "__main__":
    main()
