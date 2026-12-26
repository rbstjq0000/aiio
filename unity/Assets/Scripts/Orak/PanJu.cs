using System.Collections.Generic;
using UnityEngine;

// 「무쇠주먹 98」. 주먹은 빠르고 발은 길고, 막으면 붙어서 메치고, 숙여 막으면 뛰어서 찍음. 아래, 앞, 주먹은 불주먹
public class PanJu : Pan
{
    public PanJu(int s) : base(s) { } public override int Title => 1; public override string[] Keys => new[] { "A D", "걷기·뒤로 막기", "W S", "뛰기·숙이기", "Space", "주먹", "Q", "발" }; protected override float Beat => .11f; float hard = .2f; public override float Hard { get => hard; set => hard = value; }
    protected override int[] Tune => tune_; static readonly int[] tune_ = { 52, 52, 64, 52, 62, 52, 60, 59, 52, 52, 64, 52, 67, 66, 64, 62, 50, 50, 62, 50, 60, 50, 59, 57, 48, 48, 60, 48, 47, 59, 62, 66 };
    enum A { Free, Jab, Kick, Low, Air, Fire, Throw, Hurt, Block, Down, Win }
    // 준비, 맞는 때, 거두기, 닿는 거리, 아픈 정도, 비틀거림, 밀림
    static readonly float[][] Mv = { null, new[] { .06f, .07f, .11f, 30, 6, .24f, 40 }, new[] { .13f, .09f, .20f, 40, 11, .30f, 78 }, new[] { .13f, .09f, .24f, 38, 8, .45f, 60 }, new[] { .07f, .40f, .06f, 30, 11, .30f, 56 }, new[] { .20f, .05f, .32f, 0, 0, 0, 0 }, new[] { .08f, .06f, .40f, 20, 15, .8f, 90 } };
    class Man { public float x, y, vx, vy, hp, tm, push, stun, back; public int face, wins, combo; public A act; public bool low, guard, done, air; public readonly float[] pose = new float[12]; public float[] want = new float[12]; public Color32 c, c2, hair; public float down, fwd; public int hits; } class Ball { public float x, y; public int d; public Man by; public bool dead; public float t; }
    readonly Man p = new Man(), q = new Man(); readonly List<Ball> balls = new List<Ball>(); float clock, intro, end, stop, ai, think, combo; int round, comboN, foes; bool aiGuard, aiLow; string word; In plan;

    protected override void Reset() { round = 0; p.wins = q.wins = 0; foes = 0; hard = mode == Mode.Demo ? .5f : hard; Set(); }
    void Set()
    {
        round++; foreach (var m in new[] { p, q }) { m.x = m == p ? 78 : 178; m.y = m.vx = m.vy = m.push = m.stun = 0; m.hp = 100; m.face = m == p ? 1 : -1; m.act = A.Free; m.air = m.low = m.guard = false; m.down = m.fwd = 9; m.hits = 0; } p.c = C(244, 240, 228); p.c2 = C(40, 40, 60); p.hair = C(30, 22, 22); var cs = new[] { C(46, 84, 200), C(40, 150, 90), C(150, 60, 170), C(200, 120, 30) }; q.c = cs[foes % 4]; q.c2 = C(30, 24, 40); q.hair = foes % 2 == 0 ? C(200, 60, 40) : C(230, 200, 90);
        balls.Clear(); clock = 60; intro = 1.5f; end = 0; word = "r" + Mathf.Min(3, round); comboN = 0;
    }
    protected override In Auto() => Brain(p, q, ref think2, ref plan2, .55f); float think2; In plan2;

    // 컴퓨터. 솜씨(k)가 좋을수록 빨리 보고 막음
    In Brain(Man m, Man o, ref float wait, ref In i, float k)
    {
        wait -= .016f; i.ad = i.bd = false; float d = Mathf.Abs(o.x - m.x), s = Mathf.Sign(o.x - m.x); if (wait > 0) return i; i = new In(); wait = Mathf.Lerp(.30f, .10f, k) * R(.7f, 1.4f);
        foreach (var b in balls) if (b.by != m && Mathf.Abs(b.x - m.x) < 60 && Mathf.Sign(m.x - b.x) == b.d) { if (Odds(.3f + k * .6f)) { if (Odds(.6f)) i.move = new Vector2(s * .8f, 1); else i.move = new Vector2(-s, 0); wait = .3f; return i; } }
        bool hit = o.act >= A.Jab && o.act <= A.Air && d < 52; if (hit && Odds(.22f + k * .62f)) { i.move = new Vector2(-s, o.act == A.Low ? -1 : 0); wait = .26f; return i; }
        if (m.act != A.Free) return i; if (d > 90) { if (Odds(.10f + k * .18f)) { m.down = m.fwd = 0; i.ad = true; } else i.move = new Vector2(Odds(.8f) ? s : -s, Odds(.12f) ? 1 : 0); }
        else if (d > 42) { float r = R(0, 1); if (r < .45f) i.move.x = s; else if (r < .60f) i.move.x = -s; else if (r < .75f) i.move = new Vector2(s, 1); else i.bd = d < 58; }
        else { float r = R(0, 1); if (o.guard && r < .30f + k * .3f) { if (o.low) i.move = new Vector2(s * .3f, 1); else { i.move.x = s; i.ad = d < 24; if (d >= 24) wait = .05f; } } else if (r < .40f) i.ad = true; else if (r < .58f) i.bd = true; else if (r < .72f) { i.move.y = -1; i.bd = true; } else if (r < .72f + .12f * (1 - k)) wait += .2f; else i.move = new Vector2(-s, Odds(.4f) ? -1 : 0); }
        if (m.air && m.vy > -40 && d < 44) i.bd = true; return i;
    }

    protected override void Run(float dt, In i)
    {
        Bits(dt, 120); if (stop > 0) { stop -= dt; return; } if (intro > 0) { intro -= dt; if (intro < .5f && word != "fight") { word = "fight"; bip(700, 1100, .2f, .25f); } i = new In(); }
        if (end > 0) { end -= dt; i = new In(); if (end <= 0) { if (p.wins == 2) { foes++; score += 2000; hard = Mathf.Min(1, hard + .16f); if (foes >= 5) { End(true); return; } feel("이김"); round = 0; p.wins = q.wins = 0; Set(); return; } if (q.wins == 2) { hard = Mathf.Max(.05f, hard - .06f); End(false); return; } Set(); return; } }
        var j = intro > 0 || end > 0 ? new In() : Brain(q, p, ref think, ref plan, hard); if (intro <= 0 && end <= 0) clock -= dt; Move(p, q, i, dt); Move(q, p, j, dt);
        float gap = Mathf.Abs(p.x - q.x); if (gap < 17 && Mathf.Abs(p.y - q.y) < 30) { float s = p.x < q.x || p.x == q.x && p.face > 0 ? 1 : -1, e = (17 - gap) * .5f; p.x -= e * s; q.x += e * s; } p.x = Mathf.Clamp(p.x, 16, W - 16); q.x = Mathf.Clamp(q.x, 16, W - 16);
        for (int n = balls.Count - 1; n >= 0; n--) { var b = balls[n]; b.t += dt; b.x += b.d * 150 * dt; var o = b.by == p ? q : p; foreach (var c in balls) if (c != b && c.by != b.by && Mathf.Abs(c.x - b.x) < 10) { b.dead = c.dead = true; Burst(b.x, b.y, 20, Y_, 80); } if (!b.dead && Mathf.Abs(o.x - b.x) < 12 && o.y < 30 && o.act != A.Down) { b.dead = true; Struck(b.by, o, 13, .4f, 90, A.Fire); } if (b.dead || b.x < -10 || b.x > W + 10) balls.RemoveAt(n); }
        combo -= dt; if (end <= 0 && intro <= 0 && (p.hp <= 0 || q.hp <= 0 || clock <= 0)) { bool win = p.hp > q.hp, even = Mathf.Abs(p.hp - q.hp) < .1f; if (even) { p.wins = Mathf.Min(1, p.wins + 1); q.wins = Mathf.Min(1, q.wins + 1); } else { (win ? p : q).wins++; if (win) score += 500 + (int)p.hp * 10 + (int)clock * 5; } word = p.hp <= 0 || q.hp <= 0 ? "ko" : win ? "win" : even ? "draw" : "lose"; end = 2.2f; var v = win ? p : q; if (!even) v.act = A.Win; bip(300, 60, .5f, .3f); }
    }

    void Move(Man m, Man o, In i, float dt)
    {
        float s = Mathf.Sign(o.x - m.x); m.tm += dt; m.down += dt; m.fwd += dt; bool lowNow = i.move.y < -.4f; if (lowNow) m.down = 0; if (i.move.x * m.face > .4f && m.down < .35f && !lowNow) m.fwd = 0; m.push = Mathf.MoveTowards(m.push, 0, 260 * dt); m.x += m.push * dt;
        if (m.air) { m.vy -= 520 * dt; m.y += m.vy * dt; m.x += m.vx * dt; if (m.y <= 0) { m.y = 0; m.air = false; if (m.act == A.Air) { m.act = A.Free; m.tm = 0; } if (m.act == A.Down) { m.tm = 0; shake = .15f; bip(120, 50, .12f, .25f); } } }
        if (m.act == A.Down) { if (!m.air && m.tm > .55f && m.hp > 0) { m.act = A.Free; m.tm = 0; m.hits = 0; } Posed(m, dt); return; }
        if (m.act == A.Hurt || m.act == A.Block) { if (m.tm > m.stun) { m.act = A.Free; m.hits = 0; } else { m.guard = m.act == A.Block; Posed(m, dt); return; } }
        if (m.act == A.Win) { Posed(m, dt); return; }
        if (m.act == A.Free)
        {
            if (!m.air) m.face = (int)s; m.guard = !m.air && i.move.x * m.face < -.3f; m.low = !m.air && lowNow;
            if (i.ad && !m.air && m.down < .5f && m.fwd < .28f && !balls.Exists(b => b.by == m)) { Do(m, A.Fire); m.down = m.fwd = 9; } else if (i.ad && !m.air && Mathf.Abs(o.x - m.x) < 24 && i.move.x * m.face > .3f && !o.air && o.act != A.Down) Do(m, A.Throw); else if (i.ad) Do(m, m.air ? A.Air : A.Jab); else if (i.bd) Do(m, m.air ? A.Air : m.low ? A.Low : A.Kick);
            else if (!m.air) { if (i.move.y > .4f) { m.air = true; m.vy = 205; m.vx = i.move.x * 84; bip(300, 600, .08f, .08f); } else if (!m.low) m.x += i.move.x * (i.move.x * m.face > 0 ? 78 : 58) * dt; }
        }
        if (m.act >= A.Jab && m.act <= A.Throw)
        {
            var v = Mv[(int)m.act]; if (m.act == A.Kick && m.tm < v[0]) m.x += m.face * 40 * dt;
            if (m.act == A.Fire) { if (m.tm > v[0] && !m.done) { m.done = true; balls.Add(new Ball { x = m.x + m.face * 18, y = 27, d = m.face, by = m }); bip(180, 900, .25f, .25f); if (m == p && mode == Mode.Play) { Pop(m.x, 90, "fire"); feel("불주먹"); } } }
            else if (m.tm > v[0] && m.tm < v[0] + v[1] && !m.done) { float d = (o.x - m.x) * m.face; bool high = Mathf.Abs(o.y - m.y) < 34 && !(o.low && m.act == A.Jab && false) && !(m.act == A.Low && o.y > 12); if (d > -6 && d < v[3] + 6 && high && o.act != A.Down) { m.done = true; if (m.act == A.Throw) Toss(m, o); else Struck(m, o, v[4], v[5], v[6], m.act); } }
            if (m.tm > v[0] + v[1] + v[2] || m.done && m.act == A.Jab && m.tm > v[0] + .08f && i.ad) { m.act = A.Free; m.tm = 0; if (i.ad) Do(m, A.Jab); }
        }
        Posed(m, dt);
    }
    void Do(Man m, A a) { m.act = a; m.tm = 0; m.done = false; if (a != A.Throw) bip(a == A.Jab ? 700 : 420, 240, .05f, .05f); }
    void Toss(Man m, Man o) { o.hp -= 15; o.act = A.Down; o.tm = 0; o.air = true; o.y = 10; o.vy = 150; o.vx = -m.face * 90; stop = .10f; shake = .2f; if (m == p) score += 300; bip(260, 90, .18f, .3f); Feel(m, o); }
    void Struck(Man m, Man o, float dmg, float stun, float push, A by)
    {
        bool ok = o.guard && !o.air && (o.act == A.Free || o.act == A.Block) && !(o.low && by == A.Air) && !(!o.low && by == A.Low); float hx = (m.x + o.x) * .5f + o.face * -4, hy = 172 - o.y - (by == A.Low ? 8 : by == A.Kick ? 30 : 38); if (by == A.Fire) hx = o.x;
        if (ok) { o.act = A.Block; o.tm = 0; o.stun = stun * .7f; o.push = m.face * push * 1.1f; o.hp -= by == A.Fire ? 2 : 0; Burst(hx, hy, 6, C(150, 210, 255), 60); bip(260, 200, .06f, .14f); stop = .03f; if (Mathf.Abs(o.x - W / 2) > 100) m.push = -m.face * push; return; }
        o.hits++; float k = Mathf.Pow(.86f, o.hits - 1); o.hp = Mathf.Max(0, o.hp - dmg * k); o.tm = 0; o.stun = stun; o.push = m.face * push; bool fell = by == A.Low || o.air || o.hp <= 0 || o.hits > 4; if (fell) { o.act = A.Down; o.air = true; o.vy = by == A.Low ? 70 : 130; o.vx = m.face * 60; } else o.act = A.Hurt;
        stop = by == A.Jab ? .05f : .09f; shake = by == A.Jab ? .06f : .16f; Burst(hx, hy, by == A.Jab ? 9 : 18, Y_, 95); Burst(hx, hy, 5, Wh, 50); bip(by == A.Jab ? 340 : 240, 70, .13f, .30f); if (m == p) { score += (int)dmg * 10 * o.hits; if (o.hits > 1) { comboN = o.hits; combo = 1.0f; } } Feel(m, o);
    }
    void Feel(Man m, Man o) { if (mode == Mode.Play) feel(m == p ? o.hits >= 3 ? "좋음" : "때림" : "아야"); }

    // 자세: 엉덩이 높이, 기울기, 앞손 xy, 뒷손 xy, 앞발 xy, 뒷발 xy, 고개, 눕기
    static readonly float[] Idle = { 26, 2, 13, 34, 7, 32, 9, 0, -9, 0, 0, 0 }, Crouch = { 14, 5, 13, 24, 9, 22, 11, 0, -9, 0, 2, 0 }, Guard = { 25, -3, 9, 42, 6, 38, 8, 0, -10, 0, -1, 0 }, GuardL = { 13, -1, 9, 32, 7, 27, 10, 0, -10, 0, 0, 0 }, JabA = { 26, 0, 4, 38, 10, 33, 9, 0, -10, 0, 0, 0 }, JabB = { 25, 7, 33, 39, 4, 32, 13, 0, -11, 0, 2, 0 }, KickA = { 27, -3, 10, 36, 4, 34, 8, 16, -5, 0, 0, 0 }, KickB = { 27, -9, 6, 38, -6, 30, 40, 34, -4, 0, -3, 0 }, LowB = { 11, -6, 4, 22, -12, 8, 38, 2, -6, 0, -2, 0 }, AirA = { 30, 3, 12, 40, -2, 38, 8, 14, -8, 16, 0, 0 }, AirB = { 30, 6, 10, 44, -8, 40, 27, 10, -8, 18, 2, 0 }, FireA = { 21, -5, -10, 27, -14, 24, 12, 0, -12, 0, -2, 0 }, FireB = { 22, 9, 30, 31, 28, 27, 16, 0, -13, 0, 3, 0 }, Hurt_ = { 24, -9, 3, 36, -8, 30, 7, 0, -10, 0, -5, 0 }, Down_ = { 6, -30, -14, 10, -24, 6, 24, 6, 18, 2, -8, 1 }, Win_ = { 27, 0, 7, 62, -7, 60, 8, 0, -8, 0, 0, 0 };
    void Posed(Man m, float dt)
    {
        var v = m.act >= A.Jab && m.act <= A.Throw ? Mv[(int)m.act] : null; bool pre = v != null && m.tm < v[0], aft = v != null && m.tm > v[0] + v[1] + .04f; var w = m.act switch { A.Jab => pre ? JabA : aft ? Idle : JabB, A.Kick => pre ? KickA : aft ? KickA : KickB, A.Low => pre || aft ? Crouch : LowB, A.Air => pre ? AirA : AirB, A.Fire => pre ? FireA : FireB, A.Throw => pre ? JabB : Win_, A.Hurt => Hurt_, A.Down => Down_, A.Win => Win_, _ => m.air ? AirA : m.low ? m.guard ? GuardL : Crouch : m.guard && m.act == A.Block ? Guard : Idle };
        float k = 1 - Mathf.Exp(-(v != null ? 46 : 22) * dt); for (int i = 0; i < 12; i++) m.pose[i] = Mathf.Lerp(m.pose[i], w[i], k);
    }
    void Body(Man m)
    {
        var a = m.pose; float o = shake > 0 && (m.act == A.Hurt || m.act == A.Down) ? rnd.Next(-2, 3) : 0, bob = m.act == A.Free && !m.air ? Mathf.Sin(t * 5 + m.x) * .8f : 0, X = m.x + o, Y = 172 - m.y, f = m.face, walk = m.act == A.Free && !m.air && !m.low ? Mathf.Sin(m.x * .22f) * 4 : 0; Vector2 P(float x, float y) => new Vector2(X + f * x, Y - y);
        var hip = P(0, a[0] + bob); var neck = P(a[1], a[0] + (a[11] > .5f ? 6 : 19) + bob); if (a[11] > .5f) neck = P(-18, a[0] + 2); var head = neck + (a[11] > .5f ? new Vector2(-f * 8, 0) : new Vector2(f * (2 + a[10] * .5f), -8)); var white = m.act == A.Hurt && m.tm < .05f; Color32 K(Color32 c) => white ? Wh : c; Color32 dk = K(Mix(m.c, Bk, .30f)), skd = K(Mix(Sk, Bk, .25f));
        void Limb(Vector2 s, Vector2 e, float bend, float r, Color32 c0, Color32 c1, float r2) { var d = e - s; var mid = (s + e) * .5f + new Vector2(-d.y, d.x).normalized * bend; Line(s.x, s.y, mid.x, mid.y, r, c0); Line(mid.x, mid.y, e.x, e.y, r2, c1); Disc(e.x, e.y, r2 + .7f, c1); }
        for (int i = -14; i <= 14; i++) if (m.act != A.Down || m.air) Dot((int)(X + i), 174 + (i & 1), C(60, 40, 50)); var hb = P(a[4], a[5] + bob); var hf = P(a[2], a[3] + bob); Limb(neck + new Vector2(-f * 3, 3), hb, f * 4, 2.6f, dk, skd, 2); Limb(hip, P(a[8] - walk, Mathf.Max(0, a[9])), f * -4, 3.6f, dk, dk, 2.8f); { var e = P(a[8] - walk, Mathf.Max(0, a[9])); Line(e.x - f, e.y, e.x + f * 4, e.y, 1.8f, K(m.c2)); }
        Line(hip.x, hip.y, neck.x, neck.y + 3, 5.5f, K(m.c)); Line(hip.x - 5, hip.y - 1, hip.x + 5, hip.y - 1, 1.2f, K(m.c2)); Limb(hip, P(a[6] + walk, Mathf.Max(0, a[7])), f * -4, 3.8f, K(m.c), K(m.c), 3); { var e = P(a[6] + walk, Mathf.Max(0, a[7])); Line(e.x - f, e.y, e.x + f * 4, e.y, 2, K(m.c2)); }
        Disc(head.x, head.y, 6.4f, K(Sk)); Disc(head.x - f * 1.5f, head.y - 3, 5.6f, K(m.hair)); Fill(head.x - (f > 0 ? 1 : 5), head.y - 1, 7, 5, K(Sk)); Dot((int)(head.x + f * 3), (int)head.y, Bk); Dot((int)(head.x + f * 3), (int)head.y + 1, Bk); Line(head.x - 5, head.y - 3, head.x + 5, head.y - 3, .5f, m == p ? Rd : K(m.c2)); if (m == p) Line(head.x - f * 5, head.y - 3, head.x - f * (11 + Mathf.Sin(t * 9) * 2), head.y - 1 + Mathf.Cos(t * 7) * 2, .9f, Rd);
        Limb(neck + new Vector2(f * 2, 4), hf, f * 4, 3, K(m.c), K(Sk), 2.3f);
    }
    protected override void Paint()
    {
        int o = shake > .1f ? rnd.Next(-2, 3) : 0; int g = foes % 3; Grad(0, 120, g == 0 ? C(250, 150, 90) : g == 1 ? C(40, 60, 130) : C(120, 200, 240), g == 0 ? C(255, 220, 150) : g == 1 ? C(150, 110, 170) : C(220, 240, 250)); Disc(196, 46, 15, g == 1 ? C(250, 250, 220) : C(255, 246, 200));
        for (int i = 0; i < 5; i++) { int bx = i * 58 - 14 + o, h = 40 + i * 37 % 34; Fill(bx, 126 - h, 44, h, g == 1 ? C(30, 34, 70) : C(150, 100, 110)); for (int a = 0; a < 5; a++) for (int b = 0; b < h / 11; b++) if ((a * 7 + b * 5 + i) % 3 != 0) Fill(bx + 5 + a * 8, 130 - h + b * 11, 4, 5, g == 1 ? C(250, 220, 120) : C(210, 160, 140)); } Fill(0, 118, W, 12, C(110, 80, 70)); for (int i = 0; i < 18; i++) Fill(i * 15 + o, 110, 3, 14, C(140, 104, 84)); Fill(0, 112, W, 2, C(150, 114, 92));
        Grad(130, H, C(176, 136, 104), C(110, 78, 66)); for (int i = -8; i <= 8; i++) Line(W / 2 + i * 17, 130, W / 2 + i * 40, H, .5f, C(130, 94, 76)); if (p.act == A.Down || q.act >= A.Jab && q.act <= A.Throw) { Body(p); Body(q); } else { Body(q); Body(p); }
        foreach (var b in balls) { float r = 7 + Mathf.Sin(b.t * 40) * 1.5f; for (int k = 3; k > 0; k--) Disc(b.x - b.d * k * 6, 172 - b.y + Mathf.Sin(b.t * 30 + k) * 2, r - k * 1.8f, C(220, 70, 40)); Disc(b.x, 172 - b.y, r, C(255, 150, 40)); Disc(b.x, 172 - b.y, r * .55f, C(255, 250, 200)); } DrawBits(); if (mode == Mode.Demo) return;
        for (int k = 0; k < 2; k++) { var m = k == 0 ? p : q; int x0 = k == 0 ? 8 : W / 2 + 14; Fill(x0 - 1, 9, 108, 11, Wh); Fill(x0, 10, 106, 9, C(120, 20, 30)); float w = 106 * m.hp / 100; Fill(k == 0 ? x0 + 106 - w : x0, 10, w, 9, m.hp > 30 ? Y_ : t % .2f < .1f ? Rd : Y_); Put(k == 0 ? "me" : "com", k == 0 ? x0 : x0 + 106 - Wide("com"), 23); for (int i = 0; i < m.wins; i++) Disc(k == 0 ? x0 + 100 - i * 10 : x0 + 6 + i * 10, 28, 3, Rd); }
        Num(Mathf.Max(0, Mathf.CeilToInt(clock)), W / 2 - 8, 9, Wh, 2); Num(score, W / 2 - 24, 36, Y_, 6); if (combo > 0) { Num(comboN, 14, 54, Y_, 0, 2); Put("hit", 34, 60); } if (intro > 0 || end > .3f) Mid(word, 74);
    }
}
