# 달고나 아저씨. 낮은 의자에 앉아 상 위로 몸을 숙임. 운동모자에 조끼, 걷어 올린 체크 셔츠
# 미리 보기: PV=폴더 ./run.sh ajeo.py ajeo   뽑기: ./run.sh ajeo.py ajeo   얼굴 그림: python -X utf8 ajeo_face.py
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from folk import *
import folk


V = 0      # 0 달고나 아저씨, 1 피시방 손님(회색 점퍼, 안경), 2 피시방 사장님(남색 조끼, 검은 모자), 3 분식집 아주머니, 4 담임 선생님(서 있음), 5 돗자리에 엎드린 아빠(세워 놓은 채로 만들고 게임에서 눕힘), 6 모자 쓰고 서 있는 아빠, 7 파마머리 아주머니(서 있음), 8 솜사탕 아저씨(회색 모자에 조끼, 서 있음), 9 슬러시랑 번데기 파는 아주머니(앞치마에 몸빼, 서 있음), 10 엄마(집게핀, 앞치마), 11 빨간 티 입은 엄마, 12 집에서 서 있는 아빠(런닝에 파자마), 13 운동회 온 엄마(선캡, 꽃무늬 남방, 구두), 14 슬리퍼 끌고 나온 엄마, 15 중학생(마르고 앞머리 세움, 가방), 16 덩치 큰 중학생(빡빡머리, 슬리퍼), 17 투피스 입은 엄마, 18 반팔 와이셔츠에 넥타이 맨 아빠. 1, 2는 의자에 앉음
MOM = (10, 11, 13, 14, 17); TEEN = (15, 16)


def ajeo():
    C = 1.035; K = {15: 1.17, 16: 1.22}.get(V, 1.24); q0 = K / 1.17; W, D = {15: (.78, .80), 16: (.98, 1.04)}.get(V, (1, 1)); SK, SS = ('#ecbd90', '#cb8d6c') if V == 15 else ('#e0ab7c', '#bd7e5a') if V == 16 else ('#d99e6c', '#b06f4c') if V < 3 or V == 8 else ('#e8b184', '#c58862') if V in (4, 5, 6, 12, 18) else ('#efbd92', '#cf9270'); sk = toon('skin', SK, SS); Y = folk.FY = -.150 if V < 5 else 0   # 머리는 앞으로 나와 있음
    fa = toon('face', SK, SS, ball=(0, .07 + Y, C + .12), face=({3: 'ajeo4', 4: 'ajeo5', 5: 'ajeo6', 6: 'ajeo7', 7: 'ajeo8', 8: 'ajeo9', 9: 'ajeo10', 10: 'ajeo11', 11: 'ajeo11', 12: 'ajeo7', 13: 'ajeo11', 14: 'ajeo11', 15: 'ajeo16', 16: 'ajeo17', 17: 'ajeo11', 18: 'ajeo7'}.get(V, 'ajeo'), C, .1 * K), cut=.07); A0 = set(bpy.data.objects)
    H2 = [(z, w * 1.05 + .006 * math.exp(-((z - .03) / .03) ** 2), a - .001, b) for z, w, a, b in HEAD]
    if V == 15: H2 = [(z, w * .985 + .002 * math.exp(-((z - .03) / .03) ** 2), a, b) for z, w, a, b in HEAD]
    if V == 16: H2 = [(z, w * (1.10 - .06 * ss(z, .13, .22)) + .006 * math.exp(-((z - .045) / .035) ** 2), a - .002, b) for z, w, a, b in HEAD]
    headshape(C, H2, fa, nose=(.015, .016, .015, .070), k=2.35, scale=K); hc = Vector((0, .008, C + .122 * K))
    for s in (-1, 1):
        with rec() as r: ball((.014, .023, .031), (0, 0, 0), sk, sub=3); tube([(s * .0115, -.008, .014), (s * .0150, .005, .016), (s * .0150, .011, .002), (s * .0115, .001, -.013)], .0015, toon('earl', '#9c5a3c', '#7c4530'), 6, 6)
        move(r.o, (s * .126 * q0, .012, C + .092 * q0), (.10, 0, s * .40))
    rad = tuple(x * K for x in (.1070, .0985, .1190))
    def edge(a): b = abs(a); k = ss(b, .80, 1.05); q = ss(b, 1.46, 1.80); return (1.10 * (1 - k) + (1.40 + .24 * math.exp(-((b - 1.32) / .12) ** 2)) * k) * (1 - q) + (2.06 + .02 * math.sin(a * 21)) * q
    if V in MOM:      # 엄마. 옆가르마 타서 뒤로 묶고 집게핀으로 틀어 올림. 귀 앞이랑 목덜미로 잔머리가 삐짐
        hr = toon('hair', '#4a3128', '#2e1e1a', strands('#26140f', '#7d5a48', 26)); hd2 = toon('hair2', '#432b23', '#2a1b17'); tri = lambda x: abs((x % 1) * 2 - 1)
        def eM(a): b = abs(a); f = 1.09 + .24 * ss(abs(a + .30), .02, .80) ** .9 + .025 * tri(a * 4.2); s_ = 1.36 + .30 * math.exp(-((b - 1.36) / .13) ** 2); return (f * (1 - ss(b, .86, 1.08)) + s_ * ss(b, .86, 1.08)) * (1 - ss(b, 1.55, 1.95)) + (1.98 + .05 * tri(a * 2.6)) * ss(b, 1.55, 1.95)
        bowl(hc, (rad[0] + .004, rad[1] + .004, rad[2] + .017), eM, lambda a, th: .004 + .009 * ss(th, .7, 1.5) - .005 * math.exp(-((a + .26) / .09) ** 2) * (1 - ss(th, .7, 1.1)) + .0012 * math.sin(a * 24 + th * 4), hr, thick=.006)
        bun = hc + Vector((0, .088 * K, .112 * K)); ball((.056, .040, .054), bun, hd2, (-.62, 0, 0), sub=4)      # 틀어 올린 머리
        for i in range(5): z = -.040 + i * .020; tube([bun + Vector((-.040 + .004 * abs(i - 2), .016, z - .010)), bun + Vector((0, .040, z + .004)), bun + Vector((.040 - .004 * abs(i - 2), .014, z + .016))], .0075, hr, 8, 6)
        for s, q in ((-1, 0), (1, 1), (-1, 2), (1, 3)): a = bun + Vector((s * (.008 + .010 * (q > 1)), .010, .046)); tube([a, a + Vector((s * .010, .004, .020)), a + Vector((s * (.022 + .008 * q % 3), .012, .034 - .006 * q)), a + Vector((s * .034, .018, .026 - .010 * q))], lambda t: .0062 * (1 - t * .7), hd2, 8, 6)
        cl = toon('clip', '#9c3044', '#6a1f33')      # 집게핀
        for s in (-1, 1):
            sheet(lambda u, v, s=s: bun + Vector((s * (.012 + .030 * math.sin(u * math.pi * .5 + .2)) , .030 + .014 * math.cos(u * 1.6), -.036 + .072 * v)), 12, 8, cl, .005)
            for i in range(4): z = -.030 + i * .020; tube([bun + Vector((s * .040, .034, z)), bun + Vector((s * .046, .018, z)), bun + Vector((s * .038, .004, z))], lambda t: .0042 * (1 - t * .5), cl, 6, 4)
        cyl(.0055, .060, bun + Vector((0, .046, 0)), cl, bev=.002)
        for s, o_ in ((-1, .0), (1, .012)): x0 = hc + Vector((s * .1100 * q0, -.036 * q0, .054 + o_)); tube([x0, x0 + Vector((s * .0075, -.005, -.040)), x0 + Vector((s * .0070, -.009, -.080)), x0 + Vector((s * .0010, -.014, -.112))], lambda t: .0056 * (1 - t * .80), hr, 8, 6)
        for i, x in enumerate((-.034, .008, .040)): x0 = hc + Vector((x, .092 * K, -.066)); tube([x0, x0 + Vector((x * .1, .010, -.018)), x0 + Vector((x * .3, .010, -.036 - .006 * i))], lambda t: .0036 * (1 - t * .7), hd2, 6, 5)
        if V == 13:      # 선캡. 챙이 넓고 이마에 띠
            vz, vt = toon('visor', '#f1ece2', '#b9b0bd'), toon('visb', '#e0708c', '#a04668'); bx, by = .1500 * q0, .1420 * q0; loop(lambda u, v: hc + Vector((math.sin(u * TAU) * bx * (1 - .05 * v), .004 - math.cos(u * TAU) * by * (1 - .05 * v), .036 + .036 * v)), 72, 4, vt, .004)
            def brim(u, v): a = (u - .5) * 2.7; q = max(0, math.cos(a / 1.35 * math.pi / 2)) ** .55; return hc + Vector((math.sin(a) * (bx + .070 * v * q), .004 - math.cos(a) * (by + .130 * v * q), .046 - (.030 * v + .020 * v * v) * q - .012 * math.sin(a) ** 2 * v))
            sheet(brim, 40, 12, vz, .004); tube([brim(i / 40, 1) for i in range(41)], .0032, vt, 6)
    elif V in TEEN:      # 두발 단속에 걸린 머리. 하나는 앞머리만 젤로 세움
        def stub(g, u, v, a, b): q = g.vec(u * 92, v * 34, 0); d = g.cell(1.0, v=q, rand=.8); k = g.step(d, .27, .16); w = g.step(g.cell(1.0, v=g.vec(u * 60 + 9, v * 22, 0), rand=.9), .20, .10); return g.mix(g.mix(a, '#191312', k * .75), '#5c4a42', w * .6), g.mix(g.mix(b, '#120e0d', k * .6), '#3c302b', w * .4)
        hr = toon('hair', *(('#4a3326', '#2d1e19') if V == 15 else ('#2f2623', '#1f1816')), stub if V == 16 else strands('#2a1a14', '#7a5a44', 26))
        def e6(a): b = abs(a); fr = (1.16 if V == 15 else 1.10) + .045 * math.cos(b * 2.4) + .012 * math.sin(a * 23); sd = 1.36 + .36 * math.exp(-((b - 1.32) / .13) ** 2); bk = 1.82 + .02 * math.sin(a * 19); k = ss(b, .80, 1.02); q = ss(b, 1.46, 1.86); return (fr * (1 - k) + sd * k) * (1 - q) + bk * q
        bowl(hc, rad, e6, lambda a, th: (.0035 if V == 16 else .008 + .004 * math.sin(a * 17) * ss(th, .3, 1)) + .006 * math.exp(-((th - .25) / .5) ** 2), hr, thick=.006)
        if V == 15:
            G = random.Random(11); hd = toon('hair2', '#4a3326', '#2d1e19')
            for r_, (n, th0, ln) in enumerate(((9, 1.08, .050), (8, .86, .046), (7, .62, .038))):
                for i in range(n): a = (i - (n - 1) / 2) * (1.42 / n) + G.uniform(-.05, .05); d = Vector((math.sin(a) * math.sin(th0), -math.cos(a) * math.sin(th0), math.cos(th0))); p = hc + Vector((d.x * rad[0], d.y * rad[1], d.z * rad[2])); q = Vector((d.x * .45 + G.uniform(-.12, .12), d.y * .55 - .10, 1.0)).normalized(); l = ln * G.uniform(.85, 1.2); tube([p - d * .006, p + d * .010 + q * l * .35, p + d * .012 + q * l * .72, p + d * .006 + q * l], lambda t: .0125 * (1 - t) ** .7 + .0008, hd, 8, 6)
    elif V not in (3, 7, 9): bowl(hc, rad, edge if V < 3 else lambda a: edge(a) * (1 - .17 * math.exp(-((a - .42) / .20) ** 2) * (abs(a) < 1)),  lambda a, th: .004 if V < 4 else .006 + .010 * math.sin(min(1, th) * 2.2) * (.55 + .45 * math.cos(a - .5)) + .0016 * math.sin(a * 26 + th * 5), toon('hair', '#3b3431', '#272120'), thick=.006)
    else:      # 아주머니 파마. 짧게 말아 뭉친 것
        hr = toon('hair', '#4a332a', '#2f1f1c'); G = random.Random(5); PM = [('b', hc + Vector((0, .010, .008)), (.120 * q0, .116 * q0, .130 * q0))]; e2 = lambda a: 1.02 + .86 * ss(abs(a), .60, .95) + .16 * ss(abs(a), 1.6, 2.4)
        for i in range(210):
            z = 1 - (i + .5) / 210 * 1.70; th = math.acos(max(-1, z)); az = (i * 2.39996) % TAU - math.pi
            if th > e2(az): continue
            d = Vector((math.sin(az) * math.sin(th), -math.cos(az) * math.sin(th), math.cos(th))); PM.append(('b', hc + Vector((d.x * .130 * q0, d.y * .125 * q0 + .008, d.z * .142 * q0)), G.uniform(.019, .026)))
        flesh('perm', PM, hr, .0042, 1, .7)
    if V in (1, 4):      # 안경, 덜 자른 머리
        gl = toon('glas', '#2a2a2e', '#1a1a1e')
        for s in (-1, 1): tube([(s * (.046 + .030 * math.cos(a)), -.100 * K - .012 + .012 * abs(math.cos(a)), C + .078 * K + .023 * math.sin(a)) for a in [i * TAU / 24 for i in range(25)]], .0026, gl, 8); tube([(s * .076, -.100 * K, C + .080 * K), (s * .128, -.03, C + .092 * K), (s * .134, .01, C + .094 * K)], .0024, gl, 6, smooth=2)
        tube([(-.017, -.100 * K - .012, C + .082 * K), (0, -.100 * K - .016, C + .085 * K), (.017, -.100 * K - .012, C + .082 * K)], .0024, gl, 6, smooth=2)
    # 챙 달린 운동모자. 햇빛에 바랜 초록
    cp, cb = toon('cap', *(('#3f7a55', '#295241') if V == 0 else ('#c8382f', '#8e2228') if V == 6 else ('#7d8288', '#565b66') if V == 8 else ('#2a2c34', '#191a20'))), toon('capb', '#e8dfc6', '#b8a890')
    def cap(u, v): a = (u - .5) * TAU; th = v * (1.30 + .16 * (1 - math.cos(a)) * .5); d = Vector((math.sin(a) * math.sin(th), -math.cos(a) * math.sin(th), math.cos(th))); o = .012 + .010 * math.sin(th) + .0016 * abs(math.sin(a * 3)); return hc + Vector((d.x * (rad[0] + o), d.y * (rad[1] + o), d.z * (rad[2] + o * 1.5) + .006))
    if V in (0, 2, 6, 8): loop(cap, 72, 30, cp, .005); ball((.010, .010, .006), hc + Vector((0, 0, rad[2] + .026)), cp, sub=3)
    def brim(u, v): a = (u - .5) * 2.15; th = 1.30 + .08 * (1 - math.cos(a)); d = Vector((math.sin(a) * math.sin(th), -math.cos(a) * math.sin(th), math.cos(th))); p = hc + Vector((d.x * (rad[0] + .020), d.y * (rad[1] + .020), d.z * (rad[2] + .024) + .006)); return p + Vector((math.sin(a) * .020 * v, -.082 * v * math.cos(a * .62), -.012 * v - .020 * v * (abs(a) / 1.07) ** 2))
    if V in (0, 2, 6, 8): sheet(brim, 40, 10, cp, .005)
    for o in set(bpy.data.objects) - A0: o.data.transform(Matrix.Translation((0, Y, 0))) if o.type == 'MESH' else None
    mark('Head'); tube([(0, Y + .022, C + .05), (0, Y + .010, C - .02), (0, Y - .006, C - .10)], lambda t: .047 + .010 * max(0, t - .5) * 2, sk, 24); mark(neck(.965, 1.03))
    # 몸통. 배가 나오고 앞으로 숙임
    bd = body(.44, .54, .60, .74); L = lambda z: -.175 * ss(z, .36, 1.02) ** 1.15 if V < 5 else 0
    def T(u, z, ex=0): p = TR(u, z, ex); return p + Vector((0, L(z), 0))
    TR = ring([(.340, .165, -.140, .150), (.40, .178, -.176, .150), (.48, .180, -.186, .142), (.58, .176, -.172, .136), (.70, .178, -.146, .134), (.80, .184, -.126, .130), (.88, .180, -.106, .120), (.945, .142, -.084, .104), (.985, .084, -.064, .084), (1.000, .062, -.054, .072)], 2.35)
    if V >= 5: TR = ring([(.235, .176, -.106, .150), (.300, .176, -.110, .166), (.340, .172, -.112, .166), (.40, .172, -.116, .156), (.48, .172, -.118, .138), (.58, .168, -.118, .124), (.70, .176, -.118, .126), (.80, .186, -.116, .130), (.88, .184, -.104, .122), (.945, .146, -.084, .104), (.985, .084, -.064, .084), (1.000, .062, -.054, .072)], 2.35)
    if V in TEEN: TR = ring([(z, x * (W + ((.10, .07)[V - 15] if z < .45 else (.05, .04)[V - 15] if z < .5 else 0) if z < .97 else 1), a * (D if z < .97 else 1) + ((.022, -.020)[V - 15] if z < .6 else 0) * (1 - z), b * (D if z < .97 else 1) + (.014 if V == 16 and z < .5 else 0)) for z, x, a, b in ((.235, .214, -.128, .190), (.300, .210, -.128, .190), (.340, .204, -.126, .184), (.40, .194, -.122, .168), (.48, .182, -.118, .146), (.58, .170, -.116, .126), (.70, .176, -.118, .126), (.80, .186, -.116, .130), (.88, .184, -.104, .122), (.945, .146, -.084, .104), (.985, .084, -.064, .084), (1.000, .062, -.054, .072))], 2.35)
    def plaid(g, u, v, a, b):
        x, y = g.math('FRACT', u * 22), g.math('FRACT', v * 11); s1, s2 = g.step(x, .34, .30), g.step(y, .34, .30); t = g.step(g.math('ABSOLUTE', x - .67), .035, .02); k = g.step(g.math('ABSOLUTE', y - .67), .035, .02)
        c = g.mix(g.mix(a, '#7f9fc2', s1 * .55), '#6f8fb6', s2 * .55); c = g.mix(g.mix(c, '#b4523f', t * .7), '#b4523f', k * .7); return c, g.mix(c, '#8d7f9c', 1, 'MULTIPLY')
    sh, ve, vb, btn = *((toon('plaid', '#e8e2d2', '#b3a7a8', plaid), toon('vest', '#8a7a58', '#5f523f'), toon('vbind', '#6d5f43', '#4a3e30')) if V == 0 else (toon('plaid', '#5c6270', '#3c4150'), toon('vest', '#6b7280', '#464c5c'), toon('vbind', '#c8cad0', '#8c909c')) if V == 1 else (toon('plaid', '#e8a8b0', '#b87888'), toon('vest', '#c8342c', '#8c2028'), toon('vbind', '#a02820', '#6c1a20')) if V == 3 else (toon('plaid', '#dfe7ee', '#a9b4c8'), toon('vest', '#5f6f62', '#3f4c47'), toon('vbind', '#4a584e', '#303a36')) if V == 4 else (toon('plaid', '#d8d4c8', '#a09aa4'), toon('vest', '#2c3a5e', '#1c263f'), toon('vbind', '#1c2640', '#121a2c'))), toon('btn', '#d8c79a', '#a08a62'); fo = lambda p, u: p + Vector((math.sin(u * TAU), -math.cos(u * TAU), 0)) * fold(p, .0045, 1, 6)
    if V in (5, 12): sh, vb = toon('plaid', '#f6f2e8', '#c2bbc6', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#e3dcda', k), g.mix(b, '#aca4b4', k)))(g.step(g.math('ABSOLUTE', g.math('FRACT', u * 46) - .5), .14, .12) * .7)), toon('vbind', '#e4ddcf', '#a89fae')
    if V == 6: sh, vb = toon('plaid', '#f3efe4', '#bfb8c4', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#2f4f8f', k), g.mix(b, '#20335f', k)))(g.step(g.math('ABSOLUTE', g.math('FRACT', v * 9) - .5), .16, .14))), toon('vbind', '#2f4f8f', '#20335f')
    if V == 7: sh, vb = toon('plaid', '#e9a3b4', '#b87390', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#fbf0e6', k), g.mix(b, '#cbb4c0', k)))(g.step(g.cell(9.0, v=g.sc((1, 1, 1)), rand=.5), .16, .13))), toon('vbind', '#fbf0e6', '#c8b6bf')
    if V == 8: sh, ve, vb = toon('plaid', '#e2d6b8', '#a99a90', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#b9875a', k), g.mix(b, '#7d5a4a', k)))(g.step(g.math('ABSOLUTE', g.math('FRACT', u * 16) - .5), .10, .08))), toon('vest', '#4e6b52', '#33483f'), toon('vbind', '#3a5140', '#26352e')
    if V == 9: sh, ve, vb = toon('plaid', '#8fb0dc', '#6479ab', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#f6efe2', k), g.mix(b, '#b9b4cc', k)))(g.step(g.cell(7.0, v=g.sc((1, 1, 1)), rand=.8), .13, .11))), toon('vest', '#e3b23a', '#a87a2c'), toon('vbind', '#c4452f', '#8c2c28')
    if V == 10: sh, ve, vb = toon('plaid', '#a9d2c4', '#7297a0', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#f7f1e4', k), g.mix(b, '#b9b2c4', k)))(g.step(g.math('ABSOLUTE', g.math('FRACT', v * 13) - .5), .15, .13))), toon('vest', '#f0dca6', '#b99a78', lambda g, u, v, a, b: (lambda k, q: (g.mix(g.mix(a, '#e08a5a', k * .55), '#e08a5a', q * .55), g.mix(g.mix(b, '#a4604c', k * .55), '#a4604c', q * .55)))(g.step(g.math('FRACT', u * 9), .5, .49), g.step(g.math('FRACT', v * 12), .5, .49))), toon('vbind', '#d8703f', '#97482f')
    if V == 13: sh, vb = toon('plaid', '#f6e3da', '#bfa7b0', lambda g, u, v, a, b: (lambda k, q: (g.mix(g.mix(a, '#d8607c', k), '#7fae86', q), g.mix(g.mix(b, '#97415f', k), '#587a6c', q)))(g.step(g.cell(15.0, v=g.sc((1, 1, 1)), rand=.75), .27, .23), g.step(g.cell(21.0, v=g.sc((1, 1, 1)), rand=.9), .17, .14))), toon('vbind', '#f8f0e6', '#c2b6bf')
    if V == 14: sh, ve, vb = toon('plaid', '#a9d2c4', '#7297a0', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#f7f1e4', k), g.mix(b, '#b9b2c4', k)))(g.step(g.math('ABSOLUTE', g.math('FRACT', v * 13) - .5), .15, .13))), toon('vest', '#f0dca6', '#b99a78', lambda g, u, v, a, b: (lambda k, q: (g.mix(g.mix(a, '#e08a5a', k * .55), '#e08a5a', q * .55), g.mix(g.mix(b, '#a4604c', k * .55), '#a4604c', q * .55)))(g.step(g.math('FRACT', u * 9), .5, .49), g.step(g.math('FRACT', v * 12), .5, .49))), toon('vbind', '#d8703f', '#97482f')
    if V == 11:      # 붓으로 빨갛게 칠한 티. 붓 자국이 남고 군데군데 허옇게 비침
        def bru(g, u, v, a, b): n1, n2 = g.noise(5, 3, v=g.sc((3, 3, .8))), g.noise(26, 2, v=g.sc((1.6, 1.6, .22))); k = g.step(n1 * .62 + n2 * .38, .50, .60); q = g.step(n1 * .3 + n2 * .7, .62, .67); return g.mix(g.mix(a, '#e2604f', k), '#f0a294', q * .8), g.mix(g.mix(b, '#a43a44', k), '#b46a72', q * .8)
        sh, vb = toon('plaid', '#d3342a', '#962331', bru), toon('vbind', '#df5a4a', '#a03a42')
    if V in TEEN: sh, vb = toon('plaid', '#f6f3ea', '#c3bfcd'), toon('vbind', '#fbf8f0', '#cdc9d4')      # 하복. 흰 반팔에 이름표
    if V == 17: sh, vb = toon('plaid', '#d9a08c', '#a56a68', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#c98a78', k * .5), g.mix(b, '#93585b', k * .5)))(g.step(g.noise(90, 2, v=g.sc((1, 1, 1))), .55, .45))), toon('vbind', '#f7f2ea', '#c3bbc6')      # 살구색 투피스
    if V == 18: sh, vb = toon('plaid', '#f2f4f6', '#b9c0d2', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#c9d5e6', k * .8), g.mix(b, '#98a4bf', k * .8)))(g.step(g.math('ABSOLUTE', g.math('FRACT', u * 40) - .5), .09, .06))), toon('vbind', '#fbfbfa', '#c6c9d6')      # 줄이 가늘게 든 와이셔츠
    z0 = .34 if V < 5 else .285 if V in TEEN else .245; loop(lambda u, v: fo(T(u, z0 + (.998 - z0) * v), u), 84, 54, sh, .004)
    if V >= 5: loop(lambda u, v: T(u, .972 + .020 * v, .007), 60, 4, vb, .004)
    if V in TEEN:
        ptn, tg = toon('ptn', '#e4e0d6', '#aaa6b6'), toon('tag', '#2f7d58', '#1f563f') if V == 15 else toon('tag', '#d8b23a', '#a07c2a'); fr = lambda u, v, ex=0, w=.030: fo(T(((u - .5) * w / max(.2, W)) % 1, .292 + .670 * v, .0055 + ex), (u - .5) * w)
        sheet(lambda u, v: fr(u, v), 6, 40, vb, .002); [ball((.0062, .0036, .0062), fr(.5, z, .0045), ptn, sub=2) for z in (.12, .30, .48, .66, .84)]
        for s in (-1, 1): sheet(lambda u, v, s=s: T((s * (.010 + .100 * u)) % 1, 1.000 - (.050 + .010 * math.sin(u * 3.0)) * v * (1 - u * .35), .013 + .008 * v), 10, 6, vb, .004)
        pc = lambda u, v, ex=0: fo(T((.118 + (u - .5) * .100) % 1, .745 + .105 * v, .006 + ex), .118 + (u - .5) * .1); sheet(lambda u, v: pc(u, v, .003 * math.sin(u * math.pi)), 10, 8, sh, .003); tube([pc(i / 12, 1, .002) for i in range(13)], .0018, ptn, 5); sheet(lambda u, v: pc(.14 + .72 * u, 1.10 + .24 * v, .004), 8, 3, tg, .003); sheet(lambda u, v: pc(.24 + .52 * u, 1.16 + .12 * v, .0085), 8, 3, toon('tagw', '#f7f3e4', '#c4bfc8'), .001)
        if V == 15:      # 한쪽 어깨에만 멘 납작한 가방
            bg, bt, bk = toon('bag', '#2c3f6a', '#1b2745'), toon('bagt', '#d2572f', '#933a26'), toon('buckl', '#1c1e26', '#111218')
            with rec() as r: box((.250, .110, .330), (0, 0, 0), bg, bev=.040, seg=4); box((.196, .036, .180), (0, .062, -.058), bg, bev=.016, seg=3); tube([(-.086, .083, .030), (0, .088, .026), (.086, .083, .030)], .0034, bk, 6); box((.030, .010, .020), (.030, .088, .016), bt, bev=.003); tube([(-.100, .040, .120), (0, .064, .150), (.100, .040, .120)], .0040, bk, 6); tube([(-.030, -.02, .160), (0, -.02, .186), (.030, -.02, .160)], .0070, bk, 8, smooth=3)
            move(r.o, (.040, .176, .640), (.06, 0, -.10)); st_ = [(.110, .120, .800), (.128, .060, .925), (.126, -.020, .938), (.126, -.086, .860), (.134, -.096, .740), (.140, -.050, .600), (.138, .060, .520), (.120, .128, .510)]; tube(st_, .0125, bg, 10, smooth=6, flat=.34)
    for s in (-1, 1) if V < 5 else (): sheet(lambda u, v, s=s: Vector((s * (.006 + math.sin(u * 2.5) * (.058 + .034 * v)), L(1.0) + .012 - math.cos(u * 2.5) * (.056 + .034 * v), 1.004 - .034 * v)), 20, 6, sh, .004)
    if V == 17:      # 재킷 앞섶. 흰 블라우스 깃, 금단추 셋, 주머니 뚜껑, 브로치랑 진주 목걸이
        gd, pr, dk = toon('gold', '#e4c25c', '#a3823c'), toon('pearl', '#f7f1ea', '#c4bcc8'), toon('jkb', '#c08270', '#8c5457'); J_ = lambda x, z, ex=0: fo(T((x / .52) % 1, z, .006 + ex), x / .52)
        sheet(lambda u, v: J_((u - .5) * (.004 + .118 * ss(v, 0, 1) ** .8), .735 + .250 * v, .003), 12, 16, vb, .003)
        for s in (-1, 1):
            sheet(lambda u, v, s=s: J_(s * (.002 + .062 * ss(v, 0, 1) ** .85 + (.048 * math.sin(min(1, v * 1.15) * math.pi) ** .7 + .004) * u), .725 + .258 * v, .008 + .007 * math.sin(u * math.pi)), 8, 18, sh, .005)
            tube([J_(s * (.006 + .062 * ss(i / 16, 0, 1) ** .85 + .048 * math.sin(min(1, i / 16 * 1.15) * math.pi) ** .7), .725 + .258 * i / 16, .013) for i in range(17)], .0022, dk, 6)
            sheet(lambda u, v, s=s: J_(s * (.062 + .090 * u), .425 - .036 * v, .010 + .004 * math.sin(u * math.pi)), 10, 4, sh, .005); tube([J_(s * (.062 + .090 * i / 10), .389, .013) for i in range(11)], .0020, dk, 6)
        tube([J_(.004, .725 - .475 * i / 24, .007) for i in range(25)], .0030, dk, 6); [ball((.0105, .006, .0105), J_(.014, z, .013), gd, sub=3) for z in (.675, .565, .455)]
        [ball((.0062, .0062, .0062), J_(.056 * math.sin(a), .966 - .030 * math.cos(a), .010), pr, sub=2) for a in [(i - 8) / 8 * 1.45 for i in range(17)]]
        bq = J_(-.098, .815, .016); ball((.0085, .006, .0085), bq, pr, sub=2); [ball((.0062, .004, .0090), bq + Vector((math.sin(a) * .0145, .001, math.cos(a) * .0145)), gd, sub=2) for a in [i * TAU / 6 for i in range(6)]]
    if V == 18:      # 반팔 와이셔츠에 넥타이. 가슴 주머니에 볼펜
        ti, ptn = toon('tie', '#2f4a86', '#1e2f5c', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#c8505a', k), g.mix(b, '#8a3444', k)))(g.step(g.math('ABSOLUTE', g.math('FRACT', v * 9 + u * 1.4) - .5), .12, .09))), toon('ptn', '#e4e6ea', '#a9aebf')
        sheet(lambda u, v: fo(T(((u - .5) * .058) % 1, .30 + .66 * v, .0055), 0), 5, 36, vb, .002); [ball((.0056, .0034, .0056), fo(T(0, z, .010), 0), ptn, sub=2) for z in (.36, .46)]
        sheet(lambda u, v: T((((u - .5) * (.046 + .060 * math.sin(min(1, v * 1.22) * 2.2))) / 1.0) % 1, .972 - .40 * v, .0120 + .003 * math.sin(v * 5)), 12, 26, ti, .004); ball((.0175, .012, .0150), T(0, .978, .016), ti, sub=3)
        for s in (-1, 1): sheet(lambda u, v, s=s: T((s * (.010 + .105 * u)) % 1, 1.000 - (.052 + .010 * math.sin(u * 3.0)) * v * (1 - u * .35), .013 + .009 * v), 10, 6, vb, .004)
        pc = lambda u, v, ex=0: fo(T((.118 + (u - .5) * .100) % 1, .735 + .105 * v, .006 + ex), .118 + (u - .5) * .1); sheet(lambda u, v: pc(u, v, .003 * math.sin(u * math.pi)), 10, 8, sh, .003); tube([pc(i / 12, 1, .002) for i in range(13)], .0018, ptn, 5); tube([pc(.70, .55, .006), pc(.70, 1.22, .007)], .0034, toon('pen', '#22356a', '#141f42'), 8)
    from mathutils.bvhtree import BVHTree
    if V in (3, 9, 10, 14):      # 앞치마
        AP = lambda u, v, ex=0: T(((u - .5) * (.42 - .17 * ss(v, .52, .74))) % 1, .36 + .52 * v, .014 + ex); sheet(lambda u, v: AP(u, v) + Vector((0, .005 * math.sin(u * 19) * (1 - v), 0)), 50, 40, ve, .005); pk = lambda u, v: AP(.22 + u * .56, .16 + v * .26, .008); sheet(pk, 24, 8, ve, .004); tube([pk(u / 20, 1) for u in range(21)], .0032, vb, 6); loop(lambda u, v: T(u, .600 + .028 * v, .020), 72, 3, vb, .004)
        for s in (-1, 1): tube([AP(.5 + s * .47, 1), T((s * .085) % 1, .930, .012), (s * .070, L(1.0) - .020, 1.002), (s * .060, L(1.0) + .060, 1.010)], .0080, vb, 8, smooth=3)
    for s in (-1, 1) if V not in (3, 5, 6, 7, 9, 10, 11, 12, 13, 14, 15, 16, 17, 18) else ():      # 주머니 많은 조끼
        vf = lambda u, v, s=s, ex=0: (lambda uu: T(uu if s > 0 else 1 - uu, .400 + .565 * v, .010 + ex))(.050 + .035 * ss(v, .6, 1) + u * (.450 - .035 * ss(v, .6, 1)))
        o = sheet(vf, 60, 50, ve); aa = Vector((s * .19, L(.88) + .005, .865)); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.delete(bm, geom=[q for q in bm.verts if ((q.co.y - aa.y) / .074) ** 2 + ((q.co.z - aa.z) / .088) ** 2 < 1 and q.co.x * s > .10], context='VERTS'); bm.to_mesh(o.data); bm.free(); md = o.modifiers.new('s', 'SOLIDIFY'); md.thickness = .009; md.offset = 1; apply(o); tube([vf(0, v / 30, ex=.008) for v in range(31)], .0070, vb, 8)
        if V == 4: [ball((.0065, .004, .0065), vf(-.002, z, ex=.018), btn, sub=2) for z in (.12, .30, .48, .66)] if s > 0 else None; continue
        for z0, z1 in ((.10, .34), (.56, .74)): sheet(lambda u, v, z0=z0, z1=z1: vf(.13 + .26 * u, z0 + (z1 - z0) * v, ex=.016 + .006 * math.sin(u * math.pi) * math.sin(v * math.pi)), 14, 10, ve, .004); sheet(lambda u, v, z1=z1: vf(.12 + .28 * u, z1 - .035 + .05 * v, ex=.026), 14, 4, ve, .004); ball((.0055, .004, .0055), vf(.26, z1 - .015, ex=.032), btn, sub=2)
    if V == 4:      # 넥타이, 품에 든 출석부
        ti, tk = toon('tie', '#7a2f38', '#521f2c'), toon('book', '#23262e', '#14161c'); sheet(lambda u, v: T((((u - .5) * (.050 + .055 * math.sin(min(1, v * 1.25) * 2.2))) / 1.0) % 1, .975 - .33 * v, .0065), 12, 24, ti, .004); ball((.018, .012, .015), T(0, .982, .012), ti, sub=3)
        for s in (-1, 1): sheet(lambda u, v, s=s: T((s * (.012 + .085 * u)) % 1, .996 - .045 * v * (1 - u * .6), .012 + .006 * v), 8, 6, sh, .004)
    mark(bd); SH, EL, WR = (.178, L(.90) + .008, .905), (.268, L(.90) - .085, .655), (.150, L(.90) - .300, .640)
    if V == 5: SH, EL, WR = (.180, -.012, .900), (.352, -.066, 1.005), (.232, -.092, 1.190)      # 베개를 끌어안은 팔
    if V >= 6: SH, EL, WR = (.180 * W, -.006, .902), (.236 * W, .012, .668), (.258 * W, -.030, .440)      # 서서 늘어뜨린 팔
    for s in (-1, 1): arm(s, (s * SH[0], *SH[1:]), (s * EL[0], *EL[1:]), (s * WR[0], *WR[1:]), .066 * (.80 if V == 15 else 1), .050 * (.86 if V == 15 else 1), sh, sk, .0060, sh, s * 3 + 4, 1.15 if V < 5 else .55 if V == 5 else .40, 1.18, short=.86 if V < 5 else .40 if V == 5 else .86 if V in TEEN else .72, hd=(-s * .25, -1, -.12) if V < 5 else (-s * .62, -.10, .78) if V == 5 else None, up=(-s * .25, 0, 1) if V < 5 else (-s * .78, .10, -.62) if V == 5 else (0, -1, 0))
    if V == 5:      # 왕골 돗자리, 납작한 베개
        def weave(g, u, v, a, b): y = g.math('FRACT', v * 90); k = g.step(y, .5, .3); c = g.mix(a, '#b98f4e', k * .35); e = g.step(g.math('ABSOLUTE', u - .5), .455, .449); q = g.step(g.math('ABSOLUTE', g.math('ABSOLUTE', u - .5) - .40), .008, .004); c = g.mix(g.mix('#9c3f38', c, e), '#4f7a5a', q * .8); return c, g.mix(c, '#7d6a78', 1, 'MULTIPLY')
        mt = toon('mat', '#dcbf82', '#a08258', weave); sheet(lambda u, v: Vector(((u - .5) * .94, -.1335, -.55 + 1.96 * v)), 20, 40, mt, .006); mark('Root')
        pl, pe = toon('pill', '#7f9cc4', '#56698f'), toon('pile', '#f3eee2', '#b8b0bc'); box((.44, .070, .235), (0, -.108, 1.165), pl, bev=.032, seg=5); [box((.050, .074, .240), (s * .200, -.108, 1.165), pe, bev=.024, seg=4) for s in (-1, 1)]; mark('Root')
    if V == 4:
        with rec() as r: box((.235, .022, .315), (0, 0, 0), tk, bev=.006, seg=2); box((.222, .016, .302), (.004, .0, .0), toon('page', '#efe9da', '#bdb4ac'), bev=.002); box((.105, .003, .045), (0, -.0125, .075), toon('labl', '#e9e2cc', '#b8ac98'), bev=.001); box((.012, .024, .316), (-.110, 0, 0), toon('bkb', '#8a2f2f', '#5c1f22'), bev=.003)
        move(r.o, (.01, WR[1] - .012, .705), (-.34, .05, .06)); mark('ArmLL')      # 왼손에 붙어서 팔을 내리면 같이 내려감
    # 바지, 무릎, 슬리퍼. 상에 가려서 간단히
    pt = toon('pants', '#6f7482', '#4b4f61') if V in TEEN else toon('pants', '#5b4a58', '#3a2e40') if V == 17 else toon('pants', '#3f4454', '#272b3a') if V == 18 else toon('pants', '#54524c', '#393744') if V < 5 else toon('pants', '#c0ad86', '#8d7a68') if V == 6 else toon('pants', '#48608f', '#30406a') if V == 7 else toon('pants', '#6a6f86', '#464962') if V in (10, 11, 14) else toon('pants', '#cbb894', '#97826f') if V == 13 else toon('pants', '#5a5752', '#3c3a3c') if V == 8 else toon('pants', '#6d4a78', '#472f55', lambda g, u, v, a, b: (lambda k, q: (g.mix(g.mix(a, '#e58aa4', k), '#f3e6b8', q), g.mix(g.mix(b, '#a45c86', k), '#b4a48c', q)))(g.step(g.cell(9.0, v=g.sc((1, 1, 1)), rand=.9), .20, .17), g.step(g.cell(9.0, v=g.sc((1, 1, 1)), rand=.9), .07, .05))) if V == 9 else toon('pants', '#5f7fae', '#3f5480', lambda g, u, v, a, b: (lambda c: (c, g.mix(c, '#7a7f9f', 1, 'MULTIPLY')))(g.mix(a, '#e6e2d4', g.step(g.math('ABSOLUTE', g.math('FRACT', u * 9) - .5), .10, .03)))); sl = toon('slip', *(('#d9566c', '#97364f') if V == 14 else ('#2b3c66', '#1a2644') if V == 16 else ('#3b3530', '#272220')))
    for s in (-1, 1):
        hx = s * .095 * W; kn = Vector((s * .205, -.330, .335)); an = Vector((s * .190, -.235, .070 - (.15 if V else 0)));
        if V >= 4 : kn = Vector((s * .102 * W, -.004, .005)); an = Vector((s * .100 * W, .022, -.385))
        if V == 5: kn = Vector((s * .118, -.030, -.010)); an = Vector((s * .140, -.040, -.395))
        sleeve([(hx, .020, .395), Vector((hx, .02, .395)).lerp(kn, .5) + Vector((0, 0, .012)), kn, kn.lerp(an, .5), an], lambda t: (.098 - .034 * t) * (.5 + .5 * W) if V in TEEN else .098 - .034 * t, pt, .0060, 48, 50, s * 5, ((.52, .09, .008), (.93, .06, .006))); mark(leg(s, .29, .41, -.05, .06) if V == 4 or V >= 6 else 'Hips')
        if V == 15:      # 때 탄 운동화
            with rec() as r: shoe(0, '#e9e4d8', '#aaa2ae', None, s)
            [o.data.transform(Matrix.Scale(1.36, 4)) for o in r.o]; move(r.o, (an.x, an.y - .012, -.44), (0, 0, -s * .06)); mark('Foot' + side(s)); continue
        with rec() as r: ball((.046, .112, .034), (0, -.055, .040), toon('sock', *(('#7c3040', '#521f33') if V == 13 else ('#2b262d', '#19161d') if V in (17, 18) else ('#f0b7a8', '#b9838a') if V in MOM else ('#f4f0e6', '#bcb4be') if V == 16 else ('#cfc8b8', '#978f92'))), sub=3); V == 16 and [tube([(-math.cos(i / 14 * math.pi) * .0600, -.082 - .022 * k, .022 + math.sin(i / 14 * math.pi) ** .8 * (.0665 - .005 * k)) for i in range(2, 13)], .0036, toon('slw', '#f3efe4', '#b8b2bc'), 6, 3) for k in (0, 1)]; P = ring([(.002, .052, -.170, .062), (.026, .054, -.172, .064)], 2.6); V == 13 and (box((.050, .046, .040), (0, .030, .018), toon('sock', '#7c3040', '#521f33'), bev=.006), sheet(lambda u, v: Vector((-math.cos(u * math.pi) * .036, -.040 - .050 * v, .058 + math.sin(u * math.pi) * (.020 - .010 * v))), 16, 6, sk, .003), ball((.013, .006, .008), (0, -.112, .066), toon('buck', '#e2c05a', '#a5823c'), sub=2)); V in (5, 10, 11, 12, 13, 17, 18) or loop(lambda u, v: P(u, .002 + .024 * v), 40, 3, sl, .003); V in (5, 10, 11, 12, 13, 17, 18) or sheet(lambda u, v: Vector((-math.cos(u * math.pi) * .056, -.062 - .070 * v, .020 + math.sin(u * math.pi) ** .8 * (.062 - .016 * v))), 24, 8, sl, .006)
        if V == 5: move(r.o, (an.x, an.y - .045, an.z - .010), (1.42, 0, s * .16)); mark('Hips'); continue
        move(r.o, (an.x, an.y, -.44 if V >= 4 else -.15 if V else 0), (0, 0, s * (.12 if V >= 4 else .22))); mark('Foot' + side(s) if V >= 4 else 'Hips')
    ball((.150 * W, (.116 if V in TEEN else .130) * D, .070), (0, .022 if V in TEEN else .03, .345), pt, sub=3) if V != 5 else [ball((.088, .084, .088), (s * .076, .050, .322), pt, sub=3) for s in (-1, 1)]; mark('Hips')
    # 앉은뱅이 의자
    if V == 5: return 1.35, C, K, bones((0, .02, .36), (0, 0, .50), (0, 0, .68), (0, 0, .99), (SH, EL, WR), ((.095, .02, .39), (.118, -.030, -.010), (.140, -.040, -.395)))
    if V >= 6: return 1.35, C, K, bones((0, .02, .36), (0, 0, .50), (0, 0, .68), (0, 0, .99), (SH, EL, WR), ((.095 * W, .02, .39), (.102 * W, -.004, .005), (.100 * W, .022, -.385)))
    if V == 4: return 1.35, C, K, bones((0, .02, .36), (0, L(.5), .50), (0, L(.68), .68), (0, Y * .6, .99), (SH, EL, WR), ((.095, .02, .39), (.102, -.004, .005), (.100, .022, -.385)))
    if V: mark('Root') if False else None; return 1.35, C, K, bones((0, .02, .36), (0, L(.5), .50), (0, L(.68), .68), (0, Y * .6, .99), (SH, EL, WR), ((.095, .02, .39), (.205, -.33, .335), (.190, -.235, -.08)))
    st = toon('stool', '#c43a30', '#8a2430'); cyl(.150, .024, (0, .045, .268), st, bev=.008); [tube([(math.cos(a) * .10, .045 + math.sin(a) * .10, .262), (math.cos(a) * .15, .045 + math.sin(a) * .15, .004)], .013, st, 10) for a in (.78, 2.35, 3.92, 5.49)]; mark('Root')
    return 1.35, C, K, bones((0, .02, .36), (0, L(.5), .50), (0, L(.68), .68), (0, Y * .6, .99), (SH, EL, WR), ((.095, .02, .39), (.205, -.33, .335), (.190, -.235, .07)))


if __name__ == '__main__':
    A = args(); prev = A[0] == 'preview'; reset(); w = [a for a in A if a.startswith('ajeo')][0]; V = {'ajeo': 0, 'ajeo2': 1, 'ajeo3': 2, 'ajeo4': 3, 'ajeo5': 4, 'ajeo6': 5, 'ajeo7': 6, 'ajeo8': 7, 'ajeo9': 8, 'ajeo10': 9, 'ajeo11': 10, 'ajeo12': 11, 'ajeo13': 12, 'ajeo14': 13, 'ajeo15': 14, 'ajeo16': 15, 'ajeo17': 16, 'ajeo18': 17, 'ajeo19': 18}[w]; H, C, K, J = ajeo()
    if prev:
        outline([o for o in bpy.data.objects if o.type == 'MESH']); p = A[-1]
        for v, a in {'': ((-1.5, 2.3, 1.9), (0, 0, .42), 40, (760, 800), (-.65, .70, .75)), '_back': ((1.9, 1.2, .5), (0, 0, .42), 46, (760, 800), (.65, .70, .75)), '_front': ((-.35, .9, -1.3), (0, 0, .05), 46, (760, 800), (-.65, .70, .15))}.items() if V == 5 else {'': ((-1.1, -2.6, 1.15), (0, -.1, .72 if V < 4 else .45), 30 if V < 4 else 44, (760, 800), (-.65, -.70, .75)), '_back': ((.9, 2.1, 1.3), (0, 0, .95), 26, (760, 800), (-.65, .70, .75)), '_front': ((-.12, -1.9, 1.22), (0, -.1, 1.02), 24, (760, 800), (-.65, -.70, .75))}.items(): shoot(p.replace('.png', v + '.png'), *a)
    else:
        dress(C, K); o = join(w); bake(o, w, 2048, 8, floor=False, kinds=(('EMIT', '_e1', 'C', 1, 94), ('EMIT', '_e2', 'S', 1, 94))); finish(o, C); o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new(w)); o.data.polygons.foreach_set('material_index', [0] * len(o.data.polygons)); k = {15: .872, 16: .945}.get(V, 1)      # 중학생은 어른보다 작음. 바닥(-.44)에 붙인 채로 줄임
        if k != 1: M = Matrix.Translation((0, 0, -.44)) @ Matrix.Scale(k, 4) @ Matrix.Translation((0, 0, .44)); o.data.transform(M); J = {n: (M @ Vector(h), M @ Vector(t), p) for n, (h, t, p) in J.items()}
        a = rig(w, J, o); export(w, [a, o], arm=True)
