using System; using System.Linq; using UnityEngine;
// 손가락 축구를 유니티 없이 돌려 봄. ./ruleab.sh 나갈폴더 chuk/Lab.cs Assets/Scripts/Matdae/ChukRule.cs -- 판수
static class Lab
{
    static void Main(string[] a)
    {
        int N = a.Length > 0 ? int.Parse(a[0]) : 60; float[] sk = { .15f, .4f, .65f, .9f };
        foreach (var x in sk) foreach (var y in sk) { if (y < x) continue; int win = 0, lose = 0, tie = 0; float sec = 0, gol = 0, cha = 0, ppae = 0, mine = 0, tt = 0, gidung = 0; for (int i = 0; i < N; i++) { var (p, q, T, r) = Pan(x, y, i); if (p > q) win++; else if (p < q) lose++; else tie++; sec += T; gol += p + q; cha += r[0]; ppae += r[1]; mine += r[2]; tt += T; gidung += r[3]; } Console.WriteLine($"{x:0.00} 대 {y:0.00}: {win * 100 / N}% {lose * 100 / N}% 비김 {tie * 100 / N}%  {sec / N:0}초, 골 {gol / N:0.0}, 찬 것 {cha / N:0}, 뺏음 {ppae / N:0.0}, 공 가진 몫 {mine / tt:0.00}, 기둥 {gidung / N:0.0}"); }
    }
    static (int, int, float, float[]) Pan(float x, float y, int seed)
    {
        var rn = new System.Random(seed * 7 + 3); Func<float> f = () => (float)rn.NextDouble(); var r = new ChukRule(); var m = new[] { new ChukMind(0, x, f), new ChukMind(1, y, f) }; int[] sc = new int[2]; float T = 0, mine = 0; int who = seed % 2; int ppae = 0, cha = 0, gi = 0; r.Lay(who); while (sc[0] < 3 && sc[1] < 3 && T < 90)
        {
            for (int w = 0; w < 2; w++) { var q = m[w]; q.Step(r, 1 / 60f); var s = r.s[w]; s.to = s.p + Vector2.ClampMagnitude(q.to - s.p, .05f); s.balb = q.balb; if (q.cha) r.Cha(w, q.way, q.se, q.ttui); if (q.ppeot) r.Ppeotgi(w, q.way); }
            for (int i = 0; i < 4; i++) r.Tick(); T += 1 / 60f; if (r.mine >= 0) mine += 1 / 60f; foreach (var e in r.evs) { if (e.k == ChukRule.Kind.Cha && e.se > .2f) cha++; if (e.k == ChukRule.Kind.Ppae) ppae++; if (e.k == ChukRule.Kind.Gidung) gi++; } r.evs.Clear(); if (float.IsNaN(r.b.x)) throw new Exception("NaN"); if (r.gol >= 0) { sc[r.gol]++; who = 1 - r.gol; r.Lay(who); }
        }
        return (sc[0], sc[1], T, new[] { (float)cha, ppae, mine, gi });
    }
}
