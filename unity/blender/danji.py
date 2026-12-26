# 은하아파트 단지. 103동 문 쪽이 y=0, 앞이 -y. 화단(~-2.4), 보도(~-4.4), 주차장(~-14), 나무 밑 쉼터(~-19.5), 그 뒤가 105동 베란다
# danA 103동 일 층, danB 이 층부터, danC 베란다 쪽 한 동(세 군데 돌려 씀), danD 둘레(동 번호, 담, 정문), danE 살림살이, danF 풀이랑 등나무, dcar0~2 차, danG0~5 바닥
# 미리 보기: PV=폴더 ./run.sh danji.py danA ...   뽑기: ./run.sh danji.py danA danB ...
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys import *
import ground, mun
from kit import S as So
R = random.Random(23); pi = math.pi; W, D, F0, FH = 36.0, 9.0, .45, 2.7; H = F0 + FH * 5; ST = (-9.0, 9.0); Z1 = 3.15


def M(n, f, *a, **k): return bpy.data.materials.get(n) or f(n, *a, **k)
def lab(rough=.5, aged=.25): return M('dj%d' % int(rough * 100), label, 'danji.png', rough, aged=aged)
def pic(k, w, h, loc, a=0, sub=(0, 0, 1, 1), rot=0, curl=0):
    u0, v0, u1, v1 = mun.cell(k); return card(w, h, loc, lab(), (0, rot, a), (u0 + (u1 - u0) * sub[0], v0 + (v1 - v0) * sub[1], u0 + (u1 - u0) * sub[2], v0 + (v1 - v0) * sub[3]), curl=curl, nu=3, nv=3)
def txt(s, size, loc, mat, rot=(pi / 2, 0, 0), ex=.012):
    c = bpy.data.curves.new('t', 'FONT'); c.body = s; c.size = size; c.extrude = ex; c.align_x = 'CENTER'; c.align_y = 'CENTER'; c.resolution_u = 4; c.font = bpy.data.fonts.load('C:/Windows/Fonts/NanumGothicExtraBold.ttf' if os.path.exists('C:/Windows/Fonts/NanumGothicExtraBold.ttf') else 'C:/Windows/Fonts/malgunbd.ttf', check_existing=True)
    o = bpy.data.objects.new('t', c); bpy.context.collection.objects.link(o); bpy.context.view_layer.update(); me = bpy.data.meshes.new_from_object(o.evaluated_get(bpy.context.evaluated_depsgraph_get())); bpy.data.objects.remove(o)
    me.transform(Matrix.Translation(loc) @ Euler(rot).to_matrix().to_4x4()); me.materials.clear(); me.materials.append(mat); q = bpy.data.objects.new('txt', me); bpy.context.collection.objects.link(q); return q
def pipe(pts, r, m, n=10): return tube([Vector(p) for p in pts], r, m, n)


# 재질. 80년대 말에 지었고 두어 해 전에 새로 칠함. 크림색 벽에 계단실만 살구색
def wall(): return M('wal', plaster, '#ece5d4', '#a99c8c', .05, .38, 3, H)
def wallL(): return M('walL', plaster, '#ece5d4', '#a3968a', .30, .5, 3, Z1)
def peach(): return M('pch', plaster, '#dba98e', '#a3968a', .04, .38, 8, H)
def con(): return M('con', concrete, '#c4bcac', '#988e80', 3)
def fr(): return M('fr', plastic, '#e4e4de', .45, 3, .6)
def br(): return M('br', plastic, '#5c4636', .45, 5, .5)
def gl(): return M('gl', plastic, '#33454f', .07, 3, .25)
def st(): return M('st', steel, '#a3a8a9', .5, 3)
def dk(): return M('dk', plastic, '#38352f', .5, 3, .5)


def win(x, z, w, h, gate=False, y=0, f=None, cols=2, blind=None):
    """알루미늄 창. 앞이 -y"""
    f = f or fr(); box((w + .10, .10, h + .10), (x, y - .01, z), con(), bev=.008); box((w, .04, h), (x, y - .055, z), gl(), bev=0)
    for i in range(cols + 1): box((.05, .06, h), (x - w / 2 + i * w / cols, y - .085, z), f, bev=.006)
    for s in (-1, 1): box((w + .05, .06, .05), (x, y - .085, z + s * h / 2), f, bev=.006)
    box((w + .22, .20, .06), (x, y - .10, z - h / 2 - .07), con(), bev=.008)
    if blind: box((w * .46, .012, h - .06), (x + (R.choice((-1, 1))) * w * .25, y - .080, z), blind, bev=0)
    if gate:
        g = M('gt', metal, '#c9cdc8', .5, .45, 3, .3, .4)
        for i in range(int(w / .13) + 1): box((.014, .014, h + .14), (x - w / 2 + i * w / int(w / .13), y - .22, z), g, bev=0)
        for q in (-.52, 0, .52): box((w + .06, .012, .028), (x, y - .23, z + q * h), g, bev=0)
        for s in (-1, 1): [box((.03, .2, .03), (x + s * w / 2, y - .13, z + q * h), g, bev=0) for q in (-.5, .5)]
def gas(x, z0, z1):
    y_ = M('gas', metal, '#d8a42e', .4, .45, 6); pipe([(x, -.10, z0), (x, -.10, z1)], .022, y_, 8); [box((.10, .06, .03), (x, -.07, z), st(), bev=.003) for z in (z0 + .5, z1 - .3)]
def flue(x, z): s = M('flu', metal, '#c4c8c8', .35, .35, 9, .8, .3); pipe([(x, 0, z), (x, -.30, z), (x, -.36, z + .05), (x, -.36, z + .16)], .05, s, 12); cyl(.075, .05, (x, -.36, z + .20), s)
def body(z0, z1, mat, cuts=()):
    """앞, 옆만 있는 벽. 뒤는 안 보여서 뺌"""
    o = box((W, D, z1 - z0), (0, D / 2, (z0 + z1) / 2), mat, bev=0)
    if cuts: cut(o, cuts)
    bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.delete(bm, geom=[f for f in bm.faces if f.normal.y > .9 and f.calc_center_median().y > D - .05 or f.normal.z < -.9 and f.calc_center_median().z < z0 + .01], context='FACES'); bm.to_mesh(o.data); bm.free(); return o


def danA():
    """일 층. 계단 들어가는 데 둘, 방범창, 가스관, 우편함"""
    cuts = []
    for X in ST: cuts += [box((1.70, 1.2, 2.30), (X, 0, 1.30), None, bev=0), box((2.5, 4.6, 2.62), (X, 2.55, 1.46), None, bev=0)]
    body(0, Z1, wallL(), cuts); tile = M('hal', concrete, '#a59c8e', '#7c7264', 5, .7); box((W + .10, .12, .42), (0, .02, .18), con(), bev=.02)
    for i in range(12): x = -16.5 + i * 3; abs(abs(x) - 9) > 1.6 and [box((.5, .10, .22), (x, -.02, .22), dk(), bev=.005)] + [box((.52, .03, .02), (x, -.08, .14 + j * .05), con(), bev=0) for j in range(4)]
    for X in ST:
        box((2.48, 4.5, .06), (X, 2.55, .15), tile, bev=0); [box((2.1, .34, .15), (X, -.17 - i * .30, .075 - i * .0 - (.07 if i else 0)), con(), bev=.015) for i in range(2)]
        # 문틀, 문 두 짝은 안으로 열려 있음
        al = M('alu', metal, '#b7bab8', .15, .34, 4, .3, .4); [box((.07, .12, 2.28), (X + s * .82, .10, 1.30), al, bev=.006) for s in (-1, 1)]; box((1.7, .12, .07), (X, .10, 2.42), al, bev=.006)
        for s in (-1, 1): box((.035, .78, 2.18), (X + s * .80, .56, 1.28), al, bev=.005); box((.012, .62, 1.55), (X + s * .78, .56, 1.48), gl(), bev=0); pipe([(X + s * .75, .80, 1.05), (X + s * .72, .80, 1.05), (X + s * .72, .80, 1.45), (X + s * .75, .80, 1.45)], .012, st(), 8)
        # 처마랑 동 팻말
        box((2.9, 1.25, .15), (X, -.58, 2.78), con(), bev=.025); box((2.92, .05, .22), (X, -1.20, 2.77), peach(), bev=.01); [box((.14, 1.0, .30), (X + s * 1.30, -.48, 2.58), con(), bev=.02) for s in (-1, 1)]; ball((.12, .12, .07), (X, -.55, 2.67), M('lmp', plastic, '#f4efdc', .25, 1, .3))
        box((.95, .035, .50), (X - 1.62, -.04, 1.95), fr(), bev=.008); pic(13, .92, .46, (X - 1.62, -.062, 1.95), sub=(0, .25, 1, .75))
        # 우편함(왼쪽 벽), 게시물, 소화전(오른쪽 벽)
        box((.16, 1.00, .92), (X - 1.17, 1.65, 1.52), M('mb', metal, '#b9bdb8', .3, .42, 8, .3, .4), bev=.01); pic(12, .98, .90, (X - 1.085, 1.65, 1.52), pi / 2); [pic(k, .10, .16, (X - 1.06, 1.65 + q, z), pi / 2, rot=.3) for k, q, z in ((10, -.30, 1.86), (11, .22, 1.50), (6, .15, 1.22))]
        pic(6, .30, .30, (X + 1.235, 1.3, 1.62), -pi / 2, curl=.01); pic(9, .28, .28, (X + 1.235, 1.66, 1.56), -pi / 2, rot=.05, curl=.012); box((.14, .62, .85), (X + 1.18, 2.35, 1.25), M('hyd', metal, '#b8322a', .3, .4, 2, .3, .4), bev=.012)
        # 101호, 102호 철문. 우유 주머니랑 딱지처럼 붙은 전단
        for s in (-1, 1):
            y = 3.55; box((.06, .98, 2.06), (X + s * 1.21, y, 1.21), M('dor', metal, '#7f9a94', .35, .45, 3, .5, .5), bev=.01); box((.05, 1.10, .06), (X + s * 1.22, y, 2.27), con(), bev=.005); ball(.035, (X + s * 1.14, y - s * .38, 1.15), st()); box((.02, .22, .05), (X + s * 1.175, y, 1.02), st(), bev=.003); cyl(.018, .02, (X + s * 1.175, y, 1.62), dk(), (0, pi / 2, 0))
            box((.09, .20, .24), (X + s * 1.12, y - .36, .92), M('mlk', plastic, '#d8e8f0', .7, 4, .5), bev=.03); [pic(k, .11, .11, (X + s * 1.172, y + a, z), s * -pi / 2, rot=r_) for k, a, z, r_ in ((10, .22, 1.36, .1), (11, .08, 1.30, -.08), (10, .26, 1.20, -.15))]
        # 계단
        for i in range(8): box((1.12, .30, .17 * (i + 1)), (X + .64, 2.55 + i * .28, .18 + .085 * (i + 1)), tile, bev=.012); box((1.12, .04, .012), (X + .64, 2.42 + i * .28, .185 + .17 * (i + 1)), M('nos', metal, '#a88a4a', .3, .4, 3, .3, .4), bev=.002)
        pipe([(X + .06, 2.45, 1.05), (X + .06, 4.6, 2.35)], .024, M('hr', plastic, '#7a4a34', .4, 3, .5)); [pipe([(X + .06, 2.5 + i * .56, .20 + i * .34), (X + .06, 2.5 + i * .56, 1.08 + i * .34)], .010, dk(), 6) for i in range(4)]
    # 일 층 창: 부엌이랑 작은방. 방범창
    bl = [M('bl%d' % i, plastic, c, .9, i, .2) for i, c in enumerate(('#d8cfa8', '#c8d4dc', '#e0b8a8', '#efeadc'))]
    for X in ST:
        for s in (-1, 1): win(X + s * 3.0, F0 + 1.65, 1.4, .95, True, blind=R.choice(bl)); win(X + s * 6.3, F0 + 1.45, 1.9, 1.35, True, blind=R.choice(bl)); gas(X + s * 1.98, .5, Z1); box((.30, .16, .40), (X + s * 1.98, -.10, 1.35), M('met', plastic, '#cfd2cc', .4, 2, .6), bev=.02); cyl(.07, .02, (X + s * 1.98, -.19, 1.42), gl(), (pi / 2, 0, 0)); flue(X + s * 4.05, F0 + 2.05)
    for x in (-17.7, 0, 17.7): pipe([(x, -.08, .1), (x, -.08, Z1)], .055, M('pvc', plastic, '#d3d0c4', .5, 6, .8), 12); [box((.18, .05, .04), (x, -.05, z), st(), bev=.003) for z in (.7, 2.2)]
    # 자전거 둘이랑 킥보드. 문 옆에 세워 둠
    bike(-6.9, -.62, .12, '#c8322a', .80); bike(10.9, -.70, -.05, '#2f6ab0', .95); kick(-11.0, -.42)


def wheel(p, r, m, ax=0):
    """자전거 바퀴. 옆이 x"""
    tr = M('tr', plastic, '#2c2a28', .8, 4, .5); x, y, z = p; tube([(x + math.cos(i / 26 * TAU) * r, y, z + math.sin(i / 26 * TAU) * r) for i in range(27)], .019, tr, 8, cap=False); tube([(x + math.cos(i / 26 * TAU) * (r - .03), y, z + math.sin(i / 26 * TAU) * (r - .03)) for i in range(27)], .009, st(), 6, cap=False)
    for i in range(14): a = i / 14 * TAU; pipe([(x, y, z), (x + math.cos(a) * (r - .03), y, z + math.sin(a) * (r - .03))], .0025, st(), 4)
    cyl(.022, .09, (x, y, z), st(), (pi / 2, 0, 0), n=10)
def bike(x, y, a, c, s):
    m = M('bk' + c, tiny, c, .3, .4); sd = M('sd', plastic, '#25211e', .5, 3, .4)
    with rec() as r:
        rr = .25; A = Vector((-.42, 0, rr)); B = Vector((.42, 0, rr)); P = Vector((-.05, 0, .24)); Se = Vector((-.17, 0, .58)); Hd = Vector((.29, 0, .60)); wheel(A, rr, m); wheel(B, rr, m)
        for p, q, t in ((P, Se, .017), (P, Hd, .019), (Se, Hd - Vector((0, 0, .05)), .016)): pipe([p, q], t, m)
        for e in (-1, 1): o = Vector((0, e * .045, 0)); pipe([P + o * .5, A + o], .010, m, 8); pipe([Se + o * .3, A + o], .009, m, 8); pipe([Hd + o * .6 - Vector((0, 0, .08)), B + o], .012, m, 8)
        pipe([Hd - Vector((0, 0, .06)), Hd + Vector((-.03, 0, .16))], .014, st()); pipe([Hd + Vector((-.12, -.25, .22)), Hd + Vector((-.03, -.20, .20)), Hd + Vector((0, 0, .14)), Hd + Vector((-.03, .20, .20)), Hd + Vector((-.12, .25, .22))], .011, st(), 8); [pipe([Hd + Vector((-.17, e * .275, .23)), Hd + Vector((-.09, e * .235, .215))], .018, sd, 8) for e in (-1, 1)]
        pipe([Se, Se + Vector((-.03, 0, .12))], .013, st()); ball((.13, .07, .032), Se + Vector((-.05, 0, .14)), sd); cyl(.075, .012, P + Vector((0, .05, 0)), st(), (pi / 2, 0, 0)); [pipe([P + Vector((0, e * .06, 0)), P + Vector((e * .10, e * .06, -e * .09))], .008, st(), 6) for e in (-1, 1)]; [box((.09, .07, .02), P + Vector((e * .10, e * .10, -e * .09)), sd, bev=.004) for e in (-1, 1)]
        # 바구니, 흙받이, 보조 바퀴
        for i in range(7): z = .50 + i * .03; w = .10 + i * .006; pipe([(.37, -w, z), (.37 + .19 + i * .004, -w, z), (.37 + .19 + i * .004, w, z), (.37, w, z), (.37, -w, z)], .004, fr(), 5)
        for i in range(5): pipe([(.40 + i * .04, -.10, .50), (.40 + i * .045, -.14, .68)], .003, fr(), 4); pipe([(.40 + i * .04, .10, .50), (.40 + i * .045, .14, .68)], .003, fr(), 4)
        [sheet(lambda u, v, c_=c_: c_ + Vector((math.cos(.3 + u * 2.4) * (rr + .035), (v - .5) * .055, math.sin(.3 + u * 2.4) * (rr + .035))), 14, 2, m, .003) for c_ in (A, B)]
        if s < .9: [pipe([A + Vector((0, e * .05, 0)), A + Vector((0, e * .17, -.03)), A + Vector((0, e * .17, -.15))], .007, st(), 6) or cyl(.072, .03, A + Vector((0, e * .195, -.175)), M('tr2', plastic, '#e8e4da', .6, 5, .7), (pi / 2, 0, 0)) for e in (-1, 1)]
    move(r.o, (x, y, 0), (.10, 0, a), s)
def kick(x, y):
    m = M('kk', metal, '#c3c7ca', .05, .25, 2, .3, .3); b = M('kb', tiny, '#2a6ac0', .3, .3)
    with rec() as r:
        box((.52, .10, .022), (0, 0, .085), m, bev=.006); box((.46, .085, .004), (-.01, 0, .098), M('gr', plastic, '#2b2a2a', .9, 3, .3), bev=.001); pipe([(.25, 0, .08), (.31, 0, .12), (.24, 0, .82)], .015, m); pipe([(.24, -.17, .82), (.24, .17, .82)], .012, m); [pipe([(.24, e * .17, .82), (.24, e * .08, .82)], .018, b, 8) for e in (-1, 1)]; [cyl(.05, .024, (q, 0, .05), b, (pi / 2, 0, 0)) for q in (-.29, .32)]
    move(r.o, (x, y, 0), (.16, 0, .2))


def danB():
    """이 층부터 옥상까지. 계단실 창은 반 층씩 어긋남"""
    body(Z1, H, wall()); cr = [M('cr%d' % i, plastic, c, .9, i, .2) for i, c in enumerate(('#cfc6a8', '#b8c2c8', '#cbb0a4', '#ddd8ca', '#a9b5a0'))]
    for f in range(1, 5): z = F0 + f * FH; box((W + .06, .05, .10), (0, 0, z), con(), bev=.008)
    for X in ST:
        box((2.7, .16, H - Z1 - .02), (X, -.04, (H + Z1) / 2), peach(), bev=.015)
        for f in range(4): z = F0 + FH * (f + 1) + .10; win(X, z + .72 if f else z + .75, 1.45, 1.05, y=-.12, cols=2)
        for s in (-1, 1):
            for f in range(1, 5):
                z = F0 + f * FH; win(X + s * 3.0, z + 1.65, 1.4, .95, f == 1, blind=R.choice(cr), f=br() if R.random() < .25 else None); win(X + s * 6.3, z + 1.45, 1.9, 1.35, f == 1, blind=R.choice(cr) if R.random() < .8 else None, f=br() if R.random() < .25 else None); flue(X + s * 4.05, z + 2.05)
                if R.random() < .25: ac(X + s * 6.3 - .1, z + .28)
                if R.random() < .35: [box((.5, .22, .02), (X + s * 6.3 + .5, -.22, z + .70), con(), bev=0), lathe([(0, 0), (.07, 0), (.10, .14), (.09, .14), (0, .12)], (X + s * 6.3 + .36, -.22, z + .71), M('pot', plastic, '#a4553a', .8, 2, .6), 12), ball((.13, .11, .14), (X + s * 6.3 + .36, -.22, z + .95), M('lf0', leaf, '#3f6e2c', '#7ea044'), f=lambda c: c * (1 + .5 * mnoise.noise(c * 14)))]
            gas(X + s * 1.98, Z1, H - .4)
    for x in (-17.7, 0, 17.7): pipe([(x, -.08, Z1), (x, -.08, H)], .055, M('pvc', plastic, '#d3d0c4', .5, 6, .8), 12); [box((.18, .05, .04), (x, -.05, Z1 + 1 + i * 2.7), st(), bev=.003) for i in range(4)]
    roof()
def ac(x, z): u = M('acu', plastic, '#dcdcd2', .5, 7, .8); box((.80, .30, .56), (x, -.32, z), u, bev=.025); cyl(.21, .02, (x - .12, -.475, z), dk(), (pi / 2, 0, 0)); [tube([(x - .12 + math.cos(i / 20 * TAU) * q, -.49, z + math.sin(i / 20 * TAU) * q) for i in range(21)], .004, u, 4, cap=False) for q in (.06, .12, .18)]; [box((.04, .42, .04), (x + q, -.24, z - .30), st(), bev=0) for q in (-.3, .3)]; pipe([(x + .38, -.2, z + .1), (x + .48, -.1, z + .2), (x + .48, -.05, z + .7)], .02, fr(), 6)
def roof():
    box((W + .30, .26, .60), (0, -.02, H + .16), con(), bev=.03); [box((.26, D, .60), (s * W / 2, D / 2, H + .16), con(), bev=.03) for s in (-1, 1)]; obj('rf', [(-W / 2, 0, H), (W / 2, 0, H), (W / 2, D, H), (-W / 2, D, H)], [(0, 1, 2, 3)], con(), False)
    for X in ST: box((2.9, 3.6, 2.3), (X, 4.0, H + 1.15), wall(), bev=.02); box((3.1, 3.8, .16), (X, 4.0, H + 2.35), con(), bev=.02); tk = M('tnk', plastic, '#d8b04a', .5, 2, .7); lathe([(0, 0), (.95, 0), (1.05, .5), (1.0, 1.3), (.5, 1.62), (.2, 1.66), (.2, 1.74), (0, 1.74)], (X + 3.6, 3.4, H + .5), tk, 26); [box((.1, .1, .6), (X + 3.6 + q, 3.4, H + .25), st(), bev=0) for q in (-.7, .7)]
    for x in (-13.5, -3.2, 4.8, 14.6):
        pipe([(x, 1.2, H), (x, 1.2, H + 2.6)], .022, st(), 6); [pipe([(x - .5 + i * .05, 1.2, H + 2.5 - i * .16), (x + .5 - i * .05, 1.2, H + 2.5 - i * .16)], .010, st(), 5) for i in range(5)]


def danC():
    """베란다 쪽. 집마다 창틀 색이 다르고 빨래, 이불, 화분이 다름"""
    body(0, H, wall()); nx = 4; u = W / nx; cl = [M('cl%d' % i, plastic, c, .95, i, .2) for i, c in enumerate(('#b98a80', '#93a4b4', '#d6c698', '#e6e0d0', '#b7a3a8', '#a3b39a'))]; pot = M('pot', plastic, '#a4553a', .8, 2, .6); rail = M('rl', metal, '#5a7f92', .5, .5, 3, .3, .4); lf = [M('lf0', leaf, '#3f6e2c', '#7ea044'), M('lf1', leaf, '#4f7f34', '#98b850')]; al = M('alb', metal, '#b0b2ae', .2, .35, 5, .3, .3); in_ = M('ind', plastic, '#574a3e', .9, 2, .3)
    for f in range(1, 5): box((W + .06, .05, .10), (0, 0, F0 + f * FH), con(), bev=.008)
    box((W + .10, .12, .42), (0, .02, .18), con(), bev=.02)
    for i in range(nx):
        X = -W / 2 + u * (i + .5); m = -1 if i % 2 else 1
        for f in range(5):
            z = F0 + f * FH; c = X - m * 1.35; w = 5.2; E = 1.15; F = R.choice((fr(), fr(), br(), al)); open_ = R.random() < .22 and f > 0
            win(X + m * 3.05, z + 1.40, 2.0, 1.45, f == 0, f=F, blind=R.choice(cl) if R.random() < .7 else None)
            box((w, E, .14), (c, -E / 2, z), con(), bev=.015); [box((.12, E, FH), (c + s * w / 2, -E / 2, z + FH / 2), wall(), bev=.01) for s in (-1, 1)]; box((w - .1, .02, FH - .2), (c, -.02, z + FH / 2), in_, bev=0)
            if open_:   # 샷시 안 한 집. 쇠 난간
                for j in range(int(w / .13)): box((.014, .014, .98), (c - w / 2 + .08 + j * .13, -E + .03, z + .56), rail, bev=0)
                box((w, .045, .04), (c, -E + .03, z + 1.08), rail, bev=.005); box((w, .03, .03), (c, -E + .03, z + .15), rail, bev=0); win(c, z + 1.2, w * .72, 2.1, f=fr(), cols=4)
                pipe([(c - w / 2 + .2, -E * .55, z + 2.15), (c + w / 2 - .2, -E * .55, z + 2.15)], .012, st(), 6)
                for j in range(9): q = c - w / 2 + .5 + j * .5; hh = R.uniform(.45, .85); sheet(lambda a, b, q=q, hh=hh, z=z: Vector((q + (a - .5) * .42, -E * .55 - .02 * math.sin(a * 9 + q), z + 2.14 - b * hh)), 6, 5, R.choice(cl), .012)
            else:       # 창틀을 단 집
                box((w, .10, .95), (c, -E + .05, z + .53), wall() if f % 2 else peach(), bev=.012); box((w - .06, .03, 1.50), (c, -E + .07, z + 1.78), gl(), bev=0)
                for j in range(5): box((.055, .07, 1.52), (c - w / 2 + .06 + j * (w - .12) / 4, -E + .04, z + 1.78), F, bev=.006)
                for q in (1.02, 2.20, 2.54): box((w - .02, .07, .055), (c, -E + .04, z + q), F, bev=.006)
                if R.random() < .75: k = R.randrange(4); [box(((w - .3) / 4 - .06, .010, 1.10), (c - w / 2 + .06 + (j + .5) * (w - .12) / 4, -E + .050, z + 1.62), cl[(i * 5 + f * 3) % 6], bev=0) for j in range(4) if (j + k) % 3 == 0]
            for s in (-1, 1): 0
            if f and R.random() < .22:   # 난간에 넌 이불
                q = c + R.uniform(-1.4, 1.4); mm = R.choice(cl); sheet(lambda a, b, q=q, z=z: Vector((q + (a - .5) * 1.5, -E - .03 - .02 * math.sin(a * 13), z + 1.10 - b * .95)), 14, 5, mm, .035)
            if R.random() < .45:   # 화분 받침
                q = c + R.choice((-1, 1)) * 1.6; box((1.1, .24, .02), (q, -E - .14, z + .78), rail, bev=0); [box((.012, .012, .16), (q - .54 + j * .12, -E - .26, z + .86), rail, bev=0) for j in range(10)]
                for j in range(3): x = q - .34 + j * .34; lathe([(0, 0), (.07, 0), (.10, .15), (.09, .15), (0, .13)], (x, -E - .14, z + .79), pot, 12); ball((.14, .12, .15), (x, -E - .14, z + 1.05), lf[j % 2], (0, 0, j), 2, lambda c_, j=j: c_ * (1 + .5 * mnoise.noise(c_ * 12 + Vector((j, 0, 0)))))
            if R.random() < .3: lathe([(0, .03), (.12, .015), (.24, .03), (.31, .07), (.30, .075), (.12, .03), (0, .04)], (c + m * 2.35, -E - .30, z + 1.55), M('dsh', plastic, '#dcdcd4', .4, 2, .5), 24, (1.05, 0, .5)); pipe([(c + m * 2.35, -E, z + 1.40), (c + m * 2.35, -E - .26, z + 1.42), (c + m * 2.35, -E - .28, z + 1.55)], .015, st(), 6)
            if R.random() < .35: ac(X + m * 3.05, z + .42)
        pipe([(X + m * 1.72, -.08, .1), (X + m * 1.72, -.08, H)], .05, M('pvc', plastic, '#d3d0c4', .5, 6, .8), 12)
    roof()


def danD():
    """동 번호, 둘레 담장, 정문 기둥, 가로등, 현수막"""
    nb = M('nb', plastic, '#2a5f8c', .6, 2, .4); gr = M('fg', metal, '#3f7f62', .4, .5, 2, .3, .5); c = con()
    for s in (-1, 1): txt('103', 3.0, (s * 18.03, 4.5, 11.0), nb, (pi / 2, 0, s * pi / 2)); txt('은하아파트', .95, (s * 18.03, 4.5, 8.6), nb, (pi / 2, 0, s * pi / 2)); txt('105', 3.0, (s * 18.03, -25.9, 11.0), nb, (pi / 2, 0, s * pi / 2)); txt('은하아파트', .95, (s * 18.03, -25.9, 8.6), nb, (pi / 2, 0, s * pi / 2))
    # 서쪽 끝 담이랑 개나리, 동쪽은 정문
    def fence(x0, y0, x1, y1):
        L = math.hypot(x1 - x0, y1 - y0); a = math.atan2(y1 - y0, x1 - x0); T = lambda t, z: (x0 + (x1 - x0) * t / L, y0 + (y1 - y0) * t / L, z)
        for i in range(max(1, int(L / 2))): t = (i + .5) * L / int(L / 2); box((L / int(L / 2) - .01, .20, .55), T(t, .26), c, (0, 0, a), bev=.02)
        [pipe([T(0, z), T(L, z)], .02, gr, 6) for z in (.72, 1.45)]; [pipe([T(i * .14, .53 if i % 14 else .3), T(i * .14, 1.45)], .026 if i % 14 == 0 else .008, gr, 6) for i in range(int(L / .14) + 1)]
    fence(-20.6, -20.4, -20.6, -.2); fence(20.6, -4.2, 20.6, -.2); fence(20.6, -20.4, 20.6, -14.2)
    for y in (-4.2, -14.0):
        box((.95, .95, 2.35), (20.6, y, 1.17), M('gbr', mun.brickw, seed=4), bev=.012); box((1.15, 1.15, .14), (20.6, y, 2.41), c, bev=.02); ball(.17, (20.6, y, 2.64), M('lmp', plastic, '#f4efdc', .25, 1, .3))
    box((.05, .60, 1.75), (20.10, -4.2, 1.25), M('gst', metal, '#d9d6c8', .1, .3, 4, .2, .2), bev=.01); [txt(s, .27, (20.06, -4.2, 1.92 - i * .33), nb, (pi / 2, 0, -pi / 2), .006) for i, s in enumerate('은하아파트')]
    # 가로등 둘, 사이에 현수막
    lp = M('lp', metal, '#4f6f62', .3, .45, 5, .3, .4)
    for x, y in ((-7.6, -14.6), (4.4, -14.6), (17.4, -14.6)): cyl(.13, .5, (x, y, .25), lp, r2=.09); pipe([(x, y, .4), (x, y, 3.7)], .048, lp); ball((.23, .23, .25), (x, y, 3.92), M('lmp', plastic, '#f4efdc', .25, 1, .3)); cyl(.10, .08, (x, y, 3.70), lp)
    fl = M('flg', label, 'danji_flag.png', .8, aged=.12); sheet(lambda u, v: Vector((-7.5 + u * 11.8, -14.6 + .10 * math.sin(u * 5.2) + .02 * math.sin(v * 5 + u * 12), 2.62 + v * .85 - .10 * 4 * u * (1 - u))), 40, 6, fl, .004, uv=lambda u, v: (1 - u, v)) if False else sheet(lambda u, v: Vector((-7.5 + u * 11.8, -14.55 + .10 * math.sin(u * 5.2) + .02 * math.sin(v * 5 + u * 12), 2.62 + v * .85 - .10 * 4 * u * (1 - u))), 40, 6, M('flb', plastic, '#efece0', .85, 3, .3), .004); sheet(lambda u, v: Vector((-7.5 + (1 - u) * 11.8, -14.538 + .10 * math.sin((1 - u) * 5.2) + .02 * math.sin(v * 5 + (1 - u) * 12), 2.62 + v * .85 - .10 * 4 * u * (1 - u))), 40, 6, fl)


def danE():
    """쉼터 뼈대, 긴 의자, 경비실, 헌 옷 함, 분리수거, 공중전화, 알림판, 화단 둘레"""
    c = con(); wd = M('wd', wood, '#b07c48', '#74492a', 'x', .55, 1.1); wv = M('wv', wood, '#b07c48', '#74492a', 'y', .55, 1.1); g = M('fg', metal, '#3f7f62', .4, .5, 2, .3, .5)
    # 화단 가장자리 돌, 회양목 앞
    for s0, s1 in ((-20, -10.4), (-7.6, 7.6), (10.4, 20)):
        n = int(s1 - s0); [box(((s1 - s0) / n - .012, .13, .24), (s0 + (i + .5) * (s1 - s0) / n, -2.42 + R.uniform(-.006, .006), .08), c, (R.uniform(-.02, .02), 0, 0), bev=.018) for i in range(n)]
    [box((.13, 2.35, .24), (x, -1.24, .08), c, bev=.018) for x in (-10.4, -7.6, 7.6, 10.4)]; [box((.985, .15, .22), (-19.5 + i, y, -.01), c, (R.uniform(-.015, .015), 0, 0), bev=.018) for i in range(40) for y in (-4.42, -14.05)]
    # 등나무 쉼터 5x3.2
    X, Y = -1.6, -16.9
    for sx in (-1, 0, 1):
        for sy in (-1, 1): box((.20, .20, 2.45), (X + sx * 2.3, Y + sy * 1.35, 1.2), c, bev=.025)
    for sy in (-1, 1): box((5.6, .14, .20), (X, Y + sy * 1.35, 2.52), c, bev=.02)
    for i in range(12): box((.09, 3.5, .12), (X - 2.6 + i * .473, Y, 2.68), wv, bev=.01)
    def bench(x, y, a, back=False):
        with rec() as r:
            [box((1.7, .088, .035), (0, -.16 + i * .105, .42), wd, bev=.008) for i in range(4)]; [box((.09, .42, .40), (q, 0, .20), c, bev=.02) for q in (-.62, .62)]
            if back: [box((1.7, .035, .088), (0, .24 + i * .02, .58 + i * .13), wd, (-.15, 0, 0), bev=.008) for i in range(2)]; [box((.05, .05, .5), (q, .26, .60), g, (-.15, 0, 0), bev=.005) for q in (-.62, .62)]
        move(r.o, (x, y, 0), (0, 0, a))
    bench(X - 1.2, Y - 1.0, 0); bench(X + 1.2, Y - 1.0, 0); bench(X - 1.2, Y + 1.0, 0); bench(8.4, -15.6, pi, True); bench(-12.2, -15.6, pi, True)
    # 쉼터 가운데 돌 장기판
    box((.62, .62, .06), (X + .1, Y + .02, .66), M('jg', concrete, '#d8d0c0', '#aea492', 6, .5), bev=.012); cyl(.14, .62, (X + .1, Y + .02, .32), c); [pipe([(X + .1 - .24 + i * .06, Y - .22, .692), (X + .1 - .24 + i * .06, Y + .26, .692)], .0022, dk(), 4) for i in range(9)]; [pipe([(X + .1 - .24, Y - .22 + i * .0533, .692), (X + .1 + .24, Y - .22 + i * .0533, .692)], .0022, dk(), 4) for i in range(10)]
    [cyl(.17, .40, (X + .1 + dx, Y + .02 + dy, .20), c, r2=.15) for dx, dy in ((.62, 0), (-.62, 0))]
    # 경비실
    X, Y = 15.4, -16.9; w = M('gwl', plaster, '#e9e0c8', '#6f9a8c', .33, .7, 5, 2.5); box((2.3, 2.1, 2.4), (X, Y, 1.2), w, bev=.02); box((2.8, 2.6, .16), (X, Y, 2.48), c, bev=.03); box((2.86, 2.66, .10), (X, Y, 2.44), M('gtr', plastic, '#2a5f8c', .5, 3, .5), bev=.01)
    for a, dx, dy, ww in ((pi, 0, 1.05, 1.7), (-pi / 2, -1.15, 0, 1.4), (pi / 2, 1.15, 0, 1.4)):
        with rec() as r: win(0, 1.52, ww, 1.0)
        move(r.o, (X + dx, Y + dy, 0), (0, 0, a))
    pic(4, .95, .30, (X, Y + 1.36, 2.20), pi, (0, .18, 1, .82)); box((1.0, .05, .34), (X, Y + 1.33, 2.20), fr(), bev=.008); box((.72, .05, 1.95), (X + .72, Y - 1.06, 1.0), M('gdr', metal, '#8aa8b4', .3, .4, 3, .4, .4), bev=.01); 
    lathe([(0, 0), (.16, 0), (.19, .30), (.18, .30), (0, .28)], (X - 1.5, Y + .9, 0), M('pot', plastic, '#a4553a', .8, 2, .6), 16); box((.34, .34, .42), (X - 1.42, Y - .3, .21), M('chr', plastic, '#2f62a8', .5, 3, .6), bev=.03); box((.34, .05, .42), (X - 1.42, Y - .46, .60), M('chr', plastic, '#2f62a8', .5), bev=.03)
    # 헌 옷 함
    X, Y = -14.6, -15.2; m = M('hon', metal, '#2c7a4c', .5, .45, 3, .8, .6); box((.95, .80, 1.35), (X, Y, .80), m, bev=.03); box((1.0, .86, .10), (X, Y, 1.50), m, bev=.03); box((.62, .06, .20), (X, Y + .41, 1.25), dk(), bev=.01); pic(3, .74, .70, (X, Y + .408, .74), pi); [box((.08, .08, .14), (X + s * .40, Y + t * .32, .07), dk(), bev=.005) for s in (-1, 1) for t in (-1, 1)]
    # 분리수거 자루 넷이 걸린 틀, 묶어 둔 신문
    X, Y = -17.4, -15.5
    for i in range(5): pipe([(X - 1.7 + i * .85, Y - .35, 0), (X - 1.7 + i * .85, Y - .35, 1.05), (X - 1.7 + i * .85, Y + .35, 1.05), (X - 1.7 + i * .85, Y + .35, 0)], .018, st(), 8)
    for s in (-1, 1): pipe([(X - 1.7, Y + s * .35, 1.05), (X + 1.7, Y + s * .35, 1.05)], .018, st(), 8)
    sk = M('sk', plastic, '#ece7d6', .9, 3, .6)
    for i in range(4):
        x = X - 1.275 + i * .85; ball((.36, .33, .52), (x, Y, .53), sk, f=lambda q, i=i: Vector((q.x * (1 + .16 * (1 - (q.z / .52) ** 2)), q.y * (1 + .14 * (1 - (q.z / .52) ** 2)), q.z)) + q * .10 * mnoise.noise(q * 5 + Vector((i, 0, 0)))); pic(14, .34, .30, (x, Y + .385, .60), pi, ((i % 2) * .5, .5 - (i // 2) * .5, (i % 2) * .5 + .5, 1 - (i // 2) * .5))
        for _ in range(6): cyl(.032, .12, (x + R.uniform(-.2, .2), Y + R.uniform(-.16, .16), 1.04), M('cn%d' % (_ % 3), metal, ('#c8322a', '#2a6ab0', '#c9ccc8')[_ % 3], .1, .3, _, .4, .2), (R.random() * 3, R.random() * 3, 0), n=12) if i == 0 else box((.10, .07, .22), (x + R.uniform(-.2, .2), Y + R.uniform(-.16, .16), 1.02), (M('gb%d' % (_ % 2), plastic, ('#3c6a3a', '#6a4422')[_ % 2], .15, _, .3) if i == 1 else M('nw', plastic, '#cfc8b4', .9, 5, .6)), (R.random(), R.random(), R.random() * 3), bev=.02)
    for j in range(3):
        h = R.uniform(.22, .40); x = X + 2.15 + (j % 2) * .1; y = Y - .3 + j * .34; [box((.40, .28, .018), (x + R.uniform(-.008, .008), y + R.uniform(-.008, .008), .012 + k * .019), M('nw', plastic, '#cfc8b4', .9, 5, .6), (0, 0, R.uniform(-.04, .04)), bev=.003, seg=1) for k in range(int(h / .019))]; [box((.42, .012, h + .02), (x, y, h / 2), dk(), bev=0), box((.012, .30, h + .02), (x, y, h / 2), dk(), bev=0)]
    # 공중전화 칸
    X, Y = 11.8, -15.4; b = M('ph', metal, '#3a7fc0', .25, .35, 3, .4, .4); [box((.06, .06, 2.15), (X + s * .45, Y + t * .45, 1.08), b, bev=.008) for s in (-1, 1) for t in (-1, 1)]; box((1.02, 1.02, .24), (X, Y, 2.26), b, bev=.02); box((.98, .98, .06), (X, Y, .03), c, bev=.01); txt('공중전화', .19, (X, Y + .515, 2.26), M('wht', plastic, '#f4f4ee', .4, 1, .2), (pi / 2, 0, pi), .005)
    gs = M('gls', plastic, '#a9c2c8', .06, 3, .25); [box((.012, .84, 1.45), (X + s * .45, Y, 1.30), gs, bev=0) for s in (-1, 1)]; box((.84, .012, 1.45), (X, Y - .45, 1.30), gs, bev=0); [box((.02, .86, .05), (X + s * .45, Y, z), b, bev=0) for s in (-1, 1) for z in (.55, 2.05)]
    box((.34, .20, .50), (X, Y - .30, 1.22), M('phb', plastic, '#d8dcd8', .35, 3, .4), bev=.03); box((.20, .02, .10), (X + .04, Y - .195, 1.38), dk(), bev=.004); [box((.026, .012, .022), (X + .01 + i % 3 * .04, Y - .195, 1.26 - i // 3 * .035), dk(), bev=.003) for i in range(12)]; pipe([(X - .12, Y - .18, 1.40), (X - .12, Y - .15, 1.36), (X - .12, Y - .15, 1.18), (X - .12, Y - .18, 1.14)], .022, dk(), 8); tube([(X - .12, Y - .17, 1.13), (X - .16, Y - .12, .95), (X - .08, Y - .14, .90), (X - .02, Y - .20, 1.0)], .008, st(), 6, 6); box((.5, .30, .03), (X, Y - .28, .94), b, bev=.008)
    # 알림판. 유리 문 안에 종이
    X, Y = 13.0, -3.7; [pipe([(X + s * .95, Y, 0), (X + s * .95, Y, 2.05)], .035, g) for s in (-1, 1)]; box((1.95, .10, 1.10), (X, Y, 1.42), g, bev=.015); box((1.82, .012, .82), (X, Y - .052, 1.34), M('bdc', plastic, '#7f9f7a', .9, 3, .4), bev=0); pic(5, 1.82, .16, (X, Y - .056, 1.86), sub=(0, .33, 1, .67)); [pic(k, s, s * 1.0, (X + x, Y - .066, z), rot=r_, curl=.012) for k, s, x, z, r_ in ((6, .40, -.64, 1.40, .02), (7, .42, -.14, 1.37, -.02), (8, .38, .32, 1.42, .03), (9, .26, .72, 1.50, -.05), (11, .24, .70, 1.16, .04), (10, .20, -.38, 1.08, .06))]
    # 잔디밭 팻말, 주차 금지 통, 고무 화분
    for x in (-13.4, 4.2): pic(15, .46, .30, (x, -2.0, .62), 0, (0, .22, 1, .80)); box((.50, .02, .34), (x, -1.985, .62), fr(), bev=.006); [box((.04, .02, .60), (x + s * .15, -1.97, .30), wv, bev=.004) for s in (-1, 1)]
    for x, y in ((-.6, -5.0), (.9, -5.1)): lathe([(0, 0), (.20, 0), (.20, .03), (.13, .05), (.035, .60), (.03, .62), (0, .62)], (x, y, .0), M('cone', plastic, '#d85a24', .5, 3, .6), 24); lathe([(.093, .26), (.070, .40)], (x, y, 0), M('cw', plastic, '#efece0', .4, 3, .5), 24)
    for i in range(9): x = 15.2 + (i % 3) * .5 if i < 6 else -16.0 - (i - 6) * .55; y = -.45 - (i // 3) * .5 if i < 6 else -.5; h = R.uniform(.24, .36); lathe([(0, 0), (h * .42, 0), (h * .55, h), (h * .62, h), (h * .62, h * 1.1), (h * .48, h * 1.1), (0, h)], (x, y, .05), M('pt%d' % (i % 2), plastic, ('#8a3a2a', '#6b5a48')[i % 2], .7, i, .6), 18)
    # 장독 셋. 101호 화단
    gz = M('gz', glaze); [lathe([(0, 0), (.6 * s, 0), (s, .8 * s), (1.02 * s, 1.2 * s), (.7 * s, 1.9 * s), (.76 * s, 1.95 * s), (.76 * s, 2.0 * s), (.86 * s, 2.02 * s), (.5 * s, 2.2 * s), (.1 * s, 2.24 * s), (0, 2.3 * s)], (x, y, .06), gz, 26) for x, y, s in ((-13.0, -.55, .23), (-12.4, -.50, .19), (-12.75, -1.0, .15))]


def danF():
    """회양목, 화단 꽃, 등나무 잎이랑 꽃송이, 벽 밑 풀"""
    lf = [M('h1', leaf, '#3f6e2c', '#7ea044'), M('h2', leaf, '#4f7f34', '#98b850')]; pk = [M('fl%d' % i, plastic, c, .8, i, .1) for i, c in enumerate(('#e0487a', '#f0f0ec', '#c03048', '#f0c030'))]
    def leaves(n, at, s0, s1, mat, up=.5):
        vs, fs, uv = [], [], []
        for i in range(n):
            c = Vector(at()); u = Vector((R.gauss(0, 1), R.gauss(0, 1), R.gauss(0, up))).normalized(); w = u.cross(Vector((R.gauss(0, 1), R.gauss(0, 1), 1))).normalized(); L = R.uniform(s0, s1); k = len(vs); vs += [c - u * L, c + w * L * .5, c + u * L, c - w * L * .5]; fs.append((k, k + 1, k + 2, k + 3)); uv += [(.5, 0), (1, .5), (.5, 1), (0, .5)]
        return obj('lv', vs, fs, mat, False, uv)
    core = lambda a, b, y, w, h: ball((1, 1, 1), ((a + b) / 2, y, h * .5), lf[0], sub=5, f=lambda q: Vector((max(-1, min(1, q.x * 1.6)) * (b - a) / 2, max(-1, min(1, q.y * 1.35)) * w, max(-1, min(1, q.z * 1.35)) * h * .5)) + q * .06 * mnoise.noise(q * 40))
    core(-20, 20, -19.0, .34, .82)
    for a, b in ((-20, -10.6), (-7.4, 7.4), (10.6, 20)):   # 화단 앞줄 회양목
        L = b - a; core(a, b, -2.08, .16, .44); leaves(int(L * 330), lambda: (R.uniform(a, b), -2.08 + R.gauss(0, .13), .08 + abs(R.gauss(.30, .15))), .04, .075, lf[0]); leaves(int(L * 90), lambda: (R.uniform(a, b), -2.08 + R.gauss(0, .14), R.uniform(.42, .60)), .03, .055, lf[1])
    leaves(12000, lambda: (R.uniform(-20, 20), -19.0 + R.gauss(0, .30), abs(R.gauss(.55, .28)) + .05), .06, .11, lf[0]); leaves(5000, lambda: (R.uniform(-20, 20), -19.0 + R.gauss(0, .26), R.uniform(.80, 1.0)), .05, .09, lf[1])      # 105동 앞 생울타리
    for i in range(26):      # 철쭉 덤불
        x = R.uniform(-19, 19); y = R.uniform(-1.5, -.55)
        if abs(abs(x) - 9) < 1.9 or -13.6 < x < -12: continue
        s = R.uniform(.22, .42); leaves(260, lambda: Vector((x, y, s * .8)) + Vector((R.gauss(0, 1), R.gauss(0, 1), R.gauss(0, .8))).normalized() * s * R.uniform(.6, 1.05), .03, .055, lf[i % 2]); leaves(70, lambda: Vector((x, y, s * .85)) + Vector((R.gauss(0, 1), R.gauss(0, 1), abs(R.gauss(0, .9)))).normalized() * s * R.uniform(.95, 1.1), .022, .034, pk[i % 3])
    for i in range(90):      # 잔풀
        x = R.uniform(-19.5, 19.5); y = R.choice((R.uniform(-1.8, -.2), R.uniform(-18.4, -14.4), -4.33))
        if y > -2.4 and abs(abs(x) - 9) < 1.5: continue
        bx, by = x, y; leaves(16, lambda: (bx + R.gauss(0, .05), by + R.gauss(0, .04), R.uniform(.01, .10)), .03, .06, lf[1], 3)
    # 등나무: 기둥 타고 올라간 줄기, 위에 덮인 잎, 늘어진 보라 꽃
    X, Y = -1.6, -16.9; bk = M('bark', wood, '#7a6a56', '#4a3c2e', 'z', .9, 1.2)
    for sx, sy in ((-1, -1), (1, 1), (0, -1), (-1, 1)):
        for q in range(2): tube([(X + sx * 2.3 + math.cos(t * 1.1 + q * 3) * .15, Y + sy * 1.35 + math.sin(t * 1.1 + q * 3) * .15, t * .27) for t in range(10)], .032, bk, 8, 4)
    leaves(9500, lambda: (X + R.uniform(-2.9, 2.9), Y + R.uniform(-1.9, 1.9), 2.74 + abs(R.gauss(0, .13))), .05, .10, lf[1]); leaves(2600, lambda: (X + R.uniform(-2.9, 2.9), Y + R.choice((-1, 1)) * R.uniform(1.5, 1.95), 2.70 - abs(R.gauss(0, .22))), .05, .09, lf[0]); vi = [M('vi0', plastic, '#9a7ac8', .8, 1, .1), M('vi1', plastic, '#c0a8e0', .8, 2, .1)]
    for i in range(46): x = X + R.uniform(-2.7, 2.7); y = Y + R.uniform(-1.7, 1.7); L = R.uniform(.22, .40); leaves(60, lambda: (lambda t: (x + R.gauss(0, .055 * (1 - t) + .008), y + R.gauss(0, .055 * (1 - t) + .008), 2.66 - t * L))(R.random()), .016, .028, vi[i % 2])


# ── 차 ── 그 무렵 흔하던 모양으로 새로 그린 것. 앞이 -y
def loft(secs, mat, n=28, e=4.0):
    vs, fs = [], []
    for y, w, z0, z1 in secs:
        for i in range(n): a = (i + .5) / n * TAU; c, s = math.cos(a), math.sin(a); vs.append((w * math.copysign(abs(c) ** (2 / e), c), y, (z0 + z1) / 2 + (z1 - z0) / 2 * math.copysign(abs(s) ** (2 / e), s)))
    for j in range(len(secs) - 1):
        for i in range(n): a, b = j * n + i, j * n + (i + 1) % n; fs.append((a, a + n, b + n, b))
    fs += [tuple(range(n)), tuple(range((len(secs) - 1) * n, len(secs) * n))[::-1]]; o = obj('loft', vs, fs, mat); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free(); return o
def spl(keys, n=36):
    """몇 군데만 적은 단면을 매끄럽게 이음"""
    out = []
    for i in range(n + 1):
        t = i / n * (len(keys) - 1); k = min(int(t), len(keys) - 2); f = t - k; p = [keys[max(k - 1, 0)], keys[k], keys[k + 1], keys[min(k + 2, len(keys) - 1)]]; out.append(tuple(.5 * (2 * b + (c - a) * f + (2 * a - 5 * b + 4 * c - d) * f * f + (3 * b - a - 3 * c + d) * f ** 3) for a, b, c, d in zip(*p)))
    return out
def car(c, L, wd, hh, plate, hatch=False):
    pa = M('pa', shinyp, c); gs = M('cg', shinyp, '#1c262c', .06, 0); bk = M('cb', plastic, '#26272a', .6, 3, .5); ch = M('cc', shiny, '#c9cdd0', .2); hl = M('hl', shinyp, '#dfe6ea', .08, .1); rl = M('rlt', shinyp, '#b01c1c', .12, .1); og = M('ogl', shinyp, '#e08a24', .12, .1); h = L / 2; w = wd / 2; bz = hh * .635
    loft(spl([(-h, w * .91, .33, .62), (-h + .09, w * .965, .24, .70), (-h + .55, w * .99, .20, .755), (-h + 1.25, w, .19, bz * .95), (0, w, .19, bz * 1.02), (h - 1.1, w, .19, bz * 1.05), (h - .40, w * .97, .22, bz * (1.05 if hatch else 1.02)), (h - .07, w * .95, .26, bz * .98), (h, w * .90, .34, bz * .90)]), pa, 36, 5.5)
    f0, r0 = -h * .43, (h - .10 if hatch else h * .74); tp = hh; g = [(f0, w * .80, bz * .86, bz * .98), (f0 + .30, w * .775, bz * .86, bz + (tp - bz) * .52), (f0 + .66, w * .735, bz * .86, tp - .045), (.25, w * .725, bz * .86, tp - .012), (r0 - (.55 if hatch else .80), w * .735, bz * .86, tp - .05), (r0 - (.22 if hatch else .36), w * .77, bz * .86, bz + (tp - bz) * .60), (r0, w * .80, bz * .86, bz * 1.0)]; loft(spl(g), gs, 36, 5.0)
    # 지붕이랑 기둥은 차 색
    S_ = spl(g); top = [s for s in S_ if s[3] > tp - .16]
    sheet(lambda u, v: (lambda s: Vector(((u - .5) * 2 * s[1] * .955, s[0], s[3] + .006 - .040 * abs((u - .5) * 2) ** 3)))(top[min(len(top) - 1, int(v * (len(top) - 1) + .5))]), 14, len(top) - 1, pa, .014)
    def rim(sx, y0, y1, r=.017):   # 창 위아래를 따라가는 띠
        q = [s for s in S_ if y0 <= s[0] <= y1]; tube([Vector((sx * (s[1] * .965 + .002), s[0], s[3] - .030)) for s in q], r, pa, 8)
    for sx in (-1, 1):
        rim(sx, f0, r0); M_ = [s for s in S_]; near = lambda y: min(M_, key=lambda s: abs(s[0] - y))
        for y in (.02 if not hatch else .12,): s = near(y); sheet(lambda u, v, s=s, y=y, sx=sx: Vector((sx * (s[1] * (1.012 - .055 * v ** 2.4)), y + (u - .5) * .085, bz + (s[3] - bz - .03) * v)), 2, 8, pa, .012)
        s = near(r0 - (.62 if hatch else .92)); sheet(lambda u, v, s=s, sx=sx: Vector((sx * (s[1] * (1.012 - .055 * v ** 2.4)), s[0] + (u - .5) * (.12 + .10 * (1 - v)) + .10 * (1 - v), bz + (s[3] - bz - .03) * v)), 2, 8, pa, .012)
        # 문 금, 손잡이, 옆 몰딩, 거울
        for y in (f0 + .42, .02 if not hatch else .12, r0 - (.62 if hatch else .80)): tube([Vector((sx * (w + .001), y, .30)), Vector((sx * (w + .002), y, bz * .80)), Vector((sx * (w * .975), y, bz * .99))], .0045, bk, 5)
        [box((.02, .14, .028), (sx * (w + .006), y, bz * .84), pa if hatch else ch, bev=.006) for y in (-.12, r0 - .78 if not hatch else -.05)]; box((.022, L * .66, .055), (sx * (w + .004), .06, .50), bk, bev=.008); ball((.085, .055, .06), (sx * (w + .055), f0 + .46, bz * 1.06), pa if not hatch else bk); box((.05, .07, .03), (sx * (w - .01), f0 + .46, bz * 1.03), bk, bev=.005)
        # 바퀴집, 바퀴
        for y in (-h + .86, h - .84):
            cyl(.355, .05, (sx * (w - .018), y, .315), bk, (0, pi / 2, 0), n=32, bev=.01); lathe([(.12, -.085), (.265, -.09), (.295, -.06), (.295, .06), (.265, .09), (.12, .085)], (sx * (w - .075), y, .295), M('tyr', plastic, '#25242a', .85, 3, .5), 32, (0, pi / 2, 0))
            lathe([(0, .012), (.05, .02), (.09, .008), (.17, .016), (.195, .03), (.20, .0)], (sx * (w + .012), y, .295), ch, 28, (0, sx * pi / 2, 0)); [box((.012, .035, .06), (sx * (w + .024), y + math.cos(a) * .125, .295 + math.sin(a) * .125), bk, (-a, 0, 0) if False else (a + pi / 2, 0, 0), bev=.005) for a in [k / 8 * TAU for k in range(8)]]
        # 앞뒤 등
        box((.36, .07, .135), (sx * w * .655, -h + .005, .575), hl, (-.12, 0, sx * .06), bev=.03, seg=4); box((.10, .10, .13), (sx * w * .90, -h + .050, .575), og, (-.12, 0, sx * .5), bev=.03, seg=4); (box((.13, .05, .34), (sx * w * .80, h - .02, bz * .86), rl, (0, 0, -sx * .3), bev=.02) if hatch else box((.34, .06, .15), (sx * w * .62, h - .015, bz * .82), rl, (0, 0, -sx * .18), bev=.02)); not hatch and box((.10, .062, .13), (sx * w * .46, h + .002, bz * .82), og, (0, 0, -sx * .1), bev=.015)
    for y, s in ((-h - .02, -1), (h + .02, 1)): sheet(lambda u, v, y=y, s=s: Vector(((u - .5) * 2 * w * .985, y - s * (.13 * abs((u - .5) * 2) ** 6) + s * .03 * math.sin(v * pi), .27 + v * .20)), 16, 5, pa if not hatch else bk, .03); box((w * 1.5, .05, .045), (0, y + s * .012, .39), bk, bev=.01)
    box((w * .72, .03, .10), (0, -h + .012, .63), bk, bev=.01); [box((w * .70, .012, .010), (0, -h - .006, .60 + i * .022), ch, bev=.002) for i in range(4)]; pic(plate, .34, .17, (0, -h - .068, .40), 0, (0, .25, 1, .75)); pic(plate, .34, .17, (0, h + .012, bz * .80 if not hatch else .60), pi, (0, .25, 1, .75)); [tube([(sx * .30 + .1, f0 - .02, bz * 1.0), (sx * .30 - .25, f0 + .16, bz * 1.17)], .008, bk, 5) for sx in (-1, 1)]; pipe([(w * .7, f0 + .1, bz), (w * .72, f0 + .35, tp + .25)], .004, bk, 5); box((w * 1.4, L * .5, .1), (0, 0, .20), bk, bev=.02)
def shinyp(name, c, rough=.16, dirt=.35):
    g = Graph(name); n = g.noise(3, 5); f = g.noise(40, 4); x, y, z = g.xyz(); col = g.mix(c, g.mix(c, '#ffffff', .10), n); col = g.mix(col, '#8a7d68', g.step(z + (n - .5) * .3, .50, .18) * dirt * (.4 + f)); col = g.mix(col, '#221e1a', g.step(g.dirt(.03), .4, .95) * .5); return g.done(col, rough + f * .05 + g.step(z, .5, .2) * .25, 0, n * .02, .002, .004)
def dcar0(): car('#b9bec2', 4.45, 1.70, 1.40, 0)
def dcar1(): car('#e9e7df', 3.45, 1.50, 1.42, 1, True)
def dcar2():
    """파란 1톤 트럭"""
    pa = M('pb', shinyp, '#2a5aa8', .25, .5); gs = M('cg', shinyp, '#1c262c', .06, 0); bk = M('cb', plastic, '#26272a', .6, 3, .5); ch = M('cc', shiny, '#c9cdd0', .2); hl = M('hl', shinyp, '#dfe6ea', .08, .1); og = M('ogl', shinyp, '#e08a24', .12, .1); w = .82; Y = -2.35
    K_ = spl([(Y, w * .95, .38, 1.12), (Y + .05, w * .985, .34, 1.20), (Y + .22, w, .33, 1.52), (Y + .40, w * .985, .33, 1.82), (Y + .62, w * .975, .33, 1.915), (Y + 1.40, w * .97, .33, 1.92), (Y + 1.52, w * .96, .36, 1.88)], 48); loft(K_, pa, 40, 11)
    sheet(lambda u, v: Vector(((u - .5) * 1.42, (lambda z: (lambda i: K_[i][0] + (K_[i + 1][0] - K_[i][0]) * (z - K_[i][3]) / (K_[i + 1][3] - K_[i][3]))(next(i for i in range(len(K_) - 1) if K_[i][3] <= z <= K_[i + 1][3])))(1.20 + v * .56) - .022 + .02 * abs((u - .5) * 2) ** 3, 1.20 + v * .56)), 12, 10, gs, .02)
    for sx in (-1, 1):
        sheet(lambda u, v, sx=sx: Vector((sx * (w * 1.003 - .045 * v), Y + .30 + v * .20 + u * (.98 - v * .20), 1.18 + v * .56)), 6, 5, gs, .012); tube([(sx * (w + .004), Y + .34, .50), (sx * (w + .004), Y + .27, 1.14), (sx * (w * .985), Y + .50, 1.80)], .006, bk, 5); tube([(sx * (w + .004), Y + 1.36, .50), (sx * (w * .962), Y + 1.36, 1.80)], .006, bk, 5); box((.02, .15, .03), (sx * (w + .008), Y + 1.20, 1.05), bk, bev=.006)
        pipe([(sx * w, Y + .34, 1.55), (sx * (w + .16), Y + .22, 1.52)], .012, bk, 6); box((.05, .13, .25), (sx * (w + .18), Y + .20, 1.44), bk, bev=.015); box((.30, .05, .17), (sx * .56, Y - .005, .80), hl, bev=.03); box((.09, .055, .17), (sx * .76, Y + .02, .80), og, bev=.02)
        for y, k in ((Y + .72, 1), (1.42, 1)):
            box((.10, .80, .30), (sx * (w - .06), y, .62), bk, bev=.05); lathe([(.12, -.09), (.27, -.095), (.31, -.06), (.31, .06), (.27, .095), (.12, .09)], (sx * (w - .10), y, .31), M('tyr', plastic, '#25242a', .85, 3, .5), 32, (0, pi / 2, 0)); lathe([(0, .02), (.06, .03), (.09, .0), (.17, -.01), (.20, .03), (.205, 0)], (sx * (w - .005), y, .31), M('whl', metal, '#d9dbd6', .3, .4, 2, .3, .4), 26, (0, sx * pi / 2, 0))
        # 짐칸 옆문
        box((.045, 2.85, .36), (sx * .84, .92, .97), pa, bev=.012); [box((.02, .05, .38), (sx * .866, -.48 + i * .70, .97), pa, bev=.004) for i in range(5)]; box((.05, .05, .75), (sx * .84, -.50, 1.18), pa, bev=.008); box((.08, .30, .10), (sx * .70, 2.40, .62), M('rlt', shinyp, '#b01c1c', .12, .1), bev=.01)
    box((1.70, 2.90, .06), (0, .92, .78), M('bed', metal, '#4a5a6a', 1.2, .5, 3, 1, .8), bev=.01); box((1.70, .045, .36), (0, 2.36, .97), pa, bev=.012); box((1.70, .05, .06), (0, -.50, 1.55), pa, bev=.01); [box((.04, .04, .72), (-.6 + i * .4, -.50, 1.18), pa, bev=.005) for i in range(4)]; box((.75, 3.9, .16), (0, .3, .52), bk, bev=.02)
    box((1.62, .08, .20), (0, Y - .02, .46), M('bmp', plastic, '#c9ccc8', .4, 3, .6), bev=.03); box((1.0, .02, .12), (0, Y - .002, 1.0), bk, bev=.006); pic(2, .34, .17, (0, Y - .068, .47), 0, (0, .25, 1, .75)); pic(2, .34, .17, (0, 2.40, .60), pi, (0, .25, 1, .75))
    # 실린 것: 과일 상자랑 접어 둔 천막
    cx = M('box', concrete, '#c39a68', '#a27c4c', 4, .25); [box((.46, .34, .26), (-.55 + (i % 3) * .50, -.15 + (i // 3 % 3) * .38, .95 + (i // 9) * .27), cx, (0, 0, R.uniform(-.05, .05)), bev=.008) for i in range(15)]; ball((.72, .55, .22), (0, 1.75, .92), M('trp', plastic, '#2f62a8', .6, 3, .6), f=lambda q: q * (1 + .35 * mnoise.noise(q * 5)))


def gnd():
    """바닥 한 장. 화단 흙, 보도블록, 아스팔트 주차장, 쉼터 블록이 자리마다 다름"""
    g = Graph('dg'); x, y, z = g.xyz(); big = g.noise(.4, 5, .6); mid = g.noise(2.2, 6, .65); fine = g.noise(60, 5, .75); grit = g.cell(95); ax = g.math('ABSOLUTE', x); edge = lambda a, b, s=.02: g.step(y, a, a + s) * g.step(y, b + s, b)
    def brk(bw, rh, c1, c2, mo, v):
        b = g.n('TexBrick', offset=.5, squash=1.0); g.put(v, b.inputs['Vector']); b.inputs['Scale'].default_value = 1.0
        for k, q in (('Mortar Size', .0045), ('Mortar Smooth', .25), ('Brick Width', bw), ('Row Height', rh), ('Bias', 0)): b.inputs[k].default_value = q
        b.inputs['Color1'].default_value = (0, 0, 0, 1); b.inputs['Color2'].default_value = (1, 1, 1, 1); b.inputs['Mortar'].default_value = (.5, .5, .5, 1); r, _, _ = g.xyz(So(g, b.outputs[0])); m = So(g, b.outputs[1]); return g.mix(g.mix(c1, c2, r), mo, m * .85), m, r
    w = g.warp(.006, 5); wx, wy, _ = g.xyz(w); a, am, ar = brk(.20, .10, '#b3aca0', '#978f83', '#5a5246', w); red, _, _ = brk(.20, .10, '#b87862', '#9c5c4a', '#5a4238', w); band = g.step(g.math('ABSOLUTE', g.math('FRACT', x / 1.6) - .5), .33, .325); a = g.mix(a, red, 1 - band); a = g.mix(a, '#5a5044', g.step(g.noise(.8, 7, .66), .52, .70) * .35)
    b, bm_, br_ = brk(.30, .30, '#a9a496', '#8f897b', '#4e5434', w); b = g.mix(b, '#6a6048', g.step(g.noise(.7, 7, .66), .50, .70) * .4)
    # 아스팔트: 자갈, 갈라진 데, 땜질, 기름, 흰 줄
    t = g.mix('#66635e', '#4b4843', big); t = g.mix(t, '#9a948a', g.step(grit, .34, .12) * .5); ck = g.mx(g.cracks(.5, .010, .46, .56, .5, 2), g.cracks(1.5, .008, .58, .66, .3, 6)); t = g.mix(t, '#24211d', ck * .8); wn = (g.noise(1.5, 4) - .5) * .12; pt = 0
    for a0, a1, b0, b1 in ((-6.5, 2.6, -13.2, -11.9), (8.6, 12.8, -8.2, -6.9), (11.7, 12.9, -13.9, -8.2), (-15.5, -13.9, -12.6, -10.2)): q = g.step(x + wn, a0, a0 + .02) * g.step(x + wn, a1, a1 - .02) * g.step(y + wn, b0, b0 + .02) * g.step(y + wn, b1, b1 - .02); pt = q if isinstance(pt, int) else g.mx(pt, q); t = g.mix(t, '#3f3c38', pt * .7); oil = g.step(g.cell(.42, v=g.sc((1, 1, 1), off=(3, 1, 0))), .16, .02) * g.step(y, -9.6, -9.0); t = g.mix(t, '#26231f', oil * .7)
    worn = g.step(g.noise(7, 6, .7), .36, .54); f = g.math('ABSOLUTE', g.math('FRACT', (x + 20) / 2.4) - .5); slot = g.step(f, .478, .481) * edge(-9.2, -4.6) * g.step(x, -1.0, -1.2) + g.step(g.math('ABSOLUTE', y + 9.2), .055, .045) * g.step(x, -1.0, -1.2); hum = g.step(g.math('ABSOLUTE', x - 17.6), .30, .27) * edge(-13.6, -5.2) * g.step(g.math('FRACT', y / 1.0), .5, .51); t = g.mix(t, '#e6e2d6', g.sat(slot) * worn * .88); t = g.mix(t, '#d8a82a', hum * worn * .9)
    # 분필 사방치기
    ch, _ = g.image('chalk.png', g.vec((x - 5.0) / 3.4, (y + 8.6) / 1.8, 0)); ins = g.step(x, 5.0, 5.02) * g.step(x, 8.4, 8.38) * g.step(y, -8.6, -8.58) * g.step(y, -6.8, -6.82); cr, _, _ = g.xyz(ch); t = g.mix(t, '#f2ece0', cr * ins * g.step(fine, .34, .56) * .85)
    so = g.mix('#6b5438', '#8c7350', mid); so = g.mix(so, '#4a3826', g.step(fine, .5, .7) * .5); so = g.mix(so, '#6f8440', g.step(g.noise(1.3, 6, .7), .42, .58) * .75)
    path = g.step(g.math('ABSOLUTE', ax - 9.0), 1.42, 1.40); bed = g.mx(g.step(y, -2.42, -2.40) * (1 - path), g.step(y, -18.4, -18.5)); road = edge(-14.0, -4.44); south = g.step(y, -14.0, -14.02)
    col = g.mix(a, b, south); col = g.mix(col, t, road); col = g.mix(col, so, bed); col = g.mix(col, '#33291e', g.step(y, -.25, 0) * .5)
    leafy = g.step(g.cell(5.0, v=g.warp(.3, 2)), .085, .07) * g.step(y, -13.0, -15.5) * g.step(g.noise(.9, 4), .42, .56); col = g.mix(col, g.mix('#8a9a4a', '#a88a4a', mid), leafy * .8); h = g.mix(g.mix((1 - am) + ar * .3, (1 - bm_) + br_ * .3, south), g.step(grit, .4, .1) * .5 + fine * .25 - ck, road); hh, _, _ = g.xyz(h) if hasattr(h, 'links') else (None, None, None)
    return g.done(col, .84 + fine * .08 - oil * road * .35, 0, (1 - am) * (1 - road) * (1 - bed) * (1 - south) + (1 - bm_) * south * (1 - bed) + road * (g.step(grit, .4, .1) * .5 - ck + pt * .3) + fine * .25 + bed * mid, .008, 0)


FLAT = {'danG0': (-20, 0, -4.4, .1, 4096, 1024), 'danG1': (0, 20, -4.4, .1, 4096, 1024), 'danG2': (-20, 0, -14.0, -4.4, 4096, 2048), 'danG3': (0, 20, -14.0, -4.4, 4096, 2048), 'danG4': (-20, 0, -20.5, -14.0, 2048, 1024), 'danG5': (0, 20, -20.5, -14.0, 2048, 1024)}
CAM = {'danA': ((-11.5, -5.2, 1.6), (-8.2, 0, 1.5), 62), 'danB': ((-14, -14, 1.6), (-4, 0, 7.5), 74), 'danC': ((-12, -13, 1.6), (-3, 0, 6.5), 78), 'danD': ((4, -8, 1.6), (-3, -15, 2.2), 74), 'danE': ((6, -8.5, 2.4), (-3, -17, 1.0), 74), 'danF': ((3, -9, 2.2), (-3, -17, 1.6), 70), 'dcar0': ((-3.4, -4.0, 1.5), (0, 0, .6), 46), 'dcar1': ((-3.0, -3.4, 1.4), (0, 0, .6), 46), 'dcar2': ((-3.8, -4.4, 1.7), (0, 0, .8), 48)}
RES = {'dcar0': 2048, 'dcar1': 2048, 'dcar2': 2048, 'danF': 2048}

if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); random.seed(3)
    if what in FLAT:
        x0, x1, y0, y1, w, h = FLAT[what]; o = ground.flat(x0, x1, y0, y1, 0, gnd(), what, .16, .006); c = Vector(((x0 + x1) / 2, (y0 + y1) / 2, 0))
        if prev: preview(A[-1], tuple(c + Vector((-3, -6, 5.5))), tuple(c), 60, (1000, 600), 20)
        else: ground.bake_flat(o, what, w, h, 8); one_material(o, what); export(what, [o])
    else:
        globals()[what]()
        if prev:
            obj('g', [(-60, -60, -.001), (60, -60, -.001), (60, 60, -.001), (-60, 60, -.001)], [(0, 1, 2, 3)], concrete('pg', '#8a857a', '#6a655c')); preview(A[-1], *CAM[what], (1100, 700), 20, sun=(.5, -.6, .85) if what in ('danA', 'danB', 'danC') or what[:4] == 'dcar' else (.5, .6, .85), power=3)
        else: o = join(what); soft(o, 42); bake(o, what, RES.get(what, 4096), 8, floor=what in ('danA', 'danE') or what[:4] == 'dcar'); one_material(o, what); export(what, [o])
