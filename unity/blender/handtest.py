# 손 뼈가 제대로 굽는지 보기. PV=폴더 ./run.sh handtest.py boy
import sys, os; sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import folk; from folk import *; from mathutils import Quaternion
A = args(); w = A[1]; p = A[-1]; reset(); H, C, K, J = getattr(folk, w)(); h = HAND[-1]; W = h['w'].copy(); o = join(w); a = rig(w, J, o); f = Vector((0, -1, 0)); f = (f - h['z'] * f.dot(h['z'])).normalized(); out = f.cross(h['z']) * -1
def bend(n, ax, deg):
    b = a.pose.bones[n]; b.rotation_mode = 'QUATERNION'; R = b.bone.matrix_local.to_3x3(); b.rotation_quaternion = Quaternion(R.inverted() @ ax, math.radians(deg))
SET = {'rest': (0, 0, 0, 0), 'open': (0, -22, -34, -8), 'fist': (0, 58, 74, 34), 'point': (0, 58, 74, 30), 'wrist': (42, 6, 6, 0), 'back': (-42, -10, -10, 0)}
ax = f
for k, (wr, m, e, th) in SET.items():
    bend('HandL', ax, wr); [bend(n + 'L', ax, v) for n, v in (('FinA', m), ('FinB', e), ('IdxA', -18 if k == 'point' else m), ('IdxB', -30 if k == 'point' else e))]; bend('ThumbL', h['z'], -th * 1.2)
    bpy.context.view_layer.update(); c = W + h['z'] * .03; shoot(p.replace('.png', '_' + k + '.png'), c + Vector((-.42, -.34, .10)), c, 22, (420, 420))
