using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

// 딱지치기 숫자만 재 보기. 화면 없이 규칙을 몇천 번 돌림: Unity.exe -batchmode -executeMethod DdakLab.Run
public static class DdakLab
{
    static float Bell() => (UnityEngine.Random.value + UnityEngine.Random.value + UnityEngine.Random.value - 1.5f) / .87f;

    public static void Run()
    {
        try
        {
            UnityEngine.Random.InitState(3); var b = new StringBuilder(); var w0 = DateTime.Now;
            bool all = Shot.Arg("only", "all") == "all";   // -only play 면 솜씨마다 이기는 비율만, land 면 떨어지는 자리만
            if (all) {
            var cnt = new int[14]; var flip = new int[14]; float sec = 0, far = 0; int n = 0, late = 0; var peaks = new int[4];
            for (int i = 0; i < 1500; i++)
            {
                var r = new Rule((uint)(i * 7919 + 1), new[] { new Card(i % 5, i / 5 % 3) }, new[] { new Card(i / 15 % 6, i % 2) }) { turn = 0 }; r.Lay(1, 1); var h = r.Guess(0, r.Best + new Vector2(Bell(), Bell()) * .05f, UnityEngine.Random.Range(.2f, 1.4f)); int k = Mathf.Clamp((int)(h.q * 10), 0, 13); cnt[k]++; if (h.flip) flip[k]++; sec += h.a.Sec; n++; if (h.a.Sec > 2.5f) late++; far = Mathf.Max(far, h.a.p.Last().magnitude); if (!h.flip) peaks[h.peak < 15 ? 0 : h.peak < 45 ? 1 : h.peak < 75 ? 2 : 3]++;
            }
            b.AppendLine($"친 것 {n}, 평균 구르는 시간 {sec / n:0.00}초, 2.5초 넘게 구른 것 {late}, 제일 멀리 간 것 {far:0.00}m, 안 넘어간 것의 선 각도 <15:{peaks[0]} <45:{peaks[1]} <75:{peaks[2]} 그 위:{peaks[3]}"); for (int k = 3; k < 14; k++) if (cnt[k] > 0) b.AppendLine($"  q {k / 10f:0.0}~ {cnt[k],5}번  넘어감 {100f * flip[k] / cnt[k],5:0}%");
            // 종이랑 속지마다: 잘 치는 사람이 쳤을 때 상대 종이별로
            b.AppendLine("치는 딱지(행) → 맞는 딱지(열) 넘어가는 비율, 겨냥 오차 2cm"); foreach (int stuff in new[] { 0, 2 }) for (int a = 0; a < 6; a++) { b.Append($"  {Rule.Names[a]}+{stuff}: "); for (int c = 0; c < 6; c++) { int f = 0; for (int i = 0; i < 30; i++) { var r = new Rule((uint)(i * 104729 + a * 31 + c * 7 + 1), new[] { new Card(a, stuff) }, new[] { new Card(c, stuff) }) { turn = 0 }; r.Lay(1, 1); if (r.Guess(0, r.Best + new Vector2(Bell(), Bell()) * .02f, Rule.Full + .1f + Bell() * .1f).flip) f++; } b.Append($"{Rule.Names[c]} {100 * f / 30}%  "); } b.AppendLine(); }
            }
            // 솜씨마다 판 이기는 비율. 판끼리 상관없으니 여섯 줄로 나눠 한꺼번에 돌림
            var six = new ParallelOptions { MaxDegreeOfParallelism = 6 }; float B(System.Random q) => ((float)(q.NextDouble() + q.NextDouble() + q.NextDouble()) - 1.5f) / .87f;
            foreach (float me in Shot.Arg("only", "all") == "land" ? new float[0] : new[] { .3f, .6f, .9f })
            {
                int win = 0, G = 240, turns = 0, hm = 0, fm = 0, hb = 0, fb = 0; Parallel.For(0, G, six, g =>
                {
                    var q = new System.Random(g * 31 + (int)(me * 100)); var r = new Rule((uint)(g * 15485863 + 11), new[] { new Card(0), new Card(3, 1), new Card(4) }, new[] { new Card(g % 5), new Card((g + 2) % 5, 1), new Card(5) }) { turn = 1 }; var bot = new Bot(); int t = 0, a = 0, af = 0, b2 = 0, bf = 0;
                    for (; t < 200 && r.Winner < 0; t++) { if (r.ground < 0) r.Lay(1 - r.turn, r.hand[1 - r.turn][0]); int w = r.turn; if (w == 1) { bot.sure = .02f + .12f * Mathf.Clamp(3 - r.hand[1].Count, 0, 2); bot.dice = q; bot.Begin(r, 1); for (int i = 0; i < 900 && !bot.fire; i++) bot.Tick(r, 1, 1 / 60f); b2++; if (r.Play(bot.card, bot.aim, bot.hold).flip) bf++; } else { a++; if (r.Play(r.all[r.ground].paper == 5 ? r.hand[0].OrderBy(x => -r.all[x].Swing).First() : r.hand[0][q.Next(r.hand[0].Count)], r.Best + new Vector2(B(q), B(q)) * Mathf.Lerp(.055f, .010f, me), Rule.Full + .1f + B(q) * Mathf.Lerp(.25f, .05f, me)).flip) af++; } }
                    Interlocked.Add(ref turns, t); Interlocked.Add(ref hm, a); Interlocked.Add(ref fm, af); Interlocked.Add(ref hb, b2); Interlocked.Add(ref fb, bf); if (r.Winner == 0) Interlocked.Increment(ref win);
                });
                b.AppendLine($"솜씨 {me:0.00}: 내가 친 것 중 넘긴 것 {100 * fm / Mathf.Max(1, hm)}%, 덕배 {100 * fb / Mathf.Max(1, hb)}%, 이긴 판 {100 * win / G}%, 한 판에 치는 횟수 {turns / (float)G:0.0}");
            }
            // 친 딱지가 어디에 떨어지나
            {
                int lap = 0;
                int again = 0, n = 0, most = 0, flips = 0, wild = 0; var bins = new int[8]; long ms = 0, slow = 0; Parallel.For(0, 700, six, g =>
                {
                    var q = new System.Random(g + 77); var clock = new System.Diagnostics.Stopwatch(); var r = new Rule((uint)(g * 7907 + 5), new[] { new Card(g % 5), new Card(2) }, new[] { new Card((g + 2) % 5), new Card(5) }) { turn = g % 2 }; r.Lay(1 - r.turn, r.hand[1 - r.turn][0]);
                    for (int k = 0; k < 6 && r.ground >= 0; k++) { clock.Restart(); var h = r.Play(r.hand[r.turn].First(c => c != r.ground), r.Best + new Vector2(B(q), B(q)) * .10f, .2f + 1.2f * (float)q.NextDouble()); long e = clock.ElapsedMilliseconds; Interlocked.Add(ref ms, e); lock (bins) { slow = Math.Max(slow, e); if (h.flip) flips++; if (r.ground >= 0) { n++; if (h.far) again++; { var o = h.a.p.Last(); if (!h.flip && (h.stop - new Vector2(o.x, o.z)).magnitude < .10f) lap++; } if (h.far && !Rule.Room(h.stop, 1.8f)) wild++; float m = r.at.magnitude; most = Mathf.Max(most, (int)(m * 100)); bins[Mathf.Min(7, (int)(m / .05f))]++; } } }
                });
                b.AppendLine($"떨어진 자리 {n}번: 5cm마다 {string.Join(" ", bins)}, 주워다 다시 놓은 것 {again}(그중 아주 멀리 {wild}), 맞은 딱지랑 겹친 것 {lap}, 노는 자리에서 제일 먼 것 {most}cm. 한 번 치는 계산 평균 {ms / (float)(n + flips):0.0}ms, 제일 오래 {slow}ms");
            }
            // 같은 씨앗이면 같은 결과인지
            bool same = true; for (int i = 0; i < 30; i++) { Rule M() { var r = new Rule((uint)(i + 5), new[] { new Card(1) }, new[] { new Card(3) }) { turn = 0 }; r.Lay(1, 1); return r; } var p = M().Play(0, new Vector2(.05f, .02f), .9f); var q = M().Play(0, new Vector2(.05f, .02f), .9f); if (p.flip != q.flip || p.a.p.Count != q.a.p.Count || p.a.p.Last() != q.a.p.Last()) same = false; }
            b.AppendLine("같은 씨앗 같은 결과: " + same + ", 걸린 시간 " + (DateTime.Now - w0).TotalSeconds.ToString("0.0") + "초"); Debug.Log("[Build] 딱지 숫자\n" + b); System.IO.File.WriteAllText(Shot.Arg("out", "Logs/ddaklab.txt"), b.ToString()); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
