using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 말뚝박기. 셋이 셋. 한쪽은 나무에 등 대고 선 말뚝이랑 엎드린 말 둘, 한쪽은 달려와서 차례로 올라탐. 말이 무너지면 탄 쪽이, 떨어지면 말 쪽이 이김. 다 버티면 가위바위보
// 탈 때: 첫 번째가 멀리 가야 뒷사람 자리가 생김. 등 짚고 밀면 더 멀리, 공중에서 아래로 휙 하면 짧게 떨어지는 대신 쿵
// 말일 때: 다리 사이로 거꾸로 보고 있다가 떨어지는 순간 힘 주기. 다 타면 A D로 흔들어서 떨어뜨림. 기운 애가 있을 때 그쪽으로 흔들어야 떨어짐
public class Malttuk : Ddwi
{
    public static float hard = .3f; const float H1 = -.60f, H2 = -1.22f, Top = .60f, Seat_ = .455f, Front_ = -.42f, Back_ = -1.24f, Gap_ = .34f, Line = -1.62f, G = 9.8f, Run_ = 2.55f;
    protected override string[] Hello => new[] { "야, 말뚝박기 하자. 나는 말뚝 안 한다.", "동수 우리 편이다. 말뚝박기 할래?" }; protected override string[] Again => new[] { "허리 다 나았냐? 또 하자.", "야, 이번엔 내가 맨 앞에 탄다." }; protected override int Goal => 3;
    class Rol { public int st; public Vector3 p; public float v, vx, vy, tilt, tv, hp = 1, brace, sag, sh, t = -1, yaw, err, x0, aim, side, w = 1, high, hitS; public bool slam, pushed, wantSlam; }      // st 0 서 있음, 1 말, 2 말뚝, 3 달림, 4 공중, 5 탐, 6 떨어지는 중, 7 주저앉음
    readonly Rol[] ro = new Rol[7]; Rol Of(Kid k) => ro[k.id]; readonly List<Kid> up = new List<Kid>(); Kid h1, h2, post; List<Kid> team; int turn; float sway, swayV, wait, hold, shakeT, down_; bool mineUp, over; string why = ""; int res, slams, braces, drops; readonly Hwik hw = new Hwik(); int pick, hisPick, slip = -1; float rps = -1; static readonly string[] Rps = { "가위", "바위", "보" }; static readonly float[] Heavy = { 1, 1.45f, .9f, .92f, 1, 1.12f, .7f };
    static AudioClip Peok => Sfx.New("말뚝퍽", .34f, (t, r) => Mathf.Sin(6.2832f * (112 * t - 90 * t * t)) * .9f * Mathf.Exp(-t * 13) + ((float)r.NextDouble() - .5f) * .8f * Mathf.Exp(-t * 60)); static AudioClip Buseu => Sfx.New("말뚝우르르", .8f, (t, r) => { float x = 0; foreach (var a in new[] { 0f, .11f, .19f, .33f }) if (t > a) x += Mathf.Sin(6.2832f * (92 + a * 90) * (t - a)) * Mathf.Exp(-(t - a) * 15) + ((float)r.NextDouble() - .5f) * .5f * Mathf.Exp(-(t - a) * 34); return x * .55f; });

    static readonly Acting.Pose HorseP = new Acting.Pose().Hip(0, -.040f, -.05f, 78).Back(7, 0, 0, 9, 0, 0).Head(34).Hand(.150f, .470f, .500f, -.150f, .470f, .500f).Elbow(.8f, .8f, .5f, .5f).Foot(.060f, 0, -.04f, -.060f, 0, -.04f).Tip(0, 0, 10, -10),
        PostP = new Acting.Pose().Hip(0, -.030f, -.02f, -2).Back(-3, 0, 0, -3, 0, 0).Head(10).Hand(.125f, .620f, .290f, -.125f, .620f, .290f).Elbow(1.1f, 1.1f, .6f, .6f).Foot(.085f, 0, .02f, -.085f, 0, .02f).Tip(0, 0, 16, -16),
        RideP = new Acting.Pose().Hip(0, 0, 0, 4).Back(2, 0, 0, 2, 0, 0).Head(-2).Hand(.120f, .600f, .230f, -.120f, .600f, .230f).Elbow(1.1f, 1.1f, .5f, .5f).Foot(.175f, .185f, .03f, -.175f, .185f, .03f).Tip(26, 26, 34, -34),
        AirP = new Acting.Pose().Hip(0, 0, 0, 20).Back(8, 0, 0, 6, 0, 0).Head(-14).Hand(.140f, .640f, .330f, -.140f, .640f, .330f).Elbow(.7f, .7f, .4f, .4f).Foot(.170f, .200f, -.02f, -.170f, .200f, -.02f).Tip(30, 30, 24, -24), FlatP = new Acting.Pose().Hip(0, -.440f, -.05f, 86).Back(2, 0, 0, 0, 0, 0).Head(-20).Hand(.200f, .045f, .500f, -.200f, .045f, .500f).Elbow(1.2f, 1.2f, 1, 1).Foot(.070f, .02f, -.330f, -.070f, .02f, -.330f).Tip(60, 60, 8, -8);
    protected override Vector2 Yard => new Vector2(-2.6f, .9f);

    protected override IEnumerator Rounds()
    {
        foreach (var k in kid) if (k.name == "덕순이") k.name = "덕순"; for (int i = 0; i < 7; i++) { ro[i] = new Rol(); leg[i] = new Legs(); } score[0] = score[1] = 0; Count(); lookY = lookP = 0; Eye(true); mineUp = true; int n = 0, ups = 0; slams = braces = drops = 0;
        while (score[0] < 3 && score[1] < 3) { n++; yield return Ride_(n, mineUp ? ups++ : 0); bool win = res % 2 == 0 == mineUp; score[win ? 0 : 1]++; Count(); last = $"{n}판 {(mineUp ? "탐" : "말")} {(win ? "이김" : "짐")} {score[0]}:{score[1]} {why}, 쿵 {slams}, 버팀 {braces}, 떨굼 {drops}, 말 힘 {Of(h1).hp:0.0} {Of(h2).hp:0.0}"; phase = "쉼"; talk.Hint(); hud.Big($"{score[0]} 대 {score[1]}", 1.5f, win ? Gold : Pale); if (win && Random.value < .35f) StartCoroutine(After(1.2f, () => Malhae(kid[6], "구경"))); for (float t = 0; t < 1.9f; t += Time.deltaTime) { Tick2(Time.deltaTime); Watch_(); yield return null; } mineUp = win; }
        bool w = score[0] > score[1]; hard = Mathf.Clamp(hard + (w ? .13f : -.13f), .05f, .95f); yield return Finale(w, w ? "이겼다!" : "졌다", k => (k.id == 0 || k.id == 2 || k.id == 3 || k.id == 6) == w, null);
    }

    // ── 한 판 ── res 0 말이 무너짐, 1 떨어짐, 2 가위바위보를 탄 쪽이 이김, 3 말 쪽이 이김
    IEnumerator Ride_(int n, int nth)
    {
        phase = "모임"; talk.Hint(); Fresh_(); for (int i = 0; i < 7; i++) ro[i] = new Rol { w = Heavy[i], err = Bell() }; up.Clear(); down_ = 0; over = false; res = -1; sway = swayV = 0; hold = 0; turn = 0; wait = 0; rps = -1; shakeT = 1.5f; pick = 1; upside = false; foreach (var k in kid) if (k != My) k.skill = Mathf.Clamp01(Skills[k.id] + (k.id == 1 || k.id == 4 || k.id == 5 ? (hard - .3f) * .6f : 0)); hud.Tag($"{n}번째 판", mineUp ? "우리 차례" : "덕배네 차례"); if (n > 1) Sibeom.Jjokji(hud, mineUp ? "Malttuk" : "Malttuk 말");
        if (mineUp) { team = nth % 2 == 0 ? new List<Kid> { My, kid[3], kid[2] } : new List<Kid> { kid[3], kid[2], My }; h1 = kid[1]; h2 = kid[5]; post = kid[4]; } else { team = Random.value < .6f ? new List<Kid> { kid[4], kid[5], kid[1] } : new List<Kid> { kid[5], kid[1], kid[4] }; h1 = kid[3]; h2 = My; post = kid[2]; }
        cam.To(new Vector3(-3.9f, 1.7f, 2.2f), new Vector3(-1.4f, .6f, 0), 50, .5f); yield return Gather(k => k == post ? new Vector2(0, 0) : k == h1 ? new Vector2(H1, 0) : k == h2 ? new Vector2(H2, 0) : k.id == 6 ? new Vector2(-1.4f, -1.55f) : new Vector2(-5.2f - .55f * team.IndexOf(k), team.IndexOf(k) == 0 ? 0 : .38f), k => k == post ? 180 : k.id == 6 ? 90 : 0, 3.6f, 6);
        foreach (var k in kid) { var r = Of(k); r.p = new Vector3(k.m.p.x, 0, k.m.p.y); if (k == post) r.st = 2; else if (k == h1 || k == h2) r.st = 1; } phase = "엎드림"; { int q = Random.Range(0, 4); Malhae(mineUp ? q < 2 ? Deok : kid[q + 2] : q < 2 ? kid[2] : q == 2 ? kid[3] : My, "엎드림", true); } for (float t = 0; t < 1.1f; t += Time.deltaTime) { Tick2(Time.deltaTime); Watch_(); yield return null; }
        while (!over)
        {
            float dt = Time.deltaTime; stroke = Pad.Stroke(); Kid now = turn < 3 ? team[turn] : null;
            if (now != null) { wait -= dt; var r = Of(now); if (r.st == 0 && wait <= 0) { r.st = 3; r.v = 0; r.p = new Vector3(-5.2f, 0, 0); hw.Clear(); if (now != My) { Plan_(now); if (Random.value < .6f) Malhae(now, "뛴다"); } } }
            phase = now == null ? rps >= 0 ? "가위바위보" : "버티기" : now == My ? Of(My).st == 4 ? "공중" : "달리기" : mineUp ? up.Contains(My) ? "버티기" : "구경" : "말"; Play_(dt); Tick2(dt); Watch_(); if (now == null && !over && rps < 0) { hold += dt; if (hold > 4 && !tip) tip = Malhae(kid[2], "요령", true, (mineUp ? post : team[0]).name); if (hold > 6.5f) StartCoroutine(Rps_()); } yield return null;
        }
        yield return null;
    }
    void End_(int r, string w) { if (over) return; over = true; res = r; why = w; bool win = r % 2 == 0 == mineUp; Snd(win ? "win" : "aww", .5f); foreach (var k in kid) k.a.Face((team.Contains(k) == (r % 2 == 0)) ? 2 : 4); }

    // 애들이 어디쯤 떨어질지 미리 정함
    float Air(float vy, float y) => (vy + Mathf.Sqrt(Mathf.Max(0, vy * vy - 2 * G * y))) / G;
    void Plan_(Kid k) { var r = Of(k); float room = up.Count == 0 ? Front_ : Of(up[^1]).p.x - Gap_; r.aim = Mathf.Clamp(room, Back_, Front_) + r.err * .13f * (1 - k.skill); r.wantSlam = Random.value < (k == Deok ? .85f : .25f + .3f * hard); r.x0 = Mathf.Min(r.aim - Run_ * Air(3.0f, .145f) + (r.wantSlam ? .22f : 0), Line + .02f); }
    void Jump(Kid k) { var r = Of(k); if (r.st != 3) return; r.st = 4; r.vx = r.v; r.vy = 3.0f; r.high = 0; Snd("press", .5f * Near(k), .9f); puffs.Dust(new Vector2(r.p.x, 0), .5f, 6); hw.Clear(); if (k == My) Rumble(.3f, .05f); }
    float SeatY(float x) => Top - (x > (H1 + H2) / 2 ? Of(h1).sag : Of(h2).sag) - Seat_;

    void Play_(float dt)
    {
        foreach (var k in team) { var r = Of(k); if (k == My) continue; if (r.st == 3 && r.p.x >= r.x0) Jump(k); if (r.st == 4 && r.wantSlam && !r.slam && r.vy < .8f && r.p.x > r.aim - .10f) Slam_(k); }
        var m = Of(My); if (m.st == 3) { talk.Hint("Space", "금에서 뛰기"); if (Down(Key.Space) || MouseHit) Jump(My); else if (m.p.x > Line + .20f) { m.v = 0; m.p.x = Line + .12f; m.st = 0; wait = 99; Of(h2).hp -= .03f; Snd("tok", .6f, .7f); Malhae(h2, "박음", true); StartCoroutine(Redo()); } }
        else if (m.st == 4) { talk.Hint("왼쪽 단추", "등 짚기", "마우스", "아래로 찍기"); if (MouseHit && !m.pushed && m.p.x > -1.60f && m.p.x < -.75f && m.p.y < .62f) { m.pushed = true; m.vx += .55f; m.vy = Mathf.Max(m.vy, 0) + .75f; Of(h2).hp -= .03f; Snd("teok", .5f, 1.1f); Rumble(.4f, .05f); } if (hw.Step(stroke, Vector2.down, dt)) Slam_(My); }
        else if (m.st == 5 && rps < 0) { talk.Hint("마우스", "중심 잡기", "Space", "엉덩방아 찧기"); m.tv += stroke.x * 26; shakeT -= dt; if ((Down(Key.Space) || MouseHit) && shakeT < 0) { shakeT = .55f; m.hitS = 1; m.tv += (Random.value < .5f ? -1 : 1) * R(.7f, 1.3f); Hurt(m.p.x, .075f * m.w); Sfx.Play(ear, Peok, .5f, 1.15f); cam.Shake(.12f); } }
        else if (m.st == 1)
        {
            if (rps < 0) { if (turn < 3) { talk.Hint("왼쪽 단추", "힘주기"); if (MouseHit && m.t < 0) { m.t = 0; m.brace = 1; Shout(My, "으읏!", "끙!"); } } else { talk.Hint("마우스", "버티기", "A D", "흔들기"); swayV += stroke.x * 20; shakeT -= dt; float mx = Pad.Move.x; if (Mathf.Abs(mx) > .5f && shakeT < 0) { shakeT = .50f; Shake_(Mathf.Sign(mx), 1.05f); m.hp -= .035f; } } } if (m.t >= 0) { m.t += dt; m.brace = m.t < .26f ? 1 : 0; if (m.t > .62f) m.t = -1; }
        }
        // 말 쪽 애들이 흔듦
        if (up.Count > 0 && mineUp && rps < 0) { shakeH -= dt; if (shakeH < 0) { shakeH = R(1.1f, 2.1f) - .5f * hard; float d = 0; foreach (var k in up) if (Mathf.Abs(Of(k).tilt) > Mathf.Abs(d)) d = Of(k).tilt; Shake_(Random.value < .35f + .5f * hard && d != 0 ? Mathf.Sign(d) : Random.value < .5f ? -1 : 1, .70f + .55f * hard); if (Random.value < .25f) Malhae(Deok, "흔듦"); } }
    }
    float shakeH = 1.4f; IEnumerator Redo() { yield return new WaitForSeconds(.5f); var m = Of(My); for (float t = 0; t < 1.5f && (m.p.x > -4.6f); t += Time.deltaTime) { m.p.x -= 2.4f * Time.deltaTime; yield return null; } m.st = 0; wait = 0; }
    void Slam_(Kid k) { var r = Of(k); if (r.st != 4 || r.slam) return; r.slam = true; r.high = r.p.y; r.vx *= .35f; r.vy = Mathf.Min(r.vy, -3.8f); Snd("whoosh", .5f * Near(k), .9f); if (k == My) { cam.Punch(.3f); } }
    void Shake_(float dir, float f) { swayV += dir * f * 1.1f; foreach (var k in up) Of(k).tv += dir * f * R(.8f, 1.25f) * (k == My ? 1.25f : 1.55f); Snd("sarak", .5f, .8f); cam.Shake(.10f); Of(h1).sh = Of(h2).sh = 1; }
    void Hurt(float x, float d) { var h = Of(x > (H1 + H2) / 2 ? h1 : h2); var o = Of(x > (H1 + H2) / 2 ? h2 : h1); h.hp -= d * (1 - .85f * h.brace); o.hp -= d * .25f * (1 - .85f * o.brace); }

    void Land(Kid k)
    {
        var r = Of(k); float room = up.Count == 0 ? Front_ : Of(up[^1]).p.x - Gap_; turn++; wait = mineUp && turn < 3 && team[turn] == My ? .5f : .75f; if (r.p.x < Back_ - .16f || room < Back_ - .03f) { r.st = 6; r.t = 0; r.side = Random.value < .5f ? -1 : 1; r.vx = -.6f; r.tilt = 0; Snd("aww", .4f); End_(1, room < Back_ - .03f ? "자리 없음" : "못 탐"); if (k != My) Malhae(k, room < Back_ - .03f ? "자리없음" : "넘어짐", true); return; }
        if (r.p.x > room) { if (up.Count > 0) { var q = Of(up[^1]); q.tv += R(-.8f, .8f); Snd("tok", .5f, .8f); if (k == My || up[^1] == My) cam.Shake(.2f); } } r.p.x = Mathf.Clamp(r.p.x, Back_, room); r.st = 5; r.tilt = r.err * .10f; r.tv = 0; up.Add(k); float hit = .13f * r.w + (r.slam ? .22f * r.w * Mathf.Clamp01(.55f + r.high) : 0); var h = Of(r.p.x > (H1 + H2) / 2 ? h1 : h2); var hk = r.p.x > (H1 + H2) / 2 ? h1 : h2;
        if (hk != My && h2 != My) h.brace = Random.value < hk.skill * .55f ? 1 : 0; else if (hk != My) h.brace = Random.value < .5f ? 1 : 0; bool held = Of(My).st == 1 && Of(My).brace > .5f; if (Of(My).st == 1 && hk == h1) Hurt(H2, hit * (held ? .1f : .7f)); Hurt(r.p.x, hit); if (hk != My) h.brace = 0; h.hitS = 1; r.hitS = 1; Sfx.Play(ear, Peok, (.5f + hit * 1.6f) * Near(k), r.slam ? .85f : 1.1f); cam.Shake(.18f + hit * 1.3f); Rumble(.4f + hit, .12f); puffs.Dust(new Vector2(r.p.x, 0), .5f + hit, 8); if (r.slam) { Thud(.07f); if (k == My) slams++; }
        if (Of(My).st == 1) { if (held) { braces++; Snd("ting", .4f); } Of(My).t = -1; Of(My).brace = 0; } if (hk != My && Random.value < .6f) StartCoroutine(After(.25f, () => { if (!over) Malhae(hk, "눌림", false, k.name); })); shakeH = R(.9f, 1.5f);
        if (k == My && up.Count == 1 && room - r.p.x > .26f) Malhae(team[1], "뒷자리", true);
    }

    // ── 한 박자 ──
    void Tick2(float dt)
    {
        foreach (var k in kid)
        {
            var r = Of(k); r.hitS = Mathf.MoveTowards(r.hitS, 0, dt * 3.5f); r.sh = Mathf.MoveTowards(r.sh, 0, dt * 2.2f); switch (r.st)
            {
                case 0: { float vx = (r.p.x - k.m.p.x) / Mathf.Max(.001f, dt); k.m.p = new Vector2(r.p.x, r.p.z); k.m.v = new Vector2(Mathf.Clamp(vx, -3, 3), 0); Pose(k, dt); break; }
                case 3: { r.v = Mathf.MoveTowards(r.v, Run_ * (k == My ? 1.02f : 1), 3.6f * dt); r.p.x += r.v * dt; r.p.z = Mathf.MoveTowards(r.p.z, 0, dt); k.m.p = new Vector2(r.p.x, r.p.z); k.m.v = new Vector2(r.v, 0); k.m.yaw = 0; Pose(k, dt); r.high -= dt * r.v; if (r.high < 0) { r.high = .52f; Snd("step", .55f * (Of(My).st == 1 ? Mathf.InverseLerp(-6, -1.4f, r.p.x) + .15f : Near(k)), .85f + .1f * r.w); } break; }
                case 4: { r.p.x += r.vx * dt; if (up.Count > 0) { float room = Of(up[^1]).p.x - Gap_ + .05f; if (r.p.x > room && room > -5) { r.p.x = Mathf.Max(r.p.x - r.vx * dt, room); r.vx *= .2f; } }      /* 앞사람 등에 막힘 */
                    r.vy -= G * dt; r.p.y += r.vy * dt; if (r.vy < 0 && r.p.x > Back_ - .16f && r.p.y <= SeatY(r.p.x)) { r.p.y = SeatY(r.p.x); Land(k); } else if (r.p.y <= 0) { r.p.y = 0; Land(k); } if (r.p.x > -.30f) { r.p.x = -.30f; r.vx = 0; } Put_(k, r.p, 0, 0, Acting.Pose.Mix(AirP, RideP, r.vy < 0 ? .6f : .2f), 11); break; }
                case 5: { bool calm = over || rps >= 0; float g = calm ? -20 : 5.0f; r.tv += (g * r.tilt - 1.3f * r.tv + (calm ? -5 * r.tv : 0) + (Mathf.PerlinNoise(Time.time * 1.1f, k.id * 7) - .47f) * 3.8f) * dt; if (k != My && !calm) { float c = 7.6f + 5.5f * k.skill; r.tv += (-c * r.tilt - (.6f + 1.5f * k.skill) * r.tv) * dt; } r.tilt += r.tv * dt; r.p.y = Mathf.Lerp(r.p.y, SeatY(r.p.x), 1 - Mathf.Exp(-22 * dt)); var o = r.p; o.z = -sway * .10f; o.y += .05f * Mathf.Sin(r.hitS * Mathf.PI) * (k == My && !r.slam ? 1 : .4f); Put_(k, o, 0, r.tilt * 38, RideP, 9); if (Mathf.Abs(r.tilt) > .38f && k == My && Mathf.Repeat(Time.time, .5f) < dt) Rumble(.3f, .05f); if (!calm && Mathf.Abs(r.tilt) > 1) Drop_(k); break; }
                case 6: Fall_(k, r, dt); break;
                case 1: { Of(k).hp = Mathf.Min(1, r.hp); bool low = down_ > 0; r.sag = Mathf.Lerp(r.sag, low ? .40f : .02f + .10f * (1 - Mathf.Clamp01(r.hp)) + .05f * r.hitS, 1 - Mathf.Exp(-(low ? 13 : 20) * dt)); var p = Acting.Pose.Mix(HorseP, FlatP, low ? 1 : 0); if (!low) p.v[1] -= r.sag; k.a.shake = low ? 0 : Mathf.Clamp01(.85f - r.hp) * .55f + r.sh * .4f; Put_(k, new Vector3(k == h1 ? H1 : H2, 0, -sway * .08f), 0, low ? 0 : sway * 9, p, low ? 5 : 9); if (up.Count > 0 && !over && rps < 0) k.a.Face(r.hp < .45f ? 4 : 6); break; }
                case 2: Put_(k, new Vector3(0, 0, 0), 180, 0, PostP, 5); break;
            }
        }
        if (down_ > 0) down_ += dt; if (over) return; float load = 0, pull = 0; foreach (var k in up) { var r = Of(k); if (r.st != 5) continue; load += r.w; pull += r.tilt * r.w; if (rps < 0) Hurt(r.p.x, .024f * r.w * dt); }
        bool me_ = Of(My).st == 1; if (up.Count > 0) { swayV += ((me_ && rps < 0 ? 3.2f : -6) * sway + .9f * pull - 1.6f * swayV) * dt; sway += swayV * dt; if (me_ && turn >= 3 && rps < 0) { Of(h2).hp -= Mathf.Abs(sway) * .10f * dt; if (Mathf.Abs(sway) > 1) Of(h2).hp = -1; } else if (me_) { sway = Mathf.Clamp(sway, -.3f, .3f); swayV *= Mathf.Exp(-3 * dt); } sway = Mathf.Clamp(sway, -1.05f, 1.05f); }
        if (Of(h1).hp <= 0 || Of(h2).hp <= 0) { down_ = .01f; Sfx.Play(ear, Buseu, 1); cam.Shake(.8f); Rumble(1, .4f); Thud(.09f); puffs.Dust(new Vector2(-1, 0), 1.6f, 26); foreach (var k in up) { var r = Of(k); r.st = 6; r.t = -.10f - .12f * up.IndexOf(k); r.side = up.IndexOf(k) % 2 == 0 ? 1 : -1; r.vx = R(-.3f, .3f); } Shout(h1, "으아악!"); var low = Of(h1).hp <= 0 ? h1 : h2; StartCoroutine(After(.9f, () => Malhae(low, "깔림", true))); End_(0, "무너짐"); }
    }
    void Drop_(Kid k) { var r = Of(k); r.st = 6; r.t = 0; r.side = Mathf.Sign(r.tilt); r.vx = R(-.2f, .2f); up.Remove(k); Shout(k, "으악!"); StartCoroutine(After(.6f, () => Malhae(k, "넘어짐", true))); if (!mineUp) drops++; End_(1, $"{k.name} 떨어짐"); }
    void Fall_(Kid k, Rol r, float dt)
    {
        bool was = r.t < .42f; r.t += dt; float u = Mathf.Clamp01(r.t / .42f), e = u * u; if (u < 1) { r.p.x += r.vx * dt; float y0 = SeatY(r.p.x); var o = new Vector3(r.p.x, Mathf.Lerp(y0, -.30f, e), -r.side * .52f * u); Put_(k, o, 0, Mathf.Lerp(r.tilt * 38, r.side * 72, u), RideP, 7, .455f); }
        else { if (was) { Snd("kung", .6f * Near(k), 1.1f); puffs.Dust(new Vector2(r.p.x, -r.side * .6f), .8f, 10); k.a.Face(k == My || team.Contains(k) && res == 0 ? 2 : 4); r.yaw = -r.side * R(50, 100); } Put_(k, new Vector3(r.p.x, 0, -r.side * .62f), r.yaw, 0, Flop, 6); }
    }
    // 앉은 자리(엉덩이)를 가운데로 기울임. yaw는 도
    void Put_(Kid k, Vector3 p, float yaw, float roll, Acting.Pose pose, float hz, float pivot = .455f) { var t = k.a.transform; var q = stage.rotation * Quaternion.Euler(0, 90 - yaw, 0) * Quaternion.Euler(0, 0, -roll); var c = W(p + Vector3.up * (pivot * k.scale)); float sc = k.scale; t.SetPositionAndRotation(c - q * new Vector3(0, pivot * sc, 0), q); k.m.p = new Vector2(p.x, p.z); k.m.yaw = yaw * Mathf.Deg2Rad; k.m.v = Vector2.zero; k.f.speed = 0; k.f.dash = 0; k.f.crouch = k.f.lean = 0; k.f.look = null; k.f.still = true; k.a.hop = .012f; k.a.Go(pose, hz, .85f); }

    // ── 가위바위보 ──
    IEnumerator Rps_()
    {
        rps = 0; var a = team[0]; var ours = mineUp ? a : post; var other = mineUp ? post : a; string[] cry = { "가위", "바위", "보!" }; pick = 1; if (ours != My) Malhae(My, "시킴", true); else Malhae(other, "낼거", true); hud.Tag("가위바위보"); for (float t = 0; t < .9f; t += Time.deltaTime) { rps += Time.deltaTime; yield return null; }
        while (true)
        {
            Vector2 sum = Vector2.zero; talk.Hint("마우스", "왼쪽 가위, 위 바위, 오른쪽 보"); hisPick = Random.value < .4f ? 1 : Random.Range(0, 3); slip = Random.value < .75f - .35f * hard ? hisPick : Random.value < .3f ? Random.Range(0, 3) : -1; float at = R(.42f, .56f), beat = 0;
            for (int i = 0; i < 3; i++) { Voice.Say(a.mouth, cry[i], a.high, .34f); talk.Tell(a.a.Head, cry[i], a == My, true); for (float t = 0; t < .48f; t += Time.deltaTime) { rps += Time.deltaTime; beat += Time.deltaTime / 1.44f; sum += stroke; if (sum.magnitude > .025f) { pick = Mathf.Abs(sum.x) > Mathf.Abs(sum.y) ? sum.x < 0 ? 0 : 2 : 1; sum *= .3f; hud.Tag("가위바위보", Rps[pick]); } float s = Mathf.Abs(Mathf.Sin(rps * 6.5f)); float e = Time.deltaTime * 8; a.a.reach = W(new Vector3(-.36f, .80f + .10f * s, -.36f)); a.a.reachW = Mathf.MoveTowards(a.a.reachW, 1, e); post.a.reach2 = W(new Vector3(-.09f, .80f + .10f * s, -.36f)); post.a.reachW2 = Mathf.MoveTowards(post.a.reachW2, 1, e); foreach (var k in new[] { a, post }) Shape(k, k == other && slip >= 0 && beat > at && beat < at + .17f ? slip : 1); yield return null; } }
            Shape(ours, pick); Shape(other, hisPick); slip = -1; Snd("ttak", .5f, 1.2f); hud.Tag($"{Rps[pick]} : {Rps[hisPick]}"); int w = pick == hisPick ? 0 : (pick + 2) % 3 == hisPick ? 1 : -1; if (w == 0) { hud.Big("비겼다", .6f, Cream); yield return new WaitForSeconds(.7f); continue; }
            yield return new WaitForSeconds(.35f); Shape(a, -1); Shape(post, -1); StartCoroutine(Let(a, post)); End_(w > 0 == mineUp ? 2 : 3, "가위바위보"); hud.Tag(); yield break;
        }
    }
    void Shape(Kid k, int s) { var m = k.f.GetComponentInChildren<Momjit>(); if (!m) return; int h = k == post ? 1 : 0; m.Want[h] = s < 0 ? Momjit.Auto : s == 1 ? Momjit.Fist : s == 2 ? Momjit.Open : Momjit.Fist; m.Point[h] = s == 0; }
    IEnumerator Let(Kid a, Kid b) { for (float t = 1; t > 0; t -= Time.deltaTime * 4) { a.a.reachW = Mathf.Min(a.a.reachW, t); b.a.reachW2 = Mathf.Min(b.a.reachW2, t); yield return null; } a.a.reachW = b.a.reachW2 = 0; }

    // ── 화면 ──
    bool upside, inRps, tip; void Watch_()
    {
        if (rps < 0) inRps = false; cam.roll = 0; var m = Of(My); bool runner = turn < 3 && Of(team[turn]).st is 3 or 4; hold_ = true; bool now = !mineUp && !over && phase == "말" && runner && m.st == 1; bool cut = now != upside; upside = now;
        if (now) { cam.roll = 180; cam.GetComponentInChildren<Camera>().nearClipPlane = .03f; Glide(new Vector3(H2 - .10f, .30f, 0), new Vector3(-4.6f, .52f, 0), 58, .1f, true); return; }
        if (phase is "달리기" or "공중") { float x = m.p.x; Glide(new Vector3(x - 1.75f, 1.22f + m.p.y * .3f, .46f), new Vector3(Mathf.Min(x + 1.5f, -.3f), .60f, 0), 54, .16f); return; }
        if (rps >= 0 && (!over || res > 1)) { Glide(new Vector3(-.80f, 1.32f, -2.05f), new Vector3(-.44f, .92f, -.1f), 38, .1f, !inRps); inRps = true; return; }
        if (over && res is 0 or 1) { Glide(new Vector3(-2.5f, 1.15f, 2.2f), new Vector3(-.95f, .35f, 0), 48, .5f); return; }
        if (phase == "구경") { float x = turn < 3 ? Of(team[turn]).p.x : -1; Glide(new Vector3(-2.9f + x * .22f, 1.30f, 2.6f), new Vector3(-.9f + x * .22f, .55f, 0), 52, .6f, cut); return; }
        if (!mineUp) { Glide(new Vector3(-3.55f, 1.52f, .55f), new Vector3(-.75f, .72f, 0), 42, .6f, cut); return; }
        Glide(new Vector3(-3.10f, 1.45f, .95f), new Vector3(-.70f, .74f, 0), 42, .7f, cut);
    }

    // ── 두는 손 ──
    float bt, bErr, sawAt; int was_ = -1, saw = -1; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kR = kQ = kE = false; press = false; mv = Vector2.zero; var m = Of(My); if (m == null) return; if (rps >= 0) { if (slip >= 0) { sawAt += Time.deltaTime; saw = Random.value < .02f ? Random.Range(0, 3) : saw < 0 ? slip : saw; } else { sawAt = 0; saw = -1; } if (sawAt > .55f && saw >= 0 && Random.value < skill) { int g = (saw + 1) % 3; mv = g == 0 ? new Vector2(-50, 0) : g == 1 ? new Vector2(0, 50) : new Vector2(50, 0); } return; } int key = turn * 10 + m.st; if (key != was_) { was_ = key; bErr = Bell(); bt = 0; } bt += Time.deltaTime; if (m.st == 3) { float want = up.Count == 0 ? Front_ : Of(up[^1]).p.x - Gap_; float x0 = Mathf.Min(want - Run_ * Air(3, .145f) + .10f, Line + .04f) + bErr * Mathf.Lerp(.26f, .06f, skill); kSpace = m.p.x > x0; }
        else if (m.st == 4) { float want = up.Count == 0 ? Front_ : Of(up[^1]).p.x - Gap_; if (up.Count > 0 && m.vy < 1 && m.p.x > want - .12f && skill > .4f) mv = Vector2.down * (Hwik.Speed(.7f) / .0004f * Time.deltaTime); }
        else if (m.st == 5) { float lag = Mathf.Lerp(.35f, .85f, skill); mv.x = Mathf.Clamp((-m.tilt * 1.1f - m.tv * .42f) * lag / (26 * .0004f) * Time.deltaTime * 14, -45, 45); if (rps < 0 && Mathf.Abs(m.tilt) < .15f && bt > 1.2f && skill > .5f) { kSpace = true; bt = 0; } }
        else if (m.st == 1 && rps < 0) { if (turn < 3) { var q = Of(team[turn]); if (q.st == 4 && q.vy < 0 && q.p.y - SeatY(Mathf.Max(q.p.x, Back_)) < -q.vy * (.10f + bErr * Mathf.Lerp(.14f, .03f, skill)) + .02f) press = true; } else { mv.x = Mathf.Clamp((-sway * 1.0f - swayV * .5f) / (20 * .0004f) * Time.deltaTime * 11 * Mathf.Lerp(.4f, 1, skill), -45, 45); float d = 0; foreach (var k in up) if (Mathf.Abs(Of(k).tilt) > Mathf.Abs(d)) d = Of(k).tilt; if (m.hp > .25f) { foreach (var k in up) if (Of(k).tilt == d && Of(k).tv * d > (skill > .4f ? .05f : -9) && Mathf.Abs(d) > .06f || Mathf.Abs(d) < .06f && shakeT < -.12f) { if (d > 0) kD = true; else kA = true; } } } }
    }
}
