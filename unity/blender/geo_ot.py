# 거리응원 붉은 티. 모델은 그대로 두고 옷 그림만 다시 구움. Art/이름_geo/ 에 색 두 장만 나옴
# 뽑기: ./run.sh geo_ot.py boy hyun eun bora dong soon min yun chul     미리 보기는 PV=폴더 를 앞에. 덕배는 원래 붉은 티라 안 구움
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import folk, kids
from folk import *

R1, R2 = {'boy': ('#cf2430', '#8f1c34'), 'eun': ('#d62c34', '#981f36'), 'bora': ('#c41f2c', '#871a32'), 'yun': ('#d8303a', '#9a2238')}.get(sys.argv[-1] if 'preview' not in sys.argv else sys.argv[-2], ('#cb2230', '#8c1c33')); real = folk.toon
SUB = dict(hyun='geo_tee2.png', dong='geo_tee2.png', min='geo_tee2.png'); WB, WD = '#fbf6ec', '#c9bcc6'


def words(g, u, v, a, b, front=True, back=True, w=.34, z=.60, h=.21):
    """앞뒤로 흰 글씨. 옷본 u는 앞 가운데가 0, v는 밑단이 0"""
    im = SUB.get(who, 'geo_tee.png')
    for on, off in ((front, .5), (back, .0)):
        if not on: continue
        x = g.math('FRACT', u + off) - .5; s, t = x / w + .5, (v - z) / h + .5; c, al = g.image(im, g.vec(s, t, 0)); k = al * g.step(g.math('ABSOLUTE', s - .5), .49, .48) * g.step(g.math('ABSOLUTE', t - .5), .49, .48); a, b = g.mix(a, WB, k), g.mix(b, WD, k)
    return a, b


def toon2(name, c, sh=None, pat=None, **kw):
    if name == 'tee': return real(name, R1, R2, (lambda g, u, v, a, b: words(g, u, v, a, b)))
    if name == 'chest': return real(name, R1, R2, chest)
    if name in ('slv', 'navy'): return real(name, R1, R2)
    if name in ('rib', 'hem', 'white'): return real(name, WB, WD)
    return real(name, c, sh, pat, **kw)


def chest(g, u, v, a, b):      # 주인공은 가슴에 판이 한 겹 더 있음
    w, z0, h, k0, k1 = .235, .668, .170, .533, .403; return words(g, (u - .5) * w, (z0 + v * h - k0) / k1, a, b, back=False)


if __name__ == '__main__':
    A = args(); prev = A[0] == 'preview'; who = A[1] if prev else A[0]; reset(); folk.toon = kids.toon = toon2; H, C, K, J = getattr(folk, who)() if who in ('boy', 'deok') else kids.kid(who)
    if prev:
        outline([o for o in bpy.data.objects if o.type == 'MESH']); shoot(A[-1], (-1.15, -3.3, H * .75), (0, 0, H * .49), 26, (560, 800), (-.65, -.70, .75)); shoot(A[-1].replace('.png', '_back.png'), (1.5, 3.1, H * .75), (0, 0, H * .49), 26, (560, 800), (.75, .70, .75))
    else:
        if who == 'boy': folk.chops(C, K, J)
        folk.dress(C, K); o = join(who); bake(o, who + '_geo', 4096 if who == 'boy' else 2048, 8, floor=False, kinds=(('EMIT', '_e1', 'C', 1, 93), ('EMIT', '_e2', 'S', 1, 93))); print('[kit]', who, len(o.data.polygons))
