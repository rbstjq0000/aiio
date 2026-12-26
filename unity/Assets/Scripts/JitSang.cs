using System.Collections;
using UnityEngine;

// 상가에서 하는 짓. 분식 사 먹기, 비디오 고르고 빌리고 갖다 넣기. 빌린 건 집 텔레비전에서 봄(Film)
public partial class Jit
{
    public Texture film; public GameObject[] cases; public Ajeossi cook; public Vector3 pan, bin, desk; public float deskYaw; public Vector3[] deskVia = new Vector3[0];
    static readonly Color32 Cream = new Color32(238, 232, 220, 255), Sauce = new Color32(196, 44, 16, 255), Rice = new Color32(232, 112, 62, 255), Pick_ = new Color32(222, 190, 134, 255);
    static readonly System.Collections.Generic.Dictionary<Vector3Int, Mesh> cups = new System.Collections.Generic.Dictionary<Vector3Int, Mesh>();
    // 위가 넓은 종이컵. 속도 보임
    static Mesh Cup(float a, float b, float h)
    {
        var key = Vector3Int.RoundToInt(new Vector3(a, b, h) * 1e4f); if (cups.TryGetValue(key, out var m) && m) return m; const int N = 28; var p = new System.Collections.Generic.List<Vector3>(); var t = new System.Collections.Generic.List<int>();
        void Ring(float r0, float y0, float r1, float y1, bool inside) { int s = p.Count; for (int i = 0; i <= N; i++) { float q = i * Mathf.PI * 2 / N; var d = new Vector3(Mathf.Cos(q), 0, Mathf.Sin(q)); p.Add(d * r0 + Vector3.up * y0); p.Add(d * r1 + Vector3.up * y1); } for (int i = 0; i < N; i++) { int k = s + i * 2; if (inside) t.AddRange(new[] { k, k + 2, k + 1, k + 1, k + 2, k + 3 }); else t.AddRange(new[] { k, k + 1, k + 2, k + 1, k + 3, k + 2 }); } }
        Ring(b, 0, a, h, false); Ring(b * .95f, .001f, a * .96f, h, true); Ring(0, .001f, b, .001f, false); Ring(a * .96f, h, a * 1.05f, h + .001f, true); Ring(a * 1.05f, h + .001f, a, h - .003f, true); m = new Mesh { name = "컵" }; m.SetVertices(p); m.SetTriangles(t, 0); m.RecalculateNormals(); m.RecalculateBounds(); return cups[key] = m;
    }
    static Transform Bit(Transform up, Mesh m, Color32 c, Vector3 at, Vector3 size, float smooth = .8f) { var g = new GameObject("조각").transform; g.SetParent(up, false); g.localPosition = at; g.localScale = size; g.gameObject.AddComponent<MeshFilter>().sharedMesh = m; g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.Plain(c, smooth); return g; }
    Transform Hold2 => t.transform; Vector3 At(float x, float y, float z) => t.transform.position + t.transform.rotation * new Vector3(x, y, z);
    bool Pay(int n, string poor) { if (Purse.Won >= n) return true; Say(poor); return false; }
    void Cook(string s) => t.talk.Tell(cook ? cook.Head : transform, s, false, true);
    // 다 먹은 것은 옆 쓰레기통에
    IEnumerator Toss(Transform g) { g.SetParent(null, true); var a = g.position; me.reachW2 = 0; Snd("hwik", .25f, 1.3f); yield return Over(.42f, u => { g.position = Vector3.Lerp(a, bin, u) + Vector3.up * .34f * Mathf.Sin(u * Mathf.PI); g.Rotate(700 * dt, 0, 200 * dt); }); Snd("teok", .4f, 1.4f); Destroy(g.gameObject); }
    // 받아 들고 길 쪽으로 돌아서서 먹음. 카메라는 얼굴이 보이게 옆앞으로
    IEnumerator Turn_(System.Action hold) { float a = t.transform.eulerAngles.y, b = yaw + 158; yield return Over(.45f, u => { t.transform.rotation = Quaternion.Euler(0, Mathf.LerpAngle(a, b, Ease(u)), 0); hold(); }); var f = t.transform.forward; var p = t.transform.position; t.cam.shot = new Pose(p + f * 1.45f + t.transform.right * .62f + Vector3.up * 1.18f, Quaternion.LookRotation(-f * 1.45f - t.transform.right * .72f - Vector3.up * .22f)); t.cam.shotFov = 38; t.cam.shooting = true; }
    // 한 입
    IEnumerator Bite(Vector3 from, System.Action<float> each) { yield return Over(.30f, u => { me.reach = Vector3.Lerp(from, t.body.Mouth + t.transform.rotation * new Vector3(.05f, -.05f, .07f), Ease(u)); me.reachW = 1; each(u); }); Snd("bite", .35f, Random.Range(.9f, 1.15f)); me.Kick(12, 60); }

    // ── 컵떡볶이 ── 이쑤시개로 하나씩. 급하게 먹으면 뎀
    IEnumerator CupTok()
    {
        if (!Pay(300, "삼백 원 없다.")) { yield return W(.8f); yield break; }
        Say("컵떡볶이 하나 주세요."); yield return W(.9f); Purse.Money(-300); Snd("coin", .5f); var bun = cook ? cook.GetComponent<Bunsik>() : null; var c = new GameObject("컵").transform; prop = c; Bit(c, Cup(.040f, .029f, .085f), Cream, Vector3.zero, Vector3.one, .3f); var top = Bit(c, Stuff.One.Rod, Sauce, new Vector3(0, .004f, 0), new Vector3(.055f, .002f, .055f), .9f); var toks = new Transform[6]; int left = 6;
        for (int i = 0; i < 6; i++) { float q = i * 1.9f; toks[i] = Bit(c, Stuff.One.Rod, Rice, new Vector3(Mathf.Cos(q) * .013f, .070f + i * .004f, Mathf.Sin(q) * .013f), new Vector3(.015f, .022f, .015f), .85f); toks[i].localRotation = Quaternion.Euler(70 - i * 9, i * 71, 0); toks[i].gameObject.SetActive(false); }
        // 아주머니가 퍼 담음
        var give = pan + Vector3.up * .16f + transform.forward * .16f; if (bun) bun.busy = true; c.position = pan + Vector3.up * .10f - transform.forward * .16f; for (int i = 0; i < 6; i++) { if (cook && i % 2 == 0) { cook.right = pan + transform.right * .06f; yield return W(.20f); Snd("jjuk", .22f, 1.2f); cook.right = c.position + Vector3.up * .12f; yield return W(.20f); } toks[i].gameObject.SetActive(true); top.localPosition = new Vector3(0, .010f + i * .010f, 0); top.localScale = new Vector3(.054f + i * .004f, .002f, .054f + i * .004f); }
        Cook(new[] { "뜨겁다. 불어 먹어.", "흘리지 말고.", "국물 더 줄까?" }[turn % 3]); var from = c.position; Vector3 L() => At(-.055f, .84f, .25f); var hand0 = At(-.17f, .62f, .06f); yield return Over(.5f, u => { c.position = Vector3.Lerp(from, give, Ease(u)); if (cook) cook.left = c.position; me.reach2 = Vector3.Lerp(hand0, give - Vector3.up * -.03f, Ease(u)); me.reachW2 = Ease(u); }); if (bun) bun.busy = false;
        void Cup_() { me.reach2 = Vector3.Lerp(me.reach2, L(), 1 - Mathf.Exp(-8 * dt)); me.reachW2 = 1; c.SetPositionAndRotation(me.reach2 + t.transform.rotation * new Vector3(.02f, -.035f, .025f), t.transform.rotation); } t.Unlook(); yield return Turn_(Cup_);
        var pk = Rod(Pick_, new Vector3(.0022f, .045f, .0022f)); pk.SetParent(c, true); float hot = 1.6f; var r = me.Palm; void Pk() { var d = (me.reach - (c.position + Vector3.up * .06f)).normalized; pk.SetPositionAndRotation(me.reach + t.transform.rotation * new Vector3(-.02f, -.035f, .03f), Quaternion.LookRotation(t.transform.right, Vector3.up) * Quaternion.Euler(0, 0, 14)); }
        t.talk.Hint("E", "집어 먹기"); while (left > 0)
        {
            float s = 0; while (true) { yield return null; s += dt; hot -= dt * .5f; Cup_(); me.reach = Vector3.Lerp(me.reachW > .01f ? me.reach : me.Palm, c.position + Vector3.up * .15f + t.transform.right * .05f, 1 - Mathf.Exp(-9 * dt)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 5); Pk(); if (s > .12f && (Pad.Use || Pad.Click || Meok.robot && s > .6f)) break; }
            var tk = toks[--left]; var a = me.reach; var down = c.position + Vector3.up * .105f + t.transform.right * .012f; yield return Over(.14f, u => { Cup_(); me.reach = Vector3.Lerp(a, down, Ease(u)); Pk(); }); Snd("jjuk", .18f, 1.5f); tk.SetParent(pk, true); tk.position = pk.position - Vector3.up * .042f; yield return Bite(down, _ => { Cup_(); Pk(); }); Destroy(tk.gameObject); top.localPosition -= Vector3.up * .006f;
            if (s < .35f && hot > 0) { hot += .8f; Say("앗 뜨!", "하, 하, 뜨거."); me.Kick(12, -140); me.Kick(1, .5f); Snd("blow", .25f, 1.3f); yield return Over(.55f, _ => { Cup_(); Pk(); }); }
            else if (left == 3) Say("맵다.", "맛있다."); for (int i = 0; i < 2; i++) { me.Kick(12, 45); yield return Over(.13f, _ => { Cup_(); Pk(); }); }
        }
        // 국물까지
        t.talk.Hint("E", "국물 마시기"); yield return Until(.3f, () => { Cup_(); Pk(); }); Destroy(pk.gameObject); t.talk.Hint(); yield return Drop(.2f); var c0 = me.reach2; float tip = 0; yield return Over(.35f, u => { me.reach2 = Vector3.Lerp(c0, t.body.Mouth + t.transform.rotation * new Vector3(-.01f, -.03f, .075f), Ease(u)); tip = 62 * Ease(u); c.SetPositionAndRotation(me.reach2, t.transform.rotation * Quaternion.Euler(-tip, 0, 0)); }); Snd("dip", .4f, 1.5f); me.Kick(12, -60); yield return Over(.7f, _ => { }); Destroy(top.gameObject); Say(turn == 0 ? "국물이 제일 맛있어." : "아, 맵다. 물."); yield return Toss(c);
    }

    // ── 떡꼬치 ── 위에서부터 하나씩 빼 먹음
    IEnumerator Kko()
    {
        if (!Pay(300, "돈이 모자라네.")) { yield return W(.8f); yield break; }
        Say("떡꼬치 하나요."); yield return W(.8f); Purse.Money(-300); Snd("coin", .5f); Cook(turn % 2 == 0 ? "양념 많이?" : "막대기 조심하고."); var c = new GameObject("떡꼬치").transform; prop = c; Bit(c, Stuff.One.Rod, Pick_, Vector3.zero, new Vector3(.004f, .12f, .004f), .3f); var six = new Transform[6]; for (int i = 0; i < 6; i++) { six[i] = Bit(c, Stuff.One.Rod, i % 2 == 0 ? Sauce : new Color32(208, 60, 24, 255), new Vector3(0, -.022f + i * .024f, 0), new Vector3(.021f, .030f, .021f), .9f); six[i].localRotation = Quaternion.Euler(0, 0, 90); }
        c.position = transform.position; yield return Hand(transform.position, .35f); Snd("tok", .3f); void Hold(float tilt) => c.SetPositionAndRotation(me.reach + t.transform.rotation * new Vector3(-.01f, .055f, .03f), t.transform.rotation * Quaternion.Euler(tilt, 0, 18)); Vector3 R() => At(.10f, .88f, .24f); var a = me.reach; yield return Over(.4f, u => { me.reach = Vector3.Lerp(a, R(), Ease(u)); Hold(10); }); t.Unlook(); yield return Turn_(() => { me.reach = R(); Hold(10); }); t.talk.Hint("E", "한 입");
        for (int i = 5; i >= 0; i--) { float s = 0; while (true) { yield return null; s += dt; me.reach = Vector3.Lerp(me.reach, R(), 1 - Mathf.Exp(-9 * dt)); me.reachW = 1; Hold(10); if (s > .15f && (Pad.Use || Pad.Click || Meok.robot && s > .5f)) break; } a = me.reach; var to = t.body.Mouth + t.transform.rotation * new Vector3(.045f, -.055f - (.055f + i * .012f), .05f); yield return Over(.24f, u => { me.reach = Vector3.Lerp(a, to, Ease(u)); Hold(10 + 30 * Ease(u)); }); Destroy(six[i].gameObject); Snd("bite", .4f, Random.Range(.9f, 1.2f)); me.Kick(12, 70); if (i == 3) Say("입에 다 묻었다.", "바삭바삭하다."); for (int k = 0; k < 2; k++) { me.Kick(12, 45); yield return Over(.12f, u => Hold(40 - 30 * u)); } }
        t.talk.Hint(); yield return Drop(.15f); yield return Toss(c);
    }

    // ── 슬러시 ── 꼭지를 직접 눌러 담음. 넘치면 손에 묻고, 급하게 빨면 머리가 띵함
    static readonly Color32[] Ice = { new Color32(70, 178, 212, 255), new Color32(238, 124, 36, 255) };
    IEnumerator Slush()
    {
        if (!Pay(300, "삼백 원 있어야 되는데.")) { yield return W(.8f); yield break; }
        int pick = 0; float s = 0; bool free = false; t.talk.Hint("E", "소다", "A D", "맛 고르기"); while (true) { yield return null; s += dt; float m = Pad.Move.x; if (Mathf.Abs(m) < .2f) free = true; else if (free) { free = false; pick = m > 0 ? 1 : 0; Snd("tok", .25f); t.talk.Hint("E", pick == 0 ? "소다" : "오렌지", "A D", "맛 고르기"); } me.reach = Vector3.Lerp(me.reachW > .01f ? me.reach : me.Palm, Tap_(pick) + transform.forward * .05f, 1 - Mathf.Exp(-8 * dt)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 4); if (s > .3f && Pad.Use || Meok.robot && s > 1) break; if (Pad.Back) { t.talk.Hint(); yield return Drop(); yield break; } }
        if (Meok.robot) pick = turn % 2; Purse.Money(-300); Snd("coin", .5f); var c = new GameObject("컵").transform; prop = c; Bit(c, Cup(.042f, .031f, .10f), new Color32(232, 240, 244, 255), Vector3.zero, Vector3.one, .5f); var ice = Bit(c, Stuff.One.Rod, Ice[pick], Vector3.zero, Vector3.zero, .7f); var l0 = At(-.17f, .62f, .06f); var under = Tap_(pick) - Vector3.up * .165f + transform.forward * .02f; float full = 0; bool over = false;
        void Fill() { float h = Mathf.Clamp01(full) * .095f; ice.localScale = full <= .01f ? Vector3.zero : new Vector3(.060f + .020f * Mathf.Clamp01(full), h / 2, .060f + .020f * Mathf.Clamp01(full)); ice.localPosition = new Vector3(0, .002f + h / 2 + Mathf.Max(0, full - 1) * .05f, 0); }
        yield return Over(.35f, u => { me.reach2 = Vector3.Lerp(l0, under + Vector3.up * .03f, Ease(u)); me.reachW2 = Ease(u); c.position = under + t.transform.rotation * new Vector3(0, 0, .02f * (1 - u)); }); var drip = Rod(Ice[pick], new Vector3(.016f, .05f, .016f)); drip.localScale = Vector3.zero; t.talk.Hint("E", "누르고 있으면 나옴"); s = 0; float idle = 0; bool begun = false;
        while (idle < .9f || !begun) { yield return null; s += dt; bool on = Held || Meok.robot && s > .4f && full < .93f; if (!begun && s > 6) break; if (on) { begun = true; idle = 0; full += dt * .42f; if (Time.frameCount % 14 == 0) Snd("sabak", .16f, .8f); } else idle += dt; me.reach = Tap_(pick) + Vector3.down * (on ? .012f : 0) + transform.forward * .03f; float y = Tap_(pick).y - .02f, lo = c.position.y + Mathf.Clamp01(full) * .095f; drip.localScale = on ? new Vector3(.018f, Mathf.Max(.004f, (y - lo) / 2), .018f) : Vector3.zero; drip.position = new Vector3(c.position.x, (y + lo) / 2, c.position.z); Fill(); if (full > 1.12f && !over) { over = true; Say("어어, 넘친다!"); Snd("splash", .3f, 1.4f); idle = 1; break; } }
        Destroy(drip.gameObject); t.talk.Hint(); if (full < .3f) Say("너무 조금 담았다."); else if (over) Say("손 다 묻었다."); yield return Drop(.2f);
        var st = Bit(c, Stuff.One.Rod, new Color32(226, 60, 60, 255), new Vector3(.010f, .10f, 0), new Vector3(.007f, .075f, .007f), .5f); st.localRotation = Quaternion.Euler(0, 0, -9); var a = me.reach2; t.Unlook(); Vector3 Rest() => At(-.05f, .86f, .23f); Vector3 Up_() => t.body.Mouth + t.transform.rotation * new Vector3(-.018f, -.135f, .075f); void Hold() => c.SetPositionAndRotation(me.reach2 - Vector3.up * .035f + t.transform.rotation * new Vector3(.015f, 0, .015f), t.transform.rotation); yield return Over(.4f, u => { me.reach2 = Vector3.Lerp(a, Rest(), Ease(u)); Hold(); }); yield return Turn_(() => { me.reach2 = Rest(); Hold(); }); full = Mathf.Clamp01(full);
        float cold = 0; bool hurt = false; s = 0; t.talk.Hint("E", "누르고 있으면 빨아 먹음"); while (full > .02f)
        {
            yield return null; s += dt; bool on = Held || Meok.robot && s % 2.6f < 2.2f; me.reach2 = Vector3.Lerp(me.reach2, on ? Up_() : Rest(), 1 - Mathf.Exp(-10 * dt)); me.reachW2 = 1; Hold(); if (Pad.Back || s > 40) break; if (on && (me.reach2 - Up_()).magnitude < .03f) { full -= dt * .17f; cold += dt; if (Time.frameCount % 11 == 0) Snd("sabak", .12f, 1.5f); Fill(); } else cold = Mathf.MoveTowards(cold, 0, dt * 1.4f);
            if (cold > 1.9f) { cold = 0; hurt = true; Say("으, 머리 띵해."); me.Kick(12, -120); Snd("wob", .2f, 1.4f); var h0 = me.Palm; yield return Over(1.3f, u => { me.reach2 = Vector3.Lerp(me.reach2, Rest(), 1 - Mathf.Exp(-9 * dt)); Hold(); float k = Mathf.Min(1, Mathf.Sin(u * Mathf.PI) * 2.2f); me.reach = Vector3.Lerp(h0, me.Head.position + t.transform.rotation * new Vector3(.10f, .17f, .07f), Ease(k)); me.reachW = k; me.Kick(12, Mathf.Sin(u * 40) * 4); }); me.reachW = 0; }
        }
        Snd("jjeok", .3f, 1.6f); Say(pick == 0 ? "혀 파래졌지?" : hurt ? "아직도 머리 아파." : "다 먹었다."); t.talk.Hint(); yield return W(.4f); yield return Toss(c);
    }
    Vector3 Tap_(int i) => transform.position + transform.right * (i == 0 ? .125f : -.125f); bool Held { get { var k = UnityEngine.InputSystem.Keyboard.current; var g = UnityEngine.InputSystem.Gamepad.current; return k != null && k.eKey.isPressed || g != null && g.buttonWest.isPressed || Pad.Hit; } }

    // ── 비디오 ── 표지를 훑다가 하나 뽑아서 뒤집어 보고, 계산대에서 빌림
    static readonly (int won, string say)[] Tapes = { (1000, "두 편이나 들었네."), (500, "열두 개를 언제 다 봐."), (500, "이거 유치원 때 봤는데."), (1000, "우리 학교는 4학년 화장실이 무서운데."), (1000, "덕배가 이거 재밌댔어."), (500, "뽀뽀하는 거잖아."), (500, "차 멋있다."), (500, "엄마가 보던 거다."), (1000, "이빨 봐.") };
    IEnumerator Tape()
    {
        if (Purse.tape >= 0) { Say("빌린 거부터 갖다줘야 되는데."); yield return W(1); yield break; }
        int k = 4, n = cases.Length; var home = System.Array.ConvertAll(cases, q => q.transform.position); var rot = cases[0].transform.rotation; var mid = transform.position; var f = transform.forward; t.cam.shot = new Pose(mid + f * .36f + Vector3.up * .15f, Quaternion.LookRotation(-f * .36f - Vector3.up * .11f)); t.cam.shotFov = 62; t.cam.shooting = true; t.talk.low = true; float s = 0; bool free = false, spun = false; int got = -1; void Mark() => t.talk.Hint("E", "꺼내 보기", "A D", "고르기", Pad.Name("Q"), "그만"); Mark();
        while (true)
        {
            yield return null; s += dt; float m = Pad.Move.x; if (Mathf.Abs(m) < .2f) free = true; else if (free) { free = false; k = Mathf.Clamp(k + (m > 0 ? 1 : -1), 0, n - 1); Snd("tok", .3f, 1.2f); } if (Meok.robot && s > .5f && k != turn % n) k = turn % n; for (int i = 0; i < n; i++) cases[i].transform.position = Vector3.Lerp(cases[i].transform.position, home[i] + (i == k ? Vector3.up * .035f + f * .03f : Vector3.zero), 1 - Mathf.Exp(-14 * dt)); me.reach = Vector3.Lerp(me.reachW > .01f ? me.reach : me.Palm, home[k] + Vector3.up * .20f + f * .06f, 1 - Mathf.Exp(-9 * dt)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 4); if (Pad.Again || Pad.Back) break; if (!(s > .3f && Pad.Use || Meok.robot && s > 1.3f)) continue;
            // 뽑아서 봄
            var c = cases[k].transform; var a = c.position; Snd("sarak", .4f); float turn_ = 0, want = 0; var show = t.cam.shot.position + t.cam.shot.rotation * new Vector3(0, .004f, .235f); void Pose_(float u) { turn_ = Mathf.MoveTowards(turn_, want, dt * 620); c.SetPositionAndRotation(Vector3.Lerp(a, show, u), Quaternion.Slerp(rot, Quaternion.LookRotation(t.cam.shot.rotation * Vector3.back) , u) * Quaternion.Euler(0, turn_, 0)); me.reach = c.position + t.transform.right * .06f - Vector3.up * .06f; me.reachW = 1; me.reach2 = c.position - t.transform.right * .06f - Vector3.up * .06f; me.reachW2 = u; }
            yield return Over(.35f, u => Pose_(Ease(u))); Say(Tapes[k].say); t.talk.Hint("E", $"빌리기 {Purse.Write(Tapes[k].won)}", "A D", "뒤집기", Pad.Name("Q"), "꽂기"); s = 0; free = false; bool take = false; while (true) { yield return null; s += dt; m = Pad.Move.x; if (Mathf.Abs(m) < .2f) free = true; else if (free) { free = false; want += m > 0 ? -180 : 180; Snd("sarak", .25f, 1.2f); } if (Meok.robot && s > 1.2f && !spun) { spun = true; want += 180; } Pose_(1); if (s > .3f && Pad.Use || Meok.robot && s > 2.6f) { if (Purse.Won < Tapes[k].won) { Say("돈이 모자라."); s = 0; if (Meok.robot) break; continue; } take = true; break; } if (Pad.Again || Pad.Back) break; }
            if (take) { got = k; break; } want = 0; yield return Over(.3f, u => Pose_(1 - Ease(u))); c.SetPositionAndRotation(home[k], rot); me.reachW2 = 0; Mark(); s = 0;
        }
        t.cam.shooting = false; t.talk.low = false; t.talk.Hint(); if (got < 0) { for (int i = 0; i < n; i++) cases[i].transform.position = home[i]; yield return Drop(); yield break; }
        // 계산대로
        var v = cases[got].transform; v.rotation = rot; me.reachW = 0; void Carry() { me.reach2 = At(-.10f, .74f, .20f); me.reachW2 = 1; v.SetPositionAndRotation(me.reach2 + t.transform.right * .04f, t.transform.rotation * Quaternion.Euler(20, 180, 0)); } bool walk = true; IEnumerator Go_() { yield return t.Go(desk, deskYaw, deskVia); walk = false; } t.Unlook(); StartCoroutine(Go_()); while (walk) { Carry(); yield return null; }
        t.Look(cook ? cook.Head.position : transform.position); Say("이거 빌려 주세요."); yield return Over(1.0f, _ => Carry()); var dk = desk + t.transform.forward * .52f; dk.y = t.transform.position.y + 1.0f; var p0 = v.position; yield return Over(.35f, u => { v.position = Vector3.Lerp(p0, dk, Ease(u)); me.reach2 = v.position; }); Snd("teok", .4f); me.reachW2 = 0; Purse.Money(-Tapes[got].won); Snd("coin", .5f); yield return W(.4f); Cook(!Purse.wound ? "너 저번에 안 감아 왔더라." : got == 3 ? "이거 무서운데 볼 수 있겠어?" : new[] { "모레까지 갖다줘.", "다 보면 감아서 갖고 와." }[turn % 2]); yield return W(1.3f);
        // 까만 봉지에
        v.gameObject.SetActive(false); v.SetPositionAndRotation(home[got], rot); var bag = Rod(new Color32(22, 22, 26, 255), new Vector3(.13f, .10f, .05f)); prop = bag; bag.position = dk; Snd("rustle", .5f); yield return Hand(dk, .3f); var b0 = me.reach; yield return Over(.4f, u => { me.reach = Vector3.Lerp(b0, At(.17f, .62f, .10f), Ease(u)); bag.position = me.reach - Vector3.up * .10f; }); Purse.Tape(got, false); Say("집에 가서 봐야지."); yield return W(.7f); yield return Drop();
    }

    // 반납함
    IEnumerator Return_()
    {
        if (Purse.tape < 0) { yield return Hand(transform.position, .3f); Snd("clack", .3f); Say("비디오 넣는 데다."); yield return W(.5f); yield return Drop(); yield break; }
        var c = Rod(new Color32(20, 20, 24, 255), new Vector3(.10f, .09f, .03f)); prop = c; var a = me.Palm; yield return Over(.4f, u => { me.reach = Vector3.Lerp(a, transform.position + transform.forward * .10f, Ease(u)); me.reachW = Ease(Mathf.Min(1, u * 2)); c.SetPositionAndRotation(me.Palm, Quaternion.Euler(0, yaw, 90)); }); Snd("clack", .5f, .8f); var p = c.position; yield return Over(.18f, u => c.position = p - transform.forward * .24f * u); Destroy(c.gameObject); Snd("teok", .6f, .7f); Say(Purse.wound ? "반납 끝." : "안 감았는데. 모르겠지."); Purse.Tape(-1, Purse.wound); yield return W(.4f); yield return Drop();
    }

    // ── 비디오 보기 ── 표지 그림을 훑는 화면. 다 보면 되감아야 함
    RenderTexture reel; bool playing;
    IEnumerator Film()
    {
        int k = Purse.tape; yield return Hand(transform.position - Vector3.up * .2f, .3f); Snd("clack", .5f, .7f); yield return W(.2f); Snd("crank", .3f, .8f); yield return Drop(); if (!face) Screen_(); playing = true; face.enabled = glow.enabled = true; reel = new RenderTexture(128, 96, 0) { filterMode = FilterMode.Bilinear }; Blue(); face.material.SetTexture("_BaseMap", reel); yield return t.Go(stand + transform.forward * .75f, yaw); t.Look(transform.position + Vector3.up * .3f); me.Go(Acting.Squat); t.cam.shot = new Pose(transform.position + transform.forward * 2.15f + transform.right * .62f + Vector3.up * .55f, Quaternion.LookRotation(-transform.forward * 1.6f - transform.right * .42f - Vector3.up * .30f)); t.cam.shotFov = 44; t.cam.shooting = true; t.talk.low = true;
        Say("나쁜 비디오 보지 말래."); yield return W(1.9f); t.talk.Hint("E", "그만 보기"); float s = 0, cut = 0; int shot_ = 0; Vector2 p0 = Vector2.zero, p1 = Vector2.zero; float z0 = 1, z1 = 1; bool said = false; float len = Meok.robot ? 5 : 22;
        while (s < len) { yield return null; s += dt; cut -= dt; if (cut < 0) { cut = Random.Range(1.6f, 2.8f); shot_++; z0 = Random.Range(.34f, .62f); z1 = z0 * Random.Range(.8f, 1.15f); p0 = new Vector2(Random.Range(.05f, .95f - z0), Random.Range(.28f, .95f - z0 * .7f)); p1 = p0 + Random.insideUnitCircle * .10f; if (k == 3 || k == 8) { if (Random.value < .5f) { Snd("simjang", .4f); } } else Snd(new[] { "whoosh", "slap", "kick", "tong", "hwak" }[Random.Range(0, 5)], .10f, 1.2f); } float u = 1 - cut / 2.4f; Show(k, Vector2.Lerp(p0, p1, u), Mathf.Lerp(z0, z1, u), s); if (!said && s > 6) { said = true; Say(k switch { 3 => new[] { "누나, 나랑 같이 봐." }, 5 => new[] { "으, 뽀뽀한다." }, 2 => new[] { "이 노래 알아." }, 0 => new[] { "우와, 날아 찼어." }, _ => new[] { "우와.", "어떡해, 어떡해." } }); } if (s > 1 && (Pad.Use || Pad.Back)) break; }
        Blue(); t.talk.Hint("E", "되감기", Pad.Name("Q"), "그냥 끄기"); float w = 0; bool wind = false; while (w < 8) { yield return null; w += dt; if (Pad.Use || Meok.robot && w > .4f) { wind = true; break; } if (Pad.Again || Pad.Back) break; } if (wind) { t.talk.Hint(); for (float r = 0; r < 2.4f; r += dt) { if (Time.frameCount % 5 == 0) Snd("zip", .06f, 1.4f + r * .2f); Show(k, new Vector2(.1f + .5f * Mathf.PingPong(r * 7, 1), .3f), .5f, r * 9); yield return null; } Snd("clack", .5f); Purse.Tape(k, true); Say("다 감았다."); }
        yield return W(.4f); t.talk.Hint(); Snd("tagak", .5f); playing = false; face.enabled = glow.enabled = false; me.Off(); t.cam.shooting = false; t.talk.low = false; RenderTexture.active = null; Destroy(reel); word = "TV 켜기"; yield return W(.3f);
    }
    void Blue() { var o = RenderTexture.active; RenderTexture.active = reel; GL.Clear(false, true, new Color(.05f, .12f, .62f)); RenderTexture.active = o; glow.color = new Color(.3f, .45f, 1); glow.intensity = .7f; }
    void Show(int k, Vector2 p, float z, float s) { const float C = .25f; float j = Mathf.PerlinNoise(s * 7, 3) > .72f ? (Random.value - .5f) * .012f : 0; Graphics.Blit(film, reel, new Vector2(z * C, z * C * .75f), new Vector2((k % 4 + p.x) * C + j * C, 1 - (k / 4 + 1) * C + p.y * C)); glow.color = Color.Lerp(Color.white, Color.HSVToRGB(Mathf.Repeat(k * .17f + p.x * .3f, 1), .5f, 1), .6f); glow.intensity = .7f + .5f * Mathf.PerlinNoise(s * 4, 1); }
}
