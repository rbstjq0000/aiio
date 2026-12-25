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


INK, LIP, MOU, TNG, TTH = '#2a1a17', '#8a3a2c', '#7c2f2a', '#dd6f60', '#fff8ea'


def dot(f, x, z, rx, ry):
    """점 눈. 왼쪽 위에 하얀 점"""
    f.ell((x, z), rx, ry, INK); f.ell((x - rx * .29, z + ry * .43), rx * .31, ry * .25, '#fffaf0')


def arch(f, x, z, w, up, th=3.8): f.line([(x - w, z), (x, z + up), (x + w, z)], lambda t: 1.6 + (th - 1.6) * math.sin(t * math.pi) ** .7, INK)   # 감거나 웃는 눈


def mouth(f, q, teeth=0, tongue=0, gap=None):
    """벌린 입. teeth는 윗니가 내려온 만큼, gap은 이 빠진 자리"""
    m = f.fill(q, MOU); xs = [p[0] for p in q]; zs = [p[1] for p in q]; x0, x1, z0, z1 = min(xs), max(xs), min(zs), max(zs); c = (x0 + x1) / 2
    if tongue: f.ell((c, z0 + tongue * .2), (x1 - x0) * .34, tongue, TNG, m)
    if teeth: f.fill([(x0 - 5, z1 + 9), (x1 + 5, z1 + 9), (x1 + 5, z1 - teeth * .8), (c, z1 - teeth), (x0 - 5, z1 - teeth * .8)], TTH, False, m)
    if gap is not None: f.fill([(gap - 3.1, z1 + 9), (gap + 3.1, z1 + 9), (gap + 3.1, z1 - teeth - 3), (gap - 3.1, z1 - teeth - 3)], MOU, False, m)
    f.line(q + [q[0], q[1]], 1.9, '#5c241f')


# 표정. 0 보통, B 눈 감음, 1 함박웃음, 2 깜짝, 3 시무룩, 4 노려봄, 5 기합
MOODS = ('F', 'B', 'F1', 'F2', 'F3', 'F4', 'F5')


# 종이 그림 얼굴. 점 눈에 발그레한 볼
def boy(m='F'):
    f = Face(); LN, HR = '#a85a40', '#3f2a23'; bw = lambda t: 1.4 + 2.6 * math.sin(min(1, t * .9 + .1) * math.pi) ** .7
    for s in (-1, 1):
        cheek(f, s * 64, 58 if m != 'F1' else 61, s); x = s * 40
        if m == 'B': arch(f, x, 82, 10, -4.6)
        elif m == 'F1': arch(f, x, 78, 12, 9.5, 4.4)
        elif m == 'F2': f.ell((x, 84), 12.4, 14.6, '#fffaf0'); f.line([(x + math.cos(i / 20 * math.tau) * 12.4, 84 + math.sin(i / 20 * math.tau) * 14.6) for i in range(21)], 1.7, INK); f.ell((x, 84), 5.2, 6.8, INK); f.ell((x - 1.6, 87), 1.7, 2.0, '#fffaf0')
        elif m == 'F3': dot(f, x, 79, 6.4, 8.6); f.line([(x - 11, 89 + s * 2.2), (x, 91.4), (x + 11, 89 - s * 2.2)], 2.0, INK)
        elif m == 'F4': dot(f, x, 81, 6.6, 8.4); f.line([(x - 11, 88 + s * 3.4), (x, 90), (x + 11, 88 - s * -3.4)], 2.6, INK)
        elif m == 'F5': f.line([(s * 52, 91), (s * 31, 82), (s * 52, 74)], lambda t: 2.0 + 2.2 * math.sin(t * math.pi) ** .7, INK)
        else: dot(f, x, 82, 7.0, 10.6)
        B = {'F1': ((25, 110), (39, 116), (55, 110)), 'F2': ((24, 116), (39, 123), (56, 117)), 'F3': ((24, 112), (39, 109), (55, 101)), 'F4': ((22, 98), (38, 104), (56, 108)), 'F5': ((21, 97), (38, 104), (57, 109))}.get(m, ((25, 107), (39, 111.5), (55, 106)))
        f.line([(s * p[0], p[1]) for p in B], bw, HR)
    f.line([(1, 76), (8.4, 63.6), (-1.6, 60.4)], 2.0, LN)
    if m == 'F1': mouth(f, [(-27, 45), (0, 39.5), (27, 45), (20, 24), (0, 14), (-20, 24)], 7.5, 10)
    elif m == 'F2': mouth(f, [(0, 42), (9, 38), (10, 26), (0, 18), (-10, 26), (-9, 38)], 0, 5)
    elif m == 'F3': f.line([(-19, 29), (-10, 35.6), (0, 33.4), (9, 35.8), (18, 29.6)], lambda t: 1.4 + 1.5 * math.sin(t * math.pi), LIP); f.line([(-6, 23), (0, 21.4), (6, 23)], 1.3, LN)
    elif m == 'F4': f.line([(-15, 34), (0, 36.6), (15, 34)], lambda t: 1.8 + 1.4 * math.sin(t * math.pi), LIP); f.line([(-18.6, 37.4), (-15.4, 31)], 1.6, LIP); f.line([(18.6, 37.4), (15.4, 31)], 1.6, LIP)
    elif m == 'F5': mouth(f, [(-21, 46), (0, 48.5), (21, 46), (25, 29), (14, 15.5), (0, 13.5), (-14, 15.5), (-25, 29)], 7, 9)
    else: f.line([(-19, 38.5), (-5, 31.5), (9, 32.4), (20, 40.5)], lambda t: 1.2 + 1.4 * math.sin(t * math.pi), LIP); f.line([(18.4, 43.6), (22.6, 38.4)], 1.5, LIP)
    f.save('boy_' + m)


# 덕배. 숱 많은 눈썹에 옆으로 긴 눈, 콧등에 반창고, 앞니 하나 빠짐
def deok(m='F'):
    f = Face(); LN, HR = '#a2553a', '#2c211e'; bw = lambda t: 2.6 + 5.0 * math.sin(max(.05, min(.95, t)) * math.pi) ** .55
    for s in (-1, 1):
        cheek(f, s * 70, 55 if m != 'F1' else 59, s); x = s * 38
        for i, (a, b) in enumerate(((54, 66), (61, 69), (67, 64))): f.ell((s * a, b), 1.25, 1.25, '#c0694a', a=190)
        if m == 'B': arch(f, x, 80, 11, -4.2)
        elif m == 'F1': arch(f, x, 77, 13, 8.4, 4.8)
        elif m == 'F2': f.ell((x, 82), 13.2, 13.6, '#fffaf0'); f.line([(x + math.cos(i / 20 * math.tau) * 13.2, 82 + math.sin(i / 20 * math.tau) * 13.6) for i in range(21)], 1.8, INK); f.ell((x, 82), 4.8, 5.6, INK); f.ell((x - 1.5, 84.4), 1.5, 1.7, '#fffaf0')
        elif m == 'F3': dot(f, x, 77, 6.6, 6.8); f.line([(x - 12, 85 + s * 2.6), (x, 87), (x + 12, 85 - s * 2.6)], 2.2, INK); f.line([(x - 8, 67.6), (x, 66), (x + 8, 67.6)], 1.2, LN)
        elif m == 'F4': dot(f, x, 79, 6.6, 6.6); f.line([(x - 12, 85.4 - s * 3.6), (x, 86.4), (x + 12, 85.4 + s * 3.6)], 3.0, INK)
        elif m == 'F5': f.line([(s * 51, 88), (s * 28, 80), (s * 51, 72)], lambda t: 2.2 + 2.4 * math.sin(t * math.pi) ** .7, INK)
        else: dot(f, x, 80, 6.8, 8.2); f.line([(x - 11.5, 87.6 - s * 1.0), (x, 89.8), (x + 11.5, 87.6 + s * 1.0)], 2.3, INK)
        B = {'F1': ((20, 107), (38, 115), (57, 108)), 'F2': ((20, 112), (38, 121), (58, 114)), 'F3': ((19, 107), (38, 106), (57, 97)), 'F4': ((17, 92), (36, 99), (58, 105)), 'F5': ((17, 92), (36, 100), (59, 106))}.get(m, ((19, 98), (37, 105), (58, 103)))
        f.line([(s * p[0], p[1]) for p in B], bw, HR)
    f.line([(-6.4, 61), (0, 57.4), (6.4, 61)], 2.0, LN)
    # 콧등 반창고
    q = [(-17, 71), (17, 75.4), (18, 66.6), (-16, 62.2)]; f.fill(q, '#eab98a', False); f.line(q + [q[0]], 1.3, '#a96c48'); f.fill([(-5.6, 72.0), (6.0, 73.6), (6.8, 65.6), (-4.8, 64.0)], '#f6d6b4', False)
    for a in (-12, -9, 10.6, 13.6): f.ell((a, 67.2 + a * .13), .8, .8, '#b87d58')
    if m == 'F1': mouth(f, [(-32, 45), (0, 38), (32, 45), (24, 22), (0, 12), (-24, 22)], 8.5, 10, -5)
    elif m == 'F2': mouth(f, [(0, 44), (13, 40), (14, 24), (0, 14), (-14, 24), (-13, 40)], 0, 6)
    elif m == 'F3': f.line([(-20, 27), (-12, 34), (0, 36), (12, 34), (20, 27)], lambda t: 1.8 + 1.8 * math.sin(t * math.pi), LIP); f.line([(-7, 23.6), (0, 21.6), (7, 23.6)], 1.4, LN)
    elif m == 'F4': mouth(f, [(-20, 39), (0, 37.6), (20, 41), (19, 30), (0, 28), (-19, 29)], 14, 0, -5); f.line([(-18, 33.8), (0, 32.8), (18, 35.2)], 1.2, '#b9a995')
    elif m == 'F5': mouth(f, [(-25, 47), (0, 49.5), (25, 47), (29, 28), (16, 13), (0, 11), (-16, 13), (-29, 28)], 8.5, 10, -5)
    elif m == 'B': f.line([(-22, 37), (-6, 32), (10, 33), (24, 42)], lambda t: 1.5 + 1.7 * math.sin(t * math.pi), LIP)
    else: mouth(f, [(-23, 38.5), (0, 36), (25, 44), (17, 29), (0, 25), (-15, 29)], 8, 0, -4)
    f.save('deok_' + m)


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


# 동네 친구들. 같은 붓으로 눈, 눈썹, 입매만 다르게. (눈 가로, 세로, 눈썹 굵기, 눈썹 처진 만큼, 볼 높이)
KIDS = {'hyun': (5.6, 7.6, .8, 2, 56), 'eun': (6.6, 11.2, .55, 3, 58), 'bora': (7.2, 9.4, .7, -3, 57), 'dong': (6.2, 7.4, 1.5, -4, 55), 'soon': (7.8, 11.6, .8, 4, 57)}


def kid(n, m='F'):
    ex, ey, bt, droop, ch = KIDS[n]; f = Face(); LN = '#a85a40' if n != 'dong' else '#8d4a33'; girl = n in ('eun', 'bora', 'soon'); HR = {'eun': '#4a2d1f', 'dong': '#1d1716'}.get(n, '#2c211e'); bw = lambda t: bt * (1.4 + 2.6 * math.sin(min(1, t * .9 + .1) * math.pi) ** .7)
    for s in (-1, 1):
        cheek(f, s * 64, ch + (3 if m == 'F1' else 0), s); x = s * 40
        if n in ('soon', 'dong'): [f.ell((s * a, b), 1.2, 1.2, '#c0694a', a=170) for a, b in ((52, 66), (59, 69), (65, 64))]
        if m == 'B': arch(f, x, 82, ex + 3, -4.6)
        elif m == 'F1': arch(f, x, 78, ex + 5, 9.5, 4.4)
        elif m == 'F2': f.ell((x, 84), 12.4, 14.6, '#fffaf0'); f.line([(x + math.cos(i / 20 * math.tau) * 12.4, 84 + math.sin(i / 20 * math.tau) * 14.6) for i in range(21)], 1.7, INK); f.ell((x, 84), 5.0, 6.4, INK); f.ell((x - 1.6, 87), 1.7, 2.0, '#fffaf0')
        elif m == 'F3': dot(f, x, 79, ex * .92, ey * .82); f.line([(x - 11, 89 + s * 2.2), (x, 91.4), (x + 11, 89 - s * 2.2)], 2.0, INK)
        elif m == 'F4': dot(f, x, 80, ex * .95, ey * .80); f.line([(x - 11, 88 - s * 3.4), (x, 90), (x + 11, 88 + s * 3.4)], 2.6, INK)
        elif m == 'F5': f.line([(s * 52, 91), (s * 31, 82), (s * 52, 74)], lambda t: 2.0 + 2.2 * math.sin(t * math.pi) ** .7, INK)
        else: dot(f, x, 82, ex, ey)
        if girl and m in ('F', 'F3', 'F4', 'B'):
            for k in (0, 1): f.line([(x + s * (ex + .5), 86 - k * 4), (x + s * (ex + 6.5), 90 - k * 5)], 1.6, INK)
        if n == 'dong' and m == 'F': f.line([(x - 10, 89.4), (x, 90.6), (x + 10, 89.4)], 2.0, INK)
        B = {'F1': ((25, 110), (39, 116), (55, 110)), 'F2': ((24, 116), (39, 123), (56, 117)), 'F3': ((24, 112), (39, 109), (55, 101)), 'F4': ((22, 98), (38, 104), (56, 108)), 'F5': ((21, 97), (38, 104), (57, 109))}.get(m, ((25, 107 + droop), (39, 111.5), (55, 107 - droop)))
        f.line([(s * p[0], p[1]) for p in B], bw, HR)
    f.line([(-4.6, 62), (0, 59.4), (4.6, 62)] if girl else [(1, 74), (7.4, 63.6), (-1.6, 60.4)], 1.9, LN); gap = {'soon': -5, 'dong': None}.get(n)
    if m == 'F1': mouth(f, [(-27, 45), (0, 39.5), (27, 45), (20, 24), (0, 14), (-20, 24)], 7.5, 10, gap)
    elif m == 'F2': mouth(f, [(0, 42), (9, 38), (10, 26), (0, 18), (-10, 26), (-9, 38)], 0, 5)
    elif m == 'F3': f.line([(-17, 29), (-9, 34.6), (0, 33.4), (9, 34.8), (17, 29.4)], lambda t: 1.4 + 1.5 * math.sin(t * math.pi), LIP)
    elif m == 'F4': f.line([(-15, 34), (0, 36.6), (15, 34)], lambda t: 1.8 + 1.4 * math.sin(t * math.pi), LIP)
    elif m == 'F5': mouth(f, [(-21, 46), (0, 48.5), (21, 46), (25, 29), (14, 15.5), (0, 13.5), (-14, 15.5), (-25, 29)], 7, 9, gap)
    elif n == 'soon' and m == 'F': mouth(f, [(-16, 38), (0, 36), (16, 38), (11, 27), (0, 23.5), (-11, 27)], 6, 4, -4)
    elif n == 'dong': f.line([(-20, 35), (-4, 32.4), (12, 34.6), (23, 42)], lambda t: 1.4 + 1.7 * math.sin(t * math.pi), LIP)
    elif n == 'hyun': f.line([(-11, 34.6), (0, 32.6), (11, 34.6)], lambda t: 1.2 + 1.2 * math.sin(t * math.pi), LIP)
    else: f.line([(-17, 38.5), (-6, 32.5), (6, 32.5), (17, 38.5)], lambda t: 1.2 + 1.5 * math.sin(t * math.pi), LIP)
    f.save(n + '_' + m)


if __name__ == '__main__':
    os.makedirs(os.path.join(OUT, 'deok'), exist_ok=True); A = sys.argv[1:] or ['boy', 'deok', 'lady']
    for w in A:
        if w in KIDS: os.makedirs(os.path.join(OUT, w), exist_ok=True); [kid(w, m) for m in MOODS]; continue
        if w == 'lady': lady()
        else: [globals()[w](m) for m in MOODS]
