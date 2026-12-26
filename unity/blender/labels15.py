# 야광 달이랑 행성 (Assets/Ui/yagwang.png, 2048x1024, 256칸 8x4)
# 위 두 줄은 불 껐을 때(밝기랑 비치는 색), 아래 두 줄은 불 켰을 때(뿌연 연두 플라스틱에 색 입힌 것)
# 0 초승달 1 혜성 2 은하 3 유성, 4~12 수성 금성 지구 화성 목성 토성 천왕성 해왕성 명왕성
# 넘파이가 블렌더에만 있어서 블렌더에 딸린 파이썬으로 돌림: "<블렌더 자리>/python/bin/python.exe" -X utf8 labels15.py
import os, math, random, zlib, struct
import numpy as np
S = 1024; C = S // 2; os.chdir(os.path.dirname(os.path.abspath(__file__))); MILK = np.array([211, 226, 184.])
yy, xx = np.mgrid[0:S, 0:S].astype(float)
class Pen:      # 동그라미랑 다각형만 그리는 작은 붓
    def __init__(s, a): s.a = a
    def ellipse(s, b, fill): x0, y0, x1, y1 = b; i0, i1, j0, j1 = [int(max(0, min(S, v))) for v in (y0 - 1, y1 + 2, x0 - 1, x1 + 2)]; X, Y = xx[i0:i1, j0:j1], yy[i0:i1, j0:j1]; s.a[i0:i1, j0:j1][((X - (x0 + x1) / 2) / ((x1 - x0) / 2)) ** 2 + ((Y - (y0 + y1) / 2) / ((y1 - y0) / 2)) ** 2 <= 1] = fill
    def polygon(s, p, fill):
        k = np.zeros((S, S), bool)
        for (x0, y0), (x1, y1) in zip(p, p[1:] + p[:1]):
            if y0 != y1: k ^= ((yy < y0) != (yy < y1)) & (xx < (x1 - x0) * (yy - y0) / (y1 - y0) + x0)
        s.a[k] = fill
def L(fill=0): a = np.full((S, S), float(fill)); return a, Pen(a)
def blur(a, b): r = int(b * 3); k = np.exp(-(np.arange(-r, r + 1) / b) ** 2 / 2); k /= k.sum(); p = np.pad(a, r, mode='edge'); p = np.apply_along_axis(lambda m: np.convolve(m, k, 'valid'), 0, p); return np.apply_along_axis(lambda m: np.convolve(m, k, 'valid'), 1, p)
def arr(im, b=0): return (blur(im, b) if b else im) / 255
def noise(sx, sy, seed): r = np.random.default_rng(seed).random((sy + 1, sx + 1)); u, v = xx / S * sx, yy / S * sy; i, j = v.astype(int), u.astype(int); f, g = v - i, u - j; f, g = f * f * (3 - 2 * f), g * g * (3 - 2 * g); return (r[i, j] * (1 - g) + r[i, j + 1] * g) * (1 - f) + (r[i + 1, j] * (1 - g) + r[i + 1, j + 1] * g) * f
def png(path, a): h, w, n = a.shape; raw = b''.join(b'\0' + a[i].tobytes() for i in range(h)); ch = lambda t, d: struct.pack('>I', len(d)) + t + d + struct.pack('>I', zlib.crc32(t + d)); open(path, 'wb').write(b'\x89PNG\r\n\x1a\n' + ch(b'IHDR', struct.pack('>IIBBBBB', w, h, 8, 6 if n == 4 else 2, 0, 0, 0)) + ch(b'IDAT', zlib.compress(raw, 9)) + ch(b'IEND', b''))
def relief(mask, h, col=None, glow=None):
    """mask 모양, h 도드라진 높이(0~1), col 입힌 색(없으면 민짜), 돌려주는 것은 밤 그림이랑 낮 그림"""
    m = arr(mask, 2); edge = arr(mask, 16); H = edge * 1.5 + h; gx = np.gradient(H, axis=1); gy = np.gradient(H, axis=0); lit = np.clip(1 + (-(gx + gy)) * 26, .72, 1.22)[..., None]
    base = np.ones((S, S, 3)) * MILK if col is None else col; day = np.clip(base * lit, 0, 255)
    g = .70 + .30 * np.clip(h, 0, 1); night = np.ones((S, S, 3)) * 255 * g[..., None] if glow is None else np.clip(glow * (g[..., None] + .1), 0, 255)
    return [np.dstack([a, m * 255]).astype('uint8') for a in (night, day)]
out = []
# 초승달. 구덩이가 도드라짐
m, d = L(); d.ellipse((60, 40, 1004, 984), fill=255); d.ellipse((330, -40, 1190, 820), fill=0); hl, e = L(150)
for x, y, r in ((190, 420, 62), (300, 640, 84), (500, 800, 58), (150, 600, 34), (660, 880, 40), (400, 830, 26), (215, 280, 30), (330, 500, 26)): e.ellipse((x - r, y - r, x + r, y + r), fill=235); e.ellipse((x - r * .68, y - r * .68, x + r * .68, y + r * .68), fill=70)
out.append(relief(m, arr(hl, 5)))
# 혜성. 머리는 별, 꼬리 세 갈래
def pent(x, y, r, a0=0, k=.46): return [(x + r * (1 if i % 2 == 0 else k) * math.sin(a0 + i * math.pi / 5), y - r * (1 if i % 2 == 0 else k) * math.cos(a0 + i * math.pi / 5)) for i in range(10)]
def tail(d, pts, w0, w1, f): [d.ellipse((x - w, y - w, x + w, y + w), fill=f) for i in range(200) for t in [i / 199] for x, y, w in [((1 - t) ** 2 * pts[0][0] + 2 * t * (1 - t) * pts[1][0] + t * t * pts[2][0], (1 - t) ** 2 * pts[0][1] + 2 * t * (1 - t) * pts[1][1] + t * t * pts[2][1], w0 + (w1 - w0) * t)]]
m, d = L(); hl, e = L(120); T3 = (((330, 660), (560, 330), (960, 130)), ((370, 730), (640, 520), (985, 380)), ((420, 790), (640, 690), (930, 640)))
for p in T3: tail(d, p, 100, 14, 255); tail(e, p, 34, 5, 225)
d.polygon(pent(270, 750, 262, -.5), fill=255); e.polygon(pent(270, 750, 170, -.5), fill=220); out.append(relief(m, arr(hl, 7)))
# 은하. 소용돌이
m, d = L(); hl, e = L(110); q = [(C + (C - 24) * (1 + .05 * math.sin(a * 2)) * math.cos(a), C + 330 * (1 + .05 * math.sin(a * 2)) * math.sin(a)) for a in np.linspace(0, 6.283, 90)]; d.polygon(q, fill=255)
for s in (0, math.pi): [e.ellipse((x - w, y - w * .7, x + w, y + w * .7), fill=235) for i in range(240) for t in [i / 239] for a in [s + t * 5.6] for x, y, w in [(C + (60 + 390 * t) * math.cos(a), C + (40 + 255 * t) * math.sin(a), 40 - 26 * t)]]
e.ellipse((C - 105, C - 74, C + 105, C + 74), fill=255); out.append(relief(m, arr(hl, 8)))
# 유성. 동그란 돌에 꼬리
m, d = L(); hl, e = L(120); tail(d, ((330, 690), (600, 420), (970, 60)), 236, 10, 255); d.ellipse((60, 430, 600, 970), fill=255); [tail(e, ((330 + a, 690 + b), (600 + a * .6, 420 + b * .6), (940, 90)), 22, 4, 230) for a, b in ((-110, -130), (0, 0), (130, 120))]; e.ellipse((110, 480, 550, 920), fill=205); [e.ellipse((x - r, y - r, x + r, y + r), fill=80) for x, y, r in ((250, 640, 56), (410, 760, 70), (300, 830, 34), (420, 590, 32))]; out.append(relief(m, arr(hl, 6)))

# 행성. 색을 입힌 것이라 가장자리에 플라스틱이 살짝 남고, 인쇄가 조금 밀려 있음
def rgb(h): return np.array([int(h[i:i + 2], 16) for i in (1, 3, 5)], float)
def mix(a, b, t): return a * (1 - t[..., None]) + b * t[..., None]
R = C - 22
def ball(paint, off=(5, -4), ring=None, r=R):
    m, d = L(); d.ellipse((C - r, C - r, C + r, C + r), fill=255); disc = np.hypot(xx - C, yy - C) / r; inner = np.clip((.955 - np.hypot(xx - C - off[0], yy - C - off[1]) / r) * 60, 0, 1); col, h = paint((xx - C) / r, (yy - C) / r); shade = np.clip(1.10 - .34 * disc ** 3 - .10 * ((xx - C) + (yy - C)) / r, .5, 1.2)[..., None]; col = mix(np.ones((S, S, 3)) * MILK, col * shade, inner)
    if ring is not None: m, col, h = ring(m, col, h, r)
    glow = np.clip(col * .62 + np.array([150, 255, 110]) * .52, 0, 255); return relief(m, h * .5 + .3, col, glow)
def bands(cols, wob, seed):      # 가로줄. 가장자리가 조금 물결침
    n = noise(9, 40, seed) - .5; n2 = noise(34, 60, seed + 1) - .5
    def f(u, v): t = np.clip((v + 1) / 2 + wob * n + wob * .5 * n2, 0, .9999) * len(cols); i = t.astype(int); k = np.clip((t - i - .82) / .18, 0, 1); P = np.array([rgb(c) for c in cols] + [rgb(cols[-1])]); return P[i] * (1 - k[..., None]) + P[i + 1] * k[..., None], (i % 2).astype(float)
    return f
def pits(col, dark, n, seed):
    rnd = random.Random(seed); P = [(rnd.uniform(-.85, .85), rnd.uniform(-.85, .85), rnd.uniform(.05, .2)) for _ in range(n)]
    def f(u, v):
        c = mix(np.ones((S, S, 3)) * rgb(col), rgb(dark), np.clip(noise(7, 7, seed) * 1.5 - .5, 0, 1)); h = np.ones((S, S)) * .6
        for x, y, r in P: q = np.hypot(u - x, v - y) / r; c = mix(c, rgb(dark) * .8, np.clip((1 - q) * 6, 0, 1) * .7); c = mix(c, rgb(col) * 1.15, np.clip(1 - abs(q - 1.05) * 7, 0, 1) * .7); h = np.where(q < 1, .1, np.where(q < 1.18, 1, h))
        return c, h
    return f
def venus(u, v): w = np.clip(noise(5, 16, 5) * .6 + noise(12, 30, 6) * .4 + .18 * np.sin(v * 9 + u * 2), 0, 1); return mix(np.ones((S, S, 3)) * rgb('#f2d690'), rgb('#cf8f3c'), np.clip(w * 1.6 - .45, 0, 1)), w
def earth(u, v):
    land = noise(6, 6, 11) * .62 + noise(15, 15, 12) * .38; k = np.clip((land - .53) * 26, 0, 1); c = mix(np.ones((S, S, 3)) * rgb('#2468c4'), rgb('#4da23e'), k); c = mix(c, rgb('#b79a58'), np.clip((land - .66) * 18, 0, 1)); cl = np.clip((noise(8, 22, 14) * .7 + noise(24, 48, 15) * .3 - .60) * 11, 0, 1); c = mix(c, rgb('#ffffff'), cl * .92); return mix(c, rgb('#ffffff'), np.clip((abs(v) - .86) * 30, 0, 1)), k
def mars(u, v): w = noise(7, 6, 21) * .6 + noise(18, 14, 22) * .4; c = mix(np.ones((S, S, 3)) * rgb('#d9582c'), rgb('#7e2f1c'), np.clip((w - .52) * 9, 0, 1) * .8); return mix(c, rgb('#fff6ea'), np.clip((-v - .80 + .05 * np.sin(u * 14)) * 24, 0, 1)), w
jb = bands(['#9c7a5c', '#d8b58c', '#f3e2c4', '#a85a34', '#f6ead2', '#f2dfba', '#b4683e', '#e9cfa2', '#f3e6cc', '#a98260', '#cdb08c'], .055, 31)
def jup(u, v): c, h = jb(u, v); q = np.hypot((u - .34) / .27, (v - .30) / .15); c = mix(c, rgb('#f7ead0'), np.clip((1.28 - q) * 7, 0, 1)); c = mix(c, rgb('#c93a20'), np.clip((1 - q) * 7, 0, 1)); return c, np.where(q < 1, 1, h)
def ura(u, v): return mix(np.ones((S, S, 3)) * rgb('#a6e4e6'), rgb('#7cc9d6'), np.clip(.5 + .5 * np.sin(u * 5 + v * 1.2), 0, 1) * .6), np.ones((S, S)) * .6
nb = bands(['#2a4fc0', '#3a68dc', '#2f58cc', '#4b7ce8', '#2c50c2'], .05, 51)
def nep(u, v): c, h = nb(u, v); q = np.hypot((u + .28) / .24, (v - .02) / .13); c = mix(c, rgb('#182c7e'), np.clip((1 - q) * 7, 0, 1)); return mix(c, rgb('#e6f0ff'), np.clip(1 - abs(v + .30 - .05 * np.sin(u * 5)) * 26, 0, 1) * (np.abs(u - .1) < .42) * .9), h
sb = bands(['#b48a4e', '#e6c684', '#f4e0ac', '#d2a45e', '#f0d596', '#c99a56'], .02, 41)
def ring(m, col, h, r):      # 기울어진 고리. 앞쪽은 몸을 가리고 뒤쪽은 가려짐. 중간에 검은 틈
    a = -.36; X = (xx - C) * math.cos(a) + (yy - C) * math.sin(a); Y = -(xx - C) * math.sin(a) + (yy - C) * math.cos(a); q = np.hypot(X / (C - 14), Y / ((C - 14) * .27)); on = (q < 1) & (q > .56); front = on & (Y > 0) | on & (np.hypot(xx - C, yy - C) > r); t = np.clip((q - .56) / .44, 0, 1); rc = mix(np.ones((S, S, 3)) * rgb('#c79a5a'), rgb('#f6e6bc'), .5 + .5 * np.sin(t * 30)); rc = np.where((np.abs(t - .60) < .045)[..., None], rgb('#4a3a28'), rc); M = m > 0; m2 = (M | on) * 255.; return m2, np.where(front[..., None], rc, col), np.where(front, 1, h)
out += [ball(pits('#a79a8c', '#6d6258', 16, 3)), ball(venus, (-5, 3)), ball(earth, (4, 5)), ball(mars, (-4, -5)), ball(jup), ball(sb, (0, 0), ring, 268), ball(ura, (6, 2)), ball(nep, (-6, 4)), ball(pits('#cdb79c', '#8d7760', 7, 9), (7, 5))]
im = np.zeros((1024, 2048, 4))
for i, pair in enumerate(out):
    for k, a in enumerate(pair): f = a.astype(float); al = f[..., 3:]; q = np.dstack([f[..., :3] * al, al]).reshape(256, 4, 256, 4, 4).mean((1, 3)); q[..., :3] /= np.maximum(q[..., 3:], 1); e = q[..., 3] < 2; q[e, :3] = q[~e, :3].mean(0); y, x = (i // 8 + k * 2) * 256, i % 8 * 256; im[y:y + 256, x:x + 256] = q
png('../Assets/Ui/yagwang.png', im.astype('uint8')); bg = np.full((1024, 2048, 3), 30.); bg[512:] = (226, 220, 206); al = im[..., 3:] / 255; png(os.path.join(os.environ.get('PV', '.'), 'yagwang_.png'), (bg * (1 - al) + im[..., :3] * al).astype('uint8'))
