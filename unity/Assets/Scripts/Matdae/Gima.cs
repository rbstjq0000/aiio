using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 기마전. 셋이 말이 되고 하나가 올라탐. 상대 모자를 벗기면 이김. 모자는 턱에 고무줄이 걸려 있어서 쥐고 확 당겨야 벗겨지고, 놓치면 탁 하고 돌아감
// 마우스가 오른손. 상대 손이 모자 근처에 왔을 때 쳐내면 상대 팔이 벌어짐. Space는 뒤로 젖히기. 달려들면(Shift) 상대가 휘청하는데, 옆으로 비키면 내가 등을 보임
public class Gima : Undong
{
    public static float hard = .3f; const float H = .50f, Pop = .30f, Tight = .68f;      // 처음엔 모자가 꽉 끼고, 당길수록 헐거워짐
   
    protected override string[] Hello => new[] { "야, 나 모자 끈 두 번 묶었다. 절대 안 벗겨져.", "우리 말은 동수가 앞이다. 너네 큰일 났다." }; protected override string[] Again => new[] { "야, 나 아직 안 내려왔어. 한 판 더 해.", "모자 도로 쓰고 한 판만 더 하자." };
    protected override Vector3 Behind => new Vector3(2.7f, 1.5f, -.2f);
    static readonly Acting.Pose Ride_ = new Acting.Pose().Hip(0, -.10f, -.03f, 4).Back(6, 0, 0, 6, 0, 0).Head(-6).Hand(.24f, .80f, .26f, -.22f, .74f, .22f).Elbow(1.0f, 1.0f, .5f, .5f).Foot(.13f, .13f, .20f, -.13f, .13f, .20f).Tip(8, 8, 26, -26), In_ = new Acting.Pose().Hip(0, -.06f, .10f, 22).Back(16, -8, 0, 12, -8, 0).Head(-26).Hand(.24f, .86f, .34f, -.22f, .74f, .22f).Elbow(.7f, 1.0f, .4f, .5f).Foot(.13f, .13f, .16f, -.13f, .13f, .16f).Tip(14, 14, 26, -26), Back_ = new Acting.Pose().Hip(0, -.12f, -.10f, -22).Back(-16, 0, 0, -12, 0, 0).Head(14).Hand(.36f, .74f, .16f, -.30f, .66f, .18f).Elbow(.8f, .8f, .6f, .6f).Foot(.13f, .15f, .26f, -.13f, .15f, .26f).Tip(-4, -4, 26, -26), Jolt_ = new Acting.Pose().Hip(.03f, -.10f, -.04f, -8, 0, 8).Back(-6, 10, 10, -6, 10, 8).Head(4, 0, -10).Hand(.52f, 1.02f, .06f, -.50f, .92f, .10f).Elbow(1.2f, 1.2f, .4f, .4f).Foot(.13f, .13f, .20f, -.13f, .13f, .20f).Tip(4, 4, 26, -26);
    static AudioClip Ppok => Sfx.New("모자 뽁", .3f, (t, r) => Mathf.Sin(6.2832f * (260 * t + 900 * t * t)) * .7f * Mathf.Exp(-t * 26) + ((float)r.NextDouble() - .5f) * .5f * Mathf.Exp(-t * 60)); static AudioClip Gomu => Sfx.New("고무줄 탁", .28f, (t, r) => Mathf.Sin(6.2832f * (170 + 60 * Mathf.Exp(-t * 30)) * t) * .55f * Mathf.Exp(-t * 18) + ((float)r.NextDouble() - .5f) * .9f * Mathf.Exp(-t * 130)); static AudioClip Kkik => Sfx.New("고무줄 끼익", .12f, (t, r) => (Mathf.Repeat(t * (240 + 700 * t), 1) - .5f) * .24f * Mathf.Sin(Mathf.PI * Mathf.Min(1, t / .12f))); static AudioClip Chal => Sfx.New("손목 찰싹", .14f, (t, r) => ((float)r.NextDouble() * 2 - 1) * (Mathf.Exp(-t * 70) + .3f * Mathf.Exp(-Mathf.Abs(t - .012f) * 260)) * .7f); static AudioClip Dugu => Sfx.New("말 발굽", .22f, (t, r) => { float y = 0; foreach (float a in new[] { 0f, .055f, .10f }) if (t > a) y += Mathf.Sin(6.2832f * (80 - 90 * (t - a)) * (t - a)) * Mathf.Exp(-(t - a) * 34); return y * .5f + ((float)r.NextDouble() - .5f) * .15f * Mathf.Exp(-t * 22); });

    class Rd { public int t; public Kid k; public Kid[] h; public Vector2 p, v; public float yaw, hx, hy, dep, lean, dodge = -1, dcool, swat = -1, scool, jolt, stun, charge = -1, wind = 1, loose, step, near_, seenGrip, modeT, goal = 1.7f, spin = 1, react, plan, feel, eased; public bool grip, lost, hit_; public Transform cap; public Vector3 off, home; public Vector2 want, hand; public bool wantGrip, wantSwat, wantDodge, wantCharge; public Cord[] band = new Cord[2]; }
    readonly Rd[] rd = { new Rd(), new Rd() }; Rd Me_ => rd[0]; Rd He => rd[1]; bool live; int won_ = -1; float clock, sayIn, look_, anT; bool jun; string an = ""; static int junN; readonly List<string> han = new List<string>(); int swats, snaps, charges, grabs; string why = "";
    static Vector2 Fo(Rd r) => Dir(r.yaw); static Vector2 Ri(Rd r) => -Turn90(Dir(r.yaw));

    protected override IEnumerator Rounds()
    {
        score[0] = score[1] = 0; hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); swats = snaps = charges = grabs = 0; int n = 0; while (score[0] < 2 && score[1] < 2) yield return Bout(++n); bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .12f : -.12f), .05f, .95f); foreach (var k in kid) { k.set = false; k.a.hop = 0; k.a.reachW = k.a.reachW2 = 0; }
        foreach (var r in rd) { Tuft(r.k, 1); r.cap.gameObject.SetActive(false); foreach (var b in r.band) b?.Hide(); } yield return Team(win, win ? "청군 승!" : "백군 승!", null);
    }
    IEnumerator Bout(int n)
    {
        phase = "모임"; talk.Hint(); Fresh_(); live = false; won_ = -1; why = ""; clock = 0; sayIn = 2; anT = 0; an = ""; jun = false; han.Clear(); close = 1; foreach (var g in set_) if (g) Destroy(g); set_.Clear();
        for (int t = 0; t < 2; t++) { float sk = rd[t].feel; rd[t] = new Rd { t = t, k = t == 0 ? My : Deok, h = t == 0 ? new[] { kid[2], kid[3], kid[7] } : new[] { kid[5], kid[4], kid[9] }, p = new Vector2(t == 0 ? -3.4f : 3.4f, -1.4f), yaw = t == 0 ? 0 : Mathf.PI, hx = .22f, hy = 1.22f, spin = Random.value < .5f ? 1 : -1 }; var r = rd[t]; r.cap = Prop(t == 0 ? "capA" : "capB", Vector3.zero); r.cap.localScale = new Vector3(1.09f, 1.36f, 1.09f); Tuft(r.k, 0); for (int i = 0; i < 2; i++) { r.band[i] = new Cord(stage, thread, 6, 5); set_.Add(r.band[i].go); } r.k.set = true; foreach (var h in r.h) h.set = true; } Deok.skill = Mathf.Clamp01(.10f + hard * .9f);
        kid[6].m.Stand(new Vector2(-3.4f, 3.6f), -.9f); kid[8].m.Stand(new Vector2(3.4f, 3.6f), -2.2f); SamAt(new Vector2(-.4f, 3.7f), new Vector2(.1f, -1)); look_ = 0; for (int i = 0; i < 4; i++) Body(.05f); Eye(true); cam.Cut(); See_(1, true); hud.Tag($"{n}번째 판", $"청군 {score[0]}, 백군 {score[1]}"); if (n == 1) Sam("머리카락은 잡지 마라!"); else Voice.Say(mouth1, "자, 다시 자리로!", .60f, .30f); for (float t = 0; t < 1.9f; t += Time.deltaTime) { stroke = Pad.Stroke(); Body(Time.deltaTime); See_(Time.deltaTime); yield return null; }
        Play(Drum, .7f); Play(Whistle, .4f); hud.Big("시작!", .6f, Gold); gwan.Up(0, .8f, 1.5f); gwan.Up(1, .8f, 1.5f); live = true; phase = "싸움";
        while (won_ < 0) { float dt = Time.deltaTime; clock += dt; sayIn -= dt; stroke = Pad.Stroke(); Mine(dt); Think(He, Me_, Deok.skill, dt); int m = Mathf.Max(1, Mathf.CeilToInt(dt / .012f)); for (int i = 0; i < m; i++) { Tick(Me_, He, dt / m); Tick(He, Me_, dt / m); Bump_(); } Body(dt); See_(dt); Mal_(dt); Annae(dt); yield return null; }
        live = false; score[won_]++; hud.Tag($"{n}번째 판", $"청군 {score[0]}, 백군 {score[1]}"); last = $"{n}판 {(won_ == 0 ? "이김" : "짐")} {score[0]}:{score[1]} {clock:0.0}초, 쥠 {grabs} 쳐냄 {swats} 도로 튕김 {snaps} 들이받기 {charges}"; phase = "벗겨짐"; talk.Hint(); var w = rd[won_]; var l = rd[1 - won_]; Thud(.12f); cam.Shake(.4f); Rumble(1, .15f); gwan.Up(won_, 1, 2.6f); w.k.a.Face(2); l.k.a.Face(4); foreach (var h in w.h) h.a.Face(2); foreach (var h in l.h) h.a.Face(4); StartCoroutine(After(.35f, () => Malhae(w.k, "벗김", true))); int cho = Mathf.Clamp(Mathf.RoundToInt(clock), 1, 99); StartCoroutine(After(1.7f, () => Malhae(l.t == 1 ? Deok : l.h[(n + bouts) % 3], "뺏김", true, Su(cho))));
        for (float t = 0; t < 2.2f; t += Time.deltaTime) { float dt = Time.deltaTime; clock += dt; foreach (var r in rd) { r.v = Vector2.MoveTowards(r.v, Vector2.zero, dt * 5); r.p += r.v * dt; } w.hx = Mathf.Lerp(w.hx, .26f + .05f * Mathf.Sin(t * 12), dt * 8); w.hy = Mathf.Lerp(w.hy, 1.98f, dt * 8); w.dep = Mathf.Lerp(w.dep, .10f, dt * 8); l.hx = Mathf.Lerp(l.hx, .10f, dt * 6); l.hy = Mathf.Lerp(l.hy, 1.62f, dt * 6); l.dep = Mathf.Lerp(l.dep, .04f, dt * 6); Body(dt); See_(dt); yield return null; }
    }
    static string Su(int n) { const string o = "영일이삼사오육칠팔구"; return (n >= 20 ? o[n / 10].ToString() : "") + (n >= 10 ? "십" : "") + (n % 10 > 0 ? o[n % 10].ToString() : ""); }
    void Tuft(Kid k, float s) { foreach (var x in k.a.GetComponentsInChildren<Transform>()) if (x.name == "Tuft") x.localScale = Vector3.one * Mathf.Max(.001f, s); }
    protected override void Wipe() { Tuft(My, 1); Tuft(Deok, 1); foreach (var k in kid) { k.set = false; k.a.hop = 0; k.a.reachW = k.a.reachW2 = 0; } base.Wipe(); }

    // ── 자리 ──
    Vector3 HandAt(Rd r) => V3(r.p + Fo(r) * r.dep + Ri(r) * r.hx, r.hy);
    // 저쪽 모자가 내 쪽에서 봤을 때 어디인지. x 오른쪽, y 높이, z 앞
    Vector3 See2(Rd r, Rd o) { var q = o.home; var d = new Vector2(q.x, q.z) - r.p; return new Vector3(Vector2.Dot(d, Ri(r)), q.y, Vector2.Dot(d, Fo(r))); }
    bool Busy_(Rd r) => r.jolt > 0 || r.stun > 0 || r.dodge >= 0;
    float Slant(Transform c) => Mathf.Clamp(Vector3.Dot(c.right, stage.TransformDirection(F3(Ri(Me_)))), .55f, 1);      // 비스듬히 보니 화면에서 마우스만큼 가게 늘려 줌
    void Mine(float dt)
    {
        var r = Me_; r.want = Keys(2.5f); r.wantCharge = Down(Key.LeftShift); r.wantDodge = Down(Key.Space); r.wantSwat = Pad.Undo || Down(Key.E); r.wantGrip = MouseOn; var c = cam.transform; var d = Ttara.On(c.position, c.rotation, cam.GetComponentInChildren<Camera>().fieldOfView, W(HandAt(r)), -Vector3.ProjectOnPlane(c.forward, Vector3.up).normalized, stroke, 1.15f); r.hand = new Vector2(Vector3.Dot(d, c.right) / Slant(c), d.y);
    }
    void Tick(Rd r, Rd o, float dt)
    {
        r.dcool -= dt; r.scool -= dt; r.jolt -= dt; r.stun -= dt; r.wind = Mathf.Clamp01(r.wind + dt * (r.charge >= 0 ? -.5f : .16f)); var to = o.p - r.p; float D = to.magnitude; bool busy = Busy_(r);
        // 말
        if (r.wantCharge && r.charge < 0 && r.wind > .45f && r.jolt <= 0) { r.wantCharge = false; r.charge = 0; r.wind -= .35f; r.hit_ = false; charges += r.t == 0 ? 1 : 0; Snd("hwak", .5f, .8f); puffs.Dust(r.p, .9f, 10); Shout(r.h[r.t * 2], r.t == 0 ? "간다아!" : "돌격!"); if (r.t == 0) cam.Punch(.3f); }
        if (r.charge >= 0) { r.charge += dt; r.v = Vector2.Lerp(r.v, Fo(r) * 4.3f, 1 - Mathf.Exp(-7 * dt)); if (r.charge > .62f) { r.charge = -1; r.eased = .45f; } } else { r.eased -= dt; float g = r.eased > 0 ? 2.2f : 5.5f; r.v = Vector2.MoveTowards(r.v, r.jolt > 0 ? Vector2.zero : r.want * (r.grip || o.grip ? .5f : 1), g * dt); }
        r.p += r.v * dt; r.p = new Vector2(Mathf.Clamp(r.p.x, -7.5f, 7.5f), Mathf.Clamp(r.p.y, -4.9f, 2.3f)); float a = Mathf.Atan2(to.y, to.x), turn = r.charge >= 0 ? .5f : r.eased > 0 ? 1.0f : 3.4f; r.yaw += Mathf.Clamp(Mathf.DeltaAngle(r.yaw * Mathf.Rad2Deg, a * Mathf.Rad2Deg) * Mathf.Deg2Rad, -turn * dt, turn * dt); r.step += r.v.magnitude * dt; if (r.step > .55f) { r.step = 0; Sfx.Play(ear, Dugu, .28f * Mathf.Clamp01(r.v.magnitude / 2.5f), R(.9f, 1.1f)); puffs.Dust(r.p, .35f, 3); }
        // 젖히기, 쳐내기
        if (r.wantDodge && r.dcool <= 0 && r.jolt <= 0 && !r.grip) { r.dodge = 0; r.dcool = 1.05f; Snd("hwik", .35f, .9f); if (o.grip) { o.hy += .02f; } } r.wantDodge = false; if (r.dodge >= 0) { r.dodge += dt; if (r.dodge > .46f) r.dodge = -1; } if (r.wantSwat && r.scool <= 0 && r.jolt <= 0 && r.stun <= 0) { r.swat = 0; r.scool = .62f; Snd("hwik", .3f, 1.4f); } r.wantSwat = false;
        if (r.swat >= 0) { r.swat += dt; if (r.swat > .05f && r.swat < .20f && r.near_ < .42f && o.stun <= 0 && D < 1.6f) { if (r.t == 0) swats++; Sfx.Play(ear, Chal, .8f); if (o.grip) Let_(o, r); o.stun = .55f; r.scool = .12f; r.swat = .2f; o.hx += .34f; o.hy -= .10f; o.k.a.Kick(4, 130); Thud(.04f); Rumble(.5f, .06f); puffs.Spark(o.home + (r.home - o.home) * .8f, Vector3.up, 4); if (r.t == 1) Ha(Deok, "쳐냄", 1.6f); } if (r.swat > .30f) r.swat = -1; }
        // 손
        var c = See2(r, o); float eng = Mathf.Clamp01((1.75f - D) / .5f), most = .74f; float dep = Mathf.Lerp(.30f, Mathf.Clamp(c.z - .03f, .25f, most), eng * Mathf.Clamp01(1.5f - new Vector2(r.hx - c.x, r.hy - c.y).magnitude * 2.2f)); if (busy) { r.hx = Mathf.Lerp(r.hx, .40f, dt * 7); r.hy = Mathf.Lerp(r.hy, 1.20f, dt * 7); dep = .22f; if (r.grip) Let_(r, o); r.hand = Vector2.zero; }
        float pull = r.grip ? (HandAt(r) - o.home).magnitude : 0; r.hx = Mathf.Clamp(r.hx + r.hand.x * (r.grip ? 1 - Mathf.Clamp01(pull * Mathf.Lerp(1.6f, 1.2f, o.loose)) : 1), -.55f, .72f); r.hy = Mathf.Clamp(r.hy + r.hand.y * (r.grip ? 1 - Mathf.Clamp01(pull * Mathf.Lerp(1.6f, 1.2f, o.loose)) : 1), .80f, 2.05f); r.hand = Vector2.zero; r.dep = Mathf.Lerp(r.dep, r.grip ? Mathf.Clamp(c.z - pull * .45f, .15f, most) : dep, 1 - Mathf.Exp(-14 * dt)); var hp = HandAt(r); o.near_ = Mathf.Min((hp - o.home).magnitude, (hp - o.home + Vector3.up * .15f).magnitude); bool can = c.z < most + .24f && Mathf.Abs(r.hx - c.x) < .135f && Mathf.Abs(r.hy - c.y) < .15f && !busy && c.z > .1f;
        if (!r.grip && r.wantGrip && can && r.react <= 0) { r.grip = true; r.feel = 0; grabs += r.t == 0 ? 1 : 0; Snd("sarak", .7f, 1.2f); if (r.t == 0) { Rumble(.45f, .05f); cam.Punch(.25f); } else { Rumble(.6f, .08f); cam.Shake(.15f); } o.k.a.Face(3); Ha(o.k, "잡힘", 1.2f); } r.react -= dt;
        if (r.grip) { r.feel += dt; pull = (HandAt(r) - o.home).magnitude; if (pull > .10f && Random.value < dt * 14) Sfx.Play(ear, Kkik, .3f, .8f + pull * 1.6f); if (!r.wantGrip) Let_(r, o); else if (pull > Mathf.Lerp(Tight, Pop, o.loose)) { won_ = r.t; o.lost = true; Sfx.Play(ear, Ppok, 1); Sfx.Play(ear, Gomu, .6f, 1.5f); puffs.Spark(o.home, Vector3.up, 8); o.k.a.Kick(3, 260); } else if (c.z > most + .55f) Let_(r, o); }
    }
    // 놓치면 고무줄이 탁
    void Let_(Rd r, Rd o) { if (!r.grip) return; float p = (HandAt(r) - o.home).magnitude; r.grip = false; r.react = .30f; o.loose = Mathf.Min(1, o.loose + .10f + p * 1.1f); if (p > .08f) { snaps++; Sfx.Play(ear, Gomu, .5f + p); o.k.a.Kick(3, -160 * p); Ha(o.k, "따가움", 2); } o.k.a.Face(6); }
    // 말끼리 어깨를 비껴 붙음. 세게 부딪치면 느린 쪽이 휘청
    void Bump_()
    {
        var a = Me_; var b = He; Vector2[] Pt(Rd r) => new[] { r.p + Fo(r) * .36f, r.p, r.p - Fo(r) * .28f }; float[] R_ = { .22f, .30f, .36f }; var A = Pt(a); var B = Pt(b); for (int i = 0; i < 3; i++) for (int j = 0; j < 3; j++) { var d = B[j] - A[i]; float l = d.magnitude, o = R_[i] + R_[j] - (i == 1 && j == 1 ? .0f : .02f) - l; if (o <= 0 || l < 1e-4f) continue; d /= l; var side = Turn90(Fo(a)) * (Vector2.Dot(d, Turn90(Fo(a))) >= 0 ? 1 : -1); var push = i == 0 && j == 0 ? (d * .55f + side * .45f).normalized : d; float v = Vector2.Dot(a.v - b.v, d); if (v > 2.3f && (a.charge >= 0 || b.charge >= 0)) { bool ma = Vector2.Dot(a.v, d) > Vector2.Dot(-b.v, d); Crash(ma ? a : b, ma ? b : a, d * (ma ? 1 : -1), v); } a.p -= push * o * .5f; b.p += push * o * .5f; if (v > 0) { a.v -= d * v * .6f; b.v += d * v * .6f; } A = Pt(a); B = Pt(b); }
    }
    void Crash(Rd r, Rd o, Vector2 d, float v) { if (r.hit_) return; r.hit_ = true; r.charge = -1; r.eased = .2f; r.stun = Mathf.Max(r.stun, .12f); bool brace = o.charge >= 0; o.jolt = brace ? .3f : .80f; if (brace) { r.jolt = .3f; o.charge = -1; } if (o.grip) Let_(o, r); o.v += d * 1.6f; o.loose = Mathf.Min(1, o.loose + .16f); Snd("kung", .9f, .9f); Thud(.07f); cam.Shake(.35f); Rumble(.9f, .12f); puffs.Dust((r.p + o.p) / 2, 1.2f, 16); o.k.a.Kick(4, 180); if (live && o.t == 1 && Ha(Deok, "흔들림", 3.2f, true)) { var h = o.h[Random.Range(0, 2)]; StartCoroutine(After(1.4f, () => { if (live) Malhae(h, "흔들림", true); })); } else if (live && o.t == 0) Ha(o.h[Random.Range(0, 3)], "흔들림", 2.6f, true); }

    // ── 말 ── 업은 애랑 탄 애가 티격태격. 같은 일로는 한 판에 한 번
    static readonly int[] Jun = { 3, 5, 2, 4, 7, 9 };
    bool Ha(Kid k, string when, float rest = 2.6f, bool must = false) { string q = (Blue(k) ? "청" : "백") + when; if (!must && sayIn > 0 || han.Contains(q) || !Malhae(k, when, must || k == My)) return false; han.Add(q); sayIn = rest; return true; }
    void Mal_(float dt)
    {
        if (!jun && clock > .7f) { jun = true; if (Malhae(kid[Jun[junN++ % 6]], "준비", true)) sayIn = 2.2f; } if (sayIn > 0) return;
        if (Me_.wind < .4f && Ha(Me_.h[Random.Range(0, 2)], "숨참") || He.wind < .4f && Ha(He.h[Random.Range(0, 2)], "숨참") || Me_.loose > .6f && Ha(kid[3], "헐렁") || He.loose > .6f && Ha(kid[Random.value < .5f ? 6 : 8], "헐렁")) return; if (sayIn < -1.2f && Random.value < dt * .4f) Ha(kid[Random.value < .5f ? 6 : 8], "응원");
    }
    // 떨어져 있을 때랑 붙었을 때 쓸 것만
    void Annae(float dt) { anT -= dt; string k = (Me_.p - He.p).magnitude > 2.6f ? "멂" : "붙음"; if (k == an || anT > 0) return; an = k; anT = 2.2f; if (k == "멂") talk.Hint("W A S D", "움직이기", "Shift", "들이받기"); else talk.Hint("왼쪽 단추", "누른 채 벗기기", "오른쪽 단추", "쳐내기", "Space", "뒤로 젖히기"); }

    // ── 몸 ──
    readonly Dictionary<int, Transform> hb_ = new Dictionary<int, Transform>(); Transform Hand_(Kid k) { if (!hb_.TryGetValue(k.id, out var t)) { foreach (var x in k.a.GetComponentsInChildren<Transform>()) if (x.name == "HandL") t = x; hb_[k.id] = t; } return t; }
    void Body(float dt)
    {
        foreach (var r in rd)
        {
            var f = Fo(r); var s = Ri(r); var o = rd[1 - r.t]; float bob = .016f * Mathf.Abs(Mathf.Sin(clock * 9)) * Mathf.Clamp01(r.v.magnitude); var k = r.k; k.m.p = r.p - f * .04f; k.m.yaw = r.yaw; k.m.v = Vector2.zero; k.m.lean = Vector2.zero; float D = (o.p - r.p).magnitude; k.a.Go(r.jolt > 0 ? Jolt_ : r.dodge >= 0 ? Back_ : live && D < 1.45f && r.stun <= 0 ? In_ : Ride_, r.dodge >= 0 ? 7 : r.jolt > 0 ? 6 : 4.2f, .6f); if (live && !r.grip && !o.grip) k.a.Face(r.jolt > 0 ? 3 : 6); Pose(k, dt); k.a.hop = H + bob;
            // 모자랑 고무줄
            var hb = k.f.HeadBone; var turn = k.f.HeadTurn; var home = L(hb.position + turn * new Vector3(0, .170f, -.004f)); r.home = home; if (r.cap) { var q = Quaternion.Inverse(stage.rotation) * turn * Quaternion.Euler(-7 * r.loose, 0, 16 * r.loose); var at = home; bool held = o.grip || r.lost; if (held) { at = HandAt(o) + Vector3.down * .10f; q = Quaternion.Slerp(q, Quaternion.Inverse(stage.rotation) * o.k.a.transform.rotation * (r.lost ? Quaternion.Euler(78, 0, 12) : Quaternion.Euler(-40, 0, 20)), r.lost ? 1 : .35f); if (r.lost) at = L(Hand_(o.k).position) - q * new Vector3(0, -.01f, .185f); } r.off = Vector3.Lerp(r.off, at - home, 1 - Mathf.Exp(-(held ? 40 : 26) * dt)); r.cap.localPosition = home + r.off; r.cap.localRotation = q; float pull = r.off.magnitude; for (int i = 0; i < 2; i++) { if (r.lost && pull > .9f || pull < .015f && false) { r.band[i].Hide(); continue; } float x = i == 0 ? .128f : -.128f; var a = r.cap.localPosition + q * new Vector3(x * 1.12f, .006f, 0); var chin = r.lost ? a + Vector3.down * .16f + q * new Vector3(x * .8f, 0, 0) : L(hb.position + turn * new Vector3(0, -.055f, .085f)); var mid = L(hb.position + turn * new Vector3(x * 1.06f, .02f, .03f)); var pts = new Vector3[6]; for (int j = 0; j < 6; j++) { float u = j / 5f; pts[j] = r.lost ? Vector3.Lerp(a, chin, u) + Vector3.down * .03f * Mathf.Sin(u * 3.14f) : Vector3.Lerp(Vector3.Lerp(a, mid, u), Vector3.Lerp(mid, chin, u), u); } r.band[i].Draw(pts, j => .0032f); } }
            // 오른손은 가는 데, 왼손은 쳐내거나 앞사람 머리를 짚음
            var hp = HandAt(r); k.a.reach = W(hp); k.a.reachW = Mathf.MoveTowards(k.a.reachW, r.jolt > 0 || r.dodge >= 0 ? 0 : 1, dt * 9); var lh = r.p + f * .30f - s * .10f; var lp = V3(lh, 1.12f); if (r.swat >= 0) { float u = Mathf.Clamp01(r.swat / .16f); var tgt = HandAt(o); lp = Vector3.Lerp(home + F3(f * .16f - s * .28f), Vector3.Lerp(home + F3(f * .22f + s * .10f), tgt, .4f), u); } else if (o.grip) lp = home + F3(f * .05f - s * .10f); k.a.reach2 = W(lp); k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, r.jolt > 0 || r.dodge >= 0 && r.swat < 0 ? 0 : 1, dt * (r.swat >= 0 ? 18 : 6));
            for (int i = 0; i < 3; i++)
            {
                var h = r.h[i]; float sd = i == 1 ? -1 : 1; h.m.p = r.p + (i == 0 ? f * .36f : -f * .29f + s * .235f * sd); h.m.yaw = r.yaw; h.m.v = r.v; h.m.lean = Vector2.zero; h.f.lean = Mathf.Lerp(h.f.lean, i == 0 ? 2 : 9, dt * 6); Pose(h, dt); if (live) h.a.Face(r.charge >= 0 ? 6 : r.jolt > 0 ? 3 : 0); h.a.reachW = h.a.reachW2 = 1; Vector3 Foot(float q) => V3(r.p + f * .16f + s * .235f * q, .585f + bob);
                if (i == 0) { h.a.reach = W(Foot(1)); h.a.reach2 = W(Foot(-1)); } else { var sh = W(V3(r.p + f * .30f + s * .11f * sd, .845f)); var ft = W(Foot(sd) + F3(-f * .07f)); if (sd > 0) { h.a.reach2 = sh; h.a.reach = ft; } else { h.a.reach = sh; h.a.reach2 = ft; } }
            }
        }
        foreach (int i in new[] { 6, 8 }) { var k = kid[i]; k.m.v = Vector2.zero; Aim(k.m, (Me_.p + He.p) / 2 - k.m.p, dt, 4); if (live && Random.value < dt * .4f) StartCoroutine(Hop(k.a, 2)); Pose(k, dt); }
    }
    void See_(float dt, bool cut = false)
    {
        var d = He.p - Me_.p; look_ = cut ? Mathf.Atan2(d.y, d.x) : look_ + Mathf.DeltaAngle(look_ * Mathf.Rad2Deg, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg) * Mathf.Deg2Rad * (1 - Mathf.Exp(-4 * dt)); lookY = -look_; var f = Dir(look_); var s = -Turn90(f); float D = d.magnitude; cam.clear = true; float far = Mathf.Clamp01((D - 1.3f) / 1.6f); var e = Me_.p - f * Mathf.Lerp(.98f, 1.75f, far) + s * Mathf.Lerp(1.42f, 1.05f, far); var at = Vector2.Lerp(Me_.p, He.p, Mathf.Lerp(.56f, .62f, far)); Glide(V3(e, Mathf.Lerp(1.78f, 2.0f, far)), V3(at, Mathf.Lerp(1.36f, 1.30f, far)), 50, .26f, cut); if (Me_.p.sqrMagnitude > 0) cam.roll = Mathf.Lerp(cam.roll, Me_.jolt > 0 ? 5 * Mathf.Sin(clock * 11) : 0, dt * 8);
    }

    // ── 덕배 머리 ── 떨어져 돌다가 붙었다 빠지고, 내가 달려들면 비키고, 손이 오면 쳐냄. 시험 손도 이걸 씀
    void Think(Rd r, Rd o, float sk, float dt)
    {
        var to = o.p - r.p; float D = to.magnitude; var n = to / Mathf.Max(.1f, D); var c = See2(r, o); float heat = Mathf.Clamp01(clock / 30); r.modeT -= dt; if (r.modeT < 0) { bool go = r.goal > 1.2f; r.goal = go ? .82f : R(1.5f, 2.1f); r.modeT = go ? R(1.0f, 2.2f) + heat : R(.6f, 1.5f) * (1 - .6f * heat); if (Random.value < .4f) r.spin = -r.spin; } if (o.jolt > 0 || o.stun > .2f) { r.goal = .80f; r.modeT = Mathf.Max(r.modeT, .6f); }
        r.want = n * Mathf.Clamp((D - r.goal) * 4, -1, 1) * 2.3f + Turn90(n) * r.spin * (D > 1.3f ? 1.1f : .45f); if (o.charge >= 0 && D < 2.6f && r.plan <= 0) { r.plan = .8f; if (Random.value < Mathf.Lerp(.15f, .75f, sk)) r.seenGrip = -.6f; } r.plan -= dt; if (r.seenGrip < 0) { r.seenGrip += dt; r.want = Turn90(n) * r.spin * 3.0f; } if (D > 1.7f && D < 3.2f && r.wind > .7f && Random.value < dt * (.12f + .30f * sk)) r.wantCharge = true;
        // 손. 모자로 가되 솜씨만큼 흔들림
        bool open = D < 1.55f && !Busy_(r); var tgt = open && (r.goal < 1.2f || o.stun > 0 || o.jolt > 0) ? new Vector2(c.x, c.y) + new Vector2(Mathf.PerlinNoise(clock * 2.1f, r.t * 7) - .5f, Mathf.PerlinNoise(r.t * 9, clock * 2.3f) - .5f) * Mathf.Lerp(.42f, .14f, sk) : new Vector2(.28f + .06f * Mathf.Sin(clock * 3), 1.28f); var dd = tgt - new Vector2(r.hx, r.hy); float sp = Mathf.Lerp(.85f, 2.1f, sk) * dt; if (r.grip) { dd = new Vector2(.5f, .85f); sp = Mathf.Lerp(.75f, 1.9f, sk) * dt * (r.feel > .12f ? 1 : .2f); r.wantGrip = true; r.hand += dd.normalized * sp; } else { r.hand += Vector2.ClampMagnitude(dd, sp); bool on = open && Mathf.Abs(r.hx - c.x) < .13f && Mathf.Abs(r.hy - c.y) < .14f && c.z < .96f; r.feel = on ? r.feel + dt : 0; r.wantGrip = on && r.feel > Mathf.Lerp(.34f, .10f, sk); }
        // 막기
        float threat = o.grip ? .0f : r.near_; if (D < 1.6f && (o.grip || threat < .30f)) { r.lean += dt; float see = o.grip ? Mathf.Lerp(.60f, .30f, sk) : Mathf.Lerp(.55f, .20f, sk); if (r.lean > see) { r.lean = o.grip ? .1f : -.25f; float q = Random.value; if (o.grip || q < Mathf.Lerp(.30f, .75f, sk)) r.wantSwat = true; else if (q < .92f) r.wantDodge = true; } } else r.lean = Mathf.MoveTowards(r.lean, 0, dt * 2);
    }
    readonly Rd ghost = new Rd(); float hold_t; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kE = false; if (!live) return; float dt = Mathf.Max(.004f, Time.deltaTime); var r = Me_; var g = ghost; g.t = 0; g.k = r.k; g.p = r.p; g.v = r.v; g.yaw = r.yaw; g.hx = r.hx; g.hy = r.hy; g.near_ = r.near_; g.grip = r.grip; g.jolt = r.jolt; g.stun = r.stun; g.dodge = r.dodge; g.wind = r.wind; g.home = r.home; g.hand = Vector2.zero; g.wantSwat = g.wantDodge = g.wantCharge = false; Think(g, He, skill, dt); if (g.want.magnitude > .7f) Press(g.want.normalized); press = g.wantGrip; float z = Mathf.Max(.6f, (cam.transform.position - W(HandAt(r))).magnitude), k = 2 * Mathf.Tan(26 * Mathf.Deg2Rad) / 1080 * z * 1.15f; mv = new Vector2(g.hand.x * Slant(cam.transform), g.hand.y) / k; kE = g.wantSwat && r.scool <= 0; kSpace = g.wantDodge && r.dcool <= 0; if (g.wantCharge) botK = new[] { Key.LeftShift };
    }
}
