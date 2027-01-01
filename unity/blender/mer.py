# 메롱 얼굴. 씨익(heh)에서 입만 혀 내민 것(hek)으로 바꿔 붙임. faces.py로 표정을 다시 뽑았으면 한 번 돌릴 것
# python -X utf8 blender/mer.py
import os
from PIL import Image
D = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Resources', 'Eolgul')
for f in sorted(os.listdir(D)):
    if not f.endswith('_heh.png'): continue
    m = f[:-8]; a = Image.open(os.path.join(D, f)).convert('RGBA'); b = Image.open(os.path.join(D, m + '_hek.png')).convert('RGBA'); k = a.width / 200
    q = tuple(round(v * k) for v in (70, 135, 133, 196)); a.paste(b.crop(q), q[:2]); a.save(os.path.join(D, m + '_mer.png')); print(m)
