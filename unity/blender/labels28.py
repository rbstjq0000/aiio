# 피시방 게임 대기실 글자판. 별명이나 방 제목처럼 그때그때 바뀌는 글을 화면에 찍으려고 자주 쓰는 한글을 다 구워 둠: python -X utf8 labels28.py
# 나눔고딕(OFL). Assets/Resources/Orak/geulja.bytes(png, 한 칸 12x14, 한 줄 64자), geulja.txt(첫 줄 글자, 둘째 줄 너비를 36진수로)
import os
from PIL import Image, ImageDraw, ImageFont
O = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Resources', 'Orak'); os.makedirs(O, exist_ok=True)
F = ImageFont.truetype('C:/Windows/Fonts/NanumGothic.ttf', 12); CW, CH, N = 12, 14, 64
han = [ch for ch in (chr(c) for c in range(0xAC00, 0xD7A4)) if (lambda b: b is not None)(None if not ch.encode('euc-kr', 'ignore') else 1)]
jamo = [chr(c) for c in range(0x3131, 0x3164)]; asc = [chr(c) for c in range(0x20, 0x7F)]; cs = asc + list('·…♥★♪') + jamo + han
def w36(n): return '0123456789abcdefghijklmnopqrstuvwxyz'[n]
im = Image.new('L', (CW * N, CH * ((len(cs) + N - 1) // N)), 0); ws = ''
for i, ch in enumerate(cs):
    q = Image.new('L', (24, 24), 0); d = ImageDraw.Draw(q); d.text((4, 2), ch, font=F, fill=255); d.text((4.45, 2), ch, font=F, fill=150)      # 살짝 겹쳐 찍어서 굵게
    q2 = Image.new('L', (24, 24), 0); ImageDraw.Draw(q2).text((4, 2), ch, font=F, fill=255); q = Image.composite(q, q2, q); q = q.point(lambda v: 0 if v < 40 else min(255, int(v * 1.25)))
    im.paste(q.crop((4, 4, 4 + CW, 4 + CH)), (i % N * CW, i // N * CH)); ws += w36(min(12, max(3, round(F.getlength(ch) + .3))))
import io; b = io.BytesIO(); im.save(b, 'PNG', optimize=True); open(os.path.join(O, 'geulja.bytes'), 'wb').write(b.getvalue()); open(os.path.join(O, 'geulja.txt'), 'w', encoding='utf8', newline='\n').write(''.join(cs) + '\n' + ws + '\n'); print(len(cs), im.size, len(b.getvalue()))
