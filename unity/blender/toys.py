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


# ── 윗날 ── 넷. 부딪히는 데는 PaengRule.cs의 Prof랑 똑같은 톱니라 숫자를 같이 고칠 것. 골은 보기 좋게 더 깊이 팜
PK = .74      # 옛 치수로 짜고 마지막에 진짜 크기(지름 5cm)로 줄임
NAL = ((.0222, .0030, 3, .16, .0066), (.0226, .0022, 4, .30, .0054), (.0222, .0018, 6, .34, .0040), (.0236, .0006, 8, .50, .0016))      # 반지름, 날 높이, 날 수, 앞면 몫, 보이는 골 깊이
def nal(k):
    R, h, n, f, dep = NAL[k]
    def rf(a): p = (a / TAU * n) % 1; q = p / (1 - f) if p < 1 - f else (1 - p) / f; return (R + h - dep * max(0, 1 - q) ** 1.35) / PK
    return rf


def chip(k):
    g = Graph('chip%d' % k); c, _ = g.image('sasin.png', g.uv('lab')); m = g.done(g.mix(c, '#ffffff', g.step(g.noise(1, 3, .6, v=g.sc((300, 2000, 300))), .71, .75) * .3), .14, 0, 0, .0001, .0004); r = .0108
    o = sheet(lambda u, v: Vector((math.cos(u * TAU) * r * v, math.sin(u * TAU) * r * v, .0446 + .0010 * (1 - v * v))), 48, 5, m, 0, uv=lambda u, v: ((k + .5 + math.cos(u * TAU) * .485 * v) / 4, .5 + math.sin(u * TAU) * .485 * v)); return o


def arc_(r0, r1, a0, a1, z, h, mat, bev=.0005, n=14, lift=0, tp=0):
    """둥근 띠 조각. tp면 끝으로 갈수록 뾰족"""
    vs, fs = [], []
    for i in range(n + 1):
        t = i / n; a = a0 + (a1 - a0) * t; w = (r1 - r0) * (1 - tp * abs(2 * t - 1) ** 1.6); m = r1 - w / 2
        for r, zz in ((m - w / 2, z), (m + w / 2, z), (m + w / 2, z + h + lift * t), (m - w / 2, z + h + lift * t)): vs.append((math.cos(a) * r, math.sin(a) * r, zz))
    for i in range(n):
        for j in range(4): a, b = i * 4 + j, i * 4 + (j + 1) % 4; fs.append((a, b, b + 4, a + 4))
    fs += [(3, 2, 1, 0), tuple(range(n * 4, n * 4 + 4))]; o = obj('arc', vs, fs, mat); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if bev: bmesh.ops.bevel(bm, geom=[e for e in bm.edges if len(e.link_faces) == 2 and e.calc_face_angle(0) > .7], offset=bev, segments=2, profile=.6, affect='EDGES', clamp_overlap=True)
    bm.to_mesh(o.data); bm.free(); return o


def paeng():
    P = lambda n, c, r=.28, d=.35: tiny(n, c, r, d)
    def small(o, *a): [q.data.transform(Matrix.Scale(PK, 4)) for q in o]; part(*a[:1], o, *a[1:])
    # 색: 몸통, 덧날, 띠
    C = [('#1d62d6', '#dff0ff', '#ffc62e'), ('#cf2a1c', '#ffb524', '#fff1c9'), ('#eeeae0', '#26262c', '#f0a81e'), ('#1c7a48', '#22302a', '#e9c23a')]
    for k in range(4):
        rf = nal(k); R, h, n, f, dep = NAL[k]; a, b, c = [P('rg%d%s' % (k, t), q, .20, .28) for t, q in zip('abc', C[k])]; bk = P('rk%d' % k, '#1b1c20', .34, .3); sw = TAU / n; top = (R + h) / PK
        with rec() as r:
            # 날 두 겹. 안쪽은 뚫려서 쇠가 비침
            plate(rf, .0196, .0290, .0056, a, .0011); plate(lambda t, rf=rf: rf(t) - .0022, .0214, .0336, .0026, a, .0008)
            plate(lambda t: .0132, .0108, .0300, .0128, a, .0008, 96)
            spoke = 3 if n % 3 == 0 else 4
            for i in range(spoke): t0 = i / spoke * TAU + .22; arc_(.0122, .0212, t0 - .20, t0 + .20, .0300, .0066, a, .0006)
            for i in range(n):      # 날마다 얹은 덧날. 앞이 두껍고 뒤로 갈수록 뾰족
                t1 = i * sw + sw * (1 - f)
                arc_(top - .0072, top - .0016, t1 - sw * .56, t1 - sw * .02, .0352, .0016, b, .0005, 16, .0016, .35)
                if k != 3: arc_(top - .0100, top - .0082, t1 - sw * .50, t1 - sw * .10, .0352, .0014, c, .0004, 14, .0008, .8)
                else: arc_(top - .0098, top - .0080, t1 - sw * .44, t1 - sw * .06, .0352, .0014, c, .0004, 10, 0, .5)
                for j in range(3 if n < 6 else 1): q = t1 - sw * (.10 + .13 * j); box((.0040, .0007, .0006), (math.cos(q) * (top - .0044), math.sin(q) * (top - .0044), .0380 - j * .0002), bk, (0, 0, q + .5), .0002)
            hexa = lambda R_: (lambda t: R_ * math.cos(math.pi / 6) / math.cos((t % (TAU / 6)) - math.pi / 6)); plate(hexa(.0142), .0104, .0424, .0022, bk, .0006, 180); plate(lambda t: .0118, .0104, .0436, .0016, c, .0004, 96); cyl(.0110, .0020, (0, 0, .0434), bk, n=48, bev=.0002); chip(k)
        small(r.o, 'rg%d' % k, (0, 0, 0), ((k - 1.5) * .07, .09, 0))
    # ── 쇠 원판 ── 얇은 쇠(열각), 넓은 쇠(바깥이 두꺼움), 무거운 쇠(통쇠), 구슬 쇠(쇠구슬이 박힘)
    st = [shiny('ds0', '#c3c9ce', .15), shiny('ds1', '#aeb5bb', .18), shiny('ds2', '#6f757c', .24), shiny('ds3', '#8c8470', .20)]; bb = shiny('dsb', '#e4e8ea', .08)
    poly = lambda n, R: (lambda a: R * math.cos(math.pi / n) / math.cos((a % (TAU / n)) - math.pi / n)); lobe = lambda a: .0262 + .0012 * ss_(abs(((a / TAU * 6) % 1) - .5), .16, .26)
    for k, (rf, h, z) in enumerate(((poly(10, .0272), .0040, .0236), (lobe, .0052, .0226), (lambda a: .0250, .0078, .0208), (lambda a: .0268, .0072, .0214))):
        with rec() as r:
            plate(rf, .0128, z, h, st[k], .0008); plate(lambda a: .0172, .0128, z + h - .0004, .0010, st[k], .0003, 120); m = (10, 6, 6, 0)[k]
            for i in range(m): t = (i + .5) / m * TAU; q = .0218; box((.0036, .0014, .0007), (math.cos(t) * q, math.sin(t) * q, z + h + .0001), st[k], (0, 0, t), .0002); box((.0030, .0012, .0007), (math.cos(t) * q, math.sin(t) * q, z - .0001), st[k], (0, 0, t), .0002)
            if k == 1: plate(lambda a: lobe(a) - .0006, .0222, z + h - .0006, .0014, st[k], .0004)
            if k == 3:
                for i in range(12): t = i / 12 * TAU; ball((.0030, .0030, .0030), (math.cos(t) * .0236, math.sin(t) * .0236, z + h - .0002), bb, sub=3)
        small(r.o, 'dk%d' % k, (0, 0, 0), ((k - 1.5) * .07, .01, 0))
    # ── 밑동 ── 고무촉, 납작촉, 둥근촉, 구슬촉, 뾰족촉
    B = [('#1d4fae', '#c8301f'), ('#a82318', '#2a2a2e'), ('#2b2b30', '#e8e4d8'), ('#17603a', '#dfe4e6'), ('#cfd2d2', '#8a8e92')]
    for k in range(5):
        a = P('bs%d' % k, B[k][0]); t_ = P('tp%d' % k, B[k][1], .62 if k == 0 else .42) if k != 3 else shiny('tp3', '#e6eaec', .08); dk = P('bd%d' % k, '#3a3a3e', .4)
        with rec() as r:
            lathe([(0, .0215), (.0118, .0215), (.0124, .0209), (.0124, .0180), (.0200, .0176), (.0208, .0168), (.0204, .0150), (.0170, .0142), (.0166, .0126), (.0136, .0120), (.0132, .0104), (.0104, .0098), (.0100, .0082), (.0076, .0076), (.0072, .0052), (.0060, .0046), (0, .0046)], (0, 0, 0), a, 72)
            cyl(.0112, .0150, (0, 0, .0265), dk, n=48, bev=.001)
            if k < 2: cyl(.0062, .0052, (0, 0, .0026), t_, n=40, bev=.0006)
            elif k == 4: lathe([(0, .0052), (.0056, .0052), (.0052, .0036), (.0022, .0012), (.0008, .0002), (0, 0)], (0, 0, 0), t_, 40)
            elif k == 3: ball((.0046, .0046, .0046), (0, 0, .0046), t_, sub=4)
            else: lathe([(0, .0060), (.0074, .0060), (.0080, .0048), (.0070, .0026), (.0044, .0009), (.0018, .0001), (0, 0)], (0, 0, 0), t_, 40)
            m = 6 if k == 4 else 3
            for i in range(m): t = i / m * TAU; box((.0074, .0032 if m == 3 else .0016, .0070), (math.cos(t) * .0134, math.sin(t) * .0134, .0118), a, (0, -.62, t), .0007)
            for i in range(4): t = (i + .5) / 4 * TAU; cyl(.0016, .0010, (math.cos(t) * .0162, math.sin(t) * .0162, .0178), dk, n=12, bev=.0002)
        small(r.o, 'bs%d' % k, (0, 0, 0), ((k - 2) * .06, -.065, 0))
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
        part('lun%d' % j, r.o, (0, 0, 0), (-.04 + j * .13, .17, .02))
    c = P('cord', '#f0ede2', .42); cr = P('cordr', '#d23a22', .34)
    with rec() as r:   # 톱니 줄. +y가 당기는 고리
        box((.0016, .2100, .0064), (0, -.105, 0), c, bev=.0004)
        for i in range(58): box((.0030, .0017, .0048), (.0018, -.200 + i * .0034, 0), c, bev=.0004, seg=1)
        tube([Vector((0, .016 + math.sin(i / 24 * TAU) * .0125, math.cos(i / 24 * TAU) * .0125)) for i in range(25)], .0032, cr, 12, 0, False); box((.0052, .0120, .0100), (0, .0010, 0), cr, bev=.0016)
    part('cord', r.o, (0, 0, 0), (.19, .03, .02))


# ── 팽이판 ── 오목한 둥근 판. 가장자리 턱이 세 군데 트여 있어 거기로 잘 빠짐. PaengRule.cs의 R, Deep이랑 맞출 것
PR, PD, LIP = .150, .031, .013
def gate(a): q = (a / TAU * 3) % 1; d = min(q, 1 - q) * TAU / 3; return ss_(d, .32, .40)   # 0이면 트인 데


def pan():
    g = Graph('pan'); x, y, z = g.xyz(); r = g.math('SQRT', x * x + y * y); n = g.noise(9, 5, .6); f = g.noise(140, 3, .7)
    c = g.mix('#1c8a5c', '#2ba46f', g.step(n, .4, .7)); ln = lambda R, w: g.step(g.math('ABSOLUTE', r - R), w, w * .7); c = g.mix(c, '#f1ead6', g.mx(ln(.050, .0012), ln(.105, .0012)) * .85); c = g.mix(c, '#f0b41e', g.step(r, .0215, .0207)); c = g.mix(c, '#d43a20', g.step(r, .0122, .0116))
    a_ = g.math('ARCTAN2', y, x); sw = g.noise(1, 4, .6, v=g.vec(r * 220, a_ * 1.6, 0)); scr = g.step(sw, .60, .68) * g.step(r, .02, .05); c = g.mix(c, '#b8ecd2', scr * .30); c = g.mix(c, '#93d8b6', g.step(g.noise(1, 3, .6, v=g.sc((40, 900, 1), v=g.warp(.02, 9))), .70, .74) * .5)
    c = g.mix(c, '#4a4030', g.step(g.dirt(.03), .3, .9) * .5); c = g.mix(c, '#c6ecd8', g.edge(.003, 80, .42, .66) * .5); m = g.done(c, .30 + f * .12 + scr * .15, 0, scr * -.3 + n * .1, .0005, .0010)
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
    dk = plastic('pdk', '#f26a35', .4)
    for i in range(3):   # 트인 데 양옆 화살표 돋을새김
        a = (i / 3) * TAU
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
