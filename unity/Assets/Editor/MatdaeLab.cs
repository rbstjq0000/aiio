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
            if (only == "all" || only == "kkeun")
            {
                b.AppendLine("끈끈이 손 떨어지는 거리: " + KkeunRule.Table()); var kn = new[] { "동전", "사탕", "쪽지", "반지", "주사위" };
                for (int k = 0; k < 5; k++) foreach (float off in new[] { 0f, .012f, .024f }) { string s = ""; foreach (float sp in new[] { .2f, .5f, .9f, 1.4f }) { int ok = 0, hit = 0; float mx = 0, hold = 0; foreach (float x in new[] { -.07f, -.03f, .01f, .05f, .08f }) { var r = new KkeunRule(); r.items.Add(new KkeunRule.Item { kind = k, p = new Vector3(x, 0, off) }); var g = KkeunRule.Base; r.Hang(g + new Vector3(-.05f, .03f, 0)); r.Launch(KkeunRule.Speed(KkeunRule.Need(x - g.x), 0)); g.x += .03f; g.y = .10f; for (int i = 0; i < 960 * 4; i++) { if (i > 480) { g.x = Mathf.Max(-.40f, g.x - sp * KkeunRule.Dt); g.y = Mathf.Lerp(.10f, .27f, Mathf.InverseLerp(-.10f, -.36f, g.x)); } r.Step(g); if (r.held != null) { mx = Mathf.Max(mx, r.Load); hold = r.Hold; } if (r.held != null && r.held.p.x < -.175f) { ok++; break; } } if (r.held != null || r.drops > 0) hit++; } s += $" {sp:0.0}: 붙음 {hit} 가져옴 {ok} (힘 {mx:0.000}/{hold:0.000})"; } b.AppendLine($"  {kn[k]} 옆으로 {off * 1000:0}mm |{s}"); }
            }
            // 공책 RPG: 솜씨별로 마왕까지 가는 비율, 어디서 죽나
            if (only == "all" || only == "rpg") foreach (float sk in new[] { .1f, .4f, .7f, 1f })
            {
                int G = 120, win = 0, turns = 0; var die = new int[5]; Parallel.For(0, G, six, g => { var q = new System.Random(g * 7 + 1); var u = new RpgRule(g * 31 + 5); int n = 0, tt = 0; for (; n < 5; n++) { u.Room(n); for (int k = 0; k < 60 && !u.Clear && !u.Dead; k++) { tt++; var (d, p) = u.Best(sk); float a = B(q) * Mathf.Lerp(20, 3, sk) * Mathf.Deg2Rad; u.Mine(new Vector2(d.x * Mathf.Cos(a) - d.y * Mathf.Sin(a), d.x * Mathf.Sin(a) + d.y * Mathf.Cos(a)), Mathf.Clamp(p + B(q) * Mathf.Lerp(.3f, .05f, sk), .1f, 1)); if (u.Clear || u.Dead) break; foreach (var m in u.mons.ToArray()) { if (m.dead) continue; if (u.Calls(m) && u.Call(m) != null) continue; for (int i = u.Moves(m); i > 0 && !u.Dead; i--) u.His(m); } } if (!u.Clear) break; switch (q.Next(4)) { case 0: u.cut++; break; case 1: u.cap++; u.hp = Mathf.Min(u.cap, u.hp + 2); break; case 2: u.shield++; break; default: u.len += .045f; break; } } lock (key) { turns += tt; if (n == 5) win++; else die[n]++; } }); b.AppendLine($"공책 RPG 솜씨 {sk:0.0}: 마왕 잡음 {100 * win / G}%, 한 판에 {turns / (float)G:0}번 튕김, 죽은 장 {string.Join(" ", die)}");
            }
            // 팽이: 부품마다 이기는 비율, 걸린 시간, 어떻게 끝나나
            if (only == "all" || only == "paeng")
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
            foreach (float me in only != "all" && only != "hak" ? new float[0] : new[] { .3f, .6f, .9f }) foreach (int way in new[] { 0, 1 })
            {
                int G = 400, win = 0, tie = 0, blows = 0, mine = 0, got = 0, off = 0, none = 0, most = 0; for (int g = 0; g < G; g++)
                {
                    var q = new System.Random(g * 17 + 3); var r = new HakRule((uint)(g * 7907 + 5)); r.Stack(Enumerable.Range(0, 16).OrderBy(_ => q.Next()).Take(12).ToList().OrderBy(p => HakRule.Foil(p) ? 0 : 1)); r.turn = g % 2;
                    while (!r.Over && r.blows < 40) { int w = r.turn, y = w == 1 ? (q.NextDouble() < .75 ? 0 : 1) : way; float e = w == 1 ? .020f : Mathf.Lerp(.035f, .006f, me); var aim = w == 1 ? r.Best(y) + new Vector2(U(q, -1, 1), U(q, -1, 1)) * e : r.Best(y) + new Vector2(B(q), B(q)) * e; float h = w == 1 ? Rule.Full + U(q, -.22f, .30f) : Rule.Hold(Mathf.Clamp(1 - Mathf.Abs(B(q)) * Mathf.Lerp(.60f, .08f, me), .1f, 1)); var x = r.Play(y, aim, h); if (w == 0) { mine++; got += x.won; off += x.off; if (x.won == 0) none++; most = Mathf.Max(most, x.won); } }
                    blows += r.blows; if (r.Winner == 0) win++; if (r.got[0] == r.got[1]) tie++;
                } b.AppendLine($"학종이 솜씨 {me:0.0} {(way == 0 ? "손뼉" : "책상")}: 이긴 판 {100 * win / G}% 똑같음 {100 * tie / G}%, 한 판에 {blows / (float)G:0.0}번, 한 번에 {got / (float)mine:0.00}장(최고 {most}), 못 넘긴 것 {100 * none / mine}%, 책상 밖 {off / (float)mine:0.00}장");
            }
            bool Do(string n) => only == "all" || only == "new" || only == n; if (Do("alkka")) Alkka(b); if (Do("mini")) Mini(b); if (Do("jiu")) Jiu(b); if (only == "jiumap") JiuMap(b);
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
    // 얼마나 어긋나면 못 올라타는지
    static void JiuMap(StringBuilder b)
    {
        var sc = UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene(); var r = new JiuRule(sc, 5, false); try
        {
            for (int way = 0; way < 2; way++) { foreach (float a in new[] { 0f, 2, 4, 7, 11, 16 }) { b.Append($"{(way == 0 ? "튕기기" : "밀기")} {a}도: "); for (int i = -4; i <= 6; i++) { float e = i * .01f * (way == 1 ? 3 : 1); int win = 0, top = 0, lose = 0, G = 24; for (int g = 0; g < G; g++) { r.Lay(g % 6, (g % 6 + 1 + g / 6 % 5) % 6); var d3 = r.put[1].p - r.put[0].p; var d = new Vector2(d3.x, d3.z); var p = r.Play(0, Quaternion.Euler(0, 0, g % 2 == 0 ? a : -a) * d, d.magnitude + e, way, r.Next()); int n = p.Winner(0); if (n == 0) win++; if (p.top == 0) top++; if (n == 1) lose++; } b.Append($"{e * 100:0}cm {100 * win / G}({100 * top / G})/{100 * lose / G}  "); } b.AppendLine(); } }
        }
        finally { r.Dispose(); UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(sc); }
    }
    static void Jiu(StringBuilder b)
    {
        var sc = UnityEditor.SceneManagement.EditorSceneManager.NewPreviewScene(); var r = new JiuRule(sc, 5, false); var q = new System.Random(3); try
        {
            foreach (float me in new[] { 8f, 4f, 1.5f }) foreach (float deok in new[] { 9f, 6f, 3f })
            {
                int G = 40, win = 0, shots = 0, top = 0, off = 0, self = 0, stuck = 0, hop = 0, hit = 0, his = 0, hisHit = 0; for (int g = 0; g < G; g++)
                {
                    int a = q.Next(6), c = (a + 1 + q.Next(5)) % 6; r.Lay(a, c); int w = g % 2, n = -1, k = 0; for (; k < 30 && n < 0; k++) { JiuRule.Shot s = default; if (w == 1) { s.score = -9; for (int i = 0; i < 12; i++) { var x = r.Idea(1, i); if (x.score > s.score) s = x; if (s.score >= 1) break; } } else { var d3 = r.put[1].p - r.put[0].p; s = new JiuRule.Shot { way = 0, dir = new Vector2(d3.x, d3.z).normalized, dist = new Vector2(d3.x, d3.z).magnitude + .008f }; } float e = w == 1 ? deok : me; var p = r.Play(w, Quaternion.Euler(0, 0, B(q) * e) * s.dir, s.dist + B(q) * e * .005f, s.way, r.Next()); n = p.Winner(w); if (w == 0) { hop++; if (n == 0) hit++; } else { his++; if (n == 1) hisHit++; } if (n >= 0) { if (p.top >= 0) top++; else if (n == w) off++; else self++; } w = 1 - w; }
                    shots += k; if (n == 0) win++; if (n < 0) stuck++;
                } float z = win / (float)G; b.AppendLine($"지우개 내가 {me:0.0}도, 덕배가 {deok:0.0}도 빗나감: 이긴 판 {100 * win / G}%, 세 개 먼저 따기로 치면 {100 * z * z * z * (1 + 3 * (1 - z) + 6 * (1 - z) * (1 - z)):0}%, 한 번 겨루는 데 {shots / (float)G:0.0}번, 한 번에 끝낸 것 나 {100 * hit / Mathf.Max(1, hop)}% 덕배 {100 * hisHit / Mathf.Max(1, his)}%, 올라탐 {top} 밀어냄 {off} 제가 떨어짐 {self} 안 끝남 {stuck}");
            }
            for (int way = 0; way < 2; way++) { var s = new string[6]; for (int k = 0; k < 6; k++) { int o = 0, f = 0, m = 0, c = 0; for (int g = 0; g < 30; g++) { r.Lay(k, (k + 1 + g % 5) % 6); var d3 = r.put[1].p - r.put[0].p; var d = new Vector2(d3.x, d3.z); var p = r.Play(0, d, d.magnitude + (way == 1 ? .20f : 0), way, r.Next()); if (p.top == 0) o++; if (p.lean >= 0) c++; if (p.off[1]) f++; if (p.off[0]) m++; } s[k] = $"{JiuRule.Names[k]} {100 * o / 30}/걸침{100 * c / 30}/{100 * f / 30}/{100 * m / 30}"; } b.AppendLine((way == 0 ? "  눌러 튕기기" : "  밀어 치기") + " 올라탐/밀어냄/제가 떨어짐 %: " + string.Join("  ", s)); }
            r.Lay(0, 3); var u = r.Try(0, new Vector2(1, .1f), .2f, 0, 9); var v = r.Try(0, new Vector2(1, .1f), .2f, 0, 9); b.AppendLine($"  같은 씨앗 같은 결과: {u.p[0].Count == v.p[0].Count && u.p[0].Last() == v.p[0].Last() && u.q[1].Last() == v.q[1].Last()}, 무릎으로 치기 {string.Join(" ", Enumerable.Range(0, 8).Select(i => { r.Lay(i % 6, (i + 2) % 6); var p = r.Play(0, Vector2.right, .1f, 2, (uint)(i + 5)); return p.off[1] ? "떨어짐" : (r.put[1].p.x * 100).ToString("0"); }))}");
        }
        finally { r.Dispose(); UnityEditor.SceneManagement.EditorSceneManager.ClosePreviewScene(sc); }
    }
}
