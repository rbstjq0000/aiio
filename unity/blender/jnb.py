# 문방구 장난감 셋(jnb). 태엽 병아리(tb*), 뒤로 당겼다 놓는 태엽차(tc*), 꽁무니 눌러 튀기는 개구리(gg*). 앞이 -y
# 미리 보기: PV=폴더 ./run.sh jnb.py jnb (조립한 모양 여러 장. ONLY=병아리|차|개구리)   뽑기: ./run.sh jnb.py jnb
# 모양은 칸마다 겉까지 거리를 셈해서(mm) 녹여 붙이고 openvdb로 겉만 떠냄. 칠, 이음선, 솜털 결은 재질에서 돋음(높이도 mm)
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys import *
import openvdb
R = random.Random(52); F = np.float32
PREV = 'preview' in args(); L = [(0, 0, 0)]      # L은 지금 짜는 조각을 벌려 둔 거리(m). 재질이 자리를 볼 때 뺌


# ── 거리로 짜는 모양 ── 단위 mm
def smin(a, b, k): h = np.maximum(k - np.abs(a - b), 0) / k; return np.minimum(a, b) - h * h * k * .25
def smax(a, b, k): return -smin(-a, -b, k)
def turn(P, c, r):
    q = [P[i] - c[i] for i in range(3)]
    if r == (0, 0, 0): return q
    m = np.array(Euler(r).to_matrix().transposed(), F); return [m[i, 0] * q[0] + m[i, 1] * q[1] + m[i, 2] * q[2] for i in range(3)]
def ell(P, c, r, rot=(0, 0, 0)):
    q = turn(P, c, rot); r = [F(t) for t in r]; a = np.sqrt(sum((t / s) ** 2 for t, s in zip(q, r))); b = np.sqrt(sum((t / s / s) ** 2 for t, s in zip(q, r))); return a * (a - 1) / np.maximum(b, 1e-6)
def rb(P, c, h, r, rot=(0, 0, 0)):
    q = [np.abs(t) - (s - r) for t, s in zip(turn(P, c, rot), h)]; return np.sqrt(sum(np.maximum(t, 0) ** 2 for t in q)) + np.minimum(np.maximum(np.maximum(q[0], q[1]), q[2]), 0) - r
def cap(P, a, b, ra, rb_=None):
    rb_ = ra if rb_ is None else rb_; a, b = np.array(a, F), np.array(b, F); d = b - a; h = np.clip(sum((P[i] - a[i]) * d[i] for i in range(3)) / (d @ d), 0, 1); return np.sqrt(sum((P[i] - a[i] - d[i] * h) ** 2 for i in range(3))) - (ra + (rb_ - ra) * h)
def rod(P, c, r, h, ax=0): u, v = [i for i in range(3) if i != ax]; return np.maximum(np.sqrt((P[u] - c[u]) ** 2 + (P[v] - c[v]) ** 2) - r, np.abs(P[ax] - c[ax]) - h)
def poly(A, B, pts, r=0):
    """여러모꼴까지 거리. r만큼 부풀려 모서리를 둥글림"""
    d = np.full(np.broadcast(A, B).shape, 1e9, F); s = np.ones_like(d); n = len(pts)
    for i in range(n):
        (ax, ay), (bx, by) = pts[i], pts[i - 1]; ex, ey = bx - ax, by - ay; wx, wy = A - ax, B - ay; t = np.clip((wx * ex + wy * ey) / (ex * ex + ey * ey), 0, 1); d = np.minimum(d, (wx - ex * t) ** 2 + (wy - ey * t) ** 2)
        c1, c2, c3 = B >= ay, B < by, ex * wy > ey * wx; s = np.where((c1 & c2 & c3) | (~c1 & ~c2 & ~c3), -s, s)
    return s * np.sqrt(d) - r
def seg(A, B, *pts):
    """꺾은선까지 거리"""
    d = 1e9
    for (ax, ay), (bx, by) in zip(pts, pts[1:]): ex, ey = bx - ax, by - ay; t = np.clip(((A - ax) * ex + (B - ay) * ey) / (ex * ex + ey * ey), 0, 1); d = np.minimum(d, np.hypot(A - ax - ex * t, B - ay - ey * t))
    return d
def half(pts): return pts + [(-x, y) for x, y in pts[::-1]]


def carve(name, fn, lo, hi, h, faces, mat, attr=None, hide=None):
    """fn(P)이 0인 겉을 떠서 faces만큼 줄이고, 꼭짓점을 겉에 다시 붙이고, 빛 방향은 거리에서 바로 뽑음"""
    n = [int(math.ceil((b - a) / h)) + 1 for a, b in zip(lo, hi)]; ax = [F(a) + np.arange(k, dtype=F) * F(h) for a, k in zip(lo, n)]; P = [ax[0][:, None, None], ax[1][None, :, None], ax[2][None, None, :]]; d = np.broadcast_to(fn(P), n).astype(F)
    g = openvdb.FloatGrid(h * 3); g.copyFromArray(np.clip(d, -h * 3, h * 3)); v, q = g.convertToQuads(0.0); o = obj(name, v * h + np.array(lo), [tuple(t) for t in q], mat)
    bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.triangulate(bm, faces=bm.faces); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free()
    md = o.modifiers.new('d', 'DECIMATE'); md.ratio = min(1, faces / len(o.data.polygons)); apply(o)
    k = len(o.data.vertices); v = np.empty(k * 3, F); o.data.vertices.foreach_get('co', v); v = v.reshape(-1, 3)
    def at(p, a=d):
        t = (p - np.array(lo, F)) / h; t = np.clip(t, 0, np.array(n) - 1.001); i = t.astype(int); f = t - i; r = 0
        for c in range(8): e = [(c >> j) & 1 for j in range(3)]; r = r + a[i[:, 0] + e[0], i[:, 1] + e[1], i[:, 2] + e[2]] * np.prod([f[:, j] if e[j] else 1 - f[:, j] for j in range(3)], axis=0)
        return r
    def grad(p, e=h * .9): return np.stack([at(p + np.eye(3, dtype=F)[j] * e) - at(p - np.eye(3, dtype=F)[j] * e) for j in range(3)], 1)
    for _ in range(2): m = grad(v); l = np.maximum(np.linalg.norm(m, axis=1, keepdims=True), 1e-6); v = v - np.clip(at(v)[:, None], -h, h) * m / l
    m = grad(v); m /= np.maximum(np.linalg.norm(m, axis=1, keepdims=True), 1e-6)
    if attr:
        for nm, fa in attr.items(): a = o.data.attributes.new(nm, 'FLOAT', 'POINT'); a.data.foreach_set('value', at(v, np.broadcast_to(fa(P), n).astype(F)).astype(F))
    o.data.vertices.foreach_set('co', (v * F(.001)).ravel().astype(F)); o.data.update(); o.data.shade_smooth(); 
    k = len(o.data.polygons); fn_ = np.empty(k * 3, F); o.data.polygons.foreach_get('normal', fn_); fn_ = np.repeat(fn_.reshape(-1, 3), 3, 0); vi = np.empty(k * 3, int); o.data.loops.foreach_get('vertex_index', vi); ln = m[vi]; bad = (ln * fn_).sum(1) < .62; ln[bad] = fn_[bad]; o.data.normals_split_custom_set([tuple(t) for t in ln.tolist()])      # 각진 데는 면을 따름
    if hide: veil(o, *hide)
    return o


def veil(o, x0, y0, x1, y1, z0, z1, up=-1):
    """딴 조각에 덮여 안 보이는 면을 오려 냄. 그림 자리를 아끼려고. mm"""
    bm = bmesh.new(); bm.from_mesh(o.data); K = .001; ok = lambda f: f.normal.z * up > .7 and z0 * K < f.calc_center_median().z < z1 * K
    for co, no in (((x0, 0, 0), (1, 0, 0)), ((x1, 0, 0), (1, 0, 0)), ((0, y0, 0), (0, 1, 0)), ((0, y1, 0), (0, 1, 0))): f = [q for q in bm.faces if ok(q)]; bmesh.ops.bisect_plane(bm, geom=list({e for q in f for e in q.edges} | {v for q in f for v in q.verts}) + f, plane_co=Vector(co) * K, plane_no=no, dist=1e-7)
    bmesh.ops.delete(bm, geom=[q for q in bm.faces if ok(q) and x0 * K < q.calc_center_median().x < x1 * K and y0 * K < q.calc_center_median().y < y1 * K], context='FACES'); bmesh.ops.triangulate(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free()
def lid(objs):
    """속에 묻힌 윗면 떼기"""
    for o in objs:
        bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.delete(bm, geom=[q for q in bm.faces if q.normal.z > .9], context='FACES'); bm.to_mesh(o.data); bm.free()


def spread(o, res=2048):
    """펴기. 자주 보는 데는 그림 자리를 넓게, 밑판이나 속은 좁게"""
    unwrap(o, angle=74, margin=0); me = o.data; g = {v.index: v.name[5:] for v in o.vertex_groups}; own = [g[v.groups[0].group] for v in me.vertices]; uv = me.uv_layers['atlas'].data; W = dict(tbm=1.35, tcw=1.35, tbk=.9, ggt=.8)
    for p in me.polygons:
        n = own[p.vertices[0]]; k = W.get(n, 1.0); mt = me.materials[p.material_index].name; c = (p.center - PARTS[n][1]) * 1000
        if mt.startswith('tcb'): k = .72
        if n[:3] == 'gga' and (p.normal.z < -.3 or abs(c.x) < 8.5 and abs(c.y - 2) < 12 and p.normal.dot(c - Vector((0, 2, 4))) < 0): k = .55
        if n == 'tbf0' and p.normal.z < -.5 or n == 'tbf1' and p.normal.z < -.5: k = .7
        for i in p.loop_indices: uv[i].uv = uv[i].uv * k
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT'); bpy.ops.uv.select_all(action='SELECT'); bpy.ops.uv.pack_islands(rotate=True, scale=True, margin_method='FRACTION', margin=5 / res, shape_method='CONCAVE'); bpy.ops.object.mode_set(mode='OBJECT')


# ── 재질 ── 자리를 mm로 봄
def mg(name): g = Graph(name); g._pos = g.sc((1000, 1000, 1000), off=tuple(-1000 * t for t in L[0])); return g
def absl(g, a): return g.math('ABSOLUTE', a)
def dist(g, *q): s = q[0] * q[0]; s = s + q[1] * q[1]; s = s + q[2] * q[2] if len(q) > 2 else s; return g.math('SQRT', s)
def attr(g, n): return S(g, g.n('Attribute', attribute_name=n, attribute_type='GEOMETRY').outputs['Fac'])
def pic(g, arrs, ext, u, v):
    """숫자 석 장을 그림으로 붙임. ext는 (u0, v0, u1, v1) mm"""
    h, w = arrs[0].shape; a = np.ones((h, w, 4), F); 
    for i, q in enumerate(arrs): a[..., i] = q
    im = bpy.data.images.new('pic', w, h, float_buffer=True, alpha=False); im.colorspace_settings.name = 'Non-Color'; im.pixels.foreach_set(a.ravel()); im.update(); im.pack()
    x = g.n('TexImage', interpolation='Cubic', extension='EXTEND'); x.image = im; g.put(g.vec((u - ext[0]) / (ext[2] - ext[0]), (v - ext[1]) / (ext[3] - ext[1]), 0), x.inputs[0]); return g.xyz(S(g, x.outputs[0])) if len(arrs) > 1 else [S(g, x.outputs[0])]
def grid(ext, k=10): return np.meshgrid(np.linspace(ext[0], ext[2], int((ext[2] - ext[0]) * k), dtype=F), np.linspace(ext[1], ext[3], int((ext[3] - ext[1]) * k), dtype=F))
def sp(g, d, amt=.22, w=.07, sc=.7, at=0): return g.step(d + (g.noise(sc, 3, .6) - .5) * (amt * 2), at + w, at - w)      # 붓이나 찍개로 칠한 테두리. 살짝 삐뚤
def light(c, k): r = [int(c[i:i + 2], 16) for i in (1, 3, 5)]; return '#%02x%02x%02x' % tuple(int(t + (255 - t) * k) for t in r)
def dark(c, k): r = [int(c[i:i + 2], 16) for i in (1, 3, 5)]; return '#%02x%02x%02x' % tuple(int(t * (1 - k)) for t in r)
class Pla:
    """싸구려 사출 플라스틱. 결, 긁힌 데, 때. 위에 칠을 얹고 done"""
    def __init__(s, name, c, seed=0, rough=.27, dirt=.35, wear=.4):
        g = s.g = mg(name); s.c = c; s.dirt = dirt; s.wear = wear; big = g.noise(.09, 3, v=g.sc((1, 1, 1), off=(seed * 7.3, seed * 3.1, 0))); fine = g.noise(1.1, 4); sw = g.noise(1, 3, .6, v=g.sc((.22, 2.6, 1.3), off=(seed * 5, 0, 0), v=g.warp(1.2, .22))); s.scr = g.step(sw, .695, .73)
        s.col = g.mix(g.mix(dark(c, .10), c, g.step(big, .32, .62)), light(c, .22), s.scr * .55); s.rough = rough + fine * .10 + s.scr * .18; s.h = fine * .012 - s.scr * .012; s.metal = 0
    def paint(s, m, c, rough=None, h=.03, metal=None):
        s.col = s.g.mix(s.col, c, m)
        if rough is not None: s.rough = s.rough * (1 - m) + (rough + s.scr * .15) * m
        if metal is not None: s.metal = m * metal + (s.metal * (1 - m) if isinstance(s.metal, S) else 0)
        s.h = s.h + m * h; return s
    def line(s, d, w=.16, h=-.22, c=None, k=.45): m = s.g.step(d, w * 1.5, w * .5); s.h = s.h + m * h; s.col = s.g.mix(s.col, c or dark(s.c, .55), m * k); return s
    def done(s, bev=.00025):
        g = s.g; s.col = g.mix(s.col, '#3a2b1e', g.step(g.dirt(.0030), .42, .98) * s.dirt); s.col = g.mix(s.col, light(s.c, .5), g.edge(.0005, .5, .50, .74) * s.wear); return g.done(s.col, s.rough, s.metal, s.h, .001, bev)
def plain(name, c, *a, **k): return bpy.data.materials.get(name) or Pla(name, c, *a, **k).done()
def chrome(name='jnst', c='#b9bdc0', rough=.24): return bpy.data.materials.get(name) or Pla(name, c, 3, rough, .5, .3).paint(1, c, rough, 0, 1).done()


def ink(s, size, ext, k=20, at=(0, 0)):
    """글씨를 그림으로. 글꼴 모양을 세모로 받아서 칸을 칠함"""
    c = bpy.data.curves.new('t', 'FONT'); c.body = s; c.size = size; c.align_x = c.align_y = 'CENTER'; c.resolution_u = 4; c.font = bpy.data.fonts.load('C:/Windows/Fonts/NanumGothicExtraBold.ttf' if os.path.exists('C:/Windows/Fonts/NanumGothicExtraBold.ttf') else 'C:/Windows/Fonts/malgunbd.ttf', check_existing=True); o = bpy.data.objects.new('t', c); bpy.context.collection.objects.link(o); bpy.context.view_layer.update(); me = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); bpy.data.objects.remove(o); me.calc_loop_triangles()
    v = np.array([(p.co.x, p.co.y) for p in me.vertices]); mid = (v.max(0) + v.min(0)) / 2; v = v - mid + np.array(at); A, B = grid(ext, k * 2); m = np.zeros(A.shape, bool); dx = A[0, 1] - A[0, 0]; dy = B[1, 0] - B[0, 0]
    for t in me.loop_triangles:
        p = v[list(t.vertices)]; i0, j0 = np.floor((p.min(0) - ext[:2]) / (dx, dy)).astype(int); i1, j1 = np.ceil((p.max(0) - ext[:2]) / (dx, dy)).astype(int) + 1; sl = (slice(max(j0, 0), max(j1, 0)), slice(max(i0, 0), max(i1, 0))); a, b = A[sl], B[sl]; e = [(p[(i + 1) % 3][0] - p[i][0]) * (b - p[i][1]) - (p[(i + 1) % 3][1] - p[i][1]) * (a - p[i][0]) for i in range(3)]; m[sl] |= ((e[0] >= 0) & (e[1] >= 0) & (e[2] >= 0)) | ((e[0] <= 0) & (e[1] <= 0) & (e[2] <= 0))
    bpy.data.meshes.remove(me); h, w = [q // 2 * 2 for q in m.shape]; return m[:h, :w].reshape(h // 2, 2, w // 2, 2).mean((1, 3)).astype(F)


# ── 조각 ── 뽑을 땐 멀찍이 벌려 굽고, 미리 보기에서는 PUT 자리에 조립해서 놓음
PUT = {}
class Pt:
    def __init__(s, n, i): s.n = n; s.l = (0, 0, 0) if PREV else (i % 4 * .25, i // 4 * .25, 0)
    def __enter__(s): L[0] = s.l; s.r = rec(); s.r.__enter__(); return s
    def __exit__(s, *a):
        s.r.__exit__(*a)
        if a[0]: return
        for o in s.r.o:
            if not o.data.has_custom_normals: o.data.set_sharp_from_angle(angle=math.radians(42))
        v = np.array([tuple(p.co) for o in s.r.o for p in o.data.vertices]) * 1000; print('[jnb] %s 크기 %s 아래 %s 위 %s 세모 %d' % (s.n, (v.max(0) - v.min(0)).round(1), v.min(0).round(1), v.max(0).round(1), sum(len(p.vertices) - 2 for o in s.r.o for p in o.data.polygons)))
        if not PREV: part(s.n, s.r.o, (0, 0, 0), s.l); return
        for o in s.r.o:
            for i, (at, rz) in enumerate(PUT.get(s.n, [])): c = o.copy() if i else o; i and bpy.context.collection.objects.link(c); c.location = Vector(at) * .001; c.rotation_euler = (0, 0, rz)
def mm_(objs): return move(objs, k=.001)
def screw(x, y, z, up=-1, r=1.5):
    """십자 나사. up=-1이면 밑에서 보임"""
    st = chrome(); dk = plain('jndk', '#1b1b1e', 5, .5); s = up; q = [(0, z + s * .35), (r * .55, z + s * .33), (r * .92, z + s * .12), (r, z - s * .1), (r, z - s * .5)]; o = [lathe(q if s < 0 else q, (x, y, 0), st, 16)]; a = R.uniform(0, 1.5); o += [box((r * 1.25, r * .26, .24), (x, y, z + s * .26), dk, (0, 0, a + t), bev=0) for t in (0, pi / 2)]; return o
pi = math.pi


# ══ 태엽 병아리 ══
HOLE = (15.3, 3.0, 7.6)      # 태엽 구멍. 열쇠 원점은 이 자리
def down():
    """솜털 결. 앞에서 뒤로 누운 짧은 털 뭉치를 겹겹이. 가로가 도는 각, 세로가 앞에서부터 벌어진 각"""
    H, W = 1024, 2048; a = np.zeros((H, W), F); q = random.Random(8); rows = 24
    for j in range(rows, 0, -1):
        th = j / (rows + .5) * pi; s = max(math.sin(th), .12); n = max(5, round(s * 40)); wd = TAU / n * .62
        for i in range(n):
            c = (i + (j % 2) * .5 + q.uniform(-.2, .2)) / n * TAU; t0 = th + q.uniform(-.03, .03); ln = pi / rows * q.uniform(1.7, 2.3); wd_ = wd * q.uniform(.8, 1.1); lean = q.uniform(-.25, .25) * wd_
            j0, j1 = int((t0 - ln * .55) / pi * H), int((t0 + ln * .5) / pi * H) + 1; i0, i1 = int((c - wd_) / TAU * W) - 2, int((c + wd_) / TAU * W) + 2; J = np.arange(max(j0, 0), min(j1, H)); I = np.arange(i0, i1); t = ((J + .5) / H * pi - (t0 - ln * .5)) / ln; t = np.clip(t, 0, 1)[:, None]; x = ((I + .5) / W * TAU - c - lean * t * 1.0) / wd_; w = np.sqrt(np.clip(1 - np.abs(t * 1.55 - .55) ** 2.6, 0, 1)) * (1 - .25 * t); e = np.clip(1 - (x / np.maximum(w, .02)) ** 2, 0, 1)
            v = (.25 + .75 * t ** 1.2) * np.sqrt(e) - .16 * np.exp(-(x / .12) ** 2) * (t < .9); ii = np.ix_(J, I % W); a[ii] = np.maximum(a[ii], v)
    return a


def tb_body(P):
    X, Y, Z = P; A = [np.abs(X), Y, Z]; body = ell(P, (0, 1, 14), (17, 16.2, 14.2)); head = ell(P, (0, -2.6, 29.4), (15, 13.8, 12.6)); d = smin(body, head, 3.2)
    d = smin(d, ell(P, (0, 16.2, 17.5), (6.2, 5.2, 3.0), (-.75, 0, 0)), 3.0)      # 꽁지
    d = smin(d, cap(P, (0, 18.5, 20.5), (0, 20.6, 23.2), 1.9, .9), 1.4); d = smin(d, cap(A, (2.2, 18, 19.8), (3.4, 19.6, 21.9), 1.7, .8), 1.2)
    d = smin(d, ell(A, (8.6, -12.2, 26.0), (4.6, 3.6, 3.6)), 3.0)      # 볼
    for a, b, r in (((0, -3, 41), (.9, -5.2, 44.4), 1.5), ((.4, -1.6, 41), (2.9, -.6, 44.0), 1.4), ((-.4, -1.4, 41), (-2.2, .8, 43.4), 1.4)): d = smin(d, cap(P, a, b, r, .65), 1.0)      # 정수리 털
    return d
def tb_wing(P):
    A = [np.abs(P[0]), P[1], P[2]]; w = ell(A, (15.4, .5, 17.6), (3.5, 7.6, 5.9), (.35, 0, .10))
    for i, (y, z, l) in enumerate(((8.0, 21.6, 3.9), (8.9, 18.2, 4.0), (7.0, 15.0, 3.7))): w = smin(w, ell(A, (15.0 - i * .15, y, z), (2.7 - .15 * i, l + .6, 2.0), (.42 - i * .20, 0, .12)), .7)
    for i in range(2): w = smax(w, -(cap(A, (18.6, -1.5, 18.6 - i * 2.6), (17.6, 6.5, 20.4 - i * 3.0), .45, .6)), .5)      # 깃 사이 골
    return w
def tb(P):
    d = smin(tb_body(P), tb_wing(P), .8); E = [np.abs(P[0]), P[1], P[2]]; d = smin(d, ell(E, (6.3, -14.1, 31.2), (3.4, 1.5, 4.1), (-.10, 0, .42)), .5)      # 눈 자리를 살짝 돋움
    d = smin(d, rod(P, (HOLE[0] - 2.6, HOLE[1], HOLE[2]), 3.9, 3.6), .8); d = smax(d, -rod(P, (17, HOLE[1], HOLE[2]), 2.9, 4.5), .3); d = smax(d, 2.6 - P[2], .8)
    return smax(d, -rb(P, (0, 1, 2), (7.35, 9.05, 3), .5), .3)


def m_chick():
    p = Pla('tbm', '#ffc60a', 2, .30, .32, .25); g = p.g; x, y, z = g.xyz(); wing = g.step(attr(g, 'wing'), .7, -.1); up = g.step(z + y * .10, 21.0, 22.2); T = down()
    def tuft(c, tilt):
        a, b, e = x - c[0], y - c[1], z - c[2]; f = b * -math.cos(tilt) + e * math.sin(tilt); u = b * math.sin(tilt) + e * math.cos(tilt); th = g.math('ARCCOSINE', f / g.mx(dist(g, a, b, e), .1)); ph = g.math('ARCTAN2', a, u); return pic(g, [T], (-pi, 0, pi, pi), ph, th)[0]
    face = g.step(dist(g, x * .62, z - 29.5), 6.2, 9.5); face = g.mx(face, g.step(y, -9.5, -6)); seam = absl(g, x + (g.noise(.05, 2) - .5) * .3); t = (tuft((0, -2.6, 29.4), .1) * up + tuft((0, 1, 14), .55) * (1 - up)) * (1 - wing) * face; ring = dist(g, y - HOLE[1], z - HOLE[2]); t = t * g.mx(g.step(ring, 4.0, 5.2), g.step(x, 9, 8))
    p.h = p.h + t * .75; p.col = g.mix(p.col, '#ffd94a', g.step(t, .55, .95) * .50); p.col = g.mix(p.col, '#f0a200', g.step(t, .42, .05) * .60 * (1 - wing) * face); p.col = g.mix(p.col, '#fdb600', wing * .5)
    p.h = p.h + g.step(seam, .20, .07) * .16; p.col = g.mix(p.col, '#ffe27a', g.step(seam, .16, .06) * .5)      # 두 쪽을 붙인 이음선
    ax = absl(g, x); front = g.step(y, -6, -7); ck = g.step(dist(g, (ax - 10.4) * .85, z - 25.6), 3.6, .6) * front; p.col = g.mix(p.col, '#ff7a4a', ck * .50)
    bk = dist(g, x * .60, (z - 26.6) * 1.12); p.paint(g.step(bk + (g.noise(.6, 3) - .5) * .8, 2.95, 2.75) * front, '#f5711a', .3, .02)      # 부리 칠이 옆으로 조금 번짐
    ex = ax - 6.35; ez = z - 31.2; sl = ex * .10; e = dist(g, (ex + ez * .06) * 1.22, ez) ; p.paint(sp(g, e, .16, .06, .5, 3.95) * front, '#0f0d10', .10, .05)
    # 하얀 점은 양쪽 다 화면 왼쪽 위. 찍개로 찍어서 눈마다 조금씩 어긋남
    for cx, cz, r in ((-6.35 + -1.05, 32.9, 1.30), (6.35 - .80, 32.75, 1.30), (-6.35 + 1.15, 29.5, .62), (6.35 + 1.25, 29.4, .62)): p.paint(sp(g, dist(g, x - cx, z - cz), .10, .05, .9, r) * front, '#fbfaf4', .22, .03)
    return p.done()


def beak(m):
    def f(P):
        X, Y, Z = P; ww = np.clip((Y + 20.9) / 5.6, .004, 1.3) ** .62 * 4.5; hh = ww * .74; up = np.maximum((np.hypot(X / ww, (Z - 26.7) / hh) - 1) * hh, -(Y + 20.88)); up = smax(up, 26.55 - Z - (Y + 16) * .04, .5); w2 = np.clip((Y + 19.7) / 5.0, .004, 1.3) ** .62 * 3.9; lo = np.maximum((np.hypot(X / w2, (Z - 26.3) / (w2 * .66)) - 1) * w2 * .66, -(Y + 19.68)); lo = smax(lo, Z - 26.2 - (Y + 16) * .08, .4); d = smin(up, lo, .35)
        for s in (-1, 1): d = smax(d, -ell(P, (s * 1.0, -18.0, 29.0), (.38, .8, .7), (.45, 0, 0)), .25)
        return d
    return carve('beak', f, (-6, -23, 22), (6, -9, 32), .16, 700, m)


def chick():
    wh = plain('tbw', '#f1eee4', 4, .34, .55); sh = plain('tbo', '#ff7d14', 6, .28, .4)
    with Pt('tbm', 0):
        carve('tbm', tb, (-20, -20, 0), (20, 24, 47), .27, 9000, m_chick(), {'wing': lambda P: tb_wing(P) - np.minimum(tb_body(P), 0)}, hide=(-7, -7.7, 7, 9.7, 3, 6)); beak(sh)
        with rec() as r:      # 배 아래 태엽 상자. 두 쪽을 맞물린 자국, 나사, 들여다보이는 톱니
            box((13.6, 17.0, 7.2), (0, 1, 1.5), wh, bev=.8, seg=2); box((14.4, 17.8, 1.2), (0, 1, 2.5), wh, bev=.25, seg=1); [cyl(1.9, 1.5, (s * 7.2, 0, 0), wh, (0, pi / 2, 0), n=20, bev=.25) for s in (-1, 1)]; [cyl(.85, 1.4, (s * 8.1, 0, 0), chrome(), (0, pi / 2, 0), n=12, bev=.15) for s in (-1, 1)]
            for x, y in ((-4.6, -5.4), (4.6, 7.4)): lathe([(2.3, -2.0), (2.3, -2.45), (1.75, -2.45), (1.6, -1.6)], (x, y, 0), wh, 18); screw(x, y, -2.2, -1, 1.45)
            dk = plain('jndk', '#1b1b1e', 5, .5); box((5.4, 3.4, .5), (-2.6, 4.2, -2.0), dk, bev=.1); [box((.8, 3.0, .7), (-4.6 + i * 1.3, 4.2, -2.1), wh, (0, .5, 0), bev=.12) for i in range(4)]; box((6.0, .5, .5), (1.4, -1.6, -2.15), wh, bev=.12); box((6.0, .5, .5), (1.4, .4, -2.15), wh, bev=.12); box((.5, 2.4, .5), (4.3, -.6, -2.15), wh, bev=.12)
            lathe([(1.35, 0), (1.35, .9), (1.7, 1.15), (2.75, 1.15), (3.0, .85), (3.0, -2.2), (1.35, -2.2)], (HOLE[0], HOLE[1], HOLE[2]), wh, 28, (0, pi / 2, 0)); lathe([(1.4, -2.0), (0, -2.0)], (HOLE[0], HOLE[1], HOLE[2]), dk, 16, (0, pi / 2, 0)); box((3.2, 1.1, 1.1), (HOLE[0] - 1.4, HOLE[1], HOLE[2]), chrome(), (.3, 0, 0), bev=.12)
        lid([q for q in r.o if q.name.startswith('box')][:2]); mm_(r.o)
    for k, s in ((0, 1), (1, -1)):
        def foot(P, s=s):
            X, Y, Z = [P[0] * s, P[1], P[2]]; Q = [X, Y, Z]; pl = 1e9; a0 = .16
            tips = [(-3.4, -11.6), (1.6, -13.6), (6.6, -11.4)]; web = poly(X, Y, [(-2.0, 3.6), (-3.8, -8.8), (-1.4, -9.2), (1.5, -11.4), (4.2, -9.2), (6.6, -8.8), (4.2, 3.6)], .7); flat = smax(web, np.abs(Z + 5.75) - .75, .7)
            for tx, ty in tips: flat = smin(flat, cap(Q, (1.0 + (tx - 1.0) * .12, .6, -5.3), (tx, ty + 1.6, -5.55), 1.55, 1.35), .9)
            flat = smin(flat, ell(Q, (1.0, 3.6, -5.4), (3.0, 3.0, 1.5)), 1.2); sh = smax(cap(Q, (1.0, .4, -4.8), (.3, 0, 0), 2.5, 2.9), np.abs(X - .4) - 1.35, .6); d = smin(flat, sh, 1.6); d = smax(d, -(Z + 6.5), .25)
            for i in range(6): d = smax(d, -(np.maximum(np.hypot(Y - (2.6 - i * 2.0), Z + 6.6) - .42, np.abs(X - 1.4) - (3.0 + i * .22))), .15)      # 발바닥 미끄럼 홈
            return smax(d, -rod(Q, (0, 0, 0), .95, 5), .2)
        with Pt('tbf%d' % k, 1 + k):
            p = Pla('tbf%d' % k, '#ff7d14', 6 + k, .27, .42, .4); g = p.g; x, y, z = g.xyz(); p.line(absl(g, z + 5.6), .10, .10, '#ffa04a', .3); q = dist(g, y, z); p.line(absl(g, q - 2.15), .12, -.12); foot_o = carve('tbf', foot, (-9, -15, -7.2), (9, 8, 4), .2, 1300, p.done())
    with Pt('tbk', 3):
        def key(P):
            X, Y, Z = P; a = np.abs(Z); d = smin(np.hypot(X - 9.4, a - 4.4) - 4.5, np.hypot(X - 5.2, a) - 2.2, 2.6); d = smax(d, np.abs(Y) - 1.15, .7); ins = np.hypot(X - 9.4, a - 4.5) - 3.0; d = smax(d, -np.maximum(ins, .55 - np.abs(Y)), .35); d = smin(d, smax(np.hypot(Y, Z) - 1.95, np.abs(X - 3.0) - 2.6, .4), .7); d = smin(d, smax(np.hypot(Y, Z) - 1.15, np.abs(X + .4) - 2.2, .2), .2)
            for i in range(3): d = smin(d, cap([X, np.abs(Y), a], (7.4 + i * 1.7, .5, 3.2 + i * .1), (7.4 + i * 1.7, .5, 6.2), .32), .15)      # 미끄럼 줄
            return d
        p = Pla('tbk', '#f3f0e6', 9, .28, .5, .3); g = p.g; x, y, z = g.xyz(); p.line(absl(g, y), .09, .10, '#ffffff', .3); carve('tbk', key, (-3.2, -3, -10), (15, 3, 10), .16, 1500, p.done())


# ══ 태엽차 ══
WR, WX = 6.5, 11.9; WB = (14.5, 15.0, 15.5)      # 바퀴 반지름, 옆으로 나간 자리, 차마다 앞뒤 자리
def fender(P, d, wb, ro, xo, lip=1.6):
    ax = np.abs(P[0])
    for y in (-wb, wb): q = np.sqrt((P[1] - y) ** 2 + P[2] ** 2); d = smin(d, smax(smax(q - ro, ax - xo, .9), 9.5 - ax, .5), lip)
    for y in (-wb, wb): q = np.sqrt((P[1] - y) ** 2 + P[2] ** 2); d = smax(d, -np.maximum(q - 7.5, 8.5 - ax), .35)
    return d
def car0(P):
    X, Y, Z = P; ax = np.abs(X); sec = poly(X, Z, half([(11.2, -1.2), (12.4, 3.5), (12.0, 7.6), (10, 9.0)]), 2)
    lo = smax(smax(poly(Y, Z, [(-24.6, -1.2), (-25.0, 4.2), (-23.6, 7.2), (-10, 9.6), (18, 9.8), (23.4, 8.8), (24.6, 4.0), (24.2, -1.2)], 1.6), sec, 2.0), poly(X, Y, half([(9.4, -23.6), (11.3, -20.5), (11.7, 0), (11.3, 20), (9.6, 23.0)]), 2.8), 2.4)
    cb = smax(smax(poly(Y, Z, [(-9.4, 8), (-3.6, 17.4), (9.8, 17.8), (15.6, 8)], 2.0), poly(X, Z, half([(10.6, 6), (10.4, 10.6), (8.5, 17.6)]), 2.0), 2.4), poly(X, Y, half([(9.2, -9), (10.4, 0), (9.4, 14.6)]), 2.5), 1.6)
    d = smin(lo, cb, 1.1); A = [ax, Y, Z]; d = fender(P, d, WB[0], 8.9, 14.7)
    for y, s in ((-26.0, -1), (25.6, 1)): d = smin(d, smax(rb(P, (0, y, .3), (13.0, 1.7, 1.7), 1.0), poly(X, Y * s, half([(8, 20), (12.6, 20), (12.6, 24.6), (9.5, 27.6)]), .4), .5), .5)      # 범퍼
    d = smin(d, ell(A, (8.9, -25.9, 5.6), (2.75, 1.5, 2.45)), .35); d = smax(d, -ell(A, (8.9, -28.5, 5.6), (2.0, 1.75, 1.75)), .3)      # 전조등. 가운데가 오목
    d = smin(d, rb(A, (9.6, 25.9, 5.6), (2.0, 1.0, 1.7), .7), .3); d = smin(d, ell(A, (12.6, -5.6, 11.4), (2.2, 1.1, 1.25), (0, 0, -.3)), .4)      # 뒷등, 옆거울
    d = smin(d, rb(P, (0, -17, 9.9), (4.2, 5.0, .9), .7, (.17, 0, 0)), .6)      # 보닛 가운데 돋은 데
    return d
def car1(P):
    X, Y, Z = P; ax = np.abs(X); A = [ax, Y, Z]
    cb = smax(smax(poly(Y, Z, [(-24.4, -1.2), (-24.7, 8.5), (-20.6, 19.0), (-10.4, 19.6), (-9.2, -1.2)], 1.9), poly(X, Z, half([(12.0, -1.2), (12.2, 8.5), (10.2, 19.4)]), 2.0), 2.4), poly(X, Y, half([(9.6, -23.4), (11.6, -19), (11.6, -9.4)]), 2.6), 1.8)
    d = smin(cb, rb(P, (0, 8, .5), (11.0, 18, 3.4), .8), .5); bed = rb(P, (0, 9.6, 9.6), (13.9, 16.4, 5.6), .9); bed = smax(bed, -rb(P, (0, 9.6, 14.4), (12.3, 14.7, 5.6), .6), .4)
    for i in (0, 1, 4, 5): bed = smin(bed, rb(A, (13.9, -4.2 + i * 5.5, 10.2), (.75, .8, 4.4), .35), .35)      # 짐칸 옆 세로 살
    for i in range(4): bed = smin(bed, rb(A, (1.6 + i * 3.1, 26.0, 10.2), (.7, .7, 3.6), .3), .3)
    bed = smin(bed, rb(P, (0, 9.6, 14.9), (14.6, 17.0, .7), .5), .35); bed = smax(bed, -rb(P, (0, 9.6, 16.4), (12.3, 14.7, 5.6), .5), .2); d = np.minimum(d, bed); d = smin(d, rb(P, (0, -6.4, 14.5), (12.6, .9, 4.6), .5), .4); d = smax(d, -rb(P, (0, -6.4, 17.2), (9.6, 2.2, 1.1), .5), .3)      # 난간이랑 구멍 난 앞막이
    for i in range(5): d = smin(d, rb(P, (0, -1.8 + i * 5.7, 8.7), (12.0, .5, .5), .3), .2)      # 짐칸 바닥 줄
    d = fender(P, d, WB[1], 8.8, 14.5, 1.2); d = smin(d, smax(rb(P, (0, -26.0, -.2), (13.6, 1.8, 2.0), .9), poly(X, -Y, half([(8, 20), (13, 20), (13.2, 25), (10.5, 27.6)]), .4), .5), .5)
    d = smin(d, ell(A, (8.7, -26.0, 5.2), (2.7, 1.6, 2.7)), .35); d = smax(d, -ell(A, (8.7, -28.6, 5.2), (1.95, 1.8, 1.95)), .3); d = smin(d, rb(A, (13.6, -21.6, 12.4), (1.6, .7, 2.1), .5, (0, 0, .25)), .3)
    for s in (-1, 0, 1): d = smin(d, ell(P, (s * 6.0, -18.6, 21.6), (1.5, 1.2, .95)), .5)      # 지붕 등 셋
    d = smin(d, rb(A, (9.6, 26.0, 2.2), (1.9, .9, 1.1), .5), .3); d = smin(d, cap(P, (12.2, -7.6, 3), (12.2, -7.6, 20.6), .95), .3); return smax(d, -cap(P, (12.2, -7.6, 19), (12.2, -7.6, 22), .5), .1)      # 굴뚝
def car2(P):
    X, Y, Z = P; ax = np.abs(X); A = [ax, Y, Z]
    d = smax(smax(poly(Y, Z, [(-25.2, -1.6), (-25.4, -.4), (-19, 2.6), (-9, 5.2), (12, 7.0), (23.0, 6.8), (24.2, 1), (23.6, -1.6)], 1.3), poly(X, Z, half([(11.6, -1.8), (11.6, 2.2), (8.4, 6.2)]), 1.6), 2.0), poly(X, Y, half([(7.6, -23.4), (11.0, -19.5), (11.6, -6), (11.0, 0), (11.6, 7), (11.0, 22.4)]), 2.4), 2.0)
    d = smin(d, ell(A, (11.2, -15.0, .4), (4.0, 11.4, 9.0)), 1.6); d = smin(d, ell(A, (11.2, 16.0, .6), (4.2, 11.6, 9.5)), 1.6)      # 바퀴 위로 솟은 흙받이
    d = smin(d, ell(P, (0, -.5, 7.2), (6.9, 11.0, 7.0)), 1.0); d = smin(d, ell(P, (0, 10.5, 8.0), (4.9, 11.5, 5.6)), 1.8); d = smax(d, -ell(P, (0, 1.6, 15.6), (2.7, 3.4, 1.35)), .3)      # 조종석, 등줄기, 위 구멍
    d = smin(d, smax(rb(P, (0, -25.0, -2.0), (12.6, 3.0, .75), .5), poly(X, -Y, half([(9, 18), (12.0, 18), (12.0, 24), (8.6, 27)]), .4), .4), .5)      # 앞 날
    d = smin(d, rb(A, (13.0, 2.4, 3.4), (2.2, 3.4, 1.7), .6, (0, 0, .18)), .5); d = smax(d, -rb(A, (13.4, -1.4, 3.5), (1.5, 2.8, 1.05), .4, (0, 0, .18)), .25)      # 옆 바람구멍
    d = fender(P, d, WB[2], 7.6, 14.0, .8); w = rb(P, (0, 23.4, 15.4), (14.0, 3.2, .75), .55, (.10, 0, 0)); w = smin(w, rb(A, (14.0, 23.2, 14.2), (.7, 3.8, 2.7), .5), .35); w = smin(w, rb(A, (5.6, 22.8, 11.2), (.75, 2.0, 4.6), .5, (.12, 0, 0)), .5); d = smin(d, w, .6)
    d = smin(d, cap(A, (2.2, 21, 3.6), (2.2, 26.4, 3.9), 1.25), .4); d = smax(d, -cap(A, (2.2, 25.8, 3.9), (2.2, 28, 3.9), .75), .15)
    d = smin(d, ell(A, (10.2, -22.4, 3.6), (2.0, 2.4, 1.5), (.55, 0, -.25)), .4); return d


def glass(p, m, gloss=.10): p.paint(m, '#0d0e12', gloss, -.14); return p      # 까만 칠로 때운 창문
SIL = '#c4c8cb'
def m_car(k):
    g_ = ('#d3120f', '#f7b500', '#0b48c0')[k]; p = Pla('tca%d' % k, g_, k + 1, .20, .42, .35); g = p.g; x, y, z = g.xyz(); nx, ny, nz = g.nor(); side = g.step(absl(g, nx), .40, .50); fr = g.step(ny, -.22, -.32); bk = g.step(ny, .22, .32); top = g.step(nz, .45, .58); sg = g.math('SIGN', x); ES = (-30, -6, 30, 26); A, B = grid(ES); EF = (-17, -6, 17, 26); C, D = grid(EF); ET = (-17, -30, 17, 30); G_, H = grid(ET)
    far = np.full(A.shape, 9, F); farF = np.full(C.shape, 9, F); farT = np.full(G_.shape, 9, F); mn = lambda *q: np.minimum.reduce(q)
    pq = lambda a, b, c, d, r=.6: poly(A, B, [(a + r, b + r), (c - r, b + r), (c - r, d - r), (a + r, d - r)], r)
    if k == 0:
        win = mn(poly(A, B, [(-6.0, 11.6), (-2.2, 17.2), (2.2, 17.4), (2.2, 11.6)], .7), poly(A, B, [(4.6, 11.6), (4.6, 17.4), (8.6, 17.3), (12.0, 11.6)], .7)); ln = mn(seg(A, B, (3.4, 17.8), (3.4, 1.0), (-5.4, 1.0), (-6.9, 3.2), (-6.9, 10.4)), seg(A, B, (3.4, 1.0), (7.0, 1.0), (7.0, 5.0), (11.6, 8.6), (12.2, 10.4)), np.abs(seg(A, B, (.4, 8.2), (2.0, 8.2)) - .62) ); st = np.hypot(A + 1.6, B - 4.9) - 3.35
        F1 = poly(C, D, half([(8.6, 11.8), (7.3, 17.0)]), .8); F2 = mn(np.hypot(np.abs(C) - 8.9, (D - 5.6) * 1.1) - 2.7, np.where(np.abs(D - .3) < 3, rb([C, D, D * 0], (0, .3, 0), (13.2, 1.55, 9), .8), 9)); F3 = poly(C, D, half([(5.0, 4.0), (5.0, 7.0)]), .5); B1 = poly(C, D, half([(8.2, 11.8), (6.8, 17.0)]), .8); B2 = rb([np.abs(C), D, D * 0], (9.6, 5.6, 0), (2.0, 1.7, 9), .7); T1 = mn(np.abs(poly(G_, H, half([(9.4, -23), (8.8, -11.6)]), .3)), np.abs(poly(G_, H, half([(8.6, 17.2), (9.2, 23.6)]), .3)))
        bars = np.abs((D - 5.5 + .5) % 1.0 - .5)
    elif k == 1:
        win = poly(A, B, [(-19.6, 11.2), (-17.0, 17.6), (-11.8, 17.8), (-11.8, 11.2)], .7); ln = mn(seg(A, B, (-10.4, 18.6), (-10.4, .6), (-7.8, .6)), seg(A, B, (-20.6, 10.4), (-20.6, 8.8), (-10.4, 8.8)), np.abs(seg(A, B, (-13.6, 9.9), (-12.2, 9.9)) - .45)); st = np.maximum(np.abs(A - 9.6) - 4.4, np.abs(B - 10.3) - 3.0) - .3
        F1 = poly(C, D, half([(9.6, 11.4), (8.4, 17.8)]), .8); F2 = mn(np.hypot(np.abs(C) - 8.7, D - 5.2) - 2.75, rb([C, D, D * 0], (0, -.2, 0), (13.8, 1.8, 9), .8)); F3 = poly(C, D, half([(4.8, 3.2), (4.8, 8.6)]), .5); B1 = poly(C, D, half([(8.6, 15.4), (8.0, 18.0)]), .5); B2 = rb([np.abs(C), D, D * 0], (9.6, 2.2, 0), (1.9, 1.1, 9), .5); T1 = farT; bars = np.abs((C + .55) % 1.1 - .55)
    else:
        ln = far; F1 = farF; F2 = farF; F3 = rb([C, D, D * 0], (0, .2, 0), (5.0, .9, 9), .6); B1 = farF; B2 = rb([np.abs(C), D, D * 0], (7.6, 4.6, 0), (2.4, 1.0, 9), .6); bars = np.abs((C + .5) % 1.0 - .5)
        T1 = np.where(np.abs(G_) < 8, np.abs(poly(G_, H, half([(6.4, 17.5), (6.4, 21)]), .3)), 9)
    if k < 2:
        s1, s2, s3 = pic(g, [win, ln, st], ES, y, z); a1, a2, a3 = pic(g, [F1, F2, F3], EF, x, z); b1, b2, br = pic(g, [B1, B2, bars], EF, x, z); t1, _, _ = pic(g, [T1, T1, T1], ET, x, y)
        p.line(s2 + (1 - side) * 9, .14); p.line(t1 + (1 - top) * 9, .14); glass(p, sp(g, s1, .16) * side * (1 if k else g.step(absl(g, x), 12.3, 12.1))); hi = g.step(z, 10.2, 10.6); glass(p, sp(g, a1, .18) * fr * hi * g.step(y, 0, -1)); glass(p, sp(g, b1, .18) * bk * hi * (g.step(y, -9, -8) if k == 0 else g.step(y, -7.8, -8))); low = g.step(z, 9.6, 9.2); near = g.step(y, -22.6, -23.4)
        gr = sp(g, a3, .10) * fr * near * low; p.paint(gr, '#17171a', .35, -.12); p.paint(gr * g.step(br, .26, .16), SIL, .3, .30, .85); p.paint(sp(g, a2, .34, .07, .55, .16) * fr * near * low, SIL, .26, .02, .9)      # 은색이 테두리를 넘음
        p.paint(sp(g, dist(g, absl(g, x) - (8.9, 8.7)[k], z - (5.6, 5.2)[k]), .1, .1, .7, 1.75) * fr * near, '#e9ecea', .10, 0, .35); rear = g.step(y, 24.4, 24.9); p.paint(sp(g, b2, .24, .07, .6, .10) * bk * rear, ('#ff8a1e', '#c4160f')[k], .2, .02)
        if k == 0: p.paint(sp(g, absl(g, z - .3), .3, .07, .5, 1.75) * rear * g.step(z, 3, 2.6), SIL, .26, .02, .9); bel = absl(g, z - 9.0); p.h = p.h + g.step(bel, .55, .2) * side * g.step(absl(g, y), 23, 22) * .22
        else: p.paint(sp(g, dist(g, g.math('PINGPONG', x + 3.0, 3.0) - 3.0, (y + 18.9)) , .16, .06, .7, 1.25) * g.step(z, 21.2, 21.5), '#ff7a12', .2, .02); p.paint(g.step(z, 14.9, 15.1) * g.step(dist(g, x - 12.2, y + 7.6), 1.6, 1.3), SIL, .28, .01, .9); p.paint(sp(g, absl(g, z - 15.0), .20, .06, .5, .62) * g.step(y, -5.4, -5.2) * g.step(g.mx(absl(g, x) - 13.7, absl(g, y - 9.6) - 16.0), .0, .15), '#c8271a', .3, .02)      # 난간 빨간 칠
        # 옆 번호 딱지. 양쪽 다 바로 읽힘
        cu, cz = ((-1.6, 4.9), (9.5, 10.6))[k]; e = (-5, -5, 5, 5); I, J = grid(e, 20); no = ink(('5', '12')[k], (5.0, 5.4)[k], e); v = (y - cu) * sg; w = z - cz + v * .03; q, n_, o_ = pic(g, [np.hypot(I, J) - 3.25, no, np.abs(np.hypot(I, J) - 2.75) - .16] if k == 0 else [np.maximum(np.abs(I) - 4.4, np.abs(J) - 2.9) - .2, no, np.abs(np.maximum(np.abs(I) - 4.0, np.abs(J) - 2.5)) - .14], e, v, w)
        m = g.step(q, .05, -.05) * side * g.step(absl(g, x), 11.0, 11.2) * (g.step(absl(g, x), 13.2, 13.4) if k else 1); p.paint(m, '#f4f1e6', .38, .10); p.paint(m * g.step(o_, .06, -.06), ('#1c50b8', '#1a7a3c')[k], .38, 0); p.paint(m * g.step(n_, .4, .6), '#15151a', .38, 0); p.col = g.mix(p.col, '#8a7a5c', m * g.step(q + (g.noise(.5, 4) - .5) * 1.2, -.9, .1) * .35)
        if k == 1: p.line(absl(g, x) + g.step(z, 17, 16) * 9 + g.step(z, 20.7, 20.9) * 9 + g.step(y, -20.6, -21) * 9, .09, .08, light(g_, .5), .3)
    else:
        s1, s2, s3 = pic(g, [far, ln, far], ES, y, z); a1, a2, a3 = pic(g, [F1, F3, bars], EF, x, z); b1, b2, br = pic(g, [B2, B2, bars], EF, x, z); t1, _, _ = pic(g, [T1, T1, T1], ET, x, y); p.line(s2 + (1 - side) * 9 + g.step(z, 6, 7) * 9, .14); p.line(t1 + (1 - top) * 9 + g.step(z, 11, 12) * 9, .14)
        cen = g.step(absl(g, x), 3.4, 3.28); wing = g.step(z, 13.4, 13.7) * g.step(y, 19, 19.4); st = cen * g.step(nz, -.15, -.05) * (1 - wing) * g.step(y, 20.6, 20.4); p.paint(st, '#f3f1e8', .34, .06); p.paint(st * g.step(absl(g, absl(g, x) - 2.75), .26, .20), '#e0301c', .34, 0)      # 가운데 하얀 줄 딱지
        can = dist(g, x / 6.3, (y + 3.0) / 9.0); p.paint(g.step(can + (g.noise(.5, 3) - .5) * .05, 1.015, .985) * g.step(z, 6.3, 6.5), '#0d0e12', .08, -.10);
        p.paint(sp(g, dist(g, (absl(g, x) - 10.2) , (y + 22.6) * .82), .16, .07, .6, 1.95) * g.step(z, 1.6, 2) * g.step(nz - ny, .3, .5), SIL, .22, .02, .9); p.paint(sp(g, a2, .1) * fr * g.step(y, -23, -24), '#141418', .4, -.2); p.paint(sp(g, b1, .22, .07, .6, .08) * bk * g.step(y, 23.4, 23.8), '#d8241a', .2, .02); ex = dist(g, absl(g, x) - 2.2, z - 3.9); p.paint(sp(g, ex, .2, .06, .7, 1.4) * g.step(y, 24.0, 24.3), SIL, .25, .01, .9)
        lou = absl(g, g.math('PINGPONG', y - 12.0, .9)); p.line(lou + g.step(absl(g, x), 9.4, 9.6) * 9 + g.step(absl(g, x), 4.6, 4.4) * 9 + g.step(absl(g, y - 15), 3.4, 3.6) * 9 + (1 - top) * 9, .2, -.25)
        e = (-5, -5, 5, 5); I, J = grid(e, 20); no = ink('7', 6.4, e); Q = np.hypot(I, J); u, v = (y - 23.2) * sg, z - 14.2
        def tag(u, v, r, gate): q, n_ = pic(g, [Q * r - 4.1, no], e, u, v)[:2]; m = g.step(q, .05, -.05) * gate; p.paint(m, '#f6f3ea', .36, .09); p.paint(m * g.step(absl(g, q + .75), .24, .16), '#e0301c', .36, 0); p.paint(m * g.step(n_, .4, .6), '#15151a', .36, 0)
        tag((x + .2) * .95, (y + 15.6) * .95, 1, top * g.step(z, 1, 1.5) * g.step(absl(g, x), 5, 4.9)); tag((y - .6) * sg * 1.15, (z - 2.2) * 1.15, 1, side * 0); tag(x * .95, (y - 23.4) * 1.55, 1, wing * top)
    if k != 1: p.line(absl(g, z + .9), .09, .07, light(g_, .5), .25)      # 허리 금형 이음선
    return p.done()


def base_(k):
    """밑판. 나사 둘, 볼록 글씨, 톱니통, 바퀴 축"""
    wb = WB[k]; e = (-14, -30, 14, 30); p = Pla('tcb%d' % k, '#1d1e22', k + 4, .42, .5, 0); g = p.g; x, y, z = g.xyz(); nx, ny, nz = g.nor(); t = ink(('NO.5', 'NO.12', 'NO.7')[k], 3.4, e, at=(0, 4.7)) + ink('KOREA', 2.6, e, at=(0, 1.0)); I, J = grid(e, 20); rim = np.abs(rb([I, J, I * 0], (0, -5.2, 0), (7.0, 4.3, 9), .8)) - .18; q, r_ = pic(g, [t, rim], e, x, y * -1)[:2]; dn = g.step(nz, -.6, -.8); m = g.step(q, .3, .7) * dn; p.h = p.h + m * .45 + g.step(r_, .1, -.1) * dn * .25; p.col = g.mix(p.col, '#77787e', m * .55); m = p.done(); ex = (0, .6, .4)[k]
    with rec() as r:
        box((16.6, 47.5 + ex, 2.2), (0, 0, -3.1), m, bev=.5); box((22.6, 13.0, 1.9), (0, 0, -3.0), m, bev=.5); box((13.6, 12.6, 1.5), (0, wb, -4.5), m, bev=.5); [box((17.2, 3.4, 1.4), (0, s * wb, -3.8 - (.9 if s > 0 else 0)), m, bev=.5) for s in (-1, 1)]; [cyl(.85, 20.5, (0, s * wb, 0), chrome(), (0, pi / 2, 0), n=12, bev=.1) for s in (-1, 1)]
        for y in (-wb + 4.7, wb - 8.6): lathe([(2.5, -4.1), (2.5, -4.75), (1.9, -4.75), (1.7, -4.0)], (0, y, 0), m, 18); screw(0, y, -4.35, -1, 1.55)
        box((4.4, 1.0, .5), (0, wb + 3.8, -5.2), plain('jndk', '#1b1b1e', 5, .5), bev=.1)
    lid([q for q in r.o if q.name.startswith('box')]); return mm_(r.o)


def wheel():
    """바퀴. 축이 x, 양쪽 똑같음. 살 다섯이라 도는 게 보임"""
    p = Pla('tcwt', '#1a1a1c', 2, .62, .3, .5); g = p.g; x, y, z = g.xyz(); an = g.math('ARCTAN2', y, z); rr = dist(g, y, z); zig = g.math('PINGPONG', an * (26 / TAU) + absl(g, x) * .45, .5); tr = g.step(rr, 6.05, 6.25); p.h = p.h - g.step(zig, .22, .10) * tr * .55 - g.step(absl(g, x), .36, .2) * tr * .5; p.h = p.h + g.step(absl(g, rr - 5.35), .18, .06) * .16; p.col = g.mix(p.col, '#54504a', g.step(g.noise(.35, 4), .50, .75) * tr * .45); tm = p.done(); si = Pla('tcws', '#c2c6c9', 5, .24, .55, .3).paint(1, '#c2c6c9', .26, 0, .92).done(); dk = plain('tcwd', '#131316', 6, .5)
    with rec() as r:
        lathe([(4.35, -1.9), (4.6, -2.42), (5.3, -2.5), (6.05, -2.25), (6.42, -1.75), (6.5, -.9), (6.5, .9), (6.42, 1.75), (6.05, 2.25), (5.3, 2.5), (4.6, 2.42), (4.35, 1.9)], (0, 0, 0), tm, 40, (0, pi / 2, 0)); lathe([(0, -1.0), (3.9, -1.0)], (0, 0, 0), dk, 30, (0, pi / 2, 0)); lathe([(3.9, 1.0), (0, 1.0)], (0, 0, 0), dk, 30, (0, pi / 2, 0))
        for s in (-1, 1):
            q = [(3.65, .95), (3.75, 1.9), (4.0, 2.3), (4.35, 2.3), (4.5, 1.8)]; lathe([(a, b * s) for a, b in q], (0, 0, 0), si, 40, (0, pi / 2, 0)); q = [(1.35, .95), (1.35, 1.9), (1.05, 2.25), (.62, 2.3), (.5, 2.05), (0, 2.0)]; lathe([(a, b * s) for a, b in q], (0, 0, 0), si, 18, (0, pi / 2, 0))
            for i in range(5):
                a = i * TAU / 5; c = [(math.cos(a), math.sin(a)), (-math.sin(a), math.cos(a))]; vs = []
                for rr_, w, h in ((1.0, .62, 1.95), (3.85, .98, 1.95)): vs += [(s * hh, c[0][0] * rr_ + c[1][0] * ww, c[0][1] * rr_ + c[1][1] * ww) for ww, hh in ((-w, .9), (-w, h - .25), (-w * .55, h), (w * .55, h), (w, h - .25), (w, .9))]
                o = obj('sp', vs, [(j, j + 1, j + 7, j + 6) for j in range(5)], si); bm = bmesh.new(); bm.from_mesh(o.data)
                bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.faces.ensure_lookup_table()
                if bm.faces[2].normal.x * s < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
                bm.to_mesh(o.data); bm.free()
    return mm_(r.o)


def cars():
    for k, f in enumerate((car0, car1, car2)):
        with Pt('tca%d' % k, 4 + k): carve('tca', f, (-16.5, -30, -4.5), (16.5, 30, (21.5, 24, 19)[k]), .27, (6900, 7600, 7600)[k], m_car(k), hide=(-8.1, -23.4, 8.1, 23.4, -4, 0)); base_(k)
    with Pt('tcw', 7): wheel()


# ══ 튀는 개구리 ══
WART = [(3.4, -2.6, 1.25), (4.4, 1.6, 1.45), (4.6, 6.2, 1.4), (4.0, 10.6, 1.2), (7.4, .2, .95), (7.7, 4.6, 1.0), (1.4, -.4, .85), (1.6, 3.9, 1.05), (1.5, 8.4, 1.0), (1.3, 12.4, .8)]
def trunk(P):
    """몸통이랑 턱. 옆 벽이 바닥까지 곧게 내려와서 밑이 뚫림"""
    C = [P[0], P[1], np.maximum(P[2], 3.4)]; d = smin(ell(C, (0, 4.2, 5.0), (9.6, 13.0, 6.6), (.20, 0, 0)), ell(P, (0, -8.6, 7.2), (10.8, 9.4, 5.0), (.06, 0, 0)), 3.5); return smin(d, ell(C, (0, -10.2, 4.0), (8.6, 7.2, 5.0)), 3.0)
def frog_(P):
    X, Y, Z = P; A = [np.abs(X), Y, Z]; ax = A[0]
    d = trunk(P)
    d = smin(d, ell(A, (6.6, -9.8, 12.2), (3.8, 4.0, 3.7)), 1.0)      # 툭 튀어나온 눈
    d = smin(d, cap(A, (6.6, 11.6, 5.0), (12.6, 1.6, 5.0), 4.2, 3.7), 1.2); d = smin(d, cap(A, (13.4, 1.2, 2.6), (11.0, 13.2, 2.0), 2.5, 1.7), .5)      # 접은 뒷다리
    for tx, ty in ((18.6, 9.6), (18.4, 13.4), (15.6, 16.2)): d = smin(d, cap(A, (11.4, 12.6, .9), (tx, ty, .5), 1.5, 1.15), .7); d = smin(d, ell(A, (tx, ty, .5), (1.6, 1.6, 1.4)), .5)
    d = smin(d, smax(poly(ax, Y, [(11.0, 12.6), (17.0, 10.0), (17.0, 13.0), (15.0, 15.2)], .5), Z - .9, .5), .6)      # 물갈퀴
    d = smin(d, cap(A, (8.0, -5.0, 5.2), (12.4, -7.6, 3.2), 2.7, 2.0), 1.0); d = smin(d, cap(A, (12.4, -7.6, 3.0), (11.6, -12.6, 1.2), 1.9, 1.5), .7)
    for tx, ty in ((9.4, -16.4), (12.4, -17.2), (15.0, -15.4)): d = smin(d, cap(A, (11.8, -12.8, .9), (tx, ty, .5), 1.25, 1.0), .5); d = smin(d, ell(A, (tx, ty, .5), (1.35, 1.35, 1.3)), .4)
    return d
def frog(P):
    X, Y, Z = P; A = [np.abs(X), Y, Z]; d = frog_(P); inn = -(trunk(P) + 1.35)
    zz = np.linspace(4, 16, 600, dtype=F)
    for wx, wy, r in WART: zt = zz[np.nonzero(frog_([np.full(600, wx, F), np.full(600, wy, F), zz]) > 0)[0][0]]; d = smin(d, ell(A, (wx, wy, zt - r * .12), (r, r, r * .80)), .5)      # 등 돌기. 겉에 딱 붙임
    m = np.abs(Z - (6.0 + .010 * X * X - .02 * (Y + 17))) - .30; d = smax(d, -np.maximum(np.maximum(m, -(d + .75)), Y + 5.2), .30)      # 입
    d = smax(d, -ell(A, (1.7, -17.0, 9.0), (.55, .8, .5)), .25);       # 콧구멍
    d = smax(smax(d, inn, .4), -Z, .4); return smax(d, -rb(P, (0, 17.5, 0), (4.9, 7, 3.6), .8), .3)      # 밑은 비었고 꽁무니는 눌림판 자리로 트임


def frogs():
    for k, c in enumerate(('#6cc81a', '#1467d8', '#ff7410')):
        with Pt('gga%d' % k, 8 + k):
            p = Pla('gga%d' % k, c, k + 11, .22, .45, .45); g = p.g; x, y, z = g.xyz(); nx, ny, nz = g.nor(); ax = absl(g, x); p.line(absl(g, z - 1.6) + g.step(nz, .30, .45) * 9, .10, .09, light(c, .4), .3); p.col = g.mix(p.col, light(c, .35), g.step(g.noise(.13, 4), .55, .8) * .25)
            ex, ey, ez = ax - 6.6, y + 9.8, z - 12.2; e = dist(g, ex, ey, ez); f = (ex * .30 - ey * .82 + ez * .45) / g.mx(e, .1) * (1 / .98); vis = g.step(z, 10.2, 10.5) * g.step(e, 5.0, 4.8); j = (g.noise(.45, 3) - .5) * .10; p.paint(g.step(f + j, .52, .56) * vis, '#f6ecc4', .20, .04); p.paint(g.step(f + j * .7, .800, .825) * vis, '#131014', .12, .03)
            carve('gga', frog, (-21, -20, -1), (21, 20, 17.5), .24, 4600, p.done())
    with Pt('ggt', 11):
        def tab(P):
            X, Y, Z = P; mid = .15 + .012 * np.maximum(Y - 1, 0) ** 2; pl = poly(X, Y, half([(3.0, -1.6), (2.6, 2.0), (2.9, 4.0)]), .6); pl = smin(pl, np.hypot(X, Y - 6.6) - 4.4, 1.5); d = smax(pl, np.abs(Z - mid) - (.62 + .02 * Y), .4)
            for i in range(4): d = smin(d, cap(P, (-2.7, 5.2 + i * 1.35, .72 + .012 * (4.2 + i * 1.35) ** 2 + .2), (2.7, 5.2 + i * 1.35, .72 + .012 * (4.2 + i * 1.35) ** 2 + .2), .42), .2)
            return smin(d, cap(P, (-3.6, -.6, 0), (3.6, -.6, 0), 1.05), .5)      # 뿌리 쪽 굵은 마디
        carve('ggt', tab, (-5.5, -3, -2), (5.5, 12.5, 4), .16, 800, Pla('ggt', '#f6f6f4', 14, .24, .4, 0).done())


def jnb():
    if PREV:
        H = 6.5; PUT.update(tbm=[((0, 0, H), 0)], tbf0=[((9.2, 0, H), 0)], tbf1=[((-9.2, 0, H), 0)], tbk=[((HOLE[0] + .9, HOLE[1], HOLE[2] + H), 0)], tcw=[])
        for k in range(3): at = (45 + k * 42, 0, H); PUT['tca%d' % k] = [(at, 0)]; PUT['tcw'] += [((at[0] + s * WX, t * WB[k], H), 0) for s in (-1, 1) for t in (-1, 1)]
        for k in range(3): PUT['gga%d' % k] = [((-150 + k * 46, 0, 0), 0)]; PUT.setdefault('ggt', []).append(((-150 + k * 46, 14.2, 1.7), 0))
    w = os.environ.get('ONLY', '') if PREV else ''
    if not w or '병아리' in w: chick()
    if not w or '차' in w: cars()
    if not w or '개구리' in w: frogs()


VIEW = {'병아리': [('tb_a', (-.055, -.115, .062), (0, 0, .026), 34), ('tb_b', (.13, -.045, .045), (.004, 0, .026), 34), ('tb_c', (.07, .11, .07), (0, 0, .023), 30), ('tb_d', (.05, -.07, -.075), (0, 0, .012), 36)],
        '차': [('tc_a', (-.02, -.20, .12), (.087, 0, .010), 32), ('tc_b', (.24, .17, .11), (.087, 0, .010), 32), ('tc_0', (.0, -.075, .045), (.045, 0, .010), 42), ('tc_1', (.045, -.080, .055), (.087, 0, .012), 42), ('tc_2', (.085, -.078, .058), (.129, 0, .009), 42), ('tc_d', (.087, -.09, -.16), (.087, 0, 0), 34)],
        '개구리': [('gg_a', (-.15, -.115, .085), (-.104, 0, .002), 44), ('gg_b', (-.06, .09, .085), (-.104, 0, .002), 48), ('gg_c', (-.115, -.082, .030), (-.104, 0, .006), 36), ('gg_d', (-.105, -.05, -.09), (-.105, 0, .003), 40)]}
if __name__ == '__main__':
    A = args(); what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    if PREV:
        fl = obj('g', [(-3, -3, -.0002), (3, -3, -.0002), (3, 3, -.0002), (-3, 3, -.0002)], [(0, 1, 2, 3)], wood('gw')); w = os.environ.get('ONLY', '')
        for n, l in VIEW.items():
            if w and n not in w: continue
            for f, c, t, fov in l:
                if os.environ.get('SHOT') and f not in os.environ['SHOT'].split(','): continue
                fl.hide_render = c[2] < 0; c = Vector(t) + (Vector(c) - Vector(t)) * 3; fov = math.degrees(2 * math.atan(math.tan(math.radians(fov / 2)) / 3)); preview(os.path.join(os.path.dirname(A[-1]), f + '.png'), c, t, fov, (1200, 900), 40, power=2.6, sun=(-.3, -.6, -.8) if c[2] < 0 else (-.6, -.7, .75) if c[1] < 0 else (-.7, .5, .8), amb=.9)
    else: o = join(what, obs); spread(o); bake(o, what, 2048, 14, floor=False, keep_uv=True); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
