# 딱지 여섯 장. 종이 두 장을 띠로 접어 십자로 물린 모양 그대로: 위아래 세모는 띠 가, 양옆 세모는 띠 나. 세모마다 볼록하고, 접힌 모서리 하나가 옆 세모를 덮음. 뒤는 반듯한 네모
# 미리 보기: PV=폴더 ./run.sh ddakji.py ddakji   뽑기: ./run.sh ddakji.py ddakji
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from mats import *
R = random.Random(7)
# 이름, 반쪽 길이, 두께, 부푼 정도, 결, 번들거림, 구김, 때
KIND = [('cal', .066, .0046, .0024, .62, .5, .35), ('milk', .058, .0056, .0027, .34, .25, .15), ('test', .062, .0032, .0018, .88, .9, .45), ('snack', .065, .0064, .0028, .44, .3, .30), ('book', .067, .0052, .0025, .50, .4, .30), ('king', .088, .0092, .0036, .46, .2, .50)]


def paper(n, k, gloss, wrinkle, aged):
    """접은 종이. 모서리가 하얗게 닳고, 접힌 데 때가 끼고, 구김이 잔잔함"""
    g = Graph(n); c, _ = g.image('flaps.png', g.uv('lab')); big = g.noise(22, 6, .65, v=g.sc((1, 1, 1), off=(k, 0, 0))); fine = g.noise(420, 4, .7); fib = g.noise(1, 4, .7, v=g.sc((900, 160, 300)))
    col = g.mix(c, g.mix(c, '#c79a58', .5, 'MULTIPLY'), g.step(big, .40, .72) * aged); col = g.mix(col, '#fff8ea', g.step(fine, .60, .78) * .16); col = g.mix(col, '#3c2c1e', g.step(g.noise(38, 6, .72, v=g.warp(.03, 40)), .60, .74) * aged * .45)
    cr = g.noise(34, 3, .5, v=g.warp(.035, 26)); cr = g.math('ABSOLUTE', cr - .5) * 2; line = g.step(cr, .05, .0) * wrinkle; col = g.mix(col, '#fffaf0', line * .16)
    ed = g.edge(.0010, 160, .40, .66); col = g.mix(col, '#f4ead6', ed * .5); col = g.mix(col, '#2a1d14', g.step(g.dirt(.006), .30, .95) * .60)
    return g.done(col, gloss + big * .12 + ed * .2, 0, cr * wrinkle * .7 + fib * .10 + fine * .06, .0011, .0006)


def layers(n, c1, c2):
    """옆구리. 겹겹이 접힌 종이 단면"""
    g = Graph(n); x, y, z = g.xyz(); w = (g.noise(30, 3) - .5) * .0012; s = g.math('FRACT', (z + w) * 620); k = g.step(s, .30, .12) + g.step(s, .84, .97); fine = g.noise(300, 3); col = g.mix(c1, c2, g.sat(k)); col = g.mix(col, '#6a543c', g.step(g.noise(40, 5), .52, .72) * .4); return g.done(col, .85, 0, g.sat(k) * -.6 + fine * .1, .0012, .0004)


def one(k):
    n, S_, T, B, gloss, wr, ag = KIND[k]; pm = paper(n, k, gloss, wr, ag); sm = layers(n + '_side', *(('#efe6d2', '#a8967a') if n != 'king' else ('#c89a58', '#6e4a22'))); u0, v0 = (k % 3) / 3, (1 - k // 3) / 4
    uv = lambda x, y, b=0: (u0 + (.5 + max(-.497, min(.497, x * .455))) / 3, v0 + (0 if b else .5) + (.5 + max(-.497, min(.497, y * .455))) / 4)      # 띠 가는 윗두 줄, 나는 아랫두 줄
    warp = lambda x, y: .0011 * mnoise.noise(Vector((x * 1.6 + k * 5, y * 1.6, 1))) + .0004 * mnoise.noise(Vector((x * 5 + k * 3, y * 5, 7)))              # 손으로 접어서 반듯하지 않음
    skew = lambda x, y: (x * (1 + .010 * math.sin(k * 3 + y * 2)) + .012 * y * math.sin(k * 1.7), y * (1 + .010 * math.cos(k * 2 + x * 2)))
    rho = lambda t: T / 2 * (1 - .42 * abs(t) ** 6)                       # 접힌 모서리 반지름. 귀로 갈수록 얇아짐
    RL = .06                                                             # 접힌 변 하나가 말려 내려가는 데

    def top(t, r):   # 세모 하나의 높이. t는 옆으로(-1~1), r은 가운데에서 변까지(0~1)
        bul = math.sin(math.pi * min(1, r) ** 1.15) ** .8 * max(0, 1 - abs(t) ** 2.4) ** .9 if 0 < r < 1 else 0
        return T / 2 + (rho(t) - T / 2) * r ** 5 + B * bul + (.0016 * ss_(-t, .15, .97) - .0004 * ss_(t, .6, 1)) * (1 - ss_(r, .86, 1)) * ss_(r, 0, .10)

    def turn(X, Y, z, a): X, Y = X * math.cos(a) - Y * math.sin(a), X * math.sin(a) + Y * math.cos(a); p = skew(X, Y); return Vector((p[0] * S_, p[1] * S_, z + warp(X, Y)))
    e = T / 2 / S_
    for i in range(4):
        a = i * math.pi / 2; odd = i % 2

        def flap(u, v, a=a, i=i, odd=odd):
            roll = max(0, (RL - u) / RL); t = -1 + 2 * max(0, u - RL) / (1 - RL); wav = .010 * math.sin(i * 2.1 + k)
            if v < .60:                                                  # 앞면 세모
                r = .022 + .978 * (v / .60) ** .9; z = top(t, r); k_ = (1 - ss_(r, .90, 1)); x = t * r - .014 * math.sin(roll * math.pi / 2) * k_ - .010 * k_ * (roll > 0 or t < -.98); return turn(x, -r * (1 - e) + wav * r * (1 - r), z - .0021 * (1 - math.cos(roll * math.pi / 2)) * k_, a)
            if v < .80:                                                  # 접혀서 뒤로 넘어가는 변
                th = (v - .60) / .20 * math.pi; q = rho(t); return turn(t, -(1 - e) - e * math.sin(th) * (1 + .22 * (1 - t * t)), q * math.cos(th), a)
            r = 1 - (v - .80) / .20 * (.22 if odd else 1); w = max(0, 1 - t * t) * max(0, 1 - r * r)
            return turn(t * (1 if odd else 1 - .020 * ss_(1 - r, 0, .10)), -r * (1 - e), -rho(t * r ** 3) - B * .55 * w ** .8 * (0 if odd else 1) + (.0012 * ss_(1 - r, 0, .15) if odd else 0), a)

        def fuv(u, v, a=a, odd=odd):
            t = -1 + 2 * max(0, u - RL) / (1 - RL)
            if v < .60: r = .022 + .978 * (v / .60) ** .9; x, y = t * r, -r
            elif v < .80: x, y = t, -1 - (v - .60) / .20 * .09
            else: r = 1 - (v - .80) / .20 * (.22 if odd else 1); x, y = -t, -r
            return uv(x * math.cos(a) - y * math.sin(a), x * math.sin(a) + y * math.cos(a), odd)
        sheet(lambda u, v, f=flap: f(1 - u, v), 24, 40, pm, 0, uv=lambda u, v: fuv(1 - u, v))      # 겉이 바깥을 보게
    # 속. 벌어진 귀로 겹겹이 접힌 종이가 조금 보임
    def rim(u, q): k_ = u * 4 % 4; e_ = (k_ % 1) * 2 - 1; return [(e_ * q, -q), (q, e_ * q), (-e_ * q, q), (-q, -e_ * q)][int(k_)]
    for q in range(3):
        zz = (q - 1) * T * .24; c = .955 - .02 * abs(q - 1); sheet(lambda u, v, c=c, zz=zz: (lambda x, y: Vector((skew(x, y)[0] * S_, skew(x, y)[1] * S_, zz + warp(x, y))))(*rim(u, c - .13 * v)), 32, 1, sm, T * .16)      # 가장자리만. 속까지 다 만들면 그림 자리만 먹음

    def topz(X, Y):  # 겉면 높이. 테이프랑 글씨 얹을 때
        out = []
        for dx, dy in ((0, 0), (.07, 0), (-.07, 0), (0, .07), (0, -.07)):
            x, y = max(-.999, min(.999, X + dx)), max(-.999, min(.999, Y + dy)); r = max(abs(x), abs(y), .02); t = (x if y < 0 else -x) / r if abs(y) >= abs(x) else (y if x > 0 else -y) / r; out.append(top(t, r))
        return max(out[0], sum(out) / 5) + warp(X, Y)
    botz = lambda X, Y: -T / 2 - B * .55 * (max(0, 1 - X * X) * max(0, 1 - Y * Y)) ** .8 + warp(X, Y)
    if n == 'king':   # 청테이프로 십자로 감고 매직으로 왕
        tp = Graph('tape'); f = tp.noise(1, 3, .6, v=tp.sc((60, 900, 900))); m = tp.noise(26, 5); c = tp.mix('#2f8a5a', '#1f6a44', tp.step(m, .4, .7)); c = tp.mix(c, '#8fd0a8', tp.edge(.002, 160, .42, .66) * .5); c = tp.mix(c, '#16281c', tp.step(tp.dirt(.01), .35, .95) * .5); tp = tp.done(c, .36 + f * .2, 0, f * .5 + m * .2, .0008, .0004)
        for a in (0, math.pi / 2):
            up = .0007 if a else 0; spin = lambda x, y, a=a: (x * math.cos(a) - y * math.sin(a), x * math.sin(a) + y * math.cos(a))
            def tape(u, v, spin=spin, up=up):   # 앞면을 지나 옆을 돌아 뒷면까지 한 줄로
                x = (u - .5) * .46; q = v * 4
                if q < 1.5: y = 1 - q / 1.5 * 2; X, Y = spin(x, y); p = skew(X, Y); return Vector((p[0] * S_, p[1] * S_, topz(X, Y) + .0010 + up))
                if q < 2: th = (q - 1.5) / .5 * math.pi; X, Y = spin(x, -1 - (.0014 + up) / S_ * math.sin(th) - .012 * math.sin(th)); p = skew(X, Y); return Vector((p[0] * S_, p[1] * S_, (T / 2 + .0010 + up) * math.cos(th) + warp(X, Y)))
                if q < 3.5: y = -1 + (q - 2) / 1.5 * 2; X, Y = spin(x, y); p = skew(X, Y); return Vector((p[0] * S_, p[1] * S_, botz(X, Y) - .0010 - up))
                th = (q - 3.5) / .5 * math.pi; X, Y = spin(x, 1 + (.0014 + up) / S_ * math.sin(th) + .012 * math.sin(th)); p = skew(X, Y); return Vector((p[0] * S_, p[1] * S_, -(T / 2 + .0010 + up) * math.cos(th) + warp(X, Y)))
            sheet(tape, 10, 72, tp, .0005)
        ink = Graph('ink'); w = ink.noise(180, 3); ink = ink.done(ink.mix('#1c1a22', '#34303a', w), .5, 0, w * .1, .0003, .0002)
        rg = lambda x, y, q, h: [(x + math.cos(t / 16 * TAU) * q, y + math.sin(t / 16 * TAU) * h) for t in range(17)]
        for P in (rg(-.38, .60, .30, .26), [(-.38, .20), (-.38, .0)], [(-.92, -.06), (-.35, -.01), (.22, .0)], [(.56, .95), (.58, .4), (.56, -.12)], [(.58, .42), (.92, .45)], rg(.02, -.62, .36, .27)):
            for fl in (1, -1): tube([Vector((x * S_ * .235 * fl, y * S_ * .235, topz(x * .235, y * .235) + .0023 if fl > 0 else botz(-x * .235, y * .235) - .0023)) for x, y in P], lambda t: .0021, ink, 8, 3, True, .22)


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
