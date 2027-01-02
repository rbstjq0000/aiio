# 뽑기 1등 무선 조종차 「질풍」(rcx). 길이 42센티 버기랑 조종기. 차 가운데(땅에서 10.5센티)가 원점, 앞이 -y, 위가 +z, 숫자는 밀리
# 바퀴 자리는 RcMom.cs랑 같아야 함: 옆 115, 앞뒤 130, 바퀴 가운데 높이 -47.5, 반지름 57.5
# 미리 보기: PV=폴더 ./run.sh rc.py rcx (여러 장)   뽑기: ./run.sh rc.py rcx   스티커는 labels29.py(img/rc.png)
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from jna import *
PARTS.clear()
GROUND = -105


def gloss(name, c, pic=True, rough=.16):
    """반질반질한 껍데기. 스티커는 껍데기 위에 바로 얹음"""
    g = Graph(name); mid = g.noise(60, 3); sw = g.noise(1, 3, .6, v=g.sc((130, 900, 500), v=g.warp(.008, 80))); col = g.mix(c, c, 0); r = rough
    if pic: p, a = g.image('rc.png', g.uv('lab')); col = g.mix(c, p, a); r = g.mix('#282828', '#4a4a4a', a); r = g.math('ADD', rough, a * .16)
    scr = g.step(sw, .72, .76); col = g.mix(col, '#ffffff', scr * .13); col = g.mix(col, '#2c1a14', g.step(g.dirt(.012), .35, .95) * .35); col = g.mix(col, '#ffffff', g.edge(.0009, 200, .52, .76) * .22)
    return g.done(col, r + mid * .05 + scr * .12, 0, mid * .03, .0003, .0009)


def G(n, *a, **k): return bpy.data.materials.get(n) or gloss(n, *a, **k)
def Uv(x0, y0, w, h): return lambda u, v: ((x0 + w * u) / 2048, 1 - (y0 + h * (1 - v)) / 2048)
RED, BK, GY, CR, YL = '#c8101a', '#18171a', '#8f9399', '#efe6cf', '#ffc80e'


# ── 껍데기 ── (앞뒤 자리, 아래 반 너비, 위 반 너비, 아래 높이, 위 높이)
SEC = [(-192, 15, 12, -42, -26), (-184, 22, 17, -45, -17), (-168, 29, 22, -48, -8), (-140, 36, 27, -51, 2), (-110, 42, 30, -53, 10), (-80, 48, 32, -54, 18), (-58, 52, 33, -55, 25), (-30, 53, 36, -55, 24), (0, 53, 37, -55, 22), (40, 53, 37, -55, 22), (60, 52, 35, -55, 25), (84, 48, 32, -53, 25), (110, 42, 28, -49, 20), (136, 35, 23, -44, 12), (152, 28, 19, -40, 4), (158, 20, 14, -36, -4)]
def sec(y):
    for a, b in zip(SEC, SEC[1:]):
        if y <= b[0]: t = (y - a[0]) / (b[0] - a[0]); t = max(0, min(1, t)); return [p + (q - p) * t for p, q in zip(a[1:], b[1:])]
    return SEC[-1][1:]
def skin(y, t, off=0):
    """t 0이 +x 쪽 아래, 1이 -x 쪽 아래. 옆 0~.36, 모서리 ~.44, 지붕은 가운데가 살짝 볼록"""
    wb, wt, zb, zt = sec(y); s = 1 if t <= .5 else -1; q = min(t, 1 - t); r = min(9, (zt - zb) * .3, wt * .5)
    if q < .36: u = q / .36; x = wb + (wt - wb) * (u * .25 + .75 * u * u); z = zb + (zt - r - zb) * u; n = (1, .22)
    elif q < .44: a = (q - .36) / .08 * pi / 2; x = wt - r + cos(a) * r; z = zt - r + sin(a) * r; n = (cos(a), sin(a))
    else: u = (q - .44) / .06; x = (wt - r) * (1 - u); z = zt + 1.5 * (1 - (1 - u) ** 2); n = (0, 1)
    l = math.hypot(*n); return V(s * (x + n[0] / l * off), y, z + n[1] / l * off)


def body():
    red = G('rcr', RED); rdn = G('rcn1', RED, False); bk = T('rck', BK, .42, .45); gy = T('rcg', GY, .34, .4); ch = bpy.data.materials.get('rcc') or shiny('rcc', '#d8dade', .12); yl = T('rcy', YL, .28, .3); cr = T('rcw', CR, .32, .35); lab = bpy.data.materials.get('rcl') or label('rcl', 'rc.png', .34, aged=.05, rim=.1)
    with rec() as r:
        ys = [-192, -189, -184, -176, -168, -155, -140, -125, -110, -95, -80, -69, -58, -45, -30, -15, 0, 20, 40, 51, 60, 72, 84, 97, 110, 123, 136, 145, 152, 156, 158]; ts = [0, .12, .24, .34] + [.36 + .08 * i / 5 for i in range(6)] + [.46, .48, .5]; ts = ts + [1 - t for t in ts[::-1][1:]]
        # 스티커 자리(옆, 코)랑 나머지를 따로. 같은 껍데기라 이음새가 없음
        N = len(ts) - 1
        def strip(i0, i1, y0, y1, uv): sheet(lambda u, v: skin(y0 + (y1 - y0) * v, ts[i0] + (ts[i1] - ts[i0]) * u if i1 - i0 > 3 and i0 == 9 else ts[min(N, i0 + round(u * (i1 - i0)))]), i1 - i0, 40 if y1 - y0 > 200 else 16, red, uv=uv)
        o = loft([[skin(y, t) for t in ts] + [V(sec(y)[0] * k, y, sec(y)[2] - .01) for k in (-.6, -.2, .2, .6)] for y in ys], red, True, True); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(o.data); bm.free()
        l = o.data.uv_layers.new(name='lab'); S0, S1, H0 = Uv(0, 0, 1400, 350), Uv(0, 1730, 1400, 310), Uv(1420, 0, 440, 760)
        for p in o.data.polygons:      # 옆은 앞뒤 자리랑 높이로, 코 위는 너비랑 앞뒤 자리로 그림을 붙임. 안 붙는 데는 빈 자리를 가리킴
            n = p.normal; c = p.center / M_
            for li in p.loop_indices:
                q = o.data.vertices[o.data.loops[li].vertex_index].co / M_; uv = (.95, .05)
                if abs(n.x) > .55: u = (q.y + 166) / 318; v = (q.z + 54) / 79; uv = (S0(u, v) if n.x > 0 else S1(1 - u, v)) if -.01 < (c.y + 166) / 318 < 1.01 else uv
                elif n.z > .5 and c.y < -56: uv = H0(.5 + q.x / 62, (-q.y * -1 + 189) / 131)
                l.data[li].uv = (max(.001, min(.999, uv[0])), max(.001, min(.999, uv[1])))
        k = box((.0640, .0980, .060), V(0, 1, 26), bk, bev=.010, seg=3); cut(o, [k])
        box((.066, .100, .0012), V(0, 1, -5), bk, bev=0); [box((.0012, .100, .030), V(s * 33.2, 1, 8), bk, bev=0) for s in (-1, 1)]; [box((.066, .0012, .030), V(0, 1 + s * 50, 8), bk, bev=0) for s in (-1, 1)]
        # 밑판. 나사 구멍, 건전지 문, 스위치. 뒤집히면 다 보임
        box((.104, .300, .008), V(0, -6, -57), bk, bev=.002); box((.070, .050, .006), V(0, -172, -48), bk, (-.42, 0, 0), bev=.002); box((.076, .112, .003), V(0, 24, -62), T('rck2', '#232226', .5, .5), bev=.001); [box((.060, .003, .0015), V(0, -16 + i * 11, -63.6), bk, bev=.0005) for i in range(8)]; box((.018, .010, .003), V(0, 84, -62.5), yl, bev=.001)
        for x, y in ((-42, -140), (42, -140), (-44, -60), (44, -60), (-44, 110), (44, 110)): cyl(.0055, .003, V(x, y, -61.5), bk, n=14, bev=.0006); cyl(.0026, .0012, V(x, y, -63.2), ch, n=8, bev=.0003)
        box((.034, .018, .002), V(0, -62, -61.8), ch, bev=.0006); box((.008, .009, .006), V(5, -62, -64), T('rcr2', '#d8141c', .3, .3), bev=.0012); card(.082, .0426, V(0, -102, -61.3), lab, (pi / 2, 0, 0), (1120 / 2048, 1 - 1430 / 2048, 1640 / 2048, 1 - 1160 / 2048), nu=1, nv=1)
        # 옆 통. 바람 구멍이랑 스티커
        for s in (-1, 1):
            q = loft([rr(w, h, 7, 0, 0, .12) for w, h in ((18, 26), (26, 36), (28, 38), (28, 38), (24, 32))], bk, True, True); vs = q.data.vertices; n = len(vs) // 5
            for i, v in enumerate(vs): j = min(4, i // n); v.co = V(s * (62 + v.co.x / M_ * .6), (-44, -30, 10, 66, 80)[j], -36 + v.co.z / M_)
            bm = bmesh.new(); bm.from_mesh(q.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(q.data); bm.free()
            [box((.0016, .010, .018), V(s * 71.2, -24 + i * 8, -38), gy, (0, 0, s * .5), bev=.0005) for i in range(4)]; card(.060, .0138, V(s * 71.0, 38, -37), lab, (0, 0, s * pi / 2), (1120 / 2048, 1 - 1570 / 2048, 1640 / 2048, 1 - 1450 / 2048), nu=1, nv=1)
            tube([V(s * 50, -96, -54), V(s * 74, -74, -57), V(s * 80, -40, -57), V(s * 80, 60, -57), V(s * 72, 88, -56), V(s * 46, 104, -54)], .0034, gy, 8, 4)
        # 파이프 지붕. 쇠 빛깔 플라스틱
        for s in (-1, 1):
            tube([V(s * 31, -58, 23), V(s * 29, -36, 50), V(s * 27, -20, 76), V(s * 27, -12, 80), V(s * 27, 24, 82), V(s * 27, 36, 79), V(s * 29, 62, 52), V(s * 30, 90, 23)], .0042, gy, 9, 3); tube([V(s * 36, 46, 22), V(s * 28, 30, 80)], .0036, gy, 8); tube([V(s * 36, -44, 22), V(s * 33.6, 0, 48), V(s * 31.6, 38, 52)], .0032, gy, 8, 3)
            tube([V(s * 29, 60, 54), V(s * 24, 120, 20)], .0034, gy, 8)
            # 옆 그물. 까만 실을 엮은 것
            for i in range(6): a = -22 + i * 11; tube([V(s * (33 - .05 * a), a, 50), V(s * (36 - .02 * a), a - 2, 24)], .0009, bk, 4, cap=False)
            for i in range(3): z = 30 + i * 7; tube([V(s * (36 - (z - 24) * .11), -36 + i * 5, z), V(s * (36 - (z - 24) * .13), 40, z)], .0009, bk, 4, cap=False)
        [tube([V(-28, y, z), V(28, y, z)], .0038, gy, 8) for y, z in ((-18, 77.5), (34, 80), (61, 53))]
        box((.050, .046, .0030), V(0, 8, 84.0), rdn, (.012, 0, 0), bev=.0009); sheet(lambda u, v: V((.5 - u) * 42, 8 + (.5 - v) * 42, 85.9 + (.5 - v) * .5), 1, 1, lab, uv=Uv(1420, 780, 360, 360)).data.flip_normals()
        # 지붕 등 넷, 코 등 둘. 누런 알에 은빛 갓
        tube([V(-58, -24, 84), V(58, -24, 84)], .0034, bk, 8); ln = bpy.data.materials.get('rcn') or T('rcn', '#fff0a6', .10, .1)
        for x, y, z, R_, a in [(-43, -28, 92, 11.5, 0), (-14.4, -28, 92, 11.5, 0), (14.4, -28, 92, 11.5, 0), (43, -28, 92, 11.5, 0), (-18, -136, 15, 10, .1), (18, -136, 15, 10, .1)]:
            with rec() as q: lathe(Q([(0, -9), (R_ * .55, -8.6), (R_ * .9, -4), (R_, 0), (R_, 2.4), (R_ - 1.2, 2.8), (R_ - 1.4, .6), (R_ - 1.6, .6)]), (0, 0, 0), bk if z > 50 else yl, 22); lathe(Q([(R_ - 1.3, .8), (R_ * .6, 2.9), (0, 3.8)]), (0, 0, 0), ln, 22); lathe(Q([(R_ * .99, 2.2), (R_ * .99, 3.1), (R_ - 1.8, 3.1), (R_ - 1.8, 2.2)]), (0, 0, 0), ch, 22); [box((.0012, R_ * .0017, .0010), (0, 0, .0036), ch, bev=0) for _ in (0,)]; cyl(.0022, .012, V(0, -R_ + .5, -4), bk, (pi / 2, 0, 0), n=8)
            move(q.o, V(x, y, z), (pi / 2 + a, 0, 0))
        # 앞 범퍼, 코 밑 받침
        tube([V(-56, -174, -40), V(-68, -195, -36), V(-56, -208, -33), V(0, -212, -32), V(56, -208, -33), V(68, -195, -36), V(56, -174, -40)], .0048, bk, 9, 5); tube([V(-40, -196, -36), V(-30, -205, -14), V(0, -208, -10), V(30, -205, -14), V(40, -196, -36)], .0036, bk, 8, 5); [tube([V(s * 24, -150, -50), V(s * 34, -206, -33)], .0040, bk, 8) for s in (-1, 1)]; [tube([V(s * 56, -174, -40), V(s * 34, -146, -50)], .0036, bk, 8) for s in (-1, 1)]
        # 앞뒤 용수철 거는 판
        box((.104, .006, .022), V(0, -126, 12), bk, (-.12, 0, 0), bev=.002); box((.040, .006, .060), V(0, -126, -10), bk, bev=.002); box((.108, .007, .022), V(0, 124, 36), bk, (.10, 0, 0), bev=.002); box((.044, .007, .070), V(0, 126, 4), bk, bev=.002); [cyl(.0030, .010, V(s * 46, y, z), ch, (pi / 2, 0, 0), n=10) for s in (-1, 1) for y, z in ((-126, 15), (124, 39))]
        # 뒤 기어 통이랑 은빛 모터
        box((.050, .052, .040), V(0, 140, -42), bk, bev=.008, seg=3); cyl(.015, .034, V(0, 176, -40), ch, (pi / 2, 0, 0), n=26, bev=.002); cyl(.006, .006, V(0, 196, -40), bk, (pi / 2, 0, 0), n=14, bev=.001); [box((.0016, .010, .006), V(cos(a) * 15, 168, -40 + sin(a) * 15), bk, (0, -a, 0), bev=0) for a in [i * TAU / 6 for i in range(6)]]; tube([V(8, 190, -34), V(14, 196, -18), V(10, 170, -4), V(8, 150, 2)], .0014, T('rcr2', '#d8141c', .3, .3), 6, 4); tube([V(-8, 190, -34), V(-16, 194, -20), V(-12, 168, -4), V(-8, 150, 2)], .0014, bk, 6, 4)
        # 반짝이는 가짜 엔진. 나팔 여덟이랑 배기통 둘
        box((.036, .050, .016), V(0, 103, 30), ch, bev=.003); box((.018, .044, .014), V(0, 103, 42), bk, bev=.003)
        for s in (-1, 1):
            for i in range(4): move([lathe(Q([(2.6, 0), (2.6, 7), (3.4, 10), (5.2, 12.4), (4.6, 12.6), (2.2, 9), (2.0, 3), (0, 3)]), (0, 0, 0), ch, 14)], V(s * 9, 86 + i * 11.4, 40), (0, s * .5, 0))
            tube([V(s * 17, 92, 30), V(s * 30, 104, 24), V(s * 36, 130, 26), V(s * 40, 166, 40), V(s * 42, 196, 52)], .0052, ch, 12, 5); lathe(Q([(5.2, 0), (6.4, 4), (6.4, 12), (5.4, 12), (5.0, 2), (0, 2)]), V(s * 42, 194, 51), ch, 14, (-1.05, 0, 0))
        # 운전하는 사람. 하얀 헬멧에 까만 창
        su = T('rcs', '#f2c414', .5, .4); hm = G('rch', '#f4f2ea', False, .14); ball((.0165, .0185, .0180), V(0, 6, 45), hm, sub=4); ball((.0150, .0125, .0070), V(0, -2.2, 46), T('rcv', '#0d0d12', .06, .1), sub=3); box((.0045, .034, .004), V(0, 8, 62.5), rdn, bev=.001); box((.020, .010, .007), V(0, -6, 35.5), hm, (-.2, 0, 0), bev=.003)
        box((.044, .026, .034), V(0, 12, 13), su, (-.12, 0, 0), bev=.009, seg=3); [tube([V(s * 21, 10, 22), V(s * 27, -6, 12), V(s * 12, -26, 18)], .0062, su, 9, 4) for s in (-1, 1)]; [ball((.0060, .0065, .0060), V(s * 12, -27, 18.5), bk, sub=2) for s in (-1, 1)]; tube([V(cos(a) * 12, -30 - sin(a) * 3.5, 18 + sin(a) * 12) for a in [i * TAU / 20 for i in range(21)]], .0018, bk, 7); box((.062, .012, .016), V(0, -43, 14), bk, (.3, 0, 0), bev=.003); box((.052, .008, .050), V(0, 32, 22), bk, (-.18, 0, 0), bev=.006, seg=3); [box((.006, .003, .034), V(s * 9, -1.5, 15), T('rcr2', '#d8141c', .3, .3), (-.12, 0, 0), bev=.0008) for s in (-1, 1)]
        # 뒷날개
        a = .16; W = Matrix.Translation(V(0, 180, 90)) @ Matrix.Rotation(a, 4, 'X')
        with rec() as q:
            n = 10; f = lambda u, v, s: V((u - .5) * 184, (.5 - v) * 64, 3.2 * sin(pi * v) ** .7 * (.8 if s > 0 else -.15) + s * 1.1 + 5.5 * (1 - v) ** 3); e = sheet(lambda u, v: f(1 - u, v, 1), 12, n, lab, uv=Uv(0, 370, 1400, 480)); e.data.flip_normals() if sum(p.normal.z for p in e.data.polygons) < 0 else 0; e = sheet(lambda u, v: f(u, v, -1), 12, n, bk); e.data.flip_normals() if sum(p.normal.z for p in e.data.polygons) > 0 else 0
            for v in (0, 1): tube([f(0, v, 0), f(1, v, 0)], .0015, bk, 6)
            box((.182, .0022, .019), V(0, 32.5, 13), bk, (-.20, 0, 0), bev=.0008); e = sheet(lambda u, v: V((.5 - u) * 180, 33.9 + (v - .5) * 3.4, 13 + (v - .5) * 17.6), 1, 1, lab, uv=Uv(1120, 1600, 920, 110)); e.data.flip_normals() if e.data.polygons[0].normal.y < 0 else 0      # 뒤 끝 턱. 따라가며 보면 글씨가 이쪽을 봄
            [box((.0030, .078, .034), V(s * 93, 2, -2), rdn, bev=.0014) for s in (-1, 1)]
        for o in q.o: o.data.transform(W)
        [box((.0030, .022, .078), V(s * 27, 160, 50), bk, (-.50, 0, 0), bev=.001) for s in (-1, 1)]; cyl(.0050, .010, V(34, 98, 24), bk, n=12, bev=.001, r2=.003)
    return r


def tire(R_, W, rows, n, m, spike):
    """우툴두툴한 고무 바퀴. 축이 x, 바깥이 +x"""
    h = W / 2; kh = 6.5 if spike else 4.0; rt = R_ - kh; lathe(Q([(33, -h + 5), (34.5, -h + 1.5), (40, -h), (rt - 5, -h + 1.5), (rt - 1, -h + 6), (rt, -h + 12), (rt + .4, 0), (rt, h - 12), (rt - 1, h - 6), (rt - 5, h - 1.5), (40, h), (34.5, h - 1.5), (33, h - 5)]), (0, 0, 0), m, 48)
    for j in range(rows):
        z = (j - (rows - 1) / 2) * (W - 13) / max(1, rows - 1) if rows > 1 else 0; ed = abs(z) > W * .25
        for i in range(n):
            a = (i + (.5 if j % 2 else 0)) * TAU / n; r = rt - (1.5 if ed else .6); o = tick((.0095 if spike else .0120, .0105 if spike else .0075, (kh + 1.0) * M_), (0, 0, 0), m, tp=.62 if spike else .8)
            o.data.transform(Matrix.Translation(V(cos(a) * r, sin(a) * r, z)) @ Matrix.Rotation(a, 4, 'Z') @ Matrix.Rotation(pi / 2 + (-.0 if not ed else (-.34 if z > 0 else .34)), 4, 'Y') @ Matrix.Translation(V(0, 0, kh * .45)))
    for s in (-1, 1): [box((.0060, .0016, .0008), V(cos(a) * 41.5, sin(a) * 41.5, s * (h + .1)), m, (0, 0, a), bev=0) for a in [i * TAU / 24 for i in range(24)]]      # 옆구리 돋을새김


def wheel(name, R_, W, rows, n, spike, L):
    ru = T('rcb', '#1d1c1e', .80, .55); cr = T('rcw', CR, .32, .35); ch = bpy.data.materials.get('rcc') or shiny('rcc', '#d8dade', .12); bk = T('rck', BK, .42, .45); h = W / 2
    with rec() as r:
        tire(R_, W, rows, n, ru, spike)
        for s in (1, -1): lathe(Q([(34.4, h - 1.0), (34.4, h - 3.5), (32.2, h - 4.6), (31.2, h - 11), (30.6, h - 16)]), (0, 0, 0), cr, 40, (0 if s > 0 else pi, 0, 0))
        # 안으로 들어간 바퀴 판. 구멍 여섯
        U = Matrix.Rotation(pi, 4, 'Z') @ Matrix.Rotation(-pi / 2, 4, 'X'); ext([circ(30.9, n=40)] + [circ(6.2, cos(a) * 20.5, sin(a) * 20.5, 14) for a in [i * TAU / 6 for i in range(6)]], -(h - 12), 4.0, cr, .5, 1, M=U, solid=True); lathe(Q([(13.5, h - 12.2), (12.2, h - 8.6), (7.5, h - 7.4), (7.0, h - 7.0), (0, h - 7.0)]), (0, 0, 0), cr, 26); cyl(.0046, .007, V(0, 0, h - 4.5), ch, n=6, bev=.0008); cyl(.0026, .010, V(0, 0, h - 3.2), ch, n=12, bev=.0006); [box((.011, .0026, .0022), V(cos(a) * 20.5, sin(a) * 20.5, h - 11.2), cr, (0, 0, a), bev=.0006) for a in [(i + .5) * TAU / 6 for i in range(6)]]
        cyl(.0120, .016, V(0, 0, -h + 14), bk, n=18, bev=.001); lathe(Q([(30.4, h - 17), (0, h - 17)]), (0, 0, 0), bk, 24)
    move(r.o, rot=(0, pi / 2, 0)); part(name, r.o, (0, 0, 0), L)


def spring(name, L_, R_, n, L):
    """용수철이랑 그 속 기둥. 위 끝이 원점이고 아래로 내려감"""
    yl = T('rcy', YL, .28, .3); ch = bpy.data.materials.get('rcc') or shiny('rcc', '#d8dade', .12); rd = T('rcr2', '#d8141c', .3, .3); bk = T('rck', BK, .42, .45)
    with rec() as r:
        tube([V(cos(a) * R_, sin(a) * R_, -7 - (L_ - 15) * a / (TAU * n)) for a in [TAU * n * i / (n * 11) for i in range(n * 11 + 1)]], .0016, yl, 6); cyl(R_ * .62 * M_, L_ * .55 * M_, V(0, 0, -4 - L_ * .27), bk, n=14, bev=.0008); cyl(.0022, L_ * .5 * M_, V(0, 0, -L_ * .74), ch, n=10, bev=.0003); cyl((R_ + 1.6) * M_, .0030, V(0, 0, -5.5), rd, n=18, bev=.0006); cyl((R_ + 1.6) * M_, .0030, V(0, 0, -L_ + 7), rd, n=18, bev=.0006); cyl(.0042, .007, V(0, 0, 0), bk, (pi / 2, 0, 0), n=12, bev=.0008); cyl(.0042, .007, V(0, 0, -L_), bk, (pi / 2, 0, 0), n=12, bev=.0008)
    part(name, r.o, (0, 0, 0), L)


def arm(name, back, L):
    """바퀴를 잡은 팔. 안쪽 끝이 원점, 바퀴는 +x 쪽"""
    bk = T('rck', BK, .42, .45); ch = bpy.data.materials.get('rcc') or shiny('rcc', '#d8dade', .12); w = 66
    with rec() as r:
        for s in (-1, 1): tube([V(0, s * (22 if back else 18), 0), V(w * .6, s * 11, -1), V(w, s * 7, -2)], lambda t: .0048 - .0008 * t, bk, 8, 3)
        box((.026, .022, .005), V(w * .62, 0, -1), bk, bev=.0016); box((.012, .024, .026), V(w + 2, 0, 1), bk, bev=.003); cyl(.0050, .030, V(w + 10, 0, 1), ch, (0, pi / 2, 0), n=12); tube([V(-10, 0, 5), V(w, 0, 2)], .0030, ch, 8) if back else tube([V(-8, 12, 8), V(w + 2, 14, 6)], .0020, ch, 7); [cyl(.0060, .008, V(0, s * (22 if back else 18), 0), bk, (pi / 2, 0, 0), n=12, bev=.001) for s in (-1, 1)]; cyl(.0032, .012, V(w * .62, -6 if back else 0, 4), ch, (pi / 2, 0, 0), n=10, bev=.0005)
    part(name, r.o, (0, 0, 0), L)


def remote(L):
    bk = T('rjk', '#201f23', .48, .45); ch = bpy.data.materials.get('rcc') or shiny('rcc', '#d8dade', .12); rd = T('rcr2', '#d8141c', .3, .3); lab = bpy.data.materials.get('rcl') or label('rcl', 'rc.png', .34, aged=.05, rim=.1); gy = T('rcg', GY, .34, .4); dk = T('rjd', '#0c0b0e', .7, .3)
    with rec() as r:
        # 몸통. 손 닿는 옆구리가 둥글고 밑이 좁음
        q = loft([rr(w, d, c, 0) for w, d, c in ((150, 108, 22), (168, 126, 24), (180, 138, 25), (182, 140, 25), (180, 138, 24), (174, 133, 21))], bk, True, True); n = len(q.data.vertices) // 6
        for i, v in enumerate(q.data.vertices): x, z = v.co.x, v.co.z; v.co = Vector((x, z, (-24, -21, -8, 10, 19, 22)[i // n] * M_))
        bm = bmesh.new(); bm.from_mesh(q.data); bmesh.ops.recalc_face_normals(bm, faces=bm.faces); bm.to_mesh(q.data); bm.free(); soft(q, 50)
        box((.169, .128, .0014), V(0, 0, 22.4), gy, bev=.0005); e = sheet(lambda u, v: V((.5 - u) * 165, (.5 - v) * 126, 23.3), 1, 1, lab, uv=Uv(0, 870, 1100, 846)); e.data.flip_normals() if e.data.polygons[0].normal.z < 0 else 0
        for s in (-1, 1):      # 막대 구멍. 네모 틀 안에 까만 고무 주름
            x = s * 48; [box((.050 if k < 2 else .0035, .0035 if k < 2 else .050, .0040), V(x + (0, 0, 23.2, -23.2)[k], -1.2 + (23.2, -23.2, 0, 0)[k], 24.4), bk, bev=.0010) for k in range(4)]; [lathe(Q([(17 - k * 3.6, 23.4 + k * 1.1), (15.2 - k * 3.6, 25.3 + k * 1.1), (13.4 - k * 3.6, 24.5 + k * 1.1)]), V(x, -1.2, 0), dk, 24) for k in range(4)]
            [box((.0050, .003, .030), V(s * 90.6, -34 + i * 7, -2), dk, (0, s * .04, 0), bev=.001) for i in range(11)]
        cyl(.0052, .003, V(0, -15, 24), ch, n=18, bev=.0006); ball(.0040, V(0, -15, 25), rd, sub=3); box((.034, .0105, .0016), V(0, 12.6, 23.8), ch, bev=.0005); box((.018, .006, .002), V(0, 12.6, 24.4), dk, bev=.0004); box((.007, .008, .006), V(4, 12.6, 26.5), bk, bev=.0012)
        cyl(.0080, .012, V(0, -66, 16), bk, (.5, 0, 0), n=16, bev=.0016); box((.080, .062, .002), V(0, 8, -24.6), T('rck2', '#232226', .5, .5), bev=.0006); [box((.040, .002, .0012), V(0, 22 + i * 4, -25.8), bk, bev=.0003) for i in range(4)]; [cyl(.0026, .0015, V(x, y, -24.3), ch, n=8, bev=.0003) for x in (-62, 62) for y in (-42, 42)]
        tube([V(-58, -69, 6), V(-58, -84, 6), V(58, -84, 6), V(58, -69, 6)], .0034, ch, 9, 4)      # 앞에 달린 은빛 손잡이
    part('rjg', r.o, (0, 0, 0), L['rjg'])
    with rec() as r: cyl(.0026, .022, V(0, 0, 11), ch, n=12, bev=.0005); lathe(Q([(3, 19), (7.5, 21), (8.4, 22.6), (8.4, 24.6), (7.4, 26), (5, 26.6), (0, 26.0)]), (0, 0, 0), bk, 22); [box((.0014, .0030, .0032), V(cos(a) * 8.3, sin(a) * 8.3, 23.6), bk, (0, 0, a + pi / 2), bev=0) for a in [i * TAU / 16 for i in range(16)]]; ball(.0056, V(0, 0, 0), dk, sub=2)
    part('rjm', r.o, (0, 0, 0), L['rjm'])
    with rec() as r:       # 안테나. 일곱 마디. 길이 1로 만들고 유니티에서 늘임
        for i in range(7): lathe([(q * M_, z / 1000 * 100) for q, z in ((3.3 - i * .36, i * 1.28), (3.3 - i * .36, i * 1.28 + 1.24), (2.7 - i * .36, i * 1.28 + 1.28))], (0, 0, 0), ch, 10)
        ball((.0022, .0022, .0040), (0, 0, .898), ch, sub=2)
    part('rja', r.o, (0, 0, 0), L['rja'])


LIFT = dict(rcb=(0, 0, 0), rwf=(.6, -.2, 0), rwr=(.6, .2, 0), rcs0=(.9, -.2, 0), rcs1=(.9, .2, 0), rca0=(1.2, -.2, 0), rca1=(1.2, .2, 0), rcq=(1.5, 0, 0), rjg=(-.6, 0, 0), rjm=(-.9, 0, 0), rja=(-1.2, 0, 0))
def rcx():
    L = LIFT; part('rcb', body().o, (0, 0, 0), L['rcb']); wheel('rwf', 57.5, 52, 3, 22, False, L['rwf']); wheel('rwr', 57.5, 64, 4, 20, True, L['rwr']); spring('rcs0', 60, 7.6, 8, L['rcs0']); spring('rcs1', 78, 8.8, 9, L['rcs1']); arm('rca0', False, L['rca0']); arm('rca1', True, L['rca1'])
    with rec() as r:
        tube([(0, 0, .260 * i / 12) for i in range(13)], lambda t: .0011 - .0004 * t, T('rck', BK, .42, .45), 6); ball(.0026, (0, 0, .2605), T('rcr2', '#d8141c', .3, .3), sub=2)
        for s in (-1, 1): e = sheet(lambda u, v: (.0005 * s + .0022 * sin(u * 7) * u, .001 + .056 * u, .255 - .036 * (.5 + (v - .5) * (1 - u))), 8, 3, T('rcf', '#ff7a12', .55, .2)); e.data.flip_normals() if (sum(p.normal.x for p in e.data.polygons) > 0) != (s > 0) else 0
    part('rcq', r.o, (0, 0, 0), L['rcq']); remote(L)


def look(obs, path):
    of = {n: [q for q in obs if q.vertex_groups.get('part_' + n)] for n in PARTS}; d = path[:-4]; only = os.environ.get('ONLY', '')
    def at(n, p, rot=(0, 0, 0), k=(1, 1, 1), new=False):
        l = of[n]
        if new: l = [q.copy() for q in l]; [bpy.context.collection.objects.link(q) for q in l]
        for q in l: q.matrix_world = Matrix.Translation(Vector(p) * M_) @ Euler(rot).to_matrix().to_4x4() @ Matrix.Diagonal((*k, 1)) @ Matrix.Translation(-PARTS[n][1])
        return l
    car = at('rcb', (0, 0, 0)) + at('rcq', (34, 98, 27))
    for s in (1, -1):
        f = (0, 0, 0 if s > 0 else pi); nw = s < 0
        for n, y in (('rwf', -130), ('rwr', 130)): car += at(n, (s * 115, y, -47.5), f, new=nw)
        for n, y, x, z, x1, y1, z1 in (('rcs0', -131, 46, 15, 76, -130, -43), ('rcs1', 130, 46, 39, 74, 130, -42)): v = Vector((s * (x1 - x), y1 - y, z1 - z)); car += at(n, (s * x, y, z), Vector((0, 0, -1)).rotation_difference(v).to_euler(), (1, 1, v.length / (60 if n == 'rcs0' else 78)), new=nw)
        for n, y in (('rca0', -130), ('rca1', 130)): car += at(n, (s * 34, y, -46), f, new=nw)
    rem = at('rjg', (0, 0, 0)) + at('rjm', (48, -1, 23), (.35, 0, 0)) + at('rjm', (-48, -1, 23), (0, -.35, 0), new=True) + at('rja', (0, -68, 18), (.5, 0, 0))
    fl = obj('g', [(-3, -3, 0), (3, -3, 0), (3, 3, 0), (-3, 3, 0)], [(0, 1, 2, 3)], concrete('gc', '#b9b0a0', '#8f8678'))
    def shot(k, cam, lk, fov, res=(1300, 900), what=car, z=GROUND):
        if only and k not in only.split(','): return
        for q in car + rem: q.hide_render = q not in what
        fl.location = (0, 0, z * M_); preview('%s_%s.png' % (d, k), tuple(Vector(cam) * M_), tuple(Vector(lk) * M_), fov, res, 48, power=2.6)
    shot('front', (430, -560, 260), (0, -5, -20), 34); shot('back', (-330, 720, 300), (0, 10, -10), 32); shot('side', (900, 0, 40), (0, 0, -5), 30); shot('near', (210, -330, 130), (0, -60, 0), 40); shot('top', (0, 60, 900), (0, 5, 0), 30, (900, 1200)); shot('belly', (200, -420, -420), (0, 0, -50), 40, z=-3000)
    shot('chase', (0, 1150, 395), (0, 0, 60), 40); shot('rem', (80, 300, 300), (0, -20, 0), 40, what=rem, z=-25)


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    for n in PARTS: q = [o for o in obs if o.vertex_groups.get('part_' + n)]; c = [v.co - PARTS[n][1] for o in q for v in o.data.vertices]; print('[rc]', n, 'tris', sum(len(p.vertices) - 2 for o in q for p in o.data.polygons), 'min', [round(min(v[i] for v in c) * 1000, 1) for i in range(3)], 'max', [round(max(v[i] for v in c) * 1000, 1) for i in range(3)])
    if prev: [soft(o, 42) for o in obs]; look(obs, A[-1])
    else: o = join(what, obs); soft(o, 42); bake(o, what, 2048, 14, floor=False); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
