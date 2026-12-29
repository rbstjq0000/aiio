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
    protected override string[] Hello => new[] { "공책 게임 할래? 내가 밤새 그렸다.", "야, 이거 봐. 마왕까지 있다." }; protected override string[] Again => new[] { "어제 거 이어서 하자.", "공책 폈다. 앉아." }; protected override Acting.Pose Rest => Hak.Idle_; protected override Vector3? Via(Vector3 from) => new Vector3(-stand, 0, -.62f); protected override Vector3[] HisWay(Vector3 from) => new[] { new Vector3(stand + .02f, 0, -.55f) }; protected override float Big => T_[12]; protected override Vector3 Arm => new Vector3(T_[13], T_[14], T_[15]); static Acting.Pose Hands(float x, float y, float z) { var p = new Acting.Pose(); Hak.Idle_.v.CopyTo(p.v, 0); return p.Hand(x, y, z, -x, y, z); } static readonly Acting.Pose Wide = Hands(.25f, .735f, .215f), Lap = Hands(.12f, .50f, .13f);
    protected override void Keep() { if (fp) return; Who(0); Who(1); }
    protected override void Tick(float dt) { Dodge_(dt); Paper_(dt); Rubbed(); if (toy) toy.localRotation = Quaternion.Euler(0, 20 * Mathf.Sin(Time.time * 2), 0) * toy0; }

    // ── 장 ── 이름, 마지막에 나오는 놈, 바닥, 뒤에 서는 것, 덕배가 하는 말, 할 일(종류, 적힌 말)
    class Jang { public string name, boss, hello, tip; public int ground; public string[] back, hunt; public (string kind, string text)[] todo; public string[] floors; }
    static readonly Jang[] Jangs = {
        new Jang { name = "1장 지우개 숲", boss = "왕지우개똥", ground = 0, back = new[] { "tree", "pine", "mount", "cloud" }, hunt = new[] { "지우개똥" }, hello = "지우개 숲이다. 왕지우개똥 잡으면 오늘 거 끝.", tip = "내일은 문지기 나온다.", todo = new[] { ("draw", "내 캐릭터 그리기"), ("hunt", "사냥 한 번 하기"), ("boss", "왕지우개똥 잡기") } },
        new Jang { name = "2장 문지기", boss = "문지기", ground = 1, back = new[] { "mount", "house", "tree", "cloud" }, hunt = new[] { "박쥐", "지우개똥" }, hello = "문지기가 안 비켜 준다. 먹을 거 주면 또 모르지.", tip = "내일은 직업 고르는 날이다.", todo = new[] { ("maze", "미로 빠져나가기"), ("give", "덕배한테 과자 주기"), ("boss", "문지기 지나가기") } },
        new Jang { name = "3장 뼈다귀 동굴", boss = "뼈다귀 대장", ground = 2, back = new[] { "cave", "mount", "tomb", "tomb" }, hunt = new[] { "박쥐", "뼈다귀" }, hello = "직업부터 골라라. 직업 없으면 동굴 못 들어간다.", tip = "내일 급식실이다. 식판이 제일 짜증 난다.", todo = new[] { ("job", "직업 고르기"), ("hunt", "사냥 한 번 하기"), ("boss", "뼈다귀 대장 잡기") } },
        new Jang { name = "4장 급식실", boss = "식판대왕", ground = 3, back = new[] { "pot", "pot", "spoon", "spoon" }, hunt = new[] { "실내화 귀신", "뼈다귀" }, hello = "나뭇가지로 식판 못 때린다. 무기 구해 와.", tip = "내일은 숙제탑이다. 삼 층짜리다.", todo = new[] { ("arm", "덕배 무기 하나 얻기"), ("mine", "광산에서 십억 캐기"), ("boss", "식판대왕 잡기") } },
        new Jang { name = "5장 숙제탑", boss = "숙제귀신", ground = 4, back = new[] { "tower", "tower", "cloud", "cloud" }, hunt = new[] { "실내화 귀신", "박쥐" }, hello = "삼 층까지 쉬지 않고 올라가야 된다.", tip = "내일은 열쇠 찾기다.", floors = new[] { "실내화 귀신", "뼈다귀", "숙제귀신" }, todo = new[] { ("maze", "탑 지도 찾기"), ("give", "덕배한테 과자 주기"), ("boss", "숙제탑 꼭대기 가기") } },
        new Jang { name = "6장 열쇠 세 개", boss = "문지기 형", ground = 1, back = new[] { "castle", "mount", "pine", "cloud" }, hunt = new[] { "뼈다귀", "실내화 귀신" }, hello = "마왕성 문 잠겼다. 열쇠 세 개 갖고 와.", tip = "내일 마왕 나온다. 잠 못 잘걸.", todo = new[] { ("hunt", "사냥터 열쇠"), ("maze", "미로 열쇠"), ("give", "캐쉬샵 열쇠"), ("boss", "문지기 형 잡기") } },
        new Jang { name = "마지막 장 마왕성", boss = "마왕", ground = 5, back = new[] { "castle", "castle", "tomb", "cloud" }, hunt = new[] { "실내화 귀신", "뼈다귀" }, hello = "오늘 마왕 나온다. 각오해라.", tip = "2탄 그려 온다. 기다려라.", floors = new[] { "마왕", "진짜 마왕" }, todo = new[] { ("give", "마지막 과자 주기"), ("boss", "마왕 잡기") } } };
    Jang J => Jangs[Mathf.Clamp(G.day, 0, 6)]; bool Did(int i) => (G.quest >> i & 1) == 1; int Todo(string k) => System.Array.FindIndex(J.todo, t => t.kind == k);
    IEnumerator Done(string k) { int i = Todo(k); if (i < 0 || Did(i)) yield break; G.quest |= 1 << i; GongGi.Save(); hud.Big("하나 끝", .9f, Gold); Snd("yay", .35f, 1.2f); if (k != "boss") yield return Exp(1); }

    protected override IEnumerator Match()
    {
        phase = "앉기"; now = ""; where = ""; var w0 = foot[0]; if (Mathf.Abs(w0.z) > .05f) { cam.To(new Vector3(.02f, .62f, -1.55f), new Vector3(0, .20f, 0), 40, .9f); Snd("scrape", .5f, .6f); me.Go(Hak.Idle_, 2.4f, .85f); for (float x = 0; x < .55f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .55f); foot[0] = Vector3.Lerp(w0, new Vector3(-stand, w0.y, 0), u); chair0.localPosition = c0 + Vector3.left * .16f * Mathf.Sin(u * Mathf.PI); yield return null; } foot[0] = new Vector3(-stand, w0.y, 0); chair0.localPosition = c0; Snd("press", .4f); }
        me.Go(Hak.Idle_); him.Go(Hak.Idle_); Mine_(); Cover(); Eye(true); son.Hide(); him.Go(Wide, 2); Read_(.5f); met = true; yield return new WaitForSeconds(.7f); if (story) { yield return Short(); yield break; } if (testDay >= 0) { Jump(testDay); testDay = -1; }
        bool win = false; if (G.day >= GongGi.Days) yield return Ended(); while (G.clear == Nal.Now && G.day > 0 && G.day < GongGi.Days) yield return Today(); if (G.day < GongGi.Days) { yield return Day(); win = true; } score[0] = win ? 1 : 0; score[1] = win ? 0 : 1; if (G.clear == Nal.Now || G.day >= GongGi.Days) yield return Bye();
    }
    // 이야기에서는 짧게. 그리고, 하나 잡고, 대장까지
    IEnumerator Short()
    {
        GongGi.Guest(true); lost = 0; pity = false; Mine_(); Say(1, "이게 마왕이다. 레벨 천."); yield return new WaitForSeconds(1.5f); yield return DrawMe(); Say(1, J.hello); yield return new WaitForSeconds(1.2f); yield return Fight(J.ground, J.back, J.hunt[0]); if (!won_) { Say(1, "거기서 죽는 사람 처음 봤다."); yield return new WaitForSeconds(1.2f); }
        for (int k = 0; k < 3; k++) { yield return Fight(J.ground, J.back, J.boss); if (won_) { yield return Stamp(true); break; } lost++; Say(1, k == 0 ? "순서 외우면 쉬운데. 나는 만들었으니까 알지." : "불쌍하니까 하트 두 개 더 준다."); if (k > 0) G.armor += 2; yield return new WaitForSeconds(1.4f); }
        score[0] = won_ ? 1 : 0; score[1] = won_ ? 0 : 1; yield return Bye(); GongGi.Guest(false);
    }
    public static int testDay = -1; void Jump(int d) { GongGi.New(0); GongGi.Forget(); var g = G; g.day = d; g.met = d > 0; g.level = 1 + d * 2; g.gold = 5 + d * 8; g.armor = d / 3; g.face = new[] { new[] { 0, 1, 1, 2, 2, 3 }, new[] { 0, 1, 2, 2, 3, 4 }, new[] { 0, 2, 2, 3, 4, 21 }, new[] { 0, 3, 3, 4, 5, 20 }, new[] { 1, 3, 4, 5, 6, 23 }, new[] { 2, 4, 5, 6, 7, 20 }, new[] { 3, 5, 6, 7, 8, 24 } }[d]; g.own = d == 0 ? 1 : (1 << (d + 2)) - 1; g.wp = d == 0 ? 0 : testArm >= 0 ? testArm : d + 1; if (testArm > 0) g.own |= 1 << testArm; g.job = d > 2 ? 1 + d % 3 : 0; if (d > 0) g.drawn = true; foreach (int k in T_.Length > 16 && T_[16] > 0 ? System.Linq.Enumerable.Range((int)T_[16] - 1, 8).ToArray() : new[] { 15, 4, 11, 6, 1, 16 }) if (k < 22) Purse.Give(k, 1); } public static int testArm = -1;

    // ── 하루 ──
    IEnumerator Day()
    {
        visits = 4; lost = 0; pity = false; if (G.debt > 0) yield return Owe(); Say(1, G.day == 0 ? "이게 마왕이다. 레벨 천." : J.hello); yield return new WaitForSeconds(1.5f); if (!G.drawn) { yield return DrawMe(); yield return Done("draw"); } if (G.day == 0) Say(1, J.hello);
        while (true)
        {
            yield return Map(); string s = where; if (s == "사냥터") { visits--; yield return Fight(J.ground, J.back, J.hunt[Random.Range(0, J.hunt.Length)]); if (won_) { G.gold += 2 + G.day * 2; yield return Stamp(false); yield return Exp(1); yield return Done("hunt"); } else { Say(1, "사냥터에서 죽냐.", "거기서 죽는 사람 처음 봤다."); yield return new WaitForSeconds(1.2f); } }
            else if (s == "광산") { visits--; yield return Mine_dig(); } else if (s == "미로") { visits--; yield return Maze(); if (escaped) { yield return Exp(1); yield return Done("maze"); } } else if (s == "무기점") yield return Store(); else if (s == "캐쉬샵") yield return Cash(); else if (s == "직업") { yield return Job(); if (G.job > 0) yield return Done("job"); }
            else if (s == "대장") { yield return Boss(); if (won_) break; }
            GongGi.Save();
        }
        string tip = J.tip; yield return Done("boss"); yield return Exp(2); G.day++; G.quest = 0; G.clear = Nal.Now; G.key = 0; G.met = true; GongGi.Save(); if (G.day < GongGi.Days) { Say(1, tip); yield return new WaitForSeconds(1.8f); } else yield return Ended();
    }
    IEnumerator Boss()
    {
        if (G.day == 1) { yield return Gate(); if (passed) { won_ = true; yield break; } } var fs = J.floors ?? new[] { J.boss }; while (true)
        {
            yield return Fight(J.ground, J.back, fs); if (won_) { yield return Stamp(true); yield break; } lost++; string left_ = foe != null ? $"{foe.name} 피 {foe.hp} 남았었다." : ""; Say(1, foe != null && foe.hp <= 6 ? "와 진짜 한 대 남았었는데." : left_ + " 아깝다.", "내 괴물 세지?", "그 공격 맨날 맞네.", "순서 외우면 쉬운데. 나는 만들었으니까 알지."); talk.Hint("E", "다시 붙기", "R", "지도로"); now = "다시"; while (!Pad.Use && !Pad.Sneak) yield return null; bool map = Pad.Sneak && !Pad.Use; now = ""; talk.Hint(); if (map) { won_ = false; yield break; }
            if (lost % 3 == 0 && !pity) { Say(1, "불쌍하니까 하트 두 개 더 줄까?"); talk.Hint("E", "받기", "R", "됐거든"); now = "다시"; yield return null; while (!Pad.Use && !Pad.Sneak) yield return null; now = ""; talk.Hint(); if (Pad.Use) { pity = true; G.armor += 2; Say(1, "크크 받았다."); } else { Say(0, "됐거든?"); yield return new WaitForSeconds(.6f); } yield return new WaitForSeconds(.5f); }
        }
    }
    // 문지기. 과자를 주면 그냥 지나감. 그 대신 도장은 없음
    bool passed; IEnumerator Gate()
    {
        passed = false; yield return Flip(() => { var g = Draw_("guard", new Vector2(0, -.02f), .115f); g.Up(.8f); Word("먹을 거 내놔", new Vector2(0, .106f), .13f, Lead); }); Say(1, "못 지나간다. 먹을 거 내놔라."); Clear_(); Place("sword", "싸우기", new Vector2(-.115f, -.03f), .062f, "싸우기", "이기면 도장"); Place("coin", "과자 주기", new Vector2(.115f, -.03f), .062f, "과자 주고 지나가기", "도장은 못 받음"); where = "문지기"; yield return Choose("고르기"); int k = picked; Clear_(); if (k == 0) yield break; yield return Goods_("문지기한테 뭐 줄까", true); if (gave < 0) { Say(1, "빈손이네. 그럼 싸워야지."); yield return new WaitForSeconds(1.2f); yield break; } Say(1, "음. 맛있다. 지나가라."); yield return Done("give"); passed = true; yield return new WaitForSeconds(1.2f);
    }

    // 선생님 도장. 안 맞을수록 좋은 것
    IEnumerator Stamp(bool boss)
    {
        int g = hurt == 0 ? 3 : hurt <= 2 ? 2 : 1; if (!boss) { if (g == 3) { hud.Big("한 대도 안 맞음", 1.1f, Gold); Ink_(0); G.gold += 3; yield return new WaitForSeconds(.8f); } yield break; }
        yield return new WaitForSeconds(.4f); int d = Mathf.Min(G.day, 6); bool best = g > G.stamp[d]; G.stamp[d] = Mathf.Max(g, G.stamp[d]); Read_(.5f); foreach (var x in all) { x.standTo = 0; x.fadeTo = Mathf.Min(x.fadeTo, .35f); } groundTo = 0; yield return new WaitForSeconds(.5f); var s = Draw_("stamp", new Vector2(.02f, -.075f), .150f); s.still = true; s.roll = -12; s.mix = s.mixTo = 1; s.punch = 2.2f; if (g < 3) { s.fade = s.fadeTo = .0f; var t = Word(g == 2 ? "잘했음" : "노력 바람", new Vector2(.02f, .0f), .30f, Red); t.transform.localRotation *= Quaternion.Euler(0, 0, 8); } Snd("kung", .8f, 1.3f); cam.Shake(.35f); last = $"{J.name} {(g == 3 ? "참 잘했음" : g == 2 ? "잘했음" : "노력 바람")}, 맞은 것 {hurt}"; if (g == 3) { Snd("win", .7f); Say(1, "한 대도 안 맞았어?", "너 연습했지."); } else Say(1, g == 2 ? "좀 하네." : "겨우 이겼네."); yield return new WaitForSeconds(1.7f); if (best && g < 3) Say(1, "한 대도 안 맞으면 도장 큰 거 찍어 준다."); yield return new WaitForSeconds(.5f);
    }

    // ── 레벨 ── 하루에 오를 수 있는 데까지만. 오르면 연필 면 하나를 깎아서 고쳐 씀
    int Most => 3 + G.day * 2; int Need => 1 + G.level / 4; IEnumerator Exp(int n) { if (G.level >= Most) { if (Random.value < .4f) Say(1, $"오늘은 레벨 {Most}까지다."); yield break; } G.exp += n; while (G.exp >= Need && G.level < Most) { G.exp -= Need; G.level++; yield return Level(); } GongGi.Save(); }
    IEnumerator Level()
    {
        phase = "레벨"; where = "레벨"; int hi = 2 + G.level / 2; var pool = new List<int> { GongGi.Heart, GongGi.Guard, GongGi.Fire, GongGi.Ink, GongGi.Twice }; var card = new List<int> { Mathf.Min(9, hi + Random.Range(0, 2)) }; while (card.Count < 3) { int c = Random.value < .6f ? pool[Random.Range(0, pool.Count)] : Mathf.Clamp(hi + Random.Range(-1, 3), 2, 9); if (!card.Contains(c)) card.Add(c); }
        yield return Flip(() => { Word($"레벨 {G.level}!", new Vector2(0, .095f), .26f, Red); Word("새로 쓸 것 하나", new Vector2(0, .063f), .10f, Lead); }); Snd("win", .4f, 1.4f); hud.Big("레벨 업!", 1, Gold); Clear_(); for (int i = 0; i < 3; i++) { var s = Card_(GongGi.Face(card[i]), new Vector2(-.095f + i * .095f, .005f), .030f, .20f, "연필에 쓸 것", GongGi.Does(card[i])); } yield return Choose("고르기"); int got = card[picked]; Clear_();
        yield return Flip(() => { Word($"어디를 깎을까", new Vector2(0, .085f), .15f, Lead); Word("고친 면은 없어짐", new Vector2(0, .060f), .085f, Lead); }); for (int i = 0; i < 6; i++) Card_(GongGi.Face(G.face[i]), new Vector2(-.135f + i * .054f, .005f), .022f, .13f, GongGi.Face(G.face[i]) + " 깎고 " + GongGi.Face(got), GongGi.Does(got)); where = "깎기"; yield return Choose("깎기"); int f = picked; Snd("scrape", .6f, 1.6f); var t = spots[f].t; for (float x = 0; x < .5f; x += Time.deltaTime) { over.Line(spots[f].p + Random.insideUnitCircle * .014f, spots[f].p + Random.insideUnitCircle * .014f, .0016f, new Color32(210, 170, 90, 255), .8f, true); if (Random.value < .2f) Snd("sagak", .4f, 1.5f); yield return null; } G.face[f] = got; over.Wipe(); Text(t, GongGi.Face(got)); t.color = Red; Snd("ting", .6f, 1.3f); GongGi.Save(); yield return new WaitForSeconds(.6f); Clear_();
    }
    Spot Card_(string w, Vector2 p, float r, float size, string a, string b) { var s = new Spot { p = p, r = r, a = a, b = b, t = Word(w, p, w.Length > 1 ? size * .62f : size, Lead) }; for (int i = 0; i < 4; i++) { Vector2 C(int k) => p + new Vector2(k is 1 or 2 ? r : -r, k is 2 or 3 ? r : -r); page_.Line(C(i) + Random.insideUnitCircle * .001f, C((i + 1) % 4) + Random.insideUnitCircle * .001f, .0011f, Lead, .85f, true); } spots.Add(s); return s; }

    // ── 오늘 건 다 함 ── 도장 모은 것. 앞 장에 다시 붙어서 도장을 고쳐 받거나 다음 날로 넘어감
    IEnumerator Today()
    {
        where = "오늘"; phase = "오늘"; yield return Flip(() => { Word("오늘 건 끝", new Vector2(0, .100f), .19f, Red); for (int i = 0; i < 7; i++) { var p = new Vector2(-.105f + i % 4 * .070f, .045f - i / 4 * .062f); if (i < G.day) { var s = Place(Make(Jangs[i].boss).art, new[] { "", "노력 바람", "잘했음", "참 잘했음" }[G.stamp[i]], p, .046f, Jangs[i].name, G.stamp[i] == 3 ? "도장 다 받음. 또 붙기" : "다시 붙어서 도장 받기"); if (G.stamp[i] == 3) s.t.color = Red; } else { var l = Place("lock", $"{i + 1}장", p, .036f, "아직", "", true); } } Place(null, "다음 날", new Vector2(.105f, -.100f), .05f, "다음 날", "하루 지나서 이어 하기").t.fontSize = .13f; }); Say(1, "오늘 건 다 했잖아. 내일 또 그려 온다.", "내일 거 아직 안 그렸다."); yield return Choose("고르기"); int k = picked; bool next = spots[k].a == "다음 날"; Clear_();
        if (next) { son.Hide(); phase = "다음 날"; yield return Nal.Sleep(() => { Wash(); Cover(); Bed(); }); hud.Big("다음 날", 1.2f, Cream); yield return new WaitForSeconds(.8f); yield break; }
        int was = G.day; G.day = k; int h0 = G.stamp[k]; yield return Fight(Jangs[k].ground, Jangs[k].back, Jangs[k].floors ?? new[] { Jangs[k].boss }); if (won_) yield return Stamp(true); else { Say(1, "이겼던 애한테 지냐.", "한 번 이겼다고 봐준 거 아니다."); yield return new WaitForSeconds(1.3f); } G.day = was; GongGi.Save();
    }
    IEnumerator Ended()
    {
        where = "끝"; yield return Flip(() => { var k = Draw_("king2", new Vector2(.02f, -.05f), .13f); k.fade = k.fadeTo = .45f; var m = Draw_("나", new Vector2(-.095f, -.075f), .085f); m.Up(.8f); Hold(m, GongGi.Now.art, .82f); Word(G.loop > 0 ? $"{G.loop + 1}탄 끝" : "마왕 잡음", new Vector2(0, .095f), .24f, Red); }); hud.Big("마왕 잡음", 2, Gold); Snd("win", .8f); Say(1, "진짜 깼네. 2탄은 더 세게 그린다.", "마왕 그리는 데 이틀 걸렸는데."); yield return new WaitForSeconds(2.4f); talk.Hint("E", "2탄 하기", "Esc", "그만하기"); now = "다시"; while (!Pad.Use) yield return null; now = ""; talk.Hint(); GongGi.New(G.loop + 1); G.clear = -1; Say(1, "2탄이다. 레벨 일부터."); yield return new WaitForSeconds(1.2f);
    }
    IEnumerator Bye() { phase = "덮기"; son.Hide(); talk.Hint(); yield return Flip(Cover); Eye(false); cam.To(new Vector3(.02f, .56f, -1.50f), new Vector3(0, .24f, 0), 39, .5f); me.Face(2); him.Face(2); me.See(him.Head.position); him.See(me.Head.position); yield return new WaitForSeconds(1.2f); }
    protected override void Wipe() { StopAllCoroutines(); GongGi.Guest(false); now = where = ""; pace = 1; if (toy) Destroy(toy.gameObject); if (chair0) chair0.localPosition = c0; hud.Tag(); him.reachW = 0; if (sheet) sheet.gameObject.SetActive(false); buls.Clear(); zones.Clear(); penAt = null; special_ = default; fading = false; if (pity) G.armor = Mathf.Max(0, G.armor - 2); pity = false; if (G.day < 7 && G.drawn) GongGi.Save(); if (ny) ny.Stop(); Bed(); Mine_(); Cover(); Clear_(); }
}
