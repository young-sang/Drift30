# Drift30 아이템 아이콘 생성기 (4차 그림체).
# 실행: uv run --no-project --with resvg-py --with pillow python tools/artgen/gen_icons.py
# 결과: tools/artgen/svg/icons/*.svg → docs/images/art/v4/icons/Icon_*.png (256px) + preview_icons.png
#
# 아이콘 규칙: 128단위 정사각형, 물건은 가운데 약 100단위 안. 선은 월드 그림보다 굵게(작게 보여도 읽히게),
# 빛은 같은 왼쪽 위. 도구·막대는 왼쪽 아래→오른쪽 위 대각선으로 눕힌다.
# 설치물 4종은 월드 그림을 그대로 줄여 쓴다(가방에서 본 모양 = 땅에 놓인 모양).
import io
import math
import os
import sys

import resvg_py
from PIL import Image, ImageDraw

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from gen_svg import C, SVG_DIR, Svg, flame_d, leaf, log_d, round_leaf_d  # noqa: E402

ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
OUT = os.path.join(ROOT, "docs", "images", "art", "v4", "icons")
INK = 2.8
UNDER = (1.6, 2.2)


def icon():
    return Svg(128, 128, wobble=0.8, seed=21)


def shp(s, d, base, shade=None, light=None, tf="", **kw):
    kw.setdefault("ink", INK)
    kw.setdefault("under", UNDER)
    s.shape(d, base, shade, light, tf=tf, **kw)


def ell(cx, cy, rx, ry):
    return (f"M {cx-rx},{cy} C {cx-rx},{cy-ry*1.33:.1f} {cx+rx},{cy-ry*1.33:.1f} {cx+rx},{cy} "
            f"C {cx+rx},{cy+ry*1.33:.1f} {cx-rx},{cy+ry*1.33:.1f} {cx-rx},{cy} Z")


def stick(s, x0, y0, x1, y1, r, col=("bark", "barkS", "barkL")):
    ang = math.degrees(math.atan2(y1 - y0, x1 - x0))
    L = math.hypot(x1 - x0, y1 - y0)
    shp(s, log_d(L, r), C[col[0]], C[col[1]], C[col[2]], tf=f"translate({x0},{y0}) rotate({ang:.1f})",
        sh=(-2, -3), hl=(1.5, 2))


def lash(s, x, y, ang, w=10):
    # 막대에 감은 섬유 끈 두세 바퀴
    tf = f"translate({x},{y}) rotate({ang})"
    for dx in (-4, 0, 4):
        s.line(f"M {dx},{-w/2} L {dx+2},{w/2}", C["ink"], 4.2, tf=tf)
        s.line(f"M {dx},{-w/2} L {dx+2},{w/2}", C["rope"], 2, tf=tf)


# ---------------- 자원 ----------------

def branch():
    s = icon()
    stick(s, 22, 104, 104, 26, 6.5, ("drift", "driftS", "driftl"))
    stick(s, 62, 66, 92, 74, 4, ("drift", "driftS", "driftl"))  # 갈래
    stick(s, 46, 82, 40, 52, 3.2, ("drift", "driftS", "driftl"))
    leaf(s, 92, 74, 20, 20, 7, 3, "leafF", vein=False)
    s.save("icons/icon_branch.svg")


def stone():
    s = icon()
    shp(s, "M 22,84 C 18,62 34,40 60,36 C 88,32 108,50 108,72 C 108,94 88,104 62,104 C 40,104 26,98 22,84 Z",
        C["stone"], C["stoneS"], C["stoneL"], sh=(-10, -9), hl=(5, 5))
    s.line("M 58,52 L 66,64 L 62,74", C["ink"], 2)
    shp(s, "M 34,52 C 44,38 66,34 80,38 C 74,44 70,46 64,46 C 60,50 52,50 46,48 C 42,52 38,54 34,52 Z",
        C["leafM"], C["leafMs"], C["leafMl"], ink=2, under=(1, 1.4), sh=(-3, -3), hl=(1.5, 1.5))
    s.save("icons/icon_stone.svg")


def fiber():
    s = icon()
    for ang, L, dr in ((-128, 74, 14), (-116, 82, 8), (-104, 86, 2), (-92, 84, -6), (-80, 78, -12), (-68, 70, -18)):
        leaf(s, 64 + (ang + 98) * 0.25, 112, ang, L, 6, dr, "reed", vein=False)
    s.line("M 48,82 C 58,88 74,88 84,80", C["ink"], 7)
    s.line("M 48,82 C 58,88 74,88 84,80", C["rope"], 3.6)
    s.save("icons/icon_fiber.svg")


def berry_cluster(s, cx, cy, roasted=False):
    base, shade, light = ((C["coco"], C["cocoS"], C["fire1"]) if roasted else (C["mag"], C["magS"], C["magL"]))
    for dx, dy, r in ((-14, 4, 15), (14, 2, 14), (0, 22, 15)):
        x, y = cx + dx, cy + dy
        shp(s, ell(x, y, r, r), base, shade, light, sh=(-4, -4), hl=(2.5, 2.5))
        if roasted:
            s.line(f"M {x-6},{y-2} l 8,-5 M {x-2},{y+5} l 7,-4", C["char"], 2.2)
        else:
            s.raw(f'<circle cx="{x-5}" cy="{y-6}" r="3" fill="#ffe3ef"/>')


def berry():
    s = icon()
    s.glow(64, 70, 34, op=0.35)
    s.line("M 64,46 C 62,34 66,26 72,20", C["ink"], 5)
    s.line("M 64,46 C 62,34 66,26 72,20", C["leafFs"], 2.4)
    leaf(s, 70, 24, -20, 30, 10, 3, "leafF")
    berry_cluster(s, 64, 58)
    s.save("icons/icon_berry.svg")


def coconut():
    s = icon()
    shp(s, "M 64,22 C 94,22 110,46 108,72 C 106,96 88,108 64,108 C 40,108 22,96 20,72 C 18,46 34,22 64,22 Z",
        C["coco"], C["cocoS"], C["cocoL"], sh=(-11, -10), hl=(5, 5))
    for d in ("M 40,40 C 34,56 34,76 42,94", "M 56,30 C 52,52 52,80 58,102", "M 80,32 C 86,52 86,78 80,100"):
        s.line(d, C["cocoS"], 1.6, op=0.9)
    for x, y in ((58, 30), (68, 30), (63, 36)):  # 꼭지 둘레의 작은 눈 세 개 (얼굴처럼 안 보이게 위로)
        s.raw(f'<circle cx="{x}" cy="{y}" r="2.6" fill="{C["ink"]}"/>')
    for d in ("M 58,24 C 54,16 48,14 42,14", "M 64,22 C 64,14 66,10 70,6", "M 70,24 C 76,18 82,18 88,20"):
        s.line(d, C["ink"], 4)
        s.line(d, C["cocoL"], 1.8)
    s.save("icons/icon_coconut.svg")


def log_icon():
    s = icon()
    stick(s, 18, 96, 100, 42, 17)
    # 잘린 면 + 나이테
    tf = "translate(100,42) rotate(-33.4)"
    shp(s, "M 0,-15 C 9,-15 9,15 0,15 C -9,15 -9,-15 0,-15 Z", C["barkL"], C["bark"], None, tf=tf, ink=2.4, under=None, sh=(3, 3))
    s.line("M 0,-9 C 5,-9 5,9 0,9 C -5,9 -5,-9 0,-9", C["bark"], 1.4, tf=tf)
    s.line("M 0,-4 C 2,-4 2,4 0,4", C["bark"], 1.2, tf=tf)
    s.line("M 36,78 C 52,70 66,62 80,54 M 30,92 C 48,84 64,74 84,64", C["ink"], 1.6, op=0.8)
    leaf(s, 54, 64, -70, 22, 7, -2, "leafF", vein=False)  # 남은 새순
    s.save("icons/icon_log.svg")


# ---------------- 제작 아이템 ----------------

def rope():
    s = icon()
    # 감긴 고리 세 바퀴 + 늘어진 끝
    for r, w in ((36, 11), (25, 10)):
        s.raw(f'<ellipse cx="64" cy="62" rx="{r}" ry="{r*0.8:.1f}" fill="none" stroke="{C["ink"]}" stroke-width="{w}"/>')
        s.raw(f'<ellipse cx="64" cy="62" rx="{r}" ry="{r*0.8:.1f}" fill="none" stroke="{C["rope"]}" stroke-width="{w-4.6}"/>')
        s.raw(f'<ellipse cx="64" cy="62" rx="{r}" ry="{r*0.8:.1f}" fill="none" stroke="{C["ropeS"]}" '
              f'stroke-width="1.6" stroke-dasharray="3 5"/>')
    s.line("M 92,84 C 100,96 96,106 104,114", C["ink"], 9)
    s.line("M 92,84 C 100,96 96,106 104,114", C["rope"], 4.4)
    s.save("icons/icon_rope.svg")


def stone_axe():
    s = icon()
    stick(s, 26, 110, 92, 22, 5.5)
    shp(s, "M 70,22 C 82,14 104,18 112,34 C 116,44 112,56 104,58 C 98,48 88,44 78,46 C 70,40 66,30 70,22 Z",
        C["stone"], C["stoneS"], C["stoneL"], sh=(-6, -6), hl=(3, 3))
    s.line("M 106,30 C 112,38 112,48 106,54", C["stoneL"], 2.2)
    lash(s, 82, 36, -53)
    s.save("icons/icon_stone_axe.svg")


def pickaxe():
    # 돌 없이 만드는 곡괭이: 단단한 나무를 깎은 휜 머리를 자루에 엮었다
    s = icon()
    stick(s, 26, 112, 86, 30, 5.5)
    shp(s, "M 30,32 C 50,18 82,14 108,24 C 112,26 114,30 110,32 C 92,28 74,30 60,38 C 50,42 40,42 30,32 Z",
        C["barkL"], C["bark"], "#8a735f", sh=(-4, -5), hl=(2, 2))
    shp(s, "M 104,24 L 118,30 L 108,34 Z", C["driftl"], C["drift"], None, ink=2.2, under=(1, 1.2), sh=(-2, -2))
    shp(s, "M 34,30 L 20,40 L 30,40 Z", C["driftl"], C["drift"], None, ink=2.2, under=(1, 1.2), sh=(-2, -2))
    lash(s, 78, 36, -54)
    s.save("icons/icon_pickaxe.svg")


def water_bottle():
    # 코코넛 껍질 물통 + 섬유 끈 + 나무 마개
    s = icon()
    s.line("M 40,56 C 30,34 46,18 64,18 C 82,18 98,34 88,56", C["ink"], 7)
    s.line("M 40,56 C 30,34 46,18 64,18 C 82,18 98,34 88,56", C["rope"], 3.2)
    shp(s, "M 64,38 C 94,38 108,60 106,80 C 104,100 88,112 64,112 C 40,112 24,100 22,80 C 20,60 34,38 64,38 Z",
        C["coco"], C["cocoS"], C["cocoL"], sh=(-10, -9), hl=(5, 5))
    s.line("M 26,78 C 44,86 84,86 102,78", C["ink"], 6)
    s.line("M 26,78 C 44,86 84,86 102,78", C["rope"], 2.8)
    shp(s, "M 56,40 L 56,28 C 56,24 72,24 72,28 L 72,40 Z", C["barkL"], C["bark"], None, ink=2.4, under=(1, 1.4), sh=(-3, -2))
    shp(s, "M 82,94 C 88,88 92,96 88,100 C 86,104 80,102 82,94 Z", C["waterL"], C["water"], None,
        ink=1.8, under=None, sh=(2, 2))
    s.save("icons/icon_water_bottle.svg")


def torch():
    s = icon()
    stick(s, 30, 118, 74, 56, 5.5)
    shp(s, "M 60,62 C 62,46 84,40 94,50 C 102,58 98,72 86,76 C 74,80 60,74 60,62 Z",
        C["plume"], C["plumeS"], C["plumeL"], sh=(-4, -4), hl=(2, 2))
    s.line("M 64,56 L 90,74 M 70,48 L 96,64", C["plumeS"], 1.8)
    s.glow(80, 36, 34, C["fireGlow"], op=0.45)
    s.shape(flame_d(80, 54, 40, 52, 6), C["fire0"], None, None, ink=2.6, under=(1.2, 1.6))
    s.raw(f'<path d="{flame_d(80, 53, 28, 38, 5)}" fill="{C["fire1"]}"/>')
    s.raw(f'<path d="{flame_d(80, 52, 17, 24, 3)}" fill="{C["fire2"]}"/>')
    s.raw(f'<path d="{flame_d(80, 51, 8, 12, 2)}" fill="{C["fire3"]}"/>')
    s.save("icons/icon_torch.svg")


def bandage():
    # 돛천을 말아 만든 붕대 두루마리 + 풀린 끝 + 묶은 풀잎
    s = icon()
    shp(s, "M 52,74 C 70,82 96,92 112,100 L 106,112 C 88,104 64,96 46,90 Z",
        C["cloth"], C["clothS"], C["clothL"], sh=(-3, -4), hl=(2, 2))
    s.line("M 60,82 L 104,100", C["clothD"], 1.4, op=0.8)
    shp(s, ell(46, 60, 30, 30), C["cloth"], C["clothS"], C["clothL"], sh=(-8, -8), hl=(4, 4))
    s.raw(f'<ellipse cx="46" cy="60" rx="12" ry="12" fill="{C["clothS"]}" stroke="{C["ink"]}" stroke-width="2"/>')
    s.raw(f'<ellipse cx="46" cy="60" rx="5" ry="5" fill="{C["clothD"]}"/>')
    s.line("M 22,48 C 30,40 40,34 52,32", C["clothD"], 1.4)
    leaf(s, 70, 36, -30, 26, 8, 2, "leafF", vein=False)
    s.save("icons/icon_bandage.svg")


def roasted_berry():
    s = icon()
    stick(s, 18, 112, 110, 20, 3.2)
    berry_cluster(s, 62, 54, roasted=True)
    for x in (40, 62, 84):  # 김
        s.line(f"M {x},30 C {x-6},22 {x+6},16 {x},8", C["smoke"], 2.4, op=0.6)
    s.save("icons/icon_roasted_berry.svg")


# ---------------- 렌더링 ----------------

def render(path, zoom):
    data = resvg_py.svg_to_bytes(svg_path=path, zoom=zoom)
    return Image.open(io.BytesIO(bytes(data))).convert("RGBA")


def fit(im, size, margin):
    # 설치물 월드 그림을 아이콘 칸에 맞춰 줄인다 (그림자 타원까지 포함해 가운데 정렬)
    bbox = im.getbbox()
    im = im.crop(bbox)
    k = (size - 2 * margin) / max(im.width, im.height)
    im = im.resize((max(1, int(im.width * k)), max(1, int(im.height * k))), Image.LANCZOS)
    out = Image.new("RGBA", (size, size))
    out.alpha_composite(im, ((size - im.width) // 2, (size - im.height) // 2))
    return out


ICONS = [  # (Unity 파일 이름, 그리는 함수 또는 월드 SVG)
    ("Icon_Branch", branch), ("Icon_Stone", stone), ("Icon_Fiber", fiber), ("Icon_Berry", berry),
    ("Icon_Coconut", coconut), ("Icon_Log", log_icon), ("Icon_Rope", rope), ("Icon_StoneAxe", stone_axe),
    ("Icon_Pickaxe", pickaxe), ("Icon_WaterBottle", water_bottle), ("Icon_Torch", torch), ("Icon_Bandage", bandage),
    ("Icon_RoastedBerry", roasted_berry), ("Icon_Campfire", "obj_campfire_0.svg"), ("Icon_Shelter", "obj_shelter.svg"),
    ("Icon_RainCollector", "obj_rain_collector_full.svg"), ("Icon_RescueBeacon", "obj_beacon.svg"),
]
LABELS = {"Icon_Branch": "나뭇가지", "Icon_Stone": "돌", "Icon_Fiber": "섬유", "Icon_Berry": "열매", "Icon_Coconut": "코코넛",
          "Icon_Log": "통나무", "Icon_Rope": "밧줄", "Icon_StoneAxe": "돌도끼", "Icon_Pickaxe": "곡괭이",
          "Icon_WaterBottle": "물병", "Icon_Torch": "횃불", "Icon_Bandage": "붕대", "Icon_RoastedBerry": "구운 열매",
          "Icon_Campfire": "모닥불", "Icon_Shelter": "거처", "Icon_RainCollector": "빗물받이", "Icon_RescueBeacon": "구조 봉화"}


def main():
    os.makedirs(OUT, exist_ok=True)
    SIZE = 256
    images = []
    for name, src in ICONS:
        if callable(src):
            src()
            path = os.path.join(SVG_DIR, "icons", "icon_" + src.__name__.replace("log_icon", "log") + ".svg")
            im = fit(render(path, 2), SIZE, 10)
        else:
            im = fit(render(os.path.join(SVG_DIR, src), 1.2), SIZE, 14)
        im.save(os.path.join(OUT, name + ".png"))
        images.append((name, im))
    # 가방 칸 미리보기: 실제 게임에서 보일 크기(칸 96px)와 큰 크기(칸 160px) 두 줄
    for cell, fname in ((96, "preview_icons_small.png"), (160, "preview_icons.png")):
        cols = 9 if cell == 96 else 6
        rows = math.ceil(len(images) / cols)
        pad = 12
        sheet = Image.new("RGBA", (cols * (cell + pad) + pad, rows * (cell + pad + (0 if cell == 96 else 22)) + pad), "#141b16")
        d = ImageDraw.Draw(sheet)
        for i, (name, im) in enumerate(images):
            c, r = i % cols, i // cols
            x = pad + c * (cell + pad)
            y = pad + r * (cell + pad + (0 if cell == 96 else 22))
            d.rounded_rectangle([x, y, x + cell, y + cell], radius=cell // 8, fill="#24302a", outline="#3b4a40", width=3)
            icon_im = im.resize((int(cell * 0.86), int(cell * 0.86)), Image.LANCZOS)
            sheet.alpha_composite(icon_im, (x + (cell - icon_im.width) // 2, y + (cell - icon_im.height) // 2))
            if cell != 96:
                try:
                    from PIL import ImageFont
                    font = ImageFont.truetype("malgun.ttf", 16)
                except OSError:
                    font = None
                d.text((x + 4, y + cell + 2), LABELS[name], fill="#c9c2ae", font=font)
        sheet.save(os.path.join(os.path.dirname(OUT), fname))
    print("icons ->", OUT)


if __name__ == "__main__":
    main()
