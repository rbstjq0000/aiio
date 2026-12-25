# 요요랑 끈끈이 손(yoki). 문방구에서 파는 것
# 미리 보기: PV=폴더 ./run.sh toys3.py yoki   뽑기: ./run.sh toys3.py yoki
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys import *


def yoyo(k, body, rim, cap, star):
    """나비 모양 요요. 축이 z, 가운데가 원점"""
    b = plastic('yb%d' % k, body, .16, 3, .25); rm = shiny('yr%d' % k, rim, .2); cp = plastic('yc%d' % k, cap, .3, 5, .3); st = shiny('ys%d' % k, star, .25); ax = shiny('yx', '#c9ced2', .2)
    with rec() as r:
        for s in (1, -1):
            pr = [(.0040, .0012), (.0075, .0013), (.0110, .0024), (.0175, .0062), (.0238, .0112), (.0262, .0136), (.0275, .0156), (.0276, .0170), (.0268, .0180), (.0250, .0182), (.0240, .0174), (.0232, .0160), (.0215, .0152)]
            lathe([(a, z * s) for a, z in (pr if s > 0 else pr[::-1])], (0, 0, 0), b, 64)
            q = [(.0277, .0150), (.0283, .0154), (.0283, .0166), (.0277, .0171)]; lathe([(a, z * s) for a, z in (q if s > 0 else q[::-1])], (0, 0, 0), rm, 64)
            c = [(.0220, .0148), (.0216, .0156), (.0130, .0163), (0, .0166)]; lathe([(a, z * s) for a, z in (c if s > 0 else c[::-1])], (0, 0, 0), cp, 56)
            # 옆면에 휘어진 날개 셋. 돌 때 도는 게 보이게
            for i in range(3):
                a0 = i * TAU / 3; tube([Vector((math.cos(a0 + t * 1.15) * (.0055 + .0128 * t), math.sin(a0 + t * 1.15) * (.0055 + .0128 * t), s * (.0166 - .0004 * t))) for t in [j / 7 for j in range(8)]], lambda t: .0024 * (1 - t * .78), st, 8, 2, flat=1)
            ball((.0050, .0050, .0020), (0, 0, s * .0166), rm, sub=3)
        lathe([(0, -.0016), (.0032, -.0016), (.0032, .0016), (0, .0016)], (0, 0, 0), ax, 20)
        lathe([(.0033, -.0009), (.0070, -.0008), (.0074, 0), (.0070, .0008), (.0033, .0009)], (0, 0, 0), plastic('yt', '#efe9da', .9, 7, .8), 36)
    part('yo%d' % k, r.o, (0, 0, 0), ((k - .5) * .07, .06, .02))


def sticky(k, c, tip):
    """끈끈이 손. 손목이 원점, 손가락이 +y, 바닥이 z=0. 말랑한 젤리"""
    f = [(-.0118, .021, -.36, .0036, .0105), (-.0046, .0262, -.10, .0038, .0128), (.0036, .0268, .08, .0038, .0132), (.0112, .0232, .30, .0035, .0112)]
    b = [(0, .0125, .0008, .0142, .0128, .0038), (0, .0040, .0010, .0082, .0085, .0036), (0, -.0015, .0014, .0036, .0060, .0030)]
    for x, y, a, w, l in f:
        for j in range(17): t = j / 16 - .5; b.append((x - math.sin(-a) * t * l * 1.5, y + math.cos(a) * t * l * 1.5 + .002, .0010, w * (.98 - .20 * t + .10 * max(0, t - .3) * 5), w * 1.05, .0034))
    for j in range(13): t = j / 12; b.append((.0110 + t * .0100, .0090 + t * .0095, .0010, .0042 - .0004 * t, .0043, .0034))
    o = blob(b, 'kk%d' % k, 1.25, .00042, 5200)
    g = Graph('kg%d' % k); gl = g.step(g.cell(520, rand=1), .30, .20); col = g.mix(c, tip, g.step(g.noise(60, 3), .35, .75) * .55); col = g.mix(col, '#ffffff', gl * .35); m = g.done(col, .07, 0, gl * .05, .0002, .0010); o.data.materials.clear(); o.data.materials.append(m); o.data.polygons.foreach_set('material_index', [0] * len(o.data.polygons))
    part('kk%d' % k, [o], (0, 0, 0), ((k - .5) * .06, -.06, .002))


def yoki():
    yoyo(0, '#0a3cb4', '#e0a818', '#f2c81e', '#d8241c'); yoyo(1, '#c00f16', '#c9ced2', '#16181e', '#f2c22e')
    sticky(0, '#6fe03a', '#c8f57a'); sticky(1, '#ff5aa0', '#ffb0d0')
    si = shiny('coin', '#b9bec2', .26)
    with rec() as r:
        lathe([(0, 0), (.0116, 0), (.0120, .0004), (.0120, .0014), (.0116, .0018), (.0108, .0018), (.0104, .0014), (0, .0014)], (0, 0, 0), si, 56)
        for i in range(5): ball((.0011, .0030, .0006), (math.cos(i * TAU / 5) * .0042, math.sin(i * TAU / 5) * .0042, .0015), si, (0, 0, i * TAU / 5 - math.pi / 2), 2)
        ball((.0014, .0014, .0008), (0, 0, .0015), si, sub=2)
    part('coin', r.o, (0, 0, 0), (-.05, 0, .0))
    cd = plastic('cdy', '#f08a24', .12, 3, .1); wp = shiny('cdw', '#f6d9a0', .12)
    with rec() as r:
        ball((.0092, .0092, .0070), (0, 0, .0072), cd, sub=4)
        for s in (1, -1): sheet(lambda u, v, s=s: Vector((s * (.0080 + v * .0125), (u - .5) * (.0050 + .0170 * v), .0072 + math.sin(u * 22) * .0016 * v)), 34, 8, wp); tube([Vector((s * .0084, 0, .0072)), Vector((s * .0100, 0, .0072))], .0028, wp, 14)
    part('candy', r.o, (0, 0, 0), (-.02, 0, 0))
    pp = plastic('tk', '#f3ecd6', .8, 4, .5); rd = plastic('tkr', '#d8362e', .7, 4, .4)
    with rec() as r: box((.026, .020, .0012), (0, 0, .0006), pp, bev=.0002); box((.026, .020, .0010), (.0006, .0004, .0020), pp, (.03, .05, 0), bev=.0002); box((.018, .0024, .0003), (.0006, .004, .0027), rd, (.03, .05, 0), bev=0); box((.012, .0024, .0003), (-.0020, -.002, .0026), rd, (.03, .05, 0), bev=0)
    part('note', r.o, (0, 0, 0), (.01, 0, 0))
    gd = shiny('rg', '#e2b43a', .16); gm = shiny('rgm', '#e8305a', .06)
    with rec() as r: tube([Vector((math.cos(a) * .0088, math.sin(a) * .0088, .0014)) for a in [i * TAU / 40 for i in range(41)]], .0013, gd, 10); lathe([(0, 0), (.0042, .0006), (.0046, .0020), (.0036, .0032), (0, .0036)], (0, .0104, .0008), gd, 18); ball((.0036, .0036, .0030), (0, .0104, .0040), gm, sub=2)
    part('ring', r.o, (0, 0, 0), (.04, 0, 0))
    dw = plastic('dw', '#f6f2e8', .22, 3, .3); dk = plastic('ddk', '#1c1c22', .3, 3, .1); dr = plastic('dre', '#d8262c', .3, 3, .1)
    with rec() as r:
        box((.0130, .0130, .0130), (0, 0, .0065), dw, bev=.0018, seg=3); h = .0065; e = .0033
        def pip(p, ax, c=dk, s=.0013): q = [s, s, s]; q[ax] = .0004; ball(tuple(q), p, c, sub=2)
        pip((0, 0, .0131), 2, dr, .0021); [pip((x, -h - .0001, h + z), 1) for x, z in ((-e, -e), (e, e))]; [pip((h + .0001, y, h + z), 0) for y, z in ((-e, -e), (0, 0), (e, e))]; [pip((x, h + .0001, h + z), 1) for x in (-e, e) for z in (-e, 0, e)]; [pip((-h - .0001, y, h + z), 0) for y in (-e, e) for z in (-e, e)]
    part('dice', r.o, (0, 0, 0), (.07, 0, 0))
    ts = plastic('tis', '#f4f3ee', .9, 5, .35); sn = shiny('snot', '#a8c83a', .10)
    def crum(u, v):      # 뭉친 휴지. 접힌 데가 각지게
        a, b = u * TAU, (v - .5) * math.pi; d = Vector((math.cos(a) * math.cos(b), math.sin(a) * math.cos(b), math.sin(b))); k = 0
        for i, (x, y, z) in enumerate(((3.1, 1.7, .6), (-1.2, 2.9, 2.3), (2.2, -2.6, 3.4), (4.7, 1.1, -3.8), (-3.3, 4.6, 1.9))): k += abs(math.sin(d.x * x + d.y * y + d.z * z + i * 1.3)) * (.30 - .03 * i)
        return Vector((0, 0, .0115)) + d * (.0092 + .0062 * k)
    with rec() as r: sheet(crum, 64, 40, ts); ball((.0050, .0040, .0028), (.003, -.004, .0225), sn, sub=3); ball((.0026, .0030, .0020), (-.005, .001, .0220), sn, sub=2)
    part('wad', r.o, (0, 0, 0), (.10, 0, 0))


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    if prev:
        for q in obs: q.rotation_euler = (0, 0, 0)
        obj('g', [(-3, -3, -.0005), (3, -3, -.0005), (3, 3, -.0005), (-3, 3, -.0005)], [(0, 1, 2, 3)], wood('gw')); preview(A[-1], (.03, -.22, .20), (.008, -.005, .005), 48, (1300, 900), 32, power=2.6)
    else: o = join(what, obs); soft(o, 42); bake(o, what, 2048, 14, floor=False); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
