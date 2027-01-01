# 난장 시험 보기. 창마다 적은 "판"을 같은 때끼리 견줘 서로 다르게 보이는 것을 적음
#   python -X utf8 nanjang.py 폴더
import re, sys, os, glob, collections
D = sys.argv[1]; P = collections.defaultdict(dict); err = collections.Counter()
for d in sorted(glob.glob(os.path.join(D, '[0-9]'))):
    n = int(os.path.basename(d)); f = os.path.join(d, 'log.txt')
    if not os.path.exists(f): continue
    last = ''; iss = []; L = open(f, encoding='utf-8', errors='replace').read().split('\n')
    for i, l in enumerate(L):
        if 'Exception' in l and 'ColorGrading' not in ''.join(L[i + 1:i + 4]) and not l.startswith('UnityEngine') and '(at <' not in l:
            at = next((q.strip()[:140] for q in L[i + 1:i + 12] if q.strip().startswith('at ') and 'UnityEngine' not in q), ''); err[l.strip()[:120] + ' ' + at] += 1
        if '이상 ' in l: iss.append(l.replace('[이야기] ', '')[:330])
        m = re.search(r'판 (\d+) 나 (-?\d+) 장소 (\w+) 돈 (\d+) 자리 (\S+) 사람 (.*?) 물건 (.*?) 가방 (.*?) 떼 (.*?) 장 (\d+) 느림 (\d+) 셈 (.*)', l)
        if m: P[int(m[1])][int(m[2])] = dict(s=m[3], don=int(m[4]), p=m[5], nam=m[6], mul=m[7], ga=m[8], tte=m[9], fps=m[10]); last = f'장 {m[10]} 느림 {m[11]} 돈 {m[4]} {m[12]}'
    print(f'== 창 {n} {last}'); [print('  ', q) for q in iss]
print('== 오류'); [print('  ', c, e) for e, c in err.most_common(15)]
# 같은 장소에 있는 둘이 본 물건, 떼 판
bad = collections.Counter(); ex = {}; run = {}
def pr(s): return [float(x) for x in s.split('/')]
for t in sorted(P):
    q = P[t]
    for a in q:
        for b in q:
            if a >= b: continue
            A, B = q[a], q[b]; now = set()
            if A['s'] == B['s']:
                for side, (X, Y) in enumerate(((A, B), (B, A))):
                    x = {m.split(':')[0]: m.split(':') for m in X['mul'].split(',') if m}; y = {m.split(':')[0]: m.split(':') for m in Y['mul'].split(',') if m}
                    for k in x:
                        if k not in y: now.add(('한쪽에만', k, x[k][1], a if side == 0 else b))
                        elif side == 0:
                            if x[k][3] != y[k][3]: now.add(('든 사람 다름', k, x[k][1], f'{x[k][3]}|{y[k][3]}'))
                            elif x[k][2] != y[k][2]: now.add(('주인 다름', k, x[k][1], f'{x[k][2]}|{y[k][2]}'))
                            else:
                                u, v = pr(x[k][4]), pr(y[k][4])
                                if abs(u[0] - v[0]) + abs(u[1] - v[1]) > 1.5 and x[k][3] == '-1': now.add(('자리 다름', k, x[k][1], ''))
                hx = [h for h in A['tte'].split(',') if h.startswith(A['s'])]; hy = [h for h in B['tte'].split(',') if h.startswith(A['s'])]
                if [h.rsplit(':', 1)[0] for h in hx] != [h.rsplit(':', 1)[0] for h in hy]: now.add(('떼 판 다름', '', '', f'{hx}|{hy}'[:150]))
            for n in A['nam'].split(','):
                w = n.split(':')
                if len(w) > 2 and w[0] == str(b):
                    if w[1] != B['s']: now.add(('장소 다르게 앎', '', '', f'{w[1]}|{B["s"]}'))
                    elif w[1] == A['s'] and w[2] == '-': now.add(('몸 없음', '', '', ''))
                    elif w[1] == A['s']:
                        u, v = pr(w[2]), pr(B['p'])
                        if abs(u[0] - v[0]) + abs(u[1] - v[1]) > 3: now.add(('몸 자리 다름', '', '', f'{w[2]}|{B["p"]}'))
            for k in now:
                kk = (a, b) + k[:2]; run.setdefault(kk, [0, t])
                run[kk][0] = run[kk][0] + 1 if run[kk][1] >= t - 1 else 1; run[kk][1] = t
                if run[kk][0] == 2: bad[k[0]] += 1; ex.setdefault(k[0], []).append(f'창 {a},{b} 때 {t} {k[1:]}')
print('== 창끼리 다른 것(10초 넘게)'); [print('  ', c, n, '|', ' / '.join(ex[n][:4])) for n, c in bad.most_common()]
if not bad: print('   없음, 견준 때', len(P))
