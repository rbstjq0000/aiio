using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 물감이랑 옷. 흰 천에 칠하고 그리기, 널기, 입히기
public partial class Iyagi
{
    class Yeom { public Transform root, dae, water, sR, sW, tube, cup, brush, hairs, pen, dryer; public Mudeum muk; public float vol, pig, shown; public Material waterM, hairM, penM, nibM; public Ot ot; public Late late; public int n; }
    Yeom yeom; static readonly Vector2 Bas = new Vector2(.565f, .03f); static readonly Color32[] PenC = { new Color32(26, 24, 30, 255), new Color32(250, 250, 246, 255), new Color32(250, 204, 40, 255) }; static readonly float[] PenR = { .0036f, .0046f, .0080f };
    static AudioClip Bus => Sfx.New("iy붓", .22f, (t, r) => { float a = Mathf.Clamp01(t * 40) * Mathf.Clamp01((.22f - t) * 9); busN = busN * .72f + ((float)r.NextDouble() * 2 - 1) * .28f; return busN * a * .9f; }); static float busN;
    static AudioClip Wing => Sfx.New("iy드라이기", 1.9f, (t, r) => { float a = Mathf.Clamp01(t * 5) * Mathf.Clamp01((1.9f - t) * 4), f = 96 + 26 * Mathf.Clamp01(t * 3); busN = busN * .55f + ((float)r.NextDouble() * 2 - 1) * .45f; return a * (busN * .34f + .10f * Mathf.Sin(t * 6.2832f * f * 3) + .05f * Mathf.Sin(t * 6.2832f * f * 7)); });

    static string TiPath(string who) => Path.Combine(bot ? Application.temporaryCachePath : Application.persistentDataPath, "ti_" + System.Array.IndexOf(TiN, who) + ".png"); static readonly string[] TiN = { "연습", "보라", "동수", "지혜" };
    // 저장해 둔 것부터 찾고, 없으면 그 자리에서 하나 만듦
    static Ti TiOf(string who) { if (Ti.All.TryGetValue(who, out var t) && t.tex) return t; t = bot ? null : Ti.Load(TiPath(who)); if (t == null) { t = new Ti(); Auto_(t, 1.5f, who.Length + who[0]); foreach (var (c, l) in Bon(who)) for (int i = 1; i < l.Length; i++) t.Pen(l[i - 1], l[i], PenR[c], PenC[c], c == 1 ? .5f : 0); t.Dry(); } return Ti.All[who] = t; }
    static void Auto_(Ti t, float d, int seed)
    {
        var r = new System.Random(seed); var h = new float[15]; for (float y = .02f; y < .515f; y += .043f) if (Ti.Row(Mathf.Min(y, .49f), out float w)) for (float x = -w; x < w; x += .012f) { for (int i = 0; i < h.Length; i++) h[i] = Mathf.Clamp01(h[i] * .86f + ((float)r.NextDouble() - .08f) * .28f); t.Dab(new Vector2(x, y + .010f * Mathf.Sin(x * 14 + y * 40)), Vector2.up, .034f, d * .12f, .6f, h); } t.Dry();
    }

    // ── 차려 놓기 ── 신문지, 대야, 물감
    void Kkalgi()
    {
        var ib = FindAnyObjectByType<Ibul>(); if (ib) ib.Away(); var y = yeom = new Yeom(); var r = y.root = new GameObject("물감 칠하는 데").transform; left.Add(r.gameObject); r.position = new Vector3(0, Here_, .95f); var paper = Pm("신문", .04f); int k = 0; foreach (var (x, z, a) in new[] { (-.43f, .30f, 3f), (.41f, .31f, -4f), (-.42f, -.25f, -2f), (.43f, -.27f, 5f) }) Pan_("신문", paper, new Vector3(x, .0014f + .0007f * k++, z), Quaternion.Euler(90, a, 0), .82f, .58f, r);
        y.muk = new Mudeum(); var mm = new Material(IyArt.One.tape); mm.SetTexture("_BaseMap", y.muk.tex); mm.SetColor("_BaseColor", Color.white); mm.SetFloat("_Smoothness", .30f); Pan_("묻은 물감", mm, new Vector3(0, .0048f, 0), Quaternion.Euler(90, 0, 0), Mudeum.SX, Mudeum.SY, r); Vector2 V(float a, float b) => new Vector2(a, b); Vector3 At(Vector2 p, float h) => new Vector3(p.x, h, p.y);
        y.dae = Ob("대야", Lathe(new[] { V(.086f, 0), V(.092f, .006f), V(.128f, .066f), V(.138f, .069f), V(.139f, .073f), V(.128f, .073f), V(.122f, .066f), V(.086f, .009f), V(0, .009f) }, 40), Cm(new Color32(122, 190, 214, 255), .55f), At(Bas, .005f), Quaternion.identity, Vector3.one, r);
        y.waterM = new Material(IyArt.One.plain); y.waterM.SetFloat("_Smoothness", .90f); y.water = Ob("물", Lathe(new[] { V(1, 0), V(0, 0) }, 40), y.waterM, At(Bas, .02f), Quaternion.identity, Vector3.one, r); var rod = Lathe(new[] { V(1, 0), V(1, 1), V(0, 1) }, 10); var redM = Cm(new Color32(206, 24, 26, 255), .7f); y.sR = Ob("짜는 물감", rod, redM, default, Quaternion.identity, Vector3.one, r); y.sW = Ob("붓는 물", rod, Yuri(), default, Quaternion.identity, Vector3.one, r);
        // 물감 한 통. 붉은 띠 두른 튜브
        y.tube = new GameObject("빨강").transform; y.tube.SetParent(r, false); Ob("몸", Lathe(new[] { V(.0045f, -.052f), V(.0045f, -.044f), V(.015f, -.040f), V(.0155f, .030f), V(.0150f, .046f), V(0, .046f) }, 20), Cm(new Color32(238, 236, 230, 255), .5f), default, Quaternion.identity, new Vector3(1, 1, .62f), y.tube); Ob("띠", Lathe(new[] { V(.0158f, -.026f), V(.0161f, .016f) }, 20), redM, default, Quaternion.identity, new Vector3(1, 1, .64f), y.tube); Box("끝", new Vector3(0, .050f, 0), new Vector3(.031f, .010f, .005f), Cm(new Color32(214, 212, 206, 255), .5f), y.tube);
        y.cup = new GameObject("물컵").transform; y.cup.SetParent(r, false); Ob("컵", Lathe(new[] { V(.024f, -.040f), V(.032f, .038f), V(.030f, .038f), V(.0225f, -.036f), V(0, -.036f) }, 24), Cm(new Color32(246, 206, 74, 255), .5f), default, Quaternion.identity, Vector3.one, y.cup);
        y.hairM = new Material(IyArt.One.plain); y.hairM.SetFloat("_Smoothness", .35f); y.brush = new GameObject("붓").transform; y.brush.SetParent(r, false); y.hairs = Box("털", new Vector3(0, .016f, 0), new Vector3(.068f, .034f, .010f), y.hairM, y.brush); Box("쇠", new Vector3(0, .041f, 0), new Vector3(.072f, .020f, .013f), Cm(new Color32(186, 188, 192, 255), .7f), y.brush); Ob("자루", Lathe(new[] { V(.013f, .050f), V(.007f, .078f), V(.0085f, .150f), V(.0062f, .208f), V(0, .214f) }, 14), Cm(new Color32(214, 160, 92, 255), .4f), default, Quaternion.identity, Vector3.one, y.brush);
        y.penM = new Material(IyArt.One.plain); y.penM.SetFloat("_Smoothness", .5f); y.pen = new GameObject("매직").transform; y.pen.SetParent(r, false); Ob("촉", Lathe(new[] { V(.0012f, 0), V(.0030f, .004f), V(.0036f, .012f), V(.0060f, .018f) }, 12), y.penM, default, Quaternion.identity, Vector3.one, y.pen); Ob("몸", Lathe(new[] { V(.0060f, .018f), V(.0086f, .024f), V(.0086f, .106f), V(.0070f, .112f), V(0, .112f) }, 16), Cm(new Color32(236, 236, 232, 255), .5f), default, Quaternion.identity, Vector3.one, y.pen); Ob("뚜껑 띠", Lathe(new[] { V(.0089f, .084f), V(.0089f, .107f) }, 16), y.penM, default, Quaternion.identity, Vector3.one, y.pen);
        y.dryer = new GameObject("드라이기").transform; y.dryer.SetParent(r, false); var pk = Cm(new Color32(228, 122, 150, 255), .5f); Ob("몸", Lathe(new[] { V(0, -.075f), V(.030f, -.070f), V(.036f, -.020f), V(.028f, .050f), V(.026f, .095f), V(.022f, .095f), V(.020f, .06f), V(0, .06f) }, 24), pk, default, Quaternion.identity, Vector3.one, y.dryer); Box("손잡이", new Vector3(0, -.030f, -.070f), new Vector3(.026f, .034f, .100f), pk, y.dryer); foreach (var o in new[] { y.brush, y.pen, y.dryer, y.tube, y.cup, y.sR, y.sW }) o.gameObject.SetActive(false); y.late = r.gameObject.AddComponent<Late>(); Water(1);
    }
    // 대야에 탄 진하기. 물이 많으면 옅음
    float Conc => yeom.vol > .02f ? Mathf.Min(2.2f, 2.9f * yeom.pig / yeom.vol) : 0;
    void Water(float dt)
    {
        var y = yeom; float c = Conc; y.shown = Mathf.Lerp(y.shown, c, 1 - Mathf.Exp(-2.4f * dt)); float h = .013f + .046f * y.vol / 4, w = Mathf.Lerp(.086f, .122f, Mathf.InverseLerp(.009f, .066f, h)); y.water.gameObject.SetActive(y.vol > .03f); y.water.localPosition = new Vector3(Bas.x, .005f + h, Bas.y); y.water.localScale = new Vector3(w, 1, w); float d = y.shown * 1.5f; y.waterM.SetColor("_BaseColor", new Color(Mathf.Lerp(.62f, .80f, Mathf.Clamp01(d)) * Mathf.Exp(-.10f * d), .78f * Mathf.Exp(-2.3f * d), .84f * Mathf.Exp(-2.1f * d)));
    }
    // ── 내 눈 ── 손끝이 코앞인 일이라 몸은 감추고 큰 손으로 함. 손에 쥔 것의 끝이 tip, 자루는 stick 쪽
    static readonly Son.Pose Jwim = new Son.Pose { i = new Vector3(44, 44, 22), m = new Vector3(52, 52, 28), r = new Vector3(64, 66, 36), p = new Vector3(68, 70, 40), t1 = new Vector3(20, 10, 22), t2 = new Vector3(16, -14, -14), t3 = new Vector3(0, -12, -16) };
    Son big; Renderer[] hid; float near0, bigK = 1; bool myEye;
    bool Nun(bool on, float k = 1, Vector3 body = default)
    {
        if (on && !big) { var j = FindAnyObjectByType<Jorip>(FindObjectsInactive.Include); big = j ? j.son : null; if (!big) return false; } if (!big) return false; var c = boy.cam.GetComponent<Camera>(); if (on) { Son.eye = c.transform; bigK = k; big.Size(k); big.body = body; big.elbow = .9f; big.side = 14; big.lift = 24; if (!myEye) { near0 = c.nearClipPlane; hid = me.GetComponentsInChildren<SkinnedMeshRenderer>(); } } if (on != myEye) { foreach (var r in hid) if (r) r.enabled = !on; c.nearClipPlane = on ? .02f : near0; } myEye = on; if (!on) big.Hide(); return true;
    }
    void Jwi(Vector3 hold, Vector3 stick, float thick)
    {
        var fore = new Vector3(-.72f, -.38f, .58f).normalized; var back = Vector3.ProjectOnPlane(new Vector3(.35f, .95f, -.10f), fore).normalized; big.Palm(hold - fore * .052f * bigK + back * .030f * bigK, fore, back, Jwim); var side = Vector3.Cross(stick, fore).normalized; big.Touch(0, hold + stick * .005f * bigK + fore * thick - side * .001f); big.Touch(4, hold - fore * thick); big.Touch(1, hold - stick * .010f * bigK + fore * thick - side * .0024f * bigK);
    }
    static bool Down(UnityEngine.InputSystem.Key k, bool pad) => Pad.Kb != null && Pad.Kb[k].isPressed || pad;

    // ── 칠하기 ── 붓이 늘 마우스를 따라오고 누르면 칠해짐. 대야에 가면 저절로 적셔지고, 거기서 꾹 누르면 덕배가 빨강을 더 짬. 물은 덕배가 알아서 탐(아끼느라). 다 칠했으면 드라이기를 톡
    static readonly Vector2 Dr = new Vector2(-.44f, .33f); static Vector2 Pn(int i) => new Vector2(-.335f, -.045f - .052f * i); Transform[] pens;
    // 서랍에서 꺼내 온 흰 티를 두 손으로 펴 들고 옴
    GameObject huin; void Huin() { var o = Ot.Make(new Ti(), 1.14f); huin = o.gameObject; left.Add(huin); o.Hold(me, 0); me.keep = (b, dt) => Two(b, .168f, .84f, .235f); }
    IEnumerator Ti_(string who)
    {
        yield return Fade(true, .22f); if (huin) Destroy(huin); if (yeom == null || !yeom.root) Kkalgi(); var y = yeom; var r = y.root; var deok = Find("덕배"); var hyun = Find("현우"); var act = me.act; bool large = who == "연습", auto = who == "동수"; float k = large ? 1.14f : .96f, t0 = Real.Now; if (!deok || !hyun) { Note("없음 " + who + " 칠할 애"); yield break; }
        if (y.ot) { y.ot.Floor(r.position + new Vector3(y.n % 2 == 0 ? 1.02f : -1.06f, .004f, -.42f), Quaternion.Euler(90, y.n % 2 == 0 ? 13 : -11, 0)); y.n++; } if (!Nun(true, 1.95f, new Vector3(.19f, -.22f, .06f))) { Note("큰 손 없음"); yield break; } var ti = Ti.All[who] = new Ti(); y.ot = Ot.Make(ti, k); left.Add(y.ot.gameObject); y.ot.Floor(r.position + new Vector3(0, .006f, (Ot.Top - Ti.SY / 2) * k), Quaternion.Euler(90, 0, 0)); if (!var.ContainsKey("빨강통")) Set("빨강통", 3.2f); float tube = Mathf.Max(N("빨강통"), who == "보라" ? .5f : who == "지혜" ? .3f : 0), all = tube, pig0 = y.pig;
        Vector3 W(Vector2 p, float h = 0) => r.position + new Vector3(p.x, h, p.y); Vector2 C(Vector2 p) => new Vector2(p.x / k, p.y / k + Ti.SY / 2); void Put(Baeu b, float x, float z, float yaw, string body) { b.keep = null; b.firm = false; b.Body(""); Empty(b); b.Put(W(new Vector2(x, z)), yaw); if (body != "") b.Body(body); }
        Put(me, 0, -1.0f, 0, ""); Put(deok, .95f, .37f, 229, "쪼그림"); Put(hyun, -.80f, .54f, 126, "쪼그림"); me.frozen = true; me.Look((Baeu)null); var cam = boy.cam.GetComponent<Camera>(); Vector3 e0 = W(new Vector2(.03f, -.70f), .74f), l0 = W(new Vector2(.05f, .02f)); eye.Fix(e0, l0, 45); ui.Task(who == "연습" ? "" : who + " 티. " + (who == "보라" ? "호랑이" : who == "동수" ? "돈가스" : "글씨"));
        var his = deok.GetComponentInChildren<Momjit>(); var hand = new Vector2(.04f, .30f); float lift = .06f, q = 0, w = 0, turn = 0, t = 0, wetB = 0, conc = 0; int tool = 0; var hair = new float[15]; var rnd = new float[15]; for (int i = 0; i < 15; i++) rnd[i] = Random.value; var full = new float[] { 1 };
        // 손이 다 움직인 다음에 붓이랑 물감을 손에 맞춤
        System.Action tools = y.late.go = () =>
        {
            var tip = W(hand, lift); var g = tool == 0 ? y.brush : y.pen; if (g.gameObject.activeSelf) { var up = tool == 0 ? new Vector3(.40f, .82f, -.42f).normalized : new Vector3(.46f, .76f, -.46f).normalized; var side = Vector3.ProjectOnPlane(Quaternion.Euler(0, turn, 0) * Vector3.right, up); g.SetPositionAndRotation(tip, Quaternion.LookRotation(Vector3.Cross(side, up), up)); g.localScale = Vector3.one * (tool == 0 ? 1.25f : 1.45f); if (tool == 0) Jwi(tip + up * .150f, up, .0100f); else Jwi(tip + up * .075f, up, .0118f); }
            if (y.tube.gameObject.activeSelf)
            {
                var a = his.Pinch(0); var dn = Quaternion.Slerp(deok.transform.rotation * Quaternion.Euler(0, 0, 70), Quaternion.Euler(8, 0, 12), Ease_(q)); y.tube.SetPositionAndRotation(a, dn); y.tube.localScale = new Vector3(1, 1, Mathf.Lerp(1, .62f, (1 - tube / 6) * .8f + .2f * q)); var no = y.tube.TransformPoint(0, -.052f, 0); bool on = q > .8f && tube > .001f; y.sR.gameObject.SetActive(on); if (on) { float s = y.water.gameObject.activeSelf ? y.water.position.y : r.position.y + .015f; y.sR.SetPositionAndRotation(new Vector3(no.x, s, no.z), Quaternion.identity); y.sR.localScale = new Vector3(.0042f, no.y - s, .0042f); }
                var b = his.Pinch(1); y.cup.SetPositionAndRotation(b, Quaternion.Euler(0, deok.transform.eulerAngles.y, 0) * Quaternion.Euler(Mathf.Lerp(0, 112, Ease_(w)), 0, 0)); on = w > .8f; y.sW.gameObject.SetActive(on); if (on) { var m = y.cup.TransformPoint(0, .038f, .028f); float s = y.water.gameObject.activeSelf ? y.water.position.y : r.position.y + .015f; y.sW.SetPositionAndRotation(new Vector3(m.x, s, m.z), Quaternion.identity); y.sW.localScale = new Vector3(.0075f, Mathf.Max(.01f, m.y - s), .0075f); }
            }
        };
        void Body(float dt, float far)
        {
            // 먼 데로 손이 가면 몸이 따라 기욺
            bow = Vector2.Lerp(bow, new Vector2(hand.x * far, (hand.y + .02f) * far * 1.5f), 1 - Mathf.Exp(-2.6f * dt)); var o_ = new Vector3(bow.x, 0, bow.y); eye.Slide(e0 + o_, l0 + o_ * .62f); gapSum += (big.pull - 1) * dt; gapT += dt;
            var d = deok.act; var o = deok.transform; d.reach = Vector3.Lerp(o.TransformPoint(.15f, .35f, .27f), W(Bas, .205f) + o.right * .03f, Ease_(q)); d.reach2 = Vector3.Lerp(o.TransformPoint(-.15f, .34f, .26f), W(Bas, .235f) - o.right * .045f - o.forward * .035f, Ease_(w)); d.reachW = d.reachW2 = y.tube.gameObject.activeSelf ? 1 : 0; d.grip++; if (y.tube.gameObject.activeSelf) { Momjit.Nip(d, 0); Momjit.Nip(d, 1); } deok.Look(W(hand, .05f)); hyun.Look(W(hand, .05f));
        }
        if (auto) { Auto_(ti, 1.7f, 11); Set("빨강통", Mathf.Max(.3f, tube - .9f)); for (int i = 0; i < 26; i++) y.muk.Dab(new Vector2(Random.Range(-.7f, .1f), Random.Range(-.3f, .5f)), Random.Range(.004f, .022f), 1.1f); deok.folk.Paint(Eolluk()); } else { foreach (var o in new[] { y.brush, y.tube, y.cup }) o.gameObject.SetActive(true); }
        y.hairM.SetColor("_BaseColor", new Color(.90f, .86f, .76f)); yield return new WaitForSeconds(.35f); black = false; ui.Wipe(); yield return ui.Dark(false, .25f); if (auto) { yield return new WaitForSeconds(Banter("티 덕배 칠함")); }

        float acc = 0, look = 0, mean = 0, cover = 0, spl = 0, drip = 0, tick = 0, idle = 0; int stage = -1, splats = 0, botN = 0, saw = 0; bool was_p = false, pour = false, can = false; var way = new List<Vector2>(); if (bot && !auto) { int row = 0; for (float yy = .488f; yy > .01f; yy -= .046f, row++) if (Ti.Row(yy, out float ww)) { var a = new Vector2(-ww, yy); var b = new Vector2(ww, yy); if (row % 2 == 1) (a, b) = (b, a); way.Add(a); way.Add(b); } }
        while (!auto)
        {
            float dt = Mathf.Max(.0005f, Time.deltaTime); t += dt; var mv = Stroke_(); var go = Ttara.On(cam, W(hand, .02f), Vector3.up, mv); var was = hand; hand += new Vector2(go.x, go.z); hand = new Vector2(Mathf.Clamp(hand.x, -.48f, .68f), Mathf.Clamp(hand.y, -.38f, .40f)); bool press = Pad.Hit, tok = press && !was_p, dr = can && (hand - Dr).sqrMagnitude < .0090f, over = (hand - Bas).sqrMagnitude < .0115f, sq = over && press || Down(UnityEngine.InputSystem.Key.Q, false), wa = pour || Down(UnityEngine.InputSystem.Key.R, false); if (pour ? y.vol > 1.35f : q < .2f && y.vol < .36f && y.pig > (tube > .001f ? .30f : .03f)) pour = !pour; q = Mathf.MoveTowards(q, sq ? 1 : 0, dt * 6); w = Mathf.MoveTowards(w, wa ? 1 : 0, dt * 5); float d = (hand - was).magnitude, v = d / dt; var dir = d > 1e-5f ? (hand - was) / d : new Vector2(1, 0);
            if (q > .8f) { float g = Mathf.Min(tube, .42f * dt); if (tube > 0 && tube - g <= 0) Banter("티 다 씀"); tube -= g; y.pig += g; y.vol = Mathf.Min(4, y.vol + g * .35f); if (g > 0 && (tick += dt) > .16f) { tick = 0; Sfx.Play(ear, "jjuk", .35f, Random.Range(.8f, 1.0f)); deok.act.shake = .15f; } if (y.pig > .45f && (saw & 1) == 0) { saw |= 1; if (large) Banter("티 짜기"); } } else deok.act.shake = 0;
            if (w > .8f) { y.vol = Mathf.Min(4, y.vol + 1.5f * dt); if ((drip += dt) > .22f) { drip = 0; Sfx.Play(ear, "chal", .35f, Random.Range(.9f, 1.15f)); } if (y.vol > 1.0f && (saw & 2) == 0) { saw |= 2; if (large) Banter("티 물"); } } float have = Conc;
            // 적시기
            if (over && y.vol > .05f && wetB < 1) { if (wetB < .75f && lift < .05f) Sfx.Play(ear, "chal", .4f, .8f); float g = Mathf.Min(1 - wetB, dt * 5); float vol = Mathf.Min(y.vol, g * .5f), pg = y.pig * vol / y.vol; conc = (conc * wetB + have * g) / (wetB + g); wetB += g; y.vol -= vol; y.pig -= pg; for (int i = 0; i < 15; i++) if (Random.value < .1f) rnd[i] = Random.value; } Water(dt); lift = Mathf.Lerp(lift, over ? y.vol > .05f ? .024f : .040f : press ? .006f : .046f, 1 - Mathf.Exp(-20 * dt));
            void Touch(Vector2 p, float pw) { if (wetB <= .01f) return; var side = new Vector2(-dir.y, dir.x); for (int i = 0; i < 15; i++) hair[i] = Mathf.Clamp01((wetB * 2.8f - rnd[i] * 1.1f + .12f) * 2.4f) * (.86f + .28f * rnd[(i * 7 + 3) % 15]); float on = ti.Dab(C(p), side, .038f / k, conc * .085f * pw, .25f + .7f * wetB, hair); if (on < .97f) y.muk.Dab(p, .034f, conc * .05f * pw); wetB = Mathf.Max(0, wetB - .0060f / 2.3f); }
            if (press && !over && !dr) { if (!was_p) { acc = 0; Touch(hand, 1); } acc += d; while (acc >= .006f) { acc -= .006f; Touch(hand - dir * acc, 1); } if (d < .0004f && wetB > .1f && (idle += dt) > .09f) { idle = 0; Touch(hand, .5f); } if ((look += d) > .055f) { look = 0; Sfx.Play(ear, Bus, Mathf.Clamp(.14f + v * .16f, .14f, .55f), Random.Range(.8f, 1.05f) + .1f * v); } }
            if (press && v > 2.4f && wetB > .3f && conc > .15f && (spl -= dt) < 0) { spl = Random.Range(.03f, .09f); var at = hand + dir * Random.Range(.04f, .24f) + Random.insideUnitCircle * .07f; float rr = Random.Range(.0022f, .0062f); ti.Dab(C(at), dir, rr / k, conc * .9f, .3f, full); y.muk.Dab(at, rr, conc); Sfx.Play(ear, "tok", .10f, Random.Range(1.6f, 2.2f)); if (++splats == 14) { Banter("티 튐"); hyun.Face(5); } }
            if (!press && !over && wetB > .7f && conc > .1f && (tick += d) > .19f) { tick = 0; ti.Dab(C(hand), dir, .0048f / k, conc * .6f, .5f, full); y.muk.Dab(hand, .0046f, conc * .7f); wetB -= .01f; } was_p = press; if (v > .5f) turn = Mathf.Lerp(turn, Mathf.Clamp(Mathf.DeltaAngle(0, -Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg - 90), -55, 55), 1 - Mathf.Exp(-7 * dt)); float rd = Mathf.Clamp01(conc * 1.3f) * Mathf.Clamp01(wetB * 3 + .5f); y.hairM.SetColor("_BaseColor", Color.Lerp(new Color(.90f, .86f, .76f), new Color(.74f, .07f, .08f), rd)); ti.Flow(dt); y.muk.Flow(); Body(dt, .24f);
            if ((acc2 += dt) > .3f) { acc2 = 0; mean = ti.Mean(out cover); if (cover > .62f && cover < .86f && t > 14 && (saw & 4) == 0) { saw |= 4; Banter("티 빈 데"); } }
            // 처음엔 하나씩 알려 줌
            bool none = tube <= .001f && (y.vol < .05f || have < .10f) && wetB * conc < .05f; can = none || cover > .80f || t > 80 && cover > .3f || t > 130; int s = can ? 9 : large && y.pig < .22f && cover < .02f && wetB < .2f ? 0 : large && y.vol < .9f && cover < .02f && wetB < .2f ? 1 : large && wetB < .2f && cover < .02f ? 2 : large && cover < .10f ? 3 : 4; if (s != stage) { stage = s; if (s == 0) ui.Keys("대야에 대고 꾹", "빨강 짜기"); else if (s < 3) ui.Keys("대야에 톡", "붓 적시기"); else if (s == 3) ui.Keys("누르고 쓱쓱", "칠하기"); else ui.Keys("누르고 쓱쓱", "칠하기", "대야에 대고 꾹", "빨강 더"); }
            if (can) { if (!y.dryer.gameObject.activeSelf) { y.dryer.gameObject.SetActive(true); y.dryer.SetPositionAndRotation(W(Dr, .040f), Quaternion.LookRotation(new Vector3(-.50f, 0, .87f), new Vector3(.87f, 0, .50f))); Sfx.Play(ear, "clack", .3f, .8f); } y.dryer.localScale = Vector3.one * (1.12f + .05f * Mathf.Sin(t * 5)); boy.talk.Mark(W(Dr, .10f), "톡", "다 칠함"); }
            if (bot)
            {
                if (none) break; if (botN == 0) { if (!pour && (y.vol > 1.3f || tube <= .001f)) botN = 1; } else if (y.vol < .15f && tube > .001f) botN = 0;
                Vector2 aim; bool pr = false; if (botN == 0 || y.vol > .05f && (wetB < .10f || over && wetB < .95f)) { aim = Bas; pr = botN == 0 && over && y.pig < .62f && tube > .001f; } else if (way.Count > 0) { aim = way[0]; aim = new Vector2(aim.x * k, (aim.y - Ti.SY / 2) * k); aim.y = Mathf.Clamp(aim.y, -.37f, .41f); pr = way.Count % 2 == 1 || (aim - hand).magnitude < .02f; if ((aim - hand).magnitude < .012f) way.RemoveAt(0); } else { aim = new Vector2(.3f, .2f); if (can) break; int row = 0; for (float yy = .47f; yy > .02f; yy -= .06f, row++) if (Ti.Row(yy, out float ww)) { way.Add(new Vector2(-ww, yy)); way.Add(new Vector2(ww, yy)); } }
                var s0 = cam.WorldToScreenPoint(W(hand, .02f)); var s1 = cam.WorldToScreenPoint(W(hand + Vector2.ClampMagnitude(aim - hand, (fast ? 3.4f : 1.5f) * dt), .02f)); Hand_((Vector2)(s1 - s0) * (1080f / Screen.height), pr);
            }
            if (can && (Pad.Use || dr && tok)) break; if (t > 200) { Note("다 못 칠함"); break; } yield return null;
        }
        Hand_(default); Key_(); ui.Keys(); if (!auto) { mean = ti.Mean(out cover); Set("빨강통", tube); bool pale = mean < .42f; Set("연함" + who, pale ? 1 : 0); if (pale) Set("연함", N("연함") + 1); Banter(pale ? "티 연함" : "티 진함"); Note($"티 {who} 칠하기 {t:0}초, 진하기 {mean:0.00}, 덮은 몫 {cover:0.00}, 쓴 빨강 {all + pig0 - tube - y.pig:0.00}, 남은 것 {tube + y.pig:0.00}, 팔 늘어난 몫 {gapSum / Mathf.Max(.01f, gapT):0.00}"); }

        // 말리기
        foreach (var o in new[] { y.brush, y.tube, y.cup, y.sR, y.sW }) o.gameObject.SetActive(false); q = w = 0; Momjit.Nip(deok.act, 0, false); Momjit.Nip(deok.act, 1, false); big.Hide(); bow = default; eye.Slide(e0, l0); if (!auto)
        {
            y.dryer.gameObject.SetActive(true); y.dryer.localScale = Vector3.one; y.late.go = () => { var a = his.Hand(0); var to = W(new Vector2(-.05f, .05f)) - a; y.dryer.SetPositionAndRotation(a + Vector3.up * .055f, Quaternion.LookRotation(Vector3.Cross(to, Vector3.up).normalized, to.normalized) * Quaternion.Euler(0, 90, 0)); }; Sfx.Play(ear, Wing, .55f); float s0 = 0; yield return Over_(1.75f, u => { var o = deok.transform; deok.act.reach = o.TransformPoint(.05f + .05f * Mathf.Sin(u * 22), .50f, .38f); deok.act.reachW = Mathf.Clamp01(u * 8); deok.act.reachW2 = 0; deok.act.grip++; y.ot.dry = Mathf.Sin(u * Mathf.PI); ti.Flow(Time.deltaTime); if (s0 == 0 && u > .3f) { s0 = 1; Banter("티 드라이기"); } }); y.ot.dry = 0; y.dryer.gameObject.SetActive(false); deok.act.reachW = 0;
        }
        ti.Dry();

        // ── 그리기 ──
        tool = 1; int col = 0; t = 0; hand = new Vector2(.02f, .10f); lift = .03f; Nun(true, 1.62f, new Vector3(.19f, -.22f, .05f)); e0 = W(new Vector2(.02f, -.52f), .66f); l0 = W(new Vector2(.02f, large ? .055f : .045f)); eye.Fix(e0, l0, large ? 43 : 38); y.pen.gameObject.SetActive(true); y.late.go = tools; void Col(int c) { col = (c + 3) % 3; y.penM.SetColor("_BaseColor", (Color)PenC[col] * .92f); } Col(0); float said = 0; stage = -1; was_p = false; look = 0; if (pens == null || !pens[0]) { pens = new Transform[3]; for (int i = 0; i < 3; i++) { var g = Instantiate(y.pen.gameObject, r); g.name = "매직" + i; pens[i] = g.transform; var pm = new Material(y.penM); pm.SetColor("_BaseColor", (Color)PenC[i] * .92f); foreach (var q_ in g.GetComponentsInChildren<Renderer>()) if (q_.sharedMaterial == y.penM) q_.sharedMaterial = pm; } } for (int i = 0; i < 3; i++) { pens[i].SetPositionAndRotation(W(Pn(i) + new Vector2(.08f, 0), .0135f), Quaternion.LookRotation(Vector3.up, Quaternion.Euler(0, 4 - i * 5, 0) * Vector3.left)); pens[i].localScale = Vector3.one * 1.45f; } var bon = bot ? Bon(who) : null; int bi = 0, bj = 0; bool armed = false;
        while (true)
        {
            float dt = Mathf.Max(.0005f, Time.deltaTime); t += dt; var go = Ttara.On(cam, W(hand, .01f), Vector3.up, Stroke_()); var was = hand; hand += new Vector2(go.x, go.z); hand = new Vector2(Mathf.Clamp(hand.x, -.36f, .36f), Mathf.Clamp(hand.y, -.30f, .30f)); if (!Pad.Hit) armed = true; int at_ = -1; for (int i = 0; i < 3; i++) { pens[i].gameObject.SetActive(i != col); if (Mathf.Abs(hand.x - Pn(i).x) < .085f && Mathf.Abs(hand.y - Pn(i).y) < .026f) at_ = i; } bool tok = Pad.Hit && armed && !was_p && at_ >= 0, down_ = tok && at_ == col && ti.ink > .12f; if (tok) { armed = false; if (at_ != col) { Col(at_); Sfx.Play(ear, "click", .35f, 1.2f); } } bool press = Pad.Hit && armed && at_ < 0; lift = Mathf.Lerp(lift, press ? .007f : .022f, 1 - Mathf.Exp(-26 * dt)); var kb = Pad.Kb; if (kb != null) { if (kb.digit1Key.wasPressedThisFrame) Col(0); if (kb.digit2Key.wasPressedThisFrame) Col(1); if (kb.digit3Key.wasPressedThisFrame) Col(2); } int wh = Pad.Wheel; if (wh != 0) { Col(col + wh); Sfx.Play(ear, "click", .3f, 1.3f); }
            if (press) { ti.Pen(C(was), C(hand), PenR[col] / k, PenC[col], col == 1 ? .6f : 0); if ((look += (hand - was).magnitude) > .030f) { look = 0; if (col == 2) Sfx.Play(ear, Bus, .2f, 1.2f); else Sfx.Play(ear, "sarak", .24f, Random.Range(1.5f, 1.8f)); } } was_p = press; ti.Flow(dt); Body(dt, .16f); if (said < 1 && t > (fast ? .2f : 1.0f)) { said = 1; Banter("티 그리기 " + who); }
            can = ti.ink > .30f || t > 22; int s = can ? 1 : 0; if (s != stage) { stage = s; ui.Keys("누르고 쓱쓱", "그리기", "매직 톡", "바꿔 쥐기"); } if (can) boy.talk.Mark(W(Pn(col), .03f), "내려놓기", "다 그림");
            if (bot)
            {
                if (bi >= bon.Count) { if (can) break; } else { var (c, l) = bon[bi]; if (c != col) Col(c); var aim = l[bj]; aim = new Vector2(aim.x * k, (aim.y - Ti.SY / 2) * k); bool pr = bj > 0; if ((aim - hand).magnitude < .0035f) { bj++; if (bj >= l.Length) { bj = 0; bi++; } } var s0 = cam.WorldToScreenPoint(W(hand, .01f)); var s1 = cam.WorldToScreenPoint(W(hand + Vector2.ClampMagnitude(aim - hand, (fast ? 3f : .9f) * dt), .01f)); Hand_((Vector2)(s1 - s0) * (1080f / Screen.height), pr); }
            }
            if (can && Pad.Use || down_) break; if (t > 240) break; yield return null;
        }
        foreach (var o in pens) o.gameObject.SetActive(false); Hand_(default); ui.Keys(); ti.Fix(); bool blank = ti.ink < .12f; Set("안그림" + who, blank ? 1 : 0); Sfx.Play(ear, "clack", .4f, 1.3f);

        // 들어서 보여 줌
        yield return Fade(true, .16f); y.pen.gameObject.SetActive(false); y.late.go = null; Nun(false); act.Off(); me.frozen = false; Put(deok, 0, .42f, 180, ""); Put(me, .60f, .60f, 214, ""); Put(hyun, -.62f, .62f, 148, ""); y.ot.Hold(deok, 0); deok.keep = (b, dt) => Two(b, .152f * k / .92f, large ? .90f : .86f, .215f); me.Look(W(new Vector2(0, .25f), .72f)); hyun.Look(W(new Vector2(0, .25f), .72f)); deok.Look(cam.transform.position + Vector3.up * .1f); deok.Face(2); deok.firm = true; eye.Fix(W(new Vector2(.03f, -1.10f), 1.12f), W(new Vector2(0, .35f), .90f), 41); yield return new WaitForSeconds(.45f); black = false; yield return ui.Dark(false, .16f); Sfx.Play(ear, "flap", .5f); if (!large || blank) yield return new WaitForSeconds(.4f + Banter(blank ? "티 안 그림" : "티 봄 " + who)); else yield return new WaitForSeconds(.9f); yield return new WaitForSeconds(.5f); ti.Save(TiPath(who)); Set("티" + who, 1); ui.Task(""); play_ += Real.Now - t0; Note($"티 {who} {Real.Now - t0:0}초, 그은 길이 {ti.ink:0.0}미터");
    }
    float acc2, gapSum, gapT; Vector2 bow;
    static Texture2D eolluk; static Texture2D Eolluk() { if (eolluk) return eolluk; const int n = 256; var t = eolluk = new Texture2D(n, n, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; var c = new Color32[n * n]; for (int y = 0; y < n; y++) for (int x = 0; x < n; x++) { float a = 0; foreach (var (cx, cy, r) in new[] { (.24f, .36f, .085f), (.31f, .30f, .045f), (.78f, .52f, .040f), (.52f, .16f, .034f) }) { float dx = x / (float)n - cx, dy = (y / (float)n - cy) * 1.5f, q = Mathf.Sqrt(dx * dx + dy * dy) + (Mathf.PerlinNoise(x * .09f, y * .09f) - .5f) * .05f; a = Mathf.Max(a, Mathf.Clamp01((r - q) * 60)); } c[y * n + x] = new Color32(204, 34, 32, (byte)(a * 225)); } t.SetPixels32(c); t.Apply(true); return t; }

    // 시험 손이 그리는 것. 저장해 둔 그림이 없을 때도 이걸로
    static List<(int c, Vector2[] l)> Bon(string who)
    {
        var o = new List<(int, Vector2[])>(); void L(int c, params float[] p) { var v = new Vector2[p.Length / 2]; for (int i = 0; i < v.Length; i++) v[i] = new Vector2(p[i * 2], p[i * 2 + 1]); o.Add((c, v)); } void O(int c, float x, float y, float a, float b, float f = 0, float t = 6.4f, int n = 22) { var v = new Vector2[n + 1]; for (int i = 0; i <= n; i++) { float q = Mathf.Lerp(f, t, i / (float)n); v[i] = new Vector2(x + a * Mathf.Cos(q) * (1 + .04f * Mathf.Sin(q * 3)), y + b * Mathf.Sin(q)); } o.Add((c, v)); }
        if (who == "보라") { O(1, 0, .26f, .105f, .092f); O(1, -.080f, .345f, .026f, .026f, -.4f, 3.9f, 12); O(1, .080f, .345f, .026f, .026f, -.8f, 3.5f, 12); L(0, -.030f, .325f, .030f, .327f); L(0, -.024f, .309f, .024f, .310f); L(0, -.030f, .293f, .030f, .294f); L(0, 0, .328f, .001f, .292f); O(0, -.042f, .262f, .010f, .013f, 0, 6.4f, 10); O(0, .042f, .264f, .010f, .013f, 0, 6.4f, 10); L(0, -.012f, .236f, .012f, .236f, 0, .224f, -.012f, .236f); O(0, 0, .226f, .034f, .026f, 3.3f, 6.1f, 12); foreach (int s in new[] { -1, 1 }) { L(0, s * .100f, .280f, s * .066f, .274f); L(0, s * .104f, .255f, s * .070f, .253f); L(1, s * .036f, .226f, s * .128f, .236f); L(1, s * .036f, .218f, s * .126f, .208f); } }
        else if (who == "동수") { O(1, 0, .25f, .150f, .090f); O(1, 0, .25f, .122f, .068f); for (int i = 0; i < 9; i++) { float x = -.082f + i * .0150f, h = .044f * Mathf.Sqrt(Mathf.Max(.05f, 1 - Mathf.Pow((x + .022f) / .072f, 2))); L(2, x, .25f - h, x + .004f, .25f + h); } O(0, -.022f, .25f, .070f, .048f); L(0, -.070f, .262f, -.044f, .272f, -.028f, .246f, -.006f, .268f, .014f, .240f, .030f, .258f); for (int i = 0; i < 6; i++) L(1, .066f + i * .007f, .222f + i % 2 * .006f, .072f + i * .006f, .278f - i % 3 * .006f); }
        else if (who == "지혜") { O(1, -.142f, .27f, .024f, .030f); L(1, -.100f, .318f, -.099f, .214f); L(1, -.076f, .308f, -.034f, .309f, -.050f, .236f); L(1, -.004f, .322f, -.003f, .212f); L(1, -.034f, .284f, -.004f, .285f); L(1, -.038f, .260f, -.004f, .260f); L(1, .022f, .310f, .064f, .311f, .064f, .280f, .024f, .278f, .023f, .244f, .070f, .246f); L(1, .090f, .322f, .091f, .212f); L(1, .091f, .270f, .112f, .271f); L(2, .140f, .322f, .138f, .250f); L(2, .138f, .222f, .140f, .220f); L(2, -.150f, .190f, .140f, .194f); }
        else { O(1, 0, .27f, .094f, .092f); var a = new float[12]; for (int i = 0; i < 6; i++) { a[i * 2] = .032f * Mathf.Sin(i * 1.2566f); a[i * 2 + 1] = .27f + .032f * Mathf.Cos(i * 1.2566f); } L(0, a); for (int i = 0; i < 5; i++) L(0, a[i * 2], a[i * 2 + 1], .088f * Mathf.Sin(i * 1.2566f), .27f + .086f * Mathf.Cos(i * 1.2566f)); L(1, -.150f, .20f, -.112f, .222f); L(1, -.158f, .24f, -.116f, .250f); } return o;
    }

    // ── 널어 놓기 ── 철봉 셋에 하나씩 집게로. 앞에 상자 하나
    void TiGeolgi()
    {
        Jwapan("티", -5.515f, -3.50f, 90); var bo = new[] { (-2.10f, 1.62f), (-3.50f, 1.28f), (-4.90f, .96f) }; var red = Cm(new Color32(220, 70, 60, 255), .5f); var blue = Cm(new Color32(70, 130, 200, 255), .5f); tees.Clear(); int i = 0; foreach (var n in new[] { "보라", "동수", "지혜" }) { var o = Ot.Make(TiOf(n), .90f); o.Pegs(i % 2 == 0 ? red : blue); o.Hang(new Vector3(-6.985f, bo[i].Item2 - .055f, bo[i].Item1), Quaternion.Euler(0, 270, 0)); left.Add(o.gameObject); tees[n] = o.transform; i++; }
    }

    // ── 입히기 ── 흰 옷으로 구운 그림에 칠한 티를 얹음. drip은 물감이 흘러내린 만큼
    static Material ipM; readonly Dictionary<string, RenderTexture[]> ips = new Dictionary<string, RenderTexture[]>(); bool reds; float drip_;
    void Ip(Baeu b)
    {
        var a = IyArt.One; if (!b || !b.folk || a.ti == null || a.ti.Length < 12 || a.geo == null || a.geo.Length < 4) return; int k = b.who switch { "보라" => 0, "동수" => 3, "지혜" => 6, "엄마" => 9, _ => -1 }; Texture c, s, m; Ti t = null; if (k >= 0) { c = a.ti[k]; s = a.ti[k + 1]; m = a.ti[k + 2]; t = TiOf(b.who == "엄마" ? "연습" : b.who); } else if (b.who == "나") { c = a.geo[0]; s = a.geo[1]; m = a.geo[2]; } else if (b.who == "덕배") { c = b.folk.Lit; s = b.folk.Dim; m = a.geo[3]; if (drip_ <= 0) return; } else return;
        if (k < 0 && drip_ <= 0) { b.folk.Wear(c, s); return; } if (!ipM) ipM = new Material(Resources.Load<Shader>("Baeu/TiIp")); if (!ips.TryGetValue(b.who, out var rt)) { rt = new RenderTexture[2]; for (int i = 0; i < 2; i++) rt[i] = new RenderTexture(2048, 2048, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { useMipMap = true, autoGenerateMips = false, anisoLevel = 4, name = b.who + " 옷" }; ips[b.who] = rt; }
        ipM.SetTexture("_M", m); ipM.SetFloat("_On", t != null ? 1 : 0); ipM.SetFloat("_Drip", drip_); if (t != null) { t.Fix(); ipM.SetTexture("_Ti", t.tex); float d = t.Mean(out _); if (d <= 0) d = .9f; ipM.SetColor("_Avg", new Color(.98f * Mathf.Exp(-.17f * d), .97f * Mathf.Exp(-2.35f * d), .94f * Mathf.Exp(-2.0f * d))); } Graphics.Blit(c, rt[0], ipM); Graphics.Blit(s, rt[1], ipM); foreach (var x in rt) x.GenerateMips(); b.folk.Wear(rt[0], rt[1]);
    }
    void Reds(float drip) { reds = true; drip_ = drip; foreach (var b in All) Ip(b); }

    // ── 빨래 ── 건조대에 이불 대신 옷이 널려 있음
    void Ppallae()
    {
        var ib = FindAnyObjectByType<Ibul>(); if (!ib) return; var r = ib.Bare(); if (!r) return; float top = r.position.y + .925f; var c = r.position;
        // 줄에 걸침. back은 뒤로 넘어간 길이. 앞이 -z
        void Geol(string n, float x, float z, float yaw, float w, float h, float back)
        {
            float sd = x * 13 + z * 7; var l = Leaf.Make("빨래", Pm("빨래" + n, .05f, true), Pm("빨래" + n, .05f, true), 14, 22, (u, v) => { float s = v * h - back, a = Mathf.Abs(s), k = Mathf.Clamp01(a / (.6f * h)); float fx = (u - .5f) * w * (1 - .05f * k), fz = .010f * Mathf.Sin(u * 11 + sd) * k + .005f * Mathf.Sin(u * 23 + sd * 2) * k; return new Vector3(fx, -Mathf.Max(0, a - .012f) + .010f * (1 - Mathf.Clamp01(a / .014f)), Mathf.Sign(-s) * (.011f * Mathf.Clamp01(a / .010f) + .010f * k) + fz); }); l.transform.SetPositionAndRotation(new Vector3(c.x + x, top, c.z + z), Quaternion.Euler(0, yaw, 0)); l.Draw(); left.Add(l.gameObject);
        }
        void Yang(float x, float z, float yaw) { var p = Pan_("양말", Pm("빨래양말", .05f, true), new Vector3(c.x + x, top - .115f, c.z + z), Quaternion.Euler(0, yaw, Random.Range(-4f, 4f)), .165f, .22f); Box("집게", new Vector3(c.x + x - .028f, top - .008f, c.z + z), new Vector3(.010f, .050f, .014f), Cm(new Color32(90, 150, 210, 255), .5f)); }
        Geol("수건", 0, -.475f, 0, .36f, .70f, .30f); Geol("런닝", .25f, -.24f, -90, .38f, .47f, .10f); Geol("수건", .25f, .22f, -90, .36f, .70f, .26f); Geol("아빠", -.25f, .02f, 90, .50f, .62f, .16f); for (int i = 0; i < 6; i++) Yang(-.12f + .14f * (i % 3), -.28f + .32f * (i / 3), 8 * (i % 3) - 6);
    }

    // 다 같이 배 잡고 웃음
    IEnumerator Utgi(string[] who)
    {
        int i = 0; foreach (var n in who) { var b = Find(n); if (!b) continue; float late = i++ * .16f; StartCoroutine(One(b, late)); } yield return new WaitForSeconds(.5f); Banter("다 같이 웃음"); IEnumerator One(Baeu b, float late) { yield return new WaitForSeconds(late); b.Face(2); b.Do("배", 2.9f); Voice.Say(b.ear, "하하하 하하 하하하하", Baeu.Pitch(b.who), .3f); for (float t = 0; t < 2.9f; t += Time.deltaTime) { b.act.shake = .55f + .35f * Mathf.Sin(t * 17 + late * 9); b.act.hop = .012f * Mathf.Abs(Mathf.Sin(t * 11 + late * 7)); yield return null; } b.act.shake = 0; b.act.hop = 0; }
    }
}
