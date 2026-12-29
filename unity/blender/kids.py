# 같이 뛰노는 동네 친구들. 주인공이랑 같은 틀(folk.py)에 머리, 옷, 몸집만 다르게. 얼굴은 faces.py kids가 먼저 뽑아 둬야 함
# 미리 보기: PV=폴더 ./run.sh kids.py hyun eun bora dong soon   뽑기: ./run.sh kids.py hyun eun bora dong soon
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import folk
from folk import *

# w 몸 너비, h 다리랑 몸통 길이, tee 티(밝은 색, 그늘), rib 목이랑 소매 끝, pants, hem 반바지 끝 높이, shoe
KID = {
    'hyun': dict(w=.92, skin=('#f6d3b0', '#d9a083'), tee=('#f4efe0', '#c6bbbd'), slv=('#3f7f5c', '#2a5a4c'), rib=('#2f6a4b', '#214b3e'), pants=('#a58d62', '#7c6550'), hem=.350, shoe=('#4b4f58', '#33353f'), hair=('#33272a', '#211a20')),
    'eun': dict(w=.90, skin=('#f8d2b2', '#dc9f86'), tee=('#f6c945', '#cf9340'), slv=('#f6c945', '#cf9340'), rib=('#fbf3df', '#cfbdb4'), pants=('#d6607a', '#a5445f'), hem=.400, shoe=('#e58aa0', '#b8637f'), hair=('#5a3826', '#3b241c')),
    'bora': dict(w=.92, skin=('#f3c9a4', '#d3967a'), tee=('#8f7ac8', '#66569c'), slv=('#f4eee4', '#c9bcc0'), rib=('#6d59a8', '#4c3f7e'), pants=('#39507f', '#28395f'), hem=.330, shoe=('#f4eee4', '#c9bcc0'), hair=('#2a2023', '#1a1418')),
    'dong': dict(w=1.02, skin=('#dca878', '#b97d5b'), tee=('#e9762f', '#b14d2c'), slv=('#e9762f', '#b14d2c'), rib=('#2b2b33', '#1c1c26'), pants=('#2f3038', '#1f1f2a'), hem=.310, shoe=('#d8d2c6', '#a89f9c'), hair=('#241d1c', '#151214')),
    'soon': dict(w=.98, skin=('#f0c094', '#d1916d'), tee=('#79bfe0', '#4f8fb8'), slv=('#79bfe0', '#4f8fb8'), rib=('#fbf3df', '#cfbdb4'), pants=('#e8574f', '#b03c45'), hem=.420, shoe=('#f6c945', '#cf9340'), hair=('#3a2a25', '#261a18')),
    # 옆 반 애들. 줄다리기나 기마전처럼 사람이 많이 드는 놀이에 나옴
    'min': dict(w=.90, skin=('#efc39a', '#cc9170'), tee=('#8fc7d8', '#5c93ab'), slv=('#8fc7d8', '#5c93ab'), rib=('#f4eee4', '#c9bcc0'), pants=('#5a6b4a', '#3f4c38'), hem=.340, shoe=('#d8553f', '#a03a35'), hair=('#2e2320', '#1d1615')),
    'yun': dict(w=.90, skin=('#fadac0', '#e0a890'), tee=('#f3a9b8', '#c47a90'), slv=('#fbf3df', '#cfbdb4'), rib=('#d6607a', '#a5445f'), pants=('#6c88c4', '#4b6196'), hem=.410, shoe=('#f4eee4', '#c9bcc0'), hair=('#3b2620', '#271815')),
    'chul': dict(w=1.10, skin=('#e3b284', '#bf8561'), tee=('#6fae62', '#487a4c'), slv=('#6fae62', '#487a4c'), rib=('#f6e27a', '#cfa84c'), pants=('#4a4038', '#322b2a'), hem=.330, shoe=('#3b4a6b', '#28334f'), hair=('#2b2220', '#1b1514')),
    # 아무도 모르는 애. 노란 우비에 모자까지 씀
    'jun': dict(w=.97, skin=('#ecc6a2', '#c79678'), tee=('#f7c81e', '#cc8f22'), slv=('#f7c81e', '#cc8f22'), rib=('#eab016', '#b57a18'), pants=('#3d5a86', '#2a3d63'), hem=.335, shoe=('#d8553f', '#a03a35'), hair=('#2a211f', '#1a1413'))}


def specs(C, K):
    """현우 뿔테 안경. 얼굴 앞에 띄우고 다리는 귀까지"""
    f, h = toon('frame', '#2a2430', '#19151f'), .1 * K; z = C + (82 - 10) / 100 * h * .985
    for s in (-1, 1):
        c = Vector((s * .0405 * K, -.0985 * K, z)); R = [c + Vector((math.sin(i / 36 * TAU) * .0265 * K, .006 * abs(math.sin(i / 36 * TAU)), math.cos(i / 36 * TAU) * .0225 * K)) for i in range(37)]; tube(R, .0030, f, 8); tube([c + Vector((s * .0265 * K, .004, .004)), Vector((s * .092 * K, -.055 * K, z + .008)), Vector((s * .101 * K, .012, z + .010))], .0027, f, 8)
    tube([Vector((-.0140 * K, -.0985 * K, z + .004)), Vector((0, -.1040 * K, z + .008)), Vector((.0140 * K, -.0985 * K, z + .004))], .0028, f, 8); mark('Head')


def bobble(c, r, col): ball((r, r, r), c, toon('bob' + col[0], *col), sub=3)


def hairdo(n, C, K, q):
    hc = Vector((0, .006, C + .130 * K)); rad = tuple(x * K for x in (.0985, .0965, .1125)); mat = toon('hair', *q['hair'], strands(*{'eun': ('#2f1b13', '#8f6248'), 'bora': ('#120c10', '#5a4a58'), 'hyun': ('#171013', '#5d4d50'), 'soon': ('#1d1310', '#6f564b')}.get(n, ('#0e0b0c', '#4a3d3b')))); hp = toon('hair2', *q['hair']); tri = lambda x: abs((x % 1) * 2 - 1); T = None
    def mk(fr, sd, bk, sa=1.24, a0=.86, a1=1.00, b0=1.44, b1=1.66):
        def e(a): b = abs(a); k = ss(b, a0, a1); j = ss(b, b0, b1); return (fr(a) * (1 - k) + sd(b) * k) * (1 - j) + bk(a) * j
        return e
    puff = lambda a, th: .010 + .011 * math.exp(-((th - 1.05) / .5) ** 2)
    if n == 'hyun':     # 이마에 2대 8로 넘긴 얌전한 머리
        bowl(hc, rad, mk(lambda a: 1.16 + .16 * ss(a, -.75, .35) + .02 * math.sin(a * 13), lambda b: 1.74 - .9 * abs(b - 1.24), lambda a: 1.98 + .03 * tri(a * 2.1)), lambda a, th: .009 + .010 * math.exp(-((th - .95) / .5) ** 2) + .004 * ss(a, -.6, -.2) * math.exp(-((th - .75) / .4) ** 2), mat)
    elif n == 'eun':    # 가르마 타서 양쪽으로 묶음. 앞머리는 가지런히
        bowl(hc, rad, mk(lambda a: 1.30 + .035 * math.cos(a * 2) + .02 * tri(a * 4.2), lambda b: 1.70 - .3 * abs(b - 1.24), lambda a: 2.14 + .02 * math.cos(a * 5)), lambda a, th: .007 + .007 * math.exp(-((th - 1.05) / .5) ** 2) - .004 * math.exp(-((abs(a) - math.pi) / .10) ** 2), mat); mark('Head')
        for s in (-1, 1):
            b = Vector((s * .118 * K, .030, C + .125 * K)); P = [b, b + Vector((s * .040, .012, .006)), b + Vector((s * .066, .016, -.040)), b + Vector((s * .062, .010, -.100)), b + Vector((s * .046, .002, -.150))]; tube(P, lambda t: .017 + .017 * math.sin(min(1, t * 1.15) * math.pi) ** .8 - .012 * ss(t, .75, 1), hp, 18, 8)
            for k in (-1, 1): bobble(b + Vector((s * .016, .010 + k * .016, .016)), .0125, ('#e8574f', '#b03c45') if k > 0 else ('#fbf3df', '#cfbdb4'))
        mark('Tuft'); T = Vector((0, .034, C + .130 * K))
    elif n == 'bora':   # 턱까지 오는 단발에 노란 머리띠
        bowl(hc, tuple(r * k for r, k in zip(rad, (1.03, 1.04, 1.0))), mk(lambda a: 1.32 + .03 * tri(a * 3.1 + .3) - .05 * math.cos(a), lambda b: 2.18 + .10 * ss(b, 1.0, 1.3), lambda a: 2.26 + .02 * tri(a * 3), a0=.98, a1=1.08), lambda a, th: .010 + .012 * math.exp(-((th - 1.05) / .5) ** 2) + .034 * ss(th, 1.5, 2.2), mat, nv=60); mark('Head')
        bd = toon('band', '#f6c945', '#cf9340'); c = hc + Vector((0, -.012, 0)); tube([c + Vector((math.sin(t) * (rad[0] + .020), -.020 * math.cos(t), math.cos(t) * (rad[2] + .018))) for t in [(-1 + i / 15) * 1.62 for i in range(31)]], .0085, bd, 10, 0, True, .55)
    elif n == 'dong':   # 젤 발라 세운 삐죽머리
        bowl(hc, rad, mk(lambda a: 1.06 + .09 * tri(a * 3.2), lambda b: 1.60 - .8 * abs(b - 1.24), lambda a: 1.80 + .04 * tri(a * 3)), lambda a, th: .006 + .007 * math.exp(-((th - .6) / .5) ** 2), mat); mark('Head')
        for r, (m, th, L) in enumerate(((1, .02, .056), (6, .33, .056), (10, .66, .050), (11, .97, .040))):
            for i in range(m):
                a = (i + .5 * (r % 2)) / m * TAU; e = th - (.10 if r == 3 else 0); d = Vector((math.sin(a) * math.sin(e), -math.cos(a) * math.sin(e), math.cos(e))); o = hc + Vector((d.x * rad[0], d.y * rad[1], d.z * rad[2])); u = (d + Vector((0, -.35, .75))).normalized(); tube([o - d * .012, o + u * L * .5, o + (u + Vector((0, -.25, 0))).normalized() * L * (1.05 + .2 * math.sin(i * 7 + r))], lambda t: .0205 * (1 - t) ** .8 + .0008, hp, 10, 4)
    elif n == 'min':    # 반듯하게 자른 바가지머리
        bowl(hc, tuple(r * k for r, k in zip(rad, (1.02, 1.02, 1.0))), mk(lambda a: 1.38 + .018 * tri(a * 5.1), lambda b: 1.60 - .12 * abs(b - 1.24), lambda a: 1.72 + .015 * tri(a * 4), a0=.90, a1=1.06), lambda a, th: .012 + .015 * math.exp(-((th - 1.15) / .45) ** 2), mat)
    elif n == 'yun':    # 뒤로 하나로 묶고 앞머리는 양쪽으로 가름
        bowl(hc, rad, mk(lambda a: 1.02 + .34 * ss(abs(a), .02, .55) + .02 * tri(a * 3), lambda b: 1.62 - .4 * abs(b - 1.24), lambda a: 1.86 + .02 * math.cos(a * 5)), lambda a, th: .006 + .008 * math.exp(-((th - 1.0) / .5) ** 2), mat); mark('Head'); b = Vector((0, .124, C + .175 * K))
        tube([b, b + Vector((0, .036, .012)), b + Vector((.004, .062, -.030)), b + Vector((0, .066, -.092)), b + Vector((-.004, .052, -.150)), b + Vector((0, .040, -.186))], lambda t: .018 + .021 * math.sin(min(1, t * 1.1) * math.pi) ** .8 - .015 * ss(t, .72, 1), hp, 20, 9); lathe([(.016, -.010), (.026, -.004), (.026, .006), (.016, .011)], b + Vector((0, .010, .003)), toon('tie', '#e8574f', '#b03c45'), 20, (math.pi / 2, 0, 0)); mark('Tuft'); T = b
    elif n == 'jun':    # 앞머리만 보이고 우비 모자를 푹 씀. 챙은 짧고 정수리가 뾰족함
        bowl(hc, tuple(r * k for r, k in zip(rad, (.99, 1.0, .98))), mk(lambda a: 1.30 + .05 * tri(a * 4.3 + .2), lambda b: 1.50, lambda a: 1.66, a0=.80, a1=.96), lambda a, th: .004 + .008 * math.exp(-((th - 1.1) / .4) ** 2), mat); mark('Head'); ho, hd = toon('hood', *q['tee']), toon('hoodb', *q['rib'])
        eh = mk(lambda a: .98 + .10 * abs(a), lambda b: 2.02 - .10 * abs(b - 1.24), lambda a: 2.46 + .02 * math.cos(a * 5), a0=.86, a1=1.02); R2 = tuple(r * k for r, k in zip(rad, (1.10, 1.12, 1.07))); pf = lambda a, th: .010 + .014 * math.exp(-((th - .10) / .34) ** 2) + .0040 * math.sin(a * 6 + th * 3) * ss(th, .5, 1.6); bowl(hc, R2, eh, pf, ho, thick=.008)
        def hp_(a, k=0): th = eh(a); d = Vector((math.sin(a) * math.sin(th), -math.cos(a) * math.sin(th), math.cos(th))); o = pf(a, th) + .001 + k; return hc + Vector((d.x * (R2[0] + o), d.y * (R2[1] + o), d.z * (R2[2] + o)))
        def cape(u, v): a = 1.06 + (TAU - 2.12) * u; p = hp_(a if a <= math.pi else a - TAU, -.003); o = Vector((math.sin(a), -math.cos(a), 0)); return p.lerp(Vector((o.x * .083, .012 + o.y * .078, C - .024)), v) + o * (.009 * math.sin(math.pi * v) + .0035 * math.sin(a * 9) * v)
        sheet(cape, 48, 7, ho, .005)
        tube([hp_(-1.16 + 2.32 * i / 60) for i in range(61)], .0052, hd, 8); sheet(lambda u, v: hp_((u - .5) * 1.56) + Vector((0, -.040 * v * math.sin(math.pi * (.10 + .80 * u)) ** .6, -.016 * v)), 34, 8, ho, .005); tube([hp_((i / 34 - .5) * 1.56) + Vector((0, -.040 * math.sin(math.pi * (.10 + .80 * i / 34)) ** .6, -.016)) for i in range(35)], .0030, hd, 6)
    elif n == 'chul':   # 옆이랑 뒤를 짧게 친 머리. 위만 조금 남김
        bowl(hc, tuple(r * k for r, k in zip(rad, (1.05, 1.0, .98))), mk(lambda a: 1.10 + .05 * math.cos(a * 2.4) + .02 * tri(a * 6), lambda b: 1.42 + .26 * math.exp(-((b - 1.30) / .14) ** 2), lambda a: 1.70 + .02 * tri(a * 5)), lambda a, th: .004 + .012 * (1 - ss(th, .55, 1.0)), mat)
    else:               # 덕순이. 정수리에 하나로 묶은 분수 머리
        bowl(hc, rad, mk(lambda a: 1.34 + .06 * tri(a * 3.4 + .2), lambda b: 1.90 - .5 * abs(b - 1.24), lambda a: 2.12 + .05 * tri(a * 2.6)), puff, mat); mark('Head'); t0 = hc + Vector((0, -.010, rad[2] + .012))
        for i in range(7): a = i / 7 * TAU; o = Vector((math.sin(a), -math.cos(a), 0)); tube([t0, t0 + o * .010 + Vector((0, 0, .030)), t0 + o * .034 + Vector((0, 0, .052)), t0 + o * .056 + Vector((0, 0, .040))], lambda t: .0115 * (1 - t) ** .7 + .001, hp, 10, 5)
        for s in (-1, 1): bobble(t0 + Vector((s * .014, -.008, .008)), .0120, ('#f6c945', '#cf9340'))
        mark('Tuft'); T = t0
    mark('Head'); return T


def shirt(n):
    if n == 'hyun': return lambda g, u, v, a, b: (lambda k: (g.mix(a, '#3f7f5c', k), g.mix(b, '#2a5a4c', k)))(g.step(g.math('ABSOLUTE', g.math('FRACT', v * 5.5) - .5), .17, .15))
    if n == 'eun': return lambda g, u, v, a, b: (lambda k: (g.mix(a, '#fbf3df', k), g.mix(b, '#d9c3a8', k)))(g.step(g.cell(1.0, v=g.vec(u * 22, v * 13, 0), rand=.0), .20, .17))
    if n == 'bora': return lambda g, u, v, a, b: (lambda k: (g.mix(a, '#f4eee4', k), g.mix(b, '#c9bcc0', k)))(g.step(g.math('ABSOLUTE', v - .60), .075, .070))
    if n == 'dong': return lambda g, u, v, a, b: (lambda k: (g.mix(a, '#2b2b33', k), g.mix(b, '#1c1c26', k)))(g.step(g.math('ABSOLUTE', g.math('PINGPONG', u, .5) - .25), .045, .040))
    if n == 'min': return lambda g, u, v, a, b: (lambda k: (g.mix(a, '#f4eee4', k), g.mix(b, '#c9bcc0', k)))(g.step(v - .66, .0, .004))
    if n == 'yun': return lambda g, u, v, a, b: (lambda k: (g.mix(a, '#d6607a', k), g.mix(b, '#a5445f', k)))(g.step(g.math('ABSOLUTE', v - .40), .016, .013))
    if n == 'chul': return lambda g, u, v, a, b: (lambda k: (g.mix(a, '#f6e27a', k), g.mix(b, '#cfa84c', k)))(g.step(g.math('ABSOLUTE', v - .58), .050, .046))
    return lambda g, u, v, a, b: (lambda k: (g.mix(a, '#fbf3df', k), g.mix(b, '#c7c3cf', k)))(g.step(g.math('ABSOLUTE', g.math('FRACT', v * 9) - .5), .11, .09))


def kid(n):
    q = KID[n]; W = q['w']; C = .945; K = 1.23; q0 = K / 1.17; SK = q['skin']; sk = toon('skin', *SK); fa = toon('face', *SK, ball=(0, .07, C + .12), face=(n, C, .1 * K), cut=.07); headshape(C, HEAD, fa, nose=(.006, .009, .009, .064), k=2.1, scale=K)
    for s in (-1, 1):
        with rec() as r: ball((.010, .019, .026), (0, 0, 0), sk, sub=3); tube([(s * .0095, -.007, .013), (s * .0125, .005, .015), (s * .0125, .010, .002), (s * .0095, .001, -.012)], .0014, toon('earl', SK[1], SK[1]), 6, 6)
        move(r.o, (s * .117 * q0, .010, C + .098 * q0), (.10, 0, s * .35))
    mark('Head'); tube([(0, .022, C + .04), (0, .018, C - .01), (0, .012, C - .045)], lambda t: .030 + .010 * max(0, t - .5) * 2, sk, 20); mark(neck(.905, .955))
    if n == 'hyun': specs(C, K)
    top = hairdo(n, C, K, q); bd = body(.58, .70, .70, .84); tee, slv, rb = toon('tee', *q['tee'], None if n == 'jun' else shirt(n)), toon('slv', *q['slv']), toon('rib', *q['rib'])
    T = ring([(z, x * W, a, b) for z, x, a, b in [(.535, .138, -.106, .106), (.60, .134, -.105, .100), (.68, .129, -.101, .094), (.76, .126, -.094, .090), (.84, .122, -.080, .086), (.885, .112, -.064, .078), (.912, .087, -.051, .064), (.928, .057, -.041, .057), (.936, .044, -.037, .053)]], 2.3); sd = sum(map(ord, n)); fo = lambda uu, p: p + Vector((math.sin(uu * TAU), -math.cos(uu * TAU), 0)) * fold(p, .0048, 1, sd)
    loop(lambda u, v: fo(u, T(u, .533 + .403 * v)), 84, 54, tee, .004); tube([T(i / 40, .934, .001) for i in range(41)], .0062, rb, 10); tube([T(i / 60, .536, .002) for i in range(61)], .0034, rb, 8); mark(bd)
    SH, EL, WR = (.108 * W, .010, .866), (.150 * W, .024, .735), (.170 * W, -.018, .612)
    for s in (-1, 1): arm(s, (s * SH[0], *SH[1:]), (s * EL[0], *EL[1:]), (s * WR[0], *WR[1:]), .048, .035, slv, sk, seed=s * 2 + sd, cuff=rb, short=0 if n == 'jun' else .80 if n in ('eun', 'soon') else .90)
    if n == 'jun':      # 앞섶이랑 똑딱단추, 넓은 밑단, 큰 주머니
        fl = lambda u, v, ex=0: T((u - .5) * .050 / W % 1, .540 + .388 * v, .0055 + ex); sheet(lambda u, v: fl(u, v), 6, 40, rb, .003); [ball((.0085, .0050, .0085), fl(.5, z, .0060), toon('snap', '#fbf5e8', '#cfc0b8'), sub=2) for z in (.10, .33, .56, .79)]; loop(lambda u, v: T(u, .500 + .050 * v, .012 - .006 * v), 84, 8, tee, .004); tube([T(i / 60, .500, .0130) for i in range(61)], .0040, rb, 8)
        for s in (-1, 1): sheet(lambda u, v, s=s: T((s * (.090 + .100 * u)) % 1, .570 + .075 * v, .0060 + .004 * math.sin(u * math.pi) * math.sin(v * math.pi)), 12, 8, tee, .003); sheet(lambda u, v, s=s: T((s * (.084 + .112 * u)) % 1, .636 + .022 * v, .0110), 12, 4, rb, .003)
        mark(bd)
    dn = toon('pants', *q['pants']); st = toon('stripe', '#fbf3df', '#cfbdb4'); PT = ring([(.47, .112 * W, -.086, .092), (.52, .120 * W, -.092, .098), (.57, .121 * W, -.094, .096)], 2.3); loop(lambda u, v: PT(u, .478 + .092 * v), 72, 10, dn, .005); mark(bd)
    for s in (-1, 1):
        lw = leg(s, .44, .54, .29, .36); hx = s * .060 * W; h = q['hem']; LG = [Vector((hx * .94, .002, .560)), Vector((hx * 1.04, 0, (.560 + h) / 2)), Vector((hx * 1.18, -.004, h))]; rr = lambda t: (.060 + .013 * t) * (.5 + .5 * W); sleeve(LG, rr, dn, .0058, 48, 30, s * 4 + sd, ((.45, .14, .0045), (.80, .09, .0045))); mark(lw)
        if n in ('dong', 'bora'):
            def strip(u, v, s=s, LG=LG): t = .08 + v * .92; x = t * 2; i = min(1, int(x)); c = LG[i].lerp(LG[i + 1], x - i); a = (u - .5) * .34 + s * math.pi / 2; r = rr(t) + .0066; return c + Vector((math.sin(a) * r, -math.cos(a) * r, 0))
            sheet(strip, 6, 26, st)['ol'] = .5; mark(lw)
        kx = hx * 1.10; flesh('leg', [('c', (kx, 0, .44), (kx, -.006, .335), .042, .035), ('b', (kx, -.016, .325), (.029, .027, .033)), ('c', (kx, -.002, .31), (kx, .010, .22), .035, .036), ('c', (kx, .010, .22), (kx, .010, .08), .035, .024)], sk, .006, 6, .7); mark(lw)
        hi = .165 if n in ('eun', 'dong') else .132; sleeve([(kx, .010, hi), (kx, .010, (hi + .06) / 2), (kx, .008, .06)], lambda t: .0350 - .005 * t, toon('sock', '#fbf5e8', '#cdbab6'), 0, 36, 24, s, ((.3, .2, .0030),), thick=.003)
        if n in ('eun', 'dong'): sleeve([(kx, .010, hi - .010), (kx, .010, hi - .016), (kx, .010, hi - .022)], lambda t: .0375, rb, 0, 36, 4, s, thick=.002)
        mark('LegL' + side(s)); shoe(kx, *q['shoe'], None, s); mark('Foot' + side(s))
    J = bones((0, 0, .55), (0, 0, .64), (0, .004, .765), (0, .014, .925), (SH, EL, WR), ((.058 * W, 0, .52), (.066 * W, -.004, .325), (.066 * W, .010, .075)))
    if top is not None: J['Tuft'] = (top, top + Vector((0, 0, .04)), 'Head')
    return 1.305, C, K, J


if __name__ == '__main__':
    A = args(); prev = A[0] == 'preview'; w = A[1] if prev else A[0]; reset(); H, C, K, J = kid(w); print('[kit] parts', len(bpy.data.objects))
    if prev:
        outline([o for o in bpy.data.objects if o.type == 'MESH']); p = A[-1]; V = {'': ((-1.15, -3.3, H * .75), (0, 0, H * .49), 26, (560, 800), (-.65, -.70, .75)), '_back': ((1.5, 3.1, H * .75), (0, 0, H * .49), 26, (560, 800), (.75, .60, .75))}
        for v in V: shoot(p.replace('.png', v + '.png'), *V[v])
    else:
        dress(C, K); o = join(w); bake(o, w, 2048, 8, floor=False, kinds=(('EMIT', '_e1', 'C', 1, 94), ('EMIT', '_e2', 'S', 1, 94))); finish(o, C); o.data.materials.clear(); o.data.materials.append(bpy.data.materials.new(w)); o.data.polygons.foreach_set('material_index', [0] * len(o.data.polygons)); a = rig(w, J, o); export(w, [a, o], arm=True)
