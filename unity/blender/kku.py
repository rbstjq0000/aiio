# 꾸미는 것들(모자, 안경, 등에 메는 것, 얼굴 장난). 블렌더 없이 셈으로 모양을 만듦: python -X utf8 blender/kku.py  (unity 폴더에서)
# 나가는 것: Assets/Resources/Kku/kku.bytes(모양), kku_C.png(색), kku_S.png(그늘), kku_M.png(빨강은 고른 색으로 칠할 데, 노랑은 그 색을 조금 어둡게), nat_*.png(얼굴에 그리는 것)
# 자리는 뼈 기준 미터. X 오른쪽, Y 위, Z 앞(얼굴 쪽). 머리 것은 머리뼈, 등 것은 가슴뼈가 0. 몸 크기는 folk.py랑 kids.py의 숫자에서 따옴
import math, os, random, struct, json
from math import sin, cos, pi
from PIL import Image, ImageDraw, ImageFilter, ImageFont
OUT = 'Assets/Resources/Kku/'; os.makedirs(OUT, exist_ok=True); TAU = 2 * pi
HC = (0, .180, .008); RX, RY, RZ = .1212, .1384, .1187      # 머리통 한가운데랑 반지름
EY, EZ, EX = .1165, .137, .0498      # 눈 높이, 안경 앞뒤, 눈 사이 반

# ── 그림 한 장 ── 이름: (x, y, w, h). 1024 안에서
N = 1024; C = Image.new('RGB', (N, N), '#ffffff'); M = Image.new('RGB', (N, N), '#000000'); dc, dm = ImageDraw.Draw(C), ImageDraw.Draw(M); REG = {}; _sx = [0]
def saek(n, c, m='#000000'):
    i = _sx[0]; _sx[0] += 1; x, y = i % 16 * 32, i // 16 * 32; dc.rectangle((x, y, x + 31, y + 31), fill=c); dm.rectangle((x, y, x + 31, y + 31), fill=m); REG[n] = (x + 12, y + 12, 8, 8)
R_, Y_ = '#ff0000', '#ffff00'
for a in (('t', '#ffffff', R_), ('td', '#cccccc', Y_), ('hin', '#fbf6ea'), ('kka', '#2c262c'), ('geum', '#f2bd3c'), ('geumd', '#c98a24'), ('ppal', '#dc3b34'), ('pa', '#3f78d8'), ('no', '#ffd84a'), ('yang', '#e9c65c'), ('yangd', '#c19a38'), ('sal', '#f0b28c'), ('hoe', '#9aa0a8'), ('geom', '#3b3440'), ('haneul', '#9fdcf6'), ('suri', '#d8402f'), ('subh', '#eef3cf'), ('gal', '#9b6a3e'), ('mang', '#e6f3e2'), ('eun', '#cfd6dc'), ('chorok', '#3f9a54')): saek(*a)
_reg = [0, 96, 0]
def pan(n, w, h):
    x, y, hh = _reg
    if x + w > N: x, y, hh = 0, y + hh + 4, 0
    _reg[:] = [x + w + 4, y, max(hh, h)]; REG[n] = (x, y, w, h); return x, y
def put(n, c, m): x, y = pan(n, *c.size); C.paste(c, (x, y)); M.paste(m, (x, y))
def two(w, h, c='#ffffff', m=R_): a, b = Image.new('RGB', (w * 3, h * 3), c), Image.new('RGB', (w * 3, h * 3), m); return a, b, ImageDraw.Draw(a), ImageDraw.Draw(b), lambda: (a.resize((w, h), Image.LANCZOS), b.resize((w, h), Image.LANCZOS))
def geul(s): return ImageFont.truetype('C:/Windows/Fonts/malgunbd.ttf', s)
# 야구모자 여섯 쪽 박음질
a, b, da, db, f = two(384, 96)
for k in range(7): db.line((k * 192, 0, k * 192, 288), fill=Y_, width=9)
db.line((0, 276, 1152, 276), fill=Y_, width=16); put('jjok', *f())
# 두건 물방울이랑 꽃무늬
a, b, da, db, f = two(256, 160); r = random.Random(3)
for j in range(7):
    for i in range(11):
        x, y = i * 70 + (35 if j % 2 else 0), j * 74 + 20; q = 11 if (i + j) % 2 else 6
        da.ellipse((x - q, y - q, x + q, y + q), fill='#fffaf0'); db.ellipse((x - q, y - q, x + q, y + q), fill='#000000')
        if q > 8:
            for t in range(6): u, v = x + 21 * cos(t * TAU / 6), y + 21 * sin(t * TAU / 6); [d.ellipse((u - 4, v - 4, u + 4, v + 4), fill=c) for d, c in ((da, '#fffaf0'), (db, '#000000'))]
put('dugeon', *f())
# 보자기. 굵은 테두리랑 꽃
a, b, da, db, f = two(256, 256)
for d, c in ((da, '#fff3dc'), (db, '#000000')): d.rectangle((40, 40, 727, 727), outline=c, width=12); d.rectangle((70, 70, 697, 697), outline=c, width=5)
for (x, y, s) in ((384, 384, 1.5), (190, 190, .8), (578, 190, .8), (190, 578, .8), (578, 578, .8)):
    for d, c in ((da, '#fff3dc'), (db, '#000000')):
        for t in range(6): u, v = x + 52 * s * cos(t * TAU / 6), y + 52 * s * sin(t * TAU / 6); d.ellipse((u - 32 * s, v - 32 * s, u + 32 * s, v + 32 * s), fill=c)
    da.ellipse((x - 26 * s, y - 26 * s, x + 26 * s, y + 26 * s), fill='#ffc93c')
put('bojagi', *f())
# 수박 껍질
a, b, da, db, f = two(384, 128, '#58a845', '#000000')
for k in range(9):
    P = [(k * 128 + 22 * sin(j * 1.9 + k * 2.1) + (13 if j % 2 else -13), j * 32) for j in range(13)]; da.line(P, fill='#1f5a30', width=46, joint='curve'); [da.ellipse((x - 24, y - 24, x + 24, y + 24), fill='#1f5a30') for x, y in P]
put('subak', *f())
# 고깔 줄무늬
a, b, da, db, f = two(192, 128)
for k in range(-6, 8):
    P = [(k * 192, 384), (k * 192 + 96, 384), (k * 192 + 96 + 330, 0), (k * 192 + 330, 0)]; da.polygon(P, fill='#fffaf0'); db.polygon(P, fill='#000000')
put('gokkal', *f())
# 뱅글뱅글 도는 두꺼운 안경알
a, b, da, db, f = two(128, 128, '#f4fbff', '#000000'); P = []
for k in range(240): q = k / 240; P.append((192 + 176 * q * cos(q * TAU * 3.6), 192 + 176 * q * sin(q * TAU * 3.6)))
da.line(P, fill='#4a5866', width=15, joint='curve'); put('baeng', *f())
# 까만 안경알에 빛 두 줄, 셀로판 안경 빨강이랑 파랑
def al(n, c, te, hi, w=128, h=96):
    a, b, da, db, f = two(w, h, te, '#000000'); da.rounded_rectangle((33, 33, w * 3 - 34, h * 3 - 34), 42, fill=c)
    for x0, ww in ((96, 34), (150, 14)): da.polygon([(x0 + 66, 46), (x0 + 66 + ww, 46), (x0 + ww - 20, h * 3 - 48), (x0 - 20, h * 3 - 48)], fill=hi)
    put(n, *f())
al('seon', '#26222c', '#26222c', '#77727f'); al('celr', '#e0352f', '#fbf6ea', '#f58a80'); al('celb', '#2f6fe0', '#fbf6ea', '#8ab4fa')
# 신문지. 있던 그림을 줄여서 씀
im = Image.open('Assets/Ui/sinmun.png').convert('RGB'); k = min(im.size); im = im.crop((0, 0, k, k)).resize((384, 384), Image.LANCZOS); put('sinmun', im, Image.new('RGB', im.size))
# 번호표, 이름표
def pyo(n, s, bg, fg, sz=90):
    a, b, da, db, f = two(64, 64, bg, '#000000'); da.text((96, 92), s, font=geul(sz), fill=fg, anchor='mm'); put(n, *f())
pyo('chil', '7', '#fbf6ea', '#dc3b34', 150)
a, b, da, db, f = two(96, 64, '#fbf6ea', '#000000'); da.rectangle((10, 10, 277, 181), outline='#3f78d8', width=8); [da.line((40, y, 240, y), fill='#5a5560', width=7) for y in (70, 110)]; da.line((40, 148, 170, 148), fill='#5a5560', width=7); put('ireum', *f())


# ── 모양 ──
def sub(a, b): return (a[0] - b[0], a[1] - b[1], a[2] - b[2])
def add(a, b, k=1): return (a[0] + b[0] * k, a[1] + b[1] * k, a[2] + b[2] * k)
def crs(a, b): return (a[1] * b[2] - a[2] * b[1], a[2] * b[0] - a[0] * b[2], a[0] * b[1] - a[1] * b[0])
def dot(a, b): return a[0] * b[0] + a[1] * b[1] + a[2] * b[2]
def nrm(a): L = math.sqrt(dot(a, a)) or 1; return (a[0] / L, a[1] / L, a[2] / L)
def lrp(a, b, t): return tuple(x + (y - x) * t for x, y in zip(a, b))
class Mo:
    def __init__(s): s.p, s.n, s.u, s.t, s.kk, s.k0 = [], [], [], [], [], 0
    def kkeun(s, j):      # 여기까지가 한 덩어리. 1 몸에 감기는 끈, 2 가슴에 얹히는 것, 3 등에 얹히는 것
        s.kk.append((j, s.k0, len(s.p) - s.k0)); s.k0 = len(s.p)
    def deo(s, P, T, U, smooth=None):      # 한 덩어리. 바깥이 앞이 되게 뒤집어 맞춤. U는 꼭짓점마다 (이름, u, v)
        vol = sum(dot(P[a], crs(P[b], P[c])) for a, b, c in T)
        if vol < 0: T = [(a, c, b) for a, b, c in T]
        W = {}; key = [tuple(round(x * 2e4) for x in p) + ((smooth[i],) if smooth else ()) for i, p in enumerate(P)]
        for a, b, c in T:
            q = crs(sub(P[b], P[a]), sub(P[c], P[a]))
            for i in (a, b, c): W[key[i]] = add(W.get(key[i], (0, 0, 0)), q)
        o = len(s.p); s.p += P; s.n += [nrm(W.get(k, (0, 1, 0))) for k in key]; s.t += [(a + o, b + o, c + o) for a, b, c in T]
        for n, u, v in U: x, y, w, h = REG[n]; s.u.append(((x + .5 + u * (w - 1)) / N, 1 - (y + .5 + (1 - v) * (h - 1)) / N))
    def grid(s, f, nu, nv, reg, closed=False, uv=None, cap=(None, None)):      # 속이 찬 덩어리. u로 한 바퀴 돌고 v로 쌓음. cap이면 끝을 막음
        P, U, T = [], [], []; uv = uv or (lambda u, v: (u, v))
        for j in range(nv + 1):
            for i in range(nu + 1): P.append(tuple(f(i / nu % 1 if closed else i / nu, j / nv))); U.append((reg, *uv(i / nu, j / nv)))
        for j in range(nv):
            for i in range(nu): a = j * (nu + 1) + i; T += [(a, a + 1, a + nu + 2), (a, a + nu + 2, a + nu + 1)]
        for e, c in enumerate(cap):
            if c is None: continue
            j = e * nv; o = len(P); ring = [P[j * (nu + 1) + i] for i in range(nu)]; m = tuple(sum(q[k] for q in ring) / nu for k in range(3)); P.append(m); U.append((c, .5, .5)); P += ring; U += [(c, .5 + .5 * cos(i / nu * TAU), .5 + .5 * sin(i / nu * TAU)) for i in range(nu)]
            for i in range(nu): q = (o, o + 1 + i, o + 1 + (i + 1) % nu); T.append(q if e else (q[0], q[2], q[1]))
        s.deo(P, T, U)
    def pan(s, f, nu, nv, reg, th=.003, uv=None, back=None):      # 얇은 판. 앞뒤랑 옆면까지
        uv = uv or (lambda u, v: (u, v)); G = [[tuple(f(i / nu, j / nv)) for i in range(nu + 1)] for j in range(nv + 1)]; P, U, S, T = [], [], [], []; W = nu + 1
        def nn(i, j): a, b = G[j][min(nu, i + 1)], G[j][max(0, i - 1)]; c, d = G[min(nv, j + 1)][i], G[max(0, j - 1)][i]; return nrm(crs(sub(a, b), sub(c, d)))
        for k, e in ((0, .5), (1, -.5)):
            for j in range(nv + 1):
                for i in range(W): P.append(add(G[j][i], nn(i, j), th * e)); U.append((reg if not k else back or reg, *uv(i / nu, j / nv))); S.append(k)
        L = W * (nv + 1)
        for j in range(nv):
            for i in range(nu): a = j * W + i; T += [(a, a + 1, a + W + 1), (a, a + W + 1, a + W)]; a += L; T += [(a, a + W + 1, a + 1), (a, a + W, a + W + 1)]
        E = [j * W for j in range(nv, -1, -1)] + list(range(1, W)) + [j * W + nu for j in range(1, nv + 1)] + [nv * W + i for i in range(nu - 1, 0, -1)]; o = len(P); m = len(E)
        for k in (0, 1):
            for i in E: P.append(P[i + k * L]); U.append(U[i]); S.append(2)
        for i in range(m): a, b = o + i, o + (i + 1) % m; T += [(a, b + m, b), (a, a + m, b + m)]
        s.deo(P, T, U, S)
    def tube(s, P, r, reg, n=8, flat=1, seg=None, closed=False, ups=None):      # 줄. r은 수나 t를 받는 것. flat은 위쪽 눌림
        P = gok(P, seg or 1) if seg else P; m = len(P) - 1; R = r if callable(r) else (lambda t: r); F = []; up = None
        for i in range(m + 1):
            a, b = P[max(0, i - 1)], P[min(m, i + 1)]
            if closed and i in (0, m): a, b = P[m - 1], P[1]
            d = nrm(sub(b, a)); q = ups(i / m) if ups else up or ((0, 1, 0) if abs(d[1]) < .9 else (1, 0, 0)); x = nrm(crs(d, q)); up = crs(x, d); F.append((x, up))
        def f(u, v): i = round(v * m); x, y = F[i]; k = R(v); return add(add(P[i], x, cos(u * TAU) * k), y, sin(u * TAU) * k * flat)
        s.grid(f, n, m, reg, True, cap=(None, None) if closed else (reg, reg))
    def gong(s, c, r, reg, nu=18, nv=12, bump=None):
        r = r if isinstance(r, tuple) else (r, r, r)
        def f(u, v): th = (.0001 + v * .9998) * pi; a = u * TAU; k = bump(a, th) if bump else 1; return (c[0] + r[0] * k * sin(th) * sin(a), c[1] + r[1] * k * cos(th), c[2] + r[2] * k * sin(th) * cos(a))
        s.grid(f, nu, nv, reg, True)
    def dolli(s, prof, reg, n=40, uv=None, k=lambda a, t: 1):      # 돌림판. prof는 (반지름, 높이)
        m = len(prof) - 1
        def f(u, v): r, y = prof[round(v * m)]; a = u * TAU; r *= k(a, v); return (r * sin(a), y, r * cos(a))
        s.grid(f, n, m, reg, True, uv)
    def gwa(s, f):      # 옮기기
        q0 = f((0, 0, 0)); x, y, z = (sub(f(e), q0) for e in ((1, 0, 0), (0, 1, 0), (0, 0, 1))); s.p = [f(p) for p in s.p]; s.n = [nrm(sub(f(n), q0)) for n in s.n]
        if dot(crs(x, y), z) < 0: s.t = [(a, c, b) for a, b, c in s.t]      # 거울처럼 뒤집는 옮기기면 앞뒤도 뒤집음
        return s
    def hap(s, o): k = len(s.p); s.p += o.p; s.n += o.n; s.u += o.u; s.t += [tuple(i + k for i in t) for t in o.t]; return s
def gok(P, n):      # 부드럽게 잇기
    o = []; L = len(P)
    for i in range(L - 1):
        a, b, c, d = P[max(0, i - 1)], P[i], P[i + 1], P[min(L - 1, i + 2)]
        for j in range(n): t = j / n; o.append(tuple(.5 * (2 * b[k] + (c[k] - a[k]) * t + (2 * a[k] - 5 * b[k] + 4 * c[k] - d[k]) * t * t + (3 * b[k] - a[k] - 3 * c[k] + d[k]) * t ** 3) for k in range(len(b))))
    return o + [tuple(P[-1])]
def rot(x=0, y=0, z=0, at=(0, 0, 0)):
    x, y, z = (math.radians(q) for q in (x, y, z)); cx, sx, cy, sy, cz, sz = cos(x), sin(x), cos(y), sin(y), cos(z), sin(z)
    def f(p): a, b, c = p; a, b = a * cz - b * sz, a * sz + b * cz; b, c = b * cx - c * sx, b * sx + c * cx; a, c = a * cy + c * sy, -a * sy + c * cy; return (a + at[0], b + at[1], c + at[2])
    return f
def nemo(m, c, w, h, d, r, reg, n=5, front=None):      # 모서리 둥근 상자
    def f(u, v):
        th = (.0001 + v * .9998) * pi; a = u * TAU; q = (sin(th) * sin(a), cos(th), sin(th) * cos(a)); sg = lambda x, e: math.copysign(abs(x) ** e, x); e = .22; return (c[0] + w / 2 * sg(sin(a), e) * sg(sin(th), e), c[1] + h / 2 * sg(cos(th), e), c[2] + d / 2 * sg(cos(a), e) * sg(sin(th), e))
    m.grid(f, 32, 18, reg, True)
def tti(m, P, w, reg, ups, th=.004, seg=6):      # 납작한 끈. ups(t)는 바깥쪽
    P = gok(P, seg); k = len(P) - 1
    def f(u, v): i = round(v * k); d = nrm(sub(P[min(k, i + 1)], P[max(0, i - 1)])); x = nrm(crs(d, ups(i / k))); return add(P[i], x, (u - .5) * w)
    m.pan(f, 3, k, reg, th)
DA = []      # (이름, 모양, 어디 0 머리 1 가슴, 눌림 (x, y, z, 반지름, 높이 몫, 앞뒤 기울기))
def na(n, m, bone=0, bag=(0, 0, 0, 0, 1, 0)): DA.append((n, m, bone, bag)); print(n, len(m.p), len(m.t))


# ── 모자 ──
def dome(R, H, e=.80, n=14): return [(R * cos(t) ** e if t < pi / 2 - .001 else .0001, H * sin(t)) for t in (i / n * pi / 2 for i in range(n + 1))]
def yagu(dwi):
    m = Mo(); R, H = .1385, .128; A0 = .50
    def f(u, v):
        a = u * TAU; b = abs(a - pi); v0 = .40 * math.sqrt(max(0, 1 - (b / A0) ** 2)) if b < A0 else 0; t = (v0 + (1 - v0) * v) * pi / 2; r = R * max(.0001, cos(t)) ** .80 * (1 - .012 * abs(cos(3 * a)) ** 10 * sin(2 * t)); return (r * sin(a), H * sin(t), r * cos(a))
    m.grid(f, 72, 16, 'jjok', True); m.gong((0, H + .001, 0), (.009, .006, .009), 'td', 12, 8)
    m.tube([(R * sin(a), .004, R * cos(a)) for a in [pi - A0 - .04 + i / 12 * (2 * A0 + .08) for i in range(13)]], .0085, 't', 8, .45, ups=lambda t: (0, 1, 0))
    def brim(u, v): w = (u - .5) * 2; a = w * 1.16; x, z = R * sin(a), R * cos(a); L = .082 * cos(w * 1.36) ** .62; return (x * (1 + .05 * v), .002 - .010 * v - .030 * w * w * (.35 + .65 * v), z - .004 + (L + .004) * v)
    m.pan(brim, 26, 9, 't', .0050, back='td'); m.pan(lambda u, v: (lambda a, t: (R * 1.008 * sin(a) * cos(t) ** .8, H * 1.01 * sin(t), R * 1.012 * cos(a) * cos(t) ** .8))((u - .5) * .44, .30 + .52 * v), 6, 6, 'chil', .003, uv=lambda u, v: (1 - u, v))
    if dwi: m.gwa(rot(y=180)); g = rot(x=7, at=(0, .204, .004))
    else: g = rot(x=-7, at=(0, .206, .006))
    na('거꾸로모자' if dwi else '야구모자', m.gwa(g), bag=(0, .204, .005, .1340, 1.09, 7 if dwi else -7))
yagu(False); yagu(True)
m = Mo(); R = .140; m.dolli([(R, 0), (R * .995, .02), (.131, .060), (.120, .098), (.112, .112), (.096, .119), (.05, .121), (.0001, .121)], 't', 48); m.dolli([(.1425, .004), (.1420, .024), (.1385, .026)], 'td', 48)
m.grid(lambda u, v: (lambda a, k: ((R - .004 + .060 * k) * sin(a), .006 - .046 * k ** 1.15 + .005 * sin(3 * a + .6) * k, (R - .004 + .062 * k) * cos(a)))(u * TAU, v), 60, 8, 't', True); m.grid(lambda u, v: (lambda a, k: ((R - .004 + .060 * k) * sin(a), .002 - .046 * k ** 1.15 + .005 * sin(3 * a + .6) * k - .001, (R - .004 + .062 * k) * cos(a)))(u * TAU, 1 - v), 60, 8, 'td', True)
m.tube([(.196 * sin(a), -.041 + .005 * sin(3 * a + .6), .198 * cos(a)) for a in [i / 60 * TAU for i in range(61)]], .0042, 't', 6, closed=True)
na('벙거지', m.gwa(rot(x=-5, at=(0, .212, .006))), bag=(0, .199, .006, .1345, 1.04, -5))
m = Mo(); rib = lambda a, t: 1 + .016 * cos(26 * a) * (1 - t) ** .3; m.dolli([(r, y + .030) for r, y in dome(.140, .118, .86)], 't', 104, k=rib); m.dolli([(.139, -.004), (.1485, .002), (.1500, .020), (.1485, .038), (.140, .044)], 'hin', 104, k=lambda a, t: 1 + .012 * cos(26 * a))
r = random.Random(7); bp = [[r.uniform(.88, 1.12) for _ in range(20)] for _ in range(13)]; m.gong((0, .172, 0), .036, 'hin', 20, 12, lambda a, th: bp[int(th / pi * 12)][int(a / TAU * 20) % 20])
na('털모자', m.gwa(rot(x=-9, at=(0, .180, .003))), bag=(0, .174, .004, .1355, .90, -9))
m = Mo(); m.dolli(dome(.1395, .128, .88), 'dugeon', 64, uv=lambda u, v: (u * 2 % 1.0001, v)); m.tube([(.1400 * sin(a), .002, .1400 * cos(a)) for a in [i / 60 * TAU for i in range(61)]], .0045, 'td', 6, closed=True); m.gong((0, .004, -.150), (.021, .017, .015), 't', 14, 10)
for s in (-1, 1): m.pan(lambda u, v, s=s: (s * (.008 + .050 * v ** .8) + (u - .5) * (.022 + .036 * v) * .8, .002 - .075 * v - (u - .5) * s * .020 * v, -.152 - .022 * v + .008 * sin(u * 6 + v * 4)), 6, 8, 't', .0028)
na('두건', m.gwa(rot(x=-15, at=(0, .206, .004))), bag=(0, .203, .004, .1350, 1.08, -15))
def ari(r, t0, t1, z=.006, reg='t', w=.0085, fl=.55, k=34, dy=0): return [((RX + r) * sin(t), HC[1] + dy + (RY + r) * cos(t), HC[2] + z - .016 * cos(t)) for t in [t0 + (t1 - t0) * i / k for i in range(k + 1)]]
m = Mo(); m.tube(ari(.021, -1.66, 1.66), .0082, 'td', 8, .6, ups=lambda t: (0, 0, 1)); q = Mo()
for s in (-1, 1):
    def gori(u, v, s=s): a = u * TAU; w = .004 + .084 * v; h = .009 + .037 * sin(min(1, v * .86 + .06) * pi) ** .75; d = .007 + .015 * sin(min(1, v * .9 + .05) * pi); return (s * w, h * sin(a) + .010 * v, d * cos(a))
    q.grid(gori, 22, 12, 't', True, cap=('t', 't')); q.pan(lambda u, v, s=s: (s * (.006 + .046 * v) + (u - .5) * (.018 + .018 * v), -.006 - .050 * v, -.006), 4, 6, 'td', .004)
q.gong((0, .002, .004), (.014, .017, .017), 'td', 14, 10); m.hap(q.gwa(rot(z=-20, x=-8, at=(.060, .326, .030)))); na('왕리본', m)
m = Mo()
for k in range(6): a = k * TAU / 6; m.gong((.021 * sin(a), .021 * cos(a), 0), (.0145, .0145, .0075), 't', 14, 8)
m.gong((0, 0, .004), (.0125, .0125, .009), 'no', 14, 8); na('꽃핀', m.gwa(rot(x=-26, y=48, at=(.098, .262, .096))))
m = Mo(); R = .1375; tp = lambda u: .036 + .034 * (1 - abs((u * 9) % 1 * 2 - 1)); m.pan(lambda u, v: (R * (1 + .06 * v) * sin(u * TAU), tp(u) * v, R * (1 + .06 * v) * cos(u * TAU)), 108, 4, 'geum', .0035)
for k in range(9): a = (k + .5) / 9 * TAU; m.gong((R * 1.022 * sin(a), .019, R * 1.022 * cos(a)), (.0075, .0075, .0055) if False else .0068, ('ppal', 'pa', 'hin')[k % 3], 10, 8)
na('왕관', m.gwa(rot(x=-6, at=(0, .236, .006))))
m = Mo(); HH = .205
def ltn(u, a, b): t = u * TAU; x = a * sin(t); return x, b * (1 - min(1, abs(sin(t))) ** 2.1) ** .62 * (1 if cos(t) >= 0 else -1)
m.grid(lambda u, v: (lambda k: (k[0], HH * v, k[1]))(ltn(u, .190 * (1 - v) + .0005, .136 * (1 - v ** 1.5) + .0005)), 64, 14, 'sinmun', True, lambda u, v: (.95 - (u * 2 % 1.0001) * .9, .08 + .84 * v))
m.grid(lambda u, v: (lambda k: (k[0], .050 * v - .004, k[1]))(ltn(u, .197 - .030 * v, .1425 + .003 * v)), 64, 4, 'sinmun', True, lambda u, v: (.94 - (u * 2 % 1.0001) * .88, .70 + .22 * v)); m.tube([(lambda k: (k[0], .046, k[1]))(ltn(i / 64, .1675, .1450)) for i in range(65)], .0022, 'hin', 5, closed=True)
na('신문지모자', m.gwa(rot(x=-5, at=(0, .212, .004))), bag=(0, .212, .004, .1290, 1.22, -5))
m = Mo(); m.dolli([(.142, .004), (.152, .002), (.1535, -.002), (.152, -.005), (.1455, -.003), (.1440, .012), (.1425, .060), (.1400, .098), (.1320, .114), (.118, .121), (.096, .122), (.094, .1195), (.090, .122), (.05, .1225), (.048, .120), (.044, .1225), (.0001, .1225)], 'yang', 56)
for s in (-1, 1): m.tube([(s * .141, .030, -.030), (s * .166, .034, -.030), (s * .176, .035, -.018), (s * .177, .035, .018), (s * .166, .034, .030), (s * .141, .030, .030)], .0055, 'yangd', 8, seg=5)
na('양은냄비', m.gwa(rot(x=-7, z=4, at=(0, .206, .004))), bag=(0, .200, .004, .1365, 1.12, -7))
m = Mo(); m.dolli([(.074 * (1 - t) + .0005, .175 * t) for t in [i / 10 for i in range(11)]], 'gokkal', 40); m.gong((0, .180, 0), .019, 'hin', 16, 10, lambda a, th: 1 + .10 * sin(a * 7) * sin(th * 5)); m.tube([(.0745 * sin(a), .001, .0745 * cos(a)) for a in [i / 40 * TAU for i in range(41)]], .0035, 'hin', 6, closed=True); m.gwa(rot(z=-9, x=-3, at=(.016, .300, .008)))
for s in (-1, 1): m.tube([(s * .070 + .014, .300 - s * .010, .010), (s * .124, .245, .016), (s * .1375, .170, .020), (s * .126, .090, .034), (s * .086, .034, .050), (0, .008, .062)], .0014, 'hin', 5, seg=8)
na('고깔', m, bag=(.016, .296, .008, .066, .42, -3))
m = Mo(); m.tube([(.1420 * sin(a), 0, .1390 * cos(a)) for a in [i / 60 * TAU for i in range(61)]], .0095, 'geom', 8, .32, closed=True, ups=lambda t: (sin(t * TAU), 0, cos(t * TAU)))
for s in (-1, 1): q = Mo(); q.dolli([(.0001, .012), (.026, .010), (.031, .004)], 'haneul', 24); q.dolli([(.030, .012), (.036, .013), (.039, .006), (.039, -.010), (.034, -.014)], 't', 28); m.hap(q.gwa(lambda p, s=s: rot(y=s * 19, at=(s * .046, .002, .138))((p[0] * 1.12, p[2], p[1]))))
m.tube([(-.012, .003, .150), (0, .006, .153), (.012, .003, .150)], .0045, 't', 8); na('물안경', m.gwa(rot(x=-17, at=(0, .246, .004))), bag=(0, .240, .004, .1380, .92, -17))
m = Mo(); R = .1465; m.dolli(dome(R, .134, .86), 'subak', 64); m.dolli([(R, 0), (R + .0005, -.004), (R - .006, -.007)], 'chorok', 48); m.dolli([(R - .006, -.007), (R - .012, -.007)], 'subh', 48); m.dolli([(R - .012, -.007), (R - .016, -.002), (R - .018, .010)], 'suri', 48); m.tube([(0, .130, 0), (.003, .144, .002), (.012, .153, .003)], lambda t: .0055 - .001 * t, 'gal', 7, seg=4)
na('수박', m.gwa(rot(x=-9, at=(0, .206, .003))), bag=(0, .206, .003, .1340, 1.09, -9))


# ── 안경 ──
def dari(m, x0, reg, w=.0027, y=0): [m.tube([(s * x0, EY + y, EZ - .004), (s * (x0 + .018), EY + y + .004, EZ - .030), (s * .1215, EY + .008, .070), (s * .1275, EY + .008, .004)], w, reg, 7, seg=5) for s in (-1, 1)]
def dari2(m, x0, reg, w): dari(m, x0, reg, w)
m = Mo()
for s in (-1, 1): m.tube([(s * EX + .036 * abs(sin(t)) ** .8 * math.copysign(1, sin(t)), EY + .029 * abs(cos(t)) ** .8 * math.copysign(1, cos(t)), EZ - .010 * (s * sin(t) + .2) ** 2) for t in [i / 40 * TAU for i in range(41)]], .0042, 'kka', 8, closed=True)
m.tube([(-.015, EY + .006, EZ - .001), (0, EY + .010, EZ + .004), (.015, EY + .006, EZ - .001)], .0038, 'kka', 8, seg=4); dari(m, EX + .036, 'kka', .0036, .006); na('뿔테', m)
m = Mo()
for s in (-1, 1): m.tube([(s * EX + .0355 * sin(t), EY - .001 + .0355 * cos(t), EZ - .010 * (s * sin(t) + .2) ** 2) for t in [i / 44 * TAU for i in range(45)]], .0023, 'geum', 7, closed=True)
m.tube([(-.0145, EY + .004, EZ - .001), (0, EY + .010, EZ + .003), (.0145, EY + .004, EZ - .001)], .0022, 'geum', 7, seg=4); dari(m, EX + .0355, 'geum', .0020, .003); na('동그란안경', m)
def panan(n, l, r, te, w=.045, h=.032, bo=.004):
    m = Mo()
    for s, q in ((-1, r), (1, l)):
        def f(u, v, s=s): x, y = (u - .5) * 2, (v - .5) * 2; k = (1 - .10 * abs(y) ** 4); return (s * (EX + .001) + x * w * k, EY + y * h * (1 - .12 * abs(x) ** 4), EZ + .002 - .012 * ((s * x + 1) / 2) ** 2)
        m.pan(f, 12, 10, q, bo)
    m.tube([(-.010, EY + .010, EZ + .002), (0, EY + .013, EZ + .004), (.010, EY + .010, EZ + .002)], .0050, te, 8, .5, seg=3); dari(m, EX + w - .002, te, .0034, .010); na(n, m)
panan('색안경', 'seon', 'seon', 'kka'); panan('셀로판안경', 'celb', 'celr', 'hin', .046, .033, .0025)
m = Mo()
for s in (-1, 1):
    q = Mo(); q.dolli([(.0001, .0100), (.018, .0085), (.030, .0050), (.0375, .0)], 'baeng', 32, uv=lambda u, v: (.5 + .5 * v * sin(u * TAU), .5 + .5 * v * cos(u * TAU))); q.tube([(.0390 * sin(t), 0, .0390 * cos(t)) for t in [i / 36 * TAU for i in range(37)]], .0050, 'kka', 8, closed=True); m.hap(q.gwa(lambda p, s=s: rot(y=s * 7, at=(s * (EX - .001), EY, EZ))((p[0], p[2], p[1]))))
m.tube([(-.012, EY + .004, EZ + .001), (0, EY + .007, EZ + .004), (.012, EY + .004, EZ + .001)], .0042, 'kka', 8, seg=3); dari(m, EX + .038, 'kka', .0036, .003); na('뱅글안경', m)
m = Mo()
for s in (-1, 1):
    m.tube([(s * EX + .0365 * sin(t), EY + .0345 * cos(t), EZ + .001 - .010 * (s * sin(t) + .2) ** 2) for t in [i / 40 * TAU for i in range(41)]], .0050, 'kka', 8, closed=True)
    m.tube([(s * .018, EY + .050, EZ - .004), (s * .046, EY + .062, EZ - .006), (s * .084, EY + .048, EZ - .026)], lambda t: .0035 + .0078 * sin(pi * (.12 + .80 * t)), 'kka', 9, seg=6)
    m.tube([(s * .002, EY - .047, .156), (s * .028, EY - .056, .150), (s * .056, EY - .060, .134), (s * .074, EY - .046, .116)], lambda t: .0115 * (1 - t) ** .6 + .0016, 'kka', 10, seg=6)
m.tube([(-.012, EY + .006, EZ), (0, EY + .010, EZ + .004), (.012, EY + .006, EZ)], .0045, 'kka', 8, seg=3); m.gong((0, EY - .022, .153), (.0225, .0240, .0235), 'sal', 20, 14); [m.gong((s * .017, EY - .030, .148), (.0120, .0115, .0140), 'sal', 14, 10) for s in (-1, 1)]; dari(m, EX + .0365, 'kka', .0036, .004); na('코주부', m)

# ── 뒷머리 한 줄만 길게 ── 고무줄로 묶은 자리 둘
m = Mo()
for k, (x, z) in enumerate(((-.007, 0), (.007, .002), (0, -.006), (0, .006))): m.tube([(x * .5, .122, -.098 + z), (x, .085, -.117 + z), (x * .9, .035, -.121 + z), (x * 1.5, -.020, -.120 + z), (x * .7 + .004, -.072, -.128 + z)], lambda t: .0088 * (1 - .25 * sin(t * 9)) * (1 - t ** 3) + .0010, 't', 8, seg=7)
for y, z in ((.082, -.1175), (.004, -.1215)): m.tube([(.0135 * sin(t), y, z + .0135 * cos(t)) for t in [i / 16 * TAU for i in range(17)]], .0042, 'ppal', 6, closed=True)
na('꽁지머리', m)

# ── 등이랑 목 ── 가슴뼈가 0. 등은 Z -.090쯤, 가슴은 .095쯤
m = Mo(); nemo(m, (0, .000, -.142), .205, .235, .092, .02, 't'); nemo(m, (0, -.052, -.196), .158, .098, .040, .01, 'td'); nemo(m, (0, .096, -.146), .212, .060, .104, .01, 'td'); m.pan(lambda u, v: ((u - .5) * .066, .010 + .042 * v, -.1915), 2, 2, 'ireum', .003); m.tube([(-.022, .124, -.136), (-.018, .146, -.136), (.018, .146, -.136), (.022, .124, -.136)], .0045, 'td', 7, seg=4)
m.pan(lambda u, v: ((u - .5) * .150, -.030 + .010 * v, -.2175), 2, 1, 'no', .002)
m.kkeun(3)
def kkeun(s, t): a = (1 - t) * 2.5 - .55; return (s * .25 * (1 if t > .6 else 0), max(-.2, sin(a) + .15), -cos(a))
for s in (-1, 1): tti(m, [(s * .052, .104, -.098), (s * .060, .146, -.052), (s * .066, .156, -.004), (s * .070, .128, .050), (s * .073, .070, .088), (s * .078, -.010, .096), (s * .098, -.075, .074), (s * .124, -.110, .010), (s * .100, -.108, -.098)], .026, 'td', lambda t, s=s: kkeun(s, t), .0055)
m.kkeun(1); na('책가방', m, 1)
m = Mo(); P = [(0, .145, -.070)] ; P = [(s * x, y, z) for s, x, y, z in [(-1, .006, .010, .1055), (-1, .030, .060, .098), (-1, .050, .112, .070), (-1, .062, .150, .018), (-1, .046, .160, -.040), (1, 0, .158, -.060), (1, .046, .160, -.040), (1, .062, .150, .018), (1, .050, .112, .070), (1, .030, .060, .098), (1, .006, .010, .1055)]]; m.tube(P, .0026, 't', 6, seg=5); m.kkeun(1)
q = Mo(); q.tube([(.0135 * sin(t), .0135 * cos(t) - .014, 0) for t in [i / 24 * TAU for i in range(25)]], .0036, 'geum', 7, .8, closed=True); q.pan(lambda u, v: ((u - .5) * .0072, -.028 - .040 * v, 0), 2, 4, 'geum', .0042); [q.pan(lambda u, v, y=y, L=L: (.003 + L * u, y - .0060 * v, 0), 2, 1, 'geum', .0040) for y, L in ((-.050, .010), (-.060, .013))]; m.hap(q.gwa(rot(z=8, at=(0, .006, .108)))); m.kkeun(2); na('집열쇠', m, 1)
m = Mo(); m.gong((0, .134, .078), (.019, .015, .013), 'td', 14, 10); [m.pan(lambda u, v, s=s: (s * (.008 + .034 * v) + (u - .5) * (.016 + .026 * v), .130 - .050 * v, .084 + .012 * v - .004 * sin(u * 5)), 5, 6, 't', .0028) for s in (-1, 1)]; m.kkeun(2)
tti(m, [(-.014, .136, .078), (-.052, .146, .052), (-.070, .156, .006), (-.056, .164, -.046), (0, .163, -.066), (.056, .164, -.046), (.070, .156, .006), (.052, .146, .052), (.014, .136, .078)], .030, 't', lambda t: nrm((sin((t - .5) * 5.6) * .8, .75, -cos((t - .5) * 5.6) * .8)), .005); m.kkeun(1); na('망토매듭', m, 1)
m = Mo(); A, B = (.090, -.265, -.108), (-.070, .345, -.128); m.tube([lrp(A, B, i / 8) for i in range(9)], .0058, 'gal', 8); d = nrm(sub(B, A)); x = nrm(crs(d, (0, 0, 1))); O = add(B, d, .084); m.tube([add(add(O, x, .084 * sin(t)), d, .084 * cos(t)) for t in [i / 36 * TAU for i in range(37)]], .0036, 'eun', 7, closed=True)
m.grid(lambda u, v: (lambda k: add(add(add(O, x, .083 * k * sin(u * TAU)), d, .083 * k * cos(u * TAU) - .030 * v * v), (0, -.02 * v * v, -1), .135 * v))((1 - v ** 2.4) ** .5 + .002), 30, 10, 'mang', True); m.kkeun(3); tti(m, [(-.090, .118, -.06), (-.076, .150, .010), (-.030, .098, .084), (.040, .010, .100), (.100, -.085, .070), (.122, -.120, .000), (.080, -.130, -.090)], .014, 'kka', lambda t: nrm((-.4 + t, .6 * (1 - t) ** 2, sin(min(1, t * 1.15) * pi) + .05)), .004); m.kkeun(1); na('잠자리채', m, 1)

# ── 머리 모양 ── 얼굴이랑 따로 고름. 모양은 blender/kids.py랑 folk.py의 hairdo에서 옮긴 것 아홉에 새것 다섯. 여기만 블렌더 자리(x, y 뒤, z 위)로 적고 B()로 옮김
# 닭벼슬은 2002년 미용실에서 제일 많이 찾던 머리(https://www.khan.co.kr/en/article/202606242021007), 앞머리만 남긴 것도 그해 축구 보고 따라 하던 것
MK = 1.23; MH = (0, .006, .945 + .130 * MK); MR = tuple(x * MK for x in (.0985, .0965, .1125)); B = lambda p: (-p[0], p[2] - .925, .014 - p[1]); V3 = lambda *a: add((0, 0, 0), a)
def ss(x, a, b): t = min(1, max(0, (x - a) / (b - a))); return t * t * (3 - 2 * t)
tri = lambda x: abs((x % 1) * 2 - 1); G2 = lambda x, a, b: math.exp(-((x - a) / b) ** 2)
a, b, da, db, f = two(512, 128); r = random.Random(11)
for k, c, w in ((38, '#8c0000', 5), (70, Y_, 7)):      # 밝은 올이랑 어두운 올
    for i in range(k):
        x = (i + r.random() * .8) / k * 1536; y0 = (.10 + .22 * r.random()) * 384; y1 = (.80 + .2 * r.random()) * 384; P = [(x + 5 * sin(y / 60 + i), y) for y in range(int(y0), int(y1), 12)]; db.line(P, fill=c, width=w)
        if c != Y_: da.line(P, fill='#8a756b', width=w + 2)
put('gyeol', *f())
a, b, da, db, f = two(256, 96, '#c9a28a', '#7f0000')
for i in range(900): x, y = r.random() * 768, r.random() * 288; db.ellipse((x - 2, y - 2, x + 2, y + 2), fill='#980000')
put('ppak', *f())
def mk(fr, sd, bk, sa=1.24, a0=.86, a1=1.00, b0=1.44, b1=1.66):
    def e(a): b = abs(a); k = ss(b, a0, a1); j = ss(b, b0, b1); return (fr(a) * (1 - k) + sd(b) * k) * (1 - j) + bk(a) * j
    return e
def gong_(d, o, R=MR): return tuple(MH[i] + d[i] * (R[i] + o) for i in range(3))
def jari(a, th, o=0, R=MR): return gong_((sin(a) * sin(th), -cos(a) * sin(th), cos(th)), o, R)
puff = lambda a, th: .010 + .011 * G2(th, 1.05, .5)
def bowl(m, edge, pf=puff, k=(1, 1, 1), reg='gyeol', nu=144, nv=13, thick=.010):      # 바가지처럼 씌운 머리. 끝은 안으로 접어 넣음
    R = tuple(x * y for x, y in zip(MR, k))
    def f(u, v):
        a = (u - .5) * TAU; j = round(v * (nv + 2)); q = min(1, j / nv); q = q ** .9; i = 0
        if j > nv: q, i = (1, thick) if j == nv + 1 else (.90, thick + .002)
        th = max(.004, q * edge(a)); return B(jari(a, th, pf(a, th) * ss(th, 0, .5) - .006 * ss(q, .93, 1) - i, R))
    m.grid(f, nu, nv + 2, reg, True, uv=lambda u, v: (u, 1 - min(1, v * (nv + 2) / nv) ** .9))
def tb(m, P, r, n=10, seg=5, reg='t', flat=1, piv=(0, 0, 0)): m.tube([sub(B(p), piv) for p in P], r, reg, n, flat, seg)
def al_(m, p, r, reg, piv=(0, 0, 0), nu=12, nv=8): m.gong(sub(B(p), piv), r, reg, nu, nv)
def meori(n, m, kk=None, piv=None):
    na('머리_' + n, m)
    if kk: na('꼬리_' + n, kk, 0, (*piv, 0, 1, 0))

m = Mo(); bowl(m, lambda a: (lambda b: (lambda k, q: ((1.36 + .15 * tri(a * 2.75 + .30) ** .85 + .03 * sin(a * 4)) * (1 - k) + (1.93 - 1.5 * abs(b - 1.24)) * k) * (1 - q) + (1.90 + .08 * tri(a * 2.3 + .2)) * q)(ss(b, .86, 1.0), ss(b, 1.44, 1.66)))(abs(a)), nu=200)
top = (0, .006, MH[2] + MR[2] + .008); k = Mo(); pv = B(top)
for P, w in (([(0, 0, 0), (.004, -.002, .018), (.018, -.004, .034), (.034, -.004, .040)], .0052), ([(0, 0, 0), (-.006, 0, .014), (-.020, 0, .024)], .0045)): tb(k, [add(top, q) for q in P], lambda t, w=w: w * (1 - t * .75), 7, 4, piv=pv)
meori('더벅', m, k, pv)
m = Mo(); bowl(m, mk(lambda a: 1.38 + .018 * tri(a * 5.1), lambda b: 1.60 - .12 * abs(b - 1.24), lambda a: 1.72 + .015 * tri(a * 4), a0=.90, a1=1.06), lambda a, th: .012 + .015 * G2(th, 1.15, .45), (1.02, 1.02, 1)); meori('바가지', m)
m = Mo(); bowl(m, mk(lambda a: 1.16 + .16 * ss(a, -.75, .35) + .02 * sin(a * 13), lambda b: 1.74 - .9 * abs(b - 1.24), lambda a: 1.98 + .03 * tri(a * 2.1)), lambda a, th: .009 + .010 * G2(th, .95, .5) + .004 * ss(a, -.6, -.2) * G2(th, .75, .4)); meori('가르마', m)
m = Mo(); bowl(m, mk(lambda a: 1.10 + .05 * cos(a * 2.4) + .02 * tri(a * 6), lambda b: 1.42 + .26 * G2(b, 1.30, .14), lambda a: 1.70 + .02 * tri(a * 5)), lambda a, th: .0055 + .012 * (1 - ss(th, .55, 1.0)) + .005 * G2(abs(a), pi, 1.3) * G2(th, .8, .5), (1.05, 1.02, 1.0), nv=26); meori('스포츠', m)
DE = lambda a: (lambda b: (lambda k, q: ((1.13 + .05 * cos(b * 2.4) + .012 * sin(a * 23)) * (1 - k) + (1.36 + .34 * G2(b, 1.32, .13)) * k) * (1 - q) + (1.80 + .02 * sin(a * 19)) * q)(ss(b, .80, 1.02), ss(b, 1.46, 1.86)))(abs(a))      # 덕배 머리 끝선
m = Mo(); bowl(m, DE, lambda a, th: .0058, (1.03, 1.03, 1.01), 'ppak', nv=26, thick=.007); meori('빡빡', m)
def ppul(m, a, th, L, w, gi, n=9):      # 젤로 세운 한 가닥. gi는 쏠리는 쪽
    d = (sin(a) * sin(th), -cos(a) * sin(th), cos(th)); o = gong_(d, 0); u = nrm(add(add(d, gi), (0, 0, .25))); tb(m, [add(o, d, -.012), add(o, u, L * .5), add(o, nrm(add(u, (0, -.22, 0))), L)], lambda t: w * (1 - t) ** .75 + .0012, n, 4)
m = Mo(); bowl(m, mk(lambda a: 1.06 + .09 * tri(a * 3.2), lambda b: 1.60 - .8 * abs(b - 1.24), lambda a: 1.80 + .04 * tri(a * 3)), lambda a, th: .006 + .007 * G2(th, .6, .5))
for j, (c, th, L) in enumerate(((1, .02, .056), (6, .33, .056), (10, .66, .050), (11, .97, .040))):
    for i in range(c): ppul(m, (i + .5 * (j % 2)) / c * TAU, th - (.10 if j == 3 else 0), L * (1.05 + .2 * sin(i * 7 + j)), .0205, (0, -.25, .45))
meori('삐죽', m)
m = Mo(); bowl(m, mk(lambda a: 1.08 + .04 * tri(a * 3.2), lambda b: 1.46 + .22 * G2(b, 1.30, .14), lambda a: 1.74 + .03 * tri(a * 4)), lambda a, th: .0060 + .006 * (1 - ss(th, .3, .8)), (1.04, 1.03, 1.01), nv=26)
for i in range(11):      # 앞이마에서 뒤통수까지 가운데로 모아 세운 볏
    q = i / 10; th = 1.02 - q * 2.15; a, t = (0, th) if th > 0 else (pi, -th); L = .060 * (1 - .42 * abs(q - .30) / .70) * (1 + .10 * sin(i * 2.3)); d = (0, -sin(th), cos(th)); ppul(m, a, max(.01, t), L, .0215, (0, .10, 0), 9)
    for s in (-1, 1): e = nrm(add(d, (s * .24, 0, 0))); o = gong_(e, 0); u = nrm(add(d, (-s * .18, .10, .1))); tb(m, [add(o, e, -.010), add(o, u, L * .42), add(o, u, L * .80)], lambda t: .0195 * (1 - t) ** .75 + .001, 8, 3)
meori('닭벼슬', m)
m = Mo(); bowl(m, DE, lambda a, th: .0048, (1.03, 1.03, 1.01), 'ppak', nv=26, thick=.006)
def ap(u, v): w = u * TAU; q = min(1, v * 1.12); rr = q; x = sin(w) * rr; y = cos(w) * rr; y = y if y < 0 else y * .62; h = .024 * (1 - q ** 3.2) + .001; return B(jari(.98 * x, 1.02 + .44 * y * (1 - .25 * abs(x)) , h if v < .9 else -.006))
m.grid(ap, 40, 10, 'gyeol', True, uv=lambda u, v: (u * .35, 1 - v)); meori('앞머리만', m)
m = Mo(); ED = mk(lambda a: 1.16, lambda b: 1.72 - .3 * abs(b - 1.24), lambda a: 1.98); bowl(m, ED, lambda a, th: .012, nu=72, nv=8, reg='t'); r = random.Random(4); g = pi * (3 - math.sqrt(5)); c = 0
for i in range(150):
    th = math.acos(1 - 2 * (i + .5) / 150); a = (i * g + pi) % TAU - pi
    if th > ED(a) - .02: continue
    rr = .0245 + .005 * r.random(); al_(m, jari(a, th, .017 + .006 * r.random()), (rr, rr, rr), 't' if c % 4 else 'td', nu=10, nv=7); c += 1
meori('뽀글', m)
m = Mo(); bowl(m, mk(lambda a: 1.32 + .03 * tri(a * 3.1 + .3) - .05 * cos(a), lambda b: 2.18 + .10 * ss(b, 1.0, 1.3), lambda a: 2.26 + .02 * tri(a * 3), a0=.98, a1=1.08), lambda a, th: .010 + .012 * G2(th, 1.05, .5) + .034 * ss(th, 1.5, 2.2), (1.03, 1.04, 1), nv=18); meori('단발', m)
GA = (lambda a: 1.30 + .035 * cos(a * 2) + .02 * tri(a * 4.2), lambda b: 1.70 - .3 * abs(b - 1.24), lambda a: 2.14 + .02 * cos(a * 5)); GP = lambda a, th: .007 + .007 * G2(th, 1.05, .5) - .004 * G2(abs(a), pi, .10)
m = Mo(); bowl(m, mk(*GA), GP); k = Mo(); pv = B((0, .034, MH[2]))
for s in (-1, 1):
    b = (s * .118 * MK, .030, .945 + .125 * MK); tb(k, [b] + [add(b, (s * x, y, z)) for x, y, z in ((.040, .012, .006), (.066, .016, -.040), (.062, .010, -.100), (.046, .002, -.150))], lambda t: .017 + .017 * sin(min(1, t * 1.15) * pi) ** .8 - .012 * ss(t, .75, 1), 16, 6, piv=pv)
    for j in (-1, 1): al_(k, add(b, (s * .016, .010 + j * .016, .016)), (.0125,) * 3, 'ppal' if j > 0 else 'hin', pv)
meori('양갈래', m, k, pv)
m = Mo(); bowl(m, mk(*GA), GP); k = Mo()
for s in (-1, 1):      # 세 가닥으로 땋은 것. 가닥이 번갈아 겹침
    b = (s * .104 * MK, .046, .945 + .082 * MK); pt = lambda t: add(b, (s * (.030 * sin(min(1, t * 1.6) * pi / 2) - .004 * t), -.030 * t, -.006 - .168 * t))
    for i in range(9):
        t = i / 8 * .86; w = .0205 - .0060 * t; c = pt(t); x = (1 if i % 2 else -1) * .0085; al_(k, add(c, (x, 0, 0)), (w, w * .95, w * .92), 't', pv, 12, 8)
    al_(k, pt(.94), (.0150, .0090, .0150), 'ppal', pv); tb(k, [pt(.95), pt(1.06), add(pt(1.16), (s * .003, 0, 0))], lambda t: .0145 * (1 - t) ** .5 + .001, 9, 3, piv=pv)
meori('땋은', m, k, pv)
m = Mo(); bowl(m, mk(lambda a: 1.02 + .34 * ss(abs(a), .02, .55) + .02 * tri(a * 3), lambda b: 1.62 - .4 * abs(b - 1.24), lambda a: 1.86 + .02 * cos(a * 5)), lambda a, th: .006 + .008 * G2(th, 1.0, .5)); k = Mo(); b = (0, .124, .945 + .175 * MK); pv = B(b)
tb(k, [b] + [add(b, q) for q in ((0, .036, .012), (.004, .062, -.030), (0, .066, -.092), (-.004, .052, -.150), (0, .040, -.186))], lambda t: .018 + .021 * sin(min(1, t * 1.1) * pi) ** .8 - .015 * ss(t, .72, 1), 18, 6, piv=pv)
k.tube([sub(B(add(b, (.0235 * cos(i / 20 * TAU), .012, .003 + .0235 * sin(i / 20 * TAU)))), pv) for i in range(21)], .0062, 'ppal', 8, closed=True); meori('묶은', m, k, pv)
m = Mo(); bowl(m, mk(lambda a: 1.34 + .06 * tri(a * 3.4 + .2), lambda b: 1.90 - .5 * abs(b - 1.24), lambda a: 2.12 + .05 * tri(a * 2.6))); k = Mo(); t0 = (0, -.004, MH[2] + MR[2] + .012); pv = B(t0)
for i in range(7): a = i / 7 * TAU; o = (sin(a), -cos(a), 0); tb(k, [t0, add(add(t0, o, .010), (0, 0, .030)), add(add(t0, o, .034), (0, 0, .052)), add(add(t0, o, .056), (0, 0, .040))], lambda t: .0115 * (1 - t) ** .7 + .001, 9, 4, piv=pv)
for s in (-1, 1): al_(k, add(t0, (s * .014, -.008, .008)), (.0120,) * 3, 'no', pv)
meori('사과', m, k, pv)

# 몸통 둘레는 blender/kku_mom.py가 재 둔 것
# ── 쓰기 ── 이름 수, 그다음 하나씩: 이름(글자 수, utf8), 뼈, 눌림 여섯, 꼭짓점 수, 세모 수, 자리 결 그림자리, 번호
with open(OUT + 'kku.bytes', 'wb') as f:
    f.write(struct.pack('<i', len(DA)))
    for n, m, bone, bag in DA:
        b = n.encode(); f.write(struct.pack('<i', len(b)) + b + struct.pack('<i6f3i', bone, *bag, len(m.p), len(m.t), len(m.kk)) + b''.join(struct.pack('<3i', *k) for k in m.kk))
        for p, q, u in zip(m.p, m.n, m.u): f.write(struct.pack('<8f', *p, *q, *u))
        for t in m.t: f.write(struct.pack('<3H', *t))
    MOM = 'boy deok hyun eun bora dong soon min yun chul'.split(); f.write(struct.pack('<i', len(MOM)))
    for w in MOM:
        j = json.load(open(f'blender/img/kku/{w}.json')); b = w.encode(); f.write(struct.pack('<i', len(b)) + b); f.write(struct.pack('<2i', len(j['R']), len(j['R'][0]))); [f.write(struct.pack(f'<{len(q)}h', *(round(x * 10000) for x in q))) for q in j['R']]; f.write(struct.pack('<i', len(j['T']))); [f.write(struct.pack(f'<{len(q)}h', *(round(x * 10000) for x in q))) for q in j['T']]
S = Image.eval(C, lambda v: v); px = S.load()
S = Image.merge('RGB', [c.point(lambda v, k=k: int(v * k)) for c, k in zip(C.split(), (.80, .74, .82))]); C.save(OUT + 'kku_C.png'); S.save(OUT + 'kku_S.png'); M.save(OUT + 'kku_M.png')

# ── 얼굴에 그리는 것 ── 눈은 (.30/.70, .53), 코 (.51, .62), 입 (.50, .78). 위가 0
def nat(n, f):
    K = 1536; im = Image.new('RGBA', (K, K), (0, 0, 0, 0)); d = ImageDraw.Draw(im); f(im, d, K); a = im.split()[3]; bg = im.copy()
    for r in (6, 12): bl = im.filter(ImageFilter.GaussianBlur(r)); bg = Image.composite(im, bl, a.point(lambda v: 255 if v > 200 else 0))
    im = bg; im.putalpha(a); im.resize((512, 512), Image.LANCZOS).save(OUT + 'nat_' + n + '.png')
def bandi(im, K, x, y, L, W, rot_, c='#f0c69c'):
    q = Image.new('RGBA', (int(L * K * 1.2), int(L * K * 1.2))); d = ImageDraw.Draw(q); m = q.width / 2; l, w = L * K / 2, W * K / 2; d.rounded_rectangle((m - l, m - w, m + l, m + w), w * .9, fill=c, outline='#8a5638', width=int(K * .006)); d.rectangle((m - w * .95, m - w + K * .006, m + w * .95, m + w - K * .006), fill='#fbe6cc', outline='#c98d66', width=int(K * .003)); [d.ellipse((m + sx * l * .68 + ox * w * .5 - 7, m + oy * w * .42 - 7, m + sx * l * .68 + ox * w * .5 + 7, m + oy * w * .42 + 7), fill='#b87a52') for sx in (-1, 1) for ox in (-1, 1) for oy in (-1, 1)]; q = q.rotate(rot_, Image.BICUBIC); im.alpha_composite(q, (int(x * K - m), int(y * K - m)))
nat('코반창고', lambda im, d, K: bandi(im, K, .505, .605, .25, .085, 7))
def x(im, d, K): bandi(im, K, .775, .665, .19, .062, 42); bandi(im, K, .775, .665, .19, .062, -42)
nat('볼반창고', x)
def jg(im, d, K):
    r = random.Random(4)
    for s in (0, 1):
        for k in range(8): a = r.uniform(0, TAU); q = r.uniform(0, 1) ** .5; u, v = (.255 if not s else .745) + .085 * q * cos(a), .635 + .040 * q * sin(a); z = r.uniform(.0075, .0115) * K; d.ellipse((u * K - z, v * K - z, u * K + z, v * K + z), fill=(150, 82, 46, 255))
nat('주근깨', jg)
def apni(im, d, K):   # 씩 웃는데 앞니 하나가 없음. 원래 입을 덮을 만큼 크게
    T = gok([(.385, .728), (.44, .748), (.505, .753), (.57, .748), (.628, .722)], 10); B = gok([(.628, .722), (.617, .790), (.572, .842), (.505, .860), (.438, .842), (.396, .790), (.385, .728)], 10); P = [(a * K, b * K) for a, b in T + B]; k = Image.new('L', im.size); ImageDraw.Draw(k).polygon(P, fill=255); q = Image.new('RGBA', im.size, (118, 36, 34, 255)); e = ImageDraw.Draw(q); e.ellipse((.43 * K, .815 * K, .58 * K, .93 * K), fill=(226, 110, 100, 255)); e.polygon([(a * K, b * K) for a, b in T + [(a, b + .046) for a, b in T[::-1]]], fill=(255, 253, 244, 255)); e.rectangle((.506 * K, .70 * K, .553 * K, .815 * K), fill=(74, 22, 24, 255)); [e.line((x * K, .73 * K, x * K, .797 * K), fill=(196, 178, 168, 255), width=int(.005 * K)) for x in (.415, .460, .506, .553, .595)]
    im.paste(q, (0, 0), k); d.line(P, fill=(58, 24, 24, 255), width=int(.0125 * K), joint='curve')
nat('앞니', apni)
def kot(im, d, K):
    P = [(.488, .650), (.484, .690), (.486, .722), (.500, .738), (.515, .722), (.514, .690), (.512, .650)]; Q = [(a * K, b * K) for a, b in gok([(a, b) for a, b in P], 8)]; d.polygon(Q, fill=(206, 232, 168, 255)); d.line(Q, fill=(104, 142, 84, 255), width=int(K * .008), joint='curve'); d.ellipse((.492 * K, .705 * K, .501 * K, .722 * K), fill=(250, 255, 236, 255))
nat('콧물', kot)
def seon(d, K, P, w=.011, c=(38, 32, 40, 255)):
    Q = [(a * K, b * K) for a, b in gok(P, 10)]; d.line(Q, fill=c, width=int(w * K), joint='curve'); [d.ellipse((a - w * K / 2, b - w * K / 2, a + w * K / 2, b + w * K / 2), fill=c) for a, b in (Q[0], Q[-1])]
def goyang(im, d, K):
    for s in (-1, 1):
        for a, b, c, e in ((.10, .655, .30, .625), (.11, .690, .31, .690), (.10, .725, .30, .757)): X = lambda v: .5 + s * v; seon(d, K, [(X(a), b), (X((a + c) / 2), (b + e) / 2 - .006), (X(c), e)])
    d.polygon([(.462 * K, .598 * K), (.548 * K, .598 * K), (.512 * K, .640 * K), (.498 * K, .640 * K)], fill=(38, 32, 40, 255)); d.ellipse((.462 * K, .586 * K, .548 * K, .615 * K), fill=(38, 32, 40, 255))
nat('고양이수염', goyang)
def suyeom(im, d, K):
    for s in (-1, 1): seon(d, K, [(.5 + s * .006, .700), (.5 + s * .060, .684), (.5 + s * .120, .704), (.5 + s * .170, .690), (.5 + s * .188, .655), (.5 + s * .172, .636), (.5 + s * .158, .650)], .017)
    for k in range(5): seon(d, K, [(.472 + k * .014, .872), (.474 + k * .0135, .905 + .008 * (2 - abs(k - 2)))], .010)
nat('콧수염', suyeom)
def panda(im, d, K):
    for s in (-1, 1):
        cx, cy = .5 + s * .20, .535; d.ellipse(((cx - .098) * K, (cy - .100) * K, (cx + .098) * K, (cy + .100) * K), outline=(38, 32, 40, 255), width=int(.014 * K))
        seon(d, K, [(.5 + s * .298, .520), (.5 + s * .40, .500)], .013)
    seon(d, K, [(.402, .525), (.5, .505), (.598, .525)], .013)
nat('매직안경', panda)
def babo(im, d, K): q = Image.new('RGBA', (int(.34 * K), int(.2 * K))); ImageDraw.Draw(q).text((q.width / 2, q.height / 2), '바보', font=ImageFont.truetype('Assets/Ui/Nanum.ttf' if os.path.exists('Assets/Ui/Nanum.ttf') else 'C:/Windows/Fonts/malgunbd.ttf', int(.125 * K)), fill=(38, 32, 40, 255), anchor='mm'); q = q.rotate(9, Image.BICUBIC, expand=True); im.alpha_composite(q, (int(.5 * K - q.width / 2), int(.345 * K - q.height / 2)))
nat('바보', babo)
print('bojagi', REG['bojagi'], [round(v, 4) for v in (REG['bojagi'][0] / N, 1 - (REG['bojagi'][1] + REG['bojagi'][3]) / N, REG['bojagi'][2] / N, REG['bojagi'][3] / N)]); print('끝', os.path.getsize(OUT + 'kku.bytes') // 1024, 'KB')
