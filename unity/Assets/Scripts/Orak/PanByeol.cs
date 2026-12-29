using System.Collections.Generic;
using UnityEngine;

// 「별똥대 2」. 비행기 쏘기. 총알을 스치면 점수가 붙고, 스칠수록 몰아 쏘기가 참
public class PanByeol : Pan
{
    public PanByeol(int s) : base(s) { } public override int Title => 0; public override string[] Keys => new[] { "WASD", "움직이기", "Space", "쏘기", "Q", "몰아 쏘기" }; protected override float Beat => .125f;
    protected override int[] Tune => tune_; static readonly int[] tune_ = { 57, 0, 64, 0, 69, 0, 64, 67, 65, 0, 60, 0, 57, 60, 62, 0, 55, 0, 62, 0, 67, 0, 62, 65, 64, 0, 59, 0, 64, 66, 68, 0 };
    static readonly string[] Me_ = { ".....w.....", "....wcw....", "....wcw....", "...rwcwr...", "...rwwwr...", ".b.wwwww.b.", ".bwweeeww.b", "bbwweeewwbb", "bb.wrwrw.bb", "b...o.o...b" }, E0 = { "r..rrr..r", "rr.ryr.rr", ".rrryrrr.", "..rrrrr..", ".rr.k.rr.", "r...r...r" }, E1 = { "..ppppp..", ".ppwpwpp.", "ppppppppp", "p.pPPPp.p", "p..p.p..p", "..p...p.." }, E2 = { "g...g...g", "gg.ggg.gg", ".ggwgwgg.", "..ggggg..", ".g.ggg.g.", "g...g...g" };
    static readonly string[] Big = { "......eeeeee......", "....eeEEEEEEee....", "..eeEEryyyyrEEee..", ".eEEEEryrryrEEEEe.", "eEEEEEryyyyrEEEEEe", "eEkkEEErrrrEEEkkEe", "eEkkEEEEEEEEEEkkEe", ".eEEE.eEEEEe.EEEe.", "..ee...eEEe...ee..", ".......okko......." };
    class Foe { public float x, y, t, hp, ox, oy, fire, hurt; public int k, path; } class Shot { public float x, y, vx, vy; public bool mine, near; } class Gem { public float x, y, t; public bool up; }
    readonly List<Foe> foes = new List<Foe>(); readonly List<Shot> shots = new List<Shot>(); readonly List<Gem> gems = new List<Gem>(); float x, y, cool, safe, heat, burst, spawn, say, die; int lives, lv, wave, left, path; string word;

    // 이야기에서 할 때. two면 셋째 판부터 바로 나오고, 왕을 잡아도 뒤에 또 나옴. cap이 있으면 그 판부터는 판마다 확 매워져서 아무리 잘해도 오래 못 감
    public float quick = 1, soft = 1; public int cap; public int Wave => wave; float Over_ => cap > 0 ? Mathf.Max(0, wave - cap + 1) * (wave > cap + 3 ? 2 : 1) : 0; bool two; public bool Full => heat >= 1; public bool Dying => die > 0; public int lives_ { set => lives = value; } public void Begin(bool two) { this.two = two; quick = 1; soft = two ? .62f : .45f; lives = two ? 2 : 1; if (two) { wave = 2; lv = 2; } } public void Hit() { if (die <= 0) { safe = 0; Die(); } }
    public void On_() { mode = Mode.Play; won = record = false; lives = 1; die = 0; x = W / 2; y = 160; safe = 2.4f; lv = Mathf.Max(2, lv); heat = Mathf.Max(heat, .5f); foreach (var s in shots) if (!s.mine) Burst(s.x, s.y, 1, Wh); shots.RemoveAll(s => !s.mine); } public void Help() { soft = Mathf.Max(.25f, soft * .86f); lv = Mathf.Max(3, lv); heat = 1; }      // 백 원 더. 하던 데서 이어 하고 점수도 그대로
    protected override void Reset() { two = false; cap = 0; quick = soft = 1; foes.Clear(); shots.Clear(); gems.Clear(); bits.Clear(); x = W / 2; y = 160; cool = 0; safe = 1.5f; heat = 0; burst = 0; lives = 3; lv = 1; wave = 0; left = 0; spawn = .8f; say = 0; die = 0; }
    protected override In Auto()
    {
        var i = new In { a = true }; float bx = 0, by = 0; foreach (var s in shots) if (!s.mine) { float dx = x - s.x, dy = y - s.y, d = Mathf.Max(4, Mathf.Sqrt(dx * dx + dy * dy)); if (d < 34) { bx += dx / d / d * 22; by += dy / d / d * 14; } }
        Foe f = null; foreach (var e in foes) if (e.y < y - 10 && (f == null || Mathf.Abs(e.x - x) < Mathf.Abs(f.x - x))) f = e; if (f != null) bx += Mathf.Clamp((f.x - x) / 26, -1, 1) * .8f; by += (158 - y) / 40; i.move = Vector2.ClampMagnitude(new Vector2(bx, -by), 1); i.bd = heat >= 1 && foes.Count > 3; return i;
    }
    protected override void Run(float dt, In i)
    {
        Bits(dt); say -= dt; safe -= dt; cool -= dt; burst -= dt; if (die > 0) { die -= dt; if (die <= 0) { if (--lives < 0) { End(false); return; } x = W / 2; y = 160; safe = 2; lv = Mathf.Max(1, lv - 1); } }
        else
        {
            var m = Vector2.ClampMagnitude(i.move, 1) * (i.a ? 92 : 124) * dt; x = Mathf.Clamp(x + m.x, 8, W - 8); y = Mathf.Clamp(y - m.y, 30, H - 10); if (i.bd && heat >= 1) { heat = 0; burst = 1.6f; safe = Mathf.Max(safe, 1.7f); shake = .3f; bip(200, 1600, .35f, .3f); foreach (var s in shots) if (!s.mine) { Burst(s.x, s.y, 2, Y_); score += 10; } shots.RemoveAll(s => !s.mine); }
            if (burst > 0 && cool <= 0) { cool = .035f; for (int k = -3; k <= 3; k++) shots.Add(new Shot { x = x + k * 3, y = y - 6, vx = k * 26, vy = -330, mine = true }); bip(900, 500, .04f, .05f); }
            else if (i.a && cool <= 0) { cool = .115f * quick; for (int k = 0; k < lv; k++) { float q = k - (lv - 1) * .5f; shots.Add(new Shot { x = x + q * 5, y = y - 6, vx = q * 14, vy = -270, mine = true }); } bip(1300, 700, .05f, .045f); }
        }
        if (left <= 0 && foes.Count == 0) { wave++; path = rnd.Next(4); bool b = wave % 4 == 0 || two && wave > 4; left = b ? two && wave > 4 ? 2 : 1 : 7 + Mathf.Min(8, wave); spawn = 1.1f; word = b ? "boss" : null; say = 1.3f; if (wave > 1) score += 200; }
        if ((spawn -= dt) < 0 && left > 0) { left--; if (wave % 4 == 0 || two && wave > 4) foes.Add(new Foe { k = 3, x = W / 2, y = -16, hp = (60 + wave * 8) * soft, fire = 1.2f, t = left * 3.9f }); else { spawn = .24f; int k = (wave + left / 4) % 3; bool r = left % 2 == 0 && path == 2; foes.Add(new Foe { k = k, path = path, ox = path == 1 ? (left % 5 + .5f) * W / 5 : r ? W - 40 : 40, x = -20, y = -12, hp = k == 1 ? 3 : 1, fire = R(.6f, 2.4f) }); if (left % 6 == 0) spawn = 1.0f; } }
        for (int n = foes.Count - 1; n >= 0; n--)
        {
            var f = foes[n]; f.t += dt; f.hurt -= dt; float tt = f.t;
            if (f.k == 3) { f.y = Mathf.Min(38, f.y + 34 * dt); f.x = W / 2 + Mathf.Sin(tt * .8f) * 76; if ((f.fire -= dt) < 0) { bool ring = (int)(tt / 3) % 2 == 0; f.fire = (ring ? .85f : .16f) / (1 + Over_ * .5f); if (ring) for (int k = 0; k < 14; k++) { float a = k * 6.283f / 14 + tt; shots.Add(new Shot { x = f.x, y = f.y, vx = Mathf.Cos(a) * 58, vy = Mathf.Sin(a) * 58 }); } else { float a = 1.57f + Mathf.Sin(tt * 3) * .8f; shots.Add(new Shot { x = f.x, y = f.y + 8, vx = Mathf.Cos(a) * 92, vy = Mathf.Sin(a) * 92 }); } bip(300, 220, .06f, .06f); } }
            else
            {
                float v = 1 + wave * .04f; switch (f.path) { case 0: f.y = -12 + tt * 52 * v; f.x = W / 2 + Mathf.Sin(tt * 1.9f) * 96; break; case 1: f.y = tt < 1.2f ? -12 + tt * 60 : 60 + Mathf.Max(0, tt - 3) * 120 * v; f.x = f.ox + Mathf.Sin(tt * 2.4f) * 12; break; case 2: f.y = -12 + tt * 66 * v; f.x = f.ox + (f.ox < 128 ? 1 : -1) * Mathf.Sin(Mathf.Min(1, tt / 2.4f) * 1.57f) * 170 * (tt / 3); break; default: { float a = tt * 1.7f; f.x = W / 2 - 100 + tt * 40 + Mathf.Cos(a) * 34; f.y = 50 + Mathf.Sin(a) * 34 + tt * 6; break; } }
                if ((f.fire -= dt) < 0 && f.y > 0 && f.y < 120) { f.fire = R(1.4f, 3.2f) / (1 + wave * .05f + Over_ * 1.1f); var d = new Vector2(x - f.x, y - f.y).normalized * (62 + wave * 3) * (1 + Over_ * .3f); shots.Add(new Shot { x = f.x, y = f.y, vx = d.x, vy = d.y }); }
                if (f.y > H + 14 || f.x < -60 || f.x > W + 60) { foes.RemoveAt(n); continue; }
            }
            if (die <= 0 && safe <= 0 && Mathf.Abs(f.x - x) < (f.k == 3 ? 20 : 8) && Mathf.Abs(f.y - y) < (f.k == 3 ? 12 : 8)) Die();
        }
        for (int n = shots.Count - 1; n >= 0; n--)
        {
            var s = shots[n]; s.x += s.vx * dt; s.y += s.vy * dt; if (s.x < -6 || s.x > W + 6 || s.y < -8 || s.y > H + 6) { shots.RemoveAt(n); continue; }
            if (s.mine) { for (int k = foes.Count - 1; k >= 0; k--) { var f = foes[k]; float rx = f.k == 3 ? 19 : 7, ry = f.k == 3 ? 10 : 6; if (Mathf.Abs(s.x - f.x) > rx || Mathf.Abs(s.y - f.y) > ry) continue; shots.RemoveAt(n); f.hp--; f.hurt = .06f; if (f.hp <= 0) Kill(f, k); else Burst(s.x, s.y, 1, Wh, 40); break; } continue; }
            if (die > 0 || safe > 0) continue; float dx = s.x - x, dy = s.y - y, q = dx * dx + dy * dy; if (q < 9) { Die(); shots.RemoveAt(n); } else if (q < 150 && !s.near) { s.near = true; score += 30; heat = Mathf.Min(1, heat + .07f); Burst(s.x, s.y, 2, Wh, 30); bip(1800, 2200, .03f, .05f); if (heat >= 1) bip(700, 1400, .2f, .15f); }
        }
        for (int n = gems.Count - 1; n >= 0; n--) { var g = gems[n]; g.t += dt; g.y += 40 * dt; if (Mathf.Abs(g.x - x) < 13 && Mathf.Abs(g.y - y) < 13 && die <= 0) { gems.RemoveAt(n); if (g.up && lv < 5) { lv++; bip(600, 1200, .15f, .2f); feel("좋음"); } else { int v = 100 + (int)(H - g.y); score += v; Pop(g.x, g.y, v); bip(1000, 1500, .06f, .1f); } } else if (g.y > H + 8) gems.RemoveAt(n); }
    }
    void Kill(Foe f, int k) { foes.RemoveAt(k); Burst(f.x, f.y, f.k == 3 ? 60 : 12, f.k == 0 ? Rd : Y_, f.k == 3 ? 130 : 70); score += f.k == 3 ? 3000 : 100 * (f.k + 1); shake = f.k == 3 ? .5f : shake; bip(f.k == 3 ? 220 : 420, 60, f.k == 3 ? .6f : .14f, .22f); if (f.k == 3) { feel("좋음"); for (int i = 0; i < 6; i++) gems.Add(new Gem { x = f.x + R(-24, 24), y = f.y + R(-8, 8), up = i == 0 }); } else if (Odds(.22f)) gems.Add(new Gem { x = f.x, y = f.y, up = Odds(.22f) }); }
    void Die() { die = 1.1f; Burst(x, y, 34, C(255, 170, 60), 110); shake = .35f; bip(500, 50, .5f, .35f); feel("아야"); }
    protected override void Paint()
    {
        Grad(0, H, C(6, 8, 30), C(24, 14, 60)); for (int i = 0; i < 60; i++) { int z = 1 + i % 3; Dot(i * 73 % W, (int)Mathf.Repeat(i * 41 + t * 22 * z, H), z == 3 ? Wh : z == 2 ? C(150, 160, 220) : C(80, 80, 140)); } int o = shake > 0 ? rnd.Next(-2, 3) : 0;
        foreach (var g in gems) { if (g.up) { Fill(g.x - 5, g.y - 5, 11, 11, Rd); Fill(g.x - 4, g.y - 4, 9, 9, Y_); Fill(g.x - 1, g.y - 3, 3, 7, Rd); Fill(g.x - 3, g.y - 1, 7, 2, Rd); } else { float w = Mathf.Abs(Mathf.Cos(g.t * 6)) * 3; Fill(g.x - w, g.y - 3, w * 2 + 1, 7, Y_); } }
        foreach (var f in foes) Spr(f.k == 0 ? E0 : f.k == 1 ? E1 : f.k == 2 ? E2 : Big, f.x + o, f.y, 2, false, false, f.hurt > 0 ? Wh : (Color32?)null);
        foreach (var s in shots) if (s.mine) { Fill(s.x - 1, s.y - 4, 2, 7, C(150, 250, 255)); } else { Disc(s.x, s.y, 3, C(255, 80, 120)); Disc(s.x, s.y, 1, Wh); }
        if (die <= 0 && (safe <= 0 || Mathf.Repeat(safe, .16f) < .09f)) { Spr(Me_, x + o, y, 2); Fill(x - 4, y + 9, 2, 3 + (int)(t * 30) % 4, Y_); Fill(x + 3, y + 9, 2, 3 + (int)(t * 30) % 4, Y_); } DrawBits();
        if (mode != Mode.Play) return; Num(score, 6, 5, Wh, 6); Put("best", W - 82, 5); Num(Mathf.Max(best, score), W - 54, 5, Y_, 6); for (int i = 0; i < lives; i++) Spr(Me_, 12 + i * 14, H - 9); Fill(W - 68, H - 12, 62, 7, Wh); Fill(W - 67, H - 11, 60, 5, Bk); Fill(W - 67, H - 11, 60 * heat, 5, heat >= 1 && t % .3f < .15f ? Wh : Rd);
        if (say > 0) { if (word != null) Mid(word, 84, W / 2, Rd); else { Num(wave, W / 2 - 22, 84, Y_); Put("wave", W / 2 - 6 + (wave > 9 ? 8 : 0), 84); } }
    }
}
