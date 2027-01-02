# 딱지 내려치는 소리. 바닥에 신문지 내려친 진짜 녹음(CC0)을 바탕으로, 종이가 바닥 때리는 짝이랑 바닥이 울리는 쿵을 겹침. 받은 데는 docs/소리출처.md
# 돌리기: 블렌더에 딸린 파이썬으로  python -I -X utf8 ddakjin.py <44100 한 줄짜리 wav 폴더> <나올 폴더>. 나온 wav를 ffmpeg로 ogg로 바꿔 Assets/Audio/Resources/sori/Ddak, Gomu에
import sys, wave, numpy as np
SR = 44100
def rd(q): w = wave.open(f'{sys.argv[1]}/{q}.wav'); return np.frombuffer(w.readframes(w.getnframes()), '<i2') / 32768
# 터지는 데를 찾아 2ms 앞에서 자름. sec 길이, k 높낮이(1보다 작으면 낮고 묵직), lo hi 깎을 데(Hz), fade 잦아드는 초
def cut(q, at, sec, k=1, lo=0, hi=0, fade=.08):
    x = rd(q)[int(max(0, at - .05) * SR):]; x = x[:int((sec * k + .30) * SR)]; i = int(np.argmax(np.abs(x[:int(.20 * SR)]) > .30 * np.abs(x[:int(.20 * SR)]).max())); x = x[max(0, i - 88):]; n = int(sec * SR); y = np.interp(np.arange(n) * k, np.arange(len(x)), x, right=0)
    f = np.fft.rfftfreq(2 * n, 1 / SR); f[0] = 1e-3; Y = np.fft.rfft(y, 2 * n)
    if lo: Y = Y / (1 + (lo / f) ** 4) ** .5
    if hi: Y = Y / (1 + (f / hi) ** 4) ** .5
    y = np.fft.irfft(Y, 2 * n)[:n]; t = np.arange(n) / SR; y = y * np.exp(-np.maximum(0, t - (sec - 3 * fade)) / fade); y *= np.clip((sec - t) / .02, 0, 1) * np.clip(t / .0006, 0, 1); return y / np.abs(y).max()
# 겹치고 꼭대기를 둥글게 눌러서 꽉 차게
def mix(l, dr, top=.92):
    n = max(len(a) for a, _ in l); y = np.zeros(n)
    for a, g in l: y[:len(a)] += a * g
    y = np.tanh(y * dr / np.abs(y).max()) ; return y / np.abs(y).max() * top
def put(name, y): w = wave.open(f'{sys.argv[2]}/{name}.wav', 'wb'); w.setparams((1, 2, SR, 0, 'NONE', '')); w.writeframes((y * 32767).astype('<i2').tobytes()); w.close(); S_ = np.abs(np.fft.rfft(y)) ** 2; f = np.fft.rfftfreq(len(y), 1 / SR); print(name, f'{len(y) / SR:.2f}s 세기 {np.sqrt((y[:int(.06 * SR)] ** 2).mean()):.2f} 낮은 것 {S_[f < 180].sum() / S_.sum():.2f} 높은 것 {S_[f > 2500].sum() / S_.sum():.2f}')
A = [('67040', 0), ('67035', .03), ('67037', .01), ('67036', .08)]; B = [('67035', .03), ('67040', 0), ('67037', .01)]
for i, (q, at) in enumerate(A): put(f'Ddak_jjak_{i}', mix([(cut(q, at, .30, 1, 120), 1), (cut('67038', 0, .22, 1.05, 0, 400), .30)], 1.6))
for i, (q, at) in enumerate(B): put(f'Ddak_jjakbig_{i}', mix([(cut(q, at, .34, .92, 90), 1), (cut('67038', 0, .40, .80 + .05 * i, 0, 300, .10), .75), (cut('337148', 0, .14, .80 + .06 * i, 500), .38)], 2.2))
for i in range(3): put(f'Gomu_jjak_{i}', mix([(cut('337148', 0, .20, .62 + .05 * i, 250), 1), (cut('367064', 2.5, .22, 1.2 + .1 * i, 0, 1200), .55), (cut('67038', 0, .20, 1.1, 0, 350), .35)], 1.7))
for i in range(2): put(f'Gomu_jjakbig_{i}', mix([(cut('337148', 0, .26, .52 + .05 * i, 200), 1), (cut('367064', 2.5, .30, .95 + .1 * i, 0, 1200), .7), (cut('67038', 0, .38, .82 + .05 * i, 0, 300, .10), .75)], 2.3))
