# 얼음땡 놀이터 바닥에 깔 그림(noe.png). 빨강 = 막대기로 그은 줄, 초록 = 파이고 축축한 데, 파랑 = 풀 난 데
# 자리는 유니티 좌표(x, z). 돌리기: python -X utf8 labels23.py
import math, random, os
from PIL import Image, ImageDraw, ImageFilter
R = random.Random(4); K = 100; XA, XB, ZA, ZB = -9.12, 14.12, -7.62, 9.62; W, H = int((XB - XA + 3.16) * K), int((ZB - ZA + 3.16) * K)      # 놀이터 네 끝. noe.py의 X0~Y1이랑 같아야 함
L, G, B = [Image.new('L', (W, H), 0) for _ in range(3)]; l, g, b = [ImageDraw.Draw(i) for i in (L, G, B)]
def P(x, z): return ((XB + 1.58 - x) * K, (z - ZA + 1.58) * K)      # 블렌더 x = -x, y = -z
def line(pts, w=5, gap=.04):
    """손으로 긋다 보니 비뚤고 굵기가 다름"""
    q = []
    for a, c in zip(pts, pts[1:]):
        n = max(2, int(math.dist(a, c) / .05))
        for i in range(n): t = i / n; q.append((a[0] + (c[0] - a[0]) * t, a[1] + (c[1] - a[1]) * t))
    q.append(pts[-1]); px = pz = 0; o = []
    for x, z in q: px = px * .9 + R.gauss(0, .006); pz = pz * .9 + R.gauss(0, .006); o.append((x + px, z + pz))
    for a, c in zip(o, o[1:]):
        if R.random() > gap: l.line([P(*a), P(*c)], fill=R.randint(150, 255), width=w + R.randint(-2, 2))
def circle(x, z, r, a0=0, a1=360): line([(x + math.cos(math.radians(a)) * r, z + math.sin(math.radians(a)) * r) for a in range(a0, a1 + 1, 12)])
# 오징어. 길이 5미터쯤, 누워 있음. 머리 동그라미가 왼쪽
ox, oz = -3.3, -3.9; circle(ox - 2.0, oz, .52, 20, 380); line([(ox - 1.9, oz + .5), (ox + .7, oz + 1.15)]); line([(ox - 1.9, oz - .5), (ox + .7, oz - 1.15)]); line([(ox - 1.0, oz - .72), (ox - 1.0, oz + .72)])
line([(ox + .7, oz + 1.0), (ox + .7, oz + .35)]); line([(ox + .7, oz - .35), (ox + .7, oz - 1.0)]); line([(ox + .7, oz + .95), (ox + 2.4, oz + .95), (ox + 2.4, oz - .95), (ox + .7, oz - .95)]); circle(ox + 2.5, oz, .5, -80, 80)
# 사방치기
sx, sz = 2.0, -6.3; c = .55
for i, two in enumerate((0, 0, 1, 0, 1)):
    x = sx + i * c * 1.05
    for s in ((-1, 1) if two else (0,)): z = sz + s * c / 2; line([(x, z - c / 2), (x + c, z - c / 2), (x + c, z + c / 2), (x, z + c / 2), (x, z - c / 2)], 4)
circle(sx + 5 * c * 1.05, sz, .55, -90, 90)
def pit(x, z, rx, rz, v): g.ellipse([*P(x + rx, z - rz), *P(x - rx, z + rz)], fill=v)
for x in (4.5, 6.3): pit(x, 5.3, .46, .75, 235)                      # 그네 밑
pit(-1.6, -.75, .75, .62, 215); pit(-1.6, 4.0, .5, .35, 130)         # 미끄럼틀 내려오는 데, 오르는 데
pit(6, -3.2, 1.75, 1.75, 150); pit(6, -3.2, 1.2, 1.2, 70)            # 뺑뺑이 둘레
for z in (-4.9, -3.5, -2.1): pit(-7.0, z, .75, .5, 185)              # 철봉 밑
for x in (-6.1, -4.9):
    for z in (.5, 3.5): pit(x, z, .3, .34, 160)
for z in (.1, 1.3): pit(6.125, z, .46, .85, 130)                   # 구름사다리 밑. 발 끌린 자리
for x in (-.525, .175, .875, 1.575): pit(x, 4.725, .36, .36, 175)    # 봉 밑
pit(10.4, 1.6, 2.15, 2.15, 95)                                       # 정글짐 둘레. 뛰어내린 데가 더 파임
for x, z in ((8.5, .9), (12.3, 2.1), (10.1, -.3), (11.0, 3.5)): pit(x, z, .5, .5, 190)
pit(-8.0, -.2, .9, .6, 120); pit(1.2, -2.7, 1.3, .5, 60); pit(8.2, 3.8, .5, .8, 110)
G2 = G.filter(ImageFilter.GaussianBlur(13))
# 자전거 바큇자국 한 줄
t = [(-9.5 + i * .25, -1.5 + 1.1 * math.sin(i * .11) - i * .012) for i in range(70)]; d = ImageDraw.Draw(L)
for a, c in zip(t, t[1:]): d.line([P(*a), P(*c)], fill=70, width=5)
# 풀. 가장자리랑 기둥 밑
def tuft(x, z, n, s):
    for _ in range(n): a, k = R.random() * 6.3, abs(R.gauss(0, s)); q = P(x + math.cos(a) * k, z + math.sin(a) * k); r = R.uniform(2, 6); b.ellipse([q[0] - r, q[1] - r, q[0] + r, q[1] + r], fill=R.randint(120, 255))
for i in range(340):
    e = R.random(); k_ = .17 + abs(R.gauss(0, .16)); x, z = (R.uniform(XA, XB), R.choice((ZA + k_, ZB - k_))) if e < .55 else (R.choice((XA + k_, XB - k_)), R.uniform(ZA, ZB)); tuft(x, z, R.randint(6, 26), R.uniform(.05, .22))
for x, z in ((-7.6, 6.1), (13.2, -6.6)): tuft(x, z, 420, .5)
Image.merge('RGB', (L.filter(ImageFilter.GaussianBlur(1.1)), G2, B.filter(ImageFilter.GaussianBlur(2)))).save(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'img', 'noe.png'))
