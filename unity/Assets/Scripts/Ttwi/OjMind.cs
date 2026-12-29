using System.Collections.Generic;
using UnityEngine;

// 오징어 애들 머리. 사람이랑 똑같이 누르는 것(In)만 내놓음. 보는 건 조금 늦은 모습이라 속일 수 있음
public partial class OjRule
{
    // h는 0(만만함)~1(잘함). 애마다 따로
    public readonly float[] h = { .5f, .5f, .5f, .5f, .5f, .5f }; public float call; public int callTeam = -1; public bool alone; float swung;      // call은 "지금!" 한 뒤 남은 초
    public class Mind { public float t, side, wait, nerve, itch, feint, turn; public P mark; public Vector2 post, go; public bool tired, cross, rush, dodge; public int seen = -1; }
    const int Back = 40; readonly Vector2[,] old = new Vector2[6, Back]; int head; void Remember() { head = (head + 1) % Back; for (int i = 0; i < 6; i++) old[i, head] = all[i].p; }
    float Lag(P k) => Mathf.Lerp(.30f, .13f, h[k.id]);
    Vector2 See(P k, P q) { int n = Mathf.Min(Back - 1, (int)(Lag(k) * 60)); return old[q.id, (head - n + Back) % Back]; }
    public void Call(int team) { callTeam = team; call = 2.6f; }

    // 이 애는 머리로 움직임. 사람이 잡은 애만 빼고 부름
    public In Think(P k, float dt)
    {
        var o = new In(); if (k.dead || won >= 0) return o; var m = k.mind; m.t += dt; float H_ = h[k.id]; k.slow = Mathf.Lerp(2.1f, 1.35f, H_);      // 사람보다 손이 느림. 어깨가 빠지는 게 보이고 나서 나옴
        if (k.teet > 0) { if (m.wait <= 0) m.wait = R() < Mathf.Lerp(.25f, .62f, H_) ? 1 : 2; if (m.wait == 1 && k.teet < Teet - .22f) o.m = -k.brink; return o; } m.wait = 0;
        return k.atk ? Attack(k, dt) : Guard(k, dt);
    }
    // 한 번 밀거나 당기면 금 밖으로 나가나. 제일 잘 나가는 쪽을 고름
    float Kill(P k, P q, Vector2 at, A a, out Vector2 want)
    {
        var f = (at - k.p).normalized; if (a == A.Pull) f = -f; float best = -9; want = f; for (int s = -1; s < 2; s++) { var d = Rot(f, s * 36); float n = Power(k, q, a, d), e = Edge(q, at, d, n + .6f), v = n - e; if (v > best) { best = v; want = d; } } return best;
    }
    // 옆에서 나한테 손을 뻗는 애가 있으면 솜씨만큼 비킴
    bool Duck(P k, ref In o) { var m = k.mind; foreach (var q in all) if (!q.dead && q.team != k.team && q.foe == k && q.act is A.Push or A.Pull && q.team != k.team && !q.dead && q.foe == k) { if (m.seen != q.id) { m.seen = q.id; m.dodge = R() < (One(k) ? Mathf.Lerp(.25f, .80f, h[k.id]) : Mathf.Lerp(.05f, .55f, h[k.id])); } if (m.dodge && One(k) && !InW(k.p) && !k.air && q.t > Lag(k) * .6f) { var f = (k.p - q.p).normalized; f = (f + new Vector2(m.side, 0) * .6f).normalized; o.m = f; m.itch = Mathf.Max(m.itch, .1f); return true; } if (m.dodge && q.t > .10f && !One(k) && k.cool <= 0) { var f = (k.p - q.p).normalized; var a = new Vector2(-f.y, f.x); if (Edge(k, k.p, a, 1.6f) < Edge(k, k.p, -a, 1.6f)) a = -a; o.m = a; o.jump = true; m.dodge = false; return true; } return false; } m.seen = -1; return false; }

    // ── 막기 ── 허리랑 문이랑 안에 들어온 애. 급한 데부터 나눠 맡음
    float Danger(P k, P q) { var p = See(k, q); if (Safe(q)) return .2f; if (q.inn) return 20 + p.y; if (InW(p)) return q.up ? 1 : 12; bool d = InD(p) || Mouth(p); if (d) return q.up ? 7 : 5; float w = !q.up ? Mathf.Clamp01((4.6f - Mathf.Abs(p.x)) / 2.4f) * Mathf.Clamp01((2.4f - Mathf.Abs(p.y - Mid)) / 1.4f) * 6 : 0, g = Mathf.Clamp01((4.2f - (p - D).magnitude) / 3) * (q.up ? 5 : 3); return .5f + Mathf.Max(w, g); }
    In Guard(P k, float dt)
    {
        var o = new In(); var m = k.mind; float H_ = h[k.id]; if (Duck(k, ref o)) return o; m.itch -= dt; m.turn -= dt;
        if (m.turn <= 0 || m.mark != null && m.mark.dead)
        {
            // 셋이 급한 순서대로 하나씩 가까운 애가 맡음
            m.turn = Mathf.Lerp(.34f, .16f, H_) * R(.7f, 1.3f); var free = new List<P>(); foreach (var q in all) if (!q.dead && !q.atk && (q == k || q != human)) free.Add(q); var foes = new List<P>(); foreach (var q in all) if (!q.dead && q.atk) foes.Add(q); foes.Sort((a, b) => Danger(k, b).CompareTo(Danger(k, a))); m.mark = null; m.post = Vector2.zero;
            foreach (var q in foes) { if (free.Count == 0) break; if (Danger(k, q) < 1.2f) break; var at = Spot(k, q); P b = null; float t = 1e9f; foreach (var f in free) { float g = (f.p - at).magnitude; if (g < t) { t = g; b = f; } } free.Remove(b); if (b == k) { m.mark = q; break; } }
            if (m.mark == null) { int n = free.IndexOf(k); m.post = n <= 0 ? new Vector2(0, Mid) : n == 1 ? new Vector2(0, 1.6f) : new Vector2(0, 8.2f); bool W_ = false, D_ = false; foreach (var f in all) if (!f.dead && !f.atk && f != k && f != human && f.mind.mark != null) { if (f.p.y > 3.6f && f.p.y < 6.6f) W_ = true; if (f.p.y < 2.6f) D_ = true; } if (W_ && !D_) m.post = new Vector2(0, 1.6f); else if (D_ && !W_) m.post = new Vector2(0, Mid); else if (W_ && D_) m.post = new Vector2(0, 3.4f); }
        }
        var to = m.mark != null ? Spot(k, m.mark) : m.post; var go = to - k.p; if (go.magnitude > .12f) o.m = go / Mathf.Max(go.magnitude, .5f); if (!k.Free || m.itch > 0) return o;
        // 손 닿으면 뻗음. 밖으로 나가게 할 수 있을 때 더. 성급하면 속는 척에 헛손질
        P foe = null; float near = 9; foreach (var q in all) if (!q.dead && q.atk && !Safe(q)) { float g = (See(k, q) - k.p).magnitude; if (g < near) { near = g; foe = q; } } if (foe == null) return o; var at_ = See(k, foe); bool hot = foe.inn || InW(at_) && !foe.up; float reach = Reach - .06f + (hot ? .12f : 0); if (near > reach) return o; if (!Ok(foe, at_)) return o;
        float kp = Kill(k, foe, at_, A.Push, out var dp), kq = Kill(k, foe, at_, A.Pull, out var dq); bool pull = kq > kp + .1f; float win = Mathf.Max(kp, kq); if (win < -.1f && !hot) { m.itch = .12f; return o; }      // 밀어 봐야 밖에 있는 애는 안 죽음
        float eager = (win > .1f ? Mathf.Lerp(5, 11, H_) : foe.inn ? 4 : 2.2f) * dt; if (R() > eager) return o; o.push = !pull; o.pull = pull; o.m = pull ? dq : dp; m.go = o.m; m.itch = R(.35f, .75f) * Mathf.Lerp(1.3f, .8f, H_); return o;
    }
    // 그 애를 막으려면 설 자리
    Vector2 Spot(P k, P q)
    {
        var p = See(k, q); if (q.inn) { var goal = new Vector2(0, 9.4f); var d = (goal - p).normalized; float g = (p - k.p).magnitude; bool past = k.p.y < p.y - .1f; var a = p + d * (past ? 1.0f : Mathf.Min(.75f, g * .6f)); float w = a.y < Y2 ? S - .55f : Mathf.Max(.12f, Half(a.y) - .5f); return new Vector2(Mathf.Clamp(a.x, -w, w), Mathf.Clamp(a.y, .6f, 9.2f)); }
        if (InW(p)) return new Vector2(Mathf.Clamp(p.x + (q.enter != 0 ? -q.enter : 0) * .75f, -1.4f, 1.4f), Mathf.Clamp(p.y, Y1 + .2f, Y2 - .2f)); if (InD(p) || (p - D).magnitude < 2.4f) return new Vector2(Mathf.Clamp(p.x * .7f, -.7f, .7f), Mathf.Clamp(1.25f - Mathf.Clamp01(p.y + 1) * .3f, .8f, 1.4f)); return new Vector2(Mathf.Sign(p.x) * Mathf.Lerp(.35f, 1.15f, Mathf.Clamp01((4 - Mathf.Abs(p.x)) / 1.6f)), Mathf.Clamp(p.y, Y1 + .35f, Y2 - .35f));
    }

    // ── 뚫기 ── 허리 앞에서 건널 듯 말 듯, 틈이 나면 건넘. 두 발이 되면 문으로 모여서 같이 들어감
    In Attack(P k, float dt)
    {
        var o = new In(); var m = k.mind; float H_ = h[k.id]; if (m.side == 0) { m.side = k.p.x > .3f ? 1 : k.p.x < -.3f ? -1 : R() < .5f ? 1 : -1; m.nerve = R(-.5f, .4f); } bool go = callTeam == k.team && call > 0; int mates = 0; foreach (var q in all) if (!q.dead && q.atk && q != k) mates++; m.nerve += dt * (mates == 0 ? .13f : 0) + dt * (go ? .5f : .045f);
        if (k.inn) return Rush(k, dt); if (Duck(k, ref o)) return o; m.itch -= dt;
        // 다리가 풀리면 쉬러 감
        float rest = One(k) ? k.leg * LegT : 99; if (One(k) && rest < 5.2f) m.tired = true; else if (!One(k) && k.leg > .9f) m.tired = false; if (!k.up && !InW(k.p) && m.tired && !m.rush && left > 15) { if (!One(k)) return o; var a = Around(k, k.p.y > 3.5f ? H : D); o.m = a; return o; }
        if (InW(k.p) && !k.up) { return Cross(k, ref o); }
        int watch = 0, went = 0; foreach (var q in all) if (!q.dead) { if (!q.atk && See(k, q).y < 3.2f) watch++; if (q.atk && q != k && q.mind.rush && !q.up) went++; } if (!m.rush && watch == 0 && went == 0 && now > 5 && R() < dt * .35f) m.rush = true; bool door = k.up || m.rush || left < 15 || m.nerve > 1.7f; if (door)
        {
            if (!InD(k.p) && !Mouth(k.p)) { m.cross = false; o.m = Around(k, D); return o; }
            // 문 앞. 같이 들어갈 애를 기다리거나 틈을 봄
            int ready = 0, alive = 0; foreach (var q in all) if (!q.dead && q.atk) { alive++; if (InD(q.p) || q.inn) ready++; } float open = Open(k); bool in_ = false; foreach (var q in all) if (!q.dead && q.inn) in_ = true; m.feint -= dt; if (m.feint < 0) { m.feint = R(.35f, .9f); m.post = new Vector2(R(-.8f, .8f), R(-1.3f, -.35f)); }
            if (m.cross || in_ || go || open > 1.25f || ready >= Mathf.Min(2, alive) && R() < dt * 1.6f || left < 13 || alive == 1 && R() < dt * .8f || R() < dt * .16f) { m.rush = m.cross = true; float x = 0, best = -1; for (float s = -.55f; s < .6f; s += .275f) { float c = 9; foreach (var q in all) if (!q.dead && !q.atk) c = Mathf.Min(c, (See(k, q) - new Vector2(s, .6f)).magnitude); if (c > best) { best = c; x = s; } } var g = new Vector2(x, Mathf.Abs(k.p.x - x) > .25f && k.p.y < -.3f ? -.3f : .8f) - k.p; o.m = g.normalized; if (g.y > .6f && !One(k) && best < 1.3f && k.p.y > -.2f && R() < H_) o.jump = true; return o; }
            // 문 앞에 바짝 붙은 수비는 당겨 봄
            if (m.itch < 0) foreach (var q in all) if (!q.dead && !q.atk && (See(k, q) - k.p).magnitude < Reach - .05f && Kill(k, q, See(k, q), A.Pull, out var w) > .1f && R() < dt * Mathf.Lerp(1, 3, H_)) { o.pull = true; o.m = w; m.itch = R(.6f, 1.3f); return o; }
            var st = m.post - k.p; if (st.magnitude > .2f) o.m = st.normalized * .6f; return o;
        }
        // 허리 옆에서 어른거림
        var stand = new Vector2(m.side * (S + .85f), Mid); var e = stand - k.p; if (e.magnitude > 1.3f) { o.m = Around(k, stand); return o; }
        float gap = 9; bool busy = false; foreach (var q in all) if (!q.dead && !q.atk) { var p = See(k, q); float g = Mathf.Abs(p.y - Mid) > 2.4f ? 9 : Mathf.Max(0, Mathf.Abs(p.y - Mid) - .8f) + Mathf.Max(0, 1.5f - p.x * m.side) * .8f; if (q.rec > .15f || q.sT > 0) { g += 1.2f; if ((p - k.p).magnitude < 2.2f) busy = true; } gap = Mathf.Min(gap, g); }
        float need = Mathf.Lerp(2.8f, 1.2f, Mathf.Clamp01(m.nerve)) - (go ? .8f : 0); if (gap > need && (busy || R() < dt * (go ? 6 : 2.2f))) { m.cross = true; o.m = new Vector2(-m.side, Mathf.Clamp((Mid - k.p.y) * .5f, -.4f, .4f)).normalized; o.jump = R() < .6f; return o; }
        m.feint -= dt; if (m.feint < 0) { m.feint = R(.30f, .8f); m.go = R() < .55f ? new Vector2(m.side * (S + R(-.35f, .25f)), Mid + R(-.4f, .4f)) : new Vector2(m.side * (S + R(.7f, 1.4f)), Mid + R(-.7f, .7f)); if (R() < .07f) m.side = -m.side; }
        // 옆에 가까이 선 수비를 당겨서 끌어냄
        if (m.itch < 0) foreach (var q in all) if (!q.dead && !q.atk && (See(k, q) - k.p).magnitude < Reach - .05f && Kill(k, q, See(k, q), A.Pull, out var w) > .05f && R() < dt * Mathf.Lerp(1, 4, H_)) { o.pull = true; o.m = w; m.itch = R(.6f, 1.2f); return o; }
        e = m.go - k.p; if (e.magnitude > .3f) o.m = e.normalized * Mathf.Clamp(e.magnitude, .3f, 1); return o;
    }
    In Cross(P k, ref In o)
    {
        var m = k.mind; float s = k.enter != 0 ? k.enter : m.side; P b = null; float g = 9; foreach (var q in all) if (!q.dead && !q.atk) { var p = See(k, q); float d = (p - k.p).magnitude; if (d < g) { g = d; b = q; } } bool ahead = b != null && (See(k, b).x - k.p.x) * -s > -.1f;
        // 앞이 막히고 아직 안 깊으면 도로 나옴. 아니면 빈 쪽으로 틀어서 뜀
        if (!m.cross && k.p.x * s > .9f) { if (g < 1.5f) { o.m = new Vector2(s, 0); return o; } m.cross = g > 1.7f && R() < .3f; if (!m.cross) { o.m = new Vector2(s, 0); return o; } } if (k.p.x * s > 1.1f && ahead && g < 1.3f && b.rec <= 0 && m.nerve < 1.2f) { m.cross = false; o.m = new Vector2(s, 0); return o; }
        float y = Mid; if (ahead && g < 1.6f) y = See(k, b).y > Mid ? Y1 + .3f : Y2 - .3f; o.m = new Vector2(-s, Mathf.Clamp((y - k.p.y) * 1.2f, -.7f, .7f)).normalized; o.jump = Mathf.Abs(y - k.p.y) < .5f && (g > 1.2f || !ahead || b.rec > .1f); if (!InW(k.p)) m.cross = false; return o;
    }
    float Open(P k) { float g = 9; foreach (var q in all) if (!q.dead && !q.atk) g = Mathf.Min(g, (See(k, q) - new Vector2(0, .7f)).magnitude); return g; }
    // 밖으로 돌아서 가기
    Vector2 Around(P k, Vector2 to)
    {
        var p = k.p; float s = p.x >= 0 ? 1 : -1; if (k.mind.side != 0 && Mathf.Abs(p.x) < .4f) s = k.mind.side; Vector2 w; if (to.y > Apex - 1) { if (p.y < Y2 + .1f && Mathf.Abs(p.x) < Base + .4f) w = new Vector2(s * (Base + .6f), p.y + .6f); else w = p.y < 9 && Mathf.Abs(p.x) < Half(p.y) + .5f ? new Vector2(s * (Half(p.y) + 1), p.y + 1) : H + new Vector2(s * .7f, 0); if (p.y < Y2) w.y = Y2 + .6f; }
        else if (p.y > Y2 - .2f) { float out_ = Half(Mathf.Max(Y2, p.y - 1)) + .55f; w = p.y > 9.6f && Mathf.Abs(p.x) < 1.5f ? new Vector2(s * 2.1f, p.y - .7f) : new Vector2(s * Mathf.Min(out_, Base + .5f), p.y - 1); }
        else if (to.y < 0 && p.y > -.4f) w = new Vector2(s * (S + 1.0f), Mathf.Max(-.8f, p.y - 1)); else w = to; if ((w - p).magnitude < .05f) return Vector2.zero; return (w - p).normalized;
    }
    // 안에 들어왔음. 머리까지 곧장. 막으면 돌아가고, 금 가까이 선 수비는 밀어냄
    In Rush(P k, float dt)
    {
        var o = new In(); var m = k.mind; float H_ = h[k.id]; if (Duck(k, ref o)) return o; m.itch -= dt; var goal = new Vector2(0, 10.2f); P b = null; float g = 9; foreach (var q in all) if (!q.dead && !q.atk) { float d = (See(k, q) - k.p).magnitude; if (d < g && See(k, q).y > k.p.y - .5f) { g = d; b = q; } }
        if (b != null && g < Reach - .05f && k.Free && m.itch < 0) { var p = See(k, b); float kp = Kill(k, b, p, A.Push, out var dp), kq = Kill(k, b, p, A.Pull, out var dq); if (R() < dt * (Mathf.Max(kp, kq) > 0 ? Mathf.Lerp(3, 9, H_) : 2)) { bool pull = kq > kp + .1f || Mathf.Max(kp, kq) <= 0 && R() < .5f; o.push = !pull; o.pull = pull; o.m = pull ? dq : dp; m.itch = R(.4f, .8f); return o; } }
        float top = -99; for (int i = 0; i < 16; i++) { float a = i * 22.5f * Mathf.Deg2Rad; var v = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); var e = k.p + v * .8f; if (!Ok(k, e) || !Ok(k, k.p + v * .4f)) continue; float s = Vector2.Dot(v, (goal - k.p).normalized) * 1.5f; foreach (var q in all) if (!q.dead && !q.atk) { var p = See(k, q); float d = (p - e).magnitude; s -= Mathf.Clamp01((1.35f - d) / .9f) * (q.rec > .1f || q.sT > 0 ? .5f : 1.8f); } s -= Mathf.Clamp01((.45f - Edge(k, e, Vector2.right * Mathf.Sign(e.x + .001f), .6f)) / .4f) * .4f; if (s > top) { top = s; m.go = v; } }
        o.m = m.go; if (b != null && g < 1.35f && k.cool <= 0 && !One(k) && R() < dt * Mathf.Lerp(.5f, 3, H_)) o.jump = true; if (One(k) && g > 1.6f) o.jump = true; return o;
    }
}
