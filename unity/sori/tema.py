# 메인 테마곡. 셋 다 새로 지은 가락.  python tema.py <나올 폴더> haejigi|banghak|jip   악보만 살피기: python tema.py -see
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import akgi, hashlib, inspect; from ak import *
Q.update({'6': [0, 4, 7, 9], 'm6': [0, 3, 7, 9], 'sus4': [0, 5, 7], '7sus4': [0, 5, 7, 10], 'add9': [0, 2, 4, 7]})
TEMA = {
 # 천천히 올라가다 뚝 내려앉는 가락. 후렴에서 터짐
 'haejigi': dict(n='해 지기 전에', bpm=77, div=16, beats=4, slow={34: .95, 35: .88, 36: .78}, part=dict(intro=0, a=2, b=10, c=18, d=26, end=34),
   ch='G|Cm/G|G|D/F#|Em7|Bm7|C|G/B|Am7|D7|G|D/F#|Em7|Dm7 G7|Cmaj7|Cm|G/D Em7|Am7 D7|C|D/C|Bm7|Em7|Am7|D7|G|G7|C|D|B7/D#|Em7|Am7|D7|G|Em7|Cmaj7|Cm|G',
   m='r16|r16|r4 d42 g42 a42 b44 g42|a46 g42 f#44 d44|r4 e42 g42 b42 d54 b42|a412 r4|r4 c52 b42 c52 e54 c52|b46 a42 g44 d44|r4 c42 e42 a44 g42 f#42|a412 r4|'
     'r4 d42 g42 a42 b44 d52|d56 a42 a48|r4 e42 g42 b42 d54 e52|f54 e52 d52 b44 r4|r4 c52 d52 e52 g54 e52|d#56 d52 c58|b44 d54 b44 g44|a46 b42 c54 d54|'
     'e56 d52 e54 g54|f#56 d52 a48|d56 b42 d54 f#54|e58 r2 b42 d52 e52|g56 e52 c54 e54|d56 c52 a48|b48 g48|r4 g42 b42 d54 f54|'
     'e56 d52 e54 g54|a58 g52 f#52 d54|f#56 d#52 b44 f#54|g58 r2 e52 d52 b42|c56 d52 e54 g54|f#54 e52 d52 a44 b44|g416|r4 d42 g42 a42 b44 g42|r4 e42 g42 b42 d54 b42|c54 d#54 c58|b416'),
 # 뛰어나가는 가락. 한 칸씩 올라가며 되풀이
 'banghak': dict(n='여름방학', bpm=114, div=8, beats=4, slow={37: .93, 38: .80}, part=dict(intro=0, a=4, b=12, c=20, d=28, end=36),
   ch='C|Am7|Dm7|G7|C|Am7|Dm7|G7|Em7|A7|Dm7 G7|C|C|Am7|Dm7|G7|C7|F|Dm7 G7|C|F|G/F|Em7|Am7|Dm7|Fm|C/G|D7 G7|C|Am7|Dm7|G7|C7|F|Dm7 G7|Am7|Dm7 G7|C|C',
   m='r8|r8|r8|r8|g41 a41 c52 c51 d51 e52|e51 d51 c52 a44|f41 a41 c52 c51 d51 f52|e51 d51 b42 g44|g41 b41 d52 d51 e51 g52|g51 e51 c#52 a44|d52 f52 e51 d51 b42|c54 r4|'
     'g41 a41 c52 c51 d51 e52|e51 d51 c52 a44|f41 a41 c52 c51 d51 f52|e51 d51 b42 g44|e51 e51 g52 e51 d51 c52|a42 c52 f54|e51 d51 c51 d51 e52 d52|c54 r4|'
     'c53 a41 c52 f52|d53 b41 d54|e53 d51 b42 g42|c56 r2|d53 c51 d52 a52|g#54 f54|e53 f51 g52 e52|f#52 d52 f52 d52|'
     'g41 a41 c52 c51 d51 e52|e51 d51 c52 a44|f41 a41 c52 c51 d51 f52|e51 d51 b42 g44|e51 e51 g52 e51 d51 c52|a42 c52 f54|e51 d51 c51 d51 e52 d52|c54 r1 g41 a41 c51|d52 f52 e51 d51 b42|c58|r8'),
 # 다섯 음으로 부르는 자장가. 여섯 박
 'jip': dict(n='불 켜진 집', bpm=50, div=12, beats=2, slow={36: .92, 37: .84, 38: .72}, part=dict(intro=0, a=4, b=12, c=20, d=28, end=36),
   ch='F|Bbmaj7|F|C|F|Dm7|Bbmaj7|C|F/A|Bbmaj7|Gm7 C7|F|F|A7/C#|Dm7|G7/B|Bbmaj7|Bbm|F/C C7|F|Bbmaj7|C/Bb|Am7|Dm7|Gm7|A7|Dm7|Gm7 C7|F|A7/C#|Dm7|G7/B|Bbmaj7|Bbm|F/C C7|Dm7|Gm7 C7|F|F',
   m='r12|r12|r12|r12|c54 d52 c56|a44 g42 f46|d44 f42 g44 a42|g412|c54 d52 f54 d52|c54 a42 g44 f42|g44 a42 g44 e42|f412|'
     'c54 d52 c56|a44 g42 e46|d44 f42 a44 d52|b48 g44|a#44 d52 f54 d52|c#54 a#42 f46|a44 c52 a#44 g42|f412|'
     'd56 f54 d52|e56 g54 e52|c54 e52 g56|f56 e54 d52|d56 a#44 d52|c#56 e54 a52|a56 f54 d52|g56 e54 c52|'
     'c54 d52 c56|a44 g42 e46|d44 f42 a44 d52|b48 g44|a#44 d52 f54 d52|c#54 a#42 f46|a44 c52 a#44 g42|f48 a44|g44 a42 g44 e42|f412|r12')}
SONGS.update(TEMA)
class Tune(Score):      # 끝에서 느려지는 것까지
    def __init__(s, k):
        super().__init__(k); w = [1 / TEMA[k]['slow'].get(b, 1) for b in range(s.F)]; s.t0 = np.concatenate([[0], np.cumsum(w)]) * s.bar; s.w = w + [1]; s.p = TEMA[k]['part']; s.sec = s.t0[-1] + 3.2
    def at(s, bar, step=0):
        while step >= s.div: bar += 1; step -= s.div
        bar = min(int(bar), s.F); base = Score.at(s, 0, step); return s.t0[bar] + base * s.w[bar]
    def chord_at(s, x): bar = min(s.F - 1, int(np.searchsorted(s.t0, x + 1e-4, 'right') - 1)); c = s.ch[bar]; return chord(c[min(len(c) - 1, int((x + 1e-4 - s.t0[bar]) / (s.bar * s.w[bar]) * len(c)))])
    def sing(s, a, b, up=0, v=1.0, gap=.97):      # 네 마디마다 부풀었다 가라앉음
        o = []
        for t, d, p in s.mel:
            bar, st = divmod(t, s.div)
            if a <= bar < b: x, y = s.at(bar, st), s.at(bar, st + d); u = ((bar - a) % 4 + st / s.div) / 4; o.append((x, (y - x) * gap, p + up, float(np.clip(v * (.80 + .16 * np.sin(np.pi * min(1, u * 1.15)) + (.05 if st % s.beat == 0 else 0)), .05, 1))))
        return o
    def line(s, txt, a, v=.8):      # 따로 적은 가락
        L, n = parse(txt, s.div); return [(s.at(a + t // s.div, t % s.div), (s.at(a + (t + d) // s.div, (t + d) % s.div) - s.at(a + t // s.div, t % s.div)) * .99, p, v) for t, d, p in L]

# ── 더한 악기
# 여럿이 켜는 현은 사용자가 거슬린다고 해서 뺌(2026-12-26). 이어서 부는 소리도 휘파람 하나만 남김
@memo
def _wood(): r = R('울림판'); t = T(.12); y = white(len(t), r); y = lp(hp(y * np.exp(-t / .022), 110), 2600); y *= .30 / np.sqrt((y ** 2).sum()); y[0] += 1; return fade(y, 0, .03)      # 몇 음만 튀지 않게 고르게 퍼지는 나무 울림
def _ratio(m): return 10 ** (-3.72 + max(0, m - 48) * .030 + max(0, 40 - m) * .012)      # 줄이 뻣뻣해서 배음이 조금씩 높아지는 만큼
CACHE = os.environ.get('SORI_CACHE')
def _keep(k, f):      # 한 번 만든 건 남겨 둠. 계산식을 고치면 이름도 바뀌어서 새로 만듦
    q = os.path.join(CACHE, hashlib.md5(k.encode()).hexdigest() + '.npy') if CACHE else None
    if q and os.path.exists(q): return np.load(q)
    y = f()
    if q:
        w = q + f'.{os.getpid()}.npy'; np.save(w, y)
        try: os.replace(w, q)
        except PermissionError: os.remove(w)      # 옆에서 같은 걸 먼저 만들어 읽는 중
    return y
LAY = (.30, .46, .62, .78, .94)
@memo
def _string(m, L): return _keep(f'{m} {L} ' + inspect.getsource(_strike) + inspect.getsource(_wood) + inspect.getsource(_ratio) + '2', lambda: _strike(m, LAY[L]))
def _strike(m, v):      # 거실에 있던 피아노 건반 하나. 배음마다 세기랑 꺼지는 때가 다르고, 처음엔 빨리 꺼지다 길게 남음. 두 줄(왼, 오)
    h = 2; f = hz(m); r = R(f'피아노{m}'); t1 = 1.0 * (262 / f) ** .55; t2 = 4.0 * (262 / f) ** .60; n = int(min(5.5, t2 * 2.4) * SR) // (2 * h) * 2; t = np.arange(n, dtype=np.float32) * h / SR; y = np.zeros((2, n), np.float32); B = _ratio(m)
    for k in range(1, 46):
        fk = f * k * np.sqrt(1 + B * k * k)
        if fk > 9800: break
        j = r.normal(0, 1, 5); a = (abs(np.sin(np.pi * k / 8.3)) + .09) / k ** .72 * np.exp(-fk / (1100 + 3300 * v)) * 10 ** (np.clip(j[0], -1.6, 1.6) * 2.4 / 20) / (1 + (75 / fk) ** 2); q = 1 + (.20 * (k - 1)) ** .9 + (fk / 4600) ** 2; q *= 2 ** (.22 * j[1]); u1 = t[:int(t1 / q * 8 * SR / h)]; u2 = t[:int(t2 / q * 8 * SR / h)]; dt = 1 + 2.2e-4 * np.clip(j[2], -1.5, 1.5); z = np.zeros(n, np.float32)
        S = lambda g, u, ph: np.sin((TAU * ((g * np.arange(len(u)) * h / SR) % 1) + ph).astype(np.float32)); z[:len(u1)] += .74 * np.exp(-u1 / (t1 / q)) * S(fk, u1, j[3]); z[:len(u2)] += .26 * np.exp(-u2 / (t2 / q)) * S(fk * dt, u2, j[3] + .5); w = .12 * np.clip(j[4], -1.5, 1.5) + np.clip((m - 62) / 60, -.25, .25); y[0] += a * (1 - w) * z; y[1] += a * (1 + w) * z
    y *= 1 - np.exp(-t / (.0030 - .0018 * v)); y = np.stack([np.fft.irfft(np.pad(np.fft.rfft(c), (0, n // 2)), 2 * n) * 2 for c in y])
    y /= np.sqrt((y[:, :int(.35 * SR)] ** 2).mean()) / .115; w = pad(lp(burst(.05, .007, r), 700) * .24 + bp(burst(.05, .0025, r), 1900, .8) * .10, 2 * n)      # 해머가 나무를 치는 소리
    y = np.stack([fade(pad(conv(c + w * (.5 + .5 * v), _wood()), 2 * n), .0003, .4) for c in y]); e = np.sqrt(np.mean([(ears(c[:int(.4 * SR)]) ** 2).mean() for c in y])); return (y / e * .13 * 10 ** (-1.5 * np.clip((m - 60) / 24, -1, 1.3) / 20)).astype(np.float32)      # 건반마다 귀에 들리는 크기를 맞춤
def upright(m, d, v):      # 세기 다섯 켜 가운데 가까운 걸 골라 크기만 맞추고, d초 뒤에 건반을 뗌
    y = _string(m, int(np.argmin([abs(v - q) for q in LAY]))); i = int(d * SR); e = .10 if m < 72 else .16; n = min(y.shape[1], i + int(e * 7 * SR)); y = y[:, :n].copy(); LAST[0] = 'upright'
    if i < n: y[:, i:] *= np.exp(-np.arange(n - i) / SR / e)
    return y * v ** 1.15
@memo
def nylon(m, d, v):      # 나일론 줄. 살로 뜯어서 둥글둥글
    f = hz(m); sec = min(3.4, d + .3); t = T(sec); r = R(f'나일론{m}{v}'); y = np.zeros(len(t)); t0 = 1.5 * (147 / f) ** .5
    for k in range(1, 26):
        fk = f * k * np.sqrt(1 + 3e-5 * k * k)
        if fk > 5200: break
        a = np.sin(np.pi * k * .27) / k ** 1.25 * np.exp(-fk / (1300 + 1500 * v)); tau = t0 / (1 + (fk / 1100) ** 1.1); u = t[:int(tau * 12 * SR)]; y[:len(u)] += a * np.sin(TAU * fk * u + k) * (.7 * np.exp(-u / (tau * .7)) + .3 * np.exp(-u / (tau * 1.8)))
    y = y * (1 - np.exp(-t / .002)) * np.where(t > d, np.exp(-(t - d) / .07), 1); y = pad(conv(y, akgi._body()), len(t)); put(y, lp(burst(.03, .003, r), 1500), 0, .14 * v); return fade(y, .0008, .03) * v

_src = {}
def part(B, name, f, N, g=1, at=0, **k):      # 이어 부는 줄 하나. 소리 나는 데만 만들고, 만든 것은 남겨 둬서 섞기만 바꿀 때는 다시 안 만듦
    if not N: return
    t0 = max(0, N[0][0] - .1); M = [(round(t - t0, 4), round(d, 4), p, round(v, 3)) for t, d, p, v in N]; sec = round(max(t + d for t, d, *_ in M) + 1.4, 2); q = None
    if CACHE: src = _src.setdefault(0, open(akgi.__file__, encoding='utf8').read()); q = os.path.join(CACHE, hashlib.md5(repr((f.__name__, M, sec, sorted(k.items()), src)).encode()).hexdigest() + '.npy')
    if q and os.path.exists(q): y = np.load(q)
    else:
        y = np.asarray(f(M, sec, **k), np.float32)
        if q: np.save(q, y)
    B.add(name, y.mean(0) if y.ndim > 1 and name[0] != '*' else y, t0 + at, g, 0)
class Band:      # 줄마다 따로 모았다가, 가락보다 몇 데시벨 작게 할지 적은 대로 맞춰서 섞음
    def __init__(s, sec): s.n = int(sec * SR); s.t = {}; s.r = R('밴드'); s.k = []
    def tr(s, name, db, pan=0, wet=.2): s.t[name] = [np.zeros((2 if name[0] == '*' else 1, s.n), np.float32), db, pan, wet]; return name
    def add(s, name, x, at=0, g=1, human=.004):
        b = s.t[name][0]; i = max(0, int((at + (s.r.normal(0, human) if human else 0)) * SR)); x = np.atleast_2d(x)[:, :s.n - i]; b[:, i:i + x.shape[1]] += (x * g).astype(np.float32)
    def out(s, lv=-16, sec=1.7, bright=3600, mix=1.5, hs=2.5):
        d = np.zeros((2, s.n)); w = np.zeros((2, s.n)); s.g = {}
        for k, (b, db, pan, wt) in s.t.items():
            if not np.abs(b).max(): continue
            L = lufs(b if len(b) > 1 else b[0]); g = 10 ** ((db - 20 - L) / 20); s.g[k] = g; a = (pan + 1) * np.pi / 4
            for c, q in enumerate((np.cos(a), np.sin(a))): z = b[c] * g if len(b) > 1 else b[0] * g * q * 1.414; d[c] += z; w[c] += z * wt * .75 + (b[1 - c] if len(b) > 1 else b[0] * q) * g * wt * .25
        y = np.stack([hp(d[c] + pad(conv(w[c], room(sec, bright, seed='큰방')[c]), s.n) * mix, 30) for c in (0, 1)]); y = np.stack([bq(c, 'hs', 3800, .6, hs) for c in y]); y *= 10 ** ((lv - lufs(y)) / 20)
        y *= min(1, .86 / np.abs(y).max()); e = np.nonzero(np.abs(y).max(0) > 10 ** (-54 / 20))[0][-1]; y = y[:, :min(s.n, e + int(.4 * SR))]; m = int(1.6 * SR); y[:, -m:] *= np.linspace(1, 0, m) ** 1.4; return y
    def alone(s, names, a, b, **k):      # 악기 하나만 몇 초. 어느 소리가 거슬리는지 짚어 보라고
        B = Band(b - a + .5); i = int(a * SR); [B.t.__setitem__(q, [s.t[q][0][:, i:i + B.n]] + s.t[q][1:]) for q in names if q in s.t]; return B.out(-20, **k)
def grip(c, lo=52, hi=69): pcs, bs = chord(c); return low(bs, 40), near(pcs, lo, hi)      # 기타 잡는 자리. 낮은 줄 하나랑 윗줄들
def bars(s, a, b):
    for bar in range(a, b):
        for i, c in enumerate(s.ch[bar]): yield bar, i * s.div // len(s.ch[bar]), s.div // len(s.ch[bar]), c

V_ = lambda v: round(round(v / .04) * .04, 2)      # 세기를 칸에 맞춤. 같은 줄은 한 번만 만들게
def key(B, name, p, d, v, t, g=1, human=.007): B.k.append((upright, name, p, d, v, t + B.r.normal(0, human), g))
def pick(B, name, p, d, v, t, g=1, human=.005): B.k.append((nylon, name, p, d, v, t + B.r.normal(0, human), g))
def play(B):      # 같은 건반이나 같은 줄을 다시 치면 앞 소리를 끊음. 안 끊으면 똑같은 소리가 겹쳐서 울렁거림
    last = {}; o = []
    for q in sorted(B.k, key=lambda q: q[5]):
        i = last.get((q[0], q[2]))
        if i is not None:
            e = o[i]; gap = q[5] - e[5]
            if gap < .06:      # 두 손이 같은 건반을 짚으면 센 쪽 하나만
                if q[4] * q[6] > e[4] * e[6]: o[i] = q
                continue
            o[i] = e[:3] + (min(e[3], gap - .012),) + e[4:]
        last[q[0], q[2]] = len(o); o.append(q)
    for f, name, p, d, v, t, g in o: B.add(name, f(p, max(.05, d), v) if f is upright else f(p, round(max(.1, d), 1), V_(v)), t, g, 0)
    B.k = []

def haejigi():      # 피아노가 부르고, 통기타가 받고, 후렴은 둘이 같이. 악기는 피아노, 통기타, 낮은 줄 셋뿐
    s = Tune('haejigi'); B = Band(s.sec); P = s.p; F = s.F; r = R('손')
    for q in (('*노래', 0, 0, .22), ('*왼손', -6.5, 0, .24), ('기타노래', -1.0, -.12, .24), ('기타', -8.5, -.32, .20), ('베이스', -11, 0, .04)): B.tr(*q)
    for t, d, p, v in s.sing(P['a'], P['b'], 0, .72) + s.sing(P['end'] - 1, F, 0, .60): key(B, '*노래', p, d + .5, v, t)
    for a, b, v0 in ((P['c'], P['d'], .84), (P['d'], P['end'] - 1, .94)):      # 후렴은 옥타브로 짚고, 긴 음에는 화음을 밑에 하나 댐
        for t, d, p, v in s.sing(a, b, 0, v0):
            key(B, '*노래', p, d + .4, v, t); key(B, '*노래', p + 12 if a == P['d'] else p - 12, d + .3, v * .62, t + .004)
            if d > .7: q = [x for x in near(s.chord_at(t)[0], p - 9, p - 3)]; key(B, '*노래', q[-1], d + .3, v * .58, t + .006) if q else None
    for t, d, p, v in s.sing(P['b'], P['c'], 0, .86): pick(B, '기타노래', p, d + .5, v, t)
    for bar, st0, w, c in bars(s, 0, F):
        pcs, bs = chord(c); b0 = low(bs, 36); m = near(pcs, b0 + 6, 64)[:4]; m = m if len(m) > 2 else near(pcs, b0 + 4, 67)[:4]; big = P['c'] <= bar < P['end']; last = bar == F - 1; end = s.at(bar, st0 + w); gt = P['b'] <= bar < P['c']
        pat = [b0, m[0], m[1], m[-1], m[1], m[-1], m[0], m[1]] if not big else [b0, m[0], m[1], m[-1], b0 + 12, m[1], m[-1], m[1]]; base = .40 if bar < P['b'] or bar >= P['end'] else .36 if gt else .56
        for j in range(w // 2):      # 왼손. 발판을 밟은 것처럼 화음이 바뀔 때까지 남김
            if last and j > 4: break
            if gt and j % 2: continue
            t = s.at(bar, st0 + j * 2); key(B, '*왼손', pat[j % 8], (3.4 if last else end - t + .1), base * (1.18 if j == 0 else .92 if j % 4 == 0 else .74) * r.uniform(.94, 1.06), t)
        if big and w == 16: key(B, '*왼손', b0 - 12 if b0 > 40 else b0 + 7, end - s.at(bar) - .05, base * .9, s.at(bar) + .003)
        if (bar >= P['a'] + 4 and not gt and bar < P['end']):      # 통기타. 1절은 뒤쪽부터 살짝, 후렴은 줄을 고르게
            g0, u = grip(c, 55, 71); pg = [g0, u[0], u[1], u[2 % len(u)], u[3 % len(u)], u[2 % len(u)], u[1], u[2 % len(u)]]
            for j in range(w // 2): pick(B, '기타', pg[j], 1.5 if j else 2.0, .70 if j == 0 else .54 if j % 2 == 0 else .44, s.at(bar, st0 + j * 2), .75 if not big else 1)
        if big: B.add('베이스', bass(low(bs, 31), round((end - s.at(bar, st0)) * .92, 1), .7), s.at(bar, st0), 1, .003)
    play(B); s.one = [('피아노', ('*노래', '*왼손'), P['c']), ('통기타', ('기타노래', '기타'), P['b'])]; s.how = dict(sec=1.2, bright=3800, mix=1.2, hs=2.5); return s, B, B.out(-17, **s.how)

def banghak():      # 통기타 긁고 휘파람. 실로폰이 받고, 가운데는 통기타 혼자 부르다가, 다시 다 같이
    s = Tune('banghak'); B = Band(s.sec); P = s.p; F = s.F
    for q in (('휘파람', -1, .05, .24), ('실로폰', -4, .22, .22), ('기타노래', -1, .05, .22), ('기타', -6.5, -.35, .14), ('기타2', -9.5, .40, .16), ('베이스', -7.5, 0, .04), ('카혼', -10, .02, .10), ('흔들', -22, .4, .1)): B.tr(*q)
    part(B, '휘파람', whistle, s.sing(P['a'], P['b'], 12, .9), 1); part(B, '휘파람', whistle, s.sing(P['d'], F, 12, .9), 1, seed='휘파람2')
    for t, d, p, v in s.sing(P['b'], P['c'], 12, .95): B.add('실로폰', xylo(p, V_(v)), t, 1, .005)
    for t, d, p, v in s.sing(P['d'], F, 12, .8):
        if d > .2: B.add('실로폰', xylo(p, V_(v * .7)), t, .55, .005)
    for t, d, p, v in s.sing(P['c'], P['d'], 0, .92): pick(B, '기타노래', p, d + .35, v, t)
    for bar in range(F):
        last = bar >= F - 2; mid = P['c'] <= bar < P['d']; quiet = P['c'] <= bar < P['c'] + 4
        for q, up, v in ((0, 0, .85), (2, 0, .60), (3, 1, .48), (5, 1, .55), (6, 0, .64), (7, 1, .46)):
            c = s.ch[bar][min(len(s.ch[bar]) - 1, q * len(s.ch[bar]) // 8)]; b0, u = grip(c, 52, 67)
            if last and (q > 0 or bar == F - 1): break
            if quiet: continue
            sh = u[::-1][:4] if up else [b0] + u[:5]; [B.add('기타', guitar(p, 2.4 if last else .30 if q else .42, round(v * (1 - .05 * j), 2)), s.at(bar, q) + j * (.008 if up else .012), .7 if mid else 1, .002) for j, p in enumerate(sh)]
        if not last and bar >= P['b']:
            for q in range(8): c = s.ch[bar][min(len(s.ch[bar]) - 1, q * len(s.ch[bar]) // 8)]; b0, u = grip(c, 57, 72); pick(B, '기타2', b0 if q == 0 else u[(0, 2, 1, 3, 2, 3, 1, 2)[q] % len(u)], .7, .7 if q == 0 else .5, s.at(bar, q), 1.3 if quiet else .8)
        if bar >= 2 and not last:
            c0, c1 = s.ch[bar][0], s.ch[bar][-1]; r0, r1 = low(chord(c0)[1], 33), low(chord(c1)[1], 33); r1 = r1 if c1 != c0 else (r0 + 7 if r0 < 39 else r0 - 5) if '/' not in c0 else r0
            for q, p, d, v in ((0, r0, .34, .9), (3, r0, .16, .55), (4, r1, .34, .85), (7, r1, .14, .5)): B.add('베이스', bass(p, d, v), s.at(bar, q), .7 if quiet else 1, .003)
        elif last and bar == F - 2: B.add('베이스', bass(36, 2, .9), s.at(bar), 1)
        if last: continue
        if bar >= P['a'] and not quiet:
            for q, v in ((0, .9), (3, .5), (4, .75)): B.add('카혼', hit('cajon', v, 0), s.at(bar, q), 1, .002)
            for q in (2, 6): B.add('카혼', hit('cajons', .62, bar % 3), s.at(bar, q), .8, .003)
            if bar % 8 == 3: [B.add('카혼', hit('cajons', .40 + .10 * j, j), s.at(bar, 5 + j), .8, .003) for j in range(3)]
        if bar >= P['b'] and not mid: [B.add('흔들', hit('shake', .85 if q % 2 else .5, q % 4), s.at(bar, q), 1, .003) for q in range(8)]
    for t, d, p, v in s.line('g51 r1 e51 r1 g51 a51 g52|r8|g51 r1 e51 r1 g51 a51 g52|r4 d51 e51 f51 g51', 0, .7): B.add('실로폰', xylo(p + 12, .6), t, .8)
    play(B); s.one = [('휘파람', ('휘파람',), P['a']), ('실로폰', ('실로폰',), P['b']), ('통기타', ('기타', '기타노래', '기타2'), P['c'] + 2), ('카혼(북)', ('카혼', '흔들'), P['b'])]; s.how = dict(sec=.8, bright=4000, mix=1.2, hs=1.5); return s, B, B.out(-17, **s.how)

def jip():      # 끝까지 피아노 혼자
    s = Tune('jip'); B = Band(s.sec); P = s.p; F = s.F; lag = lambda t: t + .035 * np.sin(t * .9) + .02 * np.sin(t * 2.3); r = R('밤')
    for q in (('*노래', 0, 0, .28), ('*왼손', -6, 0, .30)): B.tr(*q)
    for a, b, v0, oc in ((P['a'], P['b'], .66, 0), (P['b'], P['c'], .72, 0), (P['c'], P['d'], .86, -12), (P['d'], P['end'], .74, 12), (P['end'], F, .60, 0)):
        for t, d, p, v in s.sing(a, b, 0, v0):
            key(B, '*노래', p, d + .6, v, lag(t), 1, .008)
            if oc: key(B, '*노래', p + oc, d + .4, v * .52, lag(t) + .005, 1, .008)
            if a >= P['b'] and d > 1.0: q = near(s.chord_at(t)[0], p - 9, p - 3); key(B, '*노래', q[-1], d + .3, v * .50, lag(t) + .012, 1, .008) if q else None
    for bar, st0, w, c in bars(s, 0, F):
        pcs, bs = chord(c); b0 = low(bs, 36); m = near(pcs, b0 + 6, 64)[:4]; m = m if len(m) > 2 else near(pcs, b0 + 4, 67)[:4]; last = bar == F - 1; pat = [b0, m[0], m[1], m[-1], m[1], m[0]]; end = s.at(bar, st0 + w); base = .52 if P['c'] <= bar < P['d'] else .44 if P['b'] <= bar < P['end'] else .38
        if last: [key(B, '*왼손', p, 4.0, .40 - .02 * i, lag(s.at(bar)) + .09 * i) for i, p in enumerate((41, 48, 53, 57, 60, 65))]; continue
        for j in range(w // 2): t = s.at(bar, st0 + j * 2); key(B, '*왼손', pat[j], end - t + .15, base * (1.15 if j == 0 else .78) * r.uniform(.93, 1.07), lag(t), 1, .009)
        if P['c'] <= bar < P['d'] and b0 > 40: key(B, '*왼손', b0 - 12, end - s.at(bar, st0), base * .9, lag(s.at(bar, st0)))
    play(B); s.one = []; s.how = dict(sec=1.6, bright=3400, mix=1.25, hs=2); return s, B, B.out(-19, **s.how)

def see():      # 가락이 화음이랑 부딪히는 데 찾기. 길게 끄는 음이나 센 박에 오는 음이 화음 음보다 반음 위면 귀에 거슬림
    for k in TEMA:
        s = Tune(k); bad = []; tones = 0; tot = 0; iv = []; pr = None
        for t, d, p in s.mel:
            bar, st = divmod(t, s.div); pcs, bs = chord(s.name_at(bar, st)); tot += d; tones += d * (p % 12 in pcs); strong = d >= s.beat or st % s.beat == 0
            if p % 12 not in pcs and strong and any((p - q) % 12 == 1 for q in pcs + [bs]): bad.append((bar + 1, st, p, s.name_at(bar, st)))
            if pr is not None: iv.append(abs(p - pr))
            pr = p
        ps = [p for _, _, p in s.mel]; print(f'{s.F}마디 {s.t0[-1]:.0f}초 {TEMA[k]["n"]}: 화음 음 {100 * tones / tot:.0f}% 음역 {min(ps)}~{max(ps)} 한 걸음 {100 * np.mean(np.array(iv) <= 2):.0f}% 제일 큰 뜀 {max(iv)} 부딪힘 {bad}')
if __name__ == '__main__':
    if sys.argv[1] == '-see': see(); sys.exit()
    import time
    for k in sys.argv[2].split(','):
        t = time.time(); s, B, y = globals()[k](); save(os.path.join(sys.argv[1], f'tema_{k}.wav'), y); [save(os.path.join(sys.argv[1], f'one_{k}_{i}.wav'), B.alone(q, s.at(b), s.at(b + 3), **s.how)) for i, (_, q, b) in enumerate(s.one)]; a, b, c = look(y.mean(0)); print(f'{k:8} {y.shape[1] / SR:5.1f}초 크기 {lufs(y):.1f} 꼭대기 {np.abs(y).max():.2f} 무게중심 {a:.0f} 5k위 {b:.1f}% 낮은쪽 {c:.0f}% ({time.time() - t:.0f}초)')
        P = list(s.p.items()) + [('', s.F)]; print('   마디 묶음마다 크기 ' + ' '.join(f'{n} {lufs(y[:, int(s.at(b) * SR):int(s.at(P[i + 1][1]) * SR)]):.1f}' for i, (n, b) in enumerate(P[:-1])))
        if '-t' in sys.argv:      # 묶음마다 어떤 악기가 얼마나 큰지
            for i, (n, b) in enumerate(P[:-1]):
                u, v = int(s.at(b) * SR), int(s.at(P[i + 1][1]) * SR); L = {q: 10 * np.log10(((B.t[q][0][:, u:v] * g) ** 2).mean() + 1e-12) for q, g in B.g.items()}; print(f'   {n:5} ' + ' '.join(f'{q.strip("*")}{L[q]:.0f}' for q in sorted(L, key=lambda q: -L[q]) if L[q] > -60))
        sys.stdout.flush()
