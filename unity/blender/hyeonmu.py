# 현무. 바위 같은 등딱지를 진 거북이랑 몸을 감은 뱀. 백호(baekho.py)랑 같은 식으로 각지게. 뼈는 유니티(Sasu.cs)에서 움직임
# 자리: +x가 앞, +z가 위, 발바닥이 z=0.  미리 보기: PV=폴더 ./run.sh hyeonmu.py hyeonmu
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from sasin import *
V = Vector; NK, HD = V((.40, 0, .40)), V((.68, 0, .56))
J = {'Hips': ((0, 0, .38), (-.30, 0, .38), None), 'Neck': (tuple(NK), tuple(HD), 'Hips'), 'Head': (tuple(HD), (.90, 0, .56), 'Neck'), 'Jaw': ((.72, 0, .50), (.88, 0, .47), 'Head'), 'Tail1': ((-.46, 0, .34), (-.80, 0, .30), 'Hips')}
SN = [V(p) for p in ((-.46, .10, .50), (-.52, -.16, .74), (-.30, -.34, .92), (-.02, -.24, 1.10), (.10, 0, 1.28), (.28, .06, 1.38))]      # 뱀 목. 등 뒤에서 위로
for i in range(5): J[f'S{i + 1}'] = (tuple(SN[i]), tuple(SN[i + 1]), 'Hips' if i == 0 else f'S{i}')
J['SHead'] = (tuple(SN[5]), (.48, .06, 1.36), 'S5'); J['SJaw'] = ((.30, .06, 1.345), (.46, .06, 1.30), 'SHead')
LEG = {'F': (V((.30, .27, .34)), V((.42, .40, .20)), V((.46, .42, .045))), 'H': (V((-.32, .26, .34)), V((-.42, .39, .20)), V((-.44, .41, .045)))}
for s, n in ((1, 'A'), (-1, 'B')):
    for f, Q in LEG.items():
        q = [(p.x, p.y * s, p.z) for p in Q]; J[f'{f}1{n}'] = (q[0], q[1], 'Hips'); J[f'{f}2{n}'] = (q[1], q[2], f'{f}1{n}')


def weigh(o, names):
    B = [(n, V(J[n][0]), V(J[n][1])) for n in names]; G = {n: o.vertex_groups.new(name=n) for n in names}
    for v in o.data.vertices:
        W = []
        for n, a, b in B: t = max(0, min(1, (v.co - a).dot(b - a) / (b - a).length_squared)); d = (v.co - a.lerp(b, t)).length + .004; W.append((1 / (max(.004, d - .10) if n == 'Hips' else d) ** 5, n))
        W = sorted(W, reverse=True)[:4]; k = sum(w for w, _ in W)
        for w, n in W: G[n].add([v.index], w / k, 'REPLACE')
    return way(o)


def hyeonmu():
    SK = toon('skin', '#58c07a', '#175038', cut=.46); AR = toon('armor', '#cfeec0', '#3f8a66', cut=.46); SH = toon('shell', '#2f7a5c', '#0f3230', cut=.48); SD = toon('shelld', '#1c4a44', '#081c22', cut=.46); DK = toon('dark', '#123830', '#061614', cut=.46); IV = toon('horn', '#fff3cc', '#b8963e', cut=.44)
    MO = toon('mouth', '#6a1838', '#30081c', cut=.4); TG = toon('tongue', '#e0486e', '#8c1c46', cut=.4); GD = glow('gold', '#ffd23a'); WH = glow('white', '#f2ffd8'); GR = glow('green', '#3cff9a'); SN_ = toon('snake', '#4a5ac0', '#1a1c58', cut=.46); SB = toon('snakeb', '#e8e4ff', '#8a80c8', cut=.46)
    # 몸이랑 다리
    P = [('b', (0, 0, .33), (.50, .36, .16)), ('c', (.38, 0, .38), (.66, 0, .54), .135, .100), ('c', (-.44, 0, .33), (-.80, 0, .29), .085, .022)]
    for s in (1, -1):
        for f, Q in LEG.items(): q = [V((p.x, p.y * s, p.z)) for p in Q]; P += [('c', q[0], q[1], .130, .105), ('c', q[1], q[2], .105, .090), ('b', q[2] + V((.02, 0, 0)), (.115, .105, .052))]
    weigh(flesh('body', P, SK, .013, 6, .8), ['Hips', 'Neck', 'Tail1'] + [f'{f}{i}{n}' for f in 'FH' for i in (1, 2) for n in 'AB'])
    for s, n in ((1, 'A'), (-1, 'B')):
        for f, Q in LEG.items():
            q = [V((p.x, p.y * s, p.z)) for p in Q]; c = q[2]
            for i in range(4): a = math.radians((i - 1.5) * 26 + 10 * s); d = V((math.cos(a), math.sin(a), 0)); b = c + V((.02, 0, .0)) + d * .095; spike([b, b + d * .050 + V((0, 0, .012)), b + d * .105 + V((0, 0, -.040))], .027, WH, 5, .7, .8, bone=f + '2' + n)
            m = q[1].lerp(q[2], .35); o_ = V((.25, s, 0)).normalized(); x_ = V((o_.y, -o_.x, 0)); plate([m + o_ * a + x_ * b + V((0, 0, z)) for a, b, z in ((.118, 0, .09), (.112, .06, .04), (.112, -.06, .04), (.05, .105, .05), (.05, -.105, .05), (.118, .035, -.08), (.118, -.035, -.08), (.135, 0, .0), (.02, .06, .13), (.02, -.06, .13))], AR, .004, bone=f + '2' + n); plate([m + o_ * a + x_ * b + V((0, 0, z)) for a, b, z in ((.136, .018, .045), (.136, -.018, .045), (.142, 0, .06), (.134, 0, -.05), (.142, 0, 0))], GD, 0, .4, bone=f + '2' + n)
            m = q[0].lerp(q[1], .6) + V((0, .03 * s, .07)); plate([m + V((a, b * s, z)) for a, b, z in ((.13, -.03, .0), (.09, .06, .02), (-.09, .06, .02), (-.13, -.03, .0), (0, .10, -.03), (0, -.05, .09), (.05, .08, -.07), (-.05, .08, -.07))], SD, .004, bone=f + '1' + n); spike([m + V((0, .03 * s, .03)), m + V((-.03, .11 * s, .10)), m + V((-.10, .17 * s, .19))], .034, IV, 5, .8, bone=f + '1' + n)
    # 등딱지. 육각 바위 판을 돔에 얹고 틈에서 빛이 샘
    A_, B_, C_ = .585, .455, .36
    dome = lambda x, y: .36 + C_ * math.sqrt(max(0, 1 - (x / A_) ** 2 - (y / B_) ** 2)); gl = ball((A_ * .955, B_ * .955, C_ * .93), (0, 0, .36), GR, sub=5)
    for v in gl.data.vertices: w_ = gl.matrix_world @ v.co; w_.z = max(w_.z, .345); v.co = gl.matrix_world.inverted() @ w_
    way(out(gl), bone='Hips', ol=.6)
    H = [(0, 0, .155)] + [(math.cos(a) * .285, math.sin(a) * .232, .150) for a in [i / 6 * TAU for i in range(6)]] + [(math.cos(a) * .475, math.sin(a) * .375, .128) for a in [(i + .5) / 12 * TAU for i in range(12)]]
    for i, (x, y, R) in enumerate(H):
        N = V((x / A_ ** 2, y / B_ ** 2, max(.05, (dome(x, y) - .36)) / C_ ** 2)).normalized(); c = V((x, y, dome(x, y))); u = V((1, 0, 0)) - N * N.x; u.normalize(); w = N.cross(u); up = .055 if i < 7 else .034; r_ = [c + (u * math.cos(t) + w * math.sin(t)) * R * .93 - N * .035 for t in [(j + .5) / 6 * TAU for j in range(6)]]; r1 = [c + (u * math.cos(t) + w * math.sin(t)) * R * .84 + N * .020 for t in [(j + .5) / 6 * TAU for j in range(6)]]; r2 = [c + (u * math.cos(t) + w * math.sin(t)) * R * .48 + N * up for t in [(j + .5) / 6 * TAU for j in range(6)]]
        plate(r_ + r1 + r2, SH if i % 2 or i == 0 else SD, .005, bone='Hips'); plate([p + N * .003 for p in [c + (u * math.cos(t) + w * math.sin(t)) * R * .26 + N * up for t in [(j + .5) / 6 * TAU for j in range(6)]]] + [c + N * (up + .012)], AR, .002, .6, bone='Hips')
        if i < 7: spike([c + N * up, c + N * (up + .09) + V((-.03, 0, 0)), c + N * (up + .15) + V((-.10, 0, .02))], .034, IV, 6, .8, bone='Hips')
    for i in range(20):      # 테두리 갑옷
        t = i / 20 * TAU; d = V((math.cos(t) * A_, math.sin(t) * B_, 0)); o_ = V((math.cos(t) / A_, math.sin(t) / B_, 0)).normalized(); x_ = V((-o_.y, o_.x, 0)); c = d + V((0, 0, .355)); plate([c + o_ * a + x_ * b + V((0, 0, z)) for a, b, z in ((-.03, .078, .045), (-.03, -.078, .045), (.045, .066, .005), (.045, -.066, .005), (.085, 0, -.012), (-.02, .07, -.045), (-.02, -.07, -.045), (.03, 0, .05))], AR if i % 2 else SD, .004, bone='Hips')
    # ── 거북 머리 ──
    def h(x, y, z): return (HD.x + x * 1.30, y * 1.30, HD.z + z * 1.30)
    Hd = dict(bone='Head'); K = dict(bone='Jaw')
    for i in range(3): c = V((.46, 0, .52)).lerp(V((.64, 0, .64)), i / 2); plate([c + V(p) for p in ((.05, 0, .0), (.02, .10, -.03), (.02, -.10, -.03), (-.06, .11, -.04), (-.06, -.11, -.04), (-.05, 0, .035), (0, 0, -.05))], AR if i % 2 else SD, .004, bone='Neck')
    way(flesh('head', [('b', h(.03, 0, .0), (.125, .105, .098)), ('b', h(.12, 0, -.012), (.080, .066, .056))], DK, .010, 4, .6), **Hd); way(flesh('jawin', [('c', h(.02, 0, -.055), h(.12, 0, -.060), .046, .034)], DK, .010, 4, .6), **K)
    plate([h(*p) for p in ((.130, .030, .044), (.130, -.030, .044), (.03, .066, .082), (.03, -.066, .082), (-.09, .074, .078), (-.09, -.074, .078), (.04, 0, .098), (-.08, 0, .108), (.14, 0, .052))], AR, .004, **Hd); plate([h(.120, .010, .060), h(.120, -.010, .060), h(-.06, .010, .112), h(-.06, -.010, .112), h(.03, 0, .106)], GD, 0, .3, **Hd)
    plate([h(*p) for p in ((.130, .040, .030), (.130, -.040, .030), (.196, .022, .012), (.196, -.022, .012), (.212, 0, -.052), (.180, .030, -.036), (.180, -.030, -.036), (.10, .056, -.026), (.10, -.056, -.026), (.15, 0, .044))], IV, .004, **Hd); plate([h(*p) for p in ((.02, .060, -.056), (.02, -.060, -.056), (.170, .022, -.058), (.170, -.022, -.058), (.150, 0, -.092), (.05, 0, -.102), (.04, .05, -.085), (.04, -.05, -.085))], IV, .004, **K)
    way(ball((.080, .036, .010), h(.10, 0, -.030), MO), ol=0, **Hd); way(ball((.075, .032, .010), h(.09, 0, -.050), MO), ol=0, **K); spike([h(-.02, 0, .098), h(-.03, 0, .165), h(-.09, 0, .235)], .034, GD, 6, .8, **Hd)
    for s in (1, -1):
        q = lambda *P: [h(x, s * y, z) for x, y, z in P]
        plate(q((.140, .022, .044), (.130, .056, .028), (.045, .094, .050), (-.055, .112, .090), (0, .070, .086), (.07, .05, .066)), IV, .004, **Hd); plate(q((.122, .050, .020), (.048, .0890, .034), (.040, .0900, .014), (.090, .0720, .002)), WH, 0, .5, **Hd); plate(q((.130, .048, .016), (.036, .091, .044), (.028, .093, .004), (.088, .068, -.008)), DK, .001, .6, **Hd)
        plate(q((.086, .068, -.008), (.02, .094, .008), (-.075, .112, .020), (-.070, .100, -.050), (.04, .076, -.056)), AR, .004, **Hd); spike(q((-.03, .074, .076), (-.09, .115, .125), (-.20, .135, .150)), .030, IV, 6, .8, **Hd); spike(q((-.05, .100, -.010), (-.12, .150, .0), (-.21, .170, .035)), .024, IV, 5, .8, **Hd)
        spike(q((.150, .034, -.030), (.156, .037, -.070), (.140, .036, -.120)), .016, WH, 6, .7, .7, **Hd)
        for i, (z, l, c) in enumerate(((-.045, .20, GR), (-.075, .24, WH), (-.095, .18, GR))): b = V(h(.04 - .03 * i, s * .04, z)); d = V((-.35, s * .30, -1)).normalized(); blade([b, b + d * l * .5 + V((.02, 0, 0)), b + d * l + V((-.06, 0, 0))], .024, .3, (.3, s, .1), c, flex=.4, **K)
    # ── 뱀 ── 등딱지를 한 바퀴 감고 위로 솟음
    W = [V((math.cos(t) * (A_ + .035), math.sin(t) * (B_ + .035), .46 + .03 * math.sin(t * 2))) for t in [math.radians(a) for a in range(-150, 151, 25)]]; ring = W[::-1]; pts = ring[:] ; o = tube(curve(pts, 5), lambda t: .052, SN_, n=12); way(o, bone='Hips')
    o = tube(curve([W[-1]] + SN, 7), lambda t: .056 - .010 * t, SN_, n=12); weigh(o, ['S1', 'S2', 'S3', 'S4', 'S5'])
    C = curve(SN, 5)
    for i in range(1, len(C) - 1, 2):      # 배 비늘이랑 등 가시
        T = (C[i + 1] - C[i - 1]).normalized(); f = V((1, 0, 0)) - T * T.x; f = f.normalized() if f.length > .1 else V((0, 0, -1)); y = T.cross(f); c = C[i]; b = 'S%d' % min(5, i // 5 + 1); plate([c + f * a + y * e + T * z for a, e, z in ((.054, .026, .020), (.054, -.026, .020), (.058, 0, -.030), (.030, .044, .014), (.030, -.044, .014), (.064, 0, .0))], SB, .002, .6, bone=b); spike([c - f * .045, c - f * .085 - T * .02, c - f * .125 - T * .06], .017, GR, 4, .6, bone=b)
    s0 = SN[5]; q0 = lambda x, y, z: s0 + V((x, y, z)); Q = dict(bone='SHead'); QJ = dict(bone='SJaw')
    plate([q0(*p) for p in ((-.04, .060, .020), (-.04, -.060, .020), (.05, .066, .012), (.05, -.066, .012), (.17, .026, -.008), (.17, -.026, -.008), (.185, 0, -.018), (-.02, 0, .060), (.08, 0, .046), (.03, .05, -.016), (.03, -.05, -.016), (.15, 0, -.022))], SN_, .005, **Q); plate([q0(*p) for p in ((.0, .046, -.026), (.0, -.046, -.026), (.15, .020, -.032), (.15, -.020, -.032), (.14, 0, -.048), (.02, 0, -.056))], SB, .004, **QJ); plate([q0(*p) for p in ((.13, .010, .024), (.13, -.010, .024), (.0, .014, .064), (.0, -.014, .064), (.06, 0, .058))], GD, 0, .4, **Q)
    for s in (1, -1):
        q = lambda *P: [q0(x, s * y, z) for x, y, z in P]; plate(q((.110, .042, .022), (.050, .0665, .028), (.048, .0675, .012), (.090, .0530, .006)), WH, 0, .5, **Q); plate(q((.12, .034, .032), (.04, .066, .042), (-.05, .080, .066), (.0, .040, .058)), SB, .003, **Q); spike(q((.140, .018, -.018), (.146, .020, -.050), (.130, .020, -.095)), .010, WH, 5, .6, .7, **Q); spike(q((-.03, .05, .03), (-.10, .10, .05), (-.19, .12, .10)), .024, SB, 5, .7, **Q); blade([q0(.10, 0, -.034), q0(.20, .012 * s, -.036), q0(.28, .040 * s, -.060)], .010, .4, (0, 0, 1), TG, .5, .5, **QJ)


if __name__ == '__main__':
    A = args(); prev = A[0] == 'preview'; reset(); hyeonmu()
    if prev:
        for o in bpy.data.objects:
            if o.type == 'MESH': o.data.shade_flat() if o.get('flat') else o.data.shade_smooth()
        outline([o for o in bpy.data.objects if o.type == 'MESH'], .0040); p = A[-1]
        for k, (c, l, f) in {'all': ((2.6, -2.4, 1.5), (0, 0, .62), 36), 'head': ((1.9, -1.0, .85), (.62, 0, .60), 32)}.items(): shoot(p.replace('.png', f'_{k}.png'), Vector(c), Vector(l), f, (1100, 700))
    else: ship('hyeonmu', J)
