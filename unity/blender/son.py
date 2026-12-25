# 내 눈 시점에서 보이는 큰 손. 손가락 마디마다 뼈가 있어서 유니티에서 굽혔다 폈다 함
# 미리 보기: PV=폴더 ./run.sh son.py son   뽑기: ./run.sh son.py son
# 팔은 짧고 통통한 팔뚝(Arm)에 남색 반팔 소매(Sleeve). 소매는 유니티에서 어깨 쪽으로 늘 이어지게 돌리고 늘임
# 자리: 손목이 0, 손가락은 -y로 뻗음, 손등이 +z, 엄지는 +x (오른손). 다 편 모양으로 만들고 굽히는 건 뼈로
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from folk import *
from mathutils import Quaternion

# 손가락: 뿌리 자리, 마디 길이 셋, 굵기, 옆으로 벌어진 각도. 아홉 살이라 짧고 끝이 통통함
F = {'I': ((.0255, -.074, .0010), (.0345, .0225, .0190), .0076, 7), 'M': ((.0087, -.079, .0032), (.0380, .0255, .0200), .0079, 1.5), 'R': ((-.0084, -.0765, .0024), (.0350, .0235, .0192), .0075, -4), 'P': ((-.0243, -.068, -.0014), (.0272, .0172, .0168), .0066, -11)}
TH = ((.0190, -.016, -.0085), (.0400, -.041, -.0165), (.0545, -.068, -.0195), (.0618, -.091, -.0185))   # 엄지
ELB = .176      # 손목에서 팔꿈치까지


def chain(n):
    b, L, r, a = F[n]; p = Vector(b); d = Vector((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0)); P = [p]
    for l in L: p = p + d * l; P.append(p)
    return P, r


def son():
    sk = toon('skin', SKN, SKS, cut=.40); P = []; E = lambda c, s, r=(0, 0, 0): P.append(('b', c, s, r)); T = [Vector(t) for t in TH]
    # 손바닥: 손가락마다 손목에서 뻗는 뼈대를 깔고, 엄지 두덩이랑 새끼 쪽 두덩을 얹음
    for n, (rr, dz) in {'I': (.0110, .001), 'M': (.0114, .0022), 'R': (.0108, .0016), 'P': (.0098, 0)}.items():
        q = Vector(F[n][0]); o = Vector((q.x * .50, -.006, .001)); P.append(('c', o + Vector((0, 0, dz)), q + Vector((0, .006, 0)), rr * 1.10, rr))
    E((.0165, -.034, -.0085), (.0145, .0300, .0118), (0, 0, .42)); E((-.0180, -.030, -.0058), (.0118, .0330, .0112), (0, 0, -.10)); E((.004, -.066, -.0050), (.0290, .0110, .0085)); E((0, -.030, 0), (.0265, .0330, .0120))
    # 손목은 납작하고 팔뚝은 가운데가 통통함
    for i in range(41):
        u = i / 40; y = .002 + u * (ELB - .002); w = mono([(0, .0215, .0158), (.12, .0205, .0160), (.40, .0262, .0232), (.68, .0305, .0282), (.88, .0292, .0276), (1, .0280, .0272)], u); E((0, y, -.0010 * math.sin(u * 3.14)), (w[0], .024, w[1]))
    E((0, ELB + .004, .0055), (.0225, .0200, .0245)); P += [('c', (0, ELB, 0), (0, ELB + .10, 0), .0268, .0300)]; E((-.0175, .004, .0085), (.0062, .0075, .0060))
    for n in F:
        Q, r = chain(n); d = (Q[1] - Q[0]).normalized()
        for i, (a, b) in enumerate(zip(Q, Q[1:])): P.append(('c', a, b if i < 2 else b - d * r * .80, r * (1.12, .99, .93)[i], r * (.96, .91, .80)[i]))
        for i in (0, 1, 2): E(Q[i] + Vector((0, 0, (.0022, .0008, .0004)[i])), (r * (1.14, 1.05, .97)[i], r * (1.25, 1.1, .9)[i], r * (1.02, 1.03, .97)[i]))
        E(Q[2].lerp(Q[3], .50) + Vector((0, 0, -r * .20)), (r * .90, r * 1.25, r * .82), (0, 0, math.radians(F[n][3]))); E(Q[0].lerp(Q[1], .5) + Vector((0, 0, -r * .28)), (r * .95, r * 1.7, r * .85), (0, 0, math.radians(F[n][3])))
    P += [('c', T[0], T[1], .0118, .0108), ('c', T[1], T[2], .0100, .0091), ('c', T[2], T[3] - (T[3] - T[2]).normalized() * .0065, .0093, .0076), ('b', T[2], .0097), ('b', T[1], .0112)]; E(T[2].lerp(T[3], .55) + Vector((-.0022, 0, -.0022)), (.0080, .0108, .0078), (0, 0, .30))
    # 막대는 공을 촘촘히 꿰어서 마디지지 않게
    R = []
    for q in P:
        if q[0] == 'b': R.append(q); continue
        _, a, b, r0, r1 = q; a, b = Vector(a), Vector(b); n = max(2, int((b - a).length / (min(r0, r1) * .22))); R += [('b', a.lerp(b, i / n), r0 + (r1 - r0) * i / n) for i in range(n + 1)]
    o = flesh('hand', R, sk, .00105, 9, .15)
    # 마디 주름. 손등 쪽 마디마다 짧은 선
    ln = toon('crease', '#d98f63', '#b86d48')
    def crease(c, x, up, w):
        q = sheet(lambda u, v: c + x * (w * (u - .5)) + up * (-.55 * w * (2 * u - 1) ** 2 * .62) + x.cross(up) * (.00034 * (v - .5) * 2 * math.sin(math.pi * min(.96, max(.04, u)))), 10, 2, ln, .0003); q['ol'] = 0
    for n in F:
        Q, r = chain(n)
        for i, k in ((1, 1.02), (2, .96)): d = (Q[i + 1] - Q[i]).normalized(); x = d.cross(Vector((0, 0, 1))); [crease(Q[i] + d * (s * .0011) + Vector((0, 0, r * 1.05 * k + .0003)), x, Vector((0, 0, 1)), r * (1.15 - abs(s) * .25)) for s in (-1, 1)]
    # 손톱
    nm = toon('nail', '#ffe3cd', '#e6b296')
    def nail(p, d, up, w, l):
        d = d.normalized(); s = d.cross(up).normalized(); up = s.cross(d).normalized()
        q = sheet(lambda u, v: p + d * (l * (v - .5)) + s * (w * (u - .5) * (1 - .30 * abs(2 * v - 1) ** 3)) - up * (w * .85 * (u - .5) ** 2) + up * .0004 * math.sin(v * math.pi), 10, 10, nm, .0012); q['ol'] = .35; return q
    for n in F: Q, r = chain(n); d = Q[3] - Q[2]; nail(Q[3] - d.normalized() * .0050 + Vector((0, 0, r * .80)), d + Vector((0, 0, -.0022)), Vector((0, 0, 1)), r * 1.32, .0098)
    d = T[3] - T[2]; tu = Vector((.62, 0, .78)); nail(T[3] - d.normalized() * .0050 + tu * .0074, d + tu * -.002, tu, .0126, .0122)

    # 뼈 무게: 마디 사이에서 부드럽게 넘어감
    names = {}
    for n in F: names[n] = chain(n)[0]
    def seg(p, a, b): t = max(0, min(1, (p - a).dot(b - a) / (b - a).length_squared)); return (p - a.lerp(b, t)).length
    def w(p):
        if p.y > -.014: k = ss(p.y, -.014, .040); return {'Wrist': 1 - k, 'Arm': k * (1 - ss(p.y, ELB - .026, ELB + .026)), 'Sleeve': k * ss(p.y, ELB - .026, ELB + .026)}
        best, bd = "M", 1e9
        for n, Q in names.items():
            e = min(seg(p, a, b) for a, b in zip(Q, Q[1:])) / F[n][2]
            if e < bd: bd, best = e, n
        et = min(seg(p, a, b) / r for a, b, r in ((T[0], T[1], .0150), (T[1], T[2], .0112), (T[2], T[3], .0105)))
        def finger():
            Q = names[best]; d = (Q[1] - Q[0]).normalized(); q = .0068; k = [ss((p - Q[i]).dot(d), -q * (1.7 if i == 0 else 1), q) for i in range(3)]
            return {'Wrist': 1 - k[0], best + '1': k[0] * (1 - k[1]), best + '2': k[0] * k[1] * (1 - k[2]), best + '3': k[0] * k[1] * k[2]}
        th = ss(bd - et, -.30, .55) * (1 - ss(-p.y, .046, .066) * (1 - ss(p.x, .037, .045))) if p.x > .004 else 0
        if th > 0:
            y = lambda i: (T[i] - T[i - 1]).normalized().lerp((T[min(3, i + 1)] - T[i]).normalized(), .5) if i else (T[1] - T[0]).normalized()
            k = [ss((p - T[i]).dot(y(i)), -(.018, .011, .008)[i], (.020, .011, .008)[i]) for i in range(3)]; W = {'Wrist': 1 - k[0], 'T1': k[0] * (1 - k[1]), 'T2': k[0] * k[1] * (1 - k[2]), 'T3': k[0] * k[1] * k[2]}; G = finger(); return {n: W.get(n, 0) * th + G.get(n, 0) * (1 - th) for n in {*W, *G}}
        return finger()
    mark(w)
    nv, rb = toon('navy', '#2f5490', '#203a6c', cut=.40), toon('rib', '#26467c', '#1a305c', cut=.40); from doll import sleeve
    sleeve([(0, ELB + .034, 0), (0, ELB + .10, .004), (0, ELB + .20, .008), (0, ELB + .30, .014)], lambda t: .0405 + .008 * ss(t, 0, .6), nv, .0045, 48, 50, 3, ((.10, .07, .0030), (.34, .10, .0045), (.66, .10, .0036)), thick=.004)
    sleeve([(0, ELB + .029, 0), (0, ELB + .037, .0004), (0, ELB + .045, .0009)], lambda t: .0424, rb, .0008, 48, 6, 2, thick=.004)
    mark(lambda p: {'Sleeve': 1})
    J = {'Wrist': ((0, .012, 0), (0, -.06, 0), None), 'Arm': ((0, .012, 0), (0, ELB, 0), 'Wrist'), 'Sleeve': ((0, ELB, 0), (0, ELB + .30, 0), 'Arm')}
    for n, Q in names.items():
        for i in range(3): J[n + str(i + 1)] = (Q[i], Q[i + 1], 'Wrist' if i == 0 else n + str(i))
    for i in range(3): J['T' + str(i + 1)] = (T[i], T[i + 1], 'Wrist' if i == 0 else 'T' + str(i))
    return J


# 엄지 배가 검지 손톱을 앞에서 막고 있는 딱밤 모양. Son.cs에도 같은 숫자가 있음
HOOK = (40, 104, 57), ((-3, 8, 22), (24, -30, -45), (-3, -30, -44))


def pose(ao, curl, thumb=((0, 0, 0),) * 3):
    """미리 보기용. curl[손가락] = 마디 셋 굽힌 각도"""
    bpy.context.view_layer.objects.active = ao; bpy.ops.object.mode_set(mode='POSE')
    def turn(n, ax, deg):
        b = ao.pose.bones[n]; M = b.bone.matrix_local.to_3x3(); b.rotation_mode = 'QUATERNION'; b.rotation_quaternion = Quaternion(M.inverted() @ Vector(ax), math.radians(deg)) @ b.rotation_quaternion
    for n, c in curl.items():
        for i, d in enumerate(c): turn(n + str(i + 1), (1, 0, 0), d)
    for i, (a, b, c) in enumerate(thumb): turn('T' + str(i + 1), (0, 0, 1), c); turn('T' + str(i + 1), (0, 1, 0), b); turn('T' + str(i + 1), (1, 0, 0), a)
    bpy.ops.object.mode_set(mode='OBJECT'); bpy.context.view_layer.update()


if __name__ == '__main__':
    A = args(); prev = A[0] == 'preview'; reset(); J = son()
    if prev:
        c, t = HOOK; P = {'flat': ({}, ((0, 0, 0),) * 3), 'cock': ({'I': c, 'M': (48, 78, 40), 'R': (56, 84, 44), 'P': (60, 82, 44)}, t), 'pinch': ({'I': (50, 44, 22), 'M': (56, 50, 26), 'R': (60, 62, 34), 'P': (62, 66, 36)}, ((14, 34, 24), (10, -8, -18), (0, -8, -20))), 'rest': ({'I': (18, 24, 12), 'M': (24, 30, 16), 'R': (30, 34, 18), 'P': (34, 36, 20)}, ((4, 10, 6), (4, -8, -8), (0, -6, -8)))}
        objs = [o for o in bpy.data.objects if o.type == 'MESH']; outline(objs, .0012); o = join('son'); ao = rig('son', J, o); ao.location.z = .3; p = A[-1]
        for n in os.environ.get('VIEW', 'flat pinch rest cock').split(' '):
            for b in ao.pose.bones: b.rotation_mode = 'QUATERNION'; b.rotation_quaternion = (1, 0, 0, 0)
            pose(ao, *P[n])
            for k, (c, l) in {'top': ((-.10, .40, .42), (-.01, .03, 0)), 'side': ((.36, -.06, .06), (.01, -.06, -.01)), 'palm': ((.14, -.20, -.24), (.005, -.055, -.005))}.items(): shoot(p.replace('.png', f'_{n}_{k}.png'), Vector(c) + Vector((0, 0, .3)), Vector(l) + Vector((0, 0, .3)), 32, (700, 600))
    else:
        for o in [o for o in bpy.data.objects if o.type == 'MESH']:
            me = o.data; k = o.get('ol', 1.0); me.shade_smooth(); fu = me.uv_layers.new(name='face', do_init=False); ol = me.uv_layers.new(name='ol', do_init=False); me.attributes.new('ball', 'FLOAT', 'POINT')
            for l, li in zip(me.loops, range(len(me.loops))): fu.data[li].uv = (0, 0); ol.data[li].uv = (k * (.75 + .5 * mnoise.noise(me.vertices[l.vertex_index].co * 40)), .40)
        o = join('son'); bake(o, 'son', 1024, 8, floor=False, kinds=(('EMIT', '_e1', 'C', 1, 94), ('EMIT', '_e2', 'S', 1, 94))); finish(o, 0); o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new('son')); o.data.polygons.foreach_set('material_index', [0] * len(o.data.polygons)); a = rig('son', J, o); export('son', [a, o], arm=True)
