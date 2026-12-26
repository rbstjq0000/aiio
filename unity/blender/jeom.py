# 문방구에서 파는 것(jeom), 병아리랑 병아리 상자(byeong). 생김새는 port/ref2000 사진을 보고, 이름이랑 그림은 새로 지음(labels5.py)
# 물건은 다 눕혀 둠. 위가 +y, 그림이 +z. 미리 보기: PV=폴더 ./run.sh jeom.py jeom byeong   뽑기: ./run.sh jeom.py jeom byeong
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys import *
import random
GW, GH = 2048, 1600
def uvof(k): x, y = k % 4 * 512, k // 4 * 700; return (x / GW, 1 - (y + 700) / GH, (x + 512) / GW, 1 - y / GH)
def price(k): return (k * 256 / GW, 0, (k * 256 + 256) / GW, 200 / GH)
def lab(foil=0): return bpy.data.materials.get('gd%d' % foil) or label('gd%d' % foil, 'goods.png', .16 if foil else .3, aged=.04, rim=.1)
def pl(n, c, r=.3, d=.1): return bpy.data.materials.get(n) or plastic(n, c, r, len(n), d)
def flat(w, h, loc, uv, m=None, bend=0): return card(w, h, loc, m or lab(), (-math.pi / 2, 0, 0), uv, bend, 8, 8)


def pouch(w, h, t, uv, back, seam=.005, crinkle=.0008, m=None):
    """납작한 봉지. 위아래를 붙인 자국이 톱니"""
    def f(s):
        def g(u, v):
            e = min(1, 4.2 * u * (1 - u) + .02) ** .5 * min(1, max(0, min(v, 1 - v) * h - seam) / (h * .16)) ** .5
            z = t * e * s + crinkle * mnoise.noise(Vector((u * 9, v * 13, s * 3 + w * 90))) * (.3 + e); n = .0009 * (1 if int(u * 26) % 2 else -1) if v in (0, 1) else 0
            return Vector(((u - .5) * w * (1 - .035 * e), (v - .5) * h + n, z + t * .5))
        return g
    a = sheet(f(1), 26, 30, m or lab(), uv=lambda u, v: (uv[0] + (uv[2] - uv[0]) * u, uv[1] + (uv[3] - uv[1]) * v)); q = f(-1); b = sheet(lambda u, v: q(1 - u, v), 26, 30, back); return [a, b]


def straws():
    part('p0', pouch(.062, .125, .0045, uvof(0), pl('wh_', '#f4e8d0')), (0, 0, 0), (0, 0, 0))
    a = pl('sf', '#ff7f9e', .16); b = pl('sw', '#fff0f2', .16)
    with rec() as r: tube([(0, .110 * i / 22, 0) for i in range(23)], .0021, a, 12); [tube([(math.cos(q) * .00205, .11 * i / 22, math.sin(q) * .00205) for i in range(23)], .0003, b, 4) for q in (0, 1.57, 3.14, 4.71)]
    part('straw', r.o, (0, 0, 0), (.06, -.05, .003)); part('empty', [tube([(0, .110 * i / 22, 0) for i in range(23)], .0021, b, 12, flat=.45)], (0, 0, 0), (.068, -.05, .003))


def jjon():
    part('p1', pouch(.075, .145, .0040, uvof(1), pl('orb', '#e8872c')), (0, 0, 0), (.13, 0, 0))
    m = pl('jj', '#f08a24', .55, .2); w = pl('jw', '#ffe2b8', .8)
    with rec() as r:
        sheet(lambda u, v: Vector(((u - .5) * .0068, v * .120, .0016 * (1 - abs(u * 2 - 1) ** 3) + .0003 * mnoise.noise(Vector((u * 5, v * 40, 0))))), 8, 60, m); sheet(lambda u, v: Vector(((.5 - u) * .0068, v * .120, -.0012 * (1 - abs(u * 2 - 1) ** 3))), 8, 60, m)
        q = random.Random(4); [ball((.0005, .0007, .0003), (q.uniform(-.0024, .0024), q.uniform(.002, .118), .0015), w, sub=1) for i in range(46)]
    part('strip', r.o, (0, 0, 0), (.185, -.06, .003))


def four():
    x0, y0, x1, y1 = uvof(2)
    with rec() as r:      # 가로로 긴 껍질. 그림을 눕혀 붙임. 양 끝은 톱니
        for s in (1, -1): sheet(lambda u, v, s=s: Vector((((u if s > 0 else 1 - u) - .5) * .092, (v - .5) * .024 + 0, s * .0050 * min(1, 4.4 * v * (1 - v)) ** .5 * min(1, max(0, min(u, 1 - u) - .07) / .07) ** .5 + .005)), 44, 12, lab() if s > 0 else pl('wrw', '#f8f4ea', .2), uv=lambda u, v: (x0 + (x1 - x0) * (.2 + .6 * v), y1 - (y1 - y0) * u))
    part('p2', r.o, (0, 0, 0), (0, .10, 0))
    for i, c in enumerate(('#e02a34', '#f6bc20', '#28a850', '#2878d8')): part('c%d' % i, [lathe([(0, -.0034), (.0078, -.0034), (.0092, -.0018), (.0094, 0), (.0092, .0018), (.0078, .0034), (.0050, .0030), (0, .0028)], (0, 0, 0), shiny('cd%d' % i, c, .12), 36)], (0, 0, 0), (-.03 + i * .021, .125, .0036))


def whistle():
    u = uvof(3)
    with rec() as r:
        pouch(.034, .030, .0075, u, pl('pkb', '#ff9ec0', .15))
        for s in (1, -1): sheet(lambda a, b, s=s: Vector(((s if s > 0 else s) * (.016 + b * .016), (a - .5) * (.012 + .020 * b), .0037 + math.sin(a * 24) * .0014 * b)), 40, 8, pl('pkw', '#ffb6d0', .15))
    part('p3', r.o, (0, 0, 0), (0, .16, 0)); m = shiny('wc', '#ff6a9c', .1)
    pr = [(.0034, 0), (.0040, .0030), (.0072, .0052), (.0112, .0048), (.0134, .0022), (.0137, .0005), (.0128, 0), (.0137, -.0005), (.0134, -.0022), (.0112, -.0048), (.0072, -.0052), (.0040, -.0030), (.0034, 0)]; part('ring_c', [lathe(pr, (0, 0, 0), m, 48)], (0, 0, 0), (.06, .16, .006))


def hx(t, k=1.0): a = t * TAU; return (.0023 * 16 * math.sin(a) ** 3 * k * .82, (.0023 * (13 * math.cos(a) - 5 * math.cos(2 * a) - 2 * math.cos(3 * a) - math.cos(4 * a)) + .004) * k * .86)
def heart():
    u = uvof(4); N = 72; cu = pl('hc', '#dff0f6', .12); P = [hx(i / N) for i in range(N)]; f = lambda x, y: (u[0] + (u[2] - u[0]) * (x / .072 + .5), u[1] + (u[3] - u[1]) * (y / .088 + .5))
    with rec() as r:
        vs = [(0, 0, .0141)] + [(x * k, y * k, .0141) for k in (.5, 1.0) for x, y in P]; obj('lid', vs, [(0, 1 + (i + 1) % N, 1 + i) for i in range(N)] + [(1 + i, 1 + (i + 1) % N, 1 + N + (i + 1) % N, 1 + N + i) for i in range(N)], lab(), uvs=[f(v[0], v[1]) for v in vs])
        vs = [(x * k, y * k, z) for k, z in ((1.0, .0140), (.94, .0128), (.80, 0)) for x, y in P]; obj('cup', vs, [(j * N + i, j * N + (i + 1) % N, (j + 1) * N + (i + 1) % N, (j + 1) * N + i) for j in range(2) for i in range(N)], cu)
    for o in r.o: fix(o)
    part('p4', r.o, (0, 0, 0), (.15, .13, 0))
    with rec() as r:
        vs = [(x * k, y * k, z) for k, z in ((1.0, .0134), (1.05, .0140), (1.05, .0130), (.97, .0126), (.80, 0), (.76, .0010), (.92, .0126), (1.0, .0134)) for x, y in P]; obj('cup2', vs, [(j * N + i, j * N + (i + 1) % N, (j + 1) * N + (i + 1) % N, (j + 1) * N + i) for j in range(7) for i in range(N)], cu); vs = [(0, 0, .0012)] + [(x * .79, y * .79, .0012) for x, y in P]; obj('bt', vs, [(0, 1 + (i + 1) % N, 1 + i) for i in range(N)], cu)
    for o in r.o: fix(o)
    part('hcup', r.o, (0, 0, 0), (.15, .22, 0))
    for i, c in enumerate(('#fff2d2', '#5a2c18')): part('h%d' % i, [ball((.0046, .0046, .0040), (0, 0, 0), shiny('hh%d' % i, c, .28), sub=2, f=lambda v: v * (1 + .22 * mnoise.noise(v * 330)))], (0, 0, 0), (.21 + i * .012, .22, .004))
    m = pl('spn', '#2a7ad8', .16)
    with rec() as r: tube([(0, 0, .0010), (0, .020, .0016), (0, .046, .0010)], lambda t: .0022 + .0007 * t, m, 10, 6, flat=.42); lathe([(0, .0000), (.0050, .0006), (.0068, .0022), (.0064, .0024), (.0046, .0012), (0, .0008)], (0, -.0055, 0), m, 24)
    part('spoon', r.o, (0, 0, 0), (.24, .20, 0))
def fix(o):
    bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free()
    if o.name.startswith(('lid', 'bt')) and o.data.polygons[0].normal.z < 0: o.data.flip_normals()


def bong():
    u = uvof(5)
    with rec() as r: box((.056, .080, .018), (0, 0, .009), pl('bbx', '#2a58b8', .35), bev=.0008, seg=1); flat(.055, .079, (0, 0, .0184), u)
    part('p5', r.o, (0, 0, 0), (-.10, 0, 0)); a = shiny('tb', '#c8ccd0', .2); re = pl('tbr', '#e03848', .25)
    with rec() as r:      # 짜는 튜브. 꽁무니는 눌러 접음
        sheet(lambda q, v: Vector((math.cos(q * TAU) * (.0058 + .0022 * (1 - v)), .012 + (1 - v) * .036, math.sin(q * TAU) * .0058 * (.10 + .90 * v ** .6))), 32, 14, re); box((.0165, .004, .0012), (0, .0492, 0), a, bev=.0003); sheet(lambda q, v: Vector((math.cos(q * TAU) * (.0061 + .0011 * (1 - v)), .020 + v * .010, math.sin(q * TAU) * (.0056 - .0014 * v))), 32, 2, a)
        lathe([(.0060, 0), (.0050, .0030), (.0024, .0042), (.0022, .0100), (.0012, .0104), (0, .0100)], (0, .0122, 0), a, 20, (math.pi / 2, 0, 0))
    part('tube', r.o, (0, 0, 0), (-.10, .07, .007)); y = pl('ys', '#f8d81e', .2); part('ystraw', [tube([(0, .062 * i / 6, 0) for i in range(7)], .0021, y, 12)], (0, 0, 0), (-.075, .06, .003)); part('glob', [ball(.005, (0, 0, 0), shiny('gb', '#ff8aa4', .06), sub=3, f=lambda v: v * (1 + .10 * mnoise.noise(v * 160)))], (0, 0, 0), (-.065, .06, .006))


def bbung(): part('p6', pouch(.068, .088, .0060, uvof(6), shiny('sv', '#c4c9ce', .2), .004, .0014, lab(1)), (0, 0, 0), (-.19, 0, 0))
def gum():
    u = uvof(7)
    with rec() as r:
        box((.022, .068, .0110), (0, 0, .0055), pl('gmx', '#f2dc3a', .3), bev=.0006, seg=1); x0, y0, x1, y1 = u; flat(.0215, .067, (0, 0, .01125), (x0 + (x1 - x0) * .22, y0, x1 - (x1 - x0) * .22, y1)); box((.0170, .004, .0062), (0, .0330, .0055), pl('gin', '#1a4a26', .5), bev=0)
    part('p7', r.o, (0, 0, 0), (-.19, .10, 0)); s = shiny('gsv', '#d2d6da', .2)
    part('stick', [box((.0160, .026, .0018), (0, .013, 0), s, bev=.0003)], (0, 0, 0), (-.16, .10, .003)); b = shiny('bug', '#3a1a0e', .12); l = pl('bl', '#241008', .3)
    with rec() as r:      # 껌 밑에서 튀어나오는 바퀴벌레
        ball((.0062, .0125, .0034), (0, 0, .0050), b, sub=3); ball((.0044, .0036, .0026), (0, .0130, .0048), b, sub=3); tube([(0, .010, .0082), (0, -.012, .0074)], .0004, l, 6)
        for s_ in (-1, 1):
            tube([(s_ * .0016, .0155, .0055), (s_ * .006, .024, .0085), (s_ * .0095, .030, .0060)], .00035, l, 5, 5)
            for i, y in enumerate((.007, 0, -.006)): tube([(s_ * .005, y, .0040), (s_ * .0115, y + (.004 - i * .004), .0066), (s_ * .0155, y + (.008 - i * .0085), 0)], .0006, l, 5, 4)
    part('bug', r.o, (0, 0, 0), (-.13, .10, 0))


def coins():
    si = shiny('cn', '#c4c9cc', .24); m2 = shiny('cn2', '#aeb4b8', .34)
    for n, r_, t in (('c100', .0120, .0017), ('c500', .01325, .0019)):
        with rec() as r: lathe([(0, 0), (r_ - .0003, 0), (r_, .0003), (r_, t - .0003), (r_ - .0003, t), (r_ - .0011, t), (r_ - .0014, t - .0003), (0, t - .0003)], (0, 0, 0), si, 64); [ball((r_ * .10, r_ * .30, .0003), (math.cos(i * TAU / 6) * r_ * .45, math.sin(i * TAU / 6) * r_ * .45, t - .0003), m2, (0, 0, i * TAU / 6 + .5), 2) for i in range(6)]
        part(n, r.o, (0, 0, 0), (-.03 if r_ < .0125 else 0, -.09, 0))


def prizes():
    g = Graph('tt'); x, y, z = g.xyz(); w = g.warp(.012, 90); s = g.noise(95, 3, .5, v=w); col = g.mix('#18b8d8', '#ff4a8a', g.step(s, .42, .46)); col = g.mix(col, '#ffe04a', g.step(s, .58, .62)); part('tang', [ball(.0135, (0, 0, 0), g.done(col, .08, 0, 0, .0001, .001), sub=4)], (0, 0, 0), (.05, -.10, .014))
    gd = shiny('prg', '#e8b83a', .16); gm = shiny('prm', '#3ac0ff', .05)
    with rec() as r: tube([Vector((math.cos(a) * .0088, math.sin(a) * .0088, .0014)) for a in [i * TAU / 40 for i in range(41)]], .0012, gd, 10); lathe([(0, 0), (.0046, .0006), (.0050, .0024), (0, .0030)], (0, .0104, .0006), gd, 18); lathe([(0, .0034), (.0030, .0030), (.0044, .0014), (.0020, -.0014), (0, -.0020)], (0, .0104, .0048), gm, 8)
    part('pring', r.o, (0, 0, 0), (.085, -.10, 0)); fr = pl('frg', '#38c04a', .2); ey = pl('fey', '#ffffff', .2); bk = pl('fbk', '#101014', .2)
    with rec() as r:      # 누르면 뛰는 개구리
        ball((.0095, .0115, .0060), (0, 0, .0058), fr, sub=3); [(ball(.0036, (s * .0052, .0072, .0108), fr, sub=2), ball(.0024, (s * .0056, .0098, .0118), ey, sub=2), ball(.0012, (s * .0058, .0118, .0120), bk, sub=1), ball((.0040, .0070, .0030), (s * .0098, -.004, .0030), fr, (0, 0, s * .5), 2), ball((.0050, .0024, .0014), (s * .0110, .009, .0014), fr, (0, 0, -s * .4), 2)) for s in (-1, 1)]; box((.006, .012, .0012), (0, -.0145, .0016), fr, (.18, 0, 0), bev=.0004)
    part('frog', r.o, (0, 0, 0), (.12, -.10, 0))
    for i, c in enumerate(('#f4f6f8', '#ff5a7a')):      # 뽑기 알 반쪽. 하나는 희고 하나는 분홍
        pr = [(.0232 * math.cos(a), .0232 * math.sin(a)) for a in [k / 12 * math.pi / 2 for k in range(13)]]; pr = [(.0238, -.0016), (.0238, .0004)] + pr[1:]; pr += [(p[0] * .93, p[1] * .93) for p in pr[::-1][:-1]] + [(.0222, -.0016), (.0238, -.0016)]; part('half%d' % i, [lathe(pr, (0, 0, 0), shiny('hf%d' % i, c, .1), 40)], (0, 0, 0), (.165 + i * .052, -.10, .002))
    st = shinyst_(); part('knob', (lambda r: r)([cyl(.050, .010, (0, 0, .005), st, n=48, bev=.003), box((.096, .021, .024), (0, 0, .018), st, bev=.006)]), (0, 0, 0), (-.13, -.12, 0))
def shinyst_(): return bpy.data.materials.get('shs') or metal('shs', '#b9bdbe', .06, .22, 3, .2, .2)


def dae():
    """길에 내놓은 낮은 평대. 종이 상자 여덟 칸이랑 동전 그릇. 가운데가 원점, 앞이 -y"""
    wd = wood('jw', '#c09a68', '#8a6238', 'x', .5, .7); cr = [pl('cb%d' % i, c, .6, .3) for i, c in enumerate(('#e8d2a0', '#d8e4c0', '#f0c8c0', '#c0d8e8'))]; gn = pl('dish', '#3aa858', .3)
    with rec() as r:
        box((1.04, .46, .022), (0, .01, .385), wd, bev=.004); [box((.035, .035, .375), (x, y, .187), wd, bev=.004) for x in (-.48, .48) for y in (-.18, .20)]; [box((.98, .018, .05), (0, y, .34), wd, bev=.003) for y in (-.18, .20)]
        for k in range(8):
            c, w = k % 4, k // 4; x, y, z = -.330 + c * .220, .125 - w * .215, .397 + (1 - w) * .030; m = cr[(k * 3) % 4]
            if not w: box((.206, .196, .030), (x, y, z - .015), m, bev=.001)
            box((.200, .190, .003), (x, y, z + .0015), m, bev=0); [box((.200, .003, .036), (x, y + s * .0955, z + .018), m, bev=.0005) for s in (-1, 1)]; [box((.003, .190, .036), (x + s * .1005, y, z + .018), m, bev=.0005) for s in (-1, 1)]
            card(.058, .044, (x - .058, y - .0985, z + .040), lab(), (-.25, 0, 0), price((0, 0, 0, 0, 1, 1, 2, 1)[k]))
    part('dae', r.o, (0, 0, 0), (0, -.55, 0)); part('dish', [lathe([(0, 0), (.036, .001), (.050, .014), (.054, .022), (.051, .022), (.046, .014), (.034, .005), (0, .004)], (0, 0, 0), gn, 40)], (0, 0, 0), (.30, 0, 0))


def bottles():
    """빈 소주병(초록)이랑 맥주병(갈색)"""
    for i, (n, c, H, R, nk) in enumerate((('soju', '#2f8a52', .215, .0325, .0125), ('beer', '#6a3a16', .262, .0365, .0135))):
        g = shiny('bt' + n, c, .06); w = pl('bw' + n, ('#e8efe4', '#f0e2b8')[i], .5); pr = [(0, .006), (R * .8, 0), (R * .97, .003), (R, .010), (R, H * .56), (R * .96, H * .63), (R * .62, H * .74), (nk * 1.05, H * .82), (nk, H * .95), (nk * 1.22, H * .955), (nk * 1.22, H * .985), (nk * 1.05, H), (nk * .75, H), (nk * .75, H * .80), (0, H * .74)]
        with rec() as r: lathe(pr, (0, 0, 0), g, 40); lathe([(R * 1.006, H * .16), (R * 1.012, H * .165), (R * 1.012, H * .45), (R * 1.006, H * .455)], (0, 0, 0), w, 40); lathe([(R * 1.016, H * .24), (R * 1.016, H * .37)], (0, 0, 0), pl('bs' + n, ('#1f7a44', '#c8281e')[i], .5), 40)
        part(n, r.o, (0, 0, 0), (-.30 - i * .1, .1, 0))


def jeom(): bottles(); straws(); jjon(); four(); whistle(); heart(); bong(); bbung(); gum(); coins(); prizes(); dae()


# ── 병아리 ── 몸은 하얗게 굽고 색은 유니티에서 물들임
def fuzz(body, n, L, m, seed, rad):
    """겉에 짧은 솜털. 뾰족한 세모 여러 개"""
    q = random.Random(seed); vs, fs = [], []
    for i in range(n):
        z = 1 - 2 * (i + .5) / n; a = i * 2.39996; d = Vector((math.cos(a) * math.sqrt(1 - z * z), math.sin(a) * math.sqrt(1 - z * z), z)); p = Vector((d.x * body[0], d.y * body[1], d.z * body[2])); nn = Vector((d.x / body[0], d.y / body[1], d.z / body[2])).normalized()
        t = nn.cross(Vector((0, 0, 1))); t = t.normalized() if t.length > .1 else Vector((1, 0, 0)); b = nn.cross(t); fl = Vector((0, -1, -.25)); fl = fl - nn * fl.dot(nn); g = (nn * .30 + fl * .9 + t * q.uniform(-.28, .28) + b * q.uniform(-.28, .28)).normalized(); k = len(vs); l = L * q.uniform(.7, 1.3)
        for j in range(3): c = j / 3 * TAU + q.random(); vs.append(p - nn * .0008 + (t * math.cos(c) + b * math.sin(c)) * rad)
        vs.append(p + g * l); fs += [(k, k + 1, k + 3), (k + 1, k + 2, k + 3), (k + 2, k, k + 3)]
    return obj('fz', vs, fs, m)


def card_():      # 골판지. 골이 살짝 비치고 모서리가 닳음
    g = Graph('cbx'); x, y, z = g.xyz(); rib = g.math('SINE', (x + y) * 900) * .5 + .5; n = g.noise(5, 5, .6); f = g.noise(180, 3, .6); col = g.mix('#c69a62', '#b0834c', g.step(n, .35, .7) * .6 + rib * .12); col = g.mix(col, '#dcb888', f * .22); col = g.mix(col, '#6a4a28', g.step(g.dirt(.05), .4, .95) * .45); return g.done(col, .88, 0, rib * .25 + f * .10, .0004, .001)


def byeong():
    g = Graph('down'); n = g.noise(120, 4, .6); w = g.done(g.mix('#ffffff', '#d8d2c4', n * .55), .95, 0, n * .3, .0004, .001); bk = pl('beak', '#f0a060', .4); lg = pl('leg', '#f0a878', .5); ey = shiny('eye', '#0c0a0c', .06); wt = pl('ew', '#ffffff', .2)
    with rec() as r: ball((.0225, .0290, .0235), (0, 0, 0), w, sub=4, f=lambda v: v * (1 + .05 * mnoise.noise(v * 60)) + Vector((0, 0, .004 * max(0, -v.y / .029)))); fuzz((.0225, .0290, .0235), 3400, .0042, w, 1, .00085); ball((.008, .010, .007), (0, -.029, .008), w, (.5, 0, 0), 3)
    part('body', r.o, (0, 0, 0), (0, 0, .035))
    with rec() as r: ball((.0165, .0170, .0162), (0, 0, 0), w, sub=4); fuzz((.0165, .0170, .0162), 2300, .0028, w, 2, .00065)
    part('head', r.o, (0, 0, 0), (.06, 0, .03))
    def bill(s): return ball((.0046, .0072, .0020), (0, .0205, -.001 + s * .0011), bk, (-s * .12, 0, 0), 3, lambda v: Vector((v.x * (1 - max(0, v.y / .0072) * .75), v.y, v.z)))
    part('bill', [bill(1)], (0, 0, 0), (.06, .04, .03)); part('jaw', [bill(-1)], (0, 0, 0), (.085, .04, .03))
    with rec() as r: [(ball((.0016, .0027, .0029), (s * .0150, .0066, .0030), ey, (0, 0, s * .35), 3), ball(.0008, (s * .0162, .0078, .0042), wt, sub=1)) for s in (-1, 1)]
    part('eyes', r.o, (0, 0, 0), (.11, 0, .03)); cl = pl('lid', '#6a5648', .6); part('shut', [tube([(s * .0158, .0040, .0034), (s * .0164, .0066, .0022), (s * .0152, .0094, .0034)], .0005, cl, 6, 5) for s in (-1, 1)], (0, 0, 0), (.15, 0, .03))
    with rec() as r: ball((.0034, .0155, .0095), (0, -.006, 0), w, sub=3); f = fuzz((.0034, .0155, .0095), 700, .0036, w, 5, .0007); f.data.transform(Matrix.Translation((0, -.006, 0)))
    part('wing', r.o, (0, 0, 0), (.19, 0, .02))
    with rec() as r: tube([(0, 0, 0), (0, .001, -.0150)], .0016, lg, 8); [tube([(0, .001, -.0150), (x, y, -.0166)], lambda t: .0012 * (1 - t * .5), lg, 6) for x, y in ((0, .0135), (.0062, .0110), (-.0062, .0110), (0, -.0060))]
    part('leg', r.o, (0, 0, 0), (.22, 0, .02))
    cb = card_(); np = plastic('np', '#d8d4c6', .9, 4, .35); ink = pl('nk', '#8c8a84', .9); W, D, H = .66, .46, .24
    with rec() as r:
        for s in (-1, 1):
            a = box((W, .006, H), (0, s * D / 2, H / 2), cb, bev=.001); b = box((.006, D, H), (s * W / 2, 0, H / 2), cb, bev=.001); cut(a, [cyl(.013, .05, (x, s * D / 2, .165), None, (math.pi / 2, 0, 0), n=20) for x in (-.2, 0, .2)]); cut(b, [cyl(.013, .05, (s * W / 2, y, .165), None, (0, math.pi / 2, 0), n=20) for y in (-.12, .12)]); box((.12, D * .98, .005), (s * (W / 2 + .040), 0, H - .038), cb, (0, s * 1.15, 0), .001)
        box((W, D, .005), (0, 0, .0025), cb, bev=0); q = random.Random(7)
        for i in range(5): a = q.uniform(-.35, .35); box((.30, .21, .0008), (q.uniform(-.15, .15), q.uniform(-.10, .10), .0062 + i * .0009), np, (0, 0, a), 0)
        for i in range(90): box((q.uniform(.02, .06), .0014, .0003), (q.uniform(-.29, .29), q.uniform(-.19, .19), .0110), ink, (0, 0, .1), 0)
        card(.40, .105, (0, -D / 2 - .012, .105), lab(), (.04, 0, 0), (1024 / GW, 0, 1, 200 / GH), nu=6, nv=3); dr = pl('wd', '#e03a4a', .25); lathe([(0, 0), (.040, 0), (.046, .016), (.043, .016), (.038, .004), (0, .003)], (.22, .13, .011), dr, 32); lathe([(0, .011), (.0425, .011)], (.22, .13, .011), shiny('wtr', '#bfe2ee', .03), 32)
        [ball((.0011, .0011, .0008), (-.21 + q.gauss(0, .035), .10 + q.gauss(0, .035), .0112), pl('jo', '#e8c060', .6), sub=1) for i in range(170)]
    part('cbox', r.o, (0, 0, 0), (0, -.45, 0))


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    if prev:
        obj('g', [(-3, -3, -.0005), (3, -3, -.0005), (3, 3, -.0005), (-3, 3, -.0005)], [(0, 1, 2, 3)], wood('gw')); c = os.environ.get('CAM', '0'); v = {'jeom': (((.02, -.10, .46), (.02, .05, 0), 45), ((0, -1.25, 1.15), (0, -.53, .40), 38)), 'byeong': (((.08, .26, .16), (.10, 0, .02), 48), ((0, -1.15, .75), (0, -.45, .08), 38))}[what][int(c)]; preview(A[-1], v[0], v[1], v[2], (1500, 1000), 32, power=2.8)
    else: o = join(what, obs); soft(o, 42); bake(o, what, 4096 if what == 'jeom' else 2048, 14, floor=False); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
