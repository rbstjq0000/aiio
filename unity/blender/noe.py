# 얼음땡 놀이터. 2002년 주공아파트 놀이터 사진 보고 새로 만든 것. 기구마다 자기 가운데가 (0, 0)
# neG 흙바닥, neS 두 줄 미끄럼틀, neJ 층층 정글짐, neM 뺑뺑이(도는 데는 dol), neC 철봉 셋, neE 시소 하나, neW 그네 틀, neT 반쯤 묻은 타이어, neN 긴 의자, neB 둘레(턱, 빨간 울타리, 팻말, 쓰레기통), neH 회양목이랑 풀, neD 놓고 간 것들
# neK 구름사다리(끝 사다리는 살 셋만 있고 위가 트임), neL 봉 넷(가운데 둘은 나무)
# neP 동 앞 살림, 현수막, neQ 동 앞 화단. 둘 다 danji.py에서 골라 옴
# 미리 보기: PV=폴더 ./run.sh noe.py neS ...   뽑기: ./run.sh noe.py neS ...   바닥 줄 그림은 labels23.py
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from danji import *
from nol import PT
R = random.Random(31); 
# 놀이터 네 끝(블렌더 x = -유니티 x, y = -유니티 z). 2027-01-02에 동쪽으로 5미터, 북쪽으로 2미터 넓힘. 흙바닥은 그보다 1.58씩 더 나감. labels23.py의 숫자랑 같아야 함
X0, X1, Y0, Y1 = -14.12, 9.12, -9.62, 7.62; GX0, GX1, GY0, GY1 = X0 - 1.58, X1 + 1.58, Y0 - 1.58, Y1 + 1.58; JX_, JY_ = -10.4, -1.6      # 정글짐 자리


def dirt():
    g = Graph('noe'); x, y, z = g.xyz(); big = g.noise(.28, 5, .6); mid = g.noise(2.6, 6, .68); fine = g.noise(110, 4, .8); lump = g.noise(11, 5, .62, warp=.3)
    im, _ = g.image('noe.png', g.vec((x - GX0) / (GX1 - GX0), (y - GY0) / (GY1 - GY0), 0), data=True); ln, pit, gr = g.xyz(im)
    # 마사토. 밟혀서 허옇게 다져진 데랑 누런 데
    col = g.mix('#c2ad8c', '#a68d6a', g.step(big, .38, .64)); col = g.mix(col, '#d5c7aa', g.step(mid, .48, .72) * .6); col = g.mix(col, '#8d7049', g.step(fine, .55, .74) * .34)
    peb = g.step(g.cell(30), .15, .09) * g.step(g.noise(1.7, 3), .46, .58); p2 = g.step(g.cell(9), .10, .07) * g.step(g.noise(1.1, 3, v=g.sc((1, 1, 1), off=(4, 2, 0))), .52, .6); col = g.mix(col, '#8c8476', peb * .7); col = g.mix(col, '#9d9484', p2 * .85)
    # 모래 깔린 데. 발자국으로 울퉁불퉁
    wob = (g.noise(.55, 6, .62) - .5) * .62; sx = (x + .6) / 4.35; sy = (y + 1.2) / 3.15; sand = g.step((sx ** 2) ** 1.6 + (sy ** 2) ** 1.6 + wob, 1.10, .82); tx = (x - JX_) / 3.0; ty = (y - JY_) / 3.0; sand = g.mx(sand, g.step((tx ** 2) ** 1.5 + (ty ** 2) ** 1.5 + wob, 1.10, .82)); foot = g.cell(2.7, v=g.warp(.22, 4)); dent = g.step(foot, .40, .06) * g.step(g.noise(1.2, 3), .40, .62)
    sc = g.mix('#d8c8a2', '#c4b086', g.step(mid, .35, .7)); sc = g.mix(sc, '#b49a6c', dent * .30); sc = g.mix(sc, '#f0e2c0', g.step(fine, .58, .74) * .4); col = g.mix(col, sc, sand * .92)
    # 파인 데는 속흙이 나와서 진함
    ed = g.sat(pit + (mid - .5) * .35 * g.step(pit, .05, .3)); col = g.mix(col, '#7d5f3e', g.step(ed, .25, .85) * .72); col = g.mix(col, '#5f4830', g.step(ed, .72, .98) * .45)
    crk = g.cracks(1.5, .010, .58, .68, .4, 4) * (1 - sand); col = g.mix(col, '#7c6240', crk * .5)
    l2 = ln * g.step(g.noise(30, 4, .7), .28, .5); col = g.mix(col, '#7a5c3a', l2 * .85)
    far = g.mx(g.step(g.math('ABSOLUTE', x - (X0 + X1) / 2), (X1 - X0) / 2 + .03, (X1 - X0) / 2 + .18), g.step(g.math('ABSOLUTE', y - (Y0 + Y1) / 2), (Y1 - Y0) / 2 + .03, (Y1 - Y0) / 2 + .18)); so = g.mix('#6b5438', '#8c7350', mid); so = g.mix(so, '#6f8440', g.step(g.noise(1.3, 6, .7), .42, .58) * .7); col = g.mix(col, so, far)
    lf = g.step(g.cell(4.2, v=g.warp(.3, 2)), .075, .06) * g.step(g.noise(.7, 4), .46, .60); col = g.mix(col, g.mix('#8f9a48', '#b08a48', g.noise(3, 3)), lf * .75); col = g.mix(col, g.mix('#5f7a34', '#86a04a', g.noise(20, 4)), gr * .85)
    h = lump * .55 + mid * .6 + fine * .16 + peb * .5 + p2 * .9 - ed * 1.3 - l2 * .8 - crk * .5 + sand * (lump * .8 - dent * 1.2) + gr * .7
    return g.done(col, .93 + fine * .05, 0, h, .030, 0)


def tread(name, c):
    """미끄럼 막는 무늬 쇠판. 밟는 데는 칠이 벗겨짐"""
    g = Graph(name); x, y, z = g.xyz(); k = 118; a = g.math('SINE', (x + y) * k); b = g.math('SINE', (x - y) * k); s = g.math('SINE', (x + y) * k * .5) * g.math('SINE', (x - y) * k * .5); pt = g.step(g.mx(a * g.step(s, 0, .1), b * g.step(s, 0, -.1)), .55, .85)
    mid = g.noise(5, 6, .7); r = g.math('SQRT', x * x + y * y); w = g.sat(g.step(mid, .44, .62) * .8 + pt * g.step(mid, .36, .54) * .7 + g.step(r, .98, 1.08) * .6); col = g.mix(c, g.mix(c, '#ffffff', .3), g.step(g.noise(2.4, 4), .4, .7) * .5); col = g.mix(col, '#9ba09f', w); rs = g.step(g.noise(7, 7, .72), .60, .68); col = g.mix(col, '#7a4422', rs * .75); col = g.mix(col, '#4a3a28', g.step(g.noise(3.4, 6, .7), .56, .74) * .4)
    return g.done(col, g.mix(.42, .30, w) + rs * .4, w * .85 * (1 - rs), pt * .8, .0035, .004)


def hoop(a, b, h, r, m, k=9):
    """거꾸로 된 U자 손잡이"""
    a, b = Vector(a), Vector(b); u = (b - a) / 2; q = [a] + [a + u - u * math.cos(t / k * pi) + Vector((0, 0, h - u.length + u.length * math.sin(t / k * pi))) for t in range(k + 1)] + [b]; pipe(q, r, m)


def neS():
    gr, ye, st_, sl = PT('ng', '#2f5a48', 3), PT('nb', '#8a5a34', 5, 1.5), steel('nst', '#a8adae', .35, 4), steel('nsl', '#c3c8ca', .10, 9); T = 1.86
    # 오르는 사다리는 -y, 내려오는 데는 +y
    for s in (-1, 1): pipe([(s * .31, -2.0, -.06), (s * .31, -1.22, T)], .026, ye)
    for i in range(8): t = (i + .6) / 8.2; pipe([(-.31, -2.0 + .78 * t, T * t), (.31, -2.0 + .78 * t, T * t)], .017, ye)
    box((1.16, .66, .035), (0, -.90, T - .02), tread('ntr', '#2f5a48'), bev=.004); [pipe([(s * .56, -1.22, T - .04), (s * .56, -.58, T - .04)], .024, gr) for s in (-1, 1)]; [pipe([(-.56, y, T - .04), (.56, y, T - .04)], .024, gr) for y in (-1.22, -.58)]
    pipe([(0, -.90, -.1), (0, -.90, T - .05)], .062, gr, 18); [pipe([(0, -.90, .42), (math.cos(a) * .48, -.90 + math.sin(a) * .48, .0)], .024, gr) for a in (.8, 2.36, 3.93, 5.5)]; [pipe([(0, -.90, T - .42), (s * .5, -.90 + t * .26, T - .05)], .018, gr) for s in (-1, 1) for t in (-1, 1)]; cyl(.10, .012, (0, -.90, .02), gr)
    for s in (-1, 1): hoop((s * .56, -1.20, T - .04), (s * .56, -.88, T - .04), .72, .019, gr); hoop((s * .56, -.80, T - .04), (s * .56, -.52, T - .04), .66, .019, gr)
    hoop((-.09, -.62, T - .04), (.09, -.62, T - .04), .60, .017, gr)
    # 쇠판 두 줄. 끝이 살짝 들림
    def top(v): y = -.58 + v * 2.62; q = max(0, min(1, v)); return y, T - .03 - (T - .24) * (q * 1.06 - .06 * (1 - math.cos(q * pi)) / 2 if q < .86 else .8573 + .1427 * math.sin((q - .86) / .14 * pi / 2) * 1.0)
    for c in (-.275, .275):
        def f(u, v, c=c):
            y, z = top(v); a = (u - .5) * 2; k = abs(a); x = c + a * .245; up = 0 if k < .74 else (k - .74) / .26 * .135; return Vector((x if k < .74 else c + math.copysign(.181 + (k - .74) * .10, a), y, z + up))
        sheet(f, 28, 60, sl, .004)
        for s in (-1, 1): pipe([f(.5 + s * .5, i / 24) + Vector((s * .008, 0, .002)) for i in range(25)], .012, st_, 8)
        for v in (.12, .30, .48, .66, .84): y, z = top(v); box((.42, .035, .03), (c, y, z - .022), st_, bev=.004)
    for v in (.42, .80):
        y, z = top(v); pipe([(-.44, y, z - .05), (.44, y, z - .05)], .02, gr); [pipe([(s * .30, y, -.08), (s * .30, y, z - .05)], .024, gr) for s in (-1, 1)]
    y, z = top(1); [box((.12, .10, .24), (s * .30, y - .10, .09), con(), bev=.012) for s in (-1, 1)]


def neJ():
    C, Z = .48, .45; cs = [PT('jg0', '#3a7f58', 14, 1.5), PT('jy0', '#dcae34', 13, 1.5), PT('jb0', '#4f9cb8', 11, 1.4), PT('jr0', '#c4513e', 12, 1.4)]; r = .0165; kn = steel('jk', '#8f9592', 1.0, 2)
    def tier(n, z0, layers, m):
        e = n * C / 2; P = [-e + i * C for i in range(n + 1)]; top = z0 + layers * Z
        for a in P:
            for b in P: pipe([(a, b, z0 - (.08 if z0 == 0 else 0)), (a, b, top)], r + .0015, m[0], 10); ball(.026, (a, b, top), kn, sub=2)
        for k in range(1, layers + 1):
            q = m[1] if k == layers else m[0]
            for a in P: pipe([(a, -e, z0 + k * Z), (a, e, z0 + k * Z)], r, q, 10); pipe([(-e, a, z0 + k * Z), (e, a, z0 + k * Z)], r, q, 10)
        if z0 == 0:
            for a in P: pipe([(a, -e, .05), (a, e, .05)], r, m[0], 10); pipe([(-e, a, .05), (e, a, .05)], r, m[0], 10)
        return top
    z = tier(7, 0, 2, (cs[0], cs[1])); z = tier(5, z, 2, (cs[2], cs[2])); z = tier(3, z, 1, (cs[0], cs[1])); z = tier(1, z, 1, (cs[2], cs[3])); e = C / 2; [pipe([(sx * e, sy * e, z), (0, 0, z + .34)], r, cs[3], 10) for sx in (-1, 1) for sy in (-1, 1)]; ball(.035, (0, 0, z + .35), cs[3])


def neM():
    """뺑뺑이. 판이랑 기둥이 같이 돌고 밑동만 박혀 있음"""
    cyl(.30, .10, (0, 0, .02), con(), n=36); cyl(.085, .24, (0, 0, .14), steel('mst', '#85898a', 1, 3))
    g = PT('mg', '#2f7d5c', 21, 1.4); bl, ye, rd = PT('mb', '#3a6ea8', 22, 1.6), PT('my', '#d9a834', 23, 1.6), PT('mr', '#b8483a', 24, 1.6); st_ = steel('ms', '#a4a9a8', .5, 5); r = 1.10
    with rec() as q:
        lathe([(0, .335), (.4, .335), (r - .02, .335)], (0, 0, 0), tread('mtr', '#3b8c68'), 72); lathe([(r - .02, .335), (r, .334), (r + .018, .322), (r + .022, .30), (r + .016, .272), (r - .01, .262), (r - .06, .268), (.9, .285), (.12, .24), (0, .24)], (0, 0, 0), g, 72)
        for i in range(6): a = i / 6 * TAU + .3; box((.94, .03, .05), (math.cos(a) * .55, math.sin(a) * .55, .262), g, (0, 0, a), bev=.004)
        cyl(.072, .86, (0, 0, .75), g, n=28); cyl(.088, .05, (0, 0, 1.19), rd, n=28); cyl(.10, .03, (0, 0, 1.06), g, n=28)
        for i in range(6):
            a = i / 6 * TAU; d = Vector((math.cos(a), math.sin(a), 0)); m = (bl, ye, rd)[i % 3]; k = [d * .98 + Vector((0, 0, .335))] + [d * (.98 - .11 * (1 - math.cos(t / 6 * pi / 2))) + Vector((0, 0, .93 + .11 * math.sin(t / 6 * pi / 2))) for t in range(7)] + [d * .08 + Vector((0, 0, 1.075))]
            pipe(k, .0185, m, 14); cyl(.042, .012, d * .98 + Vector((0, 0, .342)), g, n=18); [cyl(.007, .012, d * .98 + Vector((math.cos(b) * .031, math.sin(b) * .031, .35)), st_, n=8) for b in (.7, 2.3, 3.9, 5.5)]
    part('dol', q.o, (0, 0, 0))


def neC():
    """철봉 셋. 손 닿는 데는 반질반질하고 기둥은 칠이 까짐"""
    ps = (-2.1, -.7, .7, 2.1); hs = (1.62, 1.28, .96); m = [PT('cb', '#3d6fa6', 31, 1.6), PT('cy', '#d8a93a', 32, 1.6)]; b = steel('cs', '#c2c7c8', .25, 6); cn = con()
    for i, y in enumerate(ps):
        h = max(hs[max(0, i - 1)], hs[min(2, i)]) + .06; pipe([(0, y, -.1), (0, y, h)], .036, m[i % 2], 18); ball((.040, .040, .024), (0, y, h), m[i % 2]); lathe([(0, .035), (.10, .032), (.14, .01), (.15, -.04)], (0, y, 0), cn, 24, wob=.12, seed=i)
    for i, h in enumerate(hs): pipe([(0, ps[i], h), (0, ps[i + 1], h)], .0165, b, 16); [cyl(.047, .05, (0, y, h), m[k % 2], n=18) for k, y in ((i, ps[i]), (i + 1, ps[i + 1]))]


def neE():
    """시소. 널빤지는 빨간 칠이 벗겨져 나뭇결이 보임. 끝마다 타이어를 묻어 둠"""
    pl = wood('ew', '#b0533a', '#7a3a28', 'y', .6, 1.6); m = PT('eb', '#3d6fa6', 41, 1.5); st_ = steel('es', '#999e9f', .9, 7); a = math.radians(7.6); D = Vector((0, math.cos(a), math.sin(a))); O = Vector((0, 0, .44))
    [pipe([(s * .24, t * .22, -.08), (s * .16, 0, .42)], .026, m) for s in (-1, 1) for t in (-1, 1)]; pipe([(-.24, 0, .405), (.24, 0, .405)], .030, st_); box((.25, 2.96, .05), O, pl, (a, 0, 0), bev=.012); box((.18, .34, .012), O - Vector((0, 0, .03)), st_, (a, 0, 0), bev=.002)
    for s in (-1, 1):
        q = O + D * s * 1.10; pipe([q + Vector((-.17, 0, .20)), q + Vector((.17, 0, .20))], .0145, st_); pipe([q + Vector((0, 0, .02)), q + Vector((0, 0, .20))], .017, m); [pipe([q + Vector((k * .17, 0, .20)), q + Vector((k * .115, 0, .20))], .021, plastic('er', '#2c2a2b', .7, 2, .8)) for k in (-1, 1)]
        lathe([(.13, -.075), (.25, -.085), (.285, -.05), (.29, 0), (.285, .05), (.25, .085), (.13, .075), (.15, 0), (.13, -.075)], (0, s * 1.40, -.09), plastic('et', '#2c2a28', .85, 3, .9), 36, (0, pi / 2, 0))


def neW():
    """그네 틀. 앉는 데는 geune를 따로 매닮"""
    m, t, st_ = PT('wb', '#c2492f', 51, 1.3), PT('wt', '#8e9698', 52, 1.8), steel('ws', '#8a8f90', 1.0, 8)
    pipe([(-1.86, 0, 2.30), (1.86, 0, 2.30)], .040, t, 18)
    for s in (-1, 1):
        for k in (-1, 1): pipe([(s * 1.92, k * .92, -.1), (s * 1.78, 0, 2.30)], .033, m, 16); lathe([(0, .03), (.10, .028), (.14, .008), (.15, -.04)], (s * 1.915, k * .90, 0), con(), 22, wob=.12, seed=s + k)
        pipe([(s * 1.858, -.50, 1.0), (s * 1.858, .50, 1.0)], .020, m); ball(.055, (s * 1.80, 0, 2.30), m)
    for x in (-.9, .9):
        for q in (-.225, .225): cyl(.052, .045, (x + q, 0, 2.30), st_, (0, pi / 2, 0)); pipe([(x + q, 0, 2.26), (x + q, 0, 2.205)], .008, st_, 8)


def neT():
    c = ('#c8463a', '#d9a637', '#3a72a8', '#e2dcc8', '#4a8c5e')
    for i in range(6):
        x = -1.5 + i * .60; m = PT('ty%d' % (i % 5), c[i % 5], 61 + i, .25); k = R.uniform(-.05, .05)
        lathe([(.17, -.085), (.33, -.10), (.375, -.065), (.387, 0), (.375, .065), (.33, .10), (.17, .085), (.20, 0), (.17, -.085)], (x, 0, .0), m, 44, (0, pi / 2, pi / 2 + k)); n = plastic('tyg', '#2b2928', .9, 5, .8)
        for j in range(26): a = j / 26 * TAU; z = math.sin(a) * .3795; z > -.02 and box((.012, .10, .017), (x + math.cos(a) * .3795, 0, z), n, (0, pi / 2 - a, 0), bev=.003)


def neN():
    w = wood('nw', '#a9774a', '#6d4a2c', 'x', .55, 1.5); f = PT('nf', '#4b7d62', 71, 1.2)
    for i in range(4): box((1.70, .092, .036), (0, -.165 + i * .11, .42), w, bev=.008)
    for s in (-1, 1): pipe([(s * .66, -.17, -.05), (s * .66, -.17, .38), (s * .66, .17, .38), (s * .66, .17, -.05)], .022, f); [cyl(.009, .006, (s * .66, -.165 + i * .11, .44), st(), n=8) for i in range(4)]


def grip(name, c, seed, mask):
    """손이랑 발이 닿는 데만 칠이 벗겨져 쇠가 드러난 봉. mask(g, x, y, z)가 닿는 데"""
    g = Graph(name); x, y, z = g.xyz(); v = g.sc((1, 1, 1), off=(seed, seed * 2, 0)); mid = g.noise(3.4, 5, .6, v=v); fine = g.noise(60, 4, .7, v=v); chip = g.noise(13, 7, .72, v=g.warp(.12, 6, v=v))
    col = g.mix(c, g.mix(c, '#fff2d8', .42), g.step(mid, .44, .74) * .5); col = g.mix(col, g.mix(c, '#1a120c', .5), g.step(mid, .46, .28) * .4); on = mask(g, x, y, z); w = g.sat(g.step(chip + on * .34, .72, .78) + g.edge(.018, 13, .40, .58) * .8)
    halo = g.sat(g.step(chip + on * .34, .64, .74) - w); fe = g.mix('#6f655c', '#8d857c', g.step(fine, .4, .65)); rs = g.mix('#7a3514', '#3a1a0c', g.noise(22, 6, .75, v=v)); fe = g.mix(fe, rs, g.step(g.noise(9, 6, .7, v=v), .50, .62) * .85)
    col = g.mix(col, '#a85a24', halo * .35); col = g.mix(col, fe, w); col = g.mix(col, '#2c2119', g.step(g.dirt(.1), .3, .85) * .5)
    return g.done(col, g.mix(.40, .52, w) + fine * .08, w * .35, (1 - w) * .4 + fine * w * .4, .004, .005)


def neK():
    """구름사다리. 끝 사다리는 아래 살 셋만 있어서 셋째 살에 서서 첫 봉을 잡고 그대로 빠져나감. 살마다 가운데만 칠이 벗겨짐"""
    H, X, Y = 1.72, .35, 1.575; bl = PT('kb', '#2f64a8', 91, 1.5); near = lambda g, x, y, z: g.step(g.math('ABSOLUTE', x), .25, .08); ye = [grip('ky%d' % i, c, 92 + i, near) for i, c in enumerate(('#d9a834', '#cf5a3c'))]; cn = con()
    for s in (-1, 1):
        pipe([(s * X, -Y, H), (s * X, Y, H)], .031, bl, 18)
        for t in (-1, 1): pipe([(s * X, t * Y, -.1), (s * X, t * Y, H)], .031, bl, 18); ball((.036, .036, .030), (s * X, t * Y, H), bl); pipe([(s * X, t * Y, H - .40), (s * X, t * (Y - .32), H)], .016, bl); lathe([(0, .035), (.09, .032), (.13, .01), (.14, -.04)], (s * X, t * Y, 0), cn, 22, wob=.12, seed=s * 3 + t)
    for i in range(10): y = -Y + i * .35; pipe([(-X, y, H), (X, y, H)], .0165, ye[i % 2], 14)
    for t in (-1, 1): [pipe([(-X, t * Y, z), (X, t * Y, z)], .018, ye[1 if z > .5 and z < .7 else 0], 14) for z in (.32, .62, .92)]


def neL():
    """봉 오르기. 양 끝 기둥에 가로대를 얹고 봉을 넷 내림. 바깥 둘은 쇠, 가운데 둘은 나무"""
    H = 2.45; po, tp, cn = PT('lp', '#3d7a4e', 95, 1.5), PT('lt', '#c8463a', 96, 1.4), con(); hi = lambda g, x, y, z: g.step(z, .25, .6) * g.step(z, 2.4, 2.0)
    iron = [grip('li%d' % i, c, 97 + i, hi) for i, c in enumerate(('#d9a834', '#4f8fb8'))]; st_ = steel('ls', '#8f9592', 1.0, 9)
    g = Graph('lw'); x, y, z = g.xyz(); v = g.sc((9, 9, .55)); gn = g.noise(1, 6, .7, v=v); mid = g.noise(2.6, 5, .6); col = g.mix('#a8733f', '#7b4d29', g.step(gn, .40, .62)); col = g.mix(col, '#3b2213', g.step(gn, .64, .78) * .5); col = g.mix(col, '#c99a63', g.step(mid, .5, .72) * .35); hand = g.step(z, .30, .7) * g.step(z, 2.35, 1.9); col = g.mix(col, g.mix(col, '#4a2c18', .55), hand * g.step(mid, .35, .6) * .7); col = g.mix(col, '#8f867a', g.step(z, .28, .02) * .55)
    wd = g.done(col, g.mix(.72, .40, hand), 0, gn * -.5 + mid * .1, .003, .004)
    for s in (-1, 1): pipe([(s * 1.75, 0, -.1), (s * 1.75, 0, H + .02)], .042, po, 20); ball((.047, .047, .030), (s * 1.75, 0, H + .03), po); lathe([(0, .035), (.11, .032), (.15, .01), (.16, -.04)], (s * 1.75, 0, 0), cn, 24, wob=.12, seed=s)
    pipe([(-1.75, 0, H), (1.75, 0, H)], .036, tp, 18)
    for i, x in enumerate((-1.05, -.35, .35, 1.05)):
        w = i in (1, 2); r = .027 if w else .019; pipe([(x, 0, -.08), (x, 0, H)], r, wd if w else iron[i % 2], 18); cyl(r + .012, .06, (x, 0, H - .055), st_, n=18); cyl(.050, .034, (x, 0, H), st_, (0, pi / 2, 0), n=20); lathe([(0, .02), (.055, .018), (.08, .004), (.09, -.04)], (x, 0, 0), cn, 20, wob=.15, seed=i + 5)


def side(): return ((X0, Y0, X1, Y0), (X0, Y1, X1, Y1), (X0, Y0, X0, Y1), (X1, Y0, X1, Y1))
HOLE = (3.4, 5.6)      # 들어오는 데. 남쪽(블렌더 +y) x 자리


def neB():
    c = M('nec', concrete, '#bcb3a2', '#8d8371', 5, 1.2); rd = PT('nr', '#b5493c', 81, 1.5)
    for x0, y0, x1, y1 in side():
        n = int(max(x1 - x0, y1 - y0)); h = x1 > x0
        for i in range(n):
            t = (i + .5) / n; x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t; box(((x1 - x0) / n - .012, .16, .30) if h else (.16, (y1 - y0) / n - .012, .30), (x + R.uniform(-.006, .006), y + R.uniform(-.006, .006), .0), c, (R.uniform(-.02, .02), R.uniform(-.01, .01), R.uniform(-.008, .008)), bev=.02)
        # 빨간 쇠 울타리
        o = .26; L = x1 - x0 if h else y1 - y0; at = lambda t, z: (x0 + t, y0 + math.copysign(o, y0), z) if h else (x0 + math.copysign(o, x0), y0 + t, z); gap = h and y0 > 0; runs = [(0, HOLE[0] - X0), (HOLE[1] - X0, L)] if gap else [(0, L)]
        for a, b in runs:
            [pipe([at(a, z), at(b, z)], .021, rd, 8) for z in (.74, .30)]; k = max(1, round((b - a) / 1.8))
            for i in range(k + 1): t = a + (b - a) * i / k; pipe([at(t, -.1), at(t, .80)], .027, rd, 10); ball((.031, .031, .018), at(t, .80), rd, sub=2)
            m = int((b - a) / .15); [pipe([at(a + (b - a) * i / m, .30), at(a + (b - a) * i / m, .74)], .0085, rd, 6) for i in range(m) if R.random() > .012]
    # 들어오는 데 말뚝이랑 팻말, 깡통 쓰레기통
    for x in (4.05, 4.95): cyl(.075, .62, (x, 7.86, .28), PT('nyy', '#d8ab38', 83, 1.0), n=22); cyl(.077, .07, (x, 7.86, .46), PT('nkk', '#2c2a28', 84, .4), n=22)
    X, Y = 2.4, 7.98; g = PT('nsg', '#3f7f5c', 85, 1.0); [pipe([(X + s * .52, Y, -.1), (X + s * .52, Y, 1.75)], .028, g) for s in (-1, 1)]; box((1.24, .035, .78), (X, Y, 1.32), PT('nsw', '#e6e2d2', 86, .7), bev=.006); nb = M('nnb', plastic, '#2d5a3c', .6, 2, .5)
    for s in (0, pi): e = 1 if s else -1; txt('은하 어린이 놀이터', .115, (X, Y + e * .020, 1.56), nb, (pi / 2, 0, s), .003); [txt(q, .068, (X, Y + e * .020, 1.38 - i * .115), nb, (pi / 2, 0, s), .003) for i, q in enumerate(('1. 차례를 지킵시다', '2. 흙을 던지지 맙시다', '3. 쓰레기는 쓰레기통에'))]
    X, Y = X0 + .82, Y0 + .62; b = PT('ncan', '#3e6f9c', 87, 2.0); lathe([(0, .03), (.27, .03), (.28, 0), (.285, .03), (.275, .06), (.275, .27), (.287, .285), (.275, .30), (.275, .53), (.287, .545), (.275, .56), (.275, .80), (.288, .815), (.280, .83), (.262, .82), (.262, .10), (0, .10)], (X, Y, 0), b, 40)
    for i in range(9): box((.10, .07, .004), (X + R.uniform(-.15, .15), Y + R.uniform(-.15, .15), .62 + i * .012), plastic('np%d' % (i % 4), ('#c8483a', '#e2b43a', '#e8e4d8', '#4a86b8')[i % 4], .35, i, .3), (R.uniform(-.8, .8), R.uniform(-.8, .8), R.random() * 6), bev=.001)
    # 울타리 밖 가로등 셋
    lp = M('lp', metal, '#4f6f62', .3, .45, 5, .3, .4)
    for x, y in ((-7.2, Y0 - 1.08), (9.9, 5.0), (X0 - .78, 3.6)): cyl(.12, .5, (x, y, .25), lp, r2=.085); pipe([(x, y, .4), (x, y, 3.6)], .045, lp); ball((.21, .21, .23), (x, y, 3.80), M('lmp', plastic, '#f4efdc', .25, 1, .3)); cyl(.10, .05, (x, y, 3.58), lp)


def leaves(n, at, s0, s1, mat, up=.5):
    vs, fs, uv = [], [], []
    for i in range(n):
        c = Vector(at()); u = Vector((R.gauss(0, 1), R.gauss(0, 1), R.gauss(0, up))).normalized(); w = u.cross(Vector((R.gauss(0, 1), R.gauss(0, 1), 1))).normalized(); L = R.uniform(s0, s1); k = len(vs); vs += [c - u * L, c + w * L * .55, c + u * L, c - w * L * .55]; fs.append((k, k + 1, k + 2, k + 3)); uv += [(.5, 0), (1, .5), (.5, 1), (0, .5)]
    return obj('lv', vs, fs, mat, False, uv)


def neH():
    """울타리 밖 회양목이랑 철쭉, 턱 밑에 난 풀"""
    lf = [M('h1', leaf, '#3a6629', '#6f9a3c'), M('h2', leaf, '#4c7a32', '#93b34c')]; pk = M('hfl', plastic, '#d8517c', .8, 1, .1); dkl = M('hdk', plastic, '#1f3a18', .95, 2, .6)
    for x0, y0, x1, y1 in side():
        h = x1 > x0; L = x1 - x0 if h else y1 - y0; runs = [(0, HOLE[0] - X0 - .12), (HOLE[1] - X0 + .18, L)] if h and y0 > 0 else [(0, L)]
        for a, b in runs:
            n = int((b - a) / .55)
            for i in range(n):      # 둥글둥글하게 다듬은 덤불이 줄지어 있음
                t = a + (i + .5) * (b - a) / n + R.uniform(-.06, .06); o = .92 + R.uniform(-.05, .05); s = R.uniform(.28, .37); p = Vector((x0 + t, y0 + math.copysign(o, y0), s * .80)) if h else Vector((x0 + math.copysign(o, x0), y0 + t, s * .80)); ball((s * .80, s * .80, s * .78), p, dkl, sub=3, f=lambda q: q * (1 + .16 * mnoise.noise(q * 5 + p)))
                leaves(520, lambda: p + (lambda d: d.normalized() * s * (1 + .16 * mnoise.noise(d.normalized() * s * 5 + p)) * R.uniform(.80, 1.10))(Vector((R.gauss(0, 1), R.gauss(0, 1), R.gauss(.15, .85)))), .026, .046, lf[i % 2 if R.random() < .6 else 1])
                if i % 7 in (2, 3): leaves(60, lambda: p + (lambda d: d.normalized() * s * 1.10)(Vector((R.gauss(0, 1), R.gauss(0, 1), abs(R.gauss(.3, .8))))), .022, .034, pk)
    for i in range(430):
        e = R.random(); w_ = R.uniform(.09, .26); q = Vector((R.uniform(X0 + .1, X1 - .1), R.choice((Y0 + w_, Y1 - w_)), 0)) if e < .55 else Vector((R.choice((X0 + w_, X1 - w_)), R.uniform(Y0 + .2, Y1 - .2), 0)); k = R.randint(4, 11)
        for j in range(k): d = Vector((R.gauss(0, 1), R.gauss(0, 1), 0)) * .035; H_ = R.uniform(.05, .16); a = q + d * .5; w = Vector((d.y, -d.x, 0)).normalized() * .005; t = a + d * 1.2 + Vector((0, 0, H_)); obj('gs', [a - w, a + w, t], [(0, 1, 2)], lf[1], False)


def bag(x, y, a, c1, c2, lean=.35):
    m1, m2, dk_ = M('bg' + c1, plastic, c1, .85, 3, .5), M('bp' + c2, plastic, c2, .6, 2, .4), M('bz', plastic, '#26242a', .6, 3, .4)
    with rec() as r:
        ball((.16, .095, .205), (0, 0, .205), m1, sub=4, f=lambda q: Vector((max(-.142, min(.142, q.x * 1.25)), max(-.08, min(.08, q.y * 1.3)), max(-.185, min(.2, q.z * 1.15)))) * (1 + .05 * mnoise.noise(q * 14)))
        ball((.12, .05, .085), (0, -.085, .135), m2, sub=4, f=lambda q: Vector((max(-.105, min(.105, q.x * 1.25)), q.y, max(-.07, min(.07, q.z * 1.2))))); box((.20, .006, .012), (0, -.134, .185), dk_, bev=.002); tube([(-.05, .03, .39), (-.03, .03, .43), (.03, .03, .43), (.05, .03, .39)], .009, dk_, 8, 3)
        [tube([(s * .07, .075, .36), (s * .10, .13, .28), (s * .11, .13, .14), (s * .10, .07, .05)], .014, dk_, 8, 4, flat=.4) for s in (-1, 1)]; cyl(.012, .004, (.07, -.137, .13), M('bs', plastic, '#e8d23a', .3, 1, .1), (pi / 2, 0, 0), n=16)
    move(r.o, (x, y, 0), (lean, 0, a))


def neD():
    """놓고 간 것. 긴 의자 밑 가방이랑 신발주머니, 공, 두꺼비집, 모래 삽, 하드 막대, 세워 둔 자전거"""
    B0 = Vector((2.2, -6.5, 0)); bag(B0.x - .55, B0.y + .33, .1, '#2f5fa8', '#d8453a'); bag(B0.x - .12, B0.y + .36, -.15, '#c23c52', '#f0c23c'); bag(B0.x + .38, B0.y + .40, 2.7, '#3c8a5c', '#e8e2d0', -.3)
    for x, y, c, a in ((B0.x + .74, B0.y + .28, '#d8a02c', .5), (B0.x - .86, B0.y + .25, '#5a4a9c', -.3)): ball((.13, .055, .15), (x, y, .13), M('sb' + c, plastic, c, .85, 4, .5), (.2, 0, a), 4, lambda q: Vector((q.x * (1 - .5 * max(0, q.z) / .15), q.y * (1 - .3 * max(0, q.z) / .15), q.z)) * (1 + .10 * mnoise.noise(q * 18))); tube([(x - .06, y, .26), (x - .02, y - .03, .33), (x + .05, y - .06, .27)], .005, M('bz', plastic, '#26242a', .6, 3, .4), 6, 4)
    s = dirt_(); X, Y = 1.1, 1.4      # 두꺼비집. 손 넣었던 구멍이 있음
    o = ball((.27, .22, .15), (X, Y, .0), s, (0, 0, .4), 5, lambda q: q * (1 + .10 * mnoise.noise(q * 9)) * (1 if not (q.y < -.02 and abs(q.x) < .075 and q.z < .095) else .62)); [ball((R.uniform(.03, .08), R.uniform(.03, .08), .025), (X + R.gauss(0, .3), Y + R.gauss(0, .25), .0), s, sub=2) for _ in range(12)]
    cr, cb = M('tr1', tiny, '#d8392c', .3, .4), M('tb1', tiny, '#2f77c8', .3, .4); lathe([(0, .004), (.055, .004), (.075, .13), (.081, .13), (.081, .138), (.071, .138), (.052, .012), (0, .012)], (X + .48, Y - .22, .0), cr, 36); tube([(X + .405, Y - .22, .13), (X + .42, Y - .28, .10), (X + .48, Y - .31, .09), (X + .54, Y - .28, .10), (X + .555, Y - .22, .13)], .003, cb, 6, 4)
    ball((.035, .055, .010), (X - .36, Y - .30, .02), cb, (0, .1, .6)); tube([(X - .33, Y - .25, .022), (X - .25, Y - .14, .03)], .007, cb, 8)
    for x, y in ((-3.3, -5.6), (5.4, 6.8), (-6.5, 5.9), (6.9, -.6), (1.6, -6.0), (7.7, 6.6)): box((.092, .010, .0022), (x, y, .012), wood('st_', '#d9b98a', '#b8935f', 'x', .6, .5) if not bpy.data.materials.get('st_') else bpy.data.materials['st_'], (0, 0, R.random() * 3), bev=.0008)
    rp = M('rp', plastic, '#e0683a', .5, 2, .3); tube([(-4.6 + math.sin(i * .9) * .22 + i * .035, 6.55 + math.cos(i * .7) * .16, .014) for i in range(16)], .0055, rp, 8, 5); [cyl(.013, .11, (x, y, .018), M('rh', plastic, '#3a78b8', .4, 2, .3), (pi / 2, 0, a), n=12) for x, y, a in ((-4.6, 6.76, .4), (-3.95, 6.48, 1.2))]
    bike(2.3, 9.55, pi + .06, '#c8322a', .95); bike(.9, 9.62, .05, '#2f6ab0', .85)      # 울타리 밖에 세워 둠


def only(f, keep):
    """단지 모델에서 필요한 물건만 남김"""
    with rec() as q: f()
    o = []
    for x in q.o:
        c = sum((x.matrix_world @ Vector(b) for b in x.bound_box), Vector()) / 8
        if keep(c): o.append(x)
        else: bpy.data.objects.remove(x)
    return o
def neP():
    """103동 앞. 화단 돌, 알림판, 동 번호, 가로등이랑 알뜰장 현수막"""
    only(danE, lambda c: c.y > -5.2 and abs(c.x) < 20.2); only(danD, lambda c: c.y > 0 and abs(c.x) < 19 or abs(c.y + 14.6) < .5 and abs(c.x) < 9)
    far = [o for o in bpy.data.objects if (o.matrix_world @ Vector(o.bound_box[0])).y < -10]
    flip = Matrix.Translation((0, -14.6, 0)) @ Matrix.Rotation(pi, 4, 'Z') @ Matrix.Translation((0, 14.6, 0))      # 글씨가 놀이터 쪽을 보게 통째로 돌림
    for o in far: o.matrix_world = Matrix.Translation((0, 10.45, 0)) @ flip @ o.matrix_world
def neQ(): only(danF, lambda c: c.y > -5)


def dirt_(): g = Graph('mnd'); n = g.noise(16, 7, .75); f = g.noise(120, 4, .8); return g.done(g.mix(g.mix('#a98a5a', '#d2b984', g.step(n, .4, .65)), '#7d6238', g.step(f, .56, .74) * .4), .95, 0, n + f * .3, .012, 0)


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); random.seed(3)
    if what == 'neG':
        o = ground.flat(GX0, GX1, GY0, GY1, 0, dirt(), what, .2, .006)
        if prev: preview(A[-1], (0, -.1, 21), (0, 0, 0), 56, (1100, 950), 16, power=3)
        else: ground.bake_flat(o, what, 4096, 4096, 8); one_material(o, what); export(what, [o])
    else:
        globals()[what]()
        if prev:
            [q.rotation_euler.__setitem__(2, 0) for q in bpy.data.objects]; obj('g', [(-60, -60, -.001), (60, -60, -.001), (60, 60, -.001), (-60, 60, -.001)], [(0, 1, 2, 3)], concrete('pg', '#c2a67c', '#a98a60'))
            v = dict(neS=((3.4, 3.4, 1.7), (0, 0, .9), 50), neJ=((4.6, -5.2, 2.5), (0, 0, 1.3), 50), neM=((1.7, -2.5, 1.45), (0, 0, .5), 50), neC=((3.6, -3.0, 1.5), (0, 0, .7), 54), neE=((2.4, -2.4, 1.3), (0, 0, .3), 52), neW=((2.0, -4.6, 1.5), (0, 0, 1.1), 54), neT=((1.6, -2.4, 1.0), (0, 0, .1), 60), neN=((1.4, -1.6, 1.0), (0, 0, .25), 50), neK=((2.6, -3.4, 1.5), (0, 0, .85), 50), neL=((2.0, -3.9, 1.5), (0, 0, 1.2), 50), neB=((5.6, 2.6, 1.7), (2.6, 8.2, .6), 66), neH=((4.4, 3.6, 1.5), (0, 8.4, .3), 60), neD=((2.0, -4.2, 1.1), (2.1, -6.4, .15), 50), neP=((2, -13, 2.4), (-1, 0, 2.2), 80), neQ=((2, -9, 2.4), (-1, 0, .6), 80))[what]; preview(A[-1], *v, (1000, 640), 24, power=3)
        else: o = join(what); soft(o, 42); bake(o, what, 1024 if what in ('neN',) else 4096 if what in ('neB', 'neH', 'neJ', 'neM', 'neP') else 2048, 8, floor=what not in ('neH', 'neQ')); one_material(o, what); L = split(o) if PARTS else [o]; export(what, [q for q in L if len(q.data.polygons)])
