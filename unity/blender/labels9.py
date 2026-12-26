# 오락기 화면에 찍히는 글자판. Assets/Ui/pan.png, pan.txt 로 나옴: python -X utf8 labels9.py
import os
from PIL import Image, ImageDraw, ImageFont
O = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Ui')
def font(s, b=1): return ImageFont.truetype('C:/Windows/Fonts/' + ('malgunbd.ttf' if b else 'malgun.ttf'), s)
W = Image.new('RGBA', (512, 512)); at = []; X = Y = 1; row = 0
def put(n, im):
    global X, Y, row
    if X + im.width + 1 > 512: X, Y, row = 1, Y + row + 1, 0
    W.paste(im, (X, Y)); at.append(f'{n} {X} {Y} {im.width} {im.height}'); X += im.width + 1; row = max(row, im.height)
def word(n, s, size=12, c=(255, 255, 255), line=None):
    f = font(size); m = Image.new('L', (400, 60)); ImageDraw.Draw(m).text((10, 6), s, font=f, fill=255); b = m.point(lambda v: 255 if v > 118 else 0); im = Image.new('RGBA', m.size)
    if line:
        for dx in (-1, 0, 1, 2):
            for dy in (-1, 0, 1, 2): im.paste(line + (255,), (dx, dy), b)
    top = Image.new('RGBA', m.size, c + (255,))
    if size > 16:
        d = ImageDraw.Draw(top); bb = b.getbbox(); [d.line((0, y, 400, y), fill=tuple(int(v + (255 - v) * max(0, 1 - (y - bb[1]) / (bb[3] - bb[1]) * 1.6)) for v in c) + (255,)) for y in range(bb[1], bb[3])]
    im.paste(top, (0, 0), b); put(n, im.crop(im.getbbox()))
def digit(ch):
    f = font(12); im = Image.new('L', (8, 11)); ImageDraw.Draw(im).text((0 if ch != '1' else 1, -3), ch, font=f, fill=255); b = im.point(lambda v: 255 if v > 118 else 0); q = Image.new('RGBA', (8, 11)); q.paste((255, 255, 255, 255), (0, 0), b); put(ch, q)
[digit(c) for c in '0123456789']
for n, s, c, l in (('t0', '별똥대 2', (255, 210, 60), (190, 30, 40)), ('t1', '무쇠주먹 98', (255, 120, 60), (70, 10, 10)), ('t2', '통통방울', (255, 120, 180), (40, 60, 140)), ('t3', '번개질주', (255, 236, 70), (10, 90, 60)), ('t4', '풍덩', (90, 200, 255), (20, 60, 150))): word(n, s, 34, c, l)
for n, s in (('coin', '100원을 넣어 주세요'), ('best', '최고'), ('score', '점수'), ('over', '끝'), ('rec', '신기록'), ('stage', '판'), ('fight', '시작!'), ('win', '이겼다'), ('lose', '졌다'), ('draw', '비겼다'), ('ko', '쓰러짐'), ('hit', '연타'), ('me', '나'), ('deok', '덕배'), ('hyun', '현우'), ('com', '컴'), ('time', '시간'), ('km', '킬로'), ('rank', '위'), ('go', '출발!'), ('more', '시간 추가'), ('wave', '번째'), ('boss', '큰 놈이다'), ('near', '아슬아슬'), ('drop', '와르르'), ('wait', '3초 뒤에 시작'), ('left', '남음'), ('r1', '1회전'), ('r2', '2회전'), ('r3', '마지막 판'), ('trap', '갇힘'), ('free', '탈출!'), ('fire', '불주먹!')): word(n, s, 24 if n in ('fight', 'win', 'lose', 'draw', 'ko', 'go', 'over', 'r1', 'r2', 'r3', 'fire') else 12, (255, 226, 90) if n in ('fight', 'win', 'go', 'hit', 'rec', 'near', 'drop', 'more', 'free', 'r1', 'r2', 'r3', 'fire') else (255, 255, 255), (60, 16, 30) if n in ('fight', 'win', 'lose', 'draw', 'ko', 'go', 'over', 'r1', 'r2', 'r3', 'hit', 'near', 'drop', 'more', 'fire', 'free') else None)
W.save(os.path.join(O, 'pan.png')); open(os.path.join(O, 'pan.txt'), 'w', encoding='utf-8', newline='\n').write('\n'.join(at)); print(len(at), Y + row)
