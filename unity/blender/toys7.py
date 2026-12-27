# 교실에 새로 놓는 것(gyox): 선생님 컴퓨터(모니터, 자판, 마우스, 본체), 뜨개 방석 깐 바퀴 의자
# 미리 보기: PV=폴더 ./run.sh toys7.py gyox   뽑기: ./run.sh toys7.py gyox      앞이 -y
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys4 import *
from doll import loop, ss
PC = '#d9d2bd'      # 햇빛에 누레진 상아색
def pc(): return shiny('pcw', PC, .42)
def dk(): return tiny('pdk', '#25262a', .45)


def moni():
    """불룩한 15인치 모니터. 뒤로 갈수록 좁아지고 돌아가는 받침. 화면 유리는 유니티에서 붙임(가운데 z .232, 너비 .282, 높이 .212, y -.186)"""
    m = pc(); g = tiny('pgl', '#15181a', .2)
    with rec() as q:
        def shell(u, v):      # 앞테 뒤로 뒤통수
            a = u * TAU; k = ss(v, .12, .95); w = .186 - .070 * k; h = .160 - .058 * k; e = 5.5 - 2.6 * k; c, s_ = math.cos(a), math.sin(a); r = (abs(c) ** e + abs(s_) ** e) ** (-1 / e); return Vector((c * r * w, -.135 + .325 * v, .226 - .018 * k + s_ * r * h))
        loop(shell, 72, 22, m); sheet(lambda u, v: (lambda p: Vector((p.x * v, p.y + .004 * (1 - v * v), .208 + (p.z - .208) * v)))(shell(1 - u, 1)), 72, 5, m)
        box((.378, .050, .326), (0, -.158, .226), m, bev=.014, seg=4); box((.304, .014, .234), (0, -.181, .238), tiny('pin', '#b9b29c', .5), bev=.010, seg=3); box((.290, .010, .220), (0, -.183, .238), g, bev=.012, seg=3)
        for i in range(5): cyl(.0052, .010, (-.062 + i * .021, -.184, .085), tiny('pbt', '#a9a28e', .4), (math.pi / 2, 0, 0), n=14, bev=.001)
        cyl(.0100, .012, (.110, -.184, .086), tiny('pbt', '#a9a28e', .4), (math.pi / 2, 0, 0), n=20, bev=.002); box((.034, .004, .008), (-.128, -.184, .086), tiny('plg', '#4a5a86', .4), bev=.001)
        for i in range(9): box((.150 - i * .006, .010, .0045), (0, -.020 + i * .020, .3825 - ss((-.020 + i * .020 + .135) / .325, .12, .95) * .076), dk(), bev=.001)
        lathe([(0, .0), (.118, .0), (.122, .006), (.112, .016), (.060, .026), (.055, .044), (.075, .062), (0, .062)], (0, -.010, 0), m, 48)
        for s in (-1, 1):      # 옆에 붙인 노란 쪽지, 먼지 낀 틈
            box((.004, .050, .050), (s * .1895, -.158, .300), tiny('memo', '#f2e27a', .8) if s < 0 else m, (0, 0, .06), bev=.0005)
    part('seonm', q.o, (0, 0, 0), (0, .10, 0))


def jap():
    """자판. 키 하나하나. 자주 누른 자리만 반들반들"""
    m = pc(); k1 = tiny('kk1', '#e6e0cc', .5); k2 = tiny('kk2', '#bdb6a2', .5); k3 = tiny('kk3', '#5f7fb0', .5); tl = .055
    with rec() as q:
        box((.440, .158, .018), (0, 0, .011), m, (tl, 0, 0), bev=.006, seg=3); rows = [(.056, .017, 13, k2), (.030, .0185, 14, k1), (.0115, .0185, 14, k1), (-.007, .0185, 13, k1), (-.0255, .0185, 12, k1)]
        for i, (y, w, n, mm) in enumerate(rows):
            for j in range(n): e = j in (0, n - 1); x = -.205 + (.285 / n) * (j + .5); box((.285 / n - .0030, .0148, .0085), (x, y, .0235 + y * tl), k2 if e and i else mm, (tl, 0, 0), bev=.0016)
        for j, w in enumerate((.026, .026, .150, .026, .026)): box((w, .0148, .0085), (-.192 + sum((.026, .026, .150, .026, .026)[:j]) + j * .0045 + w / 2 - .013, -.044, .0235 - .044 * tl), k1 if j == 2 else k2, (tl, 0, 0), bev=.0016)
        for r_ in range(5):
            for c in range(7):
                if c < 3 and r_ == 2: continue
                x = .092 + c * .0182 + (.006 if c > 2 else 0); box((.0155, .0148, .0085), (x, .030 - r_ * .0185, .0235 + (.030 - r_ * .0185) * tl), k3 if (r_, c) == (4, 6) else k2 if c < 3 else k1, (tl, 0, 0), bev=.0016)
        for i in range(3): box((.006, .003, .002), (.160 + i * .020, .056, .0235), tiny('lmp', '#58c060', .3), bev=.0005)
        tube([(0, .080, .012), (.03, .13, .006), (-.02, .20, .006), (.02, .28, .006)], .0028, dk(), 8, smooth=4)
    part('seonk', q.o, (0, 0, 0), (-.02, -.30, 0))


def mau():
    m = pc()
    with rec() as q:
        ball((.0300, .0520, .0200), (0, 0, .013), m, sub=4); box((.0016, .046, .010), (0, -.026, .0290), dk(), bev=.0003); cyl(.0070, .0085, (0, -.026, .0290), dk(), (0, math.pi / 2, 0), n=20, bev=.001)
    for o in q.o: 
        for v in o.data.vertices: v.co.z = max(v.co.z, .001 - o.location.z) if False else v.co.z
    part('seonj', q.o, (0, 0, 0), (.30, -.29, 0))
    pd = dusty('mpad', '#34507e', .9, 0, 0, .5)
    with rec() as q:
        box((.200, .170, .005), (0, 0, .0025), pd, bev=.0015); [tube([(.040 * math.cos(a) - .045, .040 * math.sin(a) + .03, .0055) for a in [i * TAU / 24 for i in range(25)]], .0012, tiny('mp2', '#e8d070', .8), 6)]
    part('seonp', q.o, (0, 0, 0), (.30, -.29, -.006))


def tower():
    """책상 밑 본체. 시디 넣는 데, 디스켓 넣는 데, 전원 단추"""
    m = pc(); p2 = tiny('tw2', '#c9c2ad', .45)
    with rec() as q:
        box((.190, .420, .400), (0, 0, .205), m, bev=.008, seg=3); box((.184, .012, .392), (0, -.212, .205), p2, bev=.006, seg=2)
        for i in range(2): box((.150, .008, .040), (0, -.219, .370 - i * .046), m, bev=.002); box((.016, .006, .005), (.060, -.224, .360 - i * .046), dk(), bev=.001)
        box((.104, .008, .024), (0, -.219, .276), m, bev=.002); box((.092, .006, .0040), (0, -.2235, .279), dk(), bev=.0005); box((.010, .008, .006), (.044, -.224, .269), p2, bev=.001)
        cyl(.0150, .010, (0, -.220, .206), tiny('twb', '#4a74a8', .35), (math.pi / 2, 0, 0), n=28, bev=.002); cyl(.0060, .008, (.034, -.220, .206), p2, (math.pi / 2, 0, 0), n=16, bev=.001); [cyl(.0032, .006, (-.040 + i * .012, -.221, .206), tiny('tl%d' % i, ('#6ad070', '#e8a040')[i], .3), (math.pi / 2, 0, 0), n=10, bev=.0005) for i in range(2)]
        for i in range(8): box((.110, .006, .0055), (0, -.219, .056 + i * .013), dk(), bev=.001)
        for x in (-.075, .075):
            for y in (-.17, .17): cyl(.014, .010, (x, y, .005), dk(), n=14, bev=.002)
    part('seonb', q.o, (0, 0, 0), (.62, .05, 0))


def uija():
    """바퀴 의자. 등받이랑 앉는 데 까만 레자, 엄마가 떠 준 것 같은 뜨개 방석"""
    le = shiny('uj', '#33343c', .5); al_ = tiny('ual', '#8f9298', .35)
    with rec() as q:
        def seat(u, v): x, y = u * 2 - 1, v * 2 - 1; return Vector((x * .215 * (1 - .10 * y * y), y * .205 * (1 - .06 * x * x), .432 + .016 * (1 - x ** 4) * (1 - y ** 4) - .010 * (x * x)))
        box((.400, .385, .050), (0, 0, .408), le, bev=.022, seg=5); sheet(seat, 26, 26, le); box((.360, .050, .320), (0, .235, .720), le, (-.14, 0, 0), bev=.024, seg=5); tube([(0, .10, .385), (0, .20, .375), (0, .258, .44), (0, .262, .62)], .015, al_, 10, smooth=5)
        cyl(.024, .240, (0, 0, .270), al_, n=20, bev=.002); cyl(.034, .100, (0, 0, .180), dk(), n=20, bev=.003)
        for i in range(5):
            a = i * TAU / 5 + .3; e = Vector((math.cos(a) * .230, math.sin(a) * .230, .066)); tube([(0, 0, .118), (math.cos(a) * .12, math.sin(a) * .12, .104), e], lambda t: .021 - .006 * t, dk(), 12, smooth=3); [cyl(.024, .012, e + Vector((-math.sin(a) * s * .010, math.cos(a) * s * .010, -.042)), tiny('uwh', '#3a3b40', .5), (math.pi / 2, 0, a), n=20, bev=.003) for s in (-1, 1)]
        # 코바늘 방석. 가운데서부터 색 바꿔 가며 뜬 동그라미, 가장자리 물결
        ys = [dusty('yn%d' % i, c, 1, 0, 0, .6) for i, c in enumerate(('#e2734a', '#f0d27a', '#6fa58a', '#f3ead6', '#c9506a'))]
        for r_ in range(9):
            rr = .020 + r_ * .0200; n = 10 + r_ * 8; mm = ys[(r_ // 2) % 5]
            for j in range(n): a = j * TAU / n + r_ * .3; w = .004 * math.cos(a * 12) if r_ == 8 else 0; ball((.0105, .0090, .0062), (math.cos(a) * (rr + w), math.sin(a) * (rr + w), .4555 - .010 * (rr / .19) ** 3), mm, (0, 0, a + math.pi / 2), sub=2)
    part('seonc', q.o, (0, 0, 0), (-.62, -.05, 0))


def gyox(): moni(); jap(); mau(); tower(); uija()


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']
    if prev: obj('g', [(-9, -9, -.0065), (9, -9, -.0065), (9, 9, -.0065), (-9, 9, -.0065)], [(0, 1, 2, 3)], wood('gw')); preview(A[-1], (-.55, -1.55, 1.05), (0, -.02, .25), 46, (1500, 900), 32, power=5)
    else: o = join(what, obs); soft(o, 42); bake(o, what, 2048, 14, floor=False); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
