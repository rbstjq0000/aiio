# 모델 만드는 도구. 블렌더를 창 없이 돌릴 때 같이 불러 씀
# 자리는 미터. 블렌더에서 앞은 -y, 위는 +z. 유니티로 가면 앞이 +z, x는 뒤집힘(웹 좌표에 -x 한 것과 같음)
import bpy, bmesh, math, os, sys, random
import numpy as np
from mathutils import Vector, Matrix, Euler, noise as mnoise

HERE = os.path.dirname(os.path.abspath(__file__))
OUT = os.path.join(HERE, '..', 'Assets', 'Art')
IMG = os.path.join(HERE, 'img')
TAU = math.tau


def args():
    a = sys.argv
    return a[a.index('--') + 1:] if '--' in a else []


def reset():
    bpy.ops.wm.read_factory_settings(use_empty=True)
    s = bpy.context.scene
    s.render.engine = 'CYCLES'
    p = bpy.context.preferences.addons['cycles'].preferences
    for t in ('OPTIX', 'CUDA'):
        try:
            p.compute_device_type = t
            p.get_devices()
            for d in p.devices:
                d.use = d.type == t
            s.cycles.device = 'GPU'
            break
        except Exception:
            pass
    s.world = bpy.data.worlds.new('w')


# ── 색 ──
def lin(h):
    h = h.lstrip('#')
    r = [int(h[i:i + 2], 16) / 255 for i in (0, 2, 4)]
    return tuple((c / 12.92 if c <= .04045 else ((c + .055) / 1.055) ** 2.4) for c in r) + (1,)


# ── 표면 짜기 ── 노드를 식처럼 쓰려고 만든 껍데기
class S:
    def __init__(s, g, k):
        s.g, s.k = g, k

    def _m(s, op, o, r=False):
        return s.g.math(op, o, s) if r else s.g.math(op, s, o)

    def __add__(s, o): return s._m('ADD', o)
    __radd__ = __add__
    def __sub__(s, o): return s._m('SUBTRACT', o)
    def __rsub__(s, o): return s._m('SUBTRACT', o, True)
    def __mul__(s, o): return s._m('MULTIPLY', o)
    __rmul__ = __mul__
    def __truediv__(s, o): return s._m('DIVIDE', o)
    def __pow__(s, o): return s._m('POWER', o)


class Graph:
    def __init__(s, name):
        s.m = bpy.data.materials.new(name)
        s.m.use_nodes = True
        s.t = s.m.node_tree
        s.t.nodes.clear()
        s._pos = None

    def n(s, kind, **kw):
        x = s.t.nodes.new('ShaderNode' + kind)
        for k, v in kw.items():
            setattr(x, k, v)
        return x

    def put(s, v, sock):
        if v is None:
            return
        if isinstance(v, S):
            s.t.links.new(v.k, sock)
        elif isinstance(v, str):
            sock.default_value = lin(v)
        else:
            try:
                sock.default_value = v
            except TypeError:
                sock.default_value = (v, v, v) if len(sock.default_value) == 3 else (v, v, v, 1)

    def math(s, op, a, b=None, c=None, clamp=False):
        x = s.n('Math', operation=op, use_clamp=clamp)
        s.put(a, x.inputs[0]); s.put(b, x.inputs[1]); s.put(c, x.inputs[2])
        return S(s, x.outputs[0])

    def sat(s, a): return s.math('ADD', a, 0.0, clamp=True)
    def mx(s, a, b): return s.math('MAXIMUM', a, b)
    def mn(s, a, b): return s.math('MINIMUM', a, b)

    def step(s, x, a, b):
        """a에서 b로 갈 때 0에서 1로 부드럽게"""
        r = s.n('MapRange', interpolation_type='SMOOTHSTEP')
        flip = a > b
        lo, hi = (b, a) if flip else (a, b)
        s.put(x, r.inputs[0]); r.inputs[1].default_value = lo; r.inputs[2].default_value = hi
        r.inputs[3].default_value = 1.0 if flip else 0.0
        r.inputs[4].default_value = 0.0 if flip else 1.0
        return S(s, r.outputs[0])

    def mix(s, a, b, f, mode='MIX'):
        x = s.n('Mix', data_type='RGBA', blend_type=mode)
        x.clamp_factor = True
        s.put(f, x.inputs[0]); s.put(a, x.inputs[6]); s.put(b, x.inputs[7])
        return S(s, x.outputs[2])

    def pos(s):
        if not s._pos:
            s._pos = S(s, s.n('TexCoord').outputs['Object'])
        return s._pos

    def xyz(s, v=None):
        x = s.n('SeparateXYZ'); s.put(v or s.pos(), x.inputs[0])
        return [S(s, o) for o in x.outputs]

    def vec(s, x, y, z):
        c = s.n('CombineXYZ')
        for v, i in zip((x, y, z), c.inputs): s.put(v, i)
        return S(s, c.outputs[0])

    def sc(s, k, v=None, off=(0, 0, 0)):
        """자리를 늘이거나 줄이기"""
        m = s.n('Mapping'); s.put(v or s.pos(), m.inputs[0])
        m.inputs['Scale'].default_value = k; m.inputs['Location'].default_value = off
        return S(s, m.outputs[0])

    def noise(s, scale=5, detail=4, rough=.55, v=None, warp=0, out=0):
        x = s.n('TexNoise'); s.put(v or s.pos(), x.inputs['Vector'])
        x.inputs['Scale'].default_value = scale; x.inputs['Detail'].default_value = detail
        x.inputs['Roughness'].default_value = rough; x.inputs['Distortion'].default_value = warp
        return S(s, x.outputs[out])

    def warp(s, amt, scale, v=None, detail=3):
        """자리를 흔들어서 금이나 얼룩이 자연스럽게 휘게"""
        v = v or s.pos()
        c = s.noise(scale, detail, v=v, out=1)
        a = s.n('VectorMath', operation='SUBTRACT'); s.put(c, a.inputs[0]); a.inputs[1].default_value = (.5, .5, .5)
        b = s.n('VectorMath', operation='SCALE'); s.t.links.new(a.outputs[0], b.inputs[0]); b.inputs['Scale'].default_value = amt
        d = s.n('VectorMath', operation='ADD'); s.put(v, d.inputs[0]); s.t.links.new(b.outputs[0], d.inputs[1])
        return S(s, d.outputs[0])

    def cell(s, scale=5, v=None, feature='F1', rand=1.0, out=0):
        x = s.n('TexVoronoi', feature=feature); s.put(v or s.pos(), x.inputs['Vector'])
        x.inputs['Scale'].default_value = scale; x.inputs['Randomness'].default_value = rand
        return S(s, x.outputs[out])

    def isl(s): return S(s, s.n('NewGeometry').outputs['Random Per Island'])

    def nor(s): return s.xyz(S(s, s.n('NewGeometry').outputs['Normal']))

    def ao(s, dist=.2, inside=False, samples=8):
        x = s.n('AmbientOcclusion', samples=samples, inside=inside); x.inputs['Distance'].default_value = dist
        return S(s, x.outputs['AO'])

    def uv(s, name): return S(s, s.n('UVMap', uv_map=name).outputs[0])

    def image(s, file, v=None, data=False):
        x = s.n('TexImage', interpolation='Cubic', extension='EXTEND')
        p = os.path.join(IMG, file)
        x.image = bpy.data.images.load(p, check_existing=True)
        if data: x.image.colorspace_settings.name = 'Non-Color'
        s.put(v, x.inputs[0])
        return S(s, x.outputs[0]), S(s, x.outputs[1])

    def edge(s, r=.02, n1=9, lo=.42, hi=.62):
        """모서리가 닳은 자리"""
        c = 1 - s.ao(r, inside=True, samples=6)
        return s.step(c * (s.noise(n1, 5, .7) * .9 + .55), lo, hi)

    def dirt(s, dist=.25):
        """구석에 낀 때"""
        return 1 - s.ao(dist, samples=8)

    def drip(s, sx=14, sz=.7, lo=.52, hi=.75):
        """흘러내린 자국"""
        return s.step(s.noise(1, 4, .6, v=s.sc((sx, sx, sz), v=s.warp(.05, 3))), lo, hi)

    def cracks(s, scale=1.2, w=.012, lo=.5, hi=.6, amt=.25, seed=0):
        v = s.warp(amt, 2.4, v=s.sc((1, 1, 1), off=(seed, seed * .7, 0)), detail=5)
        d = s.cell(scale, v=v, feature='DISTANCE_TO_EDGE')
        return s.step(d, w, w * .15) * s.step(s.noise(.9, 2, v=s.sc((1, 1, 1), off=(seed * 3 + 7, 2, 1))), lo, hi)

    def done(s, col, rough=.7, metal=0., h=None, hs=.01, bev=.006, emit=None, normal=None):
        """세 번 구울 거라 색, 거칠기, 높이를 따로 기억해 둔다"""
        b = s.n('BsdfPrincipled')
        nr = None
        if bev:
            bv = s.n('Bevel', samples=4); bv.inputs[0].default_value = bev; nr = S(s, bv.outputs[0])
        if h is not None:
            bp = s.n('Bump'); bp.inputs['Strength'].default_value = 1.0; bp.inputs['Distance'].default_value = hs
            s.put(h, bp.inputs['Height']); s.put(nr, bp.inputs['Normal']); nr = S(s, bp.outputs[0])
        s.put(nr, b.inputs['Normal'])
        s.put(col, b.inputs['Base Color']); s.put(rough, b.inputs['Roughness']); s.put(metal, b.inputs['Metallic'])
        o = s.n('OutputMaterial'); s.t.links.new(b.outputs[0], o.inputs[0])
        e1 = s.n('Emission'); s.put(col, e1.inputs[0])
        cc = s.n('CombineColor'); s.put(metal, cc.inputs[0]); s.put(s.ao(.5, samples=16), cc.inputs[1])
        s.put(1 - (rough if isinstance(rough, S) else s.math('ADD', rough, 0.0)), cc.inputs[2])
        e2 = s.n('Emission'); s.t.links.new(cc.outputs[0], e2.inputs[0])
        s.m['_b'], s.m['_e1'], s.m['_e2'], s.m['_o'] = b.name, e1.name, e2.name, o.name
        return s.m


# ── 물건 모양 ──
def obj(name, verts, faces, mat=None, smooth=True, uvs=None):
    me = bpy.data.meshes.new(name)
    me.from_pydata([tuple(v) for v in verts], [], faces)
    me.validate(); me.update()
    o = bpy.data.objects.new(name, me)
    bpy.context.collection.objects.link(o)
    if mat: me.materials.append(mat)
    if uvs is not None:
        l = me.uv_layers.new(name='lab')
        for p in me.polygons:
            for li in p.loop_indices:
                l.data[li].uv = uvs[me.loops[li].vertex_index]
    if smooth: me.shade_smooth()
    return o


def _bm(name, bm, mat, loc, rot, smooth=True):
    me = bpy.data.meshes.new(name); bm.to_mesh(me); bm.free()
    me.transform(Matrix.Translation(loc) @ Euler(rot).to_matrix().to_4x4())
    if mat: me.materials.append(mat)
    if smooth: me.shade_smooth()
    o = bpy.data.objects.new(name, me); bpy.context.collection.objects.link(o)
    return o


def box(size, loc, mat, rot=(0, 0, 0), bev=.008, seg=2, taper=None):
    bm = bmesh.new(); bmesh.ops.create_cube(bm, size=1)
    for v in bm.verts:
        v.co = Vector((v.co.x * size[0], v.co.y * size[1], v.co.z * size[2]))
        if taper and v.co.z > 0: v.co.x *= taper; v.co.y *= taper
    b = min(bev, min(size) * .45)
    if b > 0: bmesh.ops.bevel(bm, geom=bm.edges[:], offset=b, segments=seg, profile=.5, affect='EDGES')
    return _bm('box', bm, mat, loc, rot)


def lathe(prof, loc, mat, n=32, rot=(0, 0, 0), wob=0, seed=0):
    """옆모습 [(반지름, 높이)...]을 돌려서 만든다"""
    vs, fs = [], []
    for j, (r, z) in enumerate(prof):
        for i in range(n):
            a = i / n * TAU
            k = 1 + wob * mnoise.noise(Vector((math.cos(a) * 1.3 + seed, math.sin(a) * 1.3, z * 2)))
            vs.append((math.cos(a) * r * k, math.sin(a) * r * k, z))
    for j in range(len(prof) - 1):
        for i in range(n):
            a, b = j * n + i, j * n + (i + 1) % n
            fs.append((a, b, b + n, a + n))
    o = obj('lathe', vs, fs, None)
    bm = bmesh.new(); bm.from_mesh(o.data)
    bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-5)
    bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    bm.to_mesh(o.data); bm.free()
    o.data.transform(Matrix.Translation(loc) @ Euler(rot).to_matrix().to_4x4())
    if mat: o.data.materials.append(mat)
    o.data.shade_smooth()
    return o


def cyl(r, h, loc, mat, rot=(0, 0, 0), r2=None, n=24, bev=.006):
    """가운데가 loc인 통"""
    r2 = r if r2 is None else r2; b = min(bev, r * .4, h * .3, max(r2, .002) * .4)
    p = [(0, -h / 2), (r - b, -h / 2), (r - b * .3, -h / 2 + b * .3), (r, -h / 2 + b), (r2, h / 2 - b), (r2 - b * .3, h / 2 - b * .3), (r2 - b, h / 2), (0, h / 2)]
    return lathe(p, loc, mat, n, rot)


def ball(s, loc, mat, rot=(0, 0, 0), sub=3, f=None):
    bm = bmesh.new(); bmesh.ops.create_icosphere(bm, subdivisions=sub, radius=1)
    s = (s, s, s) if isinstance(s, (int, float)) else s
    for v in bm.verts:
        v.co = Vector((v.co.x * s[0], v.co.y * s[1], v.co.z * s[2]))
        if f: v.co = f(v.co)
    return _bm('ball', bm, mat, loc, rot)


def tube(pts, r, mat, n=10, smooth=0, cap=True, flat=1.0, uv=False):
    """점을 따라가는 관. r은 숫자나 0~1을 받는 함수. smooth면 사이를 둥글게 잇는다"""
    P = [Vector(p) for p in pts]
    if smooth:
        Q = []
        for i in range(len(P) - 1):
            a, b, c, d = P[max(i - 1, 0)], P[i], P[i + 1], P[min(i + 2, len(P) - 1)]
            for k in range(smooth):
                t = k / smooth
                Q.append(.5 * ((2 * b) + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (3 * b - a - 3 * c + d) * t ** 3))
        P = Q + [P[-1]]
    m = len(P); vs, fs, uvs = [], [], []
    T = [(P[min(i + 1, m - 1)] - P[max(i - 1, 0)]).normalized() for i in range(m)]
    up = Vector((0, 0, 1)) if abs(T[0].z) < .9 else Vector((0, 1, 0))
    N = (up - T[0] * up.dot(T[0])).normalized()
    for i in range(m):
        N = (N - T[i] * N.dot(T[i])).normalized(); B = T[i].cross(N)
        t = i / (m - 1); R = r(t) if callable(r) else r
        for k in range(n):
            a = k / n * TAU
            vs.append(P[i] + N * math.cos(a) * R * flat + B * math.sin(a) * R); uvs.append((k / n, t))
    for i in range(m - 1):
        for k in range(n):
            a, b = i * n + k, i * n + (k + 1) % n
            fs.append((a, b, b + n, a + n))
    if cap:
        fs.append(tuple(range(n))[::-1]); fs.append(tuple(range((m - 1) * n, m * n)))
    o = obj('tube', vs, fs, mat, uvs=uvs if uv else None)
    return o


def sheet(f, nu, nv, mat, thick=0, uv=None):
    """f(u,v)->자리 로 만드는 천이나 종이. uv(u,v)를 주면 그림 붙일 자리로 쓴다"""
    vs = [f(i / nu, j / nv) for j in range(nv + 1) for i in range(nu + 1)]
    fs = [(j * (nu + 1) + i, j * (nu + 1) + i + 1, (j + 1) * (nu + 1) + i + 1, (j + 1) * (nu + 1) + i) for j in range(nv) for i in range(nu)]
    uvs = [(uv(i / nu, j / nv) if uv else (i / nu, j / nv)) for j in range(nv + 1) for i in range(nu + 1)]
    o = obj('sheet', vs, fs, mat, uvs=uvs)
    if thick:
        md = o.modifiers.new('s', 'SOLIDIFY'); md.thickness = thick; md.offset = 0
        apply(o)
    return o


def card(w, h, loc, mat, rot=(0, 0, 0), uv=(0, 0, 1, 1), bend=0, nu=6, nv=6, curl=0, seed=0):
    """그림 붙은 종이나 판. 앞은 -y"""
    M = Matrix.Translation(loc) @ Euler(rot).to_matrix().to_4x4()

    def f(u, v):
        x, z = (u - .5) * w, (v - .5) * h
        y = -bend * math.sin(u * math.pi) - curl * (abs(v - .5) * 2) ** 3 * (.5 + .5 * math.sin(u * 7 + seed)) * .5
        y += .5 * curl * mnoise.noise(Vector((u * 2.5 + seed, v * 2.5, seed)))
        return M @ Vector((x, y, z))
    return sheet(f, nu, nv, mat, uv=lambda u, v: (uv[0] + (uv[2] - uv[0]) * u, uv[1] + (uv[3] - uv[1]) * v))


def apply(o):
    with bpy.context.temp_override(object=o, active_object=o, selected_objects=[o], selected_editable_objects=[o]):
        for m in list(o.modifiers): bpy.ops.object.modifier_apply(modifier=m.name)


def cut(o, others):
    """others 모양만큼 파낸다"""
    for c in others:
        md = o.modifiers.new('b', 'BOOLEAN'); md.operation = 'DIFFERENCE'; md.object = c; md.solver = 'EXACT'
    apply(o)
    for c in others: bpy.data.objects.remove(c)
    return o


def move(objs, loc=(0, 0, 0), rot=(0, 0, 0), k=1.0):
    M = Matrix.Translation(loc) @ Euler(rot).to_matrix().to_4x4() @ Matrix.Scale(k, 4)
    for o in objs: o.data.transform(M)
    return objs


class rec:
    """이 안에서 만든 물건만 모아 준다"""
    def __enter__(s): s.a = set(bpy.data.objects); return s
    def __exit__(s, *a): s.o = [o for o in bpy.data.objects if o not in s.a]


# ── 하나로 합치고 굽고 내보내기 ──
def join(name, objs=None):
    objs = objs or [o for o in bpy.data.objects if o.type == 'MESH']
    for o in objs:
        if not o.data.uv_layers.get('lab'): o.data.uv_layers.new(name='lab')
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.context.view_layer.objects.active = objs[0]
    bpy.ops.object.join()
    o = bpy.context.view_layer.objects.active; o.name = name; o.data.name = name
    return o


def unwrap(o, angle=60, margin=.002):
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    l = o.data.uv_layers.new(name='atlas'); o.data.uv_layers.active = l; l.active_render = True
    bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='SELECT')
    bpy.ops.uv.smart_project(angle_limit=math.radians(angle), island_margin=margin, area_weight=.3, scale_to_bounds=False)
    bpy.ops.object.mode_set(mode='OBJECT')


def bake(o, name, res, spp=16, floor=True, keep_uv=False, kinds=(('EMIT', '_e1', 'C', 1, 93), ('EMIT', '_e2', 'M', 1, 92), ('NORMAL', '_n', 'N', .5, 95))):
    if not keep_uv: unwrap(o, margin=3 / res)
    s = bpy.context.scene
    if floor:  # 바닥에 닿은 데가 어두워지게
        me = bpy.data.meshes.new('floor'); me.from_pydata([(-40, -40, -.002), (40, -40, -.002), (40, 40, -.002), (-40, 40, -.002)], [], [(0, 1, 2, 3)])
        fl = bpy.data.objects.new('floor', me); bpy.context.collection.objects.link(fl)
    s.render.bake.margin = max(4, res // 256); s.render.bake.use_clear = True
    s.cycles.use_denoising = False
    folder = os.path.join(OUT, name); os.makedirs(folder, exist_ok=True)
    mats = [m for m in o.data.materials if m]

    def run(kind, tag, spp, data):
        im = bpy.data.images.new(tag, res, res, alpha=False, float_buffer=False)
        im.colorspace_settings.name = 'Non-Color' if data else 'sRGB'
        for m in set(mats):
            t = m.node_tree; nd = t.nodes.new('ShaderNodeTexImage'); nd.image = im; nd.name = 'BAKE'
            for x in t.nodes: x.select = False
            nd.select = True; t.nodes.active = nd
            src = t.nodes[m['_b' if kind == 'NORMAL' else tag]]
            t.links.new(src.outputs[0], t.nodes[m['_o']].inputs[0])
        s.cycles.samples = spp
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
        bpy.ops.object.bake(type=kind)
        for m in set(mats): m.node_tree.nodes.remove(m.node_tree.nodes['BAKE'])
        return im
    for kind, tag, sf, k, q in kinds:
        im = run(kind, tag, max(4, int(spp * k)), sf not in 'CS')
        im.file_format = 'JPEG'; im.filepath_raw = os.path.join(folder, f'{name}_{sf}.jpg'); im.save(quality=q)
    if floor: bpy.data.objects.remove(fl)


# ── 따로 움직일 조각 ── 색은 한 장에 같이 굽고, 다 구운 다음 떼어 냄. lift는 굽는 동안만 옮겨 둘 거리(뚜껑 덮인 속이 까맣게 구워지지 않게)
PARTS = {}


def part(name, objs, pivot, lift=(0, 0, 0)):
    for o in objs:
        o.vertex_groups.new(name='part_' + name).add(list(range(len(o.data.vertices))), 1, 'REPLACE'); o.data.transform(Matrix.Translation(lift))
    PARTS[name] = (Vector(pivot), Vector(lift))


def split(o):
    out = [o]
    for n, (pv, up) in PARTS.items():
        bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
        o.vertex_groups.active_index = o.vertex_groups['part_' + n].index; was = set(bpy.data.objects)
        bpy.ops.object.mode_set(mode='EDIT'); bpy.ops.mesh.select_all(action='DESELECT'); bpy.ops.object.vertex_group_select(); bpy.ops.mesh.separate(type='SELECTED'); bpy.ops.object.mode_set(mode='OBJECT')
        q = (set(bpy.data.objects) - was).pop(); q.name = n; q.data.name = n; q.data.transform(Matrix.Translation(-up - pv)); q.location = pv; out.append(q)
    for q in out: q.vertex_groups.clear()
    return out


def one_material(o, name):
    o.data.materials.clear()
    m = bpy.data.materials.get(name) or bpy.data.materials.new(name)
    o.data.materials.append(m)
    for p in o.data.polygons: p.material_index = 0
    for l in [l for l in o.data.uv_layers if l.name != 'atlas']: o.data.uv_layers.remove(l)


def export(name, objs, arm=False):
    folder = os.path.join(OUT, name); os.makedirs(folder, exist_ok=True)
    bpy.ops.object.select_all(action='DESELECT')
    for o in objs: o.select_set(True)
    bpy.ops.export_scene.fbx(filepath=os.path.join(folder, name + '.fbx'), use_selection=True, apply_scale_options='FBX_SCALE_ALL',
                             axis_forward='-Z', axis_up='Y', bake_space_transform=not arm, mesh_smooth_type='OFF', use_mesh_modifiers=True,
                             add_leaf_bones=False, bake_anim=False, use_triangles=not arm, object_types={'MESH', 'ARMATURE', 'EMPTY'})
    print('[kit]', name, 'tris', sum(len(p.vertices) - 2 for o in objs if o.type == 'MESH' for p in o.data.polygons))


def soft(o, deg=40):
    """각진 데는 각지게, 둥근 데는 둥글게"""
    bpy.ops.object.select_all(action='DESELECT'); o.select_set(True); bpy.context.view_layer.objects.active = o
    bpy.ops.object.shade_auto_smooth(angle=math.radians(deg)) if False else o.data.set_sharp_from_angle(angle=math.radians(deg))


def preview(path, cam, look, fov=35, res=(960, 540), spp=48, sun=(-.6, -.7, .55), power=4, angle=.05, sky=(.55, .65, .8), amb=.8):
    """굽기 전에 모양만 빨리 보기"""
    s = bpy.context.scene
    c = bpy.data.cameras.new('c'); c.angle = math.radians(fov); co = bpy.data.objects.new('c', c); bpy.context.collection.objects.link(co)
    co.location = cam; co.rotation_euler = (Vector(look) - Vector(cam)).to_track_quat('-Z', 'Y').to_euler(); s.camera = co
    l = bpy.data.lights.new('l', 'SUN'); l.energy = power; l.angle = angle; l.color = (1, .82, .6); lo = bpy.data.objects.new('l', l); bpy.context.collection.objects.link(lo)
    lo.rotation_euler = (-Vector(sun)).to_track_quat('-Z', 'Y').to_euler()
    s.world.use_nodes = True
    bg = s.world.node_tree.nodes.get('Background') or s.world.node_tree.nodes.new('ShaderNodeBackground')
    bg.inputs[0].default_value = (*sky, 1); bg.inputs[1].default_value = amb
    s.render.resolution_x, s.render.resolution_y = res; s.cycles.samples = spp; s.cycles.use_denoising = True
    s.view_settings.view_transform = 'Standard'
    s.render.filepath = path; bpy.ops.render.render(write_still=True)
    bpy.data.objects.remove(co); bpy.data.objects.remove(lo)
