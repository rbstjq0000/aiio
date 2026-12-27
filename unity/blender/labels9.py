# 오락기 화면에 찍히는 글자판. Assets/Ui/pan.png, pan.txt 로 나옴: python -X utf8 labels9.py
import os
from PIL import Image, ImageDraw, ImageFont
O = os.path.join(os.path.dirname(os.path.abspath(__file__)), '..', 'Assets', 'Ui')
def font(s, b=1): return ImageFont.truetype('C:/Windows/Fonts/' + ('malgunbd.ttf' if b else 'malgun.ttf'), s)
W = Image.new('RGBA', (1024, 512)); at = []; X = Y = 1; row = 0
def put(n, im):
    global X, Y, row
    if X + im.width + 1 > 1024: X, Y, row = 1, Y + row + 1, 0
    W.paste(im, (X, Y)); at.append(f'{n} {X} {Y} {im.width} {im.height}'); X += im.width + 1; row = max(row, im.height)
def word(n, s, size=12, c=(255, 255, 255), line=None):
    f = font(size); m = Image.new('L', (400, 60)); ImageDraw.Draw(m).text((10, 6), s, font=f, fill=255); b = m.point(lambda v: 255 if v > 118 else 0); im = Image.new('RGBA', m.size)
    if line:
        for dx in (-1, 0, 1, 2):
            for dy in (-1, 0, 1, 2): im.paste(line + (255,), (dx, dy), b)
    top = Image.new('RGBA', m.size, c + (255,))
    if size > 16:
        d = ImageDraw.Draw(top); bb = b.getbbox(); [d.line((0, y, 400, y), fill=tuple(int(v + (255 - v) * max(0, 1 - (y - bb[1]) / (bb[3] - bb[1]) * 1.6)) for v in c) + (255,)) for y in range(bb[1], bb[3])]
    im.paste(top, (0, 0), b); put(n, im.crop(im.getbbox()))
def digit(ch):
    f = font(12); im = Image.new('L', (8, 11)); ImageDraw.Draw(im).text((0 if ch != '1' else 1, -3), ch, font=f, fill=255); b = im.point(lambda v: 255 if v > 118 else 0); q = Image.new('RGBA', (8, 11)); q.paste((255, 255, 255, 255), (0, 0), b); put(ch, q)
[digit(c) for c in '0123456789']
for n, s, c, l in (('t0', '별똥대 2', (255, 210, 60), (190, 30, 40)), ('t1', '무쇠주먹 98', (255, 120, 60), (70, 10, 10)), ('t2', '통통방울', (255, 120, 180), (40, 60, 140)), ('t3', '번개질주', (255, 236, 70), (10, 90, 60)), ('t4', '풍덩', (90, 200, 255), (20, 60, 150))): word(n, s, 34, c, l)
for n, s in (('coin', '100원을 넣어 주세요'), ('best', '최고'), ('score', '점수'), ('over', '끝'), ('rec', '신기록'), ('stage', '판'), ('fight', '시작!'), ('win', '이겼다'), ('lose', '졌다'), ('draw', '비겼다'), ('ko', '쓰러짐'), ('hit', '연타'), ('me', '나'), ('deok', '덕배'), ('hyun', '현우'), ('com', '컴'), ('time', '시간'), ('km', '킬로'), ('rank', '위'), ('go', '출발!'), ('more', '시간 추가'), ('wave', '번째'), ('boss', '큰 놈이다'), ('near', '아슬아슬'), ('drop', '와르르'), ('wait', '3초 뒤에 시작'), ('left', '남음'), ('r1', '1회전'), ('r2', '2회전'), ('r3', '마지막 판'), ('trap', '갇힘'), ('free', '탈출!'), ('fire', '불주먹!')): word(n, s, 24 if n in ('fight', 'win', 'lose', 'draw', 'ko', 'go', 'over', 'r1', 'r2', 'r3', 'fire') else 12, (255, 226, 90) if n in ('fight', 'win', 'go', 'hit', 'rec', 'near', 'drop', 'more', 'free', 'r1', 'r2', 'r3', 'fire') else (255, 255, 255), (60, 16, 30) if n in ('fight', 'win', 'lose', 'draw', 'ko', 'go', 'over', 'r1', 'r2', 'r3', 'hit', 'near', 'drop', 'more', 'fire', 'free') else None)
# ── 피시방 게임 ──
for n, s, c, l in (('t5', '콩알대포', (255, 200, 70), (150, 60, 20)), ('t6', '우주 전선', (150, 210, 255), (30, 40, 110)), ('t7', '알쏭 운동장', (255, 240, 120), (40, 120, 60)), ('t8', '옛골', (240, 220, 170), (90, 50, 20)), ('t9', '번개 특공대', (230, 236, 200), (50, 60, 30))): word(n, s, 34, c, l)
for n, s in (('i4', '풍덩'), ('i5', '콩알대포'), ('i6', '우주 전선'), ('i7', '알쏭 운동장'), ('i8', '옛골'), ('i9', '번개 특공대'), ('mydoc', '내 문서'), ('bin', '휴지통'), ('start', '시작'), ('pm', '오후'), ('min', '분'), ('leftt', '남은 시간'), ('load', '불러오는 중'), ('msgr', '쪽지'), ('msg0', '현우: 어디냐'), ('msg1', '현우: 빨리 들어와'), ('msg2', '은지: 숙제 했어?'), ('lock0', '사용 시간이 끝났습니다'), ('lock1', '카운터로 와 주세요'),
             ('wind', '바람'), ('pow', '힘'), ('ang', '각도'), ('fuel', '기름'), ('two', '두 발'), ('turn0', '내 차례'), ('turn1', '덕배 차례'), ('miss', '빗나감'), ('direct', '정통!'), ('fall', '떨어짐!'),
             ('gold', '돌'), ('work', '일꾼'), ('can', '깡통'), ('tank', '대포'), ('fac', '공장'), ('raid', '문어 떼가 온다'), ('poor', '돌이 모자람'), ('full', '꽉 참'), ('hq', '본부'),
             ('q', '문제'), ('peo', '명 남음'), ('safe', '맞았다'), ('wrong', '틀렸다'), ('push', '밀기!'),
             ('lv', '레벨'), ('hp', '체력'), ('acorn', '도토리'), ('potion', '물약'), ('shop', '가게'), ('w0', '나뭇가지'), ('w1', '목검'), ('w2', '쇠칼'), ('w3', '푸른 칼'), ('lvup', '레벨 업!'), ('buy', '샀다'), ('nomoney', '도토리 모자람'), ('steal', '뺏겼다'), ('lost', '도토리 흘림'), ('rab', '토끼'), ('squ', '다람쥐'), ('fox', '여우'), ('boar', '멧돼지'), ('bear', '곰'),
             ('c0', '자리요'), ('c1', '스틸 하지 마요'), ('c2', '물약 좀 주세요'), ('c3', 'ㅎㅇ'), ('c4', '즐'), ('c5', '렙 몇이에요?'), ('c6', '득템!'), ('c7', '곰 잡을 사람'), ('c8', '초보예요'), ('c9', '엄마 온다 ㅂㅂ'), ('c10', '따라오지 마요'),
             ('head', '머리!'), ('reload', '장전'), ('foe', '남은 적'), ('hurt', '맞음'), ('ready', '준비')): word(n, s, 12, (255, 226, 90) if n in ('direct', 'fall', 'raid', 'safe', 'lvup', 'head', 'two', 'push', 'steal', 'lost', 'miss', 'turn0', 'turn1', 'wrong') else (255, 255, 255), (60, 16, 30) if n in ('direct', 'fall', 'raid', 'safe', 'lvup', 'head', 'push', 'steal', 'lost', 'miss', 'turn0', 'turn1', 'wrong', 'buy', 'nomoney') else None)
# ── 집 게임팩 ── 이름은 전부 지어낸 것
for n, s, c, l in (('t10', '콩콩이 대모험', (255, 226, 80), (170, 60, 20)), ('t11', '불고리 서커스', (255, 150, 70), (120, 20, 40)), ('t12', '깡통 탱크', (190, 214, 230), (40, 60, 80)), ('t13', '오리 우체부', (255, 240, 170), (30, 90, 170))): word(n, s, 30, c, l)
word('t14', '999 합본', 34, (255, 90, 110), (30, 30, 80))
for n, s in (('press', '시작 단추를 누르세요'), ('act0', '타조 달리기'), ('act1', '줄타기'), ('act2', '공 타기'), ('act3', '공중그네'), ('mt', '미터'), ('ding', '땡!'), ('mole', '왕두더지'), ('clear', '깼다!'), ('panr', '판'), ('letter', '편지'), ('late', '늦었다'), ('house', '번 집'), ('cakeno', '케이크가!'), ('bonus', '덤'), ('lifeup', '목숨 하나 더'), ('ready2', '준비'), ('pick', '고르기'),
             ('h0', '콩콩이 대모험'), ('h1', '불고리 서커스'), ('h2', '깡통 탱크'), ('h3', '오리 우체부'), ('h4', '콩콩이 2'), ('h5', '밤 서커스'), ('h6', '탱크 98'), ('h7', '번개 오리'), ('h8', '달나라 콩콩이'), ('h9', '서커스 3'), ('h10', '무적 탱크'), ('h11', '오리 삼형제'), ('h12', '슈퍼 콩콩이'), ('h13', '진짜 서커스'), ('h14', '탱크 탱크'), ('h15', '오리 2002')): word(n, s, 12, (255, 226, 90) if n in ('ding', 'mole', 'clear', 'lifeup', 'cakeno', 'late', 'bonus') else (255, 255, 255), (60, 16, 30) if n in ('ding', 'mole', 'clear', 'lifeup', 'cakeno', 'late', 'bonus') else None)
# ── 선생님 컴퓨터 ── 막대 인간 싸움이랑 타자 연습 창
word('t15', '막대맨 결투', 34, (255, 255, 255), (30, 30, 36))
for i, (n, c) in enumerate((('퍽', (255, 120, 60)), ('빡', (255, 70, 70)), ('챙', (120, 200, 255)), ('뿅', (255, 130, 200)), ('뚝', (190, 150, 90)), ('뻥', (255, 200, 60)), ('턱', (200, 204, 212)))): word('mk%d' % i, n + '!', 16, c, (30, 30, 36))
word('mklast', '마지막 판', 20, (255, 90, 80), (30, 30, 36)); word('mkbig', '왕주먹', 12, (30, 30, 36))
for n, s in (('mkt', '막대맨 결투'), ('ty0', '타자 연습')): word(n, s, 12)
for n, s in (('mkfile', '파일  편집  도움말'), ('ty1', '짧은 글 연습'), ('ty2', '타수'), ('ty3', '정확도'), ('ty4', '틀린 글자'), ('mkpm', '오후'), ('mkdoc', '성적 처리')): word(n, s, 12, (30, 30, 36))
for i, s in enumerate(('가는 말이 고와야 오는 말이 곱다', '낮말은 새가 듣고 밤말은 쥐가 듣는다', '세 살 버릇 여든까지 간다', '원숭이도 나무에서 떨어진다', '콩 심은 데 콩 나고 팥 심은 데 팥 난다')): word('tl%d' % i, s, 12, (30, 30, 36))
Q = """거미는 곤충이다|X
고래는 물고기다|X
달팽이도 이빨이 있다|O
문어 다리는 여덟 개다|O
오징어 다리는 열 개다|O
소는 위가 네 개다|O
북극에는 펭귄이 산다|X
박쥐는 새다|X
번개가 먼저 보이고 천둥이 들린다|O
달은 스스로 빛을 낸다|X
지구는 해보다 크다|X
한라산은 제주도에 있다|O
한글은 이순신 장군이 만들었다|X
2월은 29일까지인 해도 있다|O
삼각형 세 각을 더하면 180도다|O
0은 짝수다|O
정사각형도 직사각형이다|O
얼음은 물에 가라앉는다|X
어른 뼈는 200개가 넘는다|O
지렁이는 눈이 두 개다|X
낙타 혹에는 물이 들어 있다|X
모기는 암컷만 피를 빤다|O
감자는 뿌리를 먹는 거다|X
고구마는 뿌리를 먹는 거다|O
타조는 날 수 있다|X
제주도가 울릉도보다 크다|O
송편은 설날에 먹는 떡이다|X
올챙이는 뒷다리가 먼저 나온다|O
500원짜리에는 학이 있다|O
100원짜리에는 세종대왕이 있다|X
10원짜리에는 다보탑이 있다|O
공중전화로 119는 돈이 안 든다|O
부산은 서울보다 북쪽에 있다|X
해는 서쪽에서 뜬다|X
잠자리 날개는 네 장이다|O
파리 다리는 여덟 개다|X
1미터는 100센티미터다|O
물은 0도에서 끓는다|X
독도는 동해에 있다|O
단군 할아버지가 고구려를 세웠다|X
수박은 겨울에 심는다|X
펭귄은 새다|O""".split('\n')
for i, l in enumerate(Q): word('q%d' % i, l.split('|')[0], 13)
W.save(os.path.join(O, 'pan.png')); open(os.path.join(O, 'pan.txt'), 'w', encoding='utf-8', newline='\n').write('\n'.join(at)); print(len(at), Y + row, ''.join(l[-1] for l in Q))
