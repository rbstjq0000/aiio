# 새 물건 다섯에 붙는 그림 한 장(새물건.png). 본드 튜브, 라면 스프, 라면 봉지. 이름은 다 지어낸 것
# python -X utf8 labels27.py
import os, random, math
from PIL import Image, ImageDraw, ImageFilter, ImageFont
OUT = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Resources', 'Dogam', '새물건.png'); BF = next(f for f in ('C:/Windows/Fonts/NanumGothicExtraBold.ttf', 'C:/Windows/Fonts/malgunbd.ttf') if os.path.exists(f)); F = lambda s: ImageFont.truetype(BF, s); N = 1024; im = Image.new('RGB', (N, N), '#ffffff'); d = ImageDraw.Draw(im); R = random.Random(27)
def word(x, y, s, size, fill, line=None, w=0, rot=0, im=im):
    f = F(size); b = f.getbbox(s, stroke_width=w); t = Image.new('RGBA', (b[2] - b[0] + 20, b[3] - b[1] + 20), (0, 0, 0, 0)); ImageDraw.Draw(t).text((10 - b[0], 10 - b[1]), s, font=f, fill=fill, stroke_width=w, stroke_fill=line or fill); t = t.rotate(rot, expand=True, resample=Image.BICUBIC); im.paste(t, (int(x - t.width / 2), int(y - t.height / 2)), t)
# 본드 튜브 (0,0)-(512,256). 긴 쪽이 세로로 서게 돌려서 씀
b = Image.new('RGB', (256, 512), '#f4f2ea'); q = ImageDraw.Draw(b); q.rectangle((0, 60, 256, 330), fill='#2f9c5c'); q.ellipse((48, 96, 208, 256), fill='#f7d84a'); q.ellipse((80, 120, 130, 170), fill='#fff6c8'); word(128, 300, '왕방울', 50, '#ffffff', '#1c6b3c', 5, 0, b); word(128, 385, '불어서 노는', 30, '#d23a3a', im=b); word(128, 425, '본드 풍선', 36, '#2b2b33', im=b); im.paste(b.resize((512, 256)), (0, 0))
# 스프 봉지 (512,0)-(768,256)
d.rectangle((512, 0, 768, 256), fill='#d8dade'); [d.line((512 + i * 8, 0, 512 + i * 8, 256), fill='#c9ccd2') for i in range(0, 32, 2)]; d.rectangle((512, 70, 768, 190), fill='#cf3426'); word(640, 116, '매콤', 56, '#fff3d0', '#7c130c', 4); word(640, 166, '스프', 34, '#ffe38a')
# 라면 봉지 (0,256)-(512,640)
x0, y0, w, h = 0, 256, 512, 384; d.rectangle((x0, y0, x0 + w, y0 + h), fill='#e9502c')
for i in range(11): a = i * w / 10; d.polygon([(a - 26, y0 + 60), (a + 26, y0 + 60), (a + 4, y0 + h - 40), (a - 48, y0 + h - 40)], fill='#ef6a36' if i % 2 else '#e9502c')
d.rectangle((x0, y0, x0 + w, y0 + 30), fill='#f6c93c'); d.rectangle((x0, y0 + h - 30, x0 + w, y0 + h), fill='#f6c93c'); [d.line((i, y0 + 4, i, y0 + 26), fill='#dba92a') for i in range(0, w, 9)]; [d.line((i, y0 + h - 26, i, y0 + h - 4), fill='#dba92a') for i in range(0, w, 9)]
P = [(256 + math.cos(i * math.pi / 14) * (190 if i % 2 else 142), y0 + 132 + math.sin(i * math.pi / 14) * (96 if i % 2 else 70)) for i in range(28)]; d.polygon(P, fill='#fff2c4', outline='#8c1f12'); word(256, y0 + 116, '와장창', 92, '#d3281c', '#ffffff', 7, 5); word(256, y0 + 178, '부숴 먹는 라면', 34, '#5a2413', rot=3)
for i in range(46):      # 부서진 면
    cx, cy = R.randint(40, 470), R.randint(y0 + 250, y0 + 338); a = R.random() * 3.14; L = R.randint(16, 38); pts = [(cx + math.cos(a) * L * t / 6 - math.sin(a) * 5 * (t % 2), cy + math.sin(a) * L * t / 6 + math.cos(a) * 5 * (t % 2)) for t in range(7)]; d.line(pts, fill='#9c6418', width=9, joint='curve'); d.line(pts, fill='#f3cc6a', width=6, joint='curve')
word(430, y0 + 58, '불고기맛', 30, '#ffffff', '#7c130c', 4, -6)
im.save(OUT, optimize=True); print(OUT)
