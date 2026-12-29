# 하루 끝에 나오는 일기랑 장사 공책 그림. 나눔고딕 글자를 가는 뼈대로 줄인 다음 삐뚤빼뚤 연필로 다시 씀
# 글은 Assets/Resources/Iyagi/일기.txt에서 읽음(이야기가 든 거라 저장소에 안 올라감). 뽑힌 그림도 그 옆 그림 폴더에 둠
# 돌리기: python -X utf8 ilgi.py [내보낼 자리] [날...]      첫 화면 표지, 책상, 빈 공책, 숫자도 같이
from PIL import Image, ImageDraw, ImageFilter, ImageFont, ImageChops
import math, random, os, sys, json
H = os.path.dirname(os.path.abspath(__file__)); RES = os.path.join(H, '..', 'Assets', 'Resources', 'Iyagi'); OUT = sys.argv[1] if len(sys.argv) > 1 else os.path.join(RES, '그림'); os.makedirs(OUT, exist_ok=True)
FONT = 'C:/Windows/Fonts/NanumGothic.ttf'; K = 1.5; PW, PH, TOP, GAP = 780, 960, 150, 62      # IyIlgi.cs랑 같은 숫자
PEN = (66, 62, 70); RED = (214, 46, 40); BLUE = (52, 66, 156)

# ── 글자 뼈대 ──
F_ = ImageFont.truetype(FONT, 76); CACHE = {}
def thin(px):
    # 장-쑨 솎아내기
    def nb(x, y): return [(x, y - 1), (x + 1, y - 1), (x + 1, y), (x + 1, y + 1), (x, y + 1), (x - 1, y + 1), (x - 1, y), (x - 1, y - 1)]
    go = True
    while go:
        go = False
        for st in (0, 1):
            out = []
            for (x, y) in px:
                n = [q in px for q in nb(x, y)]; b = sum(n)
                if b < 2 or b > 6: continue
                a = sum(1 for i in range(8) if not n[i] and n[(i + 1) % 8])
                if a != 1: continue
                if st == 0 and ((n[0] and n[2] and n[4]) or (n[2] and n[4] and n[6])): continue
                if st == 1 and ((n[0] and n[2] and n[6]) or (n[0] and n[4] and n[6])): continue
                out.append((x, y))
            if out: go = True; px.difference_update(out)
    return px
def bone(c):
    if c in CACHE: return CACHE[c]
    if c == '5': CACHE[c] = ([[(.17, .20), (.155, .34), (.145, .48), (.24, .42), (.36, .43), (.44, .54), (.44, .68), (.35, .80), (.22, .83), (.11, .78)], [(.17, .20), (.29, .195), (.45, .18)]], .58); return CACHE[c]      # 뼈만 남기면 S처럼 보임
    im = Image.new('L', (110, 120), 0); ImageDraw.Draw(im).text((14, 12), c, font=F_, fill=255); p = im.load(); px = thin({(x, y) for x in range(110) for y in range(120) if p[x, y] > 120}); adv = F_.getlength(c)
    def nb(q): return [(q[0] + a, q[1] + b) for a, b in ((0, -1), (1, 0), (0, 1), (-1, 0), (1, -1), (1, 1), (-1, 1), (-1, -1)) if (q[0] + a, q[1] + b) in px]
    for q in sorted(px):      # 계단 모양으로 겹친 점을 빼야 획이 토막나지 않음
        x, y = q
        for a, b in (((0, -1), (1, 0)), ((1, 0), (0, 1)), ((0, 1), (-1, 0)), ((-1, 0), (0, -1))):
            if (x + a[0], y + a[1]) in px and (x + b[0], y + b[1]) in px and (x - a[0] - b[0], y - a[1] - b[1]) not in px and len(nb(q)) <= 3 and all((x + dx, y + dy) not in px for dx, dy in ((-a[0], -a[1]), (-b[0], -b[1]))): px.discard(q); break
    deg = {q: len(nb(q)) for q in px}; used = set(); S = []
    def walk(a, b):
        s = [a, b]; used.add(frozenset((a, b)))
        while deg[s[-1]] == 2:
            n = [q for q in nb(s[-1]) if q != s[-2] and frozenset((s[-1], q)) not in used]
            if not n: break
            used.add(frozenset((s[-1], n[0]))); s.append(n[0])
            if len(s) > 400: break
        return s
    for q in sorted(px, key=lambda q: (q[1], q[0])):
        if deg[q] != 2:
            for n in nb(q):
                if frozenset((q, n)) not in used: S.append(walk(q, n))
    for q in sorted(px, key=lambda q: (q[1], q[0])):      # 동그라미처럼 끝이 없는 것
        for n in nb(q):
            if frozenset((q, n)) not in used: S.append(walk(q, n))
    if len(px) < 9: q = min(px, key=lambda q: q[1]) if px else (40, 60); q = (q[0], q[1] + 9); S = [[q, (q[0] + 1, q[1] + 2), (q[0] + 1, q[1] + 4)]] if c not in ',-' else S if c == '-' else [[(q[0] + 2, q[1]), (q[0] + 2, q[1] + 6), (q[0] - 3, q[1] + 14)]]
    o = []
    for s in S:
        if len(s) < 6 and len(S) > 1 and (deg.get(s[0], 0) == 1) != (deg.get(s[-1], 0) == 1): continue      # 솎다 남은 가시
        t = [(sum(p[0] for p in s[max(0, i - 3):i + 4]) / len(s[max(0, i - 3):i + 4]), sum(p[1] for p in s[max(0, i - 3):i + 4]) / len(s[max(0, i - 3):i + 4])) for i in range(len(s))]; t[0], t[-1] = s[0], s[-1]; o.append([((x - 14) / 76, (y - 12) / 76) for x, y in t])
    CACHE[c] = (o, adv / 76); return CACHE[c]

class Hand:
    # 한 사람 글씨. size 크기, wild 삐뚤한 정도, slant 기울기, w 굵기
    def __init__(s, col, size, wild=1, slant=0, w=3.0, seed=1, grain=True, tight=1): s.c, s.size, s.wild, s.slant, s.w, s.r, s.grain, s.tight = col, size, wild, slant, w, random.Random(seed), grain, tight
    def width(s, t): return sum((bone(c)[1] if c != ' ' else .34) for c in t) * s.size * s.tight
    def write(s, im, x, y, t, tilt=0):      # y는 글자 밑줄
        d = ImageDraw.Draw(im, 'RGBA'); r = s.r; drift = 0; x0 = x
        for c in t:
            if c == ' ': x += s.size * .34 * s.tight * r.uniform(.8, 1.25); continue
            S, adv = bone(c); z = s.size * r.uniform(1 - .10 * s.wild, 1 + .08 * s.wild); rot = r.gauss(0, .035 * s.wild); sh = s.slant + r.gauss(0, .035 * s.wild); drift = drift * .8 + r.gauss(0, .9 * s.wild); oy = y + drift + (x - x0) * tilt; ph = r.uniform(0, 6); f1 = r.uniform(3, 6); am = .014 * s.wild
            for st in S:
                L = []; ex = r.uniform(-.012, .03) * s.wild
                for i, (u, v) in enumerate(st):
                    u2 = u + am * math.sin(v * f1 * 2 + ph) + am * .6 * math.sin(u * 9 + ph * 2); v2 = v - .86 + am * math.sin(u * f1 * 2 + ph * 1.7); u2 += -v2 * sh; a = u2 * math.cos(rot) - v2 * math.sin(rot); b = u2 * math.sin(rot) + v2 * math.cos(rot); L.append((x + a * z, oy + b * z))
                if len(L) > 3: a, b = L[-3], L[-1]; n = math.dist(a, b) or 1; L.append((b[0] + (b[0] - a[0]) / n * ex * z, b[1] + (b[1] - a[1]) / n * ex * z))
                n = len(L)
                for i in range(n - 1):
                    k = i / max(1, n - 1); w = s.w * K * (1.12 - .42 * k * k) * r.uniform(.88, 1.10); a, b = L[i], L[i + 1]; col = s.c + (r.randrange(196, 246) if s.grain else 240,); d.line([(a[0] * K, a[1] * K), (b[0] * K, b[1] * K)], fill=col, width=max(1, round(w))); q = w * .48; d.ellipse([b[0] * K - q, b[1] * K - q, b[0] * K + q, b[1] * K + q], fill=col)
            x += adv * z * s.tight * r.uniform(.94, 1.08)
        return x
def page(): return Image.new('RGBA', (int(PW * K), int(PH * K)), (0, 0, 0, 0))
def grain(im, seed=3, k=70):      # 연필이 종이 결에 걸려 희끗한 것
    n = Image.effect_noise(im.size, k).filter(ImageFilter.GaussianBlur(.8)); a = im.split()[3]; m = n.point(lambda v: max(150, min(255, 150 + (v - 96) * 3))); im.putalpha(ImageChops.multiply(a, m)); return im
def pen(d, pts, c, w, r, j=1.1):
    out = []; x = y = 0
    for a, b in zip(pts, pts[1:]): n = max(2, int(math.dist(a, b) / 6)); out += [(a[0] + (b[0] - a[0]) * i / n, a[1] + (b[1] - a[1]) * i / n) for i in range(n)]
    out.append(pts[-1]); q = []
    for p in out: x = x * .86 + r.uniform(-j, j); y = y * .86 + r.uniform(-j, j); q.append(((p[0] + x) * K, (p[1] + y) * K))
    for a, b in zip(q, q[1:]): ww = max(1, w * K * r.uniform(.85, 1.12)); d.line([a, b], fill=c + (r.randrange(200, 245),), width=round(ww)); d.ellipse([b[0] - ww / 2, b[1] - ww / 2, b[0] + ww / 2, b[1] + ww / 2], fill=c + (220,))
def shade(im, poly, c, r, a=110, gap=7, slope=1.0):      # 색연필로 칠함
    m = Image.new('L', im.size, 0); ImageDraw.Draw(m).polygon([(x * K, y * K) for x, y in poly], fill=255); m = m.filter(ImageFilter.MaxFilter(5)); t = Image.new('RGBA', im.size, c + (0,)); d = ImageDraw.Draw(t); W, HH = im.size; xs = [x * K for x, y in poly]; d.rectangle([0, 0, W, HH], fill=c + (int(a * .5),))
    x = int(min(xs) - HH); 
    while x < max(xs) + 40: j = r.uniform(-4, 4); d.line([(x + j, HH), (x + HH * slope + r.uniform(-8, 8), 0)], fill=c + (min(255, r.randrange(a, a + 90)),), width=int(5 * K)); x += int(gap * K)
    e = Image.new('RGBA', im.size, (0, 0, 0, 0)); e.paste(t, (0, 0), m); im.alpha_composite(e)
def oval(x, y, a, b, n=30, t0=0, t1=6.5): return [(x + a * math.cos(t0 + t1 * i / n), y + b * math.sin(t0 + t1 * i / n)) for i in range(n + 1)]

# ── 종이랑 책상 ──
def noise(w, h, a, b, s=60): return Image.effect_noise((max(2, w // a), max(2, h // b)), s).resize((w, h), Image.BICUBIC)
def desk():
    W, HH = 1600, 900; r = random.Random(4); g = noise(W, HH, 60, 2, 44).filter(ImageFilter.GaussianBlur(1)); g2 = noise(W, HH, 300, 7, 60); im = Image.new('RGB', (W, HH)); p = im.load(); a = g.load(); b = g2.load()
    for y in range(HH):
        for x in range(W): k = 1 + (a[x, y] - 128) / 760 + (b[x, y] - 128) / 620; u = (x / W - .5) * 2; v = (y / HH - .5) * 2; k *= 1 - .22 * (u * u + v * v) ** 1.2; p[x, y] = (min(255, int(196 * k)), min(255, int(146 * k)), min(255, int(98 * k)))
    d = ImageDraw.Draw(im, 'RGBA')
    for i in range(16): x, y = r.uniform(0, W), r.uniform(0, HH); n = r.uniform(20, 120); t = r.uniform(-.4, .4); d.line([(x, y), (x + n * math.cos(t), y + n * math.sin(t))], fill=(90, 60, 38, 60), width=r.choice((1, 2)))
    im.save(os.path.join(OUT, '책상.png'))
def book():
    k = 1.25; W, HH = int(1720 * k), int(1040 * k); im = Image.new('RGBA', (W, HH), (0, 0, 0, 0)); sh = Image.new('L', (W, HH), 0); ImageDraw.Draw(sh).rounded_rectangle([54 * k, 34 * k, W - 42 * k, HH - 18 * k], 20, fill=150); sh = sh.filter(ImageFilter.GaussianBlur(14)); s = Image.new('RGBA', (W, HH), (40, 24, 16, 0)); s.putalpha(sh); im.alpha_composite(s); d = ImageDraw.Draw(im, 'RGBA'); cx = W / 2
    d.rounded_rectangle([52 * k, 26 * k, W - 52 * k, HH - 26 * k], 14, fill=(232, 176, 62, 255))
    for i in range(5): d.rounded_rectangle([(60 + i * 1.6) * k, (34 + i) * k, W - (60 + i * 1.6) * k, HH - (34 + i) * k], 8, fill=(236 + i * 3, 230 + i * 3, 214 + i * 3, 255), outline=(190, 182, 164, 255))
    P = (250, 246, 234, 255)
    for x0 in (68, 872): d.rectangle([x0 * k, 40 * k, (x0 + PW) * k, (40 + PH) * k], fill=P)
    for x0 in (68, 872):
        for i in range(14): y = (40 + TOP + GAP * i) * k; d.line([((x0 + 30) * k, y), ((x0 + PW - 30) * k, y)], fill=(150, 176, 204, 170), width=2)
    x0 = 68; d.rounded_rectangle([(x0 + 34) * k, 66 * k, (x0 + PW - 34) * k, 150 * k], 12, outline=(236, 128, 96, 230), width=3); f = ImageFont.truetype(FONT, int(25 * k))
    for tx, w in ((178, '월'), (286, '일'), (420, '요일'), (500, '날씨')): d.text(((x0 + tx) * k, 108 * k), w, font=f, fill=(222, 110, 80, 255), anchor='mm', stroke_width=1, stroke_fill=(222, 110, 80, 255))
    d.line([((872 + 96) * k, 40 * k), ((872 + 96) * k, (40 + PH) * k)], fill=(232, 130, 120, 120), width=2)
    g = Image.new('L', (W, HH), 0); gd = ImageDraw.Draw(g)      # 가운데 접힌 그늘
    for i in range(int(70 * k)): a = int(120 * (1 - i / (70 * k)) ** 2.4); gd.line([(cx - i, 38 * k), (cx - i, HH - 38 * k)], fill=a); gd.line([(cx + i, 38 * k), (cx + i, HH - 38 * k)], fill=int(a * .8))
    s = Image.new('RGBA', (W, HH), (92, 70, 52, 0)); s.putalpha(g); im.alpha_composite(s)
    for i in range(6): y = (120 + i * 160) * k; d.rounded_rectangle([cx - 5 * k, y, cx + 5 * k, y + 26 * k], 3, fill=(196, 200, 206, 255), outline=(120, 124, 130, 255)) if i in (1, 4) else None      # 심 두 개
    im.save(os.path.join(OUT, '공책.png'))
def nums():
    C = 128; im = Image.new('RGBA', (C * 14, C * 3), (0, 0, 0, 0)); global K; k0 = K; K = 1
    for v in range(3):
        h = Hand(PEN, 104, 1.1, 0, 7.0, 40 + v)
        for i, c in enumerate('0123456789,원-+'): w = h.width(c); h.write(im, i * C + (C - w) / 2, v * C + 100, c)
    K = k0; grain(im); im.save(os.path.join(OUT, '숫자.png'))
def cover():
    W, HH = 1110, 1500; r = random.Random(12); im = Image.new('RGBA', (W, HH), (0, 0, 0, 0)); sh = Image.new('L', (W, HH), 0); ImageDraw.Draw(sh).rounded_rectangle([26, 30, W - 14, HH - 8], 26, fill=170); s = Image.new('RGBA', (W, HH), (40, 24, 16, 0)); s.putalpha(sh.filter(ImageFilter.GaussianBlur(14))); im.alpha_composite(s); d = ImageDraw.Draw(im, 'RGBA'); d.rounded_rectangle([20, 16, W - 28, HH - 26], 24, fill=(250, 208, 78, 255))
    m = Image.new('L', (W, HH), 0); ImageDraw.Draw(m).rounded_rectangle([20, 16, W - 28, HH - 26], 24, fill=255); t = Image.new('RGBA', (W, HH), (0, 0, 0, 0)); e = ImageDraw.Draw(t, 'RGBA')
    for i in range(0, W, 74): e.rectangle([i, 0, i + 37, HH], fill=(255, 226, 124, 120))
    for i in range(0, HH, 74): e.rectangle([0, i, W, i + 37], fill=(255, 226, 124, 120))
    # 아래쪽 풀밭이랑 하늘. 그때 문방구 공책처럼 단순한 그림
    e.rectangle([0, 760, W, HH], fill=(126, 200, 236, 255)); e.ellipse([-300, 1130, 820, 1900], fill=(120, 190, 92, 255)); e.ellipse([360, 1080, 1500, 1900], fill=(150, 208, 104, 255))
    for x, y, z in ((210, 880, 1), (780, 850, .8), (930, 960, .6)):
        for a, b, c in ((0, 0, 60), (62, -20, 72), (130, 4, 56)): e.ellipse([x + a * z - c * z, y + b * z - c * z * .8, x + a * z + c * z, y + b * z + c * z * .8], fill=(255, 255, 255, 255))
    # 배 깔고 엎드린 곰
    BRN = (176, 116, 66, 255); LN = (74, 50, 40, 255); CR = (252, 240, 220, 255)
    e.ellipse([800, 1120, 872, 1192], fill=BRN, outline=LN, width=7); e.ellipse([450, 1120, 860, 1372], fill=BRN, outline=LN, width=7); e.rounded_rectangle([720, 1318, 850, 1384], 32, fill=BRN, outline=LN, width=7)
    for x in (330, 560): e.ellipse([x - 52, 978, x + 52, 1082], fill=BRN, outline=LN, width=7); e.ellipse([x - 26, 1004, x + 26, 1056], fill=CR)
    e.ellipse([300, 1000, 604, 1282], fill=BRN, outline=LN, width=7); e.ellipse([386, 1140, 546, 1252], fill=CR, outline=LN, width=5)
    for x in (400, 512): e.ellipse([x - 13, 1118, x + 13, 1150], fill=LN); e.ellipse([x - 6, 1122, x + 2, 1132], fill=(255, 255, 255, 255))
    e.ellipse([444, 1160, 488, 1190], fill=LN); e.arc([430, 1176, 468, 1214], 10, 170, fill=LN, width=6); e.arc([464, 1176, 502, 1214], 10, 170, fill=LN, width=6)
    for x in (330, 470): e.rounded_rectangle([x, 1290, x + 124, 1376], 40, fill=BRN, outline=LN, width=7)
    im.paste(t, (0, 0), ImageChops.multiply(m, t.split()[3])); d = ImageDraw.Draw(im, 'RGBA')
    d.rounded_rectangle([170, 150, W - 178, 470], 30, fill=(255, 252, 240, 255), outline=(232, 96, 66, 255), width=10); f = ImageFont.truetype(FONT, 210); d.text((W / 2 - 4, 300), '일 기', font=f, fill=(232, 96, 66, 255), anchor='mm', stroke_width=8, stroke_fill=(232, 96, 66, 255))
    d.rounded_rectangle([250, 540, W - 258, 720], 20, fill=(255, 252, 240, 255), outline=(120, 92, 70, 255), width=6); g = ImageFont.truetype(FONT, 54)
    for x, w in ((560, '학년'), (790, '반')): d.text((x, 632), w, font=g, fill=(120, 92, 70, 255), anchor='mm', stroke_width=2, stroke_fill=(120, 92, 70, 255))
    global K; k0 = K; K = 1; ink = Image.new('RGBA', (W, HH), (0, 0, 0, 0)); h = Hand(PEN, 116, 1.2, 0, 8, 5); h.write(ink, 402, 674, '4'); h.write(ink, 664, 674, '2')
    q = ImageDraw.Draw(ink, 'RGBA'); pen(q, [(120, 1440), (150, 1380), (182, 1440), (112, 1402), (190, 1402), (120, 1440)], PEN, 5, r); pen(q, [(860, 560), (980, 520), (900, 610), (905, 565), (860, 560)], PEN, 5, r); pen(q, oval(985, 1410, 34, 30), PEN, 5, r); pen(q, [(966, 1402), (972, 1408)], PEN, 6, r); pen(q, [(998, 1402), (1002, 1408)], PEN, 6, r); pen(q, [(970, 1424), (984, 1430), (1000, 1420)], PEN, 5, r)
    K = k0; grain(ink); im.alpha_composite(ink); d = ImageDraw.Draw(im, 'RGBA')
    d.line([(60, 20), (60, HH - 30)], fill=(180, 130, 40, 120), width=5)
    for i in range(26): x, y = r.choice([(r.uniform(24, 90), r.uniform(20, HH - 40)), (r.uniform(24, W - 40), r.uniform(HH - 90, HH - 34)), (r.uniform(W - 90, W - 34), r.uniform(20, HH - 40))]); d.line([(x, y), (x + r.uniform(-16, 16), y + r.uniform(-16, 16))], fill=(255, 250, 232, 170), width=r.choice((2, 3)))      # 닳은 데
    im.save(os.path.join(OUT, '표지.png'))

# ── 하루치 ──
ME = lambda s: Hand(PEN, 45, 1.15, 0, 3.0, s)
SAM = lambda s: Hand(RED, 33, .55, .16, 2.4, s, False, .93)
HY = lambda s: Hand(BLUE, 27, .45, 0, 1.9, s, False, .95)
DB = lambda s: Hand((52, 48, 54), 42, 1.7, -.05, 4.2, s)      # 덕배. 크고 꾹꾹 눌러 씀
def wrap(h, t, w):
    o = []; now = ''
    for q in t.split(' '):
        n = (now + ' ' + q) if now else q
        if h.width(n) > w and now: o.append(now); now = q
        else: now = n
    return o + [now]
def day(n, d):
    if '글' in d:
        im = page(); h = ME(n * 31 + 1); a = d.get('날', '0 0 월').split(); h2 = Hand(PEN, 40, 1.1, 0, 3.0, n * 7); h2.write(im, 124 - h2.width(a[0]) / 2, 85, a[0]); h2.write(im, 236 - h2.width(a[1]) / 2, 85, a[1]); h2.write(im, 352 - h2.width(a[2]) / 2, 85, a[2]); h2.write(im, 546, 85, d.get('날씨', ''))
        y = 1
        for para in d['글'].split('/'):
            for q in wrap(h, para.strip(), PW - 104): h.write(im, 50, TOP + GAP * y - 9, q, h.r.uniform(-.006, .004)); y += 1
        used = y; f = DRAW.get(n); 
        if f: f(im, TOP + GAP * (y - 1) + 26, random.Random(n))
        grain(im).save(os.path.join(OUT, f'일기{n}.png')); print(n, '일기', y - 1, '줄')
    if '빨강' in d:
        im = page(); h = SAM(n * 13 + 2); L = wrap(h, d['빨강'], PW - 250); y = PH - 40 - 46 * (len(L) - 1)
        for i, q in enumerate(L): h.write(im, 56, y + 46 * i, q, -.012)
        q = ImageDraw.Draw(im, 'RGBA'); r = random.Random(n + 9); cx, cy = PW - 112, PH - 74; pen(q, oval(cx, cy, 50, 50, 40), RED, 4, r, .5); pen(q, oval(cx, cy, 43, 43, 40), RED, 2, r, .4); g = ImageFont.truetype(FONT, int(50 * K)); t = Image.new('RGBA', im.size, (0, 0, 0, 0)); ImageDraw.Draw(t).text((cx * K, cy * K), '검', font=g, fill=RED + (225,), anchor='mm', stroke_width=int(1.4 * K), stroke_fill=RED + (225,)); t = t.rotate(-9 + n * 3 % 14, center=(cx * K, cy * K), resample=Image.BICUBIC); im.alpha_composite(t); a = im.split()[3]; nz = Image.effect_noise(im.size, 90).filter(ImageFilter.GaussianBlur(1.1)).point(lambda v: 255 if v > 104 else 170); im.putalpha(ImageChops.multiply(a, nz)); im.save(os.path.join(OUT, f'빨강{n}.png'))
    im = page(); h = ME(n * 17 + 5); q = ImageDraw.Draw(im, 'RGBA'); r = random.Random(n * 5); t = d.get('회사', ''); x = 126
    for part in t.split('|'):      # 앞에 -가 붙으면 줄을 긋고 고쳐 씀
        cut = part.startswith('-'); part = part.lstrip('-'); x2 = Hand(PEN, 50, 1.1, 0, 3.4, n * 3 + len(part)).write(im, x, 112, part)
        if cut: pen(q, [(x - 6, 92), (x2 + 4, 86)], PEN, 3.4, r); pen(q, [(x - 2, 100), (x2, 98)], PEN, 3, r)
        x = x2 + 22
    for i, w in enumerate(d.get('줄', '번 돈|쓴 돈|남은 돈|오락기까지').split('|')): h.write(im, 122, TOP + GAP * (i * 2 + 2) - 11, w)
    pen(q, [(110, TOP + GAP * 6 + 3), (PW - 46, TOP + GAP * 6 - 3)], PEN, 3, r, .5)
    if '적음' in d:
        y = 9
        for q_ in d['적음'].split('/'):
            for w in wrap(h, q_.strip(), PW - 170): h.write(im, 122, TOP + GAP * y - 9, w); y += 1
    if '덕배' in d:
        h2 = DB(n * 23 + 7)
        for part in d['덕배'].split(' / '): at, w = part.split(':', 1); a, b = [float(v) for v in at.split(',')]; h2.write(im, a, b, w.strip(), -.03)
    grain(im).save(os.path.join(OUT, f'장사{n}.png'))
    if '현우' in d:
        im = page(); h = HY(n * 11 + 3)
        for part in d['현우'].split(' / '):      # "가로,세로: 말" 자리를 콕 집어 적음
            at, w = part.split(':', 1); a, b = [float(v) for v in at.split(',')]
            for i, z in enumerate(wrap(h, w.strip(), PW - a - 30)): h.write(im, a, b + i * 36, z, -.01)
        im.save(os.path.join(OUT, f'현우{n}.png'))

DRAW = {}
def dr(n):
    def f(g): DRAW[n] = g; return g
    return f
# 날마다 그려 넣는 그림은 줄거리가 보이는 거라 저장소 밖에 둠
_g = os.path.join(H, 'iyagi', 'ilgi_dr.py')
if os.path.exists(_g): exec(compile(open(_g, encoding='utf-8').read(), _g, 'exec'))

if __name__ == '__main__':
    days = {}; now = None; src = os.environ.get('ILGI', os.path.join(RES, '일기.txt'))
    for s in open(src, encoding='utf-8').read().splitlines():
        s = s.strip()
        if not s or s[0] == '#': continue
        if s.startswith('=='): now = int(s[2:].strip()); days[now] = {}
        else: a, b = s.split(':', 1); days[now][a.strip()] = b.strip()
    want = [int(v) for v in sys.argv[2:]]
    if not want: desk(); book(); nums(); cover()
    for n in days:
        if not want or n in want: day(n, days[n])
