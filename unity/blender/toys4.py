# 승부차기(cha): 가죽 축구공, 운동화 신은 내 다리, 골대로 세운 책가방 둘
# 미리 보기: PV=폴더 ./run.sh toys4.py cha   뽑기: ./run.sh toys4.py cha
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys import *


def dusty(name, c, rough=.7, weave=0, low=0, k=.5):
    """운동장 흙이 묻은 것. weave는 천 짜임, low는 바닥에서 흙이 올라온 높이"""
    g = Graph(name); mid = g.noise(14, 4); fine = g.noise(160, 3); col = g.mix(c, g.mix(c, '#ffffff', .22), g.step(mid, .45, .75) * .4); col = g.mix(col, g.mix(c, '#000000', .35), g.step(fine, .52, .72) * .25)
    d = g.step(g.noise(9, 5, .65), .50, .70) * k
    if low: d = g.sat(d + g.step(g.xyz()[2] + (mid - .5) * low, low, 0) * .7)
    col = g.mix(col, '#a58a63', d * .7); col = g.mix(col, '#33291f', g.step(g.dirt(.02), .35, .95) * .5); h = mid * .1 + fine * .1
    if weave: h = h + g.cell(weave, rand=.1) * .35
    return g.done(col, rough + d * .15, 0, h, .0010, .0012)


def soccer():
    ph = (1 + 5 ** .5) / 2; P5 = [Vector(v).normalized() for a in (1, -1) for b in (ph, -ph) for v in ((0, a, b), (a, b, 0), (b, 0, a))]
    P6 = [Vector(v).normalized() for v in [(a, b, c) for a in (1, -1) for b in (1, -1) for c in (1, -1)] + [w for a in (1, -1) for b in (1, -1) for w in ((0, a * ph, b / ph), (a * ph, b / ph, 0), (a / ph, 0, b * ph))]]
    # 정이십면체 꼭짓점이랑 정십이면체 꼭짓점이 서로 마주 보게 놓임
    N = [(n / 2.3274, 0) for n in P5] + [(n / 2.2673, 1) for n in P6]
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=7, radius=1); vs = [v.co.normalized() for v in bm.verts]; out = []
    for d in vs: q = sorted((d.dot(n) for n, _ in N), reverse=True); e = (q[0] - q[1]) / q[0]; out.append(d * (.105 - .0021 * math.exp(-(e / .012) ** 2) + .0006 * min(1, e / .12)))
    fs = [[v.index for v in f.verts] for f in bm.faces]; bm.free(); W = dusty('bw', '#eeeae0', .42, 0, 0, .75); B = dusty('bb', '#17171b', .40, 0, 0, .55); o = obj('ball', out, fs, W); o.data.materials.append(B)
    for f in o.data.polygons: c = f.center.normalized(); f.material_index = 1 if max(N, key=lambda n: c.dot(n[0]))[1] == 0 else 0
    dm = o.modifiers.new('d', 'DECIMATE'); dm.ratio = .16; dm.delimit = {'MATERIAL'}; apply(o); part('ball', [o], (0, 0, 0), (0, 0, .3))


def leg():
    """발끝이 -y. 발목이 원점 위 .075"""
    wh = dusty('sw', '#e9e6de', .55, 0, .03, .45); bl = dusty('sb', '#2456a8', .5, 0, .03, .35); so = dusty('ss', '#d8d2c2', .8, 0, 0, .8); lc = dusty('sl', '#f4f2ea', .8, 900, 0, .2); sk = dusty('sk', '#dba27c', .6, 0, 0, .12); ck = dusty('sc', '#f1eee6', .9, 700, 0, .25); nv = dusty('sn', '#28334f', .9, 800, 0, .15)
    def out(a, s=1.0): c, d = math.cos(a), math.sin(a); return Vector((c * (.037 - .006 * d) * s + .004 * max(0, -d), d * .095 * s - .030 - .004, 0))
    def body(u, v):      # 겉감. 앞은 낮고 뒤는 발목까지 올라감
        a = u * TAU; d = math.sin(a); top = .046 + .036 * (d * .5 + .5) ** 1.3; r = 1 - .16 * v ** 2.4; p = out(a, r); y = p.y + (.012 * v ** 3 if d < 0 else -.016 * v ** 3); t = min(1, v); q = 1 - .46 * v ** 5
        return Vector((p.x * q, y, .020 + (top - .020) * t))
    def roof(u, v):      # 발등
        y = -.118 + v * .100; w = (.030 - .010 * v) * math.sin(min(1, v * 5 + .25) * math.pi / 2); a = (u - .5) * math.pi; h = .030 + .046 * v ** .9 * 1.05; return Vector((math.sin(a) * w * 1.12, y, h * .6 + math.cos(a) * h * .52))
    with rec() as r:
        for z0, z1, m in ((0, .012, so), (.012, .024, wh)):
            pr = [(0, z0), (1.0, z0), (1.05, z0 + .003), (1.05, z1 - .002), (1.02, z1), (0, z1)]; sheet(lambda u, v, pr=pr: (lambda i, f: out(u * TAU, pr[i][0] + (pr[i + 1][0] - pr[i][0]) * f) + Vector((0, 0, pr[i][1] + (pr[i + 1][1] - pr[i][1]) * f)))(min(4, int(v * 5)), v * 5 - min(4, int(v * 5))), 64, 20, m)
        sheet(body, 72, 20, wh); sheet(roof, 24, 24, wh); ball((.034, .034, .020), (0, -.098, .024), wh, sub=4)
        for s in (1, -1):
            for i in range(2): tube([Vector((s * (.0375 - .002 * t), -.052 + i * .026 + t * .018, .024 + t * .034)) for t in [j / 6 for j in range(7)]], .0042, bl, 8, flat=.5)
        for i in range(5): y = -.086 + i * .014; h = .050 + i * .0076; tube([Vector((math.sin(a) * .020, y + abs(a) * .004, h - .002 + math.cos(a) * .010 - .006)) for a in [-1.2 + j * .3 for j in range(9)]], .0024, lc, 8, 1)
        for s in (1, -1): tube([Vector((0, -.024, .088)), Vector((s * .014, -.030, .097)), Vector((s * .025, -.036, .087)), Vector((s * .012, -.030, .084)), Vector((0, -.024, .088))], .0019, lc, 8, 2); tube([Vector((0, -.024, .088)), Vector((s * .012, -.044, .083)), Vector((s * .026, -.052, .068))], .0019, lc, 8, 2)
        lathe([(0, .050), (.033, .052), (.034, .070), (.032, .090), (0, .092)], (0, .012, 0), ck, 40)
    part('shoe', r.o, (0, 0, 0), (0, 0, 0))
    with rec() as r:      # 정강이. 발목에서 무릎까지 .30
        lathe([(.0310, -.02), (.0312, .010), (.0330, .040), (.0352, .070), (.0362, .082), (.0350, .086), (.0330, .087)], (0, 0, 0), ck, 44); [lathe([(.0352, z), (.0366, z + .003), (.0366, z + .007), (.0355, z + .010)], (0, 0, 0), bl, 44) for z in (.058,)]
        sheet(lambda u, v: (lambda a, z, w: Vector((math.cos(a) * w * .96, math.sin(a) * w * (1.02 + .10 * math.sin(v * math.pi) * (math.sin(a) > 0)) + .006 * math.sin(v * math.pi), z)))(u * TAU, .080 + v * .235, .0325 + .0145 * math.sin(min(1, v * 1.25) * math.pi * .72) + .004 * v), 44, 30, sk); ball((.0420, .0430, .0440), (0, -.003, .303), sk, sub=4)
    part('shin', r.o, (0, 0, 0), (.25, 0, .03))
    with rec() as r:      # 허벅지. 무릎에서 위로 .34
        sheet(lambda u, v: (lambda a, w: Vector((math.cos(a) * w, math.sin(a) * w, v * .20)))(u * TAU, .0415 + .012 * v), 44, 12, sk); sheet(lambda u, v: (lambda a, w: Vector((math.cos(a) * w, math.sin(a) * w, .075 + v * .30)))(u * TAU, .064 + .014 * v + .0025 * math.sin(u * TAU * 5 + v * 4) * (1 - v * .5)), 72, 24, nv, .003)
    part('thigh', r.o, (0, 0, 0), (.5, 0, 0))


def bag(k, c, c2):
    """책가방. 앞이 -y, 바닥이 z=0. 위가 둥글고 앞주머니가 하나. 상표 자리는 비워 둠"""
    a = dusty('g%d' % k, c, .85, 420, .07, .3); b = dusty('h%d' % k, c2, .85, 420, .07, .3); z = tiny('z%d' % k, '#22242a', .5); mt = shiny('m%d' % k, '#b9bec4', .3); rf = tiny('r%d' % k, '#dfe3e2', .2); st = dusty('t%d' % k, '#24262c', .9, 500, 0, .3)
    def shell(w, h, dp, y0, z0, sag, m, n=2.6):
        def f(u, v):
            t = u * TAU; ph = (v - .5) * math.pi; e = lambda q, p: math.copysign(abs(q) ** p, q); cx, cy, cz = e(math.cos(t), .55) * e(math.cos(ph), .42), e(math.sin(t), .55) * e(math.cos(ph), .42), e(math.sin(ph), .50)
            hz = (cz * .5 + .5); arch = 1 - .22 * max(0, hz - .62) ** 2 * 7 * abs(cx) ** 2; return Vector((cx * w / 2 * (1 - .10 * hz) * (1 + .02 * math.sin(hz * 14 + cx * 3)), y0 + cy * dp / 2 * (1 - .22 * hz) + sag * math.sin(hz * 9 + cx * 4) * .5, z0 + hz * h * arch))
        return sheet(f, 96, 64, m)
    with rec() as r:
        shell(.300, .365, .170, 0, 0, .006, a); shell(.235, .185, .075, -.080, .022, .006, b)
        def arc(w, h, y, z0, m, q, n=40): tube([Vector((math.copysign(abs(math.cos(t)) ** .5, math.cos(t)) * w / 2, y - .006 * math.sin(t), z0 + math.sin(t) ** .6 * h if math.sin(t) > 0 else z0)) for t in [i / n * math.pi for i in range(n + 1)]], q, m, 8, flat=.7)
        arc(.262, .215, -.0635, .135, z, .0042); arc(.196, .060, -.1130, .130, z, .0034)
        for x, zz, y in ((-.085, .330, -.071), (.060, .186, -.119)): box((.007, .004, .016), (x, y, zz), mt, (.2, 0, 0), bev=.001); tube([Vector((x, y - .003, zz - .008)), Vector((x + .003, y - .006, zz - .026)), Vector((x + .002, y - .004, zz - .040))], .0024, b, 8, 2)
        box((.190, .003, .016), (0, -.1165, .072), rf, (.03, 0, 0), bev=.001)
        tube([Vector((-.036, .012, .345)), Vector((-.030, .010, .385)), Vector((0, .008, .398)), Vector((.030, .010, .385)), Vector((.036, .012, .345))], .0070, st, 10, 3, flat=.6)
        for s in (1, -1): tube([Vector((s * .050, .060, .330)), Vector((s * .085, .125, .300)), Vector((s * .110, .155, .180)), Vector((s * .118, .120, .060)), Vector((s * .110, .070, .030))], .0160, b, 12, 3, flat=.32); tube([Vector((s * .110, .070, .030)), Vector((s * .150, .110, .006)), Vector((s * .175, .060, .004))], .0070, st, 8, 3, flat=.3)
        for s in (1, -1): sheet(lambda u, v, s=s: Vector((s * (.147 + .026 * math.sin(u * math.pi) * (.6 + .4 * v)), (u - .5) * .110, .030 + v * .110)), 20, 8, b, .003)
    part('bag%d' % k, r.o, (0, 0, 0), (-.5 - k * .5, 0, 0))


def cha(): soccer(); leg(); bag(0, '#2a4f9c', '#1b2c55'); bag(1, '#b5302c', '#2a2a30')


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    if prev: obj('g', [(-9, -9, -.0005), (9, -9, -.0005), (9, 9, -.0005), (-9, 9, -.0005)], [(0, 1, 2, 3)], wood('gw')); preview(A[-1], (.35, -1.7, .95), (-.25, 0, .16), 42, (1500, 800), 32, power=2.6)
    else: o = join(what, obs); soft(o, 42); bake(o, what, 2048, 14, floor=False); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
