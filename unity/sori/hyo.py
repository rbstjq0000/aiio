# 놀이마다 제 효과음. 돌리기: 블렌더 파이썬으로  python hyo.py <옛 소리 폴더> <넣을 폴더>
# 이름은 게임 코드에서 부르는 이름 그대로. 한 이름에 몇 개씩 만들어서 같은 소리가 연달아 안 나게 함
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from so import *
ALL = {}      # (놀이, 이름) -> (몇 개, 게임에서 주로 부르는 높이, 만드는 법, 한 줄 설명)
def S(game, name, n=3, p=1.0, word='', same=None):
    def deco(f): ALL[(game, name)] = (n, p, f, word); return f
    return deco
J = lambda r, k=.06: 1 + r.uniform(-k, k)
def cloth(sec, r, amp, fc=(1400, 2600), g=1.0): return hiss(sec, lambda u: fc[0] + (fc[1] - fc[0]) * np.sin(np.pi * u), lambda u: .9, amp, r) * g * (1 + .5 * np.interp(T(sec), np.linspace(0, sec, 14), r.uniform(-1, 1, 14)))
def creases(sec, n, r, lo=1500, hi=6500, amp=lambda u: 1, big=(.0006, .003)):      # 종이가 구겨지며 툭툭 꺾이는 소리
    y = np.zeros(int(round(sec * SR)))
    for _ in range(n):
        u = r.uniform(); 
        if r.uniform() > amp(u): continue
        m = burst(.02, r.uniform(*big), r); f = np.exp(r.uniform(np.log(lo), np.log(hi))); put(y, ring(m, [(f, 2.5, 1), (f * .53, 2, .5)]) * r.uniform(.1, 1) ** 2, u * sec)
    return y
YARD = [(.058, .15, 2600), (.107, .10, 1900), (.176, .05, 1300)]      # 아파트 벽에 부딪혀 돌아옴
YARDBIG = [(.058, .22, 2800), (.107, .17, 2100), (.176, .12, 1600), (.262, .08, 1200), (.371, .05, 900)]

# ───────── 딱지. 두꺼운 종이가 시멘트 바닥을 납작하게 때림
def ddak(r, big):
    k = J(r, .07); sec = .5 if big else .34
    crack = hp(burst(sec, .0013, r), 900) * 1.0; put(crack, hp(burst(.05, .0011, r), 1300), r.uniform(.0022, .0048), .55)      # 모서리랑 판이 살짝 엇갈려 닿음
    skin = ring(burst(sec, .0075, r), [(610 * k, 3.5, 1.6), (1130 * k, 4, 1.3), (1880 * k, 4.5, 1.0), (2950 * k, 4, .7)])      # 겹친 종이가 떠는 소리
    air = bp(burst(sec, .030 if big else .020, r, .002), 900 * k, .6) * (.50 if big else .32)      # 밑에 깔린 바람이 옆으로 빠짐
    low = thump(sec, 420 * k, 112 if big else 150, .009, .040 if big else .020) * (.62 if big else .34)
    grit = grains(sec, 30 if big else 16, lambda u: np.exp(-u * 7), 2400, 6000, r, (.0006, .002)) * .10
    y = clip(crack * 1.5 + skin * (2.1 if big else 1.5) + air + low + grit, 2.0 if big else 1.4)
    return fade(echo(lp(y, 9500), YARDBIG if big else YARD, .45 if big else .22), 0, .08)
@S('Ddak', 'ttak', 4, 1, '딱지로 내려침')
def _(r, i): return ddak(r, False)
@S('Ddak', 'ttakbig', 3, 1, '있는 힘껏 내려침')
def _(r, i): return ddak(r, True)
@S('Ddak', 'tok', 4, 1, '딱지가 바닥에 떨어짐')
def _(r, i):
    y = np.zeros(int(round(.22 * SR))); t = 0
    for g in (1, .5, .22)[:2 + i % 2]: m = burst(.08, .0022, r); put(y, ring(m, [(430 * J(r), 3, 1.5), (980 * J(r), 3, 1), (2300 * J(r), 3, .8)]) * 1.6 + thump(.08, 230, 160, .008, .010) * .16 + hp(m, 2500) * .16, t, g); t += r.uniform(.028, .055) * (g + .3)
    return fade(y)
@S('Ddak', 'fold', 5, 1.1, '딱지를 집고 넘김')
def _(r, i):
    y = hp(cloth(.13, r, lambda u: np.sin(np.pi * u) ** 1.5, (2300, 4200)), 700) * .5 + creases(.13, 9, r, 1200, 4500) * .8; put(y, ring(burst(.05, .002, r), [(820 * J(r), 3, 1.3), (1900 * J(r), 3, .8)]), r.uniform(.07, .085), .9); return fade(y)
@S('Ddak', 'flap', 4, 1, '딱지가 들썩하고 넘어감')
def _(r, i):      # 두꺼운 종이가 바람을 치는 소리. 낮고 빠르게 서너 번
    sec = .36; y = np.zeros(int(round(sec * SR))); t = .01; g = .9
    for k in range(3 + i % 2): put(y, lp(hiss(.075, lambda u: 1500 - 600 * u, lambda u: 1.0, lambda u: np.exp(-u * 5) * min(1, u * 14), r), 4200) * 2.2 + thump(.075, 190, 130, .02, .012, .003) * .28, t, g); t += r.uniform(.060, .078); g *= .72
    return fade(y + creases(sec, 8, r, 1500, 4000, lambda u: 1 - u) * .5, .002, .05)
@S('Ddak', 'press', 3, 1, '발로 꾹 밟음')
def _(r, i): y = thump(.26, 170, 88, .02, .034, .002) * .55 + lp(burst(.26, .016, r, .002), 1500) * 1.6 + creases(.26, 22, r, 900, 3600, lambda u: np.exp(-u * 4)) * 1.6 + grains(.26, 30, lambda u: np.exp(-u * 5), 2500, 6000, r) * .12; return fade(y)
@S('Ddak', 'pull', 2, 1, '팔을 뒤로 젖힘')
def _(r, i): return fade(lp(cloth(.62, r, lambda u: (u ** 1.4) * min(1, (1 - u) * 9), (700, 1500)), 3000) * 1.3 + creases(.62, 5, r, 900, 2200, lambda u: u) * .12, .02, .05)
@S('Ddak', 'gust', 3, 1.1, '팔이 바람을 가름')
def _(r, i): return fade(hiss(.30, lambda u: 260 + 900 * np.exp(-((u - .55) / .22) ** 2) * J(r, .01), lambda u: .75, lambda u: np.exp(-((u - .55) / .19) ** 2), r) * 2.2, .005, .04)
@S('Ddak', 'rustle', 4, 1.1, '종이 뭉치랑 신문지')
def _(r, i): return fade(creases(.46, 85, r, 1100, 5200, lambda u: .25 + .75 * np.sin(np.pi * u)) + hp(cloth(.46, r, lambda u: np.sin(np.pi * u) ** 1.2, (1800, 3000)), 600) * .35, .003, .06)
@S('Ddak', 'rip', 2, 1, '딱지가 찢어짐')
def _(r, i): y = train(.34, lambda u: 260 + 520 * u, lambda u, q: ring(burst(.008, .0009, q), [(1700 + 1500 * u, 2, 1), (3600, 2, .5), (700, 2, .6)]) * q.uniform(.3, 1), r, .55); t = T(.34) / .34; return fade(y * np.clip(t * 20, 0, 1) * (1 - t ** 6) + hp(burst(.34, .12, r, .01), 2500) * .05)
@S('Ddak', 'dip', 2, 1, '물에 적심')
def _(r, i):
    y = lp(hp(burst(.42, .05, r, .004), 700), 4200) * .35
    for k in range(7): t0 = .03 + .34 * r.uniform() ** 1.3; f = r.uniform(420, 1300); t = T(.07); put(y, np.sin(TAU * (f * t + f * 5 * t * t)) * np.exp(-t / .014) * np.clip(t / .003, 0, 1), t0, r.uniform(.15, .5))
    return fade(y, .002, .05)

# ───────── 고무 딱지. 말랑하고 두툼한 고무. 종이 딱지랑 완전히 다르게
@S('Gomu', 'ttak', 3, 1, '고무 딱지로 내려침')
def _(r, i): k = J(r); y = clip(thump(.24, 460 * k, 190, .008, .018) * .6 + ring(burst(.24, .004, r), [(560 * k, 3, 2.4), (1350 * k, 2.5, 2.0), (2500 * k, 2, 1.0)]) + lp(burst(.24, .0016, r), 6200) * 1.3, 1.5); return fade(echo(y, YARD, .2), 0, .06)
@S('Gomu', 'ttakbig', 2, 1, '고무 딱지로 세게')
def _(r, i): k = J(r); y = clip(thump(.34, 520 * k, 142, .010, .032) * .8 + ring(burst(.34, .006, r), [(470 * k, 3, 2.6), (1150 * k, 2.5, 2.0), (2200 * k, 2, 1.0)]) + lp(burst(.34, .0020, r), 6200) * 1.5, 1.9); return fade(echo(y, YARDBIG, .4), 0, .08)
@S('Gomu', 'slap', 3, .9, '고무가 바닥에 찰싹')
def _(r, i): return fade(lp(burst(.16, .0035, r), 3600) + ring(burst(.16, .010, r), [(760 * J(r), 1.6, 1.4), (1700 * J(r), 1.6, .8)]) + thump(.16, 260, 170, .01, .016) * .5)
@S('Gomu', 'boing', 4, 1.05, '고무가 말랑 튐')
def _(r, i): t = T(.17); f = 215 * J(r) * (1 + .55 * (t / .17)); return fade(np.sin(TAU * np.cumsum(f) / SR) * np.exp(-t / .032) * np.clip(t / .001, 0, 1) + lp(burst(.17, .004, r), 1600) * .8)
@S('Gomu', 'tok', 3, 1, '고무 딱지가 떨어짐')
def _(r, i): return fade(thump(.13, 330 * J(r), 200, .010, .014) * .7 + lp(burst(.13, .003, r), 3000) * 1.5)
@S('Gomu', 'fold', 3, 1.1, '고무 딱지를 집음')
def _(r, i): return fade(train(.07, lambda u: 210 - 60 * u, lambda u, q: ring(burst(.012, .0012, q), [(640 * J(q), 3, 1), (1500, 2, .3)]), r, .3) * np.sin(np.pi * T(.07) / .07) + lp(burst(.07, .003, r), 1700) * .6)

# ───────── 팽이. 쇠테 두른 플라스틱 팽이랑 톱니 줄
STEEL = [(1710, .085, .8), (2380, .070, 1.0), (3290, .050, .8), (4120, .036, .5), (5230, .024, .28)]
def steel(r, k, g=1.0, dec=1.0, sec=.5): return modes(sec, [(f * k * J(r, .012), d * dec * J(r, .2), a * r.uniform(.5, 1)) for f, d, a in STEEL]) * g
@S('Paeng', 'clang', 6, 1, '팽이끼리 부딪힘')
def _(r, i):      # 쇠테가 두세 번 잘게 갈리며 부딪히고, 속은 플라스틱이라 짧게 '탁'
    y = np.zeros(int(round(.5 * SR))); t = 0
    for g in (1, .55, .30)[:2 + i % 2]: put(y, steel(r, r.uniform(.86, 1.10), .42) + ring(burst(.5, .0016, r), [(980 * J(r), 3, 2.2), (2100 * J(r), 3, 1.3)]) + hp(burst(.5, .0007, r), 2500) * .4, t, g); t += r.uniform(.007, .019)
    return fade(clip(lp(y + thump(.5, 260, 120, .012, .024) * .7, 8200), 1.3), 0, .1)
@S('Paeng', 'clack', 4, 1, '판 테두리에 튕김')
def _(r, i): k = J(r); return fade(modes(.2, [(720 * k, .018, 1), (1460 * k, .013, .8), (2390 * k, .009, .5)]) * .7 + ring(burst(.2, .002, r), [(1100 * k, 2.5, 1.5), (2700, 2, .8)]) + thump(.2, 200, 130, .01, .02) * .5 + steel(r, 1, .10, 1, .2))
@S('Paeng', 'zip', 4, .9, '줄을 확 뽑음')
def _(r, i):      # 톱니 하나하나가 드르르륵. 빨라지다가 끝에서 탁 빠지고 팽이가 웅 돌기 시작
    sec = .30; teeth = train(sec, lambda u: 95 + 520 * np.sin(np.pi * min(1, u * .62 + .02)) ** 1.6, lambda u, q: ring(burst(.012, .0008, q), [(1350 + 500 * u, 3.5, 1.2), (2650 + 700 * u, 3, .8), (560, 2.5, .8)]) * (.4 + .6 * u) * q.uniform(.8, 1), r, .05)
    y = np.zeros(int(round(.52 * SR))); put(y, teeth, 0); put(y, hiss(sec, lambda u: 900 + 1500 * u, lambda u: .8, lambda u: u ** 1.5, r), 0, .35); put(y, ring(burst(.06, .002, r), [(890, 3, 1.6), (2050, 3, 1.1)]), sec * .985, 1.5)
    t = T(.22); w = np.sin(TAU * (178 * t + 40 * t * t)) * .5 + np.sin(TAU * (356 * t + 80 * t * t)) * .3; put(y, w * np.sin(np.pi * t / .22) ** 1.2, sec, .20); return fade(y, .001, .05)
@S('Paeng', 'wob', 2, 1, '비틀거리다 멈춤')
def _(r, i):      # 쓰러질수록 바닥 치는 게 빨라지는 것(동전 돌리다 멈출 때랑 같음)
    sec = .95; y = train(sec, lambda u: 11 + 13 * u + 46 * u ** 5, lambda u, q: (modes(.09, [(760 * J(q, .1), .014, 1), (1580 * J(q, .1), .010, .7)]) * .7 + ring(burst(.09, .0015, q), [(1200, 2.5, 1.4), (2600, 2.5, .6)]) + steel(q, 1, .13, 1, .09)) * (1 - u) ** .6 * q.uniform(.6, 1), r, .10); return fade(y, .001, .05)
@S('Paeng', 'scrape', 4, 1, '테두리를 긁음')
def _(r, i): return fade(train(.26, lambda u: 330 - 120 * u, lambda u, q: ring(burst(.007, .0009, q), [(1500 + 300 * np.sin(u * 9), 4, 1), (2900, 3, .5)]) * q.uniform(.3, 1), r, .4) * np.sin(np.pi * T(.26) / .26) + hiss(.26, lambda u: 2100, lambda u: .7, lambda u: np.sin(np.pi * u), r) * .3)
@S('Paeng', 'click', 4, 1.05, '팽이 조각을 끼움')
def _(r, i):      # 플라스틱이 딸깍 물림
    y = np.zeros(int(round(.10 * SR))); a = lambda k, g: ring(burst(.05, .0010, r), [(1250 * k * J(r), 5, 1.5), (2600 * k * J(r), 5, 1.0), (640 * k, 4, 1.0)]) * g; put(y, a(1, .55), 0); put(y, a(.86, 1), r.uniform(.022, .032)); return fade(y)
@S('Paeng', 'coin', 3, .8, '쇠테를 끼움')
def _(r, i): return fade(steel(r, .80, .55, 1.5) + ring(burst(.5, .0014, r), [(900, 3, 1.4), (2100, 3, .9)]) * .8, 0, .15)
@S('Paeng', 'tok', 3, 1, '손에 쥐고 내려놓음')
def _(r, i): return fade(ring(burst(.12, .002, r), [(480 * J(r), 3, 1.6), (1150 * J(r), 3, .9)]) + thump(.12, 210, 150, .01, .014) * .5)
@S('Paeng', 'kick', 2, 1.2, '손으로 판을 침')
def _(r, i): return fade(thump(.26, 190, 84, .018, .042) + lp(burst(.26, .006, r), 1500) * 1.5 + modes(.26, [(210, .03, .5), (395, .02, .4)]) * .5)
@S('Paeng', 'gust', 3, 1, '바람이 휘몰아침')
def _(r, i): return fade(hiss(.62, lambda u: 180 + 900 * np.exp(-((u - .28) / .22) ** 2), lambda u: 1.0, lambda u: min(1, u * 7) * np.exp(-u * 3.2), r) * 2.4 + thump(.62, 90, 48, .05, .14, .02) * .35, .004, .12)
def beast(r, sec, f0, f1, tiger):      # 큰 짐승 우는 소리. 목이 떨리는 낮은 톱니 + 속이 빈 울림 + 숨
    n = int(sec * SR); u = np.arange(n) / n; f = (f0 + (f1 - f0) * np.sin(np.pi * np.clip(u * 1.25, 0, 1)) ** 1.3) * (1 + .03 * np.interp(u, np.linspace(0, 1, 60), r.uniform(-1, 1, 60)))
    ph = np.cumsum(f) / SR; sub = .5 + .5 * np.sin(TAU * ph / (2 if tiger else 3)); src = sum(np.sin(TAU * ph * k + k) / k ** .85 for k in range(1, 26)) * (.45 + .55 * sub); rough = 1 + .5 * lp(white(n, r), 70) * 8; src = src * np.clip(rough, .2, 2) + lp(white(n, r), 2500) * (1.1 if tiger else .7) * (.4 + .6 * sub)
    o = 1 + .6 * np.sin(np.pi * u); a = ring(src, [(330 if tiger else 260, 2.2, 1.8), (760 if tiger else 560, 2.4, 1.3), (1500 if tiger else 1250, 2.6, .8), (2600, 2.5, .35)]) + lp(src, 150) * .8
    e = np.clip(u * 12, 0, 1) * (1 - u) ** .7; return clip(norm(a * e * o, 1), 2.2)
@S('Paeng', 'roar', 2, 1, '청룡, 백호가 욺')
def _(r, i): return fade(echo(beast(r, 1.35, 64, 128, i == 1), [(.09, .3, 1600), (.19, .22, 1200), (.33, .15, 900), (.52, .1, 700)], .6), .002, .4)
@S('Paeng', 'thunder', 2, 1, '번개')
def _(r, i):
    y = np.zeros(int(round(1.5 * SR))); put(y, lp(burst(.2, .010, r), 5200), 0, .9); put(y, lp(burst(.2, .016, r), 3400), .045, .7)
    for k in range(9): put(y, lp(burst(.6, r.uniform(.05, .16), r, .01), r.uniform(120, 420)) * 3.2, .02 + .55 * r.uniform() ** 1.4, r.uniform(.3, 1) * (1 - k * .06))
    return fade(clip(y + thump(1.5, 80, 34, .1, .30, .01) * .9, 1.4), 0, .4)
@S('Paeng', 'ttakbig', 3, .9, '큰 놈끼리 부딪힘')
def _(r, i): y = clip(thump(.9, 210, 42, .035, .17) * 1.5 + lp(burst(.9, .020, r), 1800) * 1.2 + burst(.9, .0018, r) * .7 + lp(burst(.9, .16, r, .01), 260) * 2.2, 2.0); return fade(echo(lp(y, 7000), YARDBIG, .4), 0, .2)
@S('all', 'spin', 1, 1, '팽이 도는 소리(이어 틀기)')
def _(r, i):      # 1초가 딱 맞물림. 게임에서 도는 빠르기에 맞춰 높이만 바꾸면 됨
    t = T(1); y = sum(np.sin(TAU * f * t + p) * a for f, a, p in [(162, .7, 0), (324, .40, 1), (486, .20, 2), (810, .10, 0), (1296, .05, 1)]) * (1 + .22 * np.sin(TAU * 18 * t) + .1 * np.sin(TAU * 9 * t)); x = white(SR, r); X = np.fft.rfft(x); f = np.fft.rfftfreq(SR, 1 / SR); n = np.fft.irfft(X * np.exp(-.5 * (np.log2(np.maximum(f, 1) / 900) / .8) ** 2), SR); return norm(y + n * 3.0 * (1 + .3 * np.sin(TAU * 18 * t)), .5)

# ───────── 지우개. 나무 책상 위 말랑한 고무. 안 울리고 뭉툭
def desk(r, sec, g): return modes(sec, [(178 * J(r), .028, .8), (296 * J(r), .020, .6), (455 * J(r), .012, .35)]) * g
@S('Jiu', 'flick', 4, 1, '손가락으로 튕김')
def _(r, i): return fade(ring(burst(.09, .0009, r), [(2150 * J(r), 3, .9), (3400, 2, .35)]) + thump(.09, 520 * J(r), 260, .006, .010) * .9 + lp(burst(.09, .0025, r), 1300) * .9)
@S('Jiu', 'slap', 3, 1.4, '손바닥으로 침')
def _(r, i): return fade(lp(burst(.14, .003, r), 2600) * 1.1 + ring(burst(.14, .007, r), [(620 * J(r), 1.6, 1.3)]) + desk(r, .14, .6))
@S('Jiu', 'press', 5, 1, '지우개가 책상에 닿음')
def _(r, i): return fade(lp(burst(.15, .0045, r, .0006), 950 * J(r, .15)) * 2.0 + thump(.15, 230 * J(r), 150, .010, .016) * .6 + desk(r, .15, .35))
@S('Jiu', 'tok', 4, 1.1, '모서리로 떨어짐')
def _(r, i):
    y = np.zeros(int(round(.20 * SR))); t = 0
    for g in (1, .42)[:1 + i % 2 + 0] + (.2,): put(y, lp(burst(.1, .0028, r), 1700) * 1.6 + thump(.1, 330 * J(r), 205, .007, .012) * .7 + desk(r, .1, .45), t, g); t += r.uniform(.045, .07)
    return fade(y)
@S('Jiu', 'boing', 3, 1.8, '지우개끼리 부딪힘')
def _(r, i): return fade(thump(.10, 380 * J(r), 250, .008, .014) + lp(burst(.10, .003, r), 2200) * .9)
@S('Jiu', 'ttakbig', 2, 1.2, '위에 턱 올라탐')
def _(r, i): return fade(wet(clip(thump(.32, 300, 118, .012, .040) * 1.1 + lp(burst(.32, .005, r), 1900) * 1.7 + desk(r, .32, 1.1), 1.5), .30, .10, 2800), 0, .1)
@S('Jiu', 'desk', 2, .8, '분해서 책상 침')
def _(r, i): return fade(wet(clip(thump(.4, 200, 92, .015, .050) * 1.1 + lp(burst(.4, .006, r), 1500) * 1.6 + modes(.4, [(178, .06, .9), (296, .045, .7), (455, .03, .45), (690, .018, .25)]) + grains(.4, 14, lambda u: np.exp(-u * 5), 1800, 3800, r, (.002, .006)) * .12, 1.4), .32, .12, 3000), 0, .1)
def chair(r, i):      # 교실 의자 끄는 소리. 나무 바닥에 쇠다리가 드르륵 걸렸다 미끄러졌다
    sec = .42; y = train(sec, lambda u: 58 + 90 * np.sin(np.pi * u) + 25 * np.sin(u * 21), lambda u, q: ring(burst(.03, .0018, q), [(330 * J(q, .04), 5, 1.4), (720 * J(q, .04), 5, 1.2), (1480 * J(q, .04), 5, .7), (2300, 4, .3)]) * q.uniform(.5, 1), r, .18); t = T(sec) / sec; return fade(wet(y * np.clip(t * 12, 0, 1) * np.clip((1 - t) * 9, 0, 1), .30, .10, 2600), .002, .08)
S('Jiu', 'scrape', 3, .6, '의자를 당겨 앉음')(chair); S('Kkeun', 'scrape', 3, .6, '의자를 당겨 앉음')(chair)
@S('Jiu', 'fold', 3, 1.3, '지우개를 바꿔 쥠')
def _(r, i): return fade(train(.06, lambda u: 260, lambda u, q: ring(burst(.01, .001, q), [(900 * J(q), 3, 1)]) * .7, r, .4) * np.sin(np.pi * T(.06) / .06) + lp(burst(.06, .002, r), 1900) * .5)
@S('Jiu', 'gust', 2, 1.5, '책상 밖으로 떨어짐')
def _(r, i): return fade(hiss(.34, lambda u: 900 - 420 * u, lambda u: .6, lambda u: np.sin(np.pi * u ** .7), r) * 1.6, .01, .05)

# ───────── 끈끈이 손. 축축하고 쫀득하게. 착 붙고 쩌억 떨어짐
def blob(f, r, g=1.0, d=.012): t = T(d * 6); return np.sin(TAU * (f * t + f * 7 * t * t)) * np.exp(-t / d) * np.clip(t / .0015, 0, 1) * g
@S('Kkeun', 'jjeok', 6, 1.05, '착 달라붙음')
def _(r, i):
    y = np.zeros(int(round(.30 * SR))); put(y, lp(burst(.1, .0035, r), 4800) + ring(burst(.1, .010, r), [(540 * J(r), 1.8, 1.6), (1350 * J(r), 1.8, 1.2)]) + thump(.1, 330 * J(r), 170, .009, .020) * .9, 0)      # 손바닥이 납작하게 붙음
    for k in range(6 + i % 3): t = .012 + .11 * r.uniform() ** 1.5; put(y, blob(r.uniform(420, 1100), r, r.uniform(.12, .4) * (1 - t * 5), .008), t)      # 밑에 갇힌 바람이 뽁뽁
    return fade(clip(y, 1.3), 0, .05)
@S('Kkeun', 'jjuk', 6, 1, '쩌억 떨어짐')
def _(r, i):
    sec = .20 + .03 * (i % 3); y = train(sec, lambda u: 95 + 430 * u ** 1.8, lambda u, q: ring(burst(.014, .0014, q), [(480 + 900 * u ** 1.4, 4, 1.5), (1250 + 1300 * u, 4, .9)]) * (.35 + .65 * u) * q.uniform(.5, 1), r, .35) * np.clip(T(sec) / .01, 0, 1)
    out = np.zeros(int(round((sec + .09) * SR))); put(out, y, 0); put(out, blob(620 * J(r), r, 1.3, .010), sec - .006); put(out, ring(burst(.03, .0014, r), [(1500, 2, 1.4), (2900, 2, .6)]), sec - .006); return fade(out, 0, .03)      # 끝에 뽁
@S('Kkeun', 'chak', 4, 1, '손에 착 받음')
def _(r, i): y = lp(burst(.24, .0025, r), 4800) * 1.1 + ring(burst(.24, .012, r), [(700 * J(r), 1.5, 1.5), (1550 * J(r), 1.5, .9)]) + thump(.24, 280 * J(r), 150, .010, .028) * 1.0; put(y, blob(780, r, .4), .03); put(y, modes(.12, [(3150 * J(r), .020, .2), (2280 * J(r), .026, .2)]), .004); return fade(clip(y, 1.4))
@S('Kkeun', 'hwik', 5, 1.1, '줄이 휙 날아감')
def _(r, i): return fade(hiss(.20, lambda u: 480 + 1500 * np.sin(np.pi * u ** .8), lambda u: .42, lambda u: np.sin(np.pi * u) ** 2, r) * 2.0 + hiss(.20, lambda u: 240 + 420 * np.sin(np.pi * u), lambda u: .5, lambda u: np.sin(np.pi * u) ** 2, r) * .8, .004, .03)
@S('all', 'stretch', 1, 1, '쭈욱 늘어남(이어 틀기)')
def _(r, i):      # 고무줄이 팽팽해지며 뿌드득. 1초가 맞물리게 앞뒤를 겹침
    y = train(1.12, lambda u: 78 + 14 * np.sin(TAU * u * 3), lambda u, q: ring(burst(.018, .0016, q), [(560 * J(q, .03), 6, 1.4), (1230 * J(q, .03), 6, .9), (2050 * J(q, .04), 5, .3)]) * q.uniform(.4, 1), r, .22); n = int(.12 * SR); w = np.linspace(0, 1, n); z = y[:SR].copy(); z[:n] = y[:n] * w + y[SR:SR + n] * (1 - w); return z
@S('Kkeun', 'clack', 4, 1.8, '동전이 상에서 튐')
def _(r, i):      # 백 원짜리. 짧게 짤랑
    y = np.zeros(int(round(.34 * SR))); t = 0; g = 1
    for k in range(3 + i % 2): f = r.uniform(.96, 1.04); put(y, modes(.16, [(2050 * f, .030, .8), (3380 * f, .026, .7), (4760 * f, .016, .3)]) * .5 + ring(burst(.16, .0012, r), [(620, 3, 1.6), (1500, 3, .9)]), t, g); t += r.uniform(.05, .09) * (g + .15); g *= .55
    return fade(y, 0, .05)
@S('Kkeun', 'tok', 3, 1.2, '물건이 손에 붙어 옴')
def _(r, i): return fade(lp(burst(.11, .003, r), 2300) * 1.2 + thump(.11, 300 * J(r), 190, .008, .014) * .8)
@S('Kkeun', 'dip', 3, 1.5, '침 발라서 다시 끈끈하게')
def _(r, i):      # 할짝, 쩝
    y = hiss(.26, lambda u: 1500 + 700 * u, lambda u: .6, lambda u: np.sin(np.pi * min(1, u * 1.7)) ** 1.5 if u < .59 else 0, r) * .5; 
    for k in range(9): put(y, blob(r.uniform(700, 1900), r, r.uniform(.1, .3), .005), .02 + .13 * r.uniform())
    put(y, blob(900 * J(r), r, 1.0, .009), .17); put(y, lp(burst(.03, .003, r), 3000), .17, .6); return fade(y, .004, .03)
@S('Kkeun', 'press', 2, 1, '의자에 앉음')
def _(r, i): return fade(lp(burst(.24, .022, r, .004), 700) * 1.8 + modes(.24, [(140, .03, .6), (232, .022, .4)]) + train(.24, lambda u: 34, lambda u, q: ring(burst(.02, .0015, q), [(640 * J(q), 6, 1)]) * .4 * (1 - u), r, .5))

# ───────── 승부차기 공. 바람 든 고무 가죽공이 텅, 책가방으로 만든 골대
def ball(r, sec, k, hit, hollow, low): return thump(sec, 210 * k * (1 + .5 * hit), 84 * k, .016, .030 + .030 * hit) * low + modes(sec, [(236 * k, .055, .55), (512 * k, .042, .50), (905 * k, .024, .28), (1330 * k, .014, .12)]) * hollow
@S('Cha', 'ppeong', 5, 1, '공을 뻥 참')
def _(r, i): k = J(r, .05); return fade(echo(clip(ball(r, .36, k, 1, .55, 1.2) + lp(burst(.36, .0040, r), 3000) * 1.5 + ring(burst(.36, .011, r), [(480 * k, 1.6, 1.1)]) + grains(.36, 26, lambda u: np.exp(-u * 6), 2200, 5000, r) * .10, 1.6), YARD, .22), 0, .08)
@S('Cha', 'tong', 5, 1, '공이 흙에 통 튐')
def _(r, i): k = J(r, .05); return fade(ball(r, .30, k, .2, .75, .8) + lp(burst(.30, .0060, r, .0006), 1300) * .9 + grains(.30, 40, lambda u: np.exp(-u * 8), 2300, 5200, r) * .10, 0, .06)
@S('Cha', 'teok', 3, 1, '두 손으로 척 잡음')
def _(r, i): y = np.zeros(int(round(.26 * SR))); h = lambda g: lp(burst(.12, .0035, r), 2600) * 1.6 + ring(burst(.12, .009, r), [(820 * J(r), 1.5, 1.0)]) * g; put(y, h(1), 0); put(y, h(.8), r.uniform(.014, .026), .8); return fade(clip(y + ball(r, .26, 1.05, .2, .30, .7), 1.3), 0, .06)
@S('Cha', 'ppeok', 3, 1, '손끝에 맞고 튕김')
def _(r, i): return fade(clip(ball(r, .28, 1.12 * J(r), .5, .42, .8) + lp(burst(.28, .0030, r), 3600) * 1.7 + ring(burst(.28, .008, r), [(1100 * J(r), 1.5, 1.0)]), 1.5), 0, .06)
@S('Cha', 'press', 3, .6, '책가방 골대에 맞음')
def _(r, i):      # 가방이 퍽 하고 안에 든 필통이 달그락
    y = lp(burst(.42, .018, r, .001), 900) * 2.2 + thump(.42, 150, 74, .015, .045) * .9 + cloth(.42, r, lambda u: np.exp(-u * 7), (900, 1500)) * .5
    for k in range(9): t = .025 + .22 * r.uniform() ** 1.4; put(y, modes(.06, [(1450 * J(r, .3), .008, 1), (2700 * J(r, .2), .006, .6)]), t, r.uniform(.05, .22))
    return fade(y, 0, .08)

# ───────── 모래. 알갱이가 사르르
@S('Morae', 'rustle', 6, .74, '모래가 사르르 무너짐')
def _(r, i): sec = .42; n = 1500; a = lambda u: np.clip(u * 7, 0, 1) * np.exp(-u * 3.0); return fade(grains(sec, n, a, 1500, 6200, r, (.0004, .0016)) * .5 + hiss(sec, lambda u: 2300 - 700 * u, lambda u: .9, lambda u: a(u), r) * .55 + lp(hiss(sec, lambda u: 420, lambda u: .8, lambda u: a(u), r), 900) * .35, .004, .08)
@S('Morae', 'press', 5, 1.4, '모래에 손을 푹 넣음')
def _(r, i): a = lambda u: np.exp(-((u - .22) / .20) ** 2); return fade(grains(.30, 620, a, 1300, 5200, r, (.0004, .0016)) * .6 + hiss(.30, lambda u: 1700 - 700 * u, lambda u: .8, lambda u: a(u), r) * .6 + lp(burst(.30, .030, r, .012), 420) * 2.0, .004, .06)
@S('Morae', 'tok', 4, .8, '나뭇가지가 모래에 툭')
def _(r, i): y = modes(.32, [(410 * J(r), .016, 1), (930 * J(r), .010, .7), (1720 * J(r), .006, .35)]) * .9 + lp(burst(.32, .010, r), 800) * 1.8; put(y, modes(.1, [(470 * J(r), .012, 1), (1050 * J(r), .008, .6)]), r.uniform(.07, .10), .35); return fade(y + grains(.32, 260, lambda u: np.exp(-u * 6), 1700, 5200, r) * .35, 0, .06)
@S('Morae', 'whoosh', 2, .6, '나뭇가지가 기울어짐')
def _(r, i): return fade(train(.34, lambda u: 26 + 60 * u, lambda u, q: ring(burst(.02, .0014, q), [(760 * J(q, .1), 5, 1), (1600, 4, .5)]) * .5 * (1 - u * .4), r, .5) + grains(.34, 500, lambda u: u, 1700, 5500, r) * .35 + hiss(.34, lambda u: 500 + 500 * u, lambda u: .7, lambda u: u ** 2 * (1 - u) * 5, r) * .5, .005, .05)

# ───────── 달고나. 설탕 끓는 소리, 쇠판, 바늘
@S('Dalgo', 'rustle', 4, 1.7, '설탕이 보글보글')
def _(r, i):
    y = hiss(.44, lambda u: 2100, lambda u: .8, lambda u: .8 + .2 * np.sin(u * 40), r) * .14
    for k in range(34): put(y, blob(np.exp(r.uniform(np.log(260), np.log(950))), r, r.uniform(.08, .6), r.uniform(.004, .010)), .42 * r.uniform())
    return fade(y, .03, .08)
@S('Dalgo', 'tok', 4, 1, '젓가락으로 국자를 저음')
def _(r, i): return fade(modes(.16, [(1180 * J(r), .022, .45), (2140 * J(r), .016, .28)]) * .6 + ring(burst(.16, .0016, r), [(720 * J(r), 4, 1.8), (1650 * J(r), 4, 1.0)]))
@S('Dalgo', 'ttak', 3, .8, '국자를 쇠판에 탁 내려침')
def _(r, i): y = clip(modes(.42, [(505 * J(r), .070, .8), (842 * J(r), .055, .7), (1390 * J(r), .040, .5), (2240 * J(r), .022, .3)]) * .8 + burst(.42, .0014, r) * .7 + thump(.42, 240, 128, .010, .030) * .9, 1.5); return fade(lp(y, 6500), 0, .12)
@S('Dalgo', 'tin', 2, .7, '쇠판이 울림')
def _(r, i): return fade(modes(.7, [(392 * J(r), .16, .8), (655 * J(r), .12, .7), (1102 * J(r), .085, .5), (1790 * J(r), .05, .3)]), .0008, .2)
@S('Dalgo', 'press', 3, .75, '누름판으로 꾸욱')
def _(r, i): return fade(train(.36, lambda u: 140 - 70 * u, lambda u, q: ring(burst(.012, .0012, q), [(900 * J(q, .15), 3, 1), (1900 * J(q, .15), 3, .5)]) * q.uniform(.1, .8) * np.sin(np.pi * min(1, u * 1.1)), r, .6) + lp(burst(.36, .05, r, .02), 600) * 1.5 + thump(.36, 130, 90, .03, .05, .01) * .4, .003, .06)
@S('Dalgo', 'clack', 3, 1, '모양 틀을 찍음')
def _(r, i): return fade(modes(.2, [(1020 * J(r), .034, .5), (1830 * J(r), .026, .45), (2760 * J(r), .016, .25)]) * .6 + ring(burst(.2, .0018, r), [(560, 3, 1.8), (1300, 3, 1.0)]) + thump(.2, 210, 140, .01, .018) * .5)
@S('Dalgo', 'click', 6, 2.0, '바늘로 콕콕')
def _(r, i):      # 딱딱한 설탕에 바늘 끝. 아주 작고 바삭하게
    y = ring(burst(.05, .0006, r), [(2350 * J(r, .12), 4, 1.4), (4100 * J(r, .1), 3, .5), (980 * J(r), 3, .9)]); 
    for k in range(5): put(y, ring(burst(.012, .0005, r), [(r.uniform(1800, 4200), 3, 1)]), .004 + .035 * r.uniform(), r.uniform(.08, .35))
    return fade(y)
def crack(r, big):      # 설탕판이 빠직
    sec = .30 if big else .14; y = np.zeros(int(round(sec * SR)))
    for k in range(16 if big else 6): t = (sec * .55) * r.uniform() ** 2.2 if k else 0; f = r.uniform(.8, 1.3); put(y, ring(burst(.04, r.uniform(.0006, .0022), r), [(1050 * f, 5, 1.6), (2300 * f, 5, 1.2), (3900 * f, 3, .4)]), t, 1 if k == 0 else r.uniform(.1, .7))
    return fade(y + (thump(sec, 300, 180, .01, .016) * .7 if big else 0), 0, .03)
@S('Dalgo', 'kkae', 3, 1, '달고나가 빠직 깨짐')
def _(r, i): return crack(r, True)
@S('Dalgo', 'geum', 4, 1, '찌직 금이 감')
def _(r, i): return crack(r, False)
@S('Dalgo', 'dip', 3, 1.35, '침 바름')
def _(r, i): return ALL[('Kkeun', 'dip')][2](r, i)
@S('Dalgo', 'soda', 2, 1, '소다 넣으니 부풀어 오름')
def _(r, i): return fade(grains(.8, 900, lambda u: np.clip(u * 6, 0, 1) * np.exp(-u * 2.6), 1800, 5600, r, (.0005, .002)) * .5 + hiss(.8, lambda u: 2600 - 900 * u, lambda u: .8, lambda u: np.clip(u * 8, 0, 1) * np.exp(-u * 2.8), r) * .6 + sum(put(np.zeros(int(round(.8 * SR))), blob(r.uniform(300, 700), r, .35, .008), .1 + .6 * r.uniform()) for _ in range(16)), .003, .2)
@S('Dalgo', 'wob', 2, 1.1, '달고나를 뒤집어 달그락')
def _(r, i): return fade(train(.5, lambda u: 15 + 24 * u, lambda u, q: modes(.08, [(930 * J(q, .06), .020, .5), (1720 * J(q, .06), .013, .35)]) * .6 + ring(burst(.08, .0012, q), [(700, 3, 1.4)]) * (1 - u), r, .25), 0, .05)

# ───────── 공기. 플라스틱 알 속에 쇠 알갱이가 잘그락
def gg(r, g=1.0, hard=1.0):
    y = ring(burst(.13, .0011, r), [(1480 * J(r, .08), 6, 1.5), (2750 * J(r, .08), 6, .9), (690 * J(r), 4, .9)]) * hard
    for k in range(6): put(y, modes(.03, [(r.uniform(2900, 4400), .005, 1), (r.uniform(1900, 2600), .004, .6)]), .006 + .075 * r.uniform() ** 1.5, r.uniform(.06, .24))      # 속 알갱이
    return y * g
@S('Gong', 'tok', 6, 1.6, '공깃돌이 닿음')
def _(r, i): return fade(gg(r))
@S('Gong', 'clap', 4, 1.3, '다섯 알을 착 챔')
def _(r, i):
    y = lp(burst(.26, .0030, r), 3600) * .9 + ring(burst(.26, .009, r), [(760 * J(r), 1.6, 1.1)]) + thump(.26, 250, 160, .01, .018) * .5
    for k in range(9): put(y, gg(r, r.uniform(.25, .7), .8), .001 + .05 * r.uniform() ** 1.6)
    return fade(y, 0, .05)
@S('Gong', 'rustle', 3, 1.6, '공깃돌을 와르르 뿌림')
def _(r, i):
    y = np.zeros(int(round(.50 * SR)))
    for k in range(17): t = .30 * r.uniform() ** 1.3; put(y, gg(r, r.uniform(.3, 1) * (1 - t * 2)), t)
    return fade(y, 0, .08)
@S('Gong', 'whoosh', 3, 1.6, '공깃돌을 위로 던짐')
def _(r, i): y = hiss(.20, lambda u: 900 + 500 * np.sin(np.pi * u), lambda u: .5, lambda u: np.sin(np.pi * u) ** 2, r) * .8; put(y, gg(r, .35), .01); return fade(y, .003, .04)

# 때리는 맛은 첫 순간의 높은 소리에서 남. 먹먹하면 높은 쪽을 여기 적은 무게중심(Hz)까지 끌어올림
BITE = {'Ddak': dict(ttakbig=1050, press=700), 'Gomu': dict(ttak=1150, ttakbig=950, slap=1200, tok=750, boing=420), 'Paeng': dict(clang=2300, clack=1500, zip=1800, tok=900, kick=520, ttakbig=430, thunder=480, roar=720),
        'Jiu': dict(flick=1150, slap=950, press=520, tok=820, boing=600, ttakbig=760, desk=640), 'Kkeun': dict(jjeok=1350, jjuk=1500, chak=1500, tok=800, press=420), 'Cha': dict(ppeong=520, tong=430, teok=850, ppeok=850, press=520),
        'Dalgo': dict(ttak=1350, press=480, clack=1500, kkae=2200, tin=900, rustle=1100), 'Gong': dict(clap=2100)}
def bite(y, want):
    lo, hi = 0.0, 22.0
    if look(y)[0] >= want: return y
    for _ in range(7):
        db = (lo + hi) / 2; z = bq(y, 'hs', 1300, .6, db)
        if look(z)[0] < want: lo = db
        else: hi = db
    return bq(y, 'hs', 1300, .6, hi)
def trim(y, db=-58):
    e = np.abs(y); k = np.nonzero(e > e.max() * 10 ** (db / 20))[0][-1] + 1; return fade(y[:k], 0, min(.02, k / SR / 4))

if __name__ == '__main__':
    old, out = sys.argv[1], sys.argv[2]; only = sys.argv[3:] ; tot = 0
    for (g, n), (cnt, p, f, word) in ALL.items():
        if only and g not in only: continue
        ref = os.path.join(old, n + '.wav')
        if os.path.exists(ref): o, rt = load(ref); o = np.interp(np.arange(0, o.shape[1] / rt, 1 / SR) * rt, np.arange(o.shape[1]), o[0]); goal = loud(warp(o, p))      # 게임에서 부르던 크기가 그대로 맞게 옛 소리 크기에 맞춤
        else: goal = .20
        ls = []; bad = 0
        for i in range(cnt):
            try: y = np.asarray(f(R(f'{g}/{n}/{i}'), i), float)
            except Exception as e: print('!!', g, n, e); bad = 1; break
            y = y - y.mean() if n not in ('spin',) else y; y = bite(y, BITE.get(g, {}).get(n, 0)); y = trim(y) if n not in ('spin', 'stretch') else y; y = y * goal / loud(y); top = np.abs(y).max()
            if top > .93: y = np.where(np.abs(y) > .6, np.sign(y) * (.6 + .33 * np.tanh((np.abs(y) - .6) / .33)), y)
            q = os.path.join(out, g, f'{n}_{i}.wav'); save(q, y, round(SR / p)); ls.append((len(y) / SR, np.abs(y).max(), loud(y))); tot += os.path.getsize(q)
        if bad: continue
        a, b, c = look(y); w = look(o) if os.path.exists(ref) else (0, 0, 0); print(f'{g:6} {n:8} x{cnt} {ls[-1][0]:.2f}초 꼭대기 {max(l[1] for l in ls):.2f} 크기 {goal:.3f} | 무게중심 {a:5.0f} (옛 {w[0]:5.0f}) 5k위 {b:4.1f}% ({w[1]:4.1f}) 낮은쪽 {c:4.1f}% ({w[2]:4.1f})  {word}')
    print(f'모두 {tot / 1e6:.1f}MB')
