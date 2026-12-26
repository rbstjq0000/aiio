# 은하상가에 붙는 그림. sgn.png 간판 여덟 줄(2048x256씩), sgp.png 비디오 표지랑 안내문(4x4), sgs.png 비디오 등. 이름은 전부 지어낸 것. python -X utf8 labels10.py
import os, math, random; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels.py'), encoding='utf-8').read().split('\nchalk(); papers2()')[0])
r = random.Random(10); BF = 'C:/Windows/Fonts/NanumGothicExtraBold.ttf' if os.path.exists('C:/Windows/Fonts/NanumGothicExtraBold.ttf') else 'C:/Windows/Fonts/malgunbd.ttf'
def F(s): return ImageFont.truetype(BF, int(s))
def W(d, x, y, s, z, c, a='mm', w=0, o=None): d.text((x, y), s, font=F(z), fill=c, anchor=a, stroke_width=w, stroke_fill=o or c)
def grad(im, x, y, w, h, a, b):
    a, b = [tuple(int(c[i:i + 2], 16) for i in (1, 3, 5)) for c in (a, b)]; d = ImageDraw.Draw(im)
    for j in range(int(h)): t = j / h; d.line((x, y + j, x + w, y + j), fill=tuple(int(a[i] + (b[i] - a[i]) * t) for i in range(3)))
def el(d, x, y, a, b, c, o=None, w=0): d.ellipse((x - a, y - b, x + a, y + b), fill=c, outline=o, width=w)

# ── 간판 ── 한 줄이 256. 폭은 실제 비율(높이 .92m)에 맞춤
im = new(2048, 2048, '#dddddd'); d = ImageDraw.Draw(im)
def row(k, x0=0, x1=2048): return x0, k * 256, x1, k * 256 + 255
def plate(k, x0, x1, c): d.rectangle(row(k, x0, x1), fill=c)
plate(0, 0, 2048, '#1c7a46'); d.rectangle((0, 206, 2048, 255), fill='#f2f0e4'); W(d, 1000, 104, '샛별슈퍼', 176, '#ffffff'); W(d, 1000, 231, '담배 · 쌀 · 부탄가스 · 종량제 봉투 · 아이스크림 반값', 36, '#1c5a36'); el(d, 250, 104, 78, 78, '#ffe14a'); star(d, 250, 106, 58, '#1c7a46'); W(d, 1810, 82, '배달', 62, '#ffe14a'); W(d, 1810, 152, '555-0301', 50, '#ffffff')
plate(1, 0, 1023, '#f2a21c'); W(d, 440, 356, '또또분식', 138, '#c2281a', w=3, o='#fff6d8'); W(d, 440, 468, '떡볶이 · 튀김 · 순대 · 김밥 · 라면', 42, '#5a2410'); el(d, 890, 384, 96, 96, '#fff6d8'); [d.rounded_rectangle((q, 346 + i * 32, q + 92, 372 + i * 32), 13, fill='#e2482a') for i, q in enumerate((844, 830, 856))]; d.line((806, 432, 970, 332), fill='#a87a3a', width=7)
grad(im, 1024, 256, 1024, 256, '#141c5c', '#2a3aa0'); W(d, 1600, 356, '둥글비디오', 130, '#ffe14a', w=3, o='#0a0c30'); W(d, 1600, 466, '신프로 매주 입고 · 만화 · 무협', 42, '#ffffff'); d.rounded_rectangle((1060, 316, 1230, 440), 12, fill='#1a1a20', outline='#e8e8ee', width=6); [el(d, x, 378, 30, 30, '#e8e8ee') or el(d, x, 378, 12, 12, '#1a1a20') for x in (1105, 1186)]
grad(im, 0, 512, 1280, 256, '#7a1236', '#d02a5a'); W(d, 640, 612, '은하오락실', 150, '#fff24a', w=6, o='#3a0418'); W(d, 640, 724, '최신 게임 · 발판 · 동전 노래방 · 인형 뽑기', 42, '#ffffff'); [star(d, x, y, s, '#ffffff') for x, y, s in ((110, 590, 44), (1170, 600, 50), (190, 690, 22), (1080, 700, 24))]
grad(im, 1280, 512, 768, 256, '#081a5a', '#1450c8'); W(d, 1664, 610, '은하 PC방', 116, '#ffffff', w=4, o='#0a1a4a'); W(d, 1664, 716, '지하 1층   1시간 1,000원', 50, '#ffe14a')
plate(3, 0, 1023, '#e9f0f4'); d.rectangle((0, 968, 1023, 1023), fill='#2a7ab8'); W(d, 540, 864, '은하세탁소', 132, '#1a5a98'); W(d, 540, 996, '운동화 빨래 · 옷 수선', 38, '#ffffff'); el(d, 110, 864, 66, 66, '#2a7ab8'); el(d, 110, 864, 42, 42, '#e9f0f4'); el(d, 124, 876, 26, 22, '#8ac0e4')
plate(3, 1024, 2048, '#f6f6f2'); W(d, 1640, 890, '약', 190, '#d8202a', 'rm'); W(d, 1690, 890, '국', 190, '#d8202a', 'lm'); W(d, 1200, 890, '한빛', 96, '#1a7a4a')
plate(4, 0, 1023, '#1a1a1e'); d.rectangle((0, 1240, 1023, 1279), fill='#c8202a'); W(d, 560, 1130, '은하태권도', 142, '#ffffff'); W(d, 560, 1259, '유치부 · 초등부 · 품새 · 줄넘기', 32, '#ffffff'); el(d, 100, 1130, 62, 62, '#ffffff'); W(d, 100, 1130, '무', 80, '#c8202a')
plate(4, 1024, 2048, '#f4e4ea'); W(d, 1620, 1136, '소리피아노', 132, '#7a2a5a'); W(d, 1620, 1248, '피아노 · 바이올린 · 리코더', 36, '#7a2a5a'); d.rectangle((1050, 1070, 1210, 1210), fill='#ffffff', outline='#2a1a24', width=5); [d.line((1050 + i * 32, 1070, 1050 + i * 32, 1210), fill='#2a1a24', width=3) for i in range(1, 5)]; [d.rectangle((1050 + i * 32 - 10, 1070, 1050 + i * 32 + 10, 1150), fill='#2a1a24') for i in (1, 2, 4)]
plate(5, 0, 1023, '#2a6ab8'); W(d, 512, 1386, '똑똑속셈 컴퓨터', 112, '#ffffff'); W(d, 512, 1494, '초등 전 과목 · 워드 · 타자', 44, '#ffe14a')
plate(5, 1024, 2048, '#3a9a5a'); W(d, 1536, 1386, '풀잎미술', 128, '#ffffff'); W(d, 1536, 1494, '그림일기 · 포스터 · 찰흙', 44, '#fff6c0'); [el(d, 1090 + i % 2 * 60, 1340 + i // 2 * 56, 24, 24, c) for i, c in enumerate(('#ff5a4a', '#ffd23a', '#4a8aff', '#ff8ad0'))]
plate(6, 0, 1023, '#c9c2b2'); W(d, 512, 1664, '은 하 상 가', 150, '#3a4a5a'); plate(6, 1024, 2048, '#1a5ad0'); W(d, 1536, 1664, '지하 PC방', 150, '#ffffff'); plate(7, 0, 2048, '#e8e4d8'); W(d, 1024, 1920, '주차금지    셔터 앞 물건 놓지 마세요', 90, '#b8241a')
im = im.filter(ImageFilter.GaussianBlur(.6)); save(im, 'sgn.png')

# ── 비디오 표지 0~8, 안내문 9~15 ──
im = new(2048, 2048, '#ffffff'); d = ImageDraw.Draw(im); C = 512
def at(k): return k % 4 * C, k // 4 * C
def cover(k, a, b, name, sub, c, fn, big=84): x, y = at(k); grad(im, x, y, C, C, a, b); fn(x, y); W(d, x + 256, y + 400, name, big, c, w=4, o='#14100e'); W(d, x + 256, y + 474, sub, 30, '#ffffff', w=2, o='#14100e')
def hero(x, y, c, h=1): el(d, x, y - 120 * h, 34 * h, 38 * h, '#e8b890'); d.polygon([(x - 62 * h, y), (x - 44 * h, y - 84 * h), (x + 44 * h, y - 84 * h), (x + 62 * h, y)], fill=c); d.pieslice((x - 38 * h, y - 166 * h, x + 38 * h, y - 96 * h), 180, 360, fill='#241a16')
def c0(x, y): [d.polygon([(x + i * 74, y + 330), (x + i * 74, y + 330 - h), (x + i * 74 + 66, y + 330 - h), (x + i * 74 + 66, y + 330)], fill='#1a1a2a') for i, h in enumerate((120, 180, 90, 210, 140, 170, 100))]; hero(x + 170, y + 340, '#2a2a34', 1.2); hero(x + 340, y + 340, '#5a2a24', 1.1)
def c1(x, y): el(d, x + 256, y + 200, 130, 130, '#ffe8a0'); d.polygon([(x + 60, y + 340), (x + 190, y + 150), (x + 300, y + 340)], fill='#1a3a2a'); d.polygon([(x + 240, y + 340), (x + 370, y + 190), (x + 480, y + 340)], fill='#24503a'); hero(x + 256, y + 345, '#e8e4da', .9); d.line((x + 200, y + 330, x + 340, y + 190), fill='#e8f0f4', width=8)
def c2(x, y): [el(d, x + 100 + i * 78, y + 270 - abs(i - 2) * 24, 52, 60, c_) or el(d, x + 84 + i * 78, y + 255 - abs(i - 2) * 24, 9, 12, '#14100e') or el(d, x + 116 + i * 78, y + 255 - abs(i - 2) * 24, 9, 12, '#14100e') for i, c_ in enumerate(('#ffd23a', '#ff7a5a', '#7ad06a', '#6ab0ff', '#f0a0e0'))]
def c3(x, y): d.rectangle((x + 190, y + 90, x + 322, y + 330), fill='#0a0a0e'); d.rectangle((x + 204, y + 104, x + 308, y + 330), fill='#8a1a1a'); el(d, x + 256, y + 210, 30, 36, '#f4f0ea'); [el(d, x + 256 + s * 12, y + 206, 7, 10, '#0a0a0e') for s in (-1, 1)]; d.polygon([(x + 210, y + 330), (x + 256, y + 236), (x + 302, y + 330)], fill='#f4f0ea')
def c4(x, y): el(d, x + 380, y + 110, 60, 60, '#c8d8ff'); d.polygon([(x + 60, y + 250), (x + 300, y + 170), (x + 420, y + 230), (x + 300, y + 270)], fill='#c8ccd4'); d.polygon([(x + 180, y + 215), (x + 230, y + 120), (x + 280, y + 185)], fill='#9aa0ac'); [d.line((x + 20, y + 245 + i * 9, x + 90, y + 240 + i * 6), fill='#ff9a3a', width=6) for i in range(3)]; [d.point((x + r.randrange(C), y + r.randrange(340)), fill='#ffffff') for _ in range(160)]
def c5(x, y): hero(x + 190, y + 340, '#f4f0ea', 1.15); hero(x + 320, y + 340, '#e87a9a', 1.1); [el(d, x + a, y + b, 12, 12, '#ffd0e0') for a, b in ((90, 90), (410, 120), (256, 70), (440, 250), (60, 240))]
def c6(x, y): d.rounded_rectangle((x + 80, y + 200, x + 430, y + 300), 34, fill='#e02a1a'); d.polygon([(x + 160, y + 204), (x + 210, y + 140), (x + 330, y + 140), (x + 380, y + 204)], fill='#8ac0e4'); [el(d, x + q, y + 304, 40, 40, '#14100e') for q in (160, 352)]
def c7(x, y): d.rectangle((x + 60, y + 120, x + 452, y + 330), fill='#d8c8a0'); d.polygon([(x + 40, y + 124), (x + 256, y + 40), (x + 472, y + 124)], fill='#8a4a34'); [hero(x + 130 + i * 84, y + 335, c_, .7) for i, c_ in enumerate(('#4a7ad0', '#e8b83a', '#4a9a5a', '#c84a6a'))]
def c8(x, y): el(d, x + 256, y + 210, 150, 120, '#3a7a4a'); [el(d, x + 256 + s * 60, y + 170, 26, 32, '#ffe14a') or el(d, x + 256 + s * 60, y + 176, 9, 18, '#14100e') for s in (-1, 1)]; [d.polygon([(x + 150 + i * 42, y + 236), (x + 171 + i * 42, y + 280), (x + 192 + i * 42, y + 236)], fill='#ffffff') for i in range(5)]
for k, a in enumerate((('#1a2a5a', '#c84a2a', '밤의 형사들', '액션 · 두 편 묶음', '#ffe14a', c0), ('#e8a04a', '#6a2a1a', '소림 막내', '무협 · 전 12권', '#fff6d8', c1), ('#6ac8f0', '#e8f4c0', '왕방울 친구들', '우리말 녹음', '#ff5a3a', c2), ('#0a0a14', '#2a1a2a', '3학년 화장실', '무서움 · 혼자 보지 마', '#ff3a2a', c3), ('#04061a', '#2a2a6a', '우주 구조대', '공상 과학', '#8ae0ff', c4), ('#ffc0d0', '#ff7a9a', '첫눈 오면 전화해', '멜로', '#ffffff', c5), ('#8ae0f0', '#f0d060', '꽝! 택시', '웃김', '#ffe14a', c6), ('#8ac0f0', '#e8e0b0', '우리 집은 여인숙', '가족 · 웃김', '#ffe14a', c7), ('#0a2a1a', '#4a8a3a', '하수구 괴물', '무서움', '#d8ff4a', c8))): cover(k, *a, big=84 if len(a[2]) < 7 else 58)
def note(k, bg, t, tc, ls, lc='#2a2622', z=40): x, y = at(k); d.rectangle((x, y, x + C, y + C), fill=bg); W(d, x + 256, y + 66, t, 66, tc); d.line((x + 40, y + 116, x + 472, y + 116), fill=tc, width=6); [W(d, x + 44, y + 160 + i * (z + 19), a, z, lc, 'lm') or (W(d, x + 470, y + 160 + i * (z + 19), b, z, tc, 'rm') if b else None) for i, (a, b) in enumerate(ls)]
note(9, '#ffef5a', '대여료', '#c81a1a', (('신프로', '1,000'), ('구프로', '500'), ('만화책', '200'), ('연체 하루', '500'), ('되감아서', ''), ('갖다주세요', '')))
note(10, '#ffffff', '차림표', '#c8401a', (('떡볶이', '1,000'), ('컵떡볶이', '300'), ('떡꼬치', '300'), ('어묵', '200'), ('순대', '2,000'), ('슬러시', '300')))
note(11, '#fff6e0', '아이스크림', '#1a5ad0', (('하드', '200원'), ('콘', '400원'), ('통', '1,500원'), ('', ''), ('녹은 거', ''), ('안 바꿔 줌', '')))
note(12, '#ffffff', '원생 모집', '#7a2a8a', (('초등부 오후 2시', ''), ('유치부 오전', ''), ('도복 공짜', ''), ('차량 있음', ''), ('555-0204', '')), z=48)
note(13, '#1a1a22', '알림', '#ffe14a', (('초등학생은', ''), ('여섯 시까지', ''), ('기계 때리면', ''), ('부모님께', ''), ('전화함', '')), '#ffffff', 50)
note(14, '#f4f4f0', '은하상가', '#2a4a6a', (('2층 태권도', ''), ('2층 피아노', ''), ('2층 속셈', ''), ('1층 슈퍼 분식', ''), ('지하 PC방', '')), z=50)
x, y = at(15); d.rectangle((x, y, x + C, y + C), fill='#c81a1a'); W(d, x + 256, y + 170, '비디오', 120, '#ffffff'); W(d, x + 256, y + 320, '반납함', 120, '#ffe14a'); W(d, x + 256, y + 440, '문 닫으면 여기에', 48, '#ffffff'); save(im, 'sgp.png'); front = im.copy()

# ── 비디오 뒤표지 ── 장면 두 개, 줄거리 몇 줄, 바코드
im = new(2048, 2048, '#101014'); d = ImageDraw.Draw(im)
T = (('형사 둘이 또 만났다', '이번엔 부산항이다', '총보다 주먹이 빠르다', '1부 92분  2부 88분'), ('절에서 쫓겨난 막내', '물지게만 삼 년 졌다', '스승의 원수를 만나다', '한 편에 50분'), ('숲에 큰불이 났다', '왕방울이 물을 나른다', '친구들은 어디 갔을까', '70분  우리말 녹음'), ('셋째 칸에서 물소리', '문 밑으로 손이 나온다', '열두 살부터 볼 것', '95분'), ('달 뒤에서 온 신호', '연료는 여섯 시간 치', '대원은 다섯 명', '110분'), ('비 오는 날 만났다', '우산이 하나뿐이었다', '둘은 다시 만날까', '101분'), ('고물차 한 대로', '전국 일주에 나섰다', '브레이크가 안 듣는다', '89분'), ('한 지붕 네 가족', '막내가 사고를 쳤다', '웃다가 배꼽 빠짐', '1~4회 묶음'), ('하수구 뚜껑이 열렸다', '밤마다 개가 없어진다', '이빨이 마흔 개', '87분'))
for k, q in enumerate(T):
    x, y = at(k); bg = front.crop((x + 4, y + 4, x + 8, y + 8)).resize((1, 1)).getpixel((0, 0)); bg = tuple(int(c * .55 + 14) for c in bg[:3]); d.rectangle((x, y, x + C, y + C), fill=bg)
    for i, (a, b) in enumerate(((60, 90), (230, 60))): f = front.crop((x + a, y + b, x + a + 230, y + b + 170)).resize((216, 150)); im.paste(f, (x + 28 + i * 240, y + 26)); d.rectangle((x + 28 + i * 240, y + 26, x + 244 + i * 240, y + 176), outline='#f4f0ea', width=4)
    [W(d, x + 256, y + 222 + i * 54, l, 40 if i < 3 else 30, '#ffffff' if i < 3 else '#ffe14a') for i, l in enumerate(q)]; d.rectangle((x + 320, y + 420, x + 484, y + 492), fill='#ffffff'); u = x + 330
    while u < x + 474: w = r.choice((2, 3, 5)); d.rectangle((u, y + 426, u + w, y + 478), fill='#101014'); u += w + r.choice((2, 3, 4))
    d.rounded_rectangle((x + 28, y + 424, x + 190, y + 488), 10, outline='#ffffff', width=4); W(d, x + 109, y + 456, '둥글비디오', 28, '#ffffff')
save(im, 'sgb.png')

# ── 비디오 등(책꽂이에 꽂힌 옆면) ── 여덟 줄, 한 줄 128
im = new(2048, 1024, '#14141a'); d = ImageDraw.Draw(im); A = '밤 별 용 길 비 꿈 산 불 달 강 힘 칼 봄 문 섬 새 눈 집 형 손'.split(); B = '의 전설|형사 2|대소동|특공대|이야기|탈출|귀신|삼총사|대작전|소년|아저씨|친구|결투|사랑|마을'.split('|')
for k in range(8):
    x = 0
    while x < 2048:
        w = r.choice((26, 28, 30)); c = r.choice(('#101014', '#f0ece0', '#c8281e', '#1a3a9a', '#e8b01a', '#2a7a4a', '#7a2a7a', '#e86a1a', '#2a2a34', '#0a0a10', '#b8c4d0')); dk_ = sum(int(c[i:i + 2], 16) for i in (1, 3, 5)) < 380; t = '#ffffff' if dk_ else '#14100e'; d.rectangle((x, k * 128 + r.choice((0, 0, 0, 3)), x + w - 2, k * 128 + 127), fill=c); d.rectangle((x, k * 128 + 104, x + w - 2, k * 128 + 122), fill=r.choice(('#ffe14a', '#ffffff', '#ff5a3a', '#4ab0ff')))
        s = r.choice(A) + r.choice(B); [W(d, x + w / 2 - 1, k * 128 + 13 + i * 17, ch, 17, t) for i, ch in enumerate(s.replace(' ', '')[:5])]; x += w
save(im, 'sgs.png'); print('ok')
