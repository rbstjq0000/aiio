# 얼음땡 상가 맵 간판이랑 벽보(sge.png, 자리는 sge.json). 이름이랑 전화번호는 전부 지어낸 것. python -X utf8 labels24.py
import os, json, math, random; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels.py'), encoding='utf-8').read().split('\nchalk(); papers2()')[0])
r = random.Random(24); BF = 'C:/Windows/Fonts/NanumGothicExtraBold.ttf' if os.path.exists('C:/Windows/Fonts/NanumGothicExtraBold.ttf') else 'C:/Windows/Fonts/malgunbd.ttf'
def F(s): return ImageFont.truetype(BF, int(s))
Wd, Hd = 4096, 4096; im = Image.new('RGB', (Wd, Hd), '#cccccc'); d = ImageDraw.Draw(im); BOX = {}; cur = []
def spot(k, w, h):
    q = [c for c in cur if c[1] >= h and c[2] + w <= Wd and c[1] < h * 3]; c = min(q, key=lambda c: c[1]) if q else None
    if not c: c = [cur[-1][0] + cur[-1][1] if cur else 0, h, 0]; cur.append(c)
    x, y = c[2], c[0]; c[2] += w; assert y + h <= Hd, k; BOX[k] = (x, y, w, h); return x, y
def T(x, y, s, z, c, a='mm', w=0, o=None, fit=None):
    f = F(z)
    if fit:
        while d.textlength(s, font=f) > fit: z *= .96; f = F(z)
    d.text((x, y), s, font=f, fill=c, anchor=a, stroke_width=w, stroke_fill=o or c)
def GL(x, y, s, z, c, kind, fit=None, w=0, o=None, a='mm'):
    """간판집마다 다른 글씨. round 둥근 글씨, ital 눕힌 것, wide 납작한 것, tall 길쭉한 것, brush 페인트로 쓴 것, pen 매직으로 쓴 것. 뒤에 +sh를 붙이면 그림자"""
    k = kind.split('+')[0]; f = F(z * 2); rr = random.Random(s); gl = []
    for ch in s: b = f.getbbox(ch); adv = f.getlength(ch); m = Image.new('L', (int(z * 2.8), int(z * 3)), 0); ImageDraw.Draw(m).text((m.width / 2, m.height / 2), ch, font=f, fill=255, anchor='mm', stroke_width=int(z * .02) if k in ('round', 'brush') else 0); gl.append((m, adv))
    out = Image.new('L', (int(sum(q[1] for q in gl) + z * 3), int(z * 3.2)), 0); X = z * 1.5
    for m, adv in gl:
        if k in ('brush', 'pen'): t = 1 + rr.uniform(-.07, .07); m = m.rotate(rr.uniform(-4, 4), Image.BICUBIC).resize((int(m.width * t), int(m.height * (t + rr.uniform(-.05, .05)))), Image.BICUBIC)
        dy = rr.uniform(-.05, .05) * z if k in ('brush', 'pen') else 0; q = Image.new('L', out.size, 0); q.paste(m, (int(X + adv / 2 - m.width / 2), int(out.height / 2 - m.height / 2 + dy))); out = ImageChops.lighter(out, q); X += adv * (.94 if k in ('round', 'tall') else 1)
    if k == 'round': out = out.filter(ImageFilter.GaussianBlur(z * .075)).point(lambda v: max(0, min(255, (v - 114) * 14)))
    if k in ('brush', 'pen'):
        n = Image.effect_noise((max(4, out.width // int(z * .10 + 4)), max(4, out.height // int(z * .10 + 4))), 60).resize(out.size, Image.BICUBIC); th = z * (.045 if k == 'brush' else .035); e = Image.blend(out.filter(ImageFilter.GaussianBlur(th)), n, .16); cut_ = 118 if k == 'brush' else 150; out = e.point(lambda v: max(0, min(255, (v - cut_) * 12)))
    b = out.getbbox(); out = out.crop(b); sx, sy = {'wide': (1.18, .84), 'tall': (.80, 1.12)}.get(k, (1, 1)); W, H = out.width / 2 * sx, out.height / 2 * sy
    if fit and W > fit: H *= fit / W * (1.12 if k == 'tall' else 1); W = fit
    out = out.resize((max(1, int(W)), max(1, int(H))), Image.LANCZOS)
    if k == 'ital': g = int(out.height * .22); q = Image.new('L', (out.width + g, out.height), 0); q.paste(out, (0, 0)); out = q.transform(q.size, Image.AFFINE, (1, g / out.height, -g, 0, 1, 0), Image.BICUBIC)
    x0 = int(x - out.width * (.5 if a[0] == 'm' else 1 if a[0] == 'r' else 0)); y0 = int(y - out.height / 2)
    if '+sh' in kind: im.paste(Image.new('RGB', out.size, '#2a2622'), (x0 + int(z * .035), y0 + int(z * .04)), out.point(lambda v: v * 5 // 8))
    if w and o: g = w + 2; q = Image.new('L', (out.width + g * 2, out.height + g * 2), 0); q.paste(out, (g, g)); q = q.filter(ImageFilter.MaxFilter(w * 2 + 1)); im.paste(Image.new('RGB', q.size, o), (x0 - g, y0 - g), q)
    im.paste(Image.new('RGB', out.size, c), (x0, y0), out)
from PIL import ImageChops
HOW = {'name': 'wide+sh', 'tkd': 'brush', 'sok': 'plain', 'pia': 'round', 'com': 'ital', 'art': 'pen', 'bad': 'brush', 'eng': 'round+sh', 'vid': 'round+sh', 'wash': 'tall', 'gong': 'wide', 'bus': 'plain', 'van': 'plain+sh', 'cart': 'brush', 'ban': 'tall', 'pro': 'pen', 'v0': 'plain', 'v1': 'brush', 'v2': 'round', 'v3': 'ital', 'v4': 'brush'}
def flex(k, w, h, bg, name, c, sub='', sc='#ffffff', tel='', band=None, w_=0, o=None, at=.5, tight=.86):
    """가게 간판 하나. 큰 이름, 위나 아래로 작은 글씨, 구석에 전화번호"""
    x, y = spot(k, w, h); d.rectangle((x, y, x + w - 1, y + h - 1), fill=bg)
    if band: d.rectangle((x, y + h * .78, x + w - 1, y + h - 1), fill=band)
    GL(x + w * at, y + h * (.42 if sub or tel else .5), name, h * .56, c, HOW.get(k, 'plain'), w * tight, w_, o); sub and T(x + w * (.5 if not tel else .36), y + h * .88, sub, h * .15, sc, fit=w * (.9 if not tel else .62)); tel and T(x + w * .97, y + h * .88, tel, h * .16, sc, 'rm'); return x, y
PEN = ('p1', 'p2', 'p4', 'p7', 'p8')      # 주인이 매직으로 쓴 종이
def stand(k, w, h, bg, lines):
    """벽보. (글, 크기, 색)을 위에서부터"""
    x, y = spot(k, w, h); d.rectangle((x, y, x + w - 1, y + h - 1), fill=bg); t = sum(q[1] for q in lines) * 1.32; yy = y + (h - t) / 2
    for s, z, c in lines: (GL(x + w / 2, yy + z * .66, s, z, c, 'pen', w * .86) if k in PEN else T(x + w / 2, yy + z * .66, s, z, c, fit=w * .88)); yy += z * 1.32
    return x, y
# ── 큰 간판 ──
def noise(w, h, n, lo=0, hi=255):
    """뭉게뭉게한 얼룩. 큰 것 위에 잔 것을 겹쳐서 점박이로 안 보이게. n은 제일 큰 얼룩의 칸 수"""
    a = None; k = 1.0; n = max(2, n)
    for i in range(5):
        q = Image.effect_noise((max(2, min(w, int(n))), max(2, min(h, int(n * h / w) + 1))), 80).resize((w, h), Image.BICUBIC); a = q if a is None else Image.blend(a, q, .42); n *= 2.3
        if n > w: break
    return a.point(lambda v: int(max(0, min(255, (128 + (v - 128) * 1.7 - lo) * 255 / max(1, hi - lo)))))
def old_text(x, y, q, z, c, gone=.3, ghost='#b9ab90', a='mm', edge=None, sh=None):
    """시트지 글씨. gone만큼 삭아서 떨어짐. 떨어진 자리에 풀 자국이 남음"""
    f = F(z); b = d.textbbox((x, y), q, font=f, anchor=a); pad = 14; w, h = int(b[2] - b[0]) + pad * 2, int(b[3] - b[1]) + pad * 2; ox, oy = int(b[0]) - pad, int(b[1]) - pad; m = Image.new('L', (w, h), 0); ImageDraw.Draw(m).text((x - ox, y - oy), q, font=f, fill=255, anchor=a)
    if sh: im.paste(Image.new('RGB', (w, h), sh), (ox + 7, oy + 8), m)
    if edge: e = m.filter(ImageFilter.MaxFilter(7)); im.paste(Image.new('RGB', (w, h), edge), (ox, oy), e)
    im.paste(Image.new('RGB', (w, h), ghost), (ox, oy), m.point(lambda v: int(v * .55))); from PIL import ImageChops
    n = noise(w, h, max(3, w / 60))
    H = n.histogram(); t = 0; acc = 0
    while acc < sum(H) * gone and t < 255: acc += H[t]; t += 1
    k = n.point(lambda v: 255 if v >= t else 0).filter(ImageFilter.GaussianBlur(.8)); col = Image.new('RGB', (w, h), c); col = Image.composite(Image.blend(col, Image.new('RGB', (w, h), '#f0d8c0'), .34), col, noise(w, h, 9, 70, 190)); im.paste(col, (ox, oy), ImageChops.multiply(m, k))
# 은하분식: 하얀 아크릴판 세 장. 빨간 글씨는 볕에 삭고 까만 글씨만 멀쩡함
x, y = spot('bun', 1880, 320); d.rectangle((x, y, x + 1879, y + 319), fill='#eee9da'); [d.line((x + q, y, x + q, y + 320), fill='#a59c88', width=5) for q in (620, 1255)]; old_text(x + 360, y + 128, '은하', 190, '#1d2a55', .04); old_text(x + 960, y + 128, '분식', 190, '#c4382a', .52); old_text(x + 1560, y + 100, '떡볶이 순대', 74, '#c4382a', .40); old_text(x + 1560, y + 190, '튀김 쫄면', 74, '#1d2a55', .06); old_text(x + 960, y + 282, '555-0382', 54, '#22201e', .02)
# 문방구: 골진 함석판에 칠한 입체 글씨. 위에는 나중에 덧붙인 종이 이름표
x, y = spot('mun', 1880, 320)
for q in range(1880): v = int(168 + 22 * math.sin(q / 47 * 2 * math.pi) + (18 if q % 47 < 3 else 0)); d.line((x + q, y, x + q, y + 319), fill=(v, v + 4, v + 2))
for i, (q, c) in enumerate(zip('색종이문방구', ('#2b3f9c',) * 3 + ('#b5402c',) * 3)): old_text(x + 260 + i * 236 + (60 if i > 2 else 0), y + 178, q, 196, c, .30 if i > 2 else .12, '#c9b48c', sh='#4a463e', edge='#8f8a7c')
for i, q in enumerate(('학용품.완구', '사무용품', '복사.코팅', '잡화일절')): X = x + 290 + i * 390; d.rectangle((X, y + 8, X + 250, y + 62), fill='#e9e4d4'); old_text(X + 125, y + 35, q, 42, '#2a2a30', .10)
d.rectangle((x + 1610, y + 262, x + 1862, y + 312), fill='#e9e4d4'); old_text(x + 1736, y + 287, '555-0517', 44, '#2a2a30', .06)
flex('name', 1200, 300, '#b9b1a2', '별 빛 상 가', '#3b3a3a')
flex('tkd', 1500, 340, '#f7f4ea', '별빛태권도', '#c81e28', '유치부 · 초등부 · 차량 운행', '#1b2f6c', '3층 555-0246', w_=3, o='#1b2f6c')
flex('sok', 1500, 340, '#1f7a3e', '으뜸속셈학원', '#ffffff', '초등 전 과목 · 한자 · 숙제 봐 줌', '#ffe66a', '555-0263', '#115228')
flex('pia', 1000, 300, '#f6e6ee', '도레미피아노', '#7a2a6a', '바이올린 · 리코더 · 이론', '#7a2a6a', '555-0119', at=.55); X, Y, _, _ = BOX['pia']; [d.rectangle((X + 24 + i * 22, Y + 70, X + 44 + i * 22, Y + 190), fill='#ffffff', outline='#222222', width=2) for i in range(4)]; [d.rectangle((X + 38 + i * 22, Y + 70, X + 52 + i * 22, Y + 140), fill='#1a1a1a') for i in (0, 1, 2)]
flex('com', 1500, 340, '#2560b8', '바른컴퓨터학원', '#ffffff', '타자 · 워드 · 인터넷 · 홈페이지', '#ffe03a', '2층 555-0290', '#123a7c')
flex('art', 1240, 340, '#f7c928', '참새미술학원', '#1b5a3a', '그림일기 · 포스터 · 찰흙', '#8a2a1a', '555-0431', at=.57, tight=.72); X, Y, _, _ = BOX['art']; [d.ellipse((X + 30 + i % 2 * 70, Y + 60 + i // 2 * 70, X + 86 + i % 2 * 70, Y + 116 + i // 2 * 70), fill=c) for i, c in enumerate(('#e23a28', '#2a7ac8', '#2a9a58', '#f0709a'))]
flex('bad', 1240, 340, '#efe2c2', '조은바둑교실', '#2a2420', '집중력 · 급수 심사', '#7a3a1a', '3층 555-0408', tight=.70); X, Y, _, _ = BOX['bad']; [d.ellipse((X + 40 + i * 1080, Y + 70, X + 140 + i * 1080, Y + 170), fill=c, outline='#2a2420', width=5) for i, c in enumerate(('#1a1a1a', '#ffffff'))]
flex('eng', 1240, 340, '#c8242c', '굿모닝영어', '#ffffff', '파닉스 · 회화 · 원어민', '#ffe03a', '2층 555-0355', '#8a1218')
flex('vid', 1500, 320, '#ffd91e', '꾸러기비디오', '#c81e28', '비디오 · 만화책 · 무협지 대여', '#1b2f8c', '555-0468', w_=4, o='#ffffff')
flex('wash', 1160, 320, '#e6f1f6', '백조세탁소', '#1a5aa8', '드라이 · 수선 · 운동화 빨래', '#1a5aa8', '555-0144', '#bcdcec')
flex('gong', 1000, 256, '#1c8a7c', '공중전화', '#ffffff'); flex('bus', 900, 256, '#1f7a4a', '별빛상가 앞', '#ffffff', '17   33-1   마을 02', '#ffe03a')
flex('van', 1200, 230, '#ffcf1a', '으뜸속셈학원', '#1a3a8a', '', '#1a3a8a', '555-0263'); flex('cart', 1500, 230, '#e23a28', '떡볶이  오뎅  순대  튀김', '#ffffff'); flex('ban', 2000, 230, '#ffffff', '여름방학 특강 원생 모집', '#d8202a', '별빛태권도 · 줄넘기 · 수영 · 캠프', '#1b2f8c'); flex('pro', 1200, 230, '#ffe03a', '신프로 입고', '#d8202a')
# ── 세로 간판 ──
def vert(k, w, h, bg, s, c, foot=''):
    x, y = spot(k, w, h); d.rectangle((x, y, x + w - 1, y + h - 1), fill=bg); n = len(s); z = min(w * .78, h * .86 / n / 1.05); [GL(x + w / 2, y + h * .06 + (i + .5) * (h * (.80 if foot else .90) / n), q, z, c, HOW[k]) for i, q in enumerate(s)]; foot and T(x + w / 2, y + h * .93, foot, w * .24, c, fit=w * .9)
vert('v0', 230, 900, '#1b2f8c', '속셈학원', '#ffe03a', '1층'); vert('v1', 230, 900, '#c8242c', '태권도', '#ffffff', '3층'); vert('v2', 230, 900, '#f6f2e6', '피아노', '#7a2a6a', '1층'); vert('v3', 230, 900, '#2560b8', '컴퓨터', '#ffffff', '2층'); vert('v4', 230, 900, '#2a9a58', '바둑', '#ffffff', '3층')
# ── 벽보 ──
P = lambda k, bg, *l: stand(k, 400, 520, bg, l); N, K_, E, G_ = '#1b2f8c', '#22201e', '#d8202a', '#1f7a3e'
P('p0', '#ffffff', ('차림표', 74, E), ('떡볶이  1,000', 44, K_), ('라볶이  2,000', 44, K_), ('쫄면  2,500', 44, K_), ('순대  2,000', 44, K_), ('김밥  1,000', 44, K_), ('라면  1,500', 44, K_)); P('p1', '#fff2b0', ('물은', 90, N), ('셀프', 130, E)); P('p2', '#ffffff', ('외상', 120, E), ('안 됨', 110, K_)); P('p3', '#d8f0dc', ('구구단', 84, G_), ('못 외우면', 60, K_), ('남기', 110, E)); P('p4', '#f6e6ee', ('연습 열 번', 70, '#7a2a6a'), ('동그라미', 74, K_), ('한 개', 74, K_)); P('p5', '#ffffff', ('복도에서', 78, N), ('뛰지 말 것', 78, E), ('관리실', 44, K_)); P('p6', '#ffe03a', ('슬리퍼', 90, K_), ('신고 가지', 70, K_), ('마세요', 70, E)); P('p7', '#eef3fa', ('화장실 열쇠', 66, N), ('분식집에', 66, K_), ('있음', 66, K_)); P('p8', '#ffffff', ('주차 금지', 84, E), ('견인함', 96, K_)); P('p9', '#c8242c', ('셔터 앞', 84, '#ffffff'), ('물건 금지', 74, '#ffe03a'))
# 구구단표, 한글 음이름, 시간표
x, y = spot('gu', 760, 520); d.rectangle((x, y, x + 759, y + 519), fill='#fffbe6'); [T(x + 50 + (a - 2) % 4 * 185, y + 40 + (a - 2) // 4 * 250 + b * 23, f'{a} x {b} = {a * b}', 22, N if a % 2 else G_, 'lm') for a in range(2, 10) for b in range(1, 10)]
x, y = spot('kb', 760, 260); d.rectangle((x, y, x + 759, y + 259), fill='#ffffff'); [d.rectangle((x + 20 + i * 90, y + 20, x + 108 + i * 90, y + 240), outline='#222222', width=4) for i in range(8)]; [T(x + 64 + i * 90, y + 205, q, 34, E) for i, q in enumerate('도레미파솔라시도')]; [d.rectangle((x + 82 + i * 90, y + 20, x + 136 + i * 90, y + 140), fill='#1a1a1a') for i in (0, 1, 3, 4, 5)]
x, y = spot('bb', 1400, 520); d.rectangle((x, y, x + 1399, y + 519), fill='#23483a')
for i, s in enumerate(('6월 11일 화요일', '37 x 24 =', '3/4 + 1/8 =', '(1) 사과 5개를 7명이')): T(x + 60, y + 70 + i * 105, s, 62, '#eef2e6', 'lm')
T(x + 900, y + 90, '숙제', 70, '#ffe9a0', 'lm'); T(x + 900, y + 180, '문제집 42~45', 54, '#eef2e6', 'lm'); T(x + 900, y + 330, '떠든 사람', 56, '#ffb8c0', 'lm'); T(x + 900, y + 410, '덕배  덕배  동수', 54, '#eef2e6', 'lm')
# 분식집 벽에 나란히 붙인 차림표 종이, 자판기 앞, 층 안내
x, y = spot('menu', 1000, 420); d.rectangle((x, y, x + 999, y + 419), fill='#cfc7b4')
for i, q in enumerate(('떡볶이', '라볶이', '순대', '튀김', '김밥', '쫄면', '우동', '라면', '만두', '돈까스', '팥빙수', '사이다')): X = x + 6 + i * 83; d.rectangle((X, y + 8, X + 74, y + 412), fill='#e99a4e' if i % 3 else '#f2c46a'); [T(X + 37, y + 60 + j * (62 if len(q) > 3 else 74), c, 54, '#2a1208') for j, c in enumerate(q)]; T(X + 37, y + 382, ('1000', '2000', '2000', '300', '1000', '2500', '2000', '1500', '1500', '4000', '3000', '500')[i], 26, '#a01c10')
im = im.filter(ImageFilter.GaussianBlur(0)); d = ImageDraw.Draw(im)
x, y = spot('vend', 330, 330); d.rectangle((x, y, x + 329, y + 329), fill='#e8f2f6')
for i in range(12): X, Y = x + 20 + i % 6 * 50, y + 20 + i // 6 * 150; d.rounded_rectangle((X, Y, X + 38, Y + 84), 8, fill=('#c8242c', '#e8861a', '#2a7a48', '#2560b8', '#7a4a2a', '#f0e6d0')[(i * 5 + i // 6) % 6]); d.rectangle((X, Y + 30, X + 38, Y + 50), fill='#ffffff'); d.rounded_rectangle((X + 4, Y + 98, X + 34, Y + 114), 5, fill='#d83a2a')
stand('stair', 620, 330, '#ffffff', [('3층  태권도 · 바둑', 58, N), ('2층  컴퓨터 · 영어 · 미술', 50, G_), ('1층  속셈 · 피아노', 58, E)])
x, y = spot('tile', 330, 330); d.rectangle((x, y, x + 329, y + 329), fill='#f7f0da'); T(x + 165, y + 90, '6', 130, E); [T(x + 30 + i % 7 * 45, y + 190 + i // 7 * 28, str(i + 1), 20, E if i % 7 == 1 else K_) for i in range(30) if i // 7 < 5]
# 우유 상자, 라면 상자 같은 것 옆면, 가스통 글씨
for k, bg, s, c in (('c0', '#c8a06a', '꼬불라면', '#c8242c'), ('c1', '#cda874', '복사 용지', '#1b2f8c'), ('c2', '#c69c64', '참기름', '#d8501a'), ('c3', '#1f6ab8', '아침우유', '#ffffff')): x, y = spot(k, 400, 256); d.rectangle((x, y, x + 399, y + 255), fill=bg); T(x + 200, y + 128, s, 78, c, fit=350)
from PIL import ImageChops, ImageEnhance
def ramp(w, h, f): a = Image.new('L', (1, h)); a.putdata([int(255 * max(0, min(1, f(j / h)))) for j in range(h)]); return a.resize((w, h))
def side(w, h, e):
    """테두리에서 e만큼 안쪽까지 끼는 때"""
    a = Image.new('L', (w, h), 255); ImageDraw.Draw(a).rectangle((e, e, w - e, h - e), fill=0); return a.filter(ImageFilter.GaussianBlur(e * .8))
def streaks(w, h, n, lo, hi, wd=3, top=0):
    """위에서 흘러내린 가는 물 자국. 아래로 갈수록 옅어짐"""
    m = Image.new('L', (w, h), 0); q = ImageDraw.Draw(m)
    for _ in range(n):
        X = r.uniform(0, w); L = h * r.uniform(lo, hi); v = r.randint(60, 200); W = r.randint(1, wd); X2 = X + r.uniform(-3, 3)
        for j in range(12): q.line((X + (X2 - X) * j / 12, top + L * j / 12, X + (X2 - X) * (j + 1) / 12, top + L * (j + 1) / 12), fill=int(v * (1 - j / 12) ** 1.2), width=W)
    return m.filter(ImageFilter.GaussianBlur(1.3))
def wear(k, old, rust=.5, lamp=False, peel=0):
    """간판 하나를 낡게. old 0~1. 멀리서는 멀쩡하고 가까이서 보면 때가 보이는 만큼만. 볕에 바래고, 위에서 물때가 흐르고, 못 자리에서 녹물, 테두리에 먼지"""
    x, y, w, h = BOX[k]; a = im.crop((x, y, x + w, y + h)).convert('RGB'); mul = lambda a, c, m: Image.composite(ImageChops.multiply(a, Image.new('RGB', (w, h), c)), a, m); sc = lambda m, t: m.point(lambda v: int(v * t)); lo = min(w, h)
    a = ImageEnhance.Color(a).enhance(1 - .34 * old); a = Image.composite(Image.blend(a, Image.new('RGB', (w, h), '#efe3c8'), .12 + .20 * old), a, sc(ImageChops.multiply(ramp(w, h, lambda t: 1 - t * .6), noise(w, h, 4, 60, 190)), .4 + .6 * old))
    if lamp:      # 속에 든 형광등 자리만 살짝 밝게 비침
        for i in range(2): m = Image.new('L', (w, h), 0); Y = h * (.3 + i * .36); ImageDraw.Draw(m).rectangle((w * .03, Y - h * .03, w * .97, Y + h * .03), fill=255); a = Image.composite(Image.blend(a, Image.new('RGB', (w, h), '#ffffff'), .09), a, m.filter(ImageFilter.GaussianBlur(h * .06)))
    a = mul(a, '#c3b496', sc(noise(w, h, 3, 90, 230), .42 * old)); a = mul(a, '#a8987c', sc(noise(w, h, w / 40, 150, 250), .20 * old))
    a = mul(a, '#75664e', sc(streaks(w, h, int(w / 9 * old), .12, .95, 3), .60 * old)); a = mul(a, '#5e5140', sc(streaks(w, h, int(w / 70 * old) + 1, .3, 1, 7), .50 * old))
    a = mul(a, '#7d6e58', sc(side(w, h, max(2, int(lo * .03))), .25 + .40 * old)); a = mul(a, '#6e604c', sc(ImageChops.multiply(ramp(w, h, lambda t: (t - .88) * 8), noise(w, h, w / 60, 50, 200)), .65 * old))
    if rust:
        m = Image.new('L', (w, h), 0); q = ImageDraw.Draw(m); n = max(1, w // 480)
        for i in range(n + 1):
            for up in (0, 1):
                X = 12 + i * (w - 24) / n + r.randint(-3, 3); Y = 9 if not up else h - 11; q.ellipse((X - 4, Y - 4, X + 4, Y + 4), fill=230)
                if not up and r.random() < rust:
                    L = r.uniform(.12, .6) * h
                    for _ in range(4): X1 = X + r.uniform(-3, 3); T = L * r.uniform(.3, 1); v = r.randint(60, 150); [q.line((X1, Y + T * j / 10, X1, Y + T * (j + 1) / 10), fill=int(v * (1 - j / 10)), width=r.randint(1, 3)) for j in range(10)]
        a = Image.composite(Image.new('RGB', (w, h), '#8a5230'), a, sc(m.filter(ImageFilter.GaussianBlur(1.2)), .75))
    if peel:      # 시트지 귀퉁이가 말려 올라가서 밑판이 보임. 이은 자리 줄이랑 잔주름도
        q = ImageDraw.Draw(a, 'RGBA')
        for cx, cy, sx, sy in r.sample([(0, 0, 1, 1), (w, 0, -1, 1), (0, h, 1, -1), (w, h, -1, -1)], 1 + int(peel * 2.2)):
            A, B = lo * r.uniform(.10, .16) * (.6 + peel), lo * r.uniform(.08, .20) * (.6 + peel); q.polygon([(cx, cy), (cx + sx * A, cy), (cx + sx * A * .45, cy + sy * B * .5), (cx, cy + sy * B)], fill='#c9c1ae'); q.line([(cx + sx * A, cy), (cx + sx * A * .5, cy + sy * B * .55), (cx, cy + sy * B)], fill=(40, 34, 26, 150), width=4); q.line([(cx + sx * (A + 7), cy), (cx + sx * (A * .5 + 7), cy + sy * (B * .55 + 6)), (cx, cy + sy * (B + 7))], fill=(255, 255, 255, 110), width=6)
        if w > 900: X = w * r.uniform(.3, .7); q.line((X, 0, X, h), fill=(30, 24, 18, 80), width=2); q.line((X + 2, 0, X + 2, h), fill=(255, 255, 255, 70), width=2)
        for _ in range(int(w / 260 * peel) + 1): X, Y, L = r.uniform(20, w - 20), r.uniform(0, h * .7), r.uniform(.06, .22) * h; u = r.uniform(-9, 9); q.line((X, Y, X + u, Y + L), fill=(255, 255, 255, 85), width=2); q.line((X + 3, Y, X + u + 3, Y + L), fill=(0, 0, 0, 55), width=2)
    im.paste(a, (x, y))
for k, o, ru, la, pe in (('bun', .95, .9, 0, 0), ('mun', .9, 1.0, 0, 0), ('name', .85, 1.0, 0, .5), ('tkd', .7, .7, 1, .3), ('sok', .5, .4, 1, .2), ('pia', .75, .6, 1, .6), ('com', .22, .15, 1, 0), ('art', .6, .5, 1, .5), ('bad', .95, .9, 1, .7), ('eng', .18, .1, 1, 0), ('vid', .65, .5, 1, .5), ('wash', .9, .9, 0, .6), ('gong', .5, .4, 0, .3), ('bus', .5, .5, 0, .2), ('van', .4, .1, 0, .3), ('cart', .7, 0, 0, 0), ('ban', .6, 0, 0, 0), ('pro', .5, .2, 0, .5), ('v0', .55, .7, 1, .3), ('v1', .8, .8, 1, .4), ('v2', .7, .7, 1, .3), ('v3', .25, .2, 1, 0), ('v4', .9, .9, 1, .6), ('stair', .6, 0, 0, .4), ('menu', .55, 0, 0, 0), ('kb', .4, 0, 0, 0), ('gu', .5, 0, 0, 0), ('vend', .4, .3, 0, 0), ('tile', .3, 0, 0, 0)): wear(k, o, ru, la, pe)
for k in ['p%d' % i for i in range(10)]: wear(k, r.uniform(.25, .65), 0, 0, 0); x, y, w, h = BOX[k]; q = ImageDraw.Draw(im, 'RGBA'); [q.polygon([(X, Y), (X + 70, Y + r.randint(-6, 6)), (X + 68, Y + 24), (X - 2, Y + 22)], fill=(214, 190, 120, 150)) for X, Y in ((x + 6, y + 6), (x + w - 78, y + 6))]
im = im.filter(ImageFilter.GaussianBlur(.5)); im.convert('RGB').save(os.environ['TRY']) if os.environ.get('TRY') else save(im, 'sge.png'); json.dump({'size': (Wd, Hd), 'box': BOX}, open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'img', 'sge.json'), 'w')); print(cur, len(BOX))
