using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 종이비행기 멀리 날리기. 셋 중에 하나 골라서 세 번씩 번갈아 던지고 제일 멀리 간 걸로 겨룸. 거리는 걸음으로 잼
// 손이 마우스를 따라감. 앞으로 휙 밀면 놓음. 민 빠르기랑 방향이 그대로 비행기에 실림. 휠은 뒷날개 꺾기, R은 코끝에 입김
public class Bi : Noli
{
    [HideInInspector] public Vector2 h; Vector2 hv; float peak, sag, breath, puff; int kind, trim = 2, turn, round; readonly float[] best = new float[2]; public BiRule rule = new BiRule(); [HideInInspector] public bool thrown; float acc, asym, gust, windA, windB; Vector2 wind; Plane mine, now; readonly List<Plane> all = new List<Plane>(); readonly List<(Transform t, Vector3 p, float s)> leaves = new List<(Transform, Vector3, float)>(); Vector3 chase, eye; bool hold; int wantT; float bt, plan = -1, planV, planZ; public static float hard = .15f;
    class Plane { public Transform t, flap; public int kind; }
    const int Turns = 3; static readonly Vector3 EyeA = new Vector3(-.46f, 1.19f, .02f); Vector3 Eye0 => behind ? new Vector3(-1.78f, 1.40f, -.50f) : EyeA; float Fov0 => behind ? 44 : 52; static readonly string[] TrimName = { "뒷날개 눕힘", "뒷날개 조금", "뒷날개 반쯤", "뒷날개 많이", "뒷날개 바짝" };
    protected override string[] Hello => new[] { "야, 나 시험지로 비행기 접었다.", "이거 저기 미끄럼틀까지 간다." }; protected override string[] Again => new[] { "내 거 코 다시 접었다. 또 해.", "야, 시험지 또 있다. 이걸로 접어 줄게." }; protected override Acting.Pose Rest => Acting.Stand; protected override float Big => .92f; protected override Vector3 Arm => new Vector3(.20f, -.34f, -.02f);
    protected override Vector3 Stand_(int w) => new Vector3(w == 0 ? -.25f : 0, 0, w == 0 ? .10f : .95f); protected override float Turn(int w) => 90; protected override Vector3 Fore(int w) => new Vector3(1, 0, 0); public override float Far(Vector3 who) { var p = L(who); return Mathf.Max(0, new Vector2(p.x + .2f, p.z - .2f).magnitude - .6f); }
    protected override void Keep() { if (fp) return; Who(0); Who(1); }
    protected override void Side(float sec) => cam.To(new Vector3(2.5f, 1.05f, .45f), new Vector3(0, .72f, .45f), 40, sec);
    protected override void Set() { for (int i = 0; i < 16; i++) { var t = Part("leaf", Vector3.zero); t.gameObject.SetActive(false); t.localScale = Vector3.one * Random.Range(.7f, 1.2f); leaves.Add((t, new Vector3(Random.Range(0, 12f), Random.Range(.1f, 2.2f), Random.Range(-3, 3f)), Random.value * 9)); } }
    Plane Make(int k) { var p = new Plane { kind = k, t = new GameObject("비행기").transform }; p.t.SetParent(stage, false); var m = Part("p" + k, Vector3.zero, null, p.t); m.localRotation = Quaternion.Euler(0, 180, 0); p.flap = new GameObject("뒷날개").transform; p.flap.SetParent(p.t, false); var f = Part("f" + k, Vector3.zero, null, p.flap); f.localRotation = Quaternion.Euler(0, 180, 0); p.flap.localPosition = new Vector3(0, 0, -(new[] { .125f, .0985f, .0815f }[k])); all.Add(p); return p; }
    void Pose(Plane p, Vector3 at, Vector3 f, Vector3 u, int trim) { p.t.localPosition = at; p.t.localRotation = Quaternion.LookRotation(f, u); p.flap.localRotation = Quaternion.Slerp(p.flap.localRotation, Quaternion.Euler(4 + trim * 9, 0, 0), .2f); }

    // 바람은 천천히 바뀜. 나뭇잎이 그대로 떠감
    void Wind(float dt) { gust += dt; wind = new Vector2(windA + .30f * Mathf.Sin(gust * .7f) + .14f * Mathf.Sin(gust * 1.9f), windB + .16f * Mathf.Sin(gust * .5f + 2)); for (int i = 0; i < leaves.Count; i++) { var l = leaves[i]; float s = gust * 2.3f + l.s; l.p += new Vector3(wind.x * 1.5f + .10f * Mathf.Sin(s), -.10f + .16f * Mathf.Sin(s * 1.3f), wind.y * 1.5f + .12f * Mathf.Cos(s)) * dt; if (l.p.y < .03f) l.p.y = 2.2f; if (l.p.x < -.5f) l.p.x = 13; if (l.p.x > 13) l.p.x = -.4f; if (l.p.z < -3) l.p.z = 3; if (l.p.z > 3) l.p.z = -3; leaves[i] = l; l.t.gameObject.SetActive(true); l.t.localPosition = l.p; l.t.localRotation = Quaternion.Euler(60 * Mathf.Sin(s), s * 70, 50 * Mathf.Cos(s * .8f)); } }
    string WindName => wind.x > .32f ? "뒷바람" : wind.x < -.32f ? "맞바람" : "바람 없음";
    protected override void Tick(float dt) { if (phase != "" && phase != "걸어감") Wind(dt); }

    // ── 던지는 손 ──
    public Vector3 Hand => new Vector3(.02f + h.x, 1.095f + h.x * .34f - .05f * sag, .02f + (h.y - .135f) * (.48f + h.x) / .48f);
    void Hold(float dt)
    {
        var st = Pad.Stroke(); bool go = hw.Step(st, Vector2.up, dt); var a = st / .0004f; float k = 2 * Mathf.Max(.3f, Vector3.Dot(W(Hand) - cam.transform.position, cam.transform.forward)) * Mathf.Tan(Lens.fieldOfView * .5f * Mathf.Deg2Rad) / 1080 * .85f; if (puff > 0) go = false; var was = h; h += new Vector2(a.y, -a.x) * k; h.x = Mathf.Clamp(h.x, -.18f, .30f); h.y = Mathf.Clamp(h.y, -.16f, .26f); var raw = new Vector2(a.y, -a.x) * k / Mathf.Max(dt, .004f); hv = Vector2.Lerp(hv, raw, 1 - Mathf.Exp(-dt / .018f)); if (hv.x > .3f) peak = Mathf.Max(peak, hv.x); else peak = Mathf.MoveTowards(peak, 0, dt * 4);
        int w = Pad.Wheel; if (w != 0) { int n = Mathf.Clamp(trim - w, 0, BiRule.Trims - 1); if (n != trim) { trim = n; trimT = 1.4f; Snd("fold", .4f, 1.1f + .08f * n); Tag(); } } if (trimT > 0) { trimT -= dt; if (trimT <= 0) Tag(); }
        if (Pad.Sneak && breath <= 0 && puff <= 0) { puff = .9f; Snd("blow", .55f, 1.15f); if (Random.value < .5f) Later(1, "입김"); } if (puff > 0) { puff -= dt; if (puff <= 0) breath = 1; }
        float up = Mathf.Sin(Mathf.Clamp01(puff / .9f) * Mathf.PI); var at = Vector3.Lerp(Hand, behind ? L(me.folk.Mouth) + new Vector3(.12f, .01f, -.02f) : new Vector3(-.17f, 1.10f, -.03f), up); var f = Vector3.Slerp(new Vector3(1, .10f, Mathf.Clamp(hv.y * .15f, -.3f, .3f)).normalized, new Vector3(-.55f, .5f, .1f).normalized, up * .8f); var u = Vector3.ProjectOnPlane(new Vector3(0, 1, -h.y * .5f), f).normalized; Pose(mine, at, f, u, trim); Pinch(at, f, u);
        if (go) Let();
    }
    // 등 뒤에서 볼 때 던지는 몸. 뒤로 뺄 때 젖히고 앞으로 밀 때 한 발 나감
    void Throwing() { float s = Mathf.Clamp(h.x / .30f, -1, 1); foot[0] = new Vector3(-.25f + .12f * Mathf.Max(0, s), foot[0].y, .10f); me.Go(new Acting.Pose().Hip(0, -.03f, .03f * s, 2 + 8 * s, -12 * s).Back(-3 + 8 * s, -8 * s, 0, -2 + 6 * s, -8 * s, 0).Head(-4).Hand(.17f, .61f, .04f, -.24f, .66f, .10f - .12f * s).Foot(.03f, 0, -.13f, -.03f, 0, .15f).Tip(10 * Mathf.Max(0, s), 0), 7, .9f); me.See(W(new Vector3(6, .9f, h.y))); }
    void Pinch(Vector3 at, Vector3 f, Vector3 u) { son.Put(W(at + f * .010f - u * .050f + Vector3.Cross(u, f) * .002f), stage.TransformDirection((f * .85f + new Vector3(0, .42f, .32f)).normalized), Son.Pinch, 52, 0, Son.Pinch); }
    readonly Hwik hw = new Hwik(); float Speed => Mathf.Lerp(3.6f, 10.4f, hw.power);
    void Let()
    {
        float yaw = Mathf.Clamp(Mathf.Atan(-hw.side) * .75f, -.6f, .6f), s = Speed; rule.kind = BiRule.Kinds[kind]; rule.trim = trim; rule.asym = asym * (breath > 0 ? .4f : 1); rule.Throw(Hand, s, yaw, .10f, yaw * .7f); thrown = true; Snd("sarak", .5f + s * .05f, .85f + s * .03f); Rumble(.3f, .07f); cam.Punch(.3f + s * .06f); last = $"던짐 {rule.kind.name} 뒷날개 {trim} {s:0.0}m/s 옆 {yaw * 57:0}도 바람 {wind.x:0.0}";
    }
    void Later(int w, string when) => StartCoroutine(After(.7f, () => { if (on) Malhae(w, when, true); }));
    // 윗줄은 제일 멀리 간 걸음, 아랫줄은 바람. 뒷날개를 꺾은 다음엔 잠깐 그걸로 바뀜
    float trimT; string Jeom => best[0] + best[1] <= 0 ? BiRule.Kinds[kind].name : best[1] <= 0 ? $"나 {BiRule.Steps(best[0])}" : $"나 {BiRule.Steps(best[0])} : {BiRule.Steps(best[1])} {foe}";
    void Tag() { var b = WindName; hud.Tag(Jeom, trimT > 0 ? TrimName[trim] : b == "바람 없음" ? null : b); }

    protected override IEnumerator Match()
    {
        foreach (var p in all) if (p.t) Destroy(p.t.gameObject); all.Clear(); best[0] = best[1] = 0; windA = Random.Range(-.55f, .75f); windB = Random.Range(-.25f, .25f); gust = Random.value * 50; Eye(true); cam.clear = true; cam.To(EyeA, new Vector3(2.5f, .95f, 0), 52, 0, .2f); cam.Cut(); foot[0] = Stand_(0); foot[1] = Stand_(1); him.Go(Acting.Stand); him.Face(0);
        phase = "고르기"; var show = new Plane[3]; for (int i = 0; i < 3; i++) show[i] = Make(i); talk.Hint("마우스", "고르기", "왼쪽 단추", "이걸로"); Malhae(1, "준비", true); met = true; float spin = 0;
        yield return Pick(3, 1, .10f, (at, dt) => { spin += dt; for (int i = 0; i < 3; i++) { bool me_ = i == at; var p = new Vector3(.34f - (me_ ? .14f : 0), 1.10f + (me_ ? .03f + .008f * Mathf.Sin(spin * 3) : 0), (1 - i) * .29f); show[i].t.localPosition = Vector3.Lerp(show[i].t.localPosition, p, 1 - Mathf.Exp(-12 * dt)); show[i].t.localRotation = Quaternion.Slerp(show[i].t.localRotation, Quaternion.Euler(-52, 90 + (me_ ? 16 * Mathf.Sin(spin * 1.4f) : 0), 0), 1 - Mathf.Exp(-9 * dt)); } }, i => hud.Tag(BiRule.Kinds[i].name));
        kind = picked; foreach (var p in show) { all.Remove(p); Destroy(p.t.gameObject); } Snd("ting", .5f); talk.Hint(); Malhae(1, "고름" + BiRule.Kinds[kind].name.Substring(0, 2), true); Behind(rear); yield return null;
        for (round = 0; round < Turns; round++) { turn = 0; yield return Mine(); turn = 1; yield return His(); }
        int w = Mathf.Abs(best[0] - best[1]) < .02f ? -1 : best[0] > best[1] ? 0 : 1; score[0] = BiRule.Steps(best[0]); score[1] = BiRule.Steps(best[1]); Off(); Behind(false); me.Go(Acting.Stand); him.reachW = 0; foot[0] = new Vector3(0, foot[0].y, 0); hud.Tag(Jeom); yield return Result(w, null, null); if (w >= 0) hard = Mathf.Clamp(hard + (w == 0 ? .15f : -.2f), 0, 1);
    }
    IEnumerator Mine()
    {
        phase = "던지기"; mine = Make(kind); thrown = false; h = new Vector2(-.02f, 0); hw.Clear(); hv = Vector2.zero; peak = puff = breath = 0; bt = 0; plan = -1; asym = Bell() * .75f; me.reachW = 0; cam.To(Eye0, new Vector3(2.5f, .95f, 0), Fov0, 0, .2f); cam.Cut(); trimT = 0; Tag(); talk.Hint("마우스", "앞으로 날리기", "휠", "뒷날개 꺾기", "R", "입김 불기"); float tag = 0;
        while (!thrown) { float dt = Time.deltaTime; if ((tag += dt) > .5f) { tag = 0; Tag(); } sag = Mathf.MoveTowards(sag, 0, dt); him.See(mine.t.position); if (Turned_) { Behind(rear); cam.To(Eye0, new Vector3(2.5f, .95f, 0), Fov0, 0, .2f); cam.Cut(); } Hold(dt); if (behind) Throwing(); yield return null; }
        talk.Hint(); phase = "날아감"; now = mine; yield return Fly(0, 0);
    }
    // 손 자리 a, c는 어깨(0, .85, .83)에서 팔이 닿는 만큼만. 날개가 머리를 안 뚫게 옆으로
    IEnumerator His()
    {
        phase = "덕배차례"; son.Hide(); float lv = Mathf.Clamp01(hard + .10f * round * (best[0] > best[1] ? 1 : 0)); int k = Random.value < lv * .7f ? 0 : Random.Range(0, 3); var p = Make(k); var b = BiRule.Best(BiRule.Kinds[k], wind); int tr = Mathf.Clamp(b.trim + (Random.value < .75f - .7f * lv ? (Random.value < .5f ? 1 : 2) : 0), 0, 4); float s = Mathf.Min(b.speed, Mathf.Lerp(5.6f, 10.4f, lv)) * Mathf.Clamp(1 - Mathf.Abs(Bell()) * Mathf.Lerp(.34f, .04f, lv), .4f, 1), yaw = Bell() * Mathf.Lerp(.16f, .03f, lv);
        eye = new Vector3(-1.35f, 1.30f, -.25f); cam.To(eye, new Vector3(1.6f, .98f, .75f), 46, 0, .2f); cam.Cut(); trimT = 0; Tag(); him.Face(5); him.Go(Acting.Stand); var a = new Vector3(.11f, .99f, .670f); var c = new Vector3(.20f, 1.05f, .70f); him.See(W(new Vector3(6, .8f, .9f))); hold = true; StartCoroutine(Held_(p, tr)); me.Go(Acting.Stand); yield return Reach(him, W(new Vector3(.21f, .80f, .74f)), .22f, 0); yield return Reach(him, W(a), .23f, 0); if (round == 0 || Random.value < .4f) Malhae(1, "던짐"); yield return new WaitForSeconds(Random.Range(.5f, .9f)); yield return Reach(him, W(a + new Vector3(-.11f, .04f, -.02f)), .22f, 0); yield return Reach(him, W(c), .13f, 0); hold = false; yield return null;
        rule.kind = BiRule.Kinds[k]; rule.trim = tr; rule.asym = Bell() * Mathf.Lerp(.9f, .3f, lv); rule.Throw(p.t.localPosition, s, yaw, .10f, yaw * .6f); Snd("sarak", .7f, 1); last = $"덕배 던짐 {rule.kind.name} 뒷날개 {tr} {s:0.0}m/s"; StartCoroutine(Let(him, .4f)); now = p; phase = "덕배날아감"; yield return Fly(1, .74f);
    }
    // 배를 엄지랑 검지로 집음. 손이 다 움직인 다음에 놓아야 안 어긋남
    IEnumerator Held_(Plane p, int tr) { var m = him.GetComponentInChildren<Momjit>(); Momjit.Nip(him); void Dalgi() { if (hold && p.t) Pose(p, L(m ? m.Pinch(0) : him.Palm) + new Vector3(-.006f, .036f, 0), new Vector3(1, .10f, 0).normalized, Vector3.up, tr); } var d = DwiTtara.Kkeut(this, Dalgi); while (hold && p.t) yield return null; Destroy(d); }
    IEnumerator Fly(int w, float z0)
    {
        acc = 0; bogak = 0; var v = rule.v; chase = w == 0 ? Eye0 : eye; var see = w == 0 ? new Vector3(2.5f, .95f, 0) : new Vector3(1.6f, .98f, .75f); cam.To(chase, see, 44, .5f, .1f); if (behind && w == 0) StartCoroutine(Let(me, .5f)); float t = 0, flut = 0; bool land = false, hit = false;
        while (rule.live)
        {
            float dt = Time.deltaTime; t += dt; acc += Mathf.Min(dt, .05f); while (acc >= BiRule.Dt && rule.live) { acc -= BiRule.Dt; rule.wind = wind * Mathf.Clamp01(rule.p.y * 1.4f + .2f); var was = rule.p; rule.Step(BiRule.Dt); var d = rule.p - was; if (was.x > 1.4f && was.y > .05f && d.sqrMagnitude > 1e-8f && Physics.Raycast(W(was), stage.TransformDirection(d.normalized), out var rh, d.magnitude + .03f, ~0, QueryTriggerInteraction.Ignore) && rh.normal.y < .7f) { rule.p = was; var n = stage.InverseTransformDirection(rh.normal); rule.v = (rule.v - n * (1.3f * Vector3.Dot(rule.v, n))) * .3f; if (!hit) { hit = true; Snd("tagak", .7f); } } }
            if (w == 0 && t < .18f) { h.x = Mathf.MoveTowards(h.x, .30f, dt * 1.2f); son.Put(W(Hand + new Vector3(.03f, -.03f, 0)), stage.TransformDirection(new Vector3(1, .45f, .3f).normalized), Son.Pose.Mix(Son.Pinch, Son.Cup, t / .18f), 52, 0, Son.Pinch); } else son.Hide();
            Pose(now, rule.p, rule.f, rule.u, rule.trim); if (!land && rule.p.y < .03f) { land = true; Snd("tagak", .5f, 1.1f); puffs.Dust(new Vector2(rule.p.x, rule.p.z), .05f, 3); } flut -= dt; if (!land && flut < 0 && t > .3f) { flut = Random.Range(.35f, .6f); Snd("sarak", .10f + .03f * rule.v.magnitude, Random.Range(1.2f, 1.5f)); }
            var g = new Vector3(rule.v.x, 0, rule.v.z); g = g.magnitude > .4f ? g.normalized : new Vector3(rule.f.x, 0, rule.f.z).normalized; g = Quaternion.Euler(0, Teum(g), 0) * g; var want = rule.p - g * .74f + Vector3.up * Mathf.Lerp(.42f, .20f, Mathf.Clamp01(rule.p.y)); float e = 1 - Mathf.Exp(-dt * Mathf.Lerp(1.2f, 6.5f, Mathf.Clamp01(t / .7f))); chase = Vector3.Lerp(chase, want, e); chase.y = Mathf.Max(.22f, chase.y); see = Vector3.Lerp(see, rule.p + g * .35f, 1 - Mathf.Exp(-dt * 12)); cam.Move(chase, see); him.See(now.t.position); if (behind) me.See(now.t.position); yield return null;
        }
        if (Gaim(chase)) { var g = Quaternion.Euler(0, bogak, 0) * new Vector3(rule.f.x, 0, rule.f.z).normalized; bogak = 0; g = Quaternion.Euler(0, Teum(g), 0) * g; chase = rule.p - g * .74f + Vector3.up * .42f; cam.To(chase, rule.p + g * .2f, 44, .35f, .1f); }
        // 걸음으로 재기. 숫자가 다다닥 올라감
        float far = new Vector2(rule.p.x, rule.p.z - z0).magnitude; int n_ = BiRule.Steps(far); bool top = far > Mathf.Max(best[0], best[1]) + .01f; for (int i = 1; i <= n_; i++) { hud.Tag($"{i}걸음"); if (i % 2 == 0 || n_ < 12) Snd("step", .30f, .9f + i * .025f); yield return new WaitForSeconds(Mathf.Lerp(.075f, .035f, i / (float)n_)); }
        bool less = far < best[w] - .01f; best[w] = Mathf.Max(best[w], far); hud.Big($"{n_}걸음", 1.1f, w == 0 ? (top ? Gold : Cream) : Pale); Snd(top ? "ting" : "tok", .7f); last = $"{(w == 0 ? "나" : "덕배")} {n_}걸음 {far:0.0}m {rule.age:0.0}초 끝자리 {rule.p.x:0.0},{rule.p.z:0.0}{(hit ? " 걸림" : "")}";
        if (w == 1) { him.Face(top ? 2 : 4); if (Random.value < .75f) Later(1, n_ < 9 ? "제짧음" : top ? "제멂" : "제그냥"); } else if (Random.value < .18f) Later(0, top ? "잘함" : "아까움"); else if (Random.value < .85f) Later(1, n_ < 9 ? "짧음" : !top ? less ? "덜감" : "못이김" : WindName == "뒷바람" && Random.value < .5f && Malssi.Itda(foe, "멂바람", Nori_) ? "멂바람" : "멂"); yield return new WaitForSeconds(1.35f);
    }
    // 비행기랑 카메라 사이에 토관 같은 것이 끼면 트인 쪽으로 돌아서 봄
    float bogak; static readonly float[] Gak = { 0, 30, -30, 60, -60, 95, -95, 130, -130, 180 };
    bool Gaim(Vector3 to) { Vector3 a = W(rule.p + Vector3.up * .08f), d = W(to) - a; return Physics.SphereCast(a, .05f, d.normalized, out _, d.magnitude + .05f, 1, QueryTriggerInteraction.Ignore); }
    float Teum(Vector3 g)
    {
        bool Mak(float k) => Gaim(rule.p - Quaternion.Euler(0, k, 0) * g * .74f + Vector3.up * .34f); if (!Mak(bogak)) return bogak; foreach (float k in Gak) if (!Mak(k)) return bogak = k; return bogak;
    }
    void Off() { bogak = 0; cam.clear = false; son.Hide(); hold = false; talk.Hint(); foreach (var l in leaves) l.t.gameObject.SetActive(false); }
    protected override void Wipe() { StopAllCoroutines(); Off(); Behind(false); hud.Tag(); him.reachW = 0; foreach (var p in all) if (p.t) Destroy(p.t.gameObject); all.Clear(); }

    // ── 시험하는 손 ──
    public override void Brain(float skill, float _, ref Vector2 mv, ref bool press, ref float wheel)
    {
        float dt = Time.deltaTime; bt += dt; if (phase == "고르기") { if (plan < 0) { plan = 1; bt = 0; if (Random.value < .6f) wheel = Random.value < .5f ? 120 : -120; } press = bt > .9f && Mathf.Repeat(bt, .4f) < .1f; }
        else if (phase == "던지기" && !thrown)
        {
            if (plan < 0) { plan = 1; bt = 0; var b = BiRule.Best(BiRule.Kinds[kind], wind, skill > .4f ? -1 : trim); wantT = b.trim; float s = Mathf.Clamp(Mathf.Min(b.speed, 10) * (1 + Bell() * Mathf.Lerp(.45f, .05f, skill)), 3.8f, 10.4f); planV = Hwik.Speed(Mathf.InverseLerp(3.6f, 10.4f, s)) / .0004f; planZ = Bell() * Mathf.Lerp(.28f, .03f, skill); }
            if (bt < .4f || trim != wantT) { if (trim != wantT && Time.frameCount % 6 == 0) wheel = trim < wantT ? 120 : -120; mv = new Vector2(0, -(h.x + .16f) / .00064f * .15f); } else mv = new Vector2(-planZ, 1) * (planV * dt);
        }
    }
}
