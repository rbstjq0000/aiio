# 달고나 아저씨 얼굴. 눈가 주름에 듬성듬성 수염, 사람 좋은 웃음. python -X utf8 ajeo_face.py
from faces import *
import random


def ajeo(m='F', to='ajeo'):
    f = Face(); LN, HR = '#8a4a32', '#2f2723'; R = random.Random(5)
    for s in (-1, 1):
        f.ell((s * 66, 56), 17, 10, '#d4694c', a=110, blur=5); x = s * 38
        if m == 'B': arch(f, x, 80, 11, -3.8)
        elif m == 'F1': arch(f, x, 77, 13, 7.6, 4.6)
        elif m == 'F2': f.ell((x, 82), 11, 11.5, '#fffaf0'); f.line([(x + math.cos(i / 20 * math.tau) * 11, 82 + math.sin(i / 20 * math.tau) * 11.5) for i in range(21)], 1.8, INK); f.ell((x, 82), 4.6, 5.4, INK)
        else: dot(f, x, 79, 5.8, 6.4); f.line([(x - 12, 84.6 + s * 1.6), (x, 87.4), (x + 12, 84.6 - s * 1.6)], 2.5, INK); f.line([(x - 8, 68), (x, 66), (x + 8, 68)], 1.3, LN)
        f.line([(s * 18, 99), (s * 37, 104), (s * 58, 99)], lambda t: 2.6 + 4.8 * math.sin(max(.05, min(.95, t)) * math.pi) ** .55, HR)
        for a, b in ((85, 90), (79, 79), (73, 68)): f.line([(s * 60, a), (s * 69, b)], 1.4, LN)
        f.line([(s * 31, 53), (s * 38, 43), (s * 36, 32)], 1.7, LN)
    for i in range(210):      # 수염 자국
        a = R.uniform(-.62, 1.62) * math.pi; r = R.uniform(.72, 1.12); x, z = math.cos(a) * 50 * r, 34 + math.sin(a) * 26 * r
        if z < 52 and abs(x) < 58: f.ell((x, z), .75, .95, '#5a4338', a=150)
    f.line([(-11, 68), (-13, 59), (0, 54), (13, 59), (11, 68)], 2.1, LN)
    if m == 'F1': mouth(f, [(-28, 42), (0, 35), (28, 42), (20, 22), (0, 14), (-20, 22)], 8, 8)
    elif m == 'F2': mouth(f, [(0, 40), (10, 36), (11, 24), (0, 17), (-11, 24), (-10, 36)], 0, 5)
    else: f.line([(-24, 37), (-10, 31), (8, 31), (24, 38)], lambda t: 1.8 + 1.8 * math.sin(t * math.pi), LIP)
    f.save(to + '_' + m)


def ajum(m='F', to='ajeo4', lip='#c8382e'):
    """분식집 아주머니. 얇은 눈썹, 볼연지, 진한 입술"""
    f = Face(); LN, HR = '#9a5238', '#3a2620'
    for s in (-1, 1):
        f.ell((s * 62, 54), 19, 12, '#e8705a', a=130, blur=6); x = s * 37
        if m == 'B': arch(f, x, 78, 11, -3.8)
        elif m == 'F1': arch(f, x, 75, 13, 7.6, 4.6)
        elif m == 'F2': f.ell((x, 80), 11, 12, '#fffaf0'); f.line([(x + math.cos(i / 20 * math.tau) * 11, 80 + math.sin(i / 20 * math.tau) * 12) for i in range(21)], 1.8, INK); f.ell((x, 80), 5, 6, INK)
        else: dot(f, x, 77, 6.2, 7.4); f.line([(x - 12, 83), (x, 87.5), (x + 12, 83)], 2.6, INK); f.line([(x + s * 11, 84), (x + s * 17, 89)], 2.0, INK)
        f.line([(s * 20, 101), (s * 38, 107), (s * 56, 100)], lambda t: 1.6 + 1.8 * math.sin(max(.05, min(.95, t)) * math.pi), HR); f.line([(s * 30, 50), (s * 36, 42), (s * 35, 34)], 1.4, LN)
    f.line([(-8, 60), (0, 56), (8, 60)], 2.0, LN)
    if m == 'F1': mouth(f, [(-26, 42), (0, 36), (26, 42), (19, 22), (0, 15), (-19, 22)], 8, 8)
    elif m == 'F2': mouth(f, [(0, 40), (10, 36), (11, 24), (0, 17), (-11, 24), (-10, 36)], 0, 5)
    else: f.line([(-20, 37), (-7, 31), (7, 31), (20, 37)], lambda t: 2.4 + 3.2 * math.sin(t * math.pi), lip)
    f.save(to + '_' + m)


def sam(m='F'):
    """담임 선생님. 안경 너머로 가만히 보는 눈, 숱 많은 눈썹, 옅은 팔자 주름. F2는 노려봄"""
    f = Face(); LN, HR = '#94553a', '#2c2522'
    for s in (-1, 1):
        f.ell((s * 64, 54), 17, 10, '#dd7c5a', a=70, blur=6); x = s * 38
        if m == 'B': arch(f, x, 78, 11, -3.4)
        elif m == 'F1': arch(f, x, 76, 12, 6.4, 4.0)
        elif m == 'F2': dot(f, x + s * -2, 77, 5.4, 5.4); f.line([(x - 13, 84 + s * 3), (x, 84.5), (x + 13, 84 - s * 3)], 3.2, INK)
        else: dot(f, x, 78, 5.4, 6.4); f.line([(x - 12, 85), (x, 87), (x + 12, 85)], 2.6, INK)
        d = 5 if m == 'F2' else 0; f.line([(s * 18, 101 - d * 1.6), (s * 36, 105), (s * 58, 100 + d * .4)], lambda t: 3.0 + 4.2 * math.sin(max(.05, min(.95, t)) * math.pi) ** .6, HR); f.line([(s * 27, 53), (s * 34, 43), (s * 33, 33)], 1.5, LN)
    f.line([(-9, 60), (0, 55), (9, 60)], 2.0, LN)
    if m == 'F2': [f.line([(s * 5, 104), (s * 4, 96)], 1.6, LN) for s in (-1, 1)]
    if m == 'F1': mouth(f, [(-22, 38), (0, 33), (22, 38), (15, 24), (0, 19), (-15, 24)], 6, 6)
    elif m == 'F2': f.line([(-20, 27), (-8, 32), (8, 32), (20, 27)], lambda t: 2.0 + 1.8 * math.sin(t * math.pi), LIP)
    else: f.line([(-19, 32), (-7, 31), (7, 31), (19, 32)], lambda t: 1.8 + 1.4 * math.sin(t * math.pi), LIP)
    f.save('ajeo5_' + m)


def appa(m='F', to='ajeo6'):
    """우리 아빠. 서른아홉. 짙은 눈썹에 순한 눈. 수염은 깎았음. B 눈 감고 시원함, F1 껄껄, F2 윽"""
    f = Face(); LN, HR = '#a5674a', '#2b211d'; f.ell((0, 30), 47, 25, '#7f7f92', a=46, blur=8)      # 면도한 턱
    for s in (-1, 1):
        f.ell((s * 63, 54), 15, 9, '#e58468', a=70, blur=6); x = s * 37
        if m == 'B': arch(f, x, 76, 12, -4.2, 4.0)
        elif m == 'F1': arch(f, x, 75, 13, 7.6, 4.6)
        elif m == 'F2': f.line([(x - s * 12, 86), (x + s * 9, 78), (x - s * 12, 70)], 4.2, INK)
        else: dot(f, x, 75, 6.0, 6.6); f.line([(x - s * 12, 79.8), (x - s * 1, 82.8), (x + s * 13, 79.4)], lambda t: 1.8 + 2.2 * math.sin(max(.06, min(.94, t)) * math.pi) ** .6, INK)
        d = -5 if m == 'F2' else 4 if m == 'F1' else 0; f.line([(s * 17, 97.5 + d), (s * 38, 102.5 + d * .6), (s * 59, 98.0 - d * .3)], lambda t: 2.6 + 4.2 * math.sin(max(.05, min(.95, t)) * math.pi) ** .6, HR)
    f.line([(3.0, 78), (6.4, 66), (9.8, 58.4), (5.4, 54.4), (-3.4, 54.0)], 1.9, LN)
    if m == 'F1': mouth(f, [(-26, 42), (0, 35.5), (26, 42), (19, 21), (0, 13), (-19, 21)], 8, 8)
    elif m == 'F2': mouth(f, [(-22, 38), (0, 40), (22, 38), (24, 22), (0, 19), (-24, 22)], 22, 0)
    elif m == 'B': mouth(f, [(0, 37), (11, 34), (13, 25), (0, 19), (-13, 25), (-11, 34)], 0, 6)
    else: f.line([(-19, 34.0), (-7, 30.8), (7, 30.8), (19, 35.0)], lambda t: 1.6 + 1.9 * math.sin(t * math.pi), LIP); f.line([(-6, 23.6), (6, 23.6)], 1.4, LN, a=150)
    f.save(to + '_' + m)


def eomma(m='F', to='ajeo11'):
    """우리 엄마. 서른여덟. 눈이 크고 눈꼬리 속눈썹이 올라감. 입술은 옅은 장밋빛. 주름은 안 그림(2026-12-30 사용자: "할머니 할아버지같다"). F 보통, B 눈 감음, F1 웃음, F2 깜짝, F3 한숨, F4 노려봄, F5 버럭"""
    f = Face(); LN, HR, L1, L2, L3 = '#b0694f', '#5b3c2f', '#d97b7c', '#e89c94', '#a5525a'; top = lambda t: 1.3 + 2.6 * math.sin(max(.08, min(.92, t * .82 + .12)) * math.pi) ** .7
    for s in (-1, 1):
        f.ell((s * 58, 54), 16, 10, '#f28478', a=112, blur=6); x = s * 36
        def tail(z=0, k=1): [f.line([(x + s * (10.6 + q * 1.4), 82.6 + z - q * 4.4), (x + s * (16.4 + q * 1.2) , 87.2 * k + 82.6 * (1 - k) + z - q * 5.6)], 1.7, INK) for q in (0, 1)]
        lid = lambda z=0, a=150: f.line([(x - s * 8.5, 88.8 + z), (x + s * .5, 91.6 + z), (x + s * 9.5, 88.8 + z)], 1.2, LN, a=a)
        if m == 'B': arch(f, x, 76, 12, -4.8); [f.line([(x + s * a, 73.8 + b), (x + s * (a + 3.6), 70.6 + b)], 1.6, INK) for a, b in ((7.4, 0), (10.8, 2.0))]
        elif m == 'F1': arch(f, x, 74, 13, 8.6, 4.4); [f.line([(x + s * a, 78.4 + b), (x + s * (a + 4.4), 81.4 + b)], 1.7, INK) for a, b in ((10.4, 0), (12.6, -3.6))]
        elif m == 'F2': f.ell((x, 79), 11.6, 13.4, '#fffaf0'); f.line([(x + math.cos(i / 20 * math.tau) * 11.6, 79 + math.sin(i / 20 * math.tau) * 13.4) for i in range(21)], 1.8, INK); f.ell((x, 79), 5.6, 7.0, INK); f.ell((x - 1.7, 82.0), 1.9, 2.0, '#fffaf0'); tail(3)
        elif m == 'F3': dot(f, x, 73.6, 7.0, 7.4); f.line([(x - s * 12, 79.4), (x, 81.6), (x + s * 13, 76.4)], top, INK); lid(-4.6)
        elif m == 'F4': dot(f, x, 74.6, 7.0, 7.6); f.line([(x - s * 12, 78.4), (x, 81.8), (x + s * 14.4, 86.4)], lambda t: 2.2 + 2.0 * math.sin(max(.06, min(.94, t)) * math.pi), INK); lid(-1.6, 120)
        elif m == 'F5': f.fill([(x - s * 12, 78.4), (x, 85.4), (x + s * 13, 90), (x + s * 9.4, 71), (x - s * 5, 69)], '#fffaf0'); dot(f, x - s * .5, 77.4, 5.8, 6.8); f.line([(x - s * 13, 78.4), (x, 85.2), (x + s * 14.4, 91.4)], 3.8, INK); tail(6)
        else: dot(f, x, 75, 7.6, 9.8); f.line([(x - s * 10.8, 80.2), (x - s * 1.5, 86.0), (x + s * 12.4, 82.2)], top, INK); tail(); lid()
        a, h, c = {'F1': (103, 109.5, 104), 'F2': (109, 117, 110), 'F3': (105, 104, 96), 'F4': (92, 100, 106), 'F5': (91, 101, 109)}.get(m, (103, 107.6, 101.4)); f.line([(s * 19, a), (s * 37, h), (s * 54.5, c)], lambda t: 1.5 + 2.3 * math.sin(max(.05, min(.95, t)) * math.pi), HR)
    f.line([(-4.8, 58.4), (0, 55.6), (4.8, 58.4)], 1.7, LN)
    if m in ('F4', 'F5'): [f.line([(s * 4.2, 101), (s * 3.6, 95)], 1.3, LN, a=190) for s in (-1, 1)]
    if m == 'F1': mouth(f, [(-22, 41), (0, 36.4), (22, 41), (16.5, 24), (0, 17), (-16.5, 24)], 8, 7); f.line([(-23.4, 41.6), (-8, 38.6), (0, 37.4), (8, 38.6), (23.4, 41.6)], 2.0, L1); f.line([(-13, 20.6), (0, 15.8), (13, 20.6)], lambda t: 1.0 + 2.0 * math.sin(t * math.pi), L2)
    elif m == 'F2': mouth(f, [(0, 39), (8.4, 35), (9.2, 26), (0, 19.4), (-9.2, 26), (-8.4, 35)], 0, 5); f.line([(math.cos(i / 20 * math.tau) * 9.6, 29.2 + math.sin(i / 20 * math.tau) * 10.8) for i in range(21)], 1.7, L1)
    elif m == 'F5': mouth(f, [(-19, 44), (0, 46), (19, 44), (23, 28), (13, 15), (0, 13), (-13, 15), (-23, 28)], 8, 9); f.line([(-20, 44.6), (-7, 47.4), (0, 46.6), (7, 47.4), (20, 44.6)], 1.9, L1); f.line([(-14, 13.8), (0, 11.6), (14, 13.8)], lambda t: 1.0 + 1.8 * math.sin(t * math.pi), L2)
    else:
        z0, z1, w = {'F3': (30.0, 32.6, 13), 'F4': (30.6, 33.2, 13.4)}.get(m, (38.6, 32.2, 15.5)); f.fill([(-w, z0), (-5, (z1 if m in ('F', 'B') else max(z0, z1)) + (4.4 if m in ('F', 'B') else 2.6)), (0, (z1 if m in ('F', 'B') else max(z0, z1)) + (3.2 if m in ('F', 'B') else 1.5)), (5, (z1 if m in ('F', 'B') else max(z0, z1)) + (4.4 if m in ('F', 'B') else 2.6)), (w, z0), (6, z1), (0, z1 - .4), (-6, z1)], L1); f.fill([(-w + .8, z0 - .4), (-6, z1), (0, z1 - .4), (6, z1), (w - .8, z0 - .4), (7, min(z0, z1) - 3.4), (0, min(z0, z1) - 4.8), (-7, min(z0, z1) - 3.4)], L2)
        f.line([(-w - 2, z0 + (.6 if m in ('F', 'B') else -.6)), (-6, z1 + .1), (0, z1 - .3), (6, z1 + .1), (w + 2, z0 + (.8 if m in ('F', 'B') else -.6))], lambda t: 1.1 + 1.1 * math.sin(t * math.pi), L3)
    f.save(to + '_' + m)


def hyeong(m='F', to='ajeo16', big=False):
    """동네 중학생 형. F 심드렁, B 눈 감음, F1 비웃음, F2 깜짝, F4 노려봄. big은 눈 작고 눈썹 굵은 큰 형"""
    f = Face(); LN, HR = ('#8f5236', '#241d1a') if big else ('#a5674a', '#33241d'); R = random.Random(21 if big else 4); x0 = 40 if big else 37; r = 5.0 if big else 6.2
    for s in (-1, 1):
        f.ell((s * 63, 52), 16, 9, '#d8765a', a=60, blur=6); x = s * x0
        if m == 'B': arch(f, x, 77, 11, -3.4)
        elif m == 'F1': arch(f, x, 75, 12, 5.8, 4.2)
        elif m == 'F2': f.ell((x, 79), 10.5, 11.5, '#fffaf0'); f.line([(x + math.cos(i / 20 * math.tau) * 10.5, 79 + math.sin(i / 20 * math.tau) * 11.5) for i in range(21)], 1.8, INK); f.ell((x, 79), 4.6, 5.4, INK)
        elif m == 'F4': dot(f, x, 75, r, r - .6); f.line([(x - s * 13, 78), (x, 81), (x + s * 13, 86)], 4.0, INK)
        else: dot(f, x, 75, r, r - .2); f.line([(x - s * 13, 80), (x, 81.5), (x + s * 13, 83)], 3.8, INK); f.line([(x - 8, 66.5), (x, 65), (x + 8, 66.5)], 1.3, LN)
        a, h, c = {'F1': (99, 107, 103), 'F2': (106, 114, 107), 'F4': (90, 100, 106)}.get(m, (97, 102, 101)); lift = 5 if m == 'F' and s > 0 and not big else 0; w0, w1 = (4.0, 5.0) if big else (2.4, 3.6); f.line([(s * 18, a + lift * .4), (s * 38, h + lift), (s * 59, c + lift * .4)], lambda t: w0 + w1 * math.sin(max(.05, min(.95, t)) * math.pi) ** .6, HR)
    for i in range(9 if big else 14):      # 여드름
        s = R.choice((-1, 1)); x, z = (s * R.uniform(44, 72), R.uniform(34, 58)) if i % 3 else (R.uniform(-34, 34), R.uniform(112, 124)); k = R.uniform(1.3, 2.2); f.ell((x, z), k, k, '#d2604c', a=190); f.ell((x - .4, z + .5), k * .35, k * .35, '#f6d2b0', a=200)
    if big:      # 이제 막 나는 콧수염
        for i in range(46): x, z = R.uniform(-22, 22), 45 + R.uniform(-2.6, 2.6); f.ell((x, z), .8, 1.3, '#4a3830', a=120)
    f.line([(-9, 60), (0, 55.6), (9, 60)], 2.0, LN)
    if m == 'F1': mouth(f, [(-20, 36), (0, 33), (24, 42), (18, 26), (0, 22), (-12, 27)], 5, 5)
    elif m == 'F2': mouth(f, [(0, 38), (9, 34), (10, 25), (0, 19), (-10, 25), (-9, 34)], 0, 5)
    elif m == 'F4': f.line([(-17, 28), (-5, 32), (7, 32), (17, 29)], lambda t: 2.2 + 2.0 * math.sin(t * math.pi), LIP)
    elif big: f.line([(-15, 31), (0, 32), (15, 31)], lambda t: 2.2 + 1.8 * math.sin(t * math.pi), LIP)
    else: f.line([(-15, 30), (-3, 31), (9, 33), (18, 37)], lambda t: 1.9 + 1.7 * math.sin(t * math.pi), LIP)
    f.save(to + '_' + m)


if __name__ == '__main__': 
    if 'hyeong' in sys.argv: [os.makedirs(os.path.join(OUT, q), exist_ok=True) for q in ('ajeo16', 'ajeo17')]; [(hyeong(m), hyeong(m, 'ajeo17', True)) for m in ('F', 'B', 'F1', 'F2', 'F4')]; sys.exit()
    if 'eomma' in sys.argv: os.makedirs(os.path.join(OUT, 'ajeo11'), exist_ok=True); [eomma(m) for m in ('F', 'B', 'F1', 'F2', 'F3', 'F4', 'F5')]; sys.exit()
    if 'appa' in sys.argv: [(appa(m), appa(m, 'ajeo7')) for m in ('F', 'B', 'F1', 'F2')]; sys.exit()
    [os.makedirs(os.path.join(OUT, q), exist_ok=True) for q in ('ajeo', 'ajeo4', 'ajeo5', 'ajeo6', 'ajeo7', 'ajeo8', 'ajeo9', 'ajeo10')]; [(ajeo(m), ajeo(m, 'ajeo9'), ajum(m, 'ajeo10', '#b8574a'), ajum(m), sam(m), appa(m), appa(m, 'ajeo7'), ajum(m, 'ajeo8', '#c25a5e')) for m in ('F', 'B', 'F1', 'F2')]
