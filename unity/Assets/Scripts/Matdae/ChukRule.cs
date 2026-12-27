using System.Collections.Generic;
using UnityEngine;

// 손가락 축구 규칙. 동전 셋. 하나를 튕겨서 나머지 둘 사이로 지나가야 함. 동전끼리 부딪히거나, 사이로 안 가거나, 책상에서 떨어지면 공격이 넘어감
// 골대는 지우개 두 개, 골키퍼는 손가락 하나. 화면은 모름. 같은 걸 넣으면 늘 똑같이 구름. x가 덕배 쪽
public class ChukRule
{
    public const float R = .0120f, Hx = .205f, Hz = .240f, Line = .184f, Gw = .068f, Pr = .0105f, Kr = .0115f, Step = 1 / 480f, Fast = 1.70f, Drag = 2.3f; public const int Max = 5;
    public readonly Vector2[] p = new Vector2[3], v = new Vector2[3]; public readonly bool[] off = new bool[3]; public readonly float[] keep = new float[2]; public int who, id, left; public bool crossed, touched, fell, blocked, post; public int goal; public float t, hitK; public Vector2 hitAt;      // goal은 1이면 덕배 골대, -1이면 내 골대. keep은 골키퍼 손가락이 있는 z
    public void Lay(int w) { who = w; left = Max; float s = w == 0 ? 1 : -1; p[0] = new Vector2(-.168f * s, 0); p[1] = new Vector2(-.132f * s, .030f); p[2] = new Vector2(-.132f * s, -.030f); for (int i = 0; i < 3; i++) { v[i] = Vector2.zero; off[i] = false; } Clear(); }
    void Clear() { crossed = touched = fell = blocked = post = false; goal = 0; t = 0; hitK = 0; }
    public static Vector2 Post(int i) => new Vector2(i < 2 ? -Line : Line, (i % 2 == 0 ? 1 : -1) * (Gw + Pr)); public Vector2 Keeper(int w) => new Vector2(w == 0 ? -Line : Line, keep[w]);
    public (int a, int b) Gate(int i) => i == 0 ? (1, 2) : i == 1 ? (0, 2) : (0, 1);
    public bool Moving { get { for (int i = 0; i < 3; i++) if (!off[i] && v[i] != Vector2.zero) return true; return false; } }
    public static float Speed(float pw) => .22f + (Fast - .22f) * Mathf.Clamp01(pw);
    public void Shoot(int i, Vector2 dir, float pw) { Clear(); id = i; left--; v[i] = dir.normalized * Speed(pw); }
    bool Round(int i, Vector2 c, float r, float bounce) { var d = p[i] - c; float q = d.magnitude; if (q >= R + r || q < 1e-6f) return false; d /= q; p[i] = c + d * (R + r); float u = Vector2.Dot(v[i], d); if (u >= 0) return false; v[i] -= d * u * (1 + bounce); hitK = Mathf.Max(hitK, -u / Fast); hitAt = c + d * r; return true; }
    public void Tick(bool guard = true)
    {
        t += Step; var was = p[id]; for (int i = 0; i < 3; i++) { if (off[i] || v[i] == Vector2.zero) continue; float s = v[i].magnitude, w = s - Drag * Step; v[i] = w <= 0 ? Vector2.zero : v[i] * (w / s); p[i] += v[i] * Step; }
        for (int i = 0; i < 3; i++) for (int j = i + 1; j < 3; j++) { if (off[i] || off[j]) continue; var d = p[j] - p[i]; float q = d.magnitude; if (q >= 2 * R || q < 1e-6f) continue; d /= q; float gap = R - q / 2; p[i] -= d * gap; p[j] += d * gap; float u = Vector2.Dot(v[i] - v[j], d); if (u <= 0) continue; float k = u * .95f; v[i] -= d * k; v[j] += d * k; touched = true; hitK = Mathf.Max(hitK, u / Fast); hitAt = (p[i] + p[j]) / 2; }
        var g = Gate(id); if (!crossed && !touched && Cross(was, p[id], p[g.a], p[g.b])) crossed = true;
        for (int i = 0; i < 3; i++) { if (off[i] || v[i] == Vector2.zero) continue; for (int k = 0; k < 4; k++) if (Round(i, Post(k), Pr, .45f)) post = true; if (guard) for (int w = 0; w < 2; w++) if (w != who && Round(i, Keeper(w), Kr, .35f)) blocked = true; if (Mathf.Abs(p[i].x) > Hx || Mathf.Abs(p[i].y) > Hz) { off[i] = true; if (Mathf.Abs(p[i].y) < Gw && Mathf.Abs(p[i].x) > Hx) goal = p[i].x > 0 ? 1 : -1; else fell = true; } }
    }
    static bool Cross(Vector2 a, Vector2 b, Vector2 c, Vector2 d) { float S(Vector2 o, Vector2 m, Vector2 n) => (m.x - o.x) * (n.y - o.y) - (m.y - o.y) * (n.x - o.x); return S(c, d, a) * S(c, d, b) < 0 && S(a, b, c) * S(a, b, d) < 0; }
    public ChukRule Copy() { var r = new ChukRule { who = who, id = id, left = left }; for (int i = 0; i < 3; i++) { r.p[i] = p[i]; r.v[i] = v[i]; r.off[i] = off[i]; } r.keep[0] = keep[0]; r.keep[1] = keep[1]; return r; }
    public void Run(bool guard) { for (int i = 0; i < 480 * 2 && Moving; i++) Tick(guard); }
    public bool Fine => crossed && !touched && !fell && !blocked;

    // ── 두는 머리 ── 튕길 수 있는 걸 하나씩 미리 굴려 봄
    public struct Shot { public int id; public Vector2 dir; public float power, score; public bool goal; }
    static readonly float[] Off = { -.75f, -.35f, 0, .35f, .75f }, Pow = { .12f, .24f, .38f, .55f, .8f, 1 };
    public List<Shot> Ideas(float err)
    {
        var l = new List<Shot>(); float s = who == 0 ? 1 : -1; for (int i = 0; i < 3; i++) { var g = Gate(i); var c = (p[g.a] + p[g.b]) / 2; var h = (p[g.b] - p[g.a]) / 2; float room = h.magnitude - 2 * R - .001f; if (room < 0) continue; var hn = h.normalized; foreach (float o in Off) foreach (float pw in Pow) { var d = (c + hn * room * o - p[i]).normalized; l.Add(Try(i, d, pw, err, room * (1 - Mathf.Abs(o)))); } for (int k = -2; k <= 2; k++) { var d = (new Vector2(s * Hx, k * .5f * (Gw - R)) - p[i]).normalized; l.Add(Try(i, d, .85f, err, room * .5f)); } } return l;
    }
    // err는 빗나가는 각도(도). 튕긴 다음 자리가 얼마나 넣기 좋은지까지 봄
    static float Odds(float dist, float err) => Mathf.Clamp01(.06f + .50f * (.0085f / Mathf.Max(.03f, dist)) / (err * Mathf.Deg2Rad)) * Mathf.Lerp(1, .50f, Mathf.InverseLerp(.10f, .32f, dist));
    Shot Try(int i, Vector2 d, float pw, float err, float room)
    {
        float s = who == 0 ? 1 : -1; var r = Copy(); r.Shoot(i, d, pw); r.Run(false); var q = new Shot { id = i, dir = d, power = pw, score = -1 }; if (!r.crossed || r.touched || r.fell || r.goal == -s) return q; float safe = Mathf.Clamp01(.15f + .75f * room / Mathf.Max(.02f, ((p[Gate(i).a] + p[Gate(i).b]) / 2 - p[i]).magnitude) / (err * Mathf.Deg2Rad));
        if (r.goal == s) { q.goal = true; q.score = safe * Odds(s * (s * Line - p[i].x), err); if (left == 1) q.score += 1; return q; } if (left == 1) { q.score = 0; return q; }
        float best = 0; for (int k = 0; k < 3; k++) { var g = Gate(k); var h = r.p[g.b] - r.p[g.a]; var m = (r.p[g.a] + r.p[g.b]) / 2 - r.p[k]; float w = h.magnitude - 2 * R, a = Mathf.Abs(Vector2.Dot(new Vector2(-h.y, h.x).normalized, m.normalized)), open = Mathf.Clamp01((w - .004f) / .03f) * Mathf.Clamp01(a * 1.3f), dist = Mathf.Max(.03f, s * (s * Line - r.p[k].x)); best = Mathf.Max(best, open * Odds(dist, err) * (s * m.x > -.005f ? 1 : .35f)); } q.score = safe * .90f * best; return q;
    }
}
