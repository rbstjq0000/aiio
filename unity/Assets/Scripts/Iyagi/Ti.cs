using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 손으로 칠한 티 한 장. 물감이 스민 만큼(red)이랑 위에 그린 것(top)을 따로 두고, 젖은 데는 옆으로 조금씩 번짐
// 자리는 티 밑단 가운데가 (0, 0)이고 미터. 만지면 그 언저리 칸만 다시 칠해서 가벼움
public class Ti
{
    public const int W = 640, H = 512, T = 16, TW = W / T, TH = H / T; public const float SX = .66f, SY = .528f, Pm = W / SX;
    public static readonly Dictionary<string, Ti> All = new Dictionary<string, Ti>();
    public Texture2D tex; readonly float[] red = new float[W * H], wet = new float[W * H], heat = new float[TW * TH]; readonly Color32[] top = new Color32[W * H]; static byte[] mask, shade; static readonly float[] lr = new float[330], lg = new float[330], lb = new float[330]; int turn; public float ink;

    // ── 옷본 ── 오른쪽 반만 적고 거울에 비춤
    static readonly Vector2[] Line = { new Vector2(0, 0), new Vector2(.204f, 0), new Vector2(.201f, .20f), new Vector2(.198f, .332f), new Vector2(.272f, .284f), new Vector2(.322f, .376f), new Vector2(.206f, .466f), new Vector2(.150f, .487f), new Vector2(.080f, .508f), new Vector2(0, .508f) };
    static bool Poly(float x, float y) { bool c = false; for (int i = 0, j = Line.Length - 1; i < Line.Length; j = i++) if (Line[i].y > y != Line[j].y > y && x < (Line[j].x - Line[i].x) * (y - Line[i].y) / (Line[j].y - Line[i].y) + Line[i].x) c = !c; return c; }
    public static bool In(float x, float y) { x = Mathf.Abs(x); float nx = x / .078f, ny = (y - .516f) / .056f; return x < .33f && y > 0 && Poly(x + 1e-4f, y) && nx * nx + ny * ny > 1; }
    static float Near(Vector2 p, Vector2 a, Vector2 b) { var d = b - a; float t = Mathf.Clamp01(Vector2.Dot(p - a, d) / d.sqrMagnitude); return (p - a - d * t).magnitude; }
    static void Cut()
    {
        if (mask != null) return; mask = new byte[W * H]; shade = new byte[W * H]; for (int i = 0; i < lr.Length; i++) { float d = i * .01f; lr[i] = 250 * Mathf.Exp(-.17f * d); lg[i] = 247 * Mathf.Exp(-2.35f * d); lb[i] = 240 * Mathf.Exp(-2.0f * d); }
        for (int y = 0; y < H; y++) for (int x = 0; x < W; x++)
        {
            float px = (x + .5f) / Pm - SX / 2, py = (y + .5f) / Pm, n = Mathf.PerlinNoise(px * 60 + 9, py * 60 + 4) - .5f; if (!In(px + n * .0022f, py + n * .0018f)) continue; int i = y * W + x; mask[i] = 255; var p = new Vector2(Mathf.Abs(px), py); float s = 1;
            // 바느질 자리: 소매, 밑단, 소매 끝, 목
            float e = Near(p, Line[6], Line[3]); if (e < .0016f) s *= .80f; else if (e < .0045f) s *= .95f; if (Mathf.Abs(py - .016f) < .0011f && Mathf.Repeat(px, .0062f) < .0040f) s *= .84f; if (py < .003f) s *= .88f; float c = Near(p, Line[4] + new Vector2(-.0125f, .0075f), Line[5] + new Vector2(-.0125f, .0075f)); if (c < .0011f && Mathf.Repeat(py, .0060f) < .0040f) s *= .84f; float nk = Mathf.Sqrt(px * px / (.078f * .078f) + (py - .516f) * (py - .516f) / (.056f * .056f)); if (nk < 1.23f) s *= .955f; if (Mathf.Abs(nk - 1.24f) < .025f) s *= .80f;
            // 접혔던 자국이랑 구김
            s *= 1 - .055f * Mathf.Exp(-px * px * 30000) - .050f * Mathf.Exp(-(py - .245f) * (py - .245f) * 26000); s *= 1 - .060f * Mathf.Clamp01(Mathf.PerlinNoise(px * 11 + py * 5 + 3, py * 7 - px * 4) * 2.4f - 1.25f); s *= 1 + .020f * (Mathf.PerlinNoise(px * 420, py * 420) - .5f); shade[i] = (byte)Mathf.Clamp(s * 240, 0, 255);
        }
    }
    public Ti() { Cut(); tex = new Texture2D(W, H, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, anisoLevel = 4, name = "티" }; for (int i = 0; i < heat.Length; i++) Tint(i % TW, i / TW); tex.Apply(true); }
    public static Ti Load(string path) { if (!File.Exists(path)) return null; Cut(); var t = new Ti(); if (!t.tex.LoadImage(File.ReadAllBytes(path))) return null; t.tex.wrapMode = TextureWrapMode.Clamp; t.tex.anisoLevel = 4; return t; }
    public void Save(string path) { try { File.WriteAllBytes(path, tex.EncodeToPNG()); } catch (System.Exception e) { Debug.LogWarning("티 저장 " + e.Message); } }

    // ── 붓 ── p에 한 번 댐. side는 가는 쪽의 옆, hair는 붓털마다 묻은 만큼. 천에 닿은 몫을 돌려줌
    public float Dab(Vector2 p, Vector2 side, float r, float c, float water, float[] hair)
    {
        float cx = (p.x + SX / 2) * Pm, cy = p.y * Pm, R = r * Pm; int x0 = Mathf.Max(0, (int)(cx - R)), x1 = Mathf.Min(W - 1, (int)(cx + R) + 1), y0 = Mathf.Max(0, (int)(cy - R)), y1 = Mathf.Min(H - 1, (int)(cy + R) + 1); int on = 0; if (x0 > x1 || y0 > y1) return 0;
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { int i = y * W + x; if (mask[i] == 0) continue; float dx = (x - cx) / R, dy = (y - cy) / R, q = dx * dx + dy * dy; if (q >= 1) continue; on++; float m = (1 - q * q) * hair[(int)(((dx * side.x + dy * side.y) * .5f + .5f) * (hair.Length - .01f))], d = red[i]; red[i] = d + c * m * (1 - d / 3.2f); float w = water * m; if (w > wet[i]) wet[i] = w; }
        Hot(x0, y0, x1, y1, 1.1f); return on / (R * R * 3.1416f);
    }
    public void Pen(Vector2 a, Vector2 b, float r, Color32 c, float rough)
    {
        a = new Vector2((a.x + SX / 2) * Pm, a.y * Pm); b = new Vector2((b.x + SX / 2) * Pm, b.y * Pm); float R = r * Pm, g = R + 2; int x0 = Mathf.Max(0, (int)(Mathf.Min(a.x, b.x) - g)), x1 = Mathf.Min(W - 1, (int)(Mathf.Max(a.x, b.x) + g)), y0 = Mathf.Max(0, (int)(Mathf.Min(a.y, b.y) - g)), y1 = Mathf.Min(H - 1, (int)(Mathf.Max(a.y, b.y) + g)); if (x0 > x1 || y0 > y1) return; var d = b - a; float l2 = d.sqrMagnitude;
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
        {
            int i = y * W + x; if (mask[i] == 0) continue; var q = new Vector2(x + .5f, y + .5f); float t = l2 > 0 ? Mathf.Clamp01(Vector2.Dot(q - a, d) / l2) : 0, e = (q - a - d * t).magnitude, k = Mathf.Clamp01(R - e + .5f + (rough > 0 ? (Mathf.PerlinNoise(x * .21f, y * .21f) - .5f) * rough * R : 0)) * c.a / 255f; if (k <= 0) continue; var o = top[i]; float a0 = o.a / 255f, A = k + a0 * (1 - k); top[i] = new Color32((byte)((c.r * k + o.r * a0 * (1 - k)) / A), (byte)((c.g * k + o.g * a0 * (1 - k)) / A), (byte)((c.b * k + o.b * a0 * (1 - k)) / A), (byte)(A * 255));
        }
        ink += Mathf.Sqrt(l2) / Pm; Hot(x0, y0, x1, y1, .05f);
    }
    void Hot(int x0, int y0, int x1, int y1, float sec) { for (int y = y0 / T; y <= y1 / T; y++) for (int x = x0 / T; x <= x1 / T; x++) { int i = y * TW + x; if (heat[i] < sec) heat[i] = sec; } }

    // 젖은 데는 옆으로 번지고 마름. 바뀐 칸만 다시 칠함
    public void Flow(float dt) { turn++; bool any = false; for (int t = 0; t < heat.Length; t++) if (heat[t] > 0) { heat[t] -= dt; any = true; if ((turn & 1) == 0) Spread(t % TW, t / TW); Tint(t % TW, t / TW); } if (any) tex.Apply(true); }      // 작은 그림까지 같이 안 바꾸면 화면에는 옅게 보임
    void Spread(int tx, int ty)
    {
        for (int y = Mathf.Max(1, ty * T); y < Mathf.Min(H - 1, ty * T + T); y++) for (int x = Mathf.Max(1, tx * T); x < Mathf.Min(W - 1, tx * T + T); x++)
        {
            int i = y * W + x; float w = wet[i]; if (w < .05f || mask[i] == 0) continue; float s = 0; int n = 0; void Of(int j) { if (mask[j] == 0) return; s += red[j]; n++; if (w > .45f && wet[j] < w * .80f) wet[j] = w * .80f; } Of(i - 1); Of(i + 1); Of(i - W); Of(i + W); if (n > 0) red[i] += (s / n - red[i]) * w * .40f; wet[i] = w * .955f;
        }
    }
    void Tint(int tx, int ty)
    {
        var px = tex.GetRawTextureData<Color32>(); for (int y = ty * T; y < ty * T + T; y++) for (int x = tx * T; x < tx * T + T; x++)
        {
            int i = y * W + x; if (mask[i] == 0) { px[i] = new Color32(250, 247, 240, 0); continue; } int k = Mathf.Min(329, (int)(red[i] * 100)); float s = shade[i] / 240f * (1 - .10f * Mathf.Min(1, wet[i])), r = lr[k] * s, g = lg[k] * s, b = lb[k] * s; var o = top[i]; if (o.a > 0) { float q = o.a / 255f, z = .55f + .45f * s; r += (o.r * z - r) * q; g += (o.g * z - g) * q; b += (o.b * z - b) * q; } px[i] = new Color32((byte)Mathf.Min(255, r), (byte)Mathf.Min(255, g), (byte)Mathf.Min(255, b), 255);
        }
    }
    // 다 말림
    public void Dry() { for (int k = 0; k < 6; k++) for (int t = 0; t < heat.Length; t++) Spread(t % TW, t / TW); System.Array.Clear(wet, 0, wet.Length); for (int t = 0; t < heat.Length; t++) { heat[t] = 0; Tint(t % TW, t / TW); } tex.Apply(true); }
    public void Fix() { tex.Apply(true); }
    // 평균 진하기랑 칠한 몫
    public float Mean(out float cover) { float s = 0; int n = 0, c = 0; for (int i = 0; i < red.Length; i += 7) if (mask[i] != 0) { n++; s += red[i]; if (red[i] > .16f) c++; } cover = c / (float)n; return s / n; }
    // 그 자리 세로줄에서 천이 있는 데
    public static bool Column(float x, out float lo, out float hi) { lo = 9; hi = -9; for (float y = .004f; y < SY; y += .008f) if (In(x, y)) { lo = Mathf.Min(lo, y); hi = Mathf.Max(hi, y); } return hi > lo; }
    public static bool Row(float y, out float w) { w = 0; for (float x = .328f; x > 0; x -= .006f) if (In(x, y)) { w = x; return true; } return false; }
}

// 신문지에 묻은 물감. 비치는 판 한 장
public class Mudeum
{
    const int W = 400, H = 300; public const float SX = 1.70f, SY = 1.275f; readonly float[] d = new float[W * H]; public readonly Texture2D tex; bool late;
    public Mudeum() { tex = new Texture2D(W, H, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; var c = new Color32[W * H]; for (int i = 0; i < c.Length; i++) c[i] = new Color32(196, 24, 26, 0); tex.SetPixels32(c); tex.Apply(false); }
    // p는 판 가운데가 (0, 0)
    public void Dab(Vector2 p, float r, float c)
    {
        float k = W / SX, cx = (p.x + SX / 2) * k, cy = (p.y + SY / 2) * k, R = Mathf.Max(1, r * k); int x0 = Mathf.Max(0, (int)(cx - R)), x1 = Mathf.Min(W - 1, (int)(cx + R) + 1), y0 = Mathf.Max(0, (int)(cy - R)), y1 = Mathf.Min(H - 1, (int)(cy + R) + 1); var px = tex.GetRawTextureData<Color32>();
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++) { float dx = (x - cx) / R, dy = (y - cy) / R, q = dx * dx + dy * dy; if (q >= 1) continue; int i = y * W + x; d[i] = Mathf.Min(2.4f, d[i] + c * (1 - q)); px[i] = new Color32(196, 24, 26, (byte)(235 * (1 - Mathf.Exp(-1.5f * d[i])))); late = true; }
    }
    public void Flow() { if (late) { late = false; tex.Apply(false); } }
}
