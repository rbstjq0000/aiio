# 공책 오목판. 줄공책에 연필로 세로줄을 그어 만든 판. python -X utf8 blender/omokji.py
import os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageFont
H = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(H, '..', 'Assets', 'Art', 'nori', 'omok'); os.makedirs(OUT, exist_ok=True); FONT = os.path.join(H, '..', 'Assets', 'Fonts', 'Gaegu-Bold.ttf'); FONT = FONT if os.path.exists(FONT) else 'C:/Windows/Fonts/malgunbd.ttf'
W, T, CELL, N = 1024, 1448, 70.33, 13      # 가로 18.2cm, 세로 25.7cm, 한 칸 1.25cm
R = random.Random(41); im = Image.new('RGB', (W, T), '#f7f2e4'); px = im.load()
n = Image.effect_noise((W // 2, T // 2), 26).resize((W, T), Image.BICUBIC); n2 = Image.effect_noise((W // 60, T // 60), 60).resize((W, T), Image.BICUBIC)
im = Image.merge('RGB', [Image.eval(Image.blend(n, n2, .5), lambda v, b=b: int(b + (v - 128) * .10)) for b in (247, 242, 228)])
d = ImageDraw.Draw(im); cx, cy = W / 2, T / 2 + 30; x0, y0 = cx - 6 * CELL, cy - 6 * CELL
k = -4
while y0 + k * CELL < T - 20:
    y = y0 + k * CELL
    if y > 110: d.line([(0, y), (W, y)], fill=(150, 186, 214), width=2)
    k += 1
d.line([(0, 108), (W, 108)], fill=(226, 142, 142), width=3); d.line([(0, 114), (W, 114)], fill=(226, 142, 142), width=2)
def pen(a, b, wide=3.2, dark=.62, wob=1.6):
    L = Image.new('L', (W, T), 0); q = ImageDraw.Draw(L); m = max(2, int(math.dist(a, b) / 9)); p = None; ph = R.random() * 9
    for i in range(m + 1):
        u = i / m; e = math.sin(u * 7 + ph) * wob + R.uniform(-.5, .5); c = (a[0] + (b[0] - a[0]) * u + (e if abs(b[1] - a[1]) > abs(b[0] - a[0]) else 0), a[1] + (b[1] - a[1]) * u + (0 if abs(b[1] - a[1]) > abs(b[0] - a[0]) else e))
        if p: q.line([p, c], fill=int(255 * dark * R.uniform(.72, 1)), width=round(wide * R.uniform(.8, 1.1)))
        p = c
    g = Image.effect_noise((W, T), 90); L = Image.composite(L, L.point(lambda v: int(v * .55)), g.point(lambda v: 255 if v > 110 else 0)).filter(ImageFilter.GaussianBlur(.5)); im.paste((74, 74, 84), (0, 0), L)
for i in range(N): x = x0 + i * CELL + R.uniform(-1.6, 1.6); pen((x + R.uniform(-1, 1), y0 - R.uniform(4, 13)), (x + R.uniform(-1.5, 1.5), y0 + 12 * CELL + R.uniform(3, 12)))
for j in (0, 12): pen((x0 - 9, y0 + j * CELL), (x0 + 12 * CELL + 8, y0 + j * CELL + 1), 3.4)
def word(s, x, y, size, c, rot=0):
    t = Image.new('L', (W, T), 0); ImageDraw.Draw(t).text((x, y), s, font=ImageFont.truetype(FONT, size), fill=205, anchor='lm'); im.paste(c, (0, 0), t.rotate(rot, center=(x, y), resample=Image.BICUBIC))
word('나', 86, 196, 66, (74, 74, 84), 3); word('덕배', 560, 194, 66, (196, 48, 48), -2)
# 구석 낙서. 전에 심심해서 그린 것
def curl(pts, c, w=4):
    L = Image.new('L', (W, T), 0); ImageDraw.Draw(L).line(pts, fill=170, width=w, joint='curve'); im.paste(c, (0, 0), L.filter(ImageFilter.GaussianBlur(.6)))
curl([(900 + math.cos(a / 9) * 34, 1392 + math.sin(a / 9) * 30) for a in range(58)], (74, 74, 84)); [curl([(900 + s * 12 - 2, 1382), (900 + s * 12 + 2, 1388)], (74, 74, 84), 7) for s in (-1, 1)]; curl([(884, 1402), (892, 1410), (904, 1411), (916, 1400)], (74, 74, 84)); curl([(60 + i * 13, 1396 + (i % 2) * 26 - 10) for i in range(11)], (196, 48, 48))
im.save(os.path.join(OUT, 'page.jpg'), quality=93); print(im.size)
