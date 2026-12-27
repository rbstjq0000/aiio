using System.Collections;
using UnityEngine;

// 집이랑 단지에 있는 물건 하나를 만지는 짓. 평소 시점에서 몸이 가서 함. 무슨 짓인지는 kind
// 물건 자리가 transform이고, 앞(z)이 주인공이 서는 쪽
public partial class Jit : Thing
{
    public string kind; public Vector3 stand; public Vector3[] via = new Vector3[0]; public float yaw, high = .22f, shot = .9f, fov = 40; public Material screen; public Vector3 eye, aim; public Light[] lamps; public string[] says = new string[0];
    Toucher t; Acting me; static float dt => Time.deltaTime; static int coins; int turn; bool on = true; Transform prop;
    public override Vector3 Mark => transform.position + Vector3.up * high;
    public override float Far(Vector3 who) { if (kind == "mom" && !Purse.Due) return 99; var d = who - stand; d.y = 0; return d.magnitude; }
    static readonly Acting.Pose Kneel = new Acting.Pose().Hip(0, -.315f, -.05f, 6).Back(8, 0, 0, 6, 0, 0).Head(2).Hand(.10f, .40f, .16f, -.10f, .40f, .16f).Elbow(1.2f, 1.2f, .3f, .3f).Foot(.02f, .035f, -.25f, -.02f, .035f, -.25f).Tip(78, 78),
        Tall = new Acting.Pose().Hip(0, 0, 0, -2).Back(-3, 0, 0, -3, 0, 0).Head(-3).Hand(.05f, 1.10f, .03f, -.17f, .61f, .02f).Elbow(1.6f, .4f, .2f, .3f),
        Itch = new Acting.Pose().Hip(0, -.03f, 0, 12).Back(12, 6, 4, 10, 6, 4).Head(-4, 10).Hand(.12f, .98f, -.13f, -.16f, .60f, .06f).Elbow(1.8f, .6f, -.6f, .4f),
        Rail = new Acting.Pose().Hip(0, -.02f, .02f, 14).Back(8, 0, 0, 6, 0, 0).Head(-6).Hand(.16f, .92f, .22f, -.16f, .92f, .22f).Elbow(1.0f, 1.0f, .5f, .5f),
        Shout = new Acting.Pose().Hip(0, .01f, .03f, 16).Back(4, 0, 0, 0, 0, 0).Head(-12).Hand(.085f, .99f, .19f, -.085f, .99f, .19f).Elbow(1.5f, 1.5f, .8f, .8f);

    void Say(params string[] s) => t.Me(s); void Snd(string n, float v = 1, float p = 1) => Sfx.Play(t.ear, n, v, p); static WaitForSeconds W(float s) => new WaitForSeconds(s);
    // 오른손을 at까지 뻗었다가 거둠
    IEnumerator Hand(Vector3 at, float s = .3f) { var a = me.Palm; yield return Over(s, u => { me.reach = Vector3.Lerp(a, at, Ease(u)); me.reachW = Ease(Mathf.Min(1, u * 2)); }); }
    IEnumerator Drop(float s = .25f) { float k = me.reachW; yield return Over(s, u => me.reachW = k * (1 - Ease(u))); }
    // E나 움직이는 자판을 누를 때까지
    IEnumerator Until(float least = .4f, System.Action each = null) { float s = 0; bool free = false; while (true) { yield return null; s += dt; each?.Invoke(); free |= Pad.Move.sqrMagnitude < .1f; if (s > least && (Pad.Use || Pad.Back || free && Pad.Move.sqrMagnitude > .3f) || Meok.robot && s > least + 1.6f) yield break; } }
    Transform Rod(Color32 c, Vector3 size) { var g = new GameObject("든 것").transform; g.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Rod; g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.Plain(c, .8f); g.localScale = size; return g; }

    public override IEnumerator Use(Toucher t)
    {
        this.t = t; me = Pocket.one ? Pocket.one.me : t.GetComponent<Acting>(); var back = me.Keep(); if (t.Holding && !Meok.robot && (kind == "cup" || kind == "kko" || kind == "slush" || kind == "som" || kind == "bun" || kind == "tape")) { Say("이거부터 먹고."); yield break; } yield return t.Go(stand, yaw, via); t.Look(transform.position); if (eye != Vector3.zero) { t.cam.shot = new Pose(eye, Quaternion.LookRotation(aim - eye)); t.cam.shotFov = fov; t.cam.shooting = true; }
        yield return kind switch { "see" => See(), "tv" => Tv(), "phone" => Phone(), "booth" => Booth(), "pig" => Pig(), "itch" => Scratch(), "meal" => Meal(), "fridge" => Fridge(), "wash" => Wash(), "tall" => Height(), "call" => Call(), "diary" => Diary(), "roll" => Roll(), "toys" => Toys(), "lamp" => Lamp(), "sofa" => Sofa(), "hop" => Hop(), "bell" => Bell(), "mom" => Mom(), "cup" => CupTok(), "kko" => Kko(), "slush" => Slush(), "som" => Som(), "bun" => Bun(), "tape" => Tape(), "ret" => Return_(), _ => Touch() };
        if (prop) Destroy(prop.gameObject); back(); turn++; t.cam.shooting = false; t.talk.low = false; if (t.body.sit > 0) t.body.sit = 0;
    }

    IEnumerator Touch() { yield return Hand(transform.position); Snd("tok", .4f); if (says.Length > 0) Say(says); yield return W(.5f); yield return Drop(); }

    // 벽에 붙은 것 들여다보기. 카메라가 다가감
    IEnumerator See()
    {
        var n = transform.forward; var p = transform.position + n * shot; t.cam.shot = new Pose(p, Quaternion.LookRotation(-n)); t.cam.shotFov = fov; t.cam.shooting = true; t.talk.low = true; yield return W(.5f); if (says.Length > 0) Say(says); t.talk.Hint("E", "그만 보기"); yield return Until(.6f); t.cam.shooting = false;
    }

    IEnumerator Lamp() { Momjit.Poke(me); yield return Hand(transform.position, .22f); Snd("tagak", .7f); on = !on; foreach (var l in lamps) if (l) l.enabled = on; yield return W(.12f); yield return Drop(.2f); word = on ? "불 끄기" : "불 켜기"; }

    // ── 텔레비전 ── 켜고, 돌리고, 끔. 화면은 작은 그림을 그때그때 그림
    Texture2D pic; Renderer face; Light glow; int ch = -1; float next; const int TW = 80, TH = 60; readonly Color32[] px = new Color32[TW * TH];
    IEnumerator Tv()
    { Momjit.Poke(me);
        if (Purse.tape >= 0 && ch < 0 && film && !Purse.seen) { Purse.seen = true; yield return Film(); yield break; }
        yield return Hand(transform.position, .28f); Snd("tagak", .6f); ch = ch >= 3 ? -1 : ch + 1; if (!face && ch >= 0) Screen_(); if (pic) face.material.SetTexture("_BaseMap", pic); face.enabled = glow.enabled = ch >= 0; word = ch < 0 ? "TV 켜기" : ch < 3 ? "채널 돌리기" : "TV 끄기";
        if (ch == 0) foreach (var (f, s) in new[] { (523f, .12f), (659f, .12f), (784f, .12f), (1047f, .24f) }) { Sfx.Bip(t.ear, f, f, s, .05f); yield return W(.12f); }
        yield return W(.15f); yield return Drop(); if (ch == 0) Say("어, 만화 한다."); else if (ch == 1) Say("뉴스네.", "에이, 뉴스."); else if (ch == 3) Say("안 나오네.");
    }
    void Screen_()
    {
        var g = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(g.GetComponent<Collider>()); g.name = "화면"; g.transform.SetParent(transform, false); g.transform.SetLocalPositionAndRotation(new Vector3(0, .30f, .012f), Quaternion.Euler(0, 180, 0)); g.transform.localScale = new Vector3(.655f, .465f, 1); pic = new Texture2D(TW, TH, TextureFormat.RGBA32, false) { filterMode = FilterMode.Bilinear }; face = g.GetComponent<Renderer>(); face.material = screen; face.material.SetTexture("_BaseMap", pic);
        glow = new GameObject("화면 빛").AddComponent<Light>(); glow.transform.SetParent(transform, false); glow.transform.localPosition = new Vector3(0, .3f, .45f); glow.type = LightType.Point; glow.range = 2.6f; glow.shadows = LightShadows.None;
    }
    void OnDestroy() { if (pic) Destroy(pic); }
    void Update()
    {
        if (kind == "mom") { Note(); return; }
        if (film && ch < 0 && !playing) word = Purse.tape >= 0 && !Purse.seen ? "비디오 보기" : "TV 켜기"; if (playing || !face || !face.enabled || (next -= dt) > 0) return; next = 1 / 14f; float s = Time.time; Color sum = Color.black;
        for (int y = 0; y < TH; y++) for (int x = 0; x < TW; x++)
        {
            float u = x / (float)TW, v = y / (float)TH; Color c;
            if (ch == 0) { c = Color.Lerp(new Color(.62f, .86f, 1), new Color(.22f, .55f, .95f), v); if (v < .24f + .09f * Mathf.Sin(u * 7 + s * .8f)) c = new Color(.45f, .78f, .32f); if (v < .15f + .05f * Mathf.Sin(u * 11 + s * 2)) c = new Color(.22f, .58f, .26f); float cx = Mathf.Repeat(u + s * .12f, .5f) - .25f, cy = v - .80f; if (cx * cx * 5 + cy * cy * 22 < .05f) c = Color.white; float px_ = u - .46f, py = v - .55f - .07f * Mathf.Sin(s * 2.4f); if (px_ * px_ * 14 + py * py * 90 < .30f) c = new Color(.92f, .24f, .18f); if (px_ > -.02f && px_ < .06f && Mathf.Abs(py) < .16f) c = new Color(.98f, .80f, .18f); if (px_ < -.10f && px_ > -.15f && py > 0 && py < .12f) c = new Color(.98f, .80f, .18f); if (Mathf.Abs(px_ - .165f) < .012f && Mathf.Abs(py) < .10f * Mathf.Abs(Mathf.Sin(s * 40))) c = Color.white; }
            else if (ch == 1) { c = Color.Lerp(new Color(.08f, .16f, .38f), new Color(.20f, .38f, .66f), v); float hx = u - .42f, hy = v - .62f; if (hx * hx * 1.7f + hy * hy < .017f) c = new Color(.93f, .75f, .60f); if (hx * hx * 1.7f + (hy - .035f) * (hy - .035f) < .019f && hy > .045f) c = new Color(.10f, .08f, .08f); if (Mathf.Abs(hx) < .012f + .008f * Mathf.Sin(s * 9) && Mathf.Abs(hy + .055f) < .010f + .006f * Mathf.Sin(s * 11)) c = new Color(.55f, .2f, .2f); if (v < .46f && Mathf.Abs(hx) < .20f - (v - .2f) * .22f) c = Mathf.Abs(hx) < .035f ? (Mathf.Abs(hx) < .012f ? new Color(.7f, .15f, .15f) : Color.white) : new Color(.16f, .17f, .22f); if (v < .20f) c = new Color(.60f, .42f, .26f); if (u > .66f && u < .94f && v > .52f && v < .86f) c = Color.Lerp(new Color(.95f, .80f, .40f), new Color(.40f, .70f, .90f), (v - .52f) * 3); }
            else if (ch == 2) { c = Mathf.Repeat(u * 6 + v * 1.2f, 1) < .5f ? new Color(.26f, .60f, .28f) : new Color(.30f, .66f, .32f); if (v > .80f) c = Mathf.PerlinNoise(x * .9f, y * .9f + Mathf.Floor(s * 5)) > .5f ? new Color(.85f, .3f, .3f) : new Color(.9f, .88f, .8f); if (Mathf.Abs(v - .78f) < .02f) c = Color.white; for (int i = 0; i < 7; i++) { float ax = .12f + i * .125f + .05f * Mathf.Sin(s * (1 + i * .23f) + i * 2), ay = .28f + .36f * Mathf.PerlinNoise(i * 3.1f, s * .35f); if (Mathf.Abs(u - ax) < .016f && Mathf.Abs(v - ay) < .05f) c = i % 2 == 0 ? new Color(.9f, .2f, .2f) : Color.white; } float bx = .5f + .32f * Mathf.Sin(s * .9f), by = .45f + .16f * Mathf.Sin(s * 1.7f); if ((u - bx) * (u - bx) * 1.7f + (v - by) * (v - by) < .0005f) c = Color.white; }
            else { float n = Random.value; c = new Color(n, n, n) * .85f; }
            c *= .90f + .10f * Mathf.Sin(y * 2.1f); px[y * TW + x] = c; sum += c;
        }
        pic.SetPixels32(px); pic.Apply(false); sum /= TW * TH; glow.color = Color.Lerp(Color.white, sum / Mathf.Max(.05f, sum.maxColorComponent), .8f); glow.intensity = (.35f + sum.maxColorComponent * .8f) * (.94f + .06f * Mathf.PerlinNoise(s * 9, 0));
    }

    // ── 전화 ── 덕배네에 걸기
    IEnumerator Phone()
    {
        yield return Hand(transform.position, .3f); Snd("click", .6f, .8f); var h = Rod(new Color32(230, 226, 212, 255), new Vector3(.035f, .085f, .045f)); prop = h; var a = me.Palm; void Ear() { h.SetPositionAndRotation(me.Palm + t.transform.up * .02f, t.transform.rotation * Quaternion.Euler(24, 0, -8)); }
        yield return Over(.4f, u => { me.reach = Vector3.Lerp(a, me.Head.position + t.transform.rotation * new Vector3(.135f, .04f, .05f), Ease(u)); me.reachW = 1; Ear(); }); void Hold() { me.reach = me.Head.position + t.transform.rotation * new Vector3(.135f, .04f, .05f); me.reachW = 1; Ear(); }
        foreach (int k in new[] { 5, 5, 2, 3, 8, 1, 7 }) { Sfx.Bip(t.ear, 697 + k * 60, 697 + k * 60, .09f, .05f); yield return Over(.15f, _ => Hold()); }
        for (int i = 0; i < 2; i++) { Sfx.Bip(t.ear, 440, 440, .7f, .025f); yield return Over(1.15f, _ => Hold()); } Snd("click", .4f, 1.2f); Say("여보세요. 저 덕배 친군데요, 덕배 있어요?"); yield return Over(2.0f, _ => Hold());
        t.talk.Tell(transform, new[] { "덕배 놀이터 갔는데.", "덕배 자. 이따 걸어.", "덕배 학원 갔다. 다섯 시에 와.", "지금 밥 먹는다. 너는 먹었니?" }[Random.Range(0, 4)], false, true); yield return Over(2.0f, _ => Hold()); Say("네. 안녕히 계세요."); yield return Over(1.1f, _ => Hold());
        a = me.reach; yield return Over(.35f, u => { me.reach = Vector3.Lerp(a, transform.position, Ease(u)); Ear(); }); Snd("clack", .5f, .8f); Destroy(h.gameObject); yield return Drop();
    }

    // 공중전화. 집에 걸어 봄
    IEnumerator Booth()
    { Momjit.Poke(me);
        if (Purse.Won < 50) { Say("오십 원도 없네."); yield return W(.8f); yield break; }
        yield return Hand(transform.position + transform.right * .10f + Vector3.up * .08f, .3f); Snd("coin", .6f, 1.1f); Purse.Money(-50); yield return W(.3f); yield return Hand(transform.position, .2f); foreach (int k in new[] { 5, 5, 2, 7, 0, 4, 1 }) { Sfx.Bip(t.ear, 697 + k * 60, 697 + k * 60, .09f, .05f); yield return W(.15f); }
        for (int i = 0; i < 2; i++) { Sfx.Bip(t.ear, 440, 440, .7f, .025f); yield return W(1.1f); } Say("엄마, 나 놀이터에서 더 놀아도 돼?"); yield return W(1.8f); t.talk.Tell(transform, new[] { "여섯 시까지 들어와.", "숙제는 했어?", "저녁 먹을 때 됐다. 들어와.", "올 때 두부 한 모 사 와." }[Random.Range(0, 4)], false, true); yield return W(1.7f); Snd("clack", .5f, .8f); if (Random.value < .3f) { yield return Hand(transform.position + transform.right * .06f - Vector3.up * .22f, .3f); Snd("coin", .7f, 1.1f); Purse.Money(50); Say("오십 원 도로 나왔다."); yield return W(.6f); } yield return Drop();
    }

    // 돼지 저금통
    IEnumerator Pig()
    {
        if (Purse.Won < 100) { Say("넣을 게 없네."); yield return W(.8f); yield break; }
        var c = new GameObject("동전").transform; prop = c; c.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Goods("c100"); c.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Stuff.One.goodsMat; void Hold() => c.SetPositionAndRotation(me.Palm + Vector3.down * .02f, Quaternion.Euler(90, yaw, 0));
        var top = transform.position + Vector3.up * .06f; var a = me.Palm; yield return Over(.4f, u => { me.reach = Vector3.Lerp(a, top + Vector3.up * .05f, Ease(u)); me.reachW = Ease(Mathf.Min(1, u * 2)); Hold(); }); yield return Over(.12f, u => { c.position = Vector3.Lerp(top + Vector3.up * .04f, top - Vector3.up * .03f, u); }); Destroy(c.gameObject); Snd("coin", .7f, .8f); Purse.Money(-100); if (coins == 0 && !Purse.memo) coins = PlayerPrefs.GetInt("돼지", 0); coins++; if (!Purse.memo) PlayerPrefs.SetInt("돼지", coins);
        yield return W(.2f); yield return Drop(); if (coins == 1) Say("백 원 넣었다."); else if (coins % 5 == 0) Say($"{Purse.Write(coins * 100)} 모았다.");
    }

    // 효자손
    IEnumerator Scratch()
    {
        yield return Hand(transform.position, .3f); Snd("tok", .4f); prop = Rod(new Color32(199, 154, 90, 255), new Vector3(.014f, .20f, .014f)); me.Go(Itch, 3.4f, .8f); yield return Drop(.2f); float s = 0; Snd("sabak", .35f);
        for (int i = 0; i < 6; i++) { yield return Over(.26f, u => { s += dt; prop.SetPositionAndRotation(me.Palm + t.transform.rotation * new Vector3(-.03f, -.10f + .035f * Mathf.Sin(s * 15), -.03f), t.transform.rotation * Quaternion.Euler(-10, 0, 16)); me.Kick(9, Mathf.Sin(s * 15) * 9); }); if (i % 2 == 1) Snd("sabak", .3f, 1.1f); if (i == 3) Say("아, 시원해.", "거기 말고 위에.", "으, 거기 거기."); }
        me.Off(); yield return Hand(transform.position, .4f); Snd("tok", .3f); Destroy(prop.gameObject); yield return Drop();
    }

    // ── 밥상 ── 마우스를 좌우로 밀어 반찬을 고르고 E로 먹음. 자리는 밥상 가운데가 기준
    static readonly (string n, Vector3 p, Color32 c, string[] s)[] Dish = { ("김치", new Vector3(.20f, 0, 0), new Color32(200, 60, 30, 255), new[] { "맵다.", "물, 물." }), ("시금치", new Vector3(.02f, 0, -.02f), new Color32(80, 120, 50, 255), new[] { "시금치 먹기 싫은데.", "한 번만 먹자." }), ("밥", new Vector3(-.05f, .02f, .24f), new Color32(246, 243, 234, 255), new[] { "" }), ("계란말이", new Vector3(-.15f, 0, .02f), new Color32(245, 205, 80, 255), new[] { "계란 맛있다.", "이거 내가 다 먹어야지." }), ("된장국", new Vector3(-.185f, .02f, .24f), new Color32(150, 95, 45, 255), new[] { "앗 뜨거.", "두부 있다." }), ("찌개", new Vector3(-.42f, .03f, -.02f), new Color32(170, 80, 40, 255), new[] { "감자다.", "고기는 없네." }) };
    IEnumerator Meal()
    {
        var seat = transform.position - transform.forward * 0 + transform.TransformVector(new Vector3(-.12f, 0, .56f)); seat.y = t.transform.position.y; var from = t.transform.position; me.Go(Kneel, 2.4f, .85f); t.cam.near = 1; yield return Over(.5f, u => t.transform.position = Vector3.Lerp(from, seat, Ease(u))); Snd("teok", .25f); Say("잘 먹겠습니다."); int k = 2, ate = 0; float slide = 0, wait = 0; prop = Rod(new Color32(200, 204, 206, 255), new Vector3(.010f, .075f, .010f)); var bit = GameObject.CreatePrimitive(PrimitiveType.Sphere).transform; Destroy(bit.GetComponent<Collider>()); bit.SetParent(prop, true); bit.localScale = Vector3.zero;
        Vector3 Food(int i) => transform.TransformPoint(Dish[i].p) + Vector3.up * .055f; void Spoon() => prop.SetPositionAndRotation(me.Palm + t.transform.rotation * new Vector3(-.03f, -.01f, .06f), t.transform.rotation * Quaternion.Euler(76, -24, 0)); void Mark_() => t.talk.Hint("E", Dish[k].n + " 먹기", Pad.Name("Q"), "그만"); Mark_(); float hold = 0;
        while (ate < 24)
        {
            yield return null; wait += dt; var want = Food(k) + new Vector3(0, .06f, 0) - t.transform.forward * .05f; me.reach = Vector3.Lerp(hold == 0 ? me.Palm : me.reach, want, 1 - Mathf.Exp(-9 * dt)); hold = me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 4); Spoon(); slide += Pad.Aim(dt).x * 6 + Pad.Move.x * dt * 4; int d = slide > 1 ? 1 : slide < -1 ? -1 : 0; if (d != 0) { slide = 0; int n = Mathf.Clamp(k + d, 0, Dish.Length - 1); if (n != k) { k = n; Snd("tok", .15f, 1.4f); Mark_(); } }
            if (Meok.robot && wait > .5f) { k = (k + 2) % Dish.Length; Mark_(); } bool eat = Pad.Use || Meok.robot && wait > .8f; if (Pad.Back || wait > .6f && Pad.Move.y < -.5f || Meok.robot && ate >= 4) break; if (!eat || wait < .25f) continue;
            // 떠서 입에 넣고 씹음
            wait = 0; ate++; var a = me.reach; yield return Over(.16f, u => { me.reach = Vector3.Lerp(a, Food(k) - t.transform.forward * .05f, Ease(u)); Spoon(); }); Snd("glass", .12f, 1.8f); bit.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(Dish[k].c, .5f); bit.localScale = new Vector3(3.0f, .40f, 3.0f); bit.localPosition = new Vector3(0, 1.05f, 0); a = me.reach;
            yield return Over(.34f, u => { me.reach = Vector3.Lerp(a, t.body.Mouth + t.transform.rotation * new Vector3(.05f, -.05f, .06f), Ease(u)) + Vector3.up * .05f * Mathf.Sin(u * Mathf.PI); Spoon(); }); bit.localScale = Vector3.zero; Snd("bite", .35f, Random.Range(1.1f, 1.35f)); if (Dish[k].s[0] != "" && Random.value < .55f) Say(Dish[k].s); for (int i = 0; i < 3; i++) { me.Kick(12, 60); yield return Over(.17f, _ => Spoon()); }
        }
        t.talk.Hint(); if (ate > 0) Say("잘 먹었습니다."); yield return Drop(.2f); Destroy(prop.gameObject); me.Off(); from = t.transform.position; t.cam.near = 0; yield return Over(.45f, u => t.transform.position = Vector3.Lerp(from, stand, Ease(u)));
    }

    // 냉장고에서 보리차
    IEnumerator Fridge()
    {
        yield return Hand(transform.position, .3f); Snd("pusi", .4f, .7f); yield return W(.25f); var b = Rod(new Color32(120, 66, 24, 255), new Vector3(.075f, .105f, .075f)); prop = b; float tip = 0; void Hold() { b.SetPositionAndRotation(me.Palm + t.transform.rotation * new Vector3(-.03f, .04f, .03f), t.transform.rotation * Quaternion.Euler(-tip, 0, 0)); }
        var a = me.reach; yield return Over(.45f, u => { me.reach = Vector3.Lerp(a, t.body.Mouth + t.transform.rotation * new Vector3(.03f, -.12f, .11f), Ease(u)); Hold(); }); for (int i = 0; i < 4; i++) { Snd("dip", .4f, 1.5f + i * .05f); yield return Over(.28f, u => { tip = Mathf.Lerp(tip, 68, dt * 8); me.reach = t.body.Mouth + t.transform.rotation * new Vector3(.03f, -.05f, .10f); Hold(); }); }
        Say("어, 시원하다.", "보리차다.", "엄마 몰래 병째로 마셨다."); a = me.reach; yield return Over(.5f, u => { tip = 68 * (1 - u); me.reach = Vector3.Lerp(a, transform.position, Ease(u)); Hold(); }); Destroy(b.gameObject); Snd("teok", .5f, .7f); yield return Drop();
    }

    IEnumerator Wash()
    {
        yield return Hand(transform.position + Vector3.up * .12f, .28f); Snd("chik", .4f, .8f); var a = me.reach; float s = 0; var lo = transform.position - transform.right * 0; me.reachW2 = 0; yield return Over(.25f, u => { me.reach = Vector3.Lerp(a, lo + transform.right * -.03f, Ease(u)); me.reach2 = lo + transform.right * .03f; me.reachW2 = Ease(u); });
        for (int i = 0; i < 7; i++) { Snd(i % 2 == 0 ? "splash" : "chal", .16f, 1.5f); yield return Over(.24f, u => { s += dt * 14; var q = new Vector3(0, .012f * Mathf.Sin(s), 0) + transform.forward * .025f * Mathf.Sin(s); me.reach = lo + transform.right * -.03f + q; me.reach2 = lo + transform.right * .03f - q; }); }
        Snd("tagak", .4f); if (turn == 0) Say("다 씻었다!"); yield return Over(.25f, u => { me.reachW = me.reachW2 = 1 - Ease(u); }); for (int i = 0; i < 3; i++) { me.Kick(3, 60 * (i % 2 == 0 ? 1 : -1)); yield return W(.09f); }
    }

    // 문틀에 대고 키 재기
    IEnumerator Height()
    {
        me.Go(Tall, 3, .85f); yield return W(.7f); var a = me.Palm; var top = me.Head.position + Vector3.up * .23f; yield return Over(.35f, u => { me.reach = Vector3.Lerp(a, top, Ease(u)); me.reachW = Ease(u); }); Snd("tok", .4f); yield return W(.5f); yield return Drop(); me.Off(); yield return W(.25f); yield return t.Go(stand + transform.forward * .28f, yaw + 180); t.Look(transform.position); yield return W(.6f); Say("그대로네.", "누나보다 한 뼘 작다.", "3학년 때보다 컸다."); yield return W(.6f);
    }

    // 베란다에서 부르기
    IEnumerator Call()
    { Momjit.Poke(me);
        // 난간이 높아서 발판에 올라감
        var fr = t.transform.position; var on = new Vector3(transform.position.x, fr.y + .27f, stand.z + .04f); yield return Over(.34f, u => { t.transform.position = Vector3.Lerp(fr, on, Ease(u)); t.body.hop = .10f * Mathf.Sin(u * Mathf.PI); }); t.body.hop = 0; Snd("teok", .4f); me.Go(Rail); yield return W(.8f); me.Go(Shout, 4, .7f); yield return W(.35f); var far = new GameObject("아래").transform; far.position = stand + new Vector3(-.75f, .55f, .9f); Say("덕배야, 노올자!", "덕배야!"); yield return W(1.6f); me.Go(Rail); yield return W(.7f);
        t.talk.Tell(far, new[] { "잠깐만! 나 밥 먹어!", "내려와! 놀이터 가자!", "숙제하고!", "딱지 가지고 나와!" }[turn % 4], false, true); yield return W(1.2f); t.talk.Hint("E", "들어가기"); yield return Until(.8f); Destroy(far.gameObject); me.Off(); yield return Over(.32f, u => { t.transform.position = Vector3.Lerp(on, fr, Ease(u)); t.body.hop = .06f * Mathf.Sin(u * Mathf.PI); }); t.body.hop = 0; Snd("step", .5f);
    }

    // 그림일기
    static readonly string[] Days = { "4월 19일 금요일 맑음. 덕배랑 딱지를 했다. 세 장 잃었다. 내일 꼭 따야겠다.", "4월 20일 토요일 흐림. 누나가 내 요구르트를 먹었다. 아니라고 했는데 입에 묻어 있었다.", "4월 21일 일요일 맑음. 아빠랑 목욕탕에 갔다. 바나나우유는 못 먹었다." };
    IEnumerator Diary()
    {
        var b = t.body; var from = t.transform.position; var seat = transform.position + transform.forward * .43f; seat.y = from.y; b.seat = .53f; t.cam.near = 1; yield return Over(.4f, u => { t.transform.position = Vector3.Lerp(from, seat, Ease(u)); b.sit = Ease(u); }); Snd("creak", .25f, 1.2f); prop = Rod(new Color32(232, 184, 42, 255), new Vector3(.008f, .07f, .008f)); float s = 0; var day = Days[turn % Days.Length]; var parts = day.Split(". "); int k = 0; b.lookTilt = 60; t.Look(transform.position + Vector3.down * .1f); t.talk.Hint("E", "그만 쓰기"); float left = 0; bool stop = false;
        while (!stop)
        {
            yield return null; s += dt; left -= dt; me.reach = transform.position + transform.right * (-.06f + .06f * Mathf.PingPong(s * .7f, 1)) + transform.forward * (.012f * Mathf.Sin(s * 19)) + Vector3.up * (.045f + .006f * Mathf.Sin(s * 23)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 4); me.reach2 = transform.position + transform.right * .10f + Vector3.up * .04f; me.reachW2 = me.reachW; prop.SetPositionAndRotation(me.Palm + t.transform.rotation * new Vector3(-.025f, .02f, .03f), t.transform.rotation * Quaternion.Euler(-35, 0, -20));
            if (left < 0) { if (k >= parts.Length) break; Say(parts[k].TrimEnd('.') + "."); k++; left = 2.3f; Snd("sarak", .25f, 1.2f); } stop = s > .5f && (Pad.Use || Pad.Back);
        }
        Destroy(prop.gameObject); t.cam.near = 0; yield return Over(.4f, u => { me.reachW = me.reachW2 = 1 - u; t.transform.position = Vector3.Lerp(seat, from, Ease(u)); b.sit = 1 - Ease(u); });
    }

    // 이불에서 뒹굴기. transform 앞(z)이 발 쪽
    IEnumerator Roll()
    {
        var from = t.transform.position; var r0 = t.transform.rotation; var head = -transform.forward; Quaternion Lie(float a) => Quaternion.AngleAxis(a, head) * Quaternion.LookRotation(Vector3.up, head); Vector3 Foot(float side) => transform.position + transform.forward * .72f + transform.right * side + Vector3.up * .06f; t.body.still = true; t.Unlook();
        yield return Over(.45f, u => { t.transform.SetPositionAndRotation(Vector3.Lerp(from, Foot(0), Ease(u)) + Vector3.up * .16f * Mathf.Sin(u * Mathf.PI), Quaternion.Slerp(r0, Lie(0), Ease(u))); }); Snd("teok", .5f, .6f); Snd("flap", .3f, .7f); float x = 0; t.talk.Hint("E", "일어나기", "A D", "뒹굴기", "Q", "자기"); float ang = 0, v = 0, s = 0; bool said = false;
        while (true) { yield return null; s += dt; float m = Meok.robot ? (s < 1.5f ? 1 : -1) : Pad.Move.x; v = Mathf.MoveTowards(v, m * 330, dt * 1100); float n = Mathf.Clamp(ang + v * dt, -300, 300); x = Mathf.Clamp(x + (n - ang) * .0012f, -.34f, .34f); ang = n; t.transform.SetPositionAndRotation(Foot(-x) + Vector3.up * .05f * Mathf.Abs(Mathf.Sin(ang * Mathf.Deg2Rad)), Lie(ang)); if (!said && Mathf.Abs(ang) > 200) { said = true; Say("푹신푹신하다.", "일어나기 싫다.", "오 분만."); Snd("flap", .3f, .6f); } if (s > .5f && Pad.Again) { t.talk.Hint(); Say("졸리다."); yield return new WaitForSeconds(.7f); yield return Nal.Sleep(); Say("잘 잤다.", "아 학교 가기 싫다.", "몇 시지?"); break; } if (s > .5f && Pad.Use || s > 3 && Meok.robot) break; }
        var p1 = t.transform.position; var r1 = t.transform.rotation; yield return Over(.45f, u => t.transform.SetPositionAndRotation(Vector3.Lerp(p1, from, Ease(u)) + Vector3.up * .10f * Mathf.Sin(u * Mathf.PI), Quaternion.Slerp(r1, r0, Ease(u)))); t.transform.SetPositionAndRotation(from, r0); t.body.still = false;
    }

    // 장난감 통 뒤지기
    static bool found; IEnumerator Toys()
    {
        me.Go(Acting.Squat); yield return W(.35f); float s = 0; for (int i = 0; i < 4; i++) { Snd("clack", .3f, Random.Range(.8f, 1.3f)); yield return Over(.24f, u => { s += dt * 11; me.reach = transform.position + transform.right * .06f * Mathf.Sin(s) + Vector3.up * .02f * Mathf.Cos(s * 1.3f); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 5); }); }
        if (!found) { found = true; Snd("coin", .6f); Purse.Money(100); Say("어, 백 원!"); } else Say("로봇 팔 어디 갔지.", "별거 없네.", "이거 누나 건데."); yield return Drop(); me.Off(); yield return W(.3f);
    }

    static bool dug;      // 소파 틈 동전은 켤 때마다 한 번
    IEnumerator Sofa()
    {
        var b = t.body; var from = t.transform.position; var at = transform.position; at.y = from.y; b.seat = .54f; t.cam.near = .6f; yield return Over(.42f, u => { t.transform.position = Vector3.Lerp(from, at, Ease(u)); b.sit = Ease(Mathf.Clamp01(u * 1.2f)); b.hop = .10f * Mathf.Sin(u * Mathf.PI); }); b.hop = 0; Snd("pusi", .35f, .8f); t.talk.Hint("E", "일어나기"); t.Unlook(); if (!dug && Random.value < .5f) { dug = true; yield return W(.7f); Snd("coin", .6f, .9f); Purse.Money(100); Say("어, 소파에 백 원 있다."); } yield return Until(.5f, () => b.kick = Mathf.MoveTowards(b.kick, .7f, dt)); t.cam.near = 0; yield return Over(.36f, u => { b.kick *= 1 - u; t.transform.position = Vector3.Lerp(at, from, Ease(u)); b.sit = 1 - Ease(u); });
    }

    // ── 사방치기 ── 분필로 그린 칸을 한 발, 두 발로. 칸 자리는 via에 없고 transform 앞쪽으로 늘어섬
    public Vector2[] cells; public bool[] both;
    IEnumerator Hop()
    {
        var b = t.body; Vector3 C(int i) { var p = transform.TransformPoint(new Vector3(cells[i].x, 0, cells[i].y)); p.y = t.transform.position.y; return p; } t.talk.Hint("E", "뛰기"); int n = cells.Length, good = 0; b.arms = 1;
        for (int i = 0; i <= n * 2 - 2; i++)
        {
            int k = i < n ? i : n * 2 - 2 - i; float s = 0; while (true) { yield return null; s += dt; if (Pad.Use || Meok.robot && s > .12f) break; if (s > 1.6f) { Say("어어.", "금 밟았다."); yield return W(.7f); goto end; } }
            if (s < .34f) good++; var a = t.transform.position; var c = C(k); if (i == n) yield return Over(.16f, u => t.transform.rotation = Quaternion.Euler(0, yaw + 180 * u, 0)); int foot = both[k] ? -1 : 0; b.fold[0] = b.fold[1] = 0; if (foot == 0) b.fold[1] = 1; yield return Over(.26f, u => { t.transform.position = Vector3.Lerp(a, c, u); b.hop = .17f * Mathf.Sin(u * Mathf.PI); }); b.hop = 0; Snd("step", .7f, Random.Range(.9f, 1.1f));
        }
        Say(good > n ? "한 번도 안 쉬었다!" : "다 뛰었다."); end: b.fold[0] = b.fold[1] = 0; b.arms = 0; t.talk.Hint(); var z = t.transform.position; yield return Over(.4f, u => t.transform.position = Vector3.Lerp(z, stand, u));
    }

    // 초인종 누르고 도망
    IEnumerator Bell()
    { Momjit.Poke(me);
        yield return Hand(transform.position, .42f); Sfx.Bip(t.ear, 1320, 1320, .3f, .10f); yield return W(.30f); Sfx.Bip(t.ear, 1050, 1050, .5f, .10f); yield return Drop(.15f); yield return W(.5f); t.talk.Tell(transform, turn == 0 ? "누구세요?" : turn == 1 ? "누구냐니까." : "너 또 왔지!", false, true); yield return W(.5f); if (turn == 0) Say("어, 도망가자."); yield return W(.3f);
    }
}
