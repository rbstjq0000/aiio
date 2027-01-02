using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 닭싸움. 셋씩 편먹고 하는 대장전. 발이 땅에 닿거나 금 밖으로 나가면 죽고, 대장(나랑 덕배)이 죽으면 그 편이 짐
// 한 발이라 가만있어도 몸이 쏠림. 쏠린 쪽으로 깡충 뛰어야 버팀
// 누르면 들이받기, 꾹 눌렀다 떼면 뛰어올라 찍기, Space는 비키기. 들이받기는 비키기를 잡고, 찍기는 들이받기를 이기고, 비키면 찍은 애가 휘청함
public class Dak : Ddwi
{
    public static float hard = .3f; const float R0 = 3.3f, R1 = 2.35f, R2 = 1.55f, Shrink = 32, Shrink2 = 52, AirT = .24f, Restt = .085f, Full = .52f;
    protected override string[] Hello => new[] { "야, 너 한 발로 얼마나 버티냐? 닭싸움 하자.", "닭싸움 하자. 나 어제 형들도 이겼다." }; protected override string[] Again => new[] { "야, 한 판 더 해. 나 이제 쥐 풀렸다.", "또 해. 이번엔 왼쪽 다리로 할 거다." };
    class F { public int team; public bool dead, cap; public Vector2 tilt, tiltV, dir, from; public float air = -1, airT, high, len, rest, leg = 1, charge = -1, stun, dodge, cool, dcool, nerve, think, side = 1, since = 9, wob; public int kind, saves; public Kid foe; public bool hit, bump; public Plan plan; }      // kind 0 깡충, 1 들이받기, 2 찍기, 3 비키기
    struct Plan { public Vector2 go, aim; public bool tap, hold, dodge; }
    readonly F[] fs = new F[7]; F Of(Kid k) => fs[k.id]; F Me_ => fs[0]; float ring, left_, power_; int won = -1; string why = ""; bool live; int hits, near_, smash; bool holdWas; float heldFor;
    IEnumerable<Kid> Play => kid.Where(k => k.id < 6 && !Of(k).dead); bool Foe(Kid a, Kid b) => Of(a).team != Of(b).team;
    static AudioClip Thump => Sfx.New("닭 무릎", .26f, (t, r) => (Mathf.Sin(6.2832f * (92 * t - 60 * t * t)) * .9f * Mathf.Exp(-t * 19) + ((float)r.NextDouble() - .5f) * (1.1f * Mathf.Exp(-t * 75) + .25f * Mathf.Exp(-t * 18)))); static AudioClip Kkung => Sfx.New("닭 찍기", .4f, (t, r) => (Mathf.Sin(6.2832f * (66 * t - 40 * t * t)) * 1.0f * Mathf.Exp(-t * 11) + ((float)r.NextDouble() - .5f) * (1.2f * Mathf.Exp(-t * 60) + .35f * Mathf.Exp(-t * 11))));

    // 오른쪽 정강이를 앞으로 끌어 올려 두 손으로 잡음. 무릎이 옆 앞으로 튀어나옴
    static Acting.Pose Leg(float hip, float bend, float knee, float up, float open) => new Acting.Pose().Hip(-.030f, hip, -.01f, bend * .4f, -8, 2).Back(bend * .4f, 4, 1, bend * .3f, 6, 1).Head(-bend * .7f, -2).Hand(.055f, .430f + up, .215f + knee, -.105f, .415f + up, .190f + knee).Elbow(1.1f, 1.0f, .1f, .1f).Foot(-.155f, .335f + up, .110f + knee, .055f, 0, .015f).Tip(18, 0, open, -4);
    static readonly Acting.Pose Hold = Leg(-.030f, 12, 0, 0, 70), Low = Leg(-.125f, 26, -.03f, -.03f, 64), Knee = Leg(.0f, -6, .07f, .10f, 58), Smash = Leg(-.02f, 34, .10f, .02f, 60), Totter = new Acting.Pose().Hip(-.035f, -.05f, 0, 4, -8, 6).Back(6, 6, 8, 6, 8, 8).Head(-6, 0, -8).Hand(.36f, .92f, .10f, -.105f, .400f, .190f).Elbow(1.6f, 1, .3f, .1f).Foot(-.15f, .30f, .10f, .055f, 0, .015f).Tip(18, 0, 74, -4);

    protected override Vector3 Behind => new Vector3(2.55f, 1.12f, -.27f); protected override float Fence(Vector2 p) { float o = p.magnitude - ring + .45f; return o > 0 ? 2 + o * 6 : 0; }
    float ringTo; void Ring(float r, bool seoseo = false) { ringTo = r; if (!seoseo) ring = r; var p = new Vector2[41]; for (int i = 0; i <= 40; i++) p[i] = Dir(i / 40f * 6.2832f) * r; Scratch(p); }
    protected override IEnumerator Rounds()
    {
        for (int i = 0; i < 7; i++) { fs[i] = new F(); leg[i] = new Legs(); } score[0] = score[1] = 0; Count(); lookY = lookP = 0; cam.Cut(); Eye(true); hits = near_ = smash = 0; int n = 0; while (score[0] < 2 && score[1] < 2) yield return Bout(++n); bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f);
        yield return Finale(win, win ? "이겼다!" : "졌다", k => k.id < 6 ? Of(k).team == 0 == win : true, null);
    }
    IEnumerator Bout(int n)
    {
        phase = "모임"; talk.Hint(); Fresh_(); foreach (var g in marks_) if (g) Destroy(g); marks_.Clear(); Ring(R0); won = -1; why = ""; live = false; close = 1; hud.Tag($"우리 편 {kid[2].name}, {kid[3].name}"); float mal = 5; bool kkuk = false;
        for (int i = 0; i < 7; i++) { bool a = i == 0 || i == 2 || i == 3; fs[i] = new F { team = a ? 0 : 1, cap = i < 2, side = Random.value < .5f ? 1 : -1, nerve = R(.4f, 1) }; if (i > 0) kid[i].skill = Mathf.Clamp01(Skills[i] * .5f + hard * .8f); }
        Vector2 Spot(Kid k) => k.id == 6 ? new Vector2(.3f, R0 + .7f) : new Vector2(Of(k).team == 0 ? -1.75f : 1.75f, k.id < 2 ? 0 : k.id is 2 or 4 ? -.95f : .95f) + new Vector2(k.id < 2 ? Of(k).team == 0 ? -.55f : .55f : 0, 0);
        yield return Gather(Spot, k => k.id == 6 ? 270 : Of(k).team == 0 ? 0 : 180, 3.4f, 7); Malhae(kid[6], "심판", true); foreach (var k in kid) if (k.id < 6) { k.a.Go(Hold, 2.6f, .6f); k.m.one = true; Snd("sarak", .10f, R(.9f, 1.2f)); }
        phase = "준비"; for (float t = 0; t < 1.3f; t += Time.deltaTime) { Tick_(true); yield return null; } Voice.Say(kid[6].mouth, "시작!", High[6], .4f); talk.Tell(kid[6].a.Head, "시작!", false, true); hud.Big("시작!", .6f, Gold); live = true; left_ = 0; Hints();
        while (won < 0)
        {
            phase = "싸움"; left_ += Time.deltaTime; if (ringTo == R0 && left_ > Shrink - 2.6f) { Ring(R1, true); Malhae(kid[6], "금좁힘", true); } if (ringTo == R1 && left_ > Shrink2 - 2.6f) { Ring(R2, true); Malhae(kid[6], "금좁힘", true); } if (ring > ringTo && left_ > (ringTo == R1 ? Shrink : Shrink2)) ring = Mathf.MoveTowards(ring, ringTo, Time.deltaTime * .5f);
            if (left_ > 6 && !kkuk) { kkuk = true; talk.Hint("W A S D", "중심 잡기", "왼쪽 단추 꾹", "뛰어올라 찍기", "Space", "비키기"); } if (left_ > mal) { mal = left_ + R(5, 8); var q = kid[Random.Range(1, 7)]; Malhae(q, q.id < 6 && Of(q).dead ? "구경" : "싸움"); }
            Tick_(false); int a = Play.Count(k => Of(k).team == 0), b = Play.Count(k => Of(k).team == 1); hud.Tag($"우리 {a} : {b} {Deok.name}네"); if (Me_.dead) won = 1; else if (Of(Deok).dead) won = 0; yield return null;
        }
        live = false; score[won]++; Count(); last = $"{n}판 {(won == 0 ? "이김" : "짐")} {score[0]}:{score[1]} {why} {left_:0}초, 맞힘 {hits}, 찍기 {smash}, 비킴 {near_}, 버팀 {Me_.saves}/{Of(Deok).saves}, 남은 우리 {Play.Count(k => Of(k).team == 0)} 남은 덕배네 {Play.Count(k => Of(k).team == 1)}"; phase = "쉼"; talk.Hint(); hud.Tag(); hud.Big($"{score[0]} 대 {score[1]}", 1.4f, won == 0 ? Gold : Pale); Snd(won == 0 ? "ting" : "aww", .6f); foreach (var k in kid) if (k.id < 6) k.a.Face(Of(k).team == won ? 2 : 4); if (won == 1) { Malhae(Deok, Play.Count(k => Of(k).team == 0) == 2 ? "먼저죽음" : "대장이김", true); StartCoroutine(After(.9f, () => Malhae(My, "죽음", true))); } else Malhae(Deok, "대장짐", true); for (float t = 0; t < 1.7f; t += Time.deltaTime) { Tick_(true); yield return null; }
    }
    void Hints() => talk.Hint("W A S D", "중심 잡기", "왼쪽 단추", "들이받기", "Space", "비키기");
    float callAt = -9; static string Ho(Kid k) => k.name + (k.id is 3 or 4 ? " 언니" : " 오빠");      // 덕순이가 부를 때

    // ── 한 박자 ──
    void Tick_(bool calm)
    {
        float dt = Time.deltaTime; stroke = Pad.Stroke(); Turn_(Behind_ ? .4f : 1); foreach (var k in kid)
        {
            var f = Of(k); var m = k.m; if (k.id == 6 || f.dead) { Off_(k, dt); continue; } Plan p = default; if (!calm) p = k == My ? Mine(dt) : Think(k, dt); f.plan = p; Move(k, p, dt, calm); Look_(k, dt); m.lean = f.tilt * .30f; m.leanV = Vector2.zero; m.one = true; Pose(k, dt); k.f.fold[0] = k.f.fold[1] = 0;
            if (!calm && !f.dead) { if (f.tilt.magnitude > 1 && !Save(k)) Die(k, "발"); else if (m.p.magnitude > ring + .06f && f.air < 0) Die(k, "금"); }
        }
        Crowd(); hold_ = Me_.charge >= 0; close = Mathf.MoveTowards(close, Me_.charge > .12f ? .86f : 1, dt * 1.2f); View(dt, 0); if (My != null && !Me_.dead && !calm) { cam.roll += Mathf.Clamp(-Vector2.Dot(Me_.tilt, Right_) * 7, -7, 7) * Mathf.Min(1, dt * 12); hud.Bar(0, Me_.leg); } else hud.Bar(0, -1);
    }
    // 넘어갈 뻔한 걸 깡충깡충 뛰어서 버팀. 다리 힘을 크게 써서 두세 번이 끝
    bool Save(Kid k)
    {
        var f = Of(k); if (f.leg < .30f) return false; var n = f.tilt.normalized; f.leg -= .30f; f.tilt = n * .60f; f.tiltV = n * .12f; f.charge = -1; f.stun = .10f; f.saves++; Hop_(k, 0, n, .36f); k.a.Kick(4, Vector2.Dot(n, Turn90(k.m.Fore)) * 150); Snd("sabak", .5f * Near(k), .8f); if (k == My) { cam.Shake(.18f); Rumble(.4f, .08f); if (Random.value < .5f) Malhae(My, "버팀"); } else if (Random.value < .4f && (Random.value < .4f || !Malhae(k, "버팀"))) Oechyeo(k, "버팀"); return true;
    }
    // 죽은 애랑 심판. 금 밖으로 나가서 구경
    void Off_(Kid k, float dt) { var f = Of(k); k.m.one = false; f.tilt = Vector2.zero; k.m.lean = Vector2.zero; k.a.hop = 0; if (f.dead && f.since < .8f) { f.since += dt; k.m.v = Vector2.zero; Pose(k, dt); return; } if (f.dead && k.a.want > 0) { k.a.Off(); } var to = k.id == 6 ? new Vector2(.3f, R0 + .7f) : k.m.p.sqrMagnitude < .01f ? Vector2.up * (R0 + .7f) : k.m.p.normalized * (R0 + .75f); k.want = (to - k.m.p).magnitude < .12f ? Vector2.zero : (to - k.m.p).normalized * 2.0f; Drive(k, dt, 9); var c = Play.OrderBy(q => (q.m.p - k.m.p).sqrMagnitude).FirstOrDefault(); Aim(k.m, k.want.sqrMagnitude > .1f ? k.want : -k.m.p, dt, 6); if (c != null) { k.f.lookWide = 180; k.f.lookRange = 14; k.f.look = c.a.Head; } Pose(k, dt); }
    void Look_(Kid k, float dt)
    {
        var f = Of(k); bool wob = f.tilt.magnitude > .52f || f.stun > .15f; f.wob = Mathf.MoveTowards(f.wob, wob ? 1 : 0, dt * 8); var to = f.air >= 0 && f.kind == 2 ? f.air < .5f ? Knee : Smash : f.air >= 0 && f.kind == 1 ? Knee : f.charge > .10f ? Low : f.wob > .5f ? Totter : Hold; if (k.a.Now != to) k.a.Go(to, f.kind > 0 && f.air >= 0 ? 6 : 3.4f, .62f);
        k.a.Face(f.stun > .2f || f.tilt.magnitude > .75f ? 3 : f.charge > .1f || f.kind is 1 or 2 && f.air >= 0 ? 6 : 0); var c = f.foe ?? Play.Where(q => Foe(k, q)).OrderBy(q => Gap(q, k)).FirstOrDefault(); k.f.lookWide = 150; k.f.lookRange = 8; k.f.look = c?.a.Head;
    }
    void Move(Kid k, Plan p, float dt, bool calm)
    {
        var f = Of(k); var m = k.m; f.stun -= dt; f.cool -= dt; f.dcool -= dt; f.dodge -= dt; f.since += dt; f.leg = Mathf.Clamp01(f.leg + dt * (f.air >= 0 ? 0 : f.since > .35f && f.charge < 0 ? .22f : .03f)); if (k == My) Face_(dt, true); else if (p.aim.sqrMagnitude > .01f && f.air < 0) Aim(m, p.aim, dt, 7);
        // 쏠림. 가만두면 점점 더 기움. 다리가 아프면 더 빨리
        float un = Mathf.Lerp(4.4f, 2.0f, f.leg) * (f.charge > 0 ? 1.25f : 1); if (calm) f.tilt *= Mathf.Exp(-6 * dt); else { f.tiltV += (f.tilt * un + Turn90(Dir(Time.time * .7f + k.id * 2.1f)) * Mathf.Lerp(.55f, .16f, f.leg) - f.tiltV * 1.9f) * dt; f.tilt += f.tiltV * dt; }
        if (f.air >= 0)
        {
            f.air += dt / f.airT; float u = Mathf.Clamp01(f.air); k.a.hop = f.high * 4 * u * (1 - u); m.v = f.dir * (f.len / f.airT); m.p += m.v * dt; if (f.kind is 1 or 2 && !f.hit && u > (f.kind == 2 ? .45f : .2f)) Strike(k); if (f.air < 1) return; f.air = -1; k.a.hop = 0; f.rest = f.kind == 2 ? .26f : f.kind == 1 ? .17f : f.kind == 3 ? .12f : Restt; f.since = 0; k.a.Kick(1, f.kind == 2 ? -1.5f : -.5f); Snd("sabak", (f.kind == 2 ? .6f : .28f) * Near(k), f.kind == 2 ? .75f : R(.9f, 1.15f)); if (f.kind == 2) puffs.Dust(m.p, .7f, 8); else if (Random.value < .3f) puffs.Dust(m.p, .3f, 2);
            // 디디면서 몸을 받침. 쏠린 쪽으로 뛰었으면 그만큼 바로 섬
            float a = Vector2.Dot(f.dir, f.tilt), t = f.tilt.magnitude; if (f.kind is 0 or 3) { if (a > 0) { f.tilt -= f.dir * Mathf.Min(a, .34f + f.len * .30f); f.tiltV *= .35f; } else { f.tilt -= f.dir * f.len * .10f; f.tiltV *= .7f; } } else if (!f.hit) { f.tiltV += f.dir * (f.kind == 2 ? .95f : .32f); f.stun = Mathf.Max(f.stun, f.kind == 2 ? .42f : .16f); }
            m.v = Vector2.zero; return;
        }
        m.v = Vector2.MoveTowards(m.v, Vector2.zero, 9 * dt); m.p += m.v * dt; f.rest -= dt; if (f.stun > 0 || calm) { f.charge = -1; if (f.stun > 0 && f.rest <= 0 && f.tilt.magnitude > .4f) Hop_(k, 0, f.tilt.normalized, .26f); return; }
        if (p.dodge && f.dcool <= 0 && f.rest <= .06f) { var d = p.go.sqrMagnitude > .05f ? p.go.normalized : -m.Fore; f.charge = -1; f.dodge = .29f; f.dcool = .85f; f.leg = Mathf.Max(0, f.leg - .09f); Hop_(k, 3, d, .78f); Snd("hwak", .30f * Near(k), 1.4f); return; }
        if (p.hold && f.cool <= 0) { f.charge = Mathf.Max(0, f.charge) + dt; if (k == My) { cam.Near(.10f * Mathf.Clamp01(f.charge / Full)); if (f.charge > Full && f.charge - dt <= Full) { Snd("press", .5f, 1.5f); Rumble(.4f, .05f); } } f.leg = Mathf.Max(0, f.leg - dt * .10f); }
        else if (f.charge >= 0 || p.tap)
        {
            float c = Mathf.Clamp01(f.charge / Full); bool big = f.charge > .16f; f.charge = -1; if (k == My) cam.Near(0); if (f.cool > 0) return; f.cool = big ? .75f : .46f; f.hit = false; power_ = 0; var d = p.aim.sqrMagnitude > .01f ? p.aim.normalized : m.Fore; float want = f.foe != null ? Mathf.Clamp(Gap(k, f.foe) - .30f, .20f, big ? 1.25f : .72f) : big ? .95f : .55f; f.leg = Mathf.Max(0, f.leg - (big ? .13f : .06f)); f.from = new Vector2(c, 0); Hop_(k, big ? 2 : 1, d, want); Snd("hwak", .5f * Near(k), big ? .8f : 1.1f); if (big) Voice.Say(k.mouth, "으랏차!", k.high, .22f * Near(k)); return;
        }
        if (f.rest <= 0 && p.go.sqrMagnitude > .06f && f.charge < 0) { f.leg = Mathf.Max(0, f.leg - .013f); Hop_(k, 0, p.go.normalized, Mathf.Lerp(.24f, .40f, f.leg) * Mathf.Min(1, p.go.magnitude)); } else if (f.rest <= 0 && f.tilt.magnitude > .82f && f.charge < 0) Hop_(k, 0, f.tilt.normalized, .16f);
    }
    void Hop_(Kid k, int kind, Vector2 d, float len) { var f = Of(k); f.kind = kind; f.dir = d; f.len = len; f.air = 0; f.airT = kind == 2 ? .36f : kind == 1 ? .20f : kind == 3 ? .23f : AirT; f.high = kind == 2 ? .30f : kind == 1 ? .09f : kind == 3 ? .10f : .075f; k.a.Kick(1, -.3f); }

    // ── 부딪치기 ──
    void Strike(Kid a)
    {
        var fa = Of(a); float c = fa.from.x, reach = fa.kind == 2 ? .66f : .60f; Kid b = null; float best = 9; foreach (var q in Play) { if (!Foe(a, q)) continue; var d = q.m.p - a.m.p; float g = d.magnitude; if (g < reach + (Of(q).dodge > 0 ? .28f : 0) && Vector2.Dot(d / Mathf.Max(.01f, g), fa.dir) > .45f && g < best) { best = g; b = q; } } if (b == null) return; var fb = Of(b); fa.hit = true; var dir = ((b.m.p - a.m.p).normalized + fa.dir).normalized;
        if (fb.dodge > 0 && fa.kind == 2) { fa.hit = false; fa.kind = 2; fa.tiltV += fa.dir * .5f; fa.stun = .55f; Snd("hwak", .5f * Near(a), .7f); if (Random.value < .6f) Malhae(a, "헛찍음"); if (b == My) { near_++; Thud(.05f); fb.leg = Mathf.Min(1, fb.leg + .15f); fb.cool = 0; } fa.hit = true; return; }
        if (fb.dodge > 0) fb.dodge = 0;      // 들이받기는 짧아서 비키는 것도 따라잡음
        bool clash = fb.air >= 0 && fb.kind is 1 or 2 && !fb.hit && Vector2.Dot(fb.dir, dir) < -.3f; float pa = fa.kind == 2 ? .62f + .55f * c : .40f, pb = fb.kind == 2 ? .62f + .55f * fb.from.x : .40f; pa *= Mathf.Lerp(.75f, 1.08f, fa.leg) * (Vector2.Dot(b.m.Fore, dir) > .35f ? 1.35f : 1) * (fb.charge > .1f ? 1.25f : 1) * (fb.stun > .1f ? 1.45f : 1);
        if (clash) { fb.hit = true; float win = pa - pb; fa.air = Mathf.Max(fa.air, .9f); fb.air = Mathf.Max(fb.air, .9f); Push(a, -dir, Mathf.Max(.14f, .22f - win * .8f), b); Push(b, dir, Mathf.Max(.14f, .22f + win * .8f), a); Sfx.Play(ear, Kkung, .7f * Mathf.Max(Near(a), Near(b)), 1.2f); puffs.Spark(new Vector3((a.m.p.x + b.m.p.x) / 2, .62f, (a.m.p.y + b.m.p.y) / 2), Vector3.up, 8); if (a == My || b == My) { Thud(.07f); cam.Shake(.3f); } return; }
        Push(b, dir, pa, a); fa.tiltV += -fa.dir * .15f; fa.tilt *= .8f; Sfx.Play(ear, fa.kind == 2 ? Kkung : Thump, (fa.kind == 2 ? .9f : .7f) * Mathf.Max(Near(a), Near(b)), R(.92f, 1.08f)); puffs.Dust(b.m.p, fa.kind == 2 ? 1 : .5f, fa.kind == 2 ? 10 : 5); a.a.Kick(3, -90); if (a == My || b == My) { Thud(fa.kind == 2 ? .10f : .05f); cam.Shake(fa.kind == 2 ? .45f : .22f); cam.Punch(fa.kind == 2 ? .7f : .3f); Rumble(fa.kind == 2 ? .9f : .5f, .1f); } if (a == My) { hits++; if (fa.kind == 2) smash++; }
        if (b == My) { if (Random.value < .2f) Malhae(My, "부딪힘"); } else if (Random.value < .3f && (Random.value < .5f || !Malhae(b, "부딪힘"))) Oechyeo(b, "부딪힘"); fa.air = Mathf.Max(fa.air, .86f);
    }
    void Push(Kid b, Vector2 dir, float p, Kid by) { var f = Of(b); p *= f.cap ? .54f : .68f; f.charge = -1; f.tiltV += dir * p * 2.1f;      // 대장은 더 버팀. 안 그러면 몇 초 만에 끝남
        f.tilt += dir * p * .30f; b.m.v = dir * p * 3.4f; f.stun = Mathf.Max(f.stun, .10f + p * .22f); f.nerve = R(.3f, .9f); if (f.air >= 0 && f.kind == 0) f.air = Mathf.Max(f.air, .8f); b.a.Kick(4, Vector2.Dot(dir, Turn90(b.m.Fore)) * 220); b.a.Kick(3, Vector2.Dot(dir, b.m.Fore) * 160); }
    void Crowd() { var l = Play.ToList(); for (int i = 0; i < l.Count; i++) for (int j = i + 1; j < l.Count; j++) { var d = l[j].m.p - l[i].m.p; float q = d.magnitude, o = .46f - q; if (o <= 0 || q < 1e-4f) continue; d /= q; l[i].m.p -= d * o * .5f; l[j].m.p += d * o * .5f; } }
    void Die(Kid k, string by)
    {
        var f = Of(k); f.dead = true; f.since = 0; f.air = -1; f.charge = -1; k.a.hop = 0; if (f.cap) why = by; Snd("kung", .5f * Near(k), 1.1f); puffs.Dust(k.m.p, .8f, 8); k.a.Go(new Acting.Pose().Hip(.02f, -.10f, .02f, 22).Back(16, 0, 0, 12, 0, 0).Head(-10).Hand(.34f, .70f, .20f, -.34f, .74f, .16f).Elbow(1.5f, 1.5f).Foot(.06f, 0, .20f, -.05f, 0, -.14f).Tip(0, 24, 10, -10), 5, .6f); k.a.Face(3); if (k == My) { hud.Bar(0, -1); cam.Shake(.4f); Thud(.12f); } else if (!f.cap) { if (Time.time > callAt + .9f) { callAt = Time.time; Malhae(kid[6], by == "금" ? "금나감" : "발닿음", true, Ho(k)); } if (Random.value < .7f) StartCoroutine(After(1.4f, () => { if (live) Malhae(k, "죽음", true); })); } if (won < 0 && live) foreach (var q in Play) if (Of(q).foe == k) Of(q).foe = null;
    }

    // ── 내 손 ──
    Plan Mine(float dt)
    {
        var p = new Plan { go = Keys(1) }; bool on = MouseOn; var aim = Ahead; Kid b = null; float s = .45f; foreach (var q in Play) if (Foe(My, q) && Gap(My, q) < 2.1f) { float a = Vector2.Dot((q.m.p - My.m.p).normalized, aim) - Gap(My, q) * .08f; if (a > s) { s = a; b = q; } } Me_.foe = b; p.aim = b != null ? (aim * .25f + (b.m.p - My.m.p).normalized).normalized : aim; heldFor = on ? heldFor + dt : heldFor; p.hold = on && heldFor > .13f; p.tap = !on && holdWas && heldFor <= .13f; if (!on) heldFor = 0; holdWas = on; p.dodge = Down(Key.Space); return p;
    }
    // ── 애들 머리 ── 시험할 때는 내 손도 이걸 씀
    Plan Think(Kid k, float dt)
    {
        var f = Of(k); float sk = k.skill; var p = new Plan(); f.think -= dt; f.nerve -= dt; var boss = f.team == 0 ? My : Deok; if (f.foe == null || Of(f.foe).dead || f.think < 0) { f.think = R(.8f, 1.6f); float bs = 99; foreach (var q in Play) { if (!Foe(k, q)) continue; float s = Gap(k, q) - (Of(q).cap ? .1f + sk * .5f : 0) - (Of(q).foe == boss && boss != k && Gap(q, boss) < 1.4f ? 1.1f : 0) - Of(q).tilt.magnitude + (f.cap ? Gap(k, q) * .4f : 0); if (s < bs) { bs = s; f.foe = q; } } if (Random.value < .35f) f.side = -f.side; } if (f.foe == null) return p;
        var e = Of(f.foe); var to = f.foe.m.p - k.m.p; float d = to.magnitude; to /= Mathf.Max(.01f, d); p.aim = to; float t = f.tilt.magnitude; if (t > Mathf.Lerp(.50f, .24f, sk) && f.nerve < 0) { p.go = f.tilt / t; f.nerve = Mathf.Lerp(.16f, .03f, sk); return p; }
        bool his = e.foe == k || Vector2.Dot(f.foe.m.Fore, -to) > .7f; if (his && f.dcool <= 0 && d < 1.5f && (e.charge > .20f || e.air >= 0 && e.kind == 2 && e.air < .5f) && Random.value < dt * Mathf.Lerp(1.2f, 9, sk)) { var side = Turn90(to) * f.side; p.go = (side + -to * .4f).normalized; if ((k.m.p + p.go * .8f).magnitude > ring - .2f) p.go = (-side - k.m.p * .4f).normalized; p.dodge = true; return p; }
        float edge = k.m.p.magnitude / ringTo; if (f.charge >= 0) { float need = Mathf.Lerp(.25f, .50f, f.side > 0 ? .9f : .4f); p.hold = f.charge < need && !(d > 1.7f && f.charge > .2f); return p; }
        if (f.leg < .22f && d > 1.0f && edge < .8f) { if (d < 1.4f) p.go = (-to + -k.m.p.normalized * .5f).normalized * .8f; return p; }
        if (f.cool <= 0 && d < 1.45f) { bool open = e.stun > .15f || Vector2.Dot(f.foe.m.Fore, to) > .3f || e.tilt.magnitude > .5f; float go = open ? 7 : Mathf.Lerp(.9f, 2.2f, sk) * (.6f + f.leg); if (Random.value < dt * go) { if (d > .85f || open && Random.value < .7f || Random.value < .35f) p.hold = true; else p.tap = true; return p; } }
        var way = d > 1.15f ? to * Mathf.Clamp01((d - .7f) * 1.4f) + Turn90(to) * f.side * .4f : d < .72f ? -to * .8f + Turn90(to) * f.side * .5f : Turn90(to) * f.side * .7f; if (edge > .72f) way += -k.m.p.normalized * (edge - .72f) * 5; p.go = Vector2.ClampMagnitude(way, 1); if (f.since < Mathf.Lerp(.42f, .16f, sk) && d < 2) p.go = Vector2.zero; return p;
    }

    float botHold; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = false; if (phase != "싸움" || Me_ == null || Me_.dead) { press = false; return; } float sk = My.skill; My.skill = skill; var p = Think(My, Time.deltaTime); My.skill = sk; if (p.go.sqrMagnitude > .05f) Press(p.go.normalized); if (p.aim.sqrMagnitude > .01f) mv = LookTo(p.aim); kSpace = p.dodge; if (p.tap) botHold = Time.time + .05f; else if (p.hold) botHold = Mathf.Max(botHold, Time.time + (Me_.charge < 0 ? .20f : .02f)); press = Time.time < botHold;
    }
    protected override void Wipe() { live = false; hud.Bar(0, -1); foreach (var k in kid) k.m.one = false; base.Wipe(); }
}
