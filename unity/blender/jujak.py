# 주작. 불꽃 깃을 두른 새. 백호(baekho.py)랑 같은 식으로 각지게. 뼈가 있어서 유니티(Sasu.cs)에서 날개를 폈다 접고 내리꽂음
# 자리: +x가 앞, +z가 위, 발톱 끝이 z=0쯤. 날개는 옆으로 활짝 편 채로 만듦.  미리 보기: PV=폴더 ./run.sh jujak.py jujak
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from sasin import *
V = Vector; NK, HD = V((.17, 0, .62)), V((.30, 0, .84))
J = {'Hips': ((-.10, 0, .44), (-.26, 0, .40), None), 'Chest': ((-.10, 0, .44), (.17, 0, .60), 'Hips'), 'Neck': (tuple(NK), tuple(HD), 'Chest'), 'Head': (tuple(HD), (.50, 0, .84), 'Neck'), 'Jaw': ((.34, 0, .80), (.50, 0, .775), 'Head'),
     'Tail1': ((-.26, 0, .40), (-.55, 0, .30), 'Hips'), 'Tail2': ((-.55, 0, .30), (-.90, 0, .28), 'Tail1')}
WG = [V((.08, .10, .60)), V((.02, .42, .74)), V((.05, .86, .70)), V((-.02, 1.22, .60))]; LG = [V((-.06, .09, .40)), V((-.02, .11, .20)), V((.05, .12, .06))]
for s, n in ((1, 'A'), (-1, 'B')):
    m = lambda p: (p.x, p.y * s, p.z)
    for i in range(3): J[f'W{i + 1}{n}'] = (m(WG[i]), m(WG[i + 1]), 'Chest' if i == 0 else f'W{i}{n}')
    J[f'L1{n}'] = (m(LG[0]), m(LG[1]), 'Hips'); J[f'L2{n}'] = (m(LG[1]), m(LG[2]), f'L1{n}')


def weigh(o, names):
    B = [(n, V(J[n][0]), V(J[n][1])) for n in names]; G = {n: o.vertex_groups.new(name=n) for n in names}
    for v in o.data.vertices:
        W = []
        for n, a, b in B: t = max(0, min(1, (v.co - a).dot(b - a) / (b - a).length_squared)); W.append((1 / ((v.co - a.lerp(b, t)).length + .004) ** 5, n))
        W = sorted(W, reverse=True)[:4]; k = sum(w for w, _ in W)
        for w, n in W: G[n].add([v.index], w / k, 'REPLACE')
    return way(o)


def jujak():
    FE = toon('feather', '#ff5a2a', '#8c1638', cut=.46); AR = toon('armor', '#ffd9a0', '#c0562e', cut=.46); DK = toon('dark', '#5a1430', '#240818', cut=.46); IV = toon('beak', '#fff0c0', '#d0862a', cut=.44); ST = toon('steel', '#9c2440', '#3e0c24', cut=.46)
    MO = toon('mouth', '#7a1228', '#3a0814', cut=.4); RD = glow('red', '#ff3a14'); OR = glow('orange', '#ff7a14'); GD = glow('gold', '#ffc22e'); WH = glow('white', '#fff6c8')
    P = [('b', (.06, 0, .54), (.185, .135, .150)), ('c', (.04, 0, .53), (-.20, 0, .42), .125, .075), ('c', (.15, 0, .60), (.27, 0, .80), .092, .058)]
    for s in (1, -1): P += [('c', V((LG[0].x, LG[0].y * s, LG[0].z)), V((LG[1].x, LG[1].y * s, LG[1].z)), .070, .030), ('c', V((LG[1].x, LG[1].y * s, LG[1].z)), V((LG[2].x, LG[2].y * s, LG[2].z)), .026, .018)]
    weigh(flesh('body', P, FE, .010, 6, .8), ['Hips', 'Chest', 'Neck', 'L1A', 'L2A', 'L1B', 'L2B'])
    # 가슴 갑옷이랑 비늘 깃
    plate([V(p) for p in ((.245, .055, .60), (.245, -.055, .60), (.262, 0, .56), (.205, .115, .53), (.205, -.115, .53), (.15, 0, .37), (.215, 0, .45), (.13, .08, .43), (.13, -.08, .43), (.20, 0, .66))], AR, .004, bone='Chest'); plate([V(p) for p in ((.262, .020, .565), (.262, -.020, .565), (.266, 0, .60), (.226, 0, .475), (.24, 0, .52))], GD, 0, .4, bone='Chest')
    for i in range(4): t = i / 3; c = V((.225 - .0 * t, 0, .64)).lerp(V((.335, 0, .79)), t); plate([c + V(p) for p in ((.030, .034, .010), (.030, -.034, .010), (.042, 0, .0), (-.02, .060, .030), (-.02, -.060, .030), (.012, 0, -.045), (.0, 0, .03))], AR if i % 2 else ST, .003, bone='Neck')
    for i, x in enumerate((.02, -.08, -.18)): z = .70 - .085 * i; plate([V((x + a, b, z + c)) for a, b, c in ((.07, 0, .012), (.04, .060, -.02), (.04, -.060, -.02), (-.07, .070, -.05), (-.07, -.070, -.05), (-.07, 0, .015), (0, 0, -.05))], AR if i % 2 else ST, .003, bone='Chest' if i < 2 else 'Hips'); spike([(x, 0, z), (x - .06, 0, z + .07), (x - .17, 0, z + .08)], .020, GD, 4, .7, .9, bone='Chest' if i < 2 else 'Hips')
    # 날개. 앞은 뼈 갑옷, 뒤로 불꽃 깃 두 겹
    for s, n in ((1, 'A'), (-1, 'B')):
        m = lambda p: V((p[0], p[1] * s, p[2])); Q = [m(p) for p in WG]
        for i in range(3): weigh_ = tube([Q[i], Q[i + 1]], lambda t, i=i: (.052, .038, .026)[i] * (1 - .3 * t), FE, n=10); way(weigh_, bone=f'W{i + 1}{n}')
        for i in range(3):
            a, b = Q[i], Q[i + 1]; u = (b - a).normalized(); w = (.085, .068, .048)[i]; f = V((1, 0, .15)); z = V((0, 0, 1))
            plate([a.lerp(b, t) + f * x + z * y for t, x, y in ((-.04, w * .9, 0), (.5, w * 1.15, .01), (1.02, w * .8, 0), (0, .0, w * .7), (.5, 0, w * .85), (1, 0, w * .6), (0, -w * .5, .01), (1, -w * .4, .01), (.5, w * .5, -w * .4))], AR if i != 1 else ST, .004, bone=f'W{i + 1}{n}')
            plate([a.lerp(b, t) + f * x + z * y for t, x, y in ((.10, w * .72, .032), (.9, w * .66, .030), (.5, w * 1.0, .026), (.12, w * .3, .055), (.88, w * .28, .046))], GD, 0, 0, bone=f'W{i + 1}{n}')
            spike([b + f * .02, b + f * (.10 + w * .3) + z * .05, b + f * (.17 + w * .3) + u * .05 + z * .12], .024 - .005 * i, IV, 5, .8, bone=f'W{i + 1}{n}')
        def pt(t): t *= 3; i = min(2, int(t)); return Q[i].lerp(Q[i + 1], t - i), f'W{i + 1}{n}'
        for i in range(17):      # 긴 깃. 바깥으로 갈수록 옆으로 눕고 길어짐
            t = (i + .3) / 16.6; p, b = pt(min(.999, t)); a = math.radians(8 + 74 * t ** 1.5); d = V((-math.cos(a), s * math.sin(a), -.10 - .12 * (1 - t))).normalized(); L = .40 + .34 * math.sin(min(1, t * 1.12) * math.pi * .56); L *= 1 if i % 2 else .90; e = p + d * L
            blade([p + V((.0, 0, -.01)), p + d * L * .5 + V((0, 0, .035)), e + V((.0, 0, .05))], .047, .16, (0, 0, 1), (OR, RD)[i % 2], flex=.40, ol=.8, bone=b); blade([p + V((-.03, 0, .006)), p + d * L * .45 + V((0, 0, .046)), p + d * L * .82 + V((0, 0, .055))], .017, .3, (0, 0, 1), GD, flex=.30, ol=.4, bone=b)
        for i in range(12):      # 덮깃
            t = (i + .5) / 12; p, b = pt(t); a = math.radians(6 + 66 * t ** 1.4); d = V((-math.cos(a), s * math.sin(a), .02)).normalized(); L = .20 + .05 * math.sin(t * math.pi); blade([p + V((.02, 0, .035)), p + d * L * .55 + V((0, 0, .075)), p + d * L + V((0, 0, .060))], .044, .22, (0, 0, 1), FE if i % 2 else ST, flex=.12, ol=.8, bone=b)
        # 다리 갑옷이랑 발톱
        k = m(LG[1]); plate([k + V((x, y, z)) for x, y, z in ((.040, 0, .06), (.030, .026, .01), (.030, -.026, .01), (-.02, .032, .02), (-.02, -.032, .02), (.040, 0, -.05), (0, 0, .11), (-.02, 0, -.06))], AR, .003, bone='L2' + n); c = m(LG[2])
        for a, l in ((0, 1.1), (34, 1), (-34, 1), (180, .8)): a = math.radians(a); d = V((math.cos(a), math.sin(a), 0)); spike([c, c + d * .060 * l + V((0, 0, .010)), c + d * .105 * l + V((0, 0, -.020)), c + d * .125 * l + V((0, 0, -.075))], .020, WH if a else GD, 5, .7, .75, bone='L2' + n)
    # 꽁지. 긴 불꽃 일곱
    for i, (a, l, c, w) in enumerate(((0, 1.05, WH, .040), (13, .98, GD, .046), (-13, .98, GD, .046), (27, .86, OR, .050), (-27, .86, OR, .050), (44, .66, RD, .048), (-44, .66, RD, .048))):
        t = math.radians(a); b = V((-.24, math.sin(t) * .06, .40)); d = V((-math.cos(t), math.sin(t), -.18)).normalized(); blade([b, b + d * l * .35 + V((0, 0, -.03)), b + d * l * .72 + V((0, 0, .02)), b + d * l + V((0, 0, .16))], w, .22, (0, 0, 1), c, flex=.55, k=8, bone='Tail1')

    # ── 머리 ──
    def h(x, y, z): return (HD.x + x * 1.05, y * 1.05, HD.z + z * 1.05)
    H = dict(bone='Head'); K = dict(bone='Jaw')
    way(flesh('head', [('b', h(.02, 0, .005), (.090, .072, .078)), ('b', h(.075, 0, -.004), (.060, .046, .046))], DK, .008, 4, .6), **H); way(flesh('jawin', [('c', h(.03, 0, -.040), h(.09, 0, -.045), .032, .022)], DK, .008, 4, .6), **K)
    plate([h(*p) for p in ((.100, .030, .040), (.100, -.030, .040), (.02, .056, .070), (.02, -.056, .070), (-.075, .050, .070), (-.075, -.050, .070), (.03, 0, .098), (-.06, 0, .105), (.105, 0, .052))], AR, .004, **H); plate([h(.092, .008, .062), h(.092, -.008, .062), h(-.05, .008, .112), h(-.05, -.008, .112), h(.02, 0, .108)], GD, 0, .3, **H)
    # 부리. 위가 길게 휘어 내려옴
    for q in (.0,): spike([h(.070, 0, .014), h(.135, 0, .022), h(.200, 0, -.006), h(.238, 0, -.072)], .050, IV, 8, .9, .62, **H)
    plate([h(*p) for p in ((.085, .034, .034), (.085, -.034, .034), (.145, .022, .030), (.145, -.022, .030), (.115, 0, .050), (.080, .040, .0), (.080, -.040, .0))], GD, .002, .5, **H); spike([h(.045, 0, -.046), h(.110, 0, -.050), h(.178, 0, -.062)], .034, IV, 7, .8, .7, **K)
    way(ball((.070, .026, .009), h(.095, 0, -.022), MO), ol=0, **H); way(ball((.065, .022, .008), h(.085, 0, -.036), MO), ol=0, **K)
    for s in (1, -1):
        q = lambda *P: [h(x, s * y, z) for x, y, z in P]
        plate(q((.108, .018, .036), (.100, .046, .022), (.020, .084, .050), (-.060, .098, .092), (-.010, .060, .078), (.055, .040, .060)), IV, .003, **H)
        plate(q((.094, .040, .016), (.030, .0735, .034), (.024, .0745, .016), (.066, .0600, .002)), WH, 0, .5, **H); plate(q((.100, .038, .012), (.018, .076, .042), (.010, .078, .006), (.064, .056, -.008)), DK, .001, .6, **H)
        plate(q((.070, .050, -.006), (.0, .080, .010), (-.055, .096, .020), (-.050, .086, -.038), (.030, .058, -.052)), AR, .004, **H)
        for i, (z, l, c) in enumerate(((.070, .30, WH), (.040, .34, GD), (.004, .30, OR), (-.034, .22, RD))): b = V(h(-.040, s * .070, z)); d = V((-.92, s * .40, (z - .0) * 6.0)).normalized(); blade([b, b + d * l * .5 + V((.02, 0, .02)), b + d * l + V((-.03, 0, .05))], .028, .30, (.3, s, .1), c, flex=.35, **H)
    for i, (x, l, a, c) in enumerate(((.035, .24, 62, GD), (.0, .34, 50, WH), (-.035, .40, 38, GD), (-.065, .36, 24, OR), (-.085, .28, 10, RD))): b = V(h(x, 0, .090)); t = math.radians(a); d = V((-math.cos(t), 0, math.sin(t))); blade([b, b + d * l * .5 + V((.03, 0, .01)), b + d * l + V((-.05, 0, .05))], .036, .26, (0, 1, 0), c, flex=.40, **H)


if __name__ == '__main__':
    A = args(); prev = A[0] == 'preview'; reset(); jujak()
    if prev:
        for o in bpy.data.objects:
            if o.type == 'MESH': o.data.shade_flat() if o.get('flat') else o.data.shade_smooth()
        outline([o for o in bpy.data.objects if o.type == 'MESH'], .0032); p = A[-1]
        for k, (c, l, f) in {'all': ((3.2, -2.2, 1.9), (-.05, 0, .55), 40), 'head': ((1.35, -.80, .95), (.34, 0, .84), 30)}.items(): shoot(p.replace('.png', f'_{k}.png'), Vector(c), Vector(l), f, (1100, 700))
    else: ship('jujak', J)
