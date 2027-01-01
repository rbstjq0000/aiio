using System.Collections.Generic;
using UnityEngine;

// 알까기 규칙이랑 판정. 화면은 모름. 들어오는 건 (어느 알, 어느 쪽, 얼마나 세게)뿐이고 같은 걸 넣으면 늘 똑같이 구름
// 바둑판 위에서 번갈아 튕겨 상대 알을 밖으로 밀어냄. 한쪽 알이 다 떨어지면 끝
public class AlkkaRule
{
    public class Stone { public int id, side; public Vector2 p, v; public bool off; }
    public struct Hit { public Vector2 at; public float k, t; public int a, b; }

    public const float R = .0109f, Hx = .212f, Hz = .2275f, Step = 1 / 480f, Fast = 2.35f, Gx = .0220f, Gz = .0237f; const float Drag = 2.5f, Bounce = .93f; public const int N = 5;      // 알 지름 2.2cm, 판 42.4 x 45.5cm
    public readonly List<Stone> all = new List<Stone>(); public readonly List<Hit> hits = new List<Hit>(); public readonly List<int> fell = new List<int>(); public int turn, shots; public float t; public bool dwi;      // dwi는 사람끼리 할 때 들어온 쪽. 부딪힘을 따지는 차례를 방장이랑 맞춤

    // ── 놓는 모양 ── 내 쪽에서 본 바둑판 눈금(가운데에서 몇 줄 뒤, 옆으로 몇 줄)
    public static readonly string[] Shapes = { "한 줄", "학 날개", "앞뒤 두 줄" }, ShapeSay = { "넓게 벌려서 한 번에 둘은 안 맞음", "가운데는 뒤로, 양 끝은 앞으로", "앞줄 셋이 뒷줄 둘을 가려 줌" };
    static readonly (int back, int side)[][] at = { new[] { (6, -6), (6, -3), (6, 0), (6, 3), (6, 6) }, new[] { (4, -6), (6, -3), (7, 0), (6, 3), (4, 6) }, new[] { (4, -4), (4, 0), (4, 4), (7, -2), (7, 2) } };
    public static Vector2 Spot(int shape, int w, int i) { var (b, s) = at[shape][i]; return new Vector2((w == 0 ? -b : b) * Gx, s * Gz); }
    public void Lay(int s0, int s1) { all.Clear(); for (int w = 0; w < 2; w++) for (int i = 0; i < N; i++) all.Add(new Stone { id = w * N + i, side = w, p = Spot(w == 0 ? s0 : s1, w, i) }); }

    public int Left(int w) { int n = 0; foreach (var s in all) if (s.side == w && !s.off) n++; return n; }
    public bool Over => Left(0) == 0 || Left(1) == 0; public int Winner => Left(0) == Left(1) ? -1 : Left(0) > Left(1) ? 0 : 1;
    public bool Moving { get { foreach (var s in all) if (!s.off && s.v != Vector2.zero) return true; return false; } }

    public void Shoot(int id, Vector2 dir, float power) { hits.Clear(); fell.Clear(); t = 0; shots++; all[id].v = dir.normalized * Speed(power); }
    public static float Speed(float power) => .28f + (Fast - .28f) * Mathf.Clamp01(power);
    public void Tick()
    {
        t += Step; foreach (var s in all) { if (s.off || s.v == Vector2.zero) continue; float v = s.v.magnitude, w = v - Drag * Step; s.v = w <= 0 ? Vector2.zero : s.v * (w / v); s.p += s.v * Step; }
        for (int i = 0; i < all.Count; i++) for (int j = i + 1; j < all.Count; j++)
            {
                var a = all[dwi ? (i + N) % (2 * N) : i]; var b = all[dwi ? (j + N) % (2 * N) : j]; if (a.off || b.off) continue; var d = b.p - a.p; float q = d.sqrMagnitude; if (q >= 4 * R * R || q < 1e-12f) continue; float l = Mathf.Sqrt(q); d /= l; float gap = R - l / 2; a.p -= d * gap; b.p += d * gap; float u = Vector2.Dot(a.v - b.v, d); if (u <= 0) continue; float k = u * (1 + Bounce) / 2; a.v -= d * k; b.v += d * k; hits.Add(new Hit { at = (a.p + b.p) / 2, k = Mathf.Clamp01(u / Fast), t = t, a = a.id, b = b.id });
            }
        foreach (var s in all) if (!s.off && (Mathf.Abs(s.p.x) > Hx || Mathf.Abs(s.p.y) > Hz)) { s.off = true; fell.Add(s.id); }
    }
    public void Run() { for (int i = 0; i < 480 * 4 && Moving; i++) Tick(); }
    public int Fell(int w) { int n = 0; foreach (int i in fell) if (all[i].side == w) n++; return n; }
    public AlkkaRule Copy() { var r = new AlkkaRule { turn = turn, shots = shots, dwi = dwi }; foreach (var s in all) r.all.Add(new Stone { id = s.id, side = s.side, p = s.p, v = s.v, off = s.off }); return r; }

    // ── 덕배 머리 ── 칠 만한 걸 하나씩 미리 굴려 보고 제일 나은 것
    public struct Shot { public int id; public Vector2 dir; public float power, score; }
    static readonly float[] Thin = { 0, -.35f, .35f, -.7f, .7f }, Hard = { .45f, .72f, 1 };
    public List<Shot> Ideas(int w) { var l = new List<Shot>(); foreach (var a in all) if (a.side == w && !a.off) foreach (var b in all) if (b.side != w && !b.off) foreach (float q in Thin) foreach (float h in Hard) { var d = b.p - a.p; var n = new Vector2(-d.y, d.x).normalized; l.Add(new Shot { id = a.id, dir = (d + n * q * 2 * R).normalized, power = h }); } return l; }
    public float Score(Shot s, int w)
    {
        var r = Copy(); r.Shoot(s.id, s.dir, s.power); r.Run(); float v = r.Fell(1 - w) - 1.15f * r.Fell(w); if (r.Left(1 - w) == 0) v += 4; if (r.Left(w) == 0) v -= 5;
        foreach (var a in r.all) if (!a.off) { float e = Mathf.Min(Hx - Mathf.Abs(a.p.x), Hz - Mathf.Abs(a.p.y)); v += (a.side == w ? -1 : 1) * .10f * Mathf.Clamp01(1 - e / .05f); } return v;
    }
    // 서툴수록 제일 좋은 수를 못 보고 몇 번째로 좋은 걸 고름. u는 0~1 주사위
    public static int Dull(float miss, float u, int n) => (int)(Mathf.InverseLerp(1.4f, 4.6f, miss) * u * Mathf.Min(26, n * .5f));
    public static Shot Miss(Shot s, float a, float p) { s.dir = Quaternion.Euler(0, 0, a) * s.dir; s.power = Mathf.Clamp(s.power * (1 + p), .1f, 1); return s; }
}
