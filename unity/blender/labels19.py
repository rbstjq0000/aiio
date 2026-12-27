# 오백 원 조립 로봇에 붙는 그림. 상자 뚜껑 넷, 스티커 네 벌, 만드는 법, 문방구 값표. 이름은 전부 지어낸 것
# python -X utf8 labels19.py → Assets/Ui/jorp.png 2048x2048. 로봇 사진은 jorip.py를 SHOT=0~3으로 돌려 img/jorip_s번호.png에 둠
import os; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels11.py'), encoding='utf-8').read().split('\n# 0 카세트테이프')[0])
from PIL import ImageEnhance, ImageFilter
A = B = 2048; im = new(A, B, '#e9e4d8'); d = ImageDraw.Draw(im); H_ = os.path.dirname(os.path.abspath(__file__)); rr = random.Random(3) if 'random' in globals() else __import__('random').Random(3)
def RR(x, y, w, h, q, c, o=None, k=0): d.rounded_rectangle((x, y, x + w, y + h), q, fill=c, outline=o, width=k)
bots = [Image.open(os.path.join(H_, 'img', f'jorip_s{k}.png')).convert('RGBA') for k in range(4)]; bots = [b.crop(b.getbbox()) for b in bots]
NM = ('독수리 로보', '대포 로보', '드릴 로보', '번개 로보'); BG = (('#3a78c8', '#f2d9a8'), ('#7a2f3c', '#f0a04a'), ('#3d2a22', '#c98a4a'), ('#241f4a', '#5a78c8')); FC = ('#ffe04a', '#ffffff', '#ffcf3a', '#7dffc0'); LINE = ('#8c1410', '#142a5c', '#3a1d08', '#0d3a28')
# 뚜껑 1024x683
for k in range(4):
    x, y = (k % 2) * 1024, (k // 2) * 683; grad(im, x, y, x + 1024, y + 683, *BG[k])
    if k == 0:      # 구름이랑 아파트
        for cx, cy, s in ((150, 170, 60), (840, 110, 74), (560, 250, 44)): [el(d, x + cx + i * s * .9, y + cy + (i % 2) * 14, s, s * .62, '#ffffff') for i in range(4)]
        for i in range(9): bx = x + i * 118; h = 120 + rr.randrange(110); d.rectangle((bx, y + 683 - h, bx + 104, y + 683), fill='#c9b79a'); [d.rectangle((bx + 12 + a * 24, y + 683 - h + 16 + c * 30, bx + 26 + a * 24, y + 683 - h + 34 + c * 30), fill='#6d8aa8') for a in range(4) for c in range(h // 30)]
    if k == 1:      # 불타는 하늘, 탱크 자국
        for i in range(16): cx, cy = rr.randrange(1024), 420 + rr.randrange(260); s = 40 + rr.randrange(80); el(d, x + cx, min(y + 683 - s * .6, y + cy), s, s * .6, rr.choice(('#5c2430', '#7e3438', '#a8503c')))
        for i in range(7): cx = rr.randrange(60, 960); d.line((x + cx, y + 60 + i * 30, x + cx + 40, y + 60 + i * 30 - 6), fill='#ffe9a0', width=8)
    if k == 2:      # 땅속
        for i in range(60): cx, cy, s = rr.randrange(30, 990), rr.randrange(30, 650), rr.randrange(8, 34); el(d, x + cx, y + cy, s, s * .8, rr.choice(('#5a3c2a', '#6e4a32', '#2c1d17', '#8a6038')))
        for cx, cy in ((110, 520), (880, 180), (930, 560)): d.polygon([(x + cx, y + cy - 40), (x + cx + 26, y + cy), (x + cx, y + cy + 40), (x + cx - 26, y + cy)], fill='#8ff0e0', outline='#2a7a70')
    if k == 3:      # 밤, 번개 둘
        for cx in (180, 860): d.polygon([(x + cx, y), (x + cx + 60, y), (x + cx + 8, y + 190), (x + cx + 58, y + 190), (x + cx - 60, y + 430), (x + cx - 16, y + 240), (x + cx - 66, y + 240)], fill='#fff2a0')
        for i in range(8): bx = x + i * 134; h = 60 + rr.randrange(130); d.polygon([(bx - 60, y + 683), (bx + 70, y + 683 - h), (bx + 200, y + 683)], fill='#17143a')
    b = bots[k]; q = 640 / b.height; b = b.resize((int(b.width * q), 640), Image.LANCZOS).rotate((-7, 5, -5, 7)[k], expand=True, resample=Image.BICUBIC); b = ImageEnhance.Color(ImageEnhance.Contrast(b).enhance(1.18)).enhance(1.25); bx, by = x + 660 - b.width // 2, y + 356 - b.height // 2 + 10
    sh = Image.new('RGBA', b.size, LINE[k]); mk = b.split()[3].filter(ImageFilter.MaxFilter(13)); box_ = (max(x, bx), max(y, by), min(x + 1024, bx + b.width), min(y + 683, by + b.height)); cr = (box_[0] - bx, box_[1] - by, box_[2] - bx, box_[3] - by); im.paste(sh.crop(cr), box_[:2], mk.crop(cr)); im.paste(b.crop(cr), box_[:2], b.split()[3].crop(cr)); d = ImageDraw.Draw(im)
    a, c = NM[k].split(); W(d, x + 226, y + 212, a, 168 if len(a) < 3 else 136, FC[k], w=14, o=LINE[k]); W(d, x + 226, y + 366, c, 168, FC[k], w=14, o=LINE[k]); RR(x + 28, y + 28, 380, 74, 12, LINE[k], '#ffffff', 5); W(d, x + 218, y + 66, f'조립 사총사 {k + 1}호', 48, '#ffffff')
    RR(x + 34, y + 478, 330, 60, 10, '#ffffff', LINE[k], 5); W(d, x + 199, y + 508, '본드 없이 조립', 44, LINE[k]); W(d, x + 40, y + 588, '스티커 들어 있음', 36, '#ffffff', 'lm', 4, LINE[k]); W(d, x + 40, y + 640, '8세 이상  샛별완구', 30, '#ffffff', 'lm', 4, LINE[k]); el(d, x + 928, y + 594, 76, 66, '#e8281e', '#ffffff', 6); W(d, x + 928, y + 596, '500원', 46, '#fff24a'); d.rectangle((x + 3, y + 3, x + 1020, y + 679), outline='#fbf6e6', width=9)
# 스티커 512x340씩. 가슴 그림 0~170, 번호 170~340, 띠 아래
for k in range(4):
    x, y = k * 512, 1366; d.rectangle((x, y, x + 512, y + 340), fill='#f3f1ea'); M_, S_ = (('#c8322a', '#ffe04a'), ('#2c5fae', '#ffd23a'), ('#2a2a2e', '#f2a81e'), ('#2f9a62', '#fff2a0'))[k]
    el(d, x + 100, y + 100, 88, 88, M_, '#ffffff', 8); cx, cy = x + 100, y + 100
    if k == 0: d.polygon([(cx - 66, cy - 26), (cx - 18, cy - 8), (cx, cy - 34), (cx + 18, cy - 8), (cx + 66, cy - 26), (cx + 36, cy + 22), (cx + 12, cy + 18), (cx, cy + 50), (cx - 12, cy + 18), (cx - 36, cy + 22)], fill=S_)
    if k == 1: el(d, cx, cy, 52, 52, S_); el(d, cx, cy, 32, 32, M_); d.rectangle((cx - 66, cy - 6, cx + 66, cy + 6), fill=S_); d.rectangle((cx - 6, cy - 66, cx + 6, cy + 66), fill=S_)
    if k == 2: d.polygon([(cx - 48, cy - 40), (cx + 48, cy - 40), (cx, cy + 58)], fill=S_); [d.line((cx - 44 + i * 12, cy - 22 + i * 22, cx + 40 - i * 10, cy - 34 + i * 22), fill=M_, width=8) for i in range(4)]
    if k == 3: d.polygon([(cx + 8, cy - 62), (cx - 40, cy + 8), (cx - 6, cy + 8), (cx - 18, cy + 62), (cx + 38, cy - 14), (cx + 4, cy - 14), (cx + 34, cy - 62)], fill=S_)
    RR(x + 212, y + 22, 276, 156, 20, S_, M_, 12); W(d, x + 350, y + 102, f'{k + 1}호', 116, M_)
    RR(x + 14, y + 212, 484, 104, 14, M_, '#ffffff', 6); [d.polygon([(x + 34 + i * 40, y + 304), (x + 54 + i * 40, y + 224), (x + 72 + i * 40, y + 224), (x + 52 + i * 40, y + 304)], fill=S_) for i in range(3)]; W(d, x + 330, y + 264, NM[k].split()[0], 74, '#ffffff')
# 만드는 법 768x342, 값표 512x250
x, y = 0, 1706; d.rectangle((x, y, x + 768, y + 342), fill='#f7f4ea'); W(d, x + 20, y + 34, '만드는 법', 44, '#23314f', 'lm')
for i, (s, n) in enumerate((('1. 틀에서 비틀어 뗀다', 1), ('2. 끼운다', 0), ('3. 스티커', 2))): g = ImageOps.grayscale(bots[n]) if 'ImageOps' in globals() else bots[n].convert('L'); q = 190 / g.height; g = g.resize((int(g.width * q), 190)); m = bots[n].split()[3].resize(g.size); im.paste(Image.merge('RGB', (g, g, g)), (x + 130 + i * 250 - g.width // 2, y + 84), m.point(lambda v: v * 150 // 255)); d = ImageDraw.Draw(im); W(d, x + 134 + i * 250, y + 304, s, 25 if i == 0 else 34, '#23314f')
x, y = 800, 1740; d.rectangle((x, y, x + 512, y + 250), fill='#fff6d8'); d.rectangle((x + 8, y + 8, x + 503, y + 241), outline='#c8281a', width=8); W(d, x + 256, y + 84, '조립 로보 4종', 74, '#c8281a'); W(d, x + 256, y + 178, '500원', 96, '#1d3f8a')
im = im.convert('RGB'); im.save(os.path.join(H_, '..', 'Assets', 'Ui', 'jorp.png')); im.resize((1024, 1024)).save(os.path.join(H_, 'img', 'jorp_small.jpg'), quality=88)
