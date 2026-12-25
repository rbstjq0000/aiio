using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 문방구 앞 미니카 경주. 부품을 골라 끼우고, 출발 소리에 맞춰 놓고, 줄 바꾸는 데서 트랙이 안 흔들리게 손으로 눌러 줌. 두 번 먼저 이기면 끝
// 놀 때는 내 눈으로 봄. 출발은 차를 쥐고 있다가 앞(오른쪽)으로 밀면서 놓고, 달릴 때는 손을 들썩이는 데로 옮겨서 차가 지날 때 꾹 누름
// 규칙은 MiniRule. 여기는 손, 카메라, 소리. 판(stage)은 트랙 한가운데 바닥이고 둘은 안쪽(가게 쪽)에 나란히 섬
public class Mini : Duel
{
    public Material carMat; public Mesh[] parts; public Sprite[] marks; Sprite[] icons; public MiniRule rule; readonly Dictionary<string, Mesh> mesh = new Dictionary<string, Mesh>(); public readonly Mini4[] set = { new Mini4(0, 0, 0), new Mini4(1, 1, 0) }; readonly Car[] view = new Car[2]; readonly Transform[] cell = new Transform[2]; Ring ring, goal, mine; float ringY; readonly AudioSource[] hum = new AudioSource[2]; public readonly int[] score = new int[2]; public const int Goal = 2; public const float Ground = -.2785f, Back_ = .99f;
    [HideInInspector] public string last = ""; [HideInInspector] public int sneaks, good, bad; [HideInInspector] public float clock = -9; [HideInInspector] public bool away; [HideInInspector] public Vector2 palm = new Vector2(.2f, .55f), spot; public const float Near_ = .085f;

    // ── 차 한 대 ── 몸통이랑 도는 바퀴 넷. 앞이 +z
    public class Car
    {
        public readonly Transform t, body; readonly Mini g; readonly MeshFilter shell; readonly MeshFilter[] wh = new MeshFilter[4]; float turn, hop = 9, tilt; public float R = .013f; static readonly float[] Rs = { .0130f, .0136f, .0158f };
        public Car(Mini g) { this.g = g; t = new GameObject("미니카").transform; t.SetParent(g.stage, false); body = new GameObject("차").transform; body.SetParent(t, false); shell = g.Bit("car0", body); for (int i = 0; i < 4; i++) { wh[i] = g.Bit("wh0", body); wh[i].transform.localPosition = new Vector3(i % 2 == 0 ? -.0365f : .0365f, .013f, i < 2 ? .040f : -.040f); } }
        public void Set(Mini4 m, bool wheels = true) { shell.sharedMesh = g.mesh["car" + m.body]; for (int i = 0; i < 4; i++) { wh[i].gameObject.SetActive(wheels); wh[i].sharedMesh = g.mesh["wh" + m.wheel]; } R = Rs[m.wheel]; body.localPosition = Vector3.up * (R - .013f); }
        public void Roll(float d) { turn += d / R * Mathf.Rad2Deg; for (int i = 0; i < 4; i++) wh[i].transform.localRotation = Quaternion.Euler(turn, i % 2 == 0 ? 180 : 0, 0); }
        public void Bump(float k) { hop = 0; tilt = k; }
        public void On(MiniRule.Car c, float dt)
        {
            var a = MiniTrack.At(c.lane, c.s, out _); float e = .03f, l = MiniTrack.Lap(c.lane); var b = c.s + e < l ? MiniTrack.At(c.lane, c.s + e, out _) : MiniTrack.At((c.lane + 1) % 3, c.s + e - l, out _); var z = c.s - e > 0 ? MiniTrack.At(c.lane, c.s - e, out _) : a - (b - a); var d = (b - z).normalized; hop += dt; float h = hop < .26f ? Mathf.Sin(hop / .26f * Mathf.PI) * .030f * tilt : 0; float w = Mathf.Sin(Time.time * 47 + l) * .6f * Mathf.Clamp01(c.v / 2);
            t.localPosition = a + Vector3.up * h; t.localRotation = Quaternion.LookRotation(d) * Quaternion.Euler(h * -500 * tilt, w, hop < .3f ? Mathf.Sin(hop * 40) * 7 * tilt : 0); Roll(c.v * dt);
        }
    }
    MeshFilter Bit(string n, Transform p) { var o = new GameObject(n); o.transform.SetParent(p, false); var i = new GameObject("모양"); i.transform.SetParent(o.transform, false); i.transform.localRotation = Quaternion.Euler(0, Flip, 0); var f = i.AddComponent<MeshFilter>(); f.sharedMesh = mesh[n]; i.AddComponent<MeshRenderer>().sharedMaterial = carMat; return f; } public float Flip = 0;

    protected override float Big => 1.5f;
    protected override string[] Hello => new[] { "문방구 아저씨가 트랙 깔아 놨다. 붙자!" }; protected override string[] Again => new[] { "또 달려? 건전지 있냐?", "이번엔 모터 바꿔 왔다." };
    protected override Acting.Pose Rest => Acting.Watch; protected override Vector3 Stand_(int w) => new Vector3(w == 0 ? -.36f : .40f, 0, Back_); protected override float Turn(int w) => 180; protected override Vector3 Fore(int w) => new Vector3(0, 0, -1);
    static Vector3[] Round_(Vector3 from, float x) { if (from.z > .92f) return new Vector3[0]; float s = from.x < 0 ? -2.02f : 2.02f; var l = new List<Vector3>(); if (from.z < -.2f && Mathf.Abs(from.x) < 1.9f) l.Add(new Vector3(s, 0, Mathf.Min(from.z, -1.1f))); l.Add(new Vector3(s, 0, Back_ + .02f)); return l.ToArray(); }
    protected override Vector3[] Way(Vector3 from) => Round_(from, 0); protected override Vector3[] HisWay(Vector3 from) => Round_(from, 0);
    public override float Far(Vector3 who) { var p = L(who); float x = Mathf.Max(0, Mathf.Abs(p.x) - 1.68f), z = Mathf.Max(0, Mathf.Abs(p.z - .085f) - .85f); return Mathf.Max(0, Mathf.Sqrt(x * x + z * z) - .1f); } public override Vector3 Mark => Here ? him.Head.position + Vector3.up * .46f : W(new Vector3(0, .30f, .2f));

    protected override void Start()
    {
        foreach (var m in parts) mesh[m.name] = m; ring = new Ring(stage, ringMat, (x, z) => ringY, 1); mine = new Ring(stage, ringMat, (x, z) => .125f, 2); goal = new Ring(stage, ringMat, (x, z) => ringY, 1); for (int i = 0; i < 2; i++) { hum[i] = Hum(i); view[i] = new Car(this); cell[i] = Bit("bat" + 0, stage).transform.parent; } base.Start(); Park();
    }
    void Park() { for (int i = 0; i < 2; i++) { view[i].Set(set[i]); view[i].t.localPosition = Bench(i); view[i].t.localRotation = Quaternion.Euler(0, 180 + (i == 0 ? 8 : -12), 0); cell[i].localPosition = Bench(i) + new Vector3(.10f, 0, .03f); cell[i].localRotation = Quaternion.Euler(0, 70, 0); } }
    static Vector3 Bench(int w) => new Vector3(w == 0 ? -.12f : .44f, -.004f, .835f); static Vector3 Fan(int i) => new Vector3(-.62f + (2 - i) * .145f, -.004f, .835f);
    AudioSource Hum(int k)
    {
        var a = gameObject.AddComponent<AudioSource>(); a.loop = true; a.playOnAwake = false; a.spatialBlend = 0; a.volume = 0; const int R = 32000; var d = new float[R]; float lo = 0; var q = new System.Random(4 + k); float f = k == 0 ? 392 : 370;
        for (int i = 0; i < R; i++) { float t = i / (float)R, p = t * f; lo += ((float)q.NextDouble() * 2 - 1 - lo) * .3f; float saw = 2 * (p - Mathf.Floor(p + .5f)); d[i] = (saw * .16f + Mathf.Sin(t * 2 * Mathf.PI * f * 2) * .16f + Mathf.Sin(t * 2 * Mathf.PI * f * 5) * .05f + lo * .30f) * (.86f + .14f * Mathf.Sin(t * 2 * Mathf.PI * 31)); } a.clip = AudioClip.Create("모터" + k, R, 1, R, false); a.clip.SetData(d, 0); return a;
    }
    void Buzz(int w, float v, float loud) { var a = hum[w]; if (loud <= 0) { a.volume = Mathf.MoveTowards(a.volume, 0, Time.unscaledDeltaTime); if (a.volume <= 0) a.Stop(); return; } if (!a.isPlaying) a.Play(); a.pitch = Mathf.Lerp(.45f, 1.45f, v / 3.6f) * Mathf.Lerp(.55f, 1, pace); a.volume = Mathf.MoveTowards(a.volume, loud, Time.unscaledDeltaTime); }

    static readonly Acting.Pose Low_ = new Acting.Pose().Hip(0, -.10f, -.06f, 8).Back(6, 0, 0, 4, 0, 0).Head(6).Hand(.15f, .42f, .20f, -.15f, .42f, .20f).Elbow(1.4f, 1.4f, .2f, .2f).Foot(.04f, 0, .02f, -.04f, 0, .02f).Tip(0, 0, 12, -12);
    static readonly Acting.Pose Lean_ = new Acting.Pose().Hip(0, -.075f, .02f, 34).Back(20, 0, 0, 14, 0, 0).Head(-40).Hand(.14f, .50f, .34f, -.14f, .50f, .34f).Elbow(1.2f, 1.2f, .2f, .2f).Foot(.035f, 0, -.04f, -.035f, 0, .06f).Tip(8, 0, 10, -10), Deep = new Acting.Pose().Hip(0, -.110f, .06f, 46).Back(24, 0, 0, 18, 0, 0).Head(-24).Hand(.14f, .44f, .46f, -.14f, .44f, .46f).Elbow(1.0f, 1.0f, .2f, .2f).Foot(.035f, 0, -.09f, -.035f, 0, .07f).Tip(18, 0, 10, -10);

    bool near; Vector3 hot; float wide = 1;
    protected override void Keep()
    {
        if (fp) return; if (phase == "부품") { for (int i = 0; i < 3; i++) Dot(W(Fan(i)), .07f, .70f); Dot(W(Bench(0)), .08f, .80f); return; }
        if (near) { Dot(hot, .10f, .85f); return; } if (phase == "준비") { for (int w = 0; w < 2; w++) Dot(view[w].t.position, .09f, .74f); Who(0); Who(1); return; }
        if (phase == "달리기") { for (int i = 0; i < 4; i++) Add(W(new Vector3((i % 2 * 2 - 1) * 1.50f, 0, (i / 2 * 2 - 1) * .66f)), .97f); return; } Who(0); Who(1);
    }
    IEnumerator Slide(int w, float x, float sec) { float a = foot[w].x; for (float t = 0; t < sec; t += Time.deltaTime) { foot[w].x = Mathf.SmoothStep(a, x, t / sec); yield return null; } foot[w].x = x; }

    protected override IEnumerator Play()
    {
        while (true)
        {
            score[0] = score[1] = 0; if (hud.icons != marks) { icons = hud.icons; hud.icons = marks; } Marks(); near = false; Eye(false); phase = "인사"; me.Go(Lean_); him.Go(Acting.Hips); me.Face(0); him.Face(0); me.See(W(Vector3.zero)); cam.To(new Vector3(.02f, .95f, -1.55f), new Vector3(.02f, .28f, .55f), 42, 0); yield return new WaitForSeconds(.5f);
            if (!met) { Say(1, "여섯 바퀴다. 날아가면 진다."); yield return new WaitForSeconds(2.0f); met = true; } yield return Build(); int n = 0;
            while (score[0] < Goal && score[1] < Goal)
            {
                yield return Race(n++); if (score[0] >= Goal || score[1] >= Goal) break; phase = "사이"; talk.Hint("왼쪽 단추", "바로 달리기", "Q", "부품 갈기"); bool armed = false; while (true) { if (!Held) armed = true; if (armed && Click || Pad.Use) break; if (Pad.Again) { yield return Build(); break; } yield return null; } talk.Hint();
            }
            yield return Finish(score[0] >= Goal ? 0 : 1); phase = "끝"; talk.Hint("E", "한 판 더", "Esc", "그만하기"); while (!Pad.Use) yield return null; talk.Hint(); set[1].weak = false; Park();
        }
    }
    void Marks() { for (int s = 0; s < 2; s++) { int w = s; hud.Set(s, Goal, set[w].body, i => new Color(1, 1, 1, i < score[w] ? 1 : .26f), 104); } }

    // ── 부품 끼우기 ── 트랙 뒤 남는 판자 위에 늘어놓고 고름
    IEnumerator Build()
    {
        phase = "부품"; near = false; Park(); view[0].t.gameObject.SetActive(false); StartCoroutine(Slide(0, -.36f, .4f)); StartCoroutine(Slide(1, .44f, .4f)); me.Go(Low_); him.Go(Low_); me.Face(0); him.Face(0); Eye(true); cam.To(new Vector3(-.40f, .38f, 1.12f), new Vector3(-.40f, .0f, .80f), 58, .7f, .10f); var tip = new Vector3(-.5f, .2f, .95f); var t = new Mini4(set[0].body, set[0].motor, set[0].wheel); swapped = false; watch = Random.Range(1.6f, 3); away = false; build = true; StartCoroutine(Watch()); yield return new WaitForSeconds(.4f);
        string[] what = { "몸통 고르기", "모터 고르기", "바퀴 고르기" }, pre = { "car", "mo", "wh" }; string[][] name = { Mini4.Bodies, Mini4.Motors, Mini4.Wheels }, say = { Mini4.BodySay, Mini4.MotorSay, Mini4.WheelSay }; Transform shell = null; var spot = Bench(0);
        for (int k = 0; k < 3; k++)
        {
            var o = new Transform[3]; float low = k == 2 ? .014f : 0; var lie = Quaternion.Euler(0, k == 0 ? 180 : k == 1 ? 200 : 60, 0); for (int i = 0; i < 3; i++) { o[i] = Bit(pre[k] + i, stage).transform.parent; o[i].localRotation = lie; StartCoroutine(Fly(o[i], new Vector3(-1.1f, .15f, .9f), Fan(i) + Vector3.up * low, .26f, .06f)); Snd("click", .3f, 1.2f + .1f * i); yield return new WaitForSeconds(.06f); }
            yield return new WaitForSeconds(.24f); talk.Hint("마우스", what[k], "왼쪽 단추", "끼우기"); int[] now = { t.body, t.motor, t.wheel }; me.grip++; me.reach = me.Palm; int kk = k; float big = k == 0 ? 1.0f : 2.2f;
            yield return Pick(3, now[k], .14f, (at, dt) =>
            {
                for (int i = 0; i < 3; i++) { o[i].localPosition = Vector3.Lerp(o[i].localPosition, Fan(i) + Vector3.up * (low * (i == at ? big : 1) + (i == at ? .045f : 0)), 1 - Mathf.Exp(-14 * dt)); o[i].localScale = Vector3.Lerp(o[i].localScale, Vector3.one * (i == at ? big : kk == 0 ? .92f : 1.6f), 1 - Mathf.Exp(-12 * dt)); o[i].localRotation = Quaternion.Slerp(o[i].localRotation, i == at ? Quaternion.Euler(-14, Time.time * 55 % 360, 0) : lie, 1 - Mathf.Exp(-10 * dt)); }
                me.reach = Vector3.Lerp(me.reach, W(Fan(at) + new Vector3(.01f, .10f, .06f)), 1 - Mathf.Exp(-10 * dt)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 3.5f); tip = Vector3.Lerp(tip, o[at].localPosition + new Vector3(.004f, .030f * o[at].localScale.x, .010f), 1 - Mathf.Exp(-13 * dt)); Tip(tip); me.See(o[at].position); cam.Focus(Fan(at));
            }, at => hud.Tag(name[kk][at], say[kk][at]));
            int c = picked; if (k == 0) t.body = c; else if (k == 1) t.motor = c; else t.wheel = c; for (int i = 0; i < 3; i++) if (i != c) StartCoroutine(Gone(o[i], new Vector3(-1.1f, .12f, .9f)));
            var from = o[c].localPosition; var fr = o[c].localRotation; var fs = o[c].localScale; var face = Quaternion.Euler(0, 180, 0); for (float x = 0; x < .30f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .30f); o[c].localPosition = Vector3.Lerp(from, spot + Vector3.up * (k == 1 ? .010f : 0), u) + Vector3.up * .07f * 4 * u * (1 - u); o[c].localRotation = Quaternion.Slerp(fr, face, u); o[c].localScale = Vector3.Lerp(fs, Vector3.one, u); if (k == 1 && shell) { shell.localPosition = spot + Vector3.up * .055f * Mathf.Sin(u * Mathf.PI * .9f); shell.localRotation = face * Quaternion.Euler(-34 * Mathf.Sin(u * Mathf.PI * .9f), 0, 0); } me.reach = W(o[c].localPosition + new Vector3(0, .06f, .04f)); me.reachW = 1; tip = o[c].localPosition + new Vector3(.004f, .030f, .010f); Tip(tip); yield return null; }
            if (k == 0) { shell = o[c]; shell.localPosition = spot; shell.localRotation = face; Snd("clack", .5f, .9f); } else if (k == 1) { shell.localPosition = spot; shell.localRotation = face; Destroy(o[c].gameObject); Snd("click", .9f, .8f); cam.Punch(.5f); } else { Destroy(o[c].gameObject); Destroy(shell.gameObject); Snd("click", .8f, 1.3f); }
            var q = k == 2 ? view[0].t : shell; if (k == 2) { set[0] = t; view[0].t.gameObject.SetActive(true); view[0].Set(t); q.localPosition = spot; q.localRotation = face; } for (float x = 0; x < .14f; x += Time.deltaTime) { float z = .14f * Mathf.Sin(x / .14f * Mathf.PI); q.localScale = new Vector3(1 + z, 1 - z, 1 + z); yield return null; } q.localScale = Vector3.one;
        }
        build = false; talk.Hint(); hud.Tag(Mini4.Bodies[t.body], Mini4.Motors[t.motor] + " · " + Mini4.Wheels[t.wheel]); Buzz(0, 3, .10f); for (float x = 0; x < .8f; x += Time.deltaTime) { Buzz(0, 1 + 4 * x, .10f); view[0].Roll(x * 4 * Time.deltaTime); view[0].t.localPosition = spot + Vector3.up * (.05f * Mathf.Sin(Mathf.Clamp01(x / .8f) * Mathf.PI)); me.reach = W(view[0].t.localPosition + new Vector3(0, .055f, .03f)); Top(view[0].t.localPosition); yield return null; } son.Hide(); view[0].t.localPosition = spot; hum[0].Stop(); me.Face(2); hud.Tag(); StartCoroutine(Let(me));
        if (!swapped) { bool weak = set[1].weak; if (Random.value < .6f || score[0] + score[1] == 0) set[1] = new Mini4((t.body + Random.Range(1, 3)) % 3, Random.Range(0, 3), Random.Range(0, 3)) { weak = weak }; view[1].Set(set[1]); } Marks(); me.Face(0); yield return new WaitForSeconds(.2f);
    }
    // 부품 고르는 동안 덕배가 딴 데 보면 건전지를 다 쓴 걸로 바꿔치기할 수 있음
    bool build, swapped; float watch; IEnumerator Watch()
    {
        while (build)
        {
            watch -= Time.deltaTime; if (watch < 0) { away = !away; watch = away ? Random.Range(2.0f, 3.0f) : Random.Range(3, 5); if (away) { him.See(W(new Vector3(1.8f, .8f, 1.6f))); if (!Talking(1)) Say(1, "아저씨, 이거 얼마예요?", "어, 뽑기 새로 들어왔다.", "저거 신상이네."); } } if (!away) him.See(view[1].t.position);
            if (away && !swapped && !set[1].weak) talk.Mark(cell[1].position + Vector3.up * .06f, "R", "다 쓴 건전지로 바꾸기"); if (Pad.Sneak && !swapped && !set[1].weak) { swapped = true; sneaks++; bool seen = !away; int g = ++me.grip; for (float x = 0; x < .5f; x += Time.deltaTime) { me.reach2 = Vector3.Lerp(me.reach2, cell[1].position + Vector3.up * .04f, 1 - Mathf.Exp(-12 * Time.deltaTime)); me.reachW2 = Mathf.Clamp01(x * 5); yield return null; } if (!seen) { Snd("click", .5f, .7f); cell[1].GetComponentInChildren<MeshFilter>().sharedMesh = mesh["bat1"]; set[1].weak = true; last = "건전지 바꿔치기"; } else { hud.Big("반칙!", 1.0f, Gold); Snd("desk", .7f); him.Face(6); me.Face(3); Say(1, "야! 내 건전지에 손대지 마!", "뭐 하냐? 반칙이야!"); late0 = .45f; last = "바꾸다 걸림"; StartCoroutine(After(1.6f, () => { if (on) Say(1, "벌로 너 늦게 출발해."); him.Face(5); })); } for (float x = 0; x < .25f; x += Time.deltaTime) { me.reachW2 = 1 - x / .25f; yield return null; } me.reachW2 = 0; } yield return null;
        }
        away = false;
    }
    float late0; void Tip(Vector3 p) { son.bend = 6; son.Put(W(p), Wd(new Vector2(-.2f, -1)), Son.Pinch, -18, 22, Son.Pinch); }
    // 차를 위에서 감아쥔 손
    void Top(Vector3 p) { son.bend = 10; son.Palm(W(p + new Vector3(.004f, .058f, .018f)), stage.TransformDirection(new Vector3(-.15f, -.28f, -1).normalized), stage.TransformDirection(new Vector3(0, 1, -.25f)), Son.Grab); }
    IEnumerator Fly(Transform t, Vector3 a, Vector3 b, float sec, float high) { for (float x = 0; x < sec; x += Time.deltaTime) { if (!t) yield break; float u = 1 - Mathf.Pow(1 - x / sec, 3); t.localPosition = Vector3.Lerp(a, b, u) + Vector3.up * high * 4 * u * (1 - u); yield return null; } if (t) t.localPosition = b; }
    IEnumerator Gone(Transform o, Vector3 to) { yield return Fly(o, o.localPosition, to, .26f, .05f); if (o) Destroy(o.gameObject); }

    // ── 한 번 달리기 ──
    IEnumerator Race(int n)
    {
        int la = n % 2, lb = 1 - la; near = false; bool again = true; int fouls = 0; var back = Quaternion.LookRotation(Vector3.left); hud.Tag();
        while (again)
        {
            // 차를 들고 출발선 위에 섬
            again = false; phase = "준비"; clock = -9; rule = new MiniRule((uint)Random.Range(1, int.MaxValue), set[0], set[1], la, lb); StartCoroutine(Slide(0, -.86f, .7f)); StartCoroutine(Slide(1, -.26f, .7f)); me.Go(Lean_, 3); him.Go(Lean_, 3); me.Face(5); him.Face(5); Eye(true); cam.To(new Vector3(-.72f, .33f, .94f), new Vector3(-.68f, .03f, .58f), 60, .7f, .10f); var push = new Queue<(float t, Vector2 v)>(); var a = new[] { view[0].t.localPosition, view[1].t.localPosition }; var r = new[] { view[0].t.localRotation, view[1].t.localRotation }; var line = new[] { MiniTrack.At(la, 0, out _), MiniTrack.At(lb, 0, out _) }; Snd("rustle", .4f, 1.3f);
            for (float x = 0; x < .8f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .8f); for (int w = 0; w < 2; w++) { view[w].t.localPosition = Vector3.Lerp(a[w], line[w] + Vector3.up * .085f, u) + Vector3.up * .06f * 4 * u * (1 - u); view[w].t.localRotation = Quaternion.Slerp(r[w], back, u); Grab(w, view[w].t.localPosition, Mathf.Clamp01(x * 4)); } yield return null; }
            talk.Hint("왼쪽 단추", "누르고 있다가", "마우스", "출발 하면 오른쪽으로 밀면서 놓기"); float t0 = 0; while (!Held) { t0 += Time.deltaTime; for (int w = 0; w < 2; w++) { view[w].t.localPosition = line[w] + Vector3.up * (.085f + .004f * Mathf.Sin(Time.time * 5 + w)); Grab(w, view[w].t.localPosition, 1); } if (t0 > 5) { t0 = 0; Say(1, "빨리 잡아라.", "뭐 해, 안 달려?"); } yield return null; }
            // 셋 둘 하나 출발. 소리에 맞춰 떼면 됨. 먼저 놓으면 다시
            const float beat = .62f; float t = -3 * beat - .3f, hisAt = Mathf.Max(.02f, .12f + (Random.value + Random.value - 1) * .16f); int said = 0; bool let = false, his = false; string[] cry = { "셋!", "둘!", "하나!", "출발!" }; for (int w = 0; w < 2; w++) hum[w].Stop();
            while (!let || !his)
            {
                float dt = Time.deltaTime; t += dt; clock = t; push.Enqueue((Time.unscaledTime, Pad.Stroke())); while (push.Count > 0 && Time.unscaledTime - push.Peek().t > .09f) push.Dequeue(); int s = t < -3 * beat ? 0 : Mathf.Min(4, (int)((t + 3 * beat) / beat) + 1); if (s > said) { said = s; hud.Big(cry[s - 1], s == 4 ? .7f : .38f, s == 4 ? Gold : Cream); Voice.Say(mouth1, cry[s - 1], .94f); Snd(s == 4 ? "ttakbig" : "tok", s == 4 ? .5f : .6f); cam.Shake(s == 4 ? .3f : .08f); if (s == 4) { me.Face(6); him.Face(6); } }
                for (int w = 0; w < 2; w++) if (w == 0 ? !let : !his) { view[w].t.localPosition = line[w] + Vector3.up * (.075f + .003f * Mathf.Sin(Time.time * 60 + w)); view[w].Roll(3 * dt); Grab(w, view[w].t.localPosition, 1); Buzz(w, 3.6f, .055f); }
                if (!let && (!Held || t > .9f)) { if (t < -.10f) { again = true; fouls++; break; } let = true; float late = Mathf.Max(0, t); var ps = Vector2.zero; foreach (var q in push) ps += q.v; float shove = Mathf.InverseLerp(.10f, .80f, ps.x / .09f) * Mathf.Clamp01(1.3f - Mathf.Abs(Mathf.Atan2(ps.y, Mathf.Max(.0001f, ps.x)) * Mathf.Rad2Deg) / 45); last = $"놓은 때 {t:0.00} 민 세기 {shove:0.00}"; string sb = shove > .66f ? "힘껏 밀어 줌" : shove > .25f ? "살짝 밀어 줌" : "밀지 않고 놓음"; hud.Tag(t < .10f ? "제때 놓음" : t < .22f ? "조금 늦음" : "늦게 놓음", sb); rule.Drop(0, late + late0, shove); late0 = 0; StartCoroutine(Drop(0, line[0])); if (t < .10f) { hud.Big("딱 맞았다!", .7f, Gold); Snd("ting", .5f); } } if (!his && t >= hisAt) { his = true; rule.Drop(1, hisAt); StartCoroutine(Drop(1, line[1])); }
                for (int i = 0; i < 1 + (int)(dt / MiniRule.Step); i++) if (let || his) { acc += i == 0 ? dt : 0; if (acc >= MiniRule.Step) { acc -= MiniRule.Step; rule.Tick(); } } Show(dt); yield return null;
            }
            talk.Hint(); if (again) { for (int w = 0; w < 2; w++) hum[w].Stop(); hud.Big("먼저 놨다!", 1.0f, Pale); Snd("aww", .5f); me.Face(4); if (fouls > 1) { late0 = .30f; Say(1, "또 먼저 놨지! 너 늦게 출발해."); } else Say(1, "야, 먼저 놨잖아! 다시, 다시.", "치사하게 먼저 가냐!"); StartCoroutine(Drop(0, line[0])); yield return new WaitForSeconds(1.4f); }
        }
        yield return Run();
    }
    float acc; void Show(float dt) { for (int w = 0; w < 2; w++) if (rule.car[w].wait <= 0 && !rule.car[w].off) view[w].On(rule.car[w], dt); }
    // 차를 위에서 쥔 손. 나는 왼손, 덕배는 오른손이 가까움
    void Grab(int w, Vector3 p, float k) { if (w == 0 && fp) Top(p + new Vector3(.06f, .06f, .10f) * (1 - k)); var b = Body(w); var at = W(p + new Vector3(.01f, .058f, .02f)); if (w == 0) { b.reach2 = at; b.reachW2 = k; } else { b.grip++; b.reach = at; b.reachW = k; } b.See(W(p + new Vector3(0, .42f, -.75f))); }
    IEnumerator Drop(int w, Vector3 to) { if (w == 0) StartCoroutine(Off(to)); var a = view[w].t.localPosition; var b = Body(w); StartCoroutine(w == 0 ? Loose(b) : Let(b, .3f)); for (float x = 0; x < .07f; x += Time.deltaTime) { if (rule.car[w].s < .02f) view[w].t.localPosition = Vector3.Lerp(a, to, x / .07f * (x / .07f)); yield return null; } Snd("clack", .5f, 1.3f); }
    IEnumerator Off(Vector3 p) { for (float x = 0; x < .30f; x += Time.deltaTime) { if (!fp || phase == "달리기" && x > .15f) yield break; float u = x / .30f; Top(p + new Vector3(-.09f * Mathf.Sqrt(u), .025f + .10f * u * u, .16f * u * u)); yield return null; } son.Hide(); }
    IEnumerator Loose(Acting b) { for (float x = 0; x < .25f; x += Time.deltaTime) { b.reachW2 = 1 - x / .25f; yield return null; } b.reachW2 = 0; }

    IEnumerator Run()
    {
        phase = "달리기"; good = bad = 0; over_ = Vector3.zero; StartCoroutine(Slide(0, -.02f, 1.1f)); StartCoroutine(Slide(1, 1.16f, 1.2f)); me.Go(Lean_, 2.4f); him.Go(Lean_, 2.4f); var look = new Vector3(-.7f, .03f, .5f); cam.To(Eye_, look, 62, .7f, .10f); talk.Hint("마우스", "들썩이는 데로 손 옮기기", "왼쪽 단추", "내 차가 지날 때 꾹 누르기"); far_ = false; int seen = 0, lap = -1; float plan = 0, press0 = 9, press1 = 9; int hisLap = -1; bool dash = false, over = false; float tail = 0; int[] was = { 0, 0 }; var far0 = 0f;
        while (!over || tail > 0)
        {
            float dt = Time.deltaTime; acc += dt; while (acc >= MiniRule.Step) { acc -= MiniRule.Step; if (!rule.Over || rule.car[0].done >= 0 || rule.car[1].done >= 0) rule.Tick(); if (rule.notes.Count > seen) break; } Show(dt); for (int w = 0; w < 2; w++) { var c = rule.car[w]; Buzz(w, c.v, c.off ? 0 : w == 0 ? .085f : .06f); if (c.kind != was[w]) { if (c.kind == 1) Snd("clack", .16f, 1.5f); was[w] = c.kind; } }
            // 내가 눌러 줄 자리
            var m = rule.car[0]; press0 += dt; press1 += dt; if (m.lap != lap) { lap = m.lap; if (lap < MiniRule.Laps) { hud.Tag($"{lap + 1}바퀴 / {MiniRule.Laps}바퀴"); if (lap == MiniRule.Laps - 1) { hud.Big("마지막 바퀴!", .8f, Cream); Snd("ting", .5f); } } } float go = rule.ToGo(0); bool live = !m.off && m.done < 0 && !m.passed; var mv = Pad.Aim(dt); palm = new Vector2(Mathf.Clamp(palm.x - mv.x * 1.2f, -.45f, .78f), Mathf.Clamp(palm.y - mv.y * 1.2f, .30f, .74f)); var s3 = MiniTrack.At(m.lane, rule.Spot(0), out _); spot = new Vector2(s3.x, s3.z); bool here = (palm - spot).magnitude < Near_; if (live && Click && go < .45f && !here) { press0 = 0; Snd("press", .4f, 1.4f); if (!far_) { far_ = true; Say(1, "야, 거기 말고 들썩이는 데를 눌러야지."); } } else if (live && Click && go < .45f) { rule.Press(0); press0 = 0; Snd("press", .7f, 1.1f); } else if (live && Click && press0 > .3f) { press0 = 0; Snd("press", .35f, 1.3f); }
            var sp = s3; ringY = s3.y + .012f; if (live && go > -.12f) { bool hit = m.press >= 0; goal.Set(new Vector2(sp.x, sp.z), .050f + .006f * Mathf.Sin(Time.time * 22), hit ? Gold : m.lane == 2 ? new Color(1, .55f, .30f, 1) : new Color(1, 1, 1, .95f)); ring.Hide(); if (!hit && Time.time > rattle) { rattle = Time.time + .16f; Snd("tok", .07f, 1.8f); } } else { goal.Hide(); ring.Hide(); }
            if (!m.off && !dash) { var c0 = view[0].t.localPosition; mine.Set(new Vector2(c0.x, c0.z), .034f, Gold); } else mine.Hide();      // 내 차 위에 노란 점
            // 고개는 내 차를 따라가다가, 눌러 줄 데가 가까워지면 그쪽을 봄
            if (!flying && !dash) { var c1 = m.off ? view[1].t.localPosition : view[0].t.localPosition; float to = live ? Mathf.SmoothStep(1, 0, Mathf.InverseLerp(.35f, 1.1f, go)) : 0; look = Vector3.Lerp(look, Vector3.Lerp(new Vector3(c1.x * .8f, .02f, c1.z * .75f + .10f), new Vector3(s3.x * .9f - .03f, .04f, s3.z), .30f + .62f * to), 1 - Mathf.Exp(-6 * Time.unscaledDeltaTime)); over_ = Vector3.Lerp(over_, new Vector3(s3.x * .50f, 0, Mathf.Clamp((s3.z - .45f) * .55f, -.22f, .05f)) * to, 1 - Mathf.Exp(-5 * Time.unscaledDeltaTime)); cam.Move(Eye_ + over_, look); }
            // 덕배도 자기 차가 지날 때 눌러 줌
            var o = rule.car[1]; if (o.lap != hisLap) { hisLap = o.lap; plan = Random.value < .14f ? -9 : (Random.value + Random.value + Random.value - 1.5f) / .87f * .085f; } if (plan > -8 && !o.off && o.done < 0 && !o.passed && o.press < 0 && rule.ToGo(1) <= plan) { rule.Press(1); press1 = 0; Snd("press", .35f, .95f); }
            Push(0, press0, dt); Push(1, press1, dt); me.See(m.off ? view[0].t.position : W(m.p)); him.See(o.off ? view[1].t.position : W(o.p)); cam.Focus((view[0].t.localPosition + view[1].t.localPosition) / 2);
            for (; seen < rule.notes.Count; seen++)
            {
                var e = rule.notes[seen]; var b = Body(e.who); if (e.what == 2) { if (e.who == 0) { good++; if (e.k > .9f) { Snd("ting", .45f, 1 + .07f * good); puffs.Spark(rule.car[0].p + Vector3.up * .04f, Vector3.up, 6); b.Face(2); } else b.Face(5); } }
                else if (e.what == 0) { view[e.who].Bump(Mathf.Clamp(e.k, .3f, 1.2f)); Snd("clack", .5f + .3f * e.k, .8f); if (e.who == 0) { bad++; cam.Shake(.2f + .3f * e.k); b.Face(3); if (Random.value < .5f) Say(0, "어어!", "튄다, 튄다!"); } else if (Random.value < .5f) Say(1, "아, 덜컹거려!", "꽉 잡았는데!"); }
                else if (e.what == 1) { StartCoroutine(Fly_(e.who)); last += $" / {(e.who == 0 ? "나" : "덕배")} {rule.car[e.who].lap + 1}바퀴째 날아감"; } else if (e.what == 3) { Snd("ttak", .6f, 1.2f); if (rule.Winner == e.who) { hud.Big(e.who == 0 ? "일 등!" : "덕배가 먼저!", 1.0f, e.who == 0 ? Gold : Pale); pace = .35f; cam.Punch(1.2f); } }
            }
            // 둘 다 끝까지 오면 결승선 앞에서 느려짐
            if (!dash && !rule.Over && rule.car.Max(c => c.off ? 0 : c.lap) == MiniRule.Laps - 1) { var c0 = rule.car.Where(c => !c.off).OrderByDescending(c => c.lap * 9 + c.s).First(); float left = MiniTrack.Lap(c0.lane) - c0.s; float gap = rule.car.Any(c => c.off) ? 9 : Mathf.Abs(rule.Far(0) - rule.Far(1)); if (left < .8f && gap < .9f) { dash = true; near = true; pace = .40f; cam.To(new Vector3(-.40f, .30f, 1.02f), new Vector3(-.58f, .02f, .58f), 52, .25f, .10f); } } if (dash) hot = W(new Vector3(-.60f, .02f, .60f));
            if (!flying) pace = Mathf.MoveTowards(pace, dash && !over ? .40f : 1, Time.unscaledDeltaTime * .9f); if (rule.Over && !over) { over = true; tail = flying ? 1.5f : 1.1f; far0 = Mathf.Abs(rule.Far(0) - rule.Far(1)); } if (over) tail -= Time.deltaTime; yield return null;
        }
        pace = 1; near = false; flying = false; talk.Hint(); hud.Tag(); goal.Hide(); ring.Hide(); mine.Hide(); for (int w = 0; w < 2; w++) { hum[w].Stop(); StartCoroutine(Let(Body(w))); } int win = rule.Winner; last += $" / 이긴 쪽 {win}, {rule.t:0.0}초, 차이 {far0:0.00}m, 잘 누른 것 {good}, 놓친 것 {bad}"; phase = "점수"; son.Hide(); Eye(false); StartCoroutine(Slide(1, .56f, .05f));
        cam.To(new Vector3(.24f, .92f, -1.35f), new Vector3(.24f, .52f, .9f), 40, .6f); if (win < 0) { hud.Big("둘 다 날아갔다!", 1.3f, Cream); me.Face(4); him.Face(4); Say(1, "뭐야, 이건 무효! 다시!"); yield return new WaitForSeconds(1.6f); yield break; }
        score[win]++; Marks(); Snd(win == 0 ? "win" : "lose", .5f); var a = Body(win); var z = Body(1 - win); a.Go(Acting.Cheer, 3.2f, .5f); a.Face(2); z.Go(Acting.Sulk); z.Face(4); StartCoroutine(Hop(a, 2)); if (win == 0) Say(0, "이겼다!", rule.car[1].off ? "니 차 어디까지 날아간 거야?" : "봤냐? 쌩!", "역시 내 차!"); else Say(1, "으하하, 이게 튜닝이다!", rule.car[0].off ? "차가 하늘을 나네, 날아." : "저 뒤에 오는 거 니 거냐?"); yield return new WaitForSeconds(1.3f);
        if (win == 0) Say(1, "모터가 덜 식었어.", set[1].weak ? "이상하네, 새 건전지인데..." : "아, 바퀴에 먼지 꼈다."); else Say(0, "다음엔 바퀴 바꿔야지.", "아, 다리에서 놓쳤어.", "한 판만 더."); yield return new WaitForSeconds(1.1f); view[0].t.localRotation = view[1].t.localRotation = Quaternion.Euler(0, 180, 0); for (int w = 0; w < 2; w++) StartCoroutine(Fly(view[w].t, view[w].t.localPosition, Bench(w), .3f, .1f)); yield return new WaitForSeconds(.3f);
    }
    // 바깥 벽을 손으로 꾹. 안 누를 때는 위에 대고 있음
    static readonly Vector3 Eye_ = new Vector3(.02f, .42f, .95f); float rattle; bool far_; Vector3 over_;      // 먼 데를 누를 땐 몸을 그쪽으로 기울임
    void Push(int w, float ago, float dt) { var b = Body(w); float k = ago < .30f ? 1 - Mathf.Clamp01((ago - .12f) / .18f) : 0; if (w == 0 && fp) { if (near || flying) son.Hide(); else { down_ = Mathf.MoveTowards(down_, k, dt * 16); son.bend = 6; son.Palm(W(new Vector3(palm.x, .135f - .085f * down_, palm.y + .03f)), stage.TransformDirection(new Vector3(-.12f, -.22f, -1).normalized), stage.TransformDirection(new Vector3(0, 1, -.2f)), Son.Flat); } } var at = W(new Vector3(w == 0 ? .17f : fp ? .80f : .36f, .145f - .085f * k, .725f)); if (w == 0) { b.reach2 = b.reachW2 < .05f ? at : Vector3.Lerp(b.reach2, at, 1 - Mathf.Exp(-26 * dt)); b.reachW2 = Mathf.MoveTowards(b.reachW2, 1, dt * 2.0f); } else { b.grip++; b.reach = b.reachW < .05f ? at : Vector3.Lerp(b.reach, at, 1 - Mathf.Exp(-26 * dt)); b.reachW = Mathf.MoveTowards(b.reachW, 1, dt * 2.0f); } if (ago < .05f) b.Kick(3, 9); }

    // 다리에서 튀어 나간 차. 느린 화면으로 뒤집히며 날아가서 바닥에 구름
    bool flying; float down_; IEnumerator Fly_(int w)
    {
        var t = view[w].t; var c = rule.car[w]; var p = t.localPosition; var v = c.offV * .62f; v = new Vector3(v.x, 1.55f, v.z + .55f * (w == 0 ? 1 : -1) * 0 - .9f); flying = true; near = true; hot = t.position; pace = .16f; var b = Body(w); b.Face(3); Body(1 - w).Face(3); b.Go(Acting.Shock, 3, .5f); Snd("gust", .6f, 1.2f); Snd("whoosh", .5f); hud.Big("날아간다!", 1.1f, w == 1 ? Gold : Pale); cam.Shake(.5f); Rumble(.8f, .15f); cam.To(new Vector3(p.x + .05f, .52f, 1.14f), new Vector3(p.x - .30f, .10f, p.z - .20f), 56, .3f, .10f); int hop = 0; var ax = new Vector3(.8f, .2f, .5f).normalized; float wait = 0;
        for (float x = 0; x < 2.4f && hop < 5; x += Time.deltaTime) { float dt = Time.deltaTime; v.y -= 9.8f * dt; p += v * dt; float fl = Mathf.Abs(p.x) < 1.68f && p.z > -.765f && p.z < .935f ? .012f : Ground + .012f; if (p.y < fl && v.y < 0 && p.y > fl - .12f) { p.y = fl; v.y *= -.36f; v.x *= .62f; v.z *= .62f; hop++; Snd("clack", .7f / hop, .8f); Snd("tok", .4f / hop, .9f); puffs.Dust(new Vector2(p.x, p.z), .1f, 4); cam.Shake(.2f / hop); } t.localPosition = p; t.localRotation = Quaternion.AngleAxis((hop == 0 ? 620 : 300 / (hop + 1)) * dt, ax) * t.localRotation; hot = t.position; cam.Focus(p); wait += Time.unscaledDeltaTime; pace = Mathf.MoveTowards(pace, 1, Time.unscaledDeltaTime * (hop == 0 ? .22f : 1.2f)); yield return null; }
        var up = t.localEulerAngles.y; t.localRotation = Quaternion.Euler(0, up, 180); t.localPosition = new Vector3(p.x, p.y + .030f, p.z); hum[w].Stop(); if (!rule.Over) { yield return new WaitForSeconds(.2f); near = false; flying = false; cam.To(Eye_, new Vector3(0, .03f, .4f), 62, .5f, .10f); } b.Face(4); b.Go(Acting.Sulk);
    }

    IEnumerator Finish(int w)
    {
        phase = "끝남"; Eye(false); var b = Body(w); var o = Body(1 - w); hud.Big(w == 0 ? "이겼다!" : "졌다", 2, w == 0 ? Gold : Pale); Snd(w == 0 ? "win" : "lose", .8f); cam.To(new Vector3(.24f, .90f, -1.20f), new Vector3(.24f, .58f, .9f), 40, .6f); b.See(o.Head.position); o.See(b.Head.position); b.Face(2); o.Face(4); b.Go(Acting.Cheer, 3.2f, .5f); o.Go(Acting.Sulk); StartCoroutine(Hop(b, 4)); for (int i = 0; i < 3; i++) { puffs.Bits(new Vector2(Random.Range(-.3f, .3f), .8f), 14); yield return new WaitForSeconds(.5f); }
        if (w == 0) { Say(1, "아, 형 거 빌려 올걸.", "내일 새 모터 사 온다. 기다려."); him.Face(4); } else { Say(1, "역시 문방구 앞 일 등은 나지.", "모터부터 갈아라."); him.Go(Acting.Hips); } yield return new WaitForSeconds(1.2f);
    }
    protected override void Clean() { if (icons != null) { hud.icons = icons; icons = null; } build = flying = near = false; late0 = 0; set[1].weak = false; ring.Hide(); goal.Hide(); mine.Hide(); foreach (var a in hum) a.Stop(); foreach (Transform t in stage) if (t.name.StartsWith("car") || t.name.StartsWith("mo") || t.name.StartsWith("wh")) Destroy(t.gameObject); cell[1].GetComponentInChildren<MeshFilter>().sharedMesh = mesh["bat0"]; view[0].t.gameObject.SetActive(true); Park(); var h = Stand_(1); foot[1] = new Vector3(h.x, foot[1].y, h.z); him.transform.position = W(foot[1]); acc = 0; }
}
