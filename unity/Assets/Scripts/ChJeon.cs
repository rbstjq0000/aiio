using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// 공중전화(단지, 큰길)랑 집 전화. 반환구 뒤지기, 친구네에 걸어서 불러내기. 모델은 blender/jeon.py(jeonx)
// 친구네에 걸면 누가 받을지 모름. 어른이 받으면 두근거릴 때마다 말이 꼬이고, 꼬인 순간에 누르면 꼬인 말이 그대로 나감. 실수는 친구가 나와서 놀림
public class Jeonhwa : Ch
{
    public int spot; public bool home; public static readonly string[] Name = { "덕배", "보라", "동수" }, Id_ = { "deok", "bora", "dong" };
    static readonly string[] Num = { "5523817", "5526094", "5532280" }; static readonly float[] next = { 0, 0, 0 }, rest = { 0, 0, 0 }, since = { 0, 0, 0 }; static readonly bool[] seen = new bool[3];
    static string Arg(string k) { var a = Environment.GetCommandLineArgs(); int i = Array.IndexOf(a, k); return i >= 0 && i + 1 < a.Length ? a[i + 1] : ""; }

    Hud hud; Transform body, hs, flap, mid, say; Cord cord; TextMeshPro lcd; readonly Vector3[] line = new Vector3[18]; float ear, shake, twist, bow; bool top, held; Vector3 hp; Quaternion hr; GameObject cradle;

    // ── 놓기 ──
    public static void Lay(string scene, Toucher t)
    {
        // 구운 전화기는 떼어 버리고 선반만 애 손이 닿게 낮춤
        if (scene == "Dan") { Off("danE", p => { p = ChDan.Ap(p); float x = p.x - 11.8f, y = p.y + 15.4f; return Mathf.Abs(x) < .21f && y > -.44f && y < -.08f && p.z < 1.52f && (p.z > .957f || p.z > .88f && y > -.128f); }, p => { p = ChDan.Ap(p); float x = p.x - 11.8f, y = p.y + 15.4f; return Mathf.Abs(x) < .28f && y > -.4405f && y < -.12f && p.z > .92f && p.z < .957f; }); var q = Put<Jeonhwa>("공중전화", ChDan.V(11.8f, -15.72f, 1.215f - Low), ChDan.V(11.8f, -15.31f), .8f, .42f); q.spot = 0; Dongmu.Lay(t); }
        if (scene == "Geori") { Off("geoT", p => { float x = p.x + 15.8f, y = p.y + 17.6f; return Mathf.Abs(x) < .215f && y > -.20f && y < .132f && p.z < 1.70f && (p.z > 1.0305f || p.z > .97f && y < -.092f); }, p => { float x = p.x + 15.8f, y = p.y + 17.6f; return Mathf.Abs(x) < .24f && y > -.12f && y < .152f && p.z > 1.0f && p.z < 1.031f; }); var q = Put<Jeonhwa>("공중전화", V(-15.8f, -17.55f, 1.335f - Low), V(-15.8f, -17.96f, .14f), .8f, .42f); q.spot = 1; }
        if (scene == "Jip") foreach (var j in t.things) if (j is Jit k && k.kind == "phone") { var q = Put<Jeonhwa>("전화 걸기", k.transform.position, k.stand, k.near, k.high); q.spot = 2; q.home = true; k.near = -1; Destroy(k); }
    }
    const float Low = .20f; static void Off(string n, Func<Vector3, bool> want, Func<Vector3, bool> shelf) { var g = GameObject.Find(n); var f = g ? g.GetComponentInChildren<MeshFilter>() : null; if (!f) { Debug.LogWarning("전화기 붙은 덩어리 없음: " + n); return; } var o = Stuff.Carve(f, c => want(new Vector3(-c.x, -c.z, c.y)), c => shelf(new Vector3(-c.x, -c.z, c.y))); if (o == null) return; Destroy(o[0].gameObject); o[1].position += Vector3.down * Low; }

    Vector3 L(float x, float y, float z) => body.TransformPoint(new Vector3(-x, z, -y)); Vector3 Fr => body.forward; Vector3 Rt => -body.right;      // 전화기에서 본 블렌더 자리. Fr는 전화기가 보는 쪽, Rt는 마주 선 사람 오른쪽
    void Start()
    {
        body = home ? new GameObject("집 전화").transform : Chu("jeonb"); body.SetParent(transform, true); body.position = transform.position; body.rotation = Quaternion.LookRotation(transform.forward);
        hs = Chu("jeonh"); mid = new GameObject("줄 가운데").transform; say = new GameObject("수화기 속").transform;
        if (home) { hs.GetComponent<MeshRenderer>().sharedMaterial = Stuff.One.Plain(new Color32(226, 220, 204, 255), .55f); var g = GameObject.Find("jipB"); var f = g ? g.GetComponentInChildren<MeshFilter>() : null; if (f) { var o = Stuff.Carve(f, c => { float x = -c.x + 2.0f, y = -c.z - .10f; return Mathf.Abs(x) < .043f && Mathf.Abs(y) < .126f && c.y > .5545f && c.y < .60f; }); if (o != null) cradle = o[0].gameObject; } }
        else
        {
            flap = Chu("jeonf", body); flap.localPosition = new Vector3(-.100f, -.140f, .118f); lcd = new GameObject("화면").AddComponent<TextMeshPro>(); lcd.font = Chueok.boy.talk.font; lcd.fontSize = .34f; lcd.color = new Color(.10f, .15f, .09f); lcd.alignment = TextAlignmentOptions.Right; lcd.textWrappingMode = TextWrappingModes.NoWrap; lcd.rectTransform.sizeDelta = new Vector2(.112f, .036f); lcd.transform.SetParent(body, false); lcd.transform.localPosition = new Vector3(-.046f, .192f, .0962f); lcd.transform.localRotation = Quaternion.Euler(0, 180, 0); lcd.text = "";
            if (!seen[spot]) { seen[spot] = true; if (UnityEngine.Random.value < .3f || Arg("-left") != "") { rest[spot] = Arg("-left") != "" ? int.Parse(Arg("-left")) : 30 + 10 * UnityEngine.Random.Range(0, 3); since[spot] = Real.Now; } }
        }
        cord = new Cord(transform, Stuff.One.Plain(home ? new Color32(214, 208, 192, 255) : new Color32(150, 156, 160, 255), home ? .5f : .8f), line.Length, 7); top = !home && rest[spot] > 0; hs.gameObject.SetActive(!home); gameObject.AddComponent<Late>().go = Place; Place();
    }

    // 수화기는 전화기에 걸렸거나, 위에 올려졌거나, 귀에 붙었거나 셋 중 하나. ear가 귀에 간 만큼
    Momjit mo; Transform grab; Vector3 fix, lift; bool aim; float missN, missS, missM;
    void Place()
    {
        if (!body) return; if (had) { Lent_(); return; } if (me && !mo) mo = me.GetComponentInChildren<Momjit>(); if (grab && mo) grab.position = mo.Pinch(0) + lift; if (aim && mo && mine && me.reachW > .95f) { var e = me.reach - fix - mo.Tip(0); fix = Vector3.ClampMagnitude(fix + e * (1 - Mathf.Exp(-18 * dt)), .10f); missN++; missS += e.magnitude; missM = Mathf.Max(missM, e.magnitude); }
        if (!mine && Chueok.boy && (Chueok.boy.transform.position - transform.position).sqrMagnitude > 260) { cord.Hide(); if (!home && rest[spot] > 0 && Real.Now - since[spot] > 150) { rest[spot] = 0; top = false; } if (home) return; }
        if (!mine && lcd) lcd.text = rest[spot] > 0 ? $"{rest[spot]:0}" : "";
        var c = home ? transform.position + new Vector3(.07f, .02f, 0) : L(-.115f, -.1150f, .070f); var cr = home ? Quaternion.LookRotation(Vector3.up, Vector3.forward) : body.rotation; if (top) { c = L(-.01f, -.02f, .278f); cr = Quaternion.LookRotation(Vector3.up, Rt); }
        if (ear > 0 && me) { var h = me.Head; var r = T.rotation; var e = Quaternion.LookRotation(r * new Vector3(-1, -.02f, .16f), r * new Vector3(-.10f, .90f, -.40f)); var p = h.position + r * new Vector3(-.150f, .098f, .040f); float u = Ease(ear); c = Vector3.Lerp(c, p, u) + (home ? Vector3.up : Fr) * .16f * Mathf.Sin(u * Mathf.PI); cr = Quaternion.Slerp(cr, e, u); }
        hs.SetPositionAndRotation(c + UnityEngine.Random.insideUnitSphere * shake * .004f, cr); if (held) { me.reach2 = hs.TransformPoint(-.030f, -.010f, .046f); Jwi_(me, me.reachW2); }
        if (home && !mine) { cord.Hide(); return; }
        var a = home ? transform.position + new Vector3(.02f, -.035f, .03f) : L(-.115f, -.106f, -.098f); var b_ = hs.TransformPoint(0, -.126f, 0); float d = Vector3.Distance(a, b_), sag = Mathf.Lerp(.15f, .05f, Mathf.Clamp01(d / .6f)); var o = (home ? T.forward * -.05f : Fr * .07f) + Vector3.down * sag; if (home) o = Vector3.up * .03f; var q1 = a + o; var q2 = b_ + (hs.up * -.07f + Vector3.down * sag * .8f); if (twist > 0) { q2 = Vector3.Lerp(q2, mid.position * 1.5f - (a + b_) * .25f, twist); }
        for (int i = 0; i < line.Length; i++) { float u = i / (line.Length - 1f), w = 1 - u; line[i] = a * (w * w * w) + q1 * (3 * w * w * u) + q2 * (3 * w * u * u) + b_ * (u * u * u); } cord.Draw(line, _ => home ? .0042f : .0052f);
    }

    // 왼손바닥이 손잡이 바깥에 붙고 손가락이 앞으로 돌아 감쌈. hs의 x가 얼굴 앞쪽, z가 바깥
    void Jwi_(Acting a, float w)
    {
        if (w <= 0) return; JipSon.Jwi(a, 1, w > .5f ? .66f : .10f); var r = a.transform.rotation; Vector3 fw = r * Vector3.forward, rt = r * Vector3.right; float e = Mathf.Clamp01(Vector3.Dot(-hs.forward, rt)), low = Mathf.Clamp01(hs.forward.y);      // e는 귀에 간 만큼, low는 상에 누운 만큼
        var z = Vector3.Slerp(Vector3.Lerp(Vector3.up * .8f + rt * .5f, fw + rt * .3f, low).normalized, (fw * .75f + hs.up * .55f).normalized, e); JipSon.Daegi(a, 1, hs.TransformPoint(0, Mathf.Lerp(-.004f, .012f, e), Mathf.Lerp(.022f, -.014f, e)), z, -hs.forward, .014f, Mathf.SmoothStep(0, 1, w), r * new Vector3(-.35f, -1, .7f));
    }

    // 이야기에서 다른 사람이 받을 때. 왼손이 가서 집고, 귀로 가져가고, 줄이 따라감. 비우면 도로 내려놓음
    Acting lent, had; float lentW; public void Lend(Acting a) { if (a) { had = a; Momjit.Crisp(a, .5f); } lent = a; }
    void Lent_()
    {
        lentW = Mathf.MoveTowards(lentW, lent ? 1 : 0, dt * 1.35f); float go = Ease(Mathf.Clamp01(lentW / .34f)), u = Ease(Mathf.Clamp01((lentW - .34f) / .66f)); bool up = u > 0 || lent && go >= 1; if (hs.gameObject.activeSelf != up) { hs.gameObject.SetActive(up); if (cradle) cradle.SetActive(!up); if (!t) t = FindAnyObjectByType<Toucher>(); if (t) Snd("click", .5f, up ? .8f : .7f); }
        var r = had.folk ? had.folk.HeadTurn : had.transform.rotation; var off = had.tall > 1.2f ? new Vector3(-.166f, .116f, .044f) : new Vector3(-.150f, .098f, .040f); var e = Quaternion.LookRotation(r * new Vector3(-1, -.02f, .16f), r * new Vector3(-.10f, .90f, -.40f)); var p = had.Head.position + r * off; var c0 = transform.position + new Vector3(.07f, .02f, 0);
        hs.SetPositionAndRotation(Vector3.Lerp(c0, p, u) + Vector3.up * .16f * Mathf.Sin(u * Mathf.PI), Quaternion.Slerp(Quaternion.LookRotation(Vector3.up, Vector3.forward), e, u)); had.reach2 = hs.TransformPoint(-.030f, -.010f, .046f); had.reachW2 = go; Jwi_(had, go);
        if (up) { var a = transform.position + new Vector3(.02f, -.035f, .03f); var b_ = hs.TransformPoint(0, -.126f, 0); float sag = Mathf.Lerp(.15f, .05f, Mathf.Clamp01(Vector3.Distance(a, b_) / .6f)); var q1 = a + Vector3.up * .03f; var q2 = b_ + hs.up * -.07f + Vector3.down * sag * .8f; for (int i = 0; i < line.Length; i++) { float s = i / (line.Length - 1f), w = 1 - s; line[i] = a * (w * w * w) + q1 * (3 * w * w * s) + q2 * (3 * w * s * s) + b_ * (s * s * s); } cord.Draw(line, _ => .0042f); } else cord.Hide();
        if (!lent && lentW <= 0) { had.reachW2 = 0; Momjit.Crisp(had, 0); JipSon.Jwi(had, 1, Momjit.Auto); had = null; }
    }

    // ── 뭐 할지 ──
    protected override IEnumerator Do()
    {
        if (!hud) hud = FindAnyObjectByType<Hud>(); hud.Show(true); if (home) { yield return Friend(); End(); yield break; }
        Wall_(true); b.tiptoe = 0; Front_(); t.Look(L(.05f, -.08f, .05f)); if (top) Say("어, 남은 돈 있다.", "누가 안 끊고 갔네."); float s = 0; int k = Robot ? 1 : -1; t.talk.Hint("E", "전화 걸기", "왼쪽 단추", "반환구 뒤지기", "S", "그만");
        while (k < 0) { yield return null; s += dt; if (s < .15f) continue; if (Pad.Click) k = 1; else if (Pad.Use) k = 0; else if (Pad.Back || s > .5f && Pad.Move.y < -.5f) k = 2; }
        t.talk.Hint(); if (k == 1) yield return Pick_(); if (k == 0 || Robot) yield return Friend(); End(); if (Robot && Arg("-wait") != "") { t.cam.shooting = false; yield return W(float.Parse(Arg("-wait"))); }
    }
    void Front_() { if (home) Shot(transform.position + Vector3.up * .16f, 1.05f, -.62f, .42f, 40); else Shot(L(.02f, -.10f, .05f), .46f, -.92f, .32f, 38); }
    void Wall_(bool on) { if (Wallet.one) Wallet.one.open = on; }
    void End() { hud.Lines(null); hud.Cards(null); hud.Show(false); Wall_(false); t.talk.Hint(); held = false; JipSon.Jwi(me, 1, Momjit.Auto); ear = 0; twist = 0; me.reachW = me.reachW2 = 0; Momjit.Crisp(me, 0); if (home) { hs.gameObject.SetActive(false); if (cradle) cradle.SetActive(true); } b.Flush(0); me.Face(0); }

    // ── 반환구 ── 마우스 좌우로 손가락이 옆으로, 위로 밀면 안으로. 걸리는 게 있으면 그대로 끌어냄
    IEnumerator Pick_()
    {
        Vector3 F(float x, float d) => L(.100f + x, Mathf.Lerp(-.150f, -.094f, d), -.160f - .036f * Mathf.Min(1, d * 1.6f)); Vector3 C(float x, float d) => L(.100f + x, Mathf.Lerp(-.150f, -.094f, d), -.2005f);
        Shot(L(.085f, -.12f, -.165f), .27f, -.17f, .10f, 58); t.Look(L(.100f, -.10f, -.170f)); me.Go(Peek_, 5); Momjit.Poke(me); yield return Hand(F(0, 0), .35f); Momjit.Crisp(me, .85f); Snd("clack", .25f, 1.5f); aim = true; fix = Vector3.zero;
        bool fresh = Real.Now >= next[spot]; string w = Arg("-poke"); float r = UnityEngine.Random.value; int got = !fresh ? 0 : r < .24f ? 10 : r < .44f ? 50 : r < .59f ? 100 : r < .70f ? 1 : 0; if (w != "" && fresh) got = int.Parse(w); if (fresh) next[spot] = Real.Now + R(170, 300);
        Transform c = null; float cx = R(-.026f, .026f), cd = R(.72f, .95f), x = 0, d = 0, lo = 0, hi = 0, s = 0, tick = 0, idle = 0; bool on = false, hit = !fresh, done = false; void Coin(int won) { c = won == 1 ? Chu("jgum") : won == 100 ? Goods100() : Chu("jco" + won); c.localScale = Vector3.one * 1.2f; c.SetPositionAndRotation(C(cx, cd), Quaternion.Euler(won == 1 ? 0 : won == 100 ? 90 : 0, 40, 0)); } if (got > 0) Coin(got);
        void H() => t.talk.Hint("마우스", "뒤지기", "Space", "한 대 치기", "E", "그만"); H();
        while (!done)
        {
            yield return null; s += dt; var g = Drag(F(x, d), Fr, 1.05f); float dx = Vector3.Dot(g, Rt), dd = Vector3.Dot(g, Vector3.up) / .050f; if (Robot) { float tx = on ? cx : .034f * Mathf.Sin(s * 3.1f), td = on ? 0 : s < .4f ? 0 : c && s > 1.4f ? cd : .8f; if (c && s > 1.4f && !on) tx = cx; dx = Mathf.Clamp(tx - x, -.10f * dt, .10f * dt); dd = Mathf.Clamp(td - d, -2.4f * dt, 2.4f * dt); }
            float wasX = x; x = Mathf.Clamp(x + dx, -.034f, .034f); d = Mathf.Clamp01(d + dd); me.reach = F(x, d) + fix; me.reachW = 1; flap.localRotation = Quaternion.Slerp(flap.localRotation, Quaternion.Euler(74 * Mathf.Clamp01(d * 1.7f), 0, 0), 1 - Mathf.Exp(-24 * dt)); if (d > .45f) { lo = Mathf.Min(lo, x); hi = Mathf.Max(hi, x); } tick += Mathf.Abs(x - wasX); if (tick > .016f && d > .3f) { tick = 0; Snd("tok", .10f, R(1.9f, 2.3f)); }
            if (c && !on && d > cd - .16f && Mathf.Abs(x - cx) < .0095f) { on = true; if (got == 1) { yield return Gum(c); done = true; break; } Snd("coin", .35f, 1.5f); me.Kick(2, 60); Say("어?", "뭐 있다."); }
            if (on && c) { cx = x; cd = Mathf.Min(cd, d); c.position = C(cx, cd) + Vector3.up * .002f; if (cd < .12f) { yield return Take(c, got); done = true; break; } }
            if (Pad.Tap && !on) { yield return Smack(); if (!hit && !c) { hit = true; if (UnityEngine.Random.value < .22f) { got = UnityEngine.Random.value < .6f ? 10 : 100; cx = R(-.02f, .02f); cd = .9f; Coin(got); Snd("coin", .6f, 1.2f); Say("어, 진짜 나왔다!"); } else Say("아야.", "쇠라서 되게 아프네."); } else Say("안 나오네."); H(); }
            if (!c && lo < -.022f && hi > .022f) { idle += dt; if (idle > .5f) { me.Face(4); if (fresh) Say("에이, 없어.", "누가 벌써 뒤졌나 봐."); else Say("아까 뒤졌지.", "또 없네."); yield return W(.9f); break; } }
            if (s > .4f && (Pad.Use || Pad.Back) || Robot && s > 7) break;
        }
        Miss("반환구"); grab = null; if (c) Destroy(c.gameObject); t.talk.Hint(); Momjit.Crisp(me, 0); yield return Over(.25f, u => flap.localRotation = Quaternion.Slerp(flap.localRotation, Quaternion.identity, u)); Snd("clack", .3f, 1.3f); yield return Drop(); me.Off(); me.Face(0); if (!Robot) yield return W(.2f);
    }
    void Miss(string n) { if (Robot && missN > 0) Log($"손끝 {n}: 평균 {missS / missN * 100:0.0}cm, 제일 {missM * 100:0.0}cm"); missN = missS = missM = 0; aim = false; fix = Vector3.zero; }
    static readonly Acting.Pose Dial_ = new Acting.Pose().Hip(0, -.05f, -.05f, 26).Back(14, -6, 0, 10, -6, 0).Head(-6).Hand(.12f, .70f, .38f, -.15f, 1.0f, .10f).Elbow(1, 1.2f, .3f, .5f);
    static readonly Acting.Pose Peek_ = new Acting.Pose().Hip(-.09f, -.09f, -.10f, 16, 0, 8).Back(9, 0, 9, 4, 0, 8).Head(-2, 16).Hand(.10f, .84f, .30f, -.17f, .60f, .10f).Elbow(1, .8f, .3f, .5f).Foot(.02f, 0, .02f, -.03f, 0, -.05f);
    static readonly Acting.Pose Bow = new Acting.Pose().Hip(0, -.01f, -.06f, 30).Back(12, 0, 0, 8, 0, 0).Head(6).Hand(.17f, .56f, .10f, -.15f, 1.0f, .10f).Elbow(1, 1.4f, .3f, .5f), Lean = new Acting.Pose().Hip(.01f, -.012f, -.02f, -3, 0, 2).Back(-2, 4, 0, 2, 4, 0).Head(3, -6).Hand(.15f, .66f, .12f, -.15f, 1.0f, .06f).Elbow(1.1f, 1.4f, .4f, .5f).Foot(.035f, 0, .06f, -.02f, 0, -.02f).Tip(0, 0, 16, -8);
    static Transform Goods100() { var g = new GameObject("백 원").transform; g.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Goods("c100"); g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.goodsMat; return g; }

    IEnumerator Take(Transform c, int won)
    {
        aim = false; t.talk.Hint(); Snd("coin", .7f, 1.1f); Momjit.Nip(me); grab = c; lift = Vector3.zero; me.Face(2); b.Flush(0); float yw = T.eulerAngles.y, to = 150; var a = me.reach; me.Go(Acting.Stand, 6); Momjit.Crisp(me, 1); View_(yw + to);
        void Show(float y) { c.localScale = Vector3.one * 1.7f; lift = Vector3.up * .022f + (t.cam.transform.position - c.position).normalized * .012f; me.reach = Me_(.17f, y, .24f); c.rotation = Quaternion.LookRotation(Vector3.up, t.cam.transform.position - c.position); }
        yield return Over(.36f, u => { T.rotation = Quaternion.Euler(0, yw + to * Ease(u), 0); me.reach = Vector3.Lerp(a, Me_(.17f, .97f, .24f), Ease(u)); c.rotation = Quaternion.LookRotation(Vector3.up, t.cam.transform.position - c.position); });
        Purse.Money(won); Say(won == 100 ? new[] { "와, 백 원이다!", "앗싸, 오락 한 판 하겠다." } : won == 50 ? new[] { "오십 원이면 껌은 사겠다." } : new[] { "에이, 십 원." }); for (float s = 0; s < 1.1f; s += dt) { Show(.97f + .012f * Mathf.Abs(Mathf.Sin(s * 9)) * Mathf.Clamp01(1.4f - s * 2)); yield return null; }
        yield return Over(.3f, u => me.reach = Vector3.Lerp(Me_(.17f, .97f, .24f), Me_(.15f, .52f, .04f), Ease(u))); grab = null; c.gameObject.SetActive(false); Momjit.Nip(me, 0, false); Snd("pusi", .3f, 1.3f); me.reachW = 0; yield return Over(.35f, u => T.rotation = Quaternion.Euler(0, yw + to * (1 - Ease(u)), 0)); Front_();
    }
    Vector3 Me_(float x, float y, float z) => T.TransformPoint(new Vector3(x, y, z));
    IEnumerator Gum(Transform c)
    {
        aim = false; t.talk.Hint(); Snd("pusi", .4f, .7f); me.Face(3); Momjit.Nip(me); grab = c; lift = Vector3.zero; var p = me.reach; yield return Over(.16f, u => me.reach = Vector3.Lerp(p, p + Fr * .05f, u)); Say("으악, 껌이잖아!", "우웩, 껌!");
        float yw = T.eulerAngles.y, to = 150; var a = me.reach; me.Go(Acting.Stand, 6); Momjit.Crisp(me, 1); View_(yw + to); yield return Over(.32f, u => { T.rotation = Quaternion.Euler(0, yw + to * Ease(u), 0); me.reach = Vector3.Lerp(a, Me_(.15f, .86f, .26f), Ease(u)); });
        for (float s = 0; s < .9f; s += dt) { me.reach = Me_(.15f + .030f * Mathf.Sin(s * 36), .86f + .01f * Mathf.Sin(s * 21), .26f); yield return null; } a = me.reach; yield return Over(.25f, u => { me.reach = Vector3.Lerp(a, Me_(.16f, .50f, .07f), Ease(u)); }); grab = null; c.gameObject.SetActive(false); me.Face(4);
        for (int i = 0; i < 3; i++) { yield return Over(.15f, u => me.reach = Me_(.16f, .50f - .07f * Mathf.Sin(u * Mathf.PI), .07f)); Snd("tok", .2f, .7f); } yield return W(.3f); me.reachW = 0; yield return Over(.35f, u => T.rotation = Quaternion.Euler(0, yw + to * (1 - Ease(u)), 0)); Front_();
    }
    IEnumerator Smack() { var a = me.reach; Momjit.Crisp(me, 1); var h = L(.14f, -.10f, .20f); yield return Over(.10f, u => me.reach = Vector3.Lerp(a, h + Fr * .14f + Vector3.up * .05f, Ease(u))); yield return Over(.05f, u => me.reach = Vector3.Lerp(h + Fr * .14f, h, u)); Snd("thud", .5f, 1.4f); Snd("clack", .4f, .8f); var p = body.localPosition; var hc = t.cam; yield return Over(.18f, u => { body.localPosition = p + UnityEngine.Random.insideUnitSphere * .004f * (1 - u); shake = 1 - u; me.reach = h + Fr * .03f * u; }); body.localPosition = p; shake = 0; yield return Over(.16f, u => me.reach = Vector3.Lerp(h, a, Ease(u))); Momjit.Crisp(me, .85f); }

    // ── 고르기 ── A D나 마우스 좌우, 숫자, E
    IEnumerator Choose(string[] s, Action<int> done, int robot = 0, bool out_ = true)
    {
        float x = 0, w = 0; int k = -1; t.talk.Hint("A D", "고르기", "E", "이걸로"); while (true) { yield return null; w += dt; x = Mathf.Clamp(x + Pad.Stroke().x * 6, -.49f, s.Length - .51f); if (K_(Key.A, Key.LeftArrow)) { x = Mathf.Max(0, Mathf.Round(x) - 1); Snd("tok", .3f, 1.3f); } if (K_(Key.D, Key.RightArrow)) { x = Mathf.Min(s.Length - 1, Mathf.Round(x) + 1); Snd("tok", .3f, 1.3f); } for (int i = 0; i < s.Length; i++) if (K_(Key.Digit1 + i)) { k = i; x = i; } int c = Mathf.RoundToInt(x); if (Robot) c = robot; hud.Cards(s, c); if (w > .2f && (Pad.Use || Pad.Click)) k = c; if (Robot && w > .7f) k = robot; if (out_ && Pad.Back) { k = -2; break; } if (k >= 0) break; }
        Snd("press", .4f, 1.1f); hud.Cards(null); t.talk.Hint(); done(k); yield return null;
    }
    static bool K_(params Key[] k) { var b = Pad.Kb; if (b == null) return false; foreach (var q in k) if (b[q].wasPressedThisFrame) return true; return false; }

    // ── 전화 ──
    readonly List<string> tease = new List<string>(); int slip; float nerv; bool fail; string n; int who, f;
    static float Hi(int w) => new[] { .84f, .48f, .70f, 1.0f }[w]; static string Eo(int w) => new[] { "엄마", "아빠", "할머니", "누나" }[w];

    IEnumerator Friend()
    {
        if (!home) Front_(); tease.Clear(); slip = 0; nerv = 0; fail = false; bool geo = spot == 1; f = 0; var L_ = new List<string>(); var id = new List<int>(); if (!geo) for (int i = 0; i < 3; i++) if (!Dongmu.Here(i)) { L_.Add(Name[i] + "네"); id.Add(i); } if (!home) { L_.Add("우리 집"); id.Add(9); }
        int go = 0; if (L_.Count > 1) { int rk = Mathf.Max(0, L_.IndexOf(Arg("-call"))); yield return Choose(L_.ToArray(), k => go = k, rk); if (go < 0) yield break; } f = id[go]; bool mom = f == 9; n = mom ? "" : Name[f];
        float had = home ? 0 : rest[spot], need = 70 - had; int pay = 0; if (!home) { if (Purse.Won < need) { Say(had > 0 ? $"{need:0}원이 모자라네." : "칠십 원도 없네."); me.Face(4); yield return W(1.1f); yield break; } pay = Purse.Won % 100 >= need || Purse.Won < 100 ? (int)need : 100; }
        // 수화기 들고 돈 넣고 누르기
        Front_();         Momjit.Poke(me); held = true; if (home) { hs.gameObject.SetActive(true); if (cradle) cradle.SetActive(false); } Momjit.Crisp(me, 1); yield return Over(.28f, u => me.reachW2 = Ease(u)); Snd("click", .5f, .8f); top = false; yield return Over(.50f, u => ear = u); Momjit.Crisp(me, .6f); b.tiptoe = home ? 0 : spot == 1 ? .9f : .35f;
        if (!home)
        {
            var c = pay == 100 ? Goods100() : Chu("jco10"); c.localScale = Vector3.one * 1.15f; Momjit.Nip(me); var s0 = L(.138f, -.13f, .134f); var up = Quaternion.LookRotation(Rt, Vector3.up); void Hold() => c.SetPositionAndRotation(me.reach - Fr * .012f, pay == 100 ? up : up * Quaternion.Euler(90, 0, 0)); me.reach = Me_(.14f, .55f, .04f);
            yield return Over(.45f, u => { me.reach = Vector3.Lerp(Me_(.14f, .55f, .04f), s0, Ease(u)); me.reachW = Ease(Mathf.Min(1, u * 2)); Hold(); }); yield return Over(.16f, u => { me.reach = s0 - Fr * .026f * u; Hold(); }); Destroy(c.gameObject); Snd("coin", .55f, 1.2f); Purse.Money(-pay); float tot = had + pay; lcd.text = $"{tot:0}"; Momjit.Nip(me, 0, false); Momjit.Poke(me); rest[spot] = tot - 70; since[spot] = Real.Now;
        }
        if (home) me.Go(Dial_, 6); Momjit.Crisp(me, 1); aim = true; fix = Vector3.zero; foreach (char q in mom ? "5527041" : Num[f]) { int k = q == '0' ? 10 : q - '1'; var p = home ? transform.position + new Vector3(-.03f + k % 3 * .02f, -.045f, .02f - k / 3 * .02f) : L(.006f + k % 3 * .040f, -.101f, .128f - k / 3 * .036f); var o = home ? Vector3.up : Fr; var a = me.reach; float w0 = me.reachW; yield return Over(.09f, u => { me.reach = Vector3.Lerp(a, p + o * .022f + fix, u); me.reachW = Mathf.Max(w0, u); }); Sfx.Bip(t.ear, 697 + k * 60, 697 + k * 60, .09f, .05f); yield return Over(.06f, u => me.reach = p + o * .022f * Mathf.Abs(2 * u - 1) + fix); } Miss("번호"); Momjit.Crisp(me, 0);
        yield return Turn_();
        // 신호 가는 동안
        bool self = false; int[] p_ = f == 0 ? new[] { 0, 1 } : f == 1 ? new[] { 0, 2 } : new[] { 1, 3 }; who = mom ? 0 : p_[UnityEngine.Random.Range(0, 2)]; float luck = UnityEngine.Random.value; bool none = !mom && luck < .07f; self = !mom && luck > .80f; string wa = Arg("-who"); if (wa != "") { none = wa == "없음"; self = wa == "본인"; for (int i = 0; i < 4; i++) if (Eo(i) == wa) who = i; }
        int ring = none ? 5 : UnityEngine.Random.Range(2, 4); if (!mom) Say($"제발 {n}가 받아라.", "아줌마가 받으면 뭐라 그러지.", $"{n}야, 니가 받아라."); nerv = mom ? 0 : .15f; if (!mom) me.Face(4);
        for (int i = 0; i < ring; i++) { Sfx.Bip(t.ear, 440, 440, .9f, .025f); for (float s = 0; s < (i == ring - 1 && !none ? 1.05f : 1.7f); s += dt) { Twist(); if (!mom) Beat(dt, .9f + i * .2f); yield return null; } }
        if (none) { Say("안 받네.", "아무도 없나 봐."); yield return W(1.0f); if (!home) { rest[spot] = had; since[spot] = Real.Now; } yield return Hang(had > 0); if (!home) { Snd("coin", .7f, 1); Purse.Money(pay); yield return W(.3f); Say("돈 도로 나왔다."); yield return W(1.0f); } yield break; }
        Snd("click", .4f, 1.2f); if (lcd) lcd.text = $"{rest[spot]:0}"; if (mom) { yield return Mom_(); yield break; }
        if (self) { Hear(f == 0 ? "여보세요?" : f == 1 ? "여보세요! 누구야?" : "여보세요……?", 1.12f); yield return Wait(1.1f); me.Face(2); Say("어? 너야? 아, 살았다.", "휴, 난 또 아줌마인 줄 알았네."); yield return Wait(1.3f); }
        else { yield return Talk_(); if (fail) { yield return Hang(); yield break; } }
        yield return Out_(self);
    }

    // 말할 땐 등을 돌리고 섬. 카메라는 얼굴 앞
    IEnumerator Turn_()
    {
        float a = T.eulerAngles.y, to = home ? 95 : 150; me.Go(Lean, 3); t.Unlook(); Momjit.Crisp(me, 1); float w = me.reachW, tp = b.tiptoe; yield return Over(.55f, u => { T.rotation = Quaternion.Euler(0, a + to * Ease(u), 0); me.reachW = w * (1 - Ease(Mathf.Min(1, u * 2))); b.tiptoe = tp * (1 - Ease(u)); if (u > .2f) View_(a + to); }); View_(a + to); Momjit.Crisp(me, 0);
    }
    void View_(float yaw) { var r = Quaternion.Euler(0, yaw, 0); var at = T.position + Vector3.up * (H + .46f); var q = at + r * new Vector3(.34f, 0, 1.36f) + Vector3.up * .06f; t.cam.shot = new Pose(q, Quaternion.LookRotation(at - Vector3.up * .06f - q)); t.cam.shotFov = 38; t.cam.shooting = true; t.talk.low = false; }
    // 남는 손으로 줄을 꼼
    float tw; void Twist() { tw += dt * (4 + nerv * 7); twist = Mathf.MoveTowards(twist, .8f, dt * 2); var p = Me_(-.055f, .84f, .20f); mid.position = p + T.rotation * new Vector3(Mathf.Cos(tw), Mathf.Sin(tw), 0) * .022f; me.reach = mid.position; me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 3); }
    void Slack() { twist = 0; }
    float beat; bool thump; static AudioClip Dugeun => Sfx.New("두근", .34f, (t, r) => { float A(float x, float f, float k) => x < 0 ? 0 : Mathf.Sin(6.2832f * f * x) * Mathf.Exp(-x * k) * Mathf.Clamp01(x * 300); return (A(t, 58, 26) + A(t - .13f, 48, 24) * .8f) * .95f; });
    // 두근. 뛰고 나서 잠깐이 말이 꼬이는 때. 돌려주는 값이 참이면 꼬인 동안
    bool Beat(float d, float hz) { float was = beat; beat = Mathf.Repeat(beat + d * hz, 1); if (beat < was) { Snd(Dugeun, .30f + nerv * .45f); me.Kick(4, 14 + nerv * 16); } return beat < .34f + .26f * nerv; }
    void Hear(string s, float hi) { t.talk.Hush(); say.position = hs.position - t.cam.transform.right * -.30f; t.talk.Tell(say, s, false, true); if (hi > 0) global::Voice.Say(t.ear, s, hi, .20f); }
    IEnumerator Wait(float s) { for (; s > 0; s -= dt) { Twist(); yield return null; } }

    class Mal { public string s, tw, back, tease; public int k; public Mal(int k, string s, string tw, string back = "", string tease = "") { this.k = k; this.s = s; this.tw = tw; this.back = back; this.tease = tease; } }      // k: 0 맞는 말, 1 실수, 2 거기서 끝, 3 이상하지만 넘어감
    string W_(params string[] s) => s[who];      // 엄마, 아빠, 할머니, 누나

    IEnumerator Talk_()
    {
        string e = Eo(who), sp = $"저 친{n[1]} {n[0]}구인데요."; nerv = new[] { .22f, .45f, .12f, .25f }[who];      // 아빠가 받으면 제일 떨림
        yield return Ask(W_("여보세요?", "여보세요.", "예에, 여보세요오.", "여보세요."), W_("여보세요?", "누구냐니까.", "안 들려, 크게 말해.", "뭐야, 누구세요."), new Mal(0, "안녕하세요.", "안하녕세요."), new Mal(who == 2 ? 2 : 1, "안녕히 계세요.", "안녕히 가세요.", W_("응? 벌써 끊게?", "뭐?", "오냐, 들어가라.", "네? 네에."), "너 전화하자마자 안녕히 계세요 그랬다며?"), new Mal(1, "야, 나와!", "야, 나가!", W_("어딜 나와?", "누가 나와.", "나오긴, 나 방에 있는데.", "나보고 나오라고?"), $"우리 {e}한테 나오라 그랬지?")); if (fail) yield break;
        yield return Ask(W_("누구니?", "누구냐.", "누구라고?", "누군데?"), W_("말을 해야지.", "누구냐고.", "으응?", "안 들려요."), new Mal(0, $"저 {n} 친구인데요.", sp), new Mal(1, $"저 {n}인데요.", $"저 {n}네인데요.", W_($"{n}는 여기서 밥 먹는데?", $"{n}는 내 옆에 있는데.", $"{n}야, 너 언제 나갔냐.", $"{n}라고? 진짜?"), "니가 왜 나야?"), new Mal(1, "엄마, 나.", "아빠, 나.", W_("난 니 엄마 아닌데.", "엄마?", "에미 장 보러 갔다.", "엄마? 나 중학생인데."), $"우리 {e}보고 엄마라 그랬다며?")); if (fail) yield break;
        yield return Ask(W_("그래, 왜?", "왜.", "응, 그래. 왜애?", "아아. 왜?"), W_("얘기해.", "용건이 뭐야.", "뭐라고?", "빨리 말해."), new Mal(0, $"{n} 있어요?", $"{n} 맛있어요?"), new Mal(1, $"{n} 엄마 있어요?", $"{n} 엄마 맛있어요?", W_("내가 엄마잖아.", "엄마는 왜 찾아.", "에미는 왜.", "우리 엄마를 왜?"), "우리 엄마는 왜 찾았어?"), new Mal(1, $"{n} 바꿔.", $"{n} 바꿔 먹어요.", W_("바꿔?", "바꿔라?", "어이구, 급하기도 하다.", "야, 너 몇 살이야."), "반말했다며? 나까지 혼났잖아.")); if (fail) yield break;
        if (UnityEngine.Random.value < .10f && Arg("-who") == "") { Hear(W_($"{n} 학원 갔는데.", $"{n} 없다.", $"{n} 지 애비랑 목욕탕 갔다.", $"{n} 나갔어. 어디 갔는지 몰라."), Hi(who)); yield return Wait(1.8f); Slack(); Bow_(); Said("네. 안녕히 계세요."); yield return W(1.3f); fail = true; yield break; }
        Mal[] m = who switch { 0 => new[] { new Mal(0, "네, 다 했어요.", "네, 다 했는데 안 했어요."), new Mal(1, "숙제 있었어요?", "숙제가 뭐예요?", "알림장 안 봤어?", "너 때문에 나 알림장 검사받았잖아."), new Mal(2, "아니요.", "아니요, 네.", "그럼 하고 놀아야지. 끊는다.") }, 1 => new[] { new Mal(0, "여섯 시요.", "여섯 시간요."), new Mal(1, "깜깜할 때까지요.", "깜깜한 데서요.", "뭐?", "우리 아빠가 여섯 시 되면 바로 들어오래."), new Mal(1, "몰라요.", "아저씨는요?", "모르면 어떡해.", "우리 아빠가 너 웃기대.") }, 2 => new[] { new Mal(0, "네, 먹었어요.", "네, 먹혔어요."), new Mal(3, "아니요.", "아니요, 주세요.", "아이고, 밥도 안 먹고 무슨.", "할머니가 너 이따 밥 먹고 가래."), new Mal(1, "뭐라고요?", "네? 네?", "밥! 밥 먹었냐고!", "할머니가 너 귀 먹었냐 그러던데.") }, _ => new[] { new Mal(0, "아 누나, 바꿔 줘요.", "아 누나, 누나 바꿔 줘요."), new Mal(2, "잘못 걸었습니다.", "잘 걸었습니다.", "네에."), new Mal(1, "진짜요?", "진짜 이사 갔어요?", "어. 이사 갔어.", "우리 누나 아직도 웃어. 니가 믿었다고.") } };
        yield return Ask(W_("숙제는 다 했고?", "몇 시까지 놀 건데.", "밥은 먹었냐?", $"{n}? 그런 애 안 사는데."), W_("했어, 안 했어.", "대답.", "먹었냐고오.", "끊는다?"), m); if (fail) { if (who == 0) end = "했다고 할걸."; if (who == 3) end = "어? 번호 맞는데."; yield break; }
        if (slip >= 3) { Hear(W_($"{n} 지금 바쁘다. 다음에 걸어.", $"{n} 공부한다. 끊어라.", "뭐라는지 하나도 모르겠다. 끊는다.", "너 웃긴다. 다시 걸어."), Hi(who)); yield return Wait(1.7f); fail = true; end = "아, 망했다."; yield break; }
        Hear(W_($"{n}야! 전화!", $"{n}. 전화.", $"{n}야아, 전화 왔다아.", "야, 전화! 니 친구!"), Hi(who)); yield return Wait(1.6f); Slack(); Bow_(); Said("감사합니다."); yield return Wait(1.2f); me.Face(2); nerv = 0; b.Flush(0);
    }
    string end = ""; void Bow_() { StartCoroutine(Bend()); } IEnumerator Bend() { me.Go(Bow, 6); yield return W(.55f); me.Go(Lean, 4); }

    // 어른이 묻고 내가 고름. 마우스 위아래나 W S로 고르고 E나 왼쪽 단추, 숫자는 바로
    IEnumerator Ask(string ask, string again, params Mal[] a)
    {
        for (int i = a.Length - 1; i > 0; i--) { int j = UnityEngine.Random.Range(0, i + 1); (a[i], a[j]) = (a[j], a[i]); }
        me.Face(4); Hear(ask, Hi(who)); yield return Wait(.45f + ask.Length * .05f); int k = -1, mute = 0; bool twd = false; float y = 0, s = 0, lim = 4.6f - 1.6f * nerv, bot = R(.7f, 1.3f); bool good = !Robot || UnityEngine.Random.value < .45f + .55f * Skill; int rk = good ? Array.FindIndex(a, q => q.k == 0) : UnityEngine.Random.Range(0, a.Length); t.talk.Hint("W S", "고르기", "E", "말하기"); beat = .5f; var txt = new string[a.Length];
        while (k < 0)
        {
            yield return null; s += dt; Twist(); bool tang = Beat(dt, .85f + 1.0f * nerv + .22f * s); for (int i = 0; i < a.Length; i++) txt[i] = tang ? a[i].tw : a[i].s; y = Mathf.Clamp(y - Pad.Stroke().y * 7, -.49f, a.Length - .51f); if (K_(Key.W, Key.UpArrow)) y = Mathf.Max(0, Mathf.Round(y) - 1); if (K_(Key.S, Key.DownArrow)) y = Mathf.Min(a.Length - 1, Mathf.Round(y) + 1); int c = Robot ? rk : Mathf.RoundToInt(y); hud.Lines(txt, c, tang ? .5f + nerv : nerv * .25f); b.Flush(Mathf.Clamp01(nerv * .9f)); if (s > .15f && (Pad.Use || Pad.Click)) { k = c; twd = tang; } for (int i = 0; i < a.Length; i++) if (K_(Key.Digit1 + i)) { k = i; twd = tang; }
            if (Robot && s > bot && (!tang || UnityEngine.Random.value < (1 - Skill) * .02f)) { k = rk; twd = tang; }
            if (s > lim) { s = 0; mute++; nerv = Mathf.Min(1, nerv + .18f); hud.Lines(null); if (mute > 1) { Say("어…… 그……"); yield return Wait(.8f); Hear(who == 2 ? "누가 장난치나 보다. 끊는다." : "장난 전화 하지 마라.", Hi(who)); yield return Wait(1.5f); fail = true; end = "말이 안 나왔어."; yield break; } Say("어……", "저기……"); yield return Wait(.7f); Hear(again, Hi(who)); yield return Wait(.6f); }
        }
        hud.Lines(null); t.talk.Hint(); var m = a[k]; Slack(); Snd("press", .3f, 1.2f); if (m.s == "안녕하세요." || m.k == 1 && m.s == "안녕히 계세요.") Bow_(); Said(twd ? m.tw : m.s); me.Face(twd || m.k == 1 ? 3 : 0); yield return Wait(.55f + m.s.Length * .06f); Log($"{ask} / {(twd ? m.tw : m.s)}{(twd ? " (꼬임)" : "")}");
        if (m.k == 2) { Hear(m.back, Hi(who)); yield return Wait(1.6f); fail = true; end = who == 2 ? "진짜 끊었어." : ""; yield break; }
        if (twd && m.k == 0) { slip++; nerv = Mathf.Min(1, nerv + .16f); Hear(m.tw.Contains("맛있") ? "맛있긴 뭐가 맛있어." : m.tw.StartsWith("저 친") ? "친…… 누구?" : W_("뭐라고?", "뭐?", "으응?", "뭐래."), Hi(who)); tease.Add(m.tw.Contains("맛있") ? "내가 맛있냐고 물어봤다며?" : m.tw.StartsWith("저 친") ? $"{m.tw.Substring(2, 5)}가 누구야?" : $"{m.tw.TrimEnd('.')}가 뭐야."); yield return Wait(1.3f); }
        else if (m.k == 1) { slip++; nerv = Mathf.Min(1, nerv + .22f); Hear(m.back, Hi(who)); tease.Add(m.tease); yield return Wait(.7f + m.back.Length * .06f); Say("아, 아니, 그게 아니고요."); yield return Wait(.9f); }
        else if (m.k == 3) { Hear(m.back, Hi(who)); tease.Add(m.tease); yield return Wait(1.6f); }
        me.Face(4);
    }
    void Said(string s) { t.talk.Hush(); t.talk.Tell(me.Head, s, true, true); global::Voice.Say(t.ear, s, 1.12f, .26f); }
    static float Skill { get { var a = Arg("-skill"); return a == "" ? .8f : float.Parse(a, System.Globalization.CultureInfo.InvariantCulture); } } static void Log(string s) { if (Meok.robot) Debug.Log("[전화] " + s); }

    // ── 친구가 받은 다음 ──
    public static readonly (string n, string sc, string sp, string pl)[][] Play_ = {
        new[] { ("딱지치기", "Super", "딱지", "샛별 슈퍼 앞"), ("팽이 싸움", "Mun", "팽이", "새싹문구 앞"), ("모래 뺏기", "Nol", "모래", "은하 놀이터"), ("요요", "Nol", "요요", "은하 놀이터"), ("승부차기", "Nol", "승부차기", "은하 놀이터"), ("알까기", "Super", "알까기", "샛별 슈퍼 앞"), ("미니카 경주", "Mun", "미니카", "새싹문구 앞") },
        new[] { ("긴 줄넘기", "Nol", "줄넘기", "은하 놀이터"), ("얼음땡", "Nol", "얼음땡", "은하 놀이터"), ("수건돌리기", "Nol", "수건", "은하 놀이터"), ("끝말잇기", "Nol", "끝말", "은하 놀이터"), ("무궁화 꽃", "Nol", "무궁화", "은하 놀이터") },
        new[] { ("말뚝박기", "Nol", "말뚝박기", "은하 놀이터"), ("닭싸움", "Nol", "닭싸움", "은하 놀이터"), ("경찰과 도둑", "Nol", "경찰", "은하 놀이터"), ("물총 싸움", "Nol", "물총", "은하 놀이터"), ("오징어 놀이", "Nol", "오징어", "은하 놀이터"), ("피구", "Nol", "피구", "은하 놀이터") } };
    public static int[] Three(int f) { var l = new List<int>(); for (int i = 0; i < Play_[f].Length; i++) l.Add(i); for (int i = l.Count - 1; i > 0; i--) { int j = UnityEngine.Random.Range(0, i + 1); (l[i], l[j]) = (l[j], l[i]); } return l.GetRange(0, 3).ToArray(); }
    static string F_(int f, string a, string b, string c) => f == 0 ? a : f == 1 ? b : c;

    IEnumerator Out_(bool self)
    {
        if (!self) { Hear(F_(f, "어, 왜.", "왜. 빨리 말해.", "어…… 왜?"), 1.12f); yield return Wait(1.0f); } Slack();
        if (!home)
        {
            me.Face(0); Said("공중전화 있는 데로 나와."); yield return Wait(1.4f); Hear(F_(f, "벌써 신발 신었어.", "머리만 묶고 갈게.", "이거 다 먹고 갈게……."), 1.12f); yield return Wait(1.5f); yield return Hang(); Dongmu.Come(f, t, tease.Count > 0 ? tease[tease.Count - 1] : ""); yield break;
        }
        me.Face(0); Said("나와. 놀자."); yield return Wait(1.0f); Hear(F_(f, "뭐 하게?", "뭐 할 건데?", "뭐 하는데……?"), 1.12f); yield return Wait(.8f); var th = Three(f); int k = 0; yield return Choose(new[] { Play_[f][th[0]].n, Play_[f][th[1]].n, Play_[f][th[2]].n }, x => k = x, 0, false); var g = Play_[f][th[k]]; Said(g.n + "!"); yield return Wait(1.0f); Hear(F_(f, "그거 내가 이겨.", "늦으면 나 먼저 한다.", "나 먼저 가 있을게……."), 1.12f); yield return Wait(1.4f);
        if (tease.Count > 0) { Hear(tease[tease.Count - 1], 1.12f); me.Face(5); yield return Wait(1.7f); Said("끊어!"); yield return Wait(.7f); } yield return Hang(); int go = 1; yield return Choose(new[] { "지금 나가기", "이따가" }, x => go = x, 1); if (go == 0) Trip.To(g.sc, g.sp, g.pl, t.talk.font);
    }

    // 엄마한테 걸기
    IEnumerator Mom_()
    {
        bool geo = spot == 1; Hear("여보세요?", Hi(0)); yield return Wait(1.0f); Slack(); Said(geo ? Pick__("엄마, 여기 사람 진짜 많아!", "엄마, 우리 지금 텔레비전에 나올지도 몰라!") : Pick__("엄마, 나 놀이터에서 더 놀아도 돼?", "엄마, 오늘 저녁 뭐야?")); yield return Wait(1.9f); Hear(geo ? Pick__("차 조심하고 덕배랑 꼭 붙어 다녀.", "몇 시에 올 건데? 막차 끊긴다.", "너 거기 어디니! 얼른 안 와?", "올 때 전화해. 아빠 보낼게.") : Pick__("여섯 시까지 들어와.", "됐고, 숙제는 했니?", "저녁 먹을 때 됐다. 들어와.", "올 때 두부 한 모 사 와."), Hi(0)); yield return Wait(2.0f); Said("네에."); yield return Wait(.7f); yield return Hang();
    }
    static string Pick__(params string[] s) => s[UnityEngine.Random.Range(0, s.Length)];

    // 끊기. 돈이 남았으면 수화기를 위에 올려 둘 수 있음
    IEnumerator Hang(bool keep = false)
    {
        Slack(); hud.Lines(null); hud.Cards(null); float yaw = T.eulerAngles.y; bool up = keep; float left = home ? 0 : rest[spot]; if (lcd) lcd.text = left > 0 ? $"{left:0}" : "";
        me.reachW = 0; Momjit.Crisp(me, 1); yield return Over(.45f, u => T.rotation = Quaternion.Euler(0, yaw + Mathf.DeltaAngle(yaw, Face) * Ease(u), 0)); Front_(); Momjit.Crisp(me, 0);
        if (left > 0 && !keep) { t.talk.Hint("E", "끊기", "왼쪽 단추", $"{left:0}원 남겨 두기"); for (float s = 0; ; s += dt) { yield return null; if (s > .15f && Pad.Click || Robot && s > 1) { up = true; break; } if (s > .15f && (Pad.Use || Pad.Back)) break; } t.talk.Hint(); }
        top = up; b.tiptoe = up ? .8f : 0; yield return Over(.45f, u => ear = 1 - u); Snd("clack", up ? .3f : .55f, up ? 1.2f : .8f); if (!up && !home) { rest[spot] = 0; lcd.text = ""; } since[spot] = Real.Now; held = false; JipSon.Jwi(me, 1, Momjit.Auto); if (home) { hs.gameObject.SetActive(false); if (cradle) cradle.SetActive(true); } yield return Over(.25f, u => { me.reachW2 = 1 - Ease(u); b.tiptoe *= 1 - u; }); me.Off(); b.Flush(0);
        if (end != "") { me.Face(4); Say(end); end = ""; yield return W(1.3f); } else if (up && !keep && left > 0) { Say("다음 사람 써라."); yield return W(.8f); } me.Face(0);
    }
}

// 불러낸 친구. 계단이나 정문에서 뛰어와서 한마디 하고 따라다님. E를 누르면 뭐 하고 놀지 고름
public class Dongmu : Ch
{
    static readonly Dongmu[] all = new Dongmu[3]; int f; Acting a; bool here, busy; float sp, turn, quiet; string joke;
    static readonly Vector2[][] way = { new[] { new Vector2(-9, -1), new Vector2(-9, -3.4f), new Vector2(-6.8f, -4.2f), new Vector2(-6.8f, -10.2f), new Vector2(9.4f, -13.2f) }, new[] { new Vector2(9, -1), new Vector2(9, -3.4f), new Vector2(10.3f, -5.2f), new Vector2(10.6f, -12.4f) }, new[] { new Vector2(19.6f, -9), new Vector2(13.2f, -10.6f), new Vector2(12.2f, -12.6f) } };
    public static bool Here(int i) => all[i] && all[i].here;
    public static void Lay(Toucher t)
    {
        foreach (var x in FindObjectsByType<FolkAnim>(FindObjectsInactive.Include, FindObjectsSortMode.None)) { int i = Array.IndexOf(Jeonhwa.Id_, x.name); if (i < 0) continue; x.gameObject.SetActive(false); var d = Put<Dongmu>(Jeonhwa.Name[i] + "랑 놀기", x.transform.position, x.transform.position, 1.15f, 1.35f); d.f = i; d.a = x.GetComponent<Acting>(); d.off = true; all[i] = d; }
    }
    public static void Come(int i, Toucher t, string joke) { var d = all[i]; if (!d) { Debug.LogWarning("불러낼 애 없음: " + i); return; } d.t = t; d.joke = joke; d.here = d.busy = true; d.a.gameObject.SetActive(true); ChDan.taken.Add(d.a); d.StartCoroutine(d.Run_()); }

    IEnumerator Run_()
    {
        var w = way[f]; a.transform.SetPositionAndRotation(V(w[0].x, w[0].y), Quaternion.Euler(0, 180, 0)); a.folk.look = null; yield return W(R(1.2f, 2.2f)); for (int i = 1; i < w.Length; i++) yield return Leg(V(w[i].x, w[i].y));
        while ((T.position - a.transform.position).magnitude > 1.25f) { Step(T.position, 3.0f); yield return null; } a.folk.speed = sp = 0; Turn(); yield return W(.25f); if (joke != "") { a.Face(2); Tell(a.folk, joke); yield return W(1.9f); a.Face(0); Say("아, 하지 마.", "그거 애들한테 말하지 마."); yield return W(1.2f); } Tell(a.folk, f == 0 ? "야, 뭐 할 거냐? 뭘 해도 내가 이긴다." : f == 1 ? "나 나왔어. 빨리 정해." : "헉헉, 나 뛰어왔어……."); a.folk.look = Head(b_()); a.folk.lookRange = 6; busy = false; off = false; if (Robot) Debug.Log("[전화] " + Jeonhwa.Name[f] + " 나옴"); joke = "";
    }
    FolkAnim b_() => t.body; new Transform T => t.transform;
    IEnumerator Leg(Vector3 to) { for (float s = 0; s < 14; s += dt) { var d = to - a.transform.position; d.y = 0; if (d.magnitude < .35f) break; Step(to, 3.3f); yield return null; } }
    void Turn() { var d = T.position - a.transform.position; d.y = 0; if (d.sqrMagnitude > .01f) a.transform.rotation = Quaternion.RotateTowards(a.transform.rotation, Quaternion.LookRotation(d), 420 * dt); }
    // 앞이 막혔으면 옆으로 비껴 감
    void Step(Vector3 to, float v)
    {
        var x = a.transform; var d = to - x.position; d.y = 0; var h = d.normalized; bool Block(Vector3 q) => Physics.SphereCast(x.position + Vector3.up * .55f, .17f, q, out var hit, .55f, ~(1 << 2), QueryTriggerInteraction.Ignore) && hit.transform.root != T.root; if (Block(h)) foreach (float g in new[] { 35f, -35, 70, -70, 105, -105 }) { var q = Quaternion.Euler(0, g + turn, 0) * h; if (!Block(q)) { h = q; break; } }
        sp = Mathf.MoveTowards(sp, v, 7 * dt); x.position += h * sp * dt; a.folk.speed = sp; x.rotation = Quaternion.RotateTowards(x.rotation, Quaternion.LookRotation(h), 540 * dt);
    }
    void Update()
    {
        if (!here || !a) return; transform.position = stand = a.transform.position; if (busy || mine) return; var d = T.position - a.transform.position; d.y = 0; float g = d.magnitude; if (sp > .05f ? g > 1.15f : g > 1.9f) Step(T.position, Mathf.Clamp(g * 1.3f, 1.2f, 3.6f)); else { sp = Mathf.MoveTowards(sp, 0, 9 * dt); a.folk.speed = sp; Turn(); }
        if ((quiet -= dt) < 0) { quiet = R(14, 26); if (g < 3 && !t.walk.busy && !t.talk.Telling(false) && quiet < 20) Tell(a.folk, f == 0 ? new[] { "야, 너 아까부터 어디 가냐?", "나 저녁 먹기 전에 들어가야 된다." } : f == 1 ? new[] { "아, 뭐 할 건데!", "놀이터 가자니까." } : new[] { "우리 어디 가……?", "나 배고픈데……." }); }
    }
    protected override bool Walks => false;
    protected override IEnumerator Do()
    {
        var hud = FindAnyObjectByType<Hud>(); hud.Show(true); a.folk.speed = 0; var d = a.transform.position - T.position; d.y = 0; var r0 = T.rotation; var r1 = Quaternion.LookRotation(d); yield return Over(.25f, u => { T.rotation = Quaternion.Slerp(r0, r1, u); Turn(); }); var g = Jeonhwa.Three(f); var s = new[] { Jeonhwa.Play_[f][g[0]].n, Jeonhwa.Play_[f][g[1]].n, Jeonhwa.Play_[f][g[2]].n, "이따가" }; int k = -1; float x = 0, w = 0; t.talk.Hint("A D", "고르기", "E", "이걸로");
        while (k < 0) { yield return null; w += dt; Turn(); x = Mathf.Clamp(x + Pad.Stroke().x * 6, -.49f, 3.49f); var kb = Pad.Kb; if (kb != null) { if (kb.aKey.wasPressedThisFrame) x = Mathf.Max(0, Mathf.Round(x) - 1); if (kb.dKey.wasPressedThisFrame) x = Mathf.Min(3, Mathf.Round(x) + 1); } int c = Mathf.RoundToInt(x); hud.Cards(s, c); if (w > .2f && (Pad.Use || Pad.Click)) k = c; if (Pad.Back || Robot && w > 1) k = 3; }
        hud.Cards(null); hud.Show(false); t.talk.Hint(); Snd("press", .4f, 1.1f); if (k == 3) { Say("이따가."); yield break; } var q = Jeonhwa.Play_[f][g[k]]; Say(q.n + " 하자."); yield return W(.8f); Tell(a.folk, f == 0 ? "그거 내가 제일 잘해." : f == 1 ? "가. 내가 먼저 할 거야." : "천천히 가자……."); yield return W(.9f); Trip.To(q.sc, q.sp, q.pl, t.talk.font);
    }
}
