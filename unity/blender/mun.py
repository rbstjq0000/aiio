# 새싹문구 앞. 가게 가운데 앞 바닥이 (0,0,0), 앞이 -y. 보도 -4.4까지, 그 앞은 찻길, 건너편은 학교 담
# 미리 보기: PV=폴더 ./run.sh mun.py munA ...   뽑기: ./run.sh mun.py munA munB mun_sign mun_in mun_out mun_glass munL munR munS mtree munW1 munW2 munW3 munRd
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from mats import *
import ground, props
from kit import S
R = random.Random(11); W, D, H1, H = 8.0, 6.0, 3.25, 9.0; OX, OH = 3.55, 2.42; CURB = -4.4
BAY = [-3.55, -1.78, 0, 1.78, 3.55]   # 유리문 네 칸. 셋째 칸이 열려 있음


def brickw(name, c1='#8a4432', c2='#6b3026', mo='#a39684', seed=0, top=9.0):
    """붉은 벽돌 벽. 옆벽도 되게 x랑 y를 더해서 씀"""
    g = Graph(name); x, y, z = g.xyz(); v = g.vec(x + y, z, 0); b = g.n('TexBrick', offset=.5, squash=1.0); g.put(v, b.inputs['Vector']); b.inputs['Scale'].default_value = 1.0
    for k, q in (('Mortar Size', .0055), ('Mortar Smooth', .2), ('Brick Width', .205), ('Row Height', .068), ('Bias', 0)): b.inputs[k].default_value = q
    b.inputs['Color1'].default_value = (0, 0, 0, 1); b.inputs['Color2'].default_value = (1, 1, 1, 1); b.inputs['Mortar'].default_value = (.5, .5, .5, 1); r, _, _ = g.xyz(S(g, b.outputs[0])); m = S(g, b.outputs[1])
    big = g.noise(.7, 5, .6, v=g.sc((1, 1, 1), off=(seed, 0, 0))); mid = g.noise(3.2, 5, .65); f = g.noise(60, 4, .75); col = g.mix(c1, c2, r); col = g.mix(col, '#a8604a', g.step(r, .78, .92) * .6); col = g.mix(col, '#4a2620', g.step(r, .10, .02) * .6); col = g.mix(col, g.mix(col, '#c9a58c', .5), g.step(mid, .52, .74) * .4); col = g.mix(col, '#3a2018', g.step(f, .58, .76) * .3)
    col = g.mix(col, g.mix(mo, '#6d6254', g.step(mid, .4, .7) * .6), m * .95); dr = g.noise(1, 5, .65, v=g.sc((3.2, 3.2, .22))); col = g.mix(col, '#3b2a22', g.step(dr, .52, .74) * .42); wh = g.step(g.noise(1, 5, .7, v=g.sc((1.6, 1.6, .5), off=(7, 2, seed))), .62, .76); col = g.mix(col, '#c4b8a8', wh * .28)
    low = g.step(z + (mid - .5) * .4, .38, .0); col = g.mix(col, '#4a3a2c', low * .55); col = g.mix(col, '#2a1a14', g.step(g.dirt(.12), .3, .9) * .5); return g.done(col, .80 + f * .1, 0, (1 - m) * 1.0 + r * .25 + f * .25, .005, 0)


def alu(name='alu', c='#4a4440', seed=0): return metal(name, c, .10, .34, seed, .3, .3)


def win(x, y, z, w, h, fr, gl, side=0, cols=2):
    """흰 알루미늄 창. side 1이면 옆벽(x+), -1이면 x-"""
    with rec() as r:
        box((w, .02, h), (0, .002, 0), gl, bev=0)
        for s in (-1, 1): box((.05, .10, h + .05), (s * w / 2, -.02, 0), fr, bev=.005); box((w + .05, .10, .05), (0, -.02, s * h / 2), fr, bev=.005)
        for i in range(1, cols): box((.045, .07, h), (-w / 2 + i * w / cols, -.02, 0), fr, bev=.004)
        for i in range(cols): box((w / cols - .05, .02, .03), (-w / 2 + (i + .5) * w / cols, -.014, -h / 2 + .05), fr, bev=.003)
        box((w + .22, .16, .06), (0, -.03, -h / 2 - .06), bpy.data.materials.get('sill') or concrete('sill', '#c9bea8', '#a0947e', 4), bev=.008)
    move(r.o, (x, y, z), (0, 0, side * math.pi / 2)); return r.o


def munA():
    bw = brickw('bw'); con = concrete('con', '#b8ac98', '#8d816d', 3); al = alu(); dk = alu('alp', '#3a3632', 4)
    sh = box((W, D, H1 + .3), (0, D / 2, H1 / 2 - .15), bw, bev=0); cut(sh, [box((W - .4, D - .4, H1 - .22), (0, D / 2 + .02, H1 / 2 - .06), None, bev=0), box((OX * 2, .9, OH + .3), (0, 0, OH / 2 - .1), None, bev=0)])
    box((OX * 2 + .1, .34, .30), (0, .12, OH + .13), con, bev=.02, seg=3); box((OX * 2 + .06, .62, .10), (0, -.02, .05), con, bev=.02, seg=3)
    # 안쪽
    inn = plaster('inner', '#e3dac4', '#c8bfa8', .9, .5, 9, 9); fl = concrete('floor', '#94897a', '#6d6457', 3, .6); a = W / 2 - .21; b = D - .21; h = H1 - .20
    for p in ([(-a, b, 0), (a, b, 0), (a, b, h), (-a, b, h)], [(-a, .21, 0), (-a, b, 0), (-a, b, h), (-a, .21, h)], [(a, b, 0), (a, .21, 0), (a, .21, h), (a, b, h)], [(-a, b, h), (a, b, h), (a, .21, h), (-a, .21, h)]): obj('in', p, [(0, 1, 2, 3)], inn, False)
    obj('fl', [(-a, .2, .095), (a, .2, .095), (a, b, .095), (-a, b, .095)], [(0, 1, 2, 3)], fl, False)
    # 알루미늄 유리문
    box((OX * 2, .12, .09), (0, .06, OH - .045), al, bev=.008); box((OX * 2, .13, .035), (0, .06, .115), al, bev=.005)
    for x in (-OX + .035, 0, OX - .035): box((.07, .13, OH - .1), (x, .06, OH / 2 + .05), al, bev=.006)
    for i in range(4):
        x0, x1 = BAY[i], BAY[i + 1]; y = .04 if i % 2 == 0 else .09
        if i == 2: x0, x1, y = BAY[3] - .06, BAY[4] - .14, .035   # 활짝 밀어 둔 문짝
        cx, w = (x0 + x1) / 2, x1 - x0
        for s in (-1, 1): box((.065, .035, OH - .2), (cx + s * (w / 2 - .033), y, OH / 2 + .035), al, bev=.005)
        for z, q in ((.42, .07), (OH - .13, .07), (.16, .07)): box((w, .034, q), (cx, y, z), al, bev=.005)
        box((w - .1, .016, .24), (cx, y, .29), dk, bev=.002); box((.022, .05, .16), (cx + (w / 2 - .035) * (1 if i % 2 == 0 else -1), y - .012, 1.05), dk, bev=.006)
    # 유리에 붙은 종이
    for x, z, k, rr in ((-3.2, 1.55, 0, .02), (-2.75, 1.52, 2, -.02), (-2.28, 1.58, 3, .03), (-3.22, .92, 5, -.03), (-2.72, .90, 7, .01), (-1.42, 1.60, 1, -.03), (-.92, 1.52, 4, .02), (-.42, 1.60, 6, -.01), (2.1, 1.56, 5, .02), (2.56, 1.60, 2, -.02), (3.0, 1.50, 0, .03)):
        i, j = k % 4, k // 4; card(.36, .50, (x, .012 if x < 0 or x > 1.7 else .02, z), label('notes', 'notes.png', .55, aged=.35), (0, rr, 0), (i / 4, 1 - (j + 1) / 2, (i + 1) / 4, 1 - j / 2), curl=.006, seed=k)
    # 옆벽 관
    y_ = metal('gas', '#d8a42e', .5, .45, 6); st = steel('st'); X = W / 2; gv = metal('pvc', '#b0b2aa', .3, .5, 2)
    tube([(-X - .05, .7, .2), (-X - .05, .7, 3.2)], .02, y_, 10); tube([(X - .22, -.06, .06), (X - .22, -.06, H1)], .045, gv, 14); [box((.13, .03, .035), (X - .22, -.03, z), st, bev=.004) for z in (.6, 1.6, 2.7)]; tube([(X - .22, -.06, .14), (X - .22, -.10, .06), (X - .22, -.20, .03)], .05, gv, 12, 4)


def munB():
    bw = brickw('bw2', seed=3); con = concrete('con', '#b8ac98', '#8d816d', 3); wf = metal('wf', '#dcdcd4', .12, .4, 2, .3, .3); gl = plastic('wg', '#2a3a44', .06, 3, .3); gl2 = plastic('wg2', '#c9c2ae', .16, 3, .3); st = steel('st')
    box((W, D, H - H1), (0, D / 2, (H + H1) / 2), bw, bev=0); box((W + .10, D + .10, .16), (0, D / 2, H1 + .02), con, bev=.015); box((W + .08, .10, .13), (0, -.02, 6.12), con, bev=.012)
    ph = .55
    for s, l in (((W + .16, .20, ph), (0, .02, H + ph / 2)), ((W + .16, .20, ph), (0, D - .02, H + ph / 2)), ((.20, D, ph), (W / 2 - .02, D / 2, H + ph / 2)), ((.20, D, ph), (-W / 2 + .02, D / 2, H + ph / 2))): box(s, l, bw, bev=.01)
    for s, l in (((W + .30, .32, .08), (0, .02, H + ph + .03)), ((W + .30, .32, .08), (0, D - .02, H + ph + .03)), ((.32, D, .08), (W / 2 - .02, D / 2, H + ph + .03)), ((.32, D, .08), (-W / 2 + .02, D / 2, H + ph + .03))): box(s, l, con, bev=.015)
    for z in (4.75, 7.45):
        for i, (x, w) in enumerate(((-2.6, 1.7), (0, 1.5), (2.6, 1.7))): win(x, 0, z, w, 1.35, wf, gl2 if (i + int(z)) % 3 == 0 else gl)
        for y in (1.8, 4.2): win(-W / 2, y, z, 1.1, 1.1, wf, gl, -1); win(W / 2, y, z, 1.1, 1.1, wf, gl, 1)
    # 창살, 에어컨, 화분
    for x in (-3.45, -3.2, -2.95, -2.7, -2.45, -2.2, -1.95, -1.75): tube([(x, -.13, 4.10), (x, -.13, 5.38)], .009, st, 6)
    for z in (4.12, 4.7, 5.36): tube([(-3.47, -.13, z), (-1.73, -.13, z)], .009, st, 6)
    ac = plastic('ac', '#dcd8ca', .5, 4, .8); box((.80, .30, .58), (2.45, -.30, 3.72), ac, bev=.02, seg=3); lathe([(0, .02), (.22, .02), (.235, .0), (.235, -.01), (0, -.01)], (2.30, -.455, 3.72), plastic('acd', '#4a4a46', .5), 40, (math.pi / 2, 0, 0)); [tube([(2.30 + math.cos(t) * .03, -.475, 3.72 + math.sin(t) * .03), (2.30 + math.cos(t) * .22, -.475, 3.72 + math.sin(t) * .22)], .004, ac, 5) for t in [i / 14 * TAU for i in range(14)]]; [box((.03, .36, .03), (2.45 + s * .3, -.2, 3.42), st, bev=.003) for s in (-1, 1)]
    tube([(2.8, -.20, 3.95), (3.1, -.06, 4.2), (3.12, -.05, 6.9)], .018, plastic('hs', '#e6e2d2', .6), 8, 4)
    y_ = metal('gas', '#d8a42e', .5, .45, 6); gv = metal('pvc', '#b0b2aa', .3, .5, 2); X = W / 2; tube([(X - .22, -.06, H1), (X - .22, -.06, H + .1)], .045, gv, 14); [box((.13, .03, .035), (X - .22, -.03, z), st, bev=.004) for z in (4, 5.4, 6.8, 8.2)]; tube([(-X - .05, .7, 3.2), (-X - .05, .7, 7), (-X - .05, 3.4, 7)], .02, y_, 10)
    pot = plastic('pot', '#a8583a', .7); lf = leaf(); [cyl(.09, .16, (x, -.10, 6.86), pot, r2=.07, n=20) for x in (2.1, 2.4, 2.75)]
    for x in (2.1, 2.4, 2.75):
        for i in range(26): a = R.random() * TAU; q = R.uniform(.05, .17); sheet(lambda u, v, a=a, q=q, x=x: Vector((x + math.cos(a) * q * v - math.sin(a) * (u - .5) * .035 * math.sin(v * 3.1), -.10 + math.sin(a) * q * v + math.cos(a) * (u - .5) * .035 * math.sin(v * 3.1), 6.94 + v * (1.25 - v * .5) * .22 + (a % .3) * .1)), 1, 4, lf)
    an = steel('ant'); tube([(-1.5, 2, H + .1), (-1.5, 2, H + 2.4)], .02, an, 8); [tube([(-1.5 + s * (.35 + i * .04), 2 - .5 + i * .2, H + 2.2), (-1.5 - s * (.35 + i * .04), 2 - .5 + i * .2, H + 2.2)], .008, an, 5) for i in range(6) for s in (1,)]; tube([(-1.5, 1.45, H + 2.2), (-1.5, 2.55, H + 2.2)], .010, an, 6)


def lamsign(n, file, w, h, loc, d=.16, both=False, rot=0):
    """플라스틱 판에 속에서 불 켜는 간판"""
    with rec() as r:
        m = label(n, file, .30, aged=.28, rim=0); fr = metal('sf', '#c9c6ba', .25, .45, 3, .4, .4); card(w, h, (0, -d / 2 - .004, 0), m, nu=30, nv=6)
        if both: card(w, h, (0, d / 2 + .004, 0), m, (0, 0, math.pi), nu=30, nv=6)
        box((w, d, h), (0, 0, 0), fr, bev=.004)
        for s in (-1, 1): box((w + .06, d + .03, .035), (0, 0, s * h / 2), fr, bev=.006); box((.035, d + .03, h + .03), (s * w / 2, 0, 0), fr, bev=.006)
    move(r.o, loc, (0, 0, rot))


def mun_sign():
    st = steel('st'); lamsign('sg', 'sign_mun.png', 6.4, .90, (-.2, -.16, 2.98)); lamsign('sg2', 'sign_mun2.png', .62, 2.5, (-3.72, -.55, 5.3), .16, True, math.pi / 2); [box((.04, .30, .04), (-3.72, -.13, z), st, bev=.004) for z in (4.5, 6.1)]
    w, d, zt, zb, n = 7.3, 1.45, 2.50, 2.10, 21; m = canvas('cv', '#ef7f9f', '#f7f0de', n, -w / 2, w, d); st2 = metal('pole', '#9aa19c', .5, .45, 5)

    def top(u, v): x = (u - .5) * w; q = u * 7; f = q - math.floor(q); s = math.sin(f * math.pi); return Vector((x, -.04 - v * d, zt + (zb - zt) * v - .04 * s ** 1.3 * math.sin(min(1, v * 1.05) * math.pi) ** .8 + .012 * mnoise.noise(Vector((x * 2.2, v * 3, 3)))))
    sheet(top, 160, 26, m, .006, uv=lambda u, v: (u, v * .9)); sheet(lambda u, v: (lambda p: Vector((p.x, p.y - .006 - .018 * math.sin(u * n * TAU) * v, p.z - v * (.13 + .05 * abs(math.sin(u * n * math.pi)) ** .6))))(top(u, 1)), 220, 6, m, .005, uv=lambda u, v: (u, .9 + v * .1))
    tube([(-w / 2, -d - .03, zb - .02), (w / 2, -d - .03, zb - .02)], .018, st2, 10)
    for x in (-w / 2 + .05, -w / 6, w / 6, w / 2 - .05): tube([(x, -.02, zt - .02), (x, -d - .02, zb - .02)], .012, st2, 8); tube([(x, -.02, 2.02), (x, -d * .72, zb + .06)], .010, st2, 8)


# ── 파는 물건 ──
PC = ['#e23a28', '#1f58c0', '#f7b51c', '#2a9a58', '#f0709a', '#7a48b8', '#1a9ab0', '#f08a1c', '#efe9da']
def pc(i): i %= len(PC); return bpy.data.materials.get('pc%d' % i) or plastic('pc%d' % i, PC[i], .4, i, .25)
def cell(k, c=4, r=4): return (k % c / c, 1 - (k // c + 1) / r, (k % c + 1) / c, 1 - k // c / r)
def tagm(): return bpy.data.materials.get('tt') or label('tt', 'toytags.png', .45, aged=.12)


def pack(x, y, z, k, a=0, s=1.0, seed=0):
    """머리표 접어 박은 비닐 봉지. 안에 색색 장난감"""
    with rec() as r:
        w, h = .13 * s, .17 * s; card(w + .006, .055 * s, (0, -.005, -.028 * s), tagm(), uv=cell(k % 16), nu=2, nv=2); c = pc(k * 5 + seed); c2 = pc(k * 3 + 1 + seed)
        sheet(lambda u, v: Vector(((u - .5) * w * (1 - .06 * math.sin(v * math.pi)), -.004 - .020 * s * math.sin(u * math.pi) ** .6 * math.sin(v * math.pi) ** .6 - .003 * mnoise.noise(Vector((u * 4 + k, v * 4, seed))), -.05 * s - v * h)), 10, 10, pc(8), .001)
        for i in range(4): ball((.020 * s, .012 * s, .020 * s), ((i % 2 - .5) * .055 * s, -.022 * s, (-.10 - i // 2 * .055) * s), c if i % 3 else c2, sub=2)
    move(r.o, (x, y, z), (R.uniform(-.05, .05), R.uniform(-.06, .06), a))


def goods(x, y, z, w, a, seed, hmax=.30, y2=0):
    """선반 한 칸에 상자, 공책, 통을 빽빽이. y는 앞면"""
    r_ = random.Random(seed); q = -w / 2
    with rec() as r:
        while q < w / 2 - .05:
            t = r_.random(); m = pc(r_.randrange(9))
            if t < .42: b = r_.uniform(.10, .24); h = r_.uniform(.10, hmax); b = min(b, w / 2 - q); box((b - .006, .20, h), (q + b / 2, .11, h / 2), m, (0, 0, r_.uniform(-.03, .03)), .003, 1); card(b * .86, min(h * .7, b * .6), (q + b / 2, .004, h * .52), tagm(), uv=cell(r_.randrange(16)), nu=1, nv=1)
            elif t < .72:
                b = .16; n = r_.randrange(4, 14); b = min(b, w / 2 - q); [box((b - .01, .21, .010), (q + b / 2 + r_.uniform(-.004, .004), .11, .006 + i * .0115), pc(i * 7 + seed), (0, 0, r_.uniform(-.05, .05)), .002, 1) for i in range(n)]
            elif t < .88: b = .10; cyl(.040, .11, (q + .05, .08, .055), m, n=16, bev=.003); [cyl(.004, .16, (q + .05 + r_.uniform(-.025, .025), .08 + r_.uniform(-.02, .02), .12), pc(i + seed), (r_.uniform(-.2, .2), r_.uniform(-.2, .2), 0), n=6, bev=.001) for i in range(9)]
            else: b = .17; ball(.075, (q + .085, .10, .075), m, sub=3)
            q += b + r_.uniform(.002, .014)
    move(r.o, (x, y, z), (0, 0, a))


def mun_in():
    wd = wood('sw', '#c39a68', '#8d6238', 'x', .5, .5); wz = wood('swz', '#c39a68', '#8d6238', 'z', .5, .5, None, 3)

    def shelf(x, y, w, a, seed, rows=(.12, .55, .95, 1.33, 1.70, 2.06)):
        with rec() as r:
            for i, z in enumerate(rows): box((w, .30, .025), (0, .15, z), wd, bev=.003); goods(0, .02, z + .013, w - .06, 0, seed * 10 + i, .28 if i < 5 else .42)
            for s in (-1, 1): box((.028, .31, 2.1), (s * w / 2, .155, 1.1), wz, bev=.003)
        move(r.o, (x, y, 0), (0, 0, a))
    for i in range(4): shelf(-2.8 + i * 1.86, 5.42, 1.82, 0, i + 1)
    for i in range(2): shelf(-3.45, 4.2 - i * 1.7, 1.66, math.pi / 2, i + 6); shelf(3.45, 4.2 - i * 1.7, 1.66, -math.pi / 2, i + 9)
    # 가운데 낮은 매대, 천장에 매단 봉지, 형광등
    for x, sd in ((-1.75, 20), (1.75, 23)):
        for i, (y, z) in enumerate(((1.0, .42), (1.3, .62), (1.6, .82))): box((2.3, .32, .03), (x, y + .15, z), wd, bev=.004); goods(x, y + .02, z + .015, 2.2, 0, sd + i, .13)
        for s in (-1, 1): box((.03, .96, .84), (x + s * 1.15, 1.48, .5), wz, bev=.004)
        box((2.3, .02, .32), (x, .99, .25), wd, bev=.003)
    k = 0
    for y in (1.1, 2.2, 3.3):
        tube([(-3.6, y, 2.62), (3.6, y, 2.62)], .008, steel('rl'), 6)
        for i in range(30): k += 1; pack(-3.45 + i * .236 + R.uniform(-.03, .03), y, 2.60 - (i * 7 % 3) * .03, k * 7 % 16, 0, 1.2, k)
    lg = glow('tube', '#eaf4ff'); [box((1.2, .05, .04), (x, y, 2.98), lg, bev=.01) for x in (-1.7, 1.7) for y in (1.9, 4.0)]


GL = []
def capsule(x, y, z, k, c1, c2, g=True):
    """뽑기 통 하나. 아래는 몸통이랑 손잡이, 위는 알이 든 투명 통"""
    a = plastic('cp' + c1[1:], c1, .3, 2, .5); b = plastic('cp' + c2[1:], c2, .3, 3, .5); st = shinyst(); dk = plastic('cdk', '#1c1a1a', .5); w = .295
    box((w, .28, .30), (x, y, z + .15), a, bev=.012, seg=3); box((w + .01, .29, .035), (x, y, z + .315), b, bev=.008); box((w + .01, .29, .03), (x, y, z + .635), b, bev=.008)
    for sx in (-1, 1):
        for sy in (-1, 1): box((.018, .018, .30), (x + sx * (w / 2 - .010), y + sy * .130, z + .48), b, bev=.004)
    f = y - .142; box((.15, .012, .15), (x - .04, f, z + .19), st, bev=.004); cyl(.052, .012, (x - .04, f - .010, z + .19), st, (math.pi / 2, 0, 0), n=32, bev=.003); box((.10, .022, .020), (x - .04, f - .024, z + .19), st, (0, .5, 0), .005); box((.006, .01, .028), (x + .055, f - .002, z + .235), dk, bev=.001)
    box((.085, .012, .085), (x + .085, f + .002, z + .075), dk, bev=.004); box((.095, .008, .012), (x + .085, f - .004, z + .125), b, bev=.002); card(.10, .06, (x - .07, f - .001, z + .06), tagm(), uv=cell(k), nu=1, nv=1)
    card(w - .05, .20, (x, y + .04, z + .50), label('cc', 'caps.png', .4, aged=.1), uv=(k % 4 / 4, 0, (k % 4 + 1) / 4, 1), nu=2, nv=2)
    r_ = random.Random(k); [ball(.0235, (x + r_.uniform(-.115, .115), y - r_.uniform(-.02, .105), z + .358 + (i // 9) * .034 + r_.uniform(0, .010)), pc(r_.randrange(8)), sub=2) for i in range(34)]
    GL.append((x, y - .139, z + .475, w - .02, .29))


def shinyst(): return bpy.data.materials.get('shs') or metal('shs', '#b9bdbe', .06, .22, 3, .2, .2)


def mun_out():
    cb = concrete('cbx', '#c09868', '#a07a4c', 4, .25); st = steel('st'); wd = wood('ow', '#b08a5a', '#7a5632', 'x', .6, .8)
    # 뽑기 통 2단 두 줄. 받침까지
    box((.68, .34, .14), (1.36 - .30, -.36, .07), plastic('cb0', '#24407a', .5), bev=.01)
    for i in range(2):
        for j in range(2): capsule(.91 + i * .305, -.36, .14 + j * .655, i + j * 2, ('#f2b81a', '#d42a22')[j], ('#d42a22', '#f2b81a')[j])
    # 왼쪽 비스듬한 매대: 과자랑 장난감 상자
    for i, (y, z) in enumerate(((-.74, .36), (-.50, .56), (-.26, .76))): box((2.7, .26, .02), (-2.05, y + .10, z), wd, (-.10, 0, 0), .004); goods(-2.05, y - .02, z + .012, 2.6, 0, 40 + i, .14); box((2.72, .014, .06), (-2.05, y - .03, z + .02), wd, bev=.003)
    for x in (-3.42, -2.05, -.68): box((.03, .70, .80), (x, -.40, .40), wd, bev=.004)
    # 줄에 매단 봉지, 공 그물, 훌라후프, 빗자루 말고 잠자리채
    tube([(-3.5, -1.02, 2.06), (3.5, -1.02, 2.06)], .008, st, 6); k = 0
    for i in range(27):
        x = -3.4 + i * .255
        if -.15 < x < 1.55: continue
        k += 1; pack(x, -1.02, 2.05, k * 5 % 16, 0, 1.25, k)
        if k % 2: pack(x + .02, -1.01, 1.80, k * 3 % 16, 0, 1.25, k + 40)
    net = plastic('net', '#d8402c', .6)
    with rec() as r:
        for i, (x, z, c) in enumerate(((0, 0, 0), (.13, -.17, 2), (-.12, -.19, 3), (.02, -.36, 1), (-.11, -.52, 4), (.12, -.55, 7))): ball(.105, (x, 0, z), pc(c), sub=4)
        for t in range(10): a = t / 10 * TAU; tube([(0, 0, .30), (math.cos(a) * .12, math.sin(a) * .11, .10), (math.cos(a + .5) * .245, math.sin(a + .5) * .13, -.25), (math.cos(a + 1) * .23, math.sin(a + 1) * .13, -.55), (0, 0, -.74)], .0028, net, 4, 5)
    move(r.o, (3.30, -1.0, 1.72))
    for i, c in enumerate((0, 1, 4)): tube([Vector((2.88 + i * .02 + math.cos(t) * .36, -.16 - i * .05 - .16 * (1 - math.sin(t)) * .5, .40 + math.sin(t) * .36)) for t in [q / 40 * TAU for q in range(41)]], .011, pc(c), 8, 0, False)
    # 종이 상자들: 공, 물총, 딱지
    def carton(x, y, w, d, h, a, fill, sd):
        with rec() as r:
            for s in (-1, 1): box((w, .008, h), (0, s * d / 2, h / 2), cb, bev=.001); box((.008, d, h), (s * w / 2, 0, h / 2), cb, bev=.001); box((.008, d * .98, h * .5), (s * (w / 2 + h * .2), 0, h * .86), cb, (0, s * 2.1, 0), .001)
            box((w, d, .01), (0, 0, .01), cb, bev=.001); q = random.Random(sd)
            for i in range(26):
                p = (q.uniform(-.42, .42) * w, q.uniform(-.40, .40) * d, h * .72 + q.uniform(0, .05))
                if fill == 'ball': ball(.045, p, pc(q.randrange(8)), sub=3)
                elif fill == 'gun': box((.13, .035, .05), p, pc(q.randrange(8)), (q.uniform(-.4, .4), q.uniform(-.4, .4), q.random() * TAU), .012, 3); box((.035, .03, .08), (p[0], p[1], p[2] - .02), pc(q.randrange(8)), (0, q.uniform(-.4, .4), q.random() * TAU), .008)
                else: box((.10, .14, .012), p, tagm(), (q.uniform(-.3, .3), q.uniform(-.3, .3), q.random() * TAU), .002)
        move(r.o, (x, y, 0), (0, 0, a))
    carton(1.98, -.62, .46, .36, .30, .08, 'ball', 3); carton(2.52, -.60, .42, .34, .26, -.10, 'gun', 5); carton(-.32, -.66, .36, .30, .22, .2, 'card', 7)
    gs = plastic('lid', '#9a9c98', .5); cyl(.17, .30, (3.70, -.36, .15), gs, n=28, r2=.19, bev=.01)   # 우산꽂이 겸 쓰레기통
    for i, c in enumerate((1, 3, 0)): tube([(3.66 + i * .04, -.36 + i * .03, .1), (3.60 + i * .09, -.38, .86), (3.60 + i * .09, -.42, .93), (3.60 + i * .09, -.47, .90)], .009, pc(c), 8, 4); lathe([(.008, .75), (.022, .60), (.028, .40), (.012, .18)], (3.655 + i * .045, -.365, 0), pc(c), 12)


def mun_glass():
    munA_glass = [((BAY[0] + BAY[1]) / 2, .04, 1.36, 1.68, 1.78), ((BAY[1] + BAY[2]) / 2, .09, 1.36, 1.68, 1.78), ((BAY[3] + BAY[4]) / 2, .09, 1.36, 1.68, 1.78), ((BAY[3] - .06 + BAY[4] - .14) / 2, .035, 1.36, 1.6, 1.78)]
    mun_out(); g = munA_glass + GL; [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]; import shop; return shop.glasses(g)


# ── 옆 건물 ──
def side(kind):
    L = kind == 'L'; w, h, X = (7.0, 6.2, -7.75) if L else (7.4, 9.2, 7.95)
    with rec() as r:
        bw = plaster('pl', '#d9cdb4', '#8a8478', .6, 1.0, 5, h) if L else brickw('bw3', '#7a3e30', '#5a2a24', '#8f8474', 8); con = concrete('con', '#b8ac98', '#8d816d', 3); al = alu('al2', '#c9c9c2' if L else '#4a4440', 6); wf = metal('wf', '#dcdcd4', .12, .4, 2, .3, .3); gl = plastic('wg', '#2a3a44', .06, 3, .3); st = steel('st')
        sh = box((w, D, h + .3), (0, D / 2, h / 2 - .15), bw, bev=0); cut(sh, [box((w - 1.2, .7, 2.4), (0, 0, 1.2), None, bev=0)]); box((w + .14, D + .1, .14), (0, D / 2, 3.12), con, bev=.015); box((w + .2, D + .2, .2), (0, D / 2, h + .1), con, bev=.02)
        n = 4; q = (w - 1.2) / n
        for i in range(n):
            x = -w / 2 + .6 + (i + .5) * q; box((q - .03, .02, 1.75), (x, .22, 1.42), gl, bev=0); box((q - .03, .03, .5), (x, .21, .28), al, bev=.004); [box((.055, .06, 2.3), (x + s * (q / 2 - .03), .2, 1.2), al, bev=.005) for s in (-1, 1)]; [box((q, .06, .06), (x, .2, z), al, bev=.005) for z in (.55, 2.32, .06)]
        for z in ([4.7] if L else [4.7, 7.5]): [win(x, 0, z, 1.6, 1.3, wf, gl) for x in (-w / 3.3, 0, w / 3.3)]
        for y in (1.8, 4.2): [win((1 if L else -1) * w / 2, y, z, 1.0, 1.0, wf, gl, 1 if L else -1) for z in ([4.7] if L else [4.7, 7.5])]
        if L:
            lamsign('sb', 'sign_bun.png', 5.6, .74, (0, -.14, 2.78)); m = canvas('cvb', '#d8442c', '#f7f0de', 15, 0, 5.8, 1.1); sheet(lambda u, v: Vector(((u - .5) * 5.8, -.05 - v * 1.1, 2.36 - v * .30 - .03 * math.sin((u * 6) % 1 * math.pi))), 90, 12, m, .006, uv=lambda u, v: (u, v * .9)); sheet(lambda u, v: Vector(((u - .5) * 5.8, -1.156, 2.06 - .03 * math.sin((u * 6) % 1 * math.pi) - v * (.10 + .04 * abs(math.sin(u * 15 * math.pi))))), 160, 4, m, .005, uv=lambda u, v: (u, .9 + v * .1))
            # 떡볶이 판이랑 어묵 통, 파란 플라스틱 의자
            al3 = shinyst(); box((1.7, .62, .74), (1.2, -.62, .37), al3, bev=.012); box((.62, .5, .05), (.80, -.62, .76), plastic('ttk', '#b8241a', .15), bev=.01); [cyl(.013, .09, (.80 + R.uniform(-.26, .26), -.62 + R.uniform(-.2, .2), .785), plastic('ttk2', '#e0583a', .2), (math.pi / 2, 0, R.random() * 3), n=8, bev=.004) for _ in range(44)]; box((.5, .5, .20), (1.55, -.62, .84), al3, bev=.01); [cyl(.004, .3, (1.55 + R.uniform(-.2, .2), -.62 + R.uniform(-.2, .2), 1.0), wood('sk', '#d8b880', '#b08a50', 'z'), (R.uniform(-.2, .2), R.uniform(-.2, .2), 0), n=6, bev=.001) for _ in range(16)]
            bl = plastic('bl', '#2a62b8', .5)
            for x, y in ((-1.4, -.8), (-.8, -.65), (-2.0, -.6)): cyl(.15, .03, (x, y, .44), bl, n=24, bev=.01); [tube([(x + a * .09, y + b * .09, .44), (x + a * .15, y + b * .15, 0)], .016, bl, 8) for a in (-1, 1) for b in (-1, 1)]
        else:
            lamsign('sp', 'sign_pia.png', 4.6, .66, (.6, -.14, 3.62)); box((w - 1.1, .02, 1.6), (0, .17, 1.45), metal('shut', '#c2c6c2', .25, .5, 2, .6, .4), bev=0)
            for i in range(20): box((w - 1.2, .02, .012), (0, .155, .7 + i * .08), al, bev=.003, seg=1)
            box((.9, .5, .32), (-2.2, -.42, .16), concrete('cbx', '#c09868', '#a07a4c', 4, .25), (0, 0, .1), .008); box((.6, .45, .30), (-2.1, -.42, .47), bpy.data.materials['cbx'], (0, 0, -.12), .008)
    move(r.o, (X, 0, 0))


# ── 건너편 학교 ── 담, 문기둥, 나무 뒤로 학교 건물
def munS():
    y0 = -11.6; pl = plaster('sw', '#e9dfc4', '#6fa58a', .62, 1.0, 4, 1.5); con = concrete('con', '#b8ac98', '#8d816d', 3); gr = metal('gf', '#2f7a52', .4, .5, 2); G = 3.6
    for x0, x1 in ((-20, -G), (G, 20)):
        box((x1 - x0, .22, 1.25), ((x0 + x1) / 2, y0, .60), pl, bev=.01); box((x1 - x0 + .04, .30, .08), ((x0 + x1) / 2, y0, 1.26), con, bev=.012)
        for i in range(int((x1 - x0) / 2) + 1): tube([(x0 + i * 2, y0, 1.25), (x0 + i * 2, y0, 2.15)], .028, gr, 8)
        for z in (1.40, 2.12): tube([(x0, y0, z), (x1, y0, z)], .018, gr, 6)
        for i in range(int((x1 - x0) / .125)): tube([(x0 + i * .125, y0, 1.40), (x0 + i * .125, y0, 2.12)], .007, gr, 4)
    for s in (-1, 1): box((.75, .75, 2.5), (s * (G + .1), y0, 1.25), brickw('gb', seed=6), bev=.01); box((.92, .92, .14), (s * (G + .1), y0, 2.55), con, bev=.02); ball(.15, (s * (G + .1), y0, 2.74), plastic('gl0', '#efe9d2', .3))
    m = label('gate', 'gate.png', .3, aged=.2); card(.30, 1.35, (-G - .1, y0 + .385, 1.45), m, (0, 0, math.pi), nu=2, nv=2)
    # 학교 건물. 4층, 크림색에 창이 줄줄이
    X0, X1, Y, HH = -19, 13, -34, 13.6; b = plaster('sb', '#ecdfc0', '#c9785a', 3.4, .8, 9, HH); wf = metal('wf', '#dcdcd4', .12, .4, 2, .3, .3); gl = plastic('wg', '#3a5262', .08, 3, .3); box((X1 - X0, 8, HH), ((X0 + X1) / 2, Y - 4, HH / 2 - .2), b, bev=0); box((X1 - X0 + .4, 8.4, .35), ((X0 + X1) / 2, Y - 4, HH), con, bev=.03)
    for f in range(4):
        z = 1.9 + f * 3.3; box((X1 - X0, .3, .18), ((X0 + X1) / 2, Y + .1, z + 1.55), con, bev=.01)
        for i in range(12):
            x = X0 + 1.4 + i * 2.65
            if f == 0 and i in (5, 6): continue
            box((2.2, .05, 1.8), (x, Y + .02, z), gl, bev=0); [box((.06, .1, 1.85), (x + q * 1.1, Y + .05, z), wf, bev=0) for q in (-1, -.5, 0, .5, 1)]; [box((2.25, .1, .06), (x, Y + .05, z + q), wf, bev=0) for q in (-.9, .3, .9)]
    box((6, 3, .3), (-3.2, Y + 1.5, 3.2), con, bev=.02); [box((.4, .4, 3.2), (-3.2 + s * 2.6, Y + 2.7, 1.6), con, bev=.02) for s in (-1, 1)]; cl = label('clk', 'clock.png', .3, aged=.05); card(1.5, 1.5, (-3.2, Y + .16, 12.3), cl, (0, 0, math.pi), nu=1, nv=1)
    gd = ground.concrete('yard', '#c8ad84', '#b0946a', 5, .5); obj('yard', [(-24, y0, -.12), (24, y0, -.12), (24, Y, -.12), (-24, Y, -.12)], [(3, 2, 1, 0)], gd, False)
    # 축구 골대, 국기 게양대
    wh = metal('wh', '#e4e4de', .3, .4, 7); [tube([(x, -24, -.1), (x, -24, 2.2)], .05, wh, 8) for x in (8, 12)]; tube([(8, -24, 2.2), (12, -24, 2.2)], .05, wh, 8); [tube([(-9 + i * 1.2, -29, -.1), (-9 + i * 1.2, -29, 8)], .04, wh, 8) for i in range(3)]


def mtree():
    """느티나무 한 그루. 잎은 낱장으로"""
    bk = wood('bark', '#7a6a56', '#4a3c2e', 'z', .9, 1.2); lf = [leaf('l1', '#3f7030', '#7ca044'), leaf('l2', '#56863a', '#a0be58')]; r_ = random.Random(6); tips = []

    def limb(p, d, L, r, n):
        q = [p]
        for i in range(4): d = (d + Vector((r_.uniform(-.22, .22), r_.uniform(-.22, .22), r_.uniform(-.02, .16)))).normalized(); q.append(q[-1] + d * L / 4)
        tube(q, lambda t: r * (1 - .45 * t), bk, 10 if r > .06 else 6, 3)
        if n == 0: tips.append(q[-1]); return
        for i in range(3): a = r_.random() * TAU + i * 2.1; limb(q[-1] if i else q[-2], (d * .8 + Vector((math.cos(a), math.sin(a), .35)) * .75).normalized(), L * r_.uniform(.62, .78), r * .52, n - 1)
    limb(Vector((0, 0, -.15)), Vector((.03, 0, 1)), 2.3, .17, 3)
    for k in range(2):
        vs, fs = [], []
        for t in tips:
            for _ in range(120):
                d = Vector((r_.gauss(0, 1), r_.gauss(0, 1), r_.gauss(0, .75))).normalized() * r_.uniform(.25, 1.15); c = t + d; n = (d.normalized() + Vector((r_.uniform(-.7, .7), r_.uniform(-.7, .7), r_.uniform(-.2, .9)))).normalized(); u = n.cross(Vector((r_.uniform(-1, 1), r_.uniform(-1, 1), r_.uniform(-1, 1)))).normalized(); v = n.cross(u); s = r_.uniform(.055, .10); i = len(vs); vs += [c - u * s * 1.5, c + v * s * .7 - u * s * .2, c + u * s * 1.5, c - v * s * .7 - u * s * .2]; fs.append((i, i + 1, i + 2, i + 3))
        obj('lv%d' % k, vs, fs, lf[k], False)


# ── 바닥 ──
def road():
    g = Graph('mroad'); x, y, z = g.xyz(); big = g.noise(.4, 5, .6); f = g.cell(95); fine = g.noise(70, 4, .75); col = g.mix('#56534e', '#3e3b38', big); col = g.mix(col, '#88827a', g.step(f, .34, .12) * .55); ck = g.cracks(.5, .012, .46, .56, .5, 2); col = g.mix(col, '#1a1714', ck * .85); pt = g.step(g.cell(.22, v=g.warp(.5, 1.0)), .22, .21); col = g.mix(col, '#33302e', pt * .7)
    worn = g.step(g.noise(9, 6, .7), .38, .54); ab = lambda a, w: g.step(g.math('ABSOLUTE', y - a), w, w - .008); ye = g.mx(ab(CURB - .42, .065), ab(-10.9, .065)); col = g.mix(col, '#e0a824', ye * worn * .9)
    zb = g.step(g.math('ABSOLUTE', x + .0), 1.9, 1.89) * g.step(g.math('ABSOLUTE', y + 8.0), 2.55, 2.54) * g.step(g.math('ABSOLUTE', g.math('FRACT', (y + 10.55) / .85) - .5), .27, .26); col = g.mix(col, '#e4e0d4', zb * worn * .9)
    return g.done(col, .82 + fine * .1, 0, g.step(f, .4, .1) * .6 + fine * .3 - ck + pt * .4 + zb * worn * .4, .010, 0)


def walk():
    """보도블록. 회색이랑 붉은색이 섞인 네모. 닳고 껌 자국 있고 틈에 풀"""
    g = Graph('mwalk'); x, y, z = g.xyz(); w = g.warp(.006, 5); b = g.n('TexBrick', offset=.5, squash=1.0); g.put(w, b.inputs['Vector']); b.inputs['Scale'].default_value = 1.0
    for k, v in (('Mortar Size', .0042), ('Mortar Smooth', .25), ('Brick Width', .20), ('Row Height', .10), ('Bias', 0)): b.inputs[k].default_value = v
    b.inputs['Color1'].default_value = (0, 0, 0, 1); b.inputs['Color2'].default_value = (1, 1, 1, 1); b.inputs['Mortar'].default_value = (.5, .5, .5, 1); r, _, _ = g.xyz(S(g, b.outputs[0])); m = S(g, b.outputs[1]); mid = g.noise(2.2, 6, .65); fine = g.noise(60, 5, .75); big = g.noise(.6, 5, .6)
    red = g.step(g.math('ABSOLUTE', g.math('FRACT', y / 1.2) - .5), .34, .335); col = g.mix(g.mix('#a7a196', '#8b857a', r), g.mix('#b0705a', '#935645', r), 1 - red); col = g.mix(col, '#c9c2b2', g.step(mid, .5, .72) * .35); col = g.mix(col, '#5a5348', g.step(fine, .56, .74) * .35)
    st = g.step(g.noise(.8, 7, .66, v=g.warp(.5, 1.2)), .5, .68); col = g.mix(col, '#5a5044', st * .40); mo = g.mix('#4a4238', '#5a662e', g.step(g.noise(2.6, 4), .48, .6)); col = g.mix(col, mo, m * .9); gum = g.step(g.cell(1.7), .075, .06); col = g.mix(col, '#35312c', gum * .7); ck = g.cracks(2.0, .010, .60, .68, .3, 5); col = g.mix(col, '#2b2219', ck * .8)
    return g.done(col, .84 + fine * .1, 0, (1 - m) * 1.0 + r * .35 + fine * .2 + mid * .15 - ck * .6, .007, 0)


def mcurb():
    c = concrete('curb', '#c0b8a8', '#94897a', 4, 1.2); x = -20
    while x < 20:
        for y, s in ((CURB, 1), (-11.2, -1)): box((.98, .16, .24), (x + .5, y + R.uniform(-.005, .005), -.105 + R.uniform(-.005, .005)), c, (R.uniform(-.02, .02), 0, R.uniform(-.008, .008)), bev=.018, seg=2)
        x += 1
    m = metal('hole', '#5a5650', .9, .6, 3); [box((.03, .30, .03), (-2.9 + i * .06, CURB - .26, -.128), m, bev=.004) for i in range(9)]; [box((.6, .03, .03), (-2.66, CURB - .26 + s * .16, -.126), m, bev=.004) for s in (-1, 1)]
    lf = [leaf('g1', '#55742e', '#a3b04e'), leaf('g2', '#4a6a30', '#86a044')]
    for i in range(44):
        x, y = (R.uniform(-9, 9), CURB + .10) if i < 26 else (R.choice((-3.95, 4.05, -4.2, 4.2)) + R.uniform(-.06, .06), R.uniform(-.1, .06))
        for j in range(R.randrange(5, 12)):
            a = R.random() * TAU; L = R.uniform(.05, .15); wd = .004; b = R.uniform(.25, .9); px, py = x + R.gauss(0, .02), y + R.gauss(0, .012)
            sheet(lambda u, v, a=a, L=L, b=b, px=px, py=py: Vector((px + math.cos(a) * L * b * v * v - math.sin(a) * (u - .5) * 2 * wd * (1 - v * v * .95), py + math.sin(a) * L * b * v * v + math.cos(a) * (u - .5) * 2 * wd * (1 - v * v * .95), L * v * (1 - .25 * b * v) - .004)), 2, 4, lf[j % 2])


FLAT = {'munW1': (-4.2, 4.2, CURB, .2, 0, 4096, 2048, walk), 'munW2': (-15, -4.2, CURB, .2, 0, 2048, 1024, walk), 'munW3': (4.2, 15, CURB, .2, 0, 2048, 1024, walk), 'munRd': (-15, 15, -11.2, CURB, -.14, 4096, 1024, road)}

if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); R.seed(3)
    if what in FLAT:
        x0, x1, y0, y1, z, w, h, f = FLAT[what]; o = ground.flat(x0, x1, y0, y1, z, f(), what, .12, .004); c = Vector(((x0 + x1) / 2, (y0 + y1) / 2, z))
        if prev: preview(A[-1], tuple(c + Vector((-1, -4, 2.6))), tuple(c), 44, (1000, 600), 20)
        else: ground.bake_flat(o, what, w, h, 8); one_material(o, what); export(what, [o])
    elif what == 'mun_glass': g = join('mun_glass', mun_glass()); export('mun_glass', [g])
    else:
        {'munL': lambda: side('L'), 'munR': lambda: side('R')}.get(what, globals().get(what))(); o = join(what); soft(o)
        cam = {'munA': ((-2.5, -5, 2.0), (0, 0, 1.3), 56), 'munB': ((-6, -12, 7), (0, 0, 6), 46), 'mun_sign': ((-4, -7, 2.2), (-.5, 0, 3.4), 50), 'mun_in': ((.6, -1.8, 1.6), (0, 4, 1.3), 74), 'mun_out': ((-.6, -4.4, 1.7), (.2, -.3, .95), 66), 'munL': ((-6, -9, 2.5), (-7.7, 0, 2.6), 50), 'munR': ((6, -10, 2.5), (7.9, 0, 3.6), 52), 'munS': ((2, 1, 2.6), (-2, -20, 3.5), 56), 'mtree': ((0, -13, 2.5), (0, 0, 3.6), 44), 'mcurb': ((-4, -8, 1.6), (-2, -4.4, 0), 40)}[what]
        if prev:
            if what in ('munA', 'mun_in'): [setattr(l.data, 'energy', 120) for l in [bpy.data.objects.new('p', bpy.data.lights.new('p', 'POINT'))] if not bpy.context.collection.objects.link(l) and not setattr(l, 'location', (0, 2.5, 2.7))]
            preview(A[-1], *cam, (1100, 720), 20, sun=(-.55, -.7, .8), power=3)
        else: bake(o, what, {'mtree': 1024, 'mcurb': 1024}.get(what, 4096), 8, floor=what in ('munA', 'mun_out', 'munL', 'munR')); one_material(o, what); export(what, [o])
