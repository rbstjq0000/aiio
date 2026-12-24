# 평평하게 그린 얼굴 그림. 보통 파이썬(PIL)으로 돌림
# python faces.py
import sys, os, math
from PIL import Image, ImageDraw, ImageFilter
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Art'); N = 3072; MM = N / 200   # 가로세로 200mm. 가운데가 코, 아래가 턱에서 -10mm


def px(p): return ((p[0] + 100) * MM, (190 - p[1]) * MM)


def cr(P, n=14, closed=False):
    Q = []; m = len(P); g = (lambda i: P[i % m]) if closed else (lambda i: P[max(0, min(m - 1, i))])
    for i in range(m if closed else m - 1):
        a, b, c, d = g(i - 1), g(i), g(i + 1), g(i + 2)
        for k in range(n): t = k / n; Q.append(tuple(.5 * (2 * b[j] + (c[j] - a[j]) * t + (2 * a[j] - 5 * b[j] + 4 * c[j] - d[j]) * t * t + (3 * b[j] - a[j] - 3 * c[j] + d[j]) * t ** 3) for j in (0, 1)))
    return Q if closed else Q + [tuple(P[-1])]


class Face:
    def __init__(s): s.im = Image.new('RGBA', (N, N), (0, 0, 0, 0))

    def fill(s, P, c, curve=True, clip=None, a=255, blur=0):
        m = Image.new('L', (N, N), 0); ImageDraw.Draw(m).polygon([px(p) for p in (cr(P, closed=True) if curve else P)], fill=a)
        if blur: m = m.filter(ImageFilter.GaussianBlur(blur * MM))
        s.put(m, c, clip); return m

    def put(s, m, c, clip=None):
        from PIL import ImageChops
        if clip: m = ImageChops.multiply(m, clip)
        l = Image.new('RGBA', (N, N), c); l.putalpha(m); s.im = Image.alpha_composite(s.im, l)

    def line(s, P, w, c, clip=None, a=255):
        """굵기가 변하는 선. w는 숫자나 0~1 함수"""
        Q = cr(P, 40); L = [0]
        for p, q in zip(Q, Q[1:]): L.append(L[-1] + math.dist(p, q))
        m = Image.new('L', (N, N), 0); d = ImageDraw.Draw(m); f = w if callable(w) else (lambda t: w * (math.sin(max(.04, min(.96, t)) * math.pi) ** .45))
        for i in range(len(Q) - 1):
            k = max(1, int(math.dist(Q[i], Q[i + 1]) * MM / 2))
            for j in range(k): t = j / k; p = px((Q[i][0] + (Q[i + 1][0] - Q[i][0]) * t, Q[i][1] + (Q[i + 1][1] - Q[i][1]) * t)); r = f((L[i] + (L[i + 1] - L[i]) * t) / L[-1]) * MM / 2; d.ellipse((p[0] - r, p[1] - r, p[0] + r, p[1] + r), fill=a)
        s.put(m, c, clip)

    def ell(s, c, rx, ry, col, clip=None, a=255, blur=0): return s.fill([(c[0] + math.cos(i / 24 * math.tau) * rx, c[1] + math.sin(i / 24 * math.tau) * ry) for i in range(24)], col, True, clip, a, blur)
    def save(s, n, size=2048): s.im.resize((size, size), Image.LANCZOS).save(os.path.join(OUT, n.split('_')[0], n + '.png'))


def cheek(f, x, z, s):
    """물감 번진 볼에 색연필 빗금"""
    f.ell((x, z), 19, 12, '#ee7f62', a=165, blur=4)
    for i in range(6): a = (i - 2.5) * 5.4; h = 8.5 * math.sqrt(max(.1, 1 - (a / 17) ** 2)); f.line([(x + a - 3.2, z - h), (x + a + 3.2, z + h)], 1.1, '#d8644a', a=170)


# 종이 그림 얼굴. 점 눈에 발그레한 볼
def boy(shut=False):
    f = Face(); LN, HR = '#a85a40', '#3f2a23'
    for s in (-1, 1):
        cheek(f, s * 64, 58, s)
        if shut: f.line([(s * 40 - 10, 82), (s * 40, 77.4), (s * 40 + 10, 82)], lambda t: 1.6 + 2.2 * math.sin(t * math.pi) ** .7, '#2a1a17')
        else: f.ell((s * 40, 82), 7.0, 10.6, '#2a1a17'); f.ell((s * 40 - 2.0, 86.6), 2.2, 2.7, '#fffaf0')
        f.line([(s * 25, 107), (s * 39, 111.5), (s * 55, 106)], lambda t: 1.4 + 2.6 * math.sin(min(1, t * .9 + .1) * math.pi) ** .7, HR)
    f.line([(1, 76), (8.4, 63.6), (-1.6, 60.4)], 2.0, LN); f.line([(-19, 38.5), (-5, 31.5), (9, 32.4), (20, 40.5)], lambda t: 1.2 + 1.4 * math.sin(t * math.pi), '#8a3a2c'); f.line([(18.4, 43.6), (22.6, 38.4)], 1.5, '#8a3a2c')
    f.save('boy_B' if shut else 'boy_F')


# 동그란 안경에 웃는 눈. 안경은 따로 만들어서 씌움
def lady():
    f = Face(); LN = '#b06a4c'
    for s in (-1, 1):
        cheek(f, s * 66, 54, s); f.line([(s * 41 - 14.5, 77), (s * 41 - 8, 84.4), (s * 41, 87), (s * 41 + 8, 84.4), (s * 41 + 14.5, 77)], lambda t: 1.6 + 2.4 * math.sin(t * math.pi) ** .7, '#2a1a17')
        f.line([(s * 27, 112), (s * 40, 118), (s * 54, 112.6)], lambda t: 1.2 + 1.8 * math.sin(t * math.pi) ** .7, '#8d837f')
        for a, b in ((86, 90), (80, 80), (74, 70)): f.line([(s * 61, a), (s * 70, b)], 1.3, LN)
        f.line([(s * 35.5, 48), (s * 41, 38.5), (s * 39, 28)], 1.6, LN)
    f.line([(-9.6, 72), (-11, 61), (0, 56.4), (11, 61), (9.6, 72)], 1.9, LN); q = [(-25, 39.5), (0, 33), (25, 39.5), (18, 24), (0, 17), (-18, 24)]; m = f.fill(q, '#8a3a30'); f.fill([(-23, 39), (0, 33), (23, 39), (19, 32), (0, 26.6), (-19, 32)], '#fff8ea', True, m); f.fill([(-13, 20), (0, 25.4), (13, 20), (0, 14)], '#d9695c', True, m)
    f.line([(-28.5, 41.6), (-14, 35.4), (0, 33), (14, 35.4), (28.5, 41.6)], 2.2, '#6b2a20'); f.line([(-24, 38), (-17, 24), (0, 16.8), (17, 24), (24, 38)], 1.7, '#6b2a20'); f.line([(-25, 134), (0, 137.6), (25, 134)], 1.3, LN, a=170)
    f.save('lady_F')


if __name__ == '__main__': boy(); boy(True); lady()
