# 주인공이랑 할머니. 옛날 만화영화처럼 두 톤으로 칠하고 테두리 두름. 얼굴 그림은 faces.py가 먼저 뽑아 둬야 함
# 미리 보기: PV=폴더 ./run.sh folk.py boy lady   뽑기: ./run.sh folk.py boy lady
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from doll import *
LINE = '#33221f'; BG = '#e9dcc3'


def toon(name, c, sh=None, pat=None, ball=None, face=None, cut=.42):
    """밝은 색, 그늘 색 두 가지로만. ball이면 그 점에서 부푼 공처럼 그늘을 계산해서 얼굴이 안 지저분함"""
    g = Graph(name); d = g.n('BsdfDiffuse'); g.put('#ffffff', d.inputs[0])
    if ball is not None: v = g.n('VectorMath', operation='SUBTRACT'); g.put(g.pos(), v.inputs[0]); v.inputs[1].default_value = ball; m = g.n('VectorMath', operation='NORMALIZE'); g.t.links.new(v.outputs[0], m.inputs[0]); g.t.links.new(m.outputs[0], d.inputs['Normal'])
    r = g.n('ShaderToRGB'); g.t.links.new(d.outputs[0], r.inputs[0]); lum, _, _ = g.xyz(S(g, r.outputs[0])); k = g.step(lum, cut - .012, cut + .012)
    base = g.mix(c, c, 0); shade = g.mix(sh or c, sh or c, 0)
    if pat:
        u, v2, _ = g.xyz(g.uv('lab')); base, shade = pat(g, u, v2, base, shade)
    for t, c0 in (('_e1', base), ('_e2', shade)): e = g.n('Emission', name=t); g.put(c0, e.inputs[0]); g.m[t] = e.name
    if face:
        x, y, z = g.xyz(); im = g.n('TexImage', image=bpy.data.images.load(os.path.join(OUT, face[0], face[0] + '_F.png')), extension='CLIP', interpolation='Cubic'); g.put(g.vec((x + face[2]) / (2 * face[2]), (z - face[1]) / (2 * face[2]) + .05, 0), im.inputs[0]); a = S(g, im.outputs[1]) * g.step(y, .02, .0); base = g.mix(base, S(g, im.outputs[0]), a); shade = g.mix(shade, g.mix(S(g, im.outputs[0]), '#c79aa6', 1, 'MULTIPLY'), a)
    col = g.mix(shade, base, k)
    e = g.n('Emission'); g.put(col, e.inputs[0]); o = g.n('OutputMaterial'); g.t.links.new(e.outputs[0], o.inputs[0]); g.m['_o'] = o.name; return g.m


def line_mat():
    g = Graph('line'); e = g.n('Emission'); g.put(LINE, e.inputs[0]); o = g.n('OutputMaterial'); g.t.links.new(e.outputs[0], o.inputs[0]); g.m.use_backface_culling = True; g.m.use_backface_culling_shadow = True; return g.m


def outline(objs, w=.0025):
    m = line_mat()
    for o in objs:
        me = o.data.copy(); q = bpy.data.objects.new('ol', me); bpy.context.collection.objects.link(q); bm = bmesh.new(); bm.from_mesh(me); bm.normal_update(); k = o.get('ol', 1.0)
        for v in bm.verts: v.co += v.normal * w * k * (.75 + .5 * mnoise.noise(v.co * 14))
        bmesh.ops.reverse_faces(bm, faces=bm.faces); bm.to_mesh(me); bm.free(); me.materials.clear(); me.materials.append(m); q.visible_shadow = False
        for p in me.polygons: p.material_index = 0


def face_tree(o):
    from mathutils.bvhtree import BVHTree
    T = BVHTree.FromPolygons([v.co.copy() for v in o.data.vertices], [tuple(p.vertices) for p in o.data.polygons]); return lambda p, d: T.ray_cast(p, d)[0]


def mark(f):
    """아직 임자 없는 덩어리를 이 뼈에 붙임"""
    tag([o for o in bpy.data.objects if o.type == 'MESH' and not o.vertex_groups], f)


def body(a, b, c, d):
    """골반 a~b 허리 c~d 가슴"""
    return lambda p: {'Hips': 1 - ss(p.z, a, b), 'Spine': ss(p.z, a, b) * (1 - ss(p.z, c, d)), 'Chest': ss(p.z, c, d)}
def neck(a, b): return lambda p: {'Chest': 1 - ss(p.z, a, b), 'Head': ss(p.z, a, b)}
def side(s): return 'L' if s < 0 else 'R'


def leg(s, a, b, c, d):
    """엉덩이 a~b, 무릎 c~d 사이에서 섞음"""
    n = side(s); return lambda p: {'Hips': ss(p.z, a, b), 'LegU' + n: (1 - ss(p.z, a, b)) * ss(p.z, c, d), 'LegL' + n: 1 - ss(p.z, c, d)}


def bones(hips, spine, chest, head, arms, legs):
    J = {'Root': ((0, 0, 0), (0, 0, .1), None), 'Hips': (hips, spine, 'Root'), 'Spine': (spine, chest, 'Hips'), 'Chest': (chest, head, 'Spine'), 'Head': (head, Vector(head) + Vector((0, 0, .2)), 'Chest')}
    for s in (-1, 1):
        n = side(s); m = lambda p: Vector((p[0] * s, p[1], p[2])); a, b, c = [m(p) for p in arms]; J['ArmU' + n] = (a, b, 'Chest'); J['ArmL' + n] = (b, c, 'ArmU' + n)
        a, b, c = [m(p) for p in legs]; J['LegU' + n] = (a, b, 'Hips'); J['LegL' + n] = (b, c, 'LegU' + n); J['Foot' + n] = (c, c + Vector((0, -.08, -.03)), 'LegL' + n)
    return J


def shoot(path, cam, look, fov, res, sun=(-.55, -.75, .75)):
    s = bpy.context.scene; s.render.engine = 'BLENDER_EEVEE'; s.eevee.taa_render_samples = 32; s.view_settings.view_transform = 'Standard'; s.render.resolution_x, s.render.resolution_y = res
    if not bpy.data.objects.get('sun'):
        l = bpy.data.lights.new('sun', 'SUN'); l.energy = 3.14159; l.angle = .004; lo = bpy.data.objects.new('sun', l); bpy.context.collection.objects.link(lo); w = s.world; w.use_nodes = True; bg = w.node_tree.nodes.get('Background') or w.node_tree.nodes.new('ShaderNodeBackground'); bg.inputs[0].default_value = lin(BG); lp = w.node_tree.nodes.new('ShaderNodeLightPath'); w.node_tree.links.new(lp.outputs['Is Camera Ray'], bg.inputs[1])
        g = Graph('floor'); d = g.n('BsdfDiffuse'); r = g.n('ShaderToRGB'); g.t.links.new(d.outputs[0], r.inputs[0]); a, _, _ = g.xyz(S(g, r.outputs[0])); e = g.n('Emission'); g.put(g.mix('#cdb99c', BG, g.step(a, .2, .3)), e.inputs[0]); o = g.n('OutputMaterial'); g.t.links.new(e.outputs[0], o.inputs[0]); sheet(lambda u, v: Vector(((u - .5) * 60, (v - .5) * 60, 0)), 1, 1, g.m)
    bpy.data.objects['sun'].rotation_euler = (-Vector(sun)).to_track_quat('-Z', 'Y').to_euler()
    c = bpy.data.cameras.new('c'); c.angle = math.radians(fov); co = bpy.data.objects.new('c', c); bpy.context.collection.objects.link(co); co.location = cam; co.rotation_euler = (Vector(look) - Vector(cam)).to_track_quat('-Z', 'Y').to_euler(); s.camera = co; s.render.filepath = path; bpy.ops.render.render(write_still=True)


SKN, SKS = '#f6cfa8', '#dd9d7e'
HEAD = [(.000, .018, -.052, -.030), (.004, .037, -.066, -.016), (.014, .057, -.078, .006), (.032, .077, -.086, .036), (.052, .090, -.090, .058), (.078, .0975, -.092, .078), (.106, .099, -.092, .092), (.140, .097, -.090, .099), (.175, .089, -.083, .096), (.205, .074, -.068, .083), (.226, .054, -.046, .060), (.238, .028, -.018, .032), (.241, .006, .002, .014)]


def bowl(C, rad, edge, puff, mat, nu=220, nv=46, thick=.010):
    """바가지처럼 씌운 머리. 앞머리 톱니까지 edge가 정한 대로 딱 잘림"""
    def f(u, v): a = (u - .5) * TAU; th = max(.004, v * edge(a)); o = puff(a, th) * ss(th, 0, .5) - .006 * ss(v, .93, 1); d = Vector((math.sin(a) * math.sin(th), -math.cos(a) * math.sin(th), math.cos(th))); return C + Vector((d.x * (rad[0] + o), d.y * (rad[1] + o), d.z * (rad[2] + o)))
    return loop(f, nu, nv, mat, thick)


def strands(dark, light, n=30):
    """펜으로 그은 머릿결. 가르마에서 앞으로 흘러내림. 옆으로 간 자리는 각도, 위아래는 정수리에서 내려온 만큼"""
    def f(g, u, v, a, b):
        def ln(k, seed, w): x = u * k + seed; c = g.math('FLOOR', x); r = g.math('FRACT', g.math('SINE', c * 12.9898 + seed) * 4375.85); q = g.math('FRACT', r * 7.31); t = g.math('ABSOLUTE', g.math('FRACT', x) - (r * .6 + .2)); on = g.step(v, .10 + 0, .16) * g.step(v - q * .16, .92, .88) * g.step(v + r * .34, .30, .36); return g.step(t, w, w * .72) * on
        d, l = ln(n * 2.0, 3.7, .055), ln(n * 1.5, 9.1, .060); return g.mix(g.mix(a, light, l * .85), dark, d * .9), g.mix(g.mix(b, light, l * .40), dark, d * .9)
    return f


def shoe(x, c, s, sole, side, L=.182, w=.034):
    P = [(.004, w, -.120, .056), (.020, w + .002, -.124, .058), (.032, w, -.120, .058), (.044, w - .002, -.108, .058), (.056, w - .005, -.076, .056), (.068, w - .008, -.044, .053), (.080, w - .008, -.028, .048)]; f = ring(P, 2.4); up = toon('shoe', c, s); so = toon('sole', '#f3ead6', '#cbb7a4')
    with rec() as r:
        o = loop(lambda u, v: f(u, .018 + .060 * v), 40, 14, up, .004); loop(lambda u, v: f(u, .002 + .020 * v, .003), 40, 4, so, .004); ball((.028, .030, .016), (0, -.094, .024), so, sub=3); sheet(lambda u, v: Vector(((u - .5) * .06, -.10 + v * .14, .004)), 4, 6, so)
        for i in range(3): y = -.066 + i * .018; z = .053 + i * .009; tube([(-.017, y, z - .004), (0, y - .003, z + .002), (.017, y, z - .004)], .0030, so, 6, 4)
    move(r.o, (x, 0, 0), (0, 0, side * .20))


def arm(s, sh, el, wr, r0, r1, mat, sk, folds=.0045, cuff=None, seed=0, curl=.5, hs=.86, bunch=((.52, .10, .0055), (.86, .08, .0045)), k=(1, 1), hd=None, up=(0, -1, 0)):
    """hd는 손이 뻗는 쪽, up은 엄지가 가는 쪽. 안 주면 팔을 따라 뻗음"""
    n = side(s); sh = Vector(sh); el = Vector(el); wr = Vector(wr); d = (wr - el).normalized(); a = el - sh; bend = (a.normalized() + d).normalized()
    def w(p): i = ss((p - sh).dot(a) / a.length_squared, -.25, .25); j = ss((p - el).dot(bend), -.03, .03); return {'Chest': 1 - i, 'ArmU' + n: i * (1 - j), 'ArmL' + n: i * j}
    sleeve([sh - Vector((s * .034, 0, -.010)), sh, el, wr], lambda t: (r0 + (r1 - r0) * t) * (.30 + .70 * ss(t, -.05, .20) ** .6), mat, folds, 40, 50, seed, bunch, k); mark(w)
    if cuff: sleeve([wr - d * .020, wr - d * .006, wr + d * .010], lambda t: r1 + .0065, cuff, 0, 32, 5, thick=.004)
    h = Vector(hd).normalized() if hd else d; hand(s, wr + h * .010, h, sk, hs, curl, up); mark('ArmL' + n)


def boy():
    C = .945; K = 1.23; q0 = K / 1.17; sk = toon('skin', SKN, SKS); fa = toon('face', SKN, SKS, ball=(0, .07, C + .12), face=('boy', C, .1 * K), cut=.07); headshape(C, HEAD, fa, nose=(.007, .009, .010, .064), k=2.1, scale=K); hc = Vector((0, .006, C + .130 * K)); rad = tuple(x * K for x in (.0985, .0965, .1125))
    for s in (-1, 1):
        with rec() as r: ball((.010, .019, .026), (0, 0, 0), sk, sub=3); tube([(s * .0095, -.007, .013), (s * .0125, .005, .015), (s * .0125, .010, .002), (s * .0095, .001, -.012)], .0014, toon('earl', '#c9805c', '#a8604a'), 6, 6)
        move(r.o, (s * .117 * q0, .010, C + .098 * q0), (.10, 0, s * .35))
    mark('Head'); tube([(0, .022, C + .04), (0, .018, C - .01), (0, .012, C - .045)], lambda t: .031 + .010 * max(0, t - .5) * 2, sk, 20); mark(neck(.905, .955))
    tri = lambda x: abs((x % 1) * 2 - 1)

    def edge(a):   # 앞은 톱니, 귀 앞은 뾰족하게 내려오고, 뒤는 목덜미까지
        b = abs(a); fr = 1.36 + .15 * tri(a * 2.75 + .30) ** .85 + .03 * math.sin(a * 4); sd = 1.93 - 1.5 * abs(b - 1.24); bk = 1.90 + .08 * tri(a * 2.3 + .2); k = ss(b, .86, 1.00); q = ss(b, 1.44, 1.66); return (fr * (1 - k) + sd * k) * (1 - q) + bk * q
    hr = toon('hair', '#4e3329', '#33201b', strands('#271511', '#80604f')); bowl(hc, rad, edge, lambda a, th: .010 + .011 * math.exp(-((th - 1.05) / .5) ** 2), hr)
    mark('Head'); top = hc + Vector((0, 0, rad[2] + .008)); hp = toon('hair2', '#4e3329', '#33201b'); tube([top, top + Vector((.004, -.002, .018)), top + Vector((.018, -.004, .034)), top + Vector((.034, -.004, .040))], lambda t: .0052 * (1 - t * .75), hp, 8, 6); tube([top, top + Vector((-.006, 0, .014)), top + Vector((-.020, 0, .024))], lambda t: .0045 * (1 - t * .75), hp, 8, 6)
    mark('Tuft'); bd = body(.58, .70, .70, .84)
    # 줄무늬 티에 멜빵 반바지
    def st(g, u, v, a, b): k = g.step(g.math('SINE', v * 9.5 * TAU), -.06, .06); return g.mix(a, '#c8463a', k), g.mix(b, '#93303a', k)
    tee = toon('tee', '#f7efdd', '#cdb5ac', st); rb = toon('rib', '#c8463a', '#93303a'); dn = toon('denim', '#3f618f', '#2b4168'); dl = toon('stitch', '#e0b870', '#a87c50'); br = toon('brass', '#e8bd58', '#a9793a')
    T = ring([(.590, .114, -.082, .082), (.66, .110, -.082, .076), (.75, .109, -.078, .076), (.84, .114, -.072, .078), (.885, .110, -.062, .074), (.912, .086, -.050, .062), (.928, .056, -.040, .056), (.936, .043, -.036, .052)], 2.3)
    loop(lambda u, v: (lambda p: p + Vector((math.sin(u * TAU), -math.cos(u * TAU), 0)) * fold(p, .0035, 1, 2))(T(u, .60 + .336 * v)), 72, 44, tee, .004); tube([T(i / 40, .934, .001) for i in range(41)], .0062, rb, 10); mark(bd)
    arm(-1, (-.112, .010, .872), (-.150, .024, .735), (-.170, -.018, .612), .043, .034, tee, sk, seed=2, cuff=rb); arm(1, (.112, .010, .872), (.150, .024, .735), (.170, -.018, .612), .043, .034, tee, sk, seed=6, cuff=rb)
    PT = ring([(.52, .104, -.080, .084), (.56, .116, -.088, .092), (.63, .117, -.090, .086), (.685, .112, -.086, .082)], 2.3); loop(lambda u, v: PT(u, .528 + .157 * v, .003), 72, 12, dn, .005)
    bib = lambda u, v, ex=0: T((( u - .5) * (.34 - .10 * v)) % 1, .68 + .150 * v, .008 + ex); sheet(bib, 24, 16, dn, .006); pk = lambda u, v: bib(.24 + u * .52, .28 + v * .46, .006); sheet(pk, 16, 10, dn, .004); tube([pk(u / 16, .84) + Vector((0, -.003, 0)) for u in range(17)], .0011, dl, 5); tube([bib(u / 20, .95, .003) + Vector((0, -.001, 0)) for u in range(21)], .0011, dl, 5)
    for s in (-1, 1):
        P = [bib(.5 + s * .40, .96, .004)] + [T((s * u) % 1, z, .009) for u, z in ((.105, .86), (.120, .89))] + [Vector((s * .068, y, z)) for y, z in ((-.034, .928), (.010, .940), (.050, .928))] + [T((.5 - s * a) % 1, z, .009) for a, z in ((.13, .88), (.09, .82), (.05, .75), (.03, .69))]; tube(P, .0125, dn, 8, 5, True, .28); q = bib(.5 + s * .40, .90, .010); ball((.0085, .004, .0085), q, br, sub=2); mark(bd); lw = leg(s, .47, .56, .29, .36)
        hx = s * .060; sleeve([(hx * .92, .002, .575), (hx, 0, .50), (hx * 1.12, -.004, .395)], lambda t: .056 + .008 * t, dn, .0045, 44, 24, s * 4, ((.5, .15, .003),)); sleeve([(hx * 1.11, -.004, .414), (hx * 1.12, -.004, .402), (hx * 1.125, -.004, .388)], lambda t: .0675, dn, .001, 44, 5, thick=.005)
        kx = hx * 1.10; flesh('leg', [('c', (kx, 0, .44), (kx, -.006, .335), .043, .036), ('b', (kx, -.016, .325), (.030, .028, .034)), ('c', (kx, -.002, .31), (kx, .010, .22), .036, .037), ('c', (kx, .010, .22), (kx, .010, .08), .036, .024)], sk, .006, 6, .7); mark(lw)
        sock = toon('sock', '#fbf5e8', '#cdbab6'); sleeve([(kx, .010, .185 - .03 * (s > 0)), (kx, .010, .13), (kx, .008, .07)], lambda t: .0405 - .010 * t, sock, 0, 36, 24, s, ((.3, .2, .0035),), thick=.003); z = .172 - .03 * (s > 0); tube([(kx + math.cos(a) * .0425, .010 + math.sin(a) * .0425, z) for a in [i / 24 * TAU for i in range(25)]], .0032, rb, 6); mark('LegL' + side(s)); shoe(kx, '#d8503c', '#99343a', None, s); mark('Foot' + side(s))
    J = bones((0, 0, .55), (0, 0, .64), (0, .004, .765), (0, .014, .925), ((.112, .010, .872), (.150, .024, .735), (.170, -.018, .612)), ((.058, 0, .52), (.066, -.004, .325), (.066, .010, .075))); J['Tuft'] = (top, top + Vector((0, 0, .04)), 'Head'); return 1.305, C, K, J


def lady():
    C = 1.105; K = 1.20; q0 = K / 1.15; SL, SLS = '#f3c59b', '#d99a78'; sk = toon('skin', SL, SLS); fa = toon('face', SL, SLS, ball=(0, .07, C + .12), face=('lady', C, .1 * K), cut=.07); headshape(C, HEAD, fa, nose=(.010, .012, .012, .064), k=2.1, scale=K); hc = Vector((0, .010, C + .134 * K)); rad = tuple(x * K for x in (.0985, .0965, .1125))
    for s in (-1, 1):
        with rec() as r: ball((.010, .019, .028), (0, 0, 0), sk, sub=3)
        move(r.o, (s * .115 * q0, .010, C + .092 * q0), (.10, 0, s * .35))
    mark('Head'); tube([(0, .022, C + .04), (0, .020, C - .01), (0, .014, C - .05)], lambda t: .040 + .012 * max(0, t - .5) * 2, sk, 20); mark(neck(1.07, 1.12))
    # 크게 부푼 뽀글머리. 뭉치마다 펜으로 돌린 동그라미
    hr = toon('hair', '#a89f9b', '#7d7478'); G = random.Random(5); PM = [('b', hc + Vector((0, .012, .008)), (.120 * q0, .118 * q0, .134 * q0))]; e2 = lambda a: 1.10 + .78 * ss(abs(a), .62, .98) + .10 * ss(abs(a), 1.6, 2.4); BL = []
    for i in range(135):
        z = 1 - (i + .5) / 135 * 1.62; th = math.acos(max(-1, z)); az = (i * 2.39996) % TAU - math.pi
        if th > e2(az): continue
        d = Vector((math.sin(az) * math.sin(th), -math.cos(az) * math.sin(th), math.cos(th))); r0 = G.uniform(.026, .033); c = hc + Vector((d.x * .133 * q0, d.y * .128 * q0 + .010, d.z * .146 * q0)); PM.append(('b', c, r0)); BL.append((c, d, r0))
    o = flesh('perm', PM, hr, .0042, 1, .8); find = face_tree(o); dk, wh = toon('curl', '#5f5552', '#4a4146'), toon('curlw', '#efe8e0', '#c0b6b4')
    for i, (c, d, r0) in enumerate(BL):
        X = d.cross(Vector((0, 0, 1))).normalized() if abs(d.z) < .95 else Vector((1, 0, 0)); Y = d.cross(X); a0 = G.uniform(0, 6); w = G.uniform(.0145, .0190); sg = G.choice((-1, 1)); P = []
        for t in range(13): a = a0 + sg * t * .72; q = w * (1 - t * .070); h = find(c + d * .08 + X * math.cos(a) * q + Y * math.sin(a) * q, -d); P.append(h) if h else None
        if len(P) > 8: q = tube(P, lambda t: .0019 * math.sin(max(.12, min(.88, t)) * math.pi) ** .5, wh if i % 6 == 0 else dk, 5, 3); q['ol'] = 0
    # 동그란 안경
    gm = toon('rim', '#7a5138', '#553526'); gz = C + .081 * K; gx = .041 * K; gr = .0262 * K; FT = face_tree([o for o in bpy.data.objects if o.name.startswith('head')][0]); fy = lambda x, z: (FT(Vector((x, -.4, z)), Vector((0, 1, 0))) or Vector((x, -.08, z))).y
    for s in (-1, 1):
        y0 = min(fy(s * gx + math.cos(a) * gr * .8, gz + math.sin(a) * gr * .8) for a in (0, 1, 2, 3, 4, 5)); P = [(s * gx + math.cos(a) * gr, max(y0, fy(s * gx + math.cos(a) * gr, gz + math.sin(a) * gr)) - .0055, gz + math.sin(a) * gr) for a in [i / 48 * TAU for i in range(49)]]; q = tube(P, .0021, gm, 8); q['ol'] = .35
        ox = s * (gx + gr); q = tube([(ox, fy(ox, gz) - .0055, gz + .004), (s * .110 * q0, fy(s * .108 * q0, gz) - .002, gz + .006), (s * .124 * q0, -.010, gz + .008)], .0019, gm, 8, 6); q['ol'] = .35
    ix = gx - gr; q = tube([(-ix, fy(-ix, gz) - .0055, gz + .003), (0, fy(0, gz + .010) - .0065, gz + .010), (ix, fy(ix, gz) - .0055, gz + .003)], .0021, gm, 8, 8); q['ol'] = .35
    mark('Head'); bd = body(.66, .80, .82, .98)
    def dots(col, r0=.16, sc=(16, 13)):
        def f(g, u, v, a, b): fv = g.vec(u * sc[0], v * sc[1], 0); d = g.cell(1.0, v=fv, rand=.55); w = g.noise(5, 1, v=fv); p = g.step(d + (w - .5) * .22, r0 + .01, r0 - .01); q = g.step(d, .062, .050); return g.mix(g.mix(a, col, p), '#f2c14e', q), g.mix(g.mix(b, g.mix(col, '#b98a9a', 1, 'MULTIPLY'), p), '#b98440', q)
        return f
    bl = toon('blouse', '#f5ead4', '#cbb3a6', dots('#d9707a', .22, (17, 7.5))); ve = toon('vest', '#8c3a4c', '#5e2740'); vb = toon('vbind', '#5a2436', '#3d1a2c'); mp = toon('mompe', '#4c4a80', '#343159', dots('#e6c8d2', .24, (9, 11))); ap = toon('apron', '#7fa070', '#577558'); btn = toon('btn', '#f3e2b8', '#c0a27c')
    from mathutils.bvhtree import BVHTree
    T = ring([(.62, .168, -.150, .142), (.70, .172, -.158, .140), (.79, .164, -.156, .126), (.88, .158, -.146, .122), (.96, .152, -.118, .120), (1.02, .140, -.090, .108), (1.055, .108, -.066, .090), (1.075, .070, -.050, .074), (1.085, .052, -.042, .066)], 2.25)
    loop(lambda u, v: (lambda p: p + Vector((math.sin(u * TAU), -math.cos(u * TAU), 0)) * fold(p, .004, 1, 2))(T(u, .64 + .445 * v)), 72, 44, bl, .004)
    for s in (-1, 1):   # 둥근 깃, 조끼
        sheet(lambda u, v, s=s: Vector((s * (.006 + math.sin(u * 2.6) * (.052 + .034 * v)), .010 - math.cos(u * 2.6) * (.052 + .036 * v * math.sin(min(1, u * 1.3 + .25) * math.pi / 2)), 1.090 - .034 * v)), 20, 6, toon('collar', '#fbf3e2', '#d2bcae'), .004)
        vf = lambda u, v, s=s, ex=0: (lambda uu: T(uu if s > 0 else 1 - uu, .738 + .327 * v, .007 + ex))(.042 + .045 * ss(v, .55, 1) + u * (.458 - .045 * ss(v, .55, 1)))
        o = sheet(vf, 60, 44, ve); aa = Vector((s * .16, .005, .955)); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.delete(bm, geom=[q for q in bm.verts if ((q.co.y - aa.y) / .066) ** 2 + ((q.co.z - aa.z) / .078) ** 2 < 1 and q.co.x * s > .09], context='VERTS'); bm.to_mesh(o.data); bm.free(); md = o.modifiers.new('s', 'SOLIDIFY'); md.thickness = .009; md.offset = 1; apply(o); tube([vf(0, v / 30, ex=.008) for v in range(31)], .0075, vb, 8); tube([vf(u / 30, 0, ex=.007) for u in range(31)], .0075, vb, 8)
        TB = BVHTree.FromPolygons([q.co.copy() for q in o.data.vertices], [tuple(q.vertices) for q in o.data.polygons]); E = []
        for i in range(41): a = i / 40 * TAU; q, nn, _, _ = TB.find_nearest(Vector((s * .16, aa.y + math.cos(a) * .070, aa.z + math.sin(a) * .082))); E.append(q)
        tube(E, .0080, vb, 8)
    for z in (.16, .38, .60): ball((.009, .005, .009), vf(.012, z, ex=.018), btn, sub=2)
    mark(bd); SH, EL, WR = (.148, .010, .975), (.224, .024, .812), (.076, -.196, .792)
    for s in (-1, 1):   # 배 앞에 두 손을 포갬. 오른손이 위
        o = s < 0; arm(s, (s * SH[0], *SH[1:]), (s * EL[0], *EL[1:]), (s * (WR[0] - .030 * o), WR[1] - .037 * o, WR[2] + .004 * o), .054, .037, bl, sk, .005, None, s * 3 + 5, .16 if o else .12, .92, ((.62, .12, .006), (.9, .08, .004)), (.36, 1.0), (-s, .06 if o else 0, -.16), (0, .45, 1))
    AP = lambda u, v, ex=0: (lambda z: T(((u - .5) * (.40 + .03 * v)) % 1, max(.66, z), .020 + ex) * 1 + Vector((0, -.05 * max(0, .68 - z) / .2, min(0, z - .66))))(.45 + .29 * v); sheet(lambda u, v: AP(u, v) + Vector((0, .008 * math.sin(u * 21) * (1 - v), 0)), 50, 24, ap, .005); pk = lambda u, v: AP(.24 + u * .52, .34 + v * .36, .009); sheet(pk, 24, 8, ap, .004); tube([pk(u / 20, 1) for u in range(21)], .0026, btn, 6); loop(lambda u, v: T(u, .724 + .024 * v, .025), 72, 3, ap, .004)
    def aw(p): k = .55 * (1 - ss(p.z, .50, .66)); f = ss(p.x, -.05, .05); w = bd(p); return {'Hips': w['Hips'] * (1 - k), 'Spine': w['Spine'], 'Chest': w['Chest'], 'LegUL': k * (1 - f), 'LegUR': k * f}
    mark(aw)
    for s in (-1, 1):
        hx = s * .086; sleeve([(hx * .92, .000, .655), (hx, -.002, .52), (hx * 1.04, -.006, .34), (hx, .006, .100)], lambda t: .092 - .022 * t + .010 * math.exp(-((t - .86) / .09) ** 2) - .026 * ss(t, .93, 1), mp, .0065, 56, 56, s * 5, ((.60, .10, .004), (.90, .07, .007)), (1, 1.4)); mark(leg(s, .54, .66, .29, .39)); sock = toon('sock', '#f7f0e2', '#c9b4ae'); tube([(hx, .008, .13), (hx, .008, .03)], .032, sock, 20); mark('LegL' + side(s))
        with rec() as r:
            ball((.037, .080, .026), (0, -.036, .034), sock, sub=3); P = ring([(.002, .043, -.128, .066), (.022, .045, -.130, .068)], 2.6); loop(lambda u, v: P(u, .002 + .020 * v), 40, 3, toon('ssole', '#e6d3b0', '#b0977e'), .003); sheet(lambda u, v: Vector(((u - .5) * .07, -.11 + v * .16, .020)), 3, 6, toon('ssole2', '#e6d3b0', '#b0977e')); sheet(lambda u, v: Vector((-math.cos(u * math.pi) * .046, -.048 - .052 * v + .010 * math.sin(u * math.pi), .020 + math.sin(u * math.pi) ** .8 * (.050 - .016 * v))), 24, 8, toon('slip', '#4f8f8c', '#34616b'), .006)
        move(r.o, (hx, 0, 0), (0, 0, s * .22)); mark('Foot' + side(s))
    return 1.465, C, K, bones((0, 0, .64), (0, .010, .72), (0, .014, .89), (0, .016, 1.085), (SH, EL, WR), ((.084, 0, .60), (.089, -.006, .34), (.086, .008, .09)))


def dress(C, K):
    """유니티 셰이더가 읽을 것. face: 얼굴 그림 붙을 자리, ol: 테두리 굵기랑 그늘 문턱"""
    for o in [o for o in bpy.data.objects if o.type == 'MESH']:
        me = o.data; hd = o.name == 'head'; a = .1 * K; k = o.get('ol', 1.0); me.shade_smooth(); fu = me.uv_layers.new(name='face', do_init=False); ol = me.uv_layers.new(name='ol', do_init=False); at = me.attributes.new('ball', 'FLOAT', 'POINT')
        for p in me.polygons:
            on = hd and max(me.vertices[i].co.y for i in p.vertices) < .02
            for li, i in zip(p.loop_indices, p.vertices): c = me.vertices[i].co; fu.data[li].uv = ((c.x + a) / (2 * a), (c.z - C) / (2 * a) + .05) if on else (0, 0); ol.data[li].uv = (k * (.75 + .5 * mnoise.noise(c * 14)), .07 if hd else .42)
        if hd: at.data.foreach_set('value', [1.0] * len(me.vertices))


def finish(o, C):
    """그림 자리를 atlas, face, ol 차례로 다시 깔고, 얼굴 결은 공처럼 부풀림"""
    me = o.data; n = len(me.loops) * 2; keep = {}
    for k in ('atlas', 'face', 'ol'): a = np.empty(n, np.float32); me.uv_layers[k].data.foreach_get('uv', a); keep[k] = a
    for k in [l.name for l in me.uv_layers]: me.uv_layers.remove(me.uv_layers[k])
    for k, a in keep.items(): me.uv_layers.new(name=k, do_init=False).data.foreach_set('uv', a)
    ball = Vector((0, .07, C + .12)); at = me.attributes['ball'].data; N = [(v.co - ball).normalized() if at[v.index].value > .5 else v.normal.copy() for v in me.vertices]; me.attributes.remove(me.attributes['ball']); me.normals_split_custom_set_from_vertices(N)


if __name__ == '__main__':
    A = args(); prev = A[0] == 'preview'; w = A[1] if prev else A[0]; reset(); H, C, K, J = globals()[w](); print('[kit] parts', len(bpy.data.objects))
    if prev:
        outline([o for o in bpy.data.objects if o.type == 'MESH']); p = A[-1]; Z = H - .150 if w == 'boy' else H - .165
        V = {'': ((-1.15, -3.3, H * .75), (0, 0, H * .49), 26, (640, 900), (-.65, -.70, .75)), '_front': ((-.30, -1.45, Z + .03), (0, -.01, Z - .035), 25, (1200, 1200), (-.65, -.70, .75)), '_side': ((-1.42, -.40, Z + .03), (0, .0, Z - .035), 25, (900, 900), (-.75, -.45, .75)), '_back': ((1.5, 3.1, H * .75), (0, 0, H * .49), 26, (640, 900), (.75, .60, .75)), '_hands': ((-.35, -1.2, 1.0), (0, -.05, .74 if w == 'boy' else .82), 25, (900, 900), (-.65, -.70, .75))}
        for v in os.environ.get('VIEW', ' _front _side _back').split(' '): shoot(p.replace('.png', v + '.png'), *V[v])
    else:
        dress(C, K); o = join(w); bake(o, w, 4096, 8, floor=False, kinds=(('EMIT', '_e1', 'C', 1, 94), ('EMIT', '_e2', 'S', 1, 94))); finish(o, C); o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new(w)); o.data.polygons.foreach_set('material_index', [0] * len(o.data.polygons)); a = rig(w, J, o); export(w, [a, o], arm=True)
