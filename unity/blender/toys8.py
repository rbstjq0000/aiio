# 정글짐(jgl), 수건돌리기 수건(nolz)
# 미리 보기: PV=폴더 ./run.sh toys8.py jgl nolz   뽑기: ./run.sh toys8.py jgl nolz
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from toys4 import *
import nol
from nol import pipe, PT

N, P_, Z = 4, .50, [.28, .72, 1.16, 1.60, 2.04]      # 한 쪽에 네 칸, 칸 너비, 가로대 높이


def jgl():
    """정글짐. 가운데가 (0, 0). 세로대는 파랑, 가로대는 높이마다 빨강, 노랑, 초록"""
    bl, rd, ye, gr = PT('jb', '#2c69b4', 11, 1.05), PT('jr', '#c93c2c', 12, 1.1), PT('jy', '#e2ae33', 13, 1.15), PT('jg', '#3f9558', 14, 1.1); st = nol.steel('jst', '#9aa0a2', .8, 15); cn = nol.concrete('jcn', '#b9ae9a', '#8e8371', 16); h = N * P_ / 2
    for i in range(N + 1):
        for j in range(N + 1):
            x, y = -h + i * P_, -h + j * P_; pipe([(x, y, -.12), (x, y, Z[-1])], .0205, bl, 12); cyl(.058, .05, (x, y, .0), cn, n=16, bev=.012)
            for z in Z: cyl(.0275, .046, (x, y, z), st, n=14, bev=.004)
            lathe([(.0285, -.004), (.0285, .012), (.018, .024), (.0, .027)], (x, y, Z[-1] + .018), st, 14)
    for k, z in enumerate(Z):
        c = (rd, ye, gr, ye, rd)[k]
        for i in range(N + 1):
            a = -h + i * P_; pipe([(-h, a, z), (h, a, z)], .0165, c, 12); pipe([(a, -h, z), (a, h, z)], .0165, c, 12)


def towel():
    """수건. 손에 쥔 것(su0)이랑 모래에 떨어진 것(su1). 꽃무늬 가장자리에 흰 바탕"""
    w = dusty('tw', '#f2ead8', .95, 900, 0, .5); b = dusty('tb', '#e58aa6', .95, 900, 0, .5); rr = random.Random(4)
    def cloth(f, n, at):
        with rec() as q:
            sheet(lambda u, v: f(.07 + u * .86, v), 46, 40, w, .0022)
            for e in (0, 1): sheet(lambda u, v, e=e: f((e * .93) + u * .07, v), 6, 40, b, .0022)
        part(n, q.o, (0, 0, 0), at)
    ph = [rr.uniform(0, 6) for _ in range(6)]
    def lie(u, v):
        x, y = (u - .5) * .30, (v - .5) * .24; k = 1 - .30 * math.exp(-((x / .12) ** 2)); z = .006 + .018 * (math.sin(x * 34 + ph[0]) * .5 + .5) * (1 - v * .3) + .016 * (math.sin(y * 41 + x * 22 + ph[1]) * .5 + .5) + .010 * (math.sin((x + y) * 63 + ph[2]) * .5 + .5); return Vector((x * k + .02 * math.sin(y * 19 + ph[3]), y * (1 - .22 * math.cos(x * 9)) + .016 * math.sin(x * 23 + ph[4]), z))
    def hang(u, v):      # 가운데를 쥐어서 아래로 늘어짐. 위가 z=0
        a = (u - .5) * TAU * .94; r = .006 + .052 * v ** .8 * (1 + .34 * math.sin(a * 5 + ph[0] + v * 2)); return Vector((math.cos(a) * r, math.sin(a) * r * .7, .028 - v * .21 + .012 * math.sin(a * 3 + ph[5]) * v))
    cloth(hang, 'su0', (0, 0, .24)); cloth(lie, 'su1', (.45, 0, 0))


def nolz(): towel()


if __name__ == '__main__':
    A = args(); prev = 'preview' in A; what = [a for a in A if a != 'preview'][0]; reset(); globals()[what](); obs = [q for q in bpy.data.objects if q.type == 'MESH']; big = what == 'jgl'
    if prev: obj('g', [(-9, -9, -.0005), (9, -9, -.0005), (9, 9, -.0005), (-9, 9, -.0005)], [(0, 1, 2, 3)], wood('gw')); preview(A[-1], (3.4, -4.6, 2.3) if big else (.7, -.9, .5), (0, 0, 1.0) if big else (.2, 0, .08), 40 if big else 36, (1200, 900), 32, power=60 if big else 2.6)
    elif big: o = join(what, obs); soft(o, 40); bake(o, what, 2048, 12, floor=True); one_material(o, what); export(what, [o])
    else: o = join(what, obs); soft(o, 42); bake(o, what, 1024, 14, floor=False); one_material(o, what); export(what, [q for q in split(o) if len(q.data.polygons)])
