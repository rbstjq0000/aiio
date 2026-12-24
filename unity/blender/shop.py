# 샛별 슈퍼 건물. 가운데 앞 바닥이 (0,0,0)
# blender -b --factory-startup --python shop.py -- [preview] 이름
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from kit import *
from mats import *

W, D, H, T = 7.5, 4.8, 2.85, .18
DOOR = (-.05, 1.9, 2.08); WL = (-2.35, 1.7, .72, 1.92); WR = (2.45, 1.7, .72, 1.92)


def building():
    wall = plaster('wall', '#ecd29a', '#2f7350', .74, 1.15, 0, H)
    con = concrete('con'); con2 = concrete('roof', '#cdb994', '#a8977a', 5, 1.4)
    shell = box((W, D, H + .3), (0, D / 2, H / 2 - .15), wall, bev=0)
    holes = [box((W - T * 2, D - T * 2, H), (0, D / 2, H / 2 + .02), None, bev=0), box((DOOR[1], T * 4, DOOR[2]), (DOOR[0], 0, DOOR[2] / 2 + .04), None, bev=0)]
    for x, w, a, b in (WL, WR): holes.append(box((w, T * 4, b - a), (x, 0, (a + b) / 2), None, bev=0))
    cut(shell, holes)
    # 아래 띠 위로 살짝 나온 턱
    for x0, x1 in ((-W / 2 - .02, DOOR[0] - DOOR[1] / 2), (DOOR[0] + DOOR[1] / 2, W / 2 + .02)): box((x1 - x0, .03, .05), ((x0 + x1) / 2, -.012, .745), wall, bev=.012)
    box((.03, D, .05), (W / 2 + .012, D / 2, .745), wall, bev=.012); box((.03, D, .05), (-W / 2 - .012, D / 2, .745), wall, bev=.012)
    # 옥상
    box((W + .3, D + .3, .16), (0, D / 2, H + .06), con, bev=.02, seg=3)
    ph = .42; zt = H + .14
    for s, l in (((W + .3, .15, ph), (0, -.075, zt + ph / 2)), ((W + .3, .15, ph), (0, D + .075, zt + ph / 2)), ((.15, D + .3, ph), (W / 2 + .075, D / 2, zt + ph / 2)), ((.15, D + .3, ph), (-W / 2 - .075, D / 2, zt + ph / 2))): box(s, l, con, bev=.022, seg=3)
    for s, l in (((W + .36, .21, .05), (0, -.075, zt + ph + .02)), ((W + .36, .21, .05), (0, D + .075, zt + ph + .02)), ((.21, D + .36, .05), (W / 2 + .075, D / 2, zt + ph + .02)), ((.21, D + .36, .05), (-W / 2 - .075, D / 2, zt + ph + .02))): box(s, l, con, bev=.015, seg=2)
    box((W, D, .02), (0, D / 2, zt + .012), con2, bev=0)
    # 문턱과 디딤돌
    box((DOOR[1] + .2, .5, .09), (DOOR[0], -.2, .045), con, bev=.02, seg=3)
    for x, w, a, b in (WL, WR): box((w + .16, .2, .07), (x, -.05, a - .03), con, bev=.015, seg=3)
    # 안쪽 벽이랑 바닥, 천장
    inn = plaster('inner', '#d8c39a', '#8a9a7a', .9, .8, 9, 9)
    fl = concrete('floor', '#8a7a62', '#5f5344', 3, .6)
    a = W / 2 - T - .005; b = D - T - .005
    for p in ([(-a, b, 0), (a, b, 0), (a, b, H), (-a, b, H)], [(-a, T, 0), (-a, b, 0), (-a, b, H), (-a, T, H)], [(a, b, 0), (a, T, 0), (a, T, H), (a, b, H)], [(-a, b, H - .02), (a, b, H - .02), (a, T, H - .02), (-a, T, H - .02)]): obj('in', p, [(0, 1, 2, 3)], inn, False)
    obj('fl', [(-a, 0, .05), (a, 0, .05), (a, b, .05), (-a, b, .05)], [(0, 1, 2, 3)], fl, False)
    pipes()


def pipes():
    gal = metal('pvc', '#a9aca4', .35, .5, 2); st = steel('st'); y = metal('gas', '#d8a42e', .8, .45, 6); el = plastic('box', '#d8d6c8', .5, 4, .8)
    # 옆벽 홈통, 가스관, 계량기, 환기구 (x+ 쪽)
    X = W / 2
    tube([(X + .09, .35, .06), (X + .09, .35, H - .15), (X + .09, .3, H - .02), (X + .02, .2, H + .1)], .05, gal, 14, 5)
    for z in (.5, 1.5, 2.4): box((.03, .15, .035), (X + .03, .35, z), st, bev=.004); cyl(.058, .03, (X + .09, .35, z), st, n=16)
    tube([(X + .09, .35, .12), (X + .1, .3, .05), (X + .16, .18, .03)], .055, gal, 14, 4)
    tube([(X + .05, 1.0, .2), (X + .05, 1.0, 1.8), (X + .05, 3.2, 1.8), (X + .05, 3.2, 2.5)], .02, y, 10, 0)
    for p in ((1.0, .5), (1.0, 1.3), (1.8, 1.8), (2.7, 1.8)): box((.03, .05, .05), (X + .025, *p), st, bev=.004)
    box((.16, .32, .44), (X + .08, 1.62, 1.12), el, bev=.02, seg=3); box((.02, .2, .14), (X + .165, 1.62, 1.2), plastic('gl', '#3a4a4a', .15), bev=.01); cyl(.012, .5, (X + .08, 1.56, 1.58), st); cyl(.012, .5, (X + .08, 1.68, 1.58), st)
    tube([(X + .08, 1.62, 1.82), (X + .07, 1.6, 2.3), (X + .05, 1.3, 2.6), (X + .02, .9, 2.72)], .011, plastic('blk', '#26241f', .6), 6, 5)
    # 앞벽 전기줄, 초인종 같은 것
    tube([(-3.55, -.03, 2.5), (-1.5, -.03, 2.44), (1.2, -.03, 2.47), (3.6, -.03, 2.42)], .009, bpy.data.materials['blk'], 6, 6)
    tube([(3.55, -.02, 2.42), (3.56, -.02, 1.7), (3.55, -.02, 1.32)], .009, bpy.data.materials['blk'], 6, 4); box((.09, .04, .13), (3.55, -.02, 1.28), el, bev=.008)


def frames():
    """창틀, 문짝. 유리는 따로"""
    fr = wood('frame', '#a87848', '#6a4426', 'z', .55, 1.0, '#5f8f78'); frx = wood('framex', '#a87848', '#6a4426', 'x', .55, 1.0, '#5f8f78', 3); st = steel('st2')
    glass = []

    def pane(cx, cz, w, h, y, rows=1, cols=1, k=.06):
        for s in (-1, 1): box((k, .045, h), (cx + s * (w / 2 - k / 2), y, cz), fr, bev=.006)
        for s in (-1, 1): box((w, .045, k), (cx, y, cz + s * (h / 2 - k / 2)), frx, bev=.006)
        for i in range(1, cols): box((.028, .035, h - k), (cx - w / 2 + i * w / cols, y, cz), fr, bev=.004)
        for i in range(1, rows): box((w - k, .035, .028), (cx, y, cz - h / 2 + i * h / rows), frx, bev=.004)
        glass.append((cx, y, cz, w - k, h - k))
    for n, (x, w, a, b) in enumerate((WL, WR)):
        h = b - a; cz = (a + b) / 2
        for s in (-1, 1): box((.07, T + .06, h), (x + s * (w / 2 - .035), T / 2 - .02, cz), fr, bev=.006)
        for s in (-1, 1): box((w, T + .06, .06), (x, T / 2 - .02, cz + s * (h / 2 - .03)), frx, bev=.006)
        pw = (w - .14) / 2 + .03; pane(x - pw / 2 + .03, cz, pw, h - .12, .055, 2, 1, .055); pane(x + pw / 2 - .03 - (.12 if n else 0), cz, pw, h - .12, .105, 2, 1, .055)
    x, w, h = DOOR
    for s in (-1, 1): box((.08, T + .08, h), (x + s * (w / 2 - .04), T / 2 - .02, h / 2 + .04), fr, bev=.008)
    box((w, T + .08, .08), (x, T / 2 - .02, h), frx, bev=.008); box((w - .1, .02, .012), (x, .05, .1), st, bev=.003); box((w - .1, .02, .012), (x, .1, .1), st, bev=.003)
    pw = (w - .16) / 2 + .04
    for cx, y in ((x + pw / 2 - .02, .05), (x + pw / 2 - .16, .105)):   # 왼쪽은 활짝 열려 있다
        pane(cx, h / 2 + .06, pw, h - .1, y, 3, 1, .075); box((pw - .1, .03, .46), (cx, y, .38), frx, bev=.006)
        cyl(.03, .02, (cx - pw / 2 + .04, y - .03, 1.05), st, rot=(math.pi / 2, 0, 0), n=16)
    return glass


def glasses(glass):
    m = bpy.data.materials.new('Glass')
    out = []
    for cx, y, cz, w, h in glass: out.append(obj('g', [(cx - w / 2, y, cz - h / 2), (cx + w / 2, y, cz - h / 2), (cx + w / 2, y, cz + h / 2), (cx - w / 2, y, cz + h / 2)], [(0, 1, 2, 3)], m, False))
    return out


def sign():
    def paint(g, c):
        t, _ = g.image('sign_super.png', g.uv('lab')); r, gg, b = g.xyz(t)
        x = g.mix(c, '#f4c23a', g.sat(r - gg)); return g.mix(x, '#fbf0cf', gg)
    m = metal('sign', '#1f7a4c', .72, .4, 8, 1.6, .9, paint); st = steel('st3', rust=1.0); back = metal('back', '#1b5a3b', 1.3, .5, 3)
    w, h, z = 4.8, .58, 2.74
    M = Matrix.Translation((0, -.19, z)) @ Euler((.05, 0, 0)).to_matrix().to_4x4()

    def f(u, v):   # 얇은 함석이라 조금 울렁거린다
        x = (u - .5) * w; zz = (v - .5) * h
        return M @ Vector((x, -.012 * mnoise.noise(Vector((x * 1.4, zz * 3, 1))) - .004 * math.sin(x * 9), zz))
    s = sheet(f, 96, 12, m, .012)
    with rec() as r:
        for a, b in (((w + .05, .05, .04), (0, 0, h / 2 + .01)), ((w + .05, .05, .04), (0, 0, -h / 2 - .01)), ((.04, .05, h + .06), (w / 2 + .01, 0, 0)), ((.04, .05, h + .06), (-w / 2 - .01, 0, 0))): box(a, b, back, bev=.006)
        for i in range(9):
            for sz in (-1, 1): cyl(.011, .012, (-w / 2 + .12 + i * (w - .24) / 8, -.02, sz * (h / 2 - .035)), st, rot=(math.pi / 2, 0, 0), n=10, bev=.003)
    for o in r.o: o.data.transform(M)
    for x in (-2.0, -.7, .7, 2.0): box((.03, .2, .03), (x, -.09, z + .2), st, bev=.004); box((.03, .2, .03), (x, -.09, z - .2), st, bev=.004)
    # 간판 위 갓등 셋
    lamp = metal('lamp', '#2a5a44', .8, .4, 12)
    for x in (-1.6, 0, 1.6):
        tube([(x, -.05, z + .36), (x, -.2, z + .52), (x, -.42, z + .5), (x, -.5, z + .42)], .012, st, 8, 6)
        lathe([(.018, .1), (.03, .09), (.05, .06), (.11, .0), (.115, -.005), (.105, -.002), (.045, .05), (.0, .055)], (x, -.51, z + .33), lamp, 24, rot=(.35, 0, 0)); ball(.034, (x, -.5, z + .345), glow('bulb', '#fff0c0'), sub=2)


def awning():
    w, d, zt, zb = 7.0, 1.9, 2.36, 1.80; n = 17; m = canvas('canvas', '#dd4a26', '#f3e6c4', n, -w / 2, w, d); st = metal('pole', '#9aa19c', 1.0, .45, 5); rb = plastic('rope', '#d8c8a0', .8)
    ribs = 6

    def top(u, v):
        x = (u - .5) * w; y = -.03 - v * d; z = zt + (zb - zt) * v
        q = u * ribs; f = q - math.floor(q); s = math.sin(f * math.pi)
        z -= .055 * s ** 1.3 * math.sin(min(1, v * 1.05) * math.pi) ** .8               # 틀 사이로 처진 데
        z -= .012 * s * abs(math.sin((f * 5 + v * 2.2) * math.pi)) * (1 - v) ** 2          # 위쪽 주름
        z += .016 * mnoise.noise(Vector((x * 2.2, y * 2.6, 3))) + .006 * mnoise.noise(Vector((x * 7 + y * 4, y * 5, 7)))
        z += .010 * math.sin((x * 6 + y * 9) + 2 * mnoise.noise(Vector((x, y, 0)))) * v * s
        return Vector((x, y, z))
    sheet(top, 150, 44, m, .008, uv=lambda u, v: (u, v * .9))

    def val(u, v):   # 앞에 늘어진 치마. 밑단이 물결
        p = top(u, 1); k = abs(math.sin(u * n * math.pi)) ** .6; h = .13 + .055 * k
        sw = .022 * math.sin(u * n * math.pi * 2 + 1.2 * math.sin(u * 9)) + .02 * mnoise.noise(Vector((u * 11, v, 2)))
        return Vector((p.x, p.y - .006 - sw * v - .015 * math.sin(v * math.pi), p.z - v * h))
    sheet(val, 204, 8, m, .006, uv=lambda u, v: (u, .9 + v * .1))
    for s in (-1, 1):   # 옆 치마
        def side(u, v, s=s):
            p = top(0 if s < 0 else 1, u); return Vector((p.x + s * (.006 + .012 * math.sin(u * 21) * v), p.y, p.z - v * (.12 + .04 * abs(math.sin(u * 5 * math.pi)))))
        sheet(side, 40, 5, m, .006, uv=lambda u, v: (.0 if s < 0 else 1, u * .9))
    # 쇠 틀
    for i in range(ribs + 1):
        x = -w / 2 + .03 + i * (w - .06) / ribs; tube([(x, -.02, zt - .075), (x, -d, zb - .035)], .013, st, 10)
    tube([(-w / 2, -d - .01, zb - .03), (w / 2, -d - .01, zb - .03)], .018, st, 12); tube([(-w / 2, -.03, zt - .055), (w / 2, -.03, zt - .055)], .018, st, 12); tube([(-w / 2, -d * .5, (zt + zb) / 2 - .125), (w / 2, -d * .5, (zt + zb) / 2 - .125)], .012, st, 10)
    for x in (-w / 2 + .05, w / 2 - .05):
        tube([(x, -d + .02, 0), (x, -d + .02, zb - .02)], .024, st, 14); cyl(.06, .012, (x, -d + .02, .006), st, n=16); cyl(.032, .03, (x, -d + .02, zb - .05), st, n=14)
        tube([(x, -d + .02, zb - .45), (x, -d + .45, zb + .1)], .010, st, 8)
        for k in range(4): tube([(x + math.cos(a) * .03, -d + .02 + math.sin(a) * .03, zb - .1 - k * .012) for a in [j / 10 * TAU for j in range(11)]], .005, rb, 6)


def glass_export(): pass


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]
    reset()
    if what == 'shop_glass':
        gl = frames(); [bpy.data.objects.remove(o) for o in list(bpy.data.objects)]; g = join('shop_glass', glasses(gl)); export('shop_glass', [g])
    else:
        {'shop': building, 'shop_frames': frames, 'shop_sign': sign, 'shop_awning': awning}[what]()
        o = join(what); soft(o)
        if prev: preview(A[-1], (-3.2, -7, 3.8), (0, -.2, 1.5), 42, (1280, 720), 32)
        else:
            bake(o, what, {'shop': 4096}.get(what, 2048), {'shop': 10}.get(what, 14), floor=what != 'shop_sign'); one_material(o, what); export(what, [o])
