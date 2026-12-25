# 팽이에서 튀어나오는 청룡. 만화영화처럼 두 색으로 칠하고 굵은 테두리. 곧게 편 모양으로 만들고, 구불거리는 건 유니티 셰이더(Yong.shader)가 함
# 생김새는 고구려 무덤 벽화의 청룡에서: 뱀 비늘 몸, 다리 넷, 어깨에서 불꽃처럼 뻗은 날개, 뿔 둘, 부릅뜬 눈. 특정 만화랑 안 닮게 할 것
# 자리: 꼬리 끝이 x=0, 목이 x=H, 머리는 +x를 봄, 등이 +z
# 미리 보기: PV=폴더 ./run.sh yong.py yong   뽑기: ./run.sh yong.py yong
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from folk import *
H = 1.80; R_ = [(0, .009), (.16, .022), (.52, .042), (1.04, .058), (1.46, .053), (1.68, .041), (1.84, .036)]
def rad(x): return mono(R_, x)[0]


def way(o, mode=0, anc=0, fx=None, ol=1.0):
    """mode 0 몸 따라 휨, 1 머리에 붙음, 2 아래턱, 3 다리. fx는 끝으로 갈수록 나부끼는 정도"""
    me = o.data; n = len(me.vertices)
    for k, v in (('mode', [mode] * n), ('anc', [anc] * n), ('fx', fx or [0] * n)): me.attributes.new(k, 'FLOAT', 'POINT').data.foreach_set('value', v)
    o['ol'] = ol; return o


def blade(P, w, thin, axis, mat, mode=0, anc=0, flex=1.0, ol=.8, n=8, k=6):
    """불꽃 같은 갈기 한 가닥. axis 쪽으로 납작함"""
    P = [Vector(p) for p in P]; Q = []; m = len(P)
    for i in range(m - 1):
        a, b, c, d = P[max(i - 1, 0)], P[i], P[i + 1], P[min(i + 2, m - 1)]
        for j in range(k): t = j / k; Q.append(.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    Q.append(P[-1]); vs, fs, fx = [], [], []; m = len(Q); ax = Vector(axis).normalized()
    for i in range(m):
        t = i / (m - 1); T = (Q[min(i + 1, m - 1)] - Q[max(i - 1, 0)]).normalized(); W = T.cross(ax).normalized(); A = W.cross(T).normalized(); r = w * (.72 + .28 * math.sin(min(1, t * 2.4) * math.pi / 2)) * (1 - t ** 1.7) + .0008
        for j in range(n): a = j / n * TAU; vs.append(Q[i] + W * math.cos(a) * r + A * math.sin(a) * r * thin); fx.append(flex * t * t)
    for i in range(m - 1):
        for j in range(n): a, b = i * n + j, i * n + (j + 1) % n; fs.append((a, b, b + n, a + n))
    fs.append(tuple(range(n))[::-1]); fs.append(tuple(range((m - 1) * n, m * n))); o = obj('blade', vs, fs, mat); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free(); o.data.shade_smooth(); return way(o, mode, anc, fx, ol)


def spike(a, b, r, mat, mode, anc=0, c=None, ol=.6): return way(tube([a, c or Vector(a).lerp(Vector(b), .5), b], lambda t: r * (1 - t) + .0006, mat, n=8, smooth=3), mode, anc, ol=ol)


def yong():
    r = __import__('random').Random(5)
    def scale(g, u, v, base, shade):
        X = v / .027; k = g.math('FLOOR', X); a = g.math('FRACT', u * 15 + g.math('MODULO', k, 2.0) * .5) - .5; f = g.math('FRACT', X); d = g.math('ABSOLUTE', f - (a * a * 3.0 + .14)); top = g.step(g.math('ABSOLUTE', u - .5), .30, .27)
        ln = g.step(d, .15, .09) * top; return g.mix(base, '#1559b8', ln), g.mix(shade, '#0c2f78', ln)
    BL = toon('body', '#2c9cf0', '#1a56bd', scale, cut=.42); B = toon('blue', '#2c9cf0', '#1a56bd', cut=.42); BE = toon('belly', '#fff0b4', '#e0a658', cut=.40); RD = toon('red', '#ff5a2e', '#c4261c', cut=.40); OR = toon('orange', '#ffc23a', '#ee7a1c', cut=.40)
    IV = toon('ivory', '#fff6dc', '#d8b88a', cut=.40); GD = toon('gold', '#ffd84a', '#d98a1e', cut=.40); MO = toon('mouth', '#a3142a', '#6e0a22', cut=.4); TG = toon('tongue', '#ff6f86', '#cf3a5c', cut=.4); EY = toon('eye', '#fff27a', '#f0b52e', cut=.25); BK = toon('black', '#1a1016', '#1a1016')

    # 몸통
    m, n = 310, 26; vs, uv, fs = [], [], []
    for i in range(m + 1):
        x = (H + .03) * i / m; q = rad(x)
        for j in range(n + 1): a = j / n * TAU; vs.append((x, -math.sin(a) * q, -math.cos(a) * q * 1.06)); uv.append((j / n, x))
    for i in range(m):
        for j in range(n): a = i * (n + 1) + j; fs.append((a, a + n + 1, a + n + 2, a + 1))
    o = obj('body', vs, fs, BL, uvs=uv); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free(); o.data.shade_smooth(); way(o)
    # 배딱지. 한 장씩 겹침
    PT = .036; m, n = int((H - .06) / PT) * 4, 10; vs, fs = [], []
    for i in range(m + 1):
        x = .06 + PT * i / 4; s = (i % 4) / 3; q = rad(x) * (1.0 + .085 * s)
        for j in range(n + 1): a = (j / n - .5) * 2.25; e = 1 - .10 * abs(j / n - .5) ** 3 * 8 - (.05 if j in (0, n) else 0); vs.append((x - (.004 if i % 4 == 0 else 0), math.sin(a) * q * e, -math.cos(a) * q * e * 1.07))
    for i in range(m):
        for j in range(n): a = i * (n + 1) + j; fs.append((a, a + 1, a + n + 2, a + n + 1))
    o = obj('belly', vs, fs, BE, smooth=True); bm = bmesh.new(); bm.from_mesh(o.data); bm.normal_update()
    if sum(f.normal.z for f in bm.faces) > 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    bm.to_mesh(o.data); bm.free(); way(o, ol=.7)
    # 등지느러미
    x = .10
    while x < H - .02:
        q = rad(x); h = q * 1.15 + .008; blade([(x + .012, 0, q * .85), (x, 0, q + h * .55), (x - h * .75, 0, q + h * 1.05)], q * .42 + .003, .30, (0, 1, 0), RD, flex=.10, ol=.7, n=8, k=4); x += q * .85 + .012
    # 꼬리 불꽃
    for a, l, w, c in ((-34, .13, .017, OR), (32, .15, .018, OR), (-14, .19, .022, RD), (16, .20, .022, RD), (1, .24, .024, RD)): t = math.radians(a); blade([(.05, 0, 0), (.05 - l * .5, 0, math.sin(t) * l * .62), (.05 - l, 0, math.sin(t) * l * .75 + .02)], w, .35, (0, 1, 0), c, flex=.8)

    # 머리
    def h(x, y, z): return (H + x, y, z)
    P = [('b', h(.065, 0, .024), (.060, .044, .040)), ('b', h(.155, 0, .010), (.075, .034, .025)), ('b', h(.222, 0, .013), (.027, .031, .022)), ('c', h(-.05, 0, 0), h(.05, 0, .012), .033, .040)]
    for s in (1, -1): P += [('b', h(.238, s * .017, .027), (.013, .011, .011)), ('c', h(.060, s * .031, .056), h(.128, s * .027, .038), .015, .010), ('b', h(.045, s * .032, -.004), (.036, .020, .026)), ('c', h(.13, s * .024, -.006), h(.215, s * .022, -.004), .011, .010)]
    way(flesh('head', P, B, .0036, 5, .55), 1)
    J = [('b', h(.205, 0, -.040), (.020, .021, .012)), ('c', h(.035, 0, -.028), h(.19, 0, -.040), .016, .011)]
    for s in (1, -1): J.append(('c', h(.030, s * .026, -.022), h(.195, s * .013, -.038), .016, .011))
    way(flesh('jaw', J, B, .0036, 5, .55), 2)
    way(ball((.075, .024, .010), h(.125, 0, -.010), MO), 1, ol=.3); way(ball((.075, .020, .007), h(.115, 0, -.024), MO), 2, ol=.3); blade([h(.05, 0, -.018), h(.12, 0, -.012), h(.185, 0, -.016), h(.225, 0, -.004)], .014, .35, (0, 0, 1), TG, 2, flex=.0, ol=.6)
    for s in (1, -1):
        way(ball((.0195, .0125, .0165), h(.096, s * .036, .034), EY, rot=(0, .25, 0)), 1, ol=.9); way(ball((.0060, .0050, .0110), h(.103, s * .0465, .033), BK, rot=(0, .1, 0)), 1, ol=0); way(ball(.0030, h(.106, s * .0505, .039), IV), 1, ol=0)
        blade([h(.132, s * .040, .036), h(.105, s * .049, .050), h(.070, s * .050, .064), h(.040, s * .052, .074)], .0095, .55, (0, 1, .5), B, 1, flex=0, ol=1)      # 화난 눈꺼풀
        blade([h(.110, s * .043, .058), h(.060, s * .056, .082), h(-.010, s * .072, .090), h(-.080, s * .082, .118)], .015, .4, (0, 1, .4), OR, 1, flex=.35)                                 # 눈썹
        way(ball((.0045, .0040, .0045), h(.249, s * .018, .030), BK), 1, ol=0)
        # 뿔
        Q = [h(.044, s * .020, .058), h(.004, s * .036, .108), h(-.062, s * .054, .138), h(-.150, s * .058, .186)]; way(tube(Q, lambda t: .0118 * (1 - t) ** .7 + .0012, IV, n=10, smooth=7), 1); way(tube([h(-.050, s * .053, .134), h(-.082, s * .066, .122), h(-.128, s * .074, .130)], lambda t: .0078 * (1 - t) ** .8 + .001, IV, n=8, smooth=5), 1)
        # 이빨
        for i in range(6): t = i / 5; x = .092 + .118 * t; y = s * (.031 - .006 * t); L = .017 if i != 4 else .036; spike(h(x, y, -.008), h(x - .003, y * .96, -.010 - L), .0062 if i != 4 else .0085, IV, 1)
        for i in range(5): t = i / 4; x = .085 + .115 * t; y = s * (.027 - .011 * t); L = .015 if i != 4 else .027; spike(h(x, y, -.030), h(x - .002, y, -.026 + L), .0055 if i != 4 else .0070, IV, 2)
        # 수염
        blade([h(.226, s * .030, .004), h(.262, s * .070, .012), h(.230, s * .130, .052), h(.120, s * .170, .040), h(.000, s * .185, .090), h(-.110, s * .180, .080)], .0062, .8, (0, 0, 1), GD, 1, flex=1.0, k=8)
        blade([h(.060, s * .030, -.040), h(.030, s * .040, -.080), h(-.030, s * .044, -.105)], .012, .4, (0, 1, 0), OR, 2, flex=.3)
    for y, l in ((0, .10), (.012, .075), (-.012, .075)): blade([h(.195, y, -.046), h(.180, y * 1.5, -.075), h(.150 - l * .5, y * 2, -.075 - l * .6)], .010, .5, (0, 1, 0), OR, 2, flex=.4)
    # 갈기. 두 겹
    for L, cnt, x0, w, c in ((.20, 15, -.030, .023, RD), (.13, 12, .005, .018, OR)):
        for i in range(cnt):
            a = (i / (cnt - 1) - .5) * math.radians(290); d = Vector((0, math.sin(a), math.cos(a))); l = L * r.uniform(.85, 1.15) * (1 - .25 * abs(a) / 2.5); b = Vector(h(x0, 0, .006)); blade([b + d * .026 + Vector((.02, 0, 0)), b + d * (.052 + l * .16) + Vector((-l * .32, 0, 0)), b + d * (.060 + l * .30) + Vector((-l * .75, 0, 0)), b + d * (.056 + l * .52) + Vector((-l * 1.1, 0, 0))], w, .38, d, c, 1, flex=.40)

    # 다리 넷이랑 어깨 날개
    for X, k, ph in ((1.42, 1.25, 0), (.72, 1.15, 1)):
        for s in (1, -1):
            q = rad(X); V = lambda x, y, z: Vector((X + x * k, s * (q * .55 + y * k), z * k)); hip, kn, an = V(0, 0, -.012), V(-.040, .052, -.042), V(.022, .070, -.092); foot = V(.036, .072, -.100)
            Q = [('b', V(-.006, .012, -.014), (.036 * k, .022 * k, .028 * k)), ('c', hip, kn, .023 * k, .0165 * k), ('c', kn, an, .0165 * k, .0115 * k), ('b', foot, (.019 * k, .017 * k, .011 * k))]; T = []
            for a in (-30, 0, 30): e = foot + Vector((math.cos(math.radians(a)) * .040 * k, math.sin(math.radians(a)) * .040 * k, -.004 * k)); Q.append(('c', foot, e, .0088 * k, .0072 * k)); T.append((e, e + (e - foot) * .80 + Vector((0, 0, -.018 * k))))
            e = foot + Vector((-.030, 0, -.002)) * k; Q.append(('c', foot, e, .0080 * k, .0062 * k)); T.append((e, e + Vector((-.020, 0, -.014)) * k)); an_ = X + (.0005 if s > 0 else -.0005)
            way(flesh('leg', Q, B, .0036, 4, .5), 3, an_)
            for a, b in T: spike(a, b, .0072 * k, IV, 3, an_, c=a.lerp(b, .55) + Vector((0, 0, .006 * k)))
            for j, (l, w, c) in enumerate(((.085, .013, OR), (.060, .010, RD))): b = kn + Vector((0, 0, -.004 - .014 * j)); blade([b, b + Vector((-l * .5, s * .010, .014 - .010 * j)), b + Vector((-l, s * .012, .036 - .012 * j))], w, .4, (0, 1, 0), c, 3, an_, flex=.3)
    for s in (1, -1):
        for i, (l, up, w, c) in enumerate(((.17, .52, .019, OR), (.24, .42, .024, RD), (.29, .26, .026, RD), (.22, .10, .021, OR))): b = Vector((1.47 - .012 * i, s * .026, .022 - .010 * i)); d = Vector((-.80, s * .62, up)).normalized(); blade([b, b + d * l * .35 + Vector((.02, s * .02, .01)), b + d * l * .75 + Vector((0, 0, .012)), b + d * l + Vector((-.03, 0, .045))], w, .32, (0, .35 * s, 1), c, 0, flex=.55)


if __name__ == '__main__':
    A = args(); prev = A[0] == 'preview'; reset(); yong()
    if prev:
        objs = [o for o in bpy.data.objects if o.type == 'MESH']; outline(objs, .0024); p = A[-1]
        for o in bpy.data.objects: o.location.z += .5
        for k, (c, l, f) in {'all': ((.7, -2.6, .95), (.72, 0, .52), 36), 'head': ((1.62, -.62, .60), (1.36, 0, .53), 38), 'front': ((1.95, -.34, .44), (1.38, 0, .52), 36), 'other': ((.98, .55, .78), (1.22, 0, .52), 44)}.items(): shoot(p.replace('.png', f'_{k}.png'), Vector(c), Vector(l), f, (1100, 620))
    else:
        for o in [o for o in bpy.data.objects if o.type == 'MESH']:
            me = o.data; k = o.get('ol', 1.0); me.shade_smooth(); ol = me.uv_layers.new(name='ol', do_init=False); me.attributes.new('ball', 'FLOAT', 'POINT')
            for li, l in enumerate(me.loops): ol.data[li].uv = (k * (.80 + .4 * mnoise.noise(me.vertices[l.vertex_index].co * 30)), .42)
        o = join('yong'); me = o.data; fu = me.uv_layers.new(name='face', do_init=False); mo, an, fx = (me.attributes[k].data for k in ('mode', 'anc', 'fx'))
        for li, l in enumerate(me.loops): v = l.vertex_index; fu.data[li].uv = (mo[v].value + min(.9, fx[v].value * .9), an[v].value)
        bake(o, 'yong', 2048, 8, floor=False, kinds=(('EMIT', '_e1', 'C', 1, 94), ('EMIT', '_e2', 'S', 1, 94))); finish(o, 0); o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new('yong')); o.data.polygons.foreach_set('material_index', [0] * len(o.data.polygons)); export('yong', [o])
