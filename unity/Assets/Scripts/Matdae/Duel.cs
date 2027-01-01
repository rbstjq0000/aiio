using System.Collections;
using UnityEngine;

// 둘이 마주 보고 하는 놀이의 바탕. 걸어가 마주 서기, 카메라 넘겨받기, 손 뻗기, 말하기, 끝나고 치우기까지 여기서 함
// 자리는 전부 판(stage) 기준: x 나에서 덕배 쪽, y 위, z 안쪽(카메라 반대쪽). 0이 나, 1이 덕배
public abstract class Duel : Thing
{
    public Transform stage; public Acting me, him; public DdakCam cam; public FollowCam walkCam; public Material ringMat, puffMat; public AudioSource ear, mouth0, mouth1, song; public Talk talk; public Hud hud; public float stand = .60f; public bool home = true;      // home이면 처음부터 덕배가 여기 있음
    [HideInInspector] public string phase = ""; public static bool story; public static NamPan nam; /* 사람끼리 할 때만. 나머지는 비어 있음 */ [System.NonSerialized] public int winner = -2; [System.NonSerialized] public float high = .94f;      // 이야기 안이면 한 판만 하고 저절로 끝남. winner는 0 나, 1 상대, -1 비김
    public Pose Seat0 => new Pose(W(Stand_(0)), Quaternion.Euler(0, stage.eulerAngles.y + Turn(0), 0)); public Vector3 Seat1 => W(foot[1]); public float Yaw1 => stage.eulerAngles.y + Turn(1);
    // 덕배 말고 딴 애랑 붙을 때
    readonly System.Collections.Generic.HashSet<Acting> geonA = new System.Collections.Generic.HashSet<Acting>(); public void Doro(Acting a, string who) { foe = who; if (him == a) return; him = a; hisSkin = null; }      // 끝나고 원래 애로
    [System.NonSerialized] public string foe = "덕배"; public void With(Acting a, string who = "덕배") { foe = who; if (him == a) return; him = a; hisSkin = null; if (geonA.Add(a)) a.Step += () => { if (on && him == a) Snd("step", .24f, Random.Range(.8f, 1.0f)); }; }
    public bool Nollim => on; public virtual string Shot => phase; protected virtual bool Free => false; protected Puffs puffs; protected bool on, met; protected float pace = 1; bool hitNow, hitWas, done; protected float songVol; readonly string[] lastSaid = new string[2]; protected readonly Vector3[] foot = new Vector3[2]; protected readonly float[] step = new float[2]; readonly float[] stepV = new float[2], stepNow = new float[2];

    // ── 내 눈 ── 켜면 내 몸은 안 보이고 큰 손만 보임. son은 오른손, left는 왼손
    public Son son, left; protected bool fp; protected virtual float Big => 1; protected virtual Vector3 Arm => new Vector3(.155f, -.15f, -.07f); protected virtual float Elbow => .55f; protected virtual Vector2 Bent => new Vector2(10, 20);      // 손 크기, 눈에서 어깨까지(오른쪽, 위, 앞), 팔꿈치가 벌어지는 만큼, 손목이 꺾이는 끝
    protected void Eye(bool on) { if (fp == on) return; fp = on; if (on) { foreach (var h in new[] { son, left }) if (h) { h.Size(Big); h.body = Arm; h.elbow = Elbow; h.side = Bent.x; h.lift = Bent.y; } } Son.View(me, cam, on, son, left); if (on) cam.Cut(); }
    // 큰 손이 물건을 따라가며 집어 나름
    protected IEnumerator Carry(Transform t, float sec, Vector3 off, Vector2 dir, Son.Pose p, float pitch = 24) { for (float x = 0; x < sec + .22f; x += Time.deltaTime) { if (!fp || !t) break; float u = Mathf.Clamp01((x - sec) / .22f); son.bend = 8; son.Put(t.position + stage.TransformDirection(off + Vector3.up * .04f * u) - Wd(dir) * .14f * u, Wd(dir), p, -22, pitch, p); yield return null; } son.Hide(); }
    protected static Vector2 Dir(float a) => new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)); protected static Vector3 Flat(Vector2 d) => new Vector3(d.x, 0, d.y); protected Vector3 Wd(Vector2 d) => stage.TransformDirection(Flat(d));

    protected Acting Body(int w) => w == 0 ? me : him;
    protected Vector3 W(Vector3 p) => stage.TransformPoint(p); protected Vector3 L(Vector3 p) => stage.InverseTransformPoint(p);
    protected bool Click => hitNow && !hitWas; protected bool Held => hitNow;
    protected static readonly Color Gold = new Color32(255, 226, 92, 255), Cream = new Color32(255, 247, 226, 255), Pale = new Color32(214, 226, 240, 255);

    public override Vector3 Mark => Here ? him.Head.position + Vector3.up * .46f : W(new Vector3(0, .35f, 0));
    public override float Far(Vector3 who) { var p = L(who); return Mathf.Max(0, new Vector2(p.x + .1f, p.z).magnitude - .5f); }

    [System.NonSerialized] public bool sijak;      // 한 번 켜져서 물건을 다 만들어 둔 뒤인가
    protected virtual void Start()
    {
        sijak = true; puffs = new Puffs(stage, puffMat); cam.enabled = false; me.Step += () => { if (on) Snd("step", .30f, Random.Range(.9f, 1.15f)); }; him.Step += () => { if (on) Snd("step", .24f, Random.Range(.8f, 1.0f)); }; foot[1] = L(him.transform.position); var h1 = Stand_(1); if (new Vector2(foot[1].x - h1.x, foot[1].z - h1.z).magnitude > 3) foot[1] = new Vector3(h1.x, foot[1].y, h1.z); /* 합친 거리에서는 상대가 딴 데 서 있음 */ if (home) { him.Snap(Rest); him.Face(0); } else { var h = Stand_(1); foot[1] = new Vector3(h.x, foot[1].y, h.z); }
    }

    protected virtual Acting.Pose Rest => Acting.Squat;      // 놀기 전에 덕배가 하고 있는 자세
    protected abstract IEnumerator Play();
    protected abstract void Keep();                           // cam.keep에 꼭 나와야 하는 것 넣기
    protected virtual void Clean() { }
    protected abstract string[] Hello { get; } protected abstract string[] Again { get; }
    protected virtual Vector3? Via(Vector3 from) => null;
    // 마주 서는 자리. 나란히 서는 놀이는 여기만 바꿈. Fore는 한 발 다가설 때 가는 쪽
    protected virtual Vector3 Stand_(int w) => new Vector3(w == 0 ? -stand : stand, 0, 0); protected virtual float Turn(int w) => w == 0 ? 90 : -90; protected virtual Vector3 Fore(int w) => new Vector3(w == 0 ? 1 : -1, 0, 0);
    protected virtual Vector3[] Way(Vector3 from) => Via(from) is Vector3 v ? new[] { v } : new Vector3[0]; protected virtual Vector3[] HisWay(Vector3 from) => new Vector3[0];
    protected virtual void Tick(float dt) { }
    // 옆으로 돌아서 겨눌 때 덕배 머리가 눈앞을 덮으면 잠깐 안 그림
    bool shy; Renderer[] hisSkin; void Shy() { bool h = on && fp && him.Head && Vector3.Distance(cam.transform.position, him.Head.position + Vector3.up * .10f) < (shy ? .46f : .40f); if (h == shy) return; shy = h; hisSkin ??= him.GetComponentsInChildren<Renderer>(true); foreach (var r in hisSkin) if (r) r.forceRenderingOff = h; }

    void Update()
    {
        hitWas = hitNow; hitNow = Pad.Hit; if (talk && hud) { talk.part = on ? hud.Wide : 0; talk.left = Mathf.Max(hud.Row(0), hud.Corner.x); talk.right = hud.Row(1); if (on) talk.roof = Mathf.Max(170, hud.Corner.y); }
        Shy(); if (!on) { if (!Here || phase == "걸어감") return; var h = me.Head.position; bool near = (h - him.Head.position).sqrMagnitude < 9; him.See(near ? h : W(new Vector3(.1f, 0, 0)), 1); Idle(); return; }
        if (stuck > 0) stuck -= Real.Dt; if (!Pad.mute) Time.timeScale = stuck > 0 ? .02f : pace; if (!Free) for (int i = 0; i < 2; i++) { stepNow[i] = Mathf.SmoothDamp(stepNow[i], step[i], ref stepV[i], .16f); var p = foot[i] + Fore(i) * stepNow[i]; Body(i).transform.position = W(p); }
        cam.keep.Clear(); if (phase != "" && phase != "걸어감") Keep(); Tick(Time.deltaTime); if (song) song.volume = Mathf.MoveTowards(song.volume, songVol * .45f, Real.Dt * .3f);
    }
    // 맞는 순간 멈칫
    float stuck; protected void Thud(float sec) => stuck = Mathf.Max(stuck, sec);
    // 마우스가 화면에서 간 만큼 판 위에서는 얼마인가. n은 손이 미끄러지는 면
    Camera eye_; protected Camera Lens => eye_ ? eye_ : eye_ = cam.GetComponentInChildren<Camera>();
    protected Vector3 Slide(Vector3 at, Vector3 n, Vector2 d, float gain = 1) => stage.InverseTransformVector(Ttara.On(Lens, W(at), stage.TransformDirection(n), d, gain));
    protected Vector2 Slide2(Vector2 at, float y, Vector2 d, float gain = 1) { var v = Slide(new Vector3(at.x, y, at.y), Vector3.up, d, gain); return new Vector2(v.x, v.z); }      // 바닥에서
    // 이어지는 소리
    readonly System.Collections.Generic.Dictionary<string, AudioSource> hums = new System.Collections.Generic.Dictionary<string, AudioSource>();
    protected void Hum(AudioClip c, float vol, float pitch = 1) { if (!hums.TryGetValue(c.name, out var a)) { hums[c.name] = a = gameObject.AddComponent<AudioSource>(); a.clip = c; a.loop = true; a.spatialBlend = 0; a.volume = 0; } if (vol > .003f && !a.isPlaying) a.Play(); a.volume = Mathf.MoveTowards(a.volume, vol, Real.Dt * 4); a.pitch = pitch; if (a.volume <= .002f && a.isPlaying) a.Stop(); }
    protected void Hush() { foreach (var a in hums.Values) { a.volume = 0; a.Stop(); } }
    protected virtual void Idle() { }
    protected bool Here => (him.transform.position - W(foot[1])).sqrMagnitude < .01f;

    // 덕배가 딴 데 있으면 일어나서 걸어옴. 문방구 앞에서는 팽이판이랑 고무 딱지 자리를 왔다 갔다 함
    public static IEnumerator Over(Acting a, Vector3 to, float yaw, Acting.Pose rest, params Vector3[] via)
    {
        a.Off(); a.Face(0); var b = a.transform; to.y = b.position.y; float v = 0, oT = 0; yield return new WaitForSeconds(.25f);
        foreach (var q in via) { var m = q; m.y = to.y; while ((m - b.position).magnitude > .15f && oT < 8) { float dt = Time.deltaTime; oT += dt; v = Mathf.MoveTowards(v, 1.9f, 7 * dt); b.rotation = Quaternion.RotateTowards(b.rotation, Quaternion.LookRotation(m - b.position), 480 * dt); b.position = Vector3.MoveTowards(b.position, m, v * dt); a.folk.speed = v; yield return null; } }
        while ((to - b.position).magnitude > .012f && oT < 12) { float d = (to - b.position).magnitude, dt = Time.deltaTime; oT += dt; v = Mathf.MoveTowards(v, Mathf.Clamp(d * 4.5f, .25f, 1.9f), 7 * dt); b.rotation = Quaternion.RotateTowards(b.rotation, d < .25f ? Quaternion.Euler(0, yaw, 0) : Quaternion.LookRotation(to - b.position), 480 * dt); b.position = Vector3.MoveTowards(b.position, to, v * dt); a.folk.speed = v; yield return null; }
        a.folk.speed = 0; for (oT = 0; oT < 1 && Mathf.Abs(Mathf.DeltaAngle(b.eulerAngles.y, yaw)) > 1; oT += Time.deltaTime) { b.rotation = Quaternion.RotateTowards(b.rotation, Quaternion.Euler(0, yaw, 0), 420 * Time.deltaTime); yield return null; } b.SetPositionAndRotation(to, Quaternion.Euler(0, yaw, 0)); a.Go(rest);
    }

    public override IEnumerator Use(Toucher t)
    {
        phase = "걸어감"; winner = -2; if (!story && !Undong.series) Say(1, met ? Again : Hello); if (!Here) StartCoroutine(Come()); var from = L(t.transform.position); yield return t.Go(W(Stand_(0)), stage.eulerAngles.y + Turn(0), System.Array.ConvertAll(Way(from), W));
        while (coming) yield return null; foot[0] = L(t.transform.position); step[0] = step[1] = stepNow[0] = stepNow[1] = 0; songVol = song ? song.volume : 0; on = true; pace = 1; walkCam.enabled = false; cam.stage = stage; cam.enabled = true; hud.Show(true); while (!Here) yield return null; me.Face(0); me.Go(Acting.Stand); talk.low = false; talk.roof = 170; done = false;
        StartCoroutine(After(.3f, () => Sibeom.Jjokji(hud, Nori_, 5.5f, foe))); StartCoroutine(Loop()); while (!done) { if (Pad.Back && !(nam != null && (winner != -2 || phase == "끝남"))) { StopAllCoroutines(); if (nam != null && winner == -2) nam.nagam = true; break; } if (nam != null && nam.gatda && winner == -2 && phase != "끝남") { StopAllCoroutines(); winner = 0; done = true; break; } yield return null; } if (story && done) for (float e = 0; e < .5f; e += Real.Dt) yield return null;
        phase = ""; on = false; Sibeom.Da(); NolSeong.Geodwo(); Time.timeScale = 1; if (song) song.volume = songVol; me.shake = him.shake = 0; me.Off(); me.Face(0); him.reachW = him.reachW2 = 0; me.hop = him.hop = 0; him.Face(0); him.Go(Rest); him.transform.position = W(foot[1]); talk.Hint(); talk.roof = 24; hud.Show(false); hud.Tag(); hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); hud.Bar(0, -1); hud.Bar(1, -1); stuck = 0; Hush(); Clean(); Eye(false);
        cam.enabled = false; var c = cam.transform; walkCam.Back(c.position, c.rotation, cam.GetComponent<Camera>().fieldOfView); while (me.w > 0) yield return null;
    }
    bool coming; IEnumerator Come() { coming = true; yield return Over(him, W(foot[1]), stage.eulerAngles.y + Turn(1), Rest, System.Array.ConvertAll(HisWay(L(him.transform.position)), W)); coming = false; }
    IEnumerator Loop() { yield return Play(); if (story && winner == -2) winner = -1; done = true; }      // 이기고 지는 게 없는 것도 이야기에서는 끝난 줄 알게. 안 그러면 일어서는 게 다 보임

    // ── 자주 쓰는 것 ──
    protected void Snd(string n, float v = 1, float p = 1) => Sfx.Play(ear, n, v, p);
    // 여러 말 가운데 한 지 제일 오래된 것. 안 한 게 있으면 그중에 아무거나
    static readonly System.Collections.Generic.Dictionary<string, int> said = new System.Collections.Generic.Dictionary<string, int>(); static int saidN;
    public static string Fresh(string[] s) { string best = s[0]; float low = float.MaxValue; foreach (var q in s) { float k = (said.TryGetValue(q, out var n) ? n : -99) + Random.value * .9f; if (k < low) { low = k; best = q; } } said[best] = ++saidN; return best; }
    protected void Say(int w, params string[] s) { var t = Fresh(s); lastSaid[w] = t; talk.Tell(Body(w).Head, t, w == 0, true); Voice.Say(w == 0 ? mouth0 : mouth1, t, w == 0 ? 1.10f : high); }
    // ── 끝났을 때 ── 이기고 진 몸짓이랑 한마디가 애마다 다름(NolSeong, Malssi)
    protected virtual bool Anja => Rest == Hak.Idle_;      // 책상에 앉아서 하는 놀이. 뛰고 누울 자리가 없음
    protected void Igijim(int w, float cam_ = .6f)
    {
        for (int i = 0; i < 2; i++) { var a = Body(i); bool up = i == w; a.Face(up ? 2 : 4); if (Anja) { a.Go(up ? Acting.Cheer : Acting.Sulk, 3, .5f); a.See(Body(1 - i).Head.position); if (up) StartCoroutine(Hop(a, 3)); } else { a.reachW = a.reachW2 = 0; NolSeong.Kkeut(a, up, i * .2f, Quaternion.Slerp(a.transform.rotation, Quaternion.Euler(0, stage.eulerAngles.y + 180, 0), cam_).eulerAngles.y); } }
    }
    // 이긴 쪽 먼저, 그다음 진 쪽. his는 이 놀이에서만 하는 덕배 말(이겼으면 이긴 말, 졌으면 진 말)
    protected IEnumerator Kkeutmal(int w, string[] his = null, float first = .8f)
    {
        yield return new WaitForSeconds(first); if (nam != null) yield break; for (int i = 0; i < 2; i++) { int k = i == 0 ? w : 1 - w; var l = new System.Collections.Generic.List<string>(Malssi.All(k == 0 ? "나" : foe, i == 0 ? "이김" : "짐", Nori_)); if (k == 1 && foe == "덕배" && his != null) l.AddRange(his); if (l.Count == 0 || story && k == 0) continue; Say(k, l.ToArray()); yield return new WaitForSeconds(1.35f); }
    }
    // 성격표대로 말함(Malssi). when은 "이김", "짐", "재촉" 같은 때. 할 말이 없거나 방금 누가 말했으면 안 함. sure면 꼭 함
    protected virtual string Nori_ => GetType().Name; float malT; protected bool Malhae(int w, string when, bool sure = false, string nugu = null) { if (nam != null) return false; /* 사람끼리 할 땐 저절로 말하지 않음 */ if (!sure && (Real.Now < malT || Talking(0) || Talking(1))) return false; var t = Malssi.Neo(Malssi.Get(w == 0 ? "나" : foe, when, Nori_), nugu ?? foe); if (t == "") return false; malT = Real.Now + 1.6f + t.Length * .05f; Say(w, t); return true; }
    protected bool Talking(int w) => talk.Telling(w == 0);
    protected IEnumerator After(float s, System.Action f) { yield return new WaitForSeconds(s); f(); }
    protected IEnumerator Reach(Acting b, Vector3 at, float sec, float arc = .5f)
    {
        int g = ++b.grip; float w0 = b.reachW; var a = w0 > .05f ? b.reach : at; for (float t = 0; t < sec; t += Time.deltaTime) { if (b.grip != g) yield break; float u = Mathf.SmoothStep(0, 1, t / sec); b.reachW = Mathf.Lerp(w0, 1, u); b.reach = Vector3.Lerp(a, at, u) + Vector3.up * (w0 * (a - at).magnitude * arc * Mathf.Sin(u * Mathf.PI)); yield return null; }
        if (b.grip == g) { b.reach = at; b.reachW = 1; }
    }
    protected IEnumerator Let(Acting b, float sec = .25f) { int g = ++b.grip; float w0 = b.reachW, w1 = b.reachW2; for (float t = 0; t < sec; t += Time.deltaTime) { if (b.grip != g) yield break; float k = Mathf.SmoothStep(1, 0, t / sec); b.reachW = w0 * k; b.reachW2 = w1 * k; yield return null; } if (b.grip == g) b.reachW = b.reachW2 = 0; }
    // 여럿이 한꺼번에 뛰면 조금씩 엇갈림. 똑같은 순간에 착지하면 발소리가 다 겹쳐서 지직거림
    static int hopF, hopN; static float hopS;
    protected IEnumerator Hop(Acting b, int n) { if (hopF == Time.frameCount) hopN++; else { hopF = Time.frameCount; hopN = 0; } if (hopN > 0) yield return new WaitForSeconds(Random.Range(.03f, .30f)); for (int k = 0; k < n; k++) { for (float t = 0; t < .34f; t += Time.deltaTime) { float u = t / .34f; b.hop = .15f * 4 * u * (1 - u); yield return null; } b.hop = 0; b.Kick(1, -1.1f); if (Mathf.Abs(Time.time - hopS) > .17f) { hopS = Time.time; Snd("step", .34f, Random.Range(.86f, 1.02f)); } yield return new WaitForSeconds(.09f); } }
    protected void Look(Vector3 world) { me.See(world); him.See(world); }
    protected void Rumble(float k, float sec) => StartCoroutine(Buzz(k, sec));
    IEnumerator Buzz(float k, float sec) { var g = Pad.Gm; if (g == null) yield break; g.SetMotorSpeeds(.5f * k, .9f * k); yield return new RealWait(sec); g.SetMotorSpeeds(0, 0); }

    protected void Add(Vector3 p, float w = .92f) => cam.keep.Add(new Vector4(p.x, p.y, p.z, w));
    protected void Dot(Vector3 p, float q, float w = .92f) { var r = cam.transform.right; Add(p + r * q, w); Add(p - r * q, w); Add(p + Vector3.up * q * .4f, w); Add(p - Vector3.up * q * .4f, w); }
    protected void Who(int w, bool hand = false) { var b = Body(w); var r = cam.transform.right; var h = b.Head.position; Add(h + Vector3.up * (.29f + (Talking(w) ? .26f : 0))); Add(h + r * .16f); Add(h - r * .16f); if (hand) Dot(b.Palm, .08f); }

    // 옆으로 늘어선 것 가운데 하나 고르기. 마우스로 밀거나 휠로 옮기고 왼쪽 단추로 정함. show는 매 화면마다 불림
    protected int picked;
    protected IEnumerator Pick(int n, int start, float wide, System.Action<int, float> show, System.Action<int> moved)
    {
        float x = start, ss = 0; int at = start, was = -1; bool armed = false;      // 사람끼리면 12초 안에 고름. 안 고르면 지금 것으로
        while (true)
        {
            float dt = Time.deltaTime; x = Mathf.Clamp(x + Pad.Aim(dt).x / wide, -.35f, n - .65f); int d = Pad.Wheel; if (d != 0) x = (at + d + n) % n; int near = Mathf.Clamp(Mathf.RoundToInt(x), 0, n - 1); if (Mathf.Abs(x - near) < Mathf.Abs(x - at) - .16f) at = near;
            if (at != was) { was = at; Snd("fold", .24f, 1.35f); moved(at); } show(at, dt); if (!hitNow) armed = true; if (armed && Click || nam != null && (ss += dt) > 12) break; yield return null;
        }
        picked = at;
    }
}
