# 받은 곡을 게임에 넣음. 크기를 예전 노래(dusk.ogg)에 맞추고, 앞뒤 빈 데를 자르고, 도는 곡은 이음매를 맞춤
#   blender -b --python bgm.py -- <받은 곡이 든 폴더> [더 있으면 폴더]
# 나오는 데는 Assets/Audio/Resources/bgm. 이 폴더는 저장소에 안 올라감(.gitignore). 곡을 따로 퍼뜨리면 안 되는 조건이라 그럼
import sys, os, re, aud, subprocess, tempfile, hashlib
HERE = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, HERE)
from so import *
A = os.path.join(HERE, '..', 'Assets', 'Audio'); OUT = os.path.join(A, 'Resources', 'bgm')
# 게임에서 부르는 이름: (받은 파일 이름에 든 글자, 크기, 도는 길이)   길이가 0이면 한 번 틀고 끝, -1이면 파일 통째로 돎
T = {
    'hammock':   (r'072|ハンモック|hammock', -17.5, 0),
    'orgel':     (r'073|忘れもの|wasuremono', -18, 0),
    'room':      (r'047|子供部屋|kodomobeya', -18, 0),
    'sakura':    (r'021|桜スキップ|sakura', -17.5, 0),
    'mouse':     (r'080|ねずみ|nezumi', -17.5, 0),
    'haebaragi': (r'acoustic32|haebaragi', -17.5, 0),
    'gita':      (r'you ?and ?me', -18, 0),
    'yetnal':    (r'BGM-059|古き', -19, 0),
    'gati':      (r'BGM-054|ガーティ', -17.5, 0),
    'toys':      (r'toys_march2_loop.*\.ogg$', -16, -1),
    'frog':      (r'frog|かえる', -17, 96.0),
}
files = [os.path.join(r, f) for d in sys.argv[sys.argv.index('--') + 1:] for r, _, fs in os.walk(d) for f in sorted(fs) if f.lower().endswith(('.mp3', '.ogg', '.wav', '.m4a'))]
tmp = tempfile.mkdtemp(); no = []
for k, (pat, want, loop) in T.items():
    p = next((f for f in files if re.search(pat, os.path.basename(f), re.I)), None)
    if not p: no.append(k); continue
    s = aud.Sound(p); s = s if s.specs[0] == SR else s.resample(SR, 2); x = np.asarray(s.data(), float).T; x = np.vstack([x, x]) if len(x) == 1 else x[:2]
    if loop == 0:      # 앞뒤 빈 데를 자르고 끝을 살짝 줄임
        e = np.nonzero(np.abs(x).max(0) > .0015)[0]; x = x[:, max(0, e[0] - 1300):e[-1] + 4410].copy(); n = min(8820, x.shape[1]); x[:, -n:] *= np.linspace(1, 0, n) ** 2; x[:, :600] *= np.linspace(0, 1, 600)
    elif loop > 0:      # mp3는 앞에 1105칸이 비어 있음. 넘친 꼬리는 머리에 겹쳐서 울림이 이어지게
        n = int(round(loop * SR)); y = x[:, 1105:]; z = y[:, n:].copy(); x = y[:, :n].copy(); z *= np.linspace(1, 0, z.shape[1]); x[:, :z.shape[1]] += z
    x *= 10 ** ((want - lufs(x)) / 20); top = np.abs(x).max(); x *= min(1, .89 / top); save(os.path.join(tmp, 'bgm', k + '.wav'), x)
    print(f'{k:10} {os.path.basename(p)[:44]:44} {x.shape[1] / SR:6.1f}초 {lufs(x):.1f} 꼭대기 {np.abs(x).max():.2f}', flush=True)
if os.path.isdir(os.path.join(tmp, 'bgm')):
    sys.argv = ['enc', '--', 'ogg', os.path.join(A, 'Resources'), os.path.join(tmp, 'bgm')]; exec(compile(open(os.path.join(HERE, 'enc.py'), encoding='utf8').read(), os.path.join(HERE, 'enc.py'), 'exec'))
gid = lambda p: hashlib.md5(('makcha sori ' + os.path.relpath(p, A).replace(os.sep, '/')).encode()).hexdigest(); M = open(os.path.join(A, 'wind.wav.meta'), encoding='utf8').read(); G = M.split('guid: ')[1][:32]
if os.path.isdir(OUT):
    if not os.path.exists(OUT + '.meta'): open(OUT + '.meta', 'w', encoding='utf8', newline='\n').write(f'fileFormatVersion: 2\nguid: {gid(OUT)}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
    for f in os.listdir(OUT):      # 긴 곡이라 틀면서 읽게 함(loadType 2)
        if f.endswith('.ogg') and not os.path.exists(os.path.join(OUT, f + '.meta')): q = os.path.join(OUT, f); open(q + '.meta', 'w', encoding='utf8', newline='\n').write(M.replace(G, gid(q)).replace('loadType: 0', 'loadType: 2').replace('quality: 1\n', 'quality: 0.7\n').replace('normalize: 1', 'normalize: 0'))
print('아직 없는 곡:', ', '.join(no) or '없음')
