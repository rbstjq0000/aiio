using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 덕배랑 딱지치기. 규칙은 Rule, 몸짓은 Acting, 카메라는 DdakCam이 맡고 여기는 차례대로 굴리면서 서로 이어 줌
// 자리는 전부 판(stage) 기준: x 나에서 덕배 쪽, y 위, z 가게 쪽. 0이 나, 1이 덕배
// 종이 딱지는 판쓸이(PanSseuri.cs)로 하고, 여기 있는 한 장씩 거는 옛 놀이는 문방구 고무 딱지만 씀
// 고무 딱지를 칠 때는 내 눈으로 봄. 누른 채 마우스를 당기면 딱지 든 손이 올라가고, 앞으로 탁 밀면 내려침(Mine)
public partial class Ddak : Thing
{
    public Transform stage, basin, granny; public Acting me, him; public DdakCam cam; public FollowCam walkCam; public Material cardMat, sheetMat, ringMat, puffMat, coinMat; public bool rubber; public Mesh[] shapes; public float[] floor; public AudioSource ear, mouth0, mouth1, song; public Talk talk; public Hud hud; public Son son; bool fp; [HideInInspector] public bool wound; [HideInInspector] public float draw;
    public const int Grid = 41; public const float Span = .6f, Stand = .62f;
    [HideInInspector] public Rule rule; public readonly Seat[] seat = new Seat[2]; public string phase = "";
    readonly Dictionary<int, Ttakji> card = new Dictionary<int, Ttakji>(); readonly List<Card> deck = new List<Card>(); int kings; Acting Body(int w) => w == 0 ? me : him;
    bool on, hitNow, hitWas, met; float pace = 1; Coroutine play; readonly float[] step = new float[2], stepTo = new float[2], stepV = new float[2], stepSec = { .2f, .2f }, baseY = new float[2]; float songVol;
    Ring ring; Puffs puffs; Ttakji idle;
    // 노는 자리. spot은 둘이 마주 선 가운데로 딱지를 따라감. stray는 뭘 집으러 잠깐 나간 만큼, pile은 딱지 더미를 쌓아 둔 데
    [System.NonSerialized] public Vector2 spot; readonly Vector2[] stray = new Vector2[2], pos = new Vector2[2], posV = new Vector2[2], pile = new Vector2[2];
    void Home() { spot = stray[0] = stray[1] = pile[0] = pile[1] = Vector2.zero; }
    void Place(int i, float sec) { step[i] = Mathf.SmoothDamp(step[i], stepTo[i], ref stepV[i], stepSec[i]); pos[i] = Vector2.SmoothDamp(pos[i], spot + stray[i], ref posV[i], sec); var f = new Vector2((i == 0 ? -1 : 1) * (Stand - step[i]) + pos[i].x, pos[i].y); if (i == 0 && basin) { var d = On(basin.position); if ((f - d).magnitude < .45f) f = d + (f - d).normalized * .45f; }   // 대야는 안 밟음
        var p = stage.TransformPoint(new Vector3(f.x, 0, f.y)); p.y = baseY[i]; Body(i).transform.position = p; }

    public override Vector3 Mark => Here ? him.Head.position + Vector3.up * .46f : stage.position + Vector3.up * .45f;
    public override float Far(Vector3 who) { var p = stage.InverseTransformPoint(who); return Mathf.Max(0, new Vector2(p.x + .1f, p.z).magnitude - .5f); }

    public float Floor(float x, float z)
    {
        x = Mathf.Clamp((x + Span) / (2 * Span) * (Grid - 1), 0, Grid - 1.001f); z = Mathf.Clamp((z + Span) / (2 * Span) * (Grid - 1), 0, Grid - 1.001f); int i = (int)x, j = (int)z; float u = x - i, w = z - j; float F(int a, int b) => floor[b * Grid + a];
        return Mathf.Lerp(Mathf.Lerp(F(i, j), F(i + 1, j), u), Mathf.Lerp(F(i, j + 1), F(i + 1, j + 1), u), w);
    }
    Vector3 At(Vector2 p, float y = 0) => stage.TransformPoint(new Vector3(p.x, y + Floor(p.x, p.y), p.y));

    // 문방구 앞에서는 덕배가 팽이판 쪽에 있다가 부르면 걸어옴
    Vector3 HisSpot => stage.TransformPoint(new Vector3(Stand, 0, 0)); bool Here { get { if (on) return true; var d = him.transform.position - HisSpot; d.y = 0; return d.sqrMagnitude < .01f + (phase == "" ? pos[1].sqrMagnitude * 1.2f : 0); } }
    bool coming; IEnumerator Over() { coming = true; yield return Duel.Over(him, HisSpot, stage.eulerAngles.y - 90, Acting.Squat); coming = false; }

    void Start()
    {
        old = granny.gameObject.AddComponent<AudioSource>(); old.playOnAwake = false; old.spatialBlend = mouth1.spatialBlend; old.volume = mouth1.volume; old.minDistance = mouth1.minDistance * 1.6f; old.maxDistance = mouth1.maxDistance; old.rolloffMode = mouth1.rolloffMode;
        ring = new Ring(stage, ringMat, Floor); puffs = new Puffs(stage, puffMat); cam.enabled = false; baseY[1] = him.transform.position.y; if (!rubber) { him.Snap(Acting.Squat); him.Face(0); } me.Step += () => { if (on) Snd("step", .30f, Random.Range(.9f, 1.15f)); }; him.Step += () => { if (on) Snd("step", .24f, Random.Range(.8f, 1.0f)); };
        Card Mine(int p, int h) => rubber ? new Card(p + 6, 0) { hue = h } : new Card(p); idle = Ttakji.Make(this, Mine(4, 6), shapes[Mine(4, 0).paper], cardMat); idle.Hold(him.folk.palm); for (int i = 0; i < 3; i++) { var k = Mine(new[] { 0, 3, 5 }[i], new[] { 1, 2, 5 }[i]); var t = Ttakji.Make(this, k, shapes[k.paper], cardMat); Heap(1, i, out var p, out var q); t.ToStage(); t.transform.localPosition = p; t.transform.localRotation = q; stack.Add(t); }
    }
    readonly List<Ttakji> stack = new List<Ttakji>();   // 놀기 전에 덕배 앞에 쌓여 있는 것

    void Update()
    {
        if (saeng) { Sae(); return; } hitWas = hitNow; hitNow = Pad.Hit;
        if (talk && hud) { talk.part = on ? hud.Wide : 0; talk.left = hud.Row(0); talk.right = hud.Row(1); } if (!(on && phase.EndsWith("겨누기") && (seat[0].hold > 0 || seat[1].hold > 0))) for (int i = 0; i < 2; i++) air[i] = Mathf.MoveTowards(air[i], on && Talking(i) ? 1 : 0, Real.Dt * 2.2f);
        if (!on) { if (!Here || rubber && phase != "") { foreach (var s in stack) if (s) s.gameObject.SetActive(false); if (idle) idle.gameObject.SetActive(false); return; } if (!idle.gameObject.activeSelf) { idle.gameObject.SetActive(true); idle.Hold(him.folk.palm); foreach (var s in stack) s.gameObject.SetActive(true); } if (pos[1].sqrMagnitude > 1e-7f || Mathf.Abs(step[1]) > 1e-4f) Place(1, .25f); var h = me.Head.position; bool near = (h - him.Head.position).sqrMagnitude < 9; him.See(near ? h : stage.TransformPoint(new Vector3(.1f, 0, 0)), 1); return; }
        if (!Pad.mute) Time.timeScale = pace; Place(0, .15f); Place(1, .19f); cam.off = new Vector3(spot.x, 0, spot.y);
        Keep();
        if (song) song.volume = Mathf.MoveTowards(song.volume, songVol * .45f, Real.Dt * .3f);
    }

    // 화면에 꼭 나와야 하는 것들. 카메라가 이걸 보고 알아서 비키고 물러남
    readonly float[] air = new float[2];   // 말하는 동안 머리 위에 말풍선 자리를 비움
    bool fan, zoom, swap; int eyeA = -1, eyeB = -1;
    // ── 내 눈 ──
    void Eye(bool on) { if (fp == on) return; fp = on; if (on) { son.Size(1.1f);  } Son.View(me, cam, on, son); if (on) cam.Cut(); else if (held[0] >= 0 && card.TryGetValue(held[0], out var c) && c) c.Hold(me.folk.palm); }
    Vector3 Wd(Vector3 v) => stage.TransformDirection(v);
    // 큰 손으로 딱지 윗면을 잡음. 엄지는 밑으로
    void Pinch(Ttakji t, Vector3 p, Quaternion q) { t.transform.localPosition = p; t.transform.localRotation = q; float h = t.card.Half; son.bend = 14; son.Put(stage.TransformPoint(p + q * new Vector3(-h * .30f, t.card.Thick * .5f + .004f, -h * .25f)), Wd(q * new Vector3(1, 0, .22f)), Son.Pinch, -8, 12, Son.Pinch); }
    // 친 뒤 손은 오른쪽 아래로 뺌. 화면이 바닥으로 내려갈 때 눈앞을 지나가지 않게
    IEnumerator Drop_(Vector3 p, Quaternion q, float mem = 0) { /* 멈칫하는 동안은 바닥을 누른 채로. 맞자마자 손이 물러나면 힘이 빠져 보임 */ for (float t = 0; t < mem; t += Real.Dt) { if (!fp) yield break; son.Put(stage.TransformPoint(p + new Vector3(-.03f, .004f, -.02f)), Wd(q * new Vector3(1, 0, .22f)), Son.Pose.Mix(Son.Pinch, Son.Flat, .5f + .5f * Mathf.Clamp01(t / .03f)), -8, 12, Son.Pinch); yield return null; } var out_ = stage.InverseTransformDirection(cam.transform.right * .30f - cam.transform.up * .16f); for (float t = 0; t < .24f; t += Real.Dt) { if (!fp) yield break; float u = Mathf.Clamp01(t / .05f), o = Mathf.SmoothStep(0, 1, (t - .05f) / .19f); son.Put(stage.TransformPoint(p + new Vector3(-.03f, .012f + .03f * u, -.02f) + out_ * o), Wd(q * new Vector3(1, 0, .22f)), Son.Pose.Mix(Son.Pinch, Son.Flat, u), -8, 12, Son.Pinch); if (son.Far < .24f) break; yield return null; } son.Hide(); }

    void Keep()
    {
        var k = cam.keep; k.Clear(); if (fp) return; if (phase == "" || phase == "걸어감") return; var r = cam.transform.right; var up = Vector3.up; const float Low = .52f;      // Low는 아래쪽 이름표랑 안내 글에 안 가리는 데
        void Add(Vector3 p, float w = .92f) => k.Add(new Vector4(p.x, p.y, p.z, w));
        void Dot(Vector3 p, float q, float w = .92f) { Add(p + r * q, w); Add(p - r * q, w); Add(p + up * q * .4f, w); Add(p - up * q * .4f, w); }
        void Flat(float x, float z, float a, float b) { for (int i = 0; i < 4; i++) Add(stage.TransformPoint(new Vector3(x + (i % 2 * 2 - 1) * a, 0, z + (i / 2 * 2 - 1) * b)), Low); }
        void Who(int w, bool hand) { var b = Body(w); var h = b.Head.position; Add(h + up * (.29f + .30f * Mathf.SmoothStep(0, 1, air[w]))); Add(h + r * .16f + up * .1f); Add(h - r * .16f + up * .1f); var g = b.transform.position + up * .34f; Add(g + r * .17f); Add(g - r * .17f); if (hand) Dot(b.Palm, .08f); }
        void Card(int id, float w = .86f) { if (id >= 0 && card.TryGetValue(id, out var c) && c) Dot(c.transform.position, c.card.Half * 1.2f, w); }
        int m = phase[0] == '0' ? 0 : 1; Seat s = seat[m];
        if (phase == "접기" || phase == "고르기" || phase == "접는 중") { if (rubber && phase == "접는 중") Dot(me.Palm, .06f, .8f); else { Who(0, false); Who(1, false); } Flat(Work.x, Work.z, .20f, .17f); }
        else if (phase == "0깔기" && fan) { Who(0, true); Who(1, false); foreach (int id in rule.hand[0]) Card(id, Low); }
        else if (phase.EndsWith("겨누기")) { Who(m, true); Who(1 - m, false); Card(held[m]); float low = m == 0 && s.hold <= 0 ? Low : .80f; Card(rule.ground, low); Dot(At(s.aim), .07f, low); }
        else if (phase.EndsWith("밟기")) { Who(0, false); Who(1, false); Card(rule.ground); }
        else if (zoom || phase.EndsWith("치기")) { if (!zoom) { Who(0, false); Who(1, false); } Card(eyeA); Card(eyeB); }
        else { Who(0, true); Who(1, true); if (rule != null) Card(rule.ground); }
    }

    bool Click => hitNow && !hitWas;
    void Root(int w, float to, float sec) { stepTo[w] = to; stepSec[w] = sec; }
    void Snd(string n, float v = 1, float p = 1) => Sfx.Play(ear, n, v, p);

    void Say(int w, params string[] s) { if (gn != null) return; /* 사람끼리 할 땐 저절로 말하지 않음 */ var t = Duel.Fresh(s); lastSaid[w] = t; talk.Tell(Body(w).Head, t, w == 0, true); Voice.Say(w == 0 ? mouth0 : mouth1, t, w == 0 ? 1.10f : high); }
    // 이야기에서 덕배 말고 딴 애랑 칠 때
    [System.NonSerialized] public float high = .94f; readonly HashSet<Acting> geonA = new HashSet<Acting>(); public void Doro(Acting a) { if (him == a) return; him = a; baseY[1] = a.transform.position.y; if (idle) idle.Hold(a.folk.palm); } public void With(Acting a) { if (him == a) return; him = a; baseY[1] = a.transform.position.y; if (idle) idle.Hold(a.folk.palm); if (geonA.Add(a)) a.Step += () => { if (on && him == a) Snd("step", .24f, Random.Range(.8f, 1.0f)); }; }
    readonly string[] lastSaid = new string[2]; bool Talking(int w) => talk.Telling(w == 0);

    // ── 시작이랑 끝 ──
    public override IEnumerator Use(Toucher t)
    {
        phase = "걸어감"; winner = -2; if (Duel.story) { } else if (!met) Say(1, rubber ? "고무 딱지 뽑았냐? 나랑 치자." : "야, 딱지 칠래? 나 오늘 두 장 땄다."); else Say(1, "또 하게? 덤벼.", "오, 왔다."); if (!Here) StartCoroutine(Over());
        if (rubber && deck.Count == 0) yield return Crank(t); var from = stage.InverseTransformPoint(t.transform.position); yield return t.Go(stage.TransformPoint(new Vector3(-Stand, 0, 0)), stage.eulerAngles.y + 90, from.x < -.80f && from.z < -.05f ? stage.TransformPoint(new Vector3(-1.25f, 0, .06f)) : (Vector3?)null);
        while (coming) yield return null; baseY[0] = t.transform.position.y; songVol = song ? song.volume : 0; step[0] = stepTo[0] = stepTo[1] = stepV[0] = 0; pos[0] = posV[0] = Vector2.zero; Home(); on = true; pace = 1; walkCam.enabled = false; cam.stage = stage; cam.enabled = true; while (!Here) yield return null; baseY[1] = him.transform.position.y; hud.Show(true); me.Face(0); me.Go(Acting.Stand); talk.low = false; talk.roof = 150; done = false; if (rubber) StartCoroutine(After(.3f, () => Sibeom.Jjokji(hud, "고무 딱지", 5.5f, gn != null ? "친구" : "덕배")));
        play = StartCoroutine(Play()); while (!done) { if (nam != null && nam.gatda && phase != "끝남") { StopAllCoroutines(); swap = fan = zoom = false; hud.pick = -1; winner = 0; break; } if (gn != null && gn.gatda && phase != "끝남") { StopAllCoroutines(); swap = fan = zoom = false; hud.pick = -1; winner = 0; break; } if (Pad.Back && !((nam != null || gn != null) && phase == "끝남")) { if (nam != null) nam.nagam = true; if (gn != null) gn.nagam = true; StopAllCoroutines(); swap = fan = zoom = false; hud.pick = -1; break; } yield return null; } if (Duel.story && done) for (float e = 0; e < .5f; e += Real.Dt) yield return null;
        // 치우고 카메라 돌려주기
        if (saeng) Geodu(); Sibeom.Da(); phase = ""; on = false; Time.timeScale = 1; if (song) song.volume = songVol; me.shake = him.shake = 0; me.Off(); me.Face(0); me.reachW = him.reachW = 0; me.hop = him.hop = 0; him.Face(0); him.Go(Acting.Squat); ring.Hide(); talk.Hint(); talk.roof = 24; hud.Show(false); hud.Tag(); hud.Hands(null); Clear(); foreach (var s in FindObjectsByType<Sheet>(FindObjectsSortMode.None)) Destroy(s.gameObject);
        idle.gameObject.SetActive(!Duel.story); foreach (var s in stack) s.gameObject.SetActive(!Duel.story); idle.Hold(him.folk.palm); stepTo[0] = stepTo[1] = 0; Home(); wound = false; Eye(false);
        cam.enabled = false; var c = cam.transform; walkCam.Back(c.position, c.rotation, cam.GetComponent<Camera>().fieldOfView); while (me.w > 0) yield return null;
    }
    [System.NonSerialized] public int winner = -2; [System.NonSerialized] public Card mine_, his_; /* 놀이만 할 때 여러 장씩. 비었으면 한 장씩 */ [System.NonSerialized] public Card[] mineD, hisD; public Pose Seat0 => new Pose(stage.TransformPoint(new Vector3(-Stand, 0, 0)), Quaternion.Euler(0, stage.eulerAngles.y + 90, 0));
    // 이야기에서. 한 장씩만 걸고 덕배 것부터 깖
    IEnumerator IyMatch()
    {
        if (gn != null) { yield return NamMatch(); yield break; }
        rule = new Rule((uint)Random.Range(1, int.MaxValue), mineD ?? new[] { mine_ }, hisD ?? new[] { his_ }) { turn = 0 }; float sure0 = mineD != null ? .16f : .02f; mineD = hisD = null; seat[0] = new Human(); var bot = new Bot { sure = sure0, show = false }; seat[1] = bot; held[0] = held[1] = -1; wetTold = false; Home(); met = true;
        for (int i = 0; i < rule.all.Count; i++) { int na = rule.hand[0].Count; var t = card[i] = Ttakji.Make(this, rule.all[i], shapes[rule.all[i].paper], cardMat); Heap(i < na ? 0 : 1, i < na ? i : i - na, out var p, out var q); t.ToStage(); t.transform.localPosition = p; t.transform.localRotation = q; }
        hud.Hands(rule); me.Face(0); him.Face(0); me.See(him.Head.position); him.See(me.Head.position); cam.To(new Vector3(0, .98f, -3.15f), new Vector3(0, .74f, 0), 35, 0); phase = "인사"; yield return new WaitForSeconds(.3f);
        bool da = false; while (rule.Winner < 0) { if (rule.Last && !da) { da = true; yield return DaMeok(); } if (rule.ground < 0) yield return Lay(1 - rule.turn); bot.sure = sure0 + .03f * rule.hits; yield return Turn(rule.turn); } yield return Finish(rule.Winner);
    }
    bool done; public static int Began;   // 시험할 때 마지막 판부터 보려고

    void Clear() { foreach (var c in card.Values) if (c) Destroy(c.gameObject); foreach (var c in made) if (c) Destroy(c.gameObject); made.Clear(); card.Clear(); rule = null; }

    IEnumerator Play()
    {
        idle.gameObject.SetActive(false); foreach (var s in stack) s.gameObject.SetActive(false); if (!rubber) { yield return Sseuri(); yield break; } bool fresh = deck.Count == 0; if (Duel.story) { yield return IyMatch(); winner = rule.Winner; done = true; yield break; }
        while (true)
        {
            if (fresh) yield return rubber ? Drawing() : Folding(); fresh = false; yield return Match(); phase = "끝";
            talk.Hint("E", "한 판 더", "Q", rubber ? "딱지 새로 뽑기" : "딱지 다시 접기", "Esc", "그만"); while (true) { if (Pad.Use) break; if (Pad.Again) { fresh = true; break; } yield return null; }
            talk.Hint(); Clear(); hud.Hands(null); me.Face(0); him.Face(0);
        }
    }

    // ── 한 판 ──
    // 바닥에 쌓아 둔 딱지 더미. k번째 자리
    void Heap(int w, int k, out Vector3 p, out Quaternion q) { float s = w == 0 ? -1 : 1; int col = k % 2; float x = pile[w].x + s * (.40f + .15f * col) + .012f * Mathf.Sin(k * 5 + w), z = pile[w].y + .34f - .02f * col + .012f * Mathf.Cos(k * 7); p = new Vector3(x, Floor(x, z) + .007f + (k / 2) * .011f, z); q = Quaternion.Euler(0, k * 47 % 60 - 30 + w * 20, 0); }

    IEnumerator Tidy(int w, float sec = .34f, float high = .10f)
    {
        int k = 0; Ttakji last = null; Coroutine c = null; foreach (int id in rule.hand[w]) if (id != rule.ground && !Held(id)) { Heap(w, k++, out var p, out var q); var t = card[id]; if ((t.transform.localPosition - p).sqrMagnitude < 1e-5f && t.transform.parent == stage) continue; last = t; c = StartCoroutine(t.Fly(p, q, sec, high)); }
        if (last) yield return new WaitForSeconds(sec);
    }
    readonly int[] held = { -1, -1 }; bool Held(int id) => held[0] == id || held[1] == id;
    static Vector3 Up(float y) => Vector3.up * y; Vector2 On(Vector3 world) { var p = stage.InverseTransformPoint(world); return new Vector2(p.x, p.z); }
    Acting.Pose Bow(int w) => w == 0 ? Acting.Side : Acting.SideR;
    Vector3 Mound(int w) { Heap(w, 0, out var a, out _); Heap(w, 1, out var b, out _); return stage.TransformPoint((a + b) / 2) + Up(.05f); }
    // 손이 닿는 데까지 다가섬. 멀면 걸어갈 틈을 돌려줌
    float Come(int w, Vector2 to) { float s = w == 0 ? -1 : 1; var was = stray[w]; stray[w] = Vector2.ClampMagnitude(new Vector2(to.x + s * .47f - spot.x - s * Stand, to.y - spot.y), .60f); Root(w, 0, .15f); return Mathf.Clamp((stray[w] - was).magnitude - .16f, 0, .4f) * 1.1f; }
    // 자리를 옮겼으면 더미도 손으로 쓸어서 옆에 갖다 놓음
    IEnumerator Drag(int w)
    {
        if ((spot - pile[w]).sqrMagnitude < .0064f) yield break; var b = Body(w); b.Go(Bow(w), 3.4f, .85f); b.See(Mound(w)); yield return Reach(b, Mound(w), .18f); pile[w] = spot; Snd("rustle", .35f, 1.2f); StartCoroutine(Tidy(w, .30f, .012f)); b.See(Mound(w)); yield return Reach(b, Mound(w), .30f, .05f);
    }
    // 바닥에 있는 딱지를 주워서 자기 더미에 놓음
    IEnumerator PickUp(int w, params int[] ids)
    {
        var b = Body(w); int n = 0; foreach (int id in ids) { var p = card[id].transform.position; b.See(p); b.Go(Acting.Pick, 3.2f, .8f); float t = Come(w, On(p)); if (t > 0) yield return new WaitForSeconds(t); yield return Reach(b, p + Up(.03f), .22f); card[id].Hold(b.folk.palm, .10f, n++); Snd("fold", .5f, 1 + .1f * n); yield return new WaitForSeconds(.09f); }
        stray[w] = Vector2.zero; pile[w] = spot; b.Go(Bow(w), 3.2f, .85f); b.See(Mound(w)); yield return Reach(b, Mound(w), .26f); StartCoroutine(Tidy(w, .16f, .03f)); Snd("fold", .35f, .9f); yield return new WaitForSeconds(.07f); StartCoroutine(Let(b, .22f));
    }

    // 몸을 숙여 더미에서 한 장 집음. 들고 있던 건 그 자리에 내려놓음
    IEnumerator Take(int w, int id, float sec = .22f)
    {
        if (held[w] == id) yield break; swap = true; yield return Drag(w); var b = Body(w); int old = held[w]; b.Go(Bow(w), 3.6f, .85f); b.See(card[id].transform.position); yield return Reach(b, card[id].transform.position + Vector3.up * .04f, sec);
        held[w] = id; card[id].Hold(b.folk.palm, .12f); Snd("fold", .4f, 1.2f); if (old >= 0) StartCoroutine(Tidy(w, .18f)); yield return new WaitForSeconds(.07f); StartCoroutine(Let(b, .22f)); swap = false;
    }

    // 내 딱지를 바닥에 펼쳐 놓는 자리. 네 장부터는 두 줄
    Vector3 Fan(int i, int n) { int a = n > 3 ? (n + 1) / 2 : n, row = i / a, m = row == 0 ? a : n - a; float z = ((m - 1) / 2f - i % a) * .175f + .008f * Mathf.Sin(i * 4 + 1), x = (n > 3 ? row == 0 ? .04f : -.14f : -.06f) + .010f * Mathf.Cos(i * 5); x += spot.x; z += spot.y; return new Vector3(x, Floor(x, z) + .007f, z); }

    // 뭘 깔지 고름. 쭈그려 앉아 다 펼쳐 놓고, 손으로 짚어서 집어 듦
    int chosen;
    IEnumerator Choose(System.Action<float> wide)
    {
        var h = new List<int>(rule.hand[0]); int n = h.Count, at = n > 3 ? 1 : n / 2, was = -1; fan = true; pile[0] = spot; Root(0, .07f, .2f); me.Go(Acting.Lean, 2.6f, .8f); him.Go(Acting.Squat, 2.2f, .85f); Eye(true); cam.To(new Vector3(-.48f, .52f, 0), new Vector3(-.03f, 0, 0), 52, 0, .10f); var tip = new Vector3(-.2f, .12f, -.12f); Quaternion Yaw(int id) => Quaternion.Euler(0, id * 37 % 27 - 13, 0);
        for (int i = 0; i < n; i++) { StartCoroutine(card[h[i]].Fly(Fan(i, n), Yaw(h[i]), .32f, .09f)); Snd("fold", .32f, 1.05f + .06f * i); yield return new WaitForSeconds(.07f); }
        yield return new WaitForSeconds(.28f); var f = Fan(at, n); var cur = new Vector2(f.x, f.z); bool armed = false; float ss = 0; talk.Hint("마우스", "딱지 고르기", "왼쪽 단추", "깔기"); me.grip++; me.reach = me.Palm;
        while (true)
        {
            float dt = Time.deltaTime; var mv = Pad.Aim(dt); cur += Slide2(cur, mv); cur = spot + new Vector2(Mathf.Clamp(cur.x - spot.x, -.24f, .14f), Mathf.Clamp(cur.y - spot.y, -.28f, .28f)); int d = Pad.Wheel; if (d != 0) { f = Fan((at + d + n) % n, n); cur = new Vector2(f.x, f.z); }
            float Gap(int i) { var q = Fan(i, n); return (new Vector2(q.x, q.z) - cur).magnitude; } int near = at; for (int i = 0; i < n; i++) if (Gap(i) < Gap(near)) near = i; if (Gap(near) < Gap(at) - .022f) at = near;      // 살짝 스친 걸로는 안 바뀜
            if (at != was) { was = at; Snd("fold", .24f, 1.35f); Name(h[at]); hud.pick = h[at]; }
            for (int i = 0; i < n; i++) { var t = card[h[i]].transform; bool me_ = i == at; t.localPosition = Vector3.Lerp(t.localPosition, Fan(i, n) + (me_ ? new Vector3(.012f, .034f, -.008f) : Vector3.zero), 1 - Mathf.Exp(-13 * dt)); t.localRotation = Quaternion.Slerp(t.localRotation, me_ ? Quaternion.Euler(0, 0, 14) * Yaw(h[i]) : Yaw(h[i]), 1 - Mathf.Exp(-12 * dt)); }
            var on = card[h[at]].transform.position; me.reach = Vector3.Lerp(me.reach, stage.TransformPoint(Fan(at, n) + new Vector3(-.050f, .080f, .015f)), 1 - Mathf.Exp(-10 * dt)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 3.5f); tip = Vector3.Lerp(tip, stage.InverseTransformPoint(on) + new Vector3(-.015f, .018f, -.01f), 1 - Mathf.Exp(-13 * dt)); son.bend = 6; son.Put(stage.TransformPoint(tip), Wd(new Vector3(1, 0, .22f)), Son.Point, -20, 14, Son.Point); me.See(on); him.See(on); cam.Focus(Fan(at, n)); if (!hitNow) armed = true; if (armed && Click || gn != null && (ss += dt) > 12) break; yield return null;
        }
        chosen = h[at]; hud.Tag(); talk.Hint(); Eye(false); wide(0); yield return Reach(me, card[chosen].transform.position + Vector3.up * .035f, .13f); held[0] = chosen; card[chosen].Hold(me.folk.palm, .12f); Snd("fold", .5f, 1.15f); yield return new WaitForSeconds(.10f); StartCoroutine(Tidy(0, .30f)); him.Go(Acting.Watch, 2.2f); fan = false;
    }

    IEnumerator Match()
    {
        var mine = new List<Card>(); foreach (var c in deck) mine.Add(c.Copy()); var pool = new List<int> { 0, 1, 3, 4 }; var his = new List<Card>(); for (int i = 0; i < 2; i++) { int p = pool[Random.Range(0, pool.Count)]; pool.Remove(p); his.Add(rubber ? new Card(p + 6, Random.Range(0, 2)) { hue = Random.Range(0, 7) } : new Card(p, Random.Range(0, 2))); } his.Add(rubber ? new Card(11) { hue = 5 } : new Card(5));
        rule = new Rule((uint)Random.Range(1, int.MaxValue), mine, his) { turn = 1, hits = Began }; seat[0] = new Human(); var bot = new Bot { sure = .02f, show = !met }; seat[1] = bot; held[0] = held[1] = -1; wetTold = false; Home();
        for (int i = 0; i < rule.all.Count; i++) card[i] = Ttakji.Make(this, rule.all[i], shapes[rule.all[i].paper], cardMat);
        for (int w = 0; w < 2; w++) for (int k = 0; k < 3; k++) { Heap(w, k, out var p, out var q); var t = card[rule.hand[w][k]]; t.ToStage(); t.transform.localPosition = p; t.transform.localRotation = q; }
        hud.Hands(rule); phase = "인사"; me.Go(Acting.Watch); him.Go(Acting.Hips); him.Face(2); me.See(him.Head.position); him.See(me.Head.position); cam.To(new Vector3(0, .98f, -3.15f), new Vector3(0, .74f, 0), 35, 0);
        yield return new WaitForSeconds(.5f); if (!met) { Say(1, "니가 먼저 깔아. 내가 치는 거 잘 봐."); yield return new WaitForSeconds(1.7f); } else { Say(1, "나 달력으로 다시 접었다.", "깔아 봐."); yield return new WaitForSeconds(1.0f); }
        met = true; him.Face(0);
        bool called = false; while (rule.Winner < 0) { if (rule.Last && !called) { called = true; yield return Call(); } if (rule.ground < 0) yield return Lay(1 - rule.turn); bot.sure = .02f + Mathf.Min(.36f, kings * .09f) + .12f * Mathf.Clamp(3 - rule.hand[1].Count, 0, 2); yield return Turn(rule.turn); }
        yield return Finish(rule.Winner);
    }

    // 판이 길어지면 할머니가 부름. 이번에 넘기는 사람이 다 가짐
    IEnumerator Call()
    {
        phase = "마지막"; talk.Hint(); talk.Hush(); cam.To(new Vector3(-.10f, .92f, -3.05f), new Vector3(-.16f, .80f, 0), 41, .7f); me.Go(Acting.Stand); him.Go(Acting.Hips); yield return new WaitForSeconds(.25f); me.See(granny.position); him.See(granny.position);
        string s = rubber ? "얘들아, 아저씨 문 닫는다. 얼른 가라." : "얘들아, 그만하고 밥 먹으러 가라."; talk.Tell(granny, s, false, true); Voice.Say(old, s, .80f); yield return new WaitForSeconds(2.1f);
        him.See(me.Head.position); me.See(him.Head.position); him.Face(6); him.Go(Acting.Point, 4, .55f); hud.Big("다 먹기!", 1.4f, new Color32(255, 214, 74, 255)); cam.Shake(.2f); Snd("ttak", .5f); Say(1, "야, 이번에 넘기는 사람이 다 먹기!", "딱 한 번만요! 야, 이번에 넘기면 다 먹기다!"); yield return new WaitForSeconds(1.9f); me.Face(5); him.Face(0); me.Go(Acting.Coil); yield return new WaitForSeconds(.4f);
    }
    AudioSource old;

    // 딱지 깔기
    IEnumerator Lay(int w)
    {
        phase = w + "깔기"; var b = Body(w); var o = Body(1 - w); Look(w, card[rule.hand[w][0]].transform.position); int pick = rule.hand[w][0]; void Wide(float sec) => cam.To(new Vector3(w == 0 ? -.05f : .05f, .92f, -2.35f), new Vector3(w == 0 ? -.12f : .12f, .60f, .05f), 37, sec);
        if (w == 0)
        {
            if (rule.hand[0].Count > 1) { yield return Choose(Wide); pick = chosen; } else { Wide(.6f); yield return Take(0, pick); yield return new WaitForSeconds(.15f); } if (gn != null) gn.Il(3, q => q.Write((byte)pick));
        }
        else if (gn != null) { Wide(.7f); int na = -1; yield return GnGidari(3, r => na = r.ReadByte()); if (rule.hand[1].Contains(na)) pick = na; else gn.eogeut++; yield return Take(1, pick); b.Go(Acting.Show); b.See(b.Palm); yield return new WaitForSeconds(.3f); }
        else
        {
            var h = rule.hand[1]; var plain = h.FindAll(c => !rule.all[c].King); pick = plain.Count > 0 ? plain[Random.Range(0, plain.Count)] : h[Random.Range(0, h.Count)]; bool king = rule.all[pick].King; Wide(.7f); yield return new WaitForSeconds(.25f); yield return Take(1, pick); b.Go(Acting.Show); b.See(b.Palm);
            if (king) { b.Face(5); Say(1, "안 되겠다. 왕딱지 나간다.", "이건 못 넘길걸? 왕딱지다."); cam.To(new Vector3(.08f, .84f, -2.10f), new Vector3(.14f, .74f, 0), 36, .5f); me.Face(3); yield return new WaitForSeconds(1.9f); b.Face(0); me.Face(0); Wide(.4f); } else yield return new WaitForSeconds(.45f);
        }
        rule.Lay(w, pick); hud.Hands(rule); var at = At(rule.at); b.See(at); b.Go(Acting.Pick, 3.2f, .8f); float walk = Come(w, rule.at); if (walk > 0) yield return new WaitForSeconds(walk); yield return Reach(b, at + Vector3.up * .05f, .26f); held[w] = -1; card[pick].Lie(rule.at, rule.yaw, rule.face, rule.gap, rule.lift, .16f); Snd("tok", .8f); puffs.Dust(rule.at, .25f, 7); stray[w] = Vector2.zero; spot = rule.mid; hud.pick = -1;
        yield return new WaitForSeconds(.12f); StartCoroutine(Let(b)); if (Tease(pick, w)) yield return new WaitForSeconds(1.6f); else yield return new WaitForSeconds(.2f); him.Face(0);
    }

    // 처음 보는 종이면 한마디
    readonly HashSet<int> seen = new HashSet<int>();
    bool Tease(int id, int w)
    {
        int p = rule.all[id].paper; if (gn != null || w != 0 || !seen.Add(p)) return false; string s = p switch { 0 => "6월 아직 안 끝났는데 뜯었냐? 너 엄마한테 죽었다.", 1 => "우유갑이네. 이거 씻은 거 맞지?", 2 => "푸하하, 45점? 이거 니 시험지냐?", 3 => "콩콩볼 다 먹었어? 나 하나도 안 주고.", 4 => "숙제장을 접었어? 와, 나도 그럴걸.", 6 => "공룡이네. 그거 꼬리 잘 들리는데.", 8 => "오, 로봇이다. 그거 잘 안 나오는 건데.", 9 => "유령? 그건 가벼워서 금방 넘어간다.", 11 => "뭐야, 너 왕딱지 뽑았어? 백 원에?", _ => null }; if (s == null) return false;
        him.Face(p == 2 || p == 0 || p == 9 ? 2 : 3); Say(1, s); if (p == 2) { StartCoroutine(After(1.7f, () => { me.Face(4); Say(0, "야, 보지 마!"); })); StartCoroutine(After(3.0f, () => me.Face(0))); } return true;
    }

    IEnumerator After(float s, System.Action f) { yield return new WaitForSeconds(s); f(); }
    IEnumerator Reach(Acting b, Vector3 at, float sec, float arc = .5f)
    {
        int g = ++b.grip; float w0 = b.reachW; var a = w0 > .05f ? b.reach : at; for (float t = 0; t < sec; t += Time.deltaTime) { if (b.grip != g) yield break; float u = Mathf.SmoothStep(0, 1, t / sec); b.reachW = Mathf.Lerp(w0, 1, u); b.reach = Vector3.Lerp(a, at, u) + Vector3.up * (w0 * (a - at).magnitude * arc * Mathf.Sin(u * Mathf.PI)); yield return null; }
        if (b.grip == g) { b.reach = at; b.reachW = 1; }
    }
    IEnumerator Let(Acting b, float sec = .25f) { int g = ++b.grip; float w0 = b.reachW; for (float t = 0; t < sec; t += Time.deltaTime) { if (b.grip != g) yield break; b.reachW = w0 * Mathf.SmoothStep(1, 0, t / sec); yield return null; } if (b.grip == g) b.reachW = 0; }
    void Look(int w, Vector3 p) { Body(w).See(p); Body(1 - w).See(p); }
    void Name(int id) { var c = rule.all[id]; hud.Tag(c.Rubber ? Ttakji.Hues[c.hue] + " " + c.Name : c.Name, Trait(c)); }
    static readonly string[] Traits = { "빳빳함", "작고 단단함", "얇아서 바닥에 딱 붙음", "무겁고 두꺼움", "큼직함", "제일 크고 무거움", "두루두루 괜찮음", "잘 휘고 잘 넘어감", "묵직하고 평평함", "가볍고 잘 튐", "작고 납작함", "제일 크고 무거움" };
    static string Trait(Card c) => Traits[c.paper] + (c.stuff > 0 ? c.Rubber ? ", 동전 박음" : $", 신문지 {c.stuff}장" : "") + (c.wet ? ", 젖음" : c.flat > 3 ? c.Rubber ? ", 축 늘어남" : ", 너덜너덜" : c.flat > 0 ? ", 밟음" : "");

    // ── 치는 차례 ──
    bool away; float awayT, dip; int dips; bool wetTold;
    IEnumerator Turn(int w)
    {
        if (w == 0) { yield return Mine(); yield break; } if (gn != null) { yield return NamTurn(); yield break; }
        phase = w + "겨누기"; var b = Body(w); var o = Body(1 - w); var s = seat[w]; var t = card[rule.ground]; s.Begin(rule, w); o.Go(Acting.Watch, 2.2f); o.Face(0); b.Face(5); Look(w, At(rule.at)); View(w, .7f); if (w == 0) hud.pick = s.card; yield return new WaitForSeconds(.1f); yield return Take(w, s.card); b.Go(Acting.Aim, 2.8f, .78f);
        // 덕배도 가끔 자기 딱지를 밟아 놓음
        if (w == 0 && rule.stomps == 0 && Random.value < .30f && rule.gap > .5f) { yield return new WaitForSeconds(.5f); yield return Stomp(1); }
        float ringR = 0, still = 0; int want = s.card; away = false; awayT = Random.Range(3.0f, 4.5f); dip = 0; bool sweet = false; if (w == 0) talk.Hint(rule.hand[0].Count > 1 ? new[] { "마우스", "겨누기", "왼쪽 단추", "꾹 눌렀다 떼서 치기", "휠", "딱지 바꾸기" } : new[] { "마우스", "겨누기", "왼쪽 단추", "꾹 눌렀다 떼서 치기" });
        while (!s.fire)
        {
            float dt = Time.deltaTime;
            if (w == 0 && !swap && basin) { if (Sneaky(dt, s)) { if (caught) { caught = false; yield return Busted(s.card); yield break; } yield return null; continue; } }
            else if (w == 1 && s.hold <= 0 && rule.stomps < Rule.Foul) { talk.Mark(At(rule.at) + Vector3.up * .10f, "E", "밟기"); if (Pad.Use) { Eye(false); yield return Stomp(0); b.Go(Acting.Aim); View(1, .5f); } }
            s.Tick(rule, w, dt); if (s.card != want) { want = s.card; still = 0; hud.pick = want; Snd("fold", .22f, 1.4f); } else still += dt;
            // 휠이 멈추면 더미로 손을 내려 바꿔 듦. 그동안은 못 침
            if (s.card != held[w] && !swap && (still > .16f || s.hold > 0)) StartCoroutine(Take(w, s.card)); if (swap || s.card != held[w]) s.hold = 0;
            float p = Mathf.Clamp01(s.hold / Rule.Full), fit = rule.Fit(s.aim); bool late = s.hold > Rule.Late;
            // 힘 모으기. 팔이 등 뒤로 넘어가고, 다 모이면 땡 하고, 너무 끌면 부들부들
            if (s.hold > 0) { b.Go(p < .5f ? Acting.Pose.Mix(Acting.Aim, Acting.Wind1, p * 2) : Acting.Pose.Mix(Acting.Wind1, Acting.Wind2, p * 2 - 1), 4.2f, .72f); b.Face(6); b.shake = late ? Mathf.Min(.06f, (s.hold - Rule.Late) * .10f) : 0; cam.Near(p); if (Rule.Sweet(s.hold) != sweet) { sweet = !sweet; if (sweet) Snd("ting", w == 0 ? .55f : .25f); } if (pull == 0) Snd("pull", .45f); pull = 1; }
            else { if (!swap) b.Go(Acting.Aim); b.shake = 0; cam.Near(0); b.Face(5); pull = 0; sweet = false; }
            ringR = Mathf.Lerp(.074f, .040f, p); ring.Set(s.aim, ringR + (late ? .003f * Mathf.Sin(Time.time * 50) : 0), sweet ? new Color(1, .86f, .25f, 1) : Color.Lerp(new Color(1, 1, 1, w == 0 ? .75f : .35f), new Color(1, .95f, .75f, .95f), p)); if (!swap) b.See(At(s.aim, .02f)); cam.Focus(new Vector3(rule.at.x, .02f, rule.at.y));
            if (w == 0) { if (s.hold <= 0) Name(s.card); else hud.Tag(); }
            yield return null;
        }
        pull = 0; talk.Hint(); hud.Tag(); yield return Strike(w, s.card, s.aim, s.hold); Eye(false);
    }
    // 마우스가 화면에서 간 만큼 바닥에서는 얼마인가
    Camera eye_; Vector2 Slide2(Vector2 at, Vector2 d) { if (!eye_) eye_ = cam.GetComponentInChildren<Camera>(); var v = stage.InverseTransformVector(Ttara.On(eye_, stage.TransformPoint(new Vector3(at.x, .02f, at.y)), stage.up, d)); return new Vector2(v.x, v.z); }
    // ── 내 차례 ──
    IEnumerator Mine()
    {
        phase = "0겨누기"; var s = seat[0]; var t = card[rule.ground]; s.Begin(rule, 0); s.aim = rule.at + new Vector2(-.10f, -.02f); him.Go(Acting.Watch, 2.2f); him.Face(0); me.Go(Acting.Watch); him.See(At(rule.at)); wound = false; draw = 0; swap = false;
        if (gn == null && rule.stomps == 0 && Random.value < .30f && rule.gap > .5f) { yield return new WaitForSeconds(.3f); yield return Stomp(1); phase = "0겨누기"; }
        float jaeT = 0; View(0, .5f); var fl = new Flick { dir = Vector2.down }; float bring = 0, wob = 0; bool armed = false; held[0] = s.card; card[s.card].ToStage(); hud.pick = s.card; int shown = -1; away = false; awayT = Random.Range(3.0f, 4.5f); dip = 0; var spin = Quaternion.Euler(0, Random.Range(-14, 14), 0);
        void Tell() { if (rule.hand[0].Count > 1) talk.Hint("마우스", "겨누기", "왼쪽 단추", "누른 채 아래로 탁 내려치기", "휠", "딱지 바꾸기"); else talk.Hint("마우스", "겨누기", "왼쪽 단추", "누른 채 아래로 탁 내려치기"); } Tell();
        while (true)
        {
            float dt = Time.deltaTime; if (!hitNow) armed = true;
            if (basin && !wound) { bool dipping = Sneaky(dt, s); if (caught) { caught = false; Eye(false); yield return Busted(s.card); yield break; } if (dipping) { if (fp) { Eye(false); hud.Tag(); cam.To(new Vector3(-.30f, .86f, -1.46f), new Vector3(0, .36f, .02f), 42, 0); } yield return null; continue; } if (!fp) { View(0, 0); card[s.card].ToStage(); bring = .3f; shown = -1; } }
            if (gn != null) { jaeT += dt; if (!wound && GnBalb()) { ring.Hide(); Eye(false); hud.Tag(); talk.Hint(); yield return Stomp(1); phase = "0겨누기"; View(0, 0); card[s.card].ToStage(); bring = .3f; shown = -1; armed = false; Tell(); me.Go(Acting.Aim); continue; } }
            bring = Mathf.MoveTowards(bring, 1, dt * 3.4f);
            if (!wound)
            {
                Human.slide = Slide2; if (bring > .5f) s.Tick(rule, 0, dt); if (s.card != held[0]) { var old = card[held[0]]; held[0] = s.card; card[s.card].ToStage(); bring = 0; hud.pick = s.card; Snd("fold", .4f, 1.2f); StartCoroutine(Tidy(0, .18f)); } if (shown != s.card) { shown = s.card; Name(s.card); }
                if (armed && hitNow && !hitWas && bring >= 1) { wound = true; fl.Begin(); hud.Tag(); Snd("pull", .35f); }
            }
            else { int q = fl.Step(hitNow, dt); draw = fl.draw; if (q > 0) break; if (q < 0) { wound = armed = false; draw = 0; shown = -1; } }
            wob = wound ? fl.Wobble() : 0; var at = s.aim + new Vector2(0, wob * .003f); float up = Mathf.SmoothStep(0, 1, bring), d = draw * (fl.go >= 0 ? 1 - .22f * Mathf.Clamp01(fl.go / .05f) : fl.Release);      /* 휘두르는 걸 알아보는 .05초 동안 딱지가 다 내려와 버려서 정작 내려칠 높이가 없었음. 든 채로 조금만 내려옴 */
            // 든 딱지는 겨눈 데 조금 앞에 떠 있고, 당기면 어깨 너머로 올라감
            var c0 = (rubber ? new Vector3(at.x - .095f - .030f * d, .095f + .165f * d + Floor(at.x, at.y), at.y - .050f - .035f * d) : new Vector3(at.x - .105f - .06f * d, .115f + .25f * d + Floor(at.x, at.y), at.y - .060f - .06f * d)) + (wound ? fl.Shake() * 2 : Vector3.zero) + new Vector3(-.10f, -.12f, -.10f) * (1 - up); Pinch(card[s.card], c0, Quaternion.Euler(0, 0, 14 + 62 * d) * spin);
            ring.Set(at, .030f, new Color(1, 1, 1, wound ? .45f : .85f)); cam.Near(d * .5f); cam.Focus(new Vector3(rule.at.x, .02f, rule.at.y)); me.See(At(at)); if (gn != null) { GnNae(s, d, jaeT); if (jaeT > Jehan) break; } yield return null;
        }
        // 비스듬히 밀면 그쪽으로 빗나가고, 당긴 만큼 x 민 빠르기가 세기
        cam.Near(0); talk.Hint(); wound = false; float pw = gn != null && jaeT > Jehan ? .45f : fl.Power(.66f); var hit = s.aim + new Vector2(0, wob * .003f - fl.off * .0040f); hit = rule.at + Vector2.ClampMagnitude(hit - rule.at, Rule.Reach); float good = rule.Fit(hit); string a = Flick.Strong(pw), b2 = Mathf.Abs(fl.off) > .8f ? fl.Bias(wob) : good > .75f ? "" : good > .35f ? "살짝 비낌" : "많이 비낌"; StartCoroutine(After(.45f, () => { hud.Tag(a, b2); StartCoroutine(After(1.2f, () => hud.Tag())); })); if (gn != null) { float hd = Rule.Hold(pw); int hap = rule.Hap; gn.Il(2, q => { q.Write((byte)s.card); gn.Jeom(q, hit); q.Write(hd); q.Write(hap); }); } yield return Strike(0, s.card, hit, Rule.Hold(pw)); Eye(false);
    }
    void View(int w, float sec) { bool was = fp; Eye(true); if (w == 0 && rubber) cam.To(new Vector3(-.31f, .40f, 0), new Vector3(.015f, 0, 0), 44, was ? sec : 0, .10f); else if (w == 0) cam.To(new Vector3(-.36f, .47f, 0), new Vector3(.03f, .0f, 0), 50, was ? sec : 0, .10f); else cam.To(new Vector3(-.74f, .88f, 0), new Vector3(.22f, .36f, 0), 58, was ? sec : 0, .15f); }
    int pull; bool caught;

    // 덕배가 딴 데 볼 때 대야에 몰래 적시기
    bool Sneaky(float dt, Seat s)
    {
        awayT -= dt; if (awayT < 0) { away = !away; awayT = away ? Random.Range(2.0f, 3.0f) : Random.Range(3.5f, 6); if (away) { him.See(stage.TransformPoint(new Vector3(1.6f, .9f, 1.8f))); him.Go(Acting.Hips); if (!Talking(1)) Say(1, "어? 고양이다.", "아, 배고프다.", "할머니 티비 보시나?", "저 하드 맛있겠다."); } }
        var c = rule.all[s.card]; bool can = !c.wet && s.hold <= 0; if (!away) { him.See(dip > 0 ? me.Palm : At(rule.at)); if (awayT > 1 && dip <= 0) him.Go(Acting.Watch); }
        if (can && away && dip <= 0) talk.Mark(basin.position + Vector3.up * .22f, "R", "몰래 물 묻히기");
        if (can && Pad.Sneak)
        {
            dip += dt; stray[0] = -spot; me.grip++; me.Go(Dip, 3, .8f); me.reach = basin.position + Vector3.up * (.12f + .02f * Mathf.Sin(dip * 14)); me.reachW = Mathf.SmoothStep(0, 1, dip / .28f); me.Face(3); me.See(dip < .4f ? him.Head.position : basin.position); ring.Hide();
            if (dip > .28f && dip - dt <= .28f) { Snd("dip", .8f); puffs.Water(basin.localPosition + Vector3.up * .08f, 9); }
            if (!away && dip > .30f) { caught = true; dip = 0; return true; }
            if (dip > .95f) { c.wet = true; dips++; dip = 0; stray[0] = Vector2.zero; Snd("ting", .3f, .8f); StartCoroutine(Let(me)); me.Face(2); puffs.Water(stage.InverseTransformPoint(me.Palm), 6); }
            return true;
        }
        if (dip > 0) { dip = 0; stray[0] = Vector2.zero; StartCoroutine(Let(me, .15f)); }
        return false;
    }
    public static readonly Acting.Pose Dip = new Acting.Pose().Hip(.03f, -.330f, -.07f, 16, 46).Back(16, 20, -6, 12, 16, -6).Head(-6).Hand(.34f, .25f, -.16f, -.055f, .340f, .240f).Elbow(1, 1.5f, .1f, .1f).Foot(.045f, 0, .015f, -.045f, 0, .015f).Tip(0, 0, 20, -16);

    IEnumerator Busted(int id)
    {
        phase = "걸림"; stray[0] = Vector2.zero; talk.Hint(); hud.Tag(); ring.Hide(); me.reachW = 0; me.Go(Acting.Shock, 3.4f, .5f); me.Face(3); him.Go(Acting.Point, 4, .55f); him.Face(6); Root(1, .10f, .1f); him.See(me.Palm); me.See(him.Head.position); cam.To(new Vector3(0, .84f, -2.55f), new Vector3(0, .74f, 0), 37, .22f); cam.Shake(.6f); Snd("tok", 1, .7f); hud.Big("반칙", 1.1f, new Color32(255, 214, 74, 255)); StartCoroutine(After(.75f, () => Say(1, "야! 물 묻혔지! 이건 반칙이야!", "너 지금 물 묻혔지! 그건 반칙이지!"))); puffs.Water(stage.InverseTransformPoint(me.Palm), 12);
        yield return new WaitForSeconds(2.4f); me.Face(4); me.Go(Acting.Sulk); Say(0, "아, 걸렸다.", "손 씻은 건데...", "더워서 그랬지."); yield return new WaitForSeconds(1.3f); Root(1, 0, .2f); him.Face(5); Say(1, "말려서 깔아. 내가 칠 거야."); him.Go(Acting.Hips); yield return new WaitForSeconds(1.2f);
        int old = rule.ground; rule.Caught(id); hud.Hands(rule); StartCoroutine(Tidy(1)); me.Go(Acting.Pick, 3.2f, .8f); Look(0, At(rule.at)); float walk = Come(0, rule.at); yield return new WaitForSeconds(walk); yield return Reach(me, At(rule.at, .05f), .3f); held[0] = -1; card[id].Lie(rule.at, rule.yaw, rule.face, rule.gap, rule.lift, .16f); Snd("tok", .8f); stray[0] = Vector2.zero; spot = rule.mid; StartCoroutine(Let(me)); me.Face(0); yield return new WaitForSeconds(.3f);
    }

    // 자기 딱지 밟기
    IEnumerator Stomp(int w)
    {
        phase = w + "밟기"; var b = Body(w); var c = rule.at; float s = w == 0 ? 1 : -1, z = .15f; ring.Hide(); Body(1 - w).Go(Acting.Hips, 2.8f); Body(1 - w).See(At(rule.at)); Root(1 - w, -.13f, .15f); Root(w, Stand - z - Mathf.Abs(0), .13f); b.See(At(c)); float fx = -s * (c.y - spot.y) - .07f, fz = s * (c.x - spot.x) + z - .035f;
        Acting.Pose Foot(float y, float tip) => new Acting.Pose().Hip(-.05f, y > .1f ? .005f : -.05f, -.01f, 6, -6, 3).Back(8, 0, -3, 7, 0, -3).Head(6).Hand(.24f, .70f, .02f, -.25f, .74f, .02f).Elbow(1.8f, 1.8f).Foot(fx, y, fz, -.01f, 0, -.02f).Tip(tip, 0, 6, -10);
        b.Go(Foot(.26f, -16), 4.2f, .7f); b.Face(6); cam.To(new Vector3(-.12f * s, .84f, -2.0f), new Vector3(0, .54f, 0), 40, .28f); yield return new WaitForSeconds(.30f); b.Go(Foot(rule.all[rule.ground].Thick * .8f, 0), 7, .8f); yield return new WaitForSeconds(.10f);
        int n = rule.Stomp(); var id = rule.ground; bool torn = rule.all[id].flat > 3; Snd("press", 1); if (torn) Snd("rip", rubber ? .3f : .8f, rubber ? .6f : 1); cam.Shake(.42f); puffs.Dust(c, .55f, 16); card[id].Lie(rule.at, rule.yaw, rule.face, n >= Rule.Foul ? .1f : rule.gap, rule.lift, .10f); yield return new WaitForSeconds(.08f); for (int i = 0; i < 2; i++) { b.Go(Foot(.05f, 0), 7, .8f); yield return new WaitForSeconds(.09f); b.Go(Foot(.012f, 0), 7, .8f); yield return new WaitForSeconds(.09f); Snd("press", .55f, 1.15f); }
        Root(w, 0, .16f); Root(1 - w, 0, .3f); b.Go(Acting.Stand, 3); b.Face(w == 1 ? 2 : 0); yield return new WaitForSeconds(.12f);
        if (w == 0)
        {
            if (n == 1) Say(1, "밟냐? 치사하게.", "어, 밟았다. 한 번은 봐준다."); else if (n == 2) { him.Face(5); Say(1, "야, 그만 좀 밟아라. 한 번만 더 밟으면 반칙이다."); yield return new WaitForSeconds(.8f); }
            else
            {
                him.Face(6); him.Go(Acting.Point, 4, .55f); hud.Big("반칙", 1.1f, new Color32(255, 214, 74, 255)); StartCoroutine(After(.7f, () => Say(1, "세 번 밟는 건 반칙이야!"))); me.Go(Acting.Shock, 3.2f, .55f); me.Face(3); cam.Shake(.5f); yield return new WaitForSeconds(2.2f); Say(1, "다시 벌려 놓을 거야."); him.Go(Acting.Pick, 3.2f, .8f); yield return Reach(him, At(rule.at, .05f), .3f); card[id].Lie(rule.at, rule.yaw, rule.face, rule.gap, rule.lift, .25f); Snd("fold", .7f); StartCoroutine(Let(him)); yield return new WaitForSeconds(.4f);
            }
            if (torn && n < Rule.Foul) { me.Face(3); Say(0, rubber ? "어, 늘어났다." : "어, 찢어졌다."); } me.Go(Acting.Watch);
        }
        else { Say(1, "이래야 안 넘어가지.", "꾹꾹 밟아 놔야지."); yield return new WaitForSeconds(.4f); him.Go(Acting.Watch); }
        phase = rule.turn + "겨누기";
    }

    // ── 내려치기 ──
    IEnumerator Strike(int w, int id, Vector2 aim, float sec)
    {
        phase = w + "치기"; var b = Body(w); var o = Body(1 - w); float side = w == 0 ? -1 : 1, power = Rule.Power(sec); b.shake = 0; int foe = rule.ground; eyeA = foe; eyeB = id; zoom = false; hud.pick = -1; b.grip++; var t = card[foe]; var m = card[id]; bool wet = rule.all[id].wet;
        // 휘두름
        b.Go(Acting.Slam, 6.2f, .78f); b.Face(6); Root(w, .10f, .07f); cam.Near(0); if (w == 0 && rubber) cam.To(new Vector3(-.28f, .33f, 0), new Vector3(.02f, .01f, 0), 44, .10f, .05f); else if (w == 0) cam.To(new Vector3(-.40f, .44f, 0), new Vector3(.04f, .02f, 0), 52, .12f, .05f); else cam.To(new Vector3(-.62f, .66f, 0), new Vector3(.04f, .10f, 0), 56, .24f, .10f); b.reach = At(aim, .10f); float swing = w == 0 ? Mathf.Lerp(.072f, .050f, power) : .100f; Sfx.Play(ear, Sfx.Jin("whoosh"), .30f + .25f * Mathf.Min(1, power), 1.15f); bool let = false; Vector3 from = default; Quaternion fr = default, flat = Quaternion.Euler(0, Random.Range(-20, 20), 0);
        var ko = KkoriT(m.transform, rule.all[id].Half * 1.3f); ko.emitting = true; Destroy(ko.gameObject, 2);
        for (float x = 0; x < swing; x += Time.deltaTime)
        {
            float u = x / swing; b.reachW = u * u; ring.Set(aim, .040f, new Color(1, 1, 1, .5f * (1 - u)));
            if (w == 0) { if (!let) { let = true; held[0] = -1; m.ToStage(); from = m.transform.localPosition; fr = m.transform.localRotation; } Pinch(m, Vector3.Lerp(from, new Vector3(aim.x, Floor(aim.x, aim.y) + .02f, aim.y), u * u), Quaternion.Slerp(fr, flat, u)); }
            else if (u > .62f) { if (!let) { let = true; held[w] = -1; m.ToStage(); from = m.transform.localPosition; fr = m.transform.localRotation; } float k = (u - .62f) / .38f; m.transform.localPosition = Vector3.Lerp(from, new Vector3(aim.x, Floor(aim.x, aim.y) + .02f, aim.y), k); m.transform.localRotation = Quaternion.Slerp(fr, flat, k); }
            yield return null;
        }
        if (!let) { held[w] = -1; m.ToStage(); }
        // 딱
        ko.emitting = false; float mem = .05f + .085f * Mathf.Min(1, power); if (w == 0) StartCoroutine(Drop_(new Vector3(aim.x, Floor(aim.x, aim.y) + .02f, aim.y), flat, mem)); ring.Hide(); var h = rule.Play(id, aim, sec); last = h; b.reachW = 1; m.Play(h.b); t.Play(h.a); bool big = power > .8f; Snd(power > .45f ? "jjakbig" : "jjak", .70f + .30f * Mathf.Min(1, power), Random.Range(.96f, 1.05f) * (rule.all[id].King ? .82f : 1)); Sfx.Play(ear, Sfx.Jin("kung"), .15f + .30f * Mathf.Min(1, power), .9f); if (wet) { Snd("dip", .5f, 1.4f); puffs.Water(new Vector3(aim.x, .02f, aim.y), 16); }
        puffs.Ring(aim, power); puffs.Bits(aim, rubber ? 2 + (int)(5 * power) : big ? 12 : 4); cam.Shake(.28f + .42f * power); cam.Kung(.35f + .65f * power); cam.Punch(1.4f + 1.6f * power); o.Kick(1, -.5f * power); o.Kick(3, -70 * power); pace = .04f; if (!Pad.mute) Time.timeScale = pace; StartCoroutine(Shock(aim, power)); yield return new RealWait(mem); pace = 1; StartCoroutine(Let(b, .30f)); b.Go(Acting.Low, 3, .7f);
        // 섰다가 넘어가나 마나
        bool close = h.peak > 42, tight = h.q < .98f || rule.Winner >= 0, shout = false, gone = false; float slowT = 0, end = Mathf.Max(h.a.Sec, h.b.Sec), slow = 1; if (close) { zoom = true; if (fp) cam.To(new Vector3(w == 0 ? -.25f : -.30f, rubber ? .20f : .25f, w == 0 ? -.10f : .10f), new Vector3(.02f, .05f, 0), 46, .22f, .10f); else if (rubber) cam.To(new Vector3(.22f * -side, .21f, -.50f), new Vector3(.01f * -side, .045f, .01f), 33, .22f, .5f); else cam.To(new Vector3(.36f * -side, .31f, -.74f), new Vector3(.02f * -side, .055f, .02f), 36, .26f, .5f); Snd("flap", .5f); }
        o.Go(Acting.Coil, 3); o.Face(3); b.Face(3); Look(w, t.transform.position);
        while (!t.Done || !m.Done)
        {
            float up = t.Turned; bool edge = close && !t.Done && up > 50 && up < 122; if (edge) slowT += Real.Dt; if (slowT > 1.5f) edge = false; slow = Mathf.MoveTowards(slow, edge ? (tight ? .16f : .55f) : 1, Real.Dt * (edge ? 12 : 5)); pace = slow; Look(w, t.transform.position); cam.Focus(t.transform.localPosition);
            if (edge && !shout) { shout = true; Say(1 - w, "어, 어, 어어어!", "어어? 어어어!"); }
            if (h.flip && !gone && t.Clock > h.flipAt + .02f) { gone = true; }
            if (t.Done && t.Clock - Time.deltaTime < h.a.Sec + .001f) { Snd("tok", .75f, 1.05f); puffs.Dust(new Vector2(t.transform.localPosition.x, t.transform.localPosition.z), .3f, 8); if (h.flip) break; }
            yield return null;
        }
        pace = 1; Snd("tok", .4f, 1.3f); me.shake = him.shake = 0; hud.Hands(rule); if (h.flip) yield return Flipped(w, foe, id); else yield return Stayed(w, foe, id, h);
    }
    // 친 자리에서 동그라미가 확 퍼지고 패드가 덜컥 울림
    IEnumerator Shock(Vector2 at, float k)
    {
        var g = Pad.Gm; g?.SetMotorSpeeds(.5f * k, .9f * k); for (float t = 0; t < .20f; t += Real.Dt) { float u = t / .20f, e = 1 - (1 - u) * (1 - u); ring.Set(at, Mathf.Lerp(.04f, .09f + .09f * k, e), new Color(1, 1, 1, .55f * (1 - u))); yield return null; } ring.Hide(); g?.SetMotorSpeeds(0, 0);
    }
    public Rule.Hit last;

    IEnumerator Flipped(int w, int foe, int id)
    {
        phase = "넘어감"; var b = Body(w); var o = Body(1 - w); bool king = rule.all[foe].King; hud.Big("", 1.15f, w == 0 ? new Color32(255, 226, 92, 255) : (Color)new Color32(255, 247, 226, 255)); Snd(w == 0 ? "win" : "lose", .55f, 1.12f); cam.Shake(.35f); puffs.Ring(new Vector2(card[foe].transform.localPosition.x, card[foe].transform.localPosition.z), .5f);
        b.Go(Acting.Coil, 4, .8f); yield return new WaitForSeconds(.13f); float side = w == 0 ? -1 : 1; zoom = false; Eye(false); /* 안 끄면 만세하는 내 몸이 안 보임 */ cam.To(new Vector3(side * .04f, .80f, -2.75f), new Vector3(side * .10f, .80f, 0), 38, 0); b.Go(Acting.Cheer, 3.2f, .5f); b.Face(2); o.Go(Acting.Shock, 3, .5f); o.Face(3); StartCoroutine(Hop(b, king ? 3 : 2)); Root(w, .02f, .15f); b.See(stage.TransformPoint(new Vector3(side * .3f, 1.3f, -1.4f))); o.See(card[foe].transform.position);
        if (w == 0) Say(0, "됐다!", "앗싸, 내 거!", "오예, 넘어갔다!"); else Say(1, "앗싸, 내 거!", "모서리 쳐야 돼.", "이거 내 거."); yield return new WaitForSeconds(1.15f);
        if (w == 0) Say(1, king ? "내 왕딱지..." : "아, 그거 아끼던 건데.", king ? "왕딱지가 넘어가?" : "어떻게 했어?", king ? "아 진짜." : "한 번만 봐줘."); else Say(0, "아, 내 딱지.", "아, 진짜.", "한 장 뺏겼다."); o.Face(4); o.Go(Acting.Sulk); yield return new WaitForSeconds(.35f);
        // 주워 감
        hud.Hands(rule); StartCoroutine(Tidy(1 - w)); yield return PickUp(w, foe, id); yield return new WaitForSeconds(.10f); Suspicious(w, id); o.Face(0); b.Face(0);
    }

    IEnumerator Stayed(int w, int foe, int id, Rule.Hit h)
    {
        phase = "안 넘어감"; var b = Body(w); var o = Body(1 - w); bool near = h.peak > 52; if (h.far) card[id].Lie(h.stop, h.yaw, h.face, .3f, 0, .3f); else card[id].Lie(rule.at, rule.yaw, rule.face, rule.gap, rule.lift, .3f); bool was = zoom || fp; zoom = false; Eye(false); cam.To(new Vector3(w == 0 ? -.10f : .10f, .84f, -2.45f), new Vector3(0, .62f, 0), 38, was ? 0 : .55f); b.Go(near ? Acting.Shock : Acting.Low, 3, .55f); b.Face(near ? 3 : 4); o.Face(near ? 3 : 2); o.Go(Acting.Watch); Root(w, 0, .25f);
        if (near) { if (w == 0) Say(0, "아, 아까비!", "으, 거의 다 넘어갔는데."); else Say(1, "아, 아까비!", "아, 옆을 쳤네."); yield return new WaitForSeconds(.9f); if (w == 1) { o.Go(Acting.Coil); o.Face(2); Say(0, "휴, 살았다.", "하마터면."); yield return new WaitForSeconds(.5f); } }
        else { if (Random.value < .6f) { if (w == 0) Say(1, "파리 잡냐?", "하나도 안 움직이네.", "옆을 쳐야지 바보야."); else Say(1, "야, 네 발에 걸렸잖아. 무효.", "아, 팔 아파.", "이번 건 연습."); } yield return new WaitForSeconds(.65f); }
        Suspicious(w, id); b.Face(0); o.Face(0); if (h.far) { yield return Fetch(w, foe, id); yield break; }
        // 딱지가 옮겨 간 데로 둘 다 자리를 다시 잡고, 맞은 딱지는 주인이 도로 집어 감
        spot = rule.mid; b.Go(Acting.Watch); b.See(At(rule.at)); yield return PickUp(1 - w, foe);
    }

    // 너무 멀리 튄 딱지는 가까운 애가 주워다 가운데 다시 놓음
    IEnumerator Fetch(int w, int foe, int id)
    {
        int who = On(card[id].transform.position).x < spot.x ? 0 : 1; var b = Body(who);
        if (w == 0 && who == 0) Say(1, "야, 어디까지 날아가냐. 가운데 다시 놔.", "너무 멀리 갔다. 여기다 다시 놔."); else if (w == 0) Say(1, "야, 내 발밑까지 왔다. 가운데 놓는다.", "어디까지 날아오냐. 가운데 놓는다.");
        else if (who == 1) Say(1, "어이쿠, 너무 멀리 갔다. 가운데 다시 놓을게.", "잠깐, 이건 가운데 놓고 하자."); else Say(1, "어, 그리로 갔네. 가운데 좀 놔 줘.", "야, 그거 가운데다 좀 놔 줘.");
        yield return new WaitForSeconds(.35f); Body(w).Go(Acting.Watch); yield return PickUp(1 - w, foe); Body(1 - who).Go(Acting.Watch); b.Go(Acting.Pick, 3.2f, .8f); b.See(card[id].transform.position); yield return new WaitForSeconds(Come(who, On(card[id].transform.position))); yield return Reach(b, card[id].transform.position + Up(.03f), .24f); card[id].Hold(b.folk.palm, .10f); Snd("fold", .5f); yield return new WaitForSeconds(.10f);
        Look(who, At(rule.at)); yield return new WaitForSeconds(Come(who, rule.at)); yield return Reach(b, At(rule.at, .05f), .30f); card[id].Lie(rule.at, rule.yaw, rule.face, rule.gap, rule.lift, .16f); Snd("tok", .8f); puffs.Dust(rule.at, .25f, 7); stray[who] = Vector2.zero; spot = rule.mid; StartCoroutine(Let(b)); b.Go(Acting.Watch); yield return new WaitForSeconds(.15f);
    }

    // 젖은 딱지로 쳤으면 가끔 눈치챔. 말려 버림
    void Suspicious(int w, int id) { if (w != 0 || !rule.all[id].wet) return; if (Random.value < .45f) { rule.all[id].wet = false; him.Face(5); Say(1, "어? 이거 왜 축축해? 너 물 묻혔지!", "바닥이 왜 젖었냐? 수상한데."); } }

    IEnumerator Hop(Acting b, int n) { for (int k = 0; k < n; k++) { for (float t = 0; t < .34f; t += Time.deltaTime) { float u = t / .34f; b.hop = .15f * 4 * u * (1 - u); yield return null; } b.hop = 0; b.Kick(1, -1.1f); Snd("press", .35f, 1.3f); yield return new WaitForSeconds(.09f); } }

    IEnumerator Finish(int w)
    {
        phase = "끝남"; var b = Body(w); var o = Body(1 - w); hud.Big(w == 0 ? "이겼다!" : "졌다", 2.0f, w == 0 ? new Color32(255, 226, 92, 255) : (Color)new Color32(214, 226, 240, 255)); Snd(w == 0 ? "win" : "lose", .8f); cam.To(new Vector3(0, .86f, -3.05f), new Vector3(0, .80f, 0), 36, .7f); b.See(o.Head.position); o.See(b.Head.position); b.Face(2); o.Face(4); b.Go(Acting.Cheer, 3.2f, .5f); o.Go(Acting.Sulk); StartCoroutine(Hop(b, 4)); for (int i = 0; i < 3; i++) { puffs.Bits(spot + new Vector2(Random.Range(-.3f, .3f), 0), 14); yield return new WaitForSeconds(.5f); }
        if (Duel.story) { } else if (w == 0) { kings++; Say(1, "한 판만 더 해!", "다 털렸네. 한 판만 더 해."); him.Face(4); me.Go(Acting.Hips); } else { Say(1, "다 땄다. 더 접어 와.", "다 땄다! 또 할 사람?"); him.Go(Acting.Hips); } yield return new WaitForSeconds(.9f);
    }
}
