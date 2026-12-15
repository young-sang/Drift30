"""컷아웃 캐릭터 부위를 루프로 다시 그릴 때 쓰는 도구.

guide: 기존 부위를 같은 배율로 한 장(1536x1024)에 늘어놓은 안내 그림과 자르기 칸(json)을 만든다.
    python tools/artloop/cutout_parts.py guide <기존 부위 폴더> <이름> [--mirror]
slice: 루프가 그린 부위 시트를 칸별로 잘라, 기존 부위와 같은 캔버스 자리(K배 해상도)에 넣는다.
    python tools/artloop/cutout_parts.py slice <시트.png> <이름> <기존 부위 폴더> <저장 폴더> [--mirror]

--mirror: ...Left 부위만 그리고 ...Right는 뒤집어 만든다(앞·뒤 모습처럼 좌우 대칭일 때).
같은 배율로 늘어놓는 이유: 부위마다 배율이 다르면 줄였을 때 작은 부위의 먹선만 가늘어진다.
"""
import json, sys
from pathlib import Path
from PIL import Image, ImageOps

ROOT = Path(__file__).resolve().parents[2]
GUIDES = ROOT / "docs/art/guides"
W, H = 1536, 1024
K = 2  # 새 부위 해상도 배율. Unity PPU도 같은 배율로 올린다.
TONE = 0.7  # 기존 부위 평균 색으로 끌어당기는 정도(디자인 색을 지키려고)


def abox(im, th=16):
    return im.getchannel("A").point(lambda v: 255 if v > th else 0).getbbox()


def load_parts(src, mirror):
    names = sorted(p.stem for p in Path(src).glob("*.png"))
    if mirror:
        names = [n for n in names if "Right" not in n]
    ims = {}
    for n in names:
        im = Image.open(Path(src) / f"{n}.png").convert("RGBA")
        ims[n] = im.crop(abox(im))
    return ims


MAX_SCALE = 2.0  # 앞·옆·뒤 모두 같은 배율이어야 방향끼리 먹선 굵기가 같다


def pack(ims):
    """큰 것부터 줄을 채워 배치. 배율은 MAX_SCALE 이하에서 모든 부위가 들어가는 가장 큰 값."""
    order = sorted(ims, key=lambda n: -ims[n].height)
    for s10 in range(round(MAX_SCALE * 10), 5, -1):
        s = s10 / 10
        rows, row, x = [], [], 0
        for n in order:
            w = ims[n].width * s + 50
            if row and x + w > W:
                rows.append(row); row, x = [], 0
            row.append(n); x += w
        rows.append(row)
        total_h = sum(max(ims[n].height * s for n in r) for r in rows) + 90 * (len(rows) + 1)
        if total_h <= H and all(sum(ims[n].width * s + 50 for n in r) <= W for r in rows):
            return s, rows
    sys.exit("부위가 너무 많아 한 장에 들어가지 않습니다.")


def guide(src, name, mirror):
    ims = load_parts(src, mirror)
    s, rows = pack(ims)
    g = Image.new("RGBA", (W, H), (0, 0, 0, 0)); slots = {}
    total_h = sum(max(ims[n].height * s for n in r) for r in rows)
    gap_y = (H - total_h) / (len(rows) + 1); y = gap_y
    for r in rows:
        rs = {n: ims[n].resize((max(1, round(ims[n].width * s)), max(1, round(ims[n].height * s))), Image.LANCZOS) for n in r}
        rh = max(i.height for i in rs.values()); gap = (W - sum(i.width for i in rs.values())) / (len(r) + 1); x = gap
        for n in r:
            im = rs[n]; px, py = round(x), round(y + (rh - im.height) / 2)
            g.paste(im, (px, py), im)
            m = int(min(gap / 2, gap_y / 2, 40))
            slots[n] = [max(0, px - m), max(0, py - m), min(W, px + im.width + m), min(H, py + im.height + m)]
            x += im.width + gap
        y += rh + gap_y
    GUIDES.mkdir(parents=True, exist_ok=True)
    g.save(GUIDES / f"{name}_guide.png")
    json.dump({"scale": s, "slots": slots}, open(GUIDES / f"{name}_slots.json", "w"), indent=1)
    print(f"배율 {s}, 부위 {len(slots)}개 → {GUIDES / (name + '_guide.png')}")


def keep_main(im):
    """시트를 자를 때 섞여 든 작은 얼룩(가장 큰 덩어리의 2% 미만)을 지운다."""
    a = im.getchannel("A"); w, h = a.size; px = a.load()
    seen = bytearray(w * h); comps = []
    for y0 in range(h):
        for x0 in range(w):
            if px[x0, y0] <= 16 or seen[y0 * w + x0]:
                continue
            stack = [(x0, y0)]; seen[y0 * w + x0] = 1; pts = []
            while stack:
                x, y = stack.pop(); pts.append((x, y))
                for nx, ny in ((x + 1, y), (x - 1, y), (x, y + 1), (x, y - 1)):
                    if 0 <= nx < w and 0 <= ny < h and not seen[ny * w + nx] and px[nx, ny] > 16:
                        seen[ny * w + nx] = 1; stack.append((nx, ny))
            comps.append(pts)
    if not comps:
        return im
    big = max(len(c) for c in comps)
    out = im.copy(); op = out.load()
    for c in comps:
        if len(c) < big * 0.02:
            for x, y in c:
                op[x, y] = (0, 0, 0, 0)
    # 아주 흐린(16 이하) 픽셀도 지운다
    for y in range(h):
        for x in range(w):
            if 0 < op[x, y][3] <= 16:
                op[x, y] = (0, 0, 0, 0)
    return out


def mean_rgb(im):
    px = [p for p in im.get_flattened_data() if p[3] > 200]
    if not px:
        return (1, 1, 1)
    return tuple(sum(p[i] for p in px) / len(px) for i in range(3))


def match_tone(new, old):
    """새 부위의 평균 색을 기존 부위 쪽으로 TONE만큼 당긴다(다리 대비·피부색 등 디자인 유지)."""
    mn, mo = mean_rgb(new), mean_rgb(old)
    k = [1 + TONE * (mo[i] / max(mn[i], 1) - 1) for i in range(3)]
    r, g, b, a = new.split()
    r, g, b = (ch.point(lambda v, f=f: max(0, min(255, round(v * f)))) for ch, f in zip((r, g, b), k))
    return Image.merge("RGBA", (r, g, b, a))


def place(part, src, dst, n):
    o = Image.open(Path(src) / f"{n}.png").convert("RGBA"); ob = abox(o)
    part = match_tone(part, o.crop(ob))
    cv = Image.new("RGBA", (o.width * K, o.height * K), (0, 0, 0, 0))
    cv.paste(part.resize(((ob[2] - ob[0]) * K, (ob[3] - ob[1]) * K), Image.LANCZOS), (ob[0] * K, ob[1] * K))
    cv.save(Path(dst) / f"{n}.png")


def slice_sheet(sheet, name, src, dst, mirror):
    Path(dst).mkdir(parents=True, exist_ok=True)
    meta = json.load(open(GUIDES / f"{name}_slots.json"))
    sh = Image.open(sheet).convert("RGBA")
    sx, sy = sh.width / W, sh.height / H
    for n, b in meta["slots"].items():
        c = sh.crop((round(b[0] * sx), round(b[1] * sy), round(b[2] * sx), round(b[3] * sy)))
        c = keep_main(c); bb = abox(c)
        if not bb:
            print(f"{n}: 칸이 비었습니다"); continue
        c = c.crop(bb)
        place(c, src, dst, n)
        if mirror and "Left" in n and (Path(src) / f"{n.replace('Left', 'Right')}.png").exists():
            place(ImageOps.mirror(c), src, dst, n.replace("Left", "Right"))
    print("완료:", dst)


if __name__ == "__main__":
    a = sys.argv[1:]; mirror = "--mirror" in a; a = [x for x in a if x != "--mirror"]
    if a[0] == "guide":
        guide(a[1], a[2], mirror)
    elif a[0] == "slice":
        slice_sheet(a[1], a[2], a[3], a[4], mirror)
