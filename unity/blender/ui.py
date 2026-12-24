# 화면에 뜨는 표시랑 오락기 화면 그림. 블렌더 말고 그냥 파이썬으로 실행: python ui.py
# 글씨는 나눔고딕(OFL)으로 그림. 글꼴 파일은 저장소에 안 넣음
import os, math, random
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(HERE, '..', 'Assets', 'Ui'); os.makedirs(OUT, exist_ok=True)
FONT = 'C:/Windows/Fonts/NanumGothic.ttf'; INK = (51, 34, 31, 255); PAPER = (255, 248, 230, 255)


# ── 말풍선, 글쇠 ── 손으로 그은 것처럼 테두리가 살짝 울퉁불퉁함. 네 배로 그려서 줄임
def blob(w, h, r, line, fill, seed, wob=1.6, shade=None):
    k = 4; im = Image.new('RGBA', (w * k, h * k), (0, 0, 0, 0)); d = ImageDraw.Draw(im); rnd = random.Random(seed); ph = [rnd.random() * 6.28 for _ in range(4)]

    def ring(pad):
        P = []; x0, y0, x1, y1 = pad, pad, w - pad, h - pad; q = r - pad * .6
        for cx, cy, a0 in ((x1 - q, y0 + q, -90), (x1 - q, y1 - q, 0), (x0 + q, y1 - q, 90), (x0 + q, y0 + q, 180)):
            for a in range(0, 91, 6): t = math.radians(a0 + a); P.append((cx + math.cos(t) * q, cy + math.sin(t) * q))
        out = []
        for i in range(len(P)):
            a, b = P[i], P[(i + 1) % len(P)]; n = max(1, int(math.dist(a, b) / 3))
            for j in range(n):
                x, y = a[0] + (b[0] - a[0]) * j / n, a[1] + (b[1] - a[1]) * j / n; t = len(out) * .12; e = (math.sin(t + ph[0]) + math.sin(t * 2.3 + ph[1]) * .6) * wob * .5; dx, dy = x - w / 2, y - h / 2; l = math.hypot(dx, dy) or 1; out.append(((x + dx / l * e) * k, (y + dy / l * e) * k))
        return out
    d.polygon(ring(2), fill=INK)
    if shade: d.polygon(ring(2 + line), fill=shade); top = Image.new('L', im.size, 0); ImageDraw.Draw(top).polygon([(x, y - 5 * k) for x, y in ring(2 + line)], fill=255); m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon(ring(2 + line), fill=255); im.paste(Image.new('RGBA', im.size, fill), (0, 0), Image.composite(top, Image.new('L', im.size, 0), m))
    else: d.polygon(ring(2 + line), fill=fill)
    return im.resize((w, h), Image.LANCZOS)


blob(128, 128, 40, 4, PAPER, 3).save(os.path.join(OUT, 'bubble.png'))
blob(96, 96, 22, 4.5, PAPER, 5, 1.2, (226, 205, 170, 255)).save(os.path.join(OUT, 'key.png'))
k = 4; t = Image.new('RGBA', (48 * k, 40 * k), (0, 0, 0, 0)); d = ImageDraw.Draw(t)
q = lambda p0, p1, p2: [((1 - u) ** 2 * p0[0] + 2 * u * (1 - u) * p1[0] + u * u * p2[0], (1 - u) ** 2 * p0[1] + 2 * u * (1 - u) * p1[1] + u * u * p2[1]) for u in [i / 14 for i in range(15)]]
for a, b, tip, c in ((4, 44, (9, 38), INK), (9, 39, (14, 28.5), PAPER)): d.polygon([(x * k, y * k) for x, y in q((a, 0), (a + 7, tip[1] * .6), tip) + q(tip, (b - 10, tip[1] * .72), (b, 0))], fill=c); t.resize((48, 40), Image.LANCZOS).save(os.path.join(OUT, 'tail.png'))

# ── 오락기 화면 ── 256x192. 점이 보이게 그대로 찍음
W, H = 256, 192
bg = Image.new('RGB', (W, H), '#0a1024'); d = ImageDraw.Draw(bg); r = random.Random(3)
for _ in range(70): x, y = r.randrange(W), r.randrange(130); d.point((x, y), fill=r.choice(['#5a6a9a', '#8a9ac8', '#3a4a7a']))
d.ellipse((212, 42, 234, 64), fill='#ffe9a0'); d.ellipse((207, 39, 228, 60), fill='#0a1024')
for x in range(-6, W, 32):   # 먼 집, 가까운 집
    h = 18 + (x * 7 % 23); d.rectangle((x, 146 - h, x + 27, 146), fill='#1a2a4c')
    if x * 5 % 3: d.rectangle((x + 8, 150 - h, x + 11, 153 - h), fill='#c89a3a')
for x in range(0, W, 42):
    h = 12 + (x * 11 % 17); c = ['#28406a', '#3a3a62', '#24505a'][x // 42 % 3]; d.rectangle((x + 2, 152 - h, x + 36, 152), fill=c); d.polygon([(x, 152 - h), (x + 38, 152 - h), (x + 33, 146 - h), (x + 5, 146 - h)], fill='#7a3a34')
    for q in (8, 22): d.rectangle((x + q, 156 - h, x + q + 7, 161 - h), fill='#ffd35a'); d.line((x + q + 3, 156 - h, x + q + 3, 161 - h), fill='#a87a2a')
d.rectangle((0, 152, W, 158), fill='#6a6478'); d.line((0, 152, W, 152), fill='#9a94a8'); d.rectangle((0, 159, W, H), fill='#2c2a3a')
for x in range(4, W, 32): d.rectangle((x, 176, x + 15, 178), fill='#c8b878')
bg.save(os.path.join(OUT, 'game_bg.png'))

P = {'.': None, 'k': '#1a1626', 'w': '#fff6e0', 'g': '#5ad08a', 'G': '#2f8a5a', 'r': '#e8483a', 'y': '#ffd35a', 'c': '#a8e4f0', 's': '#f8c9a0', 'h': '#4a2f28', 'd': '#6a6478', 'l': '#c8d0e0', 'o': '#f08a3a', 'p': '#ff8a7a', 'R': '#a82a24'}
SP = {
    'truck0': ['...............gggggggg.', '...............gGccccgg.', '.lllllllllll...gcccccgg.', 'lGGGGGGGGGGGl..gcccscgg.', 'lGgggggggggGl..gccsssgg.', 'lGgyyyyyyygGlggggGGGGggg', 'lGgggggggggGlgggggggggyy', 'lGGGGGGGGGGGlgggggGggggy', '.gggggggggggggggggGggggg', 'rgggkkkkggggggggkkkkggrr', '...kkddkk.....kkddkk....', '...kdllkk.....kdllkk....', '...kkllkk.....kkllkk....', '....kkkk.......kkkk.....'],
    'truck1': None,
    'mos0': ['ww......ww', '.www..www.', '..wwkkww..', '...pkkp...', '..kppppk..', '.k.pRRp.k.', '...pppp...', '....RR....', '.....k....'],
    'mos1': ['..........', '..........', 'wwwwkkwwww', '.wwpkkpww.', '..kppppk..', '.k.pRRp.k.', '...pppp...', '....RR....', '.....k....'],
    'king0': ['www..............www', '.wwwww........wwwww.', '..wwwwwwy.yy.ywwww..', '...wwwwwyyyyyywww...', '.....wwkkkkkkkw.....', '......krrkkrrk......', '.....pkrkkkkrkp.....', '....kppkkkkkkppk....', '...k.ppppppppp.k....', '..k..pRRRRRRRp..k...', '....kpppppppppk.....', '...k.pRRRRRRRp.k....', '......ppppppp.......', '.......RRRRR........', '........kkk.........', '.........k..........'],
    'king1': None,
    'coil': ['..gggggg..', '.g......g.', 'g..gggg..g', 'g.g....g.g', 'g.g.gg.g.g', 'g.g..g.g.g', 'g..gggg..g', '.g.....orr', '..gggggg.y'],
}
SP['truck1'] = SP['truck0'][:10] + ['...kkddkk.....kkddkk....', '...kllddk.....kllddk....', '...klldkk.....klldkk....', '....kkkk.......kkkk.....']
SP['king1'] = ['....................', '....................'] + ['....' + '..yy.yy.yy..' + '....'] + ['wwwwwwwyyyyyywwwwwww'] + ['.wwwwwwkkkkkkkwwwww.'] + SP['king0'][5:]
TX = [('title', '방구차 대작전', 26, '#ffd35a', '#c8281e'), ('coin', '동전을 넣으시오', 16, '#ff8a7a', None), ('first', '1등 SGU', 14, '#ffd35a', None), ('me', '나', 14, '#a8e4f0', None), ('wave', '판', 24, '#ffe066', '#1a1626'), ('boss', '왕모기다', 26, '#ff8a7a', '#1a1626'), ('double', '모기향! 연기 두 배', 15, '#8af0b0', '#1a1626'), ('bit', '앵~ 물렸다', 18, '#ff8a7a', '#1a1626'), ('over', '끝', 34, '#ff8a7a', '#1a1626'), ('best', '내 기록 깼다', 16, '#8af0b0', None), ('clear', '모기 박멸', 28, '#8af0b0', '#1a1626'), ('top', '1등이다', 22, '#ffd35a', '#c8281e'), ('go', 'A D 운전   Space 연기', 13, '#fff6e0', None)]


def word(s, size, c, edge):
    f = ImageFont.truetype(FONT, size); q = 2 if edge else 0; w = int(f.getlength(s)) + 4 + q * 2; m = Image.new('L', (w, size + 8 + q * 2), 0); dd = ImageDraw.Draw(m); dd.fontmode = '1'
    b = 1 if size >= 14 else 0
    for x in range(b + 1): dd.text((2 + q + x, 1 + q), s, font=f, fill=255)
    if size >= 24: dd.text((2 + q, 2 + q), s, font=f, fill=255); dd.text((3 + q, 2 + q), s, font=f, fill=255)
    o = Image.new('RGBA', m.size, (0, 0, 0, 0))
    if edge:
        for x in range(-q, q + 1):
            for y in range(-q, q + 1): o.paste(Image.new('RGBA', m.size, edge), (x, y), m)
    o.paste(Image.new('RGBA', m.size, c), (0, 0), m); return o.crop(o.getbbox())


items = {}
for n, a in SP.items():
    assert len({len(q) for q in a}) == 1, (n, [len(q) for q in a]); im = Image.new('RGBA', (len(a[0]), len(a)), (0, 0, 0, 0))
    for y, row in enumerate(a):
        for x, q in enumerate(row):
            if P[q]: im.putpixel((x, y), tuple(int(P[q][i:i + 2], 16) for i in (1, 3, 5)) + (255,))
    items[n] = im
for n, s, z, c, e in TX: items[n] = word(s, z, c, e)
f = ImageFont.truetype(FONT, 14)
for i in range(10):   # 숫자는 폭을 맞춤
    im = Image.new('RGBA', (9, 12), (0, 0, 0, 0)); w = word(str(i), 14, '#ffffff', None); im.alpha_composite(w, ((9 - w.width) // 2, 12 - w.height)); items[str(i)] = im
SW = 256; x = y = rowh = 0; put = {}
for n, im in sorted(items.items(), key=lambda q: -q[1].height):
    if x + im.width + 1 > SW: x, y, rowh = 0, y + rowh + 1, 0
    put[n] = (x, y, im.width, im.height); x += im.width + 1; rowh = max(rowh, im.height)
sheet = Image.new('RGBA', (SW, y + rowh + 1), (0, 0, 0, 0))
for n, im in items.items(): sheet.paste(im, put[n][:2])
sheet.save(os.path.join(OUT, 'game.png')); open(os.path.join(OUT, 'game.txt'), 'w', encoding='utf-8', newline='\n').write('\n'.join(f'{n} {a} {b} {c} {e}' for n, (a, b, c, e) in put.items()) + '\n')
print('ok', sheet.size, len(put))
