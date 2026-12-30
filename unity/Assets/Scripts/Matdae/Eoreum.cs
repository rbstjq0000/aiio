using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 얼음땡. 술래 하나에 여섯. 닿으면 술래가 바뀌고, 끝날 때 술래인 애가 짐. 다 얼어 있으면 술래가 이김
// 얼음은 언제든 할 수 있지만 남이 땡 해 줘야 풀림. 술래가 코앞일 때 하면 술래가 헛손질하고 숨도 돌아옴
// 얼어 있을 때 살금살금 움직일 수 있음. 술래가 보고 있으면 들킴. 술래는 수상한 애를 손가락으로 가리켜서 잡음(아니면 망신)
public class Eoreum : Ddwi
{
    public static float hard = .3f; public static bool first; const float Limit = 60, Touch = .50f, GrabT = .24f, GrabV = 5.2f;
    protected override string[] Hello => new[] { "야, 오늘 일곱 명이나 모였다. 얼음땡 하자.", "야, 니가 술래 먼저 하면 하드 한 입 준다." }; protected override string[] Again => new[] { "야, 또 해. 나 이제 신발 끈 묶었다.", "얼음땡 또 할래? 덕순이가 자꾸 하재." };
    class Role { public bool it, ice; public float stun, safe, since, creep, seen, react = -1, grab = -1, cool, tick, moved = 9, call, banT, wIce, wGrab, wAcc; public Kid prey, ban, save, guard; public Vector2 way; public int side = 1; }
    readonly Role[] ro = new Role[7]; Role Me_ => ro[0]; Kid it; float left_; bool dry; string why = ""; Kid lastIce; int saves, close_, tags, swaps;
    Role Of(Kid k) => ro[k.id]; bool Free_(Kid k) => k != it && !Of(k).ice; string Nm(Kid k) => k == My ? "나" : k.name;
    internal static AudioClip Kling => Sfx.New("eoreum", .32f, (t, r) => { float x = 0; for (int i = 0; i < 4; i++) x += Mathf.Sin(6.2832f * (2100 + 640 * i + 37 * i * i) * t) * Mathf.Exp(-t * (13 + 5 * i)) / (1 + i * .6f); return x * .28f + ((float)r.NextDouble() - .5f) * .7f * Mathf.Exp(-t * 90); });
    internal static AudioClip Ttaeng => Sfx.New("ttaeng", .22f, (t, r) => (Mathf.Sin(6.2832f * (820 * t + 900 * t * t)) * .45f + Mathf.Sin(6.2832f * 1640 * t) * .18f) * Mathf.Exp(-t * 17) + ((float)r.NextDouble() - .5f) * .5f * Mathf.Exp(-t * 120));

    // 노는 자리. 모래에 금을 긋고 그 안에서만 함. 나가면 술래
    Vector2 lo, hi; bool Out(Vector2 p, float g = 0) => p.x < lo.x - g || p.x > hi.x + g || p.y < lo.y - g || p.y > hi.y + g;
    protected override float Fence(Vector2 p) { float o = Mathf.Max(Mathf.Max(lo.x + .25f - p.x, p.x - hi.x + .25f), Mathf.Max(lo.y + .25f - p.y, p.y - hi.y + .25f)); return o > 0 ? 2.5f + o * 4 : o > -.8f ? (o + .8f) * .6f : 0; }
    protected override Vector2 Yard => Vector2.zero;
    protected override IEnumerator Rounds()
    {
        { var a = L(Ch.V(-10.9f, -6.3f, 0)); var b = L(Ch.V(1.1f, 3.0f, 0)); lo = new Vector2(Mathf.Min(a.x, b.x), Mathf.Min(a.z, b.z)); hi = new Vector2(Mathf.Max(a.x, b.x), Mathf.Max(a.z, b.z)); if (marks_.Count == 0) Scratch(lo, new Vector2(hi.x, lo.y), hi, new Vector2(lo.x, hi.y), lo); }
        for (int i = 0; i < 7; i++) { ro[i] = new Role(); leg[i] = new Legs(); } score[0] = score[1] = 0; Count(); lookY = lookP = 0; cam.Cut(); Eye(true); int n = 0; Kid next = first ? My : null; saves = close_ = tags = 0;
        while (score[0] < 2 && score[1] < 2) { n++; yield return Bout(n, next); next = it; } bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f);
        yield return Finale(win, win ? "이겼다!" : "졌다", k => k == My == win || k != My && k != Deok, null);
    }
    IEnumerator Bout(int n, Kid who)
    {
        phase = "모임"; talk.Hint(); Fresh_(); for (int i = 0; i < 7; i++) ro[i] = new Role { side = Random.value < .5f ? 1 : -1, call = R(1, 3) }; it = null; close = 1; hud.Tag(); foreach (var k in kid) if (k != My) k.skill = Mathf.Clamp01(Skills[k.id] + (hard - .3f) * .6f);
        yield return Gather(k => Dir(k.id / 7f * 6.2832f) * .78f, k => k.id / 7f * 360 + 180, 3.6f, 6);
        if (who == null) { Tell(Deok, "안 내면 술래, 가위바위보!"); Voice.Say(My.mouth, "가위바위보!", 1.1f, .3f); foreach (var k in kid) StartCoroutine(Pat(k, () => W(F3(k.m.p * .45f) + Vector3.up * .84f), 1.0f)); for (float t = 0; t < 1.3f; t += Time.deltaTime) { Still_(); yield return null; } who = kid[Random.Range(0, 7)]; if (who == My && Random.value < .5f) who = kid[Random.Range(1, 7)]; }
        it = who; Of(it).it = true; hud.Big(it == My ? "내가 술래!" : $"{Malssi.I(it.name)} 술래!", 1.1f, it == My ? Pale : Gold); if (it != My) Malhae(it, n == 1 ? "첫술래" : "또술래", true); phase = "세기"; Hints(); left_ = Limit; if (it != My) { it.a.Go(Hide_, 4, .7f); it.a.Face(1); }
        string[] num = { "하나", "둘", "셋", "넷", "다섯!" }; for (int i = 0; i < 5; i++) { Voice.Say(it.mouth, num[i], it.high, .32f * Mathf.Max(.4f, Near(it))); for (float t = 0; t < .50f; t += Time.deltaTime) { Tick_(true); if (it == My) Cover_(); yield return null; } } it.a.Off(); it.a.Face(0); close = 1; Malhae(it, "간다", true); int won = -1; swaps = 0;
        while (won < 0)
        {
            phase = it == My ? "술래" : Me_.ice ? "얼음" : "도망"; left_ -= Time.deltaTime; Tick_(false); int ice = kid.Count(k => Of(k).ice); hud.Tag(it != My ? $"{it.name} 술래" : ice > 0 ? $"얼음 {ice}명" : "내가 술래", $"{Mathf.CeilToInt(Mathf.Max(0, left_))}초");
            if (ice == 6) { won = it == My ? 0 : 1; why = "다 얼음"; } else if (left_ <= 0) { won = it == My ? 1 : 0; why = "시간 끝"; } yield return null;
        }
        bool all = why == "다 얼음"; score[won]++; Count(); last = $"{n}판 {(won == 0 ? "이김" : "짐")} {score[0]}:{score[1]} {why}, 술래 {Nm(it)}, 바뀜 {swaps}, 내 땡 {saves}, 아슬 {close_}, 내가 잡음 {tags}"; phase = "쉼"; talk.Hint(); hud.Big($"{score[0]} 대 {score[1]}", 1.5f, won == 0 ? Gold : Pale); Snd(won == 0 ? "ting" : "aww", .6f);
        foreach (var k in kid) k.a.Face(k == it == all ? 2 : 4); Malhae(it, all ? "다얼림" : "시간끝", true); for (float t = 0; t < 1.7f; t += Time.deltaTime) { Tick_(true, true); yield return null; } if (all) it = lastIce ?? it;
    }
    void Still_() { float dt = Time.deltaTime; stroke = Pad.Stroke(); Turn_(); foreach (var k in kid) { k.m.v = Vector2.zero; Pose(k, dt); } View(dt); }
    void Hints() { if (it == My) { if (kid.Any(k => Of(k).ice)) talk.Hint("왼쪽 단추", "잡기", "Space", "빨리 뛰기", "R", "움직였어!"); else talk.Hint("W A S D", "움직이기", "왼쪽 단추", "잡기", "Space", "빨리 뛰기"); } else if (Me_.ice) talk.Hint("W A S D", "살금살금 가기"); else talk.Hint("W A S D", "움직이기", "왼쪽 단추", "얼음!", "Space", "빨리 뛰기"); }
    void Cover_() { close = .6f; if (My.a.want < 1) { My.a.Go(Hide_, 4, .7f); My.a.Face(1); } }

    // ── 얼음이랑 땡 ──
    void Ice(Kid k)
    {
        var r = Of(k); if (dry) { r.wIce = 1; return; } if (r.it || r.ice || r.stun > 0 || r.safe > .5f || k.Busy) return; r.ice = true; r.since = 0; r.seen = r.creep = 0; r.moved = 9; r.react = -1; lastIce = k; k.a.Face(2); k.m.v = Vector2.zero; Sfx.Play(ear, Kling, .55f * Near(k), R(.95f, 1.08f)); puffs.Spark(new Vector3(k.m.p.x, .8f, k.m.p.y), Vector3.up, 9); Voice.Say(k.mouth, "얼음!", k.high, .34f * Mathf.Max(.35f, Near(k))); talk.Tell(k.a.Head, "얼음!", k == My, true);
        float d = Gap(k, it); if (d < 1.15f && Of(it).stun <= 0 && phase != "세기") { leg[k.id].wind = 1; var q = Of(it); q.stun = .55f; q.grab = -1; q.cool = .9f; it.m.v *= .4f; it.a.Kick(1, .8f); if (k == My) { close_++; cam.Punch(.5f); Rumble(.5f, .08f); Thud(.05f); } if (it != My && Random.value < .6f) { if (k == My) Malhae(it, "얼음늦음", true); else Oechyeo(it, "얼음늦음"); } }
        if (k == My) { Hints(); if (Random.value < .4f && d > 3.5f) StartCoroutine(After(.7f, () => { var q = Random.value < .4f ? it : kid.Where(f => f != My && Free_(f)).OrderBy(f => Gap(f, My)).FirstOrDefault(); if (q != null && q != My) Malhae(q, q == it ? "먼데얼음" : "벌써얼음", true); })); } else if (it == My) Hints();
    }
    void Thaw(Kid k, Kid by)
    {
        var r = Of(k); r.ice = false; r.safe = 1.1f; r.creep = 0; leg[k.id].wind = Mathf.Min(1, leg[k.id].wind + .5f); k.f.still = false; k.a.Face(0); Sfx.Play(ear, Ttaeng, .5f * Near(k)); Voice.Say(by.mouth, "땡!", by.high, .34f * Mathf.Max(.35f, Near(by))); talk.Tell(by.a.Head, "땡!", by == My, true); puffs.Dust(k.m.p, .5f, 6); StartCoroutine(Pat(by, () => Chest(k), .30f)); if (by == My) { saves++; leg[0].wind = Mathf.Min(1, leg[0].wind + .2f); Rumble(.3f, .06f); if (Random.value < .5f) StartCoroutine(After(.5f, () => Malhae(k, "풀림", true))); } if (k == My) { Hints(); hud.Big("땡!", .5f, Gold); } else if (it == My) Hints(); Of(by).save = null;
    }
    void Caught(Kid t, bool pointed = false)
    {
        var old = it; swaps++; Of(old).it = false; Of(old).safe = 1.8f; Of(old).grab = -1; Of(old).stun = 0; old.a.Face(1); var r = Of(t); r.it = true; r.ice = false; r.stun = 1.7f; r.ban = old; r.banT = 4; r.react = -1; r.grab = -1; r.prey = r.guard = null; it = t; t.f.still = false; t.a.Face(3); t.m.v *= .3f; if (left_ < 5) left_ = 5; Snd("ttak", .6f * Near(t), 1.1f); puffs.Dust(t.m.p, .8f, 9); if (!pointed) StartCoroutine(Pat(old, () => Chest(t), .3f)); if (old == My) tags++;
        hud.Big(t == My ? "내가 술래!" : $"{Malssi.I(t.name)} 술래!", .9f, t == My ? Pale : Gold); if (t == My || old == My) { cam.Shake(.35f); Rumble(.8f, .12f); Thud(.07f); } if (!pointed) { bool by = old == My || t == My || Random.value < .5f; if (by) Malhae(old, "잡음", old == My || t == My); if (t != My && (!by || old == My)) StartCoroutine(After(.8f, () => { if (it == t) Malhae(t, "술래됨", old == My); })); } Hints();
    }
    // 가리키기. 조금 전에 움직인 애면 잡은 거고, 아니면 망신
    void Accuse(Kid by, Kid t)
    {
        if (dry) { Of(by).wAcc = 1; return; } StartCoroutine(Pat(by, () => by.a.Head.position + (Chest(t) - by.a.Head.position).normalized * .34f - Vector3.up * .12f, .8f)); float late = by == My || t == My ? 0 : .9f; if (Of(t).moved < .75f) { Malhae(by, "움직임", true); StartCoroutine(After(.55f, () => { if (it == by && Of(t).ice) { StartCoroutine(After(late, () => Malhae(t, "들킴", true))); Caught(t, true); } })); } else { Malhae(by, "움직임", true); Of(by).stun = 1.0f; StartCoroutine(After(.6f + late, () => Malhae(t, "안움직임", true))); }
    }
    void Grab(Kid k, Vector2 d) { var r = Of(k); if (dry) { r.wGrab = 1; r.way = d; return; } if (r.cool > 0 || r.stun > 0 || r.grab >= 0 || k.Busy) return; r.grab = 0; r.way = d.normalized; r.cool = k == My ? .95f : Mathf.Lerp(1.7f, 1.05f, hard); Snd("hwak", .45f * Near(k), 1.05f); StartCoroutine(Pat(k, () => W(F3(k.m.p + r.way * .46f) + Vector3.up * .82f), .42f)); if (k == My) Rumble(.25f, .06f); }

    // ── 한 박자 ──
    void Tick_(bool calm, bool rest = false)
    {
        float dt = Time.deltaTime; stroke = Pad.Stroke(); foreach (var k in kid)
        {
            var m = k.m; var r = Of(k); k.want = Vector2.zero; r.stun -= dt; r.safe -= dt; r.cool -= dt; r.banT -= dt; r.since += dt; r.moved += dt; r.call -= dt; r.creep = 0; float push = r.it ? 11.5f : 14;
            if (k == My) Turn_(Behind_ ? .4f : 1); if (rest || r.it && calm) { } else if (k == My) Mine(calm, dt); else if (r.it) Hunt(k, dt); else Flee(k, dt, calm);
            if (r.ice) { bool go = r.creep > 0; if (go) { r.moved = 0; m.v = Vector2.MoveTowards(m.v, r.way * .60f, 4 * dt); if (Random.value < dt * 2) Snd("sabak", .10f * Near(k), 1.3f); } else m.v = Vector2.MoveTowards(m.v, Vector2.zero, 9 * dt); m.p += m.v * dt; m.lean = m.leanV = Vector2.zero; Block(m); k.f.look = go ? it.a.Head : k.f.look; Pose(k, dt, m.Speed < .05f); k.f.crouch = Mathf.MoveTowards(k.f.crouch, go ? .16f : 0, dt * 2); continue; }
            if (r.stun > 0) k.want *= .10f; if (r.grab >= 0) { r.grab += dt; m.v = r.way * GrabV * (1 - .5f * r.grab / GrabT); m.p += m.v * dt; Block(m); Aim(m, r.way, dt, 20); if (r.grab > GrabT) { r.grab = -1; if (r.stun <= 0) { r.stun = .34f; m.v *= .5f; } } } else { Drive(k, dt, push); if (k.Busy) { } else if (k == My) Face_(dt); else Aim(m, k.want, dt, 11); }
            float lean = r.grab >= 0 ? 24 : 0; k.f.lean = Mathf.Lerp(k.f.lean, lean, 1 - Mathf.Exp(-(lean > 0 ? 20 : 8) * dt)); if (!k.Busy) k.f.crouch = Mathf.MoveTowards(k.f.crouch, 0, dt * 2.4f); if (k != it) Peer(k, it, dt); else if (k != My) Peer(k, r.prey, dt, true); Pose(k, dt);
        }
        Bump(); if (!calm) { foreach (var k in kid) if (k != it && Out(k.m.p, .12f)) { if (k == My) { Malhae(it, "금나감", true); Caught(k, true); break; } k.m.p = new Vector2(Mathf.Clamp(k.m.p.x, lo.x, hi.x), Mathf.Clamp(k.m.p.y, lo.y, hi.y)); } Touches(); } View(dt);
    }
    void Touches()
    {
        var q = Of(it); if (q.stun <= 0 && !it.Busy) foreach (var t in kid) { var r = Of(t); if (t == it || r.ice || r.safe > 0 || q.ban == t && q.banT > 0 || Gap(it, t) > Touch + (q.grab >= 0 ? .16f : 0)) continue; Caught(t); return; }
        foreach (var f in kid) { if (!Of(f).ice || Of(f).since < .4f) continue; foreach (var b in kid) if (b != f && Free_(b) && Of(b).stun <= 0 && Gap(b, f) < .62f) { Thaw(f, b); break; } }
    }
    void Mine(bool calm, float dt)
    {
        var r = Me_; var w = leg[0]; if (r.ice) { var mv = Keys(1); if (mv.sqrMagnitude > .1f) { r.creep = 1; r.way = mv.normalized; } return; }
        bool dash = On(Key.Space) && w.wind > .02f && Pad.Move.sqrMagnitude > .1f; My.want = Keys(dash ? r.it ? 4.45f : 4.25f : r.it ? 3.40f : 3.25f); Breath(My, dash && My.m.Speed > 2, dt); if (r.stun > 0) return; var go = My.want.sqrMagnitude > .1f ? My.want.normalized : Front; if (Down(Key.Space)) Leap_(My, go);
        if (MouseHit) { if (r.it) { var d = third && My.want.sqrMagnitude > .1f ? go : Ahead; var near = kid.Where(k => Free_(k) && Gap(k, My) < 1.9f && Vector2.Dot((k.m.p - My.m.p).normalized, d) > .6f).OrderBy(k => Gap(k, My)).FirstOrDefault(); if (near != null) d = (d * .5f + (near.m.p + near.m.v * .10f - My.m.p).normalized).normalized; Grab(My, d); } else Ice(My); }
        if (r.it && Down(Key.R)) { var t = kid.Where(k => Of(k).ice && Vector2.Dot((k.m.p - My.m.p).normalized, Ahead) > .93f).OrderByDescending(k => Vector2.Dot((k.m.p - My.m.p).normalized, Ahead)).FirstOrDefault(); if (t != null) Accuse(My, t); }
    }

    // ── 애들 머리 ── 술래: 가까운 애를 쫓다가, 얼음이 여럿이면 옆에서 지키다가 구하러 온 애를 노림
    bool Sees(Kid a, Kid b) { var d = b.m.p - a.m.p; float q = d.magnitude; return q < 9 && Vector2.Dot(d / Mathf.Max(.01f, q), a.m.Fore) > .45f && See(a.m.p, b.m.p); }
    void Hunt(Kid k, float dt)
    {
        var r = Of(k); var w = leg[k.id]; float sk = k == My ? My.skill : Mathf.Clamp01(hard * .7f + k.skill * .4f); if (r.stun > 0) return; r.tick -= dt; if (r.tick <= 0)
        {
            r.tick = R(.22f, .40f); float b = 99; Kid best = null; foreach (var t in kid) { var q = Of(t); if (t == k || q.ice) continue; float d = Gap(k, t) + (t == r.prey ? -1.1f : 0) + (q.safe > .2f ? 2.5f : 0) + (r.ban == t && r.banT > 0 ? 30 : 0) - (t == My ? .5f + hard : 0) + (t.id == 6 ? 1.6f : 0); if (d < b) { b = d; best = t; } } r.prey = best;
            var ices = kid.Where(t => Of(t).ice).ToList(); if (r.guard != null && (!Of(r.guard).ice || Random.value < .10f)) r.guard = null; if (r.guard == null && ices.Count >= 2 && Random.value < .08f + .22f * sk) r.guard = ices.OrderBy(t => Gap(k, t)).First();
        }
        foreach (var t in kid) { var q = Of(t); if (!q.ice) continue; if (q.moved < .15f && Sees(k, t)) { q.seen += dt; if (q.seen > Mathf.Lerp(.65f, .22f, sk)) { q.seen = 0; Accuse(k, t); r.stun = .5f; return; } } else q.seen = Mathf.Max(0, q.seen - dt); }
        float pd = r.prey == null ? 99 : Gap(k, r.prey); if (r.guard != null && pd > 2.6f) { var to = r.guard.m.p + (k.m.p - r.guard.m.p).normalized * 1.7f; if (r.prey != null) Aim(k.m, r.prey.m.p - k.m.p, dt, 3); k.want = (to - k.m.p).magnitude < .3f ? Turn90((r.guard.m.p - k.m.p).normalized) * .8f * r.side : Route(k.m.p, to) * 2.4f; Breath(k, false, dt); return; }
        if (r.prey == null) return; var p = r.prey; var at = p.m.p + p.m.v * Mathf.Min(.45f, pd * .13f); bool dash = pd < 3.6f && w.wind > (w.wind > .4f ? 0 : .3f); Breath(k, dash, dt); k.want = Steer(k, Route(k.m.p, at), 0, null) * (dash ? Mathf.Lerp(3.7f, 4.4f, sk) : Mathf.Lerp(2.9f, 3.4f, sk)); if (pd < .95f) k.want = (at - k.m.p).normalized * k.want.magnitude; Hurdle_(k, dt); if (pd < Mathf.Lerp(.85f, 1.15f, sk) && r.cool <= 0 && Vector2.Dot((p.m.p - k.m.p).normalized, k.m.Fore) > .7f) Grab(k, at - k.m.p);
    }
    void Hurdle_(Kid k, float dt) { if (!dry) Hurdle(k, dt); }
    // 도망: 술래 반대로, 막힌 것을 끼고. 코앞이면 얼음. 언 친구가 있고 술래가 멀면 땡 하러 감
    void Flee(Kid k, float dt, bool calm)
    {
        var r = Of(k); var w = leg[k.id]; float sk = k.skill, d = Gap(k, it); bool nap = calm || Of(it).stun > .3f; var away = (k.m.p - it.m.p) / Mathf.Max(.01f, d);
        if (r.ice)
        {
            Kid f = kid.Where(Free_).OrderBy(q => Gap(q, k)).FirstOrDefault(); if (r.call < 0) { r.call = R(2.4f, 5); if (Random.value < .5f && d > 2) { if (k == My) { } else if (f == My && Gap(My, k) < 6) Malhae(k, "언채로"); else Oechyeo(k, "언채로"); } }
            if (f != null && r.since > 1.2f && !Sees(it, k) && d > 2.2f && Gap(f, k) < 7) { r.creep = 1; r.way = (f.m.p - k.m.p).normalized; if (dry) { k.want = r.way; } } return;
        }
        r.tick -= dt; if (r.tick <= 0) { r.tick = R(.35f, .8f); r.save = null; float b = 99; foreach (var f in kid) { if (!Of(f).ice) continue; float mine = Gap(k, f), his = Gap(it, f); if (his < 1.3f && Random.value > .25f * sk) continue; float s = mine - his * .6f; if (s < b && mine < 9 && Random.value < .55f + .4f * sk) { b = s; r.save = f; } } if (w.goal == Vector2.zero || Random.value < .3f) w.goal = new Vector2(R(lo.x + .7f, hi.x - .7f), R(lo.y + .7f, hi.y - .7f)); if (Random.value < .2f) r.side = -r.side; }
        if (r.save != null && Of(r.save).ice && !(d < 1.8f && Gap(k, r.save) > 1)) { bool run = w.wind > .25f && d < 5; Breath(k, run, dt); k.want = Steer(k, Route(k.m.p, r.save.m.p) * 1.5f, d < 3.5f ? .5f : .1f, new[] { it }) * (run ? 4.1f : 3.2f); }
        else if (!nap && d < 4.4f) { bool run = d < 2.5f && w.wind > .05f; Breath(k, run, dt); k.want = Steer(k, away + Turn90(away) * .4f * r.side, 1.6f, new[] { it }) * (run ? Mathf.Lerp(3.8f, 4.25f, sk) : 3.2f); }
        else { Breath(k, false, dt); var to = w.goal - k.m.p; k.want = to.magnitude < .5f ? Vector2.zero : Steer(k, Route(k.m.p, w.goal), .4f, new[] { it }) * (calm ? 3.3f : 1.7f); }
        Hurdle_(k, dt); bool shut = !nap && d < (w.wind > .25f ? 1.15f : 1.6f) && Vector2.Dot(it.m.v - k.m.v, away) > .1f; if (r.react >= 0) { r.react -= dt; if (r.react < 0 && d < 1.6f) Ice(k); } else if (shut && r.safe <= .3f && Random.value < dt * 14) r.react = Mathf.Lerp(.34f, .05f, sk) + R(0, .12f);
    }

    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kR = kQ = false; if (it == null || phase != "도망" && phase != "술래" && phase != "얼음" && !(phase == "세기" && it != My)) return; var r = Me_; float wind = leg[0].wind, sk = My.skill, creep = r.creep, stun = r.stun; My.skill = skill; r.wIce = r.wGrab = r.wAcc = 0; dry = true; var way = r.way; if (r.it) Hunt(My, Time.deltaTime); else Flee(My, Time.deltaTime, phase == "세기"); dry = false; My.skill = sk; leg[0].wind = wind; r.stun = stun; var want = My.want; My.want = Vector2.zero; r.creep = creep; if (!r.ice && r.grab >= 0) r.way = way;
        if (want.magnitude > .3f) { mv = LookTo(want); Press(want.normalized); kSpace = want.magnitude > 3.75f; } press = (r.wIce > 0 || r.wGrab > 0) && Mathf.Repeat(t, .12f) < .06f; if (r.wGrab > 0) mv = LookTo(r.prey != null ? r.prey.m.p - My.m.p : want); kR = r.wAcc > 0;
    }
}
