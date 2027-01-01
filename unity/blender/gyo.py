# 4학년 3반 교실. 가운데 바닥이 (0,0,0). 칠판은 +y 벽, 운동장 쪽 창은 -x 벽, 복도 쪽은 +x 벽, 게시판이랑 사물함은 -y 벽
# 미리 보기: PV=폴더 ./run.sh gyo.py gyo ...   뽑기: ./run.sh gyo.py gyo gyo_fl gyo_prop gyo_back gyo_curt gyo_out desk chair
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from mats import *
import mun
from kit import S
BZ = 1.35   # 칠판 가운데 높이. 아래 단이 73cm라 애들 손이 닿음. Chilpan.cs의 Z0이랑 같이 바꿀 것
R = random.Random(12); W, LF, LB, H = 8.6, 4.2, 6.8, 3.05; L, LC = LF + LB, (LF - LB) / 2   # x 너비, 가운데에서 칠판까지, 뒤 벽까지, 높이. 2027-01-01에 옆으로 1.2, 뒤로 2.6미터 넓힘
WY = [-5.42, -2.75, 0, 2.75]; WW, WZ0, WZ1 = 2.35, .92, 2.55       # 창 넷
DY, CY = (-5.65, 3.05), (-3.24, -1.08, 1.08)       # 복도 쪽 문 둘이랑 높은 창 셋


def wall2(name='wall2'):
    """아래는 옥색 칠, 위는 흰 칠. 손때랑 긁힌 데, 압정 구멍"""
    g = Graph(name); x, y, z = g.xyz(); mid = g.noise(2.6, 6, .65); f = g.noise(50, 4, .7); lo = g.step(z, 1.052, 1.048); ln = g.step(g.math('ABSOLUTE', z - 1.05), .012, .010)
    col = g.mix(g.mix('#e9e4d4', '#d3ccb8', g.step(mid, .4, .72) * .6), g.mix('#9cbfa6', '#82a68e', g.step(mid, .4, .7)), lo); col = g.mix(col, '#5f7f68', ln * .8); sc = g.step(g.noise(1, 3, .6, v=g.sc((9, 9, 70), v=g.warp(.1, 4))), .70, .76) * lo; col = g.mix(col, '#d8dccb', sc * .5)
    gr = g.step(z + (mid - .5) * .5, .34, .06); col = g.mix(col, '#5c5344', gr * .4); ha = g.step(g.noise(1.1, 6, .66), .58, .76); col = g.mix(col, '#a89c84', ha * .22); col = g.mix(col, '#4a4034', g.step(g.dirt(.16), .3, .95) * .4)
    pin = g.step(g.cell(6), .045, .03) * g.step(z, 1.3, 1.31); col = g.mix(col, '#6a5f50', pin * .8); return g.done(col, g.mix('#c8c8c8', '#707070', lo) if False else .55 + f * .15 - lo * .16, 0, mid * .2 + f * .12 - pin - sc * .2, .004, .002)


def tex():
    """천장 텍스. 구멍 숭숭 뚫린 흰 판"""
    g = Graph('ceil'); x, y, z = g.xyz(); fx, fy = g.math('FRACT', x / .30), g.math('FRACT', y / .60); j = g.mx(g.step(g.math('ABSOLUTE', fx - .5), .488, .496), g.step(g.math('ABSOLUTE', fy - .5), .494, .498)); h = g.step(g.cell(52), .26, .16); n = g.noise(.8, 6, .65)
    c = g.mix('#efece2', '#d8d2c2', g.step(n, .45, .72) * .6); c = g.mix(c, '#8f887a', h * .55); c = g.mix(c, '#a89e8a', j * .7); c = g.mix(c, '#c0a070', g.step(n, .70, .74) * .4); return g.done(c, .9, 0, h * -.4 - j, .003, 0)


def planks():
    """마루. 폭 6cm 널이 길게. 왁스 먹어서 반들반들하고 틈은 까맣다"""
    g = Graph('mf'); x, y, z = g.xyz(); q = x / .062; k = g.math('FLOOR', q); fr = g.math('FRACT', q); rnd, _, _ = g.xyz(g.n('TexWhiteNoise').outputs[1]) if False else (g.noise(1, 0, v=g.vec(k * 7.31, 0, 0)), 0, 0)
    yy = y + rnd * 9; j = g.math('FRACT', yy / 1.7); gap = g.mx(g.step(g.math('ABSOLUTE', fr - .5), .478, .492), g.step(g.math('ABSOLUTE', j - .5), .4975, .4992)); r2 = g.noise(1, 0, v=g.vec(k * 3.7, g.math('FLOOR', yy / 1.7) * 5.3, 4))
    gr = g.noise(1, 5, .62, v=g.vec(x * 34, y * 1.6 + k * 3.1, k)); fi = g.noise(1, 4, .7, v=g.vec(x * 190, y * 5 + k * 9, 2)); col = g.mix('#a06a38', '#6f4220', g.step(gr, .32, .68)); col = g.mix(col, '#c08a50', g.step(r2, .52, .70) * .55); col = g.mix(col, '#55301a', g.step(r2, .44, .32) * .6); col = g.mix(col, '#3d2212', g.step(fi, .58, .76) * .4)
    big = g.noise(.7, 6, .65, v=g.warp(.4, 1.3)); worn = g.step(big, .50, .66); col = g.mix(col, '#b59a78', worn * .42); wax = g.step(g.noise(1.6, 5, .6, v=g.warp(.3, 2)), .46, .66); col = g.mix(col, g.mix(col, '#4a2410', .4), wax * .5); sc = g.step(g.noise(1, 3, .6, v=g.sc((60, 5, 1), v=g.warp(.12, 4))), .71, .76); col = g.mix(col, '#d8c09a', sc * .35); col = g.mix(col, '#1a0f08', gap * .92)
    st = g.step(g.cell(.9), .05, .03); col = g.mix(col, '#2a1a10', st * .7); return g.done(col, .40 + worn * .28 - wax * .12 + gr * .08, 0, (1 - gap) * 1.0 + gr * .12 + r2 * .3 - sc * .2, .004, 0)


def gyo():
    w = wall2(); hw, hl = W / 2, LF; ce = tex(); wd = wood('sk', '#6a4024', '#3f2412', 'x', .4, .8); wdy = wood('sky', '#6a4024', '#3f2412', 'y', .4, .8, None, 2); fr = wood('fr', '#b98a54', '#83552c', 'z', .45, .9); frx = wood('frx', '#b98a54', '#83552c', 'y', .45, .9, None, 5); fxx = wood('fxx', '#b98a54', '#83552c', 'x', .45, .9, None, 6)
    # 벽은 두께 있는 상자로. 창 자리는 뚫음
    box((W + .5, .25, H), (0, hl + .125, H / 2), w, bev=0); box((W + .5, .25, H), (0, -LB - .125, H / 2), w, bev=0)
    a = box((.25, L, H), (-hw - .125, LC, H / 2), w, bev=0); cut(a, [box((.6, WW, WZ1 - WZ0), (-hw - .12, y, (WZ0 + WZ1) / 2), None, bev=0) for y in WY])
    b = box((.18, L, H), (hw + .09, LC, H / 2), w, bev=0); cut(b, [box((.6, 1.7, 2.1), (hw + .09, y, 1.05), None, bev=0) for y in DY] + [box((.6, 1.9, .75), (hw + .09, y, 1.95), None, bev=0) for y in CY])
    obj('ce', [(-hw - .1, -LB - .1, H), (hw + .1, -LB - .1, H), (hw + .1, hl + .1, H), (-hw - .1, hl + .1, H)], [(3, 2, 1, 0)], ce, False)
    for i in range(1, 7): box((W, .03, .02), (0, -LB + i * L / 7, H - .008), ce, bev=.003)
    for s in (-1, 1): box((W, .022, .13), (0, hl - .011 if s > 0 else -LB + .011, .065), wd, bev=.004); box((.022, L if s < 0 else DY[1] - DY[0] - 1.75, .13), (s * (hw - .011), LC if s < 0 else sum(DY) / 2, .065), wdy, bev=.004)
    # 운동장 쪽 나무 창틀. 미닫이 두 짝씩
    for y in WY:
        for s in (-1, 1): box((.27, .06, WZ1 - WZ0), (-hw - .12, y + s * (WW / 2 - .03), (WZ0 + WZ1) / 2), fr, bev=.005)
        box((.36, WW + .12, .05), (-hw - .08, y, WZ0), frx, bev=.008); box((.27, WW, .05), (-hw - .12, y, WZ1 - .02), frx, bev=.005)
        for i, (c, d) in enumerate(((-WW / 4 + .02, -.08), (WW / 4 - .02 - (.0 if y else .45), -.13))):
            for s in (-1, 1): box((.035, .055, WZ1 - WZ0 - .08), (-hw + d, y + c + s * (WW / 4 - .02), (WZ0 + WZ1) / 2), fr, bev=.004)
            for z in (WZ0 + .05, WZ0 + .62, WZ1 - .07): box((.034, WW / 2 - .04, .05 if z != WZ0 + .62 else .03), (-hw + d, y + c, z), frx, bev=.004)
    # 복도 쪽 문이랑 창
    ob = plastic('og', '#cfd8d0', .35, 3, .3)
    for y in DY:
        for s in (-1, 1): box((.24, .07, 2.12), (hw + .08, y + s * .85, 1.06), fr, bev=.006)
        box((.24, 1.77, .08), (hw + .08, y, 2.12), frx, bev=.006)
        for i in range(2):
            c = y + (i - .5) * .80; d = hw + .05 + i * .05; box((.03, .82, 2.02), (d, c, 1.04), fr, bev=.004); box((.036, .60, .80), (d, c, 1.48), ob, bev=.002); [box((.04, .62, .03), (d, c, z), frx, bev=.003) for z in (1.08, 1.48, 1.88)]; box((.042, .03, .14), (d, c + (.33 if i == 0 else -.33), 1.0), steel('hd'), bev=.004)
    for y in CY: box((.03, 1.9, .75), (hw + .09, y, 1.95), ob, bev=0); [box((.22, .05, .78), (hw + .08, y + s * .94, 1.95), fr, bev=.004) for s in (-1, 0, 1)]; [box((.24, 1.95, .05), (hw + .08, y, z), frx, bev=.004) for z in (1.57, 2.33)]
    # 칠판. 글씨는 안 굽고 게임에서 얹음(지우개로 지울 수 있게. Chilpan.cs). 초록 판에 분필 자국, 분필받이, 양옆 게시판
    g = Graph('bd'); x_, y_, z_ = g.xyz(); n = g.noise(1, 5, .65, v=g.sc((1.2, 1, 9), v=g.warp(.4, 1))); n2 = g.noise(2, 6, .7); c = g.mix('#1f4a3a', '#2f5c4a', g.step(n, .35, .7)); c = g.mix(c, '#7f9a8c', g.step(n2, .5, .75) * .35); bd = g.done(c, .62, 0, n * .05, .001, 0)
    Y = hl - .02; card(3.7, 1.19, (-.1, Y - .012, BZ), bd, nu=30, nv=10); [box((3.78, .05, .05), (-.1, Y, z), fxx, bev=.006) for z in (BZ - .62, BZ + .62)]; [box((.05, .05, 1.28), (-.1 + s * 1.87, Y, BZ), fr, bev=.006) for s in (-1, 1)]; box((3.7, .10, .022), (-.1, Y - .05, BZ - .635), steel('tr', '#9aa09c', .2), bev=.004)
    for i, cc in enumerate(('#f4f2ea', '#f4f2ea', '#f0d860', '#e88aa0', '#8ac0e8', '#f4f2ea')): cyl(.0055, .06 + i % 3 * .012, (-1.2 + i * .17 + R.uniform(-.03, .03), Y - .06, BZ - .618), plastic('ch%d' % i, cc, .8, i, .1), (0, math.pi / 2, R.uniform(-.4, .4)), n=10, bev=.001)
    er = [plastic('er', '#2a4a9a', .7), concrete('erf', '#c8b088', '#a08a60', 3, .2)]; [(box((.13, .055, .022), (x, Y - .055, BZ - .596), er[0], bev=.006), box((.13, .055, .018), (x, Y - .055, BZ - .615), er[1], bev=.004)) for x in (.6, 1.4)]
    # 태극기 액자, 시계, 스피커, 급훈, 시간표
    wl = lambda k, x, z, s, y=None, rot=0: card(s, s, (x, (Y - .022) if y is None else y, z), label('wl', 'walls.png', .45, aged=.1), (0, 0, rot), uv=(k % 3 / 3, 1 - (k // 3 + 1) / 2, (k % 3 + 1) / 3, 1 - k // 3 / 2), nu=2, nv=2)
    def frame(x, z, w_, h_, y=Y - .01, m=fxx): [box((w_ + .05, .03, .03), (x, y, z + s * h_ / 2), m, bev=.004) for s in (-1, 1)]; [box((.03, .03, h_ + .03), (x + s * w_ / 2, y, z), fr, bev=.004) for s in (-1, 1)]
    fl = card(.62, .413, (-.1, Y - .015, 2.43), label('wl', 'walls.png', .3, aged=.05), uv=(2 / 3 + .0, .5 + .5 * (1 / 6), 1, 1 - .5 * (1 / 6)), nu=2, nv=2); frame(-.1, 2.43, .62, .413); wl(1, .85, 2.41, .42); frame(.85, 2.41, .42, .42); ck = label('ck', 'clock.png', .3, aged=.05); card(.30, .30, (-1.0, Y - .045, 2.41), ck, nu=1, nv=1); lathe([(.150, .0), (.165, .0), (.170, .02), (.165, .045), (.150, .045)], (-1.0, Y - .002, 2.41), plastic('ckf', '#3a3a3a', .4), 40, (math.pi / 2, 0, 0)); box((.34, .14, .22), (1.7, Y - .07, 2.50), wood('sp', '#8a5a34', '#5a3418', 'x'), bev=.008); box((.28, .01, .16), (1.7, Y - .142, 2.50), plastic('spg', '#3a3428', .9), bev=.004)
    wl(0, 2.42, 1.70, .56); wl(5, 3.05, 1.72, .46); wl(4, 2.42, 1.10, .42); wl(3, 3.02, 1.16, .50)
    # 형광등, 선풍기
    lg = glow('fl', '#f2f7ff'); wt = metal('lw', '#e6e4da', .1, .5, 3, .2, .2)
    for x in (-2.1, 2.1):
        for y in (-5.2, -2.6, 0, 2.6): box((.16, 1.24, .05), (x, y, H - .06), wt, bev=.008); [cyl(.014, 1.16, (x + s * .045, y, H - .10), lg, (math.pi / 2, 0, 0), n=12, bev=.002) for s in (-1, 1)]
    fb = plastic('fb', '#4f8fae', .35, 2, .4); fw = steel('fw', '#c0c4c4', .1)
    for y in (-4.09, -1.38, 1.38):
        with rec() as r:
            box((.05, .13, .20), (0, 0, 0), wt, bev=.01); tube([(0, 0, .02), (.13, 0, .06), (.20, 0, .02)], .02, wt, 10); lathe([(0, .0), (.05, 0), (.06, .03), (.05, .11), (0, .12)], (.16, 0, 0), wt, 24, (0, math.pi / 2, 0)); [tube([Vector((.24 + q * .05, math.cos(t) * (.21 - abs(q) * .03), math.sin(t) * (.21 - abs(q) * .03))) for t in [i / 40 * TAU for i in range(41)]], .004, fw, 5, 0, False) for q in (-1, 0, 1)]
            [tube([Vector((.24 + s * .06, math.cos(t) * .03, math.sin(t) * .03)), Vector((.24 + s * .055, math.cos(t) * .13, math.sin(t) * .13)), Vector((.24, math.cos(t) * .21, math.sin(t) * .21))], .0022, fw, 4, 3) for t in [i / 28 * TAU for i in range(28)] for s in (-1, 1)]; cyl(.035, .05, (.24, 0, 0), fb, (0, math.pi / 2, 0), n=20)
            for k in range(3): sheet(lambda u, v, k=k: (lambda a, rr: Vector((.235 + (u - .5) * .05, math.cos(a) * rr, math.sin(a) * rr)))(k * TAU / 3 + (u - .5) * (1.0 + .25 * v), .03 + v * .16), 8, 6, fb, .002)
        move(r.o, (-hw + .03, y, 2.28), (0, .25, 0))


def gyo_back():
    """뒤 게시판이랑 사물함, 청소함"""
    Y = -LB + .02; wdx = wood('bx', '#c49a62', '#8f6636', 'x', .4, .6); wdz = wood('bz', '#c49a62', '#8f6636', 'z', .4, .6, None, 3); g = Graph('felt'); n = g.noise(90, 4, .7); m2 = g.noise(2, 5); ft = g.done(g.mix(g.mix('#3f8a5a', '#2f7048', n), '#5aa070', g.step(m2, .5, .7) * .4), .95, 0, n * .3, .002, 0)
    box((6.7, .03, 1.15), (-.55, Y, 1.80), ft, bev=0); [box((6.8, .05, .05), (-.55, Y, z), wdx, bev=.005) for z in (1.22, 2.38)]; [box((.05, .05, 1.2), (-.55 + s * 3.37, Y, 1.80), wdz, bev=.005) for s in (-1, 1)]; kd = label('kd', 'kids.png', .7, aged=.12)
    for i in range(24): k = (i * 5 + i // 12 * 2) % 12; card(.42, .42, (-3.58 + (i % 12) * .55, Y + .02 + R.uniform(0, .004), 2.06 - (i // 12) * .50), kd, (0, R.uniform(-.05, .05), math.pi), uv=(k % 4 / 4, 1 - (k // 4 + 1) / 3, (k % 4 + 1) / 4, 1 - k // 4 / 3), curl=.012, seed=i)
    pl = plastic('star', '#f7c516', .6)
    for i in range(16): x = -3.66 + i * .415; a = R.random(); obj('st', [(x + math.cos(a + q * math.pi / 5) * (.045 if q % 2 else .10), Y + .024, 1.32 + math.sin(a + q * math.pi / 5) * (.045 if q % 2 else .10)) for q in range(10)], [tuple(range(9, -1, -1))], (pl, plastic('st2', '#f0709a', .6), plastic('st3', '#58b8e8', .6))[i % 3], False)
    # 사물함 3단 열 줄. 문마다 이름표
    st = steel('st'); nm = plastic('nm', '#f6f2e4', .6); C = [plastic('lk%d' % i, c, .45, i, .5) for i, c in enumerate(('#d8c49a', '#c8b488', '#d8c49a'))]
    box((6.24, .42, 1.02), (-1.02, Y + .20, .51), wdx, bev=.006)
    for j in range(3):
        for i in range(15): x = -3.92 + i * .414; z = .20 + j * .315; box((.395, .02, .295), (x, Y + .415, z), C[(i + j) % 3], bev=.005); box((.12, .006, .04), (x, Y + .428, z + .07), nm, bev=.001); cyl(.012, .02, (x + .15, Y + .435, z), st, (math.pi / 2, 0, 0), n=14, bev=.002)
    box((.80, .45, 1.85), (3.42, Y + .22, .925), wdz, bev=.006); [box((.375, .02, 1.72), (3.42 + s * .195, Y + .452, .95), wdz, bev=.005) for s in (-1, 1)]; [cyl(.012, .025, (3.42 + s * .04, Y + .475, 1.0), st, (math.pi / 2, 0, 0), n=14) for s in (-1, 1)]
    # 사물함 위 물건: 실내화 주머니, 화분, 책, 분필지우개털이
    PC = mun.PC; [mun.goods(-3.0 + i * 1.3, Y + .30, 1.02, 1.0, math.pi, 60 + i, .16) for i in range(4)]
    pot = plastic('pot', '#a8583a', .7); lf = leaf()
    for x in (-3.7, 1.82):
        cyl(.10, .17, (x, Y + .2, 1.105), pot, r2=.08, n=24, bev=.008)
        for i in range(30): a = R.random() * TAU; q = R.uniform(.08, .24); h = R.uniform(.1, .3); sheet(lambda u, v, a=a, q=q, h=h, x=x: Vector((x + math.cos(a) * q * v - math.sin(a) * (u - .5) * .05 * math.sin(v * 3.1), Y + .2 + math.sin(a) * q * v + math.cos(a) * (u - .5) * .05 * math.sin(v * 3.1), 1.18 + h * v * (1.6 - v))), 2, 6, lf)


def gyo_prop():
    """텔레비전 장, 선생님 책상, 풍금, 창가 책장"""
    hw, hl = W / 2, LF; wz = wood('pz', '#b27a42', '#7d4e24', 'z', .35, .6); wx = wood('px', '#b27a42', '#7d4e24', 'x', .35, .6, None, 4); wy = wood('py', '#b27a42', '#7d4e24', 'y', .35, .6, None, 7); st = steel('st'); dk = plastic('dk', '#2a2a2c', .4); scr = plastic('scr', '#26302e', .06, 2, .2)
    with rec() as r:   # 장 속 큰 텔레비전. 문 두 짝이 열려 있음
        box((.95, .62, .78), (0, 0, .39), wz, bev=.006); [box((.44, .02, .66), (s * .23, -.315, .40), wz, bev=.005) for s in (-1, 1)]; [cyl(.012, .02, (s * .04, -.335, .45), st, (math.pi / 2, 0, 0), n=12) for s in (-1, 1)]
        for s in (-1, 1): box((.03, .62, .95), (s * .46, 0, 1.25), wz, bev=.004); box((.03, .45, .90), (s * .60, -.50, 1.25), wz, (0, 0, s * .35), .004)
        box((.95, .62, .03), (0, 0, 1.73), wx, bev=.004); box((.95, .02, .95), (0, .30, 1.25), wx, bev=0); box((.84, .50, .76), (0, .02, 1.17), dk, bev=.02, seg=3)
        sheet(lambda u, v: Vector(((u - .5) * .68, -.236 - .018 * (1 - (2 * u - 1) ** 2) * (1 - (2 * v - 1) ** 2), 1.24 + (v - .5) * .51)), 14, 12, scr); box((.70, .02, .10), (0, -.235, .87), plastic('dk2', '#4a4a4c', .5), bev=.004); [cyl(.008, .012, (.18 + i * .035, -.25, .87), st, (math.pi / 2, 0, 0), n=10) for i in range(4)]; mun.goods(0, -.26, 1.745, .7, 0, 71, .12)
    move(r.o, (-3.40, hl - .55, 0), (0, 0, .42))
    with rec() as r:   # 선생님 책상
        box((1.4, .70, .04), (0, 0, .74), wx, bev=.008); [box((.42, .62, .70), (s * .46, .02, .36), wz, bev=.005) for s in (-1, 1)]; box((.5, .02, .45), (0, -.28, .48), wx, bev=.003); [box((.38, .015, .20), (.46, .335, z), wx, bev=.004) for z in (.17, .39, .60)]
        mun.goods(-.40, .08, .762, .5, math.pi, 72, .10); cyl(.045, .10, (.15, -.12, .81), plastic('cup', '#e8e4d8', .3), n=24); lathe([(0, .135), (.012, .135), (.014, .115), (.010, .11), (.020, .10), (.032, .06), (.042, .02), (.050, 0), (0, 0)], (.52, -.12, .762), metal('bell', '#b8904a', .3, .35, 4), 32); [box((.21, .29, .006), (.10 + i * .012, .14, .765 + i * .006), plastic('pp%d' % (i % 2), '#f4f0e4' if i % 2 else '#e4ecd8', .8), (0, 0, i * .09), .001, 1) for i in range(7)]; box((.05, .5, .03), (.45, .1, .775), wood('jh', '#d0a868', '#a07840', 'y', .3), (0, 0, .5), .003)
    move(r.o, (2.0, hl - 1.35, 0), (0, 0, math.pi))
    with rec() as r:   # 풍금
        wm = wood('om', '#7a4424', '#4a2612', 'x', .3, .7); box((1.02, .42, .72), (0, 0, .40), wm, bev=.01); box((1.06, .52, .03), (0, -.04, .77), wm, bev=.006); box((1.02, .26, .16), (0, .08, .86), wm, bev=.008); box((.9, .02, .22), (0, .02, 1.02), wm, (-.25, 0, 0), .004); wk = plastic('wk', '#f2eee0', .25); bk = plastic('bk', '#1a1816', .3)
        [box((.0215, .15, .018), (-.43 + i * .0235, -.215, .795), wk, bev=.002, seg=1) for i in range(37)]; [box((.012, .09, .016), (-.418 + i * .0235, -.185, .808), bk, bev=.002, seg=1) for i in range(36) if i % 7 not in (2, 6)]; [box((.16, .20, .02), (s * .12, -.24, .10), bk, (.5, 0, 0), .004) for s in (-1, 1)]
    move(r.o, (hw - .32, 1.05, 0), (0, 0, -math.pi / 2))
    for y in WY:   # 창가 낮은 책장
        for z in (.05, .42, .78): box((.30, 2.2, .025), (-hw + .17, y, z), wy, bev=.003)
        for q in (-1.1, -.37, .37, 1.1): box((.30, .025, .75), (-hw + .17, y + q, .42), wz, bev=.003)
        for i, q in enumerate((-.735, 0, .735)): [mun.goods(-hw + .30, y + q, z, .66, math.pi / 2, int(100 + y * 10 + i * 3 + z * 7), .26) for z in (.063, .433)]
    lf = leaf(); pot = plastic('pot', '#a8583a', .7); po2 = plastic('pot2', '#e4dcc8', .4)
    for i, y in enumerate((-3.5, -2.9, -2.0, .4, 1.0, 2.1, 3.3, -6.1, -5.2, -4.5)):
        s = (.8, 1.1, .9)[i % 3]; cyl(.09 * s, .15 * s, (-hw + .17, y, .793 + .075 * s), (pot, po2)[i % 2], r2=.07 * s, n=22, bev=.006)
        for k in range(24): a = R.random() * TAU; q = R.uniform(.05, .20) * s; h = R.uniform(.08, .32) * s; sheet(lambda u, v, a=a, q=q, h=h, y=y, s=s: Vector((-hw + .17 + math.cos(a) * q * v * .7 - math.sin(a) * (u - .5) * .045 * math.sin(v * 3.1), y + math.sin(a) * q * v + math.cos(a) * (u - .5) * .045 * math.sin(v * 3.1), .79 + .14 * s + h * v * (1.6 - v))), 2, 5, lf)


def gyo_curt():
    """옥색 커튼. 창마다 양쪽으로 걷어 둠"""
    g = Graph('cu'); x, y, z = g.xyz(); n = g.noise(200, 3, .7); m = g.noise(2, 5); c = g.done(g.mix(g.mix('#a9d2c8', '#8fbcb2', g.step(m, .35, .7)), '#c4e0d4', n * .4), .9, 0, n * .2, .002, 0); X = -W / 2 + .07; st = steel('st')
    tube([(X, -LB + .1, 2.72), (X, LF - .1, 2.72)], .012, st, 8)
    for i, wy in enumerate(WY):
        for s in (-1, 1):
            e = wy + s * (WW / 2 + .10); sh = R.random() * 9
            def f(u, v, e=e, s=s, sh=sh): sp = .42 * (1 - .55 * math.exp(-((v - .60) / .16) ** 2)) + .05 * v; q = e - s * (u * sp) - s * .02; wv = math.sin(u * 9 * TAU / 1.6 + sh + .5 * math.sin(v * 4)) * (.030 + .016 * v); return Vector((X + wv + .01 * mnoise.noise(Vector((u * 3, v * 3, sh))), q, 2.70 - v * 1.86))
            sheet(f, 64, 26, c, .003); tube([Vector((X + math.cos(t) * .055, e - s * (.10 + .0) + math.sin(t) * .105, 1.585 + .02 * math.sin(t))) for t in [k / 24 * TAU for k in range(25)]], .010, c, 6, 0, False)


def desk():
    """1인용 책상. 나무 판에 연회색 쇠파이프, 아래 책 넣는 칸. 칼자국이랑 낙서"""
    g = Graph('dt'); x, y, z = g.xyz(); gr = g.noise(1, 5, .62, v=g.sc((2.2, 34, 34), v=g.warp(.02, 3))); fi = g.noise(1, 4, .7, v=g.sc((7, 210, 210))); mid = g.noise(5, 5); col = g.mix('#d3a468', '#b07f45', g.step(gr, .34, .66)); col = g.mix(col, '#8a5a2c', g.step(fi, .58, .76) * .35); col = g.mix(col, '#e4c08a', g.step(mid, .52, .72) * .35)
    sc = g.step(g.noise(1, 3, .6, v=g.sc((70, 6, 1), v=g.warp(.10, 7))), .71, .75); sc2 = g.step(g.noise(1, 3, .6, v=g.sc((5, 80, 1), off=(4, 2, 0), v=g.warp(.08, 9))), .72, .76); col = g.mix(col, '#7a5028', g.mx(sc, sc2) * .55); ink = g.step(g.cell(9), .045, .03); col = g.mix(col, '#2a3a7a', ink * .7); ed = g.edge(.004, 60, .46, .68); col = g.mix(col, '#7a4c22', g.sat(ed) * .55); col = g.mix(col, '#4a2e16', g.step(g.dirt(.03), .4, .95) * .5)
    tp = g.done(col, .38 + mid * .12 + g.mx(sc, sc2) * .2, 0, gr * .10 - g.mx(sc, sc2) * .5 - ink * .1, .0012, .003); st = metal('dp', '#b9beb8', .5, .42, 3, .4, 1.0); fo = plastic('df', '#2a2a2a', .7)
    box((.60, .40, .022), (0, 0, .669), tp, bev=.006, seg=3); box((.54, .32, .004), (0, 0, .555), st, bev=.001); [box((.004, .32, .10), (s * .27, 0, .605), st, bev=.001) for s in (-1, 1)]; box((.54, .004, .10), (0, .16, .605), st, bev=.001); box((.42, .006, .035), (0, -.195, .56), st, bev=.002) if False else None
    for s in (-1, 1): tube([(s * .275, -.17, .655), (s * .275, -.17, .02)], .0125, st, 12); tube([(s * .275, .17, .655), (s * .275, .17, .02)], .0125, st, 12); tube([(s * .275, -.17, .10), (s * .275, .17, .10)], .010, st, 10); [cyl(.016, .025, (s * .275, y_, .0125), fo, n=14, bev=.003) for y_ in (-.17, .17)]; tube([(s * .285, -.10, .60), (s * .315, -.10, .59), (s * .315, -.10, .565)], .004, st, 6)
    tube([(-.275, .17, .16), (.275, .17, .16)], .010, st, 10); [cyl(.005, .003, (sx * .25, sy * .165, .6815), steel('sc'), n=10, bev=.0008) for sx in (-1, 1) for sy in (-1, 1)]


def chair():
    st = metal('dp', '#b9beb8', .5, .42, 3, .4, 1.0); fo = plastic('df', '#2a2a2a', .7); wd = wood('cw', '#c99a5e', '#94652f', 'x', .38, 1.1)
    sheet(lambda u, v: Vector(((u - .5) * .37 * (1 - .06 * v), .02 + (v - .5) * -.36, .392 + .016 * (2 * u - 1) ** 2 - .012 * math.sin(v * math.pi) - .02 * max(0, (.15 - v) / .15) ** 2 * 0)), 20, 16, wd, .011); sheet(lambda u, v: Vector(((u - .5) * .36, -.195 - v * .035 + .022 * (1 - (2 * u - 1) ** 2) * -1 + .02, .565 + v * .155 - .02 * (2 * u - 1) ** 4 * v)), 20, 8, wd, .010)
    for s in (-1, 1): tube([(s * .165, .185, .02), (s * .165, .185, .30), (s * .165, .155, .372), (s * .165, .05, .378), (s * .165, -.12, .378), (s * .165, -.165, .40), (s * .165, -.205, .56), (s * .165, -.222, .72)], .0115, st, 12, 4); tube([(s * .165, -.08, .376), (s * .172, -.19, .02)], .0115, st, 12); tube([(s * .167, .185, .14), (s * .170, -.155, .14)], .009, st, 10); [cyl(.015, .025, (s * (.165 if y > 0 else .172), y, .0125), fo, n=14, bev=.003) for y in (.185, -.19)]
    tube([(-.17, -.145, .20), (.17, -.145, .20)], .009, st, 10)


def gyo_out():
    """창밖. 운동장이랑 나무, 아파트. 환해서 흐릿하게 보임"""
    gd = concrete('yd', '#d8c098', '#c0a878', 5, .3); obj('yd', [(-60, -40, -4.2), (-W / 2 - .4, -40, -4.2), (-W / 2 - .4, 40, -4.2), (-60, 40, -4.2)], [(0, 1, 2, 3)], gd, False); con = plaster('ap', '#e8e2d2', '#d8cfb8', 4, .5, 2, 40); wf = plastic('aw', '#8aa0ac', .2)
    for i, (x, y, w, h) in enumerate(((-58, -26, 16, 30), (-64, 0, 18, 36), (-58, 24, 16, 30))):
        box((9, w, h), (x, y, h / 2 - 5), con, bev=0)
        for f in range(int(h / 2.8) - 1): [box((.2, 2.6, 1.5), (x + 4.55, y - w / 2 + 2 + k * 3.2, -2 + f * 2.8), wf, bev=0) for k in range(int(w / 3.2))]
    wl = plaster('yw', '#c98f70', '#6fa58a', .5, .5, 3, 2); box((.3, 80, 1.6), (-42, 0, -3.4), wl, bev=0); wh = plastic('gp', '#f0f0ea', .5); [tube([(x, y, -4.2), (x, y, -1.9)], .07, wh, 8) for x in (-34,) for y in (-3, 3)]; tube([(-34, -3, -1.9), (-34, 3, -1.9)], .07, wh, 8)


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); R.seed(3); mun.R.seed(5)
    if what == 'gyo_fl':
        m = planks(); o = mun.ground.flat(-W / 2 - .05, W / 2 + .3, -LB - .05, LF + .05, 0, m, what, .12, .0)
        if prev: preview(A[-1], (0, -2.4, 1.3), (0, .6, 0), 54, (1000, 600), 20)
        else: mun.ground.bake_flat(o, what, 4096, 4096, 8); one_material(o, what); export(what, [o])
    else:
        globals()[what](); o = join(what); soft(o)
        cam = {'gyo': ((2.6, -6.2, 1.9), (-1.6, 3, 1.1), 74), 'gyo_back': ((.6, -1.6, 1.5), (-.6, -6.8, 1.1), 78), 'gyo_prop': ((.8, -1.6, 1.8), (-.8, 3.0, .7), 78), 'gyo_curt': ((0, -.5, 1.5), (-3.6, .6, 1.6), 74), 'gyo_out': ((-3, 0, 1.5), (-40, 0, 2), 70), 'desk': ((.7, -.9, 1.15), (0, 0, .42), 46), 'chair': ((.7, .9, .95), (0, 0, .36), 46)}[what]
        if prev:
            if what == 'gyo': [setattr(l.data, 'energy', 160) for l in [bpy.data.objects.new('p', bpy.data.lights.new('p', 'POINT'))] if not bpy.context.collection.objects.link(l) and not setattr(l, 'location', (0, -.5, 2.4))]
            preview(A[-1], *cam, (1000, 680), 20, sun=(-.75, -.35, .5) if what != 'gyo_out' else (.6, -.5, .6), power=3)
        else: bake(o, what, {'desk': 2048, 'chair': 1024, 'gyo_curt': 1024, 'gyo_out': 1024}.get(what, 4096), 8, floor=what in ('desk', 'chair', 'gyo_prop', 'gyo_back')); one_material(o, what); export(what, [o])
