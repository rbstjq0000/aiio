# 메인 테마곡. 셋 다 새로 지은 가락.  python tema.py <나올 폴더> haejigi|banghak|jip   악보만 살피기: python tema.py -see
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import akgi; from ak import *; from concurrent.futures import ThreadPoolExecutor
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
    def voices(s, a, b, lo, hi, n=3, v=.7):      # 화음을 여러 줄로 나눔. 줄마다 제일 가까운 음으로만 옮김
        from itertools import permutations, combinations; cur = None; o = [[] for _ in range(n)]
        for bar in range(a, b):
            for i, c in enumerate(s.ch[bar]):
                pcs = chord(c)[0]; pcs = pcs if len(pcs) <= n else [pcs[1], pcs[-1], pcs[2]][:n]; best = min((t for t in combinations(near(pcs, lo, hi), n) if len({q % 12 for q in t}) == min(n, len(pcs)) and t[-1] - t[0] <= 14), key=lambda t: sum(abs(x - y) for x, y in zip(t, cur)) if cur else abs(sum(t) / n - (lo + hi) / 2)); cur = best; w = s.div / len(s.ch[bar]); x, y = s.at(bar, i * w), s.at(bar, (i + 1) * w)
                for j, p in enumerate(best):
                    if o[j] and o[j][-1][2] == p and abs(o[j][-1][0] + o[j][-1][1] - x) < .05: q = o[j][-1]; o[j][-1] = (q[0], y - q[0], p, v)      # 같은 음은 이어 둠
                    else: o[j].append((x, y - x, p, v))
        return o

# ── 더한 악기
def strings(N, sec, seed='현', top=3600, atk=.12, vib=9):      # 여럿이 켜는 현. 왼쪽 둘 오른쪽 둘
    A = lambda k, f: k ** -1.0 * (.75 + .9 * bump(f, 430, .8) + .7 * bump(f, 1150, .6) + .5 * bump(f, 2500, .5)); a = [(c, i) for i, c in enumerate((-9, 5, -4, 10))]
    with ThreadPoolExecutor(2) as ex: y = list(ex.map(lambda q: blow(N, sec, A, top, atk * (1 + .15 * q[1]), .20, .035, (vib, 5.0 + .25 * q[1], .25), 12, .30, .72, (.012, 5, .8), q[0], f'{seed}{q[1]}'), a))
    return np.stack([y[0] + y[1] + .35 * (y[2] + y[3]), y[2] + y[3] + .35 * (y[0] + y[1])]) * .2
@memo
def nylon(m, d, v):      # 나일론 줄. 살로 뜯어서 둥글둥글
    f = hz(m); sec = min(3.4, d + .3); t = T(sec); r = R(f'나일론{m}{v}'); y = np.zeros(len(t)); t0 = 1.5 * (147 / f) ** .5
    for k in range(1, 26):
        fk = f * k * np.sqrt(1 + 3e-5 * k * k)
        if fk > 5200: break
        a = np.sin(np.pi * k * .27) / k ** 1.25 * np.exp(-fk / (1300 + 1500 * v)); tau = t0 / (1 + (fk / 1100) ** 1.1); u = t[:int(tau * 12 * SR)]; y[:len(u)] += a * np.sin(TAU * fk * u + k) * (.7 * np.exp(-u / (tau * .7)) + .3 * np.exp(-u / (tau * 1.8)))
    y = y * (1 - np.exp(-t / .002)) * np.where(t > d, np.exp(-(t - d) / .07), 1); y = pad(conv(y, akgi._body()), len(t)); put(y, lp(burst(.03, .003, r), 1500), 0, .14 * v); return fade(y, .0008, .03) * v
@memo
def epiano(m, d, v):      # 90년대 가요에 나오던 전자피아노
    f = hz(m); t = T(min(4, d + .5)); w = TAU * f * t; I = (.35 + 1.5 * v) * np.exp(-t / (.9 * (262 / f) ** .4)); y = np.sin(w + I * np.sin(w * 1.001)) * np.exp(-t / (1.9 * (262 / f) ** .5)) + .5 * np.sin(w * .9995 + .3 * I * np.sin(w)) * np.exp(-t / 2.4) + .10 * v * np.sin(w * min(14, int(6000 / f))) * np.exp(-t / .05); return fade(y * (1 - np.exp(-t / .002)) * np.where(t > d, np.exp(-(t - d) / .10), 1), .001, .05) * v * .5
@memo
def kit(n, v, i=0):
    r = R(f'북{n}{i}')
    if n == 'kick': y = thump(.32, 105, 54, .018, .085, .001) + pad(lp(burst(.03, .003, r), 2200), int(round(.32 * SR))) * .35
    elif n == 'snare': y = ring(burst(.30, .075, r), [(1900, .7, .8), (4200, .8, .5)]) * .8 + modes(.30, [(188, .07, .7), (331, .045, .35)]) * .7
    elif n == 'rim': y = ring(burst(.10, .0012, r), [(1720 * (1 + .01 * i), 9, 2.4), (820, 7, 1.4), (2900, 6, .6)]) * 1.4
    elif n == 'hat': y = lp(hp(burst(.07, .016, r, .001), 6200), 11000)
    elif n == 'open': y = lp(hp(burst(.32, .09, r, .001), 5600), 10500) * .8
    elif n == 'tom': y = thump(.4, 168 - 34 * i, 98 - 22 * i, .03, .12, .001) + pad(lp(burst(.03, .004, r), 1500), int(round(.4 * SR))) * .3
    elif n == 'crash': t = T(2.4); y = lp(hp(white(len(t), r), 3200), 9500) * (np.exp(-t / .55) * (1 - np.exp(-t / .006)))
    elif n == 'swell': t = T(2.0); y = lp(hp(white(len(t), r), 2600), 8500) * (t / 2) ** 2.6      # 심벌을 살살 굴려 부풀림
    return fade(y, .0002, .02) * v

import hashlib, inspect; CACHE = os.environ.get('SORI_CACHE'); _src = {}
def part(B, name, f, N, g=1, at=0, **k):      # 이어 부는 줄 하나. 소리 나는 데만 만들고, 만든 것은 남겨 둬서 섞기만 바꿀 때는 다시 안 만듦
    if not N: return
    t0 = max(0, N[0][0] - .1); M = [(round(t - t0, 4), round(d, 4), p, round(v, 3)) for t, d, p, v in N]; sec = round(max(t + d for t, d, *_ in M) + 1.4, 2); q = None
    if CACHE: src = _src.setdefault(0, open(akgi.__file__, encoding='utf8').read() + inspect.getsource(strings)); q = os.path.join(CACHE, hashlib.md5(repr((f.__name__, M, sec, sorted(k.items()), src)).encode()).hexdigest() + '.npy')
    if q and os.path.exists(q): y = np.load(q)
    else:
        y = np.asarray(f(M, sec, **k), np.float32)
        if q: np.save(q, y)
    B.add(name, y.mean(0) if y.ndim > 1 and name[0] != '*' else y, t0 + at, g, 0)
class Band:      # 줄마다 따로 모았다가, 가락보다 몇 데시벨 작게 할지 적은 대로 맞춰서 섞음
    def __init__(s, sec): s.n = int(sec * SR); s.t = {}; s.r = R('밴드')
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
        a = np.abs(y); y = np.where(a > .68, np.sign(y) * (.68 + .25 * np.tanh((a - .68) / .25)), y); e = np.nonzero(np.abs(y).max(0) > 10 ** (-54 / 20))[0][-1]; y = y[:, :min(s.n, e + int(.4 * SR))]; m = int(1.6 * SR); y[:, -m:] *= np.linspace(1, 0, m) ** 1.4; return y
def grip(c, lo=52, hi=69): pcs, bs = chord(c); return low(bs, 40), near(pcs, lo, hi)      # 기타 잡는 자리. 낮은 줄 하나랑 윗줄들
def bars(s, a, b):
    for bar in range(a, b):
        for i, c in enumerate(s.ch[bar]): yield bar, i * s.div // len(s.ch[bar]), s.div // len(s.ch[bar]), c

def haejigi():      # 기타랑 피아노로 시작해서 하모니카, 후렴은 현이랑 드럼까지
    s = Tune('haejigi'); B = Band(s.sec); P = s.p; F = s.F
    for q in (('노래피아노', -2.5, .08, .35), ('하모니카', -1.5, .05, .30), ('*현노래', 0, 0, .45), ('*현', -8.5, 0, .5), ('첼로', -8, .3, .4), ('기타', -9, -.35, .25), ('전피', -10.5, .35, .35), ('피아노', -10, .2, .35), ('베이스', -6.5, 0, .05), ('종', -15, .5, .5), ('쿵', -8.5, 0, .06), ('딱', -9, .05, .28), ('림', -15, -.15, .3), ('햇', -22, .35, .12), ('심벌', -19, -.3, .4), ('탐', -12, .1, .25)): B.tr(*q)
    for t, d, p, v in s.sing(P['a'], P['b'], 0, .80) + s.sing(P['end'] - 1, F, 0, .70): B.add('노래피아노', piano(p, round(d + .7, 1), round(v, 2)), t, 1, .007); B.add('노래피아노', piano(p + 12, round(d + .3, 1), round(v * .45, 2)), t, .5, .007)
    part(B, '하모니카', harmonica, s.sing(P['b'], P['c'], 0, .74), .85); part(B, '하모니카', harmonica, s.sing(P['c'], P['d'], 0, .92), 1.05); part(B, '하모니카', harmonica, s.sing(P['d'], P['end'] - 1, 0, .72), .55, seed='하모니카2')
    part(B, '*현노래', strings, s.sing(P['d'], P['end'] - 1, 0, 1), 1, seed='바이올린', top=4200, atk=.07, vib=14); part(B, '*현노래', strings, s.sing(P['c'], P['d'], -12, .8), .55, seed='비올라', top=3200, atk=.09, vib=12)
    for j, L in enumerate(s.voices(P['a'] + 4, F, 57, 74)): part(B, '*현', strings, [(t, d, p, .42 if t < s.at(P['b']) else .60 if t < s.at(P['c']) else .85 if t < s.at(P['end']) else .5) for t, d, p, v in L], 1, seed=f'현{j}')
    part(B, '첼로', strings, s.line('g38 c48|a38 d48|f#38 b38|g38 b38|e38 a38|f#38 c48|b38 d48|f48 d48|g38 c48|f#38 a38|b38 a38|g38 b38|a38 c48|c48 f#38|b38 d48', P['c'], .85), 1, seed='첼로', top=2600, atk=.10, vib=10)
    for bar, st0, w, c in bars(s, 0, F):
        b0, u = grip(c, 55, 71); big = P['c'] <= bar < P['end']; last = bar == F - 1; pat = [b0, u[0], u[1], u[2 % len(u)], u[3 % len(u)], u[2 % len(u)], u[1], u[2 % len(u)]]
        for j in range(w // 2):
            if last and j > 4: break
            v = .74 if j == 0 else .56 if j % 4 == 0 else .46; f_ = guitar if bar >= P['b'] and bar < P['end'] else nylon; B.add('기타', f_(pat[j % 8], 3.0 if last else 1.3 if j else 1.8, v), s.at(bar, st0 + j * 2), .8 if big else 1, .006)
        if bar < 2 or bar >= P['b']:
            v = .40 if bar < P['c'] or bar >= P['end'] else .55; e = near(chord(c)[0], 58, 72)[:4]; d = (s.at(bar, st0 + w) - s.at(bar, st0)) * .95
            for j, p in enumerate(e): B.add('전피', epiano(p, round(d, 1), round(v, 2)), s.at(bar, st0) + j * .010, 1)
            if big and w == 16: [B.add('전피', epiano(p, .3, .42), s.at(bar, q), .8) for q in (10,) for p in e[1:]]
        if big: B.add('피아노', piano(low(chord(c)[1], 36), 1.4, .6), s.at(bar, st0)); [B.add('피아노', piano(p, .45, .5), s.at(bar, st0 + q) + j * .004) for q in range(4, w, 4) for j, p in enumerate(near(chord(c)[0], 64, 79)[:3])]
        if bar >= P['b'] and not last:
            r0 = low(chord(c)[1], 31); nx = low(chord(s.ch[bar + 1][0])[1], 31) if bar + 1 < F else r0; seq = [(0, r0, 5, .9), (6, r0, 2, .6), (8, r0 + 7 if r0 < 38 and '/' not in c else r0, 5, .8)] if w == 16 else [(0, r0, 7, .9)]
            if w == 16 and big: seq += [(14, nx - 2 if nx > r0 else nx + 2, 2, .6)] if abs(nx - r0) > 2 else [(14, r0, 2, .55)]
            for q, p, d, v in (seq if bar < P['end'] else seq[:1]): B.add('베이스', bass(p, round(d * s.st, 2), v), s.at(bar, st0 + q), 1, .003)
        elif last: B.add('베이스', bass(31, 2.0, .7), s.at(bar), 1)
    for bar in range(P['b'], P['end']):
        big = bar >= P['c']; fill = bar in (P['c'] - 1, P['d'] - 1, P['end'] - 2); 
        for q, v in ((0, .95), (10, .65)) if not big else ((0, 1), (7, .5), (8, .8), (10, .7)): B.add('쿵', kit('kick', v), s.at(bar, q), 1, .002)
        for q in (4, 12):
            if fill and q == 12: continue
            B.add('딱', kit('snare', .95 if q == 12 else .85, (bar + q) % 3), s.at(bar, q), 1, .003) if big else B.add('림', kit('rim', .8, bar % 3), s.at(bar, q), 1, .003)
        for q in range(0, 16, 2): B.add('햇', kit('hat', (.9 if q % 4 == 0 else .55) * (1 if big else .6), q % 4), s.at(bar, q), 1, .003)
        if fill: [B.add('탐', kit('tom', .55 + .08 * j, min(2, j // 2)), s.at(bar, 10 + j), 1, .003) for j in range(6)]
    for b in (P['c'], P['d']): B.add('심벌', kit('crash', .9), s.at(b)); B.add('심벌', kit('swell', .8), s.at(b) - 2.0)
    for t, d, p, v in s.sing(P['d'], P['end'] - 2): 
        if d > .5: B.add('종', xylo(p + 12, round(v * .5, 2)), t)
    return s, B, B.out(-16)

def banghak():      # 통기타 긁고 휘파람. 가운데서 하모니카가 조금 아련해졌다가 다시 뛰어나감
    s = Tune('banghak'); B = Band(s.sec); P = s.p; F = s.F
    for q in (('휘파람', -1, .05, .32), ('멜로디언', -1.5, .15, .2), ('하모니카', -3, -.05, .28), ('*현', -11, 0, .45), ('기타', -7.5, -.4, .16), ('기타2', -9.5, .45, .18), ('베이스', -6.5, 0, .05), ('종', -12, .5, .35), ('쿵', -9, 0, .06), ('딱', -13, .05, .2), ('손뼉', -13, -.1, .35), ('흔들', -19, .4, .1), ('탬', -18, -.45, .2), ('심벌', -20, -.3, .4), ('풍금', -12, .2, .25)): B.tr(*q)
    part(B, '휘파람', whistle, s.sing(P['a'], P['b'], 12, .9), 1); part(B, '휘파람', whistle, s.sing(P['d'], F, 12, .9), .8, seed='휘파람2'); part(B, '멜로디언', melodion, s.sing(P['b'], P['c'], 0, .92, .92), 1); part(B, '멜로디언', melodion, s.sing(P['d'], F, 0, .85, .92), .8, seed='멜로디언2')
    th = [(t, d, next(q for q in range(p - 3, p - 10, -1) if q % 12 in s.chord_at(t)[0]), v * .8) for t, d, p, v in s.sing(P['d'], F - 1, 0, .8, .92)]; part(B, '멜로디언', melodion, th, .45, seed='멜로디언3')
    part(B, '하모니카', harmonica, s.sing(P['c'], P['d'], 0, .95), 1); part(B, '하모니카', harmonica, s.sing(P['d'], F, 0, .6), .35, seed='하모니카2')
    for j, L in enumerate(s.voices(P['c'], F - 1, 57, 74)): part(B, '*현', strings, [(t, d, p, .85 if t < s.at(P['d']) else .6) for t, d, p, v in L], 1, seed=f'현{j}')
    for bar in range(F):
        last = bar >= F - 2; quiet = P['c'] <= bar < P['c'] + 4
        for q, up, v in ((0, 0, .85), (2, 0, .60), (3, 1, .48), (5, 1, .55), (6, 0, .64), (7, 1, .46)):
            c = s.ch[bar][min(len(s.ch[bar]) - 1, q * len(s.ch[bar]) // 8)]; b0, u = grip(c, 52, 67)
            if last and (q > 0 or bar == F - 1): break
            if quiet: continue
            sh = u[::-1][:4] if up else [b0] + u[:5]; [B.add('기타', guitar(p, 2.4 if last else .30 if q else .42, round(v * (1 - .05 * j), 2)), s.at(bar, q) + j * (.008 if up else .012), 1, .002) for j, p in enumerate(sh)]
        if not last and bar >= P['b'] or quiet:
            for q in range(8): c = s.ch[bar][min(len(s.ch[bar]) - 1, q * len(s.ch[bar]) // 8)]; b0, u = grip(c, 60, 76); B.add('기타2', nylon((b0 + 12 if q == 0 else u[(0, 2, 1, 3, 2, 3, 1, 2)[q] % len(u)]), .6, .7 if q == 0 else .5), s.at(bar, q), 1, .004)
        if bar >= 2 and not last:
            c0, c1 = s.ch[bar][0], s.ch[bar][-1]; r0, r1 = low(chord(c0)[1], 33), low(chord(c1)[1], 33); r1 = r1 if c1 != c0 else (r0 + 7 if r0 < 39 else r0 - 5) if '/' not in c0 else r0
            for q, p, d, v in ((0, r0, .34, .9), (3, r0, .16, .55), (4, r1, .34, .85), (7, r1, .14, .5)): B.add('베이스', bass(p, d, v), s.at(bar, q), 1, .003)
        elif last and bar == F - 2: B.add('베이스', bass(36, 2, .9), s.at(bar), 1)
        if last: continue
        if bar >= P['a'] and not quiet:
            for q, v in ((0, .9), (3, .55), (4, .8)): B.add('쿵', kit('kick', v), s.at(bar, q), 1, .002)
            for q in (2, 6): B.add('딱', hit('cajons', .8, bar % 3), s.at(bar, q), 1, .003)
        if bar < P['a'] + 0 or bar >= P['b'] and not P['c'] <= bar < P['d']: [B.add('손뼉', hit('clap', .8, (bar + q) % 3), s.at(bar, q), 1, .006) for q in (2, 6)]
        for q in range(8): B.add('흔들', hit('shake', .85 if q % 2 else .5, q % 4), s.at(bar, q), 1, .003)
        if bar >= P['d']: [B.add('탬', hit('tamb', .8 if q % 4 == 2 else .4, q % 4), s.at(bar, q), 1, .003) for q in range(8)]
        if bar % 8 == 3 and bar > 3: [B.add('딱', hit('cajons', .5 + .12 * j, j), s.at(bar, 5 + j), .9, .003) for j in range(3)]
    for t, d, p, v in s.line('g51 r1 e51 r1 g51 a51 g52|r8|g51 r1 e51 r1 g51 a51 g52|r4 d51 e51 f51 g51', 0, .7): B.add('종', xylo(p + 12, .6), t)
    for t, d, p, v in s.sing(P['d'], F):
        if d > .2: B.add('종', xylo(p + 12, round(v * .6, 2)), t)
    for j, p in enumerate((72, 76, 79, 84)): B.add('종', xylo(p + 12, .55), s.at(F - 2, 2 + j))
    for bar, st0, w, c in bars(s, P['b'], F - 1):
        if not quiet: [B.add('풍금', organ([(0, (s.at(bar, st0 + w) - s.at(bar, st0)) * .96, p, .8)], 3, f'화음{p}'), s.at(bar, st0), 1) for p in near(chord(c)[0], 55, 68)[:3]]
    for b in (P['b'], P['d']): B.add('심벌', kit('crash', .8), s.at(b)); B.add('심벌', kit('swell', .7), s.at(b) - 2.0)
    return s, B, B.out(-16, 1.1, 4200, 1.4, 2.5)

def jip():      # 피아노 혼자, 하모니카가 받고, 현이 감쌌다가 다시 피아노
    s = Tune('jip'); B = Band(s.sec); P = s.p; F = s.F; lag = lambda t: t + .035 * np.sin(t * .9) + .02 * np.sin(t * 2.3)
    for q in (('노래피아노', -2.5, .08, .42), ('하모니카', -2, -.05, .40), ('*현노래', 0, 0, .5), ('*현', -9, 0, .55), ('첼로', -8, .3, .45), ('피아노', -7.5, -.12, .40), ('기타', -11, -.4, .35), ('베이스', -9, 0, .08), ('종', -14, .5, .55), ('심벌', -24, -.3, .5)): B.tr(*q)
    for t, d, p, v in s.sing(P['a'], P['b'], 0, .82) + s.sing(P['d'], F, 0, .85): B.add('노래피아노', piano(p, round(d + 1.0, 1), round(v, 2)), lag(t), 1, .008); (B.add('노래피아노', piano(p + 12, round(d + .4, 1), round(v * .5, 2)), lag(t), .5, .008) if t > s.at(P['d']) - .1 else None)
    part(B, '하모니카', harmonica, s.sing(P['b'], P['c'], 0, .85), 1, .03); part(B, '*현노래', strings, s.sing(P['c'], P['d'], 0, .95), 1, seed='바이올린', top=4000, atk=.10, vib=13); part(B, '*현노래', strings, s.sing(P['d'], F - 1, 0, .6), .45, seed='바이올린2', top=3400, atk=.12, vib=12)
    for j, L in enumerate(s.voices(P['b'], F, 53, 72)): part(B, '*현', strings, [(t, d, p, .5 if t < s.at(P['c']) - .1 else .85 if t < s.at(P['d']) - .1 else .65 if t < s.at(P['end']) - .1 else .45) for t, d, p, v in L], 1, seed=f'현{j}')
    part(B, '첼로', strings, s.line('f36 a36|g36 c46|e36 a36|a36 f36|d36 g36|e36 c#46|d46 a36|g36 a#36', P['c'], .85), 1, seed='첼로', top=2600, atk=.12, vib=10)
    for bar, st0, w, c in bars(s, 0, F):
        pcs, bs = chord(c); b0 = low(bs, 38); v = near(pcs, b0 + 5, 65); last = bar == F - 1; pat = [b0, v[0], v[1], v[2 % len(v)], v[1], v[2 % len(v)]]; loud_ = .56 if P['c'] <= bar < P['end'] else .46
        for j in range(w // 2):
            if last and j: break
            B.add('피아노', piano(pat[j], 3.2 if last else 2.2 if j == 0 else 1.2, round(loud_ if j == 0 else loud_ * .72, 2)), lag(s.at(bar, st0 + j * 2)), 1, .009)
        if last: [B.add('피아노', piano(p, 3.2, .4), lag(s.at(bar)) + .07 * (i + 1)) for i, p in enumerate((53, 57, 60, 65))]
        if P['b'] <= bar < P['end']: _, u = grip(c, 57, 74); [B.add('기타', nylon(u[k % len(u)], 1.6, .5), s.at(bar, st0 + q), 1, .008) for k, q in ((1, 2), (2, 6), (3, 8)) if q < w]
        if bar >= P['b'] and not last: B.add('베이스', bass(low(bs, 31), round(w * s.st * .9, 2), .7), s.at(bar, st0), 1)
    for t, d, p, v in s.sing(P['d'], P['end']): B.add('종', xylo(p + 12 if p > 66 else p + 24, .45), lag(t) + .01)
    for b in (P['c'], P['d']): B.add('심벌', kit('swell', .8), s.at(b) - 2.0)
    return s, B, B.out(-18, 2.2, 3300, 1.6, 2)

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
        t = time.time(); s, B, y = globals()[k](); save(os.path.join(sys.argv[1], f'tema_{k}.wav'), y); a, b, c = look(y.mean(0)); print(f'{k:8} {y.shape[1] / SR:5.1f}초 크기 {lufs(y):.1f} 꼭대기 {np.abs(y).max():.2f} 무게중심 {a:.0f} 5k위 {b:.1f}% 낮은쪽 {c:.0f}% ({time.time() - t:.0f}초)')
        P = list(s.p.items()) + [('', s.F)]; print('   마디 묶음마다 크기 ' + ' '.join(f'{n} {lufs(y[:, int(s.at(b) * SR):int(s.at(P[i + 1][1]) * SR)]):.1f}' for i, (n, b) in enumerate(P[:-1])))
        if '-t' in sys.argv:      # 묶음마다 어떤 악기가 얼마나 큰지
            for i, (n, b) in enumerate(P[:-1]):
                u, v = int(s.at(b) * SR), int(s.at(P[i + 1][1]) * SR); L = {q: 10 * np.log10(((B.t[q][0][:, u:v] * g) ** 2).mean() + 1e-12) for q, g in B.g.items()}; print(f'   {n:5} ' + ' '.join(f'{q.strip("*")}{L[q]:.0f}' for q in sorted(L, key=lambda q: -L[q]) if L[q] > -60))
        sys.stdout.flush()
