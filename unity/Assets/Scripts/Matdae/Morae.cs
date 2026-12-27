using System.Collections;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// 모래 뺏기. 모래 더미에 나뭇가지를 꽂고 번갈아 두 손으로 끌어 감. 쓰러뜨린 사람이 짐. 두 판 먼저
// 마우스가 두 손. 왼쪽 단추를 누르면 손날이 모래에 박히고, 내 쪽으로 당기는 만큼 모래가 쓸려 옴. 내 앞에 한 줌이 안 되면 더 가져와야 함
public class Morae : Noli
{
    public Material sandMat; public Material grainMat; MoraeRule.Tool tool = MoraeRule.Hands; public MoraeRule rule = new MoraeRule(); Sand sand; Mesh pile; Transform mound, twig; Vector3[] v, nm; float acc, hush; int turn; [HideInInspector] public Vector2 hand; [HideInInspector] public float sink, mine, had; float top, low, spill; Vector2 was, from; float miss = .5f; bool near; readonly System.Random rnd = new System.Random();
    protected override string[] Hello => new[] { "나뭇가지 꽂아 놨다. 모래 뺏기 하자." }; protected override string[] Again => new[] { "또? 이번엔 살살 판다.", "모래 다시 쌓아 놨다." };
    protected override float Big => 1.0f; protected override Vector3 Arm => new Vector3(.15f, -.13f, -.09f); protected override float Elbow => 2.4f; protected override Vector2 Bent => new Vector2(34, 26);
    static readonly Son.Pose Wall_ = new Son.Pose { i = new Vector3(12, 18, 9), m = new Vector3(14, 20, 10), r = new Vector3(16, 20, 11), p = new Vector3(17, 20, 11), t1 = new Vector3(-6, -8, -10), t2 = new Vector3(0, -6, -4), t3 = new Vector3(0, -4, -4) };

    protected override void Set()
    {
        const int X = MoraeRule.NX, Z = MoraeRule.NZ; pile = new Mesh(); pile.MarkDynamic(); v = new Vector3[X * Z]; nm = new Vector3[X * Z]; var uv = new Vector2[X * Z]; var t = new int[(X - 1) * (Z - 1) * 6]; int q = 0; for (int j = 0; j < Z; j++) for (int i = 0; i < X; i++) { var p = MoraeRule.At(i, j); v[j * X + i] = new Vector3(p.x, 0, p.y); uv[j * X + i] = p * 3.4f; if (i < X - 1 && j < Z - 1) { int k = j * X + i; t[q++] = k; t[q++] = k + X; t[q++] = k + 1; t[q++] = k + 1; t[q++] = k + X; t[q++] = k + X + 1; } }
        pile.vertices = v; pile.uv = uv; pile.triangles = t; pile.bounds = new Bounds(new Vector3(0, .1f, 0), new Vector3(1, .4f, .7f)); mound = Put("모래 더미", pile, sandMat, new Vector3(0, -.0025f, 0)); twig = Part("twig", Vector3.zero); sand = new Sand(stage, grainMat); New();
    }
    void New() { rule = new MoraeRule { crumbs = new List<Vector2>() }; rule.Heap(rnd); rule.crumbs.Clear(); sand.Lay(rule); Draw(0); Stick(); }
    void OnDestroy() => sand?.Free();
    void Draw(float dt)
    {
        const int X = MoraeRule.NX, Z = MoraeRule.NZ; var h = rule.h; float two = 2 * MoraeRule.Cell; for (int j = 0; j < Z; j++) for (int i = 0; i < X; i++) { int k = j * X + i; v[k].y = h[k] < .0005f ? -.010f : h[k]; float x = h[i < X - 1 ? k + 1 : k] - h[i > 0 ? k - 1 : k], z = h[j < Z - 1 ? k + X : k] - h[j > 0 ? k - X : k], l = 1 / Mathf.Sqrt(x * x + z * z + two * two); nm[k] = new Vector3(-x * l, two * l, -z * l); }
        pile.vertices = v; pile.normals = nm; sand.Draw(rule, dt);
    }
    void Stick() { if (!twig || rule.down) return; float j = rule.Risk; var s = rule.tilt + new Vector2(Mathf.PerlinNoise(Time.time * 9, 0) - .5f, Mathf.PerlinNoise(0, Time.time * 9) - .5f) * j * j * 1.6f; twig.localPosition = new Vector3(0, .018f, 0); twig.localRotation = Quaternion.AngleAxis(s.magnitude, new Vector3(s.y, 0, -s.x)); }

    // 손날을 a에서 b로. 앞에 몰린 모래에서 알이 튀고 손가락 사이로 흘러내림
    void Rake(int sg, float dt)
    {
        if (sink < .5f || rule.down) return; float go = (hand - from).magnitude; low = MoraeRule.LowAt(top, go, tool); rule.Push(was, hand, sg, low, tool); float sp = (hand - was).magnitude / Mathf.Max(.001f, dt); if (sp > .02f) for (int i = 0; i < (tool.hands ? 3 : 1); i++) if (Random.value < sp * 2.2f) { var e = MoraeRule.Edge(hand, Random.Range(-.95f, .95f), sg, tool); var f = e + new Vector2(sg * .014f, 0); sand.Spray(new Vector3(f.x, rule.High(f) + .003f, f.y), .008f, new Vector3(sg * sp * 1.1f, .10f + sp * .4f, 0), .16f, 3); } was = hand;
    }
    protected override void Tick(float dt)
    {
        if (sand == null) return; if (phase == "" || phase == "걸어감") { Draw(dt); return; } if (phase.EndsWith("파기")) Rake(phase[0] == '0' ? -1 : 1, dt);
        for (acc += Mathf.Min(dt, .05f); acc > MoraeRule.Dt; acc -= MoraeRule.Dt) rule.Tick(); foreach (var c in rule.crumbs) { sand.Spray(On(c, .004f), .004f, Vector3.zero, .05f, 1, .0062f); if (Random.value < .6f) sand.Spray(On(c, .004f), .006f, Vector3.zero, .08f, 3); } rule.crumbs.Clear(); Draw(dt); Stick(); hush -= dt; if (rule.slid > .0016f && hush < 0) { hush = .15f; Snd("rustle", Mathf.Clamp01(rule.slid * 26) * .42f, Random.Range(.62f, .84f)); }
        if (spill > 0) { spill -= dt; if (Random.value < .7f) { int sg = phase[0] == '0' ? -1 : 1; var e = MoraeRule.Edge(hand, Random.Range(-.8f, .8f), sg, tool); sand.Spray(new Vector3(e.x, rule.High(e) + .05f * sink + .035f, e.y), .010f, Vector3.zero, .05f, 2); } }
    }
    protected override void Keep() { if (fp) return; Dot(W(new Vector3(0, .16f, 0)), .12f, .8f); if (!near) { Who(0); Who(1); } }

    // 두 손을 세워서 손날로 모래를 막음. 손끝은 가운데서 만나고 손바닥은 나를 봄
    float up_ = .05f; void Hands(float dt)
    {
        float over = rule.High(hand); up_ = Mathf.Lerp(up_, sink > .5f ? low + .030f : over + .062f, 1 - Mathf.Exp(-(sink > .5f ? 22 : 9) * dt)); float open = 1 - sink; if (!tool.hands) { if (left) left.Hide(); var a = On(hand); a.y = Mathf.Lerp(a.y + .022f, low + .004f, sink); son.Put(W(a), stage.TransformDirection(new Vector3(1, 0, .22f)), Son.Point, 4, 40, Son.Point); return; } foreach (var h in new[] { son, left }) if (h)
        {
            float s = h == son ? -1 : 1; var c = MoraeRule.Edge(hand, s * (.62f + .16f * open), -1, tool); var to = new Vector3(.050f, -.022f - .02f * open, -s * .100f).normalized; var back = new Vector3(.9f, .42f + .5f * open, s * .42f); var at = new Vector3(c.x + (h == son ? .008f : 0), up_ + .004f, c.y); h.Palm(W(at), stage.TransformDirection(to), stage.TransformDirection(back.normalized), Son.Pose.Mix(Wall_, Son.Idle, open * .45f));
        }
    }

    protected override IEnumerator Match()
    {
        turn = Random.Range(0, 2); while (score[0] < Goal && score[1] < Goal) { yield return Round(); turn = 1 - turn; }
        yield return Result(score[0] >= Goal ? 0 : 1, null, score[0] >= Goal ? new[] { "아, 욕심냈다.", "모래가 너무 말랐어." } : new[] { "욕심내면 안 된다니까.", "내가 놀이터 십 년이다." }); miss = Mathf.Clamp(miss + (score[0] >= Goal ? -.12f : .1f), .15f, .9f);
    }
    IEnumerator Round()
    {
        near = false; phase = "쌓기"; sink = 0; Eye(false); me.Go(Acting.Squat); him.Go(Acting.Squat); Side(.6f); Look(W(new Vector3(0, .1f, 0))); New(); twig.gameObject.SetActive(true); StartCoroutine(Reach(him, W(new Vector3(.02f, .20f, 0)), .25f)); Snd("press", .4f, .8f); yield return new WaitForSeconds(.5f); StartCoroutine(Let(him)); hud.Big(turn == 0 ? "나부터!" : "덕배부터!", .9f); yield return new WaitForSeconds(.8f);
        if (!met) { met = true; Say(1, "한 줌씩은 꼭 가져가야 된다."); } int w = turn; while (!rule.down) { if (w == 0) yield return Mine(); else yield return His(); w = 1 - w; } w = 1 - w; yield return Topple(w); score[1 - w]++; Count(); yield return new WaitForSeconds(.7f);
    }
    void Eyes(float sec) { Eye(true); cam.To(new Vector3(-.44f, .350f, 0), new Vector3(-.10f, .02f, 0), 55, sec, .10f); }

    IEnumerator Mine()
    {
        phase = "0파기"; Eyes(.5f); had = rule.Pile(0); mine = 0; sink = 0; hand = was = new Vector2(-.15f, 0); up_ = .2f; float need = rule.Need; tool = MoraeRule.Hands; talk.Hint("왼쪽 단추", "누르고 내 쪽으로 끌기", "휠", "손가락 하나로"); bool armed = false, told = false, dug = false; float t = 0;
        while (!rule.down)
        {
            float dt = Time.deltaTime; t += dt; if (!Held) armed = true; bool dig = armed && Held; if (!dig && sink <= 0 && Pad.Wheel != 0) { tool = tool.hands ? MoraeRule.Finger : MoraeRule.Hands; Snd("tok", .25f, 1.3f); hud.Tag(tool.hands ? "두 손" : "손가락 하나", tool.hands ? "왕창" : "살살"); StartCoroutine(After(.9f, () => hud.Tag())); } if (dig && sink <= 0) { from = was = hand; top = rule.High(hand); low = MoraeRule.LowAt(top, 0, tool); Snd("press", .35f, 1.5f); sand.Spray(On(hand, .004f), .05f, Vector3.up * .15f, .2f, 18); } if (!dig && sink > .9f) { spill = .35f; dug = true; }
            var m = Slide2(hand, Mathf.Max(.01f, rule.High(hand)), Pad.Stroke()) * (dig ? Jjon.Heavy(.45f + .35f * Mathf.Max(0, mine)) : 1); hand += Vector2.ClampMagnitude(m, (dig ? .62f : 4) * dt); hand = new Vector2(Mathf.Clamp(hand.x, -.275f, .015f), Mathf.Clamp(hand.y, -.13f, .13f)); if (dig) hand.x = Mathf.Min(hand.x, was.x + .002f);
            sink = Mathf.MoveTowards(sink, dig ? 1 : 0, dt * (dig ? 8 : 5)); Hands(dt); mine = rule.Pile(0) - had; if (rule.Risk > .7f) cam.Shake(.010f);
            if (!dig && sink <= 0 && dug) { if (mine >= need) break; if (!told) { told = true; hud.Tag("더 가져가야 됨", tool.hands ? "내 앞까지 끌어오기" : "조금만 더"); Snd("tok", .3f, .8f); } } if (mine >= need && told) { told = false; hud.Tag(); } yield return null;
        }
        hud.Tag(); talk.Hint(); last = $"나 {mine:0.0}줌, 버팀 {rule.Hold:0.00}, 기움 {rule.tilt.magnitude:0.0}"; float wait = 0; while (!rule.down && wait < 1.6f && (wait < .35f || !rule.Quiet)) { wait += Time.deltaTime; sink = Mathf.MoveTowards(sink, 0, Time.deltaTime * 5); hand.x = Mathf.MoveTowards(hand.x, -.27f, Time.deltaTime * .2f); Hands(Time.deltaTime); yield return null; }
        if (rule.down) yield break; if (mine > 2.4f) Say(1, "야, 많이도 가져가네.", "간 크다."); else if (rule.Risk > .6f) Say(1, "어어, 넘어간다.", "숨 쉬지 마."); hud.Tag(mine > 2.4f ? "왕창" : mine > 1.2f ? "두둑이" : "살짝", $"{mine:0.0}줌"); yield return new WaitForSeconds(.35f); hud.Tag();
    }
    Vector3 On(Vector2 p, float up = 0) => new Vector3(p.x, rule.High(p) + up, p.y);

    // 여러 군데를 머릿속으로 끌어 보고 고름. 따로 돌려서 화면은 안 멈춤. 솜씨가 모자라면 고르는 것도 손도 엇나감
    class Idea { public Vector2 p; public float got, risk; public MoraeRule.Tool with; public bool fell; } List<Task<List<Idea>>> think; float noise; void Think(int sg)
    {
        var jobs = new List<System.Func<Idea>>(); float need = rule.Need, left_ = rule.Left; foreach (var u in left_ < .55f ? new[] { MoraeRule.Hands, MoraeRule.Finger } : new[] { MoraeRule.Hands }) foreach (float x in u.hands ? new[] { .045f, .085f, .125f } : new[] { .035f, .070f }) foreach (float z in new[] { -.10f, -.05f, 0, .05f, .10f }) { var c = rule.Copy(); var p = new Vector2(x * sg, z); jobs.Add(() => { float g = c.Try(p, sg, .85f, u); return new Idea { with = u, p = p, got = g, risk = c.Risk, fell = c.down }; }); } think = new List<Task<List<Idea>>>(); for (int q = 0; q < 3; q++) { int first = q; think.Add(Task.Run(() => { var l = new List<Idea>(); for (int i = first; i < jobs.Count; i += 3) l.Add(jobs[i]()); return l; })); }
    }
    bool Ready => think != null && think.TrueForAll(k => k.IsCompleted);
    Vector2 Best(float skill, int sg) { var best = new Vector2(.12f * sg, .05f); float top_ = -99; foreach (var k in think) foreach (var d in k.Result) { float s = (d.fell ? -4 : (1 - d.risk) * 2.4f) + Mathf.Min(2.5f, d.got) * .22f - (d.got < rule.Need ? 1.6f : 0) + Bell() * (1 - skill) * 1.5f; if (s > top_) { top_ = s; best = d.p; tool = d.with; } } think = null; return best + new Vector2(Bell() * .5f, Bell()) * (1 - skill) * .045f; }
    IEnumerator His()
    {
        phase = "1보기"; sink = 0; Eye(true); son.Hide(); if (left) left.Hide(); near = true; had = rule.Pile(1); mine = 0; cam.To(new Vector3(-.48f, .40f, -.10f), new Vector3(.07f, .19f, 0), 56, .5f); me.Go(Acting.Squat); him.Go(Acting.Lean); him.Face(rule.Risk > .5f ? 3 : 0); int tries = 0;
        do
        {
            Think(1); float t = 0; while (!Ready || t < (tries == 0 ? .7f : .25f)) { t += Time.deltaTime; yield return null; } hand = was = Best(1 - miss * .8f, 1); if (tries > 0) hand.x = was.x = Mathf.Max(.045f, hand.x - .02f); StartCoroutine(Reach(him, Palm_(1), .28f)); him.reach2 = Palm_(-1); for (float x = 0; x < .3f; x += Time.deltaTime) { him.reachW2 = x / .3f; yield return null; }
            from = hand; top = rule.High(hand); low = MoraeRule.LowAt(top, 0, tool); phase = "1파기"; Snd("press", .3f, 1.4f); float v = 0; while (!rule.down && hand.x < .285f) { float dt = Time.deltaTime; sink = Mathf.MoveTowards(sink, 1, dt * 8); v = Mathf.MoveTowards(v, .34f, dt * 1.2f); if (sink > .9f) hand.x += v * dt; him.reachW = him.reachW2 = 1; him.reach = Palm_(1); him.reach2 = Palm_(-1); mine = rule.Pile(1) - had; if (mine > 2.0f && hand.x > .20f) break; yield return null; } spill = .3f; phase = "1보기"; sink = 0; for (float x = 0; x < .2f; x += Time.deltaTime) { him.reach += Vector3.up * .3f * Time.deltaTime; him.reach2 += Vector3.up * .3f * Time.deltaTime; yield return null; } mine = rule.Pile(1) - had;
        } while (!rule.down && mine < rule.Need && ++tries < 4);
        last = $"덕배 {mine:0.0}줌, 버팀 {rule.Hold:0.00}, 기움 {rule.tilt.magnitude:0.0}"; StartCoroutine(Let(him)); for (float x = 1; x > 0; x -= Time.deltaTime * 4) { him.reachW2 = x; yield return null; } him.reachW2 = 0; him.Go(Acting.Squat); float wait = 0; while (!rule.down && wait < 1.4f && (wait < .2f || !rule.Quiet)) { wait += Time.deltaTime; yield return null; } if (!rule.down && rule.Risk > .5f) Say(1, "후. 니 차례.", "이제 너 큰일 났다."); him.Face(0); near = false;
    }
    Vector3 Palm_(int s) { var e = MoraeRule.Edge(hand, s * .5f, 1, MoraeRule.Hands); return W(new Vector3(e.x, Mathf.Max(.02f, (sink > .5f ? low : rule.High(e)) + .028f), e.y)); }

    // 쓰러지는 순간은 느리게
    IEnumerator Topple(int w)
    {
        phase = "쓰러짐"; talk.Hint(); hud.Tag(); him.reachW2 = 0; Eye(false); near = true; cam.To(new Vector3(-.10f, .30f, -.62f), new Vector3(0, .13f, 0), 36, .12f); pace = .35f; Body(w).Face(3); Snd("whoosh", .5f, .6f); var d = rule.tilt.sqrMagnitude > .01f ? rule.tilt.normalized : Vector2.right; float a = Mathf.Clamp(rule.tilt.magnitude, 4, 20), va = 20; float lie = 90 - Mathf.Atan2(rule.High(d * .20f), .20f) * Mathf.Rad2Deg;
        while (a < lie) { float dt = Time.deltaTime; va += 520 * Mathf.Sin(Mathf.Max(8, a) * Mathf.Deg2Rad) * dt; a = Mathf.Min(lie, a + va * dt); twig.localPosition = Vector3.Lerp(new Vector3(0, .018f, 0), On(d * .02f, .004f), a / lie); twig.localRotation = Quaternion.AngleAxis(a, new Vector3(d.y, 0, -d.x)); yield return null; }
        for (int i = 0; i < 9; i++) { var p = d * (.04f + i * .033f); sand.Spray(On(p, .004f), .012f, new Vector3(d.x * .1f, .55f, d.y * .1f), .45f, 26); } Snd("tok", .8f, .7f); Snd("rustle", .5f, .8f); puffs.Dust(d * .2f, .5f, 10); cam.Shake(.35f); Rumble(.6f, .15f); pace = 1; hud.Big("쓰러졌다!", 1.1f, w == 1 ? Gold : Pale); near = false; Say(1, w == 0 ? "니가 했다! 내가 봤어!" : "아, 저절로 무너졌어!"); if (w == 1) him.Face(4); yield return new WaitForSeconds(1.2f);
    }
    protected override void Wipe() { sink = spill = 0; near = false; think = null; tool = MoraeRule.Hands; hud.Tag(); him.reachW2 = 0; if (sand != null) New(); }

    Vector2 aim_; bool set_; float seen = 9; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        if (phase != "0파기") { seen = 9; return; } if (t < seen) { set_ = false; Think(-1); } seen = t; if (!set_) { if (think == null && sink <= 0) Think(-1); if (t < .5f || !Ready || sink > 0) return; aim_ = Best(skill, -1); set_ = true; }
        var to = aim_ - hand; if (sink <= 0 && to.magnitude > .008f && set_) { mv = Px(to); return; } press = true; float v = Mathf.Lerp(.60f, .30f, skill); mv = new Vector2(0, -v * (sink > .95f ? 1 : 0) * Time.deltaTime / .0004f); if (hand.x < -.260f) { press = false; set_ = false; mv = default; if (mine < rule.Need) Think(-1); }
    }
}
