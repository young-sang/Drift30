# Drift30 남은 아트: 샘물 연못, 플레이어 4방향 걷기, 바다 물결, 게임 오버 화면.
# 실행: uv run --no-project --with resvg-py --with pillow --with numpy python tools/artgen/gen_anim.py
# 결과: docs/images/art/v4/anim/ (프레임 PNG + 미리보기 GIF), obj_spring, preview_gameover.png
import io
import math
import os
import random
import sys

import numpy as np
import resvg_py
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from gen_svg import C, SVG_DIR, Svg, leaf, round_leaf_d  # noqa: E402
import gen_tiles as gt  # noqa: E402
import gen_ui as gu  # noqa: E402

ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
V4 = os.path.join(ROOT, "docs", "images", "art", "v4")
ANIM = os.path.join(V4, "anim")


def render(path, zoom):
    data = resvg_py.svg_to_bytes(svg_path=path, zoom=zoom)
    return Image.open(io.BytesIO(bytes(data))).convert("RGBA")


def g(s, tf):
    s.raw(f'<g transform="{tf}">')


def end(s):
    s.raw("</g>")


# ---------------- 플레이어 걷기 ----------------
# 프레임 0·2 = 두 발 디딤(몸 낮음), 1·3 = 한 발 듦(몸 2단위 위). 망토는 반대로 살짝 흔들린다.

BOB = (0, -3, 0, -3)
SWAY = (0, 1.6, 0, -1.6)


def legs_front(s, f):
    lift_l = 9 if f == 1 else 0
    lift_r = 9 if f == 3 else 0
    s.line(f"M 64,170 C 63,180 62,{188-lift_l} 60,{196-lift_l}", C["ink"], 5)
    s.line(f"M 86,170 C 87,180 89,{188-lift_r} 91,{196-lift_r}", C["ink"], 5)
    s.shape(f"M 52,{196-lift_l} C 54,{191-lift_l} 64,{191-lift_l} 66,{196-lift_l} Z", C["ink"], under=None, ink=2)
    s.shape(f"M 86,{196-lift_r} C 88,{191-lift_r} 98,{191-lift_r} 100,{196-lift_r} Z", C["ink"], under=None, ink=2)


def cloak_front(s, f, patch=True):
    g(s, f"rotate({SWAY[f]} 75 90)")
    cloak = ("M 75,84 C 50,86 40,116 34,170 L 42,166 L 46,180 L 56,170 L 62,184 L 70,172 L 78,186 "
             "L 85,172 L 94,183 L 99,169 L 108,178 L 110,165 L 118,168 C 112,116 100,86 75,84 Z")
    s.shape(cloak, C["cloth"], C["clothS"], C["clothL"], ink=2.4, sh=(-9, -3), hl=(4, 2))
    for d in ("M 62,110 C 58,130 56,150 54,168", "M 88,112 C 92,134 94,152 98,168", "M 75,128 C 75,146 76,160 78,178"):
        s.line(d, C["clothD"], 1.6, op=0.85)
    if patch:
        s.shape("M 92,140 L 104,138 L 106,152 L 94,154 Z", "#b7a888", C["clothD"], None, ink=1.6, under=(0.6, 1), sh=(-2, -2))
        s.line("M 95,141 l 2,2 M 99,140 l 2,2 M 103,141 l 1,2", C["ink"], 1)
    end(s)
    s.line("M 40,140 C 58,146 92,146 112,138", C["ink"], 5.4)
    s.line("M 40,140 C 58,146 92,146 112,138", C["rope"], 2.6)
    s.line("M 46,141 l 3,-2 M 58,144 l 3,-2 M 70,145 l 3,-2 M 82,145 l 3,-2 M 94,143 l 3,-2", C["ropeS"], 1.2)


def knot(s, f, x=60):
    sw = (0, 2, 0, -2)[f]
    d = f"M {x},144 C {x-2},152 {x+sw},158 {x-4+sw},164 M {x+2},145 C {x+4},152 {x+6+sw},156 {x+6+sw},162"
    s.line(d, C["ink"], 4.4)
    s.line(d, C["rope"], 2)


HOOD = ("M 75,6 C 100,6 118,22 122,44 C 128,48 134,46 138,40 C 138,52 130,60 122,62 "
        "C 118,82 100,94 75,94 C 48,94 30,80 28,56 C 26,28 46,6 75,6 Z")
SCARF_BAND = "M 48,88 C 62,96 90,96 104,88 C 108,94 106,102 102,106 C 86,112 64,112 50,106 C 44,100 44,94 48,88 Z"
MAG = (C["mag"], C["magS"], C["magL"])


def face_front(s):
    s.shape("M 75,24 C 98,24 110,40 110,58 C 110,76 96,88 75,88 C 54,88 40,76 40,58 C 40,40 52,24 75,24 Z",
            C["hood"], None, None, ink=2, under=None)
    s.shape("M 75,34 C 94,34 104,46 104,61 C 104,76 92,86 75,86 C 58,86 46,76 46,61 C 46,46 56,34 75,34 Z",
            C["skin"], C["skinS"], None, ink=1.8, under=None, sh=(-6, -7))
    s.shape("M 50,48 C 56,34 70,30 84,32 C 96,34 104,42 104,50 C 96,44 90,44 84,46 C 82,42 78,40 74,40 "
            "C 70,44 64,46 58,46 C 56,48 52,50 50,48 Z", C["hood"], None, None, ink=1.6, under=None)
    for ex in (62, 88):
        s.raw(f'<ellipse cx="{ex}" cy="64" rx="7.2" ry="9.6" fill="{C["ink"]}"/>')
        s.raw(f'<circle cx="{ex-2.4}" cy="60" r="2.3" fill="#f6f1e4"/>')
    s.raw(f'<ellipse cx="54" cy="76" rx="4" ry="2" fill="{C["mag"]}" opacity="0.35"/>')
    s.raw(f'<ellipse cx="96" cy="76" rx="4" ry="2" fill="{C["mag"]}" opacity="0.35"/>')


def pose_front(f):
    s = Svg(150, 210, wobble=1.0, seed=2)
    s.raw('<ellipse cx="76" cy="198" rx="34" ry="6" fill="#0b120e" opacity="0.6"/>')
    legs_front(s, f)
    g(s, f"translate(0,{BOB[f]})")
    cloak_front(s, f)
    knot(s, f)
    tail = (0, 3, 0, -2)[f]
    s.shape(f"M 104,92 C 118,96 {128+tail},108 {134+tail},124 C 124,120 118,114 112,112 C 116,120 {116+tail},128 {112+tail},134 "
            "C 106,122 102,110 96,100 Z", *MAG, ink=2.2, sh=(-4, -4), hl=(2, 2))
    s.shape(SCARF_BAND, *MAG, ink=2.2, sh=(-4, -5), hl=(2, 2.5))
    s.line("M 58,100 C 70,104 84,104 96,100", C["magS"], 1.4, op=0.8)
    s.shape(HOOD, C["cloth"], C["clothS"], C["clothL"], ink=2.6, sh=(-8, -5), hl=(4, 3))
    face_front(s)
    end(s)
    return s.save(f"anim/player_front_{f}.svg")


def pose_back(f):
    s = Svg(150, 210, wobble=1.0, seed=2)
    s.raw('<ellipse cx="76" cy="198" rx="34" ry="6" fill="#0b120e" opacity="0.6"/>')
    legs_front(s, (0, 3, 2, 1)[f])  # 뒤에서 보면 드는 발이 반대
    g(s, f"translate(0,{BOB[f]})")
    cloak_front(s, f, patch=False)
    s.shape("M 50,150 L 62,148 L 64,160 L 52,162 Z", "#b7a888", C["clothD"], None, ink=1.6, under=(0.6, 1), sh=(-2, -2))
    s.shape(SCARF_BAND, *MAG, ink=2.2, sh=(-4, -5), hl=(2, 2.5))
    # 두건 뒷모습: 얼굴 없이 천으로 꽉 차고, 가운데 솔기. 꼬리는 앞모습의 반대쪽(좌우 뒤집기)
    g(s, "translate(150,0) scale(-1,1)")
    s.shape(HOOD, C["cloth"], C["clothS"], C["clothL"], ink=2.6, under=(-1.8, 2.4), sh=(8, -5), hl=(-4, 3))  # 뒤집힌 좌표라 x 부호 반대
    end(s)
    s.line("M 75,10 C 72,40 74,70 75,92", C["clothD"], 1.6, op=0.9)
    s.line("M 75,12 l -3,4 M 74,30 l -3,4 M 74,48 l -3,4 M 74,66 l -3,4", C["clothD"], 1.1)
    # 목도리 매듭과 늘어진 두 꼬리
    sw = (0, 3, 0, -3)[f]
    s.shape(f"M 70,100 C 66,114 {64+sw},126 {60+sw},138 L {70+sw},134 C 72,122 74,112 76,102 Z", *MAG, ink=2, sh=(-3, -3), hl=(1.5, 1.5))
    s.shape(f"M 78,100 C 84,112 {88+sw},122 {92+sw},132 L {82+sw},132 C 80,122 78,112 74,102 Z", *MAG, ink=2, sh=(-3, -3), hl=(1.5, 1.5))
    s.shape("M 68,96 C 68,90 82,90 82,96 C 82,104 68,104 68,96 Z", *MAG, ink=2, under=(0.8, 1), sh=(-2, -2), hl=(1, 1))
    end(s)
    return s.save(f"anim/player_back_{f}.svg")


def pose_side(f):
    # 오른쪽을 본다(왼쪽은 뒤집어 쓴다). 다리는 앞뒤로 벌어지고, 목도리 꼬리는 뒤로 날린다
    s = Svg(150, 210, wobble=1.0, seed=2)
    s.raw('<ellipse cx="76" cy="198" rx="30" ry="6" fill="#0b120e" opacity="0.6"/>')
    swing = (0, 18, 0, -18)[f]
    for hip, sgn in ((70, -1), (80, 1)):
        fx = hip + sgn * swing * 0.9
        lift = 4 if (f in (1, 3) and sgn * swing < 0) else 0
        s.line(f"M {hip},168 C {hip},180 {fx},{188-lift} {fx},{196-lift}", C["ink"], 5)
        s.shape(f"M {fx-4},{196-lift} C {fx-2},{191-lift} {fx+10},{191-lift} {fx+12},{196-lift} Z", C["ink"], under=None, ink=2)
    g(s, f"translate(0,{BOB[f]})")
    g(s, f"rotate({-SWAY[f] - 1.5} 75 90)")
    cloak = ("M 74,84 C 56,88 46,118 42,170 L 50,166 L 54,180 L 62,170 L 68,184 L 76,172 L 84,184 "
             "L 90,170 L 98,180 L 102,166 L 110,168 C 106,118 96,88 74,84 Z")
    s.shape(cloak, C["cloth"], C["clothS"], C["clothL"], ink=2.4, sh=(-8, -3), hl=(4, 2))
    for d in ("M 64,112 C 60,132 58,150 58,168", "M 86,114 C 90,134 92,150 94,166"):
        s.line(d, C["clothD"], 1.6, op=0.85)
    end(s)
    s.line("M 46,140 C 62,146 88,146 106,138", C["ink"], 5.4)
    s.line("M 46,140 C 62,146 88,146 106,138", C["rope"], 2.6)
    knot(s, f, x=98)
    tail = (0, 4, 0, -3)[f]
    s.shape(f"M 56,96 C 44,100 {32-tail},106 {16-tail},104 C 26,112 {34-tail},116 {42-tail},116 C 36,122 {28-tail},128 {20-tail},128 "
            "C 34,132 48,124 60,108 Z", *MAG, ink=2.2, sh=(-3, -4), hl=(2, 2))
    s.shape("M 52,88 C 64,96 90,96 104,88 C 108,94 106,102 102,106 C 86,112 66,112 54,106 C 48,100 48,94 52,88 Z",
            *MAG, ink=2.2, sh=(-4, -5), hl=(2, 2.5))
    # 두건 옆모습: 꼬리는 뒤(왼쪽)로 말리고 얼굴 구멍은 오른쪽
    hood = ("M 80,6 C 106,6 122,26 122,52 C 122,78 104,94 78,94 C 54,94 38,80 34,62 C 26,62 18,58 14,48 "
            "C 20,52 28,52 34,48 C 36,24 54,6 80,6 Z")
    s.shape(hood, C["cloth"], C["clothS"], C["clothL"], ink=2.6, sh=(-8, -5), hl=(4, 3))
    s.shape("M 100,26 C 116,30 124,46 124,60 C 124,76 114,88 100,88 C 90,80 86,68 86,56 C 86,42 90,32 100,26 Z",
            C["hood"], None, None, ink=2, under=None)
    s.shape("M 104,36 C 116,40 120,52 120,62 C 120,74 112,84 102,84 C 94,76 92,68 92,58 C 92,48 96,40 104,36 Z",
            C["skin"], C["skinS"], None, ink=1.8, under=None, sh=(-5, -6))
    s.shape("M 92,50 C 96,40 106,36 116,40 C 112,44 108,46 104,46 C 100,48 96,50 92,50 Z", C["hood"], None, None, ink=1.4, under=None)
    s.raw(f'<ellipse cx="110" cy="64" rx="6.4" ry="9.4" fill="{C["ink"]}"/>')
    s.raw(f'<circle cx="108" cy="60" r="2.1" fill="#f6f1e4"/>')
    s.raw(f'<ellipse cx="108" cy="78" rx="3.6" ry="1.8" fill="{C["mag"]}" opacity="0.35"/>')
    end(s)
    return s.save(f"anim/player_side_{f}.svg")


# ---------------- 샘물 연못 ----------------

def spring():
    # 3×3칸(384단위) 연못: 이끼 바위 테두리 + 맑은 물 + 위쪽 바위틈에서 흘러드는 물줄기
    s = Svg(384, 320, wobble=1.2, seed=15)
    s.raw('<ellipse cx="192" cy="300" rx="176" ry="16" fill="#0b120e" opacity="0.5"/>')
    pond = ("M 40,190 C 30,140 70,96 140,90 C 200,84 240,82 290,96 C 346,112 362,160 350,204 "
            "C 340,250 290,276 200,278 C 120,280 50,250 40,190 Z")
    s.shape(pond, C["water"], "#1d4e56", C["waterL"], ink=3, sh=(10, 12), hl=(-4, -4))
    s.shape("M 70,186 C 66,148 100,118 150,114 C 200,110 260,112 300,126 C 330,140 336,170 326,200 "
            "C 316,236 270,252 200,254 C 130,256 76,232 70,186 Z", "#357e86", None, None, ink=0, under=None)
    for d in ("M 120,170 Q 150,160 180,170", "M 220,210 Q 250,200 280,210", "M 150,224 Q 170,218 190,224"):
        s.line(d, C["waterL"], 2.2, op=0.8)
    s.line("M 110,140 Q 150,126 200,128", "#d6f0ea", 2.4, op=0.7)
    # 바위틈 샘: 뒤쪽 큰 바위 두 개 사이에서 물이 흘러내린다
    for x, y, rx, ry, sd in ((150, 92, 52, 40, 1), (246, 88, 56, 44, 2)):
        s.shape(f"M {x-rx},{y+ry*0.4} C {x-rx},{y-ry} {x+rx},{y-ry} {x+rx},{y+ry*0.4} "
                f"C {x+rx*0.6},{y+ry*0.9} {x-rx*0.6},{y+ry*0.9} {x-rx},{y+ry*0.4} Z",
                C["stone"], C["stoneS"], C["stoneL"], ink=2.6, sh=(-10, -8), hl=(4, 4))
        s.shape(f"M {x-rx*0.8},{y-ry*0.3} C {x-rx*0.4},{y-ry*0.95} {x+rx*0.5},{y-ry*0.95} {x+rx*0.8},{y-ry*0.35} "
                f"C {x+rx*0.4},{y-ry*0.25} {x},{y-ry*0.2} {x-rx*0.8},{y-ry*0.3} Z",
                C["leafM"], C["leafMs"], C["leafMl"], ink=2, under=(1, 1.4), sh=(-3, -4), hl=(2, 2))
    # 바위 사이로 가늘게 떨어지는 물줄기 + 떨어지는 곳의 동심원 물결
    s.line("M 197,70 C 196,92 199,112 198,136", C["ink"], 8)
    s.line("M 197,70 C 196,92 199,112 198,136", C["waterL"], 4.4)
    s.line("M 196,76 C 195,94 197,110 197,128", "#e4f6f0", 1.4, op=0.9)
    s.raw('<ellipse cx="198" cy="140" rx="16" ry="5" fill="none" stroke="#d6f0ea" stroke-width="2.2" opacity="0.85"/>')
    s.raw('<ellipse cx="198" cy="142" rx="30" ry="9" fill="none" stroke="#d6f0ea" stroke-width="1.6" opacity="0.5"/>')
    # 앞쪽 테두리 돌과 수련잎 + 분홍 꽃 (강조 한 곳)
    rng = random.Random(4)
    for x, y in ((56, 230), (90, 262), (140, 280), (250, 280), (300, 262), (338, 224), (40, 176), (352, 168)):
        r = rng.uniform(13, 19)
        s.shape(f"M {x-r},{y} C {x-r},{y-r} {x+r},{y-r} {x+r},{y} C {x+r},{y+r*0.6} {x-r},{y+r*0.6} {x-r},{y} Z",
                C["stone"], C["stoneS"], C["stoneL"], ink=2.2, under=(1, 1.6), sh=(-4, -4), hl=(2, 2))
    for x, y, a in ((250, 176, 20), (124, 206, -30)):
        s.shape(round_leaf_d(16), C["leafF"], C["leafFs"], C["leafFl"], tf=f"translate({x},{y}) rotate({a})",
                ink=2, under=(1, 1.2), sh=(-3, -3), hl=(1.5, 1.5))
    s.glow(256, 170, 12, op=0.4)
    s.shape("M 256,162 C 262,164 264,170 256,176 C 248,170 250,164 256,162 Z", C["magL"], C["mag"], None, ink=1.6, under=None, sh=(2, 2))
    for x, y in ((24, 210), (366, 190), (196, 296)):
        for a in (-110, -90, -70):
            leaf(s, x, y, a, 22, 4.5, 0, "reed", vein=False)
    return s.save("obj_spring.svg")


# ---------------- 바다 물결 ----------------

def sea_frame(variant, frame, n=4):
    # sea_base와 같은 배치에서 물결 무늬만 옆으로 흘리고 밝기를 바꾼다. 이동량이 한 바퀴에 정수 타일이 아니어도
    # wrap이 양쪽에 찍으므로 이음매는 생기지 않는다.
    s = Svg(gt.U, gt.U, wobble=0)
    sc = gt.Scatter("sea", variant)
    s.raw(f'<rect width="{gt.U}" height="{gt.U}" fill="{gt.G["sea"]}"/>')
    for x, y, r in sc.pos(3, 1):
        rx, ry = r.uniform(18, 26), r.uniform(8, 12)
        gt.wrap(lambda X, Y: gt.blob(s, X, Y, rx, ry, gt.G["seaD"]), x, y)
    for x, y, r in sc.pos(2, 1):
        rx, ry = r.uniform(14, 20), r.uniform(6, 9)
        gt.wrap(lambda X, Y: gt.blob(s, X, Y, rx, ry, gt.G["seaL"]), x, y)
    for k, (x, y, r) in enumerate(sc.pos(3, 2)):
        w = r.uniform(8, 13)
        ph = (frame / n + k * 0.37) % 1.0
        dx = 6 * math.sin(2 * math.pi * ph)
        op = 0.45 + 0.55 * (0.5 + 0.5 * math.cos(2 * math.pi * ph))

        def wave(X, Y, w=w, op=op):
            s.line(f"M {X-w:.1f},{Y:.1f} Q {X:.1f},{Y-6:.1f} {X+w:.1f},{Y:.1f}", gt.G["wave"], 2.6, op=op)
            s.line(f"M {X-w*0.5:.1f},{Y-2.2:.1f} Q {X:.1f},{Y-4.6:.1f} {X+w*0.4:.1f},{Y-2.6:.1f}", gt.G["waveL"], 1.2, op=op * 0.8)
        gt.wrap(wave, x + dx, y)
    path = s.save(f"tiles/sea_{variant}_f{frame}.svg")
    im = Image.fromarray((gt.render(path) * 255).astype(np.uint8)).resize((gt.OUTPX, gt.OUTPX), Image.LANCZOS)
    im.save(os.path.join(gt.OUT, f"sea_{variant}_f{frame}.png"))
    return im


# ---------------- 게임 오버 ----------------

def banner():
    # 찢어진 돛천 띠 (제목용 9-slice)
    s = Svg(200, 56, wobble=0.6, seed=33)
    d = ("M 10,8 L 190,8 L 182,20 L 194,30 L 184,40 L 192,50 L 10,50 L 18,40 L 6,30 L 16,20 Z")
    s.shape(d, C["cloth"], C["clothS"], C["clothL"], ink=2.6, under=(1.4, 2), sh=(-5, -5), hl=(2, 2))
    s.raw(f'<path d="M 28,15 L 172,15 M 28,43 L 172,43" stroke="{C["clothD"]}" stroke-width="1.6" stroke-dasharray="5 4"/>')
    return gu.save(s, "ui_banner", (30, 12, 30, 12))


def load_borders():
    with open(os.path.join(gu.OUT, "borders.txt"), encoding="utf-8") as f:
        for line in f:
            if line.startswith("#") or ":" not in line:
                continue
            k, v = line.split(":")
            gu.UI_BORDERS[k.strip()] = tuple(int(x) for x in v.split())


def gameover_mock():
    load_borders()
    bg =Image.open(os.path.join(V4, "preview_camp_night.png")).convert("RGBA")
    bg.alpha_composite(Image.new("RGBA", bg.size, (4, 6, 5, 170)))
    d = ImageDraw.Draw(bg)
    W, H = bg.size
    pw, ph = 640, 460
    px, py = (W - pw) // 2, (H - ph) // 2 + 20
    bg.alpha_composite(gu.nine(gu.ui("ui_panel"), pw, ph, gu.UI_BORDERS["ui_panel"]), (px, py))
    bw = 520
    bg.alpha_composite(gu.nine(gu.ui("ui_banner"), bw, 96, gu.UI_BORDERS["ui_banner"]), ((W - bw) // 2, py - 44))
    gu.text(d, (W // 2, py + 4), "쓰러졌다", 44, fill="#2a231c", bold=True, anchor="mm", stroke=False)
    # 꺼진 모닥불 한 덩이로 끝을 보여 준다 (가는 연기 한 줄기)
    out = render(os.path.join(SVG_DIR, "obj_campfire_out.svg"), 1.0)
    out = out.crop(out.getbbox())
    bg.alpha_composite(out, (W // 2 - out.width // 2, py + 230 - out.height))
    gu.text(d, (W // 2, py + 270), "5일째 밤에 쓰러졌다", 30, bold=True, anchor="mm")
    gu.text(d, (W // 2, py + 312), "만든 물건 12개 · 모닥불 3번", 22, fill=gu.U["textDim"], anchor="mm", stroke=False)
    bx, bw2, by = W // 2 - 130, 260, py + ph - 112
    bg.alpha_composite(gu.nine(gu.ui("ui_button_hover"), bw2, 64, gu.UI_BORDERS["ui_button_hover"], 0.9), (bx, by))
    gu.text(d, (W // 2, by + 32), "다시 하기  (Enter)", 24, fill="#2a231c", bold=True, anchor="mm", stroke=False)
    bg.convert("RGB").save(os.path.join(V4, "preview_gameover.png"))


# ---------------- 미리보기 ----------------

def main():
    os.makedirs(ANIM, exist_ok=True)
    frames = {}
    for view, fn in (("front", pose_front), ("back", pose_back), ("side", pose_side)):
        frames[view] = []
        for f in range(4):
            im = render(fn(f), 2)
            im.save(os.path.join(ANIM, f"player_{view}_{f}.png"))
            frames[view].append(im)
    # 정지 모습(char_player)도 정면 0번과 같게
    frames["front"][0].save(os.path.join(V4, "char_player.png"))

    # 걷기 GIF: 아래·위·오른쪽·왼쪽(뒤집기) 4방향을 한 화면에
    cell_w, cell_h = 300, 420
    gif = []
    for f in range(4):
        canvas = Image.new("RGBA", (cell_w * 4, cell_h), "#1f2e21")
        for i, (view, flip) in enumerate((("front", False), ("back", False), ("side", False), ("side", True))):
            im = frames[view][f]
            if flip:
                im = im.transpose(Image.FLIP_LEFT_RIGHT)
            canvas.alpha_composite(im, (i * cell_w, 0))
        gif.append(canvas.convert("RGB").quantize(colors=200, method=Image.MEDIANCUT))
    gif[0].save(os.path.join(V4, "preview_walk.gif"), save_all=True, append_images=gif[1:], duration=150, loop=0)
    sheet = Image.new("RGBA", (cell_w * 4, cell_h * 3), "#1f2e21")
    for r, view in enumerate(("front", "back", "side")):
        for f in range(4):
            sheet.alpha_composite(frames[view][f], (f * cell_w, r * cell_h))
    sheet.save(os.path.join(V4, "preview_walk_sheet.png"))

    # 샘물
    sp = render(spring(), 1.4)
    base = Image.open(os.path.join(V4, "preview_ground.png")).convert("RGBA")
    base.alpha_composite(sp, (1000, 600))
    base.convert("RGB").crop((900, 380, 1920, 1080)).save(os.path.join(V4, "preview_spring.png"))
    render(os.path.join(SVG_DIR, "obj_spring.svg"), 2).save(os.path.join(V4, "obj_spring.png"))

    # 바다 물결 GIF (3×2칸, 두 변형 섞어서 이음매 확인)
    seas = {(v, f): sea_frame(v, f) for v in (0, 1) for f in range(4)}
    sg = []
    for f in range(4):
        c = Image.new("RGB", (256 * 3, 256 * 2))
        for i in range(3):
            for j in range(2):
                c.paste(seas[((i + j) % 2, f)].convert("RGB"), (i * 256, j * 256))
        sg.append(c.quantize(colors=128))
    sg[0].save(os.path.join(V4, "preview_sea.gif"), save_all=True, append_images=sg[1:], duration=220, loop=0)

    # 게임 오버
    banner()
    gameover_mock()
    print("anim ->", ANIM)


if __name__ == "__main__":
    main()
