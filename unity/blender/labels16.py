# 병아리 집에 쓰는 그림. python -X utf8 labels16.py
# img/byeo.png 2048: 위 줄 왼쪽 둘 라면 상자 앞, 세 번째 상자 옆, 네 번째 좁쌀 봉지 딱지, 512부터 128 높이 오십 센티 자
# Assets/Ui/sinmun.png 2048x1460: 상자에 까는 신문지. 글은 전부 지어낸 것
import os; exec(open(os.path.join(os.path.dirname(os.path.abspath(__file__)), 'labels11.py'), encoding='utf-8').read().split('\n# 0 카세트테이프')[0])
im = new(2048, 2048, '#c39a68'); d = ImageDraw.Draw(im); RD = '#c22a1c'
def kraft(x0, y0, w, h):
    for _ in range(w * h // 260): x, y = x0 + r.randrange(w), y0 + r.randrange(h); q = r.randrange(6, 40); d.line((x, y, min(x0 + w, x + q), y + r.randrange(-2, 3)), fill=r.choice(('#b98f5c', '#cba674', '#bf9462', '#d2b080')), width=1)
kraft(0, 0, 2048, 512)
for x, w in ((0, 1024), (1024, 512)):
    c = x + w / 2; d.rectangle((x + 26, 60, x + w - 26, 74), fill=RD); d.rectangle((x + 26, 438, x + w - 26, 452), fill=RD); k = 1 if w > 600 else .62
    W(d, c, 190, '은하라면', 190 * k, RD, w=int(5 * k), o='#c39a68'); W(d, c, 330, '얼큰한 맛', 92 * k, RD)
    if w > 600: W(d, x + 180, 398, '40개 들이', 46, '#4a2a18'); W(d, x + 830, 398, '던지지 말 것', 46, '#4a2a18'); None
    else: W(d, c, 402, '물에 젖으면 안 됨', 38, '#4a2a18')
x = 1536; d.rectangle((x, 0, x + 512, 512), fill='#f8f4e4'); W(d, x + 256, 120, '좁쌀', 170, '#2a6a3a'); H(x + 256, 270, '병아리 줄 것', 78, '#22347a'); H(x + 256, 400, '먹지 마', 96, '#c22a1c')
# 대나무 자
d.rectangle((0, 512, 2048, 640), fill='#d8b472')
for i in range(46): y = 512 + r.randrange(128); d.line((0, y, 2048, y + r.randrange(-3, 4)), fill=r.choice(('#cba45e', '#e2c388', '#d0aa66')), width=r.randrange(1, 4))
for i in range(501):
    x = 24 + i * 4; h = 52 if i % 10 == 0 else 38 if i % 5 == 0 else 24
    if i % 10 == 0 or i % 2 == 0: d.line((x, 512, x, 512 + h), fill='#3a2412', width=2)
    if i % 10 == 0 and i: W(d, x, 512 + 78, str(i // 10), 30, '#3a2412')
W(d, 1000, 624, '4-2', 26, '#22347a')
save(im, 'byeo.png')

# 신문지
A, B = 2048, 1460; im = new(A, B, '#d9d4c4'); d = ImageDraw.Draw(im); ink, gr = '#34322e', '#7d7a70'
for _ in range(9000): x, y = r.randrange(A), r.randrange(B); d.point((x, y), fill=r.choice(('#cfc9b6', '#e2ddce')))
def body(x, y, w, h, z=15):
    for q in range(int(h // z)):
        a = x
        while a < x + w - 6: l = r.randrange(8, 34); b = min(a + l, x + w); d.line((a, y + q * z, b, y + q * z), fill=gr, width=5); a = b + 6
        if r.random() < .12: d.rectangle((x + w * r.uniform(.3, .8), y + q * z - 4, x + w + 2, y + q * z + 5), fill='#d9d4c4')
def pic(x, y, w, h, k):
    d.rectangle((x, y, x + w, y + h), fill='#a7a396')
    if k == 0: d.polygon([(x, y + h), (x + w * .35, y + h * .3), (x + w * .55, y + h * .62), (x + w * .75, y + h * .4), (x + w, y + h)], fill='#6a675e'); el(d, x + w * .8, y + h * .22, 26, 26, '#d0ccbe')
    elif k == 1: [el(d, x + w * (.2 + .2 * i), y + h * .45, 26, 30, '#5a574e') or d.rounded_rectangle((x + w * (.2 + .2 * i) - 34, y + h * .58, x + w * (.2 + .2 * i) + 34, y + h), 16, fill='#6e6b61' if i % 2 else '#7c796e') for i in range(4)]
    else: d.rounded_rectangle((x + w * .15, y + h * .45, x + w * .85, y + h * .75), 20, fill='#5f5c53'); d.polygon([(x + w * .3, y + h * .45), (x + w * .38, y + h * .25), (x + w * .66, y + h * .25), (x + w * .75, y + h * .45)], fill='#5f5c53'); [el(d, x + w * q, y + h * .76, 26, 26, '#3c3a34') for q in (.3, .7)]
def page(x, w, big, sub, rows, k):
    W(d, x + w / 2, 60, big[0], 74, ink); d.line((x, 112, x + w, 112), fill=ink, width=4); d.line((x, 120, x + w, 120), fill=ink, width=2); W(d, x + w / 2, 194, big[1], 86, ink); W(d, x + w / 2, 276, sub, 44, ink); n = 4; cw_ = (w - 30 * (n - 1)) / n
    pic(x, 330, cw_ * 2 + 30, 330, k); body(x, 684, cw_, 330); body(x + cw_ + 30, 684, cw_, 330); body(x + (cw_ + 30) * 2, 340, cw_, 670); body(x + (cw_ + 30) * 3, 420, cw_, 590); W(d, x + (cw_ + 30) * 3 + cw_ / 2, 360, rows[0], 34, ink); d.line((x, 1034, x + w, 1034), fill=ink, width=3)
    W(d, x + w * .27, 1084, rows[1], 46, ink); body(x, 1136, w * .55, 290); d.rectangle((x + w * .60, 1056, x + w, 1430), outline=ink, width=5); W(d, x + w * .80, 1120, rows[2], 58, ink); W(d, x + w * .80, 1220, rows[3], 44, ink); W(d, x + w * .80, 1340, rows[4], 70, ink)
page(50, 920, ('은하일보', '내일 전국에 비'), '우산 꼭 챙겨야', ('배추값 뛰어', '시골 분교에 전교생 넷', '중고 피아노', '거의 안 침', '팝니다'), 0); page(1078, 920, ('사 회', '동네 약수터 북적'), '새벽 네 시부터 줄 서', ('버스 노선 바뀐다', '잃어버린 개 돌아와', '쌀 한 가마', '배달 됩니다', '은하쌀집'), 1)
d.line((1024, 0, 1024, B), fill='#c4beac', width=5); im.convert('RGB').save('../Assets/Ui/sinmun.png'); PVD = os.environ.get('PV', '.'); im.convert('RGB').resize((1000, 713)).save(os.path.join(PVD, 'sinmun.jpg')); Image.open(os.path.join(IMG, 'byeo.png')).convert('RGB').crop((0, 0, 2048, 660)).resize((1400, 451)).save(os.path.join(PVD, 'byeo.jpg'))
