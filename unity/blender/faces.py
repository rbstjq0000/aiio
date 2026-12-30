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


# 먹는 얼굴. 0 아 벌림, 1 이로 물고 당김, 2 오물 왼쪽, 3 오물 오른쪽, 4 쪽 빨기, 5 꿀꺽, 6 이 시림, 7 뜨거움, 8 맛있음, 9 셔
def eat(m):
    f = Face(); LN, HR = '#a85a40', '#3f2a23'; bw = lambda t: 1.4 + 2.6 * math.sin(min(1, t * .9 + .1) * math.pi) ** .7; ln = lambda P, w=2.2, c=LIP: f.line(P, lambda t: 1.0 + w * math.sin(t * math.pi) ** .6, c)
    shut = lambda x, s: f.line([(s * 52, 91), (s * 31, 82), (s * 52, 74)], lambda t: 2.0 + 2.2 * math.sin(t * math.pi) ** .7, INK)
    for s in (-1, 1):
        cheek(f, s * 64, 58, s); x = s * 40
        if m == 1: f.line([(s * 28, 84), (s * 40, 80.5), (s * 53, 83)], lambda t: 1.8 + 2.4 * math.sin(t * math.pi) ** .7, INK); f.line([(s * 46, 76), (s * 52, 73.5)], 1.2, INK)
        elif m in (2, 3): dot(f, x, 81, 6.8, 8.6); f.line([(x - 10, 89.5), (x, 91), (x + 10, 89.5)], 1.7, INK)
        elif m == 5: arch(f, x, 81, 11, -4.2, 3.4)
        elif m in (6, 7): shut(x, s)
        elif m == 8: arch(f, x, 78, 12.5, 9.5, 4.4)
        elif m == 9:
            if s > 0: shut(x, s)
            else: dot(f, x, 80, 6.0, 7.4); f.line([(x - 11, 87), (x, 88.6), (x + 11, 86)], 2.0, INK)
        elif m == 4: dot(f, x, 82, 6.8, 9.6)
        elif m >= 10 and s > 0: shut(x, s)
        else: dot(f, x, 80, 7.0, 9.4)
        B = {0: ((24, 113), (39, 118), (56, 112)), 1: ((22, 99), (38, 105), (57, 108)), 4: ((24, 111), (39, 116), (56, 110)), 5: ((25, 110), (39, 113.5), (55, 107)), 6: ((22, 105), (38, 104), (57, 98)), 7: ((22, 112), (38, 110), (57, 101)), 8: ((25, 111), (39, 117), (55, 111)), 9: ((22, 101), (38, 106), (57, 107))}.get(m, ((25, 107), (39, 111.5), (55, 106)))
        f.line([(s * p[0], p[1]) for p in B], bw, HR)
    f.line([(1, 76), (8.4, 63.6), (-1.6, 60.4)], 2.0, LN)
    if m == 0: mouth(f, [(-23, 47), (0, 51), (23, 47), (28, 27), (17, 10), (0, 6.5), (-17, 10), (-28, 27)], 7, 11)
    elif m == 1:      # 이를 앙다물고 물고 있음
        q = [(-22, 41), (0, 43.5), (22, 41), (20, 29), (0, 26.5), (-20, 29)]; k = f.fill(q, TTH); f.line([(-20, 35.2), (0, 35.6), (20, 35.2)], 1.6, '#b9a184', k); [f.line([(x, 44), (x, 26)], 1.0, '#d2bfa2', k) for x in (-13.5, -6.6, 0, 6.6, 13.5)]; f.line(q + [q[0], q[1]], 2.0, '#5c241f')
    elif m in (2, 3):      # 입 다물고 우물우물. 입술이 씹는 쪽으로 쏠리고 턱에 주름
        d = -1 if m == 2 else 1; ln([(d * -10, 33.5), (d * -2, 36.0), (d * 7, 33.8), (d * 17, 37.6)], 2.6); f.line([(d * 17.4, 41.4), (d * 21, 36.4), (d * 18.6, 32.6)], 1.5, LIP); f.line([(d * -4, 25.6), (d * 5, 24.4), (d * 12, 26.6)], 1.4, LN)
    elif m == 4: k = f.fill([(-6.4, 37), (0, 40.4), (6.4, 37), (7.4, 32), (0, 27.6), (-7.4, 32)], '#c9695a'); f.ell((0, 34), 2.6, 3.0, MOU); f.line([(-6.4, 37), (0, 40.4), (6.4, 37), (7.4, 32), (0, 27.6), (-7.4, 32), (-6.4, 37)], 1.7, '#7c332a'); [f.line([(s * 12.5, 39), (s * 14.6, 34), (s * 12.5, 29)], 1.3, LN) for s in (-1, 1)]
    elif m == 5: ln([(-9, 34.5), (0, 36.6), (9, 34.5)], 2.4); f.line([(-6, 28.4), (0, 27.0), (6, 28.4)], 1.4, LN)
    elif m == 6:
        q = [(-27, 40), (-13, 43.6), (0, 41), (13, 43.6), (27, 40), (25, 27), (12, 24), (0, 26.6), (-12, 24), (-25, 27)]; k = f.fill(q, TTH); f.line([(-26, 33.4), (-12, 34.6), (0, 33.6), (12, 34.6), (26, 33.4)], 1.7, '#b09a80', k); [f.line([(x, 45), (x, 22)], 1.0, '#d2bfa2', k) for x in (-19, -12.6, -6.3, 0, 6.3, 12.6, 19)]; f.line(q + [q[0], q[1]], 2.0, '#5c241f')
    elif m == 7: mouth(f, [(-13, 41), (0, 44.4), (13, 41), (16, 29), (0, 20), (-16, 29)], 0, 0); k = f.fill([(-8, 30), (0, 32), (8, 30), (8.4, 18), (0, 13.6), (-8.4, 18)], TNG); f.line([(-8, 30), (-8.4, 18), (0, 13.6), (8.4, 18), (8, 30)], 1.5, '#9c4036'); f.line([(0, 27), (0, 19)], 1.1, '#b9493e', k)
    elif m == 8: ln([(-17, 38.4), (-6, 31.6), (6, 31.6), (17, 38.4)], 2.6); [f.line([(s * 15.4, 41.6), (s * 20, 37.6)], 1.5, LIP) for s in (-1, 1)]
    elif m == 9: ln([(-9, 32), (-3.4, 37), (0, 33.6), (3.4, 37), (9, 32)], 2.4); [f.line([(x * .6, 41), (x, 44.6)], 1.2, LN) for x in (-9, 0, 9)]; f.line([(-7, 26), (0, 24), (7, 26)], 1.3, LN)
    elif m >= 10:      # 물든 혀 내밀기. 파랑, 빨강, 초록, 노랑
        c, d = (('#4d83d6', '#2c4f8e'), ('#dc4a44', '#8c2a2a'), ('#57b257', '#2f6e34'), ('#e6bd4c', '#94762a'))[m - 10]; mouth(f, [(-19, 41), (0, 43), (19, 41), (17, 32), (0, 27), (-17, 32)], 6, 0); k = f.fill([(-11, 34), (0, 36), (11, 34), (12.4, 14), (7, 6), (0, 4), (-7, 6), (-12.4, 14)], c)
        f.line([(-11, 34), (-12.4, 14), (-7, 6), (0, 4), (7, 6), (12.4, 14), (11, 34)], 1.7, d); f.line([(0, 30), (0, 14)], 1.3, d, k); [f.line([(s * 21, 44), (s * 25, 39)], 1.5, LIP) for s in (-1, 1)]
    os.makedirs(os.path.join(OUT, '..', 'Resources', 'Nyam'), exist_ok=True); s = f.im.resize((1024, 1024), Image.LANCZOS); s.save(os.path.join(OUT, '..', 'Resources', 'Nyam', f'nyam_F{m}.png'))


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
KIDS = {'hyun': (5.6, 7.6, .8, 2, 56), 'eun': (6.6, 11.2, .55, 3, 58), 'bora': (7.2, 9.4, .7, -3, 57), 'dong': (6.2, 7.4, 1.5, -4, 55), 'soon': (7.8, 11.6, .8, 4, 57), 'min': (6.0, 9.0, .7, 5, 58), 'yun': (6.8, 10.4, .5, 1, 57), 'chul': (5.4, 6.4, 1.35, 1, 54), 'jun': (5.0, 5.6, .5, -1, 56)}


def kid(n, m='F'):
    ex, ey, bt, droop, ch = KIDS[n]; f = Face(); LN = '#a85a40' if n != 'dong' else '#8d4a33'; girl = n in ('eun', 'bora', 'soon', 'yun'); HR = {'eun': '#4a2d1f', 'dong': '#1d1716'}.get(n, '#2c211e'); bw = lambda t: bt * (1.4 + 2.6 * math.sin(min(1, t * .9 + .1) * math.pi) ** .7)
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
    if n == 'jun': c = [(-70, 70), (-46, 75), (-43.6, 64), (-67.6, 59)]; m_ = f.fill(c, '#e6b183'); f.fill([(-62, 71.7), (-54, 73.3), (-51.6, 62.3), (-59.6, 60.7)], '#f3cfa8', True, m_); f.line(c + [c[0]], 1.2, '#b57a52')      # 볼에 반창고
    f.line([(-4.6, 62), (0, 59.4), (4.6, 62)] if girl else [(1, 74), (7.4, 63.6), (-1.6, 60.4)], 1.9, LN); gap = {'soon': -5, 'dong': None, 'min': 6}.get(n)
    if m == 'F1': mouth(f, [(-27, 45), (0, 39.5), (27, 45), (20, 24), (0, 14), (-20, 24)], 7.5, 10, gap)
    elif m == 'F2': mouth(f, [(0, 42), (9, 38), (10, 26), (0, 18), (-10, 26), (-9, 38)], 0, 5)
    elif m == 'F3': f.line([(-17, 29), (-9, 34.6), (0, 33.4), (9, 34.8), (17, 29.4)], lambda t: 1.4 + 1.5 * math.sin(t * math.pi), LIP)
    elif m == 'F4': f.line([(-15, 34), (0, 36.6), (15, 34)], lambda t: 1.8 + 1.4 * math.sin(t * math.pi), LIP)
    elif m == 'F5': mouth(f, [(-21, 46), (0, 48.5), (21, 46), (25, 29), (14, 15.5), (0, 13.5), (-14, 15.5), (-25, 29)], 7, 9, gap)
    elif n == 'soon' and m == 'F': mouth(f, [(-16, 38), (0, 36), (16, 38), (11, 27), (0, 23.5), (-11, 27)], 6, 4, -4)
    elif n == 'jun': f.line([(-9, 33.4), (0, 32.8), (9, 33.4)], lambda t: 1.3 + 1.0 * math.sin(t * math.pi), LIP)
    elif n == 'dong': f.line([(-20, 35), (-4, 32.4), (12, 34.6), (23, 42)], lambda t: 1.4 + 1.7 * math.sin(t * math.pi), LIP)
    elif n == 'hyun': f.line([(-11, 34.6), (0, 32.6), (11, 34.6)], lambda t: 1.2 + 1.2 * math.sin(t * math.pi), LIP)
    else: f.line([(-17, 38.5), (-6, 32.5), (6, 32.5), (17, 38.5)], lambda t: 1.2 + 1.5 * math.sin(t * math.pi), LIP)
    f.save(n + '_' + m)


# 웃음 참기 얼굴. pul은 웃기는 쪽(눈 넷 × 입 넷), cham은 참는 쪽 여섯. 둘 다 보통 얼굴 붓 그대로
def base(who, by):
    f = Face(); d = who == 'deok'; LN, HR = ('#a2553a', '#2c211e') if d else ('#a85a40', '#3f2a23'); bw = (lambda t: 2.6 + 5.0 * math.sin(max(.05, min(.95, t)) * math.pi) ** .55) if d else (lambda t: 1.4 + 2.6 * math.sin(min(1, t * .9 + .1) * math.pi) ** .7)
    for s in (-1, 1):
        cheek(f, s * (70 if d else 64), 55 if d else 58, s)
        if d: [f.ell((s * a, b), 1.25, 1.25, '#c0694a', a=190) for a, b in ((54, 66), (61, 69), (67, 64))]
        q = by[(s + 1) // 2] if isinstance(by[0], (list, tuple)) and isinstance(by[0][0], (list, tuple)) else by; f.line([(s * a, b - (5 if d else 0)) for a, b in q], bw, HR)
    return f, d, LN


def nose(f, d, LN, hole=0):
    if d:
        f.line([(-6.4, 61), (0, 57.4), (6.4, 61)], 2.0, LN); q = [(-17, 71), (17, 75.4), (18, 66.6), (-16, 62.2)]; f.fill(q, '#eab98a', False); f.line(q + [q[0]], 1.3, '#a96c48'); f.fill([(-5.6, 72.0), (6.0, 73.6), (6.8, 65.6), (-4.8, 64.0)], '#f6d6b4', False)
        for a in (-12, -9, 10.6, 13.6): f.ell((a, 67.2 + a * .13), .8, .8, '#b87d58')
    else: f.line([(1, 76), (8.4, 63.6), (-1.6, 60.4)], 2.0, LN)


def ball(f, x, z, rx, ry, px_, pz, pr, w=1.9):
    m = f.ell((x, z), rx, ry, '#fffaf0'); f.ell((x + px_, z + pz), pr, pr * 1.15, INK, m); f.ell((x + px_ - pr * .3, z + pz + pr * .4), pr * .3, pr * .3, '#fffaf0', m); f.line([(x + math.cos(i / 20 * math.tau) * rx, z + math.sin(i / 20 * math.tau) * ry) for i in range(21)], w, INK); return m


def out(f, n): s = os.path.join(OUT, '..', 'Resources', 'Uteum'); os.makedirs(s, exist_ok=True); f.im.resize((1024, 1024), Image.LANCZOS).save(os.path.join(s, n + '.png'))


def pul(who, e, m):
    UP, WD, SK = ((24, 115), (39, 121), (56, 114)), ((22, 112), (38, 104), (57, 112)), (((22, 100), (38, 101), (57, 97)), ((24, 117), (39, 125), (56, 118)))
    f, d, LN = base(who, {0: ((25, 107), (39, 111.5), (55, 106)), 1: WD, 2: UP, 3: SK}[e])
    for s in (-1, 1):
        x = s * 40
        if e == 0: dot(f, x, 81, 7.0, 9.6)
        elif e == 1: ball(f, x, 83, 14.2, 15.4, -s * 8.2, -4.5, 5.0)                                    # 사팔눈
        elif e == 2:                                                                                       # 눈 까뒤집기. 아래 빨간 살이 보임
            k = f.ell((x, 83), 14.6, 15.8, '#fff6ea'); f.fill([(x - 15, 77), (x, 73.4), (x + 15, 77), (x + 15, 64), (x - 15, 64)], '#e2705f', True, k); f.ell((x, 97.5), 6, 6.4, INK, k); [f.line([(x + a, 84 + b), (x + a * .5, 86 + b * .6), (x + a * .25, 85)], 1.0, '#d9705f', k) for a, b in ((-12, 3), (12, 2), (-11, -3), (11, -4))]
            f.line([(x + math.cos(i / 20 * math.tau) * 14.6, 83 + math.sin(i / 20 * math.tau) * 15.8) for i in range(21)], 1.9, INK)
        elif s > 0: ball(f, x, 86, 15.4, 17.6, 0, 1, 5.4)                                                  # 짝눈
        else: f.line([(x - 13, 82), (x, 78.6), (x + 13, 83)], lambda t: 2 + 2.4 * math.sin(t * math.pi) ** .7, INK); [f.line([(x + a, 75.4), (x + a * 1.3, 71.6)], 1.3, LN) for a in (-6, 1, 8)]
    nose(f, d, LN); gap = -5 if d else None
    if m == 0: f.line([(-15, 35), (0, 33.4), (15, 35)], lambda t: 1.6 + 1.7 * math.sin(t * math.pi), LIP)
    elif m == 1:                                                                                           # 메롱
        mouth(f, [(-24, 42), (0, 40), (24, 42), (20, 31), (0, 26), (-20, 31)], 6, 0, gap); k = f.fill([(-12, 35), (0, 36.5), (12, 35), (14.4, 12), (8, 1), (0, -1.6), (-8, 1), (-14.4, 12)], TNG)
        f.line([(-12, 34), (-14.4, 12), (-8, 1), (0, -1.6), (8, 1), (14.4, 12), (12, 34)], 1.8, '#9c4036'); f.line([(0, 31), (.6, 12)], 1.5, '#b9493e', k); f.ell((-6, 9), 2.2, 4.0, '#ef9a8c', k, a=190)
    elif m == 2:                                                                                           # 아. 목젖까지
        q = [(-22, 47), (0, 52), (22, 47), (28, 27), (19, 5), (0, 0), (-19, 5), (-28, 27)]; mouth(f, q, 7, 13, gap); k = f.fill([(-3.4, 41), (3.4, 41), (4.6, 30), (0, 25.4), (-4.6, 30)], '#c4574c'); f.line([(-3.4, 41), (-4.6, 30), (0, 25.4), (4.6, 30), (3.4, 41)], 1.4, '#5c241f')
    else:                                                                                                  # 오리입
        k = f.fill([(-21, 37), (-11, 44.6), (0, 41.4), (11, 44.6), (21, 37), (13, 25), (0, 21), (-13, 25)], '#de8577'); f.ell((-6, 40), 4, 1.8, '#f3b3a4', k, a=200); f.line([(-17, 35), (-7, 32.4), (0, 34.6), (7, 32.4), (17, 35)], 2.2, '#7c332a', k)
        f.line([(-21, 37), (-11, 44.6), (0, 41.4), (11, 44.6), (21, 37), (13, 25), (0, 21), (-13, 25), (-21, 37), (-11, 44.6)], 2.0, '#7c332a'); [f.line([(s * 25, 44), (s * 28, 36), (s * 25, 28)], 1.4, LN) for s in (-1, 1)]
    out(f, f'pul_{who}_{e}{m}')


def cham(who, m):
    f, d, LN = base(who, {0: ((23, 101), (38, 106), (57, 107)), 1: ((24, 108), (38, 105), (56, 99)), 2: (((24, 104), (39, 107), (56, 102)), ((24, 110), (39, 117), (56, 112))), 3: ((22, 108), (38, 104), (56, 97)), 4: ((24, 114), (39, 119), (56, 112)), 5: ((25, 112), (39, 118), (56, 110))}[m]); gap = -5 if d else None
    drop = lambda x, z, r: (f.fill([(x, z + r * 2.0), (x + r, z), (x + r * .7, z - r), (x, z - r * 1.35), (x - r * .7, z - r), (x - r, z)], '#a9dcf2'), f.line([(x, z + r * 2.0), (x + r, z), (x + r * .7, z - r), (x, z - r * 1.35), (x - r * .7, z - r), (x - r, z), (x, z + r * 2.0)], 1.2, '#4f8fb0'), f.ell((x - r * .3, z - r * .2), r * .22, r * .35, '#ffffff'))
    for s in (-1, 1):
        x = s * 40
        if m == 0: dot(f, x, 81, 6.8, 9.4); f.line([(x - 11, 91), (x, 92.6), (x + 11, 91)], 2.2, INK); f.line([(x - 8, 68.6), (x, 67), (x + 8, 68.6)], 1.2, LN)
        elif m == 1: ball(f, x, 82, 12.4, 13.8, s * 1.0, 3.0, 4.6)
        elif m == 2: dot(f, x + 5, 82, 6.6, 8.6); f.line([(x - 10, 91), (x + 1, 92.4), (x + 12, 90)], 2.0, INK)
        elif m == 3: f.line([(s * 54, 86), (s * 40, 79.4), (s * 27, 81)], lambda t: 2.4 + 2.2 * math.sin(t * math.pi) ** .7, INK); [f.line([(s * (55 + a), 88 - a * 1.6), (s * (60 + a), 91 - a * 2.4)], 1.3, LN) for a in (0, 3)]; drop(s * 58, 76, 4.4)
        elif m == 4: ball(f, x, 84, 13, 15, 0, 3.6, 4.8)
        else: arch(f, x, 78, 14, 10.5, 4.8); drop(s * 62, 82, 5.0); drop(s * 74, 92, 3.6)
    nose(f, d, LN)
    if m == 0:      # 입술을 안으로 말아 묾
        f.line([(-17, 34), (-6, 35.6), (6, 35.6), (17, 34)], lambda t: 2.0 + 1.4 * math.sin(t * math.pi), LIP); [f.line([(s * 20, 38.4), (s * 21.6, 34), (s * 20, 29.6)], 1.5, LIP) for s in (-1, 1)]; f.line([(-8, 27.4), (0, 26), (8, 27.4)], 1.4, LN); [f.line([(a, 38.6), (a * .9, 40.8)], 1.0, LN) for a in (-9, 0, 9)]
    elif m == 1: k = f.fill([(-7, 36.4), (0, 38.6), (7, 36.4), (6.4, 31), (0, 29), (-6.4, 31)], '#cf7667'); f.line([(-7.4, 34.4), (-2, 33.2), (3, 34.6), (7.6, 33.6)], 2.0, '#7c332a'); [f.line([(s * 11.5, 39), (s * 13.6, 34), (s * 11.5, 29)], 1.5, LN) for s in (-1, 1)]
    elif m == 2: f.line([(-16, 33), (-5, 35), (6, 32), (16, 36), (22, 43)], lambda t: 1.7 + 1.7 * math.sin(t * math.pi), LIP); f.line([(20, 46), (25, 41)], 1.5, LIP); f.line([(-18, 36), (-19.4, 31)], 1.3, LIP)
    elif m == 3:      # 웃음이 새어 나오는 입. 이로 아랫입술 묾
        k = f.fill([(-25, 43), (-10, 37), (10, 37), (25, 43), (19, 29), (0, 25), (-19, 29)], MOU); f.fill([(-24, 44), (24, 44), (18, 32), (0, 29.6), (-18, 32)], TTH, False, k); [f.line([(a, 44), (a, 28)], 1.0, '#d2bfa2', k) for a in (-12, -6, 0, 6, 12)]; f.line([(-25, 43), (-10, 37), (10, 37), (25, 43), (19, 29), (0, 25), (-19, 29), (-25, 43)], 2.0, '#5c241f'); f.line([(-9, 21), (0, 19.4), (9, 21)], 1.5, LN)
    elif m == 4: mouth(f, [(-9, 40), (0, 43), (9, 40), (10.6, 30), (0, 22.6), (-10.6, 30)], 0, 5)
    else: mouth(f, [(-34, 49), (-14, 42), (14, 42), (34, 49), (30, 24), (15, 4), (0, 0), (-15, 4), (-30, 24)], 8.5, 14, gap)
    out(f, f'cham_{who}_{m}')


# 놀 때 얼굴. 애마다 붓은 그대로 두고 표정만. Resources/Eolgul/이름_표정.png
# a 아 벌림, mul 이로 물고 당김, oL oR 오물오물, kkul 꿀꺽, mat 맛있음, him 끙(힘줌), aya 아야, hek 헥헥, jip 혀 빼꼼(집중), eo 어어(휘청), meong 멍, heh 씨익, ul 울상
NORI = ('a', 'mul', 'oL', 'oR', 'kkul', 'mat', 'him', 'aya', 'hek', 'jip', 'eo', 'meong', 'heh', 'ul')


def nori(n, m):
    d, b = n == 'deok', n == 'boy'; ex, ey, bt, droop, ch = (7.0, 9.6, 1, 0, 58) if b else (6.8, 8.2, 1.9, 0, 55) if d else KIDS[n]; f = Face(); girl = n in ('eun', 'bora', 'soon', 'yun'); LN = '#a2553a' if d else '#8d4a33' if n == 'dong' else '#a85a40'
    HR = {'boy': '#3f2a23', 'eun': '#4a2d1f', 'dong': '#1d1716'}.get(n, '#2c211e'); bw = (lambda t: 2.6 + 5.0 * math.sin(max(.05, min(.95, t)) * math.pi) ** .55) if d else (lambda t: bt * (1.4 + 2.6 * math.sin(min(1, t * .9 + .1) * math.pi) ** .7)); gap = {'soon': -5, 'min': 6, 'deok': -5}.get(n)
    X = 38 if d else 40; Z = -2 if d else 0; ln = lambda P, w=2.2, c=LIP: f.line(P, lambda t: 1.0 + w * math.sin(t * math.pi) ** .6, c); lid = lambda x, z, w, k=1.8: f.line([(x - w, z), (x, z + 1.5), (x + w, z)], k, INK)
    tight = lambda s: f.line([(s * 52, 91 + Z), (s * 31, 82 + Z), (s * 52, 74 + Z)], lambda t: 2.0 + 2.2 * math.sin(t * math.pi) ** .7, INK)
    drop = lambda x, z, r: (f.fill([(x, z + r * 2.0), (x + r, z), (x + r * .7, z - r), (x, z - r * 1.35), (x - r * .7, z - r), (x - r, z)], '#a9dcf2'), f.line([(x, z + r * 2.0), (x + r, z), (x + r * .7, z - r), (x, z - r * 1.35), (x - r * .7, z - r), (x - r, z), (x, z + r * 2.0)], 1.2, '#4f8fb0'), f.ell((x - r * .3, z - r * .2), r * .22, r * .35, '#ffffff'))
    BR = {'a': ((24, 113), (39, 118), (56, 112)), 'mul': ((22, 99), (38, 105), (57, 108)), 'kkul': ((25, 110), (39, 113.5), (55, 107)), 'mat': ((25, 111), (39, 117), (55, 111)), 'him': ((20, 95), (37, 101), (57, 107)), 'hek': ((24, 111), (39, 110), (56, 102)), 'jip': ((23, 104), (38, 108), (56, 107)), 'eo': ((24, 117), (39, 121), (56, 111)), 'meong': ((25, 112), (39, 115), (55, 111)), 'ul': ((24, 113), (38, 108), (56, 98))}
    for s in (-1, 1):
        x = s * X; cheek(f, s * (70 if d else 64), ch + (3 if m in ('mat', 'heh') else 0), s)
        if d: [f.ell((s * a, c), 1.25, 1.25, '#c0694a', a=190) for a, c in ((54, 66), (61, 69), (67, 64))]
        elif n in ('soon', 'dong'): [f.ell((s * a, c), 1.2, 1.2, '#c0694a', a=170) for a, c in ((52, 66), (59, 69), (65, 64))]
        if m == 'a': dot(f, x, 80 + Z, ex, ey * .95)
        elif m == 'mul': f.line([(s * 28, 84 + Z), (s * 40, 80.5 + Z), (s * 53, 83 + Z)], lambda t: 1.8 + 2.4 * math.sin(t * math.pi) ** .7, INK); f.line([(s * 46, 76 + Z), (s * 52, 73.5 + Z)], 1.2, INK)
        elif m in ('oL', 'oR'): dot(f, x, 81 + Z, ex * .96, ey * .86); lid(x, 81 + Z + ey * .86 + 1.2, ex + 4, 1.7)
        elif m == 'kkul': arch(f, x, 81 + Z, ex + 4, -4.2, 3.4)
        elif m == 'mat': arch(f, x, 78 + Z, ex + 5.5, 9.5, 4.4)
        elif m == 'him': tight(s); f.line([(s * 13, 97 + Z), (s * 10.6, 90 + Z)], 1.5, LN)
        elif m == 'aya':
            if s > 0: tight(s)
            else: dot(f, x, 81 + Z, ex * .9, ey * .72); lid(x, 81 + Z + ey * .72 + 1, ex + 4.4, 2.2)
        elif m == 'hek': dot(f, x, 78 + Z, ex * .96, ey * .62); f.line([(x - 11, 84.4 + Z + s * 1.4), (x, 86.2 + Z), (x + 11, 84.4 + Z - s * 1.4)], 2.6, INK); f.line([(x - 8, 68 + Z), (x, 66.2 + Z), (x + 8, 68 + Z)], 1.2, LN)
        elif m == 'jip': dot(f, x, 78.5 + Z, ex * .96, ey * .80); lid(x, 78.5 + Z + ey * .8 + 1, ex + 4.2, 2.2)
        elif m == 'eo': f.ell((x, 84 + Z), 12.6, 14.8, '#fffaf0'); f.line([(x + math.cos(i / 20 * math.tau) * 12.6, 84 + Z + math.sin(i / 20 * math.tau) * 14.8) for i in range(21)], 1.7, INK); f.ell((x + s * 1.2, 82 + Z), 4.4, 5.6, INK); f.ell((x + s * 1.2 - 1.4, 84.4 + Z), 1.4, 1.7, '#fffaf0')
        elif m == 'meong': dot(f, x, 82 + Z, ex * .66, ex * .72)
        elif m == 'heh':
            if s > 0: arch(f, x, 79 + Z, ex + 5, 7.6, 4.2)
            else: dot(f, x, 80 + Z, ex, ey * .66); lid(x, 80 + Z + ey * .66 + 1.2, ex + 4.6, 2.4)
        elif m == 'ul': m_ = f.ell((x, 80 + Z), ex + 1.4, ey * .95, INK); f.ell((x - ex * .3, 80 + Z + ey * .4), ex * .34, ey * .26, '#fffaf0'); f.ell((x + ex * .1, 80 + Z - ey * .62), ex * .9, ey * .30, '#bfe6f6', m_); f.line([(x - 11, 89 + Z + s * 2.6), (x, 91 + Z), (x + 11, 89 + Z - s * 2.6)], 2.0, INK); drop(s * (X + 7), 66 + Z, 3.0)
        if girl and m in ('a', 'oL', 'oR', 'jip', 'meong', 'ul'):
            for k in (0, 1): f.line([(x + s * (ex + .5), 86 - k * 4), (x + s * (ex + 6.5), 90 - k * 5)], 1.6, INK)
        q = BR.get(m, ((25, 107 + droop), (39, 111.5), (55, 107 - droop)));
        if m == 'aya': q = ((22, 98), (38, 103), (57, 105)) if s > 0 else ((24, 112), (39, 113), (56, 104))
        if m == 'heh': q = ((25, 108), (39, 115), (56, 111)) if s > 0 else ((22, 99), (38, 104), (57, 108))
        f.line([(s * a, c - (5 if d else 0)) for a, c in q], bw, HR)
    if n == 'jun': c = [(-70, 70), (-46, 75), (-43.6, 64), (-67.6, 59)]; f.fill(c, '#e6b183'); f.line(c + [c[0]], 1.2, '#b57a52')
    if d: nose(f, True, LN)
    else: f.line([(-4.6, 62), (0, 59.4), (4.6, 62)] if girl else [(1, 75), (8.0, 63.6), (-1.6, 60.4)], 1.9, LN)
    def grit(q, zs, xs, mid):      # 앙다문 이
        k = f.fill(q, TTH); f.line(mid, 1.6, '#b9a184', k); [f.line([(x, zs[0]), (x, zs[1])], 1.0, '#d2bfa2', k) for x in xs]
        if gap is not None: f.fill([(gap - 3.1, zs[0]), (gap + 3.1, zs[0]), (gap + 3.1, (zs[0] + zs[1]) / 2), (gap - 3.1, (zs[0] + zs[1]) / 2)], MOU, False, k)
        f.line(q + [q[0], q[1]], 2.0, '#5c241f')
    if m == 'a': mouth(f, [(-24, 47), (0, 51), (24, 47), (29, 27), (18, 9), (0, 5), (-18, 9), (-29, 27)], 7, 12, gap)
    elif m == 'mul': grit([(-22, 41), (0, 43.5), (22, 41), (20, 29), (0, 26.5), (-20, 29)], (44, 26), (-13.5, -6.6, 0, 6.6, 13.5), [(-20, 35.2), (0, 35.6), (20, 35.2)])
    elif m in ('oL', 'oR'): c = -1 if m == 'oL' else 1; ln([(c * -10, 33.5), (c * -2, 36.0), (c * 7, 33.8), (c * 17, 37.6)], 2.6); f.line([(c * 17.4, 41.4), (c * 21, 36.4), (c * 18.6, 32.6)], 1.5, LIP); f.line([(c * -4, 25.6), (c * 5, 24.4), (c * 12, 26.6)], 1.4, LN); f.line([(c * 50, 50), (c * 58, 42), (c * 52, 33)], 1.5, LN)
    elif m == 'kkul': ln([(-9, 34.5), (0, 36.6), (9, 34.5)], 2.4); f.line([(-6, 28.4), (0, 27.0), (6, 28.4)], 1.4, LN)
    elif m == 'mat': ln([(-17, 38.4), (-6, 31.6), (6, 31.6), (17, 38.4)], 2.6); [f.line([(s * 15.4, 41.6), (s * 20, 37.6)], 1.5, LIP) for s in (-1, 1)]
    elif m == 'him': grit([(-27, 40), (-13, 43.6), (0, 41), (13, 43.6), (27, 40), (25, 27), (12, 24), (0, 26.6), (-12, 24), (-25, 27)], (45, 22), (-19, -12.6, -6.3, 0, 6.3, 12.6, 19), [(-26, 33.4), (-12, 34.6), (0, 33.6), (12, 34.6), (26, 33.4)]); [f.line([(s * 31, 45), (s * 34, 37), (s * 31, 29)], 1.5, LN) for s in (-1, 1)]
    elif m == 'aya': k = f.fill([(-21, 38), (-9, 44), (4, 41), (22, 47), (20, 32), (6, 26), (-8, 28), (-19, 24)], MOU); f.fill([(-22, 48), (24, 52), (22, 40.4), (4, 36), (-9, 38), (-20, 33)], TTH, False, k); f.line([(-21, 38), (-9, 44), (4, 41), (22, 47), (20, 32), (6, 26), (-8, 28), (-19, 24), (-21, 38), (-9, 44)], 1.9, '#5c241f')
    elif m == 'hek': mouth(f, [(-19, 43), (0, 46), (19, 43), (22, 28), (12, 14), (0, 11), (-12, 14), (-22, 28)], 5, 0, gap); k = f.fill([(-9, 27), (0, 30), (9, 27), (10, 13), (5, 5.4), (0, 4), (-5, 5.4), (-10, 13)], TNG); f.line([(-9, 27), (-10, 13), (-5, 5.4), (0, 4), (5, 5.4), (10, 13), (9, 27)], 1.6, '#9c4036'); f.line([(0, 26), (.4, 13)], 1.2, '#b9493e', k); drop(66, 94, 4.4); drop(-71, 82, 3.4)
    elif m == 'jip': ln([(-13, 35.4), (-2, 33.6), (8, 34.6), (17, 38.4)], 2.4); k = f.fill([(6, 35.4), (12, 37.6), (17, 38), (19, 29), (14, 24.6), (8, 27)], TNG); f.line([(6, 34.8), (8, 27), (14, 24.6), (19, 29), (17.4, 37.6)], 1.6, '#9c4036'); f.line([(12, 34), (13.4, 29)], 1.1, '#b9493e', k)
    elif m == 'eo': k = f.fill([(-20, 40), (-10, 44), (0, 40), (10, 44), (20, 40), (17, 25), (8, 21.6), (0, 24.6), (-8, 21.6), (-17, 25)], MOU); f.ell((0, 23), 9, 5, TNG, k); f.line([(-20, 40), (-10, 44), (0, 40), (10, 44), (20, 40), (17, 25), (8, 21.6), (0, 24.6), (-8, 21.6), (-17, 25), (-20, 40), (-10, 44)], 1.9, '#5c241f')
    elif m == 'meong': k = f.fill([(0, 38), (4.6, 36), (5.2, 31), (0, 27.6), (-5.2, 31), (-4.6, 36)], MOU); f.line([(0, 38), (4.6, 36), (5.2, 31), (0, 27.6), (-5.2, 31), (-4.6, 36), (0, 38), (4.6, 36)], 1.6, '#5c241f')
    elif m == 'heh': mouth(f, [(-20, 34), (-4, 35.4), (12, 40), (28, 49), (25, 34), (12, 24.6), (-4, 23.6), (-15, 27)], 13, 0, gap); f.line([(26, 52), (31, 45.6)], 1.6, LIP)
    elif m == 'ul': f.line([(-20, 28), (-12, 35.4), (-4, 32.4), (4, 35.4), (12, 32.2), (20, 27)], lambda t: 1.8 + 1.7 * math.sin(t * math.pi), LIP); f.line([(-8, 22.6), (-3, 24.6), (3, 22.4), (8, 24.4)], 1.4, LN)
    s = os.path.join(OUT, '..', 'Resources', 'Eolgul'); os.makedirs(s, exist_ok=True); f.im.resize((1024, 1024), Image.LANCZOS).save(os.path.join(s, f'{n}_{m}.png'))



if __name__ == '__main__':
    os.makedirs(os.path.join(OUT, 'deok'), exist_ok=True); A = sys.argv[1:] or ['boy', 'deok', 'lady']
    for w in A:
        if w == 'eat': [eat(m) for m in range(14)]; continue
        if w == 'uteum': [pul(n, e, m) for n in ('boy', 'deok') for e in range(4) for m in range(4)]; [cham(n, m) for n in ('boy', 'deok') for m in range(6)]; continue
        if w == 'nori': [nori(n, m) for n in (A[A.index('nori') + 1:] or ('boy', 'deok', *[k for k in KIDS if k != 'jun'])) for m in (NORI[6:] if n == 'boy' else NORI)]; break
        if w in KIDS: os.makedirs(os.path.join(OUT, w), exist_ok=True); [kid(w, m) for m in MOODS]; continue
        if w == 'lady': lady()
        else: [globals()[w](m) for m in MOODS]
