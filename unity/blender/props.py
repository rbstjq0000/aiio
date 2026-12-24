# 슈퍼 앞에 놓는 물건들. 하나씩 따로 굽고 따로 내보냄
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from mats import *

R = random.Random(88)


def bag(k, loc, rot=(0, 0, 0), s=1.0, seed=0, fat=1.0):
    """과자 봉지. k는 0~5, 앞은 -y. 위아래가 납작하게 눌려 있고 가운데가 빵빵함"""
    m = bpy.data.materials.get('bags') or label('bags', 'bags.png', .26, aged=.12, wrinkle=.9)
    w, h = .20 * s, .26 * s; u0, v0 = (k % 3) / 3, .5 if k < 3 else 0
    M = Matrix.Translation(loc) @ Euler(rot).to_matrix().to_4x4()
    for side in (-1, 1):
        def f(u, v, side=side):
            x, z = (u - .5) * 2, (v - .5) * 2
            e = max(0, 1 - abs(z) ** 5) * max(0, 1 - abs(x) ** 3.2); p = .042 * s * fat * e ** .62
            n = mnoise.noise(Vector((x * 2.3 + seed, z * 2.1, side * 3 + seed))); c = abs(math.sin(x * 9 + n * 4 + seed)) * max(0, abs(z) - .45) * .016
            w2 = w / 2 * (1 - .10 * (1 - abs(z) ** 4)); y = side * (p + n * .011 * e - c * e)
            zz = z * h / 2 + (.003 * math.sin(u * 70) if abs(z) > .93 else 0)
            return M @ Vector((x * w2, y + (.0015 * math.sin(u * 130) if abs(z) > .9 else 0), zz))
        uv = (lambda u, v: (u0 + (u if side < 0 else 1 - u) / 3, v0 + v * .5)); o = sheet(f, 22, 26, m, uv=uv)
        if side > 0: o.data.flip_normals()


def crate_box(w, d, h, loc, m, slats=3, t=.014, inner=True):
    x, y, z = loc
    for i in range(slats):
        zz = z + h * (i + .5) / slats; hh = h / slats * .8
        for s in (-1, 1): box((w, t, hh), (x, y + s * d / 2, zz), m, bev=.003); box((t, d, hh), (x + s * w / 2, y, zz), m, bev=.003)
    for sx in (-1, 1):
        for sy in (-1, 1): box((.03, .03, h), (x + sx * (w / 2 - .02), y + sy * (d / 2 - .02), z + h / 2), m, bev=.004)
    if inner: box((w, d, t), (x, y, z + t / 2), m, bev=.003)


def pyeong():
    """평상. 널빤지마다 휘고 벌어짐. 장판 조각, 부채, 바둑알 통"""
    top = wood('top', '#c08a55', '#7e4d2a', 'y', .58, 1.1); leg = wood('leg', '#9a6a40', '#5a3820', 'z', .7, 1.2); rail = wood('rail', '#a87546', '#65401f', 'x', .66, 1.1); nail = steel('nail', '#6a625a', 1.2)
    w, d = 2.6, 1.8; n = 15; pw = w / n
    for i in range(n):
        x = -w / 2 + (i + .5) * pw; a = R.uniform(-.008, .008); b = R.uniform(-.006, .006); c = R.uniform(-.004, .007); e0, e1 = R.uniform(-.012, .014), R.uniform(-.012, .014)
        o = box((pw - R.uniform(.006, .013), d + e0 + e1, .028), (x, (e1 - e0) / 2, .43 + c), top, (a, b, R.uniform(-.004, .004)), bev=.006, seg=2)
        for y in (-.72, 0, .72):
            for s in (-1, 1): cyl(.0065, .004, (x + s * pw * .26, y + R.uniform(-.01, .01), .4455 + c), nail, n=8, bev=.001)
    for y in (-d / 2 + .08, 0, d / 2 - .08): box((w - .08, .07, .075), (0, y, .377), rail, bev=.008)
    for x in (-w / 2 + .1, w / 2 - .1): box((.07, d - .1, .075), (x, 0, .305), leg, bev=.008)
    for x in (-w / 2 + .1, 0, w / 2 - .1):
        for y in (-d / 2 + .1, d / 2 - .1): box((.09, .09, .37), (x, y, .185), leg, (0, 0, R.uniform(-.05, .05)), bev=.012)
    # 위에 놓인 것: 부채, 신문지, 옥수수 그릇
    pa = label('paper', 'papers.png', .85, aged=.6); st = wood('stick', '#d8b070', '#a87a40', 'x', .5)
    card(.46, .32, (.72, .42, .452), pa, (-math.pi / 2, 0, .5), (.75, .67, 1, 1), curl=.03, seed=4)
    fan = plastic('fan', '#e86a4a', .5, 3)

    def fanf(u, v):
        r = .16 * math.sqrt(v); a = u * TAU; k = 1 + .05 * math.cos(a * 2); return Vector((-.72 + math.cos(a) * r * k, -.38 + math.sin(a) * r, .458 + .006 * math.sin(a * 3) * v + .004 * math.sin(u * 160) * (v > .05)))
    sheet(fanf, 120, 8, fan, .003); tube([(-.72, -.5, .458), (-.71, -.72, .456)], lambda t: .009 + .003 * t, st, 10)
    bowl = metal('bowl', '#d8c25a', .1, .28, 5, .4, .3)
    lathe([(0, .0), (.07, .0), (.075, .006), (.13, .06), (.142, .085), (.15, .088), (.146, .092), (.136, .086), (.12, .058), (.066, .014), (0, .012)], (-.2, .45, .446), bowl, 36)
    corn = plastic('corn', '#f0c040', .45, 6, .7)
    for i, (x, y, a) in enumerate(((-.23, .43, .4), (-.17, .47, .9), (-.2, .44, 2.2))):
        with rec() as r:
            tube([(-.1, 0, 0), (-.03, 0, .004), (.06, 0, .0), (.105, 0, 0)], lambda t: .026 * math.sin(max(.12, min(1, t * 1.1 + .1)) * math.pi * .55 + .5) , corn, 14, 4)
            for q in range(13):
                for w2 in range(12): ball((.0062, .0058, .0048), (-.085 + q * .0135, math.cos(w2 / 12 * TAU) * .0245 * (1 - abs(q - 5) * .035), math.sin(w2 / 12 * TAU) * .0245 * (1 - abs(q - 5) * .035)), corn, sub=1)
        move(r.o, (x, y, .53 + (i == 2) * .035), (0, .06, a))


def bar_wrap(k, loc, rot=(0, 0, 0), seed=0):
    """하드 봉지. k는 0~2, 긴 쪽이 x, 글씨는 위(+z)를 봄"""
    m = bpy.data.materials.get('bars') or label('bars', 'bars.png', .3, aged=.05, wrinkle=.8); w, h = .152, .061
    M = Matrix.Translation(loc) @ Euler(rot).to_matrix().to_4x4(); out = []
    for side in (-1, 1):
        def f(u, v, side=side):
            x, y = (u - .5) * 2, (v - .5) * 2; e = max(0, 1 - abs(x) ** 7) * max(0, 1 - abs(y) ** 3); n = mnoise.noise(Vector((x * 3 + seed, y * 1.6, side * 3 + seed)))
            return M @ Vector((x * w / 2 + (.0016 * math.sin(v * 70) if abs(x) > .97 else 0), y * h / 2 * (1 - .07 * (1 - abs(x) ** 4)), side * (.0105 * e ** .6 + n * .0042 * e) + (.0012 * math.sin(v * 60) if abs(x) > .92 else 0)))
        o = sheet(f, 20, 9, m, uv=lambda u, v: (u, ((2 - k) + v) / 3)); out.append(o)
        if side < 0: o.data.flip_normals()
    return out


def frost(name='frost', c='#e4eef2', c2='#a9c4d2'):
    g = Graph(name); n = g.noise(9, 6, .65, v=g.warp(.08, 6)); f = g.noise(70, 4, .75); col = g.mix(c, c2, g.step(n, .38, .7) * .8); col = g.mix(col, '#ffffff', g.step(f, .5, .7) * .6)
    return g.done(col, .55 + f * .3, 0, n * .7 + f * .35, .012, .004)


def ice(name, c, c2, w=.5):
    g = Graph(name); n = g.noise(26, 4, .6, v=g.warp(.02, 30)); col = g.mix(c, c2, g.step(n, .5, .64) * w); return g.done(col, .22 + g.noise(160, 3, .7) * .25, 0, n * .4 + g.noise(200, 2) * .3, .0015, 0)


ICE = 3


def icebox():
    """아이스크림 통. 칠 벗겨진 흰 통. 오른쪽 뚜껑만 뒤로 젖혀 열림. 왼쪽은 돌로 눌러 놔서 안 열림"""
    wh = metal('white', '#eceade', .75, .34, 7, 1.4, .85); la = label('ice', 'papers.png', .42, aged=.3); al = steel('al', '#b8bcbc', .15); rb = plastic('rub', '#3a3a38', .7); bl = metal('lid', '#6fb2cc', .35, .3, 9); fr = frost(); pl = plastic('lin', '#dfe3e0', .45, 3)
    w, d, h = 1.16, .68, .82; X0, X1, Y, Z0 = .035, .52, .28, .48
    hole = lambda o: cut(o, [box((X1 - X0, Y * 2, .8), ((X0 + X1) / 2, 0, Z0 + .4), None, bev=0)])
    hole(box((w, d, h - .1), (0, 0, .1 + (h - .1) / 2), wh, bev=.045, seg=4)); box((w - .1, d - .1, .1), (0, .01, .06), rb, bev=.01)
    hole(box((w + .012, d + .012, .035), (0, 0, h - .02), al, bev=.01, seg=2)); hole(box((w - .06, d - .06, .02), (0, 0, h + .004), rb, bev=.004))
    # 속. 벽에 성에가 두껍게 낌
    def wall(p, eu, ev, nu, nv, q):
        n = Vector(eu).cross(Vector(ev)).normalized()

        def f(u, v):
            c = Vector(p) + Vector(eu) * u + Vector(ev) * v; k = math.sin(min(1, u * 9, (1 - u) * 9) * math.pi / 2)
            return c + n * (.004 + k * (.012 * max(0, mnoise.noise(c * 9 + Vector((q, 0, 0))) + .35) + .020 * max(0, v - .55) * (1 - v) * 4 * (1 + mnoise.noise(c * 24)))) * (1 if v < .97 else 0)
        sheet(f, nu, nv, fr)
    D = h - .012 - Z0; W = X1 - X0
    wall((X1, -Y, Z0), (-W, 0, 0), (0, 0, D), 60, 40, 1); wall((X0, Y, Z0), (W, 0, 0), (0, 0, D), 60, 40, 2); wall((X0, -Y, Z0), (0, 2 * Y, 0), (0, 0, D), 60, 40, 3); wall((X1, Y, Z0), (0, -2 * Y, 0), (0, 0, D), 60, 40, 4)
    box((W, 2 * Y, .01), ((X0 + X1) / 2, 0, Z0 + .004), fr, bev=0)
    cw = W / ICE; cx = [X0 + cw * (i + .5) for i in range(ICE)]
    for i in range(1, ICE): box((.005, Y * 2 - .02, .20), (X0 + cw * i, 0, Z0 + .10), pl, bev=.002)
    for k in range(ICE):
        for lay in range(3):
            for r in range(8):
                y = -.232 + r * .0655
                if lay == 2 and R.random() < (.55 if r < 3 else .15): continue
                bar_wrap(k, (cx[k] + R.uniform(-.003, .003), y + R.uniform(-.008, .008), .575 + lay * .021 + R.uniform(-.003, .003)), (R.uniform(-.28, .28), R.uniform(-.05, .05), R.uniform(-.10, .10)), R.random() * 50)
        part(f'bar{k}', bar_wrap(k, (cx[k], -.075, .668), (.16, 0, (.07, -.05, .09)[k]), 60 + k), (cx[k], -.075, .668))
    # 뚜껑
    z = h + .032
    box((w / 2 - .02, d - .09, .032), (-(w / 4 - .008), 0, z), bl, bev=.012, seg=3); box((.14, .035, .03), (-.16, -.2, z + .025), al, bev=.012, seg=3)
    lx = w / 4 - .008; hinge = (lx, (d - .09) / 2, z)
    with rec() as r: box((w / 2 - .02, d - .09, .032), (lx, 0, z), bl, bev=.012, seg=3); box((.14, .035, .03), (lx, -.235, z + .025), al, bev=.012, seg=3); box((W - .02, Y * 2 - .03, .012), (lx, 0, z - .019), pl, bev=.005, seg=2)
    part('lid', r.o, hinge, (0, 0, 1.6))
    for s in (-1, 1): cyl(.012, .07, (lx + s * .19, (d - .09) / 2 + .012, z), al, (0, math.pi / 2, 0), n=14)
    card(.98, .325, (0, -d / 2 - .0025, .47), la, uv=(0, 0, .5, .332), bend=.0, nu=8, nv=4); card(.34, .225, (w / 2 + .003, .02, .52), la, (0, 0, math.pi / 2), (.5, 0, .75, .332))
    for i in range(7): box((.2, .006, .008), (-.38, -d / 2 - .002, .14 + i * .016), rb, bev=.002)
    for x in (-w / 2 + .08, w / 2 - .08):
        for y in (-d / 2 + .08, d / 2 - .08): cyl(.026, .05, (x, y, .026), rb, (math.pi / 2, 0, 0), n=16)
    cord = plastic('cord', '#2a2826', .6); tube([(w / 2 - .1, d / 2, .16), (w / 2 + .04, d / 2 + .03, .03), (w / 2 + .1, d / 2 - .1, .012), (w / 2 + .05, d / 2 + .02, .01)], .009, cord, 8, 8)
    # 위에 올려 둔 돌멩이랑 손글씨
    ball((.07, .05, .035), (-.4, .12, h + .082), concrete('stone', '#8f887c', '#5f5a52', 7), sub=3, f=lambda c: c * (1 + .14 * mnoise.noise(c * 22))); card(.3, .2, (-.36, .08, h + .053), la, (-math.pi / 2, 0, .12), (.5, .335, .75, .667), curl=.012, seed=2)
    # 껍질 깐 하드. 통 안에 숨겨 두고 꺼낼 때 손에 붙임. 기준점은 얼음 밑동
    at = Vector((.28, 0, .53)); off = Vector((0, 0, 0)); K = 1.2; st = wood('stk', '#e6c48c', '#c89a5a', 'z', .6, .3)
    with rec() as r: box((.0125 * K, .004 * K, .092 * K), at + Vector((0, 0, -.026 * K)), st, bev=.0018, seg=2)
    part('stick', r.o, at, (1.6, 0, 0))
    for k, (c, c2, q) in enumerate((('#8fd0f2', '#e4f6ff', .7), ('#6cbf5c', '#b8e49a', .5), ('#ff8fb0', '#fff0f4', .9))):
        with rec() as r: o = lathe([(0, 0), (.017, 0), (.0225, .005), (.0235, .02), (.0235, .064), (.021, .077), (.0135, .0855), (0, .0885)], (0, 0, 0), ice(f'ice{k}', c, c2, q), 28); o.data.transform(Matrix.Translation(at) @ Matrix.Diagonal((K, K * .5, K, 1)))
        part(f'pop{k}', r.o, at, (1.9 + k * .3, 0, 0))


def stand():
    """과자 진열대. 3단 나무 선반에 봉지가 비스듬히 꽂혀 있고 위에 줄로도 매달림"""
    wd = wood('st', '#a8703f', '#5f3a1f', 'x', .62, 1.1, '#3f7f8a', 2); wl = wood('sl', '#a8703f', '#5f3a1f', 'z', .62, 1.1, '#3f7f8a', 5); pa = label('tag', 'tags.png', .8, aged=.4); wi = steel('wi', '#9a9a94', .5)
    w = 1.16
    for s in (-1, 1): box((.035, .62, .05), (s * (w / 2), -.02, .06), wl, bev=.006); box((.035, .05, 1.42), (s * (w / 2), .26, .71), wl, bev=.007); box((.035, .05, .46), (s * (w / 2), -.3, .24), wl, bev=.007); tube([(s * w / 2, -.3, .46), (s * w / 2, .25, 1.4)], .017, wl, 8)
    for i, (y, z) in enumerate(((-.17, .2), (-.02, .55), (.12, .90))):
        box((w, .28, .02), (0, y, z), wd, (.18, 0, 0), bev=.004); box((w, .016, .075), (0, y - .145, z + .012), wd, bev=.004); box((w, .014, .12), (0, y + .135, z + .1), wd, bev=.004)
        for c in range(5):
            k = [0, 3, 2, 4, 1][c] if i == 0 else [5, 1, 0, 2, 4][c] if i == 1 else [2, 4, 3, 5, 0][c]
            for q in range(3): bag(k, (-w / 2 + .125 + c * .227 + R.uniform(-.008, .008), y - .085 + q * .075, z + .165 + q * .012), (-.24 + R.uniform(-.07, .07), R.uniform(-.09, .09), R.uniform(-.12, .12)), 1.0, R.random() * 50, R.uniform(.8, 1.1))
        for c in range(5): card(.075, .042, (-w / 2 + .125 + c * .227, y - .157, z + .018), pa, (0, R.uniform(-.06, .06), 0), (lambda q: (q / 4, 0, q / 4 + .25, 1))(R.randrange(4)), nu=2, nv=2)
    box((w + .04, .05, .035), (0, .26, 1.42), wd, bev=.006)
    tube([(-w / 2, .22, 1.38), (0, .21, 1.35), (w / 2, .22, 1.38)], .004, wi, 6, 8)
    for c in range(4):
        x = -w / 2 + .16 + c * .28; tube([(x, .212, 1.357), (x, .208, 1.33)], .003, wi, 5); box((.014, .02, .034), (x, .208, 1.325), wd, bev=.003); bag([1, 0, 5, 3][c], (x, .205, 1.20), (0, R.uniform(-.1, .1), R.uniform(-.3, .3)), .92, c * 7.7)


def bottles():
    """사이다 상자. 두 짝을 쌓고 빈 병이 꽂혀 있음"""
    rd = plastic('red', '#c23a2a', .46, 2, .8); gl = plastic('green', '#2f7a4a', .12, 5, .35); cap = metal('cap', '#e8c050', .8, .35, 3); la = label('bl', 'papers.png', .6, aged=.3)
    w, d, h = .52, .38, .27
    for k in range(2):
        with rec() as r:
            for s in (-1, 1):
                for zz, hh in ((.05, .1), (.235, .07)): box((w, .016, hh), (0, s * d / 2, zz), rd, bev=.004); box((.016, d, hh), (s * w / 2, 0, zz), rd, bev=.004)
                for i in range(4): box((.02, .018, h), (-w / 2 + .01 + i * (w - .02) / 3, s * d / 2, h / 2), rd, bev=.004)
                box((.018, .05, h), (s * w / 2, -.14, h / 2), rd, bev=.004); box((.018, .05, h), (s * w / 2, .14, h / 2), rd, bev=.004)
            box((w, d, .012), (0, 0, .012), rd, bev=.003)
            for i in range(1, 4): box((.007, d, .15), (-w / 2 + i * w / 4, 0, .09), rd, bev=.002)
            for i in range(1, 3): box((w, .007, .15), (0, -d / 2 + i * d / 3, .09), rd, bev=.002)
            for i in range(4):
                for j in range(3):
                    if k == 1 and (i, j) in ((1, 0), (3, 1), (0, 2)): continue
                    x, y = -w / 2 + (i + .5) * w / 4 + R.uniform(-.006, .006), -d / 2 + (j + .5) * d / 3 + R.uniform(-.006, .006); a = (R.uniform(-.05, .05), R.uniform(-.05, .05), 0)
                    lathe([(0, .002), (.03, 0), (.033, .004), (.034, .1), (.034, .155), (.031, .185), (.017, .225), (.0125, .25), (.012, .285), (.0145, .288), (.0145, .298), (.012, .3), (.0085, .298), (.0085, .27), (0, .27)], (x, y, .02), gl, 20, a)
                    if R.random() < .55: cyl(.0165, .009, (x + a[1] * .3, y - a[0] * .3, .322), cap, a, n=18, bev=.002)
        move(r.o, (R.uniform(-.015, .015), R.uniform(-.015, .015), k * h + .002), (0, 0, R.uniform(-.06, .06)))


def tv():
    """나무 상자 테레비. 다리 달린 장 위에"""
    wd = wood('tvw', '#8a5530', '#4a2a16', 'x', .38, .7); sc = plastic('scr', '#20282a', .1, 2, .5); bk = plastic('tvb', '#2c2a28', .5); al = steel('tva', '#b8b4a4', .3); kn = plastic('knob', '#d8ceb4', .4); cb = wood('cab', '#7a4c2c', '#40240f', 'x', .55, 1.1, None, 7); cz = wood('cabz', '#7a4c2c', '#40240f', 'z', .55, 1.1, None, 8)
    box((.92, .5, .5), (0, 0, .33), cb, bev=.014, seg=3); box((.42, .014, .4), (-.215, -.252, .33), cb, bev=.006); box((.42, .014, .4), (.215, -.252, .33), cb, bev=.006)
    for x in (-.03, .03): cyl(.013, .02, (x, -.267, .34), al, (math.pi / 2, 0, 0), n=14)
    for x in (-.4, .4):
        for y in (-.18, .18): box((.055, .055, .1), (x, y, .05), cz, bev=.008)
    z = .585
    box((.74, .46, .54), (0, .01, z + .27), wd, bev=.022, seg=3); box((.70, .02, .5), (0, -.222, z + .27), bk, bev=.012)

    def scr(u, v):
        x, y = (u - .5) * 2, (v - .5) * 2; k = 1 - .05 * (y * y); q = 1 - .05 * (x * x); return Vector((-.095 + x * .225 * k, -.236 - .022 * (1 - x * x) * (1 - y * y) ** .8 - .002, z + .27 + y * .178 * q))
    sheet(scr, 20, 16, sc); tube([(-.095 + math.copysign(abs(math.cos(a)) ** .35, math.cos(a)) * .235, -.235, z + .27 + math.copysign(abs(math.sin(a)) ** .35, math.sin(a)) * .188) for a in [i / 48 * TAU for i in range(49)]], .013, al, 8)
    for i, (r2, zz) in enumerate(((.045, .42), (.045, .30))):
        cyl(r2, .014, (.24, -.238, z + zz), al, (math.pi / 2, 0, 0), n=28); cyl(r2 * .62, .04, (.24, -.255, z + zz), kn, (math.pi / 2, 0, 0), n=20); box((.008, .012, r2), (.24, -.279, z + zz + .008), bk, bev=.002)
    for i in range(9): box((.12, .008, .005), (.24, -.234, z + .07 + i * .015), al, bev=.001)
    for s in (-1, 1): tube([(s * .02, .05, z + .55), (s * .26, .1, z + .98)], lambda t: .0055 - .002 * t, al, 8); ball(.008, (s * .26, .1, z + .98), al, sub=2)
    lathe([(0, .035), (.03, .034), (.055, .02), (.06, 0), (0, 0)], (0, .05, z + .54), bk, 24)
    # 위에 덮은 뜨개 레이스
    lace = plastic('lace', '#f0e8d4', .95, 8, .6)

    def lc(u, v):
        x, y = (u - .5) * .56, (v - .5) * .56; e = max(0, -y - .20); hole = .004 * math.sin(u * 95) * math.sin(v * 95); return Vector((x, -.02 + y + e * .8, z + .548 + hole - e * 1.6 - max(0, abs(x) - .5)))
    sheet(lc, 60, 60, lace, .002)


def arcade():
    """오락기. 문방구 앞에 있던 앉은뱅이 말고 서서 하는 것"""
    rd = metal('ar', '#c8382a', .55, .36, 4, 1, .8); bk = plastic('ab', '#1c1c20', .42); al = steel('aa', '#b4b6b2', .35); la = label('as', 'arcade.png', .2, aged=.08); yl = plastic('ay', '#e8b830', .3); re = plastic('are', '#d8301e', .22); cr = metal('ac', '#ece2c4', .5, .4, 9)
    P = [(-.31, 0), (.31, 0), (.31, 1.74), (-.10, 1.74), (-.23, 1.60), (-.13, 1.50), (-.02, 1.02), (-.36, .93), (-.36, .80), (-.27, .72), (-.27, 0)]
    for s in (-1, 1):   # 옆판
        vs = [(s * .39 + q, y, z) for q in (-.012, .012) for y, z in P]; n = len(P)
        o = obj('sd', vs, [tuple(range(n))[::-1], tuple(range(n, 2 * n))] + [(i, (i + 1) % n, (i + 1) % n + n, i + n) for i in range(n)], rd); md = o.modifiers.new('b', 'BEVEL'); md.width = .005; md.segments = 2; apply(o)
        tube([(s * .39, y - (.006 if y < 0 else 0), z) for y, z in P[3:11]], .015, bk, 8)
    box((.76, .5, .75), (0, .04, .38), rd, bev=.006); box((.76, .32, .78), (0, .14, 1.36), rd, bev=.006); box((.76, .3, .1), (0, -.2, .82), cr, (-.12, 0, 0), bev=.008)
    M = Euler((-.22, 0, 0))
    box((.74, .03, .56), (0, -.035, 1.26), bk, (-.22, 0, 0), bev=.008)

    def scr(u, v):
        x, y = (u - .5) * 2, (v - .5) * 2; p = Vector((x * .27, -.026 - .014 * (1 - x * x) * (1 - y * y), y * .215)); p.rotate(M); return p + Vector((0, -.035, 1.265))
    # 화면은 따로. 게임이 그림을 그려 넣음
    o = sheet(scr, 16, 14, bpy.data.materials.new('screen'), uv=lambda u, v: (u, v)); o.name = o.data.name = 'screen'; ALONE.append(o); card(.74, .19, (0, -.175, 1.655), la, (-.72 + 1.57 - 1.57, 0, 0), (0, 0, 1, .25), nu=8, nv=3)
    box((.76, .03, .2), (0, -.155, 1.655), bk, (-.72, 0, 0), bev=.006)
    box((.76, .02, .16), (0, -.078, .93), bk, bev=.004); box((.76, .3, .26), (0, .15, .86), rd, bev=.004)   # 조종판 뒤로 뒤가 비치지 않게
    # 조종판
    for x in (-.2,): 
        cyl(.03, .012, (x, -.22, .885), bk, (-.12, 0, 0))
        with rec() as r: cyl(.007, .09, (x, -.22, .925), al, n=10); ball(.026, (x, -.22, .975), re, sub=3)
        part('stick', r.o, (x, -.22, .886))
    for i, x in enumerate((.04, .13, .22)): 
        cyl(.026, .012, (x, -.22 - i * .012, .887), bk, (-.12, 0, 0))
        with rec() as r: cyl(.019, .02, (x, -.221 - i * .012, .895), (yl, re, yl)[i], (-.12, 0, 0), bev=.005)
        part(f'btn{i}', r.o, (x, -.221 - i * .012, .895))
    box((.3, .02, .34), (0, -.225, .36), al, bev=.008); box((.05, .016, .07), (-.07, -.24, .44), bk, bev=.004); box((.006, .02, .035), (-.07, -.247, .445), al, bev=.001); cyl(.011, .014, (.06, -.238, .43), al, (math.pi / 2, 0, 0), n=14); card(.12, .06, (.06, -.2365, .3), la, uv=(.2, .85, .8, .93), nu=2, nv=2)
    for i in range(6): box((.2, .008, .007), (0, -.236, .22 + i * .016), bk, bev=.001)


def stool():
    te = plastic('te', '#4a9a94', .4, 2, .9); st = steel('stl', '#8a8e8e', .9)
    lathe([(0, .335), (.12, .336), (.155, .33), (.165, .318), (.166, .3), (.155, .292), (.14, .296), (0, .3)], (0, 0, 0), te, 40)
    for i in range(4):
        a = i * TAU / 4 + .785; c, s = math.cos(a), math.sin(a); tube([(c * .11, s * .11, .3), (c * .13, s * .13, .15), (c * .165, s * .165, .012)], .011, st, 10, 5); cyl(.016, .02, (c * .166, s * .166, .01), plastic('ru', '#2a2826', .7), n=12)
    tube([(math.cos(a) * .133, math.sin(a) * .133, .13) for a in [i / 28 * TAU for i in range(29)]], .007, st, 8)


def jars():
    """장독 다섯. 뚜껑 위에 돌"""
    for i, (x, y, r, h) in enumerate(((-.52, .2, .3, .64), (.12, .3, .36, .80), (.66, -.1, .24, .47), (-.12, -.34, .21, .40), (-.66, -.38, .17, .30))):
        g = glaze(f'j{i}', '#74402a' if i % 2 else '#5f3420', '#33170d', i * 3)
        P = [(0, 0), (.56, 0), (.60, .02), (.78, .2), (.96, .42), (1.0, .56), (.95, .74), (.80, .88), (.73, .93), (.74, .955), (.80, .97), (.80, 1.0), (.72, 1.0)]
        lathe([(a * r, b * h) for a, b in P], (x, y, 0), g, 48, wob=.03, seed=i)
        L = [(.0, 1.10), (.10, 1.105), (.14, 1.09), (.15, 1.065), (.50, 1.05), (.84, 1.01), (.90, .985), (.88, .965), (.70, .975)]
        lathe([(a * r, b * h) for a, b in L], (x, y, .002), g, 48, wob=.03, seed=i + 9)
        for q in (.5, .62): tube([(x + math.cos(a) * r * (1.0 if q < .6 else .985) * 1.003, y + math.sin(a) * r * (1.0 if q < .6 else .985) * 1.003, h * q + .006 * math.sin(a * 5)) for a in [k / 48 * TAU for k in range(49)]], .006, g, 6)
    ball((.09, .07, .045), (.12, .3, .92), concrete('jst', '#8f887c', '#5a554c', 2), sub=3, f=lambda c: c * (1 + .16 * mnoise.noise(c * 16)))


def tank():
    """옥상 노란 물탱크"""
    y = plastic('ty', '#e3a51e', .42, 3, .9); st = steel('ts', rust=1.2); r = .68
    P = [(0, .28), (r * .92, .28), (r, .33)] + [(r * (1 + .018 * (1 if (k % 4) in (1, 2) else 0)), .36 + k * .055) for k in range(20)] + [(r * .97, 1.47), (r * .8, 1.60), (r * .5, 1.70), (.27, 1.735), (.25, 1.74), (.25, 1.80), (.27, 1.81), (.27, 1.84), (.24, 1.87), (0, 1.88)]
    lathe(P, (0, 0, 0), y, 56)
    for i in range(4):
        a = i * TAU / 4 + .785; tube([(math.cos(a) * r * .8, math.sin(a) * r * .8, .28), (math.cos(a) * r * .86, math.sin(a) * r * .86, 0)], .028, st, 10); a2 = a + TAU / 4; tube([(math.cos(a) * r * .84, math.sin(a) * r * .84, .1), (math.cos(a2) * r * .81, math.sin(a2) * r * .81, .24)], .010, st, 8)
    tube([(math.cos(a) * r * .82, math.sin(a) * r * .82, .275) for a in [k / 32 * TAU for k in range(33)]], .022, st, 8)
    tube([(r * .97, 0, .45), (r + .12, 0, .45), (r + .16, 0, .38), (r + .16, 0, .02)], .026, metal('tp', '#2f3a34', .5, .5), 12, 5)


def pots():
    """화분 셋. 난초, 대파 심은 스티로폼, 고추"""
    so = soil(); lf = leaf('lf', '#4f8a34', '#94bc50'); gr = leaf('gr', '#3f7a3a', '#7ab04a')
    lathe([(0, 0), (.115, 0), (.12, .01), (.15, .2), (.155, .22), (.175, .225), (.178, .262), (.16, .265), (.15, .23), (0, .22)], (0, 0, 0), glaze('pb', '#33688a', '#1c3a52', 4), 36); lathe([(0, .235), (.1, .238), (.15, .225)], (0, 0, 0), so, 24)
    for i in range(17):
        a = i * 2.4; L = R.uniform(.26, .5); t0 = R.uniform(.25, .6); w = R.uniform(.012, .02)

        def f(u, v, a=a, L=L, t0=t0, w=w):
            r = .02 + v * L * t0; z = .23 + L * (v * 1.25 - v * v * (.55 + t0)); s = (u - .5) * 2 * w * math.sin(max(.08, 1 - v) ** .6 * math.pi * .5); return Vector((math.cos(a) * r - math.sin(a) * s, math.sin(a) * r + math.cos(a) * s, z - abs(u - .5) * .006))
        sheet(f, 4, 12, lf)


def scallion():
    """스티로폼 상자에 심은 대파"""
    fo = concrete('foam', '#ece9df', '#cfcabc', 8, .5); so = soil(); gr = leaf('gr', '#3f8a42', '#8abf5a'); wh = plastic('wh', '#e8ecd8', .4)
    w, d, h = .72, .42, .26
    for s in (-1, 1): box((w, .035, h), (0, s * (d / 2 - .017), h / 2), fo, bev=.012, seg=3); box((.035, d, h), (s * (w / 2 - .017), 0, h / 2), fo, bev=.012, seg=3)
    sheet(lambda u, v: Vector(((u - .5) * (w - .05), (v - .5) * (d - .05), h - .05 + .018 * mnoise.noise(Vector((u * 9, v * 6, 1))))), 30, 20, so)
    for i in range(7):
        for j in range(3):
            x, y = -w / 2 + .1 + i * .087 + R.uniform(-.015, .015), -.11 + j * .11 + R.uniform(-.015, .015); a, b = R.uniform(-.07, .07), R.uniform(-.07, .07); H = R.uniform(.24, .4)
            tube([(x, y, h - .06), (x + a * .1, y + b * .1, h + .05)], .008, wh, 8)
            for q in range(3): dx, dy = R.uniform(-.1, .1), R.uniform(-.1, .1); tube([(x + a * .1, y + b * .1, h + .045), (x + a * .3 + dx * .3, y + b * .3 + dy * .3, h + H * .55), (x + a + dx, y + b + dy, h + H * R.uniform(.75, 1))], lambda t: .0075 * (1 - t ** 3 * .85), gr, 7, 5)


def pole():
    """전봇대. 전단지, 발판, 변압기, 가로등"""
    co = concrete('po', '#a9a294', '#7d776a', 6, .9); st = steel('ps', rust=1.0); tr = metal('tr', '#8a9490', .7, .5, 2); pa = label('pp', 'papers.png', .85, aged=.7); po = glaze('ins', '#5a4a3a', '#2f241a'); wd = wood('pw', '#7a6a55', '#4a3d2e', 'x', .8, 1.3); lm = metal('lm', '#2f4a42', .7, .4, 5); blk = plastic('pbk', '#22201e', .6)
    lathe([(0, 0), (.165, 0)] + [(.165 - .055 * k / 14, k / 14 * 6.3) for k in range(15)] + [(.09, 6.32), (0, 6.33)], (0, 0, 0), co, 28)
    for z in (1.9, 4.05, 4.5, 5.2, 5.6): r = .165 - .055 * z / 6.3 + .004; lathe([(r, -.02), (r + .005, -.018), (r + .005, .018), (r, .02)], (0, 0, z), st, 28)
    for i in range(9): z = 1.8 + i * .32; s = 1 if i % 2 else -1; tube([(s * .1, 0, z), (s * .29, 0, z), (s * .29, 0, z + .025)], .010, st, 8)
    for z, w in ((5.6, 2.0), (5.15, 1.5)):
        box((w, .09, .09), (0, -.12, z), wd, bev=.01)
        for s in (-1, 1): tube([(s * w * .28, -.12, z - .04), (0, -.13, z - .34)], .012, st, 8)
        for x in (-w / 2 + .1, -w / 5, w / 5, w / 2 - .1): lathe([(0, 0), (.03, 0), (.045, .03), (.03, .05), (.05, .075), (.034, .1), (.044, .125), (.03, .16), (0, .165)], (x, -.12, z + .045), po, 18)
    lathe([(0, 0), (.17, 0), (.19, .02), (.19, .52), (.2, .53), (.2, .56), (.16, .6), (0, .62)], (.36, 0, 4.0), tr, 32)
    for i in range(10): a = i / 10 * TAU; box((.012, .04, .4), (.36 + math.cos(a) * .2, math.sin(a) * .2, 4.27), tr, (0, 0, a + math.pi / 2), bev=.003)
    for x in (.29, .43): lathe([(0, 0), (.025, 0), (.035, .03), (.022, .05), (.033, .08), (0, .11)], (x, 0, 4.61), po, 14)
    tube([(.29, 0, 4.72), (.2, -.05, 5.0), (.3, -.12, 5.32)], .008, blk, 6, 8); tube([(.43, 0, 4.72), (.6, -.06, 5.0), (.5, -.12, 5.32)], .008, blk, 6, 8)
    # 가로등: 앞쪽(-y)
    tube([(0, -.13, 3.6), (0, -.3, 3.86), (0, -.7, 3.92), (0, -.95, 3.80)], .022, lm, 12, 8); lathe([(.03, .10), (.05, .09), (.07, .05), (.2, -.03), (.21, -.045), (.19, -.04), (.06, .035), (0, .04)], (0, -.97, 3.74), lm, 32); ball((.055, .055, .07), (0, -.97, 3.71), glow('pbulb', '#fff0c8'), sub=3)
    # 감긴 전단지
    for i, (a, z, uv, w, h) in enumerate(((-1.57, 1.42, (.75, .667, 1, 1), .34, .24), (-1.30, 1.12, (.75, .334, 1, .665), .3, .21), (-2.35, 1.5, (0, .335, .25, 1), .26, .36), (-.5, 1.3, (.5, .667, .75, 1), .28, .19))):
        r = .165 - .055 * z / 6.3 + .003 + i * .0008

        def f(u, v, a=a, z=z, w=w, h=h, r=r, i=i):
            t = a + (u - .5) * w / r; k = r + max(0, v - .75) ** 2 * .3 * (u if i % 2 else 1 - u); return Vector((math.cos(t) * k, math.sin(t) * k, z + (v - .5) * h + .01 * (u - .5)))
        sheet(f, 14, 8, pa, uv=lambda u, v, q=uv: (q[0] + (q[2] - q[0]) * u, q[1] + (q[3] - q[1]) * v))


def bulbs(): pass


def posters():
    """옆벽 포스터와 앞벽 손글씨. 자리는 벽 기준 그대로"""
    m = label('pos', 'papers.png', .8, aged=.55, wrinkle=.5)
    X = 3.75 + .006
    card(.8, 1.0, (X, 2.5, 1.5), m, (0, .012, math.pi / 2), (0, .334, .25, 1), curl=.03, nu=14, nv=16, seed=1); card(.8, 1.0, (X, 3.62, 1.47), m, (0, -.02, math.pi / 2), (.25, .334, .5, 1), curl=.045, nu=14, nv=16, seed=5)
    card(.44, .29, (1.22, -.012, 1.55), m, (0, .03, 0), (.5, .667, .75, 1), curl=.03, nu=8, nv=8, seed=2); card(.42, .28, (-1.24, -.012, 1.62), m, (0, -.04, 0), (.5, .334, .75, .665), curl=.03, nu=8, nv=8, seed=3)


def shelf():
    """가게 안 선반. 봉지, 상자, 병이 꽉 참. 뒷벽에 붙임"""
    wd = wood('sh', '#9a6a40', '#5a361c', 'x', .7, .8, None, 3); wz = wood('shz', '#9a6a40', '#5a361c', 'z', .7, .8, None, 4); la = label('box', 'papers.png', .8, aged=.25); gl = plastic('sgr', '#2f7a4a', .14, 5, .3); cd = concrete('cd', '#b98d58', '#94693c', 4, .3); tn = metal('tin', '#d8b04a', .3, .3, 2)
    w = 5.6
    for i in range(5): box((.04, .4, 2.2), (-w / 2 + i * w / 4, 0, 1.1), wz, bev=.004)
    for k in range(5):
        z = .12 + k * .46; box((w, .42, .03), (0, 0, z), wd, bev=.004); x = -w / 2 + .15
        while x < w / 2 - .15:
            t = R.random()
            if t < .55: bag(R.randrange(6), (x, -.1 + R.uniform(-.02, .02), z + .145), (-.12 + R.uniform(-.08, .08), R.uniform(-.1, .1), R.uniform(-.2, .2)), .95, R.random() * 40); bag(R.randrange(6), (x + .02, .0, z + .15), (-.1, 0, R.uniform(-.2, .2)), .95, R.random() * 40); x += .2
            elif t < .72:
                for q in range(R.randrange(1, 3)): box((.3, .24, .16), (x + .06, -.05, z + .1 + q * .162), cd, (0, 0, R.uniform(-.06, .06)), bev=.004); card(.26, .13, (x + .06, -.175, z + .1 + q * .162), la, (0, 0, 0), (.75, 0, 1, .33), nu=2, nv=2)
                x += .36
            elif t < .88:
                for q in range(3): lathe([(0, 0), (.032, 0), (.034, .01), (.034, .15), (.018, .22), (.013, .29), (0, .29)], (x + q * .075 - .03, -.1 + (q % 2) * .06, z + .015), gl, 14)
                x += .26
            else:
                for q in range(2): cyl(.05, .13, (x + q * .11, -.08, z + .082), tn, n=20, bev=.004); cyl(.05, .13, (x + q * .11, -.08, z + .214), tn, n=20, bev=.004)
                x += .26


def cloth(name, c, seed=0, weave=1.0, wear=1.0):
    """가방 천. 올이 보이고 모서리가 닳음"""
    g = Graph(name); x, y, z = g.xyz(); v = g.sc((1, 1, 1), off=(seed, 0, 0)); mid = g.noise(9, 5, .6, v=v); col = g.mix(c, g.mix(c, '#ffffff', .30), g.step(mid, .46, .74) * .5); col = g.mix(col, g.mix(c, '#120c10', .5), g.step(mid, .46, .28) * .4)
    col = g.mix(col, g.mix(c, '#fff4e0', .55), g.edge(.008, 40, .46, .68) * .55 * wear); col = g.mix(col, '#6a5638', g.step(z + (g.noise(12, 4) - .5) * .08, .05, .0) * .45); col = g.mix(col, '#1c1418', g.step(g.dirt(.05), .32, .95) * .6)
    fo = g.noise(7, 4, .55, v=g.warp(.10, 6, v=v)); return g.done(col, .82, 0, g.noise(700, 2) * .12 * weave + fo * .9, .010, .004)


def sack(prof, mat, nu=48, nv=36, k=3.2, seed=0, slump=.0, loc=(0, 0, 0), rot=(0, 0, 0)):
    """물건 든 자루. prof는 (높이, 반폭, 반두께)"""
    from doll import mono, fold
    M = Matrix.Translation(loc) @ Euler(rot).to_matrix().to_4x4(); z0, z1 = prof[0][0], prof[-1][0]

    def f(u, v):
        z = z0 + (z1 - z0) * v; w, d = mono(prof, z); a = u * TAU; c, s = math.sin(a), -math.cos(a); q = (abs(c) ** k + abs(s) ** k) ** (-1 / k); n = mnoise.noise(Vector((c * 1.6 + seed, s * 1.6, z * 9))); r = 1 + n * .05; p = Vector((c * q * w * r, s * q * d * r, z)); p += Vector((c, s, 0)) * fold(p, .006, 1.4, seed) * min(1, min(v, 1 - v) * 8); p.y += slump * v * v; return M @ p
    o = sheet(lambda u, v: f(u % 1, v), nu, nv, mat); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if e.is_boundary], sides=0); bm.to_mesh(o.data); bm.free(); o.data.shade_smooth(); return M


def gabang():
    """딱지 친다고 던져 놓은 책가방 둘이랑 신발주머니"""
    yl = plastic('buck', '#e8e2d2', .4, 2); zp = steel('zip', '#b9b4a6', .2)

    def pack(c, c2, loc, rot, seed):
        m, m2 = cloth('b%d' % seed, c, seed), cloth('p%d' % seed, c2, seed + 3); L = Matrix.Translation(loc) @ Euler(rot).to_matrix().to_4x4()
        P = [(0, .135, .070), (.02, .150, .085), (.10, .154, .092), (.24, .150, .086), (.33, .132, .070), (.375, .100, .046), (.390, .060, .024)]; sack(P, m, seed=seed, loc=loc, rot=rot)
        q = Matrix.Translation(L @ Vector((0, -.088, .02))) @ Euler(rot).to_matrix().to_4x4(); sack([(0, .110, .026), (.015, .122, .036), (.09, .124, .040), (.155, .116, .034), (.175, .096, .018)], m2, 40, 20, seed=seed + 1, loc=q.translation, rot=rot)
        from doll import mono
        tube([L @ Vector((math.sin(a) * (mono(P, z)[0] + .003), -.030, z)) for a, z in [(-1.2, .10), (-1.2, .20), (-1.2, .30), (-1.1, .345), (-.80, .376), (0, .392), (.80, .376), (1.1, .345), (1.2, .30), (1.2, .20), (1.2, .10)]], .0045, zp, 6, 5)
        for s in (-1, 1): tube([L @ Vector(p) for p in ((s * .055, .075, .355), (s * .070, .135, .30), (s * .085, .150, .19), (s * .100, .115, .07), (s * .105, .070, .025))], .021, m2, 8, 8, True, .22)
        tube([L @ Vector(p) for p in ((-.035, .030, .378), (-.030, .032, .425), (.030, .032, .425), (.035, .030, .378))], .0075, m2, 8, 6); box((.030, .008, .042), tuple(L @ Vector((.085, -.128, .09))), yl, rot, bev=.003); return L
    pack('#2f63b0', '#d9b13c', (-.02, .0, .012), (-.16, .05, .35), 1)
    L = pack('#c23a34', '#3a3a48', (.33, .10, .085), (1.36, .06, -.55), 5)
    # 신발주머니. 끈으로 조인 천 자루, 옆으로 쓰러짐
    b = cloth('shoe', '#3f9a68', 9); st = cloth('cord', '#efe6d0', 11); S0 = (-.36, -.16, .070); R0 = (1.45, .10, .9); M = sack([(0, .070, .045), (.02, .095, .062), (.10, .104, .068), (.19, .092, .058), (.235, .050, .036), (.250, .030, .024), (.275, .052, .044), (.290, .060, .050)], b, seed=8, loc=S0, rot=R0, k=2.4)
    tube([M @ Vector((math.cos(a) * .034, math.sin(a) * .028, .251)) for a in [i / 16 * TAU for i in range(17)]], .0045, st, 6); tube([M @ Vector((.034, 0, .251))] + [(lambda o: Vector((o.x + a, o.y + b, h)))(M @ Vector((0, 0, .27))) for a, b, h in ((.05, -.02, .03), (.10, -.07, .006), (.06, -.13, .006), (-.02, -.12, .006), (-.05, -.07, .006))], .0045, st, 6, 8)


def daeya():
    """물 받아 둔 빨간 고무 대야"""
    m = plastic('daeya', '#a8402c', .55, 4); w = plastic('water', '#5d7f86', .04, 6)
    lathe([(0, 0), (.118, 0), (.124, .004), (.150, .070), (.163, .104), (.176, .108), (.180, .114), (.176, .119), (.160, .116), (.154, .108), (.142, .070), (.117, .010), (0, .008)], (0, 0, 0), m, 48, wob=.004, seed=3)
    for z in (.045, .078): lathe([(.137 + z * .10, z - .003), (.145 + z * .12, z), (.137 + z * .10, z + .003)], (0, 0, 0), m, 48)
    lathe([(0, .0735), (.05, .0742), (.09, .0732), (.120, .0738), (.146, .0728)], (0, 0, 0), w, 48, wob=.003, seed=7)


ALONE = []   # 색을 안 굽고 그대로 내보낼 것
SPP = {'shelf': 8, 'stand': 12}
RES = {'daeya': 1024, 'gabang': 2048, 'pyeong': 2048, 'stand': 4096, 'icebox': 4096, 'shelf': 2048, 'stool': 1024, 'pots': 1024, 'scallion': 1024, 'posters': 1024, 'bottles': 1024}
CAM = {'daeya': ((-.35, -.6, .5), (0, 0, .05), 34), 'gabang': ((-.5, -1.3, .9), (.0, 0, .14), 40), 'icebox': ((1.15, -1.35, 1.9), (.30, 0, .66), 34), 'pole': ((-3, -8, 4), (0, -.1, 3.2), 46), 'shelf': ((0, -5, 1.6), (0, 0, 1.1), 50), 'tank': ((-2.6, -4, 2.2), (0, 0, .9), 36), 'jars': ((-1.4, -2.8, 1.7), (0, 0, .4), 36), 'posters': ((9, 1.5, 1.8), (3.75, 2.9, 1.5), 36), 'arcade': ((-1.5, -2.8, 1.8), (0, 0, .85), 40), 'stool': ((-.5, -1, .8), (0, 0, .17), 34), 'pots': ((-.8, -1.5, .9), (0, 0, .28), 36), 'scallion': ((-.8, -1.7, 1.1), (0, 0, .3), 36), 'bottles': ((-.7, -1.4, .95), (0, 0, .3), 36)}

if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]
    reset(); R.seed(sum(map(ord, what))); globals()[what](); o = join(what, [q for q in bpy.data.objects if q.type == 'MESH' and q not in ALONE]); soft(o)
    if prev:
        c = CAM.get(what, ((-1.3, -2.5, 1.7), (0, 0, .6), 40)); preview(A[-1], c[0], c[1], c[2], (800, 600), 24)
    else:
        bake(o, what, RES.get(what, 2048), SPP.get(what, 14), floor=what not in ('posters', 'shelf')); one_material(o, what); export(what, split(o) + ALONE)
