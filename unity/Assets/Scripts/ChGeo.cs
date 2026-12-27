using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 거리응원 큰길에 있는 것. 노점(두건, 장갑, 태극기, 번데기, 오징어, 물, 김밥), 트럭 북, 차 경적, 쓰레기 줍기, 공중전화. 먹고 사는 짓은 JitGeo
public static class ChGeo
{
    // 노점 자리(blender/geo.py의 TT). 앞이 -y
    static readonly Dictionary<string, Vector3> TT = new Dictionary<string, Vector3> { ["du"] = new Vector3(9.4f, -9.2f, -.30f), ["tae"] = new Vector3(10.3f, -6.6f, -.55f), ["beon"] = new Vector3(-6.6f, -13.2f, .18f), ["mul"] = new Vector3(-9.0f, -12.6f, .40f), ["truck"] = new Vector3(2.6f, -17.4f, -.12f) };
    public static Vector3 At(string n, float x, float y, float z = 0) { var q = TT[n]; float c = Mathf.Cos(q.z), s = Mathf.Sin(q.z); return Ch.V(q.x + x * c - y * s, q.y + x * s + y * c, z); }
    static Ajeossi Man(string n) { var o = GameObject.Find(n); return o ? o.GetComponent<Ajeossi>() : null; }
    static Jit J(string kind, string word, Vector3 at, Vector3 stand, float near, float high, params string[] says) { var g = new GameObject(word); var d = stand - at; d.y = 0; g.transform.SetPositionAndRotation(at, Quaternion.LookRotation(d)); var j = g.AddComponent<Jit>(); j.kind = kind; j.word = word; j.stand = stand; j.near = near; j.high = high; j.says = says; j.yaw = Mathf.Atan2(-d.x, -d.z) * Mathf.Rad2Deg; Chueok.list.Add(j); return j; }
    public static void Lay(Toucher t)
    {
        var du = Man("두건 아저씨"); var be = Man("번데기 아주머니"); var b1 = Bag(At("du", 1.12f, -.05f)); var b2 = Bag(At("beon", .92f, -.10f)); Jit S_(int k, string w, string st, float x, float z) { var j = J("sale", w, At(st, x, -.12f, z), At(st, x, -.80f), .50f, .18f); j.item = k; j.cook = du; return j; }
        S_(29, "두건 사기", "du", -.45f, .85f); S_(31, "빨간 장갑 사기", "du", .54f, .80f); S_(30, "큰 태극기 사기", "tae", .22f, .82f);
        var bu = J("bun", "번데기", At("beon", -.34f, 0, 1.03f), At("beon", -.34f, -.72f), .42f, .36f); bu.cook = be; bu.pan = At("beon", -.34f, 0, 1.03f); bu.bin = b2; var oj = J("oji", "구운 오징어", At("beon", .34f, -.02f, .885f), At("beon", .34f, -.72f), .42f, .40f); oj.cook = be; oj.pan = At("beon", .34f, -.02f, .885f); oj.bin = b2; var wa = J("water", "물 사기", At("mul", -.43f, -.02f, .80f), At("mul", -.43f, -.76f), .42f, .26f); wa.cook = be; wa.bin = b2; var gi = J("gimbap", "김밥 사기", At("mul", .52f, -.02f, .84f), At("mul", .52f, -.76f), .42f, .20f); gi.cook = be; gi.bin = b2;
        Jeonhwa.Lay("Geori", t);
        Ch.Put<BukCh>("북 치기", At("truck", 0, 1.41f, 1.62f), At("truck", 0, 2.72f), .95f, .35f); foreach (var (x, y) in new[] { (-5.6f, -25.2f), (1.4f, -24.8f), (7.2f, -25.4f) }) Ch.Put<Bbang>("빵빵 해 달라기", Ch.V(x, y, 1.0f), Ch.V(x, -23.4f), 1.1f, .5f);
        Sseu.n = 0; int i = 0; foreach (var (x, y) in new[] { (-3.4f, -10.6f), (5.9f, -13.1f), (-10.6f, -9.4f), (.9f, -12.9f), (8.2f, -16.6f), (-4.6f, -18.2f), (-11.2f, -19.4f), (10.6f, -20.8f) }) { var q = Ch.Put<Sseu>("줍기", Ch.V(x, y, .01f), Ch.V(x + .1f, y - .42f), .62f, .16f); q.Lay_(new[] { "kaen", "jongi", "mul" }[i++ % 3], i); }
    }
    static Vector3 Bag(Vector3 p) { var g = Stuff.One.Make("bong"); g.position = p; g.rotation = Quaternion.Euler(0, p.x * 50, 0); return p + Vector3.up * .34f; }
}

// ── 트럭 북 ── 형이 올려 줌. 왼쪽 단추는 한가운데 둥, 오른쪽 단추는 테두리 딱. 길에 있는 사람들이 외치면 다섯 번 쳐서 받음
public class BukCh : Ch
{
    static AudioClip Dung => Sfx.New("큰북 둥", 1.1f, (x, r) => Mathf.Sin(6.2832f * (58 * x + 34 * (1 - Mathf.Exp(-x * 20)) / 20 * 3)) * Mathf.Exp(-x * 5) * .95f + Rnd(r) * Mathf.Exp(-x * 110) * .4f); static AudioClip Ttak => Sfx.New("큰북 딱", .2f, (x, r) => (Mathf.Sin(6.2832f * 820 * x) * .4f + Mathf.Sin(6.2832f * 1930 * x) * .25f) * Mathf.Exp(-x * 42) + Rnd(r) * Mathf.Exp(-x * 120) * .5f);
    static AudioClip Uwa => Sfx.New("큰길 외침", 1.5f, (x, r) => { float e = Mathf.Sin(Mathf.Clamp01(x / 1.5f) * 3.1416f); low += (Rnd(r) - low) * .10f; return low * e * 1.5f; }); static float low;
    static readonly float[] B5 = { 0, .5f, 1, 2, 2.5f }; Transform st, box; FolkAnim man; float swing, kt = 9; bool rim;
    static readonly Acting.Pose Buk_ = new Acting.Pose().Hip(0, -.03f, 0, 4).Back(3, 0, 0, 2, 0, 0).Head(-4).Hand(.17f, .98f, .14f, -.20f, .62f, .08f).Elbow(1.2f, .5f, .4f, .4f).Foot(.07f, 0, .04f, -.07f, 0, -.05f).Tip(0, 0, 14, -14), Wave_ = new Acting.Pose().Hip(0, 0, .02f, 4).Back(2, 0, 0, 0, 0, 0).Head(-8).Hand(.22f, 1.18f, .06f, -.17f, .60f, .02f).Elbow(1.6f, .4f, 0, .3f);
    void Start() { box = new GameObject("궤짝").transform; box.position = ChGeo.At("truck", 0, 2.24f, 0); box.rotation = Quaternion.Euler(0, 7, 0); var c = Lump(new Color32(150, 112, 70, 255), Vector3.one, false, .15f); Destroy(c.gameObject); for (int i = 0; i < 4; i++) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube).transform; Destroy(q.GetComponent<Collider>()); q.SetParent(box, false); q.localPosition = new Vector3(0, .055f + i * .105f, 0); q.localScale = new Vector3(.56f, .085f, .40f); q.GetComponent<Renderer>().sharedMaterial = Stuff.One.Plain(new Color32((byte)(158 - i % 2 * 14), (byte)(118 - i % 2 * 12), 74, 255), .15f); } Wall(box.position + Vector3.up * .21f, new Vector3(.56f, .42f, .40f), 7); var m = GameObject.Find("북 치는 형"); if (m) man = m.GetComponent<FolkAnim>(); }
    // 아무도 안 칠 땐 형이 침. 다섯 번 치고 쉼
    Acting ma; Transform[] his; float mt; void Update()
    {
        if (!man) return; if (!ma) { ma = man.GetComponent<Acting>(); if (!ma) { man = null; return; } his = new[] { Chu("chae"), Chu("chae") }; ma.Go(Buk_, 2); } if (mine) { ma.reachW = Mathf.MoveTowards(ma.reachW, 0, dt * 3); ma.reachW2 = Mathf.MoveTowards(ma.reachW2, 0, dt * 3); foreach (var h in his) h.gameObject.SetActive(false); return; }
        float was = mt; mt += dt * 1.9f; if (mt > 7) mt -= 7; var B = man.transform; var skin = ChGeo.At("truck", 0, .69f, 1.62f); for (int i = 0; i < 2; i++) { his[i].gameObject.SetActive(true); float near = 9; for (int j = 0; j < 5; j++) if (j % 2 == i) { near = Mathf.Min(near, Mathf.Abs(mt - B5[j] - 1)); if (was < B5[j] + 1 && mt >= B5[j] + 1 && !Chueok.boy.walk.busy) Sfx.Play(Chueok.boy.ear, Dung, .5f / (1 + .22f * Vector3.Distance(Chueok.boy.transform.position, skin))); } float back = Mathf.Clamp01(near / .35f), sd = i == 0 ? 1 : -1; var tip = skin + B.right * sd * .10f - B.forward * (.02f + .20f * back) + Vector3.up * (.02f + .18f * back); var h = B.position + (B.right * sd * .21f + Vector3.up * (.80f + .08f * back) + B.forward * .10f) * B.localScale.x; var d = (tip - h).normalized; his[i].SetPositionAndRotation(h - d * .03f, Quaternion.FromToRotation(Vector3.up, d)); if (i == 0) { ma.reach = h; ma.reachW = 1; } else { ma.reach2 = h; ma.reachW2 = 1; } }
    }
    IEnumerator Up_(Vector3 a, Vector3 b_, float h, float s) { b.speed = 0; me.Go(Dip, 8, .3f); yield return W(.10f); me.Off(); yield return Over(s, u => { T.position = Vector3.Lerp(a, b_, Ease(u)) + Vector3.up * h * Mathf.Sin(u * Mathf.PI); me.hop = .02f * Mathf.Sin(u * Mathf.PI); b.fold[0] = b.fold[1] = .16f * Mathf.Sin(u * Mathf.PI); }); me.hop = 0; b.fold[0] = b.fold[1] = 0; Snd("tok", .5f, .7f); me.Kick(1, -.8f); }
    protected override IEnumerator Do()
    {
        if (man) Tell(man, turn++ == 0 ? new[] { "쳐 볼래? 올라와." } : new[] { "또 왔냐. 올라와.", "팔 안 아프냐? 올라와." }); yield return W(.7f); var g0 = T.position; var p1 = box.position + Vector3.up * .425f; var p2 = ChGeo.At("truck", 0, 1.75f, .915f); var cc = t.GetComponent<CharacterController>(); cc.enabled = false; yield return Up_(g0, p1, .16f, .34f); yield return Up_(p1, p2, .46f, .46f); var face = transform.position - T.position; face.y = 0; var fq = Quaternion.LookRotation(face); yield return Over(.2f, u => T.rotation = Quaternion.Slerp(T.rotation, fq, u));
        st = Chu("chae"); me.Go(Buk_, 3); var skin = transform.position; var n = -T.forward; Shot(skin + Vector3.up * .05f - T.forward * .25f, 1, -1.05f, .42f, 52); float dirY = Mathf.Sign(Vector3.Dot(t.cam.shot.position - skin, T.right)); var gw = Gwanjung.one; void Hold() { kt += dt; swing = kt < .05f ? Mathf.Max(swing, kt / .05f) : Mathf.Clamp01(1 - (kt - .05f) * 5.5f); float e = swing * swing * (3 - 2 * swing); var hit = skin + (rim ? T.right * .30f + Vector3.up * .24f : T.right * .04f + Vector3.up * .02f); var hs = hit + n * .24f + (rim ? T.right * .04f + Vector3.up * .17f : T.right * .15f + Vector3.up * .13f); var h = Vector3.Lerp(At_(.30f, .92f, .03f), hs, e); var d = Vector3.Slerp((Vector3.up * .92f - T.forward * .30f + T.right * .22f).normalized, (hit - hs).normalized, e); st.SetPositionAndRotation(h - d * .03f, Quaternion.FromToRotation(Vector3.up, d)); me.reach = h; me.reachW = 1; t.Look(hit); }
        int Hits() { bool a = Robot ? bot : Pad.Click, c = !Robot && Pad.Ms != null && Pad.Ms.rightButton.wasPressedThisFrame; if (!a && !c) return 0; rim = c; kt = 0; Snd(c ? Ttak : Dung, c ? .6f : .85f, R(.97f, 1.03f)); me.Kick(1, -.35f); me.Kick(12, 14); return c ? 2 : 1; }
        Momjit.Crisp(me, .9f); t.talk.low = true; t.talk.Hint("왼쪽 단추", "둥", "오른쪽 단추", "딱", "E", "내려가기"); float x = 0, rate = 2.05f; int round = 0, right = 0, all = 0; if (man) Tell(man, "사람들 외치면 다섯 번. 둥둥둥, 둥둥."); for (float k = 0; k < 1.4f; k += dt) { bot = false; Hits(); Hold(); yield return null; } bool quit = false;
        while (!quit)
        {
            // 외침
            round++; Snd(Uwa, .8f, 1.0f); if (gw) { gw.led = true; for (int g = 0; g < 2; g++) gw.Up(g, .7f, 1.5f); } global::Voice.Say(t.ear, round % 2 == 1 ? "대~한민국!" : "이겨라!", .8f, .30f); if (man) man.speed = 0; for (float k = 0; k < 1.55f; k += dt) { bot = false; Hits(); Hold(); if (Quit()) { quit = true; break; } yield return null; } if (quit) break; float beat = -.6f; int now = 0, got = 0; var ok = new bool[5]; bool wild = false; while (beat < 3.1f)
            {
                yield return null; beat += dt * rate; bot = false; for (int i = 0; i < 5; i++) if (!ok[i] && beat >= B5[i] - .02f && beat < B5[i] + .1f) bot = true; if (Hits() > 0) { int b0 = -1; float bd = 9; for (int i = 0; i < 5; i++) { float d = Mathf.Abs(beat - B5[i]) / rate; if (!ok[i] && d < bd) { bd = d; b0 = i; } } if (b0 >= 0 && bd < .13f) { ok[b0] = true; got++; } else wild = true; } while (now < 5 && beat >= B5[now]) { if (gw) for (int g = 0; g < 2; g++) gw.clap[g] = 1; Snd("slap", .18f, .8f + .05f * now); now++; } if (gw) gw.beat = beat; Hold(); if (Quit()) { quit = true; break; }
            }
            all++; if (gw) for (int g = 0; g < 2; g++) { gw.clap[g] = 0; gw.Up(g, .35f + .13f * got, 1.4f); } if (got == 5 && !wild) { right++; rate = Mathf.Min(3.2f, rate + .18f); Snd("ting", .5f, 1 + .05f * right); if (right == 1) Say("맞았다!"); else if (right == 4 && man) Tell(man, "야, 너 나 대신 쳐라."); else if (right == 7) Say("팔 떨어지겠다!"); } else if (man && got < 3) Tell(man, "짝짝짝, 짝짝. 그거에 맞춰.", "너무 빨라. 천천히."); else if (got < 5) Say("하나 빼먹었다.", "아, 엇나갔어."); for (float k = 0; k < .5f; k += dt) { bot = false; Hits(); Hold(); if (Quit()) { quit = true; break; } yield return null; } if (Robot && round >= 3) break;
        }
        bool Quit() => Pad.Use || Pad.Back; if (gw) { gw.led = false; gw.Calm(); } Destroy(st.gameObject); Momjit.Crisp(me, 0); me.reachW = 0; me.Off(); t.Unlook(); Unshot(); t.talk.Hint(); T.rotation = Quaternion.LookRotation(-face); yield return Up_(p2, p1, .40f, .40f); yield return Up_(p1, g0, .10f, .34f); cc.enabled = true; if (Record("큰북", right) && right > 2) Say($"{right}번이나 딱 맞췄다."); else if (right == 0 && all > 0) Say("북이 내 말을 안 들어.");
    }
    bool bot; int turn; Vector3 At_(float x, float y, float z) => T.position + T.rotation * new Vector3(x, y, z);
}

// ── 막힌 차 ── 손 흔들면 경적으로 받아 줌. 손뼉까지 맞추면 뒤에 선 차들도 같이 울림
public class Bbang : Ch
{
    static AudioClip Horn(int k) => Sfx.New("경적" + k, .6f, (x, r) => { float f = 392 - 34 * k, e = Mathf.Clamp01(x * 60) * Mathf.Clamp01((.6f - x) * 9); float a = 0; for (int h = 1; h < 8; h++) a += (Mathf.Sin(6.2832f * f * h * x) + Mathf.Sin(6.2832f * f * 1.26f * h * x)) / (h + 1.5f); return a * .16f * e; }); static readonly float[] B5 = { 0, .5f, 1, 2, 2.5f }; static int turn; int id => transform.position.x > 3 ? 0 : transform.position.x > -4 ? 1 : 2; Light[] lamp;
    static readonly Acting.Pose Wave_ = new Acting.Pose().Hip(0, .01f, .02f, 2).Back(-2, 0, 0, -2, 0, 0).Head(-6).Hand(.20f, 1.22f, .05f, -.20f, 1.22f, .05f).Elbow(1.9f, 1.9f, 0, 0).Tip(8, 8, 10, -10), Son = new Acting.Pose().Hip(0, 0, 0, 2).Back(2, 0, 0, 2, 0, 0).Head(-4).Hand(.085f, .86f, .27f, -.085f, .86f, .27f).Elbow(1.0f, 1.0f, .4f, .4f);
    IEnumerator Bang(float vol, float rate) { if (lamp == null) { lamp = new Light[2]; for (int i = 0; i < 2; i++) { var l = new GameObject("앞등").AddComponent<Light>(); l.transform.SetParent(transform); l.transform.position = transform.position + new Vector3(i == 0 ? -.55f : .55f, -.3f, .1f); l.type = LightType.Point; l.range = 5; l.color = new Color(1, .93f, .75f); l.shadows = LightShadows.None; l.enabled = false; lamp[i] = l; } } for (int i = 0; i < 5; i++) { Snd(Horn(id), vol, i % 3 == 2 ? 1 : 1.01f); foreach (var l in lamp) { l.enabled = true; l.intensity = 14; } yield return W(.24f); foreach (var l in lamp) l.enabled = false; yield return W((i == 4 ? 1 : B5[i + 1] - B5[i]) / rate - .24f); } }
    protected override IEnumerator Do()
    {
        me.Go(Wave_, 4); StartCoroutine(Shake_(1.2f)); Say(turn++ % 3 == 0 ? new[] { "아저씨, 빵빵 해 주세요!" } : new[] { "한 번만 더요!", "빵빵이요, 빵빵!" }); yield return W(1.1f); me.Off(); yield return Bang(.42f, 2.1f); if (R(0, 1) < .5f) Say("와, 진짜 해 준다!"); t.talk.Hint("왼쪽 단추", "짝짝짝 짝짝", "E", "그만"); yield return W(.6f); me.Go(Son, 4); float beat = -1.2f; int got = 0; var ok = new bool[5]; float clap = 0; StartCoroutine(Bang2());
        while (beat < 3.2f) { yield return null; beat += dt * 2.1f; clap = Mathf.MoveTowards(clap, 0, dt * 6); bool hit = Pad.Click; if (Robot) for (int i = 0; i < 5; i++) if (!ok[i] && beat > B5[i] && beat < B5[i] + .12f) hit = true; if (hit) { clap = 1; Snd("slap", .55f, R(.9f, 1)); for (int i = 0; i < 5; i++) if (!ok[i] && Mathf.Abs(beat - B5[i]) / 2.1f < .15f) { ok[i] = true; got++; break; } } float d = .085f - .072f * clap; me.reach = T.position + T.rotation * new Vector3(d, .86f, .27f); me.reach2 = T.position + T.rotation * new Vector3(-d, .86f, .27f); me.reachW = me.reachW2 = 1; if (beat > .1f && (Pad.Use || Pad.Back)) break; }
        me.reachW = me.reachW2 = 0; me.Off(); t.talk.Hint(); if (got >= 5) { Say("다 같이 빵빵!"); foreach (var q in FindObjectsByType<Bbang>(FindObjectsSortMode.None)) if (q != this) { q.t = t; q.StartCoroutine(q.Bang(.26f, 2.1f)); yield return W(.09f); } yield return Bang(.36f, 2.1f); if (Gwanjung.one) for (int g = 0; g < 2; g++) Gwanjung.one.Up(g, .6f, 1.6f); } else if (got > 1) Say("박자가 안 맞았다."); yield return W(.3f);
    }
    IEnumerator Bang2() { yield return W(1.2f / 2.1f); yield return Bang(.34f, 2.1f); }
    IEnumerator Shake_(float s) { for (float x = 0; x < s; x += dt) { me.shake = .3f; me.Kick(12, Mathf.Sin(x * 22) * 8); yield return null; } me.shake = 0; }
}

// ── 쓰레기 줍기 ── 봉지에 담음. 다 주우면 옆에 있던 형이 음료수 값 줌
public class Sseu : Ch
{
    public static int n; Transform g; const int All = 8; public void Lay_(string k, int i) { g = Chu(k); g.position = transform.position; g.rotation = Quaternion.Euler(k == "mul" ? 90 : 0, i * 77, 0); if (k == "mul") g.position += Vector3.up * .035f; }
    protected override IEnumerator Do()
    {
        var bag = Chu("bong"); bag.localScale = Vector3.one * .62f; void Bag_() { me.reach2 = T.position + T.rotation * new Vector3(-.19f, .52f, .10f); me.reachW2 = 1; bag.position = me.reach2 - Vector3.up * .27f; bag.rotation = T.rotation; } Bag_(); me.Go(Acting.Squat, 4, .5f); var a = T.position + T.rotation * new Vector3(.16f, .60f, .10f); var p = g.position + Vector3.up * .03f; yield return Over(.34f, u => { Bag_(); me.reach = Vector3.Lerp(a, p, Ease(u)); me.reachW = Ease(Mathf.Min(1, u * 2)); }); Snd(g.name == "kaen" ? "ttok" : "rustle", .5f, 1.3f); me.Off(); me.reachW = me.reachW2 = 1; var q0 = g.position - p; yield return Over(.42f, u => { Bag_(); var to = bag.position + Vector3.up * .36f; me.reach = Vector3.Lerp(p, to, Ease(u)) + Vector3.up * .16f * Mathf.Sin(u * Mathf.PI); g.position = me.reach + q0; }); yield return Over(.14f, u => { Bag_(); g.position = me.reach + q0 - Vector3.up * .18f * u; g.localScale = Vector3.one * (1 - u); }); Snd("rustle", .6f, .8f); g.gameObject.SetActive(false); off = true; n++; if (n < All) Say(n == 1 ? new[] { "봉지에 담자." } : n == 4 ? new[] { "네 개째.", "누가 다 버렸어." } : new[] { $"{n}개." }); yield return Over(.25f, u => { Bag_(); me.reachW = me.reachW2 = 1 - u; bag.localScale = Vector3.one * .62f * (1 - u); }); Destroy(bag.gameObject);
        if (n < All) yield break; var h = GameObject.Find("모르는 형"); yield return W(.4f); var f = h ? h.GetComponent<FolkAnim>() : null; if (f) { Tell(f, "너 이거 혼자 다 주웠냐? 음료수 사 먹어."); yield return W(1.6f); } Purse.Money(500); Snd("coin", .6f); Say("우와, 오백 원!"); yield return W(.8f);
    }
}

// ── 문방구 축구 물건 ── 상자 위에 새 공이랑 코 마스크. 공은 골을 열 번 넣은 애한테만 팜
public class Chukgu : Gage
{
    const float Top = .46f; Transform ball; readonly Transform[] mask = new Transform[3]; bool gong; static readonly string[] Word = { "코 마스크 사기", "새 축구공 보기" };
    void Start()
    {
        Keeper(); var c = new Color32(196, 158, 108, 255); var id = Quaternion.identity; Box(new Vector3(0, Top / 2, 0), new Vector3(.66f, Top, .38f), c, transform, id); Box(new Vector3(0, Top + .006f, 0), new Vector3(.70f, .012f, .42f), new Color32(232, 224, 204, 255), transform, id); Box(new Vector3(-.17f, Top + .22f, -.13f), new Vector3(.32f, .42f, .010f), new Color32(58, 110, 74, 255), transform, Quaternion.Euler(-9, 0, 0)); for (int i = 0; i < 3; i++) { var g = new GameObject("마스크").transform; g.SetParent(transform, false); g.localPosition = new Vector3(-.17f + (i - 1) * .098f, Top + .25f - (i == 1 ? .07f : 0), -.075f); g.localRotation = Quaternion.Euler(-9, 0, (i - 1) * 7); g.localScale = Vector3.one * .62f; g.gameObject.AddComponent<MeshFilter>().sharedMesh = Meok.Still_(32); g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = Meok.Cloth(32, i); mask[i] = g; }
        ball = Chu("gong", transform); ball.localPosition = new Vector3(.17f, Top + .012f + .125f, -.01f); ball.localRotation = Quaternion.Euler(20, 40, 0); for (int i = 0; i < 12; i++) { float a = i / 12f * 6.2832f; Box(new Vector3(.17f + Mathf.Cos(a) * .062f, Top + .024f, -.01f + Mathf.Sin(a) * .062f), new Vector3(.034f, .024f, .012f), new Color32(214, 60, 48, 255), transform, Quaternion.Euler(0, 90 - a * Mathf.Rad2Deg, 0)); }
        Pyo("코 마스크\n세 장 500원", new Vector3(-.17f, Top - .10f, .197f), .26f, .32f); Pyo("새 축구공\n5000원", new Vector3(.17f, Top - .10f, .197f), .26f, .36f); Wall(transform.position + Vector3.up * .25f, new Vector3(.70f, .5f, .42f), transform.eulerAngles.y);
    }
    void Pyo(string s, Vector3 p, float w, float size) { Box(p, new Vector3(w, .13f, .003f), new Color32(250, 246, 232, 255), transform, Quaternion.Euler(0, 0, p.x < 0 ? 1.5f : -1)); var x = new GameObject("글씨").AddComponent<TMPro.TextMeshPro>(); x.font = Chueok.boy.talk.font; x.text = s; x.fontSize = size; x.color = new Color(.75f, .10f, .08f); x.alignment = TMPro.TextAlignmentOptions.Center; x.textWrappingMode = TMPro.TextWrappingModes.NoWrap; x.rectTransform.sizeDelta = new Vector2(w, .13f); x.transform.SetParent(transform, false); x.transform.localPosition = p + new Vector3(0, 0, .003f); x.transform.localRotation = Quaternion.Euler(0, 180, p.x < 0 ? -1.5f : 1); }
    protected override IEnumerator Do()
    {
        Hud(true); Shot(transform.position + Vector3.up * (Top + .16f), 1.02f, -.62f, .50f, 46); gong = false; float x = 0; void H() => t.talk.Hint("A D", "고르기", "E", gong ? "공 달라기" : "마스크 사기", "S", "그만"); H(); Vector3 Hand_() => gong ? ball.position + Vector3.up * .115f + transform.forward * .03f : mask[1].position + transform.forward * .03f - Vector3.up * .02f; bool sold = false; while (true)
        {
            yield return null; x += dt; bool a = Pad.Kb != null && (Pad.Kb.aKey.wasPressedThisFrame || Pad.Kb.dKey.wasPressedThisFrame || Pad.Kb.leftArrowKey.wasPressedThisFrame || Pad.Kb.rightArrowKey.wasPressedThisFrame) || Robot && !gong && sold && x > 1; if (a) { gong = !gong; Snd("tok", .3f, 1.2f); H(); x = Mathf.Min(x, .2f); } Grip(0, Hand_()); if (gong) ball.Rotate(0, 40 * dt, 0, Space.World); if (x > .3f && (Pad.Back || Pad.Kb != null && Pad.Kb.sKey.wasPressedThisFrame)) break; if (!(x > .3f && (Pad.Use || Robot && x > 1.2f))) continue; x = 0; if (!gong)
            {
                if (Purse.Have(32) > 0) { Boss("저번에 사 갔잖아.", "세 장이나 있는데 또?"); sold = true; yield return W(1); continue; } if (Purse.Won < 500) { Say("오백 원이 없네."); sold = true; yield return W(1); continue; } Say("이거 주세요."); yield return W(.6f); yield return Coins(500, transform.position + transform.rotation * new Vector3(-.17f, Top + .02f, .15f)); Purse.Give(32, 1); Boss("요새 그거 쓰고 안 다니는 애가 없다.", "수업 시간엔 쓰지 마라."); sold = true; yield return W(1.2f); t.talk.Hint("G", "꺼내 쓰기"); yield return W(1.0f); H(); continue;
            }
            if (Purse.Have(33) > 0) { Boss("벌써 바람 빠졌냐?", "하나 샀으면 됐지."); if (Robot) break; yield return W(1); continue; } int left = 10 - Purse.Goals; if (left > 0 && !(Robot && Purse.memo)) { Boss(Purse.Goals == 0 ? "그거 비싼 거야. 골이나 넣어 보고 와." : left > 5 ? $"골 몇 번 넣었냐? {Purse.Goals}번? 열 번 채우고 와." : $"오, {Purse.Goals}번? {left}번만 더 넣고 와라."); yield return W(1.8f); if (Purse.Goals == 0) Say("놀이터에서 골 넣고 오자."); if (Robot) break; continue; } if (Purse.Won < 5000) { Boss("열 골 넣었다고? 그럼 오천 원 갖고 와.", "돈 모아 와라. 빼놓을게."); if (Robot && !Purse.memo) break; if (Robot) { Purse.Money(5000); } yield return W(1.4f); continue; }
            Say("저 열 골 넣었어요!"); yield return W(1.0f); Boss("진짜냐? 그래, 너 가져가라."); yield return Coins(5000, transform.position + transform.rotation * new Vector3(.10f, Top + .02f, .16f)); Purse.Give(33, 1); Loose_(0); var p0 = ball.position; me.Go(Acting.Cheer, 3); yield return Over(.4f, u => { ball.position = Vector3.Lerp(p0, T.position + T.rotation * new Vector3(0, .90f, .30f), Ease(u)); }); Snd("win", .5f); Say("우와아, 내 공이다!"); me.Face(2); yield return W(1.6f); me.Face(0); me.Off(); ball.position = p0; t.talk.Hint("G", "꺼내 차기"); yield return W(1.2f); break;
        }
        Hud(false); for (float k = 0; k < .2f; k += dt) { Loose_(0); yield return null; } Unshot();
    }
}
