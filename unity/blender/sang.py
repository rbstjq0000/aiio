# 은하상가. 단지 앞 이 층 상가. 앞이 y=0, 보는 쪽이 -y, 안이 +y. 슈퍼가 가운데(-3.9~3.9)
# 왼쪽부터 약국 -15.9, 비디오 -11.9, 분식 -7.9, 슈퍼 -3.9, 계단실 3.9, 오락실 6.9, 세탁소 11.9, 끝 15.9
# sgA 건물 몸통이랑 이 층, sgF 일 층 앞(문, 창), sgS 간판, sgI 슈퍼 안, sgV 비디오 가게 안, sgT 계단실(왼쪽은 지하 PC방, 오른쪽은 이 층), sgP 분식 앞이랑 살림, sgW 차양, sgQ 유리, sgc 비디오 한 개(조각)
# 미리 보기: PV=폴더 ./run.sh sang.py sgA ...   뽑기: ./run.sh sang.py sgA ...   그림: python -X utf8 labels10.py
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from danji import *
import props
from props import ALONE, part, split
R = random.Random(31); X = 15.9; DP = 10.0; Z0 = 2.72; ZB = 3.72; ZT = 6.75; COL = (-15.75, -11.9, -7.9, -3.9, 3.9, 6.9, 11.9, 15.75)
FR = {'V': (-11.72, -8.08), 'B': (-7.72, -4.08), 'S': (-3.72, 3.72), 'T': (4.08, 6.72), 'O': (7.08, 11.72), 'P': (-15.55, -12.08), 'L': (12.08, 15.55)}


def tiles(name, c, mo, w=.20, h=.065, seed=0, off=0):
    """손바닥만 한 외벽 타일. 몇 장은 색이 다르고, 줄눈에 때, 창 밑으로 물 흐른 자국"""
    g = Graph(name); x, y, z = g.xyz(); b = g.n('TexBrick', offset=off, squash=1.0); g.put(g.vec(x + y, z, 0), b.inputs['Vector']); b.inputs['Scale'].default_value = 1.0
    for k, q in (('Mortar Size', .0035), ('Mortar Smooth', .1), ('Brick Width', w), ('Row Height', h), ('Bias', 0)): b.inputs[k].default_value = q
    b.inputs['Color1'].default_value = (0, 0, 0, 1); b.inputs['Color2'].default_value = (1, 1, 1, 1); b.inputs['Mortar'].default_value = (.5, .5, .5, 1); r, _, _ = g.xyz(So(g, b.outputs[0])); m = So(g, b.outputs[1])
    mid = g.noise(2.6, 5, .65, v=g.sc((1, 1, 1), off=(seed, 0, 0))); f = g.noise(70, 3, .7); col = g.mix(c, g.mix(c, '#6a5a48', .16), r); col = g.mix(col, g.mix(c, '#ffffff', .35), g.step(r, .90, .95) * .55); col = g.mix(col, mo, m * .85)
    dr = g.noise(1, 5, .65, v=g.sc((3.6, 3.6, .20))); col = g.mix(col, '#5a4c3c', g.step(dr, .55, .78) * .34); col = g.mix(col, '#4a3e30', g.step(z + (mid - .5) * .4, .45, .0) * .45); col = g.mix(col, '#2e2620', g.step(g.dirt(.12), .3, .9) * .5)
    return g.done(col, .34 + mid * .25 + m * .4, 0, (1 - m) + f * .1, .003, 0)
def tl(): return M('til', tiles, '#d9cdb4', '#9a8f7e')
def tb(): return M('tib', tiles, '#9a5a44', '#8a7c6c', .20, .065, 4, .5)
def al(): return M('alu', metal, '#b9bdbd', .06, .34, 3, .3, .3)
def wh(): return M('whp', plastic, '#e2e0d6', .4, 5, .6)
def sh(): return M('shs', metal, '#b9bdbe', .06, .22, 3, .2, .2)
def clean(name, c, rough=.3, seed=0, dirt=.3):
    """얼룩이 거의 없는 면. 유리랑 실내 벽"""
    g = Graph(name); mid = g.noise(1.6, 4, v=g.sc((1, 1, 1), off=(seed, 0, 0))); f = g.noise(80, 3, .7); col = g.mix(c, g.mix(c, '#ffffff', .08), g.step(mid, .4, .7)); col = g.mix(col, '#2e261e', g.step(g.dirt(.12), .3, .9) * dirt); return g.done(col, rough + mid * .06, 0, f * .1, .0006, 0)
def dg(): return M('dgl', clean, '#1e2a32', .05, 3, .15)
def P_(n, c, r=.45, d=.4): return M(n, plastic, c, r, sum(map(ord, n)) % 50, d)
def SG(k, x0, x1, w, h, loc, rot=(0, 0, 0), nu=12): return card(w, h, loc, M('sgn', label, 'sgn.png', .28, aged=.22, rim=0), rot, (x0 / 2048, 1 - (k + 1) / 8, x1 / 2048, 1 - k / 8), nu=nu, nv=4)
def PG(k, w, h, loc, rot=(0, 0, 0), curl=0): u = mun.cell(k); return card(w, h, loc, M('sgp', label, 'sgp.png', .45, aged=.16), rot, u, curl=curl, nu=4, nv=4)
def SP(k, u0, w, h, loc, rot=(0, 0, 0)): return card(w, h, loc, M('sgs', label, 'sgs.png', .35, aged=.10, rim=.1), rot, (u0, 1 - (k + 1) / 8, u0 + w * .305, 1 - k / 8), nu=2, nv=1)


def sgA():
    """이 층이랑 옥상. 크림색 타일에 밤색 띠"""
    t, b, c = tl(), tb(), con(); w2 = [(-13.8, 2.3), (-10.4, 2.0), (-7.6, 2.0), (-4.4, 2.4), (-1.3, 2.4), (1.8, 2.4), (5.4, 1.5), (8.3, 2.0), (10.8, 2.0), (13.8, 2.3)]
    f = box((2 * X, DP, ZT - Z0), (0, DP / 2, (ZT + Z0) / 2), t, bev=0); bm = bmesh.new(); bm.from_mesh(f.data); bmesh.ops.delete(bm, geom=[q for q in bm.faces if q.normal.z < -.9], context='FACES'); bm.to_mesh(f.data); bm.free()
    box((2 * X + .1, .14, .34), (0, -.02, 4.02), b, bev=.01); box((2 * X + .1, .14, .30), (0, -.02, 6.42), b, bev=.01)
    for s in (-1, 1): box((.20, DP, Z0), (s * (X - .10), DP / 2, Z0 / 2), t, bev=0); box((.12, DP, .34), (s * X, DP / 2, 4.02), b, bev=.01)
    for y in (.0, DP): box((2 * X + .2, .22, .62), (0, y, ZT + .31), t, bev=.01); box((2 * X + .34, .34, .08), (0, y, ZT + .65), c, bev=.015)
    for s in (-1, 1): box((.22, DP, .62), (s * X, DP / 2, ZT + .31), t, bev=.01); box((.34, DP, .08), (s * X, DP / 2, ZT + .65), c, bev=.015)
    for x in COL: box((.36, .26, Z0), (x, .02, Z0 / 2), b, bev=.012); box((.42, .32, .16), (x, .0, .08), c, bev=.012)
    # 이 층 창. 태권도는 창마다 글씨, 피아노랑 속셈은 이름만
    for i, (x, w) in enumerate(w2): win(x, 5.22, w, 1.45, False, -.02, al(), 3 if w > 1.8 else 2, wh() if i % 4 == 2 else None)
    rd, wt_ = P_('rdl', '#d0241c', .4, .2), P_('wtl', '#f2f0ea', .4, .2)
    for x, s in ((-10.4, '태권'), (-7.6, '도장'), (-4.4, '합기'), (-1.3, '줄넘기')): txt(s, .62 if len(s) < 3 else .46, (x, -.10, 5.24), wt_)
    for x, s in ((8.3, '피아노'), (10.8, '리코더')): txt(s, .44, (x, -.10, 5.24), wt_)
    txt('속셈', .60, (1.8, -.10, 5.24), P_('yll', '#f0c22a', .4, .2)); txt('미술', .56, (13.8, -.10, 5.24), wt_)
    for x, z in ((-12.1, 4.55), (-2.85, 4.55), (3.75, 4.55), (6.9, 4.6), (12.2, 4.55)): ac(x, z + .15); [box((.04, .34, .04), (x + s * .3, -.18, z - .15), st(), bev=.003) for s in (-1, 1)]; pipe([(x + .3, -.2, z + .1), (x + .46, -.06, z + .3), (x + .46, -.05, z + .9)], .016, wh(), 8)
    for x in (-15.55, -5.9, 3.55, 15.55): pipe([(x, -.12, .1), (x, -.12, 6.7)], .045, M('pvc', metal, '#a8aaa2', .3, .5, 2), 12); [box((.14, .10, .035), (x, -.09, z), st(), bev=.004) for z in (1.6, 4.4, 5.9)]
    # 이 층 간판
    for k, x0, x1, x, w in ((4, 0, 1023, -9.0, 3.7), (5, 0, 1023, .3, 3.7), (4, 1024, 2048, 9.6, 3.7), (5, 1024, 2048, 13.75, 3.3)): h = w / 4; z = ZT + .27; box((w + .06, .14, h * .82), (x, -.20, z), sh(), bev=.01); SG(k, x0, x1, w, h * .78, (x, -.275, z))
    # 옥상: 파란 물탱크, 계단 머리, 안테나, 환풍기
    box((3.2, 3.0, 2.3), (5.4, 6.2, ZT + 1.15), t, bev=.02); box((3.5, 3.3, .14), (5.4, 6.2, ZT + 2.36), c, bev=.02); bl = P_('btk', '#2a64b0', .35, .5); lathe([(0, 0), (.95, 0), (1.0, .1), (1.0, 1.5), (.9, 1.7), (.3, 1.85), (.3, 1.95), (0, 1.95)], (-2.5, 6.5, ZT + .5), bl, 40); [box((.16, 2.0, .5), (-2.5 + s * .6, 6.5, ZT + .25), c, bev=.01) for s in (-1, 1)]
    for x in (-12, 9.5): pipe([(x, 4, ZT), (x, 4, ZT + 2.4)], .02, st()); [pipe([(x - .4 + i * .05, 3.5 + i * .2, ZT + 2.2), (x + .4 - i * .05, 3.5 + i * .2, ZT + 2.2)], .008, st(), 5) for i in range(6)]; pipe([(x, 3.45, ZT + 2.2), (x, 4.55, ZT + 2.2)], .010, st(), 6)


def door(x, w, m, h=2.10, z0=.0, glass=True, y=.10):
    for s in (-1, 1): box((.07, .07, h), (x + s * (w / 2 - .035), y, z0 + h / 2), m, bev=.006)
    for z in (.10, h - .035, .95): box((w, .07, .20 if z < .2 else .07), (x, y, z0 + z), m, bev=.006)
    if glass: box((w - .1, .012, h - .1), (x, y + .01, z0 + h / 2), dg(), bev=0)
    box((.03, .06, .34), (x + w / 2 - .12, y - .06, z0 + 1.02), sh(), bev=.008)
def pane(x0, x1, z0, z1, n, m, y=.10, glass=True):
    if glass: box((x1 - x0, .012, z1 - z0), ((x0 + x1) / 2, y + .01, (z0 + z1) / 2), dg(), bev=0)
    for i in range(n + 1): box((.06, .07, z1 - z0), (x0 + (x1 - x0) * i / n, y, (z0 + z1) / 2), m, bev=.006)
    for z in (z0, z1): box((x1 - x0 + .06, .08, .06), ((x0 + x1) / 2, y, z), m, bev=.006)
def sgF():
    """일 층 앞. 알루미늄 문이랑 창. 슈퍼랑 비디오 문 쪽은 뚫려 있음"""
    a, b, c, w = al(), tb(), con(), wh()
    for k, (x0, x1) in FR.items(): box((x1 - x0 + .1, .20, .10), ((x0 + x1) / 2, .10, Z0 - .05), a, bev=.006); (box((x1 - x0 + .1, .12, .06), ((x0 + x1) / 2, .08, .03), c, bev=.008) if k not in 'TV' else None)
    # 슈퍼: 미닫이 다섯 짝. 가운데 두 짝은 열어 둠
    y = .10
    for i, (x0, x1, yy) in enumerate(((-3.68, -2.2, y), (-2.2, -.95, y), (-1.2, -.05, y + .09), (1.2, 2.35, y + .09), (2.2, 3.68, y))): pane(x0, x1, .10, 2.58, 1, a, yy, False); box((x1 - x0, .06, .09), ((x0 + x1) / 2, yy, .92), a, bev=.006)
    PG(11, .62, .62, (-2.94, y - .042, 1.62)); PG(14, .44, .44, (2.95, y - .042, 1.75), (0, .02, 0)); PG(12, .36, .36, (2.52, y - .042, 1.20), (0, -.03, 0))
    # 분식: 낮은 벽에 창, 문
    x0, x1 = FR['B']; box((2.3, .16, .85), (x0 + 1.15, .10, .425), b, bev=.01); pane(x0, x0 + 2.3, .88, 2.60, 3, a); door(x0 + 2.98, 1.18, a, 2.58); PG(10, .58, .58, (x0 + .42, .045, 1.72)); PG(10, .40, .40, (x0 + 2.98, .055, 1.52), (0, .03, 0)); rd = P_('wtl', '#f2f0ea', .4, .2); [txt(s, .20, (x0 + 1.15 + i * .76, .052, 2.20), rd) for i, s in enumerate(('떡볶이', '튀김'))]; [txt(s, .20, (x0 + 1.15 + i * .76, .052, 1.86), rd) for i, s in enumerate(('순대', '라면'))]
    # 비디오: 창에 포스터가 빽빽. 문은 안으로 열어 둠
    x0, x1 = FR['V']; box((2.3, .16, .45), (x0 + 1.15, .10, .225), b, bev=.01); pane(x0, x0 + 2.3, .48, 2.60, 2, a); [PG((i * 5 + j * 3) % 9, .52, .66, (x0 + .30 + i * .56, .040 - (i + j) % 2 * .004, 2.18 - j * .70), (0, R.uniform(-.03, .03), 0)) for i in range(4) for j in range(2)]; PG(9, .44, .50, (x0 + .30, .038, .80)); PG(2, .44, .50, (x0 + .90, .038, .79)); PG(6, .44, .50, (x0 + 1.46, .038, .80), (0, .03, 0)); PG(4, .44, .50, (x0 + 1.98, .038, .80))
    box((.07, .10, 2.6), (x0 + 2.40, .10, 1.3), a, bev=.006); box((.07, .10, 2.6), (x1 - .04, .10, 1.3), a, bev=.006); pane(x0 + 2.40, x1 - .04, 2.16, 2.60, 1, a)
    with rec() as r: door(0, 1.10, a, 2.10, .02, y=0); PG(3, .40, .52, (-.02, -.045, 1.52)); PG(5, .40, .52, (-.02, .055, 1.52), (0, 0, pi))
    move(r.o, (x1 - .08, .70, 0), (0, 0, pi / 2))
    # 계단실: 문틀만
    x0, x1 = FR['T']; box((.08, .16, 2.6), (x0 + .02, .10, 1.3), a, bev=.006); box((.08, .16, 2.6), (x1 - .02, .10, 1.3), a, bev=.006)
    # 오락실: 까만 창에 불빛 필름, 문 두 짝
    x0, x1 = FR['O']; box((2.9, .16, .45), (x0 + 1.45, .10, .225), b, bev=.01); pane(x0, x0 + 2.9, .48, 2.60, 3, a); mg, ye, sk_ = P_('mgf', '#c81e62', .35, .2), P_('yef', '#f0c22a', .35, .2), P_('skf', '#2a86d8', .35, .2); [box((.88, .006, .16), (x0 + .49 + i * .965, .092, .62 + j * .16), (mg, ye, sk_)[j], bev=0) for i in range(3) for j in range(3)]; [txt(s, .36, (x0 + .49 + i * .965, .085, 1.62), ye) for i, s in enumerate(('오', '락', '실'))]; PG(13, .46, .46, (x0 + .49, .050, 2.24)); door(x0 + 3.36, .86, a, 2.58); door(x0 + 4.20, .86, a, 2.58); PG(13, .38, .38, (x0 + 3.34, .058, 1.55))
    # 세탁소랑 약국
    x0, x1 = FR['L']; pane(x0, x0 + 2.2, .12, 2.60, 2, a); door(x0 + 2.85, 1.2, a, 2.58); bl = P_('skf', '#2a86d8', .35, .2); [txt(s, .26, (x0 + 1.1, .05, 2.2 - i * .4), bl) for i, s in enumerate(('드라이', '와이셔츠', '수선'))]
    x0, x1 = FR['P']; pane(x0, x0 + 2.2, .12, 2.60, 2, a); door(x0 + 2.85, 1.2, a, 2.58); [txt(s, .52, (x0 + .55 + i * 1.1, .05, 1.7), P_('wtl', '#f2f0ea', .4, .2)) for i, s in enumerate(('약', '국'))]; [box((w_, .006, h_), (x0 + 2.85, .05, 1.6), P_('grc', '#2a9a5a', .4, .2), bev=0) for w_, h_ in ((.36, .12), (.12, .36))]
    # 셔터 통이랑 소화전
    [box((x1 - x0 + .06, .20, .20), ((x0 + x1) / 2, .02, Z0 + .02), M('shb', metal, '#a4a8a8', .3, .4, 6, .4, .4), bev=.012) for k, (x0, x1) in FR.items() if k not in 'T']


def sgS():
    fr_ = M('sfr', metal, '#c6c8c4', .15, .4, 3, .4, .4); z = 3.32
    def pl(k, x0, x1, x, w, h=.90): box((w + .06, .20, h + .06), (x, -.12, z), fr_, bev=.012); SG(k, x0, x1, w, h, (x, -.224, z), nu=20)
    pl(0, 0, 2048, 0, 7.45); pl(1, 0, 1023, -5.9, 3.75); pl(1, 1024, 2048, -9.9, 3.75); pl(2, 0, 1280, 9.4, 4.75); pl(2, 1280, 2048, 5.4, 2.8); pl(3, 1024, 2048, -13.85, 3.75); pl(3, 0, 1023, 13.85, 3.75)
    # 옆으로 튀어나온 것: 지하 PC방, 상가 이름
    for x, k, a, b_, zc in ((3.9, 6, 1024, 2048, 4.9), (-11.9, 4, 0, 1023, 5.2)):
        with rec() as r: box((1.7, .16, .52), (0, 0, 0), fr_, bev=.01); [SG(k, a, b_, 1.64, .46, (0, s * -.085, 0), (0, 0, 0 if s > 0 else pi), 4) for s in (-1, 1)]
        move(r.o, (x, -.92, zc), (0, 0, pi / 2)); [box((.03, .3, .03), (x, -.10, zc + s * .18), st(), bev=.004) for s in (-1, 1)]


def rack(x, y, z, w, a, k, rows, d=.17, h=.235, m=None):
    """비디오 꽂은 선반. 앞이 a 방향"""
    m = m or P_('rk', '#d8d2c0', .5, .4)
    with rec() as r:
        box((w, .02, rows * h + .06), (0, d / 2, rows * h / 2), m, bev=0)
        for i in range(rows + 1): box((w, d, .018), (0, 0, i * h), m, bev=.003)
        for i in range(max(2, int(w / .9)) + 1): box((.02, d, rows * h), (-w / 2 + i * w / max(2, int(w / .9)), 0, rows * h / 2), m, bev=.003)
        for i in range(rows):
            n = max(2, int(w / .9)); q = w / n
            for j in range(n):
                x0 = -w / 2 + j * q + .02; L = q - .04; e = R.choice((0, 0, .06, .14, .22)); zz = i * h + .009
                if R.random() < .16 and i >= rows // 2: [box((.11, .026, .19), (x0 + .08 + p * .15, -.03, zz + .098), P_('bkc', '#1a1a1e', .4), (-.12, 0, 0), bev=.002) and PG(R.randrange(9), .104, .186, (x0 + .08 + p * .15, -.0445, zz + .098), (-.12, 0, 0)) for p in range(int(L / .15))]
                else: box((L - e, .10, .187), (x0 + (L - e) / 2, .0, zz + .094), P_('bkc', '#1a1a1e', .4), bev=0); SP((i + j * 3 + k) % 8, R.random() * .6, L - e, .187, (x0 + (L - e) / 2, -.0515, zz + .094)); (box((.028, .10, .187), (x0 + L - e + .035, 0, zz + .09), P_('bkc', '#1a1a1e', .4), (0, .30, 0), bev=.002) if e > .1 else None)
    move(r.o, (x, y, z), (0, 0, a))
def sgV():
    """비디오 가게 안. 벽마다 비디오, 가운데 낮은 선반에 만화책, 안쪽에 계산대"""
    x0, x1 = FR['V'][0] - .06, FR['V'][1] + .06; Y = 5.2; wl = M('vwl', clean, '#c8d2cc', .7, 3, .5); fl = M('vfl', clean, '#958f80', .32, 6, .6); cx = (x0 + x1) / 2; w = x1 - x0
    box((w, Y, .06), (cx, Y / 2, .0), fl, bev=0); box((w, Y, .06), (cx, Y / 2, 2.74), wl, bev=0); box((w, .08, 2.7), (cx, Y, 1.35), wl, bev=0); [box((.08, Y, 2.7), (x, Y / 2, 1.35), wl, bev=0) for x in (x0, x1)]
    rack(x0 + .14, 2.6, .10, 4.4, -pi / 2 + pi, 0, 9); rack(x1 - .14, 3.1, .10, 3.2, -pi / 2, 3, 9); rack(cx - .55, Y - .14, .10, 2.3, 0, 5, 9)
    rack(cx - .45, 2.35, .06, 1.7, pi, 2, 4, .2); rack(cx - .45, 2.62, .06, 1.7, 0, 6, 4, .2); box((1.74, .5, .02), (cx - .45, 2.485, 1.03), P_('rk', '#d8d2c0', .5, .4), bev=.004)
    # 계산대: 컴퓨터, 되감는 기계, 검은 비닐봉지, 천장 텔레비전
    wd = M('vwd', wood, '#8a6644', '#5a3e26', 'x', .4, .3); box((1.15, .45, .95), (x1 - .66, Y - .95, .475), wd, bev=.01); box((1.22, .52, .03), (x1 - .66, Y - .95, .965), P_('vtp', '#cfc6b0', .3), bev=.006); box((.34, .32, .30), (x1 - .36, Y - .90, 1.16), P_('vpc', '#d2cbb4', .5), bev=.03, seg=3); box((.27, .008, .20), (x1 - .36, Y - 1.065, 1.17), dg(), bev=0); box((.20, .26, .08), (x1 - .95, Y - .92, 1.02), P_('rew', '#c8281e', .3), bev=.02, seg=3); PG(9, .34, .40, (x1 - .70, Y - 1.19, .62)); [box((.20, .11, .05 + .0), (x1 - 1.10 + .2 * (i % 2), Y - 1.12, 1.0 + i * .028), P_('bkc', '#1a1a1e', .4), (0, 0, R.uniform(-.2, .2)), bev=.002) for i in range(3)]
    box((.48, .42, .42), (x0 + .5, Y - .5, 2.45), P_('tvk', '#24242a', .35), (.22, 0, .6), bev=.03, seg=3); [PG(k, .40, .52, (x, y, 2.45), (0, 0, a)) for k, x, y, a in ((0, x1 - .05, .85, -pi / 2), (7, x1 - .05, 1.30, -pi / 2), (8, x0 + .05, .28, pi / 2))]
    box((.26, 1.2, .06), (cx, 2.5, 2.70), wh(), bev=.01); [cyl(.016, 1.14, (cx + s * .06, 2.5, 2.655), M('gw', glow, '#f4f8fd'), (pi / 2, 0, 0)) for s in (-1, 1)]


def sgI():
    """슈퍼 안. 뒷벽은 shelf가 채움. 음료 냉장고, 낮은 매대 둘, 계산대"""
    x0, x1 = -3.8, 3.8; Y = 4.85; wl = M('iwl', clean, '#d8d6c8', .7, 3, .5); fl = M('ifl', clean, '#a39c8c', .30, 6, .6)
    box((7.6, Y, .06), (0, Y / 2, .0), fl, bev=0); box((7.6, Y, .06), (0, Y / 2, 2.74), wl, bev=0); box((7.6, .08, 2.7), (0, Y, 1.35), wl, bev=0); [box((.08, Y, 2.7), (x, Y / 2, 1.35), wl, bev=0) for x in (x0, x1)]
    for x in (-1.9, 1.9): box((.26, 1.25, .06), (x, 2.2, 2.70), wh(), bev=.01); [cyl(.016, 1.18, (x + s * .06, 2.2, 2.655), M('gw', glow, '#f4f8fd'), (pi / 2, 0, 0)) for s in (-1, 1)]
    # 음료 냉장고 두 짝
    for q in (1.2, 2.1):
        with rec() as r:
            box((.86, .05, 2.0), (0, .30, 1.0), wh(), bev=.01); [box((.05, .62, 2.0), (s * .41, 0, 1.0), wh(), bev=.01) for s in (-1, 1)]; box((.86, .64, .24), (0, 0, .12), wh(), bev=.02); box((.86, .64, .26), (0, 0, 1.90), P_('rfh', '#1a5ad0', .3), bev=.02); box((.72, .02, 1.5), (0, .26, 1.0), M('gw', glow, '#f4f8fd'), bev=0)
            for i in range(4): z = .30 + i * .36; box((.76, .5, .012), (0, 0, z), al(), bev=0); [cyl(.033, .125, (-.32 + j * .078, -.18, z + .07), P_('cn%d' % ((i * 3 + j // 3) % 6), ('#d8281e', '#1a7a3a', '#e8b01a', '#2a5ad0', '#e86a1a', '#e8e4da')[(i * 3 + j // 3) % 6], .25), n=14, bev=.004) if i % 2 else cyl(.030, .22, (-.32 + j * .078, -.18, z + .115), P_('pt%d' % (j // 3 % 3), ('#e87a1a', '#7ac83a', '#d8e8f0')[j // 3 % 3], .15), r2=.018, n=14, bev=.004) for j in range(9)]
        move(r.o, (x1 - .40, q, 0), (0, 0, -pi / 2))
    # 매대
    for x in (-1.55, .55):
        with rec() as r:
            box((.03, 1.9, 1.25), (0, 0, .62), wh(), bev=.004)
            for s in (-1, 1):
                for i in range(4):
                    z = .10 + i * .30; box((.30, 1.9, .02), (s * .16, 0, z), wh(), bev=.003); y = -.86
                    while y < .84:
                        if i >= 2 or R.random() < .3: k_ = R.randrange(6); [props.bag(k_, (s * (.20 - q * .09), y + .09, z + .135), (-.10, 0, s * pi / 2 + R.uniform(-.1, .1)), .90, R.random() * 40) for q in range(2)]; y += .20; continue
                        k = R.randrange(7); w = R.choice((.10, .13, .16)); h = R.uniform(.12, .22); box((.20, w - .012, h), (s * .16, y + w / 2, z + .012 + h / 2), P_('gd%d' % k, ('#d8381e', '#e8b01a', '#2a7ac8', '#3a9a4a', '#e8e0c8', '#e87aa0', '#7a3a1a')[k], .3, .2), bev=.006); y += w
        move(r.o, (x, 2.2, 0))
    for o in list(bpy.data.objects):
        if o.type == 'MESH' and any(m and m.name == 'bags' for m in o.data.materials): md = o.modifiers.new('d', 'DECIMATE'); md.ratio = .16; props.apply(o) if hasattr(props, 'apply') else apply(o)
    wd = M('iwd', wood, '#9a7450', '#5a3e26', 'x', .4, .3); box((1.3, .55, .95), (-2.95, 1.15, .475), wd, bev=.01); box((1.38, .62, .03), (-2.95, 1.15, .965), P_('vtp', '#cfc6b0', .3), bev=.006); box((.34, .36, .16), (-2.65, 1.2, 1.06), P_('reg', '#3a3a40', .4), bev=.02); box((.30, .02, .12), (-2.65, 1.36, 1.22), P_('reg', '#3a3a40', .4), (.3, 0, 0), bev=.008); [cyl(.07, .20, (-3.40 + i * .17, 1.05, 1.08), P_('cdj%d' % i, ('#e8a0b0', '#a0d0e8', '#e8d880')[i], .1), n=20) for i in range(3)]


def sgT():
    """계단실. 왼쪽은 지하로, 오른쪽은 이 층으로"""
    x0, x1 = FR['T'][0] - .10, FR['T'][1] + .10; xm = 5.42; wl = M('twl', plaster, '#c8c8bc', '#6a8a86', 1.15, .5, 5, 2.7); s_ = con(); fl = M('tfl', concrete, '#a8a294', '#7a7468', 5); tr = al()
    box((x1 - x0, 1.25, .10), ((x0 + x1) / 2, .60, .0), fl, bev=0)
    for i in range(11): z = -.18 * (i + 1); box((xm - x0, .30, .18), ((xm + x0) / 2, 1.36 + i * .28, z - .03), s_, bev=.005); box((xm - x0 - .05, .03, .012), ((xm + x0) / 2, 1.225 + i * .28, z + .063), tr, bev=.002)
    for i in range(15): z = .18 * (i + 1); box((x1 - xm, .30, .18), ((xm + x1) / 2, 1.36 + i * .28, z - .08), s_, bev=.005); box((x1 - xm - .05, .03, .012), ((xm + x1) / 2, 1.225 + i * .28, z + .013), tr, bev=.002)
    box((.10, 4.4, 5.2), (xm, 3.4, .75), wl, bev=0); [box((.08, 5.8, 5.4), (x, 2.8, .6), wl, bev=0) for x in (x0, x1)]; box((x1 - x0, .08, 5.4), ((x0 + x1) / 2, 5.7, .6), wl, bev=0); box((xm - x0, 4.6, .08), ((xm + x0) / 2, 3.5, .62), wl, (-.52, 0, 0), bev=0); box((xm - x0, .10, .9), ((xm + x0) / 2, 1.25, 2.30), wl, bev=0); box((x1 - x0, 5.6, .06), ((x0 + x1) / 2, 2.8, 3.3), wl, bev=0)
    for x in (x0 + .10, xm - .10): pipe([(x, 1.1, .92), (x, 1.3, .86), (x, 4.2, -1.02)], .018, st())
    pipe([(xm + .10, 1.1, .92), (xm + .10, 1.3, .98), (xm + .10, 4.6, 3.1)], .018, st()); box((1.20, .10, .34), ((xm + x0) / 2, 1.16, 2.06), P_('nsg', '#141c3a', .3), bev=.012); SG(6, 1024, 2048, 1.12, .28, ((xm + x0) / 2, 1.105, 2.06), nu=4); PG(14, .42, .42, (xm + .56, .0 + 5.65, 1.7)); PG(12, .40, .50, (x1 - .045, .75, 1.55), (0, 0, -pi / 2)); PG(14, .44, .50, (x1 - .045, .24, 1.55), (0, 0, -pi / 2)); PG(4, .40, .50, (x0 + .045, .70, 1.5), (0, 0, pi / 2)); PG(0, .40, .50, (x0 + .045, 2.0, .9), (0, 0, pi / 2))
    # 우편함
    [box((.10, .24, .14), (x1 - .09, .28 + i * .26, 1.10 - j * .17), P_('mbx', '#8a9aa4', .4), bev=.006) for i in range(4) for j in range(2)]


def tray(x, y, w, d, z): [box((.015, d, .05), (x + e * w / 2, y, z), sh(), bev=.004) for e in (-1, 1)]; [box((w, .015, .05), (x, y + e * d / 2, z), sh(), bev=.004) for e in (-1, 1)]; box((w - .01, d - .01, .02), (x, y, z - .005), P_('srd', '#7a1a0c', .2), bev=0)
def sgP():
    """가게 앞 살림. 분식 앞 스테인리스 작업대, 슬러시 기계, 반납함, 자전거, 쓰레기봉투"""
    cx, cy = -6.55, -.94; s = sh(); box((1.9, .62, .80), (cx, cy, .42), s, bev=.012); box((1.98, .70, .04), (cx, cy, .84), s, bev=.010); [box((.60, .012, .62), (cx - .62 + i * .62, cy - .315, .42), s, bev=.006) for i in range(3)]; [cyl(.035, .05, (cx + a, cy + b, .02), P_('whl', '#222226', .6), (0, pi / 2, 0)) for a in (-.8, .8) for b in (-.22, .22)]
    # 떡볶이 판
    [box((.02, .56, .12), (cx - .46 + e * .42, cy, .91), s, bev=.005) for e in (-1, 1)]; [box((.86, .02, .12), (cx - .46, cy + e * .27, .91), s, bev=.005) for e in (-1, 1)]; sauce = P_('sau', '#c02a10', .12, .1); box((.80, .50, .02), (cx - .46, cy, .935), sauce, bev=0); tk = P_('tok', '#e0673a', .15, .1); om = P_('omk', '#c88a4a', .3, .1)
    for i in range(58): a = R.random() * pi; q = (cx - .46 + R.uniform(-.36, .36), cy + R.uniform(-.20, .20), .938 + R.uniform(0, .010)); tube([(q[0] - math.cos(a) * .040, q[1] - math.sin(a) * .040, q[2]), (q[0] + math.cos(a) * .040, q[1] + math.sin(a) * .040, q[2])], .0125, tk, 8)
    for i in range(14): box((.07, .05, .006), (cx - .46 + R.uniform(-.34, .34), cy + R.uniform(-.19, .19), .950), om, (R.uniform(-.3, .3), R.uniform(-.3, .3), R.random() * 3), bev=.002)
    box((.05, .012, .34), (cx - .16, cy + .02, 1.05), M('spw', wood, '#c8a070', '#8a6a40', 'z', .4, .3), (.5, .3, .2), bev=.004)
    # 어묵 통이랑 떡꼬치
    [box((.02, .52, .24), (cx + .24 + e * .21, cy, .97), s, bev=.005) for e in (-1, 1)]; [box((.44, .02, .24), (cx + .24, cy + e * .25, .97), s, bev=.005) for e in (-1, 1)]; box((.02, .48, .20), (cx + .24, cy, .97), s, bev=.003); box((.40, .48, .02), (cx + .24, cy, 1.055), P_('brt', '#c8a050', .08, .1), bev=0); sk_ = M('skw', wood, '#d8b880', '#a8884a', 'z', .5, .2)
    for i in range(12): x, y = cx + .10 + i % 6 * .055, cy - .14 + i // 6 * .24; tube([(x, y, 1.02), (x + .02, y - .03, 1.30)], .003, sk_, 5); [box((.045, .012, .06), (x + .001 + k * .004, y - .004 * k, 1.05 + k * .05), om, (0, .5 if k % 2 else -.5, 0), bev=.003) for k in range(3)]
    tray(cx + .70, cy, .40, .52, .88)
    for i in range(9): x = cx + .54 + i % 5 * .08; y = cy - .10 + i // 5 * .20; tube([(x, y - .12, .925), (x, y + .12, .925)], .003, sk_, 5); [tube([(x - .026, y - .05 + k * .024, .93), (x + .026, y - .05 + k * .024, .93)], .011, sauce, 8) for k in range(6)]
    # 슬러시 기계
    sx = -4.72; box((.56, .46, .82), (sx, -.55, .41), wh(), bev=.02); box((.52, .42, .22), (sx, -.55, .94), P_('slb', '#1a5ad0', .3), bev=.02); [box((.20, .30, .34), (sx + e * .125, -.57, 1.23), P_('sl%d' % (e > 0), '#e8781e' if e > 0 else '#3ab0c8', .06, .05), bev=.03, seg=3) and box((.21, .31, .03), (sx + e * .125, -.57, 1.415), P_('slk', '#26262a', .4), bev=.008) and box((.03, .06, .07), (sx + e * .125, -.75, 1.06), P_('slk', '#26262a', .4), bev=.006) for e in (-1, 1)]; [cyl(.032, .10 + .0, (sx - .18 + i * .012, -.44, 1.10 + 0), wh(), r2=.036, n=16) for i in range(1)]
    # 쓰레기통
    lathe([(0, .01), (.13, .01), (.165, .50), (.175, .51), (.175, .54), (.155, .54), (.12, .04), (0, .04)], (-5.28, -.70, 0), P_('bin', '#2a6a9a', .45, .6), 32); [cyl(.026, .06, (-5.28 + a, -.70 + b, .44), P_('cp_', '#e8e4d8', .5), (a * 9, b * 9, 0), r2=.034, n=14) for a, b in ((.03, .04), (-.05, .02), (.02, -.05))]
    # 파라솔 없는 플라스틱 탁자랑 의자 셋
    tx, ty = -7.3, -3.0; pw = P_('pwh', '#e8e6de', .35, .6); lathe([(0, .70), (.40, .70), (.41, .715), (.40, .73), (0, .73)], (tx, ty, 0), pw, 40); [tube([(tx + math.cos(a) * .10, ty + math.sin(a) * .10, .70), (tx + math.cos(a) * .30, ty + math.sin(a) * .30, .01)], .022, pw, 10) for a in (.4, 1.97, 3.54, 5.11)]
    for a, c in ((.6, '#d8382a'), (2.7, '#2a6ac8'), (4.6, '#d8382a')):
        with rec() as r: m = P_('chr' + c[1:3], c, .38, .5); box((.34, .34, .03), (0, 0, .42), m, bev=.012, seg=3); [tube([(e * .13, f * .13, .42), (e * .165, f * .165, .01)], .016, m, 8) for e in (-1, 1) for f in (-1, 1)]; sheet(lambda u, v: Vector(((u - .5) * .34, .16 + .05 * v - .03 * math.cos((u - .5) * 3), .43 + v * .36)), 12, 6, m, .014)
        move(r.o, (tx + math.cos(a) * .62, ty + math.sin(a) * .62, 0), (0, 0, a - pi / 2))
    # 반납함, 세워 둔 포스터 판
    bx = -11.35; rd = P_('ret', '#c81a1a', .35, .5); box((.40, .34, .95), (bx, -.26, .50), rd, bev=.02); PG(15, .36, .36, (bx, -.434, .62)); box((.30, .02, .05), (bx, -.432, .88), P_('slk', '#26262a', .4), bev=.006)
    # 자전거 둘, 쓰레기봉투, 화분, 라바콘
    bike(8.9, -.75, .25, '#c02a2a', 1.1); bike(8.0, -.70, .15, '#2a7ac0', .95); bg = P_('tbg', '#e8ece8', .3, .3)
    for x, y, q in ((7.4, -.30, .8), (6.98, -.26, .7)) if False else (): ball((.22 * q, .20 * q, .24 * q), (x, y, .22 * q), bg, f=lambda p: p * (1 + .30 * mnoise.noise(p * 14)))
    po = P_('pot', '#a8583a', .7); lf = leaf()
    for x, y in ((6.95, -.40), (12.0, -.36), (-7.95, -.40), (-12.0, -.38)):
        lathe([(0, 0), (.13, 0), (.17, .26), (.19, .27), (.19, .30), (.16, .30), (.15, .24), (0, .24)], (x, y, 0), po, 28)
        for i in range(40): a = R.random() * TAU; q = R.uniform(.10, .26); h = R.uniform(.25, .60); sheet(lambda u, v, a=a, q=q, h=h, x=x, y=y: Vector((x + math.cos(a) * q * v - math.sin(a) * (u - .5) * .05 * math.sin(v * 3.1), y + math.sin(a) * q * v + math.cos(a) * (u - .5) * .05 * math.sin(v * 3.1), .24 + v * (1.5 - v * .6) * h)), 1, 5, lf)
    with rec() as r: box((.70, .04, .90), (0, 0, .45), wh(), bev=.01); PG(2, .32, .42, (-.165, -.024, .66)); PG(8, .32, .42, (.165, -.024, .66)); PG(6, .32, .40, (-.165, -.024, .22)); PG(1, .32, .40, (.165, -.024, .22))
    move(r.o, (-10.55, -.42, 0), (-.12, 0, .06))


def sgc():
    """표지가 보이게 세워 둔 비디오 아홉. 하나씩 뽑음"""
    bk = P_('bkc', '#1a1a1e', .35, .2)
    for k in range(9):
        x = (k - 4) * .165; q = [box((.108, .027, .192), (x, 0, .096), bk, bev=.003, seg=2)]; u = mun.cell(k); q.append(card(.100, .184, (x, -.0142, .096), M('sgp', label, 'sgp.png', .25, aged=.12, rim=0), (0, 0, 0), (u[0] + .006, u[1] + .004, u[2] - .006, u[3] - .004), nu=2, nv=2)); q.append(card(.100, .184, (x, .0142, .096), M('sgb', label, 'sgb.png', .25, aged=.12, rim=0), (0, 0, pi), (u[0] + .004, u[1] + .004, u[2] - .004, u[3] - .004), nu=2, nv=2)); part('vc%d' % k, q, (x, 0, .096), (0, (k - 4) * .06, 0))


def awn(x0, x1, c1, c2, n, d, zt, zb, nm):
    w = x1 - x0; cx = (x0 + x1) / 2; m = M(nm, props.canvas if hasattr(props, 'canvas') else canvas, c1, c2, n, -w / 2, w, d); s2 = M('awp', metal, '#9aa19c', .4, .45, 5)
    def top(u, v): x = (u - .5) * w; f = (u * 6) % 1; return Vector((cx + x, -.10 - v * d, zt + (zb - zt) * v - .035 * math.sin(f * pi) ** 1.3 * math.sin(min(1, v * 1.05) * pi) ** .8 + .010 * mnoise.noise(Vector((x * 2.2, v * 3, 3)))))
    sheet(top, int(w * 20), 22, m, .006, uv=lambda u, v: (u, v * .9)); sheet(lambda u, v: (lambda p: Vector((p.x, p.y - .006 - .016 * math.sin(u * n * TAU) * v, p.z - v * (.16 + .02 * abs(math.sin(u * n * pi))))))(top(u, 1)), int(w * 24), 6, m, .005, uv=lambda u, v: (u, .9 + v * .1)); pipe([(x0, -.10 - d - .03, zb - .02), (x1, -.10 - d - .03, zb - .02)], .018, s2)
    for i in range(3): x = x0 + .06 + (w - .12) * i / 2; pipe([(x, -.08, zt - .03), (x, -.10 - d, zb - .03)], .013, s2, 8); pipe([(x, -.08, zt - .60), (x, -.10 - d * .62, zt + (zb - zt) * .62 - .03)], .012, s2, 8)
def sgW():
    """차양 셋. 슈퍼는 초록 줄, 분식은 주황, 비디오는 파랑"""
    awn(-3.75, 3.75, '#2a8a56', '#efece0', 26, 1.35, 2.74, 2.38, 'aw1'); awn(-7.75, -4.05, '#e87a1e', '#f4ecd8', 14, 1.15, 2.74, 2.42, 'aw2')
def sgQ():
    """슈퍼 유리"""
    for x0, x1, y in ((-3.68, -2.2, .11), (-2.2, -.95, .11), (-1.2, -.05, .20), (1.2, 2.35, .20), (2.2, 3.68, .11)): card(x1 - x0, 2.46, ((x0 + x1) / 2, y, 1.34), M('sq', plastic, '#c8d4d2', .05, 3, .2), nu=1, nv=1)


FLAT = {'sgG0': (-17, 0, -7, -4, 0, 4096, 1024, lambda: mun.walk()), 'sgG1': (0, 17, -7, -4, 0, 4096, 1024, lambda: mun.walk()), 'sgRd': (-17, 17, -14.8, -7, -.14, 4096, 1024, lambda: ground.asphalt())}
CAMS = {'sgA': ((9, -17, 3.4), (0, 0, 4.4), 62), 'sgF': ((-4, -9, 1.6), (-4.5, 0, 1.6), 74), 'sgS': ((0, -13, 2.4), (0, 0, 3.6), 80), 'sgV': ((-9.0, .1, 1.5), (-10.3, 4.4, 1.2), 80), 'sgI': ((2.8, -1.0, 1.6), (-.8, 3.6, 1.0), 72), 'sgT': ((5.4, -2.4, 1.5), (5.4, 2.6, .7), 60), 'sgP': ((-8.6, -4.4, 1.9), (-5.9, -.8, .8), 56), 'sgW': ((3, -7, 1.6), (-1, 0, 2.2), 70), 'sgc': ((0, -1.5, .3), (0, 0, .1), 52), 'sgQ': ((2, -5, 1.6), (0, 0, 1.4), 60)}
RESO = {'sgA': 4096, 'sgF': 4096, 'sgS': 4096, 'sgV': 4096, 'sgI': 4096, 'sgT': 2048, 'sgP': 4096, 'sgW': 2048, 'sgQ': 64, 'sgc': 2048}
if __name__ == '__main__':
    A = args(); prev = 'preview' in A; w = [a for a in A if a != 'preview'][0]; reset(); random.seed(3)
    if w in FLAT:
        x0, x1, y0, y1, z, rw, rh, f = FLAT[w]; o = ground.flat(x0, x1, y0, y1, z, f(), w, .14, .004)
        if prev: preview(A[-1], ((x0 + x1) / 2, y0 - 3, 2.6), ((x0 + x1) / 2, y1, 0), 60, (960, 540), 20)
        else: ground.bake_flat(o, w, rw, rh, 8); one_material(o, w); export(w, [o])
        sys.exit(0)
    globals()[w]()
    if prev: c, l, f = CAMS[w]; preview(A[-1], c, l, f, (960, 540), 40, sun=(-.5, -.75, .6), power=3.4, amb=.9)
    else: o = join(w); soft(o, 42); bake(o, w, RESO[w], 8, floor=w in ('sgF', 'sgP')); one_material(o, w); export(w, split(o))
