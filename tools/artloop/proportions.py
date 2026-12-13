"""캐릭터 그림의 비율을 잰다: 머리(옷 위까지)·몸통(옷)·다리(치마 끝 아래) 길이를 키에 대한 비율로.
    python tools/artloop/proportions.py <그림.png> ...
옷(붉은 원피스) 색 줄을 기준으로 나눈다. 리본도 붉으므로 맨 아래 붉은 덩어리를 옷으로 본다.
"""
import sys
import numpy as np
from PIL import Image


def measure(im):
    a = np.asarray(im.convert("RGBA")).astype(int)
    op = a[..., 3] > 128
    ys = np.where(op.any(1))[0]
    top, bot = ys[0], ys[-1]; H = bot - top + 1
    r, g, b = a[..., 0], a[..., 1], a[..., 2]
    red = op & (r > g + 18) & (r > b + 18) & (r > 80)
    cnt = red.sum(1)
    rows = cnt > max(3, cnt.max() * 0.15)
    # 붉은 줄 덩어리(작은 틈은 메움)
    clusters, start, gap = [], None, 0
    for y in range(len(rows)):
        if rows[y]:
            if start is None: start = y
            gap = 0; end = y
        elif start is not None:
            gap += 1
            if gap > H * 0.03: clusters.append((start, end)); start = None
    if start is not None: clusters.append((start, end))
    dress = max(clusters, key=lambda c: c[1])
    xs = np.where(op[top:dress[0]].any(0))[0]
    return dict(H=H, head=(dress[0] - top) / H, body=(dress[1] - dress[0]) / H,
                leg=(bot - dress[1]) / H, hairW=(xs[-1] - xs[0]) / H if len(xs) else 0)


if __name__ == "__main__":
    for f in sys.argv[1:]:
        m = measure(Image.open(f))
        print(f"{f.split('/')[-1]:28s} 머리 {m['head']:.2f}  옷 {m['body']:.2f}  다리 {m['leg']:.2f}  머리폭 {m['hairW']:.2f}")
