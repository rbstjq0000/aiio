# 아파트 단지에 붙는 글씨랑 종이: python -X utf8 labels6.py. 이름이랑 전화번호는 전부 지은 것
import os, math, random; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels.py'), encoding='utf-8').read().split('\nchalk(); papers2()')[0])
def word(d, xy, s, size, fill, w=0, line=None, a='mm'): d.text(xy, s, font=font(size), fill=fill, anchor=a, stroke_width=w, stroke_fill=line or fill)
# danji.png 4x4칸. 한 칸 512x512
im = new(2048, 2048, '#ffffff'); d = ImageDraw.Draw(im); C = 512
def cell(k, bg): x, y = k % 4 * C, k // 4 * C; d.rectangle((x, y, x + C, y + C), fill=bg); return x, y
# 0~2 번호판. 두 줄, 초록 바탕에 흰 글씨. 칸 가운데 512x256만 씀
for k, (a, b) in enumerate((('경기 31', '나 2847'), ('경기 34', '거 5106'), ('경기 80', '아 3392'))):
    x, y = cell(k, '#1f6a3e'); d.rounded_rectangle((x + 8, y + 136, x + C - 8, y + 376), 20, outline='#e8efe6', width=5); word(d, (x + 256, y + 184), a, 64, '#eef4ec', 1); word(d, (x + 256, y + 296), b, 124, '#eef4ec', 2)
# 3 헌 옷
x, y = cell(3, '#2c7a4c'); word(d, (x + 256, y + 110), '헌 옷', 150, '#f4f2e4', 3); word(d, (x + 256, y + 250), '모으는 함', 92, '#f4f2e4', 2); word(d, (x + 256, y + 380), '이불, 베개는 안 됨', 46, '#f0d860', 1); word(d, (x + 256, y + 450), '부녀회', 44, '#f4f2e4', 1)
# 4 경비실, 5 관리사무소 알림판 머리
x, y = cell(4, '#24508a'); word(d, (x + 256, y + 256), '경비실', 170, '#ffffff', 3)
x, y = cell(5, '#2a6a4a'); word(d, (x + 256, y + 256), '알리는 말씀', 96, '#ffffff', 2)
# 6 종이: 물 끊김
x, y = cell(6, '#fbf8ee'); word(d, (x + 256, y + 70), '단수 안내', 84, '#c8281e', 2); [word(d, (x + 40, y + 160 + i * 58), s, 38, '#24222a', 0, None, 'lm') for i, s in enumerate(('물탱크 청소를 합니다.', '4월 18일 (목)', '오전 9시 ~ 오후 4시', '물 미리 받아 두세요.', '관리사무소'))]
# 7 종이: 알뜰장
x, y = cell(7, '#ffe98a'); word(d, (x + 256, y + 100), '알뜰장', 150, '#c8281e', 4); word(d, (x + 256, y + 230), '매주 목요일', 74, '#24407a', 2); [word(d, (x + 256, y + 320 + i * 60), s, 44, '#24222a', 1) for i, s in enumerate(('과일 생선 뻥튀기', '103동 앞 주차장', '차 빼 주세요'))]
# 8 종이: 강아지, 9 종이: 피아노
x, y = cell(8, '#fdfdf8'); word(d, (x + 256, y + 60), '강아지를 찾습니다', 56, '#24222a', 1); d.ellipse((x + 166, y + 110, x + 346, y + 290), fill='#e8d8bc', outline='#5a4632', width=6); [d.ellipse((x + 256 + s * 100 - 34, y + 120, x + 256 + s * 100 + 34, y + 230), fill='#b08a5c', outline='#5a4632', width=5) for s in (-1, 1)]; [d.ellipse((x + 256 + s * 38 - 9, y + 180, x + 256 + s * 38 + 9, y + 198), fill='#1c1a1a') for s in (-1, 1)]; d.ellipse((x + 240, y + 216, x + 272, y + 238), fill='#1c1a1a')
[word(d, (x + 256, y + 340 + i * 56), s, 40, '#24222a') for i, s in enumerate(('이름은 복실이', '빨간 목줄', '555-0174'))]
x, y = cell(9, '#f4e4ee'); word(d, (x + 256, y + 90), '피아노', 130, '#6a2a6a', 3); [word(d, (x + 256, y + 220 + i * 66), s, 48, '#3a2440', 1) for i, s in enumerate(('바이엘부터 체르니', '104동 302호', '형제는 깎아 드림', '555-0119'))]
# 10 배달집 전단, 11 중국집
x, y = cell(10, '#e8382a'); word(d, (x + 256, y + 110), '또와 통닭', 104, '#ffe860', 5, '#6a120c'); d.ellipse((x + 130, y + 190, x + 382, y + 380), fill='#c87a2c', outline='#5a2a10', width=8); [d.ellipse((x + 170 + i * 62, y + 220 + i % 2 * 50, x + 220 + i * 62, y + 270 + i % 2 * 50), fill='#e0a04a') for i in range(3)]; word(d, (x + 256, y + 440), '555-0192', 84, '#ffffff', 2)
x, y = cell(11, '#fff2c8'); d.rectangle((x, y, x + C, y + 130), fill='#b81e1e'); word(d, (x + 256, y + 66), '만리향', 96, '#ffe060', 2); [word(d, (x + 60, y + 190 + i * 58), s, 42, '#3a1c14', 0, None, 'lm') or word(d, (x + 452, y + 190 + i * 58), p, 42, '#b81e1e', 0, None, 'rm') for i, (s, p) in enumerate((('짜장면', '2500'), ('짬뽕', '3000'), ('볶음밥', '3500'), ('탕수육', '9000')))]; word(d, (x + 256, y + 454), '555-0148', 72, '#b81e1e', 2)
# 12 우편함 칸 둘레, 13 동 앞 팻말, 14 분리수거 자루 글씨, 15 잔디
x, y = cell(12, '#c9ccc8')
for r in range(5):
    for c in range(2): X, Y = x + c * 256, y + r * 102; d.rectangle((X + 8, Y + 8, X + 248, Y + 94), fill='#b4b8b4', outline='#6f746f', width=4); d.rectangle((X + 30, Y + 22, X + 226, Y + 38), fill='#2c2e2c'); word(d, (X + 128, Y + 66), f'{5 - r}0{c + 1}', 36, '#24407a', 1)
x, y = cell(13, '#f6f3e8'); d.rectangle((x + 10, y + 138, x + C - 10, y + 374), outline='#24508a', width=10); word(d, (x + 256, y + 214), '103동', 110, '#24508a', 3); word(d, (x + 256, y + 318), '1 · 2호', 72, '#24222a', 2)
x, y = cell(14, '#f3efe2'); [word(d, (x + 128 + i % 2 * 256, y + 128 + i // 2 * 256), s, 110, '#1c4a8a', 4) for i, s in enumerate(('캔', '병', '종이', '비닐'))]
x, y = cell(15, '#f0f0e6'); word(d, (x + 256, y + 190), '잔디밭에', 100, '#c8281e', 2); word(d, (x + 256, y + 320), '들어가지 마시오', 62, '#24222a', 1); save(im, 'danji.png')
# 현수막
b = new(2400, 300, '#f8f6ee'); e = ImageDraw.Draw(b); e.rectangle((0, 0, 2400, 26), fill='#2a7a4a'); e.rectangle((0, 274, 2400, 300), fill='#2a7a4a'); word(e, (760, 150), '알뜰장', 190, '#c8281e', 6); word(e, (1700, 110), '매주 목요일 103동 앞', 92, '#24407a', 3); word(e, (1700, 210), '과일 · 생선 · 떡 · 뻥튀기', 72, '#24222a', 2); save(b, 'danji_flag.png')
