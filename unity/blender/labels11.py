# 추억 물건에 붙는 그림. chu.png 4x4 칸(512씩). 이름은 전부 지어낸 것. python -X utf8 labels11.py
import os; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels10.py'), encoding='utf-8').read().split('\n# ── 간판 ──')[0])
im = new(2048, 2048, '#ffffff'); d = ImageDraw.Draw(im); C = 512
HF = next(p for p in ('C:/Windows/Fonts/NanumPen.ttf', 'C:/Windows/Fonts/malgun.ttf') if os.path.exists(p))
def H(x, y, s, z, c, a='mm'): d.text((x, y), s, font=ImageFont.truetype(HF, int(z)), fill=c, anchor=a, stroke_width=1, stroke_fill=c)
def at(k): return k % 4 * C, k // 4 * C
def bx(k, c): x, y = at(k); d.rectangle((x, y, x + C, y + C), fill=c); return x, y
# 0 카세트테이프 딱지. 손으로 적음
x, y = bx(0, '#f4efe0'); d.rectangle((x, y, x + C, y + 96), fill='#d8486a'); W(d, x + 60, y + 48, 'A', 72, '#ffffff'); W(d, x + 390, y + 48, '60분', 48, '#ffffff'); [d.line((x + 30, y + q, x + 482, y + q), fill='#b8b0a0', width=3) for q in (190, 270)]; H(x + 250, y + 156, '누나 꺼', 78, '#22347a'); H(x + 256, y + 236, '건들면 죽음', 66, '#22347a'); d.rectangle((x, y + 300, x + C, y + C), fill='#e88aa0'); H(x + 256, y + 420, '라디오 녹음', 60, '#ffffff')
# 1 게임팩
x, y = bx(1, '#1a2a7a'); grad(im, x, y, C, C, '#0a1040', '#6a2a9a'); [d.point((x + r.randrange(C), y + r.randrange(C)), fill='#ffffff') for _ in range(240)]; W(d, x + 256, y + 90, '최신 합본', 84, '#ffe14a', w=5, o='#c81a1a'); W(d, x + 256, y + 236, '99', 210, '#ffffff', w=9, o='#e8481a'); W(d, x + 410, y + 300, '가지', 60, '#ffe14a', w=4, o='#14100e'); d.polygon([(x + 70, y + 420), (x + 190, y + 350), (x + 220, y + 410), (x + 190, y + 450)], fill='#e8e8ee'); d.polygon([(x + 220, y + 372), (x + 300, y + 410), (x + 220, y + 440)], fill='#ff8a2a'); el(d, x + 390, y + 420, 58, 58, '#ffb83a'); el(d, x + 372, y + 406, 8, 13, '#14100e'); el(d, x + 408, y + 406, 8, 13, '#14100e'); d.arc((x + 362, y + 404, x + 418, y + 450), 10, 170, fill='#14100e', width=6)
# 2 우유곽 앞, 3 옆
x, y = bx(2, '#f8f8f4'); d.rectangle((x, y + 330, x + C, y + C), fill='#2a7ad0'); [el(d, x + 40 + i * 72, y + 334, 44, 26, '#f8f8f4') for i in range(7)]; W(d, x + 256, y + 96, '은하우유', 104, '#1a5ab8'); el(d, x + 256, y + 232, 92, 74, '#ffffff', '#22242a', 5); el(d, x + 214, y + 212, 30, 34, '#22242a'); el(d, x + 296, y + 212, 9, 12, '#22242a'); el(d, x + 214, y + 212, 9, 12, '#ffffff'); el(d, x + 256, y + 264, 50, 28, '#f4b0b8'); [el(d, x + 256 + s * 20, y + 262, 6, 8, '#8a4a54') for s in (-1, 1)]; [d.polygon([(x + 256 + s * 86, y + 196), (x + 256 + s * 134, y + 176), (x + 256 + s * 92, y + 226)], fill='#22242a') for s in (-1, 1)]; W(d, x + 256, y + 440, '학교 급식용  200ml', 50, '#ffffff')
x, y = bx(3, '#f8f8f4'); d.rectangle((x, y + 330, x + C, y + C), fill='#2a7ad0'); [W(d, x + 256, y + 60 + i * 52, t, 34, '#33507a') for i, t in enumerate(('이쪽을 벌리세요', '원유 100%', '먹기 전에 흔들지', '않아도 됩니다', '날짜는 위에'))]; W(d, x + 256, y + 430, '키가 쑥쑥', 72, '#ffffff')
# 4,5 컵라면 두르는 그림
grad(im, 0, 512, 1024, 512, '#e82a14', '#a80c0c'); [W(d, 256 + i * 512, 690, '얼큰탕면', 104, '#ffffff', w=6, o='#3a0a04') for i in (0, 1)]; [W(d, 256 + i * 512, 830, '큰사발', 84, '#ffe14a', w=4, o='#3a0a04') for i in (0, 1)]; d.rectangle((0, 916, 1024, 1024), fill='#14100e'); [W(d, 256 + i * 512, 970, '뜨거운 물 3분', 58, '#ffffff') for i in (0, 1)]
# 6 비눗방울 통, 7 콩알탄 상자
x, y = bx(6, '#3ab8e8'); [el(d, x + r.randrange(40, 470), y + r.randrange(40, 470), q, q, '#7ad4f4', '#e8fbff', 4) for q in (60, 44, 70, 36, 28, 52, 40)]; W(d, x + 256, y + 190, '비눗', 170, '#ffffff', w=9, o='#e84a8a'); W(d, x + 256, y + 350, '방울', 170, '#ffe14a', w=9, o='#e84a8a')
x, y = bx(7, '#ffd21a'); star(d, x + 256, y + 256, 240, '#e8281a', 12, .72); W(d, x + 256, y + 226, '콩알탄', 142, '#ffffff', w=8, o='#1a1a1a'); W(d, x + 256, y + 350, '50개', 74, '#ffe14a', w=5, o='#1a1a1a'); W(d, x + 256, y + 470, '사람한테 던지지 마시오', 38, '#1a1a1a')
# 8 버터쿠키 깡통 뚜껑, 9 옆
x, y = bx(8, '#123a8a'); el(d, x + 256, y + 256, 250, 250, '#1a4aa8', '#e8c86a', 10); el(d, x + 256, y + 256, 212, 212, '#123a8a', '#e8c86a', 4)
for i, (a, b) in enumerate(((150, 190), (256, 150), (362, 190), (170, 330), (342, 330))): el(d, x + a, y + b, 52, 52, '#d89a4a', '#a8682a', 5); (el(d, x + a, y + b, 17, 17, '#123a8a') if i % 2 else [el(d, x + a + math.cos(t * 1.2566) * 28, y + b + math.sin(t * 1.2566) * 28, 9, 9, '#f8e8c0') for t in range(5)])
W(d, x + 256, y + 262, '버터쿠키', 84, '#fff2c8', w=6, o='#0a1c4a'); W(d, x + 256, y + 416, '선물용 454g', 36, '#e8c86a')
x, y = bx(9, '#123a8a'); d.rectangle((x, y + 20, x + C, y + 60), fill='#e8c86a'); d.rectangle((x, y + 450, x + C, y + 490), fill='#e8c86a'); [el(d, x + 64 + i * 128, y + 256, 34, 80, '#d89a4a', '#a8682a', 5) for i in range(4)]
# 10+14 종이 뽑기판. 100칸
x, y = at(10); d.rectangle((x, y, x + C, y + 1024), fill='#fff4d8'); d.rectangle((x, y, x + C, y + 170), fill='#d81a2a'); W(d, x + 256, y + 70, '또또 뽑기', 104, '#ffe14a', w=5, o='#5a0a0a'); W(d, x + 256, y + 140, '한 장 100원', 42, '#ffffff')
for i in range(100): u, v = x + 26 + i % 10 * 46, y + 190 + i // 10 * 56; d.rectangle((u, v, u + 42, v + 50), fill=('#ffe88a', '#ffd0d8', '#cfeaff', '#d8f4c8')[(i % 10 + i // 10) % 4], outline='#b89a6a', width=2); W(d, u + 21, v + 25, str(i + 1), 21, '#5a3a2a')
W(d, x + 256, y + 790, '1등  왕로봇', 58, '#d81a2a'); W(d, x + 256, y + 858, '2등  잉어엿', 50, '#1a4aa8'); W(d, x + 256, y + 920, '3등  팽이', 46, '#1a7a3a'); W(d, x + 256, y + 978, '꽝  사탕', 42, '#5a4a3a')
# 11 초코가루 봉지
x, y = bx(11, '#6a3418'); grad(im, x, y, C, C, '#f4a83a', '#6a3014'); W(d, x + 256, y + 150, '초코타', 150, '#ffffff', w=9, o='#4a1c08'); W(d, x + 256, y + 262, '우유에 톡톡', 58, '#fff2c0', w=4, o='#4a1c08'); d.polygon([(x + 170, y + 330), (x + 342, y + 330), (x + 320, y + 480), (x + 192, y + 480)], fill='#ffffff'); d.polygon([(x + 176, y + 376), (x + 336, y + 376), (x + 322, y + 470), (x + 190, y + 470)], fill='#7a4220')
# 12+13 스티커 사진기 띠
grad(im, 0, 1536, 1024, 512, '#ff6ab0', '#7a4af0'); [star(d, r.randrange(1024), 1536 + r.randrange(512), r.randrange(14, 50), c) for c in ('#ffffff', '#ffe14a', '#8af0ff') * 9]; W(d, 512, 1720, '반짝 스티커사진', 132, '#ffffff', w=9, o='#5a1a8a'); W(d, 512, 1870, '16장  2,000원   얼굴 뽀얗게', 58, '#ffe14a', w=5, o='#5a1a8a'); W(d, 512, 1964, '둘이 찍어도 같은 값', 46, '#ffffff', w=4, o='#5a1a8a')
# 15 알 속 친구
x, y = bx(15, '#c8d4b0'); 
im = im.filter(ImageFilter.GaussianBlur(.6)); save(im, 'chu.png'); print('ok')
