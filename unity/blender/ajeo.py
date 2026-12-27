# 달고나 아저씨. 낮은 의자에 앉아 상 위로 몸을 숙임. 운동모자에 조끼, 걷어 올린 체크 셔츠
# 미리 보기: PV=폴더 ./run.sh ajeo.py ajeo   뽑기: ./run.sh ajeo.py ajeo   얼굴 그림: python -X utf8 ajeo_face.py
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from folk import *
import folk


V = 0      # 0 달고나 아저씨, 1 피시방 손님(회색 점퍼, 안경), 2 피시방 사장님(남색 조끼, 검은 모자), 3 분식집 아주머니, 4 담임 선생님(서 있음), 5 돗자리에 엎드린 아빠(세워 놓은 채로 만들고 게임에서 눕힘), 6 모자 쓰고 서 있는 아빠, 7 파마머리 아주머니(서 있음), 8 솜사탕 아저씨(회색 모자에 조끼, 서 있음), 9 슬러시랑 번데기 파는 아주머니(앞치마에 몸빼, 서 있음). 1, 2는 의자에 앉음
def ajeo():
    C = 1.035; K = 1.24; q0 = K / 1.17; SK, SS = ('#d99e6c', '#b06f4c') if V < 3 or V == 8 else ('#e8b184', '#c58862') if V in (4, 5, 6) else ('#efbd92', '#cf9270'); sk = toon('skin', SK, SS); Y = folk.FY = -.150 if V < 5 else 0   # 머리는 앞으로 나와 있음
    fa = toon('face', SK, SS, ball=(0, .07 + Y, C + .12), face=({3: 'ajeo4', 4: 'ajeo5', 5: 'ajeo6', 6: 'ajeo7', 7: 'ajeo8', 8: 'ajeo9', 9: 'ajeo10'}.get(V, 'ajeo'), C, .1 * K), cut=.07); A0 = set(bpy.data.objects)
    H2 = [(z, w * 1.05 + .006 * math.exp(-((z - .03) / .03) ** 2), a - .001, b) for z, w, a, b in HEAD]; headshape(C, H2, fa, nose=(.015, .016, .015, .070), k=2.35, scale=K); hc = Vector((0, .008, C + .122 * K))
    for s in (-1, 1):
        with rec() as r: ball((.014, .023, .031), (0, 0, 0), sk, sub=3); tube([(s * .0115, -.008, .014), (s * .0150, .005, .016), (s * .0150, .011, .002), (s * .0115, .001, -.013)], .0015, toon('earl', '#9c5a3c', '#7c4530'), 6, 6)
        move(r.o, (s * .126 * q0, .012, C + .092 * q0), (.10, 0, s * .40))
    rad = tuple(x * K for x in (.1070, .0985, .1190))
    def edge(a): b = abs(a); k = ss(b, .80, 1.05); q = ss(b, 1.46, 1.80); return (1.10 * (1 - k) + (1.40 + .24 * math.exp(-((b - 1.32) / .12) ** 2)) * k) * (1 - q) + (2.06 + .02 * math.sin(a * 21)) * q
    if V not in (3, 7, 9): bowl(hc, rad, edge if V < 3 else lambda a: edge(a) * (1 - .17 * math.exp(-((a - .42) / .20) ** 2) * (abs(a) < 1)),  lambda a, th: .004 if V < 4 else .006 + .010 * math.sin(min(1, th) * 2.2) * (.55 + .45 * math.cos(a - .5)) + .0016 * math.sin(a * 26 + th * 5), toon('hair', '#3b3431', '#272120'), thick=.006)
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
    def plaid(g, u, v, a, b):
        x, y = g.math('FRACT', u * 22), g.math('FRACT', v * 11); s1, s2 = g.step(x, .34, .30), g.step(y, .34, .30); t = g.step(g.math('ABSOLUTE', x - .67), .035, .02); k = g.step(g.math('ABSOLUTE', y - .67), .035, .02)
        c = g.mix(g.mix(a, '#7f9fc2', s1 * .55), '#6f8fb6', s2 * .55); c = g.mix(g.mix(c, '#b4523f', t * .7), '#b4523f', k * .7); return c, g.mix(c, '#8d7f9c', 1, 'MULTIPLY')
    sh, ve, vb, btn = *((toon('plaid', '#e8e2d2', '#b3a7a8', plaid), toon('vest', '#8a7a58', '#5f523f'), toon('vbind', '#6d5f43', '#4a3e30')) if V == 0 else (toon('plaid', '#5c6270', '#3c4150'), toon('vest', '#6b7280', '#464c5c'), toon('vbind', '#c8cad0', '#8c909c')) if V == 1 else (toon('plaid', '#e8a8b0', '#b87888'), toon('vest', '#c8342c', '#8c2028'), toon('vbind', '#a02820', '#6c1a20')) if V == 3 else (toon('plaid', '#dfe7ee', '#a9b4c8'), toon('vest', '#5f6f62', '#3f4c47'), toon('vbind', '#4a584e', '#303a36')) if V == 4 else (toon('plaid', '#d8d4c8', '#a09aa4'), toon('vest', '#2c3a5e', '#1c263f'), toon('vbind', '#1c2640', '#121a2c'))), toon('btn', '#d8c79a', '#a08a62'); fo = lambda p, u: p + Vector((math.sin(u * TAU), -math.cos(u * TAU), 0)) * fold(p, .0045, 1, 6)
    if V == 5: sh, vb = toon('plaid', '#f6f2e8', '#c2bbc6', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#e3dcda', k), g.mix(b, '#aca4b4', k)))(g.step(g.math('ABSOLUTE', g.math('FRACT', u * 46) - .5), .14, .12) * .7)), toon('vbind', '#e4ddcf', '#a89fae')
    if V == 6: sh, vb = toon('plaid', '#f3efe4', '#bfb8c4', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#2f4f8f', k), g.mix(b, '#20335f', k)))(g.step(g.math('ABSOLUTE', g.math('FRACT', v * 9) - .5), .16, .14))), toon('vbind', '#2f4f8f', '#20335f')
    if V == 7: sh, vb = toon('plaid', '#e9a3b4', '#b87390', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#fbf0e6', k), g.mix(b, '#cbb4c0', k)))(g.step(g.cell(9.0, v=g.sc((1, 1, 1)), rand=.5), .16, .13))), toon('vbind', '#fbf0e6', '#c8b6bf')
    if V == 8: sh, ve, vb = toon('plaid', '#e2d6b8', '#a99a90', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#b9875a', k), g.mix(b, '#7d5a4a', k)))(g.step(g.math('ABSOLUTE', g.math('FRACT', u * 16) - .5), .10, .08))), toon('vest', '#4e6b52', '#33483f'), toon('vbind', '#3a5140', '#26352e')
    if V == 9: sh, ve, vb = toon('plaid', '#8fb0dc', '#6479ab', lambda g, u, v, a, b: (lambda k: (g.mix(a, '#f6efe2', k), g.mix(b, '#b9b4cc', k)))(g.step(g.cell(7.0, v=g.sc((1, 1, 1)), rand=.8), .13, .11))), toon('vest', '#e3b23a', '#a87a2c'), toon('vbind', '#c4452f', '#8c2c28')
    z0 = .34 if V < 5 else .245; loop(lambda u, v: fo(T(u, z0 + (.998 - z0) * v), u), 84, 54, sh, .004)
    if V >= 5: loop(lambda u, v: T(u, .972 + .020 * v, .007), 60, 4, vb, .004)
    for s in (-1, 1) if V < 5 else (): sheet(lambda u, v, s=s: Vector((s * (.006 + math.sin(u * 2.5) * (.058 + .034 * v)), L(1.0) + .012 - math.cos(u * 2.5) * (.056 + .034 * v), 1.004 - .034 * v)), 20, 6, sh, .004)
    from mathutils.bvhtree import BVHTree
    if V in (3, 9):      # 앞치마
        AP = lambda u, v, ex=0: T(((u - .5) * (.42 - .17 * ss(v, .52, .74))) % 1, .36 + .52 * v, .014 + ex); sheet(lambda u, v: AP(u, v) + Vector((0, .005 * math.sin(u * 19) * (1 - v), 0)), 50, 40, ve, .005); pk = lambda u, v: AP(.22 + u * .56, .16 + v * .26, .008); sheet(pk, 24, 8, ve, .004); tube([pk(u / 20, 1) for u in range(21)], .0032, vb, 6); loop(lambda u, v: T(u, .600 + .028 * v, .020), 72, 3, vb, .004)
        for s in (-1, 1): tube([AP(.5 + s * .47, 1), T((s * .085) % 1, .930, .012), (s * .070, L(1.0) - .020, 1.002), (s * .060, L(1.0) + .060, 1.010)], .0080, vb, 8, smooth=3)
    for s in (-1, 1) if V not in (3, 5, 6, 7, 9) else ():      # 주머니 많은 조끼
        vf = lambda u, v, s=s, ex=0: (lambda uu: T(uu if s > 0 else 1 - uu, .400 + .565 * v, .010 + ex))(.050 + .035 * ss(v, .6, 1) + u * (.450 - .035 * ss(v, .6, 1)))
        o = sheet(vf, 60, 50, ve); aa = Vector((s * .19, L(.88) + .005, .865)); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.delete(bm, geom=[q for q in bm.verts if ((q.co.y - aa.y) / .074) ** 2 + ((q.co.z - aa.z) / .088) ** 2 < 1 and q.co.x * s > .10], context='VERTS'); bm.to_mesh(o.data); bm.free(); md = o.modifiers.new('s', 'SOLIDIFY'); md.thickness = .009; md.offset = 1; apply(o); tube([vf(0, v / 30, ex=.008) for v in range(31)], .0070, vb, 8)
        if V == 4: [ball((.0065, .004, .0065), vf(-.002, z, ex=.018), btn, sub=2) for z in (.12, .30, .48, .66)] if s > 0 else None; continue
        for z0, z1 in ((.10, .34), (.56, .74)): sheet(lambda u, v, z0=z0, z1=z1: vf(.13 + .26 * u, z0 + (z1 - z0) * v, ex=.016 + .006 * math.sin(u * math.pi) * math.sin(v * math.pi)), 14, 10, ve, .004); sheet(lambda u, v, z1=z1: vf(.12 + .28 * u, z1 - .035 + .05 * v, ex=.026), 14, 4, ve, .004); ball((.0055, .004, .0055), vf(.26, z1 - .015, ex=.032), btn, sub=2)
    if V == 4:      # 넥타이, 품에 든 출석부
        ti, tk = toon('tie', '#7a2f38', '#521f2c'), toon('book', '#23262e', '#14161c'); sheet(lambda u, v: T((((u - .5) * (.050 + .055 * math.sin(min(1, v * 1.25) * 2.2))) / 1.0) % 1, .975 - .33 * v, .0065), 12, 24, ti, .004); ball((.018, .012, .015), T(0, .982, .012), ti, sub=3)
        for s in (-1, 1): sheet(lambda u, v, s=s: T((s * (.012 + .085 * u)) % 1, .996 - .045 * v * (1 - u * .6), .012 + .006 * v), 8, 6, sh, .004)
    mark(bd); SH, EL, WR = (.178, L(.90) + .008, .905), (.268, L(.90) - .085, .655), (.150, L(.90) - .300, .640)
    if V == 5: SH, EL, WR = (.180, -.012, .900), (.352, -.066, 1.005), (.232, -.092, 1.190)      # 베개를 끌어안은 팔
    if V >= 6: SH, EL, WR = (.180, -.006, .902), (.236, .012, .668), (.258, -.030, .440)      # 서서 늘어뜨린 팔
    for s in (-1, 1): arm(s, (s * SH[0], *SH[1:]), (s * EL[0], *EL[1:]), (s * WR[0], *WR[1:]), .066, .050, sh, sk, .0060, sh, s * 3 + 4, 1.15 if V < 5 else .55 if V == 5 else .40, 1.18, short=.86 if V < 5 else .40 if V == 5 else .72, hd=(-s * .25, -1, -.12) if V < 5 else (-s * .62, -.10, .78) if V == 5 else None, up=(-s * .25, 0, 1) if V < 5 else (-s * .78, .10, -.62) if V == 5 else (0, -1, 0))
    if V == 5:      # 왕골 돗자리, 납작한 베개
        def weave(g, u, v, a, b): y = g.math('FRACT', v * 90); k = g.step(y, .5, .3); c = g.mix(a, '#b98f4e', k * .35); e = g.step(g.math('ABSOLUTE', u - .5), .455, .449); q = g.step(g.math('ABSOLUTE', g.math('ABSOLUTE', u - .5) - .40), .008, .004); c = g.mix(g.mix('#9c3f38', c, e), '#4f7a5a', q * .8); return c, g.mix(c, '#7d6a78', 1, 'MULTIPLY')
        mt = toon('mat', '#dcbf82', '#a08258', weave); sheet(lambda u, v: Vector(((u - .5) * .94, -.1335, -.55 + 1.96 * v)), 20, 40, mt, .006); mark('Root')
        pl, pe = toon('pill', '#7f9cc4', '#56698f'), toon('pile', '#f3eee2', '#b8b0bc'); box((.44, .070, .235), (0, -.108, 1.165), pl, bev=.032, seg=5); [box((.050, .074, .240), (s * .200, -.108, 1.165), pe, bev=.024, seg=4) for s in (-1, 1)]; mark('Root')
    if V == 4:
        with rec() as r: box((.235, .022, .315), (0, 0, 0), tk, bev=.006, seg=2); box((.222, .016, .302), (.004, .0, .0), toon('page', '#efe9da', '#bdb4ac'), bev=.002); box((.105, .003, .045), (0, -.0125, .075), toon('labl', '#e9e2cc', '#b8ac98'), bev=.001); box((.012, .024, .316), (-.110, 0, 0), toon('bkb', '#8a2f2f', '#5c1f22'), bev=.003)
        move(r.o, (.01, WR[1] - .012, .705), (-.34, .05, .06)); mark('ArmLL')      # 왼손에 붙어서 팔을 내리면 같이 내려감
    # 바지, 무릎, 슬리퍼. 상에 가려서 간단히
    pt = toon('pants', '#54524c', '#393744') if V < 5 else toon('pants', '#c0ad86', '#8d7a68') if V == 6 else toon('pants', '#48608f', '#30406a') if V == 7 else toon('pants', '#5a5752', '#3c3a3c') if V == 8 else toon('pants', '#6d4a78', '#472f55', lambda g, u, v, a, b: (lambda k, q: (g.mix(g.mix(a, '#e58aa4', k), '#f3e6b8', q), g.mix(g.mix(b, '#a45c86', k), '#b4a48c', q)))(g.step(g.cell(9.0, v=g.sc((1, 1, 1)), rand=.9), .20, .17), g.step(g.cell(9.0, v=g.sc((1, 1, 1)), rand=.9), .07, .05))) if V == 9 else toon('pants', '#5f7fae', '#3f5480', lambda g, u, v, a, b: (lambda c: (c, g.mix(c, '#7a7f9f', 1, 'MULTIPLY')))(g.mix(a, '#e6e2d4', g.step(g.math('ABSOLUTE', g.math('FRACT', u * 9) - .5), .10, .03)))); sl = toon('slip', '#3b3530', '#272220')
    for s in (-1, 1):
        hx = s * .095; kn = Vector((s * .205, -.330, .335)); an = Vector((s * .190, -.235, .070 - (.15 if V else 0)));
        if V >= 4 : kn = Vector((s * .102, -.004, .005)); an = Vector((s * .100, .022, -.385))
        if V == 5: kn = Vector((s * .118, -.030, -.010)); an = Vector((s * .140, -.040, -.395))
        sleeve([(hx, .020, .395), Vector((hx, .02, .395)).lerp(kn, .5) + Vector((0, 0, .012)), kn, kn.lerp(an, .5), an], lambda t: .098 - .034 * t, pt, .0060, 48, 50, s * 5, ((.52, .09, .008), (.93, .06, .006))); mark('Hips')
        with rec() as r: ball((.046, .112, .034), (0, -.055, .040), toon('sock', '#cfc8b8', '#978f92'), sub=3); P = ring([(.002, .052, -.170, .062), (.026, .054, -.172, .064)], 2.6); V == 5 or loop(lambda u, v: P(u, .002 + .024 * v), 40, 3, sl, .003); V == 5 or sheet(lambda u, v: Vector((-math.cos(u * math.pi) * .056, -.062 - .070 * v, .020 + math.sin(u * math.pi) ** .8 * (.062 - .016 * v))), 24, 8, sl, .006)
        if V == 5: move(r.o, (an.x, an.y - .045, an.z - .010), (1.42, 0, s * .16)); mark('Hips'); continue
        move(r.o, (an.x, an.y, -.44 if V in (4, 6, 7, 8, 9) else -.15 if V else 0), (0, 0, s * (.12 if V in (4, 6, 7, 8, 9) else .22))); mark('Hips')
    ball((.150, .130, .070), (0, .03, .345), pt, sub=3) if V != 5 else [ball((.088, .084, .088), (s * .076, .050, .322), pt, sub=3) for s in (-1, 1)]; mark('Hips')
    # 앉은뱅이 의자
    if V == 5: return 1.35, C, K, bones((0, .02, .36), (0, 0, .50), (0, 0, .68), (0, 0, .99), (SH, EL, WR), ((.095, .02, .39), (.118, -.030, -.010), (.140, -.040, -.395)))
    if V in (6, 7, 8, 9): return 1.35, C, K, bones((0, .02, .36), (0, 0, .50), (0, 0, .68), (0, 0, .99), (SH, EL, WR), ((.095, .02, .39), (.102, -.004, .005), (.100, .022, -.385)))
    if V == 4: return 1.35, C, K, bones((0, .02, .36), (0, L(.5), .50), (0, L(.68), .68), (0, Y * .6, .99), (SH, EL, WR), ((.095, .02, .39), (.102, -.004, .005), (.100, .022, -.385)))
    if V: mark('Root') if False else None; return 1.35, C, K, bones((0, .02, .36), (0, L(.5), .50), (0, L(.68), .68), (0, Y * .6, .99), (SH, EL, WR), ((.095, .02, .39), (.205, -.33, .335), (.190, -.235, -.08)))
    st = toon('stool', '#c43a30', '#8a2430'); cyl(.150, .024, (0, .045, .268), st, bev=.008); [tube([(math.cos(a) * .10, .045 + math.sin(a) * .10, .262), (math.cos(a) * .15, .045 + math.sin(a) * .15, .004)], .013, st, 10) for a in (.78, 2.35, 3.92, 5.49)]; mark('Root')
    return 1.35, C, K, bones((0, .02, .36), (0, L(.5), .50), (0, L(.68), .68), (0, Y * .6, .99), (SH, EL, WR), ((.095, .02, .39), (.205, -.33, .335), (.190, -.235, .07)))


if __name__ == '__main__':
    A = args(); prev = A[0] == 'preview'; reset(); w = [a for a in A if a.startswith('ajeo')][0]; V = {'ajeo': 0, 'ajeo2': 1, 'ajeo3': 2, 'ajeo4': 3, 'ajeo5': 4, 'ajeo6': 5, 'ajeo7': 6, 'ajeo8': 7, 'ajeo9': 8, 'ajeo10': 9}[w]; H, C, K, J = ajeo()
    if prev:
        outline([o for o in bpy.data.objects if o.type == 'MESH']); p = A[-1]
        for v, a in {'': ((-1.5, 2.3, 1.9), (0, 0, .42), 40, (760, 800), (-.65, .70, .75)), '_back': ((1.9, 1.2, .5), (0, 0, .42), 46, (760, 800), (.65, .70, .75)), '_front': ((-.35, .9, -1.3), (0, 0, .05), 46, (760, 800), (-.65, .70, .15))}.items() if V == 5 else {'': ((-1.1, -2.6, 1.15), (0, -.1, .72 if V < 4 else .45), 30 if V < 4 else 44, (760, 800), (-.65, -.70, .75)), '_back': ((.9, 2.1, 1.3), (0, 0, .95), 26, (760, 800), (-.65, .70, .75)), '_front': ((-.12, -1.9, 1.22), (0, -.1, 1.02), 24, (760, 800), (-.65, -.70, .75))}.items(): shoot(p.replace('.png', v + '.png'), *a)
    else:
        dress(C, K); o = join(w); bake(o, w, 2048, 8, floor=False, kinds=(('EMIT', '_e1', 'C', 1, 94), ('EMIT', '_e2', 'S', 1, 94))); finish(o, C); o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new(w)); o.data.polygons.foreach_set('material_index', [0] * len(o.data.polygons)); a = rig(w, J, o); export(w, [a, o], arm=True)
