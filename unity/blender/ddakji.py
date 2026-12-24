# 딱지 여섯 장. 종이 두 장을 십자로 겹쳐 접은 모양 그대로: 앞은 날개 넷이 바람개비처럼 물려서 X자, 뒤는 반듯한 네모
# 미리 보기: PV=폴더 ./run.sh ddakji.py ddakji   뽑기: ./run.sh ddakji.py ddakji
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from mats import *
R = random.Random(7)
# 이름, 반쪽 길이, 두께, 부푼 정도, 결, 번들거림, 구김, 때
KIND = [('cal', .066, .0085, .0030, .62, .5, .35), ('milk', .058, .0105, .0040, .34, .25, .15), ('test', .062, .0060, .0024, .88, .9, .55), ('snack', .065, .0120, .0040, .44, .3, .30), ('book', .067, .0100, .0034, .50, .4, .30), ('king', .088, .0190, .0042, .46, .2, .50)]


def paper(n, k, gloss, wrinkle, aged):
    """접은 종이. 모서리가 하얗게 닳고, 접힌 데 때가 끼고, 구김이 잔잔함"""
    g = Graph(n); c, _ = g.image('papers2.png', g.uv('lab')); big = g.noise(22, 6, .65, v=g.sc((1, 1, 1), off=(k, 0, 0))); fine = g.noise(420, 4, .7); fib = g.noise(1, 4, .7, v=g.sc((900, 160, 300)))
    col = g.mix(c, g.mix(c, '#c79a58', .5, 'MULTIPLY'), g.step(big, .40, .72) * aged); col = g.mix(col, '#fff8ea', g.step(fine, .60, .78) * .16); col = g.mix(col, '#3c2c1e', g.step(g.noise(38, 6, .72, v=g.warp(.03, 40)), .60, .74) * aged * .45)
    cr = g.noise(34, 3, .5, v=g.warp(.035, 26)); cr = g.math('ABSOLUTE', cr - .5) * 2; line = g.step(cr, .05, .0) * wrinkle; col = g.mix(col, '#fffaf0', line * .16)
    ed = g.edge(.0028, 160, .36, .60); col = g.mix(col, '#f4ead6', ed * .7); col = g.mix(col, '#2a1d14', g.step(g.dirt(.012), .30, .95) * .62)
    return g.done(col, gloss + big * .12 + ed * .2, 0, cr * wrinkle * .7 + fib * .10 + fine * .06, .0011, .0006)


def layers(n, c1, c2):
    """옆구리. 겹겹이 접힌 종이 단면"""
    g = Graph(n); x, y, z = g.xyz(); w = (g.noise(30, 3) - .5) * .0012; s = g.math('FRACT', (z + w) * 620); k = g.step(s, .30, .12) + g.step(s, .84, .97); fine = g.noise(300, 3); col = g.mix(c1, c2, g.sat(k)); col = g.mix(col, '#6a543c', g.step(g.noise(40, 5), .52, .72) * .4); return g.done(col, .85, 0, g.sat(k) * -.6 + fine * .1, .0012, .0004)


def one(k):
    n, S_, T, B, gloss, wr, ag = KIND[k]; pm = paper(n, k, gloss, wr, ag); sm = layers(n + '_side', *(('#efe6d2', '#a8967a') if n != 'king' else ('#c89a58', '#6e4a22'))); u0, v0 = (k % 3) / 3, .5 if k < 3 else 0
    uv = lambda p, a=0, sc=.47, o=(.5, .5): (u0 + (o[0] + (p[0] * math.cos(a) - p[1] * math.sin(a)) * sc) / 3, v0 + (o[1] + (p[0] * math.sin(a) + p[1] * math.cos(a)) * sc) / 2)
    warp = lambda x, y: .0007 * mnoise.noise(Vector((x * 30 + k * 5, y * 30, 1)))                  # 손으로 접어서 반듯하지 않음
    skew = lambda x, y: (x * (1 + .012 * math.sin(k * 3 + y * 2)) + .010 * y * math.sin(k * 1.7), y * (1 + .012 * math.cos(k * 2 + x * 2)))
    puff = lambda x, y: B * max(0, 1 - abs(x) ** 3.2) * max(0, 1 - abs(y) ** 3.2)

    def slab(u, v):   # 옆면. 둥글게 접힘
        t = u * 4; i = int(t) % 4; f = (t - int(t)) * 2 - 1; e = 14; a = u * TAU - 3 * math.pi / 4; c, s = math.cos(a), math.sin(a); q = (abs(c) ** e + abs(s) ** e) ** (-1 / e); x, y = skew(c * q, s * q); h = (v - .5) * 2; r = 1 - .024 * h * h; return Vector((x * S_ * r, y * S_ * r, h * T / 2 + warp(x, y)))
    o = loop_(slab, 160, 8, sm)
    # 뒷면. 반듯한 네모 한 장에 다른 종이가 양옆으로 감겨 들어감
    def back(u, v): x, y = u * 2 - 1, v * 2 - 1; X, Y = skew(x, y); return Vector((X * S_ * .985, Y * S_ * .985, -T / 2 - puff(x, y) * .7 + warp(x, y)))
    sheet(lambda u, v: back(1 - u, v), 36, 36, pm, uv=lambda u, v: uv((u * 2 - 1, v * 2 - 1), 0, .30, (.52, .44) if n != 'test' else (.70, .62)))
    for s in (-1, 1): sheet(lambda u, v, s=s: (lambda x, y: back((1 - s * x) / 2, y) + Vector((0, 0, -.0011)))(.90 + .098 * (1 - u if s < 0 else u), v), 5, 36, pm, 0, uv=lambda u, v, s=s: uv((s * (.9 + .1 * (1 - u)), v * 2 - 1), math.pi / 2, .30, (.4, .5)))
    # 앞면 날개 넷. 한쪽 모서리는 옆 날개를 덮고 반대쪽은 밑으로 들어감
    for i in range(4):
        a = i * math.pi / 2
        def flap(u, v, a=a, i=i):
            s = -1.05 + 2.13 * u; r = .012 + .978 * v; x, y = s * r, -r; over = ss_(s, -.72, .96); z = T / 2 + puff(x, y) + .0002 + .0030 * over * min(1, r * 3 + .35) * (1 - .35 * ss_(r, .80, 1)) + .0012 * max(0, (s - .72) / .36) ** 2 * math.sin(r * 5 + i * 2 + k); X, Y = max(-1, min(1, x)), y; X, Y = X * math.cos(a) - Y * math.sin(a), X * math.sin(a) + Y * math.cos(a); X, Y = skew(X, Y); return Vector((X * S_ * .988, Y * S_ * .988, z + warp(X, Y)))
        def fuv(u, v, i=i): s = -1.05 + 2.13 * u; r = .012 + .978 * v; return uv((s * r, -r), i * math.pi / 2 + .0, .34, ((.42, .36), (.60, .44), (.44, .62), (.56, .54))[(i + k) % 4])
        sheet(lambda u, v, f=flap: f(1 - u, v), 30, 30, pm, 0, uv=lambda u, v, f=fuv: f(1 - u, v))
    if n == 'king':   # 청테이프로 십자로 감고 매직으로 왕
        tp = Graph('tape'); f = tp.noise(1, 3, .6, v=tp.sc((60, 900, 900))); m = tp.noise(26, 5); c = tp.mix('#2f8a5a', '#1f6a44', tp.step(m, .4, .7)); c = tp.mix(c, '#8fd0a8', tp.edge(.002, 160, .42, .66) * .5); c = tp.mix(c, '#16281c', tp.step(tp.dirt(.01), .35, .95) * .5); tp = tp.done(c, .36 + f * .2, 0, f * .5 + m * .2, .0008, .0004)
        for a in (0, math.pi / 2):
            def tape(u, v, a=a): x = (u - .5) * .46; y = v * 2 - 1; X, Y = x * math.cos(a) - y * math.sin(a), x * math.sin(a) + y * math.cos(a); return Vector((X * S_ * 1.002, Y * S_ * 1.002, T / 2 + puff(X, Y) + .0042 + (.0008 if a else 0) + .0004 * mnoise.noise(Vector((x * 9, y * 14, a)))))
            sheet(tape, 10, 44, tp, .0008)
            for s in (-1, 1): sheet(lambda u, v, a=a, s=s: (lambda x, y, z: Vector((x * math.cos(a) - y * math.sin(a), x * math.sin(a) + y * math.cos(a), z)))((u - .5) * .46 * S_, s * S_ * 1.012, (T / 2 + .0044) - v * (T + .0055)), 8, 6, tp, .0008)
            sheet(lambda u, v, a=a: (lambda x, y: Vector((x * math.cos(a) - y * math.sin(a), x * math.sin(a) + y * math.cos(a), 0)) * S_ * 1.002 + Vector((0, 0, -T / 2 - puff(x, y) * .7 - .0016 - (.0008 if a else 0))))((.5 - u) * .46, v * 2 - 1), 10, 44, tp, .0008)
        ink = Graph('ink'); w = ink.noise(180, 3); ink = ink.done(ink.mix('#1c1a22', '#34303a', w), .5, 0, w * .1, .0003, .0002)
        rg = lambda x, y, q, h: [(x + math.cos(t / 16 * TAU) * q, y + math.sin(t / 16 * TAU) * h) for t in range(17)]
        for P in (rg(-.38, .60, .30, .26), [(-.38, .20), (-.38, .0)], [(-.92, -.06), (-.35, -.01), (.22, .0)], [(.56, .95), (.58, .4), (.56, -.12)], [(.58, .42), (.92, .45)], rg(.02, -.62, .36, .27)):
            for zz, fl in ((T / 2 + B + .0066, 1), (-T / 2 - B * .7 - .0040, -1)): tube([Vector((x * S_ * .235 * fl, y * S_ * .235, zz)) for x, y in P], lambda t: .0023, ink, 8, 3, True, .22)


def ss_(x, a, b): t = max(0, min(1, (x - a) / (b - a))); return t * t * (3 - 2 * t)


def loop_(f, nu, nv, mat):
    o = sheet(lambda u, v: f(u % 1.0, v), nu, nv, mat); bm = bmesh.new(); bm.from_mesh(o.data); bmesh.ops.remove_doubles(bm, verts=bm.verts, dist=1e-6); bm.to_mesh(o.data); bm.free(); o.data.shade_smooth(); return o


def ddakji():
    for k in range(len(KIND)):
        with rec() as r: one(k)
        part('dk_' + KIND[k][0], r.o, (0, 0, 0), (k * .5 - 1.25, 0, .06))


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; reset(); ddakji(); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    if prev:
        for o in obs:   # 앞뒤로 두 줄
            pass
        for k, (n, (pv, up)) in enumerate(PARTS.items()):
            mine = [o for o in obs if 'part_' + n in o.vertex_groups]; M = Matrix.Translation(-up)
            for o in mine: q = o.copy(); q.data = o.data.copy(); bpy.context.collection.objects.link(q); q.data.transform(M); o.data.transform(M); X = Vector(((k % 3 - 1) * .40 - .085, .26 - (k // 3) * .27, .02)); o.location = X; q.location = X + Vector((.18, 0, 0)); o.rotation_euler = (.0, .0, .25); q.rotation_euler = (math.pi, 0, -.3)
        obj('g', [(-3, -3, 0), (3, -3, 0), (3, 3, 0), (-3, 3, 0)], [(0, 1, 2, 3)], concrete('gr')); preview(A[-1], (0, -.85, .85), (0, .085, .01), 40, (1500, 900), 32)
    else:
        o = join('ddakji', obs); soft(o, 50); bake(o, 'ddakji', 4096, 14, floor=False); one_material(o, 'ddakji'); L = split(o); L = [q for q in L if len(q.data.polygons)]; export('ddakji', L)
