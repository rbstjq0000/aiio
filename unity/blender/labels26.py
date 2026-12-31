# 주머니 화면 그림. 청바지 뒷주머니 한 장(주황 실로 박음)이랑 천 쪼가리 이름표
# python -X utf8 labels26.py
import os, random, math
from PIL import Image, ImageDraw, ImageFilter, ImageChops
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Resources', 'Dogam')
R = random.Random(7)


def noise(w, h, k, blur, seed):
    r = random.Random(seed); i = Image.frombytes('L', (w // k, h // k), bytes(r.randrange(256) for _ in range((w // k) * (h // k))))
    return i.resize((w, h), Image.BICUBIC).filter(ImageFilter.GaussianBlur(blur))


def denim(w, h, base, seed=1):
    # 빗금으로 짠 천. 굵기가 조금씩 다른 세로 실에 비스듬한 올
    im = Image.new('RGB', (w, h)); px = im.load(); r = random.Random(seed); col = [r.gauss(0, 7) for _ in range(w)]; row = [r.gauss(0, 4) for _ in range(h)]
    big = noise(w, h, 60, 20, seed + 1).load(); fine = noise(w, h, 3, .6, seed + 2).load()
    for y in range(h):
        for x in range(w):
            t = (x + y * 2) % 7; v = (10 if t < 2 else -8 if t > 4 else 0) + col[x] + row[y] + (big[x, y] - 128) * .22 + (fine[x, y] - 128) * .10
            px[x, y] = tuple(max(0, min(255, int(c + v * k))) for c, k in zip(base, (.9, 1, 1.05)))
    return im


def pocket_mask(w, h, m):
    i = Image.new('L', (w * 2, h * 2), 0); d = ImageDraw.Draw(i); a = m * 2; W, H = w * 2, h * 2; r = 56
    p = [(a, a), (W - a, a), (W - a - 14, H * .90), (W * .5, H - a), (a + 14, H * .90)]
    d.polygon(p, fill=255); i = i.filter(ImageFilter.GaussianBlur(r / 2)).point(lambda v: 255 if v > 128 else 0); return i.resize((w, h), Image.LANCZOS)


def stitch(d, pts, n=19, gap=9, w=5):
    # 박음질. 한 땀마다 그늘 먼저, 실은 밝은 데랑 어두운 데
    seg = []; acc = 0
    for (x0, y0), (x1, y1) in zip(pts, pts[1:]):
        L = math.hypot(x1 - x0, y1 - y0); s = 0
        while s < L - 4:
            e = min(L, s + n + R.uniform(-1.5, 1.5)); f = lambda q: (x0 + (x1 - x0) * q / L + R.uniform(-.8, .8), y0 + (y1 - y0) * q / L + R.uniform(-.8, .8)); seg.append((f(s), f(e))); s = e + gap
    for a, b in seg: d.line([(a[0] + 1, a[1] + 3), (b[0] + 1, b[1] + 3)], fill=(20, 28, 50, 150), width=w + 2)
    for a, b in seg:
        d.line([a, b], fill=(206, 128, 46, 255), width=w); d.line([(a[0], a[1] - 1), (b[0], b[1] - 1)], fill=(240, 176, 88, 255), width=2)


def main():
    W, H = 820, 980; c = denim(W, H, (62, 88, 138)); m = pocket_mask(W, H, 16)
    # 가장자리 물 빠진 데랑 접힌 골
    inn = m.filter(ImageFilter.GaussianBlur(16)); edge = ImageChops.subtract(m, inn).point(lambda v: min(255, int(v * 1.5))); c = Image.composite(Image.blend(c, Image.new('RGB', (W, H), (176, 196, 226)), .55), c, edge)
    fade = noise(W, H, 200, 60, 9).point(lambda v: max(0, min(110, int((v - 110) * 1.6)))); c = Image.composite(Image.blend(c, Image.new('RGB', (W, H), (150, 176, 214)), .5), c, fade)
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0)); sh = Image.new('RGBA', (W, H), (0, 0, 0, 0)); sh.putalpha(m.filter(ImageFilter.GaussianBlur(9)).point(lambda v: int(v * .5))); im.alpha_composite(sh, (4, 7) if False else (0, 0)); q = c.convert('RGBA'); q.putalpha(m); im.alpha_composite(q)
    o = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(o); a = 36
    # 입구 단이랑 두 줄 박음질
    d.rectangle([22, 104, W - 22, 108], fill=(24, 36, 66, 120)); d.rectangle([22, 109, W - 22, 111], fill=(170, 192, 224, 90)); stitch(d, [(30, 92), (W - 30, 92)]); stitch(d, [(30, 122), (W - 30, 122)])
    for k in (0, 15): stitch(d, [(a + k, 24), (a + 13 + k, H * .888 - k * .3), (W / 2, H - 48 - k), (W - a - 13 - k, H * .888 - k * .3), (W - a - k, 24)])
    # 귀퉁이 징
    for x in (52, W - 52):
        d.ellipse([x - 15, 44, x + 15, 74], fill=(24, 30, 46, 150)); d.ellipse([x - 14, 41, x + 14, 69], fill=(168, 104, 52, 255)); d.ellipse([x - 10, 44, x + 9, 63], fill=(206, 146, 84, 255)); d.ellipse([x - 5, 49, x + 5, 60], fill=(140, 82, 40, 255)); d.ellipse([x - 7, 46, x - 2, 51], fill=(250, 214, 160, 255))
    o.putalpha(ImageChops.multiply(o.getchannel('A'), m)); im.alpha_composite(o); im.save(os.path.join(OUT, '주머니.png'))
    # 천 이름표. 베이지 면 테이프
    w, h = 220, 78; t = denim(w, h, (226, 212, 180), 5); t = Image.blend(t, Image.new('RGB', (w, h), (230, 218, 190)), .45); mk = Image.new('L', (w, h), 0); dm = ImageDraw.Draw(mk); dm.rectangle([6, 8, w - 7, h - 9], fill=255)
    for y in range(8, h - 9, 3): dm.line([(6 - R.randint(0, 4), y), (8, y)], fill=255); dm.line([(w - 9, y), (w - 7 + R.randint(0, 4), y)], fill=255)
    q = t.convert('RGBA'); q.putalpha(mk); im = Image.new('RGBA', (w, h), (0, 0, 0, 0)); s = Image.new('RGBA', (w, h), (10, 16, 34, 0)); s.putalpha(mk.filter(ImageFilter.GaussianBlur(3)).point(lambda v: int(v * .55))); im.alpha_composite(s); im.alpha_composite(q)
    o = Image.new('RGBA', (w, h), (0, 0, 0, 0)); d = ImageDraw.Draw(o)
    for x in (16, w - 17): stitch(d, [(x, 14), (x, h - 14)], 9, 5, 3)
    im.alpha_composite(o); im.save(os.path.join(OUT, '천표.png')); print('ok')


main()
