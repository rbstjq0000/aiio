# 얼음땡 상가 맵. 2002년 앞뒤 거리 사진(적벽돌 상가, 줄무늬 천막, 판 간판, 노란 학원차) 보고 새로 만든 것. 자리는 EolSang.cs랑 같은 x, z를 그대로 씀(여기선 x, y). 유니티에서는 180도 돌려 놓음
# saA 일 층 벽이랑 바닥, 천장(벽은 토막마다 따로. 가리면 비쳐 보이게), saP 벽에 붙은 종이랑 문방구 진열(토막 이름이 벽이랑 같음), saB 이층 삼층, saS 간판, saW 천막, saI 가게 안 물건, saU 비디오 가게랑 세탁소, saV 비디오 꽂이
# saY 마당, 골목, 옥상 살림, saN 노란 학원차, saF 둘레 담이랑 난간, saQ 유리, saG0~3 바닥. 간판 그림은 labels24.py
# 미리 보기: PV=폴더 ./run.sh sae.py saA ...   뽑기: ./run.sh sae.py saA ...
import sys, os, json; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from sang import *
from danji import bike, loft, spl, shinyp, win as dwin
from noe import leaves
from toys import shiny
import sang, danji, ground
R = random.Random(24); T = .16; CE = 2.66; HD = 2.14
J = json.load(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'img', 'sge.json')))
def E(k, w, h, loc, rot=(0, 0, 0), curl=0, nu=6):
    (W_, H_), (x, y, a, b) = J['size'], J['box'][k]; return card(w, h, loc, M('sge', label, 'sge.png', .34, aged=.2, rim=0), rot, ((x + 2) / W_, 1 - (y + b - 2) / H_, (x + a - 2) / W_, 1 - (y + 2) / H_), nu=nu, nv=3, curl=curl)
A_ = {'s': 0, 'n': pi, 'w': -pi / 2, 'e': pi / 2}      # 어느 쪽을 보나
OFF = {'s': (0, -1), 'n': (0, 1), 'w': (-1, 0), 'e': (1, 0)}
G_ = {}
def put(name, objs): G_.setdefault(name, []).extend(objs if isinstance(objs, (list, tuple)) else [objs])
def close():
    for n, q in G_.items():
        lo = [min((o.matrix_world @ Vector(b))[i] for o in q for b in o.bound_box) for i in range(3)]; hi = [max((o.matrix_world @ Vector(b))[i] for o in q for b in o.bound_box) for i in range(3)]; part(n, q, ((lo[0] + hi[0]) / 2, (lo[1] + hi[1]) / 2, lo[2]))
def bw(): return M('bw', mun.brickw, '#93503c', '#743a2a', '#a89c8c', 2)
def lo(): return M('lo', plaster, '#d9d5c4', '#7a9c92', 1.05, .5, 5, 9)       # 아래쪽 청록 띠를 칠한 복도 벽
def cr(): return M('crm', plaster, '#e2dac4', '#c9b48c', .9, .5, 8, 9)
def tz():
    """도끼다시 바닥. 돌 조각이 박히고 놋쇠 줄이 있음"""
    g = Graph('tz'); x, y, z = g.xyz(); a = g.cell(46); b = g.cell(70, v=g.sc((1, 1, 1), off=(3, 1, 0))); mid = g.noise(1.4, 6, .65); col = g.mix('#a9a497', '#8f8a7c', g.step(mid, .4, .66)); col = g.mix(col, '#e2dccb', g.step(a, .20, .12)); col = g.mix(col, '#4a463e', g.step(b, .15, .09)); ln = g.mx(g.step(g.math('ABSOLUTE', g.math('FRACT', x / 1.2) - .5), .497, .4985), g.step(g.math('ABSOLUTE', g.math('FRACT', (y - .4) / 1.2) - .5), .497, .4985)); col = g.mix(col, '#a88a4a', ln); st_ = g.step(g.noise(.9, 7, .66, v=g.warp(.5, 1.1)), .52, .70); col = g.mix(col, '#5c5446', st_ * .5); col = g.mix(col, '#2e2820', g.step(g.dirt(.2), .3, .9) * .55); return g.done(col, .34 + mid * .16 + st_ * .2, 0, a * .1, .001, 0)
def sq_(name, c1, c2, s=.30, mo='#6a6458', rough=.4, seed=0):
    """네모 타일 바닥"""
    g = Graph(name); b = g.n('TexBrick', offset=0, squash=1.0); g.put(g.pos(), b.inputs['Vector']); b.inputs['Scale'].default_value = 1.0
    for k, q in (('Mortar Size', .003), ('Mortar Smooth', .2), ('Brick Width', s), ('Row Height', s), ('Bias', 0)): b.inputs[k].default_value = q
    b.inputs['Color1'].default_value = (0, 0, 0, 1); b.inputs['Color2'].default_value = (1, 1, 1, 1); b.inputs['Mortar'].default_value = (.5, .5, .5, 1); r, _, _ = g.xyz(So(g, b.outputs[0])); m = So(g, b.outputs[1]); mid = g.noise(1.2, 6, .66, v=g.sc((1, 1, 1), off=(seed, 0, 0))); f = g.noise(50, 4, .7)
    col = g.mix(g.mix(c1, c2, r), mo, m * .8); col = g.mix(col, '#5a4a38', g.step(mid, .54, .74) * .45); col = g.mix(col, '#2c241c', g.step(f, .60, .76) * .22); col = g.mix(col, '#2a221a', g.step(g.dirt(.2), .3, .9) * .55); return g.done(col, rough + mid * .2, 0, (1 - m) + f * .06, .0015, 0)


# ── 일 층 ──
SEG = []      # (이름, 어느 줄, a, b, 자리)
def wall(nm, ax, at, a0, a1, holes=(), ext=0, only_low=()):
    """벽 한 줄. ax가 x면 가로로 뻗음. ext는 바깥이 어느 쪽(-1, 1), 안벽이면 0. 토막 하나에 오른쪽 문 위까지 묶음"""
    al_ = al()
    def two(a, b, z0, z1, h=False):
        q = []
        for s in (-1, 1):
            m = bw() if ext == s else lo() if nm in ('x76', 'x6a', 'x6b') and (s == (-1 if nm == 'x76' else 1)) or nm in ('zi4', 'zi2') else cr(); c = at + s * T / 4; q.append(box((b - a, T / 2, z1 - z0) if ax == 'x' else (T / 2, b - a, z1 - z0), ((a + b) / 2, c, (z0 + z1) / 2) if ax == 'x' else (c, (a + b) / 2, (z0 + z1) / 2), m, bev=0))
        return q
    def bar(a, z, w, h, d=T + .05): return box((w, d, h) if ax == 'x' else (d, w, h), (a, at, z) if ax == 'x' else (at, a, z), al_, bev=.006)
    a = a0; i = 0; hs = list(holes) + [(None, 0)]
    for h, w in hs:
        e = abs(w) / 2; b = a1 if h is None else h - e; q = []; n = f'w_{nm}{i}'
        if b - a > .01: q += two(a, b, 0, CE); SEG.append((n, nm, a, b))
        if h is not None:
            top = HD if w > 0 else 2.05; q += two(h - e, h + e, top, CE); q += [bar(h - e + .03, top / 2 if w > 0 else (top + .40) / 2, .06, top if w > 0 else top - .40), bar(h + e - .03, top / 2 if w > 0 else (top + .40) / 2, .06, top if w > 0 else top - .40), bar(h, top - .03, e * 2, .06)]
            if w < 0: q += two(h - e, h + e, 0, .37); q.append(bar(h, .385, e * 2, .05, T + .12))
        put(n, q); a = a1 if h is None else h + e; i += 1
LINES = dict(x6a=('x', 6, -10, -4, ((-5, 1.3),), 0), x6b=('x', 6, -2, 4, ((3.1, 1.3),), 0), x76=('x', 7.6, -10, 4, ((-8.6, 1.3), (-3.3, 1.2), (-1.2, 1.3), (3, 1.3)), 0), x10=('x', 10, -10, 4, ((-6.4, -1.4), (-3.3, 1.2)), 1),
    zw=('y', -10, 3, 10, ((6.8, 1.5),), -1), ze=('y', 4, 3, 10, ((6.8, 1.5), (8.9, -1.2)), 1), zi4=('y', -4, 3.08, 5.92, (), 0), zi2=('y', -2, 3.08, 5.92, (), 0), zp=('y', -4.4, 7.68, 9.92, (), 0), zq=('y', -2.2, 7.68, 9.92, (), 0))
def segs():
    """벽 토막 이름만 다시 셈(saP가 같은 이름으로 묶으려고)"""
    out = []
    for nm, (ax, at, a0, a1, hs, ext) in LINES.items():
        a = a0
        for i, (h, w) in enumerate(list(hs) + [(None, 0)]): b = a1 if h is None else h - abs(w) / 2; out.append((f'w_{nm}{i}', nm, a, b)); a = a1 if h is None else h + abs(w) / 2
    return out
SHOP = {'f_a': (-10, -7.9), 'f_b': (-6.5, -4), 'f_c': (-2, .3), 'f_d': (1.7, 4)}      # 앞쪽 유리창
def saA():
    for nm, (ax, at, a0, a1, hs, ext) in LINES.items(): wall(nm, ax, at, a0, a1, hs, ext)
    a_ = al(); c = con(); b = bw()
    for k, (x0, x1) in SHOP.items():
        with rec() as r:
            sill = .62 if k in ('f_a', 'f_b') else .40; box((x1 - x0, .08, sill), ((x0 + x1) / 2, 2.96, sill / 2), b, bev=0); box((x1 - x0, .08, sill), ((x0 + x1) / 2, 3.04, sill / 2), cr(), bev=0); box((x1 - x0, .22, .05), ((x0 + x1) / 2, 2.98, sill + .02), a_, bev=.006)
            pane(x0 + .06, x1 - .06, sill + .05, 2.12, 2 if k in ('f_a', 'f_b') else 2, a_, 3.0, False); pane(x0 + .06, x1 - .06, 2.12, 2.50, 2, a_, 3.0, False); box((x1 - x0, T, CE - 2.50), ((x0 + x1) / 2, 3.0, (CE + 2.50) / 2), b, bev=0)
        put(k, r.o)
    for k, (x0, x1) in {'f_a': (-7.9, -6.5), 'f_b': (-3.9, -2.1), 'f_c': (.3, 1.7)}.items():
        with rec() as r: box((x1 - x0, T, CE - 2.36), ((x0 + x1) / 2, 3.0, (CE + 2.36) / 2), b, bev=0); [box((.07, .12, 2.36), (x, 3.0, 1.18), a_, bev=.006) for x in (x0 + .035, x1 - .035)]; box((x1 - x0, .12, .07), ((x0 + x1) / 2, 3.0, 2.33), a_, bev=.006)
        put(k, r.o)
    for x in (-10, -4, -2, 4): put('f_a' if x < -9 else 'f_b' if x < -3 else 'f_c' if x < 0 else 'f_d', [box((.34, .30, CE), (x + (.09 if x == -10 else -.09 if x == 4 else 0), 2.95, CE / 2), b, bev=.01), box((.40, .36, .22), (x + (.09 if x == -10 else -.09 if x == 4 else 0), 2.95, .11), c, bev=.012)])
    # 바닥
    fl = lambda x0, x1, y0, y1, m: box((x1 - x0, y1 - y0, .03), ((x0 + x1) / 2, (y0 + y1) / 2, .0), m, bev=0)
    fl(-10, -4, 2.9, 6, M('fb', sq_, '#b8a888', '#a4926e', .30, '#6a5c48', .35, 1)); fl(-2, 4, 2.9, 6, M('fm', concrete, '#a09a8c', '#7c7568', 3, .8)); fl(-4, -2, 2.9, 6, tz()); fl(-10, 4, 6, 7.6, tz()); fl(-10, -4.4, 7.6, 10, M('fp', wood, '#b98c58', '#8c6034', 'x', .4, .6)); fl(-2.2, 4, 7.6, 10, M('fs', sq_, '#8fa3a8', '#7d9196', .45, '#5a686c', .4, 3)); fl(-4.4, -2.2, 7.6, 10, M('fc', concrete, '#958f82', '#6f6a5e', 5, 1.2))
    box((14.0, 1.2, .16), (-3, 2.4, .06), c, bev=.02); [box((.03, 1.21, .004), (-10 + i * 1.75, 2.4, .141), M('dk', plastic, '#38352f', .5, 3, .5), bev=0) for i in range(1, 8)]
    # 천장이랑 형광등
    ce = M('cei', sq_, '#e6e2d4', '#dedacb', .60, '#a8a294', .8, 4); q = [obj('ce', [(-10, 3, CE), (-10, 10, CE), (4, 10, CE), (4, 3, CE)], [(0, 1, 2, 3)], ce, False)]; g = M('gw', glow, '#f4f8fd')
    for x, y, a in LAMPS:
        with rec() as r: box((1.26, .24, .05), (0, 0, 0), wh(), bev=.008); [cyl(.016, 1.18, (0, s * .06, -.042), g, (0, pi / 2, 0)) for s in (-1, 1)]
        move(r.o, (x, y, CE - .03), (0, 0, a)); q += r.o
    q += [pipe([(-9.9, 7.4, 2.54), (3.9, 7.4, 2.54)], .03, M('pvc', metal, '#a8aaa2', .3, .5, 2), 12), pipe([(-9.9, 7.28, 2.58), (3.9, 7.28, 2.58)], .018, M('gsp', metal, '#d8a42e', .5, .45, 6), 10), pipe([(-7.6, 4.2, 2.3), (-7.6, 4.2, CE)], .012, st()), cyl(.07, .08, (-7.6, 4.2, 2.3), wh())]; q += [box((.62, .10, .012), (0, 0, 0), wh(), bev=.003) for _ in ()]
    with rec() as r: [move([box((.58, .10, .010), (.36, 0, 0), M('fan', wood, '#8a6a44', '#5a3e26', 'x', .4, .3), bev=.003)], (-7.6, 4.2, 2.29), (.08, 0, i * TAU / 3 + .4)) for i in range(3)]
    put('c_eil', q + r.o)
LAMPS = [(-8.6, 4.5, 0), (-5.6, 4.5, 0), (-.6, 4.5, 0), (2.4, 4.5, 0), (-8, 6.8, 0), (-4.6, 6.8, 0), (-1.2, 6.8, 0), (2.2, 6.8, 0), (-3, 4.4, pi / 2), (-7.6, 8.8, 0), (.2, 8.8, 0), (2.6, 8.8, 0), (-3.3, 8.8, pi / 2)]


def saP():
    """벽에 붙은 것. 어느 벽인지는 줄 이름이랑 자리로 찾음"""
    SG_ = segs()
    def on(nm, t, face, z, f, up=.012):
        """nm 줄에서 t 자리, face 쪽 면. f는 (0,0,0)에 앞이 -y로 만드는 것"""
        ax, at = LINES[nm][:2]; k = next((n for n, l, a, b in SG_ if l == nm and a - .1 <= t <= b + .1), None); assert k, (nm, t)
        with rec() as r: f()
        o = OFF[face]; d = T / 2 + up; loc = (t, at + o[1] * d, z) if ax == 'x' else (at + o[0] * d, t, z); move(r.o, loc, (0, 0, A_[face])); put('p' + k[1:], r.o)
    def pap(k, w=.30, h=.39): return lambda: E(k, w, h, (0, 0, 0), (0, R.uniform(-.03, .03), 0), .004)
    def pg(k, w=.42, h=.42): return lambda: PG(k, w, h, (0, 0, 0), (0, R.uniform(-.03, .03), 0))
    wd = M('swd', wood, '#a87a4c', '#7a5230', 'x', .5, .5); rd = P_('fer', '#c0201a', .3, .5)
    # 분식집
    on('x6a', -7.2, 's', 2.12, lambda: E('menu', 2.3, .62, (0, 0, 0), (0, .004, 0), 0, 16)); on('zw', 4.0, 'e', 1.65, pap('p0', .46, .60)); on('zw', 4.75, 'e', 1.7, pap('p1')); on('zi4', 5.0, 'w', 1.55, pap('p2')); on('zi4', 4.3, 'w', 1.7, lambda: E('tile', .34, .34, (0, 0, 0))); on('zi4', 3.6, 'w', 1.75, pap('p7')); on('x6a', -9.05, 's', 1.75, lambda: cyl(.15, .035, (0, 0, 0), M('clk', plastic, '#e8e4d8', .3), (pi / 2, 0, 0)))
    def tv():
        box((.50, .42, .42), (0, -.26, 0), P_('tvk', '#2a2a2e', .35), bev=.03, seg=3); box((.38, .01, .29), (-.03, -.475, .02), dg(), bev=0); [box((.04, .44, .03), (s * .18, -.22, -.24), st(), bev=.004) for s in (-1, 1)]
    on('zw', 3.55, 'e', 2.18, tv)
    # 복도
    for t, f, k in ((-9.6, 's', 'p5'), (-6.8, 's', 'p6'), (.4, 's', 'p3'), (1.75, 's', 'p6')): on('x76', t, f, 1.52, pap(k))
    on('x76', -5.2, 's', 1.62, pg(12, .5, .5)); on('x76', -4.62, 's', 1.62, pg(14, .4, .4)); on('x76', -7.55, 's', 2.40, lambda: (box((1.06, .06, .34), (0, -.03, 0), al(), bev=.006), E('pia', 1.0, .30, (0, -.064, 0)))); on('x76', 1.0, 's', 2.40, lambda: (box((1.40, .06, .34), (0, -.03, 0), al(), bev=.006), E('sok', 1.32, .30, (0, -.064, 0)))); on('x76', -2.25, 's', 1.62, lambda: E('stair', .62, .33, (0, 0, 0)))
    def board():
        box((1.5, .035, .92), (0, 0, 0), wd, bev=.006); box((1.40, .01, .82), (0, -.018, 0), M('blt', canvas, '#3a7a58', '#3a7a58', 2, 0, 1, 1), bev=0)
        for i, k in enumerate(('p3', 'p4', 'p5', 'p8')): E(k, .22, .286, (-.50 + i * .33, -.026, R.uniform(-.08, .08)), (0, R.uniform(-.05, .05), 0), .004)
    on('x6a', -8.2, 'n', 1.45, board); on('x6b', 1.0, 'n', 1.45, board); on('x6a', -6.6, 'n', 1.5, pg(12, .4, .4)); on('x6b', -.6, 'n', 1.55, pap('p7')); on('zi4', 4.4, 'e', 1.55, pap('p5')); on('zi2', 4.0, 'w', 1.6, pg(14, .46, .46)); on('zi2', 5.0, 'w', 1.6, lambda: E('stair', .74, .39, (0, 0, 0)))
    def hyd(): box((.62, .20, .86), (0, -.10, 0), P_('hyd', '#b8221c', .35, .5), bev=.012); box((.52, .012, .60), (0, -.206, -.06), P_('hyd2', '#d8d4c8', .4), bev=.004); txt('소화전', .13, (0, -.215, .33), P_('wtl', '#f2f0ea', .4, .2)); cyl(.045, .03, (.18, -.215, -.02), P_('hyd', '#b8221c', .35, .5), (pi / 2, 0, 0))
    on('x6a', -9.45, 'n', .95, hyd); on('x76', -.1, 's', .30, lambda: (cyl(.075, .40, (0, -.10, 0), rd, n=20), cyl(.03, .08, (0, -.10, .24), P_('slk', '#26262a', .4)), tube([(0, -.10, .26), (.09, -.12, .22), (.10, -.12, .02)], .012, P_('slk', '#26262a', .4), 8, 3)))
    def mail(): [box((.24, .10, .14), (-.52 + i * .26, -.05, -j * .17), P_('mbx', '#8a9aa4', .4), bev=.006) for i in range(5) for j in range(2)]
    on('zi4', 5.35, 'e', 1.35, lambda: move((lambda r: r)([box((.24, .10, .14), (-.13 + i * .26, -.05, -j * .17), P_('mbx', '#8a9aa4', .4), bev=.006) for i in range(2) for j in range(4)])))
    # 피아노 학원
    on('zw', 8.7, 'e', 1.70, pap('p4', .34, .44)); on('x76', -6.6, 'n', 1.65, lambda: E('kb', 1.2, .41, (0, 0, 0))); on('x10', -8.4, 's', 1.6, pg(12, .5, .5)); on('zp', 8.05, 'w', 1.7, pap('p4')); on('x10', -5.2, 's', 1.7, lambda: E('tile', .34, .34, (0, 0, 0)))
    # 속셈 학원
    def bb(): box((2.56, .04, 1.02), (0, -.02, 0), wd, bev=.006); E('bb', 2.44, .91, (0, -.044, 0)); box((2.5, .09, .03), (0, -.06, -.52), wd, bev=.005); [cyl(.006, .06, (-.6 + i * .09, -.085, -.495), P_('ck%d' % i, ('#f2f0e8', '#f0c04a', '#e87a90')[i % 3], .9), (0, pi / 2, .2)) for i in range(5)]; box((.14, .06, .05), (.7, -.085, -.48), P_('ers', '#4a5a86', .8), bev=.01)
    on('x10', .75, 's', 1.42, bb); on('x76', .3, 'n', 1.65, lambda: E('gu', .95, .65, (0, 0, 0))); on('x76', 1.4, 'n', 1.65, pap('p3')); on('zq', 8.6, 'e', 1.6, pap('p3', .34, .44)); on('x10', 2.9, 's', 1.6, lambda: E('tile', .34, .34, (0, 0, 0))); on('zq', 9.4, 'e', 1.85, lambda: cyl(.15, .035, (0, 0, 0), M('clk', plastic, '#e8e4d8', .3), (pi / 2, 0, 0)))
    # 뒤로 나가는 데. 닫힌 쇠문이랑 안내
    def sd(): box((.90, .05, 2.02), (0, -.015, 0), P_('sdr', '#6f8a86', .4, .8), bev=.008); box((.98, .03, 2.08), (0, 0, .02), al(), bev=.006); cyl(.03, .06, (.36, -.06, -.02), st(), (pi / 2, 0, 0)); E('p6', .24, .31, (0, -.045, .35))
    on('zp', 8.8, 'e', 1.02, sd); on('zq', 8.7, 'w', 1.5, pap('p5')); on('zp', 9.65, 'e', 1.55, lambda: E('stair', .40, .21, (0, 0, 0)))
    # 바깥벽
    on('x10', -9.2, 'n', 1.5, pap('p8', .5, .65)); on('x10', -1.2, 'n', 1.6, pap('p8', .5, .65)); on('ze', 4.0, 'e', 1.65, pg(12, .5, .5)); on('ze', 5.4, 'e', 1.6, pg(0, .4, .52)); on('ze', 3.55, 'e', 1.5, pg(2, .4, .52)); on('zw', 4.2, 'w', 1.6, pap('p9', .6, .78)); on('zw', 8.6, 'w', 1.6, pg(8, .4, .52)); on('zw', 9.05, 'w', 1.58, pg(4, .4, .52))
    # 문방구: 뒷벽 선반, 동쪽 선반, 서쪽은 걸어 놓은 것
    wz = M('swz', wood, '#a87a4c', '#7a5230', 'z', .5, .5)
    def shelf(w, d, rows, seed):
        def f():
            for i, z in enumerate(rows): box((w, d, .022), (0, -d / 2, z), wd, bev=.003); mun.goods(0, -d + .02, z + .012, w - .05, 0, seed * 10 + i, .25)
            [box((.025, d, rows[-1] + .30), (s * w / 2, -d / 2, (rows[-1] + .30) / 2), wz, bev=.003) for s in (-1, 1)]
        return f
    on('x6b', 1.05, 's', 0, shelf(2.5, .27, (.08, .46, .84, 1.20, 1.56, 1.92), 3), 0); on('ze', 4.15, 'w', 0, shelf(2.0, .27, (.08, .46, .84, 1.20, 1.56, 1.92), 5), 0)
    def peg(w, z0, n, k0):
        def f():
            box((w, .012, 1.5), (0, 0, z0), M('peg', plastic, '#d8cba8', .6, 3, .5), bev=0)
            for i in range(n):
                for j in range(5): x = (i + .5) / n * w - w / 2; mun.pack(x + R.uniform(-.01, .01), -.03 - .02 * (i % 2), z0 + .72 - j * .29, k0 + i * 3 + j, 0, 1.15, i + j)
        return f
    on('zi2', 4.5, 'e', 1.35, peg(2.5, 0, 14, 1), .008); on('x6b', -.85, 's', 1.35, peg(1.1, 0, 6, 5), .008)
    # 앞 유리에 붙은 것
    def fr_(k, x, z, f, y=2.952):
        with rec() as r: f()
        move(r.o, (x, y, z)); put('p_' + k, r.o)
    N_ = lambda k, w=.36, h=.50: (lambda: card(w, h, (0, 0, 0), M('notes', label, 'notes.png', .5, aged=.3), (0, R.uniform(-.03, .03), 0), (k % 4 / 4, 1 - (k // 4 + 1) / 2, (k % 4 + 1) / 4, 1 - k // 4 / 2), curl=.005, seed=k))
    for k, x, z in ((3, -1.6, 1.42), (1, -1.15, 1.45), (0, -.62, 1.40), (4, -.1, 1.46), (7, -1.6, .86), (6, -.62, .84)): fr_('f_c', x, z, N_(k))
    for k, x, z in ((2, 2.1, 1.44), (5, 2.55, 1.42), (6, 3.1, 1.46), (1, 3.55, 1.40)): fr_('f_d', x, z, N_(k))
    fr_('f_a', -9.45, 1.42, pg(10, .56, .56)); wt_ = P_('wtl', '#f2f0ea', .4, .2); [fr_('f_a', -9.45 + i * 1.0, 2.30, lambda s=s: txt(s, .24, (0, 0, 0), wt_)) for i, s in enumerate(('떡볶이', '순대'))]; [fr_('f_b', -5.85 + i * 1.1, 2.30, lambda s=s: txt(s, .24, (0, 0, 0), wt_)) for i, s in enumerate(('튀김', '쫄면'))]; fr_('f_b', -4.8, 1.5, pap('p0', .4, .52)); [fr_('f_c', -1.45 + i * 1.1, 2.30, lambda s=s: txt(s, .24, (0, 0, 0), wt_)) for i, s in enumerate(('완구', '팬시'))]; [fr_('f_d', 2.3 + i * 1.1, 2.30, lambda s=s: txt(s, .24, (0, 0, 0), wt_)) for i, s in enumerate(('복사', '코팅'))]


# ── 이층 삼층 ──
B0, B1, F0, F1, ZT_ = -10.08, 4.08, 2.92, 10.08, 8.7
def saB():
    b, c = bw(), con(); cx, cy = (B0 + B1) / 2, (F0 + F1) / 2; W_, D_ = B1 - B0, F1 - F0
    f = box((W_, D_, ZT_ - CE), (cx, cy, (ZT_ + CE) / 2), b, bev=0); bm = bmesh.new(); bm.from_mesh(f.data); bmesh.ops.delete(bm, geom=[q for q in bm.faces if q.normal.z < -.9], context='FACES'); bm.to_mesh(f.data); bm.free()
    for z in (2.80, 5.55, 8.52): box((W_ + .10, D_ + .10, .14), (cx, cy, z), c, bev=.012)
    for y in (F0, F1): box((W_ + .1, .20, .56), (cx, y, ZT_ + .28), b, bev=.01); box((W_ + .22, .32, .08), (cx, y, ZT_ + .60), c, bev=.015)
    for x in (B0, B1): box((.20, D_, .56), (x, cy, ZT_ + .28), b, bev=.01); box((.32, D_, .08), (x, cy, ZT_ + .60), c, bev=.015)
    def side(face, us, z, w, h, **k):
        o = {'s': (0, F0), 'n': (0, F1), 'w': (B0, 0), 'e': (B1, 0)}[face]
        for i, u in enumerate(us):
            with rec() as r: dwin(0, z, w, h, k.get('gate', False) and i % 2 == 0, 0, al(), 3 if w > 1.8 else 2, wh() if face != 's' and (i + int(z)) % 4 == 1 else None)
            move(r.o, (u, o[1], 0) if face in 'sn' else (o[0], u, 0), (0, 0, A_[face]))
    front = (-8.9, -6.55, -4.2, -1.85, .5, 2.75)
    for z in (4.72, 7.22): side('s', front, z, 1.95, 1.30); side('n', (-8.6, -6.2, -3.6, -1.0, 1.4, 3.0), z, 1.25, 1.1, gate=z < 5); side('w', (4.5, 8.4), z, 1.5, 1.15); side('e', (4.4, 6.6, 8.7), z, 1.4, 1.15)
    rd, wt_, yl, bl = P_('rdl', '#d0241c', .4, .2), P_('wtl', '#f2f0ea', .4, .2), P_('yll', '#f0c22a', .4, .2), P_('skf', '#2a86d8', .35, .2)
    for x, s, z, m in ((-8.9, '컴퓨터', 4.72, wt_), (-6.55, '타자', 4.72, yl), (-4.2, '영어', 4.72, wt_), (-1.85, '회화', 4.72, wt_), (.5, '미술', 4.72, yl), (2.75, '그림', 4.72, wt_), (-8.9, '태권', 7.22, wt_), (-6.55, '도장', 7.22, wt_), (-4.2, '호신', 7.22, wt_), (-1.85, '바둑', 7.22, wt_), (.5, '교실', 7.22, wt_)): txt(s, .58 if len(s) < 3 else .46, (x, F0 - .092, z), m)
    # 뒤쪽이랑 옆: 실외기, 가스관, 물받이, 환풍 덕트, 빨래
    gv, gy = M('pvc', metal, '#a8aaa2', .3, .5, 2), M('gsp', metal, '#d8a42e', .5, .45, 6)
    def acs(us, z, face):
        for u in us:
            with rec() as r: danji.ac(0, z)
            o = {'n': (u, F1), 'e': (B1, u), 'w': (B0, u), 's': (u, F0)}[face]; move(r.o, (o[0], o[1], 0), (0, 0, A_[face]))
    acs((-7.4, -2.3, 2.2), 3.55, 'n'); acs((-4.9, .2), 6.15, 'n'); acs((5.5,), 3.7, 'e'); acs((6.4,), 3.7, 'w'); acs((6.4,), 6.2, 'w')
    for x in (-9.7, 3.7): pipe([(x, F1 + .07, 2.7), (x, F1 + .07, 8.9)], .05, gv, 12); pipe([(x, F0 - .07, 2.9), (x, F0 - .07, 8.9)], .045, gv, 12)
    pipe([(-9.9, F1 + .05, 3.05), (3.2, F1 + .05, 3.05)], .022, gy); [pipe([(x, F1 + .05, 3.05), (x, F1 + .05, 6.4)], .018, gy) for x in (-7.3, -2.4, 2.1)]
    du = M('duc', metal, '#b4b8ba', .3, .32, 4, .5, .4); pipe([(B0 - .16, 5.2, 2.72), (B0 - .16, 5.2, 8.6), (B0 + .1, 5.2, 9.2)], .14, du, 18); [cyl(.15, .03, (B0 - .16, 5.2, z), du, n=20) for z in (3.4, 4.6, 5.8, 7.0, 8.2)]
    # 옥상: 물탱크, 계단 머리, 안테나, 난간
    box((2.6, 2.4, 2.2), (-2.6, 7.6, ZT_ + 1.1), b, bev=.01); box((2.9, 2.7, .14), (-2.6, 7.6, ZT_ + 2.26), c, bev=.02); ye = P_('btk2', '#e0b024', .35, .5)
    for x in (-7.4, -5.6): lathe([(0, 0), (.72, 0), (.78, .1), (.78, 1.3), (.70, 1.5), (.25, 1.62), (.25, 1.72), (0, 1.72)], (x, 7.6, ZT_ + .5), ye, 36); [box((.14, 1.5, .5), (x + s * .5, 7.6, ZT_ + .25), c, bev=.01) for s in (-1, 1)]
    for x in (-9, 1.8): pipe([(x, 6, ZT_), (x, 6, ZT_ + 2.6)], .02, st()); [pipe([(x - .4 + i * .05, 5.5 + i * .2, ZT_ + 2.4), (x + .4 - i * .05, 5.5 + i * .2, ZT_ + 2.4)], .008, st(), 5) for i in range(6)]; pipe([(x, 5.45, ZT_ + 2.4), (x, 6.55, ZT_ + 2.4)], .010, st(), 6)
    for i in range(7): x = -9.4 + i * 2.2; pipe([(x, F0, ZT_ + .6), (x, F0, ZT_ + 1.15)], .018, st())
    pipe([(-9.4, F0, ZT_ + 1.15), (3.8, F0, ZT_ + 1.15)], .018, st()); pipe([(-9.4, F0, ZT_ + .88), (3.8, F0, ZT_ + .88)], .012, st())


def saS():
    fr_ = M('sfr', metal, '#c6c8c4', .15, .4, 3, .4, .4); lp = P_('slk', '#26262a', .4)
    def pl(k, x, z, w, h, face='s', at=F0, d=.16): 
        with rec() as r: box((w + .06, d, h + .06), (0, -d / 2 - .02, 0), fr_, bev=.012); E(k, w, h, (0, -d - .024, 0), nu=20)
        move(r.o, (x, at, z) if face in 'sn' else (at, x, z), (0, 0, A_[face]))
    pl('bun', -7.03, 3.36, 5.55, .95); pl('mun', 1.03, 3.36, 5.55, .95); pl('name', -3.0, 3.18, 2.2, .55)
    pl('com', -7.75, 6.02, 4.25, .82); pl('eng', -3.62, 6.02, 3.3, .82); pl('art', .02, 6.02, 3.3, .82); pl('tkd', -7.75, 8.42, 4.25, .86, d=.2); pl('bad', -3.62, 8.42, 3.3, .82); pl('sok', 1.4, 8.42, 4.4, .86, d=.2)
    [pipe([(x + e, F0 - .16, z), (x + e, F0 - .62, z + .24), (x + e, F0 - .66, z + .18)], .012, st(), 8) and cyl(.05, .09, (x + e, F0 - .67, z + .14), lp, r2=.03, n=14) for x, z in ((-7.03, 3.84), (1.03, 3.84)) for e in (-1.8, 0, 1.8)]      # 간판 비추는 갓등
    # 옆으로 내민 세로 간판
    for k, x, z in (('v1', -9.98, 7.0), ('v3', -9.98, 4.75), ('v0', 3.98, 4.75), ('v4', 3.98, 7.0), ('v2', -1.95 + 5.0 * 0 + 0, 4.55)):
        if k == 'v2': continue
        with rec() as r: box((.46, .14, 1.86), (0, 0, 0), fr_, bev=.01); [E(k, .42, 1.80, (0, s * -.074, 0), (0, 0, 0 if s > 0 else pi)) for s in (-1, 1)]
        move(r.o, (x, F0 - .42, z), (0, 0, pi / 2)); [box((.03, .22, .03), (x, F0 - .10, z + s * .6), st(), bev=.004) for s in (-1, 1)]
    # 동쪽 벽 현수막, 뒷문 위 작은 간판
    with rec() as r: sheet(lambda u, v: Vector(((u - .5) * 6.0, -.05 - .03 * math.sin(u * 9) * v, (v - .5) * .72 - .05 * math.sin(u * pi) * v)), 60, 6, M('bnn', plastic, '#f4f2ea', .7, 3, .5), .004); E('ban', 5.9, .66, (0, -.10, -.02), nu=30)
    move(r.o, (B1, 6.6, 3.32), (0, 0, pi / 2)); pl('sok', .9, 2.88, 2.2, .46, 'n', F1, .10); pl('pia', -8.2, 2.88, 1.6, .46, 'n', F1, .10); pl('pia', 4.6, 3.3, 2.4, .70, 'w', B0, .14)


def saW():
    for k, x0, x1, c1, c2, n, d, zt, zb, y in (('a_bun', -9.75, -4.15, '#cf3a2c', '#f0e8d6', 20, 1.15, 2.72, 2.34, 2.92), ('a_mun', -1.85, 3.85, '#2a8a56', '#efece0', 22, 1.15, 2.72, 2.34, 2.92)):
        with rec() as r: awn(x0, x1, c1, c2, n, d, zt, zb, k)
        move(r.o, (0, y, 0)); put(k, r.o)
    with rec() as r: awn(-2.6, 2.6, '#2a4aa0', '#efece0', 18, 1.0, 2.62, 2.32, 'a_vid')
    move(r.o, (-11.25, -5.32, 0), (0, 0, pi)); put('a_vid', r.o)


# ── 가게 안 ──
def stool(x, y, c='#c8342a', h=.42):
    m = P_('stl' + c[1:4], c, .4, .5); return [lathe([(0, h - .02), (.15, h - .02), (.165, h), (.15, h + .035), (0, h + .04)], (x, y, 0), m, 24)] + [pipe([(x + math.cos(a) * .10, y + math.sin(a) * .10, h - .01), (x + math.cos(a) * .15, y + math.sin(a) * .15, .02)], .010, sh(), 8) for a in (.8, 2.36, 3.93, 5.5)]
def table(x, y, w, d, h=.72):
    q = [box((w, d, .03), (x, y, h - .015), P_('tbt', '#d8d2bc', .25, .4), bev=.01), box((w * .94, d * .94, .004), (x, y, h + .001), M('vny', canvas, '#5a9a6a', '#dfe6cf', 14, 0, 1, 1), bev=0)]; q += [box((.035, .035, h - .03), (x + s * (w / 2 - .06), y + t * (d / 2 - .06), (h - .03) / 2), sh(), bev=.004) for s in (-1, 1) for t in (-1, 1)]
    q += [cyl(.035, .11, (x - .08, y + .02, h + .055), P_('spn', '#d8d4c4', .3), n=18), *[pipe([(x - .08 + e * .012, y + .02, h + .06), (x - .08 + e * .03, y + .02 + .01 * e, h + .22)], .003, sh(), 5) for e in (-1, 0, 1)], box((.10, .14, .07), (x + .10, y, h + .036), P_('nap', '#c8463a', .4), bev=.008), box((.09, .12, .012), (x + .10, y, h + .075), P_('npk', '#f4f2ea', .8), bev=.003), cyl(.028, .10, (x + .02, y - .08, h + .05), P_('swg', '#b8301e', .25), n=14)]
    return q
def kitchen(cx, cy, k=1.0):
    """떡볶이 판, 어묵 통, 떡꼬치가 놓인 스테인리스 작업대. sang.py 것에서 그 부분만"""
    with rec() as q: sang.sgP()
    o = []
    for x in q.o:
        c = sum((x.matrix_world @ Vector(b) for b in x.bound_box), Vector()) / 8
        if -7.62 < c.x < -5.50 and -1.36 < c.y < -.56: o.append(x)
        else: bpy.data.objects.remove(x)
    move(o, (6.55, .94, 0)); move(o, (cx, cy, 0), (0, 0, 0), k); return o
def piano(x, y, a, w=1.36, c='#3a2418'):
    """업라이트. 건반 쪽이 -y"""
    m = M('pn' + c[1:4], shinyp, c, .14, .3); iv, bk = P_('ivo', '#ece6d4', .25, .2), P_('ebn', '#17151a', .25, .2); br_ = M('brs', metal, '#b8944a', .1, .3, 2, .1, .2)
    with rec() as r:
        box((w, .30, 1.14), (0, .14, .57), m, bev=.012); box((w + .04, .34, .03), (0, .13, 1.15), m, bev=.008); box((w, .30, .10), (0, -.14, .60), m, bev=.01); [box((.06, .30, .74), (s * (w / 2 - .03), -.14, .37), m, bev=.012) for s in (-1, 1)]; box((w - .14, .02, .34), (0, -.022, .92), m, (.14, 0, 0), bev=.006); box((w - .10, .06, .025), (0, -.05, .745), m, bev=.005)
        n = 36; k = (w - .16) / n; [box((k - .0015, .145, .02), (-w / 2 + .08 + (i + .5) * k, -.205, .662), iv, bev=.002) for i in range(n)]; [box((k * .55, .09, .018), (-w / 2 + .08 + (i + 1) * k, -.172, .680), bk, bev=.003) for i in range(n - 1) if i % 7 not in (2, 6)]
        [box((.03, .10, .012), (e * .08, -.05, .06), br_, bev=.004) for e in (-1, 0, 1)]; box((.30, .008, .22), (.02, -.055, .93), P_('npk', '#f4f2ea', .8), (.14, 0, 0), bev=.002); box((.30, .010, .22), (-.29, -.056, .93), P_('bok', '#c86a3a', .6), (.14, 0, 0), bev=.002)
        box((.10, .10, .17), (w / 2 - .16, .14, 1.25), M('met', wood, '#8a4a24', '#5a2a14', 'z', .3, .2), bev=.01, taper=.5)
        lathe([(0, .44), (.16, .44), (.17, .47), (.15, .51), (0, .52)], (0, -.52, 0), P_('pst', '#26201e', .4, .3), 28); pipe([(0, -.52, .02), (0, -.52, .46)], .025, br_); [pipe([(0, -.52, .12), (math.cos(t) * .18, -.52 + math.sin(t) * .18, .02)], .014, br_, 8) for t in (0, 2.1, 4.2)]
    return move(r.o, (x, y, 0), (0, 0, a))
def rackS(x, y, n, seed):
    """문방구 가운데 진열대. 양쪽으로 층층이"""
    wd = P_('rkw', '#d9d4c4', .5, .5)
    with rec() as r:
        box((.03, 1.5, 1.5), (0, 0, .75), wd, bev=.003)
        for s in (-1, 1):
            for i, z in enumerate((.08, .42, .76, 1.10)):
                d = .21; box((d, 1.5, .02), (s * (.015 + d / 2), 0, z), wd, bev=.003); q = R
                with rec() as t: mun.goods(0, -.10, .012, 1.44, 0, seed * 10 + i + (4 if s > 0 else 0), .26)
                move(t.o, (s * (.13), 0, z), (0, 0, s * pi / 2))
        for i in range(6): mun.pack(0, 0, 1.62 - 0, i + seed, pi / 2, 0.01, i)
    return move(r.o, (x, y, 0))
def saI():
    put('i_t0', table(-8.7, 4.6, .7, 1.2) + stool(-9.35, 4.35) + stool(-9.35, 4.95, '#2a6ac8') + stool(-8.08, 4.3) + stool(-8.08, 4.9)); put('i_t1', table(-5.6, 4.1, 1.2, .7) + stool(-5.9, 3.52) + stool(-5.3, 3.52, '#2a6ac8') + stool(-5.9, 4.68, '#2a6ac8') + stool(-5.25, 4.68))
    put('i_kit', kitchen(-7.4, 5.60, .94))
    with rec() as r:      # 음료 냉장고
        box((.60, .05, 1.80), (0, .27, .9), wh(), bev=.01); [box((.05, .58, 1.80), (s * .28, 0, .9), wh(), bev=.01) for s in (-1, 1)]; box((.60, .58, .26), (0, 0, .13), wh(), bev=.02); box((.60, .60, .24), (0, 0, 1.68), P_('rfh', '#1a5ad0', .3), bev=.02); txt('시원한 음료', .085, (0, -.305, 1.68), P_('wtl', '#f2f0ea', .4, .2)); box((.50, .02, 1.30), (0, .22, .9), M('gw', glow, '#f4f8fd'), bev=0)
        for i in range(4): z = .28 + i * .33; box((.50, .46, .012), (0, 0, z), al(), bev=0); [cyl(.030, .125 if i % 2 else .20, (-.20 + j * .08, -.15, z + (.07 if i % 2 else .107)), P_('cn%d' % ((i * 3 + j // 2) % 6), ('#d8281e', '#1a7a3a', '#e8b01a', '#2a5ad0', '#e86a1a', '#e8e4da')[(i * 3 + j // 2) % 6], .25), r2=.030 if i % 2 else .018, n=14, bev=.004) for j in range(6)]
    put('i_ref', move(r.o, (-9.58, 5.58, 0)))
    put('i_s0', rackS(-.6, 4.6, 0, 2)); put('i_s1', rackS(2.4, 4.3, 0, 7))
    put('i_p0', piano(-4.86, 9.0, pi / 2 + pi, 1.30, '#3a2418')); put('i_p1', piano(-9.46, 9.42, pi / 2, 1.0, '#17151a'))
    pw = M('ptw', wood, '#b9905c', '#8c6238', 'z', .45, .4); put('i_pt', [box((.06, 1.7, 1.6), (-7.6, 9.0, .80), pw, bev=.004), box((.10, 1.74, .05), (-7.6, 9.0, 1.61), M('swd', wood, '#a87a4c', '#7a5230', 'x', .5, .5), bev=.005), *[box((.10, .06, 1.6), (-7.6, 9.0 + s * .84, .80), pw, bev=.005) for s in (-1, 1)], E('p4', .30, .39, (-7.632, 8.7, 1.1), (0, 0, -pi / 2)), E('p4', .30, .39, (-7.568, 9.2, 1.1), (0, 0, pi / 2))])
    # 뒤로 나가는 데: 종이 상자, 걸레 통
    cb = {}
    def cbox(x, y, z, w, d, h, a, k): 
        m = M('cbx', concrete, '#c39a68', '#a27c4c', 4, .25)
        with rec() as r: box((w, d, h), (0, 0, h / 2), m, bev=.006); box((w + .002, .05, .002), (0, 0, h), P_('tap', '#b98a4a', .3, .1), bev=0); [E(k, w * .7, w * .45 if w * .45 < h else h * .8, (0, s * (d / 2 + .001) * -1, h * .5), (0, 0, 0 if s > 0 else pi)) for s in (-1, 1)]
        return move(r.o, (x, y, z), (0, 0, a))
    put('i_bx', cbox(-2.52, 8.2, 0, .46, .38, .34, .1, 'c0') + cbox(-2.52, 8.22, .34, .42, .34, .30, -.12, 'c1') + cbox(-2.50, 9.45, 0, .42, .34, .30, .2, 'c1') + [lathe([(0, .01), (.13, .01), (.165, .28), (.175, .29), (.155, .29), (.12, .03), (0, .03)], (-2.54, 8.75, 0), P_('bkt', '#c8342a', .4, .6), 28), pipe([(-2.55, 8.75, .1), (-2.30, 8.72, 1.3)], .014, M('mop', wood, '#c8a070', '#8a6a40', 'z', .4, .3))])
    # 신발장
    with rec() as r: box((.90, .28, .02), (0, 0, .01), pw, bev=.003); [box((.90, .28, .02), (0, 0, z), pw, bev=.003) for z in (.24, .47, .70)]; [box((.02, .28, .70), (x, 0, .35), pw, bev=.003) for x in (-.45, -.15, .15, .45)]; [ball((.045, .12, .04), (x + e * .055, 0, z + .05), P_('sho%d' % ((i + j) % 4), ('#e8e4da', '#2a3a6a', '#c8342a', '#2a2a2e')[(i + j) % 4], .7), sub=2) for i, x in enumerate((-.30, 0, .30)) for j, z in enumerate((.02, .25, .48)) for e in (-1, 1) if (i * 5 + j * 3) % 4]
    put('i_sh', move(r.o, (-6.9, 7.83, 0), (0, 0, pi)))


# ── 비디오 가게랑 세탁소 ──
VX0, VX1, VY0, VY1 = -14.08, -8.42, -10.68, -5.32
def saU():
    a_, c = al(), con(); vt = M('vtl', tiles, '#cfd6d4', '#8a928e', .20, .20, .5, 0); vi = M('vwl', clean, '#c8d2cc', .7, 3, .5); H = 2.62
    def two(n, ax, at, a, b, z0, z1, s):
        q = []
        for e, m in ((s, vt), (-s, vi)): cc = at + e * T / 4; q.append(box((b - a, T / 2, z1 - z0) if ax == 'x' else (T / 2, b - a, z1 - z0), ((a + b) / 2, cc, (z0 + z1) / 2) if ax == 'x' else (cc, (a + b) / 2, (z0 + z1) / 2), m, bev=0))
        put(n, q)
    # 북쪽이 앞. 문 -11.9~-10.5
    for n, x0, x1 in (('v_n0', -14, -11.9), ('v_n1', -10.5, -8.5)):
        two(n, 'x', -5.4, x0, x1, 0, .40, 1); two(n, 'x', -5.4, x0, x1, 2.40, H, 1)
        with rec() as r: pane(x0 + .05, x1 - .05, .43, 2.40, 2, a_, -5.4, False); [PG((i * 5 + j * 3 + (2 if x0 < -12 else 0)) % 9, .50, .64, (x0 + .38 + i * .60, -5.352 + (i + j) % 2 * .004, 1.92 - j * .72), (0, R.uniform(-.03, .03), pi)) for i in range(3) for j in range(2) if (i, j) != (1, 1)]
        put(n, r.o)
    two('v_n0', 'x', -5.4, -11.9, -10.5, 2.20, H, 1); put('v_n0', [box((.07, .10, 2.2), (-11.86, -5.4, 1.1), a_, bev=.006), box((.07, .10, 2.2), (-10.54, -5.4, 1.1), a_, bev=.006), box((1.4, .10, .07), (-11.2, -5.4, 2.17), a_, bev=.006)])
    two('v_s0', 'x', -10.6, -14, -13.25, 0, H, -1); two('v_s0', 'x', -10.6, -13.25, -11.95, 2.05, H, -1); two('v_s0', 'x', -10.6, -13.25, -11.95, 0, .38, -1); two('v_s1', 'x', -10.6, -11.95, -8.5, 0, H, -1); put('v_s0', [box((.06, .2, 1.65), (x, -10.6, 1.22), a_, bev=.006) for x in (-13.22, -11.98)] + [box((1.3, .2, .05), (-12.6, -10.6, z), a_, bev=.006) for z in (.40, 2.03)])
    two('v_w', 'y', -14, -10.6, -5.4, 0, H, -1); two('v_e0', 'y', -8.5, -10.6, -10.15, 0, H, 1); two('v_e0', 'y', -8.5, -10.15, -8.85, 2.14, H, 1); two('v_e1', 'y', -8.5, -8.85, -5.4, 0, H, 1); put('v_e0', [box((.2, .06, 2.14), (-8.5, y, 1.07), a_, bev=.006) for y in (-10.12, -8.88)] + [box((.2, 1.3, .06), (-8.5, -9.5, 2.11), a_, bev=.006)])
    cx, cy = (VX0 + VX1) / 2, (VY0 + VY1) / 2; box((VX1 - VX0 - .1, VY1 - VY0 - .1, .03), (cx, cy, 0), M('vfl', sq_, '#8f8a86', '#7c7876', .45, '#55524e', .35, 6), bev=0)
    with rec() as r:
        obj('ce', [(-14, -10.6, H - .02), (-14, -5.4, H - .02), (-8.5, -5.4, H - .02), (-8.5, -10.6, H - .02)], [(0, 1, 2, 3)], M('cei', sq_, '#e6e2d4', '#dedacb', .60, '#a8a294', .8, 4), False)
        for x, y in ((-12.6, -7.9), (-9.9, -7.9), (-12.6, -6.2), (-9.9, -9.7)): box((1.26, .24, .05), (x, y, H - .03), wh(), bev=.008); [cyl(.016, 1.18, (x, y + s * .06, H - .07), M('gw', glow, '#f4f8fd'), (0, pi / 2, 0)) for s in (-1, 1)]
        box((VX1 - VX0 + .2, VY1 - VY0 + .2, .20), (cx, cy, H + .10), c, bev=.02); box((VX1 - VX0, VY1 - VY0, .02), (cx, cy, H + .205), M('gwp', concrete, '#5a8a6c', '#456e56', 6, 1.3), bev=0)
        for y in (VY0, VY1): box((VX1 - VX0 + .1, .16, .40), (cx, y, H + .40), vt, bev=.01)
        for x in (VX0, VX1): box((.16, VY1 - VY0, .40), (x, cy, H + .40), vt, bev=.01)
        fr_ = M('sfr', metal, '#c6c8c4', .15, .4, 3, .4, .4); box((5.2, .2, 1.12), (cx, VY1 + .10, H + .75), fr_, bev=.012); box((2.6, .16, .56), (cx, VY0 - .06, H + .45), fr_, bev=.012)
        box((.16, 3.4, .72), (VX1 + .08, -7.6, H + .5), fr_, bev=.012); danji_ac = None; [pipe([(cx + s * 2.2, VY1, H + .3), (cx + s * 2.2, VY1 - .8, H + .2)], .02, st()) for s in (-1, 1)]
    put('r_vid', r.o)
    # 세탁소. 지붕이 옥상 마당
    X0, X1, Y0, Y1, Z = 7.2, 12.0, .5, 6.5, 2.1; pl_ = M('lpl', plaster, '#dcd6c2', '#6f94a8', .9, .5, 9, 5); gp = M('gwp', concrete, '#5a8a6c', '#456e56', 6, 1.3)
    with rec() as r:
        box((X1 - X0, .10, Z - .02), ((X0 + X1) / 2, Y1 - .05, (Z - .02) / 2), pl_, bev=0); [box((.10, Y1 - Y0, Z - .02), (x, (Y0 + Y1) / 2, (Z - .02) / 2), pl_, bev=0) for x in (X0 + .05, X1 - .05)]; box((2.35, .10, Z - .02), (X0 + 1.175, Y0 + .05, (Z - .02) / 2), pl_, bev=0)
        box((X1 - X0 + .12, Y1 - Y0 + .12, .12), ((X0 + X1) / 2, (Y0 + Y1) / 2, Z - .06), c, bev=.015); box((X1 - X0 - .22, Y1 - Y0 - .22, .012), ((X0 + X1) / 2, (Y0 + Y1) / 2, Z + .002), gp, bev=0)
        box((2.45, .10, .34), (X1 - 1.225, Y0 + .05, Z - .28), pl_, bev=0); box((2.45, .10, .30), (X1 - 1.225, Y0 + .05, .15), M('tib', tiles, '#9a5a44', '#8a7c6c', .20, .065, 4, .5), bev=0); pane(X1 - 2.40, X1 - 1.10, .32, 1.62, 1, a_, Y0 + .04, False); door(X1 - .60, .92, a_, 1.62, 0, False, Y0 + .04)
        box((2.4, .04, 1.7), (X1 - 1.25, Y0 + .75, .9), M('ldk', plastic, '#8c8878', .8, 3, .3), bev=0); box((2.4, .7, .03), (X1 - 1.25, Y0 + .40, .02), c, bev=0); pipe([(X1 - 2.4, Y0 + .42, 1.55), (X1 - .15, Y0 + .42, 1.55)], .012, st())
        for i in range(17):      # 비닐 씌운 옷
            x = X1 - 2.30 + i * .125; m = P_('clo%d' % (i % 6), ('#2a3a6a', '#d8d4c8', '#6a2a34', '#3a3a3e', '#a8b8c8', '#c8a878')[i % 6], .5, .3); h = .75 + (i * 7 % 5) * .06; sheet(lambda u, v, x=x, h=h: Vector((x + .02 * math.sin(v * 5 + x), Y0 + .42 + (u - .5) * (.30 + .10 * v) * min(1, v * 6 + .15), 1.50 - v * h)), 6, 8, m, .03)
        win_ = lambda x, y, a: move((lambda: [q for q in (lambda r: (r.__enter__(), dwin(0, 1.35, .9, .65, True, 0, a_, 2), r.__exit__())and r.o)(rec())])(), (x, y, 0), (0, 0, a))
        for x, y, f in ((X0, 1.4, 'w'), (X1, 2.2, 'e'), (X1, 4.8, 'e'), (8.6, Y1, 'n')):
            with rec() as t: dwin(0, 1.35, .9, .65, True, 0, a_, 2)
            move(t.o, (x, y, 0), (0, 0, A_[f]))
        with rec() as t: danji.ac(0, .55)
        move(t.o, (X1, 3.6, 0), (0, 0, pi / 2)); pipe([(X0 - .06, 6.2, .1), (X0 - .06, 6.2, 2.0)], .04, M('pvc', metal, '#a8aaa2', .3, .5, 2), 12)
        box((2.36, .10, .66), (10.85, Y0 - .06, 1.86), M('sfr', metal, '#c6c8c4', .15, .4, 3, .4, .4), bev=.01)
    put('l_body', r.o)
    for n, cx_, y0, d in (('l_st0', 8.7, -2.7, 1), ('l_st1', 10.7, 9.7, -1)):
        with rec() as r:
            k = 11
            for i in range(k): h = 2.1 * (i + 1) / k - .0; dd = 3.2 / k; box((1.5, 3.2 - i * dd, 2.1 / k + .002), (cx_, y0 + d * (3.2 + i * dd) / 2, 2.1 * (i + .5) / k), c, bev=.012); box((1.46, .035, .008), (cx_, y0 + d * (i * dd + .03), h + .002), M('nos', metal, '#8a8a80', .8, .5, 5, .2, .6), bev=.002)
        put(n, r.o)
def saV():
    """비디오 꽂이랑 간판"""
    P2 = {}
    def rk(n, *a, **k):
        with rec() as r: rack(*a, **k)
        put(n, r.o)
    rk('v_w', -13.82, -8.2, .06, 4.4, pi / 2, 0, 9); rk('v_e1', -8.68, -7.2, .06, 2.9, -pi / 2, 3, 9); rk('v_s1', -10.3, -10.42, .06, 3.1, pi, 5, 9)
    for n, y in (('i_r0', -7.2), ('i_r1', -8.9)): rk(n, -11.45, y - .10, .04, 3.0, 0, 2, 6, .17); rk(n, -11.45, y + .10, .04, 3.0, pi, 6, 6, .17); put(n, [box((3.04, .42, .02), (-11.45, y, 1.49), P_('rk', '#d8d2c0', .5, .4), bev=.004)] + [PG(k, .104, .186, (-12.6 + i * .34, y - .05, 1.60), (-.12, 0, 0)) for i, k in enumerate((0, 3, 5, 8, 1, 6, 2))])
    with rec() as r: E('vid', 5.1, 1.06, ((VX0 + VX1) / 2, VY1 + .206, 2.62 + .75), (0, 0, pi), nu=20); E('pro', 2.5, .50, ((VX0 + VX1) / 2, VY0 - .146, 3.07), nu=8); E('vid', 3.3, .66, (VX1 + .166, -7.6, 3.12), (0, 0, pi / 2), nu=12)
    put('r_vid', r.o)
    with rec() as r: E('wash', 2.30, .60, (10.85, .384, 1.86), nu=12)
    put('l_body', r.o); put('v_s1', [PG(9, .40, .50, (-11.62, -10.50, 1.6), (0, 0, pi))]); put('v_n0', [PG(9, .36, .42, (-12.15, -5.47, 1.0))])


# ── 마당, 골목, 옥상 ──
def bush(x0, x1, y0, y1, z, n=1.0, fl=None):
    lf = [M('h1', leaf, '#3a6629', '#6f9a3c'), M('h2', leaf, '#4c7a32', '#93b34c')]; dkl = M('hdk', plastic, '#1f3a18', .95, 2, .6); L = max(x1 - x0, y1 - y0); k = int(L / .42)
    for i in range(k):
        t = (i + .5) / k; p = Vector((x0 + (x1 - x0) * (t if x1 - x0 > y1 - y0 else .5), y0 + (y1 - y0) * (t if y1 - y0 >= x1 - x0 else .5), z + .13)); s = R.uniform(.22, .27); ball((s * .8, s * .8, s * .7), p, dkl, sub=3); leaves(int(420 * n), lambda: p + (lambda d: d.normalized() * s * R.uniform(.8, 1.1))(Vector((R.gauss(0, 1), R.gauss(0, 1), R.gauss(.2, .8)))), .024, .044, lf[i % 2]); fl and leaves(46, lambda: p + (lambda d: d.normalized() * s * 1.1)(Vector((R.gauss(0, 1), R.gauss(0, 1), abs(R.gauss(.4, .7))))), .022, .034, M('hf' + fl[1:3], plastic, fl, .8, 1, .1))
def saY():
    s = sh(); c = con(); bl = P_('slk', '#26262a', .4)
    # 포장마차. 주황 천막에 백열전구
    with rec() as r:
        kitchen(-6.4, -1.75, 1.0); w, d = 2.6, 1.3; X, Y = -6.4, -1.7; ca = M('ct1', canvas, '#e2622a', '#e2622a', 2, 0, 1, 1); [pipe([(X + a * w / 2, Y + b * d / 2, 0), (X + a * w / 2, Y + b * d / 2, 2.05)], .018, s) for a in (-1, 1) for b in (-1, 1)]
        sheet(lambda u, v: Vector((X + (u - .5) * (w + .5), Y + (v - .5) * (d + .9), 2.30 - .55 * abs(v - .5) ** 1.3 - .03 * math.sin(u * 5 * pi) ** 2 * abs(v - .5))), 40, 16, ca, .006); [sheet(lambda u, v, b=b: Vector((X + (u - .5) * (w + .5), Y + b * (d + .9) / 2 + .02 * math.sin(u * 30) * v, 2.076 - v * .20 - .02 * abs(math.sin(u * 14 * pi)))), 60, 4, ca, .005) for b in (-1, 1)]
        E('cart', 2.6, .30, (X, Y - (d + .9) / 2 - .035, 1.98), nu=14); sheet(lambda u, v: Vector((X + (u - .5) * w, Y + d / 2 + .03 + .02 * math.sin(u * 25), 1.95 - v * 1.75)), 40, 8, M('ct2', canvas, '#3a6ab8', '#3a6ab8', 2, 0, 1, 1), .006); [(pipe([(X + i * .8, Y - .1, 2.18), (X + i * .8, Y - .1, 1.86)], .005, bl, 5), ball((.035, .035, .045), (X + i * .8, Y - .1, 1.82), M('gwb', glow, '#ffe6b0'), sub=2)) for i in (-1, 0, 1)]
        box((.36, .30, .24), (X + 1.05, Y + .05, .95), P_('bx1', '#d8d4c4', .5, .5), bev=.01); [cyl(.045, .20, (X + 1.0 + i * .10, Y - .30, .96), P_('cpp', '#e8e4d8', .6), r2=.05, n=16) for i in range(2)]; lathe([(0, 0), (.15, 0), (.17, .30), (.18, .31), (.16, .31), (0, .28)], (X - 1.12, Y - .15, .0), P_('bin', '#2a6a9a', .45, .6), 28)
        cy_ = P_('gsc', '#8a9098', .4, .8); lathe([(0, 0), (.15, 0), (.16, .04), (.16, .72), (.10, .84), (.04, .86), (.04, .92), (0, .92)], (X + 1.10, Y + .38, 0), cy_, 28)
    put('y_cart', r.o)
    # 평상
    wd = M('pyw', wood, '#a8794a', '#74502c', 'x', .55, .9)
    with rec() as r: [box((1.88, .13, .035), (.4, -1.5 - .62 + i * .138, .36), wd, (0, 0, R.uniform(-.004, .004)), bev=.006) for i in range(10)]; [box((.08, 1.34, .09), (.4 + q, -1.5, .30), M('pyz', wood, '#8a6238', '#5a3c20', 'y', .6, .9), bev=.008) for q in (-.8, 0, .8)]; [box((.09, .09, .28), (.4 + a * .82, -1.5 + b * .56, .14), M('pyl', wood, '#8a6238', '#5a3c20', 'z', .6, .9), bev=.01) for a in (-1, 1) for b in (-1, 1)]; box((.62, .40, .012), (.75, -1.35, .384), M('jgp', wood, '#c8a468', '#9a7440', 'x', .4, .4), bev=.004); cyl(.05, .09, (.0, -1.75, .42), P_('cpp', '#e8e4d8', .6), n=16)
    put('y_pyeong', r.o)
    # 화단 둘. 하나는 벽돌, 하나는 시멘트
    for n, x0, x1, y0, y1, fl in (('y_bed0', -4.2, -1.4, -4.9, -3.9, '#d8517c'), ('y_bed1', 13.45, 13.95, 2.4, 6.4, None)):
        with rec() as r:
            m = M('tib', tiles, '#9a5a44', '#8a7c6c', .20, .065, 4, .5) if fl else c; e = .10
            [box((x1 - x0, e, .36), ((x0 + x1) / 2, y, .18), m, bev=.01) for y in (y0 + e / 2, y1 - e / 2)]; [box((e, y1 - y0, .36), (x, (y0 + y1) / 2, .18), m, bev=.01) for x in (x0 + e / 2, x1 - e / 2)]; box((x1 - x0 - .1, y1 - y0 - .1, .02), ((x0 + x1) / 2, (y0 + y1) / 2, .30), soil(), bev=0)
            if fl: bush(x0 + .2, x1 - .2, -4.62, -4.62, .32, .9, fl); bush(x0 + .2, x1 - .2, -4.18, -4.18, .32, .9, fl)
            else: bush(13.7, 13.7, 2.6, 6.2, .32)
        put(n, r.o)
    # 뽑기 기계 네 개(빨간 받침), 앉은뱅이 오락기 자리는 유니티에서 cab0
    with rec() as r:
        [mun.capsule(-1.05 + i * .30, 2.55, .34 + j * 0, i * 2 + j, ('#c8242c', '#1f7a4a')[i], ('#f0c22a', '#e8e4da')[i]) for i in (0, 1) for j in (0,)]; rk_ = P_('cps', '#a8241e', .4, .6); [box((.62, .03, .03), (-.9, 2.55 + e * .13, .33), rk_, bev=.004) for e in (-1, 1)]; [box((.03, .03, .34), (-.9 + a * .29, 2.55 + b * .13, .17), rk_, bev=.004) for a in (-1, 1) for b in (-1, 1)]; box((.60, .28, .02), (-.9, 2.55, .12), rk_, bev=.004)
        [box((.285, .27, .012), (-1.05 + i * .30, 2.55, .985), rk_, bev=.003) for i in (0, 1)]
    put('y_ppop', r.o)
    # 공중전화 부스. 옥빛 알루미늄. 전화기는 유니티에서 jeonx
    with rec() as r:
        X, Y, w, h = 6.0, -5.4, .92, 2.15; g = M('bth', metal, '#6fae9f', .2, .4, 3, .3, .5); [box((.06, .06, h), (X + a * (w / 2 - .03), Y + b * (w / 2 - .03), h / 2), g, bev=.006) for a in (-1, 1) for b in (-1, 1)]; box((w, w, .10), (X, Y, .05), g, bev=.01); box((w + .06, w + .06, .24), (X, Y, h + .02), g, bev=.02); box((w + .12, w + .12, .04), (X, Y, h + .16), g, bev=.01); [E('gong', w * .9, .20, (X + o[0] * (w / 2 + .034), Y + o[1] * (w / 2 + .034), h + .02), (0, 0, A_[f])) for f, o in OFF.items()]
        for f, o in OFF.items():
            if f == 's': continue
            t = (o[1], o[0]); [box((w - .1, .04, .05) if o[1] else (.04, w - .1, .05), (X + o[0] * (w / 2 - .03), Y + o[1] * (w / 2 - .03), z), g, bev=.005) for z in (.62, .95)]; box((w - .1, .02, .50) if o[1] else (.02, w - .1, .50), (X + o[0] * (w / 2 - .03), Y + o[1] * (w / 2 - .03), .35), g, bev=.003)
        box((.56, .30, .03), (X, Y + .26, .98), s, bev=.006); box((.62, .04, .80), (X, Y + .39, 1.38), P_('bbk', '#c8ccc6', .5, .5), bev=.006); box((.20, .06, .26), (X + .22, Y + .24, 1.12), P_('ybk', '#e8c81a', .7), bev=.01)
    put('y_booth', r.o)
    # 자전거대
    with rec() as r:
        [pipe([(-14.15, 2.95 + i * .42, 0), (-14.15, 2.95 + i * .42, .42), (-13.72, 2.95 + i * .42, .42), (-13.72, 2.95 + i * .42, 0)], .014, s) for i in range(9)]; [pipe([(x, 2.9, .03), (x, 6.35, .03)], .018, s) for x in (-14.15, -13.72)]
        for y, cc, k in ((3.2, '#c02a2a', 1.0), (3.95, '#2a7ac0', 1.05), (4.95, '#e8c02a', .92), (5.75, '#7a8a94', 1.12)): bike(-13.86, y, .04 * (k - 1) * 50 * .1, cc, k)
    put('y_bike', r.o)
    # 버스 정류장. 뒤판에 광고, 앞은 찻길(남쪽)
    with rec() as r:
        X = 9.8; g = M('bsf', metal, '#7f98a8', .3, .4, 5, .4, .5); [box((.08, .08, 2.25), (X + q, -10.1, 1.12), g, bev=.008) for q in (-1.76, -.58, .58, 1.76)]; box((3.6, .05, .07), (X, -10.1, .30), g, bev=.006); box((3.6, .05, .07), (X, -10.1, 1.95), g, bev=.006); box((3.8, 1.35, .06), (X, -10.62, 2.27), g, bev=.015); box((3.7, 1.25, .02), (X, -10.62, 2.23), P_('bsp', '#b8c8cc', .2, .4), bev=0); [E('bus', 1.9, .30, (X, -11.32 if e > 0 else -9.93, 2.27), (0, 0, 0 if e > 0 else pi)) for e in (-1, 1)]; [box((1.12, .02, 1.56), (X + q, -10.1, 1.12), P_('bpn', '#e8e4d8', .3, .3), bev=.002) for q in (-1.17, 1.17)]; [PG(k, .98, 1.40, (X + q, -10.1 - .013 * e, 1.12), (0, 0, 0 if e > 0 else pi)) for q, k in ((-1.17, 5), (1.17, 1)) for e in (-1, 1)]
        gb = P_('bch', '#3a7a58', .4, .6); [box((2.8, .09, .035), (X, -10.7 + (i - 1.5) * .10, .40), gb, bev=.008) for i in range(4)]; [box((.05, .36, .38), (X + q, -10.7, .19), g, bev=.006) for q in (-1.2, 0, 1.2)]; pipe([(12.1, -11.5, 0), (12.1, -11.5, 2.5)], .03, g); cyl(.26, .03, (12.1, -11.5, 2.42), P_('bsg', '#1f7a4a', .35, .4), (pi / 2, 0, 0), n=36); [txt('버스', .19, (12.1, -11.5 - e * .02, 2.42), P_('wtl', '#f2f0ea', .4, .2), (pi / 2, 0, 0 if e > 0 else pi)) for e in (-1, 1)]
    put('y_bus', r.o)
    # 뒷골목: 쓰레기봉투 더미랑 통, 가스통, 실외기, 우유 상자, 자판기
    with rec() as r:
        gn = P_('dmp', '#2e6e4c', .5, .8)
        for x in (-8.68, -7.94): box((.58, .56, .82), (x, 11.62, .48), gn, bev=.03, taper=1.08); box((.66, .66, .05), (x, 11.60, .93), gn, (-.03, 0, 0), bev=.015); [cyl(.08, .05, (x + e * .24, 11.86, .08), bl, (0, pi / 2, 0)) for e in (-1, 1)]; txt('음식물' if x < -8.2 else '일반', .13, (x, 11.315, .60), P_('wtl', '#f2f0ea', .4, .2))
        bg = P_('tbg', '#e6e8e0', .35, .3); bg2 = P_('tbg2', '#e8d88a', .35, .3); [ball((.20 * q, .19 * q, .22 * q), (x, y, .20 * q), m, f=lambda p, q=q: p * (1 + .28 * mnoise.noise(p * 13 + Vector((q * 9, 0, 0))))) for x, y, q, m in ((-7.42, 11.55, 1.0, bg), (-7.45, 11.80, .8, bg2), (-9.12, 11.62, .85, bg))]
    put('y_bin', r.o)
    with rec() as r:
        for x in (.22, .60): lathe([(0, 0), (.16, 0), (.175, .05), (.175, .95), (.11, 1.10), (.05, 1.13), (.05, 1.20), (0, 1.20)], (x, 10.34, 0), P_('gsc', '#8a9098', .4, .8), 32); txt('LPG', .11, (x, 10.34 + .178, .62), P_('rdl', '#d0241c', .4, .2), (pi / 2, 0, pi))
        pipe([(.22, 10.34, 1.18), (.40, 10.22, 1.35), (.42, 10.12, 1.8)], .010, P_('hos', '#e07a1a', .5), 8); [pipe([(.02, 10.52, z), (.80, 10.52, z)], .008, st(), 6) for z in (.5, .9)]
    put('y_gas', r.o)
    with rec() as r: danji.ac(0, .36); box((.8, .34, .08), (0, -.28, .04), c, bev=.01)
    put('y_ac', move(r.o, (2.4, 10.06, 0), (0, 0, pi)))
    with rec() as r:
        for i, cc in enumerate(('#2a5ad0', '#d8a42a', '#2a5ad0')):
            m = P_('mc' + cc[1:4], cc, .45, .8); x = 5.74 + i * .46; [box((.44, .02, .34), (x, 11.2 + e * .21, .20), m, bev=.005) for e in (-1, 1)]; [box((.02, .44, .34), (x + e * .21, 11.2, .20), m, bev=.005) for e in (-1, 1)]; box((.44, .44, .02), (x, 11.2, .385), m, bev=.005); [box((.44, .025, .02), (x, 11.2 + e * .215, .12), m, bev=.004) for e in (-1, 1)]; txt('우유', .11, (x, 10.975, .22), P_('wtl', '#f2f0ea', .4, .2))
    put('y_milk', r.o)
    with rec() as r:
        m = P_('vnd', '#c02a24', .3, .6); box((.76, .62, 1.80), (0, 0, .90), m, bev=.02); E('vend', .60, .60, (-.02, -.316, 1.38)); box((.66, .02, .66), (-.02, -.306, 1.38), bl, bev=.004); box((.62, .02, .18), (0, -.312, .92), P_('vns', '#d8dade', .3), bev=.004); box((.05, .012, .04), (.20, -.325, .94), bl, bev=.002); box((.44, .03, .22), (0, -.305, .36), bl, bev=.01); txt('커피 음료', .10, (0, -.316, .66), P_('wtl', '#f2f0ea', .4, .2))
    put('y_vend', move(r.o, (4.42, 4.6, 0), (0, 0, pi / 2)))
    # 나무 상자 계단(세탁소 옆)
    wx = M('wbx', wood, '#b98e58', '#86602f', 'x', .6, .9); wy = M('wby', wood, '#b98e58', '#86602f', 'y', .6, .9)
    for n, y0, y1, h in (('y_wb0', 2.75, 4.05, 1.05), ('y_wb1', 4.05, 5.15, .50)):
        with rec() as r:
            k = max(1, round(h / .5)); q = h / k
            for lv in range(k):
                for yy in (0, 1): a, b = y0 + (y1 - y0) * yy / 2 + .01, y0 + (y1 - y0) * (yy + 1) / 2 - .01; [box((.02, b - a, q / 4 - .012), (6.32 + e * .86, (a + b) / 2, lv * q + q * (j + .5) / 4), wy, bev=.003) for e in (0, 1) for j in range(4)]; [box((.86, .02, q / 4 - .012), (6.75, y, lv * q + q * (j + .5) / 4), wx, bev=.003) for y in (a + .01, b - .01) for j in range(4)]; [box((.86, (b - a) / 4 - .01, .02), (6.75, a + (b - a) * (j + .5) / 4, (lv + 1) * q - .01), wx, bev=.003) for j in range(4)]; lv == 0 and E('c2' if yy else 'c0', .5, .32, (6.306, (a + b) / 2, .26), (0, 0, -pi / 2))
        put(n, r.o)
    # 옥상: 노란 물탱크, 스티로폼 화분, 장독, 빨랫줄
    z = 2.1; put('y_tank', [lathe([(0, .22), (.52, .22), (.58, .24), (.61, .29), *[(.62 + .018 * (j % 2), .34 + j * .075) for j in range(10)], (.615, 1.06), (.59, 1.11), (.54, 1.155), (.46, 1.19), (.34, 1.215), (.215, 1.225), (.215, 1.29), (.20, 1.31), (0, 1.315)], (10.7, 1.7, z), P_('btk2', '#e0b024', .35, .5), 40), *[box((.12, 1.2, .22), (10.7 + e * .4, 1.7, z + .11), c, bev=.01) for e in (-1, 1)], pipe([(10.7, 1.1, z + .35), (10.7, .7, z + .35), (10.7, .6, z + .02)], .02, st())])
    with rec() as r:
        for i in range(3):
            x = 7.8 + i * .40; m = P_('sty', '#e8e8e2', .8, .6); [box((.37, .03, .24), (x, 5.6 + e * .20, z + .12), m, bev=.008) for e in (-1, 1)]; [box((.03, .42, .24), (x + e * .17, 5.6, z + .12), m, bev=.008) for e in (-1, 1)]; box((.33, .40, .02), (x, 5.6, z + .20), soil(), bev=0); lf = M('gch', leaf, '#4a8a34', '#8fc04a'); leaves(260, lambda: Vector((x + R.gauss(0, .08), 5.6 + R.gauss(0, .10), z + .20 + abs(R.gauss(0, .13)))), .04, .08, lf); i == 1 and [tube([(x + R.uniform(-.1, .1), 5.6 + R.uniform(-.12, .12), z + .30), (x + R.uniform(-.1, .1), 5.6 + R.uniform(-.12, .12), z + .24)], .007, P_('gcu', '#c8241a', .2), 6) for _ in range(9)]
    put('y_pot', r.o)
    gz = M('jar', glaze, '#6b3a22', '#38190e'); put('y_jar', [o for x, y, k in ((8.22, 3.05, 1.0), (8.66, 3.12, .82), (8.36, 3.48, .72), (8.70, 3.45, .5)) for o in (lathe([(0, 0), (.15 * k, 0), (.22 * k, .16 * k), (.25 * k, .38 * k), (.22 * k, .58 * k), (.17 * k, .64 * k), (.18 * k, .67 * k), (.15 * k, .67 * k), (0, .60 * k)], (x, y, z), gz, 36), lathe([(0, .74 * k), (.03 * k, .73 * k), (.04 * k, .71 * k), (.19 * k, .68 * k), (.20 * k, .66 * k), (0, .66 * k)], (x, y, z), gz, 30))])
    with rec() as r:
        [pipe([(x, y, z), (x, y, z + 1.7)], .02, st()) for x, y in ((7.45, 1.2), (7.45, 6.2))]; [pipe([(7.45, 1.2 + (6.2 - 1.2) * i / 12, z + 1.65 - .12 * math.sin(i / 12 * pi)) for i in range(13)], .004, bl, 5)]
        for i, (t, w, h, cc) in enumerate(((.16, .55, .75, '#e8e4da'), (.32, .40, .55, '#e87a90'), (.47, .60, .80, '#7ab0d8'), (.66, .34, .50, '#f0d04a'), (.80, .50, .70, '#e8e4da'))): y = 1.2 + 5 * t; z0 = z + 1.65 - .12 * math.sin(t * pi); sheet(lambda u, v, y=y, w=w, h=h, z0=z0: Vector((7.45 + .05 * math.sin(u * 7 + y) * v, y + (u - .5) * w, z0 - v * h)), 12, 8, P_('lau%d' % i, cc, .85, .3), .008); [box((.02, .015, .06), (7.45, y + e * w * .4, z0), P_('cl%d' % (i % 3), ('#2a7ac0', '#e8541a', '#2a9a58')[i % 3], .4), bev=.003) for e in (-1, 1)]
    put('y_lau', r.o)


def saN():
    """노란 학원차. 앞이 -y. 길이 3.8, 너비 1.6"""
    pa = M('pv', shinyp, '#f0b81c', .22, .5); gs = M('cg', shinyp, '#1c262c', .06, 0); bk = M('cb', plastic, '#26272a', .6, 3, .5); ch = M('cc', shiny, '#c9cdd0', .2); hl = M('hl', shinyp, '#dfe6ea', .08, .1); og = M('ogl', shinyp, '#e08a24', .12, .1); rl = M('rlt', shinyp, '#b01c1c', .12, .1); bl = P_('vst', '#1b3a9c', .3, .3); w = .79; Y = -1.9; H = 1.78
    K_ = spl([(Y, w * .94, .34, .92), (Y + .05, w * .985, .30, 1.02), (Y + .30, w, .28, 1.30), (Y + .58, w * .985, .28, 1.66), (Y + .85, w * .97, .28, H - .01), (.2, w * .97, .28, H), (1.55, w * .97, .28, H - .01), (1.84, w * .97, .30, H - .06), (1.90, w * .94, .34, H - .16)], 72); loft(K_, pa, 44, 9)
    def zt(z): i = next(i for i in range(len(K_) - 1) if K_[i][3] <= z <= K_[i + 1][3]); return K_[i][0] + (K_[i + 1][0] - K_[i][0]) * (z - K_[i][3]) / (K_[i + 1][3] - K_[i][3])
    sheet(lambda u, v: Vector(((u - .5) * 1.38, zt(1.08 + v * .55) - .020 + .02 * abs((u - .5) * 2) ** 3, 1.09 + v * .55)), 12, 12, gs, .02)
    for sx in (-1, 1):
        sheet(lambda u, v, sx=sx: Vector((sx * (w * 1.003 - .038 * v), Y + .42 + v * .28 + u * (.62 - v * .28), 1.08 + v * .50)), 6, 5, gs, .012)
        for y0, y1 in ((-.72, .30), (.38, 1.10), (1.18, 1.76)): sheet(lambda u, v, sx=sx, y0=y0, y1=y1: Vector((sx * (w * 1.003 - .038 * v), y0 + (y1 - y0) * u, 1.10 + v * .48)), 6, 5, gs, .012); pipe([(sx * (w * 1.006), y0 + (y1 - y0) / 2, 1.10), (sx * (w * .965), y0 + (y1 - y0) / 2, 1.58)], .008, bk, 5)
        tube([(sx * (w + .004), Y + .40, .40), (sx * (w + .004), Y + .40, 1.04), (sx * (w * .985), Y + .72, 1.64)], .006, bk, 5); tube([(sx * (w + .004), -.78, .36), (sx * (w * .962), -.78, 1.66)], .006, bk, 5); tube([(sx * (w + .004), .34, .36), (sx * (w * .962), .34, 1.66)], .006, bk, 5); [box((.02, .13, .03), (sx * (w + .006), y, .96), bk, bev=.006) for y in (-.92, -.60)]
        box((.012, 3.3, .10), (sx * (w + .004), .05, .56), bl, bev=.003); E('van', 1.72, .33, (sx * (w + .010), .45, .80), (0, 0, sx * pi / 2), nu=8); box((.03, 2.3, .03), (sx * (w * .99), .70, .92), bk, bev=.004)
        pipe([(sx * w, Y + .52, 1.22), (sx * (w + .13), Y + .44, 1.24)], .012, bk, 6); box((.04, .12, .18), (sx * (w + .15), Y + .43, 1.24), bk, bev=.015); box((.30, .05, .16), (sx * .54, Y - .004, .68), hl, bev=.03); box((.08, .055, .16), (sx * .735, Y + .02, .68), og, bev=.02); box((.10, .05, .42), (sx * .70, 1.90, .84), rl, bev=.015)
        for y in (Y + .62, 1.24): cyl(.33, .05, (sx * (w - .015), y, .30), bk, (0, pi / 2, 0), n=32, bev=.01); lathe([(.12, -.085), (.25, -.09), (.285, -.06), (.285, .06), (.25, .09), (.12, .085)], (sx * (w - .07), y, .285), M('tyr', plastic, '#25242a', .85, 3, .5), 32, (0, pi / 2, 0)); lathe([(0, .02), (.05, .03), (.08, .0), (.15, -.005), (.185, .03), (.19, 0)], (sx * (w + .012), y, .285), ch, 26, (0, sx * pi / 2, 0))
    box((1.55, .08, .18), (0, Y - .02, .42), bk, bev=.03); box((1.55, .08, .18), (0, 1.90, .42), bk, bev=.03); box((.9, .02, .10), (0, Y - .012, .74), bk, bev=.006); E('van', .9, .172, (0, Y - .026 + .012, .90), (-.10, 0, 0)); danji.pic(1, .34, .17, (0, Y - .066, .43), 0, (0, .25, 1, .75)); sheet(lambda u, v: Vector(((u - .5) * 1.2, 1.905 - v * .02, 1.10 + v * .44)), 6, 4, gs, .012); E('van', 1.1, .21, (0, 1.918, .92), (0, 0, pi)); danji.pic(1, .34, .17, (0, 1.95, .62), pi, (0, .25, 1, .75)); box((.7, .30, .12), (0, -.6, H + .05), P_('vlt', '#e8e4d0', .3, .3), bev=.03); txt('어린이', .09, (0, -.755, H + .05), bk)


def saF():
    """둘레. 북쪽 블록 담, 서쪽 벽돌 담, 동쪽 초록 철망, 남쪽 은색 난간이랑 경계석"""
    c = con(); bl = M('blk', tiles, '#a8a498', '#7e7a70', .40, .20, 2, .5); b = bw(); gr = M('fgr', metal, '#3a7a58', .6, .5, 4, .5, .6); s = sh()
    box((31.4, .16, 1.55), (0, 12.22, .775), bl, bev=0); box((31.4, .24, .08), (0, 12.22, 1.58), c, bev=.015); box((.16, 24.4, 1.45), (-15.22, 0, .725), b, bev=0); box((.24, 24.4, .08), (-15.22, 0, 1.48), c, bev=.015)
    for x, k, w in ((-11.5, 'p8', .5), (-5.4, 'p9', .5), (3.6, 'p8', .5), (12.2, 'p9', .5)): E(k, w, w * 1.3, (x, 12.128, .95), (0, R.uniform(-.03, .03), 0))
    [PG(k, .4, .52, (-15.128, y, .95), (0, 0, pi / 2)) for k, y in ((0, 8.4), (3, 8.9), (8, 9.4), (12, -3.8), (14, -3.3))]; rr = P_('gra', '#4a5a86', .8, .3); txt('덕배 바보', .36, (-1.2, 12.134, .92), P_('grw', '#d8d4c8', .9, .3), (pi / 2, .04, 0), .001); txt('지혜♡현우'.replace('♡', ' '), .24, (8.4, 12.134, 1.0), rr, (pi / 2, -.03, 0), .001)
    # 전깃줄. 뒷담 밖 전봇대에서 상가랑 가게로
    bk_ = P_('slk', '#26262a', .4)
    def wire(a, b, sag, r=.009): a, b = Vector(a), Vector(b); tube([a.lerp(b, t / 14) - Vector((0, 0, sag * 4 * (t / 14) * (1 - t / 14))) for t in range(15)], r, bk_, 5)
    for i, z in enumerate((5.9, 5.6, 5.3)): wire((-14.4, 12.75, z), (5.3, 12.75, z), .45 + i * .06); wire((5.3, 12.75, z), (21, 12.75, z - .1), .4 + i * .05); wire((-14.4, 12.75, z), (-15.6, -6, z - .2), .4 + i * .05); wire((-15.6, -6, z - .2), (-15.6, -20, z - .2), .3)
    for a, b in (((5.3, 12.75, 5.5), (3.9, 10.1, 6.6)), ((5.3, 12.75, 5.3), (7.3, 6.4, 2.0)), ((-14.4, 12.75, 5.5), (-10, 10.1, 6.4)), ((-15.6, -6, 5.2), (-13.9, -5.5, 3.0)), ((5.3, 12.75, 5.2), (4.1, 9.6, 3.4))): wire(a, b, .22)
    # 철망
    [pipe([(15.2, -12.2 + i * 2.44, 0), (15.2, -12.2 + i * 2.44, 1.5)], .028, gr) for i in range(11)]; [pipe([(15.2, -12.2, z), (15.2, 12.2, z)], .02, gr, 8) for z in (.12, 1.46)]; n = 150
    for i in range(n): y = -12.2 + i * 24.4 / n; [obj('wr', [Vector((15.2, y - .004, .12)), Vector((15.2, y + .004, .12)), Vector((15.2 , max(-12.2, min(12.2, y + e * 1.0)) + .004, .12 + 1.34)), Vector((15.2, max(-12.2, min(12.2, y + e * 1.0)) - .004, .12 + 1.34))], [(0, 1, 2, 3)], gr, False) for e in (-1, 1)]
    box((.20, 24.4, .20), (15.2, 0, .02), c, bev=.02); bush(15.55, 15.55, -12, 12, .02, .7)
    # 난간. 정류장 앞만 트임
    for x0, x1 in ((-15.2, 7.4), (12.6, 15.2)):
        k = max(1, round((x1 - x0) / 1.9)); q = (x1 - x0) / k
        for i in range(k + 1): pipe([(x0 + i * q, -12.2, -.05), (x0 + i * q, -12.2, .92)], .03, s); ball(.036, (x0 + i * q, -12.2, .93), s, sub=2)
        for i in range(k): a = x0 + i * q; [pipe([(a, -12.2, z), (a + q, -12.2, z)], .02, s) for z in (.82, .22)]; [tube([(a + q * (.5 + .34 * math.cos(t / 14 * TAU)), -12.2, .52 + .22 * math.sin(t / 14 * TAU)) for t in range(15)], .013, s, 8, cap=False)]; [pipe([(a + q * t, -12.2, .22), (a + q * t, -12.2, .82)], .010, s, 6) for t in (.08, .92)]
    n = 31; [box((.98, .20, .24), (-15.0 + i * 1.0, -12.42, -.04), c, (0, 0, R.uniform(-.006, .006)), bev=.03) for i in range(n)]


def saQ():
    m = M('sq', plastic, '#c8d4d2', .05, 3, .2); q = lambda w, h, l, a=0: card(w, h, l, m, (0, 0, a), nu=1, nv=1)
    for k, (x0, x1) in SHOP.items(): s = .62 if k in ('f_a', 'f_b') else .40; q(x1 - x0 - .1, 2.48 - s, ((x0 + x1) / 2, 2.99, (2.48 + s) / 2))
    for x0, x1 in ((-14, -11.9), (-10.5, -8.5)): q(x1 - x0 - .1, 1.96, ((x0 + x1) / 2, -5.41, 1.42), pi)
    q(1.28, 1.28, (10.25, .535, .97)); q(.80, 1.40, (11.4, .535, .85))
    for f, o in OFF.items(): f != 's' and q(.80, 1.10, (6.0 + o[0] * .43, -5.4 + o[1] * .43, 1.52), A_[f])


# ── 바닥 ──
RC = [(-3, 6.4, 14, 7.6), (9.6, 3.5, 4.8, 6), (-11.25, -8, 5.7, 5.4), (8.7, -1.1, 1.5, 3.2), (10.7, 8.1, 1.5, 3.2)]
def yard():
    g = Graph('sag'); x, y, z = g.xyz(); big = g.noise(.4, 5, .6); mid = g.noise(2.2, 6, .65); fine = g.noise(60, 5, .75); grit = g.cell(95); ab = lambda v: g.math('ABSOLUTE', v); bx = lambda x0, x1, y0, y1, s=.02: g.step(x, x0, x0 + s) * g.step(x, x1, x1 - s) * g.step(y, y0, y0 + s) * g.step(y, y1, y1 - s)
    def brk(bw_, rh, c1, c2, mo, v):
        b = g.n('TexBrick', offset=.5, squash=1.0); g.put(v, b.inputs['Vector']); b.inputs['Scale'].default_value = 1.0
        for k, q in (('Mortar Size', .0045), ('Mortar Smooth', .25), ('Brick Width', bw_), ('Row Height', rh), ('Bias', 0)): b.inputs[k].default_value = q
        b.inputs['Color1'].default_value = (0, 0, 0, 1); b.inputs['Color2'].default_value = (1, 1, 1, 1); b.inputs['Mortar'].default_value = (.5, .5, .5, 1); r, _, _ = g.xyz(So(g, b.outputs[0])); m = So(g, b.outputs[1]); return g.mix(g.mix(c1, c2, r), mo, m * .85), m, r
    w = g.warp(.006, 5); a, am, ar = brk(.20, .10, '#aaa498', '#8d867a', '#544c40', w); red, _, _ = brk(.20, .10, '#b0705a', '#935542', '#543a30', w); band = g.step(ab(g.math('FRACT', (x + .7) / 2.4) - .5), .36, .355) * g.step(ab(g.math('FRACT', y / 2.4) - .5), .36, .355); a = g.mix(red, a, band); a = g.mix(a, '#574c3e', g.step(g.noise(.8, 7, .66), .50, .70) * .42); a = g.mix(a, '#4f5c30', am * g.step(g.noise(1.7, 5), .52, .64) * .7)
    # 시멘트 골목
    e = g.mix('#a9a496', '#8a8476', g.step(big, .36, .66)); e = g.mix(e, '#c4bfae', g.step(mid, .54, .74) * .5); e = g.mix(e, '#6e6656', g.step(fine, .56, .74) * .32); j = g.mn(ab(g.math('FRACT', (x + (mid - .5) * .02) / 2.6) - .5) * 2.6, ab(g.math('FRACT', (y - .3) / 2.6) - .5) * 2.6); jt = g.step(j, .016, .006); ck = g.mx(g.cracks(.42, .0062, .46, .56, .55, 3), g.cracks(1.25, .010, .54, .62, .4, 8) * .8); pv = g.warp(.5, 1.3); pt = g.step(g.cell(.30, v=pv), .27, .255)
    e = g.mix(e, g.mix('#85817a', '#9c978c', fine), pt * .75); e = g.mix(e, '#3a3226', jt * .8); e = g.mix(e, '#4c5a2a', g.step(j, .035, .01) * g.step(g.noise(3.2, 4), .5, .62) * .7); e = g.mix(e, '#2b251d', g.sat(ck) * .8); e = g.mix(e, '#5a503e', g.step(g.noise(.9, 7, .66, v=g.warp(.6, 1.1)), .52, .68) * .45)
    # 아스팔트 주차장
    t = g.mix('#66635e', '#4b4843', big); t = g.mix(t, '#9a948a', g.step(grit, .34, .12) * .5); c2 = g.mx(g.cracks(.5, .010, .46, .56, .5, 2), g.cracks(1.5, .008, .58, .66, .3, 6)); t = g.mix(t, '#24211d', c2 * .8); wn = (g.noise(1.5, 4) - .5) * .12; p2 = 0
    for a0, a1, b0, b1 in ((-7.6, -4.6, -8.2, -7.0), (2.0, 5.8, -11.9, -11.1), (11.0, 14.2, -8.6, -7.2)): q = g.step(x + wn, a0, a0 + .02) * g.step(x + wn, a1, a1 - .02) * g.step(y + wn, b0, b0 + .02) * g.step(y + wn, b1, b1 - .02); p2 = q if isinstance(p2, int) else g.mx(p2, q)
    t = g.mix(t, '#3f3c38', p2 * .7); worn = g.step(g.noise(7, 6, .7), .36, .54); ln = None
    for X in (-6.75, -4.05, -1.35, 1.35, 2.85, 5.55): q = bx(X - .05, X + .05, -10.9, -6.95, .005); ln = q if ln is None else g.mx(ln, q)
    ln = g.mx(ln, bx(-6.80, 5.60, -10.95, -10.85, .005)); oil = None
    for X in (-5.4, -2.7, 0, 4.2, 1.9): q = g.step((x - X) * (x - X) + (y + 8.1) * (y + 8.1) + (mid - .5) * .5, .30, .02); oil = q if oil is None else g.mx(oil, q)
    t = g.mix(t, '#26231f', oil * .75); t = g.mix(t, '#e6e2d6', ln * worn * .88)
    # 어디가 뭔가. 아스팔트는 남쪽, 보도블록은 상가 앞, 나머지는 시멘트
    wb = (g.noise(.9, 3) - .5) * .02; rd = g.step(y + wb, -6.62, -6.64); pv_ = g.step(x, -10.12, -10.10) * g.step(x, 7.02, 7.0) * g.step(y, -6.62, -6.60) * g.step(y, 2.4, 2.38); col = g.mix(e, a, pv_); col = g.mix(col, t, rd); kb = g.step(ab(y + 6.62), .085, .080); kj = g.step(ab(g.math('FRACT', x) - .5), .494, .497); col = g.mix(col, g.mix('#b9b4a6', '#5a5446', kj), kb * .95)
    # 맨홀, 빗물받이, 껌, 분필
    for X, Y, r0 in ((2.2, -5.7, .33), (-12.2, 9.2, .33), (11.6, -7.6, .33), (5.4, 8.6, .33)):
        d = g.math('SQRT', (x - X) * (x - X) + (y - Y) * (y - Y)); m = g.step(d, r0, r0 - .005); pn = g.step(g.math('SINE', x * 90) * g.math('SINE', y * 90), .1, .3); col = g.mix(col, g.mix('#4a443c', '#7a7468', pn), m); col = g.mix(col, '#1e1a16', g.step(ab(d - r0 + .02), .012, .008) * .9); col = g.mix(col, '#7f7868', g.step(ab(d - r0 - .06), .06, .055) * .6)
    dg_ = bx(-9.6, 14.6, 11.62, 11.92, .005); sl = g.step(ab(g.math('FRACT', x / .05) - .5), .28, .24); gt = g.step(g.math('FRACT', (x + .4) / 3.2), .22, .215); col = g.mix(col, g.mix(g.mix('#9a9486', '#7f7a6c', mid), g.mix('#1a1714', '#6a5a48', sl), gt), dg_); col = g.mix(col, '#3a3328', g.step(ab(g.math('FRACT', x / .8) - .5), .490, .494) * dg_ * (1 - gt) * .8)
    ch, _ = g.image('chalk.png', g.vec((x - 8.4) / 3.4, (y + 5.9) / 1.8, 0)); cr_, _, _ = g.xyz(ch); col = g.mix(col, '#f2ece0', cr_ * bx(8.4, 11.8, -5.9, -4.1) * g.step(fine, .34, .56) * .85)
    gum = g.step(g.cell(2.1, v=g.sc((1, 1, 1), off=(1, 3, 0))), .045, .032); col = g.mix(col, '#3f392f', gum * .75)
    # 건물 밑은 물때로 어둡게
    hd = None
    for cx, cy, w_, h_ in RC: d = g.mx(ab(x - cx) - w_ / 2, ab(y - cy) - h_ / 2); q = g.step(d + (mid - .5) * .25, .42, .0); hd = q if hd is None else g.mx(hd, q)
    col = g.mix(col, '#3c3427', hd * .5); ed = g.mx(g.step(ab(x), 14.5, 15.1), g.step(ab(y), 11.7, 12.15)); col = g.mix(col, '#43392a', ed * (mid * .9 + .2) * .6); lf = g.step(g.cell(4.0, v=g.warp(.3, 2)), .075, .06) * g.step(g.noise(.7, 4), .48, .60); col = g.mix(col, g.mix('#8f9a48', '#b08a48', g.noise(3, 3)), lf * .7)
    h = (1 - am) * pv_ + (1 - pv_) * (1 - rd) * (mid * .4 - jt * 1.6 - g.sat(ck)) + rd * (g.step(grit, .4, .1) * .5 - c2 + p2 * .3) + fine * .25; return g.done(col, .84 + fine * .08 - rd * oil * .35, 0, h, .009, 0)
def win2(n):
    """낮에 밖에서 본 창. 어두운데 하늘이 비스듬히 비침"""
    g = Graph(n); x, y, z = g.xyz(); a = g.noise(.22, 2, .5, v=g.sc((1, 1, .8), off=(4, 0, 2)), warp=.2); s = g.step(g.math('FRACT', (x + y + z * .7) * .21 + a * .6), .30, .75); col = g.mix('#18222a', '#41586a', s * .75); col = g.mix(col, '#5a5a50', g.step(g.dirt(.10), .4, .95) * .35); return g.done(col, .08, 0)
def saD():
    """뒷담 너머 빌라. 놀이터 것에서 덩어리 나무만 뺌"""
    import nol; nol.NOTREE = True; nol.nolD()
def saC():
    """둘레 아파트. 단지 것에서 창만 얼룩 없이"""
    import danji; danji.danC()
FL = {'saG0': (-16.6, 0, -12.5, 0), 'saG1': (0, 16.6, -12.5, 0), 'saG2': (-16.6, 0, 0, 12.5), 'saG3': (0, 16.6, 0, 12.5)}
RES_ = {'saW': 2048, 'saN': 2048, 'saQ': 64}
VIEW = {'saA': ((-3, -5.5, 6.4), (-3, 6.5, .6), 74), 'saP': ((-3, -4, 6.5), (-3, 6.5, .8), 74), 'saB': ((-9, -13, 2.2), (-3.4, 3, 5.0), 62), 'saS': ((-3, -12, 2.4), (-3, 3, 5.8), 66), 'saW': ((-3, -5, 1.6), (-3, 3, 2.2), 78), 'saI': ((-3, -3, 7), (-3, 6.5, .4), 70), 'saU': ((0, 8, 7), (0, -2.5, .5), 80), 'saV': ((-8, 1, 5), (-11.3, -8, 1), 60), 'saY': ((0, -16, 9), (0, 0, 0), 76), 'saN': ((-3.4, -3.6, 1.7), (0, 0, .8), 46), 'saF': ((0, -3, 6), (0, 12, 0), 84), 'saD': ((0, -5, 1.5), (0, -30, 5.5), 84), 'saC': ((0, -22, 3), (0, 0, 7), 70)}
if __name__ == '__main__':
    A = args(); prev = 'preview' in A; w = [a for a in A if a != 'preview'][0]; reset(); random.seed(3)
    if w not in FL and w != 'saD': M('dgl', win2); M('gl', win2)
    if w in FL:
        x0, x1, y0, y1 = FL[w]; o = ground.flat(x0, x1, y0, y1, 0, yard(), w, .2, .004)
        if prev: preview(A[-1], ((x0 + x1) / 2, (y0 + y1) / 2 - .1, 15), ((x0 + x1) / 2, (y0 + y1) / 2, 0), 58, (1100, 850), 16, power=3)
        else: ground.bake_flat(o, w, 4096, 3072, 6); one_material(o, w); export(w, [o])
        sys.exit(0)
    globals()[w]()
    if prev:
        w != 'saF' and obj('g', [(-60, -60, -.02), (60, -60, -.02), (60, 60, -.02), (-60, 60, -.02)], [(0, 1, 2, 3)], concrete('pg', '#a09a8c', '#8a8476')); v = json.loads(os.environ['VW']) if os.environ.get('VW') else VIEW[w]
        if os.environ.get('NOC'): [bpy.data.objects.remove(o) for k in ('c_eil', 'r_vid') for o in G_.get(k, [])]
        preview(A[-1], *v, (1200, 760), 24, power=3, amb=1.0)
    else: close(); o = join(w); soft(o, 42); bake(o, w, RES_.get(w, 4096), 8, floor=w in ('saY', 'saN')); one_material(o, w); L = split(o) if PARTS else [o]; export(w, [q for q in L if len(q.data.polygons)])
