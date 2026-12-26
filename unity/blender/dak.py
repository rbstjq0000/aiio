# 병아리 집이랑 자라는 병아리(chue). 앞이 -y. s0 갓난 솜털, s1 날개깃 난 것, s2 털이 삐죽삐죽한 것, s3 볏 난 어린 닭. 진짜 닭 비율 말고 머리랑 눈을 크게(사용자)
# 미리 보기: PV=폴더 ./run.sh dak.py chue   뽑기: ./run.sh dak.py chue   그림은 labels16.py
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from chu import *
R = random.Random(41); Z = V((0, 0, 1))
def B_(u0, v0, u1, v1, w, h, loc, rot=(0, 0, 0), rough=.7): return card(w, h, loc, M('byl', label, 'byeo.png', rough, aged=.06, rim=.1), rot, (u0, v0, u1, v1), nu=4, nv=4)
def ft(i): return col('ft%d' % i, ('#f7f3ea', '#efe6d0', '#e4d2ae', '#fbf9f4')[i], .75, .12)
def card_():
    g = Graph('cbx'); x, y, z = g.xyz(); rib = g.math('SINE', (x + y) * 900) * .5 + .5; n = g.noise(5, 5, .6); f = g.noise(180, 3, .6); c = g.mix('#c39a68', '#b0834c', g.step(n, .35, .7) * .5 + rib * .10); c = g.mix(c, '#dcb888', f * .2); c = g.mix(c, '#6a4a28', g.step(g.dirt(.05), .4, .95) * .4); return g.done(c, .88, 0, rib * .25 + f * .10, .0004, .001)


def fth(p, d, n, L, W, m, lift=.12, bend=.10, cup=.22, nv=5, nu=4, t=.00035, soft_n=None):
    """깃털 하나. p에서 d 쪽으로 뻗고 겉이 n"""
    d = d.normalized(); n = (n - d * n.dot(d)).normalized(); s = d.cross(n)
    def f(u, v):
        q = u * 2 - 1; w = W * .5 * min(1, .45 + v * 3) * (1 if v < .5 else math.sqrt(max(0, 1 - ((v - .5) / .5) ** 2.6))); return p + d * L * v + n * (L * (lift * v - bend * v * v) - cup * w * q * q) + s * w * q
    # 하나하나 물체로 만들면 느려서 모아 뒀다가 flush에서 한 덩어리로 냄. 앞뒤 두 겹
    vs, fs = PILE.setdefault(m.name, ([], [])); k = len(vs); g = [f(i / nu, j / nv) for j in range(nv + 1) for i in range(nu + 1)]; c = nu + 1; vs += [q + n * t for q in g] + [q - n * t for q in g]; z = len(g); e = (n * .35 + (soft_n or n) * .65).normalized(); NRM.setdefault(m.name, []).extend([e] * z + [-e] * z)
    for j in range(nv):
        for i in range(nu): a = k + j * c + i; fs += [(a, a + 1, a + c + 1, a + c), (a + z, a + z + c, a + z + c + 1, a + z + 1)]
PILE = {}; NRM = {}; TINT = ['']
def flush():
    for n, (vs, fs) in PILE.items():
        o = obj('fth', vs, fs, bpy.data.materials[n])
        if n in NRM: o.data.normals_split_custom_set_from_vertices([tuple(q) for q in NRM[n]])      # 털은 가닥이 아니라 몸 겉을 따라 빛나야 보송함
    NRM.clear()
    PILE.clear()
# 다 맞춰 본 자리(미리 보기 CAM=A, B). 유니티 Chick.cs의 숫자랑 같아야 함
ASM = {0: dict(body=(0, 0, .0325), neck=(0, -.006, .0445), head=(0, -.0085, .0600), wing=(.0225, -.004, .0350), leg=(.0085, .001, .0135), foot=(.0085, .001, 0)), 1: dict(body=(0, 0, .0440), neck=(0, -.010, .0590), head=(0, -.0135, .0790), wing=(.0295, -.006, .0480), leg=(.0110, .001, .0190), foot=(.0110, .001, 0)), 2: dict(body=(0, 0, .0680), neck=(0, -.019, .0890), head=(0, -.0250, .1210), wing=(.0405, -.012, .0750), leg=(.0165, .002, .0330), foot=(.0165, .002, 0)), 3: dict(body=(0, 0, .0960), neck=(0, -.027, .1260), head=(0, -.0350, .1720), wing=(.0565, -.018, .1060), leg=(.0230, .003, .0480), foot=(.0230, .003, 0))}
GAP = (-.10, 0, .115, .26)
class P(P):
    def __init__(s, n, *a):
        super().__init__(n, *a)
        if os.environ.get('CAM', '') in ('A', 'B') and n[0] == 's' and n[1] in '0123':
            k = int(n[1]); w = n[2:]; q = ASM[k]; s.l = V(q.get(w, q['body'] if w == 'bf' else q['head'])) + V((GAP[k], 0, 0)); s.two = w in ('wing', 'leg', 'foot')
    def __enter__(s): s.was = set(bpy.data.objects); return super().__enter__()
    def __exit__(s, *a):
        flush()
        if os.environ.get('CAM', '') in ('A', 'B') and s.n[2:] == 'shut': [bpy.data.objects.remove(o) for o in set(bpy.data.objects) - s.was]; s.r.__exit__(*a); return
        if getattr(s, 'two', 0):
            for o in set(bpy.data.objects) - s.was: c = o.copy(); c.data = o.data.copy(); nn = {l.vertex_index: l.normal.copy() for l in o.data.loops}; bpy.context.collection.objects.link(c); c.data.transform(Matrix.Translation(V((-2 * (s.l[0] - GAP[int(s.n[1])]), 0, 0))) @ Matrix.Diagonal((-1, 1, 1, 1))); c.data.flip_normals(); c.data.normals_split_custom_set_from_vertices([(-nn[i].x, nn[i].y, nn[i].z) if i in nn else (0, 0, 1) for i in range(len(c.data.vertices))])
        super().__exit__(*a)
def shape(r, z=.30):
    """몸통. 뒤로 갈수록 가늘고 올라감. 방향을 받아 겉자리랑 겉쪽을 줌"""
    def at(d): b = max(0, d.y); q = V((d.x * r[0] * (1 - .30 * b * b), d.y * r[1], d.z * r[2] * (1 - .28 * b * b) + r[2] * z * b * b)); return q, V((d.x / r[0], d.y / r[1], d.z / r[2])).normalized()
    return at
def scales(at, L, W, rows, y0, y1, keep=None, dens=1.0, lift=.10):
    """겉에 겹겹이 덮인 깃. 꼬리 쪽부터 얹어서 앞이 뒤를 덮음"""
    for j in range(rows):
        y = y0 + (y1 - y0) * j / (rows - 1); c = math.sqrt(max(0, 1 - y * y)); n = max(3, int(c * 6.2832 * dens * 7))
        for i in range(n):
            a = (i + (j % 2) * .5 + R.uniform(-.12, .12)) / n * TAU; d = V((cos(a) * c, y, sin(a) * c)); p, m = at(d)
            if keep and not keep(p, d): continue
            e, _ = at(V((cos(a) * math.sqrt(max(0, 1 - min(.999, y + .12) ** 2)), min(.999, y + .12), sin(a) * math.sqrt(max(0, 1 - min(.999, y + .12) ** 2))))); g = e - p; g = g if g.length > 1e-5 else V((0, 1, 0)); g = g.normalized() + V((R.uniform(-.14, .14), 0, -.14)); k = R.uniform(.85, 1.15); fth(p - m * .0006, g, m, L * k, W * k, wh(R.choice((0, 0, 2, 2, 1))), lift, .03, .16, nv=8, nu=4, soft_n=m)


def fur(at, n, L, w, seed, m, up=.22, keep=None, wild=.18):
    """보송한 솜털. 짧고 통통한 가닥을 눕혀서 빈틈없이 덮음"""
    q = random.Random(seed); flush(); vs, fs = PILE.setdefault(m.name, ([], [])); nr = NRM.setdefault(m.name, [])
    for i in range(n):
        z = 1 - 2 * (i + .5) / n; a = i * 2.39996; d = V((cos(a) * math.sqrt(1 - z * z), sin(a) * math.sqrt(1 - z * z), z)); p, o = at(d)
        if keep and not keep(d): continue
        t = o.cross(Z); t = t.normalized() if t.length > .1 else V((1, 0, 0)); b = o.cross(t); fl = V((0, .75, -.65)); fl = fl - o * fl.dot(o); g = (o * up + fl * .9 + t * q.uniform(-wild, wild) + b * q.uniform(-wild, wild)).normalized(); k = len(vs); l = L * q.uniform(.75, 1.25)
        for j in range(4): c = j / 4 * TAU + .4; vs.append(p - o * w * .5 + (t * cos(c) + b * sin(c)) * w)
        vs.append(p + g * l); e = (o + g * .12).normalized(); nr += [e] * 5; fs += [(k + j, k + (j + 1) % 4, k + 4) for j in range(4)]
def soft_w():
    if TINT[0]: return col('dwt' + TINT[0][1:], TINT[0], .9, 0)      # 미리 보기에서만 물들임
    if 'dwn' in bpy.data.materials: return bpy.data.materials['dwn']
    g = Graph('dwn'); n = g.noise(60, 3, .5); return g.done(g.mix('#ffffff', '#f4efe2', n * .5), .95, 0, n * .1, .0003, .001)
def wh(i=0): return col('fw%d' % i, ('#fdfbf5', '#f6f0e0', '#fffdf8')[i], .8, .02)
def lump(r, m, at): ball(r, (0, 0, 0), m, sub=4, f=lambda v: at(V((v.x / r[0], v.y / r[1], v.z / r[2])))[0])
def egg(r, up=.0, fat=.12):
    """동글동글한 몸. 아래가 통통함"""
    def at(d): k = 1 + fat * max(0, -d.z) * (1 - d.z * d.z); y = max(0, d.y); return V((d.x * r[0] * k, d.y * r[1], d.z * r[2] + up * r[2] * y * y)), V((d.x / r[0], d.y / r[1], d.z / r[2])).normalized()
    return at


def wing(L, n, m):
    """짧고 둥근 날개. 어깨가 원점, 겉이 +x"""
    r = (.15 * L, .42 * L, .30 * L); e = egg(r, 0, 0); at = lambda d: (e(d)[0] + V((0, .30 * L, -.02 * L)), e(d)[1]); 
    for i in range(n): t = i / max(1, n - 1); fth(V((.02 * L + .05 * L * (1 - t), (.42 + .10 * t) * L, (.12 - .30 * t) * L)), V((-.05, 1, -.10 - .30 * t)), V((1, 0, .2)), L * (.66 - .20 * t), .26 * L, wh(i % 3), .02, .06, nv=6)
    ball(r, (0, .30 * L, -.02 * L), m, sub=3)
    if m.name[0] == 'd': fur(at, int(420 + L * 9000), .10 * L + .0016, .0011 + L * .008, 7, m)
    else: scales(at, .34 * L, .24 * L, 6, .60, -.90, lambda p, q: q.x > -.1, dens=.75, lift=.14)
def leg(hip, r, m): tube([V((0, 0, .15 * hip)), V((0, .03 * hip, -.45 * hip)), V((0, 0, -hip))], lambda t: r * (1.15 - .15 * t), m, 12, 4)
def foot(up, r, m, toe):
    ball((r * 1.15, r * 1.15, r * 1.1), (0, 0, up), m, sub=2)
    for x, y, k in ((0, -1, 1), (.60, -.78, .92), (-.60, -.78, .92), (0, .6, .5)): tube([V((0, 0, up)), V((x * toe * .5 * k, y * toe * .5 * k, r * 1.25)), V((x * toe * k, y * toe * k, r * .95))], lambda t: r * (1.0 + .10 * t), m, 10, 4)
def face(r, n):
    """크고 까만 눈, 볼, 작은 부리. 머리 가운데가 원점"""
    bk = col('bk0', '#f7a437', .35, .03); ey = shiny('eye', '#120c10', .05); wt = col('ew', '#ffffff', .15, 0); x = .50 + .10 * n; q = (.27, .27, .26, .24)[n]; A = math.radians(50)
    c = lambda s, az, el, k=1.0: V((s * sin(az) * cos(el), -cos(az) * cos(el), sin(el))) * r * k
    def bill(s): return ball((.215 * r, .30 * r, .115 * r), (0, -1.03 * r, -.17 * r + s * .045 * r), bk, (s * .10, 0, 0), 3, lambda v: V((v.x * (1 - max(0, -v.y / (.30 * r)) * .62), v.y, v.z)))
    with P('s%dbill' % n, x, .5): bill(1)
    with P('s%djaw' % n, x, .56): bill(-1)
    with P('s%deyes' % n, x, .62):
        for s in (-1, 1): ball((q * r, .13 * r, q * 1.14 * r), c(s, A, .02, .93), ey, (0, 0, s * A), 4); ball((.090 * r, .05 * r, .095 * r), c(s, A - .13, .17, 1.055), wt, (0, 0, s * A), 2); ball((.040 * r, .03 * r, .040 * r), c(s, A + .13, -.12, 1.050), wt, (0, 0, s * A), 2)
    with P('s%dcomb' % n, x, .68):
        for s in (-1, 1): ball((.185 * r, .05 * r, .120 * r), c(s, A + .07, -.42, 1.035), col('chk', '#ff9a90', .9, .0), (-.35, 0, s * (A + .10)), 3)
        if n < 3: [fth(V((i * .10 * r, .02 * r, .93 * r)), V((i * .55, .15 + .25 * abs(i), 1)), V((0, -1, .2)), (.42 if n < 2 else .74) * r * (1 - .12 * abs(i)), .15 * r, bpy.data.materials['tuf'] if 0 else soft_w(), .05, .30) for i in ((-1, 0, 1) if n < 2 else (-2, -1, 0, 1, 2))]
        red = col('cmb', '#e8402f', .4, .03)
        if n == 2: [ball((.050 * r, .10 * r, .11 * r), (0, (-.52 + .19 * i) * r, (.88 + .06 * i) * r), red, sub=3) for i in range(3)]
        if n == 3:
            for i, (y, z, k) in enumerate(((-.58, .94, .82), (-.25, 1.16, 1.12), (.12, 1.16, .92), (.42, 1.00, .66))): ball((.095 * r, .19 * r * k, .27 * r * k), (0, y * r, z * r), red, (-.10 - .22 * i, 0, 0), 3)
            ball((.085 * r, .50 * r, .13 * r), (0, -.10 * r, .96 * r), red, (.05, 0, 0), 3); [ball((.085 * r, .10 * r, .17 * r), (s * .11 * r, -.93 * r, -.45 * r), red, (.12, 0, 0), 3) for s in (-1, 1)]
    with P('s%dshut' % n, x, .74): [tube([c(s, A + q * 1.05, -.02, 1.02), c(s, A + q * .55, .14, 1.03), c(s, A, .19, 1.03), c(s, A - q * .55, .14, 1.03), c(s, A - q * 1.05, -.02, 1.02)], .042 * r, col('lid', '#4a3028', .6, .02), 8, 4) for s in (-1, 1)]


def bird(n):
    r, hr, hip, lr, toe, L, y0 = (((.0235, .0255, .0225), .0225, .0135, .0017, .0095, .026, .5), ((.0305, .0335, .0285), .0275, .0190, .0021, .0130, .036, .72), ((.0420, .0480, .0410), .0340, .0330, .0032, .0200, .056, .98), ((.0585, .0680, .0570), .0400, .0480, .0044, .0280, .078, 1.28))[n]
    d = soft_w(); lg = col('lg0', '#f5a93c', .5, .03); nm = 's%d' % n; full = n == 3
    at = egg(r, (.10, .16, .20, .24)[n]); nk = V(ASM[n]['neck']) - V(ASM[n]['body']); hd = V(ASM[n]['head']) - V(ASM[n]['neck'])
    with P(nm + 'body', 0, y0): lump(r, d, at); fur(at, (3000, 3600, 3400, 4200)[n], (.0046, .0056, .0078, .0098)[n], (.0013, .0016, .0021, .0027)[n], 1, d)
    with P(nm + 'bf', .15, y0):
        if n: k = (0, 3, 5, 7)[n]; [fth(V(((i - (k - 1) / 2) * .10 * r[0], .80 * r[1], .34 * r[2])), V(((i - (k - 1) / 2) * (.0, .22, .20, .20)[n], 1 - .34 * full, .35 + .55 * full)), V((0, -.6 * full, 1)), (.0, .62, .66, .98)[n] * r[1] * (1 - .05 * abs(i - (k - 1) / 2)), (.0, .34, .30, .34)[n] * r[0], wh(i % 3), .05, .10 + .16 * full, nv=7) for i in range(k)]
        else: fth(V((0, .92 * r[1], .2 * r[2])), V((0, 1, .5)), Z, .30 * r[1], .30 * r[0], d)
        if n == 2: fur(at, 2600, .0125, .0036, 3, wh(1), .16, lambda q: q.z > -.1 and q.y > -.35)
    with P(nm + 'neck', .30, y0):
        c = lambda t: hd * t * .95 + V((0, .15 * hr, -.30 * hr)) * (1 - t); w = hr * .86; tube([c(i / 5) for i in range(6)], lambda t: w * (1.10 - .22 * t), d, 28, 2); e = egg((w * 1.10, w * 1.06, w * .95), 0, 0); u = lambda q: (e(q)[0] + hd * .30, e(q)[1])
        if False: [fth(c(t) + V((cos(a), sin(a), 0)) * w * (1.08 - .20 * t), V((cos(a) * .42, sin(a) * .42, -1)), V((cos(a), sin(a), 0)), .72 * hr, .50 * hr, wh(i % 3), .04, .06, nv=6) for j, t in enumerate((.05, .32, .60)) for i in range(15 - j) for a in ((i + j * .5) / (15 - j) * TAU,)]
        fur(u, (1500, 1500, 1500, 1900)[n], (.0046, .0056, .0088, .0150)[n], (.0013, .0016, .0021, .0030)[n], 4, d)
    with P(nm + 'head', .45, y0): h = egg((hr * 1.04, hr * .97, hr * .97), 0, .06); lump((hr * 1.04, hr * .97, hr * .97), d, h); fur(h, (3000, 3400, 3200, 3000)[n], (.0036, .0044, .0056, .0056)[n], (.0012, .0015, .0018, .0021)[n], 2, d, .16, lambda q: V((abs(q.x), q.y, q.z)).normalized().dot(EYE_) < .962 and V(q).normalized().dot(BK_) < .982 and V((abs(q.x), q.y, q.z)).normalized().dot(CHK_) < .986)
    flush()
    face(hr, n)
    for o in PARTS_Y: pass
    with P(nm + 'wing', .62, y0): wing(L, (3, 5, 6, 7)[n], d)
    with P(nm + 'leg', .74, y0): leg(hip - (.0030, .0036, .0055, .0075)[n], lr, lg)
    with P(nm + 'foot', .74, y0 + .08): foot((.0030, .0036, .0055, .0075)[n], lr, lg, toe)
PARTS_Y = (); EYE_ = V((sin(math.radians(50)), -cos(math.radians(50)), .02)).normalized(); BK_ = V((0, -.985, -.17)).normalized(); CHK_ = V((sin(math.radians(54)) * cos(.42), -cos(math.radians(54)) * cos(.42), -sin(.42))).normalized()


def chue():
    if os.environ.get('CAM', '') in ('A', 'B'):
        for n in range(4): TINT[0] = ('#ffd02e', '#ffdc5e', '#fff0b4', '')[n]; bird(n)
        return
    cb = card_(); X, D, H_ = .48, .36, .24; t = .005
    # 앞을 비스듬히 잘라 낸 상자. 뒤는 높고 앞은 낮아서 엎드리면 안이 보임
    H_ = .22; LO = .05; hz = lambda y: LO + (H_ - LO) * min(1, max(0, (y + D / 2) / D * 1.04 - .02)) + .0016 * mnoise.noise(V((y * 60, 1, 0)))
    with P('rbox', 0, 0):
        box((X, t, H_), (0, D / 2, H_ / 2), cb, bev=.001); box((X, D, t), (0, 0, t / 2), cb, bev=0); box((X, t, LO), (0, -D / 2, LO / 2), cb, bev=.001); B_(0, .75, .5, .75 + .25 * LO / .24, X * .985, LO * .97, (0, -D / 2 - t / 2 - .0006, LO / 2))
        for s in (-1, 1):
            n = 24; hs = (lambda y: hz(y)) if s < 0 else (lambda y: LO + (hz(y) - LO) * .47); up_ = 0 if s < 0 else .078;      # 들여다보는 쪽은 더 낮게 잘라 냄
            vs = [V((s * X / 2 + k * t / 2, -D / 2 + D * i / n, z * hs(-D / 2 + D * i / n))) for k in (-1, 1) for z in (0, 1) for i in range(n + 1)]; m = n + 1; fs = []
            for i in range(n): fs += [(i, i + m, i + m + 1, i + 1), (2 * m + i, 2 * m + i + 1, 3 * m + i + 1, 3 * m + i), (m + i, 3 * m + i, 3 * m + i + 1, m + i + 1)]
            obj('side', vs, [f if s > 0 or 1 else f[::-1] for f in fs], cb, False); sheet(lambda u, v, s=s, hs=hs: V((s * (X / 2 + t / 2 + .0007), -s * D * .985 * (.5 - u) * -1 if False else s * D * .985 * (u - .5), v * .985 * hs(s * D * .985 * (u - .5)))), 24, 4, M('byl', label, 'byeo.png', .7, aged=.06, rim=.1), uv=lambda u, v, s=s, hs=hs, up_=up_: (.5 + .25 * u, .75 + .25 * (v * hs(s * D * .985 * (u - .5)) + up_) / .24))
    with P('ruler', 0, -.35): box((.54, .030, .0032), (0, 0, .0016), wood('bam', '#dcb878', '#b88a4a', 'x', .5), bev=.0008); B_(0, 1 - 640 / 2048, 1, .75, .536, .0285, (0, 0, .0034), (-pi / 2, 0, 0), .5)
    with P('sock', .32, -.30): bk_ = col('bkl', '#2a2220', .3, .3); lathe([(0, .078), (.006, .078), (.0085, .072), (.0150, .066), (.0175, .058), (.0175, .034), (.0165, .032), (.0150, .032), (.0150, .040), (0, .040)], (0, 0, 0), bk_, 28); lathe([(.0132, .036), (.0138, .030), (.0128, .027), (.0138, .024), (.0125, .021), (.0118, .018)], (0, 0, 0), metal('brs2', '#c8a04a', .1, .3, 3, .2, .2), 24); box((.006, .012, .008), (.0185, 0, .050), col('sw', '#d8d0c0', .3), bev=.001)
    with P('glass', .40, -.30): lathe([(.0118, .022), (.0135, .014), (.0225, .002), (.0285, -.010), (.0300, -.022), (.0275, -.036), (.0190, -.047), (.0080, -.0515), (0, -.0522)], (0, 0, 0), shiny('gls', '#fff4dc', .1), 32)
    with P('feed', .52, -.32):      # 입구를 접어 내린 누런 봉투에 좁쌀
        pb = canvas('pbag', '#c8a878', '#b89464', 3, 0, .1, .1) if False else col('pbg', '#c9a673', .85, .5); w, e, h = .046, .032, .085
        def ring_(a): c, s = cos(a), sin(a); q = 1 / (abs(c) ** 5 + abs(s) ** 5) ** .2; return V((c * q, s * q, 0))
        def wall(u, v): o = ring_(u * TAU); k = 1 + .025 * math.sin(u * 40 + v * 6) * v; z = h * v; return V((o.x * w * k, o.y * e * k, z))
        sheet(wall, 72, 10, pb, .0008); sheet(lambda u, v: V((ring_(u * TAU).x * (w + .003 + .001 * sin(u * 31)), ring_(u * TAU).y * (e + .003 + .001 * sin(u * 31)), h + .003 * sin(min(1, v * 6) * pi / 2) * (1 - v) - .024 * v)), 72, 6, pb, .0008); box((w * 1.9, e * 1.9, .002), (0, 0, .001), pb, bev=0)
        gr = col('mil', '#e8c068', .6, .3); sheet(lambda u, v: V((ring_(u * TAU).x * w * .97 * v, ring_(u * TAU).y * e * .97 * v, .066 + .010 * (1 - v * v) + .002 * mnoise.noise(V((u * 9, v * 5, 1))))), 48, 10, gr); q = random.Random(2)
        for i in range(420): a, rr = q.uniform(0, TAU), math.sqrt(q.random()) * .93; o = ring_(a); ball((.0013, .0013, .0010), (o.x * w * rr, o.y * e * rr, .0665 + .010 * (1 - rr * rr)), col(('mil2', 'mil3', 'mil4')[i % 3], ('#f0d080', '#d8a84a', '#e8c068')[i % 3], .5, .1), sub=1)
        B_(.75, .75, 1, 1, .046, .046, (0, -e - .0016, .036), (0, 0, .05))
    with P('dish', .66, -.32): dr = col('lid2', '#d8443a', .3, .25); lathe([(0, 0), (.044, 0), (.047, .002), (.0485, .015), (.0470, .0158), (.0455, .015), (.0440, .004), (0, .0035)], (0, 0, 0), dr, 40); [ring(r, .0006, dr, .0040, 'z', 40, 5) for r in (.015, .030)]
    with P('pbag', .84, -.30):
        bg = col('bbg', '#1c1c20', .22, .1); ball((.075, .062, .070), (0, 0, .062), bg, sub=5, f=lambda v: V((v.x, v.y, max(-.060, v.z))) * (1 + .20 * mnoise.noise(v * 22) + .10 * mnoise.noise(v * 55)) if v.z < .045 else V((v.x * .75, v.y * .75, v.z)) * (1 + .22 * mnoise.noise(v * 40)))
        for s in (-1, 1): sheet(lambda u, v: V((s * .020 + (v - .5) * .020 * (1 - .5 * sin(u * pi)), .030 * cos(u * pi), .118 + .050 * sin(u * pi) + .003 * sin(v * 9 + u * 5))), 20, 4, bg, .0006)
    [bird(n) for n in range(4)]


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); R.seed(5); random.seed(5); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    if prev:
        k = os.environ.get('CAM', '0'); h = 0 if k in 'AB' else -.12; obj('g', [(-9, -9, h), (9, -9, h), (9, 9, h), (-9, 9, h)], [(0, 1, 2, 3)], wood('gw')); cam, look, f = {'A': ((.26, -.66, .22), (.085, 0, .105), 42), 'B': ((-.20, -.34, .16), (.02, 0, .06), 48), '0': ((-.55, -.75, .62), (.10, -.05, .04), 50), '1': ((.10, -.02, .16), (.20, .5, .01), 50), '2': ((.16, .30, .22), (.27, .75, .02), 58), '3': ((.35, .45, .32), (.42, 1.1, .05), 62)}[k]; preview(A[-1].replace('.png', k + '.png'), cam, look, f, (1300, 760), 16, power=2.6)
    else: o = join(what, obs); soft(o, 42); bake(o, what, 4096, 10, floor=False); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
