using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 수건돌리기. 여섯이 둥글게 앉고 술래가 뒤로 돌다가 몰래 수건을 놓음
// 앉아 있을 때: 뒤는 못 봄. 발소리, 건너편 애들 눈이랑 웃음으로 눈치채고 손으로 뒤를 더듬음. 헛짚으면 한동안 못 더듬음
// 술래일 때: 놓거나 놓는 척. 놓는 척에 속아서 헛짚은 애가 만만함. 한 바퀴 다 돌 때까지 모르면 잡은 것
// 들키면 쫓고 쫓김. 안쪽으로 뛰면 짧은 대신 앉은 애 등에 걸림. 수건 휘두르는 걸 옆으로 피함
public class Sugeon : Ddwi
{
    public static float hard = .3f; public static bool seek; const float Rs = 1.30f, Rr = 1.98f, Full = 6.2832f, Dip = .34f;
    protected override string[] Hello => new[] { "야, 앉아 봐. 나 우리 집 수건 갖고 나왔다.", "수건돌리기 할래? 지면 엉덩이로 이름 쓰기다." }; protected override string[] Again => new[] { "야, 또 해. 수건 아직 안 갖다 놨다.", "또 하자. 이번엔 니 엉덩이 글씨 좀 보자." };
    class St { public int seat = -1; public float ang, rad = Rr, v, avg, trip, grope = -1, cool, stun, whip = -1, wcool, know = -1, itch = -1, dip = -1, ph, swerve, sw, lag; public bool fake, up, hit; public float open; }
    readonly St[] st = new St[7]; St Of(Kid k) => st[k.id]; Kid tag, mark, run2; int way = 1, dropSeat, fakes; float planA, since; bool planFake, chase; Transform held, laid; string how = ""; int tricks, gropes, false_, whips; float camOff; Kid winner; float clapT; int beat; string Nm(Kid k) => k == My ? "나" : k.name; Kid SeatOf(int i) => kid.FirstOrDefault(k => Of(k).seat == i); static float A(int i) => i * Full / 6;
    protected override int Goal => 3; Vector2 Out(float a) => Dir(a);
    static AudioClip Clap => Sfx.Nae() is var jj && jj ? jj : Sfx.New("수건 손뼉", .12f, (t, r) => ((float)r.NextDouble() - .5f) * (1.5f * Mathf.Exp(-t * 90) + .5f * Mathf.Exp(-Mathf.Abs(t - .012f) * 160)) + Mathf.Sin(6.2832f * 780 * t) * .12f * Mathf.Exp(-t * 60)); static AudioClip Cheol => Sfx.New("수건 철썩", .2f, (t, r) => ((float)r.NextDouble() - .5f) * (1.7f * Mathf.Exp(-t * 55) + .3f * Mathf.Exp(-t * 14)) + Mathf.Sin(6.2832f * (190 * t - 300 * t * t)) * .4f * Mathf.Exp(-t * 32)); static AudioClip Cloth => Sfx.New("수건 스륵", .22f, (t, r) => ((float)r.NextDouble() - .5f) * .8f * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp01(t / .22f)), 2) * (.6f + .4f * Mathf.Sin(t * 240)));

    static readonly Acting.Pose Sit = new Acting.Pose().Hip(0, -.450f, -.10f, -6).Back(14, 0, 0, 12, 0, 0).Head(-6).Hand(.075f, .36f, .27f, -.075f, .36f, .27f).Elbow(1.4f, 1.4f, .1f, .1f).Foot(.02f, 0, .19f, -.02f, 0, .19f).Tip(-4, -4, 12, -12);
    static readonly Acting.Pose Feel_ = new Acting.Pose().Hip(.02f, -.450f, -.10f, -4, 12, 4).Back(6, 12, 6, 4, 12, 6).Head(4, -30).Hand(.24f, .09f, -.26f, -.075f, .36f, .27f).Elbow(1.2f, 1.4f, .8f, .1f).Foot(.02f, 0, .19f, -.02f, 0, .19f).Tip(-4, -4, 12, -12);

    protected override IEnumerator Rounds()
    {
        for (int i = 0; i < 7; i++) { st[i] = new St(); leg[i] = new Legs(); } score[0] = score[1] = 0; Count(); tricks = gropes = false_ = whips = 0; held = Part("su0", Vector3.zero); laid = Part("su1", Vector3.zero); held.gameObject.SetActive(false); laid.gameObject.SetActive(false); Eye(false); camOff = 0;
        phase = "모임"; tag = seek ? My : kid[new[] { 1, 2, 3, 5 }[Random.Range(0, 4)]]; Seats_(); for (int i = 1; i < 7; i++) kid[i].skill = Mathf.Clamp01(Skills[i] * .5f + hard * .8f);
        Fresh_(); Vector2 Spot(Kid k) => Of(k).seat < 0 ? Dir(A(0) + .5f) * Rr : Dir(A(Of(k).seat)) * Rs; Cam_(true); yield return Gather(Spot, k => { var d = Of(k).seat < 0 ? Turn90(Dir(.5f)) : -Dir(A(Of(k).seat)); return Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg; }, 3.4f, 7); foreach (var k in kid) if (Of(k).seat >= 0) { k.a.Go(Sit, 3, .8f); Snd("sarak", .12f, R(.8f, 1.2f)); } Of(tag).ang = .5f; for (float t = 0; t < .7f; t += Time.deltaTime) { Still_(); yield return null; }
        int n = 0; while (score[0] < 3 && score[1] < 3 && n < 40) yield return Turn__(++n); bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f); yield return Butt(win ? Deok : My); foreach (var k in kid) { k.a.Off(); k.a.reachW = k.a.reachW2 = 0; }
        yield return Finale(win, win ? "이겼다!" : "졌다", k => k == My ? win : k == Deok ? !win : true, null);
    }
    void Seats_() { int s = 0; foreach (var k in kid) Of(k).seat = -1; if (tag != My) { Of(My).seat = 3; } foreach (var k in kid.OrderBy(k => k == My ? 0 : Random.value)) { if (k == tag || k == My && tag != My) continue; while (SeatOf(s) != null) s++; Of(k).seat = s; } }
    void Still_() { stroke = Pad.Stroke(); float dt = Time.deltaTime; foreach (var k in kid) { k.m.v = Vector2.zero; if (Of(k).seat >= 0) Sitting(k, dt); else { Place_(k, dt); } } Cam_(false); }

    IEnumerator Turn__(int n)
    {
        way = Random.value < .5f ? 1 : -1; mark = null; chase = false; how = ""; winner = null; fakes = 0; since = 0; var g = Of(tag); g.v = g.trip = 0; g.rad = Rr; g.dip = g.whip = -1; foreach (var q in st) { q.know = q.itch = -1; q.cool = 0; q.grope = -1; q.up = false; q.stun = 0; } laid.gameObject.SetActive(false); Hold_(tag); camOff = 0; hud.Tag(tag == My ? "내가 술래" : tag.name + " 술래"); Sibeom.Jjokji(hud, tag == My ? "Sugeon 술래" : "Sugeon"); if (tag == My) hud.Big("내가 술래!", .9f, Pale); Hints(); if (tag != My) Plan(true);
        while (how == "")
        {
            phase = chase ? tag == My ? "도망" : mark == My ? "쫓기" : "구경" : tag == My ? "돌기" : "앉음"; float dt = Time.deltaTime; stroke = Pad.Stroke(); foreach (var k in kid) if (k == tag || k == run2) Runner(k, dt); else { Sitting(k, dt); } if (!chase && tag != My && laughing <= 0 && Random.value < dt * .07f) Malhae(tag, "딴청"); Judge(dt); Beat(dt); Cam_(false); yield return null;
        }
        phase = "쉼"; talk.Hint(); bool mine = tag == My || mark == My; int won = !mine ? -1 : winner == My ? 0 : 1; if (won >= 0) { score[won]++; Count(); } last = $"{n}번 술래 {Nm(tag)} 수건 {Nm(mark)} {how}, 점수 {score[0]}:{score[1]}, 속임 {tricks}, 더듬음 {gropes} 헛 {false_}, 휘두름 {whips}, 걸린 시간 {since:0.0}"; if (mine) Snd(won == 0 ? "ting" : "aww", .6f);
        var was = tag; var got = mark; bool caught = how == "잡힘"; winner.a.Face(2); (winner == tag ? mark : tag).a.Face(4); // 이긴 애가 먼저 한마디. 진 애는 내가 이겼을 때랑 나일 때만
        var lost = winner == tag ? mark : tag; string ttae = caught ? "잡힘" : how == "앉음" ? "놓침" : "몰랐음"; if (winner != My) Malhae(winner, caught ? "잡음" : how == "앉음" ? "앉음" : "한바퀴", true); if (winner == My) Malhae(lost, ttae, true); else if (lost == My) StartCoroutine(After(.8f, () => Malhae(My, ttae, true)));
        // 자리 바꾸기. 잡힌 술래는 그대로 술래
        int seat = dropSeat; run2 = null; if (caught) { yield return Back(got, seat, was); } else { yield return Back(was, seat, got); tag = got; } for (float t = 0; t < .35f; t += Time.deltaTime) { Still_(); yield return null; } foreach (var k in kid) k.a.Face(0);
    }
    // sit이 seat에 앉고 stand는 밖에 섬
    IEnumerator Back(Kid sit, int seat, Kid stand)
    {
        var g = Of(sit); var o = Of(stand); Jumeok(false); held.gameObject.SetActive(false); laid.gameObject.SetActive(false); var p0 = sit.m.p; bool rise = o.seat >= 0; o.seat = -1; o.up = false; if (rise) { stand.a.Off(); o.ang = A(seat); o.rad = Rs; } g.seat = -1; float to = A(seat) + (rise ? way * .45f : 0); for (float t = 0; t < .75f; t += Time.deltaTime) { float dt = Time.deltaTime, u = Mathf.SmoothStep(0, 1, t / .55f); stroke = Pad.Stroke(); foreach (var k in kid) if (k != sit && k != stand) Sitting(k, dt); var p1 = Dir(A(seat)) * Rs; var np = Vector2.Lerp(p0, p1, u); sit.m.v = t < .5f ? (np - sit.m.p) / Mathf.Max(dt, .001f) : Vector2.zero; sit.m.p = np; Aim(sit.m, -Dir(A(seat)), dt, 11); Pose(sit, dt); if (t > .42f && sit.a.want < 1) { sit.a.Go(Sit, 3, .8f); Snd("sarak", .3f * Near(sit)); } o.v = Mathf.MoveTowards(o.v, 0, dt * 9); o.rad = Mathf.MoveTowards(o.rad, Rr, dt * 1.8f); if (rise) o.ang = Mathf.MoveTowards(o.ang, to, dt * 1.2f); else o.ang += way * o.v / o.rad * dt; stand.m.p = Dir(o.ang) * o.rad; stand.m.v = rise ? Turn90(Dir(o.ang)) * way * .8f : Turn90(Dir(o.ang)) * way * o.v; Aim(stand.m, Turn90(Dir(o.ang)) * way, dt, 8); Pose(stand, dt); Cam_(false); yield return null; }
        g.seat = seat; sit.m.p = Dir(A(seat)) * Rs; sit.m.v = stand.m.v = Vector2.zero; sit.m.yaw = Mathf.Atan2(-sit.m.p.y, -sit.m.p.x);
    }
    void Hints() { if (chase) { if (tag == My) talk.Hint("W", "뛰기", "Space", "빨리 뛰기", "A D", "옆으로 피하기"); else if (mark == My) talk.Hint("W A S D", "뛰기", "Space", "빨리 뛰기", "왼쪽 단추", "수건 휘두르기"); else talk.Hint(); } else if (tag == My) talk.Hint("W", "돌기", "왼쪽 단추", "몰래 놓기", "R", "놓는 척하기"); else talk.Hint("왼쪽 단추", "뒤 더듬기", "마우스", "눈치 보기"); }

    // ── 앉은 애 ──
    void Sitting(Kid k, float dt)
    {
        var s = Of(k); var m = k.m; m.v = Vector2.zero; if (s.seat < 0) { Pose(k, dt); return; } m.p = Dir(A(s.seat)) * Rs; m.yaw = Mathf.Atan2(-m.p.y, -m.p.x); if (k.a.want < 1) k.a.Go(Sit, 3, .8f); Pose(k, dt); s.cool -= dt; s.stun -= dt; k.f.lookWide = 86; k.f.lookRange = 9;
        // 수건 본 애는 자꾸 그쪽을 봄. 나머지는 술래가 보이면 술래
        bool across = tag != null && Mathf.Abs(Mathf.DeltaAngle(Of(tag).ang * Mathf.Rad2Deg, A(s.seat) * Mathf.Rad2Deg)) > 50; if (mark != null && k != mark && !chase && s.know >= 0 && since > s.know) k.f.look = Mathf.Repeat(Time.time * .8f + k.id * .37f, 1) < .62f ? laid : mark.a.Head; else k.f.look = across || chase ? tag?.a.Head : null; if (s.know >= 0 && since > s.know && since - dt <= s.know && Random.value < .75f) Giggle(k);
        // 더듬기
        if (s.grope >= 0)
        {
            s.grope += dt; var o = Dir(A(s.seat)); var r = Turn90(o); float w = Mathf.Sin(s.grope * 17) * .13f; k.a.reach = W(F3(o * (Rs + .27f) + r * w) + Vector3.up * (.075f + k.y)); k.a.reachW = Mathf.Clamp01(s.grope * 7); k.a.reachW2 = 0; if (s.grope > .40f) { s.grope = -1; if (mark == k && !chase) Found(k); else { k.a.Go(Sit, 3, .8f); s.cool = 2.1f; if (k == My) { false_++; Snd("aww", .25f); } bool gig = false; if (Random.value < .6f || k == My) foreach (var q in kid) if (q != k && Of(q).seat >= 0 && Mathf.Abs(Mathf.DeltaAngle(A(Of(q).seat) * Mathf.Rad2Deg, A(s.seat) * Mathf.Rad2Deg)) > 80 && Random.value < .5f) { Giggle(q); gig = true; break; } if (k == My ? gig : !gig) Malhae(k, "헛짚음"); } } return;
        }
        // 손뼉
        s.open = Mathf.MoveTowards(s.open, chase || phase is "모임" or "쉼" ? 1 : 0, dt * 3); float c = Mathf.Abs(Mathf.Sin(clapT * Mathf.PI)); float wide_ = .024f + .085f * c; var T = k.a.transform; var at = T.TransformPoint(DwiTtara.Eokkae(k.a)) + (T.forward * .205f - Vector3.up * .10f) * k.scale; k.a.reach = at + T.right * wide_; k.a.reach2 = at - T.right * wide_;      // 앉으면 어깨가 낮아서 어깨에서 잼. 발에서 재면 손이 얼굴을 가림
        k.a.reachW = k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, 1 - s.open, dt * 5);
        if (chase || phase is not ("앉음" or "돌기")) return; if (k == My) { if ((MouseHit || Down(Key.Space)) && s.cool <= 0) Grope(k); return; } if (s.cool > 0) return;
        if (mark == k) { float jerk = Mathf.Clamp01(Of(tag).lag * .8f), rate = since < .35f ? 0 : Mathf.Lerp(.10f, .55f, k.skill) * (1 + jerk * 1.6f) * (laughing > 0 ? 1.7f : 1); if (tag != My) rate = .12f + .30f * k.skill; if (Random.value < rate * dt) Grope(k); } else if (s.itch >= 0) { s.itch -= dt; if (s.itch < 0) Grope(k); }
    }
    float laughing; void Giggle(Kid k) { laughing = 1.6f; Voice.Say(k.mouth, "크크크", k.high * 1.1f, .30f); talk.Tell(k.a.Head, Random.value < .5f ? "크크" : "킥킥", false, false); k.a.Face(2); k.a.Kick(3, 30); StartCoroutine(After(1.0f, () => { if (k.a.Mood == 2 && !chase) k.a.Face(0); })); }
    void Grope(Kid k) { var s = Of(k); s.grope = 0; s.itch = -1; if (k == My) gropes++; k.a.Go(Feel_, 4.5f, .7f); Snd("sarak", .35f * Mathf.Max(.3f, Near(k)), 1.2f); }
    void Found(Kid k)
    {
        chase = true; run2 = k; var s = Of(k); s.up = true; s.ang = A(s.seat); s.rad = Rs; s.v = 0; s.stun = .40f; s.whip = -1; s.wcool = .3f; s.trip = 0; dropSeat = s.seat; s.seat = -1; laid.gameObject.SetActive(false); Hold_(k); k.a.Off(); k.a.Face(6); k.a.reachW = k.a.reachW2 = 0; k.a.Kick(1, 1.2f); Sfx.Play(ear, Cloth, .7f); foreach (var q in kid) if (Of(q).seat >= 0) q.a.Face(2); if (k == My || tag == My || Random.value < .4f) Malhae(k, "찾음", true); if (k == My) { Rumble(.5f, .08f); Thud(.05f); camOff = 0; } else if (tag == My) Rumble(.6f, .1f); Hints(); foreach (var w in Of(tag) == null ? new St[0] : new[] { Of(tag) }) { w.dip = -1; w.wcool = .4f; }
        Voice.Say(kid.First(q => Of(q).seat >= 0).mouth, "뛰어 뛰어!", 1.1f, .3f);
    }

    // ── 뛰는 애 ── 원을 따라 돎. ang는 자리, rad는 가운데서 떨어진 만큼
    void Runner(Kid k, float dt)
    {
        var s = Of(k); s.stun -= dt; s.wcool -= dt; Breath(k, false, 0); float want = 0, side = 0; bool dash = false; if (k == My) Mine(s, out want, out side, out dash); else Think(k, s, dt, out want, out side, out dash); var r = leg[k.id]; if (dash && r.wind > .02f) { want += .75f; r.wind = Mathf.Max(0, r.wind - dt * .30f); } else r.wind = Mathf.Min(1, r.wind + dt * .10f); if (s.stun > 0) { want = 0; side = 0; } if (s.dip >= 0) want *= k == tag && k != My ? Mathf.Lerp(.62f, .92f, k.skill) : .88f; if (s.whip >= 0 || s.sw > 0) want *= .93f; s.sw -= dt;
        s.v = Mathf.MoveTowards(s.v, want, dt * (want > s.v ? 8.5f : 11)); s.avg = Mathf.Lerp(s.avg, s.v, 1 - Mathf.Exp(-.9f * dt)); s.lag = Mathf.Lerp(s.lag, Mathf.Abs(s.v - s.avg), 1 - Mathf.Exp(-3 * dt)); s.swerve = Mathf.Lerp(s.swerve, side, 1 - Mathf.Exp(-14 * dt)); s.rad = Mathf.Clamp(s.rad + s.swerve * 1.7f * dt, Rs, 3.1f); if (s.rad < Rs + .42f && s.stun <= 0 && side >= 0) s.rad += dt * .5f; if (k == run2 && s.stun > -.3f && s.stun <= 0) s.rad = Mathf.Max(s.rad, Mathf.MoveTowards(s.rad, 1.80f, dt * 3));
        float da = way * s.v / s.rad * dt; s.ang += da; s.trip += Mathf.Abs(da); if (s.stun <= 0 && s.v > 1.5f) for (int i = 0; i < 6; i++) if (SeatOf(i) is Kid q && Mathf.Abs(Mathf.DeltaAngle(s.ang * Mathf.Rad2Deg, A(i) * Mathf.Rad2Deg)) * Mathf.Deg2Rad * Rs < .26f && s.rad < Rs + .37f) { s.rad = Rs + .52f; s.v *= .35f; s.stun = .22f; q.a.Kick(3, 90); Malhae(q, "밟힘"); Snd("ttak", .5f * Near(k), .7f); puffs.Dust(k.m.p, .5f, 5); if (k == My) { cam.Shake(.25f); Rumble(.5f, .08f); } }
        Place_(k, dt); float ph0 = s.ph; s.ph += s.v * dt / .62f; if ((int)s.ph != (int)ph0) { float d = My == k ? .5f : Mathf.Clamp01(1.25f - (k.m.p - My.m.p).magnitude / 2.7f); Snd("sabak", .42f * d, R(.9f, 1.1f)); if (s.v > 3 && Random.value < .5f) puffs.Dust(k.m.p, .25f, 2); }
        // 수건 쥔 손. 놓기 전엔 배 앞에 숨기고, 쫓을 땐 흔들고 뛰고, 휘두름
        var f = Turn90(Dir(s.ang)) * way; var rt = new Vector2(f.y, -f.x); bool mineT = k == holder; if (s.dip >= 0) { s.dip += dt; float u = s.dip / Dip; var b = Dir(s.ang) * (Rs + .34f); k.f.crouch = .34f * Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI); bool rs = Vector2.Dot(rt, -Dir(s.ang)) > 0; var to = W(F3(b) + Vector3.up * (k.y + .10f)); k.a.reach = Vector3.Lerp(Deun(k), to, Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI)); k.a.reachW = 1; if (u >= .5f && !s.hit) { s.hit = true; Sfx.Play(ear, Cloth, (s.fake ? .14f : .30f) * (k == My ? 1 : Mathf.Clamp01(1.2f - (k.m.p - My.m.p).magnitude / 2.2f)), s.fake ? 1.25f : 1); if (!s.fake) Laid(k); else Fooled(k); } if (u >= 1) { s.dip = -1; k.f.crouch = 0; } }
        else if (s.whip >= 0) Whip(k, s, f, rt, dt); else if (mineT) { k.a.reach = Deun(k); k.a.reachW = Mathf.MoveTowards(k.a.reachW, s.stun > 0 ? 0 : 1, dt * 7); } else k.a.reachW = Mathf.MoveTowards(k.a.reachW, 0, dt * 6);
        k.f.lookWide = 120; k.f.lookRange = 9; k.f.look = chase ? k == tag ? run2?.a.Head : tag.a.Head : null;
    }
    void Place_(Kid k, float dt) { var s = Of(k); var f = Turn90(Dir(s.ang)) * way; k.m.p = Dir(s.ang) * s.rad; k.m.v = f * s.v + Dir(s.ang) * s.swerve * 1.2f * Mathf.Clamp01(s.v); Aim(k.m, s.stun > 0 && k == run2 ? f : f * Mathf.Max(.3f, s.v) + Dir(s.ang) * s.swerve * .8f, dt, 12); Pose(k, dt); }
    // 수건 든 손. 배 앞에 들면 날리는 수건이 배를 뚫어서 몸 옆에 듦. 어깨에서 잼
    Vector3 Deun(Kid k) { var T = k.a.transform; var e = T.TransformPoint(DwiTtara.Eokkae(k.a)); var s = Of(k); return e + (T.right * (chase ? .235f : .205f) + T.forward * (chase ? .15f : .04f) + Vector3.up * (chase ? -.12f + .04f * Mathf.Sin(s.ph * 6.28f) : -.235f)) * k.scale; }
    Momjit hm; void Jumeok(bool on) { if (hm) hm.Want[0] = Momjit.Auto; hm = on && holder != null ? holder.f.GetComponentInChildren<Momjit>() : null; if (hm) hm.Want[0] = Momjit.Fist; }
    Kid holder; void Hold_(Kid k) { holder = k; Jumeok(true); if (!ttara) ttara = DwiTtara.Kkeut(this, Dalgi); held.gameObject.SetActive(true); held.SetParent(null); held.localScale = Vector3.one; held.SetParent(k.f.palm, true); held.position = k.f.palm.position; }
    Renderer hr_, sr_; Kid s0_;      // 코앞이라 안 그리는 애는 수건도 안 그림
    DwiTtara ttara; void Dalgi() { if (held == null || !held.gameObject.activeSelf || holder == null) return; var s = Of(holder); if (s == null) return; if (!hr_) hr_ = held.GetComponentInChildren<Renderer>(); if (hr_ && s0_ != holder) { s0_ = holder; sr_ = holder.a.GetComponentInChildren<SkinnedMeshRenderer>(); } if (hr_ && sr_) hr_.forceRenderingOff = sr_.forceRenderingOff; held.position = (hm ? hm.Hand(0) : holder.f.palm.position) + Vector3.up * .012f; var go_ = Turn90(Dir(s.ang)) * way; var back = stage.TransformDirection(F3((-go_ + new Vector2(go_.y, -go_.x) * (s.whip >= 0 ? 0 : .45f)).normalized)); float a = s.whip >= 0 ? 80 : Mathf.Clamp(s.v * 17, 0, 62) + Mathf.Sin(Time.time * 19) * Mathf.Min(1, s.v * .4f) * 9; var ax = Vector3.Cross(Vector3.down, s.whip > .10f ? -back : back); held.rotation = Quaternion.AngleAxis(a, ax) * Quaternion.LookRotation(back); }
    void Dip_(Kid k, bool fake) { var s = Of(k); s.dip = 0; s.fake = fake; s.hit = false; if (fake) { fakes++; if (k == My) tricks++; } }
    int NearSeat(float a, float far = .46f) { int b = -1; for (int i = 0; i < 6; i++) { float d = Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, A(i) * Mathf.Rad2Deg)) * Mathf.Deg2Rad; if (d < far && SeatOf(i) != null) { far = d; b = i; } } return b; }
    void Laid(Kid k) { var s = Of(k); int i = NearSeat(s.ang, .9f); if (i < 0) return; mark = SeatOf(i); dropSeat = i; since = 0; s.trip = 0; var o = Dir(A(i)); laid.gameObject.SetActive(true); laid.localPosition = F3(o * (Rs + .34f)) + Vector3.up * .002f; laid.localRotation = Quaternion.Euler(0, R(0, 360), 0); held.gameObject.SetActive(false); Jumeok(false); holder = null; foreach (var q in kid) { var z = Of(q); if (q == mark || z.seat < 0 || q == My) continue; float d = Mathf.Abs(Mathf.DeltaAngle(A(z.seat) * Mathf.Rad2Deg, A(i) * Mathf.Rad2Deg)); z.know = d > 80 ? R(.35f, 1.5f) : d > 50 ? R(1.6f, 3.4f) : -1; } if (k == My) { Rumble(.2f, .05f); talk.Hint("W", "한 바퀴 돌기", "Space", "빨리 뛰기"); } }
    void Fooled(Kid k) { int i = NearSeat(Of(k).ang, .9f); if (i < 0) return; var q = SeatOf(i); if (q != My) { if (Of(q).cool <= 0 && Random.value < Mathf.Lerp(.62f, .30f, q.skill)) Of(q).itch = R(.25f, .9f); } if (Random.value < (q == My ? .45f : .3f)) { var g = kid.Where(x => x != q && x != My && Of(x).seat >= 0 && Mathf.Abs(Mathf.DeltaAngle(A(Of(x).seat) * Mathf.Rad2Deg, A(i) * Mathf.Rad2Deg)) > 80).OrderBy(_ => Random.value).FirstOrDefault(); if (g != null) StartCoroutine(After(R(.3f, .9f), () => { if (how == "" && !chase) Giggle(g); })); } }
    void Whip(Kid k, St s, Vector2 f, Vector2 rt, float dt)
    {
        s.whip += dt; float u = s.whip / .26f; var sh = F3(k.m.p) + Vector3.up * (k.y + .80f * k.scale); var from = sh - F3(f) * .20f + Vector3.up * .34f + F3(rt) * .16f; var to = sh + F3(f) * .46f - Vector3.up * .06f; k.a.reach = W(Vector3.Lerp(from, to, Mathf.SmoothStep(0, 1, Mathf.Clamp01((u - .35f) / .4f)) )); k.a.reachW = 1; if (!s.hit && u > .5f && u < .95f) { var t = k == tag ? null : tag; if (t != null) { var g = Of(t); float gap = Ahead_(s, g) * (s.rad + g.rad) / 2; if (gap > -.1f && gap < 1.02f && Mathf.Abs(g.rad - s.rad) < .36f) { s.hit = true; Got(k); } } } if (u >= 1) { s.whip = -1; s.wcool = .62f; if (!s.hit) { s.sw = .38f; s.v *= .72f; if (k == My) Snd("hwak", .2f, .8f); } }
    }
    float Ahead_(St a, St b) => Mathf.DeltaAngle(a.ang * Mathf.Rad2Deg, b.ang * Mathf.Rad2Deg) * Mathf.Deg2Rad * way;
    void Got(Kid by) { how = "잡힘"; winner = by; Sfx.Play(ear, Cheol, .9f); tag.a.Kick(3, 170); tag.a.Kick(1, 1); puffs.Dust(tag.m.p, .8f, 9); if (by == My || tag == My) { cam.Shake(.4f); Thud(.10f); Rumble(.9f, .12f); } }

    // ── 끝난 것 보기 ──
    void Judge(float dt)
    {
        laughing -= dt; if (mark == null) return; since += dt; var s = Of(tag); if (!chase) { if (s.trip > Full - .20f) { how = "한 바퀴"; winner = tag; StartCoroutine(Pat(tag, () => W(F3(mark.m.p) + Vector3.up * (mark.y + .52f)) , .4f)); mark.a.Kick(3, 100); mark.a.Face(3); Snd("ttak", .6f, 1); if (tag == My || mark == My) { cam.Shake(.2f); Thud(.08f); } } return; }
        if (s.trip > Full - .10f) { how = "앉음"; winner = tag; return; } var c = Of(run2); if (c.stun <= 0) { float gap = Ahead_(c, s) * (c.rad + s.rad) / 2; if (gap > -.2f && gap < .40f && Mathf.Abs(c.rad - s.rad) < .40f) Got(run2); }
    }
    void Beat(float dt) { if (chase) { clapT = Mathf.MoveTowards(clapT % 1, .5f, dt); return; } float a = clapT; clapT += dt * 1.75f; if ((int)a != (int)clapT) { beat++; Sfx.Play(ear, Clap, beat % 4 == 3 ? .10f : .20f, R(.94f, 1.06f)); } }

    // ── 내 손이랑 발 ──
    void Mine(St s, out float want, out float side, out bool dash)
    {
        var mv = Pad.Move; want = mv.y > .2f ? chase ? 3.05f : 2.5f : chase ? 1.2f : mv.y < -.2f ? 0 : .9f; dash = Pad.Kb != null && On(Key.Space) && mv.y > .2f; side = mv.x * (way > 0 ? 1 : -1); if (chase) { hud.Bar(0, leg[0].wind); if (mark == My && MouseHit && s.whip < 0 && s.wcool <= 0 && s.stun <= 0) { s.whip = 0; s.hit = false; whips++; Snd("hwak", .55f, 1.1f); } return; } hud.Bar(0, -1); if (mark != null || s.dip >= 0) return; if (MouseHit) { if (NearSeat(s.ang + way * .12f) >= 0) Dip_(My, false); } else if ((Down(Key.R) || Pad.Undo) && NearSeat(s.ang + way * .12f) >= 0) Dip_(My, true);
    }
    // ── 애들 발이랑 술래 머리 ──
    void Plan(bool first) { var s = Of(tag); planFake = fakes < 2 && Random.value < Mathf.Lerp(.22f, .55f, hard); int to = -1; if (Of(My).seat >= 0 && Random.value < (planFake ? .40f : .56f)) to = Of(My).seat; else { var q = kid.Where(k => k != tag && k != My && Of(k).seat >= 0).OrderBy(_ => Random.value).First(); to = Of(q).seat; } float d = Mathf.Repeat((A(to) - s.ang) * way, Full); if (d < 1.0f) d += Full; if (first && Random.value < .4f) d += Full; planA = s.trip + d - .28f; }
    void Think(Kid k, St s, float dt, out float want, out float side, out bool dash)
    {
        dash = false; side = Mathf.Clamp((Rr - .06f - s.rad) * 3, -1, 1); if (!chase)
        {
            want = mark != null ? Mathf.Lerp(2.75f, 3.1f, k.skill) : 2.45f + .22f * Mathf.Sin(Time.time * .9f + k.id); if (mark == null && s.dip < 0 && s.trip > planA) { if (NearSeat(s.ang + way * .2f, .9f) < 0) { Plan(false); return; } Dip_(k, planFake); if (planFake) { Plan(false); } } return;
        }
        var o = Of(k == tag ? run2 : tag); float gap = Ahead_(s, o) * (s.rad + o.rad) / 2, sk = k.skill; if (k == tag)
        {
            want = Mathf.Lerp(3.02f, 3.32f, sk); float back = -gap; dash = back < 1.6f && leg[k.id].wind > .1f && back > -.5f; if (o.whip >= 0 && o.whip < .10f && Random.value < dt * Mathf.Lerp(3, 16, sk)) s.itch = R(.20f, .34f) * (s.rad < 2.1f ? 1 : -1); if (s.itch > 0) { s.itch = Mathf.MoveTowards(s.itch, 0, dt); side = 1; } else if (s.itch < 0) { s.itch = Mathf.MoveTowards(s.itch, 0, dt); side = -1; } else if (back > 0 && back < 1.4f) side = Mathf.Clamp(((o.rad > 2.0f ? 1.80f : 2.25f) - s.rad) * 3, -1, 1) * Mathf.Lerp(.3f, .9f, sk); else side = Mathf.Clamp((1.80f - s.rad) * 3, -1, 1);
        }
        else { want = Mathf.Lerp(3.00f, 3.34f, sk); dash = gap > .5f && leg[k.id].wind > .05f; side = Mathf.Clamp((o.rad - s.rad) * 3.5f, -1, 1) * Mathf.Lerp(.5f, 1, sk); if (gap > 1.6f) side = Mathf.Clamp((1.78f - s.rad) * 3, -1, 1); if (s.whip < 0 && s.wcool <= 0 && s.stun <= 0 && gap > .3f && gap < 1.0f && Mathf.Abs(o.rad - s.rad) < .32f && Random.value < dt * Mathf.Lerp(3, 11, sk)) { s.whip = 0; s.hit = false; Snd("hwak", .5f * Near(k), 1); } }
    }

    // ── 카메라 ── 앉으면 어깨 너머로 건너편을 보고(뒤는 안 보임), 더듬으면 옆에서, 뛰면 등 뒤 바깥쪽
    void Cam_(bool cut)
    {
        float dt = Time.deltaTime; var s = Of(My); camOff = Mathf.Clamp(camOff - stroke.x * 2.4f, -1.5f, 1.5f); cam.clear = false; if (phase == "모임" && s.seat < 0 || phase == "모임") { Glide(new Vector3(3.6f, 2.1f, -1.6f), new Vector3(0, .5f, 0), 48, .5f, cut); return; }
        if (s.seat >= 0)
        {
            var o = Dir(A(s.seat)); var p = o * Rs; if (s.grope >= 0) { var r = Turn90(o); Glide(F3(p - o * .30f + r * 1.25f) + Vector3.up * .74f, F3(p + o * .16f) + Vector3.up * .30f, 46, .16f); return; }
            if (chase || phase == "쉼") { Glide(F3(o * (Rs + 1.7f)) + Vector3.up * 1.75f, new Vector3(0, .35f, 0), 56, .45f); return; }
            var f = Dir(A(s.seat) + Mathf.PI + camOff * .8f); var ri = new Vector2(f.y, -f.x); Glide(F3(p + o * .92f + ri * .46f) + Vector3.up * 1.22f, F3(p + f * 2.0f) + Vector3.up * .36f, 58, .22f, cut); return;
        }
        var t = Turn90(Dir(s.ang)) * way; var ot = Dir(s.ang); float a = camOff; var bk = -t * Mathf.Cos(a) + ot * Mathf.Sin(a) * way; if (stroke.sqrMagnitude < 1e-6f) camOff = Mathf.Lerp(camOff, 0, 1 - Mathf.Exp(-1.4f * dt)); Glide(F3(My.m.p + bk * 1.95f + ot * .55f) + Vector3.up * (1.42f + My.y), F3(My.m.p + t * 1.05f - ot * .42f) + Vector3.up * .62f, 58 + (chase ? 4 : 0), .20f, cut);
    }

    // ── 벌칙 ── 엉덩이로 이름 쓰기
    IEnumerator Butt(Kid k)
    {
        phase = "벌칙"; hud.Tag(); talk.Hint(); Fresh_(); hud.Bar(0, -1); held.gameObject.SetActive(false); laid.gameObject.SetActive(false); run2 = null; int n = 0; foreach (var q in kid) { q.a.reachW = q.a.reachW2 = 0; var s = Of(q); s.seat = -1; if (q == k) { q.m.Stand(Vector2.zero, 0); q.m.yaw = 0; } else { s.seat = n++; q.m.Stand(Dir(A(s.seat)) * Rs, 0); q.a.Snap(Sit); } Pose(q, .1f); } { var l = kid.Where(q => q != k && q != My && q.id != 5).ToList(); Malhae(l[Random.Range(0, l.Count)], "벌칙", true); } cam.Cut(); Vector2[][] ink = k == My ? new[] { new[] { V(1, 1), V(1, -1) }, new[] { V(1, -.1f), V(-1, -.1f) }, new[] { V(-1, 1), V(-1, -1) }, new[] { V(-1, 0), V(-.2f, 0) } } : new[] { new[] { V(-1, 1), V(1, 1) }, new[] { V(-1, 1), V(-1, 0), V(1, 0) }, new[] { V(.2f, .5f), V(1, .5f) }, new[] { V(1, 1), V(1, -.2f) }, new[] { V(-1, -.4f), V(1, -.4f), V(1, -1) } };
        k.a.Face(4); foreach (var q in kid) if (q != k) q.a.Face(2); float t0 = 0; IEnumerator Go_(Vector2 a, Vector2 b, float sec) { for (float t = 0; t < sec; t += Time.deltaTime) { float dt = Time.deltaTime; t0 += dt; clapT += dt * 3.2f; if ((int)clapT != (int)(clapT - dt * 3.2f)) Sfx.Play(ear, Clap, .26f, R(.94f, 1.06f)); var p = Vector2.Lerp(a, b, Mathf.SmoothStep(0, 1, t / sec)); k.a.Go(new Acting.Pose().Hip(p.x * .125f, -.10f + p.y * .062f, -.085f, 26, p.x * 9, -p.x * 9).Back(8, -p.x * 5, p.x * 6, 6, -p.x * 5, p.x * 5).Head(-24, 0, p.x * 5).Hand(.15f, .60f, .10f, -.15f, .60f, .10f).Elbow(1.7f, 1.7f, .5f, .5f).Foot(.05f, 0, 0, -.05f, 0, 0).Tip(0, 0, 14, -14), 6, .72f); foreach (var q in kid) { q.m.v = Vector2.zero; if (q == k) Pose(q, dt); else { Sitting(q, dt); float c = Mathf.Abs(Mathf.Sin(clapT * Mathf.PI)); } } stroke = Pad.Stroke(); Glide(new Vector3(-2.35f, 1.0f, .95f), new Vector3(.05f, .56f, 0), 40, .3f); yield return null; } }
        var at = Vector2.zero; yield return Go_(at, at, .5f); foreach (var l in ink) { yield return Go_(at, l[0], .20f); for (int i = 1; i < l.Length; i++) { Snd("hwak", .3f, R(1.1f, 1.5f)); yield return Go_(l[i - 1], l[i], .30f); } at = l[l.Length - 1]; if (Random.value < .55f) Malhae(kid[Random.Range(2, 7)], "벌칙구경"); } yield return Go_(at, Vector2.zero, .4f); foreach (var q in kid) { Of(q).seat = -1; q.a.reachW = q.a.reachW2 = 0; }
    }
    static Vector2 V(float x, float y) => new Vector2(x, y);

    float botG = -1; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kR = false; press = false; var s = Of(My); if (phase == "앉음") { if (s.grope >= 0 || s.cool > 0) { botG = -1; return; } bool mineM = mark == My; float dt = Time.deltaTime; if (mineM && since > .4f && botG < 0 && Random.value < dt * Mathf.Lerp(.25f, 2.2f, skill)) botG = .1f; else if (!mineM && laughing > 0 && botG < 0 && Random.value < dt * Mathf.Lerp(.5f, .12f, skill)) botG = .1f; if (botG >= 0) { botG -= dt; if (botG < 0) press = true; } return; }
        if (phase == "돌기") { kW = true; if (mark != null) { kSpace = s.trip > Full * .6f; return; } if (s.dip >= 0 || s.trip < 1.5f) return; int i = NearSeat(s.ang + way * .12f, .20f); if (i < 0) return; var q = SeatOf(i); bool easy = Of(q).cool > .6f; if (easy || Random.value < Mathf.Lerp(.08f, .01f, skill)) press = true; else if (fakes < 4 && Random.value < Mathf.Lerp(.0f, .06f, skill)) kR = true; return; }
        if (phase == "도망") { kW = true; var o = Of(run2); float back = Ahead_(o, s) * Rr; kSpace = back < 1.7f || s.trip > 4.4f; float want = back < 1.4f && o.whip >= 0 && skill > .4f ? (s.rad < 2.05f ? 2.45f : 1.80f) : 1.82f; float e = (want - s.rad) * (way > 0 ? 1 : -1); kD = e > .06f; kA = e < -.06f; return; }
        if (phase == "쫓기") { kW = true; var o = Of(tag); float gap = Ahead_(s, o) * Rr; kSpace = skill > .3f; float want = gap > 1.5f ? Mathf.Lerp(2.1f, 1.80f, skill) : o.rad; float e = (want - s.rad) * (way > 0 ? 1 : -1); kD = e > .06f; kA = e < -.06f; press = gap > .2f && gap < Mathf.Lerp(1.6f, .98f, skill) && Mathf.Abs(o.rad - s.rad) < Mathf.Lerp(.9f, .30f, skill) && Mathf.Repeat(t, .1f) < .05f; }
    }
    protected override void Wipe() { hud.Bar(0, -1); if (held) Destroy(held.gameObject); if (laid) Destroy(laid.gameObject); held = laid = null; Jumeok(false); if (ttara) Destroy(ttara); ttara = null; holder = tag = mark = run2 = null; foreach (var k in kid) k.a.reachW = k.a.reachW2 = 0; base.Wipe(); }
}
