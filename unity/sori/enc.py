# wav를 작게 줄임. 블렌더에 든 인코더를 씀.  blender -b --python enc.py -- opus|ogg <넣을 폴더> <들어 있는 폴더>... 
import sys, os, aud; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from so import *
kind, out, *src = sys.argv[sys.argv.index('--') + 1:]
def to(x, n, m): X = np.fft.rfft(x, axis=1); k = m // 2 + 1; X = X[:, :k] if X.shape[1] >= k else np.pad(X, ((0, 0), (0, k - X.shape[1]))); return np.fft.irfft(X, m, axis=1) * m / n
def crc_(b, T_=[]):
    if not T_:
        for i in range(256):
            r = i << 24
            for _ in range(8): r = ((r << 1) ^ 0x04c11db7) & 0xffffffff if r & 0x80000000 else (r << 1) & 0xffffffff
            T_.append(r)
    c = 0
    for x in b: c = ((c << 8) & 0xffffffff) ^ T_[(c >> 24) ^ x]
    return c
def cut(q, n):      # 인코더가 끝에 붙인 빈 데를 잘라서 길이를 딱 맞춤. 안 그러면 이어 틀 때 끊김
    b = open(q, 'rb').read(); i = 0; P = []
    while i < len(b): k = b[i + 26]; h = 27 + k; e = i + h + sum(b[i + 27:i + h]); P.append(bytearray(b[i:e])); i = e
    if kind == 'opus': n += int.from_bytes(P[0][28 + 10:28 + 12], 'little')      # 앞에서 버리는 만큼
    o = []
    for g in P:
        gp = int.from_bytes(g[6:14], 'little', signed=True); last = gp >= n or g is P[-1]
        if last: g[6:14] = int(min(gp, n)).to_bytes(8, 'little', signed=True); g[5] |= 4; g[22:26] = b'\0' * 4; g[22:26] = crc_(g).to_bytes(4, 'little')
        o.append(bytes(g))
        if last: break
    open(q, 'wb').write(b''.join(o))
tot = 0; cnt = 0
for d in src:
    for r, _, fs in os.walk(d):
        for f in fs:
            if not f.endswith('.wav'): continue
            p = os.path.join(r, f); q = os.path.join(out, os.path.basename(d), os.path.relpath(p, d))[:-4] + ('.opus' if kind == 'opus' else '.ogg'); os.makedirs(os.path.dirname(q), exist_ok=True)
            if os.path.exists(q) and os.path.getmtime(q) > os.path.getmtime(p): tot += os.path.getsize(q); cnt += 1; continue
            x, rt = load(p); hz_ = 48000 if kind == 'opus' else 44100
            if rt != hz_:      # 이어 트는 것은 빙 돌려서 바꾸고 나머지는 끝에 빈 데를 덧댔다가 자름
                n = x.shape[1]; m = int(round(n * hz_ / rt)); turn = os.path.basename(d) == 'jari' or os.path.basename(r) == 'all'; z = 0 if turn else 4410 * (1 + n // 44100); x = to(np.pad(x, ((0, 0), (0, z))), n + z, int(round((n + z) * hz_ / rt)))[:, :m]
            if os.path.basename(r) == 'all': x = np.tile(x, 4)      # 1초짜리는 줄이면 앞머리가 일그러져서 네 번 이어 두고 가운데만 돌림
            tmp = q + '.tmp.wav'; save(tmp, x, hz_); ch = aud.CHANNELS_STEREO if len(x) == 2 else aud.CHANNELS_MONO; br = (int(os.environ.get('BR', 64000)) if len(x) == 2 else 48000) if kind == 'opus' else 128000
            aud.Sound(tmp).write(q if kind != 'opus' else q[:-5] + '.ogg', hz_, ch, aud.FORMAT_FLOAT32, aud.CONTAINER_OGG, aud.CODEC_OPUS if kind == 'opus' else aud.CODEC_VORBIS, br, 4096)
            if kind == 'opus': os.replace(q[:-5] + '.ogg', q)
            os.remove(tmp); cut(q, x.shape[1]); tot += os.path.getsize(q); cnt += 1
print(f'줄임 {cnt}개 {tot / 1e6:.2f}MB')
