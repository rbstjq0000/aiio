using UnityEngine;

// 「콩알대포」. 덕배랑 번갈아 쏨. 각도 맞추고 꾹 눌렀다 놓으면 날아감. 바람은 차례마다 바뀌고, 땅이 파여서 떨어뜨릴 수도 있음
public class PanDae : Pan
{
    public PanDae(int s) : base(s) { } public override int Title => 5; public override string[] Keys => new[] { "A D", "움직이기", "W S", "각도", "Space", "꾹 눌러 쏘기", "Q", "두 발" }; float hard = .2f; public override float Hard { get => hard; set => hard = value; }
    protected override int[] Tune => tune_; static readonly int[] tune_ = { 60, 0, 0, 64, 67, 0, 64, 0, 65, 0, 0, 69, 72, 0, 69, 0, 62, 0, 0, 65, 69, 0, 65, 0, 67, 0, 71, 0, 74, 0, 0, 0 }; protected override float Beat => .17f;
    const int VW = 440, VH = 250, Sea = 236; const float G = 95; readonly byte[] land = new byte[VW * VH]; class Tank { public float x, y, ang = 45, hp = 100, show = 100, fuel, vy, hurt, fell; public int dir = 1, two = 2; public float last; public Color32 c; } readonly Tank[] tk = new Tank[2];
    int who, phase; float pow, wind, clock, wait, camX, camY, sx, sy, vx, vy; bool dbl, charging, second; int shots; float aimA, aimP, err; bool thought;       // phase 0 겨눔 1 날아감 2 가라앉음 3 끝
    bool Solid(int x, int y) => x >= 0 && x < VW && y >= 0 && y < VH && land[y * VW + x] > 0;

    protected override void Reset()
    {
        bits.Clear(); System.Array.Clear(land, 0, land.Length); float a = R(0, 6), b = R(0, 6), c = R(0, 6), hill = R(20, 58); for (int x = 0; x < VW; x++) { float u = (x - VW / 2) / (VW / 2f), h = 168 + 16 * Mathf.Sin(x * .021f + a) + 8 * Mathf.Sin(x * .05f + b) - hill * Mathf.Exp(-u * u * 9); if (Mathf.Abs(u) > .93f) h += (Mathf.Abs(u) - .93f) * 1300; for (int y = Mathf.Max(0, (int)h); y < VH; y++) land[y * VW + x] = (byte)(y - h < 3 ? 1 : 2); }
        for (int k = 0; k < 2; k++) { float X = 150 + k * 130 + R(-20, 20), Y = R(66, 86), w = R(24, 36); for (int x = (int)(X - w); x < X + w; x++) for (int y = 0; y < 9 - Mathf.Abs(x - X) * .16f; y++) Set(x, (int)Y + y, y < 2 ? 1 : 2); }      // 떠 있는 땅
        tk[0] = new Tank { x = R(46, 80), dir = 1, c = C(230, 74, 60) }; tk[1] = new Tank { x = VW - R(46, 80), dir = -1, c = C(70, 120, 230) }; foreach (var q in tk) { q.y = 60; while (!Solid((int)q.x, (int)q.y + 1)) q.y++; } who = rnd.Next(2); err = Mathf.Lerp(76, 10, hard); shots = 0; Turn(who);
    }
    void Set(int x, int y, int v) { if (x >= 0 && x < VW && y >= 0 && y < VH) land[y * VW + x] = (byte)v; }
    void Turn(int w) { who = w; phase = 0; clock = 20; pow = 0; charging = dbl = second = thought = false; tk[w].fuel = 40; wind = Mathf.Round(R(-1, 1) * 10) / 10; if (Mathf.Abs(wind) < .15f) wind = 0; wait = 0; Pop(tk[w].x, tk[w].y - 30, "turn" + w); }
    static Vector2 Mouth(Tank q) { float a = q.ang * Mathf.Deg2Rad; return new Vector2(q.x + Mathf.Cos(a) * 11 * q.dir, q.y - 7 - Mathf.Sin(a) * 11); }
    // 쏴 보면 어디 떨어질까
    Vector2 Try(Tank q, float ang, float p) { float a = ang * Mathf.Deg2Rad, x = q.x + Mathf.Cos(a) * 11 * q.dir, y = q.y - 7 - Mathf.Sin(a) * 11, u = Mathf.Cos(a) * p * 245 * q.dir, v = -Mathf.Sin(a) * p * 245; for (int i = 0; i < 400; i++) { u += wind * 26 * .02f; v += G * .02f; x += u * .02f; y += v * .02f; if (y > Sea || x < -60 || x > VW + 60) break; if (Solid((int)x, (int)y)) break; } return new Vector2(x, y); }
    void Think(int w) { thought = true; var q = tk[w]; var o = tk[1 - w]; float best = 1e9f, off = R(-1, 1) * err; if (w == 1) err *= Mathf.Lerp(.86f, .5f, hard); q.dir = o.x > q.x ? 1 : -1; for (float a = 22; a < 80; a += 6) for (float p = .25f; p <= 1; p += .025f) { var h = Try(q, a, p); float d = Mathf.Abs(h.x - o.x - (w == 1 ? off : 0)) + Mathf.Abs(h.y - o.y) * .6f; if (d < best) { best = d; aimA = a; aimP = p; } } }
    In Head(int w) { var i = new In(); if (phase != 0) return i; if (!thought) Think(w); var q = tk[w]; wait += .016f; if (wait < .7f) return i; float d = aimA - q.ang; if (Mathf.Abs(d) > 1 && !charging) i.move.y = Mathf.Sign(d); else if (pow < aimP) i.a = true; if (w == 1 && q.two > 0 && q.hp < 60 && !dbl && !charging) i.bd = true; return i; }
    protected override In Auto() => who == 0 ? Head(0) : default;

    protected override void Run(float dt, In i)
    {
        Bits(dt, 90); foreach (var q in tk) { q.show = Mathf.MoveTowards(q.show, q.hp, dt * 40); q.hurt -= dt; } var me = tk[who]; if (who == 1) i = Head(1);
        foreach (var q in tk) { bool on = Solid((int)q.x, (int)q.y + 1) || Solid((int)q.x - 3, (int)q.y + 1) || Solid((int)q.x + 3, (int)q.y + 1); if (!on) { q.vy += G * 1.4f * dt; q.y += q.vy * dt; q.fell += q.vy * dt; for (int k = 0; k < 6 && Solid((int)q.x, (int)q.y); k++) q.y--; } else { if (q.fell > 26) { Hurt(q, (q.fell - 20) * .5f); } q.fell = q.vy = 0; } if (q.y > Sea && q.hp > 0) { q.hp = 0; Pop(q.x, Sea - 40, "fall"); for (int k = 0; k < 20; k++) bits.Add(new Bit { x = q.x + R(-8, 8), y = Sea, vx = R(-30, 30), vy = R(-90, -30), life = .8f, c = C(180, 220, 255) }); bip(700, 100, .5f, .3f); } }
        float tx = me.x, ty = me.y; if (phase == 1) { tx = sx; ty = sy; } camX = Mathf.Lerp(camX, Mathf.Clamp(tx + (phase == 0 ? me.dir * 40 : 0) - W / 2, 0, VW - W), 1 - Mathf.Exp(-6 * dt)); camY = Mathf.Lerp(camY, Mathf.Clamp(ty - 105, -200, VH - 168), 1 - Mathf.Exp(-6 * dt));
        if (phase == 0)
        {
            clock -= dt; if (!charging)
            {
                if (Mathf.Abs(i.move.x) > .3f) { int s = i.move.x > 0 ? 1 : -1; if (me.dir != s) me.dir = s; else if (me.fuel > 0) { float nx = me.x + s * 22 * dt; int up = 0; while (up < 4 && Solid((int)nx, (int)me.y - up)) up++; if (up < 4 && nx > 6 && nx < VW - 6) { me.x = nx; me.y -= up; if (!Solid((int)me.x, (int)me.y + 1)) for (int k = 0; k < 4 && !Solid((int)me.x, (int)me.y + 1); k++) me.y++; me.fuel -= 22 * dt; if (Mathf.Repeat(t, .12f) < dt) bip(90, 80, .05f, .08f); } } }
                if (Mathf.Abs(i.move.y) > .3f) { me.ang = Mathf.Clamp(me.ang + i.move.y * 38 * dt, 5, 85); if (Mathf.Repeat(t, .09f) < dt) bip(1000, 1000, .012f, .06f); } if (i.bd && me.two > 0) { dbl = !dbl; bip(600, 800, .06f, .15f); }
            }
            if (i.a || charging && clock > 0 && i.a) { if (!charging) charging = true; pow = Mathf.Min(1, pow + dt * .62f); bip(180 + pow * 500, 190 + pow * 500, .03f, .05f); } if (charging && (!i.a || pow >= 1) || clock < 0) { if (clock < 0 && !charging) { Turn(1 - who); return; } me.last = pow; if (dbl) me.two--; Fire(); }
        }
        else if (phase == 1)
        {
            for (int k = 0; k < 3 && phase == 1; k++) { float h = dt / 3; vx += wind * 26 * h; vy += G * h; sx += vx * h; sy += vy * h; bool hit = Solid((int)sx, (int)sy); foreach (var q in tk) if ((new Vector2(q.x, q.y - 5) - new Vector2(sx, sy)).magnitude < 8 && (q != me || vy > 0)) hit = true; if (hit) Boom(); else if (sy > Sea || sx < -70 || sx > VW + 70) { if (sy > Sea && sx > 0 && sx < VW) for (int j = 0; j < 14; j++) bits.Add(new Bit { x = sx + R(-4, 4), y = Sea, vx = R(-20, 20), vy = R(-80, -20), life = .7f, c = C(180, 220, 255) }); Pop(Mathf.Clamp(sx, camX + 20, camX + W - 20), Mathf.Min(sy, Sea) - 20, "miss"); phase = 2; wait = 0; } }
            if (Mathf.Repeat(t, .04f) < dt) bits.Add(new Bit { x = sx, y = sy, life = .35f, c = C(230, 230, 230) });
        }
        else if (phase == 2)
        {
            wait += dt; if (dbl && !second && wait > .5f && tk[1 - who].hp > 0 && me.hp > 0) { second = true; Fire(); return; } if (wait > 1.1f && tk[0].vy == 0 && tk[1].vy == 0 || wait > 3.5f) { if (tk[0].hp <= 0 || tk[1].hp <= 0) { bool w = tk[0].hp > 0; hard = Mathf.Clamp(hard + (w ? .15f : -.08f), .05f, 1); if (w) score += 2000 + (int)tk[0].hp * 20; End(w); } else Turn(1 - who); }
        }
    }
    void Fire() { var q = tk[who]; var m = Mouth(q); float a = q.ang * Mathf.Deg2Rad, p = q.last * 245; sx = m.x; sy = m.y; vx = Mathf.Cos(a) * p * q.dir; vy = -Mathf.Sin(a) * p; phase = 1; charging = false; shots++; bip(260, 60, .2f, .3f); Burst(sx, sy, 10, C(255, 220, 120), 50); }
    void Hurt(Tank q, float d) { d = Mathf.Min(q.hp, Mathf.Round(d)); if (d < 1) return; q.hp -= d; q.hurt = .5f; Pop(q.x, q.y - 22, (int)d); if (q == tk[1]) { score += (int)d * 20; if (d > 24) { Pop(q.x, q.y - 36, "direct"); feel("좋음"); } } else feel("아야"); }
    void Boom()
    {
        float r = 17; for (int y = -18; y <= 18; y++) for (int x = -18; x <= 18; x++) { float d = x * x + y * y; int X = (int)sx + x, Y = (int)sy + y; if (d < r * r) Set(X, Y, 0); else if (d < (r + 1.6f) * (r + 1.6f) && Solid(X, Y)) Set(X, Y, 3); } foreach (var q in tk) { float d = (new Vector2(q.x, q.y - 4) - new Vector2(sx, sy)).magnitude; if (d < 25) Hurt(q, Mathf.Lerp(36, 6, Mathf.InverseLerp(5, 25, d))); }
        shake = .3f; bip(140, 40, .35f, .35f); Burst(sx, sy, 34, C(255, 180, 60), 110); Burst(sx, sy, 20, C(120, 84, 50), 80); phase = 2; wait = 0;
    }
    void Body(Tank q) { float x = q.x - camX + (q.hurt > 0 ? rnd.Next(-1, 2) : 0), y = q.y - camY; var m = Mouth(q); Line(x, y - 7, m.x - camX, m.y - camY, 1.6f, Mix(q.c, Bk, .45f)); Disc(x, y - 6, 6, q.c); Disc(x + q.dir * 1.5f, y - 8, 2.4f, Mix(q.c, Wh, .5f)); Fill(x - 8, y - 3, 17, 4, Mix(q.c, Bk, .55f)); for (int k = -2; k < 3; k++) Disc(x + k * 3.6f, y - .5f, 1.6f, C(60, 60, 70)); Fill(x + q.dir * 2 - 1, y - 8, 2, 2, Bk); Fill(x - 13, y + 5, 27, 5, Bk); float u = q.show / 100; Fill(x - 12, y + 6, 25 * u, 3, u > .5f ? C(90, 220, 90) : u > .25f ? Y_ : Rd); }
    protected override void Paint()
    {
        int cx = (int)camX, cy = (int)camY, s = shake > 0 ? rnd.Next(-3, 4) : 0; Grad(0, H, C(96, 160, 230), C(214, 236, 250)); for (int k = 0; k < 5; k++) { float x = Mathf.Repeat(k * 97 - camX * .3f + t * wind * 9, W + 60) - 30, y = 22 + k * 17 % 52 - camY * .15f; Disc(x, y, 7, Wh); Disc(x + 9, y - 3, 9, Wh); Disc(x + 19, y, 6, Wh); } for (int x = 0; x < W; x++) Fill(x, 128 - cy * .3f + 12 * Mathf.Sin((x + camX * .4f) * .03f), 1, H, C(150, 196, 200));
        for (int y = 0; y < 168; y++) { int Y = y + cy; if (Y < 0) continue; for (int x = 0; x < W; x++) { int X = x + cx + s; if (Y >= Sea && (Y >= VH || !Solid(X, Y))) { Dot(x, y, Y < Sea + 2 + (int)(1.5f * Mathf.Sin(X * .2f + t * 3)) ? C(200, 232, 255) : C(50, 120, 200)); continue; } if (Y >= VH || X < 0 || X >= VW) continue; int v = land[Y * VW + X]; if (v == 0) continue; Dot(x, y, v == 1 ? C(110, 196, 80) : v == 3 ? C(84, 56, 36) : (X * 7 + Y * 13) % 19 == 0 ? C(136, 96, 60) : (X + Y / 3) % 23 == 0 ? C(180, 132, 84) : C(160, 114, 70)); } }
        foreach (var q in tk) if (q.y < VH + 20) Body(q); if (phase == 1) { Disc(sx - cx, sy - cy, 3, Bk); Disc(sx - cx - 1, sy - cy - 1, 1, Wh); if (sy < cy) Fill(sx - cx - 2, 2, 5, 3, Rd); } foreach (var b in bits) { b.x -= cx; b.y -= cy; } DrawBits(); foreach (var b in bits) { b.x += cx; b.y += cy; }
        var me = tk[who]; if (phase == 0) { var m = Mouth(me); float a = me.ang * Mathf.Deg2Rad; for (int k = 2; k < 6; k++) Dot((int)(m.x - cx + Mathf.Cos(a) * k * 5 * me.dir), (int)(m.y - cy - Mathf.Sin(a) * k * 5), Rd); }
        Fill(0, 168, W, 24, C(52, 58, 84)); Fill(0, 168, W, 1, C(150, 160, 190)); var p = tk[0]; Put("ang", 5, 174); Num(Mathf.RoundToInt(p.ang), 31, 174, Y_); Put("pow", 52, 174); Fill(66, 174, 104, 11, Bk); if (who == 0) Fill(67, 175, 102 * pow, 9, Mix(C(250, 220, 80), Rd, pow)); for (int k = 1; k < 4; k++) Fill(67 + k * 25.5f, 175, 1, 9, C(110, 116, 140)); if (p.last > 0) Fill(66 + 102 * p.last, 172, 2, 15, Wh); Put("two", 176, 174, dbl && who == 0 ? Y_ : p.two > 0 ? Wh : C(100, 104, 120)); Num(p.two, 204, 174, dbl && who == 0 ? Y_ : Wh); Put("fuel", 217, 171); Fill(217, 184, 35, 4, Bk); Fill(217, 184, 35 * Mathf.Max(0, p.fuel) / 40, 4, C(120, 200, 250));
        Fill(98, 3, 60, 14, C(30, 40, 70)); Put("wind", 101, 5); int n = Mathf.RoundToInt(Mathf.Abs(wind) * 10); Num(n, 138, 5, Wh); if (n > 0) { float x0 = 131, d = Mathf.Sign(wind); Line(x0 - 3 * d, 10, x0 + 3 * d, 10, .5f, Y_); Line(x0 + 3 * d, 10, x0 + d, 8, .5f, Y_); Line(x0 + 3 * d, 10, x0 + d, 12, .5f, Y_); } if (phase == 0 && who == 0) Num(Mathf.CeilToInt(Mathf.Max(0, clock)), 236, 5, clock < 5 ? Rd : Wh);
    }
}
