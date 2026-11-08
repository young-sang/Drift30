# Drift30 손그림 SVG 생성기 (시안 4차).
# 실행: uv run --no-project --with resvg-py --with pillow python tools/artgen/gen_svg.py
# 결과: tools/artgen/svg/*.svg 를 만들고 render_svg.py 로 docs/images/art/v4/ 에 굽는다.
#
# 세련돼 보이게 하는 규칙을 코드로 강제한다 (그림마다 손으로 하면 들쭉날쭉해진다):
#  ① 선 굵기 변화: 잉크 사본을 오른쪽 아래로 밀어 깔아, 빛 반대쪽 선은 굵고 빛 쪽 선은 가늘다.
#  ② 자동 음영: 같은 모양을 왼쪽 위로 밀어 빼면 오른쪽 아래 초승달 그늘, 반대로 하면 왼쪽 위 빛 테.
#  ③ 색은 그림마다 3~4단계만, 강조색(자홍)은 한 그림에 한 군데.
#  ④ 아주 약한 종이 질감과 미세한 선 흔들림.
import math
import os

HERE = os.path.dirname(os.path.abspath(__file__))
SVG_DIR = os.path.join(HERE, "svg")

C = {
    "ink": "#101512",
    "bg": "#1b2a22",
    # 잎 (어두운 녹색 4단)
    "leafB": "#16302a", "leafBs": "#0f211d", "leafBl": "#22443a",
    "leafM": "#24493b", "leafMs": "#183428", "leafMl": "#356450",
    "leafF": "#34624a", "leafFs": "#24493b", "leafFl": "#5d8e68",
    "rim": "#9fcf9a",
    # 나무 줄기
    "bark": "#3d3029", "barkS": "#271e1a", "barkL": "#5b4a3d",
    # 천 (돛천 망토)
    "cloth": "#d9cdb3", "clothS": "#a4977f", "clothL": "#f1e8d4", "clothD": "#776b5a",
    "hood": "#2a2320",
    "skin": "#efe1cc", "skinS": "#cdb79e",
    # 강조: 자홍
    "mag": "#e0407f", "magS": "#9c1f52", "magL": "#ff86b4", "glow": "#ff5fa0",
    "rope": "#a88d5c", "ropeS": "#6f5a38",
    # 유목 (바랜 회백색)
    "drift": "#b3a993", "driftS": "#7a705f", "driftl": "#d9d0bb",
    # 바위
    "stone": "#59625d", "stoneS": "#3a413e", "stoneL": "#7f8a83",
    # 코코넛
    "coco": "#5e4331", "cocoS": "#3b291e", "cocoL": "#83614a",
    # 억새 잎·이삭
    "reed": "#4f6e45", "reeds": "#36502f", "reedl": "#78975f",
    "plume": "#d6c393", "plumeS": "#a28f63", "plumeL": "#f1e5bf",
    # 불 (밤에 유일하게 따뜻한 색)
    "fire0": "#c73a2b", "fire1": "#f2713a", "fire2": "#ffb547", "fire3": "#ffeaa0", "fireGlow": "#ff8a3d",
    "char": "#24201d", "charL": "#3c3631", "ash": "#8a857c", "smoke": "#9aa39c",
    "water": "#2c6a70", "waterL": "#7fbdb0",
    # 야자 잎 (조금 더 노란 녹색으로 고목과 구분)
    "palm": "#3d6a45", "palms": "#2a4d33", "palml": "#679459",
}


class Svg:
    def __init__(self, w, h, wobble=1.4, seed=4, pad=(0, 0, 0, 0)):
        self.w, self.h = w, h
        self.pad = pad  # (왼, 위, 오른, 아래) — 좌표계는 그대로 두고 보이는 영역만 넓힌다
        self.defs = []
        self.body = []
        self.n = 0
        self.wobble = wobble
        self.seed = seed

    def uid(self, p="s"):
        self.n += 1
        return f"{p}{self.n}"

    def raw(self, s):
        self.body.append(s)

    def shape(self, d, base, shade=None, light=None, tf="", ink=2.2, under=(1.8, 2.4), sh=(-5, -6), hl=(3.5, 4),
              light_op=1.0):
        # 모양 하나를 ①②규칙으로 그린다. tf는 이 모양 전체에 걸 transform.
        g = [f'<g transform="{tf}">' if tf else "<g>"]
        if under:
            g.append(f'<path d="{d}" fill="{C["ink"]}" stroke="{C["ink"]}" stroke-width="{ink + 1.6}" '
                     f'stroke-linejoin="round" transform="translate({under[0]},{under[1]})"/>')
        g.append(f'<path d="{d}" fill="{base}" stroke="{C["ink"]}" stroke-width="{ink}" stroke-linejoin="round"/>')
        for col, off, op in ((shade, sh, 1.0), (light, hl, light_op)):
            if not col:
                continue
            mid = self.uid("m")
            self.defs.append(
                f'<mask id="{mid}" maskUnits="userSpaceOnUse" x="-400" y="-400" width="1200" height="1200">'
                f'<path d="{d}" fill="#fff"/><path d="{d}" fill="#000" transform="translate({off[0]},{off[1]})"/></mask>')
            # 선 안쪽에만 보이도록 원래 잉크선을 다시 덮는다
            g.append(f'<path d="{d}" fill="{col}" opacity="{op}" mask="url(#{mid})"/>')
        g.append(f'<path d="{d}" fill="none" stroke="{C["ink"]}" stroke-width="{ink}" stroke-linejoin="round"/>')
        g.append("</g>")
        self.body.append("".join(g))

    def line(self, d, col, w, tf="", op=1.0):
        t = f' transform="{tf}"' if tf else ""
        self.body.append(f'<path d="{d}" fill="none" stroke="{col}" stroke-width="{w}" stroke-linecap="round" '
                         f'stroke-linejoin="round" opacity="{op}"{t}/>')

    def glow(self, cx, cy, r, col=None, op=0.55):
        self.body.append(f'<circle cx="{cx}" cy="{cy}" r="{r}" fill="{col or C["glow"]}" opacity="{op}" filter="url(#blur)"/>')

    def save(self, name):
        # 바닥 타일은 질감이 타일 크기로 반복돼야 하므로 영역을 딱 맞추고,
        # 나머지 그림은 빛 번짐이 잘리지 않게 넉넉히 잡는다
        region = ('x="0" y="0" width="100%" height="100%"' if not self.wobble
                  else 'x="-20%" y="-20%" width="140%" height="140%"')
        head = (f'<svg xmlns="http://www.w3.org/2000/svg" viewBox="{-self.pad[0]} {-self.pad[1]} {self.w+self.pad[0]+self.pad[2]} {self.h+self.pad[1]+self.pad[3]}" '
                f'width="{self.w+self.pad[0]+self.pad[2]}" height="{self.h+self.pad[1]+self.pad[3]}">'
                '<defs>'
                f'<filter id="wob" x="-20%" y="-20%" width="140%" height="140%"><feTurbulence type="fractalNoise" '
                f'baseFrequency="0.03" numOctaves="2" seed="{self.seed}" result="n"/><feDisplacementMap in="SourceGraphic" '
                f'in2="n" scale="{self.wobble}" xChannelSelector="R" yChannelSelector="G"/></filter>'
                '<filter id="blur" x="-100%" y="-100%" width="300%" height="300%"><feGaussianBlur stdDeviation="5"/></filter>'
                f'<filter id="grain" {region}><feTurbulence type="fractalNoise" '
                'baseFrequency="0.85" numOctaves="1" seed="9" stitchTiles="stitch" result="t"/><feColorMatrix in="t" type="matrix" '
                'values="0 0 0 0 0  0 0 0 0 0  0 0 0 0 0  0 0 0 0.10 0" result="g"/>'
                '<feComposite in="g" in2="SourceAlpha" operator="in" result="gi"/>'
                '<feMerge><feMergeNode in="SourceGraphic"/><feMergeNode in="gi"/></feMerge></filter>'
                + "".join(self.defs) + "</defs>")
        # 바닥 타일은 wobble=0: 흔들림 잡음이 이음매에서 어긋나면 타일 경계가 보이기 때문
        inner = "".join(self.body)
        if self.wobble:
            inner = f'<g filter="url(#wob)">{inner}</g>'
        svg = head + f'<g filter="url(#grain)">{inner}</g></svg>'
        path = os.path.join(SVG_DIR, name)
        os.makedirs(os.path.dirname(path), exist_ok=True)
        with open(path, "w", encoding="utf-8") as f:
            f.write(svg)
        return path


def leaf_d(L, W, droop):
    # 끝이 뾰족하고 아래로 처지는 큰 잎. (0,0)이 잎자루, +x 방향으로 뻗는다.
    return (f"M 0,0 C {L*0.25:.1f},{-W:.1f} {L*0.65:.1f},{-W*0.9+droop*0.4:.1f} {L:.1f},{droop:.1f} "
            f"C {L*0.62:.1f},{W*0.75+droop*0.6:.1f} {L*0.3:.1f},{W*0.85:.1f} 0,0 Z")


def leaf(s, x, y, ang, L, W, droop, tone, vein=True):
    tf = f"translate({x},{y}) rotate({ang})"
    s.shape(leaf_d(L, W, droop), C[tone], C[tone + "s"], C[tone + "l"], tf=tf, ink=2.0,
            under=(1.2, 1.8), sh=(-3, -4), hl=(2, 3))
    if vein:
        s.line(f"M 3,0 Q {L*0.5:.1f},{droop*0.15:.1f} {L*0.86:.1f},{droop*0.75:.1f}", C[tone + "s"], 1.6, tf=tf)
        for k in (0.3, 0.5, 0.68):
            px, py = L * k, droop * k * k * 0.8
            s.line(f"M {px:.1f},{py:.1f} l {L*0.08:.1f},{-W*0.32:.1f} M {px:.1f},{py:.1f} l {L*0.08:.1f},{W*0.3:.1f}",
                   C[tone + "s"], 1.0, tf=tf, op=0.7)


# ---------------- 뒤틀린 고목 ----------------

def tree():
    s = Svg(260, 344, wobble=1.4, seed=4)
    s.raw(f'<ellipse cx="122" cy="326" rx="78" ry="9" fill="#0b120e" opacity="0.6"/>')
    # 줄기: 가늘고 길게 S자로 비틀다 위에서 두 갈래
    # 밑동은 굵고 뿌리가 갈퀴처럼 퍼져야 오래된 나무로 읽힌다
    trunk = ("M 52,330 C 74,326 90,316 96,296 C 102,268 84,240 92,210 C 100,180 118,170 116,146 "
             "C 114,128 100,120 92,108 L 100,104 C 110,114 120,120 124,132 C 130,116 140,108 150,100 L 156,106 "
             "C 144,118 136,132 138,152 C 140,180 122,194 122,216 C 122,240 138,262 138,290 "
             "C 140,312 160,322 190,330 C 164,334 148,328 136,334 C 128,326 120,326 114,334 "
             "C 104,324 92,328 84,336 C 76,330 64,334 52,330 Z")
    s.shape(trunk, C["bark"], C["barkS"], C["barkL"], ink=2.4, sh=(-7, -2), hl=(3, 1))
    # 껍질 결: 줄기 흐름을 따라 끝이 가는 짧은 선
    for d in ("M 108,226 C 104,246 110,262 112,280", "M 124,160 C 122,176 114,186 110,198",
              "M 118,292 C 120,306 128,316 140,322", "M 100,300 C 98,312 92,318 86,324"):
        s.line(d, C["ink"], 1.4, op=0.8)
    # 잎: 뒤(어둡고 크게) → 가운데 → 앞(밝게). 두 갈래 끝에서 부채처럼 퍼진다
    # 세 갈래 끝(왼쪽·오른쪽·가운데 위)에서 잎이 빽빽한 반구 모양 수관을 이룬다.
    # 바깥쪽 잎일수록 많이 처지게 해서 무겁고 늙은 느낌을 낸다.
    crowns = [(94, 108), (154, 104), (124, 84)]

    def fan(ci, a0, a1, n, L, W, tone, jit):
        x, y = crowns[ci]
        for i in range(n):
            ang = a0 + (a1 - a0) * i / max(n - 1, 1) + ((i * 37) % 11 - 5) * jit
            side = math.cos(math.radians(ang))  # 옆으로 뻗을수록 많이 처짐
            droop = 6 + 26 * abs(side)
            leaf(s, x, y, ang, L - (i % 3) * 5, W, droop if side >= 0 else -droop, tone)

    # 맨 뒤: 아래로 늘어진 치맛단 잎 (수관 아래쪽 윤곽을 둥글게 닫는다)
    fan(0, 120, 165, 4, 70, 18, "leafB", 0.5)
    fan(1, 15, 60, 4, 70, 18, "leafB", 0.5)
    fan(2, 60, 120, 3, 64, 18, "leafB", 0.5)
    fan(0, 160, 255, 8, 84, 21, "leafB", 0.6)
    fan(1, -75, 20, 8, 84, 21, "leafB", 0.6)
    fan(2, -170, -10, 9, 78, 20, "leafB", 0.6)
    fan(0, 150, 240, 6, 72, 19, "leafM", 0.8)
    fan(1, -60, 30, 6, 72, 19, "leafM", 0.8)
    fan(2, -150, -30, 6, 66, 18, "leafM", 0.8)
    fan(0, 165, 225, 4, 56, 16, "leafF", 1.0)
    fan(1, -45, 15, 4, 56, 16, "leafF", 1.0)
    fan(2, -125, -55, 4, 52, 15, "leafF", 1.0)
    # 늘어진 발광 꼬투리 (강조는 한 군데에 모은다)
    for x0, y0, ln in ((122, 118, 46), (134, 114, 30)):
        s.line(f"M {x0},{y0} C {x0-4},{y0+ln*0.4} {x0+4},{y0+ln*0.7} {x0},{y0+ln}", C["ink"], 3.2)
        s.line(f"M {x0},{y0} C {x0-4},{y0+ln*0.4} {x0+4},{y0+ln*0.7} {x0},{y0+ln}", "#3c2e45", 1.6)
        s.glow(x0, y0 + ln + 7, 12)
        s.shape(f"M {x0},{y0+ln} C {x0+7},{y0+ln+4} {x0+6},{y0+ln+14} {x0},{y0+ln+16} "
                f"C {x0-6},{y0+ln+14} {x0-7},{y0+ln+4} {x0},{y0+ln} Z",
                C["mag"], C["magS"], C["magL"], ink=1.8, under=(0.8, 1.2), sh=(-2.5, -3), hl=(1.5, 2))
    # 밑동 풀 몇 가닥
    for d in ("M 70,328 q -4,-12 -12,-16", "M 74,328 q 2,-14 -2,-22", "M 168,328 q 4,-12 12,-14", "M 164,328 q 0,-12 6,-20"):
        s.line(d, C["ink"], 3.4)
        s.line(d, C["leafF"], 1.6)
    s.save("res_tree.svg")


# ---------------- 표류자 ----------------

def player():
    s = Svg(150, 210, wobble=1.0, seed=2)
    s.raw('<ellipse cx="76" cy="198" rx="34" ry="6" fill="#0b120e" opacity="0.6"/>')
    # 가는 다리 (망토 아래)
    s.line("M 64,170 C 63,180 62,188 60,196", C["ink"], 5)
    s.line("M 86,170 C 87,180 89,188 91,196", C["ink"], 5)
    s.shape("M 52,196 C 54,191 64,191 66,196 Z", C["ink"], under=None, ink=2)
    s.shape("M 86,196 C 88,191 98,191 100,196 Z", C["ink"], under=None, ink=2)
    # 돛천 망토: 종 모양, 아랫단은 해져서 뾰족뾰족
    cloak = ("M 75,84 C 50,86 40,116 34,170 L 42,166 L 46,180 L 56,170 L 62,184 L 70,172 L 78,186 "
             "L 85,172 L 94,183 L 99,169 L 108,178 L 110,165 L 118,168 C 112,116 100,86 75,84 Z")
    s.shape(cloak, C["cloth"], C["clothS"], C["clothL"], ink=2.4, sh=(-9, -3), hl=(4, 2))
    # 망토 주름 (끝이 가는 선)
    for d in ("M 62,110 C 58,130 56,150 54,168", "M 88,112 C 92,134 94,152 98,168", "M 75,128 C 75,146 76,160 78,178"):
        s.line(d, C["clothD"], 1.6, op=0.85)
    # 덧댄 천 조각 + 바늘땀
    s.shape("M 92,140 L 104,138 L 106,152 L 94,154 Z", "#b7a888", C["clothD"], None, ink=1.6, under=(0.6, 1), sh=(-2, -2))
    s.line("M 95,141 l 2,2 M 99,140 l 2,2 M 103,141 l 1,2", C["ink"], 1)
    # 밧줄 허리끈과 늘어진 매듭
    s.line("M 40,140 C 58,146 92,146 112,138", C["ink"], 5.4)
    s.line("M 40,140 C 58,146 92,146 112,138", C["rope"], 2.6)
    s.line("M 46,141 l 3,-2 M 58,144 l 3,-2 M 70,145 l 3,-2 M 82,145 l 3,-2 M 94,143 l 3,-2", C["ropeS"], 1.2)
    s.line("M 60,144 C 58,152 60,158 56,164 M 62,145 C 64,152 66,156 66,162", C["ink"], 4.4)
    s.line("M 60,144 C 58,152 60,158 56,164 M 62,145 C 64,152 66,156 66,162", C["rope"], 2)
    # 자홍 목도리: 유일한 강조색. 꼬리가 뒤로 날린다
    s.shape("M 104,92 C 118,96 128,108 134,124 C 124,120 118,114 112,112 C 116,120 116,128 112,134 "
            "C 106,122 102,110 96,100 Z", C["mag"], C["magS"], C["magL"], ink=2.2, sh=(-4, -4), hl=(2, 2))
    s.shape("M 48,88 C 62,96 90,96 104,88 C 108,94 106,102 102,106 C 86,112 64,112 50,106 C 44,100 44,94 48,88 Z",
            C["mag"], C["magS"], C["magL"], ink=2.2, sh=(-4, -5), hl=(2, 2.5))
    s.line("M 58,100 C 70,104 84,104 96,100", C["magS"], 1.4, op=0.8)
    # 두건 (망토와 같은 천), 끝이 뒤로 살짝 말린다
    hood = ("M 75,6 C 100,6 118,22 122,44 C 128,48 134,46 138,40 C 138,52 130,60 122,62 "
            "C 118,82 100,94 75,94 C 48,94 30,80 28,56 C 26,28 46,6 75,6 Z")
    s.shape(hood, C["cloth"], C["clothS"], C["clothL"], ink=2.6, sh=(-8, -5), hl=(4, 3))
    # 두건 안쪽 그늘 + 얼굴
    s.shape("M 75,24 C 98,24 110,40 110,58 C 110,76 96,88 75,88 C 54,88 40,76 40,58 C 40,40 52,24 75,24 Z",
            C["hood"], None, None, ink=2, under=None)
    s.shape("M 75,34 C 94,34 104,46 104,61 C 104,76 92,86 75,86 C 58,86 46,76 46,61 C 46,46 56,34 75,34 Z",
            C["skin"], C["skinS"], None, ink=1.8, under=None, sh=(-6, -7))
    # 이마에 흘러내린 머리 몇 가닥
    s.shape("M 50,48 C 56,34 70,30 84,32 C 96,34 104,42 104,50 C 96,44 90,44 84,46 C 82,42 78,40 74,40 "
            "C 70,44 64,46 58,46 C 56,48 52,50 50,48 Z", C["hood"], None, None, ink=1.6, under=None)
    # 눈: 크고 까만 타원, 작은 반짝임. 입은 그리지 않는다(표정은 눈으로)
    for ex in (62, 88):
        s.raw(f'<ellipse cx="{ex}" cy="64" rx="7.2" ry="9.6" fill="{C["ink"]}"/>')
        s.raw(f'<circle cx="{ex-2.4}" cy="60" r="2.3" fill="#f6f1e4"/>')
    s.raw(f'<ellipse cx="54" cy="76" rx="4" ry="2" fill="{C["mag"]}" opacity="0.35"/>')
    s.raw(f'<ellipse cx="96" cy="76" rx="4" ry="2" fill="{C["mag"]}" opacity="0.35"/>')
    s.save("char_player.svg")


def tapered(spine, w0, w1):
    # 등뼈 점들을 따라 굵기가 w0→w1로 가늘어지는 줄기 윤곽 경로
    left, right = [], []
    n = len(spine)
    for i, (x, y) in enumerate(spine):
        a = spine[min(i + 1, n - 1)]
        b = spine[max(i - 1, 0)]
        dx, dy = a[0] - b[0], a[1] - b[1]
        ln = math.hypot(dx, dy) or 1
        nx, ny = -dy / ln, dx / ln
        w = (w0 + (w1 - w0) * i / (n - 1)) / 2
        left.append((x + nx * w, y + ny * w))
        right.append((x - nx * w, y - ny * w))
    pts = left + right[::-1]
    return "M " + " L ".join(f"{x:.1f},{y:.1f}" for x, y in pts) + " Z"


def tree_stump():
    s = Svg(180, 130, wobble=1.2, seed=5)
    s.raw('<ellipse cx="92" cy="118" rx="70" ry="8" fill="#0b120e" opacity="0.6"/>')
    body = ("M 22,120 C 42,116 56,104 60,84 L 62,52 C 74,44 110,44 122,52 L 122,84 "
            "C 126,104 140,114 164,120 C 146,124 132,120 122,126 C 112,118 100,120 92,126 "
            "C 82,118 70,122 60,126 C 48,118 36,124 22,120 Z")
    s.shape(body, C["bark"], C["barkS"], C["barkL"], ink=2.4, sh=(-8, -2), hl=(3, 1))
    for d in ("M 74,64 C 72,80 74,92 70,104", "M 108,62 C 110,78 106,90 110,104", "M 92,70 C 92,84 94,96 90,108"):
        s.line(d, C["ink"], 1.4, op=0.8)
    # 잘린 면 + 나이테
    s.shape("M 62,52 C 62,42 122,42 122,52 C 122,62 62,62 62,52 Z", C["barkL"], C["bark"], None,
            ink=2.2, under=None, sh=(4, 4))
    s.line("M 72,52 C 72,46 112,46 112,52 C 112,58 72,58 72,52", C["bark"], 1.4, op=0.9)
    s.line("M 82,52 C 82,49 102,49 102,52 C 102,55 82,55 82,52", C["bark"], 1.2, op=0.9)
    s.line("M 96,46 L 90,56", C["ink"], 1.6)  # 갈라진 금
    # 새순 하나 (다시 자라지 않지만 살아 있는 섬의 느낌)
    s.line("M 116,48 C 118,40 120,34 124,30", C["ink"], 3.2)
    s.line("M 116,48 C 118,40 120,34 124,30", C["leafF"], 1.4)
    leaf(s, 124, 30, -30, 18, 6, 2, "leafF", vein=False)
    s.save("res_tree_stump.svg")


def palm(with_coconuts=True):
    s = Svg(320, 360, wobble=1.2, seed=6)
    s.raw('<ellipse cx="116" cy="346" rx="54" ry="7" fill="#0b120e" opacity="0.6"/>')
    spine = []
    for i in range(30):
        t = i / 29
        spine.append((106 + 64 * t ** 1.7 + 10 * math.sin(t * 3.0), 344 - 240 * t))
    s.shape(tapered(spine, 26, 14), C["bark"], C["barkS"], C["barkL"], ink=2.4, sh=(-6, -1), hl=(3, 0))
    # 마디 고리: 줄기를 가로지르는 짧은 호
    for i in range(2, 28, 3):
        x, y = spine[i]
        w = (26 + (14 - 26) * i / 29) / 2
        s.line(f"M {x-w+1:.1f},{y+1:.1f} Q {x:.1f},{y+5:.1f} {x+w-1:.1f},{y-1:.1f}", C["ink"], 1.6, op=0.85)
    tx, ty = spine[-1]
    # 잎: 길고 좁으며 끝이 크게 늘어진다
    # 야자 잎은 위로 솟지 않고 옆으로 뻗다가 아치처럼 크게 늘어진다
    fronds = [(150, 92, 56), (178, 108, 62), (208, 104, 52), (240, 84, 40), (300, 84, 40), (332, 104, 52),
              (2, 108, 62), (30, 92, 56)]
    for ang, L, dr in fronds:
        side = math.cos(math.radians(ang))
        leaf(s, tx, ty, ang, L, 13, dr if side >= 0 else -dr, "palm")
    for ang, L, dr in ((195, 78, 44), (345, 78, 44), (270, 56, 22)):
        side = math.cos(math.radians(ang))
        leaf(s, tx, ty, ang, L, 12, dr if side >= 0 else -dr, "leafF")
    if with_coconuts:
        for cx, cy in ((tx - 10, ty + 10), (tx + 9, ty + 12), (tx - 1, ty + 22)):
            s.shape(f"M {cx},{cy-10} C {cx+10},{cy-10} {cx+11},{cy+9} {cx},{cy+10} "
                    f"C {cx-11},{cy+9} {cx-10},{cy-10} {cx},{cy-10} Z",
                    C["coco"], C["cocoS"], C["cocoL"], ink=2, under=(1, 1.4), sh=(-3, -3), hl=(2, 2))
    s.save("res_palm.svg" if with_coconuts else "res_palm_empty.svg")


def log_d(L, r):
    # 마디가 살짝 울퉁불퉁한 통나무 토막. (0,0)~(L,0)
    return (f"M 0,{-r} C {L*0.3:.1f},{-r-2} {L*0.6:.1f},{-r+2} {L},{-r} "
            f"C {L+r*0.6:.1f},{-r} {L+r*0.6:.1f},{r} {L},{r} "
            f"C {L*0.6:.1f},{r+2} {L*0.3:.1f},{r-1} 0,{r} "
            f"C {-r*0.6:.1f},{r} {-r*0.6:.1f},{-r} 0,{-r} Z")


def driftwood():
    s = Svg(200, 120, wobble=1.2, seed=7)
    s.raw('<ellipse cx="100" cy="100" rx="84" ry="9" fill="#0b120e" opacity="0.55"/>')
    logs = [(34, 64, -8, 120, 11), (60, 92, -24, 92, 9), (24, 92, 4, 140, 14)]  # 뒤 → 앞
    for x, y, ang, L, r in logs:
        tf = f"translate({x},{y}) rotate({ang})"
        s.shape(log_d(L, r), C["drift"], C["driftS"], C["driftl"], tf=tf, ink=2.2, sh=(-3, -6), hl=(2, 3))
        # 결: 길게 흐르는 가는 선
        s.line(f"M {L*0.15:.1f},{-r*0.3:.1f} C {L*0.4:.1f},{-r*0.5:.1f} {L*0.6:.1f},{-r*0.1:.1f} {L*0.8:.1f},{-r*0.35:.1f}",
               C["driftS"], 1.3, tf=tf)
        s.line(f"M {L*0.25:.1f},{r*0.35:.1f} C {L*0.45:.1f},{r*0.2:.1f} {L*0.65:.1f},{r*0.5:.1f} {L*0.85:.1f},{r*0.3:.1f}",
               C["driftS"], 1.1, tf=tf, op=0.8)
        # 잘린 면
        s.shape(f"M {L},{-r+2} C {L+r*0.5:.1f},{-r+2} {L+r*0.5:.1f},{r-2} {L},{r-2} "
                f"C {L-r*0.5:.1f},{r-2} {L-r*0.5:.1f},{-r+2} {L},{-r+2} Z",
                C["driftl"], C["drift"], None, tf=tf, ink=1.8, under=None, sh=(2, 2))
        s.line(f"M {L},{-r*0.4:.1f} C {L+r*0.2:.1f},{-r*0.4:.1f} {L+r*0.2:.1f},{r*0.4:.1f} {L},{r*0.4:.1f}",
               C["driftS"], 1.1, tf=tf)
    # 부러진 잔가지
    s.shape("M 120,66 L 140,40 L 146,44 L 128,70 Z", C["drift"], C["driftS"], C["driftl"], ink=2, sh=(-3, -2), hl=(2, 1))
    # 엉킨 해초 + 작은 분홍 조개 (강조 한 곳)
    # 해초는 통나무 위가 아니라 앞 땅에 엉켜 있게, 조개도 따로 떨어뜨린다
    s.line("M 30,112 C 38,106 46,112 54,108 C 60,104 66,110 74,107", C["ink"], 4.4)
    s.line("M 30,112 C 38,106 46,112 54,108 C 60,104 66,110 74,107", C["leafF"], 2.2)
    s.line("M 44,110 C 46,104 50,102 54,100", C["ink"], 3.6)
    s.line("M 44,110 C 46,104 50,102 54,100", C["leafF"], 1.6)
    s.shape("M 172,112 C 172,102 188,102 188,112 Z", C["magL"], C["mag"], None, ink=1.8, under=(0.6, 1), sh=(-2, -3))
    s.line("M 180,104 L 180,112 M 176,106 L 175,112 M 184,106 L 185,112", C["mag"], 1)
    s.save("res_driftwood.svg")


def reeds(with_plumes=True):
    s = Svg(150, 220, wobble=1.0, seed=8)
    s.raw('<ellipse cx="75" cy="208" rx="46" ry="7" fill="#0b120e" opacity="0.6"/>')
    # 밑동에서 부채처럼 벌어지고, 바깥 잎은 휘어 늘어진다
    blades = [(-122, 140, 40), (-106, 172, 22), (-94, 186, 8), (-82, 168, -10), (-68, 146, -26), (-56, 112, -40),
              (-136, 104, 46), (-44, 84, -44), (-100, 150, 16), (-76, 136, -16), (-148, 70, 40), (-34, 66, -38)]
    tips = []
    for k, (ang, L, dr) in enumerate(blades):
        x0 = 75 + (k - 6) * 2.6
        leaf(s, x0, 206, ang, L, 6.5, dr, "reed", vein=False)
        a = math.radians(ang)
        tips.append((x0 + math.cos(a) * L * 0.97 - math.sin(a) * dr, 206 + math.sin(a) * L * 0.97 + math.cos(a) * dr, ang))
    if with_plumes:
        for i in (1, 2, 3, 4, 8):
            x, y, ang = tips[i]
            tf = f"translate({x:.1f},{y:.1f}) rotate({ang})"
            s.shape("M -26,0 C -18,-8 -4,-8 4,-2 C 6,0 6,1 4,2 C -4,8 -18,8 -26,0 Z",
                    C["plume"], C["plumeS"], C["plumeL"], tf=tf, ink=1.8, under=(0.8, 1.2), sh=(-2, -3), hl=(1.5, 2))
            s.line("M -22,0 L 0,0 M -18,-3 l 4,-3 M -12,-4 l 4,-3 M -18,3 l 4,3 M -12,4 l 4,3",
                   C["plumeS"], 1.0, tf=tf)
    # 밑동 그늘 덩어리
    s.shape("M 44,208 C 50,196 100,196 106,208 Z", C["reeds"], None, None, ink=2, under=(1, 1.2))
    s.save("res_reeds.svg" if with_plumes else "res_reeds_empty.svg")


def round_leaf_d(r):
    # 둥근 하트형 잎 (덤불 덩어리용)
    return (f"M 0,{r} C {-r*1.3:.1f},{r*0.2:.1f} {-r*0.9:.1f},{-r:.1f} 0,{-r*0.55:.1f} "
            f"C {r*0.9:.1f},{-r:.1f} {r*1.3:.1f},{r*0.2:.1f} 0,{r} Z")


def berry_vine(with_berries=True):
    s = Svg(170, 150, wobble=1.0, seed=9)
    s.raw('<ellipse cx="86" cy="138" rx="64" ry="8" fill="#0b120e" opacity="0.6"/>')
    # 둥근 잎을 겹겹이 쌓아 낮은 반구 덤불을 만든다 (뒤·어둡게 → 앞·밝게)
    layers = [
        ("leafB", 22, [(40, 96), (66, 74), (100, 70), (128, 92), (84, 56), (140, 116), (28, 118)]),
        ("leafM", 19, [(52, 108), (78, 92), (108, 90), (124, 112), (64, 124), (96, 112), (36, 126), (140, 128)]),
        ("leafF", 16, [(70, 120), (98, 128), (122, 130), (48, 132), (86, 104)]),
    ]
    for tone, r, pts in layers:
        for i, (x, y) in enumerate(pts):
            ang = ((i * 53) % 50) - 25
            tf = f"translate({x},{y}) rotate({ang})"
            s.shape(round_leaf_d(r), C[tone], C[tone + "s"], C[tone + "l"], tf=tf, ink=2.0,
                    under=(1, 1.6), sh=(-4, -5), hl=(2.5, 3))
            s.line(f"M 0,{r*0.85:.1f} L 0,{-r*0.3:.1f}", C[tone + "s"], 1.2, tf=tf)
    if with_berries:
        for bx, by in ((62, 84), (110, 82), (86, 110), (134, 104)):
            s.glow(bx, by + 14, 14, op=0.45)
            s.line(f"M {bx},{by} L {bx},{by+8}", C["ink"], 1.6)
            for dx, dy in ((-5, 10), (5, 11), (0, 18)):
                cx, cy = bx + dx, by + dy
                s.shape(f"M {cx},{cy-5} C {cx+6},{cy-5} {cx+6},{cy+5} {cx},{cy+5} C {cx-6},{cy+5} {cx-6},{cy-5} {cx},{cy-5} Z",
                        C["mag"], C["magS"], C["magL"], ink=1.6, under=(0.6, 0.9), sh=(-2, -2.5), hl=(1.2, 1.5))
                s.raw(f'<circle cx="{cx-1.6}" cy="{cy-1.8}" r="1.2" fill="#ffe3ef"/>')
    else:
        for bx, by in ((62, 92), (110, 90), (86, 118), (134, 112)):
            s.raw(f'<circle cx="{bx}" cy="{by}" r="2.6" fill="{C["leafFl"]}" stroke="{C["ink"]}" stroke-width="1.4"/>')
    s.save("res_berry_vine.svg" if with_berries else "res_berry_vine_empty.svg")


def boulder():
    s = Svg(190, 140, wobble=1.3, seed=10)
    s.raw('<ellipse cx="96" cy="128" rx="80" ry="9" fill="#0b120e" opacity="0.6"/>')
    # 뒤 작은 바위 → 앞 큰 바위. 모서리를 살짝 각지게 해 돌로 읽히게 한다
    s.shape("M 116,124 C 112,104 120,84 140,80 C 160,78 176,94 178,112 C 180,122 172,128 160,128 C 144,130 126,130 116,124 Z",
            C["stone"], C["stoneS"], C["stoneL"], ink=2.4, sh=(-7, -7), hl=(4, 4))
    big = ("M 18,124 C 10,100 18,66 44,48 C 62,36 92,32 112,44 C 132,56 142,82 138,106 "
           "C 136,120 124,130 100,130 C 72,132 34,134 18,124 Z")
    s.shape(big, C["stone"], C["stoneS"], C["stoneL"], ink=2.6, sh=(-12, -10), hl=(5, 5))
    # 면을 나누는 각진 선
    s.line("M 60,44 C 68,62 70,84 64,104", C["stoneS"], 1.6, op=0.9)
    s.line("M 64,104 C 80,110 100,108 120,98", C["stoneS"], 1.4, op=0.8)
    s.line("M 96,70 L 104,82 L 100,92", C["ink"], 1.6)  # 금
    # 이끼 덮개: 꼭대기를 덮고 옆으로 흘러내린다
    moss = ("M 34,62 C 46,42 80,30 108,40 C 122,46 132,58 134,70 C 126,66 122,72 118,78 C 114,70 106,68 100,74 "
            "C 96,64 86,62 80,70 C 74,60 62,60 56,70 C 52,62 42,60 38,72 C 36,68 34,66 34,62 Z")
    s.shape(moss, C["leafM"], C["leafMs"], C["leafMl"], ink=2.2, under=(1, 1.4), sh=(-4, -6), hl=(2, 3))
    s.shape("M 140,86 C 148,78 166,80 172,92 C 166,90 162,94 158,98 C 154,92 146,92 140,96 C 138,92 138,90 140,86 Z",
            C["leafM"], C["leafMs"], C["leafMl"], ink=2, under=(1, 1.2), sh=(-3, -4), hl=(2, 2))
    for x, y in ((50, 56), (74, 46), (98, 44), (118, 54)):  # 이끼 결
        s.line(f"M {x},{y} l 3,-3 M {x+6},{y+2} l 3,-3", C["leafMl"], 1.2, op=0.8)
    s.save("res_boulder.svg")


# ---------------- 설치물 (007) ----------------

def flame_d(cx, by, w, h, s=0.0):
    # 아래가 둥글고 끝이 한쪽으로 휘는 불꽃. s = 끝이 흔들리는 정도
    return (f"M {cx-w/2:.1f},{by:.1f} C {cx-w/2:.1f},{by-h*0.38:.1f} {cx-w*0.22+s*0.5:.1f},{by-h*0.6:.1f} {cx+s:.1f},{by-h:.1f} "
            f"C {cx+w*0.18+s*0.6:.1f},{by-h*0.62:.1f} {cx+w/2:.1f},{by-h*0.42:.1f} {cx+w/2:.1f},{by:.1f} "
            f"C {cx+w*0.3:.1f},{by+h*0.12:.1f} {cx-w*0.3:.1f},{by+h*0.12:.1f} {cx-w/2:.1f},{by:.1f} Z")


def tongue(s, cx, by, w, h, sway):
    s.shape(flame_d(cx, by, w, h, sway), C["fire0"], None, None, ink=2.2, under=(1, 1.4))
    s.raw(f'<path d="{flame_d(cx, by - 1, w * 0.74, h * 0.8, sway * 0.85)}" fill="{C["fire1"]}"/>')
    s.raw(f'<path d="{flame_d(cx, by - 2, w * 0.48, h * 0.58, sway * 0.65)}" fill="{C["fire2"]}"/>')
    s.raw(f'<path d="{flame_d(cx, by - 3, w * 0.24, h * 0.32, sway * 0.4)}" fill="{C["fire3"]}"/>')


def fire(s, cx, by, w, h, frame):
    # 옆 혀 둘(바깥으로 기울어짐) → 가운데 큰 혀. frame마다 흔들림과 높이가 엇갈린다
    k = w / 60
    sway = (0, 6, -5)[frame % 3] * k
    hl, hc, hr = ((0.62, 1.0, 0.5), (0.5, 0.92, 0.64), (0.68, 1.06, 0.46))[frame % 3]
    s.glow(cx, by - h * 0.35, w * 0.95, C["fireGlow"], op=0.4)
    tongue(s, cx - w * 0.3, by, w * 0.5, h * hl, -8 * k + sway * 0.5)
    tongue(s, cx + w * 0.3, by, w * 0.5, h * hr, 8 * k + sway * 0.5)
    tongue(s, cx, by + 2, w * 0.72, h * hc, sway)
    for i, (dx, dy, r) in enumerate(((-w * 0.45, -h * 0.85, 2.2), (w * 0.42, -h * 0.95, 1.8), (w * 0.12, -h * 1.2, 1.5))):
        if (i + frame) % 3 != 2:  # 불티는 프레임마다 몇 개만
            s.raw(f'<circle cx="{cx+dx+sway:.1f}" cy="{by+dy:.1f}" r="{r}" fill="{C["fire2"]}"/>')


def stone_ring(s, cx, cy, rx, ry, n, size, back):
    for i in range(n):
        a = 2 * math.pi * i / n
        if (math.sin(a) < 0) != back:
            continue
        x, y = cx + rx * math.cos(a), cy + ry * math.sin(a)
        r = size * (0.85 + 0.3 * ((i * 37) % 7) / 7)
        s.shape(f"M {x-r:.1f},{y:.1f} C {x-r:.1f},{y-r*0.9:.1f} {x+r:.1f},{y-r*0.9:.1f} {x+r:.1f},{y:.1f} "
                f"C {x+r:.1f},{y+r*0.6:.1f} {x-r:.1f},{y+r*0.6:.1f} {x-r:.1f},{y:.1f} Z",
                C["stone"], C["stoneS"], C["stoneL"], ink=2, under=(1, 1.4), sh=(-3, -3), hl=(2, 2))


def campfire(frame=0, lit=True):
    s = Svg(180, 170, wobble=1.0, seed=11, pad=(20, 40, 20, 0))
    s.raw('<ellipse cx="90" cy="150" rx="66" ry="10" fill="#0b120e" opacity="0.6"/>')
    stone_ring(s, 90, 136, 52, 16, 10, 10, back=True)
    # 숯 바닥
    s.shape("M 50,138 C 60,126 120,126 130,138 C 120,148 60,148 50,138 Z", C["char"], None, None, ink=2, under=None)
    # 원뿔로 기대 세운 장작
    for x0, ang, L in ((52, -48, 64), (128, -132, 64), (70, -70, 58), (110, -112, 58)):
        tf = f"translate({x0},{142}) rotate({ang})"
        col = (C["bark"], C["barkS"], C["barkL"]) if lit else (C["char"], C["char"], C["charL"])
        s.shape(log_d(L, 5), *col, tf=tf, ink=2, under=(1, 1.4), sh=(-2, -3), hl=(1.5, 2))
        if not lit:
            s.line("M 6,-2 L 14,1 M 22,-1 L 30,2 M 40,-2 L 46,1", C["ash"], 1.2, tf=tf, op=0.8)
    if lit:
        fire(s, 90, 128, 52, 78, frame)
    else:
        # 꺼진 불: 재와 가는 연기 한 줄기
        s.shape("M 64,136 C 74,128 106,128 116,136 C 106,142 74,142 64,136 Z", C["ash"], C["charL"], None, ink=1.8, under=None, sh=(-3, -3))
        for x, y in ((78, 134), (96, 132), (104, 136)):
            s.raw(f'<circle cx="{x}" cy="{y}" r="1.6" fill="{C["fire1"]}" opacity="0.8"/>')
        s.line("M 90,124 C 82,108 98,96 88,80 C 82,70 92,60 86,48", C["smoke"], 3, op=0.35)
    stone_ring(s, 90, 136, 52, 16, 10, 10, back=False)
    s.save(f"obj_campfire_{frame}.svg" if lit else "obj_campfire_out.svg")


def shelter():
    # 거처: 두 기둥을 X자로 엮고 큰 잎을 비늘처럼 덮은 오두막. 앞의 어두운 입구로 들어가 잔다
    s = Svg(320, 260, wobble=1.2, seed=12)
    s.raw('<ellipse cx="160" cy="236" rx="132" ry="12" fill="#0b120e" opacity="0.6"/>')
    roof = "M 160,40 L 286,232 L 34,232 Z"
    s.shape(roof, C["leafB"], C["leafBs"], None, ink=2.6, sh=(-10, -4))
    # 입구 안쪽 어둠 + 바닥 깔개(엮은 섬유)
    s.shape("M 160,104 L 208,232 L 112,232 Z", C["hood"], None, None, ink=2.4, under=None)
    s.shape("M 128,232 L 136,214 L 186,214 L 194,232 Z", C["plume"], C["plumeS"], None, ink=1.8, under=None, sh=(-3, -3))
    s.line("M 140,222 L 182,222 M 134,228 L 188,228", C["plumeS"], 1.1)
    # 잎 지붕: 아래 줄부터 깔고 위 줄이 덮는다. 왼쪽 비탈은 왼쪽 아래로, 오른쪽 비탈은 오른쪽 아래로
    # 지붕 잎: 지붕 삼각형 안(입구 제외)을 격자로 훑어 비늘처럼 촘촘히 깐다.
    # 위 줄부터 깔아 아래 줄 잎이 위 줄 끝을 덮게 한다.
    for row, y in enumerate(range(52, 232, 15)):
        half_roof = 126 * (y - 40) / 192
        half_open = 48 * (y - 104) / 128 + 6 if y > 98 else -1
        for side in (-1, 1):
            d = half_open + 4 + (row % 2) * 9
            while d < half_roof - 4:
                x = 160 + side * d
                ang = 180 - 58 if side < 0 else 58  # 지붕 비탈을 따라 눕힌다
                tone = ("leafM", "leafF", "leafB")[(int(d) // 18 + row) % 3]
                leaf(s, x, y - 6, ang, 30, 11, -4 if side < 0 else 4, tone)
                d += 18
    # 엇갈린 두 기둥
    for x0, ang in ((58, -61.5), (262, -118.5)):
        tf = f"translate({x0},{236}) rotate({ang})"
        s.shape(log_d(232, 6.5), C["bark"], C["barkS"], C["barkL"], tf=tf, ink=2.2, sh=(-3, -4), hl=(2, 2))
        s.line("M 40,-2 C 80,-3 120,0 160,-2 M 60,3 C 110,2 150,4 200,2", C["ink"], 1.2, tf=tf, op=0.7)
    # 꼭대기 밧줄 묶음 + 늘어진 매듭 + 작은 자홍 천 깃발 (강조 한 곳)
    s.line("M 148,48 L 172,62 M 172,48 L 148,62 M 150,44 L 170,44", C["ink"], 5.4)
    s.line("M 148,48 L 172,62 M 172,48 L 148,62 M 150,44 L 170,44", C["rope"], 2.4)
    s.line("M 166,60 C 168,70 164,78 168,86", C["ink"], 4)
    s.line("M 166,60 C 168,70 164,78 168,86", C["rope"], 1.8)
    s.line("M 178,30 L 196,8", C["ink"], 4.4)
    s.line("M 178,30 L 196,8", C["barkL"], 2)
    s.shape("M 194,10 C 206,10 214,14 226,12 C 220,18 222,24 228,30 C 216,30 206,26 196,24 Z",
            C["mag"], C["magS"], C["magL"], ink=2, under=(0.8, 1.2), sh=(-3, -3), hl=(2, 2))
    s.save("obj_shelter.svg")


def rain_collector(full=False):
    # 빗물받이: 통나무를 파낸 물통 위에 큰 잎 깔때기를 두 기둥으로 받쳐 둔다
    s = Svg(170, 190, wobble=1.0, seed=13)
    s.raw('<ellipse cx="85" cy="176" rx="68" ry="9" fill="#0b120e" opacity="0.6"/>')
    for x in (34, 136):  # 기둥
        s.shape(f"M {x-4},{168} L {x-4},{46} C {x-4},{42} {x+4},{42} {x+4},{46} L {x+4},{168} Z",
                C["bark"], C["barkS"], C["barkL"], ink=2, sh=(-3, -1), hl=(1.5, 0))
    # 잎 깔때기: 가운데 뒤 잎 → 양옆 잎이 가운데 아래로 모인다
    leaf(s, 85, 34, 90, 62, 22, 0, "leafB")
    leaf(s, 36, 52, 38, 68, 20, 6, "leafM")
    leaf(s, 134, 52, 142, 68, 20, -6, "leafM")
    s.line("M 30,52 L 42,56 M 128,56 L 140,52", C["ink"], 5)
    s.line("M 30,52 L 42,56 M 128,56 L 140,52", C["rope"], 2.2)
    # 물방울 줄
    for i, y in enumerate((104, 116, 128) if full else (106,)):
        s.shape(f"M 85,{y-5} C 89,{y} 89,{y+4} 85,{y+4} C 81,{y+4} 81,{y} 85,{y-5} Z",
                C["waterL"], C["water"], None, ink=1.4, under=None, sh=(2, 2))
    # 파낸 통나무 물통
    s.shape("M 28,142 C 28,136 142,136 142,142 L 138,164 C 136,172 34,172 32,164 Z",
            C["bark"], C["barkS"], C["barkL"], ink=2.4, sh=(-6, -4), hl=(2, 2))
    s.shape("M 34,142 C 34,137 136,137 136,142 C 136,148 34,148 34,142 Z",
            C["water"] if full else C["char"], C["hood"] if full else None, None, ink=1.8, under=None, sh=(0, -2))
    if full:
        s.line("M 50,141 C 70,139 90,139 108,141", C["waterL"], 1.6, op=0.85)
    s.line("M 40,154 C 70,158 100,158 130,154", C["ink"], 1.3, op=0.7)
    s.line("M 30,150 L 140,150", C["ink"], 4.6)
    s.line("M 30,150 L 140,150", C["rope"], 2)
    s.save("obj_rain_collector_full.svg" if full else "obj_rain_collector.svg")


def beacon(lit=False):
    # 구조 봉화: 돌 받침 위에 통나무를 원뿔로 세우고 밧줄로 두 번 감은 높은 더미. 꼭대기에 신호 깃발
    s = Svg(240, 360, wobble=1.2, seed=14, pad=(90 if lit else 30, 130 if lit else 0, 90 if lit else 30, 0))
    s.raw('<ellipse cx="120" cy="344" rx="96" ry="12" fill="#0b120e" opacity="0.6"/>')
    stone_ring(s, 120, 334, 84, 10, 12, 11, back=True)
    apex = (120, 70)
    bases = [46 + i * 21 for i in range(8)]
    order = [0, 7, 1, 6, 2, 5, 3, 4]  # 바깥부터 깔아 가운데가 앞에 오게
    for idx in order:
        bx, by = bases[idx], 336
        dx, dy = apex[0] - bx, apex[1] - by
        L = math.hypot(dx, dy) + 14
        ang = math.degrees(math.atan2(dy, dx))
        col = (C["barkL"], C["bark"], "#7a6553") if idx in (2, 3, 4, 5) else (C["bark"], C["barkS"], C["barkL"])
        s.shape(log_d(L, 10 - abs(idx - 3.5) * 0.8), *col, tf=f"translate({bx},{by}) rotate({ang:.1f})", ink=2.2, sh=(-3, -4), hl=(2, 2))
    # 사이사이 꽂힌 나뭇가지
    for d in ("M 70,250 L 46,226 M 62,262 L 40,250", "M 170,246 L 196,222 M 176,262 L 200,252",
              "M 96,160 L 80,138 M 146,164 L 164,140"):
        s.line(d, C["ink"], 4)
        s.line(d, C["driftS"], 1.8)
    # 밧줄 두 바퀴
    for y, half in ((176, 34), (270, 64)):
        d = f"M {120-half},{y} C {120-half/2},{y+8} {120+half/2},{y+8} {120+half},{y}"
        s.line(d, C["ink"], 6)
        s.line(d, C["rope"], 2.8)
        s.line(f"M {120-half*0.6:.0f},{y+4} l 3,-3 M {120:.0f},{y+6} l 3,-3 M {120+half*0.6:.0f},{y+4} l 3,-3", C["ropeS"], 1.2)
    stone_ring(s, 120, 334, 84, 10, 12, 11, back=False)
    if lit:
        for x, y, r in ((96, 24, 26), (130, 4, 30), (108, -12, 22)):
            s.raw(f'<circle cx="{x}" cy="{y}" r="{r}" fill="{C["smoke"]}" opacity="0.28" filter="url(#blur)"/>')
        fire(s, 120, 140, 120, 180, 0)
    else:
        # 꼭대기 마른 억새 다발 + 신호 깃발
        for ang in (-120, -100, -80, -60):
            leaf(s, 120, 76, ang, 30, 5, 0, "reed", vein=False)
        s.line("M 122,82 L 128,12", C["ink"], 5)
        s.line("M 122,82 L 128,12", C["barkL"], 2.4)
        s.shape("M 127,14 C 144,10 156,18 172,14 C 166,24 168,32 176,40 C 160,42 146,36 130,38 Z",
                C["mag"], C["magS"], C["magL"], ink=2.2, under=(1, 1.4), sh=(-4, -4), hl=(2, 2))
    s.save("obj_beacon_lit.svg" if lit else "obj_beacon.svg")


if __name__ == "__main__":
    for f in range(3):
        campfire(f, True)
    campfire(0, False)
    shelter()
    rain_collector(False)
    rain_collector(True)
    beacon(False)
    beacon(True)
    tree()
    player()
    tree_stump()
    palm(True)
    palm(False)
    driftwood()
    reeds(True)
    reeds(False)
    berry_vine(True)
    berry_vine(False)
    boulder()
    print("svg written")
