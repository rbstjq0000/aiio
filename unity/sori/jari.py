# 장소마다 깔리는 소리랑 그때 소리. 24초가 이음매 없이 돎.  python jari.py <나올 폴더> 이름,이름
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from akgi import *
import hyo
N_ = 24
class Loop:      # 끝에서 넘친 소리는 앞으로 돌아옴
    def __init__(s, seed, sec=N_): s.n = int(sec * SR); s.sec = sec; s.d = np.zeros((2, s.n)); s.w = np.zeros((2, s.n)); s.r = R(seed)
    def add(s, x, at, g=1, pan=0, wet=.3):
        i = np.arange(len(x)) + int((at % s.sec) * SR); i %= s.n; a = (pan + 1) * np.pi / 4
        for c, k in enumerate((np.cos(a), np.sin(a))): np.add.at(s.d[c], i, x * g * k) if len(x) > s.n else s.d[c].__setitem__(i, s.d[c][i] + x * g * k); s.w[c][i] += x * g * wet * (.5 * k + .35)
    def bed(s, f, g, slow=None, pan=0):      # 이음매 없는 잡음. f(주파수)가 색깔, slow는 천천히 커졌다 작아지는 것
        fr = np.fft.rfftfreq(s.n, 1 / SR); fr[0] = 1
        for c in (0, 1):
            y = np.fft.irfft(f(fr) * np.exp(1j * s.r.uniform(0, TAU, len(fr))), s.n); y /= np.sqrt((y ** 2).mean()); m = 1
            if slow: k, dep = slow; ph = s.r.uniform(0, TAU, k); t = np.arange(s.n) / s.n; m = 1 + dep * sum(np.sin(TAU * (j + 1) * t + ph[j]) / (j + 1) ** .5 for j in range(k)) / 1.6
            s.d[c] += y * g * np.clip(m, .05, 3) * (1 + (pan if c else -pan))
    def out(s, sec, bright, mix, lv):
        o = []
        for c in (0, 1): h = room(sec, bright, seed='자리')[c]; H = np.fft.rfft(pad(h, s.n)); o.append(s.d[c] + np.fft.irfft(np.fft.rfft(s.w[c]) * H, s.n) * mix * 3)
        y = np.stack(o); y *= 10 ** ((lv - lufs(y)) / 20); a = np.abs(y); return np.where(a > .6, np.sign(y) * (.6 + .3 * np.tanh((a - .6) / .3)), y)
pink = lambda lo, hi, sl=1.0: (lambda f: f ** (-sl / 2) * 1 / (1 + (lo / f) ** 4) / (1 + (f / hi) ** 4) ** .5)

# ── 사람 소리. 말은 안 들리고 애들 떠드는 느낌만
VOW = dict(a=(1000, 1600, 3300), e=(650, 2300, 3500), i=(400, 2800, 3700), o=(600, 1000, 3200), u=(450, 950, 3100), v=(780, 1250, 3200))
def syl(v, f0, f1, d, r, size=1.0, br=.05):
    n = int(d * SR); u = np.arange(n) / n; f = f0 * (f1 / f0) ** u * (1 + .012 * np.sin(TAU * 5.5 * u * d + r.uniform(0, 6))); ph = np.cumsum(f) / SR; s = sum(np.sin(TAU * ph * h) / h ** 1.1 for h in range(1, int(4200 / max(f0, f1)) + 1)) + white(n, r) * br; F = VOW[v]; y = ring(s, [(F[0] * size, 6, 1), (F[1] * size, 9, .6), (F[2] * size, 9, .22)]); return y * np.clip(u * d / .018, 0, 1) * np.clip((1 - u) * d / .05, 0, 1)
def kid(r, kind):      # 외치기, 깔깔, 부르기, 재잘
    b = r.uniform(290, 410)
    if kind == 'yell': return syl(r.choice(list('aaov')), b * 1.3, b * r.uniform(.95, 1.5), r.uniform(.35, .7), r, 1.1)
    y = np.zeros(int(1.9 * SR))
    if kind == 'laugh': f = b * 1.45; t = 0; [(put(y, syl('a', f * .94 ** k, f * .94 ** k * .84, .075, r, 1.1, .3), t + k * .135, .9 ** k)) for k in range(int(r.integers(5, 10)))]; return y
    if kind == 'call': g = b * 1.35; put(y, syl('v', g, g, .22, r), 0); put(y, syl('a', g * .84, g * .82, .42, r), .25); put(y, syl('o', g, g, .34, r), .80); put(y, syl('a', g * .84, g * .80, .5, r), 1.16); return y      # "○○야 노올자" 부르는 가락
    t = 0
    for _ in range(int(r.integers(4, 11))): d = r.uniform(.07, .14); f = b * r.uniform(.85, 1.25); put(y, syl(r.choice(list(VOW)), f, f * r.uniform(.85, 1.1), d, r), t); t += d + r.uniform(.0, .05) if r.uniform() < .85 else .22
    return y
def kids(L, n, g, far=2600, wet=.8, kinds=('talk', 'talk', 'yell', 'laugh', 'call')):
    for _ in range(n): L.add(lp(kid(L.r, L.r.choice(kinds)), far), L.r.uniform(0, L.sec), g * L.r.uniform(.3, 1), L.r.uniform(-.9, .9), wet)
def murmur(r, sec, f0, far):      # 벽 너머 어른 목소리나 텔레비전
    y = np.zeros(int(sec * SR)); t = 0
    while t < sec - .3: d = r.uniform(.08, .17); f = f0 * r.uniform(.8, 1.3); put(y, syl(r.choice(list(VOW)), f, f * .92, d, r, .86), t, r.uniform(.5, 1)); t += d + (r.uniform(0, .04) if r.uniform() < .88 else r.uniform(.2, .6))
    return lp(lp(y, far), far)

# ── 새, 벌레, 바람
def sparrow(r):
    y = np.zeros(int(1.2 * SR)); t = 0
    for _ in range(int(r.integers(2, 7))): d = r.uniform(.045, .09); u = T(d) / d; f = r.uniform(3300, 4300) * (1.12 - .34 * u + .1 * np.sin(TAU * u * r.uniform(1, 2.2))); put(y, np.sin(TAU * np.cumsum(f) / SR) * np.sin(np.pi * u) ** .8 * (1 + .3 * np.sin(TAU * 95 * u * d)), t, r.uniform(.5, 1)); t += d + r.uniform(.06, .17)
    return y
def magpie(r):      # 까치. 깍깍깍
    y = np.zeros(int(1.4 * SR))
    for k in range(int(r.integers(4, 8))): d = .075; u = T(d) / d; put(y, bp(train(d, lambda x: 210 - 40 * x, lambda x, q: ring(burst(.006, .0007, q), [(1700, 3, 1), (2600, 3, .8)]), r, .3), 2100, .8) * np.sin(np.pi * u), k * .155, r.uniform(.6, 1))
    return y
def malmaemi(sec, r):      # 말매미. 쐐 하고 끊김 없이. 서서히 커졌다 잦아듦
    t = T(sec); x = white(len(t), r); y = bp(x, 4700, 2.2) + bp(x, 5900, 3) * .6; y *= .55 + .45 * np.abs(np.sin(np.pi * 71 * t)) ** .6; return lp(y, 7500) * np.sin(np.pi * np.clip(t / sec, 0, 1)) ** .7
def chammaemi(r):      # 참매미. 맴맴맴맴 매앰
    y = np.zeros(int(6.2 * SR)); t = .1; n = int(r.integers(9, 13))
    for k in range(n + 1):
        last = k == n; d = 1.5 if last else .33; u = T(d) / d; e = np.sin(np.pi * u ** .8) if not last else np.clip(u * 9, 0, 1) * (1 - u) ** 1.2; x = np.clip(T(d) * 0 + .5 + .5 * np.sin(TAU * (118 - (30 * u if last else 0)) * T(d)), 0, 1) ** 1.6; f = 3850 + 420 * np.sin(np.pi * u) * (1 if not last else .5) - (350 * u if last else 0); c = np.sin(TAU * np.cumsum(f) / SR) + .5 * np.sin(TAU * np.cumsum(f * 1.19) / SR + 1); put(y, c * x * e, t, min(1, .45 + k * .09)); t += d * 1.12
    return y
def teolmaemi(sec, r): t = T(sec); x = bp(white(len(t), r), 5600, 5); return x * (.35 + .65 * np.clip(np.sin(TAU * t / 3.1), 0, 1) ** .5) * np.clip(t, 0, 1) * np.clip(sec - t, 0, 1)      # 털매미. 찌이이
def broom(r): return hiss(.62, lambda u: 1500 + 900 * u, lambda u: .75, lambda u: np.sin(np.pi * u ** .7) ** 1.3, r) + grains(.62, 130, lambda u: np.sin(np.pi * u), 1500, 4200, r) * .3      # 싸리비 쓱
def car(r, sec=6): u = T(sec) / sec; return hiss(sec, lambda u: 520 - 160 * np.tanh((u - .5) * 8), lambda u: 1.2, lambda u: np.exp(-((u - .5) / .17) ** 2), r, 2048) + np.sin(TAU * np.cumsum(92 - 9 * np.tanh((u - .5) * 8)) / SR) * np.exp(-((u - .5) / .15) ** 2) * .25

# ── 그때 소리 하나하나
ELISE = [(0, 1, 76), (1, 1, 75), (2, 1, 76), (3, 1, 75), (4, 1, 76), (5, 1, 71), (6, 1, 74), (7, 1, 72), (8, 3, 69), (11, 1, 60), (12, 1, 64), (13, 1, 69), (14, 3, 71), (17, 1, 64), (18, 1, 68), (19, 1, 71), (20, 4, 72)]      # 베토벤. 악보만 보고 새로 침
def horn(y, lo=700, hi=3200): return lp(hp(hp(np.tanh(y * 1.5), lo), lo * .7), hi)      # 작은 나팔 스피커
def tone(p, d, r=None): f = hz(p); t = T(d + 1.4); return (np.sin(TAU * f * t) + .30 * np.sin(TAU * f * 2.0 * t) * np.exp(-t / .4) + .22 * np.sin(TAU * f * 3.01 * t) * np.exp(-t / .22) + .12 * np.sin(TAU * f * 5.4 * t) * np.exp(-t / .06)) * np.exp(-t / .75) * np.clip(t / .003, 0, 1)
def hall(y, sec=2.2, mix=.35, bright=2800, tail=1.6): h = room(sec, bright, seed='복도'); return np.stack([pad(y, len(y) + int(tail * SR)) + pad(conv(y, h[c]), len(y) + int(tail * SR)) * mix * 3 for c in (0, 1)])
def bell1():      # 딩동댕동. 웨스트민스터 차임
    y = np.zeros(int(9.6 * SR)); [put(y, tone(p, .9), i * .82 + (.9 if i > 3 else 0), .5) for i, p in enumerate((69, 65, 67, 60, 60, 67, 69, 65))]; return hall(lp(hp(y, 260), 4200))
def bell2():      # 엘리제를 위하여로 치는 종
    y = np.zeros(int(6.6 * SR)); [put(y, tone(p, d * .2), t * .215, .42) for t, d, p in ELISE]; return hall(lp(hp(y, 260), 4200))
def huijin():      # 차 후진할 때. 싸구려 멜로디 칩
    y = chip([(t * .165, d * .165 * .92, p, .9) for t, d, p in ELISE] , 4.2, .5, (0, 6, 1), 0, .5, top=5000); return np.stack([horn(y)] * 2) * .5
def beep3(): y = np.zeros(int(3.6 * SR)); t = T(.38); [put(y, np.sin(TAU * 1150 * t) * np.clip(t / .005, 0, 1) * np.clip((.38 - t) / .01, 0, 1), k * .8) for k in range(4)]; return np.stack([horn(y, 700, 2400)] * 2) * .5
def tofu(r=None):      # 두부 장수 손종. 손목으로 딸랑, 딸랑
    r = r or R('두부'); y = np.zeros(int(5.2 * SR)); t = .05
    for k in range(5):
        for j, g in ((0, 1), (.20, .75)): f = 1 + r.normal(0, .002) + (.012 if j else 0); put(y, modes(1.6, [(1046 * f, .60, .55), (2090 * f, .42, .50), (2768 * f, .30, .40), (3920 * f, .16, .22), (5180 * f, .08, .08)]) * .5 + pad(hp(burst(.02, .001, r), 2000), int(1.6 * SR)) * .15, t + j + r.normal(0, .008), g * r.uniform(.8, 1))
        t += .62 if k % 2 == 0 else 1.0
    return hall(y, 1.2, .14, 3200, 1.0)
def cooker(r, sec=5):      # 압력솥 추. 칙칙칙칙
    return np.pad(train(sec - .3, lambda u: 5.2, lambda u, q: hiss(.13, lambda v: 3300, lambda v: .8, lambda v: min(1, v * 8) * np.exp(-v * 4), q) * q.uniform(.6, 1) + pad(modes(.05, [(1900, .008, .4)]), int(round(.13 * SR))) * .5, r, .10), (0, int(.3 * SR))) * np.clip(T(sec) / 1.2, 0, 1)[:int(sec * SR)] * np.clip((sec - T(sec)) / .8, 0, 1)
def key(r, g=1): k = r.uniform(.85, 1.15); return (ring(burst(.06, .0014, r), [(1500 * k, 4, 1.2), (2900 * k, 4, .7), (430 * k, 3, 1.1)]) + thump(.06, 190, 140, .01, .010) * .3) * g      # 멤브레인 자판
def click2(r): y = np.zeros(int(.2 * SR)); a = lambda: ring(burst(.02, .0006, r), [(2600, 5, 1), (1300, 4, .7)]); put(y, a(), 0); put(y, a(), .055, .6); return y
def mash(r): sec = r.uniform(.7, 1.6); return train(sec, lambda u: 10.5, lambda u, q: ring(burst(.05, .0016, q), [(720, 4, 1.4), (1650, 4, .9), (310, 3, .9)]) * q.uniform(.6, 1), r, .12)      # 오락기 단추 연타
def medal(r, n=14): y = np.zeros(int(1.5 * SR)); [put(y, modes(.25, [(1900 * (1 + r.normal(0, .05)), .035, .7), (3150 * (1 + r.normal(0, .05)), .028, .5), (820, .012, .6)]), .02 + k * .055 + r.uniform(0, .02), r.uniform(.5, 1)) for k in range(n)]; return y
def tunes(r, sec, k):      # 오락기마다 저 혼자 도는 곡. 전부 새로 지은 짧은 가락
    P = [(69, 72, 74, 76, 79, 81), (67, 69, 71, 74, 76, 79), (62, 65, 67, 69, 72, 74), (60, 63, 65, 67, 70, 72)][k % 4]; st = (.115, .135, .10, .15)[k % 4]; m = [int(r.integers(0, 6)) if r.uniform() < .8 else -1 for _ in range(16)]; n = int(sec / st) // 32 * 32; st = sec / n; L = [(i * st, st * .8, P[m[i % 16]] + (2 if (i // 16) % 4 == 3 else 0), .8) for i in range(n) if m[i % 16] >= 0]; B = [(i * st, st * 1.6, P[0] - 24 + (0, 0, 5, 7)[(i // 16) % 4], .9) for i in range(0, n, 2)]; y = chip(L, sec, (.25, .125, .5, .25)[k % 4], lv=.2) + tri(B, sec, .22)
    return y

def super_():
    L = Loop('상가'); r = L.r; L.bed(pink(60, 700, 1.3), .020, (3, .5)); t = np.arange(L.n) / SR; hum = sum(np.sin(TAU * f * t) * a for f, a in ((120, 1), (240, .5), (360, .22), (480, .1))) * .006; L.add(hum, 0, 1, -.5, .1)
    for k in range(3): L.add(car(r), k * 8 + r.uniform(0, 4), .10, r.uniform(-.6, .6), .3)
    for _ in range(7): L.add(sparrow(r), r.uniform(0, 24), .018, r.uniform(-.9, .9), .5)
    kids(L, 9, .10, 1900, 1.0); L.add(lp(tunes(r, 24, 0), 1100), 0, .10, .7, .6); L.add(lp(tofu().mean(0), 2600), 15, .035, .8, 1.2); L.add(lp(mash(r), 1500), 9, .03, .7, .5); return L.out(1.1, 3000, .30, -27)
def mun():
    L = Loop('문방구'); r = L.r; L.bed(pink(80, 900, 1.2), .012, (3, .4)); kids(L, 26, .22, 3200, .5)
    for a in (2.0, 13.5): L.add(lp(medal(r), 5000), a + 2.2, .10, .5, .2); y = np.zeros(int(2.4 * SR)); put(y, chip([(i * .09, .07, p, .8) for i, p in enumerate((72, 76, 79, 84, 79, 84, 88))], 1, .5), 0); put(y, chip([(i * .16, .10, (76, 72)[i % 2], .7) for i in range(8)], 1.5, .25), .75); L.add(horn(y, 400, 3500), a, .13, .5, .2)
    for _ in range(7): L.add(hyo.ALL[('Ddak', 'rustle')][2](r, 0), r.uniform(0, 24), .035, r.uniform(-.5, .5), .2)
    for _ in range(6): L.add(sparrow(r), r.uniform(0, 24), .020, r.uniform(-.9, .9), .4)
    L.add(car(r), 19, .10, -.4, .3); L.add(lp(bike(r), 5000), 7.5, .045, -.6, .4); return L.out(.6, 3600, .22, -26)
def bike(r): y = np.zeros(int(1.6 * SR)); [put(y, modes(.9, [(1680, .22, .6), (2540, .18, .5), (3710, .10, .3)]), k * .062, .5 + .5 * (k % 2)) for k in range(5)]; return y      # 자전거 따르릉
def gyo():
    L = Loop('교실'); r = L.r; L.bed(pink(90, 800, 1.2), .008, (2, .3)); kids(L, 46, .24, 3000, .8, ('talk', 'talk', 'talk', 'laugh', 'yell'))
    for _ in range(5): L.add(hyo.chair(r, 0), r.uniform(0, 24), .05, r.uniform(-.8, .8), .7)
    for a in (3, 11, 18.5): [L.add(ring(burst(.05, .0016, r), [(900, 4, 1.4), (2100, 4, .7)]), a + k * r.uniform(.16, .22), .10, -.2, .6) for k in range(4)]; L.add(hiss(.5, lambda u: 2700, lambda u: .5, lambda u: np.sin(np.pi * u), r), a + .9, .05, -.2, .6)      # 분필
    return L.out(1.0, 3200, .42, -26)
def nol():
    L = Loop('놀이터'); r = L.r; L.bed(pink(70, 600, 1.3), .012, (3, .5)); L.bed(lambda f: np.exp(-.5 * (np.log2(f / 2300) / .9) ** 2), .0065, (6, .9)); kids(L, 24, .24, 3000, .6)
    for k in range(10): sq = lp(hyo.fade(train(.34, lambda u: 150 + 130 * np.sin(np.pi * u) + (40 if k % 2 else 0), lambda u, q: ring(burst(.012, .001, q), [(820 + 160 * (k % 2), 9, 1), (1640, 8, .5)]), r, .05), .03, .08), 3000); L.add(sq, k * 2.4 + (.0 if k % 2 else .08), .055, .55, .4)      # 그네 쇠사슬
    for _ in range(6): L.add(sparrow(r), r.uniform(0, 24), .024, r.uniform(-.9, .9), .4)
    for a in (5, 16): L.add(magpie(r), a, .05, -.7, .6)
    return L.out(.8, 3200, .24, -26)
def dan():
    L = Loop('단지'); r = L.r; L.bed(pink(60, 500, 1.4), .015, (3, .5)); L.bed(lambda f: np.exp(-.5 * (np.log2(f / 2100) / .9) ** 2), .005, (6, .9)); kids(L, 10, .13, 1900, 1.3); L.add(lp(kid(R('덕배'), 'call'), 2400), 17.5, .16, -.4, 1.2)
    for k in range(6): L.add(broom(r), 1 + k * 1.15, .060, -.6, .4)      # 경비 아저씨 빗자루
    L.add(lp(huijin().mean(0), 2300), 10.0, .055, .7, .9)
    for _ in range(8): L.add(sparrow(r), r.uniform(0, 24), .022, r.uniform(-.9, .9), .5)
    L.add(magpie(r), 21, .05, .5, .8); return L.out(1.5, 2800, .34, -27)
def jip():
    L = Loop('집'); r = L.r; t = np.arange(L.n) / SR; L.bed(pink(60, 300, 1.4), .006, (2, .2)); L.add(sum(np.sin(TAU * f * t + a) * a for f, a in ((60, .5), (120, 1), (180, .3), (240, .35), (360, .12))) * .010, 0, 1, .5, .05)
    for k in range(24): L.add(ring(burst(.03, .0008, r), [(2350 if k % 2 else 2050, 9, 1), (3600, 8, .4), (900, 5, .5)]), k, .045, -.4, .25)      # 벽시계
    y = murmur(r, 21, 165, 900); L.add(y, .5, .16, .55, .35); L.add(cooker(r, 6), 14, .045, .85, .3); [L.add(ring(burst(.04, .0012, r), [(1700, 6, 1), (3100, 6, .5)]), a, .05, .85, .3) for a in (4.2, 4.5, 4.75, 9.1, 9.35)]; kids(L, 4, .05, 1100, 1.0); return L.out(.45, 2600, .20, -29)
def oh():
    L = Loop('오락실'); r = L.r; L.bed(pink(80, 700, 1.1), .010, (2, .2))
    for k in range(6): L.add(lp(tunes(r, 24, k), (3400, 2400, 1700, 2600, 1400, 2000)[k]), k * 1.7, (.30, .22, .22, .18, .20, .16)[k], (-.8, .7, -.3, .4, .9, 0)[k], .5)
    for _ in range(18): L.add(lp(mash(r), 3200), r.uniform(0, 24), .10 * r.uniform(.4, 1), r.uniform(-.9, .9), .4)
    for _ in range(9): f = r.uniform(300, 900); n = int(r.uniform(.15, .5) * SR); u = np.arange(n) / n; L.add(lp(np.sign(np.sin(TAU * np.cumsum(f * (1 - .7 * u)) / SR)) * (1 - u) ** 1.5, 2600), r.uniform(0, 24), .05, r.uniform(-.9, .9), .5)
    for _ in range(6): x = lp(np.repeat(white(int(.6 * SR / 9) + 1, r), 9)[:int(.6 * SR)], 1500) * np.exp(-T(.6) / .16); L.add(x, r.uniform(0, 24), .10, r.uniform(-.9, .9), .5)
    kids(L, 14, .16, 2400, .6); [L.add(lp(medal(r, 3), 4500), a, .07, .3, .3) for a in (3, 12.5, 19)]; return L.out(.7, 2800, .30, -25)
def pc():
    L = Loop('피시방'); r = L.r; t = np.arange(L.n) / SR; L.bed(pink(110, 900, .9), .022, (2, .12)); L.add(sum(np.sin(TAU * f * t + i) * a for i, (f, a) in enumerate(((120, 1), (121 + 1 / 24, .6), (240, .5), (418, .10)))) * .008, 0, 1, 0, .1)      # 본체 서른 대 도는 소리
    for _ in range(46):
        a = r.uniform(0, 24); g = r.uniform(.02, .10); pan = r.uniform(-.9, .9); far = 1800 + 26000 * g; n = int(r.integers(3, 16)); rate = r.uniform(5, 9.5); tt = 0
        for _ in range(n): L.add(lp(key(r), far), a + tt, g * r.uniform(.6, 1), pan, .3); tt += r.uniform(.7, 1.4) / rate
    for _ in range(38): L.add(lp(click2(r), 4200), r.uniform(0, 24), r.uniform(.02, .07), r.uniform(-.9, .9), .3)
    for _ in range(12): x = lp(burst(.7, .14, r, .004), r.uniform(300, 900)); L.add(x, r.uniform(0, 24), .22 * r.uniform(.3, 1), r.uniform(-.9, .9), .5)      # 남의 컴퓨터에서 새는 폭발음
    for _ in range(10): n = int(.22 * SR); u = np.arange(n) / n; L.add(lp(np.sin(TAU * np.cumsum(1500 * (1 - .7 * u)) / SR) * (1 - u), 1800), r.uniform(0, 24), .025, r.uniform(-.9, .9), .5)
    for _ in range(7): L.add(murmur(r, r.uniform(.6, 1.6), r.choice([125, 150, 250]), 1700), r.uniform(0, 24), .13, r.uniform(-.8, .8), .4)
    L.add(train(.5, lambda u: 30, lambda u, q: ring(burst(.01, .001, q), [(900, 3, 1)]) * q.uniform(.3, 1), r, .5), 8, .03, .3, .2); return L.out(.5, 2200, .26, -27)
def maemi(): L = Loop('매미'); r = L.r; L.bed(pink(70, 600, 1.3), .004); [L.add(malmaemi(13, r), a, .10, p, .3) for a, p in ((0, -.6), (9, .5), (16.5, -.1))]; [L.add(chammaemi(r), a, .05, p, .5) for a, p in ((3, .7), (13, -.8))]; return L.out(.9, 5000, .2, -28)
one = lambda y, lv=-22: y * 10 ** ((lv - lufs(y)) / 20)
JARI = dict(super=(super_, '은하상가'), mun=(mun, '문방구 앞'), gyo=(gyo, '교실'), nol=(nol, '놀이터'), dan=(dan, '은하아파트 단지'), jip=(jip, '우리 집'), oh=(oh, '은하오락실'), pc=(pc, '은하 PC방'), maemi=(maemi, '7월부터 겹치는 매미'))
GEU = dict(bell1=(lambda: one(bell1()), '학교 종. 딩동댕동'), bell2=(lambda: one(bell2()), '학교 종. 엘리제를 위하여'), huijin=(lambda: one(huijin(), -25), '차 후진. 엘리제를 위하여'), beep3=(lambda: one(beep3(), -26), '트럭 후진. 삐, 삐'), tofu=(lambda: one(tofu(), -24), '두부 장수 종'), mal=(lambda: one(np.stack([fade(malmaemi(7, R('말')), .3, .5)] * 2), -28), '말매미'), cham=(lambda: one(hall(chammaemi(R('참')), 1.0, .12), -28), '참매미'), teol=(lambda: one(np.stack([teolmaemi(7, R('털'))] * 2), -29), '털매미'), broom=(lambda: one(np.stack([np.concatenate([broom(R(f'비{k}')) for k in range(4)])] * 2), -26), '경비 아저씨 빗자루'), cooker=(lambda: one(np.stack([cooker(R('솥'), 5)] * 2), -28), '압력솥 추'), bike=(lambda: one(hall(bike(R('자전거')), .8, .10), -25), '자전거 따르릉'), medal=(lambda: one(np.stack([lp(medal(R('메달'), 18), 6000)] * 2), -24), '메달 쏟아지는 소리'))
if __name__ == '__main__':
    import time
    for n in (sys.argv[2].split(',') if len(sys.argv) > 2 else list(JARI) + list(GEU)):
        t = time.time(); y = {**JARI, **GEU}[n][0](); save(os.path.join(sys.argv[1], n + '.wav'), y); a, b, c = look(y.mean(0)); j = abs(y[:, 0] - y[:, -1]).max(); print(f'{n:7} {y.shape[1] / SR:5.1f}초 크기 {lufs(y):.1f} 꼭대기 {np.abs(y).max():.2f} 무게중심 {a:.0f} 5k위 {b:.1f}% 이음매 {j:.3f} ({time.time() - t:.0f}초)', flush=True)
