using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 산 물건을 뜯고 먹고 갖고 노는 동작. 평소 시점 그대로고, 주인공이 두 손에 들고 함. 꺼낼 때만 카메라 쪽으로 돌아서고 그 뒤로는 걸어 다니면서 해도 됨
// 물건은 몸 기준 자리(오른쪽 x, 위 y, 앞 z)에 두고 손이 거기를 따라감. 그림 있는 물건은 긴 쪽이 z, 그림이 y
[DefaultExecutionOrder(-10)]
public partial class Meok : MonoBehaviour
{
    public interface Hand_ { }      // 손에 든 채로 해도 되는 것
    public static Meok one; public static bool robot; public string step = "", last = ""; Toucher t; FolkAnim b; Acting me, him; AudioSource loop; int kind = -1; bool used; float facing; readonly List<GameObject> made = new List<GameObject>(); const float S = 1.5f; Stuff St => Stuff.One; float dt => Time.deltaTime;
    readonly Vector3[] hand = new Vector3[2], now = new Vector3[2]; readonly float[] want = new float[2], w = new float[2]; readonly float[] ext = { .045f, .045f }, wide = { .8f, .8f };
    public bool Busy => kind >= 0;
    public static Meok On(Toucher t, Acting me, Acting him) { one = t.gameObject.AddComponent<Meok>(); one.t = t; one.b = t.body; one.me = me; one.him = him; one.Band(); return one; }

    static bool Eats(int k) => k < 7 || k > 13 && k < 20; public static bool Sit_(int k) => k >= 0 && k < 5 || k > 13 && k < 20; public bool Sits => Sit_(kind);      // 다 먹으면 없어지는 것, 앉아서도 먹는 것
    public void Begin(int k) { if (Busy) Stop(); kind = k; pose = false; used = false; me.Off(); now[0] = hand[0] = new Vector3(.17f, .62f, .06f); now[1] = hand[1] = new Vector3(-.17f, .62f, .06f); StartCoroutine(Go(k)); }
    public void Stop() { StopAllCoroutines(); if (Busy && used && Eats(kind)) Purse.Give(kind, -1); End(); }
    void End() { Uneye(); gaze = null; foreach (var g in made) if (g) Destroy(g); made.Clear(); kind = -1; step = ""; want[0] = want[1] = 0; b.lean = 0; t.cam.near = 0; t.cam.snug = 3.1f; t.Unlook(); if (t.cam.still && b.sit > .5f) { if (Bench.on && Purse.All > 0) t.talk.Hint("E", "일어나기", "G", "꺼내 먹기"); else t.talk.Hint("E", "일어나기"); } else t.talk.Hint(); if (Bench.on) t.cam.near = 1; pose = false; me.Off(); b.hop = 0; if (loop) loop.Stop(); }
    IEnumerator Go(int k)
    {
        t.walk.busy = true; b.speed = 0; facing = t.cam.still ? t.transform.eulerAngles.y : t.cam.yaw + 180 - 32; t.cam.near = 1; t.cam.snug = 2.35f; yield return For(.25f, u => Turn());
        yield return k switch { 0 => Daerong(), 1 => Jjon(), 2 => Ppalno(), 3 => Ppi(), 4 => Choco(), 5 => Pung(), 6 => Ppung(), 7 => Kkeom(), 8 => Tang(), 9 => Banji(), 10 => Gae(), 11 => Kong(), 12 => Bub(), 13 => Robo(), 20 => Nakha(), 21 => Yong(), 22 => Al(), _ => Gwaja(k - 14) };
        if (used && Eats(k)) Purse.Give(k, -1); if (!t.cam.still) { t.GetComponent<CharacterController>().enabled = true; t.walk.busy = false; } End();
    }
    void Turn() => t.transform.rotation = Quaternion.RotateTowards(t.transform.rotation, Quaternion.Euler(0, facing, 0), 540 * dt);
    void Free() { if (!t.cam.still) t.walk.busy = false; }

    void LateUpdate()
    {
        if (Busy && gaze != null) t.Look(gaze.Value); else if (Busy && step != "개구리" && step != "반지") { bool down = step == "뜯기" || step == "까기" || step == "뚜껑" || step == "짜기" || step == "뭉치기" || step == "누르기"; t.Look(t.transform.TransformPoint(step == "내밀기" || step == "딱" ? new Vector3(0, 1.05f, .8f) : down ? new Vector3(0, .86f, .75f) : new Vector3(0, 1.02f, 1.5f))); }
        for (int i = 0; i < 2; i++) { w[i] = Mathf.MoveTowards(w[i], want[i], Time.deltaTime * 5); if (!Busy && w[i] <= 0) continue; now[i] = Vector3.Lerp(now[i], hand[i], 1 - Mathf.Exp(-24 * Time.deltaTime)); var g = b.grip[i]; g.w = Mathf.SmoothStep(0, 1, w[i]); g.ext = ext[i]; g.spread = wide[i]; g.at = t.transform.TransformPoint(now[i]); if (pose) { var sh = new Vector3(i == 0 ? .112f : -.112f, .872f, 0); var q = t.transform.TransformPoint(now[i] - (now[i] - sh).normalized * .04f) + Vector3.up * me.hop; if (i == 0) { me.reach = q; me.reachW = g.w; } else { me.reach2 = q; me.reachW2 = g.w; } } }
    }
    Vector3? gaze; bool pose;      // 온몸 자세(Acting)를 쓰는 동안. 손에 든 것은 그대로 들고 있게

    // ── 도구 ──
    static float E(float u) => Mathf.SmoothStep(0, 1, u); IEnumerator For(float sec, System.Action<float> f) { for (float x = 0; x < sec; x += Time.deltaTime) { f(x / sec); yield return null; } f(1); }
    void R(Vector3 p) { hand[0] = p; want[0] = 1; } void L(Vector3 p) { hand[1] = p; want[1] = 1; } Vector3 Mouth => t.transform.InverseTransformPoint(b.Mouth); void Snd(string n, float v = 1, float p = 1) => Sfx.Play(t.ear, n, v, p);
    void Loop(string n, float v, float p = 1) { if (!loop) { loop = gameObject.AddComponent<AudioSource>(); loop.loop = true; loop.playOnAwake = false; } var c = Sfx.Clip(n); if (loop.clip != c) { loop.clip = c; loop.Play(); } if (!loop.isPlaying && v > 0) loop.Play(); loop.volume = Mathf.MoveTowards(loop.volume, v, dt * 8); loop.pitch = p; if (v <= 0 && loop.volume <= 0) loop.Stop(); }
    Transform Prop(Mesh g, Material m, Transform up = null) { var q = new GameObject(g ? g.name : "것"); q.transform.SetParent(up ? up : t.transform, false); if (g) { q.AddComponent<MeshFilter>().sharedMesh = g; q.AddComponent<MeshRenderer>().sharedMaterial = m; } if (!up) q.transform.localScale = Vector3.one * S; made.Add(q); return q.transform; } Transform Prop(string n) => Prop(St.Goods(n), St.goodsMat);
    static void Set(Transform p, Vector3 at, Quaternion r) { p.localPosition = at; p.localRotation = r; } void Drop(Transform p) { if (p) Destroy(p.gameObject); }
    static readonly Quaternion Show = Quaternion.LookRotation(Vector3.up, Vector3.forward); static Quaternion Q(float roll, float lean = 12, float yaw = 0) => Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(lean, 0, roll) * Show; static readonly Vector3 Hip = new Vector3(.15f, .60f, .10f), C = new Vector3(0, .83f, .27f);
    Vector3 In(Transform p, float x, float y, float z) => p.localPosition + p.localRotation * (new Vector3(x, y, z) * S);
    IEnumerator Out(Transform p, Vector3 to, Quaternion r, Vector3 grab, float sec = .4f) { Snd("rustle", .3f, 1.2f); yield return For(sec, u => { float e = E(u); Set(p, Vector3.Lerp(Hip, to, e) + Vector3.forward * .05f * Mathf.Sin(u * 3.1f), Quaternion.Slerp(Q(0, 60), r, e)); p.localScale = Vector3.one * S * Mathf.Clamp01(u * 4); R(In(p, grab.x, grab.y, grab.z)); Turn(); }); }
    IEnumerator Away(Transform p, float sec = .3f) { var a = p.localPosition; var q = p.localRotation; yield return For(sec, u => { float e = E(u); Set(p, Vector3.Lerp(a, Hip, e), q); p.localScale = Vector3.one * S * (1 - Mathf.Clamp01(u * 4 - 3)); }); Drop(p); }
    // 껍질이나 빈 봉지는 구겨서 바지 주머니에. i는 넣는 손
    IEnumerator Stash(Transform p, int i) { if (!p) yield break; p.SetParent(t.transform, true); var a = p.localPosition; var q = p.localRotation; var k = p.localScale; float x = i == 0 ? 1 : -1; var hip = new Vector3(x * .155f, .575f, .06f); Snd("rustle", .35f, 1.5f); yield return For(.42f, u => { float c = E(Mathf.Clamp01(u * 2.4f)), e = E(Mathf.Clamp01(u * 1.5f - .35f)); p.localPosition = Vector3.Lerp(a, hip, e) + Vector3.right * x * .05f * Mathf.Sin(e * 3.1f); p.localRotation = q * Quaternion.Euler(0, 0, 60 * c); p.localScale = Vector3.Scale(k, new Vector3(1 - .55f * c, 1 + .8f * c, 1 - .6f * c)) * (1 - Mathf.Clamp01(u * 5 - 4)); if (i == 0) R(p.localPosition); else L(p.localPosition); }); Drop(p); want[i] = 0; }
    void Say(params string[] s) => t.Me(s); void Smile(float sec = 1.2f) => t.StartCoroutine(Face_(2, sec)); IEnumerator Face_(int m, float sec) { me.Face(m); yield return new WaitForSeconds(sec); me.Face(0); }
    bool Near(float far) => him && him.isActiveAndEnabled && (him.transform.position - t.transform.position).magnitude < far; void His(params string[] s) => t.talk.Tell(him.Head, s[Random.Range(0, s.Length)], false, true);

    // 봉지 윗부분 쭉 뜯기. 오른손이 봉지를 잡고 왼손이 뜯음
    System.Action back_; Transform bag; IEnumerator Rip(int k, float wd, float cut)
    {
        step = "뜯기"; var g = St.Goods("p" + k); bag = Prop(Stuff.Cut(g, v => v.z < cut), St.goodsMat); var hinge = Prop(null, null, bag); hinge.localPosition = new Vector3(-wd / 2, 0, cut); var strip = Prop(Stuff.Cut(g, v => v.z >= cut), St.goodsMat, hinge); strip.localPosition = new Vector3(wd / 2, 0, -cut); var grab = new Vector3(-wd * .36f, .004f, -.02f); yield return Out(bag, C, Q(0), grab);
        yield return For(.22f, u => { Turn(); R(In(bag, grab.x, grab.y, grab.z)); L(In(bag, wd * .5f, .006f, cut + .004f)); }); used = true; Snd("rip", .7f, 1.2f); yield return For(.42f, u => { float e = E(u); hinge.localRotation = Quaternion.Euler(0, -120 * e, 0) * Quaternion.Euler(0, 0, 26 * Mathf.Sin(e * 3)); Set(bag, C, Q(6 * e)); R(In(bag, grab.x, grab.y, grab.z)); L(t.transform.InverseTransformPoint(strip.TransformPoint(new Vector3(wd * .5f, .006f, cut + .004f)))); }); Snd("rustle", .6f); yield return Stash(strip, 1);
    }
    // 비틀어 싼 사탕. 양쪽 귀를 잡아당기면 풀림
    IEnumerator Untwist(int k, float half) { step = "까기"; var p = Prop("p" + k); yield return Out(p, C, Q(0), new Vector3(-half, .004f, 0)); yield return For(.2f, u => { R(In(p, -half, .004f, 0)); L(In(p, half, .004f, 0)); Turn(); }); used = true; Snd("rustle", .6f, 1.4f); yield return For(.34f, u => { p.localScale = new Vector3(S * (1 + .2f * u), S * (1 - .2f * u), S); Set(p, C, Q(Mathf.Sin(u * 40) * 3)); R(In(p, -half, .004f, 0) + Vector3.right * .015f * u); L(In(p, half, .004f, 0) - Vector3.right * .015f * u); }); Snd("fold", .5f, 1.3f); R(C); yield return Stash(p, 1); }
    // 오른손에 든 것을 입에 대고 한 입
    IEnumerator Bite(Transform p, Vector3 low, Vector3 high, System.Func<Vector3> grab, System.Action bite, float pitch = 1) { var r = p.localRotation; yield return For(.26f, u => { Set(p, Vector3.Lerp(low, Mouth + high, E(u)), r); R(grab()); }); bite(); Snd("bite", .7f, pitch * Random.Range(.95f, 1.1f)); yield return For(.09f, u => { Set(p, Mouth + high, r); R(grab()); }); yield return For(.24f, u => { Set(p, Vector3.Lerp(Mouth + high, low, E(u)), r); R(grab()); }); }

    // ── 달대롱 ── 끝을 물고 대롱을 쭉 잡아당기면 속이 이에 훑여 나옴
    IEnumerator Daerong()
    {
        yield return Rip(0, .062f, .048f); var a = Prop("straw"); a.localScale = Vector3.zero; for (int i = 0; i < 3; i++)
        {
            step = "대롱"; var up = Quaternion.LookRotation(new Vector3(0, .35f, 1)); a.localScale = Vector3.one * S; yield return For(.3f, u => { float e = E(u); Set(a, Vector3.Lerp(C + new Vector3(0, .02f, .02f), Mouth + new Vector3(0, -.004f, -.010f), e), Quaternion.Slerp(Show, up, e)); R(In(a, 0, 0, .070f)); if (bag) { Set(bag, Vector3.Lerp(bag.localPosition, new Vector3(-.10f, .76f, .22f), e), Q(-8)); L(In(bag, .02f, .004f, -.03f)); } });
            if (i == 0) Free(); var flat = Prop("empty"); Snd("jjuk", .5f, 1.5f); yield return For(.75f, u => { float e = u * u * (3 - 2 * u), len = .110f; var dir = up * Vector3.forward; var m = Mouth + new Vector3(0, -.004f, -.004f); Set(a, m, up); a.localScale = new Vector3(S, S, S * Mathf.Max(.02f, 1)); Set(a, m - dir * 0 + dir * len * S * e, up); a.localScale = new Vector3(S, S, S * (1 - e)); a.localPosition = m + dir * len * S * e; Set(flat, m, up); flat.localScale = new Vector3(S * 1.3f, S * .5f, S * Mathf.Max(.01f, e)); R(a.localPosition + dir * (len * S * (1 - e) - .004f)); }); Snd("jjeok", .6f, 1.4f); a.localScale = Vector3.zero;
            { var f0 = flat.localPosition; yield return For(.3f, u => { float e = E(u); Set(flat, Vector3.Lerp(f0, In(bag, 0, .004f, -.03f), e), Quaternion.Slerp(up, bag.localRotation, e)); R(In(flat, 0, 0, .09f)); }); Drop(flat); Snd("rustle", .25f, 1.5f); } if (i == 0) Say("아 맛있다."); yield return For(.7f, u => R(C + new Vector3(.08f, 0, 0))); 
        }
        Smile(); Say("벌써 다 먹었네."); yield return Stash(bag, 1); last = "달대롱 다 먹음"; yield return new WaitForSeconds(.5f);
    }

    // ── 쫀쫀이 ── 한 줄씩 결대로 찢어서 늘어뜨려 먹음
    IEnumerator Jjon()
    {
        yield return Rip(1, .075f, .056f); step = "찢기"; var sheet = Prop(null, null); var row = new List<Transform>(); const float W = .0068f; for (int i = 0; i < 6; i++) { var s = Prop(St.Goods("strip"), St.goodsMat, sheet); s.localPosition = new Vector3((i - 2.5f) * W, 0, -.06f); row.Add(s); } Set(sheet, C, Q(0)); L(In(sheet, .018f, .003f, -.03f)); yield return Stash(bag, 0); Free(); for (int i = 5; i >= 0; i--)
        {
            var s = row[i]; row.RemoveAt(i); Vector3 At() => t.transform.InverseTransformPoint(s.TransformPoint(new Vector3(0, .002f, .112f))); Snd("rip", .35f, 1.8f); var p0 = s.localPosition; if (row.Count > 0) yield return For(.42f, u => { float e = E(u); Set(sheet, new Vector3(.03f, .82f, .26f), Q(4)); R(In(sheet, -.018f, .003f, -.03f)); s.localRotation = Quaternion.Euler(0, 55 * e, 0); s.localPosition = p0 + new Vector3(.014f * e, .004f * e, 0); L(At()); });
            s.SetParent(t.transform, true); var a = s.localPosition; var q = s.localRotation; float len = 1; Vector3 hang = new Vector3(-.012f, -.008f, .014f); var down = Quaternion.LookRotation(new Vector3(-.12f, -1, .10f), Vector3.forward); yield return For(.3f, u => { float e = E(u); Set(s, Vector3.Lerp(a, Mouth + hang, e), Quaternion.Slerp(q, down, e)); L(In(s, 0, .002f, .085f)); }); for (int k = 0; k < 4; k++) { float from = len; len = 1 - (k + 1) / 4f; Snd("bite", .5f, 1.2f); yield return For(.22f, u => { s.localScale = new Vector3(S, S, S * Mathf.Max(.02f, Mathf.Lerp(from, len, u))); Set(s, Mouth + hang, down * Quaternion.Euler(6 * Mathf.Sin(u * 6.3f), 0, 0)); if (len > .3f) L(s.localPosition + s.localRotation * new Vector3(0, .002f, .10f * s.localScale.z)); else want[1] = 0; R(In(sheet, -.018f, .003f, -.03f)); }); }
            Drop(s); if (row.Count == 0) want[0] = 0; yield return new WaitForSeconds(Random.Range(.25f, .6f));
        }
        last = "쫀쫀이 여섯 줄"; Smile(); Say("맛있다."); yield return new WaitForSeconds(.7f);
    }

    static readonly Color32[] Tint = { new Color32(70, 110, 220, 255), new Color32(232, 60, 78, 255), new Color32(74, 178, 80, 255), new Color32(236, 176, 40, 255) };
    // ── 빨노초파 ── 입에 넣고 굴리다가 혀를 내밀어 봄
    IEnumerator Ppalno()
    {
        yield return Untwist(2, .042f); Free(); for (int i = 0; i < 2; i++) { step = "사탕"; int c = Random.Range(0, 4); var k = Prop("c" + c); yield return For(.32f, u => { float e = E(u); Set(k, Vector3.Lerp(C, Mouth + new Vector3(0, 0, .004f), e), Q(0, 70)); R(k.localPosition + new Vector3(.012f, -.008f, .012f)); }); Snd("tagak", .5f, 1.6f); Drop(k); want[0] = 0; for (int j = 0; j < 3; j++) { yield return new WaitForSeconds(.45f); Snd("tagak", .16f, Random.Range(1.5f, 2)); } step = "메롱"; var col = robot ? Tint[c] : Tint[c]; var g = Prop(St.Ball, St.Plain(col, .75f)); Say(new[] { "나 혀 파랗지?", "나 혀 빨갛지?", "초록색 됐다.", "노란색은 티 안 나네." }[c]); me.Face(1); yield return For(1.3f, u => { float e = Mathf.Min(1, Mathf.Sin(u * 3.14f) * 2.2f); Set(g, Mouth + new Vector3(0, -.012f * e, .004f + .010f * e), Quaternion.Euler(38 * e, 0, 0)); g.localScale = new Vector3(.030f, .010f, .046f) * Mathf.Max(.01f, e); }); me.Face(0); Drop(g); yield return new WaitForSeconds(.3f); }
        last = "빨노초파 다 먹음";
    }

    // ── 삑삑이 ── 가운데 구멍 난 사탕. 누르고 있으면 불림
    IEnumerator Ppi()
    {
        yield return Untwist(3, .029f); Free(); step = "불기"; var c = Prop("ring_c"); float x = 0, blown = 0; bool told = false; t.talk.Hint("왼쪽 단추", "불기", "G", "먹어 버리기"); float up = 0; while (true)
        {
            x += dt; bool blow = robot ? x % 1.2f > .5f : Pad.Hit; up = Mathf.MoveTowards(up, blow || x < .6f ? 1 : .0f, dt * 5); Set(c, Vector3.Lerp(C + new Vector3(.07f, 0, 0), Mouth + new Vector3(0, .002f, .008f), E(up)), Quaternion.Euler(90, 0, 0)); R(c.localPosition + new Vector3(.026f, -.012f, .004f)); bool on = blow && up > .9f; Loop("ppi", on ? .34f : 0, 1 + .02f * Mathf.Sin(Time.time * 30)); if (on) blown += dt; if (on && blown > 1.5f && !told) { told = true; if (Near(5)) His("아 시끄러워.", "그만 좀 불어."); } if (x > .5f && (robot ? x > 4 : Pad.Bag)) break; yield return null;
        }
        t.talk.Hint(); Loop("ppi", 0); if (loop) loop.Stop(); yield return For(.2f, u => { Set(c, Vector3.Lerp(c.localPosition, Mouth, u), c.localRotation); R(c.localPosition + new Vector3(.02f, -.01f, .01f)); }); Drop(c); Snd("bite", .8f, 1.5f); want[0] = 0; last = $"삑삑이 {blown:0.0}초 붊"; yield return new WaitForSeconds(.3f); Snd("bite", .5f, 1.7f); yield return new WaitForSeconds(.3f);
    }

    // ── 두근초코 ── 비닐 뚜껑을 벗기고 쪼그만 숟가락으로 긁어 먹음
    IEnumerator Choco()
    {
        step = "뚜껑"; var lid = Prop("p4"); yield return Out(lid, C, Q(0, 40), new Vector3(-.030f, .004f, 0)); yield return For(.22f, u => { Turn(); L(In(lid, .034f, .006f, .020f)); R(In(lid, -.030f, .004f, 0)); }); used = true; Snd("zip", .5f, 1.3f); var cup = Prop("hcup"); var h = new[] { Prop("h0"), Prop("h1") }; foreach (var q in h) Drop(q); var qc = Q(0, 62); yield return For(.35f, u => { Set(cup, C, qc); lid.localPosition = C + new Vector3(-.05f, .05f, .04f) * u; lid.localRotation = Q(30 * u, 40 - 60 * u); R(In(cup, -.030f, .004f, 0)); L(lid.localPosition + new Vector3(-.02f, .02f, 0)); }); yield return Stash(lid, 1); Free(); var sp = Prop("spoon"); for (int i = 0; i < 6; i++)
        {
            step = "떠먹기"; int k = i; var a = Quaternion.LookRotation(new Vector3(.45f, .75f, .25f), Vector3.back); var d = Prop(i % 2 == 0 ? "h0" : "h1"); d.localScale = Vector3.zero; void Hands() { Set(cup, new Vector3(-.055f, .82f, .26f), Q(0, 66)); L(In(cup, .030f, .002f, -.006f)); R(In(sp, 0, .002f, .036f)); }
            yield return For(.28f, u => { Set(sp, Vector3.Lerp(C + new Vector3(.05f, .06f, 0), In(cup, k % 2 == 0 ? .010f : -.010f, .010f, 0), E(u)), a); Hands(); }); Snd("sabak", .35f, 1.7f); d.localScale = Vector3.one * S; yield return For(.3f, u => { Set(sp, Vector3.Lerp(In(cup, 0, .010f, 0), Mouth + new Vector3(0, -.003f, .010f), E(u)) + Vector3.forward * .03f * Mathf.Sin(u * 3.1f), a); Set(d, sp.localPosition + new Vector3(0, .006f, 0), Q(0, 70)); Hands(); }); Drop(d); Snd("jjeok", .35f, 1.7f); if (i == 0) Say("맛있다."); yield return For(.26f, u => { Set(sp, Vector3.Lerp(Mouth + new Vector3(0, -.003f, .010f), C + new Vector3(.05f, .06f, 0), E(u)), a); Hands(); }); yield return For(Random.Range(.2f, .5f), u => Hands());
        }
        yield return Stash(cup, 1); yield return Away(sp); last = "두근초코 여섯 숟갈"; Say("더 먹고 싶다."); yield return new WaitForSeconds(.6f);
    }

    // ── 후후풍선 ── 빨대 끝에 짜서 뭉친 다음 붊. 다 불면 손으로 쳐서 띄움
    IEnumerator Pung()
    {
        step = "짜기"; var box = Prop("p5"); yield return Out(box, C, Q(0), new Vector3(-.025f, .01f, -.01f)); used = true; Snd("fold", .5f, 1.3f); yield return Stash(box, 0); var hue = new[] { new Color(1, .30f, .42f), new Color(.98f, .78f, .10f), new Color(.15f, .62f, .92f), new Color(.20f, .78f, .40f) }[Random.Range(0, 4)]; var straw = Prop("ystraw"); var tube = Prop("tube"); var glob = Prop("glob"); glob.GetComponent<Renderer>().sharedMaterial = St.Plain((Color32)hue, .85f); var across = Quaternion.LookRotation(new Vector3(-.35f, .9f, .25f)); Vector3 Tip() => straw.localPosition + straw.localRotation * new Vector3(0, 0, .062f * S);
        yield return For(.95f, u => { Turn(); Set(straw, new Vector3(.045f, .77f, .27f), across); var tip = Tip(); Set(tube, tip + new Vector3(-.045f, .045f, 0), Quaternion.LookRotation(new Vector3(-.7f, .7f, 0), Vector3.forward)); tube.localScale = new Vector3(S * 1.1f, S * (1 - .3f * u), S); Set(glob, tip, across); glob.localScale = Vector3.one * S * (.3f + .7f * u); R(In(straw, .004f, 0, .010f)); L(In(tube, 0, .004f, .026f)); if (Random.value < dt * 7) Snd("jjuk", .25f, .9f); }); yield return Away(tube, .2f);
        step = "뭉치기"; yield return For(.7f, u => { Set(straw, new Vector3(.045f, .77f, .27f), across * Quaternion.Euler(0, 0, u * 900)); Set(glob, Tip(), across); L(Tip() + new Vector3(-.014f, .006f + .008f * Mathf.Sin(u * 30), .010f)); R(In(straw, .004f, 0, .010f)); if (Random.value < dt * 6) Snd("jjuk", .14f, 1.4f); });
        step = "불기"; var film = new Material(St.filmMat); var ball = Prop(St.Ball, film); ball.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; var outw = Quaternion.LookRotation(new Vector3(0, -.06f, 1)); float r = .012f, limit = Random.Range(.155f, .185f), air = 1, x = 0; bool pop = false; Free(); t.talk.Hint("왼쪽 단추", "불기", "G", "떼서 띄우기"); want[1] = 0; Skin(film, hue, r);
        while (true)
        {
            x += dt; bool blow = (robot ? r < .115f : Pad.Hit) && air > .02f && x > .3f; if (blow) { r += dt * .034f * (1.25f - r * 3); air -= dt * .42f; } else { r = Mathf.Max(.012f, r - dt * .0015f); air = Mathf.Min(1, air + dt * 1.1f); } if (robot && air < .03f) air = 1; Loop("soom", blow ? .22f : 0, .9f + r * 2); if (r > limit) { pop = true; break; } if (r > .04f && (robot ? r >= .115f : Pad.Bag)) break;
            float wob = (r > limit - .02f ? .06f : .02f) * Mathf.Sin(Time.time * (blow ? 22 : 5)); Set(straw, Mouth + new Vector3(0, -.002f, -.006f), outw); var tip = Tip(); Set(ball, tip + outw * Vector3.forward * r * .93f, outw); ball.localScale = new Vector3(1 + wob, 1 - wob, 1) * r * 2; Set(glob, tip, outw); glob.localScale = Vector3.one * S * Mathf.Lerp(.8f, .3f, r / .12f); R(In(straw, .004f, -.004f, .012f)); if (r > .07f) L(ball.localPosition + new Vector3(-r * .8f, -r * .6f, 0)); Skin(film, hue, r); yield return null;
        }
        t.talk.Hint(); Loop("soom", 0); if (loop) loop.Stop(); want[1] = 0; if (pop) { Snd("pop", 1, .8f); Snd("slap", .4f, 1.2f); Drop(ball); Drop(glob); Drop(straw); me.Face(3); Say("아 터졌다.", "아 깜짝이야."); last = "풍선 터짐"; want[0] = 0; yield return new WaitForSeconds(1.2f); me.Face(0); yield break; }
        Snd("jjeok", .7f, 1.1f); Drop(glob); StartCoroutine(Stash(straw, 0)); last = $"풍선 {r * 200:0}cm"; if (r > .10f) Say("우와 크다."); step = "띄우기"; ball.SetParent(null, true); var p = ball.position; var v = t.transform.forward * .10f + Vector3.up * .9f; int taps = 0; float cool = .3f, life = 0; var spin = Random.onUnitSphere; want[0] = 0;
        while (life < (robot ? 6 : 24))
        {
            life += dt; cool -= dt; v += Vector3.down * 1.15f * dt; v *= 1 - 1.1f * dt; var s = v * dt; if (Physics.SphereCast(p, r * .8f, s.normalized, out var h, s.magnitude + r * .2f, ~0, QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<Toucher>()) { v = Vector3.Reflect(v, h.normal) * .5f; s = v * dt; if (h.normal.y > .7f && v.magnitude < .25f) break; } p += s; ball.position = p; ball.Rotate(spin, v.magnitude * 60 * dt, Space.World); var l = t.transform.InverseTransformPoint(p); bool reach = new Vector2(l.x, l.z).magnitude < .52f && l.y < 1.25f && l.y > .3f; if (reach && v.y < .2f) { R(new Vector3(l.x * .8f + .02f, l.y - r, Mathf.Max(.12f, l.z))); if (cool < 0 && l.y < 1.12f) { cool = .55f; taps++; v = t.transform.TransformDirection(new Vector3(-l.x * .6f, 0, (.30f - l.z) * .8f)) + Vector3.up * 1.55f; Snd("tong", .35f, 1.7f); if (taps == 5 || taps == 15) Say($"{taps}번!"); } } else want[0] = 0; yield return null;
        }
        Loop("pusi", 0); if (loop) loop.Stop(); Snd("pusi", .5f); float r0 = r; yield return For(.8f, u => { float k = 1 - .92f * E(u); ball.localScale = new Vector3(r0 * 2 * (1 - .3f * u), r0 * 2 * k * (1 - .5f * u), r0 * 2 * (1 - .3f * u)); }); last += $", {taps}번 침"; yield return new WaitForSeconds(.3f);
    }
    static void Skin(Material m, Color c, float r) { float k = Mathf.Clamp01((r - .012f) / .12f); c = Color.Lerp(c * .9f, Color.Lerp(c, Color.white, .25f), k); c.a = Mathf.Lerp(.95f, .30f, k); m.SetColor("_BaseColor", c); }

    // ── 뿡뿡탄 ── 속 주머니를 주먹으로 터뜨리고 던짐. 부풀다가 터짐
    IEnumerator Ppung()
    {
        step = "누르기"; var p = Prop("p6"); yield return Out(p, C, Q(0, 60), new Vector3(-.03f, .004f, 0)); yield return For(.4f, u => { Turn(); Set(p, C, Q(0, 62)); R(In(p, 0, .10f * Mathf.Sin(Mathf.Min(1, u * 1.15f) * 3.1f) + .012f, 0)); L(In(p, 0, -.012f, 0)); }); used = true; Snd("pop", .8f, .7f); Snd("slap", .5f, .8f); Say("어 된다 된다."); float swell = 0, fuse = 3.2f; void Puff() { swell += dt / fuse; float k = swell * swell; p.localScale = new Vector3(S * (1 - .1f * k), S * (1 + 7 * k), S * (1 - .08f * k)); Loop("pusi2", .12f + .2f * swell, .8f + .8f * swell); }
        Free(); step = "던지기"; t.talk.Hint("왼쪽 단추", "던지기"); while (swell < .8f) { Puff(); Set(p, C + new Vector3(.03f, .02f, 0) + Random.insideUnitSphere * .003f * swell, Q(0, 40)); R(In(p, -.03f, .004f, 0)); L(In(p, .03f, .004f, 0)); if (swell > .12f && (robot ? swell > .3f : Pad.Click)) break; yield return null; }
        t.talk.Hint(); t.cam.near = 0; t.walk.busy = true; want[1] = 0; b.speed = 0; if (Near(6)) { var d = him.transform.position - t.transform.position; facing = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; } else facing = t.transform.eulerAngles.y; yield return For(.24f, u => { Puff(); Turn(); Set(p, Vector3.Lerp(C, new Vector3(.24f, 1.05f, -.10f), E(u)), Q(40 * u, 40)); R(In(p, -.02f, 0, 0)); b.lean = -10 * u; }); yield return For(.10f, u => { Puff(); Set(p, Vector3.Lerp(new Vector3(.24f, 1.05f, -.10f), new Vector3(.10f, 1.05f, .34f), u), Q(20, 40)); R(In(p, -.02f, 0, 0)); b.lean = Mathf.Lerp(-10, 16, u); }); Snd("whoosh", .6f, 1.2f); p.SetParent(null, true); float go = Near(6) ? Mathf.Clamp((him.transform.position - t.transform.position).magnitude - .7f, 1.4f, 4) : 2.6f; var v = t.transform.forward * go * 1.35f + Vector3.up * 1.9f; var q = p.position; t.walk.busy = false; want[0] = 0;
        while (swell < 1) { Puff(); b.lean = Mathf.MoveTowards(b.lean, 0, dt * 60); v += Vector3.down * 9.8f * dt; var s = v * dt; if (Physics.Raycast(q, s, out var h, s.magnitude + .03f, ~0, QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<Toucher>()) { v = Vector3.Reflect(v, h.normal) * .25f; v.x *= .5f; v.z *= .5f; s = v * dt; if (v.magnitude > .3f) Snd("fold", .5f, .8f); } q += s; p.position = q; p.Rotate(v.magnitude * 190 * dt, 0, v.magnitude * 60 * dt); yield return null; }
        step = "펑"; b.lean = 0; Loop("pusi2", 0); if (loop) loop.Stop(); Drop(p); Snd("boom", .3f, 2.1f); Snd("ppung", 1); for (int i = 0; i < 26; i++) t.StartCoroutine(Gas(q, i)); float far = him ? (him.transform.position - q).magnitude : 9; int who = Stinks(q); last = $"터짐. 덕배랑 {far:0.0}m, 코 막은 사람 {who}"; bool mine_ = (t.transform.position - q).magnitude < 3; yield return new WaitForSeconds(.35f);
        me.Face(who > 0 ? 2 : 3); for (float x = 0; x < (mine_ ? 2.0f : .8f); x += dt) { if (mine_) R(Mouth + new Vector3(.01f, .035f, .035f)); if (x > .8f && x - dt <= .8f) { if (who > 0) Say("나 아닌데?", "크크크.", "튀어!"); else Say("으 냄새.", "내가 맡아도 심하네."); } yield return null; } me.Face(0); want[0] = 0; yield return new WaitForSeconds(.4f);
    }
    IEnumerator Gas(Vector3 at, int i) { var m = new Material(St.puffMat); var g = new GameObject("냄새").transform; g.gameObject.AddComponent<MeshFilter>().sharedMesh = St.basic[2]; g.gameObject.AddComponent<MeshRenderer>().sharedMaterial = m; g.position = at; var v = Random.onUnitSphere * Random.Range(.25f, .8f); v.y = Mathf.Abs(v.y) * .7f + .1f; float s = Random.Range(.12f, .24f), r0 = Random.value * 360; for (float x = 0; x < 2.6f; x += dt) { v *= 1 - dt * 1.9f; g.position += (v + Vector3.up * .06f) * dt; g.rotation = Quaternion.LookRotation(g.position - t.cam.transform.position) * Quaternion.Euler(0, 0, r0 + x * 20); g.localScale = Vector3.one * s * (1 + 2 * (1 - Mathf.Exp(-x * 2.4f))); m.SetColor("_BaseColor", new Color(.78f, .80f, .22f, .30f * Mathf.Clamp01(x * 12) * Mathf.Clamp01((2.6f - x) / 1.8f))); yield return null; } Destroy(g.gameObject); Destroy(m); }

    // ── 시원껌 ── 덕배한테 한 개 뽑으라고 내밂. 뽑으면 벌레가 튀어나옴
    static int fooled; IEnumerator Kkeom()
    {
        step = "내밀기"; var p = Prop("p7"); var s = Prop(St.Goods("stick"), St.goodsMat, p); s.localPosition = new Vector3(0, .006f, .034f); if (!Near(7)) { yield return Out(p, C, Q(0), new Vector3(-.006f, .004f, -.02f)); Say("덕배한테 해 봐야지."); yield return new WaitForSeconds(1); yield return Away(p); last = "덕배가 멂"; yield break; }
        p.localScale = Vector3.zero; var d = t.transform.position - him.transform.position; d.y = 0; var to = him.transform.position + d.normalized * .62f; yield return t.Go(to, Quaternion.LookRotation(-d).eulerAngles.y); facing = t.transform.eulerAngles.y; var hisYaw = him.transform.rotation; back_ = him.Keep(); him.Go(Acting.Stand); t.StartCoroutine(Face(him.transform, Quaternion.LookRotation(d.normalized), .4f)); var o = new Vector3(.05f, .84f, .33f); yield return Out(p, o, Q(0, 60), new Vector3(-.006f, .004f, -.02f)); Say("껌 먹을래?"); him.See(p.position); yield return new WaitForSeconds(1.1f); His(fooled == 0 ? "어, 고마워." : fooled == 1 ? "이거 진짜 껌이지?" : "또 그거잖아."); float x = 0; while (x < 1) { x += dt / .7f; R(In(p, -.006f, .004f, -.02f)); him.reach = p.TransformPoint(new Vector3(0, .006f, .056f)); him.reachW = E(x); yield return null; } yield return new WaitForSeconds(fooled > 0 ? .7f : .25f);
        Snd("slap", .9f, 1.3f); Snd("click", .8f, .8f); var bug = Prop(St.Goods("bug"), St.goodsMat, p); bug.localPosition = new Vector3(0, .012f, .055f); step = "딱"; him.reachW = 0; him.Face(3); him.Go(Acting.Shock, 5, .35f); t.StartCoroutine(Hop(him)); Smile(2); yield return For(.5f, u => { bug.localPosition = new Vector3(0, .012f + .02f * Mathf.Sin(u * 3.1f), .055f + .01f * Mathf.Sin(u * 20)); R(In(p, -.006f, .004f, -.02f)); }); His("아야!", "아 뭐야!"); yield return new WaitForSeconds(1.2f); him.Face(5); Say("속았지!", "크크크."); yield return new WaitForSeconds(1); fooled++; yield return Away(p); him.Face(0); back_(); t.StartCoroutine(Face(him.transform, hisYaw, .5f)); last = $"덕배 {fooled}번 속음";
    }
    static IEnumerator Face(Transform a, Quaternion r, float sec) { var q = a.rotation; for (float x = 0; x < sec; x += Time.deltaTime) { a.rotation = Quaternion.Slerp(q, r, E(x / sec)); yield return null; } a.rotation = r; }
    static IEnumerator Hop(Acting a) { for (float x = 0; x < .34f; x += Time.deltaTime) { a.hop = .12f * Mathf.Sin(x / .34f * Mathf.PI); yield return null; } a.hop = 0; }

    // ── 탱탱볼 ── 바닥에 튀겨서 받음. 놓치면 주우러 감
    IEnumerator Tang()
    {
        step = "튀기기"; var k = Prop("tang"); k.localScale = Vector3.one * S * 1.25f; const float r = .027f; var hold = new Vector3(.12f, .82f, .26f); yield return Out(k, hold, Q(0), new Vector3(0, -.012f, 0), .3f); Free(); t.talk.Hint("왼쪽 단추", "바닥에 튀기기", "G", "넣기"); int n = 0, best = 0, tries = 0; float x = 0; while (true)
        {
            // 들고 있음
            x = 0; while (true) { x += dt; Set(k, hold + new Vector3(0, .004f * Mathf.Sin(Time.time * 3), 0), k.localRotation); R(hold + new Vector3(.006f, -.020f, 0)); if (Pad.Bag && !robot || robot && tries >= 4) { t.talk.Hint(); yield return Away(k); last = $"탱탱볼 {best}번 잇달아 받음"; yield break; } if (robot ? x > .35f : Pad.Click) break; yield return null; }
            tries++; yield return For(.13f, u => { Set(k, hold + new Vector3(0, .10f * Mathf.Sin(u * 2.2f), 0), k.localRotation); R(k.localPosition + new Vector3(.006f, .012f, 0)); }); var v = t.transform.forward * (.55f + b.speed * .9f) + Vector3.down * Random.Range(3.2f, 4.4f); k.SetParent(null, true); var p = k.position; bool got = false; int hits = 0; x = 0; while (!got)
            {
                x += dt; v += Vector3.down * 9.8f * dt; var s = v * dt; if (Physics.SphereCast(p, r * .7f, s.normalized, out var h, s.magnitude + r * .3f, ~0, QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<Toucher>()) { float hard = Mathf.Abs(Vector3.Dot(v, h.normal)); v = Vector3.Reflect(v, h.normal); v -= h.normal * Vector3.Dot(v, h.normal) * .13f; v = new Vector3(v.x * .97f, v.y, v.z * .97f); if (hard < .5f) v = Vector3.ProjectOnPlane(v, h.normal) * (1 - dt * 2); s = v * dt; if (hard > .5f) { hits++; Snd("tong", Mathf.Clamp01(hard * .14f), 1.15f + Random.value * .1f); } } p += s; k.position = p; k.Rotate(v.z * 400 * dt, 0, -v.x * 400 * dt, Space.World);
                var l = t.transform.InverseTransformPoint(p); float flat = new Vector2(l.x, l.z).magnitude; if (hits > 0 && flat < .75f && l.y > .45f && l.y < 1.35f && l.z > -.2f) { R(l); if (v.y < 1.0f && flat < .50f) got = true; } else want[0] = 0; if (x > 1.5f && flat < .45f && v.magnitude < 2.5f) got = true; if (x > 2.5f && flat > .5f && v.magnitude > .2f && hits > 3) n = 0; if (p.y < t.transform.position.y - 3 || flat > 25 || robot && x > 5) { p = t.transform.TransformPoint(hold); got = true; n = 0; } yield return null;
            }
            n++; best = Mathf.Max(best, n); Snd("tok", .4f, 1.3f); k.SetParent(t.transform, true); var a = k.localPosition; yield return For(.16f, u => { Set(k, Vector3.Lerp(a, hold, E(u)), k.localRotation); R(k.localPosition + new Vector3(.006f, -.014f, 0)); }); if (n == 5) Say("다섯 번!"); if (n == 10) { Say("열 번!"); Smile(); }
        }
    }

    // ── 반지 ── 껴 보고 손을 들어 봄. 끼고 있으면 뺌
    Transform band; public void Band() { if (band) Destroy(band.gameObject); if (!Purse.ring || !b.palm) return; var g = new GameObject("반지"); g.AddComponent<MeshFilter>().sharedMesh = St.Goods("pring"); g.AddComponent<MeshRenderer>().sharedMaterial = St.goodsMat; band = g.transform; band.SetParent(b.palm, false); band.localPosition = new Vector3(0, -.004f, .012f); band.localRotation = Quaternion.identity; band.localScale = Vector3.one * 2.1f; }
    IEnumerator Banji() { step = "반지"; bool on = !Purse.ring; var k = Prop("pring"); var o = new Vector3(.05f, .88f, .27f); if (!on) k.localScale = Vector3.zero; if (on) { yield return For(.35f, u => { Turn(); Set(k, Vector3.Lerp(new Vector3(-.15f, .60f, .10f), new Vector3(-.03f, .88f, .28f), E(u)), Q(0, 40)); L(k.localPosition); R(o); }); } else yield return For(.35f, u => { L(o + new Vector3(-.05f, 0, 0)); R(o); }); yield return For(.3f, u => { if (on) { Set(k, Vector3.Lerp(new Vector3(-.03f, .88f, .28f), o, E(u)), Q(0, 40)); L(k.localPosition - Vector3.right * .02f); } else L(o - Vector3.right * .05f * u); R(o); }); Snd("ting", .5f, 1.3f); Purse.Ring(on); Drop(k); Band(); want[1] = 0; if (on) { yield return For(1.4f, u => { R(new Vector3(.10f + .03f * Mathf.Sin(u * 8), 1.00f, .26f)); t.Look(t.transform.TransformPoint(hand[0])); }); Say("이쁘다.", "엄마 줄까."); yield return new WaitForSeconds(1); } last = on ? "반지 낌" : "반지 뺌"; }

    // ── 개구리 ── 쪼그려 앉아서 꽁무니를 튕김
    IEnumerator Gae()
    {
        step = "개구리"; var k = Prop("frog"); yield return Out(k, C, Q(0), new Vector3(-.012f, .004f, 0), .3f); var fwd = t.transform.forward; me.Go(Acting.Squat); me.reach = k.position; me.reachW = 1; want[0] = want[1] = 0; k.SetParent(null, true); Vector3 G(Vector3 p) => Physics.Raycast(p + Vector3.up * .5f, Vector3.down, out var h, 1.5f, ~0, QueryTriggerInteraction.Ignore) ? h.point : p; Vector3 p0 = k.position, at = G(t.transform.position + fwd * .40f); var flat = Quaternion.LookRotation(fwd); yield return For(.55f, u => { k.SetPositionAndRotation(Vector3.Lerp(p0, at, E(u)), Quaternion.Slerp(k.rotation, flat, u)); me.reach = k.position + Vector3.up * .05f; }); t.talk.Hint("왼쪽 단추", "꽁무니 튕기기", "G", "줍기"); float best = 0, x = 0; int n = 0;
        while (true)
        {
            x += dt; me.reach = at + Vector3.up * .07f - fwd * .03f; me.See(at); if (robot ? n >= 3 : Pad.Bag) break; if (x > .5f && (robot || Pad.Click))
            {
                x = 0; n++; yield return For(.12f, u => { k.rotation = flat * Quaternion.Euler(-14 * u, 0, 0); me.reach = at + Vector3.up * (.07f - .045f * u) - fwd * .035f; }); Snd("click", .7f, 1.3f); float far = Random.Range(.14f, .42f), hi = Random.Range(.10f, .24f), off = Random.Range(-16f, 16); var dir = Quaternion.Euler(0, off, 0) * fwd; if (Physics.Raycast(at + Vector3.up * .05f, dir, far + .7f, ~0, QueryTriggerInteraction.Ignore)) { fwd = -fwd; dir = fwd; far = .2f; } bool flip = Random.value < .25f; var to = G(at + dir * far); yield return For(.30f, u => { k.SetPositionAndRotation(Vector3.Lerp(at, to, u) + Vector3.up * hi * 4 * u * (1 - u), Quaternion.LookRotation(dir) * Quaternion.Euler(-360 * (flip ? u : 0) - 30 * Mathf.Sin(u * 3.1f), 0, 0)); me.See(k.position); }); Snd("tagak", .5f, 1.1f); at = to; flat = Quaternion.LookRotation(dir); fwd = dir; best = Mathf.Max(best, far); if (far > .38f) Say("우와.");
                // 쪼그린 채로 따라감
                var a = t.transform.position; var b1 = to - dir * .40f; b1.y = a.y; var ra = t.transform.rotation; yield return For(.35f, u => { t.transform.SetPositionAndRotation(Vector3.Lerp(a, b1, E(u)), Quaternion.Slerp(ra, flat, E(u))); me.reach = Vector3.Lerp(me.reach, at + Vector3.up * .07f, u); });
            }
            yield return null;
        }
        t.talk.Hint(); yield return For(.2f, u => me.reach = Vector3.Lerp(me.reach, at + Vector3.up * .02f, u)); me.Off(); me.lookW = 0; k.SetParent(t.transform, true); var c = k.localPosition; yield return For(.35f, u => { k.localPosition = Vector3.Lerp(c, Hip, E(u)); }); Drop(k); last = $"개구리 {n}번, 제일 멀리 {best * 100:0}cm";
    }
}
