using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 피구. 셋이서 한 편, 덕순이는 깍두기(공 주워 주는 애)
// 맞으면 밖으로 나가서 상대 뒤에서 던짐. 거기서 맞히면 살아 돌아옴. 맞고 튄 공을 땅에 닿기 전에 누가 받으면 안 죽은 걸로 침
// 낮은 공은 뛰고, 높은 공은 숙이고, 느린 공은 받고, 센 공은 비킴. 던지는 시늉만 해도 겁먹고 먼저 움직임
// 공을 들고 왼쪽 단추를 누르면 팔을 젖힘. 그대로 마우스를 앞으로 휙 밀면 민 만큼 세게 날아가고, 비껴 밀면 휨. 그냥 떼면 시늉
public class Pigu : Ddwi
{
    public static float hard = .3f; const float HX = 3.5f, HZ = 2.35f, BR = .15f, G = 7.6f;
    protected override string[] Hello => new[] { "마침 한 명 모자랐다. 너 저쪽 편 해라.", "야, 피구 할래? 덕순이는 깍두기." }; protected override string[] Again => new[] { "덕순이가 한 판 더 하재. 빨리 와라.", "아까는 공이 젖어서 그랬다. 또 하자." };
    protected override Vector3 Behind => new Vector3(2.75f, 1.18f, -.26f); protected override Vector2 Yard => new Vector2(0, 0);
    protected override float Shoulder_ => .42f;
    class Role { public int side; public bool ext, kkak, wJump, wDuck, wCatch, wFake, wantFake; public Kid prey, pass; public float stun, react = -1, veer, duck, hop = -1, grab = -1, cool, tick, wait, arm, fake, scare, wPow = -1; public int plan; public Vector2 way, goal, wDir; public float wHigh; }
    readonly Role[] ro = new Role[7]; Role Of(Kid k) => ro[k.id]; Role Me_ => ro[0]; bool In_(Kid k, int s) => !Of(k).kkak && Of(k).side == s && !Of(k).ext; IEnumerable<Kid> Inner(int s) => kid.Where(k => In_(k, s)); static float Sgn(int side) => side == 0 ? -1 : 1;
    Transform ball; Vector3 bp, bv; Kid held, thrower, hurt, passTo; int live = -1; float heldT, pow_, swerve, flew, near_; bool dry; readonly Hwik hw = new Hwik(); Vector3 roll; int hits, catches, dodges, comeback; bool aimed;
    static AudioClip Pok => Sfx.New("pgpok", .28f, (t, r) => { float n = (float)r.NextDouble() - .5f; return Mathf.Sin(6.2832f * (170 * t - 120 * t * t)) * .75f * Mathf.Exp(-t * 20) + n * 1.1f * Mathf.Exp(-t * 60) + Mathf.Sin(6.2832f * 410 * t) * .25f * Mathf.Exp(-t * 38); });
    static AudioClip Tung => Sfx.New("pgtung", .34f, (t, r) => (Mathf.Sin(6.2832f * (128 * t + 14 * Mathf.Exp(-t * 30))) * .6f + Mathf.Sin(6.2832f * 296 * t) * .16f) * Mathf.Exp(-t * 15) + ((float)r.NextDouble() - .5f) * .35f * Mathf.Exp(-t * 130));
    static AudioClip Pang => Sfx.New("pgpang", .16f, (t, r) => ((float)r.NextDouble() - .5f) * 1.3f * Mathf.Exp(-t * 52) + Mathf.Sin(6.2832f * 240 * t) * .5f * Mathf.Exp(-t * 34));

    protected override IEnumerator Rounds()
    {
        foreach (var k in kid) if (k.name == "덕순이") k.name = "덕순"; if (!ball) { ball = Part("pigong", Vector3.zero); ball.localScale = Vector3.one * (BR / .112f); } ball.gameObject.SetActive(true); if (marks_.Count == 0) { Scratch(new Vector2(-HX, -HZ), new Vector2(HX, -HZ), new Vector2(HX, HZ), new Vector2(-HX, HZ), new Vector2(-HX, -HZ)); Scratch(new Vector2(0, -HZ), new Vector2(0, HZ)); }
        for (int i = 0; i < 7; i++) { ro[i] = new Role(); leg[i] = new Legs(); } score[0] = score[1] = 0; Count(); lookY = lookP = 0; cam.Cut(); Eye(true); int n = 0; hits = catches = dodges = comeback = 0; while (score[0] < 2 && score[1] < 2) { n++; yield return Bout(n); } bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f);
        ball.gameObject.SetActive(false); yield return Finale(win, win ? "이겼다!" : "졌다", k => Of(k).kkak ? win : (Of(k).side == 0) == win, null);
    }
    IEnumerator Bout(int n)
    {
        phase = "모임"; talk.Hint(); Fresh_(); Put_(null); for (int i = 0; i < 7; i++) ro[i] = new Role { side = i == 0 || i == 2 || i == 3 ? 0 : 1, kkak = i == 6 }; held = thrower = hurt = passTo = null; live = -1; wide = 1.1f; foreach (var k in kid) if (k != My) k.skill = Of(k).side == 0 ? Mathf.Clamp01(Skills[k.id]) : Mathf.Clamp01(Skills[k.id] + (hard - .35f) * .8f);
        hud.Tag($"{n}번째 판", "우리 편 현우, 지혜"); bool solo = false, solo2 = false; var at = new[] { new Vector2(-1.3f, 0), new Vector2(1.3f, 0), new Vector2(-2.3f, 1.2f), new Vector2(-2.3f, -1.2f), new Vector2(2.3f, 1.2f), new Vector2(2.3f, -1.2f), new Vector2(0, HZ + .7f) }; bp = new Vector3(0, BR, HZ + .4f); bv = Vector3.zero; yield return Gather(k => at[k.id], k => k.id == 6 ? -90 : Of(k).side == 0 ? 0 : 180, 3.5f, 7);
        var first = n % 2 == 1 ? My : Deok; Give_(kid[6]); Malhae(kid[6], n % 2 == 1 ? "첫공나" : "첫공덕배", true); for (float t = 0; t < .5f; t += Time.deltaTime) { Tick_(true); yield return null; } Pass(kid[6], first); phase = "피구"; int won = -1; age = 0; late = false; hud.Big("시작!", .8f, Gold);
        while (won < 0) { age += Time.deltaTime; if (!late && age > 40) { late = true; Snd("ting", .5f); Shout(Deok, "이제부터 맞으면 끝이다!"); } Tick_(false); int a = Inner(0).Count(), b = Inner(1).Count(); hud.Tag($"우리 {a} : {b} 덕배네"); if (!solo && a == 1 && b > 0) { solo = true; StartCoroutine(After(2.2f, () => { var o = Inner(0).FirstOrDefault(); if (phase == "피구" && o != null && Inner(0).Count() == 1) Malhae(o == My ? Random.value < .6f ? Deok : kid[4] : o, o == My ? "하나남음" : "혼자"); })); } if (!solo2 && b == 1 && a > 0) { solo2 = true; StartCoroutine(After(2.2f, () => { var o = Inner(1).FirstOrDefault(); if (phase == "피구" && o != null && Inner(1).Count() == 1) Malhae(o, "혼자"); })); } if (a == 0) won = 1; else if (b == 0) won = 0; yield return null; }
        score[won]++; Count(); last = $"{n}판 {(won == 0 ? "이김" : "짐")} {score[0]}:{score[1]} 내가 맞힘 {hits}, 받음 {catches}, 피함 {dodges}, 돌아옴 {comeback}"; phase = "쉼"; talk.Hint(); hud.Big($"{score[0]} 대 {score[1]}", 1.4f, won == 0 ? Gold : Pale); Snd(won == 0 ? "ting" : "aww", .6f); foreach (var k in kid) k.a.Face(Of(k).kkak || Of(k).side == won ? 2 : 4); for (float t = 0; t < 1.7f; t += Time.deltaTime) { Tick_(true); yield return null; }
    }
    protected override void Wipe() { foreach (var k in kid) { Badak(k, 0, Vector3.zero, 0); Badak(k, 1, Vector3.zero, 0); } if (ball) ball.gameObject.SetActive(false); base.Wipe(); }
    void Put_(Kid k) { held = k; }
    int hint_ = -1; void Hints() { int h = held == My ? 1 : 0; if (h == hint_ && phase == "피구") return; hint_ = h; if (h == 1 && score[0] + score[1] == 0) talk.Hint("왼쪽 단추", "누른 채 휙 던지기", "E", "넘기기"); else if (h == 1) talk.Hint("누른 채 휙", "던지기", "왼쪽 단추", "던지는 척", "E", "넘기기"); else talk.Hint("왼쪽 단추", "받기", "Space", "폴짝 뛰기", "R", "숙이기"); }

    // ── 공 ──
    void Give_(Kid k) { held = k; heldT = 0; live = -1; passTo = null; thrower = null; hurt = null; bv = Vector3.zero; aimed = false; var r = Of(k); r.wait = R(.45f, 1.0f) - .25f * k.skill; r.arm = r.fake = 0; hw.Clear(); if (k == My) Rumble(.3f, .06f); }
    Vector3 Shoulder(Kid k) { var f = k.m.Fore; var s = new Vector2(f.y, -f.x); var r = Of(k); float w = r.arm; var a = k.m.p + f * .27f; var b = k.m.p - f * .16f + s * .19f; var q = Vector2.Lerp(a, b, w); return new Vector3(q.x, Mathf.Lerp(.74f, 1.16f, w) * k.scale - k.f.crouch * .5f + k.f.hop, q.y); }
    // 그리는 자리. 규칙 자리(Shoulder)는 그대로 두고 공이 얼굴이랑 가슴을 안 뚫게 어깨에서 재서 놓음. 젖힐 때는 얼굴 옆으로 돌아감
    Vector3 bo; Vector3 Deun(Kid k) { var T = k.a.transform; float w = Of(k).arm; var e = DwiTtara.Eokkae(k.a); return L(T.TransformPoint(e) + T.rotation * new Vector3(.320f * w + .66f * w * (1 - w), Mathf.Lerp(-.13f, .05f, w), Mathf.Lerp(.285f, .05f, w))); }
    static readonly Vector3 AnR = new Vector3(.85f, -.28f, -.44f).normalized, AnL = new Vector3(-.85f, -.28f, -.44f).normalized, Batchim = new Vector3(-.35f, -.60f, -.72f).normalized; const float Gyeot = BR + .020f; readonly Momjit[] mj = new Momjit[7];
    // 손바닥이 공을 보게. w가 0이면 풀림
    void Badak(Kid k, int i, Vector3 n, float w) { var m = mj[k.id] ? mj[k.id] : mj[k.id] = k.f.GetComponentInChildren<Momjit>(); if (!m) return; m.Son[i] = n; m.SonW[i] = w; m.Want[i] = w > .3f ? .20f : Momjit.Auto; }
    // 겨눈 데로 v로 던지면 거기 높이에 오게 위로 얼마나 줘야 하는지
    void Throw(Kid k, Vector2 dir, float power, float high, float dist, float curve)
    {
        var r = Of(k); pow_ = power; float v = Mathf.Lerp(6.4f, 14f, power) * (1 + .18f * Mathf.Clamp01((age - 30) / 30)); bp = Shoulder(k); float t = Mathf.Max(.12f, dist / v); bv = F3(dir.normalized) * v + Vector3.up * Mathf.Clamp((high - bp.y) / t + .5f * G * t, -5, 6); swerve = curve; held = null; live = r.side; thrower = k; passTo = null; flew = 0; near_ = 9; hurt = null; bo = ball.localPosition - bp; r.arm = 0; r.cool = .4f; roll = new Vector3(bv.z, 0, -bv.x) * 5; Snd("hwak", (.35f + .5f * power) * Near(k), 1.15f - .3f * power); k.a.Kick(1, -.6f); StartCoroutine(Pat(k, () => k.a.transform.position + k.a.transform.forward * .34f + Vector3.up * .86f * k.scale, .30f)); if (k == My) { cam.Shake(.12f + .25f * power); Rumble(.3f + .5f * power, .09f); } if (Random.value < .5f) Oechyeo(k, "던짐");
        foreach (var e in kid) if (In_(e, 1 - r.side) && (e != My || dry)) Warn(e, true);
    }
    void Pass(Kid k, Kid to) { bp = Shoulder(k); var d = new Vector3(to.m.p.x + to.m.v.x * .3f, .80f, to.m.p.y + to.m.v.y * .3f) - bp; float t = Mathf.Clamp(new Vector2(d.x, d.z).magnitude / 6.5f, .30f, 1.1f); bv = new Vector3(d.x / t, d.y / t + .5f * G * t, d.z / t); held = null; live = -1; passTo = to; thrower = k; swerve = 0; flew = 0; hurt = null; bo = ball.localPosition - bp; Of(k).arm = 0; roll = new Vector3(bv.z, 0, -bv.x) * 3; Snd("whoosh", .25f * Near(k), 1.3f); StartCoroutine(Pat(k, () => k.a.transform.position + k.a.transform.forward * .34f + Vector3.up * .8f, .3f)); }
    // 날아오는 걸 보고 뭘 할지. 진짜 던진 건지 시늉인지는 모름
    void Warn(Kid e, bool real)
    {
        var r = Of(e); if (r.react >= 0 || r.veer > 0 || r.stun > 0) return; if (real) { var p = new Vector2(bp.x, bp.z); var v = new Vector2(bv.x, bv.z); float t = Mathf.Max(0, Vector2.Dot(e.m.p - p, v) / Mathf.Max(.1f, v.sqrMagnitude)); var at = p + v * t; float miss = (at - e.m.p).magnitude, h = bp.y + bv.y * t - .5f * G * t * t; if (miss > .75f || t > 1.3f || Random.value > .50f + .34f * e.skill) return; float can = Mathf.Lerp(.05f, .50f, e.skill) * (1.15f - pow_); r.plan = Random.value < can ? 1 : h < .45f && Random.value < .7f ? 2 : h > .82f && Random.value < .7f ? 3 : 0; var s = Turn90(v.normalized); r.way = Vector2.Dot(e.m.p - at, s) >= 0 ? s : -s; if (Mathf.Abs(e.m.p.y + r.way.y * .8f) > HZ - .1f) r.way = -r.way; r.react = Mathf.Lerp(.34f, .12f, e.skill) + R(0, .14f); if (r.plan == 1) r.react = Mathf.Max(.02f, t - R(.10f, .22f)); if (r.plan == 2) r.react = Mathf.Max(r.react, t - .20f); }
        else if (Random.value < Mathf.Lerp(.85f, .35f, e.skill)) { r.plan = Random.value < .6f ? 0 : Random.Range(2, 4); r.way = new Vector2(0, Random.value < .5f ? 1 : -1); if (Mathf.Abs(e.m.p.y + r.way.y) > HZ) r.way = -r.way; r.react = R(.05f, .18f); r.scare = .6f; if (held == My && Random.value < .35f) Malhae(e, "속음"); }
    }
    void Act_(Kid k, int plan) { var r = Of(k); if (plan == 0) r.veer = .26f; else if (plan == 1) Catch_(k); else if (plan == 2) Hop_(k); else r.duck = .42f; }
    void Catch_(Kid k) { var r = Of(k); if (dry) { r.wCatch = true; return; } if (r.grab >= 0 || r.cool > 0 || r.stun > 0) return; r.grab = 0; }
    void Hop_(Kid k) { var r = Of(k); if (dry) { r.wJump = true; return; } if (r.hop >= 0 || r.stun > 0) return; r.hop = 0; Snd("sabak", .3f * Near(k), 1.2f); }
    void Fake(Kid k) { var r = Of(k); r.fake = .28f; Snd("hwak", .22f * Near(k), 1.5f); foreach (var e in kid) if (In_(e, 1 - r.side) && e != My) Warn(e, false); }

    void Fly(float dt)
    {
        int n = Mathf.Max(1, Mathf.CeilToInt(dt / .006f)); float h = dt / n; for (int i = 0; i < n && held == null; i++)
        {
            flew += h; bv.y -= G * h; if (live >= 0 && swerve != 0) { var s = new Vector2(bv.z, -bv.x).normalized * swerve * 7.5f; bv += F3(s) * h; } bp += bv * h; var p = new Vector2(bp.x, bp.z);
            if (bp.y < BR && bv.y < 0) { bp.y = BR; float hit = -bv.y; bv.y = hit > .8f ? hit * .58f : 0; bv.x *= .80f; bv.z *= .80f; if (hit > .7f) { Sfx.Play(ear, Tung, Mathf.Clamp01(hit * .14f), R(.95f, 1.06f)); puffs.Dust(p, Mathf.Clamp01(hit * .15f), 5); } if (hurt != null) Out(hurt); else if (live >= 0) live = -1; if (passTo != null && hit > .7f) passTo = null; roll = new Vector3(bv.z, 0, -bv.x) * 9; swerve = 0; }
            if (bp.y < BR + .01f) { float f = Mathf.Exp(-.9f * h); bv.x *= f; bv.z *= f; } float ox = Mathf.Abs(bp.x) - HX - 1.7f, oz = Mathf.Abs(bp.z) - HZ - 1.4f; if (ox > 0) bv.x *= Mathf.Exp(-7 * h); if (oz > 0) bv.z *= Mathf.Exp(-7 * h); var bl = new Mom { p = p }; bl.p = p; Block(bl); if (bl.p != p && bp.y < 1.1f) { var d = (bl.p - p).normalized; float s = Vector2.Dot(new Vector2(bv.x, bv.z), d); if (s < 0) { bv.x -= d.x * s * 1.5f; bv.z -= d.y * s * 1.5f; } if (live >= 0) live = -1; }
            foreach (var k in kid)
            {
                var r = Of(k); if (k == thrower && flew < .45f) continue; var q = k.m.p; float d = (q - p).magnitude, low = k.f.hop, top = (1.24f * k.scale - k.f.crouch * 1.0f) + k.f.hop; if (d > .60f || bp.y > top + .25f) continue;
                var bd = new Vector2(bv.x, bv.z); bool front = bd.sqrMagnitude < .5f || Vector2.Dot(-bd.normalized, k.m.Fore) > .15f; bool foe = live >= 0 && In_(k, 1 - live) && hurt == null;
                if (passTo == k && d < .48f) { Got(k); return; }
                // 받기. 튄 공은 같은 편이면 받아서 살림
                if (r.grab >= 0 && r.grab < .32f && front && d < .46f && bp.y > low + .15f && bp.y < top + .12f && (foe || hurt != null && Of(hurt).side == r.side || live < 0)) { if (foe && pow_ > .55f && r.grab > .10f + .22f * (1 - pow_)) { } else { bool saved = hurt != null; if (k == My) { catches++; Thud(.06f); cam.Punch(.6f); if (foe && Random.value < .4f) Malhae(My, "잘함"); } else if (foe || saved) Shout(k, "잡았다!"); Sfx.Play(ear, Pang, (foe ? .9f : .4f) * Near(k)); Got(k); return; } }
                if (foe && d < .33f && bp.y > low - .06f && bp.y < top + .04f) { Hit(k); break; }
                if (foe && d < near_) { near_ = d; if (k == My && d < .50f && bd.magnitude > 5 && (r.duck > 0 || r.hop >= 0 || k.m.Speed > 1.2f) && Vector2.Dot(bd, q - p) < 0) { dodges++; near_ = 0; leg[0].wind = 1; Rumble(.3f, .05f); } }
                // 굴러가는 공 줍기
                if (live < 0 && hurt == null && passTo == null && d < .42f && bp.y < .9f && bv.magnitude < 6 && Mine_(k, p)) { Got(k); return; }
            }
        }
    }
    // 거기 떨어진 공은 누가 줍나. 금 안은 그쪽 편, 밖은 그 뒤에 나가 있는 애, 없으면 깍두기
    bool Mine_(Kid k, Vector2 p) { var r = Of(k); int half = p.x < 0 ? 0 : 1; bool inside = Mathf.Abs(p.x) < HX && Mathf.Abs(p.y) < HZ; if (inside) return In_(k, half); bool any = kid.Any(q => Of(q).ext && Of(q).side != half); return any ? r.ext && r.side != half : r.kkak; }
    void Got(Kid k) { if (hurt != null) { Malhae(hurt, "안죽음", true); hurt = null; } bo = ball.localPosition - Deun(k); Give_(k); Of(k).grab = -1; Sfx.Play(ear, Pang, .25f * Near(k), 1.1f); }
    void Hit(Kid k)
    {
        hurt = k; var r = Of(k); r.stun = .5f; r.veer = 0; var d = new Vector2(bv.x, bv.z).normalized; k.m.v += d * (1.2f + 2.6f * pow_); k.a.Kick(1, 1.2f); k.a.Face(3); Sfx.Play(ear, Pok, (.6f + .4f * pow_) * Near(k), R(.95f, 1.06f)); puffs.Dust(k.m.p, .8f, 8); puffs.Spark(bp, Vector3.up, 12); bool me_ = k == My || thrower == My; if (me_) { cam.Shake(.5f + .4f * pow_); Rumble(1, .14f); Thud(.05f + .06f * pow_); } bv = new Vector3(-d.x * 1.1f + R(-.8f, .8f), 3.3f + 1.2f * pow_, -d.y * 1.1f + R(-.8f, .8f)); swerve = 0;
        // 튄 공을 받으러 감
        foreach (var e in kid) if (e != My && In_(e, r.side) && (e.m.p - k.m.p).magnitude < 1.8f && Random.value < .25f + .5f * e.skill) { var q = Of(e); q.plan = 1; q.react = .45f + R(0, .15f); q.goal = new Vector2(bp.x + bv.x * .6f, bp.z + bv.z * .6f); q.tick = .8f; }
    }
    void Out(Kid k)
    {
        var r = Of(k); hurt = null; live = -1; r.ext = true; r.arm = 0; r.goal = Vector2.zero; k.a.Face(4); var t = thrower; bool back = t != null && Of(t).ext && !late, mal = k != My && (t == null || t == My || !back && Random.value < .6f); if (k == My) { Snd("aww", .5f); if (!late && (juk++ == 0 || Random.value < .5f)) { mal = true; StartCoroutine(After(.6f, () => { var o = Inner(0).FirstOrDefault(); if (o != null) Malhae(o, "빨리와", true); })); } } else if (mal) Malhae(k, "맞음", t == My); if (t == null) return; if (t == My) hits++; if (back) { Of(t).ext = false; Of(t).goal = Vector2.zero; if (t == My) { comeback++; Snd("yay", .5f); Malhae(My, "들어감", true); } }
        if (t != My && !mal) StartCoroutine(After(back ? .3f : .7f, () => { if (phase == "피구") Malhae(t, back ? "들어감" : "맞힘"); }));
    }

    // ── 한 박자 ──
    void Zone(Kid k)
    {
        var r = Of(k); var m = k.m; if (r.kkak || r.ext) { if (r.ext) { float s = -Sgn(r.side); m.p.x = Mathf.Clamp(m.p.x, s > 0 ? -.2f : -HX - 3.2f, s > 0 ? HX + 3.2f : .2f); } m.p.y = Mathf.Clamp(m.p.y, -HZ - 2.8f, HZ + 2.8f); float ix = HX + .16f - Mathf.Abs(m.p.x), iz = HZ + .16f - Mathf.Abs(m.p.y); if (ix > 0 && iz > 0) { float dt = Time.deltaTime; if (r.stun > 0 || ix > .6f && iz > .6f) { } else if (iz < ix) { m.p.y += Mathf.Sign(m.p.y) * iz; m.v.y = 0; } else { m.p.x += Mathf.Sign(m.p.x) * ix; m.v.x = 0; } } }
        else { float s = Sgn(r.side); if (Mathf.Abs(m.p.y) > HZ + .3f || m.p.x * s > HX + .3f) { return; } float a = s < 0 ? -HX + .14f : .12f, b = s < 0 ? -.12f : HX - .14f; m.p = new Vector2(Mathf.Clamp(m.p.x, a, b), Mathf.Clamp(m.p.y, -HZ + .14f, HZ - .14f)); }
    }
    void Tick_(bool calm)
    {
        float dt = Time.deltaTime; stroke = Pad.Stroke(); Hints(); foreach (var k in kid)
        {
            var m = k.m; var r = Of(k); k.want = Vector2.zero; r.stun -= dt; r.cool -= dt; r.tick -= dt; r.scare -= dt; r.fake -= dt; if (r.grab >= 0) { r.grab += dt; if (r.grab > .36f) { r.grab = -1; r.cool = .22f; } }
            if (k == My) { if (!calm) Mine(dt); else Turn_(); } else if (!calm) Think(k, dt); if (r.stun > 0) k.want = Vector2.zero;
            if (r.veer > 0) { r.veer -= dt; k.want = r.way * 3.9f; } if (r.duck > 0) { r.duck -= dt; k.want *= .3f; } if (r.hop >= 0) { r.hop += dt / .46f; float u = r.hop; k.f.hop = .42f * 4 * u * (1 - u); k.f.fold[0] = k.f.fold[1] = Mathf.Sin(u * 3.1416f) * .30f; if (u >= 1) { r.hop = -1; k.f.hop = 0; k.f.fold[0] = k.f.fold[1] = 0; Snd("step", .5f * Near(k), .8f); } } if (r.grab >= 0) k.want *= .35f; if (held == k) k.want *= .85f;
            Drive(k, dt, r.veer > 0 ? 26 : 15); Zone(k); var look = held == k ? (r.wDir.sqrMagnitude > .1f ? r.wDir : new Vector2(-Sgn(r.side), 0) * (r.ext ? -1 : 1)) : new Vector2(bp.x, bp.z) - m.p; if (k == My) Aim(m, r.arm > .05f || r.grab >= 0 || held == My && m.Speed < .4f ? Ahead : k.want.sqrMagnitude > .2f && !Pad.Hit ? k.want : Ahead, dt, 14); else Aim(m, k.want.magnitude > 2.6f && held != k && r.veer <= 0 ? k.want : look, dt, 10);
            k.f.crouch = Mathf.MoveTowards(k.f.crouch, r.duck > 0 ? .46f : r.grab >= 0 ? .10f : 0, dt * 6); k.f.lean = Mathf.Lerp(k.f.lean, r.fake > .1f ? 16 : r.arm > .3f ? -10 : 0, 1 - Mathf.Exp(-14 * dt)); k.f.lookWide = 150; k.f.lookRange = 14; k.f.look = held != null && held != k ? held.a.Head : null; Pose(k, dt);
            // 두 손
            if (held == k) { float want = k == My ? (Me_.wPow > -2 && MouseOn && !dry ? 1 : 0) : r.wait < .35f && r.wPow >= 0 ? 1 : 0; if (r.fake > .12f) want = .2f; else if (r.fake > 0) want = .6f; r.arm = Mathf.MoveTowards(r.arm, want, dt * 7); bp = Shoulder(k); bv = Vector3.zero; bo *= Mathf.Exp(-16 * dt); var rq = k.a.transform.rotation; var bw = W(Deun(k) + bo); var n0 = Vector3.Slerp(AnR, Batchim, r.arm); k.a.reach = bw + rq * n0 * Gyeot; k.a.reach2 = bw + rq * AnL * Gyeot; k.a.reachW = Mathf.MoveTowards(k.a.reachW, 1, dt * 9); k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, Mathf.Clamp01(1 - r.arm * 2.2f), dt * 9); Badak(k, 0, -n0, k.a.reachW); Badak(k, 1, -AnL, k.a.reachW2); }
            else { float w = r.grab >= 0 ? 1 : 0; if (w > 0) { var c = k.a.transform.position + k.a.transform.forward * .28f + Vector3.up * .78f * k.scale; var bw = W(bp); if ((bw - c).magnitude < .7f) c = Vector3.Lerp(c, bw, .6f); var rq = k.a.transform.rotation; k.a.reach = c + rq * AnR * Gyeot; k.a.reach2 = c + rq * AnL * Gyeot; Badak(k, 0, -AnR, 1); Badak(k, 1, -AnL, 1); k.a.reachW = Mathf.MoveTowards(k.a.reachW, 1, dt * 12); } else if (r.cool < .1f) k.a.reachW = Mathf.MoveTowards(k.a.reachW, 0, dt * 6); k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, w, dt * (w > 0 ? 12 : 6)); if (w == 0) { Badak(k, 0, Vector3.zero, 0); Badak(k, 1, Vector3.zero, 0); } }
        }
        Bump(.17f); if (held != null || bv.magnitude > 1.5f) stuck_ = 0; else if ((stuck_ += dt) > 4.5f) { stuck_ = 0; var c = new Vector3(-bp.x, 0, -bp.z).normalized; bv = c * 3.2f + Vector3.up * 3; live = -1; passTo = null; } if (held == null) Fly(dt); else { heldT += dt; if (heldT > 4.2f && held != My && !calm) { var r = Of(held); r.wait = 0; } if (held == My && heldT > 5 && heldT - dt <= 5) Malhae(kid[2], "공재촉", true); if (held == My && heldT > 8) Loose(); }
        if (held == null) bo *= Mathf.Exp(-13 * dt); ball.localPosition = (held != null ? Deun(held) : bp) + bo; if (held == null) ball.Rotate(stage.TransformDirection(roll) * 57 * dt, Space.World); hold_ = true; View_(dt);
    }
    void Loose() { Malhae(kid[6], "뺏음", true); var o = Inner(1).OrderBy(k => Gap(k, My)).FirstOrDefault(); if (o != null) Pass(My, o); }
    // 마우스를 안 움직이면 카메라가 공 쪽을 따라봄
    void View_(float dt) { still_ = stroke.sqrMagnitude > 1e-6f ? 0 : still_ + dt; if (still_ > .35f && held != My && Pad.Move.sqrMagnitude < .05f) { var d = new Vector2(bp.x, bp.z) - My.m.p; if (d.magnitude > .9f) { float to = Mathf.Atan2(-d.y, d.x); lookY += Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad * (1 - Mathf.Exp(-2.6f * dt)); } } MyEye(); Hands(dt, false); }

    void Mine(float dt)
    {
        var r = Me_; bool hold = held == My && MouseOn; if (!hold) Turn_(); else if (Mathf.Abs(stroke.x) > Mathf.Abs(stroke.y) * 1.4f) { float s_ = lookP; Turn_(.8f); lookP = s_; }      /* 겨눈 채로도 옆으로는 따라 돌아감 */
        My.want = Keys(held == My ? 3.0f : 3.35f); if (r.stun > 0) return; if (Pad.Sneak && r.hop < 0) r.duck = Mathf.Max(r.duck, .12f); if (Down(Key.Space) && r.duck <= 0) Hop_(My);
        if (held == My)
        {
            if (hold) { aimed = true; if (hw.Step(stroke, Vector2.up, Real.Dt) && r.arm > .4f) { var d = Ahead; var s = Right_; d = (d + s * hw.side * .38f).normalized; float dist = 5, high = Mathf.Clamp(.72f + (lookP + .06f) * 1.6f, .20f, 1.18f); var t = Inner(1).OrderByDescending(k => Vector2.Dot((k.m.p - My.m.p).normalized, d)).FirstOrDefault(); if (t != null) { var to = t.m.p + t.m.v * .16f - My.m.p; dist = to.magnitude; if (Vector2.Dot(to.normalized, d) > .985f) d = Vector2.Lerp(d, to.normalized, .55f).normalized; } Throw(My, d, hw.power, high, dist, -hw.side * .55f); } }
            else { if (aimed && r.arm > .25f && r.fake <= 0) Fake(My); aimed = false; hw.Clear(); if (Pad.Use) { var o = kid.Where(k => Of(k).side == 0 && Of(k).ext != r.ext && !Of(k).kkak).OrderBy(k => Gap(k, My)).FirstOrDefault(); if (o != null) Pass(My, o); } }
        }
        else if (MouseHit) Catch_(My);
    }
    // ── 애들 머리 ──
    void Think(Kid k, float dt)
    {
        var r = Of(k); if (r.react >= 0) { r.react -= dt; if (r.react < 0 && r.stun <= 0) Act_(k, r.plan); } var b = new Vector2(bp.x, bp.z); float s = Sgn(r.side);
        if (held == k) { Holder(k, dt); return; } if (r.wPow >= 0) r.wPow = -1; r.wDir = Vector2.zero;
        if (passTo == k) { k.want = Vector2.ClampMagnitude((b + new Vector2(bv.x, bv.z) * .35f - k.m.p) * 5, 3.2f); return; }
        // 떨어진 공
        if (held == null && live < 0 && hurt == null && passTo == null && Mine_(k, b)) { var o = kid.Where(q => Mine_(q, b)).OrderBy(q => (q.m.p - b).sqrMagnitude).First(); if (o == k) { k.want = Go_(k, b + new Vector2(bv.x, bv.z) * .25f, 3.6f); return; } }
        if (r.kkak) { var to = new Vector2(Mathf.Clamp(b.x * .4f, -2, 2), HZ + .75f); k.want = Go_(k, to, 2); return; }
        if (r.ext) { var to = new Vector2(-s * (HX + .7f), Mathf.Clamp(b.y * .6f, -HZ + .6f, HZ - .6f) + (kid.Any(q => q.id < k.id && Of(q).ext && Of(q).side == r.side) ? .55f : -.55f)); k.want = Go_(k, to, 2.8f); return; }
        // 안에 있을 땐 공 든 애한테서 멀리, 가만있지 말고 좌우로
        if (r.tick <= 0 || r.goal == Vector2.zero) { r.tick = R(.35f, .9f); var foe = held != null && Of(held).side != r.side ? held.m.p : live >= 0 || held == null ? b : Vector2.zero; bool mineBall = held != null && Of(held).side == r.side; float x = mineBall ? s * R(1.0f, 2.2f) : foe.x * s > HX - .2f ? s * R(.5f, 1.3f) : s * R(HX - 1.3f, HX - .35f); r.goal = new Vector2(x, Mathf.Clamp(k.m.p.y + R(-1.1f, 1.1f) - foe.y * .12f, -HZ + .4f, HZ - .4f)); for (int n = 0; n < 6 && Inner(r.side).Any(q => q != k && ((q.m.p - r.goal).magnitude < 1.15f || q != My && (Of(q).goal - r.goal).magnitude < 1.15f)); n++) r.goal = new Vector2(Mathf.Clamp(r.goal.x + R(-.8f, .8f), s < 0 ? -HX + .3f : .4f, s < 0 ? -.4f : HX - .3f), R(-HZ + .35f, HZ - .35f)); }
        k.want = Go_(k, r.goal, held != null && Of(held).side != r.side ? 2.9f : 1.9f);
    }
    static Vector2 Go_(Kid k, Vector2 to, float top) { var d = to - k.m.p; float q = d.magnitude; return q < .08f ? Vector2.zero : d / q * Mathf.Min(top, q * 4 + .2f); }
    void Holder(Kid k, float dt)
    {
        var r = Of(k); float s = Sgn(r.side); r.wait -= dt; if (r.kkak) { if (r.wait < .3f) { int side = bp.x < 0 ? 0 : 1; var o = Inner(side).OrderBy(q => Gap(q, k)).FirstOrDefault(); if (o != null && !dry) Pass(k, o); } return; }
        // 앞으로 나가서 던짐
        var to = r.ext ? new Vector2(-s * (HX + .22f), Mathf.Clamp(k.m.p.y, -HZ + .3f, HZ - .3f)) : new Vector2(s * .25f, Mathf.Clamp(k.m.p.y + Mathf.Sin(Time.time * 2 + k.id) * .5f, -HZ + .3f, HZ - .3f)); k.want = Go_(k, to, r.wPow >= 0 ? 1.4f : 3.0f);
        if (r.wPow < 0 && r.wait < .5f) { var foes = Inner(1 - r.side).ToList(); if (foes.Count == 0) return; Kid t = foes.OrderBy(e => Gap(k, e) * .5f - (Of(e).scare > 0 || Of(e).stun > 0 ? 1.2f : 0) - (Vector2.Dot(e.m.Fore, k.m.p - e.m.p) < 0 ? 1.5f : 0) - (e == My ? .3f + hard : 0) + R(0, 1.4f)).First(); r.prey = t; r.wPow = Mathf.Clamp01(R(.25f, .75f) + .35f * k.skill * Random.value); r.wHigh = Random.value < .3f ? .30f : Random.value < .4f ? .98f : .70f; r.wFake = Random.value < .22f + .25f * k.skill; var mate = kid.Where(q => Of(q).side == r.side && Of(q).ext != r.ext && !Of(q).kkak && q != k).ToList(); r.pass = mate.Count > 0 && Random.value < .28f ? mate[Random.Range(0, mate.Count)] : null; }
        if (r.wPow < 0) return; if (r.prey == null || !In_(r.prey, 1 - r.side)) { r.wPow = -1; r.wait = .5f; return; } var at = r.prey.m.p + r.prey.m.v * Mathf.Lerp(0, .22f, k.skill) - k.m.p; r.wDir = at.normalized; if (r.wait > 0) return;
        if (r.wFake) { r.wFake = false; r.wait = R(.28f, .5f); if (dry) r.wantFake = true; else Fake(k); return; } if (dry) return; if (r.pass != null) { Pass(k, r.pass); r.pass = null; r.wPow = -1; return; }
        float er = Bell() * Mathf.Lerp(.17f, .035f, k.skill); var d = at.normalized; d = new Vector2(d.x * Mathf.Cos(er) - d.y * Mathf.Sin(er), d.x * Mathf.Sin(er) + d.y * Mathf.Cos(er)); float p = r.wPow; r.wPow = -1; Throw(k, d, p, r.wHigh, at.magnitude, Random.value < .3f * k.skill ? R(-.4f, .4f) : 0);
    }

    float bt; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = kR = kQ = false; if (phase != "피구" || Me_ == null) { bt = 0; return; } var r = Me_; float sk = My.skill; My.skill = skill; r.wJump = r.wDuck = r.wCatch = r.wantFake = false; if (live < 0) seen_ = false; else if (!seen_ && live != r.side && !r.ext) { seen_ = true; Warn(My, true); } dry = true; float duck = r.duck, veer = r.veer; Think(My, Time.deltaTime); dry = false; My.skill = sk; var want = My.want; My.want = Vector2.zero; if (r.duck > duck) { r.duck = duck; duckT = .4f; } if (r.veer > veer) { r.veer = veer; veerT = .32f; } duckT -= Time.deltaTime; veerT -= Time.deltaTime; if (veerT > 0) want = r.way * 3.4f; kR = duckT > 0; kSpace = r.wJump; press = r.wCatch;
        if (held == My) { if (r.wPow >= 0 && r.wDir.sqrMagnitude > .1f) { bt += Time.deltaTime; float off = Mathf.Abs(Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, Mathf.Atan2(-r.wDir.y, r.wDir.x) * Mathf.Rad2Deg)); if (bt < .35f || !Pad.Hit && off > 4 && bt < 1.4f) mv = LookTo(r.wDir, (r.wHigh - .72f) / 1.6f - .06f); else { press = true; if (bt > 1.7f || off < 5 && bt > .75f && r.arm > .8f) { mv = Flick.Hand(r.wPow, Bell() * Mathf.Lerp(.4f, .08f, skill), Vector2.up); } } if (bt > 2.6f) bt = 0; } else bt = 0; } else bt = 0; if (want.magnitude > .3f && !press) Press(want.normalized);
    }
    float duckT, veerT, stuck_, age; bool seen_, late; int juk;
}
