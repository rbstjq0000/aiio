using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

// 공책 RPG. 덕배가 종합장에 그려 온 판을 며칠에 걸쳐 깸. 하루에 한 장씩, 이레째가 마왕. 조사한 건 docs/공책RPG.md
// 여기는 하루가 흘러가는 순서. 종이랑 낙서는 GongJang, 싸움은 GongSsa, 지도에서 가는 데는 GongGil, 적어 두는 건 GongGi
public partial class Gongchaek : Noli
{
    GongGi.Data G => GongGi.D; [HideInInspector] public string now = "", where = ""; int visits, lost; bool pity;
    protected override string[] Hello => new[] { "야, 내가 만든 게임 시켜 줄까? 오늘은 공짜야.", "야, 이거 그리느라 빨간 볼펜 다 썼다." }; protected override string[] Again => new[] { "야, 너 어디까지 했더라?", "너 가고 나서 더 그렸다. 앉아 봐." }; protected override Acting.Pose Rest => Hak.Idle_; protected override Vector3? Via(Vector3 from) => new Vector3(-stand, 0, -.62f); protected override Vector3[] HisWay(Vector3 from) => new[] { new Vector3(stand + .02f, 0, -.55f) }; protected override float Big => T_[12]; protected override Vector3 Arm => new Vector3(T_[13], T_[14], T_[15]); static Acting.Pose Hands(float x, float y, float z) { var p = new Acting.Pose(); Hak.Idle_.v.CopyTo(p.v, 0); return p.Hand(x, y, z, -x, y, z); } static readonly Acting.Pose Wide = Hands(.25f, .735f, .215f), Lap = Hands(.12f, .50f, .13f);
    protected override void Keep() { if (fp) return; Who(0); Who(1); }
    protected override void Tick(float dt) { Dodge_(dt); Paper_(dt); Rubbed(); if (toy) toy.localRotation = Quaternion.Euler(0, 20 * Mathf.Sin(Time.time * 2), 0) * toy0; }

    // ── 장 ── 이름, 마지막에 나오는 놈, 바닥, 뒤에 서는 것, 할 일(종류, 적힌 말). 덕배 말은 Malssi/놀이/Gongchaek.txt의 장1~7, 내일1~6
    class Jang { public string name, boss; public int ground; public string[] back, hunt; public (string kind, string text)[] todo; public string[] floors; }
    static readonly Jang[] Jangs = {
        new Jang { name = "1장 지우개 숲", boss = "왕지우개똥", ground = 0, back = new[] { "tree", "pine", "mount", "cloud" }, hunt = new[] { "지우개똥" }, todo = new[] { ("draw", "내 캐릭터 그리기"), ("hunt", "사냥 한 번 하기"), ("job", "직업 고르기"), ("boss", "왕지우개똥 잡기") } },
        new Jang { name = "2장 문지기", boss = "문지기", ground = 1, back = new[] { "mount", "house", "tree", "cloud" }, hunt = new[] { "박쥐", "지우개똥" }, todo = new[] { ("maze", "미로 빠져나가기"), ("give", "덕배한테 과자 주기"), ("boss", "문지기 지나가기") } },
        new Jang { name = "3장 뼈다귀 동굴", boss = "뼈다귀 대장", ground = 2, back = new[] { "cave", "mount", "tomb", "tomb" }, hunt = new[] { "박쥐", "뼈다귀" }, todo = new[] { ("wear", "갑옷 하나 사기"), ("hunt", "사냥 한 번 하기"), ("boss", "뼈다귀 대장 잡기") } },
        new Jang { name = "4장 급식실", boss = "식판대왕", ground = 3, back = new[] { "pot", "pot", "spoon", "spoon" }, hunt = new[] { "실내화 귀신", "뼈다귀" }, todo = new[] { ("arm", "덕배 무기 하나 얻기"), ("mine", "광산에서 이백억 캐기"), ("boss", "식판대왕 잡기") } },
        new Jang { name = "5장 숙제탑", boss = "숙제귀신", ground = 4, back = new[] { "tower", "tower", "cloud", "cloud" }, hunt = new[] { "실내화 귀신", "박쥐" }, floors = new[] { "실내화 귀신", "뼈다귀", "숙제귀신" }, todo = new[] { ("maze", "탑 지도 찾기"), ("up", "전직하기"), ("give", "덕배한테 과자 주기"), ("boss", "숙제탑 꼭대기 가기") } },
        new Jang { name = "6장 열쇠 세 개", boss = "문지기 형", ground = 1, back = new[] { "castle", "mount", "pine", "cloud" }, hunt = new[] { "뼈다귀", "실내화 귀신" }, todo = new[] { ("hunt", "사냥터 열쇠"), ("maze", "미로 열쇠"), ("give", "캐쉬샵 열쇠"), ("boss", "문지기 형 잡기") } },
        new Jang { name = "마지막 장 마왕성", boss = "마왕", ground = 5, back = new[] { "castle", "castle", "tomb", "cloud" }, hunt = new[] { "실내화 귀신", "뼈다귀" }, floors = new[] { "마왕", "진짜 마왕" }, todo = new[] { ("give", "마지막 과자 주기"), ("boss", "마왕 잡기") } } };
    Jang J => Jangs[Mathf.Clamp(G.day, 0, 6)]; string Jang_ => G.day == 3 && G.own == 1 ? "장4빈손" : "장" + (G.day + 1); bool Did(int i) => (G.quest >> i & 1) == 1; int Todo(string k) => System.Array.FindIndex(J.todo, t => t.kind == k);
    IEnumerator Done(string k) { int i = Todo(k); if (stay > 0 || i < 0 || Did(i)) yield break; G.quest |= 1 << i; GongGi.Save(); Snd("yay", .35f, 1.2f); if (k != "boss") yield return Exp(1 + G.day / 2); }

    protected override IEnumerator Match()
    {
        phase = "앉기"; now = ""; where = ""; var w0 = foot[0]; if (Mathf.Abs(w0.z) > .05f) { cam.To(new Vector3(.02f, .62f, -1.55f), new Vector3(0, .20f, 0), 40, .9f); Snd("scrape", .5f, .6f); me.Go(Hak.Idle_, 2.4f, .85f); for (float x = 0; x < .55f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .55f); foot[0] = Vector3.Lerp(w0, new Vector3(-stand, w0.y, 0), u); chair0.localPosition = c0 + Vector3.left * .16f * Mathf.Sin(u * Mathf.PI); yield return null; } foot[0] = new Vector3(-stand, w0.y, 0); chair0.localPosition = c0; Snd("press", .4f); }
        me.Go(Hak.Idle_); him.Go(Hak.Idle_); Mine_(); Cover(); Eye(true); son.Hide(); him.Go(Wide, 2); Read_(.5f); met = true; yield return new WaitForSeconds(.7f); stay = 0; if (rog) { yield return Rogue(); yield break; } if (story && !da && testDay < 0) { yield return Short(); yield break; } if (testDay >= 0) { Jump(testDay); testDay = -1; }
        bool win = deop = false; if (G.day >= GongGi.Days) yield return Ended(); while (G.clear == Nal.Now && G.day > 0 && G.day < GongGi.Days && !deop) yield return Today(); if (G.day < GongGi.Days && !deop) { yield return Day(); win = true; } while (GongGi.Multi && !deop) { if (G.day >= GongGi.Days) yield return Ended(); while (G.clear == Nal.Now && G.day > 0 && G.day < GongGi.Days && !deop) yield return Today(); if (!deop) yield return Day(); } score[0] = win ? 1 : 0; score[1] = win ? 0 : 1; if (G.clear == Nal.Now || G.day >= GongGi.Days) yield return Bye();
    }
    // 켜면 이야기 밖에서(놀이 고르기, 멀티) 짧은 판 말고 키우는 것까지 다. 진행은 멀티 것으로 따로 적힘
    public static bool da; bool deop; static void Bogo(string s) {
#if MAKCHA_TEST
        Debug.Log($"[이야기] {Time.time:0} {s}");
#endif
    }
    // 이야기에서는 짧게. 그리고, 하나 잡고, 대장까지
    IEnumerator Short()
    {
        GongGi.Guest(true); lost = 0; pity = false; Mine_(); Malhae(1, "표지", true); yield return new WaitForSeconds(1.5f); yield return DrawMe(); Malhae(1, Jang_, true); yield return new WaitForSeconds(1.2f); yield return Fight(J.ground, J.back, J.hunt[0]); if (!won_) { Malhae(1, "사냥짐", true); yield return new WaitForSeconds(1.2f); }
        for (int k = 0; k < 3; k++) { yield return Fight(J.ground, J.back, J.boss); if (won_) { yield return Stamp(true); break; } lost++; Malhae(1, k == 0 ? "대장짐" : k == 1 ? "하트줌" : "끝짐", true); if (k > 0) G.armor += 2; yield return new WaitForSeconds(1.4f); }
        score[0] = won_ ? 1 : 0; score[1] = won_ ? 0 : 1; yield return Bye(); GongGi.Guest(false);
    }
    public static int testDay = -1; void Jump(int d) { GongGi.New(0); GongGi.Forget(); var g = G; g.day = d; g.met = d > 0; g.level = 2 + d * 2; g.gold = 20 * GongGi.Sc(d); for (int i = 0; i < 3; i++) g.st[i] = (g.level - 1 + 2 - i) / 3; g.ver = 2; g.wear = Mathf.Min(d, new[] { 0, 1, 2, 3, 3, 4, 5 }[d]); g.ownW = (1 << (g.wear + 1)) - 1; g.hat = new[] { 0, 0, 1, 2, 3, 4, 4 }[d]; g.ownH = (1 << (g.hat + 1)) - 1; for (int i = 0; i < 6; i++) g.jae[i] = i <= d ? 3 : 0; g.face = new[] { new[] { 0, 2, 1, 3, 1, 2 }, new[] { 0, 2, 1, 4, 2, 3 }, new[] { 0, 2, 4, 21, 2, 3 }, new[] { 0, 3, 5, 20, 3, 4 }, new[] { 1, 4, 6, 3, 23, 5 }, new[] { 2, 5, 7, 4, 20, 6 }, new[] { 3, 6, 8, 5, 24, 7 } }[d]; g.job = testJob > 0 ? testJob : d > 0 ? 1 + d % 4 : 0; g.own = 1; g.wp = 0; if (d > 0) { int r = d < 2 ? 0 : d < 4 ? 1 : 2, c = System.Array.IndexOf(GongGi.JobSeq, g.job); g.wp = GongGi.Pan[d is 2 or 4 ? r - 1 : r, c]; for (int i = 0; i <= r; i++) g.own |= GongGi.Pan[i, c] == g.wp || i < r ? 1 << GongGi.Pan[i, c] : 0; } if (testArm >= 0) { g.wp = testArm; g.own |= 1 << testArm; } g.up = d > 4 ? 1 : 0; if (d > 0) g.drawn = true; foreach (int k in T_.Length > 16 && T_[16] > 0 ? System.Linq.Enumerable.Range((int)T_[16] - 1, 8).ToArray() : new[] { 15, 4, 11, 6, 1, 16 }) if (k < 22) Purse.Give(k, 1); } public static int testArm = -1;

    // ── 하루 ──
    IEnumerator Day()
    {
        visits = 3; stay = 0; lost = 0; pity = false; if (G.debt > 0) yield return Owe(); Malhae(1, G.day == 0 ? "표지" : Jang_, true); yield return new WaitForSeconds(1.5f); if (!G.drawn) { yield return DrawMe(); yield return Done("draw"); } if (G.day == 0) Malhae(1, Jang_, true); if (G.job == 0 && G.day > 0) { yield return Job(); yield return Done("job"); }
        while (true)
        {
            yield return Map(); string s = where; if (s is "광산" or "미로") visits--; if (s == "대장") { yield return Boss(); if (won_) break; } else yield return Gada(s);
            GongGi.Save();
        }
        { int won = Don(5); G.gold += won; hud.Big(Uk(won), 1.1f, Gold); Snd("coin", .8f); } yield return Done("boss"); yield return Exp(4 + G.day * 2); Bogo($"{G.day + 1}장 끝 레벨 {G.level}"); G.day++; G.quest = 0; G.clear = Nal.Now; G.key = 0; G.met = true; GongGi.Save(); if (G.day < GongGi.Days) { Malhae(1, "내일" + G.day, true); yield return new WaitForSeconds(1.8f); } else yield return Ended();
    }
    // 지도나 "오늘 건 끝"에서 가는 데
    IEnumerator Gada(string s) { if (s == "사냥터") yield return Hunt_(); else if (s == "광산") yield return Mine_dig(); else if (s == "미로") { yield return Maze(); if (escaped) { yield return Exp(2); yield return Done("maze"); } } else if (s is "무기점" or "방어구점") yield return Store(s != "무기점"); else if (s == "잡화점") yield return Japhwa(); else if (s == "캐쉬샵") yield return Cash(); else if (s == "내 캐릭터") yield return Na_(); else if (s == "전직") yield return Jeonjik(); }
    IEnumerator Boss()
    {
        if (G.day == 1) { yield return Gate(); if (passed) { won_ = true; yield break; } } var fs = J.floors ?? new[] { J.boss }; while (true)
        {
            yield return Fight(J.ground, J.back, fs); if (won_) { yield return Stamp(true); yield break; } lost++; if (foe != null && foe.hp is > 0 and <= 6) Malhae(1, "조금남음", true, foe.hp.ToString()); else Malhae(1, lost > 2 ? "또짐" : "대장짐", true); talk.Hint("E", "다시 붙기", "R", "지도로"); now = "다시"; while (!Pad.Use && !Pad.Sneak) yield return null; bool map = Pad.Sneak && !Pad.Use; now = ""; talk.Hint(); if (map) { won_ = false; yield break; }
            if (lost % 3 == 0 && !pity) { Malhae(1, "하트줄까", true); talk.Hint("E", "받기", "R", "안 받기"); now = "다시"; yield return null; while (!Pad.Use && !Pad.Sneak) yield return null; now = ""; talk.Hint(); if (Pad.Use) { pity = true; G.armor += 2; Malhae(1, "하트받음", true); } else { Malhae(0, "하트안받음", true); yield return new WaitForSeconds(.6f); } yield return new WaitForSeconds(.5f); }
        }
    }
    // 문지기. 과자를 주면 그냥 지나감. 그 대신 도장은 없음
    bool passed; IEnumerator Gate()
    {
        passed = false; yield return Flip(() => { var g = Draw_("guard", new Vector2(0, -.02f), .115f); g.Up(.8f); Word("먹을 거 내놔", new Vector2(0, .106f), .13f, Lead); }); Malhae(1, "문지기", true); Clear_(); Place("sword", "싸우기", new Vector2(-.115f, -.03f), .062f, "싸우기", "이기면 도장"); Place("coin", "과자 주기", new Vector2(.115f, -.03f), .062f, "과자 주기", "도장 없음"); where = "문지기"; yield return Choose("고르기"); int k = picked; Clear_(); if (k == 0) yield break; yield return Goods_("문지기한테 뭐 줄까", true); if (gave < 0) { Malhae(1, gave < -1 ? "문지기빈손" : "문지기안줌", true); yield return new WaitForSeconds(1.2f); yield break; } Malhae(1, "문지기먹음", true); yield return Done("give"); passed = true; yield return new WaitForSeconds(1.2f);
    }

    // 선생님 도장. 안 맞을수록 좋은 것
    IEnumerator Stamp(bool boss)
    {
        int g = hurt == 0 ? 3 : hurt <= 2 ? 2 : 1; if (!boss) { if (g == 3) { Malhae(1, "안맞음", true); Ink_(0); G.gold += Don(1); yield return new WaitForSeconds(.8f); } yield break; }
        yield return new WaitForSeconds(.4f); int d = Mathf.Min(G.day, 6); G.stamp[d] = Mathf.Max(g, G.stamp[d]); Read_(.5f); foreach (var x in all) { x.standTo = 0; x.fadeTo = Mathf.Min(x.fadeTo, .35f); } groundTo = 0; yield return new WaitForSeconds(.5f); var s = Draw_("stamp", new Vector2(.02f, -.075f), .150f); s.still = true; s.roll = -12; s.mix = s.mixTo = 1; s.punch = 2.2f; if (g < 3) { s.fade = s.fadeTo = .0f; var t = Word(g == 2 ? "잘했음" : "노력 바람", new Vector2(.02f, .0f), .30f, Red); t.transform.localRotation *= Quaternion.Euler(0, 0, 8); } Snd("kung", .8f, 1.3f); cam.Shake(.35f); last = $"{J.name} {(g == 3 ? "참 잘했음" : g == 2 ? "잘했음" : "노력 바람")}, 맞은 것 {hurt}"; if (g == 3) Snd("win", .7f); Malhae(1, g == 3 ? "도장셋" : g == 2 ? "도장둘" : "도장하나", true); yield return new WaitForSeconds(2.2f);
    }

    Spot Card_(string w, Vector2 p, float r, float size, string a, string b) { var s = new Spot { p = p, r = r, a = a, b = b, t = Word(w, p, w.Length > 1 ? size * .62f : size, Lead) }; for (int i = 0; i < 4; i++) { Vector2 C(int k) => p + new Vector2(k is 1 or 2 ? r : -r, k is 2 or 3 ? r : -r); page_.Line(C(i) + Random.insideUnitCircle * .001f, C((i + 1) % 4) + Random.insideUnitCircle * .001f, .0011f, Lead, .85f, true); } spots.Add(s); return s; }

    // ── 오늘 건 다 함 ── 도장 모은 것. 앞 장에 다시 붙어서 도장을 고쳐 받거나 다음 날로 넘어감
    IEnumerator Today()
    {
        where = "오늘"; phase = "오늘"; stay = 1; yield return Flip(() => { Word("오늘 건 끝", new Vector2(0, .105f), .18f, Red); for (int i = 0; i < 7; i++) { var p = new Vector2(-.144f + i * .048f, .062f); if (i < G.day) { var s = Place(Make(Jangs[i].boss).art, new[] { "", "노력 바람", "잘했음", "참 잘했음" }[G.stamp[i]], p, .042f, Jangs[i].name, G.stamp[i] == 3 ? "또 붙기" : "도장 다시 받기"); s.t.fontSize = .070f; if (G.stamp[i] == 3) s.t.color = Red; } else { var l = Place("lock", $"{i + 1}장", p, .032f, "아직", "", true); } }
            var go = new[] { ("사냥터", "tree"), ("내 캐릭터", "나"), ("무기점", "house"), ("방어구점", "shield"), ("잡화점", "potion"), ("캐쉬샵", "cash") }; for (int i = 0; i < go.Length; i++) Place(go[i].Item2, go[i].Item1, new Vector2(-.135f + i * .048f, -.022f), .042f, go[i].Item1, i == 0 ? "더 잡기" : i == 1 ? $"레벨 {G.level} {GongGi.Job}" : i == 5 ? $"캐쉬 {G.cash}" : "내 돈 " + Uk(G.gold)); Word($"레벨 {G.level}   {GongGi.Job}   {Uk(G.gold)}", new Vector2(-.060f, -.090f), .11f, Lead); Bar_(new Vector2(-.110f, -.107f), .100f); if (GongGi.Multi) Leave(new Vector2(.050f, -.092f)); Place(null, "다음 날", new Vector2(.115f, -.092f), .05f, "다음 날", "하루 지나감").t.fontSize = .15f; Box_(new Vector2(.115f, -.092f), .060f, .030f, Red, .0014f); }); if (!saidDone) { saidDone = true; Malhae(1, "오늘끝", true); } yield return Choose("고르기"); int k = picked; string goes = spots[k].a; bool next = goes == "다음 날"; Clear_(); if (goes == "나가기") { deop = true; yield break; } if (!next && k >= 7) { yield return Gada(goes); GongGi.Save(); yield break; }
        if (next) { son.Hide(); phase = "다음 날"; saidDone = false; stay = 0; if (GongGi.Multi) { G.clear = -1; GongGi.Save(); yield return Flip(Cover); } else yield return Nal.Sleep(() => { Wash(); Cover(); Bed(); }); hud.Big("다음 날", 1.2f, Cream); yield return new WaitForSeconds(.8f); yield break; }
        int was = G.day; wonnal = was; G.day = k; int h0 = G.stamp[k]; stay = 0; yield return Fight(Jangs[k].ground, Jangs[k].back, Jangs[k].floors ?? new[] { Jangs[k].boss }); if (won_) yield return Stamp(true); else { Malhae(1, "다시짐", true); yield return new WaitForSeconds(1.3f); } G.day = was; wonnal = -1; GongGi.Save();
    }
    IEnumerator Ended()
    {
        where = "끝"; yield return Flip(() => { var k = Draw_("king2", new Vector2(.02f, -.05f), .13f); k.fade = k.fadeTo = .45f; var m = Me(new Vector2(-.095f, -.075f), .085f); m.Up(.8f); Word(G.loop > 0 ? $"{G.loop + 1}탄 끝" : "마왕 잡음", new Vector2(0, .095f), .24f, Red); }); hud.Big("다 깼다!", 2, Gold); Snd("win", .8f); Malhae(1, "깸", true); yield return new WaitForSeconds(1.7f); Malhae(0, "깸", true); yield return new WaitForSeconds(.9f); talk.Hint("E", "2탄 하기", "Esc", "그만"); now = "다시"; while (!Pad.Use) yield return null; now = ""; talk.Hint(); GongGi.Daeum(); Malhae(1, "이탄", true); yield return new WaitForSeconds(1.2f);
    }
    IEnumerator Bye() { phase = "덮기"; son.Hide(); talk.Hint(); yield return Flip(Cover); Eye(false); cam.To(new Vector3(.02f, .56f, -1.50f), new Vector3(0, .24f, 0), 39, .5f); me.Face(2); him.Face(2); me.See(him.Head.position); him.See(me.Head.position); yield return new WaitForSeconds(1.2f); }
    bool saidDone; int wonnal = -1;      // 앞 장에 다시 붙는 동안 진짜 날짜. 도중에 그만둬도 날짜가 그 장으로 안 밀림
    protected override void Wipe() { StopAllCoroutines(); if (wonnal >= 0) { G.day = wonnal; wonnal = -1; } GongGi.Guest(false); stay = 0; now = where = ""; pace = 1; if (toy) Destroy(toy.gameObject); if (chair0) chair0.localPosition = c0; hud.Tag(); him.reachW = 0; if (sheet) sheet.gameObject.SetActive(false); buls.Clear(); zones.Clear(); penAt = null; special_ = default; fading = false; if (pity) G.armor = Mathf.Max(0, G.armor - 2); pity = false; if (G.day < 7 && G.drawn) GongGi.Save(); if (ny) ny.Stop(); Bed(); Mine_(); Cover(); Clear_(); }
}
