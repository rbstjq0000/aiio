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
    """엎드린 아빠. 졸린 눈, 하루 지난 수염. B 눈 감고 시원함, F1 껄껄, F2 윽"""
    f = Face(); LN, HR = '#94553a', '#2f2622'; R = random.Random(9)
    for s in (-1, 1):
        f.ell((s * 64, 54), 18, 11, '#dd6f50', a=105, blur=6); x = s * 38
        if m == 'B': arch(f, x, 76, 12, -4.2, 4.0)
        elif m == 'F1': arch(f, x, 75, 13, 7.6, 4.6)
        elif m == 'F2': f.line([(x - s * 12, 86), (x + s * 9, 78), (x - s * 12, 70)], 4.2, INK)
        else: dot(f, x, 75, 6.0, 5.4); f.line([(x - 13, 79.5), (x, 81.5), (x + 13, 79.5)], 3.6, INK); f.line([(x - 9, 66), (x, 64), (x + 9, 66)], 1.4, LN)
        d = -5 if m == 'F2' else 0; f.line([(s * 18, 99 + d), (s * 37, 105), (s * 59, 99 - d * .5)], lambda t: 3.2 + 5.0 * math.sin(max(.05, min(.95, t)) * math.pi) ** .6, HR); f.line([(s * 30, 52), (s * 36, 43), (s * 35, 33)], 1.5, LN)
    for i in range(260):
        a = R.uniform(-.70, 1.70) * math.pi; r = R.uniform(.70, 1.14); x, z = math.cos(a) * 50 * r, 32 + math.sin(a) * 26 * r
        if z < 49 and abs(x) < 58: f.ell((x, z), .70, .90, '#54423c', a=130)
    f.line([(-10, 65), (-12, 58), (0, 53), (12, 58), (10, 65)], 2.1, LN)
    if m == 'F1': mouth(f, [(-28, 42), (0, 35), (28, 42), (20, 20), (0, 12), (-20, 20)], 8, 8)
    elif m == 'F2': mouth(f, [(-22, 38), (0, 40), (22, 38), (24, 22), (0, 19), (-24, 22)], 22, 0)
    elif m == 'B': mouth(f, [(0, 37), (11, 34), (13, 25), (0, 19), (-13, 25), (-11, 34)], 0, 6)
    else: f.line([(-20, 33), (-7, 31), (7, 31), (20, 34)], lambda t: 1.8 + 1.8 * math.sin(t * math.pi), LIP)
    f.save(to + '_' + m)


if __name__ == '__main__': [os.makedirs(os.path.join(OUT, q), exist_ok=True) for q in ('ajeo', 'ajeo4', 'ajeo5', 'ajeo6', 'ajeo7', 'ajeo8', 'ajeo9', 'ajeo10')]; [(ajeo(m), ajeo(m, 'ajeo9'), ajum(m, 'ajeo10', '#b8574a'), ajum(m), sam(m), appa(m), appa(m, 'ajeo7'), ajum(m, 'ajeo8', '#c25a5e')) for m in ('F', 'B', 'F1', 'F2')]
