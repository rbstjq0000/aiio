using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 과자 따먹기. 뒷짐 지고 달려가서, 줄에 매달린 과자를 입으로만 따 먹고, 밀가루 쟁반에서 엿을 찾아 물고 들어옴
// 과자: 마우스가 곧 머리. 딱 물고 있는 채로 당기면 뜯김. 줄 하나에 다 매달려 있어서 한 명이 당기면 다 출렁임. 선생님이 안 볼 때 E로 손을 쓰는 반칙도 됨
// 밀가루: 누르고 있으면 후 불고(느리지만 확실), 톡 누르면 얼굴을 푹 박음(빠르지만 하얘짐)
public class Gwaja : Undong
{
    public static float hard = .3f; const float Xs = -9, Xg = -.6f, Xf = 4.6f, Xe = 11; const int Me_ = 3;
    protected override string[] Hello => new[] { "손 쓰면 반칙이야. 나는 원래 입이 커서 필요 없어.", "나 밀가루에서 엿 찾는 거 삼 초면 돼." }; protected override string[] Again => new[] { "아까 내 거만 높이 달려 있었어. 자리 바꿔.", "또 해. 나 배 아직 안 불렀어." };
    protected override int Goal => 1; protected override Vector3 Behind => new Vector3(2.5f, 1.10f, -.18f);
    static readonly Nyam.Sik Gwa = new Nyam.Sik { n = 3, beat = .24f, jaw = .75f, hard = .8f, vol = .5f, land = "바삭", chew = "아작", after = 0, crumb = 6, tone = new Color(.86f, .62f, .30f) }, Yeot = new Nyam.Sik { n = 3, beat = .34f, jaw = .55f, hard = .7f, vol = .4f, land = "오독", chew = "짭", after = 0, tone = new Color(.98f, .96f, .92f) };
    static readonly Acting.Pose Dwi = new Acting.Pose().Hip(0, -.02f, .01f, 6).Back(4, 0, 0, 4, 0, 0).Head(-6).Hand(.045f, .565f, -.150f, -.045f, .575f, -.165f).Elbow(1.5f, 1.5f, .9f, .9f).Foot(.05f, 0, .05f, -.05f, 0, -.07f).Tip(0, 14, 8, -8), Side = new Acting.Pose(), Lift = new Acting.Pose(), Bow = new Acting.Pose().Hip(0, -.40f, -.13f, 52).Back(26, 0, 0, 20, 0, 0).Head(-34).Hand(.045f, .37f, -.235f, -.045f, .38f, -.25f).Elbow(1.5f, 1.5f, .9f, .9f).Foot(.13f, 0, .02f, -.13f, 0, -.03f).Tip(0, 10, 22, -22);
    static Acting.Pose D(params float[] a) { var p = new Acting.Pose(); for (int i = 0; i < p.v.Length; i++) p.v[i] = i < a.Length ? a[i] : 0; return p; }
    // 머리를 옆으로 .1m, 위로 .1m, 앞으로 .1m 보내는 몸짓
    static readonly Acting.Pose Sx = D(.045f, 0, 0, 0, 0, -5, 0, 0, -8, 0, 0, -7, 0, 0, 6), Uy = D(0, .085f, 0, -2, 0, 0, -3, 0, 0, -3, 0, 0, -4), Fz = D(0, -.004f, .030f, 7, 0, 0, 6, 0, 0, 5, 0, 0, -9);
    static AudioClip Hoo => Sfx.New("밀가루 후", .5f, (t, r) => { hn += ((float)r.NextDouble() * 2 - 1 - hn) * .30f; return hn * .85f * Mathf.Clamp01(t * 14) * Mathf.Clamp01((.5f - t) * 5); }); static float hn; static AudioClip Puk => Sfx.New("밀가루 푹", .35f, (t, r) => Mathf.Sin(6.2832f * (92 * t - 70 * t * t)) * .6f * Mathf.Exp(-t * 17) + ((float)r.NextDouble() - .5f) * .55f * Mathf.Exp(-t * 24)); static AudioClip Ting => Sfx.New("줄 팅", .4f, (t, r) => Mathf.Sin(6.2832f * (150 + 40 * Mathf.Exp(-t * 20)) * t) * .35f * Mathf.Exp(-t * 11));

    class Eater { public Kid k; public Nyam n; public int lane, bites, step, rank; public float y, high, x, u, f, next, blowT, powder, pen, aim, open, hold, miss; public Vector3 p, v, node, nodeV, off; public Transform snack; public Ip ip; public Cord cord; public Vector3[] pts = new Vector3[4]; public bool latched, freed, hand, done, dig; public Transform tray, candy; public Mesh pow; public float[] h; public Vector2 hide; public float time, wait; }      // step 0 뛰어감, 1 과자, 2 쟁반으로, 3 밀가루, 4 들어옴
    readonly List<Eater> all = new List<Eater>(); Eater Us; float clock, hoist, hoistIn, watch, watchTo, lookAway, sayIn; int ranks, tugs, caught, cheats; bool live, seen; Cord rope; readonly Vector3[] rp = new Vector3[49]; Vector2 want; readonly Jjon jj = new Jjon(40, 7.5f, .42f, .10f); const int Gn = 21; const float Gr = .272f;
    static readonly int[] Who = { 3, 1, 5, 0 };      // 안쪽 줄부터 지혜, 덕배, 동수, 나

    protected override IEnumerator Rounds()
    {
        score[0] = score[1] = 0; hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); phase = "모임"; talk.Hint(); Fresh_(); all.Clear(); clock = 0; ranks = tugs = caught = cheats = 0; hoist = 0; hoistIn = R(3, 5); watch = 1; lookAway = R(2.5f, 4); live = false; sayIn = 0; close = 1; string[] G = { "gwa0", "gwa2", "gwa1", "gwa0" };
        for (int i = 0; i < 4; i++)
        {
            var k = kid[Who[i]]; var e = new Eater { k = k, n = Nyam.Of(k.f), lane = i, y = LaneY(i) }; e.high = k.id == 0 ? 1.02f : k.id == 1 ? 1.03f : k.id == 3 ? 1.03f : .98f; e.high += R(-.02f, .04f); all.Add(e); k.m.Stand(new Vector2(Xs, e.y), 0); e.snack = Prop(G[Random.Range(0, 4)], Vector3.zero); e.snack.localScale = Vector3.one * 1.15f; e.ip = new Ip(e.snack, new Color(.93f, .80f, .55f)); e.cord = new Cord(stage, thread, 4, 5); set_.Add(e.cord.go); e.v = new Vector3(R(-.3f, .3f), 0, R(-.4f, .4f)); e.p = Node(e) + Vector3.down * Len(e); e.next = R(.5f, 1.2f); Tray(e); Pose(k, .1f);
        }
        Us = all[Me_]; Deok.skill = Mathf.Clamp01(.12f + hard * .85f); kid[3].skill = Mathf.Clamp01(.10f + hard * .75f); kid[5].skill = Mathf.Clamp01(.05f + hard * .65f); foreach (int s in new[] { -1, 1 }) { float y = s < 0 ? LaneY(3) - .85f : LaneY(0) + .85f; var p = Put("줄 기둥", Stuff.One.Rod, whiteMat, new Vector3(Xg + .36f, .93f, y)); p.localScale = new Vector3(.055f, .93f, .055f); set_.Add(p.gameObject); } rope = new Cord(stage, ropeMat, 49, 6); set_.Add(rope.go);
        { int q = 0; foreach (int i in new[] { 2, 6, 7, 4, 8, 9 }) { kid[i].m.Stand(new Vector2(-6 + 2.4f * q++, -4.2f), -Mathf.PI / 2); Pose(kid[i], .1f); } }
        lookY = 0; lookP = 0; Rope_(.02f); Eye(true); cam.Cut(); hud.Tag("과자 따먹기", "손 안 쓰고 입으로만"); phase = "준비"; foreach (var e in all) e.k.a.Go(Dwi, 3); Sam("손은 뒤로! 손 쓰면 반칙!"); for (float t = 0; t < 1.6f; t += Time.deltaTime) { stroke = Pad.Stroke(); foreach (var k in kid) Pose(k, Time.deltaTime); Rope_(Time.deltaTime); View(Time.deltaTime, 0); yield return null; }
        yield return Ready(new Vector2(Xs + .6f, LaneY(0) + 1.5f), new Vector2(.4f, -1), all.Select(e => e.k)); live = true; phase = "뛰기"; hud.Big("탕!", .4f, Gold); talk.Hint("W", "뛰기"); foreach (var e in all) e.k.a.Off(); SamAt(new Vector2(Xg - .55f, LaneY(0) + 1.45f), new Vector2(.25f, -1)); if (gun) gun.gameObject.SetActive(false);
        while (!Us.done && clock < 90 && !(ranks >= 3 && clock > all.Where(e => e.done).Max(e => e.time) + 7)) { float dt = Time.deltaTime; clock += dt; sayIn -= dt; stroke = Pad.Stroke(); Teacher(dt); foreach (var e in all) { if (e == Us) Mine(e, dt); else Other(e, dt); Body(e, dt); } Rope_(dt); foreach (var k in kid) if (!all.Any(e => e.k == k)) { k.m.v = Vector2.zero; Aim(k.m, new Vector2(Us.k.m.p.x, -8) - k.m.p, dt, 3); if (Random.value < dt * .3f) StartCoroutine(Hop(k.a, 2)); Pose(k, dt); } Shots(dt); Tape(Xe, LaneY(3) - .6f, LaneY(0) + .6f, dt, ranks > 0 ? Vector2.zero : (Vector2?)null); yield return null; }
        live = false; int rank = Us.done ? Us.rank : 4; bool win = rank == 1; var dk = all[1]; score[dk.done && (!Us.done || dk.rank < rank) ? 1 : 0] = 1; hard = Mathf.Clamp(hard + (win ? .12f : rank == 2 ? .03f : -.12f), .05f, .95f); last = $"{bouts + 1}판 {(win ? "이김" : "짐")} {rank}등 {clock:0.0}초, 헛물기 {Us.miss:0} 당김 {tugs} 반칙 {cheats} 들킴 {caught} 하얘진 만큼 {Us.powder:0.00}, 덕배 {(dk.done ? dk.time.ToString("0.0") : "단계 " + dk.step)}";
        phase = "들어옴"; talk.Hint(); hud.bigX = 0; hud.Big(rank == 1 ? "일등!" : rank + "등", 1.3f, rank == 1 ? Gold : rank < 4 ? Cream : Pale); gwan.Up(0, 1, 2); Play(Whistle, .4f); for (float t = 0; t < 1.3f; t += Time.deltaTime) { float dt = Time.deltaTime; foreach (var e in all) { e.k.want = Vector2.zero; if (e.step == 0 || e.step == 2 || e.step == 4) { Drive(e.k, dt, 6); } Body(e, dt); } Rope_(dt); Tape(Xe, LaneY(3) - .6f, LaneY(0) + .6f, dt, Vector2.zero); View(dt, 0); yield return null; }
        foreach (var e in all) { e.k.set = false; e.k.a.Off(); if (e.candy) e.candy.gameObject.SetActive(false); } float mine = Us.powder; if (rank < 4) yield return Stamp(rank); else place_ = 4; var first = all.FirstOrDefault(e => e.rank == 1) ?? Us; yield return Finale(win, rank == 1 ? "일등 도장!" : rank < 4 ? rank + "등 도장" : "꼴찌", k => k == first.k || rank < 3 && k == My, mine > .6f ? new[] { "크크크 너 귀신 같아!", "얼굴 봐, 찹쌀떡이다 찹쌀떡!" } : win ? new[] { "내 과자만 두꺼웠어. 봤지?", "엿이 바닥에 붙어 있었단 말이야.", "나 콧구멍에 밀가루 들어갔어." } : new[] { "과자 하나 더 먹고 올걸.", "그러니까 그냥 얼굴을 박으라니까?", "아 맛있었다. 또 하자." });
    }
    protected override void Wipe() { foreach (var e in all) { e.ip?.Back(); if (e.pow) Destroy(e.pow); if (e.n) { e.n.tug = e.n.blow = 0; } e.k.set = false; } all.Clear(); jj.Clear(); base.Wipe(); }

    // ── 줄이랑 과자 ──
    float Len(Eater e) => 1.72f - e.high - .02f; Vector3 Node(Eater e) => new Vector3(Xg + .36f, 1.72f, e.y) + e.node + Vector3.up * hoist;
    void Rope_(float dt)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(dt / .006f)); float h = dt / n; for (int s = 0; s < n; s++) foreach (var e in all)
        {
            var pull = Vector3.zero; if (e.snack && e.snack.gameObject.activeSelf) { var N_ = Node(e); float L_ = Len(e); if (e.latched || e.hand) { var d = e.p - N_; float l = d.magnitude; if (l > L_) pull = d / l * (l - L_) * 260; } else { e.v += Vector3.down * 9.8f * h - e.v * .38f * h; e.p += e.v * h; Face_(e, h); var d = e.p - N_; float l = d.magnitude; if (l > L_) { d /= l; e.p = N_ + d * L_; float o = Vector3.Dot(e.v - e.nodeV, d); if (o > 0) { e.v -= d * o; pull = d * o * 1.4f; } } } }
            var near = Vector3.zero; foreach (var q in all) if (q != e && Mathf.Abs(q.lane - e.lane) == 1) near += (q.node - e.node) * 90; e.nodeV += (-e.node * 130 + near + pull - e.nodeV * 4.2f) * h; e.node += e.nodeV * h;
        }
        foreach (var e in all) { if (!e.snack || !e.snack.gameObject.activeSelf) { e.cord.go.SetActive(e.freed); if (e.freed) { var N_ = Node(e); for (int i = 0; i < 4; i++) e.pts[i] = N_ + new Vector3(.02f * Mathf.Sin(Time.time * 3 + i), -Len(e) * .8f * i / 3, .03f * Mathf.Sin(Time.time * 2.2f + i * .7f)); e.cord.Draw(e.pts, _ => .0016f); } continue; } var a = Node(e); var top = e.p; e.snack.localPosition = top; var dir = (a - top).normalized; e.snack.localRotation = Quaternion.FromToRotation(Vector3.up, dir) * Quaternion.Euler(0, 90 + 26 * Mathf.Sin(Time.time * 1.4f + e.lane * 2), 0); for (int i = 0; i < 4; i++) e.pts[i] = Vector3.Lerp(top - dir * .004f, a, i / 3f); e.cord.Draw(e.pts, _ => .0016f); }
        float y0 = LaneY(3) - .85f, y1 = LaneY(0) + .85f; for (int i = 0; i < 49; i++) { float y = Mathf.Lerp(y0, y1, i / 48f); var o = new Vector3(0, hoist * Mathf.Clamp01((y1 - y) * .9f + .1f) * Mathf.Clamp01((y - y0) * 1.2f), 0); float wsum = 0; var no = Vector3.zero; foreach (var e in all) { float w = Mathf.Max(0, 1 - Mathf.Abs(y - e.y) / Lw); no += e.node * w; wsum += w; } rp[i] = new Vector3(Xg + .36f, 1.72f, y) + o + no; } rope.Draw(rp, _ => .009f);
    }
    // 얼굴에 부딪히면 밀려남
    void Face_(Eater e, float h) { if (e.step != 1 || e.k.a.hop > .3f) return; var c = L(e.n.Lips - e.n.Way * .115f) + Vector3.up * .02f; var q = e.p + Vector3.down * .035f - c; float l = q.magnitude; if (l < .132f && l > 1e-3f) { q /= l; e.p += q * (.132f - l); float i = Vector3.Dot(e.v, q); if (i < 0) e.v -= q * i * 1.3f; e.v += q * .02f; } }
    Vector3 Bit(Eater e) => e.p + Vector3.down * .045f; Vector3 Mouth(Eater e) => L(e.n.Lips);
    void Latch(Eater e) { e.latched = true; e.hold = 0; e.off = e.p - Mouth(e); e.n.Bite(Gwa, .25f); if (e == Us) { jj.Clear(); Thud(.045f); Rumble(.4f, .05f); cam.Punch(.2f); } }
    void Tear(Eater e, float hard_)
    {
        e.latched = false; e.bites++; e.n.Snap(.7f); e.n.Bite(Gwa, .6f); e.ip.Bite(W(e.p + Vector3.down * (.075f - .022f * e.bites)), e.n.Way, Vector3.Cross(Vector3.up, e.n.Way), .026f); Sfx.Play(ear, Ting, .5f * Near(e.k)); e.nodeV += Vector3.up * (1.2f + hard_) + (Mouth(e) - Node(e)).normalized * -hard_; e.v = new Vector3(R(-.4f, .9f), .4f, R(-.5f, .5f)) * (.6f + hard_); foreach (var q in all) if (q != e && !q.latched) q.v += new Vector3(R(-.5f, .5f), 0, R(-.7f, .7f)) * (.3f + .8f * hard_) / Mathf.Max(1, Mathf.Abs(q.lane - e.lane));
        if (e == Us) { tugs++; Thud(.05f); Rumble(.7f, .07f); cam.Shake(.12f); hud.bigX = 380; if (e.bites < 3) hud.Big(e.bites == 1 ? "한 입!" : "두 입!", .5f, Gold); } if (e.bites >= 3) Free_(e);
    }
    void Free_(Eater e) { e.freed = true; e.snack.gameObject.SetActive(false); e.step = 2; e.k.a.Off(); e.n.Bite(Gwa, .9f); e.latched = e.hand = false; if (e == Us) { hud.bigX = 380; hud.Big("다 먹었다!", .8f, Gold); Eye(true); lookY = 0; phase = "뛰기"; talk.Hint("W", "쟁반으로 뛰기"); gwan.Up(0, .7f, 1.4f); } else if (e.k == Deok && sayIn < 0) { sayIn = 3; Tell(Deok, "먼허 간하!", "나 다 머어따!"); } }

    // ── 선생님 ── 줄을 슬쩍 들었다 놨다 하고, 가끔 딴 데를 봄. 안 볼 때가 손 쓸 기회
    void Teacher(float dt)
    {
        hoistIn -= dt; if (hoistIn < 0) { hoistIn = R(4.5f, 8); StartCoroutine(Hoist()); } lookAway -= dt; if (lookAway < 0) { watchTo = 1 - watchTo; lookAway = watchTo > .5f ? R(1.4f, 2.6f) : R(2.8f, 5.0f); } watch = Mathf.MoveTowards(watch, 1 - watchTo, dt * 3.2f); seen = watch > .35f; var to = seen ? all.Where(e => e.step == 1).Select(e => e.k.a.Head.position).DefaultIfEmpty(My.a.Head.position).First() : W(new Vector3(Xg - 6, 1.5f, 6)); sam.lookW = 1; sam.look = to; SamAt(new Vector2(Xg - .55f, LaneY(0) + 1.45f), Vector2.Lerp(new Vector2(-1, .6f), new Vector2(.25f, -1), Mathf.SmoothStep(0, 1, watch)));
    }
    IEnumerator Hoist() { if (all.Any(e => e.step == 1)) { Snd("creak", .25f, 1.4f); if (Us.step == 1 && sayIn < 0) { sayIn = 2; Sam("옳지, 높이 뛰어 봐!", "이것도 먹어 봐라."); } } for (float t = 0; t < 1.9f; t += Time.deltaTime) { hoist = .17f * Mathf.SmoothStep(0, 1, t / .3f) * Mathf.SmoothStep(0, 1, (1.9f - t) / .35f); yield return null; } hoist = 0; }
    IEnumerator Caught(Eater e)
    {
        e.pen = 2.2f; e.hand = false; Play(Whistle, .55f); e.k.a.reachW = 0; if (e == Us) { caught++; hud.bigX = 380; hud.Big("반칙!", .9f, Pale); Sam("손 뒤로! 처음부터 다시!", "선생님 다 보고 있다!"); } else { Sam("덕배! 손!", "박덕배, 손 뒤로!"); if (Near(Deok) > .3f) StartCoroutine(After(.9f, () => { if (live) Tell(Deok, "아 저 손 안 썼는데요!", "그냥 간지러워서 긁은 건데!"); })); } e.k.a.Face(4); e.k.a.Kick(12, 120); if (e.bites > 0) e.bites--; yield return new WaitForSeconds(1.5f); if (live) e.k.a.Face(0);
    }

    // ── 머리 움직이기 ── x 옆(+가 자기 왼쪽), u 위, f 앞. 몸이 통째로 따라감
    void Body(Eater e, float dt)
    {
        var k = e.k; e.pen -= dt; if (e.step == 1)
        {
            k.set = true; k.m.v = Vector2.zero; k.m.p = Vector2.MoveTowards(k.m.p, new Vector2(Xg + .10f, e.y), dt * 2); k.m.yaw = Mathf.MoveTowardsAngle(k.m.yaw * Mathf.Rad2Deg, 0, 400 * dt) * Mathf.Deg2Rad; k.a.Go(Dwi.Add(Sx, -e.x * 10).Add(Uy, Mathf.Min(e.u, .055f) * 10).Add(Fz, e.f * 10), 9, .85f); k.f.tiptoe = Mathf.Lerp(k.f.tiptoe, Mathf.Clamp01(e.u / .06f), dt * 12); var tgt = W(Bit(e)); float o = Mathf.MoveTowards(e.open, 0, dt * 3); e.open = o; if (e.latched) { e.n.tug = Mathf.Clamp01((e.p - Mouth(e) - e.off).magnitude * 12 + e.hold); e.p = Mouth(e) + e.off; e.v = Vector3.zero; } else { e.n.tug = 0; if (e.open > 0 || (Mouth(e) - Bit(e)).magnitude < .12f) e.n.Come(e.open > 0 ? e.n.Lips + e.n.Way * .02f : tgt, 1); }
            if (e.hand) { k.a.reach = W(e.p + new Vector3(-.01f, .02f, -.03f)); k.a.reachW = Mathf.MoveTowards(k.a.reachW, 1, dt * 7); } else k.a.reachW = Mathf.MoveTowards(k.a.reachW, 0, dt * 6);
        }
        else if (e.step == 3) { k.set = true; k.m.v = Vector2.zero; k.m.p = Vector2.MoveTowards(k.m.p, new Vector2(Xf - .47f, e.y), dt * 2); k.m.yaw = Mathf.MoveTowardsAngle(k.m.yaw * Mathf.Rad2Deg, 0, 400 * dt) * Mathf.Deg2Rad; float dig = e.dig ? 1 : 0; k.a.Go(Bow.Add(Sx, -e.x * 9).Add(Fz, e.f * 9).Add(Uy, -.45f * dig), e.dig ? 9 : 7, .8f); k.f.tiptoe = 0; k.a.reachW = 0; }
        else { k.set = false; k.f.tiptoe = 0; k.a.reachW = 0; if (live) k.a.Off(); }
        Pose(k, dt); if (e.step == 4 && e.candy) { e.candy.position = e.n.Lips + e.n.Way * .010f; e.candy.rotation = k.a.transform.rotation; } if (e.step >= 3) Powder(k, e.powder);
    }
    // 몸짓이랑 실제 입 자리를 맞춤. at은 입이 갔으면 하는 자리
    void Lead(Eater e, Vector3 at, float dt, float rate) { var m = Mouth(e); var d = at - m; float q = 1 - Mathf.Exp(-rate * dt); e.x = Mathf.Clamp(e.x + d.z * q, -.26f, .26f); e.u = Mathf.Clamp(e.u + d.y * q, -.20f, .10f); e.f = Mathf.Clamp(e.f + d.x * q, -.12f, .28f); }

    void Run_(Eater e, float dt, bool go, float fast) { var k = e.k; float to = e.step == 0 ? Xg + .02f : e.step == 2 ? Xf - .55f : 99; k.want = go ? new Vector2(1, Mathf.Clamp((e.y - k.m.p.y) * 2, -.5f, .5f)).normalized * fast : Vector2.zero; Drive(k, dt, 9); Aim(k.m, Vector2.right, dt, 9); if (k.m.p.x > to) Arrive(e); if (e.step == 4 && k.m.p.x > Xe && !e.done) { e.done = true; e.rank = ++ranks; e.time = clock; if (e.k == Deok) Tell(Deok, "내가 일등이다! 퉤퉤.", "들어왔다! 아 입에 밀가루!"); } }
    void Arrive(Eater e) { e.step++; e.wait = 0; e.k.m.v = Vector2.zero; e.x = e.u = e.f = 0; if (e != Us) return; if (e.step == 1) { phase = "과자"; want = new Vector2(0, 0); Mi(true); talk.Hint("마우스", "머리", "왼쪽 단추 누르고 있기", "물고 당기기", "Space", "깡충", "E", "몰래 손 쓰기"); hud.Tag("과자 세 입", "물고 휙 당기기"); } else if (e.step == 3) { phase = "밀가루"; Mi(false); talk.Hint("마우스", "머리", "누르고 있기", "후 불기", "톡 누르기", "얼굴 박기"); hud.Tag("밀가루 속 엿 찾기", "보이면 톡"); } }
    Vector3 aimAt; void Mi(bool snack) { Eye(false); son.Hide(); left.Hide(); cam.clear = true; aimAt = snack ? new Vector3(Us.k.m.p.x + .16f, 1.0f, Us.y) : new Vector3(Xf - .02f, .36f, Us.y); press_ = 0; }
    float press_, hopT = 9, hopV; void Shots(float dt)
    {
        if (Us.step == 1) { var c = new Vector3(Xg + .16f, 1.06f, Us.y); Glide(c + new Vector3(1.12f, .10f, -.62f), c + new Vector3(-.05f, .03f + My.a.hop * .4f, .13f), 40, .35f, false); } else if (Us.step == 3) { var c = new Vector3(Xf - .06f, .26f, Us.y); Glide(c + new Vector3(.34f, .34f, -.98f), c + new Vector3(-.08f, .07f, .0f), 42, .35f, false); } else { cam.clear = false; if (Us.step == 2 || Us.step == 4 || Us.step == 0) View(dt, 0); hud.Tag(Us.step == 4 ? "결승선으로!" : Us.step == 2 ? "쟁반으로!" : "과자까지!", $"{1 + all.Count(e => e != Us && (e.done || e.step > Us.step || e.step == Us.step && e.k.m.p.x > My.m.p.x + .1f))}등"); }
    }
    void Mine(Eater e, float dt)
    {
        var k = e.k; if (e.step % 2 == 0) { bool go = On(Key.W) || On(Key.UpArrow); Run_(e, dt, go, On(Key.LeftShift) ? 3.3f : 3.5f); return; } e.wait += dt; if (e.pen > 0) { Lead(e, new Vector3(k.m.p.x + .08f, .98f, e.y), dt, 6); return; } var cr = stage.InverseTransformDirection(cam.transform.right); var flat = new Vector3(cr.x, 0, cr.z).normalized; bool on = MouseOn;
        if (e.step == 1)
        {
            float heavy = 1; if (e.latched) { var pull = (e.p - Node(e)).magnitude - Len(e); heavy = Jjon.Heavy(Mathf.Max(0, pull) * 9); } aimAt += (flat * stroke.x + Vector3.up * stroke.y) * 1.15f * heavy; var c = new Vector3(Xg + .24f, 1.0f, e.y); var o = aimAt - c; aimAt = c + new Vector3(Mathf.Clamp(o.x, -.20f, .22f), Mathf.Clamp(o.y, -.20f, .13f), Mathf.Clamp(o.z, -.22f, .22f)); if (!e.latched) aimAt.x = Mathf.Lerp(aimAt.x, Mathf.Clamp(e.p.x - .035f, c.x - .16f, c.x + .14f), 1 - Mathf.Exp(-7 * dt)); Lead(e, aimAt, dt, 16);
            hopT += dt; if (Down(Key.Space) && hopT > .62f && !e.hand) { hopT = 0; k.a.Kick(1, -.9f); Snd("step", .4f, 1.2f); } k.a.hop = hopT < .46f ? .74f * 4 * (hopT / .46f) * (1 - hopT / .46f) * .26f : 0; if (hopT >= .46f && hopT - dt < .46f) { Snd("tok", .3f, .7f); puffs.Dust(k.m.p, .3f, 4); k.a.Kick(1, -.6f); }
            if (on && !e.latched) { if (press_ == 0) Snd("jjeok", .10f, 1.5f); press_ += dt; e.open = .2f; if ((Mouth(e) - Bit(e)).magnitude < .062f) Latch(e); else if (press_ > .34f && press_ - dt <= .34f) { e.miss++; Snd("tok", .25f, 1.3f); e.v += new Vector3(.25f, 0, R(-.4f, .4f)); } } else if (!on) { if (e.latched) { e.latched = false; e.v = new Vector3(.2f, .1f, 0); } press_ = 0; }
            if (e.latched) { e.hold += dt * .10f; float st = Mathf.Max(0, (e.p - Node(e)).magnitude - Len(e)); if (st > .065f && stroke.magnitude > .0016f || st > .115f) Tear(e, Mathf.Clamp01(stroke.magnitude * 30 + .25f)); else if (st > .02f && Random.value < dt * 14) Snd("creak", .10f, 2.2f); if (!e.latched && press_ > 0) press_ = .4f; }
            // 몰래 손 쓰기
            if (On(Key.E)) { if (!e.hand && k.a.reachW < .05f) { cheats++; Snd("rustle", .2f, 1.3f); } e.hand = true; e.latched = false; e.hold += dt; e.p = Vector3.MoveTowards(e.p, Mouth(e) + new Vector3(.045f, .03f, 0), dt * .5f); if (seen && k.a.reachW > .5f) StartCoroutine(Caught(e)); else if ((e.p + Vector3.down * .045f - Mouth(e)).magnitude < .085f && e.hold > .55f) { e.hold = 0; Tear(e, .1f); } } else if (e.hand) { e.hand = false; e.v = Vector3.zero; }
            if (e.step == 1) hud.Tag($"과자 {3 - e.bites}입 남음", seen ? "선생님이 보는 중" : "선생님 딴 데 봄");
        }
        else
        {
            aimAt += (flat * stroke.x + Vector3.Cross(flat, Vector3.up) * -stroke.y * -1) * 1.0f; var c = new Vector3(Xf, 0, e.y); var o = new Vector2(aimAt.x - c.x, aimAt.z - c.z); o = Vector2.ClampMagnitude(o, .235f); aimAt = new Vector3(c.x + o.x, .30f, c.z + o.y); Over(e, o, on, dt);
        }
    }
    // ── 밀가루 ──
    void Tray(Eater e)
    {
        e.tray = Prop("flour", new Vector3(Xf, 0, e.y), R(0, 360)); e.h = new float[Gn * Gn]; e.pow = new Mesh(); e.pow.MarkDynamic(); float sd = R(0, 50); for (int i = 0; i < Gn * Gn; i++) { var q = Cell(i); float r = q.magnitude / Gr; e.h[i] = r > 1.02f ? 0 : (.030f * Mathf.Sqrt(Mathf.Max(0, 1 - r * r)) + .012f) * (.82f + .5f * Mathf.PerlinNoise(sd + q.x * 9, q.y * 9)); } var g = new GameObject("밀가루"); g.transform.SetParent(stage, false); g.transform.localPosition = new Vector3(Xf, .049f, e.y); g.AddComponent<MeshFilter>().sharedMesh = e.pow; var rd = g.AddComponent<MeshRenderer>(); rd.sharedMaterial = Stuff.One.Plain(new Color32(250, 247, 238, 255), .02f); set_.Add(g); var t = new List<int>(); for (int y = 0; y < Gn - 1; y++) for (int x = 0; x < Gn - 1; x++) { int a = y * Gn + x; if (Cell(a).magnitude > Gr && Cell(a + Gn + 1).magnitude > Gr) continue; t.AddRange(new[] { a, a + Gn, a + 1, a + 1, a + Gn, a + Gn + 1 }); } e.pow.vertices = new Vector3[Gn * Gn]; e.pow.triangles = t.ToArray(); Heap(e); float an = R(0, 6.28f), rr = R(.06f, .19f); e.hide = Dir(an) * rr; e.candy = Prop("candy", new Vector3(Xf + e.hide.x, .056f, e.y + e.hide.y), R(0, 360));
    }
    static Vector2 Cell(int i) => new Vector2(i % Gn / (Gn - 1f) - .5f, i / Gn / (Gn - 1f) - .5f) * 2 * (Gr + .012f);
    void Heap(Eater e) { var v = new Vector3[Gn * Gn]; for (int i = 0; i < v.Length; i++) { var q = Cell(i); float r = q.magnitude; if (r > Gr) q *= Gr / r; v[i] = new Vector3(q.x, e.h[i] - (r > Gr ? .004f : 0), q.y); } e.pow.vertices = v; e.pow.RecalculateNormals(); e.pow.RecalculateBounds(); }
    float Deep(Eater e, Vector2 o) { float s = 0, w = 0; for (int i = 0; i < Gn * Gn; i++) { float d = (Cell(i) - o).magnitude; if (d < .040f) { s += e.h[i]; w++; } } return w > 0 ? s / w : 0; }
    void Carve(Eater e, Vector2 o, float r, float k) { for (int i = 0; i < Gn * Gn; i++) { float d = (Cell(i) - o).magnitude; if (d < r) e.h[i] = Mathf.Max(0, e.h[i] - k * (1 - d / r * (d / r))); } Heap(e); }
    void Over(Eater e, Vector2 o, bool on, float dt)
    {
        var at = new Vector3(Xf + o.x - .02f, e.dig ? .075f : .205f, e.y + o.y); Lead(e, at, dt, 14); if (e.dig) return; bool blow = on && press_ > .16f; if (on) press_ += dt; if (blow) { if (e.blowT <= 0) { Sfx.Play(ear, Hoo, .55f * Near(e.k), R(.95f, 1.1f)); e.blowT = .42f; } } e.blowT -= dt; e.n.blow = Mathf.MoveTowards(e.n.blow, blow ? .85f : 0, dt * 8); if (blow) Blow(e, o, dt); if (!on && press_ > 0) { if (press_ <= .18f) StartCoroutine(Dig(e, o)); press_ = 0; }
    }
    void Blow(Eater e, Vector2 o, float dt) { float d = Deep(e, o); Carve(e, o, e == Us ? .105f : .085f, dt * (e == Us ? .072f : .034f)); e.powder = Mathf.Min(.9f, e.powder + dt * (d > .006f ? .10f : .01f)); if (d > .004f && Random.value < dt * 26) { var a = Dir(R(0, 6.28f)); Smoke(new Vector3(Xf + o.x + a.x * .04f, .09f, e.y + o.y + a.y * .04f), new Vector3(a.x * .5f + .25f, .22f, a.y * .5f), .13f, .9f, new Color(1, 1, .98f, .40f)); } }
    IEnumerator Dig(Eater e, Vector2 o)
    {
        e.dig = true; float d = Deep(e, o); yield return new WaitForSeconds(.11f); if (e.step != 3) { e.dig = false; yield break; } Sfx.Play(ear, Puk, .7f * Near(e.k), R(.9f, 1.1f)); Carve(e, o, .090f, .022f); e.powder = Mathf.Min(1, e.powder + (d > .006f ? .22f : .03f)); for (int i = 0; i < (d > .006f ? 11 : 3); i++) { var a = Dir(R(0, 6.28f)); Smoke(new Vector3(Xf + o.x, .09f, e.y + o.y), new Vector3(a.x * .7f, R(.25f, .8f), a.y * .7f), .19f, 1.1f, new Color(1, 1, .98f, .5f)); } if (e == Us) { cam.Shake(.12f); Rumble(.5f, .06f); } bool got = (o - e.hide).magnitude < .058f; yield return new WaitForSeconds(got ? .16f : .22f);
        if (got) { e.n.Bite(Yeot, .3f); if (e == Us) { Thud(.06f); hud.bigX = 380; hud.Big("찾았다!", .8f, Gold); } yield return new WaitForSeconds(.12f); e.dig = false; e.step = 4; e.candy.localScale = Vector3.one * 1.1f; e.k.a.Off(); e.k.a.Face(2); if (e == Us) { Eye(true); lookY = 0; phase = "뛰기"; talk.Hint("W", "결승선으로"); gwan.Up(0, .9f, 2); } else if (e.k == Deok && sayIn < 0) { sayIn = 3; Tell(Deok, "차자따!", "푸하! 찾았다!"); } yield break; }
        if (e == Us) { e.k.a.Kick(12, 120); Snd("sabak", .4f, 1.5f); yield return new WaitForSeconds(.38f); } e.dig = false; if (e == Us) { if (Random.value < .5f && sayIn < 0) { sayIn = 2.5f; Tell(My, "푸, 여기 아니네.", "에취! 콧구멍에 들어갔어.", "어디 있는 거야."); } e.k.a.Kick(12, -70); } }

    // ── 다른 애들 ──
    void Other(Eater e, float dt)
    {
        var k = e.k; float s = k.skill; if (e.done) { k.want = Vector2.zero; Drive(k, dt, 6); return; } if (e.step % 2 == 0) { Run_(e, dt, true, Mathf.Lerp(3.1f, 3.55f, s) * (k.id == 5 ? 1.03f : 1)); return; } e.wait += dt; e.next -= dt; if (e.pen > 0) { Lead(e, new Vector3(k.m.p.x + .08f, .98f, e.y), dt, 6); return; }
        if (e.step == 1)
        {
            if (e.hand) { e.hold += dt; e.p = Vector3.MoveTowards(e.p, Mouth(e) + new Vector3(.045f, .03f, 0), dt * .5f); if (seen && k.a.reachW > .5f) { StartCoroutine(Caught(e)); return; } if (e.hold > .75f) { e.hold = 0; e.hand = false; Tear(e, .1f); e.next = R(.6f, 1.2f); } return; }
            if (e.latched) { e.hold += dt; Lead(e, Node(e) + Vector3.down * (Len(e) + .05f + e.hold * .22f) + new Vector3(-.10f, 0, 0), dt, 8); if (e.hold > Mathf.Lerp(.55f, .30f, s)) { Tear(e, R(.2f, .8f)); e.next = R(.5f, 1.3f) * Mathf.Lerp(2.1f, .85f, s); } return; }
            var b = Bit(e) + e.v * Mathf.Lerp(-.02f, .07f, s); bool go = e.next < 0; Lead(e, new Vector3(b.x - (go ? .0f : .11f), b.y, b.z), dt, Mathf.Lerp(5, 11, s)); if (go) { e.open = .2f; if ((Mouth(e) - Bit(e)).magnitude < .058f) Latch(e); else if (e.next < -Mathf.Lerp(.30f, .5f, s)) { e.next = R(.4f, .9f) * Mathf.Lerp(1.7f, .8f, s); e.v += new Vector3(.3f, 0, R(-.4f, .4f)); if (k == Deok && !seen && Random.value < .22f) { e.hand = true; e.hold = 0; } } }
        }
        else
        {
            if (e.aim == 0) { e.aim = 1; e.off = V3(Dir(R(0, 6.28f)) * R(0, .16f), 0); e.next = R(.4f, .8f); } bool blow = k.id != 1; var o = new Vector2(e.off.x, e.off.z); var at = new Vector3(Xf + o.x - .02f, e.dig ? .075f : .20f, e.y + o.y); Lead(e, at, dt, 8); if (e.dig || e.wait < .4f) return; bool see = Deep(e, e.hide) < .011f; if (see && (o - e.hide).magnitude > .03f) { e.off = V3(e.hide + Dir(R(0, 6)) * .015f, 0); e.next = Mathf.Lerp(.7f, .3f, s); return; } if (blow && !see) { e.n.blow = .8f; Blow(e, o, dt); if (e.blowT <= 0) { e.blowT = .45f; Sfx.Play(ear, Hoo, .4f * Near(k), 1.1f); } e.blowT -= dt; } else e.n.blow = 0; if (e.next < 0) { if (!blow || see) { StartCoroutine(Dig(e, o)); e.next = Mathf.Lerp(1.5f, .75f, s); if (!see) e.off = V3(Dir(R(0, 6.28f)) * R(.03f, .19f), 0); } else { e.off = V3(Dir(R(0, 6.28f)) * R(.03f, .19f), 0); e.next = Mathf.Lerp(1.6f, .9f, s); } }
        }
    }

    float bt, bh; Vector2 bo; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kE = false; if (all.Count == 0) return; var e = Us; float dt = Mathf.Max(.004f, Time.deltaTime); if (e.step % 2 == 0) { kW = live; bt = 0; return; } bt += dt; var cr = stage.InverseTransformDirection(cam.transform.right); var flat = new Vector3(cr.x, 0, cr.z).normalized; Vector2 To(Vector3 d, bool floor) => floor ? new Vector2(Vector3.Dot(d, flat), Vector3.Dot(d, Vector3.Cross(flat, Vector3.up))) : new Vector2(Vector3.Dot(d, flat), d.y);
        if (e.step == 1) { if (e.latched) { press = true; bh += dt; mv = bh > .15f ? new Vector2(0, -26 * dt / .016f) : Vector2.zero; return; } bh = 0; var b = Bit(e) + e.v * .05f; var d = To(b - Mouth(e), false); mv = Vector2.ClampMagnitude(d / 1.15f / .0004f * Mathf.Lerp(.10f, .35f, skill), 60) + new Vector2(Bell(), Bell()) * (1 - skill) * 9; if (hoist > .08f && Time.frameCount % 40 < 3) kSpace = true; press = bt > .5f && ((Mouth(e) - Bit(e)).magnitude < .085f || press_ > 0 && press_ < .4f) && Time.time % Mathf.Lerp(1.6f, .8f, skill) < .5f; }
        else { if (bo == Vector2.zero || bt > 1.0f) { bt = 0; float best = -1; for (int i = 0; i < 1 + (int)(skill * 7); i++) { var c = Dir(R(0, 6.28f)) * R(.02f, .19f); float q = Deep(e, c); if (q > best) { best = q; bo = c; } } } bool see = Deep(e, e.hide) < .011f; var go = see ? e.hide : bo; var now = new Vector2(aimAt.x - Xf, aimAt.z - e.y); var dd = new Vector3(go.x - now.x, 0, go.y - now.y); mv = Vector2.ClampMagnitude(To(dd, true) / .0004f * .25f, 50); if (see && dd.magnitude < .03f) press = Time.frameCount % 20 < 3; else if (!see) press = skill > .5f ? bt > .25f && bt < .95f : bt > .5f && bt < .58f; }
    }
}
