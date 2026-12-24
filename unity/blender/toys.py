# 줄 당겨 쏘는 팽이(윗날, 쇠 원판, 밑동 셋씩), 쏘는 틀이랑 톱니 줄, 팽이판, 고무 딱지
# 미리 보기: PV=폴더 ./run.sh toys.py paeng pan gomu   뽑기: ./run.sh toys.py paeng pan gomu
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from mats import *


def ss_(x, a, b): t = max(0, min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t)


def tiny(name, c, rough=.28, dirt=.35):
    """손에 쥐는 작은 플라스틱. 긁힌 데, 모서리 닳은 데, 틈에 낀 때를 물건 크기에 맞춤"""
    g = Graph(name); mid = g.noise(60, 3); sw = g.noise(1, 3, .6, v=g.sc((260, 1700, 900), v=g.warp(.004, 160)))
    col = g.mix(c, g.mix(c, '#ffffff', .16), g.step(mid, .45, .75) * .4); scr = g.step(sw, .70, .74); col = g.mix(col, g.mix(c, '#ffffff', .5), scr * .45); col = g.mix(col, '#2c2119', g.step(g.dirt(.0045), .35, .95) * dirt)
    col = g.mix(col, g.mix(c, '#ffffff', .5), g.edge(.0005, 420, .48, .72) * .42); return g.done(col, rough + mid * .10 + scr * .2, 0, mid * .05 - scr * .1, .0002, .0004)


def shiny(name, c, rough=.22):
    g = Graph(name); n = g.noise(90, 4); sw = g.noise(1, 3, .6, v=g.sc((300, 2200, 300), v=g.warp(.004, 160))); scr = g.step(sw, .66, .72)
    col = g.mix(c, g.mix(c, '#ffffff', .3), scr * .5); col = g.mix(col, '#2a2622', g.step(g.dirt(.004), .35, .95) * .5); col = g.mix(col, '#f2f4f6', g.edge(.0005, 420, .48, .72) * .6); return g.done(col, rough + n * .16 + scr * .14, 1, n * .05 - scr * .15, .0002, .0004)


def around(rf, prof, mat, n=360, z0=0):
    """가장자리 모양이 rf(각도)인 판. prof는 (안으로 들어간 만큼, 높이). 안으로 들어간 만큼이 음수면 절대 반지름"""
    vs, fs = [], []
    for d, z in prof:
        for i in range(n):
            a = i / n * TAU; r = -d if d < 0 else rf(a) - d; vs.append((math.cos(a) * r, math.sin(a) * r, z0 + z))
    m = len(prof)
    for j in range(m):
        k = (j + 1) % m
        for i in range(n): a, b = j * n + i, j * n + (i + 1) % n; fs.append((a, b, k * n + (i + 1) % n, k * n + i))
    o = obj('around', vs, fs, mat); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free(); return o


def plate(rf, rin, z, h, mat, b=.0010, n=360):
    return around(rf, [(-rin, z), (b, z), (b * .3, z + b * .3), (0, z + b), (0, z + h - b), (b * .3, z + h - b * .3), (b, z + h), (-rin, z + h)], mat, n)


# ── 윗날 ── 톱날 셋, 둥근 방패, 쌍날개
def saw(a): q = (a / TAU * 3) % 1; return .0225 + .0115 * (q ** 1.5) - .0115 * ss_(q, .955, 1) - .0030 * (ss_(q, .50, .515) - ss_(q, .52, .66))
def shield(a): q = (a / TAU * 8) % 1; return .0268 + .0036 * math.sin(q * math.pi) ** .55
def wing(a): q = (a / TAU * 2) % 1; return .0225 + .0112 * math.sin(min(1, q / .74) * math.pi) ** .6 * (1 if q < .74 else 0) + .0018 * ss_(q, .76, .82) * (1 - ss_(q, .92, .98))


def chip(k):
    g = Graph('chip%d' % k); c, _ = g.image('chips.png', g.uv('lab')); m = g.done(g.mix(c, '#ffffff', g.step(g.noise(1, 3, .6, v=g.sc((300, 2000, 300))), .71, .75) * .4), .16, 0, 0, .0001, .0004); r = .0112
    o = sheet(lambda u, v: Vector((math.cos(u * TAU) * r * v, math.sin(u * TAU) * r * v, .0432 + .0009 * (1 - v * v))), 48, 5, m, 0, uv=lambda u, v: ((k + .5 + math.cos(u * TAU) * .485 * v) / 3, .5 + math.sin(u * TAU) * .485 * v)); return o


def paeng():
    P = lambda n, c, r=.28, d=.35: tiny(n, c, r, d)
    # 색: 몸통, 덧날, 띠
    C = [('#c9241f', '#f3b51c', '#f6efe0'), ('#1e8a45', '#e9e6d8', '#f08a1c'), ('#1f49b0', '#cfd6dc', '#ee4a2c')]
    for k, rf in enumerate((saw, shield, wing)):
        a, b, c = [P('rg%d%s' % (k, t), q) for t, q in zip('abc', C[k])]
        with rec() as r:
            plate(rf, .0150, .0285, .0062, a, .0012)
            plate(lambda t, rf=rf: .0165 + (rf(t + .12) - .0235) * .72 + .0030, .0125, .0340, .0040, b, .0009)
            plate(lambda t: .0158, .0110, .0370, .0062, a, .0009, 96); plate(lambda t: .0128, .0112, .0425, .0014, c, .0004, 96)
            around(lambda t: .0118, [(-.0001, .0420), (0, .0420), (0, .0428), (-.0001, .0428)], c, 64); chip(k)
            n = (3, 8, 2)[k]
            for i in range(n):   # 날 위에 붙인 띠랑 돋은 줄
                t0 = (i + (.74, .5, .36)[k]) / n * TAU; w = (.36, .17, .50)[k]
                pts = [Vector((math.cos(t0 + q * w) * (rf(t0 + q * w) - .0034), math.sin(t0 + q * w) * (rf(t0 + q * w) - .0034), .0350)) for q in [j / 10 - .5 for j in range(11)]]
                tube(pts, lambda t: .0013 * math.sin(max(.06, min(.94, t)) * math.pi) ** .5, c, 8, 3, True, .45)
            for i in range(4):   # 가운데 파인 홈 사이 기둥
                t0 = (i + .5) / 4 * TAU; box((.0042, .0030, .0026), (math.cos(t0) * .0145, math.sin(t0) * .0145, .0432), a, (0, 0, t0), .0005)
        part('rg%d' % k, r.o, (0, 0, 0), (k * .09 - .09, .10, 0))
    # ── 쇠 원판 ── 열각 넓은 것, 두꺼운 것, 여섯모 가벼운 것
    st = [shiny('ds0', '#b9bfc4', .16), shiny('ds1', '#6f757c', .24), shiny('ds2', '#cfc9b4', .14)]
    poly = lambda n, R: (lambda a: R * math.cos(math.pi / n) / math.cos((a % (TAU / n)) - math.pi / n))
    for k, (rf, h, z) in enumerate(((poly(10, .0272), .0050, .0228), (lambda a: .0240, .0080, .0208), (poly(6, .0252), .0040, .0236))):
        with rec() as r:
            plate(rf, .0128, z, h, st[k], .0008); plate(lambda a: .0172, .0128, z + h - .0004, .0010, st[k], .0003, 120)
            for i in range((10, 6, 6)[k]): t = (i + .5) / (10, 6, 6)[k] * TAU; q = .0215 if k != 1 else .0205; box((.0036, .0014, .0007), (math.cos(t) * q, math.sin(t) * q, z + h + .0001), st[k], (0, 0, t), .0002); box((.0030, .0012, .0007), (math.cos(t) * q, math.sin(t) * q, z - .0001), st[k], (0, 0, t), .0002)
        part('dk%d' % k, r.o, (0, 0, 0), (k * .09 - .09, 0, 0))
    # ── 밑동 ── 납작촉, 뾰족촉, 둥근촉
    B = [('#c9241f', '#2a2a2e'), ('#cfd2d2', '#8a8e92'), ('#1e8a45', '#f3b51c')]
    for k in range(3):
        a = P('bs%d' % k, B[k][0]); t_ = P('tp%d' % k, B[k][1], .45); dk = P('bd%d' % k, '#3a3a3e', .4)
        with rec() as r:
            lathe([(0, .0215), (.0118, .0215), (.0124, .0209), (.0124, .0180), (.0200, .0176), (.0208, .0168), (.0204, .0150), (.0170, .0142), (.0166, .0126), (.0136, .0120), (.0132, .0104), (.0104, .0098), (.0100, .0082), (.0076, .0076), (.0072, .0052), (.0060, .0046), (0, .0046)], (0, 0, 0), a, 72)
            cyl(.0112, .0240, (0, 0, .0310), dk, n=48, bev=.001)
            if k == 0: cyl(.0062, .0052, (0, 0, .0026), t_, n=40, bev=.0006)
            elif k == 1: lathe([(0, .0052), (.0056, .0052), (.0052, .0036), (.0022, .0012), (.0008, .0002), (0, 0)], (0, 0, 0), t_, 40)
            else: lathe([(0, .0060), (.0074, .0060), (.0080, .0048), (.0070, .0026), (.0044, .0009), (.0018, .0001), (0, 0)], (0, 0, 0), t_, 40)
            for i in range(3 if k != 1 else 6):
                n = 3 if k != 1 else 6; t = i / n * TAU; box((.0074, .0032 if k != 1 else .0016, .0070), (math.cos(t) * .0134, math.sin(t) * .0134, .0118), a, (0, -.62, t), .0007)
            for i in range(4): t = (i + .5) / 4 * TAU; cyl(.0016, .0010, (math.cos(t) * .0162, math.sin(t) * .0162, .0178), dk, n=12, bev=.0002)
        part('bs%d' % k, r.o, (0, 0, 0), (k * .09 - .09, -.10, 0))
    # ── 쏘는 틀 ── 아래 갈고리에 팽이를 끼우고, 옆 틈으로 톱니 줄을 넣어 확 당김. 가운데가 팽이 축
    for j, (c0, c1) in enumerate((('#2458b8', '#e8e4d8'), ('#d23a22', '#f0c22c'))):
        a = P('ln%d' % j, c0, .34, .5); b = P('lm%d' % j, c1, .34, .5); dk = P('ld%d' % j, '#2c2c30', .5)
        with rec() as r:
            cyl(.0230, .0150, (0, 0, .0130), a, n=56, bev=.0025); cyl(.0180, .0040, (0, 0, .0218), b, n=48, bev=.0010); cyl(.0060, .0030, (0, 0, .0245), a, n=24, bev=.0008); box((.0300, .0200, .0130), (.0300, 0, .0130), a, bev=.0040, seg=3)
            box((.0560, .0240, .0170), (.0640, 0, .0120), a, (0, .10, 0), .0070, 4)   # 손잡이
            for i in range(6): tube([Vector((.0480 + i * .0070, math.copysign(abs(math.cos(t)) ** .55, math.cos(t)) * .0121, .0133 - i * .0007 + math.copysign(abs(math.sin(t)) ** .55, math.sin(t)) * .0086)) for t in [q / 40 * TAU for q in range(41)]], .0011, b, 8, 0, False)
            for s in (-1, 1): box((.0500, .0030, .0090), (0, s * .0150, .0130), dk, bev=.0006)   # 줄 들어가는 틈
            cyl(.0100, .0060, (0, 0, .0030), dk, n=32, bev=.0008)
            for i in range(2): t = i * math.pi; box((.0030, .0050, .0110), (math.cos(t) * .0088, math.sin(t) * .0088, -.0030), b, (0, 0, t), .0006); box((.0030, .0074, .0018), (math.cos(t) * .0104, math.sin(t) * .0104, -.0080), b, (0, 0, t), .0005)
            for i in range(3): cyl(.0018, .0008, (.045 + i * .017, 0, .0212 - i * .0018), dk, n=12, bev=.0002)
        part('lun%d' % j, r.o, (0, 0, 0), (-.04 + j * .13, .20, .02))
    c = P('cord', '#f0ede2', .42); cr = P('cordr', '#d23a22', .34)
    with rec() as r:   # 톱니 줄. +y가 당기는 고리
        box((.0016, .2100, .0064), (0, -.105, 0), c, bev=.0004)
        for i in range(58): box((.0030, .0017, .0048), (.0018, -.200 + i * .0034, 0), c, bev=.0004, seg=1)
        tube([Vector((0, .016 + math.sin(i / 24 * TAU) * .0125, math.cos(i / 24 * TAU) * .0125)) for i in range(25)], .0032, cr, 12, 0, False); box((.0052, .0120, .0100), (0, .0010, 0), cr, bev=.0016)
    part('cord', r.o, (0, 0, 0), (.20, .05, .02))


# ── 팽이판 ── 오목한 둥근 판. 가장자리 턱이 세 군데 트여 있어 거기로 잘 빠짐. PaengRule.cs의 R, Deep이랑 맞출 것
PR, PD, LIP = .185, .034, .017
def gate(a): q = (a / TAU * 3 + .25) % 1; d = abs(q - .5); return ss_(d, .13, .20)   # 0이면 트인 데


def pan():
    g = Graph('pan'); x, y, z = g.xyz(); r = g.math('SQRT', x * x + y * y); n = g.noise(9, 5, .6); f = g.noise(140, 3, .7)
    c = g.mix('#2f62b4', '#3f78c8', g.step(n, .4, .7)); ln = lambda R, w: g.step(g.math('ABSOLUTE', r - R), w, w * .7); c = g.mix(c, '#f1ead6', g.mx(ln(.060, .0014), ln(.128, .0014)) * .85); c = g.mix(c, '#f0b41e', g.step(r, .0265, .0255)); c = g.mix(c, '#d43a20', g.step(r, .0150, .0142))
    a_ = g.math('ARCTAN2', y, x); sw = g.noise(1, 4, .6, v=g.vec(r * 220, a_ * 1.6, 0)); scr = g.step(sw, .60, .68) * g.step(r, .02, .05); c = g.mix(c, '#a9c4ea', scr * .30); c = g.mix(c, '#8fb0e0', g.step(g.noise(1, 3, .6, v=g.sc((40, 900, 1), v=g.warp(.02, 9))), .70, .74) * .5)
    c = g.mix(c, '#4a4030', g.step(g.dirt(.03), .3, .9) * .5); c = g.mix(c, '#c9d6ea', g.edge(.003, 80, .42, .66) * .5); m = g.done(c, .30 + f * .12 + scr * .15, 0, scr * -.3 + n * .1, .0005, .0010)
    N = 240; prof = [(0, 0)] + [(q / 22 * PR, None) for q in range(1, 23)]; vs, fs = [], []
    rows = []
    for q in range(1, 23): R = q / 22 * PR; rows.append(lambda a, R=R: (R, PD * (R / PR) ** 2 + .0030))
    L = lambda a: LIP * gate(a) + .0005
    for d, k in ((.0015, .30), (.0030, .75), (.0050, 1), (.0100, 1.02), (.0125, .85), (.0135, .4)): rows.append(lambda a, d=d, k=k: (PR + d, PD + .0030 + L(a) * k))
    rows += [lambda a: (PR + .0160, PD + .0010), lambda a: (PR + .0260, PD - .0010), lambda a: (PR + .0285, PD - .0050), lambda a: (PR + .0300, .0), lambda a: (PR + .0270, .0)]
    vs.append((0, 0, .0030))
    for f_ in rows:
        for i in range(N): a = i / N * TAU; R, Z = f_(a); vs.append((math.cos(a) * R, math.sin(a) * R, Z))
    for i in range(N): fs.append((0, 1 + i, 1 + (i + 1) % N))
    for j in range(len(rows) - 1):
        for i in range(N): a, b = 1 + j * N + i, 1 + j * N + (i + 1) % N; fs.append((a, a + N, b + N, b))
    obj('pan', vs, fs, m)
    dk = plastic('pdk', '#e9e4d6', .4)
    for i in range(3):   # 트인 데 양옆 화살표 돋을새김
        a = ((i + .25) / 3) * TAU
        for s in (-1, 1): q = a + s * .16; box((.012, .005, .0016), (math.cos(q) * (PR + .021), math.sin(q) * (PR + .021), PD + .0012), dk, (0, 0, q + s * .6), .0005)


# ── 고무 딱지 ── 말랑하고 속이 비치는 캐릭터 모양. 앞은 볼록, 뒤는 납작. 생김새는 다 지어냄
def blob(parts, name, k=1.0, vox=.00055, faces=9000, cuts=()):
    """동그란 덩어리들을 하나로 녹여 붙임. (x, y, z, 반지름 x y z, 돌린 각)"""
    with rec() as r:
        for p in parts:
            x, y, z, a, b, c = p[:6]; ball((a, b, c), (x, y, z), None, (0, 0, p[6] if len(p) > 6 else 0), 4, (lambda q, a=a, b=b, c=c: Vector([math.copysign(abs(t / w) ** .5 * w, t) for t, w in zip(q, (a, b, c))])) if len(p) > 7 else None)
    o = join(name, r.o); md = o.modifiers.new('r', 'REMESH'); md.mode = 'VOXEL'; md.voxel_size = vox; apply(o)
    lo = box((.3, .3, .1), (0, 0, -.05), None, bev=0); cut(o, [lo]); md = o.modifiers.new('r', 'REMESH'); md.mode = 'VOXEL'; md.voxel_size = vox; apply(o); md = o.modifiers.new('s', 'SMOOTH'); md.factor = .5; md.iterations = 3; apply(o)
    if cuts:
        with rec() as r2:
            for x, y, z, a, b, c, t in cuts: ball((a, b, c), (x, y, z), None, (0, 0, t), 3)
        cut(o, r2.o); md = o.modifiers.new('r', 'REMESH'); md.mode = 'VOXEL'; md.voxel_size = vox; apply(o); md = o.modifiers.new('s', 'SMOOTH'); md.factor = .45; md.iterations = 2; apply(o)
    n = sum(len(p.vertices) - 2 for p in o.data.polygons); md = o.modifiers.new('d', 'DECIMATE'); md.ratio = min(1, faces / max(1, n)); apply(o); o.data.transform(Matrix.Scale(k, 4)); o.data.shade_smooth(); return o


E = lambda x, y, z=.0050, r=.0017: (x, y, z, r, r * 1.15, .0014)          # 돋은 눈
M = 1e-3
def mm(*a): return tuple(q * M for q in a[:6]) + tuple(a[6:])
def smile(x, y, w, z, up=1): return [mm(x + w * math.cos(t), y - up * w * .55 * math.sin(t), z, 1.0, 1.0, 1.9, 0) for t in [math.pi * i / 26 for i in range(27)]]


SHAPES = {
    'dino': ([mm(0, -2, 1, 11, 11, 4.6), mm(5, 9, 1.4, 9, 7.5, 5), mm(12, 8, 1, 5.5, 4.4, 4), mm(-12, -8, .6, 8, 3.6, 3, .5), mm(-17, -5, .4, 5.5, 2.6, 2.6, -.9), mm(-6, -14, .8, 4.4, 5, 3.6), mm(5, -14, .8, 4.4, 5, 3.6), mm(9, -3, 3, 4.4, 2.2, 2.6, -.4), mm(-3, 15, .6, 3, 4, 2.6, .3), mm(-8, 10, .6, 3, 4, 2.6, .6), mm(-11, 4, .6, 3, 3.6, 2.4, 1), mm(5, 12, 5.8, 3, 3.3, 1.7), mm(15.5, 10, 4.6, 1.1, .9, .9)] + [mm(1, -4 - i * 3.2, 5.0, 5.2 - i * .7, .75, .9) for i in range(3)], [mm(13, 5.6, 4.8, 5.5, .8, 2, .15), mm(5.8, 12, 7.6, 1.2, 1.6, 1.2, 0)]),
    'moon': ([mm(0, 5, 1.2, 13, 12, 5.4)] + [mm(math.sin(a) * 13, -7 - 5 * math.cos(a), .8, 3.6, 7.5, 3.4, a * .9) for a in (-1.15, -.55, 0, .55, 1.15)] + [mm(-5, 7, 6, 3.4, 3.9, 1.7), mm(5, 7, 6, 3.4, 3.9, 1.7), mm(0, .6, 6.2, 3.2, 2.5, 2)] + [mm(math.sin(a) * (11 + j * 3.4), -5.5 - (4 + j * 3) * math.cos(a), 4 - j * .7, 1.2, 1.2, 1) for a in (-1.15, -.55, 0, .55, 1.15) for j in range(2)], [mm(0, .6, 8.4, 1.5, 1.2, 1.8, 0), mm(-4.3, 6.4, 7.9, 1.4, 1.8, 1.3, 0), mm(4.3, 6.4, 7.9, 1.4, 1.8, 1.3, 0)]),
    'robo': ([mm(0, 9, 1.2, 9.5, 7, 4.8, 0, 1), mm(0, -5, 1.2, 9, 8, 4.6, 0, 1), mm(-13, -4, .8, 3.4, 7, 3.4, .25, 1), mm(13, -4, .8, 3.4, 7, 3.4, -.25, 1), mm(-5, -15, .8, 3.8, 4.4, 3.4, 0, 1), mm(5, -15, .8, 3.8, 4.4, 3.4, 0, 1), mm(0, 18, .6, 1.8, 4.5, 2.2), mm(0, 21, .8, 2.8, 2.8, 2.8), mm(-4, 10, 5.4, 2.4, 2.4, 1.6), mm(4, 10, 5.4, 2.4, 2.4, 1.6), mm(0, -4, 5.2, 3.4, 3.4, 1.6)], [mm(0, 5, 6, 5.4, .9, 2, 0), mm(-4, 10, 7.4, 1.4, 1.4, 1.4, 0), mm(4, 10, 7.4, 1.4, 1.4, 1.4, 0), mm(0, 1.9, 5, 10, .7, 2.2, 0), mm(0, -4, 7.2, 1.3, 1.3, 1.2, 0)] + [mm(q * 13, -7 + j * 3, 4.4, 3, .5, 1, 0) for q in (-1, 1) for j in range(3)]),
    'ghost': ([mm(0, 5, 1.2, 11.5, 12, 5), mm(0, -4, 1, 12, 9, 4.6), mm(-9, -13, .8, 3.8, 5, 3.4), mm(-3, -14, .8, 3.6, 5, 3.4), mm(3, -13, .8, 3.6, 5, 3.4), mm(9, -14, .8, 3.8, 5, 3.4), mm(-14, 1, .8, 5, 3, 3.2, -.6), mm(14, 1, .8, 5, 3, 3.2, .6)], [mm(-4.3, 7, 6.8, 2.4, 3.6, 2.8, 0), mm(4.3, 7, 6.8, 2.4, 3.6, 2.8, 0), mm(0, -1, 6.6, 3, 3.6, 2.8, 0)]),
    'frog': ([mm(0, 1, 1.2, 14, 9.5, 5), mm(-8, 10, 1.4, 5, 5, 5), mm(8, 10, 1.4, 5, 5, 5), mm(0, -8, 1, 11, 7, 4.2), mm(-12, -13, .6, 5.4, 3, 2.8, .4), mm(12, -13, .6, 5.4, 3, 2.8, -.4), mm(-8, 11, 5.8, 3.4, 3.4, 1.7), mm(8, 11, 5.8, 3.4, 3.4, 1.7)] + [mm(x, y, 4.9, 1.3, 1.3, 1) for x, y in ((-6, -8), (0, -10), (6, -8))], [mm(-8, 11, 7.6, 2.3, .8, 1.3, 0), mm(8, 11, 7.6, 2.3, .8, 1.3, 0)] + smile(0, 3, 9, 6.0) + [mm(-1.8, 5, 7, .7, .6, 1.2, 0), mm(1.8, 5, 7, .7, .6, 1.2, 0)]),
    'king': ([mm(0, -4, 1.4, 16, 17, 6.4), mm(0, 16, 1.6, 14, 11, 6.6), mm(-20, -4, 1, 9, 4.6, 4.4, .7), mm(20, -4, 1, 9, 4.6, 4.4, -.7), mm(-9, -23, 1, 7, 6, 5), mm(9, -23, 1, 7, 6, 5), mm(-11, 27, .9, 3.4, 7, 4, .35), mm(11, 27, .9, 3.4, 7, 4, -.35), mm(0, 28, .9, 3, 5, 4), mm(-6.4, 18.5, 7.6, 4, 4.4, 2), mm(6.4, 18.5, 7.6, 4, 4.4, 2), mm(0, 11, 7.6, 4.6, 2.8, 2), mm(-7, -4, 7, 2, 2, 1.4), mm(0, -6, 7.6, 2, 2, 1.4), mm(7, -4, 7, 2, 2, 1.4), mm(24, -18, .8, 5, 9, 4, .6)] + [mm(x, 6.6, 7.0, 1.2, 2, 1.6) for x in (-4.4, 4.4)], [mm(-5.6, 17.6, 9.8, 1.6, 2, 1.4, 0), mm(5.6, 17.6, 9.8, 1.6, 2, 1.4, 0), mm(-1.6, 11.6, 9.6, .8, .9, 1.4, 0), mm(1.6, 11.6, 9.6, .8, .9, 1.4, 0)] + smile(0, 7.4, 6.5, 8)),
}


def gomu():
    out = []
    for i, (n, (p, c)) in enumerate(SHAPES.items()): o = blob(p, 'gm_' + n, 1.12, .0006 if n != 'king' else .0008, 7000 if n != 'king' else 9000, c); o.name = o.data.name = 'gm_' + n; out.append(o)
    return out


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    if what == 'gomu':
        if prev:
            m = plastic('j', '#58c83a', .12, dirt=0)
            for i, o in enumerate(obs): o.data.materials.append(m); o.location = ((i % 3 - 1) * .062, .035 - (i // 3) * .06, 0)
            obj('g', [(-3, -3, 0), (3, -3, 0), (3, 3, 0), (-3, 3, 0)], [(0, 1, 2, 3)], concrete('gr')); preview(A[-1], (0, -.10, .23), (0, .002, 0), 40, (1300, 850), 24, sun=(-.9, -.2, .35), power=2.4)
        else:
            for o in obs: print('[kit]', o.name, len(o.data.vertices), [round(q * 1000) for q in o.dimensions])
            export('gomu', obs)
    elif prev:
        obj('g', [(-3, -3, -.0005), (3, -3, -.0005), (3, 3, -.0005), (-3, 3, -.0005)], [(0, 1, 2, 3)], concrete('gr'))
        if what == 'pan': preview(A[-1], (.1, -.42, .36), (0, 0, .01), 44, (1300, 850), 24)
        else: preview(A[-1], (.03, -.23, .30), (.03, .035, .015), 46, (1700, 1200), 32, power=2.6)
    else:
        o = join(what, obs); soft(o, 42); bake(o, what, 4096 if what == 'paeng' else 2048, 14, floor=what == 'pan'); one_material(o, what); L = split(o) if PARTS else [o]; export(what, [q for q in L if len(q.data.polygons)])
