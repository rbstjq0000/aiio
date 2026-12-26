# 간판, 과자 봉지, 포스터 그림. 블렌더 말고 그냥 파이썬으로 실행: python labels.py
# 상표는 전부 지어낸 이름. 글씨는 나눔고딕(OFL)을 굵게 덧칠. 글꼴 파일은 저장소에 안 넣음
import os, math, random
from PIL import Image, ImageDraw, ImageFont, ImageFilter

HERE = os.path.dirname(os.path.abspath(__file__))
IMG = os.path.join(HERE, 'img')
os.makedirs(IMG, exist_ok=True)
FONT = 'C:/Windows/Fonts/NanumGothic.ttf'


def font(s): return ImageFont.truetype(FONT, int(s))


def text(im, xy, t, size, fill, bold=.05, edge=None, ew=0, ang=0, sx=1.0, gap=0, anchor='mm'):
    """굵은 글씨. bold는 글자 크기에 견준 덧칠 두께, edge는 테두리 색"""
    f = font(size); bold = min(bold, .042) if size >= 80 else min(bold, .05); b = max(1, round(size * bold)); W = int(size * (len(t) + 2) * 1.1 + 40); H = int(size * 1.9 + ew * 2)
    la = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(la)
    w = sum(d.textlength(c, font=f) + gap for c in t) - gap; x = (W - w) / 2
    for ps in ((1, 0) if edge else (0,)):
        cx = x
        for c in t:
            if ps: d.text((cx, H / 2), c, font=f, fill=edge, anchor='lm', stroke_width=b + ew, stroke_fill=edge)
            else: d.text((cx, H / 2), c, font=f, fill=fill, anchor='lm', stroke_width=b, stroke_fill=fill)
            cx += d.textlength(c, font=f) + gap
    if sx != 1: la = la.resize((int(W * sx), H), Image.LANCZOS)
    if ang: la = la.rotate(ang, expand=True, resample=Image.BICUBIC)
    im.alpha_composite(la, (max(0, int(xy[0] - la.width / 2)), max(0, int(xy[1] - la.height / 2)))) if xy[0] - la.width / 2 >= 0 and xy[1] - la.height / 2 >= 0 else im.paste(la, (int(xy[0] - la.width / 2), int(xy[1] - la.height / 2)), la)


def new(w, h, c): return Image.new('RGBA', (w, h), c)
def save(im, n): im.convert('RGBA').save(os.path.join(IMG, n))


def burst(d, x, y, r, c, n=11, seed=3):
    """만화 "펑" 모양. 뾰족한 데 길이랑 벌어진 각이 다 달라서 햇살 무늬로 안 보임"""
    q = random.Random(seed); a = q.random(); p = []
    for i in range(n): a += 2 * math.pi / n * q.uniform(.72, 1.28); w = 2 * math.pi / n; R = r * q.uniform(.74, 1.04); s = r * q.uniform(.50, .62); p += [(x + math.cos(a) * R, y + math.sin(a) * R * .92), (x + math.cos(a + w * .48) * s, y + math.sin(a + w * .48) * s * .92)]
    d.polygon(p, fill=c)
def star(d, x, y, r, c, n=5, k=.45, a0=-math.pi / 2):
    d.polygon([(x + math.cos(a0 + i * math.pi / n) * (r if i % 2 == 0 else r * k), y + math.sin(a0 + i * math.pi / n) * (r if i % 2 == 0 else r * k)) for i in range(n * 2)], fill=c)


def dots(d, box, c, gap=64, r0=20, r1=4, slant=.5):
    """점무늬. 위에서 아래로 갈수록 작아짐. 햇살처럼 퍼지는 무늬는 욱일기로 보여서 안 씀"""
    x0, y0, x1, y1 = box; j = 0; y = y0
    while y < y1 + r0:
        r = r0 + (r1 - r0) * (y - y0) / max(1, y1 - y0); x = x0 + (gap * slant if j % 2 else 0)
        while x < x1 + r0: d.ellipse((x - r, y - r, x + r, y + r), fill=c); x += gap
        y += gap * .5; j += 1


def slash(d, box, c, w=44, gap=96, lean=.45):
    """비스듬한 줄무늬"""
    x0, y0, x1, y1 = box; k = (y1 - y0) * lean; x = x0 - k
    while x < x1 + k: d.polygon([(x + k, y0), (x + k + w, y0), (x + w, y1), (x, y1)], fill=c); x += gap


# ── 간판 ── 글씨만 하얀 그림(칠은 블렌더에서)
def sign(name, t, w=2400, h=280, size=190, gap=26, sub=None):
    im = new(w, h, '#000000'); d = ImageDraw.Draw(im)
    text(im, (w / 2, h / 2), t, size, '#ffffff', bold=.075, gap=gap)
    d.rounded_rectangle((16, 16, w - 17, h - 17), 10, outline='#ff0000', width=9)
    if sub:
        for s, x in sub: text(im, (x, h / 2), s, size * .42, '#ffffff', bold=.05, gap=6)
    save(im, name)


# ── 과자 봉지 ── 한 장에 여섯 개
def bags():
    W, H = 512, 640; im = new(W * 3, H * 2, '#ffffff')
    L = [('달구름콘', '#f2b52c', '#c8321e', '#fff6d8', 'moon', '고소한 옥수수 맛'), ('파삭감자', '#2f8a4c', '#ffe14a', '#ffffff', 'chip', '얇고 짭짤한 맛'), ('콩콩볼', '#d8362c', '#ffffff', '#ffd94a', 'ball', '한입에 쏙'),
         ('땅콩딱지', '#8a4a24', '#ffd98a', '#fff2d0', 'nut', '오독오독 땅콩'), ('옥수수별', '#2c6fb8', '#ffe14a', '#ffffff', 'star', '별 모양 과자'), ('쌀알톡톡', '#e8708a', '#ffffff', '#7a1f3a', 'rice', '달콤한 쌀 튀밥')]
    for i, (t, bg, fg, c3, k, sub) in enumerate(L):
        p = new(W, H, bg); d = ImageDraw.Draw(p)
        light = tuple(min(255, int(int(bg[j:j + 2], 16) * 1.18 + 14)) for j in (1, 3, 5))
        (dots(d, (0, 40, W, 420), light, 60, 24, 5) if i % 2 == 0 else slash(d, (0, 0, W, H), light, 40, 92))
        d.rectangle((0, 0, W, 46), fill=c3); d.rectangle((0, H - 46, W, H), fill=c3)
        for x in range(0, W, 16): d.line((x, 0, x, 40), fill=bg, width=3); d.line((x, H - 40, x, H), fill=bg, width=3)
        d.ellipse((W / 2 - 170, 270, W / 2 + 170, 560), fill=c3)
        r = random.Random(i)
        if k == 'moon':
            d.ellipse((150, 300, 360, 510), fill='#f7c93a'); d.ellipse((205, 280, 400, 475), fill=c3)
            for a in range(5): x, y = 250 + a * 28, 480 - a * 9; d.polygon([(x, y - 46), (x - 22, y + 22), (x + 22, y + 22)], fill='#e08a1e'); d.arc((x - 22, y + 8, x + 22, y + 34), 0, 180, fill='#a85a10', width=5)
        if k == 'chip':
            for a in range(7):
                x, y = 160 + r.random() * 190, 330 + r.random() * 160; d.ellipse((x - 58, y - 38, x + 58, y + 38), fill='#f2cf62', outline='#c8922a', width=5); d.arc((x - 36, y - 22, x + 36, y + 22), 200, 330, fill='#dca83a', width=5)
        if k == 'ball':
            for a in range(11):
                x, y = 160 + r.random() * 195, 320 + r.random() * 185; d.ellipse((x - 34, y - 34, x + 34, y + 34), fill='#b8641e', outline='#7a3a10', width=4); d.ellipse((x - 18, y - 22, x - 2, y - 8), fill='#f0b070')
        if k == 'nut':
            for a in range(6):
                x, y = 170 + (a % 3) * 86, 360 + (a // 3) * 96; d.ellipse((x - 30, y - 44, x + 30, y + 8), fill='#d89a50', outline='#8a5420', width=4); d.ellipse((x - 34, y - 8, x + 34, y + 48), fill='#d89a50', outline='#8a5420', width=4)
        if k == 'star':
            for a in range(8): star(d, 160 + r.random() * 195, 335 + r.random() * 160, 44, '#f2b52c', a0=r.random() * 6);
        if k == 'rice':
            for a in range(34):
                x, y = 140 + r.random() * 235, 305 + r.random() * 215; d.ellipse((x - 15, y - 9, x + 15, y + 9), fill='#fff8ea', outline='#e0b890', width=3)
        text(p, (W / 2, 168), t, 118 if len(t) < 4 else 104, fg, bold=.09, edge='#3a1a14' if fg != '#c8321e' else '#fff6d8', ew=9, ang=5, sx=1.0)
        d = ImageDraw.Draw(p); d.rounded_rectangle((110, 78, 250, 112), 14, fill=c3)
        text(p, (W / 2, 556), sub, 32, '#ffffff' if c3 == '#7a1f3a' else '#3a2a24', bold=.05, edge=c3, ew=7)
        star(d, 440, 92, 34, c3); text(p, (440, 94), '500', 20, bg, bold=.06); text(p, (180, 95), '샛별식품', 24, bg, bold=.05)
        im.paste(p, ((i % 3) * W, (i // 3) * H))
    save(im, 'bags.png')


# ── 가격표 ── 넉 장
def tags():
    im = new(1024, 128, '#fff6dc')
    for i, t in enumerate(('500원', '300원', '200원', '700원')):
        d = ImageDraw.Draw(im); d.rectangle((i * 256 + 5, 5, i * 256 + 250, 122), outline='#c8382a', width=7); text(im, (i * 256 + 128, 64), t, 78, '#24262c', bold=.03)
    save(im, 'tags.png')


# ── 분필 낙서 ── 사방치기
def chalk():
    r = random.Random(4); im = new(1536, 800, '#000000'); d = ImageDraw.Draw(im)

    def ln(a, b):
        n = int(math.dist(a, b) / 3); wob = r.random() * 9
        for i in range(n):
            t = i / n; x, y = a[0] + (b[0] - a[0]) * t + math.sin(t * 7 + wob) * 4, a[1] + (b[1] - a[1]) * t + math.cos(t * 6 + wob) * 4; w = 6 + r.random() * 5; d.ellipse((x - w, y - w, x + w, y + w), fill=(int(170 + r.random() * 85),) * 3)

    def bx(x0, y0, x1, y1): ln((x0, y0), (x1, y0)); ln((x1, y0), (x1, y1)); ln((x1, y1), (x0, y1)); ln((x0, y1), (x0, y0))
    q = 190
    for i, (x, y) in enumerate(((0, 1), (1, 1), (2, .5), (2, 1.5), (3, 1), (4, .5), (4, 1.5))): x0, y0 = 90 + x * q, 100 + y * q; bx(x0, y0, x0 + q, y0 + q); text(im, (x0 + q / 2, y0 + q / 2), str(i + 1), 88, '#d8d8d8', bold=.03, ang=r.uniform(80, 100)); d = ImageDraw.Draw(im)
    for i in range(24): a, b = -1.57 + i / 24 * 3.14, -1.57 + (i + 1) / 24 * 3.14; ln((90 + 5 * q + math.cos(a) * q, 100 + 1.5 * q + math.sin(a) * q), (90 + 5 * q + math.cos(b) * q, 100 + 1.5 * q + math.sin(b) * q))
    save(im.filter(ImageFilter.GaussianBlur(1.2)), 'chalk.png')


# ── 종이 ── 포스터, 손글씨, 전단지
def papers():
    W = 2048; im = new(W, 1024, '#f4ead2')
    a = new(512, 680, '#f6ecd0'); d = ImageDraw.Draw(a); d.rectangle((24, 24, 488, 440), fill='#2f6fb4'); dots(d, (40, 40, 480, 430), '#3f82c8', 56, 6, 20); d.rectangle((0, 441, 512, 680), fill='#f6ecd0'); d.rectangle((0, 0, 23, 680), fill='#f6ecd0'); d.rectangle((489, 0, 512, 680), fill='#f6ecd0'); d.rectangle((0, 0, 512, 23), fill='#f6ecd0')
    d.ellipse((136, 96, 376, 336 + 60), fill='#fff6e0')
    for q, c in ((1.0, '#e8583a'), (.66, '#f2a52c'), (.34, '#ffe27a')): d.polygon([(256 + x * 88 * q, 366 - y * 236 * q) for x, y in ((0, 1), (.30, .72), (.42, .80), (.78, .42), (.86, .18), (.62, 0), (-.62, 0), (-.88, .20), (-.72, .50), (-.40, .60), (-.28, .82))], fill=c)
    text(a, (256, 520), '불조심', 118, '#c8382a', bold=.08); text(a, (256, 622), '꺼진 불도 다시 보자', 44, '#2a2a30', bold=.05); im.paste(a, (0, 0))
    b = new(512, 680, '#f8f0dc'); d = ImageDraw.Draw(b); d.rectangle((24, 24, 488, 440), fill='#d04a34'); d.ellipse((110, 90, 402, 382), fill='#fff6e0')
    d.polygon([(214, 196), (298, 196), (278, 352), (234, 352)], fill='#4a4a54'); d.ellipse((196, 118, 316, 238), fill='#8a8a94'); [d.line((200 + k * 16, 130, 200 + k * 16, 226), fill='#5a5a64', width=3) for k in range(1, 7)]; d.rectangle((196, 206, 316, 222), fill='#e0b040'); star(d, 150, 150, 26, '#f2a52c'); star(d, 366, 300, 30, '#f2a52c'); star(d, 352, 140, 18, '#3f82c8')
    text(b, (256, 520), '노래자랑', 108, '#2a2a30', bold=.08); text(b, (256, 622), '토요일 샛별 슈퍼 앞', 44, '#c8382a', bold=.05); im.paste(b, (512, 0))
    c = new(512, 340, '#f7efd8'); text(c, (256, 120), '외상 사절', 104, '#1f3f9a', bold=.03, ang=2); text(c, (256, 240), '주인 백', 44, '#c8382a', bold=.02, ang=-1); im.paste(c, (1024, 0))
    e = new(512, 340, '#fdf6e4'); text(e, (256, 110), '얼음 있음', 104, '#c8382a', bold=.04, ang=-2); text(e, (256, 236), '두부 콩나물 부탄가스', 50, '#24262c', bold=.02, ang=1); im.paste(e, (1024, 340))
    f = new(512, 340, '#f6e9c4'); text(f, (256, 84), '자전거 수리', 66, '#24262c', bold=.05); text(f, (256, 178), '골목 끝 파란 대문', 46, '#24262c', bold=.02); [ImageDraw.Draw(f).line((x, 236, x, 340), fill='#a89a78', width=3) for x in range(0, 513, 64)]; im.paste(f, (1536, 0))
    g = new(512, 340, '#ffe08a'); text(g, (256, 100), '방 있음', 116, '#b8281e', bold=.06); text(g, (256, 230), '햇볕 잘 듦', 56, '#24262c', bold=.03); im.paste(g, (1536, 340))
    h = new(1024, 340, '#e2432c'); d = ImageDraw.Draw(h); d.rounded_rectangle((14, 14, 1009, 325), 26, outline='#fff3d2', width=8)
    for i, (t, q) in enumerate([('눈꽃바', '#9fd8f0'), ('수박얼음', '#7ac46a'), ('딸기구름', '#ff9ab0')]):
        x = 176 + i * 336; d.ellipse((x - 128, 40, x + 128, 296), fill='#fff3d2'); d.rounded_rectangle((x - 40, 62, x + 40, 188), 38, fill=q, outline='#7a4a3a', width=5); d.rounded_rectangle((x - 9, 186, x + 9, 222), 6, fill='#d8a860', outline='#7a4a3a', width=4); d.ellipse((x - 26, 80, x - 8, 120), fill='#ffffff'); text(h, (x, 250), t, 46, '#b8281e', bold=.06)
    im.paste(h, (0, 684));
    k = new(512, 340, '#2a5a9c'); text(k, (256, 170), '얼음과자', 104, '#ffffff', bold=.08, edge='#16305a', ew=8); im.paste(k, (1024, 684))
    z = new(512, 340, '#d8b078'); d = ImageDraw.Draw(z); text(z, (256, 120), '꼬불라면', 100, '#b8281e', bold=.07); text(z, (256, 220), '40봉 들이', 48, '#4a3020', bold=.04); d.line((60, 280, 452, 280), fill='#4a3020', width=8); im.paste(z, (1536, 684))
    save(im, 'papers.png')


# ── 오락기 ── 방구차 대작전
def arcade():
    im = new(1024, 1024, '#0a1024'); d = ImageDraw.Draw(im); r = random.Random(3)
    for _ in range(90): x, y = r.randrange(1024), r.randrange(560); d.rectangle((x, y, x + 5, y + 5), fill='#5a6a9a')
    d.rectangle((0, 560, 1024, 768), fill='#1c3a2a')
    for x in range(0, 1024, 128): d.rectangle((x + 14, 470 - (x // 128 % 3) * 40, x + 114, 566), fill='#28406a'); [d.rectangle((x + 30 + a * 40, 500, x + 48 + a * 40, 518), fill='#ffd35a') for a in range(2)]
    d.rectangle((140, 610, 380, 700), fill='#5ad08a'); d.rectangle((300, 570, 380, 640), fill='#8af0b0'); [d.ellipse((x, 680, x + 50, 730), fill='#e8e8f0') for x in (160, 310)]
    for i in range(6): d.ellipse((10 + i * 22, 590 + (i % 2) * 26, 90 + i * 22, 670 + (i % 2) * 26), fill='#b8c4d8')
    for x, y in ((600, 380), (700, 300), (790, 420), (880, 340), (680, 470)): d.rectangle((x, y, x + 34, y + 22), fill='#ff8a7a'); d.rectangle((x - 14, y - 14, x + 12, y), fill='#d8e4ff'); d.rectangle((x + 20, y - 14, x + 46, y), fill='#d8e4ff')
    text(im, (512, 110), '1등 SGU 98800', 62, '#ffd35a', bold=.06); text(im, (512, 210), '동전을 넣으시오', 56, '#ff8a7a', bold=.05)
    m = new(1024, 256, '#f7c83a'); d = ImageDraw.Draw(m); slash(d, (0, 0, 1024, 256), '#ffdb6a', 52, 118); text(m, (512, 128), '방구차 대작전', 128, '#c8281e', bold=.09, edge='#fffaf0', ew=10, ang=2); im.paste(m, (0, 768))
    save(im, 'arcade.png')


sign('sign_super.png', '샛별 슈퍼')
sign('sign_barber.png', '멋쟁이 이발관', w=1800, h=250, size=165, gap=14)
sign('sign_rice.png', '대풍 쌀, 연탄', w=1700, h=230, size=150, gap=14)
# ── 하드 봉지 ── 한 장에 세 개. 이름은 통 앞 그림이랑 같음
def bars():
    W, H = 960, 384; im = new(W, H * 3, '#ffffff')
    for i, (t, bg, c, fg, sub) in enumerate((('눈꽃바', '#e9f6fc', '#5db4e4', '#1f5fae', '이가 시린 맛'), ('수박얼음', '#3f9a4c', '#e8483a', '#fff6d8', '씨까지 들어 있음'), ('딸기구름', '#ffb0c4', '#fff6f8', '#c8285a', '구름처럼 사르르'))):
        p = new(W, H, bg); d = ImageDraw.Draw(p); r = random.Random(i + 5)
        if i == 0: [star(d, r.randrange(60, 900), r.randrange(20, 364), r.randrange(12, 30), '#bfe3f6', 6, .3) for _ in range(26)]
        if i == 1: [d.polygon([(x, 0), (x + 46, 0), (x + 20, H), (x - 26, H)], fill='#2f7a3c') for x in range(0, W, 104)]; d.ellipse((250, 40, 910, 344), fill=c); [d.ellipse((x, y, x + 14, y + 24), fill='#2a1a18') for x, y in ((300, 150), (850, 180), (330, 236), (820, 262), (560, 62), (640, 306))]
        if i == 2: [d.ellipse((x - q, y - q * .7, x + q, y + q * .7), fill=c) for x, y, q in ((330, 210, 90), (430, 160, 110), (570, 150, 130), (700, 170, 110), (810, 215, 90), (570, 235, 230))]
        d.rectangle((0, 0, 40, H), fill=c); d.rectangle((W - 40, 0, W, H), fill=c)
        k = (('#9fd8f4', '#1f5fae'), ('#7ac46a', '#fff6d8'), ('#ff98b4', '#c8285a'))[i]
        d.rounded_rectangle((104, 70, 196, 246), 44, fill=k[0], outline=k[1], width=8); d.rounded_rectangle((138, 246, 162, 326), 8, fill='#e0b070', outline=k[1], width=5); d.ellipse((120, 90, 138, 140), fill='#ffffff')
        text(p, (570, 168), t, 138, fg, bold=.09, edge='#ffffff' if i != 1 else '#8a1e16', ew=9); text(p, (570, 290), sub, 50, fg, bold=.05); im.paste(p, (0, H * i))
    save(im, 'bars.png')


# ── 딱지 접을 종이 ── 한 장에 여섯 가지. 달력, 우유갑, 시험지, 과자 상자, 숙제장 표지, 장판. 2002년 6월 1일은 토요일
def papers2():
    Q = 1024; im = new(Q * 3, Q * 2, '#ffffff'); r = random.Random(11)

    def pen(d, pts, c, w):   # 손으로 그은 펜 자국
        for a, b in zip(pts, pts[1:]):
            n = max(2, int(math.dist(a, b) / 2))
            for i in range(n): t = i / n; x, y = a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t; q = w * (.8 + .25 * math.sin(x * .05 + y * .03)); d.ellipse((x - q, y - q, x + q, y + q), fill=c)
    ring = lambda x, y, a, b, k=0: [(x + math.cos(i / 30 * 6.7 + k) * a * (1 + i * .003), y + math.sin(i / 30 * 6.7 + k) * b * (1 + i * .003)) for i in range(31)]
    # 달력
    a = new(Q, Q, '#fbf8ee'); d = ImageDraw.Draw(a); d.rectangle((0, 0, Q, 170), fill='#2d5fa6'); text(a, (150, 88), '6', 170, '#ffffff', bold=.09); text(a, (400, 62), '2002', 74, '#ffffff', bold=.05, gap=6); text(a, (390, 126), '샛별상회', 44, '#cfe0f6', bold=.04)
    for i, t in enumerate('일월화수목금토'): text(a, (84 + i * 143, 222), t, 52, '#d23a2e' if i == 0 else '#2d5fa6' if i == 6 else '#3a3a42', bold=.05)
    d = ImageDraw.Draw(a); d.line((20, 262, Q - 20, 262), fill='#2d5fa6', width=6)
    for n in range(1, 31):
        i = n + 5; x, y = 84 + (i % 7) * 143, 330 + (i // 7) * 124; c = '#d23a2e' if i % 7 == 0 or n == 6 or n == 13 else '#2d5fa6' if i % 7 == 6 else '#26262c'; text(a, (x, y), str(n), 86, c, bold=.05); text(a, (x + 34, y + 50), str((n + 19) % 30 + 1), 22, '#8a8a90', bold=.02)
    d = ImageDraw.Draw(a); [pen(d, ring(84 + ((n + 5) % 7) * 143, 332 + ((n + 5) // 7) * 124, 62, 56, n), '#d8402f', 4.5) for n in (4, 10, 14)]
    # 우유갑
    b = new(Q, Q, '#f8faf6'); d = ImageDraw.Draw(b); d.polygon([(0, 640)] + [(x, 640 + 46 * math.sin(x / 95)) for x in range(0, Q + 1, 16)] + [(Q, Q), (0, Q)], fill='#2f9d62'); d.polygon([(0, 700)] + [(x, 700 + 46 * math.sin(x / 95 + .5)) for x in range(0, Q + 1, 16)] + [(Q, Q), (0, Q)], fill='#1f7f4c')
    for x, y, q, w in ((120, 120, 90, 70), (860, 170, 120, 84), (210, 500, 70, 54), (800, 540, 80, 60), (520, 60, 60, 40)): d.polygon([(x + math.cos(t / 14 * math.tau) * q * (1 + .25 * math.sin(t * 2.3 + x)), y + math.sin(t / 14 * math.tau) * w * (1 + .2 * math.cos(t * 1.7 + y))) for t in range(14)], fill='#33333a')
    text(b, (512, 330), '우유', 330, '#2f6fc0', bold=.1, edge='#ffffff', ew=16); text(b, (512, 806), '샛별우유', 120, '#ffffff', bold=.08); text(b, (512, 928), '200ml', 84, '#ffe27a', bold=.05)
    # 시험지. 갱지에 45점
    c = new(Q, Q, '#d8ceb2'); d = ImageDraw.Draw(c); px = c.load()
    for _ in range(9000): x, y = r.randrange(Q), r.randrange(Q); v = r.choice((-26, -14, 12)); q = px[x, y]; d.line((x, y, x + r.randrange(-7, 8), y + r.randrange(-3, 4)), fill=tuple(max(0, min(255, q[k] + v)) for k in range(3)))
    text(c, (420, 70), '4학년 1학기 수학', 58, '#33312e', bold=.04); d = ImageDraw.Draw(c); d.line((30, 122, Q - 30, 122), fill='#4a4742', width=4)
    for i, t in enumerate(('32 × 15 = 470', '604 - 278 = 336', '84 ÷ 6 = 14', '3000g = 30kg', '125 × 8 = 1000', '큰 수에 ○표 하시오')):
        y = 200 + i * 142; text(c, (330, y), f'{i + 1}. ' + t, 56, '#3d3a36', bold=.02); d = ImageDraw.Draw(c); ok = i in (2, 4)
        if ok: pen(d, ring(110, y, 66, 54, i), '#d23226', 6)
        else: pen(d, [(60, y + 56), (170, y - 60)], '#d23226', 6)
    text(c, (820, 330), '45', 260, '#d23226', bold=.03, ang=6); d = ImageDraw.Draw(c); pen(d, [(690, 470), (950, 446)], '#d23226', 6); pen(d, [(700, 496), (946, 474)], '#d23226', 6)
    # 과자 상자
    e = new(Q, Q, '#d8362c'); d = ImageDraw.Draw(e); slash(d, (0, 0, Q, Q), '#e4513f', 64, 150); d.ellipse((190, 400, 834, 990), fill='#ffd94a')
    for i in range(15): x, y = 300 + r.random() * 420, 480 + r.random() * 400; d.ellipse((x - 62, y - 62, x + 62, y + 62), fill='#b8641e', outline='#7a3a10', width=7); d.ellipse((x - 34, y - 42, x - 4, y - 14), fill='#f0b070')
    text(e, (512, 210), '콩콩볼', 270, '#ffffff', bold=.1, edge='#5a1410', ew=20, ang=4)
    # 숙제장 표지
    f = new(Q, Q, '#46b0a4'); d = ImageDraw.Draw(f); d.rectangle((0, 610, Q, Q), fill='#f2cf62'); dots(d, (0, 0, Q, 600), '#5cc2b4', 84, 14, 14); d.ellipse((620, 380, 960, 720), fill='#ffe9a8'); d.rectangle((600, 610, Q, 760), fill='#f2cf62'); [d.line((610 + k * 40, 640 + (k % 3) * 22, 660 + k * 40, 640 + (k % 3) * 22), fill='#d8a83c', width=8) for k in range(9)]
    d.polygon([(150, 610), (300, 330), (450, 610)], fill='#2f7f5a'); d.polygon([(330, 610), (440, 420), (560, 610)], fill='#3a966c'); text(f, (430, 190), '여름방학', 200, '#ffffff', bold=.09, edge='#1f5f58', ew=14); text(f, (430, 830), '숙제장', 180, '#c8382a', bold=.08); text(f, (860, 940), '4학년', 74, '#3a3a40', bold=.05)
    # 장판. 노란 무늬 장판에 매직으로 왕, 청테이프
    g = new(Q, Q, '#d9a75c'); d = ImageDraw.Draw(g)
    for x in range(0, Q, 128):
        for y in range(0, Q, 128):
            k = (x // 128 + y // 128) % 2; d.rectangle((x + 4, y + 4, x + 123, y + 123), fill='#cf9a4c' if k else '#dfb06a')
            for q in range(5): (d.line((x + 8, y + 18 + q * 24, x + 120, y + 14 + q * 24 + (q % 2) * 6), fill='#b98238', width=3) if k else d.line((x + 18 + q * 24, y + 8, x + 14 + q * 24 + (q % 2) * 6, y + 120), fill='#c48f46', width=3))
    for i, p in enumerate((a, b, c, e, f, g)): im.paste(p, ((i % 3) * Q, (i // 3) * Q))
    save(im, 'papers2.png')



# 딱지 겉에 나오는 그림. 종이 두 장을 십자로 물려 접으니 위아래 세모(가)랑 양옆 세모(나)가 다른 데가 나옴. 윗두 줄 가, 아랫두 줄 나. 한 칸이 딱지 한 면
def flaps():
    Q = 1024; src = Image.open(os.path.join(IMG, 'papers2.png')).convert('RGB'); r = random.Random(23); cell = lambda k: src.crop(((k % 3) * Q, (k // 3) * Q, (k % 3 + 1) * Q, (k // 3 + 1) * Q)); A, B = [], []

    def fiber(p, n, k):
        d = ImageDraw.Draw(p); px = p.load()
        for _ in range(n): x, y = r.randrange(Q), r.randrange(Q); q = px[x, y]; v = r.choice((-k, k)); d.line((x, y, x + r.randrange(-9, 10), y + r.randrange(-4, 5)), fill=tuple(max(0, min(255, c + v)) for c in q))

    def blob(d, x, y, q, w, c): d.polygon([(x + math.cos(t / 14 * math.tau) * q * (1 + .25 * math.sin(t * 2.3 + x)), y + math.sin(t / 14 * math.tau) * w * (1 + .2 * math.cos(t * 1.7 + y))) for t in range(14)], fill=c)
    # 달력: 날짜 / 파란 머리
    a = cell(0).crop((20, 280, 764, 1024)).resize((Q, Q), Image.LANCZOS); A.append(a)
    b = new(Q, Q, '#2d5fa6'); d = ImageDraw.Draw(b); [d.line((x, 0, x, Q), fill='#386db8', width=10) for x in range(30, Q, 64)]; text(b, (170, 512), '6월', 230, '#ffffff', bold=.04, ang=90); text(b, (850, 512), '2002', 170, '#cfe0f6', bold=.07, ang=-90); B.append(b)
    # 우유갑: 흰 바탕 얼룩소 / 초록
    a = new(Q, Q, '#f8faf6'); d = ImageDraw.Draw(a); [blob(d, *q, '#33333a') for q in ((200, 90, 90, 60), (850, 120, 110, 80), (420, 420, 70, 46), (180, 930, 110, 70), (860, 900, 80, 70), (610, 610, 60, 44))]; text(a, (512, 200), '우유', 290, '#2f6fc0', bold=.1, edge='#ffffff', ew=16); text(a, (512, 850), '우유', 250, '#2f6fc0', bold=.1, edge='#ffffff', ew=16); A.append(a)
    b = new(Q, Q, '#1f7f4c'); d = ImageDraw.Draw(b); [d.polygon([(x0 + 40 * math.sin(y / 95), y) for y in range(0, Q + 1, 16)] + [(x1, Q), (x1, 0)], fill='#2f9d62') for x0, x1 in ((330, Q // 2), (690, Q // 2))]; text(b, (160, 512), '샛별우유', 150, '#ffffff', bold=.08, ang=90); text(b, (860, 512), '200ml', 170, '#ffe27a', bold=.06, ang=-90); B.append(b)
    # 시험지: 45점 / 뒷면에 한 낙서
    a = cell(2).copy(); t = new(Q, Q, '#d8ceb2'); fiber(t, 9000, 14); t.paste(a.crop((560, 180, Q, 560)).resize((720, 622), Image.LANCZOS).crop((40, 0, 720, 470)), (200, 0)); t.paste(a.crop((40, 420, 700, 1010)).resize((800, 715), Image.LANCZOS).crop((0, 100, 800, 520)), (130, 600)); A.append(t)
    b = new(Q, Q, '#a99d86'); fiber(b, 14000, 12); d = ImageDraw.Draw(b); g = '#4c4840'
    for q in range(3): d.ellipse((70 + q, 400 + q, 300 + q, 630 + q), outline=g, width=7)
    d.line((140, 480, 140, 510), fill=g, width=12); d.line((225, 480, 225, 510), fill=g, width=12); d.arc((125, 480, 245, 590), 20, 160, fill=g, width=8); [d.line((185 + k * 26, 402, 175 + k * 40, 350), fill=g, width=7) for k in range(-2, 3)]
    st = [(840 + math.cos(-math.pi / 2 + k * math.tau * 2 / 5) * 120, 512 + math.sin(-math.pi / 2 + k * math.tau * 2 / 5) * 120) for k in range(6)]; d.line(st, fill=g, width=8); text(b, (850, 700), '심심하다', 62, g, bold=.02, ang=-6); B.append(b)
    # 과자 상자: 빨강 / 노랑
    a = new(Q, Q, '#d8362c'); d = ImageDraw.Draw(a); slash(d, (0, 0, Q, Q), '#e4513f', 64, 150); text(a, (512, 190), '콩콩볼', 270, '#ffffff', bold=.1, edge='#5a1410', ew=20, ang=4); text(a, (512, 850), '고소한 맛', 170, '#ffd94a', bold=.1, edge='#5a1410', ew=16, ang=-3); A.append(a)
    b = new(Q, Q, '#ffd23c'); d = ImageDraw.Draw(b)
    for x, y in ((120, 380), (90, 560), (230, 480), (210, 640), (330, 560), (900, 400), (800, 500), (930, 560), (830, 650), (690, 480), (60, 740), (970, 260), (110, 230)): d.ellipse((x - 74, y - 74, x + 74, y + 74), fill='#b8641e', outline='#7a3a10', width=8); d.ellipse((x - 42, y - 50, x - 6, y - 16), fill='#f0b070')
    B.append(b)
    # 숙제장: 청록 산 / 노란 모래
    a = new(Q, Q, '#46b0a4'); d = ImageDraw.Draw(a); dots(d, (0, 0, Q, Q), '#5cc2b4', 84, 14, 14); d.polygon([(220, Q), (440, 640), (640, Q)], fill='#2f7f5a'); d.polygon([(480, Q), (660, 730), (840, Q)], fill='#3a966c'); text(a, (512, 170), '여름방학', 210, '#ffffff', bold=.09, edge='#1f5f58', ew=14); A.append(a)
    b = new(Q, Q, '#f2cf62'); d = ImageDraw.Draw(b); [d.line((60 + r.randrange(Q), y, 120 + r.randrange(Q), y), fill='#d8a83c', width=8) for y in range(20, Q, 46)]; d.rectangle((60, 170, 300, 860), fill='#f2cf62'); text(b, (170, 512), '숙제장', 200, '#c8382a', bold=.08, ang=90); d = ImageDraw.Draw(b); d.rectangle((760, 280, 950, 750), fill='#f2cf62'); text(b, (850, 512), '4학년', 150, '#3a3a40', bold=.05, ang=-90); B.append(b)
    # 장판: 무늬 / 뒷면 천
    A.append(cell(5)); b = new(Q, Q, '#8a6a42'); d = ImageDraw.Draw(b); [d.line((0, y, Q, y), fill='#7a5c38', width=5) for y in range(0, Q, 16)]; [d.line((x, 0, x, Q), fill='#987850', width=3) for x in range(0, Q, 16)]; fiber(b, 9000, 14); B.append(b)
    im = new(Q * 3, Q * 4, '#ffffff'); [im.paste(p, ((i % 3) * Q, (i // 3) * Q)) for i, p in enumerate(A + B)]; save(im, 'flaps.png'); return A, B


# 딱지 접는 종이. 첫 줄 낱장 다섯(달력, 우유갑, 시험지, 과자 상자, 숙제장), 속에 끼울 신문지, 얇은 뒷면, 두꺼운 뒷면. 둘째 줄 접었을 때 가, 셋째 줄 나
def fold():
    Q = 1024; src = Image.open(os.path.join(IMG, 'papers2.png')).convert('RGB'); P = 512; im = new(P * 8, P * 4, '#ffffff'); r = random.Random(5); fl = Image.open(os.path.join(IMG, 'flaps.png')).convert('RGB'); put = lambda p, c: im.paste(p.convert('RGB').resize((P, P), Image.LANCZOS), ((c % 8) * P, (c // 8) * P)); cell = lambda q, k: q.crop(((k % 3) * Q, (k // 3) * Q, (k % 3 + 1) * Q, (k // 3 + 1) * Q))
    for k in range(5): put(cell(src, k), k); put(cell(fl, k), 8 + k); put(cell(fl, 6 + k), 16 + k)
    def fiber(p, n, k):
        d = ImageDraw.Draw(p); px = p.load()
        for _ in range(n): x, y = r.randrange(Q), r.randrange(Q); q = px[x, y]; v = r.choice((-k, k)); d.line((x, y, x + r.randrange(-9, 10), y + r.randrange(-4, 5)), fill=tuple(max(0, min(255, c + v)) for c in q))
    n = new(Q, Q, '#cfc8b6'); fiber(n, 7000, 7); text(n, (512, 74), '동네 소식', 104, '#2b2a28', bold=.08); d = ImageDraw.Draw(n); d.line((30, 140, Q - 30, 140), fill='#2b2a28', width=5); text(n, (300, 214), '골목 화단에 꽃 피어', 60, '#2b2a28', bold=.06); text(n, (790, 560), '장마 온다', 58, '#2b2a28', bold=.06)
    syl = '가나다라마바사아자차기니디리미비시이지로소노도고보우수구무부서너더어는은을를에서의한그이저'; d = ImageDraw.Draw(n); d.rectangle((640, 170, 990, 510), fill='#8f897b'); d.polygon([(640, 510), (760, 330), (850, 420), (910, 360), (990, 470), (990, 510)], fill='#4d4a43'); d.ellipse((880, 200, 950, 270), fill='#d8d2c2')
    for cx, y0, w in ((40, 270, 180), (240, 270, 180), (440, 270, 180), (650, 610, 160), (830, 610, 160)):
        y = y0
        while y < Q - 40: text(n, (cx + w / 2, y), ''.join(r.choice(syl) if r.random() > .16 else ' ' for _ in range(int(w / 19))), 21, '#4a4842', bold=.01); y += 29
    b = new(Q, Q, '#f1ebdc'); fiber(b, 5000, 5); c = new(Q, Q, '#b9a98b'); fiber(c, 14000, 12)
    for i, p in ((5, n), (6, b), (7, c)): put(p, i)
    os.makedirs('../Assets/Art/ddakji', exist_ok=True); im.convert('RGB').save('../Assets/Art/ddakji/fold_C.jpg', quality=92)


chalk(); papers2(); flaps(); fold(); tags(); bags(); papers(); arcade(); bars()
print('ok', sorted(os.listdir(IMG)))
