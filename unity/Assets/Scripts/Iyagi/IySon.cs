using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 이야기에서 손으로 하는 짧은 것들. 여기는 같이 쓰는 도구랑 집에서 하는 것(뒤지기, 달력, 접기), 문방구 진열장
public partial class Iyagi
{
    // ── 도구 ──
    static readonly Dictionary<string, Material> pm = new Dictionary<string, Material>();
    static Material Pm(string tex, float smooth = .15f, bool cut = false) { var k = tex + (cut ? "+" : ""); if (pm.TryGetValue(k, out var m) && m) return m; m = new Material(cut && IyArt.One.cut ? IyArt.One.cut : IyArt.One.plain); var t = Gr(tex); if (!t) Note("그림 없음 " + tex); m.SetTexture("_BaseMap", t); m.SetFloat("_Smoothness", smooth); m.SetColor("_BaseColor", new Color(.93f, .93f, .93f)); return pm[k] = m; }
    static Material Cm(Color32 c, float smooth = .25f) => Stuff.One.Plain(c, smooth);
    Transform Keep_(Transform t, Transform up) { if (up) t.SetParent(up, false); else left.Add(t.gameObject); return t; }
    static Mesh cube_; static Mesh Cube_ { get { if (!cube_) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); cube_ = g.GetComponent<MeshFilter>().sharedMesh; Destroy(g); } return cube_; } }
    Transform Ob(string n, Mesh m, Material a, Vector3 at, Quaternion r, Vector3 size, Transform up = null) { var g = new GameObject(n); g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = a; Keep_(g.transform, up); g.transform.localPosition = at; g.transform.localRotation = r; g.transform.localScale = size; return g.transform; }
    Transform Box(string n, Vector3 at, Vector3 size, Material m, Transform up = null, float yaw = 0) => Ob(n, Cube_, m, at, Quaternion.Euler(0, yaw, 0), size, up);
    // 그림 한 장. 앞이 -z(그림을 보는 사람 쪽)
    Transform Pan_(string n, Material m, Vector3 at, Quaternion r, float w, float h, Transform up = null, Material back = null) { var l = Leaf.Make(n, m, back ? back : m, 1, 1, (u, v) => new Vector3((u - .5f) * w, (.5f - v) * h, 0)); Keep_(l.transform, up); l.transform.localPosition = at; l.transform.localRotation = r; l.Draw(); return l.transform; }
    // 돌려 깎은 모양. p는 (반지름, 높이)를 아래부터
    static Mesh Lathe(Vector2[] p, int seg = 28)
    {
        var v = new List<Vector3>(); var t = new List<int>(); for (int i = 0; i + 1 < p.Length; i++) { int b = v.Count; for (int k = 0; k <= seg; k++) { float a = k * Mathf.PI * 2 / seg; var d = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); v.Add(d * p[i].x + Vector3.up * p[i].y); v.Add(d * p[i + 1].x + Vector3.up * p[i + 1].y); if (k < seg) { int q = b + k * 2; t.Add(q); t.Add(q + 1); t.Add(q + 3); t.Add(q); t.Add(q + 3); t.Add(q + 2); } } } var m = new Mesh { vertices = v.ToArray(), triangles = t.ToArray() }; m.RecalculateNormals(); m.RecalculateBounds(); return m;
    }
    static void Solid(Transform t, Vector3 c, Vector3 size) { var b = t.gameObject.AddComponent<BoxCollider>(); b.center = c; b.size = size; Gil.Forget(); }
    static IEnumerator Over_(float sec, System.Action<float> f) { for (float t = 0; t < sec; t += Time.deltaTime) { f(Mathf.Clamp01(t / sec)); yield return null; } f(1); }
    static float Ease_(float u) => Mathf.SmoothStep(0, 1, u);
    static Vector2 Stroke_() => Pad.Stroke();
    // 두 손으로 앞에 듦. 매 장 불러야 함
    static void Two(Baeu b, float wide, float high, float fore, float w = 1) { var q = b.transform; b.act.reach = q.TransformPoint(new Vector3(wide, high, fore)); b.act.reach2 = q.TransformPoint(new Vector3(-wide, high, fore)); b.act.reachW = b.act.reachW2 = w; b.act.grip++; }
    static void Empty(Baeu b) { if (b && b.act) { b.act.reachW = b.act.reachW2 = 0; b.act.grip++; } }

    // 시험 손. 진짜 마우스랑 자판을 흉내 냄
    public static void Hand_(Vector2 px, bool press = false, float wheel = 0) {
#if DEVELOPMENT_BUILD || MAKCHA_TEST
        if (bot) IyTest.Mouse_(px, press, wheel);
#endif
    }
    public static void Key_(params UnityEngine.InputSystem.Key[] k) {
#if DEVELOPMENT_BUILD || MAKCHA_TEST
        if (bot) IyTest.Keys(k);
#endif
    }
    // 시험 손이 방향 글쇠랑 딴 글쇠를 같이 누름
    public static void Move_(Vector2 m, bool space = false, bool shift = false, bool q = false) { var l = new List<UnityEngine.InputSystem.Key>(); if (m.x > .3f) l.Add(UnityEngine.InputSystem.Key.D); if (m.x < -.3f) l.Add(UnityEngine.InputSystem.Key.A); if (m.y > .3f) l.Add(UnityEngine.InputSystem.Key.W); if (m.y < -.3f) l.Add(UnityEngine.InputSystem.Key.S); if (space) l.Add(UnityEngine.InputSystem.Key.Space); if (shift) l.Add(UnityEngine.InputSystem.Key.LeftShift); if (q) l.Add(UnityEngine.InputSystem.Key.Q); Key_(l.ToArray()); }
    static void E_(bool on) { if (on) Key_(UnityEngine.InputSystem.Key.E); else Key_(); }
    static bool Slow => bot && Random.value < .5f;

    // ── 뒤지기 ── 여기저기 E로 보고, 마지막 것을 보면 끝
    readonly HashSet<string> found = new HashSet<string>();
    IEnumerator Chatgi(string end)
    {
        int here = pc - 1; string key = file + here + ":"; if (found.Contains(key + end)) { while (pc < lines.Length && !lines[pc].StartsWith("@끝찾기")) pc++; pc++; ui.Task(""); yield break; }
        var spot = new List<(string l, Vector3 p, string w)>(); for (int i = pc; i < lines.Length && lines[i].StartsWith("|"); i++) { var q = lines[i].Substring(1).Split(new[] { ' ' }, 5, System.StringSplitOptions.RemoveEmptyEntries); if (!found.Contains(key + q[0])) spot.Add((q[0], new Vector3(F(q[1]), F(q[2]), F(q[3])), q[4])); }
        if (!free) Free(); static float Flat(Vector3 a, Vector3 b) => Vector2.Distance(new Vector2(a.x, a.z), new Vector2(b.x, b.z)); boy.things = kept.FindAll(t => t && !spot.Exists(s => Flat(t.Mark, s.p) < 1.3f)).ToArray(); float t_ = 0; int go = 0; if (gil) { boy.walk.busy = true; boy.GetComponent<CharacterController>().enabled = false; }
        while (true)
        {
            t_ += Time.deltaTime; if (son) Aim(spot[go].p); int n = -1; float best = 1.15f; for (int i = 0; i < spot.Count; i++) { float d = Flat(me.transform.position, spot[i].p); if (d < best) { best = d; n = i; } } bool hit = false;
            if (n >= 0 && Bin) { boy.talk.Mark(spot[n].p + Vector3.up * .10f, "E", spot[n].w); hit = Pad.Use || gil && n == go; } if (t_ > 9) { int k = spot.FindIndex(s => s.l == end); if (k >= 0) ui.Way(spot[k].p, n == k ? 0 : 1); }
            if (gil && !me.Going && n != go) me.Go(spot[go].p + (Flat(spot[go].p, Vector3.zero) > .1f ? new Vector3(-spot[go].p.x, 0, -spot[go].p.z).normalized * .75f : default), null); if (gil && t_ > 14) { Note("못 감 뒤지기 " + spot[go].l); me.Put(new Vector3(spot[go].p.x, Here_, spot[go].p.z), 0); hit = true; n = go; }
            if (hit) { walkT += t_; ui.Way(default, 0); found.Add(key + spot[n].l); back.Push(here); Lock(); me.Halt(); var d = spot[n].p - me.transform.position; me.Turn(Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg); me.Look(spot[n].p); eye.Hold(); Jump(spot[n].l); yield break; } yield return null;
        }
    }

    // ── 달력 ── 벽에 걸린 달력. 0 멀쩡, 1 한 장 없음, 2 테이프로 붙임
    class Dal { public Transform root, jo; public Leaf may, june, july; public float lift, tear, drop, down; public Vector3 pull; public readonly Vector2[] line = new Vector2[33]; public readonly List<Transform> tape = new List<Transform>(); }
    Dal dal; const float DalW = .44f, DalH = .524f;
    void Dalryeok()
    {
        dal = null; if (scene != "Jip") return; var d = dal = new Dal(); int day = Nalsu, jun = (int)N("유월"); d.root = new GameObject("세탁소 달력").transform; left.Add(d.root.gameObject); d.root.SetPositionAndRotation(new Vector3(2.168f, 1.756f, -1.40f), Quaternion.Euler(0, 90, 0)); Box("달력 나무", new Vector3(0, .010f, -.004f), new Vector3(DalW + .02f, .024f, .016f), Cm(new Color32(112, 70, 40, 255), .35f), d.root);
        Leaf Page(string n, float z, System.Func<float, float, Vector3> f) { var l = Leaf.Make("달력 " + n, Pm("달력" + n), Pm("달력뒤"), 24, 32, f); l.transform.SetParent(d.root, false); l.transform.localPosition = new Vector3(0, 0, z); l.Draw(); return l; } Curl(d);
        d.july = Page("7", -.0015f, (u, v) => new Vector3((u - .5f) * DalW, -v * DalH, -.003f * v * v)); if (jun == 0) d.june = Page("6", -.0035f, (u, v) => Rip(d, u, v)); if (jun == 2) Piece(d, N("유월x"), N("유월y"), N("유월a"));
        if (day < 7) d.may = Page("5", -.0060f, (u, v) => { float k = v * 32; int i = Mathf.Min(31, (int)k); var p = Vector2.Lerp(d.line[i], d.line[i + 1], k - i); return new Vector3((u - .5f) * DalW, p.x, -p.y); });
    }
    // 오월 장을 들어 올린 모양. 아래로 조금 내려오다가 앞으로 말려 올라감
    static void Curl(Dal d) { var p = Vector2.zero; d.line[0] = p; for (int i = 0; i < 32; i++) { float s = (i + .5f) / 32, a = d.lift * 172 * Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.02f, .40f, s)) * Mathf.Deg2Rad + .02f * s; p += new Vector2(-Mathf.Cos(a), Mathf.Sin(a)) * (DalH / 32); d.line[i + 1] = p; } }
    // 한 장이 왼쪽 위부터 뜯겨 나가는 모양. tear는 뜯긴 폭, pull은 손이 잡고 있는 아래쪽 귀퉁이가 간 만큼
    static Vector3 Rip(Dal d, float u, float v)
    {
        var p = new Vector3((u - .5f) * DalW, -v * DalH, -.002f * v); float f = d.tear * 1.12f, w = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(f, f - .42f, u)), low = v * v * Mathf.Exp(-Mathf.Pow((u - .30f) / .34f, 2)) * (1 - w); p += d.pull * (w * Mathf.Lerp(.86f, 1, v) + low * .55f); p.z -= w * (.030f + .035f * Mathf.Sin(v * 3.1f)) + .012f * Mathf.Sin(u * 21 + v * 4) * w * (1 - v); return p;
    }
    void Piece(Dal d, float x, float y, float a)
    {
        d.jo = Pan_("유월 조각", Pm("달력조각", .1f, true), new Vector3(x, y, -.0045f), Quaternion.Euler(0, 0, a), .213f, .2305f, d.root); int n = (int)N("테수"); if (n > 0) { for (int i = 0; i < n; i++) { var t = Box("테이프", new Vector3(N("테" + i + "x"), N("테" + i + "y"), -.0050f - .0001f * i), new Vector3(N("테" + i + "l"), TapeW, .0004f), IyArt.One.tape ? IyArt.One.tape : Cm(new Color32(238, 226, 190, 255), .7f), d.root); t.localRotation = Quaternion.Euler(0, 0, N("테" + i + "a")); d.tape.Add(t); } return; }
        foreach (var (tx, ty, ta) in new[] { (-.088f, .100f, 42f), (.088f, .100f, -40f), (-.088f, -.098f, -44f), (.088f, -.098f, 38f) }) Tape_(d, d.jo.TransformPoint(new Vector3(tx, ty, -.001f)), a + ta); }
    Transform Tape_(Dal d, Vector3 at, float a) { var t = Box("테이프", d.root.InverseTransformPoint(at) + Vector3.back * .0012f, new Vector3(.062f, .018f, .0004f), IyArt.One.tape ? IyArt.One.tape : Cm(new Color32(238, 226, 190, 255), .7f), d.root); t.localRotation = Quaternion.Euler(0, 0, a); d.tape.Add(t); return t; }

    static AudioClip Jjik => Sfx.New("iy찍", .11f, (t, r) => { float a = Mathf.Clamp01(t * 260) * Mathf.Exp(-t * 26); return ((float)r.NextDouble() * 2 - 1) * a * (.55f + .45f * Mathf.Sin(t * 5200)); });
    static AudioClip Buuk => Sfx.New("iy부욱", .42f, (t, r) => { float a = Mathf.Clamp01(t * 60) * Mathf.Clamp01((.42f - t) * 7), g = .35f + .65f * Mathf.Abs(Mathf.Sin(t * (190 + 240 * t))); return ((float)r.NextDouble() * 2 - 1) * a * g * .8f; });

    // 마우스를 아래로 끈 만큼 뜯김. 확 당기면 소리가 커짐
    IEnumerator Tteutgi()
    {
        var b = Find("덕배"); var d = dal; if (!b || d == null || !d.june) { Set("유월", 1); yield break; } var act = b.act; b.frozen = true; float gy = b.transform.position.y; const float High = .24f; var red = Cm(new Color32(196, 52, 44, 255), .55f);
        var stool = Ob("목욕 의자", Lathe(new[] { new Vector2(.175f, 0), new Vector2(.165f, .02f), new Vector2(.128f, .205f), new Vector2(.145f, .222f), new Vector2(.145f, High), new Vector2(.05f, High - .006f), new Vector2(0, High - .006f) }), red, new Vector3(1.66f, gy, -1.00f), Quaternion.identity, Vector3.one); var from = b.transform.position; var to = new Vector3(1.66f, gy + High, -1.00f); float y0 = b.transform.eulerAngles.y;
        Sfx.Play(b.ear, "hop", .3f); yield return Over_(.34f, u => { b.transform.SetPositionAndRotation(Vector3.Lerp(from, to, Ease_(u)) + Vector3.up * .10f * Mathf.Sin(u * Mathf.PI), Quaternion.Euler(0, Mathf.LerpAngle(y0, 104, Ease_(u)), 0)); }); Sfx.Play(ear, "tok", .4f, .8f); act.Face(6); act.See(d.root.TransformPoint(new Vector3(0, -.3f, 0)), 1);
        Vector3 LiftAt() => d.root.TransformPoint(new Vector3(-.17f, d.line[13].x - .01f, -d.line[13].y - .02f)); Vector3 Corner() => d.root.TransformPoint(Rip(d, .10f, .97f) + new Vector3(-.005f, -.01f, -.045f));
        void Hands(float a, float c) { act.reach2 = LiftAt(); act.reachW2 = a; act.reach = Corner(); act.reachW = c; act.grip++; }
        yield return Over_(.30f, u => Hands(Ease_(u), 0)); Sfx.Play(ear, "flap", .35f, 1.1f); yield return Over_(.45f, u => { d.lift = Ease_(u); Curl(d); d.may.Draw(); Hands(1, Ease_(Mathf.Clamp01(u * 1.6f - .6f))); });
        ui.Keys("마우스", "아래로 당기기"); float p = 0, tight = 0, loud = 0, stop = 0, t = 0, puls = 0; int called = 0; Momjit.Nip(act, 0); Vector2 st;
        while (p < 1)
        {
            float dt = Mathf.Max(.001f, Time.deltaTime); t += dt; st = Stroke_(); float dn = Mathf.Max(0, -st.y), v = dn / dt; if (bot) Hand_(new Vector2(Mathf.Sin(t * 3), -(900 + 500 * Mathf.Sin(t * 5)) * dt * (skill > .3f ? 1 : 3)));
            if (stop > 0) { stop -= dt; dn = 0; act.See(new Vector3(-2.3f, 1.2f, 2.6f), 1); if (stop <= 0) { act.Face(6); act.See(d.root.TransformPoint(new Vector3(0, -.3f, 0)), 1); } }
            tight = Mathf.Min(.075f, tight + dn * .62f); float need = .010f + .012f * Mathf.PerlinNoise(p * 26, 3); if (tight > need) { float go = (tight - need) * .55f + .0016f; tight -= go; p += go * 1.9f; puls -= go; if (puls < 0) { puls = Random.Range(.007f, .013f); Sfx.Play(ear, Jjik, Mathf.Clamp(.16f + v * .55f, .16f, .9f), Random.Range(.85f, 1.2f)); } }
            loud = Mathf.Max(0, loud + (v > 1.05f && stop <= 0 ? dt * 3.4f : -dt * .7f)); if (loud > 1 && called < 2) { called++; loud = 0; stop = 1.9f; act.Face(3); Banter("뜯기 누나"); StartCoroutine(After(.95f, () => Banter("뜯기 덕배", b))); }
            d.tear = p; d.pull = new Vector3(st.x * 2, -.012f - .135f * p - tight, -.03f - .10f * p); d.june.Draw(); act.hop = 0; act.shake = tight * 4; Hands(1, 1); yield return null;
        }
        act.shake = 0; ui.Keys(); Sfx.Play(ear, Buuk, .5f); Hand_(default); var h0 = d.pull; yield return Over_(.40f, u => { d.pull = h0 + new Vector3(0, -.10f * u, -.16f * u); d.june.Draw(); Hands(1 - .3f * u, 1); if (u > .4f) { d.lift = 1 - Ease_((u - .4f) / .6f); Curl(d); d.may.Draw(); } });
        // 뜯은 장을 앞에 들고 내려옴
        var q = d.june.transform; q.SetParent(null, true); left.Add(q.gameObject); d.june.f = (u, v) => new Vector3((u - .5f) * DalW, (.5f - v) * DalH, -.03f * Mathf.Sin(u * 3.14f) - .02f * v); d.june.Draw(); d.june = null; Set("유월", 1); d.lift = 0; Curl(d); d.may.Draw(); act.lookW = 0; act.Face(2); from = b.transform.position; to = new Vector3(1.36f, gy, -1.10f); float y1 = b.transform.eulerAngles.y; Momjit.Nip(act, 0, false);
        void Carry() { if (!b || !q) return; var z = b.transform; Two(b, .17f, .80f, .30f); q.SetPositionAndRotation(z.TransformPoint(new Vector3(0, .82f, .31f)), z.rotation * Quaternion.Euler(-14, 180, 0)); }
        yield return Over_(.40f, u => { b.transform.SetPositionAndRotation(Vector3.Lerp(from, to, Ease_(u)) + Vector3.up * .08f * Mathf.Sin(u * Mathf.PI), Quaternion.Euler(0, Mathf.LerpAngle(y1, 232, Ease_(u)), 0)); Carry(); }); Sfx.Play(ear, "tok", .4f, .7f); b.frozen = false; b.keep = (x, dt) => Carry(); play_ += t + 2.5f;
    }

    // ── 접기 ── 손이 늘 마우스를 따라감. 날개 끝을 잡고 가운데로 끌어 접고, 접힌 데를 문지르면 납작해짐
    Transform pyeo_; IEnumerator Jeopgi()
    {
        if (pyeo_) Destroy(pyeo_.gameObject);
        var deok = Find("덕배"); var act = me.act; me.frozen = true; float gy = me.transform.position.y; var at = me.transform.TransformPoint(new Vector3(0, .004f, .66f)); var stage = new GameObject("접는 데").transform; left.Add(stage.gameObject); stage.SetPositionAndRotation(at, Quaternion.Euler(0, me.transform.eulerAngles.y - 90, 0)); if (deok) { deok.Body("쪼그림"); deok.Look(at); }
        var art = IyArt.One; if (!art.sheet || art.shapes == null || art.shapes.Length == 0) { Note("딱지 그림 없음"); me.frozen = false; yield break; } var s = Sheet.Make(stage, 0, art.sheet); s.curl = .5f; act.Go(Acting.Fold, 2.8f, .85f); act.See(at, 1); float t = 0; var cam = boy.cam.GetComponent<Camera>(); Sfx.Play(ear, "rustle", .6f);
        yield return Over_(.55f, u => { }); yield return Over_(.18f, u => s.transform.localScale = new Vector3(1 - .45f * u, 1, 1)); Sfx.Play(ear, "fold", .7f); s.cross = true; s.curl = 0; for (int i = 0; i < 4; i++) s.fold[i] = .07f; yield return Over_(.2f, u => { s.transform.localScale = Vector3.one * Mathf.Lerp(.7f, 1, u); s.transform.localRotation = Quaternion.Euler(0, 40 * (1 - u), 0); });
        ui.Keys("왼쪽 단추", "날개 잡고 안으로", "문지르기", "납작하게"); Vector3 Dir(int k) => Quaternion.Euler(0, 90 - k * 90, 0) * Vector3.forward; var hand = new Vector3(0, 0, -.12f); int n = 0, hold = -1; float flat = 0, rub = 0, puff = 0, wait = 0, tick = 0; float half = s.half; bool was = false; var done = new bool[4]; float botT = 0;
        while (n < 4 || wait < .9f)
        {
            float dt = Mathf.Max(.001f, Time.deltaTime); t += dt; var mv = Stroke_(); bool press = Pad.Hit; var go = stage.InverseTransformVector(Ttara.On(cam, stage.TransformPoint(hand), Vector3.up, mv)); go.y = 0;
            hand += go; hand = Vector3.ClampMagnitude(hand, half * 3.1f); if (press && !was) { hold = -1; float best = half * 1.15f; for (int k = 0; k < 4; k++) if (!done[k] && k == n) { float d = (hand - Dir(k) * half * 2.4f).magnitude; float e = Vector3.Dot(hand, Dir(k)); if (e > half * .9f && d < best * 1.6f) hold = k; } } if (!press) hold = -1; was = press;
            // 다음 날개는 살짝 들썩임
            for (int k = 0; k < 4; k++) if (!done[k] && hold != k) s.fold[k] = Mathf.Lerp(s.fold[k], .07f + (k == n ? .05f + .03f * Mathf.Sin(t * 5) : 0), 1 - Mathf.Exp(-12 * dt)); float high = .035f;
            if (hold >= 0) { var dr = Dir(hold); float e = Vector3.Dot(hand, dr), f = Mathf.InverseLerp(half * 2.6f, -half * .55f, e); s.fold[hold] = Mathf.Lerp(s.fold[hold], Mathf.Clamp01(Mathf.Max(s.fold[hold], f)), 1 - Mathf.Exp(-26 * dt)); high = .02f + .085f * Mathf.Sin(Mathf.Clamp01(s.fold[hold]) * Mathf.PI); if (s.fold[hold] > .90f) { s.fold[hold] = .94f; done[hold] = true; hold = -1; n++; rub = 0; puff = 1; Sfx.Play(ear, "fold", .85f, .92f + .07f * n); act.Kick(0, -.25f); } }
            else if (press && n > 0 && Mathf.Abs(hand.x) < half * 1.4f && Mathf.Abs(hand.z) < half * 1.4f) { float g = go.magnitude; rub += g; flat += g; high = .014f; tick -= g; if (tick < 0 && g > 0) { tick = .035f; Sfx.Play(ear, "sarak", .35f, Random.Range(.8f, 1.0f)); } }
            float down = Mathf.Clamp01(rub / .34f); for (int k = 0; k < 4; k++) if (done[k]) s.fold[k] = Mathf.Lerp(s.fold[k], k == n - 1 ? Mathf.Lerp(.915f, 1, down) : 1, 1 - Mathf.Exp(-14 * dt)); puff = Mathf.MoveTowards(puff, 0, dt * 3); s.transform.localScale = new Vector3(1 + .03f * puff, 1 - .2f * down * (n > 0 ? 1 : 0), 1 + .03f * puff); if (n >= 4) wait += rub > .30f ? dt * 3 : press ? dt * .25f : dt * .55f;
            act.reach = stage.TransformPoint(hand + Vector3.up * (high + .028f)); act.reachW = Mathf.MoveTowards(act.reachW, 1, dt * 5); act.reach2 = stage.TransformPoint(new Vector3(-half * .7f, .04f, half * (n == 1 ? -1.2f : 1.2f))); act.reachW2 = Mathf.MoveTowards(act.reachW2, .9f, dt * 4); act.grip++; act.See(stage.TransformPoint(hand), 1); if (press) Momjit.Poke(act);
            if (bot)
            {
                botT += dt; if (n < 4) { var aim = hold >= 0 ? Dir(n) * -half * .9f : botT < 0 ? new Vector3(Mathf.Sin(t * 20) * half * .8f, 0, 0) : Dir(n) * half * 2.3f; var v = aim - hand; var a = cam.WorldToScreenPoint(stage.TransformPoint(hand)); var c = cam.WorldToScreenPoint(stage.TransformPoint(hand + Vector3.ClampMagnitude(v, 1.1f * dt))); bool grab = hold >= 0 || v.magnitude < half * .4f && botT > 0; Hand_((Vector2)(c - a) * (1080f / Screen.height), grab || botT < 0); if (was_ != n) { was_ = n; botT = skill > .3f ? -.7f : 0; } }
                else { var a = cam.WorldToScreenPoint(stage.TransformPoint(hand)); var c = cam.WorldToScreenPoint(stage.TransformPoint(new Vector3(Mathf.Sin(t * 16) * half * .8f, 0, 0))); Hand_((Vector2)(c - a) * .3f, skill > .3f); }
            }
            if (t > 60) break; yield return null;
        }
        was_ = 0; Hand_(default); ui.Keys(); bool good = flat > .85f; Set("접기", good ? 1 : 0); Sfx.Play(ear, good ? "press" : "pusi", .8f); var card = Ob("새 딱지", art.shapes[0], art.card, at + Vector3.up * .006f, stage.rotation, new Vector3(1, good ? .75f : 1.9f, 1)); Destroy(s.gameObject); yield return Over_(.30f, u => { float q = 1 + .18f * Mathf.Exp(-u * 4) * Mathf.Cos(u * 16); card.localScale = new Vector3(q, (good ? .75f : 1.9f) * (2 - q), q); act.reachW = act.reachW2 = 1 - Ease_(u); }); act.lookW = 0; act.Go(Acting.Squat); me.frozen = false; me.body = "쪼그림"; play_ += t + 1.4f;
    }
    int was_;

    // ── 문방구 유리 진열장 ── 팽이 셋이랑 값
    static Material yuri; static Material Yuri() { if (!yuri) { yuri = new Material(IyArt.One.tape); yuri.SetTexture("_BaseMap", null); yuri.SetColor("_BaseColor", new Color(.86f, .94f, .97f, .10f)); yuri.SetFloat("_Smoothness", .92f); } return yuri; }
    void Jinyeoljang(float x, float z)
    {
        var g = new GameObject("유리 진열장").transform; left.Add(g.gameObject); g.position = new Vector3(x, 0, z); var wood = Pm("나무", .3f); var al = Cm(new Color32(176, 178, 182, 255), .6f); var film = Yuri(); const float W = .64f, D = .36f, B = .44f, H = .32f;
        Box("받침", new Vector3(0, B / 2, 0), new Vector3(W, B, D), wood, g); Box("굽", new Vector3(0, .02f, 0), new Vector3(W + .02f, .04f, D + .02f), Cm(new Color32(70, 48, 34, 255), .3f), g); Box("천", new Vector3(0, B + .004f, 0), new Vector3(W - .02f, .008f, D - .02f), Cm(new Color32(34, 52, 104, 255), .05f), g); Box("단", new Vector3(0, B + .042f, -.095f), new Vector3(W - .03f, .072f, .15f), Cm(new Color32(34, 52, 104, 255), .05f), g);
        for (int i = 0; i < 4; i++) Box("기둥", new Vector3((i % 2 * 2 - 1) * (W / 2 - .006f), B + H / 2, (i / 2 * 2 - 1) * (D / 2 - .006f)), new Vector3(.012f, H, .012f), al, g); foreach (float y in new[] { B + .006f, B + H }) { foreach (int s in new[] { -1, 1 }) { Box("살", new Vector3(0, y, s * (D / 2 - .006f)), new Vector3(W, .012f, .012f), al, g); Box("살", new Vector3(s * (W / 2 - .006f), y, 0), new Vector3(.012f, .012f, D), al, g); } }
        if (film) { Pan_("유리 앞", film, new Vector3(0, B + H / 2, D / 2), Quaternion.Euler(0, 180, 0), W - .02f, H - .01f, g); Pan_("유리 위", film, new Vector3(0, B + H, 0), Quaternion.Euler(90, 0, 0), W - .02f, D - .02f, g); foreach (int s in new[] { -1, 1 }) Pan_("유리 옆", film, new Vector3(s * W / 2, B + H / 2, 0), Quaternion.Euler(0, s * 90, 0), D - .02f, H - .01f, g); }
        var pg = FindAnyObjectByType<Paeng>(FindObjectsInactive.Include); if (pg) for (int k = 0; k < 4; k++)
            {
                var o = Paengi.Of(new[] { 0, 2, 1, 3 }[k]); bool up = k > 1; var at = new Vector3(up ? (k == 2 ? -.17f : .17f) : k == 0 ? -.12f : .13f, up ? B + .078f : B + .008f, up ? -.085f : .085f); var white = Cm(new Color32(236, 234, 226, 255), .4f); Box("받침대", at + new Vector3(0, .017f, 0), new Vector3(.070f, .034f, .056f), white, g); var t = Topi(pg, o, 1.25f); t.SetParent(g, false); t.localPosition = at + new Vector3(0, .058f, .008f); t.localRotation = Quaternion.Euler(58, k * 40, 0);
            }
        Pan_("값", Pm("팽이값"), new Vector3(.005f, B + .045f, .150f), Quaternion.Euler(-16, 180, 0), .125f, .076f, g); Pan_("새로 나옴", Pm("팽이값"), new Vector3(0, B - .13f, D / 2 + .002f), Quaternion.Euler(0, 180, 0), .24f, .147f, g); Solid(g, new Vector3(0, .4f, 0), new Vector3(W, .8f, D));
    }
    static Transform Topi(Paeng pg, Paengi o, float k) { var t = new GameObject("팽이 " + o.kind).transform; foreach (var n in new[] { "bs" + o.tip, "dk" + o.disk, "rg" + o.ring }) { var m = System.Array.Find(pg.parts, x => x.name == n); if (!m) { Note("팽이 조각 없음 " + n); continue; } var g = new GameObject(n); g.transform.SetParent(t, false); g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = pg.topMat; } t.localScale = Vector3.one * k; return t; }
}

// 휘는 종이 한 장. 모양은 f(u 왼쪽에서 오른쪽, v 위에서 아래)가 정함. 앞은 -z를 봄
public class Leaf : MonoBehaviour
{
    public System.Func<float, float, Vector3> f; Mesh m; int nx, ny; Vector3[] v, n;
    public static Leaf Make(string name, Material a, Material b, int nx, int ny, System.Func<float, float, Vector3> f)
    {
        var g = new GameObject(name); var l = g.AddComponent<Leaf>(); l.nx = nx; l.ny = ny; l.f = f; int k = (nx + 1) * (ny + 1); l.v = new Vector3[k * 2]; l.n = new Vector3[k * 2]; var uv = new Vector2[k * 2]; for (int j = 0; j <= ny; j++) for (int i = 0; i <= nx; i++) { int q = j * (nx + 1) + i; uv[q] = uv[q + k] = new Vector2(i / (float)nx, 1 - j / (float)ny); }
        var t = new List<int>(); var s = new List<int>(); for (int j = 0; j < ny; j++) for (int i = 0; i < nx; i++) { int A = j * (nx + 1) + i, B = A + 1, C = A + nx + 1, D = C + 1; t.AddRange(new[] { A, B, D, A, D, C }); s.AddRange(new[] { A + k, D + k, B + k, A + k, C + k, D + k }); }
        var m = l.m = new Mesh { name = name }; m.MarkDynamic(); m.vertices = l.v; m.uv = uv; m.subMeshCount = 2; m.SetTriangles(t, 0); m.SetTriangles(s, 1); g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterials = new[] { a, b }; return l;
    }
    public void Draw()
    {
        int w = nx + 1, k = w * (ny + 1); for (int j = 0; j <= ny; j++) for (int i = 0; i <= nx; i++) v[j * w + i] = v[j * w + i + k] = f(i / (float)nx, j / (float)ny);
        for (int j = 0; j <= ny; j++) for (int i = 0; i <= nx; i++) { var du = v[j * w + Mathf.Min(nx, i + 1)] - v[j * w + Mathf.Max(0, i - 1)]; var dv = v[Mathf.Min(ny, j + 1) * w + i] - v[Mathf.Max(0, j - 1) * w + i]; var q = Vector3.Cross(du, dv).normalized; n[j * w + i] = q; n[j * w + i + k] = -q; } m.vertices = v; m.normals = n; m.RecalculateBounds();
    }
    void OnDestroy() { if (m) Destroy(m); }
}
