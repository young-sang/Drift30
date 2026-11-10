# Drift30 아트 팔레트 (32px 리디자인 시안 2차).
# 분위기: 어두운 녹색 정글 섬 + 자홍색 생물발광 강조. 그림체: 굵고 거친 손그림 외곽선, 둥근 덩어리.
# 모든 그림은 이 표의 색만 쓴다. 색을 늘리면 화풍이 흩어지므로 여기서만 고친다.


def hx(s):
    s = s.lstrip("#")
    return (int(s[0:2], 16), int(s[2:4], 16), int(s[4:6], 16), 255)


P = {
    # 외곽선·가장 어두운 그림자 (녹색 기운이 도는 검정)
    "ink": hx("#0D120F"),
    "ink2": hx("#18211B"),
    # 잎·풀 — 바탕색. 채도를 눌러 굶지마처럼 칙칙하게
    "leaf0": hx("#121C15"),
    "leaf1": hx("#1A2A1E"),
    "leaf2": hx("#26402B"),
    "leaf3": hx("#3A5C3A"),
    "leaf4": hx("#5F8250"),
    "leaf5": hx("#8FAA6A"),
    # 보라 — 깊은 그늘에만 조금 (참고 그림의 흔적)
    "plum0": hx("#22182A"),
    "plum1": hx("#3A2645"),
    "plum2": hx("#5C3A66"),
    # 자홍 — 생물발광 강조 (열매, 버섯, 덩굴 끝)
    "mag0": hx("#8E2264"),
    "mag1": hx("#C8307E"),
    "mag2": hx("#F0559F"),
    "mag3": hx("#FF92C8"),
    "mag4": hx("#FFD6EA"),
    # 모래 (어두운 황토 회색)
    "sand0": hx("#2E2A20"),
    "sand1": hx("#4A4433"),
    "sand2": hx("#6B6248"),
    "sand3": hx("#8F8462"),
    "sand4": hx("#B8AB84"),
    # 바위
    "stone0": hx("#1E2224"),
    "stone1": hx("#353B3C"),
    "stone2": hx("#525957"),
    "stone3": hx("#7A807A"),
    # 나무 줄기
    "wood0": hx("#1E1612"),
    "wood1": hx("#35261D"),
    "wood2": hx("#543C2A"),
    "wood3": hx("#7A5A3C"),
    # 유목 (바닷물에 바랜 회백색 나무)
    "drift0": hx("#3A3832"),
    "drift1": hx("#625D52"),
    "drift2": hx("#8F887A"),
    "drift3": hx("#C2B9A4"),
    # 물 (어두운 청록)
    "sea0": hx("#0C1C20"),
    "sea1": hx("#12303A"),
    "sea2": hx("#1C4A52"),
    "sea3": hx("#2E6E70"),
    "sea4": hx("#7FB4A8"),
    # 불 (유일한 따뜻한 색)
    "fire0": hx("#B8322E"),
    "fire1": hx("#F0693A"),
    "fire2": hx("#FFB04A"),
    "fire3": hx("#FFE68C"),
    # 피부·천
    "skin0": hx("#9C8070"),
    "skin1": hx("#CDB29A"),
    "skin2": hx("#E8D5BE"),
    "cloth0": hx("#3E4440"),
    "cloth1": hx("#7E8476"),
    "cloth2": hx("#B9B8A4"),
    "white": hx("#F6F1E4"),
    "clear": (0, 0, 0, 0),
}
