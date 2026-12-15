"""아트 요청서 한 장을 Codex($imagegen)로 보내 그림을 받아 오는 루프.

사용:
    python tools/artloop/artloop.py docs/art/requests/<이름>.md [--dry-run]

흐름: 아트 바이블의 프롬프트 블록 + 요청서 → codex exec(정답 레퍼런스 첨부)
      → ~/.codex/generated_images 에서 새 그림 회수 → 여백 정리 → docs/images/inbox/
      → 검토 시트(실제 크기 160px 미리보기 포함) 생성.
Codex에게는 그리기만 맡긴다. 파일 이동은 Codex 샌드박스에서 막히므로 이 스크립트가 한다.
"""
import argparse, os, re, subprocess, sys, time, json
from pathlib import Path
from PIL import Image, ImageDraw, ImageFont

ROOT = Path(__file__).resolve().parents[2]
BIBLE = ROOT / "docs/art/ART_BIBLE.md"
INBOX = ROOT / "docs/images/inbox"
REVIEW = ROOT / "Unity/Temp/ArtReview"
GEN_DIR = Path.home() / ".codex/generated_images"
CELL_PX = 160  # 1080p에서 1칸 크기 (AGENTS.md)
BG = (58, 56, 42)  # 게임 바닥과 비슷한 어두운 올리브

# 바이블 1장의 정답 레퍼런스. 매 요청에 첨부한다.
BASE_REFS = [
    "docs/images/Drift30_2p5D_DarkTerrainAtlas.png",
    "docs/images/Drift30_RibbonRig_Idle.png",
    "Unity/Assets/Art/Sprites/Drift30_Twig.png",
    "Unity/Assets/Art/Sprites/Drift30_Log.png",
    "Unity/Assets/Art/Sprites/Drift30_Pebble.png",
]
# 캐릭터 요청일 때만 더 붙인다(소품 요청에 캐릭터가 섞여 나오는 것을 막으려고).
CHARACTER_REFS = [
    "docs/images/Drift30_RibbonRig_Walk.png",
    # 부위 레퍼런스는 CHAR-02에서 새 부위 한 벌이 확정되면 여기에 넣는다.
]


def read_prompt_block():
    """바이블 9장의 코드 블록을 그대로 꺼낸다. 문구를 고치려면 바이블만 고치면 된다."""
    text = BIBLE.read_text(encoding="utf-8")
    sec = text[text.index("## 9."):]
    m = re.search(r"```\n(.*?)```", sec, re.S)
    return m.group(1).strip()


def read_request(path):
    """요청서 맨 위 `키: 값` 줄들을 읽는다. 빈 줄이나 '---' 이후는 자유 메모."""
    req, notes = {}, []
    in_head = True
    for line in Path(path).read_text(encoding="utf-8").splitlines():
        if in_head and line.strip() in ("", "---"):
            if req:
                in_head = False
            continue
        m = re.match(r"^([a-z_]+):\s*(.*)$", line) if in_head else None
        if m:
            req[m.group(1)] = m.group(2).strip()
        else:
            in_head = False
            notes.append(line)
    req["notes"] = "\n".join(notes).strip()
    for k in ("file", "kind", "what"):
        if not req.get(k):
            sys.exit(f"요청서에 '{k}:' 줄이 없습니다: {path}")
    return req


def build_prompt(req, refs):
    lines = [
        "$imagegen",
        read_prompt_block(),
        "",
        "[첨부 그림] " + ", ".join(Path(r).name for r in refs)
        + " — 그림체 기준이다. 내용을 베끼지 말고 그리는 방식만 따른다.",
        "",
        "[이번에 그릴 것]",
        f"- 종류: {req['kind']}",
        f"- 무엇: {req['what']}",
    ]
    for key, label in (("size", "크기·기준점"), ("same", "같아야 할 것"), ("free", "달라도 되는 것")):
        if req.get(key):
            lines.append(f"- {label}: {req[key]}")
    if req.get("notes"):
        lines += ["", req["notes"]]
    n = int(req.get("count", "1"))
    lines += [
        "",
        f"이미지를 {n}장 생성하라." if n > 1 else "이미지를 1장 생성하라.",
        "파일 복사·변환·셸 명령은 하지 마라. 생성만 하고 끝내라.",
    ]
    return "\n".join(lines)


def new_images_since(t0):
    if not GEN_DIR.exists():
        return []
    return sorted((p for p in GEN_DIR.rglob("*.png") if p.stat().st_mtime >= t0), key=lambda p: p.stat().st_mtime)


def tidy(src, dst, crop=True):
    """투명 여백을 물체 폭의 약 2%만 남기고 자른다(바이블 6장). 부위 시트처럼 자리가 중요한 그림은 crop=False."""
    im = Image.open(src).convert("RGBA")
    report = {"src_size": im.size, "transparent": im.getpixel((0, 0))[3] == 0}
    bbox = im.getchannel("A").getbbox()
    if crop and bbox and report["transparent"]:
        pad = max(4, int((bbox[2] - bbox[0]) * 0.02))
        bbox = (max(0, bbox[0] - pad), max(0, bbox[1] - pad), min(im.width, bbox[2] + pad), min(im.height, bbox[3] + pad))
        im = im.crop(bbox)
    im.save(dst)
    report["out_size"] = im.size
    return report


def review_sheet(files, out):
    """원본 크기(높이 맞춤)와 실제 게임 크기(폭 160px) 두 줄로 보여 준다."""
    big, small = 420, CELL_PX
    W = max(1, len(files)) * (big + 20) + 20
    sheet = Image.new("RGB", (W, big + small + 90), BG)
    d = ImageDraw.Draw(sheet)
    try:
        font = ImageFont.truetype("C:/Windows/Fonts/malgunbd.ttf", 16)
    except OSError:
        font = ImageFont.load_default()
    for i, f in enumerate(files):
        im = Image.open(f).convert("RGBA")
        x = 20 + i * (big + 20)
        a = im.copy(); a.thumbnail((big, big), Image.LANCZOS)
        sheet.paste(a, (x + (big - a.width) // 2, 10 + big - a.height), a)
        s = im.copy(); s = s.resize((small, max(1, round(im.height * small / im.width))), Image.LANCZOS)
        sheet.paste(s, (x + (big - s.width) // 2, 30 + big + small - s.height), s)
        d.text((x, big + small + 50), Path(f).name, fill=(235, 225, 200), font=font)
    sheet.save(out)


def main():
    ap = argparse.ArgumentParser()
    ap.add_argument("request")
    ap.add_argument("--dry-run", action="store_true", help="프롬프트와 첨부만 보여 주고 Codex는 부르지 않는다")
    args = ap.parse_args()

    req = read_request(args.request)
    refs = list(BASE_REFS)
    if req["kind"].startswith("캐릭터"):
        refs += CHARACTER_REFS
    refs += [r.strip() for r in req.get("refs", "").split(",") if r.strip()]
    for r in refs:
        if not (ROOT / r).exists():
            sys.exit(f"레퍼런스 파일이 없습니다: {r}")
    prompt = build_prompt(req, refs)

    if args.dry_run:
        print(prompt); print("\n첨부:", *refs, sep="\n  ")
        return

    work = REVIEW / "codex_work"; work.mkdir(parents=True, exist_ok=True)
    cmd = ["codex", "exec", "--skip-git-repo-check", "--ephemeral", "-s", "read-only", "-C", str(work),
           "-o", str(work / "last.txt"),
           "-"]  # 프롬프트는 stdin으로: 줄바꿈·따옴표가 셸에서 깨지지 않게. -i가 여러 값을 먹으므로 앞에 둔다
    for r in refs:
        cmd += ["-i", str(ROOT / r)]
    t0 = time.time() - 1
    subprocess.run(cmd, input=prompt.encode("utf-8"), stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL,
                   shell=(os.name == "nt"))

    got = new_images_since(t0)
    if not got:
        sys.exit("새 그림이 없습니다. Codex 응답: " + (work / "last.txt").read_text(encoding="utf-8", errors="ignore")[:500])

    INBOX.mkdir(parents=True, exist_ok=True)
    stem = Path(req["file"]).stem
    ver = len(list(INBOX.glob(f"{stem}_v*.png"))) + 1
    outs, reports = [], []
    for i, g in enumerate(got):
        dst = INBOX / f"{stem}_v{ver + i}.png"
        rep = tidy(g, dst, crop=req.get("crop", "yes") != "no"); rep["file"] = str(dst.relative_to(ROOT)); reports.append(rep); outs.append(dst)
    sheet = REVIEW / f"{stem}_review.png"
    review_sheet(outs, sheet)
    print(json.dumps({"results": reports, "review": str(sheet.relative_to(ROOT))}, ensure_ascii=False, indent=1))


if __name__ == "__main__":
    main()
