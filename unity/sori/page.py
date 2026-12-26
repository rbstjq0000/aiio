# 들어 볼 페이지. 줄인 소리(enc.py)를 다 안에 넣어서 파일 하나로.  python page.py <enc 폴더> <docs/소리듣기.html>
import sys, os, re, json, base64, glob; H = os.path.dirname(os.path.abspath(__file__)); sys.path.insert(0, H)
import hyo
enc, out = sys.argv[1:3]; SC = os.path.join(H, '..', 'Assets', 'Scripts')
W = dict(  # 지금 소리마다: 무슨 소리인지, 어떤지. 숫자랑 계산식으로만 본 것
 tok='툭 놓는 소리|놀이 스무 개 넘게 이 소리 하나', ting='팅 하는 맑은 소리|신호음으로는 괜찮음. 너무 자주 나옴', rustle='바스락|종이, 모래, 설탕, 봉지가 다 이 소리', clack='달각|동전, 단추, 돌, 문이 다 이 소리', whoosh='휙|바람 소리 하나로 다 씀', click='딸깍|아주 짧아서 쓸 만함', coin='동전|두 번 쨍. 쓸 만한데 높은 음이 찌름', fold='종이 접기|종이 말고 딴 데도 씀', press='꾹|먹먹하고 낮은 쿵', slap='찰싹|쓸 만함. 놀이마다 갈라야 함', sabak='흙 밟는 소리|쓸 만함', win='이김|단순한 삑삑 가락', lose='짐|단순한 가락', teok='두 손으로 잡음|공 말고 딴 데도 씀', aww='아쉬움|오락기 소리라 놀이터에 안 맞음', wood='나무 톡|쓸 만함', jjuk='쭈욱 떨어짐|끈끈이 말고도 씀', hwik='줄 휙|쓸 만함', sarak='사락|쓸 만함', tagak='타각|쓸 만함', tin='깡통|쓸 만함', creak='삐걱|톱니 소리라 거침', yay='신남|오락기 소리', gust='바람 훅|낮은 쪽만 있어 답답함', hwak='확|쓸 만함', bite='와삭|과자마다 갈라야 함', shut='쿵 닫힘|쓸 만함', splash='첨벙|쓸 만함', ttak='딱지|종이 느낌이 약함', ttakbig='딱지 세게|종이 느낌이 약함', kung='쿵 넘어짐|쓸 만함', scrape='긁음|쇠랑 나무가 안 갈림', flick='튕김|삑 올라가서 만화 같음', chal='찰칵|쓸 만함', glass='유리구슬|쓸 만함', zip='줄 뽑기|팽이 말고도 씀', flap='펄럭|쓸 만함', dip='물|뽀글거려서 침 바르는 데 안 맞음', jjeok='쩍 붙음|쓸 만함', pusi='치익|쓸 만함', tong='공 통|배구공보다 북 같음', kick='발로 참|쓸 만함', pop='뿅|쓸 만함', thunder='번개|낮은 쪽만 있음', clap='손뼉|쓸 만함', desk='책상 쾅|쓸 만함', boom='펑|쓸 만함', crank='뽑기 손잡이|쓸 만함', blow='후|쓸 만함', chik='칙|쓸 만함', rip='찢어짐|쓸 만함', ppi='삐|호루라기로는 밋밋함', soom='숨|쓸 만함', pusi2='탄산|쓸 만함', boing='말랑 튐|만화 같음', rail='미니카 도는 소리|쓸 만함', roar='포효|괴물보다 엔진 같음', wob='비틀|쓸 만함', simjang='두근|쓸 만함', seal='냉동고 뚜껑|쓸 만함', ppung='뿡|쓸 만함', ppyak='병아리|쓸 만함', clang='쇠 부딪힘|한 가지뿐이라 금방 물림', ppeong='뻥|쓸 만함', pull='팔 젖힘|쓸 만함', stretch='늘어남|쓸 만함', chak='착|쓸 만함', cannon='대포|쓸 만함', ppeok='퍽|쓸 만함', step='이름 없는 소리가 떨어지는 기본값|hit(공책 RPG), cap(인형 뽑기)도 이리로 떨어짐', bip='오락기 삑|초인종, 전화, 오락기', v_me='내 목소리 웅얼|쓸 만함', v_deok='덕배 목소리 웅얼|쓸 만함')
F = dict(Ddak='딱지', Drawing='딱지', Ttakji='딱지', Folding='딱지 접기', Paeng='팽이', Sasin='팽이 청룡', Hak='학종이', Mini='미니카', Jiu='지우개', Alkka='알까기', Morae='모래뺏기', Dalgo='달고나', Ajeossi='달고나', Gong='공기', Muk='묵찌빠', Kkeun='끈끈이', Yoyo='요요', Cha='승부차기', Bi='종이비행기', Mugunghwa='무궁화 꽃', Ojing='오징어', Gyeong='경찰과 도둑', Tte='떼 놀이', Meok='까먹기', Jeom='문방구', Ppop='뽑기', Byeong='빈 병', Chick='병아리', Pocket='주머니', Buri='부리', Rpg='공책 RPG', Jari='놀이 자리', Jit='집, 단지 물건', JitSang='상가 물건', JitMom='엄마 용돈', Bunsik='분식', Bench='평상', IceBox='아이스크림 통', Cabinet='오락기', Banggu='방구차', Inhyung='인형 뽑기', Orak='오락실', Anja='PC방', Dambae='담배 아저씨', Ch='놀이터 기구', ChNol='놀이터 기구', ChNol2='놀이터 기구', ChPul='풀이랑 벌레', ChStub='놀이터 기구', FolkAnim='걸음', Walker='걸음', Toucher='만지기', Loose='굴러다니는 것', Duel='놀이 공통', Noli='놀이 공통', Acting='딱지', Menu='메뉴', Trip='길목')
use = {}
for p in glob.glob(SC + '/**/*.cs', recursive=True):
    b = os.path.basename(p)[:-3]
    if b in ('Sfx', 'Voice', 'DdakTest', 'MatdaeTest', 'NoriTest', 'WalkTest'): continue
    t = open(p, encoding='utf8', errors='replace').read()
    for m in re.findall(r'"([a-z0-9]+)"', t):
        if m in W: use.setdefault(m, {}).setdefault('놀이 뼈대' if os.sep + 'Nori' + os.sep in p else '오락기' if b.startswith('Pan') else F.get(b, b), []).append(1)
lst = sorted(([n, *w.split('|'), sum(len(v) for v in use.get(n, {}).values()), ', '.join(sorted(use.get(n, {}), key=lambda k: -len(use[n][k])))] for n, w in W.items()), key=lambda r: -r[3])
NM = dict(Ddak=('종이 딱지', '종이가 터지는 "딱". 세게 치면 아파트 벽에 부딪혀 돌아옴'), Gomu=('고무 딱지', '말랑한 고무라 찰싹하고 튐. 종이 딱지랑 다르게'), Paeng=('팽이', '톱니 줄이 드르륵 뽑히고 쇠테끼리 챙. 부딪힐 때마다 조금씩 다름'), Jiu=('지우개', '나무 책상 위 고무. 손톱으로 튕기면 톡, 책상이 통'), Kkeun=('끈끈이 손', '젖은 게 쩍 붙고 손목부터 차례로 쩌억 떨어짐'), Cha=('승부차기', '바람 빵빵한 고무공이 뻥. 흙바닥에 통'), Morae=('모래뺏기', '알갱이가 하나하나 굴러 내림'), Dalgo=('달고나', '국자 긁는 소리, 설탕 끓는 소리, 바늘 콕콕, 금 가는 찌직'), Gong=('공기', '플라스틱 공깃돌 속 알맹이가 찰찰'))
# 이어서 듣기. (몇 초에, 이름, 크기, 높이[, 옛 이름, 옛 높이]) 게임에서 부르는 값 그대로
SEQ = dict(
 Ddak=[(0, 'fold', .5, 1.1), (.35, 'pull', .45, 1), (1.1, 'gust', .55, 1.15), (1.24, 'ttak', .9, 1), (1.32, 'flap', .5, 1), (1.85, 'tok', .75, 1.05), (2.7, 'fold', .5, 1), (3.0, 'pull', .45, 1), (3.8, 'gust', .55, 1.15), (3.95, 'ttakbig', 1, 1), (4.05, 'flap', .5, 1), (4.6, 'tok', .75, 1.05), (4.75, 'tok', .4, 1.3)],
 Gomu=[(0, 'fold', .5, 1.1), (.8, 'slap', .6, .9), (.8, 'ttak', .6, 1), (1.05, 'boing', .5, 1.05), (1.3, 'boing', .3, 1.15), (1.55, 'tok', .5, 1.05), (2.5, 'slap', .75, .9), (2.5, 'ttakbig', .75, 1), (2.8, 'boing', .6, .95), (3.1, 'boing', .35, 1.1), (3.35, 'tok', .6, 1.05)],
 Paeng=[(0, 'click', .8, 1), (.5, 'coin', .8, .8), (1.0, 'click', .8, 1), (1.8, 'zip', .7, 1), (2.25, 'tok', .3, 1.3), (2.3, '*spin', .22, 1), (3.0, 'clack', .5, 1), (3.5, 'clang', .55, 1.02), (4.05, 'clang', .85, .92), (4.3, 'scrape', .3, 1), (4.8, 'clang', .6, 1.08), (5.2, 'clang', .95, .9), (6.0, 'wob', .8, 1)],
 Jiu=[(0, 'fold', .3, 1.3), (.6, 'flick', .7, 1), (.66, 'press', .5, .85), (.85, 'boing', .1, 1.8), (.95, 'tok', .35, 1.25), (1.12, 'press', .35, .85), (2.0, 'slap', .7, 1.4), (2.25, 'press', .45, .85), (2.5, 'ttakbig', .6, 1.2), (3.3, 'desk', .7, .8)],
 Kkeun=[(0, 'hwik', .5, 1.12), (.13, 'jjeok', .85, 1), (.14, 'clack', .3, 1.7), (.55, 'jjuk', .5, 1), (.6, 'tok', .4, 1.6), (.85, 'chak', .95, 1), (1.8, 'hwik', .6, 1.3), (1.92, 'jjeok', .95, .93), (2.35, 'jjuk', .6, 1.1), (2.5, 'jjuk', .7, .8), (3.3, 'dip', .4, 1.5)],
 Cha=[(0, 'ppeong', .85, 1), (.6, 'teok', 1, 1), (1.9, 'ppeong', 1, .92), (2.45, 'ppeok', 1, 1), (2.9, 'tong', .6, 1), (3.35, 'tong', .4, 1.03), (3.7, 'tong', .25, .97), (4.7, 'ppeong', .9, .95), (5.2, 'press', .8, .6), (5.5, 'tong', .4, 1)],
 Morae=[(0, 'press', .4, .8), (.3, 'rustle', .42, .74), (1.0, 'press', .3, 1.4), (1.25, 'rustle', .3, .68), (1.9, 'rustle', .4, .8), (2.7, 'tok', .25, 1.3), (3.1, 'whoosh', .5, .6), (3.6, 'tok', .8, .7), (3.65, 'rustle', .5, .8)],
 Dalgo=[(0, 'rustle', .18, 1.7), (.25, 'tok', .06, 1.9), (.5, 'rustle', .18, 1.7), (.7, 'tok', .06, 1.9), (1.0, 'rustle', .18, 1.7), (1.4, 'soda', .4, 1, 'dip', 1.5), (2.5, 'ttak', .9, .8), (2.5, 'tin', .4, .7), (3.5, 'press', .8, .75), (4.2, 'clack', .8, .8)] + [(5.0 + k * .17, 'click', .18, 1.8 + .1 * (k * 7 % 5)) for k in range(9)] + [(6.7, 'geum', .5, 1, 'clack', 1.8)] + [(7.2 + k * .19, 'click', .16, 1.8 + .1 * (k * 3 % 5)) for k in range(4)] + [(8.1, 'kkae', .9, 1, 'ttak', 1.5)],
 Gong=[(0, 'rustle', .3, 1.6), (.8, 'tok', .4, 1.7), (.85, 'whoosh', .18, 1.7), (1.2, 'tok', .45, 1.8), (1.45, 'tok', .6, 1.4), (1.45, 'clap', .28, 1.7), (2.2, 'whoosh', .25, 1.5), (2.7, 'tok', .4, 1.7), (3.2, 'whoosh', .3, 2), (3.75, 'clap', .7, 1.3)])
old = {os.path.basename(p)[:-5] for p in glob.glob(enc + '/old/*.opus')}
FX = []
for g, (nm, wd) in NM.items():
    rows = []
    for (a, n), (cnt, p, f, word) in hyo.ALL.items():
        if a != g: continue
        o = dict(soda=('dip', 1.5), geum=('clack', 1.8), kkae=('ttak', 1.5)).get(n, (n, p)); rows.append([n, word, cnt, p, *o])
    if g == 'Paeng': rows.append(['*spin', '팽이 도는 소리', 1, 1, '', 1])
    if g == 'Kkeun': rows.append(['*stretch', '쭈욱 늘어남', 1, 1, 'stretch', 1])
    FX.append([g, nm, wd, rows, [[*s, *([] if len(s) > 4 else [s[1], s[3]])] for s in SEQ[g]]])
SONG = [['nori', '밖에 나가 놀 때', '「나가 놀자」. 새로 지음. "덕배야 노올자" 부르는 가락에서 시작'], ['noeul', '해 질 무렵 집에 갈 때', '「노을 왈츠」. 웹 버전 때 지은 가락 그대로'], ['hanpan', '놀이가 붙을 때', '「한판 붙자」. 새로 지음. 자진모리장단'], ['win', '이겼을 때', '새로 지음'], ['lose', '졌을 때', '새로 지음'], ['piano', '혼자 걸을 때', '「노을 왈츠」 뒷부분을 느린 피아노로']]
JR = [['super', '은하상가', '냉장고 웅, 지나가는 차, 참새, 멀리서 두부 종, 오락실 문틈으로 새는 소리'], ['mun', '문방구 앞', '애들 떠드는 소리, 앞에 놓인 오락기에서 메달 쏟아짐, 자전거 따르릉'], ['gyo', '교실', '쉬는 시간. 떠드는 소리, 의자 끄는 소리, 분필'], ['nol', '놀이터', '그네 쇠줄, 애들, 나뭇잎, 까치'], ['dan', '은하아파트 단지', '경비 아저씨 빗자루, 후진하는 차, 멀리서 이름 부르는 애'], ['jip', '우리 집', '냉장고, 벽시계, 거실 텔레비전, 압력솥, 부엌 달그락'], ['oh', '은하오락실', '오락기 여섯 대가 저마다 딴 노래, 단추 연타, 동전'], ['pc', '은하 PC방', '본체 도는 소리, 자판, 마우스, 옆자리에서 새는 총소리'], ['maemi', '매미', '7월부터만 위에 겹쳐서 틂']]
S1 = 'https://bbarchives.sen.go.kr/items/show/1838'; S2 = 'https://doi.org/10.13047/KJEE.2018.32.6.698'
GE = [['bell1', '학교 종. 딩동댕동', '서울 학교 종소리 자료에 있는 가락. 웨스트민스터 차임', S1], ['bell2', '학교 종. 엘리제를 위하여', '같은 자료에 있음. 베토벤 악보를 새로 침', S1], ['huijin', '차 후진 멜로디', '엘리제를 위하여가 흔했다고 함. 믿을 만한 자료는 못 찾음', ''], ['beep3', '트럭 후진 삐 소리', '요즘은 거의 이것', ''], ['tofu', '두부 장수 종', '해 질 무렵 리어카나 오토바이로 돎. 어떤 종인지는 못 찾아서 손종으로 짐작', 'https://www.segye.com/newsView/20200113516029'], ['teol', '털매미', '6월 말부터 7월 중순', S2], ['mal', '말매미', '7월 초부터 9월 초. 쏴 하고 길게', S2], ['cham', '참매미', '7월 중순부터 9월 중순. 맴맴맴 매앰', S2], ['broom', '싸리비', '', ''], ['cooker', '압력솥 추', '', ''], ['bike', '자전거 따르릉', '', ''], ['medal', '메달 쏟아짐', '문방구 앞 가위바위보 기계', '']]
MISS = ['오락기, 뽑기 기계의 실제 효과음. 가위바위보 기계에서 "짱껨뽕" 목소리가 났다는 말만 있음. 목소리는 안 넣음', '2002년 PC방 소리를 직접 적은 글. 1998년 지하 PC방 글에 있는 팬, 자판, 라면 봉지 소리를 참고함', '두부 종 치는 박자', '「응답하라」 연주곡 악기랑 빠르기. 아코디언이랑 기타로 한 판이 있다는 것만 확인']
A = {}
for p in glob.glob(enc + '/**/*.opus', recursive=True): A[os.path.relpath(p, enc)[:-5].replace(os.sep, '/')] = base64.b64encode(open(p, 'rb').read()).decode()
need = {f'new/{g}/{r[0]}_{i}' for g, _, _, R_, _ in FX for r in R_ if r[0][0] != '*' for i in range(r[2])} | {f'old/{r[4]}' for g, _, _, R_, _ in FX for r in R_ if r[4]} | {f'old/{r[0]}' for r in lst} | {f'jari/{r[0]}' for r in JR + GE} | {f'ak/{w}_{s[0]}' for w in ('ga', 'na', 'da') for s in SONG if s[0] != 'piano'} | {'ak/na_piano', 'ak/now', 'new/all/spin_0', 'new/all/stretch_0'}
for m in sorted(need - set(A)): print('없음', m)
for m in sorted(set(A) - need): del A[m]
D = json.dumps(dict(song=SONG, fx=FX, jari=JR, geu=GE, miss=MISS, list=lst), ensure_ascii=False, separators=(',', ':')).replace('</', '<\\/')
t = open(os.path.join(H, 'page.html'), encoding='utf8').read().replace('__D__', D).replace('__A__', json.dumps(A, separators=(',', ':')))
open(out, 'w', encoding='utf8', newline='\n').write(t); print(f'소리 {len(A)}개, {os.path.getsize(out) / 1e6:.1f}MB'); print('두 놀이 넘게 쓰는 소리', sum(',' in r[4] for r in lst), '/', len(lst)); [print(*r) for r in lst[:12]]
