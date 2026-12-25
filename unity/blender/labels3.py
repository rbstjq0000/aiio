# 지우개 싸개랑 미니카 겉칠: python -X utf8 labels3.py. 이름이랑 그림은 전부 지어낸 것. 햇살처럼 퍼지는 무늬 금지
import os; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels.py'), encoding='utf-8').read().split('\nchalk(); papers2()')[0])
TAU = math.tau


def word(d, xy, s, size, fill, line=None, w=0): b = max(2, int(size * .035)); d.text(xy, s, font=font(size), fill=fill, anchor='mm', stroke_width=w + b if line else b, stroke_fill=line or fill); line and d.text(xy, s, font=font(size), fill=fill, anchor='mm', stroke_width=b, stroke_fill=fill)


# ── 지우개 종이 싸개 ── 가로는 둘레 한 바퀴(윗면, 옆, 밑면, 옆), 세로는 길이. 한 칸 1024x512, 넷
def sleeves():
    W, H = 1024, 512; im = new(W, H * 4, '#ffffff')
    def king(d, y):
        d.rectangle((0, y, W, y + H), fill='#1f55b8'); d.rectangle((0, y, W, y + 74), fill='#f4f1e6'); d.rectangle((0, y + H - 74, W, y + H), fill='#f4f1e6'); d.rectangle((0, y + 88, W, y + 104), fill='#e6b820'); d.rectangle((0, y + H - 104, W, y + H - 88), fill='#e6b820')
        for x in (205, 717): word(d, (x, y + 232), '왕', 190, '#ffffff'); word(d, (x, y + 372), '지우개', 64, '#ffe27a')
    def soft(d, y):
        [d.rectangle((0, y + i * 64, W, y + i * 64 + 32), fill='#2f8f5a') for i in range(8)]
        for x in (205, 717): d.rounded_rectangle((x - 176, y + 116, x + 176, y + 396), 40, fill='#fbf8ee', outline='#2f8f5a', width=8); word(d, (x, y + 220), '말랑', 124, '#1d5c3a'); word(d, (x, y + 334), '잘 지워짐', 50, '#d8562f')
    def thin(d, y):
        d.rectangle((0, y, W, y + H), fill='#f2c62c'); d.polygon([(0, y + 330), (W, y + 210), (W, y + H), (0, y + H)], fill='#d8432a')
        for x in (205, 717): word(d, (x, y + 168), '날쌘', 124, '#2a2320'); word(d, (x, y + 384), '얇은 지우개', 54, '#fff3d0')
    def sand(d, y):
        d.rectangle((0, y, W, y + H), fill='#e9e2d0'); d.rectangle((0, y + H // 2, W, y + H), fill='#7f8790')
        for x in (205, 717): word(d, (x, y + 150), '연필', 100, '#3a3f46'); word(d, (x, y + 372), '볼펜', 100, '#ffffff')
    d = ImageDraw.Draw(im); [f(d, k * H) for k, f in enumerate((king, soft, thin, sand))]; save(im, 'sleeves.png')


# ── 미니카 겉칠 ── 위에서 내려다본 그림 셋. 위쪽이 앞
def cars():
    W, H = 768, 1152; im = new(W * 3, H, '#ffffff'); c = W / 2
    def mir(d, p, f): d.polygon([(c + x, y) for x, y in p], fill=f); d.polygon([(c - x, y) for x, y in p], fill=f)
    def layer(): t = new(W, H, '#ffffff'); return t, ImageDraw.Draw(t)
    a, d = layer(); d.rectangle((0, 0, W, H), fill='#f6f5f0')                                   # 흰제비
    mir(d, [(0, 60), (58, 60), (92, 420), (40, 700), (0, 760)], '#1c3f9c'); mir(d, [(0, 60), (22, 60), (34, 520), (0, 640)], '#f2c21c'); mir(d, [(384, 60), (150, 150), (250, 210), (170, 260), (300, 300), (210, 360), (384, 420)], '#1c3f9c'); mir(d, [(384, 100), (210, 165), (300, 215), (230, 262), (384, 330)], '#d8322a'); mir(d, [(384, 640), (190, 720), (290, 780), (180, 850), (300, 900), (200, 980), (384, 1100)], '#1c3f9c'); mir(d, [(384, 700), (260, 745), (320, 790), (250, 850), (384, 960)], '#d8322a')
    mir(d, [(110, 120), (176, 104), (186, 176), (122, 196)], '#ffd840'); word(d, (c, 930), '흰제비', 86, '#1c3f9c', '#ffffff', 6); word(d, (c, 1040), '7', 110, '#d8322a'); im.paste(a, (0, 0))
    a, d = layer(); d.rectangle((0, 0, W, H), fill='#cc2219')                                   # 불여우
    mir(d, [(0, 40), (90, 40), (140, 300), (70, 520), (110, 700), (0, 820)], '#fbf4e2'); mir(d, [(0, 40), (34, 40), (60, 330), (0, 470)], '#1f1f24'); mir(d, [(384, 0), (170, 60), (270, 150), (190, 190), (310, 290), (230, 330), (384, 470)], '#f59a1c'); mir(d, [(384, 60), (240, 100), (320, 170), (260, 205), (384, 330)], '#ffd23a'); mir(d, [(384, 620), (210, 680), (300, 760), (200, 800), (310, 900), (220, 960), (384, 1120)], '#f59a1c'); mir(d, [(384, 700), (280, 735), (330, 790), (270, 820), (384, 940)], '#ffd23a')
    mir(d, [(120, 100), (190, 70), (196, 150), (130, 176)], '#fff6b0'); word(d, (c, 950), '불여우', 86, '#ffffff', '#1f1f24', 7); word(d, (c, 1056), '3', 100, '#ffd23a', '#1f1f24', 5); im.paste(a, (W, 0))
    a, d = layer(); d.rectangle((0, 0, W, H), fill='#24273a')                                   # 먹구름
    for x, y, r in ((90, 250, 120), (250, 190, 95), (330, 330, 120), (120, 840, 130), (290, 900, 120), (350, 760, 90)): [d.ellipse((c + s * x - r, y - r, c + s * x + r, y + r), fill='#4b4f86') for s in (-1, 1)]
    for x, y, r in ((95, 270, 76), (250, 210, 56), (325, 345, 76), (125, 860, 84), (285, 920, 78)): [d.ellipse((c + s * x - r, y - r, c + s * x + r, y + r), fill='#7d83c4') for s in (-1, 1)]
    mir(d, [(200, 400), (300, 400), (240, 540), (320, 540), (170, 780), (220, 610), (150, 610)], '#ffd634'); mir(d, [(110, 96), (182, 80), (190, 160), (124, 176)], '#c8f4ff'); word(d, (c, 960), '먹구름', 86, '#ffd634', '#14151f', 7); word(d, (c, 1062), '11', 96, '#ffffff', '#14151f', 5); im.paste(a, (W * 2, 0)); save(im, 'cars.png')


# ── 뒷날개 글씨 ──
def wings():
    im = new(1536, 256, '#ffffff'); d = ImageDraw.Draw(im)
    for k, (s, bg, fg, ln) in enumerate((('흰제비', '#1c3f9c', '#ffe04a', '#0e2464'), ('불여우', '#f6f1e2', '#cc2219', '#1f1f24'), ('먹구름', '#ffd634', '#24273a', '#ffffff'))): d.rectangle((k * 512, 0, k * 512 + 512, 256), fill=bg); d.rectangle((k * 512, 214, k * 512 + 512, 232), fill=fg); word(d, (k * 512 + 256, 112), s, 150, fg, ln, 6)
    save(im, 'wings.png')


sleeves(); cars(); wings()
