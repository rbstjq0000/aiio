using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 장사. 값을 부르면 손님이 사거나 돌아섬. 돌아서는 게 엄포인지 진짜인지 보고, 옆에서 끼어드는 애 입을 막음
// 값은 다 같이 듣고 있어서 앞 애한테 싸게 팔면 뒤 애도 그 값을 부름
public partial class Iyagi
{
    class Sonnim_ { public string who; public int most; public bool plain; public int coins; }      // most는 속으로 정한 값, plain이면 엄포를 안 놓음, coins는 가진 돈(0이면 넉넉함)
    static bool Has_(string g) { Said("흥정 얼마"); return malbox.ContainsKey(g); }
    // 그 애 것이 있으면 그걸로, 없으면 아무나 하는 말로
    float Mal_(string what, string k, Baeu b, int kind = 0) { foreach (var g in new[] { $"흥정 {what} {k} {b.who}", $"흥정 {what} {k}", $"흥정 {k} {b.who}", $"흥정 {k}" }) if (Has_(g)) return Banter(g, b, kind); Note("말 없음 흥정 " + k); return 0; }

    static readonly string[] Il = { "", "", "이", "삼", "사", "오", "육", "칠", "팔", "구" };
    public static string Won_(int n) { string s = ""; int m = n / 10000, c = n / 1000 % 10, b = n / 100 % 10, t = n / 10 % 10; if (m > 0) s += Il[m] + "만 "; if (c > 0) s += Il[c] + "천"; if (b > 0) s += Il[b] + "백"; if (t > 0) s += Il[t] + "십"; return s.Trim() + " 원"; }

    // 좌판. 상자를 엎어 놓고 그 위에 파는 것
    Transform pan_; readonly List<Transform> wares = new List<Transform>();
    void Jwapan(string what, float x, float z, float yaw = 3, int n = 4)
    {
        wares.Clear(); var g = pan_ = new GameObject("좌판").transform; left.Add(g.gameObject); g.position = new Vector3(x, 0, z); g.rotation = Quaternion.Euler(0, yaw, 0); const float W = .74f, D = .44f, H = .40f; Box("상자", new Vector3(0, H / 2, 0), new Vector3(W, H, D), Pm("종이상자", .08f), g); Box("덮개", new Vector3(0, H + .004f, 0), new Vector3(W + .014f, .012f, D + .014f), Cm(new Color32(186, 146, 100, 255), .06f), g); Solid(g, new Vector3(0, .3f, 0), new Vector3(W, .6f, D));
        if (what == "티") Pan_("간판", Pm("티상자", .08f), new Vector3(0, .20f, -D / 2 - .004f), Quaternion.Euler(0, 0, 1.2f), .56f, .28f, g);
        if (what == "딱지") { Pan_("간판", Pm("딱지상자", .08f), new Vector3(0, .20f, -D / 2 - .004f), Quaternion.Euler(0, 0, -1.5f), .56f, .28f, g); var a = IyArt.One; for (int i = 0; i < n; i++) wares.Add(Ob("딱지", a.shapes[0], a.card, new Vector3(-.245f + i * .164f, H + .015f, .02f * Mathf.Sin(i * 3)), Quaternion.Euler(0, 180 + i * 47 % 17 - 8, 0), Vector3.one, g)); }
    }

    // 값 정하기. 마우스를 옆으로 밀면 값이 바뀜
    int price_; bool call_; RectTransform tagR; TMPro.TextMeshProUGUI tagW; float tagA, slide_;
    void Tag_(int step, int low, int high, Baeu at, bool on)
    {
        if (!tagR) { tagR = ui.Pic("값", IyArt.One.bubble, ui.root); tagR.sizeDelta = new Vector2(300, 104); tagW = ui.Word("", tagR, 56, IyUi.Ink); IyUi.Fill(tagW.rectTransform); tagR.gameObject.AddComponent<CanvasGroup>(); left.Add(tagR.gameObject); }
        float dt = Real.Dt; tagA = Mathf.MoveTowards(tagA, on ? 1 : 0, dt * 7); tagR.GetComponent<CanvasGroup>().alpha = tagA; if (on) { slide_ += Stroke_().x / Ttara.Px / 26f; var kb = UnityEngine.InputSystem.Keyboard.current; int k = Pad.Wheel; if (Pad.Kb != null) { if (Pad.Kb.dKey.wasPressedThisFrame || Pad.Kb.rightArrowKey.wasPressedThisFrame) k++; if (Pad.Kb.aKey.wasPressedThisFrame || Pad.Kb.leftArrowKey.wasPressedThisFrame) k--; } int go = (int)slide_; slide_ -= go; go += k; if (go != 0) { int was = price_; price_ = Mathf.Clamp(price_ + go * step, low, high); if (price_ != was) { Sfx.Play(ear, "tick", .30f, 1 + .5f * (price_ - low) / (high - low)); tagR.localScale = Vector3.one * 1.08f; } else slide_ = 0; } }
        tagR.localScale = Vector3.Lerp(tagR.localScale, Vector3.one, 1 - Mathf.Exp(-14 * dt)); tagW.text = "<size=60%><color=#b08a6a>◀ </color></size>" + price_.ToString("#,0") + "<size=62%>원</size><size=60%><color=#b08a6a> ▶</color></size>"; tagR.anchoredPosition = new Vector2(0, -330);
    }

    // 옆에서 끼어듦. E로 입을 막음
    int blurt; IEnumerator Deokbae(Baeu deok, string what, float wait, System.Action<bool> done)
    {
        yield return new WaitForSeconds(wait); if (blurt < 0) yield break; blurt = 1; var act = deok.act; deok.Do("가리킴", 1.5f); deok.Face(2); deok.Look(Find(son_)); Sfx.Play(ear, "soom", .5f, 1.1f); ui.Tell(deok.head, "어? 근데 그거……", 0, 1.2f, ""); Voice.Say(deok.ear, "어 근데", Baeu.Pitch("덕배"), .2f); ui.Keys("왼쪽 단추", "값 부르기", "E", "덕배 입 막기"); bool shut = false; float react = bot ? Random.value < .35f + .6f * skill ? Random.Range(.45f, .85f) : 9 : 9;
        for (float t = 0; t < 1.25f && blurt > 0; t += Time.deltaTime) { if (Pad.Use || t > react) { shut = true; break; } yield return null; }
        if (blurt < 0) yield break; if (shut)
        {
            blurt = 2; var a = me.act; deok.doing = ""; act.Off(); deok.Face(3); me.Look(deok); for (float t = 0; t < 1.9f; t += Time.deltaTime) { float w = Mathf.Clamp01(t / .13f) * Mathf.Clamp01((1.9f - t) / .3f); a.reach2 = deok.folk.Mouth + (me.transform.position - deok.transform.position).normalized * .035f + Vector3.up * .01f * Mathf.Sin(t * 22); a.reachW2 = w; a.grip++; deok.act.shake = .5f * w; if (t < .16f && t + Time.deltaTime >= .16f) { Sfx.Play(ear, "chak", .5f, .8f); Banter("흥정 읍", deok); } yield return null; } a.reachW2 = 0; deok.act.shake = 0; deok.Face(5); me.Look(Find(son_)); done(true); yield return new WaitForSeconds(.2f); Banter("흥정 막힌 다음", deok);
        }
        else { deok.Face(2); Mal_(what, "덕배 실수", deok); Sfx.Play(ear, "aww", .22f); done(false); }
        blurt = 3; ui.Keys("마우스", "값", "왼쪽 단추", "부르기");
    }
    string son_ = "";

    IEnumerator Heungjeong(string what)
    {
        bool tee = what == "티"; int step = tee ? 100 : 50, low = tee ? 300 : 50, high = tee ? 6000 : 1500; float see = var.ContainsKey("시세") && !tee ? N("시세") : 1; var line = new List<Sonnim_>(); Sonnim_ S(string w, int m, bool plain = false, int coins = 0) => new Sonnim_ { who = w, most = Mathf.Max(step, Mathf.RoundToInt(m * see * (tee && N("연함" + w) > 0 ? .72f : 1) * (tee && N("안그림" + w) > 0 ? .82f : 1) * Random.Range(.88f, 1.12f) / step) * step), plain = plain, coins = coins };
        if (tee) line.AddRange(new[] { S("보라", 3000, true), S("동수", 2200, false, 2300), S("지혜", 2600) }); else if (see > 1) line.AddRange(new[] { S("보라", 700, true), S("동수", 340, false, 350), S("지혜", 420), S("현우", 520) }); else line.AddRange(new[] { S("지혜", 420), S("동수", 340, false, 350), S("현우", 520), S("보라", 700, true) });
        var deok = Find("덕배"); if (!pan_) { Note("좌판 없음"); yield break; } yield return Fade(true, .2f); var g = pan_; Vector3 G(float x, float z) { var p = g.TransformPoint(new Vector3(x, 0, z)); p.y = Here_; return p; } float yaw = g.eulerAngles.y + 180; me.Put(G(-.50f, .56f), yaw + 8); deok.Put(G(.47f, .58f), yaw - 6); var back = new Dictionary<string, Vector3>(); for (int i = 0; i < line.Count; i++) { var b = Find(line[i].who); if (!b) continue; var p = Gil.Near(tee ? G((i % 2 == 0 ? -1 : 1) * (1.05f + .30f * (i / 2)), -.62f - .16f * i) : G((i % 2 == 0 ? -1 : 1) * (.55f + .35f * (i / 2)), -1.55f - .25f * (i % 3))); back[line[i].who] = p; b.Put(p, yaw + 180); b.Look(g.position + Vector3.up * .4f); }
        var eyeAt = g.TransformPoint(new Vector3(-.02f, 1.50f, 1.80f)); var mid = g.TransformPoint(new Vector3(.02f, .84f, -1.0f)); eye.Fix(eyeAt, mid, 41); boy.cam.shooting = true; int total = 0, sold = 0, last = 0; string lastWho = ""; price_ = tee ? 1500 : 200; tagA = 0; ui.Tong(tee ? (int)N("통") : 0, true); int had = tee ? (int)N("통") : 0; yield return Fade(false, .25f); float t0 = Real.Now; bool taught = false; int turn = 0;
        foreach (var s in line)
        {
            if (!tee && sold >= wares.Count) break; var b = Find(s.who); if (!b) continue; son_ = s.who; turn++; b.Go(G(.02f, -.56f), yaw + 180); b.pace = 1.25f; for (float t = 0; t < 4 && b.Going; t += Time.deltaTime) yield return null; me.Look(b); deok.Look(b); var card = !tee && sold < wares.Count ? wares[sold] : tee ? Teeof(s.who) : null; Vector3 c0 = card ? card.position : default; var r0 = card ? card.rotation : default; bool hold = false, gone = false; int most = s.most; bool heard = false;
            // 하나 집어 들고 봄
            void Carry(Baeu x, float dt) { if (!hold || !card || tee) return; var a = x.act; a.reach = x.transform.TransformPoint(new Vector3(.10f, .80f, .27f)); a.reachW = 1; a.grip++; card.SetPositionAndRotation(Vector3.Lerp(card.position, x.folk.palm.position + x.transform.forward * .05f + Vector3.up * .02f, 1 - Mathf.Exp(-14 * dt)), Quaternion.Slerp(card.rotation, x.transform.rotation * Quaternion.Euler(-62, 180, 0), 1 - Mathf.Exp(-10 * dt))); }
            if (card && !tee) { for (float t = 0; t < .28f; t += Time.deltaTime) { b.act.reach = card.position; b.act.reachW = t / .28f; b.act.grip++; yield return null; } hold = true; b.keep = Carry; Sfx.Play(ear, "tok", .3f); } else if (card) Dae(card, b);
            Mal_(what, "얼마", b); b.Look(card ? card.position : me.Top); yield return new WaitForSeconds(tee ? .9f : .5f); ui.Keys("마우스", "값", "왼쪽 단추", "부르기"); bool cut = false; blurt = 0; if (turn == 2 || turn == 4 || tee && turn == 3) StartCoroutine(Deokbae(deok, what, Random.Range(.8f, 1.5f), ok => { if (!ok) { most = Mathf.Max(step, Mathf.RoundToInt(most * .66f / step) * step); cut = true; } }));
            // 부를 때까지. 너무 오래 끌면 손님이 재촉
            float w = 0, nag = 6; int said = 0; int botTo = bot ? Mathf.Clamp(Mathf.RoundToInt(most * Mathf.Lerp(.55f, 1.12f, skill) * Random.Range(.85f, 1.15f) / step) * step, low, high) : 0; bool armed = false;
            IEnumerator Call() { w = 0; while (true) { float dt = Time.deltaTime; w += dt; Tag_(step, low, high, me, blurt != 2); if (!Pad.Hit) armed = true; if (bot) { int gap = (botTo - price_) / step; Hand_(new Vector2(Mathf.Clamp(gap, -3, 3) * 11, 0), gap == 0 && w > .8f && Mathf.Repeat(w, .5f) < .1f); } if (armed && Pad.Click && blurt != 2) { armed = false; break; } if (w > nag) { nag += 5; Mal_(what, "재촉", b); } yield return null; } price_ = Mathf.Clamp(price_, low, high); }
            yield return Call(); Hand_(default);
            while (true)
            {
                int ask = price_; Set("값", ask); Set("전값", last); var["전애"] = lastWho; Set("가진돈", s.coins); said++; for (float t = 0; t < .15f; t += Time.deltaTime) { Tag_(step, low, high, me, false); yield return null; } float v = me.Say(Won_(ask), .25f); ui.Tell(me.head, said > 1 ? Won_(ask) + "!" : Won_(ask) + ".", said > 1 ? 3 : 0, .9f); if (said > 1) me.Do("가리킴", .6f); for (float t = 0; t < .62f; t += Time.deltaTime) { Tag_(step, low, high, me, false); yield return null; }
                if (!heard && last > 0 && ask > last + step && last < most && lastWho != "") { heard = true; most = Mathf.Max(last + step, Mathf.RoundToInt(most * .62f / step) * step); if (ask > most) { b.Face(5); yield return new WaitForSeconds(Mal_(what, "아까", b) * .75f); } }
                float r = ask / (float)most; bool poor = s.coins > 0 && ask > s.coins; if (poor) r = Mathf.Max(r, 1.5f);
                if (r <= 1.001f) { b.Face(r < .6f ? 3 : 0); if (r > .82f) { b.Look(card ? card.position : me.Top); yield return new WaitForSeconds(.35f); Mal_(what, "망설", b); yield return new WaitForSeconds(.95f); } break; }
                // 비쌈. 돌아서서 감
                bool bluff = !s.plain && !poor && r < 1.32f; b.Face(5); float say = Mal_(what, poor ? "돈없음" : r > 1.75f ? "말도 안 됨" : "비싸", b); yield return new WaitForSeconds(Mathf.Min(1.1f, say)); if (tee && card) { b.keep = null; Empty(b); card.GetComponent<Ot>().Hang(c0, r0, .45f); Sfx.Play(ear, "flap", .35f); } else if (hold && card) { hold = false; b.keep = null; Empty(b); StartCoroutine(Fly_(card, c0, r0, .28f)); }
                b.Go(tee ? G((turn % 2 == 0 ? 1 : -1) * 2.2f, -.95f) : G((turn % 2 == 0 ? 1 : -1) * 2.1f, -1.75f), null); b.pace = bluff ? .42f : 1.05f; if (bluff) Mal_(what, "엄포", b); else if (!poor && Random.value < .6f) Mal_(what, "간다", b); ui.Keys("마우스", "값", "왼쪽 단추", "불러 세우기"); bool again = false; armed = false; float peek = 0; if (bot) { bool brave = bluff == (Random.value < .5f + .5f * skill); botTo = brave ? -1 : Mathf.Max(low, Mathf.RoundToInt(most * .98f / step) * step); } w = 0;
                float stay = bluff ? 3.3f : 2.7f; while (w < stay) { float dt = Time.deltaTime; w += dt; Tag_(step, low, high, me, blurt != 2); if (!Pad.Hit) armed = true; float at = Mathf.Repeat(w - .7f, 1.25f); b.Look(bluff && w > .7f && at < .75f ? c0 + Vector3.up * .1f : poor && w > .9f && w < 1.7f ? c0 : (Vector3?)null); peek += dt; eye.Tilt(Vector3.Lerp(mid, b.Top - Vector3.up * .25f, .40f)); if (bot && botTo > 0) { int gap = (botTo - price_) / step; Hand_(new Vector2(Mathf.Clamp(gap, -3, 3) * 11, 0), gap == 0 && w > 1.0f && Mathf.Repeat(w, .4f) < .1f); } if (armed && Pad.Click && blurt != 2) { again = true; armed = false; break; } yield return null; }
                Hand_(default); if (again)
                {
                    int now = price_; bool ok = now <= Mathf.RoundToInt(most * 1.12f / step) * step && now < ask && !(s.coins > 0 && now > s.coins); if (!ok && now >= ask) Mal_(what, "더 비싸", b); b.Halt(); b.Turn(yaw + 180); yield return new WaitForSeconds(.25f); if (ok) { most = Mathf.Max(most, now); b.Go(G(.02f, -.56f), yaw + 180); b.pace = 1.3f; ui.Tell(me.head, Won_(now) + "!", 3, .9f); me.Say(Won_(now), .28f); me.Do("가리킴", .6f); while (b.Going) { Tag_(step, low, high, me, false); eye.Tilt(mid); yield return null; } price_ = now; break; }
                    most = Mathf.Max(step, Mathf.RoundToInt(most * .92f / step) * step); price_ = now; continue;
                }
                if (bluff) { b.Halt(); b.Look(c0); yield return new WaitForSeconds(.45f); b.Go(G(.02f, -.56f), yaw + 180); b.pace = 1.15f; while (b.Going) { Tag_(step, low, high, me, false); eye.Tilt(mid); yield return null; } b.Face(4); yield return new WaitForSeconds(Mal_(what, "돌아옴", b) * .6f); price_ = ask; break; } gone = true; break;
            }
            // 돈 주고받기
            blurt = -1; ui.Keys(); if (!gone)
            {
                int n = !tee && price_ <= most * .56f && sold + 1 < wares.Count ? 2 : 1, got = price_ * n; Mal_(what, n > 1 ? "두 개" : "산다", b); b.Face(2); var a = b.act; b.keep = null; if (tee && card) { var o_ = card.GetComponent<Ot>(); if (!o_.Held) { Dae(card, b); b.keep = null; } o_.OneHand(true); b.keep = (x, dt) => { x.act.reach2 = x.transform.TransformPoint(-.15f, .82f, .20f); x.act.reachW2 = 1; }; } for (float t = 0; t < .75f; t += Time.deltaTime) { float u = Mathf.Clamp01(t / .25f) * Mathf.Clamp01((.75f - t) / .2f); var m = Vector3.Lerp(me.transform.position, b.transform.position, .52f) + Vector3.up * .72f; a.reach = m; a.reachW = u; me.act.reach = m + Vector3.down * .04f; me.act.reachW = u; a.grip++; me.act.grip++; if (t < .3f && t + Time.deltaTime >= .3f) { Sfx.Play(ear, "coin", .7f, 1.05f); total += got; ui.Tong(had + total); if (got >= most * .95f) me.Face(2); } Tag_(step, low, high, me, false); yield return null; }
                Empty(b); Empty(me); if (tee && card) { card.GetComponent<Ot>().OneHand(false); Dae(card, b); } if (!tee) for (int i = 0; i < n; i++) { var c = wares[sold + i]; StartCoroutine(Give_(c, b)); } sold += n; last = price_; lastWho = s.who; deok.Do("만세", .8f); deok.Face(2);
            }
            else { deok.Face(4); if (!taught) { taught = true; } Banter("흥정 놓침", deok); last = Mathf.Max(0, last); }
            b.Go(back[s.who], yaw + 180); b.pace = 1; b.Look(me); for (float t = 0; t < .55f; t += Time.deltaTime) { Tag_(step, low, high, me, false); eye.Tilt(mid); yield return null; }
        }
        // 하나도 못 팔았으면 마지막 손님이 하나 삼
        if (total == 0) { var b = Find(tee ? "지혜" : "현우"); if (b) { Set("값", step * (tee ? 5 : 2)); total = step * (tee ? 5 : 2); b.Go(G(.02f, -.56f), yaw + 180); while (b.Going) yield return null; yield return new WaitForSeconds(Mal_(what, "불쌍", b)); Sfx.Play(ear, "coin", .7f); ui.Tong(had + total); if (!tee && sold < wares.Count) StartCoroutine(Give_(wares[sold], b)); else if (tee && Teeof(b.who)) Dae(Teeof(b.who), b); yield return new WaitForSeconds(.6f); } }
        Set("판돈", total); play_ += Real.Now - t0; Note($"흥정 {what} {Real.Now - t0:0}초, {total}원, 판 것 {sold}"); yield return new WaitForSeconds(.5f); foreach (var b in All) if (b) { b.pace = 1; if (tee && Teeof(b.who) && Teeof(b.who).GetComponent<Ot>().By == b) continue; b.keep = null; Empty(b); } if (tagR) tagR.gameObject.SetActive(false); tagR = null;
    }
    static IEnumerator Fly_(Transform t, Vector3 to, Quaternion r, float sec) { var a = t.position; var q = t.rotation; for (float x = 0; x < sec; x += Time.deltaTime) { if (!t) yield break; float u = Ease_(x / sec); t.SetPositionAndRotation(Vector3.Lerp(a, to, u) + Vector3.up * .10f * Mathf.Sin(u * Mathf.PI), Quaternion.Slerp(q, r, u)); yield return null; } if (t) t.SetPositionAndRotation(to, r); }
    IEnumerator Give_(Transform c, Baeu b) { var a = c.position; var q = c.rotation; for (float x = 0; x < .3f; x += Time.deltaTime) { if (!c || !b) yield break; float u = Ease_(x / .3f); c.SetPositionAndRotation(Vector3.Lerp(a, b.folk.palm.position, u) + Vector3.up * .08f * Mathf.Sin(u * Mathf.PI), Quaternion.Slerp(q, b.transform.rotation * Quaternion.Euler(-70, 180, 0), u)); yield return null; } if (c) { c.SetParent(b.folk.palm, true); } }

    // 티는 걸어 둔 걸 내려서 줌(티 파는 날에)
    readonly Dictionary<string, Transform> tees = new Dictionary<string, Transform>(); Transform Teeof(string who) => tees.TryGetValue(who, out var t) ? t : null; void Dae(Transform t, Baeu b) { var o = t.GetComponent<Ot>(); if (!o.Held) { o.Hold(b); Sfx.Play(ear, "flap", .45f); } b.keep = (x, dt) => Two(x, .142f, .82f, .205f); }

    // ── 짧은 컷 다섯 ──
    IEnumerator Dailgi()
    {
        var deok = Find("덕배"); var bora = Find("보라"); if (!deok || !bora || !pan_) yield break; yield return Fade(true, .15f); var g = pan_; var a = IyArt.One; var at = g.position; at.y = Here_; float t0 = Real.Now; pan_.gameObject.SetActive(false); Gil.Forget(); var right = Vector3.right; var c = new Vector3(-2.15f, Here_, 2.55f); deok.Put(c + new Vector3(.62f, 0, .10f), 270); bora.Put(c + new Vector3(-.62f, 0, -.10f), 90); me.Put(c + new Vector3(.72f, 0, .95f), 215); int[] n = { 2, 7, 15, 24, 32 }; string[] pose = { "쪼그림", "줍기", "쪼그림", "놀람", "삐짐" }; int[] mood = { 6, 3, 5, 3, 4 }; var pile = new List<Transform>(); int k = 0;
        foreach (var b in All) if (b && b != deok && b != bora && b != me && !b.big) { b.Put(Gil.Near(c + new Vector3(-.5f + .55f * k, 0, -1.15f)), 0); b.Look(c); k++; }
        for (int i = 0; i < 5; i++)
        {
            while (pile.Count < n[i]) { int j = pile.Count; var p = c + new Vector3(-.60f + .15f * (j / 11), .0076f * (j % 11 + .5f), .34f + .03f * Mathf.Sin(j * 2.3f)); pile.Add(Ob("딱지", a.shapes[new[] { 2, 0, 4, 2, 3 }[j % 5]], a.card, p + new Vector3(Mathf.Sin(j * 5.1f), 0, Mathf.Cos(j * 3.3f)) * .008f, Quaternion.Euler(0, j * 67 % 40 - 20, 0), Vector3.one)); }
            float s = i % 2 == 0 ? 1 : -1; eye.Fix(c + (i < 4 ? new Vector3(.45f * s, 1.05f - .06f * i, 1.95f - .12f * i) : new Vector3(-.15f, .55f, 1.55f)), c + (i < 4 ? new Vector3(0, .42f, 0) : new Vector3(-.40f, .20f, .10f)), i < 4 ? 44 : 38); deok.Body(""); bora.Body(""); deok.act.Snap(Baeu.Jase_(pose[i])); bora.act.Snap(Baeu.Jase_(i == 4 ? "허리손" : i % 2 == 0 ? "허리손" : "쪼그림")); deok.Face(mood[i]); bora.Face(i > 1 ? 2 : 0); me.Face(i < 2 ? 0 : i < 4 ? 3 : 4); me.act.Snap(Baeu.Jase_(i < 2 ? "숙임" : i < 4 ? "놀람" : "삐짐")); if (i == 0) { ui.Wipe(); black = false; yield return ui.Dark(false, .12f); }
            Sfx.Play(ear, "ttakbig", .75f, 1 + .04f * i); eye.Bump(.05f); if (i < 4) Banter("다잃기 " + (i + 1)); yield return new WaitForSeconds(new[] { 1.5f, 1.3f, 1.15f, 1.2f, 1.6f }[i]);
        }
        foreach (var b in new[] { deok, bora, me }) b.act.Off(); play_ += Real.Now - t0; eye.End();
    }
}
