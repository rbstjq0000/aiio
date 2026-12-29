using System.Collections.Generic;
using UnityEngine;

// 「불고리 서커스」. 집 게임팩. 타조 타고 불고리 넘기, 줄타기, 공 갈아타기, 공중그네. 넷을 다 하면 더 빨라짐
public class PanSeo : Pan
{
    public PanSeo(int s) : base(s) { } public override int Title => 11; protected override string Coin => "press"; public override string[] Keys => new[] { "A D", "가기", "Space", "뛰기" }; protected override float Beat => clock < 15 ? .10f : .135f;
    protected override int[] Tune => card > 0 || die > 0 || done > 0 ? null : t1; protected override int[] Low => b1; static readonly int[] t1 = { 72, 0, 0, 0, 74, 77, 76, 74, 79, 0, 79, 0, 79, 81, 76, 77, 74, 0, 74, 0, 74, 77, 76, 74, 72, 84, 83, 81, 79, 77, 76, 74 }, b1 = { 48, 0, 55, 0, 47, 0, 55, 0, 48, 0, 55, 0, 48, 0, 55, 0, 47, 0, 55, 0, 47, 0, 55, 0, 48, 0, 52, 0, 55, 0, 43, 0 };
    class Ob { public float x, v, y, vy, r; public int k; public bool hit; } readonly List<Ob> obs = new List<Ob>(); int act, round, lives, hop; float x, y, vx, vy, len, clock, card, die, done, mark, run, next, tele; bool gnd; Ob on; float ph; bool fly; const float Gy = 160, Rope = 108;
    float Fast => 1 + (round - 1) * .16f + (mod > 0 ? .15f : 0); int Kind => act % 4;

    public override void Once() => lives = 0;
    protected override void Reset() { act = mod == 1 ? 1 : mod == 2 ? 3 : 0; round = 1; lives = 3; mark = 0; Set(0); if (mode == Mode.Demo) card = 0; }
    void Set(float from)
    {
        obs.Clear(); bits.Clear(); x = from; mark = from; y = 0; vx = vy = 0; gnd = true; card = 1.4f; die = done = 0; hop = 0; on = null; fly = false; next = 0; len = Kind == 0 ? 1500 : Kind == 1 ? 1000 : Kind == 2 ? 1000 : 9 * 88; clock = from > 0 ? Mathf.Max(30, clock) : 60;
        if (Kind == 0) { float u = from + 190; while (u < len + 60) { bool bag = Odds(.22f); obs.Add(new Ob { k = bag ? 1 : 0, x = u, v = -13 * Fast, r = bag ? 25 : 33 }); u += R(118, 180) / Mathf.Sqrt(Fast); } for (u = from + 260; u < len - 60; u += R(190, 330)) obs.Add(new Ob { k = 2, x = u }); }
        else if (Kind == 2) { on = new Ob { x = from, v = 0, r = 12 }; obs.Add(on); y = 24; float u = from + 100; for (int i = 0; i < 40; i++) { obs.Add(new Ob { x = u, v = -R(18, 30) * Fast, r = 12, k = 1 + i % 3 }); u += R(96, 140); } }
        else if (Kind == 3) { int n = Mathf.RoundToInt(from / 88); for (int i = 0; i < 9; i++) { var o = new Ob { x = i * 88, k = i }; int go = 0; do o.r = R(0, 6.28f); while (i > 0 && Open(obs[i - 1], o) < 4 + Mathf.Max(0, 3 - round) && go++ < 60); obs.Add(o); } on = obs[Mathf.Clamp(n, 0, 8)]; }
    }
    float Th(Ob o, float at) => .80f * Mathf.Sin(2.35f * Fast * at + o.r); Vector2 Bar(Ob o, float at) { float a = Th(o, at); return new Vector2(o.x + Mathf.Sin(a) * 54, 122 - Mathf.Cos(a) * 54); }      // y는 바닥에서 위로
    // 놓았을 때 다음 그네에 닿나. Open은 한 번 흔들릴 동안 놓아도 되는 때가 48칸 가운데 몇 칸인지
    bool Lets(Ob a, Ob b, float at) { var p = Bar(a, at); var q = Bar(a, at + .02f); float vx_ = (q.x - p.x) / .02f * 1.02f, vy_ = (q.y - p.y) / .02f * .6f + 118, X = p.x, Y = p.y - 26; if (vx_ < 30) return false; for (float s = .02f; s < 1.5f; s += .02f) { X += vx_ * .02f; vy_ -= 330 * .02f; Y += vy_ * .02f; if (Y < 10) return false; if (b == null) { if (X > len - 10 && Y > 42) return true; } else { var c = Bar(b, at + s); if (Mathf.Abs(c.x - X) < 10 && Mathf.Abs(c.y - 24 - Y) < 12) return true; } } return false; }
    int Open(Ob a, Ob b) { int n = 0; float T = 6.2832f / (2.35f * Fast); for (int i = 0; i < 48; i++) if (Lets(a, b, i / 48f * T)) n++; return n; }
    void Die(bool burn) { if (die > 0) return; die = 1.9f; vy = 150; if (burn) Burst(60, Gy - y - 14, 24, C(255, 150, 50), 90); bip(600, 90, .6f, .32f); feel("아야"); shake = .15f; }

    protected override void Run(float dt, In i)
    {
        Bits(dt, 160); if (card > 0) { card -= dt; return; } ph += dt; if (die > 0) { die -= dt; vy -= 420 * dt; y = Mathf.Max(Kind == 0 ? 0 : -60, y + vy * dt); if (die <= 0) { if (--lives < 0) { End(false); return; } Set(mark); } return; }
        if (done > 0) { done += dt; if (clock > 0 && done > .8f) { float d = Mathf.Min(clock, 60 * dt); clock -= d; score += (int)(d * 20); if (Odds(dt * 25)) bip(1200, 1200, .03f, .1f); } if (clock <= 0 && done > 2) { act++; if (act % 4 == 0) { round++; if (round > 2 + (mod > 0 ? 1 : 0)) { score += 10000; End(true); return; } } mark = 0; Set(0); } return; }
        clock -= dt; if (clock <= 0) { Die(false); return; } float m = i.move.x;
        if (Kind == 0) Ride_(dt, m, i); else if (Kind == 1) Walk_(dt, m, i); else if (Kind == 2) Ball_(dt, m, i); else Swing_(dt, i);
        if (die <= 0 && done <= 0 && Kind != 3) { mark = Mathf.Max(mark, Mathf.Floor(x / 250) * 250); if (x >= len) Win(); }
    }
    void Win() { done = .01f; vx = 0; score += 1000; x = Kind == 3 ? x : len; y = Kind == 0 ? 26 : Kind == 2 ? 24 : Kind == 3 ? 60 : 0; for (int k = 0; k < 4; k++) Burst(60 + R(-40, 60), R(30, 80), 14, k % 2 == 0 ? Y_ : Rd, 90); foreach (var h in new[] { 1046f, 1318, 1568 }) bip(h, h, .4f, .2f); feel("좋음"); }
    // 타조: 불고리는 다가오고 불 항아리는 서 있음. 돈주머니 고리는 구멍이 작음
    void Ride_(float dt, float m, In i)
    {
        float want = (64 + (m > .3f ? 44 : m < -.3f ? -38 : 0)) * Mathf.Sqrt(Fast); if (gnd) { vx = Mathf.MoveTowards(vx, want, 260 * dt); if (i.ad) { vy = 212; gnd = false; hop = 0; bip(300, 760, .16f, .18f); } } x += vx * dt; run += vx * dt; if (!gnd) { vy -= 500 * dt; y += vy * dt; if (y <= 0) { y = 0; gnd = true; Burst(60, Gy, 3, C(230, 200, 150), 30); } }
        foreach (var o in obs)
        {
            float was = o.x - x; o.x += o.v * dt; float d = o.x - x; if (o.hit) continue; if (o.k == 2) { if (Mathf.Abs(d) < 10 && y < 12) Die(true); else if (d < -12) { o.hit = true; if (y > 0) Got(200); } }
            else if (was + vx * dt > 0 && d <= 0) { o.hit = true; float c = 50, lo = c - o.r, hi = c + o.r; if (y > lo - 2 && y + 33 < hi + 6) { hop++; if (o.k == 1) { Got(500 * hop); bip(1300, 1800, .1f, .22f); feel("좋음"); } else Got(100 * hop); } else Die(true); }
        }
        obs.RemoveAll(o => o.x < x - 90);
    }
    void Got(int n) { score += n; Pop(60, Gy - y - 54, n); bip(880, 1100, .06f, .14f); }
    // 줄: 갈색 쥐는 느리고 흰 쥐는 빠른데 갈색 쥐를 뛰어넘음
    void Walk_(float dt, float m, In i)
    {
        if (gnd) { vx = Mathf.MoveTowards(vx, m * 62, 400 * dt); if (i.ad) { vy = 196; gnd = false; hop = 0; bip(300, 760, .16f, .18f); } } x = Mathf.Max(0, x + vx * dt); run += vx * dt; if (!gnd) { vy -= 480 * dt; y += vy * dt; if (y <= 0) { y = 0; gnd = true; tele = .3f; } } tele = Mathf.Max(0, tele - dt);
        if ((next -= dt) < 0 && x < len - 200) { bool w = Odds(.3f + round * .06f); next = R(1.0f, 2.1f) / Fast; obs.Add(new Ob { x = x + 214, k = w ? 1 : 0, v = -(w ? 74 : 30) * Fast }); }
        foreach (var o in obs) { o.x += o.v * dt; if (o.k == 1) { if (o.y > 0 || o.vy > 0) { o.vy -= 480 * dt; o.y = Mathf.Max(0, o.y + o.vy * dt); if (o.y == 0) o.vy = 0; } else foreach (var q in obs) if (q.k == 0 && o.x - q.x > 0 && o.x - q.x < 20) o.vy = 150; } float d = o.x - x; if (o.hit) continue; if (Mathf.Abs(d) < 9 && Mathf.Abs(y - o.y) < 11) Die(false); else if (d < -9) { o.hit = true; hop++; Got((o.k == 1 ? 300 : 200) * hop); if (hop > 1) feel("좋음"); } }
        obs.RemoveAll(o => o.x < x - 80);
    }
    // 공: 굴러오는 공으로 옮겨 탐. 너무 붙으면 부딪혀 떨어짐
    void Ball_(float dt, float m, In i)
    {
        if (on != null) { on.v = Mathf.MoveTowards(on.v, 26 + m * 34, 200 * dt); on.x += on.v * dt; x = on.x; y = 24; vx = on.v; if (i.ad) { vy = 190; vx = Mathf.Max(20, on.v) * 1.05f; on.v = -20; on.hit = true; on = null; bip(300, 760, .16f, .18f); } } else { vy -= 480 * dt; x += vx * dt; y += vy * dt; }
        foreach (var o in obs)
        {
            if (o != on) o.x += o.v * dt; if (o == on || o.hit) continue; float d = o.x - x; if (on != null) { if (Mathf.Abs(d) < 23) { o.v = 60; on.v = -60; on.hit = o.hit = true; on = null; Die(false); return; } } else if (vy < 0 && y < 27 && y > 14 && Mathf.Abs(d) < 14) { on = o; on.v = 26; Got(Mathf.Abs(d) < 5 ? 500 : 200); if (Mathf.Abs(d) < 5) feel("좋음"); }
        }
        if (on == null && y < 6) { y = 0; Die(false); }
        foreach (var o in obs) if (o != on) foreach (var q in obs) if (q != o && q != on && !q.hit && !o.hit && q.x > o.x && q.x - o.x < 30) { float a = (o.v + q.v) / 2; o.v = q.v = a; q.x = o.x + 30; } obs.RemoveAll(o => o.x < x - 90 && o != on);
    }
    // 그네: 앞으로 나갈 때 놓아야 멀리 감. 아래 그물에 떨어지면 한 번은 튕김
    void Swing_(float dt, In i)
    {
        if (on != null) { var p = Bar(on, ph); var q = Bar(on, ph + .02f); x = p.x; y = p.y - 26; vx = (q.x - p.x) / .02f; if (i.ad) { vy = (q.y - p.y) / .02f * .6f + 118; vx = vx * 1.02f; next = .25f; on.hit = true; on = null; hop = 0; bip(300, 860, .2f, .18f); } }
        else
        {
            next -= dt; vy -= 330 * dt; x += vx * dt; y += vy * dt; foreach (var o in obs) { if (next > 0 && o.hit) continue; var p = Bar(o, ph); if (Mathf.Abs(p.x - x) < 11 && Mathf.Abs(p.y - 24 - y) < 13) { on = o; if (!o.hit) Got(hop == 0 ? 500 : 200); if (hop == 0) feel("좋음"); break; } }
            if (on == null && y < 8 && vy < 0) { if (hop < 2 && Mathf.Repeat(x + 44, 88) > 12 && Mathf.Repeat(x + 44, 88) < 76) { hop++; y = 8; vy = 236; tele = .3f; vx = Mathf.Max(24, vx * .7f); bip(180, 700, .2f, .22f); } else { y = 4; Die(false); } } if (x > len - 12 && y > 40) { Win(); return; }
        }
        tele = Mathf.Max(0, tele - dt); if (on != null) mark = Mathf.Max(mark, on.x);
    }
    // 혼자 둘 때. 지금 뛰면 어디에 떨어지는지 미리 굴려 보고 뜀
    bool Safe(float m, bool jump)
    {
        float X = x, Y = y, VY = jump ? Kind == 0 ? 212 : 196 : 0, VX = vx, g = Kind == 0 ? 500 : 480; float far = jump ? .95f : .30f; for (float s = .02f; s < far; s += .02f)
        {
            float was = X; if (!jump) VX = Mathf.MoveTowards(VX, Kind == 0 ? (64 + (m > .3f ? 44 : m < -.3f ? -38 : 0)) * Mathf.Sqrt(Fast) : m * 62, 5); X += VX * .02f; if (jump) { VY -= g * .02f; Y = Mathf.Max(0, Y + VY * .02f); }
            foreach (var o in obs) { if (o.hit) continue; float ox = o.x + o.v * s, d = ox - X; if (Kind == 1) { if (Mathf.Abs(d) < 12 && Y < 14 + o.y) return false; } else if (o.k == 2) { if (Mathf.Abs(d) < 13 && Y < 15) return false; } else if (ox - o.v * .02f - was > 0 && d <= 0 && !(Y > 50 - o.r + 1 && Y + 33 < 50 + o.r + 3)) return false; } if (jump && Y <= 0) return true;
        }
        return true;
    }
    protected override In Auto()
    {
        var i = new In(); if (card > 0 || die > 0 || done > 0) return i; if (Kind < 2) { if (!gnd) return i; i.move.x = Kind; if (Safe(i.move.x, false)) return i; if (Safe(0, true)) i.ad = true; else foreach (float m in new[] { -1f, 1 }) if (Safe(m, false)) i.move.x = m; }
        else if (Kind == 2) { if (on != null) { Ob n = null; foreach (var o in obs) if (o != on && !o.hit && o.x > x && (n == null || o.x < n.x)) n = o; if (n != null) { float c = Mathf.Max(20, on.v) * 1.05f - n.v, land = n.x - x - c * .775f; i.move.x = land > 30 ? 1 : 0; if (Mathf.Abs(land) < 5 || land < 0 && n.x - x < 34) i.ad = true; } else i.move.x = 1; } }
        else if (on != null) { int k = obs.IndexOf(on); var n = k + 1 < obs.Count ? obs[k + 1] : null; if (Lets(on, n, ph) && Lets(on, n, ph + .03f)) i.ad = true; } return i;
    }

    // ── 그림 ── 빨간 고깔 쓴 꼬마. y는 발
    void Kid(float X, float Y, float step, int pose, bool sad = false)
    {
        float s = Mathf.Sin(step) * 3; var red = C(226, 60, 70); if (pose == 0) { Line(X - 1, Y - 8, X - 1 - s, Y - 1, 1.2f, C(250, 240, 220)); Line(X + 1, Y - 8, X + 1 + s, Y - 1, 1.2f, C(250, 240, 220)); Fill(X - 3 - s, Y - 1, 4, 2, Bk); Fill(X + s, Y - 1, 4, 2, Bk); Line(X, Y - 13, X - 5, Y - 11 + s * .5f, 1, Sk); Line(X, Y - 13, X + 5, Y - 11 - s * .5f, 1, Sk); }
        else if (pose == 1) { Line(X, Y - 7, X + 5, Y - 4, 1.2f, C(250, 240, 220)); Fill(X + 4, Y - 4, 3, 3, Bk); Line(X, Y - 12, X + 6, Y - 11, 1, Sk); } else if (pose == 2) { Line(X - 1, Y - 8, X - 5, Y - 4, 1.2f, C(250, 240, 220)); Line(X + 1, Y - 8, X + 5, Y - 3, 1.2f, C(250, 240, 220)); Line(X, Y - 13, X - 6, Y - 18, 1, Sk); Line(X, Y - 13, X + 6, Y - 18, 1, Sk); } else { Line(X - 1, Y - 8, X - 3 - s, Y, 1.2f, C(250, 240, 220)); Line(X + 1, Y - 8, X + 1 - s, Y + 1, 1.2f, C(250, 240, 220)); Line(X, Y - 13, X - 2, Y - 25, 1, Sk); Line(X, Y - 13, X + 2, Y - 25, 1, Sk); }
        Fill(X - 3, Y - 15, 7, 8, red); Fill(X - 3, Y - 9, 7, 1, Y_); Disc(X, Y - 19, 4.6f, Sk); Fill(X - 5, Y - 23, 10, 2, Bk); for (int j = 0; j < 8; j++) Fill(X - 4 + j * .5f, Y - 24 - j, 8 - j, 1, j % 3 == 2 ? Y_ : red); Disc(X, Y - 32, 1.4f, Wh); if (sad) { Line(X, Y - 20, X + 2, Y - 18, .5f, Bk); Line(X + 2, Y - 20, X, Y - 18, .5f, Bk); } else { Fill(X + 1, Y - 20, 1, 2, Bk); Fill(X + 3, Y - 20, 1, 2, Bk); } Dot((int)X + 3, (int)Y - 17, C(230, 110, 100));
    }
    void Ostrich(float X, float Y)
    {
        float a = run * .11f; bool air = !gnd; for (int k = 0; k < 2; k++) { float q = a + k * Mathf.PI, kx = air ? (k == 0 ? 7 : -6) : Mathf.Sin(q) * 7, ky = air ? 5 : Mathf.Max(0, Mathf.Cos(q)) * 5; Line(X - 1, Y - 13, X + kx * .6f + 2, Y - 7 - ky * .4f, 1.2f, C(240, 170, 140)); Line(X + kx * .6f + 2, Y - 7 - ky * .4f, X + kx, Y - 1 - ky, 1, C(240, 170, 140)); Fill(X + kx - 1, Y - 1 - ky, 5, 2, C(220, 130, 100)); }
        Disc(X - 3, Y - 17, 7, C(40, 40, 52)); Disc(X + 3, Y - 17, 6, C(40, 40, 52)); Disc(X - 11, Y - 20, 4, Wh); Disc(X - 13, Y - 16, 3, Wh); float nod = air ? -1 : Mathf.Sin(a * 2) * 1.2f; Line(X + 7, Y - 19, X + 12 + nod, Y - 31, 1.6f, C(244, 190, 160)); Disc(X + 13 + nod, Y - 33, 3, C(244, 190, 160)); Fill(X + 15 + nod, Y - 33, 5, 2, C(250, 160, 50)); Dot((int)(X + 14 + nod), (int)Y - 34, Bk); Fill(X - 4, Y - 24, 8, 2, Rd); Kid(X - 1, Y - 16, 0, 1, die > 0);
    }
    // 불고리. front이면 앞쪽 반만
    void Hoop(Ob o, bool front) { float X = 60 + o.x - x, cy = Gy - 50, w = o.r * .34f; if (!front) { Fill(X - 1, cy + o.r, 3, Gy - cy - o.r, C(150, 150, 170)); Fill(X - 6, Gy - 3, 13, 3, C(100, 100, 120)); } for (int k = 0; k < 40; k++) { float a = k / 40f * 6.283f; bool f = Mathf.Cos(a) < 0; if (f != front) continue; float px_ = X + Mathf.Cos(a) * w, py = cy + Mathf.Sin(a) * o.r; Fill(px_ - 1, py - 1, 2, 2, C(220, 60, 40)); if ((k + (int)(t * 14)) % 3 != 0) { Fill(px_ - 1, py - 4 - rnd.Next(3), 2, 3, k % 2 == 0 ? C(255, 190, 60) : C(255, 110, 40)); } } if (o.k == 1 && !front && !o.hit) { float Y = cy - o.r + 11; Line(X, cy - o.r, X, Y - 4, .5f, Wh); Disc(X, Y + 2, 5, C(200, 150, 70)); Fill(X - 3, Y - 4, 6, 3, C(160, 110, 50)); Fill(X - 1, Y, 3, 4, Y_); } }
    void Ball(Ob o) { float X = 60 + o.x - x, Y = Gy - 12; var c = o.k == 0 ? C(230, 70, 70) : o.k == 1 ? C(70, 130, 230) : o.k == 2 ? C(80, 180, 100) : C(180, 100, 210); if (X < -20 || X > W + 20) return; Disc(X, Y, 12, Mix(c, Bk, .4f)); Disc(X, Y, 11, c); float a = o.x * .085f; for (int k = 0; k < 3; k++) { float q = a + k * 2.094f; Disc(X + Mathf.Cos(q) * 6.4f, Y + Mathf.Sin(q) * 6.4f, 2.6f, Wh); } Disc(X - 4, Y - 6, 1.6f, Mix(c, Wh, .7f)); }
    static readonly string[] Ms = { "...nn.......n.", "..nnnn.....n..", ".nknnnnnnnn...", "pnnnnnnnnn....", "...n..nn......" }, Mw = { "...ww.......i.", "..wwww.....i..", ".wrwwwwwwww...", "iwwwwwwwww....", "...w..ww......" };
    void Tent()
    {
        for (int k = 0; k < 10; k++) { float X = Mathf.Repeat(k * 32 - x * .15f, 320) - 32; Fill(X, 0, 16, 34, C(210, 50, 60)); Fill(X + 16, 0, 16, 34, C(250, 236, 210)); Disc(X + 8, 34, 8, C(210, 50, 60)); Disc(X + 24, 34, 8, C(250, 236, 210)); }
        for (int r = 0; r < 4; r++) for (int k = 0; k < 24; k++) { float X = Mathf.Repeat(k * 13 + r * 6 - x * .3f, 312) - 20, Y = 78 + r * 13; int id = (k * 7 + r * 5) % 9; Disc(X, Y + (Mathf.Repeat(t * 2 + id * .3f, 1) < .3f ? -1 : 0), 4, id % 3 == 0 ? C(120, 80, 70) : id % 3 == 1 ? C(140, 96, 80) : C(104, 72, 74)); Fill(X - 5, Y + 4, 10, 9, id % 4 == 0 ? C(80, 60, 96) : id % 4 == 1 ? C(96, 56, 66) : id % 4 == 2 ? C(60, 74, 96) : C(92, 84, 60)); }
        for (int k = 0; k < 2; k++) { float X = 70 + k * 120, w = 40; for (int j = 34; j < Gy; j++) { float q = (j - 34) / (Gy - 34); Tint((int)(X - 6 - w * q), j, (int)(12 + w * 2 * q), 1, Y_, .09f); } }
    }
    protected override void Paint()
    {
        if (card > 0 && mode != Mode.Demo) { Fill(0, 0, W, H, Bk); Mid("act" + Kind, 70, W / 2, Y_); Num(round, 104, 96, Wh); Put("panr", 116, 96); Kid(108, 136, 0, 0); Fill(122, 125, 6, 2, Wh); Num(Mathf.Max(0, lives), 136, 121, Wh); return; }
        int s = shake > 0 ? rnd.Next(-2, 3) : 0; Fill(0, 0, W, H, C(54, 34, 58)); Tent(); Fill(0, Gy, W, H - Gy, C(196, 140, 84)); Fill(0, Gy, W, 2, C(236, 190, 120)); for (int k = 0; k < 20; k++) { float X = Mathf.Repeat(k * 41 - x, W + 20) - 10; Fill(X, Gy + 6 + k * 7 % 20, 6, 1, C(160, 108, 62)); }
        for (int k = 0; k <= (int)(len / 250); k++) { float X = 60 + k * 250 - x; if (Kind == 3 || X < -30 || X > W + 10) continue; int left = (int)((len - k * 250) / 10); Fill(X - 14, Gy + 12, 30, 13, C(120, 70, 40)); Num(left, (int)X - 10, (int)Gy + 13, Wh); } float fx = 60 + len - x;
        if (Kind == 0)
        {
            if (fx < W + 30) { Fill(fx - 16, Gy - 26, 40, 26, C(90, 70, 160)); Fill(fx - 16, Gy - 26, 40, 4, Y_); } foreach (var o in obs) if (o.k < 2) Hoop(o, false); foreach (var o in obs) if (o.k == 2) { float X = 60 + o.x - x; Fill(X - 6, Gy - 9, 13, 9, C(90, 90, 120)); Fill(X - 7, Gy - 10, 15, 3, C(140, 140, 170)); for (int k = 0; k < 5; k++) Fill(X - 5 + k * 2.4f, Gy - 13 - rnd.Next(5), 2, 5, k % 2 == 0 ? C(255, 190, 60) : C(255, 100, 40)); }
            Ostrich(60 + s, Gy - y); foreach (var o in obs) if (o.k < 2) Hoop(o, true);
        }
        else if (Kind == 1)
        {
            float sag = gnd ? 3 : 0, ry = Gy - Rope + 58; for (int X = 0; X < W; X++) { float d = Mathf.Abs(X - 60) / 60f; float q = ry + sag * Mathf.Exp(-d * d * 2) + (tele > 0 ? Mathf.Sin(t * 50) * tele * 6 * Mathf.Exp(-d) : 0); Fill(X, q, 1, 2, C(240, 220, 170)); } for (int k = -1; k < 4; k++) { float X = Mathf.Repeat(k * 200 - x, 800) - 100; Fill(X, ry, 4, Gy - ry, C(120, 120, 150)); Disc(X + 2, ry, 3, Y_); } if (fx < W + 40) { Fill(fx - 8, ry, 60, 5, C(90, 70, 160)); Fill(fx + 20, ry + 5, 5, Gy - ry, C(90, 70, 160)); }
            foreach (var o in obs) Spr(o.k == 1 ? Mw : Ms, 60 + o.x - x, ry - 2 - o.y + (Mathf.Repeat(t * 8 + o.x, 1) < .5f ? 0 : -1)); float Y = ry - y + sag; if (die <= 0) { Line(66, Y - 12, 70, Y - 32, .5f, C(150, 110, 70)); for (int j = 0; j < 7; j++) Fill(70 - 4 - j * 1.6f + s, Y - 38 + j, 8 + j * 3.2f, 1, j % 2 == 0 ? C(90, 170, 240) : Wh); } Kid(60 + s, Y, run * .16f, gnd ? 0 : 2, die > 0);
        }
        else if (Kind == 2) { foreach (var o in obs) Ball(o); if (fx < W + 40) Fill(fx + 14, Gy - 24, 50, 24, C(90, 70, 160)); Kid(60 + s, Gy - y, on != null ? on.x * .22f : 0, on != null ? 0 : 2, die > 0); }
        else
        {
            for (int k = -1; k < 12; k++) { float X = 60 + k * 88 - x; Fill(X + 0, 36, 88, 2, C(150, 150, 180)); if (X > -90 && X < W + 90) { float X2 = X - 32; Fill(X2, Gy - 9, 64, 2, tele > 0 && Mathf.Abs(X - 60) < 44 ? Wh : C(90, 200, 230)); foreach (int q in new[] { 0, 62 }) Fill(X2 + q, Gy - 9, 2, 9, C(120, 120, 150)); } }
            foreach (var o in obs) { var p = Bar(o, ph); float X = 60 + o.x - x, X2 = 60 + p.x - x, Y2 = Gy - p.y; if (X < -60 || X > W + 60) continue; Line(X - 4, 38, X2 - 5, Y2, .5f, C(230, 220, 200)); Line(X + 4, 38, X2 + 5, Y2, .5f, C(230, 220, 200)); Fill(X2 - 7, Y2 - 1, 15, 2, Y_); } if (fx < W + 40) { Fill(fx - 6, Gy - 60, 60, 5, C(90, 70, 160)); Fill(fx + 20, Gy - 55, 6, 55, C(90, 70, 160)); } Kid(60 + s, Gy - y, on != null ? vx * .012f : 0, on != null ? 3 : 2, die > 0);
        }
        DrawBits(); if (mode == Mode.Demo) return; Fill(0, 0, W, 16, Bk); Num(score, 6, 3, Wh, 6); Mid("act" + Kind, 2, 104, Y_); Num(round, 142, 3, Wh); Put("panr", 152, 2); Disc(182, 8, 4, Sk); Fill(177, 3, 10, 2, Rd); Num(Mathf.Max(0, lives), 190, 3, Wh); Put("time", W - 48, 2); Num(Mathf.Max(0, Mathf.CeilToInt(clock)), W - 20, 3, clock < 15 && t % .5f < .25f ? Rd : Wh, 2);
    }
}
