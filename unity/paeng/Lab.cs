using System; using System.Linq; using System.Collections.Generic; using System.Threading; using System.Threading.Tasks; using UnityEngine;
// 팽이 규칙만 유니티 없이 돌려 보기. ./paeng/lab.sh          표   ./paeng/lab.sh fit 초     숫자 맞추기
static class Lab
{
    class R { public int gods; public int win = -1; public float t; public int n; public bool rang; }
    static R Fight(int A, int B, float pa, float pb, int seed, float sa = -1, float sb = -1)
    {
        var w = new PaengRule((uint)(seed * 7919 + 13)); float a = w.Rnd() * 6.283f, b = a + 3.1416f + w.Rnd() - .5f; Vector2 D(float q) => new Vector2(Mathf.Cos(q), Mathf.Sin(q)); w.Shoot(0, Paengi.Of(A), D(a) * Paengi.Spot[A], pa, .05f * w.Rnd(), D(w.Rnd() * 6.283f), .05f * w.Rnd()); w.Shoot(1, Paengi.Of(B), D(b) * Paengi.Spot[B], pb, .05f * w.Rnd(), D(w.Rnd() * 6.283f), .05f * w.Rnd());
        int gods = 0; while (!w.Over && w.t < 80) { w.Tick(); if (sa >= 0 && w.Mind(0, sa, PaengRule.Step)) w.Pil(0); if (sb >= 0 && w.Mind(1, sb, PaengRule.Step)) w.Pil(1); gods += w.evs.Count(e => e.kind == PaengRule.Kind.Land); w.evs.Clear(); } return new R { gods = gods, win = w.Over ? 1 - w.loser : -1, t = w.t, n = w.hits, rang = w.rang };
    }
    static (float win, float t, float n, float o) Many(int A, int B, float pa, float pb, int N, int sd, float sa = -1, float sb = -1) { var q = new R[N]; Parallel.For(0, N, i => { bool f = i % 2 == 1; var r = f ? Fight(B, A, pb, pa, sd + i, sb, sa) : Fight(A, B, pa, pb, sd + i, sa, sb); if (f && r.win >= 0) r.win = 1 - r.win; q[i] = r; }); return (q.Count(r => r.win == 0) / (float)N, q.Average(r => r.t), q.Average(r => (float)Math.Min(r.n, 40)), q.Count(r => r.rang) / (float)N); }
    static readonly (int, int, float)[] Eq = { (0, 1, .5f), (0, 2, .58f), (0, 3, .45f), (1, 2, .45f), (1, 3, .56f), (2, 3, .5f) };
    static void Put(float[] p) { PaengRule.Bite = p[0]; PaengRule.Base = p[1]; PaengRule.Out = p[2]; PaengRule.Pull_ = p[3]; for (int i = 0; i < 4; i++) { Paengi.Rings[i].kk = p[4 + i]; Paengi.Rings[i].pw = p[8 + i]; Paengi.Tips[i].wr = p[12 + i]; } PaengRule.Gy = p[16]; PaengRule.Ok = p[17]; }
    static readonly float[] Lo = { .3f, 6, .5f, 2f, .4f, .4f, .5f, .6f, .7f, .7f, .7f, .4f, .2f, .3f, .4f, .4f, 0, 0 }, Hi = { 1, 30, 1.4f, 16, 1.1f, 1.1f, 1.2f, 1.2f, 2.4f, 2.2f, 1.8f, 1.4f, 1.2f, 1.5f, 2.5f, 3.5f, 3, .5f };
    static double Cost(float[] p, int N, int sd)
    {
        Put(p); double L = 0; float o = 0, c = 0; float P(float x) => Mathf.Max(0, x); foreach (var (a, b, g) in Eq) { var q = Many(a, b, .8f, .8f, N, sd); L += (q.win - g) * (q.win - g) * 5 + P(9 - q.t) * P(9 - q.t) * .02 + P(q.t - 15) * P(q.t - 15) * .02 + P(12 - q.n) * P(12 - q.n) * .02 + P(q.t / Mathf.Max(1, q.n) - .75f) * P(q.t / Mathf.Max(1, q.n) - .75f) * 2; o += q.o / 6; }
        for (int a = 0; a < 4; a++) for (int b = 0; b < 4; b++) { var q = Many(a, b, 1, .7f, N / 3, sd + 999); if (a == b) L += P(.85f - q.win) * P(.85f - q.win) * 4; else { c += q.win / 12; L += P(.55f - q.win) * P(.55f - q.win) * 3; } } return L + (c - .78) * (c - .78) * 8 + (o - .38) * (o - .38) * 2;
    }
    static void Table(int N, int sd, float s = -1)
    {
        foreach (var (a, b, g) in Eq) { var q = Many(a, b, .8f, .8f, N, sd, s, s); Console.WriteLine($"{Paengi.Names[a]}:{Paengi.Names[b]}  이김 {q.win * 100:0}%  {q.t:0.0}초  부딪힘 {q.n:0}  밖 {q.o * 100:0}%"); }
        Console.WriteLine("세게(1.0) 대 약하게(.7). 줄이 센 쪽"); for (int a = 0; a < 4; a++) Console.WriteLine("  " + Paengi.Names[a] + "  " + string.Join("  ", Enumerable.Range(0, 4).Select(b => $"{Many(a, b, 1, .7f, N, sd + 5, s, s).win * 100,3:0}%")));
    }
    static void Main(string[] A)
    {
        var p0 = new[] { PaengRule.Bite, PaengRule.Base, PaengRule.Out, PaengRule.Pull_ }.Concat(Paengi.Rings.Select(r => r.kk)).Concat(Paengi.Rings.Select(r => r.pw)).Concat(Paengi.Tips.Take(4).Select(r => r.wr)).Concat(new[] { PaengRule.Gy, PaengRule.Ok }).ToArray();
        if (A.Length > 0 && A[0] == "game")      // 진짜로 할 때처럼. 나 .93, 덕배는 솜씨대로
        {
            foreach (var sk in new[] { .3f, .6f, 1f }) foreach (var me in new[] { .75f, .93f }) { var q = new R[400]; Parallel.For(0, 400, i => q[i] = Fight(i % 4, i / 4 % 4, me, .62f + .3f * sk, i, .6f, sk)); var ts = q.Select(r => r.t).OrderBy(x => x).ToArray(); Console.WriteLine($"덕배 솜씨 {sk} 나 {me}: 이김 {q.Count(r => r.win == 0) / 4f:0}%  길이 {ts[40]:0.0} / {ts[200]:0.0} / {ts[360]:0.0}초  부딪힘 {q.Average(r => (float)r.n):0}  필살기 {q.Average(r => (float)r.gods):0.0}번"); }
            return;
        }
        if (A.Length > 0 && A[0] == "fit")
        {
            float sec = float.Parse(A[1]); var z = new System.Random(A.Length > 2 ? int.Parse(A[2]) : 1); var t0 = DateTime.Now; var best = p0; double L = Cost(p0, 36, 1); int n = 0; float El() => (float)(DateTime.Now - t0).TotalSeconds / sec; Console.WriteLine($"처음 {L:0.00}");
            while (El() < 1) { float k = Mathf.Lerp(.22f, .03f, El()); var p = best.Select((v, i) => z.NextDouble() < .3 ? Mathf.Clamp(v + (Hi[i] - Lo[i]) * k * (float)(z.NextDouble() + z.NextDouble() - 1), Lo[i], Hi[i]) : v).ToArray(); int sd = 1 + n / 60 * 400; if (n % 60 == 0) L = Cost(best, 36, sd); double c = Cost(p, 36, sd); n++; if (c < L) { L = c; best = p; } }
            Put(best); Console.WriteLine($"{n}번, {L:0.00}\n" + string.Join(", ", best.Select(v => v.ToString("0.000")))); Table(200, 50000);
        }
        else { int N = A.Length > 0 ? int.Parse(A[0]) : 200; Table(N, 50000); Console.WriteLine("\n둘 다 필살기 쓸 때(솜씨 .5)"); Table(N, 50000, .5f); Console.WriteLine("\n필살기 솜씨만 다를 때(1 대 .2, 같은 팽이): " + string.Join("  ", Enumerable.Range(0, 4).Select(a => $"{Many(a, a, .8f, .8f, N, 7, 1, .2f).win * 100:0}%"))); }
    }
}
