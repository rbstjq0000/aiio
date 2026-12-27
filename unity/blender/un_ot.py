# 운동회 체육복. 모델은 그대로 두고 옷 그림만 흰 티에 남색 반바지로 다시 구움. Art/이름_un/ 에 색 두 장만 나옴
# 뽑기: ./run.sh un_ot.py boy deok hyun eun bora dong soon min yun chul     미리 보기는 PV=폴더 를 앞에
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import folk, kids
from folk import *

W, WS, N, NS = '#fbf8f0', '#cbc3cb', '#2a4486', '#1b2d60'; real = folk.toon


def crest(g, u, v, a, b):
    """왼쪽 가슴에 학교 이름. 옷본 u는 앞 가운데가 0, v는 밑단이 0"""
    x = g.math('FRACT', u + .5) - .5; s = (x - .075) / .13 + .5; t = (v - .655) / .085 + .5; im, al = g.image('un_crest.png', g.vec(s, t, 0)); k = al * g.step(g.math('ABSOLUTE', s - .5), .49, .48) * g.step(g.math('ABSOLUTE', t - .5), .49, .48); return g.mix(a, im, k), g.mix(b, g.mix(im, '#c9c2cc', 1, 'MULTIPLY'), k)


def toon2(name, c, sh=None, pat=None, **kw):
    if name in ('tee', 'chest', 'navy', 'slv'): return real(name, W, WS, crest if name == 'tee' and who != 'deok' else chest if name == 'chest' else None)
    if name in ('rib', 'hem', 'white') and not (name == 'white' and who == 'deok'): return real(name, N, NS)
    if name in ('denim', 'stitch', 'pants', 'short'): return real(name, N, NS)
    return real(name, c, sh, pat, **kw)


# 주인공이랑 덕배는 가슴에 그림 판이 한 겹 더 있어서 거기에도 같은 자리에 그림
def chest(g, u, v, a, b):
    w, z0, h, k0, k1 = (.235, .668, .170, .533, .403) if who == 'boy' else (.290, .628, .230, .568, .378); return crest(g, (u - .5) * w, (z0 + v * h - k0) / k1, a, b)


if __name__ == '__main__':
    A = args(); prev = A[0] == 'preview'; who = A[1] if prev else A[0]; reset(); folk.toon = kids.toon = toon2; H, C, K, J = getattr(folk, who)() if who in ('boy', 'deok') else kids.kid(who)
    if prev:
        outline([o for o in bpy.data.objects if o.type == 'MESH']); shoot(A[-1], (-1.15, -3.3, H * .75), (0, 0, H * .49), 26, (560, 800), (-.65, -.70, .75))
    else:
        if who in ('boy', 'deok'): folk.chops(C, K, J)
        folk.dress(C, K); o = join(who); bake(o, who + '_un', 4096 if who in ('boy', 'deok') else 2048, 8, floor=False, kinds=(('EMIT', '_e1', 'C', 1, 93), ('EMIT', '_e2', 'S', 1, 93))); print('[kit]', who, len(o.data.polygons))
