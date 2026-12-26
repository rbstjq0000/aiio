# 뽑은 소리를 게임에 넣고 유니티 이름표(.meta)를 붙임.  python put.py <new 폴더> <장소 ogg 폴더>
import sys, os, hashlib, shutil
new, jari = sys.argv[1:3]; A = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Audio'); RS = os.path.join(A, 'Resources')
gid = lambda p: hashlib.md5(('makcha sori ' + os.path.relpath(p, A).replace(os.sep, '/')).encode()).hexdigest()
T = open(os.path.join(A, 'wind.wav.meta'), encoding='utf8').read(); G = T.split('guid: ')[1][:32]
def meta(p, load=0, comp=0):
    if os.path.exists(p + '.meta'): return
    open(p + '.meta', 'w', encoding='utf8', newline='\n').write(T.replace(G, gid(p)).replace('loadType: 0', f'loadType: {load}').replace('compressionFormat: 1', f'compressionFormat: {comp}').replace('preloadAudioData: 0', 'preloadAudioData: 1'))
def fold(p):
    os.makedirs(p, exist_ok=True)
    if not os.path.exists(p + '.meta'): open(p + '.meta', 'w', encoding='utf8', newline='\n').write(f'fileFormatVersion: 2\nguid: {gid(p)}\nfolderAsset: yes\nDefaultImporter:\n  externalObjects: {{}}\n  userData: \n  assetBundleName: \n  assetBundleVariant: \n')
fold(RS); fold(os.path.join(RS, 'sori')); fold(os.path.join(RS, 'jari')); n = b = 0
for g in sorted(os.listdir(new)):
    fold(os.path.join(RS, 'sori', g))
    for f in sorted(os.listdir(os.path.join(new, g))): q = os.path.join(RS, 'sori', g, f); shutil.copyfile(os.path.join(new, g, f), q); meta(q); n += 1; b += os.path.getsize(q)
for f in ('super', 'mun', 'gyo', 'nol', 'dan', 'jip', 'oh', 'pc', 'maemi'): q = os.path.join(RS, 'jari', f + '.ogg'); shutil.copyfile(os.path.join(jari, f + '.ogg'), q); meta(q, 1, 1); n += 1; b += os.path.getsize(q)
print(f'{n}개 {b / 1e6:.1f}MB 넣음')
