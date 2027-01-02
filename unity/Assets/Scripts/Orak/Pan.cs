using System;
using System.Collections.Generic;
using UnityEngine;

// 오락기 화면. 여기에 게임을 얹음. 왼쪽 위가 0,0이고 한 점씩 직접 찍음. 글자는 Assets/Ui/pan.png (blender/labels9.py)
public abstract partial class Pan
{
    public const int W = 256, H = 192; public enum Mode { Demo, Play, Over }
    public struct In { public Vector2 move; public bool a, b, ad, bd, cl, ho, rc; public Vector2 m, d; }      // a 첫 단추, b 둘째 단추. ad, bd는 막 누른 순간. 피시방: m 마우스 자리, d 마우스가 간 만큼, cl 막 누름, ho 누르고 있음, rc 오른쪽
    public readonly Color32[] px = new Color32[W * H]; public Mode mode; public int score, best; public bool record, won, plain;      // plain 끝나면 점수 없이 이겼다, 졌다만
    public float shake, t;
    public Action<float, float, float, float> bip = (a, b, c, d) => { }; public Action<string> feel = s => { };       // feel은 하는 애 몸이랑 말이 따라가는 것
    protected readonly System.Random rnd; float tune; int note; protected Pan(int seed) { rnd = new System.Random(seed); }

    public static Pan New(string kind, int seed) =>
#if EOL
        kind.StartsWith("대기 ") ? new PanDaegi(seed, kind.Substring(3)) :
#endif
        kind switch { "별똥대" => new PanByeol(seed), "주먹" => new PanJu(seed), "방울" => new PanBang(seed), "질주" => new PanCha(seed), "컴퓨터" => new PanBa(seed), "대포" => new PanDae(seed), "전선" => new PanJeon(seed), "퀴즈" => new PanQui(seed), "옛골" => new PanGol(seed), "특공" => new PanTeuk(seed), "콩콩" => new PanKong(seed), "서커스" => new PanSeo(seed), "탱크" => new PanTaeng(seed), "오리" => new PanOri(seed), "막대" => new PanMak(seed), _ => new PanPung(seed) };
    public abstract int Title { get; } public abstract string[] Keys { get; } protected abstract void Reset(); protected abstract void Run(float dt, In i); protected abstract void Paint(); protected abstract In Auto(); protected virtual int[] Tune => null; protected virtual float Beat => .15f; protected virtual int[] Low => null; protected virtual string Coin => "coin"; public int mod;      // Low 낮은 가락, mod 합본 팩에서 이름만 바꾼 판

    public In Robot() => Auto(); public virtual float Hard { get => 0; set { } } public virtual string Keep { get => ""; set { } } public virtual bool Mouse => false;      // Keep 다음에 와도 남아 있을 것, Mouse 화살표를 쓰는 게임
    public void Demo() { mode = Mode.Demo; Clean(); Reset(); }
    public virtual void Once() { } public void Quit() => End(false);      // 이야기에서 남이 한 판만 할 때. 목숨 하나, 시간 짧게
    public void Play() { mode = Mode.Play; Clean(); Reset(); }
    void Clean() { score = 0; record = won = false; shake = 0; note = 0; tune = 0; }
    protected float dts = .016f;      // 이번 장 길이. 컴퓨터가 뜸 들이는 것도 이걸로 잼
    public void Step(float dt, In i)
    {
        dt = Mathf.Min(dt, .04f); dts = dt; t += dt; shake = Mathf.Max(0, shake - dt); if (mode == Mode.Over) return; if (mode == Mode.Demo) i = Auto(); Run(dt, i);
        if (mode == Mode.Play && Tune != null && (tune -= dt) < 0) { tune += Beat; int n = Tune[note++ % Tune.Length]; if (n > 0) { float hz = 440 * Mathf.Pow(2, (n - 69) / 12f); bip(hz, hz, .10f, .055f); if (note % 4 == 1 && Low == null) bip(hz / 4, hz / 4, .09f, .09f); } if (Low != null && (n = Low[(note - 1) % Low.Length]) > 0) { float hz = 440 * Mathf.Pow(2, (n - 69) / 12f); bip(hz, hz, .11f, .075f); } }
    }
    protected void End(bool win) { if (mode == Mode.Demo) { Reset(); return; } mode = Mode.Over; won = win; if (score > best) { best = score; record = true; } if (win) bip(520, 1040, .4f, .3f); else bip(400, 90, .6f, .3f); feel(win ? "이김" : "끝"); }
    public void Draw()
    {
        Paint(); bool blink = Mathf.Repeat(t, .9f) < .55f;
        if (mode == Mode.Demo) { Dim(.45f); Mid("t" + Title, 34); if (best > 0) Pair("best", best, 100, Y_); if (blink) Mid(Coin, 128); }
        else if (mode == Mode.Over && plain) { Dim(.45f); Mid(won ? "win" : "lose", 76); }
        else if (mode == Mode.Over) { Dim(.30f); Mid(won ? "win" : Title == 1 || Title >= 4 && Title < 10 && Title != 7 && Title != 8 ? "lose" : "over", 40); Pair("score", score, 84, Wh); Pair("best", best, 104, Y_); if (record && score > 0 && blink) Mid("rec", 128); }
    }

    // 이어 할지 묻는 숫자
    public void Count(int n) { Dim(.45f); Num(n, W / 2 - (n > 9 ? 40 : 20), 46, n < 4 ? Rd : Y_, 0, 5); if (n % 2 == 0) Mid("coin", 148); }

    // ── 그리기 ──
    protected static readonly Color32 Y_ = C(255, 214, 90), Wh = C(255, 255, 255), Bk = C(12, 12, 18), Rd = C(232, 70, 58), Sk = C(240, 190, 150); protected static Color32 C(int r, int g, int b) => new Color32((byte)r, (byte)g, (byte)b, 255);
    protected static Color32 Mix(Color32 a, Color32 b, float u) => Color32.Lerp(a, b, u); protected float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a); protected bool Odds(float p) => rnd.NextDouble() < p;
    protected void Dot(int x, int y, Color32 c) { if ((uint)x < W && (uint)y < H) px[(H - 1 - y) * W + x] = c; }
    protected void Fill(float x, float y, float w, float h, Color32 c) { int x0 = Mathf.Max(0, (int)x), x1 = Mathf.Min(W, (int)(x + w)), y0 = Mathf.Max(0, (int)y), y1 = Mathf.Min(H, (int)(y + h)); for (int j = y0; j < y1; j++) { int o = (H - 1 - j) * W; for (int i = x0; i < x1; i++) px[o + i] = c; } }
    protected void Grad(int y0, int y1, Color32 a, Color32 b) { for (int j = y0; j < y1; j++) Fill(0, j, W, 1, Mix(a, b, Mathf.Floor((j - y0) / (float)(y1 - y0) * 12) / 12)); }
    protected void Disc(float cx, float cy, float r, Color32 c) { int n = Mathf.CeilToInt(r), X = Mathf.RoundToInt(cx), Y = Mathf.RoundToInt(cy); float q = r * r + r * .4f; for (int j = -n; j <= n; j++) for (int i = -n; i <= n; i++) if (i * i + j * j <= q) Dot(X + i, Y + j, c); }
    protected void Line(float x0, float y0, float x1, float y1, float r, Color32 c) { int n = Mathf.Max(1, Mathf.CeilToInt(Mathf.Max(Mathf.Abs(x1 - x0), Mathf.Abs(y1 - y0)) / Mathf.Max(1, r * .7f))); for (int i = 0; i <= n; i++) { float u = i / (float)n; if (r < .8f) Dot(Mathf.RoundToInt(Mathf.Lerp(x0, x1, u)), Mathf.RoundToInt(Mathf.Lerp(y0, y1, u)), c); else Disc(Mathf.Lerp(x0, x1, u), Mathf.Lerp(y0, y1, u), r, c); } }
    protected void Dim(float k) { for (int i = 0; i < px.Length; i++) { var p = px[i]; px[i] = new Color32((byte)(p.r * k), (byte)(p.g * k), (byte)(p.b * k), 255); } }
    protected void Tint(int x, int y, int w, int h, Color32 c, float k) { for (int j = Mathf.Max(0, y); j < Mathf.Min(H, y + h); j++) for (int i = Mathf.Max(0, x); i < Mathf.Min(W, x + w); i++) { int o = (H - 1 - j) * W + i; px[o] = Mix(px[o], c, k); } }
    protected void Frame(float x, float y, float w, float h, Color32 c) { Fill(x, y, w, 1, c); Fill(x, y + h - 1, w, 1, c); Fill(x, y, 1, h, c); Fill(x + w - 1, y, 1, h, c); }
    static readonly string[] Arrow_ = { "k.......", "kk......", "kwk.....", "kwwk....", "kwwwk...", "kwwwwk..", "kwwwwwk.", "kwwwkkkk", "kwkwwk..", "kk.kwwk.", "k..kwwk.", "....kk.." }; protected void Arrow(Vector2 m) => Spr(Arrow_, m.x + 4, m.y + 6);
    protected void Say(string n, float x, float y) { int w = at[n].w; float X = Mathf.Clamp(x - w / 2 - 3, 1, W - w - 7); Fill(X, y - 8, w + 6, 15, Wh); Frame(X, y - 8, w + 6, 15, Bk); Fill(x - 1, y + 6, 3, 3, Wh); Put(n, (int)X + 3, (int)y - 6, Bk); }
    // 글자로 그린 그림. 점은 비침
    static readonly Dictionary<char, Color32> ink = new Dictionary<char, Color32> { ['w'] = C(255, 255, 255), ['k'] = C(16, 16, 24), ['r'] = C(226, 60, 56), ['R'] = C(140, 28, 40), ['y'] = C(255, 214, 70), ['o'] = C(244, 140, 50), ['g'] = C(80, 210, 110), ['G'] = C(30, 120, 70), ['b'] = C(80, 160, 250), ['B'] = C(36, 70, 170), ['s'] = C(250, 214, 180), ['n'] = C(120, 74, 44), ['e'] = C(170, 178, 190), ['E'] = C(96, 104, 120), ['p'] = C(190, 100, 240), ['P'] = C(96, 40, 140), ['i'] = C(255, 150, 190), ['c'] = C(130, 230, 250) };
    protected void Spr(string[] s, float x, float y, int k = 1, bool flip = false, bool up = false, Color32? all = null)
    {
        int w = s[0].Length, h = s.Length, X = Mathf.RoundToInt(x - w * k * .5f), Y = Mathf.RoundToInt(y - h * k * .5f);
        for (int j = 0; j < h * k; j++) for (int i = 0; i < w * k; i++) { char ch = s[up ? h - 1 - j / k : j / k][flip ? w - 1 - i / k : i / k]; if (ch != '.') Dot(X + i, Y + j, all ?? ink[ch]); }
    }

    struct Box { public int x, y, w, h; } static readonly Dictionary<string, Box> at = new Dictionary<string, Box>(); static Color32[] sheet; static int sw, sh;
    public static void Sheet(Texture2D s, string rects) { if (sheet == null) Sheet(s.GetPixels32(), s.width, s.height, rects); }
    public static void Sheet(Color32[] c, int w, int h, string rects) { sheet = c; sw = w; sh = h; foreach (var l in rects.Split('\n')) { var q = l.Trim().Split(' '); if (q.Length == 5) at[q[0]] = new Box { x = int.Parse(q[1]), y = int.Parse(q[2]), w = int.Parse(q[3]), h = int.Parse(q[4]) }; } }
    protected int Wide(string n) => at[n].w;
    protected void Put(string n, int x, int y, Color32? c = null, int k = 1)
    {
        var b = at[n]; for (int j = 0; j < b.h * k; j++) for (int i = 0; i < b.w * k; i++) { var s = sheet[(sh - 1 - b.y - j / k) * sw + b.x + i / k]; if (s.a > 127) Dot(x + i, y + j, c is Color32 q && s.r > 200 ? q : s); }
    }
    protected void Mid(string n, int y, int cx = W / 2, Color32? c = null) => Put(n, cx - at[n].w / 2, y, c);
    protected void Num(int v, int x, int y, Color32 c, int pad = 0, int k = 1) { foreach (var ch in v.ToString().PadLeft(pad, '0')) { Put(ch.ToString(), x + 1, y + 1, Bk, k); Put(ch.ToString(), x, y, c, k); x += 8 * k; } }
    protected void Pair(string n, int v, int y, Color32 c) { int w = at[n].w, len = Mathf.Max(1, v.ToString().Length) * 8, x = (W - w - 8 - len) / 2; Put(n, x, y); Num(v, x + w + 8, y, c); }

    // 터지는 조각, 떠오르는 점수
    protected class Bit { public float x, y, vx, vy, t, life; public Color32 c; public int n; public string s; } protected readonly List<Bit> bits = new List<Bit>();
    protected void Burst(float x, float y, int n, Color32 c, float v = 60) { for (int i = 0; i < n; i++) { float a = R(0, 6.28f), q = R(.2f, 1) * v; bits.Add(new Bit { x = x, y = y, vx = Mathf.Cos(a) * q, vy = Mathf.Sin(a) * q, life = R(.25f, .55f), c = c }); } }
    protected void Pop(float x, float y, int n) => bits.Add(new Bit { x = x, y = y, vy = -22, life = .8f, n = n, c = Y_ }); protected void Pop(float x, float y, string s) => bits.Add(new Bit { x = x, y = y, vy = -16, life = .9f, s = s });
    protected void Bits(float dt, float g = 0) { for (int i = bits.Count - 1; i >= 0; i--) { var b = bits[i]; b.t += dt; b.x += b.vx * dt; b.y += b.vy * dt; if (b.n == 0 && b.s == null) b.vy += g * dt; if (b.t > b.life) bits.RemoveAt(i); } }
    protected void DrawBits() { foreach (var b in bits) if (b.n > 0) Num(b.n, (int)b.x - 10, (int)b.y, b.c); else if (b.s != null) Mid(b.s, (int)b.y, (int)b.x); else Fill(b.x, b.y, b.t < b.life * .5f ? 2 : 1, b.t < b.life * .5f ? 2 : 1, b.c); }
}
