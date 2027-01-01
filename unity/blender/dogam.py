# 도감(그 애 종합장) 그림. 빈 종합장, 연필 글자표, 견출지, 테이프, 도장. 글씨는 일기랑 같은 손(ilgi.py)
# 글은 Assets/Resources/Malssi/도감.txt. 거기 글자가 늘면 다시 돌려야 새 글자가 나옴
# 돌리기: python -X utf8 dogam.py      Assets/Resources/Dogam에 나옴
import os, sys, math, random
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Resources', 'Dogam'); os.makedirs(OUT, exist_ok=True); sys.argv = ['ilgi.py', OUT]
import ilgi
from ilgi import *
KK = 1.25

def book():
    k = KK; W, HH = int(1720 * k), int(1040 * k); im = Image.new('RGBA', (W, HH), (0, 0, 0, 0)); r = random.Random(9)
    sh = Image.new('L', (W, HH), 0); ImageDraw.Draw(sh).rounded_rectangle([50 * k, 36 * k, W - 38 * k, HH - 14 * k], 20, fill=150); s = Image.new('RGBA', (W, HH), (40, 24, 16, 0)); s.putalpha(sh.filter(ImageFilter.GaussianBlur(14))); im.alpha_composite(s); d = ImageDraw.Draw(im, 'RGBA'); cx = W / 2
    d.rounded_rectangle([50 * k, 24 * k, W - 50 * k, HH - 24 * k], 16, fill=(74, 150, 196, 255))
    for i in range(6): d.rounded_rectangle([(58 + i * 1.7) * k, (32 + i) * k, W - (58 + i * 1.7) * k, HH - (32 + i) * k], 8, fill=(228 + i * 3, 224 + i * 3, 212 + i * 3, 255), outline=(186, 180, 166, 255))
    # 도화지. 줄 없이 누렇고 결이 있음
    P = Image.new('RGB', (W, HH), (255, 251, 240)); n = Image.effect_noise((W, HH), 22).filter(ImageFilter.GaussianBlur(.8)); n2 = noise(W, HH, 90, 90, 40).filter(ImageFilter.GaussianBlur(6)); P = ImageChops.multiply(P, Image.merge('RGB', [n.point(lambda v: min(255, int(250 + (v - 128) * .22)))] * 3)); P = ImageChops.multiply(P, Image.merge('RGB', [n2.point(lambda v: min(255, int(251 + (v - 128) * .07)))] * 3))
    m = Image.new('L', (W, HH), 0); ImageDraw.Draw(m).rounded_rectangle([68 * k, 40 * k, W - 68 * k, HH - 40 * k], 6, fill=255); im.paste(P, (0, 0), m)
    g = Image.new('L', (W, HH), 0); gd = ImageDraw.Draw(g)      # 가운데로 말려 들어가는 그늘
    for i in range(int(90 * k)): a = int(105 * (1 - i / (90 * k)) ** 2.2); gd.line([(cx - i, 40 * k), (cx - i, HH - 40 * k)], fill=a); gd.line([(cx + i, 40 * k), (cx + i, HH - 40 * k)], fill=int(a * .75))
    s = Image.new('RGBA', (W, HH), (92, 74, 56, 0)); s.putalpha(g); im.alpha_composite(s); d = ImageDraw.Draw(im, 'RGBA')
    # 용수철. 구멍은 네모
    N = 30
    for i in range(N):
        y = (64 + i * (1040 - 128) / (N - 1)) * k; a = 15 * k
        for x in (cx - a - 4 * k, cx + a + 4 * k): d.rounded_rectangle([x - 4.6 * k, y - 5 * k, x + 4.6 * k, y + 5 * k], 3, fill=(70, 62, 56, 235))
        L = [(cx - a - 4 * k, y + 1 * k), (cx - a * .6, y - 8 * k), (cx + a * .5, y - 9 * k), (cx + a + 4 * k, y - 1 * k)]
        for w, c, o in ((8.5, (54, 56, 62, 255), 0), (6, (176, 180, 188, 255), 0), (2, (246, 248, 252, 255), -1.4)): d.line([(x, yy + o * k) for x, yy in L], fill=c, width=round(w * k), joint='curve')
    im.save(os.path.join(OUT, '종합장.png'))

def letters():
    t = [q for q in open(os.path.join(OUT, '..', 'Malssi', '도감.txt'), encoding='utf-8-sig').read().splitlines() if q and q[0] != '#']
    al = set(''.join(''.join(q.split('\t')[0:1] + q.split('\t')[2:]) for q in t)) | set('0123456789월화수목금토일요개번처음해 먹음함여태아직없다안봤/.,?!장난감스티커놀이붙일데사진덮기람막체플현혜차례점판마지두배한더그만등고르나덕지동수보라')
    ss = open(os.path.join(OUT, '..', 'Malssi', '놀이', 'Dongne.txt'), encoding='utf-8-sig').read().replace('\r', '').split('== 쪽지 나\n')[1].split('\n==')[0]; al |= set(ss.replace('\n', ''))      # 등에 붙이는 쪽지(DongJjok.cs)
    al -= set(' \t'); al = sorted(al); V, C, S = 3, 80, 55; W = 2048; cols = W // C; rows = math.ceil(len(al) * V / cols); HH = rows * C; k0 = ilgi.K; ilgi.K = 1; im = Image.new('RGBA', (W, HH), (255, 255, 255, 0)); out = [f'{C} {S} {cols} {V} {W} {HH}']
    for v in range(V):
        h = Ai((40, 38, 46), S, .60, 0, 4.3, 60 + v)
        for i, c in enumerate(al):
            n = i * V + v; cell = Image.new('RGBA', (C, C), (0, 0, 0, 0)); h.write(cell, C * .11, C * .74, c); im.paste(cell, (n % cols * C, n // cols * C))
    ilgi.K = k0; grain(im); a = im.split()[3]; o = Image.new('RGBA', im.size, (255, 255, 255, 0)); o.putalpha(a); o.save(os.path.join(OUT, '글자.png'))
    h = Ai((0, 0, 0), S); out += [f'{c}{h.adv(c):.2f}' for c in al]; open(os.path.join(OUT, '글자.txt'), 'w', encoding='utf-8').write('\n'.join(out)); print('글자', len(al), '크기', W, HH)

def bits():
    r = random.Random(3)
    # 견출지. 그때 쓰던 빨간 테 두른 것
    im = Image.new('RGBA', (400, 168), (0, 0, 0, 0)); sh = Image.new('L', im.size, 0); ImageDraw.Draw(sh).rounded_rectangle([12, 14, 390, 158], 14, fill=120); s = Image.new('RGBA', im.size, (40, 24, 16, 0)); s.putalpha(sh.filter(ImageFilter.GaussianBlur(5))); im.alpha_composite(s); d = ImageDraw.Draw(im); d.rounded_rectangle([8, 6, 386, 150], 14, fill=(252, 250, 244, 255)); d.rounded_rectangle([20, 18, 374, 138], 8, outline=(214, 62, 56, 255), width=6); d.rounded_rectangle([31, 29, 363, 127], 4, outline=(214, 62, 56, 255), width=2); im.save(os.path.join(OUT, '견출지.png'))
    # 셀로판테이프. 톱니로 끊긴 끝
    im = Image.new('RGBA', (220, 72), (0, 0, 0, 0)); L = [(14 + (6 if i % 2 else 0), 4 + i * 4) for i in range(17)]; R = [(206 - (6 if i % 2 else 0), 68 - i * 4) for i in range(17)]; d = ImageDraw.Draw(im); d.polygon(L + R, fill=(236, 220, 164, 118)); [d.line([(20, y), (200, y)], fill=(255, 250, 226, 40), width=2) for y in (12, 20, 52)]; im.save(os.path.join(OUT, '테이프.png'))
    R = 110; S = int(R * ilgi.K * 2.5); im = Image.new('RGBA', (S, S), (0, 0, 0, 0)); dojang(im, '참', S / 2 / ilgi.K, S / 2 / ilgi.K, R, 6); im.save(os.path.join(OUT, '도장.png'))
book(); letters(); bits()
