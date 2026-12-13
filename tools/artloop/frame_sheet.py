"""프레임 애니메이션(한 프레임 = 전신 그림 한 장)을 루프로 다시 그릴 때 쓰는 도구.

guide: 기존 프레임 8장을 4x2 칸(1536x1024)에 같은 배율로 늘어놓은 안내 시트를 만든다.
    python tools/artloop/frame_sheet.py guide <이름> <프레임1.png> ... <프레임8.png>
slice: 루프가 그린 시트를 칸별로 잘라 기존 프레임과 같은 캔버스 크기로 되돌려 저장한다.
    python tools/artloop/frame_sheet.py slice <시트.png> <이름> <저장 폴더>

프레임의 투명 캔버스 전체를 그대로 줄여 넣는다(그림만 잘라 넣지 않는다).
그래야 프레임마다 몸의 위치가 그대로 남아 동작과 발 기준점이 흔들리지 않는다.
"""
import json, sys
from pathlib import Path
import numpy as np
from PIL import Image

sys.path.insert(0, str(Path(__file__).parent))
from cutout_parts import keep_main  # 시트를 자를 때 섞여 든 작은 얼룩 제거

ROOT = Path(__file__).resolve().parents[2]
GUIDES = ROOT / "docs/art/guides"
W, H, COLS, ROWS = 1536, 1024, 4, 2
CW, CH = W // COLS, H // ROWS
REF = ROOT / "docs/images/inbox/Drift30_RibbonFrontGather_v3.png"  # 색 기준(걷기 그림체와 가장 잘 맞은 시트)
TONE = 0.8  # 색 맞춤 강도: 1이면 기준과 완전히 같은 평균·편차, 0이면 그대로
SCALE = 0.57  # 모든 동작에 같은 배율: 동작끼리 먹선 굵기와 캐릭터 크기를 맞추려고


def guide(name, frames):
    g = Image.new("RGBA", (W, H), (0, 0, 0, 0)); slots = []
    for i, f in enumerate(frames):
        im = Image.open(f).convert("RGBA")
        sw, sh = round(im.width * SCALE), round(im.height * SCALE)
        x = (i % COLS) * CW + (CW - sw) // 2; y = (i // COLS) * CH + (CH - sh) // 2
        r = im.resize((sw, sh), Image.LANCZOS)
        gray = Image.merge("RGBA", (*[r.convert("L")] * 3, r.getchannel("A")))  # 옛 색이 새 그림에 남지 않게
        g.paste(gray, (x, y))
        slots.append({"src": str(Path(f).as_posix()), "box": [x, y, x + sw, y + sh], "size": [im.width, im.height]})
    GUIDES.mkdir(parents=True, exist_ok=True)
    g.save(GUIDES / f"{name}_guide.png")
    json.dump(slots, open(GUIDES / f"{name}_slots.json", "w"), indent=1)
    print("안내 시트:", GUIDES / f"{name}_guide.png")


def feet(im):
    """불투명 상자와, 맨 아래 15% 줄의 가로 가운데(발 위치)."""
    a = im.getchannel("A").point(lambda v: 255 if v > 16 else 0); b = a.getbbox()
    h = b[3] - b[1]; low = a.crop((0, b[3] - max(1, h * 15 // 100), a.width, b[3])).getbbox()
    return b, (low[0] + low[2]) / 2


def match_sheet_tone(im, ref=REF, k=TONE):
    """시트마다 머리색·명암이 들쭉날쭉해서, 불투명 부분의 채널 평균·편차를 기준 시트에 맞춘다(Reinhard)."""
    if not Path(ref).exists():
        return im
    a = np.asarray(im).astype(np.float32); r = np.asarray(Image.open(ref).convert("RGBA")).astype(np.float32)
    m, rm = a[..., 3] > 128, r[..., 3] > 128
    src, dst = a[m][:, :3], r[rm][:, :3]
    mu, sd, rmu, rsd = src.mean(0), src.std(0) + 1e-3, dst.mean(0), dst.std(0)
    out = (a[..., :3] - mu) / sd * rsd + rmu
    a[..., :3] = np.clip(a[..., :3] * (1 - k) + out * k, 0, 255)
    return Image.fromarray(a.astype(np.uint8), "RGBA")


def slice_sheet(sheet, name, dst):
    Path(dst).mkdir(parents=True, exist_ok=True)
    slots = json.load(open(GUIDES / f"{name}_slots.json"))
    raw = Image.open(sheet).convert("RGBA")
    if Path(sheet).resolve() != REF.resolve():
        raw = match_sheet_tone(raw)
    sh = raw.resize((W, H), Image.LANCZOS); sx = sy = 1.0
    gd = Image.open(GUIDES / f"{name}_guide.png").convert("RGBA")
    cells = []
    for s in slots:
        b = s["box"]
        # 칸 경계까지 넓혀 자른다: 새 그림이 안내보다 조금 삐져나와도 잘리지 않게
        col, row = (b[0] // CW), (b[1] // CH)
        box = (col * CW, row * CH, (col + 1) * CW, (row + 1) * CH)
        cells.append((s, col, row, keep_main(sh.crop(box)), gd.crop(box)))
    # 생성기는 캐릭터를 조금 크게·낮게 그리는 버릇이 있다. 시트 전체에 같은 배율을 쓰고(동작 크기 유지),
    # 프레임마다 발 위치만 안내 그림에 맞춘다(발 기준점 유지).
    ratios = sorted((feet(g)[0][3] - feet(g)[0][1]) / (feet(c)[0][3] - feet(c)[0][1]) for _, _, _, c, g in cells)
    fit = ratios[len(ratios) // 2]
    for s, col, row, cell, gcell in cells:
        (nb, nfx), (gb, gfx) = feet(cell), feet(gcell)
        scaled = cell.resize((round(cell.width * fit), round(cell.height * fit)), Image.LANCZOS)
        moved = Image.new("RGBA", gcell.size, (0, 0, 0, 0))
        moved.paste(scaled, (round(gfx - nfx * fit), round(gb[3] - nb[3] * fit)), scaled)
        cell = moved
        b = s["box"]
        # 칸 → 원래 캔버스 좌표로: 안내에서 캔버스가 놓였던 자리를 기준으로 되돌린다
        ox, oy = b[0] - col * CW, b[1] - row * CH
        k = 1 / SCALE
        big = cell.resize((round(cell.width / sx * k), round(cell.height / sy * k)), Image.LANCZOS)
        out = Image.new("RGBA", tuple(s["size"]), (0, 0, 0, 0))
        out.paste(big, (-round(ox * k), -round(oy * k)), big)
        out.save(Path(dst) / Path(s["src"]).name)
    print("완료:", dst)


if __name__ == "__main__":
    a = sys.argv[1:]
    if a[0] == "guide":
        guide(a[1], a[2:])
    elif a[0] == "slice":
        slice_sheet(a[1], a[2], a[3])
