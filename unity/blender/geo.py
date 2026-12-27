# 거리응원 하는 큰길: 바닥(geoG), 왼쪽 건물(geoA), 오른쪽 건물(geoB), 먼 데(geoC), 무대랑 화면 틀(geoS), 노점이랑 트럭(geoT), 불 켜진 것(geoL), 손에 드는 것(geoQ)
# 미리 보기: PV=폴더 ./run.sh geo.py geoG geoA geoB geoC geoS geoT geoL geoQ   뽑기는 PV 없이
# 북쪽(+y) 끝이 전광판. 찻길은 x -12~12, 인도는 17까지. 사람들은 y 0~27에 앉고 그 뒤가 빈 데
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys4 import *
import nol, ground
from mun import brickw
from nol import pipe, PT
pi = math.pi; V = Vector; rr = random.Random(6); RW, SW, Y0, Y1 = 12.0, 17.0, -30.0, 38.0; SX, SZ, SY, SWD, SHT = 0, 9.6, 31.0, 15.4, 8.66
STAGE = 'geoA'      # 지금 뽑는 것. 빛나는 것은 geoL일 때만, 나머지는 제 차례 때만 남김


def road():
    g = Graph('gr'); x, y, z = g.xyz(); big = g.noise(.30, 5, .6); mid = g.noise(2.0, 6, .68); fine = g.noise(70, 4, .8); ab = lambda v: g.math('ABSOLUTE', v)
    col = g.mix('#4b4c52', '#3a3b42', g.step(big, .36, .66)); col = g.mix(col, '#62636a', g.step(mid, .54, .76) * .4); col = g.mix(col, '#26262c', g.step(fine, .56, .72) * .5); col = g.mix(col, '#7c7d84', g.step(g.noise(150, 2, .7), .66, .76) * .4)
    wear = .30 + .70 * g.step(g.noise(3.2, 6, .75), .34, .54); L = None
    def on(a): nonlocal L; L = a if L is None else g.mx(L, a)
    dash = g.step(ab(g.math('FRACT', y / 6.0) - .5), .26, .25); [on(g.step(ab(ab(x) - q), .085, .070) * dash) for q in (3.9, 7.9)]; on(g.step(ab(ab(x) - 11.55), .085, .070))
    yl = g.step(ab(ab(x) - .16), .075, .060); zb = g.step(ab(g.math('FRACT', x / .95) - .5), .26, .25) * g.step(ab(y + 15.0), 2.05, 2.0) * g.step(ab(x), 11.2, 11.1); stop = g.step(ab(y + 11.6), .24, .22) * g.step(x, .4, .5) * g.step(ab(x), 11.4, 11.3); on(zb); on(stop)
    keep = 1 - g.step(ab(y + 14.0), 3.6, 3.5); col = g.mix(col, '#d9a32c', yl * keep * wear * .9); col = g.mix(col, '#dcdad2', L * g.mx(1 - g.step(ab(y + 14.0), 3.4, 3.3), g.mx(zb, stop)) * wear * .92)
    pat = g.step(ab(x - 5.0), 1.5, 1.46) * g.step(ab(y + 5.6), 2.4, 2.36) + g.step(ab(x + 8.6), 1.1, 1.07) * g.step(ab(y - 9), 4, 3.96); col = g.mix(col, '#2c2d33', pat * .75); crk = g.step(g.cell(.55, v=g.warp(.5, 1.6), feature='DISTANCE_TO_EDGE'), .012, .004) * g.step(g.noise(.4, 3), .50, .60) if False else g.step(ab(g.noise(.9, 6, .62, v=g.warp(.4, 1.2)) - .5), .006, .0015) * g.step(g.noise(.35, 3), .46, .58); col = g.mix(col, '#1c1c20', crk * .85)
    oil = g.step(g.noise(1.4, 5, .6), .66, .80); col = g.mix(col, '#222228', oil * .5); wet = g.step(g.noise(.5, 5, .6), .60, .72); return g.done(col, .82 - wet * .34 - oil * .2, 0, fine * .30 + mid * .3 - crk * .8, .010, 0)


def pave():
    g = Graph('gp'); x, y, z = g.xyz(); ab = lambda v: g.math('ABSOLUTE', v); fr = lambda v: g.math('FRACT', v); row = g.math('FLOOR', y / .20); bx = fr(x / .40 + g.math('MODULO', ab(row), 2.0) * .5); by = fr(y / .20); gap = g.mx(g.step(ab(bx - .5), .470, .485), g.step(ab(by - .5), .440, .470)); ident = g.noise(7.3, 0, 0, v=g.vec(g.math('FLOOR', x / .40 + g.math('MODULO', ab(row), 2.0) * .5) * 3.1, row * 1.7, 0)); mid = g.noise(2.0, 6, .68); fine = g.noise(80, 4, .8)
    col = g.mix('#8d7f78', '#a8574a', g.step(ident, .52, .56)); col = g.mix(col, '#b7aba0', g.step(ident, .60, .64) * .7); col = g.mix(col, '#5d544f', g.step(mid, .52, .74) * .4); col = g.mix(col, '#3e3834', gap * .8); col = g.mix(col, '#4a423e', g.step(fine, .56, .72) * .35); gum = g.step(g.cell(2.2, rand=1), .055, .045) * g.step(g.noise(3, 2), .5, .55); col = g.mix(col, '#2f2b2a', gum * .7)
    yb = g.step(ab(ab(x) - 13.4), .155, .150); dots = g.step(g.cell(1.0, v=g.vec(x / .075, y / .075, 0), rand=0), .34, .28); col = g.mix(col, g.mix('#c9a13a', '#e6c35a', dots), yb * .9); return g.done(col, .86, 0, gap * -1.0 + fine * .15 + yb * dots * .8, .010, 0)


# ── 건물 ──  F(s, y, d, z): s 쪽 벽에서 안으로 d(밖이 +), 벽 앞이 길
GL, LIT = [], []
def F(s, y, d, z): return V((s * (SW - d), y, z))
def wbox(s, y, z, w, h, t, d, m, bev=0): return box((t, w, h), F(s, y, d, z), m, bev=bev)
def lit(s, y, z, w, h, d, im, k=0): LIT.append((s, y, z, w, h, d, im))


SHOP = {3: 'sh0', 5: 'sh1', 8: 'sh2', 6: 'sh3', 1: 'sh4', 4: 'sh4', 2: 'sh4', 7: 'sh1', 9: 'w3', 0: 'sh4'}      # 간판 번호마다 유리 안 그림
def shopk(q, i): k = ''.join(c for c in q if c.isdigit()); return 'geo_%s.png' % SHOP.get(int(k) if k else -1, 'sh%d' % (i % 4))
def bld(s, y0, w, n, m, k, sh, vs=None, gf=3.5, fh=3.05, tile=None, blank=False):
    """폭 w, n층. sh는 일 층 가게 간판, vs는 옆에 달린 세로 간판"""
    con = concrete('gcon', '#a9a196', '#807768', 3); fr = plastic('gfr', '#b9bcbc', .4, 3, .7); dk = plastic('gdk', '#3a3734', .5, 3, .6); gl = shiny('ggl', '#1b232c', .10); st = metal('gst', '#7f868a', .5, .45, 2, .3, .5); shut = metal('gsh', '#8b9298', .5, .5, 5, .6, .5); H = gf + (n - 1) * fh; y = y0 + w / 2; D = 9.0; box((D, w - .06, H), (s * (SW + D / 2), y, H / 2), m, bev=.02)
    box((D + .2, w + .02, .5), (s * (SW + D / 2), y, H + .20), con, bev=.02); box((3.0, 2.8, 2.4), (s * (SW + 4.0), y + (k % 3 - 1) * w * .2, H + 1.4), con, bev=.02); cyl(.85, 1.5, (s * (SW + 2.0), y - w * .26, H + 1.25), plastic('gtk%d' % (k % 2), ('#d9b03a', '#3b78a8')[k % 2], .5, 3, .7), n=18)
    wbox(s, y, gf - .30, w - .04, .30, .30, .12, con, .01); c = len(sh); u = (w - .5) / c
    for i, q in enumerate(sh):
        cy = y - w / 2 + .25 + u * (i + .5); lit(s, cy, gf - .02 + .34, u - .35, .86, .24, q); wbox(s, cy, gf + .32, u - .25, .96, .22, .11, dk, .02)
        if (i + k) % 3 != 2:
            wbox(s, cy, 1.36, u - .30, 2.62, .10, .03, dk); lit(s, cy, 1.52, u - .56, 2.0, .09, shopk(q, i + k)); [wbox(s, cy + e, 1.36, .07, 2.6, .10, .12, fr) for e in (-(u - .4) / 2, -.45, .45, (u - .4) / 2)]; wbox(s, cy, .28, u - .4, .46, .10, .11, fr); wbox(s, cy, 2.62, u - .3, .08, .10, .12, fr); [cyl(.016, .5, F(s, cy + e * .10, .20, 1.25), st, n=8) for e in (-1, 1)]
        else: wbox(s, cy, 1.35, u - .35, 2.7, .06, .03, shut); [wbox(s, cy, .12 + j * .145, u - .36, .05, .05, .06, shut) for j in range(18)]; wbox(s, cy, .06, u - .34, .10, .10, .07, st)
    nw = max(2, round(w / 2.4)); W = (w - .8) / nw
    for f in range(1, n):
        z = gf + (f - 1) * fh + 1.75
        for i in range(nw):
            cy = y - w / 2 + .4 + W * (i + .5); a, b = W * .78, 1.55
            if blank and i == nw // 2: continue
            wbox(s, cy, z, a + .14, b + .14, .14, .03, con, .01); wbox(s, cy, z, a, b, .08, .07, gl); [wbox(s, cy + e, z, .055, b, .08, .10, fr) for e in (-a / 2, 0, a / 2)]; [wbox(s, cy, z + e, a, .055, .08, .10, fr) for e in (-b / 2, b * .18, b / 2)]; wbox(s, cy, z - b / 2 - .10, a + .28, .07, .24, .10, con, .01)
            if rr.random() < .52: q = rr.choice(('geo_w0.png', 'geo_w1.png', 'geo_w2.png', 'geo_w3.png', 'geo_w4.png', 'geo_w5.png')); lit(s, cy, z, a - .04, b - .04, .115, q)
            if rr.random() < .22: box((.34, .80, .56), F(s, cy + .1, .30, z - 1.10), fr, bev=.02); cyl(.19, .02, F(s, cy, .48, z - 1.10), dk, (0, pi / 2, 0), n=16)
    if vs:
        q, zz = vs; box((1.12, .24, 3.3), F(s, y - s * 0 + w * .5 - .45, .74, zz), dk, bev=.02); LIT.append(('v', s, y + w * .5 - .45, zz, q)); [box((.4, .06, .06), F(s, y + w * .5 - .45, .12, zz + e), st, bev=0) for e in (-1.3, 1.3)]
    tube([F(s, y0 + .18, .10, 0), F(s, y0 + .18, .10, H)], .055, st, 8)


BL = ((-1, -30, 9.4, 5, 'p0', ('geo_sg5.png', 'geo_sg4.png'), ('geo_vs3.png', 8.2)), (-1, -20.6, 8.0, 4, 'b0', ('geo_sg8.png',), ('geo_vs2.png', 7.0)), (-1, -12.6, 11.0, 7, 'p1', ('geo_sg1.png', 'geo_sg3.png', 'geo_sg6.png'), ('geo_vs0.png', 9.6)), (-1, -1.6, 9.0, 5, 'b1', ('geo_sg2.png', 'geo_sg8.png'), ('geo_vs1.png', 8.0)), (-1, 7.4, 12.0, 9, 'p2', ('geo_sg9.png', 'geo_sg5.png'), None), (-1, 19.4, 9.6, 6, 'p0', ('geo_sg7.png', 'geo_sg4.png'), ('geo_vs4.png', 9.0)), (-1, 29.0, 9.0, 8, 'b0', ('geo_sg3.png', 'geo_sg1.png'), None),
      (1, -30, 8.4, 4, 'b1', ('geo_sg6.png', 'geo_sg8.png'), None), (1, -21.6, 10.0, 6, 'p2', ('geo_sg9.png', 'geo_sg4.png'), ('geo_vs4.png', 9.2)), (1, -11.6, 9.0, 5, 'p0', ('geo_sg7.png', 'geo_sg5.png'), ('geo_vs5.png', 8.0)), (1, -2.6, 8.6, 4, 'b0', ('geo_sg1.png', 'geo_sg2.png'), ('geo_vs2.png', 7.2)), (1, 6.0, 11.0, 8, 'p1', ('geo_sg3.png', 'geo_sg0.png', 'geo_sg6.png'), ('geo_vs0.png', 9.4)), (1, 17.0, 9.4, 5, 'b1', ('geo_sg8.png', 'geo_sg4.png'), ('geo_vs1.png', 8.2)), (1, 26.4, 11.6, 9, 'p2', ('geo_sg9.png', 'geo_sg5.png'), None))
def wall(n): return brickw('gb0', '#8a4634', '#6a3428', '#a09482', 3) if n == 'b0' else brickw('gb1', '#a8937a', '#8c765f', '#c0b6a4', 6) if n == 'b1' else plaster('gp' + n, *{'p0': ('#cfc4ae', '#9c8f78'), 'p1': ('#b9c0c2', '#858d90'), 'p2': ('#a9a5a0', '#7d7874')}[n], .5, 1.0, int(n[1]) + 3, 30)
def side(s):
    for k, (q, y0, w, n, m, sh, vs) in enumerate(BL):
        if q == s: bld(s, y0, w, n, wall(m), k, sh, vs)
def geoA(): side(-1)
def geoB(): side(1)


def far():
    """길 양 끝 너머. 멀리 보이는 건물 덩어리"""
    r = random.Random(9); m = [plaster('gf%d' % i, c, d, .5, 1.0, i + 11, 40) for i, (c, d) in enumerate((('#8b8d98', '#6a6b76'), ('#9a9088', '#77706a'), ('#7a8490', '#5c646e')))]; con = concrete('gfc', '#8f887d', '#6d665a', 13)
    for (x0, x1, y, sg) in ((-40, 40, 52, 1), (-40, 40, -52, -1), (-34, 34, 72, 1), (-34, 34, -72, -1)):
        x = x0
        while x < x1:
            w = r.uniform(8, 14); H = r.uniform(14, 30) + (8 if abs(y) > 60 else 0); D = 9; box((w - .3, D, H), (x + w / 2, y + sg * D / 2, H / 2), r.choice(m), bev=0); box((w * .4, 3, 2.6), (x + w / 2, y + sg * 4, H + 1.3), con, bev=0); nx = int(w / 2.2); f = y - sg * .03
            for j in range(int(H / 3.0) - 1):
                for i in range(nx):
                    p = (x + .8 + (i + .5) * (w - 1.9) / nx, f, 3.4 + j * 3.0)
                    if r.random() < .40: LIT.append(('f', p, sg, 1.35, 1.35, r.choice(('geo_w0.png', 'geo_w1.png', 'geo_w3.png', 'geo_w5.png'))))
                    else: box((1.35, .06, 1.35), p, shiny('gfg', '#1c242e', .15), bev=0)
            x += w
def geoC(): far()


def lamp_(s, y):
    st = metal('glp', '#5d6a66', .4, .45, 8, .3, .4); x = s * 12.75; lathe([(.0, 0), (.16, 0), (.15, .30), (.085, .42), (.075, .5)], (x, y, .14), st, 20); tube([V((x, y, .5)), V((x, y, 6.6)), V((x - s * .5, y, 7.3)), V((x - s * 1.5, y, 7.55))], lambda t: .070 - .030 * t, st, 12, smooth=6); box((.80, .26, .13), (x - s * 1.75, y, 7.54), st, (0, s * .08, 0), bev=.04); LIT.append(('b', (.62, .19, .02), (x - s * 1.76, y, 7.462), (0, s * .08, 0), '#ffe9b8'))


def tree_(s, y, k):
    r = random.Random(k); bk = wood('gbk', '#7a6a58', '#4e4236', 'z', .9, .2); lf = [leaf('glf0', '#2f5a28', '#5c8636'), leaf('glf1', '#3c6a2e', '#74964a')]; x = s * 13.0; box((1.1, 1.1, .03), (x, y, .145), metal('ggr', '#4a4642', .8, .6, 9, .5), bev=.01); top = V((x + r.uniform(-.2, .2), y, 3.6)); tube([V((x, y, .1)), V((x + .05, y, 1.8)), top], lambda t: .15 - .06 * t, bk, 12, smooth=5)
    bl = []
    for i in range(7): a = i * 2.4; e = top + V((math.cos(a) * r.uniform(.7, 1.3), math.sin(a) * r.uniform(.7, 1.3), r.uniform(.6, 2.2))); tube([top - V((0, 0, .5)), (top + e) / 2 + V((0, 0, .1)), e], lambda t: .055 - .038 * t, bk, 7, smooth=3); bl.append(e)
    for e in bl:
        for j in range(64):
            d = V((r.gauss(0, 1), r.gauss(0, 1), r.gauss(0, .8))); p = e + d.normalized() * r.uniform(.25, .85); w = r.uniform(.14, .24); M = Matrix.Translation(p) @ Euler((r.uniform(-.8, .8), r.uniform(-.8, .8), r.uniform(0, 6.3))).to_matrix().to_4x4(); obj('lf', [M @ V(q) for q in ((-w, -w * .7, 0), (w, -w * .7, .03), (w, w * .7, 0), (-w, w * .7, .03))], [(0, 1, 2, 3)], lf[j % 2])


def geoS():
    """무대, 화면을 매단 철골, 스피커, 가드레일, 현수막"""
    st = metal('ts', '#9aa0a4', .3, .4, 21, .3, .3); bk = tiny('tb', '#141418', .5); wd = wood('tw', '#4a4038', '#2e2822', 'x', .7, .8)
    box((19, 5.2, 1.1), (0, 31.4, .55), bk, bev=.02); box((19.1, 5.3, .06), (0, 31.4, 1.13), wd, bev=.01); [box((.05, .02, 1.05), (-9.4 + i * .47, 28.77, .55), tiny('tb2', '#26262c', .7), bev=0) for i in range(41)]
    def truss(a, b, w=.42, n=10):
        a, b = V(a), V(b); d = (b - a).normalized(); up = V((0, 0, 1)) if abs(d.z) < .9 else V((0, 1, 0)); s = d.cross(up).normalized() * w / 2; t = d.cross(s).normalized() * w / 2; c = [s + t, s - t, -s - t, -s + t]; [tube([a + q, b + q], .032, st, 6) for q in c]
        for i in range(n):
            p, q = a.lerp(b, i / n), a.lerp(b, (i + 1) / n)
            for j in range(4): tube([p + c[j], q + c[(j + 1) % 4]], .016, st, 5)
    for x in (-8.6, 8.6): truss((x, 31.6, 1.1), (x, 31.6, 15.2), .5, 15); truss((x, 33.4, 1.1), (x, 33.4, 15.2), .5, 15); box((1.6, 3.4, .10), (x, 32.5, 1.2), st, bev=.01)
    truss((-9.4, 31.6, 14.9), (9.4, 31.6, 14.9), .5, 20); truss((-9.4, 33.4, 14.9), (9.4, 33.4, 14.9), .5, 20)
    box((SWD + .5, .7, SHT + .5), (0, SY + .42, SZ), bk, bev=.03); [box((.05, .5, SHT + .4), (x, SY + .8, SZ), st, bev=0) for x in (-5, 0, 5)]; [tube([V((x, SY + .4, SZ + SHT / 2)), V((x, 31.6, 14.7))], .02, st, 5) for x in (-6, -2, 2, 6)]
    for s in (-1, 1):      # 스피커 더미, 조명
        for j in range(4): box((1.25, 1.0, 1.05), (s * 10.6, 30.4, .55 + j * 1.08), bk, (0, 0, s * .12), bev=.03); [cyl(.40, .03, V((s * 10.6 - s * .06 * 0, 30.4 - .51, .55 + j * 1.08)), tiny('tc', '#2c2c34', .8), (pi / 2, 0, 0), n=28), cyl(.16, .05, V((s * 10.6, 30.4 - .53, .55 + j * 1.08)), tiny('tc3', '#0c0c10', .4), (pi / 2, 0, 0), n=20)]
        for i in range(3): q = V((s * (3 + i * 2.2), 31.2, 14.45)); cyl(.15, .34, q, bk, (.5, 0, 0), n=16); LIT.append(('b', (.20, .20, .02), q + V((0, -.09, -.17)), (.5, 0, 0), '#fff4d8'))
    for i in range(18): x = -10.6 + i * 1.247; [tube([V((x + e, 28.0, .02)), V((x + e, 28.0, 1.05))], .018, st, 6) for e in (-.56, .56)]; [tube([V((x - .56, 28.0, z)), V((x + .56, 28.0, z))], .018, st, 6) for z in (.16, 1.05)]; [tube([V((x + e, 28.0, .16)), V((x + e, 28.0, 1.05))], .008, st, 5) for e in (-.37, -.19, 0, .19, .37)]
    ban = lambda n, w, h, at, rot: card(w, h, at, label('b' + n, 'geo_%s.png' % n, .8, aged=.05, rim=0), rot, bend=.10, nu=30, nv=6, curl=.12, seed=len(n)); ban('ban0', 15.2, 1.9, (0, 28.72, 3.6), (0, 0, 0))
    ban('ban1', 12.6, 1.55, (-16.6, 13, 9.0), (0, 0, pi / 2)); ban('ban2', 9.6, 1.4, (16.6, 11, 10.2), (0, 0, -pi / 2)); ban('ban3', 12, 1.5, (0, -22.4, 5.4), (0, 0, pi)); [tube([V((x, -22.42, 0)), V((x, -22.42, 6.4))], .05, st, 8) for x in (-6.3, 6.3)]
    for y in (-26, -14, -2, 10, 22): [lamp_(s, y) for s in (-1, 1)]
    for i, y in enumerate((-20, -8, 4, 16)): [tree_(s, y, i * 2 + (s > 0)) for s in (-1, 1)]


def truck():
    """북이랑 확성기를 실은 파란 트럭. 앞이 -y"""
    bl = tiny('trb', '#2c5ea8', .28, .25); bk = tiny('trk', '#1c1c20', .6); st = tiny('trs', '#9aa0a4', .3, .2); gl = shiny('trg', '#18222c', .06); wd = wood('trw', '#7c5c3c', '#50392a', 'y', .7, .8); wh = tiny('trh', '#c9ccce', .35)
    box((1.70, 1.35, .80), (0, -1.75, .98), bl, bev=.10, seg=4); box((1.64, 1.16, .84), (0, -1.76, 1.66), bl, bev=.10, seg=4); box((1.46, .03, .56), (0, -2.345, 1.66), gl, bev=.02); [box((.03, .66, .46), (s * .815, -1.80, 1.70), gl, bev=.01) for s in (-1, 1)]; [box((.012, .02, .02), (s * .86, -1.42, 1.28), st, bev=0) for s in (-1, 1)]; [tube([V((s * .50, -2.37, 1.40)), V((s * .16, -2.375, 1.60))], .007, bk, 5) for s in (-1, 1)]; box((1.72, .10, .24), (0, -2.44, .62), bk, bev=.03); box((1.0, .02, .16), (0, -2.44, .98), bk, bev=.01)
    for s in (-1, 1): box((.26, .04, .15), (s * .62, -2.43, 1.00), wh, bev=.03); LIT.append(('t', (.20, .01, .10), (s * .62, -2.456, 1.00), (0, 0, 0), '#fff2cc')); tube([V((s * .86, -2.2, 1.7)), V((s * 1.02, -2.3, 1.75))], .014, bk, 6); box((.05, .16, .24), (s * 1.05, -2.3, 1.72), bk, bev=.02)
    box((1.74, 2.9, .10), (0, .45, .86), wd, bev=.01); [box((.05, 2.9, .34), (s * .87, .45, 1.06), bl, bev=.01) for s in (-1, 1)]; box((1.74, .05, .34), (0, 1.90, 1.06), bl, bev=.01); box((1.1, 4.0, .16), (0, -.2, .60), bk, bev=.02)
    for y in (-1.55, 1.15): [lathe([(.0, -.10), (.17, -.10), (.19, -.07), (.30, -.10), (.34, -.06), (.34, .06), (.30, .10), (.19, .07), (.17, .10), (0, .10)], (s * .74, y, .34), bk, 30, (0, pi / 2, 0)) and cyl(.17, .21, (s * .74, y, .34), st, (0, pi / 2, 0), n=20) for s in (-1, 1)]
    # 큰북은 받침에 얹고, 확성기 둘
    rd = wood('trd', '#a8261e', '#74160f', 'x', .4, .4); sk = tiny('trl', '#eadfc6', .7); lathe([(0, -.36), (.40, -.36), (.47, -.20), (.50, 0), (.47, .20), (.40, .36), (0, .36)], (0, 1.05, 1.62), rd, 40, (pi / 2, 0, 0)); [cyl(.405, .02, (0, 1.05 + s * .362, 1.62), sk, (pi / 2, 0, 0), n=40) for s in (-1, 1)]; [ball(.018, (math.cos(a) * .425, 1.05 + s * .325, 1.62 + math.sin(a) * .425), tiny('trn', '#d8b24a', .3), sub=2) for s in (-1, 1) for a in [i * TAU / 22 for i in range(22)]]; [tube([V((s * .42, .75, .92)), V((s * .30, 1.05, 1.22)), V((s * .42, 1.35, .92))], .035, wd, 8) for s in (-1, 1)]
    for s in (-1, 1): lathe([(.05, 0), (.07, .10), (.12, .22), (.24, .36), (.27, .38), (.25, .37), (.10, .20), (.0, .10)], (s * .55, -.95, 1.98), wh, 28, (pi / 2, 0, 0)); tube([V((s * .55, -.95, 1.0)), V((s * .55, -.95, 1.98))], .02, st, 8)
    box((.62, .42, .40), (.42, -.25, 1.12), bk, bev=.02); box((.62, .42, .40), (-.42, -.25, 1.12), bk, bev=.02)


def car(c, k):
    """길 막힌 데 서서 경적 누르는 차. 앞이 +y"""
    b = tiny('cb%d' % k, c, .16, .15); bk = tiny('ck', '#17171b', .5); gl = shiny('cg', '#141c24', .05); st = tiny('cs', '#a9afb2', .25, .2); hw = .84
    pr = [(-2.15, .34), (-2.20, .62), (-2.12, .88), (-1.45, .95), (-1.00, 1.36), (.35, 1.40), (1.02, .98), (1.95, .86), (2.14, .66), (2.12, .34)]
    def S(u, v):
        n = len(pr) - 1; t = u * n; i = min(int(t), n - 1); a, q = pr[i], pr[i + 1]; f = t - i; y, z = a[0] + (q[0] - a[0]) * f, a[1] + (q[1] - a[1]) * f; e = abs(v * 2 - 1); w = hw - .14 * max(0, (z - .90) / .5); return V(((v * 2 - 1) * w, y, z - .05 * e ** 6))
    sheet(S, 54, 16, b)
    for s in (-1, 1):
        vs = [V((s * (hw - .14 * max(0, (z - .90) / .5)), y, z - .05)) for y, z in pr]; n = len(vs); obj('sd', vs + [V((s * hw, 0, .34))], [(i, i + 1, n) if s > 0 else (i + 1, i, n) for i in range(n - 1)], b, smooth=False); [obj('wn', [V((s * (hw - .14 * max(0, (z - .90) / .5) + .006), y, z - .05)) for y, z in P], [(0, 1, 2, 3) if s > 0 else (3, 2, 1, 0)], gl, smooth=False) for P in (((-1.26, 1.02), (-.36, 1.02), (-.36, 1.34), (-.94, 1.33)), ((-.29, 1.02), (.88, 1.02), (.38, 1.36), (-.29, 1.35)))]
        for y in (-1.38, 1.36): lathe([(0, -.09), (.19, -.09), (.20, -.06), (.29, -.09), (.31, -.05), (.31, .05), (.29, .09), (.20, .06), (.19, .09), (0, .09)], (s * .76, y, .31), bk, 28, (0, pi / 2, 0)); cyl(.18, .19, (s * .76, y, .31), st, (0, pi / 2, 0), n=18)
        LIT.append(('c%d' % k, (.26, .02, .12), (s * .58, 2.12, .72), (0, 0, 0), '#fff4d4')); LIT.append(('c%d' % k, (.26, .02, .12), (s * .58, -2.21, .74), (0, 0, 0), '#ff3a2a'))
    box((1.34, .02, .66), (0, .695, 1.215), gl, (1.01, 0, 0), bev=0); box((1.30, .02, .50), (0, -1.235, 1.175), gl, (-.83, 0, 0), bev=0); box((1.62, .10, .16), (0, 2.12, .44), bk, bev=.03); box((1.62, .10, .16), (0, -2.18, .44), bk, bev=.03); box((.44, .02, .10), (0, 2.18, .46), tiny('cp', '#e8e6dc', .4), bev=0)


def stall(w, d, c, k):
    """접이식 상. 천을 덮음"""
    st = nol.steel('sst', '#b4b8ba', .4, 72); [pipe([(sx * (w / 2 - .06), sy * (d / 2 - .05), 0), (sx * (w / 2 - .06), sy * (d / 2 - .05), .74)], .013, st, 8) for sx in (-1, 1) for sy in (-1, 1)]; m = dusty('sc%d' % k, c, .8, 0, .04, .25); box((w, d, .025), (0, 0, .755), m, bev=.004); sheet(lambda u, v: V(((u - .5) * (w + .02), -d / 2 - .006 - .016 * math.sin(u * 37 + k) * v, .765 - v * .52)), 60, 8, m, .003)


def bulb(x, y, z):      # 알전구 하나
    tube([V((x, y, z + .32)), V((x, y, z + .07))], .006, tiny('bw', '#1c1c20', .5), 5); cyl(.018, .05, (x, y, z + .05), tiny('bs', '#8a8a86', .3), n=10); LIT.append(('o', .042, (x, y, z)))


TT = dict(du=(9.4, -9.2, -.30), tae=(10.3, -6.6, -.55), eol=(-9.4, -5.4, .35), beon=(-6.6, -13.2, .18), mul=(-9.0, -12.6, .40), truck=(2.6, -17.4, -.12))
def put(n, objs):      # 앞(-y)이 북쪽을 보게 돌려 놓음. 파는 사람은 북쪽을 등지지 않게 반대로 서 있음
    x, y, a = TT[n]; k = len(LIT) if False else 0; move(objs, (x, y, 0), (0, 0, a))


def geoT():
    st = nol.steel('sst', '#b4b8ba', .4, 72); al = metal('alu', '#d3d6d6', .05, .3, 71, .5, .2); red = canvas('trd1', '#c4202a', '#c4202a', 5, 0, 2, 2); cb = dusty('tcb', '#c49a63', .85, 0, 0, .5); fl = label('tfl', 'geo_flag.png', .8, aged=.04, rim=0)
    def tag(n, w, at, rot): card(w, w * .656, at, label('g' + n, 'geo_%s.png' % n, .8, aged=.12, rim=0), rot, nu=4, nv=3, bend=.008)
    def frame(w, z=2.0): pipe([(-w / 2, .30, 0), (-w / 2, .30, z), (w / 2, .30, z), (w / 2, .30, 0)], .014, st, 8); pipe([(-w / 2, .30, z - .55), (w / 2, .30, z - .55)], .010, st, 8)
    # 두건 장사. 줄에 걸린 두건, 상 위에 접은 티랑 목장갑
    L0 = len(LIT)
    with rec() as q:
        stall(1.9, .7, '#3a5a8a', 0); frame(1.9)
        for i in range(6): x = -.78 + i * .31; c = red; sheet(lambda u, v, x=x, i=i: V((x + (u - .5) * .27 * (1 - v * .72), .285 - .012 * math.sin(v * 5 + i), 1.99 - v * .40)), 8, 10, c, .003)
        for i in range(7): x = -.80 + i * .265; sheet(lambda u, v, x=x, i=i: V((x + (u - .5) * .21, .285 - .010 * math.sin(v * 6 + i * 2), 1.44 - v * .26 + .012 * math.cos(u * 9))), 8, 6, red if i % 3 else canvas('tw1', '#f2ede0', '#f2ede0', 5, 0, 2, 2), .003)
        for i in range(3): [box((.30, .24, .022), (-.68 + i * .34, .10, .782 + j * .023), red, (0, 0, rr.uniform(-.06, .06)), bev=.008) for j in range(5)]
        for i in range(3): [box((.10, .20, .016), (.38 + i * .16, .06 + rr.uniform(-.02, .02), .778 + j * .016), tiny('tmj', '#b3202a', .95), (0, 0, rr.uniform(-.12, .12)), bev=.006) for j in range(6)]
        tag('st0', .56, (0, -.375, .56), (0, 0, .02)); bulb(-.5, .28, 2.10); bulb(.5, .28, 2.10)
    put('du', q.o); shift('du', L0); L0 = len(LIT)
    # 태극기 장사
    with rec() as q:
        stall(1.6, .65, '#8a3a34', 1); frame(1.7, 2.15); card(1.35, .90, (0, .27, 1.68), fl, (0, 0, 0), bend=.05, nu=16, nv=10, curl=.05); bk = cyl(.15, .34, (-.50, .02, .93), tiny('tbk', '#3f7fae', .4), n=24); [tube([V((-.50 + .09 * math.cos(i * 2.4) * (i % 4) / 3, .02 + .09 * math.sin(i * 2.4) * (i % 4) / 3, 1.0)), V((-.50 + .20 * math.cos(i * 2.4), .02 + .20 * math.sin(i * 2.4) * .8, 1.42))], .004, wood('sw', '#c09358', '#80572f', 'x', .4, 1), 5) for i in range(12)]
        for i in range(12): a = i * 2.4; p = V((-.50 + .20 * math.cos(a), .02 + .20 * math.sin(a) * .8, 1.42)); card(.22, .15, p + V((.11 * math.cos(a) * .4 + .06, 0, -.05)), fl, (0, rr.uniform(-.3, .3), a * .3), nu=4, nv=3, bend=.02)
        for i in range(3): [box((.36, .25, .012), (.05 + i * .40 - .02, .04, .776 + j * .012), tiny('tfw', '#f2efe6', .8), (0, 0, rr.uniform(-.05, .05)), bev=.004) for j in range(5)]; card(.24, .16, (.05 + i * .40 - .02, .04, .838), fl, (-pi / 2, 0, 0), nu=2, nv=2)
        tag('st1', .50, (.10, -.35, .55), (0, 0, -.03)); bulb(0, .28, 2.24)
    put('tae', q.o); shift('tae', L0); L0 = len(LIT)
    # 얼굴 그림. 낮은 상, 물감, 붓, 견본, 손님 앉는 걸상
    with rec() as q:
        stall(1.1, .55, '#e8d9b0', 2); card(1.02, .51, (0, .20, 1.10), label('gfc_', 'geo_face.png', .7, aged=.06, rim=0), (-.12, 0, 0), nu=4, nv=3); box((1.06, .012, .55), (0, .212, 1.10), cb, (-.12, 0, 0), bev=.002); [box((.03, .22, .03), (s * .4, .24, .90), cb, bev=0) for s in (-1, 1)]
        for i, c in enumerate(('#d02a34', '#1a4aa8', '#f6f4ee', '#1c1c22', '#f0b62a')): lathe([(0, 0), (.036, 0), (.038, .05), (.034, .052), (.033, .036), (0, .034)], (-.36 + i * .105, -.10, .768), tiny('pt%d' % i, c, .25), 20)
        lathe([(0, 0), (.040, 0), (.046, .10), (.042, .10), (.036, .01), (0, .01)], (.30, -.02, .768), tiny('pwc', '#9ec4d8', .2), 20); [tube([V((.30 + .02 * math.cos(i * 2), -.02 + .02 * math.sin(i * 2), .78)), V((.30 + .055 * math.cos(i * 2), -.02 + .055 * math.sin(i * 2), .97))], .0035, wood('sw', '#c09358', '#80572f', 'x', .4, 1), 6) for i in range(5)]; box((.16, .12, .05), (.42, .10, .795), tiny('ptis', '#f1e4e4', .9), bev=.01); tag('st2', .44, (0, -.30, .54), (0, 0, .02)); bulb(.0, .10, 1.72); pipe([(.55, .25, 0), (.55, .25, 2.04), (0, .10, 2.04)], .010, st, 8)
        rs = plastic('trs1', '#c8403a', .4, 81, .5)
        for x, y in ((-.15, -.95), (-.95, -.35)): cyl(.15, .025, (x, y, .30), rs, n=28, bev=.01); [tube([V((x + math.cos(a) * .10, y + math.sin(a) * .10, .295)), V((x + math.cos(a) * .15, y + math.sin(a) * .15, 0))], .012, rs, 8) for a in (.78, 2.35, 3.92, 5.49)]
    put('eol', q.o); shift('eol', L0); L0 = len(LIT)
    # 번데기랑 오징어 수레
    with rec() as q:
        gn = metal('cart2', '#c8a23a', .7, .45, 73, 1); rb = tiny('rub', '#26262a', .7); box((1.30, .62, .60), (0, 0, .50), gn, bev=.012); box((1.38, .70, .03), (0, 0, .815), al, bev=.006); [cyl(.15, .05, (sx * .48, sy * .33, .15), rb, (pi / 2, 0, 0), n=28) for sx in (-1, 1) for sy in (-1, 1)]; frame(1.3, 2.05); aw = canvas('taw', '#d8452e', '#f4ecda', 9, 0, 6, 1); sheet(lambda u, v: V(((u - .5) * 1.7, .45 - v * 1.05, 2.12 - .16 * v - .02 * math.cos(u * TAU * 6) * v)), 60, 8, aw, .004)
        x = -.34; box((.42, .34, .07), (x, 0, .866), metal('brn', '#5b6a72', .8, .5, 76), bev=.01); lathe([(0, 0), (.165, 0), (.185, .02), (.190, .15), (.198, .155), (.198, .163), (.180, .160), (.174, .03), (0, .025)], (x, 0, .905), al, 48); br = tiny('qbd', '#7a4a26', .25, .1)
        for i in range(140): a = rr.random() * TAU; d = .165 * rr.random() ** .5; ball((.0125, .0062, .0062), (x + math.cos(a) * d, math.sin(a) * d, 1.035 + .010 * rr.random()), br, (0, rr.uniform(-.4, .4), rr.uniform(0, 6.3)), sub=1)
        # 오징어 집게에 물려 널어 둠, 불판
        sq = tiny('sq', '#c98a5a', .6); pipe([(-.60, .28, 1.72), (.60, .28, 1.72)], .005, st, 6)
        for i in range(5): x = -.48 + i * .24; sheet(lambda u, v, x=x: V((x + (u - .5) * .15 * (.35 + .65 * min(1, v * 2.2)), .272 + .008 * math.sin(v * 9), 1.72 - .24 * v)), 8, 10, sq, .004); [tube([V((x - .05 + j * .017, .272, 1.49)), V((x - .055 + j * .018 + rr.uniform(-.01, .01), .268, 1.40)), V((x - .055 + j * .018 + rr.uniform(-.02, .02), .275, 1.31))], .004, sq, 5, smooth=3) for j in range(7)]
        box((.44, .32, .05), (.34, 0, .855), metal('brn', '#5b6a72', .8, .5, 76), bev=.01); [tube([V((.15 + i * .042, -.15, .885)), V((.15 + i * .042, .15, .885))], .004, st, 5) for i in range(10)]; LIT.append(('b', (.36, .26, .01), (.34, 0, .872), (0, 0, 0), '#ff6a2a')); tag('st5', .54, (0, -.325, .54), (0, 0, 0)); bulb(-.35, -.05, 1.72); bulb(.35, -.05, 1.72)
    put('beon', q.o); shift('beon', L0); L0 = len(LIT)
    # 물이랑 김밥. 아이스박스, 상자
    with rec() as q:
        stall(1.5, .65, '#4a8a5a', 3); ib = plastic('ibx', '#d9573a', .4, 77, .6); box((.60, .40, .36), (-.98, .10, .19), ib, bev=.02); box((.62, .42, .06), (-.98, .10, .40), tiny('ibl', '#f1ede2', .4), bev=.02); wt = tiny('wb', '#c4e0ee', .18); cp = tiny('wc', '#2a6ab8', .3)
        for i in range(10): p = V((-.60 + (i % 5) * .085, -.05 + (i // 5) * .10, .768)); lathe([(0, 0), (.030, 0), (.032, .01), (.032, .13), (.014, .165), (.014, .18)], p, wt, 14); cyl(.016, .016, p + V((0, 0, .188)), cp, n=12)
        for i in range(8): p = V((-.05 + (i % 4) * .085, -.05 + (i // 4) * .10, .768)); lathe([(0, 0), (.031, 0), (.033, .008), (.033, .108), (.028, .118), (0, .118)], p, tiny('can', '#3f9a56', .2), 16)
        for i in range(14): p = V((.42 + (i % 3) * .10, .0 + rr.uniform(-.02, .02), .785 + (i // 3) * .034)); cyl(.020, .22, p, tiny('foil', '#c9ced2', .25), (pi / 2, 0, rr.uniform(-.08, .08)), n=12)
        tag('st3', .46, (-.36, -.345, .56), (0, 0, .03)); tag('st4', .46, (.38, -.345, .54), (0, 0, -.03)); pipe([(-.7, .28, 0), (-.7, .28, 2.0), (.7, .28, 2.0), (.7, .28, 0)], .012, st, 8); bulb(0, .28, 1.98 - .30)
    put('mul', q.o); shift('mul', L0); L0 = len(LIT)
    with rec() as q: truck()
    put('truck', q.o); shift('truck', L0)
    for k, (c, x, y, a) in enumerate((('#c9ccd0', -5.6, -27.4, .05), ('#7a1f26', 1.4, -27.0, -.04), ('#23344a', 7.2, -27.6, .03))):
        L0 = len(LIT)
        with rec() as q: car(c, k)
        move(q.o, (x, y, 0), (0, 0, a)); TT['car%d' % k] = (x, y, a); shift('car%d' % k, L0)
    # 길 막는 것: 통제판, 주황 고깔
    og = tiny('cone', '#e8622a', .5); wh = tiny('conw', '#f0ece4', .5)
    for x in (-10.4, -8.2, -3.1, 4.3, 9.6, 11.2): lathe([(0, .70), (.02, .70), (.035, .60), (.055, .46)], (x, -24.3, .02), og, 24); lathe([(.055, .46), (.085, .30)], (x, -24.3, .02), wh, 24); lathe([(.085, .30), (.135, .03), (.0, .03)], (x, -24.3, .02), og, 24); box((.36, .36, .03), (x, -24.3, .015), og, bev=.008)
    for x in (-6.0, 1.0, 7.0):
        [box((.05, .5, .05), (x + s * .75, -24.0, .03), st, bev=0) for s in (-1, 1)]; [tube([V((x + s * .75, -24.0, .03)), V((x + s * .75, -24.0, 1.1))], .02, st, 8) for s in (-1, 1)]; card(1.44, .72, (x, -24.03, .74), label('grd', 'geo_road.png', .5, aged=.15, rim=0), (0, 0, 0), nu=2, nv=2); card(1.44, .72, (x, -23.97, .74), label('grd', 'geo_road.png', .5, aged=.15, rim=0), (0, 0, pi), nu=2, nv=2)
    # 지하철 들어가는 데. 계단은 남쪽으로 내려감
    con = concrete('sbc', '#b8b2a6', '#8d867a', 60, .8); ti = tiny('sbt', '#cfd4d2', .3); x = 14.9; y = -20.5
    for s in (-1, 1): box((.18, 5.2, 1.02), (x + s * 1.25, y, .65), con, bev=.02); [tube([V((x + s * 1.25, y - 2.5, 1.16)), V((x + s * 1.25, y + 2.5, 1.16))], .025, st, 8)]; box((.12, 5.2, 3.2), (x + s * 1.22, y, -1.45), ti, bev=0)
    box((2.6, .18, 1.02), (x, y - 2.6, .65), con, bev=.02); [box((2.4, .32, .17), (x, y + 2.3 - i * .30, .06 - i * .17), con, bev=.01) for i in range(16)]; [pipe([(x + s * 1.2, yy, 1.1), (x + s * 1.2, yy, 2.6)], .035, st, 10) for s in (-1, 1) for yy in (y - 2.4, y + 2.4)]; sheet(lambda u, v: V((x + (u - .5) * 2.9, y - 2.8 + v * 5.6, 2.62 + .34 * math.sin(u * pi))), 14, 8, shiny('sbg', '#3a5a68', .1), .02); box((2.7, .16, .66), (x, y + 2.62, 2.72), tiny('sbk', '#1c1c20', .5), bev=.02); LIT.append(('q', 'geo_sub.png', 2.5, .60, (x, y + 2.71, 2.72), (0, 0, pi))); LIT.append(('q', 'geo_sub.png', 2.5, .60, (x, y + 2.53, 2.72), (0, 0, 0)))
    # 공중전화 부스 하나, 길가 쓰레기통, 신문지 깐 자리
    bx = metal('pbx', '#3f7f9a', .4, .4, 62); gl = shiny('pgl', '#8fb0bc', .05); px, py = -15.6, -17.6
    [box((.07, .07, 2.2), (px + sx * .45, py + sy * .45, 1.24), bx, bev=.01) for sx in (-1, 1) for sy in (-1, 1)]; box((1.02, 1.02, .22), (px, py, 2.42), bx, bev=.03); gy = tiny('pgy', '#b9c4c8', .45, .2); dk_ = tiny('pdk', '#23282c', .4); kb_ = tiny('pkb', '#e8ebe6', .4); lc = tiny('plc', '#8fa878', .3); yl = tiny('pyl', '#e0a83a', .5)
    # 가운데 칸막이에 붙은 전화기. 앞이 -y. 왼쪽에 수화기, 오른쪽에 화면이랑 단추
    box((.90, .03, 1.96), (px, py + .15, 1.12), gy, bev=.004); [box((.05, .84, .05), (px - .45, py, z), bx, bev=.006) for z in (.34, 1.06, 2.08)]; box((.02, .84, .70), (px - .45, py, .70), gy, bev=0); X = px - .20; box((.40, .20, .54), (X, py + .03, 1.40), tiny('pph', '#c8d0c8', .4), bev=.02); box((.23, .012, .46), (X + .07, py - .072, 1.40), dk_, bev=.004); box((.15, .008, .052), (X + .07, py - .080, 1.575), lc, bev=.002)
    for i in range(12): box((.036, .012, .028), (X + .025 + (i % 3) * .046, py - .082, 1.50 - (i // 3) * .040), kb_, bev=.003)
    box((.05, .010, .008), (X + .145, py - .082, 1.50), st, bev=0); box((.09, .010, .010), (X + .07, py - .082, 1.315), yl, bev=0); box((.075, .012, .055), (X + .07, py - .080, 1.225), st, bev=.004); tube([V((X - .125, py - .080, 1.56)), V((X - .125, py - .125, 1.54)), V((X - .125, py - .125, 1.33)), V((X - .125, py - .080, 1.31))], .024, dk_, 10); [cyl(.034, .030, (X - .125, py - .092, z), dk_, (pi / 2, 0, 0), n=16) for z in (1.57, 1.30)]
    tube([V((X - .125, py - .10, 1.28)), V((X - .17, py - .11, 1.10)), V((X - .09, py - .13, 1.02)), V((X - .02, py - .10, 1.10)), V((X + .0, py - .07, 1.16))], .007, st, 6, 8); box((.46, .24, .02), (X, py + .03, 1.02), st, bev=.005); box((.19, .15, .035), (X + .10, py + .04, 1.05), yl, bev=.004) 
    LIT.append(('b', (.7, .7, .02), (px, py, 2.30), (0, 0, 0), '#f0fbff')); [card(.62, .13, (px, py + s * .517, 2.42), label('pjh', 'geo_jeon.png', .5), (0, 0, 0 if s < 0 else pi)) for s in (-1, 1)]


SHIFT = {}
def shift(n, L0):      # 물건이랑 같이 옮긴 빛나는 것
    for i in range(L0, len(LIT)): SHIFT[i] = TT[n]


def geoL():
    """앞에서 모은 빛나는 것만 남김"""
    for f in (geoA, geoB, geoC, geoS, geoT): f()
    [bpy.data.objects.remove(o) for o in list(bpy.data.objects) if o.type == 'MESH']
    def im(n): q = 'l' + n[:-4]; return bpy.data.materials.get(q) or label(q, n, .5, aged=0, rim=0)
    for i, a in enumerate(LIT):
        with rec() as q:
            if a[0] == 'v': _, s, y, z, n = a; [card(1.04, 3.12, F(s, y + e * .128, .74, z), im(n), (0, 0, 0 if e < 0 else pi), nu=1, nv=2) for e in (-1, 1)]
            elif a[0] == 'f': _, p, sg, w, h, n = a; card(w, h, (p[0], p[1] - sg * .04, p[2]), im(n), (0, 0, 0 if sg > 0 else pi), nu=1, nv=1)
            elif a[0] == 'q': card(a[2], a[3], a[4], im(a[1]), a[5], nu=2, nv=1)
            elif a[0] == 'o': ball((a[1], a[1], a[1] * 1.2), a[2], glow('lo', '#ffe2a0'), sub=2)
            elif len(a) == 5: box(a[1], a[2], glow('l' + a[4][1:], a[4]), a[3], bev=0)
            else: s, y, z, w, h, d, n = a; card(w, h, F(s, y, d + .012, z), im(n), (0, 0, pi / 2 if s < 0 else -pi / 2), nu=1, nv=1)
        if i in SHIFT: x, y, r = SHIFT[i]; move(q.o, (x, y, 0), (0, 0, r))


def geoQ():
    """손에 드는 것. 하나씩 떨어져 나옴"""
    wd = wood('qw', '#c79a63', '#8a6236', 'x', .5, .4); al = metal('qal', '#c9cdd0', .05, .3, 80, .8, .2); bk = tiny('qk', '#1c1c20', .5)
    with rec() as q: w = tiny('qwt', '#8fc3e4', .14); lathe([(0, .006), (.120, 0), (.134, .02), (.134, .10), (.126, .115), (.134, .13), (.134, .21), (.126, .225), (.134, .24), (.134, .31), (.105, .37), (.036, .41), (.034, .455), (.028, .455), (.0, .45)], (0, 0, 0), w, 44); cyl(.037, .04, (0, 0, .455), tiny('qwc', '#e8f0f4', .3), n=24)
    part('jug', q.o, (0, 0, 0), (0, 0, 0))
    with rec() as q: tube([V((0, 0, 0)), V((0, 0, .34))], .011, wd, 12); ball((.020, .020, .026), (0, 0, .345), wd, sub=3)
    part('chae', q.o, (0, 0, 0), (.5, 0, 0))
    with rec() as q: box((.34, .24, .40), (0, 0, .20), al, bev=.012, seg=3); box((.345, .006, .36), (0, -.121, .20), al, bev=.003); pipe([(-.09, 0, .40), (-.09, 0, .45), (.09, 0, .45), (.09, 0, .40)], .009, bk, 10); [box((.35, .245, .012), (0, 0, z), al, bev=.003) for z in (.05, .35)]
    part('cheol', q.o, (0, 0, 0), (1.0, 0, 0))
    with rec() as q: lathe([(0, 0), (.165, 0), (.180, .020), (.186, .021), (.186, .024), (.176, .022), (.160, .004), (0, .004)], (0, 0, 0), al, 48)
    part('sik', q.o, (0, 0, 0), (1.5, 0, 0))      # 쟁반
    with rec() as q:      # 고무장갑. 바람 넣어 머리에 쓰는 것
        rg = tiny('qrg', '#e8542e', .35, .1); f = [('b', V((0, 0, .02)), (.075, .070, .085))]; ball((.080, .062, .075), (0, 0, .060), rg, sub=4)
        for i in range(4): a = (i - 1.5) * .24; p = V((math.sin(a) * .062, 0, .105)); tube([p, p + V((math.sin(a) * .06, 0, .075)), p + V((math.sin(a) * .105, 0, .135))], lambda t: .023 - .004 * t, rg, 14, smooth=3); ball(.0195, p + V((math.sin(a) * .105, 0, .137)), rg, sub=3)
        tube([V((.062, 0, .050)), V((.115, 0, .080)), V((.130, 0, .128))], lambda t: .024 - .003 * t, rg, 14, smooth=3); ball(.0212, V((.130, 0, .130)), rg, sub=3); lathe([(.070, 0), (.092, -.030), (.098, -.050), (.094, -.050), (.066, 0)], (0, 0, .020), rg, 32)
    part('gomu', q.o, (0, 0, 0), (2.0, 0, .06))
    with rec() as q: tube([V((0, 0, 0)), V((0, 0, .40))], .0045, wd, 8); card(.27, .18, (.139, 0, .305), label('qfl', 'geo_flag.png', .8, aged=.02, rim=0), (0, 0, 0), bend=.018, nu=14, nv=8)
    part('gi', q.o, (0, 0, 0), (2.5, 0, 0))
    with rec() as q: tube([V((0, 0, 0)), V((0, 0, .19))], .0040, wood('qb', '#a8402e', '#74281c', 'z', .3, .2), 8); lathe([(.0050, 0), (.0056, .012), (.0050, .026)], (0, 0, .19), al, 14); lathe([(.0048, .0), (.0062, .010), (.0050, .022), (.0010, .036), (0, .037)], (0, 0, .215), tiny('qbh', '#3a2a22', .9), 14)
    part('but', q.o, (0, 0, 0), (3.0, 0, 0))
    # 그해 새 공. 벌집무늬 말고 흰 바탕에 바람개비 네 개
    WH, GO, RE, GN = tiny('gw', '#f4f0e4', .22, .1), tiny('gg', '#c9a04a', .25, .1), tiny('gr_', '#c8302a', .25, .1), tiny('gn', '#4f5a50', .3, .1); bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=6, radius=1); vs = [v.co.normalized() for v in bm.verts]; fs = [[v.index for v in f.verts] for f in bm.faces]; bm.free(); N = [V(v).normalized() for v in ((1, 1, 1), (1, -1, -1), (-1, 1, -1), (-1, -1, 1))]; ph = (1 + 5 ** .5) / 2; P5 = [V(v).normalized() for a in (1, -1) for b in (ph, -ph) for v in ((0, a, b), (a, b, 0), (b, 0, a))]; P6 = [V(v).normalized() for v in [(a, b, c) for a in (1, -1) for b in (1, -1) for c in (1, -1)] + [w for a in (1, -1) for b in (1, -1) for w in ((0, a * ph, b / ph), (a * ph, b / ph, 0), (a / ph, 0, b * ph))]]; NN = [n / 2.3274 for n in P5] + [n / 2.2673 for n in P6]
    def seam(d): q = sorted((d.dot(n) for n in NN), reverse=True); return (q[0] - q[1]) / q[0]
    o = obj('gong', [d * (.105 - .0016 * math.exp(-(seam(d) / .010) ** 2)) for d in vs], fs, WH); [o.data.materials.append(m) for m in (GO, RE, GN)]
    def ink(c):
        n = max(N, key=lambda q: c.dot(q)); a = n.angle(c); u = n.orthogonal().normalized(); w = n.cross(u); th = math.atan2(c.dot(w), c.dot(u)); k = ((th + a * 2.1) / TAU * 3) % 1; R = .70 * (1 - k) ** .75      # 세 날이 한쪽으로 휜 바람개비
        if a > R + .035 or a < .05: return 0
        if a > R - .012: return 1
        return 3 if k > .72 or a < .10 else 2 if a > R * .56 else 1
    for f in o.data.polygons: f.material_index = ink(f.center.normalized())
    part('gong', [o], (0, 0, 0), (3.6, 0, .12))
    # 치우는 것: 까만 봉지, 찌그러진 캔, 신문지 뭉치, 물병
    with rec() as q: bg = shiny('qbg', '#1c1c22', .25); ball((.20, .18, .24), (0, 0, .22), bg, sub=5, f=lambda p: p * (1 + .16 * mnoise.noise(p * 11) + .08 * mnoise.noise(p * 26))); lathe([(.05, 0), (.03, .05), (.07, .12), (.09, .15)], (0, 0, .43), bg, 24, wob=.4)
    part('bong', q.o, (0, 0, 0), (4.2, 0, 0))
    with rec() as q: ball((.034, .030, .058), (0, 0, .034), tiny('qcn', '#c8302a', .2, .2), (1.45, 0, 0), sub=4, f=lambda p: p * (1 + .14 * mnoise.noise(p * 60)))
    part('kaen', q.o, (0, 0, 0), (4.7, 0, 0))
    with rec() as q: ball((.09, .08, .065), (0, 0, .06), tiny('qnp', '#d8d4c8', .95, .3), sub=5, f=lambda p: p * (1 + .30 * mnoise.noise(p * 24) + .12 * mnoise.noise(p * 60)))
    part('jongi', q.o, (0, 0, 0), (5.0, 0, 0))
    with rec() as q: lathe([(0, 0), (.030, 0), (.032, .01), (.032, .13), (.014, .165), (.014, .18), (0, .18)], (0, 0, 0), tiny('wb', '#c4e0ee', .18), 18); cyl(.0326, .042, (0, 0, .078), tiny('wl', '#f4f6f6', .35), n=18); cyl(.0328, .010, (0, 0, .070), tiny('wc', '#2a6ab8', .3), n=18); cyl(.016, .016, (0, 0, .188), tiny('wc', '#2a6ab8', .3), n=14)
    part('mul', q.o, (0, 0, 0), (5.4, 0, 0))


VIEW = dict(geoA=((10, -26, 2.2), (-17, -4, 6), 70), geoB=((-10, -26, 2.2), (17, -4, 6), 70), geoC=((0, 0, 8), (0, 52, 14), 80), geoS=((0, -2, 2.0), (0, 31, 7), 60), geoT=((1, -2.2, 2.4), (0, -16, .9), 78), geoL=((0, -26, 3), (0, 10, 7), 76), geoQ=((2.6, -4.2, 1.8), (2.6, 0, .2), 74))
if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); random.seed(3)
    if what in ('geoG', 'geoW'):
        o = ground.flat(-RW, RW, Y0, Y1, 0, road(), what, .4, .02)
        if what == 'geoW': bpy.data.objects.remove(o); m = pave(); o = ground.flat(-SW - .2, SW + .2, Y0, Y1, .14, m, what, .4, .006); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.delete(bm, geom=[f for f in bm.faces if abs(f.calc_center_median().x) < RW + .15 or abs(f.calc_center_median().x - 14.9) < 1.1 and abs(f.calc_center_median().y + 20.5) < 2.5], context='FACES'); bm.to_mesh(o.data); bm.free()
        if prev: preview(A[-1], (0, -26, 9), (0, -6, 0), 70, (1200, 800), 16, power=3)
        else: ground.bake_flat(o, what, 4096 if what == 'geoG' else 3072, 8192 if what == 'geoG' else 6144, 6); one_material(o, what); export(what, [o])
    else:
        globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
        if what == 'geoS': [obs.append(box((.30, 1.0, .16), (s * 12.0, -29.5 + i, .07), concrete('kerb', '#b0a99c', '#857e72', 66), bev=.02)) for i in range(68) for s in (-1, 1)]
        if prev:
            obj('g', [(-60, -60, -.001), (60, -60, -.001), (60, 60, -.001), (-60, 60, -.001)], [(0, 1, 2, 3)], tiny('g', '#5a5a60', .9)); preview(A[-1], *VIEW[what], (1500, 900), 24, power=3)
            if what == 'geoT':
                for i, (a, b, f) in enumerate((((8.4, -12.4, 1.7), (9.6, -8.6, .9), 50), ((-8.0, -8.6, 1.7), (-9.8, -4.6, 1.0), 50), ((5.4, -8.8, 1.6), (6.2, -5.2, .8), 50), ((-5.0, -17.2, 1.7), (-6.4, -13.6, 1.0), 50), ((6.4, -16.4, 1.7), (10.0, -14.6, .8), 54), ((-5.6, -21.6, 2.0), (-1.6, -16.6, 1.0), 56), ((9.0, -13.4, 2.4), (14.9, -20.5, .6), 60), ((-2, -33, 1.8), (2, -26, .6), 70), ((-15.2, -18.9, 1.55), (-15.7, -17.6, 1.35), 48))): preview(A[-1].replace('.png', '_%d.png' % i), a, b, f, (900, 620), 24, power=3)
        elif what == 'geoL':
            import json; at = json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'img', 'geo_lit.json'))); one = tiny('geoL', '#ffffff', .5)      # 굽지 않음. 그림 한 장에서 자리만 옮겨 씀
            for q in obs:
                n = q.data.materials[0].name.split('.0')[0]; key = n[1:] + '.png' if n[1:] + '.png' in at else '#' + n[1:] if '#' + n[1:] in at else '#ffe2a0' if n == 'lo' else None
                if key is None: print('자리 없음', n); key = '#ffffff'
                x, y, w, h = at[key]; lab = q.data.uv_layers.get('lab'); old = [tuple(d.uv) for d in lab.data] if lab and key[0] != '#' else [(.5, .5)] * len(q.data.loops)
                while q.data.uv_layers: q.data.uv_layers.remove(q.data.uv_layers[0])
                nl = q.data.uv_layers.new(name='atlas')
                for d, u in zip(nl.data, old): d.uv = (x + u[0] * w, y + u[1] * h)
                q.data.materials.clear(); q.data.materials.append(one)
            o = join(what, obs)
            for l in [l for l in o.data.uv_layers if l.name != 'atlas']: o.data.uv_layers.remove(l)
            export(what, [o])
        else: o = join(what, obs); soft(o, 42); bake(o, what, 4096 if what != 'geoC' else 2048, 6, floor=what not in ('geoQ', 'geoL', 'geoC')); one_material(o, what); L = split(o) if PARTS else [o]; export(what, [q for q in L if len(q.data.polygons)])
