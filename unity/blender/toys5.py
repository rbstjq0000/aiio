# 종이비행기 셋이랑 뒷날개, 나뭇잎(bi)
# 미리 보기: PV=폴더 ./run.sh toys5.py bi   뽑기: ./run.sh toys5.py bi
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys import *


def paper(k):
    g = Graph('pp%d' % k); c, _ = g.image('bihaeng.png', g.uv('lab')); n = g.noise(30, 4); f = g.noise(420, 3, .7); x, y, z = g.xyz(); cr = g.step(g.noise(1, 3, .6, v=g.sc((30, 90, 30), v=g.warp(.01, 30))), .60, .66)
    col = g.mix(c, '#d8cdb0', n * .22); col = g.mix(col, '#8a7a5c', g.step(g.dirt(.004), .4, 1) * .35); return g.done(col, .86, 0, n * .3 + f * .1 + cr * .2, .0004, .0006)


def plane(k, lead, trail, span, dih, d, tail, nose, m, lift, tip=0):
    """앞이 -y. lead(u), trail(u)는 날개 앞뒤 끝, d는 몸통 깊이. 뒷날개는 따로 뽑음"""
    uv = lambda p: ((k + .5 + max(-.98, min(.98, -p.x / .115)) * .5) / 3, 1 - max(.01, min(.99, (p.y + .135) / .29))); HG = .020
    def sh(f, nu, nv, th=.0005):
        o = sheet(f, nu, nv, m, th, uv=lambda u, v: uv(f(u, v))); return o
    top = lambda x, y: dih * x + .0035 * math.sin(max(0, min(1, x / span)) * math.pi) * (1 if y < 0 else .5) + (max(0, x - span + tip) * 1.6 if tip else 0)
    with rec() as r:
        for s in (1, -1):
            def wing(u, v): x = .0016 + (span - .0016) * u; y0, y1 = lead(u), trail(u) - (HG if u > .22 else 0); y = y0 + (y1 - y0) * v; return Vector((s * x, y, top(x, y)))
            sh(wing, 36, 30)
            def flap2(u, v): x = .0016 + (span * .52) * u * (1 - .55 * v); y = lead(min(1, x / span)) + .004 + (trail(0) - HG - lead(0)) * .56 * v; return Vector((s * x, y, top(x, y) - .0011))
            sh(flap2, 14, 14)
            def body(u, v): y = nose + (tail - nose) * u; q = d * min(1, u * 1.9) ** .8; return Vector((s * (.0016 + .0022 * math.sin(v * math.pi) * u), y, .0005 - q * v))
            sh(body, 30, 8)
        if k == 1: sh(lambda u, v: Vector(((u - .5) * .016 * (1 - v), -.012 + v * .026, -d * .98 - .0008 + .002 * v)), 6, 6)      # 배꼽
    part('p%d' % k, r.o, (0, 0, 0), lift)
    with rec() as r:
        for s in (1, -1):
            def fl(u, v): x = .0016 + (span - .0016) * (.225 + .775 * u); y = trail(x / span) - HG + HG * v; return Vector((s * x, y, top(x, y)))
            sh(fl, 26, 4)
    part('f%d' % k, r.o, (0, trail(.5) - HG, 0), lift)


def bi():
    L = lambda pts: (lambda u: next(a[1] + (b[1] - a[1]) * (u - a[0]) / (b[0] - a[0]) for a, b in zip(pts, pts[1:]) if u <= b[0] + 1e-6))
    plane(0, L([(0, -.125), (1, .110)]), L([(0, .145), (1, .145)]), .052, .16, .040, .145, -.125, paper(0), (0, 0, .06))
    plane(1, L([(0, -.090), (.16, -.086), (1, .062)]), L([(0, .125), (1, .112)]), .084, .14, .032, .125, -.090, paper(1), (.25, 0, .06))
    plane(2, L([(0, -.075), (.26, -.070), (1, .000)]), L([(0, .105), (1, .098)]), .108, .10, .026, .105, -.075, paper(2), (.55, 0, .06), .014)
    lf = tiny('lf', '#7d9440', .6, .2)
    with rec() as r: sheet(lambda u, v: Vector(((u - .5) * .030 * math.sin(max(.02, v) ** .7 * math.pi) , (v - .5) * .055, .004 * math.cos((u - .5) * 5) + .006 * (v - .5) ** 2 * 4)), 8, 12, lf, .0004); tube([Vector((0, .026, .004)), Vector((0, .040, .006))], .0008, lf, 6)
    part('leaf', r.o, (0, 0, 0), (.8, 0, .02))


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    if prev: obj('g', [(-9, -9, -.0005), (9, -9, -.0005), (9, 9, -.0005), (-9, 9, -.0005)], [(0, 1, 2, 3)], wood('gw')); preview(A[-1], (.36, -.62, .46), (.29, 0, .04), 48, (1500, 800), 32, power=2.6)
    else: o = join(what, obs); soft(o, 42); bake(o, what, 2048, 14, floor=False); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
