"""사람이 만든 동작(Quaternius Universal Animation Library, CC0)을 우리 애들 뼈에 옮겨 적음
blender -b --factory-startup --python dongjak.py      -> Assets/Resources/dongjak.txt
뼈마다 "처음 자세에서 얼마나 돌았나"를 몸 기준으로 적어서 키나 비율이 달라도 그대로 씀. 발은 발목 자리로 적고 게임에서 무릎을 맞춤"""
import bpy, os, math
from mathutils import Vector, Quaternion, Matrix
H = os.path.dirname(os.path.abspath(__file__)); bpy.ops.wm.read_factory_settings(use_empty=True)
# 두 모음이 뼈 이름이 다름
def N1(p): return lambda n: f'DEF-{p}.{n}'
def N2(p): return lambda n: f'{p}_{n.lower()}'
NM1 = dict(hips='DEF-hips', spine='DEF-spine.002', chest='DEF-spine.003', head='DEF-head', upper_arm=N1('upper_arm'), forearm=N1('forearm'), hand=N1('hand'), foot=N1('foot'), thigh=N1('thigh'), shin=N1('shin'))
NM2 = dict(hips='pelvis', spine='spine_02', chest='spine_03', head='Head', upper_arm=N2('upperarm'), forearm=N2('lowerarm'), hand=N2('hand'), foot=N2('foot'), thigh=N2('thigh'), shin=N2('calf'))
SETS = [('ual.glb', NM1, 'Idle_Loop Idle_Talking_Loop Walk_Loop Jog_Fwd_Loop Sprint_Loop Jump_Start Jump_Loop Jump_Land Roll Crouch_Idle_Loop Crouch_Fwd_Loop Push_Loop Hit_Chest Dance_Loop Sitting_Enter Sitting_Idle_Loop Sitting_Exit Interact PickUp_Table Sitting_Talking_Loop Idle_Torch_Loop Spell_Simple_Enter Spell_Simple_Idle_Loop Spell_Simple_Exit Punch_Jab Hit_Head Sword_Idle Sword_Attack Death01 Fixing_Kneeling'.split()),
        ('ual2.glb', NM2, 'Idle_No_Loop Idle_FoldArms_Loop Idle_Rail_Call Idle_Rail_Loop Idle_TalkingPhone_Loop Yes Walk_Carry_Loop Consume Chest_Open OverhandThrow LayToIdle ClimbUp_1m Farm_PlantSeed Hit_Knockback Sword_Block Sword_Dash Sword_Regular_A Sword_Regular_A_Rec Sword_Regular_B Sword_Regular_B_Rec Sword_Regular_C Sword_Heavy_Combo Slide_Start Slide_Loop Slide_Exit'.split())]
out = []
for GLB, NM, CLIPS in SETS:
    bpy.ops.wm.read_factory_settings(use_empty=True)
    bpy.ops.import_scene.gltf(filepath=H + '/dongjak/' + GLB); A = next(o for o in bpy.data.objects if o.type == 'ARMATURE'); sc = bpy.context.scene; FPS = sc.render.fps; print('FPS', FPS)
    # 우리 뼈: (저쪽 뼈, 우리 처음 자세 방향, 저쪽 처음 자세 방향). 방향이 없으면 돌린 만큼 그대로
    S = {'Hips': NM['hips'], 'Spine': NM['spine'], 'Chest': NM['chest'], 'Head': NM['head']}; ALIGN = {}
    sh, el, wr = Vector((.112, .010, .872)), Vector((.150, .024, .735)), Vector((.170, -.018, .612))
    for n, s in (('L', 1), ('R', -1)):
        m = lambda v: Vector((v.x * s, v.y, v.z)); x = Vector((s, 0, 0))
        for b, src, d in (('ArmU', 'upper_arm', el - sh), ('ArmL', 'forearm', wr - el), ('Hand', 'hand', wr - el)): S[b + n] = NM[src](n); ALIGN[b + n] = m(d).rotation_difference(x)
        S['Foot' + n] = NM['foot'](n)
    ORDER = ['Hips', 'Spine', 'Chest', 'Head', 'ArmUL', 'ArmLL', 'HandL', 'ArmUR', 'ArmLR', 'HandR', 'FootL', 'FootR']
    rest = {b.name: b.matrix_local.to_quaternion() for b in A.data.bones}; pos0 = {b.name: b.head_local.copy() for b in A.data.bones}
    LEG = (pos0[NM['thigh']('L')] - pos0[NM['shin']('L')]).length + (pos0[NM['shin']('L')] - pos0[NM['foot']('L')]).length
    U = lambda v: (v.x, v.z, -v.y); UQ = lambda q: (q.x, q.z, -q.y, q.w)
    if not A.animation_data: A.animation_data_create()
    for c in CLIPS:
        act = bpy.data.actions[c]; A.animation_data.action = act
        if hasattr(A.animation_data, 'action_slot') and act.slots: A.animation_data.action_slot = act.slots[0]
        T = act.frame_range[1] / FPS; N = max(2, round(T * 30)); rows = []
        for i in range(N + 1):
            f = act.frame_range[1] * i / N; sc.frame_set(int(f), subframe=f - int(f)); P = A.pose.bones; row = []
            hp = P[NM['hips']].head - pos0[NM['hips']]; row += [v / LEG for v in U(hp)]
            for b in ORDER:
                q = P[S[b]].matrix.to_quaternion() @ rest[S[b]].inverted(); q = q @ ALIGN[b] if b in ALIGN else q; row += UQ(q)
            for n in 'LR':
                hip, kn, an = P[NM['thigh'](n)].head, P[NM['shin'](n)].head, P[NM['foot'](n)].head; row += [v / LEG for v in U(an - pos0[NM['foot'](n)])]
                d = (an - hip).normalized(); k = kn - hip; k = k - d * k.dot(d); row += U(k.normalized() if k.length > .004 else Vector((0, -1, 0)))
            rows.append(row)
        # 디딘 발이 뒤로 가는 빠르기. 이게 제자리에서 뛰는 이 동작의 원래 빠르기
        v = []
        for i in range(N):
            for o in (51, 57):
                a, b = rows[i], rows[i + 1]
                if a[o + 1] < .10 and b[o + 1] < .10 and min(a[52], a[58]) == a[o + 1]: v.append(-(b[o + 2] - a[o + 2]) / (T / N))
        v.sort(); sp = v[len(v) // 2] if v else 0
        print('CLIP', c, 'T %.2f' % T, 'N', N, 'speed(leg/s) %.2f' % sp, 'hipY %.2f..%.2f' % (min(r[1] for r in rows), max(r[1] for r in rows)))
        out.append(f'{c} {N + 1} {T:.4f} {sp:.4f}\n' + '\n'.join(' '.join('%.4f' % x for x in r) for r in rows))
os.makedirs(H + '/../Assets/Resources', exist_ok=True); open(H + '/../Assets/Resources/dongjak.txt', 'w', encoding='utf8', newline='\n').write('\n'.join(out) + '\n')
