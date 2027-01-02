using System; using System.Linq; using UnityEngine;
// 딱지 판쓸이를 유니티 없이 돌려 봄. ./ruleab.sh 나갈폴더 ddak/Lab.cs Assets/Scripts/Ddak/SseuriRule.cs Assets/Scripts/Ddak/Rule.cs -- 판수 [Ga Neo]
// 솜씨는 자리 맞추는 만큼(비끼는 mm), 빠르기는 그 사람 팔 힘. 자리가 먼저고 힘이 그다음인지 봄
static class Lab
{
    static void Main(string[] a)
    {
        int N = a.Length > 0 ? int.Parse(a[0]) : 80; if (a.Length > 1) SseuriRule.Ga = float.Parse(a[1]); if (a.Length > 2) SseuriRule.Neo = float.Parse(a[2]); var who = new[] { ("처음 15mm 2.8", 15f, 2.8f), ("보통 10mm 3.4", 10f, 3.4f), ("보통 10mm 힘 5", 10f, 5f), ("잘함 6mm 3.4", 6f, 3.4f), ("잘함 6mm 힘 5", 6f, 5f), ("고수 3mm 4.5", 3f, 4.5f) };
        foreach (var x in who) { Hana(x, N); } Console.WriteLine();
        foreach (var x in who) { string s = x.Item1.PadRight(16); foreach (var y in who) { int w = 0; for (int i = 0; i < N; i++) w += Pan(x, y, i + 1, i % 2, null) == 0 ? 1 : 0; s += $"{100 * w / N,5}%"; } Console.WriteLine(s); }
    }
    static double G(System.Random r) => (r.NextDouble() + r.NextDouble() + r.NextDouble() - 1.5) / .5;
    static void Hana((string, float, float) x, int N) { var t = new int[8]; for (int i = 0; i < N; i++) Pan(x, x, i + 1, i % 2, t); Console.WriteLine($"{x.Item1.PadRight(16)} 친 것 가운데 넘김 {100f * t[1] / t[0]:0}%  첫 장 {100f * t[6] / Math.Max(1, t[5]):0}%  한 차례에 {(float)t[3] / t[2]:0.0}장  두 장 넘게 {100f * t[7] / Math.Max(1, t[1]):0}%  한 판 {t[2] / (float)N:0.0}차례 {t[0] / (float)N:0}번"); }
    static int Pan((string, float, float) x, (string, float, float) y, int seed, int first, int[] t)
    {
        var r = new System.Random(seed * 31 + 7); int o = r.Next(5); var l = new System.Collections.Generic.List<Card>(); for (int i = 0; i < 8; i++) l.Add(new Card(i == 4 && r.NextDouble() < .5 ? 5 : (o + i) % 5)); var ru = new SseuriRule(seed, l, 20) { turn = first };
        for (int g = 0; g < 400 && ru.Igim < 0; g++)
        {
            int w = ru.turn; var q = w == 0 ? x : y; float sol = Mathf.InverseLerp(.016f, .005f, q.Item2 * .001f / .58f); if (t != null) t[2]++; int n = 0;
            while (true)
            {
                var su = ru.Goreum(sol, r); if (n > 0 && (su == null || !ru.Deo(su, 1.2f))) { if (t != null) t[3] += ru.DeomiJang(w); ru.Geuman(); break; } if (su == null) { ru.Dojil(); break; }
                float am = SseuriRule.Tteollim(n), ph = (float)G(r) * Mathf.Lerp(.55f, .15f, sol); var s = su.s + new Vector2((float)G(r), (float)G(r)) * q.Item2 * .001f + new Vector2(.93f, .37f) * am * Mathf.Sin(ph * SseuriRule.Ppareugi(n)); float top = q.Item3 + (float)G(r) * .5f; if (top < SseuriRule.Yak) top = SseuriRule.Yak;
                var h = ru.Bogi(s, top, su.gak, su.bal); bool ok = ru.Chigi(h); if (t != null) { t[0]++; if (ok) t[1]++; if (n == 0) { t[5]++; if (ok) t[6]++; } if (h.nam.Count > 1) t[7]++; } n++; if (!ok) { ru.Dojil(); break; }
                if (ru.Meok(w) + ru.Deomi(w) >= ru.goal || ru.Nameun == 0) { if (t != null) t[3] += ru.DeomiJang(w); ru.Geuman(); break; }
            }
        }
        return ru.Igim < 0 ? first : ru.Igim;
    }
}
static class Pad { public static Vector2 Aim(float dt) => default; public static int Wheel => 0; }
