using System;
using System.Collections.Generic;
using UnityEngine;

// 오락기 「방구차 대작전」. 소독차를 좌우로 몰면서 연기를 뿜어 모기를 잡음. 연기는 통에 든 만큼만 나와서 아껴 써야 함
public class Banggu
{
    public const int W = 256, H = 192, First = 98800;
    public enum Mode { Demo, Play, Over }
    public Mode mode; public int score, best; public bool record, top; public float shake;
    public Action<float, float, float, float> bip = (a, b, c, d) => { };
    public readonly Color32[] px = new Color32[W * H];

    struct Box { public int x, y, w, h; }
    class Smoke { public float x, y, t, life, r0, r1; public int chain; }
    class Mos { public float x, y, vx, t, dive, tx, hp, hurt; public bool king, diving; }
    class Coil { public float x, y; }

    readonly Dictionary<string, Box> at = new Dictionary<string, Box>(); readonly Color32[] sheet, bg; readonly int sw, sh; readonly System.Random rnd = new System.Random();
    readonly List<Smoke> smoke = new List<Smoke>(); readonly List<Mos> mos = new List<Mos>(); readonly List<Coil> coils = new List<Coil>();
    float x = 60, v, dir = 1, gas = 1, puff, safe, twice, t, said, wait, spawn, tune; int wave, lives, left, note; string say; bool choked;

    public Banggu(Texture2D s, Texture2D b, string rects)
    {
        sheet = s.GetPixels32(); bg = b.GetPixels32(); sw = s.width; sh = s.height;
        foreach (var l in rects.Split('\n')) { var q = l.Trim().Split(' '); if (q.Length == 5) at[q[0]] = new Box { x = int.Parse(q[1]), y = int.Parse(q[2]), w = int.Parse(q[3]), h = int.Parse(q[4]) }; }
        Demo();
    }

    float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a);

    public void Demo() { Reset(); mode = Mode.Demo; wave = 2; left = 5; }
    public void Play() { Reset(); mode = Mode.Play; Next(); }
    void Reset() { smoke.Clear(); mos.Clear(); coils.Clear(); x = 60; v = 0; gas = 1; lives = 3; score = 0; wave = 0; left = 0; safe = 1; twice = 0; said = 0; record = top = choked = false; t = 0; note = 0; }

    void Say(string s, float sec) { say = s; said = sec; }

    void Next()
    {
        wave++; bool king = wave % 4 == 0; left = king ? 4 : 5 + wave * 2; spawn = .8f; Say(king ? "boss" : "wave", 1.4f); bip(520, 1040, .28f, .35f);
        if (king) mos.Add(new Mos { x = W / 2, y = -20, king = true, hp = 10 + wave, dive = 4, vx = 30 });
    }

    // move는 -1~1, fire는 누르고 있는지
    public void Step(float dt, float move, bool fire)
    {
        dt = Mathf.Min(dt, .05f); t += dt; said -= dt; shake = Mathf.Max(0, shake - dt); safe = Mathf.Max(0, safe - dt); twice = Mathf.Max(0, twice - dt);
        if (mode == Mode.Over) { Float(dt); return; }
        if (mode == Mode.Demo)
        {
            Mos near = null; foreach (var m in mos) if (near == null || Mathf.Abs(m.x - x) < Mathf.Abs(near.x - x)) near = m;
            float want = near != null ? near.x + 14 * dir : W / 2; move = Mathf.Clamp((want - x) / 26, -1, 1); fire = near != null && Mathf.Abs(near.x - x) < 34 && Mathf.Sin(t * 1.7f) > -.5f; if (left < 3) left += 3; if (wave != 2) wave = 2;
        }
        else if ((tune -= dt) < 0)
        {
            tune = .15f; int n = Tune[note++ % Tune.Length]; float hz = 440 * Mathf.Pow(2, (n - 69 + (twice > 0 ? 12 : 0)) / 12f); if (n > 0) bip(hz, hz, .09f, .10f); if (note % 2 == 0) bip(hz / 4, hz / 4, .07f, .16f);
        }

        // 차
        v = Mathf.MoveTowards(v, move * 128, dt * 620); x = Mathf.Clamp(x + v * dt, 26, W - 26); if (Mathf.Abs(move) > .2f) dir = Mathf.Sign(move);
        // 연기
        if (gas <= 0) choked = true; if (gas > .22f || !fire) choked = false;
        bool blow = fire && !choked; gas = Mathf.Clamp01(gas + (blow ? -.52f : .46f) * dt);
        if (blow && (puff -= dt) < 0)
        {
            puff = .075f; bool big = twice > 0; smoke.Add(new Smoke { x = x - 17 * dir + R(-2, 2), y = 150, life = R(1.15f, 1.45f), r0 = big ? 7 : 4, r1 = big ? 19 : 11 }); if (mode == Mode.Play && rnd.Next(3) == 0) bip(150, 90, .05f, .10f);
        }
        Float(dt);

        // 모기
        if (left > 0 && (spawn -= dt) < 0) { left--; spawn = Mathf.Max(.35f, 1.25f - wave * .09f) * R(.7f, 1.3f); bool side = rnd.Next(2) == 0; mos.Add(new Mos { x = side ? (rnd.Next(2) == 0 ? -10 : W + 10) : R(20, W - 20), y = side ? R(30, 90) : -10, vx = R(26, 44) * (rnd.Next(2) == 0 ? 1 : -1) * (1 + wave * .05f), dive = R(1.6f, 4.2f), t = R(0, 9), hp = 1 }); }
        for (int i = mos.Count - 1; i >= 0; i--)
        {
            var m = mos[i]; m.t += dt; m.hurt -= dt; float fast = 1 + wave * .07f;
            if (m.diving)
            {
                m.x += Mathf.Clamp(m.tx - m.x, -1, 1) * 52 * fast * dt + Mathf.Sin(m.t * 13) * 30 * dt; m.y += (m.king ? 62 : 82) * fast * dt; if (m.y > 162) { m.diving = false; m.dive = R(1.4f, 3.8f) / fast; }
            }
            else
            {
                float home = (m.king ? 46 : 58) + Mathf.Sin(m.t * .9f) * 26; m.y += Mathf.Clamp(home - m.y, -1, 1) * 46 * dt + Mathf.Sin(m.t * 9) * 16 * dt; m.x += m.vx * dt + Mathf.Cos(m.t * 5) * 14 * dt; if (m.x < 12) m.vx = Mathf.Abs(m.vx); if (m.x > W - 12) m.vx = -Mathf.Abs(m.vx);
                if ((m.dive -= dt) < 0) { m.diving = true; m.tx = x + v * .35f; if (mode == Mode.Play) bip(1500, 700, .22f, .10f); if (m.king && left == 0) left += 2; }
            }
            float half = m.king ? 18 : 8; bool gone = false;
            foreach (var s in smoke)
            {
                if (s.t < .03f || (s.x - m.x) * (s.x - m.x) + (s.y - m.y) * (s.y - m.y) > Sq(Size(s) + half * .8f)) continue;
                if (m.king) { if (m.hurt > 0) break; m.hurt = .22f; m.hp--; if (mode == Mode.Play) { score += 50; bip(210, 90, .08f, .3f); } if (m.hp > 0) break; }
                s.chain++; int n = (m.king ? 3000 : 100 * Mathf.Min(wave, 9)) * Mathf.Min(s.chain, 5); if (mode == Mode.Play) { score += n; bip(900 + 180 * s.chain, 160, .13f, .32f); if (m.king) { shake = .5f; bip(1046, 2093, .5f, .4f); } }
                if (mode == Mode.Play && !m.king && rnd.NextDouble() < .07 && coils.Count == 0) coils.Add(new Coil { x = m.x, y = m.y }); gone = true; break;
            }
            if (gone) { mos.RemoveAt(i); continue; }
            if (mode == Mode.Play && safe <= 0 && Mathf.Abs(m.x - x) < 19 + half * .5f && m.y > 146 - half * .4f)
            {
                lives--; safe = 1.8f; shake = .35f; Say("bit", 1); bip(300, 60, .45f, .45f); if (!m.king) mos.RemoveAt(i); else { m.diving = false; m.dive = 3; }
                if (lives <= 0) { mode = Mode.Over; t = 0; said = 0; top = score > First; record = score > best; if (record) best = score; bip(400, 120, .7f, .4f); return; }
            }
        }
        for (int i = coils.Count - 1; i >= 0; i--) { var c = coils[i]; c.y = Mathf.Min(c.y + 42 * dt, 166); if (Mathf.Abs(c.x - x) < 28 && c.y > 146) { coils.RemoveAt(i); twice = 7; gas = 1; score += 200; Say("double", 1.2f); bip(440, 1760, .3f, .35f); } }
        if (mode == Mode.Play && left == 0 && mos.Count == 0 && (wait += dt) > .9f) { wait = 0; score += 500; Next(); }
    }

    static readonly int[] Tune = { 60, 64, 67, 72, 71, 67, 64, 0, 62, 65, 69, 74, 72, 69, 65, 0, 64, 67, 71, 76, 74, 71, 67, 0, 65, 69, 72, 74, 71, 67, 65, 62 };
    static float Sq(float a) => a * a;
    static float Size(Smoke s) => Mathf.Lerp(s.r0, s.r1, Mathf.Sqrt(s.t / s.life));
    void Float(float dt) { for (int i = smoke.Count - 1; i >= 0; i--) { var s = smoke[i]; s.t += dt; s.y -= (118 - 62 * s.t / s.life) * dt; s.x += Mathf.Sin(s.t * 5 + s.r0) * 6 * dt; if (s.t > s.life) smoke.RemoveAt(i); } }

    // ── 그리기 ── 왼쪽 위가 0,0
    public void Draw()
    {
        Array.Copy(bg, px, px.Length); int ox = shake > 0 ? rnd.Next(-3, 4) : 0; bool blink = Mathf.Repeat(t, .9f) < .55f;
        foreach (var c in coils) Put("coil", (int)c.x - 10, (int)c.y - 9, 2);
        if (safe <= 0 || mode != Mode.Play || Mathf.Repeat(safe, .2f) < .12f) Put(Mathf.Repeat(x * .12f, 1) < .5f ? "truck0" : "truck1", (int)x - 24 + ox, 150 + (Mathf.Abs(v) > 20 && Mathf.Repeat(t, .16f) < .08f ? 1 : 0), 2, dir < 0);
        foreach (var s in smoke) Disc((int)s.x + ox, (int)s.y, Size(s), .55f * (1 - s.t / s.life) + .10f);
        foreach (var m in mos) { var f = Mathf.Repeat(m.t * 16, 2) < 1 ? 0 : 1; if (m.king) { if (m.hurt < .1f || f == 0) Put("king" + f, (int)m.x - 20 + ox, (int)m.y - 16, 2); } else Put("mos" + f, (int)m.x - 10 + ox, (int)m.y - 9, 2); }

        if (mode == Mode.Demo) { Mid("title", 24); Pair("first", First, 58, Yellow); if (blink) Mid("coin", 80); return; }
        Num(score, 8, 17, Yellow, 5); var q = at["first"]; Put("first", W - 8 - 50 - q.w, 17, 1); Num(Mathf.Max(First, best), W - 8 - 45, 17, Yellow, 5);
        for (int i = 0; i < lives; i++) Put("truck0", 8 + i * 28, 33, 1);
        Fill(7, 180, 74, 9, White); Fill(8, 181, 72, 7, Ink); Fill(9, 182, (int)(70 * gas), 5, choked ? Red : twice > 0 ? Yellow : Pale);
        if (said > 0) { if (say == "wave") { var b = at["wave"]; int n = wave < 10 ? 1 : 2; Num(wave, W / 2 - b.w / 2 - n * 18 + 2, 78, Yellow, 0, 2); Put("wave", W / 2 - b.w / 2 + 8, 76, 1); } else Mid(say, 78); }
        if (mode == Mode.Over)
        {
            for (int i = 0; i < px.Length; i++) { var p = px[i]; px[i] = new Color32((byte)(p.r * 2 / 7), (byte)(p.g * 2 / 7), (byte)(p.b * 2 / 6), 255); }
            Mid(top ? "top" : "over", 28); Pair("first", First, 74, Yellow); Pair("me", score, 94, Pale); if (record && score > 0 && blink) Mid("best", 114);
        }
    }

    static readonly Color32 Yellow = new Color32(255, 211, 90, 255), Pale = new Color32(168, 228, 240, 255), Ink = new Color32(20, 16, 34, 255), Red = new Color32(232, 72, 58, 255), White = new Color32(255, 255, 255, 255);
    void Mid(string n, int y) { var b = at[n]; Put(n, (W - b.w) / 2, y, 1); }
    void Pair(string n, int v, int y, Color32 c) { var b = at[n]; int len = Mathf.Max(1, v.ToString().Length) * 9, x0 = (W - b.w - 10 - len) / 2; Put(n, x0, y, 1); Num(v, x0 + b.w + 10, y, c); }
    void Num(int v, int x, int y, Color32 c, int pad = 0, int k = 1) { foreach (var ch in v.ToString().PadLeft(pad, '0')) { Put(ch.ToString(), x, y, k, false, c); x += 9 * k; } }
    void Put(string n, int x, int y, int k, bool flip = false) => Put(n, x, y, k, flip, White);

    void Put(string n, int x, int y, int k, bool flip, Color32 c)
    {
        var b = at[n];
        for (int j = 0; j < b.h * k; j++)
        {
            int py = y + j; if (py < 0 || py >= H) continue; int sy = (sh - 1 - b.y - j / k) * sw, dy = (H - 1 - py) * W;
            for (int i = 0; i < b.w * k; i++) { int qx = x + i; if (qx < 0 || qx >= W) continue; var s = sheet[sy + b.x + (flip ? b.w - 1 - i / k : i / k)]; if (s.a > 127) px[dy + qx] = c.r == 255 && c.g == 255 ? s : new Color32((byte)(s.r * c.r / 255), (byte)(s.g * c.g / 255), (byte)(s.b * c.b / 255), 255); }
        }
    }

    void Fill(int x, int y, int w, int h, Color32 c) { for (int j = y; j < y + h; j++) for (int i = x; i < x + w; i++) px[(H - 1 - j) * W + i] = c; }

    void Disc(int cx, int cy, float r, float a)
    {
        int n = Mathf.CeilToInt(r), k = (int)(a * 256);
        for (int j = -n; j <= n; j++) for (int i = -n; i <= n; i++)
        {
            int qx = cx + i, qy = cy + j; if (i * i + j * j > r * r || qx < 0 || qx >= W || qy < 0 || qy >= H) continue;
            int o = (H - 1 - qy) * W + qx; var p = px[o]; px[o] = new Color32((byte)(p.r + (236 - p.r) * k / 256), (byte)(p.g + (240 - p.g) * k / 256), (byte)(p.b + (250 - p.b) * k / 256), 255);
        }
    }
}
