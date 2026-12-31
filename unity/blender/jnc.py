# 문방구 장난감 셋째 묶음(jnc). 중심 잡는 독수리(dsm)랑 받침(dsb), 탱탱볼(ttb0~3), 끈끈이 손(kks0, kks1)이랑 고리(kkg, kkg1), 뽑기 알(aal0, aal1), 기분 반지(gbr)
# 미리 보기: PV=폴더 [SHOT=ds,tt,kk,aa,gb] ./run.sh jnc.py jnc   뽑기: ./run.sh jnc.py jnc
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys import *
V = Vector; M_ = .001
# 굽는 동안 벌려 둘 자리(mm)
LIFT = {'dsm': (0, 0, 40), 'dsb': (0, 170, 60), 'ttb0': (-150, 120, 20), 'ttb1': (-150, 60, 20), 'ttb2': (-150, 0, 20), 'ttb3': (-150, -60, 20), 'kks0': (150, 90, 5), 'kks1': (150, 10, 5), 'kkg': (150, -50, 5), 'kkg1': (150, -100, 5), 'aal0': (-60, -160, 20), 'aal1': (30, -160, 40), 'gbr': (110, -170, 20)}


def put(name, objs):
    """mm로 짠 것을 미터로 줄여서 조각으로"""
    for o in objs: o.data.transform(Matrix.Scale(M_, 4))
    part(name, objs, (0, 0, 0), tuple(q * M_ for q in LIFT[name]))


def here(g, name, rot=(0, 0, 0), k=1.0):
    """조각 원점에서 잰 자리(mm). 벌려 둔 만큼 뺌"""
    v = g.sc((1000,) * 3, off=tuple(-q for q in LIFT[name])); m = g.n('Mapping'); g.put(v, m.inputs[0]); m.inputs['Rotation'].default_value = rot; m.inputs['Scale'].default_value = (k, k, k); return S(g, m.outputs[0])


def cr(P, t):
    """점들을 부드럽게 잇는 곡선. t는 0~1"""
    P = [V(p) for p in P]; x = max(0, min(1, t)) * (len(P) - 1); i = min(int(x), len(P) - 2); t = x - i; a, b, c, d = P[max(i - 1, 0)], P[i], P[i + 1], P[min(i + 2, len(P) - 1)]
    return .5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3)


def closed(o):
    bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free(); o.data.shade_smooth(); return o


def loft(rings, mat, cap=True, uvs=None):
    """둘레 점 묶음을 차례로 이은 통"""
    n = len(rings[0]); vs = [p for r in rings for p in r]; fs = [(j * n + i, j * n + (i + 1) % n, (j + 1) * n + (i + 1) % n, (j + 1) * n + i) for j in range(len(rings) - 1) for i in range(n)]
    if cap: fs += [tuple(range(n)), tuple(range((len(rings) - 1) * n, len(rings) * n))]
    return closed(obj('loft', vs, fs, mat, uvs=uvs))


def attr(me, name, dom, vals): (me.attributes.get(name) or me.attributes.new(name, 'INT', dom)).data.foreach_set('value', np.asarray(vals, np.int32))


IDS = [1, 1]


def mirror(objs):
    """좌우 짝. 면이랑 점에 번호를 적어 두고, 펼친 그림 자리는 오른쪽 것을 같이 씀"""
    out = []
    for o in objs:
        me = o.data; a, b = len(me.vertices), len(me.polygons); attr(me, 'vid', 'POINT', range(IDS[0], IDS[0] + a)); attr(me, 'fid', 'FACE', range(IDS[1], IDS[1] + b)); IDS[0] += a; IDS[1] += b
        q = o.copy(); q.data = o.data.copy(); bpy.context.collection.objects.link(q); q.data.transform(Matrix.Scale(-1, 4, (1, 0, 0))); q.data.flip_normals(); attr(q.data, 'mir', 'FACE', [1] * b); out.append(q)
    return out


# ── 독수리 ──
def plume(name, c, lt, dk, rough=.42, tip=None, slop=None, bk=1.0):
    """깃털 한 장. 가운데 대, 비스듬한 결, 가장자리에 마른 붓으로 문지른 밝은 색. 골에는 짙은 색이 고임"""
    g = Graph(name); u, v, _ = g.xyz(g.uv('lab')); a = g.math('ABSOLUTE', u - .5) * 2; n = g.noise(180, 3); r = g.isl(); big = g.noise(45, 2)
    barb = g.math('SINE', (v * (9 if bk < .5 else 13) - a * (3 if bk < .5 else 4)) * TAU) * .5 + .5; split = g.step(g.noise(1, 2, .5, v=g.vec(v * 9 - a * 3, g.math('SIGN', u - .5) + r * 40, 0)), .66, .72) * g.step(a, .35, .7)
    shaft = g.step(a, .16, .05); col = g.mix(c, dk, ((1 - barb) * .42 + split * .5) * bk); col = g.mix(col, dk, g.step(v, .45, .02) * .65); col = g.mix(col, g.mix(c, lt, .5), (r - .3) * .7)
    if tip: col = g.mix(col, tip, g.step(v + (n - .5) * .3, .50, .85))
    ed = g.mx(g.step(a, .62, .98), g.step(v, .84, .99)); col = g.mix(col, lt, ed * g.step(n + barb * .15, .38, .62) * .72); col = g.mix(col, lt, shaft * .55 * g.step(big, .3, .6))
    if slop: col = g.mix(col, slop[0], g.step(g.noise(260, 3), slop[1], slop[1] + .03))
    col = g.mix(col, '#120a05', g.step(g.dirt(.0016), .35, .95) * .62)
    return g.done(col, rough + n * .14 - ed * .06, 0, barb * .45 * (bk * .6 + .4) + shaft * .9 - split * .7, .00022, .0002)


def flat(o, f):
    """깃 하나를 한 장으로 펼친 자리를 적어 둠. 잘게 쪼개지면 그림이 흐려짐"""
    me = o.data; l = me.uv_layers.new(name='flat'); attr(me, 'fl', 'FACE', [1] * len(me.polygons))
    for p in me.polygons:
        for li in p.loop_indices: l.data[li].uv = f(p.index, me.loops[li].vertex_index)


def feather(p, d, n, L, w, mat, th=.5, nv=5, nu=4, both=False, sk=1.0, rise=.5, curl=0, point=.0, roll=0, root=.72, wrap=0, front=False):
    d = V(d).normalized(); n = V(n); n = (n - d * n.dot(d)).normalized(); s = d.cross(n)
    if roll: q = Matrix.Rotation(math.radians(roll), 3, d); n = q @ n; s = q @ s

    def W(v): e = max(0, (v - .55) / .45); return (root + (1 - root) * ss_(v, 0, .45)) * (1 - e ** (2.4 - point)) ** (.55 + point * .4) if v < 1 else (.05 if both else .10)
    def at(u, v, h): return p + d * (L * v) + s * (w * W(v) * u) + n * (rise * v + curl * v * v - wrap * u * u + h)
    U = [-1 + 2 * i / nu for i in range(nu + 1)]; T = [1 - (1 - j / nv) ** 1.35 for j in range(nv + 1)]
    top = lambda u, v: th * (1 - u * u * .85) * (1 - .45 * v) + (.10 if abs(u) < .01 else 0)
    yy = lambda v: L * (v * .4 if v < .35 else v - .21)      # 딴 깃에 덮인 뿌리 쪽은 그림을 덜 씀
    if both:
        C = [(u, 1) for u in U] + [(u, -1) for u in U[::-1][1:-1]]; rings = [[at(u, v, top(u, v) if k > 0 else -.55 * top(u, v)) for u, k in C] for v in T]
        n_ = len(C); vs = [q for r in rings for q in r]; uv = [((u + 1) / 2, v) for v in T for u, k in C]; fs = [(j * n_ + i, j * n_ + (i + 1) % n_, (j + 1) * n_ + (i + 1) % n_, (j + 1) * n_ + i) for j in range(nv) for i in range(n_)]
        o = obj('f', vs, fs, mat, uvs=uv); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free(); o.data.shade_smooth()
        flat(o, lambda k, vi: (C[vi % n_][0] * w * W(T[vi // n_]) + (0 if k % n_ < nu else w * 2.3), yy(T[vi // n_]))); return o
    C = [(U[0], 1)] + [(u, 0) for u in U] + [(U[-1], 1)]; R = ([(0, 1)] if front else []) + [(v, 0) for v in T] + [(1, 1)]; vs, uv = [], []
    for v, b in R:
        for u, a in C: vs.append(at(u * (.93 if a else 1), v * (.985 if b else 1), -sk if a or b else top(u, v))); uv.append(((u + 1) / 2, v))
    m = len(C); fs = [(j * m + i, j * m + i + 1, (j + 1) * m + i + 1, (j + 1) * m + i) for j in range(len(R) - 1) for i in range(m - 1)]
    o = obj('f', vs, fs, mat, uvs=uv); 
    if sum(q.normal.dot(n) * q.area for q in o.data.polygons) < 0: o.data.flip_normals()
    flat(o, lambda k, vi: (C[vi % m][0] * (w * W(R[vi // m][0]) + (sk * .5 if C[vi % m][1] else 0)), yy(R[vi // m][0]) + (sk * .5 * (1 if R[vi // m][0] else -1) if R[vi // m][1] else 0))); return o


# 몸통 옆모습: y, z, 반너비, 반높이. 부리 끝이 (0,0,0)
BODY = [(2.2, 12.2, 3.0, 3.2), (4.6, 12.9, 5.2, 5.3), (8.0, 13.4, 6.7, 6.5), (12, 13.3, 7.2, 6.8), (17, 12.6, 7.6, 7.0), (23, 11.4, 9.2, 8.0), (30, 9.8, 10.6, 8.8), (37, 8.0, 10.2, 8.0), (44, 6.3, 7.6, 5.8), (50, 5.2, 5.0, 3.4), (54, 4.8, 3.4, 1.8)]


def skin(t, a):
    q = cr([(y, z, r) for y, z, r, h in BODY], t); h = cr([(h, 0, 0) for y, z, r, h in BODY], t).x; c, s = math.cos(a), math.sin(a)
    k = 1 - .10 * max(0, s) ** 3      # 정수리랑 등은 조금 납작하게
    return V((c * q.z, q.x, q.y + s * h * k))


def onskin(t, a, e=.004):
    p = skin(t, a); d = (skin(min(1, t + e), a) - skin(max(0, t - e), a)).normalized(); b = (skin(t, a + e) - skin(t, a - e)).normalized(); n = b.cross(d).normalized()
    if n.dot(p - V((0, p.y, cr([(y, z, r) for y, z, r, h in BODY], t).y))) < 0: n = -n
    return p, d, n


ARM = [(5, 28, 12.5), (15.5, 21.5, 16.6), (27.5, 10, 17.0), (36.5, -5, 12.2), (40.2, -19, 4.5), (40.6, -29, -3.5)]


def wing_at(s):
    p = cr(ARM, s); T = (cr(ARM, min(1, s + .01)) - cr(ARM, max(0, s - .01))).normalized(); a = math.radians(float(np.interp(s, [0, .25, .5, .7, .85, 1], [10, 34, 62, 88, 116, 158]))); D = V((math.sin(a), math.cos(a), -.16 - .26 * s)).normalized(); N = T.cross(D)
    if N.z < 0: N = -N
    N = N.normalized(); L = float(np.interp(s, [0, .2, .5, .75, 1], [19, 23.5, 27, 28, 24])); return p, T, D, N, L


def lens(c, f, w, h, d, mat, n=18, up=V((0, 0, 1))):
    """f 쪽으로 볼록한 접시. 눈알이랑 눈동자"""
    c, f = V(c), V(f).normalized(); s = f.cross(up).normalized(); u = s.cross(f); R = [[c + s * (math.cos(a) * w * q) + u * (math.sin(a) * h * q) + f * (d * z) for a in [i * TAU / n for i in range(n)]] for q, z in ((1, -.6), (1, 0), (.92, .40), (.74, .68), (.48, .88), (.2, .98))]
    return loft(R, mat)


def eagle():
    br, lt, dk = '#5a3214', '#c08a4c', '#1e0f06'
    fl = plume('dfl', '#3f220f', '#a87440', '#150a05', .40, tip='#22130a'); gc = plume('dgc', '#5c3416', '#c8945a', '#1e0f06'); sc = plume('dsc', '#74441e', '#d6a468', '#2a1509'); bf = plume('dbf', '#573015', '#b98348', '#1b0d05')
    un = plume('dun', '#6b4424', '#cda274', '#29160b'); wh = plume('dwh', '#f1ece0', '#fffdf6', '#a89c86', .36, bk=.45); wh2 = plume('dwh2', '#e9e2d2', '#fffaf0', '#8d7f69', .38, slop=('#5a3214', .67), bk=.45); tl = plume('dtl', '#ece6d8', '#fffdf4', '#9a8c76', .38, bk=.6)
    g = Graph('dbs'); n = g.noise(120, 4); base = g.done(g.mix(g.mix('#4a2a13', '#2c170a', g.step(n, .35, .7)), '#120a05', g.step(g.dirt(.002), .35, .95) * .6), .55, 0, n * .2, .0002, .0004); face = tiny('dfc', '#efe9dc', .34, .55); gy = tiny('dgy', '#d6cbb6', .36, .7)
    g = Graph('dbk'); x, y, z = g.xyz(here(g, 'dsm')); n = g.noise(300, 3); col = g.mix('#f2b310', '#ffd84a', g.step(z, 6, 13)); col = g.mix(col, '#c9780a', g.step(z + n * 1.5, 4.2, .4) * .8); col = g.mix(col, '#5a3208', g.step(g.dirt(.0016), .3, .95) * .7); col = g.mix(col, '#fff0a8', g.edge(.0005, 420, .5, .75) * .5); bk = g.done(col, .24 + n * .12, 0, n * .1, .0001, .0003)
    ye = tiny('dye', '#eba512', .32, .6); cl = tiny('dcl', '#17130f', .22, .1); eyr = tiny('der', '#0f0b09', .25, 0); plain = lambda n, c, r: (lambda g: g.done(c, r, 0, None, 0, 0))(Graph(n)); pup = plain('dpu', '#030303', .12); gl = plain('dgl', '#ffffff', .2); g = Graph('dir'); iri = g.done(g.mix('#ffc400', '#e06a00', g.step(g.noise(700, 3), .4, .7) * .55), .10, 0, None, 0, 0); st = shiny('dst', '#8f959a', .35)
    with rec() as r:
        # 몸 바탕. 앞은 하얀 얼굴, 뒤는 갈색
        for a, b, m in ((0, .42, face), (.40, 1, base)): loft([[skin(a + (b - a) * j / 8, i * TAU / 18) for i in range(18)] for j in range(9)], m)
        eye = V((5.7, 4.6, 14.6))
        # 몸 깃. 뒤로 갈수록 크고, 머리는 가늘고 뾰족하게
        rows = [(.10, 14, 1), (.14, 14, 1), (.185, 15, 1), (.235, 16, 1), (.285, 16, 1), (.335, 17, 1), (.385, 17, 2), (.435, 17, 2), (.485, 12, 0), (.54, 13, 0), (.60, 13, 0), (.66, 13, 0), (.72, 12, 0), (.78, 11, 0), (.84, 9, 0), (.90, 7, 0)]
        for j, (t, c, h) in enumerate(rows):
            for i in range(c):
                a = (i + .5 * (j % 2)) * TAU / c; p, d, n = onskin(t, a); L = 5.2 + 7 * (t - .09) if h else 8.4 if t < .85 else 6.6; t2 = t
                while t2 < 1 and (skin(t2, a) - p).length < L: t2 += .01
                if t2 < 1: d = (skin(t2, a) - p).normalized(); n = (n - d * n.dot(d)).normalized()
                if h and ((t < .12 and p.z < 14.6) or (V((abs(p.x), p.y, p.z)) - eye).length < 3.3 or (t < .2 and p.z < 9.5 and abs(p.x) < 3.4)): continue
                if h: q = 1.35 + 1.1 * (t - .10) / .3; feather(p - n * .12, d, n, L, q, wh if h == 1 else wh2, .42, 3, 2, sk=.9, rise=1.55, curl=-1.05, wrap=.15, point=.7, front=t < .2)
                else: q = .8 if t > .85 else 1; feather(p - n * .15, d, n, L, 3.3 * q, bf, .50, 3, 2, sk=1.0, rise=1.25, curl=-.55, wrap=.40, point=.15)
        # 부리. 위 부리가 크게 휘어 끝이 (0,0,0)
        up = [(0, 6.0, 11.6), (0, .8, 12.2), (0, -3.7, 11.3), (0, -6.2, 8.3), (0, -5.8, 5.1), (0, -3.6, 2.75), (0, -1.25, 1.3), (0, 0, .53)]; wd = [(4.1, 3.9, 0), (3.5, 3.6, 0), (2.7, 2.9, 0), (1.95, 2.25, 0), (1.38, 1.6, 0), (.92, 1.05, 0), (.64, .68, 0), (.50, .50, 0)]; R = []
        for j in range(21):
            t = j / 20; p = cr(up, t); T = (cr(up, min(1, t + .01)) - cr(up, max(0, t - .01))).normalized(); q = cr(wd, t); N = T.cross(V((1, 0, 0)))
            R.append([p + V((1, 0, 0)) * (math.copysign(abs(math.cos(a)) ** .85, math.cos(a)) * q.x * (1.06 if math.sin(a) < -.2 else 1)) + N * (math.sin(a) * q.y * (.72 if math.sin(a) < 0 else 1.0) + (.09 + .10 * q.x / 4 if abs(a - math.pi / 2) < .1 else 0)) for a in [i * TAU / 20 for i in range(20)]])      # 가운데 줄은 금형 이음선
        loft(R, bk); ball(.53, (0, 0, .53), bk, sub=2)
        ball((2.9, 5.6, .55), (0, 2.6, 8.95), pup, (.05, 0, 0), 2); lo = [(0, 7.8, 7.7), (0, 2.5, 7.3), (0, -1.0, 7.3), (0, -4.0, 6.7)]; lw = [(4.2, 1.9, 0), (3.1, 1.55, 0), (2.0, 1.2, 0), (.35, .25, 0)]
        loft([[cr(lo, t) + V((math.cos(a) * cr(lw, t).x, 0, math.sin(a) * cr(lw, t).y)) for a in [i * TAU / 14 for i in range(14)]] for t in [k / 9 for k in range(10)]], ye)
        with rec() as h:
            ball((.50, 1.05, .55), (2.78, -.7, 12.7), pup, (.5, 0, -.35), 2)      # 콧구멍
            tube([(5.0, 8.6, 9.7), (4.35, 6.2, 9.35), (3.55, 3.2, 9.2), (2.75, .2, 9.1)], lambda t: .10 + .52 * math.sin(math.pi * (.12 + .84 * t)), ye, 8, 3)      # 입꼬리
            # 눈. 까만 눈두덩, 노란 눈알, 까만 눈동자, 흰 점
            q = V((.80, -.55, .06)).normalized().to_track_quat('X', 'Z').to_euler(); e = eye; f = V((.80, -.55, .06)).normalized()
            lens(e - f * .35, f, 2.75, 2.0, .95, eyr); lens(e + f * .1 + V((0, 0, -.12)), f, 1.8, 1.62, .95, iri); lens(e + f * .90 + V((0, 0, -.05)), f, .82, .95, .45, pup, 16); lens(e + f * 1.24 + V((0, -.28, .42)), f, .28, .28, .2, gl, 10)
            # 눈썹뼈. 앞이 낮고 뒤가 높아서 노려봄
            B = [(2.3, -.2, 14.4), (4.4, 1.5, 15.4), (5.8, 4.4, 16.4), (6.0, 7.8, 16.8), (5.3, 11.5, 16.7)]; tube(B, lambda t: .45 + .95 * math.sin(math.pi * min(1, t) ** .75), face, 8, 3, flat=.6)
            for i in range(5): t = .10 + i * .17; p = cr(B, t); d = cr(B, min(1, t + .05)) - p; feather(p + V((.15, 0, .50)), d.normalized() + V((.04, .1, .03)), V((.30, -.1, 1)), 4.6, 1.15, wh, .45, 3, 2, sk=.55, rise=.15, point=.8, front=True)
            tube([(3.2, .4, 12.7), (5.0, 3.0, 12.3), (6.1, 6.6, 12.4), (6.5, 9.4, 13.2)], lambda t: .08 + .62 * math.sin(t * math.pi) ** .8, face, 8, 3)      # 눈 밑 골
        mirror(h.o)
        # 꽁지. 하얀 부채
        for i in sorted(range(11), key=lambda i: -abs(i - 5)):
            a = math.radians((i - 5) * 7.2); feather(V((math.sin(a) * 6, 46.5, 5.0 + .26 * (5 - abs(i - 5)))), (math.sin(a), math.cos(a), -.10 - .05 * abs(i - 5) / 5), (math.sin(a) * .2, .1, 1), 23.5 - .28 * abs(i - 5) ** 1.5, 3.15, tl, .62, 5, 4, both=True, root=.5, rise=0, curl=-1.0, roll=(i - 5) * -1.6)
        for i in range(7): a = math.radians((i - 3) * 13); feather(V((math.sin(a) * 4.2, 46, 6.6 - abs(i - 3) * .22)), (math.sin(a), math.cos(a), -.06), (math.sin(a) * .5, .1, 1), 9.5, 2.5, bf, .6, 4, 2, sk=1.2, rise=.35, point=.3)
        for i in range(7): a = math.radians((i - 3) * 13); feather(V((math.sin(a) * 4.2, 46, 3.4 + abs(i - 3) * .15)), (math.sin(a), math.cos(a), -.06), (math.sin(a) * .5, -.1, -1), 8.5, 2.5, un, .5, 4, 2, sk=1.2, rise=.2, point=.3)
        with rec() as h:
            # 날개 바탕. 앞은 두툼하고 뒤로 얇아짐
            R = []
            for j in range(23):
                s = j / 22; p, T, D, N, L = wing_at(s); th = 1.75 * (1 - .25 * s) * (1 if j < 22 else .4); R.append([p + D * x + N * z for x, z in ((-2.1, -.05), (-1.65, th * .44), (0, th * .58), (5, th * .42), (L * .50, .25), (L * .50, -.35), (5, -th * .5), (1.2, -th * .75), (-1.65, -th * .5))])
            loft(R, base)
            F = 21
            for i in range(F):      # 긴 깃. 끝으로 갈수록 손가락처럼 벌어짐
                s = .05 + .95 * i / (F - 1); p, T, D, N, L = wing_at(s); q = i / (F - 1); feather(p + D * 2.2 - N * .1, D, N, L - 2.2 + (1.2 if i % 2 else 0), 3.5 + .5 * math.sin(q * math.pi) - .55 * max(0, q - .7) / .3, fl, .66, 5, 4, both=True, root=.5, rise=0, curl=-1.2 + 1.6 * q, roll=7, point=.15 + .35 * q)
            for c, x0, k, w, mt, hi, nv, nu, ln, ri in ((19, 2.2, .54, 3.5, gc, .75, 4, 2, None, .0), (19, 1.0, .34, 3.0, gc, 1.05, 4, 2, None, .05), (21, -.2, 0, 2.4, sc, 1.10, 3, 2, 5.8, .25), (21, -1.7, 0, 2.15, sc, .62, 3, 2, 4.4, .75)):
                for i in range(c): s = .05 + .95 * (i + .5 * (c % 2)) / c; p, T, D, N, L = wing_at(s); feather(p + D * x0 + N * hi, D, N, ln or L * k, w, mt, .52, nv, nu, sk=1.2, rise=ri, front=c == 21, roll=6, point=.15)
            for c, x0, k, w, hi, ln in ((18, 1.6, .50, 3.6, .80, None), (18, -.6, 0, 3.0, .80, 6.6)):
                for i in range(c): s = .06 + .93 * (i + .5) / c; p, T, D, N, L = wing_at(s); feather(p + D * x0 - N * hi, D, -N, ln or L * k, w, un, .45, 4 if ln is None else 3, 2, sk=1.0, front=ln is not None, rise=.1 if ln is None else .45, roll=-5, point=.15)
            # 날개 끝 밑에 쇠 추를 넣고 막은 마개
            p, T, D, N, L = wing_at(.92); q = (-N).to_track_quat('Z', 'Y').to_euler(); c = p + D * 6.4 - N * 1.15
            lathe([(3.7, -1.2), (3.7, .75), (3.45, 1.0), (3.05, 1.0), (2.95, .8), (0, .8)], tuple(c), base, 16, tuple(q)); lathe([(2.75, .7), (2.7, .95), (2.4, 1.05), (0, 1.05)], tuple(c), st, 16, tuple(q))
            # 접어 붙인 발
            c = V((4.1, 31, 1.0)); tube([c + V((.4, 5, 2.4)), c + V((.1, 2, .6)), c], lambda t: 1.9 - .5 * t, ye, 10, 3)
            for a in (-24, 0, 24, 180):
                a = math.radians(a); e = V((math.sin(a), -math.cos(a), 0)); k = .72 if a > 2 else 1; tube([c, c + e * 2.4 * k + V((0, 0, -.7)), c + e * 4.6 * k + V((0, 0, -1.0))], lambda t: 1.0 - .22 * t + .10 * math.cos(t * 18), ye, 7, 3); tube([c + e * 4.3 * k + V((0, 0, -1.0)), c + e * 5.8 * k + V((0, 0, -1.7)), c + e * 6.3 * k + V((0, 0, -3.2))], lambda t: .72 * (1 - t) + .10, cl, 6, 2)
        mirror(h.o)
    put('dsm', r.o)


def stand():
    """파란 투명 받침. 옆면마다 한 단 파인 세모, 꼭대기에 부리가 앉는 오목한 데. 속은 비었음"""
    g = Graph('dsb'); x, y, z = g.xyz(here(g, 'dsb')); n = g.noise(70, 3); thin = g.ao(.004, inside=True, samples=12); sw = g.step(g.noise(1, 3, .6, v=g.sc((500, 900, 2600), v=g.warp(.006, 90))), .69, .73)
    fl = g.noise(1, 3, .55, v=g.sc((22, 22, 60), v=g.warp(.02, 25))); col = g.mix('#1f6fe0', '#0d49b4', g.step(z, -8, -48) * .8); col = g.mix(col, '#58a8ff', g.step(fl, .50, .72) * .45); col = g.mix('#8cc8ff', col, g.step(thin, .02, .5) * .55 + .45); col = g.mix(col, '#a6d6ff', g.edge(.0011, 300, .42, .7) * .85); col = g.mix(col, '#cfe6ff', sw * .35); col = g.mix(col, '#082a6a', g.step(g.dirt(.004), .4, 1) * .45); m = g.done(col, .07 + n * .06 + sw * .25, 0, n * .12 - sw * .1, .0002, .0005)

    def ring(h, z, f, dep):
        c = min(.55, h * .3); P = []; f = min(f, h * .8); U = [-h + c, -h + f, -h + f + min(.6, h * .05 + .1), h - f - min(.6, h * .05 + .1), h - f, h - c]; O = [0, 0, dep, dep, 0, 0]
        for k in range(4):
            a = k * math.pi / 2; cs, sn = math.cos(a), math.sin(a)
            for u, o in zip(U, O): X, Y = u, -h + o; P.append(V((X * cs - Y * sn, X * sn + Y * cs, z)))
        return P
    H = lambda z: 2.2 + (-z) * (22.0 - 2.2) / 45.5
    with rec() as r:
        rows = [ring(.35, 0, .1, 0), ring(.95, .05, .2, 0), ring(1.3, .42, .3, 0), ring(1.75, .42, .4, 0), ring(2.1, 0.05, .5, 0)] + [ring(H(z), z, f, d) for z, f, d in ((-3, 1.0, 0), (-9.0, 2.2, 0), (-9.8, 2.4, .8), (-24, 2.8, .8), (-39.2, 3.0, .8), (-40, 3.0, 0), (-44.6, 3, 0))] + [ring(h, z, 3, 0) for h, z in ((22.3, -45.6), (24.4, -45.7), (24.9, -46.2), (25, -49.5), (24.7, -50), (23.2, -50))]
        rows += [ring(h, z, 3, 0) for h, z in ((22.9, -49.7), (20.0, -45), (1.4, -4.2), (.4, -4.0))]
        loft(rows, m)
        for k in range(4):      # 옆면 가로 골, 안쪽 살
            a = k * math.pi / 2; q = Matrix.Rotation(a, 4, 'Z')
            for z, w in ((-34.5, 11.0), (-36.6, 12.0)): b = box((w * 2, .7, .62), (0, -H(z) + .72, z), m, (math.radians(-23.5), 0, 0), .18, 1); b.data.transform(q)
        for x, y in ((9, 0), (-9, 0)): lathe([(1.5, -.2), (1.5, .25), (1.2, .4), (0, .4)], (x * .0 + (17.2 if x > 0 else -17.2), y, -44.2 + 5.0), m, 14, (0, math.radians(-66 if x > 0 else 66), 0))
    put('dsb', r.o)


# ── 탱탱볼 ──
def ballmat(k):
    g = Graph('tb%d' % k); P = here(g, 'ttb%d' % k, ((.5, .3, 0), (-.4, .6, 0), (.8, -.3, .4), (.35, .55, 0))[k]); x, y, z = g.xyz(P); ex, ey, ez = g.xyz(here(g, 'ttb%d' % k))
    def tw(a, off=0): t = z * a + off; c, s = g.math('COSINE', t), g.math('SINE', t); return g.vec(x * c - y * s, x * s + y * c, z)      # z를 따라 비비 꼬인 자리
    def wv(v, amt, sc, d=3): c = g.noise(sc, d, v=v, out=1); a = g.n('VectorMath', operation='SUBTRACT'); g.put(c, a.inputs[0]); a.inputs[1].default_value = (.5,) * 3; b = g.n('VectorMath', operation='SCALE'); g.t.links.new(a.outputs[0], b.inputs[0]); b.inputs['Scale'].default_value = amt; d = g.n('VectorMath', operation='ADD'); g.put(v, d.inputs[0]); g.t.links.new(b.outputs[0], d.inputs[1]); return S(g, d.outputs[0])
    A = wv(tw(.16), 9, .085); B = wv(tw(.24, 1.7), 7, .11, 4)
    if k == 0:      # 파랑에 흰 구름
        d = g.noise(.075, 2, v=A); col = g.mix('#04206e', '#1257cf', g.step(d, .32, .66)); col = g.mix(col, '#3f93f2', g.step(g.noise(.10, 3, v=B), .46, .74) * .8)
        c0 = g.step(g.noise(.10, 4, .55, v=g.sc((1, 1, .5), v=A)), .50, .70); c1 = g.step(g.noise(.13, 6, .62, v=g.sc((1, 1, .42), v=B)), .53, .66); col = g.mix(col, '#7fb6f5', c0 * .75); col = g.mix(col, '#f6fbff', c1 * .96); col = g.mix(col, '#c8dff8', c1 * g.step(g.noise(.32, 3, v=B), .45, .7) * .6)
    elif k == 1:      # 형광 초록에 노랑
        s = g.math('SINE', g.xyz(A)[0] * .42 + g.xyz(A)[2] * .16) * .5 + .5; col = g.mix('#0fae1c', '#35ff2e', g.step(g.noise(.10, 3, v=B), .3, .65)); col = g.mix(col, '#0a8a2a', g.step(s, .35, .02) * .7); y1 = g.step(s + (g.noise(.3, 4, v=A) - .5) * .5, .60, .74); col = g.mix(col, '#c8ff1e', g.step(s + (g.noise(.2, 3, v=B) - .5) * .7, .42, .8) * .7); col = g.mix(col, '#fbff24', y1); col = g.mix(col, '#fffec0', y1 * g.step(g.noise(.26, 3, v=B), .56, .7) * .7)
    elif k == 2:      # 빨강, 검정, 금가루
        d = g.noise(.085, 3, v=A); col = g.mix('#7a0208', '#e01018', g.step(d, .34, .62)); col = g.mix(col, '#ff4a34', g.step(g.noise(.13, 4, v=B), .56, .74) * .7); b = g.step(g.noise(.10, 4, .55, v=g.sc((1, 1, .4), v=B)), .52, .60); col = g.mix(col, '#3a0406', g.step(g.noise(.10, 4, .55, v=g.sc((1, 1, .4), v=B)), .46, .56) * .8); col = g.mix(col, '#0a0708', b)
        for sc, w, m0 in ((.85, .27, .45), (1.7, .30, .38)): v = wv(P, 1.2, .5); q = g.cell(sc, v=v); h = g.xyz(g.cell(sc, v=v, out=1)); f = g.step(q, w, w * .72) * g.step(h[0], 1 - m0 * .8, 1 - m0 * .8 + .02) * g.step(g.noise(.12, 2, v=A), .38, .58); col = g.mix(col, g.mix('#b8781a', '#ffe99a', h[1]), f)
    else:      # 무지개 줄. 옆으로 물결치는 띠
        t = g.math('FRACT', (g.xyz(wv(tw(.05), 8, .07, 2))[2] + x * y * .018) / 17.5 + .5); C = ['#e8161c', '#ff7a12', '#ffe01c', '#22c23a', '#12a8e8', '#2038c8', '#8a22c0']; col = g.mix(C[0], C[0], 0); w = (g.noise(.22, 2, v=B) - .5) * .05
        for i in range(1, 7): col = g.mix(col, C[i], g.step(t + w, i / 7 - .022, i / 7 + .022))
        ln = g.math('ABSOLUTE', g.math('FRACT', t * 7 + w * 7) - .5); col = g.mix(col, g.mix(col, '#ffffff', .45), g.step(ln, .30, .05) * .6); col = g.mix(col, '#ffffff', g.step(g.noise(.11, 4, v=A), .52, .74) * .30); col = g.mix(col, '#1a0a3a', g.step(g.noise(.10, 3, v=B), .55, .3) * .28)
    # 속에 갇힌 작은 기포, 흠집, 이음선
    for sc, lo in ((.36, .84), (.9, .86)):
        q = g.cell(sc, v=P); hb = g.xyz(g.cell(sc, v=P, out=1)); R = .05 + hb[1] * .13; on = g.step(hb[0], lo, lo + .01); sp = g.n('VectorMath', operation='ADD'); g.put(P, sp.inputs[0]); sp.inputs[1].default_value = (.06 / sc, .05 / sc, -.07 / sc); q2 = g.cell(sc, v=S(g, sp.outputs[0]))
        col = g.mix(col, '#000000', on * g.step(q - R, 0, -.05) * .16); col = g.mix(col, '#ffffff', on * g.step(g.math('ABSOLUTE', q - R), .035, .0) * g.step(q2 - q, -.02, .08) * .55)
    n = g.noise(.35, 4, v=P); sw = g.step(g.noise(1, 3, .6, v=g.sc((.5, 2.4, 1.1), v=wv(P, 4, .16))), .70, .735); nk = g.cell(.24, v=P); hn = g.xyz(g.cell(.24, v=P, out=1))[1]; nick = g.step(nk + (g.noise(1.6, 3, v=P) - .5) * .22, .10, .03) * g.step(hn, .80, .82)
    seam = g.step(g.math('ABSOLUTE', ez), .42, .20); col = g.mix(col, '#ffffff', sw * .22 + seam * .16); col = g.mix(col, '#e8e2d4', nick * .35); col = g.mix(col, '#3a3028', g.step(g.dirt(.0010), .5, 1) * .4)
    return g.done(col, .10 + n * .10 + sw * .28 + nick * .5 + seam * .12, 0, n * .10 - sw * .22 - nick * .9, .00022, 0)


def bouncy(k):
    R = 13.5; m = 18; pr = []
    for j in range(m + 1):
        a = -math.pi / 2 + math.pi * j / m; pr.append((abs(math.cos(a)) * R, math.sin(a) * R))
    pr = [p for p in pr if abs(p[1]) > 1.0]; i = next(i for i, p in enumerate(pr) if p[1] > 0); pr[i:i] = [(13.49, -.55), (13.50, -.30), (13.60, -.12), (13.60, .12), (13.50, .30), (13.49, .55)]      # 가운데 금형 이음선
    pr[0] = (0, -R); pr[-1] = (0, R)
    with rec() as r: lathe(pr, (0, 0, 0), ballmat(k), 32)
    put('ttb%d' % k, r.o)


# ── 끈끈이 손 ──
# 손가락: 뿌리 자리, 기운 각, 길이, 굵기. 엄지가 +x
FING = [((7.6, 22.8), 15, 18.0, 2.95), ((2.3, 24.6), 3.5, 20.0, 3.05), ((-3.3, 24.0), -8.5, 18.6, 2.95), ((-8.4, 21.2), -23, 15.0, 2.62)]; THUMB = ((7.6, 9.0), 47, 17.0, 3.25)


def palmimg():
    """손금이랑 마디 주름을 위에서 본 높이 그림으로. x -26~26, y -6~50"""
    N = 1024; X = np.linspace(-26, 26, N)[None, :]; Y = np.linspace(-6, 50, N)[:, None]; H = np.full((N, N), .5)
    def seg(P, w, d, f=lambda t: 1.0):
        nonlocal H; P = [cr(P, i / 40) for i in range(41)]; D = np.full((N, N), 1e9); K = np.zeros((N, N))
        for i in range(40): a, b = P[i], P[i + 1]; ux, uy = b.x - a.x, b.y - a.y; q = np.clip(((X - a.x) * ux + (Y - a.y) * uy) / (ux * ux + uy * uy + 1e-9), 0, 1); e = np.hypot(X - a.x - ux * q, Y - a.y - uy * q); K = np.where(e < D, (i + q) / 40, K); D = np.minimum(D, e)
        g = np.sin(np.clip(K, 0, 1) * math.pi) ** .5; H = H - d * np.exp(-(D / w) ** 2) * g + d * .28 * np.exp(-((D - w * 2.1) / w) ** 2) * g
    for (bx, by), a, L, r in FING + [THUMB]:
        a = math.radians(a); d = (math.sin(a), math.cos(a)); s = (d[1], -d[0])
        for t in ((.10, .40, .70) if L > 17.5 or L < 16 else (.10, .40, .70)) if (bx, by) != THUMB[0] else (.38, .68):
            for o, k in ((-.34, .24), (.34, .20)): c = (bx + d[0] * (t * L + o), by + d[1] * (t * L + o)); seg([(c[0] - s[0] * r * .82, c[1] - s[1] * r * .82, 0), (c[0] + d[0] * .35, c[1] + d[1] * .35, 0), (c[0] + s[0] * r * .82, c[1] + s[1] * r * .82, 0)], .20, k)
        c = (bx + d[0] * L * .93, by + d[1] * L * .93)      # 손끝 지문
        for q in range(3): R = .55 + .55 * q; seg([(c[0] + math.cos(t) * R, c[1] + math.sin(t) * R * 1.15, 0) for t in [math.radians(200 + a_ * 35) - a for a_ in range(-1, 8)]], .13, .07)
    seg([(9.6, 18.6, 0), (4.5, 17.8, 0), (-1.5, 14.6, 0), (-6.8, 9.6, 0)], .34, .34); seg([(-10.4, 17.2, 0), (-5, 18.6, 0), (0, 20.3, 0), (3.6, 22.6, 0)], .32, .32); seg([(9.4, 17.6, 0), (4.4, 15.2, 0), (1.8, 10.5, 0), (2.4, 5.2, 0)], .36, .38); seg([(-3.2, 6.2, 0), (-2.6, 11, 0), (-1.8, 16, 0)], .22, .14)
    for y in (2.6, 3.6): seg([(-4.2, y, 0), (0, y - .3, 0), (4.2, y, 0)], .24, .22)
    im = bpy.data.images.new('palm', N, N, float_buffer=True); im.colorspace_settings.name = 'Non-Color'; q = np.ones((N, N, 4), dtype=np.float32); q[..., 0] = q[..., 1] = q[..., 2] = H; im.pixels.foreach_set(q.ravel()); im.pack(); return im


def gel(name, part_, c, deep, tip, im=None):
    """말랑한 젤리. 얇은 데는 밝고 두꺼운 데는 진함. 속에 기포, 겉에 먼지 몇 점"""
    g = Graph(name); P = here(g, part_); x, y, z = g.xyz(P); nz = g.nor()[2]; thin = g.ao(.0052, inside=True, samples=24)
    fog = g.noise(.16, 3, v=P); col = g.mix(c, deep, g.step(thin, .30, .80) * .0 + g.step(fog, .42, .70) * .55); col = g.mix(col, tip, g.step(g.math('ABSOLUTE', nz), .75, .15) * .65); col = g.mix(col, tip, g.step(fog, .46, .28) * .45)
    hh = 0
    if im:
        t = g.n('TexImage', interpolation='Cubic', extension='EXTEND'); t.image = im; g.put(g.vec((x + 26) / 52, (y + 6) / 56, 0), t.inputs[0]); up = g.step(nz, .05, .45); h = S(g, t.outputs[0]) - .5; hh = h * up; col = g.mix(col, g.mix(deep, '#000000', .12), g.step(hh, -.03, -.26) * .75); col = g.mix(col, tip, g.step(hh, .015, .09) * .28)
    for sc, lo, a in ((.34, .72, .75), (.75, .70, .55), (1.5, .80, .4)):      # 기포: 밝은 테에 속은 조금 진하게
        q = g.cell(sc, v=P); r = g.xyz(g.cell(sc, v=P, out=1)); on = g.step(r[0], lo, lo + .02); R = .05 + r[1] * .15; col = g.mix(col, deep, on * g.step(q - R, 0, -.08) * .35 * a); col = g.mix(col, '#ffffff', on * g.step(g.math('ABSOLUTE', q - R), .05, .0) * a * .38); hh = hh + on * g.step(q - R, .04, -.14) * .10 * a
        spot = g.n('VectorMath', operation='ADD'); g.put(P, spot.inputs[0]); spot.inputs[1].default_value = (-.09 / sc, .09 / sc, 0)
        col = g.mix(col, '#ffffff', on * g.step(g.cell(sc, v=S(g, spot.outputs[0])), .055, .02) * a)
    lint = g.step(g.noise(1, 2, .5, v=g.sc((.35, 2.6, 1), v=g.sc((1, 1, 1), v=P))), .775, .79); col = g.mix(col, '#4a4438', lint * .35)
    n = g.noise(.5, 3, v=P); return g.done(col, .06 + n * .07 + lint * .4, 0, hh + n * .05, .0007, .0004)


def gelhand(k, im):
    c, deep, tip = (('#3fd01c', '#128a10', '#c4ff6a'), ('#ff4f9e', '#d01468', '#ffc2de'))[k]; b = []
    for i in range(9): t = i / 8; b.append((0, -.2 + 7.5 * t, 2.0, 3.0 + 4.4 * t ** 1.5, 2.6, 2.5))      # 손목
    b += [(0, .9, 2.0, 3.5, 1.1, 2.9)]      # 줄 매는 데 볼록한 테
    for x, y, a, c_, z in ((0, 14.5, 10.6, 9.6, 2.4), (5.2, 18, 6.4, 6.4, 2.45), (-5.4, 17.0, 6.4, 6.6, 2.45), (4.8, 10.5, 6.0, 6.2, 2.6), (-4.6, 10, 5.8, 6.4, 2.5), (0, 8, 7, 5, 2.4)): b.append((x, y, 1.9, a, c_, z))
    b += [(6.0, 11.2, 2.9, 4.4, 5.6, 2.35, -.5), (-6.4, 11.4, 2.7, 3.5, 5.6, 2.2, .15)]; b += [(x, y, 2.7, 2.6, 2.3, 2.15) for x, y in ((7.2, 21.2), (2.2, 22.6), (-3.2, 22.0), (-8.0, 19.4))]
    for (bx, by), a, L, r in FING + [THUMB]:
        a = math.radians(a); th = (bx, by) == THUMB[0]
        for j in range(25):
            t = j / 24; w = r * (1 - .07 * t) * (1 - .085 * sum(math.exp(-((t - q) / .055) ** 2) for q in ((.38, .68) if th else (.10, .40, .70)))) * (1 + .07 * math.exp(-((t - .90) / .09) ** 2)); b.append((bx + math.sin(a) * t * (L - r), by + math.cos(a) * t * (L - r), 1.95, w, w, 2.35 * w / r + .1 * math.exp(-((t - .9) / .1) ** 2)))
    o = blob(b, 'kks%d' % k, 1, .34, 90000)
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    md = o.modifiers.new('r', 'REMESH'); md.mode = 'VOXEL'; md.voxel_size = .34; apply(o); md = o.modifiers.new('s', 'SMOOTH'); md.factor = .5; md.iterations = 4; apply(o)
    r = bpy.ops.object.quadriflow_remesh(target_faces=2480, use_mesh_symmetry=False, seed=3); print('[jnc] quadriflow', r, len(o.data.polygons)); lo = min(v.co.z for v in o.data.vertices); o.data.transform(Matrix.Translation((0, 0, -lo))); closed(o)
    o.data.materials.clear(); o.data.materials.append(gel('kg%d' % k, 'kks%d' % k, c, deep, tip, im)); o.data.polygons.foreach_set('material_index', [0] * len(o.data.polygons)); put('kks%d' % k, [o])


def gelring(k):
    """줄 끝 손가락 고리. 줄 붙는 데가 원점, 고리는 -y로"""
    n = ('kkg', 'kkg1')[k]; c, deep, tip = (('#3fd01c', '#128a10', '#c4ff6a'), ('#ff4f9e', '#d01468', '#ffc2de'))[k]; b = []; R = 10.2; cy = -4.6 - R - 1.0
    for i in range(72): a = i * TAU / 72; w = 1.75 + .45 * math.exp(-((a - math.pi / 2) / .35) ** 2); b.append((math.cos(a) * R, cy + math.sin(a) * R * 1.03, 1.55, w, w, 1.75))
    for i in range(8): t = i / 7; b.append((0, -.9 - 4.0 * t, 1.55, 1.9 + .5 * t, 1.5, 1.75))
    b.append((0, -1.2, 1.6, 2.7, 1.2, 2.05)); o = blob(b, n, 1, .30, 90000); bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    md = o.modifiers.new('r', 'REMESH'); md.mode = 'VOXEL'; md.voxel_size = .30; apply(o); md = o.modifiers.new('s', 'SMOOTH'); md.factor = .5; md.iterations = 4; apply(o); bpy.ops.object.quadriflow_remesh(target_faces=560, use_mesh_symmetry=False, seed=1); closed(o)
    o.data.materials.clear(); o.data.materials.append(gel('kr%d' % k, n, c, deep, tip)); o.data.polygons.foreach_set('material_index', [0] * len(o.data.polygons)); put(n, [o])


# ── 뽑기 알 ──
def capmat(name, part_, c, clear):
    g = Graph(name); P = here(g, part_); x, y, z = g.xyz(P); n = g.noise(.25, 4, v=P); w = g.noise(.12, 3, v=P); s1 = g.step(g.noise(1, 3, .6, v=g.sc((.35, 2.2, .7), v=P)), .69, .73); s2 = g.step(g.noise(1, 3, .6, v=g.sc((1.8, .3, .8), v=P)), .71, .74); belt = g.step(g.math('ABSOLUTE', z), 9, 2)      # 통 안에서 서로 부대껴 생긴 흠집. 배 쪽이 심함
    col = g.mix(c, '#ffffff', g.step(w, .4, .7) * .5); col = g.mix(col, '#c9ced0' if not clear else '#ffffff', (s1 * .5 + s2 * .4) * (belt * .6 + .4)); col = g.mix(col, '#8d8f8c' if not clear else '#b9c6cc', g.step(g.dirt(.0022), .4, 1) * .55); col = g.mix(col, '#ffffff', g.edge(.0007, 400, .46, .7) * .5)
    fr = g.math('SINE', g.math('SQRT', x * x + y * y) * 4.0) * .5 + .5; return g.done(col, .09 + n * .10 + (s1 + s2) * .24 * (belt * .7 + .3), 0, n * .06 - (s1 + s2) * .15 + fr * .02, .0002, .0004)


def shell(k):
    """갈라지는 면이 z=0. k=0 위(투명), 1 아래"""
    Ro, Ri = 24.0, 23.15; s = 1 if k == 0 else -1; m = capmat('ca%d' % k, 'aal%d' % k, '#e6f0f4' if k == 0 else '#f1f1ee', k == 0); arc = lambda R, z0, z1, n: [(math.sqrt(max(0, R * R - z * z)), z) for z in [R * math.sin(math.asin(z0 / R) + (math.asin(z1 / R) - math.asin(z0 / R)) * i / n) for i in range(n + 1)]]
    N = 44; ou = arc(Ro, 2.3, Ro, 11); inn = arc(Ri, 2.9 if k == 0 else 1.2, Ri, 8)[::-1]; ou[-1] = (0, Ro); inn[0] = (0, Ri)
    if k == 0: pr = [(23.45, .04), (24.35, .04), (24.55, .22), (24.55, 1.45), (24.35, 1.68), (23.95, 1.78)] + ou + inn[:-1] + [(23.0, 2.95), (23.28, 2.75), (23.40, .35)]      # 아랫단 턱이 들어올 자리만큼 안이 넓음
    else: pr = [(23.22, .04), (24.35, .04), (24.55, .22), (24.55, 1.45), (24.35, 1.68), (23.95, 1.78)] + ou + inn[:-1] + [(22.45, 1.0), (22.35, -.4), (22.45, -2.35), (22.62, -2.6), (22.98, -2.6), (23.16, -2.3), (23.22, -1.5), (23.13, -.6)]      # 위로 올라온 턱
    pr = pr + [pr[0]]
    with rec() as r:
        o = lathe([(a, z * s) for a, z in pr], (0, 0, 0), m, N)
        cut(o, [lathe([(0, -4), (1.35, -4), (1.35, 4), (0, 4)], (x, 0, s * 23), None, 14) for x in (-6.2, 6.2)]); o.data.materials.clear(); o.data.materials.append(m); o.data.polygons.foreach_set('material_index', [0] * len(o.data.polygons)); o.data.shade_smooth()
        for x in (-6.2, 6.2): lathe([(1.35, 23.05), (1.35, 23.28), (1.5, 23.42), (1.75, 23.40), (1.85, 23.1)], (x, 0, 0), m, 16).data.transform(Matrix.Scale(s, 4, (0, 0, 1)))
        lathe([(0, 24.22), (.8, 24.2), (.95, 24.08), (1.0, 23.9)], (0, 0, 0), m, 14).data.transform(Matrix.Scale(s, 4, (0, 0, 1)))      # 플라스틱 부어 넣은 자리
        h = math.sqrt(24 ** 2 - 81); lathe([(9.3, h - .12), (9.08, h + .13), (8.92, h + .17), (8.7, h + .08)], (0, 0, 0), m, 40).data.transform(Matrix.Scale(s, 4, (0, 0, 1)))      # 꼭대기 둥근 테
        if k == 1:
            for i in range(4): a = i * TAU / 4 + .4; ball((.35, 1.6, .42), (math.cos(a) * 23.2, math.sin(a) * 23.2, 1.65), m, (0, 0, a), 2)      # 똑딱 걸리는 코
        for i in range(2): a = i * math.pi + .9; box((.9, 5.2, 1.0), (math.cos(a) * 24.7, math.sin(a) * 24.7, s * .80), m, (0, 0, a), .3, 2)      # 손톱 거는 데
    for o in r.o: bm = bmesh.new(); bm.from_mesh(o.data); (bmesh.ops.recalc_face_normals(bm, faces=bm.faces) if all(e.is_manifold for e in bm.edges) else None); bm.to_mesh(o.data); bm.free()
    for o in r.o[1:]:      # 열린 조각은 바깥을 보게
        if any(1 for e in [0]) and len(o.data.polygons): q = sum((p.normal.dot(p.center - V((o.data.polygons[0].center.x * 0, 0, 0))) * p.area for p in o.data.polygons)); (o.data.flip_normals() if q < 0 else None)
    put('aal%d' % k, r.o)


# ── 기분 반지 ──
def mood():
    g = Graph('gsv'); n = g.noise(140, 4); sw = g.step(g.noise(1, 3, .6, v=g.sc((500, 2600, 700), v=g.warp(.003, 200))), .66, .72); col = g.mix('#c3c7cb', '#9aa0a6', g.step(n, .4, .7) * .5); col = g.mix(col, '#eceff1', sw * .5); wn = g.edge(.0004, 700, .52, .72); col = g.mix(col, '#f6f7f8', wn * .5); col = g.mix(col, '#b98a48', g.step(g.edge(.0006, 260, .66, .86) * g.step(g.noise(230, 2), .48, .62), .3, .8) * .75); col = g.mix(col, '#1d1b1a', g.step(g.dirt(.0014), .30, .85) * .88); sv = g.done(col, .20 + n * .16 + sw * .14, 1, n * .08 - sw * .12, .0001, .0002)
    g = Graph('gal'); x, y, z = g.xyz(here(g, 'gbr')); f = g.noise(.35, 3, v=here(g, 'gbr')); col = g.mix('#ffffff', '#e2e2e4', g.step(f, .40, .72) * .8); col = g.mix(col, '#c4c4c8', g.step(z, 11.6, 10.4) * .6); al = g.done(col, .05 + f * .03, 0, None, 0, 0)
    R, th = 8.0, .75; gap = .20
    with rec() as r:
        rings = []; K = 52
        for i in range(K + 1):      # 얇은 테. 뒤(-z)가 터졌고 끝은 둥긂
            t = i / K; a = -math.pi / 2 + gap + (TAU - 2 * gap) * t; up = max(0, math.sin(a)); q = min(t, 1 - t) * (TAU * R); w = (1.25 + 1.55 * ss_(up, .25, .98)) * (math.sqrt(max(.04, 1 - (1 - min(1, q / 1.2)) ** 2))); b = R + (.35 * max(0, 1 - t / .07) ** 2 if t < .07 else 0)
            e = V((math.cos(a), 0, math.sin(a))); o = V((0, .28 * max(0, 1 - t / .1), 0)); rings.append([e * (b + h) + o + V((0, y * w, 0)) for y, h in ((-1, .12), (-.86, 0), (.86, 0), (1, .12), (1, th - .22), (.80, th), (.62, th), (.50, th - .20), (-.50, th - .20), (-.62, th), (-.80, th), (-1, th - .22))])
        loft(rings, sv)
        oval = lambda o: (o.data.transform(Matrix.Scale(1.34, 4, (0, 1, 0))), o)[1]
        # 알 집
        oval(lathe([(2.6, 8.1), (3.5, 8.6), (4.35, 9.5), (4.72, 9.75), (4.72, 10.1), (4.45, 10.25), (4.42, 11.0), (4.25, 11.2), (4.02, 11.15), (3.95, 10.8), (3.9, 10.2)], (0, 0, 0), sv, 36))
        oval(lathe([(3.98, 10.5), (3.96, 11.0), (3.78, 11.55), (3.35, 12.15), (2.6, 12.72), (1.5, 13.1), (.7, 13.22), (0, 13.25)], (0, 0, 0), al, 36))
        for i in range(24): a = i * TAU / 24; lathe([(0, -.36), (.27, -.24), (.37, 0), (.27, .24), (0, .36)], (math.cos(a) * 4.60, math.sin(a) * 4.60 * 1.32, 10.28), sv, 6)      # 알갱이 테
        for a in (45, 135, 225, 315): a = math.radians(a); c = V((math.cos(a), math.sin(a) * 1.34, 0)); tube([c * 4.5 + V((0, 0, 9.9)), c * 4.42 + V((0, 0, 11.1)), c * 3.85 + V((0, 0, 11.75))], lambda t: .46 - .10 * t, sv, 8, 3); ball((.42, .42, .3), tuple(c * 3.82 + V((0, 0, 11.75))), sv, sub=2)      # 알 잡는 발
        for s in (1, -1):      # 어깨 덩굴무늬
            for y in (1, -1):
                P = []
                for i in range(15): t = i / 14; q = t * 4.6; k = 1.15 * (1 - .82 * t); a = math.radians(38) + (math.cos(q) * k) / R; P.append(V((s * math.cos(a) * (R + th - .02), y * (.86 + math.sin(q) * k * .72), math.sin(a) * (R + th - .02))))
                tube(P, lambda t: .26 - .09 * t, sv, 5); ball((.42, .42, .34), tuple(P[-1]), sv, sub=1)
            for j in range(3): a = math.radians(20 - j * 7); ball(.34 - .06 * j, (s * math.cos(a) * (R + th - .15), 0, math.sin(a) * (R + th - .15)), sv, sub=1)
    put('gbr', r.o)


def jnc():
    eagle(); stand(); [bouncy(k) for k in range(4)]; im = palmimg(); [gelhand(k, im) for k in range(2)]; [gelring(k) for k in range(2)]; [shell(k) for k in range(2)]; mood()


# 그림 한 장을 나눠 쓰는 몫. 클수록 촘촘하게 구움
SHARE = {'dsm': 1.45, 'dsb': .55, 'ttb0': 1.15, 'ttb1': 1.15, 'ttb2': 1.15, 'ttb3': 1.15, 'kks0': 1.35, 'kks1': 1.35, 'kkg': .8, 'kkg1': .8, 'aal0': .62, 'aal1': .62, 'gbr': 2.2}


ANG = {'dsm': 63, 'gbr': 58, 'kks0': 180, 'kks1': 180, 'kkg': 180, 'kkg1': 180, 'ttb0': 180, 'ttb1': 180, 'ttb2': 180, 'ttb3': 180}      # 이보다 크게 꺾인 데만 각지게


def crease(o):
    for v, a in ANG.items():
        g = o.vertex_groups.get('part_' + v)
        if not g: continue
        me = o.data; on = {q.index for q in me.vertices if any(x.group == g.index for x in q.groups)}; bm = bmesh.new(); bm.from_mesh(me)
        for e in bm.edges:
            if e.verts[0].index in on: e.smooth = len(e.link_faces) != 2 or e.calc_face_angle(0) < math.radians(a)
        bm.to_mesh(me); bm.free()


def share(o):
    """잠깐 크기를 바꿔 펼친 다음 되돌림. 중요한 조각이 그림을 더 넓게 쓰고, 깃은 한 장씩, 젤리랑 공은 위아래 두 장으로"""
    me = o.data; n = len(me.vertices); co = np.empty(n * 3, np.float32); me.vertices.foreach_get('co', co); ko = co.reshape(-1, 3).copy(); k = np.ones(n, np.float32); idx = {o.vertex_groups['part_' + p].index: (s, p) for p, s in SHARE.items()}; pt = [''] * n
    for v in me.vertices:
        for q in v.groups:
            if q.group in idx: k[v.index], pt[v.index] = idx[q.group]
    me.vertices.foreach_set('co', (ko * k[:, None] * 10).ravel()); me.update(); unwrap(o, 66, 2.5 / 2048)
    G = lambda a: np.array([x.value for x in me.attributes[a].data]); fl, mir, fid, vid = G('fl'), G('mir'), G('fid'), G('vid'); gel_ = [pt[p.vertices[0]][:3] in ('kks', 'kkg', 'ttb') for p in me.polygons]
    def sel(on): bpy.ops.object.mode_set(mode='OBJECT'); me.vertices.foreach_set('select', [False] * n); me.edges.foreach_set('select', [False] * len(me.edges)); me.polygons.foreach_set('select', [bool(q) for q in on]); bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_mode(type='FACE')
    side = [(p.normal.z > -.45 if pt[p.vertices[0]][0] == 'k' else p.center.z / k[p.vertices[0]] / 10 > LIFT[pt[p.vertices[0]]][2] * M_) if g else False for p, g in zip(me.polygons, gel_)]; own = {}
    for p in me.polygons:
        if gel_[p.index]:
            for e in p.edge_keys: own.setdefault(e, []).append(side[p.index])
    for e in me.edges: q = own.get(e.key); e.use_seam = bool(q and len(q) == 2 and q[0] != q[1])
    sel(gel_); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.unwrap(method='ANGLE_BASED', margin=.001); bpy.ops.object.mode_set(mode='OBJECT'); A, F = me.uv_layers['atlas'], me.uv_layers['flat']
    for p in me.polygons:
        if fl[p.index]:
            for li in p.loop_indices: A.data[li].uv = F.data[li].uv * .05
    me.uv_layers.active = A; sel(mir == 0); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.average_islands_scale(); bpy.ops.object.mode_set(mode='OBJECT'); A = me.uv_layers['atlas']
    for p in me.polygons:      # 깃에 덮인 바탕은 작게, 알의 긴 테는 여덟 토막으로
        t = pt[p.vertices[0]]; q = .35 if me.materials[p.material_index].name == 'dbs' else 1; d = 0
        if t[:3] == 'aal': c = p.center / k[p.vertices[0]] * 100 - V(LIFT[t]); d = (int((math.atan2(c.y, c.x) / TAU + .5) * 8 - 1e-6) + 1) * 20 if abs(c.z) < 3.2 else 0; q = .75 if p.normal.dot(c) < 0 else 1
        for li in p.loop_indices: A.data[li].uv = A.data[li].uv * q + Vector((d, 0))
    sel(mir == 0); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.pack_islands(rotate=True, scale=True, margin_method='FRACTION', margin=2.2 / 2048, shape_method='CONCAVE'); bpy.ops.object.mode_set(mode='OBJECT'); A = me.uv_layers['atlas']; src = {}
    for p in me.polygons:
        if fid[p.index] and not mir[p.index]: src[fid[p.index]] = {vid[me.loops[li].vertex_index]: A.data[li].uv.copy() for li in p.loop_indices}
    for p in me.polygons:
        if mir[p.index]:
            for li in p.loop_indices: A.data[li].uv = src[fid[p.index]][vid[me.loops[li].vertex_index]]
    me.vertices.foreach_set('co', ko.ravel()); me.update()


def near(s, *a): s.camera.data.clip_start = .002      # 코앞을 찍으니 카메라 앞을 안 자르게


def shots(path):
    """조각을 제자리에 놓고 여러 각도로"""
    P = {n: [o for o in bpy.data.objects if o.type == 'MESH' and o.vertex_groups.get('part_' + n)] for n in PARTS}; want = os.environ.get('SHOT', 'ds,tt,kk,aa,gb').split(','); d = os.path.splitext(path)[0]
    for n, L in P.items(): print('[jnc]', n, 'tris', sum(len(p.vertices) - 2 for o in L for p in o.data.polygons), 'mm', *['%.1f~%.1f' % (min(q), max(q)) for q in zip(*[((o.data.vertices[i].co - PARTS[n][1]) * 1000)[:] for o in L for i in range(0, len(o.data.vertices))])])
    for n in P:
        for o in P[n]: soft(o, 42); crease(o)
    bpy.app.handlers.render_pre.append(near); gr = obj('g', [(-3, -3, 0), (3, -3, 0), (3, 3, 0), (-3, 3, 0)], [(0, 1, 2, 3)], wood('gw'))
    def show(D, z=0):
        for n, L in P.items():
            for o in L: o.hide_render = n not in D; o.matrix_world = (D[n] @ Matrix.Translation(-PARTS[n][1])) if n in D else Matrix()
        gr.location.z = z
    T = lambda x=0, y=0, z=0, r=(0, 0, 0): Matrix.Translation((x * M_, y * M_, z * M_)) @ Euler([math.radians(q) for q in r]).to_matrix().to_4x4()
    def pv(tag, cam, look, fov=30, res=(1400, 1000), **k):
        preview(f'{d}_{tag}.png', [q * M_ for q in cam], [q * M_ for q in look], fov, res, 40, power=2.6, **k)
    if 'ds' in want:
        show({'dsm': T(0, 0, .5), 'dsb': T()}, -.05); pv('ds1', (-150, -230, 130), (0, 4, -14)); pv('ds2', (0, 10, 330), (0, 8, 0), 26, (1300, 1300), sun=(-.7, .5, .6)); pv('ds3', (-34, -62, 26), (0, 3, 9), 26); pv('ds4', (90, 180, 90), (0, 10, 5));
        gr.hide_render = True; show({'dsm': T()}); pv('ds5', (90, -90, -150), (0, 5, 0), 40, sun=(.3, -.5, -.8)); show({'dsm': T()}); pv('ds6', (0, -80, 18), (0, 0, 9), 30); pv('ds7', (-48, -66, 30), (0, 8, 10), 26); pv('ds8', (-70, 50, 80), (-20, 14, 10), 30); gr.hide_render = False
    if 'tt' in want: show({'ttb%d' % i: T(-51 + i * 34, 0, 13.5, (20, 15 * i - 20, 30 * i)) for i in range(4)}); pv('tt', (0, -190, 90), (0, 0, 11), 40, (1700, 700))
    if 'kk' in want: show({'kks0': T(-32), 'kks1': T(26), 'kkg': T(-32, -14), 'kkg1': T(26, -14)}); pv('kk', (0, -50, 200), (-2, 2, 0), 38, (1500, 1100)); pv('kk2', (-65, -30, 45), (-30, 24, 1), 42, (1300, 900))
    if 'aa' in want: show({'aal0': T(-32, 0, 0), 'aal1': T(32, 0, 24.6), 'ttb0': T(75, -20, 13.5)}); pv('aa', (0, -190, 120), (8, 0, 12), 40, (1500, 900)); show({'aal0': T(-32, 0, 24.6, (180, 0, 0)), 'aal1': T(32, 0, 24.6, (0, 0, 40))}); pv('aa2', (0, -120, 120), (0, 0, 14), 40, (1400, 900)); show({'aal0': T(0, 0, 24.6), 'aal1': T(0, 0, 24.6)}); pv('aa3', (0, -120, 40), (0, 0, 24), 36, (900, 900))
    if 'gb' in want: show({'gbr': T(-9, 0, 9.3, (0, 0, 35))}); pv('gb', (0, -45, 32), (-8, 0, 9), 40, (1200, 1000)); show({'gbr': T(-9, 0, 5.6, (80, 0, -20))}); pv('gb2', (0, -40, 40), (-8, 0, 3), 40, (1200, 1000))


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); random.seed(3); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    if prev: shots(A[-1])
    else: o = join(what, obs); soft(o, 42); crease(o); share(o); bake(o, what, 2048, 14, floor=False, keep_uv=True); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
