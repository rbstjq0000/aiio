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
# ── 아이 글씨 ── 글꼴을 안 쓰고 자음 모음을 획으로 따로 써서 맞춤. 칸마다 크기랑 자리랑 기울기가 제멋대로라 삐뚤삐뚤함
CHO, JUNG = 'ㄱㄲㄴㄷㄸㄹㅁㅂㅃㅅㅆㅇㅈㅉㅊㅋㅌㅍㅎ', 'ㅏㅐㅑㅒㅓㅔㅕㅖㅗㅘㅙㅚㅛㅜㅝㅞㅟㅠㅡㅢㅣ'
JONG = ['', 'ㄱ', 'ㄲ', 'ㄱㅅ', 'ㄴ', 'ㄴㅈ', 'ㄴㅎ', 'ㄷ', 'ㄹ', 'ㄹㄱ', 'ㄹㅁ', 'ㄹㅂ', 'ㄹㅅ', 'ㄹㅌ', 'ㄹㅍ', 'ㄹㅎ', 'ㅁ', 'ㅂ', 'ㅂㅅ', 'ㅅ', 'ㅆ', 'ㅇ', 'ㅈ', 'ㅊ', 'ㅋ', 'ㅌ', 'ㅍ', 'ㅎ']
def _o(x, y, a, b, t0=-1.9, t1=6.9, n=16): return [(x + a * math.cos(t0 + t1 * i / n), y + b * math.sin(t0 + t1 * i / n)) for i in range(n + 1)]
JA = {      # 획마다 0~1 칸 안의 점. 여러 벌이면 그때그때 골라 씀
    'ㄱ': [[[(0, .12), (.5, .06), (.96, .10), (.92, .5), (.70, 1)]], [[(.02, .06), (.98, .14), (.80, .62), (.52, 1.02)]]], 'ㄱ아래': [[[(0, .12), (.55, .04), (1, .08), (.97, .5), (.95, 1)]]],
    'ㄴ': [[[(.06, 0), (.03, .5), (.05, .92), (.5, .95), (1, .84)]]], 'ㄷ': [[[(.04, .08), (.95, .02)], [(.06, .06), (.02, .5), (.06, .94), (.5, .98), (1, .88)]], [[(.95, .04), (.05, .10), (.02, .55), (.08, .95), (1, .92)]]],
    'ㄹ': [[[(.02, .06), (.55, .0), (.95, .04), (.90, .40), (.45, .48), (.05, .50), (.03, .92), (.5, .98), (1.02, .88)]], [[(0, .05), (.92, .02), (.86, .42), (.08, .52), (.06, .96), (1, .94)]]],
    'ㅁ': [[[(.06, .06), (.02, .5), (.08, .98)], [(.04, .08), (.95, .02), (.98, .5), (.92, .96)], [(.06, .94), (.95, .92)]], [[(.08, .04), (.04, .96), (.94, .94), (.98, .06), (.04, .08)]]],
    'ㅂ': [[[(.06, .0), (.04, .5), (.10, .98)], [(.94, .04), (.96, .5), (.90, 1.0)], [(.06, .48), (.94, .44)], [(.08, .94), (.92, .96)]]],
    'ㅅ': [[[(.50, .02), (.42, .42), (.0, 1.0)], [(.44, .42), (.70, .70), (1.02, .94)]], [[(.55, .0), (.36, .55), (.02, .92)], [(.40, .46), (1.0, 1.02)]]],
    'ㅇ': [[_o(.5, .5, .5, .48)], [_o(.5, .5, .46, .52, -1.4, 6.0)], [_o(.5, .52, .52, .44, -2.3, 7.2)]],
    'ㅈ': [[[(.04, .10), (.96, .04), (.56, .48), (.0, 1.0)], [(.52, .50), (1.0, .98)]], [[(0, .06), (1, .08)], [(.54, .08), (.40, .55), (.02, .98)], [(.44, .50), (1.0, 1.0)]]],
    'ㅊ': [[[(.40, -.16), (.62, -.10)], [(.04, .16), (.96, .12), (.55, .54), (.0, 1.0)], [(.52, .55), (1.0, .98)]]], 'ㅋ': [[[(0, .10), (.96, .06), (.90, .5), (.66, 1)], [(.06, .52), (.88, .44)]]], 'ㅋ아래': [[[(0, .10), (.98, .06), (.95, 1)], [(.06, .52), (.92, .46)]]],
    'ㅌ': [[[(.04, .06), (.95, .0)], [(.04, .50), (.88, .44)], [(.05, .04), (.02, .55), (.06, .95), (1, .88)]]], 'ㅍ': [[[(.0, .06), (1, .02)], [(.30, .06), (.34, .92)], [(.70, .06), (.64, .92)], [(-.02, .96), (1.02, .92)]]],
    'ㅎ': [[[(.36, -.10), (.64, -.06)], [(.02, .22), (.98, .16)], _o(.5, .68, .34, .32)]],
}
MO = {      # 모음. 세로 기둥 자리(x)나 가로 줄 자리에 맞춰 둔 획
    'ㅏ': [[(.22, 0), (.20, .5), (.22, 1)], [(.22, .50), (.98, .44)]], 'ㅑ': [[(.22, 0), (.20, 1)], [(.22, .34), (.95, .28)], [(.22, .64), (.98, .60)]], 'ㅓ': [[(.0, .50), (.76, .46)], [(.80, 0), (.78, .5), (.80, 1)]], 'ㅕ': [[(.0, .34), (.76, .30)], [(.02, .64), (.76, .60)], [(.80, 0), (.78, 1)]], 'ㅣ': [[(.50, 0), (.47, .5), (.50, 1)]],
    'ㅐ': [[(.14, .04), (.12, .96)], [(.14, .50), (.74, .46)], [(.78, 0), (.76, 1.02)]], 'ㅔ': [[(-.06, .50), (.36, .46)], [(.40, .06), (.38, .94)], [(.86, 0), (.84, 1.02)]], 'ㅒ': [[(.14, .04), (.12, .96)], [(.14, .36), (.74, .32)], [(.14, .62), (.74, .60)], [(.78, 0), (.76, 1)]], 'ㅖ': [[(-.06, .34), (.36, .32)], [(-.04, .64), (.36, .60)], [(.40, .06), (.38, .94)], [(.86, 0), (.84, 1.02)]],
    'ㅗ': [[(.50, 0), (.48, .80)], [(0, .92), (.5, .86), (1, .88)]], 'ㅛ': [[(.34, .06), (.36, .84)], [(.66, 0), (.64, .84)], [(0, .94), (1, .88)]], 'ㅜ': [[(0, .10), (.5, .04), (1, .08)], [(.52, .08), (.48, 1)]], 'ㅠ': [[(0, .10), (1, .06)], [(.32, .10), (.26, .96)], [(.68, .08), (.70, 1)]], 'ㅡ': [[(0, .54), (.5, .48), (1, .52)]],
}
SE, GA = 'ㅏㅑㅓㅕㅣㅐㅔㅒㅖ', 'ㅗㅛㅜㅠㅡ'; GYEOP = {'ㅘ': 'ㅗㅏ', 'ㅙ': 'ㅗㅐ', 'ㅚ': 'ㅗㅣ', 'ㅝ': 'ㅜㅓ', 'ㅞ': 'ㅜㅔ', 'ㅟ': 'ㅜㅣ', 'ㅢ': 'ㅡㅣ'}; SSANG = {'ㄲ': 'ㄱㄱ', 'ㄸ': 'ㄷㄷ', 'ㅃ': 'ㅂㅂ', 'ㅆ': 'ㅅㅅ', 'ㅉ': 'ㅈㅈ'}
def kan(c):      # 글자 하나를 (획들, 칸)으로. 칸은 왼, 위, 오른, 아래
    n = ord(c) - 0xAC00; a, b, f = CHO[n // 588], JUNG[n % 588 // 28], JONG[n % 28]; o = []
    def put(s, B, low=False):
        s = SSANG.get(s, s); w = (B[2] - B[0]) / len(s)
        for i, q in enumerate(s): o.append((q + '아래' if low and q + '아래' in JA else q, (B[0] + w * i + (.03 if i else 0), B[1], B[0] + w * (i + 1) - (.02 if i < len(s) - 1 else 0), B[3])))
    wide = b in 'ㅐㅔㅒㅖ'
    if b in SE: put(a, (.03, .05, .52, .46) if f else (.03, .16, .52, .80)); o.append((b, ((.58 if wide else .62), .0, (1.04 if wide else .98), .56) if f else ((.58 if wide else .62), .0, (1.06 if wide else 1.0), 1.0)))
    elif b in GA:
        put(a, (.20, .0, .82, .32) if f else (.18, .04, .82, .50), True); o.append((b, {'ㅡ': (.0, .36, 1, .56), 'ㅗ': (.0, .34, 1, .58), 'ㅛ': (.0, .34, 1, .58)}.get(b, (.0, .40, 1, .66)) if f else {'ㅡ': (.0, .56, 1, .96), 'ㅗ': (.0, .52, 1, .94), 'ㅛ': (.0, .52, 1, .94)}.get(b, (.0, .58, 1, 1.04))))
    else: g, s = GYEOP[b]; put(a, (.03, .02, .52, .32) if f else (.03, .06, .54, .46), True); o.append((g, (.0, .34, .60, .56) if f else (.0, .50, .62, .84))); o.append((s, (.64, .0, 1.04, .60) if f else (.66, .0, 1.06, 1.0)))
    if f: put(f, (.18, .68, .90, 1.02), True)
    return o
def dul(P, z):      # 꺾인 데를 둥글리면서 촘촘하게
    o = []
    for a, b in zip(P, P[1:]):
        n = max(3, int(math.dist(a, b) * z / 2.2))
        for k in range(n): t = k / n; t = t * t * (3 - 2 * t); o.append((a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t))
    o.append(P[-1]); q = []
    for i in range(len(o)): w = o[max(0, i - 3):i + 4] if 0 < i < len(o) - 1 else [o[i]]; q.append((sum(p[0] for p in w) / len(w), sum(p[1] for p in w) / len(w)))
    return q
class Ai(Hand):
    # wild 1이면 보통, 2면 엉망. mark에는 {틀린 글자|고친 글자}가 놓인 자리가 쌓임(빨간 펜이 씀). [나중에 까맣게 칠할 데]는 kkam에 줄마다 (왼쪽, 오른쪽, 밑줄)
    def __init__(s, *a, **k): super().__init__(*a, **k); s.mark = []; s.kkam = []; s.ing = False
    def adv(s, c): return .36 if c == ' ' else (.30 if c in '.,!' else .56 if c == '?' else .60) if not '가' <= c <= '힣' else .80 if JUNG[(ord(c) - 0xAC00) % 588 // 28] == 'ㅣ' else .94
    @staticmethod
    def bare(t): import re; return re.sub(r'\{([^|}]*)\|[^}]*\}', r'\1', t).replace('[', '').replace(']', '')
    def width(s, t): return sum(s.adv(c) * 1.10 + .02 for c in s.bare(t)) * s.size * s.tight
    def write(s, im, x, y, t, tilt=0):
        d = ImageDraw.Draw(im, 'RGBA'); r = s.r; W = s.wild; drift = r.gauss(0, 1.5 * W); tilt += r.gauss(0, .009 * W); x0 = x; i = 0; fix = None; big = 1; k0 = x
        while i < len(t):
            c = t[i]; i += 1
            if c == '[': s.ing = True; k0 = x; continue
            if c == ']': s.ing = False; s.kkam.append((k0, x, y)); continue
            if c == '{': fix = [x, y + drift + (x - x0) * tilt, None]; continue
            if c == '|' and fix: j = t.index('}', i); s.mark.append((fix[0], fix[1], x, t[i:j])); i = j + 1; fix = None; continue
            if c == ' ': x += s.size * s.tight * r.uniform(.20, .52); big = 1 + r.gauss(0, .07 * W); continue
            z = s.size * big * max(.70, min(1.34, 1 + r.gauss(-.02, .105 * W))); rot = r.gauss(-.02, .060 * W); sh = r.gauss(.02, .07 * W); drift = drift * .86 + r.gauss(0, 1.7 * W); oy = y + drift + (x - x0) * tilt; hard = r.uniform(.84, 1.16)
            if not '가' <= c <= '힣':
                S, adv = bone(c); L = [[(u, v - .06) for u, v in st] for st in S]; parts = [(L, (0, 0, 1, 1), True)]; wd = adv if c not in '.,' else .30
            else:
                parts = []; wd = s.adv(c)
                for q, B in kan(c):
                    jx, jy = r.gauss(0, .028 * W), r.gauss(0, .034 * W); kx, ky = 1 + r.gauss(0, .10 * W), 1 + r.gauss(0, .10 * W)
                    if q[0] == 'ㅇ': g = r.uniform(.86, 1.22); kx *= g; ky *= g
                    cx, cy = (B[0] + B[2]) / 2 + jx, (B[1] + B[3]) / 2 + jy; w, h = (B[2] - B[0]) * kx, (B[3] - B[1]) * ky; parts.append((r.choice(JA[q]) if q in JA else MO[q], (cx - w / 2, cy - h / 2, cx + w / 2, cy + h / 2), False))
            for L, B, raw in parts:
                pr = r.gauss(0, .055 * W)
                for st in L:
                    P = [(B[0] + (B[2] - B[0]) * u, B[1] + (B[3] - B[1]) * v) for u, v in st]; P = [(u + r.gauss(0, .012 * W), v + r.gauss(0, .012 * W)) for u, v in P] if not raw else P
                    if not raw and len(P) < 9: ex = r.uniform(-.04, .07) * W; a, b = P[-2], P[-1]; n = math.dist(a, b) or 1; P[-1] = (b[0] + (b[0] - a[0]) / n * ex, b[1] + (b[1] - a[1]) / n * ex)
                    P = dul(P, z) if not raw else P; cx, cy = (B[0] + B[2]) / 2, (B[1] + B[3]) / 2; o = []; ph = r.uniform(0, 6)
                    for k, (u, v) in enumerate(P):
                        du, dv = u - cx, v - cy; u, v = cx + du * math.cos(pr) - dv * math.sin(pr), cy + du * math.sin(pr) + dv * math.cos(pr); u += .008 * W * math.sin(k * .22 + ph); v += .008 * W * math.sin(k * .19 + ph * 2); v -= .88; u += -v * sh; o.append((x + (u * math.cos(rot) - v * math.sin(rot)) * z * (wd / .94 if not raw else 1), oy + (u * math.sin(rot) + v * math.cos(rot)) * z))
                    n = len(o)
                    for k in range(n - 1):
                        q = k / max(1, n - 1); w = s.w * K * hard * (1.16 - .46 * q * q) * r.uniform(.90, 1.10); a, b = o[k], o[k + 1]; col = s.c + (r.randrange(190, 246) if s.grain else 240,); d.line([(a[0] * K, a[1] * K), (b[0] * K, b[1] * K)], fill=col, width=max(1, round(w))); e = w * .48; d.ellipse([b[0] * K - e, b[1] * K - e, b[0] * K + e, b[1] * K + e], fill=col)
            x += wd * z * s.tight * r.uniform(1.0, 1.16) + z * .03 if '가' <= c <= '힣' else wd * z * s.tight * r.uniform(.9, 1.1)
        if s.ing: s.kkam.append((k0, x, y))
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
ME = lambda s: Ai(PEN, 45, .95, 0, 3.0, s)
SAM = lambda s: Hand(RED, 33, .55, .16, 2.4, s, False, .93)
HY = lambda s: Ai(BLUE, 27, .5, 0, 1.9, s, False, .98)
DB = lambda s: Ai((52, 48, 54), 41, 1.45, 0, 4.2, s)      # 덕배. 크고 꾹꾹 눌러 씀
def wrap(h, t, w):
    o = []; now = ''
    for q in t.split(' '):
        n = (now + ' ' + q) if now else q
        if h.width(n) > w and now: o.append(now); now = q
        else: now = n
    return o + [now]
MARK = {}
# 선생님 도장. 고무도장에 보라색 잉크. 그때 것처럼 동그란 테 위쪽에 글씨가 둥글게 들어가고 안에 애들 얼굴. 제일 좋은 것만 테가 꽃 모양
VIO = (100, 60, 150)
def dojang(im, kind, cx, cy, R, seed):
    r = random.Random(seed * 5 + 3); Q = 4; S = int(R * K * 2.3) * Q; m = Image.new('L', (S, S), 0); d = ImageDraw.Draw(m); c = S / 2; u = R * K * Q
    def disc(x, y, a, v): d.ellipse([c + x * u - a * u, c + y * u - a * u, c + x * u + a * u, c + y * u + a * u], fill=v)
    def ring(x, y, a, w): disc(x, y, a + w / 2, 255); disc(x, y, a - w / 2, 0)
    def ln(P, w): P = [(c + x * u, c + y * u) for x, y in P]; d.line(P, fill=255, width=int(w * u), joint='curve'); [d.ellipse([x - w * u / 2, y - w * u / 2, x + w * u / 2, y + w * u / 2], fill=255) for x, y in (P[0], P[-1])]
    if kind == '참':
        for e, v in ((0, 255), (.048, 0)):
            disc(0, 0, .86 - e, v)
            for i in range(12): t = i * math.pi / 6 + .26; disc(.80 * math.cos(t), .80 * math.sin(t), .225 - e, v)
        ring(0, 0, .80, .028)
    else: ring(0, 0, .97, .05); ring(0, 0, .86, .022)
    w = {'참': '참 잘했어요', '보통': '잘했어요', '노력': '좀더 노력하세요'}[kind]; f = ImageFont.truetype(FONT, int(u * (.31 if kind != '노력' else .25))); L = [f.getlength(q) * (.55 if q == ' ' else 1.06) / u for q in w]; rad = .56 if kind != '노력' else .60; a = -math.pi / 2 - sum(L) / rad / 2
    for q, l in zip(w, L):
        t = a + l / rad / 2; a += l / rad
        if q == ' ': continue
        g = Image.new('L', (int(u * .5), int(u * .5)), 0); ImageDraw.Draw(g).text((u * .25, u * .25), q, font=f, fill=255, anchor='mm', stroke_width=int(u * .013), stroke_fill=255); g = g.rotate(-math.degrees(t) - 90, resample=Image.BICUBIC); m.paste(255, (int(c + rad * math.cos(t) * u - u * .25), int(c + rad * math.sin(t) * u - u * .25)), g)
    def head(x, y, a, who, mood):
        ring(x, y, a, .034)
        if who == '남':      # 챙 달린 모자
            d.pieslice([c + (x - a * 1.06) * u, c + (y - a * 1.12) * u, c + (x + a * 1.06) * u, c + (y + a * .72) * u], 180, 360, fill=255); ln([(x - a * 1.36, y - a * .20), (x + a * .2, y - a * .22)], .05); d.pieslice([c + (x - a * .34) * u, c + (y - a * .96) * u, c + (x + a * .34) * u, c + (y - a * .30) * u], 0, 360, fill=0)
        elif who == '여':      # 단발에 앞머리
            d.pieslice([c + (x - a * 1.12) * u, c + (y - a * 1.12) * u, c + (x + a * 1.12) * u, c + (y + a * .70) * u], 180, 360, fill=255); [d.rounded_rectangle([c + (x + s * a * 1.0 - a * .17) * u, c + (y - a * .30) * u, c + (x + s * a * 1.0 + a * .17) * u, c + (y + a * .62) * u], int(a * .12 * u), fill=255) for s in (-1, 1)]
        else: [ln([(x + s * a * .5, y - a * 1.0), (x + s * a * .3, y - a * .72)], .034) for s in (-1, 0, 1)]
        for s in (-1, 1): ln([(x + s * a * .40, y + a * .02), (x + s * a * .40, y + a * .20)], .046)
        if mood: ln([(x - a * .36, y + a * .44), (x - a * .16, y + a * .60), (x + a * .16, y + a * .60), (x + a * .36, y + a * .44)], .036)
        else: ln([(x - a * .30, y + a * .66), (x - a * .1, y + a * .52), (x + a * .1, y + a * .62), (x + a * .30, y + a * .50)], .036); [ln([(x + s * a * .62, y - a * .30), (x + s * a * .24, y - a * .16)], .034) for s in (-1, 1)]; [ln([(x + a * (1.24 + .22 * i), y - a * (.42 - .3 * i)), (x + a * (1.32 + .22 * i), y - a * (.18 - .3 * i))], .046) for i in (0, 1)]
    if kind == '참': head(-.255, .235, .235, '남', True); head(.275, .235, .235, '여', True)
    elif kind == '보통': head(0, .19, .31, '여', True)
    else: head(-.03, .27, .29, '민', False)
    m = m.rotate(r.uniform(-15, 13), resample=Image.BICUBIC).resize((S // Q, S // Q), Image.LANCZOS); z = m.size[0]
    # 잉크가 고르게 안 묻음. 한쪽이 흐리고 군데군데 빠짐
    n1 = Image.effect_noise((z, z), 90).filter(ImageFilter.GaussianBlur(.9)); n2 = Image.effect_noise((max(2, z // 26), max(2, z // 26)), 120).resize((z, z), Image.BICUBIC); t = r.uniform(0, 6.28); p, q1, q2 = m.load(), n1.load(), n2.load()
    for y in range(z):
        for x in range(z):
            if p[x, y]: side = .5 + ((x / z - .5) * math.cos(t) + (y / z - .5) * math.sin(t)); k = .62 + .5 * side + (q1[x, y] - 128) / 150 + (q2[x, y] - 128) / 300; p[x, y] = int(p[x, y] * max(.10, min(.94, k)))
    o = Image.new('RGBA', (z, z), VIO + (0,)); o.putalpha(m); im.alpha_composite(o, (int(cx * K - z / 2), int(cy * K - z / 2)))
def nalssi(im, t, n):      # 날씨 칸. 할 말이 많으면 글씨를 줄여서 욱여넣음. "해무리"라고 적으면 해랑 동그라미를 그림
    ring = '해무리' in t; t = t.replace('해무리', '').strip(' ,'); h = Ai(PEN, 40, .9, 0, 3.0, n * 7 + 3); wide = h.width(t); room = 186
    if wide <= room: x = h.write(im, 546, 85, t)
    elif wide <= room * 1.5: h.size = 40 * room / wide; h.w = 2.8; x = h.write(im, 544, 83, t)
    else:
        w = t.split(' '); i = min(range(1, len(w)), key=lambda i: abs(len(' '.join(w[:i])) - len(' '.join(w[i:])))) if len(w) > 1 else 1; L = [' '.join(w[:i]), ' '.join(w[i:])]; h.size = min(27, 27 * room / max(1, max(Ai(PEN, 27, .9, 0, 3, 1).width(q) for q in L))); h.w = 2.6; [h.write(im, 544, 68 + 29 * j, q) for j, q in enumerate(L)]; x = 730
    if ring:
        q = ImageDraw.Draw(im, 'RGBA'); r = random.Random(n + 40); cx, cy = x + 42, 72; s = oval(cx, cy, 9, 9, 14); shade(im, s, (250, 110, 60), r, 190, 4); pen(q, s, (240, 90, 50), 2.6, r, .4); [pen(q, [(cx + 13 * math.cos(a), cy + 13 * math.sin(a)), (cx + 18 * math.cos(a), cy + 18 * math.sin(a))], (250, 110, 60), 2.6, r, .3) for a in (.2, 1.2, 2.3, 3.3, 4.3, 5.4)]; pen(q, oval(cx, cy, 27, 25, 26), (230, 120, 70), 2.8, r, .7); pen(q, oval(cx, cy, 30, 28, 26), (120, 150, 210), 2.2, r, .7)
def body(n, d):      # 날짜 칸이랑 본문. 씨앗이 정해져 있어서 다시 불러도 글자 자리가 똑같음
    im = page(); h = ME(n * 31 + 1); a = d.get('날', '0 0 월').split(); h2 = Ai(PEN, 40, .9, 0, 3.0, n * 7); h2.write(im, 124 - h2.width(a[0]) / 2, 85, a[0]); h2.write(im, 236 - h2.width(a[1]) / 2, 85, a[1]); h2.write(im, 352 - h2.width(a[2]) / 2, 85, a[2]); nalssi(im, d.get('날씨', ''), n); y = 1
    for para in d['글'].split('/'):
        for q in wrap(h, para.strip(), PW - 104): h.write(im, 50, TOP + GAP * y - 9, q, h.r.uniform(-.006, .004)); y += 1
    return im, h, y
BIG = {1: 4}      # 가까이 들여다볼 쪽은 이만큼 크게 그린 다음 줄임. 큰 것은 KEUN 폴더에 따로 남김
def day(n, d):
    if '글' in d:
        global K; k0 = K; K = k0 * BIG.get(n, 1); im, h, y = body(n, d); f = DRAW.get(n); MARK[n] = h.mark
        if f: f(im, TOP + GAP * (y - 1) + 26, random.Random(n))
        K = k0
        if n in BIG:
            if os.environ.get('KEUN'): im.save(os.path.join(os.environ['KEUN'], f'큰일기{n}.png'))
            im = im.resize((int(PW * K), int(PH * K)), Image.LANCZOS)
        grain(im).save(os.path.join(OUT, f'일기{n}.png')); print(n, '일기', y - 1, '줄')
    if '빨강' in d:
        im = page(); h = SAM(n * 13 + 2); L = wrap(h, d['빨강'], PW - 270); y = PH - 40 - 46 * (len(L) - 1)
        for i, q in enumerate(L): h.write(im, 56, y + 46 * i, q, -.012)
        q = ImageDraw.Draw(im, 'RGBA'); r = random.Random(n + 9)
        for x0, y, x1, w in MARK.get(n, []):      # 틀린 글자에 줄을 긋고 위에 고쳐 써 줌
            pen(q, [(x0 - 3, y - 13), (x1 + 3, y - 19)], RED, 2.6, r, .5); g2 = SAM(n * 7 + 1); g2.size = 25; g2.write(im, (x0 + x1) / 2 - g2.width(w) / 2, y - 37, w)
        im.save(os.path.join(OUT, f'빨강{n}.png')); s = page(); dojang(s, d.get('도장', '참'), PW - 112, PH - 100, 77, n); s.crop([int(v * K) for v in (PW - 208, PH - 196, PW - 16, PH - 4)]).save(os.path.join(OUT, f'도장{n}.png'))      # 도장은 게임에서 꾹 찍으니 따로. 가운데가 (PW - 112, PH - 100), 한 변 192
    im = page(); h = ME(n * 17 + 5); q = ImageDraw.Draw(im, 'RGBA'); r = random.Random(n * 5); t = d.get('회사', ''); x = 126
    for part in t.split('|'):      # 앞에 -가 붙으면 줄을 긋고 고쳐 씀
        cut = part.startswith('-'); part = part.lstrip('-'); x2 = Ai(PEN, 50, .95, 0, 3.4, n * 3 + len(part)).write(im, x, 112, part)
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

def read():
    days = {}; now = None
    for s in open(os.environ.get('ILGI', os.path.join(RES, '일기.txt')), encoding='utf-8-sig').read().splitlines():
        s = s.strip()
        if not s or s[0] == '#': continue
        if s.startswith('=='): now = int(s[2:].strip()); days[now] = {}
        else: a, b = s.split(':', 1); days[now][a.strip()] = b.strip()
    return days
if __name__ == '__main__':
    days = read(); want = [int(v) for v in sys.argv[2:]]
    if not want: desk(); book(); nums(); cover()
    for n in days:
        if not want or n in want: day(n, days[n])
