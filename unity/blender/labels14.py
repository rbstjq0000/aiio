# 집에서 쓰는 천이랑 라디오 눈금. Assets/Ui/jipb.png 2048x2048. python -X utf8 labels14.py
# 왼쪽 위 이불 겉(별이랑 로켓), 오른쪽 위 이불 속, 왼쪽 아래 커튼, 오른쪽 아래 라디오 눈금이랑 민무늬 흰 데
import os, math, random; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels.py'), encoding='utf-8').read().split('\nchalk(); papers2()')[0])
r = random.Random(9); C = 1024; im = new(2048, 2048, '#ffffff'); d = ImageDraw.Draw(im); TAU = math.tau
def word(xy, s, size, fill, a='mm', w=0): d.text(xy, s, font=font(size), fill=fill, anchor=a, stroke_width=w, stroke_fill=fill)
# 이불 겉
d.rectangle((0, 0, C, C), fill='#5a86c8')
for i in range(8):
    for j in range(8):
        x, y = i * 128 + 64, j * 128 + 64
        if (i + j) % 2: star(d, x, y, 34, ('#ffe07a', '#ffffff', '#ff9a8a')[(i * 3 + j) % 3])
        elif (i + j) % 4 == 0: d.rounded_rectangle((x - 16, y - 40, x + 16, y + 30), 16, fill='#f4f0e4'); d.polygon([(x - 16, y + 6), (x - 34, y + 38), (x - 16, y + 28)], fill='#e0523a'); d.polygon([(x + 16, y + 6), (x + 34, y + 38), (x + 16, y + 28)], fill='#e0523a'); d.ellipse((x - 9, y - 20, x + 9, y - 2), fill='#4a8ad8'); d.polygon([(x - 9, y + 32), (x + 9, y + 32), (x, y + 54)], fill='#ffb03a')
        else: d.ellipse((x - 26, y - 26, x + 26, y + 26), fill='#f0b858'); d.ellipse((x - 48, y - 9, x + 48, y + 9), outline='#fbe6b4', width=6)
for i in range(9): d.line((i * 128, 0, i * 128, C), fill='#4b76b6', width=4); d.line((0, i * 128, C, i * 128), fill='#4b76b6', width=4)      # 누빈 줄
# 이불 속. 크림색에 잔체크
d.rectangle((C, 0, 2 * C, C), fill='#efe6d2')
for i in range(32): d.rectangle((C + i * 32 + 12, 0, C + i * 32 + 15, C), fill='#dccbab'); d.rectangle((C, i * 32 + 12, 2 * C, i * 32 + 15), fill='#dccbab')
for i in range(9): d.line((C + i * 128, 0, C + i * 128, C), fill='#cbb893', width=4); d.line((C, i * 128, 2 * C, i * 128), fill='#cbb893', width=4)
# 커튼. 파랑에 구름
d.rectangle((0, C, C, 2 * C), fill='#4a7fc0')
for i in range(5):
    for j in range(6):
        x, y = i * 205 + 90 + (j % 2) * 100, C + j * 171 + 80
        for a, b, q in ((-40, 6, 26), (-12, -8, 34), (22, -2, 30), (44, 10, 20)):
            for w in (0, C, -C): d.ellipse((x + a - q, y + b - q, x + a + q, y + b + q), fill='#dfeaf6') if x + a + q < C else None
# 라디오 눈금 (1024, 1024, 1024x160)
d.rectangle((C, C, 2 * C, C + 160), fill='#f6eab6'); word((C + 50, C + 46), 'FM', 40, '#b02a1e', w=1)
for i in range(41): x = C + 110 + i * 21; d.line((x, C + 92, x, C + (150 if i % 4 == 0 else 128)), fill='#2a2620', width=4 if i % 4 == 0 else 2)
for i, n in enumerate(range(88, 109, 2)): word((C + 110 + i * 84, C + 48), str(n), 42, '#2a2620', w=1)
# 단추 그림 (1024, 1200, 128칸 여섯): 녹음, 재생, 되감기, 빨리감기, 정지, 일시정지
for i in range(6): d.rectangle((C + i * 128, 1200, C + i * 128 + 128, 1328), fill='#c23428' if i == 0 else '#ded9cb')
def T(k, pts, c='#2a2620'): d.polygon([(C + k * 128 + a, 1200 + b) for a, b in pts], fill=c)
d.ellipse((C + 38, 1238, C + 90, 1290), fill='#ffffff'); T(1, ((42, 34), (42, 94), (94, 64))); [T(2, ((a + 34, 38), (a + 34, 90), (a, 64))) for a in (28, 62)]; [T(3, ((a, 38), (a, 90), (a + 34, 64))) for a in (32, 66)]; T(4, ((40, 40), (88, 40), (88, 88), (40, 88))); T(5, ((38, 38), (56, 38), (56, 90), (38, 90))); T(5, ((72, 38), (90, 38), (90, 90), (72, 90)))
im.save('../Assets/Ui/jipb.png'); im.convert('RGB').resize((900, 900)).save(os.path.join(os.environ.get('PV', '.'), 'jipb.jpg'))
