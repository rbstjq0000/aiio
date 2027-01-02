# 꾸미기용 옷 자리 그림. 모델은 그대로 두고, 어디가 윗옷이고 바지고 머리인지만 색으로 구움. Art/이름_ot/ 에 M(자리), P(무늬)
#   M: 빨강 윗옷, 노랑 깃이랑 단, 보라 소매, 초록 바지, 파랑 머리, 하늘색 보라 머리띠랑 현우 안경(딴 것을 얹으면 감추려고). 나머지는 까망
#   P: 빨강 가로줄, 초록 가슴에 굵은 줄 하나, 파랑 가슴에 별
#   Q(MU2=1을 앞에 붙이면 이것만): 빨강 체크, 초록 땡땡이, 파랑 가슴에 번호 7. 줄이면 이름_P2
# 뽑기: ./run.sh ot_mask.py boy deok hyun eun bora dong soon min yun chul  다음에 python -X utf8 ot_mask.py 줄이기
import sys, os
NAMES = 'boy deok hyun eun bora dong soon min yun chul'.split(); HERE = os.path.dirname(os.path.abspath(__file__)); ART = os.path.join(HERE, '..', 'Assets', 'Art'); RES = os.path.join(HERE, '..', 'Assets', 'Resources', 'Ot')
if 'bpy' not in sys.modules and len(sys.argv) > 1 and sys.argv[1] == '줄이기':
    from PIL import Image
    os.makedirs(RES, exist_ok=True)
    for n in NAMES:
        q = f'{ART}/{n}_ot2/{n}_ot2_Q.jpg'
        if os.path.exists(q): Image.open(q).convert('RGB').resize((1024, 1024), Image.BOX).save(f'{RES}/{n}_P2.png', optimize=True)
        if not os.path.exists(f'{ART}/{n}_ot/{n}_ot_M.jpg'): continue
        m = Image.open(f'{ART}/{n}_ot/{n}_ot_M.jpg').convert('RGB').resize((1024, 1024), Image.BOX); p = Image.open(f'{ART}/{n}_ot/{n}_ot_P.jpg').convert('RGB').resize((1024, 1024), Image.BOX); m.save(f'{RES}/{n}_M.png', optimize=True); p.save(f'{RES}/{n}_P.png', optimize=True)
        c = Image.open(f'{ART}/{n}/{n}_C.jpg').convert('L').resize((1024, 1024), Image.BOX); a = [v for v, (r, g, b) in zip(c.getdata(), m.getdata()) if b > 230 and r < 30 and g < 30]; print(n, len(a), round(sum(a) / max(1, len(a)) / 255, 3))
    sys.exit()
sys.path.insert(0, HERE)
import folk, kids
from folk import *
real = folk.toon; K0 = '#000000'; CODE = {}
for k in ('tee', 'chest', 'hood', 'hoodb'): CODE[k] = '#ff0000'
for k in ('rib', 'hem', 'tie'): CODE[k] = '#ffff00'
for k in ('navy', 'slv'): CODE[k] = '#ff00ff'
for k in ('denim', 'stitch', 'pants', 'short', 'stripe'): CODE[k] = '#00ff00'
for k in ('hair', 'hair2'): CODE[k] = '#0000ff'


def star(g, x, y):   # 가슴 한가운데 별. x는 가운데가 0, 크기 1
    a = g.math('ARCTAN2', x, y); r = g.math('SQRT', x * x + y * y); w = g.math('ABSOLUTE', g.math('FRACT', a / 6.28319 * 5 + .5) - .5); return g.step(r - (.46 - w * .58), .012, -.012)


MU2 = bool(os.environ.get('MU2'))
def chil(g, x, y):   # 번호 7
    m = lambda a, b: g.math('MINIMUM', a, b); k = .5; t = g.math('DIVIDE', .38 - y, .84); d = g.math('ABSOLUTE', x - (.27 - t * .33)); b1 = m(g.step(d, .100, .088), m(g.step(y, .47, .46), g.step(y, -.47, -.46)))
    return g.math('MAXIMUM', b1, m(g.step(g.math('ABSOLUTE', y - .375), .100, .088), g.step(g.math('ABSOLUTE', x - .015), .350, .338)))
def munui2(g, u, v, a, b):
    tee = who2 == 'tee'; nu, nv = (14, 7.5) if tee else (6, 5); f = lambda q: g.math('ABSOLUTE', g.math('FRACT', q) - .5); cu, cv = f(u * nu + .5), f(v * nv); che = g.math('MAXIMUM', g.step(cu, .17, .155), g.step(cv, .17, .155))      # 굵은 줄이 가로세로로 엇갈림
    ro = g.math('FLOOR', v * nv); du = f(u * nu + .5 * g.math('FRACT', ro * .5) * 2) ; dv = g.math('FRACT', v * nv) - .5; rr = g.math('SQRT', du * du + dv * dv); dot = g.step(rr, .27, .25)
    x = g.math('FRACT', u + .5) - .5
    return a, g.vec(che, dot, chil(g, x / .30, (v - .60) / .36) if tee else 0)


def munui(g, u, v, a, b):
    if MU2: return munui2(g, u, v, a, b)
    s = g.step(g.math('ABSOLUTE', g.math('FRACT', v * (6.5 if who2 == 'tee' else 5)) - .5), .262, .248); x = g.math('FRACT', u + .5) - .5
    if who2 != 'tee': return a, g.vec(s, 0, 0)
    return a, g.vec(s, g.step(g.math('ABSOLUTE', v - .60), .088, .080), star(g, x / .30, (v - .60) / .36))


def chest(g, u, v, a, b):
    w, z0, h, k0, k1 = (.235, .668, .170, .533, .403) if who == 'boy' else (.290, .628, .230, .568, .378); return munui(g, (u - .5) * w, (z0 + v * h - k0) / k1, a, b)


who2 = 'tee'


def toon2(name, c, sh=None, pat=None, **kw):
    global who2
    k = '#00ffff' if (who, name) in (('bora', 'band'), ('hyun', 'frame')) else CODE.get(name, K0); kw.pop('face', None)
    if name in ('tee', 'hood'): who2 = 'tee'; return real(name, k, K0, munui)
    if name == 'chest': who2 = 'tee'; return real(name, k, K0, chest)
    if name in ('slv', 'navy'): who2 = 'slv'; return real(name, k, K0, munui)
    return real(name, k, K0, None, **kw)


if __name__ == '__main__':
    A = args(); who = A[0]; reset(); folk.toon = kids.toon = toon2; H, C, K, J = getattr(folk, who)() if who in ('boy', 'deok') else kids.kid(who)
    if who in ('boy', 'deok'): folk.chops(C, K, J)
    folk.dress(C, K); o = join(who); bake(o, who + '_ot' + '2' * MU2, 4096 if who in ('boy', 'deok') else 2048, 4, floor=False, kinds=(('EMIT', '_e2', 'Q', 1, 95),) if MU2 else (('EMIT', '_e1', 'M', 1, 95), ('EMIT', '_e2', 'P', 1, 95))); print('[kit]', who, len(o.data.polygons))
