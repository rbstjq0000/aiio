# 뽑기 3~5등 스티커(deul.png): 펌프 물총 「물벼락」, 번쩍 칼 「불꽃용사」, 스티로폼 비행기 「갈매기 7호」. 이름이랑 표는 다 지은 것
# python -X utf8 labels31.py   크게 보기는 PV=폴더
import os, math, random
from PIL import Image, ImageDraw
import labels30 as L
from labels30 import lay, P, text, K, Y, W, B, RD
OUT = os.path.join(L.H_, 'img', 'deul.png'); im = Image.new('RGBA', (1024 * K, 1024 * K), (0, 0, 0, 0)); BL, SK, SV, OR = (22, 66, 180), (70, 176, 236), (202, 207, 214), (244, 96, 24)
def put(i, x, y): im.alpha_composite(i, (int(x * K), int(y * K)))


def mul():      # 물총 옆구리. 은빛 바탕에 물 튀는 그림. 오른쪽이 총 앞
    i, d = lay(640, 150); d.polygon(P([(12, 30), (560, 8), (634, 75), (560, 142), (12, 128), (34, 78)]), fill=B); d.polygon(P([(22, 36), (556, 15), (622, 75), (556, 135), (22, 121), (43, 78)]), fill=SV)
    pts = [(500 + math.cos(a) * 112 * q, 76 + math.sin(a) * 50 * q) for a in [k / 180 * math.tau for k in range(180)] for q in [.80 + .13 * math.sin(7 * a + .6) + .07 * math.sin(11 * a + 2)]]
    d.polygon(P(pts), fill=BL); d.polygon(P([(500 + (x - 500) * .8, 76 + (y - 76) * .78) for x, y in pts]), fill=SK); [d.ellipse(P([(x - s, y - s), (x + s, y + s)]), fill=SK, outline=BL, width=3 * K) for x, y, s in ((366, 36, 9), (392, 112, 7), (338, 104, 5), (590, 44, 6), (348, 52, 4))]
    text(i, '물벼락', 92, (196, 74), W, BL, 9, .18); text(i, '2000', 40, (500, 76), W, BL, 5, .15); return i
def jui():      # 물통에 붙은 작은 딱지
    i, d = lay(230, 86); d.rounded_rectangle(P([(2, 2), (228, 84)]), 8 * K, fill=Y, outline=B, width=3 * K); text(i, '물만 넣을 것', 27, (115, 26), B); text(i, '눈에 쏘지 말 것', 21, (115, 60), RD); return i
def yongsa():      # 칼 손잡이
    i, d = lay(330, 74); d.polygon(P([(0, 12), (300, 4), (328, 37), (300, 70), (0, 62)]), fill=B); d.polygon(P([(6, 17), (297, 9), (319, 37), (297, 65), (6, 57)]), fill=Y); text(i, '불꽃용사', 44, (150, 36), RD, None, 0, .15); return i
def bul():      # 칼 날개 가운데 불꽃
    i, d = lay(120, 120); d.ellipse(P([(2, 2), (118, 118)]), fill=B); d.ellipse(P([(8, 8), (112, 112)]), fill=(150, 20, 24)); d.polygon(P([(60, 14), (76, 40), (88, 32), (92, 66), (80, 92), (60, 102), (40, 92), (28, 66), (36, 44), (46, 52)]), fill=OR); d.polygon(P([(60, 46), (70, 64), (76, 62), (74, 84), (60, 94), (46, 84), (44, 66), (52, 70)]), fill=Y); return i
# 비행기는 옆에서 본 것 한 장, 위에서 본 날개 한 장을 통째로 입힘(gal.png). 30칸이 1센티
# 옆: 왼쪽 끝이 Z -40, 오른쪽 끝이 28. 아래가 Y -3, 위가 15
def yeop(m=False):
    i, d = lay(2040, 540); Xz = (lambda z: 2040 - (z + 40) * 30) if m else (lambda z: (z + 40) * 30); Yy = lambda y: 540 - (y + 3) * 30; p = lambda l: P([(Xz(z), Yy(y)) for z, y in l])
    d.polygon(p([(1.2, 3.0), (2.2, 3.9), (4.5, 4.75), (8.5, 5.15), (12.6, 4.35), (15.4, 3.1)]), fill=BL); d.polygon(p([(2.6, 3.3), (3.1, 3.9), (4.8, 4.45), (6.6, 4.75), (6.6, 3.3)]), fill=(150, 206, 240)); d.polygon(p([(7.1, 3.3), (7.1, 4.8), (8.5, 4.85), (12.3, 4.05), (13.9, 3.3)]), fill=(120, 186, 232)); d.polygon(p([(8.0, 3.4), (8.9, 4.8), (9.7, 4.75), (8.8, 3.4)]), fill=(214, 236, 248))
    for z0, z1, y0, y1, c in ((-38, 22, -.55, -.15, RD), (-38, 22, -.0, .12, BL)): d.polygon(p([(z0, y0 + 1.6), (-12, y0), (z1, y0), (z1, y1), (-12, y1), (z0, y1 + 1.6)]), fill=c)
    text(i, '갈매기 7호', 58, (Xz(-16.4), Yy(1.75)), BL, None, 0, .15); q = lambda l: P([(Xz(-26.2) + (x - 60) * .8, Yy(1.95) + (y - 28) * .8) for x, y in l]); d.polygon(q([(0, 40), (34, 16), (58, 30), (84, 10), (126, 22), (90, 24), (62, 46), (34, 32)]), fill=BL)
    d.polygon(p([(-30, 11.2), (-41, 11.2), (-41, 15), (-30, 15)]), fill=RD); d.polygon(p([(-30, 10.2), (-41, 10.2), (-41, 10.8), (-30, 10.8)]), fill=BL); text(i, '7', 110, (Xz(-36.0), Yy(7.3)), BL); return i
# 날개: 가운데가 X 0, 앞이 위. 40이면 끝
def wi():
    i, d = lay(2400, 540); X = lambda x: 1200 + x * 30; Z = lambda z: (8 - z) * 30
    for s in (-1, 1): d.polygon(P([(X(s * 30.6), 0), (X(s * 36.2), 0), (X(s * 36.2), 540), (X(s * 30.6), 540)]), fill=RD); d.polygon(P([(X(s * 29.2), 0), (X(s * 30.0), 0), (X(s * 30.0), 540), (X(s * 29.2), 540)]), fill=BL)
    c = (X(19.5), Z(-.2)); [d.ellipse(P([(c[0] - r, c[1] - r), (c[0] + r, c[1] + r)]), fill=f) for r, f in ((150, RD), (126, W))]; text(i, '7', 210, c, RD); text(i, '갈매기', 110, (X(-17.5), Z(.0)), BL, None, 0, .15); return i


if __name__ == '__main__':
    put(mul(), 0, 0); put(jui(), 0, 160); put(yongsa(), 240, 160); put(bul(), 580, 160)
    o = im.resize((1024, 1024), Image.LANCZOS).crop((0, 0, 1024, 512)); o.save(OUT); g = Image.new('RGBA', (2400 * K, 1640 * K), (0, 0, 0, 0)); [g.alpha_composite(q, (0, y * K)) for q, y in ((yeop(), 0), (yeop(True), 550), (wi(), 1100))]; g = g.resize((2400, 1640), Image.LANCZOS); g.save(os.path.join(L.H_, 'img', 'gal.png'))
    if os.environ.get('PV'): b = Image.new('RGBA', g.size, (200, 205, 210, 255)); b.alpha_composite(g); b.convert('RGB').resize((1200, 820)).save(os.path.join(os.environ['PV'], 'deul_st.jpg'))
