# 꾸미는 것(kku.py)을 몸마다 맞추려고 몸통 둘레랑 어깨 높이를 재서 적음. 가슴뼈 기준 미터, X 오른쪽 Y 위 Z 앞
# 뽑기: ./run.sh kku_mom.py boy deok hyun eun bora dong soon min yun chul   다음에 python -X utf8 blender/kku.py (unity 폴더에서)
import sys, os, json; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import folk, kids
from folk import *
who = args()[0]; reset(); H, C, K, J = getattr(folk, who)() if who in ('boy', 'deok') else kids.kid(who); c = Vector(J['Chest'][0]); NY, NA, Y0, DY, NG, DG = 28, 48, -.300, .018, 27, .010
R = [[0.0] * NA for _ in range(NY)]; T = [[-1.0] * NG for _ in range(NG)]
for o in [o for o in bpy.data.objects if o.type == 'MESH']:
    g = {i.index: i.name for i in o.vertex_groups}; P = []
    for v in o.data.vertices: w = {g[x.group]: x.weight for x in v.groups}; q = o.matrix_world @ v.co - c; P.append((-q.x, q.z, -q.y, sum(w.get(k, 0) for k in ('Chest', 'Spine', 'Hips')), w.get('Head', 0), sum(a for k, a in w.items() if k.startswith('ArmU'))))
    E = [tuple(e.vertices) for e in o.data.edges] + [(i, i) for i in range(len(P))]
    for a, b in E:
        n = max(1, int(max(abs(P[a][k] - P[b][k]) for k in range(3)) / .006) + 1) if a != b else 1
        for t in range(n):
            t /= n; x, y, z, mo, he, ar = (P[a][k] + (P[b][k] - P[a][k]) * t for k in range(6))
            if mo > .5:
                i = (y - Y0) / DY; h = int(math.floor(i)); r = math.hypot(x, z); k = int((math.atan2(x, z) / TAU) % 1 * NA) % NA
                for hh in (h, h + 1):
                    if 0 <= hh < NY: R[hh][k] = max(R[hh][k], r)
            if he < .35 and mo + ar + he > .6 and y > -.05:
                i, k = round(x / DG) + NG // 2, round(z / DG) + NG // 2
                if 0 <= i < NG and 0 <= k < NG: T[k][i] = max(T[k][i], y)
for h in range(NY):      # 빈 데는 옆에서
    f = [k for k in range(NA) if R[h][k] > 0]
    for k in range(NA):
        if R[h][k] == 0 and f: R[h][k] = R[h][min(f, key=lambda q: min(abs(q - k), NA - abs(q - k)))]
d = os.path.join(os.path.dirname(os.path.abspath(__file__)), 'img', 'kku'); os.makedirs(d, exist_ok=True); json.dump({'R': [[round(x, 4) for x in r] for r in R], 'T': [[round(x, 4) for x in r] for r in T]}, open(os.path.join(d, who + '.json'), 'w')); print('[kit]', who, 'dwi', round(max(R[h][NA // 2] for h in range(8, 20)), 4), 'yeop', round(max(R[h][NA // 4] for h in range(8, 20)), 4))
