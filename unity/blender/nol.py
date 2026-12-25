# 놀이터: 모래 바닥(nolG), 놀이 기구(nolA), 둘레랑 나무 밑(nolB), 아파트(nolC), 그네 앉는 데(geune)
# 작은 것: 공깃돌, 나뭇가지, 달고나 판이랑 바늘(nolja), 묵찌빠 기계(muk), 달고나 좌판(dalgo)
# 미리 보기: PV=폴더 ./run.sh nol.py nolA ...   뽑기: ./run.sh nol.py ...
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys import *
import ground
R = random.Random(9)
GX, GY = 13.0, 10.0


def sand():
    g = Graph('sand'); x, y, z = g.xyz(); big = g.noise(.35, 5, .6); mid = g.noise(3.2, 6, .68); fine = g.noise(120, 4, .8); lump = g.noise(14, 4, .6, warp=.3)
    col = g.mix('#d9bd8c', '#bd9a66', g.step(big, .36, .66)); col = g.mix(col, '#e6d2a6', g.step(mid, .50, .74) * .55); col = g.mix(col, '#9c7c50', g.step(fine, .56, .74) * .35)
    peb = g.step(g.cell(26, rand=1), .14, .09) * g.step(g.noise(2, 3), .5, .6); col = g.mix(col, '#8f8678', peb * .7); wet = g.step(g.noise(.8, 6, .65, v=g.warp(.5, 1.0)), .60, .72); col = g.mix(col, '#98794f', wet * .45)
    return g.done(col, .93 + fine * .05, 0, lump * 1.1 + mid * .8 + fine * .12 + peb * .4, .035, 0)


def pipe(pts, r, m, n=12): return tube([Vector(p) for p in pts], r, m, n)
def PT(n, c, s=0, rust=1.35): return bpy.data.materials.get(n) or metal(n, c, rust, .40, s, .4, 1.7)


def nolA():
    bl, rd, ye, gr, cr = PT('pb', '#2f64a8', 1), PT('pr', '#c23a2a', 2), PT('py', '#dba32c', 3), PT('pg', '#3f8a52', 4), PT('pc', '#ddd3bb', 5); st = steel('st', '#9aa0a2', .8, 3); cn = concrete('cn', '#b9ae9a', '#8e8371', 2)
    # 그네 틀. 앉는 데는 따로
    X, Y = -7.0, 5.6
    for s in (-1, 1):
        for t in (-1, 1): pipe([(X + s * 2.3, Y + t * .95, -.1), (X + s * 2.12, Y, 2.35)], .034, bl)
        pipe([(X + s * 2.22, Y - .52, 1.05), (X + s * 2.22, Y + .52, 1.05)], .024, bl); [cyl(.10, .05, (X + s * 2.3, Y + t * .95, .01), cn) for t in (-1, 1)]
    pipe([(X - 2.2, Y, 2.36), (X + 2.2, Y, 2.36)], .042, rd)
    for a in (-1.15, -.70, .70, 1.15): cyl(.052, .05, (X + a, Y, 2.36), st, (0, math.pi / 2, 0)); pipe([(X + a, Y, 2.33), (X + a, Y, 2.27)], .009, st, 8)
    # 늑목
    X, Y = 7.4, 7.4
    for i in range(6): pipe([(X - 3 + i * 1.2, Y, -.1), (X - 3 + i * 1.2, Y, 2.45)], .036, bl); (i % 2 == 0) and [pipe([(X - 3 + i * 1.2, Y + s * .75, .03), (X - 3 + i * 1.2, Y, .62)], .026, bl) for s in (-1, 1)]
    for j in range(11):
        z = .28 + j * .21; pipe([(X - 3, Y, z), (X + 3, Y, z)], .019, (bl, rd, ye)[min(2, j // 4)])
    # 구름사다리
    X, Y = 7.6, .8
    for s in (-1, 1):
        c = rd if s < 0 else bl; pipe([(X + s * .42, Y - 1.8, -.1), (X + s * .42, Y - 1.8, 2.02), (X + s * .42, Y + 1.8, 2.02), (X + s * .42, Y + 1.8, -.1)], .034, c)
    for e in (-1, 1): [pipe([(X - .42, Y + e * 1.8, z), (X + .42, Y + e * 1.8, z)], .022, rd) for z in (.4, .8, 1.2, 1.6)]
    for i in range(11): pipe([(X - .42, Y - 1.6 + i * .32, 2.02), (X + .42, Y - 1.6 + i * .32, 2.02)], .019, ye)
    # 미끄럼틀. 쇠판이 닳아서 번쩍임
    X, Y = .2, 6.4; sl = metal('slide', '#b4babd', .25, .20, 7, .5, .2)
    for sx in (-1, 1):
        for sy in (0, 1): pipe([(X - 1.0 + sx * .42, Y + sy * .85, -.1), (X - 1.0 + sx * .42, Y + sy * .85, 2.45)], .034, gr)
        pipe([(X - 1.42 + (sx + 1) * .42, Y, 2.44), (X - 1.42 + (sx + 1) * .42, Y + .85, 2.44)], .026, ye); pipe([(X - 1.42 + (sx + 1) * .42, Y, 2.05), (X - 1.42 + (sx + 1) * .42, Y + .85, 2.05)], .018, ye)
    box((.86, .92, .04), (X - 1.0, Y + .42, 1.62), rd, bev=.008)
    for i in range(6): pipe([(X - 1.42, Y + .85, .28 + i * .25), (X - .58, Y + .85, .28 + i * .25)], .018, ye)
    def sf(u, v): t = v; yy = Y - t * 2.9; zz = 1.62 * (1 - ss_(t, .02, .90)) + .24 * ss_(t, .55, 1); return Vector((X - 1.0 + (u - .5) * .52, yy, zz))
    sheet(sf, 6, 40, sl, .006)
    for s in (0, 1): sheet(lambda u, v, s=s: sf(s, v) + Vector(((u - .5) * .03, 0, .13 * (1 - abs(u - .5) * .6) - .02)), 3, 40, rd, .02); pipe([sf(s, i / 14) + Vector((0, 0, .125)) for i in range(15)], .019, rd)
    for yy in (.95, 1.95): z = sf(.5, yy / 2.9).z; [pipe([(X - 1.0 + s * .24, Y - yy, -.05), (X - 1.0 + s * .24, Y - yy, z)], .024, gr) for s in (-1, 1)]
    # 시소 셋
    X, Y = -8.2, .2; pipe([(X - 1.3, Y, .52), (X + 1.3, Y, .52)], .042, bl); [pipe([(X + s * 1.3, Y, -.1), (X + s * 1.3, Y, .52)], .042, bl) for s in (-1, 1)]
    for i, c in enumerate((rd, ye, gr)):
        a = (.20, -.20, .20)[i]; x = X - .8 + i * .8; D = Vector((0, math.cos(a), math.sin(a))); o = Vector((x, Y, .59)); box((.20, 3.1, .045), o, c, (a, 0, 0), bev=.012)
        for s in (-1, 1): q = o + D * s * 1.18; pipe([q + Vector((-.10, 0, .02)), q + Vector((-.10, 0, .20)), q + Vector((.10, 0, .20)), q + Vector((.10, 0, .02))], .012, st, 8)
    for i in range(6): a = R.uniform(-.1, .1); lathe([(.13, -.075), (.25, -.085), (.285, -.05), (.285, .05), (.25, .085), (.13, .075), (.15, 0), (.13, -.075)], (X - .8 + (i // 2) * .8, Y + (1 if i % 2 else -1) * 1.45, .02), plastic('tire', '#2c2a28', .8), 28, (0, math.pi / 2, a))
    # 뺑뺑이(지구본)
    X, Y = 3.6, 2.9; pipe([(X, Y, 0), (X, Y, 1.95)], .05, bl)
    for i in range(10): a = i / 10 * TAU; pipe([(X + math.cos(a) * r, Y + math.sin(a) * r, z) for r, z in [(math.sin(t / 12 * math.pi) * .98 + .04, 1.0 - math.cos(t / 12 * math.pi) * .86) for t in range(13)]], .019, (rd, ye, bl, gr)[i % 4])
    for z, r in ((.52, .84), (1.0, 1.02), (1.48, .84)): pipe([(X + math.cos(i / 32 * TAU) * r, Y + math.sin(i / 32 * TAU) * r, z) for i in range(33)], .019, cr)
    # 철봉 셋
    for i, h in enumerate((.95, 1.25, 1.6)): x = -11.4; y = -5.6 + i * 1.5; pipe([(x, y, -.1), (x, y, h), ], .034, gr); pipe([(x, y + 1.5, -.1), (x, y + 1.5, h + (0 if i == 2 else .3))], .034, gr); pipe([(x, y, h - .02), (x, y + 1.5, h - .02)], .016, st)
    # 쇠 골대. 그물은 찢어지고 없음
    X, Y = 11.6, -4.6; pipe([(X, Y - 1.5, -.1), (X, Y - 1.5, 2.0), (X, Y + 1.5, 2.0), (X, Y + 1.5, -.1)], .042, PT('pw', '#e6e4da', 8, 1.5)); [pipe([(X, Y + s * 1.5, 1.98), (X + .8, Y + s * 1.5, .02), (X, Y + s * 1.5, .02)], .024, PT('pw', '#e6e4da')) for s in (-1, 1)]; pipe([(X + .8, Y - 1.5, .02), (X + .8, Y + 1.5, .02)], .024, PT('pw', '#e6e4da'))


def nolB():
    cb = concrete('cb', '#c2b8a4', '#968a78', 4, 1.2); fe = PT('fe', '#4c8a5c', 6); wd = wood('bw', '#a8743f', '#6f4524', 'x', .6, 1.3); lf = [leaf('h1', '#3f6e2c', '#7ea044'), leaf('h2', '#4f7f34', '#98b850')]; tr = plastic('tire2', '#322f2c', .85)
    for s in (-1, 1):
        for i in range(26): box((.97, .16, .26), (-12.5 + i, s * GY, .02), cb, (0, 0, R.uniform(-.01, .01)), bev=.02)
        for i in range(20): box((.16, .97, .26), (s * GX, -9.5 + i, .02), cb, bev=.02)
    def fence(a, b):
        a, b = Vector(a), Vector(b); L = (b - a).length; d = (b - a) / L; pipe([a + Vector((0, 0, .85)), b + Vector((0, 0, .85))], .022, fe); pipe([a + Vector((0, 0, .18)), b + Vector((0, 0, .18))], .018, fe)
        for i in range(int(L / .14) + 1): p = a + d * i * .14; pipe([p + Vector((0, 0, -.05 if i % 14 == 0 else .18)), p + Vector((0, 0, .85))], .026 if i % 14 == 0 else .008, fe, 6)
    fence((-GX, GY + .35, 0), (GX, GY + .35, 0)); fence((-GX - .35, -GY, 0), (-GX - .35, GY, 0)); fence((GX + .35, -GY, 0), (GX + .35, GY, 0))
    for (x0, y0, x1, y1) in ((-13, 11.2, 13, 11.2), (-14.2, -9, -14.2, 10.5), (14.2, -9, 14.2, 10.5)):   # 회양목
        n = int(max(abs(x1 - x0), abs(y1 - y0)) * 150); vs, fs = [], []
        for i in range(n):
            t = R.random(); c = Vector((x0 + (x1 - x0) * t + R.gauss(0, .20), y0 + (y1 - y0) * t + R.gauss(0, .20), R.uniform(.05, .82))); u = Vector((R.gauss(0, 1), R.gauss(0, 1), R.gauss(0, .5))).normalized(); w = u.cross(Vector((R.gauss(0, 1), R.gauss(0, 1), 1))).normalized(); L = R.uniform(.05, .09); k = len(vs)
            vs += [c - u * L, c + w * L * .55, c + u * L, c - w * L * .55]; fs.append((k, k + 1, k + 2, k + 3))
        obj('hedge', vs, fs, lf[int(x0) % 2], False)
    for x, y, a in ((-3.4, 9.2, 0), (4.4, 9.2, 0), (-12.1, 4.2, math.pi / 2)):   # 긴 의자
        c, s = math.cos(a), math.sin(a); T = lambda px, py, pz: (x + c * px - s * py, y + s * px + c * py, pz)
        for i in range(4): box((1.6, .085, .034), T(0, -.15 + i * .10, .42), wd, (0, 0, a), bev=.008)
        for i in range(2): box((1.6, .085, .030), T(0, .23, .60 + i * .13), wd, (-.15, 0, a), bev=.008)
        for q in (-.6, .6): box((.08, .42, .40), T(q, 0, .20), cb, (0, 0, a), bev=.02)
    for i in range(11): x = -5 + i * .62; lathe([(.10, -.09), (.24, -.10), (.29, -.06), (.29, .06), (.24, .10), (.10, .09), (.13, 0), (.10, -.09)], (x, -9.2, .02), tr if i % 3 else PT('tp%d' % (i % 2), ('#c8a03a', '#4a78ac')[i % 2], 5, .2), 26, (0, math.pi / 2, math.pi / 2 + R.uniform(-.1, .1)))


def nolC():
    """90년대 초에 지은 5층, 12층 아파트. 베란다마다 창틀이랑 널린 이불"""
    w1 = plaster('aw', '#e2dac6', '#b9a98e', .05, 1.1, 2, 14); w2 = plaster('aw2', '#d6cdb9', '#a89a80', .05, 1.1, 5, 34); bd = plastic('ab', '#8aa9b4', .7, 2, .9); fr = plastic('af', '#d8d8d2', .5, 3, .8); gl = shiny('ag', '#3d4c55', .12); cl = [plastic('ac%d' % i, c, .9, i, .3) for i, c in enumerate(('#c96a6a', '#7f9fc4', '#e4cf8a', '#e9e4da'))]
    for X, Y, W, F, m in ((-15, 25, 24, 5, w1), (13, 27, 26, 5, w1), (-34, 40, 26, 12, w2), (2, 46, 30, 12, w2), (36, 42, 26, 12, w2)):
        H = F * 2.75; box((W, 9, H + .5), (X, Y + 4.5, H / 2), m, bev=.03); box((W + .3, 9.3, .35), (X, Y + 4.5, H + .4), bd, bev=.03); n = int(W // 4.2)
        for s in (-1, 1): box((.25, 9.1, H), (X + s * (W / 2 + .1), Y + 4.5, H / 2), bd, bev=.02)
        for f in range(F):
            z = f * 2.75
            for i in range(n):
                x = X + (i - (n - 1) / 2) * 4.2; box((3.7, 1.0, .12), (x, Y - .5, z + .12), m, bev=.01); box((3.7, .10, 1.0), (x, Y - .98, z + .62), m if f % 2 else bd, bev=.01); box((3.62, .03, 1.45), (x, Y - .94, z + 1.86), gl, bev=0)
                for j in range(5): box((.06, .06, 1.5), (x - 1.8 + j * .9, Y - .96, z + 1.86), fr, bev=0)
                for q in (1.12, 2.58): box((3.7, .07, .06), (x, Y - .96, z + q), fr, bev=0)
                if R.random() < .16: q = R.uniform(-1, 1); sheet(lambda u, v, q=q, x=x, z=z: Vector((x + q + (u - .5) * 1.1, Y - 1.06 - .02 * math.sin(u * 14), z + 1.15 - v * .85)), 8, 3, R.choice(cl), .02)
    for s in range(46): t = R.random(); x, y = R.uniform(-46, 46), R.uniform(13.5, 22); q = R.uniform(.9, 2.3); ball((q, q, q * 1.1), (x, y, q * 1.2), leaf('far%d' % (s % 3), ('#4c7a34', '#3f6b30', '#5f8a3c')[s % 3], ('#86a850', '#7a9c48', '#9cb85c')[s % 3]) if not bpy.data.materials.get('far%d' % (s % 3)) else bpy.data.materials['far%d' % (s % 3)], (0, 0, R.random() * 6), 3, lambda c, s=s: c * (1 + .28 * mnoise.noise(c * 1.7 + Vector((s, 0, 0))) + .12 * mnoise.noise(c * 5 + Vector((0, s, 0)))))


def geune():
    """그네 하나. 매단 데가 원점"""
    st = steel('ch', '#8d9294', 1.0, 2); rb = plastic('seat', '#2b2a2c', .75, 1, .9)
    for s in (-1, 1):
        for i in range(44):
            z = -.05 - i * .0408; b = i % 2; k = .010; q = [Vector((math.cos(t / 10 * TAU) * k, 0, math.sin(t / 10 * TAU) * .0265)) for t in range(11)]; tube([Vector((s * .225 + (0 if b else p.x), p.x if b else 0, z + p.z)) for p in q], .0034, st, 5)
    sheet(lambda u, v: Vector(((u - .5) * .47, (v - .5) * .17, -1.84 - .085 * math.sin(u * math.pi) + .012 * (2 * v - 1) ** 2)), 20, 6, rb, .014)
    for s in (-1, 1): box((.03, .10, .05), (s * .225, 0, -1.83), st, bev=.004)


def nolja():
    # 공깃돌. 반짝이 든 투명 플라스틱 통 모양
    for i, c in enumerate(('#e0322c', '#2d6fd0', '#f0bd22', '#36a04c', '#e055a0')):
        g = Graph('gg%d' % i); sp = g.step(g.cell(520, rand=1), .24, .16); sp2 = g.step(g.cell(900, rand=1), .22, .15); col = g.mix(c, g.mix(c, '#ffffff', .35), g.step(g.noise(120, 3), .45, .7) * .5); col = g.mix(col, '#fff6d8', sp * .75); col = g.mix(col, '#ffffff', sp2 * .5); m = g.done(col, .16 + sp * .1, 0, sp * .1, .0001, .0004)
        with rec() as r:
            lathe([(0, -.0062), (.0040, -.0062), (.0054, -.0054), (.0067, -.0030), (.0070, 0), (.0067, .0030), (.0054, .0054), (.0040, .0062), (.0030, .0058), (0, .0058)], (0, 0, 0), m, 10); lathe([(.0055, -.0004), (.00715, -.0004), (.00715, .0004), (.0055, .0004)], (0, 0, 0), m, 10)
        part('gg%d' % i, r.o, (0, 0, 0), ((i - 2) * .02, .10, .01))
    bk = wood('twig', '#8a6a48', '#4e3622', 'z', .9, 1.3)
    with rec() as r:
        q = [Vector((0, 0, 0)), Vector((.003, .002, .09)), Vector((-.003, .001, .18)), Vector((.004, -.003, .27)), Vector((.001, .002, .34))]; tube(q, lambda t: .0062 - .0026 * t, bk, 10, 3); tube([q[2], q[2] + Vector((.018, .006, .03)), q[2] + Vector((.026, .010, .058))], lambda t: .0032 - .0016 * t, bk, 8, 2); tube([q[3], q[3] + Vector((-.012, -.008, .022))], lambda t: .0026 - .001 * t, bk, 8, 2)
        lv = leaf('tl', '#5c8a34', '#a0c054'); sheet(lambda u, v: q[2] + Vector((.026, .010, .058)) + Vector((v * .030, (u - .5) * .018 * math.sin(v * math.pi) ** .7, .010 * v - .012 * v * v)), 6, 10, lv)
    part('twig', r.o, (0, 0, 0), (.06, -.04, 0))
    st = shiny('nd', '#c9ced2', .2)
    with rec() as r: lathe([(0, 0), (.00022, .0012), (.00055, .008), (.0006, .046), (.0009, .048), (.0009, .052), (0, .053)], (0, 0, 0), st, 14); ball((.0030, .0030, .0030), (0, 0, .054), tiny('ndb', '#d8322c'), sub=3)
    part('needle', r.o, (0, 0, 0), (.09, -.04, 0))
    tn = metal('tray', '#a9adac', .5, .3, 5, 1, .3)
    with rec() as r: lathe([(0, 0), (.088, 0), (.094, .003), (.098, .010), (.101, .010), (.097, 0), (.090, -.003), (0, -.003)], (0, 0, 0), tn, 64)
    part('tray', r.o, (0, 0, 0), (-.05, -.05, .003))
    md = shiny('medal', '#c9a552', .25)
    with rec() as r: lathe([(0, -.0008), (.0112, -.0008), (.0118, -.0004), (.0118, .0004), (.0112, .0008), (.0104, .0004), (0, .0004)], (0, 0, 0), md, 40); box((.0016, .009, .0008), (0, 0, .0006), md, bev=.0002); box((.009, .0016, .0008), (0, 0, .0006), md, bev=.0002)
    part('medal', r.o, (0, 0, 0), (0, .06, .002))


def muk():
    """문방구 앞 묵찌빠 기계. 앞이 -y, 바닥이 z=0"""
    bd = plastic('mb', '#d23a34', .38, 1, .8); ye = plastic('my', '#f0bb2e', .4, 2, .7); wh = plastic('mw', '#efe9da', .45, 3, .7); dk = plastic('md', '#26242a', .3, 4, .5); st = shiny('ms', '#b9bdbe', .25)
    box((.42, .36, .62), (0, 0, .35), bd, bev=.018, seg=3); box((.44, .38, .05), (0, 0, .025), dk, bev=.01); box((.42, .30, .40), (0, .03, .86), ye, (-.16, 0, 0), bev=.022, seg=3); box((.44, .32, .05), (0, .065, 1.075), bd, (-.16, 0, 0), bev=.014)
    box((.36, .012, .33), (0, -.128, .865), dk, (-.16, 0, 0), bev=.004)
    box((.42, .15, .04), (0, -.215, .645), wh, (.30, 0, 0), bev=.012); box((.12, .016, .075), (.10, -.183, .45), st, bev=.004); box((.004, .010, .030), (.10, -.192, .455), dk, bev=0); box((.17, .02, .11), (-.07, -.184, .20), dk, bev=.006); box((.20, .09, .012), (-.07, -.225, .145), st, bev=.004); [box((.012, .09, .05), (-.07 + s * .10, -.225, .165), st, bev=.003) for s in (-1, 1)]; box((.20, .010, .055), (-.07, -.268, .168), st, bev=.003)
    for i, c in enumerate(('#e8413a', '#3f8fe0', '#3fae58')):
        with rec() as r: lathe([(0, .016), (.022, .015), (.028, .010), (.030, 0), (.030, -.012)], (0, 0, 0), tiny('mk%d' % i, c, .25), 32)
        part('mkey%d' % i, r.o, (0, 0, 0), ((i - 1) * .115, -.215, .672))


def dalja():
    """달고나 만드는 연장. 국자는 우묵한 데 한가운데가 원점, 자루가 +y로 비스듬히. 젓가락과 이쑤시개는 끝이 원점. 누름판은 바닥이 원점"""
    st = metal('st', '#a9aeb0', .35, .55, 3, 1.4, .30); bk = metal('burnt', '#4a423a', .8, .5, 4, 1.4, .5); wd = wood('dwj', '#d0a468', '#a97a44', 'z', .5, 1.2); wk = wood('dwk', '#8a5a34', '#5e3a20', 'z', .5, 1.2)
    with rec() as r: (lathe([(0, -.0035), (.022, -.0028), (.038, .006), (.0445, .020), (.0465, .0235), (.0435, .0235), (.0415, .0195), (.036, .008), (.021, .0005), (0, 0)], (0, 0, 0), st, 48), lathe([(0, -.0040), (.021, -.0034), (.0345, .0030)], (0, 0, 0), bk, 40), tube([Vector((0, .043, .021)), Vector((0, .066, .034)), Vector((0, .125, .072)), Vector((0, .205, .112))], lambda t: .0042 + .0008 * t, st, 12, 14), tube([Vector((0, .160, .090)), Vector((0, .232, .126))], .0078, wk, 14, 6))
    part('ladle', r.o, (0, 0, 0), (-.09, -.06, .006))
    with rec() as r: tube([Vector((0, 0, 0)), Vector((0, 0, .21))], lambda t: .0020 + .0014 * t, wd, 10, 4)
    part('chop', r.o, (0, 0, 0), (.02, 0, 0))
    with rec() as r: tube([Vector((0, 0, 0)), Vector((0, 0, .006)), Vector((0, 0, .058)), Vector((0, 0, .062))], lambda t: .00022 + .00080 * min(1, t * 9) - .0004 * max(0, t * 16 - 15), wd, 10, 24)
    part('pick', r.o, (0, 0, 0), (.05, 0, 0))
    with rec() as r: (lathe([(0, 0), (.056, 0), (.057, .0015), (.057, .006), (.055, .0075), (.010, .010), (0, .010)], (0, 0, 0), st, 56), pipe([(0, 0, .008), (0, 0, .040)], .006, st, 14), lathe([(0, .036), (.012, .038), (.0165, .050), (.0150, .072), (.010, .080), (0, .082)], (0, 0, 0), wk, 28))
    part('press', r.o, (0, 0, 0), (.12, 0, 0))


def dalgo():
    """달고나 좌판. 낮은 상, 연탄 화덕 말고 휴대용 버너, 국자, 설탕 통, 파라솔. 앉는 자리가 -y"""
    wd = wood('dw', '#b98650', '#7c4f2a', 'x', .6, 1.4); al = metal('al', '#b4b8b8', .3, .3, 2, 1.2, .3); bk = metal('bk', '#3a3632', .9, .5, 4, .5, .5); wh = plastic('dwh', '#f2efe6', .5, 1, .5); re = plastic('dr', '#c8382e', .5, 2, .6); bu = plastic('dbu', '#2f68b0', .5, 2, .6); sg = plastic('sug', '#f4efe2', .95, 3, 0); so = plastic('sod', '#d99a3a', .6, 3, .2)
    box((.95, .55, .035), (0, .35, .36), wd, bev=.008); [box((.045, .045, .34), (x, .35 + y, .17), wd, bev=.006) for x in (-.43, .43) for y in (-.23, .23)]; box((.86, .48, .018), (0, .35, .386), al, bev=.004)
    box((.30, .26, .07), (.28, .42, .43), bk, bev=.012); lathe([(.05, 0), (.055, .012), (.03, .016), (0, .016)], (.28, .42, .465), bk, 32); [box((.10, .008, .018), (.28 + .055 * math.cos(a), .42 + .055 * math.sin(a), .482), bk, (0, 0, a), bev=.002) for a in (0, 1.57, 3.14, 4.71)]
    lathe([(0, 0), (.128, 0), (.132, .003), (.134, .009), (.130, .010), (.126, .005), (0, .005)], (-.02, .30, .395), metal('pl', '#8f9496', .35, .5, 3, 1.2, .35), 56)      # 눌러 찍는 쇠판
    pipe([(-.40, .19, .395), (-.40, .19, .455)], .030, plastic('cup', '#d8d2c0', .5, 2, .4)); [pipe([(-.40 + .012 * math.cos(i * 2.4), .19 + .012 * math.sin(i * 2.4), .41), (-.40 + .026 * math.cos(i * 2.4), .19 + .026 * math.sin(i * 2.4), .478)], .0011, wd, 5) for i in range(11)]      # 이쑤시개 통
    for x, c, z in ((-.34, wh, .13), (-.20, re, .10)): lathe([(0, 0), (.052, 0), (.055, .004), (.055, z), (.050, z), (.050, .02), (0, .02)], (x, .50, .395), c, 36); lathe([(0, z - .02), (.05, z - .025)], (x, .50, .395), sg, 28)
    for i in range(5): lathe([(0, 0), (.043, 0), (.045, .002), (.043, .004), (0, .004)], (.40 + i * .003, .20 + .003 * i, .396 + i * .0045), so, 36)
    pipe([(-.62, .62, 0), (-.62, .62, 2.15)], .018, al); box((.36, .36, .10), (-.62, .62, .05), concrete('pb', '#b5ab98'), bev=.02)
    for i in range(8):
        a0, a1 = i / 8 * TAU, (i + 1) / 8 * TAU; m = (re, wh, bu, wh)[i % 4]
        sheet(lambda u, v, a0=a0, a1=a1: Vector((-.62 + math.cos(a0 + (a1 - a0) * u) * v * 1.25, .62 + math.sin(a0 + (a1 - a0) * u) * v * 1.25, 2.16 - .42 * v ** 1.7 - .035 * math.sin(u * math.pi) * v)), 8, 10, m, .004); pipe([(-.62, .62, 2.15), (-.62 + math.cos(a0) * 1.24, .62 + math.sin(a0) * 1.24, 1.735)], .006, al, 6)
    for x in (-.32, .32): cyl(.13, .02, (x, -.12, .235), (re, bu)[x > 0], bev=.006); [pipe([(x + math.cos(a) * .10, -.12 + math.sin(a) * .10, .23), (x + math.cos(a) * .13, -.12 + math.sin(a) * .13, 0)], .010, al, 8) for a in (.78, 2.35, 3.92, 5.49)]


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); random.seed(3)
    if what == 'nolG':
        o = ground.flat(-GX - 2, GX + 2, -GY - 2, GY + 2, 0, sand(), what, .16, .02)
        if prev: preview(A[-1], (-1, -5, 1.6), (0, 0, 0), 50, (1000, 600), 20)
        else: ground.bake_flat(o, what, 4096, 4096, 8); one_material(o, what); export(what, [o])
    else:
        globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
        if prev:
            if what not in ('nolC',): obj('g', [(-60, -60, -.001), (60, -60, -.001), (60, 60, -.001), (-60, 60, -.001)], [(0, 1, 2, 3)], sand())
            v = dict(nolA=((-1, -11, 4.2), (0, 2.5, .8), 66), nolB=((-2, -14, 6), (0, 4, .4), 66), nolC=((0, -8, 1.6), (0, 30, 9), 74), geune=((1.4, -2.4, -.6), (0, 0, -1.0), 44), nolja=((.02, -.26, .22), (.01, .02, .03), 50), muk=((-.6, -1.7, 1.2), (0, 0, .6), 40), dalja=((.25, -.36, .32), (.02, .05, .04), 40), dalgo=((.7, -2.9, 1.7), (-.2, .3, .9), 48))[what]
            preview(A[-1], *v, (1200, 760), 28, power=3)
        else:
            o = join(what, obs); soft(o, 42); bake(o, what, 1024 if what in ('geune',) else 4096 if what in ('nolA', 'nolC', 'nolB') else 2048, 10, floor=what in ('nolA', 'nolB', 'muk', 'dalgo')); one_material(o, what); L = split(o) if PARTS else [o]; export(what, [q for q in L if len(q.data.polygons)])
