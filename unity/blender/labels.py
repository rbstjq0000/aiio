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


def star(d, x, y, r, c, n=5, k=.45, a0=-math.pi / 2):
    d.polygon([(x + math.cos(a0 + i * math.pi / n) * (r if i % 2 == 0 else r * k), y + math.sin(a0 + i * math.pi / n) * (r if i % 2 == 0 else r * k)) for i in range(n * 2)], fill=c)


def rays(d, x, y, r, c, n=16):
    for i in range(n):
        a = i / n * math.tau
        d.polygon([(x, y), (x + math.cos(a) * r, y + math.sin(a) * r), (x + math.cos(a + math.pi / n) * r, y + math.sin(a + math.pi / n) * r)], fill=c)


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
        rays(d, W / 2, 400, 560, light, 18)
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
    a = new(512, 680, '#f6ecd0'); d = ImageDraw.Draw(a); d.rectangle((24, 24, 488, 440), fill='#2f6fb4'); rays(d, 256, 440, 400, '#3f82c8', 20); d.rectangle((0, 441, 512, 680), fill='#f6ecd0'); d.rectangle((0, 0, 23, 680), fill='#f6ecd0'); d.rectangle((489, 0, 512, 680), fill='#f6ecd0'); d.rectangle((0, 0, 512, 23), fill='#f6ecd0')
    d.ellipse((136, 96, 376, 336 + 60), fill='#fff6e0')
    for q, c in ((1.0, '#e8583a'), (.66, '#f2a52c'), (.34, '#ffe27a')): d.polygon([(256 + x * 88 * q, 366 - y * 236 * q) for x, y in ((0, 1), (.30, .72), (.42, .80), (.78, .42), (.86, .18), (.62, 0), (-.62, 0), (-.88, .20), (-.72, .50), (-.40, .60), (-.28, .82))], fill=c)
    text(a, (256, 520), '불조심', 118, '#c8382a', bold=.08); text(a, (256, 622), '꺼진 불도 다시 보자', 44, '#2a2a30', bold=.05); im.paste(a, (0, 0))
    b = new(512, 680, '#f8f0dc'); d = ImageDraw.Draw(b); d.rectangle((24, 24, 488, 440), fill='#d04a34'); d.ellipse((110, 90, 402, 382), fill='#fff6e0')
    d.polygon([(214, 196), (298, 196), (278, 352), (234, 352)], fill='#4a4a54'); d.ellipse((196, 118, 316, 238), fill='#8a8a94'); [d.line((200 + k * 16, 130, 200 + k * 16, 226), fill='#5a5a64', width=3) for k in range(1, 7)]; d.rectangle((196, 206, 316, 222), fill='#e0b040'); star(d, 150, 150, 26, '#f2a52c'); star(d, 366, 300, 30, '#f2a52c'); star(d, 352, 140, 18, '#3f82c8')
    text(b, (256, 520), '노래자랑', 108, '#2a2a30', bold=.08); text(b, (256, 622), '토요일 샛별 슈퍼 앞', 44, '#c8382a', bold=.05); im.paste(b, (512, 0))
    c = new(512, 340, '#f7efd8'); text(c, (256, 120), '외상 사절', 104, '#1f3f9a', bold=.03, ang=2); text(c, (256, 240), '주인 백', 44, '#c8382a', bold=.02, ang=-1); im.paste(c, (1024, 0))
    e = new(512, 340, '#fdf6e4'); text(e, (256, 110), '얼음 있음', 104, '#c8382a', bold=.04, ang=-2); text(e, (256, 236), '막걸리 두부 콩나물', 50, '#24262c', bold=.02, ang=1); im.paste(e, (1024, 340))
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
    m = new(1024, 256, '#f7c83a'); d = ImageDraw.Draw(m); rays(d, 512, 128, 700, '#ffdb6a', 24); text(m, (512, 128), '방구차 대작전', 128, '#c8281e', bold=.09, edge='#fffaf0', ew=10, ang=2); im.paste(m, (0, 768))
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


chalk(); tags(); bags(); papers(); arcade(); bars()
print('ok', sorted(os.listdir(IMG)))
