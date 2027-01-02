# 뽑기 2등 변신 로봇 스티커(robo.png). 이름이랑 표는 지은 것. 바탕은 비워 두고 robo.py가 플라스틱 위에 얹음
# python -X utf8 labels30.py   크게 보기는 PV=폴더
import os, math
from PIL import Image, ImageDraw, ImageFont
H_ = os.path.dirname(os.path.abspath(__file__)); OUT = os.path.join(H_, 'img', 'robo.png'); K = 3
def F(s): f = ImageFont.truetype('C:/Windows/Fonts/NotoSansKR-VF.ttf', int(s * K)); f.set_variation_by_axes([900]); return f      # OFL
W, Y, B, RD, SV, GD = (245, 246, 244), (255, 204, 20), (16, 20, 44), (214, 24, 30), (196, 200, 206), (226, 164, 30)
im = Image.new('RGBA', (1024 * K, 1024 * K), (0, 0, 0, 0))
def lay(w, h): i = Image.new('RGBA', (int(w * K), int(h * K)), (0, 0, 0, 0)); return i, ImageDraw.Draw(i)
def P(l): return [(x * K, y * K) for x, y in l]
def put(i, x, y): im.alpha_composite(i, (int(x * K), int(y * K)))
def text(i, s, size, xy, fill, line=None, lw=0, shear=.0, rot=0):
    f = F(size); w = int(size * K * (len(s) + 1.5)); t = Image.new('RGBA', (w, int(size * K * 2)), (0, 0, 0, 0)); d = ImageDraw.Draw(t); c = (w / 2, size * K)
    if line: d.text(c, s, font=f, fill=line, anchor='mm', stroke_width=int(lw * K), stroke_fill=line)
    d.text(c, s, font=f, fill=fill, anchor='mm'); t = t.transform(t.size, Image.AFFINE, (1, shear, -shear * c[1], 0, 1, 0), Image.BICUBIC)
    if rot: t = t.rotate(rot, expand=True, resample=Image.BICUBIC)
    o = Image.new('RGBA', i.size, (0, 0, 0, 0)); o.paste(t, (int(xy[0] * K - t.width / 2), int(xy[1] * K - t.height / 2))); i.alpha_composite(o)


# 옆구리. 왼쪽이 차 앞. 20.6x3.1센티, 48칸이 1센티. 앞바퀴 가운데 x 202, 뒷바퀴 797
def side(m=False):
    i, d = lay(990, 150); X = (lambda x: 990 - x) if m else (lambda x: x); p = lambda l: P([(X(x), y) for x, y in l])
    d.polygon(p([(300, 92), (560, 92), (530, 62), (715, 62), (690, 84), (980, 30), (990, 30), (990, 78), (740, 112), (760, 92), (600, 92), (632, 126), (300, 126)]), fill=B)
    d.polygon(p([(304, 96), (572, 96), (540, 66), (704, 66), (676, 90), (990, 35), (990, 72), (726, 108), (750, 88), (592, 88), (624, 122), (304, 122)]), fill=W)
    d.polygon(p([(304, 113), (614, 113), (624, 122), (304, 122)]), fill=RD); d.polygon(p([(724, 100), (990, 61), (990, 72), (722, 109)]), fill=RD)
    text(i, '07', 40, (X(392), 104), B, None, 0, .2); text(i, '번개대장', 24, (X(487), 103), RD, None, 0, .2); return i


# 가슴(차 앞 뚜껑). 7.2x7.6센티, 60칸이 1센티. 위가 차 앞이자 로봇 머리 쪽
def hood():
    i, d = lay(432, 456); c = 216
    for s in (-1, 1):
        q = lambda l: P([(c + s * x, y) for x, y in l])
        d.polygon(q([(34, 456), (34, 300), (92, 210), (92, 128), (204, 128), (204, 150), (124, 150), (124, 222), (66, 314), (66, 456)]), fill=B); d.polygon(q([(38, 456), (38, 302), (96, 212), (96, 132), (200, 132), (200, 146), (120, 146), (120, 220), (62, 312), (62, 456)]), fill=W); d.polygon(q([(70, 456), (70, 316), (128, 226), (128, 152), (200, 152), (200, 158), (134, 158), (134, 228), (76, 318), (76, 456)]), fill=RD)
        [d.polygon(q([(150, 330 + k * 24), (196, 306 + k * 24), (196, 318 + k * 24), (150, 342 + k * 24)]), fill=B) for k in range(4)]
    return i


def emblem():      # 방패에 번개
    i, d = lay(150, 150); sh = lambda k: [(75 + (x - 75) * k, 74 + (y - 74) * k) for x, y in ((12, 22), (56, 22), (75, 6), (94, 22), (138, 22), (128, 92), (75, 144), (22, 92))]
    d.polygon(P(sh(1)), fill=B); d.polygon(P(sh(.93)), fill=Y); d.polygon(P(sh(.78)), fill=RD); d.polygon(P([(88, 22), (48, 82), (70, 82), (58, 128), (106, 62), (82, 62), (98, 22)]), fill=B); d.polygon(P([(86, 27), (54, 78), (75, 78), (65, 115), (100, 66), (77, 66), (92, 27)]), fill=Y); return i


# 정강이(차 밑). 5.1x8센티, 45칸이 1센티. 위가 무릎
def shin(m=False):
    i, d = lay(232, 360); d.polygon(P([(70, 120), (162, 120), (150, 200), (82, 200)]), fill=(0, 0, 0, 0))
    d.polygon(P([(60, 150), (100, 150), (88, 262), (66, 262)]), fill=RD); d.polygon(P([(172, 150), (132, 150), (144, 262), (166, 262)]), fill=RD); [d.rectangle(P([(108, 158 + k * 16), (124, 166 + k * 16)]), fill=B) for k in range(6)]
    text(i, '07', 30, (116, 290), B, None, 0, .1); return i


def roof():
    i, d = lay(300, 200); d.polygon(P([(20, 0), (110, 0), (110, 200), (20, 200)]), fill=W); d.polygon(P([(190, 0), (280, 0), (280, 200), (190, 200)]), fill=W); d.rectangle(P([(114, 0), (122, 200)]), fill=RD); d.rectangle(P([(178, 0), (186, 200)]), fill=RD); return i


def wing():
    i, d = lay(620, 100); d.rectangle(P([(0, 0), (620, 100)]), fill=W); d.polygon(P([(0, 0), (150, 0), (110, 100), (0, 100)]), fill=B); d.polygon(P([(620, 0), (510, 0), (470, 100), (620, 100)]), fill=B); d.polygon(P([(158, 0), (176, 0), (136, 100), (118, 100)]), fill=RD); d.polygon(P([(502, 0), (484, 0), (444, 100), (462, 100)]), fill=RD)
    text(i, '번개대장', 62, (312, 48), B, None, 0, .2); text(i, '07', 54, (62, 48), Y, None, 0, .15); return i


def belly():      # 배. 위가 가슴 쪽
    i, d = lay(300, 154); d.polygon(P([(112, 104), (188, 104), (176, 148), (124, 148)]), fill=B); d.polygon(P([(118, 108), (182, 108), (172, 144), (128, 144)]), fill=Y); d.polygon(P([(160, 110), (138, 128), (150, 128), (142, 142), (164, 124), (152, 124)]), fill=RD); return i


if __name__ == '__main__':
    put(side(), 0, 0); put(side(True), 0, 152); put(hood(), 0, 310); put(shin(), 440, 310); put(shin(True), 680, 310); put(emblem(), 870, 690); put(roof(), 0, 780); put(wing(), 400, 900); put(belly(), 560, 730)
    o = im.resize((1024, 1024), Image.LANCZOS); o.save(OUT)
    if os.environ.get('PV'): b = Image.new('RGBA', o.size, (30, 74, 190, 255)); b.alpha_composite(o); b.convert('RGB').save(os.path.join(os.environ['PV'], 'robo_st.jpg'))
