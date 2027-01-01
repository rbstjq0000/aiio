using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 지우개 따먹기. 책상에 마주 앉아 지우개를 하나씩 걸고, 꼬리를 눌러 튕겨서 상대 지우개 위에 올라타면 따먹음. 책상 밖으로 떨어져도 짐
// 칠 때는 내 눈으로 봄. 누르면 검지가 꼬리를 눌러 코가 들리고, 그대로 앞으로 탁 밀면 튀어 나감. 민 빠르기만큼 멀리 감
// 규칙이랑 물리는 JiuRule. 판(stage)은 책상 윗면 한가운데
public partial class Jiu : Duel
{
    public Material rubberMat; public Mesh[] parts; public Transform chair0, chair1; public Sprite[] marks; Sprite[] icons; public JiuRule rule; readonly Transform[] thing = new Transform[JiuRule.Kinds]; readonly List<int>[] own = { new List<int>(), new List<int>() }, won = { new List<int>(), new List<int>() }; readonly int[] kind = new int[2]; Ring ring; Vector3 c0; public const int Goal = 3;
    [HideInInspector] public float yaw, draw; [HideInInspector] public bool held; [HideInInspector] public int way, sneaks; float miss = 7f; int games; string how = ""; [HideInInspector] public string last = "";

   
    protected override string[] Hello => new[] { "야, 너 필통에 지우개 몇 개 있냐?", "야, 지우개 갖고 와 봐. 내가 다 따 줄게." }; protected override string[] Again => new[] { "너 지우개 새로 샀냐? 앉아 봐.", "야, 지우개 한 판만 더 하자." };
    protected override Acting.Pose Rest => Hak.Idle_; protected override Vector3? Via(Vector3 from) => new Vector3(-stand, 0, -.62f); protected override Vector3[] HisWay(Vector3 from) => new[] { new Vector3(stand + .02f, 0, -.55f) };
    protected override void Start() { ring = new Ring(stage, ringMat, (x, z) => .0015f, 1); base.Start(); Chaeksang.On(this); c0 = chair0.localPosition; for (int k = 0; k < JiuRule.Kinds; k++) { var o = new GameObject("지우개" + k); o.transform.SetParent(stage, false); var m = new GameObject("모양"); m.transform.SetParent(o.transform, false); m.AddComponent<MeshFilter>().sharedMesh = parts.First(p => p.name == "jk" + k); m.AddComponent<MeshRenderer>().sharedMaterial = rubberMat; thing[k] = o.transform; } Deal(); }
    void Deal() { var jeo = nam != null ? new System.Random(nam.ssi) : null; var q = Enumerable.Range(0, JiuRule.Kinds).OrderBy(_ => jeo != null ? (float)jeo.NextDouble() : Random.value).ToList(); for (int w = 0; w < 2; w++) { own[w].Clear(); won[w].Clear(); own[w].AddRange(q.Skip((nam != null && nam.geoul ? 1 - w : w) * 3).Take(3)); } Rack(true); }
    // 안 쓰는 지우개는 옆 책상에 늘어놓음
    Vector3 Spot(int w, int i, int k) => new Vector3((w == 0 ? -1 : 1) * (.035f + i / 2 * .056f), JiuRule.Size[k].y / 2 + .001f, .400f + (i % 2) * .080f); static readonly Quaternion Lie = Quaternion.Euler(0, 90, 0);
    void Rack(bool now) { for (int w = 0; w < 2; w++) for (int i = 0; i < own[w].Count; i++) { int k = own[w][i]; if (now) { thing[k].localPosition = Spot(w, i, k); thing[k].localRotation = Lie; } else if (!(rule != null && phase != "점수" && rule.put[w] != null && kind[w] == k)) StartCoroutine(Fly(thing[k], Spot(w, i, k), Lie, .3f, .05f)); } }
    IEnumerator Fly(Transform t, Vector3 b, Quaternion r, float sec, float high) { var a = t.localPosition; var q = t.localRotation; for (float x = 0; x < sec; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / sec); t.localPosition = Vector3.Lerp(a, b, u) + Vector3.up * high * 4 * u * (1 - u); t.localRotation = Quaternion.Slerp(q, r, u); yield return null; } t.localPosition = b; t.localRotation = r; }

    static readonly Acting.Pose Lap = Hak.Sit(9, .55f, .13f), Bow = Hak.Sit(6, .55f, .13f);      // 손은 무릎에. 책상 위 지우개를 안 가리게
    bool near;
    protected override void Keep()
    {
        if (fp) return; if (phase == "고르기") { foreach (int k in own[0]) Dot(thing[k].position, .05f, .80f); return; }
        if (near) { for (int w = 0; w < 2; w++) if (thing[kind[w]].localPosition.y > -.1f) Dot(thing[kind[w]].position, .05f, .72f); return; }
        if (phase.EndsWith("겨누기")) { for (int w = 0; w < 2; w++) Dot(W(rule.put[w].p), .07f, .62f); return; } Who(0); Who(1); for (int i = 0; i < 4; i++) Add(W(new Vector3((i % 2 * 2 - 1) * .18f, 0, (i / 2 * 2 - 1) * .20f)), .70f);
    }

    protected override IEnumerator Play()
    {
        phase = "앉기"; var w0 = foot[0]; cam.To(new Vector3(.02f, .62f, -1.55f), new Vector3(0, .20f, 0), 40, .9f); Snd("scrape", .5f, .6f); me.Go(Hak.Idle_, 2.4f, .85f); for (float x = 0; x < .55f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .55f); foot[0] = Vector3.Lerp(w0, new Vector3(-stand, w0.y, 0), u); chair0.localPosition = c0 + Vector3.left * .16f * Mathf.Sin(u * Mathf.PI); yield return null; } foot[0] = new Vector3(-stand, w0.y, 0); chair0.localPosition = c0; Snd("press", .4f); if (hud.icons != marks) { icons = hud.icons; hud.icons = marks; }
        while (true)
        {
            Deal(); Count(); int first = nam != null ? nam.sun : Random.Range(0, 2); me.Face(0); him.Face(0); met = true;
            while (won[0].Count < Goal && won[1].Count < Goal) { yield return Round(first); first = 1 - lastWin; }
            yield return Finish(won[0].Count >= Goal ? 0 : 1); if (story) { winner = won[0].Count >= Goal ? 0 : 1; yield break; } phase = "끝"; talk.Hint("E", "한 판 더", "Esc", "그만"); while (!Pad.Use) yield return null; talk.Hint();
        }
    }
    int lastWin; public int Won(int w) => won[w].Count; void Count() { for (int s = 0; s < 2; s++) { int w = s; hud.Set(s, Goal, 0, i => new Color(1, 1, 1, i < won[w].Count ? 1 : .24f), 78, i => i < won[w].Count ? won[w][i] : 1); } }

    IEnumerator Round(int first)
    {
        // 낼 지우개 고르기
        phase = "고르기"; near = false; me.Go(Lap); him.Go(Lap); me.Face(0); him.Face(0); Eye(true); cam.To(new Vector3(-.42f, .33f, 0), new Vector3(-.02f, .0f, 0), 48, games == 0 && won[0].Count + won[1].Count == 0 ? .8f : 0, .10f); yield return new WaitForSeconds(.35f); bool cheot = won[0].Count + won[1].Count == 0; if (cheot) Malhae(Random.value < .25f ? 0 : 1, "꺼냄"); talk.Hint("마우스", "지우개 고르기", "왼쪽 단추", "이걸로"); var mine = own[0]; var tip = new Vector3(-.12f, .06f, -.10f);
        yield return Pick(mine.Count, Mathf.Min(1, mine.Count - 1), .12f, (at, dt) => { for (int i = 0; i < mine.Count; i++) { var t = thing[mine[i]]; t.localPosition = Vector3.Lerp(t.localPosition, new Vector3(-.12f, JiuRule.Size[mine[i]].y / 2 + .001f, ((mine.Count - 1) / 2f - i) * .088f) + Vector3.up * (i == at ? .035f : 0), 1 - Mathf.Exp(-14 * dt)); t.localRotation = Quaternion.Slerp(t.localRotation, i == at ? Quaternion.Euler(0, 90 + 16 * Mathf.Sin(Time.time * 2.2f), 0) * Quaternion.Euler(0, 0, 0) : Lie, 1 - Mathf.Exp(-10 * dt)); } var p = thing[mine[at]].localPosition; tip = Vector3.Lerp(tip, p + new Vector3(-.004f, JiuRule.Size[mine[at]].y / 2 + .010f, 0), 1 - Mathf.Exp(-13 * dt)); son.bend = 4; son.Put(W(tip), Wd(new Vector2(1, .25f)), Son.Point, -20, 14, Son.Point); me.See(W(p)); him.See(W(p)); cam.Focus(p); }, at => hud.Tag(JiuRule.Names[mine[at]]));
        kind[0] = mine[picked]; for (int i = 0; i < mine.Count; i++) if (i != picked) StartCoroutine(Fly(thing[mine[i]], Spot(0, i, mine[i]), Lie, .35f, .06f)); hud.Tag(); talk.Hint(); if (nam != null) yield return NamNoki(kind[0]); else kind[1] = own[1][Random.Range(0, own[1].Count)]; talk.Hint(); rule?.Dispose(); rule = JiuRule.Make((uint)Random.Range(1, int.MaxValue)); rule.Lay(kind[0], kind[1]); if (nam != null) yield return NamJari(); rule.turn = first; phase = "내기"; cam.To(new Vector3(-.50f, .38f, 0), new Vector3(.12f, .10f, 0), 50, .5f, .10f);
        for (int w = 0; w < 2; w++) { var b = Body(w); var t = thing[kind[w]]; var p = rule.put[w]; StartCoroutine(Fly(t, p.p, p.q, .34f, .09f)); for (float x = 0; x < .34f; x += Time.deltaTime) { b.grip++; b.reachW = Mathf.MoveTowards(b.reachW, 1, Time.deltaTime * 6); if (w == 0) son.Put(t.position + stage.TransformDirection(new Vector3(-.006f, JiuRule.Size[kind[0]].y / 2 + .002f, 0)), Wd(new Vector2(1, .2f)), Son.Press, -20, 20, Son.Press); b.reach = t.position + Vector3.up * .05f; b.See(t.position); yield return null; } Snd("press", .6f, 1.2f); Snd("tok", .4f, .9f); cam.Shake(.12f); StartCoroutine(Let(b)); if (w == 0) StartCoroutine(Pull(L(son.Tip), new Vector2(1, .2f), Son.Press)); }
        if (nam == null) if (Random.value > .6f || !Malhae(1, "내기" + kind[1], true)) Malhae(1, cheot ? first == 0 ? "너먼저" : "나먼저" : first == 0 ? "잃고너" : "잃고나", true); yield return new WaitForSeconds(1.2f);
        int win = -1; for (int n = 0; win < 0 && n < 40; n++) { won_ = -1; yield return Turn(rule.turn); win = won_; } if (win < 0) win = nam != null ? nam.sun : Random.Range(0, 2); yield return Take(win);
    }
    int won_;

    // ── 치는 차례 ── 0은 꼬리를 눌러 튕기기, 1은 손톱으로 밀어 치기
    static readonly string[] Ways = { "눌러 튕기기", "밀어 치기" };
    void Bare() => ring.Hide();
    void Thumb(Acting b, int w, Vector2 d, float press, float dt) { var p = rule.put[w]; var tail = p.p + new Vector3(-d.x, 0, -d.y) * JiuRule.Size[kind[w]].x * .42f; var to = W(tail + (way == 0 ? Vector3.up * (JiuRule.Size[kind[w]].y / 2 + .005f - .004f * press) : new Vector3(-d.x, 0, -d.y) * (JiuRule.Size[kind[w]].x * .08f + .010f + .012f * press))); Momjit.Poke(b); b.grip++; b.reach = Vector3.Lerp(b.reachW < .05f ? b.Palm : b.reach, to, 1 - Mathf.Exp(-14 * dt)); b.reachW = Mathf.MoveTowards(b.reachW, 1, dt * 5); }
    Vector2 F(Vector3 v) => new Vector2(v.x, v.z);
    IEnumerator Turn(int w) => w == 0 ? Mine() : nam != null ? NamJeo() : His();
    JiuRule.Play_ onda;      // 저쪽이 보내 준 결과
    void Low(Vector2 at, Vector2 d, float lean) => cam.Move(new Vector3(at.x, 0, at.y) - Flat(d) * Mathf.Lerp(.250f, .185f, lean) + Vector3.up * Mathf.Lerp(.215f, .115f, lean), new Vector3(at.x, 0, at.y) + Flat(d) * Mathf.Lerp(.050f, .075f, lean));
    // 검지가 꼬리를 누르거나(0), 엄지에 건 손톱이 뒤에 붙음(1). go는 튕겨 나가는 정도
    void Hand(Vector2 at, Vector2 d, Vector2 span, float press, float go, Vector3 more)
    {
        var a = new Vector3(at.x, 0, at.y); if (way == 0) { son.bend = 10; son.Put(W(a - Flat(d) * (span.x - .007f + .030f * go) + Vector3.up * (Mathf.Lerp(span.y, .004f, go) - .003f * press + .002f) + more), Wd(d), Son.Press, -24, 26 + 8 * press, Son.Press); }
        else { son.bend = 22; son.Put(W(a - Flat(d) * (span.x + .003f + .020f * press * (1 - go) - .012f * go) + Vector3.up * .010f + more), Wd(d), Son.Pose.Mix(Son.Pose.Mix(Son.Hook, Son.Full, press), Son.Shot, go), -44, 10); }
    }
    IEnumerator Pull(Vector3 at, Vector2 d, Son.Pose p) { for (float t = 0; t < .3f; t += Real.Dt) { if (!fp) yield break; float u = Mathf.SmoothStep(0, 1, t / .3f); son.Put(W(at - Flat(d) * .16f * u + Vector3.up * .03f * u), Wd(d), p, -20, 20, p); yield return null; } son.Hide(); }
    IEnumerator Mine()
    {
        phase = "0겨누기"; near = false; Eye(true); var from = F(rule.put[0].p); var foe = F(rule.put[1].p); me.Face(5); him.Face(0); him.Go(Lap); me.Go(Lap); held = false; draw = 0; float t = 0, awayT = Random.Range(2.4f, 4.5f), lean = .35f, hand = 0, wob = 0; bool armed = false, away = false; int shown = -1; var fl = new Flick(); var line = foe - from; yaw = Mathf.Atan2(line.y, line.x) * Mathf.Rad2Deg + (Random.value < .5f ? -1 : 1) * Random.Range(4f, 9f); var p0 = rule.put[0]; Low(from, Dir(yaw), lean); cam.To(Vector3.up, Vector3.zero, 48, .45f, .05f); Low(from, Dir(yaw), lean); talk.Hint("마우스", "겨누기", "왼쪽 단추", "누른 채 톡 밀기", "휠", "치는 법");
        while (true)
        {
            float dt = Time.deltaTime; t += dt; hand = Mathf.MoveTowards(hand, 1, dt * 3.5f); if (!Held) armed = true;
            if (!held)
            {
                var mv = Pad.Aim(dt); yaw -= mv.x * Mathf.Lerp(32, 100, Mathf.SmoothStep(0, 1, Mathf.Abs(mv.x) / Mathf.Max(dt, .001f) / .55f)); lean = Mathf.Clamp01(lean + mv.y * 2); if (Pad.Wheel != 0) { way = 1 - way; hand = .3f; Snd("fold", .3f, 1.3f); } if (shown != way) { shown = way; hud.Tag(Ways[way]); }
                if (armed && t > .25f && Click) { held = true; draw = 0; fl.Begin(); Snd("press", .35f, 1.3f); hud.Tag(); }
            }
            else { int q = fl.Step(Held, dt); draw = fl.draw; yaw -= fl.aim * 32; if (q > 0) break; if (q < 0) { held = armed = false; draw = 0; shown = -1; } }
            wob = held ? fl.Wobble() : Mathf.MoveTowards(wob, 0, dt * 8); var d = Dir(yaw + wob); var sp = rule.Span(0, d); Low(from, Dir(yaw + wob * .35f), lean); cam.Focus(new Vector3(from.x, 0, from.y) + Flat(d) * .05f); cam.Near(draw * .35f); Tilt(p0, d, sp, way == 0 ? draw * fl.Release : 0); Hand(from, d, sp, draw * fl.Release, 0, (held ? fl.Shake() : Vector3.zero) + new Vector3(-.02f, .05f, -.05f) * (1 - Mathf.SmoothStep(0, 1, hand)));
            if (games == 0 && held && draw > .06f) { var at = from + d * JiuRule.Reach(kind[0], way, draw); ring.Set(at, .018f, new Color(1, 1, 1, .75f)); } else ring.Hide();      // 첫 판에만 어디쯤 떨어질지 보여 줌
            // 덕배가 딴 데 볼 때 몰래 무릎으로 책상 치기
            if (nam != null) { nam.Son(d, draw, way, dt); Thumb(me, 0, d, draw, dt); float na = Jehan - t; if (na < 6) hud.Tag(na > 0 ? $"{Mathf.CeilToInt(na)}" : ""); if (na < 0) { draw = .45f; break; } } else awayT -= dt; if (awayT < 0) { away = !away; awayT = away ? Random.Range(1.8f, 2.6f) : Random.Range(3.5f, 6); if (away) { him.See(W(new Vector3(.9f, .5f, 1.8f))); Malhae(1, "딴데봄"); } }
            if (!away) him.See(W(new Vector3(from.x, .02f, from.y))); if (!held && away) talk.Mark(W(new Vector3(foe.x, .06f, foe.y)), "R", "무릎으로 책상 치기"); if (Pad.Sneak && !held && t > .3f) { Bare(); hud.Tag(); talk.Hint(); if (nam != null) yield return NamKnee(); else yield return Knee(!away); yield break; } yield return null;
        }
        cam.Near(0); Bare(); talk.Hint(); held = false; draw = 0; float pw = nam != null && t > Jehan ? .45f : fl.Power(.80f); hud.Tag(); how = $"빠르기 {fl.fast:0.00} 쏠림 {fl.off:0.0}도 떨림 {wob:0.0}도 "; yield return Shoot(0, Dir(yaw + wob - fl.off), JiuRule.Reach(kind[0], way, pw), way);
    }
    // 꼬리를 누르면 코가 들림
    void Tilt(JiuRule.Put p, Vector2 d, Vector2 sp, float k) { var f = Flat(d); var tail = new Vector3(p.p.x, 0, p.p.z) - f * (sp.x - .006f); var q = Quaternion.AngleAxis(-15 * k, Vector3.Cross(Vector3.up, f)); var t = thing[p.kind]; t.localPosition = tail + q * (p.p - tail) - Vector3.up * .001f * k; t.localRotation = q * p.q; }
    IEnumerator His()
    {
        phase = "1겨누기"; near = false; Eye(true); him.Face(5); me.Face(0); him.Go(Bow); me.Go(Lap); var from = F(rule.put[1].p); var foe = F(rule.put[0].p); cam.To(new Vector3(-.47f, .36f, 0), new Vector3(.10f, .06f, 0), 50, .5f, .10f); float Bell() => (Random.value + Random.value + Random.value - 1.5f) / .87f; JiuRule.Shot plan = default; plan.score = -9; for (int i = 0; i < 12; i++) { var s = rule.Idea(1, i); if (s.score > plan.score) plan = s; if (i % 2 == 1) yield return null; }
        way = plan.way; Vector2 d = Dir(Mathf.Atan2(plan.dir.y, plan.dir.x) * Mathf.Rad2Deg + Bell() * miss); float dist = plan.dist + Bell() * miss * .005f, think = Random.Range(.7f, 1.1f), full = JiuRule.Need(kind[1], way, dist); var p0 = rule.put[1]; var sp = rule.Span(1, d); me.See(W(new Vector3(from.x, .02f, from.y))); him.See(W(new Vector3(foe.x, 0, foe.y)));
        for (float t = 0; t < think + .55f; t += Time.deltaTime) { float p = Mathf.SmoothStep(0, 1, (t - think) / .5f) * full; Thumb(him, 1, d, p, Time.deltaTime); if (way == 0) Tilt(p0, d, sp, p); him.Face(p > 0 ? 6 : 5); cam.Near(p * .4f); cam.Focus(new Vector3(from.x, .03f, from.y)); yield return null; } cam.Near(0); how = ""; yield return Shoot(1, d, dist, way);
    }

    IEnumerator Shoot(int w, Vector2 d, float far, int style)
    {
        phase = w + "치기"; var b = Body(w); var o = Body(1 - w); if (style < 2) { var h = b.reach; for (float x = 0; x < .05f; x += Real.Dt) { b.reach = h + Vector3.down * .022f * (x / .05f) + stage.TransformDirection(new Vector3(-d.x, 0, -d.y)) * (style == 0 ? .012f : -.02f) * (x / .05f); yield return null; } Snd(style == 0 ? "flick" : "slap", .7f, style == 0 ? 1.0f : 1.4f); Snd("press", .5f, 1.4f); b.Kick(3, 22); b.Go(Lap, 5); if (w == 0) StartCoroutine(Snap(d)); StartCoroutine(After(.04f, () => StartCoroutine(Let(b, .14f)))); }
        var a = rule.put[w].p; var e = rule.put[1 - w].p; var r = onda; onda = null; if (r == null) { r = rule.Play(w, d, far, style, rule.Next()); if (nam != null) NamSsem(r, d, far, style); } int win = r.Winner(w); near = true; float t = 0; int k = 0; bool slow = false, close = new Vector2(a.x - e.x, a.z - e.z).magnitude < .085f; pace = 1; var mid = (a + e) / 2; var dir = Flat(d); Eye(true); if (w == 0) cam.To(new Vector3(a.x, 0, a.z) - dir * .20f + Vector3.up * .21f, new Vector3(mid.x, .01f, mid.z), 50, .30f, .05f); else cam.To(new Vector3(-.46f, .33f, 0), new Vector3(-.02f, .02f, 0), 50, .3f, .10f); var gone = new bool[2];
        while (t < r.Sec - JiuRule.Dt)
        {
            float f = t / JiuRule.Dt; int i = Mathf.Min((int)f, r.p[0].Count - 2); float u = Mathf.Clamp01(f - i); for (int s = 0; s < 2; s++) { var q = thing[kind[s]]; q.localPosition = Vector3.Lerp(r.p[s][i], r.p[s][i + 1], u); q.localRotation = Quaternion.Slerp(r.q[s][i], r.q[s][i + 1], u); if (!gone[s] && q.localPosition.y < -.03f) { gone[s] = true; pace = .30f; Snd("gust", .4f, 1.5f); } }
            var ps = thing[kind[w]].localPosition; var po = thing[kind[1 - w]].localPosition; float gap = new Vector2(ps.x - po.x, ps.z - po.z).magnitude; if (!close && style == 0 && gap < .055f && ps.y > .014f) { close = true; pace = .20f; cam.Focus(po); var back = w == 0 ? dir : -dir; cam.To(new Vector3(po.x, 0, po.z) - (back + Vector3.Cross(back, Vector3.up) * .8f).normalized * .15f + Vector3.up * .155f, new Vector3(po.x, .014f, po.z), 48, .20f, .05f); } else if (!close) cam.Focus(ps); b.See(W(ps)); o.See(W(ps));
            for (; k < r.knocks.Count && r.knocks[k].t <= t; k++) { var n = r.knocks[k]; bool floor = r.p[n.who][Mathf.Min((int)(n.t / JiuRule.Dt), r.p[n.who].Count - 1)].y < -.3f; Snd(n.each ? "press" : floor ? "tok" : "tok", (n.each ? .55f : .35f) * (.4f + n.k), n.each ? .85f : 1.25f); if (n.each) Snd("boing", .10f * n.k, 1.8f); if (n.k > .25f && !floor) { var at = thing[kind[n.who]].localPosition; puffs.Dust(new Vector2(at.x, at.z), .06f, 2); cam.Shake(.10f + .25f * n.k); if (n.each && !slow) { slow = true; cam.Punch(1.0f); Rumble(.7f, .07f); } } }
            t += Time.deltaTime; pace = Mathf.MoveTowards(pace, slow ? 1.7f : 1, Real.Dt * (slow ? 1.5f : close ? .55f : 1.2f)); yield return null;
        }
        for (int s = 0; s < 2; s++) { thing[kind[s]].localPosition = rule.put[s].p; thing[kind[s]].localRotation = rule.put[s].q; } pace = 1; rule.shots++; rule.turn = 1 - w; last = $"{(w == 0 ? "나" : "덕배")} {(style == 2 ? "무릎" : Ways[style])} {far * 100:0}cm {(w == 0 && style < 2 ? how : "")}: {(win < 0 ? r.lean >= 0 ? "걸침" : "안 끝남" : r.top >= 0 ? "올라탐" : "떨어짐")} -> {win}"; won_ = win; phase = win >= 0 ? "끝장" : r.lean >= 0 ? "걸침" : "안 끝남";
        if (win >= 0) { if (r.top >= 0) { Snd("ttakbig", .6f, 1.2f); cam.Punch(1.4f); yield return new WaitForSeconds(.75f); } near = false; yield break; }
        near = false; cam.To(new Vector3(-.50f, .38f, 0), new Vector3(.12f, .12f, 0), 50, .4f, .10f); if (r.lean >= 0) { b.Face(4); Malhae(1, w == 0 ? "걸침" : "걸침내것", true); yield return new WaitForSeconds(.9f); rule.Back(w); if (nam != null) yield return NamDasi(w); var bk = rule.put[w]; StartCoroutine(Fly(thing[kind[w]], bk.p, bk.q, .30f, .06f)); if (w == 0) StartCoroutine(Carry(thing[kind[0]], .30f, Vector3.up * .010f, new Vector2(1, .2f), Son.Press)); else { StartCoroutine(Reach(b, W(bk.p + Vector3.up * .05f), .3f)); } yield return new WaitForSeconds(.32f); Snd("press", .5f, 1.2f); if (w == 1) StartCoroutine(Let(b)); yield return new WaitForSeconds(.2f); } else { if (Random.value < .5f) { bool na = w == 0 && Random.value < .3f; Malhae(na ? 0 : 1, na || w == 1 ? "아까움" : "빗나감"); } yield return new WaitForSeconds(.6f); }
    }

    IEnumerator Snap(Vector2 d) { var from = F(rule.put[0].p); var sp = rule.Span(0, d); int y = way; for (float t = 0; t < .42f; t += Real.Dt) { if (!fp || y != way) break; float u = Mathf.Clamp01(t / .035f), o = Mathf.SmoothStep(0, 1, (t - .14f) / .28f); Hand(from, d, sp, 1 - u, u, -Flat(d) * (.18f * o) + Vector3.up * .02f * o); yield return null; } son.Hide(); }

    // 몰래 무릎으로 책상 밑을 침. 안 들키면 상대 지우개가 튀어 나감
    IEnumerator Knee(bool seen)
    {
        sneaks++; phase = "무릎"; son.Hide(); StartCoroutine(Let(me)); me.Face(6); me.Go(Hak.Back_, 4, .7f); yield return new WaitForSeconds(.22f); Snd("desk", .7f, .8f); me.Kick(1, 1.6f); cam.Shake(.6f); if (!seen) { yield return Shoot(0, Vector2.right, .1f, 2); him.See(W(Vector3.zero)); if (won_ < 0) { me.Face(0); if (Random.value < .5f) { him.Face(5); Malhae(1, "모름", true); yield return new WaitForSeconds(1); } } yield break; }
        phase = "걸림"; Eye(false); hud.Big("반칙", 1.1f, Gold); him.Go(Hak.Accuse, 4, .6f); him.Face(6); him.See(me.Head.position); me.Face(3); me.Go(Lap, 4, .3f); cam.To(new Vector3(0, .50f, -1.45f), new Vector3(0, .26f, 0), 38, 0); yield return new WaitForSeconds(.4f); Malhae(1, "걸림", true); yield return new WaitForSeconds(1.8f); me.Face(4); Malhae(0, "걸림", true); yield return new WaitForSeconds(1.2f); Malhae(1, "벌", true); yield return new WaitForSeconds(.7f); him.Face(0); me.Face(0); last = "무릎 쓰다 걸림"; yield return Turn(1); if (won_ < 0) rule.turn = 1;
    }

    // 이긴 사람이 상대 지우개를 가져감
    IEnumerator Take(int w)
    {
        phase = "점수"; lastWin = w; var b = Body(w); var o = Body(1 - w); int k = kind[1 - w]; own[1 - w].Remove(k); own[w].Add(k); won[w].Add(k); Count(); Eye(false); cam.To(new Vector3(.02f, .54f, -1.36f), new Vector3(0, .20f, 0), 40, 0); Snd(w == 0 ? "win" : "lose", .5f); b.Go(Hak.Yay, 3, .6f); b.Face(2); o.Go(Hak.Droop); o.Face(won[w].Count > 1 ? 3 : 4); bool han = won[w].Count < Goal && Random.value < .6f && Malhae(w, "땀"); yield return new WaitForSeconds(1.0f);
        b.Go(Hak.Eager); if (thing[k].localPosition.y < -.1f) { o.Go(Hak.Sit(34, .5f, .3f)); yield return new WaitForSeconds(.4f); thing[k].localPosition = new Vector3((w == 0 ? 1 : -1) * .16f, .05f, 0); o.Go(Hak.Idle_); } yield return Reach(b, thing[k].position + Vector3.up * .04f, .22f); int at = own[w].Count - 1; StartCoroutine(Fly(thing[k], Spot(w, at, k), Lie, .4f, .10f)); for (float x = 0; x < .3f; x += Time.deltaTime) { b.reach = thing[k].position + Vector3.up * .04f; yield return null; } StartCoroutine(Let(b)); if (thing[kind[w]].localPosition.y < -.1f) thing[kind[w]].localPosition = new Vector3(0, .05f, .1f); Rack(false); Snd("tok", .4f); if (won[w].Count < Goal && (!han || Random.value < .3f)) Malhae(1 - w, "뺏김"); yield return new WaitForSeconds(.8f); b.Go(Hak.Idle_); o.Go(Hak.Idle_); b.Face(0); o.Face(0); yield return new WaitForSeconds(.2f);
    }

    IEnumerator Finish(int w)
    {
        phase = "끝남"; games++; miss = Mathf.Clamp(miss + (w == 0 ? -1f : .7f), 2.2f, 9f); near = false; cam.To(new Vector3(.02f, .56f, -1.50f), new Vector3(0, .24f, 0), 39, .6f); var b = Body(w); var o = Body(1 - w); hud.Big(w == 0 ? "이겼다!" : "졌다", 2, w == 0 ? Gold : Pale); Snd(w == 0 ? "win" : "lose", .8f); b.Go(Hak.Yay, 3, .5f); b.Face(2); o.Go(Hak.Droop); o.Face(4); b.See(o.Head.position); o.See(b.Head.position); StartCoroutine(Kkeutmal(w, null, .6f)); for (int i = 0; i < 3; i++) { puffs.Bits(new Vector2(Random.Range(-.2f, .2f), 0), 12); yield return new WaitForSeconds(.45f); }
        yield return new WaitForSeconds(2.0f);
    }
    protected override void Clean() { if (icons != null) { hud.icons = icons; icons = null; } rule?.Dispose(); rule = null; Bare(); near = held = false; me.shake = him.shake = 0; chair0.localPosition = c0; Deal(); }
    void OnDestroy() => rule?.Dispose();
}
