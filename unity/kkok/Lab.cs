using System; using System.Collections.Generic; using System.Linq; using UnityEngine;
// 정글짐 잡기 숫자 재기. ./ruleab.sh 나갈폴더 kkok/Lab.cs Assets/Scripts/Ttwi/KkokRule.cs -- 판수 [이름=값 ...]
static class Lab
{
    public static float SulV = 2.15f, AeV = 2.0f; class Mom { public float c = -1, len; public int b; public Vector3 pa, pb; public KkokMeori m; public int ju; }
    static Vector3 W(Vector2 p, int dan) => new Vector3(p.x, dan < 0 ? 0 : KkokRule.Nopi[dan], p.y); static Vector2 C => KkokMeori.C;
    static void Gada(KkokRule r, KkokRule.Saram s, Mom m, KkokMeori.Tteut o, float dt)
    {
        bool sul = s.id == r.sul; if (r.Sene && sul) return; if (m.c >= 0) { m.c += dt; float k = Mathf.Clamp01(m.c / m.len); s.p = Vector3.Lerp(m.pa, m.pb, k); if (k > .6f) s.dan = m.b; if (k >= 1) { m.c = -1; s.p = m.pb; } return; } if (sul && r.hwi > 0) return;
        s.yaw = Mathf.MoveTowardsAngle(s.yaw, o.yaw, 420 * dt); var q = s.P - C; float u = KkokMeori.U(q); void Ga(int b, float len, float rr) { m.b = b; m.len = len; m.pa = s.p; m.pb = W(C + KkokMeori.Q(u, rr), b); m.c = 0; }
        if (o.dan != s.dan && !o.gaman) { int b = o.dan > s.dan ? s.dan + 1 : s.dan - 1; if (b == 2 && r.da.Any(x => x != s && x.dan == 2)) return; if (o.ttwieo && b < s.dan) { if (s.dan == 0 || s.dan == 2 && o.dan < 0) Ga(-1, s.dan == 2 ? .85f : .5f, 2.0f); else Ga(s.dan - 1, .5f, KkokRule.Ban[s.dan - 1] - .1f); return; } if (b > s.dan) Ga(b, b == 2 ? 1.1f : 1.35f, b == 2 ? 0 : KkokRule.An[b] + .1f); else Ga(b, .9f, b < 0 ? 1.55f : KkokRule.An[b] + .1f); return; }
        if (o.gaman || s.dan == 2) return; var to = o.p - s.P; float v = s.dan < 0 ? sul ? 3.4f : 3.2f : o.run ? sul ? SulV : AeV : 1.15f; if (to.magnitude < .03f) return;
        Vector2 n; float rr_ = Mathf.Max(Mathf.Abs(q.x), Mathf.Abs(q.y)), du = KkokMeori.DU(u, KkokMeori.U(o.p - C)), ro = Mathf.Max(Mathf.Abs(o.p.x - C.x), Mathf.Abs(o.p.y - C.y)), st = v * dt; if (Mathf.Abs(du) * rr_ > st) { u += Mathf.Sign(du) * st / rr_; n = KkokMeori.Q(u, Mathf.MoveTowards(rr_, ro, st * .5f)); } else n = Vector2.MoveTowards(q, o.p - C, st);
        float R = Mathf.Max(Mathf.Abs(n.x), Mathf.Abs(n.y)); if (s.dan >= 0) { float k = Mathf.Clamp(R, KkokRule.An[s.dan], KkokRule.Ban[s.dan]); if (R > .01f) n *= k / R; } else if (R < 1.42f) n *= 1.42f / R; s.p = W(C + n, s.dan); if (!sul) s.yaw = Mathf.Atan2(to.x, to.y) * Mathf.Rad2Deg;
    }
    static void Main(string[] a)
    {
        int N = a.Length > 0 ? int.Parse(a[0]) : 100; foreach (var x in a.Skip(1)) { var kv = x.Split('='); var f = typeof(KkokRule).GetField(kv[0]) ?? typeof(Lab).GetField(kv[0]); f.SetValue(null, float.Parse(kv[1])); } float dt = 1 / 30f;
        foreach (int P in new[] { 2, 3, 4, 5, 6, 8 })
        {
            var len = new List<float>(); int jap = 0, ttang = 0, hut = 0, deop = 0, dae = 0, jum = 0, kko = 0; float dt_ = 0, koap = 0, tt = 0, sulMax = 0; var win = new float[4]; var cnt = new float[4]; float cha = 0; int st = 0; var ij = 0;
            for (int g = 0; g < N; g++)
            {
                var r = new KkokRule(); var mo = new Dictionary<int, Mom>(); for (int i = 0; i < P; i++) { float u = i * 8f / P; r.da.Add(new KkokRule.Saram { id = i, dan = i == 0 ? -1 : 0, p = W(C + KkokMeori.Q(u, i == 0 ? 1.7f : 1.05f), i == 0 ? -1 : 0) }); int ty = (i + g) % 4; mo[i] = new Mom { ju = ty, m = new KkokMeori(g * 31 + i, ty is 0 or 2 ? .25f : .9f, ty < 2 ? .25f : .8f) }; } r.Sijak(0); int lead = -1;
                while (!r.kkeut)
                {
                    foreach (var s in r.da) { var m = mo[s.id]; if (s.id == r.sul) { var o = m.m.Sul_(r, s, dt); if (o.deop) r.Deopseok(); Gada(r, s, m, o, dt); } else Gada(r, s, m, m.m.Ae(r, s, dt), dt); }
                    r.Gada(dt); foreach (var e in r.il) { if (e.k == 0) { jap++; if (e.n > 0) kko++; } else if (e.k == 1) ttang++; else if (e.k == 5) hut++; else if (e.k == 4) deop++; else if (e.k == 3) dae++; } r.il.Clear(); tt += dt; if (r.dae >= 0) { dt_ += dt; if (r.Of(r.dae).koap) koap += dt; } sulMax = Mathf.Max(sulMax, r.sulT); int b = r.Sunwi()[0].id; if (b != lead) { lead = b; jum++; }
                }
                len.Add(r.t); st += r.bakkwim + 1; var ws = r.Sunwi(); foreach (var s in r.da) cnt[mo[s.id].ju]++; win[mo[ws[0].id].ju]++; cha += ws[0].Jeom - ws[1].Jeom; if (r.igin >= 0) ij++;
            }
            len.Sort(); Console.WriteLine($"{P}명 길이 {len[N / 10]:0}/{len[N / 2]:0}/{len[N * 9 / 10]:0} 20점 끝 {ij * 100 / N}% 일등 바뀜 {jum / (float)N:0.0} 점수 차 {cha / N:0.0} 꼭대기 찬 시간 {dt_ / tt * 100:0}% 코앞 {koap / Mathf.Max(.01f, dt_) * 100:0}% 오름 {dae / (float)N:0} 한 번에 {dt_ / Mathf.Max(1, dae):0.0}초 잡힘 {jap / (float)N:0.0}(꼭대기 {kko / (float)N:0.0}) 땅 {ttang / (float)N:0.0} 손 {deop / (float)N:0} 헛 {hut / (float)N:0} 술래 한 번 {tt / st:0}초 제일 {sulMax:0} | 이긴 몫 느긋서툶 {win[0] / cnt[0] * P * 100:0} 느긋잘함 {win[1] / cnt[1] * P * 100:0} 급함서툶 {win[2] / cnt[2] * P * 100:0} 급함잘함 {win[3] / cnt[3] * P * 100:0}");
        }
    }
}
