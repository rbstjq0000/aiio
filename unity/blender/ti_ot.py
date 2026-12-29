# 손으로 칠해서 입는 티. 모델은 그대로 두고 옷을 흰 티로 다시 굽고(C 밝은 색, S 그늘), 옷본 자리도 한 장 구움(M)
# M은 빨강이 가로, 초록이 세로(밑단 0, 목 1), 파랑이 앞판 1 / 등이랑 소매 .5 / 옷 아님 0. 옷이 아닌 살은 빨강이 물 빠져 흘러내릴 자리
# 게임에서 칠한 그림(Ti.cs)을 이 자리에 얹음. 뽑기: ./run.sh ti_ot.py bora dong eun ajeo12
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import folk, kids, ajeo
from folk import *

real = folk.toon; WB, WD = '#fbf7ee', '#c6bdca'; MAP = False; who = ''
CLOTH = ('tee', 'chest', 'slv', 'navy', 'plaid', 'vbind'); EDGE = ('rib', 'white')


def spot(front):
    def f(g, u, v, a, b):
        x, y, z = g.xyz()
        if who.startswith('ajeo'):      # 엄마 티는 소매랑 몸판이 한 감이라 자리로 나눔
            r = x / .34 + .5; h = (z - .245) / .753; on = g.step(g.math('ABSOLUTE', x), .172, .166) * g.step(y, .030, .010)
        else: t = g.math('FRACT', u + .5) - .5; r = t * 2 + .5; h = v; on = g.step(g.math('ABSOLUTE', t), .256, .250)
        c = g.vec(r, h, (on * .5 + .5) if front else .5); return c, c
    return f


def run_(g, u, v, a, b):      # 소매 끝이랑 목에서 흘러내린 자국. 팔은 손목으로 갈수록 옅음
    x, y, z = g.xyz(); n = g.noise(1.0, 3, v=g.vec(x * 70, y * 70, z * 5)); m = g.noise(1.0, 2, v=g.vec(x * 30, y * 30, z * 14)); k = g.step(n * .75 + m * .25, .47, .60)
    arm = g.step(g.math('ABSOLUTE', x), .100, .115) * g.step(z, .585, .770); neck = g.step(z, .985, .938) * g.step(z, .900, .915) * g.step(g.math('ABSOLUTE', x), .085, .075); c = g.vec(k * arm * .95 + (k * .5 + .5) * neck, 0, 0); return c, c


def toon2(name, c, sh=None, pat=None, **kw):
    if not MAP:
        if name in CLOTH: return real(name, WB, WD) if name != 'vbind' else real(name, '#f1ebe0', '#b9afbf')
        if name in EDGE: return real(name, '#f1ebe0', '#b9afbf')
        return real(name, c, sh, pat, **kw)
    if name in CLOTH: return real(name, '#000000', '#000000', spot(name in ('tee', 'chest', 'plaid')))
    if name in EDGE: return real(name, '#000000', '#000000', spot(False))
    if name == 'skin' and not who.startswith('ajeo'): return real(name, '#000000', '#000000', run_)
    return real(name, '#000000', '#000000')


def make():
    if who.startswith('ajeo'): ajeo.V = {'ajeo11': 10, 'ajeo12': 11}[who]; return ajeo.ajeo()
    return getattr(folk, who)() if who in ('boy', 'deok') else kids.kid(who)


if __name__ == '__main__':
    A = args(); who = [a for a in A if a != 'preview'][0]; folk.toon = kids.toon = ajeo.toon = toon2; n = who + '_ti'; res = 4096 if who == 'boy' else 2048
    for MAP in (False, True):
        reset(); H, C, K, J = make()
        if who == 'boy': folk.chops(C, K, J)
        folk.dress(C, K); o = join(who)
        if not MAP: bake(o, n, res, 8, floor=False, kinds=(('EMIT', '_e1', 'C', 1, 93), ('EMIT', '_e2', 'S', 1, 93)))
        else:
            bake(o, n, res, 4, floor=False, kinds=(('EMIT', '_e1', 'M', 1, 100),)); im = bpy.data.images['_e1']; p = os.path.join(OUT, n, n + '_M'); im.file_format = 'PNG'; im.filepath_raw = p + '.png'; im.save(); os.remove(p + '.jpg')
    print('[kit]', who, len(o.data.polygons))
