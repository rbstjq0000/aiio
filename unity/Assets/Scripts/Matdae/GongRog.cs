using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 덕배네 공책 RPG, 한 판짜리(2027-01-01 사용자: "덕배는 공책rpg 주인으로 돈내고 로그라이크형태로 스테이지깰때마다 상품주거나 돈주거나"). 동네에서만
// 직업 하나 고르고, 장마다 잡몹 하나랑 대장. 하트는 안 차고 이어짐. 깰 때마다 덤 셋 중에 하나 고르고, 여기까지 딴 돈을 챙겨서 나올지 더 갈지 고름. 지면 꽝
// 장비는 장에 맞춰 덕배가 그려 줌(Chae). 그래서 키우는 판이랑 난이도가 같음
public partial class Gongchaek
{
    public static int rogBu; /* 시험: 몇째 장부터 */ public static bool rog; public static int rogDon, rogJang; public static readonly int[] RogSang = { 400, 800, 1400, 2200, 3400, 5000, 8000 }; int rogHp; readonly int[] deom = new int[5];
    static readonly (string art, string n, string d)[] Deom = { ("heart", "하트 둘", "하트 칸이 둘 늠"), ("sword", "힘 하나", "때릴 때마다 하나 더"), ("star", "연필 고치기", "제일 낮은 면이 셋 오름"), ("potion", "부활 물약", "죽으면 한 번 살아남"), ("bolt", "잉크 둘", "잉크 차고 시작") };
    void Chae(int d)
    {
        var g = G; int job = g.job; g.day = d; g.met = true; g.level = 2 + d * 2; g.gold = 20 * GongGi.Sc(d); for (int i = 0; i < 3; i++) g.st[i] = (g.level - 1 + 2 - i) / 3; g.ver = 2; g.wear = new[] { 0, 1, 2, 3, 3, 4, 5 }[d]; g.ownW = (1 << (g.wear + 1)) - 1; g.hat = new[] { 0, 0, 1, 2, 3, 4, 4 }[d]; g.ownH = (1 << (g.hat + 1)) - 1;
        g.face = (int[])new[] { new[] { 0, 2, 1, 3, 1, 2 }, new[] { 0, 2, 1, 4, 2, 3 }, new[] { 0, 2, 4, 21, 2, 3 }, new[] { 0, 3, 5, 20, 3, 4 }, new[] { 1, 4, 6, 3, 23, 5 }, new[] { 2, 5, 7, 4, 20, 6 }, new[] { 3, 6, 8, 5, 24, 7 } }[d].Clone(); g.job = job; g.own = 1; g.wp = 0; int c = System.Array.IndexOf(GongGi.JobSeq, job), r = d < 2 ? 0 : d < 4 ? 1 : 2; if (c >= 0) { g.wp = GongGi.Pan[d is 2 or 4 ? r - 1 : r, c]; g.own |= 1 << g.wp; } g.up = d > 4 ? 1 : 0; g.armor = deom[0] * 2; g.st[0] += deom[1]; g.st[2] += deom[4] * 2;
        for (int k = 0; k < deom[2]; k++) { int lo = -1; for (int i = 0; i < 6; i++) if (g.face[i] < 10 && (lo < 0 || g.face[i] < g.face[lo])) lo = i; if (lo >= 0) g.face[lo] = Mathf.Min(9, g.face[lo] + 3); }
    }
    IEnumerator Rogue()
    {
        rogDon = rogJang = rogHp = 0; System.Array.Clear(deom, 0, 5); if (!G.drawn) { Malhae(1, "표지", true); yield return new WaitForSeconds(1.2f); yield return DrawMe(); G.drawn = true; GongGi.Save(); } GongGi.Guest(true, true); lost = 0; pity = false; stay = 1; Mine_(); Malhae(1, "로그시작", true); yield return new WaitForSeconds(1.0f); yield return Job(); int chaeng = 0;
        for (int d = rogBu; d < GongGi.Days; d++)
        {
            Chae(d); if (rogHp > 0 && d > 0) rogHp = Mathf.Min(Cap, rogHp + 3); hud.Tag($"{d + 1}장", chaeng > 0 ? $"지금 {chaeng}원" : ""); where = "로그"; yield return Fight(J.ground, J.back, J.hunt[Random.Range(0, J.hunt.Length)]); if (won_) { rogHp = hp; yield return Fight(J.ground, J.back, J.floors ?? new[] { J.boss }); } if (!won_) { Malhae(1, chaeng > 0 ? "로그꽝" : "로그짐", true); hud.Big("꽝", 1.4f, Pale); Snd("aww", .5f); rogDon = 0; yield return new WaitForSeconds(1.8f); break; }
            rogHp = hp; rogJang = d + 1; chaeng = RogSang[d]; Snd("win", .6f); yield return new WaitForSeconds(.3f); if (d == GongGi.Days - 1) { rogDon = chaeng; hud.Big("다 깼다!", 2, Gold); Malhae(1, "로그끝", true); yield return new WaitForSeconds(2); break; }
            // 챙길까 더 갈까
            phase = "고르기"; yield return Flip(() => { Word($"{d + 1}장 깸", new Vector2(0, .108f), .17f, Red); var h = Me(new Vector2(0, -.060f), .080f); h.Up(.8f); Clear_(); var a = new Vector2(-.100f, .012f); var b = new Vector2(.100f, .012f); Box_(a, .104f, .086f); Box_(b, .104f, .086f, Red, .0014f); Place("coin", $"{chaeng}원", a + new Vector2(0, .010f), .046f, "챙겨서 나오기", "여기서 끝").r = .048f; Place("lock", $"{RogSang[d + 1]}원", b + new Vector2(0, .010f), .046f, "더 가기", $"하트 {rogHp}개로. 지면 꽝").r = .048f; }); Malhae(1, "로그더", false); yield return Choose("고르기"); bool deo = picked == 1 || rogBu > 0; Clear_(); if (!deo) { rogDon = chaeng; Snd("coin", .8f); Malhae(1, "로그챙김", true); yield return new WaitForSeconds(1.4f); break; }
            var l = new List<int> { 0, 1, 2, 3, 4 }; while (l.Count > 3) l.RemoveAt(Random.Range(0, l.Count)); yield return Flip(() => { Word("하나 가져가", new Vector2(0, .105f), .17f, Red); Clear_(); for (int i = 0; i < 3; i++) { var p = new Vector2(-.105f + i * .105f, .006f); Box_(p, .092f, .120f); var q = Deom[l[i]]; var s = Place(q.art, null, p + new Vector2(0, .010f), .054f, q.n, q.d); s.p = p; s.r = .045f; Word(q.n, p + new Vector2(0, .048f), .12f, Red); Word(q.d, p + new Vector2(0, -.040f), .062f, Lead); } }); yield return Choose("고르기"); int g = l[picked]; Clear_(); deom[g]++; if (g == 3) G.item[0]++; if (g == 0) rogHp += 2; Snd("yay", .5f, 1.2f);
        }
        hud.Tag(); score[0] = rogDon > 0 ? 1 : 0; score[1] = rogDon > 0 ? 0 : 1; yield return Bye(); GongGi.Guest(false);
    }
}
