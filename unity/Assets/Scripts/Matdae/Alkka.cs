using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 알까기. 음료 상자 엎어 놓은 위에 바둑판 펴고 다섯 알씩. 번갈아 튕겨서 상대 알을 다 떨어뜨리면 이김
// 놀 때는 내 눈으로 봄. 알 바로 뒤로 숙이고, 엄지에 검지를 건 다음 마우스를 앞으로 탁 밀면 튕김. 당긴 만큼이랑 민 빠르기가 세기, 비스듬히 밀면 그쪽으로 쏠림
// 규칙은 AlkkaRule. 여기는 손, 카메라, 소리. 판(stage)은 바둑판 윗면 한가운데
public class Alkka : Duel
{
    public Material woodMat; public Mesh[] parts; public Sprite[] marks; Sprite[] icons; public AlkkaRule rule; readonly Dictionary<string, Mesh> mesh = new Dictionary<string, Mesh>(); readonly List<Transform> stone = new List<Transform>(); Ring ring; readonly Ring[] dot = new Ring[7]; int black; public Son son; public const float Pull = .072f, Ground = -.312f;
    [HideInInspector] public Vector2 cursor; [HideInInspector] public float yaw, draw; [HideInInspector] public bool down; float miss = 4.6f; int games; [HideInInspector] public int sel = -1; [HideInInspector] public bool held; [HideInInspector] public string last = ""; [HideInInspector] public int sneaks;

    protected override string[] Hello => new[] { "바둑판 있다. 알까기 하자." }; protected override string[] Again => new[] { "또 하게? 알 줍고 와라.", "아까는 바람 불어서 진 거다." };
    protected override Acting.Pose Rest => Acting.Squat;
    protected override Vector3? Via(Vector3 from) => from.x > .1f ? new Vector3(-.10f, 0, -.72f) : (Vector3?)null; protected override Vector3[] HisWay(Vector3 from) => from.x < .3f ? new[] { new Vector3(.75f, 0, -.8f) } : new Vector3[0];
    public override float Far(Vector3 who) { var p = L(who); return Mathf.Max(0, new Vector2(p.x, p.z).magnitude - .1f); }      // 바로 옆 평상에 앉으려는데 걸리지 않게 좁게
    protected override void Start() { foreach (var m in parts) mesh[m.name] = m; ring = new Ring(stage, ringMat, (x, z) => .002f, 1); for (int i = 0; i < dot.Length; i++) dot[i] = new Ring(stage, ringMat, (x, z) => .003f, 2); base.Start(); Part("ban", Vector3.zero); Part("to0", new Vector3(-.30f, Ground, .36f)); Part("to1", new Vector3(.30f, Ground, .36f)); }
    Transform Part(string n, Vector3 at) { var o = new GameObject(n); o.transform.SetParent(stage, false); o.transform.localPosition = at; o.AddComponent<MeshFilter>().sharedMesh = mesh[n]; o.AddComponent<MeshRenderer>().sharedMaterial = woodMat; return o.transform; }
    Vector3 On(Vector2 p, float y = .0042f) => new Vector3(p.x, y, p.y);

    static readonly Acting.Pose Reach_ = new Acting.Pose().Hip(0, -.235f, .055f, 46).Back(26, 0, 0, 20, 0, 0).Head(-20).Hand(.06f, .34f, .56f, -.12f, .33f, .26f).Elbow(1.0f, 1.4f, .1f, .1f).Foot(.055f, .01f, -.06f, -.055f, 0, .05f).Tip(26, 6, 18, -18);
    // 칠 알에 손이 닿게 판을 돌아 앉음. 카메라 쪽은 비워 둠
    protected override Vector3 Stand_(int w) => Seat(w == 0 ? 165 : 15); static Vector3 Seat(float a) { float c = Mathf.Cos(a * Mathf.Deg2Rad), s = Mathf.Sin(a * Mathf.Deg2Rad), r = Mathf.Min(.212f / Mathf.Max(.01f, Mathf.Abs(c)), .2275f / Mathf.Max(.01f, Mathf.Abs(s))) + .265f; return new Vector3(c * r, 0, s * r); } static float Yaw(Vector3 at, Vector2 to) => Mathf.Atan2(to.x - at.x, to.y - at.z) * Mathf.Rad2Deg; protected override float Turn(int w) => Yaw(Seat(w == 0 ? 165 : 15), Vector2.zero);
    readonly float[] ang = { 165, 15 }, angTo = { 165, 15 }, angV = new float[2]; readonly Vector2[] eye = new Vector2[2];
    float Sit_(int w, Vector2 s) { float best = 9; for (int i = -9; i <= 16; i++) { float a = w == 0 ? 165 - i * 5 : 15 + i * 5; var p = Seat(a); float d = (new Vector2(p.x, p.z) - s).magnitude, c = Mathf.Max(0, d - .36f) * 3 + Mathf.Abs(i) * .014f; if (c < best) { best = c; angTo[w] = a; } } eye[w] = s * .6f; var q = Seat(ang[w]); return (new Vector2(q.x, q.z) - s).magnitude; }
    void Home(int w) { angTo[w] = w == 0 ? 165 : 15; eye[w] = Vector2.zero; }
    void LateUpdate() { if (!on || rule == null) return; for (int w = 0; w < 2; w++) { ang[w] = Mathf.SmoothDamp(ang[w], angTo[w], ref angV[w], .22f); var p = Seat(ang[w]); foot[w].x = p.x; foot[w].z = p.z; var b = Body(w); b.transform.rotation = Quaternion.RotateTowards(b.transform.rotation, Quaternion.Euler(0, stage.eulerAngles.y + Yaw(p, eye[w]), 0), 300 * Time.deltaTime); } }
    Acting.Pose Bend(float need) => Acting.Pose.Mix(Acting.Squat, Reach_, Mathf.InverseLerp(.32f, .60f, need));

    bool near, fp; Vector3 hot; Renderer[] mine;
    // miss는 덕배가 빗나가는 각도. 내가 이기면 줄고 지면 늘어남
    // ── 내 눈 ── 켜면 내 몸은 안 보이고 큰 손만 보임
    void Eye(bool on) { if (fp == on) return; fp = on; if (mine == null) mine = me.GetComponentsInChildren<Renderer>(); foreach (var m in mine) m.enabled = !on; if (!on) son.Hide(); cam.GetComponent<Camera>().nearClipPlane = on ? .02f : .08f; }
    void Over(float sec, float x = .23f, float y = 0) => cam.To(new Vector3(-.48f, .37f, 0), new Vector3(x, y, 0), 54, sec, .10f);
    static Vector2 Dir(float a) => new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)); static Vector3 Flat(Vector2 d) => new Vector3(d.x, 0, d.y); Vector3 Wd(Vector2 d) => stage.TransformDirection(Flat(d));
    void Low(Vector2 at, Vector2 d, float lean) => cam.Move(On(at) - Flat(d) * Mathf.Lerp(.255f, .175f, lean) + Vector3.up * Mathf.Lerp(.175f, .088f, lean), On(at) + Flat(d) * Mathf.Lerp(.07f, .12f, lean));
    protected override void Keep()
    {
        if (fp) return; if (near) { Dot(hot, .05f, .8f); for (int i = 0; i < 4; i++) Add(W(new Vector3((i % 2 * 2 - 1) * .15f, 0, (i / 2 * 2 - 1) * .13f)), .8f); return; }
        for (int i = 0; i < 4; i++) Add(W(new Vector3((i % 2 * 2 - 1) * .22f, 0, (i / 2 * 2 - 1) * .235f)), .80f); if (!phase.StartsWith("0겨") && phase != "모양") { Who(0); Who(1); }
    }

    protected override IEnumerator Play() { while (true) { yield return Match(); phase = "끝"; talk.Hint("E", "한 판 더", "Esc", "그만하기"); while (!Pad.Use) yield return null; talk.Hint(); } }

    void Count() { for (int s = 0; s < 2; s++) { int w = s; hud.Set(s, AlkkaRule.N, s == black ? 0 : 1, i => new Color(1, 1, 1, rule != null && i < rule.Left(w) ? 1 : .22f), 64); } }
    void Wipe() { foreach (var s in stone) if (s) Destroy(s.gameObject); stone.Clear(); }

    IEnumerator Match()
    {
        Wipe(); if (hud.icons != marks) { icons = hud.icons; hud.icons = marks; } near = false; black = Random.Range(0, 2); rule = new AlkkaRule(); rule.Lay(0, 0); step[0] = step[1] = 0; me.Face(0); him.Face(0); me.Go(Acting.Squat); him.Go(Acting.Squat); foreach (var s in rule.all) { var t = Part(s.side == black ? "al0" : "al1", new Vector3(s.side == 0 ? -.30f : .30f, Ground + .06f, .36f)); t.gameObject.SetActive(false); stone.Add(t); } Count();
        // 놓는 모양 고르기. 고를 때마다 알이 미끄러져 옮겨 감
        phase = "모양"; Look(W(Vector3.zero)); Eye(true); cam.To(new Vector3(-.47f, .33f, 0), new Vector3(-.03f, .01f, 0), 46, .8f, .10f); if (!met) Say(1, "다섯 알씩 놓고, 다 떨어지면 지는 거다."); met = true; talk.Hint("마우스", "놓는 모양", "왼쪽 단추", "정하기"); int shape = 0;
        for (int i = 0; i < AlkkaRule.N; i++) { stone[i].gameObject.SetActive(true); StartCoroutine(Fly(stone[i], On(rule.all[i].p), .22f, .07f)); Snd("tok", .35f, 1.7f + .05f * i); yield return new WaitForSeconds(.07f); }
        yield return new WaitForSeconds(.2f); me.grip++; me.reach = me.Palm;
        yield return Pick(3, Random.Range(0, 3), .13f, (at, dt) => { for (int i = 0; i < AlkkaRule.N; i++) stone[i].localPosition = Vector3.Lerp(stone[i].localPosition, On(AlkkaRule.Spot(at, 0, i)), 1 - Mathf.Exp(-13 * dt)); me.reach = Vector3.Lerp(me.reach, W(new Vector3(-.25f, .05f, -.02f)), 1 - Mathf.Exp(-9 * dt)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 3); }, at => { shape = at; hud.Tag(AlkkaRule.Shapes[at], AlkkaRule.ShapeSay[at]); Snd("tok", .25f, 1.6f); });
        hud.Tag(); talk.Hint(); StartCoroutine(Let(me)); int his = Random.Range(0, 3); rule.Lay(shape, his); Snd("wood", .3f, 1.5f); Over(.7f, .22f, .10f);
        for (int i = 0; i < AlkkaRule.N; i++) { stone[i].localPosition = On(rule.all[i].p); int k = AlkkaRule.N + i; stone[k].gameObject.SetActive(true); var to = On(rule.all[k].p); StartCoroutine(Reach(him, W(to + Vector3.up * .04f), .09f, .3f)); StartCoroutine(Fly(stone[k], to, .20f, .07f)); Snd("tok", .4f, 1.5f); yield return new WaitForSeconds(.12f); }
        StartCoroutine(Let(him)); rule.turn = black; hud.Big(black == 0 ? "흑이 먼저!" : "덕배부터!", .9f); Say(1, black == 0 ? "니가 흑이네. 먼저 해." : "내가 흑이니까 먼저 한다."); yield return new WaitForSeconds(1.0f);
        while (!rule.Over && rule.shots < 90) yield return rule.turn == 0 ? Mine() : His(); yield return Finish(rule.Winner);
    }
    IEnumerator Fly(Transform t, Vector3 b, float sec, float high) { var a = t.localPosition; for (float x = 0; x < sec; x += Time.deltaTime) { if (!t) yield break; float u = Mathf.SmoothStep(0, 1, x / sec); t.localPosition = Vector3.Lerp(a, b, u) + Vector3.up * high * 4 * u * (1 - u); yield return null; } if (t) t.localPosition = b; }

    // ── 내 차례 ── 알을 고르고, 누른 채 뒤로 당겼다 놓음
    void Dots(Vector2 at, Vector2 dir, float p, Color c) { for (int i = 0; i < dot.Length; i++) { float d = .022f + i * (.012f + .022f * p); var q = at + dir * d; if (p < .02f || i > 3 || Mathf.Abs(q.x) > AlkkaRule.Hx || Mathf.Abs(q.y) > AlkkaRule.Hz) dot[i].Hide(); else dot[i].Set(q, .0068f - .0004f * i, new Color(c.r, c.g, c.b, .95f - .11f * i)); } }
    void Bare() { ring.Hide(); foreach (var d in dot) d.Hide(); }
    void Finger(Acting b, int w, Vector2 at, Vector2 dir, float back, float dt) { var to = W(On(at - dir * (.050f + back * .055f), .042f)); b.grip++; b.reach = Vector3.Lerp(b.reachW < .05f ? b.Palm : b.reach, to, 1 - Mathf.Exp(-16 * dt)); b.reachW = Mathf.MoveTowards(b.reachW, 1, dt * 5); }
    IEnumerator Mine()
    {
        phase = "0겨누기"; near = false; Eye(true); me.Face(5); him.Face(0); him.Go(Acting.Squat); sel = -1; held = down = false; draw = 0; var own = rule.all.Where(s => s.side == 0 && !s.off).ToList(); cursor = own.OrderByDescending(s => s.p.x).First().p; bool armed = false, away = false; float awayT = Random.Range(2.2f, 4), t = 0, lean = .35f, hand = 0, hold = 0, wob = 0, go = -1, sf = 0, sl = 0, d0 = 0; float began = 0; var path = new Queue<(float t, float dt, Vector2 v)>(); Over(.5f); void Tell() { if (down) talk.Hint("마우스", "겨누기", "왼쪽 단추", "누른 채 뒤로 당겼다가 앞으로 탁 밀기", "오른쪽 단추", "다른 알"); else talk.Hint("마우스", "알 고르기", "왼쪽 단추", "이 알로 치기"); } Tell();
        while (true)
        {
            float dt = Time.deltaTime; t += dt; var mv = Pad.Aim(dt); var st = Pad.Stroke(); if (!Held) armed = true; hand = Mathf.MoveTowards(hand, 1, dt * 3.5f);
            if (!down)
            {
                cursor += new Vector2(mv.y, -mv.x) * .8f; cursor = new Vector2(Mathf.Clamp(cursor.x, -AlkkaRule.Hx, AlkkaRule.Hx), Mathf.Clamp(cursor.y, -AlkkaRule.Hz, AlkkaRule.Hz)); int n = own.OrderBy(s => (s.p - cursor).sqrMagnitude * (s.id == sel ? .7f : 1)).First().id; if (n != sel) { if (sel >= 0) Snd("fold", .2f, 1.5f); sel = n; }
                if (armed && Click) { down = true; armed = false; hand = 0; Snd("press", .3f, 1.4f); var foe = rule.all.Where(s => s.side == 1 && !s.off).OrderBy(s => (s.p - rule.all[sel].p).sqrMagnitude).First().p - rule.all[sel].p; yaw = Mathf.Atan2(foe.y, foe.x) * Mathf.Rad2Deg; cam.To(Vector3.up, Vector3.zero, 44, .45f, .05f); Tell(); }
            }
            else if (!held)
            {
                // 천천히 움직이면 아주 조금씩 돌아감
                yaw -= mv.x * Mathf.Lerp(42, 190, Mathf.SmoothStep(0, 1, Mathf.Abs(mv.x) / Mathf.Max(dt, .001f) / .55f)); lean = Mathf.Clamp01(lean + mv.y * 3.2f); if (Pad.Undo) { down = false; armed = false; hand = 0; cursor = rule.all[sel].p; Over(.35f); Tell(); } else if (armed && Click) { held = true; draw = hold = 0; go = -1; path.Clear(); Snd("press", .3f, 1.4f); }
            }
            else
            {
                hold += dt; float now = Time.unscaledTime; path.Enqueue((now, Time.unscaledDeltaTime, st)); while (path.Count > 0 && now - path.Peek().t > .030f) path.Dequeue(); var sum = Vector2.zero; foreach (var q in path) sum += q.v;
                if (go < 0)
                {
                    if (sum.y > .0072f) { go = 0; sf = sl = 0; began = now; d0 = Mathf.Max(d0, draw); foreach (var q in path) if (q.v.y > 0) { began = Mathf.Min(began, q.t - q.dt); sf += q.v.y; sl += q.v.x; } }                       // 앞으로 확 밀기 시작함
                    else { draw = Mathf.Clamp01(draw - st.y / Pull); d0 = st.y > 0 ? Mathf.Max(draw, Mathf.MoveTowards(d0, draw, dt * 2)) : draw; if (!Held) { held = false; armed = false; draw = 0; } }      // 그냥 놓으면 손 풀기
                }
                else { go += Time.unscaledDeltaTime; sf += Mathf.Max(0, st.y); sl += st.x; if (go >= .040f) { go = now - began; break; } }
            }
            var at = rule.all[sel].p; wob = held ? (Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.3f, 4.5f, hold)) * 3.4f + Mathf.InverseLerp(.8f, 1, draw) * 1.1f) * (Mathf.PerlinNoise(Time.time * 5.5f, 3) - .5f) * 2 : Mathf.MoveTowards(wob, 0, dt * 8); var dir = Dir(yaw + wob); me.See(W(On(at))); step[1] = down ? -.42f * Mathf.InverseLerp(-.02f, .28f, at.x - dir.x * .26f) : 0;      // 덕배 쪽에서 겨누면 덕배가 뒤로 비켜남
            if (down) { Low(at, Dir(yaw + wob * .35f), lean); cam.Focus(On(at)); cam.Near(held ? draw * .45f : 0); float u = Mathf.SmoothStep(0, 1, hand), k = go >= 0 ? 1 - go / .05f : 1; var shake = held ? (Vector3)Random.insideUnitCircle * (.0005f * Mathf.InverseLerp(.7f, 1, draw) + .0005f * Mathf.InverseLerp(1.3f, 4, hold)) : Vector3.zero; hooked = Mathf.MoveTowards(hooked, held ? 1 : 0, dt * 9); var ps = Son.Pose.Mix(Son.Pose.Mix(Son.Idle, Son.Hook, Mathf.Max(hooked, .55f)), Son.Full, held ? draw : 0); Hand(at, dir, ps, .006f + .022f * (held ? draw : 0) * k, shake + new Vector3(.03f, -.10f, 0) * (1 - u)); }
            else { hooked = 0; son.bend = 4; float u = Mathf.SmoothStep(0, 1, hand); point = Vector2.Lerp(point, at, 1 - Mathf.Exp(-16 * dt)); if (hand < .05f) point = at; son.Put(W(On(point, .020f + .004f * Mathf.Sin(Time.time * 3)) + new Vector3(-.16f, .02f, -.05f) * (1 - u)), Wd(From(point)), Son.Point, -26, 10, Son.Point); }
            ring.Set(at, .0165f + .0015f * Mathf.Sin(Time.time * 6), new Color(1, 1, 1, held ? 0 : .9f)); if (games == 0 && down && !held) Dots(at, Dir(yaw), .06f, Color.white); else foreach (var o in dot) o.Hide();
            // 덕배가 딴 데 볼 때 몰래 밀기
            awayT -= dt; if (awayT < 0) { away = !away; awayT = away ? Random.Range(1.8f, 2.6f) : Random.Range(3.5f, 6); if (away) { him.See(W(new Vector3(1.8f, .6f, 1.5f))); if (!Talking(1)) Say(1, "어, 하드 사러 온다.", "저 형 자전거 샀네.", "할머니 뭐 하시지?", "배고프다."); } }
            if (!away) him.See(down ? W(On(at)) : W(new Vector3(-.40f, .30f, 0))); if (!down && away) talk.Mark(W(new Vector3(.05f, .10f, 0)), "R", "몰래 하나 밀기"); if (Pad.Sneak && !down && t > .3f) { Bare(); talk.Hint(); yield return Nudge(!away); yield break; } yield return null;
        }
        // 세기는 당긴 만큼 x 민 빠르기. 4도 넘게 비스듬히 밀면 그쪽으로 쏠림
        cam.Near(0); Bare(); talk.Hint(); float fast = Mathf.InverseLerp(Mathf.Log(.30f), Mathf.Log(1.2f), Mathf.Log(Mathf.Max(.01f, sf / Mathf.Max(.02f, go)))), slant = Mathf.Atan2(sl, sf) * Mathf.Rad2Deg, off = Mathf.Clamp(Mathf.Sign(slant) * Mathf.Max(0, Mathf.Abs(slant) - 4) * .40f, -13, 13), pw = Mathf.Clamp(d0, .10f, 1) * Mathf.Lerp(.62f, 1, fast); held = down = false; draw = 0;
        string a = pw < .3f ? "살살" : pw < .6f ? "적당히" : pw < .88f ? "세게" : "있는 힘껏", b = off > .8f ? "오른쪽으로 쏠림" : off < -.8f ? "왼쪽으로 쏠림" : Mathf.Abs(wob) > .9f ? "손이 떨림" : "똑바로 맞음"; StartCoroutine(After(.45f, () => { hud.Tag(a, b); StartCoroutine(After(1.2f, () => hud.Tag())); })); how = $"당김 {d0:0.00} 빠르기 {fast:0.00} 쏠림 {off:0.0}도 떨림 {wob:0.0}도"; yield return Flick(0, sel, Dir(yaw + wob - off), pw);
    }
    static Vector2 From(Vector2 p) => (p - new Vector2(-.62f, -.10f)).normalized;      // 내 어깨에서 그 알 쪽
    float hooked; Vector2 point; string how = "";
    void Hand(Vector2 at, Vector2 dir, Son.Pose p, float back, Vector3 more = default) { son.bend = 22; son.Put(W(On(at - dir * (AlkkaRule.R * .5f + back), .010f) + more), Wd(dir), p, -44, 10); }
    // 엄지에서 풀려난 검지가 알 뒤를 때리고 조금 더 나감. 그다음 손을 뺌
    IEnumerator Snap(Vector2 at, Vector2 dir, float pw) { var a = Son.Pose.Mix(Son.Hook, Son.Full, pw); for (float t = 0; t < .5f; t += Time.unscaledDeltaTime) { if (!fp) yield break; float u = Mathf.Clamp01(t / .035f), o = Mathf.SmoothStep(0, 1, (t - .16f) / .34f); Hand(at, dir, Son.Pose.Mix(a, Son.Shot, u * (1.12f - .12f * Mathf.Clamp01((t - .035f) / .08f))), Mathf.Lerp(.022f * pw, -.012f, u), new Vector3(0, -.02f, 0) * o - Flat(dir) * (.16f * o)); yield return null; } son.Hide(); }
    IEnumerator His()
    {
        phase = "1겨누기"; near = false; me.Go(Acting.Squat); him.Face(5); me.Face(0); Eye(true); cam.To(new Vector3(-.47f, .34f, 0), new Vector3(.12f, .05f, 0), 46, .5f, .10f); var ideas = rule.Ideas(1); float t = 0; for (int i = 0; i < ideas.Count; i++) { var s = ideas[i]; s.score = rule.Score(s, 1); ideas[i] = s; if (i % 24 == 23) { t += Time.deltaTime; yield return null; } }
        var best = ideas.OrderByDescending(s => s.score).ElementAt(AlkkaRule.Dull(miss, Random.value, ideas.Count)); float Bell() => (Random.value + Random.value + Random.value - 1.5f) / .87f; best = AlkkaRule.Miss(best, Bell() * miss, Bell() * .12f); int fake = rule.all.Where(s => s.side == 1 && !s.off).OrderBy(_ => Random.value).First().id; float think = Random.Range(.5f, .9f), draw = Random.Range(.45f, .7f);
        for (t = 0; t < think + draw; t += Time.deltaTime) { float dt = Time.deltaTime; int id = t < think * .45f ? fake : best.id; var at = rule.all[id].p; float p = Mathf.SmoothStep(0, best.power, (t - think) / draw); him.Go(Bend(Sit_(1, at)), 3); him.See(W(On(at))); me.See(W(On(at))); Finger(him, 1, at, best.dir, p, dt); ring.Set(at, .0165f, new Color(1, 1, 1, .5f)); cam.Focus(On(at)); him.shake = p > .9f ? .01f : 0; yield return null; }
        him.shake = 0; Bare(); yield return Flick(1, best.id, best.dir, best.power);
    }

    // ── 튕기기 ──
    IEnumerator Flick(int w, int id, Vector2 dir, float pw)
    {
        phase = w + "치기"; var b = Body(w); var o = Body(1 - w); var at = rule.all[id].p; b.Face(6); if (w == 0) StartCoroutine(Snap(at, dir, pw)); var h0 = b.reach; for (float x = 0; x < (w == 0 ? .025f : .045f); x += Time.unscaledDeltaTime) { b.reach = Vector3.Lerp(h0, W(On(at - dir * .020f, .030f)), x / .045f); yield return null; }
        Snd("flick", .5f + .5f * pw, 1.25f); Snd("tok", .5f * pw, 1.2f); b.Kick(3, 24 * pw); Rumble(pw * .6f, .05f); rule.Shoot(id, dir, pw); float acc = 0, hush = 0; int seen = 0, fell = 0; bool first = true; pace = .75f; StartCoroutine(After(.05f, () => { StartCoroutine(Let(b, .15f)); b.Go(Acting.Squat, 5); Home(w); })); var drop = new List<(int id, Vector3 p, Vector3 v, int n)>(); hot = W(On(at)); if (w == 0) cam.To(On(at) - Flat(dir) * .27f + Vector3.up * .20f, On(at) + Flat(dir) * .15f, 46, .28f, .05f); else cam.To(new Vector3(-.46f, .32f, 0), new Vector3(.02f, 0, 0), 46, .3f, .10f); near = true;
        while (rule.Moving || drop.Any(d => d.n < 3) || hush < .25f)
        {
            float dt = Time.deltaTime; hush = rule.Moving ? 0 : hush + dt; acc += dt; while (acc >= AlkkaRule.Step) { acc -= AlkkaRule.Step; rule.Tick(); if (rule.hits.Count > seen && rule.hits[rule.hits.Count - 1].k > .40f && first) break; }
            for (; seen < rule.hits.Count; seen++)
            {
                var h = rule.hits[seen]; Snd("clack", .25f + .75f * h.k, 1.55f - .25f * h.k); if (h.k > .15f) { puffs.Spark(On(h.at, .008f), new Vector3(dir.x, .4f, dir.y), (int)(10 * h.k)); hot = W(On(h.at)); cam.Focus(On(h.at)); }
                if (h.k > .40f && first) { first = false; cam.Shake(.20f + .28f * h.k); cam.Punch(1.5f * h.k); Rumble(h.k, .09f); StartCoroutine(Shock(h.at, h.k)); pace = .04f; yield return new WaitForSecondsRealtime(.04f + .05f * h.k); pace = .22f; }
            }
            for (; fell < rule.fell.Count; fell++) { var s = rule.all[rule.fell[fell]]; drop.Add((s.id, On(s.p), new Vector3(s.v.x, .25f, s.v.y), 0)); hot = W(On(s.p)); cam.Focus(On(s.p)); pace = Mathf.Min(pace, .30f); Snd("gust", .25f, 1.6f); Count(); }
            for (int i = 0; i < drop.Count; i++) { var d = drop[i]; if (d.n >= 3) continue; d.v.y -= 9.8f * dt; d.p += d.v * dt; if (d.p.y < Ground + .0045f) { d.p.y = Ground + .0045f; d.v = new Vector3(d.v.x * .5f, -d.v.y * .38f, d.v.z * .5f); if (++d.n == 1) { Snd("clack", .45f, 1.15f); puffs.Dust(new Vector2(d.p.x, d.p.z), .06f, 2); } else Snd("tok", .2f, 1.6f); } drop[i] = d; stone[d.id].localPosition = d.p; stone[d.id].localRotation *= Quaternion.Euler(d.n < 3 ? 500 * dt : 0, 0, 260 * dt); if (d.n >= 3) stone[d.id].localRotation = Quaternion.identity; }
            foreach (var s in rule.all) if (!s.off) stone[s.id].localPosition = On(s.p); pace = Mathf.MoveTowards(pace, 1, Time.unscaledDeltaTime * 1.1f); yield return null;
        }
        pace = 1; near = false; step[0] = step[1] = 0; int own = rule.Fell(w), foe = rule.Fell(1 - w); last = $"{(w == 0 ? "나 " + how : "덕배")} 세기 {pw:0.00}, 떨군 알 {foe}, 제 알 {own}, 남은 알 {rule.Left(0)}:{rule.Left(1)}"; phase = foe > 0 || own > 0 ? "떨어짐" : "안 떨어짐"; Count(); rule.turn = 1 - w;
        if (foe > 0 && own > 0) hud.Big("논개!", 1.0f, Pale); else if (foe > 1) hud.Big(foe == 2 ? "일타이득!" : "일타" + (foe == 3 ? "삼" : foe == 4 ? "사" : "오") + "득!", 1.1f, Gold); else if (own > 0) hud.Big("꽥!", .9f, Pale); else if (foe == 1) hud.Big("딱!", .7f, w == 0 ? Gold : Cream);
        if (foe > 0 || own > 0) { cam.To(new Vector3(-.52f, .40f, 0), new Vector3(.30f, .20f, 0), 50, .45f, .10f); bool good = foe > own; b.Face(good ? 2 : 4); o.Face(good ? foe > 1 ? 3 : 4 : 2); b.Go(good ? Up : Acting.Squat, 3, .6f); if (good) Snd(w == 0 ? "win" : "lose", .35f, 1.1f); }
        if (foe > 0 && own > 0) Say(1, w == 0 ? "야, 니 알도 같이 갔다." : "에이, 같이 떨어졌네."); else if (foe > 1) { if (w == 0) Say(0, "봤냐? 한 번에 " + (foe == 2 ? "두" : "세") + " 알!", "이게 바로 일타이득!"); else Say(1, "으하하, 일타이득!", "손가락이 막 알아서 가네."); }
        else if (foe == 1) { if (w == 0) Say(0, "맞았다!", "하나 갔다!", "좋았어."); else Say(1, "딱 맞았다.", "하나 잘 가고.", "봤지? 각도가 중요해."); } else if (own > 0) { if (w == 0) Say(1, "크크, 혼자 떨어졌다.", "꽥 했다, 꽥!"); else Say(1, "아, 너무 셌다.", "손톱이 길어서 그래."); } else { if (w == 0) Say(1, "어디다 치냐.", "살살 치네.", "바람만 불었다."); else Say(1, "이건 자리 잡은 거야.", "일부러 그랬어.", "아깝다."); }
        yield return new WaitForSeconds(foe > 1 ? 1.4f : foe > 0 || own > 0 ? 1.0f : .55f); if (!rule.Over) { b.Go(Acting.Squat); me.Face(0); him.Face(0); }
    }
    static readonly Acting.Pose Up = new Acting.Pose().Hip(0, -.290f, -.05f, 4).Back(2, 0, 0, 0, 0, 0).Head(-10).Hand(.20f, .86f, .10f, -.20f, .86f, .10f).Elbow(2.1f, 2.1f, 0, 0).Foot(.045f, 0, .015f, -.045f, 0, .015f).Tip(0, 0, 16, -16);
    IEnumerator Shock(Vector2 at, float k) { for (float t = 0; t < .22f; t += Time.unscaledDeltaTime) { float u = t / .22f, e = 1 - (1 - u) * (1 - u); ring.Set(at, Mathf.Lerp(.010f, .035f + .035f * k, e), new Color(1, 1, 1, .85f * (1 - u))); yield return null; } ring.Hide(); }

    // 몰래 손가락으로 하나 밀어 버리기. 들키면 내 알을 하나 뺏김
    IEnumerator Nudge(bool seen)
    {
        phase = "밀기"; sneaks++; int w = seen ? 0 : 1; float Rim(AlkkaRule.Stone s) => Mathf.Min(AlkkaRule.Hx - Mathf.Abs(s.p.x), AlkkaRule.Hz - Mathf.Abs(s.p.y)); var s1 = rule.all.Where(s => s.side == 1 && !s.off).OrderBy(Rim).First(); Sit_(0, s1.p); me.Go(Reach_, 3.4f, .8f); me.Face(5); me.See(W(On(s1.p))); cam.Focus(On(s1.p)); if (!seen) cam.To(new Vector3(-.26f, .33f, 0), new Vector3(.20f, .04f, 0), 52, .28f, .10f); var from = point; son.bend = 4; for (float x = 0; x < .28f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .28f); son.Put(W(On(Vector2.Lerp(from, s1.p - Vector2.right * .018f, u), .010f + .03f * Mathf.Sin(u * Mathf.PI))), Wd(From(s1.p)), Son.Point, -26, 10, Son.Point); yield return null; }
        if (!seen) { yield return Off(s1, me); son.Hide(); StartCoroutine(Let(me)); me.Go(Acting.Squat); me.Face(0); Home(0); him.See(W(Vector3.zero)); last = "몰래 밀기"; Count(); yield return new WaitForSeconds(.3f); if (Random.value < .55f) { him.Face(5); Say(1, "어? 내 알 네 개였나?", "뭐야, 하나 어디 갔어?", "바람이 세네."); yield return new WaitForSeconds(1.2f); } rule.turn = 1; yield break; }
        phase = "걸림"; Eye(false); hud.Big("반칙!", 1.1f, Gold); Snd("desk", .8f); him.Go(Point_, 4, .6f); him.Face(6); him.See(me.Head.position); me.Face(3); StartCoroutine(Let(me)); me.Go(Acting.Squat); Home(0); cam.To(new Vector3(0, .82f, -1.62f), new Vector3(0, .28f, 0), 38, 0); cam.Shake(.5f); yield return new WaitForSeconds(.4f); Say(1, "야! 손으로 미는 게 어딨어! 반칙!", "너 방금 밀었지! 다 봤어!"); yield return new WaitForSeconds(1.7f); me.Face(4); Say(0, "먼지 턴 건데...", "만져만 본 거야."); yield return new WaitForSeconds(1.1f); Say(1, "벌로 니 알 하나 뺀다."); var s0 = rule.all.Where(s => s.side == 0 && !s.off).OrderBy(Rim).First(); Sit_(1, s0.p); him.Go(Reach_, 3); yield return Reach(him, W(On(s0.p, .04f) + new Vector3(.03f, 0, 0)), .3f); yield return Off(s0, him); StartCoroutine(Let(him)); Home(1); him.Go(Acting.Squat); him.Face(2); Count(); last = "밀다가 걸림"; yield return new WaitForSeconds(.6f); him.Face(0); me.Face(0); rule.turn = 1;
    }
    IEnumerator Off(AlkkaRule.Stone s, Acting b)
    {
        float ex = AlkkaRule.Hx - Mathf.Abs(s.p.x), ez = AlkkaRule.Hz - Mathf.Abs(s.p.y); var to = ex < ez ? new Vector2(Mathf.Sign(s.p.x) * (AlkkaRule.Hx + .012f), s.p.y) : new Vector2(s.p.x, Mathf.Sign(s.p.y) * (AlkkaRule.Hz + .012f)); var a = s.p; Snd("scrape", .25f, 1.8f); for (float x = 0; x < .3f; x += Time.deltaTime) { float u = x / .3f; s.p = Vector2.Lerp(a, to, u * u); stone[s.id].localPosition = On(s.p); b.reach = W(On(s.p, .035f) - On((to - a).normalized * .02f, 0)); if (b == me && fp) son.Put(W(On(s.p - (to - a).normalized * .012f, .008f)), Wd(From(s.p)), Son.Point, -26, 10, Son.Point); yield return null; }
        s.off = true; s.v = Vector2.zero; var d = (to - a).normalized; yield return Fly(stone[s.id], new Vector3(to.x + d.x * .05f, Ground + .0045f, to.y + d.y * .05f), .24f, .01f); Snd("clack", .3f, 1.2f);
    }
    static readonly Acting.Pose Point_ = new Acting.Pose().Hip(0, -.300f, .02f, 12, -10).Back(6, -8, 0, 6, -10, 0).Head(-4).Hand(.04f, .60f, .42f, -.10f, .36f, .22f).Elbow(.8f, 1.4f, .2f, .1f).Foot(.045f, 0, .015f, -.045f, 0, .015f).Tip(0, 0, 16, -16);

    IEnumerator Finish(int w)
    {
        phase = "끝남"; games++; Home(0); Home(1); Eye(false); cam.To(new Vector3(0, .84f, -1.80f), new Vector3(0, .36f, 0), 38, 0); miss = Mathf.Clamp(miss + (w == 0 ? -.6f : w == 1 ? .4f : 0), 1.5f, 5); step[0] = step[1] = 0; if (w < 0) { hud.Big("비겼다", 1.8f, Cream); Snd("ting", .6f); Say(1, "둘 다 없네? 다시 해, 다시."); yield return new WaitForSeconds(2); yield break; }
        var b = Body(w); var o = Body(1 - w); hud.Big(w == 0 ? "이겼다!" : "졌다", 2, w == 0 ? Gold : Pale); Snd(w == 0 ? "win" : "lose", .8f); b.Go(Acting.Cheer, 3, .5f); b.Face(2); o.Go(Acting.Sulk); o.Face(4); b.See(o.Head.position); o.See(b.Head.position); StartCoroutine(Hop(b, 3)); for (int i = 0; i < 3; i++) { puffs.Bits(new Vector2(Random.Range(-.2f, .2f), 0), 12); yield return new WaitForSeconds(.45f); }
        int left = rule.Left(w); if (w == 0) Say(1, left > 3 ? "야, 너 집에서 연습했지?" : "아, 한 알만 더 있었어도.", "내일 우리 아빠 바둑알로 하자. 그건 무거워."); else Say(1, "동네에서 내가 제일 잘해.", "손가락 힘 좀 길러라."); yield return new WaitForSeconds(1.5f);
    }
    protected override void Clean() { if (icons != null) { hud.icons = icons; icons = null; } Bare(); Wipe(); Eye(false); held = down = false; rule = null; near = false; me.shake = him.shake = 0; for (int w = 0; w < 2; w++) { Home(w); ang[w] = angTo[w]; angV[w] = 0; } var h = Stand_(1); foot[1] = new Vector3(h.x, foot[1].y, h.z); him.transform.SetPositionAndRotation(W(foot[1]), Quaternion.Euler(0, stage.eulerAngles.y + Turn(1), 0)); }
}
