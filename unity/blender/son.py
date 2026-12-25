# 내 눈 시점에서 보이는 큰 손. 손가락 마디마다 뼈가 있어서 유니티에서 굽혔다 폈다 함
# 미리 보기: PV=폴더 ./run.sh son.py son   뽑기: ./run.sh son.py son
# 팔은 짧고 통통한 팔뚝(Arm)에 남색 반팔 소매(Sleeve). 소매는 유니티에서 어깨 쪽으로 늘 이어지게 돌리고 늘임
# 자리: 손목이 0, 손가락은 -y로 뻗음, 손등이 +z, 엄지는 +x (오른손). 다 편 모양으로 만들고 굽히는 건 뼈로
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from folk import *
from mathutils import Quaternion

# 손가락: 뿌리 자리, 마디 길이 셋, 굵기, 옆으로 벌어진 각도
F = {'I': ((.0275, -.076, .001), (.036, .024, .019), .0083, 9), 'M': ((.0092, -.081, .004), (.039, .026, .020), .0085, 2), 'R': ((-.0092, -.078, .003), (.036, .024, .019), .0083, -5), 'P': ((-.0262, -.069, -.002), (.028, .018, .016), .0073, -13)}
TH = ((.0235, -.020, -.008), (.0470, -.044, -.016), (.0600, -.071, -.019), (.0670, -.095, -.018))   # 엄지


def chain(n):
    b, L, r, a = F[n]; p = Vector(b); d = Vector((math.sin(math.radians(a)), -math.cos(math.radians(a)), 0)); P = [p]
    for l in L: p = p + d * l; P.append(p)
    return P, r


def son():
    sk = toon('skin', SKN, SKS, cut=.40); P = [('b', (0, -.043, 0), (.034, .040, .0165)), ('b', (.016, -.034, -.006), (.020, .028, .017)), ('b', (-.020, -.036, -.003), (.017, .032, .0155)), ('c', (0, .012, 0), (0, -.020, 0), .0235, .025), ('c', (0, .012, 0), (0, .056, 0), .0235, .0280), ('c', (0, .056, 0), (0, .110, 0), .0280, .0345), ('c', (0, .110, 0), (0, .160, 0), .0345, .0365), ('c', (0, .160, 0), (0, .235, 0), .0365, .0370)]
    for n in F:
        Q, r = chain(n); P.append(('c', Q[0] + Vector((0, .034, -.002)), Q[0], r * 1.10, r * 1.14))
        for i, (a, b) in enumerate(zip(Q, Q[1:])): P.append(('c', a, b, r * (1.06, 1.0, .95)[i], r * (1.0, .95, .84)[i]))
        for i in (0, 1, 2): P.append(('b', Q[i] + Vector((0, 0, .0010)), r * (1.14, 1.05, 1.0)[i]))
    T = [Vector(t) for t in TH]; P += [('c', T[0], T[1], .0150, .0120), ('c', T[1], T[2], .0110, .0103), ('c', T[2], T[3], .0106, .0088), ('b', T[2], .0108), ('b', T[1], .0120)]
    o = flesh('hand', P, sk, .0014, 10, .40)
    # 손톱
    nm = toon('nail', '#ffe3cd', '#e6b296')
    def nail(p, d, up, w, l):
        d = d.normalized(); s = d.cross(up).normalized(); up = s.cross(d).normalized()
        q = sheet(lambda u, v: p + d * (l * (v - .5)) + s * (w * (u - .5) * (1 - .30 * abs(2 * v - 1) ** 3)) - up * (w * .85 * (u - .5) ** 2) + up * .0004 * math.sin(v * math.pi), 10, 10, nm, .0012); q['ol'] = .35; return q
    for n in F: Q, r = chain(n); d = Q[3] - Q[2]; nail(Q[3] - d.normalized() * .0010 + Vector((0, 0, r * .86)), d, Vector((0, 0, 1)), r * 1.45, .0125)
    d = T[3] - T[2]; tu = Vector((.62, 0, .78)); nail(T[3] - d.normalized() * .002 + tu * .0088, d, tu, .0150, .0150)

    # 뼈 무게: 마디 사이에서 부드럽게 넘어감
    names = {}
    for n in F: names[n] = chain(n)[0]
    def seg(p, a, b): t = max(0, min(1, (p - a).dot(b - a) / (b - a).length_squared)); return (p - a.lerp(b, t)).length
    def w(p):
        if p.y > -.014: k = ss(p.y, -.014, .062); return {'Wrist': 1 - k, 'Arm': k * (1 - ss(p.y, .108, .185)), 'Sleeve': k * ss(p.y, .108, .185)}
        best, bd = "M", 1e9
        for n, Q in names.items():
            e = min(seg(p, a, b) for a, b in zip(Q, Q[1:])) / F[n][2]
            if e < bd: bd, best = e, n
        et = min(seg(p, a, b) / r for a, b, r in ((T[0], T[1], .0150), (T[1], T[2], .0112), (T[2], T[3], .0105)))
        if et < bd and (p.x > .030 or et < .9):
            y = lambda i: (T[i] - T[i - 1]).normalized().lerp((T[min(3, i + 1)] - T[i]).normalized(), .5) if i else (T[1] - T[0]).normalized()
            k = [ss((p - T[i]).dot(y(i)), -.010, .010) for i in range(3)]; return {'Wrist': 1 - k[0], 'T1': k[0] * (1 - k[1]), 'T2': k[0] * k[1] * (1 - k[2]), 'T3': k[0] * k[1] * k[2]}
        Q = names[best]; d = (Q[1] - Q[0]).normalized(); q = .0068; k = [ss((p - Q[i]).dot(d), -q * (1.5 if i == 0 else 1), q) for i in range(3)]
        return {'Wrist': 1 - k[0], best + '1': k[0] * (1 - k[1]), best + '2': k[0] * k[1] * (1 - k[2]), best + '3': k[0] * k[1] * k[2]}
    mark(w)
    nv, rb = toon('navy', '#2f5490', '#203a6c', cut=.40), toon('rib', '#26467c', '#1a305c', cut=.40); from doll import sleeve
    sleeve([(0, .158, 0), (0, .24, .005), (0, .34, .010), (0, .46, .02)], lambda t: .0435 + .006 * ss(t, 0, .5), nv, .0050, 48, 50, 3, ((.10, .07, .0035), (.34, .10, .0050), (.66, .10, .0040)), thick=.004)
    sleeve([(0, .152, 0), (0, .162, .0006), (0, .171, .0012)], lambda t: .0458, rb, .0008, 48, 6, 2, thick=.005)
    mark(lambda p: (lambda k: {'Arm': 1 - k, 'Sleeve': k})(ss(p.y, .108, .185)))
    J = {'Wrist': ((0, .012, 0), (0, -.06, 0), None), 'Arm': ((0, .012, 0), (0, .137, 0), 'Wrist'), 'Sleeve': ((0, .137, 0), (0, .46, 0), 'Arm')}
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
        c, t = HOOK; P = {'flat': ({}, ((0, 0, 0),) * 3), 'cock': ({'I': c, 'M': (48, 78, 40), 'R': (56, 84, 44), 'P': (60, 82, 44)}, t)}
        objs = [o for o in bpy.data.objects if o.type == 'MESH']; outline(objs, .0012); o = join('son'); ao = rig('son', J, o); ao.location.z = .3; p = A[-1]
        for n in os.environ.get('VIEW', 'flat cock').split(' '):
            for b in ao.pose.bones: b.rotation_mode = 'QUATERNION'; b.rotation_quaternion = (1, 0, 0, 0)
            pose(ao, *P[n])
            for k, (c, l) in {'top': ((-.10, .40, .42), (-.01, .03, 0)), 'side': ((.36, -.06, .06), (.01, -.06, -.01))}.items(): shoot(p.replace('.png', f'_{n}_{k}.png'), Vector(c) + Vector((0, 0, .3)), Vector(l) + Vector((0, 0, .3)), 32, (700, 600))
    else:
        for o in [o for o in bpy.data.objects if o.type == 'MESH']:
            me = o.data; k = o.get('ol', 1.0); me.shade_smooth(); fu = me.uv_layers.new(name='face', do_init=False); ol = me.uv_layers.new(name='ol', do_init=False); me.attributes.new('ball', 'FLOAT', 'POINT')
            for l, li in zip(me.loops, range(len(me.loops))): fu.data[li].uv = (0, 0); ol.data[li].uv = (k * (.75 + .5 * mnoise.noise(me.vertices[l.vertex_index].co * 40)), .40)
        o = join('son'); bake(o, 'son', 1024, 8, floor=False, kinds=(('EMIT', '_e1', 'C', 1, 94), ('EMIT', '_e2', 'S', 1, 94))); finish(o, 0); o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new('son')); o.data.polygons.foreach_set('material_index', [0] * len(o.data.polygons)); a = rig('son', J, o); export('son', [a, o], arm=True)
