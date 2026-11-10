# SVG 손그림 시안을 PNG로 굽는다.
# 실행: uv run --no-project --with resvg-py --with pillow python tools/artgen/render_svg.py
# 결과: docs/images/art/v4/<이름>.png(투명 배경, 2배) + preview.png(어두운 풀밭 위에 나란히)
import io
import os
import sys

import resvg_py
from PIL import Image

HERE = os.path.dirname(os.path.abspath(__file__))
ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
SRC = os.path.join(HERE, "svg")
OUT = os.path.join(ROOT, "docs", "images", "art", "v4")
ZOOM = 2


def render(path, zoom=ZOOM, background=None):
    data = resvg_py.svg_to_bytes(svg_path=path, zoom=zoom, background=background)
    return Image.open(io.BytesIO(bytes(data))).convert("RGBA")


def main():
    os.makedirs(OUT, exist_ok=True)
    names = sorted(f for f in os.listdir(SRC) if f.endswith(".svg"))
    if len(sys.argv) > 1:
        names = [n for n in names if any(a in n for a in sys.argv[1:])]
    images = []
    for n in names:
        im = render(os.path.join(SRC, n))
        im.save(os.path.join(OUT, n[:-4] + ".png"))
        images.append(im)
    if not images:
        return
    pad = 40
    w = sum(i.width for i in images) + pad * (len(images) + 1)
    h = max(i.height for i in images) + pad * 2
    bg = Image.new("RGBA", (w, h), (0x1F, 0x2E, 0x21, 255))
    x = pad
    for im in images:
        bg.alpha_composite(im, (x, h - pad - im.height))
        x += im.width + pad
    bg.save(os.path.join(OUT, "preview.png"))
    if not sys.argv[1:]:
        scene()
    print("done", names)


def scene():
    # 게임 화면 느낌의 배치 미리보기 (바닥은 임시 단색 + 얼룩, 바닥 타일은 아직 없음)
    import random
    from PIL import ImageDraw, ImageFilter
    W, H = 1920, 1080
    bg = Image.new("RGBA", (W, H), (0x1F, 0x2E, 0x21, 255))
    sand = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    d = ImageDraw.Draw(sand)
    d.polygon([(0, 0), (W, 0), (W, 250), (1300, 300), (800, 270), (300, 330), (0, 300)], fill=(0x6B, 0x63, 0x4C, 255))
    d.polygon([(0, 0), (W, 0), (W, 120), (1200, 150), (600, 120), (0, 160)], fill=(0x14, 0x34, 0x3C, 255))
    bg.alpha_composite(sand.filter(ImageFilter.GaussianBlur(3)))
    r = random.Random(3)
    blot = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    bd = ImageDraw.Draw(blot)
    for _ in range(14):
        x, y = r.randrange(W), r.randrange(330, H)
        bd.ellipse([x, y, x + r.randint(80, 220), y + r.randint(30, 70)], fill=(0x1B, 0x29, 0x1E, 255))
    bg.alpha_composite(blot.filter(ImageFilter.GaussianBlur(30)))
    items = [("res_palm", 1250, 560), ("res_driftwood", 330, 300), ("res_tree", 40, 620), ("res_tree", 1500, 760),
             ("res_reeds", 640, 760), ("res_berry_vine", 1000, 960), ("res_boulder", 1180, 760),
             ("res_tree_stump", 300, 950), ("char_player", 860, 600)]
    cache = {}
    placed = []
    for n, x, bottom in items:
        if n not in cache:
            cache[n] = render(os.path.join(SRC, n + ".svg"), zoom=1.4)
        im = cache[n]
        placed.append((bottom, im, x))
    for bottom, im, x in sorted(placed, key=lambda p: p[0]):
        bg.alpha_composite(im, (x, bottom - im.height))
    bg.convert("RGB").save(os.path.join(OUT, "preview_scene.png"))


if __name__ == "__main__":
    main()
