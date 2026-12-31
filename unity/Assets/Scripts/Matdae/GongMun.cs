using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

// 공책 RPG에서 키우는 쪽. 지도, 내 캐릭터 쪽, 사냥터 고르기, 상점 셋(무기, 방어구, 잡화), 직업, 전직, 레벨. 값이랑 물건은 GongGi, 캐쉬샵이랑 광산은 GongGil
public partial class Gongchaek
{
    // 사냥터에 나오는 놈. 몇 장부터, 권장 레벨, 나오는 재료
    static readonly (string name, int day, int lv, int jae)[] Mobs = { ("지우개똥", 0, 1, 0), ("박쥐", 1, 3, 1), ("뼈다귀", 2, 5, 2), ("실내화 귀신", 3, 7, 3), ("빨간 박쥐", 4, 9, 4), ("까만 뼈다귀", 5, 11, 5), ("불 지우개똥", 6, 13, 5) }; int BossLv(int day) => 2 + day * 2 + Tan; int Tan => G.loop * 14; bool Ireum(int day) => day > Dn && G.loop == 0;
    int stay; int Dn => Mathf.Clamp(G.day - stay, 0, 6);      // 오늘 건 다 하고 사냥만 더 할 때는 아직 어제 장
    static string Uk(int n) => GongGi.Uk(n); int Dd => G.loop > 0 ? 6 : Dn; int Don(int n) => Mathf.RoundToInt(n * GongGi.Sc(Dd) * Woni); float Woni => (GongGi.M.don ? 1.5f : 1) * (G.job == 3 ? 1.5f : 1);
    void Box_(Vector2 p, float w, float h, Color32? c = null, float wide = .0010f) { Vector2 C(int k) => p + new Vector2(k is 1 or 2 ? w / 2 : -w / 2, k is 2 or 3 ? h / 2 : -h / 2) + Random.insideUnitCircle * .0007f; for (int i = 0; i < 4; i++) page_.Line(C(i), C((i + 1) % 4), wide, c ?? Lead, .8f, true); }
    void Leave(Vector2 p) => Place(null, "나가기", p, .045f, "나가기", "").t.fontSize = .12f;
    Nak Flat(string art, Vector2 mid, float size, Color? hue = null) { var d = Draw_(art, mid + new Vector2(0, -size * .5f), size); d.mix = d.mixTo = 1; d.still = true; return Hue_(d, hue); }

    // ── 지도 ──
    IEnumerator Map()
    {
        phase = "지도"; where = "지도"; yield return Flip(() =>
        {
            Word(J.name, new Vector2(-.045f, .107f), .14f, Red); var way = new[] { new Vector2(-.14f, .004f), new Vector2(-.078f, .000f), new Vector2(-.016f, .004f), new Vector2(.022f, .001f) }; for (int i = 0; i < 3; i++) for (int k = 0; k < 6; k++) { var a = Vector2.Lerp(way[i], way[i + 1], k / 6f); page_.Line(a, Vector2.Lerp(way[i], way[i + 1], (k + .5f) / 6f), .0014f, Lead, .7f, true); }
            for (int i = 0; i < 3; i++) { page_.Line(way[i], way[i] + new Vector2(0, .008f), .0012f, Lead, .6f, true); page_.Line(way[i], way[i] - new Vector2(0, .010f), .0012f, Lead, .6f, true); } bool tired = visits <= 0; string no = "오늘은 그만"; Clear_();
            Place("tree", "사냥터", new Vector2(-.14f, .058f), .058f, "사냥터", "경험치, 돈, 재료"); Place("cave", "광산", new Vector2(-.078f, .058f), .056f, "광산", tired ? no : $"돈 캐기. {visits}번 남음", tired); if (G.day > 0) Place("lock", "미로", new Vector2(-.016f, .058f), .048f, "미로", tired ? no : $"지우개 피해서 나가기. {visits}번 남음", tired);
            Place("house", "무기점", new Vector2(-.147f, -.046f), .044f, "무기점", "내 돈 " + Uk(G.gold)); Place("shield", "방어구점", new Vector2(-.102f, -.046f), .040f, "방어구점", "갑옷이랑 모자"); Place("potion", "잡화점", new Vector2(-.057f, -.046f), .040f, "잡화점", "물약, 잉크, 연필 깎기"); if (G.day > 0) Place("cash", "캐쉬샵", new Vector2(-.012f, -.046f), .046f, "캐쉬샵", $"캐쉬 {G.cash}"); if (G.job > 0 && G.up == 0 && G.day > 2) Place("star", "전직", new Vector2(.036f, -.074f), .036f, "전직", G.level < GongGi.UpLv ? $"레벨 {GongGi.UpLv}부터" : "이기면 " + GongGi.UpN[G.job], G.level < GongGi.UpLv);
            string shut = G.day == 0 && G.job == 0 ? "사냥부터 하기" : G.day == 5 && !(Did(0) && Did(1) && (Did(2) || !Julge)) ? "열쇠가 모자람" : G.day == 3 && G.own == 1 ? "무기가 있어야 됨" : ""; Place(Make((J.floors ?? new[] { J.boss }).Last()).art, J.boss, new Vector2(G.day == 4 ? .040f : .050f, .010f), G.day == 4 ? .062f : .080f, J.boss, shut != "" ? shut : $"권장 레벨 {BossLv(G.day)}", shut != "");
            Word("할 일", new Vector2(.132f, .090f), .12f, Lead); for (int i = 0; i < J.todo.Length; i++) { float v = .066f - i * .019f; Vector2 o = new Vector2(.099f, v); Box_(o, .0084f, .0084f, null, .0009f); if (Did(i)) { page_.Line(o + new Vector2(-.004f, .001f), o + new Vector2(-.001f, -.004f), .0018f, Red); page_.Line(o + new Vector2(-.001f, -.004f), o + new Vector2(.007f, .008f), .0018f, Red); } Word(J.todo[i].text, new Vector2(.107f, v), .068f, Lead, true); }
            // 내 캐릭터. 누르면 그 쪽이 펼쳐짐
            Box_(new Vector2(.131f, -.050f), .072f, .078f, Red, .0014f); var m = Me(new Vector2(.111f, -.058f), .036f, false); m.still = true; m.mix = m.mixTo = 1; Word($"레벨 {G.level}", new Vector2(.128f, -.020f), .092f, Red, true); Word(GongGi.Job, new Vector2(.128f, -.033f), .078f, Lead, true); Word($"힘 {Atk}", new Vector2(.128f, -.0445f), .070f, Lead, true); Word("하트 " + Cap, new Vector2(.128f, -.055f), .070f, Lead, true); Bar_(new Vector2(.099f, -.066f), .064f); Word(Uk(G.gold), new Vector2(.099f, -.080f), .080f, Lead, true); spots.Add(new Spot { p = new Vector2(.131f, -.050f), r = .030f, a = "내 캐릭터", b = "장비, 기술, 재료" });
            Word("연필  " + string.Join(" ", G.face.Select(GongGi.Face)), new Vector2(-.165f, -.108f), .080f, Lead, true);
            hero = Me(new Vector2(-.045f, -.004f), .040f); hero.Up(.72f).Now();
        }); if (G.day == 1 && G.quest == 0 && !toldCash) { toldCash = true; Malhae(1, "캐쉬샵생김", true); } hero.walk = 0; yield return Choose("가기"); pickedName = spots[picked].a; var goes = pickedName; if (goes != "내 캐릭터") { var to = spots[picked].p + new Vector2(0, -spots[picked].r); Snd("step", .3f, 1.5f); yield return Dash(hero, hero.p, Vector2.Lerp(hero.p, to, .85f), .42f, .012f); } Clear_(); where = goes == J.boss ? "대장" : goes;
    }
    string pickedName = ""; bool toldCash; static bool Julge => Enumerable.Range(0, Purse.Kinds).Any(k => Purse.Have(k) > 0 && GongGi.Worth(k) > 0);      // 덕배한테 낼 게 하나라도 있나. 없으면 과자 열쇠 없이도 문지기 형이 열림
    // 경험치. 칸을 색연필로 채움
    void Bar_(Vector2 p, float w) { const int N = 10; float c = w / N; int on = Mathf.RoundToInt(N * Mathf.Clamp01(G.exp / (float)Need)); for (int i = 0; i < N; i++) { var o = p + new Vector2((i + .5f) * c, 0); if (i < on) for (int k = 0; k < 3; k++) page_.Line(o + new Vector2(-c * .34f, -.0018f + k * .0018f), o + new Vector2(c * .34f, -.0018f + k * .0018f), .0020f, new Color32(240, 130, 40, 255), .9f); Box_(o, c, .0072f, null, .0008f); } }

    // ── 내 캐릭터 쪽 ── 장비 칸을 누르면 갖고 있는 다음 것으로 바뀜
    IEnumerator Na_()
    {
        phase = "캐릭터"; where = "캐릭터"; Nak me_ = null; var st = new TextMeshPro[3]; TextMeshPro how = null; float[] X = { -.012f, .058f, .128f }; string[] kind = { "무기", "갑옷", "모자" };
        string Name(int i) => i == 0 ? GongGi.Now.name : i == 1 ? GongGi.W.name : GongGi.M.name; string Says(int i) => i == 0 ? $"힘 {GongGi.Him(GongGi.Now)}. {GongGi.Now.does}" : i == 1 ? GongGi.W.does : GongGi.M.does; string Art(int i) => i == 0 ? GongGi.Now.art : i == 1 ? GongGi.W.art : GongGi.M.art;
        void Slot(int i) { var s = spots[i]; if (s.d != null) Rub_(s.d); s.d = Art(i) == "" ? null : Flat(Art(i), s.p, .040f); s.a = Name(i); s.b = Says(i); Text(s.t, Name(i)); } void Stat() { Text(st[0], "힘 " + Atk); Text(st[1], "하트 " + Cap); Text(st[2], "잉크 " + InkFrom); }
        yield return Flip(() =>
        {
            Clear_(); Word($"레벨 {G.level}", new Vector2(-.112f, .102f), .20f, Red); Word(GongGi.Job, new Vector2(-.112f, .080f), .13f, Lead); me_ = Me(new Vector2(-.120f, -.044f), .080f); me_.Up(.7f); Bar_(new Vector2(-.160f, -.056f), .096f); Word($"경험치 {G.exp}/{Need}", new Vector2(-.112f, -.068f), .075f, Lead); Word($"{Uk(G.gold)}   캐쉬 {G.cash}", new Vector2(-.112f, -.082f), .085f, Lead);
            for (int i = 0; i < 3; i++) { var p = new Vector2(X[i], .072f); Box_(p, .050f, .050f); Word(kind[i], p + new Vector2(0, .033f), .075f, Red); spots.Add(new Spot { p = p, r = .026f, t = Word("", p + new Vector2(0, -.033f), .068f, Lead) }); Slot(i); st[i] = Word("", new Vector2(X[i], .020f), .115f, Lead); } Stat();
            for (int i = 0; i < 2; i++) { bool has = i == 0 || GongGi.Has2; string g = i == 0 ? GongGi.Gi1[G.job] : GongGi.Gi2[G.job]; if (g == "") continue; var p = new Vector2(-.040f, -.006f - i * .015f); Word(i == 0 ? "E" : "오른쪽 단추", p, .080f, Red, true); Word(has ? g : g + $"  레벨 {GongGi.GiLv}부터", p + new Vector2(.050f, 0), .100f, has ? Lead : new Color(.5f, .5f, .55f), true); spots.Add(new Spot { p = p + new Vector2(.050f, 0), r = .010f, a = g, b = i == 0 ? GongGi.Gi1Does[G.job] + $". 잉크 {InkMax}" : GongGi.Gi2Does[G.job] + $". 잉크 {GongGi.Gi2Ink}" }); }
            for (int i = 0; i < 6; i++) { var p = new Vector2(-.030f + i * .034f, -.047f); var d = Flat(GongGi.JaeArt[i], p, .020f, GongGi.JaeHue(i)); if (G.jae[i] == 0) d.fade = d.fadeTo = .3f; Word(G.jae[i].ToString(), p + new Vector2(.012f, -.008f), .070f, Lead); spots.Add(new Spot { p = p, r = .011f, d = d, a = GongGi.Jae[i], b = $"{G.jae[i]}개. {Mobs.First(m => m.jae == i).name} 잡으면 나옴" }); }
            Word("연필", new Vector2(-.048f, -.080f), .075f, Red); for (int i = 0; i < 6; i++) Card_(GongGi.Face(G.face[i]), new Vector2(-.022f + i * .029f, -.082f), .012f, .10f, GongGi.Face(G.face[i]), GongGi.Does(G.face[i])); Leave(new Vector2(.130f, -.111f));
        });
        while (true)
        {
            yield return Choose("바꿔 끼기"); int k = picked; over.Wipe(); if (spots[k].a == "나가기") break; if (k > 2) continue; string was = Name(k); int n = k == 0 ? GongGi.Arms.Length : k == 1 ? GongGi.Wears.Length : GongGi.Hats.Length; for (int t = 0; t < n; t++) { if (k == 0) G.wp = (G.wp + 1) % n; else if (k == 1) G.wear = (G.wear + 1) % n; else G.hat = (G.hat + 1) % n; if (k == 0 ? GongGi.Own(G.wp) : GongGi.OwnO(k == 2, k == 1 ? G.wear : G.hat)) break; }
            if (Name(k) == was) { Snd("tuk", .3f, .8f); Malhae(1, "하나뿐"); continue; } Slot(k); Stat(); Hold(me_, GongGi.Now.art, .82f).roll = -24; Dress(me_); me_.sqV += 9; Snd("shut", .4f, 1.4f); GongGi.Save();
        }
        Clear_();
    }

    // ── 사냥터 ── 놈마다 권장 레벨. 잡고 나면 이 쪽으로 돌아와서 또 고름
    IEnumerator Hunt_()
    {
        while (true)
        {
            phase = "사냥터"; where = "사냥터"; var list = Mobs.Where(m => m.day <= Dn).Reverse().Take(4).Reverse().ToArray(); yield return Flip(() =>
            {
                Word("사냥터", new Vector2(0, .105f), .16f, Red); Clear_(); for (int i = 0; i < list.Length; i++) { var m = list[i]; var p = new Vector2((i - (list.Length - 1) / 2f) * .080f, .022f); Box_(p, .074f, .128f); var f = Make(m.name); int gain = Gain(m.lv), lv = m.lv + Tan; var s = Place(f.art, m.name, p + new Vector2(0, .026f), .056f, m.name, gain > 0 ? $"경험치 {gain}, {GongGi.Jae[m.jae]}" : $"경험치 안 줌. {GongGi.Jae[m.jae]}"); Hue_(s.d, f.hue); s.p = p; s.r = .036f; Word($"레벨 {lv}", p + new Vector2(0, -.026f), .11f, lv > G.level + 1 ? Red : Lead); Word(Uk(Mon(m.day)), p + new Vector2(0, -.040f), .080f, Lead); Flat(GongGi.JaeArt[m.jae], p + new Vector2(-.006f, -.053f), .015f, GongGi.JaeHue(m.jae)); Word(G.jae[m.jae].ToString(), p + new Vector2(.008f, -.054f), .070f, Lead); }
                var h = Me(new Vector2(-.138f, -.100f), .046f); h.Up(.6f); Word($"레벨 {G.level}   힘 {Atk}   하트 {Cap}   {Uk(G.gold)}", new Vector2(-.015f, -.092f), .095f, Lead); Bar_(new Vector2(-.060f, -.108f), .090f); Leave(new Vector2(.132f, -.100f));
            }); yield return Choose("사냥"); int k = picked; Clear_(); if (k >= list.Length) yield break;
            var mob = list[k]; bool gold = Dn > 0 && Random.value < .12f; int lv = G.level; yield return Fight(Jangs[Dn].ground, Jangs[Dn].back, gold ? "금 지우개똥" : mob.name); if (won_) { int won = Mon(mob.day) * (gold ? 6 : 1), n = hurt == 0 ? 2 : 1; G.gold += won; G.jae[mob.jae] += n; hud.Big(Uk(won), 1, Gold); hud.Tag(GongGi.Jae[mob.jae], $"{n}개"); Snd("coin", .8f); yield return new WaitForSeconds(1); yield return Stamp(false); hud.Tag(); yield return Exp(Gain(mob.lv)); yield return Done("hunt"); } else { Malhae(1, "사냥짐", true); yield return new WaitForSeconds(1.2f); }
            GongGi.Save(); if (G.job == 0) { yield return Job(); yield return Done("job"); yield break; }
        }
    }
    int Mon(int day) => Mathf.RoundToInt(3 * GongGi.Sc(G.loop > 0 ? 6 : day) * Woni); int Gain(int lv) => lv + Tan < G.level - 3 ? 0 : Mathf.Clamp(3 + lv + Tan - G.level, 1, 6);

    // ── 무기점, 방어구점 ── 칸마다 그림, 값, 지금 낀 것보다 얼마나 센지. 산 건 바로 끼고, 산 걸 누르면 끼거나 팖
    int Kkin(int kind) => kind == 0 ? G.wp : kind == 1 ? G.wear : G.hat; bool Itda(int kind, int k) => kind == 0 ? GongGi.Own(k) : GongGi.OwnO(kind == 2, k); void Kkigi(int kind, int k) { if (kind == 0) G.wp = k; else if (kind == 1) G.wear = k; else G.hat = k; }
    static (string name, string art, int day, int gold, int jae, int need) Gap(int kind, int k) { if (kind == 0) { var m = GongGi.Arms[k]; return (m.name, m.art, m.day, m.gold, m.jae, m.need); } var o = kind == 1 ? GongGi.Wears[k] : GongGi.Hats[k]; return (o.name, o.art, o.day, o.gold, o.jae, o.need); }
    // 칸에 적는 짧은 말이랑, 지금 낀 것보다 얼마나 오르는지
    string Neung(int kind, int k, out int diff)
    {
        diff = 0; if (kind == 0) { int h = GongGi.Him(GongGi.Arms[k]); diff = h - GongGi.Him(GongGi.Now); return "힘 " + h; } if (kind == 1) { diff = GongGi.Wears[k].heart - GongGi.W.heart; return "하트 " + GongGi.Wears[k].heart; } var o = GongGi.Hats[k]; var s = new List<string>(); if (o.him > 0) s.Add("힘 " + o.him); if (o.heart > 0) s.Add("하트 " + o.heart); if (o.ink > 0) s.Add("잉크 " + o.ink); if (o.mak > 0) s.Add("막기 " + o.mak); if (o.don) s.Add("돈 반 더"); return string.Join(" ", s);
    }
    void Kan(int kind, int k, Vector2 p, float w, float h)
    {
        var g = Gap(kind, k); bool has = Itda(kind, k), on = Kkin(kind) == k, early = Ireum(g.day); string ne = Neung(kind, k, out int diff), jae = g.need > 0 ? $"{GongGi.Jae[g.jae]} {g.need}개" : ""; Color ink = early ? new Color(.55f, .55f, .60f) : (Color)Lead, red = early ? new Color(.80f, .55f, .55f) : (Color)Red; Box_(p, w, h, on ? Red : Lead, on ? .0018f : .0010f); bool wide = kind == 0; Vector2 a = p + (wide ? new Vector2(-w * .30f, -.007f) : new Vector2(0, .010f)); float size = wide ? .031f : .040f; var d = Flat(g.art, a, size); if (early) { d.fade = d.fadeTo = .40f; d.mix = d.mixTo = 0; }
        Word(g.name, p + new Vector2(0, h * .5f - .0072f), .072f, ink); float x = wide ? w * .20f : 0, y = wide ? .006f : -.0175f; Word(on ? "끼는 중" : has ? "내 것" : Uk(g.gold), p + new Vector2(x, y), .082f, has ? (Color)Blue : red); Word(ne, p + new Vector2(x - (diff != 0 && !early ? .006f : 0), y - .0115f), ne.Length > 8 ? .054f : .066f, ink); if (diff != 0 && !early) Word(diff > 0 ? "+" + diff : diff.ToString(), p + new Vector2(x + (wide ? .012f : .013f), y - .0115f), .076f, diff > 0 ? Red : Blue); if (g.need > 0 && !has) { var q = p + new Vector2(x - .005f, y - .0225f); Hue_(Flat(GongGi.JaeArt[g.jae], q, .011f), GongGi.JaeHue(g.jae)); Word($"{G.jae[g.jae]}/{g.need}", q + new Vector2(.013f, 0), .058f, G.jae[g.jae] >= g.need || early ? ink : red); }
        string does = kind == 0 ? GongGi.Arms[k].does : kind == 1 ? "" : GongGi.Hats[k].does; spots.Add(new Spot { p = p, r = Mathf.Min(w, h) * .46f, d = d, a = g.name, b = early ? $"{g.day + 1}장부터" : string.Join(". ", new[] { does, has ? "" : jae }.Where(z => z != "")), off = early });
    }
    IEnumerator Store(bool ot)
    {
        Malhae(1, ot ? "방어구점" : "무기점", true); while (true)
        {
            phase = "상점"; where = ot ? "방어구점" : "무기점"; var what = new List<(int kind, int k)>(); yield return Flip(() =>
            {
                Clear_(); var s = Draw_("shopman", ot ? new Vector2(-.143f, -.110f) : new Vector2(-.136f, -.112f), ot ? .046f : .070f); s.Up(.6f); if (ot)
                {
                    Word("방어구점", new Vector2(0, .110f), .13f, Red); for (int r = 0; r < 2; r++) for (int i = 0; i < 5; i++) { what.Add((r + 1, i + 1)); Kan(r + 1, i + 1, new Vector2(-.130f + i * .065f, .054f - r * .092f), .062f, .088f); }
                }
                else
                {
                    Word("무기점", new Vector2(-.136f, .100f), .15f, Red); Word("내 힘 " + Atk, new Vector2(-.136f, .072f), .11f, Lead); if (G.job > 0) { Word(GongGi.JobN[G.job] + " 무기는", new Vector2(-.136f, .054f), .070f, Lead); Word("힘 둘 더", new Vector2(-.136f, .043f), .070f, Lead); } for (int i = 0; i < 4; i++) { bool mine = GongGi.JobSeq[i] == G.job; Word(GongGi.JobN[GongGi.JobSeq[i]], new Vector2(-.066f + i * .067f, .1065f), mine ? .105f : .085f, mine ? Red : Lead); }
                    for (int r = 0; r < 3; r++) for (int i = 0; i < 4; i++) { int k = GongGi.Pan[r, i]; what.Add((0, k)); Kan(0, k, new Vector2(-.066f + i * .067f, .069f - r * .063f), .064f, .059f); }
                }
                Word("내 돈 " + Uk(G.gold), new Vector2(ot ? -.03f : .02f, -.108f), .11f, Lead); Leave(new Vector2(.130f, -.108f));
            });
            while (true)
            {
                yield return Choose("사기"); if (picked >= what.Count) { Clear_(); yield break; } var (kind, k) = what[picked]; var g = Gap(kind, k); if (!Itda(kind, k))
                {
                    if (g.gold > G.gold) { over.Wipe(); Malhae(1, "돈모자람", true); continue; } if (g.need > 0 && G.jae[g.jae] < g.need) { over.Wipe(); Malhae(1, "재료모자람", true, GongGi.Jae[g.jae]); continue; } G.gold -= g.gold; if (g.need > 0) G.jae[g.jae] -= g.need; if (kind == 0) G.own |= 1 << k; else if (kind == 1) G.ownW |= 1 << k; else G.ownH |= 1 << k; Kkigi(kind, k); Snd("coin", .8f); Clear_(); GongGi.Save(); if (kind == 0) { if (g.day > 0) yield return Show_(GongGi.Arms[k]); else { Malhae(1, "산칼", true); yield return new WaitForSeconds(.5f); yield return Ipgi(k == 0 ? "" : g.name); } } else { Malhae(1, kind == 1 ? "산갑옷" : "산모자", true); yield return Ipgi(g.name); if (kind == 1) yield return Done("wear"); } break;
                }
                bool on = Kkin(kind) == k; if (on) talk.Hint("E", "그대로", "R", $"팔기 {Uk(g.gold / 2)}"); else talk.Hint("E", "끼기", "R", $"팔기 {Uk(g.gold / 2)}"); now = "값"; yield return null; while (!Pad.Use && !Pad.Sneak) yield return null; bool sell = !Pad.Use; now = ""; talk.Hint(); if (!sell && on) { over.Wipe(); continue; } Clear_();
                if (sell) { G.gold += g.gold / 2; if (kind == 0) G.own &= ~(1 << k); else if (kind == 1) G.ownW &= ~(1 << k); else G.ownH &= ~(1 << k); if (on) Kkigi(kind, 0); Snd("coin", .8f); Malhae(1, "되팔기", true); yield return new WaitForSeconds(.5f); } else { Kkigi(kind, k); Snd("shut", .4f, 1.4f); } GongGi.Save(); break;
            }
        }
    }
    // 산 걸 바로 껴 봄. 빈 장에서 한 바퀴 걷고 폴짝
    IEnumerator Ipgi(string name)
    {
        phase = "입기"; yield return Flip(() => { }); Low(.4f); Nak h = hero = Me(new Vector2(-.05f, -.05f), .110f); h.Up(); Snd("fold", .5f, 1.3f); yield return new WaitForSeconds(.35f); if (name != "") hud.Big(name, 1.1f, Gold); h.sqV += 12; Snd("ting", .6f, 1.2f); for (int i = 0; i < 4; i++) Pop("star", h.p + Random.insideUnitCircle * .05f, Random.Range(.02f, .11f), .022f, .35f); yield return Dash(h, h.p, new Vector2(.06f, -.05f), .5f); h.flip = -1; yield return Dash(h, h.p, new Vector2(0, -.05f), .35f); h.flip = 1; yield return Joy(1); yield return new WaitForSeconds(.2f);
    }

    // ── 잡화점 ── 물약, 잉크 병, 연필 깎기, 재료 팔기
    IEnumerator Japhwa()
    {
        Malhae(1, "잡화점", true); while (true)
        {
            int sc = GongGi.Sc(Dd), sum = G.face.Sum(GongGi.Hits), junkG = Enumerable.Range(0, 6).Sum(i => G.jae[i] * Mathf.Max(1, GongGi.Sc(i) / 2)); var it = new (string name, string art, int gold, string does, bool off)[] { ("부활 물약", "potion", 8 + 4 * sc, $"죽으면 한 번 살아남. 지금 {G.item[0]}개", false), ("잉크 병", "inkb", 3 + 2 * sc, $"다음 싸움에 잉크 가득. 지금 {G.item[2]}개", false), ("연필 깎기", "sharp", 4 + sc * (2 + sum / 3), "숫자 하나에 1 더하기", !G.face.Any(f => f < 9)), ("재료 팔기", "chest", junkG, "남은 재료 다 팔기", junkG == 0) };
            phase = "상점"; where = "잡화점"; yield return Flip(() => { Clear_(); Word("잡화점", new Vector2(0, .105f), .15f, Red); for (int i = 0; i < 4; i++) { var p = new Vector2(-.120f + i * .080f, .030f); Box_(p, .074f, .110f); var s = Place(it[i].art, it[i].name, p + new Vector2(0, .014f), .056f, it[i].name, it[i].does, it[i].off); s.p = p; s.r = .034f; Word((i == 3 ? "+" : "") + Uk(it[i].gold), p + new Vector2(0, -.036f), .10f, Red); } var m = Draw_("shopman", new Vector2(-.125f, -.112f), .072f); m.Up(.6f); Word("연필  " + string.Join(" ", G.face.Select(GongGi.Face)), new Vector2(-.075f, -.058f), .095f, Lead, true); Word("내 돈 " + Uk(G.gold), new Vector2(0, -.095f), .12f, Lead); Leave(new Vector2(.128f, -.098f)); });
            while (true)
            {
                yield return Choose("사기"); int k = picked; if (k > 3) { Clear_(); yield break; } if (k == 3) { G.gold += junkG; for (int i = 0; i < 6; i++) G.jae[i] = 0; Clear_(); Malhae(1, "되팔기", true); } else { if (it[k].gold > G.gold) { over.Wipe(); Malhae(1, "돈모자람", true); continue; } G.gold -= it[k].gold; Clear_(); if (k == 0) { G.item[0]++; Malhae(1, "산물약", true); } else if (k == 1) { G.item[2]++; Malhae(1, "산잉크", true); } else { yield return Kkakki("숫자 하나에 1 더하기", f => f >= 9, f => f + 1); } }
                Snd("coin", .7f); GongGi.Save(); yield return new WaitForSeconds(.6f); break;
            }
        }
    }
    // 연필 한 면을 깎아서 새로 씀
    IEnumerator Kkakki(string title, System.Func<int, bool> no, System.Func<int, int> to)
    {
        yield return Flip(() => { Clear_(); Word("어디를 깎을까", new Vector2(0, .085f), .15f, Lead); Word(title, new Vector2(0, .060f), .085f, Lead); for (int i = 0; i < 6; i++) { int f0 = G.face[i]; bool x = no(f0); var s = Card_(GongGi.Face(f0), new Vector2(-.135f + i * .054f, .005f), .022f, .13f, x ? GongGi.Face(f0) : GongGi.Face(f0) + " 깎고 " + GongGi.Face(to(f0)), x ? "안 됨" : GongGi.Does(to(f0))); s.off = x; if (x) s.t.color = new Color(.6f, .6f, .65f); } }); where = "깎기"; yield return Choose("깎기"); int f = picked, got = to(G.face[f]); Snd("scrape", .6f, 1.6f); var t = spots[f].t; for (float x = 0; x < .5f; x += Time.deltaTime) { over.Line(spots[f].p + Random.insideUnitCircle * .014f, spots[f].p + Random.insideUnitCircle * .014f, .0016f, new Color32(210, 170, 90, 255), .8f, true); if (Random.value < .2f) Snd("sagak", .4f, 1.5f); yield return null; } G.face[f] = got; over.Wipe(); Text(t, GongGi.Face(got)); t.color = Red; Snd("ting", .6f, 1.3f); GongGi.Save(); yield return new WaitForSeconds(.6f); Clear_();
    }

    // ── 직업 ── 첫날 첫 싸움 끝나고 하나. 전직은 가짜 나를 이겨야 됨
    IEnumerator Job()
    {
        phase = "직업"; where = "직업"; yield return Flip(() => { Word("직업 하나만", new Vector2(0, .105f), .17f, Red); Clear_(); for (int i = 0; i < 4; i++) { int j = GongGi.JobSeq[i]; var p = new Vector2(-.120f + i * .080f, .002f); Box_(p, .076f, .158f); var s = Place(GongGi.JobArt[j], null, p + new Vector2(0, .021f), .058f, GongGi.JobN[j], GongGi.JobDoes[j]); s.p = p; s.r = .037f; Word(GongGi.JobN[j], p + new Vector2(0, .069f), .14f, Red); Word(GongGi.JobDoes[j], p + new Vector2(0, -.022f), .058f, Lead); Word(GongGi.Gi1[j], p + new Vector2(0, -.043f), .078f, Blue); Word(GongGi.Gi2[j], p + new Vector2(0, -.058f), .078f, Blue); Word($"레벨 {GongGi.GiLv}부터", p + new Vector2(0, -.069f), .050f, Lead); } Word("한번 고르면 못 바꿈", new Vector2(0, -.100f), .090f, Lead); }); Malhae(1, "직업", true);
        yield return Choose("고르기"); G.job = GongGi.JobSeq[picked]; Clear_(); GongGi.Save(); Snd("yay", .6f); Malhae(1, "직업" + G.job, true); yield return Ipgi(GongGi.Job); yield return new WaitForSeconds(.5f); if (GongGi.Has2) yield return Gisul();
    }
    IEnumerator Jeonjik()
    {
        Malhae(1, "전직시험", true); yield return new WaitForSeconds(1.2f); lost = 0; yield return Fight(J.ground, J.back, "가짜 나"); if (!won_) { Malhae(1, "전직짐", true); yield return new WaitForSeconds(1.4f); yield break; } G.up = 1; GongGi.Save(); phase = "전직"; yield return Flip(() => { }); Low(.5f); Ground(5); Nak h = hero = Me(new Vector2(0, -.045f), .125f); h.Up(); cam.Shake(.4f); Snd("thunder", .5f, 1.2f); Snd("win", .5f, 1.2f); hud.Big(GongGi.Job + "!", 1.8f, Gold); Malhae(1, "전직함", true); for (int i = 0; i < 9; i++) { Pop(i % 2 == 0 ? "bolt" : "star", new Vector2(Random.Range(-.10f, .10f), Random.Range(-.05f, .03f)), Random.Range(0, .10f), Random.Range(.02f, .045f), .35f); yield return new WaitForSeconds(.16f); } yield return Joy(2); yield return new WaitForSeconds(.4f); yield return Done("up");
    }
    IEnumerator Gisul() { hud.Big(GongGi.Gi2[G.job], 1.4f, Gold); hud.Tag(GongGi.Gi2[G.job], $"{GongGi.Gi2Does[G.job]}. 잉크 {GongGi.Gi2Ink}"); Snd("yay", .5f, 1.2f); Malhae(1, "기술생김", true); yield return new WaitForSeconds(2); hud.Tag(); }

    // ── 레벨 ── 능력치 하나, 연필에 새로 쓸 것 하나
    int Need => 2 + G.level; IEnumerator Exp(int n) { if (n <= 0) { if (Random.value < .5f) Malhae(1, "경험치없음"); yield break; } G.exp += n; while (G.exp >= Need && G.level < 50) { G.exp -= Need; G.level++; yield return Level(); } GongGi.Save(); }
    IEnumerator Level()
    {
        phase = "레벨"; where = "레벨"; int hi = 2 + G.level / 2; var pool = new List<int> { GongGi.Heart, GongGi.Guard, GongGi.Fire, GongGi.Ink, GongGi.Twice }; var card = new List<int> { Mathf.Min(9, hi + Random.Range(0, 2)) }; while (card.Count < 3) { int c = Random.value < .6f ? pool[Random.Range(0, pool.Count)] : Mathf.Clamp(hi + Random.Range(-1, 3), 2, 9); if (!card.Contains(c)) card.Add(c); }
        string[] nm = { "힘", "하트", "잉크" }, ds = { "때릴 때 하나 더", "하트 한 칸 더", "잉크 하나 차고 시작. 필살기도 세짐" }; int[] nowS = { Atk, Cap, InkFrom }; yield return Flip(() => { Word($"레벨 {G.level}!", new Vector2(0, .098f), .24f, Red); Word("올릴 것", new Vector2(-.128f, .042f), .11f, Lead); Clear_(); for (int i = 0; i < 3; i++) { var p = new Vector2(-.055f + i * .080f, .042f); Card_(nm[i], p, .024f, .20f, nm[i], ds[i]); Word($"지금 {nowS[i]}", p + new Vector2(0, -.033f), .075f, Lead); } }); Snd("win", .4f, 1.4f); hud.Big("레벨 업!", 1, Gold); yield return Choose("고르기"); G.st[picked]++; Clear_();
        where = "레벨2"; Word("연필에 쓸 것", new Vector2(-.128f, -.055f), .095f, Lead); for (int i = 0; i < 3; i++) Card_(GongGi.Face(card[i]), new Vector2(-.055f + i * .080f, -.055f), .024f, .18f, GongGi.Face(card[i]), GongGi.Does(card[i])); Snd("sagak", .5f); yield return Choose("고르기"); int got = card[picked]; Clear_(); yield return Kkakki("고친 면은 없어짐", z => z < 20 && got >= 20 && G.face.Count(y => y < 20) <= 2, _ => got); if (G.level == GongGi.GiLv && G.job > 0) yield return Gisul();
    }
}
