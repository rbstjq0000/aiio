using UnityEngine;

// 몸짓 마무리. FolkAnim이랑 Acting이 자세를 다 잡은 다음에 돌면서 손끝까지 만화영화처럼 다듬음
// 손은 곧게 말고 바깥으로 둥글게 가고, 끝에서 살짝 지나쳤다 돌아옴. 손목은 한 박자 늦게 따라오고, 손가락은 다가갈 때 펴졌다 닿으면 쥠
// 부르는 쪽은 손 자리만 주면 됨. 손가락 모양을 정하고 싶을 때만 Want에 적음
[DefaultExecutionOrder(55)]
public class Momjit : MonoBehaviour
{
    public const float Auto = -1, Open = 0, Easy = .32f, Hold = .62f, Fist = 1;
    [System.NonSerialized] public readonly float[] Want = { Auto, Auto };      // 손가락 쥔 정도. 0번이 자기 오른손
    [System.NonSerialized] public readonly bool[] Point = new bool[2];         // 검지만 폄
    [System.NonSerialized] public readonly float[] Up = new float[2];            // 손목을 젖혀서 손끝이 위, 손바닥이 앞을 보게. 밀 때나 손뼉 맞출 때 1
    [System.NonSerialized] public readonly float[] Cup = new float[2];           // 손바닥을 위로. 받으려고 내민 손
    [System.NonSerialized] public readonly Vector3[] Son = new Vector3[2]; [System.NonSerialized] public readonly float[] SonW = new float[2], Firm = new float[2]; [System.NonSerialized] public readonly bool[] Jip = new bool[2];      // 손바닥이 볼 쪽(몸 기준)이랑 세기, 손목에 힘 준 정도. 손을 안 뻗고 팔만 움직일 때(Sonjit) 씀
    [System.NonSerialized] public float crisp;                                  // 1이면 손을 안 다듬고 준 자리에 바로 댐

    class Arm
    {
        public Transform u, l, h, ia, ib, fa, fb, th; public Quaternion rl, rh, ria, rib, rfa, rfb, rth; public Vector3 fore, grip, tip, nip, z, side, palm;
        public Vector3 p, v, off, vo, bend, bv, pole; public float far, tw, lift, push, cur = .3f, cv, idx = .25f, iv, held, toTip, toNip; public bool fresh = true;
    }
    // 이번에 뻗는 손은 검지로 누름. 손을 거두면 저절로 풀림
    public static void Poke(Component who, int i = 0) { var m = who ? who.GetComponentInChildren<Momjit>() : null; if (m) { m.Point[i] = true; m.poked[i] = 0; } }
    // 빠르게 딱 맞아야 하는 손. 1이면 안 다듬음. 끝나면 0으로 돌릴 것
    public static void Crisp(Component who, float v) { var m = who ? who.GetComponentInChildren<Momjit>() : null; if (m) m.crisp = v; }
    // 엄지랑 검지로 집음. 준 자리가 두 손가락 사이에 옴. 손을 거두면 풀림
    public static void Nip(Component who, int i = 0, bool on = true) { var m = who ? who.GetComponentInChildren<Momjit>() : null; if (m) { m.pinch[i] = on; m.poked[i] = 0; if (on) m.Point[i] = false; } }
    // 주먹 쥐고 엄지만 세움. "여기여기 붙어라" 할 때. 손날이 아래, 엄지가 위로 감
    [System.NonSerialized] public readonly float[] Eomji = new float[2]; public static void Eomji_(Component who, int i, float v) { var m = who ? who.GetComponentInChildren<Momjit>() : null; if (!m) return; m.Eomji[i] = v; m.Want[i] = v > 0 ? 1 : Auto; }
    readonly bool[] pinch = new bool[2]; readonly float[] poked = new float[2]; readonly Arm[] arms = new Arm[2]; FolkAnim folk; Acting act; float seed;
    public Vector3 Hand(int i) => arms[i].h.position + arms[i].h.rotation * Quaternion.Inverse(arms[i].rh) * arms[i].grip;

    // 진짜 손끝이 지금 어디 있나. 순서 55 다음에 볼 것
    Vector3 On_(int i, Vector3 g) => arms[i].h.position + arms[i].h.rotation * Quaternion.Inverse(arms[i].rh) * g; public Vector3 Tip(int i) => On_(i, arms[i].tip); public Vector3 Pinch(int i) => On_(i, arms[i].nip);

    public static bool Edit;      // 에디터에서 자세 사진을 뽑을 때만 켬
    // 처음 자세에서 불러야 함. 손 뼈가 없는 사람이면 안 붙음
    public static void On(FolkAnim f)
    {
        if (!Application.isPlaying && !Edit || f.GetComponent<Momjit>()) return; Transform H = null; foreach (var t in f.GetComponentsInChildren<Transform>(true)) if (t.name == "HandL") H = t; if (!H) return; f.gameObject.AddComponent<Momjit>().Init(f);
    }

    void Init(FolkAnim f)
    {
        folk = f; seed = f.seed * 7.3f; var inv = Quaternion.Inverse(transform.rotation); Transform G(string n) { foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name == n) return t; return null; }
        for (int i = 0; i < 2; i++)
        {
            var s = i == 0 ? "L" : "R"; var a = arms[i] = new Arm { u = G("ArmU" + s), l = G("ArmL" + s), h = G("Hand" + s), ia = G("IdxA" + s), ib = G("IdxB" + s), fa = G("FinA" + s), fb = G("FinB" + s), th = G("Thumb" + s) };
            a.rl = inv * a.l.rotation; a.rh = inv * a.h.rotation; a.ria = inv * a.ia.rotation; a.rib = inv * a.ib.rotation; a.rfa = inv * a.fa.rotation; a.rfb = inv * a.fb.rotation; a.rth = inv * a.th.rotation;
            Vector3 D(Transform x, Transform y) => inv * (y.position - x.position); a.fore = D(a.l, a.h).normalized; a.grip = a.fore * (.028f * transform.lossyScale.x);
            var mid = (a.ia.position + a.fa.position * 3) / 4; a.z = (inv * (mid - a.h.position)).normalized; a.side = Vector3.ProjectOnPlane(D(a.fa, a.ia), a.z).normalized; a.palm = Vector3.Cross(a.side, a.z); if (Vector3.Dot(D(a.fa, a.fb), a.palm) < 0) a.palm = -a.palm;
            float fing = D(a.ia, a.ib).magnitude; a.tip = D(a.h, a.ia) + a.z * (fing * 1.9f); a.nip = D(a.h, a.ia) + a.z * (fing * 1.05f) + a.palm * (fing * .95f);
        }
    }
    void Start() { act = GetComponent<Acting>(); if (folk.palm) folk.palm.SetParent(arms[0].h, true); }

    // 팔이 다 펴지기 조금 전부터 천천히 멈춤. 안 하면 끝에서 팔꿈치가 툭 펴져서 막대기 같음. 모자라는 건 많아야 4mm
    static float Cheoncheon(float d, float len, float b) { float s = b * len, o = d - len + s; if (s <= 0 || o <= 0) return d; float p = Mathf.Min(1, o / (2 * s)) - 1; return len - s * p * p; }
    static float Ss(float x, float a, float b) { float t = Mathf.Clamp01((x - a) / (b - a)); return t * t * (3 - 2 * t); }
    static void Spring(ref float x, ref float v, float to, float hz, float d, float dt) { float o = hz * 2 * Mathf.PI; int n = Mathf.CeilToInt(dt * o / .25f); float h = dt / Mathf.Max(1, n); for (int k = 0; k < n; k++) { v += ((to - x) * o * o - 2 * d * o * v) * h; x += v * h; } }
    static void Spring(ref Vector3 x, ref Vector3 v, Vector3 to, float hz, float d, float dt) { float o = hz * 2 * Mathf.PI; int n = Mathf.CeilToInt(dt * o / .25f); float h = dt / Mathf.Max(1, n); for (int k = 0; k < n; k++) { v += ((to - x) * o * o - 2 * d * o * v) * h; x += v * h; } }

    void LateUpdate() => Step(Mathf.Min(Time.deltaTime, .07f));
    float yaw0; int yawF = -9; public void Step(float dt)
    {
        if (dt <= 0 || folk.hold) { foreach (var a in arms) a.fresh = true; if (folk.hold) return; }
        if (!act) act = GetComponent<Acting>(); var body = transform.rotation; var inv = Quaternion.Inverse(body); var root = transform.position; float sc = transform.lossyScale.x, now = Time.time + seed;
        float dy = yawF == Time.frameCount - 1 ? Mathf.DeltaAngle(yaw0, transform.eulerAngles.y) : 0; yaw0 = transform.eulerAngles.y; yawF = Time.frameCount; if (Mathf.Abs(dy) > 40) dy = 0;      // 몸이 돈 만큼
        bool both = R(0) > .5f && R(1) > .5f && (Aim(0) - Aim(1)).magnitude < .30f * sc;
        for (int i = 0; i < 2; i++)
        {
            var a = arms[i]; float s = i == 0 ? 1 : -1, reach = R(i); Vector3 S = a.u.position, E = a.l.position, W = a.h.position; var ua = E - S; float U = ua.magnitude, F = (W - E).magnitude; var ql = a.l.rotation; var dl = ql * Quaternion.Inverse(a.rl); var C = W + dl * a.grip; var p = inv * (C - root) / sc;
            bool full = i == 0 && folk.palm && Holding(folk.palm);
            // ── 손 자리 ── 갈 데가 확 바뀌면 그 차이를 적어 두고 용수철로 풀어 줌. 다 풀리면 준 자리에 딱 맞음
            if (a.fresh || dt <= 0 || (p - a.p).magnitude > 1.3f) { a.p = p; a.v = a.off = a.vo = a.bend = a.bv = Vector3.zero; a.pole = Vector3.zero; a.fresh = false; }
            else
            {
                var v = (p - a.p) / dt; if ((p - a.p - a.v * dt).magnitude > .022f + 1.5f * dt && v.magnitude > a.v.magnitude * 1.8f + .5f) { a.off += a.p - p; a.vo += a.v; v = Vector3.zero; a.far = a.off.magnitude; }
                else { var dv = v - a.v; if (dv.magnitude > .30f) a.vo -= dv * (reach > .9f && v.magnitude < a.v.magnitude ? .40f : .80f); }
                a.p = p; a.v = v; if (dy != 0 && reach < 1) a.off += Quaternion.Euler(0, -dy * .32f * (1 - reach), 0) * p - p;      // 몸이 돌면 팔은 한 박자 늦게 따라와서 살짝 지나침
                a.vo = Vector3.ClampMagnitude(a.vo, 4); Spring(ref a.off, ref a.vo, Vector3.zero, 3.2f, .70f, dt); a.off = Vector3.ClampMagnitude(a.off, .75f) * (1 - crisp); if (a.off.magnitude < .008f && a.vo.magnitude < .05f) a.far = 0;
            }
            var q = p + a.off; float gone = a.far > .05f ? Mathf.Clamp01(a.off.magnitude / a.far) : 0;
            if (gone > 0) { var o_ = new Vector3(q.x, 0, q.z * .6f + .04f); o_ = (o_.magnitude < .03f ? new Vector3(s, 0, .5f) : o_).normalized; q += (o_ * .8f + Vector3.up * .30f) * (a.far * .17f * 4 * gone * (1 - gone)); }
            // 가는 길에 몸통을 안 뚫게 밀어냄
            var sl = inv * (S - root) / sc; float w = Mathf.Clamp01(a.off.magnitude / .05f) * Ss(q.y, sl.y - .40f, sl.y - .34f) * (1 - Ss(q.y, sl.y - .02f, sl.y + .05f)); if (w > 0) { float e = Mathf.Sqrt(q.x * q.x / (.165f * .165f) + q.z * q.z / (.145f * .145f)); if (e < 1 && e > .05f) { q.x = Mathf.Lerp(q.x, q.x / e, w); q.z = Mathf.Lerp(q.z, q.z / e, w); } }
            C = root + body * (q * sc); var go = a.v + a.vo;
            // ── 어깨 ── 위팔이 30도 넘게 벌어지면 따라 올라가고, 멀리 뻗으면 앞으로 나감
            float len = U + F, h = (q.y - sl.y) * sc / len; var d = C - S; float el_ = Vector3.Angle(ua, body * Vector3.down), oh = .090f * Mathf.Sin(Mathf.Clamp((el_ - 30) / 3, 0, 40) * Mathf.Deg2Rad) * .45f * len / (.274f * sc); a.lift = Mathf.Lerp(a.lift, act && act.shrug > 0 ? .022f * Ss(h, .05f, .9f) : oh, 1 - Mathf.Exp(-10 * dt)); a.push = Mathf.Lerp(a.push, Ss(d.magnitude / len, .80f, 1.05f) * Mathf.Clamp01((inv * d).z / d.magnitude), 1 - Mathf.Exp(-10 * dt));
            S += body * new Vector3(-s * .3f * a.lift, a.lift, .030f * a.push) * sc; d = C - S;
            // ── 팔꿈치 ── 손이 있는 데에 따라 자연스러운 쪽으로. 높으면 옆으로 벌어지고, 가슴 앞을 가로지르면 들림
            var dir = d.normalized; var had = Vector3.ProjectOnPlane(E - S, dir); had = had.sqrMagnitude > 1e-6f ? had.normalized : a.pole.sqrMagnitude > .1f ? body * a.pole : body * new Vector3(s * .5f, -1, -.4f).normalized;
            float cross = Ss(-s * q.x, -.05f, .10f); var nat = new Vector3(s * (.38f + .60f * Ss(h, -.55f, .55f) + .40f * cross), -1 + .55f * Ss(h, .3f, .9f), -.55f * (1 - Ss(h, -.65f, .1f)) + .30f * Ss(h, .45f, .95f)); var nw = Vector3.ProjectOnPlane(body * nat, dir).normalized;
            float k = reach > 0 ? .60f * reach : act && act.w > 0 ? .28f * act.w : 0; var pole = Vector3.Slerp(had, nw, k); if (Vector3.Dot(had, nw) < -.9f) pole = had; var pl = inv * pole; a.pole = a.pole.sqrMagnitude < .1f || k == 0 ? pl : Vector3.Slerp(a.pole, pl, 1 - Mathf.Exp(-16 * dt)); pole = Vector3.ProjectOnPlane(body * a.pole, dir).normalized;
            // ── 손목 ── 힘 뺀 손은 처지고, 움직이면 한 박자 늦게 끌려옴
            var fd = (W - E).normalized; var fl = inv * fd; float loose = (1 - Mathf.Max(reach, full ? 1 : 0)) * (1 - Ss(h, .25f, .6f)) * (1 - Firm[i]); var to = Vector3.ProjectOnPlane(Vector3.down, fl) * (.36f * loose) - Vector3.ProjectOnPlane(go, fl) * (reach > .9f && a.off.magnitude < .03f ? .03f : .095f); to = Vector3.ClampMagnitude(to, .60f);
            Spring(ref a.bend, ref a.bv, to, 3.4f, .48f, dt); a.bend = Vector3.ClampMagnitude(Vector3.ProjectOnPlane(a.bend, fl), .75f) * (1 - crisp); Vector3 Bent(Vector3 f) { var o = (f + a.bend).normalized; return body * (Up[i] > 0 ? Vector3.Slerp(o, new Vector3(0, .97f, .22f), Up[i] * reach) : o); } var bq = Quaternion.FromToRotation(fd, Bent(fl));
            // 손바닥. 한 손으로 낮은 데를 만질 땐 엎음
            float flat = reach > 0 && !both && !full ? reach * (1 - Ss(h, -.25f, .05f)) * (1 - Mathf.Abs(fl.y) * .7f) : 0; var pn = dl * a.palm; var dn = Vector3.ProjectOnPlane(Vector3.down, fd); float turn = dn.sqrMagnitude > .02f ? Mathf.Clamp(Vector3.SignedAngle(Vector3.ProjectOnPlane(pn, fd), dn, fd), -65, 65) * flat : 0; 
            float face = (1 - reach) * (full ? 0 : 1) * Ss(h, .35f, .75f); if (face > 0) { var fw = Vector3.ProjectOnPlane(body * Vector3.forward, fd); if (fw.sqrMagnitude > .02f) turn = Mathf.Lerp(turn, Mathf.Clamp(Vector3.SignedAngle(Vector3.ProjectOnPlane(pn, fd), fw, fd), -95, 95), face); }      // 번쩍 든 손은 손바닥이 앞을 봄
            if (Up[i] > 0 && dn.sqrMagnitude > .02f) turn = Mathf.Lerp(turn, Mathf.Clamp(Vector3.SignedAngle(Vector3.ProjectOnPlane(pn, fd), dn, fd), -110, 110), Up[i] * reach); if (Cup[i] > 0 && dn.sqrMagnitude > .02f) turn = Mathf.Lerp(turn, Mathf.Clamp(Vector3.SignedAngle(Vector3.ProjectOnPlane(pn, fd), -dn, fd), -160, 160), Cup[i] * reach); if (SonW[i] > 0) { var sn = Vector3.ProjectOnPlane(body * Son[i], fd); if (sn.sqrMagnitude > .04f) turn = Mathf.Lerp(turn, Mathf.Clamp(Vector3.SignedAngle(Vector3.ProjectOnPlane(pn, fd), sn, fd), -125, 125), SonW[i]); } a.tw = Mathf.Lerp(a.tw, turn, 1 - Mathf.Exp(-9 * dt));
            // 누를 땐 검지 끝, 집을 땐 두 손가락 사이를 자리에 맞춤
            a.toTip = Mathf.MoveTowards(a.toTip, Point[i] && reach > .05f ? 1 : 0, dt * 6); a.toNip = Mathf.MoveTowards(a.toNip, pinch[i] && reach > .05f ? 1 : 0, dt * 6); var grip = Vector3.Lerp(Vector3.Lerp(a.grip, a.nip, Ss(a.toNip, 0, 1)), a.tip, Ss(a.toTip, 0, 1));
            // ── 맞춤 ── 손목이 꺾인 만큼 팔을 다시 접어서 손 가운데가 자리에 닿게
            float bu = act && act.shrug > 0 || crisp > .5f ? 0 : .06f * (1 - .5f * Mathf.Max(a.toTip, a.toNip)); var du = a.u.rotation; var el = E; var wr = W; for (int n = 0; n < 2; n++)
            {
                var g = bq * Quaternion.FromToRotation(fd, (wr - el).normalized) * dl * grip; var t = C - g - S; float m = Mathf.Clamp(Cheoncheon(t.magnitude, len, bu), Mathf.Abs(U - F) + .02f, len * .997f); var td = t.normalized; var pp = Vector3.ProjectOnPlane(pole, td).normalized; float c = Mathf.Clamp((U * U + m * m - F * F) / (2 * U * m), -1, 1); el = S + td * (U * c) + pp * (U * Mathf.Sqrt(1 - c * c)); wr = S + td * m;
            }
            var fn = (wr - el).normalized; a.u.position = S; a.u.rotation = Quaternion.FromToRotation(ua, el - S) * du; var fr = Quaternion.AngleAxis(a.tw * .6f, fn) * Quaternion.FromToRotation(fd, fn); a.l.rotation = fr * ql;
            bq = Quaternion.FromToRotation(fn, Bent(inv * fn)); var hq = Quaternion.AngleAxis(a.tw * .4f, fn) * bq * fr * dl; a.h.rotation = hq * a.rh;
            // ── 손가락 ──
            if (Point[i] || pinch[i]) { if (reach > .3f) poked[i] = 1; else if (reach < .05f && (poked[i] > 0 || (poked[i] -= dt) < -1.5f)) Point[i] = pinch[i] = false; }
            bool near = reach > .85f && a.off.magnitude < .028f; float busy = act && act.w > .5f ? 1 : 0; float want = Want[i]; if (want < 0) want = full ? .80f : reach > .05f ? near ? both ? .58f : .46f : .04f : folk.speed > 1.6f ? .74f : h > .35f ? .06f : go.magnitude > 1.6f ? .60f : Easy + .07f * Mathf.Sin(now * .7f + i * 2.1f);
            bool poke = Point[i] || Jip[i] || i == 0 && act && act.w > .5f && act.Now == Acting.Point && reach < .5f; if (poke) want = .95f; else if (pinch[i] && reach > .05f) want = near ? .56f : .30f; Spring(ref a.cur, ref a.cv, want, near ? 7 : 5, .68f, dt); Spring(ref a.idx, ref a.iv, poke ? -.03f : want - .07f * (1 - want), near ? 8 : 5.6f, .68f, dt);
            float B(float x) => x < .27f ? Mathf.LerpUnclamped(-22, 0, x / .27f) : Mathf.LerpUnclamped(0, 60, (x - .27f) / .73f); float T(float x) => x < .27f ? Mathf.LerpUnclamped(-34, 0, x / .27f) : Mathf.LerpUnclamped(0, 74, (x - .27f) / .73f); var ax = Vector3.Cross(a.z, a.palm);
            void Fold(Transform x, Quaternion r, float deg) => x.rotation = hq * Quaternion.AngleAxis(deg, ax) * r;
            Fold(a.fa, a.rfa, B(a.cur)); Fold(a.fb, a.rfb, B(a.cur) + T(a.cur)); Fold(a.ia, a.ria, B(a.idx)); Fold(a.ib, a.rib, B(a.idx) + T(a.idx)); a.th.rotation = hq * Quaternion.AngleAxis(Mathf.LerpUnclamped(-10, 34, a.cur), Vector3.Cross(a.side, a.palm)) * a.rth; if (Eomji[i] > 0) a.th.rotation = Quaternion.Slerp(a.th.rotation, hq * Quaternion.AngleAxis(-38, Vector3.Cross(a.side, a.palm)) * a.rth, Eomji[i]);
        }
    }

    float R(int i) { float k = folk.grip[i].w; if (act) k = Mathf.Max(k, i == 0 ? act.reachW : act.reachW2); return Mathf.Clamp01(k); }
    Vector3 Aim(int i) { bool a = act && (i == 0 ? act.reachW : act.reachW2) > folk.grip[i].w; return a ? i == 0 ? act.reach : act.reach2 : folk.grip[i].at; }
    public Quaternion Gyeol(int f) => f == 0 ? Quaternion.Inverse(arms[0].ria) * arms[0].rib : Quaternion.Inverse(arms[0].rfa) * arms[0].rfb;      // 편 손가락에서 첫 마디랑 둘째 마디 사이
    static bool Holding(Transform palm) { for (int i = 0; i < palm.childCount; i++) if (palm.GetChild(i).gameObject.activeInHierarchy) return true; return false; }
}
