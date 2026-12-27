# 거리응원 차림 그림: 코 보호 마스크, 두건, 빨간 장갑 바탕. python -X utf8 labels22.py
import os, math, random
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageChops
H = os.path.dirname(os.path.abspath(__file__)); I = os.path.join(H, 'img')
src = open(os.path.join(H, 'labels21.py'), encoding='utf-8').read(); exec(src[src.index('BF'):src.index('def T(')] if False else ''); K = 3
def font(z): 
    for p in (os.path.join(H, 'fonts', 'BlackHanSans-Regular.ttf'), 'C:/Windows/Fonts/malgunbd.ttf'):
        if os.path.exists(p): return ImageFont.truetype(p, z)

# 마스크. 얼굴 그림이랑 같은 자리(0~1). 이마 아래부터 콧등, 광대까지 덮고 눈만 뚫림
def mask(n, c, dark, hi):
    S = 512 * K; a = Image.new('L', (S, S), 0); d = ImageDraw.Draw(a); P = lambda u, v: (u * S, (1 - v) * S); half = [(.50, .655), (.60, .668), (.72, .660), (.83, .620), (.93, .560), (.99, .515), (.99, .455), (.93, .430), (.86, .385), (.78, .345), (.69, .335), (.62, .345), (.57, .330), (.535, .305), (.50, .298)]
    pts = half + [(1 - u, v) for u, v in reversed(half[1:-1])]
    def smooth(p, it=4):
        for _ in range(it): q = []; [q.extend([(.75 * p[i][0] + .25 * p[(i + 1) % len(p)][0], .75 * p[i][1] + .25 * p[(i + 1) % len(p)][1]), (.25 * p[i][0] + .75 * p[(i + 1) % len(p)][0], .25 * p[i][1] + .75 * p[(i + 1) % len(p)][1])]) for i in range(len(p))]; p = q
        return p
    d.polygon([P(*q) for q in smooth(pts)], fill=255)
    for s in (-1, 1):
        e = [(.5 + s * (.20 + .098 * math.cos(t) * (1.0 if math.cos(t) * s < 0 or 1 else 1)), .468 + .078 * math.sin(t) + .012 * math.cos(t) * s * s) for t in [k / 40 * 2 * math.pi for k in range(40)]]; d.polygon([P(*q) for q in e], fill=0)
    im = Image.new('RGB', (S, S), c); g = Image.new('L', (S, S), 0); gd = ImageDraw.Draw(g); gd.ellipse([*P(.40, .63), *P(.60, .52)], fill=90); gd.polygon([P(.487, .56), P(.513, .56), P(.523, .33), P(.477, .33)], fill=150); [gd.ellipse([*P(.5 + s * .33 - .07, .43), *P(.5 + s * .33 + .07, .39)], fill=80) for s in (-1, 1)]; g = g.filter(ImageFilter.GaussianBlur(9 * K)); im = Image.composite(Image.new('RGB', (S, S), hi), im, g)
    inn = a.filter(ImageFilter.MinFilter(9)).filter(ImageFilter.MinFilter(9)); rim = ImageChops.subtract(a, inn).filter(ImageFilter.GaussianBlur(2)); im = Image.composite(Image.new('RGB', (S, S), dark), im, rim); x = ImageDraw.Draw(im)
    for s in (-1, 1): [x.ellipse([*P(.5 + s * .455 - .011, y + .011), *P(.5 + s * .455 + .011, y - .011)], fill=dark) for y in (.505,)]
    wide = a.filter(ImageFilter.MaxFilter(9)); im = Image.composite(im, Image.new('RGB', (S, S), dark), a); im.putalpha(a); d = ImageDraw.Draw(im); d.rectangle((0, 0, 40 * K, 40 * K), fill=(28, 26, 30, 255)); im.resize((1024, 1024), Image.LANCZOS).save(os.path.join(I, n))
mask('geo_mask.png', '#23242a', '#0e0e12', '#5a5e6a'); mask('geo_mask1.png', '#b81f28', '#5c0c14', '#e8606a'); mask('geo_mask2.png', '#e9dfc8', '#8a7c60', '#fffaf0')

# 두건. 가로 한 바퀴, 세로는 이마 끝에서 정수리. 이마 가운데가 x .5
def dugeon(n, k):
    W, h = 1536, 384; im = Image.new('RGB', (W * 2, h * 2), '#cf1f2a'); d = ImageDraw.Draw(im); r = random.Random(4); w = '#f7efe4'
    for j in range(5):
        for i in range(34): x = (i + (j % 2) * .5) * W * 2 / 34; y = 40 + j * 72; d.ellipse((x - 7, y - 7, x + 7, y + 7), outline=w, width=3); [d.ellipse((x + 17 * math.cos(q * 1.5708) - 3, y + 17 * math.sin(q * 1.5708) - 3, x + 17 * math.cos(q * 1.5708) + 3, y + 17 * math.sin(q * 1.5708) + 3), fill=w) for q in range(4)]
    d.rectangle((W - 420, h * 2 - 330, W + 420, h * 2 - 30), fill='#cf1f2a'); d.text((W, h * 2 - 178), '이겨라', font=font(230), fill=w, anchor='mm'); [d.line([(0, y), (W * 2, y)], fill=w, width=5) for y in (h * 2 - 18, h * 2 - 28)]
    im = im.resize((W, h), Image.LANCZOS); im = Image.composite(im, Image.eval(im, lambda v: int(v * .92)), Image.effect_noise((W, h), 60).point(lambda v: 255 if v > 118 else 150)); im = im if not k else im.point([int(v * .54) for v in range(256)] + [int(v * .48) for v in range(256)] + [int(v * .64) for v in range(256)]); im.save(os.path.join(I, n))
dugeon('geo_dugeon.png', 0); dugeon('geo_dugeon_s.png', 1); print('차림 그림 끝')
