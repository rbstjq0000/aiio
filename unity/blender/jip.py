# 우리 집. 103동 301호, 열일곱 평. 거실 가운데가 (0,0,0), 베란다가 -y, 부엌이랑 현관이 +y, 애들 방이 +x
# jipA 벽이랑 문틀, jipB 거실, jipC 부엌이랑 현관, jipD 애들 방, jipE 베란다, jipG 장판
# 미리 보기: PV=폴더 ./run.sh jip.py jipA ...   뽑기: ./run.sh jip.py jipA jipB jipC jipD jipE jipG
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from danji import *
R = random.Random(31); CH = 2.38; X0, X1, YS, YN = -2.2, 2.2, -2.4, 4.4; RX, RN = 5.3, .95      # 거실 겸 부엌, 애들 방 끝


def P_(k, w, h, loc, a=0, sub=(0, 0, 1, 1), rot=0, curl=0, flat=False, rough=.5):
    u0, v0, u1, v1 = mun.cell(k); m = M('jl%d' % int(rough * 100), label, 'jip.png', rough, aged=.10, rim=.1); return card(w, h, loc, m, (-pi / 2 if flat else 0, rot if not flat else 0, a), (u0 + (u1 - u0) * sub[0], v0 + (v1 - v0) * sub[1], u0 + (u1 - u0) * sub[2], v0 + (v1 - v0) * sub[3]), curl=curl, nu=3, nv=3)
def paper(name, c1, c2, k=7.0, seed=0):
    """벽지. 잔무늬가 비스듬히 되풀이되고 이음매가 살짝 보임"""
    g = Graph(name); x, y, z = g.xyz(); q = x + y; n = g.noise(1.2, 5, .6); f = g.noise(70, 3); s = lambda v: g.math('SINE', v); a = s(q * k * TAU) * s(z * k * TAU); b = s((q + .5 / k) * k * TAU * .5) * s(z * k * TAU * .5); p = g.step(a, .45, .60) * .8 + g.step(g.math('ABSOLUTE', b), .93, .98) * .6
    col = g.mix(c1, c2, g.sat(p)); col = g.mix(col, '#b79f78', g.step(n, .56, .76) * .16); seam = g.step(g.math('ABSOLUTE', g.math('FRACT', q / .93) - .5), .497, .4995); col = g.mix(col, '#a08c6a', seam * .5); col = g.mix(col, '#7c6a50', g.step(g.dirt(.22), .35, .95) * .35); hand = g.step(z, 1.15, .75) * g.step(n, .5, .7); col = g.mix(col, '#a99878', hand * .12); return g.done(col, .78 + f * .06, 0, g.sat(p) * .3 + f * .2 - seam * .4, .0012, 0)
def cw(a='z', n=''): return M('cw' + a + n, wood, '#8f4028', '#5e2417', a, .34, .35)      # 체리색 몰딩
def wp(): return M('wp', paper, '#f0e9d6', '#e3d7ba', 13.0)
def wp2(): return M('wp2', paper, '#e4ebec', '#c3d5de', 9.0)
def ceil(): return M('ce', plaster, '#f1ede2', None, .5, .1, 4, 9) if False else M('ce', plastic, '#f0ece0', .85, 4, .15)
def wh(): return M('wh', plastic, '#ece9df', .35, 2, .35)
def tile(name='tl', c='#e8e6dc', s=.20, mo='#b8b2a2'):
    g = Graph(name); x, y, z = g.xyz(); f = lambda v: g.step(g.math('ABSOLUTE', g.math('FRACT', v / s) - .5), .478, .488); nx, ny, nz = g.nor(); fx = f(x) * g.step(g.math('ABSOLUTE', nx), .7, .5); fy = f(y) * g.step(g.math('ABSOLUTE', ny), .7, .5); fz = f(z) * g.step(g.math('ABSOLUTE', nz), .7, .5); m = g.sat(g.mx(g.mx(fx, fy), fz)); n = g.noise(6, 5); col = g.mix(c, g.mix(c, '#ffffff', .4), n * .5); col = g.mix(col, mo, m); col = g.mix(col, '#6a5a44', m * g.step(n, .5, .7) * .6); return g.done(col, .16 + m * .5 + n * .06, 0, 1 - m, .0016, 0)


def door(x, y, a, w=.82, h=2.02, op=0, m=None, knob=1):
    """방문이랑 문틀. op만큼 열림"""
    with rec() as r:
        for s in (-1, 1): box((.07, .20, h + .06), (s * (w / 2 + .035), 0, h / 2 + .03), cw(), bev=.008)
        box((w + .14, .20, .07), (0, 0, h + .035), cw('x'), bev=.008); box((w, .18, .025), (0, 0, .012), cw('x'), bev=.006)
        with rec() as q:
            box((w - .01, .036, h - .03), (w / 2, 0, h / 2 + .012), m or cw(n='d'), bev=.004)
            for zc, hh in ((h * .72, h * .40), (h * .24, h * .30)):
                for s in (-1, 1):
                    for xx, zz, ww, H_ in ((w / 2, zc - hh / 2, w * .66, .02), (w / 2, zc + hh / 2, w * .66, .02), (w / 2 - w * .33, zc, .02, hh), (w / 2 + w * .33, zc, .02, hh)): box((ww, .008, H_), (xx, s * .020, zz), m or cw(n='d'), bev=.003)
            for s in (-1, 1): ball((.026, .024, .026), (w - .07, s * .055, .98), st()); cyl(.030, .012, (w - .07, s * .022, .98), st(), (pi / 2, 0, 0))
        move(q.o, (-w / 2, 0, 0), (0, 0, op))
    move(r.o, (x, y, 0), (0, 0, a))


def jipA():
    """벽지 바른 벽, 체리색 몰딩, 문, 천장 등"""
    T = .12
    def W(x0, x1, y0, y1, m, z0=0, z1=CH): box((x1 - x0, y1 - y0, z1 - z0), ((x0 + x1) / 2, (y0 + y1) / 2, (z0 + z1) / 2), m, bev=0)
    W(X0 - T, X0, YS, YN, wp()); W(X0, 1.12, YN, YN + T, wp(), 0, 1.20); W(X0, -1.42, YN, YN + T, wp(), 1.20); W(-.22, 1.12, YN, YN + T, wp(), 1.20); W(-1.42, -.22, YN, YN + T, wp(), 1.98); W(1.12, 2.02, YN, YN + T, wp(), 2.06); W(2.02, X1, YN, YN + T, wp())
    W(X1, X1 + T, YS, -.02, wp()); W(X1, X1 + T, .80, YN, wp()); W(X1, X1 + T, -.02, .80, wp(), 2.06)
    W(X0, -1.86, YS - T, YS, wp()); W(1.86, X1 + T, YS - T, YS, wp()); W(-1.86, 1.86, YS - T, YS, wp(), 2.10)
    # 애들 방. 벽지가 다름
    b = X1 + T; W(b, b + .012, YS, -.06, wp2()); W(b, b + .012, .84, RN, wp2()); W(b, b + .012, -.06, .84, wp2(), 2.10); W(b, RX, RN, RN + T, wp2()); W(RX, RX + T, YS, RN, wp2()); W(b, 3.05, YS - T, YS, wp2()); W(4.65, RX, YS - T, YS, wp2()); W(3.05, 4.65, YS - T, YS, wp2(), 0, .82); W(3.05, 4.65, YS - T, YS, wp2(), 1.98)
    # 천장
    box((X1 - X0 + .2, YN - YS + .2, .06), (0, (YN + YS) / 2, CH + .03), ceil(), bev=0); box((RX - b + .1, RN - YS + .1, .06), ((RX + b) / 2, (RN + YS) / 2, CH + .03), ceil(), bev=0)
    # 걸레받이, 천장 몰딩
    def rail(x0, y0, x1, y1, nx, ny):
        L = math.hypot(x1 - x0, y1 - y0); c = ((x0 + x1) / 2, (y0 + y1) / 2); al = abs(x1 - x0) > abs(y1 - y0); a = 'x' if al else 'y'
        for z, h, d in ((.045, .09, .014), (CH - .035, .07, .045), (CH - .085, .03, .022)): box((L if al else d, d if al else L, h), (c[0] + nx * d / 2, c[1] + ny * d / 2, z), cw(a), bev=.004)
    rail(X0, YS, X0, 1.80, 1, 0); rail(X0, 2.78, X0, YN, 1, 0); rail(X1, YS, X1, -.12, -1, 0); rail(X1, .90, X1, 1.42, -1, 0); rail(X1, 2.30, X1, YN, -1, 0); rail(X0, YN, .98, YN, 0, -1); rail(b + .012, YS, b + .012, -.12, 1, 0); rail(b, RN, RX, RN, 0, -1); rail(RX, YS, RX, RN, -1, 0); rail(b, YS, RX, YS, 0, 1); [rail(s * 2.2, YS, s * 1.9, YS, 0, 1) for s in (-1, 1)]
    box((X1 - X0, .045, .07), (0, YS + .02, CH - .035), cw('x'), bev=.004); [box((.045, 1.0, .07), (s * 2.18, q, CH - .035), cw('y'), bev=.004) for s, q in ((-1, 2.3), (1, .4), (1, 1.86))]
    # 문들: 안방(닫힘), 욕실(닫힘), 애들 방(열림)
    door(X0 + .035, 2.29, pi / 2, .86); door(X1 - .035, 1.86, pi / 2, .74); door(X1 + .06, .39, -pi / 2, .80, op=1.54)
    # 문틀에 키 잰 금
    ink = M('ink', plastic, '#e8e4da', .6, 1, .1); [box((.004, .05 if i % 2 else .032, .004), (X1 - .042, -.055, z), ink, bev=0) for i, z in enumerate((.92, .98, 1.03, 1.09, 1.14, 1.19, 1.25))]; [txt(s, .032, (X1 - .043, -.055, z + .018), ink, (pi / 2, 0, -pi / 2), .001) for s, z in (('7살', .92), ('1학년', 1.03), ('3학년', 1.19), ('누나', 1.25))]
    # 거실 창(미닫이 네 짝, 가운데 열림), 부엌 창, 애들 방 창
    al = M('alw', plastic, '#7a4a34', .4, 5, .4); box((3.80, .16, .06), (0, YS - .05, .02), al, bev=.006); box((3.80, .16, .07), (0, YS - .05, 2.07), al, bev=.006); [box((.07, .16, 2.1), (s * 1.87, YS - .05, 1.05), al, bev=.006) for s in (-1, 1)]
    for x, y in ((-1.40, .02), (-1.12, -.04), (1.12, -.04), (1.40, .02)): [box((.065, .035, 2.02), (x + s * .43, YS - .05 + y, 1.05), al, bev=.005) for s in (-1, 1)]; [box((.92, .034, h), (x, YS - .05 + y, z), al, bev=.005) for z, h in ((.07, .08), (2.03, .06), (.62, .05))]
    for x0, x1, z0, z1, y in ((-1.42, -.22, 1.20, 1.98, YN + .06), (3.05, 4.65, .82, 1.98, YS - .06)):
        c = (x0 + x1) / 2; box((x1 - x0, .15, .05), (c, y, z0 + .02), al, bev=.006); box((x1 - x0, .15, .05), (c, y, z1 - .02), al, bev=.006); [box((.05, .15, z1 - z0), (q, y, (z0 + z1) / 2), al, bev=.006) for q in (x0 + .02, x1 - .02)]; [box((.045, .04, z1 - z0 - .06), (q, y + .02, (z0 + z1) / 2), al, bev=.004) for q in (c - .02, c + .02)]
    gt = M('gt', metal, '#c9cdc8', .4, .45, 3, .3, .4); [box((.012, .012, .80), (-1.40 + i * .13, YN + .18, 1.59), gt, bev=0) for i in range(10)]
    # 커튼: 거실은 두꺼운 것 두 쪽, 애들 방은 짧은 것
    c1 = M('cu1', plastic, '#c9ab84', .95, 4, .3); c2 = M('cu2', plastic, '#7fa4c8', .95, 5, .2); cyl(.014, 4.1, (0, YS + .12, 2.18), cw('x'), (0, pi / 2, 0)); cyl(.012, 1.9, (3.85, YS + .10, 2.08), cw('x'), (0, pi / 2, 0))
    for s in (-1, 1): sheet(lambda u, v, s=s: Vector((s * (1.98 - u * (.42 + .10 * v)), YS + .12 + .035 * math.sin(u * 34) * (.6 + .4 * v), 2.17 - v * 2.12)), 60, 8, c1, .006); sheet(lambda u, v, s=s: Vector((3.85 + s * (.88 - u * .40), YS + .10 + .028 * math.sin(u * 28), 2.07 - v * 1.32)), 40, 6, c2, .006)
    # 형광등: 나무 테 두른 네모 등, 부엌 긴 등, 방 둥근 등
    gw = M('glw', plastic, '#fbf9f0', .3, 1, .05); box((.98, .98, .05), (0, -.4, CH - .03), cw('x'), bev=.01); box((.86, .86, .06), (0, -.4, CH - .06), gw, bev=.02); [box((.90, .02, .02), (0, -.4 + q, CH - .092), cw('x'), bev=.003) for q in (-.22, .22)]; [box((.02, .90, .02), (q, -.4, CH - .092), cw('y'), bev=.003) for q in (-.22, .22)]; box((1.22, .16, .06), (-.6, 3.1, CH - .03), wh(), bev=.02); cyl(.016, 1.14, (-.6, 3.1, CH - .075), gw, (0, pi / 2, 0)); cyl(.26, .07, (3.8, -.7, CH - .035), wh(), n=36); cyl(.22, .05, (3.8, -.7, CH - .09), gw, n=36, bev=.02)
    # 스위치, 콘센트, 인터폰, 초인종
    for p, a in (((X1 - .008, 1.02, 1.22), -pi / 2), ((X0 + .008, 2.90, 1.22), pi / 2), ((X1 + T + .02, .92, 1.22), pi / 2)): 
        with rec() as r: box((.075, .014, .12), (0, 0, 0), wh(), bev=.004); box((.034, .012, .055), (0, -.010, 0), wh(), bev=.003)
        move(r.o, p, (0, 0, a))
    box((.05, .16, .23), (X1 - .026, 2.62, 1.38), wh(), bev=.012); box((.05, .05, .20), (X1 - .065, 2.66, 1.38), wh(), bev=.016); [box((.006, .016, .016), (X1 - .053, 2.58, 1.42 - i * .03), dk(), bev=.003) for i in range(3)]
    # 야광별: 애들 방 천장
    gs = M('gstar', plastic, '#cfe6b0', .6, 2, .05)
    for i in range(26):
        cx, cy = R.uniform(2.6, 5.0), R.uniform(-2.1, .7); s = R.uniform(.022, .05); a0 = R.random() * 6; pts = [(cx + math.cos(a0 + k * pi / 5) * s * (1 if k % 2 == 0 else .42), cy + math.sin(a0 + k * pi / 5) * s * (1 if k % 2 == 0 else .42), CH - .003) for k in range(10)]
        if math.hypot(cx - 3.8, cy + .7) > .34: obj('star', pts, [tuple(range(10))[::-1]], gs, False)


def tv():
    """새로 산 은색 평면 텔레비전이랑 체리색 장식장, 비디오"""
    X = X0; c = cw('y', 'f'); box((.50, 1.75, .05), (X + .26, -.55, .46), c, bev=.012); box((.48, 1.70, .04), (X + .25, -.55, .08), c, bev=.008); [box((.46, .035, .40), (X + .25, -.55 + q, .26), c, bev=.006) for q in (-.85, -.36, .36, .85)]; box((.02, 1.70, .40), (X + .03, -.55, .26), c, bev=0)
    [box((.02, .46, .34), (X + .49, -.55 + s * .605, .27), c, bev=.008) or ball((.012, .012, .012), (X + .507, -.55 + s * .42, .30), M('brs', metal, '#c8a04a', .1, .3, 2, .2, .2)) for s in (-1, 1)]
    si = M('sil', plastic, '#b5b8bc', .3, 3, .3); sc = M('scr', plastic, '#1c2224', .05, 2, .15); z = .50; box((.06, .84, .62), (X + .47, -.55, z + .34), si, bev=.018); box((.34, .70, .50), (X + .27, -.55, z + .33), M('tvb', plastic, '#3c3e42', .5, 3, .5), bev=.06, taper=.94); sheet(lambda u, v: Vector((X + .503 - .012 * ((u - .5) ** 2 + (v - .5) ** 2), -.55 + (u - .5) * .68, z + .12 + v * .49)), 8, 8, sc, .004); box((.02, .20, .025), (X + .503, -.55, z + .065), dk(), bev=.004); [box((.012, .08, .44), (X + .502, -.55 + s * .378, z + .36), M('spk', plastic, '#8b8e92', .7, 4, .3), bev=.004) for s in (-1, 1)]; [cyl(.007, .010, (X + .505, -.36 + i * .03, z + .065), si, (0, pi / 2, 0), n=10) for i in range(4)]
    box((.36, .42, .085), (X + .28, -.55, .165), M('vcr', plastic, '#26272c', .4, 3, .4), bev=.008); P_(8, .41, .080, (X + .462, -.55, .165), pi / 2, (.03, .34, .97, .66)); [box((.20, .028, .11), (X + .30, -.70 + i * .032, .27), M('tp%d' % (i % 4), plastic, ('#22242a', '#3a4a8a', '#8a2a3a', '#2a6a4a')[i % 4], .5, i, .3), bev=.003) for i in range(9)]
    # 텔레비전 위: 레이스, 분홍 돼지 저금통, 사진틀. 옆에 전화기
    lace = M('lac', plastic, '#f6f2e6', .95, 2, .2); sheet(lambda u, v: Vector((X + .10 + v * .40, -.55 + (u - .5) * .62 , z + .583 + (0 if v < .72 else -(v - .72) * .30))), 20, 10, lace, .004); pk = M('pig', plastic, '#e88aa0', .3, 2, .3); ball((.055, .080, .055), (X + .27, -.72, z + .645), pk); ball((.02, .02, .018), (X + .27, -.805, z + .645), pk); [cyl(.013, .03, (X + .27 + s * .03, -.72 + t * .045, z + .60), pk) for s in (-1, 1) for t in (-1, 1)]; [box((.018, .006, .024), (X + .27 + s * .032, -.775, z + .695), pk, (0, s * .4, 0), bev=.003) for s in (-1, 1)]
    box((.02, .17, .13), (X + .27, -.38, z + .655), cw('y'), (0, -.18, 0), bev=.006); P_(4, .13, .10, (X + .284, -.38, z + .655), pi / 2)
    lace2 = lace; cyl(.17, .008, (X + .27, .10, .489), lace2, n=30); ph = M('tel', plastic, '#e6e2d4', .35, 3, .4); box((.20, .19, .055), (X + .27, .10, .52), ph, bev=.018, taper=.92); [box((.018, .018, .008), (X + .30 - i // 3 * .028, .075 + i % 3 * .026, .550), dk(), bev=.003) for i in range(12)]; box((.05, .21, .034), (X + .20, .10, .572), ph, bev=.015); [ball((.034, .034, .026), (X + .20, .10 + s * .082, .560), ph) for s in (-1, 1)]
    pts = [(X + .20 + .018 * math.cos(i * 1.4), -.01 - i * .006 + 0, .54 - .03 * math.sin(i / 40 * pi) + .018 * math.sin(i * 1.4)) for i in range(40)]; tube(pts, .0035, ph, 5)
    # 효자손이랑 먼지떨이가 못에 걸림
    w = M('bam', wood, '#c79a5a', '#9a6a34', 'z', .5, .6); y = .52; cyl(.004, .03, (X + .015, y, 1.36), st(), (0, pi / 2, 0)); tube([(X + .018, y, 1.37), (X + .018, y, .98), (X + .020, y, .93), (X + .035, y, .905)], .0085, w, 8); [box((.022, .007, .010), (X + .040, y - .018 + i * .009, .900), w, bev=.002) for i in range(5)]
    tube([(X + .018, y + .12, 1.37), (X + .018, y + .12, 1.08)], .006, w, 8); fe = [M('fe%d' % i, plastic, c, .95, i, .1) for i, c in enumerate(('#c84a3a', '#e8c23a', '#3a8a5a'))]
    for i in range(120): a = R.random() * TAU; zz = R.uniform(.80, 1.08); L = R.uniform(.03, .06); q = Vector((X + .03, y + .12, zz)); n = Vector((abs(math.cos(a)) * .6, math.sin(a), -.7)).normalized() * L; s = Vector((0, .008, .004)); obj('f', [q - s, q + n * .6 - s, q + n, q + n * .6 + s, q + s], [(0, 1, 2, 3, 4)], fe[i % 3], False)


def jipB():
    tv(); X = X1
    # 갈색 레자 소파. 등받이에 뜨개 덮개
    le = M('lea', plastic, '#6a3f2a', .32, 4, .5); y0, y1 = -2.10, -.30; c = (y0 + y1) / 2; L = y1 - y0
    box((.74, L, .22), (X - .40, c, .20), le, bev=.05, seg=4); box((.22, L, .62), (X - .13, c, .50), le, (0, -.14, 0), bev=.08, seg=5); [box((.76, .17, .44), (X - .40, c + s * (L / 2 - .05), .34), le, bev=.075, seg=5) for s in (-1, 1)]; [box((.54, L / 3 - .12, .15), (X - .46, c + (i - 1) * (L / 3 - .10), .375), le, bev=.055, seg=5) for i in range(3)]; [box((.17, L / 3 - .12, .40), (X - .235, c + (i - 1) * (L / 3 - .10), .62), le, (0, -.20, 0), bev=.07, seg=5) for i in range(3)]; [cyl(.02, .09, (X - .40 + s * .30, c + t * (L / 2 - .1), .045), cw()) for s in (-1, 1) for t in (-1, 1)]
    lc = M('lac', plastic, '#f6f2e6', .95, 2, .2); [sheet(lambda u, v, i=i: Vector((X - .30 + (.10 if v < .25 else -.02 - (v - .25) * .09), c + (i - 1) * (L / 3 - .10) + (u - .5) * .36, .845 + .02 * math.sin(min(1, v * 4) * pi) - max(0, v - .25) * .34)), 10, 14, lc, .006) for i in range(3)]
    ball((.17, .17, .07), (X - .50, y1 - .34, .50), M('cus', plastic, '#c86a4a', .95, 3, .2), (0, .5, .3), f=lambda q: Vector((q.x * (1.1 if abs(q.y) > .08 else 1), q.y, q.z)))
    # 가족사진, 시계, 상장
    y = -1.20; box((.03, .86, .86), (X - .018, y, 1.66), M('gf', metal, '#b08a3a', .1, .35, 3, .4, .2), bev=.012); box((.02, .78, .78), (X - .034, y, 1.66), wh(), bev=.004); P_(0, .74, .74, (X - .046, y, 1.66), -pi / 2, rough=.2)
    cyl(.15, .035, (X - .02, -.32, 1.92), cw(), (0, pi / 2, 0), n=36, bev=.01); sheet(lambda u, v: Vector((X - .040, -.32 - (u - .5) * .27 * math.sqrt(max(0, 1 - (2 * v - 1) ** 2)), 1.92 + (v - .5) * .27)), 16, 16, M('jl20', label, 'jip.png', .2, aged=.1, rim=.1), uv=lambda u, v: (mun.cell(14)[0] + .25 * (.5 + (u - .5) * math.sqrt(max(0, 1 - (2 * v - 1) ** 2))), mun.cell(14)[1] + .25 * v))
    box((.02, .30, .30), (X - .012, 1.20, 1.62), cw('y'), bev=.005); P_(5, .27, .27, (X - .024, 1.20, 1.62), -pi / 2, rough=.2)
    # 접는 밥상. 식구 저녁 차려 놓은 것
    bx, by = -.35, .62; lq = M('sang', plastic, '#5a2418', .16, 3, .3); box((1.05, .72, .035), (bx, by, .285), lq, bev=.014); box((.99, .66, .004), (bx, by, .304), M('sang2', plastic, '#7a3220', .14, 4, .2), bev=.001); [tube([(bx + s * .42, by + t * .26, .27), (bx + s * .45, by + t * .28, .06), (bx + s * .42, by + t * .26, .0)], .018, lq, 8, 3) for s in (-1, 1) for t in (-1, 1)]
    ss = M('ss', shiny, '#c4c8ca', .22); rc = M('rc', plastic, '#f6f3ea', .7, 2, .05); br_ = M('jg_', plastic, '#8a5226', .25, 2, .1); kc = M('kc', plastic, '#c23a1e', .35, 2, .1); gn = M('gnm', plastic, '#5a7a34', .5, 2, .1); ey = M('egg', plastic, '#f0c84a', .5, 2, .1)
    def bowl(x, y, rr, h, m, fill=None, fz=.8, z=.306): lathe([(0, 0), (rr * .55, 0), (rr * .62, h * .08), (rr * .95, h * .55), (rr, h), (rr * .95, h), (rr * .88, h * .55), (rr * .5, h * .14), (0, h * .14)], (x, y, z), m, 24); fill and ball((rr * .90, rr * .90, h * .30), (x, y, z + h * fz), fill, f=lambda q: q * (1 + .12 * mnoise.noise(q * 90)))
    for dx, dy in ((-.33, -.24), (.05, -.24), (-.33, .24), (.05, .24)): bowl(bx + dx, by + dy, .058, .055, ss, rc, .85); bowl(bx + dx + .135, by + dy, .062, .045, ss, br_, .55); [tube([(bx + dx + .215 + k * .014, by + dy - .09, .312), (bx + dx + .215 + k * .014, by + dy + .09, .312)], .003, ss, 6) for k in (0, 1)]
    for x, y, m in ((-.20, .0, kc), (-.02, .02, gn), (.15, -.02, ey), (.31, .02, kc)): bowl(bx + x, by + y, .066, .022, wh(), m, .8)
    lathe([(0, 0), (.085, 0), (.10, .035), (.10, .07), (.095, .075), (.09, .02), (0, .02)], (bx + .42, by + .02, .306), M('dk2', plastic, '#2e2a28', .5, 3, .4), 26); ball((.088, .088, .02), (bx + .42, by + .02, .362), M('dj_', plastic, '#a8542a', .3, 2, .1), f=lambda q: q * (1 + .2 * mnoise.noise(q * 60)))
    # 방석 넷, 신문, 리모컨, 귤 바구니
    cu = [M('bs%d' % i, plastic, c, .95, i, .15) for i, c in enumerate(('#a8443a', '#3f6a5a'))]; [ball((.23, .23, .045), (bx + dx, by + dy, .04), cu[i % 2], (0, 0, R.uniform(-.2, .2)), 4, lambda q: Vector((max(-.19, min(.19, q.x)), max(-.19, min(.19, q.y)), q.z))) for i, (dx, dy) in enumerate(((-.30, -.66), (.18, -.66), (-.30, .66), (.18, .66)))]
    P_(12, .40, .54, (.55, -1.05, .006), .35, flat=True, rough=.8); box((.045, .17, .02), (X - .42, y0 + .62, .465), dk(), (0, 0, .3), bev=.006); [box((.008, .010, .004), (X - .43 + i % 3 * .012, y0 + .57 + i // 3 * .02, .477), M('rcb', plastic, '#c8c4b8', .5, 2, .1), bev=.001) for i in range(12)]
    # 달력(부엌 쪽 벽), 옷걸이 못에 걸린 가방
    P_(1, .42, .50, (X0 + .012, 1.40, 1.50), pi / 2, curl=.006); box((.012, .43, .025), (X0 + .010, 1.40, 1.76), cw('y'), bev=.003); cyl(.004, .03, (X0 + .015, 1.40, 1.80), st(), (0, pi / 2, 0))


def jipC():
    """부엌: 싱크대, 두 구 가스레인지, 냉장고, 밥솥. 현관: 신발장, 신발, 철문"""
    wd = M('kd', plastic, '#efe9d8', .30, 2, .35); tp = shinyst2(); tl = tile('tlw', '#eef0ea', .15); Y = YN; box((2.65, .012, .70), (X0 + 1.325, Y - .008, 1.18), tl, bev=0)
    x0, x1 = X0, .45; box((x1 - x0, .52, .74), ((x0 + x1) / 2, Y - .27, .43), wd, bev=.004); box((x1 - x0, .44, .09), ((x0 + x1) / 2, Y - .24, .045), dk(), bev=0); box((x1 - x0 + .02, .57, .035), ((x0 + x1) / 2, Y - .285, .82), tp, bev=.008); n = 5
    for i in range(n): w = (x1 - x0) / n; x = x0 + (i + .5) * w; box((w - .012, .02, .62), (x, Y - .54, .46), wd, bev=.005); box((w - .012, .024, .014), (x, Y - .546, .775), cw('x'), bev=.003); box((.09, .018, .012), (x, Y - .562, .70), cw('x'), bev=.004)
    # 개수대: 파인 통은 어두운 판으로
    X = -1.05; box((.62, .40, .012), (X, Y - .28, .842), tp, bev=.004); box((.54, .32, .004), (X, Y - .28, .849), M('snk', shiny, '#7c8286', .35), bev=.001); cyl(.028, .006, (X, Y - .24, .853), dk()); pipe([(X, Y - .06, .83), (X, Y - .06, 1.07), (X, Y - .10, 1.12), (X, Y - .22, 1.10), (X, Y - .23, 1.06)], .012, st(), 10); [ball((.024, .024, .018), (X + s * .07, Y - .06, .87), M('tap%d' % (s > 0), plastic, '#2a5ac0' if s > 0 else '#c0302a', .3, 2, .2)) for s in (-1, 1)]
    ss = M('ss', shiny, '#c4c8ca', .22); [lathe([(0, 0), (.05, 0), (.075, .05), (.070, .05), (.045, .006), (0, .006)], (X - .15 + i * .11, Y - .28 + (i % 2) * .09, .852), wh() if i % 2 else ss, 18, (.25 * i, .1, 0)) for i in range(3)]
    for i in range(11): pipe([(-1.98 + i * .042, Y - .45, .86), (-1.98 + i * .042, Y - .12, .86), (-1.98 + i * .042, Y - .12, .97)], .003, st(), 5)
    [cyl(.085, .010, (-1.95 + i * .055, Y - .26, .955), wh(), (0, 1.35, 0), n=26, bev=.004) for i in range(7)]; box((.045, .035, .16), (X + .40, Y - .10, .92), M('pong', plastic, '#e8c42a', .2, 2, .2), bev=.014); cyl(.012, .03, (X + .40, Y - .10, 1.01), M('pc_', plastic, '#d03a2a', .3, 2, .1)); box((.10, .06, .03), (X + .30, Y - .12, .858), M('sus', plastic, '#4a9a5a', .95, 2, .3), bev=.008)
    # 고무장갑, 행주
    gm = M('glv', plastic, '#e8627a', .35, 2, .2); pipe([(X - .42, Y - .02, 1.42), (X + .46, Y - .02, 1.42)], .005, st(), 6)
    for i in (0, 1): x = X + .28 + i * .13; sheet(lambda u, v, x=x: Vector((x + (u - .5) * (.095 - .02 * math.sin(v * pi)), Y - .034 - .012 * math.sin(u * pi), 1.43 - v * .22)), 8, 6, gm, .008); [tube([(x - .034 + k * .023, Y - .036, 1.215), (x - .036 + k * .024, Y - .036, 1.215 - .055 + abs(k - 1.4) * .008)], .010, gm, 6) for k in range(4)]
    sheet(lambda u, v: Vector((X - .22 + (u - .5) * .26, Y - .034 - .006 * math.sin(u * 9), 1.43 - v * .20)), 8, 6, M('hj', plastic, '#e6d8b8', .95, 3, .4), .004)
    # 윗장. 창 양옆으로
    for a, b in ((X0, -1.46), (-.18, .45)): box((b - a, .30, .62), ((a + b) / 2, Y - .16, 1.90), wd, bev=.005); k = max(1, round((b - a) / .38)); [box(((b - a) / k - .010, .018, .60), (a + (j + .5) * (b - a) / k, Y - .32, 1.90), wd, bev=.005) or box((.012, .018, .09), (a + (j + .5) * (b - a) / k + .10, Y - .336, 1.68), cw(), bev=.004) for j in range(k)]
    # 가스레인지랑 냄비, 주전자, 후드
    x = .12; box((.60, .44, .10), (x, Y - .29, .89), ss, bev=.012); box((.58, .42, .006), (x, Y - .29, .942), M('grb', plastic, '#3a3634', .25, 3, .4), bev=.002); [cyl(.016, .025, (x + q, Y - .52, .895), dk(), (pi / 2, 0, 0), n=14) for q in (-.18, .18)]
    for q in (-.145, .145): cyl(.045, .015, (x + q, Y - .28, .952), dk()); [box((.20, .008, .010), (x + q, Y - .28, .968), dk(), (0, 0, a), bev=.002) for a in (0, pi / 2)]
    yg = M('yang', metal, '#d8b45a', .02, .28, 3, 1.4, .2); lathe([(0, 0), (.092, 0), (.10, .012), (.102, .085), (.108, .088), (.104, .090), (.098, .086), (.095, .012), (0, .010)], (x - .145, Y - .28, .974), yg, 30); lathe([(.104, .0), (.06, .022), (.018, .028), (.012, .044), (.018, .052), (0, .054)], (x - .145, Y - .28, 1.064), yg, 30); [pipe([(x - .145 + s * .10, Y - .30, 1.045), (x - .145 + s * .135, Y - .30, 1.05), (x - .145 + s * .135, Y - .26, 1.05), (x - .145 + s * .10, Y - .26, 1.045)], .005, yg, 6) for s in (-1, 1)]
    lathe([(0, 0), (.095, 0), (.105, .02), (.098, .10), (.06, .145), (.03, .155), (.012, .17), (.018, .18), (0, .185)], (x + .145, Y - .28, .974), yg, 30); tube([(x + .145 + .08, Y - .28, 1.03), (x + .145 + .15, Y - .28, 1.07), (x + .145 + .17, Y - .28, 1.12)], lambda t: .018 - .008 * t, yg, 10, 4); tube([(x + .06, Y - .28, 1.10), (x + .07, Y - .28, 1.21), (x + .145, Y - .28, 1.235), (x + .22, Y - .28, 1.21), (x + .23, Y - .28, 1.10)], .006, dk(), 8, 4)
    box((.60, .42, .09), (x, Y - .22, 1.53), wd, bev=.02); box((.5, .32, .01), (x, Y - .22, 1.483), M('grb', plastic, '#3a3634', .25, 3, .4), bev=0)
    # 냉장고. 왼쪽 벽. 자석이랑 급식표, 배달집 딱지
    fx, fy = X0 + .33, 3.42; rf = M('ref', plastic, '#dfe2dc', .25, 3, .35); box((.62, .66, 1.12), (fx, fy, .60), rf, bev=.025, seg=3); box((.62, .66, .50), (fx, fy, 1.42), rf, bev=.025, seg=3); [box((.03, .035, h), (fx + .325, fy + .24, z), M('rh', plastic, '#8f9490', .3, 3, .3), bev=.01) for z, h in ((.96, .30), (1.30, .22))]
    P_(2, .24, .24, (fx + .318, fy - .02, .92), pi / 2, curl=.004); pic(10, .10, .10, (fx + .318, fy - .20, 1.52), pi / 2); pic(11, .10, .10, (fx + .318, fy - .08, 1.50), pi / 2, rot=.08); [cyl(.016, .008, (fx + .324, fy + a, z), M('mg%d' % i, plastic, c, .3, i, .1), (0, pi / 2, 0), n=16) for i, (a, z, c) in enumerate(((-.02, 1.03, '#d03a2a'), (-.20, 1.50 + .06, '#e8b82a'), (.06, 1.36, '#2a6ac0')))]
    gb = M('jub', plastic, '#c8842a', .08, 3, .1); [lathe([(0, 0), (.045, 0), (.05, .02), (.05, .13), (.036, .17), (.022, .19), (.022, .215), (.026, .218), (.026, .235), (0, .236)], (fx - .10 + i * .13, fy + .12 * (i - .5), 1.67), gb, 20) for i in range(2)]; box((.30, .24, .10), (fx - .05, fy + .18, 1.72), M('box', concrete, '#c39a68', '#a27c4c', 4, .25), bev=.006)
    # 밥솥 받침이랑 전자레인지
    c = cw('y', 'f'); fy2 = 2.88; [box((.40, .36, .025), (X0 + .21, fy2 - .02, z), c, bev=.005) for z in (.10, .62, .98)]; [box((.025, .025, .98), (X0 + .03 + s * .36, fy2 - .02 + t * .165, .49), c, bev=.004) for s in (0, 1) for t in (-1, 1)]
    rk = M('rk', plastic, '#ece8dc', .25, 3, .3); lathe([(0, 0), (.12, 0), (.135, .03), (.14, .15), (.125, .20), (.07, .225), (0, .23)], (X0 + .21, fy2 - .02, .995), rk, 34); box((.05, .11, .06), (X0 + .345, fy2 - .02, 1.09), M('rkp', plastic, '#c86a7a', .3, 3, .2), bev=.012); box((.05, .16, .025), (X0 + .21, fy2 - .02, 1.235), M('rkp', plastic, '#c86a7a', .3), bev=.010); box((.34, .33, .24), (X0 + .21, fy2 - .02, .755), wh(), bev=.012); box((.01, .21, .17), (X0 + .385, fy2 - .06, .755), M('scr', plastic, '#1c2224', .05, 2, .15), bev=.002)
    # 현관. 한 단 낮은 타일, 신발장, 철문
    box((1.10, .06, .10), (1.65, 3.36, -.03), cw('x'), bev=.01); box((.05, 1.02, .10), (1.105, 3.88, -.03), cw('y'), bev=.01); sx = X1 - .17; box((.32, .84, .92), (sx, 3.86, .46), wd, bev=.006); [box((.016, .41, .86), (sx - .168, 3.86 + s * .208, .46), wd, bev=.005) or box((.018, .012, .09), (sx - .180, 3.86 + s * .04, .62), cw(), bev=.004) for s in (-1, 1)]; box((.35, .88, .03), (sx, 3.86, .935), cw('y'), bev=.006)
    dm = M('dor', metal, '#7f9a94', .15, .45, 3, .4, .3); box((.86, .05, 2.04), (1.57, YN + .04, 1.00), dm, bev=.008); [box((.05, .14, 2.10), (1.57 + s * .455, YN + .03, 1.02), con(), bev=.006) for s in (-1, 1)]; ball(.032, (1.90, YN - .03, .98), st()); box((.10, .03, .06), (1.88, YN + .00, 1.16), st(), bev=.005); box((.07, .02, .05), (1.57, YN + .01, 1.42), st(), bev=.004); box((.26, .012, .11), (1.57, YN + .01, .42), st(), bev=.003); tube([(1.80, YN, 1.30), (1.74, YN - .01, 1.26), (1.70, YN, 1.30)], .004, st(), 5, 5)
    # 신발들
    def shoe(x, y, a, L, c1, c2, h=.055):
        with rec() as r: u = M('su' + c1, plastic, c1, .55, 3, .4); so = M('so' + c2, plastic, c2, .6, 3, .5); ball((L * .20, L * .5, .014), (0, 0, .012), so, f=lambda q: Vector((q.x * (1 - .25 * math.cos(q.y / L * 5)), q.y, max(-.010, min(.010, q.z))))); ball((L * .19, L * .30, h), (0, -L * .17, .018), u, f=lambda q: Vector((q.x, q.y, max(0, q.z)))); [box((.010, L * .46, h * 1.05), (s * L * .165, L * .20, .018 + h * .5), u, (0, s * .12, 0), bev=.004) for s in (-1, 1)]; box((L * .30, .010, h * 1.25), (0, L * .43, .018 + h * .58), u, bev=.004)
        move(r.o, (x, y, -.06), (0, 0, a))
    for x, y, a, L, c1, c2 in ((1.28, 3.62, .1, .20, '#2f62a8', '#e8e4da'), (1.38, 3.64, .25, .20, '#2f62a8', '#e8e4da'), (1.58, 3.60, .02, .23, '#e8dce0', '#d8a0b0'), (1.69, 3.60, -.05, .23, '#e8dce0', '#d8a0b0'), (1.30, 3.98, .5, .28, '#6a4a2a', '#2a2420'), (1.42, 4.04, .7, .28, '#6a4a2a', '#2a2420'), (1.62, 3.94, 0, .24, '#2a2426', '#1a1818'), (1.72, 3.95, .06, .24, '#2a2426', '#1a1818')): shoe(x, y, a, L, c1, c2)
    [tube([(X1 - .40 + i * .05, 4.32, -.05), (X1 - .43 + i * .05, 4.34, .62), (X1 - .43 + i * .05, 4.33, .74), (X1 - .39 + i * .05, 4.32, .75)], .010 if i else .012, M('um%d' % i, plastic, ('#2a4a8a', '#c8483a')[i], .6, 3, .3), 8) for i in range(2)]
    # 신발장 옆 라면 상자. 병아리 들어갈 자리. 수건이랑 물그릇, 매단 알전구
    X, Y = 1.93, 3.14; bxm = M('box', concrete, '#c39a68', '#a27c4c', 4, .25); [box((.42, .008, .20), (X, Y + s * .15, .10), bxm, bev=.002) for s in (-1, 1)]; [box((.008, .30, .20), (X + s * .21, Y, .10), bxm, bev=.002) for s in (-1, 1)]; [box((.42, .10, .006), (X, Y + s * .195, .185), bxm, (s * -.6, 0, 0), bev=.001) for s in (-1, 1)]; P_(12, .40, .28, (X, Y, .008), 0, flat=True, rough=.85); lathe([(0, 0), (.035, 0), (.045, .02), (.041, .02), (.03, .005), (0, .005)], (X - .12, Y + .07, .01), ss, 18); ball((.09, .07, .020), (X + .10, Y - .04, .02), M('tw', plastic, '#e8b0b8', .95, 3, .2), f=lambda q: q * (1 + .3 * mnoise.noise(q * 40)))


def shinyst2(): return M('shs2', metal, '#c4c8c8', .04, .28, 3, .3, .2)


def jipD():
    """애들 방. 누나랑 같이 씀. 책상, 옷장, 깔아 둔 이불, 장난감"""
    b = X1 + .14; c = cw('y', 'f'); E_ = RX
    # 책상이랑 위 책꽂이(+x 벽)
    lt = M('dsk', wood, '#d8b07c', '#b88a54', 'y', .4, .6); x = E_ - .30; y = -.85; box((.58, 1.15, .03), (x, y, .69), lt, bev=.006); [box((.56, .025, .68), (x, y + s * .56, .34), lt, bev=.004) for s in (-1, 1)]; box((.50, .36, .13), (x, y + .36, .60), lt, bev=.004); [box((.52, .36, .17), (x, y + .36, .46 - i * .185), lt, bev=.005) or box((.014, .10, .015), (x - .268, y + .36, .46 - i * .185), dk(), bev=.004) for i in range(3)]
    [box((.24, .022, .72), (E_ - .13, y + q, 1.06), lt, bev=.004) for q in (-.56, 0, .56)]; [box((.24, 1.14, .022), (E_ - .13, y, z), lt, bev=.004) for z in (1.05, 1.42)]; box((.012, 1.14, .72), (E_ - .012, y, 1.06), lt, bev=0)
    P_(7, .54, .27, (E_ - .245, y - .28, 1.205), -pi / 2); box((.18, .54, .27), (E_ - .15, y - .28, 1.205), dk(), bev=0); P_(7, .40, .25, (E_ - .245, y + .26, .845), -pi / 2, (0, 0, .75, 1)); box((.18, .40, .25), (E_ - .15, y + .26, .845), dk(), bev=0)
    lm = M('lmpd', plastic, '#3a8a6a', .3, 3, .3); cyl(.075, .02, (E_ - .40, y - .44, .715), lm); tube([(E_ - .40, y - .44, .72), (E_ - .30, y - .46, .92), (E_ - .42, y - .36, 1.02)], .008, st(), 8, 6); lathe([(.02, .05), (.03, .05), (.075, -.02), (.070, -.02), (.02, .04)], (E_ - .43, y - .35, .99), lm, 24, (0, -.3, 0)); P_(12, .18, .25, (E_ - .42, y + .02, .708), .3, flat=True); [cyl(.0035, .15, (E_ - .36 + i * .02, y + .10, .712), M('pn%d' % i, plastic, k, .4, i, .1), (pi / 2, 0, .4 + i * .5), n=6) for i, k in enumerate(('#e8b82a', '#d03a2a', '#2a6ac0'))]
    lathe([(0, 0), (.035, 0), (.035, .09), (.031, .09), (.031, .01), (0, .01)], (E_ - .22, y - .50, .706), M('pcup', plastic, '#e07a4a', .3, 3, .2), 18); [cyl(.004, .16, (E_ - .22 + R.uniform(-.015, .015), y - .50 + R.uniform(-.015, .015), .80), M('pn%d' % (i % 3), plastic, '#e8b82a', .4), (R.uniform(-.15, .15), R.uniform(-.15, .15), 0), n=6) for i in range(5)]
    # 의자
    X, Y = 4.40, -.92; bl = M('chb', plastic, '#3a62a0', .8, 3, .3); box((.40, .40, .06), (X, Y, .42), bl, bev=.025); box((.05, .38, .30), (X - .20, Y, .74), bl, (0, -.1, 0), bev=.02); [tube([(X + s * .16, Y + t * .17, .40), (X + s * .19, Y + t * .19, 0)], .012, dk(), 8) for s in (-1, 1) for t in (-1, 1)]; [tube([(X - .17, Y + t * .15, .42), (X - .205, Y + t * .15, .80)], .012, dk(), 8) for t in (-1, 1)]
    # 옷장(+y 벽). 문에 스티커
    wx, wy = 4.35, RN - .26; box((1.15, .50, 1.86), (wx, wy, .93), c, bev=.008); [box((.565, .02, 1.40), (wx + s * .285, wy - .255, 1.13), cw(n='d'), bev=.006) or box((.565, .02, .36), (wx + s * .285, wy - .255, .22), cw(n='d'), bev=.006) or ball((.014, .014, .014), (wx + s * .05, wy - .275, 1.05), M('brs', metal, '#c8a04a', .1, .3, 2, .2, .2)) for s in (-1, 1)]; P_(9, .24, .24, (wx + .30, wy - .268, .92), 0, rot=.05); P_(9, .13, .13, (wx + .14, wy - .268, 1.18), 0, (0, .5, .5, 1), rot=-.2); P_(9, .13, .13, (wx - .22, wy - .268, .78), 0, (.5, 0, 1, .5), rot=.3)
    box((.46, .34, .22), (wx - .25, wy, 1.97), M('box', concrete, '#c39a68', '#a27c4c', 4, .25), (0, 0, .06), bev=.006); box((.40, .30, .16), (wx + .30, wy, 1.94), M('bx2', plastic, '#4a7ac0', .5, 3, .3), (0, 0, -.05), bev=.02)
    # 깔아 둔 이불 둘. 내 것은 별무늬, 누나 것은 꽃무늬
    fb = M('jl95', label, 'jip.png', .95, aged=.05, rim=0); ym = M('yo', plastic, '#e8dcc6', .95, 3, .2)
    def bed(x, y, k, a, seed):
        with rec() as r:
            box((.78, 1.55, .07), (0, 0, .036), ym, bev=.03, seg=4); u0, v0, u1, v1 = mun.cell(k)
            sheet(lambda u, v: Vector(((u - .5) * .88 + .02 * math.sin(v * 9 + seed), -.80 + v * 1.12, .10 + .045 * mnoise.noise(Vector((u * 3 + seed, v * 3.4, 0))) + .018 * mnoise.noise(Vector((u * 9, v * 9 + seed, 1))) - .085 * (abs((u - .5) * 2) ** 8 + (1 - v) ** 14) + (.03 * math.sin((v - .86) / .14 * pi) if v > .86 else 0))), 34, 40, fb, .035, uv=lambda u, v: (u0 + (u1 - u0) * u, v0 + (v1 - v0) * v))
            ball((.24, .15, .055), (0, .60, .12), M('pil%d' % k, plastic, '#f0ece0' if k == 6 else '#f0c8d0', .95, 3, .1), f=lambda q: Vector((max(-.21, min(.21, q.x)), q.y, q.z)))
        move(r.o, (x, y, 0), (0, 0, a))
    bed(2.90, -1.40, 6, .03, 1); bed(3.80, -1.45, 13, -.02, 5)
    # 장난감 통, 로봇, 딱지, 책가방, 실내화 주머니
    tx, ty = 2.68, .10 - .52; q = M('tb', plastic, '#e0b83a', .35, 3, .3); tx, ty = 5.02, .22; box((.38, .30, .20), (tx, ty, .10), q, bev=.02); cols = ('#d03a2a', '#2a6ac0', '#3a9a5a', '#e07a2a', '#7a4ab0')
    for i in range(12): k = R.randrange(3); p = (tx + R.uniform(-.13, .13), ty + R.uniform(-.09, .09), .22 + R.uniform(0, .04)); m = M('ty%d' % (i % 5), plastic, cols[i % 5], .3, i, .15); ball(.04, p, m) if k == 0 else box((.09, .06, .05), p, m, (R.random(), R.random(), R.random()), bev=.01) if k == 1 else cyl(.04, .03, p, m, (R.random(), R.random(), 0))
    rx, ry, rz = E_ - .15, y + .28, 1.43; ra = M('ty1', plastic, '#2a6ac0', .3); rb = M('ty0', plastic, '#d03a2a', .3); rw = wh(); box((.05, .07, .07), (rx, ry, rz + .13), ra, bev=.008); box((.045, .045, .045), (rx, ry, rz + .19), rw, bev=.008); [box((.035, .03, .08), (rx, ry + s * .055, rz + .125), rb, bev=.006) or box((.04, .032, .09), (rx, ry + s * .022, rz + .05), rw, bev=.006) or box((.055, .036, .018), (rx - .006, ry + s * .022, rz + .010), rb, bev=.004) for s in (-1, 1)]; tube([(rx, ry - .02, rz + .21), (rx, ry - .035, rz + .24)], .004, M('ty3', plastic, '#e0b83a', .3), 6); tube([(rx, ry + .02, rz + .21), (rx, ry + .035, rz + .24)], .004, M('ty3', plastic, '#e0b83a', .3), 6)
    bg = M('bag_', plastic, '#2f4f8a', .75, 3, .3); gx, gy = 4.86, -1.72; ball((.17, .11, .20), (gx, gy, .20), bg, (0, 0, .5), 4, lambda q: Vector((max(-.145, min(.145, q.x)), max(-.09, min(.09, q.y)), max(-.19, q.z)))); ball((.13, .05, .09), (gx - .05, gy - .085, .13), M('bag2', plastic, '#c8483a', .75, 3, .2), (0, 0, .5), 3, lambda q: Vector((max(-.11, min(.11, q.x)), q.y, max(-.075, min(.075, q.z)))))
    # 벽: 공룡 그림, 우주, 시간표, ABC, 가족 그림
    P_(11, .50, .50, (2.36, -1.45, 1.55), pi / 2, curl=.006); P_(3, .30, .30, (2.36, -.95, 1.40), pi / 2, rot=.03, curl=.01); P_(4, .28, .28, (2.36, -1.95, 1.40), pi / 2, rot=-.04, curl=.01); P_(10, .30, .30, (E_ - .012, .05, 1.42), -pi / 2, curl=.005); P_(15, .44, .44, (3.30, RN - .012, 1.45), 0, curl=.006)


def jipE():
    """베란다: 빨랫줄, 화분, 고무통, 창틀. 바깥 난간 벽"""
    y0, y1 = -3.62, YS - .12; T = .12; w = M('vw', plaster, '#ece7da', '#ddd6c6', .3, .5, 6, CH); al = fr()
    box((4.5, .12, .95), (0, y0, .43), w, bev=.01); [box((.12, 1.25, CH), (s * 2.26, (y0 + y1) / 2, CH / 2), w, bev=0) for s in (-1, 1)]; box((4.6, 1.3, .06), (0, (y0 + y1) / 2, CH + .03), ceil(), bev=0); box((4.5, 1.2, .04), (0, (y0 + y1) / 2, -.08), tile('tlv', '#c9a58a', .15, '#8f7a66'), bev=0)
    [box((.05, .07, 1.44), (-2.18 + i * 1.09, y0, 1.63), al, bev=.005) for i in range(5)]; [box((4.4, .07, .05), (0, y0, z), al, bev=.005) for z in (.93, 2.33)]
    # 천장 빨래 건조대에 옷
    [pipe([(-1.6, -3.0 + i * .16, 2.02), (1.6, -3.0 + i * .16, 2.02)], .008, st(), 6) for i in range(3)]; [tube([(s * 1.2, -2.84, 2.36), (s * 1.2, -2.84, 2.03)], .004, wh(), 5) for s in (-1, 1)]
    def cloth_(x, y, w_, h, c, sleeve=False):
        m = M('ct' + c, plastic, c, .95, 3, .1); sheet(lambda u, v: Vector((x + (u - .5) * w_ * (1 + .05 * v), y - .012 * math.sin(u * 8 + x * 5) * v - .01, 2.03 - v * h)), 12, 8, m, .010)
        if sleeve: [sheet(lambda u, v, s=s: Vector((x + s * (w_ * .5 + u * .11), y - .01, 2.02 - u * .10 - v * .13)), 4, 4, m, .010) for s in (-1, 1)]
    for x, y, a, h, c, s in ((-1.32, -3.0, .38, .50, '#f2efe6', True), (-.80, -3.0, .30, .40, '#3a62a0', True), (-.36, -3.0, .30, .40, '#e8c23a', True), (.50, -3.0, .34, .62, '#4a5a7a', False), (1.02, -3.0, .44, .55, '#d8a0a8', False), (-1.0, -2.68, .5, .7, '#e8e4da', False), (1.15, -2.68, .36, .34, '#7ab0a0', True)): cloth_(x, y, a, h, c, s)
    for i in range(8): cloth_(-.06 + i * .055 - .1, -2.84, .045, .13, ('#f2efe6', '#8a8d96', '#c8483a', '#2a4a8a')[i // 2 % 4])
    # 화분들, 상추 심은 스티로폼 상자
    pt = [M('pt%d' % i, plastic, c, .7, i, .5) for i, c in enumerate(('#8a3a2a', '#6b5a48', '#e4e0d4'))]; lf = [M('lf0', leaf, '#3f6e2c', '#7ea044'), M('lf1', leaf, '#4f7f34', '#98b850')]; so = M('soil', soil)
    for i, (x, h) in enumerate(((-2.0, .24), (-1.72, .18), (-1.48, .20), (1.62, .20), (1.92, .28))):
        lathe([(0, 0), (h * .40, 0), (h * .55, h), (h * .62, h), (h * .62, h * 1.1), (h * .50, h * 1.1), (h * .48, h * .95), (0, h * .95)], (x, -3.38, -.06), pt[i % 3], 22)
        for k in range(14 + i * 2): a = R.random() * TAU; L = h * R.uniform(1.0, 1.9); w0 = .018 if i % 2 else .035; b = R.uniform(.3, .9); sheet(lambda u, v, a=a, L=L, b=b, x=x, h=h, w0=w0: Vector((x + math.cos(a) * L * b * v ** 1.6 - math.sin(a) * (u - .5) * 2 * w0 * math.sin(min(1, v + .12) * pi), -3.38 + math.sin(a) * L * b * v ** 1.6 * .8 + math.cos(a) * (u - .5) * 2 * w0 * math.sin(min(1, v + .12) * pi), h * .9 - .06 + L * v * (1 - .45 * b * v))), 2, 6, lf[(i + k) % 2])
    box((.72, .30, .20), (.95, -3.40, .04), M('sty', plastic, '#f0efe8', .9, 3, .5), bev=.012); box((.66, .24, .02), (.95, -3.40, .135), so, bev=0)
    for i in range(10): cx = .67 + i % 5 * .14; cy = -3.46 + i // 5 * .12; [sheet(lambda u, v, a=a, cx=cx, cy=cy: Vector((cx + math.cos(a) * v * .075 - math.sin(a) * (u - .5) * .07 * math.sin((v * .8 + .2) * pi), cy + math.sin(a) * v * .075 + math.cos(a) * (u - .5) * .07 * math.sin((v * .8 + .2) * pi), .15 + .07 * v - .03 * v * v + .008 * math.sin(u * 14))), 4, 4, lf[1]) for a in [k * 1.05 + i for k in range(6)]]
    # 빨간 고무통, 세탁기, 빗자루
    rd = M('gmt', plastic, '#a03a28', .6, 3, .6); lathe([(0, 0), (.24, 0), (.31, .24), (.33, .25), (.33, .27), (.295, .26), (.225, .02), (0, .02)], (-.55, -3.25, -.06), rd, 34); wm = M('wm', plastic, '#e4e6e0', .3, 3, .4)
    tube([(2.12, -2.75, -.05), (2.14, -2.70, 1.15)], .012, M('ty3', plastic, '#e0b83a', .3), 8); box((.05, .24, .16), (2.12, -2.76, .02), M('brm', plastic, '#4a8a5a', .9, 3, .4), bev=.015)


def floor_():
    """노란 장판. 무늬가 되풀이되고 눌린 자국이 있음. 현관이랑 베란다 쪽은 안 보임"""
    g = Graph('jang'); x, y, z = g.xyz(); n = g.noise(1.4, 6, .62); f = g.noise(60, 4, .7); s = .165; fr_ = lambda v: g.math('ABSOLUTE', g.math('FRACT', v / s) - .5); a, b = fr_(x + y), fr_(x - y); ln = g.mx(g.step(a, .455, .475), g.step(b, .455, .475)); dot = g.step(a + b, .13, .10); gr = g.noise(1, 4, .6, v=g.sc((60, 7, 1)))
    col = g.mix('#d9b36c', '#c99c50', gr); col = g.mix(col, '#a97c3a', ln * .55); col = g.mix(col, '#b98a44', dot * .5); col = g.mix(col, '#ecd09a', g.step(n, .56, .74) * .30); col = g.mix(col, '#8a6428', g.step(n, .42, .28) * .22); seam = g.step(g.math('ABSOLUTE', x - .72), .0035, .0015); col = g.mix(col, '#6a4a20', seam * .8); burn = g.step(g.cell(.45, v=g.sc((1, 1, 1), off=(1.3, 2.2, 0))), .035, .02); col = g.mix(col, '#6a4522', burn * .7)
    room = g.step(x, 2.26, 2.28); col = g.mix(col, g.mix(col, '#e4c890', .35), room); return g.done(col, .20 + n * .14 + f * .05, 0, (1 - ln) * .4 + f * .12 + n * .3 - seam, .0015, 0)


CAM2 = {'jipA': ((1.7, 3.0, 1.55), (-.5, -2.0, 1.1), 78), 'jipB': ((1.2, 2.6, 1.6), (-.6, -1.2, .6), 74), 'jipC': ((-.2, .2, 1.6), (-.2, 4.2, .85), 82), 'jipD': ((2.7, .6, 1.7), (4.4, -1.3, .6), 84), 'jipE': ((.2, -2.0, 1.5), (-.3, -3.6, .8), 86)}
if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); random.seed(3)
    if what == 'jipG':
        x0, x1, y0, y1 = X0 - .02, RX + .02, YS - .1, YN + .02; g_ = floor_(); a = ground.flat(x0, x1, y0, y1, 0, g_, what, .4, 0); bm = bmesh.new(); bm.from_mesh(a.data); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.calc_center_median().x > 2.5 and f.calc_center_median().y > 1.2], context='FACES'); bm.to_mesh(a.data); bm.free()
        if prev: preview(A[-1], (0, -1.5, 1.6), (0, 2, 0), 60, (1000, 600), 20)
        else: ground.bake_flat(a, what, 4096, 4096, 8); one_material(a, what); export(what, [a])
    elif prev:
        ks = ['jipA', 'jipB', 'jipC', 'jipD', 'jipE'] if what == 'all' or what[:3] == 'all' else [what]; [globals()[k]() for k in ks]; obj('g', [(-9, -9, 0), (9, -9, 0), (9, 9, 0), (-9, 9, 0)], [(0, 1, 2, 3)], floor_())
        for p, e in (((0, -.4, 2.1), 26), ((-.6, 3.0, 2.1), 16), ((3.8, -.7, 2.1), 18)): l = bpy.data.lights.new('p', 'POINT'); l.energy = e; l.shadow_soft_size = .3; o = bpy.data.objects.new('p', l); bpy.context.collection.objects.link(o); o.location = p
        v = CAM2.get(what) or {'all0': ((1.75, 3.1, 1.55), (-.7, -1.6, .75), 80), 'all1': ((-1.5, -2.0, 1.6), (.5, 3.6, .8), 80), 'all2': CAM2['jipD'], 'all3': ((-1.2, .9, 1.45), (1.9, -1.4, .85), 76)}[what]; preview(A[-1], *v, (1100, 720), 40, sun=(.35, -.8, .55), power=4)
    else: globals()[what](); o = join(what); soft(o, 42); bake(o, what, 4096, 8, floor=what in ('jipB', 'jipD')); one_material(o, what); export(what, [o])
