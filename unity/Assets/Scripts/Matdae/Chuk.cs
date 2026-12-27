using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 손가락 축구. 동전 셋을 하나씩 튕겨서 나머지 둘 사이로 보내며 몰고 가다가 지우개 골대에 넣음. 다섯 번 안에. 세 골 먼저
// 공격: 마우스로 동전 고르고, 누른 채 앞으로 탁. 가까이 몰고 갈수록 넣기 쉬운데 튕길 때마다 삐끗할 수 있음
// 수비: 손가락 하나가 골키퍼. 마우스 좌우 그대로 움직임. 덕배 손가락이 보는 쪽을 읽고 막음. 막바지에 틀 때도 있음
public class Chuk : Chaek
{
    public Material rubberMat; public Mesh[] gum; public static float hard = .3f; readonly ChukRule r = new ChukRule(); readonly Transform[] coin = new Transform[3]; readonly float[] spin = new float[3]; Ring ring; readonly Ring[] dot = new Ring[6]; Vector2 cursor; float yaw, hooked; string how = ""; int passes, saves, near_; readonly float[] kv = new float[2]; Vector2 aim = Vector2.right; float react; bool shot_; readonly Queue<(float t, float z)> read = new Queue<(float, float)>(); float readZ;
    protected override string[] Hello => new[] { "동전 세 개 있어? 손가락 축구 하자.", "손가락 축구 할래? 지우개로 골대 만들고." }; protected override string[] Again => new[] { "동전 다시 놔 봐. 이번엔 내가 넣는다.", "축구 또 해. 골키퍼 연습했다, 나." }; protected override int Goal => 3;
    static AudioClip Srr => Sfx.New("동전 스륵", .34f, (t, q) => ((float)q.NextDouble() - .5f) * .55f * Mathf.Exp(-t * 9) * (1 + .5f * Mathf.Sin(6.2832f * 90 * t)) + Mathf.Sin(6.2832f * 3900 * t) * .05f * Mathf.Exp(-t * 14)); static AudioClip Chaeng => Sfx.New("동전 챙", .5f, (t, q) => (Mathf.Sin(6.2832f * 4150 * t) * .34f + Mathf.Sin(6.2832f * 6730 * t) * .22f + Mathf.Sin(6.2832f * 9100 * t) * .10f) * Mathf.Exp(-t * 13) + ((float)q.NextDouble() - .5f) * .9f * Mathf.Exp(-t * 240)); static AudioClip Tuk => Sfx.New("지우개 툭", .12f, (t, q) => Mathf.Sin(6.2832f * 210 * t) * .6f * Mathf.Exp(-t * 45) + ((float)q.NextDouble() - .5f) * .5f * Mathf.Exp(-t * 90));
    static Vector3 On(Vector2 p, float y = .001f) => new Vector3(p.x, y, p.y); Vector3 Wd(Vector2 d) => stage.TransformDirection(new Vector3(d.x, 0, d.y));

    protected override void Set()
    {
        base.Set(); ring = new Ring(stage, ringMat, (x, z) => .0020f, 1); for (int i = 0; i < dot.Length; i++) dot[i] = new Ring(stage, ringMat, (x, z) => .0016f, 2); for (int i = 0; i < 3; i++) { coin[i] = Part("coin", Vector3.zero); coin[i].gameObject.SetActive(false); }
        for (int k = 0; k < 4; k++) { var m = gum[(k * 2 + k / 2) % gum.Length]; var b = m.bounds; var o = Put("골대" + k, m, rubberMat, Vector3.zero); int up = b.size.x > b.size.y && b.size.x > b.size.z ? 0 : b.size.z > b.size.y ? 2 : 1; o.localRotation = up == 0 ? Quaternion.Euler(0, k % 2 * 180, 90) : up == 2 ? Quaternion.Euler(90, k * 90, 0) : Quaternion.identity; o.localScale = Vector3.one * .86f; float len = up == 0 ? b.size.x : up == 2 ? b.size.z : b.size.y; o.localPosition = On(ChukRule.Post(k), len * .43f) - o.localRotation * b.center * .86f; o.gameObject.SetActive(false); posts.Add(o); }
    }
    readonly List<Transform> posts = new List<Transform>();
    void Show_(bool on) { foreach (var p in posts) p.gameObject.SetActive(on); foreach (var c in coin) c.gameObject.SetActive(on); }
    void Place(float dt) { for (int i = 0; i < 3; i++) if (!r.off[i]) { coin[i].localPosition = On(r.p[i], .0003f); spin[i] += r.v[i].magnitude * dt * 420; coin[i].localRotation = Quaternion.Euler(0, spin[i], 0); } }

    protected override IEnumerator Match()
    {
        Wipe(); score[0] = score[1] = 0; passes = saves = 0; yield return SitDown(); Eye(true); r.Lay(0); r.keep[0] = r.keep[1] = 0; Place(0); Show_(true); Snd("tok", .4f, 1.6f); Tag_(); cam.To(new Vector3(-.50f, .40f, 0), new Vector3(.03f, 0, 0), 48, .5f, .1f); if (!met) Say(1, "두 개 사이로 지나가야 돼. 박으면 내 공."); else Say(1, "니가 먼저 해."); met = true; int w = 0; yield return new WaitForSeconds(1.0f); while (score[0] < 3 && score[1] < 3) { yield return Attack(w); w = 1 - w; }
        bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .12f : -.12f), .05f, .95f); last = $"손가락 축구 {score[0]} 대 {score[1]}, 튕김 {passes}, 막음 {saves}"; son.Hide(); him.reachW = 0; yield return Result(win ? 0 : 1, $"{score[0]} 대 {score[1]}", win ? new[] { "내 손톱이 짧아서 그래.", "아 골대가 너무 넓었어." } : new[] { "골! 골! 골!", "내가 손가락 축구는 좀 한다." });
    }
    void Tag_() => hud.Tag($"{score[0]} : {score[1]}", $"{(r.who == 0 ? "내 공" : "덕배 공")}, {r.left}번 남음");
    void Bare() { ring.Hide(); foreach (var d in dot) d.Hide(); }
    // 지나가야 하는 문. 두 동전 사이에 점을 찍음
    void Gate_(int i, float a) { if (i < 0) { foreach (var d in dot) d.Hide(); return; } var g = r.Gate(i); for (int k = 0; k < dot.Length; k++) { float u = (k + 1) / (dot.Length + 1f); var p = Vector2.Lerp(r.p[g.a], r.p[g.b], u); float e = Mathf.Min((p - r.p[g.a]).magnitude, (p - r.p[g.b]).magnitude); if (e < ChukRule.R + .003f) dot[k].Hide(); else dot[k].Set(p, .0036f, new Color(1, .86f, .30f, a)); } }

    IEnumerator Attack(int w)
    {
        r.Lay(w); shot_ = false; phase = w == 0 ? "내 공격" : "덕배 공격"; Bare(); Tag_(); var from = coin.Select(c => c.localPosition).ToArray(); foreach (var c in coin) c.gameObject.SetActive(true); Sfx.Play(ear, Srr, .4f, 1.2f); cam.To(new Vector3(-.50f, .40f, 0), new Vector3(w == 0 ? .02f : .04f, 0, 0), 48, .45f, .1f); hud.Big(w == 0 ? "내 공" : "덕배 공", .6f, w == 0 ? Gold : Cream); react = 0; read.Clear(); for (float t = 0; t < .35f; t += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, t / .35f); for (int i = 0; i < 3; i++) coin[i].localPosition = Vector3.Lerp(from[i].y < -.02f ? On(r.p[i], .05f) : from[i], On(r.p[i], .0003f), u); Guard(1 - w, Time.deltaTime); if (w == 0) son.Hide(); yield return null; } Place(0);
        while (true)
        {
            Tag_(); yield return w == 0 ? Mine() : His(); passes++; string end = r.goal == (w == 0 ? 1 : -1) ? r.crossed && !r.touched ? "골" : "무효" : r.goal != 0 ? "자책골" : r.touched ? "부딪힘" : r.blocked ? "막힘" : r.fell ? "떨어짐" : !r.crossed ? "사이로 안 감" : r.left <= 0 ? "다 씀" : ""; last = $"{(w == 0 ? "나" : "덕배")} {how} -> {(end == "" ? "통과" : end)}, 남은 번 {r.left}"; if (end == "") { near_++; if (w == 0) { Snd("press", .3f, 1.8f); } continue; }
            Bare(); if (w == 0) him.Face(0); if (end is "골" or "자책골") { int by = end == "골" ? w : 1 - w; score[by]++; Tag_(); hud.Big(end == "골" ? "골!" : "자책골!", 1.1f, by == 0 ? Gold : Pale); Snd(by == 0 ? "win" : "aww", .4f, by == 0 ? 1.15f : 1); cam.Shake(.3f); Rumble(.7f, .14f); him.Face(by == 0 ? 4 : 2); him.Go(by == 0 ? Hak.Down : Hak.Yay, 4, .6f); if (by == 0) Say(1, end == "골" ? new[] { "아 손가락 반대로 갔어!", "야 너무 세게 치는 거 아냐?" } : new[] { "아 잘못 쳤어. 방금 건 무효.", "에이, 내 골대에 들어갔네." }); else Say(1, end == "골" ? new[] { "골인! 봤냐?", "골키퍼 자냐?" } : new[] { "크크 자책골!", "고맙다 야." }); }
            else { hud.Big(end == "막힘" ? "막았다!" : end == "부딪힘" ? "부딪혔다" : end == "떨어짐" ? "떨어졌다" : end == "무효" ? "노골" : end == "다 씀" ? "다섯 번 끝" : "사이로 안 감", .8f, w == 1 ? Gold : Pale); if (end == "막힘" && w == 1) { saves++; Say(1, "아 그걸 막냐.", "손가락 언제 거기 갔어?"); him.Face(4); } else if (w == 0) { him.Face(2); Say(1, end == "막힘" ? new[] { "막았지롱!", "손톱에 맞았다. 아야." } : end == "부딪힘" ? new[] { "부딪혔다! 내 공!", "소리 났어. 챙 했어." } : end == "떨어짐" ? new[] { "동전 주워 와.", "어디까지 차냐." } : end == "무효" ? new[] { "사이로 안 갔잖아. 노골.", "야 그건 그냥 던진 거지." } : end == "다 씀" ? new[] { "다섯 번 다 썼다. 줘.", "하나 둘 셋 넷 다섯. 끝." } : new[] { "사이로 안 갔어.", "그쪽 아니잖아. 내 공." }); } else { him.Face(4); Say(1, "아이 씨, 삐끗했어.", "책상이 기울었나?", "에이 줄게, 줄게."); } }
            for (float t = 0; t < 1.25f; t += Time.deltaTime) { Fall(Time.deltaTime); if (w == 1) Guard(0, Time.deltaTime); yield return null; } him.Go(Hak.Idle_, 3, .8f); yield break;
        }
    }

    static readonly Son.Pose Legs_ = new Son.Pose { i = new Vector3(26, 10, 6), m = new Vector3(8, 14, 8), r = new Vector3(66, 90, 48), p = new Vector3(66, 88, 48), t1 = new Vector3(6, 2, 10), t2 = new Vector3(14, -18, -34), t3 = new Vector3(0, -16, -28) };
    // ── 골키퍼 ── 나는 마우스 그대로, 덕배는 조금 늦게 읽음
    void Guard(int w, float dt)
    {
        float lim = ChukRule.Gw - ChukRule.Kr; if (w == 0) { var d = Slide2(new Vector2(-ChukRule.Line, r.keep[0]), .004f, Pad.Stroke(), .9f); r.keep[0] = Mathf.Clamp(r.keep[0] + d.y, -lim, lim); var at = On(new Vector2(-ChukRule.Line, r.keep[0]), .006f); son.bend = 8; son.Put(W(at + new Vector3(0, 0, .009f)), Wd(new Vector2(1, -r.keep[0] * 1.2f).normalized), Legs_, -6, 58, Legs_); return; }
        float sk = Mathf.Clamp01(.08f + hard * .95f), z = 0; read.Enqueue((Time.time, Reach_(r.p[r.id], aim))); float lag = Mathf.Lerp(.52f, .24f, sk), see = Mathf.Lerp(.28f, .64f, sk); while (read.Count > 0 && Time.time - read.Peek().t > lag) readZ = read.Dequeue().z; if (shot_) { react += dt; z = react > Mathf.Lerp(.25f, .16f, sk) ? Reach_(r.p[r.id], r.v[r.id]) : readZ * see; } else { react = 0; z = Mathf.Abs(readZ) > .2f ? .6f * lim * Mathf.Sin(Time.time * 1.9f) : readZ * see + .010f * Mathf.Sin(Time.time * 3.1f); } r.keep[1] = Mathf.MoveTowards(r.keep[1], Mathf.Clamp(z, -lim, lim), dt * (shot_ ? Mathf.Lerp(.045f, .125f, sk) : Mathf.Lerp(.06f, .14f, sk))); him.reach = W(On(new Vector2(ChukRule.Line, r.keep[1]), .008f)); him.reachW = Mathf.MoveTowards(him.reachW, 1, dt * 5); Momjit.Poke(him); Fingers(him, -1, -1, .8f); him.Go(Hak.Sit(3, .55f, .13f), 4, .85f); him.See(coin[r.id].position);
    }
    static float Reach_(Vector2 p, Vector2 d) => Mathf.Abs(d.x) < .05f ? 9 : p.y + d.y / d.x * (Mathf.Sign(d.x) * ChukRule.Line - p.x);

    // ── 내 공격 ──
    void Low(Vector2 at, Vector2 d, float lean) => cam.Move(On(at) - Flat(d) * Mathf.Lerp(.235f, .165f, lean) + Vector3.up * Mathf.Lerp(.170f, .090f, lean), On(at) + Flat(d) * Mathf.Lerp(.08f, .12f, lean));
    void Hand(Vector2 at, Vector2 dir, Son.Pose p, float back, Vector3 more = default) { son.bend = 22; son.Put(W(On(at - dir * (ChukRule.R * .5f + back), .010f) + more), Wd(dir), p, -44, 10); }
    IEnumerator Mine()
    {
        shot_ = false; int sel = -1; bool down = false, held = false, armed = false; float lean = .35f, hand = 0, wob = 0, draw = 0; var fl = new Flick(); cursor = Enumerable.Range(0, 3).Select(i => r.p[i]).OrderBy(p => p.x).First(); cam.To(new Vector3(-.50f, .40f, 0), new Vector3(.02f, 0, 0), 48, .4f, .1f); void Tell() { if (down) talk.Hint("마우스", "겨누기", "왼쪽 단추", "누른 채 앞으로 탁", "오른쪽 단추", "다른 동전"); else talk.Hint("마우스", "동전 고르기", "왼쪽 단추", "이걸로 튕기기"); } Tell();
        while (true)
        {
            float dt = Time.deltaTime; var mv = Pad.Aim(dt); if (!Held) armed = true; hand = Mathf.MoveTowards(hand, 1, dt * 3.5f);
            if (!down) { cursor += Slide2(cursor, .003f, mv); cursor = new Vector2(Mathf.Clamp(cursor.x, -ChukRule.Hx, ChukRule.Hx), Mathf.Clamp(cursor.y, -ChukRule.Hz, ChukRule.Hz)); int n = Enumerable.Range(0, 3).OrderBy(i => (r.p[i] - cursor).sqrMagnitude * (i == sel ? .7f : 1)).First(); if (n != sel) { if (sel >= 0) Snd("fold", .2f, 1.5f); sel = n; } if (armed && Click) { down = true; armed = false; hand = 0; Snd("press", .3f, 1.4f); var g = r.Gate(sel); var c = (r.p[g.a] + r.p[g.b]) / 2 - r.p[sel]; yaw = Mathf.Atan2(c.y, c.x) * Mathf.Rad2Deg; cam.To(Vector3.up, Vector3.zero, 44, .4f, .05f); Tell(); } }
            else if (!held) { yaw -= mv.x * Mathf.Lerp(32, 100, Mathf.SmoothStep(0, 1, Mathf.Abs(mv.x) / Mathf.Max(dt, .001f) / .55f)); lean = Mathf.Clamp01(lean + mv.y * 2); if (Pad.Undo) { down = false; armed = false; hand = 0; cursor = r.p[sel]; cam.To(new Vector3(-.50f, .40f, 0), new Vector3(.02f, 0, 0), 48, .35f, .1f); Tell(); } else if (armed && Click) { held = true; draw = 0; fl.Begin(); Snd("press", .3f, 1.4f); } }
            else { int q = fl.Step(Held, dt); draw = fl.draw; yaw -= fl.aim * 32; if (q > 0) break; if (q < 0) { held = armed = false; } }
            var at = r.p[sel]; r.id = sel; wob = held ? fl.Wobble() : Mathf.MoveTowards(wob, 0, dt * 8); var dir = Dir(yaw + wob); aim = down ? dir : Vector2.right * .01f; Guard(1, dt);
            if (down) { Low(at, Dir(yaw + wob * .35f), lean); cam.Focus(On(at)); cam.Near(held ? draw * .4f : 0); float u = Mathf.SmoothStep(0, 1, hand); hooked = Mathf.MoveTowards(hooked, held ? 1 : 0, dt * 9); Hand(at, dir, Son.Pose.Mix(Son.Pose.Mix(Son.Idle, Son.Hook, Mathf.Max(hooked, .55f)), Son.Full, held ? draw : 0), .006f + .022f * (held ? draw : 0) * fl.Release, (held ? fl.Shake() : Vector3.zero) + new Vector3(.03f, -.10f, 0) * (1 - u)); }
            else { hooked = 0; son.bend = 4; float u = Mathf.SmoothStep(0, 1, hand); son.Put(W(On(at, .020f + .004f * Mathf.Sin(Time.time * 3)) + new Vector3(-.16f, .02f, -.05f) * (1 - u)), Wd((at - new Vector2(-.62f, -.10f)).normalized), Son.Point, -26, 10, Son.Point); }
            ring.Set(at, .0170f + .0014f * Mathf.Sin(Time.time * 6), new Color(1, 1, 1, held ? 0 : .9f)); Gate_(sel, held ? .5f : .9f); yield return null;
        }
        cam.Near(0); Bare(); talk.Hint(); float off = fl.off, pw = fl.Power(); how = $"빠르기 {fl.fast:0.00} 쏠림 {off:0.0}도"; string a = Flick.Strong(pw), b = fl.Bias(wob); StartCoroutine(Snap(r.p[sel], Dir(yaw + wob - off), pw)); yield return Go_(sel, Dir(yaw + wob - off), pw); if (r.left > 0 && r.Fine) { hud.Tag($"{score[0]} : {score[1]}", $"{a}, {b}"); yield return new WaitForSeconds(.35f); }
    }
    IEnumerator Snap(Vector2 at, Vector2 dir, float pw) { var a = Son.Pose.Mix(Son.Hook, Son.Full, pw); for (float t = 0; t < .5f; t += Real.Dt) { if (!fp) yield break; float u = Mathf.Clamp01(t / .035f), o = Mathf.SmoothStep(0, 1, (t - .16f) / .34f); Hand(at, dir, Son.Pose.Mix(a, Son.Shot, u * (1.12f - .12f * Mathf.Clamp01((t - .035f) / .08f))), Mathf.Lerp(.022f * pw, -.012f, u), new Vector3(0, -.02f, 0) * o - Flat(dir) * (.16f * o)); yield return null; } son.Hide(); }

    // ── 덕배 공격 ── 겨누다가 막바지에 트는 때가 있음
    IEnumerator His()
    {
        shot_ = false; float sk = Mathf.Clamp01(.08f + hard * .95f), miss = Mathf.Lerp(5.2f, 1.1f, sk); cam.To(new Vector3(-.50f, .36f, 0), new Vector3(.06f, .02f, 0), 48, .4f, .1f); talk.Hint("마우스 좌우", "골키퍼 손가락"); var ideas = r.Ideas(miss); var best = ideas.OrderByDescending(s => s.score + Random.value * Mathf.Lerp(.25f, .04f, sk)).First(); r.id = best.id; if (best.goal) { float free = ChukRule.Gw - ChukRule.R * 1.3f, to = r.keep[0] > 0 ? -free * .72f : free * .72f; var d = (new Vector2(-ChukRule.Hx, to) - r.p[best.id]).normalized; var c = r.Copy(); c.Shoot(best.id, d, best.power); c.Run(false); if (c.crossed && !c.touched && c.goal == -1) best.dir = d; }
        bool fake = best.goal && Random.value < Mathf.Lerp(.2f, .7f, sk); float think = Random.Range(.45f, .8f), draw = Random.Range(.45f, .75f), turn = fake ? .20f : 0; var show = best.dir; if (fake) show = (new Vector2(-ChukRule.Hx, -(r.p[best.id].y + best.dir.y / best.dir.x * (-ChukRule.Hx - r.p[best.id].x))) - r.p[best.id]).normalized; for (float t = 0; t < think + draw + turn; t += Time.deltaTime) { float dt = Time.deltaTime; var at = r.p[best.id]; if (t > think + draw) { show = Vector2.Lerp(show, best.dir, 1 - Mathf.Exp(-22 * dt)).normalized; if (best.goal) { float to = Reach_(at, best.dir); if (Mathf.Abs(to - r.keep[0]) < .016f && t < think + draw + .03f && sk > .3f) { float z = r.keep[0] > 0 ? -.041f : .041f; var d = (new Vector2(-ChukRule.Hx, z) - at).normalized; var c = r.Copy(); c.Shoot(best.id, d, best.power); c.Run(false); if (c.crossed && !c.touched && c.goal == -1) best.dir = d; } } } Finger(at, show, Mathf.Clamp01((t - think) / draw), dt); ring.Set(at, .0170f, new Color(1, 1, 1, .5f)); Gate_(best.id, .5f); Guard(0, dt); cam.Focus(On(at)); him.Go(Hak.Sit(6, .60f, .20f), 4, .85f); him.See(W(On(at))); if (best.goal) him.Face(5); yield return null; }
        Bare(); float off = (Random.value + Random.value + Random.value - 1.5f) / .87f * miss; how = $"세기 {best.power:0.00} 빗나감 {off:0.0}도{(fake ? " 속임" : "")}"; var dir = (Vector2)(Quaternion.Euler(0, 0, off) * best.dir); yield return Go_(best.id, dir, Mathf.Clamp(best.power * Random.Range(.92f, 1.08f), .1f, 1)); if (!(r.goal != 0)) him.Face(0);
    }
    void Finger(Vector2 at, Vector2 dir, float back, float dt) { him.reach = Vector3.Lerp(him.reachW < .05f ? him.Palm : him.reach, W(On(at - dir * (.030f + back * .030f), .022f)), 1 - Mathf.Exp(-16 * dt)); him.reachW = Mathf.MoveTowards(him.reachW, 1, dt * 5); Fingers(him, .55f, -1, .6f); }

    IEnumerator Go_(int id, Vector2 dir, float pw)
    {
        int w = r.who; shot_ = true; react = 0; if (w == 1) { him.reach = W(On(r.p[id] + dir * .012f, .016f)); Fingers(him, 0, -1, 1); him.Kick(3, 20 * pw); yield return null; } Sfx.Play(ear, Tuk, .35f + .4f * pw, 1.5f); Sfx.Play(ear, Srr, .25f + .6f * pw, .9f + .3f * pw); Rumble(pw * .5f, .05f); r.Shoot(id, dir, pw); float acc = 0; bool hit = false, post = false, block = false, crossed = false; if (w == 0) cam.To(On(r.p[id]) - Flat(dir) * .24f + Vector3.up * .17f, On(r.p[id]) + Flat(dir) * .14f, 47, .22f, .05f); pace = .80f;
        while (r.Moving) { float dt = Time.deltaTime; acc += dt; int n = 0; while (acc >= ChukRule.Step && n++ < 60) { acc -= ChukRule.Step; r.Tick(); } if (w == 1 && id >= 0) { him.reachW = Mathf.MoveTowards(him.reachW, 0, dt * 3); } Guard(1 - w, dt); Place(dt); if (r.crossed && !crossed) { crossed = true; Snd("ting", .16f, 1.7f); } if (r.touched && !hit) { hit = true; Sfx.Play(ear, Chaeng, .35f + .5f * r.hitK); Thud(.03f); puffs.Spark(On(r.hitAt, .006f), Vector3.up, 4); } if (r.post && !post) { post = true; Sfx.Play(ear, Tuk, .8f, .9f); cam.Shake(.12f); if (!r.blocked) hud.Big("골대!", .5f, Cream); } if (r.blocked && !block) { block = true; Sfx.Play(ear, Tuk, 1, .7f); Thud(.06f); cam.Shake(.2f); Rumble(.7f, .08f); } cam.Focus(On(r.p[id])); Fall(dt); yield return null; }
        pace = 1; shot_ = false; if (w == 0) read.Clear();
    }
    readonly Vector3[] fv = new Vector3[3];
    void Fall(float dt) { for (int i = 0; i < 3; i++) if (r.off[i] && coin[i].gameObject.activeSelf) { var p = coin[i].localPosition; if (p.y > -.001f) fv[i] = new Vector3(r.v[i].x, 0, r.v[i].y) * .8f; fv[i].y -= 9.8f * dt; p += fv[i] * dt; coin[i].localRotation *= Quaternion.Euler(700 * dt, 0, 300 * dt); if (p.y < -.62f) { p.y = -.62f; coin[i].gameObject.SetActive(false); Sfx.Play(ear, Chaeng, .4f, .85f); } coin[i].localPosition = p; } }

    // ── 두는 손 ──
    ChukRule.Shot plan; float bt; int bp; bool planned; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        press = false; float dt = Mathf.Max(.001f, Time.deltaTime); if (phase == "덕배 공격") { planned = false; float z = !shot_ && him.reachW > .5f ? Reach_(r.p[r.id], shotDir) : r.keep[0]; if (shot_) z = Reach_(r.p[r.id], r.v[r.id]); var one = Slide2(new Vector2(-ChukRule.Line, r.keep[0]), .004f, new Vector2(Ttara.Px, 0), .9f); float v = Mathf.Clamp((Mathf.Clamp(z, -.05f, .05f) - r.keep[0]) * 14, -1, 1) * Mathf.Lerp(.05f, .40f, skill); mv = new Vector2(Mathf.Clamp(v * dt / (Mathf.Abs(one.y) < 1e-6f ? -1e-4f : one.y), -90, 90), 0); return; }
        if (phase != "내 공격" || shot_) { planned = false; return; } if (!planned) { planned = true; bt = 0; bp = 0; var l = r.Ideas(Mathf.Lerp(5, 1.2f, skill)); plan = l.OrderByDescending(s => s.score).First(); if (plan.goal) { float z = r.keep[1] > 0 ? -.047f : .047f; plan.dir = (new Vector2(ChukRule.Hx, z) - r.p[plan.id]).normalized; } float e = (Random.value + Random.value + Random.value - 1.5f) / .87f * Mathf.Lerp(5.5f, 1.1f, skill); plan.dir = Quaternion.Euler(0, 0, e) * plan.dir; plan.power = Mathf.Clamp(plan.power * (1 + (Random.value - .5f) * Mathf.Lerp(.6f, .12f, skill)), .1f, 1); }
        bt += dt; if (bp == 0) { var d = r.p[plan.id] - cursor; var ox = Slide2(cursor, .003f, new Vector2(Ttara.Px, 0)); var oy = Slide2(cursor, .003f, new Vector2(0, Ttara.Px)); if (d.magnitude < .008f) { if (bt > .4f) { press = true; bp = 1; bt = 0; } return; } mv = new Vector2(Mathf.Clamp(Vector2.Dot(d, ox) / ox.sqrMagnitude, -40, 40), Mathf.Clamp(Vector2.Dot(d, oy) / oy.sqrMagnitude, -40, 40)); return; }
        if (bp == 1) { if (bt < .35f) return; float want = Mathf.Atan2(plan.dir.y, plan.dir.x) * Mathf.Rad2Deg, d = Mathf.DeltaAngle(yaw, want); if (Mathf.Abs(d) < .35f || bt > 4) { bp = 2; bt = 0; return; } mv = new Vector2(-Mathf.Clamp(d * .10f / (.0004f * 32), -60, 60) * .5f, 0); return; } if (bp == 2) { press = true; if (bt > .35f) { bp = 3; bt = 0; } return; } press = true; mv = Flick.Hand(plan.power, 0, Vector2.up); if (bt > 1.2f) { bp = 2; bt = 0; press = false; plan.power = Mathf.Min(1, plan.power * 1.5f + .03f); }
    }
    Vector2 shotDir => (Vector2)(new Vector2(L(him.reach).x, L(him.reach).z) is var h ? (r.p[r.id] - h).normalized : Vector2.left);
    protected override void Wipe() { base.Wipe(); if (ring != null) Bare(); Show_(false); Fingers(him, -1, -1); planned = false; talk.Hint(); cam.Near(0); }
}
