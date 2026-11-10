# Drift30 32px 아트 시안 생성기 (2차: 어두운 녹색 + 굵고 거친 손그림 외곽선).
# 실행: uv run --no-project --with pillow python tools/artgen/gen_samples.py
# 결과: docs/images/art/v2/ 아래 개별 스프라이트(원본 크기)와 장면 미리보기(확대).
# 그림을 코드로 찍는 이유: 팔레트를 한곳에서 바꾸면 전체 그림이 같이 바뀌고, 다시 뽑아도 똑같이 나온다.
import math
import os
import random

from PIL import Image, ImageDraw

from palette import P

ROOT = os.path.abspath(os.path.join(os.path.dirname(__file__), "..", ".."))
OUT = os.path.join(ROOT, "docs", "images", "art", "v2")
T = 32  # 한 칸 픽셀 크기


class Canvas:
    def __init__(self, w, h):
        self.w, self.h = w, h
        self.im = Image.new("RGBA", (w, h), P["clear"])
        self.d = ImageDraw.Draw(self.im)

    def px(self, x, y, c, wrap=False):
        x, y = int(round(x)), int(round(y))
        if wrap:
            x %= self.w
            y %= self.h
        if 0 <= x < self.w and 0 <= y < self.h:
            self.im.putpixel((x, y), c)

    def get(self, x, y):
        if 0 <= x < self.w and 0 <= y < self.h:
            return self.im.getpixel((x, y))
        return P["clear"]

    def jell(self, cx, cy, rx, ry, c, ph=(0, 0), amp=0.0, only=None):
        # 가장자리가 울퉁불퉁한 타원. amp=0이면 보통 타원. only가 있으면 그 색 위에만 칠한다.
        if rx <= 0 or ry <= 0:
            return
        for y in range(int(cy - ry * (1 + amp)) - 1, int(cy + ry * (1 + amp)) + 2):
            for x in range(int(cx - rx * (1 + amp)) - 1, int(cx + rx * (1 + amp)) + 2):
                dx = (x + 0.5 - cx) / rx
                dy = (y + 0.5 - cy) / ry
                th = math.atan2(dy, dx)
                m = 1 + amp * (0.6 * math.sin(3 * th + ph[0]) + 0.4 * math.sin(5 * th + ph[1]))
                if dx * dx + dy * dy <= m * m:
                    if only is not None and self.get(x, y)[:3] not in only:
                        continue
                    self.px(x, y, c)

    def rblob(self, cx, cy, rx, ry, dark, base, light, seed=0, amp=0.1, ink=1.6):
        # 둥근 덩어리 3단 음영. 먼저 굵은 잉크를 깔아 겹친 덩어리 사이에도 두꺼운 선이 남게 한다.
        r = random.Random(seed)
        ph = (r.random() * 6.28, r.random() * 6.28)
        if ink:
            self.jell(cx, cy, rx + ink, ry + ink, P["ink"], ph, amp)
        self.jell(cx, cy, rx, ry, dark, ph, amp)
        self.jell(cx - 1.0, cy - 1.3, rx - 1.6, ry - 1.6, base, ph, amp)
        self.jell(cx - 2.2, cy - 2.8, rx * 0.42, ry * 0.36, light, ph, amp * 0.5)

    def poly(self, pts, c):
        self.d.polygon(pts, fill=c)

    def line(self, pts, c, w=1):
        self.d.line(pts, fill=c, width=w)

    def hatch(self, targets, c, spacing=4, seed=0, density=0.7):
        # 그늘에 "/" 방향 빗금. 굶지마식 손그림 질감.
        tset = {P[k][:3] for k in targets}
        r = random.Random(seed)
        skip = {}
        for y in range(self.h):
            for x in range(self.w):
                if self.get(x, y)[:3] not in tset or (x + y) % spacing:
                    continue
                key = (x + y) // spacing
                if key not in skip:
                    skip[key] = r.random() > density
                if not skip[key] and (y + key) % 7 != 0:  # 획을 군데군데 끊는다
                    self.px(x, y, c)

    def rough_outline(self, seed=0, extra=0.45):
        # 1px 바깥선 + 곳곳 2px. 아래쪽은 늘 2px(무게감). 굵기가 들쭉날쭉해야 손그림처럼 보인다.
        ink = P["ink"]
        r = random.Random(seed)
        p1, p2 = r.random() * 6.28, r.random() * 6.28
        for ring in (1, 2):
            src = self.im.copy()
            for y in range(self.h):
                for x in range(self.w):
                    if src.getpixel((x, y))[3]:
                        continue
                    hit = False
                    below = False
                    for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                        nx, ny = x + dx, y + dy
                        if 0 <= nx < self.w and 0 <= ny < self.h and src.getpixel((nx, ny))[3]:
                            hit = True
                            below = below or dy == -1
                    if not hit:
                        continue
                    if ring == 1:
                        self.im.putpixel((x, y), ink)
                    else:
                        n = 0.5 + 0.25 * math.sin(x * 0.55 + p1) + 0.25 * math.sin(y * 0.7 + p2)
                        if below or n < extra:
                            self.im.putpixel((x, y), ink)

    def save(self, name):
        os.makedirs(OUT, exist_ok=True)
        self.im.save(os.path.join(OUT, name))
        return self.im


def blotches(c, r, color, count, size):
    # 감아 찍는 불규칙 얼룩. 타일마다 위치가 달라 반복 무늬가 덜 보인다.
    for _ in range(count):
        x, y = r.randrange(T), r.randrange(T)
        for _ in range(size):
            x += r.choice((-1, 0, 1))
            y += r.choice((-1, 0, 0, 1))
            c.px(x, y, color, wrap=True)
            c.px(x + 1, y, color, wrap=True)


# ---------- 바닥 타일 ----------

def tile_grass(seed):
    c = Canvas(T, T)
    r = random.Random(seed)
    c.d.rectangle([0, 0, T, T], fill=P["leaf1"])
    blotches(c, r, P["leaf0"], 3, 10)
    blotches(c, r, P["leaf2"], 2, 6)
    for _ in range(r.randint(3, 4)):  # 풀 다발
        bx, by = r.randrange(T), r.randrange(T)
        for _ in range(r.randint(3, 5)):
            x = bx + r.randint(-2, 2)
            h = r.choice((2, 3, 4))
            lean = r.choice((-1, 0, 1))
            c.px(x, by + 1, P["ink2"], wrap=True)  # 밑동 그늘
            for i in range(h):
                c.px(x + (lean if i >= h - 1 else 0), by - i, P["leaf3"], wrap=True)
            c.px(x + lean, by - h, P["leaf4"], wrap=True)
    if r.random() < 0.3:
        c.px(r.randrange(T), r.randrange(T), P["mag2"], wrap=True)
    return c.save(f"tile_grass_{seed}.png")


def tile_sand(seed=2):
    c = Canvas(T, T)
    r = random.Random(seed)
    c.d.rectangle([0, 0, T, T], fill=P["sand2"])
    blotches(c, r, P["sand1"], 3, 8)
    for _ in range(20):
        c.px(r.randrange(T), r.randrange(T), P["sand3"], wrap=True)
    for _ in range(2):  # 조약돌
        x, y = r.randrange(T), r.randrange(T)
        c.px(x, y, P["stone2"], wrap=True)
        c.px(x + 1, y, P["stone3"], wrap=True)
        c.px(x, y + 1, P["sand0"], wrap=True)
        c.px(x + 1, y + 1, P["sand0"], wrap=True)
    return c.save("tile_sand.png")


def tile_sea(seed=3):
    c = Canvas(T, T)
    r = random.Random(seed)
    c.d.rectangle([0, 0, T, T], fill=P["sea1"])
    blotches(c, r, P["sea0"], 3, 10)
    for _ in range(4):  # 물결: 둥글게 휜 짧은 획
        x, y = r.randrange(T), r.randrange(T)
        w = r.choice((5, 6, 7))
        for i in range(w):
            dy = -1 if 0 < i < w - 1 else 0
            c.px(x + i, y + dy, P["sea3"], wrap=True)
        c.px(x + w // 2, y - 1, P["sea4"], wrap=True)
    return c.save("tile_sea.png")


# ---------- 자원 오브젝트 ----------

def gnarled_tree():
    # 통나무: 뒤틀린 고목. 48×80
    c = Canvas(48, 80)
    for i in range(48):  # 줄기
        t = i / 47
        y = 77 - i
        x = 24 + 3.5 * math.sin(t * 3.4)
        rad = 6.5 - 3.5 * t
        c.jell(x + 0.9, y, rad + 0.6, 1.4, P["wood0"])
        c.jell(x - 0.8, y, rad - 0.9, 1.4, P["wood1"])
        if i % 6 < 2:
            c.px(x - rad * 0.45, y, P["wood2"])
    c.poly([(12, 77), (19, 68), (22, 77)], P["wood1"])  # 뿌리
    c.poly([(36, 77), (29, 67), (27, 77)], P["wood0"])
    c.poly([(19, 77), (23, 72), (25, 77)], P["wood1"])
    c.hatch(["wood0"], P["ink2"], 3, seed=11)
    # 잎: 뒤(깊은 그늘) → 앞
    for i, (cx, cy, rx, ry) in enumerate(((10, 30, 8, 7), (38, 28, 8, 8), (24, 13, 12, 10))):
        c.rblob(cx, cy, rx, ry, P["plum0"], P["leaf1"], P["leaf2"], seed=i)
    for i, (cx, cy, rx, ry) in enumerate(((15, 23, 11, 9), (34, 21, 11, 9), (24, 33, 14, 9), (9, 39, 6, 5), (39, 38, 6, 5))):
        c.rblob(cx, cy, rx, ry, P["leaf1"], P["leaf3"], P["leaf4"], seed=10 + i)
    c.hatch(["leaf1"], P["ink2"], 4, seed=12, density=0.6)
    # 처진 잎끝
    for x in (6, 12, 18, 24, 30, 36, 42):
        y = 43 if x in (6, 42) else 44
        c.poly([(x - 3, y - 3), (x + 2, y - 3), (x, y + 3)], P["leaf1"])
    # 빛나는 버섯 (자홍 강조)
    for mx, my in ((19, 63), (22, 59), (29, 66)):
        c.px(mx, my + 1, P["mag4"])
        c.jell(mx + 0.5, my, 2, 1.2, P["mag2"])
        c.px(mx, my - 1, P["mag3"])
    c.rough_outline(seed=1)
    return c.save("res_tree.png")


def tree_stump():
    c = Canvas(48, 40)
    for i in range(16):
        y = 37 - i
        c.jell(24.9, y, 8.1, 1.4, P["wood0"])
        c.jell(23.2, y, 6.6, 1.4, P["wood1"])
    c.poly([(11, 37), (18, 29), (21, 37)], P["wood1"])
    c.poly([(37, 37), (30, 29), (27, 37)], P["wood0"])
    c.hatch(["wood0"], P["ink2"], 3, seed=21)
    c.jell(24, 21, 7.5, 3.2, P["wood3"])  # 잘린 면 + 나이테
    c.jell(24, 21, 5, 2, P["wood2"])
    c.jell(24, 21, 2.5, 1, P["wood3"])
    c.px(20, 20, P["drift3"])
    c.rough_outline(seed=2)
    return c.save("res_tree_stump.png")


def palm(with_coconuts=True):
    # 코코넛: 휘청 굽은 야자수. 48×80
    c = Canvas(48, 80)
    top = None
    for i in range(58):
        t = i / 57
        y = 77 - i
        x = 18 + 12 * t ** 1.6 + 2 * math.sin(t * 6)
        rad = 3.6 - 1.4 * t
        band = (i // 4) % 2
        c.jell(x + 0.6, y, rad + 0.4, 1.3, P["wood0"])
        c.jell(x - 0.5, y, rad - 0.6, 1.3, P["wood2"] if band else P["wood1"])
        top = (x, y)
    tx, ty = top
    fronds = [(-170, 19), (-140, 17), (-100, 12), (-60, 16), (-15, 19), (20, 17), (160, 16)]
    for k, (deg, ln) in enumerate(fronds):
        a = math.radians(deg)
        prev = None
        for i in range(ln):
            x = tx + math.cos(a) * i
            y = ty + math.sin(a) * i + 0.035 * i * i  # 끝이 아래로 처진다
            c.px(x, y, P["leaf2"])
            c.px(x, y + 1, P["leaf1"])
            if i > 2 and i % 2 == 0:  # 잎조각: 아래로 늘어지는 짧은 획
                drop = 3 if i < ln - 4 else 2
                for j in range(1, drop + 1):
                    c.px(x - 1, y + 1 + j, P["leaf3"] if j < drop else P["leaf4"])
                    c.px(x + 1, y + j, P["leaf3"])
            prev = (x, y)
    if with_coconuts:
        for i, (cx, cy) in enumerate(((tx - 3, ty + 4), (tx + 2, ty + 5), (tx - 0.5, ty + 7))):
            c.rblob(cx, cy, 2.6, 2.6, P["wood1"], P["wood2"], P["wood3"], seed=30 + i, amp=0, ink=1)
    c.rough_outline(seed=3)
    return c.save("res_palm.png" if with_coconuts else "res_palm_empty.png")


def log_seg(c, x0, y0, x1, y1, r, part):
    # 바랜 유목 한 토막. part="ink"(바깥 잉크) / "fill"(몸통) — 잉크를 전부 먼저 깔아야
    # 겹친 토막이 서로의 몸통을 검게 덮지 않는다.
    n = int(math.hypot(x1 - x0, y1 - y0))
    for i in range(n + 1):
        t = i / max(n, 1)
        x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        if part == "ink":
            c.jell(x, y + 0.6, r + 1.2, r + 1.0, P["ink"])
        else:
            c.jell(x, y + 0.5, r, r, P["drift1"])
            c.jell(x - 0.3, y - 0.4, r - 0.8, r - 1.0, P["drift2"])
    if part == "fill":
        for i in range(1, n, 3):
            t = i / n
            c.px(x0 + (x1 - x0) * t, y0 + (y1 - y0) * t - r + 1, P["drift3"])
        c.jell(x1, y1, r - 0.2, r, P["drift3"])
        c.jell(x1, y1, r - 1.6, r - 1.4, P["drift1"])


def driftwood():
    # 나뭇가지: 파도에 밀려온 유목 더미. 40×28
    c = Canvas(40, 28)
    logs = ((32, 13, 9, 15, 2.6), (14, 22, 27, 9, 2.0), (6, 18, 30, 21, 3.2))  # 뒤 → 앞
    for lg in logs:
        log_seg(c, *lg, "ink")
    for lg in logs:
        log_seg(c, *lg, "ink")
        log_seg(c, *lg, "fill")
    c.line([(24, 13), (29, 6)], P["drift1"], 1)  # 삐죽 나온 잔가지
    c.line([(12, 15), (9, 9)], P["drift2"], 1)
    c.px(29, 5, P["drift3"])
    c.hatch(["drift1"], P["drift0"], 3, seed=41)
    for x, y in ((5, 23), (6, 24), (7, 24), (33, 24)):  # 해초
        c.px(x, y, P["leaf3"])
    c.px(34, 23, P["mag3"])  # 조개
    c.rough_outline(seed=4)
    return c.save("res_driftwood.png")


def reeds(with_plumes=True):
    # 섬유: 키 큰 억새 무리. 32×44
    c = Canvas(32, 44)
    r = random.Random(5)
    c.jell(16, 40, 9, 2.5, P["leaf0"])
    blades = [(9, -0.35, 26), (11, -0.15, 33), (13, -0.05, 38), (15, 0.1, 30), (17, 0.0, 39),
              (19, 0.18, 34), (21, 0.3, 28), (23, 0.45, 22), (12, -0.5, 18), (20, 0.6, 16)]
    for k, (x0, lean, ln) in enumerate(blades):
        pts = []
        for i in range(ln):
            t = i / ln
            pts.append((x0 + lean * i + math.sin(t * 2 + k) * 0.8 + lean * 6 * t * t, 40 - i))
        for i, (x, y) in enumerate(pts):
            c.px(x, y, P["leaf3"] if k % 2 else P["leaf2"])
            if i < ln * 0.4:
                c.px(x + 1, y, P["leaf1"])
        if with_plumes and ln > 25:  # 끝의 솜털 이삭
            x, y = pts[-1]
            c.rblob(x, y + 3, 1.8, 4.2, P["sand2"], P["sand3"], P["sand4"], seed=50 + k, amp=0.2, ink=0)
        else:
            x, y = pts[-1]
            c.px(x, y, P["leaf4"])
    c.rough_outline(seed=5, extra=0.35)
    return c.save("res_reeds.png" if with_plumes else "res_reeds_empty.png")


def berry_vine(with_berries=True):
    # 열매: 빛나는 열매가 늘어진 덩굴 덤불. 32×32
    c = Canvas(32, 32)
    for i, (cx, cy, rx, ry) in enumerate(((9, 20, 7, 6), (23, 19, 7, 6), (16, 13, 9, 7), (16, 22, 10, 6))):
        c.rblob(cx, cy, rx, ry, P["leaf1"], P["leaf3"], P["leaf4"], seed=60 + i)
    c.hatch(["leaf1"], P["ink2"], 4, seed=61, density=0.6)
    if with_berries:
        for sx, sy in ((8, 18), (15, 11), (22, 16), (13, 22), (21, 23)):
            c.line([(sx, sy), (sx, sy + 3)], P["ink2"])
            for bx, by in ((sx - 1, sy + 3), (sx + 1, sy + 4), (sx - 1, sy + 5)):
                c.jell(bx + 0.5, by + 0.5, 1.4, 1.4, P["mag1"])
                c.px(bx, by, P["mag3"])
            c.px(sx - 1, sy + 3, P["mag4"])
    c.rough_outline(seed=6)
    return c.save("res_berry_vine.png" if with_berries else "res_berry_vine_empty.png")


def boulder():
    # 돌: 이끼 낀 둥근 바위. 36×30
    c = Canvas(36, 30)
    c.rblob(27, 21, 7, 5.5, P["stone0"], P["stone1"], P["stone2"], seed=70, amp=0.12)
    c.rblob(15, 16, 12, 10, P["stone0"], P["stone2"], P["stone3"], seed=71, amp=0.1)
    c.hatch(["stone0"], P["ink2"], 3, seed=72)
    stone = {P[k][:3] for k in ("stone1", "stone2", "stone3")}
    c.jell(13, 8, 10, 4.5, P["leaf3"], (1, 2), 0.25, only=stone)  # 이끼 덮개
    c.jell(12, 7, 6, 2.5, P["leaf4"], (2, 1), 0.25, only={P["leaf3"][:3]})
    c.jell(26, 16.5, 5, 2.2, P["leaf3"], (0, 3), 0.25, only=stone)
    c.line([(20, 13), (22, 18), (21, 22)], P["ink"])  # 금
    c.px(9, 6, P["mag2"])
    c.rough_outline(seed=7)
    return c.save("res_boulder.png")


# ---------- 캐릭터·설치물 ----------

def player():
    # 오리지널 표류자: 큰 둥근 머리 + 막대 같은 팔다리(굶지마식) + 해진 조끼
    c = Canvas(32, 36)
    c.line([(13, 26), (12, 33)], P["ink"], 1)  # 다리
    c.line([(18, 26), (19, 33)], P["ink"], 1)
    c.line([(11, 33), (13, 33)], P["ink"])
    c.line([(18, 33), (20, 33)], P["ink"])
    c.line([(10, 20), (6, 26)], P["ink"])  # 팔
    c.line([(21, 20), (25, 26)], P["ink"])
    c.poly([(11, 18), (20, 18), (22, 27), (9, 27)], P["cloth1"])  # 해진 조끼
    c.poly([(9, 27), (11, 25), (12, 27), (15, 24), (17, 27), (20, 25), (22, 27)], P["clear"])
    c.line([(16, 19), (16, 25)], P["cloth0"])
    c.line([(20, 19), (21, 25)], P["cloth0"])
    c.rblob(16, 11, 9, 8, P["skin0"], P["skin1"], P["skin2"], seed=80, amp=0.04, ink=1.4)  # 머리
    c.poly([(6, 11), (7, 4), (10, 5), (11, 0), (15, 3), (18, 0), (20, 4), (24, 2), (26, 8), (26, 12),
            (22, 7), (18, 8), (13, 6), (9, 9)], P["ink2"])  # 삐죽 머리
    c.line([(10, 3), (13, 5)], P["leaf2"])
    c.line([(20, 3), (22, 5)], P["leaf2"])
    for ex in (11, 18):  # 크고 까만 눈
        c.jell(ex + 1.5, 13, 2, 2.4, P["ink"])
        c.px(ex + 1, 12, P["white"])
    c.rough_outline(seed=8, extra=0.4)
    return c.save("char_player.png")


def campfire(frame):
    c = Canvas(32, 32)
    for i, cx in enumerate((8, 14, 19, 25)):
        c.rblob(cx, 27, 3.2, 2.4, P["stone0"], P["stone1"], P["stone2"], seed=90 + i, amp=0.15, ink=1)
    c.line([(9, 25), (23, 20)], P["wood1"], 3)
    c.line([(9, 20), (23, 25)], P["wood2"], 3)
    sway = (0, 1, -1, 0)[frame % 4]
    lift = (0, 1, 0, 2)[frame % 4]
    c.poly([(8, 23), (11, 13), (13, 16), (16 + sway, 4 + lift), (19, 15), (22, 11 + lift), (24, 23)], P["fire0"])
    c.poly([(10, 23), (13, 15), (16 + sway, 8 + lift), (19, 16), (22, 23)], P["fire1"])
    c.poly([(12, 23), (15, 17), (16 + sway, 13 + lift), (18, 18), (20, 23)], P["fire2"])
    c.jell(16, 21, 2.4, 2, P["fire3"])
    for x, y in (((10 - sway, 7), (22 + sway, 5)) if frame % 2 == 0 else ((9, 10), (23, 8))):
        c.px(x, y, P["fire2"])
    c.rough_outline(seed=9 + frame)
    return c.save(f"obj_campfire_{frame}.png")


# ---------- 장면 미리보기 ----------

def scene(tiles, sp):
    W, H = 14, 9
    im = Image.new("RGBA", (W * T, H * T))
    beach_rows = {tx: (3 if tx < 4 or tx > 9 else 2) for tx in range(W)}
    for ty in range(H):
        for tx in range(W):
            if ty < 2:
                t = tiles["sea"]
            elif ty < 2 + beach_rows[tx]:
                t = tiles["sand"]
            else:
                g = tiles["grass"]
                t = g[(tx * 7 + ty * 13) % len(g)]
            im.alpha_composite(t, (tx * T, ty * T))
    r = random.Random(9)
    for x in range(W * T):  # 물가 거품 + 모래→풀 들쭉날쭉 경계 (실제 게임은 경계 타일로)
        h = 1 + int(1.5 + 1.5 * math.sin(x * 0.21)) + r.randint(0, 1)
        for i in range(h):
            im.putpixel((x, 2 * T + i), P["sea2"] if i < h - 1 else P["sea4"])
        top = (2 + beach_rows[x // T]) * T
        h = 2 + int(2 * math.sin(x * 0.35)) + r.randint(0, 1)
        for i in range(1, h + 1):
            im.putpixel((x, top - i), P["leaf1"])
        im.putpixel((x, top - h - 1), P["ink2"])
    placed = [
        ("palm", 10 * T + 4, 0), ("drift", 1 * T, 2 * T + 22), ("drift", 7 * T, 3 * T + 2),
        ("tree", 0, 3 * T + 8), ("tree", 11 * T + 8, 4 * T + 8), ("stump", 8 * T + 8, 6 * T + 24),
        ("reeds", 4 * T + 12, 6 * T + 6), ("reeds", 5 * T + 8, 6 * T + 14),
        ("berry", 2 * T + 8, 7 * T + 6), ("rock", 9 * T + 16, 4 * T + 26),
        ("fire", 6 * T, 4 * T + 18), ("player", 7 * T + 12, 4 * T + 4),
    ]
    placed.sort(key=lambda p: p[2] + sp[p[0]].height)  # 아래에 있는 것이 앞으로
    for k, x, y in placed:
        im.alpha_composite(sp[k], (x, y))
    return im, (6 * T + 16, 4 * T + 18 + 20)


def to_night(day, light_c, radius):
    # URP 2D 조명 흉내: 어두운 청록으로 누르고, 자홍(생물발광)은 덜 어두워지게, 모닥불 주변은 따뜻하게.
    glow = {P[k][:3] for k in ("mag1", "mag2", "mag3", "mag4", "fire1", "fire2", "fire3")}
    out = day.copy()
    w, h = day.size
    for y in range(h):
        for x in range(w):
            r, g, b, a = day.getpixel((x, y))
            if (r, g, b) in glow:
                nr, ng, nb = r * 0.9, g * 0.9, b * 0.9
            else:
                nr, ng, nb = r * 0.28, g * 0.36, b * 0.42
            dist = math.hypot(x - light_c[0], y - light_c[1])
            if dist < radius:
                t = (1 - dist / radius) ** 1.4
                nr = nr + (r * 1.05 - nr) * t + 40 * t
                ng = ng + (g * 0.95 - ng) * t + 14 * t
                nb = nb + (b * 0.75 - nb) * t
            out.putpixel((x, y), (min(255, int(nr)), min(255, int(ng)), min(255, int(nb)), a))
    return out


def sheet(sprites, scale=4, pad=10):
    w = sum(s.width * scale + pad for s in sprites) + pad
    h = max(s.height for s in sprites) * scale + pad * 2
    im = Image.new("RGBA", (w, h), P["leaf1"])
    x = pad
    for s in sprites:
        big = s.resize((s.width * scale, s.height * scale), Image.NEAREST)
        im.alpha_composite(big, (x, h - pad - big.height))
        x += big.width + pad
    return im


def main():
    tiles = {"grass": [tile_grass(s) for s in (1, 5, 6, 7)], "sand": tile_sand(), "sea": tile_sea()}
    fires = [campfire(i) for i in range(4)]
    sp = {
        "tree": gnarled_tree(), "stump": tree_stump(), "palm": palm(True), "drift": driftwood(),
        "reeds": reeds(True), "berry": berry_vine(True), "rock": boulder(), "player": player(), "fire": fires[0],
    }
    extra = [palm(False), reeds(False), berry_vine(False)]
    day, fire_c = scene(tiles, sp)
    night = to_night(day, fire_c, 3 * T)
    s = 3
    day.resize((day.width * s, day.height * s), Image.NEAREST).save(os.path.join(OUT, "preview_scene_day.png"))
    night.resize((night.width * s, night.height * s), Image.NEAREST).save(os.path.join(OUT, "preview_scene_night.png"))
    sheet([sp["player"], sp["tree"], sp["stump"], sp["palm"], extra[0], sp["drift"], sp["reeds"], extra[1],
           sp["berry"], extra[2], sp["rock"]], scale=3).save(os.path.join(OUT, "preview_sheet_resources.png"))
    sheet(tiles["grass"] + [tiles["sand"], tiles["sea"]] + fires).save(os.path.join(OUT, "preview_sheet_tiles_fire.png"))
    print("done ->", OUT)


if __name__ == "__main__":
    main()
