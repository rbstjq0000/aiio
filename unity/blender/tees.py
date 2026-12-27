# 티셔츠 가슴 그림. 보통 파이썬으로 돌림: python tees.py
# 덕배 글씨는 붓으로 새로 그린 것. 그때 티에 있던 영어 문구랑 도깨비 로고는 안 씀
import math, os, random, sys
from PIL import Image, ImageDraw, ImageFont, ImageFilter
from faces import cr
N = 2048; IMG = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'img')


def brush(im, P, w, seed):
    """붓 한 획. 눌렀다 떼는 굵기에 끝으로 갈수록 갈라짐"""
    r = random.Random(seed); Q = cr(P, 60); L = [0]
    for a, b in zip(Q, Q[1:]): L.append(L[-1] + math.dist(a, b))
    m = Image.new('L', (N, N), 0); d = ImageDraw.Draw(m)
    for _ in range(170):
        h, end = r.uniform(-1, 1), r.uniform(.70, 1.15); pts = []
        for i, (x, y) in enumerate(Q):
            t = L[i] / L[-1]
            if t > end: break
            a, b = Q[max(0, i - 2)], Q[min(len(Q) - 1, i + 2)]; dx, dy = b[0] - a[0], b[1] - a[1]; n = math.hypot(dx, dy) or 1
            j = h * w / 2 * (.62 + .44 * math.sin(min(1, t * 1.25 + .12) * math.pi) ** .8 + .25 * math.exp(-(t / .08) ** 2)) * (1 if t < .8 else 1 - (t - .8) * 1.4); pts.append((x - dy / n * j, y + dx / n * j))
        if len(pts) > 2: d.line(pts, fill=255, width=max(3, int(w * (.085 if abs(h) < .7 else .035))), joint='curve')
    im.paste('#fff8ea', (0, 0), m.filter(ImageFilter.GaussianBlur(1.4)))


def ring(x, y, a, b): return [(x + math.sin(t / 12 * math.tau + .3) * a, y - math.cos(t / 12 * math.tau + .3) * b) for t in range(13)]


# 글자마다 100칸짜리 네모 안에 적은 획. (점들, 굵기)
STROKE = {
    '붉': [([(28, 6), (29, 41)], 13), ([(72, 4), (71, 41)], 13), ([(29, 23), (71, 21)], 9), ([(29, 40), (71, 38)], 11), ([(3, 55), (50, 52), (97, 51)], 13), ([(51, 54), (50, 66)], 11), ([(14, 71), (45, 69), (44, 81), (17, 82), (17, 95), (48, 93)], 8.5), ([(56, 71), (87, 69), (84, 84), (76, 99)], 11)],
    '은': [(ring(50, 21, 21, 17), 11), ([(3, 51), (50, 48), (97, 47)], 13), ([(24, 62), (24, 91), (52, 92), (84, 88)], 12.5)],
    '악': [(ring(29, 29, 21, 21), 11.5), ([(71, 2), (72, 58)], 13.5), ([(73, 29), (95, 27)], 11), ([(18, 70), (77, 66), (76, 82), (70, 101)], 13)],
    '마': [([(13, 21), (14, 72)], 12), ([(13, 22), (52, 19), (51, 71)], 12), ([(14, 70), (52, 68)], 11), ([(76, 1), (77, 50), (75, 101)], 14), ([(77, 47), (99, 45)], 11.5)]}


def deok():
    im = Image.new('RGB', (N, N), '#b9252c'); k = 8.6
    for i, (c, x, y) in enumerate((('붉', 120, 130), ('은', 1080, 90), ('악', 150, 1080), ('마', 1070, 1050))):
        for j, (P, w) in enumerate(STROKE[c]): brush(im, [(x + a * k, y + b * k) for a, b in P], w * k * 1.12, i * 10 + j)
    im.resize((1024, 1024), Image.LANCZOS).save(os.path.join(IMG, 'deok_tee.png'))


def boy():
    f = ImageFont.truetype('C:/Windows/Fonts/NanumGothic.ttf', 700); b = Image.new('RGB', (1024, 1024), '#f7f1e2'); d = ImageDraw.Draw(b)
    for c, w in (('#24406f', 58), ('#d9523f', 22)):
        for i, t in enumerate('92'): d.text((292 + i * 440, 500), t, font=f, fill=c, anchor='mm', stroke_width=w, stroke_fill=c)
    b.save(os.path.join(IMG, 'boy_tee.png'))


def shade():
    """구운 그늘 그림에서 글씨 네모만 붉은 톤이 달라 튀는 걸 셔츠 그늘색에 맞춤. folk.py로 덕배를 다시 구웠으면 python tees.py shade 한 번"""
    p = os.path.join(os.path.dirname(IMG), '..', 'Assets', 'Art', 'deok', 'deok_S.jpg'); im = Image.open(p).convert('RGB'); W, H = im.size; box = (int(.490 * W), int(.878 * H), int(.611 * W), H); want = im.getpixel((int(.06 * W), int(.70 * H))); q = im.crop(box); L = list(q.getdata()); red = sorted(c for c in L if c[0] > 110 and c[2] < 60); base = red[len(red) // 2]
    def f(c):
        if sum(c) < 60: return c
        k = 1 - min(1, max(0, (c[1] - base[1]) / (170 - base[1]))); return tuple(min(255, max(0, int(v + (w - b) * k))) for v, w, b in zip(c, want, base))
    q.putdata([f(c) for c in L]); im.paste(q, box)
    if want[2] > 38:      # 그늘진 빨강이 자주색으로 보여서 파란 기를 뺌
        from PIL import ImageChops as X
        a, b, c = im.split(); m = X.multiply(X.multiply(a.point(lambda v: 255 * (v > 90)), b.point(lambda v: 255 * (v < 70))), c.point(lambda v: 255 * (v < 90))); im = Image.merge('RGB', (Image.composite(a.point(lambda v: min(255, int(v * 1.08))), a, m), b, Image.composite(c.point(lambda v: int(v * .66)), c, m)))
    im.save(p, quality=95); print(base, want)


def night():
    """거리응원 붉은 티(geo_ot.py)의 그늘이 밤에 자주색으로 보이는 걸 잡음. geo_ot를 다시 구웠으면 python tees.py night"""
    import glob; from PIL import ImageChops as X
    for p in glob.glob(os.path.join(os.path.dirname(IMG), '..', 'Assets', 'Art', '*_geo', '*_geo_S.jpg')):
        im = Image.open(p).convert('RGB'); a, b, c = im.split(); m = X.multiply(X.multiply(a.point(lambda v: 255 * (v > 80)), b.point(lambda v: 255 * (v < 78))), c.point(lambda v: 255 * (v < 100))); h = m.histogram()[255]
        lo = sum(i * n for i, n in enumerate(c.histogram(m))) / max(1, h)
        if lo < 36: print(os.path.basename(p), '벌써 잡음', round(lo)); continue
        Image.merge('RGB', (Image.composite(a.point(lambda v: min(255, int(v * 1.22))), a, m), b, Image.composite(c.point(lambda v: int(v * .50)), c, m))).save(p, quality=95); print(os.path.basename(p), round(lo), h)


if __name__ == '__main__': night() if 'night' in sys.argv else shade() if 'shade' in sys.argv else (deok(), boy())
