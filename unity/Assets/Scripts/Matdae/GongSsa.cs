using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

// 공책 RPG의 싸움. 내 차례에는 대왕연필을 손으로 밀어 굴리고(나온 면만큼 때림, 멎기 전에 한 번 불 수 있음), 닿는 순간 눌러서 더 세게
// 괴물 차례에는 낙서가 종이 위로 덤빔. 마우스로 비키고, 왼쪽 단추로 쳐내고(빨간 건 못 쳐냄), 오른쪽 단추로 뜀. 괴물마다 하는 순서가 정해져 있어서 보다 보면 외워짐
public partial class Gongchaek
{
    // t 던지기, f 엇박 던지기, r 굴러오기, s 날아오기, c 위에서 떨구기, w 물결, W 엇박 물결, n 비, l 줄 긋기, g 벽, b 폭탄, p 볼펜으로 쫓아오기
    class Foe { public string name, art, amo = "crumb"; public int hp, max; public float size = .08f, tempo = 1; public string[] seq, mad; public Color? hue; public Nak d; public TextMeshPro t; public int n, burn; public bool slow, angry; public Vector2 at; }
    static Foe F(string name, string art, int hp, float size, string seq, string mad = "", string amo = "crumb", float tempo = 1, Color? hue = null) => new Foe { hue = hue, name = name, art = art, hp = hp, max = hp, size = size, seq = seq.Split(' '), mad = (mad == "" ? seq : mad).Split(' '), amo = amo, tempo = tempo };
    static readonly Color Bul_ = new Color(.90f, .12f, .10f), Kkam = new Color(.10f, .09f, .14f), Geum = new Color(1, .80f, .10f);
    static Foe Make(string n) => n switch
    {
        "금 지우개똥" => F("금 지우개똥", "ddong", 14, .066f, "r s", "rs", hue: Geum), "빨간 박쥐" => F("빨간 박쥐", "bat", 62, .076f, "ss st", "sst ns", "fire", .92f, Bul_), "까만 뼈다귀" => F("까만 뼈다귀", "bone", 84, .082f, "ft g", "fg tW", "crumb", .90f, Kkam), "불 지우개똥" => F("불 지우개똥", "ddong", 104, .078f, "rr n", "rW nr", "fire", .88f, Bul_),
        "가짜 나" => F("가짜 나", "나", 40 + GongGi.D.level * 6, .078f, "t s r", "fs W rt", "star", .90f, Kkam),
        "지우개똥" => F("지우개똥", "ddong", 8, .062f, "t r"), "왕지우개똥" => F("왕지우개똥", "ddong", 28, .098f, "c r tt", "rr cw tr", tempo: .95f), "박쥐" => F("박쥐", "bat", 14, .072f, "s ss", "sss st"), "실내화 귀신" => F("실내화 귀신", "sil", 38, .078f, "r w", "rW rr"),
        "문지기" => F("문지기", "guard", 66, .098f, "t f r", "fr lt W", "kong", .95f), "뼈다귀" => F("뼈다귀", "bone", 22, .076f, "f t", "ft tt", "crumb"), "뼈다귀 대장" => F("뼈다귀 대장", "bone", 104, .108f, "f g tw", "gf Wt p", "crumb", .92f),
        "식판대왕" => F("식판대왕", "tray", 150, .112f, "n tl g b", "nr lW p bf", "spoon", .90f), "숙제귀신" => F("숙제귀신", "suk", 128, .112f, "g l gn", "gl p Wg fb", "zero", .88f), "문지기 형" => F("문지기 형", "guard", 230, .114f, "fr lw bt", "rrf Wl p gb", "kong", .84f),
        "마왕" => F("마왕", "king", 150, .112f, "t l wr b", "fw lr gt", "fire", .84f), _ => F("진짜 마왕", "king2", 220, .128f, "lf Wr p gn", "pf lW rrb gl nWf", "fire", .78f)
    };
    int hp, ink, guard, hurt, streak; bool wingUsed; Nak hero; Foe foe; Vector2 q, qv; float up, upV, inv, swing = -1, rest_; readonly List<Nak> hearts = new List<Nak>(), inks = new List<Nak>(); const int InkMax = 5; int Cap => Mathf.Min(13, 3 + G.armor + G.st[1] + GongGi.W.heart + GongGi.M.heart); int Atk => GongGi.Him(GongGi.Now) + G.st[0] + GongGi.M.him; int InkFrom => Mathf.Min(InkMax, G.st[2] + GongGi.M.ink);
    // 두 번째 기술. 굴리기 전에 씀
    bool gihap, tto, eolda, eolsi, botGi, heurim; bool Gi2Dwae => GongGi.Has2 && ink >= GongGi.Gi2Ink && !gihap && !tto && !eolda && !(G.job == 2 && eolsi) && !(G.job == 3 && guard > 2) && foe != null && where != "광산";
    static readonly Vector2 Home = new Vector2(-.015f, -.072f), Far_ = new Vector2(.005f, .058f);

    void Lives() { while (hearts.Count < Cap + guard) hearts.Add(null); for (int i = 0; i < hearts.Count; i++) { bool g = i >= Cap; if (hearts[i] == null || !hearts[i].t) { hearts[i] = Draw_(g ? "shield" : "heart", new Vector2(-.160f + i % 7 * .0155f, -.1195f + i / 7 * .0150f), .0150f); hearts[i].mix = hearts[i].mixTo = 1; } var x = hearts[i]; float to = g ? (i - Cap < guard ? 1 : 0) : i < hp ? 1 : .16f; if (x.fadeTo > to) x.punch = 1.4f; x.fadeTo = to; } for (int i = 0; i < InkMax; i++) { if (inks.Count <= i) inks.Add(null); if (inks[i] == null || !inks[i].t) { inks[i] = Draw_("drop", new Vector2(.158f - i * .0145f, -.1195f), .0145f); inks[i].mix = inks[i].mixTo = 1; } float to = i < ink ? 1 : .16f; if (inks[i].fadeTo < to) inks[i].punch = 1.4f; inks[i].fadeTo = to; } }
    void Ink_(int d) { int was = ink; ink = Mathf.Clamp(ink + d, 0, InkMax); if (ink > was) Snd("ting", .35f, 1.2f + ink * .12f); Lives(); }

    IEnumerator Fight(int gr, string[] back, params string[] who)
    {
        phase = "싸움"; him.Go(Lap, 1.6f); hp = rog && rogHp > 0 ? Mathf.Min(Cap, rogHp) : Cap; ink = InkFrom; if (G.item[2] > 0 && ink < InkMax) { G.item[2]--; ink = InkMax; } gihap = tto = eolda = eolsi = false; hurt = 0; guard = GongGi.M.mak; wingUsed = false; float began = Time.time; rolls = closes = parry = 0; yield return Flip(() => { hearts.Clear(); inks.Clear(); }); Low(.7f); Ground(gr); Snd("sagak", .5f, .8f); var pos = new[] { new Vector2(-.135f, .100f), new Vector2(.135f, .104f), new Vector2(-.070f, .114f), new Vector2(.080f, .112f) }; for (int i = 0; i < back.Length; i++) { var b = Draw_(back[i], pos[i % 4] + new Vector2(0, i > 3 ? -.03f : 0), i < 2 ? .115f : .085f); b.standTo = 0; StartCoroutine(After(.35f + i * .13f, () => { if (!b.t) return; b.Up(); b.sqV = 8; Snd("fold", .35f, 1.2f + Random.value * .4f); })); }
        hero = Me(Home, .062f); yield return new WaitForSeconds(.45f); hero.Up(); Snd("fold", .5f, 1.4f); q = Home; Lives(); won_ = false; bool again = who.Contains(J.boss) && (lost > 0 || where == "오늘");
        for (int w = 0; w < who.Length && hp > 0; w++)
        {
            foe = Make(who[w]); foe.hp = foe.max = weak ? 1 : Mathf.RoundToInt(foe.max * (1 + .5f * G.loop)) + G.loop * (foe.size > .095f ? 260 : 110); foe.at = Far_; foe.d = Draw_(foe.art, foe.at, foe.size); foe.d.seed = 3; Hue_(foe.d, foe.hue); if (foe.art == "나") { foe.d.flip = -1; Hold(foe.d, GongGi.Now.art, .82f).roll = -24; } Malhae(1, w == 0 && again ? "또붙음" : "나옴 " + foe.name, true); yield return Born(foe.d, .55f); foe.t = Word("", foe.at + new Vector2(0, .004f), .13f, new Color32(190, 30, 36, 255), false, .94f, foe.size + .012f); Tag_(foe.t, .042f, .0175f); Hp_(); if (w == 0) yield return Law(); else law = 0; if (foe.size > .1f) { cam.Shake(.25f); Snd("kung", .6f, .8f); yield return new WaitForSeconds(.3f); }
            while (foe.hp > 0 && hp > 0)
            {
                yield return Mine(); if (foe.hp <= 0) break; if (foe.burn > 0) { foe.burn--; yield return new WaitForSeconds(.15f); Pop("fire", foe.at + new Vector2(.02f, -.004f), 0, .045f, .5f); Deal(2, false); Snd("blow", .4f, 1.2f); yield return new WaitForSeconds(.35f); if (foe.hp <= 0) break; } yield return Rage(); if (eolda) { eolda = false; Snd("ting", .4f, .6f); foe.d.leanV += 5; yield return new WaitForSeconds(.7f); foe.d.hold = 0; Hue_(foe.d, foe.hue); Pop("poof", foe.at, 0, .05f, .25f); } else { eolsi = false; yield return His(); } if (hp <= 0 && G.item[0] > 0) { G.item[0]--; hp = 2; Malhae(1, "부활", true); Pop("potion", q + new Vector2(.03f, 0), 0, .05f, .9f); hud.Big("부활!", 1, Gold); Snd("yay", .6f); hero.standTo = 1; hero.roll = 0; Lives(); yield return new WaitForSeconds(.8f); }
            }
            if (foe.hp <= 0) yield return Fall(); if (w < who.Length - 1 && hp > 0 && hp < Cap) { hp = Mathf.Min(Cap, hp + 3); Lives(); Pop("heart", hero.p, hero.size + .01f, .030f, .7f); Snd("ting", .6f, 1.2f); yield return new WaitForSeconds(.4f); }
        }
        won_ = hp > 0; last = $"싸움 {G.day + 1}장 {foe.name} {(won_ ? "이김" : $"짐(피 {foe.hp}/{foe.max} 남음)")} {Time.time - began:0}초 굴림 {rolls} 맞음 {hurt}/{Cap} 쳐냄 {parry} 아슬 {closes} 무기 {GongGi.Now.name} 레벨 {G.level}"; Bogo(last + $" {GongGi.Job} 힘 {Atk} 돈 {Uk(G.gold)} 옷 {G.wear} 모자 {G.hat} 연필 {string.Join(" ", G.face)}"); if (won_) { hero.leanTo = 0; StartCoroutine(Joy(3)); Snd("win", .6f, 1.1f); yield return new WaitForSeconds(.9f); } else { yield return new WaitForSeconds(.4f); } him.Go(Wide, 1.6f); phase = "";
    }
    int rolls, parry; bool won_; void Hp_() { if (foe.t) { Text(foe.t, foe.hp > 0 ? "피 " + foe.hp : "끝"); foe.t.transform.localPosition = At(foe.at + new Vector2(0, .004f), foe.size * 1.0f + .012f + foe.d.high); } }
    IEnumerator Joy(int n) { for (int i = 0; i < n; i++) { for (float t = 0; t < .28f; t += Time.deltaTime) { float u = t / .28f; if (hero == null) yield break; hero.high = .11f * u * (1 - u); yield return null; } hero.high = 0; hero.sqV -= 6; Snd("press", .3f, 1.5f); } }
    IEnumerator Fall()
    {
        Snd("ttakbig", .5f, .9f); foe.d.sqV -= 10; if (foe.t) Unword(foe.t); foe.d.standTo = 0; foe.d.mixTo = 0; yield return new WaitForSeconds(.25f); foe.d.fadeTo = .5f; fading = false; var c = foe.at + new Vector2(0, foe.size * .5f); float r = foe.size * .42f; for (int k = 0; k < 2; k++) { Vector2 a = c + new Vector2(k == 0 ? -r : r, r), b = c + new Vector2(k == 0 ? r : -r, -r); Snd("sagak", .6f, 1.2f); for (float t = 0; t < .13f; t += Time.deltaTime) { over.Line(a, Vector2.Lerp(a, b, t / .13f), .0022f, Red, .95f); Pen_(Vector2.Lerp(a, b, t / .13f)); yield return null; } over.Line(a, b, .0022f, Red, .95f); } StartCoroutine(Let(him)); Bed(); yield return new WaitForSeconds(.35f); fading = true; foe.d.Out(2); yield return new WaitForSeconds(.3f);
    }
    IEnumerator Rage() { if (foe.angry || foe.hp > foe.max / 2 || foe.max < 18) yield break; foe.angry = true; foe.n = 0; foe.d.flash = 1; foe.d.tone = new Color(.95f, .2f, .15f); foe.d.punch = 1.4f; foe.d.sqV += 12; cam.Shake(.4f); Snd("roar", .5f, 1.3f); Malhae(1, "화남 " + foe.name, true); yield return new WaitForSeconds(.75f); }

    // ── 덕배가 그때그때 정하는 규칙 ── 싫으면 우기기. 반은 통하고 반은 괴물 피가 늘어남
    int law; static int beop; IEnumerator Law()
    {
        law = 0; lastFace = -1; if (beop == 0) { if (G.day == 0 && !G.met) yield break; if (Random.value < .35f) yield break; } law = beop > 0 ? beop : Random.Range(1, 5); for (float w = 0; w < 1.3f && Talking(1); w += Time.deltaTime) yield return null; Malhae(1, "규칙" + law, true); hud.Tag("규칙", new[] { "", "꽝이면 하트 하나 깎임", "홀수는 반만", "연달아 같은 숫자면 세 배", "제일 큰 거 나오면 한 번 더" }[law]); if (law > 2) { yield return new WaitForSeconds(1.5f); yield break; }
        talk.Hint("R", "우기기", "왼쪽 단추", "그냥 하기"); now = "규칙"; bool armed = false; for (float t = 0; t < 4; t += Time.deltaTime) { if (!Held) armed = true; if (armed && Click) break; if (Pad.Sneak) { Malhae(0, "우기기", true); Snd("tuk", .4f); yield return new WaitForSeconds(.9f); if (Random.value < .5f) { law = 0; hud.Tag(); Malhae(1, "우기기통함", true); } else { foe.hp += 4; foe.max += 4; Hp_(); foe.d.punch = 1; Malhae(1, "우기기안통함", true); } yield return new WaitForSeconds(1); break; } yield return null; }
        now = ""; talk.Hint();
    }

    // ── 내 차례 ──
    const float DR = .0106f, RR = .0101f; float ang, px_; int face_; int lastFace = -1;
    void Dice_(float x, float u) { float m = Mathf.Repeat(ang + 30, 60) - 30; dice.localPosition = At(new Vector2(u, x), DR * Mathf.Cos((30 - Mathf.Abs(m)) * Mathf.Deg2Rad)); dice.localRotation = Quaternion.Euler(0, 0, -ang); }
    void Label() { for (int k = 0; k < 6; k++) { var s = GongGi.Face(G.face[k]); var x = diceTxt[k].GetComponent<TextMeshPro>(); Text(x, s); x.alpha = 1; } }      // 한 면에 하나만. 세 번씩 적었더니 늘 같은 숫자만 나오는 연필로 보였음
    IEnumerator Roll_()
    {
        // 누르면 손가락 밑에 연필이 붙음. 민 만큼 구르고, 놓을 때 빠르기 그대로 굴러감. 멎기 전에 한 번 불 수 있음
        phase = "굴리기"; rolls++; pencil.localPosition = new Vector3(-.05f, .0040f, -.222f); pencil.localRotation = Quaternion.Euler(0, 8, 90); Label(); Near_(.3f); float x = -.088f, u = 0; ang = Random.Range(0, 6) * 60 + 0; var son0 = 1f; bool blown = false; while (true)
        {
            now = "굴리기"; bw = ""; if (G.own == 1 && ink < InkMax && !Gi2Dwae) talk.Hint("왼쪽 단추", "누른 채 위로 밀기"); else Allim(); x = -.088f; bool held = false; var path = new Queue<(float t, float d)>(); float v = 0, a1 = ang; bool armed = false;
            while (true)
            {
                float dt = Time.deltaTime; var m = Slide2(new Vector2(x, -u), Top, Pad.Stroke()); if (!Held) armed = true; bool on = armed && Held; if (Peek(dt)) { } if (!on && !held) { u = Mathf.Clamp(u - m.y, -.06f, .06f); x = Mathf.Clamp(x + m.x * .15f, -.096f, -.080f); int w = Pad.Wheel; if (w != 0) Swap(w); if (ink >= InkMax && Pad.Use) { special = true; son.Hide(); yield break; } if (Gi2Dwae && (Pad.Undo || botGi)) { botGi = false; Gisul2(); Allim(); } }
                else if (on) { held = true; float d = m.x; x += d; ang += d / RR * Mathf.Rad2Deg; path.Enqueue((Real.Now, d)); while (Real.Now - path.Peek().t > .05f) path.Dequeue(); Tick_(); x = Mathf.Max(-.105f, x); }
                Dice_(x, u); son0 = Mathf.MoveTowards(son0, 0, dt * 5); var tip = At(new Vector2(u, x), DR * 1.95f) + new Vector3(-.10f, .05f, 0) * son0; son.Put(W(tip + (on ? Vector3.zero : new Vector3(-.004f, .006f, 0))), stage.TransformDirection(new Vector3(1, 0, .16f)), Son.Flat, 0, 16, Son.Flat);
                if (held && (!on || x > .015f)) { float s = 0, T = Mathf.Max(.02f, Real.Now - path.Peek().t); foreach (var p in path) s += p.d; v = s / T; break; } yield return null;
            }
            // 손을 떠남
            now = "구르는 중"; talk.Hint("왼쪽 단추", "후 불기"); float a0 = ang, calm = 0; Snd("jjuk", .2f, 1.4f); bool hitEdge = false; v = Mathf.Clamp(v, -.4f, 2.6f); float hand = 1, run = 0; while (true)
            {
                float dt = Time.deltaTime; int n = Mathf.Max(1, Mathf.CeilToInt(dt / .002f)); float h = dt / n; for (int i = 0; i < n; i++) { float wob = -.60f * Mathf.Sin(ang * 6 * Mathf.Deg2Rad); float drag = Mathf.Abs(v) < .10f ? 5.5f * v : Mathf.Sign(v) * 1.55f; v += (wob - drag) * h; x += v * h; ang += v * h / RR * Mathf.Rad2Deg; if (x > .104f && v > 0) { v *= -.42f; x = .104f; hitEdge = true; Snd("tak", .7f, 1.3f); cam.Shake(.08f); } if (x < -.108f && v < 0) { v *= -.35f; x = -.108f; Snd("tok", .4f); } if ((x >= .1039f || x <= -.1079f) && Mathf.Abs(v) < .03f) ang = Mathf.MoveTowards(ang, Mathf.Round(ang / 60) * 60, 300 * h); } run += dt; Tick_(); Dice_(x, u); hand += dt * 5; if (hand < 2) son.Put(W(At(new Vector2(u, Mathf.Min(x, -.02f)), DR * 2 + .03f * (hand - 1)) + Vector3.left * .10f * (hand - 1)), stage.TransformDirection(new Vector3(1, 0, .16f)), Son.Flat, 0, 16, Son.Flat); else son.Hide();
                bool still = Mathf.Abs(v) < .008f && Mathf.Abs(Mathf.Sin(ang * 3 * Mathf.Deg2Rad)) < .12f; calm = still ? calm + dt : 0; if (!blown && (Mathf.Abs(v) < .185f) && (now = "불기") != "" && Click) { blown = true; v += .156f; Snd("soom", .5f, 1.5f); Snd("blow", .25f, 1.7f); cam.Punch(.2f); calm = 0; if (Random.value < .35f) Malhae(1, "불지마"); talk.Hint(); } if (calm > (blown ? .22f : .62f) || run > 5) break; yield return null;      /* 벽에 기대면 미끄러져 바로 누움. 그래도 안 멎으면 5초에 끊음 */
            }
            now = ""; talk.Hint(); float turned = Mathf.Abs(ang - a0) < 150 ? 0 : Mathf.Abs(ang - a1);      /* 밀기 시작할 때부터 셈. 놓고 나서 반 바퀴도 안 구르면 면을 골라 놓은 것 */
            ang = Mathf.Round(ang / 60) * 60; Dice_(x, u); if (turned < 300 && !hitEdge) { Snd("aww", .3f); Malhae(1, "무효굴림", true); yield return new WaitForSeconds(.7f); continue; } break;
        }
        int up_ = ((Mathf.RoundToInt(ang / 60) % 6) + 6) % 6; face_ = G.face[up_]; for (int k = 0; k < 6; k++) if (k != up_) diceTxt[k].GetComponent<TextMeshPro>().alpha = .22f; var top = At(new Vector2(u, x)); Snd(face_ == 0 ? "aww" : "ting", .5f, face_ == 0 ? 1 : 1 + .06f * Mathf.Min(9, face_)); cam.Punch(.4f); { var p0 = dice.localPosition; var p1 = At(new Vector2(u, Mathf.Min(x, -.030f))) + Vector3.up * .060f; for (float t = 0; t < .62f; t += Time.deltaTime) { float k = Mathf.SmoothStep(0, 1, t / .20f); dice.localPosition = Vector3.Lerp(p0, p1, k); dice.localRotation = Quaternion.Euler(0, 0, -ang + 46 * k); yield return null; } } StartCoroutine(Away(x, u));      // 나온 면이 보이게 눈앞으로 듦
    }
    void Allim() { var h = new List<string> { "왼쪽 단추", "누른 채 위로 밀기" }; if (Gi2Dwae) { h.Add("오른쪽 단추"); h.Add(GongGi.Gi2[G.job]); } if (ink >= InkMax) { h.Add("E"); h.Add(GongGi.Gi1[G.job]); } if (h.Count < 6 && G.own != 1) { h.Add("휠"); h.Add("무기"); } talk.Hint(h.ToArray()); }
    // 기합은 숫자 두 배, 연속 쏘기는 한 번 더 굴림, 얼음은 괴물이 한 번 쉼, 숨기는 두 대 막음
    void Gisul2()
    {
        Ink_(-GongGi.Gi2Ink); hud.Big(GongGi.Gi2[G.job] + "!", .8f, Gold); if (hero != null) { hero.sqV += 12; hero.punch = .8f; } if (G.job == 1) { gihap = true; Snd("roar", .4f, 1.7f); for (int i = 0; i < 4; i++) Pop("bolt", q + Random.insideUnitCircle * .03f, Random.Range(0, .05f), .026f, .4f); } else if (G.job == 4) { tto = true; Snd("zip", .6f, 1.2f); Pop("star", q, .06f, .03f, .5f); } else if (G.job == 2) { eolda = eolsi = true; Snd("chak", .7f, 1.7f); foe.d.hold = .62f; foe.d.hue = new Color(.55f, .85f, 1); foe.d.sqV -= 9; for (int i = 0; i < 5; i++) Pop("star", foe.at + Random.insideUnitCircle * .03f, Random.Range(0, .07f), .024f, .5f); } else { guard += 2; Lives(); Snd("soom", .6f, 1.3f); for (int i = 0; i < 4; i++) Pop("poof", q + Random.insideUnitCircle * .02f, Random.Range(0, .04f), .04f, .45f); }
    }
    int ticked; void Tick_() { int k = Mathf.RoundToInt(ang / 60); if (k != ticked) { ticked = k; Snd("tak", .16f, Random.Range(1.5f, 1.8f)); } }
    IEnumerator Away(float x, float u) { var p0 = dice.localPosition; var r0 = dice.localRotation; for (float t = 0; t < .25f; t += Time.deltaTime) { float k = Mathf.SmoothStep(0, 1, t / .25f); dice.localPosition = Vector3.Lerp(p0, new Vector3(.045f, DR, .235f), k) + Vector3.up * .03f * Mathf.Sin(k * Mathf.PI); dice.localRotation = Quaternion.Slerp(r0, Quaternion.Euler(0, 74, 0), k); yield return null; } dice.localPosition = new Vector3(.045f, DR, .235f); dice.localRotation = Quaternion.Euler(0, 74, 0); }
    void Swap(int w) { for (int k = 0; k < GongGi.Arms.Length; k++) { G.wp = (G.wp + w + GongGi.Arms.Length) % GongGi.Arms.Length; if (GongGi.Own(G.wp)) break; } var m = GongGi.Now; hud.Tag(m.name, $"힘 {GongGi.Him(m)}. {m.does}"); Hold(hero, m.art, .82f).roll = -24; hero.arm.punch = 1; Snd("shut", .3f, 1.5f); }

    bool special; IEnumerator Mine()
    {
        special = false; if (hero.arm == null) Hold(hero, GongGi.Now.art, .82f).roll = -24; if (law == 3 && lastFace > 0) hud.Tag("방금 " + GongGi.Face(lastFace), "또 나오면 세 배"); yield return Roll_(); hud.Tag(); if (special) { yield return Color_(); yield break; }
        int f = face_; bool same = f == lastFace && f > 0; lastFace = f; int mul = 1; if (f == GongGi.Twice) { yield return Roll_(); if (special) { yield return Color_(); yield break; } f = face_; mul = 2; if (f == GongGi.Twice) f = 6; }
        if (f == GongGi.Heart) { hp = Mathf.Min(Cap, hp + 1); Lives(); } if (f == GongGi.Guard) { guard++; Lives(); } if (f == GongGi.Ink) Ink_(2); int n = GongGi.Hits(f); if (law == 2 && f < 20 && f % 2 == 1) n /= 2; if (law == 3 && same) { mul *= 3; hud.Big("세 배", .7f, Gold); } if (n > 0) n += Atk; if (gihap) { gihap = false; mul *= 2; } n *= mul;
        if (n <= 0) { Low(.35f); yield return new WaitForSeconds(.3f); hero.leanTo = .5f; yield return Dash(hero, q, q + new Vector2(.01f, .035f), .2f); hero.standTo = .25f; Snd("teok", .5f, 1.3f); if (law != 1) Malhae(1, "꽝"); yield return new WaitForSeconds(.4f); hero.standTo = 1; hero.leanTo = 0; yield return Dash(hero, hero.p, q, .2f); if (law == 1) { Malhae(1, "규칙벌", true); yield return new WaitForSeconds(.3f); Ouch(1, foe.at); yield return new WaitForSeconds(.4f); } yield break; }
        yield return Attack(n, f == GongGi.Fire); if (foe.hp > 0 && tto) { tto = false; yield return new WaitForSeconds(.2f); yield return Mine(); yield break; } if (foe.hp > 0 && law == 4 && f == G.face.Where(z => z < 20).DefaultIfEmpty(-1).Max()) { Malhae(1, "한번더", true); yield return new WaitForSeconds(.4f); yield return Mine(); }
    }
    IEnumerator Dash(Nak x, Vector2 a, Vector2 b, float sec, float hop = 0) { x.walk = 1.5f; for (float t = 0; t < sec; t += Time.deltaTime) { float u = t / sec; x.p = Vector2.Lerp(a, b, Mathf.SmoothStep(0, 1, u)); x.high = hop * 4 * u * (1 - u); yield return null; } x.p = b; x.high = 0; x.walk = 0; }

    // 닿는 순간 누르기. 무기마다 박자가 다름
    int beat; bool early; float want_; IEnumerator Beat(float sec, System.Action<float> f, float win = .085f) { now = "때리기"; want_ = Time.time + sec; bool armed = !Held, bad = false; beat = 0; float at = -1; for (float t = 0; t < sec + win * .75f; t += Time.deltaTime) { f(t / sec); if (!Held) armed = true; if (armed && Click && at < 0) { at = t; if (Mathf.Abs(t - sec) <= win) beat = 1; else bad = true; if (beat == 1 && t >= sec) break; } if (t >= sec && (beat == 1 || bad)) break; yield return null; } early = bad; now = ""; }
    IEnumerator Attack(int n, bool fire)
    {
        phase = "때리기"; var m = GongGi.Now; Low(.3f); talk.Hint(m.way == 3 ? "왼쪽 단추 꾹" : "왼쪽 단추", m.way == 3 ? "제때 놓기" : "제때 치기"); var a = hero.arm; bool range = m.way is 2 or 5 or >= 8; var front = foe.at + new Vector2(-.012f, -.040f); int good = 0; void Swing(float u) { a.roll = u < .72f ? Mathf.Lerp(-24, 62, Mathf.SmoothStep(0, 1, u / .72f)) : Mathf.Lerp(62, -118, Mathf.Pow((u - .72f) / .28f, 1.6f)); hero.leanTo = u < .72f ? -.22f : .34f; hero.high = .055f * Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI * .82f); }
        yield return new WaitForSeconds(.12f); if (!range) yield return Dash(hero, q, front + new Vector2(0, -.03f), .24f);
        if (m.way == 3)
        {
            // 도끼. 누르고 있으면 들어 올림. 날이 번쩍할 때 놓기
            now = "들기"; float t = 0, flashAt = Random.Range(.75f, 1.35f); bool lit = false, held = false; while (t < 2.4f) { t += Time.deltaTime; if (Held) held = true; a.roll = Mathf.Lerp(-24, 84, Mathf.Clamp01(t * 3)); hero.leanTo = -.3f; a.size = hero.size * (.82f + .22f * Mathf.Clamp01(t / flashAt)); if (!lit && t > flashAt) { lit = true; a.flash = 1; a.tone = Color.white; a.punch = 1; Snd("chak", .6f, 1.6f); } a.flash = lit && t < flashAt + .20f ? 1 : 0; if (held && !Held) break; yield return null; } good = held && t > flashAt - .02f && t < flashAt + .22f ? 1 : 0; now = ""; for (float s = 0; s < .11f; s += Time.deltaTime) { a.roll = Mathf.Lerp(84, -110, s / .11f); hero.leanTo = .4f; yield return null; } Strike(good > 0 ? n * 2 : Mathf.Max(1, n / 2), good > 0, true); yield return new WaitForSeconds(.35f);
        }
        else if (range)
        {
            int shots = m.way == 5 ? 5 : m.way == 9 ? 3 : m.way == 10 ? 2 : 1; int each = Mathf.Max(1, Mathf.CeilToInt(n * (shots == 5 ? .24f : shots == 3 ? .42f : shots == 2 ? .60f : 1))); float gan = shots == 5 ? .30f : shots > 1 ? .36f : .46f; hero.leanTo = -.1f; for (int i = 0; i < shots && foe.hp > 0; i++) { var b = Draw_(m.shot, q + new Vector2(.02f, .01f), .026f); b.Up().Now(); b.high = .026f; Vector2 s0 = b.p, s1 = foe.at + new Vector2(0, -.012f); a.punch = .8f; Snd(m.way == 5 ? "zip" : "hwik", .5f, 1.4f + i * .08f); hero.leanV -= 1.5f; yield return Beat(gan, u => { b.p = Vector2.LerpUnclamped(s0, s1, u); b.roll = m.shot == "bolt" ? 60 : m.shot == "fire" ? -70 : u * 720; b.high = .026f + .03f * Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI) * (m.way == 5 ? .2f : 1); }, m.way == 5 ? .075f : .085f); b.Out(20); good += beat; Strike(each + beat * ((shots > 1 ? 1 : 2) + (G.job == 4 ? shots > 2 ? 1 : 2 : 0)), beat > 0, i == shots - 1); if (beat > 0 && m.way == 11) Ink_(1); if (beat > 0 && m.way == 12) { hp = Mathf.Min(Cap, hp + 1); Lives(); Pop("heart", hero.p, hero.size + .01f, .022f, .6f); } if (m.way == 2 && beat > 0) { foe.slow = true; foe.d.tone = new Color(.6f, .85f, 1); foe.d.flash = 1; Snd("ting", .5f, .7f); } yield return new WaitForSeconds(shots > 1 && i < shots - 1 ? .03f : .3f); }
        }
        else
        {
            int k = m.way == 1 ? 2 : m.way == 7 ? 3 : 1; float each = k == 1 ? n : k == 2 ? n * .62f : n * .46f; for (int i = 0; i < k && foe.hp > 0; i++) { float T = i == 0 ? .50f : m.way == 7 && i == 2 ? .52f : .27f; if (i > 0) hero.flip = -hero.flip; yield return Dash(hero, hero.p, front, .05f); yield return Beat(T, Swing); good += beat; Strike(Mathf.Max(1, Mathf.RoundToInt(each)) + beat * (G.job == 1 ? 2 : 1), beat > 0, i == k - 1); if (beat > 0) { if (m.way == 4) { foe.burn = 3; Pop("fire", foe.at + new Vector2(-.02f, -.004f), 0, .05f, .6f); } if (m.way == 6) { hp = Mathf.Min(Cap, hp + 1); Lives(); Pop("heart", hero.p, hero.size + .01f, .022f, .6f); } } yield return new WaitForSeconds(i < k - 1 ? .02f : .22f); } hero.flip = 1;
        }
        if (fire) foe.burn = 3; if (good > 0) Ink_(G.job == 2 ? 2 : 1); else if (early && Random.value < .6f) Malhae(1, "일찍"); talk.Hint(); hero.leanTo = 0; a.roll = -24; a.size = hero.size * .82f; if (!range) { yield return Dash(hero, hero.p, q, .24f, .02f); hero.sqV -= 4; } phase = "싸움";
    }
    void Strike(int n, bool good, bool big) { var at = foe.at + new Vector2(Random.Range(-.014f, .014f), -.014f); Pop(good ? "kwang" : big ? "puk" : "tuk", at, foe.size * Random.Range(.3f, .55f), good ? .052f : .036f, .34f); Snd("ppeok", good ? .9f : .6f, good ? .85f : 1.2f); if (good) { Snd("ttakbig", .5f, 1.1f); Thud(.085f); cam.Punch(.6f); } cam.Shake(good ? .32f : .14f); Rumble(good ? .7f : .35f, .1f); foe.d.Hit(good ? 1.2f : .7f); Deal(n, good); }
    void Deal(int n, bool good) { foe.hp = Mathf.Max(0, foe.hp - n); foe.d.flash = 1; foe.d.tone = Color.white; foe.d.punch = .6f; Hp_(); var x = Word(n.ToString(), foe.at + new Vector2(Random.Range(.02f, .035f), -.02f), good ? .24f : .17f, good ? new Color32(236, 90, 20, 255) : new Color32(44, 42, 50, 255), false, .94f, foe.size * .7f); StartCoroutine(Rise_(x)); }
    IEnumerator Rise_(TextMeshPro x) { var p = x.transform.localPosition; for (float t = 0; t < .6f; t += Time.deltaTime) { if (!x) yield break; x.transform.localPosition = p + Vector3.up * .035f * Mathf.Sqrt(t / .6f); x.alpha = Mathf.Clamp01((.6f - t) * 5); yield return null; } Unword(x); }

    // ── 필살기 ── 큰 그림을 박박 칠한 만큼 셈
    Vector2 rubAt; float rubDone; bool[] rub_; int chil; IEnumerator Color_()
    {
        phase = "칠하기"; ink = 0; Lives(); foreach (var x in all) if (x != hero) { } var art = G.job == 2 ? "fire" : G.job == 3 ? "bomb" : G.job == 4 ? "star" : "bolt"; yield return Flip_(true); float S = .19f; var d = Draw_(art, new Vector2(0, -.105f), S); d.still = true; d.mix = 0; d.mixTo = 0; if (chil++ < 2 || Random.value < .4f) Malhae(1, "필살기", true); Read_(.3f); yield return new WaitForSeconds(.35f); talk.Hint("왼쪽 단추", "누른 채 칠하기"); const int N = 18; var mask = new Texture2D(64, 64, TextureFormat.R8, false) { wrapMode = TextureWrapMode.Clamp }; var mp = new Color32[64 * 64]; mask.SetPixels32(mp); mask.Apply(); var m = new Material(flatMat); m.SetTexture("_Rub", mask); special_ = (d, m); rub_ = new bool[N * N]; int got = 0; cur = new Vector2(0, -.02f); now = "칠하기"; Vector2 was = cur; float left = 3.2f; Bed();
        while (left > 0)
        {
            Move_(1.15f); Nib(Held); if (Held) { left -= Time.deltaTime; int n = Mathf.Max(1, (int)((cur - was).magnitude / .004f)); for (int i = 0; i <= n; i++) { var c = Vector2.Lerp(was, cur, i / (float)n); var l = (c - new Vector2(-S / 2, -.105f)) / S; for (int y = -6; y <= 6; y++) for (int x = -6; x <= 6; x++) { int X = (int)(l.x * 64) + x, Y = (int)(l.y * 64) + y; if (X >= 0 && Y >= 0 && X < 64 && Y < 64 && x * x + y * y < 36) mp[Y * 64 + X] = new Color32(255, 255, 255, 255); } int gx = (int)(l.x * N), gy = (int)(l.y * N); for (int y = -1; y <= 1; y++) for (int x = -1; x <= 1; x++) { int X = gx + x, Y = gy + y; if (X < 2 || Y < 1 || X >= N - 2 || Y >= N - 1 || rub_[Y * N + X]) continue; rub_[Y * N + X] = true; got++; } } mask.SetPixels32(mp); mask.Apply(); if ((cur - was).magnitude > .003f && Random.value < .35f) Snd("sagak", .35f, Random.Range(1.1f, 1.6f)); } else left -= Time.deltaTime * .5f; was = cur; rubDone = Mathf.Clamp01(got / (float)((N - 4) * (N - 2)) / .86f); hud.Tag(GongGi.Gi1[G.job], Mathf.RoundToInt(rubDone * 100) + "점"); yield return null;
        }
        now = ""; son.Hide(); Bed(); talk.Hint(); hud.Tag(); special_ = default; d.mix = d.mixTo = 1; int pw = Mathf.RoundToInt(Mathf.Lerp(4, 12 + G.level * 1.6f + Atk * 2 + G.st[2] * 2, rubDone) * (G.up > 0 ? 1.4f : 1) * (G.job == 1 ? 1.2f : 1)); hud.Big(rubDone > .95f ? "백 점!" : Mathf.RoundToInt(rubDone * 100) + "점", .8f, Gold); if (Random.value < .6f) Malhae(1, rubDone > .4f ? "다칠함" : "덜칠함"); Snd("yay", .5f); d.punch = 1; yield return new WaitForSeconds(.45f); yield return Flip_(false); Low(.3f); var c0_ = new Vector2(-.03f, -.02f); d.still = false; d.p = c0_; d.size = .085f; d.standTo = 1; d.sqV += 10; Snd("fold", .7f); yield return new WaitForSeconds(.4f); if (G.job == 4)
        {
            // 화살비. 별이 하늘로 솟았다가 다섯 발로 떨어짐
            Snd("whoosh", .7f, 1.1f); for (float t = 0; t < .22f; t += Time.deltaTime) { d.high = .5f * t; d.roll = 900 * t; yield return null; } d.Out(12); int each = Mathf.Max(1, Mathf.RoundToInt(pw / 5f)); for (int i = 0; i < 5 && foe.hp > 0; i++) { var b = Draw_("star", foe.at + new Vector2(Random.Range(-.02f, .02f), -.012f), .032f); b.Up().Now(); for (float t = 0; t < .13f; t += Time.deltaTime) { b.high = Mathf.Lerp(.16f, .02f, t / .13f); b.roll = t * 2600; yield return null; } b.Out(20); Thud(.05f); cam.Shake(.35f); Strike(each, true, i == 4); yield return new WaitForSeconds(.05f); } foe.slow = true;
        }
        else
        {
            Snd("whoosh", .7f, .8f); for (float t = 0; t < .24f; t += Time.deltaTime) { float u = t / .24f; d.p = Vector2.Lerp(c0_, foe.at, u * u); d.high = .10f * Mathf.Sin(u * Mathf.PI); d.roll = -40 * u; d.size = .085f + .03f * u; yield return null; } d.Out(12); Snd("boom", .8f, 1.1f); Snd("thunder", .4f, 1.3f); Thud(.13f); cam.Shake(.9f); Rumble(1, .25f); for (int i = 0; i < 5; i++) Pop(i % 2 == 0 ? "kwang" : "star", foe.at + Random.insideUnitCircle * .03f, foe.size * Random.value, .05f, .4f + i * .06f); Strike(pw, true, true);
            if (G.job == 2) { foe.burn = 3; Pop("fire", foe.at + new Vector2(-.02f, -.004f), 0, .05f, .7f); } if (G.job == 3) { int g = Mathf.Max(1, Don(1)); G.gold += g; for (int i = 0; i < 4; i++) Pop("coin", foe.at + Random.insideUnitCircle * .04f, Random.Range(.01f, .07f), .028f, .6f); Snd("coin", .8f); hud.Tag(Uk(g)); StartCoroutine(After(1.2f, () => hud.Tag())); }
        }
        yield return new WaitForSeconds(.55f); phase = "싸움";
    }
    (Nak d, Material m) special_; void Rubbed() { if (special_.d != null && special_.d.r) special_.d.r.sharedMaterial = special_.m; }
    // 싸우던 것들을 잠깐 눕혀 치움
    IEnumerator Flip_(bool down) { foreach (var x in all) if (x != special_.d && x.gone == null) { if (down) { x.dark = x.standTo; x.standTo = 0; if (x.on == null) x.fadeTo = Mathf.Min(x.fadeTo, 1); } } if (down) { keep_ = all.Where(x => x.gone == null).Select(x => (x, x.fadeTo, x.dark)).ToList(); foreach (var (x, _, _) in keep_) { x.dark = 0; x.fadeTo = 0; } foreach (var w in words) if (w) w.gameObject.SetActive(false); groundTo = 0; groundMix = .5f; Snd("fold", .5f); yield return new WaitForSeconds(.25f); } else { foreach (var (x, f, s) in keep_) { x.fadeTo = f; x.standTo = s; } foreach (var w in words) if (w) w.gameObject.SetActive(true); groundTo = 1; Snd("fold", .5f, 1.2f); yield return new WaitForSeconds(.15f); } }
    List<(Nak x, float f, float s)> keep_ = new List<(Nak, float, float)>();

    // ── 괴물 차례 ──
    class Bul { public Nak d; public Vector2 p, v; public float h, vh, lo, hi, r, life, spin, best = 9; public bool white, near, back, big, fall; public float home; }
    readonly List<Bul> buls = new List<Bul>(); readonly List<(Rect r, float t)> zones = new List<(Rect, float)>(); bool boss_; string lastSeq = ""; bool Down => hp <= 0; float Tm => foe.tempo * (foe.slow ? 1.4f : 1);
    Bul Shot(string art, float size, Vector2 p, Vector2 v, float lo, float hi, float r, bool white, float life = 3, float spin = 0) { var d = Draw_(art, p, size); d.Up().Now(); d.high = lo; d.still = false; if (!white) { d.tone = new Color(.95f, .1f, .08f); d.flash = .5f; } var b = new Bul { d = d, p = p, v = v, h = lo, lo = lo, hi = hi, r = r, white = white, life = life, spin = spin }; buls.Add(b); return b; }
    IEnumerator His()
    {
        phase = "피하기"; talk.Hint("마우스", "비키기", "왼쪽 단추", "쳐내기", "오른쪽 단추", "뛰기"); Low(.3f); hero.p = q; up = upV = 0; swing = -1; rest_ = 0; inv = .3f; var set = foe.angry ? foe.mad : foe.seq; var s = set[foe.n++ % set.Length]; lastSeq = s; now = "피하기"; fading = true; fadeBy = 9; yield return new WaitForSeconds(.35f);
        foreach (char c in s) { if (Down) break; yield return Pattern(c); if (!Down) yield return new WaitForSeconds(.22f * Tm); } float w = 0; while (buls.Count > 0 && w < 3 && !Down) { w += Time.deltaTime; yield return null; } foreach (var b in buls) b.d.Out(8); buls.Clear(); zones.Clear(); foe.slow = false; now = ""; hero.leanTo = 0; hero.walk = 0; talk.Hint();
        if (Down) yield break; yield return Dash(foe.d, foe.d.p, foe.at, .18f); var from = q; for (float t = 0; t < .22f; t += Time.deltaTime) { q = Vector2.Lerp(from, Home, Mathf.SmoothStep(0, 1, t / .22f)); hero.p = q; hero.high = 0; yield return null; } q = Home; phase = "싸움";
    }
    IEnumerator Windup(float sec, float lean, float sq = 0) { foe.d.leanTo = lean; foe.d.sqV += sq; yield return new WaitForSeconds(sec * Tm); foe.d.leanTo = 0; }
    void Line_(Vector2 a, Vector2 b, float w = .0016f) => over.Line(a, b, w, Red, .95f);
    IEnumerator Pattern(char c)
    {
        var F0 = foe.at; float g = Tm; switch (c)
        {
            case 't': case 'f': // 겨눠서 세 번. f는 한 번씩 멈칫함
                for (int i = 0; i < 3 && !Down; i++) { bool late = c == 'f' && i > 0 && Random.value < .6f; yield return Windup(late ? .52f : .26f, -.32f, 3); foe.d.leanV += 7; var to = q; if (i == 2) to += new Vector2(qv.x * .16f, 0); var p0 = F0 + new Vector2(0, -.008f); var v = (to - p0).normalized * (.34f / g) * (c == 'f' && !late ? 1.25f : 1); Snd("hwik", .5f, 1.1f + i * .1f); Shot(foe.amo, .030f, p0, v, .004f, .030f, .0085f, true, 1.6f, 420); yield return new WaitForSeconds((c == 'f' ? (late ? .12f : .34f) : .30f) * g); }
                yield return new WaitForSeconds(.35f * g); break;
            case 'r': // 몸으로 굴러옴. 쳐내거나 뛰어넘기
                {
                    foe.d.leanTo = -.35f; foe.d.sqV -= 9; Snd("creak", .35f, 1.4f); float u = q.x; for (float t = 0; t < .50f * g; t += Time.deltaTime) { if (t < .34f * g) u = Mathf.MoveTowards(u, q.x, Time.deltaTime * .5f); foe.d.p = Vector2.Lerp(foe.d.p, new Vector2(u, F0.y + .010f), .2f); yield return null; } Line_(new Vector2(u, F0.y), new Vector2(u, -.12f), .003f); foe.d.leanTo = .4f; foe.d.fadeTo = 0; foe.d.fadeBy = 30; Snd("whoosh", .5f, .9f); var b = Shot(foe.art, foe.size * .82f, new Vector2(u, F0.y), new Vector2(0, -.52f / g), 0, .026f, foe.size * .20f, true, .5f, 760); b.big = true; b.d.seed = 3; Hue_(b.d, foe.hue); float w = 0; while (buls.Contains(b) && w < .8f) { w += Time.deltaTime; yield return null; }
                    foe.d.leanTo = 0; foe.d.fadeTo = 1; foe.d.p = F0; foe.d.punch = .6f; foe.d.fadeBy = 8; yield return new WaitForSeconds(.12f); break;
                }
            case 's': // 옆으로 휙. 낮으면 뛰고 높으면 가만히
                {
                    bool low = Random.value < .6f; float side = Random.value < .5f ? -1 : 1, v = Mathf.Clamp(q.y + Random.Range(-.004f, .004f), -.095f, -.02f); foe.d.p = F0 + new Vector2(side * .06f, 0); foe.d.leanTo = -.3f * side; Snd("flap", .5f, 1.2f); float h = low ? .003f : .044f; Line_(new Vector2(-.16f, v), new Vector2(.16f, v), low ? .0032f : .0011f); if (!low) for (int i = 0; i < 6; i++) Line_(new Vector2(-.15f + i * .056f, v + .004f), new Vector2(-.13f + i * .056f, v + .012f), .0012f); foe.d.fadeTo = 0; foe.d.fadeBy = 12; yield return new WaitForSeconds(.52f * g); var b = Shot(foe.art, foe.size * .80f, new Vector2(side * .19f, v), new Vector2(-side * .62f / g, 0), h, h + .026f, .014f, true, .66f * g); b.big = true; Hue_(b.d, foe.hue); b.d.leanTo = side * .3f; Snd("whoosh", .4f, 1.3f); float w = 0; while (buls.Contains(b) && w < .9f) { w += Time.deltaTime; yield return null; } foe.d.leanTo = 0; foe.d.fadeTo = 1; foe.d.p = F0; foe.d.fadeBy = 8; break;
                }
            case 'c': // 위에서 떨어짐. 엑스 표시를 보고 비키기
                for (int k = 0; k < 3 && !Down; k++) { foe.d.sqV += 8; var at = new List<Vector2> { q }; for (int i = 0; i < 2; i++) at.Add(In(q + Random.insideUnitCircle.normalized * Random.Range(.035f, .07f))); foreach (var p in at) { Line_(p + new Vector2(-.010f, .010f), p + new Vector2(.010f, -.010f), .0024f); Line_(p + new Vector2(.010f, .010f), p + new Vector2(-.010f, -.010f), .0024f); zones.Add((new Rect(p.x - .017f, p.y - .015f, .034f, .030f), Time.time + .85f * g)); var b = Shot(foe.amo == "crumb" ? "crumb" : foe.amo, .034f, p, Vector2.zero, .17f, .20f, .0135f, false, 2, 200); b.fall = true; b.vh = 0; b.home = .52f * g; } Snd("ppi", .15f, .8f); yield return new WaitForSeconds(.62f * g); }
                yield return new WaitForSeconds(.35f * g); break;
            case 'w': case 'W': // 쿵 하면 물결이 옴. 뛰어넘기
                for (int k = 0; k < (c == 'W' ? 3 : foe.angry ? 2 : 1) && !Down; k++) { float T = .34f * g * (c == 'W' && k == 1 ? 1.7f : 1); foe.d.sqV -= 5; for (float t = 0; t < T; t += Time.deltaTime) { float u = t / T; foe.d.high = .30f * u * (1 - u); Hp_(); yield return null; } foe.d.high = 0; Hp_(); foe.d.sqV -= 14; cam.Shake(.35f); Snd("kung", .7f, 1 + k * .1f); Rumble(.4f, .1f); for (int i = 0; i < 9; i++) { var b = Shot("poof", .036f, new Vector2(-.155f + i * .0388f, F0.y - .010f), new Vector2(0, -.27f / g), 0, .014f, .0125f, false, .9f * g); b.d.phase = i; b.d.sqV += 6; b.big = true; } yield return new WaitForSeconds((c == 'W' ? .12f : .30f) * g); }
                yield return new WaitForSeconds(.45f * g); break;
            case 'n': // 비처럼 쏟아짐
                foe.d.leanTo = 0; for (float t = 0; t < 2.6f && !Down; t += .17f * g) { foe.d.sqV += 3; var p = Random.value < .45f ? In(q + Random.insideUnitCircle * .02f) : new Vector2(Random.Range(-.15f, .15f), Random.Range(-.10f, -.01f)); over.Line(p + new Vector2(-.007f, 0), p + new Vector2(.007f, 0), .010f, Red, .5f); zones.Add((new Rect(p.x - .013f, p.y - .012f, .026f, .024f), Time.time + .8f * g)); var b = Shot(foe.amo, .026f, p, Vector2.zero, .17f, .19f, .0105f, false, 2, 260); b.fall = true; b.home = .50f * g; if (Random.value < .5f) Snd("drip", .2f, Random.Range(1, 1.5f)); yield return new WaitForSeconds(.17f * g); }
                yield return new WaitForSeconds(.5f * g); break;
            case 'l': // 줄 친 데로 번개. 안 그은 칸으로 도망
                for (int k = 0; k < (foe.angry ? 3 : 2) && !Down; k++) { const int L = 5; int safe = Random.Range(0, L), me_ = Mathf.Clamp((int)((q.x + .155f) / .062f), 0, L - 1); if (safe == me_) safe = (safe + Random.Range(1, 3)) % L; Snd("sagak", .6f, .8f); for (int i = 0; i < L; i++) { if (i == safe) continue; float x = -.155f + (i + .5f) * .062f; for (int j = 0; j < 4; j++) Line_(new Vector2(x - .024f, -.012f - j * .026f), new Vector2(x + .024f, -.030f - j * .026f), .0022f); zones.Add((new Rect(x - .031f, -.115f, .062f, .115f), Time.time + .95f * g)); } foe.d.leanTo = -.3f; yield return new WaitForSeconds((foe.angry ? .62f : .78f) * g); foe.d.leanTo = .3f; Snd("thunder", .6f, 1.4f); cam.Shake(.45f); for (int i = 0; i < L; i++) { if (i == safe) continue; float x = -.155f + (i + .5f) * .062f; Pop("bolt", new Vector2(x, -.03f), 0, .085f, .16f); Pop("bolt", new Vector2(x + .01f, -.085f), 0, .070f, .16f); if (Mathf.Abs(q.x - x) < .030f) Ouch(1, new Vector2(x, q.y + .02f)); } foe.d.leanTo = 0; yield return new WaitForSeconds(.30f * g); }
                break;
            case 'g': // 벽이 밀려옴. 빈틈으로
                for (int k = 0; k < (foe.angry ? 3 : 2) && !Down; k++) { float gap = Mathf.Clamp(q.x + (Random.value < .5f ? -1 : 1) * Random.Range(.05f, .10f), -.12f, .12f); foe.d.leanTo = .3f; Snd("rustle", .6f, .8f); for (int i = 0; i < 11; i++) { float x = -.16f + i * .032f; if (Mathf.Abs(x - gap) < .027f) continue; var b = Shot(foe.amo == "crumb" ? "tomb" : foe.amo, .042f, new Vector2(x, F0.y - .012f), new Vector2(0, -.215f / g), 0, .09f, .0145f, false, 1.1f * g); b.d.sqV += 5; b.big = true; } foe.d.leanTo = 0; yield return new WaitForSeconds(.62f * g); }
                yield return new WaitForSeconds(.45f * g); break;
            case 'b': // 폭탄. 쳐내면 크게 돌려줌
                { yield return Windup(.4f, -.4f, 5); foe.d.leanV += 8; Snd("hwik", .6f, .7f); var b = Shot("bomb", .044f, F0 + new Vector2(0, -.01f), (q - F0).normalized * (.17f / g), 0, .05f, .014f, true, 1.5f * g, 90); b.home = 1.2f; b.big = true; float w = 0; while (buls.Contains(b) && w < 1.45f * g) { w += Time.deltaTime; b.d.flash = Mathf.Repeat(w * (3 + w * 4), 1) > .5f ? 1 : 0; b.d.tone = new Color(1, .2f, .1f); if (!b.back) { b.v = Vector2.Lerp(b.v, (q - b.p).normalized * (.17f / g), Time.deltaTime * 2.4f); if (Random.value < .06f) Snd("ppi", .12f, 1.5f); } yield return null; } if (buls.Contains(b) && !b.back) { Snd("boom", .7f, 1.2f); cam.Shake(.6f); Pop("kwang", b.p, .01f, .10f, .3f); if ((b.p - q).magnitude < .052f) Ouch(2, b.p); b.d.Out(20); buls.Remove(b); } break; }
            case 'p': // 덕배가 볼펜을 들고 직접 쫓아옴
                { StartCoroutine(After(Talking(1) ? 1.7f : 0, () => { if (!Down) Malhae(1, "볼펜", true); })); var p = new Vector2(.12f, .03f); float s = 0; yield return new WaitForSeconds(.3f); penAt = p; for (float t = 0; t < 3.3f && !Down; t += Time.deltaTime) { s = Mathf.MoveTowards(s, (.15f + .035f * t) / g, Time.deltaTime * .5f); var was = p; p = Vector2.MoveTowards(p, q, s * Time.deltaTime); p += new Vector2(Mathf.Sin(t * 13), Mathf.Cos(t * 11)) * .00045f; over.Line(was, p, .0018f, Red, .95f); Pen_(p, .5f); penAt = p; if (Random.value < .10f) Snd("sagak", .28f, Random.Range(1, 1.4f)); if ((p - q).magnitude < .0125f && up < .016f && inv <= 0) { Ouch(1, p); yield return new WaitForSeconds(.35f); } yield return null; } penAt = null; StartCoroutine(Let(him)); Bed(); break; }
        }
    }
    Vector2? penAt; static Vector2 In(Vector2 p) => new Vector2(Mathf.Clamp(p.x, -.152f, .152f), Mathf.Clamp(p.y, -.103f, -.008f));

    // 내 몸. 마우스가 간 만큼 가고, 뛰고, 휘두름
    bool jump0; void Dodge_(float dt)
    {
        if (now != "피하기" || hero == null) { if (heurim && hero != null) hero.fadeTo = 1; heurim = false; return; } heurim = true; var m = Slide2(new Vector2(q.y, -q.x), Top, Pad.Stroke()); var to = In(q + new Vector2(-m.y, m.x)); var was = q; q = Vector2.MoveTowards(q, to, 1.1f * dt); qv = Vector2.Lerp(qv, (q - was) / Mathf.Max(.001f, dt), 1 - Mathf.Exp(-14 * dt)); var ms = Pad.Ms; bool j = Pad.Undo || Pad.Tap, s = Click && !Pad.Tap;
        if (j && (up <= .001f || G.item[1] > 0 && !wingUsed)) { if (up > .001f) { wingUsed = true; Pop("wing", q, up, .05f, .25f); } else wingUsed = false; upV = .50f; hero.sqV += 9; Snd("flap", .3f, 1.6f); } if (up > 0 || upV > 0) { upV -= 2.15f * dt; up += upV * dt; if (up <= 0) { up = 0; upV = 0; wingUsed = false; hero.sqV -= 7; Snd("press", .2f, 1.6f); } }
        rest_ -= dt; if (s && rest_ <= 0) { swing = 0; rest_ = .36f; Snd("hwik", .4f, 1.5f); } if (swing >= 0) { swing += dt; if (hero.arm != null) hero.arm.roll = swing < .13f ? Mathf.Lerp(70, -110, swing / .13f) : Mathf.Lerp(-110, -24, (swing - .13f) / .14f); if (swing > .27f) swing = -1; } inv -= dt; hero.p = q; hero.high = up; hero.leanTo = Mathf.Clamp(qv.x * .45f, -.4f, .4f); hero.walk = Mathf.Clamp(qv.magnitude * 7, 0, 1.5f); hero.fade = hero.fadeTo = inv > 0 && hurtNow && Mathf.Repeat(Time.time, .14f) < .07f ? .35f : 1;
        bool act = swing >= 0 && swing < (G.job == 1 ? .19f : .145f); for (int i = zones.Count - 1; i >= 0; i--) if (Time.time > zones[i].t) zones.RemoveAt(i);
        for (int i = buls.Count - 1; i >= 0; i--)
        {
            var b = buls[i]; b.life -= dt; if (b.fall) { b.home -= dt; if (b.home < 0) { b.vh += 3.2f * dt; b.h -= b.vh * dt; } } b.p += b.v * dt; b.d.p = b.p; b.d.high = Mathf.Max(0, b.h); if (b.spin != 0) b.d.roll += b.spin * dt * (b.v.x > 0 ? -1 : 1);
            if (b.back) { if ((b.p - foe.at).magnitude < .03f || b.p.y > foe.at.y) { int n = b.big ? 4 + Atk : 2 + Atk / 2; b.d.Out(20); buls.RemoveAt(i); Strike(n, b.big, true); if (foe.hp <= 0) { foe.hp = 1; Hp_(); } } continue; }
            var d = b.p - q; float dist = d.magnitude - b.r - .009f, lo = b.h, hi = b.h + (b.hi - b.lo); bool tall = up < hi && up + .034f > lo;
            if (act && b.white && dist < .017f && lo < .055f && d.y > -.02f) { b.back = true; b.v = (foe.at - b.p).normalized * 1.15f; b.fall = false; b.d.punch = 1; Thud(b.big ? .10f : .055f); Snd("ttak", .9f, 1.3f); Snd("ting", .4f, 1.5f); cam.Shake(b.big ? .4f : .2f); cam.Punch(.4f); Pop("star", b.p, b.h, .040f, .22f); parry++; Ink_(1); continue; }
            if (dist < 0 && tall && inv <= 0) { Ouch(1, b.p); if (!b.big) { b.d.Out(20); buls.RemoveAt(i); continue; } } b.best = Mathf.Min(b.best, dist); if (dist < 0 && tall) b.near = true; if (!b.near && b.best < .008f && dist > .016f && inv <= 0) { b.near = true; Close(); }
            if (b.fall && b.h <= 0) { Snd("tok", .35f, Random.Range(.8f, 1.2f)); b.d.sqV -= 10; b.d.Out(7); Pop("poof", b.p, 0, .026f, .15f); buls.RemoveAt(i); continue; } if (b.life <= 0) { b.d.Out(10); buls.RemoveAt(i); }
        }
    }
    float closeAt; int closes; void Close() { if (Time.time - closeAt < .5f) return; closeAt = Time.time; closes++; Ink_(1); Snd("hwik", .3f, 1.9f); Pop("tuk", q + new Vector2(.022f, 0), up + .03f, .020f, .25f).cell = Cell("star"); }
    bool hurtNow; void Ouch(int n, Vector2 from)
    {
        if (inv > 0 || hp <= 0) return; inv = .95f; hurtNow = true; if (guard > 0) { guard--; Lives(); Snd("tin", .7f, 1.2f); Pop("shield", q, .01f, .05f, .35f); return; }
        n += foe == null ? 0 : foe.size > .095f ? (foe.art == "king2" ? 2 : G.day > 1 || G.loop > 0 ? 1 : 0) : G.day > 3 || G.loop > 0 ? 1 : 0; hp = Mathf.Max(0, hp - n); hurt += n; Lives(); hero.flash = 1; hero.tone = new Color(1, .2f, .15f); hero.leanV += (q.x > from.x ? 1 : -1) * 10; hero.sqV -= 8; Snd("ppeok", .9f, .9f); Snd("slap", .5f); Thud(.10f); cam.Shake(.6f); Rumble(.9f, .18f); Pop("kwang", q, .02f, .055f, .3f); if (hp <= 0) { hero.standTo = 0; hero.high = 0; up = 0; Snd("lose", .5f, 1.1f); } else if (Random.value < .35f) Malhae(1, "맞힘");
    }
}
