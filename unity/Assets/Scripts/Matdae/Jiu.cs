using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 지우개 따먹기. 책상에 마주 앉아 지우개를 하나씩 걸고, 꼬리를 눌러 튕겨서 상대 지우개 위에 올라타면 따먹음. 책상 밖으로 떨어져도 짐
// 규칙이랑 물리는 JiuRule. 판(stage)은 책상 윗면 한가운데
public class Jiu : Duel
{
    public Material rubberMat; public Mesh[] parts; public Transform chair0, chair1; public Sprite[] marks; Sprite[] icons; public JiuRule rule; readonly Transform[] thing = new Transform[JiuRule.Kinds]; readonly List<int>[] own = { new List<int>(), new List<int>() }, won = { new List<int>(), new List<int>() }; readonly int[] kind = new int[2]; Ring ring; readonly Ring[] dot = new Ring[6]; Vector3 c0; public const int Goal = 3;
    [HideInInspector] public Vector2 aim; [HideInInspector] public float dist, hold; [HideInInspector] public int way, sneaks; [HideInInspector] public string last = "";

    protected override string[] Hello => new[] { "지우개 있지? 따먹기 하자." }; protected override string[] Again => new[] { "내 지우개 내놔라. 한 판 더.", "또 할래? 앉아." };
    protected override Acting.Pose Rest => Hak.Idle_; protected override Vector3? Via(Vector3 from) => new Vector3(-stand, 0, -.62f); protected override Vector3[] HisWay(Vector3 from) => new[] { new Vector3(stand + .02f, 0, -.55f) };
    protected override void Start() { ring = new Ring(stage, ringMat, (x, z) => .0015f, 1); for (int i = 0; i < dot.Length; i++) dot[i] = new Ring(stage, ringMat, (x, z) => .002f, 2); base.Start(); c0 = chair0.localPosition; for (int k = 0; k < JiuRule.Kinds; k++) { var o = new GameObject("지우개" + k); o.transform.SetParent(stage, false); var m = new GameObject("모양"); m.transform.SetParent(o.transform, false); m.AddComponent<MeshFilter>().sharedMesh = parts.First(p => p.name == "jk" + k); m.AddComponent<MeshRenderer>().sharedMaterial = rubberMat; thing[k] = o.transform; } Deal(); }
    void Deal() { var q = Enumerable.Range(0, JiuRule.Kinds).OrderBy(_ => Random.value).ToList(); for (int w = 0; w < 2; w++) { own[w].Clear(); won[w].Clear(); own[w].AddRange(q.Skip(w * 3).Take(3)); } Rack(true); }
    // 안 쓰는 지우개는 옆 책상에 늘어놓음
    Vector3 Spot(int w, int i, int k) => new Vector3((w == 0 ? -1 : 1) * (.035f + i / 2 * .056f), JiuRule.Size[k].y / 2 + .001f, .400f + (i % 2) * .080f); static readonly Quaternion Lie = Quaternion.Euler(0, 90, 0);
    void Rack(bool now) { for (int w = 0; w < 2; w++) for (int i = 0; i < own[w].Count; i++) { int k = own[w][i]; if (now) { thing[k].localPosition = Spot(w, i, k); thing[k].localRotation = Lie; } else if (!(rule != null && phase != "점수" && rule.put[w] != null && kind[w] == k)) StartCoroutine(Fly(thing[k], Spot(w, i, k), Lie, .3f, .05f)); } }
    IEnumerator Fly(Transform t, Vector3 b, Quaternion r, float sec, float high) { var a = t.localPosition; var q = t.localRotation; for (float x = 0; x < sec; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / sec); t.localPosition = Vector3.Lerp(a, b, u) + Vector3.up * high * 4 * u * (1 - u); t.localRotation = Quaternion.Slerp(q, r, u); yield return null; } t.localPosition = b; t.localRotation = r; }

    static readonly Acting.Pose Lap = Hak.Sit(9, .55f, .13f), Bow = Hak.Sit(20, .55f, .13f);      // 손은 무릎에. 책상 위 지우개를 안 가리게
    bool near;
    protected override void Keep()
    {
        if (phase == "고르기") { foreach (int k in own[0]) Dot(thing[k].position, .05f, .80f); return; }
        if (near) { for (int w = 0; w < 2; w++) if (thing[kind[w]].localPosition.y > -.1f) Dot(thing[kind[w]].position, .05f, .72f); return; }
        if (phase.EndsWith("겨누기")) { for (int w = 0; w < 2; w++) Dot(W(rule.put[w].p), .07f, .62f); return; } Who(0); Who(1); for (int i = 0; i < 4; i++) Add(W(new Vector3((i % 2 * 2 - 1) * .18f, 0, (i / 2 * 2 - 1) * .20f)), .70f);
    }

    protected override IEnumerator Play()
    {
        phase = "앉기"; var w0 = foot[0]; cam.To(new Vector3(.02f, .62f, -1.55f), new Vector3(0, .20f, 0), 40, .9f); Snd("scrape", .5f, .6f); me.Go(Hak.Idle_, 2.4f, .85f); for (float x = 0; x < .55f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .55f); foot[0] = Vector3.Lerp(w0, new Vector3(-stand, w0.y, 0), u); chair0.localPosition = c0 + Vector3.left * .16f * Mathf.Sin(u * Mathf.PI); yield return null; } foot[0] = new Vector3(-stand, w0.y, 0); chair0.localPosition = c0; Snd("press", .4f); if (hud.icons != marks) { icons = hud.icons; hud.icons = marks; }
        while (true)
        {
            Deal(); Count(); int first = Random.Range(0, 2); me.Face(0); him.Face(0); if (!met) { Say(1, "올라타야 따먹는 거다. 걸치면 안 쳐."); met = true; yield return new WaitForSeconds(1.7f); }
            while (won[0].Count < Goal && won[1].Count < Goal) { yield return Round(first); first = 1 - lastWin; }
            yield return Finish(won[0].Count >= Goal ? 0 : 1); phase = "끝"; talk.Hint("E", "한 판 더", "Esc", "그만하기"); while (!Pad.Use) yield return null; talk.Hint();
        }
    }
    int lastWin; public int Won(int w) => won[w].Count; void Count() { for (int s = 0; s < 2; s++) { int w = s; hud.Set(s, Goal, 0, i => new Color(1, 1, 1, i < won[w].Count ? 1 : .24f), 78, i => i < won[w].Count ? won[w][i] : 1); } }

    IEnumerator Round(int first)
    {
        // 낼 지우개 고르기
        phase = "고르기"; near = false; me.Go(Lap); him.Go(Lap); me.Face(0); him.Face(0); cam.To(new Vector3(.12f, .30f, -.46f), new Vector3(-.02f, .02f, -.05f), 38, .7f, .4f); yield return new WaitForSeconds(.35f); talk.Hint("마우스", "지우개 고르기", "왼쪽 단추", "내기"); me.grip++; me.reach = me.Palm; var mine = own[0];
        yield return Pick(mine.Count, Mathf.Min(1, mine.Count - 1), .12f, (at, dt) => { for (int i = 0; i < mine.Count; i++) { var t = thing[mine[i]]; t.localPosition = Vector3.Lerp(t.localPosition, new Vector3((i - (mine.Count - 1) / 2f) * .066f - .02f, JiuRule.Size[mine[i]].y / 2 + .001f, -.06f) + Vector3.up * (i == at ? .035f : 0), 1 - Mathf.Exp(-14 * dt)); t.localRotation = Quaternion.Slerp(t.localRotation, i == at ? Quaternion.Euler(-18, 90 + 26 * Mathf.Sin(Time.time * 2.2f), 0) : Lie, 1 - Mathf.Exp(-10 * dt)); } var p = thing[mine[at]].localPosition; me.reach = Vector3.Lerp(me.reach, W(p + new Vector3(-.03f, .05f, -.05f)), 1 - Mathf.Exp(-10 * dt)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 3.5f); me.See(W(p)); him.See(W(p)); cam.Focus(p); }, at => hud.Tag(JiuRule.Names[mine[at]], JiuRule.Says[mine[at]]));
        kind[0] = mine[picked]; for (int i = 0; i < mine.Count; i++) if (i != picked) StartCoroutine(Fly(thing[mine[i]], Spot(0, i, mine[i]), Lie, .35f, .06f)); kind[1] = own[1][Random.Range(0, own[1].Count)]; hud.Tag(); talk.Hint(); rule?.Dispose(); rule = JiuRule.Make((uint)Random.Range(1, int.MaxValue)); rule.Lay(kind[0], kind[1]); rule.turn = first; phase = "내기"; cam.To(new Vector3(.02f, .52f, -1.10f), new Vector3(0, .12f, 0), 40, .6f);
        for (int w = 0; w < 2; w++) { var b = Body(w); var t = thing[kind[w]]; var p = rule.put[w]; StartCoroutine(Fly(t, p.p, p.q, .34f, .09f)); for (float x = 0; x < .34f; x += Time.deltaTime) { b.grip++; b.reachW = Mathf.MoveTowards(b.reachW, 1, Time.deltaTime * 6); b.reach = t.position + Vector3.up * .05f; b.See(t.position); yield return null; } Snd("press", .6f, 1.2f); Snd("tok", .4f, .9f); cam.Shake(.12f); StartCoroutine(Let(b)); }
        Say(1, kind[1] == 0 ? "내 건 왕지우개다. 덤벼." : kind[1] == 2 ? "이거 딸기 냄새 나는 거다. 아끼는 건데." : kind[1] == 4 ? "작다고 무시하지 마라." : "이걸로 간다."); yield return new WaitForSeconds(.5f); hud.Big(first == 0 ? "나부터!" : "덕배부터!", .8f); yield return new WaitForSeconds(.8f);
        int win = -1; for (int n = 0; win < 0 && n < 40; n++) { won_ = -1; yield return Turn(rule.turn); win = won_; } if (win < 0) win = Random.Range(0, 2); yield return Take(win);
    }
    int won_;

    // ── 치는 차례 ── 0은 꼬리를 눌러 튕기기, 1은 손톱으로 밀어 치기
    static readonly string[] Ways = { "눌러 튕기기", "밀어 치기" }, WaySay = { "폴짝 뛰어서 올라탐", "낮게 미끄러져서 밀어 버림. 세면 나도 떨어짐" };
    static float Swing(float t) { const float A = .035f, B = .44f, S = .40f; float d = Mathf.PingPong(t * S, B - A); return A + d; }      // 누르고 있으면 동그라미가 앞으로 나갔다가 돌아옴
    void Dots(Vector2 at, Vector2 d, Color c) { for (int i = 0; i < dot.Length; i++) dot[i].Set(at + d * (.050f + .024f * i), .0070f, new Color(c.r, c.g, c.b, .85f - .11f * i)); }
    void Bare() { ring.Hide(); foreach (var d in dot) d.Hide(); }
    void Thumb(Acting b, int w, Vector2 d, float press, float dt) { var p = rule.put[w]; var tail = p.p + new Vector3(-d.x, 0, -d.y) * JiuRule.Size[kind[w]].x * .42f; var to = W(tail + Vector3.up * (JiuRule.Size[kind[w]].y / 2 + .036f - .012f * press) - new Vector3(d.x, 0, d.y) * .022f); b.grip++; b.reach = Vector3.Lerp(b.reachW < .05f ? b.Palm : b.reach, to, 1 - Mathf.Exp(-14 * dt)); b.reachW = Mathf.MoveTowards(b.reachW, 1, dt * 5); }
    Vector2 F(Vector3 v) => new Vector2(v.x, v.z);
    IEnumerator Turn(int w)
    {
        phase = w + "겨누기"; near = false; var b = Body(w); var o = Body(1 - w); var from = F(rule.put[w].p); var foe = F(rule.put[1 - w].p); hold = 0; dist = 0; b.Face(5); o.Face(0); b.Go(Bow); o.Go(Lap); float t = 0, awayT = Random.Range(2.4f, 4.5f); bool armed = false, away = false, over = false; int shown = -1; aim = foe + new Vector2(0, Random.Range(-.05f, .05f)); JiuRule.Shot plan = default; float ea = 0, ed = 0, think = Random.Range(.7f, 1.1f);
        cam.To(new Vector3(w == 0 ? .07f : -.07f, .36f, -.42f), new Vector3(0, .01f, .0f), 40, .6f, .5f); if (w == 0) talk.Hint("마우스", "겨누기", "왼쪽 단추", "꾹 눌렀다 떼기", "휠", "치는 법 바꾸기");
        if (w == 1) { float Bell() => (Random.value + Random.value + Random.value - 1.5f) / .87f; plan.score = -9; for (int i = 0; i < 12; i++) { var s = rule.Idea(1, i); if (s.score > plan.score) plan = s; if (i % 3 == 2) yield return null; } way = plan.way; ea = Bell() * 3.2f; ed = Bell() * .015f; }
        while (true)
        {
            float dt = Time.deltaTime; t += dt; Vector2 d; bool fire = false;
            if (w == 0)
            {
                if (hold <= 0) { aim += Pad.Aim(dt) * .8f; aim = new Vector2(Mathf.Clamp(aim.x, -.24f, .24f), Mathf.Clamp(aim.y, -.34f, .34f)); if ((aim - from).magnitude < .06f) aim = from + (aim - from).normalized * .06f; int g = Pad.Wheel; if (g != 0) { way = 1 - way; Snd("fold", .3f, 1.3f); } if (shown != way) { shown = way; hud.Tag(Ways[way], WaySay[way]); } } d = (aim - from).normalized;
                if (!Held) { if (hold > .06f) fire = true; armed = true; if (!fire) hold = 0; } else if (armed) { hold += dt; hud.Tag(); shown = -1; }
                awayT -= dt; if (awayT < 0) { away = !away; awayT = away ? Random.Range(1.8f, 2.6f) : Random.Range(3.5f, 6); if (away) { him.See(W(new Vector3(.9f, .5f, 1.8f))); if (!Talking(1)) Say(1, "어, 종 쳤나?", "급식 뭐 나오지?", "저기 새 앉았다.", "선생님 오나?"); } }
                if (!away) him.See(W(new Vector3(from.x, .02f, from.y))); if (hold <= 0 && away) talk.Mark(W(new Vector3(foe.x, .06f, foe.y)), "R", "무릎으로 책상 툭"); if (Pad.Sneak && hold <= 0 && t > .3f) { Bare(); hud.Tag(); talk.Hint(); yield return Knee(!away); yield break; }
            }
            else { d = Quaternion.Euler(0, 0, ea) * plan.dir; if (t > think) { hold += dt * 1.1f; if (Swing(hold) >= plan.dist + ed) fire = true; } o.See(W(new Vector3(from.x, .02f, from.y))); }
            dist = hold > 0 ? Swing(hold) : 0; var at = from + d * dist; bool on = hold > 0 && (at - foe).magnitude < .018f; if (on != over) { over = on; if (on) Snd("ting", w == 0 ? .4f : .2f, 1.2f); } if (hold > 0) { for (int i = 0; i < dot.Length; i++) dot[i].Hide(); ring.Set(at, way == 0 ? .021f : .015f, on ? new Color(1, .86f, .25f, 1) : new Color(1, 1, 1, w == 0 ? .95f : .5f)); } else { ring.Hide(); Dots(from, d, new Color(1, 1, 1, 1) * (w == 0 ? 1 : .5f)); }
            float p = Mathf.Clamp01(hold / .5f); Thumb(b, w, d, p, dt); b.See(W(new Vector3(foe.x, 0, foe.y))); b.Face(hold > 0 ? 6 : 5); b.shake = hold > 1 ? .008f : 0; cam.Near(p * .5f); cam.Focus(new Vector3((from.x + foe.x) / 2, 0, (from.y + foe.y) / 2)); if (fire) { b.shake = 0; Bare(); hud.Tag(); talk.Hint(); cam.Near(0); yield return Shoot(w, d, dist, way); yield break; } yield return null;
        }
    }

    IEnumerator Shoot(int w, Vector2 d, float far, int how)
    {
        phase = w + "치기"; var b = Body(w); var o = Body(1 - w); if (how < 2) { var h = b.reach; for (float x = 0; x < .05f; x += Time.unscaledDeltaTime) { b.reach = h + Vector3.down * .022f * (x / .05f) + stage.TransformDirection(new Vector3(-d.x, 0, -d.y)) * (how == 0 ? .012f : -.02f) * (x / .05f); yield return null; } Snd(how == 0 ? "flick" : "slap", .7f, how == 0 ? 1.0f : 1.4f); Snd("press", .5f, 1.4f); b.Kick(3, 22); b.Go(Lap, 5); StartCoroutine(After(.04f, () => StartCoroutine(Let(b, .14f)))); }
        var a = rule.put[w].p; var e = rule.put[1 - w].p; var r = rule.Play(w, d, far, how, rule.Next()); int win = r.Winner(w); near = true; float t = 0; int k = 0; bool slow = false, close = false; pace = 1; var mid = (a + e) / 2; cam.To(new Vector3(mid.x + (w == 0 ? .10f : -.10f), .26f, mid.z - .42f), new Vector3(mid.x, .02f, mid.z), 40, .25f, .4f); var gone = new bool[2];
        while (t < r.Sec - JiuRule.Dt)
        {
            float f = t / JiuRule.Dt; int i = Mathf.Min((int)f, r.p[0].Count - 2); float u = Mathf.Clamp01(f - i); for (int s = 0; s < 2; s++) { var q = thing[kind[s]]; q.localPosition = Vector3.Lerp(r.p[s][i], r.p[s][i + 1], u); q.localRotation = Quaternion.Slerp(r.q[s][i], r.q[s][i + 1], u); if (!gone[s] && q.localPosition.y < -.03f) { gone[s] = true; pace = .30f; Snd("gust", .4f, 1.5f); hud.Big("떨어졌다!", .9f, s == 1 ? Gold : Pale); } }
            var ps = thing[kind[w]].localPosition; var po = thing[kind[1 - w]].localPosition; float gap = new Vector2(ps.x - po.x, ps.z - po.z).magnitude; if (!close && how == 0 && gap < .055f && ps.y > .014f) { close = true; pace = .20f; cam.Focus(po); cam.To(new Vector3(po.x + (w == 0 ? .07f : -.07f), .15f, po.z - .34f), new Vector3(po.x, .012f, po.z), 38, .16f, .3f); } else if (!close) cam.Focus(ps); b.See(W(ps)); o.See(W(ps));
            for (; k < r.knocks.Count && r.knocks[k].t <= t; k++) { var n = r.knocks[k]; bool floor = r.p[n.who][Mathf.Min((int)(n.t / JiuRule.Dt), r.p[n.who].Count - 1)].y < -.3f; Snd(n.each ? "press" : floor ? "tok" : "tok", (n.each ? .55f : .35f) * (.4f + n.k), n.each ? .85f : 1.25f); if (n.each) Snd("boing", .10f * n.k, 1.8f); if (n.k > .25f && !floor) { var at = thing[kind[n.who]].localPosition; puffs.Dust(new Vector2(at.x, at.z), .06f, 2); cam.Shake(.10f + .25f * n.k); if (n.each && !slow) { slow = true; cam.Punch(1.0f); Rumble(.7f, .07f); } } }
            t += Time.deltaTime; pace = Mathf.MoveTowards(pace, slow ? 1.7f : 1, Time.unscaledDeltaTime * (slow ? 1.5f : close ? .55f : 1.2f)); yield return null;
        }
        for (int s = 0; s < 2; s++) { thing[kind[s]].localPosition = rule.put[s].p; thing[kind[s]].localRotation = rule.put[s].q; } pace = 1; rule.shots++; rule.turn = 1 - w; last = $"{(w == 0 ? "나" : "덕배")} {(how == 2 ? "무릎" : Ways[how])} {far * 100:0}cm: {(win < 0 ? r.lean >= 0 ? "걸침" : "안 끝남" : r.top >= 0 ? "올라탐" : "떨어짐")} -> {win}"; won_ = win; phase = win >= 0 ? "끝장" : r.lean >= 0 ? "걸침" : "안 끝남";
        if (win >= 0) { if (r.top >= 0) { hud.Big("올라탔다!", 1.1f, win == 0 ? Gold : Pale); Snd("ttakbig", .6f, 1.2f); cam.Punch(1.4f); yield return new WaitForSeconds(.75f); } near = false; yield break; }
        near = false; cam.To(new Vector3(.02f, .52f, -1.18f), new Vector3(0, .14f, 0), 40, .45f); if (r.lean >= 0) { hud.Big("걸쳤다!", .8f, Cream); b.Face(4); if (w == 0) Say(1, "걸친 건 무효!", "반만 올라갔다. 안 쳐."); else Say(1, "아, 다 왔는데!", "이거 올라간 거 아니냐? 아니야? 알았어."); yield return new WaitForSeconds(1.0f); } else { if (w == 0) Say(1, "어디로 가냐.", "넘어갔네, 넘어갔어.", "아직 멀었다."); else Say(1, "손이 미끄러졌어.", "지우개가 말을 안 듣네.", "아깝다."); yield return new WaitForSeconds(.6f); }
    }

    // 몰래 무릎으로 책상 밑을 침. 안 들키면 상대 지우개가 튀어 나감
    IEnumerator Knee(bool seen)
    {
        sneaks++; phase = "무릎"; StartCoroutine(Let(me)); me.Face(6); me.Go(Hak.Back_, 4, .7f); yield return new WaitForSeconds(.22f); Snd("desk", .7f, .8f); me.Kick(1, 1.6f); cam.Shake(.6f); if (!seen) { yield return Shoot(0, Vector2.right, .1f, 2); him.See(W(Vector3.zero)); if (won_ < 0) { me.Face(0); if (Random.value < .5f) { him.Face(5); Say(1, "어? 지진 났나?", "방금 책상 움직였는데?"); yield return new WaitForSeconds(1); } } yield break; }
        phase = "걸림"; hud.Big("반칙!", 1.1f, Gold); him.Go(Hak.Accuse, 4, .6f); him.Face(6); him.See(me.Head.position); me.Face(3); me.Go(Lap, 4, .3f); cam.To(new Vector3(0, .50f, -1.45f), new Vector3(0, .26f, 0), 38, .22f); yield return new WaitForSeconds(.4f); Say(1, "야! 책상 찼지! 반칙!", "무릎으로 치는 거 다 보였거든!"); yield return new WaitForSeconds(1.8f); me.Face(4); Say(0, "다리가 저려서...", "모르고 닿은 거야."); yield return new WaitForSeconds(1.2f); Say(1, "내가 두 번 친다."); yield return new WaitForSeconds(.7f); him.Face(0); me.Face(0); last = "무릎 쓰다 걸림"; yield return Turn(1); if (won_ < 0) rule.turn = 1;
    }

    // 이긴 사람이 상대 지우개를 가져감
    IEnumerator Take(int w)
    {
        phase = "점수"; lastWin = w; var b = Body(w); var o = Body(1 - w); int k = kind[1 - w]; own[1 - w].Remove(k); own[w].Add(k); won[w].Add(k); Count(); cam.To(new Vector3(.02f, .54f, -1.36f), new Vector3(0, .20f, 0), 40, .5f); Snd(w == 0 ? "win" : "lose", .5f); b.Go(Hak.Yay, 3, .6f); b.Face(2); o.Go(Hak.Droop); o.Face(won[w].Count > 1 ? 3 : 4); if (w == 0) Say(0, "이거 이제 내 거!", "땄다!", "잘 쓸게."); else Say(1, "으하하, 내 거다!", "고맙다, 잘 지워지겠네.", "이걸로 수학 숙제 한다."); yield return new WaitForSeconds(1.0f);
        b.Go(Hak.Eager); if (thing[k].localPosition.y < -.1f) { o.Go(Hak.Sit(34, .5f, .3f)); yield return new WaitForSeconds(.4f); thing[k].localPosition = new Vector3((w == 0 ? 1 : -1) * .16f, .05f, 0); o.Go(Hak.Idle_); } yield return Reach(b, thing[k].position + Vector3.up * .04f, .22f); int at = own[w].Count - 1; StartCoroutine(Fly(thing[k], Spot(w, at, k), Lie, .4f, .10f)); for (float x = 0; x < .3f; x += Time.deltaTime) { b.reach = thing[k].position + Vector3.up * .04f; yield return null; } StartCoroutine(Let(b)); if (thing[kind[w]].localPosition.y < -.1f) thing[kind[w]].localPosition = new Vector3(0, .05f, .1f); Rack(false); Snd("tok", .4f); if (won[1 - w].Count + won[w].Count < 5 && won[w].Count < Goal) { if (w == 0) Say(1, "야, 그거 내가 제일 아끼던 건데.", "다음 건 안 뺏긴다."); else Say(0, "아, 내 지우개...", "다음엔 내가 딴다."); } yield return new WaitForSeconds(.8f); b.Go(Hak.Idle_); o.Go(Hak.Idle_); b.Face(0); o.Face(0); yield return new WaitForSeconds(.2f);
    }

    IEnumerator Finish(int w)
    {
        phase = "끝남"; near = false; cam.To(new Vector3(.02f, .56f, -1.50f), new Vector3(0, .24f, 0), 39, .6f); var b = Body(w); var o = Body(1 - w); hud.Big(w == 0 ? "이겼다!" : "졌다", 2, w == 0 ? Gold : Pale); Snd(w == 0 ? "win" : "lose", .8f); b.Go(Hak.Yay, 3, .5f); b.Face(2); o.Go(Hak.Droop); o.Face(4); b.See(o.Head.position); o.See(b.Head.position); for (int i = 0; i < 3; i++) { puffs.Bits(new Vector2(Random.Range(-.2f, .2f), 0), 12); yield return new WaitForSeconds(.45f); }
        if (w == 0) Say(1, "나 이제 뭘로 지우냐.", "반만 잘라서 돌려주면 안 되냐?"); else Say(1, "지우개 부자 됐다.", "필요하면 말해. 빌려줄게."); yield return new WaitForSeconds(1.6f);
    }
    protected override void Clean() { if (icons != null) { hud.icons = icons; icons = null; } rule?.Dispose(); rule = null; Bare(); near = false; me.shake = him.shake = 0; chair0.localPosition = c0; Deal(); }
    void OnDestroy() => rule?.Dispose();
}
