# 나비 요요, 딱딱이, 물 고리 넣기(jna). 문방구에서 파는 것. 앞이 -y, 위가 +z
# 미리 보기: PV=폴더 ./run.sh jna.py jna (여러 장)   뽑기: ./run.sh jna.py jna
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys import *
M_ = .001; cos, sin, pi = math.cos, math.sin, math.pi
FONT = 'C:/Windows/Fonts/NanumGothic.ttf'      # OFL


def V(x, y, z): return Vector((x, y, z)) * M_          # mm로 적음
def Q(pr): return [(a * M_, b * M_) for a, b in pr]
def tn(name, c, rough=.26, dirt=.3):
    """toys.tiny랑 같은데 얇은 돋을새김이 통째로 허옇게 뜨지 않게 닳은 폭을 줄임"""
    g = Graph(name); mid = g.noise(60, 3); sw = g.noise(1, 3, .6, v=g.sc((260, 1700, 900), v=g.warp(.004, 160))); w = g.mix(c, '#ffffff', .5)
    col = g.mix(c, w, g.step(mid, .45, .75) * .10); scr = g.step(sw, .70, .74); col = g.mix(col, w, scr * .40); col = g.mix(col, '#2c2119', g.step(g.dirt(.0030), .35, .95) * dirt)
    col = g.mix(col, w, g.edge(.00022, 420, .50, .74) * .40); return g.done(col, rough + mid * .10 + scr * .2, 0, mid * .05 - scr * .1, .0002, .0003)


def T(n, c, r=.26, d=.3): return bpy.data.materials.get(n) or tn(n, c, r, d)
def tick(size, loc, mat, a=0, ax='z', tp=.7):
    """작은 살. 끝이 살짝 좁은 여섯 면(세모 아끼기). 살이 +z로 솟음"""
    o = box(size, (0, 0, 0), mat, (0, 0, 0), 0, 1, tp); bm = bmesh.new(); bm.from_mesh(o.data); bm.normal_update(); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.normal.z < -.9], context='FACES'); bm.to_mesh(o.data); bm.free(); return move([o], loc, (0, 0, a) if ax == 'z' else a)[0]


def loft(loops, mat, cap0=False, cap1=False):
    """점 수가 같은 고리들을 이어 붙임"""
    n = len(loops[0]); vs = [p for l in loops for p in l]; fs = []
    for j in range(len(loops) - 1):
        for i in range(n): a, b = j * n + i, j * n + (i + 1) % n; fs.append((a, b, b + n, a + n))
    if cap0: fs.append(tuple(range(n))[::-1])
    if cap1: fs.append(tuple(range((len(loops) - 1) * n, len(loops) * n)))
    return obj('loft', vs, fs, mat)


def rr(w, h, r, y, cz=0, tp=0, k=9):
    """둥근 네모 고리. 앞(-y)에서 보면 시계 반대로 돎. tp는 위로 갈수록 좁아지는 몫"""
    o = []
    for cx, cz_, a0 in ((1, 1, 0), (-1, 1, pi / 2), (-1, -1, pi), (1, -1, 3 * pi / 2)):
        for i in range(k + 1):
            a = a0 + i / k * pi / 2; x = cx * (w / 2 - r) + cos(a) * r; z = cz_ * (h / 2 - r) + sin(a) * r; o.append(V(x * (1 - tp * (z / h + .5)), y, z + cz))
    return o


def ext(polys, y0, h, mat, bev=.15, seg=1, text=None, size=8, res=4, M=None, fat=0, solid=False):
    """x-z 그림을 앞(-y)으로 h만큼 돋움. polys 가운데 안쪽 것은 구멍. 단위 mm"""
    if text:
        c = bpy.data.curves.new('t', 'FONT'); c.body = text; c.size = size; c.align_x = 'CENTER'; c.align_y = 'CENTER'; c.font = bpy.data.fonts.load(FONT, check_existing=True); c.resolution_u = res
    else:
        c = bpy.data.curves.new('p', 'CURVE'); c.dimensions = '2D'
        for p in polys:
            s = c.splines.new('POLY'); s.points.add(len(p) - 1); s.use_cyclic_u = True
            for q, (x, z) in zip(s.points, p): q.co = (x, z, 0, 1)
    c.fill_mode = 'BOTH'; c.extrude = max(h / 2 - bev, .001); c.bevel_depth = bev; c.bevel_resolution = seg - 1; c.offset = fat - bev
    t = bpy.data.objects.new('t', c); bpy.context.collection.objects.link(t); bpy.context.view_layer.update()
    me = bpy.data.meshes.new_from_object(t.evaluated_get(bpy.context.evaluated_depsgraph_get())); bpy.data.objects.remove(t)
    me.transform(Matrix.Scale(M_, 4) @ (M or Matrix()) @ Matrix.Translation((0, y0 - h / 2, 0)) @ Matrix.Rotation(pi / 2, 4, 'X'))
    bm = bmesh.new(); bm.from_mesh(me); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=2e-6); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    if h < 3 and not solid:       # 돋을새김 뒤쪽은 안 보이니 뗌
        w = ((M or Matrix()).to_3x3() @ Vector((0, 1, 0))).normalized(); bm.normal_update(); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.normal.dot(w) > .3 or (h < .2 and f.normal.dot(w) > -.5)], context='FACES')
    bm.to_mesh(me); bm.free()
    me.materials.clear(); me.materials.append(mat); me.polygons.foreach_set('material_index', [0] * len(me.polygons)); me.shade_smooth(); o = bpy.data.objects.new('ext' + (text or ''), me); bpy.context.collection.objects.link(o); return o


def circ(r, x=0, z=0, n=32, r2=None): return [(x + cos(i / n * TAU) * r, z + sin(i / n * TAU) * (r2 or r)) for i in range(n)]
def star(R, r, x=0, z=0, a0=pi / 2, n=5): return [(x + cos(a0 + i * pi / n) * (r if i % 2 else R), z + sin(a0 + i * pi / n) * (r if i % 2 else R)) for i in range(n * 2)]
def tr(p, dx=0, dz=0, a=0, k=1): return [(dx + k * (x * cos(a) - z * sin(a)), dz + k * (x * sin(a) + z * cos(a))) for x, z in p]
def paint(polys, y0, h, mat, off=(.18, -.12), bev=.15):
    """돋을새김에 칠한 것. 칠이 옆으로 살짝 삐져나와 있음"""
    ext(polys, y0, h, mat, bev); ext([tr(p, *off) for p in polys], y0 + .05, .11, mat, 0, 1)


# ── 요요 ──
def jelly(name, c, deep, L, n=20):
    """속이 비치는 테. 안쪽 살이 어둡게 비침. L은 펼쳐 둔 거리"""
    g = Graph(name); x, y, z = g.xyz(); a = g.math('ARCTAN2', z - L[2], y - L[1]); w = g.math('ABSOLUTE', g.math('SINE', a * (n / 2)))
    r = g.math('SQRT', (y - L[1]) * (y - L[1]) + (z - L[2]) * (z - L[2])); e = g.step(r, .0262, .0283); col = g.mix(deep, c, g.step(r, .0236, .0258) * .62 + .30); col = g.mix(col, deep, g.step(w, .30, .10) * .34 * (1 - e * .6)); col = g.mix(col, g.mix(c, '#ffffff', .62), e * .62); col = g.mix(col, g.mix(c, '#ffffff', .4), g.step(g.noise(70, 2), .45, .7) * .18)
    col = g.mix(col, '#ffffff', g.step(g.cell(900), .13, .07) * .16); sw = g.step(g.noise(1, 3, .6, v=g.sc((900, 1700, 260), v=g.warp(.004, 160))), .70, .75); col = g.mix(col, '#ffffff', sw * .35 + g.edge(.0005, 420, .48, .72) * .35)
    return g.done(col, .10 + sw * .25, 0, w * .02 - sw * .1, .0002, .0003)


BOLT = [(-1.5, 14.6), (6.6, 13.2), (3.0, 4.6), (8.4, 4.0), (-5.6, -14.8), (-1.7, -3.6), (-7.6, -2.6)]
def yoyo(k, body, c, deep, cap, pic, pic2, L):
    b = T('jyb%d' % k, body, .17, .3); rm = jelly('jyr%d' % k, c, deep, L); cp = T('jyc%d' % k, cap, .22, .35); p1 = T('jyp%d' % k, pic, .30, .2); p2 = T('jyq%d' % k, pic2, .30, .2); st = T('jys', '#ece4cf', .85, .5)
    with rec() as r:
        for s in (1, -1):
            with rec() as h:       # 한쪽 원판. 바깥이 +z
                # 줄이 닿는 안쪽. 층이 지고, 가운데에 줄을 무는 살 열둘
                lathe(Q([(3.4, 1.25), (7.6, 1.25), (8.4, 2.0), (12.6, 3.6), (12.9, 3.95), (13.5, 4.1), (18.6, 7.4), (18.8, 7.85), (19.4, 8.0), (22.6, 10.4), (24.2, 11.6), (24.3, 12.1)])[::-1], (0, 0, 0), b, 42)
                for i in range(12): a = i * TAU / 12; box((.0030, .0007, .0005), V(cos(a) * 5.9, sin(a) * 5.9, 1.2), b, (0, 0, a), 0)
                for i in range(18): a = i * TAU / 18; tick((.0040, .0010, .0008), V(cos(a) * 16.1, sin(a) * 16.1, 5.5), b, (pi, -math.atan2(3.3, 5.1), a), 1)
                # 속 비치는 테. 이음선이 볼록하게 한 줄, 금형 자국 셋
                lathe(Q([(24.0, 12.1), (25.0, 12.15), (26.3, 12.7), (27.6, 14.0), (28.0, 15.42), (28.22, 15.56), (28.0, 15.7), (27.6, 17.1), (26.6, 17.9), (25.4, 18.0), (24.4, 17.4)])[::-1], (0, 0, 0), rm, 52)
                for i in range(3): a = i * TAU / 3 + .4; box((.0005, .0028, .0010), V(cos(a) * 28.05, sin(a) * 28.05, 14.3), rm, (0, 0, a), 0)
                # 몸통 바깥 턱이랑 끼운 뚜껑
                lathe(Q([(24.3, 17.3), (23.9, 17.5), (23.0, 17.5), (22.6, 17.2), (22.4, 16.3)])[::-1], (0, 0, 0), b, 42)
                lathe(Q([(22.3, 16.2), (22.0, 16.7), (21.5, 16.95), (20.6, 16.95), (20.2, 16.7), (19.8, 16.15), (0, 16.15)])[::-1], (0, 0, 0), cp, 42)
                for i in range(30): a = i * TAU / 30; tick((.0013, .0009, .0007), V(cos(a) * 21.05, sin(a) * 21.05, 17.2), p1, a)
                U = Matrix.Rotation(-pi / 2, 4, 'X') ; U = Matrix.Rotation(pi, 4, 'Z') @ U     # 앞(-y)을 +z로
                def em(polys, h, m, y=-16.1, bev=.2, off=(.22, -.16)): ext(polys, y, h, m, bev, M=U); ext([tr(p, *off) for p in polys], y, .12, m, 0, 1, M=U)
                def arc(R0, a0, l, w, m, h=.7):      # 돌아가는 꼬리. 앞이 굵고 뒤가 뾰족
                    N = 12; t = [i / N for i in range(N + 1)]; f = lambda t, q: (cos(a0 + l * t) * (R0 + q * w * (1 - t) ** .8), sin(a0 + l * t) * (R0 + q * w * (1 - t) ** .8)); em([[f(u, 1) for u in t[:-1]] + [f(1, 0)] + [f(u, -1) for u in t[:-1][::-1]]], h, m, bev=.14)
                if k == 0:      # 번개랑 작은 별. 한쪽으로 쏠리게
                    em([BOLT], 1.15, p1); ext([tr(BOLT, .35, .1, 0, .56)], -17.2, .45, p2, .12, M=U); em([star(3.6, 1.6, 12.8, -5.6, .3)], .9, p2); em([star(2.3, 1.0, 9.0, -12.2, .9)], .8, p2); em([star(2.0, .9, 14.6, 1.2, .1)], .8, p2)
                    arc(16.2, 2.1, 1.25, 1.0, p1); arc(13.0, 2.45, .85, .8, p2)
                else:           # 꼬리 셋 달린 별똥별. 가운데를 끼고 돎
                    c0 = (6.4, 6.4); em([star(10.0, 4.6, *c0, .95)], 1.2, p1, bev=.3); ext([star(5.9, 2.75, *c0, .95)], -17.25, .5, p2, .15, M=U)
                    arc(16.0, 1.75, 1.75, 1.5, p2); arc(11.4, 2.10, 2.0, 1.9, p1, .85); arc(6.6, 2.75, 1.9, 1.4, p2); em([star(2.4, 1.05, 14.0, -7.8, .3)], .7, p2); em([circ(1.0, 10.2, -13.0, 14)], .7, p1)
                # 뽑은 자국. 작은 동그라미
                lathe(Q([(1.15, 16.12), (1.15, 16.4), (.8, 16.45), (.75, 16.2), (0, 16.2)])[::-1], V(1.5 if k else 11.5, 15.6 if k else 11.5, 0), cp, 16)
            if s < 0: move(h.o, rot=(pi, 0, 0))
        # 감긴 줄. 가닥이 한 줄씩
        lathe(Q([(3.3, -1.05)] + [(5.2 + 1.9 * (1 - abs(j - 6) / 6) ** .6 + (.18 if j % 2 else -.14), -1.05 + j * 2.1 / 12) for j in range(13)] + [(3.3, 1.05)]), (0, 0, 0), st, 24)
    move(r.o, rot=(0, pi / 2, 0)); [soft(o, 38) for o in r.o]; part('yo%d' % k, r.o, (0, 0, 0), L)


def yarn(pts, r, m, turns, n=8):
    """두 가닥을 꼰 실. pts는 mm"""
    P = [Vector(p) for p in pts]; L = len(P); o = []
    for s in (0, pi):
        q = []
        for i, p in enumerate(P):
            t = (P[min(i + 1, L - 1)] - P[max(i - 1, 0)]).normalized(); u = t.cross(Vector((0, 1, 0))); u = (u if u.length > .2 else t.cross(Vector((1, 0, 0)))).normalized(); w = t.cross(u); a = s + i / (L - 1) * turns * TAU; q.append((p + (u * cos(a) + w * sin(a)) * r * .52) * M_)
        o.append(tube(q, r * .62 * M_, m, n))
    return o


def yoh(L):
    """손가락 고리. 매듭이 원점, 고리는 위(+z)로, 구멍이 앞뒤로 뚫림"""
    st = T('jhs', '#efe6d0', .88, .35); R_ = random.Random(4)
    with rec() as r:
        yarn([(sin(a) * 9.4 * (1 - .12 * cos(a / 2) ** 8), .35 * sin(a * 2), 10.0 - cos(a) * 9.6) for a in [.10 + (TAU - .2) * i / 76 for i in range(77)]], .62, st, 15, 5)
        # 매듭. 세 바퀴 감고 비스듬히 하나 건너감
        yarn([(cos(a) * 1.35, sin(a) * 1.25, -1.5 + 3.0 * a / (TAU * 3.2)) for a in [TAU * 3.2 * i / 48 for i in range(49)]], .58, st, 9, 5)
        yarn([(-1.7 + 3.4 * t, -1.55 - .5 * sin(t * pi), -1.3 + 2.6 * t) for t in [i / 14 for i in range(15)]], .55, st, 2.5, 5); ball((.0011, .0010, .0015), (0, 0, 0), st, sub=2)
        yarn([(.9 + 3.4 * t, .7 + .7 * t, -.6 - 3.8 * t - 1.2 * t * t) for t in [i / 17 for i in range(18)]], .52, st, 4, 5)      # 자르고 남은 꼬리
        for i in range(9): a = R_.uniform(0, TAU); q = V(4.2, 1.4, -5.5); tube([q, q + V(cos(a) * .7, sin(a) * .7, -1.0), q + V(cos(a) * R_.uniform(1, 1.7), sin(a) * 1.2, -R_.uniform(1.4, 2.6))], .00009, st, 3, cap=False)
        for i in range(9): a = R_.uniform(.4, TAU - .4); q = V(sin(a) * 9.4, 0, 10 - cos(a) * 9.6); d = V(R_.uniform(-1, 1), R_.uniform(-1, 1), R_.uniform(-1, 1)); tube([q, q + d * .8, q + d * 1.1 + V(.2, .2, -.2)], .00005, st, 3, cap=False)
    part('yoh', r.o, (0, 0, 0), L)


# ── 딱딱이 ──
def tkh(L):
    """손잡이. 손가락 넣는 고리에 줄 나오는 대롱 둘. 원점은 두 구멍 가운데 맨 아래"""
    m = T('jth', '#2f9e4c', .20, .35); m2 = T('jth2', '#f4c62a', .3, .3); dk = T('jdk', '#17120e', .8, 0); st = T('jhs', '#efe6d0', .88, .35)
    def out(i):      # 바깥 테두리. 위는 동그랗고 아래는 어깨가 진 네모
        o = [(cos(a) * (12.6 - i), 24.4 + sin(a) * (12.6 - i)) for a in [-.62 + (pi + 1.24) * j / 32 for j in range(33)]]
        return o + [(-7.6 + i, 14.2), (-7.0 + i, 12.4), (-7.0 + i, 5.0 + i), (-6.0 + i, 4.0 + i), (6.0 - i, 4.0 + i), (7.0 - i, 5.0 + i), (7.0 - i, 12.4), (7.6 - i, 14.2)]
    with rec() as r:
        ext([out(0), circ(8.7, 0, 24.4, 34)], 2.2, 4.4, m, .9, 2)
        ext([out(-.16), circ(8.54, 0, 24.4, 34)], .13, .26, m, 0, 1, solid=True)      # 금형 이음선
        for s in (1, -1):
            U = Matrix.Rotation(0 if s > 0 else pi, 4, 'Z')
            ext([[(cos(a) * q, 24.4 + sin(a) * q) for q, A in ((11.3, 1), (10.0, -1)) for a in [(-.55 + (pi + 1.1) * (j / 26)) for j in range(27)][::A]]], -2.1, .35, m, .1, M=U)
            ext([star(3.5, 1.55, 0, 9.0)], -2.1, .75, m2, .18, M=U); ext([star(3.5, 1.55, .2, 8.86)], -2.15, .12, m2, 0, 1, M=U); ext([circ(5.0, 0, 9.0, 30), circ(4.4, 0, 9.0, 30)], -2.1, .4, m, .1, M=U); [ext([[(e * 5.4, z), (e * 6.4, z), (e * 6.4, z + .7), (e * 5.4, z + .7)]], -2.1, .4, m, .1, M=U) for e in (-1, 1) for z in (6.6, 8.6, 10.6)]
        for s in (1, -1):      # 줄 나오는 대롱. 속이 뚫려 있음
            lathe(Q([(2.5, 5.0), (2.5, .5), (2.3, .1), (2.0, 0), (1.5, 0), (1.25, .25), (1.2, 3.2), (0, 3.2)])[::-1], V(s * 3.5, 0, 0), m, 16); lathe(Q([(2.72, 2.4), (2.86, 2.55), (2.86, 3.0), (2.72, 3.15), (2.4, 3.2)]), V(s * 3.5, 0, 0), m, 16); cyl(.00118, .0002, V(s * 3.5, 0, 2.9), dk, n=20, bev=0)
        cyl(.0009, .0008, V(0, 0, 37.2), m, n=14, bev=.0002); box((.0016, .0011, .0004), V(.1, 0, 37.65), m, (0, .15, .3), .0001)      # 떼어 낸 자국
        yarn([(-2.3 + 4.6 * t, 0, 3.6 + .5 * sin(t * pi)) for t in [i / 8 for i in range(9)]], .3, st, 2, 6)
    [soft(o, 38) for o in r.o]; part('tkh', r.o, (0, 0, 0), L)


def tkb(k, c, deep, lite, L):
    """공. 원점은 꼭지 끝, 공 가운데는 아래로 23mm"""
    g = Graph('jtb%d' % k); x, y, z = g.xyz(); x = x - L[0]; y = y - L[1]; z = z - L[2] + .023; v = g.vec(x, y, z)
    n1 = g.noise(62, 2, .45, v=g.warp(.030, 46, v=v)); n2 = g.noise(240, 3, v=v); col = g.mix(c, deep, g.step(n1, .46, .66) * .75); col = g.mix(col, lite, g.step(n1, .44, .30) * .55); col = g.mix(col, lite, g.step(z, -.004, -.017) * .40)
    d = g.cell(290, v=v); bub = g.step(d, .115, .085) - g.step(d, .07, .05) * .5; col = g.mix(col, lite, bub * .45)      # 속에 든 공기 방울
    hit = g.step(g.math('ABSOLUTE', x), .0150, .0166); sc = g.step(g.noise(1, 4, .7, v=g.sc((500, 900, 420), v=g.warp(.003, 500, v=v))), .50, .60) * hit      # 서로 부딪힌 자리
    fine = g.step(g.noise(1, 3, .6, v=g.sc((300, 300, 2400), v=g.warp(.006, 120, v=v))), .71, .75); col = g.mix(col, '#fff4ea', sc * .62 + fine * .20); col = g.mix(col, '#2c1a14', g.step(g.dirt(.004), .4, .95) * .4)
    m = g.done(col, .07 + sc * .5 + fine * .2 + n2 * .03, 0, 0 - sc * .5 - fine * .15, .00022, .0004); st = T('jhs', '#efe6d0', .88, .35)
    with rec() as r:
        lathe([(sin(a) * .017, -.023 - cos(a) * .017) for a in [i * pi / 22 for i in range(23)]], (0, 0, 0), m, 42)
        tube([V(0, cos(a) * 17.0, -23 + sin(a) * 17.0) for a in [i * TAU / 54 for i in range(55)]], .00022, m, 3, cap=False)      # 두 쪽 붙인 선. 부딪히는 데(x)를 비켜 감
        lathe(Q([(5.6, -7.2), (5.5, -6.5), (5.0, -6.0), (4.2, -5.7), (3.7, -5.5), (0, -5.4)]), (0, 0, 0), m, 24)
        for i in range(6): a = i * TAU / 6 + .5; box((.0014, .0010, .0008), V(cos(a) * 4.5, sin(a) * 4.5, -5.75), m, (0, .25, a), .0002, 1)
        # 꼭지. 납작한 귀에 줄 꿰는 구멍
        ext([[(cos(a) * 3.0, -3.0 + sin(a) * 3.0) for a in [-.35 + (pi + .7) * j / 22 for j in range(23)]] + [(-3.5, -5.6), (3.5, -5.6)], circ(1.15, 0, -2.6, 20)], 1.5, 3.0, m, .5, 2)
    [soft(o, 38) for o in r.o]; part('tkb%d' % k, r.o, (0, 0, 0), L)


# ── 물 고리 넣기 ── 자리는 다 mm. 창 가운데 앞면이 원점. 물 있는 방은 x -30~30, z -35~35, y 1~17
WW, WH, WR, YB = 60, 70, 7, 17
PEG = ((-19, 10.0, -21, 0), (0, 10.0, -7, 15), (19, 10.0, -14, 8))      # x, y, 받침 윗면 z, 막대 끝 z


def sea():
    """방 속. 뒷벽 그림은 위로 갈수록 밝음"""
    g = Graph('jgs'); x, y, z = g.xyz(); w = g.math('SINE', x * 330 + g.math('SINE', z * 210) * 1.6)
    col = g.mix('#0c62b4', '#49c4ea', g.step(z, -.030, .036)); col = g.mix(col, '#0a4c98', g.step(z + w * .0016 + g.noise(40, 3) * .012, -.010, -.0125) * .45); col = g.mix(col, '#2f98d4', g.step(z + w * .0021, .0085, .0060) * g.step(z + w * .0021, -.004, .0060) * .35)
    ray = g.step(g.noise(1, 2, .5, v=g.sc((170, 1, 9), v=g.vec(x + z * .35, y * 0, z))), .55, .72) * g.step(z, -.012, .034); col = g.mix(col, '#c9f2fb', ray * .42); col = g.mix(col, '#083a78', g.step(g.dirt(.003), .4, .95) * .35)
    return g.done(col, .30 + g.noise(200, 3) * .1, 0, g.noise(120, 3) * .1, .0002, .0003)


def fish(x, z, k, a, body, st, fin, L=8.5, y=16.9, n=2):
    """볼록한 물고기. 머리가 오른쪽(+x). a는 기울기, k<0이면 왼쪽을 봄"""
    H = lambda t: L * .34 * max(0, sin(pi * min(1, max(0, t)) ** .80)) ** .72 + .28 * (1 - t) * (t > .001)      # t 0 꼬리 1 머리
    def P(px, py, pz): q = tr([(px * (-1 if k < 0 else 1), pz)], x, z, a, abs(k))[0]; return V(q[0], y - py * abs(k), q[1])
    f = lambda px: (px / L + .5)
    def dome(x0, x1, m, up, nu, nv=10):
        fn = lambda u, v: (lambda px, w: P(px, (1.7 + up) * math.sqrt(max(0, 1 - w * w)) * (H(f(px)) / (L * .34)) ** .5, w * H(f(px))))(x0 + (x1 - x0) * u, (v - .5) * 2 * (1 if up == 0 else .99))
        o = sheet(fn, nu, nv, m)
        if k < 0: o.data.flip_normals()
    def flat(p, h, m): ext([tr([(q[0] * (-1 if k < 0 else 1), q[1]) for q in p], x, z, a, abs(k))], y + .1, h, m, .15)
    flat([(-L * .44, .3), (-L * .60, 1.6), (-L * .80, 2.7), (-L * .74, .9), (-L * .72, 0), (-L * .74, -1.0), (-L * .78, -2.5), (-L * .58, -1.5), (-L * .44, -.3)], .9, fin); flat([(L * .20, L * .28), (0, L * .47), (-L * .26, L * .44), (-L * .22, L * .22)], .8, fin); flat([(.4, -L * .26), (-L * .10, -L * .45), (-L * .24, -L * .38), (-L * .16, -L * .22)], .8, fin)
    dome(-L / 2, L / 2, body, 0, 14, 8)
    for i in range(n): c = L * (.17 - i * .30); dome(c - L * .055, c + L * .055, st, .10, 2, 8)
    ex, ez = L * .30, L * .07; ball((.00085 * abs(k), .0005, .00085 * abs(k)), P(ex, 1.35, ez), T('jw', '#fbfaf4', .2, .1), sub=2 if abs(k) > .8 else 1); ball((.00048 * abs(k), .0004, .00048 * abs(k)), P(ex + .15, 1.80, ez), T('jbk', '#15151a', .15, 0), sub=1)
    flat([(L * .02, -.4), (-L * .16, .2), (-L * .18, -1.3), (-.2, -1.2)], 2.5, fin)


def coral(x, z, a, l, w, m, R_, d=0, y=16.6):
    """가지 산호. 뒷벽에 납작하게 붙음"""
    b = a + R_.uniform(-.18, .18); p = [(x, z)]; [p.append((p[-1][0] + cos(a + (b - a) * i / 3) * l / 4, p[-1][1] + sin(a + (b - a) * i / 3) * l / 4)) for i in range(4)]
    yy = y - d * .22; tube([V(q[0], yy, q[1]) for q in p], lambda t: w * (1 - .28 * t) * M_, m, 6); e = p[-1]; ball((w * .76 * M_,) * 3, V(e[0], yy, e[1]), m, sub=1)
    if d < 3 and w > .55:
        for s in ((-1, 1) if d < 2 or R_.random() < .6 else (R_.choice((-1, 1)),)): coral(e[0], e[1], b + s * R_.uniform(.35, .68), l * R_.uniform(.66, .86), w * .78, m, R_, d + 1, y)
        q = p[2]; s = R_.choice((-1, 1)); d < 2 and tube([V(q[0], yy, q[1]), V(q[0] + cos(b + s * 1.1) * l * .32, yy - .3, q[1] + sin(b + s * 1.1) * l * .32)], lambda t: w * (.62 - .2 * t) * M_, m, 5)


def kelp(x, z, h, m, ph, w=1.5, y=16.7):
    n = 18
    def f(u, v):
        t = v; c = x + sin(t * 7 + ph) * 1.7 * (.3 + t) ; W = w * (1 - t ** 3 * .92) * (1 + .22 * abs(sin(t * 19 + ph))); s = (u - .5) * 2; return V(c + s * W, y - .55 * (1 - abs(s) ** 1.6) - (.35 if abs(s) < .2 else 0) - .15 * sin(t * 13), z + h * t)
    sheet(f, 4, n, m)


def mgo(L):
    ye = T('jgy', '#f7c21a', .20, .40); bl = T('jgb', '#1f6fc4', .24, .40); rd = T('jgr', '#e2342c', .18, .35); wt_ = T('jw', '#fbfaf4', .2, .1); dk = T('jdk', '#17120e', .8, 0); wl = T('jgw', '#7ec4e4', .22, .15); sc = shiny('jgsc', '#b9bcbe', .26)
    cz, W, H, TP = -12, 78, 118, .02
    with rec() as r:
        o = lambda i, y: rr(W - 2 * i, H - 2 * i, 13 - i * .8, y, cz, TP)
        # 앞쪽 반. 옆 허리가 층이 짐
        loft([o(1.2, 10.9), o(.45, 10.75), o(.15, 10.4), o(.10, 8.6), o(.45, 8.3), o(.45, 7.6), o(.05, 7.3), o(0, 6.6), o(0, 3.2), o(.5, 1.0), o(1.5, -.4), o(2.9, -1.25), o(3.9, -1.5), rr(66, 76, 10, -1.5)], ye)
        # 뒤쪽 반. 사이에 이음선 홈
        loft([o(1.2, 10.9), o(.35, 11.15), o(0, 11.5), o(0, 19.2), o(.7, 21.4), o(2.2, 22.9), o(3.9, 23.5), o(5.2, 23.6), o(6.0, 23.6), o(6.5, 23.35), o(6.7, 22.9), o(7.2, 22.7)][::-1], bl, cap0=True)
        # 창 테. 바깥 턱, 안으로 비스듬히
        loft([rr(67.2, 77.2, 10.6, -1.45), rr(66.9, 76.9, 10.5, -2.1), rr(66.3, 76.3, 10.2, -2.55), rr(65.5, 75.5, 9.8, -2.7), rr(64.2, 74.2, 9.2, -2.7), rr(63.6, 73.6, 8.9, -2.5), rr(62.4, 72.4, 8.2, -1.7), rr(61.8, 71.8, 7.9, -1.6), rr(59.4, 69.4, 6.7, -.2), rr(59.2, 69.2, 6.6, .9), rr(WW, WH, WR, 1.0)], rd)
        loft([rr(WW, WH, WR, 1.0), rr(WW, WH, WR, 6), rr(WW, WH, WR, 11.5), rr(WW, WH, WR, YB)], wl); loft([rr(WW, WH, WR, YB), rr(WW - 1, WH - 1, WR - .5, YB)], sea(), cap1=True)
        was = set(bpy.data.objects)
        # ── 바닷속 돋을새김 ──
        sand = T('jgsa', '#f0d68c', .6, .25); rk = T('jgrk', '#7a5a9c', .45, .4); c1 = T('jgc1', '#f0502e', .3, .2); c2 = T('jgc2', '#ff8ab4', .3, .2); g1 = T('jgg1', '#1fa04a', .3, .2); g2 = T('jgg2', '#8fd23a', .3, .2); org = T('jgo', '#ff8a1c', .25, .15); yl = T('jgye', '#ffe04a', .25, .15); vi = T('jgv', '#3a3cb0', .25, .15); R_ = random.Random(11)
        p = [(-29.6, -34.8)] + [(-29.6 + 59.2 * i / 40, -28.5 + 1.9 * sin(i * .33 + .5) + .8 * sin(i * .9)) for i in range(41)] + [(29.6, -34.8)]; ext([p], YB + .1, 1.6, sand, .6, 3)
        p = [(-29.6, -34.8)] + [(-29.6 + 59.2 * i / 40, -31.4 + 1.2 * sin(i * .41 + 2.4)) for i in range(41)] + [(29.6, -34.8)]; ext([p], YB, 2.6, sand, .7, 3)
        for i in range(12): ball((R_.uniform(.25, .5) * M_,) * 3, V(R_.uniform(-27, 27), YB - 1.5, R_.uniform(-31, -29)), (sand, wt_, rk)[i % 3], sub=1)
        def rock(x, z, sx, sz): ball((sx * M_, .0021, sz * M_), V(x, YB, z), rk, sub=2, f=lambda c: c * (1 + .30 * mnoise.noise(c * 420 + Vector((x, 0, z)))))
        rock(-25.5, -28, 5.5, 5.5); rock(25, -27.5, 6, 6.5); rock(20, -30, 4, 3); rock(6.5, -30, 5, 3.2)
        coral(24.6, -23, 1.62, 8.4, 1.30, c1, R_); coral(-25, -24, 1.45, 5.2, 1.05, c2, R_); coral(6, -28.5, 1.7, 4.2, .85, c2, R_)
        for x, h, m, ph in ((-10.8, 27, g1, 0), (-7.6, 19, g2, 1.3), (-13.8, 15, g2, 2.4), (11.6, 22, g1, 2.0), (14.4, 13, g2, .4), (-28.2, 40, g1, 3.1)): kelp(x, -30, h, m, ph)
        for i in range(5): lathe(Q([(1.0, 0), (1.25, 2.2 + i % 2), (1.7, 3.4 + i % 2), (1.5, 3.7 + i % 2), (0, 2.6 + i % 2)]), V(-20.6 + i * 1.9 - 3, YB - .7, -29.6 + (i % 3) * .5), org, 9, rot=(0, (i - 2) * .20, 0))      # 대롱 산호
        paint([star(2.7, 1.25, 1.2, -31.0, 1.35)], YB - 2.4, .8, c1, (.12, -.1), .3)      # 불가사리
        fish(-16, 22.5, 1.18, .10, c1, yl, yl); fish(16.5, 25, -.92, -.08, yl, vi, vi, 8.5); fish(-20.5, 8.5, .60, .2, g2, wt_, org); fish(-13.4, 11.2, .60, .12, g2, wt_, org); fish(20, 14.5, -.62, .1, c2, wt_, c2, n=1)
        for x, z, q in ((-3.2, 27.5, 1.5), (-5.2, 30.6, .9), (-1.6, 31.2, .7), (4.6, 20.4, 1.2), (6.4, 23.0, .8), (9.0, 6.0, .8), (-25.2, 16.6, 1.0), (26.2, 5.4, 1.1), (25, 8.2, .7)): lathe(Q([(q, 0), (q * .95, .45), (q * .68, .45), (q * .6, 0)]), V(x, YB + .05, z), wt_, 11, rot=(pi / 2, 0, 0)); ball((q * .2 * M_, .0003, q * .2 * M_), V(x - q * .2, YB - .2, z + q * .2), wt_, sub=1) if q > .75 else None
        for q in list(bpy.data.objects)[:]:      # 벽 속에 묻혀 안 보이는 면 뗌
            if q in was or q.type != 'MESH': continue
            bm = bmesh.new(); bm.from_mesh(q.data); bmesh.ops.delete(bm, geom=[f for f in bm.faces if min(v.co.y for v in f.verts) > (YB + .04) * M_ or max(v.co.z for v in f.verts) < -.0350], context='FACES'); bm.to_mesh(q.data); bm.free()
        # ── 막대 셋 ── 뒷벽에서 나온 받침 위에 곧게
        for i, (x, y, z0, z1) in enumerate(PEG):
            m = (rd, wt_, org)[i]; bs = (org, c2, yl)[i]
            lathe(Q([(0, z0 - 1.7), (4.6, z0 - 1.5), (5.4, z0 - 1.2), (5.65, z0 - .7), (5.5, z0 - .2), (5.0, z0), (4.6, z0 - .02), (4.4, z0 - .3), (2.3, z0 - .3), (2.1, z0 + .1), (1.6, z0 + .6), (1.3, z0 + 1.4), (1.1, z1 - 1.8), (1.35, z1 - 1.35), (1.42, z1 - .85), (1.2, z1 - .35), (.7, z1 - .06), (0, z1)]), V(x, y, 0), m, 20)
            for a in range(10): a = a * TAU / 10; tick((.0018, .0005, .0004), V(x + cos(a) * 3.4, y + sin(a) * 3.4, z0 - .15), m, a)
            box((.0062, (YB - y - 2) * M_, .0014), V(x, (YB + y + 2) / 2, z0 - .95), m, bev=.0003, seg=1)
            for s in (-2.1, 2.1): ext([[(y + 1.5, z0 - 1.4), (YB + .1, z0 - 1.4), (YB + .1, z0 - 7.6), (YB - 1.0, z0 - 7.2), (y + 3.4, z0 - 2.6)]], .5, 1.0, m, .15, M=Matrix.Translation((x + s, 0, 0)) @ Matrix.Rotation(pi / 2, 4, 'Z'), solid=True)      # 밑에 댄 세모 살 둘
        # 물 나오는 데. 바닥 오른쪽. 살창
        cyl(.0052, .0010, V(20, 8.6, -34.7), wt_, n=24, bev=.0003); [box((.0076 - abs(j) * .0016, .0008, .0002), V(20, 8.6 + j * 1.6, -34.18), dk, bev=0) for j in (-2, -1, 0, 1, 2)]
        # ── 앞판 아래 ── 글씨랑 물결, 단추 테
        ext(None, -1.4, 1.1, rd, .16, 1, '퐁퐁고리', 10.4, 2, Matrix.Translation((-13.2, 0, -49.5)) @ Matrix.Rotation(-.05, 4, 'Y'), .32); ext(None, -1.4,   .55, wt_, 0, 1, '퐁퐁고리', 10.4, 2, Matrix.Translation((-12.75, 0, -49.95)) @ Matrix.Rotation(-.05, 4, 'Y'), .32)
        for j, (z, m, a, b) in enumerate(((-57.6, bl, -33, 9), (-60.4, wt_, -31, 6), (-63.2, bl, -28, 3))): N = 34; f = lambda i: (a + (b - a) * i / N, z + .75 * sin(i / N * (b - a) * .62 + j)); w = lambda i: .62 * min(1, i / 4, (N - i) / 4) + .05; paint([[(f(i)[0], f(i)[1] + w(i)) for i in range(N + 1)] + [(f(i)[0], f(i)[1] - w(i)) for i in range(N, -1, -1)]], -1.4, .7, m, (.15, -.1), .12)
        lathe(Q([(8.75, -.6), (8.75, 1.7), (9.0, 2.05), (9.5, 2.2), (10.3, 2.2), (10.9, 1.9), (11.3, 1.2), (11.5, .4), (11.9, 0)])[::-1], V(22, -1.45, -54), bl, 48, rot=(pi / 2, 0, 0)); cyl(.0088, .0002, V(22, -1.52, -54), dk, (pi / 2, 0, 0), n=48, bev=0)
        for i in range(24): a = i * TAU / 24; box((.0008, .0005, .0004), V(22 + cos(a) * 9.9, -3.7, -54 + sin(a) * 9.9), bl, (0, -a, 0), 0)
        # ── 위 ── 물 마개랑 끈 거는 귀
        lathe(Q([(5.2, 45.4), (5.2, 47.4), (4.9, 47.8), (4.2, 47.9), (4.0, 47.7)]), V(18, 11, 0), ye, 24); lathe(Q([(4.1, 47.2), (4.1, 48.7), (3.7, 49.3), (2.9, 49.5), (2.6, 49.3), (0, 49.3)]), V(18, 11, 0), wt_, 24); box((.0100, .0034, .0011), V(22.6, 11, 49.1), wt_, (0, .10, 0), .0004, 3); [box((.0005, .0030, .0004), V(25.0 + j * .9, 11, 49.55 - j * .09), wt_, (0, .10, 0), .0001) for j in range(3)]
        lug = lambda R0: [(cos(a) * R0, 50.6 + sin(a) * R0) for a in [-.2 + (pi + .4) * j / 26 for j in range(27)]] + [(-R0 - 1.6, 47.6), (-R0 - 2.8, 46.2), (R0 + 2.8, 46.2), (R0 + 1.6, 47.6)]
        ext([tr(lug(5.0), -20), circ(2.7, -20, 50.6, 26)], 13.6, 5.2, bl, .8, 2); ext([tr(lug(5.15), -20), circ(2.55, -20, 50.6, 26)], 11.1, .24, bl, .04, 1)
        # 옆 손잡이 골
        for s in (-1, 1):
            for j in range(7): z = -18 - j * 4.2; box((.0016, .0078, .0017), V(s * (39 * (1 - TP * ((z - cz) / H + .5)) + .05), 15.2, z), bl, bev=.0005, seg=1)
        # ── 뒤 ── 나사 넷, 가로 골, 금형 번호
        for x in (-25.5, 25.5):
            for z in (33, -56):
                with rec() as q:
                    lathe(Q([(4.6, -.2), (4.4, .5), (4.0, .8), (3.3, .8), (3.05, .6), (3.0, -.3)])[::-1], (0, 0, 0), bl, 16); lathe(Q([(3.0, -.3), (2.55, -.3), (2.5, .1), (1.8, .47), (0, .58)])[::-1], (0, 0, 0), sc, 12); [box((.0026, .0005, .0003), V(0, 0, .50), dk, (0, 0, a + x * .07 + z * .1), 0) for a in (0, pi / 2)]
                [e.data.flip_normals() for e in q.o if e.data.materials[0] == sc and sum(f.normal.z for f in e.data.polygons) < 0]; move(q.o, V(x, 22.7, z), (-pi / 2, 0, 0))
        for j in range(9): box((.040 if 0 < j < 8 else .034, .0010, .0014), V(0, 22.8, 6 - j * 4.4), bl, bev=.0004, seg=1)
        BK = Matrix.Rotation(pi, 4, 'Z'); ext([circ(5.2, 0, -46, 28), circ(4.6, 0, -46, 28)], -22.65, .5, bl, 0, M=BK); ext(None, -22.65, .5, bl, .1, 1, '3', 6.5, 2, BK @ Matrix.Translation((0, 0, -46))); ext(None, -22.65, .45, bl, 0, 1, '물 마개', 4.4, 1, BK @ Matrix.Translation((-11.5, 0, 31)), .06); ext([[(-13.7, 35.0), (-9.3, 35.0), (-11.5, 38.2)]], -22.65, .5, bl, .1, M=BK)
        [lathe(Q([(1.6, 0), (1.6, .2), (1.35, .22), (1.3, 0), (0, 0)])[::-1], V(x, 22.72, z), bl, 20, rot=(-pi / 2, 0, 0)) for x, z in ((-14, -47), (14, -47))]
    [soft(q, 40) for q in r.o]; part('mgo', r.o, (0, 0, 0), L)


def mgb(L):
    """누르는 단추. 뒤 가운데가 원점, 앞으로 6.6mm 볼록"""
    m = T('jbt', '#f0421e', .16, .3); w = T('jw', '#fbfaf4', .2, .1)
    with rec() as r:
        lathe(Q([(0, 0), (7.6, 0), (8.1, .15), (8.35, .5), (8.35, 3.6), (8.2, 4.1), (7.8, 4.7), (7.1, 5.15), (6.5, 5.3), (6.25, 5.2), (6.1, 5.0), (5.85, 5.0), (5.6, 5.25), (4.6, 5.75), (3.0, 6.2), (1.5, 6.45), (0, 6.5)]), (0, 0, 0), m, 36, rot=(pi / 2, 0, 0))
        for i in range(28): a = i * TAU / 28; box((.0007, .0010, .0005), V(cos(a) * 7.45, -4.95, sin(a) * 7.45), m, (0, -a, 0), 0)
        drop = [(0, 3.5)] + [(2.0 * cos(a), -.9 + 2.0 * sin(a)) for a in [.55 - i * (pi + 1.1) / 22 for i in range(23)]]
        ext([drop], -5.5, 1.25, w, .25, 2)
        cyl(.0008, .0006, V(0, -2.4, -8.35), m, n=12, bev=.0001)
    [soft(q, 38) for q in r.o]; part('mgb', r.o, (0, 0, 0), L)


def mgr(L):
    """고리 하나. 눕혀 놓은 것(구멍이 위아래). 하얗게 구워서 유니티에서 색을 곱함"""
    g = Graph('jrg'); sw = g.step(g.noise(1, 3, .6, v=g.sc((900, 900, 2600), v=g.warp(.003, 300))), .70, .75); m = g.done(g.mix('#f4f4f2', '#ffffff', sw), .20 + sw * .2, 0, 0 - sw * .1, .0001, .0002)
    pr = [(5.5 + 1.0 * cos(a), 1.0 * sin(a)) for a in [i * TAU / 8 for i in range(9)]]
    with rec() as r: lathe(Q(pr), (0, 0, 0), m, 32); box((.0004, .0011, .0008), V(6.45, 0, 0), m, bev=.00015, seg=1)
    part('mgr', r.o, (0, 0, 0), L)


def mgw(L):
    """앞 창. 한 겹. 가운데가 1.4mm 볼록"""
    g = Graph('jwn'); sw = g.step(g.noise(1, 3, .6, v=g.sc((160, 1, 900), v=g.warp(.006, 90))), .71, .75); m = g.done(g.mix('#dff2f8', '#ffffff', sw * .8), .05 + sw * .3, 0, 0 - sw * .1, .0001, 0)
    with rec() as r:
        K = [1, .93, .80, .62, .40, .18]; o = loft([rr(59.8 * k, 69.8 * k, 6.9 * k, .3 - 1.4 * (1 - k ** 2.4)) for k in K], m, cap1=True)
        if sum(p.normal.y for p in o.data.polygons) > 0: o.data.flip_normals()
    part('mgw', r.o, (0, 0, 0), L)


LIFT = dict(mgo=(0, 0, 0), yo0=(.13, 0, .02), yo1=(-.13, 0, .02), yoh=(.10, 0, .09), tkh=(-.09, 0, .09), tkb0=(.10, 0, -.05), tkb1=(-.10, 0, -.05), mgb=(.0, 0, .10), mgr=(.03, 0, .10), mgw=(0, 0, -.16))


def jna():
    L = LIFT; yoyo(0, '#0c3fc0', '#3db4f2', '#0b4cc0', '#0a2f9c', '#ffd21e', '#ff5a1e', L['yo0']); yoyo(1, '#c80f1c', '#ff5c50', '#b80e1a', '#a80a18', '#ffd21e', '#f6f4ee', L['yo1'])
    yoh(L['yoh']); tkh(L['tkh']); tkb(0, '#dc1420', '#8e0410', '#ff7a62', L['tkb0']); tkb(1, '#ffc40a', '#e88a00', '#fff08a', L['tkb1']); mgo(L['mgo']); mgb(L['mgb']); mgr(L['mgr']); mgw(L['mgw'])


def look(obs, path):
    """미리 보기 여러 장. 조각을 제자리에 놓고 찍음"""
    of = {n: [q for q in obs if q.vertex_groups.get('part_' + n)] for n in PARTS}
    def at(n, p, rot=(0, 0, 0)):      # 원점을 p에
        for q in of[n]: E = Euler(rot).to_matrix().to_4x4(); q.matrix_world = Matrix.Translation(Vector(p) * M_) @ E @ Matrix.Translation(-PARTS[n][1])
    def hide(*show):
        for n in of:
            for q in of[n]: q.hide_render = n not in show
    d = path[:-4]; w = wood('gw'); fl = obj('g', [(-3, -3, 0), (3, -3, 0), (3, 3, 0), (-3, 3, 0)], [(0, 1, 2, 3)], w); only = os.environ.get('ONLY', '')
    def shot(k, cam, lk, fov, res=(1300, 900), fz=-.2):
        if only and k not in only.split(','): return
        fl.location = (0, 0, fz); preview('%s_%s.png' % (d, k), tuple(Vector(cam) * M_), tuple(Vector(lk) * M_), fov, res, 48, power=2.6)
    hide('yo0', 'yo1', 'yoh'); at('yo0', (-34, 0, 28), (0, 0, .75)); at('yo1', (34, 0, 28), (0, 0, -1.0)); at('yoh', (0, -30, 6)); shot('yo', (0, -190, 85), (0, 0, 24), 42, fz=-.0002)
    at('yo0', (-31, 0, 18), (0, -pi / 2, 0)); at('yo1', (31, 0, 18), (0, -pi / 2, 0)); shot('yotop', (0, -60, 175), (0, 0, 14), 40, fz=-.0002)
    hide('tkh', 'tkb0', 'tkb1'); at('tkh', (0, 0, 0)); at('tkb0', (-24, 0, 14), (0, .0, 0)); at('tkb1', (24, 0, 14), (0, 0, .4)); shot('tk', (15, -140, 30), (0, 0, 7), 44)
    hide('yoh', 'mgr', 'mgb'); at('yoh', (-22, 0, 0)); at('mgr', (0, 0, 4), (.7, 0, .3)); at('mgb', (22, 0, 5), (0, 0, .5)); shot('small', (0, -125, 45), (0, 0, 5), 30)
    hide('mgo', 'mgb'); at('mgb', (22, -1.5, -54)); shot('mg', (-30, -230, 20), (0, 0, -11), 40, (1000, 1200)); shot('mgin', (14, -150, 16), (0, 10, 0), 32, (1100, 1100)); shot('mglow', (-20, -140, -40), (0, 0, -48), 34, (1300, 800)); shot('mgback', (60, 210, 30), (0, 10, -11), 42, (1000, 1200)); shot('mgtop', (60, -110, 115), (0, 8, 38), 36)
    hide('mgo', 'mgb', 'mgr'); at('mgr', (PEG[1][0], PEG[1][1] - .8, PEG[1][2] + 1.2)); shot('mgring', (-70, -130, 50), (0, 8, -6), 24, (1000, 1000))
    hide('mgo', 'mgb', 'mgw', 'mgr'); at('mgw', (0, 0, 0)); g = Graph('gls'); b = g.n('BsdfPrincipled'); b.inputs['Alpha'].default_value = .10; b.inputs['Roughness'].default_value = .03; o = g.n('OutputMaterial'); g.t.links.new(b.outputs[0], o.inputs[0])
    for q in of['mgw']: q.data.materials.clear(); q.data.materials.append(g.m)
    shot('mgall', (70, -200, 50), (0, 0, -11), 40, (1000, 1200))


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    for n in PARTS:
        q = [o for o in obs if o.vertex_groups.get('part_' + n)]; c = [v.co - PARTS[n][1] for o in q for v in o.data.vertices]; print('[jna]', n, 'tris', sum(len(p.vertices) - 2 for o in q for p in o.data.polygons), 'min', [round(min(v[i] for v in c) * 1000, 1) for i in range(3)], 'max', [round(max(v[i] for v in c) * 1000, 1) for i in range(3)])
        t = {}
        for o in q: k = (o.name.split('.')[0], o.data.materials[0].name); t[k] = t.get(k, 0) + sum(len(p.vertices) - 2 for p in o.data.polygons)
        if os.environ.get('CNT'): print('[cnt]', sorted(((v, *k) for k, v in t.items()), reverse=True)[:14])
    if prev: look(obs, A[-1])
    else: o = join(what, obs); soft(o, 42); bake(o, what, 2048, 14, floor=False); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
