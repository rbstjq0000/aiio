using UnityEngine;

// 내 눈 시점에서 보이는 큰 손. 손가락 마디를 하나씩 굽혔다 폄. 모델은 unity/blender/son.py
// 놓는 건 검지 끝 기준(Put)이랑 손바닥 기준(Palm) 둘. left를 켜면 왼손: 오른손으로 계산해서 거울에 비춘 걸 그림
public class Son : MonoBehaviour
{
    // 굽힌 각도. 앞 넷은 검지, 중지, 약지, 새끼(마디 셋씩), 뒤는 엄지 마디 셋
    public class Pose { public Vector3 i, m, r, p, t1, t2, t3; public static Pose Mix(Pose a, Pose b, float u) => new Pose { i = Vector3.LerpUnclamped(a.i, b.i, u), m = Vector3.Lerp(a.m, b.m, u), r = Vector3.Lerp(a.r, b.r, u), p = Vector3.Lerp(a.p, b.p, u), t1 = Vector3.Lerp(a.t1, b.t1, u), t2 = Vector3.Lerp(a.t2, b.t2, u), t3 = Vector3.Lerp(a.t3, b.t3, u) }; }
    public static readonly Pose
        Idle = new Pose { i = new Vector3(30, 34, 16), m = new Vector3(42, 48, 26), r = new Vector3(48, 54, 30), p = new Vector3(48, 52, 30), t1 = new Vector3(4, 4, -6), t2 = new Vector3(0, -10, -12), t3 = new Vector3(0, -6, -10) },
        Hook = new Pose { i = new Vector3(40, 104, 57), m = new Vector3(48, 78, 40), r = new Vector3(56, 84, 44), p = new Vector3(60, 82, 44), t1 = new Vector3(-3, 8, 22), t2 = new Vector3(24, -30, -45), t3 = new Vector3(-3, -30, -44) },
        Full = new Pose { i = new Vector3(50, 107, 60), m = new Vector3(56, 86, 46), r = new Vector3(64, 90, 48), p = new Vector3(68, 88, 48), t1 = new Vector3(-6, 10, 27), t2 = new Vector3(26, -32, -48), t3 = new Vector3(-3, -34, -52) },
        Shot = new Pose { i = new Vector3(14, 12, 5), m = new Vector3(46, 70, 36), r = new Vector3(54, 78, 42), p = new Vector3(58, 78, 42), t1 = new Vector3(2, 4, 4), t2 = new Vector3(4, -12, -20), t3 = new Vector3(0, -10, -14) },
        Press = new Pose { i = new Vector3(44, 30, 20), m = new Vector3(66, 88, 46), r = new Vector3(70, 90, 48), p = new Vector3(70, 88, 48), t1 = new Vector3(6, 2, 10), t2 = new Vector3(10, -16, -30), t3 = new Vector3(0, -14, -24) },
        Flat = new Pose { i = new Vector3(5, 7, 4), m = new Vector3(4, 6, 4), r = new Vector3(6, 7, 5), p = new Vector3(8, 9, 6), t1 = new Vector3(4, 4, 6), t2 = new Vector3(0, -6, -8), t3 = new Vector3(0, -4, -6) },
        Cup = new Pose { i = new Vector3(14, 18, 10), m = new Vector3(13, 17, 10), r = new Vector3(15, 18, 11), p = new Vector3(18, 20, 12), t1 = new Vector3(4, 4, 10), t2 = new Vector3(4, -8, -12), t3 = new Vector3(0, -6, -8) },
        Pinch = new Pose { i = new Vector3(34, 30, 16), m = new Vector3(36, 32, 18), r = new Vector3(42, 38, 22), p = new Vector3(48, 44, 26), t1 = new Vector3(18, 6, 20), t2 = new Vector3(22, -14, -20), t3 = new Vector3(0, -10, -14) },
        Grab = new Pose { i = new Vector3(48, 46, 26), m = new Vector3(48, 48, 28), r = new Vector3(52, 50, 30), p = new Vector3(56, 52, 30), t1 = new Vector3(26, 4, 26), t2 = new Vector3(24, -12, -18), t3 = new Vector3(0, -10, -14) },
        Fist = new Pose { i = new Vector3(66, 88, 46), m = new Vector3(66, 90, 48), r = new Vector3(68, 90, 48), p = new Vector3(70, 88, 48), t1 = new Vector3(6, 8, 26), t2 = new Vector3(24, -26, -42), t3 = new Vector3(0, -24, -36) },
        Point = new Pose { i = new Vector3(30, 16, 8), m = new Vector3(64, 88, 46), r = new Vector3(68, 90, 48), p = new Vector3(68, 88, 48), t1 = new Vector3(6, 2, 10), t2 = new Vector3(10, -16, -30), t3 = new Vector3(0, -14, -24) };

    static readonly string[] names = { "Arm", "Wrist", "I1", "I2", "I3", "M1", "M2", "M3", "R1", "R2", "R3", "P1", "P2", "P3", "T1", "T2", "T3", "Sleeve" }; static readonly int[] up = { 1, -1, 1, 2, 3, 1, 5, 6, 1, 8, 9, 1, 11, 12, 1, 14, 15, 0 };
    readonly Transform[] bone = new Transform[18]; readonly Quaternion[] rest = new Quaternion[18], turn = new Quaternion[18]; Vector3 X, Y, Z, tip; Renderer[] skin; [HideInInspector] public float show;
    [HideInInspector] public float bend;      // 안 씀
    public static Transform eye; Vector3 size0; 
    public void Size(float k) { transform.localScale = size0 * k; if (twin) twin.localScale = Vector3.Scale(transform.localScale, new Vector3(-1, 1, 1)); }
    // 팔은 어깨, 팔꿈치, 손목 세 마디. 팔뚝이랑 위팔 길이가 정해져 있어서 팔꿈치가 진짜로 접히고, 다 펴도 모자랄 때만 조금 늘어남
    const float Fore = .164f, Upper = .185f; public float elbow = .55f;      // 팔꿈치가 옆으로 벌어지는 만큼. 0이면 아래로 떨어뜨림
    public Vector3 body = new Vector3(.155f, -.15f, -.07f); Vector3 Shoulder { get { var f = Vector3.ProjectOnPlane(eye.forward + eye.up * .3f, Vector3.up).normalized; var o = eye.right; o.y = 0; o.Normalize(); return M(eye.position + (o * (left ? -body.x : body.x) + Vector3.up * body.y + f * body.z) * transform.lossyScale.y); } } [HideInInspector] public float pull;
    Vector3 Elbow()
    {
        var w = bone[1].position; var s = Shoulder; float k = transform.lossyScale.y, a = Fore * k, b = Upper * k; var d = s - w; float L = Mathf.Max(.02f, d.magnitude); d /= L; pull = Mathf.Max(1, L / ((a + b) * .992f)); a *= pull; b *= pull; L = Mathf.Max(L, Mathf.Abs(a - b) + .01f); float x = Mathf.Clamp((a * a - b * b + L * L) / (2 * L), -a, a), h = Mathf.Sqrt(Mathf.Max(0, a * a - x * x)); var side_ = M(eye.right) * (left ? -1 : 1); side_.y = 0; side_.Normalize();
        // 팔꿈치가 상이나 바닥 밑으로 안 들어가게 옆으로 돌려 올림
        Vector3 At(float u) { var p = Vector3.down * Mathf.Cos(u) + side_ * Mathf.Sin(u); p = Vector3.ProjectOnPlane(p, d); return w + d * x + p.normalized * h; } float lo = Mathf.Atan(elbow), low = w.y + .012f * k; if (At(lo).y < low) { float hi = 2.6f; for (int i = 0; i < 10; i++) { float m = (lo + hi) / 2; if (At(m).y < low) lo = m; else hi = m; } lo = hi; } return At(lo);
    }
    // 손목은 옆으로 side도, 위로 lift도까지만 꺾임. 넘치는 만큼은 손이 팔을 따라 돎. 닿은 자리는 그대로
    public float side = 10, lift = 20; [HideInInspector] public float wrist; public float Far => eye ? Mathf.Min((bone[1].position - M(eye.position)).magnitude, (Tip_ - M(eye.position)).magnitude) : 9;      // 눈에서 손까지
    public bool Shown => skin != null && skin.Length > 0 && skin[0].enabled;
    Quaternion Ease(Quaternion q)
    {
        if (!eye) return q; var a = bone[1].position - Elbow(); var f = q * -Y; Vector3 ah = a, fh = f; ah.y = fh.y = 0; if (ah.magnitude < .03f) return q;
        if (fh.magnitude > .15f) { float d = Vector3.SignedAngle(fh, ah, Vector3.up); q = Quaternion.AngleAxis(d - Mathf.Clamp(d, -side, side), Vector3.up) * q; f = q * -Y; }
        float up = (Mathf.Asin(Mathf.Clamp(f.normalized.y, -1, 1)) - Mathf.Asin(Mathf.Clamp(a.normalized.y, -1, 1))) * Mathf.Rad2Deg, over = up - Mathf.Clamp(up, -26, lift); return Quaternion.AngleAxis(over, Vector3.Cross(Vector3.up, ah).normalized) * q;
    }
    void Limb()
    {
        if (!eye) return; var e = Elbow(); var s = Shoulder; var back = transform.rotation * Y; var d = e - bone[1].position; if (d.sqrMagnitude < .0001f) return; wrist = Vector3.Angle(back, d);
        bone[0].rotation = Quaternion.FromToRotation(back, d.normalized) * transform.rotation * rest[0]; bone[0].localScale = Axis(axis0, pull); var u = s - bone[17].position; bone[17].rotation = Quaternion.FromToRotation(d.normalized, u.normalized) * bone[0].rotation * Quaternion.Inverse(rest[0]) * rest[17];
    }
    static Vector3 Axis(int i, float k) { var v = Vector3.one; v[i] = k; return v; } int axis0;

    // ── 손끝 맞추기 ── 놓은 다음 손가락 배가 at에 닿게 그 손가락만 굽힘. f는 0 검지, 1 중지, 2 약지, 3 새끼, 4 엄지. 원래 모양에서 되도록 덜 벗어남
    readonly float[][] ang = { new float[5], new float[5], new float[5], new float[5], new float[5] }; readonly Vector3[] joint = new Vector3[18], pad = new Vector3[5]; static readonly float[] lo_ = { -12, 0, 0, -14, 0 }, hi_ = { 88, 105, 62, 14, 0 }, lot = { -18, -30, -14, -14, -34 }, hit = { 44, 52, 46, 48, 14 };
    Vector3 Pad(int f, float[] a) { int b = f < 4 ? 2 + f * 3 : 14; Quaternion q; Vector3 p = joint[b]; if (f < 4) { q = R(Z, a[3]) * R(X, a[0]); p += q * (joint[b + 1] - joint[b]); q *= R(X, a[1]); p += q * (joint[b + 2] - joint[b + 1]); q *= R(X, a[2]); } else { q = R(X, a[0]) * R(Y, a[1]) * R(Z, a[2]); p += q * (joint[b + 1] - joint[b]); q *= R(X, a[3]) * thumbR; p += q * (joint[b + 2] - joint[b + 1]); q *= R(Z, a[4]) * thumbR2; } return p + q * (pad[f] - joint[b + 2]); }
    Quaternion thumbR, thumbR2; public float Touch(int f, Vector3 at, float keep = .02f)
    {
        var to = Quaternion.Inverse(transform.rotation) * (M(at) - transform.position) / transform.lossyScale.y; var a = ang[f]; var p = cur; var v = f == 0 ? p.i : f == 1 ? p.m : f == 2 ? p.r : p.p; if (f < 4) { a[0] = v.x; a[1] = v.y; a[2] = v.z; a[3] = 0; a[4] = 0; } else { a[0] = p.t1.x; a[1] = p.t1.y; a[2] = p.t1.z; a[3] = p.t2.x; a[4] = p.t3.z; thumbR = R(Y, p.t2.y) * R(Z, p.t2.z); thumbR2 = R(Y, p.t3.y); }
        var a0 = (float[])a.Clone(); float Cost() { float s = (Pad(f, a) - to).sqrMagnitude * 1e6f; for (int i = 0; i < 5; i++) { float o = (a[i] - a0[i]) * keep; s += o * o; } if (f < 4) { float o = (a[2] - a[1] * .58f) * .035f; s += o * o; } return s; } float c = Cost(), st = 16; for (int n = 0; n < 26 && st > .15f; n++) { bool got = false; for (int i = 0; i < (f < 4 ? 4 : 5); i++) foreach (float g in Way2) { float was = a[i]; a[i] = Mathf.Clamp(was + g * st, f < 4 ? lo_[i] : lot[i], f < 4 ? hi_[i] : hit[i]); float d = Cost(); if (d < c - 1e-5f) { c = d; got = true; break; } a[i] = was; } if (!got) st *= .5f; }
        int b = f < 4 ? 2 + f * 3 : 14; if (f < 4) { turn[b] = R(Z, a[3]) * R(X, a[0]); turn[b + 1] = turn[b] * R(X, a[1]); turn[b + 2] = turn[b + 1] * R(X, a[2]); } else { turn[b] = R(X, a[0]) * R(Y, a[1]) * R(Z, a[2]); turn[b + 1] = turn[b] * R(X, a[3]) * thumbR; turn[b + 2] = turn[b + 1] * R(Z, a[4]) * thumbR2; } for (int i = b; i < b + 3; i++) bone[i].rotation = transform.rotation * turn[i] * rest[i]; Mirror(); return (Pad(f, a) - to).magnitude * transform.lossyScale.y;      // 못 닿은 거리
    }
    static readonly float[] Way2 = { 1, -1 }; Pose cur = Idle;

    public bool left; Transform twin; Transform[] from_, to_;
    void Awake()
    {
        if (left) { left = false; var g = Instantiate(gameObject); left = true; DestroyImmediate(g.GetComponent<Son>()); g.name = name + " 비친 것"; twin = g.transform; twin.localScale = Vector3.Scale(transform.localScale, new Vector3(-1, 1, 1)); }
        var all = GetComponentsInChildren<Transform>(true); for (int i = 0; i < 18; i++) { bone[i] = System.Array.Find(all, t => t.name == names[i]); rest[i] = Quaternion.Inverse(transform.rotation) * bone[i].rotation; }
        Vector3 At(int i) => transform.InverseTransformPoint(bone[i].position); Y = (At(17) - At(1)).normalized; var ax = Quaternion.Inverse(rest[0]) * Y; axis0 = Mathf.Abs(ax.x) > .7f ? 0 : Mathf.Abs(ax.y) > .7f ? 1 : 2; for (int i = 0; i < 18; i++) joint[i] = At(i); size0 = transform.localScale; X = At(2) - At(11); X = (X - Y * Vector3.Dot(X, Y)).normalized; Z = -Vector3.Cross(X, Y); var d = At(4) - At(3); tip = Quaternion.Inverse(rest[4]) * (d.normalized * .0175f * (d.magnitude / .024f)); for (int f = 0; f < 5; f++) { int b = f < 4 ? 4 + f * 3 : 16; var l = (joint[b] - joint[b - 1]).normalized; pad[f] = joint[b] + l * (f < 4 ? .0110f : .0145f) + (f < 4 ? -Z : (-Z * .55f - X * .83f)) * (f < 4 ? .0058f : .0062f); } skin = (twin ? twin : transform).GetComponentsInChildren<Renderer>(true); if (twin) { foreach (var r in GetComponentsInChildren<Renderer>()) r.enabled = false; from_ = GetComponentsInChildren<Transform>(true); to_ = twin.GetComponentsInChildren<Transform>(true); } Hide();
    }
    Quaternion R(Vector3 axis, float a) => Quaternion.AngleAxis(-a, axis);
    void Bend(int first, Vector3 a) { for (int k = 0; k < 3; k++) turn[first + k] = R(X, a[k]); }
    Quaternion Thumb(Vector3 a) => R(X, a.x) * R(Y, a.y) * R(Z, a.z);
    void Set(Pose p)
    {
        cur = p; turn[1] = Quaternion.identity; Bend(2, p.i); Bend(5, p.m); Bend(8, p.r); Bend(11, p.p); turn[14] = Thumb(p.t1); turn[15] = Thumb(p.t2); turn[16] = Thumb(p.t3);
        for (int i = 1; i < 17; i++) { if (up[i] >= 0) turn[i] = turn[up[i]] * turn[i]; bone[i].rotation = transform.rotation * turn[i] * rest[i]; }
    }
    Vector3 M(Vector3 v) => left ? new Vector3(-v.x, v.y, v.z) : v;
    void Mirror() { Limb(); if (!left) return; for (int i = 1; i < from_.Length; i++) { to_[i].localPosition = from_[i].localPosition; to_[i].localRotation = from_[i].localRotation; to_[i].localScale = from_[i].localScale; } var q = transform.rotation; twin.SetPositionAndRotation(M(transform.position), new Quaternion(q.x, -q.y, -q.z, q.w)); }
    Vector3 Tip_ => bone[4].position + bone[4].rotation * tip * transform.lossyScale.x; public Vector3 Tip => M(Tip_);

    // 편 검지 끝이 at에 닿게 손을 놓고, 손가락은 now 모양으로. dir는 치는 쪽, roll은 엄지 쪽이 들리는 각도, pitch는 손목이 들리는 각도
    public System.Action<Vector3> ghost;      // 등 뒤 시점. 큰 손은 안 그리고 내 몸이 거기로 손을 뻗음
    public void Put(Vector3 at, Vector3 dir, Pose now, float roll, float pitch, Pose by = null)
    {
        if (ghost != null) { ghost(at); return; }
        at = M(at); dir = M(dir); foreach (var r in skin) r.enabled = true; var q = Quaternion.LookRotation(dir, Vector3.up) * Quaternion.Euler(pitch, 0, roll) * Quaternion.Inverse(Quaternion.LookRotation(-Y, Z));
        for (int i = 0; i < 4; i++) { transform.rotation = q; Set(by ?? Shot); transform.position += at - Tip_; if (i < 3) q = Ease(q); } if (now != (by ?? Shot)) Set(now); Mirror();
    }
    // 손바닥 한가운데가 at에 오게. fingers는 손가락이 뻗는 쪽, back은 손등이 보는 쪽
    public void Palm(Vector3 at, Vector3 fingers, Vector3 back, Pose now) { if (ghost != null) { ghost(at); return; } at = M(at); foreach (var r in skin) r.enabled = true; var q = Quaternion.LookRotation(M(fingers), M(back)) * Quaternion.Inverse(Quaternion.LookRotation(-Y, Z)); for (int i = 0; i < 4; i++) { transform.rotation = q; Set(now); transform.position += at - Vector3.Lerp(bone[1].position, bone[5].position, .75f); if (i < 3) q = Ease(q); } Mirror(); }
    // 내 눈 켜기. 내 몸은 안 보이고 큰 손만 보임
    public static void View(Acting me, DdakCam cam, bool on, params Son[] hands) { eye = cam.transform; if (on) cam.keep.Clear(); foreach (var m in me.GetComponentsInChildren<Renderer>()) if (m is SkinnedMeshRenderer) m.enabled = !on; if (!on) { foreach (var h in hands) if (h) h.Hide(); cam.Cut(); } cam.GetComponent<Camera>().nearClipPlane = on ? .02f : .08f; }
    public void Hide() { foreach (var r in skin) r.enabled = false; }
}
