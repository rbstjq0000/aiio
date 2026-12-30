using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 풀로 하는 짓. 민들레 불기, 토끼풀 반지, 사루비아 꿀 빨기, 아카시아 잎 떼기, 강아지풀 기어오르게 하기
public class Pul : Ch
{
    string kind; readonly List<Transform> bits = new List<Transform>(); static readonly Dictionary<string, string> say = new Dictionary<string, string> { ["mind"] = "민들레 불기", ["clov"] = "토끼풀 뜯기", ["salv"] = "사루비아 따기", ["aca"] = "아카시아 잎 떼기", ["fox"] = "강아지풀 뜯기" };
    public static void Lay(string kind, params Vector3[] at) { foreach (var p in at) { var far = Mathf.Abs(p.x) > Mathf.Abs(p.z) * 1.15f ? new Vector3(-Mathf.Sign(p.x), 0, 0) : new Vector3(0, 0, -Mathf.Sign(p.z)); var q = Put<Pul>(say[kind], p, p + far * .42f, .62f, .5f); q.kind = kind; } }
    void Start() { transform.rotation = Quaternion.identity; Random.InitState((int)(transform.position.x * 31 + transform.position.z * 77)); Grow(); Random.InitState(System.Environment.TickCount); }
    Transform Set_(string n, float x, float z, float k, float yaw, Transform up = null) { var q = Chu(n, up ? up : transform, k); q.localPosition = new Vector3(x, 0, z); q.localRotation = Quaternion.Euler(R(-5, 5), yaw, R(-5, 5)); return q; }
    void Grow()
    {
        foreach (Transform c in transform) Destroy(c.gameObject); bits.Clear(); if (kind == "mind") { for (int i = 0; i < 3; i++) { float x = (i - 1) * .16f + R(-.04f, .04f), z = R(-.08f, .08f); Set_("mindl", x, z, R(.9f, 1.3f), R(0, 360)); if (i == 1) Set_("mindf", x + .02f, z, 1.1f, R(0, 360)); } for (int i = 0; i < 4; i++) bits.Add(Set_("mind", (i - 1.5f) * .11f, R(-.07f, .09f), R(1.0f, 1.35f), R(0, 360))); }
        else if (kind == "clov") { for (int i = 0; i < 7; i++) Set_("clov", R(-.26f, .26f), R(-.16f, .16f), R(.9f, 1.25f), R(0, 360)); for (int i = 0; i < 6; i++) bits.Add(Set_("clovf", R(-.24f, .24f), R(-.14f, .14f), R(.9f, 1.3f), R(0, 360))); }
        else if (kind == "salv") for (int i = 0; i < 5; i++) { var p = Set_("salv", (i - 2) * .13f + R(-.03f, .03f), R(-.07f, .07f), R(1.4f, 1.8f), R(0, 360)); for (int k = 0; k < 16; k++) { var f = Chu("salf", p, 1.1f); f.localPosition = new Vector3(0, .105f + k * .0062f, 0); f.localRotation = Quaternion.Euler(0, k * 137, 0) * Quaternion.Euler(-16, 0, 0); bits.Add(f); } }
        else if (kind == "aca") { for (int i = 0; i < 5; i++) { var a = Aca(transform, 15); a.localPosition = new Vector3((i - 2) * .12f, R(.0f, .08f), R(-.08f, .06f)); a.localRotation = Quaternion.Euler(R(10, 35), R(-60, 60), R(-25, 25)); a.localScale = Vector3.one * R(1.4f, 1.8f); } }
        else for (int i = 0; i < 15; i++) { var f = Set_("fox", R(-.24f, .24f), R(-.12f, .12f), R(1.1f, 1.7f), R(0, 360)); if (i < 6) bits.Add(f); }
    }
    Transform Aca(Transform up, int n) { var s = Chu("aca", up); for (int i = 0; i < n; i++) { var l = Chu("acal", s); bool tip = i == n - 1; l.localPosition = new Vector3(0, tip ? .198f : .045f + i / 2 * .0225f, 0); l.localRotation = tip ? Quaternion.identity : Quaternion.Euler(0, 0, i % 2 == 0 ? -66 : 66); l.name = "잎"; } return s; }
    protected override IEnumerator Do() { if (bits.Count == 0 && kind != "aca") { Say("아까 내가 다 뜯었지."); Grow(); yield return W(.6f); yield break; } Shot(T.position + T.forward * .16f + Vector3.up * .60f, 1.75f, .10f, .32f, 40); yield return kind switch { "mind" => Blow(), "clov" => Ring(), "salv" => Honey(), "aca" => Leaves(), _ => Fox() }; Unshot(); }
    // 딴 다음에는 화면 쪽으로 돌아서서 함. 등에 가려서 안 보이지 않게
    IEnumerator Show_() { var d = t.cam.shot.position - T.position; yield return Spin(Mathf.Clamp(Mathf.DeltaAngle(T.eulerAngles.y, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg), -90, 90) * .62f); d.y = 0; var e = T.position + Vector3.up * .90f; var q = e + d.normalized * 1.45f + Vector3.up * .22f; t.cam.shot = new Pose(q, Quaternion.LookRotation(e - q)); }
    // 허리 숙여 하나 뜯어서 손에 쥠
    IEnumerator Pick_(Transform q, Vector3 at, Quaternion r, float k = 1) { me.Go(Acting.Pick, 3); yield return Hand(q.position + Vector3.up * .05f, .38f); Snd("tok", .22f, 1.9f); var s = q.lossyScale.x * k; q.SetParent(b.palm, true); q.localPosition = at; q.localRotation = r; q.localScale = Vector3.one * s; me.Off(); yield return Drop(.35f); }
    void Hold(Vector3 at, float w = 1, float roll = 0) { var g = b.grip[0]; g.w = w; g.ext = .04f; g.spread = .8f; g.roll = roll; g.at = at; } Vector3 Me(float x, float y, float z) => T.TransformPoint(new Vector3(x, y, z)); static readonly Quaternion Up = Quaternion.identity;

    IEnumerator Blow()
    {
        var q = bits[0]; bits.RemoveAt(0); yield return Pick_(q, new Vector3(0, -.03f, .02f), Up); yield return Show_(); t.talk.Hint("왼쪽 단추 꾹", "불기"); float w = 0; yield return Over(.4f, u => Hold(b.Mouth + T.rotation * new Vector3(.02f, -.22f, .16f), Ease(u))); float s = 0, air = 0, left = 1; var mf = q.GetComponent<MeshFilter>(); var full = mf.sharedMesh; float shown = 1; int blows = 0; bool was = false, first = true;
        while (left > .02f && s < 14)
        {
            yield return null; s += dt; Hold(b.Mouth + T.rotation * new Vector3(.02f, -.22f, .16f)); bool on = Pad.Hit && s > .15f || Robot && s > .8f && air < 1.4f; if (on && !was) { blows++; air = 0; Snd("blow", .5f, 1.2f); } was = on; if (on) { air += dt; b.lean = Mathf.Lerp(b.lean, 6, dt * 8); float go = dt * 1.05f * Mathf.Clamp01(air * 3); left -= go; var head = q.TransformPoint(new Vector3(0, .127f, 0)); int n = Mathf.CeilToInt(go * 70); for (int i = 0; i < n; i++) Seed(head, T.forward * R(.5f, 1.5f) + Vector3.up * R(.05f, .6f)); if (air > 1.5f) { was = false; air = 0; left = Mathf.Max(left, 0); } } if (s > .5f && Pad.Back) break; if (shown - left > .12f) { shown = left; float k = left; mf.sharedMesh = Stuff.Cut(full, p => p.y < .122f || (Mathf.Abs(Mathf.Sin(p.x * 9000 + p.z * 5000)) < k)); }
        }
        mf.sharedMesh = Stuff.Cut(full, p => p.y < .124f); yield return W(.5f); if (blows <= 1) Say("한 번에 다 날렸으니까 소원 빌어야지."); else Say("퉤, 입에 들어갔어.", "저거 귀에 들어가면 안 들린댔는데."); yield return W(.8f); yield return Over(.3f, u => b.grip[0].w = 1 - u); Destroy(q.gameObject); w = 0;
    }
    static ParticleSystem seeds; static void Seed(Vector3 p, Vector3 v)
    {
        if (!seeds) { seeds = new GameObject("홀씨").AddComponent<ParticleSystem>(); seeds.Stop(); var m = seeds.main; m.playOnAwake = false; m.loop = false; m.simulationSpace = ParticleSystemSimulationSpace.World; m.gravityModifier = .012f; var e = seeds.emission; e.enabled = false; var sh = seeds.shape; sh.enabled = false; var l = seeds.limitVelocityOverLifetime; l.enabled = true; l.limit = .35f; l.dampen = .06f; var n = seeds.noise; n.enabled = true; n.strength = .28f; n.frequency = .6f; seeds.GetComponent<ParticleSystemRenderer>().sharedMaterial = Stuff.One.puffMat; }
        seeds.Emit(new ParticleSystem.EmitParams { position = p + Random.insideUnitSphere * .012f, velocity = v, startSize = R(.010f, .017f), startLifetime = R(4, 8), startColor = new Color(1, 1, .97f, .95f) }, 1);
    }

    // 토끼풀. 꽃을 뜯어 손가락에 묶음. 가끔 네 잎이 나옴
    IEnumerator Ring()
    {
        var q = bits[0]; bits.RemoveAt(0); me.Go(Kneel, 4); yield return W(.3f); float s = 0; Vector3 a = me.Palm; yield return Over(1.4f, u => { me.reach = transform.position + new Vector3(Mathf.Sin(u * 9) * .16f, .07f, Mathf.Cos(u * 7) * .07f); me.reachW = Mathf.Min(1, u * 4); if ((int)(u * 6) != (int)(s * 6)) Snd("sarak", .22f, 1.3f); s = u; }); if (Random.value < .14f) { Say("어, 네 잎! 이거 책에 끼워 놔야지."); yield return W(1.2f); } else if (Random.value < .5f) { Say("다 세 잎이네."); yield return W(.7f); }
        yield return Hand(q.position + Vector3.up * .06f, .25f); Snd("tok", .22f, 1.9f); var k = q.lossyScale.x; q.SetParent(b.palm, true); q.localPosition = new Vector3(0, -.02f, .02f); q.localRotation = Quaternion.identity; q.localScale = Vector3.one * k; me.Off(); yield return Drop(.35f); yield return Show_(); yield return Over(.3f, u => Both(Ease(u))); void Both(float w) { Hold(Me(.05f, .86f, .24f), w); var l = b.grip[1]; l.w = w; l.ext = .04f; l.spread = .8f; l.at = Me(-.03f, .85f, .25f); } yield return Over(1.1f, u => { Both(1); b.grip[0].at += T.right * Mathf.Sin(u * 22) * .015f; q.localRotation = Quaternion.Euler(u * 260, 0, 0); q.localScale = new Vector3(k, k * (1 - .75f * u), k); }); Snd("ting", .3f, 1.5f);
        q.localScale = Vector3.one * k * .8f; q.GetComponent<MeshFilter>().sharedMesh = Stuff.Cut(q.GetComponent<MeshFilter>().sharedMesh, p => p.y > .070f); q.localPosition = new Vector3(.0f, -.058f, .035f); q.localRotation = Quaternion.identity; t.MeHan("엄마 갖다줘야지."); yield return Over(1.3f, u => { Hold(Me(.10f, .90f, .27f), 1); b.grip[1].w = 1 - Mathf.Min(1, u * 3); }); yield return Over(.3f, u => b.grip[0].w = 1 - u); Destroy(q.gameObject, 25);
    }
    // 꽁무니에서 꿀이 나옴. 몇 개든 계속 뽑아 먹음
    IEnumerator Honey()
    {
        t.talk.Hint("왼쪽 단추", "하나 더", "E", "그만"); int n = 0; string[] A = { "달다!", "이건 꿀 없다.", "개미 나왔어, 퉤퉤.", "하나만 더." }; while (bits.Count > 0)
        {
            var q = bits[bits.Count - 1]; bits.RemoveAt(bits.Count - 1); me.Go(Acting.Pick, 3.4f); yield return Hand(q.position, .3f); Snd("tok", .2f, 2.2f); q.SetParent(b.palm, true); q.localPosition = new Vector3(0, .03f, .03f); q.localRotation = Quaternion.Euler(0, 180, 0); me.Off(); yield return Drop(.25f); yield return Over(.25f, u => Hold(b.Mouth + T.rotation * new Vector3(.02f, -.045f, .055f), Ease(u))); Snd("jjuk", .45f, 1.7f); yield return W(.35f); n++; if (n == 1 || Random.value < .4f) Say(A[n == 1 ? 0 : Random.Range(1, 4)]); q.SetParent(null); var v = T.forward * .5f + Vector3.up * .5f; StartCoroutine(Fall(q, v)); yield return Over(.2f, u => b.grip[0].w = 1 - u); float s = 0; bool more = false; while (s < 2.5f) { yield return null; s += dt; if (Pad.Click || Robot && n < 3 && s > .3f) { more = true; break; } if (Pad.Use || Pad.Back || Pad.Move.sqrMagnitude > .3f) break; } if (!more) break;
        }
        word = "사루비아 따기";
    }
    static IEnumerator Fall(Transform q, Vector3 v) { float s = 0; while (s < 1.2f && q.position.y > .01f) { yield return null; s += dt; v.y -= 5 * dt; q.position += v * dt; q.Rotate(300 * dt, 100 * dt, 0); } Destroy(q.gameObject, 6); }
    // 잎을 하나씩 떼면서 점치기
    IEnumerator Leaves()
    {
        int n = Random.Range(5, 8) * 2 + Random.Range(0, 2); var s0 = Aca(transform, n); s0.position = transform.position + Vector3.up * .3f; s0.localScale = Vector3.one * 1.5f; yield return Hand(s0.position, .3f); Snd("tok", .3f, 1.5f); s0.SetParent(b.palm, true); s0.localPosition = new Vector3(0, -.02f, .02f); s0.localRotation = Quaternion.identity; me.Off(); yield return Drop(.3f); yield return Show_(); t.talk.Hint("왼쪽 단추", "한 장 떼기", "E", "버리기"); var l = new List<Transform>(); foreach (Transform c in s0) l.Add(c); float w = 0, auto = .5f; int k = 0; float s = 0; string[] A = { "좋아한다.", "안 좋아한다." }; bool quit = false;
        while (l.Count > 0) { yield return null; s += dt; w = Mathf.MoveTowards(w, 1, dt * 4); Hold(Me(.07f, .84f, .24f), w); var g = b.grip[1]; g.w = w; g.ext = .04f; g.spread = .8f; var leaf = l[0]; g.at = Vector3.Lerp(g.at == Vector3.zero ? Me(-.1f, .8f, .2f) : g.at, leaf.position + T.right * -.03f, 1 - Mathf.Exp(-14 * dt)); auto -= dt; if ((Pad.Click || Robot && auto < 0) && w >= 1) { auto = .28f; l.RemoveAt(0); leaf.SetParent(null, true); Snd("tok", .25f, 2.1f + k * .03f); StartCoroutine(Fall(leaf, T.rotation * new Vector3(R(-.4f, 0), .7f, .4f))); Say(A[k % 2]); k++; } if (s > .5f && (Pad.Use || Pad.Back)) { quit = true; break; } }
        yield return W(.5f); if (!quit) Say(k % 2 == 1 ? new[] { "히히.", "진짜?" } : new[] { "에이, 다시.", "이거 안 맞아." }); s0.SetParent(null); StartCoroutine(Fall(s0, T.forward * .7f + Vector3.up * .6f)); yield return Over(.3f, u => b.grip[0].w = b.grip[1].w = 1 - u); yield return W(.4f);
    }
    // 주먹에 거꾸로 쥐고 살살 쥐었다 폈다 하면 송충이처럼 기어 올라옴. 친구가 옆에 있으면 간지럽힘
    IEnumerator Fox()
    {
        var q = bits[0]; bits.RemoveAt(0); yield return Pick_(q, new Vector3(0, -.03f, .02f), Up, .9f); var pal = ChNol.Pal(T.position, 3.2f); if (pal) { Unshot(); var d = pal.transform.position - T.position; d.y = 0; T.rotation = Quaternion.LookRotation(d); yield return t.Go(pal.transform.position - d.normalized * .55f, T.eulerAngles.y); float s = 0; bool hit = false; while (s < 2.2f) { yield return null; s += dt; Hold(Head(pal.folk).position + pal.transform.right * .02f - T.forward * .24f + Vector3.up * (.0f + .02f * Mathf.Sin(s * 18)), Mathf.Min(1, s * 4)); q.localRotation = Quaternion.Euler(Mathf.Sin(s * 18) * 12 + 50, 0, 0); if (s > .8f && !hit) { hit = true; pal.Kick(4, 3); Tell(pal.folk, pal.name switch { "hyun" => new[] { "송충이는 원래 더 까만데." }, "eun" => new[] { "뭐야, 벌레지? 떼 줘!" }, "bora" => new[] { "누가 만졌어! 나와!" }, "dong" => new[] { "어…… 간지러워……" }, _ => new[] { "꺅! 오빠, 벌레!" } }); Snd("rustle", .2f, 1.6f); } } Say("속았지."); yield return W(.5f); }
        else { yield return Show_(); t.talk.Hint("왼쪽 단추", "살살 쥐기", "E", "버리기"); float x = 0, sq = 0, s = 0, auto = .4f; bool told = false; q.localRotation = Quaternion.identity; while (x < 1) { yield return null; s += dt; auto -= dt; Hold(Me(.06f, .86f, .25f), Mathf.Min(1, s * 4)); if ((Pad.Click || Robot && auto < 0) && sq <= 0) { auto = .25f; sq = 1; x += .09f; Snd("rustle", .12f, 1.9f); } sq = Mathf.MoveTowards(sq, 0, dt * 6); q.localPosition = new Vector3(0, -.205f * .9f + x * .15f + .006f * sq, .02f); if (x > .4f && !told) { told = true; } if (s > .4f && (Pad.Use || Pad.Back)) break; } if (x >= 1) { Snd("tok", .2f, 1.5f); t.MeHan("으, 나 송충이 못 만지는데."); } yield return W(.7f); }
        q.SetParent(null); StartCoroutine(Fall(q, T.forward * .8f + Vector3.up * .8f)); yield return Over(.3f, u => b.grip[0].w = 1 - u);
    }
}

// 벌레. 공벌레는 건드리면 몸을 말고, 개미는 부스러기를 물고 감. 무당벌레는 손가락을 타고 올라가 날아감
public class Beolle : Ch
{
    string kind; class Bug { public Transform t, ball; public Vector2 p; public float yaw, sp, curl, turn, along; public bool back; } readonly List<Bug> l = new List<Bug>(); Mesh open, shut; float near2; Vector2 crumb = new Vector2(9, 9); Transform bread; int left;
    public static void Lay(string kind, Vector3 at) { var d = new Vector3(-Mathf.Sign(at.x) * .1f, 0, -Mathf.Sign(at.z)).normalized; var q = Put<Beolle>(kind == "bug" ? "공벌레 건드리기" : kind == "ant" ? "개미 구경" : "무당벌레 잡기", at, at + d * .5f, .6f, .35f); q.kind = kind; }
    void Start()
    {
        transform.rotation = Quaternion.identity; if (kind == "bug") { for (int i = 0; i < 2; i++) { var r = Lump(new Color32(126, 118, 106, 255), new Vector3(R(.12f, .2f), .07f, R(.1f, .14f)), false, .1f, transform); r.localPosition = new Vector3(i * .16f - .1f, .015f, .15f); r.localRotation = Quaternion.Euler(R(-6, 6), R(0, 90), 0); } for (int i = 0; i < 6; i++) l.Add(New("bug0", R(1.2f, 1.6f), "bug1")); }
        else if (kind == "ant") { for (int i = 0; i < 26; i++) { var a = New("ant", 1.5f); a.along = i / 26f; a.back = i % 2 == 0; l.Add(a); } var h = Lump(new Color32(70, 52, 36, 255), new Vector3(.09f, .012f, .08f), false, 0, transform); h.localPosition = new Vector3(-.30f, .0f, -.10f); var e = Lump(new Color32(20, 14, 10, 255), new Vector3(.018f, .013f, .016f), false, 0, transform); e.localPosition = new Vector3(-.30f, .003f, -.10f); }
        else { for (int i = 0; i < 9; i++) { var g = Chu("clov", transform, R(1.2f, 1.7f)); g.localPosition = new Vector3(R(-.2f, .2f), 0, R(-.1f, .1f)); g.localRotation = Quaternion.Euler(0, R(0, 360), 0); } var m = New("mudang", 1.7f); m.p = Vector2.zero; l.Add(m); }
        Bug New(string n, float k, string b2 = null) { var g = new Bug { t = Chu(n, transform, k), p = new Vector2(R(-.14f, .14f), R(-.08f, .10f)), yaw = R(0, 360), sp = R(.010f, .018f) }; if (b2 != null) { g.ball = Chu(b2, transform, k); g.ball.gameObject.SetActive(false); } return g; }
    }
    static Vector2 Trail(float u, float s) => Vector2.Lerp(new Vector2(-.30f, -.10f), new Vector2(.26f, .12f), u) + new Vector2(.018f * Mathf.Sin(u * 14 + s), .045f * Mathf.Sin(u * 6.5f)) ;
    void Update()
    {
        if (!Chueok.boy) return; near2 = (Chueok.boy.transform.position - transform.position).sqrMagnitude; if (near2 > 40) return; float s = Time.time; foreach (var b in l)
        {
            if (kind == "ant")
            {
                b.along += (b.back ? -1 : 1) * dt * .085f; if (b.along > 1) { b.along = 1; b.back = true; if (bread && left > 0 && b.ball == null) { b.ball = Lump(new Color32(226, 176, 104, 255), Vector3.one * .0045f, false, .1f, b.t); b.ball.localPosition = new Vector3(0, .0026f, .0038f); left--; bread.localScale = Vector3.one * Mathf.Max(.001f, .024f * left / 14f); } } if (b.along < 0) { b.along = 0; b.back = false; if (b.ball) Destroy(b.ball.gameObject); b.ball = null; } var p = Trail(b.along, b.back ? .5f : 0); var q = Trail(b.along + (b.back ? -.02f : .02f), b.back ? .5f : 0); b.t.localPosition = new Vector3(p.x, .001f, p.y); var d = q - p; b.t.localRotation = Quaternion.LookRotation(new Vector3(d.x, 0, d.y)); continue;
            }
            if (kind == "mudang") { if (!mine) { b.t.localPosition = new Vector3(.02f * Mathf.Sin(s * .3f), .075f, .02f * Mathf.Cos(s * .3f)); b.t.localRotation = Quaternion.Euler(0, s * 17 % 360, 0); } continue; }
            if (b.curl > 0) { b.curl -= dt; if (b.curl <= 0) { b.t.gameObject.SetActive(true); b.ball.gameObject.SetActive(false); } b.ball.localPosition = new Vector3(b.p.x, 0, b.p.y); continue; } b.turn -= dt; if (b.turn < 0) { b.turn = R(.5f, 2); b.sp = Random.value < .25f ? 0 : R(.012f, .024f); } b.yaw += Mathf.Sin(s * 1.3f + b.sp * 900) * 60 * dt; if (b.p.magnitude > .2f) b.yaw = Mathf.MoveTowardsAngle(b.yaw, Mathf.Atan2(-b.p.x, -b.p.y) * Mathf.Rad2Deg, 160 * dt); var v = new Vector2(Mathf.Sin(b.yaw * Mathf.Deg2Rad), Mathf.Cos(b.yaw * Mathf.Deg2Rad)) * b.sp; b.p += v * dt; b.t.localPosition = new Vector3(b.p.x, 0, b.p.y); b.t.localRotation = Quaternion.Euler(0, b.yaw, 0);
        }
    }
    protected override IEnumerator Do()
    {
        var home = T.position; yield return Squat_(transform.position, .36f); yield return W(.2f); var c = transform.position; Shot(c + Vector3.up * (kind == "mudang" ? .06f : .0f), kind == "ant" ? -.30f : -.34f, .30f, kind == "ant" ? .50f : .42f, kind == "ant" ? 46 : 38); yield return W(.45f); yield return kind == "bug" ? Bugs(c) : kind == "ant" ? Ants(c) : Ladybug(c); t.cam.shooting = false; t.talk.low = false; yield return Drop(.2f); me.Off(); yield return W(.25f);
    }
    IEnumerator Bugs(Vector3 c)
    {
        Momjit.Poke(me);
        t.talk.Hint("마우스", "손가락 옮기기", "왼쪽 단추", "톡 건드리기", "E", "그만"); Vector2 cur = new Vector2(0, .08f); float s = 0, auto = .8f; int n = 0; me.reachW = 1; Transform tip = null; while (true)
        {
            yield return null; s += dt; var fl = Drag(c + new Vector3(cur.x, .02f, cur.y), Vector3.up) + Flat(Pad.Move * .16f * dt); cur += new Vector2(fl.x, fl.z); auto -= dt; bool hit = Pad.Click; if (Robot && auto < 0) { auto = .9f; var q = l.Find(x => x.curl <= 0); if (q != null) { cur = q.p; hit = true; } } cur = Vector2.ClampMagnitude(cur, .24f); var at = c + new Vector3(cur.x, hit ? .012f : .045f, cur.y); me.reach = at;
            if (!tip) { tip = Lump(new Color32(40, 30, 24, 255), new Vector3(.012f, .0015f, .012f), false, 0, transform); } tip.position = c + new Vector3(cur.x, .001f, cur.y); if (hit) { Bug best = null; float bd = .026f; foreach (var q in l) { float e = (q.p - cur).magnitude; if (q.curl <= 0 && e < bd) { bd = e; best = q; } } Snd("tok", .12f, 2.4f); if (best != null) { best.curl = R(3.5f, 7); best.t.gameObject.SetActive(false); best.ball.gameObject.SetActive(true); n++; Snd("tok", .2f, 3f); var from = best.p; var dir = (best.p - cur).normalized * R(.02f, .06f); StartCoroutine(Over(.4f, u => { best.p = from + dir * Ease(u); best.ball.localRotation = Quaternion.Euler(u * 400, 0, 0); })); if (n == 1) t.MeHan("얘는 다리가 몇 개야."); else if (l.TrueForAll(q => q.curl > 0)) Say("다 자는 척한다."); } } if (Out(s, 6)) break;
        }
        if (tip) Destroy(tip.gameObject);
    }
    IEnumerator Ants(Vector3 c)
    {
        t.talk.Hint("왼쪽 단추", "부스러기 주기", "E", "그만"); float s = 0; int gave = 0; while (true) { yield return null; s += dt; if ((Pad.Click || Robot && gave == 0 && s > .6f) && left <= 0) { gave++; var to = c + new Vector3(Trail(1, 0).x, .012f, Trail(1, 0).y); yield return Hand(to + Vector3.up * .06f, .35f); if (!bread) { bread = Lump(new Color32(222, 170, 96, 255), Vector3.one * .024f, false, .1f, transform); } bread.position = to; bread.localScale = Vector3.one * .024f; left = 14; Snd("tok", .12f, 1.8f); yield return Drop(.3f); s = Mathf.Min(s, 1); } if (gave == 1 && s > 3.2f) { gave++; t.MeHan("저거 여왕개미 갖다주는 건가."); } if (Out(s, 6.5f)) break; }
    }
    IEnumerator Ladybug(Vector3 c)
    {
        var q = l[0]; var from = q.t.position; yield return Hand(from + new Vector3(0, -.02f, 0) - T.forward * .04f, .4f); Snd("tok", .1f, 2); q.t.SetParent(b.palm, true); q.t.localRotation = Quaternion.identity; me.Off(); me.Go(Kneel, 4); var top = T.TransformPoint(new Vector3(.09f, .50f, .27f)); var a = me.Palm; me.reachW = 1; Shot(top + Vector3.up * .07f, -.26f, .46f, .12f, 40); yield return Over(.6f, u => { me.reach = Vector3.Lerp(a, top, Ease(u)); q.t.localPosition = new Vector3(.0f, .030f, -.03f); }); t.MeHan("무당벌레 오줌 싸면 냄새 난댔는데."); yield return Over(2.0f, u => { me.reach = top; q.t.localPosition = new Vector3(.004f * Mathf.Sin(u * 20), .030f + .01f * u, -.03f + .085f * u); }); q.t.SetParent(null, true); Snd("flap", .15f, 2.2f); Say("어, 벌써 가?"); var v = new Vector3(.2f, .5f, 0); yield return Over(1.4f, u => { v += new Vector3(Mathf.Sin(u * 17) * 2, 1.1f, Mathf.Cos(u * 13) * 2) * dt; q.t.position += v * dt; q.t.Rotate(0, 500 * dt, 0); }); q.t.SetParent(transform, false); q.t.localPosition = new Vector3(0, .075f, 0); 
    }
}
