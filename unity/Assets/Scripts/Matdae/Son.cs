using UnityEngine;

// 내 눈 시점에서 보이는 큰 손. 손가락 마디를 하나씩 굽혔다 폄. 모델은 unity/blender/son.py
// 놓는 건 검지 끝 기준: 어디를 치는지만 알려 주면 손이 알아서 그 뒤에 옴
public class Son : MonoBehaviour
{
    // 굽힌 각도. 앞 넷은 검지, 중지, 약지, 새끼(마디 셋씩), 뒤는 엄지 마디 셋
    public class Pose { public Vector3 i, m, r, p, t1, t2, t3; public static Pose Mix(Pose a, Pose b, float u) => new Pose { i = Vector3.LerpUnclamped(a.i, b.i, u), m = Vector3.Lerp(a.m, b.m, u), r = Vector3.Lerp(a.r, b.r, u), p = Vector3.Lerp(a.p, b.p, u), t1 = Vector3.Lerp(a.t1, b.t1, u), t2 = Vector3.Lerp(a.t2, b.t2, u), t3 = Vector3.Lerp(a.t3, b.t3, u) }; }
    public static readonly Pose
        Idle = new Pose { i = new Vector3(30, 34, 16), m = new Vector3(42, 48, 26), r = new Vector3(48, 54, 30), p = new Vector3(48, 52, 30), t1 = new Vector3(4, 4, -6), t2 = new Vector3(0, -10, -12), t3 = new Vector3(0, -6, -10) },
        Hook = new Pose { i = new Vector3(40, 104, 57), m = new Vector3(48, 78, 40), r = new Vector3(56, 84, 44), p = new Vector3(60, 82, 44), t1 = new Vector3(-3, 8, 22), t2 = new Vector3(24, -30, -45), t3 = new Vector3(-3, -30, -44) },
        Full = new Pose { i = new Vector3(50, 107, 60), m = new Vector3(56, 86, 46), r = new Vector3(64, 90, 48), p = new Vector3(68, 88, 48), t1 = new Vector3(-6, 10, 27), t2 = new Vector3(26, -32, -48), t3 = new Vector3(-3, -34, -52) },
        Shot = new Pose { i = new Vector3(14, 12, 5), m = new Vector3(46, 70, 36), r = new Vector3(54, 78, 42), p = new Vector3(58, 78, 42), t1 = new Vector3(2, 4, 4), t2 = new Vector3(4, -12, -20), t3 = new Vector3(0, -10, -14) },
        Point = new Pose { i = new Vector3(30, 16, 8), m = new Vector3(64, 88, 46), r = new Vector3(68, 90, 48), p = new Vector3(68, 88, 48), t1 = new Vector3(6, 2, 10), t2 = new Vector3(10, -16, -30), t3 = new Vector3(0, -14, -24) };

    static readonly string[] names = { "Arm", "Wrist", "I1", "I2", "I3", "M1", "M2", "M3", "R1", "R2", "R3", "P1", "P2", "P3", "T1", "T2", "T3" }; static readonly int[] up = { -1, 0, 1, 2, 3, 1, 5, 6, 1, 8, 9, 1, 11, 12, 1, 14, 15 };
    readonly Transform[] bone = new Transform[17]; readonly Quaternion[] rest = new Quaternion[17], turn = new Quaternion[17]; Vector3 X, Y, Z, tip; Renderer[] skin; [HideInInspector] public float show;
    public float bend = 24;      // 팔뚝이 손보다 바깥으로 꺾인 각도

    void Awake()
    {
        var all = GetComponentsInChildren<Transform>(true); for (int i = 0; i < 17; i++) { bone[i] = System.Array.Find(all, t => t.name == names[i]); rest[i] = Quaternion.Inverse(transform.rotation) * bone[i].rotation; }
        Vector3 At(int i) => transform.InverseTransformPoint(bone[i].position); Y = (At(0) - At(1)).normalized; X = At(2) - At(11); X = (X - Y * Vector3.Dot(X, Y)).normalized; Z = -Vector3.Cross(X, Y); var d = At(4) - At(3); tip = Quaternion.Inverse(rest[4]) * (d.normalized * .0175f * (d.magnitude / .024f)); skin = GetComponentsInChildren<Renderer>(); Hide();
    }
    Quaternion R(Vector3 axis, float a) => Quaternion.AngleAxis(-a, axis);
    void Bend(int first, Vector3 a) { for (int k = 0; k < 3; k++) turn[first + k] = R(X, a[k]); }
    Quaternion Thumb(Vector3 a) => R(X, a.x) * R(Y, a.y) * R(Z, a.z);
    void Set(Pose p)
    {
        turn[0] = R(Z, bend); turn[1] = R(Z, -bend); Bend(2, p.i); Bend(5, p.m); Bend(8, p.r); Bend(11, p.p); turn[14] = Thumb(p.t1); turn[15] = Thumb(p.t2); turn[16] = Thumb(p.t3);
        for (int i = 0; i < 17; i++) { if (up[i] >= 0) turn[i] = turn[up[i]] * turn[i]; bone[i].rotation = transform.rotation * turn[i] * rest[i]; }
    }
    public Vector3 Tip => bone[4].position + bone[4].rotation * tip * transform.lossyScale.x;

    // 편 검지 끝이 at에 닿게 손을 놓고, 손가락은 now 모양으로. dir는 치는 쪽, roll은 엄지 쪽이 들리는 각도, pitch는 손목이 들리는 각도
    public void Put(Vector3 at, Vector3 dir, Pose now, float roll, float pitch, Pose by = null)
    {
        foreach (var r in skin) r.enabled = true; var q = Quaternion.LookRotation(dir, Vector3.up) * Quaternion.Euler(pitch, 0, roll); var own = Quaternion.LookRotation(-Y, Z); transform.rotation = q * Quaternion.Inverse(own); Set(by ?? Shot); transform.position += at - Tip; if (now != (by ?? Shot)) Set(now);
    }
    public void Hide() { foreach (var r in skin) r.enabled = false; }
}
