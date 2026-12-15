"""확정 시안을 컷아웃 부위로 나눈다 (CHAR-02).

    python tools/artloop/rig_cut.py overlay   # 부위 경계를 색으로 겹친 확인 그림
    python tools/artloop/rig_cut.py guide     # (쓰지 않음) 부위 시트 안내 + 칸 정보 json
    python tools/artloop/rig_cut.py parts     # 시안을 그대로 잘라 부위 PNG + 리그 배치 json 을 만든다

부위 그림은 새로 그리지 않고 확정 시안을 그대로 자른다(그림체·색이 시안과 100% 같게, CHAR-02).
가려졌던 곳: 앞머리·묶은 머리 밑은 머리에 원래 그림을 남기고(움직임이 작다), 팔에 가려진 몸통·치마는
주변 그림으로 메우고(cv2.inpaint), 관절은 아래 조각이 위 조각을 몇 px 겹쳐 가져가고,
치마 속 허벅지는 스타킹 윗줄을 늘려 만든다. 옆모습의 먼 팔·다리는 가까운 쪽을 어둡게 복제한다.

경계는 docs/art/guides/ribbon_rig_cuts.json 의 다각형이다. 앞에 적은 부위가 픽셀을 먼저 가져간다.
"""
import json, sys
import cv2
from pathlib import Path
import numpy as np
from PIL import Image, ImageDraw

ROOT = Path(__file__).resolve().parents[2]
GUIDES = ROOT / "docs/art/guides"
MASTER = GUIDES / "Drift30_RibbonTurnaround_master.png"
CUTS = GUIDES / "ribbon_rig_cuts.json"
REVIEW = ROOT / "Unity/Temp/ArtReview"

COLORS = [(230, 60, 60), (60, 160, 230), (240, 200, 40), (120, 220, 90), (200, 90, 220), (250, 140, 40),
          (40, 220, 200), (255, 120, 170), (150, 110, 60), (90, 90, 250), (200, 200, 200), (30, 120, 60),
          (250, 250, 120), (160, 40, 90), (100, 200, 255)]


def load():
    cfg = json.load(open(CUTS, encoding="utf-8"))
    master = Image.open(MASTER).convert("RGBA")
    views = {}
    for name, v in cfg["views"].items():
        x0, x1 = v["x"]
        a = np.asarray(master)
        ys = np.where((a[:, x0:x1, 3] > 16).any(1))[0]
        img = master.crop((x0, ys[0], x1, ys[-1] + 1))
        parts = {}
        for pname, poly in v["parts"].items():
            if isinstance(poly, str):  # "mirror ForearmL"
                src = v["parts"][poly.split()[1]]
                poly = [[v["mirror_x"] - x, y] for x, y in src]
            parts[pname] = poly
        views[name] = (img, parts)
    return views


def assign(img, parts):
    """부위별 마스크. 앞에 적은 부위가 먼저 가져간다."""
    a = np.asarray(img).astype(int)
    op = a[..., 3] > 16
    # 치마·조끼의 붉은 천: 팔 조각에는 넣지 않는다(팔이 옷 앞에 겹친 옆모습에서 옷 조각이 딸려 오지 않게)
    red = (a[..., 0] >= a[..., 1] + 35) & (a[..., 0] >= a[..., 2] + 40)
    taken = np.zeros(op.shape, bool)
    masks = {}
    for pname, poly in parts.items():
        m = Image.new("L", img.size, 0)
        ImageDraw.Draw(m).polygon([tuple(p) for p in poly], fill=255)
        mk = (np.asarray(m) > 0) & op & ~taken
        if pname.startswith(("UpperArm", "Forearm")):
            mk &= ~red
            n, lab, stats, _ = cv2.connectedComponentsWithStats(mk.astype(np.uint8), 8)
            if n > 1:  # 팔 본체(가장 큰 덩어리)만
                mk = lab == (1 + int(np.argmax(stats[1:, cv2.CC_STAT_AREA])))
        masks[pname] = mk
        taken |= mk
    masks["_left"] = op & ~taken  # 어느 부위에도 안 들어간 픽셀(경계 수정 필요)
    return masks


def overlay():
    views = load()
    tiles = []
    for name, (img, parts) in views.items():
        masks = assign(img, parts)
        a = np.asarray(img).astype(float)
        out = a.copy()
        for i, (pname, mk) in enumerate(masks.items()):
            c = (255, 0, 255) if pname == "_left" else COLORS[i % len(COLORS)]
            out[mk, :3] = out[mk, :3] * 0.45 + np.array(c) * 0.55
        t = Image.new("RGBA", img.size, (245, 245, 238, 255))
        t.alpha_composite(Image.fromarray(out.astype(np.uint8), "RGBA"))
        d = ImageDraw.Draw(t)
        for i, (pname, poly) in enumerate(parts.items()):
            d.line([tuple(p) for p in poly] + [tuple(poly[0])], fill=COLORS[i % len(COLORS)] + (255,), width=1)
            cx = sum(p[0] for p in poly) / len(poly); cy = sum(p[1] for p in poly) / len(poly)
            d.text((cx - 12, cy - 5), pname, fill=(0, 0, 0))
        print(name, "남은 픽셀", int(masks["_left"].sum()))
        tiles.append(t)
    W = sum(t.width for t in tiles) + 20 * (len(tiles) + 1); H = max(t.height for t in tiles) + 40
    sheet = Image.new("RGBA", (W, H), (60, 60, 60, 255)); x = 20
    for t in tiles:
        sheet.alpha_composite(t, (x, 20)); x += t.width + 20
    REVIEW.mkdir(parents=True, exist_ok=True)
    sheet.save(REVIEW / "rig_cut_overlay.png")
    print(REVIEW / "rig_cut_overlay.png")


SHEET_W, SHEET_H, PAD = 1536, 1024, 26


def pieces():
    """(모습, 부위, 잘린 조각 그림, 모습 안 상자) 목록."""
    out = []
    for vname, (img, parts) in load().items():
        masks = assign(img, parts)
        a = np.asarray(img)
        for pname in parts:
            mk = masks[pname]
            if not mk.any():
                continue
            ys, xs = np.where(mk)
            box = (int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1)
            b = a.copy(); b[~mk, 3] = 0
            out.append((vname, pname, Image.fromarray(b).crop(box), box))
    return out


def pack(items, scale):
    """모습마다 띠 하나씩, 띠 안에서 줄 바꿈하며 왼쪽부터 놓는다. 넘치면 None."""
    slots, y = [], PAD
    for vname in ("front", "side", "back"):
        x, row_h = PAD, 0
        for v, p, im, box in items:
            if v != vname:
                continue
            w, h = round(im.width * scale), round(im.height * scale)
            if x + w + PAD > SHEET_W:
                x, y, row_h = PAD, y + row_h + PAD, 0
            slots.append(dict(view=v, part=p, sheet=[x, y, x + w, y + h], view_box=list(box)))
            x += w + PAD; row_h = max(row_h, h)
        y += row_h + PAD
    return slots if y <= SHEET_H else None


def guide():
    items = pieces()
    scale = 1.0
    while (slots := pack(items, scale)) is None:
        scale -= 0.02
    sheet = Image.new("RGBA", (SHEET_W, SHEET_H), (0, 0, 0, 0))
    for (v, p, im, box), s in zip(items, slots):
        x0, y0, x1, y1 = s["sheet"]
        sheet.alpha_composite(im.resize((x1 - x0, y1 - y0), Image.LANCZOS), (x0, y0))
    sheet.save(GUIDES / "ribbon_rig_parts_guide.png")
    json.dump(dict(scale=scale, slots=slots), open(GUIDES / "ribbon_rig_parts_slots.json", "w", encoding="utf-8"),
              ensure_ascii=False, indent=1)
    print("배율", round(scale, 2), "조각", len(slots))


OUT = ROOT / "Unity/Assets/Art/Sprites/Player/Ribbon"
LAYOUT = GUIDES / "ribbon_rig_layout.json"
VIEW_DIR = {"front": "Front", "side": "Side", "back": "Back"}


def dilate(mk, r):
    k = cv2.getStructuringElement(cv2.MORPH_ELLIPSE, (2 * r + 1, 2 * r + 1))
    return cv2.dilate(mk.astype(np.uint8), k) > 0


def hull(mk):
    ys, xs = np.where(mk)
    if len(xs) < 3:
        return mk
    pts = np.stack([xs, ys], 1).astype(np.int32)
    h = np.zeros(mk.shape, np.uint8)
    cv2.fillConvexPoly(h, cv2.convexHull(pts), 1)
    return h > 0


def inpaint(rgba, own, hole):
    """own 픽셀만 아는 그림에서 hole 을 주변 그림으로 메운다."""
    rgb = rgba[..., :3].copy()
    mean = rgb[own].mean(0) if own.any() else np.array([0, 0, 0])
    rgb[~own] = mean
    bgr = cv2.cvtColor(rgb.astype(np.uint8), cv2.COLOR_RGB2BGR)
    fixed = cv2.inpaint(bgr, (hole & ~own).astype(np.uint8) * 255, 5, cv2.INPAINT_TELEA)
    out = rgba.copy()
    out[hole & ~own, :3] = cv2.cvtColor(fixed, cv2.COLOR_BGR2RGB)[hole & ~own]
    out[hole & ~own, 3] = 255
    return out


INK = np.array([26, 17, 14])  # 바이블 먹선 #1a110e


def fill_shift(rgba, own, hole, shape):
    """구멍을 가로로 가장 가까운 자기 옷감 픽셀로 채운다(무늬·주름 결이 이어지게).
    shape(볼록 껍질) 경계에 닿는 구멍 픽셀에는 먹선을 다시 긋는다."""
    out = rgba.copy()
    H, W = own.shape
    cx = np.where(own)[1].mean()
    c = rgba.astype(int)
    cloth = own & (c[..., 0] >= c[..., 1] + 35) & (c[..., 0] >= c[..., 2] + 40)  # 먹선·주름선은 끌어오지 않는다
    src = cloth if cloth.sum() > 50 else own
    med = np.median(c[src][:, :3], 0)
    ys, xs = np.where(hole & ~own)
    rows = {}
    for y, x in zip(ys, xs):
        if y not in rows:
            rows[y] = np.where(src[y])[0]
        cand = rows[y]
        if len(cand) == 0:
            out[y, x, :3] = med; continue
        # 가장 가까운 옷감 경계에서 거울처럼 접어 가져온다: 한 픽셀만 늘이면 가로 줄무늬가 생긴다
        sx = cand[np.argmin(np.abs(cand - x))]
        m = 2 * sx - x
        out[y, x] = rgba[y, cand[np.argmin(np.abs(cand - m))]]
    edge = shape & ~cv2.erode(shape.astype(np.uint8), np.ones((7, 7), np.uint8)).astype(bool)
    e = hole & ~own & edge
    out[e, :3] = INK; out[hole & ~own, 3] = 255
    return out


def contact(mk, other):
    """mk 가운데 other 와 맞닿은 픽셀들의 평균 위치(관절)."""
    t = mk & dilate(other, 2)
    if not t.any():
        return None
    ys, xs = np.where(t)
    return [float(xs.mean()), float(ys.mean())]


def underlay(cfg, size, ref):
    """가려진 곳 밑그림: 따로 받은 부위 그림을 구간별로 늘려 시안 자리에 놓고 색을 시안에 맞춘다.
    시안에서 보이는 픽셀은 그대로 두고, 팔·머리에 가려졌던 곳만 이 그림으로 채운다."""
    src = Image.open(ROOT / cfg["src"]).convert("RGBA")
    out = Image.new("RGBA", size, (0, 0, 0, 0))
    for sb, db in cfg["segments"]:
        piece = src.crop(sb).resize((db[2] - db[0], db[3] - db[1]), Image.LANCZOS)
        out.alpha_composite(piece, (db[0], db[1]))
    u = np.asarray(out).copy()

    def cloth(a):
        c = a.astype(int)
        return (c[..., 0] >= c[..., 1] + 35) & (c[..., 0] >= c[..., 2] + 40) & (c[..., 3] > 200)
    # 색 맞춤(Reinhard, Lab): 받은 그림의 옷감 색 분포를 시안 옷감 분포로 옮긴다
    l1 = cv2.cvtColor(u[..., :3], cv2.COLOR_RGB2LAB).astype(float)
    l2 = cv2.cvtColor(ref[..., :3], cv2.COLOR_RGB2LAB).astype(float)
    c1, c2, op = cloth(u), cloth(ref), u[..., 3] > 0
    for k in range(3):
        s1, s2 = l1[..., k][c1], l2[..., k][c2]
        l1[..., k][op] = (l1[..., k][op] - s1.mean()) * (s2.std() / max(s1.std(), 1)) + s2.mean()
    u[..., :3] = cv2.cvtColor(np.clip(l1, 0, 255).astype(np.uint8), cv2.COLOR_LAB2RGB)
    u[..., 3] = np.where(u[..., 3] > 128, 255, 0)
    return u


def seal(vname, a, op, layers, order, steps=12):
    """어느 부위에도 들지 않은 시안 픽셀을 한 겹씩 이웃 부위로 넘긴다(이웃이 여럿이면 가장 뒤 부위)."""
    cover = np.zeros(op.shape, bool)
    for _, mk, _ in layers.values():
        cover |= mk
    hole = (a[..., 3] > 128) & ~cover
    names = sorted(layers, key=lambda n: order.get(n, 5))  # 뒤 부위부터
    k = np.ones((3, 3), np.uint8)
    total = int(hole.sum())
    for _ in range(steps):
        if not hole.any():
            break
        for n in names:
            layer, mk, own = layers[n]
            grab = hole & cv2.dilate(mk.astype(np.uint8), k).astype(bool)
            if grab.any():
                layer[grab] = a[grab]
                mk |= grab
                hole &= ~grab
    print(vname, "빈틈", total, "→ 남음", int(hole.sum()))


def parts():
    cfg = json.load(open(CUTS, encoding="utf-8")); rig = cfg["rig"]
    layout = {"ppu_hint": "시안 픽셀 기준. 리그 조립에서 PPU로 화면 키를 맞춘다", "views": {}}
    for vname, (img, polys) in load().items():
        a = np.asarray(img).copy()
        op = a[..., 3] > 16
        masks = assign(img, polys)
        layers = {}
        und = rig.get("underlay", {}).get(vname)
        u = underlay(und, img.size, a) if und else None
        for pname in polys:
            own = masks[pname]
            mk = own.copy()
            px = a.copy()
            # 1) 위에 얹힌 부위 밑 그림을 남긴다 (앞머리·묶은 머리 밑의 머리)
            for top, under in rig["keep_under"].items():
                if under == pname and top in masks:
                    mk |= masks[top]
            # 2) 팔 등에 가려진 곳을 메운다 (몸통·치마): 자기 그림의 볼록 껍질 안만
            if pname in rig["fill"]:
                cover = np.zeros(op.shape, bool)
                for o in rig["fill"][pname]:
                    if o in masks:
                        cover |= masks[o]
                c = a.astype(int)
                cloth = own & (c[..., 0] >= c[..., 1] + 35) & (c[..., 0] >= c[..., 2] + 40)
                shape = dilate(hull(cloth), 5) if cloth.sum() > 50 else hull(own)
                own = own & shape  # 옷감 밖에 남은 팔·장갑 먹선 조각은 버린다
                mk &= shape | ~masks[pname]
                if u is not None and pname in und["parts"]:
                    lo, hi = und["parts"][pname]
                    band = np.zeros(op.shape, bool); band[lo:hi] = True
                    # 받은 그림은 윤곽(모양)만 쓴다. 속은 시안 옷감을 옮겨 칠해 그림체·색을 시안과 같게 한다
                    shape = hull(own | (band & (u[..., 3] > 0)))
                    # 옷감 위쪽(목·옷깃)은 껍질로 잘리지 않게 시안 픽셀을 그대로 둔다
                    top = np.where(cloth)[0].min() + 3
                    own = own | (masks[pname] & (np.arange(op.shape[0])[:, None] < top))
                    mk = own.copy()
                    oy = np.where(own)[0]
                    shape[oy.max() + 1:] = False  # 받은 그림이 시안 치마 끝보다 길어도 자른다
                    shape[:oy.min()] = False  # 목 위(머리 밑)로는 올라가지 않는다
                    mk = own.copy()
                    hole = shape & (cover | masks[pname]) & ~own
                    if und.get("paint", {}).get(pname):
                        # 넓게 가려진 곳(옆 몸통 뒤쪽)은 옮겨 칠하면 줄무늬가 생겨 받은 그림을 그대로 칠한다
                        add = hole & (u[..., 3] > 0)
                        px[add] = u[add]
                        edge = shape & ~cv2.erode(shape.astype(np.uint8), np.ones((7, 7), np.uint8)).astype(bool)
                        px[add & edge, :3] = INK
                        mk |= add; hole = hole & ~add
                else:
                    hole = shape & cover & ~own
                if hole.any():
                    px = fill_shift(px, own, hole, shape)
                    mk |= hole
            # 3) 관절 겹침: 부모 조각의 맞닿은 부분을 몇 px 함께 가져간다
            par = rig["parent"].get(pname)
            if par in masks and par not in ("Torso", "Hips") and pname not in ("Bangs", "Ponytail"):
                mk |= masks[par] & dilate(own, rig["joint_overlap"])
            # 4) 허벅지는 치마 속으로 스타킹을 늘린다
            if pname.startswith("Thigh") and own.any():
                ys, xs = np.where(own)
                top = ys.min(); n = rig["thigh_extend"]
                row = own[top]
                for k in range(1, n + 1):
                    if top - k < 0:
                        break
                    px[top - k][row] = a[top][row]
                    px[top - k][row, 3] = 255
                    mk[top - k] |= row
            layer = px.copy(); layer[~mk, 3] = 0
            layers[pname] = (layer, mk, own)
        # 관절 위치(모습 안 좌표)
        joints = {}
        for pname, (layer, mk, own) in layers.items():
            par = rig["parent"].get(pname)
            j = None
            if pname.startswith("Thigh") or pname == "Bangs":
                ys, xs = np.where(mk); j = [float(xs.mean()), float(ys.min())]
            elif par in masks:
                j = contact(own, masks[par])
            if j is None:
                if pname == "Torso" and "Skirt" in masks:
                    j = contact(own, masks["Skirt"])
                elif pname == "Skirt" and "Torso" in masks:
                    j = contact(own, masks["Torso"])
            if j is None:
                ys, xs = np.where(own); j = [float(xs.mean()), float(ys.min())]
            joints[pname] = j
        # 5) 빈틈 메우기: 시안에 칠해져 있는데 어느 부위에도 들지 않은 픽셀(다각형 경계 사이 1~8px 틈,
        #    치마 바깥 먹선)을 맞닿은 부위 중 가장 뒤(그리는 순서가 낮은) 부위에 붙인다.
        #    뒤 부위에 붙여야 팔이 움직일 때 몸통 조각이 팔을 따라가지 않는다 (CHAR-02 T005)
        seal(vname, a, op, layers, rig["order"][vname])
        # 옆모습 먼 팔·다리 = 가까운 쪽을 어둡게 복제
        if vname == "side":
            dx, dy = rig["side_far_offset"]
            for far, near in rig["side_far_copy"].items():
                layer, mk, own = layers[near]
                f = layer.copy(); f[..., :3] = (f[..., :3] * rig["side_far_shade"]).astype(np.uint8)
                f = np.roll(f, (dy, dx), (0, 1))
                layers[far] = (f, np.roll(mk, (dy, dx), (0, 1)), np.roll(own, (dy, dx), (0, 1)))
                joints[far] = [joints[near][0] + dx, joints[near][1] + dy]
        # 발 가운데 = 바닥 기준(Root)
        feet = np.where(op)[0].max()
        bx = [joints[k][0] for k in joints if k.startswith("Boot")]
        root = [float(sum(bx) / len(bx)), float(feet)]
        hips = joints.get("Skirt", root)
        d = OUT / VIEW_DIR[vname]; d.mkdir(parents=True, exist_ok=True)
        info = {"root": root, "hips": hips, "size": list(img.size), "parts": {}}
        for pname, (layer, mk, own) in layers.items():
            ys, xs = np.where(mk)
            x0, y0, x1, y1 = int(xs.min()), int(ys.min()), int(xs.max()) + 1, int(ys.max()) + 1
            Image.fromarray(layer).crop((x0, y0, x1, y1)).save(d / f"{pname}.png")
            jx, jy = joints[pname]
            info["parts"][pname] = {
                "parent": rig["parent"].get(pname, "Hips"),
                "order": rig["order"][vname].get(pname, 5),
                "joint": [round(jx, 1), round(jy, 1)],
                "box": [x0, y0, x1, y1],
                # Unity 스프라이트 기준점(0~1, 아래가 0): 관절 위치
                "pivot": [round((jx - x0) / (x1 - x0), 4), round(1 - (jy - y0) / (y1 - y0), 4)],
            }
        layout["views"][vname] = info
        print(vname, len(layers), "부위 →", d)
    json.dump(layout, open(LAYOUT, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    print(LAYOUT)


def assemble():
    """잘라 낸 부위를 배치 정보대로 다시 붙여 본다(원래 시안과 같아야 한다)."""
    layout = json.load(open(LAYOUT, encoding="utf-8"))
    tiles = []
    for vname, info in layout["views"].items():
        W, H = info["size"]
        canvas = Image.new("RGBA", (W, H), (0, 0, 0, 0))
        for pname, pi in sorted(info["parts"].items(), key=lambda t: t[1]["order"]):
            im = Image.open(OUT / VIEW_DIR[vname] / f"{pname}.png")
            canvas.alpha_composite(im, tuple(pi["box"][:2]))
        tiles.append(canvas)
    W = sum(t.width for t in tiles) + 20 * 4; H = max(t.height for t in tiles) + 40
    sheet = Image.new("RGBA", (W, H), (58, 56, 42, 255)); x = 20
    for t in tiles:
        sheet.alpha_composite(t, (x, 20)); x += t.width + 20
    sheet.save(REVIEW / "rig_assembled.png"); print(REVIEW / "rig_assembled.png")


def render_pose(vname, angles, offsets=None):
    """부위 각도(도, 반시계 +)로 자세를 만들어 본다. 자식은 부모의 회전을 따른다."""
    layout = json.load(open(LAYOUT, encoding="utf-8")); info = layout["views"][vname]
    offsets = offsets or {}
    P = info["parts"]
    def mat(pname):
        if pname not in P:
            return np.eye(3)
        jx, jy = P[pname]["joint"]
        ang = np.radians(-angles.get(pname, 0.0))  # 그림 좌표(y 아래)라 부호를 뒤집는다
        c, s_ = np.cos(ang), np.sin(ang)
        ox, oy = offsets.get(pname, (0, 0))
        T = np.array([[1, 0, jx + ox], [0, 1, jy + oy], [0, 0, 1]]) @ np.array([[c, -s_, 0], [s_, c, 0], [0, 0, 1]]) @ np.array([[1, 0, -jx], [0, 1, -jy], [0, 0, 1]])
        return mat(P[pname]["parent"]) @ T
    W, H = info["size"]
    canvas = Image.new("RGBA", (W + 200, H + 100), (0, 0, 0, 0))
    shift = np.array([[1, 0, 100], [0, 1, 50], [0, 0, 1]])
    for pname, pi in sorted(P.items(), key=lambda t: t[1]["order"]):
        im = Image.open(OUT / VIEW_DIR[vname] / f"{pname}.png").convert("RGBA")
        x0, y0 = pi["box"][:2]
        M = shift @ mat(pname) @ np.array([[1, 0, x0], [0, 1, y0], [0, 0, 1]])
        inv = np.linalg.inv(M)
        canvas.alpha_composite(im.transform(canvas.size, Image.AFFINE, tuple(inv[:2].ravel()), Image.BICUBIC))
    return canvas


def stress():
    poses = {
        "front": {"UpperArmL": -70, "ForearmL": -50, "UpperArmR": 40, "ForearmR": 60, "ThighL": -25, "ShinL": 40, "Ponytail": 8, "Head": 6},
        "side": {"UpperArmL": 70, "ForearmL": 60, "UpperArmR": -40, "ThighL": 30, "ShinL": -45, "ThighR": -25, "Ponytail": -8, "Head": -5},
        "back": {"UpperArmL": -70, "ForearmL": -50, "UpperArmR": 70, "ForearmR": 50, "ThighR": 25, "ShinR": -40, "Ponytail": -8},
    }
    tiles = [render_pose(v, a) for v, a in poses.items()]
    W = sum(t.width for t in tiles); H = max(t.height for t in tiles)
    sheet = Image.new("RGBA", (W, H), (58, 56, 42, 255)); x = 0
    for t in tiles:
        sheet.alpha_composite(t, (x, 0)); x += t.width
    sheet.save(REVIEW / "rig_stress.png"); print(REVIEW / "rig_stress.png")


if __name__ == "__main__":
    {"stress": stress, "overlay": overlay, "guide": guide, "parts": parts, "assemble": assemble}[sys.argv[1]]()
