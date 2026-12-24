using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

// 팽이, 고무 딱지, 학종이 숫자만 재 보기. 화면 없이 규칙을 몇백 번 돌림: ./shot.sh lab -   결과는 Logs/matdaelab.txt
public static class MatdaeLab
{
    static float B(System.Random q) => ((float)(q.NextDouble() + q.NextDouble() + q.NextDouble()) - 1.5f) / .87f; static float U(System.Random q, float a, float b) => a + (b - a) * (float)q.NextDouble();
    public static void Run()
    {
        try
        {
            var b = new StringBuilder(); var t0 = DateTime.Now; string only = Shot.Arg("only", "all"); var six = new ParallelOptions { MaxDegreeOfParallelism = 6 }; object key = new object();
            // 팽이: 부품마다 이기는 비율, 걸린 시간, 어떻게 끝나나
            if (only != "hak")
            {
                var win = new float[3, 3]; var cnt = new float[3, 3]; float sec = 0, hits = 0, big = 0; int rang = 0, n = 0, longest = 0, stuck = 0; var secs = new System.Collections.Generic.List<float>();
                PaengRule Fight(int g, Paengi x, Paengi y, float px, float py, System.Random q) { var r = new PaengRule((uint)(g * 7919 + 13)); r.Shoot(0, x, new Vector2(U(q, -.09f, -.03f), U(q, -.05f, .05f)), px, .1f, Vector2.right * .5f); r.Shoot(1, y, new Vector2(U(q, .03f, .08f), U(q, -.05f, .06f)), py, .1f, Vector2.left * .5f); for (int i = 0; i < 480 * 90 && !r.Over; i++) r.Tick(); return r; }
                Parallel.For(0, 900, six, g => { var q = new System.Random(g); var x = new Paengi(q.Next(3), q.Next(3), q.Next(3)); var y = new Paengi(q.Next(3), q.Next(3), q.Next(3)); var r = Fight(g, x, y, .8f, .8f, q); lock (key) { n++; if (!r.Over) { stuck++; return; } secs.Add(r.t); sec += r.t; hits += r.hits; if (r.rang) rang++; longest = Mathf.Max(longest, (int)r.t); big += r.bumps.Count(k => k.power > .62f && !k.rim); int w = 1 - r.loser; var a = w == 0 ? x : y; var o = w == 0 ? y : x; int[] pa = { a.ring, a.disk, a.tip }, po = { o.ring, o.disk, o.tip }; for (int k = 0; k < 3; k++) if (pa[k] != po[k]) { win[k, pa[k]]++; cnt[k, pa[k]]++; cnt[k, po[k]]++; } } });
                secs.Sort(); b.AppendLine($"팽이 {n}판: 평균 {sec / n:0.0}초(가운데 {secs[secs.Count / 2]:0.0}, 짧은 1할 {secs[secs.Count / 10]:0.0}, 긴 1할 {secs[secs.Count * 9 / 10]:0.0}, 제일 긴 것 {longest}), 부딪힘 {hits / n:0.0}번, 느린 화면 나올 만한 것 {big / n:0.0}번, 밖으로 나간 것 {100 * rang / n}%, 90초 안에 안 끝난 것 {stuck}"); string[][] nm = { Paengi.Rings, Paengi.Disks, Paengi.Tips }; for (int k = 0; k < 3; k++) b.AppendLine("  이기는 비율 " + string.Join("  ", Enumerable.Range(0, 3).Select(i => $"{nm[k][i]} {100 * win[k, i] / Mathf.Max(1, cnt[k, i]):0}%")));
                foreach (float p in new[] { .1f, .4f, .7f, 1f }) { int w = 0; Parallel.For(0, 300, six, g => { var q = new System.Random(g + 9000); var r = Fight(g + 5000, new Paengi(q.Next(3), q.Next(3), q.Next(3)), new Paengi(q.Next(3), q.Next(3), q.Next(3)), p, U(q, .45f, .92f), q); if (r.loser == 1) Interlocked.Increment(ref w); }); b.AppendLine($"  내 세기 {p:0.0}: 이긴 비율 {w / 3}%"); }
                var u = Fight(3, new Paengi(0, 0, 0), new Paengi(1, 1, 1), .8f, .7f, new System.Random(3)); var v = Fight(3, new Paengi(0, 0, 0), new Paengi(1, 1, 1), .8f, .7f, new System.Random(3)); b.AppendLine("  같은 씨앗 같은 결과: " + (u.t == v.t && u.loser == v.loser && u.s[0].p == v.s[0].p));
            }
            // 고무 딱지
            foreach (float me in only != "all" ? new float[0] : new[] { .3f, .6f, .9f })
            {
                int win = 0, G = 120, turns = 0, hm = 0, fm = 0, hb = 0, fb = 0, far = 0; float sec = 0; Parallel.For(0, G, six, g =>
                {
                    var q = new System.Random(g * 31 + (int)(me * 100)); var r = new Rule((uint)(g * 15485863 + 11), new[] { new Card(6 + g % 5), new Card(6 + (g + 1) % 5, g % 2), new Card(6 + (g + 3) % 5) }, new[] { new Card(6 + (g + 2) % 5), new Card(6 + (g + 4) % 5, 1), new Card(11) }) { turn = 1 }; var bot = new Bot(); int t = 0, a = 0, af = 0, b2 = 0, bf = 0, fr = 0; float sc = 0;
                    for (; t < 200 && r.Winner < 0; t++) { if (r.ground < 0) r.Lay(1 - r.turn, r.hand[1 - r.turn][0]); int w = r.turn; Rule.Hit h; if (w == 1) { bot.sure = .02f + .12f * Mathf.Clamp(3 - r.hand[1].Count, 0, 2); bot.dice = q; bot.Begin(r, 1); for (int i = 0; i < 900 && !bot.fire; i++) bot.Tick(r, 1, 1 / 60f); b2++; h = r.Play(bot.card, bot.aim, bot.hold); if (h.flip) bf++; } else { a++; h = r.Play(r.all[r.ground].King ? r.hand[0].OrderBy(x => -r.all[x].Swing).First() : r.hand[0][q.Next(r.hand[0].Count)], r.Best + new Vector2(B(q), B(q)) * Mathf.Lerp(.055f, .010f, me), Rule.Full + .1f + B(q) * Mathf.Lerp(.25f, .05f, me)); if (h.flip) af++; } if (h.far) fr++; sc += Mathf.Max(h.a.Sec, h.b.Sec); }
                    lock (key) { turns += t; hm += a; fm += af; hb += b2; fb += bf; far += fr; sec += sc; if (r.Winner == 0) win++; }
                }); b.AppendLine($"고무 딱지 솜씨 {me:0.0}: 내가 넘긴 것 {100 * fm / Mathf.Max(1, hm)}%, 덕배 {100 * fb / Mathf.Max(1, hb)}%, 이긴 판 {100 * win / G}%, 한 판에 {turns / (float)G:0.0}번, 구르는 시간 {sec / turns:0.00}초, 너무 멀리 간 것 {100 * far / turns}%");
            }
            // 학종이
            foreach (float me in only == "paeng" ? new float[0] : new[] { .3f, .6f, .9f }) foreach (int way in new[] { 0, 1 })
            {
                int G = 400, win = 0, tie = 0, blows = 0, mine = 0, got = 0, off = 0, none = 0, most = 0; for (int g = 0; g < G; g++)
                {
                    var q = new System.Random(g * 17 + 3); var r = new HakRule((uint)(g * 7907 + 5)); r.Stack(Enumerable.Range(0, 16).OrderBy(_ => q.Next()).Take(12).ToList().OrderBy(p => HakRule.Foil(p) ? 0 : 1)); r.turn = g % 2;
                    while (!r.Over && r.blows < 40) { int w = r.turn, y = w == 1 ? (q.NextDouble() < .75 ? 0 : 1) : way; float e = w == 1 ? .020f : Mathf.Lerp(.035f, .006f, me); var aim = w == 1 ? r.Best(y) + new Vector2(U(q, -1, 1), U(q, -1, 1)) * e : r.Best(y) + new Vector2(B(q), B(q)) * e; float h = w == 1 ? Rule.Full + U(q, -.22f, .30f) : Rule.Full + .12f + B(q) * Mathf.Lerp(.25f, .05f, me); var x = r.Play(y, aim, h); if (w == 0) { mine++; got += x.won; off += x.off; if (x.won == 0) none++; most = Mathf.Max(most, x.won); } }
                    blows += r.blows; if (r.Winner == 0) win++; if (r.got[0] == r.got[1]) tie++;
                } b.AppendLine($"학종이 솜씨 {me:0.0} {(way == 0 ? "손뼉" : "책상")}: 이긴 판 {100 * win / G}% 똑같음 {100 * tie / G}%, 한 판에 {blows / (float)G:0.0}번, 한 번에 {got / (float)mine:0.00}장(최고 {most}), 못 넘긴 것 {100 * none / mine}%, 책상 밖 {off / (float)mine:0.00}장");
            }
            b.AppendLine("걸린 시간 " + (DateTime.Now - t0).TotalSeconds.ToString("0.0") + "초"); System.IO.Directory.CreateDirectory("Logs"); System.IO.File.WriteAllText("Logs/matdaelab.txt", b.ToString()); Debug.Log("[Build] 숫자 다 잼"); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
