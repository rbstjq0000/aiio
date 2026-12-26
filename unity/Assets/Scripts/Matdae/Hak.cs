using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 학종이 따먹기. 책상에 마주 앉아 여섯 장씩 걸어 반듯하게 쌓고, 손뼉 바람으로 넘김. 흰 면이 나오면 내 것
// 놀 때는 내 눈으로 봄. 두 손을 종이 옆에 대고, 누르면 손이 벌어지고, 앞으로 탁 밀면 손뼉, 아래로 탁 내리면 책상을 침
// 규칙은 HakRule. 판(stage)은 책상 윗면 한가운데라 사람 발은 y가 책상 높이만큼 아래임
public class Hak : Duel
{
    public Material printMat, backMat; public Transform chair0, chair1; public HakRule rule; readonly Dictionary<int, Paper> paper = new Dictionary<int, Paper>(); Ring ring; readonly List<Paper>[] won = { new List<Paper>(), new List<Paper>() }; readonly List<GameObject> props = new List<GameObject>(); public int sneaks; [HideInInspector] public Vector2 aim; [HideInInspector] public float hold, draw; [HideInInspector] public bool held; int games; float skill = 0; [HideInInspector] public string last = ""; Vector3 c0;

    protected override string[] Hello => new[] { "학종이 있냐? 여섯 장씩 걸자." }; protected override string[] Again => new[] { "내 거 돌려줘라. 한 판 더.", "또 할래? 앉아." };
    protected override Vector3? Via(Vector3 from) => new Vector3(-stand, 0, -.62f);

    // ── 종이 한 장 ── 앞은 무늬, 뒤는 흰색. 날 때 휘었다 펴짐
    public class Paper
    {
        readonly Transform shade; public void Shade() { if (shade) shade.position = t.position + Vector3.down * .006f; }
        public GameObject g; public Transform t; Mesh m; readonly Vector3[] v = new Vector3[N * N * 2], n = new Vector3[N * N * 2]; const int N = 5; public int print; float shown = -9; public Vector2 bendDir = Vector2.up;
        public Paper(Hak h, int print)
        {
            this.print = print; g = new GameObject("학종이"); t = g.transform; t.SetParent(h.stage, false); m = new Mesh(); m.MarkDynamic(); var uv = new Vector2[N * N * 2]; var a = new List<int>(); var b = new List<int>(); float s = .25f, x0 = print % 4 * s, y0 = 1 - (print / 4 + 1) * s, e = .004f;
            for (int k = 0; k < 2; k++) for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int q = k * N * N + j * N + i; float u = i / (N - 1f), w = j / (N - 1f); uv[q] = new Vector2(x0 + e + u * (s - 2 * e), y0 + e + w * (s - 2 * e)); if (i < N - 1 && j < N - 1) { var l = k == 0 ? a : b; if (k == 0) l.AddRange(new[] { q, q + N, q + N + 1, q, q + N + 1, q + 1 }); else l.AddRange(new[] { q, q + N + 1, q + N, q, q + 1, q + N + 1 }); } }
            Bend(0); m.vertices = v; m.uv = uv; m.subMeshCount = 2; m.SetTriangles(a, 0); m.SetTriangles(b, 1); m.normals = n; m.bounds = new Bounds(Vector3.zero, Vector3.one * .08f); g.AddComponent<MeshFilter>().sharedMesh = m; var mr = g.AddComponent<MeshRenderer>(); mr.sharedMaterials = new[] { h.printMat, h.backMat }; mr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            // 얇은 종이가 제 그림자를 제 몸에 드리워 줄이 가서, 그림자만 조금 작게 따로 둠
            var o = new GameObject("그림자"); o.transform.SetParent(t, false); o.transform.localScale = new Vector3(.9f, 1, .9f); o.AddComponent<MeshFilter>().sharedMesh = m; var ro = o.AddComponent<MeshRenderer>(); ro.sharedMaterials = mr.sharedMaterials; ro.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly; shade = o.transform; shade.localPosition = Vector3.zero;
        }
        public void Bend(float k)
        {
            if (Mathf.Abs(k - shown) < .0004f) return; shown = k; float h = HakRule.Half; for (int s = 0; s < 2; s++) for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) { int q = s * N * N + j * N + i; float x = (i / (N - 1f) * 2 - 1) * h, z = (j / (N - 1f) * 2 - 1) * h, d = (x * bendDir.x + z * bendDir.y) / h, sg = s == 0 ? 1 : -1; v[q] = new Vector3(x, k * h * d * d * .55f + sg * .00016f, z); n[q] = new Vector3(-bendDir.x * k * d * 1.1f, 1, -bendDir.y * k * d * 1.1f).normalized * sg; }
            m.vertices = v; m.normals = n;
        }
        public void Drop() { if (g) Destroy(g); Destroy(m); }
    }

    protected override void Start() { ring = new Ring(stage, ringMat, (x, z) => .003f + (Mathf.Abs(x) < .026f && Mathf.Abs(z) < .026f ? Top : 0)); base.Start(); c0 = chair0.localPosition; Bundle(); }
    void LateUpdate() { foreach (var p in paper.Values) p.Shade(); foreach (var l in won) foreach (var p in l) p.Shade(); }
    float Top => rule == null ? 0 : rule.pile.Count * HakRule.Thick * 2.2f;
    // 놀기 전에 덕배 앞에 놓인 뭉치
    void Bundle() { for (int i = 0; i < 9; i++) { var p = new Paper(this, i * 5 % 16); p.t.localPosition = new Vector3(.16f + .001f * (i % 3), .001f + i * .0011f, -.09f); p.t.localRotation = Quaternion.Euler(0, 8 + i * 37 % 9 - 4, 0); won[1].Add(p); } }

    // ── 자세 ── 의자에 앉음
    internal static Acting.Pose Sit(float lean, float r1, float r2) => new Acting.Pose().Hip(0, -.135f, 0, lean * .5f).Back(lean * .3f, 0, 0, lean * .3f, 0, 0).Head(-lean * .4f).Hand(.13f, r1, r2, -.13f, r1, r2).Elbow(1.2f, 1.2f, .2f, .2f).Foot(.02f, 0, .24f, -.02f, 0, .22f).Tip(0, 0, 8, -8);
    internal static readonly Acting.Pose Idle_ = Sit(10, .735f, .27f), Eager = Sit(24, .74f, .30f), Lift = Sit(4, 1.02f, .30f), Down = Sit(36, .74f, .34f), Back_ = Sit(-10, .95f, .16f), Yay = new Acting.Pose().Hip(0, -.115f, 0, -4).Back(-6, 0, 0, -8, 0, 0).Head(-10).Hand(.20f, 1.18f, .06f, -.20f, 1.18f, .06f).Elbow(2.2f, 2.2f, 0, 0).Foot(.02f, 0, .24f, -.02f, 0, .22f).Tip(0, 0, 8, -8), Droop = new Acting.Pose().Hip(0, -.140f, 0, 14).Back(18, 0, 0, 18, 0, 0).Head(18).Hand(.15f, .72f, .20f, -.15f, .72f, .20f).Elbow(1.3f, 1.3f).Foot(.02f, 0, .24f, -.02f, 0, .22f).Tip(0, 0, 8, -8), Accuse = new Acting.Pose().Hip(0, -.120f, .02f, 12, -10).Back(6, -8, 0, 6, -10, 0).Head(-4).Hand(.04f, .90f, .40f, -.15f, .74f, .22f).Elbow(.8f, 1.2f, .2f, .3f).Foot(.02f, 0, .24f, -.02f, 0, .22f).Tip(0, 0, 8, -8);
    protected override Acting.Pose Rest => Idle_;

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
            yield return Match(); phase = "끝"; talk.Hint("E", "한 판 더", "Esc", "그만하기"); while (!Pad.Use) yield return null; talk.Hint();
        }
    }

    public int Got(int w) => rule == null ? 0 : rule.got[w];
    void Count() { for (int s = 0; s < 2; s++) hud.Set(s, rule.got[s], 0, i => Color.white, 58); }
    void Wipe() { foreach (var p in paper.Values) p.Drop(); paper.Clear(); foreach (var l in won) { foreach (var p in l) p.Drop(); l.Clear(); } }

    IEnumerator Match()
    {
        Wipe(); rule = new HakRule((uint)Random.Range(1, int.MaxValue)); Count(); phase = "쌓기"; me.Face(0); him.Face(0); me.Go(Idle_); him.Go(Idle_); near = false; Eye(true); var all = Enumerable.Range(0, 16).OrderBy(_ => Random.value).Take(HakRule.Bet * 2).ToList(); var o = all.OrderBy(p => HakRule.Foil(p) ? 0 : 1).ToList(); rule.Stack(o);   // 은박은 아까워서 맨 밑에 깖
        Say(1, met ? "자, 여섯 장. 너도 내." : "여섯 장씩 걸고, 뒤집혀서 하얀 데 나오면 가져가는 거다."); met = true; cam.To(new Vector3(-.48f, .38f, 0), new Vector3(.12f, .10f, 0), 52, .7f, .10f);
        for (int i = 0; i < rule.pile.Count; i++)
        {
            int w = i % 2; var s = rule.pile[i]; var p = new Paper(this, s.print); paper[s.id] = p; p.t.localPosition = new Vector3(w == 0 ? -.30f : .30f, .05f, -.02f); var b = Body(w); b.See(W(Vector3.zero)); StartCoroutine(Reach(b, W(new Vector3(0, .06f + i * .001f, 0)), .11f, .3f)); StartCoroutine(Set(p, At(s, i), Quaternion.Euler(0, s.yaw, 0), .16f, .03f)); Snd("fold", .45f, 1.15f + .02f * i); yield return new WaitForSeconds(.12f);
        }
        // 두 손으로 톡톡 쳐서 가지런히
        yield return new WaitForSeconds(.12f); StartCoroutine(Let(me)); him.reach2 = him.reach; for (float x = 0; x < .5f; x += Time.deltaTime) { float g = .034f + .012f * Mathf.Abs(Mathf.Cos(x * 14)); him.grip++; him.reach = W(new Vector3(0, .035f, g + .01f)); him.reach2 = W(new Vector3(0, .035f, -g - .01f)); him.reachW = him.reachW2 = Mathf.Clamp01(x * 8); if (Mathf.Repeat(x, .22f) < Time.deltaTime) Snd("tok", .25f, 1.6f); yield return null; } StartCoroutine(Let(him));
        rule.turn = Random.Range(0, 2); hud.Big(rule.turn == 0 ? "나부터!" : "덕배부터!", .9f); if (rule.turn == 1) Say(1, "내가 먼저 한다!"); else Say(1, "너부터 해. 봐줄게."); yield return new WaitForSeconds(.9f);
        while (!rule.Over && rule.blows < 40) yield return Turn(rule.turn);
        yield return Finish(rule.Winner);
    }
    Vector3 At(HakRule.Sheet s, int i) => new Vector3(s.at.x, .0006f + i * HakRule.Thick * 2.2f, s.at.y);
    IEnumerator Set(Paper p, Vector3 to, Quaternion r, float sec, float high) { var a = p.t.localPosition; var q = p.t.localRotation; for (float x = 0; x < sec; x += Time.deltaTime) { if (!p.g) yield break; float u = Mathf.SmoothStep(0, 1, x / sec); p.t.localPosition = Vector3.Lerp(a, to, u) + Vector3.up * high * 4 * u * (1 - u); p.t.localRotation = Quaternion.Slerp(q, r, u); p.Bend(.35f * Mathf.Sin(u * Mathf.PI)); yield return null; } if (!p.g) yield break; p.t.localPosition = to; p.t.localRotation = r; p.Bend(0); }

    // ── 치는 차례 ── 0은 손뼉, 1은 책상 치기
    static readonly string[] Way = { "손뼉 바람", "책상 치기" }, WaySay = { "바람을 한쪽 밑으로. 한두 장씩 확실하게", "두 손으로 탕. 여러 장이 들썩이는데 잘 도망감" }; public int way; bool away; float awayT;
    IEnumerator Turn(int w)
    {
        if (w == 0) { yield return Mine(); yield break; } phase = w + "겨누기"; var b = Body(w); var o = Body(1 - w); near = false; float s = w == 0 ? -1 : 1; if (w == 1) way = Random.value < .75f ? 0 : 1; hold = 0; aim = new Vector2(s * .075f, 0); var goal = rule.Best(way) + new Vector2(Random.Range(-1f, 1), Random.Range(-1f, 1)) * .020f; goal += new Vector2(Random.Range(-1f, 1), Random.Range(-1f, 1)) * .022f * (1 - skill); float until = Rule.Full + Random.Range(-.22f, .30f) - .22f * (1 - skill) * Random.value, think = Random.Range(.8f, 1.4f), t = 0; bool armed = false, sweet = false; var from = aim; o.Go(Idle_); b.Go(Eager); b.Face(5); o.Face(0); away = false; awayT = Random.Range(2.2f, 4);
        cam.To(new Vector3(-.40f, .33f, 0), new Vector3(.06f, .07f, 0), 50, .5f, .10f); if (w == 0) talk.Hint("마우스", "겨누기", "왼쪽 단추", "꾹 눌렀다 떼기", "휠", "치는 법 바꾸기"); int shown = -1;
        while (true)
        {
            float dt = Time.deltaTime; t += dt; bool fire = false;
            if (w == 0)
            {
                aim = Vector2.ClampMagnitude(aim + Pad.Aim(dt) * (hold > 0 ? .25f : .6f), .12f); int d = Pad.Wheel; if (d != 0 && hold <= 0) { way = 1 - way; Snd("fold", .3f, 1.3f); } if (shown != way) { shown = way; hud.Tag(Way[way], WaySay[way]); }
                if (!Held) { if (hold > .13f) fire = true; else hold = 0; armed = true; } else if (armed) { hold += dt; hud.Tag(); shown = -1; }
                // 덕배가 딴 데 볼 때 몰래 입으로 불기
                awayT -= dt; if (awayT < 0) { away = !away; awayT = away ? Random.Range(1.8f, 2.6f) : Random.Range(3, 5); if (away) { him.See(W(new Vector3(.9f, .5f, 1.8f))); if (!Talking(1)) Say(1, "어, 축구한다.", "점심 뭐였지?", "선생님 오나?", "밖에 덥겠다."); } }
                if (!away) him.See(W(new Vector3(aim.x, .02f, aim.y))); if (hold <= 0 && away) talk.Mark(W(new Vector3(0, .10f, 0)), "R", "몰래 후 불기"); if (Pad.Sneak && hold <= 0 && t > .3f) { ring.Hide(); hud.Tag(); talk.Hint(); yield return Puff(!away); yield break; }
            }
            else { float u = Mathf.Clamp01(t / think); aim = Vector2.Lerp(from, goal, Mathf.SmoothStep(0, 1, u)) + new Vector2(Mathf.Sin(t * 5), Mathf.Cos(t * 4)) * .02f * (1 - u); if (t > think + .2f) { hold += dt; if (hold >= until) fire = true; } o.See(W(new Vector3(aim.x, .02f, aim.y))); }
            float p = Mathf.Clamp01(hold / Rule.Full), fit = rule.Fit(aim, way); bool late = hold > Rule.Late; if (Rule.Sweet(hold) != sweet) { sweet = !sweet; if (sweet) Snd("ting", w == 0 ? .5f : .22f); } cam.Near(p); cam.Focus(new Vector3(0, .01f, 0)); b.See(W(new Vector3(aim.x, .02f, aim.y)));
            Hands(b, w, p, late ? Mathf.Min(.02f, (hold - Rule.Late) * .05f) : 0); b.Go(p > .1f ? Lift : Eager, 3.4f, .8f); b.Face(p > 0 ? 6 : 5);
            var top = paper[rule.pile[rule.pile.Count - 1].id]; top.bendDir = HakRule.Dir(rule.lift); top.Bend(.16f + fit * (.12f + .25f * p) * (.8f + .2f * Mathf.Sin(Time.time * 34)));
            ring.Set(aim, Mathf.Lerp(way == 0 ? .026f : .046f, way == 0 ? .016f : .030f, p), sweet ? new Color(1, .86f, .25f, 1) : new Color(1, 1, 1, w == 0 ? .8f : .35f)); if (fire) break; yield return null;
        }
        ring.Hide(); hud.Tag(); talk.Hint(); cam.Near(0); yield return Strike(w);
    }

    // ── 내 차례 ── 두 손을 마우스로 옮김. 눌러서 당기면 벌어지고 앞으로 밀면 짝
    IEnumerator Mine()
    {
        phase = "0겨누기"; Eye(true); near = false; aim = new Vector2(-.02f, -.055f); held = false; draw = hold = 0; bool armed = false; away = false; awayT = Random.Range(2.2f, 4); float t = 0, wob = 0; int shown = -1; var fl = new Flick(); him.Go(Idle_); him.Face(0); me.Go(Idle_); cam.To(new Vector3(-.30f, .30f, 0), new Vector3(.015f, .0f, 0), 44, .45f, .06f); talk.Hint("마우스", "손 옮기기", "왼쪽 단추", way == 0 ? "누른 채 앞으로 짝" : "누른 채 아래로 탕", "휠", "치는 법 바꾸기");
        while (true)
        {
            float dt = Time.deltaTime; t += dt; come = Mathf.MoveTowards(come, 1, dt * 3.5f); if (!Held) armed = true;
            if (!held)
            {
                var mv = Pad.Aim(dt); aim = Vector2.ClampMagnitude(aim + Slide2(aim, .03f, mv), .12f); if (Pad.Wheel != 0) { way = 1 - way; talk.Hint("마우스", "손 옮기기", "왼쪽 단추", way == 0 ? "누른 채 앞으로 짝" : "누른 채 아래로 탕", "휠", "치는 법 바꾸기"); come = .2f; Snd("fold", .3f, 1.3f); } if (shown != way) { shown = way; hud.Tag(Way[way], WaySay[way]); }
                if (armed && t > .25f && Click) { held = true; fl.dir = way == 0 ? Vector2.up : Vector2.down; fl.Begin(); hud.Tag(); Snd("rustle", .25f, 1.5f); }
            }
            else { int q = fl.Step(Held, dt); draw = fl.draw; if (q > 0) break; if (q < 0) { held = armed = false; draw = 0; shown = -1; } }
            wob = held ? fl.Wobble() : 0; var at = aim + new Vector2(0, wob * .0022f); Two(at, Mathf.Lerp(.24f, 1, draw) * fl.Release, held ? fl.Shake() * 2 : Vector3.zero);
            // 손이 들뜬 쪽에 가까우면 맨 윗장이 팔락임. 어디를 쳐야 하는지는 이걸 보고 앎
            var top = paper[rule.pile[rule.pile.Count - 1].id]; top.bendDir = HakRule.Dir(rule.lift); float fit = rule.Fit(at, way); top.Bend(.16f + fit * (.12f + .25f * draw) * (.8f + .2f * Mathf.Sin(Time.time * 34))); cam.Near(draw * .5f); cam.Focus(new Vector3(0, .01f, 0)); me.See(W(Vector3.zero));
            awayT -= dt; if (awayT < 0) { away = !away; awayT = away ? Random.Range(1.8f, 2.6f) : Random.Range(3, 5); if (away) { him.See(W(new Vector3(.9f, .5f, 1.8f))); if (!Talking(1)) Say(1, "어, 축구한다.", "점심 뭐였지?", "선생님 오나?", "밖에 덥겠다."); } }
            if (!away) him.See(W(new Vector3(aim.x, .02f, aim.y))); if (!held && away) talk.Mark(W(new Vector3(0, .07f, 0)), "R", "몰래 후 불기"); if (Pad.Sneak && !held && t > .3f) { son.Hide(); left.Hide(); hud.Tag(); talk.Hint(); yield return Puff(!away); yield break; } yield return null;
        }
        cam.Near(0); talk.Hint(); held = false; float pw = fl.Power(.70f), off = fl.off; aim = Vector2.ClampMagnitude(aim + new Vector2(0, wob * .0022f - off * .0022f), .13f); hold = Rule.Hold(pw); float good = rule.Fit(aim, way); string a = Flick.Strong(pw), b = Mathf.Abs(off) > .8f ? fl.Bias(wob) : good > .75f ? "들뜬 데 딱 맞음" : good > .35f ? "들뜬 데서 조금 벗어남" : "들뜬 데가 아님"; StartCoroutine(After(.35f, () => { hud.Tag(a, b); StartCoroutine(After(1.2f, () => hud.Tag())); })); yield return Strike(0);
    }
    float come;
    // 손뼉은 손끝을 앞으로 뻗고 마주 봄. 책상 치기는 손바닥이 아래
    void Two(Vector2 c, float open, Vector3 jit)
    {
        float low = 1 - Mathf.SmoothStep(0, 1, come); var at = new Vector3(c.x, 0, c.y) + jit + new Vector3(-.10f, -.02f, 0) * low; foreach (var h in new[] { son, left })
        {
            float s = h == son ? -1 : 1; h.bend = 6; if (way == 0) h.Palm(W(at + new Vector3(-.048f, .046f + .022f * open, s * (.016f + .018f + .085f * open + .05f * low))), stage.TransformDirection(new Vector3(1, -.42f, -s * .10f * (1 - open)).normalized), stage.TransformDirection(new Vector3(0, .30f, s)).normalized, Son.Cup);
            else h.Palm(W(at + new Vector3(-.040f - .03f * open, .016f + .17f * open, s * (.066f + .02f * low))), stage.TransformDirection(new Vector3(1, .25f * open - .06f, -s * .22f)), stage.TransformDirection(new Vector3(-.25f * open, 1, 0)), Son.Flat);
        }
    }
    IEnumerator Clap() { var c = aim; int y = way; float d = Mathf.Lerp(.24f, 1, draw); for (float t = 0; t < .55f; t += Real.Dt) { if (!fp || y != way || phase == "넘어감" && t > .4f) break; float u = Mathf.Clamp01(t / .045f), o = Mathf.SmoothStep(0, 1, (t - .13f) / .4f); if (u < 1) Two(c, d * (1 - u * u) - .09f * u * u, Vector3.zero); else { come = 1; Two(c, -.09f * (1 - o) + .7f * o, new Vector3(-.14f, -.01f, 0) * o); } yield return null; } son.Hide(); left.Hide(); come = 0; }

    // 두 손 자리. 손뼉은 벌렸다가 모으고, 책상 치기는 들었다가 내려침
    void Hands(Acting b, int w, float p, float jit)
    {
        float s = w == 0 ? -1 : 1; var side = new Vector3(0, 0, w == 0 ? -1 : 1); var at = new Vector3(aim.x + s * .02f, 0, aim.y); var j = new Vector3(Random.Range(-jit, jit), Random.Range(-jit, jit), Random.Range(-jit, jit)); b.grip++;
        if (way == 0) { float open = .045f + .15f * p; b.reach = W(at + side * open + Vector3.up * (.075f + .05f * p) + j); b.reach2 = W(at - side * open + Vector3.up * (.075f + .05f * p) + j); }
        else { float up = .07f + .26f * p; b.reach = W(at + side * .075f + Vector3.up * up + j); b.reach2 = W(at - side * .075f + Vector3.up * up + j); }
        b.reachW = Mathf.MoveTowards(b.reachW, 1, Time.deltaTime * 5); b.reachW2 = Mathf.MoveTowards(b.reachW2, 1, Time.deltaTime * 5);
    }

    IEnumerator Strike(int w)
    {
        phase = w + "치기"; var b = Body(w); var o = Body(1 - w); float s = w == 0 ? -1 : 1, power = Rule.Power(hold); var side = new Vector3(0, 0, w == 0 ? -1 : 1); var at = new Vector3(aim.x + s * .02f, 0, aim.y); Vector3 a = b.reach, c = b.reach2; b.Go(Down, 6, .8f); Snd("gust", .45f, 1.3f); if (w == 0) StartCoroutine(Clap());
        float swing = w == 0 ? .045f : .075f; Vector3 e1 = way == 0 ? at + side * .012f + Vector3.up * .055f : at + side * .070f + Vector3.up * .016f, e2 = way == 0 ? at - side * .012f + Vector3.up * .055f : at - side * .070f + Vector3.up * .016f; for (float x = 0; x < swing; x += Time.deltaTime) { float u = x / swing; u *= u; b.reach = Vector3.Lerp(a, W(e1), u); b.reach2 = Vector3.Lerp(c, W(e2), u); yield return null; } b.reach = W(e1); b.reach2 = W(e2);
        var r = rule.Play(way, aim, hold); last = $"{Way[way]} 세기 {r.power:0.00} 겨냥 {r.fit:0.00} 합 {r.q:0.00} 넘긴 장 {r.won} 책상 밖 {r.off}"; if (way == 0) { Snd("clap", .55f + .45f * power, Random.Range(.94f, 1.06f)); } else { Snd("desk", .6f + .4f * power, Random.Range(.94f, 1.05f)); Snd("slap", .4f * power); }
        cam.Shake((way == 0 ? .25f : .45f) + .35f * power); cam.Punch(1.2f + 1.2f * power); Rumble(power, .08f); puffs.Dust(aim, .16f, 5); StartCoroutine(Shock(aim, power)); o.Kick(3, -30 * power); near = true; eye.Clear(); pace = .05f; yield return new RealWait(.04f + .05f * power); pace = r.won > 0 ? .30f : .8f; StartCoroutine(Let(b, .3f)); b.Go(Back_, 3, .8f);
        if (r.won > 0) cam.To(new Vector3(-.34f, .30f, 0), new Vector3(.02f, .055f, 0), 50, .3f, .10f); yield return Fly(r); pace = 1; yield return Take(w, r);
    }
    IEnumerator Shock(Vector2 at, float k) { for (float t = 0; t < .22f; t += Real.Dt) { float u = t / .22f, e = 1 - (1 - u) * (1 - u); ring.Set(at, Mathf.Lerp(.02f, .07f + .07f * k, e), new Color(1, 1, 1, .9f * (1 - u))); yield return null; } ring.Hide(); }

    // 종이가 날아올라 뒤집히고 팔랑팔랑 내려옴
    IEnumerator Fly(HakRule.Blow r)
    {
        float t = 0, end = 0; foreach (var m in r.moves) end = Mathf.Max(end, m.wait + m.sec); var tick = new bool[r.moves.Count]; int n = paper.Count(p => p.Value.g);
        while (t < end + .02f)
        {
            t += Time.deltaTime; eye.Clear(); for (int i = 0; i < r.moves.Count; i++)
            {
                var m = r.moves[i]; if (!paper.TryGetValue(m.id, out var p)) continue; float u = Mathf.Clamp01((t - m.wait) / m.sec); var ax = Quaternion.Euler(0, m.axis + 90, 0) * Vector3.forward; float y0 = .0006f + (r.moves.Count - 1 - m.level) * HakRule.Thick * 2.2f, y1 = .0006f + m.level * .0007f, up = m.high * 4 * u * (1 - u) * (1.15f - .3f * u);
                var flat = Vector2.Lerp(m.from, m.to, 1 - (1 - u) * (1 - u)); var sway = HakRule.Dir(m.axis + 90) * m.sway * .012f * Mathf.Sin(u * 7) * u * (1 - u) * 4; p.t.localPosition = new Vector3(flat.x + sway.x, Mathf.Lerp(y0, y1, u) + up, flat.y + sway.y);
                float turn = 180 * m.half * Mathf.SmoothStep(0, 1, Mathf.Clamp01(u * 1.12f)) + (m.half == 0 ? 38 * Mathf.Sin(u * Mathf.PI) * Mathf.Clamp01(m.high * 40) : 0) + 14 * Mathf.Sin(u * 17) * u * (1 - u) * 4; p.t.localRotation = Quaternion.AngleAxis(turn, ax) * Quaternion.Euler(0, Mathf.Lerp(m.yaw0, m.yaw1, u), 0); p.bendDir = HakRule.Dir(m.axis - m.yaw0); p.Bend(.75f * Mathf.Sin(u * Mathf.PI) * Mathf.Sin(u * 11 + i));
                if (u > .02f && m.high > .02f) eye.Add(p.t.position); if (u >= 1 && !tick[i]) { tick[i] = true; if (m.high > .001f) Snd("flap", m.won && !m.off ? .30f : .16f, Random.Range(1.3f, 1.7f)); if (m.off) StartCoroutine(Slip(p, m)); }
            }
            yield return null;
        }
    }
    IEnumerator Slip(Paper p, HakRule.Move m) { var a = p.t.localPosition; var d = new Vector3(m.to.x, 0, m.to.y).normalized; for (float x = 0; x < .35f; x += Time.deltaTime) { if (!p.g) yield break; float u = x / .35f; p.t.localPosition = a + d * .10f * u - Vector3.up * .30f * u * u; p.t.localRotation *= Quaternion.Euler(200 * Time.deltaTime, 90 * Time.deltaTime, 0); yield return null; } }

    // 넘어간 건 가져가고 나머지는 다시 쌓음
    IEnumerator Take(int w, HakRule.Blow r)
    {
        phase = r.won > 0 ? "넘어감" : "안 넘어감"; var b = Body(w); var o = Body(1 - w); if (r.won > 0) { hud.Big(r.won == 1 ? "한 장!" : r.won == 2 ? "두 장!" : r.won == 3 ? "세 장!" : r.won + "장!", .9f, w == 0 ? Gold : Cream); Snd(w == 0 ? "win" : "lose", .4f, 1 + .06f * r.won); } yield return new WaitForSeconds(r.won > 0 ? .40f : .15f);
        near = false; cam.To(new Vector3(-.48f, .38f, 0), new Vector3(.12f, .12f, 0), 52, .4f, .10f); b.Go(r.won > 0 ? Yay : Droop, 3, .6f); b.Face(r.won > 0 ? 2 : 4); o.Face(r.won > 1 ? 3 : r.won > 0 ? 4 : 2);
        if (r.won > 1) { if (w == 0) Say(0, $"우와, {(r.won == 2 ? "두" : r.won == 3 ? "세" : r.won.ToString())} 장!", "우르르 넘어간다!"); else Say(1, "다 넘어갔다!", "손바닥 얼얼해."); } else if (r.won == 1) { if (w == 0) Say(0, "한 장 땄다!", "넘어갔다!"); else Say(1, "앗싸, 한 장.", "이건 내 거."); } else { if (w == 0) Say(1, "바람이 어디로 가냐.", "에이, 간지럽기만 하네.", "들린 쪽에다 쳐야지."); else Say(1, "아, 손에 땀 나서 그래.", "방금 누가 문 열었지?", "연습이야, 연습."); }
        if (r.off > 0) { StartCoroutine(After(.9f, () => Say(1, "떨어진 건 도로 쌓는다.", "책상 밖은 무효."))); } yield return new WaitForSeconds(r.won > 0 ? .7f : .45f); b.Go(Eager); o.Go(Idle_);
        // 하나씩 집어 자기 앞에 모음
        float s = w == 0 ? -1 : 1; int k = 0; foreach (var m in r.moves.Where(m => m.won && !m.off).ToList()) { var p = paper[m.id]; paper.Remove(m.id); int i = won[w].Count; won[w].Add(p); StartCoroutine(Reach(b, p.t.position + Vector3.up * .03f, .10f, .3f)); yield return new WaitForSeconds(.10f); var to = new Vector3(s * .16f + .001f * (i % 3), .001f + i * .0011f, s * -.09f); StartCoroutine(Set(p, to, Quaternion.Euler(0, i * 37 % 13 - 6, 0) * Quaternion.Euler(0, 0, 180 * 0), .18f, .04f)); b.reach = W(to + Vector3.up * .04f); if (w == 0) StartCoroutine(Carry(p.t, .16f, Vector3.up * .006f, new Vector2(1, .25f), Son.Press)); Snd("fold", .5f, 1.2f + .08f * k++); yield return new WaitForSeconds(.08f); }
        Count(); if (rule.pile.Count > 0) { foreach (var x in new[] { me, him }) x.See(W(Vector3.zero)); for (int i = 0; i < rule.pile.Count; i++) { var q = rule.pile[i]; StartCoroutine(Set(paper[q.id], At(q, i), Quaternion.Euler(0, q.yaw, 0), .24f, .02f)); } StartCoroutine(Reach(o, W(new Vector3(0, .05f, 0)), .16f)); Snd("rustle", .4f, 1.3f); yield return new WaitForSeconds(.28f); } StartCoroutine(Let(b)); StartCoroutine(Let(o)); b.Face(0); o.Face(0); yield return new WaitForSeconds(.12f);
    }

    // 몰래 후 불기. 안 들키면 맨 위 한 장이 넘어감
    IEnumerator Puff(bool seen)
    {
        phase = "불기"; sneaks++; me.Go(Down, 3.4f, .8f); me.Face(6); me.See(W(Vector3.zero)); StartCoroutine(Let(me)); cam.To(new Vector3(-.19f, .115f, 0), new Vector3(.02f, .012f, 0), 46, .26f, .05f); yield return new WaitForSeconds(.28f); Snd("blow", .8f); puffs.Dust(new Vector2(-.05f, 0), .1f, 3);
        if (!seen) { var r = rule.Play(0, rule.Best(0), .60f); last = $"몰래 불기, 넘긴 장 {r.won}"; near = true; pace = .7f; yield return Fly(r); pace = 1; if (r.won > 0) { yield return Take(0, r); if (Random.value < .5f) { him.Face(5); Say(1, "어? 언제 쳤어? 소리 안 났는데?", "어, 하나도 안 넘어갔네."); yield return new WaitForSeconds(1.0f); } } else yield return Take(0, r); him.See(W(Vector3.zero)); yield break; }
        phase = "걸림"; near = false; yield return new WaitForSeconds(.2f); Eye(false); hud.Big("반칙!", 1.1f, Gold); Snd("desk", .8f); him.Go(Accuse, 4, .6f); him.Face(6); him.See(me.Head.position); me.Face(3); me.Go(Back_, 4, .6f); cam.To(new Vector3(0, .50f, -1.45f), new Vector3(0, .26f, 0), 38, 0); cam.Shake(.5f); StartCoroutine(After(.5f, () => Say(1, "야! 입으로 부는 게 어딨어! 반칙!", "너 방금 후 했지! 다 봤어!"))); yield return new WaitForSeconds(2.2f); me.Face(4); Say(0, "한숨 쉰 건데...", "하품한 거야.", "더워서 그랬지."); yield return new WaitForSeconds(1.2f); Say(1, "반칙했으니까 내 차례야."); rule.turn = 1; yield return new WaitForSeconds(.8f); him.Face(0); me.Face(0);
    }

    IEnumerator Finish(int w)
    {
        phase = "끝남"; games++; skill = Mathf.Clamp01(skill + (w == 0 ? .25f : w == 1 ? -.15f : 0)); near = false; Eye(false); cam.To(new Vector3(.02f, .56f, -1.50f), new Vector3(0, .24f, 0), 39, .6f); if (w < 0) { hud.Big("비겼다", 1.8f, Cream); Snd("ting", .6f); me.Face(0); him.Face(0); Say(1, "뭐야, 똑같네. 다시 해."); yield return new WaitForSeconds(1.9f); yield break; }
        var b = Body(w); var o = Body(1 - w); if (rule.got[0] == rule.got[1]) { hud.Big("똑같다!", .9f, Cream); Say(1, w == 0 ? "똑같네. 그럼 마지막 장 넘긴 니가 이긴 거지, 뭐." : "똑같네? 마지막 장은 내가 넘겼다!"); yield return new WaitForSeconds(1.5f); } hud.Big(w == 0 ? "이겼다!" : "졌다", 2, w == 0 ? Gold : Pale); Snd(w == 0 ? "win" : "lose", .8f); b.Go(Yay, 3, .5f); b.Face(2); o.Go(Droop); o.Face(4); b.See(o.Head.position); o.See(b.Head.position); for (int i = 0; i < 3; i++) { puffs.Bits(new Vector2(Random.Range(-.2f, .2f), 0), 12); yield return new WaitForSeconds(.45f); }
        if (w == 0) Say(1, "아, 은박은 돌려주면 안 되냐?", "내일 새 거 사 올 거야. 기다려."); else Say(1, "잘 쓸게. 이걸로 학 천 마리 접는다.", "오늘 손이 딱 붙네."); yield return new WaitForSeconds(1.6f);
    }

    protected override void Clean() { Wipe(); rule = null; ring.Hide(); near = held = false; chair0.localPosition = c0; Bundle(); }
}
