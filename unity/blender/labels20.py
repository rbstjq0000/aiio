# 운동회 그림: 체육복 가슴, 만국기, 현수막, 점수판, 점심시간 천, 순서표, 도장, 공책, 응원 도화지
# python -X utf8 labels20.py  →  img/un_*.png, Assets/Ui/un.png
import os, math, random
from PIL import Image, ImageDraw, ImageFont, ImageFilter
H = os.path.dirname(os.path.abspath(__file__)); I = os.path.join(H, 'img'); r = random.Random(20)
BF = 'C:/Windows/Fonts/NanumGothicExtraBold.ttf' if os.path.exists('C:/Windows/Fonts/NanumGothicExtraBold.ttf') else 'C:/Windows/Fonts/malgunbd.ttf'
F = lambda z, f=BF: ImageFont.truetype(f, int(z)); GOONG = 'C:/Windows/Fonts/batang.ttc' if os.path.exists('C:/Windows/Fonts/batang.ttc') else BF
def T(d, x, y, s, z, c, a='mm', w=0, o=None, f=BF): d.text((x, y), s, font=F(z, f), fill=c, anchor=a, stroke_width=w, stroke_fill=o or c)
def new(w, h, c): return Image.new('RGBA', (w, h), c)
def save(im, n): im.save(os.path.join(I, n))
NAVY, BLUE, WHITE, RED = '#22366f', '#2458b8', '#fbf8f0', '#c8362c'

# 체육복 가슴. 새싹 두 잎에 학교 이름
im = new(520, 340, (0, 0, 0, 0)); d = ImageDraw.Draw(im); g = '#2f8a4c'

def leafy(s, L, W, up): P = [(t / 20, math.sin(t / 20 * math.pi) ** .8 * W) for t in range(21)]; q = [(u * L, w) for u, w in P] + [(u * L, -w) for u, w in reversed(P)]; c, e = math.cos(up), math.sin(up); return [(260 + s * (x * c - y * e), 138 - (x * e + y * c)) for x, y in q]
for s in (-1, 1): d.polygon(leafy(s, 150, 34, .52), fill=g)
d.line([(260, 130), (260, 178)], fill=g, width=13); T(d, 260, 246, '새싹초등', 104, NAVY); d.line([(60, 316), (460, 316)], fill=NAVY, width=9); save(im, 'un_crest.png')

# 만국기 열여섯. 세 줄짜리랑 십자 위주로, 태극기는 치수대로
FW, FH = 510, 340
def tri(c, up=False, k=None):
    im = new(FW, FH, WHITE); d = ImageDraw.Draw(im); k = k or [1] * len(c); a = 0
    for q, w in zip(c, k): b = a + w / sum(k); d.rectangle((0, a * FH, FW, b * FH) if up else (a * FW, 0, b * FW, FH), fill=q); a = b
    return im
def cross(bg, c, c2=None):
    im = new(FW, FH, bg); d = ImageDraw.Draw(im)
    for q, w in ((c2, 84), (c, 52)) if c2 else ((c, 62),): d.rectangle((180 - w / 2, 0, 180 + w / 2, FH), fill=q); d.rectangle((0, FH / 2 - w / 2, FW, FH / 2 + w / 2), fill=q)
    return im
def korea():
    k = 4; w, h = FW * k, FH * k; im = new(w, h, '#ffffff'); D = h / 2; R = D / 2; q = int(D + 8); t = new(q, q, (0, 0, 0, 0)); d = ImageDraw.Draw(t); c = q / 2; d.pieslice((c - R, c - R, c + R, c + R), 180, 360, fill='#cd2e3a'); d.pieslice((c - R, c - R, c + R, c + R), 0, 180, fill='#0047a0'); d.ellipse((c - R, c - R / 2, c, c + R / 2), fill='#cd2e3a'); d.ellipse((c, c - R / 2, c + R, c + R / 2), fill='#0047a0')
    A = math.degrees(math.atan2(2, 3)); t = t.rotate(-A, Image.BICUBIC); im.alpha_composite(t, (int(w / 2 - c), int(h / 2 - c)))
    for sx, sy, bars in ((-1, -1, (1, 1, 1)), (1, 1, (0, 0, 0)), (1, -1, (0, 1, 0)), (-1, 1, (1, 0, 1))):
        g = new(int(D), int(D), (0, 0, 0, 0)); gd = ImageDraw.Draw(g); m = D / 2; L, th, gp = D / 2, D / 12, D / 24
        for i, b in enumerate(bars):
            x = m - (3 * th + 2 * gp) / 2 + i * (th + gp); gd.rectangle((x, m - L / 2, x + th, m + L / 2), fill='#101010')
            if not b: gd.rectangle((x - 1, m - gp / 2, x + th + 1, m + gp / 2), fill=(0, 0, 0, 0))
        g = g.rotate(-A * sx * sy, Image.BICUBIC); far = R + D / 4 + D / 6; cx, cy = w / 2 + sx * far * math.cos(math.radians(A)), h / 2 + sy * far * math.sin(math.radians(A)); im.alpha_composite(g, (int(cx - m), int(cy - m)))
    return im.resize((FW, FH), Image.LANCZOS)
def swiss(): im = new(FW, FH, '#d52b1e'); d = ImageDraw.Draw(im); d.rectangle((255 - 31, 65, 255 + 31, 275), fill='#fff'); d.rectangle((150, 170 - 31, 360, 170 + 31), fill='#fff'); return im
def czech(): im = tri(['#ffffff', '#d7141a'], True); ImageDraw.Draw(im).polygon([(0, 0), (FW / 2, FH / 2), (0, FH)], fill='#11457e'); return im
FL = [korea(), tri(['#21468b', '#ffffff', '#cf2734']), tri(['#1f9246', '#ffffff', '#ce2b37']), tri(['#1a1a1a', '#dd2b1c', '#f7ca18'], True), cross('#1f6aa5', '#f6c92d'), korea(), tri(['#169b62', '#ffffff', '#ff883e']), tri(['#ae2430', '#ffffff', '#21468b'], True),
      cross('#c8202f', '#ffffff'), swiss(), tri(['#ed2939', '#ffffff', '#ed2939'], True), korea(), tri(['#a51931', '#f4f5f8', '#2d2a4a', '#f4f5f8', '#a51931'], True, [1, 1, 2, 1, 1]), cross('#ffffff', '#1d3f82'), tri(['#1a1a1a', '#f3d93d', '#e3343b']), czech()]
im = new(2048, 1366, WHITE); [im.paste(f.resize((512, 342)), (i % 4 * 512, i // 4 * 341)) for i, f in enumerate(FL)]; save(im, 'un_flags.png')

# 현수막, 본부, 순서표, 점수판, 점심시간
im = new(3000, 330, '#f7f3e6'); d = ImageDraw.Draw(im); d.rectangle((0, 0, 3000, 26), fill=BLUE); d.rectangle((0, 304, 3000, 330), fill=RED); T(d, 1480, 166, '새싹 한마음 운동회', 186, NAVY, w=3); T(d, 300, 170, '2002', 140, RED); T(d, 2690, 170, '청군 백군', 100, BLUE); save(im, 'un_banner.png')
im = new(620, 1900, '#f6efdc'); d = ImageDraw.Draw(im); [T(d, 310, 300 + i * 410, c, 380, RED if i < 2 else NAVY, w=4) for i, c in enumerate('점심시간')]; d.rectangle((14, 14, 605, 1885), outline=RED, width=14); save(im, 'un_lunch.png')
im = new(1100, 330, '#f7f3e6'); d = ImageDraw.Draw(im); T(d, 550, 166, '본 부 석', 220, NAVY, w=2); d.rectangle((10, 10, 1089, 319), outline=NAVY, width=12); save(im, 'un_bonbu.png')
ORDER = ['줄다리기', '큰 공 굴리기', '이인삼각', '과자 따먹기', '박 터뜨리기', '장애물 달리기', '손님 찾기', '기마전', '응원 겨루기', '이어달리기']
im = new(1000, 1400, '#fbf7ea'); d = ImageDraw.Draw(im); d.rectangle((0, 0, 1000, 190), fill=NAVY); T(d, 500, 98, '운동회 순서', 118, '#fff')
for i, n in enumerate(ORDER): y = 262 + i * 112; d.ellipse((66, y - 38, 142, y + 38), fill=BLUE if i % 2 == 0 else '#8a93a8'); T(d, 104, y, str(i + 1), 50, '#fff'); T(d, 190, y, n, 80, '#17161f', 'lm', w=3); d.line([(180, y + 54), (940, y + 54)], fill='#d8cfb6', width=3)
save(im, 'un_order.png')
im = new(1600, 900, '#2e5a44'); d = ImageDraw.Draw(im); d.rectangle((0, 0, 1599, 899), outline='#c9a567', width=44); T(d, 800, 150, '점 수 판', 128, '#f4efdc'); d.rectangle((110, 260, 760, 820), fill='#1f4a8f'); d.rectangle((840, 260, 1490, 820), fill='#ece7da'); T(d, 435, 350, '청군', 128, '#fff'); T(d, 1165, 350, '백군', 128, '#33323c'); save(im, 'un_board.png')
im = new(2048, 512, (0, 0, 0, 0)); d = ImageDraw.Draw(im); [T(d, 102 + i * 204.8, 256, str(i), 380, '#ffffff') for i in range(10)]; save(im, 'un_digit.png')

# 게임에서 바로 쓰는 한 장: 도장 셋(1, 2, 3등), 상 도장, 공책 표지 둘, 응원 도화지 둘, 쪽지 바탕, 콩주머니 무늬
S = 2048; im = new(S, S, (0, 0, 0, 0))
def ink(s, sub, box, col='#c4283a'):
    x, y, w = box; k = 3; q = new(w * k, w * k, (0, 0, 0, 0)); d = ImageDraw.Draw(q); c = w * k / 2; d.ellipse((c * .10, c * .10, c * 1.90, c * 1.90), outline=col, width=int(c * .09)); d.ellipse((c * .24, c * .24, c * 1.76, c * 1.76), outline=col, width=int(c * .03)); T(d, c, c * (.92 if sub else 1), s, c * (.80 if len(s) < 3 else .5), col); sub and T(d, c, c * 1.48, sub, c * .22, col); a = q.split()[3]
    n = Image.effect_noise((w * k // 3, w * k // 3), 90).resize(a.size, Image.BICUBIC).point(lambda v: 255 if v > 92 else max(0, (v - 60) * 6)); from_ = Image.composite(a, Image.new('L', a.size, 0), n); q.putalpha(from_.filter(ImageFilter.GaussianBlur(1.6))); im.paste(q.resize((w, w), Image.LANCZOS), (x, y))
ink('1', '새싹초', (0, 0, 512)); ink('2', '새싹초', (512, 0, 512)); ink('3', '새싹초', (1024, 0, 512)); ink('상', '새싹초', (1536, 0, 512), '#5b3f96')
def note(x, c, c2, t):
    q = new(512, 724, c); d = ImageDraw.Draw(q); d.rectangle((0, 0, 62, 724), fill=c2); d.rounded_rectangle((120, 80, 452, 250), 14, fill='#fbf7ea'); T(d, 286, 165, t, 92, '#2b2a33'); d.rounded_rectangle((120, 560, 452, 680), 10, fill='#fbf7ea')
    for i, w in enumerate(('학년    반', '이름')): T(d, 140, 594 + i * 50, w, 32, '#6a6670', 'lm')
    d.ellipse((186, 300, 386, 500), fill='#fbf7ea'); [d.ellipse((286 + math.cos(a / 5 * math.tau - 1.57) * 62 - 40, 400 + math.sin(a / 5 * math.tau - 1.57) * 62 - 40, 286 + math.cos(a / 5 * math.tau - 1.57) * 62 + 40, 400 + math.sin(a / 5 * math.tau - 1.57) * 62 + 40), fill=c2) for a in range(5)]; d.ellipse((252, 366, 320, 434), fill='#f6c945'); im.paste(q, (x, 520))
note(0, '#7fb8dc', '#3b78b4', '국 어'); note(512, '#f0b7bf', '#c9617a', '알림장')
def paper(x, y, s, c):
    q = new(1024, 360, '#fdfaf0'); d = ImageDraw.Draw(q)
    for i, ch in enumerate(s): a = Image.new('RGBA', (240, 300), (0, 0, 0, 0)); T(ImageDraw.Draw(a), 120, 150, ch, 178, c, w=5); a = a.rotate(r.uniform(-7, 7), Image.BICUBIC); q.alpha_composite(a, (int(10 + i * (1000 - 200) / max(1, len(s) - 1)) - 14, 28 + r.randint(-10, 10)))
    d.rectangle((6, 6, 1017, 353), outline='#cfc8b2', width=5); im.paste(q, (x, y))
paper(1024, 520, '청군이겨라', '#1f55b4'); paper(1024, 884, '백군이겨라', '#33323c')
q = new(724, 480, '#f6e27a'); d = ImageDraw.Draw(q); d.line([(362, 0), (362, 480)], fill='#e2cb5e', width=5); d.line([(0, 240), (724, 240)], fill='#e2cb5e', width=5); im.paste(q, (0, 1260))
im.save(os.path.join(H, '..', 'Assets', 'Ui', 'un.png')); print('ok')

# 교문 앞 장사 글씨. 손으로 쓴 것 같은 큼직한 글씨
def sign(n, w, h, bg, rows, edge=None):
    im = new(w, h, bg); d = ImageDraw.Draw(im)
    if edge: d.rectangle((9, 9, w - 10, h - 10), outline=edge, width=12)
    for y, t, z, c in rows: q = Image.new('RGBA', (w, h), (0, 0, 0, 0)); T(ImageDraw.Draw(q), w / 2, h / 2, t, z, c, w=int(z * .03)); q = q.rotate(r.uniform(-1.4, 1.4), Image.BICUBIC); im.alpha_composite(q, (0, max(0, int(y - h / 2)))) if y >= h / 2 else im.alpha_composite(q, (0, 0), (0, int(h / 2 - y)))
    save(im, n)
sign('un_som.png', 1100, 420, '#fbf3ea', [(210, '솜  사  탕', 236, '#d8467a')], '#e58aa8'); sign('un_slu.png', 930, 600, '#f6f3ea', [(200, '슬러시', 210, '#1f63c2'), (430, '300원', 170, '#d8432f')], '#5fb4d6'); sign('un_bun.png', 930, 600, '#f3e6c2', [(200, '번데기', 210, '#5a3218'), (430, '500원', 170, '#c0392b')], '#8a5a30'); sign('un_toy.png', 690, 450, '#f2ead2', [(150, '손나팔', 120, '#d0342c'), (310, '닭털 풍선', 112, '#2a57ad')])
