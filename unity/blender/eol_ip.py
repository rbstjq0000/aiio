# 얼음 속에서 내다볼 때 화면을 덮는 그림 넷. eol0 가장자리 서리, eol1~3 금이 점점 번짐
# 돌리기: python -X utf8 eol_ip.py [내보낼 자리]
from PIL import Image, ImageDraw, ImageFilter, ImageChops
import math, random, os, sys
W, H = 1280, 720; O = sys.argv[1] if len(sys.argv) > 1 else os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Resources', 'Baeu'); os.makedirs(O, exist_ok=True)
r = random.Random(7)

def frost():
    # 가장자리일수록 뿌옇고, 안쪽으로 깃털처럼 뻗은 결정
    m = Image.new('L', (W, H), 0); p = m.load(); q = Image.effect_noise((W // 6, H // 6), 70).resize((W, H), Image.BICUBIC).filter(ImageFilter.GaussianBlur(5)).load()
    for y in range(H):
        for x in range(W):
            u = (x - W / 2) / (W / 2); v = (y - H / 2) / (H / 2); d = max(abs(u) ** 2.2, abs(v) ** 2.0) * .7 + (u * u + v * v) * .28; a = (d - .50 + (q[x, y] - 128) / 620) * 2.1; p[x, y] = int(255 * max(0, min(.80, a)))
    f = Image.new('L', (W, H), 0); d = ImageDraw.Draw(f)
    def feather(x, y, a, n, w, dep=0):
        for i in range(int(n / 7)):
            b = a + r.uniform(-.10, .10); x2 = x + math.cos(b) * 7; y2 = y + math.sin(b) * 7; k = 1 - i * 7 / n; d.line([(x, y), (x2, y2)], fill=int(210 * k + 30), width=max(1, int(w * k)))
            if dep < 2 and i % 3 == 1:
                for s in (-1, 1): feather(x2, y2, a + s * r.uniform(.75, 1.0), n * .34 * k + 8, w * .6, dep + 1)
            x, y = x2, y2
    for i in range(74):
        t = r.random(); e = r.randrange(4); x, y = ((t * W, -4), (t * W, H + 4), (-4, t * H), (W + 4, t * H))[e]; a = math.atan2(H / 2 - y, W / 2 - x) + r.uniform(-.6, .6); feather(x, y, a, r.uniform(70, 210), 3)
    f = f.filter(ImageFilter.GaussianBlur(.7)); a = ImageChops.lighter(m, ImageChops.multiply(f, m.point(lambda v: min(255, v * 2 + 90))))
    im = Image.new('RGBA', (W, H), (224, 242, 252, 0)); im.putalpha(a); s = Image.new('RGBA', (W, H), (0, 0, 0, 0)); g = ImageDraw.Draw(s)      # 얼음 결이 비스듬히 비침
    for i in range(7): x = r.uniform(-.1, 1) * W; w = r.uniform(14, 90); g.polygon([(x, 0), (x + w, 0), (x + w - 260, H), (x - 260, H)], fill=(235, 248, 255, r.randrange(8, 22)))
    s = s.filter(ImageFilter.GaussianBlur(9)); s.alpha_composite(im); return s

def crack(n, seed, cx, cy, reach):
    q = random.Random(seed); im = Image.new('RGBA', (W, H), (0, 0, 0, 0)); d = ImageDraw.Draw(im); L = []
    def go(x, y, a, left, w, dep=0):
        pts = [(x, y)]
        while left > 0:
            s = q.uniform(18, 52); a += q.uniform(-.34, .34); x += math.cos(a) * s; y += math.sin(a) * s; left -= s; pts.append((x, y))
            if dep < 2 and q.random() < .34: go(x, y, a + q.choice((-1, 1)) * q.uniform(.5, 1.1), left * q.uniform(.3, .6), w * .6, dep + 1)
        L.append((pts, w))
    for i in range(n): go(cx, cy, i * 6.283 / n + q.uniform(-.25, .25), reach * q.uniform(.6, 1.1), q.uniform(3, 5))
    for k in range(2, 2 + n // 4):      # 둥글게 도는 금
        rr = reach * .11 * k * q.uniform(.8, 1.2); a0 = q.uniform(0, 6); pts = [(cx + rr * math.cos(a0 + t * .2) * q.uniform(.94, 1.06), cy + rr * math.sin(a0 + t * .2) * q.uniform(.94, 1.06)) for t in range(q.randrange(6, 15))]; L.append((pts, 2))
    for pts, w in L: d.line([(x + 2, y + 2) for x, y in pts], fill=(60, 96, 124, 120), width=int(w + 2), joint='curve')
    for pts, w in L: d.line(pts, fill=(250, 254, 255, 235), width=max(1, int(w)), joint='curve')
    g = im.filter(ImageFilter.GaussianBlur(5)); g.alpha_composite(im); return g

frost().save(os.path.join(O, 'eol0.png')); a = crack(6, 3, 700, 330, 260); a.save(os.path.join(O, 'eol1.png')); b = crack(9, 5, 700, 330, 560); b.alpha_composite(a); b.save(os.path.join(O, 'eol2.png')); c = crack(15, 9, 700, 330, 980); c.alpha_composite(b); c.save(os.path.join(O, 'eol3.png')); print('얼음 그림 넷')
