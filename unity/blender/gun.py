# 군대놀이(gnx). 나뭇가지 총 62센티 gng, 탄창으로 꽂는 나뭇가지 gnm, 솔방울 gnp, 철모로 쓰는 바가지 빨강 gnb 파랑 gnc, 하늘에 날아가는 상상 속 전투기 gnj(열 배로 키워 씀)
# 숫자는 센티, X 오른쪽, Y 위, Z 앞. 뽑으면 deul.py랑 똑같이 반 바퀴 돌려 씀. 총 원점은 손잡이 한가운데(오른손), 총열은 Y 4. 탄창 원점은 꽂는 데. 바가지 원점은 뒤집어쓴 테두리 한가운데
# 미리 보기: PV=폴더 ONLY=gun1 ./run.sh gun.py gnx   뽑기: ./run.sh gun.py gnx
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import robo, deul, random; from deul import *
PARTS.clear(); Rn = random.Random(11)


def bark(name, a='#927a5e', b='#4b3b2c', moss=.25):
    """나무껍질. 길이 쪽으로 터진 골, 희끗한 이끼, 벗겨진 데"""
    g = Graph(name); w = g.warp(.006, 60); f = g.noise(1, 4, .6, v=g.sc((420, 62, 420), v=w)); gol = g.step(f, .42, .60); big = g.noise(34, 3); kn = g.noise(260, 3)
    col = g.mix(b, a, gol); col = g.mix(col, '#9a866c', g.math('MULTIPLY', g.step(f, .62, .74), .7)); col = g.mix(col, '#8d9478', g.math('MULTIPLY', g.step(g.noise(52, 4, .7), .56, .66), moss)); col = g.mix(col, '#1d1611', g.math('MULTIPLY', g.step(g.dirt(.012), .55, .2), .6)); col = g.mix(col, '#a98b66', g.math('MULTIPLY', g.step(big, .66, .70), .8))
    h = g.math('ADD', g.math('MULTIPLY', gol, .8), g.math('MULTIPLY', kn, .2)); return g.done(col, .86, 0, h, .0016, .0006)
def sok(name):
    """부러진 속살"""
    g = Graph(name); f = g.noise(1, 3, .6, v=g.sc((700, 60, 700))); return g.done(g.mix(g.mix('#e2c393', '#b98e58', f), '#6d4c2c', g.math('MULTIPLY', g.noise(90, 3), .3)), .7, 0, f, .0005, .0004)
def sol(name):
    g = Graph(name); n = g.noise(160, 3); e = g.edge(.0012); col = g.mix(g.mix('#6a452a', '#8a6140', n), '#c09a6c', g.math('MULTIPLY', e, .75)); col = g.mix(col, '#2a1a10', g.math('MULTIPLY', g.step(g.dirt(.010), .62, .25), .8)); return g.done(col, .78, 0, n, .0004, .0004)
def nip(name):
    g = Graph(name); f = g.noise(1, 2, .5, v=g.sc((60, 300, 60))); return g.done(g.mix('#4f7a2c', '#86a84a', f), .5, 0, f, .0003, .0003)
def doha(name, c, d):
    """전투기 칠. 얼룩 위장, 판 이음매"""
    g = Graph(name); n = g.step(g.noise(7, 2, .5), .47, .50); col = g.mix(c, d, n); col = g.mix(col, '#2b2f33', g.math('MULTIPLY', g.step(g.dirt(.03), .6, .3), .5)); return g.done(col, .5, 0, g.noise(30, 2), .0002, .0006)
def M3(n):
    k = 'gn_' + n; m = bpy.data.materials.get(k)
    if m: return m
    if n == 'na': return bark(k)
    if n == 'na2': return bark(k, '#9a8364', '#54432f', .1)
    if n == 'so': return sok(k)
    if n == 'pi': return sol(k)
    if n == 'ip': return nip(k)
    if n == 'no': return T(k, '#e8c22a', .6, .5)
    if n == 'br': return gl2(k, '#c9201c', .24, .22)
    if n == 'bb': return gl2(k, '#1f52b8', .24, .22)
    if n == 'j0': return doha(k, '#7c848a', '#566069')
    if n == 'jg': return shiny(k, '#20303c', .08)
    if n == 'jn': return shiny(k, '#3a3835', .4)
    return M20(n)
M20 = deul.M2; robo.M = M3; deul.M = M3; M = M3


def gaji(pts, m='na', n=22, sub=7, hok=.10, end='so', seed=0, tip=False):
    """가지. (X, Y, Z, 반지름)을 부드럽게 잇고 굵기를 들쭉날쭉. 끝은 부러진 속살"""
    r = random.Random(seed); q = sm(pts, sub); ph = [r.random() * 6.28 for _ in range(4)]; L_ = []; up = Vector((0, 1, 0)); c = [Vector(p[:3]) for p in q]
    for i, p in enumerate(q):
        t = (c[min(len(c) - 1, i + 1)] - c[max(0, i - 1)]).normalized(); a = t.cross(up if abs(t.y) < .9 else Vector((1, 0, 0))).normalized(); b = t.cross(a); o = []
        for k in range(n):
            w = k / n * TAU; rr = p[3] * (1 + hok * (.5 * sin(2 * w + ph[0] + i * .21) + .35 * sin(3 * w + ph[1] - i * .33) + .3 * sin(5 * w + ph[2] + i * .5)) + hok * .5 * sin(i * .9 + ph[3])); o.append(tuple(c[i] + a * (cos(w) * rr) + b * (sin(w) * rr)))
        L_.append(o)
    Lf(L_, m)
    for i, s in ((0, -1), (len(q) - 1, 1)):
        if s > 0 and tip: continue
        t = (c[1] - c[0]).normalized() * -1 if i == 0 else (c[-1] - c[-2]).normalized(); a = t.cross(up if abs(t.y) < .9 else Vector((1, 0, 0))).normalized(); b = t.cross(a); rr = q[i][3]; E = []
        for j, (kk, h) in enumerate(((.93, -.05), (.90, .10), (.55, .16), (.06, .12))): E.append([tuple(c[i] + t * (h + (r.random() * .16 if j in (1, 2) else 0)) + (a * cos(w) + b * sin(w)) * rr * kk) for w in [k / n * TAU for k in range(n)]])
        Lf(E, end)
def heuk(c, rr, d=(0, 1, 0)):
    """옹이. 잔가지가 떨어져 나간 자리"""
    d = Vector(d).normalized(); c = Vector(c); gaji([(*(c - d * .5), rr * 1.5), (*(c + d * .25), rr * 1.25), (*(c + d * .7), rr)], 'na', 14, 3, .08, 'so', int(c.z * 10) + 5)


def chong():
    with rec() as r:
        # 몸통 가지. 뒤는 어깨에 닿게 처지고 앞은 살짝 휘어 올라감. 손잡이 위 총열 높이가 Y 4
        gaji([(.3, -.6, -27.5, 2.15), (.1, .9, -22, 1.95), (-.25, 2.9, -14, 1.85), (-.1, 4.0, -6, 1.95), (.1, 4.2, 1, 1.90), (.25, 4.05, 9, 1.72), (0, 3.9, 17, 1.58), (-.25, 4.1, 25, 1.42), (-.05, 4.2, 31, 1.30), (.05, 4.1, 36.5, 1.22)], sub=9, seed=1)
        # 손잡이. 밑으로 난 곁가지를 뚝 부러뜨린 것
        gaji([(0, 4.2, 1.4, 1.9), (0, 2.2, .7, 1.62), (0, 0, -.2, 1.42), (0, -2.6, -1.3, 1.36), (0, -5.0, -2.2, 1.32)], sub=5, seed=2)
        # 방아쇠 자리에 난 잔가지
        gaji([(0, 2.9, 4.6, .62), (0, 1.6, 4.9, .44), (0, .4, 4.3, .34)], 'na2', 12, 4, .1, 'so', 3)
        # 가늠쇠 잔가지랑 잎 하나
        gaji([(0, 4.6, 31.2, .85), (.1, 6.2, 31.8, .50), (0, 7.6, 31.6, .38)], 'na2', 12, 4, .1, 'so', 4); gaji([(0, 5.2, -4.0, .95), (0, 6.4, -4.3, .66), (0, 7.1, -4.4, .55)], 'na2', 12, 4, .1, 'so', 9)
        for s, z0, L1, t in ((1, 31.7, 4.8, .5), (-1, 33.4, 3.6, -.3)):
            G_ = []
            for i in range(9): u = i / 8; w = .95 * sin(pi * min(1, u * .96 + .02)) ** .8 * (L1 / 4.8); x = s * (.6 + L1 * u * .8); y = 5.6 + L1 * .45 * u - 1.5 * u * u; z = z0 + t * L1 * u; G_.append([(x, y + .25 * abs(k) - .05, z + w * k) for k in (-1, -.5, 0, .5, 1)] + [(x, y + .25 * abs(k) - .10, z + w * k) for k in (1, .5, 0, -.5, -1)])
            Lf(G_, 'ip')
        heuk((1.2, 3.4, -10.5), .55, (1, -.2, .1)); heuk((-1.4, 4.4, 13), .42, (-1, .3, .2)); heuk((.6, 5.2, 21.5), .36, (.5, 1, 0)); heuk((-.9, 2.0, -17.5), .5, (-.6, -.8, 0))
        # 탄창 꽂는 데를 노란 노끈으로 감음. 매듭 꼬리 둘
        for i in range(5): z = 7.2 + i * .62; Tb([(cos(a) * 1.98 + .2, 4.05 + sin(a) * 1.98, z + .24 * sin(a * .5 + i)) for a in [k / 22 * TAU for k in range(23)]], .29, 'no', 8)
        for i in range(3): z = 11.6 + i * .6; Tb([(cos(a) * 1.9 + .2, 4.0 + sin(a) * 1.9, z + .2 * cos(a + i)) for a in [k / 22 * TAU for k in range(23)]], .27, 'no', 8)
        Tb([(1.9, 4.6, 9.4), (2.6, 4.2, 9.8), (3.0, 2.9, 9.9), (2.8, 1.4, 10.4)], .24, 'no', 8, 3); Tb([(1.9, 4.7, 9.6), (2.5, 5.0, 10.4), (3.0, 4.2, 11.3), (3.2, 3.0, 11.6)], .24, 'no', 8, 3); ball((.9 * .01, .9 * .01, .9 * .01), P(2.0, 4.7, 9.5), M('no'))
    part('gng', r.o, (0, 0, 0))
    with rec() as r: gaji([(0, .9, 0, 1.15), (0, -1.5, .25, 1.18), (0, -4.5, 1.0, 1.12), (0, -7.6, 2.5, 1.06), (0, -9.6, 3.9, 1.0)], 'na2', 18, 6, .09, 'so', 6)
    part('gnm', r.o, (0, 0, 0), P(22, 0, 0))


def solbang():
    with rec() as r:
        # 심. 비늘 백 장을 해바라기처럼 돌려 붙임. 밑동이 -Y
        Lz0 = [(0, -2.4), (.9, -2.3), (1.2, -1.2), (1.2, .6), (.8, 2.2), (0, 2.9)]; o = lathe([(a * .01, b * .01) for a, b in Lz0], (0, 0, 0), M('pi'), 24); fix(o) if False else None
        N = 96
        for i in range(N):
            u = (i + .5) / N; y = -2.2 + 4.9 * u ** .95; a = i * 2.39996; R0 = 1.0 * sin(pi * min(1, .18 + u * .80)) ** .7; L1 = (1.25 - .55 * u) * (.75 + .5 * sin(pi * min(1, u * .9 + .15))); el = math.radians(-18 + 88 * u); w = .62 * (1 - .45 * u)
            d = Vector((cos(a), 0, sin(a))); sd = Vector((-sin(a), 0, cos(a))); up = Vector((0, 1, 0)); dr = d * cos(el) + up * sin(el); nr = up * cos(el) - d * sin(el); c = Vector((0, y, 0)) + d * R0 * .55; G_ = []
            for t, ww, th in ((0, .5, .10), (.55, .95, .13), (.82, 1.05, .22), (.95, .82, .26), (1.02, .30, .12)):
                p = c + dr * (L1 + .55) * t + nr * (.18 * t * t); G_.append([tuple(p + sd * (w * ww * k) + nr * h) for k, h in ((-1, 0), (-.5, th * .6), (0, th), (.5, th * .6), (1, 0), (.5, -th * .5), (-.5, -th * .5))])
            Lf(G_, 'pi')
        gaji([(0, -3.1, 0, .30), (0, -2.0, 0, .36)], 'na2', 10, 3, .08, 'so', 8)
    part('gnp', r.o, (0, 0, 0), P(30, 0, 0))


def bagaji():
    for n, m, x in (('gnb', 'br', 50), ('gnc', 'bb', 85)):
        with rec() as r:
            # 뒤집힌 바가지. 바깥 껍데기랑 안쪽, 말린 테. 꼭대기에 물 빠지는 굽
            prof = [(3.6, 10.9), (4.4, 10.9), (4.6, 10.45), (6.6, 9.9), (9.2, 8.3), (11.0, 6.0), (12.1, 3.2), (12.6, .7), (13.1, .45), (13.35, 0), (13.1, -.4), (12.6, -.35), (12.3, .1), (12.3, .7), (11.8, 3.2), (10.7, 5.9), (8.95, 8.05), (6.4, 9.6), (4.0, 10.15), (0, 10.2)]
            o = lathe([(a * .01, b * .01) for a, b in [(0, 10.5), (3.4, 10.5)] + prof], (0, 0, 0), M(m), 56)
            # 손잡이. 뒤로 뻗은 짧은 자루, 가운데 구멍
            hull([(-12.0, 0, 1.0, 5.4, 1.5, .6), (-13.6, 0, 1.1, 4.4, 1.3, .6), (-17, 0, 1.5, 3.7, 1.2, .55), (-20.5, 0, 1.9, 3.5, 1.2, .55), (-22.2, 0, 2.05, 3.1, 1.1, .5), (-22.9, 0, 2.1, 2.0, .8, .35)], m); Tb([(1.0 * cos(a), 1.95, -20.6 + 1.0 * sin(a)) for a in [k / 20 * TAU for k in range(21)]], .22, m, 8); Cy(.78, 1.5, (0, 1.9, -20.6), 'bk', 'y', 20, .02)
        part(n, r.o, (0, 0, 0), P(x, 0, 0))


def jet():
    with rec() as r:
        # 어느 나라 것도 아닌 상상 속 전투기. 몸통, 뾰족한 코, 세모 날개, 꼬리 둘
        hull(sm([(62, 0, -.6, .6, .5, .2), (56, 0, -.5, 3.2, 2.8, 1.3), (46, 0, 0, 6.2, 5.8, 2.6), (34, 0, .4, 8.4, 7.8, 3.2), (20, 0, .4, 12.5, 8.2, 2.8), (0, 0, .3, 15, 8.4, 2.8), (-22, 0, .4, 14.5, 7.8, 2.8), (-44, 0, .6, 12.5, 7.0, 2.8), (-54, 0, .7, 11.5, 6.4, 2.8)], 6), 'j0')
        hull(sm([(44, 0, 3.4, 1.2, 1.0, .4), (39, 0, 4.4, 3.6, 3.6, 1.6), (31, 0, 5.0, 4.4, 4.8, 2.0), (22, 0, 4.9, 3.6, 3.4, 1.5), (14, 0, 4.2, 1.6, 1.2, .5)], 6), 'jg')
        for s in (-1, 1):
            Ex([(s * 6, 24), (s * 9, 16), (s * 43, -26), (s * 43, -33), (s * 6, -30)][::s], .2, 1.0, 'j0', 'y', .3); Ex([(s * 5, -36), (s * 22, -52), (s * 22, -58), (s * 5, -54)][::s], .6, .8, 'j0', 'y', .25)
            o = Ex([(4, -28), (19, -46), (19, -54), (4, -50)], s * 5.6 - .4, .8, 'j0', 'x', .25); hull([(22, s * 6.6, -1.6, 4.4, 5.2, 1.0), (8, s * 6.8, -1.8, 4.6, 5.0, 1.2), (-10, s * 6.4, -1.4, 4.2, 4.2, 1.2)], 'j0'); B(s * 6.6 - 1.7, s * 6.6 + 1.7, -3.7, .5, 21.6, 22.3, 'jn', .2)
            Lz([(2.9, -53), (3.0, -57), (2.5, -60), (2.1, -60), (2.0, -56), (0, -56)], (s * 3.0, .6, 0), 'jn', 28); hull([(-2, s * 27, -1.6, 1.0, 1.0, .45), (-6, s * 27, -1.6, 1.7, 1.7, .8), (-22, s * 27, -1.6, 1.7, 1.7, .8), (-26, s * 27, -1.6, 1.0, 1.0, .4)], 'wh'); B(s * 27 - .3, s * 27 + .3, -1.2, .2, -18, -9, 'j0', .1)
    part('gnj', r.o, (0, 0, 0), P(0, 0, -160))


def gnx(): chong(); solbang(); bagaji(); jet()


def look(obs, path):
    of = {n: [q for q in obs if q.vertex_groups.get('part_' + n)] for n in PARTS}; d = path[:-4]; only = os.environ.get('ONLY', '').split(',') if os.environ.get('ONLY') else None
    G_ = obj('g', [(-3, -3, 0), (3, -3, 0), (3, 3, 0), (-3, 3, 0)], [(0, 1, 2, 3)], concrete('gc', '#b9b0a0', '#8f8678'))
    def shot(k, ps, cam, lk, fov, res=(1100, 700), up=.14):
        if only and k not in only: return
        for n in PARTS:
            for q in of[n]: q.hide_render = n not in ps; q.matrix_world = Matrix.Translation((0, 0, up)) @ Matrix.Translation(P(*{'gnm': (.2, 2.4, 9.6), 'gnc': (32, 0, 0)}.get(n, (0, 0, 0)))) @ Matrix.Translation(-PARTS[n][1])
        preview('%s_%s.png' % (d, k), cam, lk, fov, res, 32, power=2.6)
    shot('gun1', ('gng', 'gnm'), (-.75, -.42, .40), (0, -.05, .15), 38); shot('gun2', ('gng', 'gnm'), (.35, .62, .42), (0, -.03, .15), 42); shot('sol', ('gnp',), (-.10, -.14, .24), (0, 0, .14), 30); shot('bag', ('gnb', 'gnc'), (-.45, .55, .55), (-.16, 0, .17), 42); shot('jet', ('gnj',), (-1.5, -1.5, 1.1), (0, 0, .2), 40, up=.3)


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH' and any(g.name.startswith('part_') for g in q.vertex_groups)]
    for q in [q for q in bpy.data.objects if q.type == 'MESH' and q not in obs]: bpy.data.objects.remove(q)
    for n in PARTS: q = [o for o in obs if o.vertex_groups.get('part_' + n)]; c = [(v.co - PARTS[n][1]) * 100 for o in q for v in o.data.vertices]; c = [(-v.x, v.z, -v.y) for v in c]; print('[gun]', n, 'tris', sum(len(p.vertices) - 2 for o in q for p in o.data.polygons), 'min', [round(min(v[i] for v in c), 1) for i in range(3)], 'max', [round(max(v[i] for v in c), 1) for i in range(3)])
    if prev: [soft(o, 38) for o in obs]; look(obs, A[-1])
    else: o = join(what, obs); soft(o, 38); bake(o, what, 2048, 14, floor=False); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
