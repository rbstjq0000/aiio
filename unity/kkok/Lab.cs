using System; using System.Collections.Generic; using System.Linq; using UnityEngine;
// 꼭대기 대장 숫자 재기. ./ruleab.sh 나갈폴더 kkok/Lab.cs Assets/Scripts/Ttwi/KkokRule.cs -- 판수 [이름=값 ...]
static class Lab
{
    class Mom { public float c = -1, len; public Vector3 pa, pb; public int b; public KkokMeori m; public int ju; public float don; public bool jip; } static Vector2 C => KkokMeori.C; static float Y(int d) => d < 0 ? 0 : KkokRule.Nopi[d]; static Vector3 W(Vector2 p, float y) => new Vector3(p.x, y, p.y);
    static void Gada(KkokRule r, KkokRule.Saram s, Mom m, KkokMeori.Tteut o, int jip, float dt)
    {
        if (m.c >= 0) { m.c += dt; float k = Mathf.Clamp01(m.c / m.len); s.p = Vector3.Lerp(m.pa, m.pb, k); if (k >= 1) { m.c = -1; s.dan = m.b; } return; }
        var q = s.P - C; float u = KkokMeori.U(q); if (s.mot > 0 || s.Japhim || s.nu >= 0) return; int n = s.dan + 1;
        // 짚은 손이 다 올라가면 한 번. 다 짚으면 윗단
        if (jip >= 0) m.jip = true; if (m.jip && s.sT >= s.sD) { m.jip = false; s.sonN++; if (s.sonN >= KkokRule.Son[n]) { if (n == KkokRule.Kkok && r.da.Any(x => x != s && x.dan == n)) { s.sonN--; } else { s.dan = n; s.sonN = 0; s.p = W(C + KkokMeori.Q(u, n == KkokRule.Kkok ? 0 : KkokRule.Ban[n] - .12f), Y(n)); return; } } }
        if (s.sonN > 0 || m.jip) { float pr = (s.sonN + (m.jip ? Mathf.Clamp01(s.sT / s.sD) : 0)) / KkokRule.Son[n]; s.p.y = Mathf.Lerp(Y(s.dan), Y(n), pr * .9f); return; }
        if (o.gaman || s.dan == KkokRule.Kkok) return; float v = (s.dan < 0 ? 3.0f : o.run ? 1.9f : 1.1f) * dt, rr = Mathf.Max(.3f, Mathf.Max(Mathf.Abs(q.x), Mathf.Abs(q.y))), du = KkokMeori.DU(u, KkokMeori.U(o.p - C)), to = Mathf.Max(Mathf.Abs(o.p.x - C.x), Mathf.Abs(o.p.y - C.y)); u += Mathf.Clamp(du * rr, -v, v) / rr; s.p = W(C + KkokMeori.Q(u, Mathf.MoveTowards(rr, to, v)), Y(s.dan));
    }
    static void Main(string[] a)
    {
        int N = a.Length > 0 ? int.Parse(a[0]) : 100; foreach (var x in a.Skip(1)) { var kv = x.Split('='); typeof(KkokRule).GetField(kv[0]).SetValue(null, float.Parse(kv[1])); } float dt = 1 / 30f;
        foreach (int P in new[] { 2, 3, 4, 5, 6, 8 })
        {
            var len = new List<float>(); int jum = 0, ij = 0; float tt = 0, dd = 0, du = 0, cha = 0, ot = 0; int oN = 0; var k_ = new int[12]; var win = new float[4]; var cnt = new float[4]; float first = 0; int ppae = 0, wT = 0;
            for (int g = 0; g < N; g++)
            {
                var r = new KkokRule(); var mo = new Dictionary<int, Mom>(); for (int i = 0; i < P; i++) { r.da.Add(new KkokRule.Saram { id = i, p = W(C + KkokMeori.Q(KkokMeori.Ssijak(i), KkokMeori.Ga(-1)), 0) }); int ty = (i + g) % 4; mo[i] = new Mom { ju = ty, m = new KkokMeori(g * 31 + i, ty is 0 or 2 ? .25f : .9f, ty < 2 ? .25f : .8f) }; } r.Sijak(); int lead = -1; bool f = false;
                while (!r.kkeut)
                {
                    foreach (var s in r.da) { var m = mo[s.id]; var o = m.m.Hae(r, s, dt); int j = r.Na(s, o.nul, m.c < 0 && s.dan < KkokRule.Kkok, dt); Gada(r, s, m, o, j, dt); }
                    r.Jeomsu(dt); foreach (var e in r.il.ToArray())
                    {
                        k_[e.k]++; var s = r.Of(e.id); if (e.k == 4) r.Teollim(r.Of(e.wi)); if (e.k == 1) { mo[s.id].jip = false; s.sonN = Mathf.Max(0, s.sonN - 1); }
                        if (e.k == 5) { bool wi = s.dan == KkokRule.Kkok; if (wi) wT++; int n = r.Ppaetgi(s, r.Of(e.wi), wi); if (n > 0) ppae++; var m = mo[s.id]; m.jip = false; int b = s.sonN > 0 ? s.dan : Mathf.Max(-1, s.dan - 2); s.sonN = 0; float u = KkokMeori.U(s.P - C + new Vector2(.01f, 0)); m.pa = s.p; m.b = b; m.pb = W(C + KkokMeori.Q(u, KkokMeori.Ga(b)), Y(b)); m.c = 0; m.len = .6f; s.dan = Mathf.Max(b, -1); }
                        if (e.k == 7 && !f) { f = true; first += r.t; } if (e.k == 7) { oN++; }
                    } r.il.Clear(); tt += dt; if (r.dae >= 0) { dd += dt; if (r.Of(r.dae).du) du += dt; } int b_ = r.Sunwi()[0].id; if (b_ != lead) { lead = b_; jum++; }
                }
                len.Add(r.t); var ws = r.Sunwi(); foreach (var s in r.da) cnt[mo[s.id].ju]++; win[mo[ws[0].id].ju]++; cha += ws[0].Jeom - ws[1].Jeom; if (r.igin >= 0) ij++;
            }
            len.Sort(); float F(int i) => k_[i] / (float)N; Console.WriteLine($"{P}명 길이 {len[N / 10]:0}/{len[N / 2]:0}/{len[N * 9 / 10]:0} 20점 {ij * 100 / N}% 일등 바뀜 {jum / (float)N:0.0} 점수 차 {cha / N:0.0} 첫 꼭대기 {first / N:0.0}초 찬 시간 {dd / tt * 100:0}% 두 배 {du / Mathf.Max(.01f, dd) * 100:0}% 오름 {oN / (float)N:0.0} 한 번에 {dd / Mathf.Max(1, oN):0.0}초 | 짚음 {F(0):0} 미끌 {F(1):0} 잡음 {F(2):0} 털림 {F(4):0} 헛털기 {F(11):0} 떨어짐 {F(5):0}(꼭대기 {wT / (float)N:0.0}, 뺏김 {ppae / (float)N:0.0}) | 이긴 몫 느긋서툶 {win[0] / cnt[0] * P * 100:0} 느긋잘함 {win[1] / cnt[1] * P * 100:0} 급함서툶 {win[2] / cnt[2] * P * 100:0} 급함잘함 {win[3] / cnt[3] * P * 100:0}");
        }
    }
}
