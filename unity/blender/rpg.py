# 공책 RPG 그림. 초등학생이 볼펜으로 그린 낙서. 두 장씩 그려서 번갈아 보이면 꼬물거림. 돌리기: python -X utf8 blender/rpg.py
from PIL import Image, ImageDraw, ImageFilter
import math, random, os
O = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Art', 'nori', 'rpg'); os.makedirs(O, exist_ok=True)
N = 768; BL = (44, 58, 140); RE = (196, 44, 44); BK = (48, 46, 52); GR = (60, 128, 70); YE = (236, 186, 60); PU = (120, 60, 150)
class Pad_:
    def __init__(s, seed): s.im = Image.new('RGBA', (N, N), (0, 0, 0, 0)); s.d = ImageDraw.Draw(s.im, 'RGBA'); s.r = random.Random(seed)
    def pen(s, pts, c=BK, w=11, close=False):
        # 볼펜 선. 손이 떨리고 굵기가 조금씩 다름
        if close: pts = pts + [pts[0]]
        out = []
        for a, b in zip(pts, pts[1:]):
            n = max(2, int(math.dist(a, b) / 9)); out += [(a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n) for i in range(n)]
        out.append(pts[-1]); x = y = 0; q = []
        for p in out: x = x * .86 + s.r.uniform(-1.5, 1.5); y = y * .86 + s.r.uniform(-1.5, 1.5); q.append((p[0] + x, p[1] + y))
        for a, b in zip(q, q[1:]):
            ww = w * s.r.uniform(.82, 1.12); s.d.line([a, b], fill=c + (255,), width=int(ww)); s.d.ellipse([b[0] - ww / 2, b[1] - ww / 2, b[0] + ww / 2, b[1] + ww / 2], fill=c + (255,))
    def oval(s, x, y, a, b, c=BK, w=11, t0=0, t1=6.6): s.pen([(x + a * math.cos(t0 + (t1 - t0) * i / 40), y + b * math.sin(t0 + (t1 - t0) * i / 40)) for i in range(41)], c, w)
    def fill(s, poly, c, a=70):
        # 색연필로 쓱쓱 칠한 것. 테두리를 조금 넘어감
        m = Image.new('L', (N, N)); ImageDraw.Draw(m).polygon(poly, fill=255); m = m.filter(ImageFilter.MaxFilter(9)); t = Image.new('RGBA', (N, N), (0, 0, 0, 0)); d = ImageDraw.Draw(t); 
        for i in range(-N, N, 13): j = s.r.uniform(-5, 5); d.line([(i + j, N), (i + N + s.r.uniform(-8, 8), 0)], fill=c + (s.r.randrange(a, a + 90),), width=9)
        e = Image.new('RGBA', (N, N), (0, 0, 0, 0)); e.paste(t, (0, 0), m); e.alpha_composite(s.im); s.im = e; s.d = ImageDraw.Draw(s.im, 'RGBA')
    def save(s, n): s.im.resize((384, 384), Image.LANCZOS).save(os.path.join(O, n + '.png'))
def ov(x, y, a, b, n=40): return [(x + a * math.cos(i * 6.283 / n), y + b * math.sin(i * 6.283 / n)) for i in range(n)]
def eyes(p, x, y, g, r, angry=True, c=BK):
    for k in (-1, 1):
        p.oval(x + k * g, y, r, r, c, 8); p.d.ellipse([x + k * g - r * .4 + 4, y - r * .3, x + k * g + r * .4 + 4, y + r * .5], fill=c + (255,))
        if angry: p.pen([(x + k * (g + r * 1.3), y - r * 1.9), (x + k * (g - r * .7), y - r * 1.05)], c, 13)
def hero(p):
    p.fill([(290, 380), (478, 380), (500, 580), (268, 580)], BL); p.fill([(300, 210), (384, 150), (470, 210), (476, 250), (294, 250)], RE)
    p.oval(384, 260, 96, 92, BK); p.pen([(286, 236), (300, 178), (384, 142), (468, 178), (482, 236)], RE, 12); p.pen([(284, 238), (520, 240)], RE, 13); [p.d.ellipse([384 + k * 34 - 9, 262, 384 + k * 34 + 9, 290], fill=BK + (255,)) for k in (-1, 1)]; p.pen([(352, 312), (384, 326), (420, 308)], BK, 8)
    p.pen([(330, 356), (300, 400), (272, 580), (496, 580), (470, 400), (440, 356)], BK); p.pen([(300, 410), (220, 470)], BK, 14); p.pen([(470, 410), (556, 390)], BK, 14); p.pen([(330, 584), (322, 680), (286, 686)], BK, 14); p.pen([(440, 584), (450, 680), (490, 686)], BK, 14)
    p.fill([(556, 400), (590, 396), (640, 150), (610, 120), (580, 150)], YE); p.pen([(560, 384), (578, 150), (608, 112), (634, 152), (594, 390)], BK, 9, True); p.pen([(520, 400), (636, 382)], BK, 14)
def ddong(p):
    b = ov(384, 480, 210, 150); p.fill(b, (150, 150, 158)); p.pen([(180, 560), (160, 480), (210, 400), (250, 330), (320, 350), (360, 260), (430, 230), (470, 320), (540, 340), (560, 420), (610, 480), (590, 570), (470, 610), (300, 612)], BK, 11, True); eyes(p, 384, 440, 66, 34); p.pen([(320, 530), (350, 552), (384, 532), (420, 552), (450, 528)], BK, 9)
    for x, y, a in ((200, 300, .5), (590, 300, 1.2), (150, 640, .1), (620, 660, 2.6)): p.pen([(x, y), (x + 40 * math.cos(a), y + 40 * math.sin(a))], (130, 130, 138), 16)
def bat(p):
    for k in (-1, 1): w = [(384 + k * 90, 380), (384 + k * 190, 240), (384 + k * 340, 260), (384 + k * 300, 360), (384 + k * 320, 460), (384 + k * 230, 430), (384 + k * 180, 510), (384 + k * 100, 470)]; p.fill(w, PU); p.pen(w, BK, 10, True); p.pen([(384 + k * 40, 290), (384 + k * 74, 196), (384 + k * 96, 320)], BK, 10)
    p.fill(ov(384, 400, 110, 120), PU, 100); p.oval(384, 400, 112, 120, BK); eyes(p, 384, 372, 44, 26); p.pen([(330, 450), (438, 450)], BK, 8); [p.pen([(384 + k * 34 - 10, 450), (384 + k * 34, 492), (384 + k * 34 + 12, 450)], BK, 8) for k in (-1, 1)]
def bone(p):
    p.oval(384, 230, 140, 126, BK); p.pen([(310, 330), (312, 396), (456, 396), (458, 330)], BK, 10); [p.pen([(312 + i * 36, 350), (312 + i * 36, 394)], BK, 7) for i in range(1, 4)]; [p.fill(ov(384 + k * 56, 236, 34, 40), BK, 160) for k in (-1, 1)]; [p.oval(384 + k * 56, 236, 34, 40, BK, 9) for k in (-1, 1)]; p.pen([(384, 280), (370, 306), (398, 306)], BK, 8, True)
    p.pen([(384, 400), (384, 600)], BK, 15); [p.pen([(300 - i * 2, 440 + i * 46), (384, 428 + i * 46), (468 + i * 2, 440 + i * 46)], BK, 11) for i in range(3)]; p.pen([(300, 440), (210, 500), (180, 420)], BK, 13); p.pen([(468, 440), (560, 500), (600, 400)], BK, 13); p.pen([(384, 600), (320, 710)], BK, 14); p.pen([(384, 600), (450, 710)], BK, 14); p.pen([(560, 440), (650, 200), (690, 210)], RE, 14)
def tray(p):
    b = [(150, 200), (618, 200), (640, 560), (128, 560)]; p.fill(b, (150, 160, 170)); p.pen(b, BK, 13, True); p.oval(250, 300, 70, 56, BK, 9); p.oval(384, 296, 50, 50, BK, 9); p.oval(520, 300, 72, 56, BK, 9); p.fill(ov(250, 300, 60, 46), RE, 120); p.fill(ov(520, 300, 62, 46), GR, 120); eyes(p, 384, 420, 110, 40); p.pen([(230, 510), (290, 486), (340, 514), (400, 486), (460, 514), (530, 488)], BK, 12)
    p.pen([(140, 380), (50, 330), (30, 250)], BK, 16); p.pen([(630, 380), (716, 330), (738, 250)], BK, 16); p.pen([(260, 562), (250, 690), (200, 694)], BK, 17); p.pen([(500, 562), (512, 690), (566, 694)], BK, 17)
def king(p):
    cape = [(230, 330), (110, 700), (660, 700), (540, 330)]; p.fill(cape, PU, 110); p.pen(cape, BK, 13, True); body = [(270, 340), (240, 640), (528, 640), (500, 340)]; p.fill(body, BK, 90); p.pen(body, BK, 12, True); p.fill(ov(384, 260, 146, 130), RE, 110); p.oval(384, 260, 146, 130, BK, 13)
    for k in (-1, 1): h = [(384 + k * 96, 160), (384 + k * 190, 110), (384 + k * 210, 10), (384 + k * 280, 110), (384 + k * 210, 210), (384 + k * 136, 220)]; p.fill(h, YE, 110); p.pen(h, BK, 12, True); p.pen([(384 + k * 256, 400), (384 + k * 340, 470), (384 + k * 330, 560)], BK, 18); [p.pen([(384 + k * 330, 556), (384 + k * 330 + j * 24, 610)], BK, 11) for j in (-1, 0, 1)]
    eyes(p, 384, 250, 62, 36); p.pen([(290, 322), (330, 350), (384, 336), (440, 352), (480, 320)], BK, 12); [p.pen([(384 + k * 60 - 14, 342), (384 + k * 60, 392), (384 + k * 60 + 14, 342)], BK, 9) for k in (-1, 1)]; p.pen([(330, 60), (340, 130), (384, 70), (428, 130), (440, 56), (430, 150), (338, 150)], YE, 12, True); p.pen([(330, 470), (384, 430), (440, 470), (384, 560)], RE, 13, True)
def rock(p): b = [(130, 560), (170, 330), (300, 190), (470, 200), (610, 340), (650, 560), (400, 620)]; p.fill(b, (120, 104, 90), 100); p.pen(b, BK, 12, True); p.pen([(300, 190), (340, 330), (290, 440)], BK, 8); p.pen([(340, 330), (480, 400), (610, 340)], BK, 8)
def heart(p): b = [(384 + 17 * 16 * math.sin(t) ** 3, 360 - 17 * (13 * math.cos(t) - 5 * math.cos(2 * t) - 2 * math.cos(3 * t) - math.cos(4 * t))) for t in [i * 6.283 / 40 for i in range(40)]]; p.fill(b, RE, 150); p.pen(b, RE, 18, True)
def sword(p): b = [(200, 610), (520, 200), (610, 130), (570, 240), (250, 650)]; p.fill(b, YE, 120); p.pen(b, BK, 13, True); p.pen([(170, 520), (340, 680)], BK, 22); p.pen([(220, 630), (130, 710)], BK, 24)
def shield(p): b = [(384, 110), (600, 180), (580, 440), (384, 660), (188, 440), (168, 180)]; p.fill(b, BL, 110); p.pen(b, BK, 15, True); p.pen([(384, 200), (384, 540)], BK, 13); p.pen([(260, 330), (508, 330)], BK, 13)
def pencil(p): b = [(120, 650), (170, 500), (560, 110), (660, 210), (270, 600)]; p.fill(b, YE, 130); p.pen(b, BK, 13, True); p.pen([(170, 500), (270, 600)], BK, 11); p.d.polygon([(120, 650), (140, 590), (182, 630)], fill=BK + (255,))
def door(p): p.fill([(220, 660), (220, 260), (384, 130), (548, 260), (548, 660)], (150, 100, 60), 110); p.pen([(220, 660), (220, 260), (290, 160), (384, 130), (478, 160), (548, 260), (548, 660)], BK, 14, True); p.oval(490, 430, 18, 18, BK, 10)
for f in (hero, ddong, bat, bone, tray, king, rock, heart, sword, shield, pencil, door):
    for k in range(2): p = Pad_(k * 77 + len(f.__name__)); f(p); p.save(f.__name__ + str(k))
# 종합장 종이. 흰 갱지에 비친 뒷장 낙서
R = random.Random(9); g = Image.effect_noise((1024, 728), 9).convert('L'); im = Image.merge('RGB', [g.point(lambda v, b=b: max(0, min(255, int(b + (v - 128) * .5)))) for b in (244, 240, 226)]); t = Image.new('RGBA', (1024, 728), (0, 0, 0, 0)); d = ImageDraw.Draw(t)
for _ in range(9): x, y = R.randrange(80, 940), R.randrange(80, 640); q = [(x + R.uniform(-60, 60), y + R.uniform(-60, 60)) for _ in range(9)]; d.line(q, fill=(90, 90, 120, 16), width=3)
im.paste(t, (0, 0), t); im.save(os.path.join(O, 'page.jpg'), quality=95)
W = [Image.open(os.path.join(O, f + '0.png')) for f in ('hero', 'ddong', 'bat', 'bone', 'tray', 'king', 'rock', 'heart', 'sword', 'shield', 'pencil', 'door')]; s = Image.new('RGB', (1560, 780), (244, 240, 226)); [s.paste(w.resize((260, 260)), (i % 6 * 260, i // 6 * 390), w.resize((260, 260))) for i, w in enumerate(W)]; s.save(os.path.join(os.environ.get('TEMP', '.'), 'rpg_pv.jpg'))
