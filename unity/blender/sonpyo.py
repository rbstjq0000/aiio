# 손짓 카드에 들어가는 그림. 마우스, 누른 단추, 화살촉, 빨간 색연필 동그라미, 패드 스틱. 얼굴 그리는 붓(faces.py)을 같이 씀
# python -X utf8 sonpyo.py
import os, math
from PIL import Image
from faces import Face, OUT
D = os.path.join(OUT, '..', 'Resources', 'Sibeom'); os.makedirs(D, exist_ok=True); INK = '#33221f'


def save(f, n, w, h, box): f.im.crop(tuple(int((v if i % 2 == 0 else v) * f.im.size[0] / 200) for i, v in enumerate(box))).resize((w, h), Image.LANCZOS).save(os.path.join(D, n + '.png'))


def ring(cx, cy, rx, ry, a0=0, a1=360, n=48, wob=0): return [(cx + math.cos(math.radians(a0 + (a1 - a0) * i / n)) * (rx + wob * math.sin(i * .7)), cy + math.sin(math.radians(a0 + (a1 - a0) * i / n)) * (ry + wob * math.cos(i * .9))) for i in range(n + 1)]


# 2002년 볼 마우스. 누런 베이지에 단추 둘, 바퀴 하나, 위로 선. 가운데가 (0, 90)
BODY = [(-31, 60), (-34, 88), (-33, 118), (-26, 136), (0, 141), (26, 136), (33, 118), (34, 88), (31, 60), (20, 43), (0, 38.5), (-20, 43)]

def mau(jwi=False):
    f = Face(); f.fill([(x + 4, y - 5) for x, y in BODY], '#33221f', a=50, blur=3); f.line([(0, 140), (2, 152), (-4, 166), (3, 184)], 4.6, INK); f.line([(0, 140), (2, 152), (-4, 166), (3, 184)], 2.4, '#b9ab93')
    k = f.fill(BODY, '#efe4cc'); f.fill([(-36, 64), (-20, 36), (24, 36), (36, 66), (30, 72), (14, 54), (-12, 52), (-30, 70)], '#d9c8a6', True, k, a=170, blur=1.5); f.fill([(-22, 128), (-12, 131), (-16, 108), (-25, 112)], '#fffaf0', True, k, a=190, blur=1.2)
    if jwi: f.fill([(-50, 99), (0, 101.4), (0, 150), (-50, 150)], '#ea5a3a', False, k)
    f.line([(0, 140), (0, 100)], 2.2, INK); f.line([(-33.4, 98), (-16, 101), (0, 101.4), (16, 101), (33.4, 98)], 2.2, INK); w = [(-4.6, 126), (0, 129), (4.6, 126), (4.6, 113), (0, 110), (-4.6, 113)]; f.fill(w, '#8f8577'); [f.line([(-4, z), (4, z)], 1.0, INK) for z in (115.4, 119.4, 123.4)]; f.line(w + [w[0], w[1]], 1.8, INK); f.line(BODY + [BODY[0], BODY[1]], 3.0, INK)
    if jwi: [f.line([(x, y), (x + dx, y + dy)], 2.8, '#ea5a3a') for x, y, dx, dy in ((-39, 131, -8, 5), (-33, 142, -6, 8), (-41, 118, -9, 1))]
    save(f, 'mauL' if jwi else 'mau', 384, 640, (50, 0, 150, 166.67))


def kko():
    f = Face(); q = [(-30, 70), (0, 128), (30, 70), (0, 84)]; f.fill(q, '#ea5a3a'); save(f, 'kko', 128, 128, (60, 50, 140, 130))


# 선생님이 맞은 문제에 치는 동그라미
def dong():
    f = Face(); P = [(math.cos(math.radians(108 - 372 * i / 40)) * (74 + 7 * i / 40 - 4 * math.sin(i * .16)), 90 + math.sin(math.radians(108 - 372 * i / 40)) * (66 + 9 * i / 40)) for i in range(41)]
    f.line(P, lambda t: 5.2 + 2.0 * math.sin(t * 9) * (1 - t) - 2.2 * max(0, t - .86) / .14, '#e0342a', a=235); save(f, 'dong', 512, 512, (0, 0, 200, 200))


def pae():
    f = Face(); f.fill(ring(0, 90, 62, 62), '#3d3a3f'); f.fill(ring(0, 90, 46, 46), '#262327'); f.line(ring(0, 90, 62, 62), 3, INK); save(f, 'pae', 384, 384, (25, 25, 175, 175))
    f = Face(); f.fill(ring(0, 90, 38, 38), '#6f6a72'); f.fill(ring(0, 92, 27, 27), '#87818b'); f.line(ring(0, 90, 38, 38), 3, INK); save(f, 'paeK', 384, 384, (25, 25, 175, 175))


mau(); mau(True); kko(); dong(); pae()
