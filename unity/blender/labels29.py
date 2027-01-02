# 뽑기 1등 무선 조종차 스티커랑 조종기 글씨(rc.png). 이름은 지은 것. 바탕은 비워 두고 rc.py가 차 빛깔 위에 얹음
# python -X utf8 labels29.py
import os, math, random
from PIL import Image, ImageDraw, ImageFont, ImageFilter
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'img', 'rc.png'); K = 2
def F(s): f = ImageFont.truetype('C:/Windows/Fonts/NotoSansKR-VF.ttf', int(s * K)); f.set_variation_by_axes([900]); return f      # OFL
im = Image.new('RGBA', (2048 * K, 2048 * K), (0, 0, 0, 0)); R = random.Random(29)
W, Y, O, B, RD, SV = (246, 244, 236), (255, 206, 22), (250, 120, 20), (22, 20, 24), (206, 22, 24), (188, 191, 196)


def lay(w, h): i = Image.new('RGBA', (int(w * K), int(h * K)), (0, 0, 0, 0)); return i, ImageDraw.Draw(i)
def P(l): return [(x * K, y * K) for x, y in l]
def put(i, x, y): im.alpha_composite(i, (int(x * K), int(y * K)))
def text(i, s, size, xy, fill, line=None, lw=0, shear=.0, anchor='mm', line2=None, lw2=0, squeeze=1):
    """기울인 굵은 글씨. 둘레 두 겹까지"""
    f = F(size); t = Image.new('RGBA', (i.width, int(size * K * 2)), (0, 0, 0, 0)); d = ImageDraw.Draw(t); c = (t.width / 2, t.height / 2)
    if line2: d.text(c, s, font=f, fill=line2, anchor='mm', stroke_width=int((lw + lw2) * K), stroke_fill=line2)
    if line: d.text(c, s, font=f, fill=line, anchor='mm', stroke_width=int(lw * K), stroke_fill=line)
    d.text(c, s, font=f, fill=fill, anchor='mm')
    t = t.transform(t.size, Image.AFFINE, (1 / squeeze, shear / squeeze, c[0] - c[0] / squeeze - shear / squeeze * c[1], 0, 1, 0), Image.BICUBIC); i.alpha_composite(t, (max(0, 0), 0)) if False else i.paste(Image.alpha_composite(Image.new('RGBA', i.size, (0, 0, 0, 0)), _at(t, i.size, xy)), (0, 0), _at(t, i.size, xy))


def _at(t, size, xy): o = Image.new('RGBA', size, (0, 0, 0, 0)); o.paste(t, (int(xy[0] * K - t.width / 2), int(xy[1] * K - t.height / 2))); return o
def bolt(d, x0, x1, y, h, c, teeth, amp, ph=0):
    """뒤로 갈수록 갈라지는 번개 띠. 앞(x0)은 뾰족"""
    up, dn = [], []
    for i in range(teeth * 2 + 1):
        u = i / (teeth * 2); x = x0 + (x1 - x0) * u; w = h * (u ** .7) * .5; z = (amp if i % 2 else -amp) * (.3 + u); up.append((x + (18 if i % 2 else 0), y - w + z)); dn.append((x + (0 if i % 2 else 18), y + w + z * .7))
    d.polygon(P(up + dn[::-1]), fill=c)


# 옆구리. 왼쪽이 앞. 315x78밀리
def side(m=False):
    i, d = lay(1400, 350); bolt(d, 20, 1420, 205, 250, B, 5, 20); bolt(d, 60, 1420, 205, 205, Y, 5, 19); bolt(d, 200, 1420, 207, 120, W, 5, 17)
    if m: i = i.transpose(Image.FLIP_LEFT_RIGHT); d = ImageDraw.Draw(i)      # 오른쪽 옆구리. 번개만 뒤집고 글씨는 바로
    X = (lambda x: 1400 - x) if m else (lambda x: x); s = X(725); d.polygon(P([(s - 105, 60), (s + 135, 60), (s + 105, 306), (s - 135, 306)]), fill=B); d.polygon(P([(s - 93, 70), (s + 123, 70), (s + 95, 296), (s - 121, 296)]), fill=W)
    text(i, '27', 178, (s + 2, 183), RD, B, 5, .18); text(i, '질풍', 130, (X(1085), 196), RD, W, 7, .22, line2=B, lw2=6)
    text(i, 'TURBO', 44, (X(1095), 300), B, W, 4, .22); text(i, '27MHz', 34, (X(480), 285), B, W, 4, .2); d.rounded_rectangle(P([(X(400) - 70, 118), (X(400) + 70, 168)]), 8 * K, fill=B); text(i, '무적', 36, (X(400), 143), Y, None, 0, .1); return i


# 코 위. 아래가 앞. 127x62밀리를 세워서
def hood():
    i, d = lay(440, 760)
    for k, (c, w) in enumerate(((B, 92), (Y, 74), (W, 40))): d.polygon(P([(220, 745 - k * 30), (220 - 190 + k * 16, 40), (220 - 190 + k * 16 + w, 40), (220, 560 - k * 24), (220 + 190 - k * 16 - w, 40), (220 + 190 - k * 16, 40)]), fill=c)
    d.ellipse(P([(120, 130), (320, 330)]), fill=B); d.ellipse(P([(128, 138), (312, 322)]), fill=W); text(i, '27', 128, (220, 232), RD, B, 4, .12); text(i, '질풍', 50, (220, 70), W, B, 5, .1); return i


def roof():
    i, d = lay(360, 360); d.rounded_rectangle(P([(6, 6), (354, 354)]), 30 * K, fill=W); d.rounded_rectangle(P([(20, 20), (340, 340)]), 22 * K, outline=B, width=7 * K); text(i, '27', 220, (180, 186), RD, B, 7, .14); return i


# 뒷날개 위. 180x62밀리. 아래가 뒤
def wing():
    i, d = lay(1400, 480); d.rectangle(P([(0, 0), (1400, 480)]), fill=(*Y,)); d.polygon(P([(0, 0), (330, 0), (150, 480), (0, 480)]), fill=B); d.polygon(P([(1400, 0), (1250, 0), (1070, 480), (1400, 480)]), fill=B); d.polygon(P([(350, 0), (386, 0), (206, 480), (170, 480)]), fill=RD); d.polygon(P([(1230, 0), (1194, 0), (1014, 480), (1050, 480)]), fill=RD)
    text(i, '질풍', 300, (620, 236), RD, W, 12, .2, line2=B, lw2=10); text(i, '터보', 120, (965, 330), B, W, 7, .2); text(i, '27', 110, (110, 240), Y, None, 0, .15); text(i, '27', 110, (1290, 240), Y, None, 0, .15); return i


# 조종기 앞판. 165x127밀리
def face():
    w, h = 1100, 846; i, d = lay(w, h); d.rectangle(P([(0, 0), (w, h)]), fill=SV)
    for y in range(0, h * K, 2): v = R.randint(-7, 7); d.line([(0, y), (w * K, y)], fill=(SV[0] + v, SV[1] + v, SV[2] + v), width=2)      # 줄무늬 결
    d.rectangle(P([(0, 0), (w, 150)]), fill=B); text(i, '질풍', 92, (190, 76), RD, W, 6, .2); text(i, '무선 조종', 54, (480, 78), W, None, 0, .12); text(i, '27MHz', 50, (930, 78), Y, None, 0, .12); d.rectangle(P([(0, 150), (w, 160)]), fill=RD); d.rectangle(P([(0, 168), (w, 174)]), fill=Y)
    for cx in (230, 870): d.rounded_rectangle(P([(cx - 158, 258), (cx + 158, 574)]), 20 * K, fill=B); d.rounded_rectangle(P([(cx - 146, 270), (cx + 146, 562)]), 14 * K, outline=(120, 122, 128), width=4 * K)
    for s, x, y in (('앞으로', 230, 222), ('뒤로', 230, 612), ('왼쪽', 790, 612), ('오른쪽', 950, 612)): text(i, s, 44, (x, y), B)
    for x, y, a in ((330, 222, 0), (320, 612, 2), (712, 612, 3), (1050, 612, 1)):
        q = [(0, -18), (16, 12), (-16, 12)]; q = [(x + u * math.cos(a * math.pi / 2) - v * math.sin(a * math.pi / 2), y + u * math.sin(a * math.pi / 2) + v * math.cos(a * math.pi / 2)) for u, v in q]; d.polygon(P(q), fill=RD)
    text(i, '전원', 36, (550, 420), B); text(i, '끔', 30, (478, 560), B); text(i, '켬', 30, (622, 560), B); d.rectangle(P([(40, 690), (1060, 700)]), fill=B); text(i, '안테나는 끝까지 뽑아서 쓸 것', 40, (400, 750), B); text(i, 'TURBO', 58, (910, 752), RD, W, 4, .2); return i


def belly():
    i, d = lay(520, 270); d.rectangle(P([(0, 0), (520, 270)]), fill=(214, 212, 204)); d.rectangle(P([(8, 8), (512, 262)]), outline=B, width=3 * K); text(i, '무선 조종 자동차 「질풍」', 32, (260, 42), B); d.line(P([(24, 68), (496, 68)]), fill=B, width=2 * K)
    for k, s in enumerate(('주파수 27MHz', '차 건전지 AA 8개', '조종기 9V 1개', '물에 넣지 말 것')): text(i, s, 27, (260, 96 + k * 40), B)
    return i


def lip():
    i, d = lay(920, 110); d.rectangle(P([(0, 0), (920, 110)]), fill=Y); d.polygon(P([(0, 0), (190, 0), (150, 110), (0, 110)]), fill=B); d.polygon(P([(920, 0), (770, 0), (730, 110), (920, 110)]), fill=B); text(i, '질풍 터보', 78, (455, 54), RD, W, 6, .2, line2=B, lw2=4); text(i, '27', 74, (82, 54), Y, None, 0, .14); text(i, '27', 74, (842, 54), Y, None, 0, .14); return i


def pod(): i, d = lay(520, 120); d.rectangle(P([(0, 0), (520, 120)]), fill=B); text(i, '번개 모터', 66, (260, 62), Y, None, 0, .16); return i


for f, x, y in ((side, 0, 0), (hood, 1420, 0), (roof, 1420, 780), (wing, 0, 370), (face, 0, 870), (belly, 1120, 1160), (pod, 1120, 1450), (lip, 1120, 1600)): put(f(), x, y)
put(side(True).resize((1400 * K, 310 * K), Image.LANCZOS), 0, 1730)
im = im.resize((2048, 2048), Image.LANCZOS); im.save(OUT); im2 = Image.new('RGB', im.size, (190, 24, 22)); im2.paste(im, (0, 0), im); im2.resize((1024, 1024)).save(os.environ.get('PV', '.') + '/rc_lab.jpg') if os.environ.get('PV') else None; print(OUT)
