using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 끈끈이 손으로 책상 위 물건 낚기. 교실 책상에 마주 앉아 한 번씩 던져서 다섯 개 먼저
// 누른 채 뒤로 당겼다 앞으로 휙 던지고, 붙으면 살살 당겨 옴. 확 당기면 떨어짐. 던질수록 먼지가 묻어서 덜 붙음(R로 침 바르기)
public class Kkeun : Noli
{
    public Material[] gelMat; public Transform chair0, chair1; Vector3 c0; [HideInInspector] public KkeunRule rule; const int Things = 9;
    class Gel { public Mesh m; public Vector3[] v, n, ov, on; public Transform t; public MeshRenderer r; public Cord cord; public float dir; } readonly Gel[] gel = new Gel[2]; class See_ { public KkeunRule.Item i; public Transform t; public Quaternion rel; public bool was; public int got = -1; public Vector3 to; } readonly List<See_> see = new List<See_>(); readonly Transform[][] pool = new Transform[KkeunRule.Kinds][]; static readonly string[] Kind = { "coin", "candy", "note", "ring", "dice" }, Name_ = { "동전", "사탕", "쪽지", "반지", "주사위" };
    readonly float[] clean = { 1, 1 }; int who; Vector3 g; [HideInInspector] public string now = ""; float miss = .5f, squash, fat; MaterialPropertyBlock mb; readonly Vector3[] show = new Vector3[KkeunRule.Rope + 1];
    protected override string[] Hello => new[] { "끈끈이 손 새로 샀다. 낚시 한판?" }; protected override string[] Again => new[] { "내 거 아직 끈적하다. 와.", "너 거 먼지 다 붙었지?" }; protected override Acting.Pose Rest => Hak.Idle_; protected override int Goal => 5; protected override float Big => .92f;
    protected override Vector3? Via(Vector3 from) => new Vector3(-stand, 0, -.62f); protected override Vector3[] HisWay(Vector3 from) => new[] { new Vector3(stand + .02f, 0, -.55f) };
    float Sg => who == 0 ? 1 : -1; Vector3 S(Vector3 p) => new Vector3(p.x * Sg, p.y, p.z * Sg);

    protected override void Set()
    {
        mb = new MaterialPropertyBlock(); c0 = chair0 ? chair0.localPosition : Vector3.zero;
        for (int w = 0; w < 2; w++) { var a = Shape("kk" + w); var k = new Gel { ov = a.vertices, on = a.normals, m = Instantiate(a) }; k.v = new Vector3[k.ov.Length]; k.n = new Vector3[k.ov.Length]; k.m.MarkDynamic(); k.m.bounds = new Bounds(Vector3.zero, Vector3.one * 8); k.t = Put("끈끈이" + w, k.m, partMat, Vector3.zero); k.r = k.t.GetComponent<MeshRenderer>(); k.dir = a.bounds.max.z > -a.bounds.min.z ? 1 : -1; k.cord = new Cord(stage, gelMat[w], KkeunRule.Rope + 1); k.t.gameObject.SetActive(false); gel[w] = k; }
        for (int k = 0; k < Kind.Length; k++) { pool[k] = new Transform[3]; for (int i = 0; i < 3; i++) { pool[k][i] = Part(Kind[k], Vector3.zero); pool[k][i].gameObject.SetActive(false); } }
    }
    protected override void Side(float sec) => cam.To(new Vector3(-.05f, .62f, 1.6f), new Vector3(0, .24f, 0), 42, sec);      // 창가 벽 반대쪽에서
    protected override void Keep() { if (fp) return; Who(0); Who(1); }

    // ── 그리기 ── 네 점을 따라 손을 휘고 늘림
    void Paint()
    {
        if (rule == null) return; var e = gel[who]; var p = new Vector3[4]; for (int i = 0; i < 4; i++) p[i] = S(rule.p[KkeunRule.Rope + i]); var t = new Vector3[4]; var n = new Vector3[4]; var back = new Vector3(-Sg, 0, 0);
        for (int i = 0; i < 4; i++) { t[i] = (p[Mathf.Min(3, i + 1)] - p[Mathf.Max(0, i - 1)]).normalized; var u = Vector3.up + back * .35f; n[i] = (u - t[i] * Vector3.Dot(u, t[i])).normalized; }
        fat = Mathf.Lerp(fat, squash, 1 - Mathf.Exp(-30 * Time.deltaTime)); squash = Mathf.MoveTowards(squash, rule.Stuck ? .30f : 0, Time.deltaTime * 4); float hy = 1 - fat * .55f, wx = 1 + fat * .22f; const float inv = 1 / KkeunRule.Palm;
        for (int j = 0; j < e.ov.Length; j++)
        {
            var o = e.ov[j]; float s = o.z * e.dir * inv; int i = Mathf.Clamp((int)Mathf.Floor(s), 0, 2); float u = s - i, c = Mathf.Clamp01(u); var tt = Vector3.LerpUnclamped(t[i], t[i + 1], c); var nn = Vector3.LerpUnclamped(n[i], n[i + 1], c); var ss = Vector3.Cross(nn, tt); var q = p[i] + (p[i + 1] - p[i]) * u; float x = o.x * e.dir;
            e.v[j] = q + ss * (x * wx) + nn * (o.y * hy - .0032f); var r = e.on[j]; e.n[j] = ss * (r.x * e.dir) + nn * r.y + tt * (r.z * e.dir);
        }
        e.m.vertices = e.v; e.m.normals = e.n; e.t.gameObject.SetActive(true); for (int i = 0; i <= KkeunRule.Rope; i++) show[i] = S(rule.p[i]); float L = 0; for (int i = 1; i < KkeunRule.Rope; i++) L += (rule.p[i] - rule.p[i - 1]).magnitude; float thin = .0024f * Mathf.Clamp(1 / Mathf.Sqrt(Mathf.Max(.3f, L / (KkeunRule.Seg * (KkeunRule.Rope - 1)))), .42f, 1.2f); e.cord.Draw(show, i => i >= KkeunRule.Rope - 1 ? thin + .0012f * (i - KkeunRule.Rope + 2) : i == 0 ? thin * 1.7f : thin);
        float d = 1 - clean[who]; mb.SetColor("_BaseColor", Color.Lerp(Color.white, new Color(.62f, .58f, .52f), d * 1.3f)); e.r.SetPropertyBlock(mb);
        foreach (var k in see)
        {
            var i = k.i; if (k.got >= 0) { k.t.localPosition = Vector3.Lerp(k.t.localPosition, k.to, 1 - Mathf.Exp(-12 * Time.deltaTime)); k.t.localRotation = Quaternion.Slerp(k.t.localRotation, Quaternion.Euler(0, i.yaw, 0), 1 - Mathf.Exp(-12 * Time.deltaTime)); continue; }
            k.t.localPosition = S(i.p); if (i.state == 1) { int a = Mathf.Clamp(rule.Mid - KkeunRule.Rope, 0, 3); var f = Quaternion.LookRotation(t[a], n[a]); if (!k.was) { k.was = true; k.rel = Quaternion.Inverse(f) * k.t.localRotation; } k.t.localRotation = f * k.rel; } else { k.was = false; if (i.state == 2) k.t.localRotation = Quaternion.Slerp(k.t.localRotation, Quaternion.Euler(0, k.t.localEulerAngles.y, 0), 1 - Mathf.Exp(-14 * Time.deltaTime)); }
        }
    }
    void Off(int w) { gel[w].t.gameObject.SetActive(false); gel[w].cord.Hide(); }

    // ── 손 ──
    Vector2 move; bool grip, gripWas; float seenT; readonly Queue<(float t, Vector2 d)> trail = new Queue<(float, Vector2)>(); float toss = -1, tossT, side; Vector2 tossSum;
    void Read(float dt)
    {
        gripWas = grip; Vector2 a; if (who == 0) { a = Pad.Stroke(); grip = Held; } else { var mv = Vector2.zero; bool pr = false; float wh = 0; seenT += dt; Brain(1 - miss, seenT, ref mv, ref pr, ref wh); a = mv * .0004f * (dt * 60); grip = pr; }
        move = Turned(a); trail.Enqueue((Time.time, move)); while (trail.Count > 0 && Time.time - trail.Peek().t > .06f) trail.Dequeue(); toss = -1; if (tossT > 0) { tossSum += new Vector2(Mathf.Max(0, move.x), move.y); tossT -= dt; if (tossT <= 0) { toss = Mathf.InverseLerp(.18f, 1.25f, tossSum.x / .085f); side = Mathf.Clamp(tossSum.y / Mathf.Max(.001f, tossSum.x) * .7f, -.5f, .5f); } }
    }
    void Flicked() { if (tossT > 0) return; var s = Vector2.zero; foreach (var q in trail) s += q.d; if (s.x > .011f) { tossSum = s; tossT = .035f; } }
    float acc_; void Run(float dt)
    {
        acc_ += Mathf.Min(dt, .05f); int drops = rule.drops, pops = rule.pops; bool had = rule.held != null; rule.hit = 0; var a = g0; int n = (int)(acc_ / KkeunRule.Dt); for (int i = 0; i < n; i++) rule.Step(Vector3.Lerp(a, g, (i + 1f) / n)); acc_ -= n * KkeunRule.Dt; g0 = g;
        if (rule.hit > .25f) { squash = 1; Snd("slap", .30f + .3f * Mathf.Clamp01(rule.hit), Random.Range(1.25f, 1.45f)); clean[who] = Mathf.Max(.35f, clean[who] * .88f); cam.Punch(.25f); if (who == 0) Rumble(.4f, .07f); } if (rule.pops > pops) Snd("pop", .16f, Random.Range(1.5f, 2.0f)); if (!had && rule.held != null) { Snd("tok", .5f, 1.6f); StartCoroutine(Slow()); } if (rule.drops > drops) Snd("tok", .35f, 1.2f);
        rule.clean = clean[who]; Paint(); var at = W(S(g)); if (who == 0) son.Put(at, stage.TransformDirection(Vector3.right), Son.Pinch, -22, 24, Son.Pinch); else { him.reachW = Mathf.MoveTowards(him.reachW, 1, dt * 6); him.reach = at + Vector3.up * .015f; }
    }
    Vector3 g0; IEnumerator Slow() { pace = .35f; yield return new WaitForSecondsRealtime(.22f); pace = 1; }

    protected override IEnumerator Match()
    {
        phase = "앉기"; now = ""; var w0 = foot[0]; if (Mathf.Abs(w0.z) > .05f) { cam.To(new Vector3(.02f, .62f, 1.45f), new Vector3(0, .20f, 0), 42, .9f); Snd("scrape", .5f, .6f); me.Go(Hak.Idle_, 2.4f, .85f); for (float x = 0; x < .55f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .55f); foot[0] = Vector3.Lerp(w0, new Vector3(-stand, w0.y, 0), u); if (chair0) chair0.localPosition = c0 + Vector3.left * .16f * Mathf.Sin(u * Mathf.PI); yield return null; } foot[0] = new Vector3(-stand, w0.y, 0); if (chair0) chair0.localPosition = c0; Snd("press", .4f); }
        me.Go(Hak.Idle_); him.Go(Hak.Idle_); who = 0; clean[0] = clean[1] = 1; Lay(); Eye(true); son.Hide(); cam.To(new Vector3(-.46f, .36f, 0), new Vector3(.02f, 0, 0), 50, .5f, .1f); Say(1, met ? "다섯 개 먼저." : "붙었다고 확 당기면 떨어진다. 다섯 개 먼저."); met = true; yield return new WaitForSeconds(1.5f); int f = Random.Range(0, 2); hud.Big(f == 0 ? "나부터!" : "덕배부터!", .8f); yield return new WaitForSeconds(.8f);
        while (score[0] < Goal && score[1] < Goal) { yield return Turn_(f); f = 1 - f; } Off(0); Off(1); int w = score[0] >= Goal ? 0 : 1; son.Hide(); hud.Tag(); yield return Result(w, null, w == 0 ? new[] { "내 거에 머리카락 붙어서 그래.", "너 손에 침 발랐지?" } : new[] { "이게 비싼 거라 다르다니까.", "끈끈이는 손목이야, 손목." }); miss = Mathf.Clamp(miss + (w == 0 ? -.10f : .10f), .10f, .85f);
    }
    void Lay()
    {
        foreach (var k in see) k.t.gameObject.SetActive(false); see.Clear(); rule = new KkeunRule(); var used = new int[Kind.Length]; var put = new List<Vector2>();
        for (int n = 0; n < Things; n++) { int k = Random.Range(0, Kind.Length); while (used[k] >= (k == 0 || k == 2 ? 3 : 2)) k = (k + 1) % Kind.Length; Vector2 q = default; float gap = .070f; for (int j = 0; j < 200; j++) { q = new Vector2(Random.Range(-.070f, .070f), Random.Range(-.20f, .20f)); if (put.All(o => (o - q).magnitude > gap)) break; if (j % 40 == 39) gap *= .85f; } put.Add(q); var it = new KkeunRule.Item { kind = k, p = new Vector3(q.x, 0, q.y), yaw = Random.Range(0, 360) }; rule.items.Add(it); var t = pool[k][used[k]++]; t.gameObject.SetActive(true); t.localPosition = it.p; t.localRotation = Quaternion.Euler(0, it.yaw, 0); see.Add(new See_ { i = it, t = t }); }
    }

    IEnumerator Turn_(int w)
    {
        // 자리를 던지는 사람 쪽에서 본 걸로 뒤집음
        if (w != who) { Off(who); foreach (var i in rule.items) if (i.state != 3) i.p = new Vector3(-i.p.x, i.p.y, -i.p.z); who = w; } fat = squash = 0; g = g0 = KkeunRule.Base; rule.Hang(g); trail.Clear(); tossT = 0; toss = -1; seenT = 0; acc_ = 0; if (w == 1) { son.Hide(); him.See(W(new Vector3(-.05f, 0, 0))); } else him.Go(Hak.Idle_);
        cam.To(new Vector3(-.46f, .36f, 0), new Vector3(w == 0 ? .02f : .06f, w == 0 ? 0 : .03f, 0), 50, .5f, .1f); hud.Tag(w == 0 ? "내 차례" : "덕배 차례", clean[w] > .8f ? "끈적끈적" : clean[w] > .55f ? "먼지 좀 묻음" : "먼지투성이");
        phase = w + "겨누기"; now = "겨누기"; if (w == 0) { if (clean[0] < .8f) talk.Hint("왼쪽 단추", "당겼다 휙 던지기", "R", "침 바르기"); else talk.Hint("왼쪽 단추", "누른 채 뒤로 당겼다 휙 던지기"); } float t = 0, lick = 0, deep = 0; bool licked = false;
        while (true)
        {
            float dt = Time.deltaTime; t += dt; Read(dt); if (!licked && clean[w] < .8f && (w == 0 ? Pad.Sneak : t > .2f && clean[1] < .6f)) { licked = true; lick = .9f; Snd("dip", .4f, 1.5f); if (w == 0) Say(1, "으, 드러워!", "그거 침이잖아!"); else Say(1, "퉤. 이러면 새 거다."); }
            if (lick > 0) { lick -= dt; clean[w] = Mathf.MoveTowards(clean[w], 1, dt * .9f); g = Vector3.Lerp(g, new Vector3(-.27f, .20f, 0), 1 - Mathf.Exp(-9 * dt)); if (lick <= 0) hud.Tag(w == 0 ? "내 차례" : "덕배 차례", "끈적끈적"); }
            else if (grip) { g.x = Mathf.Clamp(g.x + move.x, -.290f, -.17f); g.z = Mathf.Clamp(g.z + move.y, -.22f, .22f); deep = Mathf.Max(deep, KkeunRule.Base.x - g.x); if (deep > .018f) Flicked(); } else { deep = 0; g.x = Mathf.Lerp(g.x, KkeunRule.Base.x, 1 - Mathf.Exp(-10 * dt)); g.z = Mathf.Clamp(g.z + move.y, -.22f, .22f); }
            if (lick <= 0) g.y = Mathf.Lerp(g.y, .170f + .05f * Mathf.Clamp01((KkeunRule.Base.x - g.x) / .08f), 1 - Mathf.Exp(-18 * dt)); Run(dt); if (toss >= 0) break; yield return null;
        }
        phase = w + "날아감"; now = "날아감"; talk.Hint(); Snd("whoosh", .30f, 1.4f + .4f * toss); rule.Launch(KkeunRule.Speed(toss, side)); for (t = 0; t < .9f && !rule.Stuck && rule.held == null; t += Time.deltaTime) { float dt = Time.deltaTime; Read(dt); g = Vector3.Lerp(g, new Vector3(KkeunRule.Base.x + .05f, .10f, g.z), 1 - Mathf.Exp(-20 * dt)); Run(dt); yield return null; }
        phase = w + "당기기"; now = "당기기"; seenT = 0; if (w == 0) talk.Hint("내 쪽으로", "살살 당기기"); float still = 0; int had = rule.drops; var hook = rule.held; See_ won = null; bool said = false;
        for (t = 0; t < 8; t += Time.deltaTime)
        {
            float dt = Time.deltaTime; Read(dt); g.x = Mathf.Clamp(g.x + move.x, -.40f, -.09f); g.z = Mathf.Clamp(g.z + move.y, -.24f, .24f); g.y = Mathf.Lerp(g.y, Mathf.Lerp(.10f, .27f, Mathf.InverseLerp(-.10f, -.36f, g.x)), 1 - Mathf.Exp(-14 * dt)); Run(dt); if (rule.held != null) hook = rule.held;
            if (rule.drops > had && !said) { said = true; hud.Big("떨어졌다!", .8f, w == 0 ? Pale : Gold); }
            if (rule.held != null && rule.held.p.x < -.175f) { var i = rule.held; rule.Let(); won = Take(i, w); break; } bool moving = rule.items.Any(i => i.state == 2); still = !rule.Stuck && rule.held == null && !moving ? still + dt : 0; if (still > .45f) break; yield return null;
        }
        if (won == null) foreach (var i in rule.items.ToArray()) if ((i.state == 0 || i.state == 2) && i.p.x < -.165f && Mathf.Abs(i.p.z) < KkeunRule.DeskZ) { won = Take(i, w); break; }
        if (rule.held != null) { rule.held.state = 2; rule.Let(); } talk.Hint(); phase = w + "끝"; now = "";
        if (won != null) { last = $"{(w == 0 ? "나" : "덕배")} {Name_[won.i.kind]} 낚음, {score[w]}개"; hud.Big(Name_[won.i.kind] + " 낚았다!", .9f, w == 0 ? Gold : Pale); Snd("ting", .6f, 1.1f); if (w == 0) Say(1, "오, 손맛 있네.", "그거 내가 찍어 둔 건데."); else { him.Face(2); Say(1, "월척이다!", "봤지?"); } } else { last = $"{(w == 0 ? "나" : "덕배")} {(hook != null ? "놓침" : "허탕")}"; if (hook == null) hud.Big("허탕!", .7f, w == 0 ? Pale : Gold); if (w == 1 && Random.value < .6f) Say(1, "아, 먼지 붙었어.", "책상이 문제야."); }
        for (t = 0; t < 1.0f; t += Time.deltaTime) { g = Vector3.Lerp(g, KkeunRule.Base, 1 - Mathf.Exp(-5 * Time.deltaTime)); Run(Time.deltaTime); yield return null; } him.Face(0);
        foreach (var k in see) if (k.i.state == 4 || k.i.state != 3 && !In(k.i.p)) { k.i.state = 0; k.i.v = Vector3.zero; k.i.p = new Vector3(Random.Range(-.03f, .03f), 0, Random.Range(-.12f, .12f)); } else if (k.i.state == 2) { k.i.state = 0; k.i.p.y = 0; k.i.v = Vector3.zero; } if (w == 1) StartCoroutine(Let(him)); else son.Hide();
    }
    static bool In(Vector3 p) => Mathf.Abs(p.x) < .16f && Mathf.Abs(p.z) < .27f;
    See_ Take(KkeunRule.Item i, int w) { i.state = 3; var k = see.First(s => s.i == i); k.got = w; int n = score[w]++; k.to = new Vector3((w == 0 ? -1 : 1) * .190f, 0, (w == 0 ? 1 : -1) * (.25f - n * .042f)); Count(); return k; }
    protected override void Wipe() { StopAllCoroutines(); pace = 1; now = ""; Off(0); Off(1); foreach (var k in see) k.t.gameObject.SetActive(false); see.Clear(); rule = null; if (chair0) chair0.localPosition = c0; hud.Tag(); him.reachW = 0; }

    // ── 두는 손 ──
    KkeunRule.Item aim; float slip, pow; string was = ""; float press_;
    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        if (rule == null) return; if (now != was || t < .02f && now == "겨누기") { was = now; if (now == "겨누기") { slip = Bell() * Mathf.Lerp(.042f, .003f, skill); aim = rule.items.Where(i => i.state == 0).OrderByDescending(i => KkeunRule.Area[i.kind] - Mathf.Abs(i.p.z) * .5f + Random.value * .4f).FirstOrDefault(); pow = aim == null ? .5f : Mathf.Clamp01(KkeunRule.Need(aim.p.x - KkeunRule.Base.x) + Bell() * Mathf.Lerp(.22f, .02f, skill)); press_ = 0; } }
        float k = who == 0 ? Time.deltaTime * 60 : 1; const float px = 1 / .0004f / 60; switch (now)
        {
            case "겨누기": if (aim == null) break; float dz = aim.p.z + slip - g.z; if (press_ == 0) { mv = Px(new Vector2(0, dz), .25f, 30); if (t > .7f && Mathf.Abs(dz) < .004f) press_ = t; } else { press = true; float u = t - press_; if (u > .1f && u < .45f) mv = new Vector2(0, -.25f * px) * k; else if (u >= .55f) mv = new Vector2(0, Mathf.Lerp(.18f, 1.25f, pow) * px) * k; } break;
            case "당기기": if (t > .15f) mv = new Vector2(0, -Mathf.Lerp(1.3f, .22f, skill) * px) * k; break;
        }
    }
}
