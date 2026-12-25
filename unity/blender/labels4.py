# 종이비행기 접은 종이 셋(공책, 받아쓰기 시험지, 전단지): python -X utf8 labels4.py. 글은 전부 지어낸 것
import os; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels.py'), encoding='utf-8').read().split('\nchalk(); papers2()')[0])
def word(d, xy, s, size, fill, w=0): d.text(xy, s, font=font(size), fill=fill, anchor='lm', stroke_width=w, stroke_fill=fill)
W, H = 768, 1024; im = new(W * 3, H, '#ffffff'); d = ImageDraw.Draw(im)
d.rectangle((0, 0, W, H), fill='#f7f4e8'); [d.line((0, y, W, y), fill='#a9c4de', width=3) for y in range(70, H, 62)]; [d.line((x, 0, x, H), fill='#e3a3a0', width=3) for x in (96, 104)]
for i, s in enumerate(('6월 5일 수요일 맑음', '오늘은 덕배랑 놀았다.', '딱지를 다섯 장 잃었다.', '내일은 꼭 따야지.', '숙제는 아직 안 했다.', '저녁은 카레였다.', '당근은 골라냈다.', '참 재미있었다.')): word(d, (128, 112 + i * 124), s, 46, '#4a4a55')
x0 = W; d.rectangle((x0, 0, x0 + W, H), fill='#f3efe2'); d.rectangle((x0 + 40, 40, x0 + W - 40, 150), outline='#33333a', width=5); word(d, (x0 + 80, 96), '받아쓰기', 62, '#2a2a30', 1); word(d, (x0 + 420, 96), '4학년 3반', 42, '#2a2a30')
for i, (s, ok) in enumerate((('1. 안녕히 계세요', 1), ('2. 떡볶이', 0), ('3. 설거지', 0), ('4. 며칠 뒤에', 0), ('5. 왠지 배고프다', 1), ('6. 깨끗이 닦다', 0), ('7. 텃밭', 1), ('8. 오랜만에', 0))):
    y = 230 + i * 92; word(d, (x0 + 110, y), s, 50, '#44444e'); d.line((x0 + 100, y + 38, x0 + W - 90, y + 38), fill='#c9c4b4', width=2)
    if ok: d.ellipse((x0 + 60, y - 42, x0 + 150, y + 42), outline='#d8322a', width=7)
    else: d.line((x0 + 70, y + 40, x0 + 140, y - 44), fill='#d8322a', width=8)
word(d, (x0 + 500, 250), '40', 150, '#d8322a', 4); d.line((x0 + 490, 340, x0 + 690, 330), fill='#d8322a', width=8); d.line((x0 + 495, 358, x0 + 680, 350), fill='#d8322a', width=6)
x0 = W * 2; d.rectangle((x0, 0, x0 + W, H), fill='#f6d548'); d.rectangle((x0, 0, x0 + W, 190), fill='#d5382c'); word(d, (x0 + 90, 100), '새로 문 열었습니다', 72, '#fff6da', 2)
for i, (a, b) in enumerate((('돈까스', '3,000'), ('냉면', '2,500'), ('김밥', '1,000'), ('라면', '1,500'), ('떡볶이', '500'))): y = 290 + i * 120; d.rounded_rectangle((x0 + 60, y - 50, x0 + W - 60, y + 50), 20, fill='#fff8e2'); word(d, (x0 + 100, y), a, 62, '#2c2a28', 1); word(d, (x0 + 460, y), b + '원', 58, '#d5382c', 1)
word(d, (x0 + 120, 930), '배달 됩니다', 80, '#22407c', 3); save(im, 'bihaeng.png')
