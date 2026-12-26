using System.Collections.Generic;
using UnityEngine;

// 「알쏭 운동장」. 맞으면 O, 틀리면 X로 뜀. 스무 명이 같이 하고, 막판에 옆에 애를 밀 수도 있음. 틀린 쪽 바닥이 꺼짐
public class PanQui : Pan
{
    public PanQui(int s) : base(s) { } public override int Title => 7; public override string[] Keys => new[] { "WASD", "뛰기", "Space", "밀기" }; float hard = .3f; public override float Hard { get => hard; set => hard = value; }
    protected override int[] Tune => phase == 1 ? tune_ : null; static readonly int[] tune_ = { 72, 0, 76, 0, 79, 0, 76, 0, 74, 0, 77, 0, 81, 0, 77, 0 };
    const string Ans = "XXOOOOXXOXXOXOOOOXOXXOXOXOXOOXOOXXOXOXOXXO"; class Kid { public float x, y, vx, vy, step, think, shove, fall = -1; public int id; public bool knows, side; public Color32 c, h; public Vector2 to; } readonly List<Kid> kids = new List<Kid>(); readonly List<int> pool = new List<int>(); int q, round, phase, start; float clock; const int Top = 40;
    bool Yes => Ans[q] == 'O'; int Alive { get { int n = 0; foreach (var k in kids) if (k.fall < 0) n++; return n; } }

    protected override void Reset()
    {
        bits.Clear(); kids.Clear(); if (pool.Count < 12) { pool.Clear(); for (int i = 0; i < Ans.Length; i++) pool.Insert(rnd.Next(pool.Count + 1), i); } var cs = new[] { C(232, 80, 70), C(70, 120, 230), C(90, 190, 90), C(240, 190, 60), C(180, 100, 220), C(250, 150, 180), C(240, 240, 240) }; var hs = new[] { C(40, 28, 24), C(70, 44, 30), C(24, 24, 32) };
        for (int i = 0; i < 20; i++) kids.Add(new Kid { id = i, x = R(20, W - 20), y = R(70, 178), c = i == 0 ? C(60, 100, 200) : i == 1 ? C(220, 40, 40) : cs[rnd.Next(7)], h = hs[rnd.Next(3)] }); kids[0].x = 128; kids[0].y = 130; round = 0; Ask();
    }
    void Ask() { q = pool[0]; pool.RemoveAt(0); if (pool.Count == 0) for (int i = 0; i < Ans.Length; i++) pool.Insert(rnd.Next(pool.Count + 1), i); round++; phase = 0; clock = 1.0f; foreach (var k in kids) if (k.id > 0) { k.knows = Odds(Mathf.Lerp(.55f, .82f, hard)); k.side = k.knows ? Yes : Odds(.5f); k.think = R(.8f, 3.4f); k.to = new Vector2(R(90, 166), R(66, 180)); } start = Alive; bip(660, 880, .15f, .2f); }
    protected override In Auto() { var i = new In(); var m = kids[0]; if (phase > 1) return i; float x = Yes ? 62 : 194; if (Mathf.Abs(m.x - x) > 8) i.move.x = Mathf.Sign(x - m.x); if (phase == 1 && clock < 1.4f) foreach (var k in kids) if (k.id > 0 && k.fall < 0 && Near(m, k) < 13) i.ad = Odds(.06f); return i; }
    static float Near(Kid a, Kid b) => new Vector2(a.x - b.x, (a.y - b.y) * 1.3f).magnitude;
    void Shove(Kid a) { if (a.shove > 0) return; a.shove = 1.1f; Kid b = null; float d = 16; foreach (var k in kids) if (k != a && k.fall < 0 && Near(a, k) < d) { d = Near(a, k); b = k; } if (a.id == 0) bip(200, 120, .08f, .2f); if (b == null) return; var v = new Vector2(b.x - a.x, b.y - a.y).normalized; b.vx += v.x * 210; b.vy += v.y * 120; b.shove = Mathf.Max(b.shove, .5f); Burst(b.x, b.y - 6, 6, Wh, 50); if (a.id == 0) Pop(a.x, a.y - 20, "push"); if (b.id == 0) feel("아야"); }

    protected override void Run(float dt, In i)
    {
        Bits(dt); clock -= dt; bool move = phase < 2;
        foreach (var k in kids)
        {
            if (k.fall >= 0) { k.fall += dt; continue; } k.shove -= dt; Vector2 m = Vector2.zero; if (k.id == 0) { m = new Vector2(i.move.x, -i.move.y); if (i.ad && move) Shove(k); }
            else if (move) { k.think -= dt; if (phase == 1 && k.think < 0) { k.think = R(.5f, 1.6f); if (!k.knows && Odds(.45f)) { int l = 0, r = 0; foreach (var o in kids) if (o.fall < 0) { if (o.x < 118) l++; else if (o.x > 138) r++; } k.side = Odds(.8f) ? l > r : Odds(.5f); } k.to = new Vector2(k.side ? R(24, 104) : R(152, 232), R(62, 182)); } var d = k.to - new Vector2(k.x, k.y); if (d.magnitude > 4) m = d.normalized * Mathf.Lerp(.75f, .95f, hard); if (phase == 1 && clock < 1.5f && k.knows && k.shove <= 0 && Odds(dt * (.15f + hard * .5f))) Shove(k); }
            if (!move) m = Vector2.zero; if (m.magnitude > 1) m.Normalize(); k.vx = Mathf.Lerp(k.vx, m.x * 82, 1 - Mathf.Exp(-7 * dt)); k.vy = Mathf.Lerp(k.vy, m.y * 66, 1 - Mathf.Exp(-7 * dt)); k.x += k.vx * dt; k.y += k.vy * dt; if (phase == 2) { if (k.x < 128) k.x = Mathf.Min(k.x, 120); else k.x = Mathf.Max(k.x, 136); } k.x = Mathf.Clamp(k.x, 10, W - 10); k.y = Mathf.Clamp(k.y, 58, 184); k.step += new Vector2(k.vx, k.vy).magnitude * dt * .1f;
        }
        for (int a = 0; a < kids.Count; a++) for (int b = a + 1; b < kids.Count; b++) { var p = kids[a]; var r = kids[b]; if (p.fall >= 0 || r.fall >= 0) continue; float n = Near(p, r); if (n < 10 && n > .1f) { float s = (10 - n) * .5f / n; float dx = (p.x - r.x) * s, dy = (p.y - r.y) * s; p.x += dx; r.x -= dx; p.y += dy; r.y -= dy; } }
        if (phase == 0 && clock < 0) { phase = 1; clock = Mathf.Lerp(7.5f, 5.2f, Mathf.Min(1, round / 10f)); } else if (phase == 1) { if (clock < 3 && Mathf.Repeat(clock, 1) < dt) bip(900, 900, .06f, .2f); if (clock < 0) { phase = 2; clock = 1.3f; bip(300, 200, .2f, .25f); } }
        else if (phase == 2 && clock < 0)
        {
            phase = 3; clock = 1.7f; int n = 0; foreach (var k in kids) if (k.fall < 0 && k.x < 128 != Yes) { k.fall = 0; n++; } bip(500, 60, .5f, .3f); shake = .3f; if (kids[0].fall >= 0) { feel("아야"); Pop(kids[0].x, kids[0].y - 26, "wrong"); } else { score += 100 + n * 50; Pop(kids[0].x, kids[0].y - 26, "safe"); if (n > 4) feel("좋음"); }
        }
        else if (phase == 3 && clock < 0) { if (kids[0].fall >= 0) { hard = Mathf.Max(.05f, hard - .06f); End(false); } else if (Alive == 1 || round >= 12) { score += 1500; hard = Mathf.Min(1, hard + .12f); End(true); } else Ask(); }
    }
    void Face(Kid k)
    {
        float f = Mathf.Max(0, k.fall), x = k.x, y = k.y + f * f * 160, b = Mathf.Abs(Mathf.Sin(k.step * 3.14f)) * 2, w = Mathf.Sin(k.step * 6.28f) * 2; if (f > .9f) return; if (f == 0) Fill(x - 5, k.y, 11, 2, C(150, 120, 80)); Fill(x - 3, y - 4 + Mathf.Max(0, w) * .5f, 3, 4, C(50, 60, 90)); Fill(x + 1, y - 4 + Mathf.Max(0, -w) * .5f, 3, 4, C(50, 60, 90)); Fill(x - 4, y - 10 - b, 9, 7, k.c); float arm = f > 0 ? -7 : k.shove > .8f ? -2 : 0; Disc(x - 5, y - 6 - b + arm - w * .4f, 1.3f, Sk); Disc(x + 5, y - 6 - b + arm + w * .4f, 1.3f, Sk);
        Disc(x, y - 14 - b, 5, Sk); Disc(x, y - 16 - b, 4.8f, k.h); Fill(x - 4, y - 14 - b, 9, 3, Sk); int e = k.vx > 8 ? 1 : k.vx < -8 ? -1 : 0; Dot((int)x - 2 + e, (int)(y - 13 - b), Bk); Dot((int)x + 2 + e, (int)(y - 13 - b), Bk); if (f > 0) Fill(x - 1, y - 11 - b, 3, 2, C(140, 40, 40)); if (k.id == 0 && f == 0) { float a = y - 25 - b + Mathf.Sin(t * 6); Fill(x - 2, a, 5, 1, Rd); Fill(x - 1, a + 1, 3, 1, Rd); Fill(x, a + 2, 1, 1, Rd); }
    }
    protected override void Paint()
    {
        int s = shake > 0 ? rnd.Next(-2, 3) : 0; Grad(0, H, C(120, 190, 240), C(200, 230, 250)); Fill(0, 46, W, H, C(214, 178, 122)); for (int k = 0; k < 90; k++) Dot(k * 71 % W, 48 + k * 37 % 140, C(190, 152, 98)); bool open = phase == 3;
        for (int h = 0; h < 2; h++) { bool bad = open && (h == 0) != Yes; int x = 6 + h * 126 + (bad ? 0 : 0); var c = h == 0 ? C(120, 170, 240) : C(244, 150, 140); if (bad) { float u = Mathf.Min(1, (1.7f - clock) * 3); Fill(x, 54, 118, 134, C(40, 26, 24)); Fill(x, 54, 118 * (1 - u) * .5f, 134, c); Fill(x + 118 - 59 * (1 - u), 54, 60 * (1 - u), 134, c); } else { Fill(x + s * 0, 54, 118, 134, c); Frame(x + 2, 56, 114, 130, Wh); if (h == 0) { Disc(x + 59, 121, 34, Mix(c, Wh, .55f)); Disc(x + 59, 121, 23, c); } else { Line(x + 32, 94, x + 86, 148, 5, Mix(c, Wh, .55f)); Line(x + 86, 94, x + 32, 148, 5, Mix(c, Wh, .55f)); } } }
        if (phase >= 2) for (int y = 52; y < 190; y += 6) { Fill(126, y, 4, 4, C(200, 60, 50)); Fill(126, y + 3, 4, 3, Wh); } var l = new List<Kid>(kids); l.Sort((a, b) => a.y.CompareTo(b.y)); foreach (var k in l) Face(k); DrawBits();
        Fill(4, 3, W - 8, Top - 4, C(34, 74, 52)); Frame(4, 3, W - 8, Top - 4, C(150, 100, 56)); Frame(5, 4, W - 10, Top - 6, C(120, 78, 40)); Put("q", 11, 7, Y_); Num(round, 36, 7, Y_); Num(Alive, 190, 7, Wh); Put("peo", 190 + (Alive > 9 ? 18 : 10), 7); Mid("q" + q, 21); if (phase == 1) { float u = clock / 7.5f; Fill(60, 8, 116, 7, Bk); Fill(61, 9, 114 * Mathf.Clamp01(u), 5, clock < 3 ? Rd : C(120, 220, 120)); } else if (phase == 3) { string o = Yes ? "O" : "X"; if (Yes) { Disc(120, 12, 6, Y_); Disc(120, 12, 3, C(34, 74, 52)); } else { Line(115, 7, 125, 17, 1.2f, Y_); Line(125, 7, 115, 17, 1.2f, Y_); } }
    }
}
