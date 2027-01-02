using System;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using UnityEditor;
using UnityEngine;

// 놀이 숫자만 재 보기. 화면 없이 규칙을 몇백 번 돌림: ./shot.sh lab -   결과는 Logs/matdaelab.txt
public static class MatdaeLab
{
    static float B(System.Random q) => ((float)(q.NextDouble() + q.NextDouble() + q.NextDouble()) - 1.5f) / .87f; static float U(System.Random q, float a, float b) => a + (b - a) * (float)q.NextDouble();
    public static void Run()
    {
        try
        {
            var b = new StringBuilder(); var t0 = DateTime.Now; string only = Shot.Arg("only", "all"); var six = new ParallelOptions { MaxDegreeOfParallelism = 6 }; object key = new object();
            // 팽이는 유니티 없이 ./paeng/lab.sh 로 봄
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
            bool Do(string n) => only == "all" || only == "new" || only == n; if (Do("alkka")) Alkka(b); if (Do("mini")) Mini(b);
            b.AppendLine("걸린 시간 " + (DateTime.Now - t0).TotalSeconds.ToString("0.0") + "초"); System.IO.Directory.CreateDirectory("Logs"); System.IO.File.WriteAllText("Logs/matdaelab.txt", b.ToString()); Debug.Log("[Build] 숫자 다 잼"); EditorApplication.Exit(0);
        }
        catch (Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    static void Alkka(StringBuilder b)
    {
        object key = new object(); var six = new ParallelOptions { MaxDegreeOfParallelism = 6 }; foreach (float me in new[] { 4f, 2.2f, 1f }) foreach (float deok in new[] { 4.6f, 3.4f, 2.4f, 1.6f })
        {
            int G = 48, win = 0, tie = 0, shots = 0, mine = 0, got = 0, own = 0, his = 0, hisGot = 0, multi = 0; float sec = 0; Parallel.For(0, G, six, g =>
            {
                var q = new System.Random(g * 91 + 7); var r = new AlkkaRule(); r.Lay(q.Next(3), q.Next(3)); r.turn = g % 2; int a = 0, ag = 0, ao = 0, h = 0, hg = 0, mu = 0; float sc = 0;
                while (!r.Over && r.shots < 80) { int w = r.turn; var all = r.Ideas(w); var best = all.Select(s => { s.score = r.Score(s, w); return s; }).OrderByDescending(s => s.score).Skip(AlkkaRule.Dull(w == 0 ? me : deok, (float)q.NextDouble(), all.Count)).First(); var m = w == 1 ? AlkkaRule.Miss(best, B(q) * deok, B(q) * .12f) : AlkkaRule.Miss(best, B(q) * me, B(q) * .12f); r.Shoot(m.id, m.dir, m.power); r.Run(); sc += r.t; if (w == 0) { a++; ag += r.Fell(1); ao += r.Fell(0); if (r.Fell(1) > 1) mu++; } else { h++; hg += r.Fell(0); } r.turn = 1 - w; }
                lock (key) { mine += a; got += ag; own += ao; his += h; hisGot += hg; shots += r.shots; sec += sc; multi += mu; if (r.Winner == 0) win++; if (r.Winner < 0) tie++; }
            }); b.AppendLine($"알까기 내가 {me:0.0}도, 덕배가 {deok:0.0}도 빗나감: 이긴 판 {100 * win / G}% 비김 {100 * tie / G}%, 한 판에 {shots / (float)G:0.0}번, 한 번에 떨군 알 나 {got / (float)mine:0.00} 덕배 {hisGot / (float)his:0.00}, 제 알 떨군 것 {own / (float)mine:0.00}, 둘 넘게 {100 * multi / mine}%, 구르는 시간 {sec / shots:0.00}초");
        }
        var x = new AlkkaRule(); x.Lay(0, 1); var y = x.Copy(); foreach (var z in new[] { x, y }) { z.Shoot(2, new Vector2(1, .03f), .9f); z.Run(); } b.AppendLine("  같은 걸 넣으면 같은 결과: " + x.all.Zip(y.all, (p, o) => p.p == o.p && p.off == o.off).All(v => v));
    }
    static MiniRule Race(uint seed, Mini4 a, Mini4 c, System.Random q, float e0, float miss0, float e1, float miss1, float late0, float late1)
    {
        var r = new MiniRule(seed, a, c, (int)(seed % 2), 1 - (int)(seed % 2)); r.Drop(0, late0); r.Drop(1, late1); var plan = new float[2]; var lap = new[] { -1, -1 }; for (int i = 0; i < 240 * 60 && !r.Over; i++) { for (int w = 0; w < 2; w++) { var k = r.car[w]; if (k.lap != lap[w]) { lap[w] = k.lap; plan[w] = q.NextDouble() < (w == 0 ? miss0 : miss1) ? -9 : B(q) * (w == 0 ? e0 : e1); } if (plan[w] > -8 && k.press < 0 && !k.passed && r.ToGo(w) <= plan[w]) r.Press(w); } r.Tick(); } return r;
    }
    static void Mini(StringBuilder b)
    {
        var q = new System.Random(5); Mini4 Any() => new Mini4(q.Next(3), q.Next(3), q.Next(3)); foreach (float me in new[] { 0f, .3f, .6f, .9f })
        {
            int G = 600, win = 0, off0 = 0, off1 = 0, none = 0; float sec = 0, gap = 0; int close = 0, n = 0; for (int g = 0; g < G; g++) { var r = Race((uint)(g * 7919 + 3), Any(), Any(), q, Mathf.Lerp(.16f, .035f, me), Mathf.Lerp(.5f, .02f, me), .085f, .14f, Mathf.Lerp(.35f, .06f, me), .12f); if (me == 0) { } if (r.Winner == 0) win++; if (r.Winner < 0) none++; if (r.car[0].off) off0++; if (r.car[1].off) off1++; sec += r.t; if (!r.car[0].off && !r.car[1].off) { float d = Mathf.Abs(r.Far(0) - r.Far(1)); gap += d; n++; if (d < .5f) close++; } } b.AppendLine($"미니카 솜씨 {me:0.0}: 이긴 판 {100 * win / G}%, 날아간 것 나 {100 * off0 / G}% 덕배 {100 * off1 / G}%, 둘 다 {100 * none / G}%, 한 판 {sec / G:0.0}초, 결승 차이 {gap / Mathf.Max(1, n):0.00}m, 반 미터 안쪽 {100 * close / Mathf.Max(1, n)}%");
        }
        foreach (bool hold in new[] { true, false }) for (int part = 0; part < 3; part++) { var s = new string[3]; for (int i = 0; i < 3; i++) { int w = 0, o = 0; for (int g = 0; g < 400; g++) { var a = Any(); if (part == 0) a.body = i; else if (part == 1) a.motor = i; else a.wheel = i; var r = Race((uint)(g * 31 + 9), a, Any(), q, .05f, hold ? .05f : 1, .085f, .14f, .1f, .12f); if (r.Winner == 0) w++; if (r.car[0].off) o++; } s[i] = $"{new[] { Mini4.Bodies, Mini4.Motors, Mini4.Wheels }[part][i]} {w / 4}%(날아감 {o / 4}%)"; } b.AppendLine((hold ? "  잘 눌러 줄 때 " : "  안 눌러 줄 때 ") + string.Join("  ", s)); }
        var x = Race(77, new Mini4(0, 1, 2), new Mini4(1, 0, 1), new System.Random(2), .05f, 0, .08f, .1f, .1f, .1f); var y = Race(77, new Mini4(0, 1, 2), new Mini4(1, 0, 1), new System.Random(2), .05f, 0, .08f, .1f, .1f, .1f); b.AppendLine("  같은 씨앗 같은 결과: " + (x.t == y.t && x.car[0].p == y.car[0].p && x.car[1].p == y.car[1].p) + ", 한 바퀴 " + string.Join(" ", Enumerable.Range(0, 3).Select(k => MiniTrack.Lap(k).ToString("0.00"))) + "m");
    }
}
