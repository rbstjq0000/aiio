using System.Collections.Generic;
using UnityEngine;

// 「번개질주」. 앞차 꽁무니에 붙어 있으면 바람을 안 맞아서 번개가 참. 다 차면 Q로 확 나감. 시간 안에 다음 문까지
public class PanCha : Pan
{
    public PanCha(int s) : base(s) { } public override int Title => 3; public override string[] Keys => new[] { "A D", "핸들", "W", "밟기", "S", "멈추기", "Q", "번개" }; protected override float Beat => .115f;
    protected override int[] Tune => tune_; static readonly int[] tune_ = { 64, 0, 64, 71, 0, 69, 67, 0, 64, 0, 64, 67, 69, 0, 71, 0, 62, 0, 62, 69, 0, 67, 66, 0, 62, 66, 69, 74, 73, 0, 69, 0 };
    class Car { public float z, x, v, want, sway; public int c; public bool passed; } readonly List<Car> cars = new List<Car>(); float pos, x, v, clock, volt, boost, spin, said, steer, gate, off, engine, wait ; int rank, stage; string word; readonly float[] turn = new float[64]; readonly float[] rise = new float[64]; public float Wheel => steer; public float Speed => v;
    const float Gate = 2600, Seg = 90; const int Hz = 82;

    int deom;      // 아슬아슬하게 지나친 점수
    protected override void Reset() { cars.Clear(); bits.Clear(); pos = 0; x = 0; v = 0; clock = 38; volt = 0; boost = 0; spin = 0; stage = 1; gate = Gate; wait = 2.2f; said = 0; rank = 20; deom = 0; steer = 0; for (int i = 0; i < 64; i++) { turn[i] = i < 3 ? 0 : i % 4 < 2 ? R(-1, 1) * 1.1f : turn[i - 1] * .3f; rise[i] = i < 3 ? 0 : R(-1, 1); } for (int i = 0; i < 9; i++) New(120 + i * 150); }
    void New(float z) => cars.Add(new Car { z = pos + z, x = R(-.75f, .75f), v = R(88, 128) + stage * 4, want = R(-.75f, .75f), c = rnd.Next(5), sway = R(0, 6) });
    float At(float[] a, float z) { float s = Mathf.Max(0, z) / Seg; int i = (int)s; return Mathf.Lerp(a[i % 64], a[(i + 1) % 64], Mathf.SmoothStep(0, 1, s - i)); }
    protected override In Auto() { var i = new In { move = new Vector2(0, 1) }; float want = -At(turn, pos + 60) * .3f; foreach (var c in cars) { float d = c.z - pos; if (d > 0 && d < 90 && Mathf.Abs(c.x - x) < .38f) want = c.x > 0 ? c.x - .6f : c.x + .6f; } i.move.x = Mathf.Clamp((want - x) * 4 + At(turn, pos + 20) * v / 260, -1, 1); i.bd = volt >= 1; return i; }

    protected override void Run(float dt, In i)
    {
        Bits(dt, 100); said -= dt; if (wait > 0) { float w = wait; wait -= dt; if (Mathf.Ceil(w) != Mathf.Ceil(wait) && wait > 0) bip(500, 500, .12f, .25f); if (wait <= 0) { bip(1000, 1000, .4f, .3f); word = "go"; said = 1; } i = new In(); }
        else clock -= dt; if (clock <= 0) { clock = 0; v = Mathf.MoveTowards(v, 0, 160 * dt); if (v < 4) { End(false); return; } i = new In(); }
        spin = Mathf.Max(0, spin - dt); boost = Mathf.Max(0, boost - dt); steer = Mathf.Lerp(steer, spin > 0 ? 0 : i.move.x, 1 - Mathf.Exp(-9 * dt)); float c0 = At(turn, pos + 10), top = boost > 0 ? 262 : 196; bool grass = Mathf.Abs(x) > 1.02f; if (grass) top = 70;
        float gas = wait > 0 ? 0 : i.move.y > .2f ? 1 : i.move.y < -.2f ? -1 : 0; v += (gas > 0 ? (boost > 0 ? 190 : 74 * (1 - v / 260)) : gas < 0 ? -190 : -34) * dt; if (v > top) v = Mathf.MoveTowards(v, top, (grass ? 230 : 60) * dt); v = Mathf.Max(0, v); if (spin > 0) v = Mathf.MoveTowards(v, 40, 200 * dt);
        x += (steer * 1.55f * Mathf.Clamp01(v / 70) - c0 * v * v / 30000f) * dt; x = Mathf.Clamp(x, -1.7f, 1.7f); pos += v * dt; if (mode == Mode.Play) score = (int)(pos * .5f) + (20 - rank) * 200 + deom; off += c0 * v * dt * .16f; if (grass && v > 30) { shake = .05f; if (Odds(dt * 20)) Burst(W / 2 + R(-14, 14), 182, 2, C(120, 170, 70), 50); }
        if (i.bd && volt >= 1 && boost <= 0) { volt = 0; boost = 2.4f; shake = .2f; bip(200, 1500, .6f, .3f); feel("좋음"); } bool draft = false;
        for (int n = cars.Count - 1; n >= 0; n--)
        {
            var c = cars[n]; c.sway += dt; if (Odds(dt * .25f)) c.want = R(-.75f, .75f); c.x = Mathf.MoveTowards(c.x, c.want, .28f * dt); c.z += c.v * dt; float d = c.z - pos; if (d > 8 && d < 62 && Mathf.Abs(c.x - x) < .24f && v > 90) draft = true;
            if (d < 7 && d > -5 && Mathf.Abs(c.x - x) < .34f && spin <= 0) { if (Mathf.Abs(c.x - x) < .20f && v > c.v) { v = c.v * .55f; c.z = pos + 10; spin = .75f; shake = .4f; Burst(W / 2, 168, 30, Y_, 110); bip(260, 50, .45f, .4f); feel("아야"); } else { x += Mathf.Sign(x - c.x) * .22f; v *= .92f; shake = .15f; bip(400, 160, .1f, .2f); Burst(W / 2, 172, 8, Wh, 60); } }
            if (c.passed && d > 9 && wait <= 0) { c.passed = false; rank = Mathf.Min(20, rank + 1); }      // 도로 앞질리면 등수도 내려감
            if (!c.passed && d < 0) { c.passed = true; if (wait <= 0) { rank = Mathf.Max(1, rank - 1); if (Mathf.Abs(c.x - x) < .46f && spin <= 0) { volt = Mathf.Min(1, volt + .22f); Pop(W / 2, 120, "near"); deom += 100; bip(1500, 2000, .06f, .12f); } } } if (d < -40 || d > 1700) { cars.RemoveAt(n); New(R(520, 1300)); }
        }
        if (draft && boost <= 0) volt = Mathf.Min(1, volt + .34f * dt); if (pos > gate) { gate += Gate + stage * 160; stage++; clock += 22 - Mathf.Min(9, stage); word = "more"; said = 1.4f; bip(700, 1400, .35f, .3f); feel("좋음"); }
        if ((engine -= dt) < 0) { engine = .07f; float hz = 52 + v * .75f + (gas > 0 ? 14 : 0); bip(hz, hz * 1.02f, .08f, .055f); if (Mathf.Abs(steer) > .8f && v > 130 && Mathf.Abs(c0) > .6f) bip(1250, 1180, .06f, .03f); }
    }
    static readonly Color32[] Body = { C(230, 60, 60), C(60, 110, 230), C(240, 200, 60), C(230, 230, 236), C(60, 170, 110) };
    // z 앞이 화면 어디에 보이는지. 멀수록 길이 휘어 보임
    void See(float d, out float sx, out float sy, out float k) { d = Mathf.Max(3, d); k = 16f / (d + 13); sy = Hz + (H - Hz) * k * .98f; float bend = At(turn, pos + d) * .5f + At(turn, pos + d * .5f) * .5f; sx = W / 2 + bend * d * d * .0026f * Mathf.Min(1, k * 9 + .12f) - x * 190 * k; }
    void Auto_(float sx, float sy, float k, Color32 c, float lean, bool me)
    {
        float w = 62 * k, h = 34 * k; if (w < 2) { Fill(sx - 1, sy - 2, 2, 2, c); return; } Fill(sx - w * .52f, sy - h * .22f, w * 1.04f, h * .22f, Bk); Fill(sx - w * .5f, sy - h * .74f, w, h * .52f, c); Fill(sx - w * .5f, sy - h * .74f, w, h * .10f, Mix(c, Wh, .4f)); Fill(sx - w * .36f + lean * w * .06f, sy - h * 1.12f, w * .72f, h * .40f, Mix(c, Bk, .25f)); Fill(sx - w * .30f + lean * w * .06f, sy - h * 1.04f, w * .60f, h * .28f, C(40, 60, 84));
        bool stop = me && v > 5 && boost <= 0 && spin > 0; Fill(sx - w * .46f, sy - h * .54f, w * .18f, h * .16f, stop ? C(255, 120, 100) : Rd); Fill(sx + w * .28f, sy - h * .54f, w * .18f, h * .16f, stop ? C(255, 120, 100) : Rd); Fill(sx - w * .14f, sy - h * .48f, w * .28f, h * .16f, C(60, 130, 80)); if (me) Fill(sx - w * .46f, sy - h * 1.26f, w * .92f, h * .10f, Mix(c, Bk, .45f));
    }
    protected override void Paint()
    {
        int s = shake > 0 ? rnd.Next(-2, 3) : 0; bool dusk = stage % 3 == 2, night = stage % 3 == 0; Grad(0, Hz, night ? C(10, 14, 44) : dusk ? C(240, 130, 90) : C(70, 150, 240), night ? C(50, 50, 110) : dusk ? C(255, 214, 150) : C(200, 232, 255)); for (int i = 0; i < 9; i++) { float mx = Mathf.Repeat(i * 61 - off, W + 120) - 60; int h = 16 + i * 29 % 22; for (int j = 0; j < h; j++) Fill(mx - (h - j) * 1.5f, Hz - j, (h - j) * 3, 1, night ? C(24, 30, 60) : Mix(C(90, 130, 150), C(120, 160, 120), i % 3 * .3f)); }
        for (int y = H - 1; y >= Hz; y--)
        {
            float k = Mathf.Max(.004f, (y - Hz) / ((H - Hz) * .98f)), d = 16f / k - 13; See(d, out float sx, out _, out _); float z = pos + d, half = 190 * k; bool st = Mathf.Repeat(z, 44) < 22; float fog = Mathf.Clamp01(d / 900); Color32 gr = st ? C(86, 170, 78) : C(74, 152, 68), rd = st ? C(100, 100, 108) : C(94, 94, 102), ed = st ? Rd : Wh; if (night) { gr = Mix(gr, Bk, .55f); rd = Mix(rd, Bk, .4f); } var sky = night ? C(50, 50, 110) : dusk ? C(255, 214, 150) : C(200, 232, 255); gr = Mix(gr, sky, fog * .8f); rd = Mix(rd, sky, fog * .8f);
            Fill(0, y, W, 1, gr); Fill(sx - half * 1.08f + s, y, half * 2.16f, 1, Mix(ed, sky, fog * .8f)); Fill(sx - half + s, y, half * 2, 1, rd); if (Mathf.Repeat(z, 36) < 16) { Fill(sx - half * .345f + s, y, Mathf.Max(1, half * .03f), 1, Wh); Fill(sx + half * .32f + s, y, Mathf.Max(1, half * .03f), 1, Wh); } if (Mathf.Abs(z - gate) < 5 + d * .02f) Fill(sx - half + s, y, half * 2, 1, ((int)(z * .5f) & 1) == 0 ? Wh : Y_);
        }
        for (int i = 22; i >= 0; i--) { float z = (Mathf.Floor(pos / 40) + 1 + i) * 40, d = z - pos; int id = (int)(z / 40); See(d, out float sx, out float sy, out float k); float side = (id & 1) == 0 ? -1 : 1, px_ = sx + side * (1.45f + id * 7 % 5 * .16f) * 190 * k; if (id % 5 == 0) { Fill(px_ - 2 * k, sy - 60 * k, 4 * k + 1, 60 * k, C(120, 120, 126)); Fill(px_ - 24 * k, sy - 84 * k, 48 * k, 28 * k, C(40, 110, 70)); Fill(px_ - 18 * k, sy - 74 * k, 36 * k, 5 * k, Wh); } else { Fill(px_ - 3 * k, sy - 30 * k, 6 * k + 1, 30 * k, C(110, 74, 48)); Disc(px_, sy - 52 * k, 24 * k, night ? C(24, 66, 46) : C(44, 120, 60)); Disc(px_ - 6 * k, sy - 60 * k, 14 * k, night ? C(34, 86, 56) : C(70, 156, 74)); } }
        { See(gate - pos, out float sx, out float sy, out float k); if (gate - pos > 6 && gate - pos < 900) { float h = 190 * k; Fill(sx - h * 1.1f, sy - 120 * k, 6 * k + 1, 120 * k, Rd); Fill(sx + h * 1.1f, sy - 120 * k, 6 * k + 1, 120 * k, Rd); Fill(sx - h * 1.1f, sy - 130 * k, h * 2.2f, 24 * k + 1, Y_); } }
        cars.Sort((a, b) => b.z.CompareTo(a.z)); foreach (var c in cars) { float d = c.z - pos; if (d < 2 || d > 800) continue; See(d, out float sx, out float sy, out float k); Auto_(sx + c.x * 190 * k + s, sy, k, Body[c.c], 0, false); }
        float my = H - 10 + (v > 20 ? Mathf.Sin(t * 50) * .6f : 0); if (boost > 0) { for (int q = 0; q < 2; q++) Disc(W / 2 + (q == 0 ? -14 : 14), my - 4, 4 + rnd.Next(4), C(120, 220, 255)); for (int q = 0; q < 14; q++) { float a = R(0, 6.28f), r = R(70, 120); Line(W / 2 + Mathf.Cos(a) * r, 90 + Mathf.Sin(a) * r * .7f, W / 2 + Mathf.Cos(a) * (r + 24), 90 + Mathf.Sin(a) * (r + 24) * .7f, .5f, Wh); } } Auto_(W / 2 + steer * 9 + Mathf.Sin(spin * 30) * spin * 12 + s, my, .92f, C(240, 90, 40), steer, true); DrawBits();
        if (mode == Mode.Demo) return; Put("time", W / 2 - 34, 6); Num(Mathf.CeilToInt(clock), W / 2, 4, clock < 8 && t % .5f < .25f ? Rd : Y_, 2, 2); Num(rank, 8, 6, Wh, 0, 2); Put("rank", rank > 9 ? 42 : 26, 11); Num((int)v, W - 62, 6, Wh, 3); Put("km", W - 34, 6); Fill(W - 70, 22, 62, 7, Wh); Fill(W - 69, 23, 60, 5, Bk); Fill(W - 69, 23, 60 * (boost > 0 ? boost / 2.4f : volt), 5, volt >= 1 && t % .3f < .15f ? Wh : Y_);
        if (wait > 0) Num(Mathf.CeilToInt(wait), W / 2 - 12, 60, Y_, 0, 3); else if (said > 0) Mid(word, 60);
    }
}
