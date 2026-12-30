# 비 오는 날 우리 집. jipox 현관에 쌓이는 신발, 우산, 두꺼비집 / jipoh 현관문 밖 계단참(구멍으로 내다볼 때도 이걸 봄) / jipou 편 우산
# 미리 보기: PV=폴더 ./run.sh jipo.py jipox jipoh   뽑기: ./run.sh jipo.py jipox jipoh   jipoh 자리는 jip.py랑 같은 좌표
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from chu import *
import bmesh
from danji import txt
R = random.Random(26)


def sm(x, a, b): t = max(0, min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t)
def slab(pts, z0, z1, m, name='sole'):
    n = len(pts); v = [(x, y, z0) for x, y in pts] + [(x, y, z1) for x, y in pts]; return obj(name, v, [(i, (i + 1) % n, n + (i + 1) % n, n + i) for i in range(n)] + [tuple(range(n - 1, -1, -1)), tuple(range(n, 2 * n))], m)
def wide(t, B): return B / 2 * max(0, 1 - abs(2 * t - 1) ** 3.2) ** (1 / 2.2) * (.80 + .20 * sm(t, .25, .70))
def ez(u): return .5 - .5 * cos(pi * u)
def rim(L, B, e=0, n=44): a = [ez(i / n) for i in range(n + 1)]; return [(wide(t, B) + e, L / 2 - t * L + (e if t == 0 else -e if t == 1 else 0)) for t in a] + [(-wide(t, B) - e, L / 2 - t * L) for t in a[-2:0:-1]]


def weld(os_, thick):
    o = join(os_[0].name, os_); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=.0006); bmesh.ops.dissolve_degenerate(bm, edges=bm.edges, dist=1e-5); bmesh.ops.recalc_face_normals(bm, faces=bm.faces)
    # 뒤집혔으면 바깥으로
    top = max(bm.faces, key=lambda f: f.calc_center_median().z * 0 + f.normal.z * f.calc_area()); up_ = sum(f.normal.z * f.calc_area() for f in bm.faces)
    if up_ < 0: bmesh.ops.reverse_faces(bm, faces=bm.faces)
    bm.to_mesh(o.data); bm.free(); o.data.update(); m = o.modifiers.new('t', 'SOLIDIFY'); m.thickness = thick; m.offset = -1; bpy.context.view_layer.objects.active = o; o.select_set(True); bpy.ops.object.modifier_apply(modifier='t'); o.select_set(False); return o


def snk(L, c1, c2, c3, lace='#f4f0e6', cap=True):
    """운동화 한 짝. 뒤꿈치가 +y, 코가 -y"""
    B = L * .385; m1, m2, m3, ml, md = col('sk' + c1, c1, .72, .5), col('sk' + c2, c2, .55, .6), col('sk' + c3, c3, .6, .4), col('sk' + lace, lace, .8, .4), col('skd', '#4a443e', .9, .2)
    H = [(0, .305), (.06, .30), (.22, .235), (.40, .250), (.55, .345), (.72, .250), (.88, .170), (.97, .110), (1, .05)]
    def h(t):
        for (a, p), (b, q) in zip(H, H[1:]):
            if t <= b: return L * (p + (q - p) * sm(t, a, b))
        return L * H[-1][1]
    def g(t): return wide(t, B) * .74 * math.sin(pi * min(1, max(0, (t - .035) / .53))) ** .45 if .035 < t < .565 else 0
    z0 = .016
    def up(t, v, s, e=0):
        w = max(.0004, wide(t, B)); k = (g(t) / w) ** (1 / .8); f = math.acos(min(1, k)) * v; return V((s * (w + e) * max(0, cos(f)) ** .8, L / 2 - t * L - (e if t > .97 else 0), z0 + (h(t) - z0) * max(0, sin(f)) ** .9 + e * sin(f)))
    weld([sheet(lambda u, v, s=s: up(ez(u), v, s), 52, 12, m1) for s in (-1, 1)], .0032)
    slab(rim(L, B, .0035), 0, z0 + .003, m2); slab(rim(L, B, .0046), .006, .009, m3); slab(rim(L * .94, B * .88), z0 + .0032, z0 + .0040, md)
    if cap: weld([sheet(lambda u, v, s=s: up(.80 + .20 * sin(u * pi / 2), v, s, .0020), 14, 12, m2) for s in (-1, 1)], .0016)
    # 혀, 끈
    sheet(lambda u, v: V(((u - .5) * .030 * (1 + .2 * v), L / 2 - (.60 - .13 * v) * L, h(.60) - .001 + .017 * v)), 8, 6, m3, .0022)
    for i, t in enumerate((.60, .675, .75)): tube([up(t + .02, .62, -1, .0024), up(t, .86, -1, .0040), up(t, .86, 1, .0040), up(t + .02, .62, 1, .0024)], .0019, ml, 6, 4)
    q = up(.60, 1, 1, .006); [tube([q, q + V((s * .012, .004, .004)), q + V((s * .019, -.003, -.004)), q + V((s * .006, -.004, -.001))], .0016, ml, 6, 4) for s in (-1, 1)]
    for s in (-1, 1): sheet(lambda u, v, s=s: up(.26 + .16 * u + .10 * v, .16 + .50 * v, s, .0016), 8, 6, m3, .001)


def slip(L, c1, c2):
    """줄 두 개 있는 고무 슬리퍼"""
    B = L * .40; m1, m2 = col('sl' + c1, c1, .5, .5), col('sl' + c2, c2, .5, .4); slab(rim(L, B), 0, .020, m1); slab(rim(L * .93, B * .90), .020, .0215, col('sli', '#26282e', .8, .3))
    def bd(u, v, e=0): t = .50 + .30 * v; w = wide(t, B) + .002; a = u * pi; return V((-cos(a) * w, L / 2 - t * L, .010 + sin(a) ** .7 * (.050 - .012 * v) + e))
    sheet(bd, 26, 8, m1, .0040); [sheet(lambda u, v, q=q: bd(.06 + .88 * u, q + .13 * v, .0026), 26, 3, m2, .001) for q in (.26, .56)]


def boot(L, c1, c2):
    """장화"""
    B = L * .40; m1, m2 = col('bt' + c1, c1, .18, .5), col('bt' + c2, c2, .5, .5); slab(rim(L, B, .004), 0, .013, m2); H = L * .92
    def sh(u, v):
        a = u * TAU; k = sm(v, .22, .52); t = .5 - .5 * cos(a); f = V((sin(a) * B * .5, 0, 0)); w = wide(t, B); foot = V((math.copysign(w, sin(a)) if abs(sin(a)) > 1e-3 else 0, L / 2 - t * L, .010 + v * L * .62)); r = L * (.205 + .020 * v); leg = V((sin(a) * r, L * .245 + cos(a) * r * 1.02, .010 + v * H)); p = foot.lerp(leg, k); return V((p.x, p.y, .010 + v * H)) if k > 0 else foot
    # 발등은 둥근 덩이로 따로
    ball((B * .485, L * .47, L * .255), (0, -L * .02, .012), m1, sub=4, f=lambda q: V((q.x * (1 - .16 * sm(q.y, 0, L * .4)), q.y, max(0, q.z) * (1 - .30 * sm(-q.y, L * .1, L * .46)))))
    lathe([(L * .180, .012), (L * .205, L * .20), (L * .200, L * .50), (L * .218, H), (L * .224, H + .004), (L * .216, H + .006), (L * .204, H), (L * .186, L * .50), (L * .186, L * .22), (0, L * .16)], (0, L * .235, 0), m1, 36); lathe([(L * .222, H - .010), (L * .229, H - .009), (L * .229, H + .003), (L * .222, H + .006)], (0, L * .235, 0), m2, 36); box((.018, .006, .030), (0, L * .235 + L * .222, H * .55), m2, bev=.002)


def usan(c, c2):
    """접은 우산. 꼭지가 아래(-z), 손잡이가 위"""
    m, st, hd = col('us' + c, c, .45, .4), steel('ust', '#c2c5c6', .3, 3), col('us' + c2, c2, .35, .4); lathe([(0, 0), (.0035, .002), (.0045, .045), (.006, .055)], (0, 0, 0), st, 12)
    def f(u, v): a = u * TAU; r = (.008 + .030 * math.sin(min(1, v * 1.12) * pi * .62) ** .8) * (1 + .22 * sin(a * 8 + v * 1.6)); return V((cos(a) * r, sin(a) * r, .050 + v * .48))
    sheet(f, 96, 20, m); ring(.030, .0045, m, .40, n=40, k=6); cyl(.0048, .16, (0, 0, .61), st, n=12); tube([(0, 0, .66), (0, 0, .76), (.010, 0, .795), (.034, 0, .805), (.052, 0, .785), (.054, 0, .760)], .0095, hd, 12, 5)


def jipox():
    with P('sn0', 0): snk(.192, '#c93a31', '#f1ece0', '#f4d24a')
    with P('sn1', .16): snk(.198, '#f0ece2', '#e4ded2', '#3f6fb4')
    with P('sn2', .32): snk(.178, '#ee9fb4', '#fbf2ee', '#d85a80')
    with P('sn3', .48): snk(.206, '#2c3a5c', '#e9e3d6', '#8a94a8')
    with P('sn4', .64): boot(.196, '#f5c623', '#c98a1c')
    with P('sn5', .80): slip(.200, '#2b4f9c', '#f3f0e8')
    with P('sn6', .96): snk(.200, '#6a8f55', '#efe8d8', '#e8dcae')
    with P('us0', 1.14): usan('#4a86c8', '#2a4f86')
    with P('us1', 1.26): usan('#d9574a', '#e8e0cc')
    # 두꺼비집. 가운데가 원점, 뒤가 +y. 뚜껑은 왼쪽 경첩, 큰 손잡이는 따로
    bx, inn, bk, wh, rd, gr = metal('dkb', '#d6d2c2', .5, .35, 9, .4, .4), col('dki', '#3b3f45', .6, .3), col('dkk', '#1f2126', .35, .2), col('dkw', '#e9e6da', .45, .4), col('dkr', '#d0392e', .35, .2), col('dkg', '#8b9196', .5, .3)
    with P('dukk', 1.62, 0, .14):
        box((.300, .012, .220), (0, .034, 0), bx, bev=.002); [box((.008, .070, .220), (s * .146, 0, 0), bx, bev=.002) for s in (-1, 1)]; [box((.300, .070, .008), (0, 0, s * .106), bx, bev=.002) for s in (-1, 1)]; box((.284, .006, .204), (0, .004, 0), inn, bev=0); box((.250, .010, .030), (0, .000, .078), wh, bev=.002)
        txt('올림', .013, (-.085, -.0058, .078), bk, (pi / 2, 0, 0), .0004); txt('거실', .010, (.005, -.0058, .078), bk, (pi / 2, 0, 0), .0004); txt('부엌', .010, (.042, -.0058, .078), bk, (pi / 2, 0, 0), .0004); txt('방', .010, (.079, -.0058, .078), bk, (pi / 2, 0, 0), .0004)
        box((.078, .040, .120), (-.085, -.012, .000), wh, bev=.004); box((.030, .006, .060), (-.085, -.032, .004), bk, bev=.002); cyl(.0055, .006, (-.062, -.034, -.044), rd, (pi / 2, 0, 0), n=16)
        for i in range(3): x = .005 + i * .037; box((.032, .038, .110), (x, -.010, .000), wh, bev=.003); box((.016, .005, .044), (x, -.029, .002), bk, bev=.001); box((.011, .018, .016), (x, -.036, .014), bk, (.5, 0, 0), bev=.002)
        [tube([(x, -.004, -.058), (x + .004, -.010, -.080), (x - .003, -.004, -.102)], .0032, m, 6, 4) for x, m in ((-.105, rd), (-.066, bk), (.006, bk), (.042, rd), (.078, bk))]
    with P('dukl', 1.90, 0, .14): box((.026, .042, .018), (0, -.022, 0), bk, bev=.004, seg=3); box((.022, .006, .003), (0, -.044, .004), wh, bev=0)
    with P('dukd', 2.16, 0, .14): box((.300, .005, .220), (.150, 0, 0), bx, bev=.002); box((.270, .003, .190), (.150, -.003, 0), bx, bev=.002); box((.018, .012, .030), (.282, -.008, 0), gr, bev=.003); box((.100, .0012, .034), (.150, -.0052, .050), wh, bev=0); txt('두꺼비집', .019, (.150, -.0062, .050), bk, (pi / 2, 0, 0), .0004)


def jipoh():
    """계단참. 우리 문이 y=4.47, 맞은편 302호가 y=6.80. 계단은 +x 쪽"""
    X = 1.57; Y0, Y1 = 4.53, 6.80; x0, x1 = .30, 2.62; wl = plaster('hwl', '#d9d3c2', '#6f9b8c', 1.12, .55, 3, 2.6); fl = concrete('hfl', '#9a958b', '#7d776c', 4, .7); dm = metal('hdr', '#7f9a94', .5, .42, 5, .6, .5); fr = concrete('hfr', '#8f8d86', '#74726b', 6, .5); st, bk, wh, bl = steel('hst', '#a9adad', .5, 3), col('hbk', '#22252b', .4, .3), col('hwh', '#eeeade', .55, .4), col('hbl', '#2f5fa8', .45, .3); rl = col('hrl', '#8c4b32', .4, .7); H = 2.44
    box((x1 - x0 + .3, Y1 - Y0 + .4, .10), ((x0 + x1) / 2, (Y0 + Y1) / 2, -.13), fl, bev=0); box((3.4, .16, H + .2), (X + .6, Y1 + .08, H / 2 - .08), wl, bev=0) if False else None
    # 벽. 맞은편은 문 자리만 뚫음
    def W(a, b, c, d, z0=-.08, z1=H): box((b - a, d - c, z1 - z0), ((a + b) / 2, (c + d) / 2, (z0 + z1) / 2), wl, bev=0)
    W(x0 - .14, x0, Y0 - .1, Y1 + .2); W(x0 - .14, X - .47, Y1, Y1 + .14); W(X + .47, 6.0, Y1, Y1 + .14); W(X - .47, X + .47, Y1, Y1 + .14, 2.06); W(x0 - .14, 1.10, Y0 - .02, Y0 + .02); W(2.04, 6.0, Y0 - .02, Y0 + .02); W(1.10, 2.04, Y0 - .02, Y0 + .02, 2.08)
    box((6.4, Y1 - Y0 + .5, .08), (3.0, (Y0 + Y1) / 2, H + .04), col('hce', '#cfcabb', .9, .5), bev=0)
    # 302호
    box((.92, .05, 2.16), (X, Y1 + .05, 1.00), dm, bev=.008); [box((.06, .16, 2.14), (X + s * .48, Y1 + .02, .99), fr, bev=.006) for s in (-1, 1)]; box((1.02, .16, .06), (X, Y1 + .02, 2.08), fr, bev=.006); ball(.032, (X - .33, Y1 - .02, .96), st); cyl(.030, .012, (X - .33, Y1 + .020, .96), st, (pi / 2, 0, 0)); box((.055, .018, .10), (X - .33, Y1 + .018, 1.12), st, bev=.004); cyl(.012, .012, (X, Y1 + .02, 1.42), st, (pi / 2, 0, 0), n=16)
    box((.17, .012, .085), (X, Y1 + .02, 1.62), bl, bev=.004); txt('302', .062, (X, Y1 + .0125, 1.62), wh, (pi / 2, 0, 0), .001); box((.26, .012, .06), (X, Y1 + .02, .40), st, bev=.003)
    for i, (dx, z, w, h, c, s) in enumerate(((.27, 1.30, .10, .055, '#e0b23a', '열쇠'), (.25, 1.22, .09, .050, '#d8503c', '용달'), (-.12, .62, .10, .060, '#e8e2d0', '우유'), (.10, .24, .11, .060, '#4f9a62', '하수구'))): box((w, .002, h), (X + dx, Y1 + .0235, z), col('hs%d' % i, c, .5, .5), (0, .05 * (-1) ** i, 0), bev=0); txt(s, h * .62, (X + dx, Y1 + .0215, z), wh if i != 2 else bk, (pi / 2, .05 * (-1) ** i, 0), .0004)
    # 우유 주머니, 초인종, 재떨이 깡통, 세워 둔 자전거 대신 화분
    pk = col('hpk', '#e9e4d4', .8, .6); box((.15, .075, .21), (X + .62, Y1 - .045, 1.02), pk, bev=.018, seg=3); txt('우유', .055, (X + .62, Y1 - .084, 1.03), bl, (pi / 2, 0, 0), .0008); box((.055, .020, .085), (X - .62, Y1 - .008, 1.28), wh, bev=.004); cyl(.014, .010, (X - .62, Y1 - .020, 1.29), bk, (pi / 2, 0, 0), n=16)
    lathe([(0, 0), (.085, 0), (.105, .17), (.115, .18), (.108, .18), (.10, .165), (0, .16)], (.52, 6.52, -.08), col('hpt', '#a2583a', .8, .7), 28); [tube([(.52, 6.52, .08), (.52 + cos(a) * .07, 6.52 + sin(a) * .07, .30 + .06 * (i % 3)), (.52 + cos(a) * .17, 6.52 + sin(a) * .17, .34 + .05 * (i % 2))], lambda t: .010 * (1 - t * .8), col('hlf', '#4f7f3a', .6, .4), 6, 4) for i, a in enumerate([k * TAU / 7 for k in range(7)])]
    # 계단. 먼 쪽이 올라가고 가까운 쪽이 내려감
    for i in range(9): box((.30, 1.02, .175), (x1 + .13 + i * .27, 6.26, -.08 + .0875 + i * .172), fl, bev=.006); box((.034, 1.00, .010), (x1 + .13 + i * .27 - .13, 6.26, .098 + i * .172), bk, bev=.002)
    for i in range(6): box((.30, 1.02, .175), (x1 + .13 + i * .27, 5.08, -.255 - .0875 - i * .172), fl, bev=.006)
    rail = [(x1 + .02, 5.68, .84), (x1 + .13 + 8 * .27, 5.68, .84 + 8 * .172)]; tube(rail, .026, rl, 12); tube([(x1 + .02, 5.60, .84), (x1 + 1.5, 5.60, -.10)], .026, rl, 12); [cyl(.011, .92, (x1 + .04 + i * .20, 5.68, .38 + i * .1274), st, n=10) for i in range(11)]; cyl(.028, .98, (x1 + .02, 5.64, .39), rl, n=16)
    box((3.2, Y1 - Y0 + .5, .10), (4.0, (Y0 + Y1) / 2, -1.40), fl, bev=0)
    # 층계참 창으로 드는 빛
    W(5.02, 5.16, Y0, Y1, -1.2, 1.62); W(5.02, 5.16, Y0, Y1, 2.36); W(5.02, 5.16, Y0, Y0 + .5, 1.6, 2.4); W(5.02, 5.16, Y1 - .5, Y1, 1.6, 2.4); box((.02, 1.4, .80), (5.12, (Y0 + Y1) / 2, 1.99), glow('hgl', '#b9c6d2'), bev=0); [box((.05, .035, .80), (5.06, (Y0 + Y1) / 2 + s * .63, 1.99), wh, bev=.004) for s in (-1, 0, 1)]
    cyl(.10, .05, (X, 5.62, H - .02), wh, n=30); ball((.085, .085, .045), (X, 5.62, H - .05), glow('hlb', '#ffe7b8'), sub=3)


def jipou():
    """편 우산. 원점이 쥔 손, 위가 +z. 살 여덟 개, 살 사이는 조금 처짐"""
    R0, H0, Z = .475, .150, .640; m, m2, st, hd = col('usp', '#7c2f42', .55, .5), col('usp2', '#e6dccb', .55, .5), steel('ust', '#c2c5c6', .3, 3), col('usg', '#3a2620', .4, .4); N = 8
    def top(a, v, d=0):
        s = abs(math.sin(a * N / 2)); r = R0 * v * (1 - .085 * s * v ** 2); z = H0 * (1 - v ** 1.9) - .020 * s * v ** 1.5 * (1 - .4 * v); return V((cos(a) * r, sin(a) * r, Z + z - d))
    with P('us2', 0):
        def skin(v0, v1, d, mm, flip): sheet((lambda u, v: top((1 - u if flip else u) * TAU, v0 + (v1 - v0) * v, d)), 128, 14, mm)
        skin(.02, .80, 0, m, False); skin(.80, .88, 0, m2, False); skin(.88, 1, 0, m, False); skin(.02, .80, .0022, m, True); skin(.80, .88, .0022, m2, True); skin(.88, 1, .0022, m, True)
        for i in range(N):
            a = i * TAU / N; tube([top(a, v, .006) for v in (.03, .25, .5, .75, .97)], .0018, st, 6, 4); ball((.0042, .0042, .0042), top(a, 1.005, .003), st, sub=2); tube([(cos(a) * .012, sin(a) * .012, Z - .115), tuple(top(a, .50, .008))], .0015, st, 6)
        cyl(.0052, Z + H0 - .02, (0, 0, (Z + H0 - .02) / 2 + .03), st, n=14); lathe([(0, 0), (.011, 0), (.012, .026), (.008, .030), (0, .030)], (0, 0, Z - .130), st, 14); lathe([(0, 0), (.010, 0), (.007, .010), (.0045, .016), (.0035, .046), (0, .048)], (0, 0, Z + H0 - .002), st, 14)
        tube([(0, 0, .075), (0, 0, -.045), (.006, 0, -.082), (.026, 0, -.100), (.048, 0, -.086), (.053, 0, -.062)], .0100, hd, 14, 6)


CAMS = {'jipou': {'0': ((1.05, -1.25, .30), (0, 0, .42), 44), '1': ((.75, -.95, 1.45), (0, 0, .55), 44)}, 'jipox': {'0': ((.55, -1.15, .75), (.48, 0, .05), 48), '1': ((1.9, -.75, .30), (1.88, 0, .14), 46), '2': ((-.12, -.36, .20), (.16, 0, .04), 48)}, 'jipoh': {'0': ((1.57, 4.60, 1.35), (1.75, 6.8, 1.05), 92), '1': ((.6, 4.8, 1.6), (3.2, 6.6, .9), 70)}}
if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); R.seed(5); random.seed(5); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    if prev:
        if what == 'jipox': obj('g', [(-9, -9, -.001), (9, -9, -.001), (9, 9, -.001), (-9, 9, -.001)], [(0, 1, 2, 3)], wood('gw'))
        for k in os.environ.get('CAM', '0').split(','): cam, look, f = CAMS[what][k]; preview(A[-1].replace('.png', k + '.png'), cam, look, f)
    else: o = join(what, obs); soft(o, 42); bake(o, what, 1024 if what == 'jipou' else 2048, 12, floor=what == 'jipox'); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
