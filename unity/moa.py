# 이어 찍은 낱장 모아 보기: python -X utf8 moa.py 폴더 나갈.jpg [가로칸 4] [칸너비 480] [처음 0] [끝] [건너뜀 24] [단계 이름] [왼 위 오른 아래]
import sys, glob, os
from PIL import Image, ImageDraw, ImageFont
a = sys.argv[1:] + [''] * 12; d, o = a[0], a[1]; I = lambda i, v: int(a[i]) if a[i] else v; n, w, s, e, k = I(2, 4), I(3, 480), I(4, 0), I(5, 99999), I(6, 24)
f = sorted(glob.glob(f'{d}/jj_*{a[7]}*.jpg'))[s:e:k]; c = tuple(int(x) for x in a[8:12]) if a[11] else None; F = ImageFont.truetype('C:/Windows/Fonts/malgun.ttf', 15); P = []
for p in f: x = Image.open(p).convert('RGB'); x = x.crop(c) if c else x; P.append(x.resize((w, w * x.height // x.width), Image.LANCZOS))
h = P[0].height; im = Image.new('RGB', (n * w, (len(P) + n - 1) // n * h)); q = ImageDraw.Draw(im)
for i, x in enumerate(P): im.paste(x, (i % n * w, i // n * h)); q.text((i % n * w + 4, i // n * h + 2), os.path.basename(f[i])[3:-4], font=F, fill=(255, 255, 0), stroke_width=2, stroke_fill=(0, 0, 0))
im.save(o, quality=88); print(len(P), im.size)
