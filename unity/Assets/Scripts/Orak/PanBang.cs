using System.Collections.Generic;
using UnityEngine;

// 「통통방울」. 같은 색 셋이면 터짐. 매달린 데를 끊어 와르르 떨구면 배로 줌. 여섯 번 쏘면 천장이 내려옴
public class PanBang : Pan
{
    public PanBang(int s) : base(s) { } public override int Title => 2; public override string[] Keys => new[] { "A D", "겨누기", "Space", "쏘기" }; protected override float Beat => .17f;
    protected override int[] Tune => tune_; static readonly int[] tune_ = { 72, 0, 76, 79, 0, 76, 72, 0, 74, 0, 77, 81, 0, 77, 74, 0, 71, 0, 74, 79, 0, 74, 71, 0, 72, 76, 79, 84, 79, 0, 72, 0 };
    const int Cw = 8, Rh = 10; const float X0 = 62, D = 16.5f, Dy = 14.3f; static readonly Color32[] Cs = { C(255, 80, 80), C(80, 210, 100), C(255, 214, 60), C(80, 150, 255), C(210, 110, 255), C(255, 150, 60) };
    readonly int[,] g = new int[Rh + 2, Cw]; float top, a, sx, sy, vx, vy, wob, clear, push; int now, next, shots, stage, colors; bool fly; class Fall { public float x, y, vx, vy; public int c; } readonly List<Fall> falls = new List<Fall>(); float autoA, autoT;

    int Len(int r) => (r & 1) == 0 ? Cw : Cw - 1; float Px(int r, int c) => X0 + D * .5f + c * D + (r & 1) * D * .5f; float Py(int r) => 14 + top + D * .5f + r * Dy;
    protected override void Reset() { stage = 0; falls.Clear(); bits.Clear(); Next(); }
    void Next() { stage++; top = 0; shots = 0; colors = Mathf.Min(6, 3 + (stage + 1) / 2); clear = 0; fly = false; for (int r = 0; r < Rh + 2; r++) for (int c = 0; c < Cw; c++) g[r, c] = r < 4 + Mathf.Min(2, stage / 3) && c < Len(r) ? (Odds(.55f) && c > 0 ? g[r, c - 1] : r > 0 && Odds(.4f) && g[r - 1, Mathf.Min(c, Len(r - 1) - 1)] > 0 ? g[r - 1, Mathf.Min(c, Len(r - 1) - 1)] : 1 + rnd.Next(colors)) : 0; now = Color(); next = Color(); a = 0; autoT = 0; }
    int Color() { var has = new List<int>(); foreach (int v in g) if (v > 0 && !has.Contains(v)) has.Add(v); return has.Count == 0 ? 1 : has[rnd.Next(has.Count)]; }
    IEnumerable<(int r, int c)> Near(int r, int c) { int o = (r & 1) == 0 ? -1 : 0; foreach (var (y, x) in new[] { (r, c - 1), (r, c + 1), (r - 1, c + o), (r - 1, c + o + 1), (r + 1, c + o), (r + 1, c + o + 1) }) if (y >= 0 && y < Rh + 2 && x >= 0 && x < Len(y)) yield return (y, x); }
    List<(int r, int c)> Same(int r, int c) { var l = new List<(int r, int c)> { (r, c) }; for (int i = 0; i < l.Count; i++) foreach (var n in Near(l[i].r, l[i].c)) if (g[n.r, n.c] == g[r, c] && !l.Contains(n)) l.Add(n); return l; }

    // 어디 붙을지 미리 굴려 봄(혼자 할 때 씀)
    int Try(float ang) { float x = W / 2, y = 172, dx = Mathf.Sin(ang) * 3, dy = -Mathf.Cos(ang) * 3; for (int i = 0; i < 260; i++) { x += dx; y += dy; if (x < X0 + 8 || x > X0 + D * Cw - 8) dx = -dx; if (y < Py(0) || Touch(x, y)) { Cell(x, y, out int r, out int c); if (r < 0) return -9; int was = g[r, c]; g[r, c] = now; int n = Same(r, c).Count; g[r, c] = was; return n * 4 - r; } } return -9; }
    protected override In Auto() { var i = new In(); if (!fly && (autoT -= .016f) < 0) { if (autoT < -5) autoT = 0; if (autoT > -.02f) { int b = -99; for (float q = -1.2f; q <= 1.2f; q += .05f) { int v = Try(q); if (v > b) { b = v; autoA = q; } } } if (Mathf.Abs(autoA - a) > .03f) i.move.x = Mathf.Sign(autoA - a) * Mathf.Clamp01(Mathf.Abs(autoA - a) * 5 + .2f); else { i.ad = true; autoT = .7f; } } return i; }
    bool Touch(float x, float y) { for (int r = 0; r < Rh + 2; r++) for (int c = 0; c < Len(r); c++) if (g[r, c] > 0) { float dx = Px(r, c) - x, dy = Py(r) - y; if (dx * dx + dy * dy < 190) return true; } return false; }
    void Cell(float x, float y, out int R_, out int C_) { float b = 1e9f; R_ = C_ = -1; for (int r = 0; r < Rh + 2; r++) for (int c = 0; c < Len(r); c++) if (g[r, c] == 0) { float dx = Px(r, c) - x, dy = Py(r) - y, q = dx * dx + dy * dy; if (q < b) { b = q; R_ = r; C_ = c; } } }

    protected override void Run(float dt, In i)
    {
        Bits(dt, 90); wob -= dt; push = Mathf.MoveTowards(push, 0, dt * 40); for (int n = falls.Count - 1; n >= 0; n--) { var f = falls[n]; f.vy += 420 * dt; f.x += f.vx * dt; f.y += f.vy * dt; if (f.y > 184) { Burst(f.x, 182, 6, Cs[f.c - 1], 60); falls.RemoveAt(n); bip(1300 + falls.Count * 60, 700, .05f, .08f); } }
        if (clear > 0) { clear -= dt; if (clear <= 0) Next(); return; } a = Mathf.Clamp(a + i.move.x * 1.5f * dt, -1.32f, 1.32f);
        if (!fly) { if (i.ad) { fly = true; sx = W / 2; sy = 172; vx = Mathf.Sin(a) * 330; vy = -Mathf.Cos(a) * 330; bip(500, 1300, .09f, .15f); } return; }
        for (int k = 0; k < 4 && fly; k++)
        {
            sx += vx * dt / 4; sy += vy * dt / 4; if (sx < X0 + 8) { sx = X0 + 8; vx = Mathf.Abs(vx); bip(700, 650, .03f, .06f); } if (sx > X0 + D * Cw - 8) { sx = X0 + D * Cw - 8; vx = -Mathf.Abs(vx); bip(700, 650, .03f, .06f); } if (sy > Py(0) && !Touch(sx, sy)) continue;
            fly = false; Cell(sx, sy, out int r, out int c); g[r, c] = now; now = next; var l = Same(r, c);
            if (l.Count >= 3) { foreach (var q in l) { Burst(Px(q.r, q.c), Py(q.r), 7, Cs[g[q.r, q.c] - 1]); g[q.r, q.c] = 0; } score += l.Count * 10; Pop(Px(r, c), Py(r), l.Count * 10); bip(600 + l.Count * 80, 1500, .12f, .2f); Drop(); } else { bip(200, 160, .05f, .12f); wob = .15f; }
            bool any = false; int low = 0; for (int y = 0; y < Rh + 2; y++) for (int x = 0; x < Len(y); x++) if (g[y, x] > 0) { any = true; low = y; } if (!any) { clear = 1.8f; score += 1000; bip(500, 2000, .5f, .3f); feel("이김"); return; } next = Color(); if (now > 0) { bool has = false; foreach (int v in g) has |= v == now; if (!has) now = Color(); }
            if (++shots % 6 == 0) { top += Dy; push = 3; shake = .2f; bip(110, 70, .25f, .3f); } if (Py(low) > 156) { shake = .5f; End(false); return; }
        }
    }
    void Drop() { var ok = new HashSet<(int, int)>(); var l = new List<(int r, int c)>(); for (int c = 0; c < Cw; c++) if (g[0, c] > 0) { l.Add((0, c)); ok.Add((0, c)); } for (int i = 0; i < l.Count; i++) foreach (var n in Near(l[i].r, l[i].c)) if (g[n.r, n.c] > 0 && ok.Add(n)) l.Add(n); int d = 0; for (int r = 0; r < Rh + 2; r++) for (int c = 0; c < Len(r); c++) if (g[r, c] > 0 && !ok.Contains((r, c))) { falls.Add(new Fall { x = Px(r, c), y = Py(r), vx = R(-30, 30), vy = R(-60, 0), c = g[r, c] }); g[r, c] = 0; d++; } if (d > 0) { int v = 20 * (1 << Mathf.Min(d, 9)); score += v; Pop(W / 2, 90, v); if (d >= 3) { Pop(W / 2, 74, "drop"); shake = .2f; feel("좋음"); } } }
    void Ball(float x, float y, int c, float r = 7.6f) { var q = Cs[c - 1]; Disc(x, y, r, Mix(q, Bk, .35f)); Disc(x - .6f, y - .6f, r - 1.3f, q); Disc(x - 2.5f, y - 3, 1.6f, Mix(q, Wh, .8f)); }
    protected override void Paint()
    {
        Grad(0, H, C(30, 60, 130), C(90, 170, 220)); for (int i = 0; i < 12; i++) { float u = Mathf.Repeat(i * .37f + t * .05f, 1); Disc(i * 47 % W, H - u * (H + 20), 3 + i % 4, C(70, 130, 190)); } float x1 = X0 + D * Cw; Fill(X0 - 5, 0, D * Cw + 10, H, C(230, 200, 120)); Fill(X0 - 1, 0, D * Cw + 2, H, C(24, 26, 60)); Fill(X0 - 1, 0, D * Cw + 2, 14 + top, C(150, 110, 70)); for (int i = 0; i < (14 + top) / 7; i++) Fill(X0 - 1, i * 7, D * Cw + 2, 1, C(110, 76, 50)); for (float x = X0; x < x1; x += 6) Fill(x, 164, 3, 1, Rd);
        float o = (shots % 6 == 5 && !fly && Mathf.Repeat(t, .5f) < .25f) ? Mathf.Sin(t * 60) : 0; for (int r = 0; r < Rh + 2; r++) for (int c = 0; c < Len(r); c++) if (g[r, c] > 0) Ball(Px(r, c) + o, Py(r) - push, g[r, c]); foreach (var f in falls) Ball(f.x, f.y, f.c);
        if (mode != Mode.Over) for (int i = 1; i < 6; i++) { float q = i * 9 + Mathf.Repeat(t * 14, 9); Disc(W / 2 + Mathf.Sin(a) * q, 172 - Mathf.Cos(a) * q, .8f, Wh); } Line(W / 2, 172, W / 2 + Mathf.Sin(a) * 15, 172 - Mathf.Cos(a) * 15, 2.4f, C(220, 190, 100)); Disc(W / 2, 178, 12, C(190, 150, 70)); if (fly) Ball(sx, sy, now); else if (now > 0) Ball(W / 2, 172, now); if (next > 0) Ball(W / 2 - 36, 182, next, 6);
        DrawBits(); if (mode == Mode.Demo) return; Put("score", 8, 14); Num(score, 8, 28, Y_); Put("best", 8, 50); Num(Mathf.Max(best, score), 8, 64, Wh); Num(stage, 214, 14, Y_); Put("stage", 226, 14); if (clear > 0) Mid("win", 76);
    }
}
