# 음악 견본. 같은 악보를 세 가지 악기로. 돌리기: 블렌더 파이썬으로  python ak.py <나올 폴더> ga|na|da ...
import sys, os, re; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from akgi import *
NOTE = dict(c=0, d=2, e=4, f=5, g=7, a=9, b=11)
def midi(s): m = re.match(r'([a-g])([#b]?)(\d)$', s); return NOTE[m[1]] + {'#': 1, 'b': -1, '': 0}[m[2]] + (int(m[3]) + 1) * 12
def parse(s, div):      # 웹 버전 song.js랑 같은 적는 법. d54 = 높은 레를 네 칸
    out = []; t = 0
    for bar in s.split('|'):
        t0 = t
        for w in bar.split(): m = re.match(r'(r|[a-g][#b]?\d)(\d+)$', w); d = int(m[2]); out += [] if m[1] == 'r' else [(t, d, midi(m[1]))]; t += d
        assert t - t0 == div, (bar, t - t0, div)
    return out, t // div
Q = {'': [0, 4, 7], 'm': [0, 3, 7], '7': [0, 4, 7, 10], 'maj7': [0, 4, 7, 11], 'm7': [0, 3, 7, 10]}
def chord(s): m = re.match(r'([A-G])([#b]?)([^/]*)(?:/([A-G])([#b]?))?$', s); pc = lambda a, b: (NOTE[a.lower()] + {'#': 1, 'b': -1, '': 0, None: 0}[b]) % 12; r = pc(m[1], m[2]); return [(r + i) % 12 for i in Q[m[3]]], pc(m[4], m[5]) if m[4] else r
SHAPE = {'C': [48, 52, 55, 60, 64], 'F': [41, 48, 53, 57, 60, 65], 'G': [43, 47, 50, 55, 59, 67], 'G7': [43, 47, 50, 55, 59, 65], 'Am': [45, 52, 57, 60, 64], 'Am7': [45, 52, 55, 60, 64], 'Dm7': [50, 57, 60, 65], 'Dm': [50, 57, 62, 65], 'Em7': [40, 47, 52, 55, 62, 64], 'C/E': [40, 48, 52, 55, 60, 64], 'Bbmaj7': [46, 53, 57, 62, 65], 'Gm7': [43, 50, 53, 58, 62, 67], 'C7': [48, 52, 58, 60, 64], 'F/A': [45, 53, 57, 60, 65], 'E7': [40, 47, 52, 56, 62, 64]}
SONGS = {
 # 「나가 놀자」. "덕배야 노올자" 하고 부르는 가락에서 시작함. 새로 지음
 'nori': dict(n='밖에 나가 놀 때', bpm=126, div=8, beats=4, ch='C|C|F|G|C|Am7|Dm7 G7|C|F|C/E|Dm7|G7|F|Em7 Am7|Dm7 G7|C',
   m='g42 g41 e41 a42 g42|r1 c51 a41 g41 e42 g42|a42 a41 c51 d52 c52|a41 g41 e41 d41 g44|g42 g41 e41 a42 g42|r1 c51 d51 e51 d52 c52|a42 c51 a41 g41 e41 d42|c44 r2 g41 a41|c52 c51 d51 c52 a42|g41 a41 g41 e41 g44|f42 f41 a41 g42 f42|d41 g41 b41 d51 e52 d52|c52 c51 d51 e52 c52|b41 g41 a41 b41 c52 e52|d52 c51 a41 b42 d52|c54 r4'),
 # 「노을 왈츠」. 웹 버전 때 지은 곡 그대로(bus/src/song.js의 dusk)
 'noeul': dict(n='해 질 무렵 집에 갈 때', bpm=88, div=12, beats=3, ch='F|C/E|Dm7|Bbmaj7|F/A|Gm7|C7|C7|F|C/E|Dm7|Bbmaj7|Am7|Gm7 C7|F|F',
   m='c54 f54 a54|g58 e54|f56 e52 d54|d58 bb44|a44 c54 f54|d54 g54 f54|e58 d54|c58 r4|c54 f54 a54|bb54 a54 g54|a56 g52 f54|d58 f54|e54 c54 e54|d54 bb44 e54|f512|r12'),
 # 「한판 붙자」. 자진모리 장단. 새로 지음. 첫 마디가 붙는 신호
 'hanpan': dict(n='놀이 붙을 때', bpm=128, div=12, beats=4, ch='Am|Am|Am|F|G|Am|F|Dm7|E7|Am',
   m='a42 a41 c53 d52 e51 e53|a43 c52 d51 e53 d52 c51|a43 g42 a41 c53 a43|a43 c52 d51 e53 g52 e51|d53 e52 d51 b46|a53 g52 e51 g53 e52 d51|c53 d52 c51 a46|d53 e52 d51 c53 a42 c51|b43 g#43 b43 d53|a46 r6'),
 # 「노을 왈츠」 뒷부분을 느린 피아노로. 통기타 쪽에만 있음
 'piano': dict(n='혼자 걸을 때, 울컥할 때', bpm=66, div=12, beats=3, only='na', ch='Dm|A7/C#|Dm/C|G7/B|Bbmaj7|F/A|Gm7|C7|Bbmaj7|C|Am7|Dm7|Gm7|C7|F|F',
   m='a58 f54|g58 e54|f54 e54 d54|b48 d54|d54 f54 a54|c64 a54 f54|g54 bb54 a54|g512|d512|e512|c58 e54|a412|bb48 d54|c58 bb44|a412|r12'),
 'win': dict(n='이겼을 때', bpm=120, div=12, beats=4, ch='C|F G7|C', m='r6 g41 g41 g41 e41 a41 g41|c53 a42 c51 d53 b42 d51|e53 g53 r6'),
 'lose': dict(n='졌을 때', bpm=104, div=12, beats=4, ch='C|Dm7 G7|C', m='r12|g42 g41 e43 f42 d41 b33|c46 r6')}
SONGS['win']['m'] = 'g41 g41 e41 a42 g41 c53 e53|a53 c62 a51 b53 d63|c66 r6'; SONGS['win']['ch'] = 'C|F G7|C'
SONGS['lose']['m'] = 'e53 d53 c53 a43|a#43 a43 g46|r3 c43 r6'; SONGS['lose']['ch'] = 'Am|Dm7 G7|C'

# 악기마다 크기 맞춤. 재 보고 정함(견본 찍을 때 나오는 표가 가락보다 몇 데시벨 작은지)
TRIM = dict(guitar=1.8, harmonica=.8, casta=7, tamb=5, shake=8, clap=4, xylo=2.3, piano=3.2, deok=3.2, kung=1.6, tri_=2.2, cajon=1.9, cajons=2.4, big=1.8, snare=2, nk=.62, ns=1.2, nh=3, mute=.6, whistle=1.25, bass=1.15)
class Mix:
    def __init__(s, sec): s.n = int(sec * SR); s.d = np.zeros((2, s.n)); s.w = np.zeros((2, s.n)); s.r = R('섞기'); s.part = {}
    def add(s, x, at=0, g=1, pan=0, wet=.2, human=0):
        g = g * TRIM.get(LAST[0], 1); n = LAST[0] + ('_' + str(int(at * 0 + s.lane)) if hasattr(s, 'lane') else ''); q = s.part.setdefault(n, np.zeros(s.n)); put(q, x, max(0, at), g); at = max(0, at + (s.r.normal(0, human) if human else 0)); a = (pan + 1) * np.pi / 4; 
        for c, k in enumerate((np.cos(a), np.sin(a))): put(s.d[c], x, at, g * k); put(s.w[c], x, at, g * wet * (.55 * k + .45 * .707))
    def out(s, room_=(1.1, 4200), lufs_=-17, tail=.8, bright=3):
        y = np.stack([s.d[c] + pad(conv(s.w[c], room(room_[0], room_[1], seed='큰방')[c]), s.n) * 1.6 for c in (0, 1)]); y = np.stack([hp(c, 32) for c in y]); y *= 10 ** ((lufs_ - lufs(y)) / 20)
        y = np.stack([bq(c, 'hs', 3800, .6, bright) for c in y]); y *= 10 ** ((lufs_ - lufs(y)) / 20); e = np.nonzero(np.abs(y).max(0) > 10 ** (-52 / 20))[0][-1]; y = y[:, :min(y.shape[1], e + int(.3 * SR))]; L0 = lufs(sum(s.part.values())); L = {k: lufs(v) - L0 for k, v in s.part.items()}; s.table = ' '.join(f'{k}{L[k]:+.0f}' for k in sorted(L, key=lambda k: -L[k]))
        a = np.abs(y); y = np.where(a > .7, np.sign(y) * (.7 + .24 * np.tanh((a - .7) / .24)), y); m = int(min(tail, y.shape[1] / SR / 4) * SR); y[:, -m:] *= np.linspace(1, 0, m) ** 1.5; return y

class Score:      # 악보를 초로 풀어 둠
    def __init__(s, k, bpm=None):
        S = SONGS[k]; s.k = k; s.div = S['div']; s.beats = S['beats']; s.bpm = bpm or S['bpm']; s.beat = s.div // s.beats; s.st = 60 / s.bpm / s.beat; s.mel, s.F = parse(S['m'], s.div); s.ch = [b.split() for b in S['ch'].split('|')]; assert len(s.ch) == s.F, (k, len(s.ch), s.F); s.bar = s.div * s.st; s.sec = s.F * s.bar + 2.6
    def at(s, bar, step):      # 칸 자리를 초로. 여덟 칸 곡은 뒤 박을 살짝 늦춰 통통 튀게
        t = bar * s.div + step
        if s.div == 8: b, o = divmod(t, 2); t = b * 2 + (o if o < 1 else 1 + .22 + (o - 1) * .78)
        return t * s.st
    def lead(s, a=0, b=99, up=0, gap=.94, v=1.0):
        o = []
        for t, d, p in s.mel:
            bar, st = divmod(t, s.div)
            if a <= bar < b: x = s.at(bar, st); y = s.at(bar, st + d); acc = .92 if st == 0 else .84 if st % s.beat == 0 else .74; o.append((x, (y - x) * gap, p + up, min(1, acc * v)))
        return o
    def third(s, a, b, v=.7):      # 아래로 화음 붙임
        o = []
        for x, d, p, _ in s.lead(a, b, 0, .94, v):
            pcs = s.chord_at(x)[0]; q = next(q for q in range(p - 3, p - 10, -1) if q % 12 in pcs); o.append((x, d, q, v))
        return o
    def chord_at(s, x): bar = min(s.F - 1, int(x / s.bar + 1e-6)); c = s.ch[bar]; return chord(c[min(len(c) - 1, int((x - bar * s.bar) / s.bar * len(c) + 1e-6))])
    def name_at(s, bar, step): c = s.ch[bar]; return c[min(len(c) - 1, int(step / s.div * len(c)))]
def near(pcs, lo, hi): return [p for p in range(lo, hi + 1) if p % 12 in pcs]
def low(pc, lo=36): return next(p for p in range(lo, lo + 12) if p % 12 == pc)
def pads(s, M, inst, a, b, g, lo, hi, pan, wet=.25, stab=None):
    for bar in range(a, b):
        n = len(s.ch[bar])
        for i, c in enumerate(s.ch[bar]):
            pcs, _ = chord(c); v = near(pcs, lo, hi)[:4]; w = s.div / n; ps = stab or [(0, w * .97)]
            for st, d in ps:
                if st >= w: continue
                for p in v: x = s.at(bar, i * w + st); L = s.at(bar, i * w + st + d) - x; M.add(inst([(0, L, p, .8)], L + .6, f'화음{p}'), x, g, pan, wet)

# ── 가. 교실에 있던 악기: 리코더, 멜로디언, 실로폰, 풍금, 캐스터네츠, 장구
def ga(k):
    s = Score(k, 90 if k == 'noeul' else None); M = Mix(s.sec); end = s.F
    if k == 'nori':
        for c, pan, sd in ((-7, -.35, '리코더1'), (6, -.15, '리코더2')): M.add(recorder(s.lead(0, 8, 12), s.sec, sd, c), .008 if c > 0 else 0, .55, pan, .25)
        M.add(melodion(s.lead(8, 16, 0), s.sec), 0, .80, .15, .22); M.add(recorder(s.lead(12, 16, 12, v=.7), s.sec, '리코더3', 4), 0, .35, -.3, .3); M.add(melodion(s.third(4, 8, .55), s.sec, '멜로디언2'), 0, .42, .3, .25)
        pads(s, M, organ, 0, end, .34, 55, 67, .25, .15, [(1, .8), (3, .8), (5, .8), (7, .7)])
        for bar in range(end):
            b = [chord(c) for c in s.ch[bar]]; r0 = low(b[0][1]); r1 = low(b[-1][1]) if len(b) > 1 else r0 + 7 if r0 < 41 else r0 - 5
            for st, p in ((0, r0), (4, r1)): M.add(organ([(0, .22, p, .9), ], .7, f'낮은{p}'), s.at(bar, st), .85, 0, .08); M.add(bass(p, .28, .7), s.at(bar, st), .55, 0, .05)
            for st in (2, 6): M.add(hit('casta', .75, bar % 3), s.at(bar, st), .5, .4, .25, .004)
            if bar % 4 == 3: [M.add(hit('casta', .55 + .1 * j, j), s.at(bar, 5 + j), .42, .4, .25) for j in (0, 1, 2)]
            for st in range(8): M.add(hit('tamb', .7 if st % 2 else .4, st % 4), s.at(bar, st), .30 if bar >= 8 else .16, -.45, .2, .004)
            M.add(hit('big', .7), s.at(bar, 0), .35, 0, .1); M.add(hit('big', .5), s.at(bar, 4), .30, 0, .1)
        for t, d, p, v in s.lead(0, 16, 12):
            if v > .8: M.add(xylo(p, .6), t, .34, .5, .3)
    if k == 'noeul':
        M.add(melodion(s.lead(0, 8, 0, .97), s.sec), 0, .80, -.05, .3); M.add(melodion(s.third(8, 14, .6), s.sec, '멜로디언2'), 0, .50, .25, .3)
        for c, pan in ((-5, -.3), (5, -.1)): M.add(recorder(s.lead(8, 16, 12, .97, .9), s.sec, f'리코더{c}', c), 0, .40, pan, .35)
        M.add(melodion(s.lead(8, 16, 0, .97), s.sec, '멜로디언3'), 0, .42, 0, .3); pads(s, M, organ, 0, end, .26, 53, 66, .1, .3)
        for bar in range(end):
            for i, c in enumerate(s.ch[bar]):
                pcs, bs = chord(c); M.add(organ([(0, s.bar / len(s.ch[bar]) * .8, low(bs, 38), .9)], s.bar + .4, f'낮은{bs}'), s.at(bar, i * 6), .60, 0, .15)
            pcs = chord(s.ch[bar][0])[0]; v = near(pcs, 72, 90)
            if bar >= 4 and bar < 15:
                for j, st in enumerate((4, 6, 8, 10)): M.add(xylo(v[(j + bar) % min(5, len(v))], .42), s.at(bar, st), .26, .5, .4, .006)
            if bar % 4 == 0: M.add(hit('tri_', .7), s.at(bar, 0), .6, .55, .5)
        M.add(xylo(77, .5), s.at(15, 0), .3, .4, .4); M.add(xylo(81, .5), s.at(15, 2), .3, .4, .4); M.add(xylo(84, .5), s.at(15, 4), .3, .4, .4)
    if k == 'hanpan':
        M.add(melodion(s.lead(0, 10, 0, .82), s.sec), 0, .85, -.1, .15); M.add(melodion(s.third(5, 9, .6), s.sec, '멜로디언2'), 0, .5, .25, .15)
        for c in (-6, 6): M.add(recorder(s.lead(5, 10, 12, .8, .8), s.sec, f'리코더{c}', c), 0, .30, .35, .2)
        for bar in range(end):
            if bar == 0: seq = [(0, 'kung', 1), (0, 'deok', 1), (3, 'kung', 1), (3, 'deok', .9), (6, 'deok', .6), (7, 'deok', .7), (8, 'deok', .8), (9, 'kung', 1), (9, 'deok', 1), (10, 'deok', .6), (11, 'deok', .8)]
            elif bar == 9: seq = [(0, 'kung', 1), (0, 'deok', 1)]
            else: seq = [(0, 'kung', 1), (0, 'deok', .9), (3, 'deok', .7), (6, 'kung', .85), (8, 'deok', .7), (9, 'kung', .8), (10, 'deok', .75)] + ([(5, 'deok', .4), (11, 'deok', .5)] if bar % 2 else [])
            for st, n, v in seq: M.add(hit(n, v, st % 3), s.at(bar, st), .85 if n == 'kung' else .55, -.25 if n == 'kung' else .3, .16, .003)
            for i, c in enumerate(s.ch[bar]):
                pcs, bs = chord(c); p = low(bs, 40)
                for st in ((0, 6) if bar else (0, 3, 9)): M.add(organ([(0, .20, p, 1)], .6, f'낮은{p}'), s.at(bar, st), .75, 0, .08)
            if 0 < bar < 9: pads(s, M, organ, bar, bar + 1, .30, 55, 68, .2, .12, [(3, 1.4), (8, .9), (9, 1.4)])
        for t, d, p, v in s.lead(0, 1, 12): M.add(xylo(p, .7), t, .3, .4, .2)
    if k == 'win':
        M.add(melodion(s.lead(0, 9, 0, .85), s.sec), 0, .8, -.1, .2); [M.add(recorder(s.lead(0, 9, 12, .85), s.sec, f'리코더{c}', c), 0, .32, .3, .25) for c in (-6, 6)]; [M.add(xylo(p + (0 if p > 76 else 12), .7), t, .32, .4, .3) for t, d, p, v in s.lead()]
        pads(s, M, organ, 1, 3, .30, 55, 68, .1, .2); [M.add(hit('deok' if j % 2 else 'kung', .8), s.at(1, j * 1.5), .5, .1, .2) for j in range(8)]; M.add(hit('kung', 1), s.at(2, 0), .8, 0, .2); M.add(hit('tri_', 1), s.at(2, 0), .7, .4, .4); [M.add(organ([(0, .5, p, 1)], 1, f'낮은{p}'), s.at(b, st), .7) for b, st, p in ((1, 0, 41), (1, 6, 43), (2, 0, 36))]
    if k == 'lose':
        M.add(melodion([(t, d, p, v * .9) for t, d, p, v in s.lead(0, 2, 0, .9)], s.sec), 0, .8, 0, .2); M.add(organ([(0, .35, 48, 1)], 1, '끝'), s.at(2, 3), .9); M.add(hit('casta', .9), s.at(2, 3), .55, .2, .2); [M.add(organ([(0, .22, p, .9)], .7, f'낮은{p}'), s.at(b, st), .7) for b, st, p in ((0, 0, 45), (0, 6, 43), (1, 0, 41), (1, 6, 43))]; M.add(hit('big', .8), s.at(1, 6), .5)
    global NOW; NOW = M
    return M.out((.9, 4500) if k != 'noeul' else (1.6, 3800), -17 if k in ('nori', 'noeul') else -15.5)

# ── 나. 통기타랑 하모니카, 아코디언, 느린 피아노
def strum(M, c, at, v, up=False, g=1, d=.5, pan=-.25):
    sh = SHAPE[c]; L = sh[::-1][:4] if up else sh
    for i, p in enumerate(L): M.add(guitar(p, d, round(v * (1 - .05 * i), 2)), at + i * (.009 if up else .013), .30 * g, pan, .16)
def na(k):
    s = Score(k, 80 if k == 'noeul' else 118 if k == 'nori' else None); M = Mix(s.sec); end = s.F
    if k == 'nori':
        M.add(whistle(s.lead(0, 8, 12, .97), s.sec), 0, .60, .1, .35); M.add(harmonica(s.lead(8, 16, 0, .97), s.sec), 0, .85, .1, .28); M.add(whistle(s.lead(12, 16, 12, .97, .7), s.sec, '휘파람2'), 0, .30, .35, .4)
        for bar in range(end):
            for st, up, v in ((0, 0, .8), (2, 0, .62), (3, 1, .5), (5, 1, .55), (6, 0, .62), (7, 1, .5)):
                if bar == end - 1 and st > 0: break
                strum(M, s.name_at(bar, st), s.at(bar, st), v, up, 1, 2.2 if bar == end - 1 else .30)
            r0 = low(chord(s.ch[bar][0])[1], 33); r1 = low(chord(s.ch[bar][-1])[1], 33) if len(s.ch[bar]) > 1 else (r0 + 7 if r0 < 40 else r0 - 5)
            for st, p, v in ((0, r0, .9), (3, r0, .5), (4, r1, .8)): M.add(bass(p, .36, v), s.at(bar, st), .62, 0, .06, .004)
            if bar >= 2 and bar < end - 1:
                for st in range(8): M.add(hit('shake', .8 if st % 2 else .5, st % 4), s.at(bar, st), .55, .4, .1, .004)
                for st in (2, 6): M.add(hit('clap', .7, (bar + st) % 3), s.at(bar, st), .26, -.1, .35, .005)
                M.add(hit('cajon', .8), s.at(bar, 0), .5, 0, .08); M.add(hit('cajon', .6), s.at(bar, 3), .4, 0, .08)
        pads(s, M, accordion, 8, 16, .42, 55, 67, -.35, .3)
    if k == 'noeul':
        for t, d, p, v in s.lead(0, 4, 0, 1.0, .72): M.add(piano(p, d + .5, round(v, 2)), t, .55, .15, .4, .008)      # 첫 네 마디는 피아노 혼자
        M.add(harmonica(s.lead(4, 16, 0, .98), s.sec), 0, .85, .05, .38); M.add(accordion(s.third(8, 14, .7), s.sec, '아코디언2'), 0, .55, -.3, .35); pads(s, M, accordion, 6, 16, .30, 53, 65, -.35, .4)
        for bar in range(end):
            for i, c in enumerate(s.ch[bar]):
                sh = SHAPE[c]; n = len(s.ch[bar]); w = 12 // n; last = bar >= 14
                if bar >= 2:
                    seq = [(0, 0), (2, 2), (4, 3), (6, 4 if len(sh) > 4 else 3), (8, 3), (10, 2)] if n == 1 else [(0, 0), (2, 2), (4, 3)]
                    for st, j in seq:
                        if bar == 15 and st > 0: break
                        M.add(guitar(sh[min(j, len(sh) - 1)], 3.0 if last else 1.1, .74 if st == 0 else .52), s.at(bar, i * w + st), .42, -.25, .28, .006)
                if bar < 2 or bar >= 8:
                    pcs, bs = chord(c); M.add(piano(low(bs, 41), 1.6, .5), s.at(bar, i * w), .45, .1, .35, .006)
                    for st in (4, 8):
                        if st < w and bar < 14: [M.add(piano(p, .5, .34), s.at(bar, i * w + st) + j * .006, .34, .2, .35, .005) for j, p in enumerate(near(pcs, 57, 69)[:3])]
                if bar >= 4: M.add(bass(low(chord(c)[1], 33), 1.2, .75), s.at(bar, i * w), .50, 0, .08)
        strum(M, 'F', s.at(15, 4), .45, False, .9, 3)
    if k == 'piano':
        lag = lambda t: t + .10 * np.sin(t * .42) + (.05 if int(t / s.bar) % 4 == 3 else 0)      # 사람이 치는 것처럼 밀고 당김
        for t, d, p, v in s.lead(0, 16, 0, 1.0, .80): M.add(piano(p, round(d + .9, 1), round(v * (.92 if t < 4 * s.bar else 1), 2)), lag(t), .60, .12, .55, .010)
        for bar in range(16):
            pcs, bs = chord(s.ch[bar][0]); b0 = low(bs, 38); v = [p for p in near(pcs, b0 + 5, 66)]; pat = [b0, v[1 % len(v)], v[2 % len(v)], v[3 % len(v)], v[2 % len(v)], v[1 % len(v)]]
            for j, st in enumerate((0, 2, 4, 6, 8, 10)):
                if bar == 15 and j > 0: break
                M.add(piano(pat[j], 2.6 if j == 0 else 1.5, .46 if j == 0 else .32), lag(s.at(bar, st)), .46, -.18, .5, .012)
            if bar >= 8 and bar < 15: M.add(guitar(pat[0] + 12, 2.5, .5), lag(s.at(bar, 0)), .30, -.35, .4); M.add(guitar(pat[3], 2.0, .4), lag(s.at(bar, 6)), .26, -.35, .4)
        M.add(accordion([(t, d, p, v * .8) for t, d, p, v in s.lead(8, 15, -12, 1.0, .7)], s.sec, '아코디언3'), 0, .34, -.3, .5); M.add(harmonica(s.lead(12, 16, 0, .98, .75), s.sec), .06, .42, .2, .5)
    if k == 'hanpan':
        M.add(harmonica(s.lead(0, 10, 0, .85), s.sec), 0, .95, .1, .14); M.add(accordion(s.third(5, 9, .8), s.sec, '아코디언2'), 0, .6, -.3, .15)
        for bar in range(end):
            c = s.ch[bar][0]; sh = SHAPE[c]; r0 = low(chord(c)[1], 33)
            hits = [(0, .95), (3, .9), (9, .95)] if bar == 0 else [(0, .95)] if bar == end - 1 else [(3, .6), (6, .7), (9, .75), (11, .5)]
            for st, v in hits: strum(M, c, s.at(bar, st), v, st in (11,), 1.0, 1.4 if bar == end - 1 else .16)
            if 0 < bar < end - 1:
                for st, p in ((0, sh[0]), (2, sh[0]), (3, sh[1]), (5, sh[0]), (6, sh[0] + 12), (8, sh[1]), (9, sh[0]), (11, sh[1])): M.add(mute(p, .8), s.at(bar, st), .55, -.35, .08, .003)
                for st, p in ((0, r0), (3, r0), (6, r0 + 12 if r0 < 36 else r0), (8, r0), (9, r0 + 7 if r0 < 40 else r0 - 5)): M.add(bass(p, .18, .85), s.at(bar, st), .62, 0, .05)
                for st, n, v in ((0, 'cajon', 1), (3, 'cajons', .75), (5, 'cajon', .5), (6, 'cajon', .8), (8, 'cajons', .4), (9, 'cajons', .85), (11, 'cajon', .5)): M.add(hit(n, v, st % 3), s.at(bar, st), .75, .1, .12, .003)
                for st in range(0, 12): M.add(hit('shake', .7 if st % 3 == 0 else .4, st % 4), s.at(bar, st), .42, .4, .08, .003)
                for st in (3, 9): M.add(hit('clap', .8, bar % 3), s.at(bar, st), .30, 0, .25, .004)
            else: [M.add(hit('cajon', 1), s.at(bar, st), .85, 0, .15) for st, _ in hits]; [M.add(hit('clap', .9, st % 3), s.at(bar, st), .34, 0, .25) for st, _ in hits]
    if k == 'win':
        M.add(harmonica(s.lead(0, 9, 0, .9), s.sec), 0, .8, .1, .22); M.add(whistle(s.lead(1, 9, 12, .9), s.sec), 0, .35, .3, .3)
        for b, st, c, v in ((0, 0, 'C', .7), (0, 6, 'C', .7), (0, 9, 'C', .6), (1, 0, 'F', .85), (1, 3, 'F', .7), (1, 6, 'G7', .85), (1, 9, 'G7', .8), (1, 11, 'G7', .6), (2, 0, 'C', 1)): strum(M, c, s.at(b, st), v, st == 11, 1.1, 1.8 if b == 2 else .3); M.add(hit('clap', .8, st % 3), s.at(b, st), .28, 0, .3); M.add(hit('cajon', .9), s.at(b, st), .6)
    if k == 'lose':
        M.add(harmonica(s.lead(0, 2, 0, .95), s.sec), 0, .85, .1, .25)
        for b, st, c in ((0, 0, 'Am'), (0, 6, 'Am7'), (1, 0, 'Dm7'), (1, 6, 'G7')): strum(M, c, s.at(b, st), .5, False, .9, .7)
        M.add(mute(36, .9), s.at(2, 3), 1.2); M.add(mute(48, .9), s.at(2, 3), .9, -.2); M.add(hit('cajons', .9), s.at(2, 3), .6)
    global NOW; NOW = M
    return M.out((1.0, 4200) if k not in ('noeul', 'piano') else (2.0, 3600), -17 if k in ('nori', 'noeul') else -19 if k == 'piano' else -15.5)

# ── 다. 그때 손에 들고 하던 게임기 소리
def da(k):
    s = Score(k, 92 if k == 'noeul' else 132 if k == 'nori' else None); M = Mix(s.sec); end = s.F; up = 12 if k in ('nori', 'hanpan') else 0
    def ec(x, g, pan): M.add(x, 0, g, pan, .06); M.add(lp(x, 3500), s.st * s.beat * .75, g * .28, -pan * 1.6, .10); M.add(lp(x, 2500), s.st * s.beat * 1.5, g * .12, pan * 1.6, .10)
    if k in ('nori', 'noeul', 'hanpan'):
        half = end // 2; L = s.lead(0, half, up if k != 'noeul' else 0, .90); L2 = s.lead(half, end, up if k != 'noeul' else 0, .90); ec(chip(L, s.sec, .25), .85, -.05); ec(chip(L2, s.sec, .5 if k != 'hanpan' else .125, lv=.18), .85, -.05); ec(chip([(t, d, p + (0 if k == 'noeul' else 12), v) for t, d, p, v in s.third(half, end - 1, .6)], s.sec, .125), .45, .4)
        A = []; B = []
        for bar in range(end - 1):
            for i, c in enumerate(s.ch[bar]):
                n = len(s.ch[bar]); w = s.div / n; pcs, bs = chord(c); v = near(pcs, 60, 76); b0 = low(bs, 36)
                if k == 'noeul': A += [(s.at(bar, i * w + st), s.st * 1.7, v[j % len(v)], .55) for j, st in enumerate(range(2, int(w), 2))]; B += [(s.at(bar, i * w), s.st * w * .85, b0, .95)]
                elif k == 'nori':
                    A += [(s.at(bar, i * w + st) + j * s.st / 3.02, s.st / 3.2, v[j % 3], .55) for st in range(1, int(w), 2) for j in range(3)]; B += [(s.at(bar, i * w + st), s.st * .85, b0 + o, .95) for st, o in ((0, 0), (2, 12), (4, 7 if n == 1 else 0), (6, 12)) if st < w]
                else: A += [(s.at(bar, i * w + st), s.st * .5, v[(st * 2) % 3 + (1 if st % 3 == 2 else 0)], .5) for st in range(int(w))]; B += [(s.at(bar, st), s.st * .9, b0 + o, 1) for st, o in ((0, 0), (2, 0), (3, 12), (5, 0), (6, 0), (8, 12), (9, 0), (11, 7))]
        M.add(chip(A, s.sec, .125, (0, 6, 1), .09, .20), 0, .62, .35, .06); M.add(tri(B, s.sec), 0, .40, 0, .02)
        for bar in range(end - 1):
            if k == 'noeul': D = [(0, 'nk', .5), (4, 'nh', .6), (8, 'nh', .6), (10, 'nh', .3)]
            elif k == 'nori': D = [(0, 'nk', .9), (3, 'nk', .5), (4, 'nk', .8), (2, 'ns', .7), (6, 'ns', .7)] + [(i, 'nh', .7 if i % 2 else .4) for i in range(8)] + ([(7, 'ns', .5)] if bar % 4 == 3 else [])
            else: D = [(0, 'nk', 1), (3, 'ns', .7), (5, 'nk', .6), (6, 'nk', .9), (8, 'nk', .6), (9, 'ns', .8), (11, 'ns', .4)] + [(i, 'nh', .6 if i % 3 == 0 else .35) for i in range(12)]
            for st, n, v in D: M.add(hit(n, v, st % 4), s.at(bar, st), .62 if n != 'nh' else .5, 0 if n != 'nh' else .2, .03)
        e = s.at(end - 1, 0); pc, bs = chord(s.ch[-1][0]); M.add(tri([(0, .8, low(bs, 36), 1)], 1), e, .8); M.add(chip([(i * .05, .6, p, .6) for i, p in enumerate(near(pc, 60, 80)[:4])], 1.2, .25, (0, 6, 1), .3), e, .6, .2, .1)
    if k == 'win':
        ec(chip(s.lead(0, 9, 12, .85), s.sec, .25), .85, 0); ec(chip([(t, d, p + 12, .6) for t, d, p, v in s.third(0, 9)], s.sec, .5, lv=.14), .6, .3); M.add(tri([(s.at(b, st), .3, p, 1) for b, st, p in ((0, 0, 48), (0, 6, 48), (0, 9, 48), (1, 0, 41), (1, 3, 41), (1, 6, 43), (1, 9, 43), (2, 0, 48))], s.sec), 0, .8); [M.add(hit('ns', .5 + .05 * j), s.at(1, j * 1.5), .5) for j in range(8)]; M.add(hit('nk', 1), s.at(2, 0), .8); M.add(chip([(i * .045, .25, 72 + p, .6) for i, p in enumerate((0, 4, 7, 12, 16, 19, 24))], 1, .125, (0, 6, 1), .12), s.at(2, 0), .6, .3, .1)
    if k == 'lose':
        ec(chip(s.lead(0, 2, 12, .9), s.sec, .5, (30, 5, .1), lv=.17), .85, 0); M.add(tri([(s.at(b, st), .5, p, 1) for b, st, p in ((0, 0, 45), (0, 6, 43), (1, 0, 41), (1, 6, 43))], s.sec), 0, .8); M.add(chip([(0, .12, 48, .9)], .3, .5), s.at(2, 3), .9); M.add(hit('nk', .9), s.at(2, 3), .7)
    global NOW; NOW = M
    return M.out((.6, 3500), -17.5 if k in ('nori', 'noeul') else -16)

if __name__ == '__main__':
    import time
    for w in sys.argv[2].split(','):
        for k in (sys.argv[3].split(',') if len(sys.argv) > 3 else SONGS):
            if SONGS[k].get('only', w) != w: continue
            t = time.time(); y = {'ga': ga, 'na': na, 'da': da}[w](k); save(os.path.join(sys.argv[1], f'{w}_{k}.wav'), y); a, b, c = look(y.mean(0)); print(f'{w} {k:7} {y.shape[1] / SR:5.1f}초 크기 {lufs(y):.1f} 꼭대기 {np.abs(y).max():.2f} 무게중심 {a:.0f} 5k위 {b:.1f}% 낮은쪽 {c:.0f}%  ({time.time() - t:.0f}초)\n     {NOW.table}', flush=True)
