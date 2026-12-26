# 악기. 전부 계산으로 울림. 음 높이는 미디 번호(60이 가온 도)
from so import *
LAST = ['']; _o = {}      # 방금 어떤 악기를 불렀나. 섞을 때 악기마다 크기를 재려고
def tag(f):
    def g(N, sec, *a, **k):
        N = [(round(t, 3), round(d, 2) if len(N) == 1 else d, p, v) for t, d, p, v in N]; q = (f.__name__, tuple(N), round(sec, 2), a, tuple(k.items()))
        if q not in _o: _o[q] = f(N, round(sec, 2) if len(N) == 1 else sec, *a, **k)
        LAST[0] = f.__name__; return _o[q]
    g.__name__ = f.__name__; return g
def hz(m): return 440 * 2 ** ((m - 69) / 12)
def bump(f, c, w): return np.exp(-(np.log2(np.maximum(f, 1) / c) / w) ** 2)

# ── 이어 부는 악기. 음에서 음으로 숨이 이어지게 한 줄을 통째로 만듦
def blow(notes, sec, amp, top, atk=.03, rel=.05, glide=.018, vib=(0, 5.2, .25), scoop=0, soft=.25, dip=.35, noise=None, cents=0, seed='숨', trem=0):
    n = int(sec * SR); c = 32; m = n // c + 1; tc = np.arange(m) * c / SR; r = R(seed); lf = np.full(m, np.log2(hz(notes[0][2]))); env = np.zeros(m); since = np.zeros(m); vel = np.zeros(m)
    for i, (t, d, p, v) in enumerate(notes):
        t = max(0, t + r.normal(0, .004)); a = int(t * SR / c); end = t + d; nx = notes[i + 1][0] if i + 1 < len(notes) else 1e9; tied = nx - end < .03; b = min(m, int((end + rel * 5) * SR / c)); x = tc[a:b] - t
        e = sm(x / atk) * (1 - .10 * np.clip(x / 1.2, 0, 1)) * np.where(x > d - (.02 if tied else 0), np.exp(-np.maximum(0, x - d + (.02 if tied else 0)) / (rel * (.45 if tied else 1))), 1); 
        lf[a:] = np.log2(hz(p)); s = -scoop / 1200 * np.exp(-np.maximum(x, 0) / .045); lf[a:b] += s; since[a:] = tc[a:] - t; vel[a:] = v; env[a:b] = np.maximum(env[a:b] * (dip if x is not None else 1), e * v)
    k = max(1, int(glide * SR / c)); w = np.hanning(k + 2)[1:-1]; w /= w.sum(); lf = np.convolve(np.pad(lf, k, 'edge'), w, 'same')[k:-k]; w2 = np.hanning(7)[1:-1]; env = np.convolve(env, w2 / w2.sum(), 'same')
    dep, rate, wait = vib; vb = dep / 1200 * np.sin(TAU * rate * tc + r.uniform(0, 6)) * sm((since - wait) / .3); lf = lf + vb + cents / 1200 + .6 / 1200 * np.interp(tc, np.linspace(0, sec, max(3, int(sec * 6))), r.normal(0, 1.5, max(3, int(sec * 6)))); hf = 2 if top <= 5000 else 1; nf = n; n = (n + hf - 1) // hf; t = np.arange(n) * hf / SR; f = 2 ** np.interp(t, tc, lf); ph = np.cumsum(f) * hf / SR; y = np.zeros(n); fc = 2 ** lf; q = np.clip(env, 1e-4, 1)
    if trem: q = q * (1 + trem * np.sin(TAU * rate * tc))
    for h in range(1, 41):
        fh = fc * h
        if fh.min() > top * 1.6: break
        a = amp(h, fh) / np.sqrt(1 + (fh / top) ** 6); a = a * q ** (1 + soft * (h - 1) * .35)
        if a.max() < 6e-4: continue
        y += np.interp(t, tc, a).astype(np.float32) * np.sin((TAU * ((ph * h) % 1) + h * h * .7).astype(np.float32))
    if hf > 1: X = np.fft.rfft(np.concatenate([y, np.zeros(-n % 1024 + 1024)])); L_ = n + (-n % 1024) + 1024; y = np.fft.irfft(np.pad(X, (0, L_ - len(X) + 1)), 2 * L_)[:nf] * 2
    n = nf; E_ = np.interp(np.arange(n) / SR, tc, env)
    if noise: lv, ratio, wide = noise; f0 = float(np.exp(np.mean(np.log(hz(np.array([x[2] for x in notes])))))); w = bp(white(n, r), min(9000, f0 * ratio), wide); y += w * E_ * lv
    return y
REED = lambda k, f: k ** -.75 * (1 + 1.3 * bump(f, 1050, .55) + .7 * bump(f, 2500, .45))
@tag
def melodion(N, sec, seed='멜로디언'):      # 멜로디언. 입으로 부니까 세게 불면 밝아짐
    y = blow(N, sec, REED, 4300, .028, .045, .006, (5, 5.0, .35), 0, .30, .25, (.05, 6, .6), 0, seed, .03); r = R(seed + '건반')
    for t, d, p, v in N: put(y, ring(burst(.03, .0016, r), [(900, 3, .5), (2100, 3, .3)]), t, .10 * v)      # 건반 눌리는 소리
    return y * .34
@tag
def recorder(N, sec, seed='리코더', cents=0):      # 플라스틱 리코더. 살짝 안 맞는 게 교실 맛
    tab = {1: 1, 2: .10, 3: .20, 4: .035, 5: .045, 6: .012, 7: .012}; y = blow(N, sec, lambda k, f: tab.get(k, 0) + 0 * f, 7000, .022, .035, .010, (3, 4.6, .4), 34, .15, .2, (.10, 1.0, 1.6), cents, seed, .02); r = R(seed + '텅')
    for t, d, p, v in N: put(y, bp(burst(.05, .012, r, .002), min(6000, hz(p) * 3), 1.2), t, .5 * v)      # 혀로 끊는 소리
    return y * .55
@tag
def harmonica(N, sec, seed='하모니카'):      # 트레몰로 하모니카. 얇은 쇠판 두 장이 조금 어긋나 떨림
    A = lambda k, f: k ** -.62 * (.8 + 1.4 * bump(f, 900, .5) + 1.2 * bump(f, 2000, .5) + .5 * bump(f, 3300, .35)); a = blow(N, sec, A, 4600, .045, .07, .022, (9, 4.8, .3), 45, .38, .3, (.045, 5, .7), -6.5, seed, .10); b = blow(N, sec, A, 4600, .050, .07, .022, (9, 4.8, .3), 40, .38, .3, None, 6.5, seed, .10); return (a + b) * .155
@tag
def accordion(N, sec, seed='아코디언'):
    A = lambda k, f: k ** -.95 * (1 + .8 * bump(f, 800, .7) + .5 * bump(f, 1900, .5)); return sum(blow(N, sec, A, 3300, .09, .10, .004, (0, 5, 1), 0, .2, .5, None, c, seed) for c in (-9, 0, 9)) * .12
@tag
def organ(N, sec, seed='풍금'):      # 풍금. 화음은 음마다 따로 부름
    A = lambda k, f: k ** -1.05 * (1 + .7 * bump(f, 700, .7)) * (1.15 if k % 2 else .8); return sum(blow(N, sec, A, 2700, .055, .07, .003, (0, 5, 1), 0, .15, .5, None, c, seed) for c in (-2.5, 2.5)) * .20
@tag
def whistle(N, sec, seed='휘파람'):
    y = blow(N, sec, lambda k, f: {1: 1, 2: .035, 3: .012}.get(k, 0) + 0 * f, 9000, .035, .06, .055, (16, 5.4, .22), 60, .1, .45, (.09, 1.0, 2.2), 0, seed, .06); return y * .5

# ── 튕기고 두드리는 악기
_c = {}
def memo(f):
    def g(*a):
        k = (f.__name__,) + a; LAST[0] = f.__name__ if f.__name__ != 'hit' else a[0]
        if k not in _c: _c[k] = f(*a); LAST[0] = f.__name__ if f.__name__ != 'hit' else a[0]
        return _c[k]
    return g
@memo
def _body(): r = R('통'); t = T(.18); return sum(g * np.sin(TAU * f * t + i) * np.exp(-t / d) for i, (f, d, g) in enumerate([(103, .045, 1.0), (204, .032, 1.0), (372, .020, .7), (548, .014, .6), (810, .010, .5), (1240, .006, .45), (2100, .004, .4)])) * .0017 + np.concatenate([[1], np.zeros(len(t) - 1)])
@memo
def guitar(m, d, v):      # 통기타 쇠줄. d초 뒤에 손으로 막음
    f = hz(m); sec = min(3.6, d + .35); t = T(sec); r = R(f'줄{m}{v}'); y = np.zeros(len(t)); b = .19 + .02 * r.uniform(-1, 1); t0 = 2.3 * (110 / f) ** .42
    for k in range(1, 46):
        fk = f * k * np.sqrt(1 + 9e-5 * k * k)
        if fk > 8200: break
        a = np.sin(np.pi * k * b) / k ** 1.05 * np.exp(-fk / (2600 + 2600 * v)); tau = t0 / (1 + (fk / 1500) ** 1.15); u = t[:int(tau * 13 * SR)]; y[:len(u)] += a * (np.sin(TAU * fk * u) * np.exp(-u / tau) * .75 + np.sin(TAU * (fk + .35 + .02 * k) * u + .4) * np.exp(-u / (tau * 1.9)) * .30)
    y = y * (1 - np.exp(-t / .0012)) * np.where(t > d, np.exp(-(t - d) / .05), 1); y = pad(conv(y, _body()), len(t)); put(y, bp(burst(.02, .0022, r), 2600, .8), 0, .22 * v); return fade(y, .0005, .02) * v * .55
@memo
def mute(m, v):      # 손바닥으로 줄을 막고 튕김
    y = guitar(m, .06, v)[:int(.3 * SR)]; return fade(lp(y, 1600), 0, .05) * 1.3
@memo
def piano(m, d, v):      # 낡은 업라이트를 살살
    f = hz(m); sec = min(5, d + .8); t = T(sec); y = np.zeros(len(t)); t0 = 2.8 * (262 / f) ** .55; r = R(f'건반{m}')
    for k in range(1, 24):
        fk = f * k * np.sqrt(1 + 3.2e-4 * k * k)
        if fk > 7000: break
        a = (abs(np.sin(np.pi * k / 7.6)) + .08) / k ** 1.0 * np.exp(-fk / (900 + 1900 * v)); tau = t0 / (1 + .16 * k); u = t[:int(tau * 11 * SR)]; e = a / 3 * (.7 * np.exp(-u / (tau * .5)) + .3 * np.exp(-u / (tau * 1.7))); y[:len(u)] += e * sum(np.sin(TAU * fk * (1 + c * 1e-4) * u + c) for c in (-3.2, 0, 2.6))
    y = y * (1 - np.exp(-t / .0022)) * np.where(t > d, np.exp(-(t - d) / .11), 1); put(y, lp(burst(.06, .009, r), 520), 0, .30 * v); return fade(y, .0005, .05) * v * .9
@memo
def xylo(m, v):      # 실로폰. 쇠막대를 플라스틱 채로
    f = hz(m); r = R(f'채{m}'); L = [(f, .42 * (1000 / f) ** .5, 1), (f * 2.756, .13, .24 * v), (f * 5.40, .04, .06 * v)]; y = modes(1.4, L, 0); put(y, lp(burst(.02, .0016, r), 5000), 0, .35 * v); return fade(y, .0004, .1) * v * .42
@memo
def bass(m, d, v):      # 퉁기는 낮은 줄
    f = hz(m); t = T(min(2.2, d + .2)); y = sum(np.sin(TAU * f * k * t + k) * np.sin(np.pi * k * .28) / k ** 1.25 * np.exp(-t / (.75 / (1 + .35 * k))) for k in range(1, 13)); y = y * (1 - np.exp(-t / .003)) * np.where(t > d, np.exp(-(t - d) / .04), 1); return fade(y, .001, .02) * v * .75

# ── 두드리는 것
@memo
def hit(n, v, i=0):
    r = R(f'{n}{i}')
    if n == 'casta': y = ring(burst(.09, .0012, r), [(1650 * (1 + .04 * i), 8, 2.2), (2900, 7, 1.1), (980, 5, .8)]) * .9      # 캐스터네츠
    elif n == 'tri_': y = modes(1.6, [(2450, .55, .5), (3890, .45, .35), (5330, .30, .18), (6900, .18, .08)]) * .12      # 트라이앵글. 귀 안 아프게 낮춤
    elif n == 'tamb': y = lp(hp(sum(put(np.zeros(int(.22 * SR)), modes(.16, [(r.uniform(4200, 7200), .022, 1), (r.uniform(3000, 4200), .016, .6)]), r.uniform(0, .02), r.uniform(.2, .6)) for _ in range(9)), 2500), 8000) * .16 + pad(lp(burst(.05, .006, r), 900), int(.22 * SR)) * .4
    elif n == 'snare': y = ring(burst(.2, .055, r), [(2600, .8, .8)]) * .5 + modes(.2, [(212, .045, .5), (338, .030, .3)]) * .6 + burst(.2, .004, r) * .25
    elif n == 'big': y = thump(.5, 120, 62, .02, .13, .002) * .95 + pad(lp(burst(.06, .008, r), 900), int(.5 * SR)) * .5
    elif n == 'shake': y = hp(burst(.09, .022, r, .012), 3800); y = lp(y, 9000) * .22
    elif n == 'clap': y = sum(put(np.zeros(int(.22 * SR)), bp(burst(.14, .013 if k == 2 else .004, r), 1250 * r.uniform(.9, 1.15), 1.1), k * .009 + r.uniform(0, .003)) for k in range(3)) * 1.6
    elif n == 'cajon': y = thump(.3, 130, 72, .015, .07) * .9 + pad(lp(burst(.06, .006, r), 1400), int(.3 * SR)) * .7
    elif n == 'cajons': y = ring(burst(.16, .018, r), [(620, 1.2, 1.0), (2300, .9, .9)]) * .9 + thump(.16, 210, 160, .01, .02) * .3
    elif n == 'kung': y = thump(.45, 150, 82, .03, .13, .001) * .9 + pad(ring(burst(.08, .010, r), [(230, 2, 1.4), (420, 2, .8)]), int(.45 * SR)) * .6      # 장구 왼쪽 가죽
    elif n == 'deok': y = modes(.2, [(392, .045, .7), (786, .032, .5), (1240, .018, .3)]) * .5 + pad(bp(burst(.05, .0022, r), 2400, .7), int(.2 * SR)) * 1.3      # 장구 오른쪽 채
    elif n == 'nk': y = thump(.18, 300, 52, .018, .06, .0002) * .8      # 게임기 쿵
    elif n == 'ns': x = np.repeat(np.sign(white(int(.14 * SR / 5) + 1, r)), 5)[:int(.14 * SR)]; y = lp(x * np.exp(-T(.14)[:len(x)] / .035), 7000) * .35
    elif n == 'nh': x = np.repeat(np.sign(white(int(.05 * SR / 3) + 1, r)), 3)[:int(.05 * SR)]; y = lp(hp(x * np.exp(-T(.05)[:len(x)] / .010), 3500), 8000) * .20
    return fade(y, .0002, .01) * v

# ── 게임기 소리. 네모난 파형 셋이랑 계단 삼각파
@tag
def chip(N, sec, duty=.25, vib=(12, 6, .18), dec=.0, lv=.20, glide=.001, top=7500):
    n = int(sec * SR); y = np.zeros(n)
    for t0, d, p, v in N:
        t = T(d); f = hz(p); fv = f * 2 ** (vib[0] / 1200 * np.sin(TAU * vib[1] * t) * sm((t - vib[2]) / .12)); ph = np.cumsum(fv) / SR; e = np.exp(-t / dec) if dec else (.72 + .28 * np.exp(-t / .07)); e = np.round(e * v * 15) / 15 * np.clip(t / .001, 0, 1) * np.clip((d - t) / .004, 0, 1); s = np.zeros(len(t))
        for k in range(1, int(min(60, 15000 / f)) + 1): s += 2 / (k * np.pi) * np.sin(np.pi * k * duty) * np.cos(TAU * k * ph) / np.sqrt(1 + (k * f / top) ** 4)
        put(y, s * e, t0, lv)
    return y
@tag
def tri(N, sec, lv=.42):
    n = int(sec * SR); y = np.zeros(n)
    for t0, d, p, v in N: t = T(d); ph = np.cumsum(np.full(len(t), hz(p))) / SR % 1; w = np.round((4 * np.abs(ph - .5) - 1) * 7.5) / 7.5; put(y, lp(w, 6000) * v * np.clip(t / .002, 0, 1) * np.clip((d - t) / .006, 0, 1), t0, lv)
    return y
