# 우리 집 벽이랑 책상에 붙는 그림: python -X utf8 labels7.py. 사진이랑 그림은 전부 새로 그린 것. 2002년 4월 달력은 월요일이 1일
import os, math, random; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels.py'), encoding='utf-8').read().split('\nchalk(); papers2()')[0])
def word(d, xy, s, size, fill, w=0, line=None, a='mm'): d.text(xy, s, font=font(size), fill=fill, anchor=a, stroke_width=w, stroke_fill=line or fill)
r = random.Random(4); C = 512; im = new(2048, 2048, '#ffffff'); d = ImageDraw.Draw(im)
def cell(k, bg): x, y = k % 4 * C, k // 4 * C; d.rectangle((x, y, x + C, y + C), fill=bg); return x, y
def E(x, y, rx, ry, c, o=None, w=0): d.ellipse((x - rx, y - ry, x + rx, y + ry), fill=c, outline=o, width=w)
# 0 가족사진. 사진관 파란 배경
x, y = cell(0, '#7d93ab'); [E(x + r.randrange(C), y + r.randrange(300), 60, 46, '#8a9fb5') for _ in range(14)]
def man(cx, cy, k, cloth, hair, long=False, sk='#eec09c'):
    X, Y = x + cx, y + cy; d.rounded_rectangle((X - 78 * k, Y + 62 * k, X + 78 * k, y + C), int(40 * k), fill=cloth); d.rectangle((X - 16 * k, Y + 40 * k, X + 16 * k, Y + 74 * k), fill='#dba986')
    if long: d.rounded_rectangle((X - 60 * k, Y - 50 * k, X + 60 * k, Y + 66 * k), int(40 * k), fill=hair)
    E(X, Y, 48 * k, 56 * k, sk); d.pieslice((X - 54 * k, Y - 66 * k, X + 54 * k, Y + 40 * k), 180, 360, fill=hair); d.rectangle((X - 50 * k, Y - 16 * k, X + 50 * k, Y - 8 * k), fill=hair); [E(X + s * 19 * k, Y + 6 * k, 4.5 * k, 5 * k, '#2a1c18') for s in (-1, 1)]; d.arc((X - 15 * k, Y + 14 * k, X + 15 * k, Y + 36 * k), 20, 160, fill='#a04a3c', width=max(2, int(4 * k)))
man(340, 170, 1.12, '#3a4252', '#1e1a1a'); man(172, 190, 1.05, '#b24a62', '#33211c', True); man(120, 330, .86, '#e6dcc0', '#241a18', True); man(300, 350, .84, '#3d62a0', '#201818')
# 1 달력 4월
x, y = cell(1, '#fbfaf4'); d.rectangle((x, y, x + C, y + 96), fill='#2a7a5a'); word(d, (x + 96, y + 48), '4', 92, '#ffffff', 3); word(d, (x + 330, y + 48), '2002  은하새마을금고'.replace('새마을금고', '신용금고'), 34, '#ffffff', 1)
for i, s in enumerate('일월화수목금토'): word(d, (x + 44 + i * 71, y + 124), s, 30, ('#c8281e' if i == 0 else '#24407a' if i == 6 else '#333'))
for n in range(1, 31): i = n; word(d, (x + 44 + i % 7 * 71, y + 172 + i // 7 * 66), str(n), 40, '#c8281e' if i % 7 == 0 or n == 5 else '#24407a' if i % 7 == 6 else '#222222', 1)
for n, s in ((5, '식목일'), (18, '단수'), (23, '소풍')): word(d, (x + 44 + n % 7 * 71, y + 204 + n // 7 * 66), s, 18, '#c8281e')
d.ellipse((x + 44 + 2 * 71 - 32, y + 172 + 3 * 66 - 28, x + 44 + 2 * 71 + 32, y + 172 + 3 * 66 + 44), outline='#d02a2a', width=4)
# 2 급식표
x, y = cell(2, '#fff6d8'); word(d, (x + 256, y + 44), '4월 급식', 56, '#c85a1e', 2)
for i, (a, b) in enumerate((('월', '보리밥 미역국 제육볶음'), ('화', '카레라이스 요구르트'), ('수', '쌀밥 된장국 동그랑땡'), ('목', '비빔밥 계란국 사과'), ('금', '자장밥 단무지 만두'))): d.rectangle((x + 20, y + 90 + i * 82, x + 492, y + 166 + i * 82), outline='#c8a060', width=3); word(d, (x + 60, y + 128 + i * 82), a, 40, '#24407a', 1); word(d, (x + 100, y + 128 + i * 82), b, 32, '#33261c', 0, None, 'lm')
# 3 크레파스 공룡, 4 크레파스 가족
def wax(pts, c, w):
    for _ in range(3): d.line([(a + r.uniform(-3, 3), b + r.uniform(-3, 3)) for a, b in pts], fill=c, width=w, joint='curve')
x, y = cell(3, '#f8f6ee'); wax([(x + 60, y + 440), (x + 450, y + 440)], '#4a9a3a', 18); wax([(x + 90, y + 400), (x + 150, y + 300), (x + 260, y + 250), (x + 330, y + 170), (x + 420, y + 130), (x + 450, y + 170), (x + 370, y + 220), (x + 350, y + 330), (x + 330, y + 420)], '#2a7ac0', 22); wax([(x + 220, y + 330), (x + 210, y + 420)], '#2a7ac0', 22); [wax([(x + 160 + i * 44, y + 290 - i * 22), (x + 176 + i * 44, y + 250 - i * 22), (x + 196 + i * 44, y + 276 - i * 22)], '#e0602a', 9) for i in range(4)]; E(x + 420, y + 156, 7, 7, '#1a1a1a'); wax([(x + 456, y + 178), (x + 500, y + 200)], '#e83a1e', 12); word(d, (x + 130, y + 70), '티라노', 60, '#d03a6a', 1)
x, y = cell(4, '#fbf8f0'); E(x + 430, y + 80, 44, 44, '#f0a020'); wax([(x + 20, y + 430), (x + 490, y + 430)], '#4a9a3a', 20)
for cx, h, c in ((90, 230, '#3a4a7a'), (200, 210, '#d04a7a'), (310, 160, '#e0a030'), (410, 130, '#2a8ac0')): E(x + cx, y + 410 - h, 36, 36, '#f4cfae', '#5a3a2a', 5); wax([(x + cx, y + 446 - h), (x + cx, y + 380)], c, 40); [wax([(x + cx + s * 10, y + 380), (x + cx + s * 16, y + 426)], '#4a3a30', 9) for s in (-1, 1)]; [E(x + cx + s * 12, y + 404 - h, 4, 4, '#1a1a1a') for s in (-1, 1)]; d.arc((x + cx - 14, y + 404 - h, x + cx + 14, y + 426 - h), 20, 160, fill='#b03a2a', width=4)
# 5 상장
x, y = cell(5, '#fffdf2'); d.rectangle((x + 14, y + 14, x + 498, y + 498), outline='#c8a03a', width=12); d.rectangle((x + 32, y + 32, x + 480, y + 480), outline='#c8a03a', width=3); word(d, (x + 256, y + 100), '상  장', 84, '#24222a', 2); [word(d, (x + 256, y + 196 + i * 52), s, 34, '#24222a') for i, s in enumerate(('줄넘기 부문 3등', '4학년 2반', '위 어린이는 줄넘기를', '잘하였으므로 상을 줌', '은하초등학교장'))]; d.rectangle((x + 400, y + 384, x + 450, y + 434), outline='#c8281e', width=6)
# 6 이불 무늬(별이랑 로켓), 13 식탁보 꽃
x, y = cell(6, '#5a86c8'); [star(d, x + (i % 4) * 128 + 40 + (i // 4 % 2) * 64, y + (i // 4) * 100 + 40, 26, ('#ffe07a', '#ffffff', '#ff9a8a')[i % 3]) for i in range(20)]; [d.rounded_rectangle((x + 90 + i % 3 * 170, y + 70 + i // 3 * 210, x + 116 + i % 3 * 170, y + 130 + i // 3 * 210), 12, fill='#f4f0e4') or d.polygon([(x + 84 + i % 3 * 170, y + 130 + i // 3 * 210), (x + 122 + i % 3 * 170, y + 130 + i // 3 * 210), (x + 103 + i % 3 * 170, y + 160 + i // 3 * 210)], fill='#ff8a3a') for i in range(6)]
# 7 책등: 교과서랑 만화책, 공책
x, y = cell(7, '#2a2420'); q = x + 6
for s, c, w in (('국어 4-1', '#e8c23a', 40), ('수학 4-1', '#3a8ac8', 40), ('사회', '#d0603a', 38), ('과학', '#4aa05a', 42), ('실험 관찰', '#7ab84a', 30), ('도덕', '#c85a8a', 28), ('음악', '#8a6ac0', 34), ('국어사전', '#a02a2a', 66), ('공룡 백과', '#2a6a5a', 60), ('일기장', '#e8e0c8', 26), ('수수께끼 500', '#f0903a', 44)):
    d.rectangle((q, y + r.randrange(0, 60), q + w - 3, y + C), fill=c); t = Image.new('RGBA', (400, w), (0, 0, 0, 0)); ImageDraw.Draw(t).text((10, w / 2), s, font=font(min(32, w - 6)), fill='#ffffff' if s not in ('일기장', '국어 4-1') else '#2a2420', anchor='lm', stroke_width=1); t = t.rotate(-90, expand=True); im.paste(t, (q, y + 90), t); q += w
# 8 비디오 앞판, 9 띠부 스티커
x, y = cell(8, '#23242a'); d.rectangle((x + 20, y + 180, x + 492, y + 332), fill='#2e3038'); d.rectangle((x + 50, y + 210, x + 270, y + 262), fill='#15161a'); d.rectangle((x + 300, y + 206, x + 470, y + 270), fill='#0c1a14'); word(d, (x + 385, y + 238), '12:00', 52, '#5affb0', 1); [E(x + 320 + i * 40, y + 304, 12, 8, '#8a8d96') for i in range(4)]
x, y = cell(9, '#f6f2e6')
for i in range(12): cx, cy = x + 80 + i % 4 * 118, y + 90 + i // 4 * 160; c = ('#e84a5a', '#4aa0e8', '#f0b030', '#6ac05a', '#b070d8')[i % 5]; E(cx, cy, 46, 46, '#ffffff'); E(cx, cy, 38, 38, c); [E(cx + s * 13, cy - 6, 5, 8, '#1a1a1a') for s in (-1, 1)]; d.arc((cx - 14, cy, cx + 14, cy + 20), 10, 170, fill='#1a1a1a', width=4); [E(cx + s * 24, cy - 40, 10, 14, c) for s in (-1, 1)] if i % 2 else star(d, cx, cy - 46, 14, c)
# 10 시간표, 11 우주 그림, 12 신문
x, y = cell(10, '#eaf4fb'); word(d, (x + 256, y + 46), '4학년 2반 시간표', 44, '#24407a', 1); T = ('국수사과음', '수국체국실', '국과수도미', '사국수체미', '국수영음특')
for i, s in enumerate('월화수목금'): word(d, (x + 90 + i * 88, y + 110), s, 36, '#24407a', 1); [d.rectangle((x + 48 + i * 88, y + 140 + j * 70, x + 134 + i * 88, y + 208 + j * 70), fill='#ffffff', outline='#8ab0d0', width=2) or word(d, (x + 91 + i * 88, y + 174 + j * 70), T[i][j], 40, '#333333') for j in range(5)]
x, y = cell(11, '#101a3c'); [E(x + r.randrange(C), y + r.randrange(C), 2, 2, '#ffffff') for _ in range(120)]; E(x + 150, y + 340, 96, 96, '#d89a4a'); d.ellipse((x + 0, y + 316, x + 300, y + 368), outline='#f0d8a0', width=10); E(x + 380, y + 150, 58, 58, '#4a8ad8'); E(x + 366, y + 140, 22, 14, '#5ab06a'); E(x + 400, y + 330, 26, 26, '#c85a3a'); word(d, (x + 256, y + 470), '우주는 넓다', 44, '#ffe07a', 1)
x, y = cell(12, '#d9d4c4'); word(d, (x + 170, y + 40), '은하일보', 52, '#24222a', 2); d.line((x + 10, y + 76, x + 500, y + 76), fill='#24222a', width=4); word(d, (x + 256, y + 116), '벚꽃 이번 주말 절정', 46, '#24222a', 2); d.rectangle((x + 20, y + 156, x + 250, y + 330), fill='#8a8780'); [d.line((x + a, y + b, x + a + r.randrange(170, 222), y + b), fill='#6a665c', width=4) for a in (268,) for b in range(164, 500, 14)]; [d.line((x + 20, y + b, x + 20 + r.randrange(170, 230), y + b), fill='#6a665c', width=4) for b in range(346, 500, 14)]
x, y = cell(13, '#f4efe0'); [d.line((x + i * 64, y, x + i * 64, y + C), fill='#e4d6b8', width=10) or d.line((x, y + i * 64, x + C, y + i * 64), fill='#e4d6b8', width=10) for i in range(9)]
for i in range(16): cx, cy = x + 64 + i % 4 * 128, y + 64 + i // 4 * 128; [E(cx + math.cos(a) * 18, cy + math.sin(a) * 18, 13, 13, ('#d8607a', '#e89a4a')[(i + i // 4) % 2]) for a in [k * TAU / 5 for k in range(5)]] if 'TAU' in globals() else [E(cx + math.cos(k * 1.2566) * 18, cy + math.sin(k * 1.2566) * 18, 13, 13, ('#d8607a', '#e89a4a')[(i + i // 4) % 2]) for k in range(5)]; E(cx, cy, 10, 10, '#f8e08a')
# 14 시계 판, 15 알파벳
x, y = cell(14, '#fbfaf2'); [word(d, (x + 256 + math.sin(n * math.pi / 6) * 196, y + 256 - math.cos(n * math.pi / 6) * 196), str(n), 66, '#24222a', 2) for n in range(1, 13)]; d.line((x + 256, y + 256, x + 256 + 120, y + 256 + 30), fill='#1a1a1a', width=18); d.line((x + 256, y + 256, x + 256 + 20, y + 256 - 176), fill='#1a1a1a', width=11); E(x + 256, y + 256, 14, 14, '#c8281e')
x, y = cell(15, '#fff8dc'); word(d, (x + 256, y + 44), 'ABC', 56, '#c8281e', 3)
for i in range(26): X, Y = x + 50 + i % 6 * 82, y + 120 + i // 6 * 82; d.rounded_rectangle((X - 36, Y - 36, X + 36, Y + 36), 10, fill=('#f0a0a8', '#a0c8f0', '#b8e0a0', '#f8d880')[i % 4]); word(d, (X, Y), chr(65 + i), 48, '#2a2420', 1)
save(im, 'jip.png')
