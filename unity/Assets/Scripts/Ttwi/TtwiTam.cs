using UnityEngine;

// 놀이터 기구에 붙어서 움직이기(바탕). 기구마다 Tam이 하나씩 있음. 몸통 자리는 Tam이 셈하고, 손발은 잡은 데 못 박아 둠
// 옮겨 탈 때 자세가 튀지 않게, 바뀌는 순간 벌어진 만큼을 적어 뒀다가 짧게 없앰(Ieo)
// 우리 애는 팔이 머리보다 짧아서 곧게 매달리면 봉이 머리를 뚫음. 어깨를 으쓱하고 팔을 조금 늘이고 몸을 살짝 눕혀서 피함
public partial class Ttwigi
{
    public struct In { public Vector3 dir; public Vector2 m; public bool run, down, downP, press, held; }      // dir은 누른 쪽(세상 기준. 안 누르면 0), m은 화면 기준, downP는 Ctrl을 막 누른 순간

    // 손이나 발 하나
    public class Limb
    {
        public Vector3 at, from, to, arc, bar, palm, pole, flat; public float u = 1, sec = .3f, w, want, grip, hold = 1, rad = .017f, speed = 11, lay; public int bb = -1; public Quaternion foot = Quaternion.identity; public bool toe;      // bar는 봉이 뻗은 쪽, palm은 손바닥이 보는 쪽, flat은 봉 위에 얹었을 때 손가락 쪽(lay만큼). toe면 앞꿈치를 거기 댐. bb는 이 뼈에 붙은 자리라는 뜻(배가 눌려 윗몸이 밀리면 손도 같이 감)
        public bool Busy => u < 1;
        public void Go(Vector3 p, float s, Vector3 a) { from = at; to = p; sec = Mathf.Max(.02f, s); u = 0; arc = a; want = 1; }
        public void Put(Vector3 p) { at = from = to = p; u = 1; want = 1; }
        public void Off() { want = 0; }
        public void Set(Vector3 p, bool move = false) { at = from = to = p; arc = Vector3.zero; sec = 1; u = move ? .5f : 1; want = 1; }      // 자리를 장마다 밖에서 줄 때. move면 옮기는 중(손을 폄)
        public void Tick(float dt) { if (u < 1) { u = Mathf.Min(1, u + dt / sec); float k = u * u * (3 - 2 * u); at = Vector3.Lerp(from, to, k) + arc * Mathf.Sin(u * Mathf.PI); } else at = to; w = Mathf.MoveTowards(w, want, dt * speed); grip = Mathf.MoveTowards(grip, want > 0 && u > .82f ? hold : 0, dt * (u < .8f ? 22 : 12)); }
    }

    public void Notja() { foreach (var l in limb) l?.Off(); }
    public abstract class Tam
    {
        public Ttwigi t; public float age, nul; public bool over; public float bank = 99;      // over면 걷는 자세 위에 얹음. bank는 그때 옆으로 기우는 각도
        protected Limb H(int i) => t.limb[i]; protected Limb F(int i) => t.limb[2 + i]; protected Transform T => t.transform; protected static float Sd(int i) => i == 0 ? 1 : -1;
        public virtual void Begin() { }
        public abstract void Tick(In i, float dt);
        public abstract void Pose(Jase p, float dt); public virtual void Mat(float dt) { }
        public virtual void End() { }
        public virtual Vector3 Nun => T.position;      // 카메라가 따라갈 자리(발밑으로 침)
        protected static Vector3 E(float x, float y, float z) => new Vector3(x, y, z); protected static Quaternion Q(float x, float y = 0, float z = 0) => Quaternion.Euler(x, y, z);
        protected void At(Vector3 p, Quaternion q) => T.SetPositionAndRotation(p, q);
        protected void Hips(Vector3 p, Quaternion q) => T.SetPositionAndRotation(p - q * t.hipRest, q);      // 엉덩이를 거기 둠
        protected float HipY => t.hipRest.y; protected static readonly Vector3 Up1 = Vector3.up; protected static Quaternion Look(Vector3 f) => Quaternion.LookRotation(f, Vector3.up); protected static float Flat(Vector3 f) => Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg;
        // 봉 위를 손바닥으로 누름. in_은 손가락 쪽
        protected void Press(int i, Vector3 line, Vector3 in_, float k) { var h = H(i); h.bar = line; h.lay = k; h.flat = Vector3.Slerp(in_, Vector3.down, .22f); h.palm = Vector3.Slerp(in_, Vector3.down, k); }
        protected void Tong(int k, float v = .3f) { t.Ear.pitch = Random.Range(.96f, 1.05f); t.Ear.PlayOneShot(Gigu.Tong(k), v); }
    }
    public Tam tam; readonly Limb[] limb = { new Limb(), new Limb(), new Limb(), new Limb() }; Vector3 nunAt; public Vector3 Nun => tam != null ? tam.Nun : transform.position; AudioSource Ear => ear;
    public bool Tada => tam != null && !tam.over;      // 발이 땅에서 떨어져 있음

    static string Gireum(Tam n) => n switch { TamMilgi or TamTagi => "뺑뺑이", TamBong or TamDol => "목봉", TamGeune or TamDul or TamEop or TamDeung or TamKkok => "그네", TamGureum or TamBakk => "구름사다리", TamByeok => "정글짐", TamBar => "철봉", _ => null };      // 도감에 적을 이름
    // 붙기. 떨어질 땐 Naeri
    public void Ta(Tam n)
    {
        Ieo(); tam?.End(); tam = n; n.t = this; n.age = 0; cc.enabled = false; braking = turning = rising = false; stop = airK = 0; low = false; ground = true; vy = 0; n.Begin(); if (Iyagi.me && Iyagi.me.tt == this && Gireum(n) is string g) Dogam.Norida(g, () => tam != null, 25);
    }
    public void Naeri(Vector3 v, bool feet = false)
    {
        if (tam == null) return; Ieo(); tam.End(); tam = null; foreach (var l in limb) l.Off(); var f = transform.forward; f.y = 0; if (f.sqrMagnitude < .05f) f = transform.up; f.y = 0; transform.rotation = Quaternion.LookRotation(f.normalized);
        cc.enabled = true; vel = new Vector3(v.x, 0, v.z); vy = v.y; v0 = Mathf.Max(.1f, vy); ground = feet; offGround = feet ? 0 : 1; rising = false; took = 1; lastY = transform.position.y; climb = 0; lastSpeed = 0; lastYaw = transform.eulerAngles.y; asked = 9;
    }

    // ── 이어 붙이기 ──
    readonly Quaternion[] last = new Quaternion[16], offQ = new Quaternion[16], now_ = new Quaternion[16]; Vector3 lastHip, offHip; float ieoT = 9, ieoLen = .28f; bool ieoNew; Transform Bone(int i) => i < 12 ? b[i].t : i < 14 ? legU[i - 12].t : legL[i - 14].t; static readonly int[] Order = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 12, 14, 10, 13, 15, 11 };
    public void Ieo(float len = .28f) { ieoNew = true; ieoLen = len; }
    void IeoApply(float dt)
    {
        if (ieoNew) { ieoNew = false; ieoT = 0; for (int i = 0; i < 16; i++) offQ[i] = last[i] * Quaternion.Inverse(Bone(i).rotation); offHip = lastHip - b[0].t.position; if (offHip.magnitude > 1.2f) { ieoT = 9; return; } }
        if (ieoT >= ieoLen) return; ieoT += dt; float k = 1 - Ease(ieoT / ieoLen); if (k <= 0) return; for (int i = 0; i < 16; i++) now_[i] = Bone(i).rotation; b[0].t.position += offHip * k; foreach (int i in Order) Bone(i).rotation = Quaternion.Slerp(Quaternion.identity, offQ[i], k) * now_[i];
    }
    void Last() { for (int i = 0; i < 16; i++) last[i] = Bone(i).rotation; lastHip = b[0].t.position; }

    // ── 뼈에 놓기 ──
    Vector3[] loc; readonly Vector3[] hz = new Vector3[2], hp = new Vector3[2], hs = new Vector3[2]; float armU, armF; readonly float[] giJ = new float[2];
    void Pal0() { loc = new Vector3[12]; for (int i = 4; i < 10; i++) loc[i] = b[i].t.localPosition; for (int i = 0; i < 2; i++) { int o = 4 + 3 * i; var z = (fin[i, 2].pos - b[o + 2].pos).normalized; var side = Vector3.ProjectOnPlane(fin[i, 0].pos - fin[i, 2].pos, z).normalized; hz[i] = z; hp[i] = Vector3.Cross(curl[i], z).normalized; if (Vector3.Dot(fin[i, 3].pos - fin[i, 2].pos, hp[i]) < 0) hp[i] = -hp[i]; hs[i] = side; } armU = (b[5].pos - b[4].pos).magnitude; armF = (b[6].pos - b[5].pos).magnitude; }

    // 다리를 각도로. fwd는 허벅지가 앞으로 든 각도, knee는 무릎 굽힘, wide는 벌림, toe는 발끝 내림
    void Dari(Jase a, int i, float fwd, float knee, float wide = 4, float toe = 28)
    {
        float sd = i == 0 ? 1 : -1; var q = a.q[0] * Quaternion.Euler(0, 0, wide * sd); var th = q * Quaternion.Euler(-fwd, 0, 0); var sh = q * Quaternion.Euler(-fwd + knee, 0, 0); var an = hipRest + a.hip * L + a.q[0] * legRest[i] + th * Vector3.down * thigh + sh * Vector3.down * shin; a.ankle[i] = (an - ankleRest[i]) / L; a.pole[i] = th * Vector3.forward; a.q[Jase.Foot + i] = sh * Quaternion.Euler(toe, 0, 0);
    }
    static Quaternion Aim_(Vector3 to, Vector3 pole, Vector3 from, Vector3 was) => Quaternion.LookRotation(to, pole) * Quaternion.Inverse(Quaternion.LookRotation(from, was));

    readonly Vector3[] mureup = new Vector3[2];      // 무릎이 있던 자리(몸 기준)
    float Ki => transform.lossyScale.y;      // 키가 작게 줄여 놓은 애(덕순이)는 팔다리 길이도 그만큼
    void LegSet(int i, Vector3 an, Quaternion foot, Vector3 pole)
    {
        float ki = Ki, thigh = this.thigh * ki, shin = this.shin * ki, L = this.L * ki; var root = legU[i].t.position; var d = an - root; float far = Mathf.Clamp(d.magnitude, Mathf.Abs(thigh - shin) + .03f * ki, L * .998f); var e = d.normalized; pole = Vector3.ProjectOnPlane(pole, e).normalized; float c = Mathf.Clamp((thigh * thigh + far * far - shin * shin) / (2 * thigh * far), -1, 1); var knee = root + e * (thigh * c) + pole * (thigh * Mathf.Sqrt(1 - c * c)); an = root + e * far;
        legU[i].t.rotation = Aim_(knee - root, pole, thighDir[i], Vector3.forward) * legU[i].rest; legL[i].t.rotation = Aim_(an - knee, pole, shinDir[i], Vector3.forward) * legL[i].rest; b[Jase.Foot + i].t.rotation = foot * b[Jase.Foot + i].rest;
    }

    void TamLate(float dt)
    {
        if (loc == null) Pal0(); idleT += dt; Stand(p); p.hip = Vector3.zero; tam.Pose(p, dt); SonPose(p); var R = transform.rotation; for (int i = 4; i < 10; i++) b[i].t.localPosition = loc[i];
        model.localScale = tam.nul == 0 ? scale0 : Vector3.Scale(scale0, new Vector3(1 - tam.nul * .5f, 1 + tam.nul, 1 - tam.nul * .5f)); b[0].t.SetPositionAndRotation(transform.TransformPoint(hipRest + p.hip * L), R * p.q[0] * b[0].rest); for (int i = 1; i < Jase.Foot; i++) b[i].t.rotation = R * p.q[i] * b[i].rest; tam.Mat(dt);
        for (int i = 0; i < 2; i++) LegSet(i, transform.TransformPoint(ankleRest[i] + p.ankle[i] * L), R * p.q[Jase.Foot + i], R * p.pole[i]);
        Bogi_(dt); Sonbal(dt); if (tuft != null) tuft.t.rotation = R * p.q[3] * Quaternion.Euler(tuftX.To(0, 3.6f, .18f, dt), 0, 0) * tuft.rest; Blink();
    }
    void Blink() { if (mom) return; if (Time.time > blinkAt + .1f) blinkAt = Time.time + Random.Range(1.8f, 4.5f); block.SetFloat("_Blink", Time.time > blinkAt ? 1 : 0); skin.SetPropertyBlock(block); }

    // 이어 붙인 다음 손발을 잡은 데로. 걷는 자세 위에 얹을 때도 이걸 씀
    void Sonbal(float dt)
    {
        if (loc == null) Pal0(); IeoApply(dt); Tteo(); SonJap(dt); for (int i = 0; i < 2; i++) { var f = limb[2 + i]; if (f.w > 0) Bal(i, f); } Pose P0(int i) => limb[i].w > 0 && limb[i].bb >= 0 ? new Pose(b[limb[i].bb].t.position, b[limb[i].bb].t.rotation) : default; Pose p0 = P0(0), p1 = P0(1); Bae(dt); for (int i = 0; i < 2; i++) { mureup[i] = transform.InverseTransformPoint(legL[i].t.position); var l = limb[i]; if (l.w > 0) { if (l.bb >= 0) { var o = i == 0 ? p0 : p1; var q = b[l.bb].t; var r = q.rotation * Quaternion.Inverse(o.rotation); l.at = q.position + r * (l.at - o.position); l.palm = r * l.palm; l.flat = r * l.flat; } Pal(i, l); } Gorak(i, l); } Last();
    }
    // 디딘 발이 엉덩이에 너무 붙으면 무릎이 등 뒤로 넘어감. 모자란 만큼 엉덩이를 발에서 뗌
    void Tteo()
    {
        var mi = Vector3.zero; float s = thigh / .195f * Ki, g = .05f * s; for (int i = 0; i < 2; i++) { var f = limb[2 + i]; if (f.w <= 0) continue; var q = legU[i].t.position - Vector3.Lerp(b[Jase.Foot + i].t.position, Bal0(i, f), Ease(f.w)); float l = q.magnitude, x = .235f * s - l; if (l > .01f && x > -g) mi += q / l * (x > g ? x : (x + g) * (x + g) / (4 * g)); }
        if (mi.sqrMagnitude > 1e-7f) b[0].t.position += mi;
    }
    Vector3 Bal0(int i, Limb l) => l.at - l.foot * new Vector3(0, -ankleRest[i].y, l.toe ? .062f : .02f) * Ki;
    // 무릎을 가슴까지 들면 허벅지가 배 속으로 들어감. 들어가는 만큼 무릎을 바깥으로 벌림. 발은 디딘 데 그대로
    readonly float[] beol = new float[2];
    void Bae(float dt)
    {
        var C = b[2].t.rotation * Quaternion.Inverse(b[2].rest); var In = Quaternion.Inverse(C); for (int i = 0; i < 2; i++)
        {
            float sd = i == 0 ? 1 : -1, want = 0; Vector3 h = legU[i].t.position, k = legL[i].t.position - h, e = (b[Jase.Foot + i].t.position - h).normalized; float s = Vector3.Dot(Vector3.Cross(e, k), C * Vector3.right) * sd >= 0 ? 1 : -1;
            float Out(float a) { var d = In * (Quaternion.AngleAxis(a * s, e) * k) / (thigh * Ki); if (d.y < 0) return 9; float x = (.058f + .195f * d.x * sd) / .182f, z = .195f * d.z / .142f; return x * x + z * z + (1 - Mathf.Clamp01(d.y * 4)); }
            if (tam != null && Vector3.Cross(e, k).magnitude > .02f) { float best = Out(0); for (float a = 6; best < 1 && a <= 78; a += 6) { float q = Out(a); if (q > best) { best = q; want = a; } else break; } } beol[i] = Mathf.Lerp(beol[i], want, 1 - Mathf.Exp(-13 * dt)); if (beol[i] < .5f) continue;
            var f = b[Jase.Foot + i].t; var fr = f.rotation; legU[i].t.rotation = Quaternion.AngleAxis(beol[i] * s, e) * legU[i].t.rotation; f.rotation = Quaternion.AngleAxis(beol[i] * .4f * sd, Vector3.up) * fr;
        }
        // 벌리고도 배가 눌리면 윗몸을 반대쪽으로 기울이고 조금 폄
        float r = Mathf.Clamp01(beol[0] / 50), l = Mathf.Clamp01(beol[1] / 50), m = Mathf.Max(r, l); if (m < .02f) return; Vector3 fw = C * Vector3.forward, rt = C * Vector3.right; for (int n = 1; n <= 2; n++) b[n].t.rotation = Quaternion.AngleAxis(8 * (r - l), fw) * Quaternion.AngleAxis(-5 * m, rt) * b[n].t.rotation; b[3].t.rotation = Quaternion.AngleAxis(-9 * (r - l), fw) * Quaternion.AngleAxis(6 * m, rt) * b[3].t.rotation;
    }
    void Bal(int i, Limb l)
    {
        var an = Bal0(i, l); var from = b[Jase.Foot + i].t; an = Vector3.Lerp(from.position, an, Ease(l.w)); var pole = l.pole.sqrMagnitude > .1f ? l.pole : transform.rotation * p.pole[i]; LegSet(i, an, Quaternion.Slerp(from.rotation * Quaternion.Inverse(b[Jase.Foot + i].rest), l.foot, Ease(l.w)), pole);
    }
    // 팔. 손바닥 가운데가 봉에 닿게 손목 자리를 잡고 팔꿈치를 맞춤
    const float Wr = .046f;
    void Pal(int i, Limb l)
    {
        int o = 4 + 3 * i; float sd = i == 0 ? 1 : -1, w = Ease(l.w), ki = Ki, armU = this.armU * ki, armF = this.armF * ki, wr = Wr * ki; var R = transform.rotation; var up = b[2].t.rotation * Quaternion.Inverse(b[2].rest) * Vector3.up; var S = b[o].t.position; var to = l.at - S; float high = Mathf.Clamp01(Vector3.Dot(to.normalized, up) * 1.3f) * w; S += (up * .052f * high - (b[2].t.rotation * Quaternion.Inverse(b[2].rest) * Vector3.right) * sd * .012f * high) * ki;
        Quaternion fu = b[o].t.rotation, ff = b[o + 1].t.rotation, fh = b[o + 2].t.rotation; var el = l.pole.sqrMagnitude > .1f ? l.pole : R * Vector3.Lerp(new Vector3(.75f * sd, -.65f, -.35f), Vector3.Lerp(new Vector3(.62f * sd, 0, .78f), new Vector3(1.1f * sd, .05f, .30f), l.u < 1 ? Mathf.Sin(l.u * Mathf.PI) : 0), high); var F = (l.at - S).normalized; Vector3 Z = F, N = l.palm, W = l.at, E = S, pl = el; float A = armU, C = armF, s = 0;
        for (int n = 0; n < 3; n++)
        {
            if (l.bar.sqrMagnitude > .1f) { float along = Mathf.Clamp(Vector3.Dot(F, l.bar), -.62f, .62f); Z = (Vector3.ProjectOnPlane(F, l.bar).normalized * Mathf.Sqrt(1 - along * along) + l.bar * along).normalized; if (l.lay > 0) Z = Vector3.Slerp(Z, l.flat, l.lay); N = Vector3.Cross(l.bar, Z).normalized; if (Vector3.Dot(N, l.palm) < 0) N = -N; } else { Z = l.flat.sqrMagnitude > .1f ? l.flat : F; Z = Vector3.ProjectOnPlane(Z, N).normalized; }
            W = l.at - N * (l.rad + .013f) - Z * wr; var d = W - S; float need = d.magnitude / (armU + armF); s = Mathf.Clamp(need / .985f - 1, 0, .34f); A = armU * (1 + s); C = armF * (1 + s); float far = Mathf.Clamp(d.magnitude, Mathf.Abs(A - C) + .02f, (A + C) * .998f); var e = d.normalized; pl = Vector3.ProjectOnPlane(el, e).normalized; float c = Mathf.Clamp((A * A + far * far - C * C) / (2 * A * far), -1, 1); E = S + e * (A * c) + pl * (A * Mathf.Sqrt(1 - c * c)); W = S + e * far; F = (W - E).normalized;
        }
        lack[i] = (l.at - N * (l.rad + .013f) - Z * wr - W).magnitude; var bend = new Vector3(.2f * sd, 0, -1);
        b[o].t.position = Vector3.Lerp(b[o].t.position, S, w); b[o].t.rotation = Quaternion.Slerp(fu, Aim_(E - S, pl, armD[i], bend) * b[o].rest, w); b[o + 1].t.localPosition = loc[o + 1] * (1 + s * w); b[o + 1].t.rotation = Quaternion.Slerp(ff, Aim_(W - E, pl, foreD[i], bend) * b[o + 1].rest, w); b[o + 2].t.localPosition = loc[o + 2] * (1 + s * w);
        b[o + 2].t.rotation = Quaternion.Slerp(fh, Quaternion.LookRotation(Z, N) * Quaternion.Inverse(Quaternion.LookRotation(hz[i], hp[i])) * b[o + 2].rest, w);
    }
    public readonly float[] lack = new float[2];
    // 손가락. 봉이면 끝까지 감고, 아니면 느슨하게
    void Gorak(int i, Limb l)
    {
        float g = l.grip * l.w; if (g <= 0 && tam == null) return; var h = b[6 + 3 * i].t.rotation * Quaternion.Inverse(b[6 + 3 * i].rest); float k = Mathf.Lerp(l.want > 0 && l.u < .8f ? -4 : 24, l.rad > .024f ? 58 : 66, g), k2 = Mathf.Lerp(k * 1.5f, l.rad > .024f ? 128 : 150, g);
        for (int n = 0; n < 5; n++) { if (n == 4) { fin[i, 4].t.rotation = h * Quaternion.FromToRotation(thumbD[i], Vector3.Slerp(thumbOut[i], thumbIn[i], g)) * fin[i, 4].rest; continue; } fin[i, n].t.rotation = h * Quaternion.AngleAxis((n & 1) == 1 ? k2 : k, curl[i]) * fin[i, n].rest; }
    }

    // ── 붙을 데 찾기 ── Space를 누르면 코앞에 있는 것부터. 머리 위에 봉이 있으면 뛰어서 잡고, 공중에서도 Space를 쥐고 있으면 손 닿는 봉을 잡음
    float japT, japW; const float Son = 1.22f, Ttwim = .58f;      // 서서 봉을 쥐는 높이, 뛰는 높이
    bool Jap(In i) { if (Mwo_(i, out var todo) == null || todo == null) return false; todo(); return todo != nop; } static readonly System.Action nop = () => { };
    // 지금 Space를 누르면 할 수 있는 것. 화면 아래 글에 씀
    public string Mwo { get { if (tam != null || !ground) return null; var v = new Vector3(vel.x, 0, vel.z); float w = japW; var s = Mwo_(new In { dir = v.magnitude > .5f ? v.normalized : Vector3.zero }, out _); japW = w; return s; } }
    [System.NonSerialized] public float mijjik;      // 켜지는 순간에 벌써 눌려 있던 Space
    string Mwo_(In i, out System.Action todo)
    {
        System.Action to = null; todo = null; if (!Gigu.Any && !dam || ice || low || hold || ejSit > 0) return null; var me = transform.position; bool go = i.dir.sqrMagnitude > .1f; var f = go ? i.dir.normalized : transform.forward; var v = new Vector3(vel.x, 0, vel.z); japW = 0; float best = 9; string name = null; void Try(string n, float s, System.Action a) { if (s < best) { best = s; name = n; to = a; } }
        foreach (var g in Gigu.geunes)
        {
            if (Mathf.Abs(me.y) > .3f) continue; var d = g.Seat - me; d.y = 0; if (g.nam >= 0) { var no = Vector3.forward * g.namS; var nc = me - new Vector3(g.at.x, me.y, g.at.z); float na = Vector3.Dot(nc, no); if (!g.namMot && !g.mil && na < -.25f && na > -2.4f && Mathf.Abs(nc.x) < .5f && Vector3.Dot(f, no) > .3f) Try("등 밀어 주기", .2f - na * .1f, () => Ta(new TamDeung { g = g })); continue; } if (!g.who) { bool dal = v.magnitude > 2.4f && Vector3.Dot(v.normalized, d.normalized) > .7f; if (dal && d.magnitude < 1.25f && Mathf.Abs(d.x) < .34f) Try("배로 타기", d.magnitude * .5f, () => Ta(new TamEop { g = g })); else if (d.magnitude < .66f) Try("그네 타기", d.magnitude * .7f, () => Ta(new TamGeune { g = g })); continue; }
            if (g.who == this || g.duo || g.who.tam is not TamGeune q || q.Dol) continue; var o = Vector3.forward * q.s; var c = me - new Vector3(g.at.x, me.y, g.at.z); float ap = Vector3.Dot(c, o), yp = Mathf.Abs(c.x); if (!g.mil && ap < -.25f && ap > -2.4f && yp < .5f && Vector3.Dot(f, o) > .3f) Try("등 밀어 주기", .2f - ap * .1f, () => Ta(new TamDeung { g = g })); else if (g.Amp < .40f && d.magnitude < .85f && ap > -.2f) Try("같이 타기", d.magnitude * .5f, () => Ta(new TamDul { g = g }));
        }
        foreach (var b in Gigu.baengs) { var d = me - b.at; float y = Mathf.Abs(d.y); d.y = 0; float r = d.magnitude; if (y < .3f && r > .9f && r < 1.95f && Vector3.Dot(f, -d.normalized) > -.45f) { bool on = b.by != null || b.namMil || go && Vector3.Dot(f, -d.normalized) > .80f && Mathf.Abs(b.w) > .5f; Try(on ? "뺑뺑이 타기" : "뺑뺑이 돌리기", r - 1.2f, () => { if (on) Ta(new TamTagi { b = b }); else Ta(new TamMilgi { b = b }); }); } }
        foreach (var y in Gigu.byeoks) { var d = me - y.o; float a = Vector3.Dot(d, y.n), x = Mathf.Abs(Vector3.Dot(d, y.R)); if (Mathf.Abs(d.y) > .3f || a < .02f || a > .62f || x > y.half + .22f || Vector3.Dot(f, -y.n) < .35f) continue; Try("올라가기", a, () => Ta(new TamByeok { y = y })); }
        foreach (var b in Gigu.bongs) { var d = b.at - me; float y = Mathf.Abs(d.y); d.y = 0; float r = d.magnitude; if (y > .3f || r > .66f) continue; var n = d.normalized; if (v.magnitude > 2 && Vector3.Cross(v.normalized, n).magnitude > .42f && Vector3.Dot(v, n) > -1.6f) Try("봉 잡고 돌기", r, () => Ta(new TamDol { b = b })); else if (Vector3.Dot(f, n) > .3f) Try("봉 타기", r, () => Ta(new TamBong { b = b })); }
        if (go && v.magnitude > 1.3f && best > 5) foreach (var l in Gigu.lows)
        {
            bool alongX = l.w > l.d; var n = alongX ? Vector3.forward : Vector3.right; float half = (alongX ? l.w : l.d) / 2, c = Vector3.Dot(f, n); if (Mathf.Abs(c) < .5f || Mathf.Abs(me.y) > .2f) continue; float t = -Vector3.Dot(me - l.at, n) / c; var hit = me + f * t; float x = Mathf.Abs(alongX ? hit.x - l.at.x : hit.z - l.at.z); if (t < .30f || t > 1.25f || x > half + .02f) continue;
            var end = hit + f * .95f; if (Physics.CheckCapsule(end + Vector3.up * .35f, end + Vector3.up * 1.0f, .20f, ~0, QueryTriggerInteraction.Ignore)) continue; hit.y = me.y; Try("넘기", t, () => Ta(new TamNeom { dir = f, mid = hit, h = l.h, step = !l.tire }));
        }
        if (to == null && dam && DamMwo(me, f, go, v.magnitude, out var td) is { } dn) { todo = td; return dn; }
        if (to != null) { todo = to; return name; }
        if (Wi_(me, me.y + Son + Ttwim, out _, out var bar)) { if (bar != null && bar.a.y < me.y + Son + .10f) { todo = () => Ta(new TamBar { b = bar, n = Vector3.Dot(f, bar.N) >= 0 ? bar.N : -bar.N }); return "매달리기"; } japW = .55f; todo = nop; return "뛰어서 매달리기"; }
        return null;
    }
    // 떨어지다가 올라설 데 높이를 지나면 거기 다시 섬
    bool Dasi(float y0, In i) { var p = transform.position; foreach (var w in Gigu.wis) { if (y0 < w.o.y - .02f || p.y > w.o.y + .02f || w.o.y > dasiY) continue; var q = w.In(p); if (Mathf.Abs(q.x) > w.hx + .05f || Mathf.Abs(q.y) > w.hz + .05f || w.hole > 0 && Mathf.Abs(q.x) < w.hole - .02f && Mathf.Abs(q.y) < w.hole - .02f) continue; float v = -vy; tteoG = 0; dasiY = 99; Ta(Wiro(w)); Sfx.Play(ear, "tok", .12f + .05f * v, 1.2f); return true; } return false; }
    // 머리 위에 잡을 봉이 있나. top은 손이 닿는 높이
    bool Wi_(Vector3 me, float top, out Gigu.Sal sal, out Gigu.Bar bar)
    {
        sal = null; bar = null; foreach (var s in Gigu.sals) { var d = me - s.o; float x = Vector3.Dot(d, s.R), z = Vector3.Dot(d, s.f); if (Mathf.Abs(x) < s.half + .02f && z > .05f && z < s.Len - .05f && s.o.y > me.y + .9f && s.o.y < top) { sal = s; return true; } }
        float best = .34f; foreach (var b in Gigu.bars) { var d = me - b.a; float x = Vector3.Dot(d, b.D), a = Mathf.Abs(Vector3.Dot(d, b.N)); if (x < .12f || x > b.Len - .12f || a > best || b.a.y < me.y + .80f || b.a.y > top) continue; best = a; bar = b; } return bar != null;
    }
    bool JapGong(In i, float dt)
    {
        japT -= dt; japW -= dt; if (!Gigu.Any || ice || japT > 0 || !i.held && japW <= 0) return false; var me = transform.position; if (i.held) foreach (var q in Gigu.bongs) { var d = q.at - me; d.y = 0; if (d.magnitude < .46f && me.y - q.at.y < q.top - 1.2f) { Ta(new TamBong { b = q }); return true; } } float reach = me.y + Son; if (!Wi_(me, reach + .06f, out var s, out var b)) return false; float h = s != null ? s.o.y : b.a.y; if (h < reach - .34f) return false;
        japW = 0; if (s != null) Ta(new TamGureum { s = s }); else Ta(new TamBar { b = b }); return true;
    }
}
