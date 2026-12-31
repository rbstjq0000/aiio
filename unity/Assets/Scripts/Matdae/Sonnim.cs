using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 손님 찾기(엄마 찾기). 쪽지에 적힌 어른을 응원석에서 찾아 손잡고 결승선까지 끌고 뜀
// 손짓은 처음부터 끝까지 하나. 누르면 손을 잡고, 끌면 당김. 찾을 땐 마우스가 가리키는 손, 뛸 땐 끈 만큼 내 몸이 눕고 둘 팔이 펴지고 어른이 빨라짐
// 팽팽하게 오래 끌면 어른 신발 뒤꿈치가 빠지다가 벗겨져 날아가고, 고쳐 신는 동안 못 감. 살짝 늦춰 주면 발을 콩콩 디뎌 도로 들어감. 그러니 당겼다 늦췄다가 제일 빠름
// 이 파일은 차례랑 규칙. 몸은 SonnimMom.cs, 신발이랑 쪽지 같은 물건은 SonnimMul.cs. 몸은 NolMom, 손짓 기준은 docs/손짓.md
public partial class Sonnim : Undong
{
    public static float hard = .18f; public static FolkAnim mom; protected override int Goal => 1;
    protected override string[] Hello => new[] { "우리 아빠 여기 왔거든? 아빠 쪽지 나오면 내가 일등이야.", "쪽지 바꾸기 없기다." }; protected override string[] Again => new[] { "내 쪽지는 글씨가 안 보였어. 다시 해.", "이번엔 내가 쪽지 먼저 고른다." };
    static readonly int[] Who = { 0, 1, 3, 5 }, Dwi = { 2, 4, 6, 7, 8, 9 };      // 나, 덕배, 지혜, 동수. 나머지는 결승선에서 구경
    // 만지면서 맞출 숫자. 시험에서 -jeong으로 바꿔 봄. 빠르기는 미터/초, Dang은 다 당기는 데 끄는 길이(화면 높이가 1), Ppaji는 다 당긴 채로 신발이 벗겨질 때까지 초
    public static float Neurin = .95f, Ppareun = 2.60f, Kasok = 2.6f, Dang = .28f, Ppaji = 1.9f, Kkeut_ = -14f; public static float dap = -1, mak = 0, gol = -1, cheot = 1;      // dap은 쪽지에 나올 말(0 엄마 1 안경 2 할머니 3 빨간 모자), mak은 막 흔드는 시험 손(1 아무 데나, 2 늘 끝까지), gol은 시험 손이 처음 고를 사람, cheot은 이야기 첫 판에 신발이 꼭 한 번 벗겨지기(2면 시험에서 판마다 첫 판처럼)
    static readonly float[] Jul_ = { -7.75f, -8.75f, -9.60f, -10.35f };

    // 사람 하나. p는 선 자리, yaw는 세상에서 본 쪽, y는 뛴 높이, jse는 지금 자세 이름
    class Saram { public NolMom m; public FolkAnim f; public Kid k; public string n, jse = ""; public Vector2 p, v; public float yaw, y, by, t, high = 1, pal = .30f; public Sin sin; public Transform[] mu; public Vector3[] bp; public Quaternion[] bq; public Transform Head => m.a ? m.a.Head : f.HeadBone; }
    // 응원석 어른. il은 일어선 만큼, see는 나를 본 만큼, dg는 끌려온 만큼
    class Hubo : Saram { public int jit; public bool an, dap, wrong, ppok, nae; public Transform an_; public float il, see, dg, yaw0, seeT = 9, wave; public Chul ilC, dgC; public Vector3 eye; public Transform[] mul = new Transform[2]; public Hubo yeop; }
    // 짝. jong 0 애가 끎, 1 나란히, 2 어른이 끎. st 0 기다림, 1 뜀, 2 신발(숨) 때문에 섬, 3 다 옴
    class Jjak
    {
        public Saram a, b; public int i, jong, st, beot, rank, dan, bal; public string mal; public Vector2 p, dir = Vector2.left; public float lane, ap, D = .70f, gyo, v, raw, T, slip, low, kong, g, time, start, ma = 1, seen, lim = .7f, nop = 1, wait, ppok, g1, yaw0, tt, ddal; public float moja; public bool hi = true, done, jwi, gida, swim; public Vector2 f0, f1, f2; public float yaw1; public Chul tb, heel; public Vector3 G, u; public Vector2 to;
        public bool Go => st == 1 || st == 2;
    }
    readonly List<Jjak> all = new List<Jjak>(); readonly List<Hubo> hubo = new List<Hubo>(); readonly List<Saram> dwi = new List<Saram>(); Jjak Na; Saram Me; Hubo Dap, sel; Baeu eomBaeu; Sibeom card; Vector2 jom; float clock, sayIn, chat, camT; int ranks, teul; bool live, first, wave_, warn, cheo; float malKk, ck_;
    static Quaternion E(float x, float y = 0, float z = 0) => Quaternion.Euler(x, y, z); static float S(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); } static float S(float a, float b, float x) => S((x - a) / (b - a));
    float Yw(Vector2 d) => stage.eulerAngles.y + Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg; static Vector2 Oreun(Vector2 d) => new Vector2(d.y, -d.x);      // 세상 각도, 그쪽을 볼 때 오른쪽

    protected override IEnumerator Rounds()
    {
        yield return Charigi(); yield return Jjokji(); yield return Chatgi(); yield return Kkeulgo(); yield return Kkeut();
    }

    // ── 차리기 ──
    IEnumerator Charigi()
    {
        phase = "모임"; score[0] = score[1] = 0; hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); hud.Tag(); talk.Hint(); Fresh_(); all.Clear(); hubo.Clear(); dwi.Clear(); haen.Clear(); clock = 0; ranks = teul = 0; live = wave_ = warn = false; bo = null; sayIn = 2; sel = null; Buri.quiet = true; Eye(false); son.Hide(); left.Hide(); first = Sibeom.Cheoeum("엄마 찾기") || cheot > 1; cheo = warn = first && story && cheot > 0; malKk = 0;
        if (mom && mom.TryGetComponent(out eomBaeu)) eomBaeu.frozen = true;
        for (int i = 0; i < 4; i++) { var k = kid[Who[i]]; var s = Sa(k.f, k); s.p = new Vector2(9.2f + .75f * i, -3.3f - .12f * (i % 2)); s.yaw = Yw(Vector2.down); s.v = Vector2.down * 3; all.Add(new Jjak { a = s, i = i, jong = i == 2 ? 1 : i == 3 ? 2 : 0, lane = Jul_[i], v = 0 }); Noh(s); } Na = all[0]; Me = Na.a;
        Eoreundeul(); float[] X = { -12.1f, -12.75f, -13.4f, -14.05f, -14.7f, -15.35f }; for (int q = 0; q < 6; q++) { var k = kid[Dwi[q]]; var s = Sa(k.f, k); s.p = new Vector2(X[q], -11.15f - .25f * (q % 2)); s.yaw = Yw(new Vector2(.9f, 1)); Noh(s); s.m.Gidarim(q * 1.7f); s.jse = "구경"; dwi.Add(s); }
        Mulgeon(); Balgge(Me.f, balgi); foreach (var h in hubo) Balgge(h.f, balgi); foreach (var j in all) { if (j != Na) Balgge(j.a.f, balgi); if (j.b != null) Balgge(j.b.f, balgi); } SamAt(new Vector2(-16.4f, -8.35f), new Vector2(1, .30f)); sam.lookW = 0; ShotJ(0, true); yield return null; yield return null; foreach (var j in all) { var s = j.a; Jse(s, "뛰기", true, (q, dt) => { }); } ShotJ(0, true); yield return null;
    }
    Saram Sa(FolkAnim f, Kid k = null) { if (k != null) { k.set = true; } var s = new Saram { f = f, k = k, n = f.name, m = NolMom.On(f), by = k != null ? k.y : 0, pal = k != null ? .30f : .49f }; return s; }
    // 자리를 몸에 적음
    void Noh(Saram s) { s.m.transform.SetPositionAndRotation(W(new Vector3(s.p.x, s.by + s.y, s.p.y)), Quaternion.Euler(0, s.yaw, 0)); if (s.m.t) s.m.t.vel = Wd(s.v); }
    // 자세 바꾸기. over면 뛰는 동작 위에 얹음. 앞 자세에서 쓰던 손발은 놓고 시작함
    void Jse(Saram s, string n, bool over, System.Action<Ttwigi.TamNol, float> jja, System.Action<Ttwigi.TamNol, float> mat = null, float ieo = .18f) { if (s.jse == n) return; s.jse = n; s.t = 0; s.m.Jja(jja, mat, ieo); var q = s.m.nol; q.over = over; q.Nwa(); q.Tte(0); q.Tte(1); }
    // 거기로 뛰어가기. 다 왔으면 참
    bool Gagi(Saram s, Vector2 to, float top, float dt, float? yaw = null, float him = 13)
    {
        var d = to - s.p; float r = d.magnitude; var want = r < .015f ? Vector2.zero : d / r * Mathf.Min(top, Mathf.Sqrt(2 * him * .8f * r)); s.v = Vector2.MoveTowards(s.v, want, him * dt); var st_ = s.v * dt; if (st_.magnitude > r) st_ = d; s.p += st_; float y = r > .25f && s.v.magnitude > .3f ? Yw(s.v) : yaw ?? s.yaw; s.yaw = Mathf.MoveTowardsAngle(s.yaw, y, 760 * dt); Noh(s); return r < .03f;
    }
    protected override void Wipe()
    {
        if (card) card.Chiwo(); foreach (var j in all) { if (j.a != null) Kkeum(j.a); if (j.b != null) Kkeum(j.b); } foreach (var h in hubo) Kkeum(h); foreach (var s in dwi) Kkeum(s); foreach (var k in kid) k.set = false; Boyeo(null); if (eomBaeu) { eomBaeu.frozen = false; eomBaeu = null; } all.Clear(); hubo.Clear(); dwi.Clear(); notes.Clear(); SinBeot(); Balg0(); sel = null; Buri.quiet = false; hud.low = false; hud.bigX = 0; cam.keep.Clear(); base.Wipe();
    }
    static void Kkeum(Saram s) { if (s.m) s.m.Off(); }

    // ── 말 ── 한 말은 그 판에서 또 안 함
    readonly HashSet<string> haen = new HashSet<string>(); bool Mal(Saram s, bool now, params string[] l)
    {
        if (!now && (sayIn > 0 || Time.time < malKk)) return false; l = l.Where(x => !haen.Contains(x)).ToArray(); if (l.Length == 0) return false; var w = l[Random.Range(0, l.Length)]; haen.Add(w); sayIn = R(2.6f, 4.0f); if (now && phase == "끌기") talk.Hush(); if (s == Me) malKk = Time.time + 1.6f + w.Length * .085f; if (s.k != null) Tell(s.k, w); else { talk.Tell(s.Head, w, false, true); Voice.Say(mouth1, w, s.high, .30f * Mathf.Clamp(1.2f - (s.p - Me.p).magnitude / 9, .3f, 1)); } return true;
    }

    // ── 쪽지 ── 넷이 뛰어나와 바닥에서 하나씩 집음. 나는 펴서 읽고 화면 쪽으로 보여 줌
    IEnumerator Jjokji()
    {
        phase = "쪽지"; Play(Whistle, .45f); gwan.Up(0, .5f, 1.6f); gwan.Up(1, .5f, 1.6f); var N = notes; bool[] jip = new bool[4]; float[] jt = new float[4]; for (int i = 0; i < 4; i++) jt[i] = -1; float t = 0, mt = -1; bool heard = false, said = false, flip = false;
        while (mt < 2.45f)
        {
            float dt = Time.deltaTime; t += dt; _ = Sonnol.Gan; for (int i = 0; i < 4; i++)
            {
                var s = all[i].a; var n = N[i]; if (jt[i] < 0) { var to = new Vector2(n.p.x + .02f, n.p.y + .21f); if (Gagi(s, to, 3.5f - .13f * i, dt, Yw(Vector2.down), 11) || (to - s.p).magnitude < .10f) { jt[i] = 0; s.v = Vector2.zero; Noh(s); var q_ = n; Jse(s, "줍기", false, (q, d) => JubJa(s, q_, q), (q, d) => JubSon(s, q_, q), .14f); } }
                else { jt[i] += dt; s.t = jt[i]; if (!jip[i] && jt[i] > .17f) { jip[i] = true; n.by = s; Sfx.Play(s.m.Ear, Baseurak, .5f); } if (jt[i] > .34f && n.open < 1) { if (n.open == 0) Sfx.Play(s.m.Ear, Baseurak, .35f, 1.25f); n.open = Mathf.Min(1, n.open + dt / .22f); Jeop(n, S(n.open)); } }
            }
            if (jt[0] >= 0) mt = jt[0]; Me.m.t.bogi = mt > .3f && mt < 1.05f ? N[0].t.position : mt >= 1.05f ? cam.transform.position : (Vector3?)null; if (mt > .62f && !heard) { heard = true; Me.k.a.Face(3); } if (mt > 1.05f && !flip) { flip = true; Snd("flap", .4f, 1.5f); Me.k.a.Face(2); Me.m.Pyo(null); }
            if (mt > 1.25f && !said) { said = true; Mal(all[1].a, true, all[1].mal); } if (mt > 1.9f && haen.Add("읽음")) { sayIn = 0; Mal(Me, true, Dap_ == 0 ? "우리 엄마 하얀 모자 썼는데." : Dap_ == 1 ? "안경 쓴 아저씨가 어디 있지?" : Dap_ == 2 ? "할머니다. 할머니 어디 계시지?" : "빨간 모자 쓴 사람."); }
            Boneun(dt); foreach (var h in hubo) HuboGada(h, dt); ShotJ(mt); yield return null;
        }
        foreach (var n in N) n.t.gameObject.SetActive(false); for (int i = 1; i < 4; i++) { var j = all[i]; j.st = 0; Jse(j.a, "뛰기", true, (q, d) => { }); } Me.m.t.bogi = null; Me.k.a.Face(0);
    }

    static Sibeom Kadeu(Sibeom c) { c.transform.GetChild(0).localScale = Vector3.one * .86f; return c; }      // 하는 법 두 줄이 들어가서 커진 카드를 조금 줄임. 안 줄이면 내 몸이 가림
    // 다 쓴 카드를 뗌. 동그라미가 다 쳐지면(.26초) 바로 걷음. 다음 카드랑 같이 떠 있지 않게
    static IEnumerator Tteda(Sibeom c) { c.Jal(); var g = c.GetComponent<CanvasGroup>(); for (float t = 0; t < .46f; t += Real.Dt) { if (!c) yield break; if (t > .28f) g.alpha = 1 - (t - .28f) / .18f; yield return null; } if (c) Destroy(c.gameObject); }
    // ── 덕배 먼저 ── 이야기에서 처음 한 번. 덕배가 할아버지 손을 덥석 잡고 끌고 나가는 동안 카드 속 마우스가 그 손이랑 같이 움직임
    Jjak bo; IEnumerator Meonjeo()
    {
        var j = all[1]; bo = j; phase = "덕배 먼저"; var K = new Vector2(Kx, Kz); card.Nugu(j.a.k.name + " 먼저"); bool wa = false; camT = 0; Jse(Me, "뛰기", true, (q, d) => { }); foreach (var e in all) if (e.jong > 0) { e.a.p = e.b.p + (e.jong == 1 ? new Vector2(.34f, -.40f) : new Vector2(.30f, -.42f)); e.a.yaw = Yw(new Vector2(-.6f, .8f)); e.a.v = Vector2.zero; e.hi = false; Noh(e.a); } Me.p = K + new Vector2(.25f, 1.5f); Me.v = new Vector2(-.5f, -3.4f);
        void Jang(float dt) { camT += dt; if (!wa && Gagi(Me, K, 3.6f, dt, Yw(j.b.p - K))) { wa = true; Me.v = Vector2.zero; Noh(Me); Jse(Me, "봄", false, (q, d) => BomJa(q, j), null, .2f); } Hana(dt); ShotB(j); }
        var A = j.b.p + new Vector2(-.50f, .18f); j.a.p = A + new Vector2(-.55f, 2.3f); j.a.v = new Vector2(.9f, -4); j.a.yaw = Yw(A - j.a.p); for (float t = 0; t < 1.7f; t += Time.deltaTime) { float dt = Time.deltaTime; card.Mat(.03f); bool w = Gagi(j.a, A, 4.4f, dt, Yw(j.b.p - A)); Jang(dt); if (w) break; yield return null; }
        j.a.v = Vector2.zero; j.st = 1; j.p = j.b.p; j.dir = new Vector2(-.90f, .44f).normalized; j.D = .55f; j.v = .5f; j.raw = j.T = j.slip = 0; Dwim(j); Snd("chak", .30f, 1.1f); for (float t = 0; t < 1.45f; t += Time.deltaTime) { float dt = Time.deltaTime; Gada(j, Mathf.Clamp(((t < .16f ? 0 : Dang) - j.raw) * 9, -1, .95f) * dt, true, dt); card.Mat(Mathf.Lerp(.24f, .59f, j.T)); Jang(dt); yield return null; }
        // 할아버지는 허리가 아파서 서고, 나머지는 내가 나설 때까지 기다림
        Swim(j); j.gida = true; j.slip = 0; bo = null; foreach (var e in all) if (e.jong > 0) { e.a.p = Gyeot(e); e.a.yaw = Yw(e.b.p - e.a.p); Noh(e.a); } card.Nugu("내 차례", true); Me.m.t.bogi = null;
    }

    // ── 찾기 ── 마우스가 가리키는 손. 가까운 사람이 나를 돌아봄. 누르면 뛰어가 손을 잡고, 끌면 일으켜 세움
    public static float Kx = 9.85f, Kz = -9.0f;
    IEnumerator Chatgi()
    {
        phase = "찾기"; jom = new Vector2(-.12f, .02f); chat = 0; var K = new Vector2(Kx, Kz); if (!first || !story) Jse(Me, "뛰기", true, (q, dt) => { }); live = !first; bool dda = false; camT = 0; if (first) { card = Kadeu(Sibeom.Pyeo(hud, "엄마 찾기", Dap_ == 0 ? "엄마 찾아서" : "그 사람 찾아서", "누른 채 끌기", OreunGil, 2.1f, true)); if (story) { yield return Meonjeo(); phase = "찾기"; chat = camT = 0; } }
        while (true)
        {
            float dt = Time.deltaTime; chat += dt; camT += dt; if (!dda) { if (Gagi(Me, K, 4.2f, dt, Me.yaw)) dda = true; if (dda || (K - Me.p).magnitude < .25f) { dda = true; Me.v = Vector2.zero; Jse(Me, "가리킴", false, (q, d) => GarikJa(q, d), (q, d) => GarikSon(q), .16f); } }
            jom += Sonnol.Gan; float as_ = Lens.aspect * .5f; jom = new Vector2(Mathf.Clamp(jom.x, -as_ * .98f, as_ * .22f), Mathf.Clamp(jom.y, -.30f, .36f)); Goreugi(dt); if (dda) { Me.yaw = Mathf.LerpAngle(Me.yaw, Yw(new Vector2(2.7f, -2.0f)), 1 - Mathf.Exp(-dt * 10)); Me.p = Vector2.Lerp(Me.p, K, dt * 6); Noh(Me); }
            if (chat > 6.5f && !wave_) { wave_ = true; Dap.wave = .001f; sayIn = 0; Mal(Dap, true, Dap_ == 0 ? "엄마 여기 있어!" : Dap_ == 2 ? "나 찾는 거 아니여?" : "저요? 저 여기 있는데요."); }
            Hana(dt); ShotC(dt); bool neut = chat > 24 || ranks >= 3; if (neut) sel = Dap; if ((Click || neut) && sel != null && (dda || teul > 0 && camT > .30f)) { bool ok = false; var c = sel; yield return Japgi(c, r => ok = r); if (ok) break; phase = "찾기"; dda = false; camT = 0; Jse(Me, "뛰기", true, (q, d) => { }); }
            yield return null;
        }
    }
    static readonly System.Func<float, Vector3> OreunGil = u => u < .22f ? new Vector3(-58, 0, 0) : u < .62f ? new Vector3(Mathf.Lerp(-58, 58, S(.28f, .58f, u)), 0, 1) : new Vector3(Mathf.Lerp(58, -58, S(.72f, .98f, u)), 0, 0), NeutGil = u => u < .08f ? new Vector3(-58, 0, 0) : u < .32f ? new Vector3(Mathf.Lerp(-58, 60, S(.12f, .30f, u)), 0, 1) : u < .52f ? new Vector3(60, 0, 1) : u < .68f ? new Vector3(Mathf.Lerp(60, 2, S(.52f, .62f, u)), 0, 1) : u < .88f ? new Vector3(Mathf.Lerp(2, 60, S(.68f, .80f, u)), 0, 1) : new Vector3(Mathf.Lerp(60, -58, S(.89f, 1, u)), 0, 0);
    Vector3 JomAt { get { var r = Lens.ViewportPointToRay(new Vector3(.5f + jom.x / Lens.aspect, .5f + jom.y, 0)); var o = L(r.origin); var d = stage.InverseTransformDirection(r.direction); float k = d.z < -.05f ? (-11.2f - o.z) / d.z : 5; return W(o + d * Mathf.Clamp(k, 2, 9)); } }
    Vector2 Hwa(Vector3 w) { var v = Lens.WorldToViewportPoint(w); return new Vector2((v.x - .5f) * Lens.aspect, v.y - .5f); }
    // 가리키는 데서 제일 가까운 어른. 고른 사람은 조금 더 붙어 있음
    void Goreugi(float dt)
    {
        Hubo best = null; float bd = .155f; foreach (var h in hubo) { Vector2 a = Hwa(h.m.Head + Vector3.up * .06f), b = Hwa(W(V3(h.p, .25f))), d = b - a, q = jom - a; float u = Mathf.Clamp01(Vector2.Dot(q, d) / Mathf.Max(1e-5f, d.sqrMagnitude)), r = (q - d * u).magnitude - (h == sel ? .035f : 0); if (r < bd) { bd = r; best = h; } }
        if (best == null && chat > 12) best = Dap; if (best != sel) { sel = best; if (sel != null) { sel.seeT = 0; Snd("tok", .10f, 1.5f); } Boyeo(sel); }
    }
    // 누른 사람한테 뛰어가 손을 잡음. 버티다 쑥. 맞으면 ok(true)
    IEnumerator Japgi(Hubo c, System.Action<bool> ok)
    {
        phase = "일으키기"; float raw = 0; var side = new Vector2(-.50f, .866f); var A = c.p + side * .70f; foreach (var h in hubo) if (h != c && (h.p - A).magnitude < .50f) { side = new Vector2(-.12f, .993f); A = c.p + side * .70f; break; }      // 옆에 앉은 사람이랑 안 겹치게 비켜 섬
        float sy = Yw(side) + yoB, no = 0; Snd("sabak", .3f, 1.2f); Na.G = W(V3(c.p + side * .36f, .72f)); var gu = W(V3(c.p, c.an ? .62f : .92f)); Jse(Me, "뻗고 감", true, (q, d) => PpeodeoJa(q, gu), null, .10f); for (float t = 0; t < 1.0f; t += Time.deltaTime) { float dt = Time.deltaTime; raw = Mathf.Max(0, raw + (Pad.Hit ? Kkeun(Sonnol.Gan) : 0)); c.seeT = Mathf.Min(c.seeT, .3f); bool w = Gagi(Me, A, 5.6f, dt, sy, 26); Hana(dt); ShotI(c, dt, 0); if (w || (A - Me.p).magnitude < .10f) break; yield return null; }
        Me.p = A; Me.v = Vector2.zero; Me.yaw = sy; Noh(Me); Na.tb.Put(0); Jse(Me, "당김", false, (q, d) => DangJa(q, d), (q, d) => DangSon(q), .12f); c.jse = ""; HuboJse(c, "잡힘", .14f); Boyeo(null); Thud(.045f); Snd("chak", .35f, 1.1f); Rumble(.4f, .06f); Me.m.Pyo(null); cam.Shake(.06f); float T = 0, tt = 0; bool ppok = false; raw = Mathf.Min(raw, .10f);
        while (!ppok)
        {
            float dt = Time.deltaTime; tt += dt; raw = Pad.Hit ? Mathf.Max(0, raw + Kkeun(Sonnol.Gan)) : Mathf.MoveTowards(raw, 0, dt * .5f); if (tt > 9 && no > 2 || ranks >= 3) raw = T * .26f + dt * .4f; float was = T; T = Mathf.Clamp01(raw / .26f); Na.T = T; c.dg = T; Me.m.Pyo(T > .35f ? "him" : null); if (T > was + .001f && Random.value < dt * 16) Sfx.Play(ear, Ppodeuk, .18f + .22f * T, .9f + .5f * T); if (T >= .97f) ppok = true; no = Pad.Hit ? 0 : no + dt; if (no > 1.1f && !c.dap || tt > 5 && !c.dap) break; Me.p = A + side * .10f * T; Noh(Me); SonGu(c, T); Hana(dt); ShotI(c, dt, T); yield return null;
        }
        // 쑥
        if (ppok) { Thud(.06f); Snd("pop", .5f, .8f); Snd("flap", .35f, .9f); Rumble(.8f, .09f); cam.Shake(.14f); cam.Punch(.22f); puffs.Dust(c.p, .5f, 8); } bool right = c.dap && ppok; ok(right); if (right) { if (card) { StartCoroutine(Tteda(card)); card = null; } live = true; yield break; }
        // 딴 사람
        teul++; c.ppok = true; c.wrong = true; c.see = 1; c.seeT = 0; Eol(c, 3); sayIn = 0; Mal(c, true, Dap_ == 0 ? new[] { "어? 나 말이야? 난 너네 엄마 아닌데.", "나? 나 아닌데. 엄마 저기 있을걸?", "얘, 나는 민재 엄마야." } : new[] { "나 말이야? 나 아닌 거 같은데.", "쪽지 다시 봐 봐.", "나 아니야. 딴 사람 찾아봐." }); Me.m.Pyo("eo", .7f); for (float t = 0; t < 1.05f; t += Time.deltaTime) { float dt = Time.deltaTime; T = Mathf.MoveTowards(T, 0, dt * 5); Na.T = T; c.dg = T; if (t > .30f) Jse(Me, "꾸벅", false, (q, d) => KkubeokJa(q), null, .14f); if (t > .30f && c.jse == "잡힘") { c.jse = ""; HuboJse(c, "도로", .22f); } SonGu(c, T); if (t > .42f && haen.Add("죄송" + teul)) { if (teul == 1) Shout(My, "죄송합니다!"); } Hana(dt); ShotI(c, dt, 0); yield return null; }
        c.jse = ""; HuboJse(c, "원래", .3f); jom = Vector2.Lerp(jom, Hwa(c.m.Head), .3f);
    }
    // 끈 만큼. 찾을 때는 내 쪽(화면 오른쪽 아래)이면 다 됨
    static float Kkeun(Vector2 d) => Mathf.Abs(d.x) > Mathf.Abs(d.y) ? d.x : d.x * .4f - d.y;

    // ── 끌고 뛰기 ──
    IEnumerator Kkeulgo()
    {
        phase = "끌기"; var c = Dap; Na.b = c; Na.p = c.p; Na.dir = (Me.p - c.p).normalized; Na.D = (Me.p - c.p).magnitude; Na.T = .5f; Na.raw = Pad.Hit ? .5f * Dang : 0; Na.v = 1.2f; Na.start = clock; Na.ma = cheo ? 1.7f : 1; hubo.Remove(c); Dwim(Na); c.m.Eol(2); bool pyeo = !first; sayIn = 0; Mal(Me, true, Dap_ == 0 ? new[] { "엄마 빨리!", "엄마! 뛰어!" } : Dap_ == 2 ? new[] { "할머니, 저랑 가요!" } : new[] { "아저씨, 저랑 뛰어요!" }); sayIn = 1.3f; int tag = 0; bool pull = false; camT = 0;
        while (true)
        {
            float dt = Time.deltaTime; camT += dt; if (!pyeo && camT > .50f) { pyeo = true; card = Kadeu(Sibeom.Pyeo(hud, "엄마 끌기", "누른 채 끌고", "덜렁대면 늦추기", NeutGil, 2.4f)); } bool jwi = Pad.Hit; Gada(Na, Kkeun2(Sonnol.Gan), jwi, dt); Hana(dt); ShotK(dt, false); if (Na.st == 2) pull = false; else if (Na.T > .75f) pull = true; if (card && pull && Na.st == 1 && Na.T < .4f && Na.slip < .1f) { card.Jal(); card = null; }
            if (Na.st == 1) { if (Na.slip > .58f && !warn) { warn = true; sayIn = 0; Mal(Na.b, true, Dap_ == 0 ? "야야, 신발 벗겨져!" : "신발 벗겨진다!"); } MomMal(); } int r = 1 + all.Count(j => j != Na && (j.done || j.st > 0 && Ap(j) < Ap(Na))); if (r != tag && camT > .8f) { tag = r; hud.Tag(r + "등"); } if (Na.done) break; if (ranks >= 3 && Ap(Na) > Kkeut_ + 3.5f) break; if (camT > 70) break; yield return null;
        }
    }
    static float Kkeun2(Vector2 d) => d.x * .97f - d.y * .22f;      // 뛸 때는 가는 쪽(오른쪽)이 당김, 되돌리면 늦춤
    static float Ap(Jjak j) => Mathf.Min(j.a.p.x, j.b != null ? j.b.p.x : 99);
    // 엄마가 하는 말. 갈수록 숨참
    void MomMal()
    {
        if (sayIn > 0) return; float far = Mathf.InverseLerp(12, Kkeut_, Na.p.x); if (Dap_ != 0) { Mal(Na.b, false, far < .5f ? new[] { "야, 천천히 좀 가자.", "너 몇 반이냐?" } : new[] { "다 왔어?", "아이고 숨차." }); sayIn = R(3, 4.5f); return; }
        if (Na.T > .8f && far < .45f) Mal(Na.b, false, "야, 엄마 구두 신었어.", "좀 천천히 가.", "너 언제 이렇게 힘이 세졌어?"); else if (Na.T > .75f) Mal(Na.b, false, "앞에 보고 뛰어!", "엄마 숨차.", "손 아파."); else if (Na.T < .3f && Na.v < 1.5f) Mal(Me, false, "엄마, 좀 뛰어!", "빨리 가야 돼."); else if (far > .6f) Mal(Na.b, false, "다 왔어?", "엄마 숨차."); else return; sayIn = R(2.6f, 4.2f);
    }

    // ── 규칙 ── gan은 이번에 끈 만큼(화면 높이가 1), jwi는 쥐고 있나. 애들도 같은 걸로 감
    void Gada(Jjak j, float gan, bool jwi, float dt)
    {
        if (dt <= 0) return; j.tt += dt; if (j.st == 2) { Sinneun(j, dt); return; } if (j.st == 3) { Meomchum_(j, dt); return; } if (j.st != 1) return; j.jwi = jwi;
        float was = j.T; j.raw = j.done ? Mathf.MoveTowards(j.raw, 0, dt * .6f) : jwi ? Mathf.Clamp(j.raw + gan, 0, Dang * 1.18f) : Mathf.MoveTowards(j.raw, 0, dt * .8f); j.T = Mathf.Clamp01(j.raw / Dang); float up = Mathf.Max(0, j.T - was), rate = up / dt;
        // 당기는 순간 앞으로 딸려 옴. 확 잡아채면 신발도 그만큼 빠짐. 뒤로 갈수록 신발이 헐거워짐
        j.v += up * .75f; j.slip += up * .5f * Mathf.Clamp01((rate - 5) / 5); float top = Mathf.Lerp(Neurin, Ppareun, Mathf.Pow(j.T, .85f)) * j.nop; if (j.done) top = 0; j.v = Mathf.MoveTowards(j.v, top, (top > j.v ? Kasok : j.done ? j == Na ? 2.3f : 3.2f : 2.6f) * dt);
        if (j.T > .60f) { j.low = 0; j.slip += Mathf.Pow((j.T - .60f) / .40f, 1.25f) / Ppaji * j.ma * (1 + .35f * Mathf.Clamp01(-j.p.x / 14)) * dt; } else if (j.T < .44f && !(j == Na && cheo && j.beot == 0)) { j.low += dt; if (j.slip > .02f && j.low > .20f) { j.kong -= dt; if (j.kong <= 0) { j.kong = .12f; j.slip = Mathf.Max(0, j.slip - .55f); j.ppok = 1; Kongkong(j); } } } float han = 1; if (j == Na && cheo && j.beot == 0) { han = j.tt < 1.3f ? 9 : .62f; if (j.tt > 3) j.slip += dt * .9f; } if (j.slip >= han && !j.done) { Beotgyeo(j); return; }
        // 자기 줄로 들어서면서 감
        var to = new Vector2(j.p.x - 2.3f, j.lane) - j.p; float a0 = Mathf.Atan2(j.dir.y, j.dir.x) * Mathf.Rad2Deg, a1 = Mathf.Atan2(to.y, to.x) * Mathf.Rad2Deg; a0 = Mathf.MoveTowardsAngle(a0, a1, 130 * dt) * Mathf.Deg2Rad; j.dir = new Vector2(Mathf.Cos(a0), Mathf.Sin(a0)); j.p += j.dir * j.v * dt; if (!j.done && Ap(j) < Kkeut_) Deureo(j); if (j.done && j.v < .45f) { j.st = 3; j.g = 0; } Jjakjari(j, dt);
    }
    // 신발이 벗겨짐. 어른이 끄는 짝은 숨이 차서 섬
    void Beotgyeo(Jjak j)
    {
        j.st = 2; j.g = j.g1 = 0; j.beot++; j.dan = 0; j.slip = 1; if (j == Na && cheo && j.beot == 1) { j.ma = 1; warn = false; } if (j.jong == 2 || j.b.sin == null) { Swim(j); Mal(j.b, false, "아이고, 잠깐만.", "야, 나 숨 좀."); return; }
        Sinnal(j); Jse(j.b, "깽깽", false, (q, d) => KkaengJa(j, q, d), (q, d) => KkaengSon(j, q), .10f); Jse(j.a, "기다림", false, (q, d) => GidarJa(j, q, d), (q, d) => GidarSon(j, q), .16f); float k = Near(j.a.k); Sfx.Play(ear, "pop", .5f * k, 1.35f); Sfx.Play(ear, "hwik", .4f * k, 1.1f); Eol(j.b, 3); if (j == Na) { Thud(.075f); Rumble(.8f, .1f); cam.Shake(.12f); Me.m.Pyo("eo", .5f); sayIn = 0; if (Dap_ == 0) Mal(j.b, true, j.beot == 1 ? new[] { "엄마 신발! 신발!" } : j.beot == 2 ? new[] { "또 벗겨졌잖아!" } : new[] { "아우, 맨발로 뛸까 보다.", "너 때문에 못 살아 진짜." }); else Mal(j.b, true, j.beot == 1 ? new[] { "내 신발! 신발!" } : new[] { "아이고, 또 벗겨졌네.", "신발 좀 신고 가자." }); }
        else if (j.jong == 0) Mal(j.b, false, "어이구, 내 신발!", "야 이놈아, 신발!");
    }
    // 숨차고 허리 아파서 잠깐 섬
    void Swim(Jjak j) { j.st = 2; j.g = 0; j.swim = true; Jse(j.b, "숨", false, (q, d) => SumJa(j.b, q), (q, d) => SumSon(j.b, q), .22f); if (j.jong == 0) Jse(j.a, "기다림", false, (q, d) => GidarJa(j, q, d), (q, d) => GidarSon(j, q), .2f); else Jse(j.a, "멀뚱", false, (q, d) => MeolJa(j, q), null, .2f); Eol(j.b, 3); }
    void Deureo(Jjak j)
    {
        j.done = true; j.rank = ++ranks; j.time = clock; if (j == Na) { } gwan.Up(Blue(j.a.k) ? 0 : 1, j.rank == 1 ? 1 : .6f, 2); if (j.rank == 1) { cut_ = new Vector2(j.p.x, j.p.y); foreach (var s in dwi) if (Blue(s.k) == Blue(j.a.k)) { s.m.Igim(s.k.id * .23f); s.jse = "만세"; s.k.a.Face(2); } }
        if (j != Na) { j.a.k.a.Face(j.jong == 2 ? 3 : 2); if (Na.done) return; sayIn = 0; if (j.jong == 0) Mal(j.a, true, "할아버지 짱!", "들어왔다!"); else if (j.jong == 1) Mal(j.a, true, "아줌마 고맙습니다!"); else Mal(j.a, true, "아저씨, 손 좀 놔 주세요."); }
    }
    Vector2? cut_;

    // ── 한 장 ── 나 말고 나머지가 하는 일
    void Hana(float dt)
    {
        _ = Sonnol.Gan; if (dt <= 0) return; sayIn -= dt; if (live) clock += dt; foreach (var j in all) if (j != Na && j != bo) Ttara_(j, dt); foreach (var h in hubo) HuboGada(h, dt); Boneun(dt); Ddi(dt, cut_); cut_ = null;
    }
    // 구경하는 애들. 가까이 오면 주먹 흔듦
    void Boneun(float dt) { bool on = all.Any(j => j.st == 1 && j.p.x < -7); foreach (var s in dwi) if (on && s.jse == "구경") { s.jse = "응원"; s.m.Eung(s.k.id * .37f); s.k.a.Face(6); } }
    static Vector2 Gyeot(Jjak j) => j.b.p + (j.jong == 2 ? new Vector2(.62f, .10f) : j.jong == 1 ? new Vector2(-.12f, .46f) : new Vector2(-.62f, .22f));      // 제 어른 옆에 설 자리
    // 나설 때가 됐나. 첫 판에는 내가 신발 한 번 신기고 나서야 나섬
    bool Nasel(Jjak j) => live && (clock > j.start || Na.st > 0 && Na.p.x < j.p.x + j.ap) && (!cheo || Na.beot > 0 && Na.st == 1 || clock > j.start + 7);
    // 딴 애들. 제 어른한테 뛰어가서, 때가 되면 손잡고 나섬
    void Ttara_(Jjak j, float dt)
    {
        if (j.st == 0)
        {
            var A = Gyeot(j); if (!j.hi || Gagi(j.a, A, 3.5f, dt, Yw(j.b.p - A))) j.hi = false; if (!j.hi && j.a.jse == "뛰기") { j.a.v = Vector2.zero; Jse(j.a, "멀뚱", false, (q, d) => MeolJa(j, q), null, .2f); }
            if (!j.hi && Nasel(j)) { j.st = 1; j.dir = Vector2.left; j.p = j.b.p; j.D = .62f; j.hi = true; j.v = .8f; j.ma = 1; Dwim(j); if (j.jong == 0) { sayIn = Mathf.Min(sayIn, 0); Mal(j.a, false, "할아버지 빨리요!"); } } return;
        }
        if (j.gida) { if (Nasel(j)) { j.gida = false; j.g = 9; } else { Gada(j, 0, false, dt); return; } }
        // 처음엔 조금 천천히. 앞서면 살짝 늦추고, 뒤처지면 어려울수록 따라붙음. 끝에서는 안 봐줌
        float mine = Na.b != null ? Ap(Na) : 11.5f, gap = Ap(j) - mine; j.nop = j.done ? 1 : Mathf.Lerp(.86f, 1.03f, hard) * (1 + Mathf.Min(Mathf.Lerp(.02f, .10f, hard) * Mathf.Clamp01((j.p.x + 14) / 6), Mathf.Max(-.10f, gap * .05f))); if (Na.st == 1 && Mathf.Abs(gap) < .9f && Mathf.Abs(Na.p.y - j.p.y) < .62f && gap > -.2f) j.nop *= .55f; Meori(j, j.a.k.skill, dt, out var gan, out var jwi); Gada(j, gan, jwi, dt);
    }

    // ── 딴 애들 머리 ── 시험 손도 같은 머리. 신발 빠진 걸 조금 늦게 보고, 솜씨만큼 늦게 늦춤
    void Meori(Jjak j, float s, float dt, out float gan, out bool jwi)
    {
        jwi = true; gan = 0; if (j.st != 1 || j.done) { j.hi = true; j.wait = Mathf.Lerp(.5f, .05f, s) * R(.6f, 1.4f); j.seen = 0; return; } j.wait -= dt; j.seen = Mathf.Lerp(j.seen, j.slip, 1 - Mathf.Exp(-dt / Mathf.Lerp(.40f, .05f, s))); float hi = Mathf.Lerp(.78f, 1, s), lo = Mathf.Lerp(.02f, .30f, s);
        if (j.jong == 1) { hi = Mathf.Lerp(.56f, .74f, s); lo = .34f; }
        if (j.hi) { if (j.seen > j.lim) { j.hi = false; j.wait = Mathf.Lerp(.90f, .05f, s) * R(.5f, 1.5f); } } else if (j.seen < .10f && j.wait < 0) { j.hi = true; j.lim = Mathf.Clamp(Mathf.Lerp(.74f, .80f, s) + Bell() * (.05f + .37f * Mathf.Pow(1 - s, 1.6f)), .3f, 1.6f); j.wait = 0; }
        float to = (j.hi && j.wait < 0 || j.hi && j.tt > .3f ? hi : lo) * Dang; gan = Mathf.Clamp((to - j.raw) * Mathf.Lerp(6, 14, s), -2.2f, Mathf.Lerp(.7f, 1.0f, s)) * dt;
    }
    float bt, bw, bgo; Hubo bh; int bn = -1; Vector2 bv; bool bp;
    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kE = false; float dt = Mathf.Max(.004f, Time.deltaTime); if (all.Count == 0) return; if (bn != bouts) { bn = bouts; bh = null; bt = 0; } Vector2 go = Vector2.zero;
        if (mak == 1 || mak == 2 && phase == "끌기") { bt -= dt; if (bt < 0) { bt = R(.05f, .30f); bv = mak == 2 ? new Vector2(1, 0) : new Vector2(R(-1, 1), R(-.6f, .6f)).normalized; bp = mak == 2 || Random.value < .85f; } go = bv * 3; press = bp; mv = go * dt * 1080; return; }
        if (phase == "찾기")
        {
            if (t < Mathf.Lerp(1.7f, .7f, skill)) { bh = null; return; } if (bh == null || bh.wrong) { bh = gol >= 0 && teul == 0 ? hubo[Mathf.Min((int)gol, hubo.Count - 1)] : Random.value < Mathf.Lerp(.55f, .97f, skill) ? Dap : hubo[Random.Range(0, hubo.Count)]; bt = Mathf.Lerp(.5f, .12f, skill); } var to = Hwa(bh.m.Head) - jom; go = Vector2.ClampMagnitude(to * Mathf.Lerp(3, 8, skill), Mathf.Lerp(.5f, 1.5f, skill)); if (sel == bh) bt -= dt; press = bt < 0 && sel == bh;
        }
        else if (phase == "일으키기") { press = true; go = new Vector2(.85f, -.35f) * Mathf.Lerp(.5f, 1.1f, skill); }
        else if (phase == "끌기") { Meori(Na, skill, dt, out var g, out press); go = new Vector2(g / dt / .97f, 0); }
        mv = go * dt * 1080;
    }

    // ── 카메라 ──
    public static float camR = 47, camF = 3.45f, camH = .80f, camL = .72f, camV = 40, cX = 10.15f, cY = 1.14f, cZ = -5.75f, lX = 10.95f, lY = .80f, cV = 46;
    // 쪽지. 넷을 앞에서 낮게 보다가 내 앞으로
    void ShotJ(float mt, bool cut = false) { cam.clear = true; var a = new Vector3(Me.p.x, 0, notes[0].p.y + .21f); if (mt < .30f) Glide(new Vector3(10.15f, .52f, -10.35f), new Vector3(10.28f, .66f, -6.4f), 45, .3f, cut); else Glide(a + new Vector3(.34f, .97f, -1.50f), a + new Vector3(-.05f, .96f, 0), 35, .40f); }
    // 찾기. 내 등 뒤 왼쪽에서 낮게. 가리키는 쪽으로 조금 따라 봄
    void ShotC(float dt) { cam.clear = true; Glide(new Vector3(cX, cY, cZ), new Vector3(lX - jom.x * .35f, lY + jom.y * .2f, -11.2f), cV, camT < .8f ? .42f : .3f, chat < .05f); }
    // 덕배 먼저. 덕배랑 할아버지를 앞에서 비스듬히. 카드가 오른쪽을 가리니 둘은 조금 왼쪽에
    void ShotB(Jjak j) { cam.clear = true; var p = Vector2.Lerp(j.b.p, j.a.p, .45f); if (j.st == 0) p = j.b.p + new Vector2(-.15f, .20f); var m = new Vector3(p.x - .24f, 0, p.y - .22f); Glide(m + new Vector3(-2.30f, .95f, 2.45f), m + new Vector3(0, .80f, 0), 42, .26f, camT < .04f); }
    // 일으키기. 둘이 옆에서 다 보임
    void ShotI(Hubo c, float dt, float T) { cam.clear = true; var m = new Vector3(c.p.x - .20f, 0, c.p.y + .32f) + (card ? new Vector3(-.33f, 0, .23f) : Vector3.zero); Glide(m + new Vector3(1.42f, 1.0f, 2.05f), m + new Vector3(-.05f * T, c.an ? .64f : .86f, 0), c.an ? 39 : 43, .30f); }
    // 끌기. 앞쪽 비스듬히에서 낮게, 둘 얼굴이 다 보이게. 일으키던 자리에서 앞쪽으로 돌아 나옴
    float cx_, cz_, ca_, cd_, ch_, cl_, cv_; void ShotK(float dt, bool cut)
    {
        cam.clear = true; float x = Mathf.Lerp(Na.b.p.x, Me.p.x, .52f), z = Mathf.Lerp(Na.b.p.y, Me.p.y, .5f), far = camF * (1 + .05f * Mathf.InverseLerp(1, 2.5f, Na.v)); if (camT < .03f && !cut) { ck_ = first ? .42f : 0; cx_ = x; cz_ = z; ca_ = 122; cd_ = 2.6f; ch_ = 1.0f; cl_ = .78f; cv_ = 42; } if (cut) { cx_ = x; cz_ = z; ca_ = camR; cd_ = far; ch_ = camH; cl_ = camL; cv_ = camV; }
        float a = 1 - Mathf.Exp(-dt * Mathf.Lerp(.6f, 3.4f, S(camT / .5f))), b = 1 - Mathf.Exp(-dt * 3.6f); ca_ = Mathf.Lerp(ca_, camR, a); cd_ = Mathf.Lerp(cd_, far, b); ch_ = Mathf.Lerp(ch_, camH, b); cl_ = Mathf.Lerp(cl_, camL, b); cv_ = Mathf.Lerp(cv_, camV, b); cx_ = Mathf.Lerp(cx_, x + (Na.st == 2 ? .30f : -.06f), 1 - Mathf.Exp(-dt * 7)); cz_ = Mathf.Lerp(cz_, z, 1 - Mathf.Exp(-dt * 7)); if (camT > .30f) ck_ = Mathf.MoveTowards(ck_, card && Na.st == 2 ? -.40f : 0, dt * (card && Na.st == 2 ? 1.3f : .65f)); float r = ca_ * Mathf.Deg2Rad, k = cut ? 0 : ck_; var m = new Vector3(cx_ - Mathf.Sin(r) * k, 0, cz_ - Mathf.Cos(r) * k); Glide(m + new Vector3(-Mathf.Cos(r) * cd_, ch_, Mathf.Sin(r) * cd_), m + new Vector3(0, cl_, 0), cv_, .14f, cut);
    }

    // ── 끝 ── 선생님이 쪽지랑 사람을 번갈아 보고, 등수
    IEnumerator Kkeut()
    {
        phase = "들어옴"; hud.Tag(); if (card) { card.Chiwo(); card = null; } int rank = Na.done ? Na.rank : 4; bool win = rank == 1; var dk = all[1]; score[dk.done && (!Na.done || dk.rank < rank) ? 1 : 0] = 1; hard = Mathf.Clamp(hard + (win ? .10f : rank == 2 ? -.04f : -.12f), .05f, .95f); last = $"{bouts + 1}판 {(win ? "이김" : "짐")} {rank}등 {clock:0.0}초(찾기 {Na.start:0.0}, 뛰기 {clock - Na.start:0.0}), 틀림 {teul} 벗겨짐 {Na.beot}, 딴 애들 {string.Join(" ", all.Skip(1).Select(j => $"{j.a.k.name} {(j.done ? j.time.ToString("0.0") + "초" : "안 옴 " + Ap(j).ToString("0.0"))} {j.beot}번"))}";
        if (!Na.done) { Na.done = true; Na.rank = 4; Na.p = new Vector2(Kkeut_ + .9f, Na.lane); Na.dir = Vector2.left; if (Na.st == 2) { Na.b.sin.off = false; Na.st = 1; Dwim(Na, true); } Na.v = 1.4f; Na.T = .2f; ShotE(0, true); }
        var n = notes[0]; bool a = false, b = false, d_ = false; n.t.gameObject.SetActive(true); n.by = null; float mo = 0; for (float t = 0; t < 6 && mo < 3.1f; t += Time.deltaTime)
        {
            float dt = Time.deltaTime; Gada(Na, 0, false, dt); Hana(dt); bool seon = Me.jse is "보여줌" or "만세" or "내림"; if (seon) mo += dt; if (rank < 4 && mo > 2.70f && Me.jse != "내림") Naerim(n); if (Na.st == 3 && !seon) { Jse(Me, "걸어감", true, (q, d) => { }); if (Gagi(Me, new Vector2(-15.62f, -8.0f), 2.8f, dt, Yw(new Vector2(-1, -.22f)), 12)) { Me.v = Vector2.zero; Noh(Me); Jse(Me, "보여줌", false, (q, d) => BoyeoJa(q), (q, d) => BoyeoSon(q, n), .22f); } Eol(Na.b, 4); } if (Me.jse != "보여줌" && Me.jse != "내림") n.t.position = Vector3.down * 9; sam.lookW = 1; sam.look = mo < .15f ? Me.m.Head : mo < .55f ? n.t.position : mo < 1.0f ? Na.b.m.Head : n.t.position; if (mo > .12f && !a) { a = true; sayIn = 0; talk.Hush(); Mal(Me, true, Dap_ == 0 ? "우리 엄마요!" : "찾아왔어요!"); }
            if (mo > .85f && !b) { b = true; Sam("맞네."); sam.Face(2); } if (mo > 1.35f && !d_) { d_ = true; hud.low = false; hud.bigX = -520; hud.Big(rank == 4 ? "꼴찌" : rank + "등", 1.5f, win ? Gold : rank < 4 ? Cream : Pale); Snd(win ? "win" : rank < 4 ? "ting" : "lose", .7f); Me.m.Pyo(rank == 4 ? "ul" : null, 9); Me.k.a.Face(rank == 4 ? 4 : 2); if (win) { Confetti(new Vector3(Me.p.x, 2.3f, Me.p.y + .2f), 60, 1.4f); Jse(Me, "만세", false, null, null, .1f); Me.m.Igim(); n.t.gameObject.SetActive(false); } }
            if (Me.jse == "만세") { var c = L(cam.transform.position); Me.yaw = Mathf.MoveTowardsAngle(Me.yaw, Yw(new Vector2(c.x, c.z) - Me.p), 420 * dt); Noh(Me); } ShotE(dt); yield return null;
        }
        foreach (var j in all) { Kkeum(j.a); j.a.k.set = false; } foreach (var s in dwi) { Kkeum(s); s.k.set = false; } sam.lookW = 0; hud.bigX = 0; if (rank < 4) yield return Stamp(rank); else place_ = 4;
    }
    void ShotE(float dt, bool cut = false) { cam.clear = true; float z = Na.lane; Glide(new Vector3(-17.35f, 1.0f, z + 2.45f), new Vector3(-15.35f, .84f, z - .05f), 41, .5f, cut); }
}
