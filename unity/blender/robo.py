# 뽑기 2등 변신 로봇 「번개대장」(rbx). 파란 차 20.6센티 <-> 로봇 28센티
# 숫자는 다 센티, 차로 있을 때 자리(X 오른쪽, Y 위, Z 앞, 땅이 Y 0). 조각마다 원점은 도는 축. 이어 붙이고 움직이는 것은 Scripts/Matdae/RoboMo.cs랑 아래 node()가 같아야 함
# 상자 치수는 안 겹치게 미리 재 둔 것이라 조각이 제 상자 밖으로 나가면 안 됨(로봇 앞쪽, 그러니까 차 밑으로는 .35까지 나와도 됨)
# 미리 보기: PV=폴더 ./run.sh robo.py rbx   뽑기: ./run.sh robo.py rbx   스티커는 labels30.py(img/robo.png)
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from jna import *
PARTS.clear()


def gl(name, c, pic=False, rough=.13):
    """반질반질한 새 플라스틱. 손 탄 실금이랑 구석 때는 조금만"""
    g = Graph(name); mid = g.noise(60, 3); sw = g.noise(1, 3, .6, v=g.sc((130, 900, 500), v=g.warp(.008, 80))); col = g.mix(c, c, 0); r = rough
    if pic: p, a = g.image('robo.png', g.uv('lab')); col = g.mix(c, p, a); r = g.math('ADD', rough, a * .12)
    scr = g.step(sw, .73, .77); col = g.mix(col, '#ffffff', scr * .10); col = g.mix(col, '#10131c', g.step(g.dirt(.006), .35, .95) * .42); col = g.mix(col, '#ffffff', g.edge(.0005, 300, .52, .76) * .20)
    return g.done(col, r + mid * .04 + scr * .10, 0, mid * .02, .0002, .0006)


C_ = dict(bl='#1338b4', wh='#eceee9', gy='#5c626c', dk='#16171c', rd='#d01820', yl='#ffc412', wn='#0c1524', hl='#fff3c4', tl='#c40c14', ey='#2cf08a', or_='#ff8a10')
def M(n):
    k = 'rb_' + n; m = bpy.data.materials.get(k)
    if m: return m
    if n == 'ch': return shiny(k, '#dfe2e6', .09)
    if n == 'sv': return shiny(k, '#a9aeb6', .26)
    if n == 'bp': return gl(k, C_['bl'], True)      # 스티커 붙는 파랑
    if n == 'wp': return gl(k, C_['wh'], True, .2)
    if n in ('wn', 'hl', 'tl', 'ey'): return gl(k, C_[n], False, .05)
    if n == 'ru': return T(k, '#1a191b', .78, .5)
    if n == 'dk': return T(k, C_['dk'], .40, .3)
    if n == 'gy': return T(k, C_['gy'], .34, .3)
    return gl(k, C_['or_' if n == 'or' else n])


def P(X, Y, Z): return Vector((-X, -Z, Y)) * .01
def fix(o):
    bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free(); return o
def B(x0, x1, y0, y1, z0, z1, m, bev=.05, seg=2, rot=(0, 0, 0)): return box((abs(x1 - x0) * .01, abs(z1 - z0) * .01, abs(y1 - y0) * .01), P((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), M(m), rot, bev=bev * .01, seg=seg)
def Lf(loops, m, c0=True, c1=True): return fix(loft([[P(*p) for p in l] for l in loops], M(m), c0, c1))
def Cy(r, h, c, m, ax='x', n=20, bev=.03, r2=None): return cyl(r * .01, h * .01, P(*c), M(m), {'x': (0, pi / 2, 0), 'y': (0, 0, 0), 'z': (pi / 2, 0, 0)}[ax], n=n, bev=bev * .01, r2=None if r2 is None else r2 * .01)
def Tb(pts, r, m, n=8, sm=0): return tube([P(*p) for p in pts], r * .01, M(m), n, sm)
def Ex(poly, a, t, m, ax='z', bev=.03):
    """납작한 모양을 두께 t만큼. ax가 두께 쪽. poly는 나머지 두 축(x는 (Y,Z), y는 (X,Z), z는 (X,Y))"""
    q = {'x': lambda u, v, w: P(w, u, v), 'y': lambda u, v, w: P(u, w, v), 'z': lambda u, v, w: P(u, v, w)}[ax]; n = len(poly); o = fix(obj('ex', [q(u, v, a) for u, v in poly] + [q(u, v, a + t) for u, v in poly], [tuple(range(n))[::-1], tuple(range(n, 2 * n))] + [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)], M(m)))
    if bev: bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.bevel(bm, geom=[e for e in bm.edges if e.calc_face_angle(0) > .5], offset=bev * .01, segments=1, profile=.5, affect='EDGES'); bm.to_mesh(o.data); bm.free()
    return o
def screw(X, Y, Z, ax='y', s=-1, r=.17):      # 뒤쪽 나사. 움푹한 구멍 속에
    d = {'x': (s, 0, 0), 'y': (0, s, 0), 'z': (0, 0, s)}[ax]; Cy(r, .06, (X, Y, Z), 'dk', ax, 14, .01); Cy(r * .68, .05, tuple(a + b * .025 for a, b in zip((X, Y, Z), d)), 'sv', ax, 12, .01)
def pin(X, Y, Z, ax='x', r=.22, h=.08): Cy(r, h, (X, Y, Z), 'sv', ax, 18, .02); Cy(r * .5, h * 1.3, (X, Y, Z), 'dk', ax, 6, .01)
def mir(objs):
    """왼쪽 것. 거울에 비춤"""
    o2 = []
    for o in objs:
        q = o.copy(); q.data = o.data.copy(); bpy.context.collection.objects.link(q); q.data.transform(Matrix.Diagonal((-1, 1, 1, 1))); q.data.flip_normals(); o2.append(q)
    return o2
def lab(objs, f):
    """스티커 자리. f(법선, 자리 센티) -> 그림 칸 (x, y)나 None"""
    for o in objs:
        if not any(m and m.name in ('rb_bp', 'rb_wp') for m in o.data.materials): continue
        l = o.data.uv_layers.get('lab') or o.data.uv_layers.new(name='lab')
        for p in o.data.polygons:
            n = (-p.normal.x, p.normal.z, -p.normal.y); c = p.center * 100; c = (-c.x, c.z, -c.y)
            for li in p.loop_indices:
                v = o.data.vertices[o.data.loops[li].vertex_index].co * 100; uv = f(n, (-v.x, v.z, -v.y), c) or (1000, 620); l.data[li].uv = (min(1023, max(1, uv[0])) / 1024, 1 - min(1023, max(1, uv[1])) / 1024)
def SideUv(n, v, c):      # 옆구리 띠
    if n[0] < -.6: return (min(989, (10.2 - v[2]) * 48), (4.1 - v[1]) * 48)
    if n[0] > .6: return (990 - min(989, (10.2 - v[2]) * 48), 152 + (4.1 - v[1]) * 48)


# ── 옆구리 껍데기 ── 앞 펜더, 문, 뒤 펜더가 한 줄로 이어져 보이게 같은 모양으로 깎음
def Sec(xi, z, top=4.1, xo=5.2, yb=1.0, k=1.0):
    """X 안쪽 xi에서 바깥 xo까지. 밑은 살짝 오므라들고 허리에 줄 하나"""
    w = xo - 5.2; q = [(xi, yb), (4.86, yb), (5.06, yb + .16), (5.13, yb + .42), (5.17, 1.95), (5.19, 2.55), (5.20, 2.92), (5.16, 3.00), (5.08, 3.06), (5.03, 3.40), (4.92, 3.72), (4.74, 3.93), (4.48, 4.05), (4.15, 4.10), (xi, 4.10)]
    return [(max(xi + .02, a + w * k) if a > xi else a, b if b <= 3.0 else 3.0 + (b - 3.0) * (top - 3.0) / 1.1, z) for a, b in q]
def arch(o, z, y=1.6, r=1.86, x0=3.84): k = Cy(r, 1.6, (x0 + .8, y, z), 'dk', 'x', 48, .0); cut(o, [k]); return o
def Rim(z, y=1.6, r=1.90):      # 바퀴 둘레 살짝 나온 테
    a0, a1 = -.32, pi + .32; n = 26; f = lambda a, rr, x: (x, y + sin(a) * rr, z + cos(a) * rr); lim = lambda p: (p[0], max(1.0, p[1]), p[2])
    L_ = [[lim(f(a0 + (a1 - a0) * i / n, rr, x)) for rr, x in ((r - .05, 4.9), (r - .05, 5.22), (r + .06, 5.235), (r + .17, 5.19), (r + .17, 4.9))] for i in range(n + 1)]; return Lf(L_, 'bl')


def wheel_(c, name):
    x = c[0]
    with rec() as r:
        lathe([(a * .01, b * .01) for a, b in ((.98, -.60), (1.05, -.65), (1.40, -.65), (1.55, -.56), (1.60, -.40), (1.60, .40), (1.55, .56), (1.40, .65), (1.05, .65), (.98, .60))], (0, 0, 0), M('ru'), 44); [box((.0016, .0006, .0052), Vector((cos(a) * .0160, sin(a) * .0160, s * .0026)), M('ru'), (s * .5, 0, a), bev=0) for a in [i * TAU / 30 for i in range(30)] for s in (-1, 1)]
        lathe([(a * .01, b * .01) for a, b in ((1.04, .60), (1.02, .64), (.95, .63), (.90, .50), (.86, .30), (0, .26))], (0, 0, 0), M('ch'), 40); lathe([(a * .01, b * .01) for a, b in ((0, -.45), (.98, -.45), (1.0, -.58))], (0, 0, 0), M('dk'), 30)
        for i in range(5):      # 살 다섯
            a = i * TAU / 5; q = loft([[Vector((x_, y_, z_)) * .01 for x_, y_, z_ in ((.12, -w * k0, h), (.12, w * k0, h), (.12, w * k0, .28), (.12, -w * k0, .28))] if j == 0 else [Vector((x_, y_, z_)) * .01 for x_, y_, z_ in ((.93, -w, h - .06), (.93, w, h - .06), (.93, w, .28), (.93, -w, .28))] for j, (w, h, k0) in enumerate(((.16, .52, 1), (.24, .58, 1)))], M('sv'), True, True); fix(q); q.data.transform(Matrix.Rotation(a, 4, 'Z'))
        cyl(.0026, .0020, Vector((0, 0, .0054)), M('dk'), n=18, bev=.0003); cyl(.0016, .0010, Vector((0, 0, .0066)), M('rd'), n=14, bev=.0003)
    move(r.o, rot=(0, -pi / 2, 0)); part(name, r.o, (0, 0, 0), LIFT[name])      # 바깥이 차 오른쪽(+X)


# ── 가슴 ── 차 앞 뚜껑. 뒤집히면 로봇 가슴. 속에 머리가 들어 있음
def nose():
    with rec() as r:
        prof = [(2.62, 4.08, 3.58), (3.2, 4.1, 3.58), (6.5, 4.06, 3.58), (8.2, 3.94, 3.57), (9.2, 3.78, 3.55), (9.8, 3.60, 3.52), (10.08, 3.40, 3.46), (10.2, 3.05, 3.36)]
        def ring(z, t, w): return [(s * x, y, z) for s, x, y in [(1, w - .25, .92), (1, w, 1.15), (1, w, t - .42), (1, w - .05, t - .20), (1, w - .18, t - .06), (1, w - .42, t), (1, 1.5, t + .02), (-1, 1.5, t + .02), (-1, w - .42, t), (-1, w - .18, t - .06), (-1, w - .05, t - .20), (-1, w, t - .42), (-1, w, 1.15), (-1, w - .25, .92)]]
        zs = []
        for (a, t0, w0), (b, t1, w1) in zip(prof, prof[1:]): n = max(1, int((b - a) / .35)); zs += [(a + (b - a) * i / n, t0 + (t1 - t0) * i / n, w0 + (w1 - w0) * i / n) for i in range(n)]
        o = Lf([ring(*q) for q in zs + [prof[-1]]], 'bp'); cut(o, [B(-1.72, 1.72, .5, 3.30, 5.85, 11, 'dk', 0)]); fix(o)
        # 뚜껑 이음선
        k = [B(s * 2.62 - .025, s * 2.62 + .025, 3.5, 5, 2.4, 9.35, 'dk', 0) for s in (-1, 1)] + [B(-2.62, 2.62, 3.5, 5, 9.33, 9.38, 'dk', 0)]; cut(o, k)
        lab([o], lambda n, v, c: ((v[0] + 3.6) * 60, 310 + (10.2 - v[2]) * 60) if n[1] > .72 else None)
        # 바람 구멍 봉긋. 로봇 가슴 한가운데. 그 위에 표
        L_ = []
        for z, h, w in ((3.9, .02, 1.05), (4.3, .22, 1.20), (5.2, .42, 1.34), (7.2, .50, 1.40), (7.8, .47, 1.38), (7.95, .40, 1.34)): L_.append([(-w, 3.95, z), (-w, 3.98 + h * .5, z), (-w + .22, 3.98 + h, z), (w - .22, 3.98 + h, z), (w, 3.98 + h * .5, z), (w, 3.95, z)])
        Lf(L_, 'bl'); B(-1.14, 1.14, 4.02, 4.30, 7.86, 8.0, 'dk', .02); [B(-1.1, 1.1, 4.07 + i * .09, 4.10 + i * .09, 7.97, 8.02, 'sv', 0) for i in range(3)]
        e = Ex([((x - 75) / 150 * 1.84, 6.07 - (y - 74) / 150 * 1.84) for x, y in ((12, 22), (56, 22), (75, 6), (94, 22), (138, 22), (128, 92), (75, 144), (22, 92))], 4.40, .14, 'bp', 'y', .015); lab([e], lambda n, v, c: (870 + (v[0] + .92) / 1.84 * 150, 690 + (6.98 - v[2]) / 1.84 * 150))
        # 앞등. 네모난 것 둘씩. 로봇 어깨 밑 가슴 위쪽
        for s in (-1, 1):
            a = -.15; B(s * 2.0, s * 3.42, 3.50, 3.86, 8.62, 9.92, 'dk', .05); [B(s * (2.10 + i * .64), s * (2.68 + i * .64), 3.62, 3.90, 8.72, 9.84, 'ch', .05) for i in (0, 1)]; [B(s * (2.15 + i * .64), s * (2.63 + i * .64), 3.66, 3.935, 8.79, 9.77, 'hl', .07, 3) for i in (0, 1)]
            # 앞 범퍼. 안개등이랑 노란 깜빡이
            B(s * 1.78, s * 3.50, .98, 2.55, 10.05, 10.24, 'dk', .06); B(s * 1.92, s * 3.34, 2.16, 2.40, 10.18, 10.28, 'or', .03); Cy(.30, .10, (s * 2.55, 1.66, 10.25), 'ch', 'z', 20); Cy(.24, .06, (s * 2.55, 1.66, 10.30), 'hl', 'z', 18, .03); B(s * 1.84, s * 3.40, 1.02, 1.18, 10.14, 10.30, 'sv', .03)
        B(-3.40, 3.40, 2.66, 2.76, 10.08, 10.22, 'dk', .03)
        # 밑(로봇 등). 나사랑 줄
        B(-3.0, 3.0, .86, .98, 3.0, 5.6, 'gy', .03); [screw(s * 2.5, .86, z) for s in (-1, 1) for z in (3.4, 5.2)]; [B(-1.6, 1.6, .82, .90, 3.5 + i * .5, 3.68 + i * .5, 'dk', .01) for i in range(4)]; [screw(s * 2.65, .90, 9.0) for s in (-1, 1)]
        # 허리 쪽 끝. 팔이 나오는 은빛 막대
        B(-3.3, 3.3, 1.3, 3.8, 2.56, 2.66, 'gy', .02); [Cy(.42, 1.2, (s * 3.0, 2.5, 9.0), 'ch', 'x', 20, .02) for s in (-1, 1)]
    part('rbn', r.o, P(0, 2.5, 0), LIFT['rbn'])


def flap():      # 앞 그릴. 로봇 머리 뒤판
    with rec() as r:
        B(-1.66, 1.66, 1.0, 3.44, 9.90, 10.16, 'bl', .07, 3); B(-1.50, 1.50, 2.30, 2.66, 10.13, 10.19, 'dk', .03); [B(-1.44, 1.44, 2.37 + i * .11, 2.41 + i * .11, 10.17, 10.22, 'sv', .01) for i in range(3)]
        B(-1.50, 1.50, 1.20, 2.10, 10.13, 10.19, 'dk', .05); [B(-1.44, 1.44, 1.32 + i * .20, 1.40 + i * .20, 10.16, 10.23, 'gy', .02) for i in range(4)]; [B(s * .62 - .04, s * .62 + .04, 1.22, 2.08, 10.16, 10.24, 'gy', .02) for s in (-1, 1)]
        Ex([(-.40, 3.02), (0, 2.68), (.40, 3.02), (.30, 3.36), (0, 3.28), (-.30, 3.36)], 10.15, .11, 'yl'); Ex([(.10, 3.30), (-.16, 2.98), (.01, 2.98), (-.08, 2.76), (.18, 3.06), (.02, 3.06)], 10.255, .03, 'rd', bev=0)
        B(-1.4, 1.4, 1.3, 3.3, 9.88, 9.94, 'gy', .02); [B(-1.2, 1.2, 1.6 + i * .5, 1.8 + i * .5, 9.85, 9.90, 'dk', .01) for i in range(3)]
    part('rbg', r.o, P(0, 1.0, 10.2), LIFT['rbg'])


def head():
    """머리. 얼굴이 차 위(+Y)를 봄. X ±1.2(귀 ±1.5), Y 1.4~3.6, Z 6.4~9.8"""
    with rec() as r:
        cy_ = 2.45; Cy(.62, .9, (0, 2.4, 6.75), 'gy', 'z', 22); [Cy(.66, .08, (0, 2.4, 6.5 + i * .2), 'dk', 'z', 22, .01) for i in range(3)]
        # 투구. 위에서 본 둥근 네모를 쌓음
        def rg(z, w, b, f): return [(x, y, z) for x, y in ((w * .62, b), (w * .9, b + .18), (w, b + .5), (w, f - .55), (w * .93, f - .22), (w * .6, f), (-w * .6, f), (-w * .93, f - .22), (-w, f - .55), (-w, b + .5), (-w * .9, b + .18), (-w * .62, b))]
        Lf([rg(7.02, .78, 1.62, 2.9), rg(7.12, .92, 1.52, 2.98), rg(7.9, 1.06, 1.44, 3.02), rg(8.5, 1.12, 1.42, 3.06), rg(8.9, 1.10, 1.46, 3.10), rg(9.2, .98, 1.60, 3.02), rg(9.42, .74, 1.84, 2.84), rg(9.5, .42, 2.1, 2.6)], 'bl')
        # 얼굴. 은빛 입 가리개
        Lf([[(-.44, 2.9, z), (-.44, y, z), (0, y + .12, z), (.44, y, z), (.44, 2.9, z)] if k else [(-.26, 2.9, z), (-.26, y, z), (0, y + .06, z), (.26, y, z), (.26, 2.9, z)] for z, y, k in ((7.0, 3.10, 0), (7.14, 3.24, 0), (7.42, 3.28, 1), (7.86, 3.20, 1), (8.02, 3.10, 1))], 'ch'); [B(s * .12, s * .34, 3.24, 3.33, 7.36 + i * .15, 7.42 + i * .15, 'dk', .005) for s in (-1, 1) for i in range(3)]
        for s in (-1, 1): Ex([(s * .46, 7.30), (s * .92, 7.12), (s * 1.10, 7.60), (s * 1.08, 8.16), (s * .52, 8.04)], 2.85, .42, 'wh', 'y', .05)      # 볼 가리개
        # 눈. 까만 홈에 초록 눈 둘. 안쪽이 낮아 째려봄
        B(-.90, .90, 2.90, 3.10, 8.02, 8.46, 'dk', .03)
        for s in (-1, 1): Ex([(s * .10, 8.10), (s * .46, 8.12), (s * .84, 8.24), (s * .86, 8.42), (s * .40, 8.34), (s * .12, 8.24)], 3.02, .13, 'ey', 'y', .02)
        # 이마
        B(-.98, .98, 3.0, 3.14, 8.46, 8.80, 'wh', .04)
        for s in (-1, 1): Ex([(s * .16, 8.46), (s * .74, 8.52), (s * .96, 9.02), (s * 1.22, 8.98), (s * 1.20, 9.78), (s * .78, 9.24), (s * .52, 9.28), (s * .46, 8.90), (s * .14, 8.84)], 3.08, .17, 'yl', 'y', .035)      # 뿔은 번개 모양
        Ex([(-.17, 8.50), (0, 8.36), (.17, 8.50), (.17, 8.84), (0, 9.04), (-.17, 8.84)], 3.12, .25, 'rd', 'y', .05)
        Ex([(3.12, 8.9), (3.0, 9.35), (2.5, 9.78), (1.7, 9.74), (1.36, 9.2), (1.34, 8.5), (1.6, 8.5), (2.0, 9.2), (2.7, 9.2)], -.13, .26, 'wh', 'x', .04)      # 정수리 볏
        for s in (-1, 1): Cy(.44, .34, (s * 1.17, 2.25, 8.12), 'sv', 'x', 24, .05); Cy(.28, .10, (s * 1.35, 2.25, 8.12), 'rd', 'x', 20, .03); Ex([(2.02, 8.2), (2.46, 8.2), (2.34, 9.72), (1.96, 9.3)], s * 1.30 - .07, .14, 'wh', 'x', .03)      # 귀
        screw(0, 1.44, 7.6)
    part('rbh', r.o, P(0, 2.4, 6.4), LIFT['rbh'])


# ── 팔 ── 앞 펜더가 어깨랑 위팔, 문이 아래팔
def arm():
    with rec() as r:
        zs = [3.47, 3.6, 4.1, 5, 6, 7, 7.9, 8.5, 8.95, 9.25, 9.5, 9.66, 9.75]; nar = [0] * 7 + [-.02, -.10, -.24, -.44, -.66, -.86]; top = [4.1, 4.1, 4.09, 4.07, 4.04, 4.0, 3.93, 3.85, 3.74, 3.62, 3.46, 3.30, 3.10]
        o = Lf([Sec(3.66, z, t, 5.2 + n_) for z, n_, t in zip(zs, nar, top)], 'bp'); arch(o, 6.0); k = [B(4.9, 5.4, 3.3, 3.36, 7.9, 9.9, 'dk', 0)]; cut(o, k); fix(o); lab([o], SideUv); Rim(6.0)
        # 바퀴 속이랑 앞쪽 깜빡이, 어깨 마디
        Cy(.30, .5, (4.0, 1.6, 6.0), 'gy', 'x', 16); B(5.00, 5.17, 2.30, 2.62, 8.5, 9.1, 'or', .04); [B(5.06, 5.22, 2.52 + i * .22, 2.62 + i * .22, 3.75, 4.35, 'dk', .02) for i in range(3)]; Cy(.66, .10, (3.66, 2.5, 9.0), 'gy', 'x', 26, .02); pin(4.4, .99, 9.0, 'y', .26); pin(4.4, 3.80, 9.0, 'y', .24)
        B(3.72, 4.75, .80, 1.04, 7.9, 8.5, 'wh', .05); B(3.80, 4.65, .76, .9, 3.6, 4.1, 'sv', .04); [screw(3.64, 2.0 + i * 1.2, 4.0, 'x', -1) for i in (0, 1)]
        for s in (.14, -.14): Cy(.27, .2, (4.3 + s * 2.6, 3.84, 3.52), 'sv', 'x', 18, .03)      # 팔꿈치 마디
    return r.o


def fore():
    with rec() as r:
        zs = [-2.3, -2.2, -1, 0, 1, 2, 3.3, 3.4]; o = Lf([Sec(3.66, z) for z in zs], 'bp'); k = [B(3.2, 3.9, 1.35, 3.75, -3, .4, 'dk', 0), B(4.98, 5.4, 1.34, 1.38, -2.05, 3.1, 'dk', 0), B(5.0, 5.4, 1.3, 3.1, -2.07, -2.03, 'dk', 0)]; cut(o, [B(3.84, 4.98, 1.68, 3.30, -3, .12, 'dk', .1)] + k); fix(o); lab([o], SideUv)
        B(5.14, 5.26, 2.62, 2.80, -1.75, -.85, 'dk', .03); B(5.20, 5.30, 2.66, 2.76, -1.65, -1.1, 'ch', .02)      # 손잡이
        # 옆 거울. 로봇 팔뚝에 달린 방패
        Ex([(3.78, 2.55), (3.80, 3.15), (4.42, 3.05), (4.46, 2.45), (4.2, 2.3)], 4.98, .42, 'bl', 'x', .06); B(5.02, 5.36, 3.90, 4.36, 2.30, 2.44, 'sv', .03)
        # 팔뚝 앞쪽(차 밑). 하얀 덮개
        Ex([(3.82, -1.9), (4.54, -1.9), (4.64, -1.4), (4.64, 1.8), (4.4, 2.6), (4.0, 2.6), (3.76, 1.8), (3.76, -1.4)], .76, .28, 'wh', 'y', .07); [B(3.98, 4.58, .70, .82, -1.3 + i * .55, -1.0 + i * .55, 'rd' if i == 0 else 'dk', .03) for i in range(4)]; [screw(3.64, 2.5, z, 'x', -1) for z in (1.0, 2.8)]
        Cy(.24, .9, (4.3, 3.86, 3.36), 'dk', 'x', 18, .03)
    return r.o


def fist():
    """주먹. 손가락 넷이 말려 있고 엄지가 앞. 구멍은 앞뒤(Y)"""
    with rec() as r:
        B(4.02, 4.80, 2.05, 2.95, -1.0, 0, 'gy', .05); B(3.94, 4.88, 1.92, 3.08, -1.12, -.94, 'sv', .04)
        o = B(3.84, 4.96, 1.72, 3.28, -2.25, -1.08, 'dk', .14, 3); cut(o, [Cy(.27, 3, (4.40, 2.5, -1.74), 'dk', 'y', 20, 0)]); fix(o); [B(4.80, 5.03, 1.76 + i * .38, 2.10 + i * .38, -2.20, -1.16, 'dk', .07, 2) for i in range(4)]; B(3.80, 4.06, 2.3, 3.2, -1.72, -1.28, 'dk', .09, 2)
        [B(4.72, 5.06, 1.80 + i * .38, 2.06 + i * .38, -1.34, -1.14, 'sv', .03) for i in range(4)]
    return r.o


# ── 다리 ──
def thigh():
    with rec() as r:
        o = Lf([[(1.0 + c, y0, z), (3.2 - c, y0, z), (3.2, y0 + c, z), (3.2, y1 - c, z), (3.2 - c, y1, z), (1.0 + c, y1, z), (1.0, y1 - c, z), (1.0, y0 + c, z)] for z, y0, y1, c in ((-7.5, 1.9, 3.1, .3), (-7.1, 1.5, 3.5, .22), (-4.2, 1.5, 3.5, .22), (-4.1, 1.58, 3.42, .22), (-3.9, 1.58, 3.42, .22), (-3.8, 1.5, 3.5, .22), (-.6, 1.5, 3.5, .22), (.0, 1.75, 3.25, .22), (.25, 2.2, 2.8, .15))], 'ch')
        Ex([(1.45, -3.4), (2.75, -3.4), (2.6, -1.3), (2.1, -.9), (1.6, -1.3)], 1.42, .12, 'sv', 'y', .03); [B(1.6, 2.6, 1.40, 1.50, -6.6 + i * .42, -6.42 + i * .42, 'dk', .01) for i in range(5)]; pin(.99, 2.5, -.4); pin(3.21, 2.5, -.4); pin(.99, 2.5, -6.9); pin(3.21, 2.5, -6.9)
    return r.o


def shin_():
    with rec() as r:
        zs = [-10.4, -10.3, -9.9, -9, -8.3, -7.4, -6.4, -5.4, -4.6, -3.6, -2.5, -2.4]; o = Lf([[(.05, 1.0, z), *Sec(.05, z, 4.1, 5.2 - (.10 if z < -10.35 else .03 if z < -10.2 else 0))[1:-1], (.05, 4.1, z)] for z in zs], 'bp')
        arch(o, -6.4); cut(o, [B(.88, 3.32, 1.38, 3.62, -7.66, -2, 'dk', 0), B(.88, 3.32, 3.4, 4.4, -3.92, -2, 'dk', 0), B(-.2, 5.4, .8, 3.66, -10.6, -9.24, 'dk', 0), B(4.98, 5.4, 3.30, 3.35, -9.3, -4.4, 'dk', 0), B(.2, 4.6, 4.05, 4.3, -5.72, -5.67, 'dk', 0)]); fix(o); lab([o], SideUv); Rim(-6.4)
        # 뒷등. 길게 이어진 빨간 줄. 로봇 발뒤꿈치
        B(.05, 5.06, 3.70, 4.06, -10.44, -10.2, 'dk', .03); B(.30, 3.5, 3.76, 4.0, -10.50, -10.3, 'tl', .04); B(3.58, 4.35, 3.76, 4.0, -10.50, -10.3, 'or', .04); [B(.3 + i * .53, .33 + i * .53, 3.76, 4.0, -10.52, -10.4, 'dk', 0) for i in range(1, 6)]; B(4.43, 4.95, 3.76, 4.0, -10.49, -10.3, 'hl', .04)
        Cy(.34, .05, (4.62, 3.92, -7.9), 'sv', 'y', 20, .02); [B(.5 + i * .34, .68 + i * .34, 4.07, 4.14, -9.6, -7.2, 'dk', .01) for i in range(0)]
        # 정강이 덮개(차 밑). 무릎에 뾰족한 것, 아래로 갈수록 넓음
        q = Ex([(.55, -9.0), (4.35, -9.0), (4.62, -8.4), (4.30, -5.2), (3.9, -3.3), (2.55, -2.45), (1.2, -3.3), (.72, -5.2), (.42, -8.4)], .66, .36, 'wp', 'y', .14); lab([q], lambda n, v, c: (440 + (5.15 - v[0]) / 5.15 * 232, 310 + (-2.4 - v[2]) / 8 * 360) if n[1] < -.7 else None)
        Ex([(1.5, -4.6), (3.6, -4.6), (3.45, -3.3), (2.55, -2.62), (1.65, -3.3)], .52, .2, 'bl', 'y', .07); Ex([(2.1, -4.2), (3.0, -4.2), (2.55, -3.0)], .46, .1, 'yl', 'y', .03)
        B(4.5, 5.0, .80, 1.1, -5.2, -3.0, 'gy', .06); [B(4.52, 4.98, .76, .86, -4.95 + i * .42, -4.75 + i * .42, 'dk', .02) for i in range(5)]; [screw(1.0 + i * 3.2, 4.09, z, 'y', 1, .13) for i in (0,) for z in (-9.7,)]; Cy(.42, .5, (4.0, 1.6, -6.4), 'gy', 'x', 16)
    return r.o


def foot():
    with rec() as r:
        o = B(.05, 5.14, 1.0, 3.58, -10.38, -9.28, 'dk', .12, 3); B(.05, 5.16, 2.3, 2.62, -10.44, -9.9, 'gy', .06); B(.12, 4.9, 2.72, 3.48, -10.43, -10.2, 'bl', .05); Ex([(.3, 2.84), (1.9, 2.84), (1.9, 3.38), (.3, 3.38)], -10.47, .05, 'wh', 'z', .015)
        for i in (0, 1): Cy(.30, .34, (3.55 + i * .74, 1.62, -10.34), 'ch', 'z', 22, .05); Cy(.22, .36, (3.55 + i * .74, 1.62, -10.36), 'dk', 'z', 18, .02)
        [B(.5 + i * .5, .78 + i * .5, 1.2, 2.1, -10.42, -10.3, 'gy', .03) for i in range(5)]; B(.3, 4.9, 1.1, 3.4, -9.32, -9.24, 'gy', .03); [B(.5, 4.7, 1.35 + i * .42, 1.55 + i * .42, -9.27, -9.20, 'dk', .01) for i in range(5)]; Cy(.16, 4.6, (2.6, 1.06, -9.8), 'sv', 'x', 12, .03)
    return r.o


# ── 골반 ── 차 가운데 밑. 로봇 배랑 허리띠
def pelvis():
    with rec() as r:
        B(-3.58, 3.58, 1.0, 4.08, .76, 2.46, 'gy', .08); B(-.80, .80, 1.0, 4.08, -1.2, .8, 'gy', .06); [B(s * 3.34, s * 3.58, 1.0, 4.08, -1.2, .8, 'gy', .05) for s in (-1, 1)]; Cy(.28, 6.9, (0, 2.5, -.4), 'sv', 'x', 16, .02)
        for s in (-1, 1): [B(s * .10, s * 1.30, .74, 1.04, 1.52 + i * .46, 1.90 + i * .46, 'sv', .08, 3) for i in range(2)]; B(s * 1.44, s * 2.5, .78, 1.04, 1.46, 2.36, 'gy', .08); Ex([(s * 1.55, .30), (s * 3.45, .30), (s * 3.55, 1.24), (s * 1.0, 1.24)], .70, .34, 'wh', 'y', .07)
        o = Ex([(-1.0, 1.34), (1.0, 1.34), (.74, .34), (-.74, .34)], .62, .30, 'yl', 'y', .06); Ex([(.26, 1.22), (-.28, .78), (.0, .78), (-.18, .42), (.34, .90), (.06, .90)], .56, .08, 'rd', 'y', .01); Ex([(-.66, .24), (.66, .24), (.40, -1.15), (-.40, -1.15)], .72, .3, 'bl', 'y', .07)
        B(-.55, .55, 4.05, 4.15, .75, 2.3, 'sv', .02); Cy(1.25, .14, (0, 2.5, 2.52), 'sv', 'z', 30, .02)
    part('rbp', r.o, (0, 0, 0), LIFT['rbp'])


def cabin():
    """지붕. 까만 유리에 파란 기둥. 로봇 등짐"""
    with rec() as r:
        zs = [(2.5, 4.15, 4.10), (2.3, 4.34, 4.06), (.3, 6.10, 3.30), (.1, 6.18, 3.26), (-.4, 6.2, 3.24), (-2.6, 6.2, 3.22), (-3.1, 6.14, 3.24), (-3.4, 6.02, 3.28), (-5.3, 4.34, 3.96), (-5.5, 4.15, 4.02)]
        def ring(z, t, w): b = 4.15; h = max(.0, t - b); wb = 4.15 - .0 * h; return [(s * x, y, z) for s, x, y in ((1, wb, b), (1, wb - .05, b + h * .06), (1, w + .12, b + h * .80), (1, w - .05, b + h * .94), (1, w - .35, t), (-1, w - .35, t), (-1, w - .05, b + h * .94), (-1, w + .12, b + h * .80), (-1, wb - .05, b + h * .06), (-1, wb, b))]
        o = Lf([ring(*q) for q in zs], 'wn')
        # 지붕판이랑 기둥. 유리 위에 살짝 떠 있음
        top = lambda z: next((a[1] + (b[1] - a[1]) * (z - a[0]) / (b[0] - a[0]) for a, b in zip(zs, zs[1:]) if b[0] <= z <= a[0]), 4.15); wd = lambda z: next((a[2] + (b[2] - a[2]) * (z - a[0]) / (b[0] - a[0]) for a, b in zip(zs, zs[1:]) if b[0] <= z <= a[0]), 4)
        rz = [.12, -.1, -.5, -1.2, -2.0, -2.6, -2.9, -3.05]; q = Lf([[(s * x, y, z) for s, x, y in ((1, wd(z) + .03, 5.72), (1, wd(z) + .02, top(z) - .14), (1, wd(z) - .32, top(z) + .05), (-1, wd(z) - .32, top(z) + .05), (-1, wd(z) + .02, top(z) - .14), (-1, wd(z) + .03, 5.72))] for z in rz], 'bp'); lab([q], lambda n, v, c: ((v[0] + 2.5) * 60, 780 + (-v[2] + .1) / 3.2 * 200) if n[1] > .8 and abs(c[0]) < 2.5 else None)
        for s in (-1, 1):
            Tb([(s * 4.10, 4.24, 2.36), (s * 3.30, 6.02, .28)], .13, 'bl', 8); Tb([(s * 4.02, 4.24, -5.36), (s * 3.28, 5.98, -3.3)], .17, 'bl', 8); Tb([(s * 4.10, 4.26, -1.5), (s * 3.36, 5.94, -1.5)], .11, 'bl', 8); B(s * 3.95, s * 4.19, 4.13, 4.30, -5.4, 2.4, 'bl', .04)
            Tb([(s * .9, 4.34, 2.44), (s * 2.9, 4.60, 2.12)], .035, 'dk', 5)
        B(-3.9, 3.9, 4.13, 4.28, 2.34, 2.56, 'bl', .04); B(-3.8, 3.8, 4.13, 4.26, -5.56, -5.3, 'bl', .04)
        for i in range(5): z = -3.62 - i * .34; y = top(z); B(-2.9 - i * .11, 2.9 + i * .11, y - .02, y + .09, z - .13, z + .13, 'dk', .03, 1, (0, 0, 0))      # 뒷유리 덮개 살
        B(-.5, .5, 6.18, 6.30, -2.5, -1.9, 'dk', .04); Cy(.05, .9, (2.6, 6.5, -2.6), 'dk', 'y', 6, .01, .02); B(-.6, .6, 4.06, 4.16, -5.0, 2.0, 'gy', .02); [screw(s * 2.6, 4.14, z) for s in (-1, 1) for z in (-4, 1.2)]
    part('rbc', r.o, P(0, 4.15, -1.5), LIFT['rbc'])


def sword():
    """뒷날개. 뽑으면 칼. 손잡이는 오른쪽 끝, 은빛 날은 왼쪽 끝에서 밀려 나옴(rbj)"""
    with rec() as r:
        f = [(-8.72, 5.08), (-8.9, 5.22), (-9.4, 5.28), (-9.9, 5.24), (-10.2, 5.12), (-9.9, 4.98), (-9.3, 4.94), (-8.9, 4.98)]; L_ = []
        for x, k in ((-4.8, .55), (-4.7, .8), (-4.3, 1), (3.5, 1), (3.62, .9)): L_.append([(x, 5.1 + (y - 5.1) * k, -9.45 + (z + 9.45) * k) for z, y in f])
        o = Lf(L_, 'wp'); lab([o], lambda n, v, c: (400 + (v[0] + 4.8) / 9.6 * 620, 900 + (-8.7 - v[2]) / 1.5 * 100) if n[1] > .5 else None); B(-4.5, 3.4, 5.02, 5.16, -10.28, -10.0, 'ch', .05)
        B(3.55, 3.85, 4.78, 5.42, -10.1, -8.8, 'rd', .06); Cy(.235, 1.0, (4.30, 5.1, -9.45), 'dk', 'x', 18, .03); [Cy(.26, .07, (3.98 + i * .2, 5.1, -9.45), 'gy', 'x', 18, .01) for i in range(4)]; Cy(.32, .14, (4.78, 5.1, -9.45), 'rd', 'x', 18, .04)
        for s in (-1, 1): B(s * 3.2 - .12, s * 3.2 + .12, 4.12, 5.0, -9.8, -9.1, 'bl', .05)
    part('rbk', r.o, P(4.30, 5.1, -9.45), LIFT['rbk'])
    with rec() as r:       # 날. 칼 속에 들어 있다가 5.5센티 나옴
        pr = lambda x, k: [(x, 5.1 + y * k, -9.45 + z * k) for z, y in ((.52, 0), (.30, .09), (-.30, .09), (-.55, 0), (-.30, -.09), (.30, -.09))]; Lf([pr(1.2, 1), pr(-3.4, 1), pr(-4.1, .62), pr(-4.55, .05)], 'ch')
    part('rbj', r.o, P(4.30, 5.1, -9.45), LIFT['rbj'])


N_ = ['rbp', 'rbn', 'rbg', 'rbh', 'rba0', 'rba1', 'rbf0', 'rbf1', 'rbs0', 'rbs1', 'rbt0', 'rbt1', 'rbl0', 'rbl1', 'rbo0', 'rbo1', 'rbc', 'rbw', 'rbk', 'rbj']
LIFT = {n: ((i % 5 - 2) * .32, (i // 5 - 1.5) * .32, 0) for i, n in enumerate(N_)}
PIV = dict(rba=(4.4, 2.5, 9.0), rbf=(4.4, 4.1, 3.425), rbs=(4.4, 2.5, 0), rbt=(2.1, 2.5, -.4), rbl=(2.1, 2.5, -6.9), rbo=(2.6, 1.0, -9.8))
def pair(n, objs):
    x, y, z = PIV[n]; m = mir(objs)
    if n in ('rba', 'rbf', 'rbl'): lab([o for o in m if any(q.name == 'rb_bp' for q in o.data.materials)], SideUv)
    if n == 'rbl': lab([o for o in m if any(q.name == 'rb_wp' for q in o.data.materials)], lambda n_, v, c: (680 - v[0] / 5.15 * 232, 310 + (-2.4 - v[2]) / 8 * 360) if n_[1] < -.7 else None)
    part(n + '0', objs, P(x, y, z), LIFT[n + '0']); part(n + '1', m, P(-x, y, z), LIFT[n + '1'])
def rbx():
    pelvis(); nose(); flap(); head(); pair('rba', arm()); pair('rbf', fore()); pair('rbs', fist()); pair('rbt', thigh()); pair('rbl', shin_()); pair('rbo', foot()); cabin(); wheel_((0, 0, 0), 'rbw'); sword()


# ── 움직임 ── s는 열두 마디(0 차, 1 로봇). RoboMo.cs랑 같은 셈
def Tr(x, y, z): return Matrix.Translation((x, y, z))
def Ro(a, ax): return Matrix.Rotation(math.radians(a), 4, ax)
def At(p, R): return Tr(*p) @ R @ Tr(*[-q for q in p])
def node(s):
    """마디 이름 -> 4x4(센티, 차 좌표)"""
    N = {}; I = Matrix.Identity(4); N['rbp'] = I; n = N['rbn'] = At((0, 2.5, 0), Ro(180 * s[5], 'Z')); N['rbg'] = n @ At((0, 1.0, 10.2), Ro(90 * s[9], 'X')); N['rbh'] = n @ Tr(0, 0, 3.8 * s[10]); N['rbc'] = Tr(0, 0, 6.0 * s[6])
    for i, q in ((0, 1), (1, -1)):
        u = min(1, s[4] * 3.3); v = max(0, (s[4] - .3) / .7); a = N['rba%d' % i] = n @ Tr(.8 * q * u, 0, 0) @ At((4.4 * q, 2.5, 9.0), Ro(-90 * q * (v - s[7]), 'Y')); f = N['rbf%d' % i] = a @ At((4.4 * q, 4.1, 3.425), Ro(s[12] if len(s) > 12 and i == 1 else 0, 'X')); N['rbs%d' % i] = f @ Tr(0, 0, -1.5 * s[8])
        t = N['rbt%d' % i] = At((2.1 * q, 2.5, -.4), Ro(-4 * q * s[2], 'Y')); l = N['rbl%d' % i] = t @ Tr(0, 0, -4.0 * s[1]); N['rbo%d' % i] = l @ At((2.6 * q, 1.0, -9.8), Ro(-180 * s[3], 'X')); N['wf%d' % i] = a @ Tr(4.55 * q, 1.6, 6.0); N['wr%d' % i] = l @ Tr(4.55 * q, 1.6, -6.4)
    N['rbk'] = Tr(0, 3.0 * s[0], 0) if s[11] < .5 else N['rbs1'] @ Tr(-4.4, 2.5, -1.74) @ Ro(-90, 'Z') @ Ro(90, 'X') @ Tr(-4.30, -5.1, 9.45); N['rbj'] = N['rbk'] @ Tr(-5.5 * s[11], 0, 0); return N


def look(obs, path):
    of = {n: [q for q in obs if q.vertex_groups.get('part_' + n)] for n in PARTS}; d = path[:-4]; only = os.environ.get('ONLY', '').split(',') if os.environ.get('ONLY') else None
    C4 = Matrix(((-.01, 0, 0, 0), (0, 0, -.01, 0), (0, .01, 0, 0), (0, 0, 0, 1))); Ci = C4.inverted(); wh = {k: ([q.copy() for q in of['rbw']]) for k in ('wf0', 'wf1', 'wr0', 'wr1')}
    for l in wh.values(): [bpy.context.collection.objects.link(q) for q in l]
    for q in of['rbw']: q.hide_render = True
    fl = obj('g', [(-3, -3, 0), (3, -3, 0), (3, 3, 0), (-3, 3, 0)], [(0, 1, 2, 3)], concrete('gc', '#b9b0a0', '#8f8678'))
    def pose(s, root):
        N = node(s)
        for n in PARTS:
            if n == 'rbw': continue
            for q in of[n]: q.matrix_world = root @ C4 @ N[n] @ Ci @ Matrix.Translation(-PARTS[n][1])
        for k, l in wh.items():
            for q in l: q.matrix_world = root @ C4 @ N[k] @ (Ro(180, 'Z') if k[-1] == '1' else Matrix.Identity(4)) @ Ci @ Matrix.Translation(-PARTS['rbw'][1])
    CAR = Matrix.Identity(4); ROB = Matrix.Translation((0, 0, .144)) @ Matrix.Rotation(-pi / 2, 4, 'X')      # 차 앞(-y)이 위로. 차 밑(-z)이 앞(-y)
    def shot(k, s, root, cam, lk, fov, res=(1100, 800)):
        if only and k not in only: return
        pose(s, root); preview('%s_%s.png' % (d, k), cam, lk, fov, res, 40, power=2.6)
    c0 = [0] * 12; r1 = [1] * 12 + [70]
    shot('car1', c0, CAR, (-.22, -.34, .17), (0, 0, .02), 34); shot('car2', c0, CAR, (.24, .34, .15), (0, 0, .02), 34); shot('car3', c0, CAR, (-.6, 0, .05), (0, 0, .03), 24)
    shot('rob1', r1, ROB, (-.16, -.62, .22), (0, 0, .14), 32, (800, 1000)); shot('rob2', r1, ROB, (.25, .60, .24), (0, 0, .14), 32, (800, 1000)); shot('face', r1, ROB, (-.05, -.26, .27), (0, 0, .235), 26)
    mid = [1, 1, 1, 1, 1, .4, 0, 0, 0, 0, 0, 0]; shot('mid', mid, Matrix.Translation((0, 0, .1)), (-.3, -.42, .3), (0, 0, .1), 40)


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH' and any(g.name.startswith('part_') for g in q.vertex_groups)]
    for q in [q for q in bpy.data.objects if q.type == 'MESH' and q not in obs]: bpy.data.objects.remove(q)
    for n in PARTS: q = [o for o in obs if o.vertex_groups.get('part_' + n)]; c = [(v.co - PARTS[n][1]) * 100 for o in q for v in o.data.vertices]; c = [(-v.x, v.z, -v.y) for v in c]; print('[robo]', n, 'tris', sum(len(p.vertices) - 2 for o in q for p in o.data.polygons), 'min', [round(min(v[i] for v in c), 2) for i in range(3)], 'max', [round(max(v[i] for v in c), 2) for i in range(3)])
    if prev: [soft(o, 38) for o in obs]; look(obs, A[-1])
    else: o = join(what, obs); soft(o, 38); bake(o, what, 2048, 14, floor=False); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
