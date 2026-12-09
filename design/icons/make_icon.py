# 시안 4(세 도구 막대)를 크기별로 다시 그려 app.ico 로 만든다
from PIL import Image, ImageDraw
COLS = [(236, 195, 21), (88, 98, 114), (166, 170, 177)]  # icon-4.png 에서 추출, 가운데는 다크 작업 표시줄에서도 보이게 밝힘

def make(n):
    S = n * 8
    im = Image.new("RGBA", (S, S), (0, 0, 0, 0))
    d = ImageDraw.Draw(im)
    # 가장자리를 조금 비운다(16px 에서 1px). 캔버스를 꽉 채우면 트레이에서 옆 아이콘보다 커 보인다
    pad = max(1, round(n * 0.09)) * 8
    W = S - 2 * pad
    gap = W * 0.06
    bw = (W - 2 * gap) / 3
    for i, c in enumerate(COLS):
        x = pad + i * (bw + gap)
        d.rounded_rectangle([x, pad, x + bw - 1, S - pad - 1], radius=bw / 2, fill=c + (255,))
    return im.resize((n, n), Image.LANCZOS)

sizes = [16, 20, 24, 32, 48, 64, 256]
imgs = [make(n) for n in sizes]
imgs[-1].save("src/EdgePdfHotkeys/app.ico", sizes=[(n, n) for n in sizes], append_images=imgs[:-1])
imgs[-1].save("design/icons/icon-4-final.png")
pv = Image.new("RGBA", (330, 110), (240, 240, 240, 255)); dk = Image.new("RGBA", (330, 110), (32, 32, 32, 255))
for bg in (pv, dk):
    x = 10
    for n in (16, 24, 32):
        bg.alpha_composite(make(n).resize((n * 3, n * 3), Image.NEAREST), (x, 8)); x += n * 3 + 20
out = Image.new("RGBA", (330, 220)); out.paste(pv, (0, 0)); out.paste(dk, (0, 110))
out.save("design/icons/preview-final.png")
