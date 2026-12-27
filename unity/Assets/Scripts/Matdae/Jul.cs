using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 긴 줄넘기. 한 번은 내가 넘고, 한 번은 내가 줄을 돌려서 덕배를 걸리게 함. 많이 넘은 쪽이 이김
// 넘을 때: 줄이 발밑에 올 때 뛰고, 노래에서 시키는 걸 뛰면서 함(뒤로 돌기는 옆으로 휙, 땅 짚기는 아래로 휙, 만세는 위로 휙)
// 돌릴 때: 마우스를 빙빙 돌리면 그게 내 손. 줄이 무거워서 손보다 늦게 따라옴. 잘 돌리다가 갑자기 빠르기를 바꾸면 걸림. 너무 천천히 돌리면 줄이 늘어져서 반칙
public class Jul : Ddwi
{
    public static float hard = .3f; const float Half = 2.05f, HandY = .82f, Tau = 6.2832f;
    protected override string[] Hello => new[] { "긴 줄넘기 하자. 줄은 내가 갖고 왔음.", "줄 돌릴 사람 없냐? 너 들어와라." }; protected override string[] Again => new[] { "아까 줄이 꼬여서 그래. 다시.", "이번엔 나 안 걸린다." };
    class Hop_ { public float t = -1, err, seen, act, tired; public int doing; public bool inside, gone, hit; public Vector2 slot; public Vector2 from; public float run = -1; }
    readonly Hop_[] ho = new Hop_[7]; Hop_ Of(Kid k) => ho[k.id]; Cord rope; readonly Vector3[] rp = new Vector3[44]; float th, om, flat, kick, slack; int pass_, mine, his, foul, lives; int ask = -1, askAt; bool asked; Vector2 hand; Kid tA, tB; float omNow; readonly float[] shakeR = new float[44]; bool mineTurn, stopped; int good, wrong;
    static AudioClip Chak => Sfx.New("jlchak", .16f, (t, r) => { float n = (float)r.NextDouble() - .5f; return n * 1.2f * Mathf.Exp(-t * 85) + n * .35f * Mathf.Exp(-t * 22) + Mathf.Sin(Tau * 150 * t) * .35f * Mathf.Exp(-t * 40); });
    static AudioClip Hwi => Sfx.New("jlhwi", .30f, (t, r) => ((float)r.NextDouble() - .5f) * .5f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / .30f)), 2));
    static AudioClip Tuk => Sfx.New("jltuk", .20f, (t, r) => ((float)r.NextDouble() - .5f) * .9f * Mathf.Exp(-t * 45) + Mathf.Sin(Tau * (210 * t - 260 * t * t)) * .5f * Mathf.Exp(-t * 18));
    static readonly string[] Song = { "뒤를 돌아라!", "땅을 짚어라!", "만세를 불러라!" };

    protected override IEnumerator Rounds()
    {
        rope ??= new Cord(stage, Stuff.One.Plain(new Color32(60, 116, 196, 255), .35f), 44, 7); for (int i = 0; i < 7; i++) leg[i] = new Legs(); score[0] = score[1] = 0; Count(); Eye(true); int n = 0; good = wrong = 0;
        while (score[0] < 2 && score[1] < 2) { n++; yield return Jump_(n); yield return Spin_(n); int w = mine > his ? 0 : mine < his ? 1 : -1; if (w >= 0) score[w]++; Count(); last = $"{n}판 {(w == 0 ? "이김" : w == 1 ? "짐" : "비김")} {score[0]}:{score[1]} 나 {mine}번, 덕배 {his}번, 맞게 {good}, 틀림 {wrong}, 늘어짐 {foul}"; phase = "쉼"; talk.Hint(); hud.Big($"나 {mine}, 덕배 {his}", 1.6f, w == 0 ? Gold : Pale); Snd(w == 0 ? "ting" : "aww", .6f); if (w == 1) Tell(Deok, "봤지? 나 줄넘기 급수 있음.", "내가 더 많이 넘었다."); else if (w == 0) Tell(Deok, "아 신발 끈 밟았어.", "니가 이상하게 돌리잖아."); for (float t = 0; t < 1.7f; t += Time.deltaTime) { Stay(); yield return null; } }
        bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f); rope.Hide(); yield return Finale(win, win ? "이겼다!" : "졌다", k => k == My ? win : k == Deok ? !win : win, win ? new[] { "학교에선 내가 더 잘해.", "다음엔 쌩쌩이로 하자." } : new[] { "넌 발이 너무 늦어.", "백 번 넘고 와라." });
    }
    protected override void Wipe() { rope?.Hide(); base.Wipe(); }
    void Fresh(int t0, int t1) { Fresh_(); for (int i = 0; i < 7; i++) ho[i] = new Hop_ { err = R(-1f, 1f) }; tA = kid[t0]; tB = kid[t1]; th = Mathf.PI * 1.25f; om = omNow = 0; pass_ = 0; ask = -1; stopped = false; flat = 0; hand = new Vector2(0, -.12f); foreach (var k in kid) if (k != My) k.skill = Skills[k.id]; Deok.skill = Mathf.Clamp01(.35f + .6f * hard); }

    // ── 줄 ──
    Vector3 HandAt(int e) { float a = e == 0 && mineTurn ? Mathf.Atan2(hand.x, hand.y) : th - .35f; float r = .13f; return new Vector3(e == 0 ? -Half + .20f : Half - .20f, HandY + Mathf.Cos(a) * r, Mathf.Sin(a) * r); }
    void Rope(float dt)
    {
        var a = HandAt(0); var b = HandAt(1); float amp = Mathf.Lerp(.78f, .70f, slack); flat = Mathf.MoveTowards(flat, stopped ? 1 : 0, dt * 5); float c = Mathf.Cos(th), s = Mathf.Sin(th); kick = Mathf.MoveTowards(kick, 0, dt * 3); for (int i = 0; i < rp.Length; i++)
        {
            float u = i / (rp.Length - 1f), sh = Mathf.Pow(Mathf.Sin(u * Mathf.PI), .62f), lag = -.35f * Mathf.Sin(u * Mathf.PI) * Mathf.Clamp01(omNow / 7); float cc = Mathf.Cos(th + lag), ss = Mathf.Sin(th + lag); var p = Vector3.Lerp(a, b, u) + new Vector3(0, cc, ss) * amp * sh; p.y += Mathf.Sin(u * 21 + Time.time * 30) * .02f * kick - slack * .10f * sh * Mathf.Abs(ss); if (flat > 0) { var g = Vector3.Lerp(a, b, u); g.y = Mathf.Max(.014f, HandY - 2.6f * Mathf.Pow(Mathf.Sin(u * Mathf.PI), .5f)); g.z += Mathf.Sin(u * 13) * .10f * sh; p = Vector3.Lerp(p, g, flat); } p.y = Mathf.Max(.013f, p.y); rp[i] = p;
        }
        rope.Draw(rp, i => .0105f); foreach (int e in new[] { 0, 1 }) { var k = e == 0 ? tA : tB; var h = W(HandAt(e)); k.a.reach = h; k.a.reachW = Mathf.MoveTowards(k.a.reachW, 1, dt * 5); k.f.lean = Mathf.Lerp(k.f.lean, 4 + 3 * Mathf.Cos(th), 1 - Mathf.Exp(-10 * dt)); k.f.crouch = .02f + .02f * Mathf.Cos(th); }
    }
    // 발밑까지 남은 시간
    float Left_(float w) { float d = Mathf.Repeat(Mathf.PI - th, Tau); return d / Mathf.Max(.5f, w); }
    bool Step(float dt) { float was = Mathf.Repeat(th, Tau); th += omNow * dt; float now = was + omNow * dt; if (was < 0.2f * Mathf.PI && now >= .2f * Mathf.PI && omNow > 3) Sfx.Play(ear, Hwi, Mathf.Clamp01(omNow / 14) * .5f, .8f + omNow * .04f); if (was < Mathf.PI && now >= Mathf.PI) { pass_++; Sfx.Play(ear, Chak, .55f, R(.92f, 1.06f)); puffs.Dust(new Vector2(R(-.3f, .3f), 0), .35f, 4); return true; } return false; }
    // 뛰는 몸
    const float Air = .44f, Up_ = .33f; float High_(Hop_ h) => h.t < 0 ? 0 : Up_ * 4 * h.t * (1 - h.t);
    void Leap(Kid k) { var h = Of(k); if (h.t >= 0 || h.hit) return; h.t = 0; h.tired += .016f; if (k == My) Sfx.Play(ear, Tuk, .12f, 1.5f); }
    void Body(Kid k, float dt)
    {
        var h = Of(k); if (h.t >= 0) { h.t += dt / Air; if (h.t >= 1) { h.t = -1; Snd("step", .30f * Near(k), R(.9f, 1.1f)); if (k == My) Rumble(.12f, .03f); } } float u = h.t; k.f.hop = High_(h); k.f.fold[0] = k.f.fold[1] = u < 0 ? 0 : Mathf.Sin(u * Mathf.PI) * .20f; k.f.still = false; h.act -= dt; float w = Mathf.Clamp01(h.act * 5); var T = k.a.transform;
        k.f.crouch = Mathf.Lerp(k.f.crouch, h.doing == 1 && h.act > 0 ? .44f : u < 0 ? .05f : 0, 1 - Mathf.Exp(-18 * dt)); if (h.doing == 2 && h.act > 0) { k.a.reach = T.position + T.right * .20f + Vector3.up * (1.32f * k.scale + k.f.hop); k.a.reach2 = T.position - T.right * .20f + Vector3.up * (1.32f * k.scale + k.f.hop); k.a.reachW = k.a.reachW2 = Mathf.MoveTowards(k.a.reachW, 1, dt * 9); } else if (h.doing == 1 && h.act > 0) { k.a.reach = T.position + T.right * .10f + T.forward * .22f + Vector3.up * .05f; k.a.reach2 = T.position - T.right * .10f + T.forward * .22f + Vector3.up * .05f; k.a.reachW = k.a.reachW2 = Mathf.MoveTowards(k.a.reachW, 1, dt * 10); } else { k.a.reachW = Mathf.MoveTowards(k.a.reachW, 0, dt * 6); k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, 0, dt * 6); }
        Pose(k, dt);
    }
    void Do_(Kid k, int what) { var h = Of(k); h.doing = what; h.act = .62f; if (what == 0) StartCoroutine(Twirl(k)); }
    IEnumerator Twirl(Kid k) { float a = k.m.yaw, x = 0; while (x < 1) { x += Time.deltaTime / .34f; k.m.yaw = a + Mathf.PI * Mathf.SmoothStep(0, 1, x); yield return null; } }
    void Trip(Kid k) { var h = Of(k); h.hit = true; h.t = -1; stopped = true; omNow = 0; kick = 1; k.a.Kick(1, 1.1f); k.a.Face(3); Sfx.Play(ear, Tuk, .8f * Near(k)); puffs.Dust(k.m.p, .8f, 8); if (k == My || mineTurn) { cam.Shake(.35f); Rumble(.7f, .12f); } }
    void Stay() { float dt = Time.deltaTime; foreach (var k in kid) { if (k == tA || k == tB) Pose(k, dt); else Body(k, dt); } Rope(dt); }
    void Show(Vector3 p, Vector3 at, float fov, float ease = .1f) { cam.To(p, at, fov, 0, ease); }

    // ── 내가 넘기 ──
    IEnumerator Jump_(int n)
    {
        phase = "모임"; mineTurn = false; Fresh(1, 5); talk.Hint(); hud.Tag($"{n}번째 판", "나 먼저 넘고, 다음에 덕배"); var js = new[] { kid[2], My, kid[3], kid[4] }; for (int i = 0; i < 4; i++) Of(js[i]).slot = new Vector2(-1.02f + i * .68f, 0); (tA, tB) = (kid[5], Deok); yield return Gather(k => k == tA ? new Vector2(-Half, 0) : k == tB ? new Vector2(Half, 0) : k.id == 6 ? new Vector2(.4f, 1.5f) : new Vector2(Of(k).slot.x, -1.25f), k => k == tA ? 0 : k == tB ? 180 : k.id == 6 ? -90 : 90, 3.4f, 6);
        My.m.yaw = Mathf.PI / 2; mine = 0; lives = 2; float speed = 1.12f; phase = "넘기"; hold_ = true; Tell(Deok, "돌린다! 하나, 둘!", "천천히 돌려 줄게."); int next = 0; float inT = .7f; ask = -1; float w8 = 0, burst = 0; bool leaving = false, done = false; int since = 0, cmd = 0; float mood = 0;
        while (!done)
        {
            float dt = Time.deltaTime; stroke = Pad.Stroke(); float target = speed * Tau * (1 + .28f * burst); if (!stopped) omNow = Mathf.MoveTowards(omNow, target, dt * 9); bool hit = Step(dt); var me_ = Of(My); w8 += dt; mood -= dt; if (mood < 0 && burst > 0) burst = 0;
            Show(new Vector3(-1.05f, 1.22f, -3.05f), new Vector3(-.06f, .68f, .05f), 50, .3f);
            // 애들은 알아서 차례대로 들어감
            if (next < 4 && js[next] == My) next++; if (next < 4 && w8 > inT && Left_(omNow) > .55f * Tau / Mathf.Max(1, omNow)) { Enter(js[next]); next++; inT = w8 + .8f; }
            foreach (var k in js) { var h = Of(k); Run(k, dt); if (k != My && h.inside && h.t < 0 && Left_(omNow) < Air * .5f + .012f * h.err) Leap(k); }
            bool jump = Down(Key.Space) || MouseHit; if (!me_.inside && me_.run < 0 && !leaving) { talk.Hint("W", "줄 지나가면 들어가기"); if (next >= 4 || w8 > 1.2f) if (Pad.Move.y > .5f || jump) Enter(My); if (w8 > 9 && w8 - dt <= 9) Tell(Deok, "언제 들어올 건데?", "팔 아프다고."); }
            else if (!leaving) { if (ask < 0) talk.Hint("Space", "뛰기"); if (jump) Leap(My); if (Pad.Move.y < -.5f && ask == 3) { leaving = true; Leave(My); } }
            // 노래
            if (ask >= 0 && ask < 3 && !asked && stroke.magnitude > .012f && Swipe(1.0f)) { int got = Mathf.Abs(stroke.x) > Mathf.Abs(stroke.y) ? 0 : stroke.y < 0 ? 1 : 2; asked = true; Do_(My, got); if (got == ask) { good++; mine += 2; hud.Big("딱!", .5f, Gold); Snd("ting", .4f); } else { wrong++; hud.Big("틀렸다!", .6f, Pale); Snd("aww", .3f); } }
            if (hit)
            {
                if (me_.inside && me_.run < 0) { if (High_(me_) > .075f) { mine++; since++; if (Mathf.Abs(me_.t - .5f) < .16f) { hud.Tag($"{mine}번", "딱 맞게 뜀"); } else hud.Tag($"{mine}번", me_.t < .5f ? "조금 늦게 뜀" : "조금 빨리 뜀"); } else { Trip(My); lives--; hud.Big(lives > 0 ? "걸렸다! 한 번 봐줌" : "걸렸다!", 1, Pale); Snd("aww", .4f); if (lives <= 0) { done = true; Tell(Deok, "걸렸다! 나와!", "이제 내 차례."); } else { ask = -1; yield return Again_(js); w8 = 0; continue; } } } else if (me_.run >= 0 && me_.run > .35f && High_(me_) < .03f && !leaving) { Trip(My); lives--; if (lives <= 0) done = true; else { hud.Big("들어가다 걸림! 다시", 1, Pale); yield return Again_(js); w8 = 0; continue; } }
                if (ask >= 0 && pass_ > askAt + 1) { if (ask < 3 && !asked) { wrong++; hud.Big("안 했다!", .6f, Pale); Snd("aww", .3f); mine = Mathf.Max(0, mine - 1); } if (ask < 3) { ask = -1; since = 0; } else if (pass_ > askAt + 4) { ask = -1; since = 0; cmd = 0; Tell(Deok, "안 나가? 그럼 더 한다!"); } }
                else if (ask < 0 && me_.inside && since >= Mathf.Max(2, 4 - cmd / 3)) { cmd++; speed = Mathf.Min(1.75f, speed + .045f); if (cmd > 5) { ask = 3; talk.Hint("S", "나가기", "Space", "뛰기"); Tell(tB, "꼬마야 꼬마야, 잘 가거라!"); } else { ask = Random.Range(0, 3); asked = false; Tell(tB, "꼬마야 꼬마야, " + Song[ask]); talk.Hint(ask == 0 ? "마우스 옆으로 휙" : ask == 1 ? "마우스 아래로 휙" : "마우스 위로 휙", ask == 0 ? "뒤로 돌기" : ask == 1 ? "땅 짚기" : "만세"); int q = ask; foreach (var k in js) if (k != My) StartCoroutine(After(R(.15f, .4f), () => { if (!Of(k).hit && Of(k).inside) Do_(k, q); })); } askAt = pass_; }
                else if (ask < 0 && burst == 0 && cmd > 2 && Random.value < .10f + .12f * hard) { burst = 1; mood = R(1.2f, 2f); Tell(Deok, "빨리빨리!", "속도 올린다!", "더 빨리!"); Deok.a.Face(1); }
            }
            if (leaving && me_.run < 0 && !me_.inside) { mine += 5; hud.Big("나가기 성공! 다섯 개 더", 1.2f, Gold); Snd("yay", .5f); done = true; }
            foreach (var k in js) Body(k, dt); Pose(tA, dt); Pose(tB, dt); Pose(kid[6], dt); Rope(dt); yield return null;
        }
        for (float t = 0; t < .9f; t += Time.deltaTime) { omNow = Mathf.MoveTowards(omNow, 0, Time.deltaTime * 14); Step(Time.deltaTime); Stay(); yield return null; }
    }
    IEnumerator Again_(Kid[] js) { for (float t = 0; t < 1.0f; t += Time.deltaTime) { Stay(); yield return null; } Of(My).hit = false; My.a.Face(0); stopped = false; th = Mathf.PI * 1.25f; omNow = 0; foreach (var k in js) { var h = Of(k); h.t = -1; if (k == My) { h.inside = true; h.run = -1; My.m.p = h.slot; } } Tell(Deok, "자, 다시 돌린다.", "이번엔 진짜 봐주는 거 없다."); }
    void Enter(Kid k) { var h = Of(k); if (h.run >= 0) return; h.from = k.m.p; h.run = 0; h.inside = false; }
    void Leave(Kid k) { var h = Of(k); h.from = k.m.p; h.run = 0; h.slot = new Vector2(k.m.p.x, -1.35f); h.gone = true; }
    void Run(Kid k, float dt) { var h = Of(k); if (h.run < 0) return; h.run += dt / .42f; float u = Mathf.SmoothStep(0, 1, h.run); var p = Vector2.Lerp(h.from, h.slot, u); k.m.v = (p - k.m.p) / Mathf.Max(dt, .001f); k.m.p = p; if (h.run >= 1) { h.run = -1; k.m.v = Vector2.zero; h.inside = !h.gone; } }

    // ── 내가 돌리기 ──
    IEnumerator Spin_(int n)
    {
        phase = "모임"; talk.Hint(); foul = 0; his = 0; Fresh(0, 2); mineTurn = true; hud.Tag("덕배 차례", "내가 줄을 돌림"); var js = new[] { kid[5], Deok, kid[4], kid[3] }; for (int i = 0; i < 4; i++) { Of(js[i]).slot = new Vector2(-.75f + i * .62f, 0); } yield return Gather(k => k == tA ? new Vector2(-Half, 0) : k == tB ? new Vector2(Half, 0) : k.id == 6 ? new Vector2(.6f, 1.5f) : Of(k).slot, k => k == tA ? 0 : k == tB ? 180 : k.id == 6 ? -90 : 180, 3.4f, 6);
        My.m.yaw = 0; foreach (var k in js) { Of(k).inside = true; Of(k).seen = 1.1f * Tau; } phase = "돌리기"; talk.Hint("마우스 빙빙", "줄 돌리기", "갑자기 빠르게", "걸리게 하기"); Tell(Deok, "빨리 돌려 봐.", "난 백 번도 넘음."); beat_ = .85f; since_ = 0; float slow = 0, warm = 0; bool done = false; int lag_ = 0;
        while (!done)
        {
            float dt = Time.deltaTime; stroke = Pad.Stroke(); hand += new Vector2(stroke.x, stroke.y) * 1.25f; if (hand.magnitude > .16f) hand = hand.normalized * .16f; float ah = Mathf.Atan2(hand.x, hand.y);
            // 손이 줄을 끌고 감. 손이 앞서 있을수록 세게
            float lead = Mathf.DeltaAngle(th * Mathf.Rad2Deg, ah * Mathf.Rad2Deg) * Mathf.Deg2Rad, grip = Mathf.Clamp01(hand.magnitude / .10f); omNow += (Mathf.Sin(Mathf.Clamp(lead, -1.57f, 1.57f)) * 46 * grip - omNow * 2.3f + Mathf.Sin(th) * -3.2f * (1 - Mathf.Clamp01(omNow / 6))) * dt; omNow = Mathf.Clamp(omNow, -2, 2.6f * Tau); slack = Mathf.MoveTowards(slack, omNow < 4.4f ? 1 : 0, dt * 2.5f); warm += dt; since_ += dt; bool hit = !stopped && Step(dt); if (hit) { beat_ = Mathf.Lerp(beat_, since_, .75f); since_ = 0; }
            Show(new Vector3(-Half - 1.75f, 1.42f, -.62f), new Vector3(.2f, .62f, .05f), 50, .25f);
            // 넘는 애들은 여태 빠르기를 보고 다음을 짐작함. 갑자기 바뀌면 어긋남
            foreach (var k in js) { var h = Of(k); if (h.gone) { Run(k, dt); continue; } float eye = Mathf.Lerp(.42f, .80f, k.skill) * (1 - .55f * Mathf.Min(1, h.tired)), beat = beat_ - since_; if (his < 2) eye = 1; if (h.t < 0 && omNow > 1.5f && Mathf.Lerp(beat, Left_(omNow), eye) < Air * .5f + h.err * Mathf.Lerp(.05f, .015f, k.skill) * (1 + h.tired)) { Leap(k); h.err = R(-1, 1); } }
            slow = omNow < 4.2f && warm > 1.6f && his > 0 ? slow + dt : 0; if (slow > .55f) { slow = -.6f; foul++; lag_ = foul; hud.Big(foul >= 3 ? "줄 다 늘어졌다!" : "줄 늘어짐!", .8f, Pale); Snd("aww", .3f); Tell(Deok, "야 줄 땅에 닿잖아!", "똑바로 좀 돌려!", "그렇게 하면 어떻게 넘어!"); if (foul >= 3) { his += 5; done = true; } }
            if (hit)
            {
                bool any = false; foreach (var k in js) { var h = Of(k); if (h.gone || h.hit) continue; if (High_(h) > .09f || his == 0 && k != Deok && warm < 2) { if (k == Deok) { his++; hud.Tag($"덕배 {his}번", $"내가 넘은 건 {mine}번"); if (his == mine + 1) Tell(Deok, "너보다 많이 넘었다!"); } } else if (k == Deok && his < 1 && warm < 2.5f) { } else if (k == Deok) { Trip(k); any = true; hud.Big("덕배 걸렸다!", 1.1f, Gold); Snd("yay", .5f); Thud(.07f); Tell(Deok, "아아! 야!", "아 뭐야 갑자기!"); done = true; } else { h.hit = true; h.t = -1; k.a.Face(3); k.a.Kick(1, .7f); Sfx.Play(ear, Tuk, .5f); kick = 1; omNow *= .55f; Tell(k, "앗!", "아 걸렸어."); var q = k; StartCoroutine(After(.35f, () => { Of(q).hit = false; Leave(q); q.a.Face(0); })); } }
                if (his >= 60) done = true;
            }
            if (warm > 14 && his == 0) { foul = 3; his += 5; done = true; hud.Big("줄이 안 돌아감", 1, Pale); }
            foreach (var k in js) Body(k, dt); Pose(tA, dt); Pose(tB, dt); Pose(kid[6], dt); Rope(dt); yield return null;
        }
        phase = "걸림"; for (float t = 0; t < 1.1f; t += Time.deltaTime) { omNow = Mathf.MoveTowards(omNow, 0, Time.deltaTime * 14); if (!stopped) Step(Time.deltaTime); Stay(); yield return null; } slack = 0;
    }

    float beat_, since_;      // 넘는 애들이 외운 박자랑 마지막으로 지나간 뒤 흐른 시간
    float ba, bw, bt; int bp_; int seenAsk = -1; float askT; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kR = kQ = kE = false; if (phase == "넘기" && Of(My) != null)
        {
            var h = Of(My); if (!h.inside && h.run < 0 && !h.gone) { kW = Left_(omNow) > .62f * Tau / Mathf.Max(1, omNow) && omNow > 5; return; } if (pass_ != bp_) { bp_ = pass_; bw = Bell(); } if (h.t < 0 && Left_(omNow) < Air * .5f + bw * Mathf.Lerp(.16f, .05f, skill)) { kSpace = true; if (Time.frameCount % 2 == 0) kSpace = false; }
            if (ask >= 0 && ask < 3 && !asked) { askT += Time.deltaTime; if (askT > Mathf.Lerp(.75f, .35f, skill)) { int g = Random.value < Mathf.Lerp(.2f, .02f, skill) * .2f ? (ask + 1) % 3 : ask; mv = g == 0 ? new Vector2(70, 0) : g == 1 ? new Vector2(0, -70) : new Vector2(0, 70); } } else askT = 0; if (ask == 3) kS = h.t < 0 && Left_(omNow) > .6f * Tau / Mathf.Max(1, omNow);
        }
        else if (phase == "돌리기") { bt += Time.deltaTime; float want = 1.15f * Tau; if (his > 5 && bt > 4) { want = (bt < 4.7f ? Mathf.Lerp(1.3f, 2.2f, skill) : Mathf.Lerp(1.1f, .85f, skill)) * Tau; if (bt > 5.5f) bt = 0; } ba = Mathf.MoveTowards(ba, want, Time.deltaTime * Mathf.Lerp(6, 40, skill)); float ang = Mathf.Atan2(hand.x, hand.y) + ba * Time.deltaTime; if (Mathf.DeltaAngle(th * Mathf.Rad2Deg, ang * Mathf.Rad2Deg) > 80) ang = th + 1.35f; var to = new Vector2(Mathf.Sin(ang), Mathf.Cos(ang)) * .155f - hand; mv = Vector2.ClampMagnitude(to / 1.25f / .0004f, 120); }
    }
}
