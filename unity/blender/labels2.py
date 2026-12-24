# 팽이, 학종이, 문방구, 교실에 붙는 그림: python -X utf8 labels2.py. 상표랑 캐릭터는 전부 지어낸 것. 햇살처럼 퍼지는 무늬 금지
import os; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels.py'), encoding='utf-8').read().split('\nchalk(); papers2()')[0])
ART = os.path.join(HERE, '..', 'Assets', 'Art'); TAU = math.tau


def sheet_(n, cols, rows, W, H, draw, bg='#ffffff'):
    im = new(cols * W, rows * H, bg)
    for k, f in enumerate(draw): c = new(W, H, bg); f(c, ImageDraw.Draw(c), W, H); im.paste(c, (k % cols * W, k // cols * H))
    save(im, n); return im


# ── 팽이 가운데 그림 ──
def chips():
    def base(im, d, a, b): d.ellipse((6, 6, 506, 506), fill=a); d.ellipse((34, 34, 478, 478), fill=b)
    def bolt(im, d, W, H): base(im, d, '#f6c21c', '#1c1c22'); d.polygon([(290, 70), (130, 285), (240, 285), (196, 446), (384, 214), (268, 214), (330, 70)], fill='#ffdc3a', outline='#fff6c8', width=6)
    def turt(im, d, W, H):
        base(im, d, '#f08a1c', '#f3efdc'); d.ellipse((222, 66, 290, 150), fill='#3aa24a'); [d.ellipse((x - 34, y - 34, x + 34, y + 34), fill='#3aa24a') for x, y in ((132, 180), (380, 180), (140, 356), (372, 356))]; d.ellipse((130, 128, 382, 404), fill='#1d6e38'); d.polygon([(256, 180), (322, 220), (322, 300), (256, 340), (190, 300), (190, 220)], fill='#7ec95a', outline='#0f4a24', width=9)
        for a in range(6): t = a / 6 * TAU + math.pi / 6; d.line((256 + math.cos(t) * 78, 260 + math.sin(t) * 78, 256 + math.cos(t) * 122, 262 + math.sin(t) * 134), fill='#0f4a24', width=9)
        d.ellipse((238, 88, 250, 104), fill='#111'); d.ellipse((264, 88, 276, 104), fill='#111')
    def swirl(im, d, W, H):
        base(im, d, '#ee4a2c', '#16337e')
        for s in range(3):
            pts = [(256 + math.cos(s * TAU / 3 + t * .16) * (14 + t * 7.4), 256 + math.sin(s * TAU / 3 + t * .16) * (14 + t * 7.4)) for t in range(27)]
            for i, p in enumerate(pts): r = 5 + 21 * math.sin(i / 26 * math.pi); d.ellipse((p[0] - r, p[1] - r, p[0] + r, p[1] + r), fill='#dff1ff')
        d.ellipse((228, 228, 284, 284), fill='#ffd23a')
    sheet_('chips.png', 3, 1, 512, 512, [bolt, turt, swirl])


# ── 학종이 앞면 열여섯 ── 꽃무늬 조각보, 체크, 물들인 마름모, 줄, 은박, 별, 과일, 지어낸 얼굴
def hak():
    r = random.Random(4); Q = 512
    def flower(d, x, y, s, c, m='#f7d34a', n=5):
        for i in range(n): a = i / n * TAU + x; d.ellipse((x + math.cos(a) * s - s * .72, y + math.sin(a) * s - s * .72, x + math.cos(a) * s + s * .72, y + math.sin(a) * s + s * .72), fill=c)
        d.ellipse((x - s * .55, y - s * .55, x + s * .55, y + s * .55), fill=m)
    def patch(im, d, W, H):
        C = ['#f7b8c6', '#a9d8e6', '#f6e7a2', '#8fcab0', '#f9d9cf', '#c9d6f0']
        for j in range(4):
            for i in range(4):
                x, y, c = i * 128, j * 128, C[(i * 2 + j * 3) % 6]; d.rectangle((x, y, x + 128, y + 128), fill=c)
                for _ in range(9 if (i + j) % 2 else 3): flower(d, x + r.randrange(14, 114), y + r.randrange(14, 114), 5 if (i + j) % 2 else 17, ('#ffffff', '#e2566e', '#5a86c8')[(i + j) % 3])
    def ging(a, b):
        def f(im, d, W, H):
            la = new(W, H, '#ffffff'); e = ImageDraw.Draw(la)
            for q in range(0, 512, 64): t = new(W, H, (0, 0, 0, 0)); k = ImageDraw.Draw(t); k.rectangle((q, 0, q + 31, H), fill=a + '88'); k.rectangle((0, q, W, q + 31), fill=b + '88'); la.alpha_composite(t)
            im.paste(la, (0, 0))
        return f
    def ikat(a, b, c):
        def f(im, d, W, H):
            px = im.load()
            for y in range(H):
                for x in range(W):
                    u = abs(x - 256) + abs(y - 256) + 10 * math.sin(x * .32) * math.sin(y * .29) + 5 * math.sin(x * 1.1 + y * .7); px[x, y] = tuple(int(q[i:i + 2], 16) for q in ((c if u < 74 else a if u < 190 else '#ffffff' if u < 226 else a if u < 330 else b),) for i in (1, 3, 5)) + (255,)
        return f
    def grad(a, b, c, foil=0):
        A, B, C_ = [tuple(int(q[i:i + 2], 16) for i in (1, 3, 5)) for q in (a, b, c)]
        def f(im, d, W, H):
            px = im.load()
            for y in range(H):
                for x in range(W): t = (x + y) / 1023; q = (A, B, t * 2) if t < .5 else (B, C_, t * 2 - 1); n = foil * (math.sin(x * .05 + 2 * math.sin(y * .03)) * 26 + r.randrange(-10, 11)); px[x, y] = tuple(max(0, min(255, int(q[0][i] + (q[1][i] - q[0][i]) * q[2] + n))) for i in range(3)) + (255,)
        return f
    def stars(im, d, W, H): d.rectangle((0, 0, W, H), fill='#1d2a66'); [star(d, r.randrange(W), r.randrange(H), r.choice((14, 22, 40)), r.choice(('#ffd94a', '#ffffff', '#ff9ac0'))) for _ in range(34)]
    def straw(im, d, W, H):
        d.rectangle((0, 0, W, H), fill='#dff0c8')
        for j in range(5):
            for i in range(5):
                x, y = i * 118 + (j % 2) * 59 - 10, j * 112 + 20; d.polygon([(x - 34, y - 20), (x + 34, y - 20), (x + 26, y + 16), (x, y + 42), (x - 26, y + 16)], fill='#e23b4e'); d.polygon([(x - 34, y - 22), (x, y - 40), (x + 34, y - 22), (x + 12, y - 12), (x - 12, y - 12)], fill='#3a9a48'); [d.ellipse((x + a - 3, y + b - 4, x + a + 3, y + b + 4), fill='#ffe9a0') for a, b in ((-14, -4), (12, -2), (0, 14), (-10, 14), (12, 14))]
    def pup(bg, body, dark):
        def f(im, d, W, H):
            d.rectangle((0, 0, W, H), fill=bg); dots(d, (0, 0, W, H), '#ffffff', 74, 9, 9); d.ellipse((96, 118, 416, 428), fill=body, outline='#33221f', width=9); [d.polygon(p, fill=dark, outline='#33221f') for p in ([(110, 210), (84, 76), (208, 140)], [(402, 210), (428, 76), (304, 140)])]
            for s in (-1, 1): d.ellipse((256 + s * 74 - 20, 236, 256 + s * 74 + 20, 290), fill='#33221f'); d.ellipse((256 + s * 74 - 10, 244, 256 + s * 74 + 4, 260), fill='#ffffff'); d.ellipse((256 + s * 112 - 26, 298, 256 + s * 112 + 26, 330), fill='#f79a9a')
            d.ellipse((238, 296, 274, 320), fill='#33221f'); d.arc((206, 296, 256, 350), 0, 180, fill='#33221f', width=8); d.arc((256, 296, 306, 350), 0, 180, fill='#33221f', width=8)
        return f
    def lines(cs):
        def f(im, d, W, H): [d.rectangle((0, y, W, y + 11), fill=cs[(y // 12) % len(cs)]) for y in range(0, H, 12)]
        return f
    def roses(im, d, W, H):
        d.rectangle((0, 0, W, H), fill='#f7e3e8')
        for j in range(4):
            for i in range(4): x, y = i * 140 + (j % 2) * 70 + 10, j * 134 + 50; [d.ellipse((x + a - 24, y + b - 14, x + a + 24, y + b + 14), fill='#6fae7c') for a, b in ((-40, 18), (40, 20))]; [d.ellipse((x - q, y - q, x + q, y + q), fill=c) for q, c in ((38, '#d6456a'), (28, '#e8708c'), (17, '#d6456a'), (8, '#f7b0c0'))]
    fs = [patch, ikat('#f050a8', '#f2c21e', '#f7dd3a'), ging('#e23b3b', '#e23b3b'), grad('#e9b93a', '#fff0b0', '#c98a1c', 1), stars, straw, pup('#8fd0f0', '#fff2d6', '#d99a5a'), lines(['#f7a8b8', '#fbe3a0', '#a8dcc0', '#a9c4f0', '#d8b8e8']),
          roses, ikat('#3aa8d8', '#e8f6d0', '#ffffff'), ging('#3a78c8', '#58b878'), grad('#c9ced4', '#ffffff', '#8f98a4', 1), grad('#f27aa8', '#f7d06a', '#7ad0c8'), pup('#f7c0d0', '#e4e4ea', '#9a9aa8'), lines(['#2a8a5a', '#f2ead0', '#d84a3a', '#f2ead0']), grad('#c83a4a', '#ff9a9a', '#8a1a2a', 1)]
    im = sheet_('hak.png', 4, 4, Q, Q, fs); os.makedirs(os.path.join(ART, 'hak'), exist_ok=True); im.convert('RGB').save(os.path.join(ART, 'hak', 'hak_C.jpg'), quality=92)


# ── 문방구 ──
def mun():
    im = new(3000, 420, '#f6f0e0'); d = ImageDraw.Draw(im); d.rectangle((0, 0, 1330, 420), fill='#f7c516'); d.rectangle((1330, 0, 3000, 420), fill='#f0709a'); text(im, (665, 205), '새싹문구', 250, '#1c1a18', bold=.075, gap=30); text(im, (2165, 170), '문구 완구 복사', 200, '#ffffff', bold=.07, edge='#c22c60', ew=7, gap=10); text(im, (2165, 344), '전화 555-0137', 76, '#ffffff', bold=.05); d.rectangle((0, 0, 2999, 419), outline='#e9e4d6', width=22); save(im, 'sign_mun.png')
    im = new(420, 1700, '#c8202c'); d = ImageDraw.Draw(im); [text(im, (210, 190 + i * 250), c, 230, '#ffffff', bold=.075) for i, c in enumerate('문구복사')]; d.rectangle((0, 1150, 420, 1700), fill='#f7c516'); text(im, (210, 1270), '코팅', 150, '#1c1a18', bold=.07); text(im, (210, 1440), '제본', 150, '#1c1a18', bold=.07); text(im, (210, 1600), '555-0137', 72, '#1c1a18'); d.rectangle((0, 0, 419, 1699), outline='#efe9da', width=20); save(im, 'sign_mun2.png')
    for n, a, c1, c2, sub in (('sign_bun', '엄마손 분식', '#e2452c', '#fff3d0', '떡볶이 튀김 순대 어묵'), ('sign_pia', '다솜피아노', '#2a6ab0', '#ffffff', '바이엘 체르니 동요반')):
        im = new(2400, 340, c1); d = ImageDraw.Draw(im); text(im, (850, 170), a, 200, c2, bold=.075, gap=16); text(im, (1920, 176), sub, 74, '#fbe28a', bold=.05); d.rectangle((0, 0, 2399, 339), outline='#efe9da', width=16); save(im, n + '.png')
    im = new(300, 1350, '#4a3524'); d = ImageDraw.Draw(im); [text(im, (150, 130 + i * 156), c, 150, '#f0dca0', bold=.06) for i, c in enumerate('새싹초등학교')]; d.rectangle((0, 0, 299, 1349), outline='#c9a860', width=12); text(im, (150, 1190), '정문', 80, '#f0dca0'); save(im, 'gate.png')
    im = new(512, 512, '#f4f0e4'); d = ImageDraw.Draw(im); d.ellipse((8, 8, 504, 504), fill='#ffffff', outline='#3a3a3a', width=16); [text(im, (256 + math.sin(i / 12 * TAU) * 190, 256 - math.cos(i / 12 * TAU) * 190), str(i or 12), 60, '#222') for i in range(12)]; [d.line((256, 256, 256 + math.sin(a) * L, 256 - math.cos(a) * L), fill='#111', width=w) for a, L, w in ((TAU * (2 + 40 / 60) / 12, 110, 18), (TAU * 40 / 60, 160, 12))]; save(im, 'clock.png')
    # 유리에 붙인 종이 8장(4x2)
    def note(bg, ink, big, small, bar=None):
        def f(im, d, W, H):
            d.rectangle((0, 0, W, H), fill=bg)
            if bar: d.rectangle((0, 0, W, 120), fill=bar); d.rectangle((0, H - 70, W, H), fill=bar)
            n = len(big); [text(im, (W / 2, H * (.5 + (i - (n - 1) / 2) * .22) - 20), t, min(150, W * .84 / max(1, len(t) * .98)), ink, bold=.07) for i, t in enumerate(big)]; [text(im, (W / 2, H - 150 + i * 56), t, 44, ink) for i, t in enumerate(small)]
        return f
    def ptop(im, d, W, H):
        d.rectangle((0, 0, W, H), fill='#16337e'); slash(d, (0, 0, W, H), '#1f47a8', 40, 90); text(im, (W / 2, 110), '팽이 새로 들어옴', 58, '#ffd93a', bold=.07); cx, cy = W / 2, H / 2 - 10
        d.polygon([(cx + math.cos(i / 120 * TAU) * (150 + 46 * ((i / 40) % 1)), cy + math.sin(i / 120 * TAU) * (150 + 46 * ((i / 40) % 1))) for i in range(120)], fill='#e23a28', outline='#ffffff', width=8); d.ellipse((cx - 84, cy - 84, cx + 84, cy + 84), fill='#f7c21c', outline='#1c1a18', width=8); d.polygon([(cx + 14, cy - 66), (cx - 44, cy + 10), (cx - 6, cy + 10), (cx - 20, cy + 64), (cx + 44, cy - 16), (cx + 8, cy - 16)], fill='#1c1a18'); text(im, (W / 2, H - 120), '회오리 톱날', 70, '#ffffff', bold=.07); text(im, (W / 2, H - 52), '세 가지 부품 갈아 끼우기', 34, '#cfe0ff')
    def pcar(im, d, W, H): d.rectangle((0, 0, W, H), fill='#f2e9d2'); slash(d, (0, 0, W, 170), '#e23a28', 60, 130); text(im, (W / 2, 88), '번개호', 110, '#ffffff', bold=.075, edge='#8a1a12', ew=7); d.rounded_rectangle((70, 330, W - 70, 430), 40, fill='#1f58c0'); d.polygon([(150, 330), (230, 250), (340, 250), (400, 330)], fill='#1f58c0'); [d.ellipse((x - 52, 390, x + 52, 494), fill='#1c1a18', outline='#cfcfcf', width=12) for x in (150, W - 150)]; text(im, (W / 2, 590), '조립 자동차', 56, '#1c1a18'); text(im, (W / 2, 660), '모터 따로 팜', 44, '#a03020')
    sheet_('notes.png', 4, 2, 512, 720, [note('#fff7c8', '#c0281e', ['실내화', '있음'], ['190~250']), note('#ffffff', '#1c3a8a', ['복사', '한 장', '50원'], []), ptop, note('#ffd0dc', '#8a1c4a', ['준비물', '다 있음'], ['수수깡 색종이', '찰흙 리코더']), note('#d8f0c8', '#1d6e38', ['전과', '문제집'], ['4학년 1학기'], '#3a9a48'), pcar, note('#ffffff', '#1c1a18', ['코팅', '됩니다'], []), note('#f7c516', '#1c1a18', ['뽑기', '백 원'], ['동전 바꿔 드림'])])
    # 매달린 장난감 봉지 머리표 16장(4x4)
    names = ['고무 딱지', '왕구슬', '학종이', '물총', '팽이 줄', '공기', '줄넘기', '반짝이 풀', '콩알탄', '비눗방울', '끈끈이 손', '요요', '딱풀', '색연필', '스티커', '탱탱볼']; C = ['#e23a28', '#1f58c0', '#f0709a', '#2a9a58', '#f7a51c', '#7a48b8', '#1a9ab0', '#d8286a']
    def tag(i):
        def f(im, d, W, H): c = C[i * 3 % 8]; d.rectangle((0, 0, W, H), fill=c); dots(d, (0, 0, W, H), C[(i * 3 + 2) % 8], 58, 9, 3); d.rounded_rectangle((26, 62, W - 26, H - 40), 30, fill='#fff6dc'); text(im, (W / 2, H / 2 + 12), names[i], min(92, W * .74 / len(names[i])), c, bold=.075); d.ellipse((W / 2 - 14, 14, W / 2 + 14, 42), fill='#2a2420')
        return f
    sheet_('toytags.png', 4, 4, 400, 256, [tag(i) for i in range(16)])
    # 뽑기 통 앞 종이 넷
    def cap(t, p, c):
        def f(im, d, W, H): d.rectangle((0, 0, W, H), fill='#fffaf0'); dots(d, (0, 0, W, H), c, 60, 13, 5); d.rounded_rectangle((24, 60, W - 24, 200), 24, fill=c); text(im, (W / 2, 130), t, 74, '#ffffff', bold=.075); [d.ellipse((x - 44, y - 44, x + 44, y + 44), fill=q, outline='#33221f', width=6) for x, y, q in ((100, 290, '#f7c516'), (256, 310, '#58b8e8'), (412, 290, '#f0709a'))]; text(im, (W / 2, 440), p, 88, '#c0281e', bold=.075)
        return f
    sheet_('caps.png', 4, 1, 512, 512, [cap('고무 딱지', '100원', '#2a9a58'), cap('열쇠고리', '200원', '#1f58c0'), cap('탱탱볼', '100원', '#e23a28'), cap('꼬마 인형', '200원', '#7a48b8')])


# ── 교실 ──
def gyo():
    # 칠판 글씨. 하얀 그림
    im = new(2800, 900, '#000000'); d = ImageDraw.Draw(im); text(im, (2660, 160), '6월', 74, '#ffffff', .03); text(im, (2660, 260), '7일', 74, '#ffffff', .03); text(im, (2660, 380), '금요일', 60, '#ffffff', .03); text(im, (2640, 700), '떠든 사람', 56, '#ffd0a0', .03); d.line((2520, 740, 2760, 744), fill='#ffffff', width=5); text(im, (2640, 800), '최덕배', 62, '#ffffff', .03); text(im, (500, 130), '알림장', 96, '#ffffa0', .03)
    for i, t in enumerate(('1. 수학익힘책 48쪽', '2. 준비물 색종이 풀', '3. 실내화 빨아 오기')): text(im, (620, 280 + i * 130), t, 76, '#ffffff', .025)
    text(im, (1650, 200), '3/4 + 2/4 = ', 110, '#ffffff', .03); d.arc((1250, 320, 1610, 680), 0, 360, fill='#a0e0ff', width=7); [d.line((1430, 500, 1430 + math.cos(a) * 180, 500 + math.sin(a) * 180), fill='#a0e0ff', width=7) for a in (0, math.pi / 2, math.pi, math.pi * 1.5)]; d.arc((1720, 320, 2080, 680), 0, 360, fill='#ffc0d0', width=7); [d.line((1900, 500, 1900 + math.cos(a) * 180, 500 + math.sin(a) * 180), fill='#ffc0d0', width=7) for a in (0, math.pi / 2, math.pi, math.pi * 1.5)]
    im = im.filter(ImageFilter.GaussianBlur(1.6)); r = random.Random(3); px = im.load()
    for y in range(900):
        for x in range(2800):
            q = px[x, y]
            if q[0] + q[1] + q[2]: k = r.random() * .5 + .5; px[x, y] = tuple(int(c * k) for c in q[:3]) + (255,)
    save(im, 'board.png')
    # 뒤 게시판 그림 열두 장(4x3): 애들이 크레파스로 그린 것
    r = random.Random(8)
    def wob(d, pts, c, w): [d.line((a[0] + r.randrange(-3, 4), a[1] + r.randrange(-3, 4), b[0] + r.randrange(-3, 4), b[1] + r.randrange(-3, 4)), fill=c, width=w) for a, b in zip(pts, pts[1:])]
    def scrib(d, box, c, gap=7):
        x0, y0, x1, y1 = box; y = y0
        while y < y1: wob(d, [(x0 + r.randrange(-8, 9), y), (x1 + r.randrange(-8, 9), y + r.randrange(-6, 7))], c, 6); y += gap
    def kid(d, x, y, s, c, h='#2a2020'): d.ellipse((x - s, y - s, x + s, y + s), fill='#f7cfa8', outline=h, width=5); d.pieslice((x - s, y - s, x + s, y + s), 180, 360, fill=h); d.polygon([(x - s * .8, y + s), (x + s * .8, y + s), (x + s * 1.1, y + s * 3), (x - s * 1.1, y + s * 3)], fill=c); [wob(d, [(x + q * s * .5, y + s * 3), (x + q * s * .5, y + s * 4)], h, 7) for q in (-1, 1)]; [wob(d, [(x + q * s * .8, y + s * 1.4), (x + q * s * 1.9, y + s * 2)], h, 7) for q in (-1, 1)]; [d.ellipse((x + q * s * .4 - 4, y + 4, x + q * s * .4 + 4, y + 13), fill='#111') for q in (-1, 1)]; d.arc((x - s * .4, y + 6, x + s * .4, y + s * .7), 0, 180, fill='#c02a2a', width=5)
    def pic(k):
        def f(im, d, W, H):
            d.rectangle((0, 0, W, H), fill='#fdfaf0'); sky, gr = ('#a8d8f4', '#8cc860') if k % 3 else ('#f7d8a0', '#c8a868'); scrib(d, (8, 8, W - 8, H * .55), sky); scrib(d, (8, H * .66, W - 8, H - 60), gr)
            if k % 4 == 0: [kid(d, 90 + i * 108, 190, 30, c) for i, c in enumerate(('#e23a28', '#1f58c0', '#f7a51c'))]
            elif k % 4 == 1: d.polygon([(110, 200), (200, 110), (290, 200)], fill='#c8402c'); d.rectangle((126, 200, 274, 300), fill='#f3e0a8', outline='#5a3a20', width=5); d.rectangle((180, 236, 222, 300), fill='#7a4a28'); kid(d, 330, 210, 20, '#7a48b8')
            elif k % 4 == 2: d.rectangle((60, 180, 340, 270), fill='#f0c21e', outline='#33221f', width=5); [d.rectangle((80 + i * 64, 196, 126 + i * 64, 230), fill='#cfeafc') for i in range(4)]; [d.ellipse((x - 24, 252, x + 24, 300), fill='#222') for x in (120, 280)]
            else: d.ellipse((120, 130, 280, 250), fill='#3a98d0', outline='#1c3a6a', width=5); d.polygon([(280, 190), (350, 140), (350, 240)], fill='#3a98d0'); d.ellipse((156, 170, 172, 186), fill='#111'); [d.ellipse((60, 100 + i * 34, 76, 116 + i * 34), outline='#5aa0d0', width=4) for i in range(3)]
            text(im, (W / 2, H - 32), ('우리 가족', '우리 집', '소풍 가는 날', '바다')[k % 4] + '  4-3', 30, '#33221f', .02)
        return f
    sheet_('kids.png', 4, 3, 400, 400, [pic(k) for k in range(12)])
    # 벽에 붙는 것 6장(3x2): 시간표, 급훈, 태극기 자리, 구구단 말고 세계 지도 대신 우리 반 약속, 달력, 비상 대피도
    def table(im, d, W, H):
        d.rectangle((0, 0, W, H), fill='#fffdf2'); d.rectangle((0, 0, W, 110), fill='#3a9a48'); text(im, (W / 2, 56), '시간표', 70, '#ffffff', .06); S = [['국어', '수학', '영어', '사회', '체육'], ['수학', '국어', '음악', '국어', '과학'], ['사회', '체육', '국어', '수학', '미술'], ['과학', '도덕', '수학', '음악', '미술'], ['체육', '사회', '', '과학', '특활'], ['', '재량', '', '실과', '']]
        for i, t in enumerate('월화수목금'): text(im, (110 + i * 98, 150), t, 40, '#c0281e')
        for j in range(6): text(im, (36, 214 + j * 62), str(j + 1), 34, '#444'); [text(im, (110 + i * 98, 214 + j * 62), S[j][i], 34, '#222', .03) for i in range(5) if S[j][i]]; d.line((10, 182 + j * 62, W - 10, 182 + j * 62), fill='#b8c8b0', width=3)
    def motto(im, d, W, H): d.rectangle((0, 0, W, H), fill='#f8f2e0'); d.rectangle((14, 14, W - 14, H - 14), outline='#7a4a28', width=16); text(im, (W / 2, 130), '급훈', 66, '#7a4a28', .06); text(im, (W / 2, 300), '사이좋게', 104, '#1c1a18', .06); text(im, (W / 2, 440), '씩씩하게', 104, '#1c1a18', .06)
    def flag(im, d, W, H):
        d.rectangle((0, 0, W, H), fill='#ffffff'); c = (W / 2, H / 2); R = H * .25; t = new(W, H, (0, 0, 0, 0)); e = ImageDraw.Draw(t); e.pieslice((c[0] - R, c[1] - R, c[0] + R, c[1] + R), 180, 360, fill='#cd2e3a'); e.pieslice((c[0] - R, c[1] - R, c[0] + R, c[1] + R), 0, 180, fill='#0047a0'); e.ellipse((c[0] - R, c[1] - R / 2, c[0], c[1] + R / 2), fill='#cd2e3a'); e.ellipse((c[0], c[1] - R / 2, c[0] + R, c[1] + R / 2), fill='#0047a0'); t = t.rotate(-math.degrees(math.atan2(2, 3)), resample=Image.BICUBIC, center=c); im.alpha_composite(t)
        for (sx, sy), bars_ in {(-1, -1): (1, 1, 1), (1, 1): (0, 0, 0), (1, -1): (0, 1, 0), (-1, 1): (1, 0, 1)}.items():
            g = new(W, H, (0, 0, 0, 0)); q = ImageDraw.Draw(g); L, B, G_ = R, R / 6, R / 12
            for k in range(3):
                y = c[1] - R * 1.5 - R * .33 + k * (B + G_) - B / 2 + B / 2
                if bars_[k]: q.rectangle((c[0] - L / 2, y, c[0] + L / 2, y + B), fill='#111111')
                else: q.rectangle((c[0] - L / 2, y, c[0] - G_ / 2, y + B), fill='#111111'); q.rectangle((c[0] + G_ / 2, y, c[0] + L / 2, y + B), fill='#111111')
            a = math.degrees(math.atan2(sx * 3, -sy * 2)); im.alpha_composite(g.rotate(-a, resample=Image.BICUBIC, center=c))
    def rule(im, d, W, H): d.rectangle((0, 0, W, H), fill='#fff2c0'); d.rectangle((0, 0, W, 110), fill='#f08a1c'); text(im, (W / 2, 56), '우리 반 약속', 64, '#ffffff', .06); [text(im, (W / 2, 190 + i * 84), t, 44, '#33221f', .03) for i, t in enumerate(('복도에서 뛰지 않기', '우유 남기지 않기', '별명 부르지 않기', '청소 같이 하기'))]
    def cal(im, d, W, H):
        d.rectangle((0, 0, W, H), fill='#ffffff'); d.rectangle((0, 0, W, 150), fill='#1f58c0'); text(im, (W / 2, 76), '6월  2002', 78, '#ffffff', .06)
        for i in range(30): x, y = (i + 6) % 7, (i + 6) // 7; text(im, (54 + x * 74, 210 + y * 62), str(i + 1), 40, '#c0281e' if x == 0 or i in (5, 12) else '#1f58c0' if x == 6 else '#222', .03)
    def milk(im, d, W, H): d.rectangle((0, 0, W, H), fill='#e8f4fb'); text(im, (W / 2, 90), '우유 당번', 74, '#1c3a8a', .06); [text(im, (W / 2, 200 + i * 90), t, 58, '#33221f', .03) for i, t in enumerate(('월 1분단', '화 2분단', '수 3분단', '목 4분단'))]
    sheet_('walls.png', 3, 2, 600, 600, [table, motto, flag, rule, cal, milk])


chips(); hak(); mun(); gyo(); print('ok')
