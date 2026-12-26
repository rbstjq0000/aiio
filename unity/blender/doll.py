# 사람 만드는 도구. 살, 천, 손, 머리통, 뼈. folk.py가 씀. 앞은 -y
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *


def tag(o, f):
    """이 덩어리가 어느 뼈를 따라갈지 적어 둠. f는 뼈 이름이나 (자리)->{뼈:무게}"""
    for x in (o if isinstance(o, (list, tuple)) else [o]):
        fn = (lambda p, f=f: {f: 1}) if isinstance(f, str) else f
        for v in x.data.vertices:
            for b, w in fn(v.co).items():
                if w <= 0: continue
                g = x.vertex_groups.get(b) or x.vertex_groups.new(name=b); g.add([v.index], w, 'REPLACE')
    return o


def ss(x, a, b):
    t = max(0, min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t)


def mono(P, x):
    """[(x, a, b, ...)] 사이를 부드럽게 잇기"""
    if x <= P[0][0]: return P[0][1:]
    if x >= P[-1][0]: return P[-1][1:]
    i = next(k for k in range(len(P) - 1) if x <= P[k + 1][0]); p0, p1, p2, p3 = P[max(i - 1, 0)], P[i], P[i + 1], P[min(i + 2, len(P) - 1)]; h = p2[0] - p1[0]; t = (x - p1[0]) / h; out = []
    for j in range(1, len(p1)):
        m1 = (p2[j] - p0[j]) / max(1e-6, p2[0] - p0[0]) * h; m2 = (p3[j] - p1[j]) / max(1e-6, p3[0] - p1[0]) * h; out.append((2 * t ** 3 - 3 * t * t + 1) * p1[j] + (t ** 3 - 2 * t * t + t) * m1 + (3 * t * t - 2 * t ** 3) * p2[j] + (t ** 3 - t * t) * m2)
    return out


def ring(P, k=2.2):
    """[(z, 반폭, 앞y, 뒤y)] 로 만든 몸통 겉면"""
    def f(u, z, ex=0):
        w, yf, yb = mono(P, z); t = u * TAU; c, s = math.sin(t), -math.cos(t); q = (abs(c) ** k + abs(s) ** k) ** (-1 / k); m, d = (yf + yb) / 2, (yb - yf) / 2; return Vector((c * q * (w + ex), m + s * q * (d + ex), z))
    return f


def loop(f, nu, nv, mat, thick=0, k=(1, 1)):
    """둘레가 이어진 천. f(각도 0~1, 위아래 0~1)"""
    o = sheet(lambda u, v: f(u % 1.0, v), nu, nv, mat, uv=lambda u, v: (u * k[0], v * k[1])); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5); bm.to_mesh(o.data); bm.free(); o.data.shade_smooth()
    if thick: md = o.modifiers.new('s', 'SOLIDIFY'); md.thickness = thick; md.offset = -1; apply(o)
    return o


def fold(p, k=1.0, s=1.0, seed=0):
    """옷 주름. 옆으로 긴 골이 비스듬히 잡힘"""
    q = Vector((p.x * 6 * s + seed, p.y * 6 * s, p.z * 17 * s + (p.x + p.y) * 7 * s)); w = mnoise.noise(q * .6 + Vector((3, 1, seed))) * .9; a = 1 - abs(mnoise.noise(q + Vector((w, w, w)))) * 2.4
    return k * (max(0, a) ** 2 * .75 + mnoise.noise(q * .45) * .6)


def flesh(name, parts, mat, vox=.006, smooth=7, ratio=.6):
    """공이랑 막대를 겹쳐서 하나로 녹임"""
    bm = bmesh.new()
    for p in parts:
        if p[0] == 'b':
            _, c, s = p[:3]; rot = Euler(p[3]) if len(p) > 3 else Euler((0, 0, 0)); s = (s, s, s) if isinstance(s, (int, float)) else s
            bmesh.ops.create_icosphere(bm, subdivisions=3, radius=1, matrix=Matrix.Translation(c) @ rot.to_matrix().to_4x4() @ Matrix.Diagonal((*s, 1)))
        else:
            _, a, b, r0, r1 = p; a, b = Vector(a), Vector(b); n = 9
            for i in range(n + 1): t = i / n; bmesh.ops.create_icosphere(bm, subdivisions=2, radius=r0 + (r1 - r0) * t, matrix=Matrix.Translation(a.lerp(b, t)))
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o)
    a = o.modifiers.new('r', 'REMESH'); a.mode = 'VOXEL'; a.voxel_size = vox; b = o.modifiers.new('s', 'SMOOTH'); b.factor = .5; b.iterations = smooth
    if ratio < 1: d = o.modifiers.new('d', 'DECIMATE'); d.ratio = ratio
    apply(o); o.data.materials.append(mat); o.data.shade_smooth(); return o


def headshape(C, P, mat, nu=64, nv=60, nose=(.011, .0075, .010, .078), k=2.25, scale=1.0):
    """턱에서 정수리까지 단면을 쌓은 머리. C는 턱 높이"""
    P = [(z * scale, w * scale, a * scale, b * scale) for z, w, a, b in P]; f = ring(P, k); z0, z1 = P[0][0], P[-1][0]; no = [x * scale for x in nose]

    def g(u, v):
        z = z0 + (z1 - z0) * (.5 - .5 * math.cos(v * math.pi)); p = f(u, z)
        if p.y < 0 and no[0]: dz = z - no[3]; p.y -= no[0] * math.exp(-(p.x / no[1]) ** 2 - (dz / (no[2] * (.55 if dz < 0 else 1.9))) ** 2)
        return p + Vector((0, 0, C))
    o = loop(g, nu, nv, mat); bm = bmesh.new(); bm.from_mesh(o.data)
    bmesh.ops.holes_fill(bm, edges=[e for e in bm.edges if e.is_boundary], sides=0); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free(); o.data.shade_smooth(); o.name = 'head'; return o


def sleeve(P, r, mat, folds=.006, n=40, m=34, seed=0, bunch=(), k=(1, 1), thick=.004):
    """팔이나 다리를 감싸는 천. bunch는 (자리, 폭, 세기) 주름이 몰리는 데"""
    P = [Vector(p) for p in P]

    def at(t):
        x = t * (len(P) - 1); i = min(int(x), len(P) - 2); f = x - i; a, b, c, d = P[max(i - 1, 0)], P[i], P[i + 1], P[min(i + 2, len(P) - 1)]
        return .5 * ((2 * b) + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f ** 3)

    def f(u, v):
        c = at(v); T = (at(min(1, v + .02)) - at(max(0, v - .02))).normalized(); N = (Vector((0, -1, 0)) - T * T.dot(Vector((0, -1, 0)))).normalized(); B = T.cross(N); a = u * TAU; d = N * math.cos(a) + B * math.sin(a); rr = r(v); p = c + d * rr
        q = fold(p, folds, 1.25, seed)
        for at0, wd, kk in bunch: e = math.exp(-((v - at0) / wd) ** 2); q += kk * e * (math.sin(v * 95 + 2.2 * math.sin(a + seed) + mnoise.noise(p * 14) * 3) * .55 + .35)
        return p + d * q
    return loop(f, n, m, mat, thick, k)


def hand(side, wrist, d, mat, s=1.0, curl=.5, up=(0, -1, 0)):
    """손. 손가락 넷이랑 엄지. d는 팔이 뻗은 쪽"""
    w = Vector(wrist); z = Vector(d).normalized(); f = Vector(up); f = (f - z * f.dot(z)).normalized(); o = f.cross(z) * side   # f 앞, o 손등 쪽
    P = [('c', w - z * .026 * s, w + z * .012 * s, .0172 * s, .0205 * s), ('b', w + z * .034 * s, (.021 * s, .021 * s, .026 * s))]
    for i in range(4):
        b = w + z * (.054 - abs(i - 1.3) * .003) * s + f * (.0195 - i * .013) * s; L = (.034, .038, .036, .029)[i] * s; r = .0092 * s; c = curl * (1 + i * .12)
        m = b + (z * math.cos(c * .7) - o * math.sin(c * .7)) * L * .55; e = m + (z * math.cos(c * 1.7) - o * math.sin(c * 1.7)) * L * .55; P += [('c', b, m, r, r * .95), ('c', m, e, r * .95, r * .85)]
    b = w + z * .022 * s + f * .018 * s; m = b + (f * .75 + z * .65 - o * .25) * .022 * s; e = m + (f * .35 + z * .9 - o * .35) * .021 * s; P += [('c', b, m, .0098 * s, .009 * s), ('c', m, e, .009 * s, .0076 * s)]
    HAND[side] = dict(w=w, z=z, s=s, P=P); return flesh('hand', P, mat, .0028 * s, 6, .5)


HAND = {}      # 손을 만들 때마다 손목 자리랑 마디 자리를 적어 둠. 뼈랑 무게가 이걸 씀


def segs(side):
    """손 마디. 이름: [(시작, 끝, 굵기)]. 검지는 따로, 나머지 셋은 같이 굽음"""
    h = HAND[side]; P, w, z, s = h['P'], h['w'], h['z'], h['s']; c = lambda i: (P[i][1], P[i][2], P[i][3])
    return {'Hand': [(w - z * .004 * s, w + z * .038 * s, .021 * s)], 'IdxA': [c(2)], 'IdxB': [c(3)], 'FinA': [c(4), c(6), c(8)], 'FinB': [c(5), c(7), c(9)], 'Thumb': [c(10), c(11)]}


def handw(side, n, t=.0024):
    """손 무게. 제일 가까운 마디를 따라가고 이음매는 부드럽게. 손목 뒤는 팔뚝"""
    S = segs(side); h = HAND[side]; w, z, s = h['w'], h['z'], h['s']; t *= s

    def far(p, a, b, r): d = b - a; k = max(0, min(1, (p - a).dot(d) / d.length_squared)); return (p - a - d * k).length - r

    def f(p):
        W = {k: math.exp(-max(-.012, min(far(p, *q) for q in v)) / t) for k, v in S.items()}; q = sum(W.values()); k = ss((p - w).dot(z), -.016 * s, .010 * s); top = sorted(W.items(), key=lambda x: -x[1])[:3]; q = sum(v for _, v in top)
        R = {a + n: v / q * k for a, v in top if v / q > .01}; R['ArmL' + n] = 1 - k; return R
    return f


def handbones(side, n):
    """손 뼈. 부모까지"""
    S = segs(side); h = HAND[side]; w, z, s = h['w'], h['z'], h['s']; mid = lambda k, i: sum((q[i] for q in S[k]), Vector()) / len(S[k])
    return {'Hand' + n: (w, w + z * .05 * s, 'ArmL' + n), 'IdxA' + n: (*S['IdxA'][0][:2], 'Hand' + n), 'IdxB' + n: (*S['IdxB'][0][:2], 'IdxA' + n), 'FinA' + n: (mid('FinA', 0), mid('FinA', 1), 'Hand' + n), 'FinB' + n: (mid('FinB', 0), mid('FinB', 1), 'FinA' + n), 'Thumb' + n: (S['Thumb'][0][0], S['Thumb'][1][1], 'Hand' + n)}


def rig(name, J, mesh):
    a = bpy.data.armatures.new(name + '_rig'); ao = bpy.data.objects.new(name + '_rig', a); bpy.context.collection.objects.link(ao); bpy.ops.object.select_all(action='DESELECT'); bpy.context.view_layer.objects.active = ao; ao.select_set(True); bpy.ops.object.mode_set(mode='EDIT')
    for n, (h, t, p) in J.items():
        b = a.edit_bones.new(n); b.head = h; b.tail = t
        if p: b.parent = a.edit_bones[p]
    bpy.ops.object.mode_set(mode='OBJECT'); mesh.parent = ao; md = mesh.modifiers.new('a', 'ARMATURE'); md.object = ao; return ao
