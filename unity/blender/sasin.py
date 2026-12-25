# 사신 모델 같이 쓰는 도구. 각진 갑옷 판, 불꽃 가닥, 뾰족한 뿔. 유니티 홀로그램 셰이더(Holo.hlsl)랑 짝
# 빛나는 데는 밝은 색이랑 그늘 색을 똑같이 줌(glow). 셰이더가 둘이 같으면 빛나는 데로 봄
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from folk import *


def way(o, mode=0, anc=0, fx=None, ol=1.0, bone=None):
    """mode 0 몸, 1 머리, 2 아래턱, 3 다리. fx는 끝으로 갈수록 나부끼는 정도. bone은 통째로 붙는 뼈"""
    me = o.data; n = len(me.vertices)
    for k, v in (('mode', [mode] * n), ('anc', [anc] * n), ('fx', fx or [0] * n)): me.attributes.new(k, 'FLOAT', 'POINT').data.foreach_set('value', v)
    if bone: o.vertex_groups.new(name=bone).add(list(range(n)), 1, 'REPLACE')
    o['ol'] = ol; return o


def out(o):
    bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free(); return o


def plate(P, mat, bev=.0022, ol=.8, **k):
    """점들을 감싸는 각진 판. 모서리만 살짝 깎음"""
    bm = bmesh.new()
    for p in P: bm.verts.new(p)
    r = bmesh.ops.convex_hull(bm, input=bm.verts[:]); bmesh.ops.delete(bm, geom=list({g for g in r['geom_interior'] + r['geom_unused'] if isinstance(g, bmesh.types.BMVert)}), context='VERTS'); bmesh.ops.dissolve_limit(bm, angle_limit=.12, verts=bm.verts[:], edges=bm.edges[:])
    if bev: bmesh.ops.bevel(bm, geom=bm.edges[:], offset=bev, segments=1, profile=.5, affect='EDGES', clamp_overlap=True)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces); me = bpy.data.meshes.new('plate'); bm.to_mesh(me); bm.free(); o = bpy.data.objects.new('plate', me); bpy.context.collection.objects.link(o); me.materials.append(mat); o['flat'] = 1; return way(o, ol=ol, **k)


def curve(P, k=6):
    P = [Vector(p) for p in P]; Q = []; m = len(P)
    for i in range(m - 1):
        a, b, c, d = P[max(i - 1, 0)], P[i], P[i + 1], P[min(i + 2, m - 1)]
        for j in range(k): t = j / k; Q.append(.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
    return Q + [P[-1]]


def blade(P, w, thin, axis, mat, flex=1.0, ol=.8, k=6, root=.72, **kw):
    """칼날 같은 가닥. 단면이 마름모라 가운데가 서고 빛이 갈라짐. axis 쪽으로 납작함"""
    Q = curve(P, k); vs, fs, fx = [], [], []; m = len(Q); ax = Vector(axis).normalized(); n = 4
    for i in range(m):
        t = i / (m - 1); T = (Q[min(i + 1, m - 1)] - Q[max(i - 1, 0)]).normalized(); W = T.cross(ax); W = W.normalized() if W.length > 1e-4 else T.orthogonal().normalized(); A = W.cross(T).normalized(); r = w * (root + (1 - root) * math.sin(min(1, t * 3) * math.pi / 2)) * (1 - t ** 1.5) + .0006
        for d in (W, A * thin, -W, -A * thin): vs.append(Q[i] + d * r); fx.append(flex * t * t)
    for i in range(m - 1):
        for j in range(n): a, b = i * n + j, i * n + (j + 1) % n; fs.append((a, b, b + n, a + n))
    fs.append(tuple(range(n))[::-1]); fs.append(tuple(range((m - 1) * n, m * n))); o = out(obj('blade', vs, fs, mat, smooth=False)); o['flat'] = 1; return way(o, fx=fx, ol=ol, **kw)


def spike(P, r, mat, n=6, ol=.7, pw=.8, **k):
    """뿔이나 발톱. 끝이 뾰족한 육각 뿔대"""
    o = tube(P, lambda t: r * (1 - t) ** pw + .0005, mat, n=n, smooth=5 if len(P) > 2 else 0); o['flat'] = 1; return way(out(o), ol=ol, **k)


def glow(name, c): return toon(name, c, c, cut=.4)


def ship(name, J=None, res=2048):
    """그림 굽고 움직임 값을 uv에 옮겨서 뽑음"""
    for o in [o for o in bpy.data.objects if o.type == 'MESH']:
        me = o.data; k = o.get('ol', 1.0); me.shade_flat() if o.get('flat') else me.shade_smooth(); ol = me.uv_layers.new(name='ol', do_init=False); me.attributes.new('ball', 'FLOAT', 'POINT')
        for l in me.uv_layers['ol'].data: l.uv = (k, .42)
        # 납작한 판은 테두리가 모서리에서 벌어지지 않게 부드러운 결을 따로 안 씀
    o = join(name); me = o.data; fu = me.uv_layers.new(name='face', do_init=False); mo, an, fx = (me.attributes[k].data for k in ('mode', 'anc', 'fx'))
    for li, l in enumerate(me.loops): v = l.vertex_index; fu.data[li].uv = (mo[v].value + min(.9, fx[v].value * .9), an[v].value)
    bake(o, name, res, 8, floor=False, kinds=(('EMIT', '_e1', 'C', 1, 95), ('EMIT', '_e2', 'S', 1, 95)))
    n = len(me.loops) * 2; keep = {}
    for k in ('atlas', 'face', 'ol'): a = np.empty(n, np.float32); me.uv_layers[k].data.foreach_get('uv', a); keep[k] = a
    for k in [l.name for l in me.uv_layers]: me.uv_layers.remove(me.uv_layers[k])
    for k, a in keep.items(): me.uv_layers.new(name=k, do_init=False).data.foreach_set('uv', a)
    me.materials.clear(); me.materials.append(bpy.data.materials.new(name)); me.polygons.foreach_set('material_index', [0] * len(me.polygons))
    if J: a = rig(name, J, o); export(name, [a, o], arm=True)
    else: export(name, [o])
