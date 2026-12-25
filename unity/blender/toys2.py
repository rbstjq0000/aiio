# 지우개 여섯(jiu), 바둑판이랑 알이랑 음료 상자(baduk, crate), 미니카(mini), 문방구 앞 세 줄 트랙(track)
# 미리 보기: PV=폴더 ./run.sh toys2.py jiu baduk crate mini track   뽑기: ./run.sh toys2.py ...
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys import *


# ── 지우개 ── 크기는 JiuRule.cs의 Sizes랑 맞출 것 (x 길이, y 폭, z 두께, 가운데가 원점)
def rubber(name, c, smear=1.0, c2=None):
    """말랑한 지우개. 까맣게 문댄 자국이랑 닳은 모서리"""
    g = Graph(name); x, y, z = g.xyz(); n = g.noise(55, 4, .6); f = g.noise(400, 3, .7); col = c if not c2 else g.mix(c, c2, g.step(x, -.0006, .0006)); col = g.mix(col, '#ffffff', g.step(n, .5, .8) * .25)
    sm = g.step(g.noise(90, 5, .7), .42, .72); far = g.step(g.math('ABSOLUTE', x), .014, .034); fine = g.step(g.noise(1, 3, .6, v=g.sc((420, 90, 200))), .50, .72); col = g.mix(col, '#77757a', (sm * .5 + fine * .35) * (.06 + far * .62) * smear); col = g.mix(col, '#7c7870', g.edge(.0016, 160, .40, .66) * .5 * smear)
    return g.done(col, .72 + n * .1, 0, n * .3 + f * .15, .0004, .0016)


def art(name, k, n=4):
    g = Graph(name); c, _ = g.image('sleeves.png', g.uv('lab')); f = g.noise(300, 3, .7); col = g.mix(c, '#5a5048', g.step(g.dirt(.004), .4, .95) * .4); col = g.mix(col, '#ffffff', g.edge(.0008, 300, .46, .70) * .7); return g.done(col, .42 + f * .1, 0, f * .1, .0001, .0004)


def wrap(L, w, h, x0, k, mat, t=.0004, n=4):
    """종이 싸개. 둘레를 한 바퀴 돌아 감음. 가로 그림이 둘레라서 글씨가 길이 쪽으로 누움"""
    W, H = w + t * 2, h + t * 2; per = [(-W / 2, H / 2), (W / 2, H / 2), (W / 2, -H / 2), (-W / 2, -H / 2), (-W / 2, H / 2)]; us = [0, .40, .50, .90, 1.0]
    def at(u):
        for i in range(4):
            if u <= us[i + 1] + 1e-9: q = (u - us[i]) / (us[i + 1] - us[i]); return per[i][0] + (per[i + 1][0] - per[i][0]) * q, per[i][1] + (per[i + 1][1] - per[i][1]) * q
    return sheet(lambda u, v: Vector((x0 + (v - .5) * L, at(u)[0], at(u)[1])), 40, 12, mat, 0, uv=lambda u, v: (u, 1 - (k + v) / n))


def jiu():
    out = [('jk0', (.070, .036, .0155)), ('jk1', (.052, .023, .0115)), ('jk2', (.044, .034, .0100)), ('jk3', (.060, .026, .0070)), ('jk4', (.030, .022, .0120)), ('jk5', (.050, .019, .0105))]
    for i, (n, (a, b, h)) in enumerate(out):
        with rec() as r:
            if i == 0: box((a, b, h), (0, 0, 0), rubber('r0', '#f6f4ee', 1), bev=.0024, seg=4); wrap(.042, b, h, -.010, 0, art('a0', 0))
            elif i == 1: box((a, b, h), (0, 0, 0), rubber('r1', '#f8f7f2', 1), bev=.0020, seg=4); wrap(.030, b, h, -.008, 1, art('a1', 1))
            elif i == 2:   # 딸기 냄새 나는 분홍 지우개. 씨랑 꼭지가 도톰하게 찍혀 있음
                m = rubber('r2', '#f07a94', .5); gr = rubber('r2g', '#5fae58', .3); sd = rubber('r2s', '#ffe6a0', .2)
                def f(p): t = p.x / (a / 2); k = 1 - .34 * max(0, t) ** 1.6 - .06 * max(0, -t) ** 4; return Vector((p.x, p.y * k, p.z))
                ball((a / 2, b / 2, h / 2), (0, 0, 0), m, (0, 0, 0), 5, lambda p: f(Vector([math.copysign(abs(q / w) ** (.42 if j < 2 else .30) * w, q) for j, (q, w) in enumerate(zip(p, (a / 2, b / 2, h / 2)))])))
                for x, y in ((-.010, -.009), (-.010, .009), (-.003, 0), (.004, -.007), (.004, .007), (.011, 0), (-.003, -.0125), (-.003, .0125)): ball((.0016, .0010, .0007), (x, y, h / 2 - .0002), sd, (0, 0, 0), 2)
                for t in (-.9, -.45, 0, .45, .9): ball((.0062, .0024, .0011), (-a / 2 + .0068 * math.cos(t), .0085 * math.sin(t), h / 2 - .0001), gr, (0, 0, t), 3)
            elif i == 3: box((a, b, h), (0, 0, 0), rubber('r3', '#f7f4e8', .8), bev=.0014, seg=3); wrap(.036, b, h, -.008, 2, art('a2', 2))
            elif i == 4:   # 쓰다 만 반 토막. 뜯긴 자국이랑 연필로 찌른 구멍
                m = rubber('r4', '#e9e4d8', 1.8); dk = rubber('r4d', '#3c3a40', 0)
                def f(p):
                    q = [math.copysign(abs(v / w) ** .34 * w, v) for v, w in zip(p, (a / 2, b / 2, h / 2))]; v = Vector(q); s = mnoise.noise(v * 260) * .0011 + mnoise.noise(v * 700) * .0005; cutx = max(0, v.x - a * .30); v.x -= cutx * (.35 + .5 * mnoise.noise(Vector((v.y * 330, v.z * 330, 2)))); return v * (1 + s / max(.004, v.length))
                ball((a / 2, b / 2, h / 2), (0, 0, 0), m, (0, 0, 0), 5, f)
                for x, y in ((-.008, -.004), (-.003, .005), (.002, -.003), (-.009, .006), (.005, .003)): cyl(.0011, .0007, (x, y, h / 2 - .0003), dk, n=14, bev=.0002)
            else: box((a, b, h), (0, 0, 0), rubber('r5', '#d9d3c4', .9, '#8b929b'), bev=.0014, seg=3); wrap(.022, b, h, 0, 3, art('a3', 3))
        part(n, r.o, (0, 0, 0), ((i % 3 - 1) * .09, .03 - (i // 3) * .06, .012))


# ── 바둑판 ── 접었다 펴는 얇은 판. 윗면이 z=0
BX, BY = .424, .455
def baduk():
    g = Graph('bt'); x, y, z = g.xyz(); gr = g.noise(1, 5, .62, v=g.sc((30, 1.6, 30), v=g.warp(.02, 3))); fi = g.noise(1, 4, .7, v=g.sc((230, 7, 230))); mid = g.noise(6, 5); col = g.mix('#e3b468', '#c48c40', g.step(gr, .34, .68)); col = g.mix(col, '#a06a2c', g.step(fi, .58, .78) * .30); col = g.mix(col, '#f0cd8c', g.step(mid, .55, .75) * .3)
    ln = None; w = .00045
    for v, st, half in ((x, .0220, .1980), (y, .0237, .2133)):
        q = g.math('ABSOLUTE', g.math('SUBTRACT', g.math('FRACT', v / st + .5), .5)) * st; o = y if v is x else x; oh = .2133 if v is x else .1980; k = g.step(q, w * 1.7, w * .8) * g.step(g.math('ABSOLUTE', o), oh + .0006, oh) * g.step(g.math('ABSOLUTE', v), half + .003, half + .001); ln = k if ln is None else g.mx(ln, k)
    rub = g.step(g.noise(14, 4, .6), .60, .74); up = g.step(z, -.0012, -.0004); col = g.mix(col, '#241a10', ln * up * (1 - rub * .45)); sc = g.step(g.noise(1, 3, .6, v=g.sc((60, 7, 1), v=g.warp(.10, 7))), .72, .75); col = g.mix(col, '#8a5a26', sc * .5); col = g.mix(col, '#6a4420', g.edge(.003, 70, .44, .68) * .6); col = g.mix(col, '#4a3018', g.step(g.dirt(.02), .4, .95) * .5)
    m = g.done(col, .34 + mid * .12 + rub * .12, 0, gr * .10 - ln * .15 - sc * .4, .0006, .0018); dk = P_('bdk', '#241a10', .5); br = shiny('bbr', '#c9a24a', .3)
    with rec() as r:
        for s in (-1, 1): box((BX, BY / 2 - .0001, .022), (0, s * BY / 4, -.011), m, bev=.0016, seg=3)
        for a in (-6, 0, 6):
            for b in (-6, 0, 6): cyl(.0019, .0004, (a * .0220, b * .0237, .0001), dk, n=16, bev=.0001)
        for s in (-1, 1): box((.020, .012, .0008), (s * .15, 0, -.0225), br, bev=.0002)
    part('ban', r.o, (0, 0, 0))
    lens = [(0, -.0042)] + [(.0109 * math.sin(t), -.0042 * math.cos(t) ** .72 if t < math.pi / 2 else .0042 * abs(math.cos(t)) ** .72) for t in [math.pi * i / 22 for i in range(1, 22)]] + [(0, .0042)]
    def stone(n, a, b, ro):
        g = Graph(n); q = g.noise(120, 4, .6); w_ = g.noise(1, 3, .5, v=g.sc((30, 420, 30), v=g.warp(.006, 90))); c = g.mix(a, b, g.step(w_, .40, .62) * .5); c = g.mix(c, '#6a6055', g.edge(.0010, 200, .50, .76) * .35); return g.done(c, ro + q * .12, 0, q * .06, .0002, .0004)
    for n, m_, x_ in (('al0', stone('sb', '#17171b', '#26262c', .30), -.05), ('al1', stone('sw', '#f2efe6', '#dcd6c6', .22), .05)):
        with rec() as r: lathe(lens, (0, 0, 0), m_, 40)
        part(n, r.o, (0, 0, 0), (x_, .32, .02))
    w1 = P_('tongb', '#5b2f1a', .3); w2 = P_('tongw', '#8a5a34', .3)
    for n, m_, sm, x_ in (('to0', w1, 'sb', -.16), ('to1', w2, 'sw', .16)):   # 알 담는 통. 알이 소복하게
        import random as R_; q = R_.Random(3); sm = bpy.data.materials[sm]
        with rec() as r:
            lathe([(0, .004), (.040, .004), (.050, .008), (.060, .026), (.061, .040), (.054, .056), (.050, .060), (.0465, .060), (.0465, .056), (.055, .040), (.054, .028), (.045, .014), (0, .012)], (0, 0, 0), m_, 56)
            for i in range(46): a_ = q.random() * TAU; d = .043 * q.random() ** .5; lathe(lens, (math.cos(a_) * d, math.sin(a_) * d, .040 + .012 * q.random() + .006 * (1 - d / .043)), sm, 20, (q.uniform(-.5, .5), q.uniform(-.5, .5), 0))
        part(n, r.o, (0, 0, 0), (x_, .34, 0))


def P_(n, c, r=.28, d=.35): return tiny(n, c, r, d)


def crate():
    """뒤집어 놓은 음료 상자. 노란 플라스틱. 윗면이 z=.29"""
    m = plastic('cr', '#e2a51e', .42, 0, .7); L, W, H = .46, .36, .29
    box((L - .02, W - .02, .008), (0, 0, H - .006), m, bev=.003)
    for i in range(7): box((.010, W - .03, .010), (-.18 + i * .06, 0, H - .013), m, bev=.002)
    for z, h, t in ((H - .020, .040, .012), (.030, .058, .014), (.150, .030, .010)):
        for s in (-1, 1): box((L, t, h), (0, s * (W / 2 - t / 2), z), m, bev=.004); box((t, W, h), (s * (L / 2 - t / 2), 0, z), m, bev=.004)
    for s in (-1, 1):
        for i in range(8): box((.016, .008, H - .02), (-.21 + i * .06, s * (W / 2 - .008), H / 2), m, bev=.003)
        for i in range(6): box((.008, .016, H - .02), (s * (L / 2 - .008), -.15 + i * .06, H / 2), m, bev=.003)
        for t in (-1, 1): cyl(.018, H - .004, (s * (L / 2 - .021), t * (W / 2 - .021), H / 2), m, n=20, bev=.005)
        box((.18, .004, .052), (0, s * (W / 2 + .0005), .206), m, bev=.0015); w = plastic('crw', '#c23a22', .4, 1); [box((.020, .003, .030), (-.05 + k * .05, s * (W / 2 + .003), .206), w, (0, 0, 0), .003) for k in range(3)]


# ── 미니카 ── 앞이 +y, 바닥이 z=0. 바퀴는 따로 돌게 조각을 나눔. 길이 15cm, 폭 9.6cm (대회 규정 16.5 x 10.5 x 7 안쪽)
CL, CW = .134, .086
def skin(f, nu, nv, mat, k, t=0): return sheet(f, nu, nv, mat, t, uv=lambda u, v: ((k + min(.995, max(.005, .5 + f(u, v).x / CW))) / 3, min(.998, max(.002, .5 + f(u, v).y / CL))))
def lerp_(T, t):
    for (a, x), (b, y) in zip(T, T[1:]):
        if t <= b: q = (t - a) / (b - a); q = q * q * (3 - 2 * q); return x + (y - x) * q
    return T[-1][1]


CARS = [   # 반 폭, 높이, 바닥 / 바퀴 덮개 앞뒤 (반 폭, 반 길이, 높이) / 뚜껑
    dict(w=[(0, .004), (.10, .013), (.35, .017), (.55, .023), (.80, .019), (1, .012)], h=[(0, .010), (.12, .017), (.38, .026), (.60, .032), (.85, .027), (1, .018)], f=(.0120, .023, .031), r=(.0140, .027, .036), can=(.011, .024, .011, -.002, .0335)),
    dict(w=[(0, .010), (.10, .019), (.32, .021), (.55, .020), (.80, .024), (1, .018)], h=[(0, .008), (.12, .015), (.38, .024), (.60, .033), (.85, .030), (1, .024)], f=(.0135, .028, .030), r=(.0150, .031, .038), can=(.012, .021, .012, -.006, .034)),
    dict(w=[(0, .015), (.08, .026), (.30, .029), (.55, .027), (.80, .030), (1, .022)], h=[(0, .010), (.12, .021), (.38, .031), (.60, .038), (.85, .034), (1, .022)], f=(.0150, .026, .035), r=(.0155, .029, .040), can=(.014, .023, .012, -.004, .040)),
]
WX, WY = .0365, .040   # 바퀴 자리


def mini():
    g = Graph('live'); c, _ = g.image('cars.png', g.uv('lab')); n = g.noise(120, 3, .7); scr = g.step(g.noise(1, 3, .6, v=g.sc((900, 200, 900), v=g.warp(.004, 160))), .71, .75); col = g.mix(c, '#ffffff', scr * .4); col = g.mix(col, '#2a2420', g.step(g.dirt(.004), .4, .95) * .35); col = g.mix(col, '#ffffff', g.edge(.0005, 420, .50, .74) * .4); live = g.done(col, .13 + n * .06 + scr * .2, 0, None, 0, .0006)
    g = Graph('wing'); c, _ = g.image('wings.png', g.uv('lab')); wing_ = g.done(g.mix(c, '#2a2420', g.step(g.dirt(.004), .4, .95) * .3), .2, 0, None, 0, .0005)
    dk = P_('chas', '#26272c', .42, .5); glass = P_('can', '#101218', .08, .1); trim = [P_('tr0', '#d8322a'), P_('tr1', '#1f1f24'), P_('tr2', '#ffd634')]; ro = [P_('ro0', '#2a56c8'), P_('ro1', '#e8e4da'), P_('ro2', '#d8a820')]; stl = shiny('scr', '#c9ccd0', .2)
    for k, S_ in enumerate(CARS):
        with rec() as r:
            def hull(u, v, S_=S_):
                t = v; a = (u - .5) * math.pi * 1.04; w, h = lerp_(S_['w'], t), lerp_(S_['h'], t); e = lambda q, p: math.copysign(abs(q) ** p, q); return Vector((e(math.sin(a), .72) * w, CL / 2 * .97 - t * CL * .97, .013 + max(0, e(math.cos(a), .60)) * h * .88))
            skin(hull, 48, 72, live, k); skin(lambda u, v: Vector(((u - .5) * 2 * lerp_(S_['w'], 1) * .96, -CL / 2 * .97, .013 + v * lerp_(S_['h'], 1) * .80)), 10, 5, live, k)
            for (fw, fl, fh), fy in ((S_['f'], WY), (S_['r'], -WY)):   # 바퀴 덮개
                for s in (-1, 1):
                    def fen(u, v, s=s, fy=fy, fw=fw, fl=fl, fh=fh): a = (u - .5) * math.pi; b = (v - .5) * math.pi; sg = lambda q, p: math.copysign(abs(q) ** p, q); return Vector((s * .0300 + sg(math.sin(a), .55) * fw * (.55 + .45 * math.cos(b) ** .5), fy + sg(math.sin(b), .80) * fl, .018 + (fh - .018) * max(0, math.cos(a)) ** .42 * max(0, math.cos(b)) ** .62))
                    skin(fen, 22, 26, live, k)
            for s in (-1, 1):   # 옆구리
                skin(lambda u, v, s=s: Vector((s * (.016 + .017 * math.sin(u * math.pi / 2)), .022 - v * .046, .0125 + .017 * math.cos(u * math.pi / 2) ** .6 * (.75 + .25 * v))), 12, 12, live, k); box((.0030, .020, .0050), (s * .0318, -.002, .0185), dk, bev=.001)
                box((.0022, .010, .0024), (s * .010, .012, lerp_(S_['h'], .42) * .88 + .0105), trim[k], (0, 0, s * .2), .0006)
            a_, b_, c_, y_, z_ = S_['can']; ball((a_, b_, c_), (0, y_, z_ - .002), glass, (.10, 0, 0), 4); box((.0016, b_ * 1.5, .0012), (0, y_, z_ + c_ * .93 - .0012), trim[k], (.10, 0, 0), .0004)
            wy = -.058; wz = (.052, .050, .047)[k]; ww = (.076, .080, .072)[k]
            for s in (-1, 1): box((.0028, .013, .020), (s * .019, wy + .004, wz - .010), trim[k], (-.25, 0, 0), .0007)
            sheet(lambda u, v: Vector(((u - .5) * ww, wy + .010 - v * .021, wz + (.0045 * v * v) + (.0035 * abs(2 * u - 1) ** 6 if k == 0 else 0))), 24, 8, wing_, .0016, uv=lambda u, v: ((k + .02 + .96 * u) / 3, .04 + .92 * (1 - v)))
            for s in (-1, 1): box((.0020, .025, (.015, .020, .012)[k]), (s * ww / 2, wy, wz + .002), trim[k], (.12, 0, 0), .0007)
            # 바탕 틀, 범퍼, 굴림쇠
            box((.044, .112, .0060), (0, 0, .0095), dk, bev=.0018); box((.018, .118, .0090), (0, 0, .0110), dk, bev=.0020); [cyl(.0016, .068, (0, y, .0130), stl, (0, math.pi / 2, 0), n=14, bev=.0003) for y in (WY, -WY)]
            tube([(-.0445, .0690, .0105), (-.030, .0745, .0105), (0, .0765, .0105), (.030, .0745, .0105), (.0445, .0690, .0105)], .0042, dk, 12, 6, True, .62); box((.020, .022, .0050), (0, .064, .0100), dk, bev=.0012)
            tube([(-.0430, -.0700, .0105), (-.020, -.0725, .0105), (.020, -.0725, .0105), (.0430, -.0700, .0105)], .0036, dk, 12, 6, True, .62); box((.022, .018, .0050), (0, -.064, .0100), dk, bev=.0012)
            for x, y, rr in ((.0440, .0690, .0066), (-.0440, .0690, .0066), (.0428, -.0700, .0056), (-.0428, -.0700, .0056)): cyl(rr, .0052, (x, y, .0160), ro[k], n=28, bev=.0008); cyl(rr * .62, .0056, (x, y, .0160), stl if k == 1 else dk, n=20, bev=.0004); cyl(.0020, .0110, (x, y, .0150), stl, n=12, bev=.0004)
        part('car%d' % k, r.o, (0, 0, 0), ((k - 1) * .16, .10, 0))
    # ── 바퀴 ── 고무, 스펀지, 큰 바퀴. 축이 x
    for k, (R, w, tc, hc, rg) in enumerate(((.0130, .0110, '#1b1b1e', '#2fae4a', .62), (.0136, .0140, '#23211f', '#f2c21c', .95), (.0158, .0095, '#1b1b1e', '#e8e4da', .60))):
        ty = rubber('ty%d' % k, tc, 0) if k == 1 else P_('ty%d' % k, tc, rg, .3); hb = P_('hb%d' % k, hc, .25)
        with rec() as r:
            rr = .0004 if k == 1 else .0022; lathe([(R * .70, -w / 2), (R - rr, -w / 2), (R - rr * .3, -w / 2 + rr * .3), (R, -w / 2 + rr), (R, w / 2 - rr), (R - rr * .3, w / 2 - rr * .3), (R - rr, w / 2), (R * .70, w / 2), (R * .66, w / 2 - .001), (R * .66, -w / 2 + .001), (R * .70, -w / 2)], (0, 0, 0), ty, 56, (0, math.pi / 2, 0))
            if k == 0: [box((w * .5, .0009, .0009), (0, math.cos(i / 28 * TAU) * R, math.sin(i / 28 * TAU) * R), ty, (i / 28 * TAU, 0, 0), .0002) for i in range(28)]
            lathe([(R * .70, -w * .46), (R * .70, w * .46), (R * .60, w * .46), (R * .56, w * .20), (R * .56, -w * .46), (R * .70, -w * .46)], (0, 0, 0), hb, 48, (0, math.pi / 2, 0)); cyl(.0032, w * .86, (0, 0, 0), hb, (0, math.pi / 2, 0), n=20, bev=.0005)
            n = (5, 3, 6)[k]; [box((w * .22, .0030 if k != 1 else .0056, R * .52), (w * .22, math.cos(i / n * TAU) * R * .32, math.sin(i / n * TAU) * R * .32), hb, (i / n * TAU - math.pi / 2, 0, 0), .0006) for i in range(n)]
            for i in range(6): cyl(.0014, .0004, (w * .44, 0, 0), stl, (0, math.pi / 2, 0), n=6, bev=.0001) if i == 0 else None
        part('wh%d' % k, r.o, (0, 0, 0), (-.10 + k * .05, -.02, .02))
    # ── 모터 ── 그냥, 검은, 금색
    for k, (c, e, ro_) in enumerate((('#b9bfc4', '#e8e4da', .2), ('#26262b', '#d8322a', .24), ('#d2a02c', '#2a56c8', .18))):
        a = shiny('mo%d' % k, c, ro_); b = P_('me%d' % k, e)
        with rec() as r:
            o = cyl(.0100, .0200, (0, 0, .0076), a, (0, math.pi / 2, 0), n=48, bev=.0014); [setattr(v, 'co', Vector((v.co.x, v.co.y, max(.0001, min(.0152, v.co.z))))) for v in o.data.vertices]
            cyl(.0074, .0050, (-.0120, 0, .0076), b, (0, math.pi / 2, 0), n=36, bev=.0008); cyl(.0031, .0030, (.0112, 0, .0076), a, (0, math.pi / 2, 0), n=20, bev=.0004); cyl(.0010, .0110, (.0170, 0, .0076), stl, (0, math.pi / 2, 0), n=12, bev=.0002); cyl(.0030, .0040, (.0190, 0, .0076), b, (0, math.pi / 2, 0), n=16, bev=.0004)
            [box((.0010, .0030, .0060), (-.0150, s * .0050, .0076), shiny('cu', '#c98a4a', .25), bev=.0002) for s in (-1, 1)]; box((.0060, .0044, .0004), (0, 0, .0153), b, bev=.0001)
        part('mo%d' % k, r.o, (0, 0, 0), (.07 + k * .05, -.02, 0))
    # 건전지. 노란 새것, 낡은 것
    for k, (a, b) in enumerate((('#f0c020', '#1c1c22'), ('#8c9a92', '#4a4f4c'))):
        with rec() as r: cyl(.0070, .0320, (-.0060, 0, .0070), P_('ba%d' % k, a), (0, math.pi / 2, 0), n=36, bev=.0006); cyl(.0070, .0150, (.0175, 0, .0070), P_('bb%d' % k, b), (0, math.pi / 2, 0), n=36, bev=.0006); cyl(.0026, .0020, (.0258, 0, .0070), stl, (0, math.pi / 2, 0), n=16, bev=.0004); cyl(.0060, .0010, (-.0223, 0, .0070), stl, (0, math.pi / 2, 0), n=24, bev=.0003)
        part('bat%d' % k, r.o, (0, 0, 0), (.08 + k * .07, -.06, 0))


# ── 트랙 ── 세 줄짜리 타원. 뒤쪽 곧은 길에서 자리를 바꿈(안쪽 줄이 다리를 타고 바깥으로). 숫자는 MiniTrack.cs랑 맞출 것
TR = [.6585, .5395, .4205]; TX = .81; TA, TB = .81, -.45; HB = .080; HWALL = .050
def sm(t): t = max(0, min(1, t)); return t * t * (3 - 2 * t)
def swap(k, x):
    """자리 바꾸는 데. x는 .81에서 -.45로 감. (안쪽 거리, 높이)"""
    d = TA - x; q = sm((d - .30) / .66); return TR[k] + (TR[(k + 1) % 3] - TR[k]) * q, (HB * min(sm(d / .32), sm((TA - TB - d) / .32)) if k == 2 else 0)


def track():
    C = {n: plastic('tk' + n, c, .34, i, .55) for i, (n, c) in enumerate(dict(p='#d42a5e', o='#f0861c', g='#27a05a', t='#1c9c98', y='#b8c832').items())}; wt = plastic('tkw', '#f4f1e8', .4, 7); bk = plastic('tkb', '#26262a', .45, 8)
    def run(pts, prof, mat):
        """길을 따라 단면을 밀어 뽑음. pts는 (자리, 왼쪽 방향, 높이)"""
        vs, fs, m, n = [], [], len(prof), len(pts)
        for p, nn, h in pts: vs += [(p.x + nn.x * o, p.y + nn.y * o, h + z) for o, z in prof]
        for i in range(n - 1): fs += [(i * m + j, i * m + (j + 1) % m, (i + 1) * m + (j + 1) % m, (i + 1) * m + j) for j in range(m)]
        fs += [tuple(range(m)), tuple((n - 1) * m + j for j in reversed(range(m)))]; o = obj('run', vs, fs, mat, False); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free(); return o
    e = .0575; t = .002
    def three():   # 줄 셋이 붙은 단면. 가운데 줄이 0
        p = [(-.119 - e - 2 * t, -.004), (-.119 - e - 2 * t, HWALL)]
        for c in (-.119, 0, .119): p += [(c - e, HWALL), (c - e, 0), (c + e, 0), (c + e, HWALL)]
        return p + [(.119 + e + 2 * t, HWALL), (.119 + e + 2 * t, -.004)]
    P3 = three(); one = [(-e - t * .95, -.004), (-e - t * .95, HWALL), (-e, HWALL), (-e, 0), (e, 0), (e, HWALL), (e + t * .95, HWALL), (e + t * .95, -.004)]; R = TR[1]
    arc = lambda cx, a0, a1, n=14: [(Vector((cx + math.cos(a) * R, math.sin(a) * R, 0)), Vector((math.cos(a), math.sin(a), 0)), 0) for a in [a0 + (a1 - a0) * i / n for i in range(n + 1)]]
    lineX = lambda x0, x1, y: [(Vector((x0 + (x1 - x0) * i / 4, y, 0)), Vector((0, 1 if y > 0 else -1, 0)), 0) for i in range(5)]
    gap = .0012; seams = []
    for i, c in enumerate('opop'): a0 = math.pi / 2 + i * math.pi / 4; run(arc(-TX, a0 + gap, a0 + math.pi / 4 - gap), P3, C[c]); run(arc(TX, a0 + math.pi + gap, a0 + math.pi * 1.25 - gap), P3, C[c]); seams += [(Vector((-TX + math.cos(a0) * R, math.sin(a0) * R, 0)), a0), (Vector((TX - math.cos(a0) * R, -math.sin(a0) * R, 0)), a0 + math.pi)]
    for i, c in enumerate('gtg'): x0 = -TX + i * .54; run(lineX(x0 + gap, x0 + .54 - gap, -R), P3, C[c]); seams.append((Vector((x0, -R, 0)), -math.pi / 2))
    seams.append((Vector((TX, -R, 0)), -math.pi / 2)); run(lineX(TB - gap, -TX + gap, R), P3, C['g']); seams += [(Vector((TB, R, 0)), math.pi / 2), (Vector((TX, R, 0)), math.pi / 2)]
    for k in range(3):   # 자리 바꾸는 데. 줄마다 따로
        n = 72; pts = []
        for i in range(n + 1):
            x = TA - gap - (TA - TB - 2 * gap) * i / n; y, h = swap(k, x); y2, _ = swap(k, x - .001); d = Vector((-.001, y2 - y, 0)).normalized(); pts.append((Vector((x, y, 0)), Vector((-d.y, d.x, 0)) * -1, h))
        run(pts, one, C['y'] if k == 2 else C['t'])
    for x, w in ((.42, .10), (.18, .16), (-.06, .10)): y, h = swap(2, x); [box((.016, .006, h), (x, y + s * (.0615), h / 2 - .003), C['y'], bev=.0015) for s in (-1, 1)]
    for p, a in seams:   # 이음매 걸쇠
        nn = Vector((math.cos(a), math.sin(a), 0)); [box((.010, .026, .020), tuple(p + nn * s * (.119 + e + .0065) + Vector((0, 0, .016))), bk, (0, 0, a), .0015) for s in (-1, 1)]
    for k in range(3):   # 출발선 바둑무늬, 화살표
        for i in range(8):
            for j in range(2): box((.013, .0138, .0006), (-.60 + (j - .5) * .013, TR[k] - .0483 + i * .0138, .0003), wt if (i + j) % 2 else bk, bev=0)
        for x in (-.27, .27): [box((.034, .008, .0006), (x - .010, -TR[k] + s * .011, .0003), wt, (0, 0, s * .75), 0) for s in (-1, 1)]
    ply = wood('ply', '#d9b98a', '#b08a58', 'x', .6, 1.2); box((3.36, 1.70, .012), (0, .085, -.0105), ply, bev=.002)
    cb = cardb('cbx'); tape = plastic('tp', '#c9a66a', .25, 3)
    for x, y, a, w, d in ((-1.32, -.42, .05, .52, .40), (-.45, -.48, -.04, .56, .38), (.50, -.44, .06, .50, .42), (1.30, -.46, -.06, .54, .40), (-1.25, .52, -.05, .50, .42), (-.35, .55, .04, .54, .40), (.55, .54, -.03, .52, .42), (1.32, .50, .07, .50, .40)):
        box((w, d, .262), (x, y, -.0165 - .131), cb, (0, 0, a), .006, 3); q = Matrix.Rotation(a, 3, 'Z'); box((w + .001, .050, .264), tuple(Vector((x, y, -.0165 - .131))), tape, (0, 0, a), .006, 3); box((w * .5, .002, .10), tuple(Vector((x, y, -.15)) + q @ Vector((0, -d / 2 - .0005, 0))), tape, (0, 0, a), .0005) if False else None
    for y in (-.62, .62): pass


def cardb(name):
    g = Graph(name); x, y, z = g.xyz(); n = g.noise(5, 5, .6); f = g.noise(1, 3, .6, v=g.sc((8, 8, 170))); c = g.mix('#b98a55', '#9c7040', g.step(n, .36, .7)); c = g.mix(c, '#c99c66', g.step(f, .45, .6) * .35); c = g.mix(c, '#6a4a2a', g.step(g.noise(3, 5, .7, v=g.warp(.2, 4)), .60, .74) * .4); c = g.mix(c, '#d9b88a', g.edge(.012, 22, .44, .68) * .6); c = g.mix(c, '#3a2a1c', g.step(g.dirt(.10), .35, .95) * .55); return g.done(c, .82, 0, f * .2 + n * .3, .001, .003)


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    if prev:
        lo = -.29 if what == 'track' else -.0005; obj('g', [(-3, -3, lo), (3, -3, lo), (3, 3, lo), (-3, 3, lo)], [(0, 1, 2, 3)], concrete('gr'))
        v = dict(jiu=((.02, -.16, .17), (0, 0, .008), 46), baduk=((.05, -.42, .52), (0, .09, 0), 52), crate=((.5, -.7, .6), (0, 0, .13), 40), mini=((-.10, -.24, .28), (-.005, .035, .012), 58), track=((.7, -2.9, 1.5), (0, 0, -.05), 52))[what]
        if what == 'track' and os.environ.get('FAR'): v = ((-.2, 1.7, .7), (.1, .4, .02), 46)
        preview(A[-1], *v, (1600, 1000), 32, power=2.6)
    else:
        o = join(what, obs); soft(o, 42); bake(o, what, 4096 if what in ('mini', 'track') else 2048, 14, floor=what == 'crate'); one_material(o, what); L = split(o) if PARTS else [o]; export(what, [q for q in L if len(q.data.polygons)])
