# 뽑기 3~5등(dlx). 펌프 물총 「물벼락」 58센티, 번쩍 칼 「불꽃용사」 90센티(접으면 30), 스티로폼 비행기 「갈매기 7호」 날개 80센티
# 숫자는 센티, X 오른쪽, Y 위, Z 앞. 뽑으면 robo.py랑 똑같이 반 바퀴 돌려 씀(유니티에서 앞이 -z). 조각은 물총 dlg(몸) dlp(펌프 손잡이) dlt(방아쇠) dlk(물통. 비치는 것이라 재질은 유니티에서) dlo(앞 물방울 통), 칼 dls(손잡이) dl0 dl1 dl2(날 세 토막. 비치는 것), 비행기 dlb(몸) dle(꼬리 뒷날개)
# 물총 원점은 손잡이 한가운데(오른손 손바닥), 칼 원점도 손잡이 한가운데, 비행기 원점은 날개 밑 무게 가운데(손으로 쥐는 데)
# 미리 보기: PV=폴더 ONLY=gun1 ./run.sh deul.py dlx   뽑기: ./run.sh deul.py dlx   스티커는 labels31.py(img/deul.png)
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import robo; from robo import *
PARTS.clear(); R.seed(3) if 'R' in globals() else None


def gl2(name, c, rough=.2, sc=.10, pic=False):
    """물놀이 장난감 플라스틱. 살짝 뿌옇고 잔금"""
    g = Graph(name); mid = g.noise(60, 3); sw = g.noise(1, 3, .6, v=g.sc((130, 900, 500), v=g.warp(.008, 80))); scr = g.step(sw, .73, .77); col = g.mix(g.mix(c, '#ffffff', g.noise(9, 3) * .05), '#ffffff', scr * sc); col = g.mix(col, '#10131c', g.step(g.dirt(.010), .35, .95) * .40); col = g.mix(col, '#ffffff', g.edge(.0008, 260, .52, .76) * .22)
    if pic: p, a = g.image('deul.png', g.uv('lab')); col = g.mix(col, p, a)
    return g.done(col, rough + mid * .05 + scr * .10, 0, mid * .03, .0003, .0008)
def foam(name, c='#f5f4ef', pic=False):
    """스티로폼. 좁쌀만 한 알갱이가 눌려 붙은 것. 모서리에 손톱자국"""
    g = Graph(name); a = g.cell(300); b = g.cell(300, feature='DISTANCE_TO_EDGE'); e = g.step(b, .0, .10); tint = g.noise(300, 0); col = g.mix(c, '#dcdbd6', g.math('SUBTRACT', 1, e) * .55); col = g.mix(col, '#ffffff', tint * .35); col = g.mix(col, '#b8b2a4', g.step(g.noise(5, 5, .65), .60, .85) * .22); col = g.mix(col, '#8f8878', g.step(g.dirt(.012), .4, .95) * .30)
    if pic: p, al = g.image('gal.png', g.uv('lab')); col = g.mix(col, p, g.math('MULTIPLY', al, .93))
    return g.done(col, .62 + tint * .1, 0, e * .8 + g.noise(40, 3) * .35, .0007, .0010)
CC = dict(nv='#1c3692', wh='#f0eee6', or_='#f4561c', rd='#cf1820', yl='#ffc412', gd='#d79a22', bk='#1b1b1f', gy='#767c86', sb='#2f6fd0')
def M2(n):
    k = 'dl_' + n; m = bpy.data.materials.get(k)
    if m: return m
    if n == 'st': return gl2(k, CC['wh'], .16, .06, True)
    if n == 'sg': return gl2(k, CC['gd'], .2, .06, True)
    if n == 'ch': return shiny(k, '#d6d9de', .14)
    if n == 'sv': return shiny(k, '#a7abb2', .28)
    if n == 'ru': return T(k, '#1c1b1d', .78, .5)
    if n == 'dk': return T(k, '#16171b', .5, .3)
    if n == 'fo': return foam(k, pic=True)
    if n == 'go': return shiny(k, '#d9a02a', .20)
    return gl2(k, CC['or_' if n == 'or' else n])
robo.M = M2; M = M2


def hull(secs, m, k=8, caps=True):
    """앞뒤 자리마다 둥근 네모. (Z, X가운데, Y가운데, 너비, 높이, 모서리)"""
    L_ = []
    for z, cx, cy, w, h, r in secs:
        o = []; r = min(r, w / 2 - .001, h / 2 - .001)
        for sx, sy, a0 in ((1, 1, 0), (-1, 1, pi / 2), (-1, -1, pi), (1, -1, 1.5 * pi)):
            for i in range(k + 1): a = a0 + i / k * pi / 2; o.append((cx + sx * (w / 2 - r) + cos(a) * r, cy + sy * (h / 2 - r) + sin(a) * r, z))
        L_.append(o)
    return Lf(L_, m, caps, caps)
def sm(secs, n=6):
    """듬성듬성 적은 자리를 부드럽게 이음"""
    o = []
    for i in range(len(secs) - 1):
        p0, p1, p2, p3 = secs[max(0, i - 1)], secs[i], secs[i + 1], secs[min(len(secs) - 1, i + 2)]
        for j in range(n): t = j / n; o.append(tuple(.5 * (2 * b + (c - a) * t + (2 * a - 5 * b + 4 * c - d) * t * t + (-a + 3 * b - 3 * c + d) * t ** 3) for a, b, c, d in zip(p0, p1, p2, p3)))
    return o + [secs[-1]]
def Lz(prof, c, m, n=40):
    """Z축으로 돌린 것. prof는 (반지름, Z)"""
    o = lathe([(a * .01, b * .01) for a, b in prof], (0, 0, 0), M(m), n); o.data.transform(Matrix.Translation(P(*c)) @ Matrix.Rotation(pi / 2, 4, 'X')); return fix(o)
def Uv(x0, y0, w, h): return (x0 / 1024, 1 - (y0 + h) / 512, (x0 + w) / 1024, 1 - y0 / 512)
def St(w, h, c, side, uv, tilt=0, nu=2, bend=0):
    """옆에 붙인 스티커. side 1이 오른쪽. 글씨가 바로 읽히게 놓음"""
    o = card(w * .01, h * .01, (0, 0, 0), M('st'), (0, 0, 0), uv, nu=nu, nv=2); o.data.transform(Matrix.Translation(P(*c)) @ Matrix.Rotation(pi / 2 * (-1 if side > 0 else 1), 4, 'Z') @ Matrix.Rotation(tilt, 4, 'Y')); return o


def gun():
    with rec() as r:
        # 몸통. 옆에서 보면 뒤가 처지고 앞이 쭉 뻗음. 오른손 손바닥이 (0, 0, 0)
        hull(sm([(-15.0, 0, 6.6, 3.4, 4.4, 1.2), (-14.2, 0, 6.8, 4.6, 6.0, 1.7), (-11, 0, 7.1, 5.3, 7.2, 2.0), (-4, 0, 7.2, 5.5, 7.4, 2.0), (4, 0, 7.2, 5.5, 7.0, 2.0), (12, 0, 7.6, 5.4, 6.2, 2.0), (18, 0, 8.0, 5.0, 5.4, 2.0), (20.5, 0, 8.2, 4.5, 4.6, 2.0), (21.2, 0, 8.3, 4.0, 4.0, 1.9)]), 'nv')
        # 가운데 이음선이랑 옆 파인 줄
        for s in (-1, 1):
            [Ex([(a, 0), (a + 1.0, 0), (a + 2.2, 2.0), (a + 1.2, 2.0)][::1], s * 2.60 - .06, .12, 'bk', 'x', .02) if False else B(s * 2.66, s * 2.80, 5.0, 7.2, -12.4 + i * .95, -11.95 + i * .95, 'bk', .03, rot=(0, 0, 0)) for i in range(5)]
            o = hull([(-8.2, s * 2.52, 7.2, .50, 4.5, .22), (13.2, s * 2.52, 7.55, .50, 4.0, .22)], 'wh', 4)
        St(17.4, 4.05, (2.785, 7.38, 2.6), 1, Uv(0, 0, 640, 150)); St(17.4, 4.05, (-2.79, 7.38, 2.6), -1, Uv(0, 0, 640, 150))
        for z, y in ((-13.0, 8.6), (-9.6, 4.4), (-9.4, 10.0), (14.9, 9.2), (14.9, 6.1), (19.3, 8.3)): screw(2.62 if abs(z) < 14 else 2.42, y, z, 'x', 1, .26); Cy(.34, .10, (-2.60 if abs(z) < 14 else -2.40, y, z), 'nv', 'x', 16, .03)
        # 손잡이. 뒤로 살짝 기욺. 손가락 홈, 고무 무늬
        hull(sm([(-1, 0, 0, 1, 1, .3)], 1), 'nv') if False else None
        L_ = []
        for y, z, w, d in ((4.6, .9, 3.2, 5.6), (3.2, .55, 3.05, 4.9), (1.6, .2, 3.1, 4.5), (0, -.15, 3.2, 4.45), (-1.6, -.5, 3.2, 4.5), (-3.2, -.9, 3.25, 4.6), (-4.6, -1.25, 3.4, 4.9), (-5.3, -1.45, 3.5, 5.1), (-5.6, -1.5, 3.2, 4.8)): q = []; [q.append((sx * (w / 2 - rr_) + cos(a0 + i / 7 * pi / 2) * rr_, y, z + sz * (d / 2 - rr_) + sin(a0 + i / 7 * pi / 2) * rr_)) for rr_ in (1.35,) for sx, sz, a0 in ((1, 1, 0), (-1, 1, pi / 2), (-1, -1, pi), (1, -1, 1.5 * pi)) for i in range(8)]; L_.append(q)
        Lf(L_, 'nv'); [B(s * 1.50, s * 1.66, -3.9 + i * .62, -3.55 + i * .62, -2.2 - (3.9 - i * .62) * .22 + .0, 1.2 - (3.9 - i * .62) * .22, 'ru', .05) for s in (-1, 1) for i in range(11)]
        # 방아쇠 울
        Tb([(0, 3.9, 3.4), (0, 1.2, 3.9), (0, -.6, 4.5), (0, -.9, 5.6), (0, .4, 6.6), (0, 2.6, 7.0), (0, 4.4, 7.0)], .42, 'nv', 12, 3)
        # 물통 받침 띠 둘. 물통은 따로(dlk)
        for z in (-7.5, 7.5): Lz([(5.02, z - .9), (5.30, z - .8), (5.36, z), (5.30, z + .8), (5.02, z + .9)], (0, 15.1, 0), 'nv', 56); B(-1.5, 1.5, 9.6, 10.7, z - .85, z + .85, 'nv', .2); Cy(.3, .2, (0, 20.45, z), 'sv', 'y', 12)
        # 뒤쪽 물 뚜껑. 돌려 여는 홈
        Lz([(0, -14.9), (1.9, -14.9), (2.30, -14.6), (2.36, -13.0), (2.0, -12.8), (0, -12.8)], (0, 15.1, 0), 'wh', 40); [B(-.12 + cos(a) * 2.36, .12 + cos(a) * 2.36, 15.1 + sin(a) * 2.36 - .12, 15.1 + sin(a) * 2.36 + .12, -14.5, -13.1, 'wh', .05, rot=(0, -a, 0)) for a in [i / 20 * TAU for i in range(20)]]; B(-1.3, 1.3, 14.85, 15.35, -15.15, -14.8, 'wh', .1)
        # 물통에서 총으로 내려오는 목
        Lz([(1.7, 10.6), (1.9, 11.0), (1.9, 12.2), (1.5, 12.6)], (0, 15.1, 0), 'wh', 32); Tb([(0, 15.1, 12.2), (0, 14.9, 14.2), (0, 13.2, 15.6), (0, 10.4, 15.9)], .75, 'wh', 14, 3)
        # 앞 물방울 통(dlo) 깃이랑 꼭지
        Cy(1.5, .7, (0, 11.0, 19.0), 'or', 'y', 28, .1); Cy(1.0, 1.2, (0, 10.6, 19.0), 'nv', 'y', 24); Cy(.5, .6, (0, 17.0, 19.0), 'or', 'y', 16, .1)
        # 총열. 갈수록 가늘고 끝은 주황
        Lz([(2.10, 20.6), (2.25, 21.2), (2.25, 22.4), (1.95, 22.8), (1.80, 30), (1.66, 38.8)], (0, 8.3, 0), 'nv', 36); [Lz([(1.9, z), (2.06, z + .12), (2.06, z + .5), (1.88, z + .62)], (0, 8.3, 0), 'nv', 36) for z in (24.5, 27.5, 30.5)]
        Lz([(1.5, 38.6), (1.95, 38.8), (2.0, 39.4), (1.82, 40.2), (1.60, 42.4), (1.28, 42.9), (.55, 43.0), (.45, 42.2), (0, 42.0)], (0, 8.3, 0), 'or', 36); [B(-.10 + cos(a) * 1.92, .10 + cos(a) * 1.92, 8.3 + sin(a) * 1.92 - .1, 8.3 + sin(a) * 1.92 + .1, 38.9, 40.0, 'or', .04, rot=(0, -a, 0)) for a in [i / 14 * TAU for i in range(14)]]; Cy(.24, .1, (0, 8.3, 42.35), 'bk', 'z', 14, 0)
        # 가늠쇠
        B(-.18, .18, 9.9, 11.0, 36.4, 37.8, 'or', .08); 
        # 펌프 대. 은빛 관이랑 앞뒤 받침. 애 왼팔이 닿게 몸통 바로 밑에 둠
        Cy(.62, 16.6, (0, 1.2, 16.2), 'ch', 'z', 24, .05); hull([(23.4, 0, 4.3, 1.5, 9.2, .7), (23.7, 0, 4.3, 1.8, 9.6, .85), (24.6, 0, 4.3, 1.8, 9.6, .85), (24.9, 0, 4.3, 1.5, 9.2, .7)], 'nv'); Lz([(0, 24.8), (.85, 24.8), (.95, 25.1), (.8, 25.6), (0, 25.7)], (0, 1.2, 0), 'nv', 24); hull([(7.2, 0, 2.6, 1.8, 4.6, .8), (7.4, 0, 2.6, 2.1, 4.9, .95), (8.3, 0, 2.6, 2.1, 4.9, .95), (8.5, 0, 2.6, 1.8, 4.6, .8)], 'nv')
        # 멜빵 고리
        for z, y in ((-14.6, 9.9), (35.2, 10.5)): Tb([(0, y + .75 * sin(a), z + .75 * cos(a)) for a in [i / 14 * TAU for i in range(15)]], .14, 'sv', 8)
    part('dlg', r.o, (0, 0, 0))
    with rec() as r:      # 펌프 손잡이. 제자리는 앞으로 민 것(Z 18.9), 6센티 당김
        Lz([(.72, -4.0), (1.6, -4.0), (1.92, -3.7), (2.0, -3.1)] + [q for i in range(4) for q in ((2.08, -2.8 + i * 1.5), (2.08, -2.0 + i * 1.5), (1.76, -1.8 + i * 1.5), (1.76, -1.5 + i * 1.5))] + [(2.02, 3.3), (1.92, 3.7), (1.6, 4.0), (.72, 4.0)], (0, 1.2, 18.9), 'wh', 44)
    part('dlp', r.o, P(0, 1.2, 18.9), P(18, 0, 0))
    with rec() as r:
        L_ = []
        for y, z, t in ((3.9, 4.9, 1.1), (2.8, 5.0, 1.0), (1.7, 4.75, .9), (.7, 4.6, .9), (-.1, 5.0, .8)): L_.append([(x, y, z + dz) for x, dz in ((.55, -.1), (.55, t), (-.55, t), (-.55, -.1))])
        Lf(L_, 'or')
    part('dlt', r.o, P(0, 3.9, 5.2), P(18, 0, 0))
    with rec() as r:      # 물통. 두께 없는 겉껍데기 하나
        Lz([(0, -12.3), (1.9, -12.2), (3.3, -11.7), (4.3, -10.7), (4.85, -9.4), (5.0, -8.0), (5.0, 8.0), (4.85, 9.2), (4.3, 10.3), (3.2, 11.0), (1.8, 11.3), (0, 11.35)], (0, 15.1, 0), 'or', 56)
    part('dlk', r.o, P(0, 15.1, 0), P(36, 0, 0))
    with rec() as r: q = Lz([(3.0 * sin(a), 14.0 * 0 + 3.0 * -cos(a)) for a in [i / 20 * pi for i in range(21)]], (0, 14.0, 19.0), 'or', 36)
    part('dlo', r.o, P(0, 14.0, 19.0), P(36, 0, 0))


def sword():
    with rec() as r:
        # 손잡이. 여덟 모난 빨강에 까만 고무 띠
        def okt(w, h, z): return [(w / 2 * a, h / 2 * b, z) for a, b in ((1, .42), (.42, 1), (-.42, 1), (-1, .42), (-1, -.42), (-.42, -1), (.42, -1), (1, -.42))]
        o = Lf([okt(w, h, z) for z, w, h in ((-11.5, 2.7, 2.4), (-11.2, 3.1, 2.8), (-9, 3.1, 2.8), (-4, 3.3, 3.0), (1, 3.3, 3.0), (5.0, 3.1, 2.8), (6.2, 3.5, 3.1), (7.2, 3.9, 3.3))], 'rd'); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.bevel(bm, geom=[e for e in bm.edges if e.calc_face_angle(0) > .4], offset=.0012, segments=2, profile=.5, affect='EDGES'); bm.to_mesh(o.data); bm.free()
        for i in range(7): z = -8.6 + i * 1.75; w = 3.22 + .12 * sin((z + 9) / 14 * pi); Lf([okt(w + a, w - .3 + a, z + b) for a, b in ((-.1, -.42), (.16, -.34), (.16, .34), (-.1, .42))], 'ru')
        # 끝 둥근 알이랑 소리 구멍
        Lz([(0, -14.9), (1.0, -14.7), (1.75, -14.0), (2.0, -13.0), (1.8, -12.1), (1.35, -11.5), (0, -11.3)], (0, 0, 0), 'go', 28); [Cy(.16, .1, (cos(a) * q, sin(a) * q, -14.92 + q * .18), 'bk', 'z', 8, 0) for q, n in ((0, 1), (.5, 6), (.95, 10)) for a in [i / n * TAU for i in range(n)]]
        # 단추. 엄지 자리
        Cy(.72, .5, (0, 1.72, 4.3), 'go', 'y', 24, .06); Cy(.52, .5, (0, 1.95, 4.3), 'yl', 'y', 20, .12)
        # 날개. 불꽃 모양 금빛 코등이
        fl = [(1.6, 6.6), (3.4, 6.4), (5.2, 5.5), (6.6, 4.2), (8.2, 3.9), (7.3, 5.4), (8.9, 5.8), (7.9, 7.0), (9.2, 8.2), (7.0, 8.5), (5.2, 9.0), (3.2, 9.4), (1.6, 9.6)]
        poly = fl + [(-x, z) for x, z in fl[::-1]]; Ex([(x, z) for x, z in poly], -.75, 1.5, 'go', 'y', .22); Ex([(x * .80, 8.0 + (z - 8.0) * .62) for x, z in poly], -.95, 1.9, 'rd', 'y', .12)
        for s in (-1, 1): Cy(1.62, .5, (0, s * 1.05, 8.0), 'go', 'y', 32, .12); o = obj('mun', [P(0, s * 1.33, 8.0)] + [P(cos(a) * 1.36, s * 1.33, 8.0 + sin(a) * 1.36) for a in [k / 32 * TAU for k in range(32)]], [(0, k + 1, (k + 1) % 32 + 1) for k in range(32)], M('sg')); l = o.data.uv_layers.new(name='lab'); u0 = Uv(584, 164, 112, 112); [setattr(l.data[li], 'uv', (lambda v: (u0[0] + (.5 + v.x / .0272 * s) * (u0[2] - u0[0]), u0[1] + (.5 + (v.y + .080) / .0272) * (u0[3] - u0[1])))(o.data.vertices[o.data.loops[li].vertex_index].co)) for li in range(len(o.data.loops))]; [o.data.flip_normals() for _ in range(1) if o.data.polygons[0].normal.z * s < 0]
        # 날이 나오는 목
        Lf([[(a * 2.35, b * 1.15, z) for a, b in ((1, 0), (.55, 1), (-.55, 1), (-1, 0), (-.55, -1), (.55, -1))] for z in (9.3, 9.6, 11.0, 11.3)], 'ch')
        St(6.2, 1.39, (1.72, 0, -2.6), 1, Uv(240, 160, 330, 74)) if False else None
    part('dls', r.o, (0, 0, 0), P(0, -40, 0))
    # 날 세 토막. 여섯 모. 얇은 겉껍데기만. 토막마다 원점은 밑동
    def nal(w, t, ln, tip=False):
        h = lambda k, z: [(a * w / 2 * k, b * t / 2 * k, z) for a, b in ((1, 0), (.52, 1), (-.52, 1), (-1, 0), (-.52, -1), (.52, -1))]
        L_ = [h(1.04, 0), h(1.04, .5), h(1, .7)] + [h(1, .7 + (ln - .7) * i / 8) for i in range(1, 8)]; L_ += [h(.985, ln - 4.2), h(.86, ln - 2.6), h(.55, ln - 1.0), h(.12, ln)] if tip else [h(1, ln - .5), h(.94, ln)]; L_ = L_[:-4 if tip else -2] + L_[-4 if tip else -2:]
        return Lf(L_, 'wh', False, True)
    for i, (w, t, ln, tip) in enumerate(((4.1, 1.9, 22.5, False), (3.55, 1.6, 21.5, False), (3.0, 1.3, 20.5, True))):
        with rec() as r: nal(w, t, ln, tip)
        part('dl%d' % i, r.o, (0, 0, 0), P(8 + i * 7, -40, 0))


def plane():
    D = P(0, 0, -95)
    with rec() as r:
        # 몸. 옆이 물고기처럼 날렵한 판. Z 0이 무게 가운데
        hull(sm([(24.5, 0, .3, 1.5, 2.2, .7), (23, 0, .4, 1.9, 3.4, .9), (18, 0, .6, 2.2, 5.0, 1.0), (10, 0, .6, 2.3, 5.8, 1.0), (0, 0, .5, 2.3, 5.8, 1.0), (-10, 0, .8, 2.2, 4.6, 1.0), (-22, 0, 1.3, 2.0, 3.3, .9), (-34, 0, 1.7, 1.7, 2.6, .8), (-38.5, 0, 1.9, 1.5, 2.2, .7)], 12), 'fo')
        # 조종석. 봉긋한 등
        hull(sm([(15.5, 0, 2.6, 1.0, 1.2, .5), (13, 0, 3.0, 1.5, 2.8, .7), (8.5, 0, 3.4, 1.7, 3.6, .8), (4.5, 0, 3.2, 1.6, 3.2, .8), (1, 0, 2.7, 1.2, 1.8, .6)]), 'fo')
        # 빨강 고무 코
        Lf([[(x * k * .98, .3 + y * k * 1.0, z) for x, y in [(cos(a) * 1.02, sin(a) * 1.5) for a in [i / 24 * TAU for i in range(24)]]] for z, k in ((22.6, 1.0), (23.2, 1.05), (24.6, .98), (26.0, .78), (26.9, .48), (27.2, .12))], 'rd')
        # 날개. 5도 들림, 끝은 둥글고 빨강 띠
        def wing(s):
            n, k = 30, 12; L_ = []
            for i in range(n + 1):
                u = i / n; x = .9 + 39.1 * u; e = max(0, (u - .90) / .10); ch = (15 - 4 * u) * (1 - .62 * (1 - math.sqrt(max(0, 1 - e * e)))) if e < 1 else (15 - 4 * u) * .30; z0 = 6.8 - 2.2 * u - (15 - 4 * u - ch) * .42; y = 1.9 + (x - .9) * math.tan(math.radians(5)); th = 1.05 - .45 * u; th *= (1 if e < .85 else .6)
                top = [(0, 0), (.02, .32), (.07, .62), (.16, .90), (.30, 1.0), (.48, .90), (.66, .66), (.84, .34), (1, .10)]; bot = [(1, -.08), (.75, -.10), (.45, -.16), (.2, -.24), (.06, -.22)]; L_.append([(s * x, y + b * th, z0 - a * ch) for a, b in top + bot])
            return Lf(L_, 'fo', True, True)
        [wing(s) for s in (-1, 1)]; B(-1.0, 1.0, 1.75, 2.95, -7.8, 6.6, 'fo', .25)
        # 꼬리 날개(선 것)
        fp = [(-28.5, 2.9), (-31.5, 8.2), (-33.5, 12.2), (-34.6, 13.6), (-36.6, 14.0), (-39.2, 13.6), (-39.6, 11), (-38.6, 2.6)]; Ex([(y, z) for z, y in fp], -.35, .7, 'fo', 'x', .22)
        # 꼬리 가로 날개 앞쪽(안 움직이는 데)
        Ex([(1.0, -28.2), (6, -29.0), (12.2, -30.4), (13.8, -31.5), (14.0, -32.9), (-14.0, -32.9), (-13.8, -31.5), (-12.2, -30.4), (-6, -29.0), (-1.0, -28.2)], 1.9, .65, 'fo', 'y', .2)
        # 손 탄 자국. 테이프 한 토막
        B(-.1, .1, 0, .1, 0, .1, 'fo', 0)
    def uv(o):
        if not any(m and m.name == 'dl_fo' for m in o.data.materials): return
        l = o.data.uv_layers.get('lab') or o.data.uv_layers.new(name='lab')
        for p in o.data.polygons:
            n = (-p.normal.x, p.normal.z, -p.normal.y); c = p.center * 100; c = (-c.x, c.z, -c.y)
            for li in p.loop_indices:
                v = o.data.vertices[o.data.loops[li].vertex_index].co * 100; x, y, z = -v.x, v.z, -v.y; q = (2390, 540)
                if abs(n[0]) > .55: q = ((z + 40) * 30, 540 - (y + 3) * 30) if n[0] > 0 else (2040 - (z + 40) * 30, 1090 - (y + 3) * 30)
                elif n[1] > .5 and abs(c[0]) > 1.3 and c[2] > -12: q = (1200 + x * 30, 1100 + (8 - z) * 30)
                l.data[li].uv = (q[0] / 2400, 1 - q[1] / 1640)
    [uv(o) for o in r.o]; part('dlb', r.o, (0, 0, 0), D)
    with rec() as r: Ex([(13.9, -33.0), (13.6, -36.0), (12.4, -36.8), (-12.4, -36.8), (-13.6, -36.0), (-13.9, -33.0)], 1.95, .5, 'fo', 'y', .18)
    [uv(o) for o in r.o]
    part('dle', r.o, P(0, 2.2, -33.0), D + P(0, 14, 0))


def dlx(): gun(); sword(); plane()


def look(obs, path):
    of = {n: [q for q in obs if q.vertex_groups.get('part_' + n)] for n in PARTS}; d = path[:-4]; only = os.environ.get('ONLY', '').split(',') if os.environ.get('ONLY') else None
    cl = bpy.data.materials.new('clear'); cl.use_nodes = True; b = cl.node_tree.nodes['Principled BSDF']; b.inputs['Base Color'].default_value = (1, .45, .16, 1); b.inputs['Transmission Weight'].default_value = 1; b.inputs['Roughness'].default_value = .08; b.inputs['IOR'].default_value = 1.05
    for n in ('dlk', 'dlo', 'dl0', 'dl1', 'dl2'): [(q.data.materials.clear(), q.data.materials.append(cl)) for q in of[n]]
    G_ = obj('g', [(-3, -3, 0), (3, -3, 0), (3, 3, 0), (-3, 3, 0)], [(0, 1, 2, 3)], concrete('gc', '#b9b0a0', '#8f8678'))
    def shot(k, ps, cam, lk, fov, res=(1200, 760), up=.12):
        if only and k not in only: return
        for n in PARTS:
            for q in of[n]: q.hide_render = n not in ps; q.matrix_world = Matrix.Translation((0, 0, up)) @ Matrix.Translation(P(0, 0, {'dl0': 10.6, 'dl1': 32.2, 'dl2': 52.8}.get(n, 0))) @ Matrix.Translation(-PARTS[n][1])
        preview('%s_%s.png' % (d, k), cam, lk, fov, res, 40, power=2.6)
    gu = ('dlg', 'dlp', 'dlt', 'dlk', 'dlo'); sw = ('dls', 'dl0', 'dl1', 'dl2'); pl = ('dlb', 'dle')
    shot('gun1', gu, (-.75, -.62, .42), (0, -.13, .20), 32); shot('gun2', gu, (.72, .18, .40), (0, -.13, .20), 38); shot('sw1', sw, (-.45, -.55, .62), (0, -.26, .12), 46); shot('sw2', ('dls',), (-.18, -.22, .30), (0, -.0, .12), 36); shot('pl1', pl, (-.85, -.85, .75), (0, .03, .13), 40); shot('pl2', pl, (.75, .85, .55), (0, .05, .13), 40); shot('pl3', pl, (-.8, -.05, .22), (0, .05, .14), 42)


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH' and any(g.name.startswith('part_') for g in q.vertex_groups)]
    for q in [q for q in bpy.data.objects if q.type == 'MESH' and q not in obs]: bpy.data.objects.remove(q)
    for n in PARTS: q = [o for o in obs if o.vertex_groups.get('part_' + n)]; c = [(v.co - PARTS[n][1]) * 100 for o in q for v in o.data.vertices]; c = [(-v.x, v.z, -v.y) for v in c]; print('[deul]', n, 'tris', sum(len(p.vertices) - 2 for o in q for p in o.data.polygons), 'min', [round(min(v[i] for v in c), 2) for i in range(3)], 'max', [round(max(v[i] for v in c), 2) for i in range(3)])
    if prev: [soft(o, 38) for o in obs]; look(obs, A[-1])
    else: o = join(what, obs); soft(o, 38); bake(o, what, 2048, 14, floor=False); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
