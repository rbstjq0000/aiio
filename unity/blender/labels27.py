# 문방구 앞 새 상자에 붙인 값 종이. Assets/Resources/Dogam/값표.png 1024x768(512x250 여섯 칸). 사인펜으로 쓴 것이라 조금씩 삐뚤고 테이프로 붙임. python -X utf8 labels27.py
import os; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels10.py'), encoding='utf-8').read().split('\n# ── 간판 ──')[0])
from PIL import ImageFilter
im = new(1024, 768, '#ffffff'); INK = '#1a1420'; r.seed(11)
def tag(k, a, b, c, bg):
    t = Image.new('RGBA', (512, 250), bg); d = ImageDraw.Draw(t); d.rectangle((11, 10, 500, 238), outline=c, width=7); W(d, 256, 82, a, 88 if len(a) < 6 else 70, INK); W(d, 256, 178, b, 104, c, w=4, o='#ffffff')
    for x in (60, 452): d.rectangle((x - 34, 0, x + 34, 22), fill=(236, 226, 190))
    im.paste(t.convert('RGB'), (k % 2 * 512, k // 2 * 250))
tag(0, '요요', '1000원', '#1a4aa8', '#ffe86a'); tag(1, '딱딱이', '500원', '#d81a2a', '#ffd0dc'); tag(2, '물 게임기', '1000원', '#d81a2a', '#c8ecff')
tag(3, '걷는 병아리', '500원', '#c8641a', '#ffe86a'); tag(4, '중심 독수리', '300원', '#1a7a3a', '#ffd0dc')
im.convert('RGB').save(os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Resources', 'Dogam', '값표.png')); print('값표')
