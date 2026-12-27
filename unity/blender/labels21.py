# 거리응원 그림: 붉은 티 가슴 글씨, 네온 간판, 현수막, 노점 값표, 태극기, 지하철 표지, 얼굴 그림 견본
# python -X utf8 labels21.py  →  img/geo_*.png
import os, math, random
from PIL import Image, ImageDraw, ImageFont, ImageFilter
H = os.path.dirname(os.path.abspath(__file__)); I = os.path.join(H, 'img'); r = random.Random(21)
BF = 'C:/Windows/Fonts/NanumGothicExtraBold.ttf' if os.path.exists('C:/Windows/Fonts/NanumGothicExtraBold.ttf') else 'C:/Windows/Fonts/malgunbd.ttf'
F = lambda z, f=BF: ImageFont.truetype(f, int(z)); GOONG = 'C:/Windows/Fonts/batang.ttc' if os.path.exists('C:/Windows/Fonts/batang.ttc') else BF
def T(d, x, y, s, z, c, a='mm', w=0, o=None, f=BF): d.text((x, y), s, font=F(z, f), fill=c, anchor=a, stroke_width=w, stroke_fill=o or c)
def new(w, h, c): return Image.new('RGBA', (w, h), c)
def save(im, n): im.save(os.path.join(I, n))
def fit(s, w, z):
    while F(z).getlength(s) > w: z -= 2
    return z


# 가슴 글씨. 붓으로 휙 쓴 것처럼 획 끝을 갈라 놓음
def brush(s, w, h, z, tilt=.10, sp=0):
    im = new(w, h, (0, 0, 0, 0)); d = ImageDraw.Draw(im); T(d, w / 2, h / 2, s, z, '#ffffff', w=5); a = im.split()[3]; q = Image.new('L', (w, h), 0); dq = ImageDraw.Draw(q)
    for i in range(170): y = r.uniform(0, h); x = r.uniform(0, w); L = r.uniform(40, 170); dq.line([(x, y), (x + L, y - L * .16)], fill=r.randrange(90, 230), width=r.choice((1, 1, 2, 3)))
    a = Image.composite(Image.new('L', (w, h), 0), a, q.filter(ImageFilter.GaussianBlur(.8)).point(lambda v: 255 if v > 150 else 0)); o = Image.merge('RGBA', (*Image.new('RGB', (w, h), '#fbf6ec').split(), a)); return o.transform((w, h), Image.AFFINE, (1, tilt, -tilt * h / 2, -.05, 1, .05 * w / 2), Image.BICUBIC)
save(brush('대한민국', 760, 300, 168), 'geo_tee.png'); save(brush('이겨라', 760, 300, 210), 'geo_tee2.png')

# 네온 간판. 까만 판에 빛나는 글씨
def neon(n, s, bg, c, w=1024, h=256, sub=None, rim=None, up=False):
    im = new(w, h, bg); d = ImageDraw.Draw(im)
    if rim: d.rounded_rectangle((14, 14, w - 14, h - 14), 22, outline=rim, width=9)
    if up:
        z = min(w * .66, h * .86 / len(s)); [T(d, w / 2, h * .5 + (i - (len(s) - 1) / 2) * z * 1.12, ch, z, c, w=2) for i, ch in enumerate(s)]
    else: T(d, w / 2, h * (.42 if sub else .5), s, fit(s, w * .86, h * (.52 if sub else .64)), c, w=2)
    if sub: T(d, w / 2, h * .82, sub, h * .17, c)
    g = im.filter(ImageFilter.GaussianBlur(14)); im = Image.blend(g, im, .72); save(im, n)
neon('geo_sg0.png', '은하당구장', '#14314a', '#8ff0ff', sub='3층 대대 · 포켓', rim='#3fa8d8'); neon('geo_sg1.png', '별밤호프', '#4a1420', '#ffe27a', sub='생맥주 · 골뱅이 · 통닭', rim='#ff6a4a'); neon('geo_sg2.png', '황금노래방', '#2a1246', '#ff8ae0', sub='지하 1층 · 최신곡', rim='#ffe27a'); neon('geo_sg3.png', '한빛약국', '#f6faf4', '#1f8a48', rim='#1f8a48'); neon('geo_sg4.png', '커피 숲', '#3a2416', '#ffe9c4', sub='파르페 · 레몬티')
neon('geo_sg5.png', '중앙서점', '#f4efe0', '#224a9a', sub='참고서 · 잡지'); neon('geo_sg6.png', '은하사진관', '#fff2c8', '#c8362c', sub='증명 · 여권 · 돌'); neon('geo_sg7.png', '대성보습학원', '#1f5a3a', '#ffffff', sub='초 · 중등 전과목'); neon('geo_sg8.png', '뚝배기집', '#b8362a', '#fff4d8', sub='해장국 · 순두부'); neon('geo_sg9.png', '새서울은행', '#1d3f86', '#ffffff')
for i, (s, b, c, m) in enumerate((('당구', '#0f2a40', '#8ff0ff', '#3fa8d8'), ('노래방', '#301048', '#ffa0e8', '#ffe27a'), ('호프', '#5a1418', '#ffe27a', '#ff8a5a'), ('학원', '#1f5a3a', '#ffffff', '#bfe8c8'), ('치과', '#f4f8fb', '#2a6fb8', '#2a6fb8'), ('비디오', '#fff0b0', '#c8302a', '#c8302a'))): neon('geo_vs%d.png' % i, s, b, c, 256, 768, rim=m, up=True)

# 현수막. 천에 페인트로 쓴 것
def banner(n, s, bg, c, w=2048, h=256, o=None, small=None):
    im = new(w, h, bg); d = ImageDraw.Draw(im); T(d, w / 2, h * (.44 if small else .5), s, fit(s, w * .92, h * (.58 if small else .74)), c, w=4 if o else 0, o=o)
    if small: T(d, w / 2, h * .86, small, h * .15, c)
    save(im, n)
banner('geo_ban0.png', '이겨라 대한민국', '#c8202a', '#fff8ea'); banner('geo_ban1.png', '오늘은 온 동네가 응원석', '#f7f2e4', '#c8202a', small='은하동 상가번영회'); banner('geo_ban2.png', '한 골만 더!', '#1d3f86', '#fff8ea'); banner('geo_ban3.png', '차 없는 거리', '#ffd23a', '#1c1c22', small='밤 12시까지 · 은하경찰서')
banner('geo_road.png', '교통통제', '#ffd23a', '#1c1c22', 768, 384, small='돌아가 주세요')
banner('geo_jeon.png', '공중전화', '#2f6f8c', '#f4f6f2', 744, 156)

# 노점 값표. 상자 뜯어서 매직으로
def tag(n, rows, bg='#d8b27c', w=640, h=420):
    im = new(w, h, bg); d = ImageDraw.Draw(im)
    for i in range(14): y = h * i / 14; d.line([(0, y), (w, y + r.uniform(-3, 3))], fill=(190, 148, 96, 90), width=3)
    k = h / (len(rows) + .35)
    for i, (s, c) in enumerate(rows): T(d, w / 2 + r.uniform(-8, 8), k * (i + .68), s, fit(s, w * .90, k * .86), c, w=2)
    save(im, n)
tag('geo_st0.png', (('두건 2000', '#b81e24'), ('목장갑 500', '#1c1c22'))); tag('geo_st1.png', (('태극기', '#1d3f86'), ('천 원', '#b81e24'))); tag('geo_st2.png', (('얼굴에 그림', '#1c1c22'), ('500원', '#b81e24')), '#f3ead2'); tag('geo_st3.png', (('물 500', '#1d3f86'), ('사이다 700', '#1f7a3a'))); tag('geo_st4.png', (('김밥 한 줄', '#1c1c22'), ('1000', '#b81e24'))); tag('geo_st5.png', (('오징어', '#8a3a1a'), ('다리 천 원', '#1c1c22')))

# 태극기. 치수는 labels20 것을 그대로
import re
src = open(os.path.join(H, 'labels20.py'), encoding='utf-8').read(); k0 = src.index('def korea'); k1 = src.index('def swiss'); FW, FH, WHITE = 1536, 1024, '#ffffff'; exec(src[k0:k1]); save(korea(), 'geo_flag.png')

# 지하철 들어가는 데
im = new(1024, 256, '#20409a'); d = ImageDraw.Draw(im); d.ellipse((36, 38, 216, 218), fill='#ffffff'); T(d, 126, 128, '3', 130, '#20409a'); T(d, 250, 98, '은하역', 116, '#ffffff', 'lm', w=2); T(d, 252, 200, '나가는 곳 · 은하아파트', 50, '#ffffff', 'lm'); save(im, 'geo_sub.png')

# 얼굴 그림 견본. 볼 네 가지
im = new(1024, 512, '#f6efdc'); d = ImageDraw.Draw(im); T(d, 512, 56, '골라 골라', 66, '#b81e24', w=2); fl = Image.open(os.path.join(I, 'geo_flag.png')).convert('RGBA')
for i in range(4):
    x = 148 + i * 243; d.ellipse((x - 96, 128, x + 96, 350), fill='#f3c9a0', outline='#8a5a3c', width=5); [d.ellipse((x + s * 34 - 8, 216, x + s * 34 + 8, 236), fill='#2a1c18') for s in (-1, 1)]; d.arc((x - 26, 250, x + 26, 300), 20, 160, fill='#a0483a', width=6); T(d, x, 420, ('태극', '태극기', '줄무늬', '축구공')[i], 50, '#1c1c22')
    if i == 0: d.pieslice((x + 38, 250, x + 84, 296), 180, 360, fill='#d02a34'); d.pieslice((x + 38, 250, x + 84, 296), 0, 180, fill='#1a4aa8')
    if i == 1: im.alpha_composite(fl.resize((66, 44)), (int(x + 26), 252))
    if i == 2: [d.line([(x + s * 40, 250 + j * 16), (x + s * 84, 244 + j * 16)], fill=c, width=11) for s in (-1, 1) for j, c in enumerate(('#d02a34', '#ffffff', '#1a4aa8'))]
    if i == 3: d.ellipse((x + 36, 248, x + 84, 296), fill='#ffffff', outline='#1c1c22', width=3); d.regular_polygon((x + 60, 272, 11), 5, fill='#1c1c22')
save(im, 'geo_face.png'); print('그림 끝')

# 불 켜진 창 안. 형광등 켜진 사무실, 누런 등, 커튼, 창가에 붙어 응원하는 사람
def win(n, a, b, kind):
    im = new(256, 256, a); d = ImageDraw.Draw(im); ca, cb = [tuple(int(q[i:i + 2], 16) for i in (1, 3, 5)) for q in (a, b)]
    for y in range(256): k = y / 255; d.line([(0, y), (256, y)], fill=tuple(int(p + (q - p) * k) for p, q in zip(ca, cb)))
    if kind == 'off': [d.rectangle((20 + i * 84, 14, 78 + i * 84, 24), fill='#ffffff') for i in range(3)]; d.rectangle((14, 150, 120, 256), fill=cb); d.rectangle((150, 120, 236, 256), fill=tuple(int(q * .7) for q in cb))
    if kind == 'cur': [d.line([(x, 0), (x + r.randint(-5, 5), 256)], fill=tuple(int(q * r.uniform(.72, .95)) for q in ca), width=9) for x in range(0, 256, 15)]
    if kind == 'man':      # 창가에 매달려 만세하는 사람들. 팔은 곧게 위로
        [d.rectangle((20 + i * 84, 12, 78 + i * 84, 20), fill='#fffdf2') for i in range(3)]
        for x, z, up in ((52, .80, 1), (128, 1.0, 1), (206, .86, 0)):
            c = tuple(int(q * .20) for q in cb); y = 256 - 92 * z; d.ellipse((x - 15 * z, y - 38 * z, x + 15 * z, y - 2 * z), fill=c); d.rectangle((x - 6 * z, y - 8 * z, x + 6 * z, y + 10 * z), fill=c); d.polygon([(x - 33 * z, 256), (x - 32 * z, y + 14 * z), (x - 22 * z, y + 5 * z), (x + 22 * z, y + 5 * z), (x + 32 * z, y + 14 * z), (x + 33 * z, 256)], fill=c)
            for s_ in (-1, 1):
                a_ = [(x + s_ * 27 * z, y + 12 * z), (x + s_ * 34 * z, y - 34 * z), (x + s_ * 30 * z, y - 84 * z)] if up else [(x + s_ * 27 * z, y + 12 * z), (x + s_ * 42 * z, y + 46 * z), (x + s_ * 30 * z, y + 80 * z)]; d.line(a_, fill=c, width=int(13 * z), joint='curve'); q_ = a_[-1]; d.ellipse((q_[0] - 9 * z, q_[1] - 9 * z, q_[0] + 9 * z, q_[1] + 9 * z), fill=c)
    save(im.filter(ImageFilter.GaussianBlur(1.6)), n)
win('geo_w0.png', '#fff6d8', '#e8b870', 'off'); win('geo_w1.png', '#ffd890', '#d88a40', 'cur'); win('geo_w2.png', '#ffe6ae', '#e09a4c', 'man'); win('geo_w3.png', '#e8f4ff', '#a8c4dc', 'off'); win('geo_w4.png', '#ffcf8a', '#c86a34', 'man'); win('geo_w5.png', '#f8e2c0', '#d8a878', 'cur')

# 가게 유리 안. 약국 약장, 책방 책꽂이, 밥집에서 텔레비전 보는 사람들, 사진관 액자, 호프집
def shop(n, a, b, kind):
    W, H_ = 640, 320; im = new(W, H_, a); d = ImageDraw.Draw(im); rr = random.Random(n); h2 = lambda q: tuple(int(q[i:i + 2], 16) for i in (1, 3, 5)); ca, cb = h2(a), h2(b)
    for y in range(H_): k = y / H_; d.line([(0, y), (W, y)], fill=tuple(int(p + (q - p) * k) for p, q in zip(ca, cb)))
    d.polygon([(0, H_), (90, 236), (W - 90, 236), (W, H_)], fill=tuple(int(q * .74) for q in cb)); [d.rectangle((60 + i * 190, 16, 200 + i * 190, 26), fill='#ffffff') for i in range(3)]; dk = tuple(int(q * .22) for q in cb); md = tuple(int(q * .52) for q in cb)
    def man(x, y, z, sit=False, c=dk):
        d.ellipse((x - 13 * z, y - 74 * z, x + 13 * z, y - 44 * z), fill=c); d.polygon([(x - 25 * z, y), (x - 24 * z, y - 34 * z), (x - 14 * z, y - 42 * z), (x + 14 * z, y - 42 * z), (x + 24 * z, y - 34 * z), (x + 25 * z, y)], fill=c)
        if not sit: d.polygon([(x - 18 * z, y), (x - 14 * z, y + 80 * z), (x - 3 * z, y + 80 * z), (x, y + 8 * z), (x + 3 * z, y + 80 * z), (x + 14 * z, y + 80 * z), (x + 18 * z, y)], fill=c)
    if kind in ('yak', 'book'):
        for x0 in range(20, W - 20, 152):
            d.rectangle((x0, 52, x0 + 140, 232), fill=md)
            for j in range(4):
                y = 60 + j * 43; d.rectangle((x0 + 5, y, x0 + 135, y + 38), fill=tuple(int(q * .82) for q in ca)); x = x0 + 8
                while x < x0 + 126:
                    w = rr.randint(5, 9) if kind == 'book' else rr.randint(9, 17); h = rr.randint(26, 35) if kind == 'book' else rr.randint(14, 30); c = rr.choice(('#b8443a', '#3a68a8', '#e0b040', '#3f8a5a', '#f0ece0', '#6a4a7a', '#d8783a', '#e8e4da')); d.rectangle((x, y + 38 - h, x + w - 1, y + 38), fill=c); x += w + rr.randint(0, 2)
        d.rectangle((210, 206, 440, 300), fill='#f2efe6' if kind == 'yak' else '#a8784a'); d.rectangle((210, 206, 440, 216), fill='#c8c2b4' if kind == 'yak' else '#7a5230'); man(322, 206, .9, True)
    elif kind in ('bap', 'hop'):
        d.rectangle((250, 44, 390, 128), fill='#23262a'); d.rectangle((258, 52, 382, 120), fill='#3f9a4c'); d.line([(320, 52), (320, 120)], fill='#dff0d8', width=2); d.ellipse((304, 70, 336, 102), outline='#dff0d8', width=2); [d.rectangle((262 + rr.randint(0, 112), 56 + rr.randint(0, 56), 266 + rr.randint(0, 112), 62), fill=c) for c in ('#d8303a', '#f4f4f4') * 5 if 0]; [d.ellipse((x, y, x + 5, y + 5), fill=c) for x, y, c in ((280, 66, '#d8303a'), (300, 100, '#d8303a'), (344, 74, '#f8f8f8'), (360, 98, '#f8f8f8'), (326, 86, '#d8303a'))]
        for x, y in ((60, 226), (170, 250), (330, 232), (470, 250), (580, 226)): z = .8 + (y - 226) / 90; [man(x + e * z, y + 6, z, True, tuple(int(q * f) for q in cb)) for e, f in ((-34, .26), (32, .20))]; d.rectangle((x - 58 * z, y, x + 58 * z, y + 9 * z), fill='#c88a4a'); [d.rectangle((x + e * z, y - 15 * z, x + (e + 8) * z, y), fill='#4a7a3a' if kind == 'bap' else '#e8b030') for e in (-12, 6, 20)]; d.rectangle((x - 5 * z, y + 9 * z, x + 5 * z, y + 50 * z), fill=md)
    else:
        for i in range(5):
            for j in range(2): x, y = 26 + i * 122, 50 + j * 92; d.rectangle((x, y, x + 104, y + 82), fill='#8a5a30'); d.rectangle((x + 7, y + 7, x + 97, y + 75), fill=('#a8c4dc', '#d8c8b0', '#c4b4cc')[(i + j) % 3]); man(x + 52, y + 75, .74, True, h2('#4a3a3a')); d.ellipse((x + 43, y + 21, x + 61, y + 42), fill='#e8c0a0')
        d.rectangle((180, 246, 470, 312), fill='#c89a64')
    for i in range(3): x = 80 + i * 210; q = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(q).polygon([(x, 0), (x + 54, 0), (x - 60, H_), (x - 114, H_)], fill=(255, 255, 255, 16)); im.alpha_composite(q)
    save(im.filter(ImageFilter.GaussianBlur(1.1)).resize((512, 256), Image.LANCZOS), n)
for q in (('geo_sh0.png', '#f4fbff', '#c4d4d8', 'yak'), ('geo_sh1.png', '#fff4d8', '#d8b888', 'book'), ('geo_sh2.png', '#ffeec8', '#d89a58', 'bap'), ('geo_sh3.png', '#fff8ec', '#d8c4a8', 'sajin'), ('geo_sh4.png', '#ffdca0', '#a85a34', 'hop')): shop(*q)

# 전광판 글자. 점 하나가 전구 하나라 번지지 않게 딱 끊어서 그림. Resources/Geo/led.png, led.txt
R_ = os.path.join(H, '..', 'Assets', 'Resources', 'Geo'); os.makedirs(R_, exist_ok=True); sh = Image.new('L', (512, 256), 0); X = Y = 0; row = 0; out = []
for n, s, z in [(str(i), str(i), 13) for i in range(10)] + [('colon', ':', 13), ('uri', '우리', 13), ('sang', '상대', 13), ('hu', '후반', 13), ('yeon', '연장', 13), ('live', '생중계', 12), ('dasi', '다시 보기', 12), ('gol', '골!', 58), ('syut', '슛!', 34), ('makat', '막았다!', 34), ('ige', '이겼다!', 44), ('jyeo', '아깝다', 40), ('gt', '골대!', 34), ('meok', '실점', 34)] + [('b%d' % i, str(i), 26) for i in range(10)]:
    f = F(z); b = f.getbbox(s); w, h = b[2] - b[0] + 2, b[3] - b[1] + 2
    if X + w > 512: X = 0; Y += row + 1; row = 0
    t = Image.new('L', (w, h), 0); ImageDraw.Draw(t).text((1 - b[0], 1 - b[1]), s, font=f, fill=255); sh.paste(t.point(lambda v: 255 if v > 110 else 0), (X, Y)); out.append('%s %d %d %d %d' % (n, X, Y, w, h)); X += w + 1; row = max(row, h)
sh.save(os.path.join(R_, 'led.png')); open(os.path.join(R_, 'led.txt'), 'w').write('\n'.join(out)); print('전광판 글자', len(out), Y + row)

# 빛나는 간판이랑 창을 한 장에 모음. geo.py의 geoL이 자리를 읽어 씀(굽지 않고 그대로 씀)
import json, glob
A_ = Image.new('RGB', (4096, 2048), (10, 10, 12)); X = Y = 0; row = 0; at = {}
for p in sorted([p for p in glob.glob(os.path.join(H, 'img', 'geo_*.png')) if any(k in os.path.basename(p) for k in ('_sg', '_vs', '_w', '_sub', '_st', '_road', '_sh'))], key=lambda p: -(528 if Image.open(p).height == 768 else Image.open(p).height)):
    im = Image.open(p).convert('RGB'); im = im.resize((176, 528), Image.LANCZOS) if im.size == (256, 768) else im; w, h = im.size
    if X + w > 4096: X = 0; Y += row; row = 0
    A_.paste(im, (X, Y)); at[os.path.basename(p)] = [(X + 1.5) / 4096, 1 - (Y + h - 1.5) / 2048, (w - 3) / 4096, (h - 3) / 2048]; X += w; row = max(row, h)
Y += row
for i, c in enumerate(('#fff4d8', '#fff2cc', '#fff4d4', '#ff3a2a', '#ffe2a0', '#ff7a3a', '#ffd9a0', '#fff6e0', '#ff6a2a', '#ffe9b8', '#f0fbff', '#ffffff')): ImageDraw.Draw(A_).rectangle((i * 32, Y, i * 32 + 31, Y + 31), fill=c); at[c] = [(i * 32 + 12) / 4096, 1 - (Y + 20) / 2048, 8 / 4096, 8 / 2048]
O_ = os.path.join(H, '..', 'Assets', 'Art', 'geoL'); os.makedirs(O_, exist_ok=True); A_.save(os.path.join(O_, 'geoL_C.jpg'), quality=93); json.dump(at, open(os.path.join(H, 'img', 'geo_lit.json'), 'w')); print('빛나는 그림', len(at), Y + 32)
