"""동작 프레임의 비율을 걷기(컷아웃) 기준에 숫자로 맞춘다.

생성기는 기준 그림을 붙여도 다리를 조금씩 길게 그린다. 그래서 자른 뒤에
① 치마 끝 아래(다리)만 세로로 줄여 기준 다리 비율에 맞추고
② 전체를 발 기준으로 키워·줄여 방향별 기준 키에 맞춘다.
시트(동작 하나) 안에서는 첫 프레임에서 잰 같은 값을 모든 프레임에 써서 동작이 흔들리지 않게 한다.

    python tools/artloop/fix_proportions.py <프레임 폴더> <접두어(예: FrontGather)>
반드시 frame_sheet.py slice 직후의 프레임에 한 번만 쓴다(두 번 쓰면 두 번 줄어든다).
"""
import sys
from pathlib import Path
import numpy as np
from PIL import Image

ROOT = Path(__file__).resolve().parents[2]
REF = ROOT / "docs/art/guides/ribbon_proportion_ref.png"  # 걷기 컷아웃 앞·옆·뒤 (같은 배율)
DIRS = {"front": 0, "side": 1, "back": 2}


def red_rows(a):
    op = a[..., 3] > 128
    r, g, b = a[..., 0].astype(int), a[..., 1].astype(int), a[..., 2].astype(int)
    cnt = (op & (r >= g + 40) & (r >= b + 45) & (r > 90)).sum(1)  # 치마 붉은색만(머리·피부·장화는 R-G가 30 아래)
    return op, cnt


def measure(im):
    """(맨 위, 치마 끝, 발 끝) 행. 치마 끝 = 아래쪽에서 붉은 옷 줄이 끝나는 행."""
    a = np.asarray(im.convert("RGBA"))
    op, cnt = red_rows(a)
    ys = np.where(op.any(1))[0]
    top, bot = int(ys[0]), int(ys[-1])
    lim = max(3, cnt.max() * 0.25)
    hem = max(y for y in range(len(cnt)) if cnt[y] > lim)
    return top, hem, bot


def ref_targets():
    im = Image.open(REF).convert("RGBA")
    w = im.width // 3
    out = {}
    for d, i in DIRS.items():
        top, hem, bot = measure(im.crop((i * w, 0, (i + 1) * w, im.height)))
        out[d] = dict(H=bot - top + 1, leg=(bot - hem) / (hem - top))
    return out


def direction(prefix):
    p = prefix.lower()
    return "front" if p.startswith("front") else "back" if p.startswith("back") else "side"


def over(dst, src, x, y):
    """src를 (x, y)에 덮는다. 음수 위치는 잘라서 처리한다(paste+mask는 가장자리 알파가 두 번 곱해진다)."""
    cx, cy = max(0, -x), max(0, -y)
    src = src.crop((cx, cy, min(src.width, dst.width - x), min(src.height, dst.height - y)))
    if src.width > 0 and src.height > 0:
        dst.alpha_composite(src, (x + cx, y + cy))


def warp(im, hem, bot, s, k, fx):
    """치마 끝 아래 행을 s배로 눌러 발 쪽으로 붙이고, 발(fx, bot) 기준으로 전체를 k배."""
    W, H = im.size
    upper = im.crop((0, 0, W, hem))
    legs = im.crop((0, hem, W, bot + 1))
    nl = max(1, round(legs.height * s))
    legs = legs.resize((W, nl), Image.LANCZOS)
    mid = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    over(mid, legs, 0, bot + 1 - nl)
    over(mid, upper, 0, bot + 1 - nl - hem)
    big = mid.resize((round(W * k), round(H * k)), Image.LANCZOS)
    out = Image.new("RGBA", (W, H), (0, 0, 0, 0))
    over(out, big, round(fx - fx * k), round((bot + 1) - (bot + 1) * k))
    return out


def fix(folder, prefix, base_h=None):
    files = sorted(Path(folder).glob(f"{prefix}_*.png"))
    ref = ref_targets()
    d = direction(prefix)
    first = Image.open(files[0]).convert("RGBA")
    top, hem, bot = measure(first)
    leg, upper = bot - hem, hem - top
    s = min(1.0, ref[d]["leg"] * upper / leg)  # 다리만 기준 비율로 (늘리지는 않는다)
    newH = upper + leg * s
    # 기준 키: 앞 채집 첫 프레임 키(base_h)를 앞 기준으로 보고 방향별 기준 키 비율을 곱한다
    k = 1.0 if base_h is None else base_h * ref[d]["H"] / ref["front"]["H"] / newH
    a = np.asarray(first)
    xs = np.where(a[bot - max(1, (bot - top) // 7):bot + 1, :, 3].max(0) > 128)[0]
    fx = (xs[0] + xs[-1]) / 2
    for f in files:
        im = Image.open(f).convert("RGBA")
        _, h, b = measure(im)
        warp(im, h, b, s, k, fx).save(f)
    print(f"{prefix}: 방향 {d}, 다리 {leg / upper:.2f}→{ref[d]['leg']:.2f} (×{s:.2f}), 전체 ×{k:.2f}, {len(files)}장")


if __name__ == "__main__":
    fix(sys.argv[1], sys.argv[2], float(sys.argv[3]) if len(sys.argv) > 3 else None)
