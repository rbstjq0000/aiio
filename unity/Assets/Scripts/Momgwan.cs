using UnityEngine;

// 온몸 관절이 사람 몸으로 되는 만큼만 꺾이게. 누가 어떤 자세를 시켰든 마지막에 다 여기를 거침(사람마다 하나)
// 허리, 가슴, 목 → 엉덩이, 무릎, 발목 → 어깨, 팔꿈치, 손목 차례. 손이랑 발이 닿아 있던 자리는 그대로 두고 팔꿈치랑 무릎만 돌려서 맞춤
[DefaultExecutionOrder(94)]
public class Momgwan : MonoBehaviour
{
    public static bool kkeo = false;
    // 앞뒤(앞으로 숙임이 +), 옆, 비틀기
    public struct Han { public float ap, dwi, yeop, bi; public Han(float a, float d, float y, float b) { ap = a; dwi = d; yeop = y; bi = b; } }
    public static readonly string[] Ireum = { "허리", "가슴", "목", "엉덩관절", "엉덩관절", "무릎", "무릎", "발목", "발목" };
    public static readonly Han[] Doen = { new Han(48, 22, 28, 34), new Han(48, 22, 28, 36), new Han(48, 48, 38, 78), new Han(34, 150, 64, 62), new Han(34, 150, 64, 62), new Han(156, 5, 30, 34), new Han(156, 5, 30, 34), new Han(56, 42, 28, 32), new Han(56, 42, 28, 32) };
    public const float Jeop = 135, Sonmok = 60, SonmokY = 40, Bitul = 88, Dwi = -.80f, An = 108, Bak = 88;      // 팔꿈치 접기, 손목 꺾기(손바닥이랑 손등 쪽, 엄지랑 새끼 쪽), 손 비틀기, 팔을 등 뒤로, 팔꿈치가 안이랑 바깥으로 도는 만큼

    public Transform[] b = new Transform[10]; public Quaternion[] r = new Quaternion[10]; public readonly Transform[] U = new Transform[2], L = new Transform[2], H = new Transform[2]; public readonly Quaternion[] rU = new Quaternion[2], rL = new Quaternion[2], rH = new Quaternion[2]; Vector3[] t0 = new Vector3[2], s0 = new Vector3[2]; readonly Vector3[] u0 = new Vector3[2], f0 = new Vector3[2], g0 = new Vector3[2], pn0 = new Vector3[2]; readonly float[] bak = new float[2];
    static readonly int[] Eomi = { 0, 1, 2, 0, 0, 4, 5, 6, 7 };      // 관절마다 부모
    public FolkAnim folk;

    public static void On(FolkAnim f) { if (!Application.isPlaying || f.GetComponent<Momgwan>()) return; var m = f.gameObject.AddComponent<Momgwan>(); if (!m.Init(f)) { Destroy(m); return; } f.gameObject.AddComponent<MomgwanD>().m = m; }
    bool Init(FolkAnim f)
    {
        folk = f; var inv = Quaternion.Inverse(transform.rotation); var all = GetComponentsInChildren<Transform>(true); Transform G(string n) { foreach (var x in all) if (x.name == n) return x; return null; } var nm = new[] { "Hips", "Spine", "Chest", "Head", "LegUL", "LegUR", "LegLL", "LegLR", "FootL", "FootR" };
        for (int i = 0; i < 10; i++) { b[i] = G(nm[i]); if (!b[i]) return false; r[i] = inv * b[i].rotation; }
        for (int i = 0; i < 2; i++) { var q = i == 0 ? "L" : "R"; U[i] = G("ArmU" + q); L[i] = G("ArmL" + q); H[i] = G("Hand" + q); if (!U[i] || !L[i] || !H[i]) return false; rU[i] = inv * U[i].rotation; rL[i] = inv * L[i].rotation; rH[i] = inv * H[i].rotation; u0[i] = (inv * (L[i].position - U[i].position)).normalized; f0[i] = (inv * (H[i].position - L[i].position)).normalized; g0[i] = Vector3.Cross(u0[i], Vector3.ProjectOnPlane(Vector3.forward, u0[i])).normalized; Transform ia = G("IdxA" + q), fa = G("FinA" + q); pn0[i] = ia && fa ? Vector3.Cross(inv * (ia.position - fa.position), f0[i]).normalized : g0[i]; }
        for (int i = 0; i < 2; i++) { bak[i] = Mathf.Sign((inv * (b[4 + i].position - b[0].position)).x); t0[i] = (inv * (b[6 + i].position - b[4 + i].position)).normalized; s0[i] = (inv * (b[8 + i].position - b[6 + i].position)).normalized; }
        T = new[] { b[0], b[1], b[2], b[3], b[4], b[5], b[6], b[7], b[8], b[9], U[0], U[1], L[0], L[1], H[0], H[1] }; mj = GetComponent<Momjit>(); return true;
    }

    // 관절 i가 처음 자세에서 얼마나 꺾였나: x 앞뒤, y 비틀기, z 옆
    public Vector3 Gak(int i) { int c = i + 1, p = Eomi[i]; var q = Quaternion.Inverse(b[p].rotation * Quaternion.Inverse(r[p])) * (b[c].rotation * Quaternion.Inverse(r[c])); return Nanum(q); }
    static Vector3 Nanum(Quaternion q)
    {
        if (q.w < 0) q = new Quaternion(-q.x, -q.y, -q.z, -q.w); var tw = new Quaternion(0, q.y, 0, q.w); float m = Mathf.Sqrt(tw.y * tw.y + tw.w * tw.w); if (m < 1e-5f) tw = Quaternion.identity; else { tw.y /= m; tw.w /= m; } var sw = q * Quaternion.Inverse(tw); sw.ToAngleAxis(out float a, out var x); if (a > 180) { a = 360 - a; x = -x; } float t = 2 * Mathf.Atan2(tw.y, tw.w) * Mathf.Rad2Deg; return new Vector3(x.x * a, t, x.z * a);
    }
    static Quaternion Hap(Vector3 g) { var v = new Vector3(g.x, 0, g.z); float a = v.magnitude; return (a > 1e-4f ? Quaternion.AngleAxis(a, v / a) : Quaternion.identity) * Quaternion.AngleAxis(g.y, Vector3.up); }
    public static float Neom(int i, Vector3 g) { var h = Doen[i]; float a = g.x > h.ap ? g.x - h.ap : g.x < -h.dwi ? -h.dwi - g.x : 0, c = Mathf.Max(0, Mathf.Abs(g.z) - h.yeop), d = Mathf.Max(0, Mathf.Abs(g.y) - h.bi); return Mathf.Max(a, Mathf.Max(c, d)); }

    // 엉덩관절: 허벅지가 옆으로, 뒤로 너무 간 만큼이랑 무릎이 앞이 아닌 데를 보는 만큼
    public float Eongdeong(int i)
    {
        var Ci = Quaternion.Inverse(b[0].rotation * Quaternion.Inverse(r[0])); var td = Ci * (b[6 + i].position - b[4 + i].position).normalized; float la = Mathf.Asin(Mathf.Clamp(td.x * bak[i], -1, 1)) * Mathf.Rad2Deg, o = Mathf.Max(la - 74, -la - 40); if (td.z < 0) o = Mathf.Max(o, Mathf.Atan2(-td.z, -td.y) * Mathf.Rad2Deg - 40); var ld = Ci * (b[8 + i].position - b[4 + i].position).normalized; var p = Vector3.ProjectOnPlane(td, ld); if (p.magnitude > .15f && Mathf.Abs(ld.x) < .9f) { var fw = Vector3.Cross(ld, Vector3.right).normalized; float a = An_(p, fw, Vector3.Cross(fw, ld) * bak[i]); o = Mathf.Max(o, (Mathf.Abs(a - Mathf.Clamp(a, -38, 78))) * Mathf.Clamp01((p.magnitude - .15f) / .15f)); } return Mathf.Max(0, o);
    }

    // 팔: 넘친 각도. 0 어깨 뒤, 1 팔꿈치 접힘, 2 팔꿈치 거꾸로, 3 손목 꺾임, 4 손 비틀림
    public void Pal(int i, out float dwi, out float jeop, out float geokku, out float kkeok, out float bi) { var S = U[i].position; Pal_(i, S, L[i].position, H[i].position, H[i].rotation, out dwi, out jeop, out geokku, out kkeok, out bi); }
    void Pal_(int i, Vector3 S, Vector3 E, Vector3 W, Quaternion hr, out float dwi, out float jeop, out float geokku, out float kkeok, out float bi)
    {
        var C = b[2].rotation * Quaternion.Inverse(r[2]); var Ci = Quaternion.Inverse(C); float s = i == 0 ? 1 : -1; var u = Ci * (E - S).normalized; var f = Ci * (W - E).normalized; dwi = Mathf.Max(0, (Dwi - u.z) * 57); float bend = Vector3.Angle(u, f); jeop = Mathf.Max(0, bend - Jeop); geokku = 0;
        if (bend > 14 && u.y < .80f) { var q = Quaternion.FromToRotation(Vector3.down, u); Vector3 fw = q * Vector3.forward, md = q * new Vector3(-s, 0, 0), p = Vector3.ProjectOnPlane(f, u); float a = Mathf.Atan2(Vector3.Dot(p, md), Vector3.Dot(p, fw)) * Mathf.Rad2Deg; geokku = Mathf.Abs(a - Mathf.Clamp(a, -Bak - 80 * Mathf.Clamp01((u.y + .15f) / .6f), An)) * Mathf.Clamp01((bend - 14) / 20) * Mathf.Clamp01((.80f - u.y) / .15f); }
        // 손: 팔뚝을 따라간 자리에서 손목이 얼마나 꺾이고 비틀렸나. 팔뚝 비틀림은 위팔이 접힌 면을 따라감
        var fw_ = C * f; var hd = hr * Quaternion.Inverse(rH[i]) * f0[i]; kkeok = Vector3.Angle(fw_, hd) - Kkeut_(i, fw_, hd, hr); bi = Mathf.Abs(Biteul(i, S, E, W, hr)) - Bitul;
    }
    // 손목이 그쪽으로 꺾일 수 있는 끝. 손바닥이랑 손등 쪽은 많이, 엄지랑 새끼 쪽은 조금
    float Kkeut_(int i, Vector3 f, Vector3 hd, Quaternion hr) { var v = Vector3.ProjectOnPlane(hd, f); if (v.sqrMagnitude < 1e-4f) return Sonmok; float c = Vector3.Dot(v.normalized, Quaternion.FromToRotation(hd, f) * hr * Quaternion.Inverse(rH[i]) * pn0[i]); c *= c; return 1 / Mathf.Sqrt(c / (Sonmok * Sonmok) + Mathf.Max(0, 1 - c) / (SonmokY * SonmokY)); }
    // 어깨에서 손목까지 제일 가까울 때. 이보다 접으면 팔꿈치가 빨대처럼 꺾여 보임. 손목을 옮기는 데는 다 이걸 같이 씀(다르면 서로 밀어서 떨림)
    public static float Dmin(float a, float c) => Mathf.Sqrt(Mathf.Max(0, a * a + c * c + 2 * a * c * Mathf.Cos(Jeop * Mathf.Deg2Rad)));
    // 팔꿈치가 접히는 면에 대고 본 손 비틀림. 곧은 팔이면 위팔 기준
    Vector3 Gyeong(int i, Vector3 u, Vector3 f) => Quaternion.AngleAxis(Hwe(i, u, f), u) * Gyeong0(i, u); Vector3 Gyeong0(int i, Vector3 u) { var C = b[2].rotation * Quaternion.Inverse(r[2]); return Quaternion.FromToRotation(C * u0[i], u) * (C * g0[i]); }      // 팔꿈치가 접히는 축
    // 팔꿈치가 접히는 쪽을 맞추느라 위팔이 제 축으로 돌아야 하는 각도
    float Hwe(int i, Vector3 u, Vector3 f) { float bend = Vector3.Angle(u, f); return bend < 10 ? 0 : Se(Vector3.SignedAngle(Gyeong0(i, u), Vector3.Cross(u, f), u), 120) * Mathf.Clamp01((bend - 10) / 25); }
    static Quaternion Nota2(Vector3 to, Vector3 toAx, Vector3 from, Vector3 fromAx) => Quaternion.LookRotation(to, toAx) * Quaternion.Inverse(Quaternion.LookRotation(from, fromAx));
    float Biteul(int i, Vector3 S, Vector3 E, Vector3 W, Quaternion hr) { var u = (E - S).normalized; var f = (W - E).normalized; return Biteul_(i, f, Nota2(f, Gyeong(i, u, f), f0[i], g0[i]), hr); }
    float Biteul_(int i, Vector3 f, Quaternion F0, Quaternion hr) { var h = hr * Quaternion.Inverse(rH[i]); var h2 = Quaternion.FromToRotation(h * f0[i], f) * h; var q = Quaternion.Inverse(F0) * h2; q.ToAngleAxis(out float a, out var x); if (a > 180) a -= 360; return Vector3.Dot(x, f0[i]) < 0 ? -a : a; }

    // ── 고치기 ──
    Transform[] T; readonly Quaternion[] wasQ = new Quaternion[16], off = new Quaternion[16]; readonly float[] v0 = new float[16], ot = new float[16]; int wasF = -9; Vector3 wasP; static int camF; static Vector3 camP; static Quaternion camR; static bool keok; readonly float[] ph = new float[2]; Momjit mj; const float Ieo = .13f;      // 튄 자세를 이어 주는 시간

    void LateUpdate()
    {
        if (kkeo || Time.deltaTime <= 0) return; var mc = Camera.main; if (mc && camF != Time.frameCount) { camF = Time.frameCount; var c = mc.transform; keok = (c.position - camP).sqrMagnitude > .5f || Quaternion.Angle(c.rotation, camR) > 25; camP = c.position; camR = c.rotation; } if (mc && (mc.transform.position - transform.position).sqrMagnitude > 200) { wasF = -9; return; }
        SonmatAp.Jaseh(T, folk.palm); PalmJeok(); float dt = Mathf.Min(Time.deltaTime, .06f); for (int i = 0; i < 2; i++) { var fr = b[8 + i].rotation; Dari0(i, b[4 + i].position, b[6 + i].position, b[8 + i].position, b[0].rotation * Quaternion.Inverse(r[0])); b[8 + i].rotation = fr; Pal0(i); } Iyeo(dt); var hp = new[] { H[0].position, H[1].position }; var hr = new[] { H[0].rotation, H[1].rotation }; bool moved = false;
        for (int i = 0; i < 3; i++) moved |= Mak(i); for (int i = 0; i < 2; i++) Dari(i); if (moved) for (int i = 0; i < 2; i++) Ppeot(i, hp[i], hr[i]); for (int i = 0; i < 2; i++) { Sonmok_(i, 0, 0); Palkkum(i, dt); }
        for (int i = 0; i < 16; i++) wasQ[i] = T[i].localRotation; wasF = Time.frameCount; wasP = transform.position;
    }
    // 한 장 사이에 확 튄 관절은 앞 장 자세에서 짧게 이어 감. 화면이 바뀌거나 자리를 옮긴 것이면 그대로 둠
    void Iyeo(float dt)
    {
        bool ok = wasF == Time.frameCount - 1 && !keok && (transform.position - wasP).sqrMagnitude < .09f; float sp = Mathf.Max(dt, 1 / 60f); for (int i = 0; i < 16; i++)
        {
            var q = T[i].localRotation; if (!ok) { ot[i] = 0; v0[i] = 0; inQ[i] = q; continue; } float a = Quaternion.Angle(q, inQ[i]), v = a / sp; bool cr = mj && mj.crisp > .5f; if (a > (cr ? 60 : 20) && v > 800 && v0[i] < v * .4f) { off[i] = Quaternion.Inverse(q) * wasQ[i]; ot[i] = Ieo; } v0[i] = v; inQ[i] = q; if (ot[i] > 0) { ot[i] -= dt; float u = Mathf.Clamp01(ot[i] / Ieo); u = u * u * (3 - 2 * u); T[i].localRotation = q * Quaternion.Slerp(Quaternion.identity, off[i], u); }
        }
    }
    readonly Quaternion[] inQ = new Quaternion[16];
    // 허리, 가슴, 목. 넘친 만큼만 되돌림
    bool Mak(int i) { var g = Gak(i); float n = Neom(i, g); if (n < .5f) return false; var h = Doen[i]; g = new Vector3(Mathf.Clamp(g.x, -h.dwi, h.ap), Mathf.Clamp(g.y, -h.bi, h.bi), Mathf.Clamp(g.z, -h.yeop, h.yeop)); int p = Eomi[i], c = i + 1; b[c].rotation = b[p].rotation * Quaternion.Inverse(r[p]) * Hap(g) * r[c]; return true; }
    static float An_(Vector3 v, Vector3 x, Vector3 y) => Mathf.Atan2(Vector3.Dot(v, y), Vector3.Dot(v, x)) * Mathf.Rad2Deg;
    // 다리: 발은 그 자리. 무릎이 뒤나 옆으로 꺾였으면 앞으로 돌리고, 접히는 축에 맞춰 허벅지랑 정강이를 다시 놓음
    readonly float[] mo = new float[2];
    void Dari(int i)
    {
        Transform A = b[4 + i], K = b[6 + i], F = b[8 + i]; var C = b[0].rotation * Quaternion.Inverse(r[0]); var fr = F.rotation; Vector3 S = A.position, k = K.position, f = F.position; var ld = (f - S).normalized; float bend = Vector3.Angle(k - S, f - k); var cl = Quaternion.Inverse(C) * ld;
        if (bend > 12 && Mathf.Abs(cl.x) < .96f)
        {
            var ap = C * Vector3.Cross(cl, Vector3.right).normalized; var out_ = Vector3.Cross(ap, ld) * bak[i]; var p = Vector3.ProjectOnPlane(k - S, ld); float pm = p.magnitude, a = An_(p, ap, out_), so = Mathf.Clamp01((bend - 12) / 16) * Mathf.Clamp01((.96f - Mathf.Abs(cl.x)) / .14f); var Ci = Quaternion.Inverse(C); var on = Vector3.Project(k - S, ld); Vector3 D(float x) => Mathf.Cos(x * Mathf.Deg2Rad) * ap + Mathf.Sin(x * Mathf.Deg2Rad) * out_;
            // 허벅지가 등 뒤로 넘어가거나 가슴을 뚫을 만큼 접히면 무릎을 옆으로 벌림
            float Ko(float x) { var t = Ci * (on + D(x) * pm).normalized; float fl = Mathf.Atan2(t.z, -t.y) * Mathf.Rad2Deg; if (fl < -90) fl += 360; float side = Mathf.Sqrt(Mathf.Max(0, 1 - t.x * t.x)); return (Mathf.Max(0, fl - 138) + Mathf.Max(0, -36 - fl)) * side; }
            float w = Mathf.Clamp(a, -38, 78), c0 = Ko(w); if (c0 > 1) { float best = c0; float w0 = w; for (float x = -38; x <= 88; x += 7) { float c = Ko(x) + Mathf.Abs(x - w0) * .12f + Mathf.Abs(x - w0 - mo[i]) * .06f; if (c < best) { best = c; w = x; } } w = w0 + (mo[i] = wasF < Time.frameCount - 1 || keok ? w - w0 : Mathf.MoveTowards(mo[i], w - w0, 520 * Mathf.Min(Time.deltaTime, .06f))); } else if (Mathf.Abs(mo[i]) > .5f) { mo[i] = Mathf.MoveTowards(mo[i], 0, 520 * Mathf.Min(Time.deltaTime, .06f)); w = Mathf.Clamp(w + mo[i], -38, 88); }
            if (Mathf.Abs(a - w) > 1) k = S + on + Vector3.Slerp(p.normalized, D(w), so).normalized * pm;
        }
        Dari0(i, S, k, f, C); F.rotation = fr; Balmok(i);
    }
    // 허벅지랑 정강이를 무릎이 접히는 축에 맞춰 놓음. 자리는 그대로고 헛도는 것만 없앰
    void Dari0(int i, Vector3 S, Vector3 k, Vector3 f, Quaternion C) { Vector3 td = (k - S).normalized, sd = (f - k).normalized; var ax = Vector3.ProjectOnPlane(C * Vector3.right, td).normalized; if (ax.sqrMagnitude < .5f) ax = C * Vector3.up; float bd = Vector3.Angle(td, sd); if (bd > 10) ax = Vector3.Slerp(ax, Vector3.Cross(td, sd).normalized, Mathf.Clamp01((bd - 10) / 25)); b[4 + i].rotation = Nota2(td, ax, t0[i], Vector3.right) * r[4 + i]; b[6 + i].rotation = Nota2(sd, ax, s0[i], Vector3.right) * r[6 + i]; }
    // 위팔이랑 팔뚝도 같음. 손 비틀림의 반은 팔뚝이 같이 돎(안 하면 손목이 사탕 봉지처럼 꼬임). 위팔도 접히는 쪽으로 반은 돎(안 하면 팔꿈치 살이 다 꼬임)
    void Pal0(int i)
    {
        Vector3 S = U[i].position, E = L[i].position, W = H[i].position; var hr = H[i].rotation; var C = b[2].rotation * Quaternion.Inverse(r[2]); Vector3 u = (E - S).normalized, f = (W - E).normalized; var g = Gyeong(i, u, f); U[i].rotation = Quaternion.AngleAxis(Hwe(i, u, f) * ((E - S).magnitude > .17f ? .35f : .5f), u) * Quaternion.FromToRotation(C * u0[i], u) * C * rU[i]; var F0 = Nota2(f, g, f0[i], g0[i]); float bi = Biteul_(i, f, F0, hr); L[i].rotation = Quaternion.AngleAxis(Se(bi, 110) * .5f, f) * F0 * rL[i]; H[i].rotation = hr;
    }
    static float Se(float a, float m) { float x = Mathf.Abs(a); return Mathf.Sign(a) * (x < m ? x : m * Mathf.Clamp01((180 - x) / (180 - m))); }      // 반 바퀴 근처에서 확 뒤집히지 않게
    void Balmok(int i) { int j = 7 + i; if (Neom(j, Gak(j)) > .5f) Mak(j); }

    // 손목을 w 자리로. 손이 보는 쪽은 hr
    void Ppeot(int i, Vector3 w, Quaternion hr)
    {
        Vector3 S = U[i].position, E = L[i].position, W = H[i].position; float a = (E - S).magnitude, c = (W - E).magnitude; var t = w - S; float m = Mathf.Clamp(t.magnitude, Dmin(a, c), (a + c) * .998f); var td = t.normalized; var pp = Vector3.ProjectOnPlane(E - S, td); if (pp.sqrMagnitude < 1e-8f) pp = Vector3.ProjectOnPlane(-transform.forward - transform.up, td); Nota(i, S, S + td * m, pp.normalized, hr);
    }
    void Nota(int i, Vector3 S, Vector3 W, Vector3 pp, Quaternion hr) { var E = Kkum(i, S, W, pp); U[i].rotation = Quaternion.FromToRotation(L[i].position - S, E - S) * U[i].rotation; L[i].rotation = Quaternion.FromToRotation(H[i].position - L[i].position, W - L[i].position) * L[i].rotation; H[i].rotation = hr; }
    Vector3 Kkum(int i, Vector3 S, Vector3 W, Vector3 pp) { float a = (L[i].position - S).magnitude, c = (H[i].position - L[i].position).magnitude, m = (W - S).magnitude, k = Mathf.Clamp((a * a + m * m - c * c) / (2 * a * m), -1, 1); return S + (W - S) / m * (a * k) + pp * (a * Mathf.Sqrt(1 - k * k)); }

    // 팔꿈치: 손은 그대로 두고 어깨랑 손목을 잇는 금 둘레로 팔꿈치를 돌려서, 팔꿈치랑 손목이 제일 편한 데를 고름
    float Gap(int i, Vector3 S, Vector3 E, Vector3 W, Quaternion hr) { Pal_(i, S, E, W, hr, out float d, out _, out float g, out float k, out float bi); float up = Mathf.Max(0, E.y - Mathf.Max(S.y, W.y)) / (E - S).magnitude; return d * 1.2f + g * 1.2f + Mathf.Max(0, k + 4) + Mathf.Max(0, bi) * .7f + up * 70 + Mathf.Max(Momsok(E), Mathf.Max(Momsok(Vector3.Lerp(E, W, .4f)), Momsok(Vector3.Lerp(E, W, .75f)))) * 900; }
    // 팔이 제 몸통에 얼마나 파묻혔나(미터)
    float Momsok(Vector3 p) { if (at == null) folk.Ppyeo(out _, out _, out at); float sc = transform.lossyScale.x, m = 0; foreach (var q in Sonmat.Tong_) { if (q.b == 3) continue; var bq = b[q.b].rotation * Quaternion.Inverse(r[q.b]); var o = b[q.b].position; Vector3 x = o + bq * (q.a - at[q.b]) * sc, y = o + bq * (q.c - at[q.b]) * sc, d = y - x; float k = d.sqrMagnitude > 1e-8f ? Mathf.Clamp01(Vector3.Dot(p - x, d) / d.sqrMagnitude) : 0; m = Mathf.Max(m, (q.r + .022f) * sc - (p - x - d * k).magnitude); } return m; }
    Vector3[] at;
    public void Palkkum(int i, float dt)
    {
        if ((H[i].position - U[i].position).magnitude < Dmin((L[i].position - U[i].position).magnitude, (H[i].position - L[i].position).magnitude) - .001f) Ppeot(i, H[i].position, H[i].rotation);
        Vector3 S = U[i].position, E = L[i].position, W = H[i].position; var hr = H[i].rotation; var ld = (W - S).normalized; var p = Vector3.ProjectOnPlane(E - S, ld); float to = 0; if (p.magnitude > .012f)
        {
            float c0 = Gap(i, S, E, W, hr); if (c0 > 4) { p.Normalize(); float best = c0; for (int k = 1; k <= 11; k++) foreach (int g in new[] { 1, -1 }) { float a = k * 15 * g; float c = Mathf.Abs(a) * .16f + Mathf.Abs(a - ph[i]) * .10f; if (c >= best) continue; c += Gap(i, S, Kkum(i, S, W, Quaternion.AngleAxis(a, ld) * p), W, hr); if (c < best - .5f) { best = c; to = a; } } for (float st = 7; st > 1.5f; st *= .5f) foreach (int g in new[] { 1, -1 }) { float a = to + st * g; float c = Mathf.Abs(a) * .16f + Mathf.Abs(a - ph[i]) * .10f + Gap(i, S, Kkum(i, S, W, Quaternion.AngleAxis(a, ld) * p), W, hr); if (c < best) { best = c; to = a; } } }
            ph[i] = wasF < Time.frameCount - 1 || keok ? to : Mathf.MoveTowards(ph[i], Mathf.Lerp(ph[i], to, 1 - Mathf.Exp(-18 * dt)), 420 * dt); if (Mathf.Abs(ph[i]) > .3f) Nota(i, S, W, Quaternion.AngleAxis(ph[i], ld) * p.normalized, hr);
        }
        Pal0(i);
        Palm(i);
    }
    public void Matchum(int i) { if (wasF != Time.frameCount) return; if (Gap(i, U[i].position, L[i].position, H[i].position, H[i].rotation) > 6) { if (i == 0) PalmJeok(); float k = ph[i], j = p2[i]; ph[i] = j; Palkkum(i, Time.deltaTime); p2[i] = ph[i]; ph[i] = k; Sonmok_(i, 4, 1); Palm(i); } else p2[i] = 0; } readonly float[] p2 = new float[2];
    // 그래도 남은 손목 꺾임이랑 비틀림. 손바닥 가운데는 제자리에 두고 손목을 옮겨서 폄
    readonly float[] jjok = new float[2];
    readonly Quaternion[] ko = { Quaternion.identity, Quaternion.identity, Quaternion.identity, Quaternion.identity };
    public void Sonmok_(int i, float bom, int beon)
    {
        Vector3 S = U[i].position, E = L[i].position, W = H[i].position; var hr = H[i].rotation; var piv = W + hr * Quaternion.Inverse(rH[i]) * f0[i] * .06f; var q = hr; for (int n = 0; n < 2; n++) { var hd0 = q * Quaternion.Inverse(rH[i]) * f0[i]; var w = piv - hd0 * .06f; var f = (w - E).normalized; float k = Vector3.Angle(f, hd0) - Kkeut_(i, f, hd0, q) - bom, bi = Biteul(i, S, E, w, q), t; if (Mathf.Abs(bi) > 130 && jjok[i] != 0 && Mathf.Sign(bi) != jjok[i]) bi += 360 * jjok[i]; if (n == 0) jjok[i] = Mathf.Abs(bi) > 60 ? Mathf.Sign(bi) : 0; t = Mathf.Abs(bi) - Bitul - bom - 8; if (k > 0) q = Quaternion.RotateTowards(Quaternion.identity, Quaternion.FromToRotation(hd0, f), k) * q; if (t > 0) q = Quaternion.AngleAxis(-Mathf.Sign(bi) * Mathf.Min(t, 230), f) * q; }
        int o = i + beon * 2; var to = q * Quaternion.Inverse(hr); ko[o] = wasF < Time.frameCount - 1 || keok ? to : Quaternion.RotateTowards(ko[o], Quaternion.Slerp(ko[o], to, 1 - Mathf.Exp(-20 * Time.deltaTime)), 500 * Time.deltaTime); if (Quaternion.Angle(ko[o], Quaternion.identity) < .4f) return; q = ko[o] * hr; Ppeot(i, piv - q * Quaternion.Inverse(rH[i]) * f0[i] * .06f, q);
    }
    // 손에 든 것이 매달린 자리(팔뚝에 붙어 있음)를 손에 맞춰 도로 놓음
    Vector3 pp_; Quaternion pq_; int pf; public void PalmJeok() { var p = folk.palm; if (!p) return; pp_ = Quaternion.Inverse(H[0].rotation) * (p.position - H[0].position); pq_ = Quaternion.Inverse(H[0].rotation) * p.rotation; pf = Time.frameCount; }
    void Palm(int i) { if (i == 0 && folk.palm && pf == Time.frameCount) folk.palm.SetPositionAndRotation(H[0].position + H[0].rotation * pp_, H[0].rotation * pq_); }
}

// 손을 물건에 맞춘 다음 한 번 더. 손은 그대로 두고 팔꿈치만
[DefaultExecutionOrder(96)]
public class MomgwanD : MonoBehaviour
{
    public Momgwan m; void LateUpdate() { if (Momgwan.kkeo || !m || Time.deltaTime <= 0) return; for (int i = 0; i < 2; i++) m.Matchum(i); }
}
