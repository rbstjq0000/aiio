using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 콩알탄, 비눗방울, 왕로봇. 주머니에서 꺼내서 걸어 다니며 놂. 과자 봉지는 MeokGwa.cs
public partial class Meok
{
    static readonly Quaternion Flip = Quaternion.Euler(0, 180, 0);      // chua 모델은 글씨 위쪽이 -z
    Transform Old(string n, Transform up = null) { var g = St.Chu(n, out var m); return Prop(g, m, up); } Vector3 W(Vector3 p) => t.transform.TransformPoint(p); Vector3 Loc(Vector3 p) => t.transform.InverseTransformPoint(p); static float Rn(float a, float b) => Random.Range(a, b); static float Nz(System.Random r) => (float)r.NextDouble() * 2 - 1;
    static AudioClip Clip(string n, float sec, System.Func<float, System.Random, float> f) => Sfx.New(n, sec, f); void Snd(AudioClip c, float v = 1, float p = 1) => Sfx.Play(t.ear, c, v, p); void Snd(AudioClip c, Vector3 at, float v, float p = 1) => Sfx.Play(t.ear, c, v / (1 + .16f * Vector3.Distance(at, t.cam.transform.position)), p);

    // 주머니에서 고를 때 보여 줄 모양
    public static Mesh Look_(int k, out Material[] m)
    {
        var s = Stuff.One; Material q; Mesh g; switch (k) { case 11: g = s.Chu("kongb", out q); break; case 12: g = s.Chu("bubj", out q); break; case 13: g = s.Chu("robot", out q); break; case 20: g = s.Chu("sold", out q); break; case 21: g = Yongsu.Still; q = Yongsu.Mat; break; case 22: g = s.Chu("egg", out q); break; case 27: g = s.Chu("hornA", out q); break; case 28: g = s.Chu("fbal", out q); break; case 33: g = s.Chu("gong", out q); break; case > 40: return SaeMo(k, out m); case 8: case 10: case > 33: return Jangnan.Moyang(k, out m); case 29: case 30: case 31: case 32: m = new[] { Cloth(k) }; return Still_(k); default: if (k > 22) { m = new[] { Jorip.Ink_ }; return Jorip.Lid(k - 23); } if (k > 13) { g = Bong.Still(k - 14); m = Bong.Mats; return g; } g = s.Goods(Pocket.Name_(k)); q = s.goodsMat; break; }
        m = new[] { q }; return g;
    }

    // ── 둘레 사람들 ── 놀라거나 코 막기. 하던 자세를 적어 뒀다가 돌려놓음
    static readonly Dictionary<Acting, float> calm = new Dictionary<Acting, float>(); static float scold; public static int scared; int rage, bangs;
    List<Acting> Folks(Vector3 at, float far, bool rest = true) { var o = new List<Acting>(); foreach (var a in FindObjectsByType<Acting>(FindObjectsSortMode.None)) { if (a == me || !a.folk || ChDan.taken.Contains(a)) continue; var d = a.transform.position - at; d.y = 0; if (d.magnitude > far || rest && calm.TryGetValue(a, out float c) && Time.time < c) continue; o.Add(a); } return o; }
    void Tell(Acting a, params string[] s) => t.talk.Tell(a.Head, Duel.Fresh(s), false, true);
    // 가게 앞에서 시끄럽게 굴면 주인이 한마디
    void Scold(Vector3 at, string[] boss, string[] lady) { if (Time.time < scold) return; if (t.lady && Vector3.Distance(t.lady.transform.position, at) < 5) { scold = Time.time + 16; t.Lady(true, lady); return; } var j = FindAnyObjectByType<Jeom>(); if (j && j.owner && Vector3.Distance(j.owner.position, at) < 7) { scold = Time.time + 16; t.talk.Tell(j.owner, boss[Random.Range(0, boss.Length)], false, true); } }
    void Startle(Vector3 p, float far) { bool said = scared > 5 && Random.value < .6f; foreach (var a in Folks(p, far)) { calm[a] = Time.time + 2.6f; scared++; t.StartCoroutine(Jolt(a, p, !said)); said = true; } }
    IEnumerator Jolt(Acting a, Vector3 p, bool say)
    {
        var back = a.Keep(); yield return new WaitForSeconds(Rn(.04f, .10f)); a.Face(3); a.Go(Acting.Shock, 5, .35f); t.StartCoroutine(Hop(a)); if (say) Ae(a, "놀람"); yield return new WaitForSeconds(.75f); a.Go(Acting.Hips, 3); a.Face(5); a.See(me.Head.position); if (say) Ae(a, "놀람뒤");
        yield return new WaitForSeconds(.9f); if (a == him && !robot2 && ++rage % 2 == 0) yield return Back_(a); a.Face(0); back();
    }
    bool robot2;
    // 덕배도 하나 뺏어서 내 발 앞에 던짐
    IEnumerator Back_(Acting a) { Ae(a, "되갚기"); a.Go(Acting.Stand); var d = t.transform.position - a.transform.position; d.y = 0; t.StartCoroutine(Face(a.transform, Quaternion.LookRotation(d), .2f)); Vector3 A(float x, float y, float z) => a.transform.TransformPoint(new Vector3(x, y, z)); yield return For(.24f, u => { a.reach = Vector3.Lerp(A(.17f, .61f, .06f), A(.22f, 1.08f, -.08f), E(u)); a.reachW = E(u); }); bool shot = false; yield return For(.12f, u => { a.reach = Vector3.Lerp(A(.22f, 1.08f, -.08f), A(.08f, .92f, .32f), u); if (u > .5f && !shot) { shot = true; Snd("whoosh", .3f, 1.7f); t.StartCoroutine(Grain(a.Palm, t.transform.position + d.normalized * -.22f + Random.insideUnitSphere * .08f, () => { me.Face(3); t.StartCoroutine(Leap(.10f)); Say("으악!", "야, 발 맞을 뻔했잖아!"); })); } }); yield return new WaitForSeconds(.35f); a.Face(2); a.reachW = 0; yield return new WaitForSeconds(.8f); me.Face(0); }
    IEnumerator Leap(float h) { yield return For(.30f, u => b.hop = h * 4 * u * (1 - u)); b.hop = 0; }

    // 몇 걸음 걸어감. 걷는 동안 꺼 둔 몸통 충돌체를 다시 켬
    IEnumerator To_(Vector3 p, float yaw) { yield return t.Go(p, yaw); t.GetComponent<CharacterController>().enabled = true; }

    // ── 콩알탄 ── 아래로 휙. 손이랑 몸은 JangKong.cs. 여기는 소리, 번쩍, 그을음이랑 둘레 사람들 놀라는 것
    internal static AudioClip Crack => Clip("콩알탄 딱", .22f, (x, r) => { float n = Nz(r), a = Mathf.Exp(-x * 120), b = x > .009f ? Mathf.Exp(-(x - .009f) * 70) * .34f : 0; return Mathf.Clamp((n * .95f + Mathf.Sin(6.2832f * 3100 * x) * .35f) * a * 1.3f + n * b + Mathf.Sin(6.2832f * (260 - 500 * x) * x) * Mathf.Exp(-x * 42) * .42f, -1, 1); });
    static readonly List<Transform> soot = new List<Transform>(); static int sootAt; static Material sootMat;
    // 만화처럼 뾰족뾰족 번쩍. 두세 장만 보이고 사라짐. 바닥도 같이 환해짐
    static Mesh spike; static Material hotA, hotB;
    static IEnumerator Flash(Transform cam, Vector3 p, float big)
    {
        if (!spike) { var v = new List<Vector3> { Vector3.zero }; var tr = new List<int>(); var q = new System.Random(5); float U(float a, float b) => Mathf.Lerp(a, b, (float)q.NextDouble()); for (int i = 0; i < 9; i++) { float a = (i + U(-.28f, .28f)) * 6.2832f / 9, h = (i + .5f) * 6.2832f / 9, R = U(.66f, 1.1f), r = U(.36f, .46f); v.Add(new Vector3(Mathf.Cos(a) * R, Mathf.Sin(a) * R)); v.Add(new Vector3(Mathf.Cos(h) * r, Mathf.Sin(h) * r)); } for (int i = 0; i < 18; i++) { int a = 1 + i, c = 1 + (i + 1) % 18; tr.AddRange(new[] { 0, a, c, 0, c, a }); } spike = new Mesh { name = "번쩍" }; spike.SetVertices(v); spike.SetUVs(0, v.ConvertAll(_ => new Vector2(.5f, .5f))); spike.SetTriangles(tr, 0); spike.RecalculateBounds(); }
        if (!hotA) { hotA = new Material(Stuff.One.puffMat); hotA.SetTexture("_BaseMap", null); hotB = new Material(hotA); hotA.SetColor("_BaseColor", new Color(1.35f, .48f, .06f, 1)); hotB.SetColor("_BaseColor", new Color(1.7f, 1.55f, 1.05f, 1)); hotB.renderQueue = hotA.renderQueue + 1; }
        var g = new GameObject("번쩍").transform; foreach (var (m, k) in new[] { (hotA, 1f), (hotB, .62f) }) { var c = new GameObject("별").transform; c.SetParent(g, false); c.localScale = Vector3.one * k; c.localRotation = Quaternion.Euler(0, 0, k * 40); c.gameObject.AddComponent<MeshFilter>().sharedMesh = spike; var o = c.gameObject.AddComponent<MeshRenderer>(); o.sharedMaterial = m; o.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; }
        var l = g.gameObject.AddComponent<Light>(); l.type = LightType.Point; l.color = new Color(1, .82f, .50f); l.range = 1.3f * big; l.shadows = LightShadows.None; float roll = Rn(0, 360); g.position = p; for (float x = 0; x < .10f; x += Time.deltaTime) { float u = x / .10f; g.rotation = cam.rotation * Quaternion.Euler(0, 0, roll); g.localScale = Vector3.one * big * .115f * Mathf.Lerp(.75f, 1.15f, Mathf.Sqrt(u)); l.intensity = 1.5f * big * (1 - u * u); yield return null; } Destroy(g.gameObject);
    }
    // 번쩍, 연기, 불꽃, 종이 부스러기, 그을린 자국. 손짓으로 던지는 콩알탄(Jangnan)도 같이 씀
    internal static void Ttak(MonoBehaviour who, Vector3 p, Vector3 n, float big = 1)
    {
        who.StartCoroutine(Flash(Camera.main.transform, p + n * .035f, big)); Ch.Spray(p + n * .03f, n * .45f + Vector3.up * .25f, .24f, 5, .13f * big, .85f, new Color(.93f, .93f, .95f, .62f), false); Ch.Spray(p, n * 1.9f, 1.3f, 6, .014f, .22f, new Color(1, .70f, .22f, 1), true); Ch.Spray(p, n * 1.5f, .9f, 5, .011f, .45f, new Color(1, .99f, .95f, 1), true);
        // 그을린 자국. 마흔 개까지 남고 오래된 것부터 지워짐
        if (!sootMat) { sootMat = new Material(Stuff.One.puffMat); sootMat.SetColor("_BaseColor", new Color(.07f, .06f, .06f, .55f)); } if (soot.Count > 0 && !soot[0]) { soot.Clear(); sootAt = 0; } Transform s; if (soot.Count < 40) { s = new GameObject("그을음").transform; s.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.basic[2]; s.gameObject.AddComponent<MeshRenderer>().sharedMaterial = sootMat; s.GetComponent<Renderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; soot.Add(s); } else s = soot[sootAt++ % 40]; s.SetPositionAndRotation(p + n * .003f, Quaternion.LookRotation(-n) * Quaternion.Euler(0, 0, Rn(0, 360))); s.localScale = Vector3.one * Rn(.07f, .12f) * big;
    }
    void Bang(Vector3 p, Vector3 n, float big = 1)
    {
        Snd(Crack, p, .95f * big, Rn(.88f, 1.18f)); Ttak(t, p, n, big);
        Nollaem(p);
    }
    void Nollaem(Vector3 p)
    {
        Startle(p, .95f); if (++bangs % 7 == 6) Scold(p, new[] { "가게 앞에서 던지지 마라.", "시끄럽다. 저쪽 가서 던져라.", "손님 다 도망가겠다." }, new[] { "아이고, 간 떨어지겠다, 얘.", "얘, 느이 집 앞에 가서 해라.", "그 시끄러운 걸 누가 팔았니." });
    }
    // 알 하나가 날아가서 닿으면 터짐. 먹다 그만둬도 날아가던 건 끝까지 감
    IEnumerator Grain(Vector3 p, Vector3 to, System.Action hit = null)
    {
        var g = St.Make("kong", null, 2.1f); float T = Mathf.Clamp(Vector3.Distance(p, to) / 8.5f, .14f, .8f), x = 0; var v = (to - p) / T + Vector3.up * 4.9f * T; while (x < 3)
        {
            float d = Mathf.Min(dt, .05f); x += d; v += Vector3.down * 9.8f * d; var s = v * d; bool body = Physics.Raycast(p, s, out var h, s.magnitude + .01f, ~(1 << 2), QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<Toucher>(); if (body) { Bang(h.point, h.normal); hit?.Invoke(); break; }
            p += s; if (p.y < -.2f) { Bang(new Vector3(p.x, 0, p.z), Vector3.up); hit?.Invoke(); break; } g.position = p; g.Rotate(700 * d, 300 * d, 0); yield return null;
        }
        Destroy(g.gameObject);
    }
    IEnumerator Kong() { Purse.Kong_(0); yield return Sonjit_("콩알탄", "아래로 휙", "발밑에 던지기", Jangnan.GilArae, new Jangnan.NolKong(), () => Purse.kong <= 0); if (Purse.kong <= 0) t.MeHan("아, 아껴서 던질걸."); last += $", 남은 것 {Purse.kong}"; }
    IEnumerator Late(float s, IEnumerator e) { if (s > 0) yield return new WaitForSeconds(s); yield return e; }

    // ── 뿡뿡탄 터진 다음 ── 둘레 사람이 다 코를 막고 난리. Ppung이 부름
    IEnumerator Stink(Acting a, Vector3 q, bool say)
    {
        calm[a] = Time.time + 5; var back = a.Keep(); yield return new WaitForSeconds(Rn(.05f, .25f)); a.Face(3); a.Go(Acting.Shock, 4, .4f); if (say) Ae(a, "냄새"); yield return new WaitForSeconds(.45f); var away = a.transform.position - q; away.y = 0; float side = Vector3.Dot(a.transform.right, away) > 0 ? 1 : -1; a.Go(new Acting.Pose().Hip(0, -.03f, -.05f, -6, side * 14).Back(-8, side * 10, 0, -6, side * 8, 0).Head(-4, side * 26).Hand(.03f, 1.0f, .2f, -.16f, .94f, .24f).Elbow(1.4f, 1, .2f, .4f).Foot(.05f, 0, -.05f, -.05f, 0, .03f), 3.4f);
        for (float x = 0; x < 2.6f; x += dt) { a.reach = a.folk.Mouth + a.transform.rotation * new Vector3(.012f, .030f, .030f); a.reachW = Mathf.Clamp01(x * 5); a.reach2 = a.transform.TransformPoint(new Vector3(-.17f + .10f * Mathf.Sin(x * 19), .98f, .27f)); a.reachW2 = Mathf.Clamp01(x * 5) * Mathf.Clamp01((2.4f - x) * 5); yield return null; }
        a.Face(5); if (say && a != him) Ae(a, "냄새뒤"); a.reachW = a.reachW2 = 0; yield return new WaitForSeconds(.9f); a.Face(0); back();
    }
    int Stinks(Vector3 q) { var l = Folks(q, 3.4f, false); for (int i = 0; i < l.Count; i++) t.StartCoroutine(Stink(l[i], q, i == 0)); if (l.Count == 0 || Random.value < .5f) t.StartCoroutine(Late(1.5f, Boss_(q))); return l.Count; }
    IEnumerator Boss_(Vector3 q) { scold = 0; Scold(q, new[] { "누가 뀌었냐.", "어우, 문 닫아야겠다.", "이놈아, 저리 가서 해라." }, new[] { "아이고, 이게 무슨 냄새야.", "뭐 썩는 냄새 난다.", "얘, 화장실 가라." }); yield break; }

    // ── 비눗방울 ── 채를 살살 옆으로. 손이랑 몸은 JangBang.cs
    IEnumerator Bub() { Purse.Soap_(0); yield return Sonjit_("비눗방울", "살살 옆으로", "끝에서 톡 꺾기", Jangnan.GilYeop, new Jangnan.NolBang(), () => Purse.soap <= 0 && Jangnan.one && Jangnan.one.nol is Jangnan.NolBang b && b.Mareum); if (Purse.soap <= 0) t.MeHan("여기다 물 타면 또 되나?"); last += $", 남은 것 {Purse.soap}"; }
    public static AudioClip Tik => Clip("방울 톡", .06f, (x, r) => (Mathf.Sin(6.2832f * (1500 - 9000 * x) * x) * .7f + Nz(r) * .35f) * Mathf.Exp(-x * 130));

    // ── 왕로봇 ── 바닥에 세우면 뒤뚱뒤뚱 걸어감. 단추를 누르면 주먹을 쏨
    static AudioClip Beep => Clip("로봇 삐리", .42f, (x, r) => { int k = (int)(x / .07f); float f = new[] { 880, 1175, 988, 1319, 880, 1568 }[k % 6], q = Mathf.Repeat(x, .07f); return Mathf.Sign(Mathf.Sin(6.2832f * f * x)) * .16f * Mathf.Clamp01((.066f - q) * 200); });
    static AudioClip Cog => Clip("로봇 태엽", .5f, (x, r) => { float q = Mathf.Repeat(x, .05f); return Nz(r) * Mathf.Exp(-q * 160) * .4f + Mathf.Sin(6.2832f * 92 * x) * .06f; });
    // 조립 로봇 상자. 밖에서는 흔들어 보고 그림만 봄. 만드는 건 집 책상(ChJorip)
    IEnumerator Sangja_(int k)
    {
        step = "로보 상자"; var x = Prop(Jorip.Lid(k), Jorip.Ink_); var at = C + new Vector3(0, .02f, .02f); var see = Quaternion.Euler(-14, 180, 0); yield return Out(x, at, see, new Vector3(-.05f, -.02f, 0)); x.localScale = Vector3.one; void Hold(Vector3 p, Quaternion q) { Set(x, p, q); R(p + q * new Vector3(-.052f, -.012f, 0)); L(p + q * new Vector3(.052f, -.012f, 0)); } yield return For(1.0f, u => { Hold(at, see); Turn(); }); bool have = false; yield return For(1.1f, u => { float w = Mathf.Sin(u * 34) * Mathf.Sin(u * Mathf.PI); Hold(at + new Vector3(.030f * w, .10f * E(Mathf.Clamp01(u * 5)) * E(Mathf.Clamp01(5 - u * 5)), 0), see * Quaternion.Euler(0, 0, 9 * w)); if (Mathf.Abs(w) > .8f && !have) { have = true; Snd("tagak", .35f, Rn(1.2f, 1.6f)); } else if (Mathf.Abs(w) < .3f) have = false; }); if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name == "Jip") Say("책상에서 만들어야지."); else Say("집에 가서 책상에서 만들어야지.", "여기서 뜯으면 부품 잃어버리는데."); yield return For(1.0f, u => Hold(at, see)); yield return For(.3f, u => { Hold(Vector3.Lerp(at, Hip, E(u)), see); x.localScale = Vector3.one * Mathf.Clamp01(3 - u * 3); });
    }
    IEnumerator Robo()
    {
        step = "로봇"; if (!t.cam.still) facing = t.cam.yaw + 72; var k = Old("robot"); k.localScale = Vector3.one; yield return Out(k, C - new Vector3(0, .13f, -.02f), Quaternion.Euler(0, 12, 0), new Vector3(.030f, .10f, 0)); k.localScale = Vector3.one; Snd(Beep, .6f); yield return For(.8f, u => { Set(k, C - new Vector3(0, .13f, -.02f), Quaternion.Euler(0, 12 + 40 * Mathf.Sin(u * 6), 0)); R(k.localPosition + new Vector3(.045f, .10f, 0)); L(k.localPosition + new Vector3(-.045f, .10f, 0)); Turn(); }); want[1] = 0; var f = t.transform.forward; k.SetParent(null, true); var p0 = k.position; me.reach = p0 + Vector3.up * .20f; me.reachW = 1; want[0] = 0; me.Go(Acting.Squat); var at = t.transform.position + f * .42f; var r0 = k.rotation; yield return For(.6f, u => { k.SetPositionAndRotation(Vector3.Lerp(p0, at, E(u)), Quaternion.Slerp(r0, Quaternion.LookRotation(f), u)); me.reach = k.position + Vector3.up * .20f; me.See(k.position); }); Snd("tok", .4f, 1.3f); me.Off(); yield return new WaitForSeconds(.3f);
        Free(); t.cam.near = 0; t.talk.Hint("왼쪽 단추", "주먹 쏘기", "G", "줍기"); float yaw = Quaternion.LookRotation(f).eulerAngles.y, s = 0, tick = 0, cool = 0; int shots = 0; bool told = false; var p = at; while (robot ? s < 6 : !Pad.Bag)
        {
            s += dt; cool -= dt; bool go = cool < 0; if (go) { var fw = Quaternion.Euler(0, yaw, 0) * Vector3.forward; if (Physics.Raycast(p + Vector3.up * .1f, fw, .22f, ~(1 << 2), QueryTriggerInteraction.Ignore) || !Physics.Raycast(p + fw * .12f + Vector3.up * .1f, Vector3.down, .2f, ~(1 << 2), QueryTriggerInteraction.Ignore)) yaw += 150 * dt; else p += fw * .16f * dt; if ((tick -= dt) < 0) { tick = .5f; Snd(Cog, p, .7f); } } float ph = s * 9; k.SetPositionAndRotation(p + Vector3.up * .006f * Mathf.Abs(Mathf.Sin(ph)) * (go ? 1 : 0), Quaternion.Euler(0, yaw, go ? 6 * Mathf.Sin(ph) : 0));
            if (robot ? s > 1.5f && shots < 2 && cool < -1 : Pad.Click && cool < 0) { shots++; cool = .7f; Snd(Beep, p, .9f); t.StartCoroutine(Fist_(p + Quaternion.Euler(0, yaw, 0) * new Vector3(.065f, .108f, .03f), Quaternion.Euler(0, yaw, 0) * Vector3.forward)); if (shots == 1) Say("주먹 발사!"); }
            if (!told && him && (him.transform.position - p).magnitude < 3 && s > 2.5f) { told = true; Ae(him, "로봇"); } t.Look(p + Vector3.up * .15f); if ((p - t.transform.position).magnitude > 9) break; yield return null;
        }
        t.Unlook(); t.talk.Hint(); if (!t.cam.still) { var d = p - t.transform.position; d.y = 0; t.walk.busy = true; yield return To_(p - d.normalized * .40f, Quaternion.LookRotation(d).eulerAngles.y); } me.Go(Acting.Pick); for (float x = 0; x < .45f; x += dt) { me.reach = Vector3.Lerp(me.Palm, p + Vector3.up * .20f, x / .45f); me.reachW = x / .45f; yield return null; } me.Off(); k.SetParent(t.transform, true); var a = k.localPosition; var q = k.localRotation; yield return For(.4f, u => { Set(k, Vector3.Lerp(a, new Vector3(.12f, .62f, .16f), E(u)), Quaternion.Slerp(q, Quaternion.identity, u)); R(k.localPosition + new Vector3(.03f, .16f, 0)); }); yield return Away(k); last = $"로봇 주먹 {shots}번";
    }
    IEnumerator Fist_(Vector3 p, Vector3 f) { var g = Prop(St.Ball, St.Plain(new Color32(240, 192, 42, 255), .8f)); g.SetParent(null, true); g.localScale = Vector3.one * .04f; float v = 3.2f, y = .6f; for (float x = 0; x < 2.5f; x += dt) { y -= 5 * dt; var s = (f * v + Vector3.up * y) * dt; if (Physics.Raycast(p, s, out var h, s.magnitude + .02f, ~(1 << 2), QueryTriggerInteraction.Ignore)) { if (h.normal.y > .7f) { y = Mathf.Abs(y) * .4f; v *= .7f; s = Vector3.zero; } else { f = Vector3.Reflect(f, h.normal); f.y = 0; v *= .4f; var a = h.collider.GetComponentInParent<Acting>(); if (a && a != me) { Ae(a, "로봇주먹"); a.Kick(6, -40); } s = Vector3.zero; } Snd("tok", .3f, 1.8f); } p += s; if (!g) yield break; g.position = p; yield return null; } if (g) Destroy(g.gameObject); }
}

// 떠다니는 비눗방울. 바람에 밀리다가 저절로 터지거나, 부딪히거나, 애들이 손뼉 쳐서 터뜨림
public class Bubbles : MonoBehaviour
{
    class B { public Transform t; public Vector3 p, v; public float r, age, life, seed; public Acting by; } static Bubbles one; readonly List<B> all = new List<B>(); Toucher t; Acting me; Material small, big; float look; int frame; readonly HashSet<Acting> on = new HashSet<Acting>(); public static int caught; public static int Count => one ? one.all.Count : 0;
    public static void Add(Toucher t, Vector3 p, Vector3 v, float r)
    {
        if (!one) { one = new GameObject("비눗방울들").AddComponent<Bubbles>(); one.t = t; one.me = Pocket.one ? Pocket.one.me : null; one.small = new Material(Stuff.One.bubMat); one.small.SetFloat("_Wob", .22f); one.small.SetFloat("_Fat", .8f); one.big = new Material(Stuff.One.bubMat); one.big.SetFloat("_Wob", .62f); } if (one.all.Count > 150) one.Pop(one.all[0]);
        var g = new GameObject("방울").transform; g.SetParent(one.transform, false); g.gameObject.AddComponent<MeshFilter>().sharedMesh = Stuff.One.Ball; var q = g.gameObject.AddComponent<MeshRenderer>(); q.sharedMaterial = r > .045f ? one.big : one.small; q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; g.SetPositionAndRotation(p, Random.rotation); g.localScale = Vector3.one * r * 2; one.all.Add(new B { t = g, p = p, v = v, r = r, life = Random.Range(6, 13) + r * 40, seed = Random.value * 99 });
    }
    public static void Splat(Toucher t, Vector3 p, float r) { Ch.Spray(p, Vector3.down * .1f, r * 7 + .3f, 6 + (int)(r * 160), .009f, .35f, new Color(.86f, .95f, 1, .85f), true); Sfx.Play(t.ear, Meok.Tik, Mathf.Clamp01(.35f + r * 6) / (1 + .2f * Vector3.Distance(p, t.cam.transform.position)), Mathf.Lerp(1.5f, .6f, r / .1f)); }
    void Pop(B b) { Splat(t, b.p, b.r); if (b.t) Destroy(b.t.gameObject); all.Remove(b); }
    void Update()
    {
        if (!t) return; float dt = Mathf.Min(Time.deltaTime, .05f), T = Time.time; frame++; var wind = new Vector3(.11f * Mathf.Sin(T * .31f) + .05f, 0, .07f * Mathf.Cos(T * .23f)); var me_ = t.transform.position; for (int i = all.Count - 1; i >= 0; i--)
        {
            var b = all[i]; b.age += dt; var n = new Vector3(Mathf.PerlinNoise(b.seed, T * .5f) - .5f, Mathf.PerlinNoise(b.seed + 9, T * .45f) - .46f, Mathf.PerlinNoise(b.seed + 21, T * .5f) - .5f) * .40f; var goal = wind + n + Vector3.down * (.012f + b.r * .5f); b.v = Vector3.Lerp(b.v, goal, 1 - Mathf.Exp(-1.7f * dt)); b.p += b.v * dt; b.t.position = b.p;
            if (b.age > b.life) { Pop(b); continue; } if ((frame + i) % 3 == 0 && b.age > .12f && Physics.CheckSphere(b.p, b.r * .85f, ~(1 << 2), QueryTriggerInteraction.Ignore)) { Pop(b); continue; }
            if (b.age > .7f) { var d = b.p - me_; float h = d.y; d.y = 0; if ((b.p - me_ - Vector3.up * 1.10f).magnitude < .13f + b.r || h < 1 && h > 0 && d.magnitude < .13f + b.r) Pop(b); }
        }
        if ((look -= dt) > 0 || all.Count < 2 || on.Count >= 3) return; look = .35f; foreach (var a in FindObjectsByType<Acting>(FindObjectsSortMode.None)) { if (a == me || a.transform == t.transform || !a.folk || on.Contains(a) || ChDan.taken.Contains(a) || t.cam.still) continue; var b = Next(a.transform.position, a.transform.position, 3.6f); if (b == null) continue; StartCoroutine(Chase(a)); break; }
    }
    B Next(Vector3 at, Vector3 home, float far) { B o = null; float best = far; foreach (var b in all) { if (b.by || b.age < .9f || b.p.y > 1.62f || b.p.y < .35f) continue; var d = b.p - at; d.y = 0; var h = b.p - home; h.y = 0; if (h.magnitude > 4 || d.magnitude > best) continue; best = d.magnitude; o = b; } return o; }
    IEnumerator Chase(Acting a)
    {
        on.Add(a); var T = a.transform; var home = T.position; float yaw = T.eulerAngles.y, s = 0, sp = 0; var back = a.Keep(); var f = a.folk; a.Off(); a.Face(2); int n = 0; bool host = Pocket.one && a == Pocket.one.him; void Mal(string ttae) { var m = Meok.Aemal(a, ttae); if (m != "") t.talk.Tell(a.Head, m, false, true); } if (Random.value < .7f) Mal("방울");
        while (s < 9 && !(host && t.cam.still))
        {
            var b = Next(T.position, home, 4.5f); if (b == null) { s += .1f; f.speed = 0; sp = 0; yield return new WaitForSeconds(.1f); if (s > 1.2f) break; continue; } b.by = a; float w = 0; bool hop = false; while (s < 9 && all.Contains(b) && !(host && t.cam.still))
            {
                float dt = Time.deltaTime; s += dt; var d = b.p - T.position; d.y = 0; float m = d.magnitude; var cr = t.cam.transform.right; cr.y = 0; cr.Normalize(); var g = b.p + cr * (Vector3.Dot(b.p - t.transform.position, cr) >= 0 ? .25f : -.25f) - T.position; g.y = 0; float gm = g.magnitude; var to = g.normalized;      // 방울 바깥쪽에 섬. 안 그러면 나랑 카메라 사이를 막음
                bool block = gm > .3f && Physics.Raycast(T.position + Vector3.up * .5f, to, .38f, ~(1 << 2), QueryTriggerInteraction.Ignore); var gap = t.transform.position - T.position; gap.y = 0; block |= gap.magnitude < .42f && Vector3.Dot(gap, to) > 0; sp = Mathf.MoveTowards(sp, block || gm < .04f ? 0 : Mathf.Clamp(gm * 4, .4f, 2.5f), 9 * dt); T.position += to * Mathf.Min(sp * dt, gm); f.speed = sp; var see = gm > .6f ? to : d; if (see.sqrMagnitude > .003f) T.rotation = Quaternion.RotateTowards(T.rotation, Quaternion.LookRotation(see), 560 * dt); a.See(b.p);
                bool near = m < .55f; w = Mathf.MoveTowards(w, near ? 1 : 0, dt * 6); a.reach = b.p + T.right * (.05f + b.r * .6f) * (2 - w); a.reach2 = b.p - T.right * (.05f + b.r * .6f) * (2 - w); a.reachW = a.reachW2 = w; if (near && !hop && b.p.y > 1.16f) { hop = true; StartCoroutine(Hop(f)); } if (block && s > 2 && m > .6f) break; if (near && w >= 1 && (a.Palm - b.p).magnitude < b.r + .11f) { n++; caught++; Sfx.Play(t.ear, "slap", .22f, 1.5f); Pop(b); if (n == 1 || n == 4) Mal("방울터뜨림"); break; } yield return null;
            }
            if (all.Contains(b)) b.by = null; for (float x = 0; x < .22f; x += Time.deltaTime) { a.reachW = a.reachW2 = Mathf.MoveTowards(a.reachW, 0, Time.deltaTime * 6); f.speed = sp = Mathf.MoveTowards(sp, 0, Time.deltaTime * 9); yield return null; }
        }
        a.reachW = a.reachW2 = a.lookW = 0; f.speed = 0; f.hop = 0; if (!(host && t.cam.still)) { yield return ChNol.Stroll(a, home, yaw, 1.4f); } a.Face(0); if (!(host && t.cam.still)) back(); on.Remove(a);
    }
    static IEnumerator Hop(FolkAnim f) { for (float x = 0; x < .36f; x += Time.deltaTime) { float u = x / .36f; f.hop = .15f * 4 * u * (1 - u); yield return null; } f.hop = 0; }
}
