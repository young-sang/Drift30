# Drift30 UI 그림 생성기 (4차 그림체).
# 실행: uv run --no-project --with resvg-py --with pillow python tools/artgen/gen_ui.py
# 결과: docs/images/art/v4/ui/*.png (2배 해상도) + preview_ui_hud.png (게임 화면 목업) + preview_ui_parts.png
#
# 컨셉: 표류자가 주운 나무판·돛천으로 만든 도구. 어두운 나무 틀(밧줄로 묶은 모서리) 안에 더 어두운 판.
# 게임 화면보다 어둡고 채도가 낮아야 그림을 가리지 않는다. 강조(선택·가능)만 자홍.
# 9-slice: 이름 뒤 border 값(2배 픽셀 기준)을 Unity Sprite Editor의 Border에 넣는다 → UI_BORDERS 표.
import io
import os
import sys

import resvg_py
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from gen_svg import C, SVG_DIR, Svg, flame_d, round_leaf_d  # noqa: E402

ROOT = os.path.abspath(os.path.join(HERE, "..", ".."))
V4 = os.path.join(ROOT, "docs", "images", "art", "v4")
OUT = os.path.join(V4, "ui")
Z = 2  # 렌더 배율

U = {
    "plate": "#161d19", "plateL": "#1d2620", "slot": "#0f1512", "slotRim": "#2b231d",
    "wood": "#4a3a2e", "woodS": "#30251e", "woodL": "#6a5545",
    "dim": "#2f3330", "dimS": "#222523", "dimL": "#3c403c",
    "text": "#e6dcc6", "textDim": "#857e70", "warn": "#e0707a",
    "hp": "#d8434f", "food": "#e08a3a", "water": "#4fb3c0", "temp": "#f0c04a",
}
UI_BORDERS = {}  # 이름 → (왼, 아래, 오른, 위) px


def rrect(x, y, w, h, r):
    return (f"M {x+r},{y} L {x+w-r},{y} Q {x+w},{y} {x+w},{y+r} L {x+w},{y+h-r} Q {x+w},{y+h} {x+w-r},{y+h} "
            f"L {x+r},{y+h} Q {x},{y+h} {x},{y+h-r} L {x},{y+r} Q {x},{y} {x+r},{y} Z")


def new(w, h):
    return Svg(w, h, wobble=0.6, seed=31)


def rope_x(s, x, y, k=1.0):
    d = f"M {x-5*k},{y-5*k} L {x+5*k},{y+5*k} M {x+5*k},{y-5*k} L {x-5*k},{y+5*k}"
    s.line(d, C["ink"], 4.6 * k)
    s.line(d, C["rope"], 2.2 * k)


def save(s, name, border=None):
    path = s.save(f"ui/{name}.svg")
    data = resvg_py.svg_to_bytes(svg_path=path, zoom=Z)
    im = Image.open(io.BytesIO(bytes(data))).convert("RGBA")
    os.makedirs(OUT, exist_ok=True)
    im.save(os.path.join(OUT, name + ".png"))
    if border is not None:
        UI_BORDERS[name] = tuple(b * Z for b in border)
    return im


# ---------------- 창·칸·줄 ----------------

def panel():
    # 96×96, 테두리 24단위: 나무 틀 + 밧줄 모서리 + 어두운 판
    s = new(96, 96)
    s.shape(rrect(3, 3, 88, 88, 10), U["wood"], U["woodS"], U["woodL"], ink=2.6, under=(1.4, 2), sh=(-5, -5), hl=(2.5, 2.5))
    for d in ("M 22,9 L 74,9", "M 22,85 L 74,85", "M 9,24 L 9,72", "M 85,24 L 85,72"):  # 나뭇결 (늘어나는 방향)
        s.line(d, U["woodS"], 1.4, op=0.9)
    s.shape(rrect(15, 15, 64, 64, 5), U["plate"], None, None, ink=2.2, under=None)
    s.line("M 18,20 L 18,74 M 20,18 L 74,18", "#0c110e", 3, op=0.9)  # 판 안쪽 그늘(왼쪽 위)
    for x, y in ((10, 10), (84, 10), (10, 84), (84, 84)):
        rope_x(s, x, y)
    return save(s, "ui_panel", (24, 24, 24, 24))


def slot(selected=False):
    s = new(64, 64)
    if selected:
        s.glow(32, 32, 26, C["glow"], op=0.35)
    rim = (C["mag"], C["magS"], C["magL"]) if selected else (U["slotRim"], "#1d1814", "#3a3028")
    s.shape(rrect(4, 4, 56, 56, 8), *rim, ink=2.4, under=(1, 1.4), sh=(-3, -3), hl=(1.5, 1.5))
    s.shape(rrect(9, 9, 46, 46, 5), U["slot"], None, None, ink=1.8, under=None)
    s.line("M 12,14 L 12,50 M 14,12 L 50,12", "#070b09", 3, op=0.9)
    s.line("M 52,16 L 52,52 L 16,52", U["plateL"], 1.4, op=0.9)
    return save(s, "ui_slot_selected" if selected else "ui_slot", (16, 16, 16, 16))


def row(enabled=True):
    # 제작 목록 한 줄: 나무 판자. 못 만들면 빛바랜 회색 판자
    s = new(220, 44)
    col = (U["wood"], U["woodS"], U["woodL"]) if enabled else (U["dim"], U["dimS"], U["dimL"])
    s.shape(rrect(3, 3, 214, 38, 7), *col, ink=2.2, under=(1, 1.6), sh=(-4, -4), hl=(2, 2))
    for d in ("M 22,13 L 198,13", "M 22,31 L 198,31", "M 40,22 L 180,22"):
        s.line(d, col[1], 1.2, op=0.8)
    for x in (11, 209):  # 판자 못
        s.raw(f'<circle cx="{x}" cy="22" r="2.6" fill="{C["stone"]}" stroke="{C["ink"]}" stroke-width="1.4"/>')
    return save(s, "ui_row" if enabled else "ui_row_disabled", (18, 14, 18, 14))


def button(state="normal"):
    # 돛천 단추: 바늘땀 테두리. hover는 밝게 + 자홍 바늘땀, disabled는 어둡게
    s = new(120, 44)
    base = {"normal": (C["cloth"], C["clothS"], C["clothL"]), "hover": (C["clothL"], C["cloth"], "#fffaf0"),
            "disabled": ("#6e695e", "#57534a", "#7d786c")}[state]
    s.shape(rrect(3, 3, 114, 38, 9), *base, ink=2.4, under=(1.2, 1.8), sh=(-4, -4), hl=(2, 2))
    stitch = C["mag"] if state == "hover" else (C["clothD"] if state == "normal" else "#4a463f")
    s.raw(f'<path d="{rrect(9, 9, 102, 26, 5)}" fill="none" stroke="{stitch}" stroke-width="1.6" stroke-dasharray="4 3"/>')
    return save(s, f"ui_button_{state}", (16, 14, 16, 14))


def tooltip():
    s = new(80, 44)
    s.shape(rrect(3, 3, 74, 38, 8), "#202a24", "#161d19", None, ink=2.2, under=(1, 1.4), sh=(-3, -3))
    s.line("M 14,9 L 66,9", "#2f3b33", 1.4)
    return save(s, "ui_tooltip", (14, 12, 14, 12))


# ---------------- 바 ----------------

def bar_frame():
    # 막대 틀: 둥근 나무 홈 + 양 끝 밧줄. 안쪽(채움 자리)은 x 14~146, y 8~20
    s = new(160, 28)
    s.shape(rrect(3, 3, 154, 22, 11), U["wood"], U["woodS"], U["woodL"], ink=2.4, under=(1, 1.6), sh=(-3, -3), hl=(1.5, 1.5))
    s.shape(rrect(12, 8, 136, 12, 6), "#0c110e", None, None, ink=1.6, under=None)
    for x in (8, 152):
        s.line(f"M {x-2},5 L {x+2},23 M {x+2},5 L {x-2},23", C["ink"], 4)
        s.line(f"M {x-2},5 L {x+2},23 M {x+2},5 L {x-2},23", C["rope"], 1.8)
    return save(s, "ui_bar_frame", (18, 10, 18, 10))


def bar_fill():
    # 흰 채움(Image.color로 수치별 색을 입힌다). 위쪽 밝은 줄 + 아래 그늘
    s = new(64, 12)
    s.raw(f'<path d="{rrect(0, 0, 64, 12, 6)}" fill="#e8e8e8"/>')
    s.raw(f'<path d="M 6,3 L 58,3" stroke="#ffffff" stroke-width="2" stroke-linecap="round"/>')
    s.raw(f'<path d="M 4,10 L 60,10" stroke="#a8a8a8" stroke-width="2" stroke-linecap="round"/>')
    return save(s, "ui_bar_fill", (6, 0, 6, 0))


def stat_icons():
    def one(name, draw):
        s = new(40, 40)
        draw(s)
        save(s, name)

    one("ui_stat_health", lambda s: s.shape(
        "M 20,34 C 10,26 4,20 4,13 C 4,7 9,4 13,4 C 16,4 19,6 20,9 C 21,6 24,4 27,4 C 31,4 36,7 36,13 C 36,20 30,26 20,34 Z",
        U["hp"], "#9c2a34", "#f07a84", ink=2.2, under=(1, 1.4), sh=(-3, -3), hl=(1.5, 1.5)))
    one("ui_stat_hunger", lambda s: (
        s.shape("M 20,10 C 32,10 36,20 34,27 C 32,34 26,36 20,36 C 14,36 8,34 6,27 C 4,20 8,10 20,10 Z",
                U["food"], "#a85a22", "#f4b070", ink=2.2, under=(1, 1.4), sh=(-3, -3), hl=(1.5, 1.5)),
        s.line("M 20,11 C 20,7 22,5 24,3", C["ink"], 3.4), s.line("M 20,11 C 20,7 22,5 24,3", C["barkL"], 1.4),
        s.shape("M 23,6 C 28,2 34,4 34,8 C 30,10 26,9 23,6 Z", C["leafF"], C["leafFs"], None, ink=1.6, under=None, sh=(-1, -1))))
    one("ui_stat_thirst", lambda s: s.shape(
        "M 20,3 C 26,12 33,19 33,26 C 33,33 27,37 20,37 C 13,37 7,33 7,26 C 7,19 14,12 20,3 Z",
        U["water"], "#2a7a86", "#9ad8e0", ink=2.2, under=(1, 1.4), sh=(-3, -3), hl=(1.5, 1.5)))

    def temp(s):
        s.shape(flame_d(20, 34, 26, 32, 2), U["temp"], "#c08a1e", "#fff0a8", ink=2.2, under=(1, 1.4), sh=(-3, -2), hl=(1.5, 1.5))
        s.raw(f'<path d="{flame_d(20, 33, 12, 15, 1)}" fill="#fff3c0"/>')
    one("ui_stat_temp", temp)


def key_badge():
    # E 키: 돌 키캡 위에 글자를 선으로 새긴다(글꼴 없이도 같은 모양)
    s = new(40, 40)
    s.shape(rrect(3, 3, 34, 34, 8), C["stoneL"], C["stone"], "#a6b0a8", ink=2.4, under=(1, 1.8), sh=(-3, -4), hl=(1.5, 1.5))
    s.line("M 25,12 L 15,12 L 15,28 L 25,28 M 15,20 L 23,20", C["ink"], 3.6)
    return save(s, "ui_key_e")


# ---------------- 미리보기 ----------------

def nine(img, w, h, border, scale=1.0):
    # 9-slice 그리기 (미리보기용). border = (왼, 아래, 오른, 위) px, scale은 테두리 표시 배율
    l, b, r, t = border
    W, H = img.size
    L, B, R, Tt = (int(v * scale) for v in border)
    out = Image.new("RGBA", (w, h))
    xs_src = [0, l, W - r, W]
    ys_src = [0, t, H - b, H]
    xs_dst = [0, L, w - R, w]
    ys_dst = [0, Tt, h - B, h]
    for i in range(3):
        for j in range(3):
            box = (xs_src[i], ys_src[j], xs_src[i + 1], ys_src[j + 1])
            dw, dh = xs_dst[i + 1] - xs_dst[i], ys_dst[j + 1] - ys_dst[j]
            if dw <= 0 or dh <= 0 or box[2] <= box[0] or box[3] <= box[1]:
                continue
            out.alpha_composite(img.crop(box).resize((dw, dh), Image.LANCZOS), (xs_dst[i], ys_dst[j]))
    return out


def ui(name):
    return Image.open(os.path.join(OUT, name + ".png")).convert("RGBA")


def icon(name, size):
    return Image.open(os.path.join(V4, "icons", name + ".png")).convert("RGBA").resize((size, size), Image.LANCZOS)


def font(size, bold=False):
    for f in (("malgunbd.ttf" if bold else "malgun.ttf"), "malgun.ttf"):
        try:
            return ImageFont.truetype(f, size)
        except OSError:
            pass
    return ImageFont.load_default()


def text(d, xy, s, size, fill=None, bold=False, anchor="la", stroke=True):
    d.text(xy, s, font=font(size, bold), fill=fill or U["text"], anchor=anchor,
           stroke_width=3 if stroke else 0, stroke_fill="#0b0f0c")


def tint(img, hexcol):
    r, g, b = (int(hexcol[i:i + 2], 16) for i in (1, 3, 5))
    px = img.split()
    rgb = Image.merge("RGB", px[:3])
    rgb = Image.eval(rgb, lambda v: v)
    tinted = Image.merge("RGB", [p.point(lambda v, c=c: v * c // 255) for p, c in zip(rgb.split(), (r, g, b))])
    out = tinted.convert("RGBA")
    out.putalpha(px[3])
    return out


def hud_mock():
    bg = Image.open(os.path.join(V4, "preview_camp_day.png")).convert("RGBA")
    # 창이 열린 동안 바깥을 살짝 어둡게 (게임은 계속 흐른다). HUD 바는 그 위에 밝게 남긴다
    bg.alpha_composite(Image.new("RGBA", bg.size, (6, 10, 8, 110)))
    d = ImageDraw.Draw(bg)

    # 왼쪽 위 생존 바
    stats = [("ui_stat_health", "체력", 0.82, U["hp"]), ("ui_stat_hunger", "배고픔", 0.55, U["food"]),
             ("ui_stat_thirst", "갈증", 0.28, U["water"]), ("ui_stat_temp", "체온", 1.0, U["temp"])]
    for i, (ic, label, v, col) in enumerate(stats):
        y = 24 + i * 58
        frame = nine(ui("ui_bar_frame"), 340, 52, UI_BORDERS["ui_bar_frame"], 0.9)
        bg.alpha_composite(frame, (76, y))
        fw = int((340 - 2 * 26) * v)
        if fw > 8:
            fill = tint(nine(ui("ui_bar_fill"), fw, 22, UI_BORDERS["ui_bar_fill"]), col)
            bg.alpha_composite(fill, (76 + 25, y + 15))
        bg.alpha_composite(ui(ic).resize((52, 52), Image.LANCZOS), (18, y))

    # 가방 창
    px, py, pw, ph = 330, 250, 560, 620
    bg.alpha_composite(nine(ui("ui_panel"), pw, ph, UI_BORDERS["ui_panel"], 1.0), (px, py))
    text(d, (px + pw // 2, py + 62), "가방", 34, bold=True, anchor="mm")
    items = [("Icon_Rope", 3), ("Icon_StoneAxe", 0), ("Icon_Pickaxe", 0), ("Icon_WaterBottle", 0),
             ("Icon_Log", 2), ("Icon_Torch", 0), ("Icon_Fiber", 4), ("Icon_Branch", 7),
             ("Icon_Stone", 2), ("Icon_Berry", 4), (None, 0), (None, 0)]
    cell = 112
    for k, (it, n) in enumerate(items):
        c, r = k % 4, k // 4
        x, y = px + 56 + c * (cell + 6), py + 100 + r * (cell + 6)
        name = "ui_slot_selected" if k == 9 else "ui_slot"
        bg.alpha_composite(nine(ui(name), cell, cell, UI_BORDERS[name], 1.0), (x, y))
        if it:
            bg.alpha_composite(icon(it, 92), (x + 10, y + 8))
        if n:
            text(d, (x + cell - 12, y + cell - 8), str(n), 26, bold=True, anchor="rb")
    # 설명 상자
    tx, ty, tw, th = px + 40, py + ph - 120, pw - 80, 84
    bg.alpha_composite(nine(ui("ui_tooltip"), tw, th, UI_BORDERS["ui_tooltip"], 1.0), (tx, ty))
    text(d, (tx + 22, ty + 18), "열매 ×4", 24, bold=True)
    text(d, (tx + 22, ty + 50), "클릭해서 먹기 · 배고픔 +12", 21, fill=U["textDim"], stroke=False)

    # 제작 창
    cx, cy, cw, ch = 920, 120, 720, 840
    bg.alpha_composite(nine(ui("ui_panel"), cw, ch, UI_BORDERS["ui_panel"], 1.0), (cx, cy))
    text(d, (cx + 56, cy + 62), "제작", 34, bold=True, anchor="lm")
    recipes = [("Icon_Rope", "밧줄", [("Icon_Fiber", 4, 3)]),
               ("Icon_StoneAxe", "돌도끼", [("Icon_Branch", 7, 2), ("Icon_Stone", 2, 2), ("Icon_Fiber", 4, 1)]),
               ("Icon_WaterBottle", "물병", [("Icon_Coconut", 0, 1), ("Icon_Fiber", 4, 1)]),
               ("Icon_Torch", "횃불", [("Icon_Branch", 7, 2), ("Icon_Fiber", 4, 1)]),
               ("Icon_Bandage", "붕대", [("Icon_Fiber", 4, 3)]),
               ("Icon_Campfire", "모닥불", [("Icon_Branch", 7, 5), ("Icon_Stone", 2, 5)]),
               ("Icon_RoastedBerry", "구운 열매", [("Icon_Berry", 4, 2)]),
               ("Icon_RainCollector", "빗물받이", [("Icon_Log", 2, 2), ("Icon_Fiber", 4, 4)]),
               ("Icon_Shelter", "거처", [("Icon_Log", 2, 4), ("Icon_Branch", 7, 6), ("Icon_Rope", 3, 2)]),
               ("Icon_RescueBeacon", "구조 봉화", [("Icon_Log", 2, 10), ("Icon_Branch", 7, 10), ("Icon_Rope", 3, 3)])]
    rh = 64
    for k, (ic, nm, mats) in enumerate(recipes):
        ok = all(have >= need for _, have, need in mats) and nm != "구운 열매"
        y = cy + 100 + k * (rh + 6)
        rn = "ui_row" if ok else "ui_row_disabled"
        bg.alpha_composite(nine(ui(rn), cw - 80, rh, UI_BORDERS[rn], 1.0), (cx + 40, y))
        ii = icon(ic, 54)
        if not ok:
            ii.putalpha(ii.split()[3].point(lambda a: a * 55 // 100))
        bg.alpha_composite(ii, (cx + 56, y + 5))
        text(d, (cx + 122, y + rh // 2), nm, 25, bold=True, anchor="lm", fill=U["text"] if ok else U["textDim"])
        mx = cx + 260
        for mi, have, need in mats:
            bg.alpha_composite(icon(mi, 32), (mx, y + 16))
            text(d, (mx + 36, y + rh // 2), f"{have}/{need}", 20, anchor="lm",
                 fill=(U["text"] if have >= need else U["warn"]), stroke=False)
            mx += 92
        if nm == "구운 열매":
            text(d, (cx + cw - 196, y + rh // 2), "모닥불 근처", 18, anchor="rm", fill=C["fire2"], stroke=False)
        bn = "ui_button_hover" if k == 1 else ("ui_button_normal" if ok else "ui_button_disabled")
        bx, bw = cx + cw - 180, 132
        bg.alpha_composite(nine(ui(bn), bw, 50, UI_BORDERS[bn], 0.7), (bx, y + 7))
        text(d, (bx + bw // 2, y + 32), "만들기", 20, bold=True, anchor="mm",
             fill="#2a231c" if ok or k == 1 else "#4a463f", stroke=False)

    # E 안내 (빗물받이 근처 — 창 바깥 예시)
    kb = ui("ui_key_e").resize((56, 56), Image.LANCZOS)
    bg.alpha_composite(kb, (600, 860))
    text(d, (666, 888), "마시기", 26, bold=True, anchor="lm")
    bg.convert("RGB").save(os.path.join(V4, "preview_ui_hud.png"))


def parts_sheet():
    names = ["ui_panel", "ui_slot", "ui_slot_selected", "ui_row", "ui_row_disabled", "ui_button_normal",
             "ui_button_hover", "ui_button_disabled", "ui_tooltip", "ui_bar_frame", "ui_bar_fill",
             "ui_stat_health", "ui_stat_hunger", "ui_stat_thirst", "ui_stat_temp", "ui_key_e"]
    ims = [ui(n) for n in names]
    pad = 24
    w = 1400
    x, y, line_h = pad, pad, 0
    pos = []
    for im in ims:
        if x + im.width > w - pad:
            x, y = pad, y + line_h + pad
            line_h = 0
        pos.append((x, y))
        x += im.width + pad
        line_h = max(line_h, im.height)
    sheet = Image.new("RGBA", (w, y + line_h + pad), "#2a3a2e")
    for im, p in zip(ims, pos):
        sheet.alpha_composite(im, p)
    sheet.save(os.path.join(V4, "preview_ui_parts.png"))


def main():
    panel()
    slot(False)
    slot(True)
    row(True)
    row(False)
    for st in ("normal", "hover", "disabled"):
        button(st)
    tooltip()
    bar_frame()
    bar_fill()
    stat_icons()
    key_badge()
    with open(os.path.join(OUT, "borders.txt"), "w", encoding="utf-8") as f:
        f.write("# 9-slice 테두리 (px, 2배 해상도 PNG 기준) — Unity Sprite Editor Border: L B R T\n")
        for k, v in UI_BORDERS.items():
            f.write(f"{k}: {v[0]} {v[1]} {v[2]} {v[3]}\n")
    parts_sheet()
    hud_mock()
    print("ui ->", OUT)


if __name__ == "__main__":
    main()
