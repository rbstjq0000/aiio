# 표면 모음. 세월이 묻은 벽, 녹슨 쇠, 나무, 천 같은 것들
from kit import *


def plaster(name, top, low=None, band=.74, wear=1.0, seed=0, roof=3.0):
    """칠한 회벽. 아래쪽은 다른 색 띠. 갈라지고 벗겨지고 물때가 흐른다"""
    g = Graph(name); x, y, z = g.xyz()
    off = g.sc((1, 1, 1), off=(seed, seed, 0))
    big = g.noise(.55, 3, v=off); mid = g.noise(2.6, 5, .6, v=off); fine = g.noise(38, 4, .7, v=off)
    col = g.mix(top, g.mix(top, '#8a6a3c', .34), g.step(big, .42, .72))
    col = g.mix(col, g.mix(top, '#ffffff', .4), g.step(mid, .55, .78) * .55)
    col = g.mix(col, g.mix(top, '#5a4a38', .5), g.step(fine, .58, .8) * .22)
    band_e = None
    if low:
        band_e = g.step(z + (g.noise(3.5, 4, v=off) - .5) * .035 + (g.noise(30, 2, v=off) - .5) * .008, band - .004, band + .004)
        lc = g.mix(low, g.mix(low, '#0c1a12', .55), g.step(mid, .4, .75) * .6)
        lc = g.mix(lc, g.mix(low, '#d8dcc0', .45), g.step(fine, .55, .75) * .3)
        col = g.mix(lc, col, band_e)
    # 벗겨진 자리: 아래쪽일수록, 구석일수록 많이
    pv = g.warp(.35, 2.2, v=off, detail=6)
    pn = g.noise(1.25, 7, .62, v=pv) + g.step(z, .9, .0) * .12 + g.dirt(.3) * .05
    peel = g.step(pn, .668 / wear ** .15, .682 / wear ** .15); rim = g.step(pn, .64 / wear ** .15, .67 / wear ** .15) - peel
    cem = g.mix('#a39a89', '#6f685b', g.noise(9, 6, .7, v=off)); cem = g.mix(cem, '#c8bfa9', g.step(fine, .55, .7) * .5)
    col = g.mix(col, g.mix(col, '#fff4dc', .5), g.sat(rim) * .7); col = g.mix(col, cem, peel)
    # 금
    ck = g.mx(g.cracks(.62, .0062, .50, .59, .5, seed + 1), g.cracks(1.9, .013, .56, .62, .35, seed + 4) * .8) * wear
    col = g.mix(col, '#2e241c', g.sat(ck) * .85)
    # 지붕에서 흘러내린 물때, 땅에서 튄 흙
    dr = g.drip(11, .28, .5, .78) * g.step(z, roof * .42, roof) ; dr2 = g.drip(26, .18, .56, .8) * g.step(z, roof * .62, roof)
    col = g.mix(col, '#4a4030', g.sat(dr * .46 + dr2 * .42))
    spl = g.step(z + (g.noise(5, 5, v=off) - .5) * .5, .36, -.05)
    col = g.mix(col, '#5d4a34', spl * .62)
    moss = g.step(g.noise(6, 6, .7, v=off), .52, .66) * g.step(z, .3, .0); col = g.mix(col, '#4d5a2c', moss * .6)
    col = g.mix(col, '#3a2e22', g.step(g.dirt(.22), .25, .8) * .6)
    ew = g.edge(.025, 7, .46, .66) * wear; col = g.mix(col, cem, ew * .7)
    h = (1 - peel) * .55 + fine * .10 + mid * .22 - g.sat(ck) * .8 - ew * .2 + g.noise(140, 2, v=off) * .06
    return g.done(col, .82 + fine * .12 - (1 - band_e if low else 0) * .22, 0, h, .012, .012)


def concrete(name, c1='#c9bda4', c2='#9a8f7a', seed=0, stain=1.0):
    g = Graph(name); x, y, z = g.xyz(); v = g.sc((1, 1, 1), off=(seed, 0, seed)); fine = g.noise(46, 5, .75, v=v); mid = g.noise(3.2, 6, .62, v=v)
    col = g.mix(c1, c2, g.step(mid, .36, .68)); col = g.mix(col, '#e6dcc4', g.step(fine, .56, .72) * .32); col = g.mix(col, '#6a5e4c', g.step(fine, .44, .3) * .4)
    pores = g.step(g.cell(55, v=v), .17, .08) * g.step(g.noise(7, 3, v=v), .45, .6)
    ck = g.cracks(1.3, .014, .5, .58, .4, seed + 2); up = g.nor()[2]
    col = g.mix(col, '#2f2820', g.sat(ck) * .8)
    dr = g.drip(20, .5, .48, .74) * g.step(up, .5, .1); col = g.mix(col, '#463b2c', dr * .62 * stain)
    col = g.mix(col, '#5a5038', g.step(g.noise(1.4, 6, .65, v=g.warp(.4, 1.5)), .5, .7) * g.step(up, .5, .9) * .55 * stain)
    col = g.mix(col, '#33291e', g.step(g.dirt(.18), .3, .85) * .66); ew = g.edge(.03, 10, .45, .7); col = g.mix(col, '#ddd2ba', ew * .55)
    return g.done(col, .86 + fine * .1, 0, mid * .3 + fine * .22 - pores * .5 - g.sat(ck) * .9 - ew * .35, .012, .014)


def metal(name, c, rust=1.0, rough=.42, seed=0, dents=1.0, chips=1.0, extra=None):
    """칠한 쇠. 모서리가 까지고 녹물이 흐른다. extra는 (색 바꾸는 함수)"""
    g = Graph(name); x, y, z = g.xyz(); v = g.sc((1, 1, 1), off=(seed, seed * 2, 0))
    mid = g.noise(3.4, 5, .6, v=v); fine = g.noise(60, 4, .7, v=v)
    col = extra(g, c) if extra else g.mix(c, c, 0)
    col = g.mix(col, g.mix(col, '#fff2d8', .42), g.step(mid, .44, .74) * .5); col = g.mix(col, g.mix(col, '#1a120c', .5), g.step(mid, .46, .28) * .45)
    ed = g.edge(.018, 13, .40, .58) * chips
    spots = g.step(g.noise(5.5, 8, .7, v=g.warp(.2, 4, v=v)), .665, .70) * rust
    r = g.sat(g.mx(ed * .9, spots)); halo = g.sat(g.step(g.noise(5.5, 8, .7, v=g.warp(.2, 4, v=v)), .60, .69) * rust - spots)
    rc = g.mix('#7a3514', '#3a1a0c', g.noise(22, 6, .75, v=v)); rc = g.mix(rc, '#c06a26', g.step(g.noise(48, 4, .7, v=v), .55, .72) * .7)
    col = g.mix(col, '#a85a24', halo * .24); dr = g.drip(34, .9, .55, .72) * rust * g.step(g.noise(1.6, 3, v=v), .46, .62); col = g.mix(col, '#8a4a20', dr * .38)
    col = g.mix(col, rc, r); col = g.mix(col, '#2c2119', g.step(g.dirt(.1), .3, .85) * .6)
    h = (1 - r) * .4 + fine * r * .5 + mid * .16 * dents
    return g.done(col, g.mix(rough, .9, r) + fine * .08 + mid * .1, 0, h, .006, .006)


def steel(name, c='#8d9294', rust=.7, seed=0):
    g = Graph(name); v = g.sc((1, 1, 1), off=(seed, 0, 0)); fine = g.noise(70, 4, .7, v=v); mid = g.noise(5, 6, .65, v=v)
    r = g.step(mid + g.dirt(.06) * .1, .60, .70) * rust; col = g.mix(c, g.mix(c, '#4a4a48', .5), g.step(mid, .4, .7)); rc = g.mix('#7a3b18', '#42200f', g.noise(26, 5, .7, v=v))
    col = g.mix(col, rc, r); col = g.mix(col, '#2a221c', g.step(g.dirt(.08), .3, .9) * .5)
    return g.done(col, .42 + fine * .16 + r * .35, 1 - r, mid * .2 + fine * .12, .004, .004)


def wood(name, c1='#b98350', c2='#7a4a28', axis='x', gloss=.62, worn=1.0, paint=None, seed=0):
    """나뭇결. axis는 결이 뻗은 쪽. 널빤지마다 색이 조금씩 다르다"""
    g = Graph(name); i = g.isl(); k = {'x': (.55, 9, 9), 'y': (9, .55, 9), 'z': (9, 9, .55)}[axis]
    p = g.pos(); a = g.n('VectorMath', operation='ADD'); g.put(p, a.inputs[0]); g.put(g.vec(i * 13.7, i * 7.3, i * 29.1 + seed), a.inputs[1]); v = S(g, a.outputs[0])
    wv = g.warp(.10, 1.1, v=v); ring = g.noise(1.35, 3, .5, v=g.sc(k, v=wv), warp=1.1); grain = g.noise(1, 5, .7, v=g.sc(tuple(q * (2.2 if q < 1 else 11) for q in k), v=wv)); rr = g.math('FRACT', ring * 7.5)
    line = g.step(rr, .0, .75) * g.step(rr, 1.0, .86)
    col = g.mix(c1, c2, line * .72); col = g.mix(col, g.mix(c1, c2, .75), g.step(grain, .5, .72) * .55); col = g.mix(col, '#2c170b', g.step(grain, .66, .8) * .45)
    kn = g.step(g.cell(1.0, v=g.sc(tuple(q * .30 for q in k), v=wv)), .13, .03); col = g.mix(col, '#3a1e0e', kn * .8)
    hs = g.n('HueSaturation'); g.put(col, hs.inputs['Color']); g.put(.78 + i * .42, hs.inputs['Value']); g.put(.82 + i * .3, hs.inputs['Saturation']); col = S(g, hs.outputs[0])
    fine = g.noise(90, 3, .7, v=v); split = g.step(grain, .735, .77)
    ed = g.edge(.02, 9, .42, .66) * worn; col = g.mix(col, g.mix(c1, '#ecd3a4', .62), ed * .62)
    grey = g.step(g.noise(1.8, 5, .6, v=v), .46, .74) * worn; col = g.mix(col, '#a5937a', grey * .42)
    h = grain * -.35 - line * .22 - split * .9 - kn * .2 + fine * .08; r = gloss + grain * .2 + grey * .12
    if paint:
        pn = g.noise(3.4, 8, .7, v=g.sc(tuple(q * .28 for q in k), v=wv)); off = g.sat(g.mx(g.step(pn, .60, .625), ed))
        pc = g.mix(paint, g.mix(paint, '#fff2d8', .4), g.step(g.noise(2.4, 4, v=v), .45, .7) * .5); pc = g.mix(pc, g.mix(paint, '#20140c', .5), g.step(grain, .6, .8) * .4)
        col = g.mix(pc, col, off); h = h * .5 + (1 - off) * .5; r = g.mix(.5, r, off)
    st = g.step(g.noise(2.6, 6, .65, v=g.warp(.3, 2)), .56, .72); col = g.mix(col, '#4a2f1a', st * .32)
    col = g.mix(col, '#22140b', g.step(g.dirt(.07), .35, .9) * .72)
    return g.done(col, r, 0, h, .006, .005)


def plastic(name, c, rough=.38, seed=0, dirt=.5):
    g = Graph(name); v = g.sc((1, 1, 1), off=(seed, 0, 0)); mid = g.noise(4, 4, v=v); sc = g.noise(1, 3, .6, v=g.sc((9, 60, 34), v=g.warp(.2, 3)))
    col = g.mix(c, g.mix(c, '#ffffff', .32), g.step(mid, .42, .75) * .5); col = g.mix(col, g.mix(c, '#ffffff', .6), g.step(sc, .69, .74) * .5); col = g.mix(col, '#3a2e24', g.step(g.dirt(.12), .3, .9) * dirt)
    ed = g.edge(.014, 16, .46, .7); col = g.mix(col, g.mix(c, '#ffffff', .4), ed * .28)
    return g.done(col, rough + mid * .16, 0, mid * .1 - g.step(sc, .69, .74) * .1, .003, .005)


def label(name, file, rough=.5, foil=False, aged=.35, wrinkle=.0, glow=0, rim=.4):
    """그림을 붙인 것. lab 자리에 맞춰 붙는다"""
    g = Graph(name); c, _ = g.image(file, g.uv('lab')); n = g.noise(7, 6, .65); f = g.noise(60, 3, .7)
    col = g.mix(c, g.mix(c, '#b08a50', .55, 'MULTIPLY'), g.step(n, .35, .72) * aged); col = g.mix(col, '#4a3826', g.step(g.noise(3.2, 6, .7, v=g.warp(.3, 3)), .62, .76) * aged * .6)
    col = g.mix(col, '#2a1e16', g.step(g.dirt(.06), .35, .95) * .55); ed = g.edge(.008, 30, .5, .7); col = g.mix(col, '#fff6e4', ed * rim)
    w = g.noise(11, 3, .5, v=g.warp(.12, 7)); w = g.math('ABSOLUTE', w - .5) * 2
    return g.done(col, rough + n * .1, .0, w * wrinkle + f * .03, .008, .003)


def canvas(name, c1, c2, n, x0, w, d):
    """줄무늬 천막 천. 올이 보이고, 볕에 바래고, 끝에 때가 앉았다"""
    g = Graph(name); u, v, _ = g.xyz(g.uv('lab')); x, y, z = g.xyz()
    s = g.math('FRACT', u * (n / 2)); e = .012; st = g.step(s + (g.noise(9, 3) - .5) * .012, .5 - e, .5 + e) - g.step(s, 1 - e * .5, 1.0)
    big = g.noise(1.1, 4, .6); mid = g.noise(4.5, 6, .65)
    a = g.mix(c1, g.mix(c1, '#ffd2a0', .42), g.sat(g.step(v, .75, .1) * .55 + g.step(big, .4, .7) * .4)); b = g.mix(c2, '#d8c49a', g.step(big, .35, .72) * .6)
    col = g.mix(a, b, st)
    wx = g.math('SINE', u * w * 900); wy = g.math('SINE', v * d * 900); wv = wx * .5 + wy * .5
    seam = g.step(g.math('ABSOLUTE', g.math('FRACT', u * (n / 2) * .5 + .25) - .5), .016, .010); col = g.mix(col, g.mix(col, '#5a3018', .55, 'MULTIPLY'), seam * .6)
    stain = g.step(g.noise(1.7, 7, .68, v=g.warp(.5, 1.6)), .54, .70); col = g.mix(col, '#7a5a34', stain * .34); rim = g.step(g.math('ABSOLUTE', g.noise(1.7, 7, .68, v=g.warp(.5, 1.6)) - .56), .012, .0); col = g.mix(col, '#6a4a28', rim * .28)
    low = g.step(v + (mid - .5) * .3, .84, 1.06); col = g.mix(col, '#4d3a26', low * .5); col = g.mix(col, '#3a2a1c', g.step(g.dirt(.14), .3, .9) * .5)
    fr = g.step(g.cell(2.3, v=g.sc((1, 1, 1), off=(3, 1, 0))), .06, .03); col = g.mix(col, '#e8e2cc', fr * .75)
    return g.done(col, .86 + mid * .1, 0, wv * .06 + mid * .3 + seam * .5, .004, 0)


def glaze(name, c1='#6b3a22', c2='#38190e', seed=0):
    """항아리 유약"""
    g = Graph(name); x, y, z = g.xyz(); n = g.noise(5, 5, .6, v=g.sc((1, 1, .5), off=(seed, 0, 0))); f = g.noise(40, 4, .7)
    col = g.mix(c1, c2, g.step(n, .35, .7)); col = g.mix(col, '#a8683a', g.step(f, .6, .75) * .35); d = g.drip(9, .5, .5, .7); col = g.mix(col, '#2a120a', d * .5)
    col = g.mix(col, '#c0a888', g.step(g.noise(3, 6, .7), .60, .74) * .35); ed = g.edge(.02, 12, .45, .7); col = g.mix(col, '#b5764a', ed * .5); col = g.mix(col, '#1c0e08', g.step(g.dirt(.12), .3, .9) * .6)
    return g.done(col, .24 + f * .22 + g.step(g.noise(3, 6, .7), .60, .74) * .4, 0, n * .4 + f * .12 + g.math('SINE', z * 160 + n * 5) * .05, .006, .008)


def soil(name='soil'):
    g = Graph(name); n = g.noise(24, 8, .75); c = g.cell(38); col = g.mix('#2e1d12', '#5f4128', n); col = g.mix(col, '#8a6a48', g.step(c, .2, .05) * .5)
    return g.done(col, .97, 0, n - c * .5, .02, 0)


def leaf(name='leaf', c1='#4f8a34', c2='#9ac456'):
    g = Graph(name); i = g.isl(); n = g.noise(14, 4, .6); u, v, _ = g.xyz(g.uv('lab')); col = g.mix(c1, c2, g.sat(i * .8 + (n - .5) * .7)); vein = g.step(g.math('ABSOLUTE', u - .5), .05, .015); col = g.mix(col, '#c8dc8a', vein * .45); col = g.mix(col, '#8a6a2a', g.step(n, .68, .78) * .7)
    return g.done(col, .5 + n * .2, 0, n * .3 - vein * .4, .004, 0)


def glow(name, c, rough=.3):
    g = Graph(name); return g.done(g.mix(c, c, 0), rough, 0, bev=0)
