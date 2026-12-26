# 오락실 두더지, 펀치, 스티커 사진기, 자판기, 컵라면, 킥보드, 알 게임기에 붙는 그림. 이름은 전부 지어낸 것. python -X utf8 labels17.py
# Assets/Ui/gige.png 4096x2048 (img/gige.png에도 같이), Assets/Ui/teul.png 2048x1536 스티커 사진 틀 넷(가운데가 비침)
import os; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels11.py'), encoding='utf-8').read().split('\n# 0 카세트테이프')[0])
A, B = 4096, 2048; im = new(A, B, '#d8d4c8'); d = ImageDraw.Draw(im)
def RR(x, y, w, h, q, c, o=None, k=0): d.rounded_rectangle((x, y, x + w, y + h), q, fill=c, outline=o, width=k)
def mole(cx, cy, s, hat=False, dizzy=False):
    br, lt, dk = '#8a5a34', '#c89a68', '#4a2c18'; el(d, cx, cy + 40 * s, 92 * s, 96 * s, br, dk, int(6 * s)); d.rectangle((cx - 100 * s, cy + 100 * s, cx + 100 * s, cy + 150 * s), fill='#1c120c'); el(d, cx, cy + 34 * s, 56 * s, 42 * s, lt)
    for q in (-1, 1):
        if dizzy: d.line((cx + q * 36 * s - 14 * s, cy - 24 * s, cx + q * 36 * s + 14 * s, cy + 4 * s), fill=dk, width=int(7 * s)); d.line((cx + q * 36 * s + 14 * s, cy - 24 * s, cx + q * 36 * s - 14 * s, cy + 4 * s), fill=dk, width=int(7 * s))
        else: el(d, cx + q * 36 * s, cy - 10 * s, 17 * s, 21 * s, '#ffffff', dk, int(4 * s)); el(d, cx + q * 33 * s, cy - 6 * s, 8 * s, 11 * s, '#1a120c')
        el(d, cx + q * 78 * s, cy + 96 * s, 26 * s, 18 * s, '#e8a88a', dk, int(4 * s))
    el(d, cx, cy + 16 * s, 19 * s, 14 * s, '#e8607a', dk, int(4 * s)); RR(cx - 15 * s, cy + 44 * s, 14 * s, 22 * s, 3 * s, '#ffffff', dk, int(3 * s)); RR(cx + 1 * s, cy + 44 * s, 14 * s, 22 * s, 3 * s, '#ffffff', dk, int(3 * s))
    if hat: d.pieslice((cx - 84 * s, cy - 110 * s, cx + 84 * s, cy + 50 * s), 180, 360, fill='#f4c22a', outline=dk, width=int(6 * s)); RR(cx - 98 * s, cy - 38 * s, 196 * s, 18 * s, 8 * s, '#f4c22a', dk, int(5 * s)); el(d, cx, cy - 78 * s, 18 * s, 18 * s, '#ffffff', dk, int(4 * s))
# A 두더지 뒷판 0,0 1024x704. 가운데 아래 검은 네모에 숫자가 뜸
grad(im, 0, 0, 1024, 704, '#5ac0ee', '#c8f0fa'); d.pieslice((-200, 420, 700, 1100), 180, 360, fill='#7ac84a'); d.pieslice((420, 380, 1300, 1100), 180, 360, fill='#5aae3a')
for x, y, s in ((120, 90, 46), (880, 70, 40), (780, 120, 30)): [el(d, x + i * s * .9, y + (i % 2) * 10, s, s * .7, '#ffffff') for i in range(3)]
W(d, 512, 150, '두더지 잡기', 176, '#fff24a', w=16, o='#c8281a'); mole(168, 420, 1.15); mole(860, 410, 1.15, True); RR(300, 300, 424, 230, 24, '#2a1c14', '#f4c22a', 12); W(d, 512, 580, '잡은 마리', 48, '#ffffff', w=6, o='#2a5a1a'); W(d, 512, 654, '안전모는 두 번!', 56, '#ffffff', w=7, o='#c8281a')
# B 두더지 앞 0,704 1024x384
d.rectangle((0, 704, 1024, 1088), fill='#6a4428'); [d.line((r.randrange(1024), 704 + r.randrange(384), r.randrange(1024), 704 + r.randrange(384)), fill='#7a5232', width=3) for _ in range(26)]; [el(d, r.randrange(1024), 704 + r.randrange(384), r.randrange(6, 20), r.randrange(5, 14), r.choice(('#8a6240', '#553420', '#9a8468'))) for _ in range(60)]; d.rectangle((0, 704, 1024, 742), fill='#5aae3a'); [d.polygon([(x, 742), (x + 11, 704 - 0), (x + 22, 742 + r.randrange(16))], fill='#5aae3a') for x in range(0, 1024, 22)]
for x, y in ((230, 900), (790, 930)): el(d, x, y, 120, 66, '#3a2214'); el(d, x, y + 4, 96, 50, '#1c100a'); el(d, x - 26, y, 10, 13, '#ffe88a'); el(d, x + 26, y, 10, 13, '#ffe88a')
W(d, 512, 1010, '한 판 100원', 66, '#ffe14a', w=6, o='#2a1408'); W(d, 512, 800, '방망이로만 때릴 것', 44, '#ffffff', w=4, o='#2a1408')
# C 펀치 위 1024,0 704x1024
x = 1024; grad(im, x, 0, 704, 1024, '#2a0a10', '#a8161e'); [d.polygon([(x + 352, 210), (x + 352 + 420 * math.cos(a) , 210 + 420 * math.sin(a)), (x + 352 + 420 * math.cos(a + .05), 210 + 420 * math.sin(a + .05))], fill='#c8302a') for a in ()]
W(d, x + 352, 120, '돌주먹', 190, '#ffe14a', w=14, o='#1a0406'); RR(x + 96, 246, 512, 236, 20, '#140c0c', '#e8e0d0', 10); W(d, x + 352, 536, '오늘 최고', 50, '#ffffff'); RR(x + 196, 572, 312, 140, 14, '#140c0c', '#b8b0a0', 6)
for i, (n, q, c) in enumerate((('900', '장사', '#ff5a3a'), ('700', '중학생 형', '#ffb03a'), ('500', '제법', '#ffe14a'), ('300', '밥 더 먹고 와', '#9ae06a'), ('100', '모기 잡냐', '#8ac8f0'))): y = 758 + i * 54; W(d, x + 190, y, n, 46, c, 'rm'); W(d, x + 230, y, q, 44, '#ffffff', 'lm')
# D 펀치 아래 1024,1024 704x640
d.rectangle((x, 1024, x + 704, 1664), fill='#8a121a'); d.rectangle((x, 1024, x + 704, 1060), fill='#ffe14a'); W(d, x + 352, 1160, '한 번 100원', 88, '#ffe14a', w=6, o='#2a0406')
RR(x + 70, 1240, 564, 380, 20, '#f6f0e0'); [W(d, x + 100, 1290 + i * 64, s, 42, '#2a1a18', 'lm') for i, s in enumerate(('1. 동전을 넣는다', '2. 공이 내려온다', '3. 힘껏 친다'))]; W(d, x + 352, 1508, '발로 차지 마시오', 58, '#c8161e'); W(d, x + 352, 1578, '손 다쳐도 책임 안 짐', 38, '#5a4a40')
# E 자판기 앞 1728,0 768x2048 (.66 x 1.76). 위 그림 0~970, 단추 줄 1000~1090, 컵 나오는 데 1072~1350(비움)
x = 1728; d.rectangle((x, 0, x + 768, 2048), fill='#e8e2d4'); grad(im, x, 0, 768, 700, '#6a3a1c', '#c88a4a'); W(d, x + 384, 96, '따끈한 자판기', 92, '#fff4d8', w=5, o='#3a1c0a')
def pcup(cx, cy, s, c, lid):
    d.polygon([(cx - 82 * s, cy - 100 * s), (cx + 82 * s, cy - 100 * s), (cx + 58 * s, cy + 110 * s), (cx - 58 * s, cy + 110 * s)], fill='#f8f4ea'); d.polygon([(cx - 76 * s, cy - 40 * s), (cx + 76 * s, cy - 40 * s), (cx + 66 * s, cy + 50 * s), (cx - 66 * s, cy + 50 * s)], fill=lid); el(d, cx, cy - 100 * s, 82 * s, 22 * s, '#ffffff', '#d8d0c0', 4); el(d, cx, cy - 98 * s, 70 * s, 16 * s, c)
    for q in (-1, 0, 1): d.line([(cx + q * 30 * s + 9 * math.sin(i * .9), cy - 125 * s - i * 9 * s) for i in range(9)], fill='#fff8ec', width=int(6 * s))
pcup(x + 200, 390, 1.35, '#6a3a1a', '#c2482a'); pcup(x + 560, 390, 1.35, '#d8c89a', '#5a8a3a'); W(d, x + 200, 600, '밀크커피', 58, '#fff4d8', w=4, o='#3a1c0a'); W(d, x + 560, 600, '율무차', 58, '#fff4d8', w=4, o='#3a1c0a'); d.rectangle((x, 660, x + 768, 676), fill='#f4c86a')
for i, (n, c, k) in enumerate((('밀크커피', '#8a4a24', '#c2482a'), ('설탕커피', '#5a2c14', '#a83a22'), ('블랙커피', '#2a1610', '#3a3a40'), ('율무차', '#d8c89a', '#5a8a3a'), ('코코아', '#6a3420', '#8a3a5a'), ('우유', '#f8f4ea', '#3a7ac0'))):
    q = x + 24 + i * 121; RR(q, 706, 115, 200, 8, '#f8f4ea', '#a89a80', 3); pcup(q + 57, 806, .46, c, k); W(d, q + 57, 882, n, 25, '#2a1c14'); RR(q + 8, 914, 99, 40, 6, '#2a1c14'); W(d, q + 57, 934, '200', 32, '#ffd86a')
RR(x + 590, 1070, 150, 280, 10, '#c8c0b0', '#8a8272', 4); W(d, x + 665, 1104, '동전 넣는 곳', 23, '#2a1c14'); W(d, x + 665, 1322, '거스름 반환', 23, '#2a1c14'); W(d, x + 100, 1170, '뜨거움', 52, '#c8161e'); W(d, x + 100, 1230, '조심', 52, '#c8161e'); d.polygon([(x + 60, 1290), (x + 140, 1290), (x + 100, 1330)], fill='#c8161e')
RR(x + 60, 1420, 648, 300, 14, '#f8f4ea', '#a89a80', 4); [W(d, x + 384, 1476 + i * 68, s, z, c) for i, (s, z, c) in enumerate((('발로 차지 마세요', 62, '#c8161e'), ('동전 먹으면 카운터에', 46, '#2a1c14'), ('컵 나올 때까지 손 넣지 말 것', 40, '#2a1c14'), ('은하자판기 555-0377', 40, '#6a5a48')))]
for _ in range(26): q, y = x + r.randrange(60, 700), r.randrange(1780, 2000); d.line((q, y, q + r.randrange(-60, 60), y + r.randrange(-10, 14)), fill='#a89c88', width=r.randrange(2, 5))
# F 스티커 사진기. 머리 2496,0 1600x360 / 앞판 2496,360 1024x1024 / 옆 3520,360 576x1024
x = 2496; grad(im, x, 0, 1600, 360, '#ff8ac0', '#ffd0e4'); W(d, x + 800, 150, '찰칵 스티커 사진', 176, '#ffffff', w=14, o='#d83a86'); W(d, x + 800, 300, '친구랑 열여섯 장', 62, '#c02a70'); [star(d, x + q, y, s, '#fff24a') for q, y, s in ((90, 110, 56), (1510, 110, 56), (170, 270, 30), (1430, 270, 30))]
grad(im, x, 360, 1024, 1024, '#ffb4d4', '#a8c8ff'); [el(d, x + r.randrange(20, 1004), 360 + r.randrange(20, 1004), q, q, r.choice(('#ffffff', '#ffe0ee', '#d8e8ff', '#fff4a8'))) for q in [r.randrange(6, 26) for _ in range(70)]]; RR(x + 182, 470, 660, 510, 22, '#3a2a48', '#ffffff', 10); W(d, x + 512, 416, '여기 보고 하나 둘 셋', 54, '#8a2a6a')
RR(x + 90, 1010, 844, 150, 18, '#ffffff'); W(d, x + 270, 1085, '틀 고르기', 46, '#5a3a7a'); W(d, x + 740, 1085, '찍기', 54, '#d83a86'); RR(x + 300, 1210, 424, 130, 12, '#2a2030', '#ffffff', 8); W(d, x + 512, 1186, '사진 나오는 곳', 38, '#5a3a7a')
x = 3520; grad(im, x, 360, 576, 1024, '#a8c8ff', '#ffb4d4'); W(d, x + 288, 430, '1000원', 110, '#ffffff', w=9, o='#d83a86')
for i in range(12):
    q, y = x + 34 + i % 3 * 176, 520 + i // 3 * 200; c = r.choice(('#ffe0a0', '#c8f0c8', '#ffd0e0', '#d0e0ff')); RR(q, y, 160, 176, 6, '#ffffff'); d.rectangle((q + 8, y + 8, q + 152, y + 168), fill=c)
    for k in (-1, 1): h = r.choice(('#2a1c14', '#4a2c1a', '#1c1a22')); cx = q + 80 + k * 34; el(d, cx, y + 88, 38, 42, h); el(d, cx, y + 98, 31, 32, '#f4c8a0'); [el(d, cx + e * 12, y + 98, 4, 5, '#1a1410') for e in (-1, 1)]; d.arc((cx - 11, y + 100, cx + 11, y + 118), 20, 160, fill='#a03a2a', width=4); d.pieslice((cx - 34, y + 128, cx + 34, y + 208), 180, 360, fill=r.choice(('#e85a5a', '#4a8ae0', '#f0b030', '#5ab070')))
    d.rectangle((q, y + 168, q + 160, y + 178), fill='#ffffff')
# G 컵라면 옆 2496,1384부터 1024x210씩 / H 뚜껑 3520,1384 288씩
def steam(x, y): [d.line([(x + q * 26 + 8 * math.sin(i * .8), y - i * 7) for i in range(9)], fill='#ffffff', width=6) for q in (-1, 0, 1)]
for i, (n, s, a, b, c) in enumerate((('불볶이면', '맵다', '#c8161e', '#ffd23a', '#ffffff'), ('된장사발', '구수한 맛', '#b8782a', '#3a5a2a', '#fff4d8'), ('새우탕면', '시원한 국물', '#1a6ab8', '#ff7a4a', '#ffffff'))):
    x, y = 2496, 1384 + i * 210; d.rectangle((x, y, x + 1024, y + 210), fill=a); d.rectangle((x, y + 176, x + 1024, y + 210), fill=b); d.rectangle((x, y, x + 1024, y + 14), fill=b)
    for q in (0, 512): W(d, x + q + 190, y + 88, n, 82, c, w=5, o='#2a0c08'); W(d, x + q + 190, y + 152, s, 32, b if i != 1 else '#fff4d8'); el(d, x + q + 420, y + 100, 66, 54, '#f8f0e0'); el(d, x + q + 420, y + 92, 56, 38, ('#d8401a', '#a8702a', '#e8c070')[i]); [d.arc((x + q + 374 + k * 12, y + 66 + k % 3 * 6, x + q + 430 + k * 10, y + 112), 20, 190, fill='#ffe6a0', width=5) for k in range(5)]
    lx, ly = 3520 + i % 2 * 288, 1384 + i // 2 * 288; d.rectangle((lx, ly, lx + 288, ly + 288), fill=a); el(d, lx + 144, ly + 144, 142, 142, a, b, 12); W(d, lx + 144, ly + 92, n, 58, c, w=4, o='#2a0c08'); W(d, lx + 144, ly + 150, '여기까지 여시오', 26, '#ffffff'); W(d, lx + 144, ly + 196, '뜨거운 물 3분', 32, b if i != 1 else '#fff4d8'); d.line((lx + 30, ly + 168, lx + 258, ly + 168), fill='#ffffff', width=3)
# 뚜껑 안쪽 은박
x, y = 3808, 1672; d.rectangle((x, y, x + 288, y + 288), fill='#c4c8cc'); [d.line((x + r.randrange(288), y + r.randrange(288), x + r.randrange(288), y + r.randrange(288)), fill=r.choice(('#d6dade', '#b4b8bc', '#cdd1d5')), width=2) for _ in range(120)]
# I 킥보드 발판 0,1088 1024x256
d.rectangle((0, 1088, 1024, 1344), fill='#26282c'); [d.point((r.randrange(1024), 1088 + r.randrange(256)), fill=r.choice(('#3a3d42', '#1a1b1e', '#4a4e54'))) for _ in range(16000)]; W(d, 470, 1218, '번 개', 140, '#ffd23a', w=0); d.polygon([(760, 1120), (880, 1120), (830, 1196), (910, 1196), (740, 1320), (790, 1230), (720, 1230)], fill='#ff5a2a')
# J 알 게임기 앞 0,1344 512x512
grad(im, 0, 1344, 512, 512, '#5ad0c8', '#3aa8c0'); [el(d, 256 + math.cos(a) * 190, 1600 + math.sin(a) * 190, q, q, c) for a, q, c in [(i * .7, 16 + i % 3 * 8, ('#ffe14a', '#ff8ab0', '#ffffff')[i % 3]) for i in range(9)]]; W(d, 256, 1420, '콩알이', 84, '#ffffff', w=8, o='#1a6a80')
# K 붙이는 종이 512,1344 512x256 / 512,1600 512x256
d.rectangle((512, 1344, 1024, 1600), fill='#fffbe8'); H(768, 1420, '이거 내 거', 104, '#c22a5a'); H(768, 1530, '손대면 혼남', 86, '#22347a'); d.rectangle((512, 1600, 1024, 1856), fill='#f6f2e6'); W(d, 768, 1680, '한 사람 한 번씩', 56, '#22347a'); W(d, 768, 1770, '뒤에 줄 선 사람 있음', 40, '#c22a1c')
# L 종이컵 옆 0,1856 1024x192 (둘레 .22 x .075)
d.rectangle((0, 1856, 1024, 2048), fill='#f6f0e2'); d.rectangle((0, 1930, 1024, 1986), fill='#a8562a'); [el(d, 60 + i * 128, 1958, 20, 14, '#5a2c14') or d.line((46 + i * 128, 1960, 74 + i * 128, 1956), fill='#a8562a', width=4) for i in range(8)]; W(d, 256, 1894, '따끈한 한 잔', 40, '#a8562a'); W(d, 768, 1894, '따끈한 한 잔', 40, '#a8562a')
save(im, 'gige.png'); im.convert('RGB').save('../Assets/Ui/gige.png'); im.convert('RGB').resize((2048, 1024)).save(os.path.join(os.environ.get('PV', '.'), 'gige.jpg'), quality=88)

# 사진 틀. 네 가지 1024x768씩
tt = Image.new('RGBA', (2048, 1536), (0, 0, 0, 0)); t = d = None
def fresh():
    global t, d; t = Image.new('RGBA', (2048, 1536), (0, 0, 0, 0)); d = ImageDraw.Draw(t)
def keep(k): x, y = fr(k); q = (x, y, x + 1024, y + 768); tt.paste(t.crop(q), q)
def fr(k): return k % 2 * 1024, k // 2 * 768
def rim(k, n, f): x, y = fr(k); [f(x + 1024 * i / n, y + 26, i) or f(x + 1024 * i / n, y + 742, i + 3) for i in range(n + 1)]; [f(x + 26, y + 768 * i / (n * 3 // 4), i + 1) or f(x + 998, y + 768 * i / (n * 3 // 4), i + 2) for i in range(1, n * 3 // 4)]
def flower(x, y, i):
    c = ('#ff9ac4', '#ffffff', '#ffd84a', '#b8a0ff')[i % 4]; s = 44 + i % 3 * 8; [el(d, x + math.cos(a) * s * .62, y + math.sin(a) * s * .62, s * .46, s * .46, c, '#ffffff', 3) for a in [q * 1.2566 for q in range(5)]]; el(d, x, y, s * .36, s * .36, '#f4a020')
def heart(x, y, i):
    s = 40 + i % 3 * 12; c = ('#ff4a7a', '#ff8ab0', '#ffffff', '#ff6a5a')[i % 4]; d.polygon([(x - s * .92, y - s * .08), (x, y + s), (x + s * .92, y - s * .08)], fill=c); el(d, x - s * .47, y - s * .22, s * .52, s * .50, c); el(d, x + s * .47, y - s * .22, s * .52, s * .50, c)
def starr(x, y, i): star(d, x, y, 40 + i % 3 * 16, ('#ffe14a', '#6ad0ff', '#ff8ac0', '#ffffff')[i % 4])
fresh(); rim(0, 12, flower); keep(0); fresh(); x, y = fr(1); d.rectangle((x, y, x + 1023, y + 44), fill='#ffd0e0'); d.rectangle((x, y + 724, x + 1023, y + 767), fill='#ffd0e0'); d.rectangle((x, y, x + 44, y + 767), fill='#ffd0e0'); d.rectangle((x + 980, y, x + 1023, y + 767), fill='#ffd0e0'); rim(1, 10, heart); keep(1); fresh(); rim(2, 11, starr); x, y = fr(2); W(d, x + 512, y + 690, '단짝', 116, '#ffffff', w=12, o='#2a6ac8'); keep(2); fresh()
x, y = fr(3)      # 바닷속
for i in range(1024): h = 60 + 20 * math.sin(i * .03) + 12 * math.sin(i * .071); d.line((x + i, y + 767 - h, x + i, y + 767), fill='#f0d890')
for i in range(9): q = x + 40 + i * 118; [d.line([(q + k * 16 + 12 * math.sin(j * .5 + i), y + 740 - j * 12) for j in range(9 + (i * 5 + k) % 7)], fill=('#3ab070', '#2a8a5a', '#5ac890')[k], width=12) for k in range(3)]
for q, w_, c in ((130, 120, '#ff8a3a'), (850, 90, '#ffd23a'), (820, 230, '#ff6a9a'), (90, 300, '#6a9aff')): fx, fy = x + q, y + w_; el(d, fx, fy, 58, 36, c, '#ffffff', 4); d.polygon([(fx - 50, fy), (fx - 96, fy - 34), (fx - 96, fy + 34)], fill=c); el(d, fx + 28, fy - 8, 9, 9, '#ffffff'); el(d, fx + 30, fy - 8, 5, 5, '#1a1a20')
[el(d, x + r.randrange(20, 1000), y + r.randrange(20, 90), q, q, (255, 255, 255, 90), '#ffffff', 4) for q in [r.randrange(10, 26) for _ in range(20)]]
keep(3); t = tt
t.save('../Assets/Ui/teul.png'); q = Image.new('RGB', t.size, '#7a9ab8'); q.paste(t, (0, 0), t); q.resize((1024, 768)).save(os.path.join(os.environ.get('PV', '.'), 'teul.jpg'))
