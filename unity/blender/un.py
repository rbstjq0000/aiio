# 학교 운동장: 바닥(unG), 학교(unA), 스탠드랑 담장이랑 놀이 기구(unB), 본부석(unT), 운동회 물건(unP)
# 미리 보기: PV=폴더 ./run.sh un.py unG unA unB unT unP   뽑기: ./run.sh un.py unG unA unB unT unP
# 가운데가 (0, 0), 앞(-y)이 스탠드, 뒤(+y)가 학교. 트랙은 곧은 데 반쪽이 A, 안쪽 반지름 R0, 네 줄
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys4 import *
import nol, ground
from mun import brickw
from nol import pipe, PT
pi = math.pi; A_, R0, LW = 10.0, 5.6, 1.15; X0, X1, Y0, Y1 = -30, 30, -19, 21; rr = random.Random(12); V = Vector


def yard():
    g = Graph('yard'); x, y, z = g.xyz(); big = g.noise(.22, 5, .6); mid = g.noise(2.2, 6, .68); fine = g.noise(90, 4, .8); drag = g.noise(6, 4, .6, v=g.sc((.22, 2.6, 1)))
    col = g.mix('#d3b88b', '#b99a6b', g.step(big, .36, .66)); col = g.mix(col, '#e4d2aa', g.step(mid, .50, .74) * .5); col = g.mix(col, '#a5875b', g.step(drag, .50, .74) * .30); col = g.mix(col, '#947650', g.step(fine, .56, .74) * .32)
    ab = lambda v: g.math('ABSOLUTE', v); hy = lambda a, b: g.math('SQRT', a * a + b * b); nn = (g.noise(7, 4, .7) - .5) * .035; dust = g.noise(30, 5, .8); gap = g.step(g.noise(1.1, 4, .7), .30, .42)
    d = hy(g.mx(ab(x) - A_, 0.0), y); L = None      # 가운데 줄에서 떨어진 거리
    def ln(q, w=.030): return g.step(ab(q + nn), w + .022, w - .006)
    def on(a): nonlocal L; L = a if L is None else g.mx(L, a)
    for i in range(5): on(ln(d - (R0 + i * LW)))
    band = g.step(0.0 - y, R0 - .02, R0) * g.step(0.0 - y, R0 + 4 * LW + .02, R0 + 4 * LW)
    on(ln(x) * band); [on(ln(ab(x) - q, .024) * band) for q in (12.0,)]                                  # 결승선, 곧은 길 양 끝
    on(ln(hy(x, y) - 1.7)); on(ln(x, .024) * g.step(ab(y), 1.05, 1.0)); on(ln(ab(x) - 2.0, .024) * g.step(ab(y), .85, .80))      # 줄다리기 가운데 금
    [on(ln(hy(x - s * 4.6, y - 1.2) - 2.1)) for s in (-1, 1)]                                              # 박 밑 동그라미
    k = L * g.step(dust, .20, .46) * (.35 + .65 * gap); halo = g.step(d - R0, -.3, .0) * 0 + 0
    col = g.mix(col, '#f4f0e4', k * .93); sp = g.step(g.cell(14, rand=1), .10, .05) * g.step(g.noise(1.6, 3), .52, .64); col = g.mix(col, '#efe9da', sp * .4)
    foot = g.step(g.cell(3.1, v=g.sc((1, 1.9, 1)), rand=1), .16, .08) * g.step(g.noise(.7, 4), .44, .58); col = g.mix(col, '#a98a5e', foot * .35); peb = g.step(g.cell(22, rand=1), .12, .07) * g.step(g.noise(2, 3), .5, .6); col = g.mix(col, '#8f8678', peb * .6)
    wet = g.step(g.noise(.35, 6, .65, v=g.warp(.5, 1.0)), .64, .76); col = g.mix(col, '#a08458', wet * .4); far = g.step(ab(y), 17.0, 19.0); col = g.mix(col, '#a79673', far * .4)
    return g.done(col, .94, 0, mid * .7 + fine * .12 + drag * .4 + peb * .3 - foot * .5 + k * .10, .025, 0)


def unA():
    """학교. 4층, 아래는 벽돌색. 가운데 현관이랑 시계, 국기 게양대, 화단"""
    XA, XB, Y, HH = -27, 27, 21.6, 13.8; b = plaster('sb', '#ece0c4', '#c47a5c', 3.4, .8, 9, HH); con = concrete('con', '#b9ae9c', '#8d816d', 3); wf = metal('wf', '#e2e2da', .12, .4, 2, .3, .3); gl = plastic('wg', '#40596a', .08, 3, .3); cu = plastic('cur', '#d8d2b4', .8, 4, .5); dk = metal('dk', '#3c4a44', .3, .5, 5)
    box((XB - XA, 6, HH), (0, Y + 3, HH / 2 - .2), b, bev=0); box((XB - XA + .5, 6.5, .40), (0, Y + 3, HH), con, bev=.03); box((9.0, 2.2, 1.9), (0, Y + 2.0, HH + 1.0), b, bev=.01); box((9.4, 2.6, .22), (0, Y + 2.0, HH + 2.0), con, bev=.02)
    for f in range(4):
        z = 1.95 + f * 3.3; box((XB - XA, .34, .18), (0, Y - .10, z + 1.55), con, bev=.01); box((XB - XA, .22, .10), (0, Y - .06, z - 1.02), con, bev=.01)
        for i in range(18):
            x = XA + 1.55 + i * 2.99
            if f == 0 and 7 <= i <= 10: continue
            box((2.36, .05, 1.86), (x, Y - .02, z), gl, bev=0)
            if rr.random() < .4: box((.34, .02, 1.8), (x + rr.choice((-1, 1)) * .95, Y - .046, z), cu, bev=0)
            [box((.06, .10, 1.92), (x + q * 1.18, Y - .05, z), wf, bev=0) for q in (-1, -.5, 0, .5, 1)]; [box((2.42, .10, .06), (x, Y - .05, z + q), wf, bev=0) for q in (-.93, .30, .93)]
    # 현관
    box((7.6, 2.6, .30), (0, Y - 1.3, 3.25), con, bev=.02); [cyl(.20, 3.1, (s * 3.4, Y - 2.3, 1.55), con, n=20) for s in (-1, 1)]; [box((7.0 - i * .5, .9 - i * .3, .16), (0, Y - .45 - i * .0, .08 + i * .16), con, bev=.01) for i in range(2)]
    [box((1.45, .06, 2.4), (q, Y - .06, 1.5), gl, bev=0) for q in (-2.3, -.78, .78, 2.3)]; [box((.09, .12, 2.5), (q, Y - .09, 1.5), dk, bev=0) for q in (-3.05, -1.54, 0, 1.54, 3.05)]; box((6.2, .12, .10), (0, Y - .09, 2.76), dk, bev=0)
    card(6.4, .70, (0, Y - 2.62, 3.25), label('bn0', 'un_bonbu.png', .6, aged=.2), (0, 0, 0), nu=1, nv=1) if False else None
    cl = label('clk', 'clock.png', .3, aged=.05); lathe([(0, 0), (.92, 0), (.98, .04), (.98, .10), (.90, .12)], (0, Y - .04, HH + 1.0), wf, 40, (pi / 2, 0, 0)); card(1.7, 1.7, (0, Y - .17, HH + 1.0), cl, (0, 0, 0), nu=1, nv=1)
    # 물받이 홈통, 게양대, 화단
    [pipe([(x, Y - .12, HH - .3), (x, Y - .12, .1)], .055, wf, 8) for x in (-26.6, -13.6, 13.6, 26.6)]; st = metal('wh', '#e4e4de', .3, .4, 7)
    [pipe([(-9.6 + i * 1.3, 18.9, 0), (-9.6 + i * 1.3, 18.9, 8.8 if i == 1 else 8.1)], lambda t: .045 - .018 * t, st, 10) for i in range(3)]; [ball(.07, (-9.6 + i * 1.3, 18.9, 8.85 if i == 1 else 8.15), metal('gd', '#d8b04a', .1, .3, 8)) for i in range(3)]; box((4.2, .9, .34), (-8.3, 18.9, .17), con, bev=.02)
    hb = leaf('hb', '#4c7f35', '#8bb552')
    for x0, x1 in ((-26, -12), (12, 26), (-6.2, -4.6), (4.6, 10.8)):
        box((x1 - x0, .16, .28), ((x0 + x1) / 2, 19.7, .14), con, bev=.02); n = int((x1 - x0) / .62)
        for i in range(n): c = V((x0 + .4 + i * .62, 20.35 + rr.uniform(-.1, .1), .42)); ball((.42, .40, .40 + rr.uniform(0, .10)), c, hb, sub=3, f=lambda p, i=i: p * (1 + .10 * mnoise.noise(p * 9 + V((i, 0, 0)))))


def slide():
    """미끄럼틀 위에 점수판을 올려 둔 것"""
    bl, rd, ye = PT('sl0', '#2c69b4', 11), PT('sl1', '#c93c2c', 12), PT('sl2', '#e2ae33', 13); st = nol.steel('sls', '#a7adb0', .5, 15); X, Y = 14.6, 14.2
    for sx in (-.42, .42):
        pipe([(X + sx, Y + .5, 0), (X + sx, Y + .5, 2.9)], .030, bl); pipe([(X + sx, Y - .5, 0), (X + sx, Y - .5, 2.9)], .030, bl); pipe([(X + sx, Y + .5, 2.9), (X + sx, Y - .5, 2.9)], .026, bl)
        pipe([(X + sx, Y + .55, 2.0), (X + sx, Y + 1.7, 0)], .028, rd)
    [pipe([(X - .42, Y + .55 + 1.15 * (i + .5) / 7, 2.0 - 2.0 * (i + .5) / 7), (X + .42, Y + .55 + 1.15 * (i + .5) / 7, 2.0 - 2.0 * (i + .5) / 7)], .019, ye) for i in range(7)]; box((.90, 1.06, .05), (X, Y, 1.98), st, bev=.01)
    sf = lambda u, v: V((X + .46 + v * 3.3, Y + (u - .5) * .62, .24 + 1.76 * (1 - ss_(v, .0, .92)))); sheet(sf, 8, 24, st, .012)
    [tube([sf(q, i / 20) + V((0, (q - .5) * .10, .10)) for i in range(21)], .026, rd, 10) for q in (0, 1)]
    wd = wood('bw', '#b98350', '#7a4a28', 'x', .6, 1.2); lb = label('sbd', 'un_board.png', .7, aged=.12); box((2.72, .06, 1.56), (X, Y - .60, 3.35), wd, bev=.01); card(2.6, 1.46, (X, Y - .636, 3.35), lb, (0, 0, 0), nu=1, nv=1); [box((.07, .07, 2.1), (X + s * 1.0, Y - .54, 2.95), wd, bev=.006) for s in (-1, 1)]


def ss_(x, a, b): t = max(0, min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t)


def unB():
    con = concrete('scn', '#bfb5a2', '#94886f', 4, 1.1); con2 = concrete('scn2', '#a99e8a', '#80745f', 6, 1.2); gr = metal('gf', '#2f7a52', .4, .5, 2); pl = plaster('sw', '#e9dfc4', '#6fa58a', .62, 1.0, 4, 1.5); br = brickw('gb', seed=6)
    # 스탠드 네 단. 가운데랑 양 끝에 계단
    for i in range(4):
        z = .38 * (i + 1); y = -12.4 - i * .88
        for x0, x1 in ((-17.4, -1.1), (1.1, 17.4)): box((x1 - x0, .90, z), ((x0 + x1) / 2, y - .44, z / 2), con, bev=.018); box((x1 - x0, .10, .05), ((x0 + x1) / 2, y - .02, z - .02), con2, bev=.008)
        [box((2.2, .46, z - .19), (0, y - .22, (z - .19) / 2), con2, bev=.012), box((2.2, .46, z), (0, y - .66, z / 2), con2, bev=.012)]
    box((36, .5, 1.62), (0, -16.15, .81), con2, bev=.02)
    def fence(a, b, z=0):
        a, b = V((*a, z)), V((*b, z)); d = b - a; n = max(1, round(d.length / 2)); m = int(d.length / .135)
        [pipe([a.lerp(b, i / n), a.lerp(b, i / n) + V((0, 0, 1.25))], .030, gr, 8) for i in range(n + 1)]; [pipe([a + V((0, 0, h)), b + V((0, 0, h))], .019, gr, 6) for h in (.16, 1.12)]; [pipe([a.lerp(b, (i + .5) / m) + V((0, 0, .16)), a.lerp(b, (i + .5) / m) + V((0, 0, 1.12))], .0075, gr, 4) for i in range(m)]
    fence((-18, -16.3), (18, -16.3), 1.62)
    for x0, x1 in ((-30, -18), (18, 20.0), (24.4, 30)): box((x1 - x0, .24, 1.25), ((x0 + x1) / 2, -16.6, .60), pl, bev=.01); box((x1 - x0 + .04, .32, .08), ((x0 + x1) / 2, -16.6, 1.26), con, bev=.012); fence((x0 + .1, -16.6), (x1 - .1, -16.6), 1.26)
    for x in (20.2, 24.2): box((.72, .72, 2.5), (x, -16.6, 1.25), br, bev=.01); box((.90, .90, .14), (x, -16.6, 2.55), con, bev=.02); ball(.15, (x, -16.6, 2.74), plastic('gl0', '#efe9d2', .3))
    gb = label('gate', 'gate.png', .3, aged=.2); card(.30, 1.35, (20.2, -16.22, 1.45), gb, (0, 0, math.pi), nu=2, nv=2)
    for s in (-1, 1): box((.24, 38, 1.25), (s * 29.6, 2.6, .60), pl, bev=.01); box((.32, 38, .08), (s * 29.6, 2.6, 1.26), con, bev=.012); fence((s * 29.6, -16.2), (s * 29.6, 21), 1.26)
    slide()
    # 철봉 셋이랑 늑목
    bl, rd, ye = PT('pb', '#3a76b8', 21), PT('pr', '#c4452f', 22), PT('py', '#dcae3c', 23); st = nol.steel('pst', '#a9aeb0', .6, 25)
    for i, h in enumerate((1.15, 1.45, 1.8)): x0 = -20.8 + i * 1.5; pipe([(x0, 14.6, 0), (x0, 14.6, h + .06)], .036, (bl, rd, ye)[i]); pipe([(x0 + 1.5, 14.6, 0), (x0 + 1.5, 14.6, (1.45, 1.8, 1.8)[i] + .06)], .036, (rd, ye, ye)[i]); pipe([(x0, 14.6, h), (x0 + 1.5, 14.6, h)], .017, st)
    for i in range(3): pipe([(-14.6 + i * .95, 14.8, 0), (-14.6 + i * .95, 14.8, 2.5)], .034, (rd, ye, bl)[i])
    [pipe([(-14.6, 14.8, .3 + k * .30), (-12.7, 14.8, .3 + k * .30)], .017, (ye, bl, rd)[k % 3]) for k in range(8)]
    # 학부모 돗자리랑 도시락
    mats_ = [('#4f8fc4', '#e9e2cc'), ('#d8674f', '#f0e3bf'), ('#5fa36a', '#efe6c4')]; tw = shiny('ts', '#c9cdcf', .28); rc = tiny('rice', '#1f2a22', .7); rw = tiny('ricew', '#f6f1e2', .6); eg = tiny('egg', '#e9b384', .5); ye2 = tiny('dan', '#f0c23a', .5); rdp = plastic('basket', '#d8413a', .4, 31, .4); cyd = plastic('cidr', '#3f9a5c', .10, 32, .1); clo = dusty('bojagi', '#d2497a', .9, 500, 0, .2)
    for k, (x, y, a) in enumerate(((-22.6, -5.2, .15), (-22.9, -.4, -.1), (-22.4, 4.4, .2), (22.8, -4.4, -.15), (22.5, .6, .12), (22.9, 5.6, -.05))):
        c1, c2 = mats_[k % 3]; g = Graph('mt%d' % k); u, v, _ = g.xyz(g.uv('lab')); ck = g.step(g.math('ABSOLUTE', g.math('FRACT', u * 7) - .5), .25, .24) * .5 + g.step(g.math('ABSOLUTE', g.math('FRACT', v * 5) - .5), .25, .24) * .5; m = g.done(g.mix(c1, c2, ck), .7, 0, g.noise(4, 4) * .4, .01, 0); ca, sa = math.cos(a), math.sin(a); W = lambda p, z=0, x=x, y=y, ca=ca, sa=sa: V((x + p[0] * ca - p[1] * sa, y + p[0] * sa + p[1] * ca, z))
        sheet(lambda u, v: W(((u - .5) * 2.9, (v - .5) * 2.1), .012 + .010 * mnoise.noise(V((u * 5, v * 4, k)))), 28, 20, m, .003)
        for j in range(2):
            o = W((-.35 + j * .62, .10 - j * .22)); box((.34, .25, .05), o + V((0, 0, .045)), tw, (0, 0, a), bev=.012); [box((.30, .21, .01), o + V((0, 0, .066)), rw, (0, 0, a), bev=.002)]
            for q in range(15): p = W((-.35 + j * .62 - .115 + (q % 5) * .057, .10 - j * .22 - .060 + (q // 5) * .060)); cyl(.0245, .030, p + V((0, 0, .082)), rc, n=14, bev=.003); cyl(.0205, .003, p + V((0, 0, .0985)), rw, n=12, bev=0); cyl(.0075, .003, p + V((.003, .002, .1005)), ye2, n=8, bev=0)
        o = W((.62, .42)); lathe([(0, 0), (.15, 0), (.19, .10), (.195, .11), (.175, .11), (.14, .02), (0, .02)], o + V((0, 0, .015)), rdp, 24); [ball((.034, .034, .043), o + V((math.cos(q * 1.25) * .075, math.sin(q * 1.25) * .075, .07)), eg) for q in range(5)]; ball((.036, .036, .045), o + V((0, 0, .10)), eg)
        for q in range(2): o = W((-.85 + q * .13, .55)); lathe([(0, 0), (.032, 0), (.034, .01), (.034, .14), (.020, .19), (.0125, .215), (.0125, .235), (0, .235)], o + V((0, 0, .015)), cyd, 20)
        o = W((.95, -.62)); ball((.17, .15, .10), o + V((0, 0, .10)), clo, sub=3, f=lambda p: p * (1 + .06 * mnoise.noise(p * 20))); [tube([o + V((0, 0, .19)), o + V((s * .05, 0, .25)), o + V((s * .11, .02, .22))], lambda t: .022 * (1 - t * .5), clo, 8, 4) for s in (-1, 1)]


def tent(x, y, w, d, k):
    """천막. 쇠 파이프에 흰 천, 앞뒤로 물결 자락"""
    st = nol.steel('tst', '#aeb3b5', .5, 41); cv = canvas('tcv%d' % k, '#f3efe3', '#e9e4d4', 2, x, w, d); H, HP = 2.25, 3.15
    for sx in (-1, 1):
        for sy in (-1, 1): pipe([(x + sx * w / 2, y + sy * d / 2, 0), (x + sx * w / 2, y + sy * d / 2, H)], .026, st); box((.16, .16, .02), (x + sx * w / 2, y + sy * d / 2, .01), st, bev=.003)
        pipe([(x + sx * w / 2, y - d / 2, H), (x + sx * w / 2, y, HP), (x + sx * w / 2, y + d / 2, H)], .020, st)
    [pipe([(x - w / 2, y + q * d / 2, z), (x + w / 2, y + q * d / 2, z)], .020, st) for q, z in ((-1, H), (1, H), (0, HP))]
    for s in (-1, 1): sheet(lambda u, v, s=s: V((x + (u - .5) * (w + .16), y + s * (1 - v) * (d / 2 + .06), HP + .03 - (HP - H) * (1 - v) - .10 * math.sin(v * pi) * math.sin(u * pi) - .012 * math.sin(u * w * 9))), 40, 14, cv, .004)
    for s in (-1, 1): sheet(lambda u, v, s=s: V((x + (u - .5) * (w + .16), y + s * (d / 2 + .06 + .012 * math.sin(u * w * 13)), H + .03 - v * (.24 + .045 * abs(math.sin(u * w * 3.6))))), 80, 6, cv, .003)


def unT():
    con = concrete('ccn', '#c3b9a6', '#968b75', 7, 1.0); st = metal('jr', '#d8d6cc', .4, .4, 42); rf = metal('jrf', '#3f7f9c', .8, .5, 43, 1.0)
    # 조회대
    box((6.4, 3.0, 1.05), (0, 15.6, .525), con, bev=.02); [box((1.6, .32, .21 * (5 - i)), (s * 2.3, 13.94 - i * .30, .105 * (5 - i)), con, bev=.01) for i in range(5) for s in (-1, 1)]
    [pipe([(sx * 3.0, 15.6 + sy * 1.3, 1.05), (sx * 3.0, 15.6 + sy * 1.3, 3.9)], .055, st, 12) for sx in (-1, 1) for sy in (-1, 1)]; box((7.0, 3.7, .10), (0, 15.6, 3.98), rf, bev=.01); box((7.1, .08, .26), (0, 13.76, 3.94), rf, bev=.01)
    for x0, x1 in ((-1.4, 1.4),): pipe([(x0, 14.15, 1.05), (x0, 14.15, 1.95)], .024, st); pipe([(x1, 14.15, 1.05), (x1, 14.15, 1.95)], .024, st); [pipe([(x0, 14.15, z), (x1, 14.15, z)], .018, st) for z in (1.5, 1.95)]
    card(6.8, .76, (0, 13.70, 3.50), label('bnr', 'un_banner.png', .8, aged=.10), (0, 0, 0), nu=30, nv=3, bend=.0)
    # 마이크랑 교탁
    wd = wood('gt', '#a9713f', '#6d4023', 'z', .5, .8); box((.9, .5, 1.0), (0, 14.75, 1.55), wd, bev=.01); box((1.0, .58, .05), (0, 14.75, 2.07), wd, bev=.01); bk = plastic('mic', '#1e2024', .4, 44, .3); pipe([(0, 14.62, 2.09), (0, 14.56, 2.30), (0, 14.46, 2.36)], .008, bk, 8); ball((.022, .030, .022), (0, 14.44, 2.365), bk)
    # 천막 셋이랑 책상
    for k, x in enumerate((-7.0, 7.4)): tent(x, 14.6, 5.6, 3.0, k)
    cl = dusty('tcl', '#2f6a56', .9, 700, 0, .2); cl2 = dusty('tcl2', '#f1ece0', .9, 700, 0, .2); fold = plastic('fl', '#8f5a34', .3, 45, .4); leg_ = nol.steel('tlg', '#8f9496', .5, 46)
    for x in (-8.3, -6.4, 6.4, 8.3):
        box((1.8, .62, .03), (x, 13.9, .72), fold, bev=.006); [pipe([(x + sx * .82, 13.9 + sy * .24, 0), (x + sx * .82, 13.9 + sy * .24, .71)], .014, leg_, 8) for sx in (-1, 1) for sy in (-1, 1)]; c = cl if x < 0 else cl2
        sheet(lambda u, v, x=x: V((x + (u - .5) * 1.86, 13.57 - .012 * math.sin(u * 38) * v, .745 - v * .62)), 60, 10, c, .003); box((1.86, .68, .006), (x, 13.9, .742), c, bev=.001)
        for q in range(3): cx = x - .62 + q * .62; box((.42, .40, .035), (cx, 14.62, .44), plastic('ch', '#c8503c', .4, 47, .3), bev=.012); box((.42, .03, .34), (cx, 14.82, .68), plastic('ch', '#c8503c'), (-.12, 0, 0), bev=.012); [pipe([(cx + sx * .18, 14.62 + sy * .17, 0), (cx + sx * .18, 14.62 + sy * .17, .43)], .011, leg_, 6) for sx in (-1, 1) for sy in (-1, 1)]
    card(2.3, .56, (7.4, 13.02, 2.52), label('bbs', 'un_bonbu.png', .8, aged=.1), (0, 0, 0), nu=2, nv=2)
    # 상으로 줄 공책이랑 트로피, 응급 상자, 물통
    bl, pk = tiny('nb', '#7fb8dc', .5), tiny('np', '#f0b7bf', .5); wp = tiny('nw', '#fbf7ea', .7)
    for i in range(9):
        for j in range(4): h = .06 + .02 * ((i * 7 + j * 3) % 4); m = (bl, pk)[(i + j) % 2]; box((.15, .21, h), (5.68 + i * .175, 13.74 + (j % 2) * .24, .747 + h / 2), wp, bev=.002); box((.152, .212, .004), (5.68 + i * .175, 13.74 + (j % 2) * .24, .747 + h), m, bev=.001)
    gd = metal('tg', '#d9b04c', .1, .25, 48, .2, .1); [lathe([(0, 0), (.07, 0), (.07, .05), (.05, .06), (.018, .08), (.014, .15), (.03, .17), (.075, .25), (.085, .34), (.078, .34), (.06, .25), (0, .2)], (x, 13.86, .748), gd, 28) for x in (7.9, 8.35)]
    box((.36, .24, .22), (8.85, 13.9, .86), plastic('fa', '#f4f0e6', .4, 49, .3), bev=.012); box((.10, .004, .03), (8.85, 13.778, .87), tiny('fr', '#d8342c'), bev=0); box((.03, .004, .10), (8.85, 13.777, .87), tiny('fr', '#d8342c'), bev=0)
    wt = plastic('jug', '#e8743a', .4, 50, .5); lathe([(0, 0), (.17, 0), (.18, .03), (.18, .40), (.165, .44), (0, .44)], (-6.1, 13.9, .748), wt, 30); lathe([(0, .44), (.17, .44), (.16, .50), (0, .52)], (-6.1, 13.9, .748), tiny('jl', '#f3ecda', .4), 30); [lathe([(0, 0), (.032, 0), (.040, .09), (.036, .09), (.029, .006), (0, .006)], (-6.6 + q * .11, 13.86 + (q % 2) * .1, .748), tiny('cup', '#6fb3d8', .4), 16) for q in range(4)]
    # 확성기 기둥 둘
    for s in (-1, 1):
        x = s * 11.2; pipe([(x, 13.4, 0), (x, 13.4, 4.2)], .045, st, 10)
        for a in (-.5, .5): lathe([(.05, 0), (.06, .06), (.10, .16), (.19, .27), (.27, .32), (.275, .335), (.255, .33), (.17, .26), (.05, .10), (0, .10)], (x + math.sin(a) * .1, 13.30, 4.0), metal('hn', '#c9ccc6', .4, .4, 51), 28, (pi / 2 + .15, 0, a))
    # 큰북
    drum = shiny('dr', '#c23a30', .3); sk = tiny('dsk', '#efe6cf', .6); wdr = shiny('dw', '#e8e2d2', .3)
    for s in (-1, 1):
        c = V((s * 9.0, -11.3, .72)); lathe([(.36, -.20), (.38, -.20), (.38, .20), (.36, .20)], c, drum if s > 0 else shiny('dr2', '#2a56a8', .3), 48, (pi / 2, 0, 0)); [lathe([(0, q * .195), (.362, q * .195), (.362, q * .188), (0, q * .188)][::q], c, sk, 48, (pi / 2, 0, 0)) for q in (-1, 1)]; [lathe([(.375, q * .19 - .014), (.394, q * .19 - .014), (.394, q * .19 + .014), (.375, q * .19 + .014), (.375, q * .19 - .014)], c, wdr, 48, (pi / 2, 0, 0)) for q in (-1, 1)]
        [pipe([c + V((sx * .30, sy * .14, -.24)), c + V((-sx * .26, sy * .2, -.72))], .016, st, 8) for sx in (-1, 1) for sy in (-1, 1)]


# ── 놀 때 쓰는 물건 ── 조각마다 원점이 잡는 데나 바닥 가운데
def gourd(n, c1, c2, at):
    """박. 바구니 둘을 맞붙이고 종이를 바른 것. 반쪽씩(0 왼쪽, 1 오른쪽). 위 가운데가 경첩이라 원점은 꼭대기"""
    g = Graph('bk' + n); nn = g.noise(5, 5, .65); sc = g.cell(4.2, v=g.warp(.10, 3), rand=1); col = g.mix(c1, c2, g.step(nn, .38, .66) * .5); ed = g.cell(4.2, v=g.warp(.10, 3), feature='DISTANCE_TO_EDGE'); col = g.mix(col, '#ffffff', g.step(ed, .06, .02) * .25); col = g.mix(col, '#6a5a48', g.step(g.dirt(.05), .3, .9) * .4); m = g.done(col, .85, 0, sc * .5 + g.step(ed, .05, .0) * .6, .006, 0); wk = wood('bkw' + n, '#c9a468', '#8f6a3a', 'x', .8, 1); R, S = .52, .60
    for s in (-1, 1):
        with rec() as q:
            f = lambda u, v, k=1.0, s=s: V((s * (R * k * math.sin(v * pi) * math.sin(u * pi)), -R * k * math.sin(v * pi) * math.cos(u * pi), -S + S * k * math.cos(v * pi)))
            for k, mt in ((1.0, m), (.955, wk)): o = sheet(lambda u, v, k=k: f(u, .004 + v * .992, k), 40, 40, mt); (s < 0) != (k == 1.0) and o.data.flip_normals()
            rim = [f(0, i / 40, .978) for i in range(41)] + [f(1, 1 - i / 40, .978) for i in range(41)]; tube(rim, .020, tiny('bkrim', '#f3c62c', .8), 8)
            if s > 0: pipe([(0, 0, .02), (0, 0, .16)], .010, tiny('hk', '#4a4640', .5), 8)
        part(f'bak{n}{(s + 1) // 2}', q.o, (0, 0, 0), V(at) + V((s * .62, 0, 1.25)))


def bigball(n, c, at):
    """큰 공. 천을 여덟 쪽 이어 붙이고 바람 넣은 것"""
    R = .82; g = Graph('gb' + n); x, y, z = g.xyz(V and None) if False else g.xyz(); u, v, _ = g.xyz(g.uv('lab')); pn = g.step(g.math('ABSOLUTE', g.math('FRACT', u * 4) - .5), .25, .246); st = g.step(g.math('ABSOLUTE', g.math('FRACT', u * 8) - .5), .490, .497); cap = g.step(g.math('ABSOLUTE', v - .5), .425, .43); col = g.mix(c, '#f6f1e4', pn); col = g.mix(col, '#f2c230', cap); d = g.step(g.noise(2.4, 5, .65), .50, .74); col = g.mix(col, '#a98d63', d * .34); col = g.mix(col, '#5b4a38', st * .5)
    m = g.done(col, .55, 0, st * -1.4 + g.noise(3, 4) * .6 + g.noise(40, 3) * .1, .014, 0)
    with rec() as q: sheet(lambda u, v: (lambda a, b: V((math.sin(b) * math.cos(a), math.sin(b) * math.sin(a), -math.cos(b))) * R * (1 - .012 * abs(math.sin(a * 4)) ** .25 * -1 - .010))(u * TAU, .001 + v * (pi - .002)), 96, 48, m); cyl(.045, .02, (0, 0, R - .004), tiny('vl' + n, '#2b2a30', .5), n=16)
    part('gong' + n, q.o, (0, 0, 0), V(at) + V((0, 0, .9)))


def unP():
    gourd('A', '#3f7fd0', '#2a5fa8', (-2.6, 1.2, 0)); gourd('B', '#f3eee0', '#d9d0bc', (0, 1.2, 0)); bigball('A', '#2f66bd', (2.6, 1.2, 0)); bigball('B', '#d0392e', (4.6, 1.2, 0))
    # 콩주머니. 네모 천을 꿰매고 속에 콩
    for n, c in (('A', '#2f66bd'), ('B', '#f1ece0')):
        m = dusty('kg' + n, c, .95, 620, 0, .8)
        with rec() as q: o = sheet(lambda u, v: (lambda a, b: V((math.copysign(abs(math.cos(a) * math.sin(b)) ** .62, math.cos(a)) * .034, math.copysign(abs(math.sin(a) * math.sin(b)) ** .62, math.sin(a)) * .034, -math.cos(b) * .024 * (1 + .16 * mnoise.noise(V((math.cos(a), math.sin(a), b)) * 2.4)))))(u * TAU, .001 + v * (pi - .002)), 32, 16, m); [tube([V((sx * .031, sy * .031, 0)), V((sx * .037, sy * .037, .002)), V((sx * .041, sy * .041, .006))], lambda t: .005 * (1 - t * .6), m, 6, 2) for sx in (-1, 1) for sy in (-1, 1)]
        part('kong' + n, q.o, (0, 0, 0), (-3.4 if n == 'A' else -3.2, 0, .04))
    # 고깔, 바통, 허들, 매트, 뜀틀, 평균대, 포대
    og = dusty('cn', '#e4572e', .5, 0, .2, .7); wh = dusty('cw', '#f4f0e4', .5, 0, 0, .5)
    with rec() as q: box((.36, .36, .03), (0, 0, .015), og, bev=.012); lathe([(.135, .03), (.115, .12), (.072, .38), (.030, .64), (.022, .66), (0, .66)], (0, 0, 0), og, 36); lathe([(.1005, .22), (.0785, .355), (.0765, .355), (.0985, .22)], (0, 0, 0), wh, 36)
    part('cone', q.o, (0, 0, 0), (-2.8, -.2, 0))
    for n, c in (('A', '#2f66bd'), ('B', '#f4f0e4')):
        with rec() as q: lathe([(.0145, -.14), (.0185, -.14), (.0190, -.135), (.0190, .135), (.0185, .14), (.0145, .14), (.0140, 0), (.0145, -.14)], (0, 0, 0), shiny('bt' + n, c, .3), 28)
        part('baton' + n, q.o, (0, 0, 0), (-2.3 if n == 'A' else -2.2, -.2, .15))
    st = metal('hst', '#d9d9d2', .3, .4, 61); rd = shiny('hr', '#d6402f', .35); wd = wood('pw', '#c99a5c', '#8c5f33', 'x', .4, 1.1)
    with rec() as q:
        for s in (-1, 1): pipe([(s * .48, -.24, .015), (s * .48, .10, .015), (s * .48, .10, .46)], .013, st, 10)
        box((1.02, .022, .075), (0, .10, .445), wh, bev=.004); [box((.17, .024, .076), (x, .10, .445), rd, bev=.004) for x in (-.36, 0, .36)]
    part('hurdle', q.o, (0, 0, 0), (-1.4, -.4, 0)); mt = dusty('mtg', '#3f8a63', .8, 260, .03, .6); hd = dusty('mth', '#2b2f2c', .8, 200)
    with rec() as q: o = sheet(lambda u, v: V(((u - .5) * 1.9, (v - .5) * 1.0, .052 + .004 * math.sin(u * 40) * math.sin(v * 20))), 40, 20, mt, .05); [tube([V((x - .09, s * .50, .035)), V((x, s * .555, .03)), V((x + .09, s * .50, .035))], .009, hd, 8, 4) for x in (-.6, .6) for s in (-1, 1)]
    part('mat', q.o, (0, 0, 0), (.6, -.6, 0)); lt = dusty('lt', '#8a4b2c', .5, 0, 0, .4)
    with rec() as q:
        for i in range(3): w0, w1 = .92 - i * .06, .86 - i * .06; d0, d1 = .52 - i * .07, .45 - i * .07; z0, z1 = i * .19, i * .19 + .18; box((w0, d0, .18), (0, 0, z0 + .09), wd, bev=.012, taper=None if i == 0 else None); [cyl(.030, .012, (s * .001 + s * (w0 / 2 + .001), 0, z0 + .11), hd, (0, pi / 2, 0), n=16) for s in (-1, 1)]
        box((.78, .34, .10), (0, 0, .62), lt, bev=.045, seg=4)
    part('tteul', q.o, (0, 0, 0), (2.3, -.5, 0))
    with rec() as q: box((3.2, .10, .09), (0, 0, .285), wd, bev=.010); [box((.09, .46, .06), (x, 0, .03), wd, bev=.010) for x in (-1.35, 1.35)]; [box((.07, .10, .22), (x, 0, .15), wd, bev=.008) for x in (-1.35, 1.35)]
    part('beam', q.o, (0, 0, 0), (5.2, -.5, 0)); sk = dusty('sck', '#cdb486', .98, 150, .05, .6); red = tiny('skl', '#b8402f', .9); PS = ring_([(.012, .20, .15), (.06, .215, .165), (.25, .205, .160), (.42, .200, .160), (.52, .215, .170), (.555, .225, .180)])
    with rec() as q:
        o = sheet(lambda u, v: PS(u, .012 + v * .543, .010 * math.sin(u * 44 + v * 7) * (.4 + v)), 90, 26, sk, .004); lathe([(0, .012), (.19, .012)], (0, 0, 0), sk, 24); tube([PS(i / 60, .553, .004 + .010 * math.sin(i / 60 * 44 + 7)) for i in range(61)], .009, sk, 8)
        sheet(lambda u, v: PS(.955 + u * .09, .20 + v * .16, .016 + .010 * math.sin((.955 + u * .09) * 44 + (.20 + v * .16) / .55 * 7)), 10, 8, red)
    part('sack', q.o, (0, 0, 0), (0, -1.6, 0))
    # 과자 셋: 고리 과자, 꽈배기, 단팥빵. 실에 매달려서 원점이 위
    ob = dusty('g0', '#e3a850', .9, 0, 0, 0); tb = dusty('g1', '#b9713a', .6, 0, 0, 0); sg = tiny('sug', '#fbf7ee', .8); bn = dusty('g2', '#a9602c', .35, 0, 0, 0)
    with rec() as q: tube([V((math.sin(a) * .030, .0, -.034 + math.cos(a) * .030)) for a in [i / 24 * TAU for i in range(25)]], lambda t: .0105 + .0012 * math.sin(t * 60), ob, 14)
    part('gwa0', q.o, (0, 0, 0), (.5, -1.6, .10))
    with rec() as q:
        for k in (0, 1): tube([V((math.cos(i / 26 * TAU * 1.6 + k * pi) * .0125, math.sin(i / 26 * TAU * 1.6 + k * pi) * .0125, -.006 - i / 26 * .125)) for i in range(27)], lambda t: .0155 * math.sin((.10 + .80 * t) * pi) ** .4, tb, 14)
        for i in range(120): t = rr.uniform(.08, .94); a = rr.uniform(0, TAU); box((.0022, .0022, .0022), (math.cos(a) * .0262, math.sin(a) * .0262, -.006 - t * .125), sg, (a, t * 9, 0), bev=0)
    part('gwa1', q.o, (0, 0, 0), (.7, -1.6, .20))
    with rec() as q: ball((.047, .047, .027), (0, 0, -.030), bn, sub=4, f=lambda p: V((p.x, p.y, p.z * (1 if p.z > 0 else .7) - .006 * math.exp(-(p.x ** 2 + p.y ** 2) / .0002) * (p.z > 0)))); [ball(.0016, (rr.uniform(-.016, .016), rr.uniform(-.016, .016), -.0075), sg, sub=1) for _ in range(14)]
    part('gwa2', q.o, (0, 0, 0), (.9, -1.6, .10))
    # 밀가루 쟁반이랑 사탕
    tr = shiny('tray', '#c4c8ca', .3); fl = dusty('fl', '#fbf9f2', .98, 0, 0, 0)
    with rec() as q: lathe([(0, 0), (.27, 0), (.30, .045), (.318, .048), (.315, .056), (.295, .052), (.265, .010), (0, .010)], (0, 0, 0), tr, 56); sheet(lambda u, v: V((math.cos(-u * TAU) * .272 * v, math.sin(-u * TAU) * .272 * v, .012 + .036 * math.cos(v * pi / 2) ** .5 * (1 + .25 * mnoise.noise(V((math.cos(u * TAU) * v * 4, math.sin(u * TAU) * v * 4, 1)))))), 56, 16, fl)
    part('flour', q.o, (0, 0, 0), (1.6, -1.6, 0)); 
    with rec() as q: ball((.013, .013, .013), (0, 0, 0), shiny('cdy', '#e8433a', .15), sub=3); [tube([V((s * .012, 0, 0)), V((s * .024, .002, .002))], lambda t: .004 + .006 * t, tiny('cw_', '#f7e9c0', .3), 8, 2) for s in (-1, 1)]
    part('candy', q.o, (0, 0, 0), (2.1, -1.6, .05))
    # 기마전 모자. 챙이 -y. 머리에 얹는 안쪽 가운데가 원점
    for n, c, c2 in (('A', '#2a57ad', '#1f4488'), ('B', '#f4f0e4', '#dcd5c2')):
        m = dusty('cp' + n, c, .9, 420, 0, .25); m2 = dusty('cq' + n, c2, .9, 420, 0, .25)
        with rec() as q:
            sheet(lambda u, v: V((math.sin(u * TAU) * .138 * math.sin(.02 + v * 1.62) * (1 - .012 * abs(math.sin(u * TAU * 3)) ** .3 * -1), -math.cos(u * TAU) * .140 * math.sin(.02 + v * 1.62), .118 * math.cos(.02 + v * 1.62) + .012)), 72, 22, m, .004); ball(.009, (0, 0, .131), m2)
            sheet(lambda u, v: (lambda a: V((math.sin(a) * (.139 + .012 * v), -math.cos(a) * (.140 + .085 * v * math.cos(a) ** .6), .010 - .022 * v * v - .020 * abs(math.sin(a)) ** 2 * v)))((u - .5) * 2.1), 30, 8, m2, .005)
        part('cap' + n, q.o, (0, 0, 0), (-2.0 if n == 'A' else -1.6, -1.6, .02))
    # 출발 총, 짝짝이, 응원 술, 호루라기
    bk = shiny('gnb', '#2a2c31', .35)
    with rec() as q: tube([V((0, .02, .030)), V((0, -.05, .032)), V((0, -.12, .032))], .0085, bk, 12, 2); cyl(.016, .034, (0, .000, .028), bk, (pi / 2, 0, 0), n=18); tube([V((0, .024, .024)), V((0, .034, -.010)), V((0, .040, -.052))], lambda t: .0125 + .003 * t, tiny('gng', '#7a4a2c', .5), 12, 4, flat=.7); tube([V((0, -.004, .014)), V((0, -.012, -.004)), V((0, .010, -.010)), V((0, .026, .0))], .0020, bk, 6, 4); box((.006, .010, .016), (0, .032, .046), bk, (-.4, 0, 0), bev=.002)
    part('gun', q.o, (0, .034, -.012), (-.7, -1.6, .08))
    for n, c, c2 in (('A', '#2f6fd6', '#7fb4f2'), ('B', '#fbf8ee', '#d8d2c2')):
        m, m2 = tiny('pm' + n, c, .35), tiny('pn' + n, c2, .35)
        with rec() as q:
            for i in range(150): a = rr.uniform(0, TAU); e = math.acos(rr.uniform(-1, 1)); d = V((math.sin(e) * math.cos(a), math.sin(e) * math.sin(a), math.cos(e))); L = rr.uniform(.11, .155); w = d.cross(V((0, 0, 1)) if abs(d.z) < .9 else V((1, 0, 0))).normalized() * .0055; sheet(lambda u, v, d=d, L=L, w=w: d * (.01 + L * v) + w * (2 * u - 1) + V((0, 0, -.05 * v * v)) + d.cross(w).normalized() * .012 * math.sin(v * 5 + L * 90), 1, 5, m if i % 3 else m2)
            cyl(.012, .05, (0, 0, 0), tiny('ph', '#f6d24a', .4), n=12)
        part('pom' + n, q.o, (0, 0, 0), (-1.0 if n == 'A' else -.6, -2.2, .2))
    with rec() as q: cyl(.045, .05, (0, 0, 0), wd, (pi / 2, 0, 0), n=20) if False else None; ball((.050, .050, .044), (0, 0, .30), dusty('bc', '#efe6d0', .95, 300), sub=3); pipe([(0, 0, 0), (0, 0, .28)], .010, wd, 10)
    part('stick', q.o, (0, 0, 0), (0, -2.2, 0))


def ring_(P):
    """높이마다 (z, 가로, 세로). u로 한 바퀴, ex만큼 바깥으로"""
    def f(u, z, ex=0):
        i = 0
        while i + 2 < len(P) and z > P[i + 1][0]: i += 1
        a, b = P[i], P[i + 1]; t = max(0, min(1, (z - a[0]) / (b[0] - a[0]))); t = t * t * (3 - 2 * t); return V((math.sin(u * TAU) * (a[1] + (b[1] - a[1]) * t + ex), -math.cos(u * TAU) * (a[2] + (b[2] - a[2]) * t + ex), z))
    return f


# ── 교문 앞 장사 ── 솜사탕 수레, 슬러시랑 번데기 상, 장난감 돗자리. 손님이 북쪽(+y)에 서서 -y를 봄
SOM, SLU, TOY = (25.4, -14.3), (27.6, -14.3), (18.75, -14.5)
def back_(objs, x, y): move(objs, (0, 0, 0), (0, 0, pi)); move(objs, (x, y, 0))
def fluff(at, r, m, seed=1, k=1.18):
    return ball((r, r, r * k), at, m, sub=5, f=lambda p: p * (1 + .13 * mnoise.noise(p / r * 1.7 + V((seed, 0, 0))) + .07 * mnoise.noise(p / r * 5 + V((0, seed, 0))) + .035 * mnoise.noise(p / r * 15)))


def parasol(x, y, c, c2, h=2.25, r=1.15):
    m, m2 = canvas('prs' + c[1:4], c, c, 5, x, 2, 2), dusty('prb' + c2[1:4], c2, .9, 500); st = nol.steel('pst', '#c9ccca', .5, 61); pipe([(x, y, 0), (x, y, h + .02)], .022, st); con = concrete('psb', '#b9b2a2', '#8f8674', 62, .8); lathe([(0, 0), (.22, 0), (.23, .03), (.21, .10), (.05, .12), (0, .12)], (x, y, 0), con, 32)
    def P(u, v): a = u * TAU; w = v * r * (1 - .035 * (1 - abs(math.cos(a * 4))) * v); return V((x + math.cos(-a) * w, y + math.sin(-a) * w, h - .34 * v ** 1.6 - .03 * abs(math.sin(a * 4)) * v))
    sheet(P, 96, 16, m, .004); sheet(lambda u, v: P(u, 1) + V((0, 0, -(.13 + .02 * math.sin(u * TAU * 12)) * v)), 160, 4, m2, .003)
    for i in range(8): a = i / 8 * TAU; pipe([V((x, y, h - .05)), P(1 - i / 8, .55) - V((0, 0, .012)), P(1 - i / 8, .98) - V((0, 0, .012))], .005, st, 6)
    ball((.022, .022, .03), (x, y, h + .02), st)


def unS():
    al = metal('alu', '#d3d6d6', .05, .3, 71, .5, .2); st = nol.steel('sst', '#b4b8ba', .4, 72); rb = tiny('rub', '#26262a', .7); wd = wood('sw', '#c09358', '#80572f', 'x', .4, 1)
    # 솜사탕 수레
    with rec() as q:
        gn = metal('cart', '#4f8f9a', .7, .45, 73, 1); box((1.06, .56, .56), (0, 0, .52), gn, bev=.012); box((1.14, .64, .03), (0, 0, .815), al, bev=.006); [cyl(.13, .05, (sx * .40, sy * .30, .13), rb, (pi / 2, 0, 0), n=28) and cyl(.05, .056, (sx * .40, sy * .30, .13), al, (pi / 2, 0, 0), n=18) for sx in (-1, 1) for sy in (-1, 1)]; pipe([(-.53, -.20, .70), (-.80, -.20, .78), (-.80, .20, .78), (-.53, .20, .70)], .014, st)
        card(.94, .36, (0, -.2835, .54), label('som', 'un_som.png', .5, aged=.30), nu=2, nv=2)
        lathe([(.02, 0), (.24, 0), (.315, .10), (.335, .20), (.345, .205), (.345, .216), (.325, .214), (.300, .10), (.232, .012), (.02, .012)], (.18, 0, .83), al, 64); lathe([(0, .02), (.055, .02), (.062, .07), (.055, .10), (.020, .115), (0, .115)], (.18, 0, .83), metal('hd', '#8d8f90', .1, .35, 74, .3, .3), 32); [box((.10, .006, .05), (.18 + math.cos(a) * .058, math.sin(a) * .058, .905), rb, (0, 0, a + pi / 2), bev=0) for a in (0, 1.57, 3.14, 4.71)] if False else None
        # 설탕 통, 나무젓가락 통, 스위치
        lathe([(0, 0), (.060, 0), (.062, .01), (.062, .15), (.056, .15), (.056, .02), (0, .02)], (-.30, .10, .83), tiny('sgc', '#e7e2d6', .3), 28); lathe([(0, .13), (.055, .13), (.02, .142), (0, .143)], (-.30, .10, .83), tiny('sgp', '#f2a9c0', .8), 24); pipe([(-.28, .10, .95), (-.25, .06, 1.06)], .006, al, 6)
        lathe([(0, 0), (.040, 0), (.044, .13), (.039, .13), (.035, .01), (0, .01)], (-.34, -.10, .83), tiny('sgt', '#c8b48c', .5), 24); [pipe([(-.34 + math.cos(i * 2.4) * .024 * (i % 5) / 4, -.10 + math.sin(i * 2.4) * .024 * (i % 5) / 4, .845), (-.34 + math.cos(i * 2.4) * .046 * (i % 5) / 4, -.10 + math.sin(i * 2.4) * .046 * (i % 5) / 4, 1.05)], .0028, wd, 5) for i in range(18)]
        # 봉지에 담아 매단 솜사탕
        pipe([(-.50, .24, .83), (-.50, .24, 1.98), (.50, .24, 1.98), (.50, .24, .83)], .012, st); pk, wt, tie = tiny('sp', '#f7aebf', .95, 0), tiny('sw_', '#fbf6f0', .95, 0), tiny('tie', '#e8433a', .5)
        for i, (x, z) in enumerate([(-.38, 1.60), (-.13, 1.54), (.12, 1.61), (.37, 1.55)]): fluff((x, .24 + .02 * (i % 2), z), .118, (pk, wt)[i % 2], i + 3, 1.35); lathe([(.030, 0), (.012, .035), (.010, .05), (.034, .085)], (x, .24 + .02 * (i % 2), z + .150), tiny('bagn', '#efeae6', .25), 16); lathe([(.013, .040), (.016, .044), (.013, .048)], (x, .24 + .02 * (i % 2), z + .150), tie, 14); pipe([(x, .24, z + .23), (x, .24, 1.98)], .0025, wt, 5)
    back_(q.o, *SOM)
    # 슬러시 기계랑 번데기 솥이 놓인 상, 파라솔
    with rec() as q:
        tp = plastic('stp', '#8f5a34', .4, 75, .5); box((1.90, .66, .03), (0, 0, .815), tp, bev=.006); [pipe([(sx * .86, sy * .27, 0), (sx * .86, sy * .27, .80)], .014, st, 8) for sx in (-1, 1) for sy in (-1, 1)]; cl = dusty('scl', '#e8c24a', .75, 0, .05, .3); sheet(lambda u, v: V(((u - .5) * 1.96, -.345 - .014 * math.sin(u * 41) * v, .836 - v * .50)), 70, 10, cl, .003); box((1.96, .72, .006), (0, 0, .833), cl, bev=.001)
        # 기계
        x = -.50; bl = shiny('smb', '#1d5fc4', .3); cr = tiny('smc', '#f1ede2', .4); bk = tiny('smk', '#26262a', .5); box((.54, .44, .20), (x, 0, .938), cr, bev=.02, seg=3); box((.50, .012, .13), (x, -.222, .945), bl, bev=.004); box((.46, .09, .014), (x, -.265, .850), al, bev=.004)
        for e, c in ((-1, '#3ab0c8'), (1, '#e8781e')):
            box((.205, .33, .32), (x + e * .125, .01, 1.20), tiny('smi%d' % (e > 0), c, .08, .05), bev=.035, seg=4); box((.215, .34, .035), (x + e * .125, .01, 1.375), cr, bev=.010); cyl(.026, .05, (x + e * .125, -.175, 1.085), cr, (pi / 2, 0, 0), n=20); box((.030, .050, .075), (x + e * .125, -.205, 1.060), bk, bev=.006); box((.036, .036, .020), (x + e * .125, -.225, 1.105), tiny('smr', '#d23a30', .3), bev=.006)
        for i in range(2): [lathe([(.026, 0), (.038, .088), (.040, .090), (.036, .090), (.024, .003), (0, .003)][::1], (x + .36 + i * .085, .16, .836 + j * .016), tiny('smp', '#e8f0f4', .3), 20) for j in range(9)]
        # 솥, 불, 고깔 종이컵, 이쑤시개
        x = .42; box((.42, .34, .07), (x, 0, .872), metal('brn', '#5b6a72', .8, .5, 76), bev=.01); lathe([(0, 0), (.165, 0), (.185, .02), (.190, .15), (.198, .155), (.198, .163), (.180, .160), (.174, .03), (0, .025)], (x, 0, .915), al, 56); sheet(lambda u, v: V((x + math.cos(-u * TAU) * .176 * v, math.sin(-u * TAU) * .176 * v, 1.040 + .004 * mnoise.noise(V((math.cos(u * TAU) * v * 5, math.sin(u * TAU) * v * 5, 2))))), 40, 10, tiny('bsw', '#3f2716', .12, 0)); br = tiny('bdg', '#7a4a26', .30, .1)
        for i in range(120): a = rr.random() * TAU; d = .165 * rr.random() ** .5; bug_((x + math.cos(a) * d, math.sin(a) * d, 1.043 + .008 * rr.random()), rr.uniform(0, TAU), rr.uniform(-.4, .4), br)
        [pipe([(x + s * .19, -.03, 1.03), (x + s * .235, -.03, 1.045), (x + s * .235, .03, 1.045), (x + s * .19, .03, 1.03)], .008, al, 8) for s in (-1, 1)]; pipe([(x + .02, .02, 1.05), (x + .14, .10, 1.30)], .007, al, 8)
        kp = tiny('kop', '#efe3c4', .8); [lathe([(.002, 0), (.040, .105), (.0375, .105), (.002, .008)], (x - .33 + .0, -.16, .838 + j * .013), kp, 20) for j in range(10)]; lathe([(0, 0), (.022, 0), (.024, .045), (.020, .045), (.018, .004), (0, .004)], (x + .36, -.16, .836), tiny('tpc', '#6fb3d8', .3), 18); [pipe([(x + .36 + math.cos(i * 2.4) * .010, -.16 + math.sin(i * 2.4) * .010, .842), (x + .36 + math.cos(i * 2.4) * .017, -.16 + math.sin(i * 2.4) * .017, .905)], .0013, wd, 4) for i in range(14)]
        card(.62, .40, (-.48, -.374, .60), label('slu', 'un_slu.png', .6, aged=.18), (-.0, 0, .02), nu=8, nv=4, bend=.0); card(.62, .40, (.46, -.374, .60), label('bnd', 'un_bun.png', .6, aged=.18), (0, 0, -.02), nu=8, nv=4)
        # 아이스박스랑 물통
        ib = plastic('ibx', '#d9573a', .4, 77, .6); box((.52, .34, .32), (.62, .62, .17), ib, bev=.02); box((.54, .36, .06), (.62, .62, .36), tiny('ibl', '#f1ede2', .4), bev=.02)
    back_(q.o, *SLU); parasol(SLU[0] + .02, SLU[1] - .62, '#2f7f7a', '#f1ead8')
    # 장난감 돗자리. 손나팔이랑 닭털 풍선은 unQ를 실제로 놓음
    x, y = TOY; mt = dusty('tmt', '#3f6fae', .7, 220, .04, .4); sheet(lambda u, v: V((x + (u - .5) * 1.75, y + (v - .5) * 1.15, .012 + .006 * mnoise.noise(V((u * 6, v * 5, 3))) + .010 * max(0, abs(u - .5) * 2 - .93) * 10)), 60, 40, mt, .003)
    cb = dusty('tcb', '#c49a63', .85, 0, 0, .5); box((.50, .34, .20), (x + .62, y - .72, .10), cb, bev=.004); [sheet(lambda u, v, s=s: V((x + .62 + (u - .5) * .49, y - .72 + s * (.17 + .12 * v), .20 + .05 * v)), 4, 4, cb, .003) for s in (-1, 1)]
    with rec() as q: card(.46, .30, (0, 0, .16), label('toy', 'un_toy.png', .7, aged=.2), nu=2, nv=2); box((.47, .008, .31), (0, .008, .16), cb, bev=.001); box((.03, .10, .02), (0, .05, .06), cb, (.5, 0, 0), bev=.001)
    move(q.o, (x - .02, y + .47, .012), (.20, 0, pi))
    # 솜사탕 통이 높아서 애들이 밟고 올라서는 사과 궤짝이랑 쓰레기통 둘
    wc = wood('twc', '#c79a63', '#8f6636', 'x', .7, .5)
    with rec() as q:
        for z in (.045, .115, .185): [box((.46, .012, .056), (0, s * .148, z), wc, (0, random.uniform(-.01, .01), 0), bev=.002) for s in (-1, 1)]; [box((.012, .29, .056), (s * .224, 0, z), wc, bev=.002) for s in (-1, 1)]
        [box((.030, .030, .21), (sx * .205, sy * .128, .108), wc, bev=.002) for sx in (-1, 1) for sy in (-1, 1)]; [box((.46, .068, .012), (0, -.114 + .076 * i, .219), wc, (0, 0, random.uniform(-.012, .012)), bev=.002) for i in range(4)]
    move(q.o, (25.22, -13.66, 0), (0, 0, .03)); bb = dusty('tbn', '#2f7a58', .5, 90, .03, .25); bg = dusty('tbg', '#d8d4c6', .7, 60, .03, .3)
    for bx, by in ((24.42, -13.96), (28.86, -13.92)): lathe([(.0, .012), (.115, .012), (.118, .0), (.128, .0), (.158, .400), (.170, .404), (.170, .418), (.152, .418), (.150, .400), (.122, .030), (.0, .030)], (bx, by, 0), bb, 36); [ball((.05, .042, .036), (bx + .06 * math.cos(i * 2.2), by + .06 * math.sin(i * 2.2), .10 + .045 * i), bg, sub=2, f=lambda p: p * (1 + .30 * mnoise.noise(p * 60))) for i in range(5)]


def bug_(at, a, tilt, m):
    with rec() as q: ball((.0065, .0135, .0062), (0, 0, 0), m, sub=2, f=lambda p: V((p.x * (1 - .25 * (p.y / .0135)), p.y, p.z * (1 + .10 * math.sin(p.y * 1400)))))
    move(q.o, at, (tilt, 0, a))


def unQ():
    """장사꾼 물건 조각. som 솜사탕, chop 젓가락, horn 손나팔, fbal 닭털 풍선(바람 빠진 것), blow 부푼 풍선, kokk 고깔 컵, bund 번데기, toot 이쑤시개, heli 헬륨 풍선"""
    with rec() as q: fluff((0, 0, 0), .10, tiny('q_s', '#ffffff', .98, 0), 9, 1.15)
    part('som', q.o, (0, 0, 0), (0, 0, .2)); wd = wood('qw', '#d9b681', '#a8804e', 'z', .4, .3)
    with rec() as q: lathe([(0, 0), (.0034, 0), (.0040, .02), (.0030, .27), (0, .271)], (0, 0, 0), wd, 10)
    part('chop', q.o, (0, 0, 0), (.3, 0, .05))
    for n, c, c2 in (('hornA', '#e2392f', '#f6c83c'), ('hornB', '#f0b428', '#d8362c'), ('hornC', '#2f9a5a', '#f3efe2')):      # 불면 삑 하는 손나팔. 입이 원점, 나팔이 -y
        m, m2 = shiny(n + 'm', c, .22), shiny(n + 'k', c2, .25)
        with rec() as q: lathe([(.0055, -.004), (.0085, 0), (.0085, .006), (.0060, .012), (.0062, .060), (.0085, .110), (.0170, .160), (.0360, .196), (.0400, .200), (.0390, .203), (.0345, .199), (.0150, .163), (.0065, .110), (.0040, .050), (.0040, -.004)], (0, 0, 0), m, 40, (pi / 2, 0, 0)); lathe([(.0066, .022), (.0112, .024), (.0112, .044), (.0066, .046)], (0, 0, 0), m2, 24, (pi / 2, 0, 0)); [tube([V((math.cos(a) * .0072, -.052, math.sin(a) * .0072)), V((math.cos(a) * .0090, -.105, math.sin(a) * .0090))], .0012, m2, 6) for a in (.5, 2.6, 4.7)]
        part(n, q.o, (0, 0, 0), (.5 + 'ABC'.index(n[4]) * .15, 0, .05))
    ft = [tiny('ft%d' % i, c, .85, 0) for i, c in enumerate(('#e0362c', '#f2c230', '#e0362c'))]; tb = tiny('ftb', '#f2ead4', .35); rbm = tiny('ftr', '#e8433a', .5)
    def quill(a, L, m, lean): d = V((math.cos(a) * lean, .25, math.sin(a) * lean + .1)).normalized(); w = d.cross(V((0, 0, 1))).normalized(); return sheet(lambda u, v: V((math.cos(a) * .006, .012, math.sin(a) * .006)) + d * (L * v) + w * ((u - .5) * .020 * math.sin(min(1, v * 1.08) * pi) ** .55 * (1 + .12 * math.sin(v * 60 + u * 3))) + V((0, 0, .012 * v * v)), 6, 22, m, .0004)
    with rec() as q: lathe([(.0035, 0), (.0062, 0), (.0062, .045), (.0085, .048), (.0085, .054), (.0035, .054)], (0, 0, 0), tb, 20, (pi / 2, 0, 0)); [quill(i / 7 * TAU, .070 + .012 * (i % 3), ft[i % 3], .55) for i in range(7)]
    part('fbal', q.o, (0, 0, 0), (1.0, 0, .05))
    with rec() as q: sheet(lambda u, v: V((math.cos(u * TAU) * (.006 + .010 * math.sin(v * pi) ** .7) * (1 if v < .97 else .3), -v * .070, math.sin(u * TAU) * (.006 + .004 * math.sin(v * pi)) - .020 * v * v)), 24, 14, rbm)
    part('limp', q.o, (0, 0, 0), (1.15, 0, .05))      # 바람 빠진 것. 빨대 끝(-y .054)에 붙임
    with rec() as q: sheet(lambda u, v: (lambda b: V((math.cos(u * TAU) * math.sin(b) * .5 * (1 - .10 * math.cos(b) * -1), -(.5 - .5 * math.cos(b)) * 1.12, math.sin(u * TAU) * math.sin(b) * .5)))(.04 + v * (pi - .045)), 40, 28, rbm)
    part('blow', q.o, (0, 0, 0), (2.0, 0, .6)); kp = tiny('qkp', '#efe3c4', .8)
    with rec() as q: lathe([(.002, 0), (.040, .105), (.0382, .105), (.002, .008)], (0, 0, 0), kp, 28); tube([V((math.cos(.3) * (.002 + .038 * t / 8) * 1.02, math.sin(.3) * (.002 + .038 * t / 8) * 1.02, .105 * t / 8)) for t in range(9)], .0008, tiny('qkq', '#c9b68c', .8), 4)
    part('kokk', q.o, (0, 0, 0), (1.3, 0, 0)); br = tiny('qbd', '#7a4a26', .25, .1)
    with rec() as q: bug_((0, 0, 0), 0, 0, br)
    part('bund', q.o, (0, 0, 0), (1.45, 0, .05))
    with rec() as q: lathe([(0, 0), (.0011, .001), (.0012, .055), (.0004, .065), (0, .0655)], (0, 0, 0), wd, 8)
    part('toot', q.o, (0, 0, 0), (1.55, 0, .03))
    with rec() as q: ball((.135, .135, .165), (0, 0, .175), tiny('qh', '#ffffff', .14, 0), sub=5, f=lambda p: V((p.x * (1 + .10 * p.z / .165), p.y * (1 + .10 * p.z / .165), p.z))); lathe([(.004, .004), (.012, -.004), (.004, .012)], (0, 0, 0), tiny('qh', '#ffffff', .14, 0), 14)
    part('heli', q.o, (0, 0, 0), (0, 0, .5))


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); random.seed(3)
    if what == 'unG':
        o = ground.flat(X0, X1, Y0, Y1, 0, yard(), what, .3, .02)
        if prev: preview(A[-1], (0, -24, 20), (0, 0, 0), 60, (1200, 800), 16, power=3)
        else: ground.bake_flat(o, what, 6144, 4096, 6); one_material(o, what); export(what, [o])
    else:
        globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
        if prev:
            obj('g', [(-60, -60, -.001), (60, -60, -.001), (60, 60, -.001), (-60, 60, -.001)], [(0, 1, 2, 3)], nol.sand()); v = dict(unA=((-6, -14, 3.0), (0, 21, 6.5), 74), unB=((6, 4, 5.0), (3, -14, .2), 80), unT=((3.5, 6.0, 2.6), (0, 14.6, 1.6), 74), unP=((.8, -4.6, 2.6), (.8, 0, .4), 74), unS=((25.4, -9.6, 1.9), (26.2, -14.6, .9), 60), unQ=((.8, -1.7, .7), (.8, 0, .15), 66))[what]
            preview(A[-1], *v, (1500, 900), 24, power=3)
            if what == 'unS': preview(A[-1].replace('.png', '2.png'), (18.9, -11.4, 1.5), (18.7, -14.6, .1), 46, (1000, 700), 24, power=3); preview(A[-1].replace('.png', '3.png'), (26.0, -12.6, 1.5), (26.4, -14.4, .95), 60, (1200, 760), 24, power=3)
            if what == 'unB': preview(A[-1].replace('.png', '2.png'), (9.5, 8.5, 2.4), (15, 14.2, 1.8), 56, (1200, 760), 24, power=3); preview(A[-1].replace('.png', '3.png'), (-20.2, -3.2, 1.6), (-22.8, -.6, 0), 56, (1200, 760), 24, power=3)
        else:
            o = join(what, obs); soft(o, 42); bake(o, what, 4096, 8, floor=what not in ('unP', 'unQ')); one_material(o, what); L = split(o) if PARTS else [o]; export(what, [q for q in L if len(q.data.polygons)])
