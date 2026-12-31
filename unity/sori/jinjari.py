# 장소마다 깔리는 소리를 진짜 녹음(CC0)에서 떼어 이음매 없이 돌게 만듦. 어디서 받았는지는 docs/소리출처.md
# 돌리기: 블렌더에 딸린 파이썬으로  python -I -X utf8 jinjari.py <44100 wav 폴더> <나올 폴더>. 나온 wav를 ffmpeg로 ogg로 바꿔 Assets/Audio/Resources/jari에
# 표: 이름 → [(녹음 번호, 몇 초부터, 크기, 왼오)], 몇 초짜리, 크기(LUFS 어림), 높은 데 깎기(Hz)
import sys, wave, numpy as np
SR = 44100
PYO = {
    'nol': ([('175904', 55, 1, 0)], 44, -34, 9000), 'super': ([('634978', 58, 1, 0)], 44, -38, 9000), 'dan': ([('274988', 90, 1, 0)], 42, -37, 7000), 'mun': ([('688943', 40, 1, 0)], 44, -38, 9000),
    'jip': ([('149936', 60, 1, 0)], 44, -47, 2200), 'gyo': ([('159739', 146, 1, 0)], 44, -40, 2600), 'oh': ([('343151', 8, 1, 0)], 44, -33, 7000), 'pc': ([('320550', 60, 1, -.5), ('320550', 8, .7, .6)], 44, -41, 6000), '밤': ([('708019', 48, 1, 0)], 44, -42, 7000)}
GYEOP = 4      # 끝을 앞에 겹치는 초
def rd(p):
    w = wave.open(p); return np.frombuffer(w.readframes(w.getnframes()), '<i2').reshape(-1, 2).T / 32768
def make(l, sec, lv, hi):
    n = sec * SR; y = np.zeros((2, n))
    for q, at, g, pan in l:
        x = rd(f'{sys.argv[1]}/{q}.wav')[:, int(at * SR):][:, :n]; x = np.pad(x, ((0, 0), (0, n - x.shape[1])))
        if pan: m = x.mean(0); a = (pan + 1) * np.pi / 4; x = np.stack([m * np.cos(a), m * np.sin(a)]) * 1.4
        y += x * g
    f = np.fft.rfftfreq(n, 1 / SR); f[0] = 1; y = np.fft.irfft(np.fft.rfft(y) / (1 + (170 / f) ** 4) ** .5 / (1 + (f / hi) ** 6) ** .5, n)
    c = GYEOP * SR; t = np.linspace(0, np.pi / 2, c); y[:, :c] = y[:, :c] * np.sin(t) + y[:, -c:] * np.cos(t); y = y[:, :-c]
    y *= 10 ** (lv / 20) / np.sqrt((y ** 2).mean()); top = 10 ** ((lv + 17) / 20); a = np.abs(y); return np.where(a > top, np.sign(y) * top * (1 + .5 * np.tanh((a / top - 1) / .5)), y)      # 코앞에서 튀는 것만 눌러 둠
for k, v in PYO.items():
    y = make(*v); w = wave.open(f'{sys.argv[2]}/{k}.wav', 'wb'); w.setparams((2, 2, SR, 0, 'NONE', '')); w.writeframes((np.clip(y, -1, 1).T * 32767).astype('<i2').tobytes()); w.close(); print(k, y.shape[1] / SR, round(20 * np.log10(np.abs(y).max()), 1))
