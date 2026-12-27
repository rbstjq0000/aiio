# 새 놀이 물건(nolx): 피구공, 물총 둘이랑 펌프 손잡이, 인라인 스케이트 한 짝, 고무 대야 물
# 미리 보기: PV=폴더 ./run.sh toys6.py nolx   뽑기: ./run.sh toys6.py nolx
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys4 import *


def pigong():
    """물렁한 고무공. 노란 바탕에 하얀 띠, 띠 사이는 골이 파여 있음"""
    a = dusty('pa', '#f2b632', .5, 0, 0, .6); b = dusty('pb', '#f4efe2', .5, 0, 0, .7); c = dusty('pc', '#c5402f', .5, 0, 0, .6); R = .112; obs = []
    def band(t0, t1, m, n=9): obs.append(lathe([(max(0, math.cos(t)) * r, math.sin(t) * r) for t, r in [(t0 + (t1 - t0) * i / n, R - .0024 * math.exp(-(min(i, n - i) / .8) ** 2)) for i in range(n + 1)]], (0, 0, 0), m, 48))
    h = math.pi / 2; band(-h, -.62, a); band(-.62, -.40, c, 5); band(-.40, .40, b, 10); band(.40, .62, c, 5); band(.62, h, a); part('pigong', obs, (0, 0, 0), (0, 0, .3))


def gunA():
    """동그란 물통 달린 작은 물총. 총구가 -y, 손잡이 위가 원점"""
    g = shiny('ga', '#3fbf5a', .16); y = shiny('gy', '#ffd23c', .2); r = shiny('gr', '#ee5a35', .22); k = tiny('gk', '#22262c', .3)
    with rec() as q:
        tube([Vector((0, .034, .022)), Vector((0, -.02, .024)), Vector((0, -.075, .022)), Vector((0, -.118, .021))], lambda t: .0205 - .0075 * t ** 1.5, g, 24, 6); ball(.031, (0, .012, .060), y, sub=4); cyl(.010, .012, (0, .012, .092), r, n=24, bev=.003); cyl(.0085, .020, (0, -.124, .021), r, (math.pi / 2, 0, 0), n=20, bev=.002)
        tube([Vector((0, .018, .012)), Vector((0, .026, -.020)), Vector((0, .034, -.058))], lambda t: .0155 + .002 * math.sin(t * 9), g, 16, 5, flat=.72); tube([Vector((0, -.018, .006)), Vector((0, -.022, -.010)), Vector((0, -.016, -.022))], .0042, r, 10, 4); tube([Vector((0, -.040, .006)), Vector((0, -.038, -.024)), Vector((0, -.014, -.034)), Vector((0, .018, -.026))], .0036, g, 10, 5)
        for i in range(4): cyl(.0212 - .0012 * i, .004, (0, -.055 - i * .011, .0225), y, (math.pi / 2, 0, 0), n=24, bev=.0015)
        box((.004, .018, .006), (0, -.020, .046), k, bev=.001)
    part('gunA', q.o, (0, 0, 0), (0, 0, .08))


def gunB():
    """펌프질하는 큰 물총"""
    b = shiny('gb', '#2f78d8', .18); y = shiny('gt', '#c9ee4a', .12); o_ = shiny('go', '#ff7a2c', .2); k = tiny('gk2', '#1f2228', .35)
    with rec() as q:
        box((.036, .150, .046), (0, .010, .018), b, bev=.012, seg=4); tube([Vector((0, -.05, .026)), Vector((0, -.15, .026)), Vector((0, -.240, .026))], lambda t: .0150 - .003 * t, b, 20, 3); cyl(.0145, .030, (0, -.236, .026), o_, (math.pi / 2, 0, 0), .0115, n=24, bev=.003); cyl(.006, .012, (0, -.254, .026), k, (math.pi / 2, 0, 0), n=16, bev=.001)
        tube([Vector((0, .074, .070)), Vector((0, .02, .078)), Vector((0, -.050, .072))], lambda t: .037 * math.sin((.03 + .94 * t) * math.pi) ** .42, y, 28, 10); cyl(.013, .016, (0, .085, .074), o_, (math.pi / 2, 0, 0), n=24, bev=.003); cyl(.0085, .15, (0, -.130, -.004), k, (math.pi / 2, 0, 0), n=16, bev=.002)
        tube([Vector((0, .040, .002)), Vector((0, .052, -.032)), Vector((0, .064, -.074))], lambda t: .0170 + .002 * math.sin(t * 11), b, 16, 5, flat=.72); tube([Vector((0, .002, -.004)), Vector((0, -.004, -.022)), Vector((0, .004, -.034))], .0046, o_, 10, 4); tube([Vector((0, -.022, -.004)), Vector((0, -.020, -.040)), Vector((0, .010, -.050)), Vector((0, .046, -.040))], .0040, b, 10, 5)
        for s in (1, -1): box((.003, .060, .010), (s * .0185, .010, .024), o_, bev=.001)
    part('gunB', q.o, (0, 0, 0), (.25, 0, .10))
    with rec() as q:
        cyl(.0175, .078, (0, -.128, -.004), o_, (math.pi / 2, 0, 0), n=28, bev=.006); [cyl(.0192, .006, (0, -.104 - i * .016, -.004), o_, (math.pi / 2, 0, 0), n=28, bev=.002) for i in range(4)]
    part('pumpB', q.o, (0, 0, 0), (.25, .1, .05))


def blade():
    """인라인 스케이트. 발끝이 -y, 발바닥이 z=0(바퀴는 그 아래)"""
    s = shiny('ba', '#3b4048', .3); c = shiny('bc', '#c8ccd2', .25); d = shiny('bd', '#2f6fd0', .25); w = tiny('bw_', '#e9e2c4', .4); k = tiny('bk', '#17181b', .5); f = dusty('bf', '#20242c', .9, 700, 0, .3)
    def shell(u, v):
        a = u * TAU; y = math.sin(a); top = .050 + .060 * (y * .5 + .5) ** 1.6; r = 1 - .10 * v; return Vector((math.cos(a) * (.047 - .006 * y) * r, y * .108 * r - .014 + (.016 * v if y < 0 else -.012 * v), .002 + top * v))
    with rec() as q:
        sheet(shell, 72, 16, s, .004); sheet(lambda u, v: (lambda y, w_: Vector((math.sin((u - .5) * math.pi) * w_, y, .050 + .018 * v + math.cos((u - .5) * math.pi) * .018)))(-.118 + v * .110, .043 * math.sin(min(1, v * 2.2 + .12) * math.pi / 2)), 24, 18, s, .003)
        lathe([(.046, .070), (.049, .076), (.050, .150), (.047, .158), (.043, .156), (.042, .080)], (0, .036, 0), d, 48); lathe([(.041, .150), (.044, .166), (.040, .172), (.036, .160)], (0, .036, 0), f, 40)
        for z, y in ((.062, -.050), (.094, -.012), (.132, -.012)): tube([Vector((math.sin(t) * .0485, y - math.cos(t) * .034, z)) for t in [-1.5 + i * .3 for i in range(11)]], .0050, c, 8, flat=.4); box((.008, .018, .012), (.0465, y, z), c, bev=.002)
        for e in (1, -1): box((.003, .205, .030), (e * .0145, -.012, -.014), c, bev=.001); box((.003, .120, .016), (e * .0145, -.012, -.034), c, bev=.001)
        for i in range(4): y = -.090 + i * .052; cyl(.0255, .021, (0, y, -.040), w, (0, math.pi / 2, 0), n=36, bev=.008); cyl(.0110, .026, (0, y, -.040), k, (0, math.pi / 2, 0), n=20, bev=.002); cyl(.0045, .036, (0, y, -.040), c, (0, math.pi / 2, 0), n=12, bev=.001)
        cyl(.014, .034, (0, .108, -.030), k, (.5, 0, 0), n=20, bev=.004)
    part('blade', q.o, (0, 0, 0), (.55, 0, .07))


def nolx(): pigong(); gunA(); gunB(); blade()


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    if prev: obj('g', [(-9, -9, -.0005), (9, -9, -.0005), (9, 9, -.0005), (-9, 9, -.0005)], [(0, 1, 2, 3)], wood('gw')); preview(A[-1], (.95, -.95, .55), (.25, 0, .08), 34, (1500, 800), 32, power=2.6)
    else: o = join(what, obs); soft(o, 42); bake(o, what, 2048, 14, floor=False); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
