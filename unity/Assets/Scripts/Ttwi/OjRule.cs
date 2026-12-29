using System.Collections.Generic;
using UnityEngine;

// 오징어 놀이 규칙만. 화면이랑 떼어 둠. 씨앗이랑 누른 것이 같으면 결과도 같음(나중에 여럿이 할 때 쓰려고). 숫자는 유니티 없이 unity/oj/lab.sh로 봄
// 자리: x는 옆, y는 문(아래 동그라미)에서 머리(위 동그라미) 쪽. 미터
//   머리 동그라미 = 공격 집. 네모, 허리, 세모 = 수비 집. 네모 밑이 문
//   공격은 밖에서 한 발. 허리를 옆으로 가로질러 나오면 암행어사(두 발). 문으로 들어가서 머리 밑 만세통까지 가면 만세
//   금 밖으로 밀리거나 당겨지면 죽음. 걸어서는 금을 안 넘음. 살짝 넘칠 만큼 밀리면 휘청하고, 그때 반대로 버티면 삶
public partial class OjRule
{
    // ── 판 ──
    public const float S = 2.0f, Y1 = 4.2f, Y2 = 5.9f, Apex = 11, Base = 3.2f, HR = 1.7f, DR = 1.25f, Gate = .75f, WX = 6.6f, WY0 = -4.2f, WY1 = 14.2f, Mid = (Y1 + Y2) / 2;
    public static readonly Vector2 H = new Vector2(0, 11.3f), D = new Vector2(0, -1);
    public static float Half(float y) => y > Apex ? 0 : Base * (Apex - y) / (Apex - Y2);
    public static bool InS(Vector2 p) => p.y > 0 && p.y < Y1 && Mathf.Abs(p.x) < S; public static bool InW(Vector2 p) => p.y >= Y1 && p.y <= Y2 && Mathf.Abs(p.x) < S; public static bool InT(Vector2 p) => p.y > Y2 && Mathf.Abs(p.x) < Half(p.y);
    public static bool InH(Vector2 p) => (p - H).sqrMagnitude < HR * HR; public static bool InD(Vector2 p) => (p - D).sqrMagnitude < DR * DR; public static bool Mouth(Vector2 p) => Mathf.Abs(p.x) < Gate - .05f && p.y > -.35f && p.y < .35f;

    // ── 숫자 ──
    public const float Two = 4.1f, HopL = .90f, HopT = .23f, HopR = .09f, LeapL = 2.05f, LeapT = .46f, LeapR = .20f;      // 두 발 빠르기, 콩 뛰는 길이랑 떠 있는 시간이랑 디디는 시간, 크게 뛰기
    public const float Reach = 1.22f, PushT = .13f, PullT = .27f, HitR = .26f, MissR = .34f, Slide = 1.35f, SlideT = .36f, Teet = .66f, Save = .45f;      // 손 닿는 거리, 밀기랑 당기기가 나가는 시간, 맞힌 뒤랑 헛친 뒤 비는 시간, 밀리는 거리, 휘청하는 시간, 금을 이만큼까지 넘칠 땐 휘청
    public const float LegT = 17, Limit = 40, DodgeL = 1.40f, DodgeT = .26f, DodgeC = 1.15f;      // 한 발로 버티는 초, 한 번 초, 쏙 비키기

    public struct In { public Vector2 m; public bool push, pull, jump; }
    public enum A { None, Push, Pull, Dodge }
    public class P
    {
        public int id, team; public Vector2 p, v, face = Vector2.up, dir, slide, brink, was; public bool atk, up, inn, dead, air, big; public float leg = 1, slow = 1; public A act; public float t, rec, sT, teet, held, calm, airU, rest, high, cool, enter, inv, hurt; public P foe, by; public string why; public In i; public Mind mind;
        public bool Free => !dead && act == A.None && rec <= 0 && sT <= 0 && teet <= 0;      // 마음대로 움직일 수 있나
    }
    public readonly P[] all = new P[6]; public float left, now; public int won = -1; public P hero, human; readonly System.Random rnd;      // won은 이긴 편
    public struct Ev { public string k; public P a, b; public Vector2 at; public float n; } public readonly List<Ev> ev = new List<Ev>(); void E(string k, P a, P b = null, float n = 0) => ev.Add(new Ev { k = k, a = a, b = b, at = a.p, n = n });
    float R() => (float)rnd.NextDouble(); float R(float a, float b) => a + (b - a) * R();
    public bool One(P k) => k.atk && !k.up && !InH(k.p) && !InD(k.p);      // 한 발로 있어야 하나

    public OjRule(int seed, int atkTeam)
    {
        rnd = new System.Random(seed); left = Limit; int a = 0, d = 0; for (int i = 0; i < 6; i++)
        {
            int team = i is 0 or 2 or 3 ? 0 : 1; var k = all[i] = new P { id = i, team = team, atk = team == atkTeam }; k.mind = new Mind();
            if (k.atk) { k.p = H + new[] { new Vector2(-1.05f, .2f), new Vector2(1.05f, .2f), new Vector2(.0f, .75f) }[a++]; k.face = Vector2.down; } else { k.p = new[] { new Vector2(0, Mid), new Vector2(.2f, 1.7f), new Vector2(-.3f, 7.6f) }[d++]; k.face = Vector2.up; } k.was = k.p;
        }
    }
    // 그 애가 있어도 되는 자리인가
    public static bool Ok(P k, Vector2 p) { if (Mathf.Abs(p.x) > WX || p.y < WY0 || p.y > WY1) return false; if (!k.atk) return (InS(p) || InW(p) || InT(p)) && !InH(p); if (k.inn) return InS(p) || InW(p) || InT(p) || Mouth(p); return InH(p) || InD(p) || Mouth(p) || !InS(p) && !InT(p); }
    // 걸어서는 금 바로 앞에서 멈춤. 비스듬하면 금을 따라 미끄러짐
    const float Gap = .10f; static bool Roomy(P k, Vector2 p) { if (!Ok(k, p)) return false; if (k.atk && !k.inn && (InH(p) || InD(p) || Mouth(p))) return true; for (int i = 0; i < 4; i++) { var o = new Vector2(i == 0 ? Gap : i == 1 ? -Gap : 0, i == 2 ? Gap : i == 3 ? -Gap : 0); if (!Ok(k, p + o)) return false; } return true; }
    static Vector2 Rot(Vector2 v, float deg) { float a = deg * Mathf.Deg2Rad, c = Mathf.Cos(a), s = Mathf.Sin(a); return new Vector2(v.x * c - v.y * s, v.x * s + v.y * c); }
    void Move(P k, Vector2 d)
    {
        if (d.sqrMagnitude < 1e-10f) return; if (Roomy(k, k.p + d) || !Roomy(k, k.p) && Ok(k, k.p + d) && !Roomy(k, k.p + d * .5f)) { k.p += d; return; }
        for (int a = 15; a <= 75; a += 15) for (int s = 0; s < 2; s++) { var e = Rot(d, s == 0 ? a : -a) * Mathf.Cos(a * Mathf.Deg2Rad); if (Roomy(k, k.p + e)) { k.p += e; return; } } if (Ok(k, k.p + d * .3f) && !Roomy(k, k.p)) k.p += d * .3f;
    }
    // 금까지 거리(어느 쪽으로든 열여섯 방향으로 더듬음)
    public static float Edge(P k, Vector2 p, Vector2 dir, float far) { for (float r = .1f; r < far; r += .1f) if (!Ok(k, p + dir * r)) return r; return far; }

    public void Step(float dt)
    {
        ev.Clear(); if (won >= 0) return; now += dt; left -= dt; Remember(); foreach (var k in all) { k.was = k.p; if (!k.dead) Body(k, dt); }
        // 몸끼리는 겹치지 않게
        for (int a = 0; a < 6; a++) for (int b = a + 1; b < 6; b++) { var p = all[a]; var q = all[b]; if (p.dead || q.dead || p.inv > 0 || q.inv > 0) continue; var d = q.p - p.p; float g = d.magnitude; if (g > .46f || g < 1e-4f) continue; d *= (.46f - g) / g * .5f; if (q.teet <= 0) Move(q, d); if (p.teet <= 0) Move(p, -d); }
        foreach (var k in all) if (!k.dead) { Where(k); k.v = (k.p - k.was) / dt; } if (won >= 0) return;
        bool A_ = false, D_ = false; foreach (var k in all) if (!k.dead) { if (k.atk) A_ = true; else D_ = true; } int at = all[0].atk ? 0 : 1; if (!A_) won = 1 - at; else if (!D_) won = at; else if (left <= 0) { won = 1 - at; E("시간", all[0]); }
    }

    void Body(P k, float dt)
    {
        var i = k.i; k.i.push = k.i.pull = k.i.jump = false; k.cool -= dt; k.calm -= dt; k.inv -= dt; k.hurt -= dt; float m = i.m.magnitude; if (m > 1) i.m /= m; bool one = One(k);
        // 다리 힘. 한 발로 오래 있으면 후들거리다 발이 닿음. 두 발로 서면 금방 돌아옴
        if (one) { float was = k.leg; k.leg -= dt / LegT; if (was > .28f && k.leg <= .28f) E("후들", k); if (k.leg <= 0) { Out(k, "두 발 닿음", null); return; } } else k.leg = Mathf.Min(1, k.leg + dt / 1.3f);

        // 금 위에서 휘청. 반대로 버티면 삶
        if (k.teet > 0) { k.teet -= dt; if (k.teet < Teet - .10f && Vector2.Dot(i.m, -k.brink) > .45f) { k.held += dt; if (k.held > .13f) { k.teet = 0; k.calm = 1.4f; k.rec = .08f; k.p -= k.brink * .16f; E("버팀", k); return; } } if (k.teet <= 0) Out(k, "금 밟음", k.by); return; }
        // 밀리는 중. 여기서는 금을 넘어갈 수 있음
        if (k.sT > 0)
        {
            float u0 = 1 - k.sT / SlideT; k.sT = Mathf.Max(0, k.sT - dt); float u1 = 1 - k.sT / SlideT, d = (1 - u0) * (1 - u0) - (1 - u1) * (1 - u1); var to = k.p + k.slide * d; if (Mathf.Abs(to.x) > WX || to.y < WY0 || to.y > WY1) { k.sT = 0; return; }
            if (!Ok(k, to)) { float over = k.slide.magnitude * (1 - u0) * (1 - u0); if (over < Save && k.calm <= 0) { k.sT = 0; k.teet = Teet; k.held = 0; k.brink = k.slide.normalized; E("휘청", k, k.by); } else { k.p = to; Out(k, k.atk && !k.inn ? "금 넘음" : "밀려남", k.by); } return; }
            k.p = to; if (k.sT <= 0) k.rec = Mathf.Max(k.rec, k.atk && one ? .14f : .20f); return;
        }
        if (k.rec > 0) k.rec -= dt;

        // 손 뻗기
        if (k.act is A.Push or A.Pull)
        {
            float T = (k.act == A.Push ? PushT : PullT) * k.slow; k.t += dt; if (k.foe != null && !k.foe.dead) { var f = k.foe.p - k.p; if (f.sqrMagnitude > .01f) k.face = f.normalized; if (k.act == A.Push && !k.air) Move(k, k.face * dt * 1.5f); } if (i.m.sqrMagnitude > .1f) k.dir = i.m.normalized;
            if (k.t >= T) { Strike(k); k.act = A.None; } if (k.air) Fly(k, i, dt, one); return;
        }
        if (k.act == A.Dodge) { k.t += dt; Move(k, k.dir * DodgeL / DodgeT * dt * (k.t < DodgeT * .7f ? 1.15f : .65f)); if (k.t >= DodgeT) { k.act = A.None; k.rec = .07f; } return; }
        if (k.air) { Fly(k, i, dt, one); if ((i.push || i.pull) && k.rec <= 0) Grab(k, i); return; }
        if (k.rec > 0) return;
        if (i.push || i.pull) { Grab(k, i); return; }
        if (one) { k.rest -= dt; if (k.rest > 0) return; if (i.jump && i.m.sqrMagnitude > .05f) { Hop(k, i.m.normalized, true); return; } if (m > .25f) Hop(k, i.m, false); return; }
        if (i.jump && k.cool <= 0 && m > .25f) { k.act = A.Dodge; k.t = 0; k.dir = i.m.normalized; k.inv = .22f; k.cool = DodgeC; k.face = k.dir; E("비킴", k); return; }
        k.high = 0; var w = i.m * Two; var v = Vector2.MoveTowards(k.v.magnitude > Two + .5f ? k.v.normalized * Two : k.v, w, 30 * dt); Move(k, v * dt); if (m > .2f) k.face = i.m.normalized;
    }
    void Hop(P k, Vector2 d, bool big) { k.air = true; k.big = big; k.airU = 0; k.dir = d * (big ? LeapL : HopL * Mathf.Lerp(.55f, 1, d.magnitude)) * (k.leg < .28f ? .85f : 1); k.face = d.normalized; if (big) k.leg -= .035f; E(big ? "크게" : "콩", k); }
    void Fly(P k, In i, float dt, bool one) { float T = k.big ? LeapT : HopT; k.airU += dt / T; if (!k.big && i.m.sqrMagnitude > .06f) k.dir = Vector2.MoveTowards(k.dir, i.m.normalized * k.dir.magnitude, 5 * dt); Move(k, k.dir * dt / T); k.high = Mathf.Max(0, 4 * k.airU * (1 - k.airU)) * (k.big ? .26f : .09f); if (k.airU >= 1) { k.air = false; k.high = 0; k.rest = k.big ? LeapR : HopR; E("쿵", k, null, k.big ? 1 : 0); } }

    // ── 밀고 당기기 ──
    public static bool Safe(P k) => k.atk && InH(k.p);
    public P Near(P k, Vector2 to, float far) { P best = null; float top = 1e9f; foreach (var q in all) { if (q.dead || q.team == k.team || Safe(q)) continue; var d = q.p - k.p; float g = d.magnitude; if (g > far || g > .4f && to.sqrMagnitude > .01f && Vector2.Dot(d / g, to.normalized) < -.35f) continue; float s = g - (to.sqrMagnitude > .01f ? Vector2.Dot(d / Mathf.Max(g, .01f), to.normalized) * .5f : 0); if (s < top) { top = s; best = q; } } return best; }
    void Grab(P k, In i) { if (Safe(k)) return; k.act = i.push ? A.Push : A.Pull; k.t = 0; var to = i.m.sqrMagnitude > .1f ? i.m.normalized : k.face; k.foe = Near(k, i.pull ? k.face : to, Reach + .55f) ?? Near(k, Vector2.zero, Reach); k.dir = Vector2.zero; if (k.foe == null) k.face = to; E(i.push ? "밀려고" : "당기려고", k, k.foe); }
    // 어디로 밀리나. 곧장이 기본이고, 누르고 있는 쪽으로 38도까지 틀 수 있음
    public static Vector2 Aim(Vector2 to, Vector2 want) { if (want.sqrMagnitude < .1f) return to; float a = Vector2.SignedAngle(to, want); return Mathf.Abs(a) > 110 ? to : Rot(to, Mathf.Clamp(a, -38, 38)); }
    public float Power(P k, P q, A a, Vector2 d) { float n = a == A.Push ? Slide : Mathf.Min((q.p - k.p).magnitude, Reach) + .62f; if (One(k)) n *= .68f; if (One(q)) n *= 1.10f; if (q.air && q.big) n *= 1.15f; float go = Vector2.Dot(q.v, d); if (go > 1.5f) n *= 1.14f; return n; }
    void Strike(P k)
    {
        var q = k.foe; var f = q == null ? k.face : (q.p - k.p); float g = f.magnitude; if (q == null || q.dead || Safe(q) || Safe(k) || g > Reach || q.inv > 0) { k.rec = MissR + (k.act == A.Pull ? .20f : 0); E("헛손", k, q); if (q != null && q.inv > 0) k.rec += .16f; k.slide = k.face * (One(k) ? .30f : .46f); k.by = null; k.sT = SlideT; return; }
        f /= Mathf.Max(g, .01f); var d = k.act == A.Push ? Aim(f, k.dir) : Aim(-f, k.dir); k.rec = HitR; if (!k.air) k.v = Vector2.zero;
        // 둘이 같이 내밀면 둘 다 튕김
        if (k.act == A.Push && q.act == A.Push && q.foe == k && q.t > PushT * q.slow - .05f) { Shove(q, k, f * .7f); Shove(k, q, -f * .7f); q.act = A.None; E("쾅", k, q); return; }
        E(k.act == A.Push ? "밀침" : "당김", k, q, Power(k, q, k.act, d)); if (q.teet > 0) { q.p += d * .3f; Out(q, "밀려남", k); return; } Shove(q, k, d * Power(k, q, k.act, d));
    }
    void Shove(P q, P by, Vector2 s) { q.act = A.None; q.slide = s; q.sT = SlideT; q.by = by; q.air = false; q.high = 0; q.rest = 0; q.hurt = .8f; if (One(q)) q.leg -= .05f; q.face = by != null && (by.p - q.p).sqrMagnitude > .01f ? (by.p - q.p).normalized : q.face; }
    void Out(P k, string why, P by) { if (k.dead) return; k.dead = true; k.why = why; k.by = by; k.act = A.None; k.air = false; k.high = 0; k.teet = 0; E("죽음", k, by); }

    // 허리를 가로질렀나, 문으로 들어갔나, 만세인가
    void Where(P k)
    {
        if (!k.atk) return; if (!k.inn)
        {
            if (InW(k.p)) { if (k.enter == 0) k.enter = Mathf.Sign(k.was.x); } else { if (k.enter != 0 && Mathf.Abs(k.p.x) >= S && Mathf.Sign(k.p.x) != k.enter && !k.up) { k.up = true; k.air = false; k.high = 0; k.leg = 1; E("암행어사", k); } k.enter = 0; }
            if (Mathf.Abs(k.p.x) < Gate && k.p.y > .13f && k.p.y < .9f) { k.inn = true; E("들어감", k); }
        }
        else if (k.p.y < -.05f) { k.inn = false; E("도로 나옴", k); }
        else if (InT(k.p) && InH(k.p) && k.sT <= 0 && k.teet <= 0) { won = k.team; hero = k; E("만세", k); }
    }
}
