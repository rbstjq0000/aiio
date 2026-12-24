# 바닥, 풀, 전깃줄, 양옆 가게, 뒤쪽 골목 배경
# 자리는 슈퍼 가운데 앞이 (0,0,0). 웹 좌표로는 x-23.25, y=-(z-49)
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from mats import *
import shop

R = random.Random(5)
JX = [-10.6, -8.3, -6.0, -3.6, -1.3, 1.1, 3.4, 5.8, 8.2, 10.5]; JY = [-2.05, 2.4, 4.9]   # 바닥 이음매


def flat(x0, x1, y0, y1, z, mat, name, step=.12, bump=.008):
    nx, ny = max(2, int((x1 - x0) / step)), max(2, int((y1 - y0) / step))
    f = lambda u, v: Vector((x0 + (x1 - x0) * u, y0 + (y1 - y0) * v, z + bump * mnoise.noise(Vector(((x0 + (x1 - x0) * u) * .7, (y0 + (y1 - y0) * v) * .7, 2)))))
    o = sheet(f, nx, ny, mat); l = o.data.uv_layers.new(name='atlas'); s = o.data.uv_layers['lab']
    for i, d in enumerate(s.data): l.data[i].uv = d.uv
    o.data.uv_layers.active = o.data.uv_layers['atlas']; o.data.uv_layers['atlas'].active_render = True; o.name = name; return o


def cement():
    g = Graph('cem'); x, y, z = g.xyz(); big = g.noise(.5, 4, .6); mid = g.noise(2.4, 6, .65); fine = g.noise(42, 5, .75); grit = g.noise(150, 3, .7)
    col = g.mix('#b7ab93', '#93866f', g.step(big, .36, .66)); col = g.mix(col, '#cfc4ab', g.step(mid, .54, .74) * .6); col = g.mix(col, '#7c705c', g.step(fine, .56, .74) * .32); col = g.mix(col, '#e2d8c0', g.step(grit, .62, .74) * .35)
    w = (g.noise(3, 3) - .5) * .03; dj = None
    for v, L in ((x, JX), (y, JY)):
        for a in L: d = g.math('ABSOLUTE', v - a + w); dj = d if dj is None else g.mn(dj, d)
    chip = g.noise(14, 4, .7); j = g.step(dj, .020 , .008); jw = g.step(dj + (chip - .5) * .06, .035, .012); halo = g.step(dj, .22, .0)
    col = g.mix(col, '#6a5d48', halo * .42 * mid * 1.6); col = g.mix(col, '#33291c', jw * .75); col = g.mix(col, '#4c5a2a', jw * g.step(g.noise(3.2, 4), .5, .62) * .8)
    ck = g.mx(g.cracks(.42, .0062, .46, .56, .55, 3), g.cracks(1.25, .010, .54, .62, .4, 8) * .8); col = g.mix(col, '#2b2219', g.sat(ck) * .85)
    # 덧바른 시멘트, 물때, 기름, 껌 자국
    pv = g.warp(.5, 1.3); pt = g.step(g.cell(.33, v=pv), .30, .285); col = g.mix(col, g.mix('#8f8a80', '#a7a196', fine), pt * .75); rim = g.step(g.math('ABSOLUTE', g.cell(.33, v=pv) - .292), .012, .0); col = g.mix(col, '#5a5040', rim * .5)
    st = g.step(g.noise(.9, 7, .66, v=g.warp(.6, 1.1)), .52, .68); col = g.mix(col, '#5f523e', st * .42); oil = g.step(g.cell(.55, v=g.sc((1, 1, 1), off=(4.2, 1.7, 0)), rand=.9), .13, .02); col = g.mix(col, '#2c261f', oil * .6)
    gum = g.step(g.cell(2.1, v=g.sc((1, 1, 1), off=(1, 3, 0))), .045, .032); col = g.mix(col, '#4a4338', gum * .8)
    wall = g.step(g.math('ABSOLUTE', x), 3.95, 3.70) * g.step(y, -.9, .05); col = g.mix(col, '#4f4431', wall * .55 * (mid + .5))
    dr = g.step(y, -3.4, -4.0); col = g.mix(col, '#5d5240', dr * .5)
    peb = g.step(g.cell(60), .2, .08) * g.step(g.noise(5, 4), .5, .62); wet = oil * .5
    h = mid * .25 + fine * .28 + grit * .10 - j * 2.2 - jw * .7 - g.sat(ck) * .9 + pt * .35 + peb * .3
    # 분필 낙서: 사방치기
    t, _ = g.image('chalk.png', g.vec((x - 3.5) / 3.0, (y + 3.75) / 1.55, 0)); ins = g.step(x, 3.5, 3.52) * g.step(x, 6.5, 6.48) * g.step(y, -3.75, -3.73) * g.step(y, -2.2, -2.22); tr, _, _ = g.xyz(t); col = g.mix(col, '#f2ece0', tr * ins * g.step(fine, .38, .56) * .78)
    return g.done(col, .88 + fine * .08 - wet - st * .06, 0, h, .014, 0)


def bricks():
    """보도블록. 어긋나게 놓이고 몇 장은 내려앉음"""
    g = Graph('walk'); x, y, z = g.xyz(); w = g.warp(.012, 5); b = g.n('TexBrick', offset=.5, squash=1.0); g.put(w, b.inputs['Vector']); b.inputs['Scale'].default_value = 1.0
    for k, v in (('Mortar Size', .008), ('Mortar Smooth', .25), ('Brick Width', .44), ('Row Height', .22), ('Bias', 0)): b.inputs[k].default_value = v
    b.inputs['Color1'].default_value = (0, 0, 0, 1); b.inputs['Color2'].default_value = (1, 1, 1, 1); b.inputs['Mortar'].default_value = (.5, .5, .5, 1); r, _, _ = g.xyz(S(g, b.outputs[0])); m = S(g, b.outputs[1])
    mid = g.noise(2.2, 6, .65); fine = g.noise(48, 5, .75); col = g.mix('#b98c63', '#93694a', r); col = g.mix(col, '#c9ab84', g.step(mid, .5, .72) * .5); col = g.mix(col, '#5f4a38', g.step(fine, .56, .74) * .4); col = g.mix(col, '#a39a8a', g.step(r, .82, .9) * .6)
    st = g.step(g.noise(.8, 7, .66, v=g.warp(.5, 1.2)), .5, .68); col = g.mix(col, '#4f4232', st * .45); mo = g.mix('#3a3024', '#55602e', g.step(g.noise(2.6, 4), .46, .6)); col = g.mix(col, mo, m * .9); ck = g.cracks(2.4, .016, .56, .64, .3, 5); col = g.mix(col, '#2b2219', ck * .8)
    dot = g.step(g.cell(9, rand=0), .16, .10); h = (1 - m) * 1.3 + r * .55 + fine * .2 + mid * .15 - ck * .8 + dot * .12
    return g.done(col, .84 + fine * .1, 0, h, .012, 0)


def asphalt():
    g = Graph('road'); x, y, z = g.xyz(); big = g.noise(.4, 5, .6); f = g.cell(95); fine = g.noise(70, 4, .75); col = g.mix('#4b4843', '#35322f', big); col = g.mix(col, '#7d776c', g.step(f, .34, .12) * .55); ck = g.cracks(.5, .012, .46, .56, .5, 2); col = g.mix(col, '#1a1714', ck * .85)
    pv = g.warp(.5, 1.0); pt = g.step(g.cell(.22, v=pv), .22, .21); col = g.mix(col, '#2a2826', pt * .8); du = g.step(y, -8.2, -7.0); col = g.mix(col, '#7f705a', du * .6 * (g.noise(3, 5) + .3))
    dash = g.step(g.math('ABSOLUTE', y + 11.2), .075, .068) * g.step(g.math('ABSOLUTE', g.math('FRACT', x / 4) - .5), .275, .272); worn = g.step(g.noise(9, 6, .7), .40, .56); col = g.mix(col, '#d8d0bc', dash * worn * .85)
    return g.done(col, .82 + fine * .1, 0, g.step(f, .4, .1) * .6 + fine * .3 - ck + pt * .4, .010, 0)


def curb():
    c = concrete('curb', '#b8ae9a', '#8a806c', 4, 1.2); x = -12
    while x < 12: w = .98; box((w, .16, .26), (x + .5, -7.0 + R.uniform(-.006, .006), -.115 + R.uniform(-.006, .006)), c, (R.uniform(-.02, .02), R.uniform(-.006, .006), R.uniform(-.01, .01)), bev=.018, seg=3); x += 1.0
    # 맨홀, 빗물받이
    m = metal('hole', '#5a5650', .9, .6, 3); lathe([(0, .004), (.30, .004), (.305, .012), (.33, .012), (.335, .004), (.36, .003), (.36, -.03)], (-6.6, -3.0, .006), m, 48)
    for i in range(7):
        for j in range(7):
            a, b = (i - 3) * .075, (j - 3) * .075
            if a * a + b * b < .26 ** 2: box((.045, .045, .008), (-6.6 + a, -3.0 + b, .014), m, (0, 0, .785), bev=.003, seg=1)
    for i in range(9): box((.03, .30, .03), (-1.9 + i * .06, -6.76, .0), m, bev=.004)
    box((.6, .03, .03), (-1.66, -6.60, .002), m, bev=.004); box((.6, .03, .03), (-1.66, -6.92, .002), m, bev=.004)


def grass():
    lf = [leaf('g1', '#55742e', '#a3b04e'), leaf('g2', '#4a6a30', '#86a044')]; fl = plastic('fl', '#f0c832', .6); n = 0

    def tuft(x, y, s=1.0, k=9):
        for i in range(k):
            a = R.random() * TAU; L = R.uniform(.05, .15) * s; w = R.uniform(.0025, .0055) * s ** .5; b = R.uniform(.25, .9); px, py = x + R.gauss(0, .018 * s), y + R.gauss(0, .010 * s); m = lf[R.randrange(2)]
            def f(u, v, a=a, L=L, w=w, b=b, px=px, py=py): r = L * b * v * v; k2 = (u - .5) * 2 * w * (1 - v ** 2 * .95); return Vector((px + math.cos(a) * r - math.sin(a) * k2, py + math.sin(a) * r + math.cos(a) * k2, L * v * (1 - .25 * b * v) - .004))
            sheet(f, 2, 5, m)
    for a in JX:
        for i in range(5):
            if R.random() < .62: tuft(a + R.uniform(-.01, .01), R.uniform(-3.95, -.2), R.uniform(.5, 1.15), R.randrange(5, 12))
    for i in range(24): tuft(R.uniform(-11, 11), JY[0] + R.uniform(-.01, .01), R.uniform(.4, 1.1), R.randrange(4, 11))
    for i in range(34): tuft(R.choice((-1, 1)) * R.uniform(1.4, 3.8), -.03, R.uniform(.7, 1.7), R.randrange(7, 15))
    for i in range(24): tuft(3.80 + R.uniform(0, .03), R.uniform(0, 4.8), R.uniform(.8, 1.9), R.randrange(8, 16))
    for i in range(30): tuft(R.uniform(-12, 12), -4.0 + R.uniform(-.015, .015), R.uniform(.4, 1.1), R.randrange(4, 10))
    for i in range(26): tuft(R.uniform(-12, 12), -6.90, R.uniform(.5, 1.3), R.randrange(5, 11))
    for i in range(9): tuft(-4.25 + math.cos(i) * .18, -5.2 + math.sin(i) * .18, R.uniform(.8, 1.5), 10)
    for x, y in ((3.88, .8), (3.86, 2.2), (-3.2, -.06), (3.1, -.05), (-4.4, -5.0), (5.8, -1.2)):   # 민들레
        h = R.uniform(.09, .15); tube([(x, y, 0), (x + .01, y, h * .6), (x + .018, y - .01, h)], .0018, lf[0], 5, 4)
        for i in range(14): a = i / 14 * TAU; q = Vector((x + .018, y - .01, h)); tube([q, q + Vector((math.cos(a) * .013, math.sin(a) * .013, .005))], lambda t: .0024 * (1 - t * .5), fl, 4)


def wires():
    b = plastic('wire', '#1c1a18', .55)

    def w(a, c, s, r=.0085): a, c = Vector(a), Vector(c); tube([a.lerp(c, t / 20) - Vector((0, 0, s * 4 * (t / 20) * (1 - t / 20))) for t in range(21)], r, b, 6)
    px, py = -4.25, -5.2
    for x in (-.9, -.4, .4, .9): w((px + x, py - .12, 5.81), (px + x - 14.0, py - .1, 5.75), .55); w((px + x, py - .12, 5.81), (px + x + 14.2, py - .1, 5.75), .62)
    for x in (-.65, .65): w((px + x, py - .12, 5.35), (px + x + 14.2, py - .1, 5.3), .75, .011); w((px + x, py - .12, 5.35), (px + x - 14, py - .1, 5.3), .7, .011)
    w((px + .4, py - .05, 5.3), (-3.3, -.1, 3.25), .35, .007); w((px + .5, py - .05, 5.25), (3.2, .1, 3.3), .55, .007); w((px - .5, py - .05, 5.3), (-8.0, .0, 3.2), .3, .007); w((px + .65, py - .05, 5.1), (6.5, .4, 3.1), .7, .007)
    w((px, py, 5.0), (px - 1.0, 9.0, 7.5), .6, .009)
    for q in range(2): tube([(-3.3 + math.cos(a) * .09, -.12, 3.12 + math.sin(a) * .11 + q * .012) for a in [i / 18 * TAU for i in range(19)]], .006, b, 5)


def neighbor(kind):
    """양옆 가게. 슈퍼보다 단순하게"""
    bar = kind == 'barber'; W, H = (6.0, 2.75) if bar else (5.5, 2.65); D = 4.8; SZ, SY = (2.54, -.22) if bar else (2.52, -.40); X = -8.25 if bar else 8.0
    with rec() as r:
        wl = plaster('nw', '#e8d5ae' if bar else '#d3c4a4', '#a34f36' if bar else '#7f5638', .74, 1.0, 12 if bar else 23, H); con = concrete('nc', seed=9); fr = wood('nf', '#a87848', '#6a4426', 'z', .55, 1.0, '#c06a48' if bar else None, 4); fx = wood('nx', '#a87848', '#6a4426', 'x', .55, 1.0, '#c06a48' if bar else None, 5); gl = plastic('ng', '#33424a', .08, 3, .6)
        sh = box((W, D, H + .2), (0, D / 2, H / 2 - .1), wl, bev=0); du, dw = (-1.5, .95) if bar else (-.75, 1.5); wu, ww, wa, wb = (.9, 2.4, .75, 1.95) if bar else (1.45, 1.3, .95, 1.85)
        cut(sh, [box((dw, .5, 2.05), (du, 0, 1.03), None, bev=0), box((ww, .5, wb - wa), (wu, 0, (wa + wb) / 2), None, bev=0)])
        for x, w, a, b, n in ((du, dw, .02, 2.05, 1 if bar else 2), (wu, ww, wa, wb, 3 if bar else 2)):
            box((w, .02, b - a), (x, .14, (a + b) / 2), gl, bev=0)
            for i in range(n + 1): box((.06, .1, b - a), (x - w / 2 + .03 + i * (w - .06) / n, .08, (a + b) / 2), fr, bev=.005)
            for zz in (a + .03, (a + b) / 2, b - .03): box((w, .09, .055), (x, .085, zz), fx, bev=.005)
        box((dw + .2, .4, .08), (du, -.12, .04), con, bev=.02); box((ww + .14, .18, .06), (wu, -.04, wa - .03), con, bev=.015)
        if bar:
            box((W + .3, D + .3, .16), (0, D / 2, H + .06), con, bev=.02)
            for s, l in (((W + .3, .15, .42), (0, -.075, H + .35)), ((W + .3, .15, .42), (0, D + .075, H + .35)), ((.15, D + .3, .42), (W / 2 + .075, D / 2, H + .35)), ((.15, D + .3, .42), (-W / 2 - .075, D / 2, H + .35))): box(s, l, con, bev=.022)
            cd = concrete('ncd', '#b98d58', '#94693c', 4, .3); box((.7, .5, .5), (1.7, 2.0, H + .4), cd, (0, 0, .2), bev=.01); box((.5, .45, .4), (2.3, 1.7, H + .35), cd, (0, 0, -.3), bev=.01); box((.45, .4, .35), (1.8, 2.0, H + .82), cd, (0, 0, .5), bev=.01)
            # 이발소 표시등
            st = steel('bst'); g = Graph('bp'); x, y, z = g.xyz(); a = g.math('ARCTAN2', y + .36, x - (X + 2.65)); q = g.math('FRACT', (a / TAU + z * 2.4)); c = g.mix('#f2ece0', '#c8302a', g.step(q, .30, .31) * g.step(q, .52, .51)); c = g.mix(c, '#2a5fae', g.step(q, .72, .73) * g.step(q, .94, .93)); bp = g.done(c, .12, 0, bev=0)
            cyl(.085, .72, (2.65, -.36, 1.45), bp, n=28); [cyl(.10, .09, (2.65, -.36, zz), st, n=28) for zz in (1.05, 1.85)]; ball((.09, .09, .06), (2.65, -.36, 1.9), st); box((.05, .36, .04), (2.65, -.18, 1.12), st); box((.05, .36, .04), (2.65, -.18, 1.8), st); tube([(2.65, -.36, 1.02), (2.65, -.36, .02)], .025, st)
        else:   # 슬레이트 지붕
            sl = metal('nsl', '#5f7f94', .7, .7, 6, 1, .7); rh = .75; md = D / 2; obj('gab', [(-W / 2, 0, H - .02), (-W / 2, D, H - .02), (-W / 2, md, H + rh), (W / 2, 0, H - .02), (W / 2, D, H - .02), (W / 2, md, H + rh)], [(0, 1, 2), (3, 5, 4)], wl, False)
            for s in (-1, 1): sheet(lambda u, v, s=s: Vector(((u - .5) * (W + .6), md + s * (1 - v) * (md + .34), H + .02 + v * (rh + .10) + .028 * math.sin(u * 34 * TAU))), 272, 8, sl, .012)
            tube([(-W / 2 - .3, md, H + rh + .13), (W / 2 + .3, md, H + rh + .13)], .06, sl, 12)
            sk = cl = concrete('sack', '#dccfae', '#b8a67e', 14, .6); rd = plastic('srd', '#b8382a', .7)
            for x, y, zz, a in ((-2.2, -.5, .13, .1), (-1.7, -.42, .13, -.2), (-1.95, -.46, .37, .05)): ball(1, (x, y, zz), cl, (0, 0, a), 5, lambda c: (lambda q: Vector((q[0] * .34 * (1 + .10 * abs(q[2])), q[1] * .22, q[2] * .125 - .02 * (1 - abs(q[0]))) ) * (1 + .07 * mnoise.noise(c * 3 + Vector((x * 9, 0, 0))) + .015 * mnoise.noise(c * 11)))([math.copysign(abs(t) ** .55, t) for t in c])); [ball((.035, .05, .04), (x + e * math.cos(a) * .36, y + e * math.sin(a) * .36, zz), cl, (0, 0, a)) for e in (-1, 1)]
        s = 1; m = canvas('ncv', '#3f78a8' if bar else '#6f9440', '#efe4c6', 11 if bar else 9, 0, 4.6 if bar else 3.6, 1.35); w, d, zt, zb = (4.6 if bar else 3.6), 1.35, 2.28 if bar else 2.2, 1.86 if bar else 1.78; n = 11 if bar else 9; cx = 0; st = metal('npo', '#8f9894', 1.0, .45, 5)

        def top(u, v): x = (u - .5) * w; y = -.03 - v * d; q = u * 4; f = q - math.floor(q); return Vector((cx + x, y, zt + (zb - zt) * v - .045 * math.sin(f * math.pi) ** 1.3 * math.sin(min(1, v * 1.05) * math.pi) ** .8 + .014 * mnoise.noise(Vector((x * 2.2, y * 2.6, 3)))))
        sheet(top, 80, 24, m, .008, uv=lambda u, v: (u, v * .9)); sheet(lambda u, v: (lambda p: Vector((p.x, p.y - .006 - .02 * math.sin(u * n * TAU) * v, p.z - v * (.12 + .05 * abs(math.sin(u * n * math.pi)) ** .6))))(top(u, 1)), 110, 6, m, .006, uv=lambda u, v: (u, .9 + v * .1))
        for x in (-w / 2 + .05, w / 2 - .05): tube([(x, -d + .02, 0), (x, -d + .02, zb - .02)], .022, st, 12); tube([(x, -.02, zt - .05), (x, -d, zb - .03)], .013, st, 8)
        tube([(-w / 2, -d, zb - .03), (w / 2, -d, zb - .03)], .016, st, 10)

        def paint(g, c): t, _ = g.image('sign_barber.png' if bar else 'sign_rice.png', g.uv('lab')); a, b, _ = g.xyz(t); return g.mix(g.mix(c, '#f0d8a0', g.sat(a - b)), '#fbf0d4', b)
        sg = metal('nsg', '#b8432c' if bar else '#7a5a30', .8, .4, 8, 1.4, .9, paint); card(3.6, .5, (0, SY - .01, SZ), sg, (.04, 0, 0), nu=60, nv=6); bk = metal('nsb', '#8a3524' if bar else '#5a4224', 1.1, .5, 3)
        for a, b in (((3.66, .05, .035), (0, SY, SZ + .265)), ((3.66, .05, .035), (0, SY, SZ - .265)), ((.035, .05, .55), (1.82, SY, SZ)), ((.035, .05, .55), (-1.82, SY, SZ))): box(a, b, bk, bev=.006)
    move(r.o, (X, 0, 0))


def backdrop():
    """웹 골목. 슈퍼 앞에서 새로 만든 것과 겹치는 데는 빼고, 때랑 그늘을 입혀서 멀리 깔아 둠"""
    bpy.ops.import_scene.gltf(filepath=os.path.join(HERE, '..', '..', 'port', 'alley88.glb')); ob = [o for o in bpy.data.objects if o.type == 'MESH']
    for o in ob: o.data.transform(o.matrix_world); o.matrix_world = Matrix.Identity(4); o.parent = None
    for o in [o for o in bpy.data.objects if o.type != 'MESH']: bpy.data.objects.remove(o)
    out = []
    for o in ob:
        if not o.data.color_attributes: bpy.data.objects.remove(o); continue
        o.data.transform(Matrix.Translation((-23.25, 49, 0))); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-4) if False else None
        dead = [f for f in bm.faces if (lambda c: (-11.8 < c.x < 11.2 and -8 < c.y < 5.05 and c.z < 7) or c.y < -7 and c.z < .5 or (abs(c.y + 5.2) < 1.2 and abs(c.x + 4.25) < 1.4) or (c.y < 5 and c.z < .02))(f.calc_center_median())]
        bmesh.ops.delete(bm, geom=dead, context='FACES'); bm.to_mesh(o.data); bm.free()
        if len(o.data.polygons) == 0: bpy.data.objects.remove(o); continue
        n = o.data.color_attributes[0].name; o.data.materials.clear(); g = Graph('bd'); a = g.n('VertexColor', layer_name=n) if hasattr(bpy.types, 'ShaderNodeVertexColor') else g.n('Attribute', attribute_name=n); c = S(g, a.outputs[0]); mid = g.noise(1.3, 6, .62); fine = g.noise(14, 5, .7); up = g.nor()[2]
        c = g.mix(c, g.mix(c, '#7a6a4c', .5, 'MULTIPLY'), g.step(mid, .42, .7) * .7); c = g.mix(c, g.mix(c, '#fff2d4', .4), g.step(fine, .55, .74) * .4); c = g.mix(c, '#43382a', g.drip(5, .35, .5, .76) * g.step(up, .5, .1) * .45); c = g.mix(c, '#2a2018', g.sat(g.cracks(.5, .012, .5, .58, .5, 2)) * .6); c = g.mix(c, '#2c2218', g.step(g.dirt(.6), .3, .9) * .55)
        o.data.materials.append(g.done(c, .85, 0, mid * .4 + fine * .3, .03, .0)); out.append(o)
    print('[kit] backdrop', sum(len(o.data.polygons) for o in out)); return out


def bush(name, a, b):
    """먼 나무. 잎 뭉치만 보이게"""
    g = Graph(name); n = g.noise(1.6, 6, .75); m = g.cell(2.2); up = g.nor()[2]; c = g.mix(a, b, g.step(n, .38, .62)); c = g.mix(c, '#2a3318', g.step(m, .30, .62) * .55); c = g.mix(c, '#efe0a0', g.step(up, .2, .95) * g.step(n, .5, .7) * .35)
    return g.done(c, .9, 0, n + (1 - m) * .8, .25, 0)


def town():
    """멀리 보이는 언덕 동네랑 산. 슈퍼 뒤를 빙 둘러쌈"""
    r = random.Random(11); cx, cy = 0, 6; hn = lambda x, y: mnoise.noise(Vector((x * .021, y * .021, 4)))

    def H(x, y): d = math.hypot(x - cx, y - cy); return -1 + 27 * (max(0, min(1, (d - 50) / 95)) ** 1.15) * (1 + .55 * hn(x, y)) + 5 * hn(x * 2.2, y * 2.2) * min(1, max(0, (d - 55) / 40))
    g = Graph('hill'); x, y, z = g.xyz(); n = g.noise(.09, 6, .65); f = g.noise(.8, 5, .7); c = g.mix('#5d6b38', '#8d8152', g.step(n, .42, .60)); c = g.mix(c, '#a39a86', g.step(g.noise(.16, 4), .56, .66) * .7); hill = g.done(g.mix(c, '#38431f', g.step(f, .5, .75) * .6), .9, 0, f, .5, 0)
    P0 = lambda d, a: (cx + math.sin(a) * d, cy + math.cos(a) * d)
    sheet(lambda u, v: (lambda q: Vector((q[0], q[1], H(*q))))(P0(50 + v * 130, (u - .5) * 3.9)), 150, 50, hill)
    # 산 두 겹
    for k, (d, hh, c0, c1, sd) in enumerate(((235, 58, '#4f5f52', '#6d7562', 2), (330, 104, '#5c6a78', '#7c8590', 9))):
        g = Graph('mt%d' % k); m = g.done(g.mix(c0, c1, g.step(g.noise(.05, 7, .7), .4, .62)), .95, 0, None, bev=0)
        def ridge(u, v, d=d, hh=hh, sd=sd):
            a = (u - .5) * 4.1; e = q = 0; amp, fr = 1, 1.3
            for _ in range(6): e += amp * (1 - abs(mnoise.noise(Vector((a * fr * 1.7, sd, sd * .3)))) * 1.9); q += amp; amp *= .5; fr *= 2.05
            t = 1 - v; X, Y = P0(d - 60 * v, a); return Vector((X, Y, -4 + hh * (.35 + .65 * e / q) * t ** 1.25 + 3 * mnoise.noise(Vector((X * .05, Y * .05, v * 3))) * t))
        sheet(ridge, 220, 12, m)
    wl = [plaster('tw%d' % i, a, b, .7, 1.2, i, 2.6) for i, (a, b) in enumerate((('#e6d6b2', '#8a6a4a'), ('#cfc6b4', '#8f887a'), ('#b9634a', '#8a4636'), ('#d8c9a0', '#5f7f74'), ('#e0c3ae', '#a8705a'), ('#bfc6bd', '#7d8a86')))]
    rf = [metal('tr%d' % i, c, .6, .3, i, 1.2, .5) for i, c in enumerate(('#4f7392', '#a8492f', '#6b6a68', '#8a4a34'))]; cn = concrete('tcn', '#b9ae9a', '#8a806e', 3, .8); lit = plastic('tl', '#ffd98a', .5); dk = plastic('td', '#39424a', .3); tk = [plastic('tk%d' % i, c, .4) for i, c in enumerate(('#e2ab2c', '#3f7fae'))]; lf = [bush('tf%d' % i, a, b) for i, (a, b) in enumerate((('#4c6a2c', '#8a9a44'), ('#b0702a', '#d8a040'), ('#3c5a30', '#6f8a40')))]
    done = []; n = 0
    while n < 330:
        d = 57 + 88 * r.random() ** 1.25; a = r.uniform(-1.75, 1.75); X, Y = P0(d, a)
        if any((X - p[0]) ** 2 + (Y - p[1]) ** 2 < 34 for p in done): continue
        done.append((X, Y)); n += 1; z = H(X, Y); w, dp, h = r.uniform(4.4, 7.6), r.uniform(4, 6), r.choice((2.7, 2.9, 3.0, 5.4)); t = -a + r.uniform(-.35, .35)
        with rec() as q:
            m = r.choice(wl); box((w, dp, h + 3), (0, 0, h / 2 - 1.5), m, bev=0)
            if r.random() < .55:
                rr = r.choice(rf); e = r.uniform(.8, 1.3); obj('g', [(-w / 2, -dp / 2, h), (-w / 2, dp / 2, h), (-w / 2, 0, h + e), (w / 2, -dp / 2, h), (w / 2, dp / 2, h), (w / 2, 0, h + e)], [(0, 1, 2), (3, 5, 4)], m, False)
                for s_ in (-1, 1): sl = math.hypot(dp / 2 + .3, e * (1 + .6 / dp)); box((w + .5, sl, .10), (0, s_ * (dp / 4 + .1), h + e / 2 + .02), rr, (-s_ * math.atan2(e, dp / 2), 0, 0), bev=0)
            else:
                for b, l in (((w + .2, .16, .5), (0, -dp / 2, h + .2)), ((w + .2, .16, .5), (0, dp / 2, h + .2)), ((.16, dp, .5), (w / 2, 0, h + .2)), ((.16, dp, .5), (-w / 2, 0, h + .2))): box(b, l, cn, bev=0)
                if r.random() < .6: cyl(.55, 1.1, (r.uniform(-1, 1), r.uniform(-1, 1), h + .75), r.choice(tk), n=10)
            for fl in range(1 if h < 4 else 2):
                k = r.randrange(2, 4)
                for i in range(k): box((.95, .06, .85), ((i + .5) / k * w - w / 2, -dp / 2 - .02, 1.5 + fl * 2.6), lit if r.random() < .34 else dk, bev=0)
        move(q.o, (X, Y, z), (0, 0, t))
    for i in range(210):
        d = 54 + 105 * r.random(); a = r.uniform(-1.8, 1.8); X, Y = P0(d, a); s_ = r.uniform(1.1, 2.5)
        if any((X - p[0]) ** 2 + (Y - p[1]) ** 2 < 16 for p in done): continue
        z = H(X, Y); m = r.choice(lf)
        for k in range(5): q = s_ * r.uniform(.55, .85); ball((q, q, q * .9), (X + r.uniform(-.6, .6) * s_, Y + r.uniform(-.6, .6) * s_, z + s_ * r.uniform(.7, 1.7)), m, (0, 0, r.random() * 6), 3, lambda c, k=i * 5 + k: c * (1 + .30 * mnoise.noise(c * 1.6 + Vector((k, 0, 0))) + .10 * mnoise.noise(c * 5 + Vector((0, k, 0)))))
    for i in range(16):   # 전봇대
        X, Y = P0(r.uniform(56, 105), r.uniform(-1.5, 1.5)); z = H(X, Y); cyl(.13, 8, (X, Y, z + 4), cn, n=8); box((1.6, .1, .1), (X, Y, z + 7.4), cn, bev=0)


def bake_flat(o, name, w, h, spp=12):
    """바닥은 네모난 그림에 그대로"""
    import kit; new = bpy.data.images.new
    s = bpy.context.scene; s.render.bake.margin = 4; folder = os.path.join(OUT, name); os.makedirs(folder, exist_ok=True); m = o.data.materials[0]; t = m.node_tree; bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    for kind, tag, sf, q in (('EMIT', '_e1', 'C', 93), ('EMIT', '_e2', 'M', 92), ('NORMAL', '_n', 'N', 95)):
        im = new(tag, w, h, alpha=False); im.colorspace_settings.name = 'sRGB' if sf == 'C' else 'Non-Color'; nd = t.nodes.new('ShaderNodeTexImage'); nd.image = im
        for x in t.nodes: x.select = False
        nd.select = True; t.nodes.active = nd; t.links.new(t.nodes[m['_b' if kind == 'NORMAL' else tag]].outputs[0], t.nodes[m['_o']].inputs[0]); s.cycles.samples = spp if kind == 'EMIT' else 6; s.cycles.use_denoising = False; bpy.ops.object.bake(type=kind); t.nodes.remove(nd)
        im.file_format = 'JPEG'; im.filepath_raw = os.path.join(folder, f'{name}_{sf}.jpg'); im.save(quality=q)


FLAT = {'cemA': (-8, 0, -4, .2, 0, 4096, 2048), 'cemB': (0, 8, -4, .2, 0, 4096, 2048), 'cemC': (-13, 13, .2, 9, 0, 2048, 1024), 'cemD': (-13, -8, -4, .2, 0, 1024, 1024), 'cemE': (8, 13, -4, .2, 0, 1024, 1024), 'walkA': (-13, 0, -7, -4, .0, 4096, 1024), 'walkB': (0, 13, -7, -4, .0, 4096, 1024), 'road': (-13, 13, -16, -7, -.14, 4096, 1024)}

if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); R.seed(3)
    if what in FLAT:
        x0, x1, y0, y1, z, w, h = FLAT[what]; m = (cement if what.startswith('cem') else bricks if what.startswith('walk') else asphalt)(); o = flat(x0, x1, y0, y1, z, m, what); c = Vector(((x0 + x1) / 2, (y0 + y1) / 2, z))
        if prev: preview(A[-1], tuple(c + Vector((-2, -5, 3.6))), tuple(c), 44, (1000, 600), 24)
        else: bake_flat(o, what, w, h); one_material(o, what); export(what, [o])
    else:
        r = {'barber': lambda: neighbor('barber'), 'rice': lambda: neighbor('rice')}.get(what) or globals()[what]; r(); o = join(what); soft(o)
        cam = {'barber': ((-11, -8, 4), (-8.2, 0, 1.4), 46), 'rice': ((4.5, -8, 4), (8, 0, 1.4), 46), 'town': ((3, -8, 9), (-6, 60, 10), 70), 'backdrop': ((-14, -16, 13), (2, 12, 2), 60), 'curb': ((-4, -10, 1.6), (-3, -6.6, 0), 40), 'grass': ((2.2, -2.4, .9), (3.4, .2, 0), 40)}.get(what, ((-6, -12, 4), (-2, -3, 3), 60))
        if prev: preview(A[-1], *cam, (1000, 600), 24)
        else: bake(o, what, {'backdrop': 4096, 'town': 4096, 'wires': 256, 'grass': 1024}.get(what, 2048), 10, floor=what in ('barber', 'rice')); one_material(o, what); export(what, [o])
