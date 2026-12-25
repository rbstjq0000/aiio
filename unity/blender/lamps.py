# 묵찌빠 기계 불판 그림, 달고나 겉, 모래. PIL로 그림. 돌리기: python -X utf8 blender/lamps.py
from PIL import Image, ImageStat, ImageChops, ImageDraw, ImageFont, ImageFilter
import math, random, os
O = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Art', 'nori'); os.makedirs(O, exist_ok=True); F = 'C:/Windows/Fonts/NanumGothicExtraBold.ttf'; F = F if os.path.exists(F) else 'C:/Windows/Fonts/malgunbd.ttf'
def save(im, n): im.resize((256, 256), Image.LANCZOS).save(os.path.join(O, n + '.png'))
def new(): im = Image.new('RGBA', (1024, 1024), (0, 0, 0, 0)); return im, ImageDraw.Draw(im)
INK = (60, 24, 20, 255); SKIN = (255, 226, 186, 255); SH = (240, 186, 140, 255)
def pill(d, a, b, r, c=SKIN, ink=20):
    for rr, col in ((r + ink, INK), (r, c)):
        d.line([a, b], fill=col, width=int(rr * 2)); [d.ellipse([p[0] - rr, p[1] - rr, p[0] + rr, p[1] + rr], fill=col) for p in (a, b)]
def hand(k):
    im, d = new(); bg = ((222, 62, 52, 255), (52, 112, 210, 255), (48, 156, 84, 255))[k]; d.ellipse([24, 24, 1000, 1000], fill=(255, 236, 170, 255)); d.ellipse([58, 58, 966, 966], fill=bg); pill(d, (512, 760), (512, 900), 92, (250, 250, 246, 255))
    if k == 2:
        for a, L in ((-34, 330), (-14, 400), (5, 410), (24, 360)): t = math.radians(a); pill(d, (512 + 260 * math.sin(t) * .8, 590 - 60), (512 + math.sin(t) * (L + 60), 610 - math.cos(t) * L), 50)
        pill(d, (420, 650), (246, 560), 50)
    if k == 1:
        pill(d, (450, 540), (360, 214), 54); pill(d, (560, 540), (668, 214), 54)
    d.rounded_rectangle([348 - 20, 480 - 20, 676 + 20, 776 + 20], 110, fill=INK); d.rounded_rectangle([348, 480, 676, 776], 96, fill=SKIN)
    if k == 2: d.rounded_rectangle([352, 470, 672, 700], 60, fill=SKIN)
    if k == 0:
        for i in range(4): pill(d, (376 + i * 90, 440), (376 + i * 90, 560), 46)
        pill(d, (400, 650), (560, 640), 48)
    if k == 1:
        for i in range(2): pill(d, (560 + i * 84, 560), (560 + i * 84, 640), 42)
        pill(d, (420, 660), (570, 640), 46)
    d.arc([380, 660, 640, 770], 20, 160, fill=SH, width=14); save(im, 'lamp%d' % k)
def word(k, s, c):
    im, d = new(); d.rounded_rectangle([20, 300, 1004, 724], 120, fill=(255, 244, 214, 255)); d.rounded_rectangle([52, 332, 972, 692], 96, fill=c); d.text((512, 505), s, font=ImageFont.truetype(F, 270), fill=(255, 250, 236, 255), anchor='mm'); save(im, 'lamp%d' % k)
def num(k, s, c):
    im, d = new(); d.ellipse([40, 40, 984, 984], fill=(255, 244, 214, 255)); d.ellipse([92, 92, 932, 932], fill=c); d.text((512, 505), s, font=ImageFont.truetype(F, 520 if len(s) == 1 else 430), fill=(255, 250, 236, 255), anchor='mm'); save(im, 'lamp%d' % k)
for i in range(3): hand(i)
for i, (s, c) in enumerate((('이겼다', (222, 62, 52, 255)), ('비겼다', (70, 130, 90, 255)), ('졌다', (70, 84, 130, 255)))): word(3 + i, s, c)
for i, (s, c) in enumerate((('1', (222, 140, 40, 255)), ('2', (60, 150, 90, 255)), ('4', (52, 112, 210, 255)), ('7', (150, 70, 180, 255)), ('20', (222, 50, 60, 255)))): num(6 + i, s, c)

R = random.Random(4)
def fbm(n, sizes, wrap=True):
    out = Image.new('L', (n, n), 128)
    for i, s in enumerate(sizes):
        t = Image.new('L', (s, s)); t.putdata([R.randrange(256) for _ in range(s * s)]); b = Image.new('L', (s * 3, s * 3)); [b.paste(t, (x * s, y * s)) for x in range(3) for y in range(3)]; b = b.resize((n * 3, n * 3), Image.BICUBIC).crop((n, n, n * 2, n * 2)); out = Image.blend(out, b, .5 if i == 0 else .34)
    return out
def ramp(g, stops):
    lut = []
    for ch in range(3):
        for v in range(256):
            t = v / 255; j = max(i for i in range(len(stops)) if stops[i][0] <= t); a = stops[j]; b = stops[min(j + 1, len(stops) - 1)]; u = 0 if b[0] == a[0] else (t - a[0]) / (b[0] - a[0]); lut.append(int(a[1][ch] + (b[1][ch] - a[1][ch]) * u))
    return Image.merge('RGB', (g, g, g)).point(lut)
g = fbm(1024, (6, 16, 46, 140)); c = ramp(g, [(0, (176, 108, 38)), (.35, (212, 142, 58)), (.55, (230, 168, 80)), (.75, (242, 192, 108)), (1, (246, 204, 124))]).convert('RGBA'); d = ImageDraw.Draw(c, 'RGBA')
for _ in range(900): x, y, r = R.randrange(1024), R.randrange(1024), R.choice((2, 2, 3, 3, 4, 6, 9)); d.ellipse([x - r, y - r, x + r, y + r], fill=(150, 88, 26, 80)); d.ellipse([x - r * .5, y - r * .7, x + r * .4, y + r * .1], fill=(255, 226, 160, 80))
for i in range(60): q = 512 - i; d.ellipse([512 - q, 512 - q, 512 + q, 512 + q], outline=(150, 84, 24, int(26 * (1 - i / 60))))
c.convert('RGB').save(os.path.join(O, 'candy.jpg'), quality=93)
g = fbm(512, (5, 14, 60, 256, 512)); c = ramp(g, [(0, (142, 108, 66)), (.35, (186, 150, 100)), (.55, (208, 176, 126)), (.8, (226, 200, 154)), (1, (240, 222, 184))]); d = ImageDraw.Draw(c)
for _ in range(1500): x, y = R.randrange(512), R.randrange(512); d.point((x, y), fill=R.choice(((112, 92, 70), (246, 236, 212), (150, 140, 128), (96, 74, 52))))
c.save(os.path.join(O, 'sand.jpg'), quality=94)
m = ImageStat.Stat(c.convert('L')).mean[0]; h = c.convert('L'); w = Image.new('L', (512, 512)); big = Image.new('L', (1536, 1536)); [big.paste(h, (x * 512, y * 512)) for x in range(3) for y in range(3)]; low = big.filter(ImageFilter.GaussianBlur(24)).crop((512, 512, 1024, 1024)); w = ImageChops.subtract(h, low, 1, 128).point(lambda v: max(0, min(255, int(128 + (v - 128) * 1.5)))); w.convert('RGB').save(os.path.join(O, 'sand_d.jpg'), quality=94)
