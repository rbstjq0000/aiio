using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 이야기에 나오는 사람 하나. 길 따라 걷기, 앞장서기, 따라오기, 말할 때 보기, 정해 둔 자세
[DefaultExecutionOrder(-5)]
public partial class Baeu : MonoBehaviour
{
    public static readonly Dictionary<string, string> Model = new Dictionary<string, string> { { "나", "boy" }, { "덕배", "deok" }, { "현우", "hyun" }, { "지혜", "eun" }, { "보라", "bora" }, { "동수", "dong" }, { "덕순", "soon" }, { "민재", "min" }, { "유나", "yun" }, { "철민", "chul" }, { "엄마", "ajeo11" }, { "엄마티", "ajeo12" }, { "아빠", "ajeo13" }, { "할머니", "lady" }, { "선생님", "ajeo5" }, { "병아리아저씨", "ajeo9" }, { "작은형", "ajeo16" }, { "큰형", "ajeo17" }, { "우비", "jun" }, { "아줌마", "ajeo8" } };
    static readonly Dictionary<string, float> High = new Dictionary<string, float> { { "나", 1.10f }, { "덕배", .94f }, { "현우", 1.02f }, { "지혜", 1.22f }, { "보라", 1.16f }, { "동수", .82f }, { "덕순", 1.34f }, { "엄마", .80f }, { "엄마티", .80f }, { "아빠", .45f }, { "할머니", .74f }, { "선생님", .70f }, { "누나", 1.00f }, { "문구점", .48f }, { "오락실", .44f }, { "병아리아저씨", .50f }, { "방송", .55f }, { "보라엄마", .84f }, { "동수엄마", .76f }, { "덕배엄마", .88f }, { "작은형", .66f }, { "큰형", .52f }, { "사장님", .46f }, { "삼촌", .50f }, { "우비", 1.12f }, { "아줌마", .78f } };
    [System.NonSerialized] public Sonjit jit; public bool Holds(int i) => i == 0 && folk && folk.palm && folk.palm.Cast<Transform>().Any(c => c.gameObject.activeInHierarchy) || (body is "밥" or "필기" or "설거지" or "전화" or "네발" or "만짐");      // 손짓을 하면 안 되는 손
    public static float Pitch(string n) => High.TryGetValue(n, out var h) ? h : n.EndsWith("밖") && High.TryGetValue(n.Substring(0, n.Length - 1), out h) ? h : n.EndsWith("엄마") ? .82f : 1;

    public string who; public FolkAnim folk; public Acting act; public AudioSource ear; public Ajeossi man; public bool mine, big; public CharacterController cc; public Transform head; public float tall = 1.32f; public bool gone, spawned, pinned; float pinT;      // gone은 다 걸어가면 사라짐, spawned는 이야기가 세운 사람, pinned면 말하는 애를 안 보고 딴 데를 봄
    public Vector3 Top => head ? head.position + Vector3.up * .12f : transform.position + Vector3.up * (tall - .1f);

    // ── 걷기 ──
    readonly List<Vector3> way = new List<Vector3>(); int at; float v, top = 1.35f; float? face; public float pace = 1; public bool Going => way.Count > 0; public Vector3 Goal => way.Count > 0 ? way[way.Count - 1] : transform.position; public float Speed => v;
    public const float WalkV = 1.35f, RunV = 2.75f;
    public void Go(Vector3 to, float? yaw = null, bool run = false)
    {
        Rise(); pinned = false; to.y = transform.position.y; float y = Gil.Floor(to, to.y); if (y > -50) to.y = y; way.Clear(); way.AddRange(Gil.Find(transform.position, to)); at = 0; face = yaw; top = run ? RunV : big ? 1.2f : WalkV; turnTo = null;
    }
    // 길 찾기 없이 적어 준 자리를 그대로 지나감. 문 안에서 나올 때처럼 길이 막힌 것으로 보이는 데
    public void GoGil(float? yaw, float vel, params Vector3[] p) { Rise(); pinned = false; way.Clear(); way.AddRange(p); at = 0; face = yaw; top = vel; turnTo = null; }
    public void Halt() { way.Clear(); at = 0; face = null; lead = false; }
    public void Put(Vector3 p, float yaw, bool raw = false) { Halt(); follow = null; v = 0; float y = raw ? -99 : Gil.Floor(p, p.y); if (y > -50) p.y = y; bool c = cc && cc.enabled; if (c) cc.enabled = false; transform.SetPositionAndRotation(p, Quaternion.Euler(0, yaw, 0)); if (c) cc.enabled = true; turnTo = null; }

    // ── 앞장서기. 내가 멀리 처지면 서서 돌아봄 ──
    public bool lead; bool waits; float nag; public System.Action<Baeu> Nag;
    public void Lead(Vector3 to, bool run) { follow = null; Go(to, null, run); lead = true; waits = false; nag = 4; }

    // ── 따라오기 ──
    public Baeu follow; public int slot; float think;
    public void Follow(Baeu b, int slot) { Halt(); follow = b; this.slot = slot; }

    // ── 돌아서기, 보기 ──
    float? turnTo; public bool firm; public void Turn(float yaw) { if (firm) return; if (!Going) turnTo = yaw; else face = yaw; }
    Transform eye; public Baeu see; public Vector3? spot; public float seeTill;
    public void Look(Baeu b) { see = b; spot = null; pinned = false; } public void Look(Vector3? p) { spot = p; see = null; pinned = false; } public void Pin(float sec = 9) { pinned = true; pinT = sec; }

    // 누웠거나 엎드림
    public bool Flat => head && (transform.up.y < .5f || big && head.position.y - transform.position.y < .55f);
    // 곧 얼굴이 갈 쪽. 돌아서는 중이면 다 돈 다음, 딴 데를 보면 고개 돌린 것까지
    public Vector3 Fore
    {
        get
        {
            if (Flat) { var h = transform.up.y < .5f ? transform.up : head.position - transform.position; h.y = 0; if (transform.up.y > .5f && folk && folk.HeadBone) { h = folk.HeadBone.position - folk.transform.position; h.y = 0; } return h.sqrMagnitude > .01f ? h.normalized : transform.forward; }
            float y = turnTo ?? transform.eulerAngles.y; Vector3? to = see && see != this ? see.transform.position : spot; if (to is Vector3 p) { var d = p - transform.position; d.y = 0; if (d.sqrMagnitude > .04f) y += Mathf.Clamp(Mathf.DeltaAngle(y, Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg), -58, 58) * .85f; } return Quaternion.Euler(0, y, 0) * Vector3.forward;
        }
    }

    // ── 말하기 ──
    float sayT; public float Say(string s, float vol) { float n = 0; if (ear) n = Voice.Say(ear, s, High.TryGetValue(who, out var h) ? h : 1, vol); sayT = Mathf.Max(n, .3f); if (jit) jit.Talk(s, sayT, see ? see.Top : spot); return n; } public bool Saying => sayT > 0;

    // ── 자세 ──
    public string body = "", doing = ""; float doT; Acting.Pose pose;
    public void Do(string pose, float sec) { if (jit && Sonjit.Has(pose)) { jit.Play(pose, sec, -1, pose == "가리킴" && !pinned ? null : see ? see.Top : spot); return; } if (!act || body == "밥" || Tago) return; if (jit) jit.Clear(); doing = pose; doT = sec; act.Go(Jase_(pose)); }
    public void Face(int m) { if (jit) jit.mood = m; if (act) act.Face(m); else if (man) man.Face(m == 2 ? 2 : m == 3 || m == 5 ? 3 : m == 1 ? 1 : 0); faceT = 0; } float faceT = 99; [System.NonSerialized] public int mood0;      // 따로 안 적힌 말에 짓는 표정. 장면이 바뀌면 0
    public void Rise() { if (body != "") Body(""); }

    // 쪼그려 앉아 구경. 접을 때처럼 엎드리지 않고 고개를 들고 있음
    static readonly Acting.Pose Jjo = new Acting.Pose().Hip(0, -.330f, -.050f, 8).Back(12, 0, 0, 8, 0, 0).Head(-8).Hand(.062f, .385f, .262f, -.062f, .370f, .262f).Elbow(1.5f, 1.5f, .1f, .1f).Foot(.055f, 0, .015f, -.055f, 0, .015f).Tip(0, 0, 24, -24);
    static readonly Acting.Pose Bae = new Acting.Pose().Hip(0, -.030f, 0, 7).Back(12, 0, 0, 10, 0, 0).Head(6).Hand(.045f, .660f, .150f, -.045f, .660f, .150f).Elbow(1.4f, 1.4f, .3f, .3f).Foot(.015f, 0, 0, -.015f, 0, 0).Tip(0, 0, 4, -4),
        Pal = new Acting.Pose().Hip(0, -.012f, 0, -2).Back(-2, 0, 0, -2, 0, 0).Head(2).Hand(-.060f, .800f, .150f, .060f, .765f, .165f).Elbow(1.2f, 1.2f, -.1f, -.1f).Foot(.040f, 0, 0, -.040f, 0, .02f).Tip(0, 0, 12, -12),
        Gwi = new Acting.Pose().Hip(.01f, -.02f, 0, 3).Back(3, 0, 0, 4, 0, 1).Head(7, 0, 5).Hand(.165f, .63f, .05f, -.105f, 1.045f, .040f).Elbow(.8f, 1.5f, .3f, .1f).Foot(.02f, 0, 0, -.03f, 0, .02f).Tip(0, 0, 8, -10),
        Kkiu = new Acting.Pose().Hip(0, -.055f, -.03f, 14).Back(10, 0, 0, 8, 0, 0).Head(-6, -18).Hand(.10f, .62f, .20f, -.10f, .62f, .20f).Elbow(1.2f, 1.2f).Foot(.02f, 0, -.05f, -.02f, 0, .08f).Tip(10, 0, 8, -8);
    // 등을 내주려고 엎드림. 무릎이랑 손을 바닥에 짚고 등을 판판하게
    static readonly Acting.Pose Ne = new Acting.Pose().Hip(0, -.315f, -.10f, 76).Back(4, 0, 0, 2, 0, 0).Head(-34).Hand(.13f, .02f, .30f, -.13f, .02f, .30f).Elbow(.3f, .3f, .1f, .1f).Foot(.02f, .035f, -.40f, -.02f, .035f, -.40f).Tip(78, 78);
    public static Acting.Pose Jase_(string s) => s switch { "네발" => Ne, "가리킴" => Acting.Point, "허리손" => Acting.Hips, "숙임" => Acting.Watch, "쪼그림" => Acting.Squat, "만세" => Acting.Cheer, "놀람" => Acting.Shock, "삐짐" => Pal, "보여줌" => Acting.Show, "줍기" => Acting.Pick, "배" => Bae, "전화" => Gwi, "훔쳐봄" => Kkiu, "만짐" => Acting.Pick, "구경" => Jjo, _ => Acting.Stand };

    // 앉으라고 했으면 밑에 진짜 앉을 데가 있나 한 번 재서 맞춤(Anjal). 없으면 바닥에 앉음
    bool anJ; Vector3 anP, anD; float anS = -1; int anN; void Anneun(float dt)
    {
        if (!anJ) { anS = -1; return; } if (anD != default) { var d = Vector3.MoveTowards(default, anD, dt * 1.1f); anD -= d; transform.position += d; anP = transform.position; } if (anS >= 0) folk.seat = folk.sit < .3f ? anS : Mathf.MoveTowards(folk.seat, anS, dt * .5f); var p = transform.position; if ((p - anP).sqrMagnitude < .0036f) return; anP = p; int n = ++anN; string bo = body;
        anD = default; Anjal.Jae(p, p.y, transform.forward, (h, om) => { if (!this || !folk || n != anN || body != bo || h < -1) return; float sc = transform.lossyScale.x; if (h > .16f) { anD = om; if (om != default) Iyagi.Note($"옮겨 앉음 {who} {bo} {p.x:0.00} {p.z:0.00} {om.x:0.00} {om.z:0.00}"); } if (h > .16f) anS = Mathf.Clamp((h + .075f * folk.HipRest * sc / .58f) / sc, folk.HipRest * .45f, folk.HipRest * 1.0f); else if (bo != "필기") { anS = folk.HipRest * .195f; folk.flat = 1; Iyagi.Note($"앉을 데 없음 {who} {bo} {p.x:0.00} {p.z:0.00} → 바닥"); } });
    }

    // 하고 있는 일. 비우면 그냥 섬
    public System.Action<Baeu, float> keep; float bodyT;
    public void Body(string s)
    {
        if (body == s) return; bool was = body != ""; if (body is "눕기" or "엎드림") Lay(false); body = s; bodyT = 0; if (folk) { folk.sit = 0; folk.flat = 0; folk.grip[0].w = folk.grip[1].w = 0; } keep = null; anJ = false; if (act && was) act.Off(); if (s == "" || !folk) return; anJ = s is "의자" or "앉기" or "계단" or "필기"; anP = Vector3.one * 999;
        switch (s)
        {
            case "쪼그림": case "숙임": case "전화": case "만짐": case "삐짐": case "허리손": case "구경": case "네발": act?.Go(Jase_(s)); break;
            case "밥": act?.Go(Anja(0), 2.4f, .9f); break;
            case "필기": folk.seat = .40f; keep = Pilgi; break;
            case "의자": folk.seat = .40f; break;
            case "계단": folk.seat = .34f; break;
            case "앉기": folk.seat = .42f; break;
            case "뻗고": folk.seat = folk.HipRest * .195f; folk.flat = 1; break;      // 바닥에 다리 뻗고
            case "설거지": keep = Wash; break;
            case "눕기": Lay(true); break; case "엎드림": Lay(true, true); break;
        }
    }

    // 방석에 앉기. 다리 길이가 사람마다 달라서 재서 맞춤. 엄마는 한쪽 무릎을 세움. far는 먼 반찬에 손 뻗으려고 숙인 정도
    [System.NonSerialized] public bool knee; readonly Acting.Pose[] sat = new Acting.Pose[2]; public Acting.Pose Anja(int far)
    {
        if (sat[far] != null) return sat[far]; act.Parts(out _, out _, out var a); float u = act.tall, k = ((a[10] - a[8]).magnitude + (a[12] - a[10]).magnitude) / .44f, y = ((big ? .165f : .120f) - a[0].y) / u, g = far; bool up = who == "엄마" || knee; var p = new Acting.Pose().Hip(0, y, .02f * g, -3 + 9 * g).Back(8 + 9 * g, 0, 0, 8 + 7 * g, 0, 0).Head(-7 - 12 * g);
        if (big) p.Hand(.10f, .30f, .24f, up ? -.090f : -.150f, up ? .345f : .215f, up ? .175f : .150f).Elbow(1.1f, 1.0f, .3f, .3f); else p.Hand(.10f, .37f, .24f, -.105f, .345f, .235f).Elbow(1.2f, 1.2f, .3f, .3f);
        if (up) p.Foot(.015f - a[12].x, .02f, .27f, -.135f - a[13].x, 0, .20f).Tip(20, 0, 62, -6); else p.Foot(-.022f * k - a[12].x, .025f, .165f * k, .030f * k - a[13].x, .025f, .215f * k).Tip(22, 22, 62, -62); return sat[far] = p;
    }

    // 공책에 받아 적기. 글씨를 쓰다가 가끔 고개를 들고 칠판을 봄
    static void Pilgi(Baeu b, float dt)
    {
        float t = b.bodyT + b.folk.seed * 3, w = Mathf.Clamp01(b.bodyT * 2); bool up = Mathf.Repeat(t, 7.5f) < 1.7f; var q = b.transform; var r = b.folk.grip[0]; var l = b.folk.grip[1]; float line = Mathf.Repeat(t * .16f, 1), x = up ? .06f : Mathf.Lerp(.010f, .100f, line); r.w = Mathf.MoveTowards(r.w, w, dt * 3); l.w = Mathf.MoveTowards(l.w, w, dt * 3); r.spread = l.spread = .8f;
        r.at = q.TransformPoint(new Vector3(x + (up ? 0 : .006f * Mathf.Sin(t * 17)), .715f + (up ? .012f : .004f * Mathf.Abs(Mathf.Sin(t * 13))), .255f - .012f * Mathf.Floor(Mathf.Repeat(t * .16f, 4)) + (up ? 0 : .005f * Mathf.Cos(t * 15)))); l.at = q.TransformPoint(new Vector3(-.105f, .712f, .235f)); if (!(b.see && b.see.Saying) && (!b.pinned || b.pinT > 90)) b.spot = q.TransformPoint(up ? new Vector3(0, 1.45f, 4) : new Vector3(.04f, .60f, .34f));
    }

    // 설거지. 두 손이 개수대에서 그릇을 문지르고 가끔 헹굼
    static void Wash(Baeu b, float dt)
    {
        float t = b.bodyT, w = Mathf.Clamp01(t * 2) * (b.doing == "" && !b.Going ? 1 : 0), rinse = Mathf.Clamp01(Mathf.Sin(t * .8f) * 4 - 2.6f); var q = b.transform; float h = b.big ? .93f : .72f, z = b.big ? .40f : .30f, x = b.big ? .10f : .08f; var l = b.folk.grip[1]; var r = b.folk.grip[0];
        l.w = Mathf.MoveTowards(l.w, w, dt * 3); r.w = Mathf.MoveTowards(r.w, w, dt * 3); l.spread = r.spread = .9f; l.at = q.TransformPoint(new Vector3(-x, h + .02f * rinse, z)); r.at = q.TransformPoint(new Vector3(x - .06f + .045f * Mathf.Cos(t * 7.5f) * (1 - rinse) + .06f * rinse, h + .035f + .02f * Mathf.Sin(t * 7.5f) + .05f * rinse, z + .03f * Mathf.Sin(t * 7.5f) * (1 - rinse))); b.folk.lean = Mathf.MoveTowards(b.folk.lean, 9 * w, dt * 20); if (w == 0 && r.w <= 0) b.folk.lean = 0;
    }
    // 눕기랑 엎드림. 몸을 통째로 뉘고 누우면 머리가 뒤쪽, 엎드리면 머리가 앞쪽
    Vector3 stood; void Lay(bool on, bool prone = false) { if (on) { stood = transform.position; float y = transform.eulerAngles.y; transform.SetPositionAndRotation(stood + Vector3.up * (prone ? .150f : .235f) + Quaternion.Euler(0, y, 0) * Vector3.forward * (prone ? -.62f : .62f), Quaternion.Euler(prone ? 90 : -90, y, 0));      /* 선 자리가 몸 한가운데. 이불 위에 얹히는 높이 */ folk.look = null; } else { float y = transform.eulerAngles.y; transform.SetPositionAndRotation(stood, Quaternion.Euler(0, y, 0)); } }

    // ── 준비 ──
    public static Baeu Wrap(GameObject g, string who)
    {
        var b = g.GetComponent<Baeu>(); if (!b) b = g.AddComponent<Baeu>(); b.who = who; b.folk = g.GetComponent<FolkAnim>(); b.act = g.GetComponent<Acting>(); b.man = g.GetComponent<Ajeossi>(); b.mine = who == "나"; b.cc = g.GetComponent<CharacterController>(); b.big = who is "엄마" or "엄마티" or "아빠" or "선생님" or "할머니" or "병아리아저씨" or "작은형" or "큰형" or "아줌마";
        if (!b.ear) { b.ear = g.AddComponent<AudioSource>(); b.ear.playOnAwake = false; b.ear.spatialBlend = .35f; b.ear.minDistance = 4; b.ear.maxDistance = 40; b.ear.dopplerLevel = 0; }
        foreach (var t in g.GetComponentsInChildren<Transform>(true)) if (t.name == "Head") { b.head = t; break; } if (b.head) b.tall = b.head.position.y - g.transform.position.y + .3f; if (!b.eye) b.eye = new GameObject(who + " 눈길").transform; if (b.act && b.big) b.act.tall = who == "작은형" ? 1.28f : who == "큰형" ? 1.38f : 1.45f; if (Application.isPlaying && b.folk) { b.jit = Sonjit.On(b); Gwanjeol.On(b); } return b;
    }
    void OnDestroy() { if (eye) Destroy(eye.gameObject); }

    // 놀이터 기구에 올라가 있음. 몸은 얹은 Ttwigi가 움직이고 말이랑 눈길은 그대로(IyDul.cs)
    [System.NonSerialized] public Ttwigi tt; [System.NonSerialized] public NolAe nol; public bool Tago => tt && tt.enabled; void Tan() { v = 0; folk.speed = 0; folk.sit = 0; folk.hold = tt.tam is not Ttwigi.TamWi { Sitting: true }; Eyes(); tt.bogi = spot ?? (see && see != this && see.isActiveAndEnabled ? see.head ? see.head.position + Vector3.up * .06f : see.transform.position + Vector3.up : (Vector3?)null); }
    [System.NonSerialized] public System.Action<float> kkeul;      // 끌려가거나 나란히 걸음. 자리는 여기서 정해 줌

    [System.NonSerialized] public Mesh mesh0; [System.NonSerialized] public Transform[] bone0;      // 발 모양을 바꿔 신기 전 것
    public bool frozen;      // 놀이가 몸을 쓰는 중
    void Update()
    {
        float dt = Time.deltaTime; if (sayT > 0) sayT -= dt; if (frozen || !folk) return; faceT += dt; bodyT += dt; if (pinned && (pinT -= dt) <= 0) pinned = false;
        if (doT > 0 && (doT -= dt) <= 0 && act) { doing = ""; if (body != "" && Jase_(body) != Acting.Stand) act.Go(Jase_(body)); else act.Off(); }
        if (Tago) { Tan(); BikiTago(dt); return; } if (kkeul != null) { v = 0; folk.sit = 0; kkeul(dt); if (kkeul != null) { Eyes(); return; } }
        folk.say = jit ? 0 : Mathf.MoveTowards(folk.say, sayT > .05f && v < .3f && (!act || act.want < .5f) ? 1 : 0, dt * 5); if (Bikida(dt)) { Eyes(); return; } if (follow) Tail(dt); if (Going) Move(dt); else if (!mine || cc && !cc.enabled) { v = Mathf.MoveTowards(v, 0, dt * 9); folk.speed = v; Turning(dt); Geodit(dt); } if (!Going) backT = 0; folk.backward = backT > 0 || gT > 0 && gBack;
        folk.sit = Mathf.MoveTowards(folk.sit, body is "의자" or "계단" or "앉기" or "필기" or "뻗고" ? 1 : 0, dt * 1.7f); Anneun(dt); keep?.Invoke(this, dt); Eyes();
    }

    void Tail(float dt)
    {
        think -= dt; if ((teumT -= dt) < 0) { teumT = .3f; if (!Going) Tteum(); } var a = follow.transform; float d = Vector3.Distance(transform.position, a.position), s0 = follow.folk.speed; bool run = s0 > .4f; if (Going) { top = Mathf.Clamp(1.15f + (d - 1.2f) * 1.1f, Mathf.Max(1.2f, s0 * .98f), 3.8f); if (!run && d < 1.05f + slot * .22f || !Bikyeo.kkeum && follow.mine && Bikyeo.Guseok && d < 2.0f + slot * .3f) { Halt_(); } }      // 구석까지는 안 따라 들어감
        if (think > 0 || !Bikyeo.kkeum && follow.mine && Bikyeo.Guseok && d < 2.4f + slot * .3f) return; think = run ? .18f : .30f; if (run || d > 1.75f + slot * .25f) { var side = a.right * (slot % 2 == 0 ? .92f : -.92f); var p = a.position - a.forward * (.42f + slot * .30f - s0 * .75f) + side; if (!Gil.Open(p)) p = a.position - a.forward * .7f; if (!Gil.Open(p)) { if (d < 1.9f) return; p = a.position; } var f = follow; int s = slot; Go(p); follow = f; slot = s; face = null; }
    }
    void Halt_() { way.Clear(); at = 0; }
    // 따라와서 섰는데 옆 애랑 몸이 겹치면 한 발 비켜섬
    float teumT; float Garim(Vector3 p) { var c = Iyagi.one && Iyagi.one.boy ? Iyagi.one.boy.cam : null; if (!c || !follow) return 9; var o = c.transform.position; var m = follow.transform.position - o; var r = p - o; m.y = r.y = 0; float u = Mathf.Clamp01(Vector3.Dot(r, m) / Mathf.Max(.01f, m.sqrMagnitude)); return u >= 1 ? 9 : (r - m * u).magnitude; }      // 카메라에서 나를 보는 길에서 얼마나 떨어졌나. 비키다가 나를 가리지 않게
    void Tteum()
    {
        if (gT > 0 || v > .05f || body != "" || doing != "") return; foreach (var b in Iyagi.All)
        {
            if (!b || b == this || b.mine || !b.isActiveAndEnabled || b.kkeul != null || b.Going) continue; var r = transform.position - b.transform.position; if (Mathf.Abs(r.y) > .6f) continue; r.y = 0; float n = r.magnitude; if (n > .50f) continue; var d = n > .03f ? r / n : transform.right * (slot % 2 == 0 ? 1 : -1);
            foreach (float a in new[] { 0f, 40, -40, 80, -80, 115, -115 }) { var q = transform.position + Quaternion.Euler(0, a, 0) * d * (.58f - n); bool full = false; foreach (var c in Iyagi.All) if (c && c != this && c.isActiveAndEnabled) { var w = c.transform.position - q; w.y = 0; if (w.magnitude < .50f) { full = true; break; } } if (full || !Gil.Open(q) || Garim(q) < .42f && Garim(q) < Garim(transform.position) + .01f) continue; Millim(q - transform.position, .58f - n, .42f); if (gT > 0) return; }
        }
    }

    // ── 가만히 못 있기 ── 서서 얘기할 때 가끔 반 발짝 다가가거나 물러섬. 처음 선 자리에서 안 멀어짐
    float gT, gL = .42f, gNext = 4, gGo; bool gBack; Vector3 gHome, gD; public void Millim(Vector3 d, float far, float sec) { d.y = 0; if (Going || body != "" || d.sqrMagnitude < .0001f || !Gil.Free(transform.position + d.normalized * far, .15f)) return; gD = d.normalized; gL = gT = sec; gGo = far / (sec * .6366f); gBack = Vector3.Dot(gD, transform.forward) < -.1f; }      // 밀리거나 내디딤
     [System.NonSerialized] public bool still;
    void Geodit(float dt)
    {
        if (gT > 0) { gT -= dt; float u = Mathf.Sin(Mathf.Clamp01(1 - gT / gL) * Mathf.PI) * gGo; transform.position += gD * (u * dt); folk.speed = Mathf.Max(folk.speed, Mathf.Abs(u) * .9f); return; }
        if (still || pinned || mine && cc && cc.enabled || body != "" || doing != "" || turnTo != null || folk.sit > .1f || v > .01f || act && (act.want > .5f || act.reachW > 0) || folk.grip[0].w > 0 || folk.grip[1].w > 0) { gNext = Mathf.Max(gNext, 1.5f); return; }
        if ((gNext -= dt) > 0) return; gNext = Random.Range(4f, 9f); Beodit(0);
    }
    // 반 발짝. to가 0이면 알아서
    public void Beodit(float to)
    {
        if (gT > 0 || Going) return; var f = transform.forward; float off = Vector3.Dot(transform.position - gHome, f); if ((transform.position - gHome).magnitude > .5f) { gHome = transform.position; off = 0; } if (to == 0) to = off > .06f ? -Random.Range(.09f, .15f) : off < -.06f ? Random.Range(.09f, .15f) : Random.Range(.08f, .15f) * (Random.value < .5f ? 1 : -1); to = Mathf.Clamp(off + to, -.16f, .24f) - off; if (Mathf.Abs(to) < .04f) return;
        if (!Gil.Free(transform.position + f * (to + Mathf.Sign(to) * .10f), .16f)) return; foreach (var b in Iyagi.All) if (b != this && b && (b.transform.position - transform.position - f * to).magnitude < .50f) return; gGo = to / (.42f * .6366f); gBack = to < 0; gD = f; gL = gT = .42f;
    }
    // 앞장서서 갈 때 뒤돌아 뒤로 걸으며 말함. 곧은 길에서만
    float backT; public void Dwiro(float sec) { if (!Going || top > 2 || at >= way.Count || big) return; var d = way[at] - transform.position; d.y = 0; if (d.magnitude > sec * 1.1f + .8f) backT = sec; }

    void Move(float dt)
    {
        if (at >= way.Count) { way.Clear(); return; } var p = transform.position; var to = way[at] - p; to.y = 0; bool last = at == way.Count - 1; float d = to.magnitude;
        if (lead && Iyagi.me)
        {
            float far = Vector3.Distance(p, Iyagi.me.transform.position), mine = (Goal - Iyagi.me.transform.position).magnitude, his = (Goal - p).magnitude; bool behind = mine > his + 1; if (!waits && far > (top > 2 ? 7.5f : 4.2f) && behind) waits = true; else if (waits && (far < 2.6f || !behind)) { waits = false; nag = 6; }
            if (waits) { v = Mathf.MoveTowards(v, 0, dt * 6); folk.speed = v; if (v < .1f) Face_(Iyagi.me.transform.position - p, dt); else transform.position += transform.forward * v * dt; nag -= dt; if (nag < 0 && v < .1f) { nag = 9; Nag?.Invoke(this); } return; }
        }
        float left = d; for (int i = at + 1; i < way.Count; i++) left += (way[i] - way[i - 1]).magnitude; float want = last || left < 1.2f ? Mathf.Clamp(left * 3.4f, .35f, top) : top; want *= pace; if (act && act.w > 0 && act.want <= 0 && act.Now.v[1] < -.22f) want = act.w > .35f ? 0 : Mathf.Min(want, .5f); /* 다 일어난 다음에 걸음 */ var dir = d > .001f ? to / d : transform.forward; float off = Vector3.Angle(transform.forward, dir); if (off > 60 && v < 1) want = Mathf.Min(want, .45f);
        // 다른 사람이 앞에 있으면 옆으로 비낌
        var push = Vector3.zero; foreach (var b in Iyagi.All) { if (b == this || !b.isActiveAndEnabled) continue; var q = p - b.transform.position; q.y = 0; float n = q.magnitude; if (n < .62f && n > .01f && d > .3f) push += (q / n + Vector3.Cross(Vector3.up, q / n) * .8f) * (.62f - n) * 2.2f; }
        if (backT > 0) { backT -= dt; if (d < .9f) backT = 0; want = Mathf.Min(want, .95f); } bool dwi = backT > 0;
        v = Mathf.MoveTowards(v, want, dt * (want > v ? 5.5f : 8)); transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(dwi ? -dir : dir), (240 + 330 * Mathf.Clamp01(off / 90)) * dt); var go = (d < .3f || dwi || Vector3.Dot(transform.forward, dir) < -.2f ? dir : Vector3.Slerp(transform.forward, dir, .55f)).normalized * v + push; float step = Mathf.Min(v * dt, d); var n_ = p + (d < v * dt * 1.2f ? to : go * dt); n_.y = Mathf.MoveTowards(p.y, Height(n_), dt * 2.2f); transform.position = n_; folk.speed = v;
        if (d - step < (last ? .02f : .22f)) { at++; if (at >= way.Count) { way.Clear(); lead = false; if (face is float y) turnTo = y; } }
    }
    float Height(Vector3 p) { float y = Gil.Floor(p, p.y); return y > -50 ? y : p.y; }

    float yv; void Turning(float dt)
    {
        if (turnTo is not float y) { yv = 0; return; } float d = Mathf.DeltaAngle(transform.eulerAngles.y, y); if (Mathf.Abs(d) < 1) { turnTo = null; return; } if (folk.sit > .5f || body is "눕기" or "엎드림") { turnTo = null; return; }
        transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.Euler(0, y, 0), (yv = Mathf.Min(Mathf.MoveTowards(yv, 330, dt * 1300), 45 + Mathf.Abs(d) * 5)) * dt); if (Mathf.Abs(d) > 14 && (!act || act.w < .2f)) folk.speed = .55f;      // 제자리에서 발을 떼며 돌아섬
    }
    void Face_(Vector3 d, float dt) { d.y = 0; if (d.sqrMagnitude < .01f) return; float y = Quaternion.LookRotation(d).eulerAngles.y; turnTo = y; Turning(dt); turnTo = null; }

    void Eyes()
    {
        Vector3? p = spot ?? (see && see.isActiveAndEnabled ? see.head ? see.head.position + Vector3.up * .10f : see.transform.position + Vector3.up : (Vector3?)null); if (p is not Vector3 q) { if (folk.look == eye) folk.look = null; if (act && act.want > .5f && !frozen) act.lookW = 0; return; }
        eye.position = q; folk.look = eye; folk.lookRange = 30; folk.lookTilt = 40; folk.lookWide = 105; if (act && act.want > .5f) act.See(q, doing == "배" || body == "쪼그림" && spot == null ? .7f : .92f);
    }
}
