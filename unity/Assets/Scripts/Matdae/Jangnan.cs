using System.Collections.Generic;
using UnityEngine;

public partial class Ttwigi
{
    // 장난감을 든 몸. 걷고 뛰는 다리는 원래 동작 그대로고, 그 위에 손이랑 등만 얹음. 갈 빠르기(gal)랑 서서 볼 쪽(bo)만 주면 알아서 걸음
    public class TamJang : TamNol
    {
        public Vector3 gal; public float? bo; public float geot, dolda = 1; public System.Action nae; float vy = -3, dolT, dolK; readonly Jase seo = new Jase(), jit = new Jase();
        public bool Tteo => !t.ground; public Vector3 Vel => t.vel; public float Bak => Mathf.Sin(t.phase * 12.566f) * geot;      // 걸을 때 위아래로 까딱이는 박자
        public TamJang() { over = true; }
        public override void Begin() { base.Begin(); foreach (var l in new[] { H(0), H(1) }) l.speed = 13; t.cc.enabled = true; t.took = 2; t.ground = true; vy = -3; }
        public override void Tick(In i, float dt)
        {
            t.landAt = 0; t.landHit = 0; if (t.ground) t.vel = Vector3.MoveTowards(t.vel, gal, (gal.sqrMagnitude > .01f ? 15 : 13) * dt); var at = T.position; if (!t.ground) vy -= 13 * dt; t.cc.Move((t.vel + Vector3.up * vy) * dt);
            if (!t.ground && vy < 0 && t.cc.isGrounded) { float k = Mathf.Clamp01(-vy / 4); t.ground = true; t.vy = 0; vy = -3; t.squash.v -= 2.0f * k; t.Puff((int)(3 + 7 * k)); t.Sound(.16f + .22f * k, .85f); nae?.Invoke(); } if (!t.ground) t.vy = vy;
            var mv = T.position - at; mv.y = 0; mv /= dt; if (mv.magnitude < t.vel.magnitude * .7f) t.vel = Vector3.Lerp(t.vel, mv, 1 - Mathf.Exp(-20 * dt)); float sp = t.vel.magnitude; bool go = sp > .3f && gal.sqrMagnitude > .01f; geot = Mathf.MoveTowards(geot, go ? 1 : 0, dt / .17f);
            float a = 0; if ((go ? Flat(t.vel) : bo) is float y) { a = Mathf.DeltaAngle(T.eulerAngles.y, y); float r = (120 + Mathf.Abs(a) * 7) * dolda * dt; T.Rotate(0, Mathf.Clamp(a, -r, r), 0); } dolK = Mathf.MoveTowards(dolK, !go && t.ground && Mathf.Abs(a) > 9 ? 1 : 0, dt / .10f); dolT += dt * 3.1f;
        }
        // 뛰어오름. v는 처음 빠르기(1.6이면 10센티, 2.6이면 26센티)
        public void Ttwio(float v) { if (!t.ground) return; t.ground = false; vy = t.vy = v; t.took = 2; t.squash.v += v * .55f; t.Sound(.12f, 1.25f); }
        public void Kkuk(float v) => t.squash.v += v;      // 몸을 눌렀다 놓음
        public void Millim(Vector3 v) { t.vel += v; }
        public override void Pose(Jase p, float dt)
        {
            a = p; nul = 0; ipW = 0; seo.Set(p); jja?.Invoke(this, dt); mat?.Invoke(this, dt);
            // 걷는 동안에는 다리랑 엉덩이는 걷는 대로. 등은 하던 짓을 조금 남김
            float k = Ease(geot); if (k > 0) { jit.Set(p); p.To(seo, k); for (int i = 1; i < 3; i++) p.q[i] = Quaternion.Slerp(p.q[i], jit.q[i], .35f); }
            if (dolK > 0) for (int i = 0; i < 2; i++) p.ankle[i].y += .13f * dolK * Mathf.Max(0, Mathf.Sin((dolT + i * .5f) * 6.2832f));      // 제자리에서 돌아설 때 발을 뗌
        }
        // 진짜 손바닥 자리. c는 손바닥 가운데, z는 손가락 쪽, n은 손바닥이 보는 쪽
        public void Sonba(int i, out Vector3 c, out Vector3 z, out Vector3 n) { var h = t.b[6 + 3 * i]; var r = h.t.rotation * Quaternion.Inverse(h.rest); z = r * t.hz[i]; n = r * t.hp[i]; c = h.t.position + z * Wr + n * .013f; }
        public float Dam(int i) => H(i).w; public void Pyeo(int i) { var h = H(i); h.u = .5f; h.sec = 1; }      // 손을 활짝 폄. Son 다음에 부름
    }
}

// 문방구 장난감 넷(낙하산 병정, 콩알탄, 비눗방울, 무지개 용수철)을 손짓 하나로 갖고 노는 바탕. 누르는 단추는 없음. 마우스가 곧 손이고 걷기는 WASD
// 주머니에서 꺼내면 나 혼자(Meok이 부름), 「놀이만 하기」에서는 애들이랑 같이(NolgiJang.cs). 애들도 나랑 똑같은 몸이랑 규칙으로 놂
// 몸은 NolMom. 걸음은 그대로 두고 손이랑 등만 얹음(TamJang). 장난감마다 파일이 하나씩(JangByeong, JangKong, JangBang, JangYong)
[DefaultExecutionOrder(58)]
public partial class Jangnan : MonoBehaviour
{
    public static Jangnan one; public static int only = -1, mak; public Toucher t; public FollowCam cam; public Ae na; public readonly List<Ae> ae = new List<Ae>(); public Nol nol; public bool robot, sonhae, daham;
    public System.Action<Ae, string, int> mal; public Vector2 gan, geot, botGan, botGeot; public float skill = .8f; public string last = ""; public float dt; Camera lens; public Camera Lens => lens ? lens : lens = cam.GetComponent<Camera>(); static Stuff St => Stuff.One;
    public AudioSource Gwi => t.ear; public Bounds? teul;      // teul은 카메라가 나가면 안 되는 자리(놀이터 울타리 안)
    public Vector3 Teulan(Vector3 p) { if (teul is Bounds b) { p.x = Mathf.Clamp(p.x, b.min.x, b.max.x); p.z = Mathf.Clamp(p.z, b.min.z, b.max.z); } return p; }
    // 카드에 그릴 길. 돌아오는 건 천천히 해야 화살표가 휙 쪽으로 그려짐
    // 천천히 옆으로 갔다가 끝에서 톡 꺾음
    public static Vector3 GilYeop(float u) => new Vector3(u < .5f ? Mathf.Lerp(-74, 74, u / .40f) : Mathf.Lerp(74, -74, (u - .5f) / .40f), 0, 0);      // 살살 옆으로 갔다가 멈칫, 살살 돌아옴. 멈칫할 때 방울이 떨어져 나옴
    // 이쪽 끝에서 쉬었다가 저쪽 끝으로
    public static readonly System.Func<float, Vector3> GilWi = u => u < .24f ? new Vector3(0, -46, 0) : u < .44f ? new Vector3(0, Mathf.Lerp(-46, 50, S((u - .24f) / .13f)), 0) : new Vector3(0, Mathf.Lerp(50, -46, (u - .44f) / .56f), 0), GilArae = u => u < .24f ? new Vector3(0, 46, 0) : u < .44f ? new Vector3(0, Mathf.Lerp(46, -50, S((u - .24f) / .13f)), 0) : new Vector3(0, Mathf.Lerp(-50, 46, (u - .44f) / .56f), 0);

    // ── 갖고 노는 애 하나. 나도 똑같음 ──
    public class Ae
    {
        public Jangnan j; public string who, jit = ""; public FolkAnim f; public NolMom m; public Ttwigi.TamJang b; public Transform T; public bool na; public float si, seed, v = 2.3f, meot = .10f, u = .35f, ux, uz, gi, said = -9; public Vector3 home; public float homeYaw; public Vector3? gada, bora; public Chul ey, ex, ez, dp, dy, dr, gp, gr;
        public Vector3 L(float x, float y, float z) => T.TransformPoint(new Vector3(x, y, z)); public Vector3 D(float x, float y, float z) => T.TransformDirection(new Vector3(x, y, z)); public Vector3 P => T.position;
        public float Far(Vector3 p) { p -= T.position; p.y = 0; return p.magnitude; }
        // 하는 짓 바꾸기. 같은 짓이면 그대로 이어감
        public void Jit(string n, System.Action<Ttwigi.TamJang, float> how, float ieo = .20f, bool again = false) { if (jit == n && !again) return; jit = n; si = 0; b.Nwa(); m.Jja((q, dt) => how((Ttwigi.TamJang)q, dt), null, ieo); }
        // 같이 쓰는 몸짓(NolPo)
        public void Po(string n, System.Action go) { if (jit == n) return; jit = n; si = 0; b.Nwa(); go(); }
        // 손바닥을 댐. at은 몸 기준 자리, na는 손바닥이 보는 쪽, son은 손가락 쪽, el은 팔꿈치가 나가는 쪽
        public void Son(int i, Vector3 at, Vector3 na, Vector3 son, float jwi = 0, float rad = 0, Vector3? el = null) => b.Son(i, T.TransformPoint(at), T.TransformDirection(na), T.TransformDirection(son), jwi, el is Vector3 e ? T.TransformDirection(e) : (Vector3?)null, rad);
        public void SonW(int i, Vector3 at, Vector3 na, Vector3 son, float jwi = 0, float rad = 0, Vector3? el = null) => b.Son(i, at, na, son, jwi, el is Vector3 e ? T.TransformDirection(e) : (Vector3?)null, rad);
        public void Haru(float dt)
        {
            si += dt; b.dolda = 1; if (gada is Vector3 p)
            {
                var d = p - T.position; d.y = 0; float l = d.magnitude; if (l < meot) { gada = null; b.gal = Vector3.zero; } else { var w = d / l * Mathf.Min(v, .25f + l * 5.5f); foreach (var o in j.ae) { if (o == this) continue; var q = T.position - o.T.position; q.y = 0; float n = q.magnitude; float r = l > .35f ? .66f : .50f; if (n > r || n < .01f) continue; q /= n; var y = Vector3.Cross(Vector3.up, q); if (Vector3.Dot(y, d) < 0) y = -y; float k = 1 - Mathf.Clamp01((n - .46f) / (r - .46f + .01f)), ga = Mathf.Max(0, -Vector3.Dot(w, q)); w += (q + y * .85f * (l > n + .05f ? 1 : Mathf.Clamp01(Vector3.Dot(y, d) / l * 2))) * ga * k + q * Mathf.Max(0, .46f - n) * 5; } b.gal = Vector3.ClampMagnitude(w, v); }      // 남한테 다가가는 몫은 빼고 옆으로 돌아감. 안 그러면 몸이 겹침
            }
            else if (!na) { b.gal = Vector3.zero; foreach (var o in j.ae) { var q = T.position - o.T.position; q.y = 0; float n = q.magnitude; if (o != this && n < .43f && n > .01f) b.gal += q / n * (.35f + (.43f - n) * 5); } }      // 가만히 섰는데 누가 바짝 붙으면 한 발 비킴
            m.t.bogi = bora;
        }
        // 허리에 손
        public void Heori(int i) { float s = Sd(i); Son(i, new Vector3(s * .150f, .605f, .012f), new Vector3(-s, -.15f, -.05f), new Vector3(-s * .25f, -.45f, .85f), 0, .010f, new Vector3(s, -.05f, -.50f)); }
        // 저마다 서 있는 버릇. 덕배는 허리에 손, 지혜는 뒷짐, 현우는 안경 올리기, 동수는 머리 뒤에 깍지
        public int Beon => who switch { "덕배" => 0, "지혜" => 1, "현우" => 2, _ => 3 };
        public void Seo(string n, float ieo = .32f) => Jit(n, (q, dt) =>
        {
            float x = q.Sec + seed, w = Mathf.Clamp(2.4f * Mathf.Sin(x * .62f), -1, 1); int k = Beon; q.Eong(.030f * w, -.014f, 0); q.Deung((k == 3 ? 0 : 5) + 1.3f * Mathf.Sin(x * 2.3f), 3 * Mathf.Sin(x * .7f), -2 * w); q.Gogae(-4, 0, 3 * Mathf.Sin(x * .9f)); q.Bal(0, .035f, 0, .03f, 0, 11); q.Bal(1, .035f, 0, -.02f, 0, 14);
            if (k == 0) { Heori(0); Heori(1); } else if (k == 1) q.Dwitjim(); else if (k == 3) { var h = q.Turn(Jase.Head); for (int i = 0; i < 2; i++) { float s = Sd(i); SonW(i, q.Spot(Jase.Head, new Vector3(s * .052f, .050f, -.165f)), h * new Vector3(s * .15f, 0, 1), h * new Vector3(-s, .35f, .1f), 0, .004f, new Vector3(s, .25f, .30f)); } }
            else { float c = Mathf.Repeat(x, 5.2f), g = S(c / .3f) * (1 - S((c - .75f) / .3f)); q.Pal2(.14f, -1, .04f, .06f, -1, .22f); if (g > .02f) { var h = q.Turn(Jase.Head); SonW(0, Vector3.Lerp(L(.16f, .62f, .10f), q.Spot(Jase.Head, new Vector3(.058f, .070f + .012f * Mathf.Sin(c * 14), .182f)), g), h * new Vector3(-.75f, 0, -.65f), h * new Vector3(-.35f, .92f, .1f), .3f, .004f, new Vector3(.6f, -.8f, 0)); } else b.Nwa(0); }
        }, ieo);
        // 두 손을 머리에 얹음. 놀라서 올려다볼 때
        public void Meorison(float w = 0) { var h = b.Turn(Jase.Head); for (int i = 0; i < 2; i++) { float s = Sd(i); SonW(i, b.Spot(Jase.Head, new Vector3(s * (.122f + .004f * w), .236f, -.030f)), h * new Vector3(-s * .72f, -.68f, 0), h * new Vector3(-s * .62f, .72f, -.1f), 0, .004f, new Vector3(s, .05f, -.45f)); } }
        // 두 손을 가슴 앞에 모음
        public void Moeum(float w = 0) { var c = b.Spot(Jase.Chest, new Vector3(0, .010f + .006f * w, .200f)); for (int i = 0; i < 2; i++) { float s = Sd(i); SonW(i, c + D(s * .010f, 0, 0), D(-s, 0, .05f), D(-s * .10f, .82f, .55f), .25f, .004f, new Vector3(.6f * s, -.8f, -.1f)); } }
        public bool Bikyeo(float r = .74f) { if (na || gada != null) return false; var d = P - j.na.P; d.y = 0; float l = d.magnitude; if (l > r || l < .01f || j.na.b.Vel.magnitude < .4f && l > .48f) return false; var a = d / l; var vv = j.na.b.Vel; vv.y = 0; if (vv.magnitude > .4f) { var p = Vector3.Cross(Vector3.up, vv.normalized); a = (a + p * (Vector3.Dot(p, d) >= 0 ? 1.2f : -1.2f)).normalized; } v = 2.2f; meot = .08f; gada = P + a * .62f; return true; }
        public void Yaw(Vector3 p) { p -= T.position; if (p.x * p.x + p.z * p.z > .01f) b.bo = Mathf.Atan2(p.x, p.z) * Mathf.Rad2Deg; }
        public void Pyo(string n, float sec = 0) => m.Pyo(n, sec); public void Eol(int i) => m.Eol(i);
    }

    // ── 장난감 하나 ──
    public abstract class Nol
    {
        public Jangnan j; public float T; public bool haem; protected Ae na => j.na; protected List<Ae> ae => j.ae; protected float dt => j.dt; public abstract string Dan { get; } public virtual bool Swim => true;      // haem은 한 번 해 봤음, Swim은 다음 것으로 넘어가도 되는 때
        public abstract void Sijak(); public abstract void Haru(); public virtual void Late() { } public abstract void Kkeut(); public abstract void Meori(float skill, ref Vector2 mv, ref Vector2 go);      // Meori는 시험 손. mv는 손이 갈 만큼(화면 높이 1), go는 걸을 쪽
    }

    public static Jangnan On(Toucher t) { if (one) one.Off(); one = new GameObject("장난감 놀기").AddComponent<Jangnan>(); one.t = t; one.cam = t.cam; one.na = one.Bulleo(t.body, "나"); one.na.na = true; if (t.walk) { t.walk.enabled = false; one.na.m.t.step = t.walk.steps != null && t.walk.steps.Length > 0 ? t.walk.steps[0] : null; } t.body.speed = 0; return one; }
    public Ae Bulleo(FolkAnim f, string who) { var e = new Ae { j = this, who = who, f = f, T = f.transform, seed = ae.Count * 1.37f + .3f }; e.m = NolMom.On(f); e.b = new Ttwigi.TamJang(); e.m.nol = e.b; e.m.t.Ta(e.b); e.home = f.transform.position; e.homeYaw = f.transform.eulerAngles.y; e.b.bo = e.homeYaw; if (na != null) e.m.t.step = na.m.t.step; ae.Add(e); var a = f.GetComponent<Acting>(); if (a && who != "나") ChDan.taken.Add(a); return e; }
    public void Off() { if (nol != null) { nol.Kkeut(); nol = null; } if (dip) { dip = false; Time.timeScale = 1; } foreach (var e in ae) { if (e.m) { e.m.Eol(0); e.m.Off(); } if (e.f) ChDan.taken.Remove(e.f.GetComponent<Acting>()); } ae.Clear(); if (t) { t.walk.enabled = true; t.body.speed = 0; cam.shooting = false; cam.near = 0; cam.snug = 3.1f; t.talk.low = false; } if (one == this) one = null; daham = true; if (this) Destroy(gameObject); }
    void OnDestroy() { if (dip) Time.timeScale = 1; if (one == this) one = null; }

    public void Baekkwo(Nol n) { if (nol != null) nol.Kkeut(); nol = n; if (n != null) { n.j = this; n.T = 0; n.Sijak(); } }

    // ── 한 장 ──
    void Update()
    {
        Meom(); dt = Mathf.Min(Time.deltaTime, .05f); if (dt <= 0 || !t) return; if (robot && nol != null) { botGan = botGeot = Vector2.zero; nol.Meori(skill, ref botGan, ref botGeot); } gan = robot ? botGan : Sonnol.Gan; geot = robot ? botGeot : Pad.Move; foreach (var e in ae) e.Haru(dt); if (nol != null) { nol.T += dt; nol.Haru(); }
    }
    // 걷는 빠르기는 다음 장 Toucher만 봄(걸을 때만 E 표시를 띄움). 옛 걸음(FolkAnim)이 보면 발소리가 두 번 나니 Meok이 바로 지움
    void LateUpdate() { dt = Mathf.Min(Time.deltaTime, .05f); if (!t) return; if (dt > 0) nol?.Late(); Heundeul_(); if (Meok.one && Meok.one.Busy) t.body.speed = na.b.Vel.magnitude; }

    // 화면에서 간 만큼 그 자리에서 몇 미터인가
    public float Nopi(Vector3 at) => Sonnol.Nopi(Mathf.Max(.8f, Vector3.Dot(at - Lens.transform.position, Lens.transform.forward)), Lens.fieldOfView);
    public Vector3 CamR => Quaternion.Euler(0, Lens.transform.eulerAngles.y, 0) * Vector3.right; public Vector3 CamF => Quaternion.Euler(0, Lens.transform.eulerAngles.y, 0) * Vector3.forward;
    // WASD로 걷기. 서면 카메라 쪽으로 비스듬히 돌아섬. 얼굴이 보이게
    public void Geotda(float v, float bi = 34) { var d = CamF * geot.y + CamR * geot.x; bool go = geot.sqrMagnitude > .04f; na.b.gal = go ? Vector3.ClampMagnitude(d, 1) * (Pad.Dash && v < 2.9f ? 2.9f : v) : Vector3.zero; if (!go) na.b.bo = Lens.transform.eulerAngles.y + 180 - bi; }

    // ── 닿는 순간 ── 멈칫, 화면 떨림
    float stuck, tteol, tteolT; bool dip; public void Thud(float sec, float shake = 0) { stuck = Mathf.Max(stuck, sec); tteol = Mathf.Max(tteol, shake); tteolT = 0; }
    void Meom() { if (stuck > 0) { stuck -= Real.Dt; dip = true; Time.timeScale = .03f; } else if (dip) { dip = false; Time.timeScale = 1; } }
    void Heundeul_() { if (tteol <= .0005f) return; tteolT += Real.Dt; float k = tteol * Mathf.Exp(-tteolT * 13); if (k < .0006f) { tteol = 0; return; } var c = Lens.transform; c.position += c.right * (k * Mathf.Sin(tteolT * 71)) + c.up * (k * Mathf.Sin(tteolT * 93 + 1)); }

    // ── 하늘을 올려다보는 카메라 ── 나랑 하늘에 뜬 것이 한 화면에 들어오게. 원래 카메라가 보던 쪽 그대로 뒤로 빠짐
    Chul3 kp, kl; Chul kf; bool ka; public float Kf => kf.x;
    public void Kamera(Vector3 pos, Vector3 look, float fov, float hz)
    {
        if (!ka) { ka = true; var c = Lens.transform; kp.Put(c.position); kl.Put(c.position + c.forward * 3); kf.Put(Lens.fieldOfView); cam.shot = new Pose(c.position, c.rotation); cam.shotFov = kf.x; } var from = na.P + Vector3.up; var d = pos - from; if (Physics.SphereCast(from, .16f, d.normalized, out var h, d.magnitude, cam.walls & ~(1 << 2), QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<FolkAnim>()) pos = from + d.normalized * Mathf.Max(.8f, h.distance);
        var p = kp.To(pos, hz, .95f, dt); var l = kl.To(look, hz * 1.25f, .92f, dt); cam.shot = new Pose(p, Quaternion.LookRotation(l - p)); cam.shotFov = kf.To(fov, hz * 1.2f, .95f, dt); cam.shooting = true;
    }
    public void KamKkeut() { if (!ka) return; ka = false; cam.shooting = false; }

    // ── 말 ── 한 말은 그 판에서 또 안 함
    readonly HashSet<string> haen = new HashSet<string>(); float malT;
    public bool Mal(Ae e, int kind, params string[] s)
    {
        if (e == null || kind == 0 && Time.time < malT) return false; var l = new List<string>(); foreach (var x in s) if (!haen.Contains(x)) l.Add(x); if (l.Count == 0) { if (kind == 0) return false; l.AddRange(s); } var w = l[Random.Range(0, l.Count)]; haen.Add(w); malT = Time.time + 1.4f + w.Length * .06f; e.said = Time.time; if (mal != null) mal(e, w, kind); else t.talk.Tell(e.f.HeadBone, w, e.na, !e.na); return true;
    }

    // 그 애 말로 함. 글은 Resources/Malssi/놀이/Jangnan.txt. n은 글 속의 {n}(몇 층)
    public bool Hae(Ae e, int kind, string when, int n = 0) { if (e == null) return false; var l = Malssi.All(e.who, when, "Jangnan"); for (int i = 0; i < l.Length; i++) l[i] = l[i].Replace("{n}", n.ToString()); return l.Length > 0 && Mal(e, kind, l); }
    public Ae Malae(Ae not = null) { var l = new List<Ae>(); for (int k = 0; k < 2 && l.Count == 0; k++) foreach (var e in ae) if (!e.na && e != not && (k == 1 || Mathf.Abs(Vector3.Dot(e.P - na.P, CamR)) > .5f)) l.Add(e); return l.Count == 0 ? null : l[Random.Range(0, l.Count)]; }

    // ── 도구 ──
    public static float S(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); } public static float Ex(float r, float dt) => 1 - Mathf.Exp(-r * dt); public static float R(float a, float b) => Random.Range(a, b); static float Nz(System.Random r) => (float)r.NextDouble() * 2 - 1; public static float Sd(int i) => i == 0 ? 1 : -1;
    public void Snd(string n, Vector3 at, float v, float p = 1) => Snd(Sfx.Clip(n), at, v, p); public void Snd(AudioClip c, Vector3 at, float v, float p = 1) => Sfx.Play(Gwi, c, v / (1 + .10f * Mathf.Max(0, Vector3.Distance(at, Lens.transform.position) - 2)), p);
    public Transform Mul(string n, Mesh g, Material m, Transform up = null) { var q = new GameObject(n).transform; q.SetParent(up ? up : transform, false); if (g) { q.gameObject.AddComponent<MeshFilter>().sharedMesh = g; q.gameObject.AddComponent<MeshRenderer>().sharedMaterial = m; } return q; } public Transform Mul(string n, Transform up = null) => Mul(n, St.Chu(n, out var m), m, up);
    public static void Geurimja(Transform q, bool on) { foreach (var r in q.GetComponentsInChildren<Renderer>()) r.shadowCastingMode = on ? UnityEngine.Rendering.ShadowCastingMode.On : UnityEngine.Rendering.ShadowCastingMode.Off; }
    public static float Badak(Vector3 p, float d) => Physics.Raycast(p, Vector3.down, out var h, 20, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) ? h.point.y : d;

    // 휙. 55밀리초 사이 빠르기로 봄(1초에 화면 높이 몇 개). want 쪽으로 wide도 안이면 휙. 조금 더 지켜보다가 제일 빠른 순간에 세기를 정함
    public class Hwi
    {
        readonly Queue<(float t, float dt, Vector2 d)> path = new Queue<(float, float, Vector2)>(); float left = -1, peak; Vector2 way; public float him; public Vector2 jjok; public bool Going => left > 0; public void Clear() { path.Clear(); left = -1; peak = 0; }
        public bool Step(Vector2 d, float dt, Vector2 want, float wide, float least = 1.7f, float full = 7.2f)
        {
            float now = Real.Now; path.Enqueue((now, dt, d)); while (path.Count > 1 && now - path.Peek().t > .055f) path.Dequeue(); var s = Vector2.zero; float w = 0; foreach (var q in path) { s += q.d; w += q.dt; } float v = s.magnitude / Mathf.Max(w, .025f); bool ok = v > least && s.magnitude > .035f && Vector2.Angle(s, want) < wide;
            if (left < 0) { if (!ok) return false; left = .045f; peak = v; way = s; return false; } if (v > peak) { peak = v; way = s; } left -= dt; if (left > 0 && v > peak * .75f) return false; him = Mathf.Pow(Mathf.InverseLerp(least, full, peak), .8f); jjok = way.normalized; Clear(); return true;
        }
    }
}
