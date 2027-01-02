using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 학종이 따먹기. 책상에 마주 앉아 여섯 장씩 걸고 흩어 놓은 다음, 손뼉 바람으로 넘김. 흰 면이 나오면 내 것
// 놀 때는 내 눈으로 봄. 두 손을 종이 옆으로 옮기고 A D로 손목을 돌려 바람 나갈 쪽을 잡음. 누르면 손이 벌어지고 떼면 짝. 넘어갈 종이는 귀가 먼저 떨림
// 규칙은 HakRule. 판(stage)은 책상 윗면 한가운데라 사람 발은 y가 책상 높이만큼 아래임
public partial class Hak : Duel, ISiheom
{
    public Material printMat, backMat; public Transform chair0, chair1; public HakRule rule; readonly Dictionary<int, Paper> paper = new Dictionary<int, Paper>(); Ring ring; readonly List<Paper>[] won = { new List<Paper>(), new List<Paper>() }; readonly List<GameObject> props = new List<GameObject>(); public int sneaks; [HideInInspector] public Vector2 aim; [HideInInspector] public float draw, gak; [HideInInspector] public bool held; int games; static float skill = 0; [HideInInspector] public string last = ""; Vector3 c0;

    protected override string[] Hello => new[] { "야, 나 은박 세 장 생겼다. 학종이 할래?", "야, 쉬는 시간 끝나기 전에 학종이 한 판 하자." }; protected override string[] Again => new[] { "너 학종이 아직 남았지? 앉아 봐.", "나 가방에 학종이 더 있다. 또 하자." };
    protected override Vector3? Via(Vector3 from) => new Vector3(-stand, 0, -.62f);

    // ── 종이 한 장 ── 앞은 무늬, 뒤는 흰색. 날 때 휘었다 펴짐
    public class Paper
    {
        readonly Transform shade; public void Shade() { if (shade) shade.position = t.position + Vector3.down * .006f; }
        public GameObject g; public Transform t; Mesh m; readonly Vector3[] v = new Vector3[N * N * 2], n = new Vector3[N * N * 2]; const int N = 5; public int print; float shown = -9; public Vector2 bendDir = Vector2.up; Vector2 was; bool lop; public float tteol;
        public Paper(Hak h, int print)
        {
            this.print = print; g = new GameObject("학종이"); t = g.transform; t.SetParent(h.stage, false); m = new Mesh(); m.MarkDynamic(); var uv = new Vector2[N * N * 2]; var a = new List<int>(); var b = new List<int>(); float s = .25f, x0 = print % 4 * s, y0 = 1 - (print / 4 + 1) * s, e = .004f;
            for (int k = 0; k < 2; k++) for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int q = k * N * N + j * N + i; float u = i / (N - 1f), w = j / (N - 1f); uv[q] = new Vector2(x0 + e + u * (s - 2 * e), y0 + e + w * (s - 2 * e)); if (i < N - 1 && j < N - 1) { var l = k == 0 ? a : b; if (k == 0) l.AddRange(new[] { q, q + N, q + N + 1, q, q + N + 1, q + 1 }); else l.AddRange(new[] { q, q + N + 1, q + N, q, q + 1, q + N + 1 }); } }
            Bend(0); m.vertices = v; m.uv = uv; m.subMeshCount = 2; m.SetTriangles(a, 0); m.SetTriangles(b, 1); m.normals = n; m.bounds = new Bounds(Vector3.zero, Vector3.one * .08f); g.AddComponent<MeshFilter>().sharedMesh = m; var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterials = new[] { h.printMat, h.backMat }; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            // 얇은 종이가 제 그림자를 제 몸에 드리워 줄이 가서, 그림자만 조금 작게 따로 둠
            var o = new GameObject("그림자"); o.transform.SetParent(t, false); o.transform.localScale = new Vector3(.9f, 1, .9f); o.AddComponent<MeshFilter>().sharedMesh = m; var ro = o.AddComponent<MeshRenderer>(); ro.sharedMaterials = mr.sharedMaterials; ro.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; shade = o.transform; shade.localPosition = Vector3.zero;
        }
        public Vector2 Mo { get => new Vector2(shown + (lw ? 10 : 0), Mathf.Atan2(bendDir.x, bendDir.y)); set { bendDir = new Vector2(Mathf.Sin(value.y), Mathf.Cos(value.y)); lop = value.x > 5; Bend(lop ? value.x - 10 : value.x); lop = false; } } bool lw;      // 구경하는 화면으로 보낼 때
        // 한쪽 귀만 들림. lift는 판 기준 각도
        public void Gwi(float lift, float yaw, float k) { float a = (lift - yaw) * Mathf.Deg2Rad; bendDir = new Vector2(Mathf.Sin(a), Mathf.Cos(a)); lop = true; Bend(k); lop = false; }
        public void Bend(float k)
        {
            if (Mathf.Abs(k - shown) < .0004f && (bendDir - was).sqrMagnitude < 1e-5f) return; shown = k; was = bendDir; bool lp = lw = lop; float h = HakRule.Half; for (int s = 0; s < 2; s++) for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int q = s * N * N + j * N + i; float x = (i / (N - 1f) * 2 - 1) * h, z = (j / (N - 1f) * 2 - 1) * h, d = (x * bendDir.x + z * bendDir.y) / h, sg = s == 0 ? 1 : -1; float e = lp ? Mathf.Max(0, d + .25f) * .8f : d; v[q] = new Vector3(x, k * h * e * e * .55f + sg * .00016f, z); n[q] = new Vector3(-bendDir.x * k * e * 1.1f, 1, -bendDir.y * k * e * 1.1f).normalized * sg; }
            m.vertices = v; m.normals = n;
        }
        public void Drop() { if (g) Destroy(g); Destroy(m); }
    }

    protected override void Start() { ring = new Ring(stage, ringMat, (x, z) => .003f + (Mathf.Abs(x) < .026f && Mathf.Abs(z) < .026f ? Top : 0)); base.Start(); c0 = chair0.localPosition; Bundle(); }
    void LateUpdate() { Update_(); foreach (var p in paper.Values) p.Shade(); foreach (var l in won) foreach (var p in l) p.Shade(); }
    const float Dukke = .00042f; float Top => 0; static float Nopi(int lvl) => .0006f + (lvl % 64) * .00022f;
    // 놀기 전에 덕배 앞에 놓인 뭉치
    void Bundle() { for (int i = 0; i < 9; i++) { var p = new Paper(this, i * 5 % 16); p.t.localPosition = new Vector3(.16f + .001f * (i % 3), .001f + i * .0011f, -.09f); p.t.localRotation = Quaternion.Euler(0, 8 + i * 37 % 9 - 4, 0); won[1].Add(p); } }

    // ── 자세 ── 의자에 앉음
    internal static Acting.Pose Sit(float lean, float r1, float r2) => new Acting.Pose().Hip(0, -.135f, 0, lean * .5f).Back(lean * .3f, 0, 0, lean * .3f, 0, 0).Head(-lean * .4f).Hand(.13f, r1, r2, -.13f, r1, r2).Elbow(1.2f, 1.2f, .2f, .2f).Foot(.02f, 0, .24f, -.02f, 0, .22f).Tip(0, 0, 8, -8);
    internal static readonly Acting.Pose Idle_ = Sit(10, .735f, .27f), Eager = Sit(13, .74f, .30f), Lift = Sit(4, 1.02f, .30f), Down = Sit(22, .74f, .34f), Back_ = Sit(-10, .95f, .16f), Yay = new Acting.Pose().Hip(0, -.115f, 0, -4).Back(-6, 0, 0, -8, 0, 0).Head(-10).Hand(.20f, 1.18f, .06f, -.20f, 1.18f, .06f).Elbow(2.2f, 2.2f, 0, 0).Foot(.02f, 0, .24f, -.02f, 0, .22f).Tip(0, 0, 8, -8), Droop = new Acting.Pose().Hip(0, -.140f, -.02f, 4).Back(8, 0, 0, 9, 0, 0).Head(19).Hand(.14f, .55f, .12f, -.14f, .55f, .12f).Elbow(1.3f, 1.3f).Foot(.02f, 0, .24f, -.02f, 0, .22f).Tip(0, 0, 8, -8), Accuse = new Acting.Pose().Hip(0, -.120f, .02f, 12, -10).Back(6, -8, 0, 6, -10, 0).Head(-4).Hand(.04f, .90f, .40f, -.15f, .74f, .22f).Elbow(.8f, 1.2f, .2f, .3f).Foot(.02f, 0, .24f, -.02f, 0, .22f).Tip(0, 0, 8, -8);
    protected override Acting.Pose Rest => Idle_; protected override Vector3 Arm => new Vector3(.175f, -.17f, .03f);

    bool near; readonly List<Vector3> eye = new List<Vector3>();
    protected override void Keep()
    {
        if (fp) return; if (near) { foreach (var p in eye) Dot(p, .035f, .74f); for (int i = 0; i < 4; i++) Add(W(new Vector3((i % 2 * 2 - 1) * .09f, 0, (i / 2 * 2 - 1) * .08f)), .6f); return; }
        Who(0); Who(1); for (int i = 0; i < 4; i++) Add(W(new Vector3((i % 2 * 2 - 1) * .16f, 0, (i / 2 * 2 - 1) * .13f)), .62f);
    }

    protected override IEnumerator Play()
    {
        // 의자 빼고 앉음
        phase = "앉기"; var w0 = foot[0]; cam.To(new Vector3(.02f, .62f, -1.55f), new Vector3(0, .20f, 0), 40, .9f); Snd("scrape", .5f, .6f); me.Go(Idle_, 2.4f, .85f); for (float x = 0; x < .55f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .55f); foot[0] = Vector3.Lerp(w0, new Vector3(-stand, w0.y, 0), u); chair0.localPosition = c0 + Vector3.left * .16f * Mathf.Sin(u * Mathf.PI); yield return null; } foot[0] = new Vector3(-stand, w0.y, 0); chair0.localPosition = c0; Snd("press", .4f);
        while (true)
        {
            yield return Match(); if (story) { winner = rule.Winner; yield break; } phase = "끝"; talk.Hint("E", "한 판 더", "Esc", "그만"); while (!Pad.Use) yield return null; talk.Hint();
        }
    }

    public int Got(int w) => rule == null ? 0 : rule.got[w];
    void Count() { for (int s = 0; s < 2; s++) hud.Set(s, rule.got[s], 0, i => Color.white, 58); }
    void Wipe() { foreach (var p in paper.Values) p.Drop(); paper.Clear(); foreach (var l in won) { foreach (var p in l) p.Drop(); l.Clear(); } }

    IEnumerator Match()
    {
        Wipe(); int ssi = nam != null ? nam.ssi : Random.Range(1, int.MaxValue); var jeo = new System.Random(ssi); rule = new HakRule((uint)ssi); Count(); phase = "쌓기"; me.Face(0); him.Face(0); me.Go(Idle_); him.Go(Idle_); near = false; Eye(true); var o = Enumerable.Range(0, 16).OrderBy(_ => jeo.Next()).Take(HakRule.Bet * 2).ToList(); rule.Kkalgi(o); if (nam != null && nam.geoul) rule.Dwijip();
        if (!met || Random.value < .5f) Malhae(Random.value < .3f ? 0 : 1, "쌓기"); met = true; cam.To(new Vector3(-.48f, .38f, 0), new Vector3(.12f, .10f, 0), 52, .7f, .10f);
        for (int i = 0; i < o.Count; i++)
        {
            int w = i % 2; var s = rule.all[i]; var p = new Paper(this, s.print); paper[s.id] = p; p.t.localPosition = new Vector3(w == 0 ? -.30f : .30f, .05f, -.02f); var b = Body(w); b.See(W(Vector3.zero)); StartCoroutine(Reach(b, W(new Vector3(0, .06f + i * .001f, 0)), .09f, .3f)); StartCoroutine(Set(p, new Vector3(0, .0006f + i * Dukke * 2.2f, 0), Quaternion.Euler(0, i * 37 % 9 - 4, 0), .14f, .03f)); Snd("fold", .45f, 1.15f + .02f * i); yield return new WaitForSeconds(.075f);
        }
        // 책상을 탕 쳐서 흩어 놓음
        yield return new WaitForSeconds(.20f); StartCoroutine(Let(me)); him.Go(Lift, 4, .8f); for (float x = 0; x < .34f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .34f); him.reach = W(new Vector3(.19f, .05f + .20f * u, .10f)); him.reach2 = W(new Vector3(.19f, .05f + .20f * u, -.10f)); him.reachW = him.reachW2 = Mathf.Clamp01(x * 8); yield return null; } him.Go(Down, 7, .8f); for (float x = 0; x < .06f; x += Time.deltaTime) { him.reach = W(new Vector3(.19f, .25f - .235f * x / .06f, .10f)); him.reach2 = W(new Vector3(.19f, .25f - .235f * x / .06f, -.10f)); yield return null; }
        Snd("desk", 1, .9f); Snd("slap", .5f); cam.Shake(.6f); Rumble(.8f, .1f); foreach (var s in rule.all) { var p = paper[s.id]; StartCoroutine(Set(p, At(s), Quaternion.Euler(0, s.yaw, 0), Random.Range(.34f, .52f), Random.Range(.05f, .10f))); } yield return new WaitForSeconds(.56f); StartCoroutine(Let(him)); him.Go(Idle_); Snd("rustle", .4f, 1.3f);
        rule.turn = nam != null ? nam.sun : Random.Range(0, 2); if (nam == null) Malhae(1, rule.turn == 1 ? "나먼저" : "너먼저", true); gwi = true; yield return new WaitForSeconds(.7f);
        while (!rule.Over) yield return rule.turn == 0 ? Mine() : nam != null ? NamJeo() : Jeo();
        gwi = false; yield return Finish(rule.Winner);
    }
    bool gwi; HakRule.Blow yeo; void Update_() { if (!gwi || rule == null) return; foreach (var s in rule.all) { if (s.gone || !paper.TryGetValue(s.id, out var p) || nalgo.Contains(s.id)) continue; float to = 0; if (yeo != null) foreach (var m in yeo.moves) if (m.id == s.id) to = m.won ? 1 : .22f; p.tteol = Mathf.MoveTowards(p.tteol, to, Time.deltaTime * 7); p.Gwi(s.lift, s.yaw, .10f + 1.15f * s.gap * (1 + .35f * p.tteol * Mathf.Sin(Time.time * 46 + s.id)) + .30f * p.tteol); } }
    readonly HashSet<int> nalgo = new HashSet<int>();
    Vector3 At(HakRule.Sheet s) => new Vector3(s.at.x, Nopi(s.lvl), s.at.y);
    IEnumerator Set(Paper p, Vector3 to, Quaternion r, float sec, float high) { var a = p.t.localPosition; var q = p.t.localRotation; for (float x = 0; x < sec; x += Time.deltaTime) { if (!p.g) yield break; float u = Mathf.SmoothStep(0, 1, x / sec); p.t.localPosition = Vector3.Lerp(a, to, u) + Vector3.up * high * 4 * u * (1 - u); p.t.localRotation = Quaternion.Slerp(q, r, u); p.Bend(.35f * Mathf.Sin(u * Mathf.PI)); yield return null; } if (!p.g) yield break; p.t.localPosition = to; p.t.localRotation = r; p.Bend(0); }

    // ── 저쪽 차례 ──
    bool away; float awayT; readonly System.Random jusa = new System.Random();
    IEnumerator Jeo()
    {
        phase = "1겨누기"; near = false; var g = rule.Goreum(Mathf.Lerp(.12f, .9f, skill), jusa, 1); float e = 1 - skill, gg = Mathf.DeltaAngle(HakRule.Ap(1), g.ddeg) + Random.Range(-16f, 16) * e; var goal = g.at + Random.insideUnitCircle * .016f * e; aim = new Vector2(.14f, 0); gak = 0; draw = 0; float think = Random.Range(.7f, 1.2f), open = Random.Range(.35f, .6f); var from = aim; me.Go(Idle_); him.Go(Eager); him.Face(5); me.Face(0); cam.To(new Vector3(-.38f, .40f, 0), new Vector3(.05f, .03f, 0), 52, .5f, .08f);
        for (float t = 0; t < think + open; t += Time.deltaTime)
        {
            float k = Mathf.SmoothStep(0, 1, t / think); aim = Vector2.Lerp(from, goal, k) + new Vector2(Mathf.Sin(t * 5), Mathf.Cos(t * 4)) * .02f * (1 - k); gak = gg * k; draw = Mathf.Clamp01((t - think) / .28f); yeo = k > .6f ? rule.Bogi(aim, HakRule.Ap(1) + gak) : null; Son2(1, aim, draw);
            him.See(W(new Vector3(aim.x, .02f, aim.y))); me.See(W(new Vector3(aim.x, .02f, aim.y))); him.Go(draw > .1f ? Lift : Eager, 3.4f, .8f); yield return null;
        }
        yield return Chigi(1, 1);
    }

    // 몸이 두 손을 벌려 대고 있는 자리. 내 눈으로 볼 때 내 몸은 안 보이지만 옆에서 구경하는 사람한테는 보임
    void Son2(int w, Vector2 c, float open) { var b = Body(w); var d = HakRule.Dir(HakRule.Ap(w) + gak); var n = new Vector2(d.y, -d.x); float op = .035f + .11f * open; Vector3 P(float s) => W(new Vector3(c.x - d.x * .02f + n.x * op * s, .055f + .05f * open, c.y - d.y * .02f + n.y * op * s)); b.grip++; b.reach = P(1); b.reach2 = P(-1); b.reachW = Mathf.MoveTowards(b.reachW, 1, Time.deltaTime * 5); b.reachW2 = Mathf.MoveTowards(b.reachW2, 1, Time.deltaTime * 5); var nn = stage.TransformDirection(new Vector3(n.x, 0, n.y)); Mulim.Badak(b, 0, -nn); Mulim.Badak(b, 1, nn); }

    // ── 내 차례 ── 두 손은 마우스, 손목은 A D. 누르면 벌어지고 떼면 짝. 오래 벌리고 있으면 손이 떨림
    IEnumerator Mine()
    {
        phase = "0겨누기"; Eye(true); near = false; aim = new Vector2(-.13f, 0); gak = 0; held = false; draw = 0; bool armed = false; away = false; awayT = Random.Range(2.2f, 4); float t = 0, old = 0; him.Go(Idle_); him.Face(0); me.Go(Idle_); cam.To(new Vector3(-.40f, .37f, 0), new Vector3(.015f, -.01f, 0), 48, .45f, .05f); talk.Hint("마우스", "옮기기", "A D", "손목 돌리기", "왼쪽 단추", "눌렀다 떼기", "R", "몰래 불기"); if (nam != null) me.Go(Eager);
        while (true)
        {
            float dt = Time.deltaTime; t += dt; come = Mathf.MoveTowards(come, 1, dt * 3.5f); if (!Held) armed = true; var mv = Pad.Aim(dt) * (held ? .7f : 1); aim += Slide2(aim, .03f, mv); aim = new Vector2(Mathf.Clamp(aim.x, -.24f, .19f), Mathf.Clamp(aim.y, -.16f, .16f)); gak = Mathf.Clamp(gak + (siF >= Time.frameCount - 2 ? siG : Pad.Move.x) * 150 * dt, -HakRule.Gak, HakRule.Gak);
            if (!held) { if (armed && t > .2f && Click) { held = true; old = 0; Snd("rustle", .25f, 1.5f); } } else { old += dt; draw = Mathf.Min(1, draw + dt / .26f); if (!Held && old > .04f) break; }
            float tt = Mathf.Clamp01((old - 1.3f) / 1.5f) * (held ? 1 : 0); var ji = new Vector2(Mathf.PerlinNoise(Time.time * 9, 0) - .5f, Mathf.PerlinNoise(0, Time.time * 9) - .5f) * .05f * tt; var at = aim + ji; Two(at, Mathf.Lerp(.24f, 1, draw), Vector3.zero); yeo = rule.Bogi(at, HakRule.Ap(0) + gak); if (yeo.won > 0 && Time.time > flapT) { flapT = Time.time + .30f; Snd("flap", .10f + .05f * yeo.won, Random.Range(1.5f, 1.8f)); }
            me.See(W(Vector3.zero)); if (nam != null) { nam.Son(at, gak, held ? draw : 0, dt); Son2(0, at, held ? draw : 0); me.Go(held ? Lift : Eager, 3.4f, .8f); float na = Jehan - t; hud.Tag(na < 6 && na > 0 ? $"{Mathf.CeilToInt(na)}" : ""); if (na < 0) { aim2 = at; draw = 1; break; } } else awayT -= dt; if (awayT < 0) { away = !away; awayT = away ? Random.Range(1.4f, 2.4f) : Random.Range(3, 5.5f); if (away) { him.See(W(new Vector3(.9f, .5f, 1.8f))); if (Random.value < .6f) Malhae(1, "딴데봄"); } }
            if (!away) him.See(W(new Vector3(aim.x, .02f, aim.y))); if (Pad.Sneak && !held && t > .3f) { yeo = null; son.Hide(); left.Hide(); talk.Hint(); hud.Tag(); if (nam != null) yield return NamPuff(); else yield return Puff(0, !away); yield break; } if (held) aim2 = at; yield return null;
        }
        talk.Hint(); hud.Tag(); held = false; aim = aim2; yield return Chigi(0, 1);      /* 톡 눌러도 한 번 짝. 떨리던 종이는 넘어감 */
    }
    float come, flapT; Vector2 aim2;
    // 손끝을 바람 나갈 쪽으로 뻗고 마주 봄
    void Two(Vector2 c, float open, Vector3 jit)
    {
        float low = 1 - Mathf.SmoothStep(0, 1, come); var d = HakRule.Dir(HakRule.Ap(0) + gak); var n = new Vector2(d.y, -d.x); var at = new Vector3(c.x, 0, c.y) + jit + new Vector3(-.10f, -.02f, 0) * low; foreach (var h in new[] { son, left })
        {
            float s = h == son ? 1 : -1, o = s * (.034f + .085f * open + .05f * low); h.bend = 6; h.Palm(W(at + new Vector3(-d.x * .050f + n.x * o, .046f + .022f * open, -d.y * .050f + n.y * o)), stage.TransformDirection(new Vector3(d.x - n.x * s * .10f * (1 - open), -.42f, d.y - n.y * s * .10f * (1 - open)).normalized), stage.TransformDirection(new Vector3(n.x * s, .30f, n.y * s)).normalized, Son.Cup);
        }
    }
    IEnumerator Clap() { var c = aim; float d = Mathf.Lerp(.24f, 1, draw); for (float t = 0; t < .50f; t += Real.Dt) { if (!fp || phase == "0겨누기") break; float u = Mathf.Clamp01(t / .045f), o = Mathf.SmoothStep(0, 1, (t - .11f) / .34f); if (u < 1) Two(c, d * (1 - u * u) - .09f * u * u, Vector3.zero); else { come = 1; Two(c, -.09f * (1 - o) + .7f * o, new Vector3(-.16f, -.01f, 0) * o); } yield return null; } if (phase != "0겨누기") { son.Hide(); left.Hide(); } come = 0; }

    IEnumerator Chigi(int w, float k, HakRule.Blow on = null)
    {
        phase = w + "치기"; yeo = null; var b = Body(w); var o = Body(1 - w); float deg = HakRule.Ap(w) + gak; var d = HakRule.Dir(deg); var n = new Vector2(d.y, -d.x); b.Go(Down, 6, .8f); Snd("gust", .45f, 1.3f); if (w == 0) StartCoroutine(Clap()); else { Vector3 a = b.reach, c = b.reach2, e1 = W(new Vector3(aim.x - d.x * .02f + n.x * .012f, .055f, aim.y - d.y * .02f + n.y * .012f)), e2 = W(new Vector3(aim.x - d.x * .02f - n.x * .012f, .055f, aim.y - d.y * .02f - n.y * .012f)); for (float x = 0; x < .07f; x += Time.deltaTime) { float u = x / .07f; u *= u; b.reach = Vector3.Lerp(a, e1, u); b.reach2 = Vector3.Lerp(c, e2, u); yield return null; } b.reach = e1; b.reach2 = e2; }
        if (w == 0) yield return new WaitForSeconds(.045f); HakRule.Blow r = on; if (on != null) rule.Batgi(on); else { r = rule.Play(aim, deg, k); if (nam != null) NamSsem(r, k); } last = $"{(w == 0 ? "나" : "상대")} {r.won}장, 밀린 것 {r.moves.Count - r.won} ({rule.got[0]}:{rule.got[1]})"; Snd("clap", .55f + .4f * k, Random.Range(.94f, 1.06f)); cam.Shake(.28f + .22f * k); cam.Punch(1.0f + .5f * r.won); Rumble(.6f, .08f); puffs.Dust(aim, .16f, 5); StartCoroutine(Baram(aim, d)); near = true; eye.Clear(); pace = .05f; yield return new RealWait(.05f + .02f * r.won); pace = r.won > 1 ? .45f : r.won > 0 ? .7f : 1; if (w == 1) { StartCoroutine(Let(b, .3f)); Mulim.Badak(b, 0, Vector3.down, 0); Mulim.Badak(b, 1, Vector3.down, 0); } b.Go(Back_, 3, .8f);
        yield return Fly(r); pace = 1; yield return Take(w, r);
    }
    // 바람이 훑고 간 자리
    IEnumerator Baram(Vector2 at, Vector2 d) { for (int i = 1; i < 6; i++) { puffs.Dust(at + d * .038f * i, .10f, 2); yield return new WaitForSeconds(.016f); } }

    // 뒤집히는 것은 떠서 팔랑팔랑, 밀리는 것은 책상에 붙어 스르륵
    IEnumerator Fly(HakRule.Blow r)
    {
        float t = 0, end = 0; foreach (var m in r.moves) { end = Mathf.Max(end, m.wait + m.sec); nalgo.Add(m.id); } var tick = new bool[r.moves.Count];
        while (t < end + .02f)
        {
            t += Time.deltaTime; eye.Clear(); for (int i = 0; i < r.moves.Count; i++)
            {
                var m = r.moves[i]; if (!paper.TryGetValue(m.id, out var p)) continue; float u = Mathf.Clamp01((t - m.wait) / m.sec), e = 1 - (1 - u) * (1 - u), up = m.high * 4 * u * (1 - u) * (1.15f - .3f * u); var flat = Vector2.Lerp(m.from, m.to, e); var ax = Quaternion.Euler(0, m.ddeg + 90, 0) * Vector3.forward; float yaw = Mathf.Lerp(m.yaw0, m.yaw1, e);
                if (m.won) { var sway = HakRule.Dir(m.ddeg + 90) * .012f * Mathf.Sin(u * 7 + m.id) * u * (1 - u) * 4; p.t.localPosition = new Vector3(flat.x + sway.x, Mathf.Lerp(Nopi(m.lvl0), .017f, u) + up, flat.y + sway.y); float turn = 180 * Mathf.SmoothStep(0, 1, Mathf.Clamp01(u * 1.12f)) + 14 * Mathf.Sin(u * 17) * u * (1 - u) * 4; p.t.localRotation = Quaternion.AngleAxis(turn, ax) * Quaternion.Euler(0, yaw, 0); p.bendDir = HakRule.Dir(m.ddeg - m.yaw0); p.Bend(.75f * Mathf.Sin(u * Mathf.PI) * Mathf.Sin(u * 11 + i)); eye.Add(p.t.position); }
                else { float se = Mathf.Sin(u * Mathf.PI); p.t.localPosition = new Vector3(flat.x, Mathf.Lerp(Nopi(m.lvl0), Nopi(m.lvl1), u) + up, flat.y); p.t.localRotation = Quaternion.AngleAxis(16 * se * m.high * 60, ax) * Quaternion.Euler(0, yaw, 0); p.Gwi(Mathf.LerpAngle(m.lift0, m.lift1, e), yaw, .10f + 1.15f * Mathf.Lerp(m.gap0, m.gap1, u) + .5f * se); }
                if (u >= 1 && !tick[i]) { tick[i] = true; if (m.won) { Snd("flap", .34f, Random.Range(1.3f, 1.7f)); Snd("tok", .25f, 1.7f); } else Snd("fold", .16f, Random.Range(1.3f, 1.6f)); }
            }
            yield return null;
        }
        foreach (var m in r.moves) if (!m.won) nalgo.Remove(m.id);
    }

    // 넘어간 건 제 앞에 모음. 나머지는 떨어진 그대로 둠
    Vector3 Deomi(int w, int i) { float s = w == 0 ? -1 : 1; return new Vector3(s * .262f + .001f * (i % 3), .001f + i * .0011f, s * -.150f); }
    IEnumerator Take(int w, HakRule.Blow r)
    {
        phase = r.won > 0 ? "넘어감" : "안 넘어감"; var b = Body(w); var o = Body(1 - w); if (r.won > 0) Snd(w == 0 ? "win" : "lose", .32f, 1 + .06f * r.won); near = false; b.Go(r.won > 1 ? Yay : r.won > 0 ? Eager : Droop, 3, .6f); b.Face(r.won > 0 ? 2 : 4); o.Face(r.won > 1 ? 3 : r.won > 0 ? 4 : 2); var ddan = r.moves.Where(m => m.won).ToList();
        if (ddan.Any(m => HakRule.Foil(paper[m.id].print))) { bool na = w == 0 && Random.value < .5f; Malhae(na ? 0 : 1, na || w == 1 ? "은박땀" : "은박뺏김", true); } else if (r.won > 1) Malhae(w, "여럿", true); else if (r.won > 0) { if (Random.value < .3f) Malhae(w, "잘함"); } else if (Random.value < .4f) { bool na = w == 0 && Random.value < .3f; Malhae(na ? 0 : 1, na || w == 1 ? "아까움" : "못넘김"); }
        yield return new WaitForSeconds(r.won > 1 ? .5f : .15f); float ssi = .16f; int k = 0;
        foreach (var m in ddan) { var p = paper[m.id]; paper.Remove(m.id); nalgo.Remove(m.id); int i = won[w].Count; won[w].Add(p); var to = Deomi(w, i); StartCoroutine(Reach(b, p.t.position + Vector3.up * .03f, .09f, .3f)); yield return new WaitForSeconds(.09f); StartCoroutine(Set(p, to, Quaternion.Euler(0, i * 37 % 13 - 6, 0), ssi, .04f)); b.reach = W(to + Vector3.up * .04f); if (w == 0) StartCoroutine(Carry(p.t, .16f, Vector3.up * .006f, new Vector2(1, .25f), Son.Press)); Snd("fold", .5f, 1.2f + .08f * k++); yield return new WaitForSeconds(.10f); }
        Count(); StartCoroutine(Let(b)); b.Go(Idle_); b.Face(0); o.Face(0); yield return new WaitForSeconds(.10f);
    }

    // 몰래 후 불기. 딴 데 보고 있으면 제일 벌어진 한 장이 넘어감. 걸리면 딴 것 두 장 내놓고 차례도 넘어감
    IEnumerator Puff(int w, bool seen, bool ija = false)
    {
        var me = Body(w); var him = Body(1 - w); phase = "불기"; sneaks++; if (!ija) { me.Go(Down, 3.4f, .8f); me.Face(6); me.See(W(Vector3.zero)); StartCoroutine(Let(me)); } cam.To(new Vector3(-.26f, .17f, 0), new Vector3(.02f, .012f, 0), 50, .24f, .05f); yield return new WaitForSeconds(.26f); Snd("blow", .8f);
        if (!seen) { var r = rule.Bul(w); puffs.Dust(r.at, .1f, 3); last = "몰래 불기"; near = true; yield return Fly(r); near = false; yield return Take(w, r); if (nam == null && Random.value < .5f) { him.Face(5); Malhae(1, "모름", true); yield return new WaitForSeconds(1.0f); } him.See(W(Vector3.zero)); yield break; }
        phase = "걸림"; near = false; yield return new WaitForSeconds(.2f); Eye(false); hud.Big("반칙", 1.1f, Gold); Snd("desk", .8f); him.Go(Accuse, 4, .6f); him.Face(6); him.See(me.Head.position); me.Face(3); me.Go(Back_, 4, .6f); cam.To(new Vector3(0, .50f, -1.45f), new Vector3(0, .26f, 0), 38, 0); cam.Shake(.5f); if (nam == null) StartCoroutine(After(.5f, () => Malhae(1, "걸림", true))); yield return new WaitForSeconds(nam == null ? 1.8f : 1); me.Face(4); if (nam == null) Malhae(0, "걸림", true);
        int n = rule.Beol(w); for (int i = 0; i < n && won[w].Count > 0; i++) { var p = won[w][won[w].Count - 1]; won[w].RemoveAt(won[w].Count - 1); int j = won[1 - w].Count; won[1 - w].Add(p); StartCoroutine(Set(p, Deomi(1 - w, j), Quaternion.Euler(0, j * 37 % 13 - 6, 0), .3f, .05f)); Snd("fold", .5f, 1.1f); yield return new WaitForSeconds(.2f); } Count(); yield return new WaitForSeconds(.8f); if (nam == null) Malhae(1, "벌", true); rule.turn = 1 - w; yield return new WaitForSeconds(.6f); him.Face(0); me.Face(0); Eye(true);
    }

    // ── 시험 손 ──
    public string Dan => phase; (Vector2 at, float ddeg) su; int suN = -1, siF; float siG; readonly System.Random sir = new System.Random(5);
    public void Siheom(float sk, float s, ref Vector2 mv, ref bool press)
    {
        if (phase != "0겨누기" || rule == null) { suN = -1; return; } if (suN != rule.blows) { suN = rule.blows; su = rule.Goreum(sk, sir, 0); su.at += new Vector2((float)sir.NextDouble() - .5f, (float)sir.NextDouble() - .5f) * .03f * (1 - sk); } var to = su.at - aim; float g = Mathf.DeltaAngle(HakRule.Ap(0) + gak, su.ddeg); bool ok = to.magnitude < .005f && Mathf.Abs(g) < 4;
        siF = Time.frameCount; siG = Mathf.Clamp(g / 10, -1, 1); mv = Vector2.ClampMagnitude(new Vector2(-to.y, to.x) / .0004f * .22f, 30); press = ok && !held && s > .5f || held && draw < .97f;
    }

    IEnumerator Finish(int w)
    {
        phase = "끝남"; games++; skill = Mathf.Clamp01(skill + (w == 0 ? .25f : w == 1 ? -.15f : 0)); near = false; Eye(false); cam.To(new Vector3(.02f, .56f, -1.50f), new Vector3(0, .24f, 0), 39, .6f); if (w < 0) { hud.Big("비겼다", 1.8f, Cream); Snd("ting", .6f); me.Face(0); him.Face(0); Malhae(1, "비김", true); yield return new WaitForSeconds(1.9f); yield break; }
        var b = Body(w); var o = Body(1 - w); if (rule.got[0] == rule.got[1]) { if (Talking(1)) yield return new WaitForSeconds(.8f); hud.Big($"{rule.got[0]} 대 {rule.got[1]}", .9f, Cream); Malhae(1, w == 0 ? "똑같고짐" : "똑같고이김", true); yield return new WaitForSeconds(1.5f); } hud.Big(w == 0 ? "이겼다!" : "졌다", 2, w == 0 ? Gold : Pale); Snd(w == 0 ? "win" : "lose", .8f); b.Go(Yay, 3, .5f); b.Face(2); o.Go(Droop); o.Face(4); b.See(o.Head.position); o.See(b.Head.position); StartCoroutine(Kkeutmal(w, null, .6f)); for (int i = 0; i < 3; i++) { puffs.Bits(new Vector2(Random.Range(-.2f, .2f), 0), 12); yield return new WaitForSeconds(.45f); }
        yield return new WaitForSeconds(2.0f);
    }

    protected override void Clean() { Wipe(); rule = null; ring.Hide(); near = held = false; chair0.localPosition = c0; Bundle(); }
}
