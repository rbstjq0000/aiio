# 소리 계산에 같이 쓰는 도구. 블렌더에 딸린 파이썬(numpy 들어 있음)으로 돌림. 녹음은 하나도 안 씀
import os
os.environ.setdefault('OPENBLAS_NUM_THREADS', '1')
import numpy as np, wave, ctypes
try: ctypes.windll.kernel32.SetPriorityClass(ctypes.windll.kernel32.GetCurrentProcess(), 0x4000)      # 다른 일 안 느려지게
except Exception: pass
SR = 44100; TAU = 2 * np.pi
def T(sec): return np.arange(int(round(sec * SR))) / SR
def R(seed): return np.random.default_rng(abs(hash(seed)) % (2 ** 32) if not isinstance(seed, str) else sum(ord(c) * 131 ** i for i, c in enumerate(seed)) % (2 ** 32))
def white(n, r): return r.uniform(-1, 1, int(n))
def pad(x, n): return x[:n] if len(x) >= n else np.concatenate([x, np.zeros(n - len(x))])
def put(a, x, at, g=1.0):      # a의 at초 자리에 x를 얹음
    i = int(round(at * SR)); j = max(0, -i); i = max(0, i); m = min(len(a) - i, len(x) - j)
    if m > 0: a[i:i + m] += x[j:j + m] * g
    return a
def sm(x): x = np.clip(x, 0, 1); return x * x * (3 - 2 * x)

# ── 거르기. 앞으로 안 번지게(원인보다 먼저 울리지 않게) 되먹임 필터를 그대로 주파수 쪽에서 곱함
def _h(b, a, n): z = np.exp(-1j * TAU * np.arange(n // 2 + 1) / n); return (b[0] + b[1] * z + b[2] * z * z) / (a[0] + a[1] * z + a[2] * z * z)
def bq(x, kind, f, q=.707, db=0):
    f = min(f, SR * .48); w = TAU * f / SR; c, s = np.cos(w), np.sin(w); al = s / (2 * q); A = 10 ** (db / 40)
    if kind == 'lp': b = [(1 - c) / 2, 1 - c, (1 - c) / 2]; a = [1 + al, -2 * c, 1 - al]
    elif kind == 'hp': b = [(1 + c) / 2, -(1 + c), (1 + c) / 2]; a = [1 + al, -2 * c, 1 - al]
    elif kind == 'bp': b = [al, 0, -al]; a = [1 + al, -2 * c, 1 - al]
    elif kind == 'pk': b = [1 + al * A, -2 * c, 1 - al * A]; a = [1 + al / A, -2 * c, 1 - al / A]
    elif kind == 'hs': k = 2 * np.sqrt(A) * al; b = [A * ((A + 1) + (A - 1) * c + k), -2 * A * ((A - 1) + (A + 1) * c), A * ((A + 1) + (A - 1) * c - k)]; a = [(A + 1) - (A - 1) * c + k, 2 * ((A - 1) - (A + 1) * c), (A + 1) - (A - 1) * c - k]
    if len(x) > 100000:      # 긴 건 짧은 울림으로 바꿔서 토막토막
        k = tuple(np.round(b + a, 12)); h = _bh.get(k)
        if h is None: h = _bh[k] = np.fft.irfft(_h(b, a, 32768), 32768)[:16384]
        return oconv(x, h)[:len(x)]
    n = 1 << int(np.ceil(np.log2(len(x) + 8192))); return np.fft.irfft(np.fft.rfft(x, n) * _h(b, a, n), n)[:len(x)]
_bh = {}
def oconv(x, h, B=65536):
    s = B - len(h) + 1; H = np.fft.rfft(h, B); y = np.zeros(len(x) + len(h) - 1 + B)
    for i in range(0, len(x), s): y[i:i + B] += np.fft.irfft(np.fft.rfft(x[i:i + s], B) * H, B)
    return y[:len(x) + len(h) - 1]
def lp(x, f, q=.707): return bq(x, 'lp', f, q)
def hp(x, f, q=.707): return bq(x, 'hp', f, q)
def bp(x, f, q=1): return bq(x, 'bp', f, q)
def pk(x, f, q, db): return bq(x, 'pk', f, q, db)
def conv(x, h):
    if len(x) > 100000 and len(h) < 180000: return oconv(x, h, 1 << int(np.ceil(np.log2(len(h) * 3))))
    m = len(x) + len(h) - 1; n = 1 << int(np.ceil(np.log2(m))); return np.fft.irfft(np.fft.rfft(x, n) * np.fft.rfft(h, n), n)[:m]

# ── 재료
def modes(sec, L, t0=None):      # L: (높이, 꺼지는 시간, 세기) 여럿. 딱딱한 게 울리는 소리
    t = T(sec); y = np.zeros(len(t))
    for i, (f, d, a) in enumerate(L):
        if f < SR * .45: y += a * np.sin(TAU * f * t + (i * 1.7 if t0 is None else t0)) * np.exp(-t / d)
    return y
def thump(sec, f0, f1, bend, dec, atk=.0008):      # 높이가 뚝 떨어지는 낮은 울림
    t = T(sec); f = f1 + (f0 - f1) * np.exp(-t / bend); return np.sin(TAU * np.cumsum(f) / SR) * np.exp(-t / dec) * np.clip(t / atk, 0, 1)
def burst(sec, dec, r, atk=.0001): t = T(sec); return white(len(t), r) * np.exp(-t / dec) * np.clip(t / atk, 0, 1)
def ring(x, L):      # x로 두드려서 L(높이, 날카로움, 세기)을 울림
    return sum(bp(x, f, q) * g for f, q, g in L)
def hiss(sec, fc, wide, amp, r, win=512):      # 높이가 움직이는 바람 소리. fc, wide(옥타브), amp는 0~1을 받는 함수
    n = int(round(sec * SR)); hop = win // 4; w = np.hanning(win + 1)[:-1]; x = white(n + win * 2, r); y = np.zeros(n + win * 2); fr = np.fft.rfftfreq(win, 1 / SR); fr[0] = 1; lf = np.log2(fr)
    for i in range(0, n + win, hop):
        u = np.clip((i - win / 2) / n, 0, 1); g = np.exp(-.5 * ((lf - np.log2(fc(u))) / wide(u)) ** 2) * amp(u); y[i:i + win] += np.fft.irfft(np.fft.rfft(x[i:i + win] * w) * g) * w
    return y[win // 2:win // 2 + n] / 1.5
def train(sec, rate, grain, r, jit=.12):      # rate(u)로 이어지는 낱소리. grain(u, r)이 낱소리 하나
    y = np.zeros(int(round(sec * SR))); t = 0.0
    while t < sec: u = t / sec; put(y, grain(u, r), t); t += max(.0004, (1 + jit * r.uniform(-1, 1)) / max(1e-3, rate(u)))
    return y
def grains(sec, n, amp, lo, hi, r, dec=(.0008, .004), q=0):      # 모래알 n개. 하나하나가 짧은 울림
    y = np.zeros(int(round(sec * SR))); ps = r.uniform(0, 1, n * 3); ps = ps[r.uniform(0, 1, len(ps)) < amp(ps)][:n]
    for u in ps:
        d = r.uniform(*dec); f = np.exp(r.uniform(np.log(lo), np.log(hi))); m = int(d * 6 * SR); t = np.arange(m) / SR; put(y, np.sin(TAU * f * t + r.uniform(0, 6)) * np.exp(-t / d) * r.uniform(.15, 1) ** 2, u * sec)
    return y
def clip(x, k=1.0): return np.tanh(x * k) / np.tanh(k)
def fade(x, a=.0005, b=.01): x = x.copy(); i, j = max(1, int(a * SR)), min(len(x), max(1, int(b * SR))); x[:i] *= np.linspace(0, 1, i); x[-j:] *= np.linspace(1, 0, j) ** 1.5; return x
def norm(x, p=.95): return x * p / max(1e-9, np.abs(x).max())
def echo(x, taps, tail=0):      # 벽에 부딪혀 돌아온 소리. (늦은 만큼, 세기, 먹먹한 정도)
    y = pad(x, len(x) + int(tail * SR)); src = y.copy()
    for d, g, f in taps: put(y, lp(src, f), d, g)
    return y
_ir = {}
def room(sec, bright=5000, dens=1.0, pre=.008, seed='방', lows=180):      # 방 울림 두 쪽(왼, 오)
    k = (sec, bright, dens, pre, seed, lows)
    if k not in _ir:
        out = []
        for ch in 'lr':
            r = R(seed + ch); t = T(sec * 1.3); x = white(len(t), r) * np.exp(-6.9 * t / sec) * np.clip(t / .004, .3, 1); hi = lp(x, bright); lo = lp(x, bright * .3); m = np.exp(-t / (sec * .25)); y = hp(hi * m + lo * (1 - m), lows); y = np.concatenate([np.zeros(int(pre * SR)), y])
            for j in range(7): put(y, np.array([1.0]), pre * .5 + r.uniform(.002, .045), r.uniform(-.5, .5) * 3)
            out.append(y / np.sqrt((y ** 2).sum()))
        _ir[k] = out
    return _ir[k]
def wet(x, sec=.35, mix=.12, bright=4500, **k):      # 한 줄짜리에 울림
    h = room(sec, bright, **k)[0]; y = conv(x, h); return pad(x, len(y)) + y * mix * 3

# ── 크기 재기. 귀에 들리는 크기로(낮은 소리 덜 치고 높은 소리 더 침)
def ears(x): return bq(hp(x, 60, .5), 'hs', 1600, .707, 4)
def loud(x, win=.05):      # 제일 큰 토막의 크기
    y = ears(np.asarray(x, float)); w = max(1, int(win * SR)); 
    if len(y) < w: y = pad(y, w)
    c = np.cumsum(np.concatenate([[0], y ** 2])); return float(np.sqrt(((c[w:] - c[:-w]) / w).max() + 1e-12))
def lufs(x):      # 노래 크기. 조용한 토막은 뺌
    x = np.atleast_2d(x); p = sum(ears(c) ** 2 for c in x); w = int(.4 * SR); c = np.cumsum(np.concatenate([[0], p])); b = (c[w::w // 4] - c[:-w:w // 4][:len(c[w::w // 4])]) / w; b = b[b > b.max() * .01]; return -0.7 + 10 * np.log10(b.mean() + 1e-12)
def save(p, x, rate=SR):
    os.makedirs(os.path.dirname(p), exist_ok=True); x = np.atleast_2d(x); d = (np.clip(x, -1, 1).T * 32767).round().astype('<i2')
    with wave.open(p, 'wb') as w: w.setnchannels(x.shape[0]); w.setsampwidth(2); w.setframerate(int(rate)); w.writeframes(d.tobytes())
def load(p):
    with wave.open(p) as w: d = np.frombuffer(w.readframes(w.getnframes()), '<i2').reshape(-1, w.getnchannels()).T / 32768; return d, w.getframerate()
def warp(x, k):      # 빠르게(k>1) 틀기. 유니티 pitch랑 같음
    n = int(len(x) / k); return np.interp(np.arange(n) * k, np.arange(len(x)), x)
def look(x, rate=SR):      # 눈으로 보는 소리: 무게중심, 높은 쪽, 낮은 쪽
    n = 1 << int(np.ceil(np.log2(max(65536, len(x))))); c = np.abs(np.fft.rfft(x, n)) ** 2; f = np.fft.rfftfreq(n, 1 / rate); s = c.sum() + 1e-12; return (c * f).sum() / s, c[f > 5000].sum() / s * 100, c[f < 200].sum() / s * 100
