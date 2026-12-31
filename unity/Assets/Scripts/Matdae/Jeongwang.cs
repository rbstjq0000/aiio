using System.Collections.Generic;
using UnityEngine;

// 거리응원 전광판. 화면에 나오는 축구를 점 하나씩 직접 그림. 빨간 옷이 우리, 오른쪽으로 공격
// 놀이가 Attack, Danger, Shoot을 부르면 그대로 흘러가고, 아무도 안 부르면 혼자 공 돌리면서 중계만 함
public class Jeongwang : MonoBehaviour
{
    public const int W = 200, H = 112; public Renderer face; public Light glow; public Texture2D sheet; public TextAsset rects; public static Jeongwang one;
    [System.NonSerialized] public readonly int[] score = { 1, 1 }; [System.NonSerialized] public float clock = 40 * 60, rate = 6; [System.NonSerialized] public bool extra; [System.NonSerialized] public string word; float wordT;
    [System.NonSerialized] public float push; [System.NonSerialized] public int side = 1; public bool Shooting => shot > 0; public string Mode { get; private set; } = "중계";
    class Man { public Vector2 p, v, at; public bool us, gk; public float ph, dive; public int num; } readonly List<Man> men = new List<Man>(); Vector3 ball, from, to; float fly = -1, flyT, hold, shot, over, cx, net, close; int has = 5, result; bool auto_ = true; System.Random rnd = new System.Random(7);
    readonly Color32[] px = new Color32[W * H]; Texture2D tex; public Texture2D Tex => tex; [System.NonSerialized] public bool half1; float acc; readonly Dictionary<string, RectInt> at = new Dictionary<string, RectInt>(); Color32[] ink; int iw, ih;
    float R(float a, float b) => a + (float)rnd.NextDouble() * (b - a); static Color32 C(int r, int g, int b) => new Color32((byte)r, (byte)g, (byte)b, 255); static readonly Color32 Red = C(226, 40, 44), Wh = C(250, 250, 250), Bk = C(14, 14, 20), Skin = C(238, 186, 146), Yel = C(255, 214, 70), Blue = C(60, 96, 200);

    void Awake()
    {
        if (Iyagi.one && Iyagi.game) { score[0] = score[1] = 0; clock = rate = 0; half1 = true; }      // 이야기에서는 아직 경기 전
        one = this; tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp }; var b = new MaterialPropertyBlock(); b.SetTexture("_MainTex", tex); face.SetPropertyBlock(b); if (sheet) { ink = sheet.GetPixels32(); iw = sheet.width; ih = sheet.height; foreach (var l in rects.text.Split('\n')) { var q = l.Trim().Split(' '); if (q.Length == 5) at[q[0]] = new RectInt(int.Parse(q[1]), int.Parse(q[2]), int.Parse(q[3]), int.Parse(q[4])); } }
        var F = new[] { new Vector2(-50, 0), new Vector2(-34, -20), new Vector2(-37, -7), new Vector2(-37, 7), new Vector2(-34, 20), new Vector2(-12, -22), new Vector2(-16, -6), new Vector2(-16, 7), new Vector2(-10, 22), new Vector2(8, -8), new Vector2(9, 9) }; for (int s = 0; s < 2; s++) for (int i = 0; i < 11; i++) men.Add(new Man { us = s == 0, gk = i == 0, at = s == 0 ? F[i] : -F[i], p = (s == 0 ? F[i] : -F[i]) * .8f, ph = R(0, 6), num = i + 1 }); ball = new Vector3(-10, 0, 0); Draw(); tex.SetPixels32(px); tex.Apply(false);
    }

    // ── 놀이가 부르는 것 ──
    public void Free() { auto_ = true; Mode = "중계"; push = .1f; shot = 0; over = 0; close = 0; }
    public void Reset_(int a, int b, float min) { score[0] = a; score[1] = b; clock = min * 60; extra = false; word = null; Free(); Kick(); }
    public void Attack() { auto_ = false; side = 1; push = 0; Mode = "공격"; shot = over = close = 0; fly = -1; has = 7; ball = V(men[7].p); hold = .5f; }
    public void Danger() { auto_ = false; side = -1; push = 0; Mode = "위기"; shot = over = close = 0; fly = -1; has = 11 + 7; ball = V(men[has].p); hold = .5f; }
    // how: 0 막힘, 1 골, 2 골대
    public void Shoot(int how) { result = how; shot = .62f; over = 0; var g = 52.5f * side; from = ball; var k = Keeper(side < 0); float y = (rnd.NextDouble() < .5 ? -1 : 1) * R(1.9f, 3.1f); if (how == 0) y *= .75f; to = new Vector3(g + (how == 1 ? side * 1.6f : how == 2 ? 0 : -side * .8f), how == 2 ? Mathf.Sign(y) * 3.66f : y, how == 2 ? 1.6f : R(.5f, 1.7f)); k.dive = 0; Say("syut", .7f); has = -1; fly = -1; }
    // 날아가는 중에 결과를 바꿈. 소리 지른 게 늦게 정해져서
    public void Fix(int how) { if (shot <= 0) return; result = how; float g = 52.5f * side, y = Mathf.Sign(to.y) * (how == 0 ? R(1.4f, 2.3f) : how == 2 ? 3.66f : R(2.0f, 3.1f)); to = new Vector3(g + (how == 1 ? side * 1.6f : how == 2 ? 0 : -side * .8f), y, how == 2 ? 1.6f : R(.5f, 1.7f)); }
    public void Say(string w, float sec) { word = w; wordT = sec; }
    public bool Done => shot <= 0 && over > 0; public float Over => over;      // 슛이 끝나고 지난 시간
    Man Keeper(bool us) => us ? men[0] : men[11]; static Vector3 V(Vector2 p) => new Vector3(p.x, p.y, 0);
    void Kick() { foreach (var m in men) m.p = m.at * .8f; has = 9; ball = V(men[9].p); fly = -1; hold = .8f; }

    void Update()
    {
        float dt = Time.deltaTime; clock += dt * rate; if ((wordT -= dt) < 0) word = null; net = Mathf.Max(0, net - dt * 1.6f); acc += dt; Run(Mathf.Min(dt, .05f)); if (acc < .04f) return; acc = 0; Draw(); tex.SetPixels32(px); tex.Apply(false);
        if (glow) { float r = 0, g = 0, b = 0; int n = 0; for (int i = 37; i < px.Length; i += 97) { r += px[i].r; g += px[i].g; b += px[i].b; n++; } var c = new Color(r / n / 255, g / n / 255, b / n / 255); glow.color = Color.Lerp(glow.color, Color.Lerp(c, Color.white * c.maxColorComponent, .25f) * 1.6f, .35f); }
    }

    void Run(float dt)
    {
        if (auto_) { push += dt * .10f * (side); if (push > .72f) { side = -side; push = .68f; has = -1; } if (push < .05f && side < 0) { side = 1; push = .1f; } side = push > .7f ? -1 : side; }
        float prog = auto_ ? (push - .35f) * 60 : Mathf.Lerp(-6, 37, push); Vector2 aim = new Vector2(auto_ ? prog : prog * side, Mathf.Sin(Time.time * .7f) * (auto_ ? 15 : 9) * (1 - .5f * push)); bool us = auto_ ? side > 0 : side > 0;
        if (over > 0) { over += dt; if (result == 1 && over > 1.1f && over < 4.2f) close = 1; else close = 0; }
        // 사람들
        for (int i = 0; i < men.Count; i++)
        {
            var m = men[i]; Vector2 t; float sp = 5.2f; if (m.gk) { t = new Vector2(m.us ? -50 : 50, Mathf.Clamp(ball.y * .25f, -3, 3)); if (shot > 0 && (m.us ? side < 0 : side > 0)) { m.dive = Mathf.Min(1, m.dive + dt * 2.6f); t = new Vector2(t.x, result == 0 ? to.y : result == 1 ? -to.y * .7f : to.y * .8f); sp = 7.5f; } else if (over > .8f) m.dive = Mathf.Max(0, m.dive - dt * 1.5f); }
            else if (i == has) { t = aim; sp = 6.2f; } else { bool att = m.us == us; t = m.at + new Vector2(ball.x * .52f + (att ? 6 * (m.us ? 1 : -1) : 0), ball.y * .30f); t.x = Mathf.Clamp(t.x, -46, 46); if (!att && fly < 0 && has >= 0) { float d = (m.p - men[has].p).magnitude; if (d < 11) t = Vector2.Lerp(t, men[has].p + new Vector2((m.us ? -1 : 1) * 1.6f, .5f), .75f); } }
            if (over > 0 && result == 1 && m.us == us && !m.gk) { t = new Vector2(44 * side, -26) + new Vector2(Mathf.Sin(i * 2.4f), Mathf.Cos(i * 2.4f)) * 1.8f; sp = 7; }
            var v = Vector2.ClampMagnitude((t - m.p) * 1.8f, sp); m.v = Vector2.Lerp(m.v, v, 1 - Mathf.Exp(-5 * dt)); m.p += m.v * dt; m.ph += m.v.magnitude * dt * 2.1f;
        }
        for (int i = 0; i < men.Count; i++) for (int j = i + 1; j < men.Count; j++) { var d = men[j].p - men[i].p; float q = d.magnitude; if (q < 1.1f && q > .01f) { d *= (1.1f - q) / q * .5f; men[i].p -= d; men[j].p += d; } }
        // 공
        if (shot > 0) { shot -= dt; float u = Mathf.Clamp01(1 - shot / .62f); ball = Vector3.Lerp(from, to, u); ball.z += Mathf.Sin(u * Mathf.PI) * .8f; if (shot <= 0) { over = .001f; if (result == 1) { net = 1; score[side > 0 ? 0 : 1]++; Say(side > 0 ? "gol" : "meok", side > 0 ? 3.4f : 2); } else if (result == 0) Say("makat", 1.4f); else Say("gt", 1.4f); from = ball; } }
        else if (over > 0) { if (result == 1) { ball.z = Mathf.Max(0, ball.z - dt * 3); } else if (result == 2) { ball += new Vector3(-side * 9, Mathf.Sign(to.y) * 5, 0) * dt * Mathf.Exp(-over * 1.4f); ball.z = Mathf.Abs(Mathf.Sin(over * 5)) * Mathf.Exp(-over * 2) * 2; } else { var k = Keeper(side < 0); ball = Vector3.Lerp(ball, new Vector3(k.p.x, k.p.y, .7f), dt * 8); } if (over > 3.6f && auto_) { over = 0; Kick(); } }
        else if (fly >= 0) { fly += dt / flyT; ball = Vector3.Lerp(from, V(men[has].p), fly); ball.z = Mathf.Sin(fly * Mathf.PI) * flyT * 1.2f; if (fly >= 1) { fly = -1; hold = R(.5f, 1.3f); } }
        else
        {
            if (has < 0 || men[has].us != us) { has = Near(aim, us, -1); from = ball; fly = 0; flyT = .5f; } var h = men[has]; var f = h.v.sqrMagnitude > .3f ? h.v.normalized : new Vector2(side, 0); ball = Vector3.Lerp(ball, V(h.p + f * .7f), 1 - Mathf.Exp(-14 * dt)); if ((hold -= dt) < 0) { int n = Near(aim + new Vector2(side * 7, R(-13, 13)), us, has); from = ball; has = n; fly = 0; flyT = Mathf.Clamp((V(men[n].p) - ball).magnitude / 22, .3f, .9f); }
        }
        cx = Mathf.Lerp(cx, Mathf.Clamp(ball.x + (shot > 0 || over > 0 ? 0 : side * 3), -33, 33), 1 - Mathf.Exp(-3.2f * dt));
    }
    int Near(Vector2 p, bool us, int not) { int b = us ? 9 : 20; float d = 1e9f; for (int i = 0; i < men.Count; i++) { if (men[i].us != us || men[i].gk || i == not) continue; float q = (men[i].p - p).sqrMagnitude; if (q < d) { d = q; b = i; } } return b; }

    // ── 그리기 ── 옆에서 내려다보는 중계 카메라
    const float CY = -58, CZ = 25; static readonly float cs = Mathf.Cos(.40f), sn = Mathf.Sin(.40f);
    Vector3 Pr(float x, float y, float z) { float a = y - CY, b = z - CZ, d = a * cs - b * sn, h = b * cs + a * sn, f = 214 / d; return new Vector3(W * .5f + (x - cx) * f, H * .50f - h * f, f); }
    void Dot(int x, int y, Color32 c) { if ((uint)x < W && (uint)y < H) px[(H - 1 - y) * W + x] = c; }
    void Fill(float x, float y, float w, float h, Color32 c) { int x0 = Mathf.RoundToInt(x), y0 = Mathf.RoundToInt(y), x1 = Mathf.RoundToInt(x + w), y1 = Mathf.RoundToInt(y + h); for (int j = y0; j < Mathf.Max(y1, y0 + 1); j++) for (int i = x0; i < Mathf.Max(x1, x0 + 1); i++) Dot(i, j, c); }
    void Line(Vector3 a, Vector3 b, Color32 c, float r = 0) { int n = Mathf.CeilToInt(Mathf.Max(Mathf.Abs(a.x - b.x), Mathf.Abs(a.y - b.y))) + 1; for (int i = 0; i <= n; i++) { var q = Vector3.Lerp(a, b, i / (float)n); if (r < .6f) Dot(Mathf.RoundToInt(q.x), Mathf.RoundToInt(q.y), c); else Disc(q.x, q.y, r, c); } }
    void Disc(float x, float y, float r, Color32 c) { int n = Mathf.CeilToInt(r); for (int j = -n; j <= n; j++) for (int i = -n; i <= n; i++) if (i * i + j * j <= r * r + r * .4f) Dot(Mathf.RoundToInt(x) + i, Mathf.RoundToInt(y) + j, c); }
    int Put(string n, int x, int y, Color32 c, bool mid = false, int k = 1, bool rim = false) { if (ink == null || !at.TryGetValue(n, out var r)) return 0; if (mid) x -= r.width * k / 2; if (rim) for (int e = 0; e < 8; e++) Put_(r, x + Mathf.RoundToInt(Mathf.Cos(e * .785f) * 1.5f), y + Mathf.RoundToInt(Mathf.Sin(e * .785f) * 1.5f), Bk, k); Put_(r, x, y, c, k); return r.width * k; }
    void Put_(RectInt r, int x, int y, Color32 c, int k) { for (int j = 0; j < r.height * k; j++) for (int i = 0; i < r.width * k; i++) if (ink[(ih - 1 - r.y - j / k) * iw + r.x + i / k].r > 128) Dot(x + i, y + j, c); }
    static int Hash(int a, int b) { int h = a * 374761393 + b * 668265263; h = (h ^ (h >> 13)) * 1274126177; return (h ^ (h >> 16)) & 1023; }

    void Draw()
    {
        if (close > 0) Close(); else Pitch();
        // 점수, 시간
        Fill(5, 5, 74, 13, Bk); Fill(5, 5, 3, 13, Red); int x = 11; x += Put("uri", x, 6, Wh) + 4; Fill(x - 1, 5, 23, 13, C(200, 30, 36)); x += Put(Mathf.Min(9, score[0]).ToString(), x + 1, 6, Wh) + 2; x += Put("colon", x, 6, Wh) + 2; x += Put(Mathf.Min(9, score[1]).ToString(), x, 6, Wh) + 4; Put("sang", x, 6, Wh);
        int mm = Mathf.Min(99, (int)(clock / 60)), ss = (int)clock % 60; Fill(83, 5, 58, 13, C(24, 40, 96)); x = half1 ? 98 : 86; if (!half1) x += Put(extra ? "yeon" : "hu", x, 6, Yel) + 4; if (mm > 9) x += Put((mm / 10).ToString(), x, 6, Wh); x += Put((mm % 10).ToString(), x, 6, Wh) + 1; x += Put("colon", x, 6, Wh); x += Put((ss / 10).ToString(), x, 6, Wh); Put((ss % 10).ToString(), x, 6, Wh);
        if (Mathf.Repeat(Time.time, 1.6f) < 1.1f) { Disc(158, 11, 2, Red); Put("live", 163, 6, Wh); }
        if (word != null) { bool on = word != "gol" || Mathf.Repeat(Time.time, .24f) < .16f; if (on) Put(word, W / 2, word == "gol" ? 30 : 58, word == "gol" ? Yel : word == "meok" || word == "jyeo" ? C(170, 190, 230) : Wh, true, 1, true); }
    }
    void Pitch()
    {
        var far = Pr(0, 34, 0); int hy = Mathf.RoundToInt(Pr(0, 40, 0).y); float jump = over > 0 && result == 1 ? 2.4f : 1;
        for (int y = 0; y < hy; y++) for (int x = 0; x < W; x++) { int gx = x + Mathf.RoundToInt(cx * 3.2f), u = Hash(gx / 2 + 500, (y + (int)(Time.time * 5 * jump + Hash(gx / 2, 7) * .01f) % 2) / 2); Dot(x, y, y < 3 ? Bk : u < 560 ? C(168 + u / 8, 30 + u / 20, 36) : u < 700 ? C(222, 176, 140) : u < 760 ? Wh : C(60, 24, 30)); } Fill(0, hy, W, 5, C(20, 60, 140)); for (int i = 0; i < 9; i++) { float bx = Mathf.Repeat(i * 34 - cx * 3.4f, 306) - 40; Fill(bx, hy + 1, 18, 3, i % 3 == 0 ? Yel : i % 3 == 1 ? Wh : C(240, 90, 60)); }
        for (int y = hy + 5; y < H; y++) { float h = -(y - H * .5f) / 214f, a = (-CZ - h * 0) , dy; { float t = (CZ) / (sn - h * cs); dy = t * (cs + h * sn) + CY; } float f = 214 / ((dy - CY) * cs + CZ * sn); for (int x = 0; x < W; x++) { float wx = (x - W * .5f) / f + cx; bool inn = Mathf.Abs(wx) < 52.5f && Mathf.Abs(dy) < 34; int s = Mathf.FloorToInt((wx + 100) / 5.25f) & 1; Dot(x, y, inn ? s == 0 ? C(52, 142, 58) : C(66, 160, 68) : C(44, 118, 54)); } }
        void L(float x0, float y0, float x1, float y1) => Line(Pr(x0, y0, 0), Pr(x1, y1, 0), C(226, 238, 226)); L(-52.5f, 34, 52.5f, 34); L(-52.5f, -34, 52.5f, -34); L(0, -34, 0, 34); foreach (int s in new[] { -1, 1 }) { float e = s * 52.5f; L(e, -34, e, 34); L(e - s * 16.5f, -20, e - s * 16.5f, 20); L(e, -20, e - s * 16.5f, -20); L(e, 20, e - s * 16.5f, 20); L(e - s * 5.5f, -9, e - s * 5.5f, 9); L(e, -9, e - s * 5.5f, -9); L(e, 9, e - s * 5.5f, 9); } for (int i = 0; i < 24; i++) { float a = i / 24f * 6.283f, b = (i + 1) / 24f * 6.283f; L(Mathf.Cos(a) * 9.15f, Mathf.Sin(a) * 9.15f, Mathf.Cos(b) * 9.15f, Mathf.Sin(b) * 9.15f); }
        // 골대랑 그물
        foreach (int s in new[] { -1, 1 }) { float e = s * 52.5f, b = net * 1.2f * (side == s ? 1 : 0); for (int i = 0; i <= 8; i++) { float y = Mathf.Lerp(-3.66f, 3.66f, i / 8f); Line(Pr(e + s * (2 + b), y, 0), Pr(e + s * (.9f + b * .4f), y, 2.44f), C(180, 196, 190)); } for (int i = 0; i < 4; i++) Line(Pr(e + s * (2 + b - i * .3f), -3.66f, i * .7f), Pr(e + s * (2 + b - i * .3f), 3.66f, i * .7f), C(180, 196, 190)); Line(Pr(e, -3.66f, 0), Pr(e, -3.66f, 2.44f), Wh, 1); Line(Pr(e, 3.66f, 0), Pr(e, 3.66f, 2.44f), Wh, 1); Line(Pr(e, -3.66f, 2.44f), Pr(e, 3.66f, 2.44f), Wh, 1); }
        var ord = new List<Man>(men); ord.Sort((a, b) => b.p.y.CompareTo(a.p.y)); bool put = false; foreach (var m in ord) { if (!put && m.p.y < ball.y) { Ball(); put = true; } Guy(m); } if (!put) Ball();
    }
    void Ball() { var g = Pr(ball.x, ball.y, 0); var b = Pr(ball.x, ball.y, ball.z + .2f); Fill(g.x - 1, g.y, 3, 1, C(30, 84, 40)); Fill(b.x - 1, b.y - 1, 2, 2, Wh); Dot(Mathf.RoundToInt(b.x), Mathf.RoundToInt(b.y), C(214, 160, 60)); }
    void Guy(Man m)
    {
        var g = Pr(m.p.x, m.p.y, 0); float k = g.z; if (g.x < -9 || g.x > W + 9) return; Color32 top = m.gk ? m.us ? C(240, 200, 50) : C(60, 180, 90) : m.us ? Red : Wh, low = m.gk ? Bk : m.us ? Blue : C(30, 40, 90); float h = 2.1f * k; int d = m.v.x > .3f ? 1 : m.v.x < -.3f ? -1 : 0; Fill(g.x - k * .6f, g.y, k * 1.3f, 1, C(34, 96, 42));
        if (m.dive > .05f) { float a = m.dive * Mathf.Sign(to.y - m.p.y + .01f) , z = Mathf.Sin(Mathf.Min(1, m.dive) * Mathf.PI) * 1.1f * k; Line(new Vector3(g.x - a * k * .2f, g.y - z - 1), new Vector3(g.x + side * k * .2f, g.y - z - h * .45f - a * k * .5f), top, 1.3f); Disc(g.x + side * k * .3f, g.y - z - h * .55f - a * k * .6f, 1.2f, Skin); return; }
        float s = Mathf.Sin(m.ph * 2.2f) * Mathf.Min(1, m.v.magnitude * .3f) * k * .5f; Line(new Vector3(g.x, g.y - h * .42f), new Vector3(g.x + s, g.y), Skin); Line(new Vector3(g.x + 1, g.y - h * .42f), new Vector3(g.x + 1 - s, g.y), Skin); Fill(g.x - k * .32f, g.y - h * .52f, k * .75f + 1, h * .20f, low); Fill(g.x - k * .36f, g.y - h * .86f, k * .8f + 1, h * .38f, top); bool cheer = over > 0 && result == 1 && m.us == side > 0; if (cheer) { Line(new Vector3(g.x - 1, g.y - h * .8f), new Vector3(g.x - k * .6f, g.y - h * 1.15f), Skin); Line(new Vector3(g.x + 2, g.y - h * .8f), new Vector3(g.x + k * .8f, g.y - h * 1.15f), Skin); } else Dot(Mathf.RoundToInt(g.x - k * .4f - s * .5f), Mathf.RoundToInt(g.y - h * .6f), Skin); Disc(g.x + .5f + d * .3f, g.y - h * .98f, Mathf.Max(1, k * .26f), Skin); Fill(g.x - k * .2f, g.y - h * 1.08f, k * .55f + 1, Mathf.Max(1, h * .10f), m.us || m.gk ? Bk : C(150, 100, 50));
    }
    // 골 넣고 달려오는 얼굴
    void Close()
    {
        float t = over - 1.1f; bool us = side > 0; for (int y = 0; y < H; y++) for (int x = 0; x < W; x++) { int u = Hash((x + (int)(t * 60)) / 5, y / 4 + (int)(t * 9) % 2); Dot(x, y, y > 82 ? ((x + (int)(t * 90)) / 14 & 1) == 0 ? C(48, 132, 56) : C(58, 148, 62) : u < 640 ? C(150 + u / 9, 30, 38) : C(70, 26, 34)); }
        float b = Mathf.Abs(Mathf.Sin(t * 9)) * 6, sx = W / 2 + Mathf.Sin(t * 1.7f) * 18, sy = 116 - b, k = 1 + t * .10f; Color32 top = us ? Red : Wh, dk = us ? C(170, 24, 34) : C(190, 196, 206); Vector3 P(float x, float y) => new Vector3(sx + x * k, sy - y * k); float w = Mathf.Sin(t * 9) * 5;
        Line(P(-15, 46), P(-38, 60 + w), top, 5); Line(P(-38, 60 + w), P(-58, 76 + w * 1.4f), Skin, 3.6f); Line(P(15, 46), P(38, 60 - w), top, 5); Line(P(38, 60 - w), P(58, 76 - w * 1.4f), Skin, 3.6f); Disc(P(-60, 79 + w * 1.4f).x, P(0, 79 + w * 1.4f).y, 4.4f, Skin); Disc(P(60, 0).x, P(0, 79 - w * 1.4f).y, 4.4f, Skin);
        for (int i = 0; i < 46; i++) Line(P(-17 + i * .02f, i), P(17 - i * .02f, i), i % 9 == 0 ? dk : top); Line(P(-17, 40), P(17, 48), dk); Line(P(0, 48), P(0, 58), Skin, 5); Disc(P(0, 66).x, P(0, 66).y, 13 * k, Skin); for (int i = -13; i <= 13; i++) Line(P(i, 70 + Mathf.Sqrt(Mathf.Max(0, 169 - i * i)) * .62f), P(i, 72 + (Mathf.Abs(i) > 9 ? -6 : (i & 3) * .8f)), us ? Bk : C(150, 104, 50)); Disc(P(-5, 66).x, P(0, 66).y, 1.4f, Bk); Disc(P(5, 66).x, P(0, 66).y, 1.4f, Bk); Line(P(-9, 71), P(-3, 70), Bk); Line(P(9, 71), P(3, 70), Bk); Disc(P(0, 58).x, P(0, 58).y, 4.6f, C(120, 24, 30)); Fill(P(-3, 60).x, P(0, 61).y, 7, 2, Wh);
        Put("b9", (int)P(-6, 0).x, (int)P(0, 36).y, us ? Wh : C(40, 50, 90));
    }
}
