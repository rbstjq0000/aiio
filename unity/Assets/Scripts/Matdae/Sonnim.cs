using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

// 손님 찾기. 쪽지를 주워 펴 보고, 거기 적힌 사람을 운동장에서 찾아서, 손잡고 가운데 동그라미까지 뛰어옴
// 어른은 바로 안 따라옴. 마우스로 휙휙 당겨야 일어서고, 손잡고 뛸 땐 팔이 팽팽할수록 빨라지는데 너무 앞서면 손을 놓침
public class Sonnim : Undong
{
    public static float hard = .3f; const float Xs = -10.4f, Hub = 1.72f; const int Read_ = 1;
    protected override string[] Hello => new[] { "우리 아빠 여기 왔거든? 아빠 쪽지 나오면 내가 일등이야.", "쪽지 바꾸기 없기다. 이상한 거 나와도." }; protected override string[] Again => new[] { "내 쪽지는 글씨가 안 보였어. 다시 해.", "이번엔 내가 쪽지 먼저 고른다." };
    protected override int Goal => 1; protected override Vector3 Behind => new Vector3(2.75f, 1.16f, -.19f);
    static readonly Acting.Pose Lean_ = new Acting.Pose().Hip(0, -.08f, -.12f, -12).Back(-8, 6, 0, -4, 6, 0).Head(10).Hand(.24f, .72f, .30f, -.16f, .70f, .34f).Elbow(.5f, .5f, .4f, .4f).Foot(.05f, 0, .14f, -.05f, 0, -.04f).Tip(-6, 6, 6, -6), Peek = new Acting.Pose().Hip(0, -.02f, 0, 2).Back(4, 0, 0, 6, 0, 0).Head(12).Hand(.13f, .80f, .27f, -.13f, .80f, .27f).Elbow(1.2f, 1.2f, .3f, .3f).Foot(.03f, 0, .05f, -.03f, 0, -.04f).Tip(0, 0, 8, -8), Call_ = new Acting.Pose().Hip(0, 0, .02f, 4).Back(2, 0, 0, 4, 0, 0).Head(-8).Hand(.075f, 1.02f, .20f, -.075f, 1.02f, .20f).Elbow(1.9f, 1.9f, .3f, .3f).Foot(.04f, 0, .05f, -.04f, 0, -.05f).Tip(0, 8, 8, -8);
    static AudioClip Rustle => Sfx.New("쪽지 바스락", .34f, (t, r) => { float g = Mathf.Repeat(t * 23 + .3f * Mathf.Sin(t * 60), 1) < .4f ? 1 : .25f; return ((float)r.NextDouble() * 2 - 1) * .34f * g * Mathf.Clamp01(t * 40) * Mathf.Clamp01((.34f - t) * 9); }); static AudioClip Ppodeuk => Sfx.New("손 뽀드득", .16f, (t, r) => (Mathf.Repeat(t * (190 + 260 * t), 1) - .5f) * .26f * Mathf.Sin(Mathf.PI * Mathf.Min(1, t / .16f)) + ((float)r.NextDouble() - .5f) * .05f);

    class Who_ { public string word, line; public FolkAnim f; public Kid k; public Vector2 p, v; public float yaw, y, need, left, pace, top, pitch, heave, tired, hop; public Run by; public Transform head; public string[] ask, yes, no, run, slip; public Transform handL, handR; public bool any; }
    class Run { public Kid k; public int step, lane, rank; public Note n; public Who_ g; public float t, stretch, over, time, wait, side = -1, yank, plan; public Vector2 off, last; public bool lost, done; }      // step 0 쪽지로, 1 읽기, 2 찾기, 3 일으키기, 4 손잡고 뛰기
    class Note { public Vector2 p; public Transform t; public Mesh m; public string word; public Who_ g; public Run by; public bool used; public TextMeshPro txt; public float open; }
    public static FolkAnim mom; Who_ eom;      // 이야기에서는 내 쪽지에 늘 엄마가 적혀 있음
    readonly List<Who_> men = new List<Who_>(); readonly List<Run> all = new List<Run>(); readonly List<Note> notes = new List<Note>(); Run Us; float clock, sayIn; int ranks, wrong, slips, yanks; bool live, pointed; readonly Hwik hw = new Hwik(); Vector2 dirW = Vector2.up;
    static readonly Vector2[] Spot = { new Vector2(-17.2f, -3.4f), new Vector2(17.4f, 1.8f), new Vector2(-15.6f, 5.4f), new Vector2(16.2f, -4.2f), new Vector2(-6.2f, 8.6f), new Vector2(8.2f, 8.8f) };

    Who_ Man(string word, string line, FolkAnim f, Kid k, float need, float top, float pitch, string[] ask, string[] yes, string[] no, string[] run, string[] slip) { var g = new Who_ { word = word, line = line, f = f, k = k, need = need, top = top, pitch = pitch, ask = ask, yes = yes, no = no, run = run, slip = slip, head = k != null ? k.a.Head : f.HeadBone, y = k != null ? k.y : L(f.transform.position).y }; foreach (var t in f.GetComponentsInChildren<Transform>()) if (t.name == "HandL") g.handL = t; else if (t.name == "HandR") g.handR = t; men.Add(g); return g; }
    protected override IEnumerator Rounds()
    {
        score[0] = score[1] = 0; hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); phase = "모임"; talk.Hint(); Fresh_(); all.Clear(); men.Clear(); notes.Clear(); clock = 0; ranks = wrong = slips = yanks = 0; live = pointed = false; sayIn = 2; close = 1; hw.Clear();
        Man("빨간 모자", "빨간 모자 쓴\n아저씨", guests[0], null, 3, 3.75f, .56f, new[] { "아저씨! 저랑 뛰어요!", "빨간 모자 아저씨! 빨리요!" }, new[] { "나? 나 구두 신었는데?", "어이구, 나 방금 밥 먹었어." }, new[] { "나 아닌 거 같은데. 다시 봐 봐.", "쪽지 줘 봐. 에이, 나 아니네." }, new[] { "야 야, 천천히!", "아저씨 옛날엔 빨랐다!" }, new[] { "어이쿠, 손 빠졌다!", "야, 나 두고 가냐!" }); Man("파마머리", "파마머리\n아주머니", guests[1], null, 2, 3.45f, .98f, new[] { "아줌마! 같이 가요!", "파마머리 아줌마죠? 맞죠?" }, new[] { "어머, 나? 진짜 나야?", "아이고, 나 치마 입었는데." }, new[] { "아줌마 아니야. 딴 사람 찾아봐.", "나 말고 저기 저쪽 아니니?" }, new[] { "어머 어머, 넘어져!", "얘, 손 꽉 잡아!" }, new[] { "어머, 놓쳤다!", "얘! 나 여기 있어!" }); Man("할머니", "머리 하얀\n할머니", guests[2], null, 1, 2.55f, .86f, new[] { "할머니! 저랑 가요!", "할머니, 손 주세요!" }, new[] { "오야 오야, 가자.", "뛰는 건 못 해도 걷는 건 잘해." }, new[] { "할미 찾는 거 아니여?", "이잉, 나는 아닌갑네." }, new[] { "아이고, 숨차다.", "살살 가자, 살살." }, new[] { "아가, 할미 여기 있다.", "손을 놓으면 어쩐다냐." }); Man("뿔테 안경", "뿔테 안경\n쓴 친구", kid[2].f, kid[2], 2, 3.60f, 1.04f, new[] { "야 너 안경 맞지? 가자!", "현우야! 뛰어!" }, new[] { "원래 이런 건 달리기 잘하는 애 데려가는 거거든?", "잠깐만, 안경 흘러내려!" }, new[] { "나 아니거든? 쪽지 다시 읽어 봐.", "그건 내가 아니라 딴 사람이거든?" }, new[] { "안경! 안경 벗겨져!", "너무 빠르거든?" }, new[] { "야, 손 놓으면 실격이거든?", "나 두고 가면 어떡해!" });
        int[] pick = Enumerable.Range(0, 6).ToArray(); float best = 99; for (int q = 0; q < 80; q++) { var p = Enumerable.Range(0, 6).OrderBy(_ => Random.value).ToArray(); float lo = 99, hi = 0; for (int i = 0; i < 4; i++) { float c = (Spot[p[i]] - new Vector2(-1.4f, -8)).magnitude / 3.4f + men[i].need * .45f + (Spot[p[i]].magnitude - Hub) / (men[i].top * .82f); lo = Mathf.Min(lo, c); hi = Mathf.Max(hi, c); } if (hi - lo < best - .6f || hi - lo < best && Random.value < .5f) { best = hi - lo; pick = p; } }
        for (int i = 0; i < 4; i++) { var g = men[i]; g.p = Spot[pick[i]] + Random.insideUnitCircle * .5f; g.yaw = Mathf.Atan2(-g.p.y, -g.p.x); if (g.k != null) { g.k.set = true; g.k.m.Stand(g.p, g.yaw); } Show(g, .1f); }
        { var c = new[] { 4, 5, 6, 7, 9 }; int q = 0; foreach (int i in c) { var s = Spot[pick[q < 2 ? 4 : q < 4 ? 5 : R(0, 1) < .5f ? 0 : 1]] + Dir(q * 2.1f) * (q == 4 ? 1.3f : .55f); kid[i].m.Stand(s, Mathf.Atan2(-s.y, -s.x)); kid[i].want = Vector2.zero; q++; } }
        var words = men.Select(g => (g, g.line)).Append((null, "어른\n아무나 한 명")).OrderBy(_ => Random.value).ToList(); for (int i = 0; i < 5; i++) { var n = new Note { p = new Vector2(-1.4f + R(-.35f, .35f), -6.15f - .98f * i), g = words[i].Item1, word = words[i].Item2 }; Paper_(n); notes.Add(n); }
        eom = null; if (story && mom) { eom = Man("엄마", "엄마", mom, null, 2, 3.35f, .98f, new[] { "엄마! 빨리! 뛰어!", "엄마, 나랑 가야 돼!" }, new[] { "나? 지금? 나 김밥 먹는데!", "어머, 왜. 뭔데 그래." }, new[] { "우리 애 저기 뛰는데.", "아니야, 난 우리 애 거야." }, new[] { "야, 신발! 신발 벗겨져!", "천천히 좀 가! 엄마 구두야!" }, new[] { "야! 엄마를 두고 가냐!", "아이고, 신발!" }); eom.p = new Vector2(-16.4f, -1.4f); eom.yaw = 0; Show(eom, .1f); }
        int[] ids = { 0, 1, 3, 8 }; ids = ids.OrderBy(_ => Random.value).ToArray(); for (int i = 0; i < 4; i++) { var k = kid[ids[i]]; var r = new Run { k = k, lane = i }; k.m.Stand(new Vector2(Xs, LaneY(i)), 0); k.want = Vector2.zero; all.Add(r); if (k == My) Us = r; } Deok.skill = Mathf.Clamp01(.12f + hard * .85f); kid[3].skill = Mathf.Clamp01(.10f + hard * .7f); kid[8].skill = Mathf.Clamp01(.05f + hard * .75f);
        lookY = 0; lookP = 0; Eye(true); cam.Cut(); hud.Tag("손님 찾기", "쪽지에 적힌 사람 손잡고 동그라미로"); foreach (var k in kid) Pose(k, .1f); yield return Ready(new Vector2(Xs + .5f, LaneY(0) + 1.5f), new Vector2(.4f, -1), all.Select(r => r.k)); live = true; phase = "달리기"; hud.Big("탕!", .4f, Gold); talk.Hint("WASD", "뛰기", "E", "쪽지 줍기");
        StartCoroutine(After(1.4f, () => SamAt(new Vector2(.15f, 1.15f), new Vector2(0, -1))));
        while (!Us.done && clock < 90 && !(ranks >= 3 && clock > all.Where(r => r.done).Max(r => r.time) + 7)) { float dt = Time.deltaTime; clock += dt; sayIn -= dt; stroke = Pad.Stroke(); foreach (var r in all) { r.t += dt; r.wait -= dt; r.yank -= dt; if (r.done) { r.k.want = Vector2.zero; continue; } if (r == Us) Mine(dt); else Other(r, dt); } Step_(dt); See_(dt); yield return null; }
        live = false; int rank = Us.done ? Us.rank : 4; bool win = rank == 1; var dk = all.First(r => r.k == Deok); score[dk.done && (!Us.done || dk.rank < rank) ? 1 : 0] = 1; hard = Mathf.Clamp(hard + (win ? .12f : rank == 2 ? -.04f : -.12f), .05f, .95f); last = $"{bouts + 1}판 {(win ? "이김" : "짐")} {rank}등 {clock:0.0}초, 쪽지 {(Us.n?.g?.word ?? "아무나")} 틀림 {wrong} 놓침 {slips} 당김 {yanks}, 덕배 {(dk.done ? dk.time.ToString("0.0") : dk.step + "칸")}"; phase = "들어옴"; talk.Hint(); hud.Big(rank == 1 ? "일등" : rank + "등", 1.3f, rank == 1 ? Gold : rank < 4 ? Cream : Pale); gwan.Up(0, 1, 2); Play(Whistle, .4f);
        for (float t = 0; t < 1.7f; t += Time.deltaTime) { stroke = Vector2.zero; foreach (var r in all) r.k.want = Vector2.zero; Step_(Time.deltaTime); View(Time.deltaTime, 0); yield return null; }
        var mine = Us.n?.g?.word ?? ""; foreach (var r in all) { r.k.a.Off(); r.k.a.reachW = r.k.a.reachW2 = 0; } kid[2].set = false; foreach (var g in men) { g.f.speed = g.f.dash = 0; g.f.grip[0].w = g.f.grip[1].w = 0; g.f.hop = 0; if (g.k == null) { g.p = new Vector2(3.4f + men.IndexOf(g) * .9f, 2.2f); g.yaw = -Mathf.PI / 2; Show(g, .1f); } } foreach (var n in notes) n.t.gameObject.SetActive(false);
        if (rank < 4) yield return Stamp(rank); else place_ = 4; var first = all.FirstOrDefault(r => r.rank == 1) ?? Us; yield return Finale(win, rank == 1 ? "일등 도장!" : rank < 4 ? rank + "등 도장" : "꼴찌", k => k == first.k || rank < 3 && k == My, win ? new[] { "네 거 쉬운 거잖아.", "나 같은 데만 세 바퀴 돌았어.", "우리 아빠 쪽지는 왜 없냐고." } : new[] { "금방 찾았어.", "너 손님 놓치고 혼자 뛰더라? 다 봤어.", "내가 이겼다." });
    }
    protected override void Wipe() { foreach (var g in men) { g.f.hop = 0; g.f.grip[0].w = g.f.grip[1].w = 0; if (g.k != null) g.k.set = false; } men.Clear(); all.Clear(); notes.Clear(); base.Wipe(); }

    // ── 쪽지 ── 반으로 접혀 있다가 펴짐
    void Paper_(Note n)
    {
        n.m = new Mesh(); n.m.MarkDynamic(); n.t = Put("쪽지", n.m, paperMat, V3(n.p, .012f)); set_.Add(n.t.gameObject); n.t.localRotation = Quaternion.Euler(0, R(-50, 50), 0); var x = new GameObject("글씨").AddComponent<TextMeshPro>(); x.transform.SetParent(n.t, false); x.font = talk.font; x.text = n.word; x.fontSize = .34f; x.renderer.sortingOrder = 3; x.color = new Color(.12f, .13f, .20f); x.alignment = TextAlignmentOptions.Center; x.textWrappingMode = TextWrappingModes.NoWrap; x.rectTransform.sizeDelta = new Vector2(.26f, .17f); x.transform.localPosition = new Vector3(-.018f, .0016f, .012f); x.transform.localRotation = Quaternion.Euler(90, 0, 0); n.txt = x; Fold_(n, 0);
    }
    void Fold_(Note n, float u) { n.open = u; const float w = .128f, h = .085f; float a = Mathf.Lerp(12, 178, u) * Mathf.Deg2Rad * .5f, c = Mathf.Sin(a) * h, y = Mathf.Cos(a) * h; var v = new[] { new Vector3(-w, 0, -c), new Vector3(w, 0, -c), new Vector3(-w, y, 0), new Vector3(w, y, 0), new Vector3(-w, 0, c), new Vector3(w, 0, c) }; if (u > .02f) for (int i = 0; i < 6; i++) v[i].y -= y; const float U = .3535f, V0 = .1504f, V1 = .3848f, M = (V0 + V1) / 2; var q = new[] { new Vector2(.004f, V0), new Vector2(U, V0), new Vector2(.004f, M), new Vector2(U, M), new Vector2(.004f, V1), new Vector2(U, V1) }; n.m.Clear(); n.m.vertices = v.Concat(v).ToArray(); n.m.uv = q.Concat(q).ToArray(); n.m.triangles = new[] { 0, 2, 1, 1, 2, 3, 2, 4, 3, 3, 4, 5, 7, 8, 6, 9, 8, 7, 9, 10, 8, 11, 10, 9 }; n.m.RecalculateNormals(); n.m.RecalculateBounds(); n.txt.enabled = u > .8f; }
    IEnumerator Grab_(Run r, Note n)
    {
        if (r == Us && eom != null && eom.by == null) { n.g = eom; n.word = n.txt.text = "엄마"; n.txt.fontSize = .52f; } n.by = r; r.n = n; r.step = Read_; r.t = 0; r.k.m.v *= .3f; r.k.want = Vector2.zero; var a = r.k.a; a.Go(Acting.Squat, 5, .7f); for (float t = 0; t < .26f; t += Time.deltaTime) { a.reach = n.t.position + Vector3.up * .02f; a.reachW = Mathf.Clamp01(t / .16f); yield return null; if (n.t == null) yield break; } Sfx.Play(ear, Rustle, .7f * Near(r.k)); n.t.gameObject.SetActive(r == Us || Near(r.k) > .2f); var p0 = n.t.position; var q0 = n.t.rotation; a.Go(Peek, 4.5f, .75f); a.Face(0); if (r == Us) { phase = "쪽지"; talk.Hint(); }
        for (float t = 0; ; t += Time.deltaTime)
        {
            if (n.t == null || r.n != n) yield break; float u = Mathf.SmoothStep(0, 1, t / .24f); var b = a.transform; var hold = b.position + b.forward * .27f + b.right * (r == Us ? .17f : 0) + Vector3.up * (.86f * r.k.scale); var face = b.rotation * Quaternion.Euler(-54, r == Us ? 6 : 0, 0); n.t.SetPositionAndRotation(Vector3.Lerp(p0, hold, u), Quaternion.Slerp(q0, face, u)); Fold_(n, Mathf.SmoothStep(0, 1, (t - .14f) / .30f)); a.reach = n.t.position + b.right * .115f; a.reach2 = n.t.position - b.right * .115f; a.reachW = a.reachW2 = Mathf.Max(a.reachW2, Mathf.Clamp01(t / .15f)); a.See(n.t.position);
            if (t > (r == Us ? .95f : Mathf.Lerp(2.0f, .75f, r.k.skill))) break; yield return null;
        }
        Sfx.Play(ear, Rustle, .4f * Near(r.k), 1.3f); n.t.gameObject.SetActive(false); a.Off(); a.reachW = a.reachW2 = 0; a.lookW = 0; r.step = 2; r.t = 0; r.last = r.k.m.p; r.plan = 0; r.lost = r != Us && Random.value > Mathf.Lerp(.25f, .95f, r.k.skill); if (r == Us) { phase = "찾기"; pointed = false; talk.Hint("WASD", "뛰기", "E", "그 사람 앞에서"); Tell(My, n.g == null ? "어른 아무나? 아싸." : n.g == eom ? "엄마? 엄마 어디 앉아 있더라." : n.g.k != null ? "안경? 안경 쓴 애가 누구지?" : n.g == men[0] ? "빨간 모자?" : n.g == men[1] ? "파마머리가 어디 있어!" : "할머니! 할머니 어디 계세요!"); } else if (r.k == Deok) Tell(Deok, n.g == null ? "아무나? 이거 완전 쉽잖아!" : "이게 누구야! 글씨 누가 썼어!", "아 이거 어려운 거잖아!");
    }

    // ── 뛰기 ──
    bool Fits(Run r, Who_ g) => r.n.g == g || r.n.g == null && g.k == null;
    void Ask(Run r, Who_ g)
    {
        if (g.by != null) { if (r == Us && sayIn < 0) { sayIn = 1.5f; Tell(g.by.k, g.by.k == Deok ? "내가 먼저 잡았거든!" : "안 돼, 내가 먼저 왔어!"); } return; } r.k.m.v *= .2f; Tell(r.k, r.n.g == null ? new[] { "저랑 가요! 아무나 된대요!" } : g.ask); if (!Fits(r, g)) { if (r == Us) wrong++; r.wait = .8f; StartCoroutine(After(.55f, () => Talk_(g, g.no))); r.k.a.Face(3); StartCoroutine(After(.8f, () => r.k.a.Face(6))); return; }
        g.by = r; r.g = g; g.left = g.need; r.step = 3; r.t = 0; r.wait = .35f; r.over = 0; r.side = Mathf.Sign(Vector2.Dot(Turn90(g.p.normalized), g.p - r.k.m.p) + .001f); StartCoroutine(After(.5f, () => { if (g.by == r) Talk_(g, g.yes); })); if (r == Us) { phase = "일으키기"; hw.Clear(); talk.Hint("마우스 휙", "손 잡아끌기"); Rumble(.3f, .05f); }
    }
    void Talk_(Who_ g, string[] s) { if (Near_(g) < .15f) return; var t = Fresh(s); talk.Tell(g.head, t, false, true); Voice.Say(mouth1, t, g.pitch, .30f * Near_(g)); } float Near_(Who_ g) => Mathf.Clamp01(1.25f - (g.p - My.m.p).magnitude / 11);
    // 휙 당김. 팔이 팽팽해졌다가 한 발 끌려옴
    void Yank(Run r, float pw) { var g = r.g; if (r.yank > 0 || g == null) return; r.yank = .34f; var d = (r.k.m.p - g.p).normalized; if (r == Us) { yanks++; Thud(.03f); Rumble(.35f + .4f * pw, .06f); } Sfx.Play(ear, Ppodeuk, (.3f + .4f * pw) * Near(r.k), R(.9f, 1.15f)); if (r.step == 3) { g.left -= .65f + .75f * pw; g.v = d * (1.0f + 1.6f * pw); g.heave = 1; r.k.a.Kick(3, -90); if (g.left <= 0) Go_(r); } else { g.pace = Mathf.Min(g.top, g.pace + .25f + .5f * pw); g.v += d * (.5f + .7f * pw); g.heave = .6f; r.over += .10f * pw; } }
    void Go_(Run r) { var g = r.g; r.step = 4; r.t = 0; r.over = 0; g.pace = 1.7f; g.tired = R(3, 6); puffs.Dust(g.p, .6f, 6); Snd("step", .5f * Near(r.k)); r.k.a.Off(); if (r == Us) { phase = "손잡고"; hud.Big("", .5f, Gold); gwan.Up(0, .7f, 1.5f); talk.Hint("W", "뛰기", "떼기", "맞춰 주기", "마우스 휙", "당겨서 재촉"); } }
    void Slip(Run r) { var g = r.g; r.step = 2; r.wait = .55f; g.by = null; r.g = null; g.v *= .3f; g.pace = 0; g.need = 1; r.k.a.reachW = r.k.a.reachW2 = 0; g.f.grip[0].w = g.f.grip[1].w = 0; Sfx.Play(ear, Clap(2), .5f * Near(r.k), .8f); if (r == Us) { slips++; phase = "찾기"; hud.Big("", .7f, Pale); cam.Shake(.2f); Rumble(.6f, .08f); talk.Hint("WASD", "뛰기", "E", "다시 손잡기"); } StartCoroutine(After(.2f, () => Talk_(g, g.slip))); }
    void Mine(float dt)
    {
        var r = Us; var k = My; Turn_(.55f * (r.step == 3 ? .3f : 1)); if (r.step == Read_) { k.want = Vector2.zero; return; } k.want = r.wait > 0 || r.step == 3 ? Vector2.zero : Keys(3.55f); bool e = Down(Key.E);
        if (r.step == 0) { var n = notes.Where(q => q.by == null && !q.used).OrderBy(q => (q.p - k.m.p).sqrMagnitude).FirstOrDefault(); if (n != null) { float d = (n.p - k.m.p).magnitude; if (d < 2.6f) talk.Mark(n.t.position + Vector3.up * .2f, "E", "쪽지"); if (e && d < 1.0f) StartCoroutine(Grab_(r, n)); } return; }
        if (r.step == 2 && r.wait <= 0) { var g = men.OrderBy(q => (q.p - k.m.p).sqrMagnitude).First(); float d = (g.p - k.m.p).magnitude; if (d < 2.4f) talk.Mark(g.head.position + Vector3.up * .26f, "E", r.n.g == g && g.need == 1 && g.pace == 0 && slips > 0 ? "손잡기" : "저랑 가요"); if (e && d < 1.35f) Ask(r, g); return; }
        if (r.g != null && (stroke.sqrMagnitude > 1e-8f || hw.Going)) { var way = hw.Going ? dirW : stroke.normalized; if (!hw.Going) dirW = way; if (hw.Step(stroke, way, Real.Dt) && r.wait <= 0) Yank(r, hw.power); }
    }
    void Step_(float dt)
    {
        foreach (var k in kid) if (k != kid[2]) { if (!all.Any(r => r.k == k)) { k.want = Vector2.zero; Aim(k.m, My.m.p - k.m.p, dt, 4); if (live && Random.value < dt * .25f) StartCoroutine(Hop(k.a, 2)); } Drive(k, dt, 10); if (k.want.sqrMagnitude > .3f) Aim(k.m, k.want, dt, 12); }
        foreach (var g in men) Guest(g, dt); Bump(.18f); foreach (var r in all) { foreach (var g in men) { if (g.by == r) continue; var d = r.k.m.p - g.p; float l = d.magnitude; if (l < .42f && l > 1e-3f) r.k.m.p += d / l * (.42f - l); } if (r.step != Read_ && r.g == null && !r.done && live) r.k.a.Face(6); Hold_(r, dt); Pose(r.k, dt); if (live && r.step == 4 && !r.done && r.k.m.p.magnitude < Hub && r.g.p.magnitude < Hub + .15f) { r.done = true; r.rank = ++ranks; r.time = clock; Play(Clap(0), .5f); Confetti(V3(r.k.m.p, 1.4f), 12, .8f); if (r == Us) Rumble(.4f, .1f); else if (r.k == Deok) Tell(Deok, "일등! 우리가 일등!", "들어왔다! 손 안 놓쳤다!"); } }
        foreach (var k in kid) if (k != kid[2] && !all.Any(r => r.k == k)) Pose(k, dt);
        // 오래 헤매면 그 옆에 있는 사람이 부름
        if (live && Us.step == 2 && Us.t > 4.5f && !pointed && Us.n.g != null && Us.n.g.by == null && (Us.n.g.p - My.m.p).magnitude > 4) { pointed = true; var g = Us.n.g; StartCoroutine(Wave_(g)); talk.Tell(g.head, g.k != null ? "여기! 나 여기 있거든!" : g == eom ? "야! 엄마 여기 있어!" : g == men[0] ? "여기여, 여기! 빨간 모자!" : g == men[1] ? "얘! 아줌마 여기 있다!" : "아가, 할미 여기 있다!", false, true); Voice.Say(mouth1, "여기 여기 있다", g.pitch, .25f); }
        if (live && Us.step == 2 && Us.n.g != null && Us.n.g.by != null && Us.n.g.by != Us) { Us.n.used = true; Us.n = null; Us.step = 0; Us.t = 0; hud.Tag("먼저 데려갔다", "다른 쪽지 줍기"); talk.Hint("WASD", "뛰기", "E", "다른 쪽지 줍기"); Tell(My, "어! 내가 찾던 사람인데!"); }
    }
    IEnumerator Wave_(Who_ g) { for (float t = 0; t < 2.2f; t += Time.deltaTime) { float u = Mathf.Clamp01(Mathf.Min(t * 4, (2.2f - t) * 4)); var at = W(V3(g.p, 0)) + Vector3.up * (g.k != null ? 1.24f : 1.72f) + stage.TransformDirection(F3(Turn90(Dir(g.yaw)))) * (-.26f - .10f * Mathf.Sin(t * 11)); if (g.by != null) break; if (g.k != null) { g.k.a.reach = at; g.k.a.reachW = u; } else { g.f.grip[0].at = at; g.f.grip[0].w = u; } yield return null; } if (g.by == null) { if (g.k != null) g.k.a.reachW = 0; else g.f.grip[0].w = 0; } }
    // 따라오는 사람. 손이 닿는 데까지는 자기 빠르기로, 팽팽하면 끌려서 빨라짐
    void Guest(Who_ g, float dt)
    {
        var r = g.by; g.heave = Mathf.MoveTowards(g.heave, 0, dt * 2.4f); if (r == null) { g.v = Vector2.MoveTowards(g.v, Vector2.zero, dt * 5); var to = My.m.p - g.p; if (to.magnitude < 6) Face2(g, to, dt * 2.5f); }
        else if (r.step == 3) { g.v = Vector2.MoveTowards(g.v, Vector2.zero, dt * 5.5f); Face2(g, r.k.m.p - g.p, dt * 5); float d = (r.k.m.p - g.p).magnitude; var n = (r.k.m.p - g.p) / Mathf.Max(.1f, d); if (d < .62f) r.k.m.p = g.p + n * .62f; if (d > .80f) r.k.m.p = Vector2.Lerp(r.k.m.p, g.p + n * .80f, dt * 6); Aim(r.k.m, -n, dt, 9); }
        else
        {
            var dir = r.k.m.Speed > .4f ? r.k.m.v.normalized : r.done ? Dir(r.k.m.yaw) : (Vector2.zero - r.k.m.p).normalized; var want = r.k.m.p - dir * .16f + Turn90(dir) * r.side * .50f; var d = want - g.p; float gap = (g.p - r.k.m.p).magnitude; r.stretch = Mathf.Max(0, gap - .52f); bool taut = r.stretch > .10f; g.pace = Mathf.Clamp(g.pace + dt * (taut ? .55f + 1.5f * Mathf.Min(.45f, r.stretch) : r.k.m.Speed < 1 ? -1.0f : -.10f), 1.2f, g.top);
            g.tired -= dt; if (g.tired < 0 && live) { g.tired = R(4, 7); g.pace *= g == men[2] ? .62f : .78f; if (Random.value < .7f && sayIn < 0) { sayIn = 2.5f; Talk_(g, g.run); } } float sp = Mathf.Min(g.pace, d.magnitude * 6); g.v = Vector2.Lerp(g.v, d.normalized * sp, 1 - Mathf.Exp(-9 * dt)); if (g.v.sqrMagnitude > .3f) Face2(g, g.v, dt * 9); if (!live || r.done) return_(g, dt); else
            {
                // 팔 길이까지만. 더 가면 서로 끌림
                float lim = .62f; if (r.stretch > .16f) { var n = (g.p - r.k.m.p) / gap; float pull = (r.stretch - .16f) * 22; r.k.m.v += n * pull * dt * (g == men[2] ? .8f : 1); g.v -= n * pull * .55f * dt; } r.over = r.stretch > .44f ? r.over + dt * (1 + (r.stretch - .44f) * 5) : Mathf.Max(0, r.over - dt * 2); if (r.stretch > .3f && Random.value < dt * 9) Sfx.Play(ear, Ppodeuk, .28f * Near(r.k), 1 + r.stretch); if (r.over > .42f || r.stretch > lim) Slip(r);
            }
        }
        g.p += g.v * dt; Show(g, dt); void return_(Who_ x, float q) { x.v = Vector2.MoveTowards(x.v, Vector2.zero, q * 6); }
    }
    void Face2(Who_ g, Vector2 d, float step) { if (d.sqrMagnitude < 1e-4f) return; g.yaw += Mathf.Clamp(Mathf.DeltaAngle(g.yaw * Mathf.Rad2Deg, Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg) * Mathf.Deg2Rad, -step, step); }
    void Show(Who_ g, float dt)
    {
        float s = g.v.magnitude; if (g.k != null) { g.k.m.p = g.p; g.k.m.v = g.v; g.k.m.yaw = g.yaw; if (g.by != null && g.by.step == 3) g.k.a.Go(Lean_, 4, .6f); else g.k.a.Off(); g.k.a.Face(g.by != null ? g.by.step == 3 ? 3 : 6 : 0); Pose(g.k, dt); return; }
        g.f.transform.SetPositionAndRotation(W(new Vector3(g.p.x, g.y, g.p.y)), stage.rotation * Quaternion.Euler(0, 90 - g.yaw * Mathf.Rad2Deg, 0)); g.f.speed = s; g.f.dash = g == men[2] ? 0 : Mathf.InverseLerp(2.3f, 3.0f, s); g.f.lean = Mathf.Lerp(g.f.lean, g.by != null && g.by.step == 3 ? -9 + 15 * g.heave : g.by != null ? 5 : 0, dt * 8);
    }
    // 맞잡은 손
    void Hold_(Run r, float dt)
    {
        var a = r.k.a; var g = r.g; if (g == null) { if (r.step != Read_ && r.step != 0) { a.reachW = Mathf.MoveTowards(a.reachW, 0, dt * 6); a.reachW2 = Mathf.MoveTowards(a.reachW2, 0, dt * 6); } return; } var fo = Dir(r.k.m.yaw); bool left_ = Vector2.Dot(Turn90(fo), g.p - r.k.m.p) > 0; float h = g.k != null ? .60f : g == men[2] ? .66f : .70f; var m = Vector2.Lerp(r.k.m.p, g.p, .47f); var at = W(new Vector3(m.x, h + .05f * r.stretch + .02f * Mathf.Sin(clock * 9), m.y)); if (g == men[2] && g.handL) at = Vector3.Lerp(at, (g.handL.position + g.handR.position) / 2, .6f);
        float up = dt * 7; if (r.step == 3) { a.reach = at; a.reach2 = at + Vector3.down * .05f; a.reachW = Mathf.MoveTowards(a.reachW, 1, up); a.reachW2 = Mathf.MoveTowards(a.reachW2, 1, up); a.Go(Lean_, 4, .6f); a.Face(6); } else { if (left_) { a.reach2 = at; a.reachW2 = Mathf.MoveTowards(a.reachW2, 1, up); a.reachW = Mathf.MoveTowards(a.reachW, 0, up); } else { a.reach = at; a.reachW = Mathf.MoveTowards(a.reachW, 1, up); a.reachW2 = Mathf.MoveTowards(a.reachW2, 0, up); } }
        bool gl = Vector2.Dot(Turn90(Dir(g.yaw)), r.k.m.p - g.p) > 0; if (g.k != null) { var b = g.k.a; if (gl) { b.reach2 = at; b.reachW2 = Mathf.MoveTowards(b.reachW2, 1, up); b.reachW = Mathf.MoveTowards(b.reachW, 0, up); } else { b.reach = at; b.reachW = Mathf.MoveTowards(b.reachW, 1, up); b.reachW2 = Mathf.MoveTowards(b.reachW2, 0, up); } } else if (g != men[2]) { int i = gl ? 1 : 0; g.f.grip[i].at = at; g.f.grip[i].w = Mathf.MoveTowards(g.f.grip[i].w, 1, up); g.f.grip[1 - i].w = Mathf.MoveTowards(g.f.grip[1 - i].w, 0, up); }
    }
    bool peek; void See_(float dt)
    {
        var r = Us; if (r.step == Read_ && r.n != null && r.t > .28f) { var b = My.a.transform; var f = L(b.position); var fw = Dir(My.m.yaw); var rt = -Turn90(fw); var at = L(r.n.t.position); Glide(f + F3(-fw * .16f + rt * .47f) + Vector3.up * 1.30f, at + F3(rt * -.01f), 34, .16f, !peek); peek = true; hud.Tag(); cam.clear = true; return; } peek = false; cam.clear = false; if (r.step == 3) { var mid = (r.g.p + My.m.p) / 2; var d = (My.m.p - r.g.p).normalized; var s = Turn90(d); if (Vector2.Dot(Right_, s) < 0) s = -s; Glide(V3(mid - Ahead * 1.9f + s * .5f, 1.25f), V3(mid, .92f), 46, .35f); } else View(dt, r.step == 4 ? 1.4f : .6f);
        string w = r.n == null ? "" : r.n.word.Replace("\n", " "); int pl = 1 + all.Count(q => q != r && (q.done || q.step > r.step || q.step == r.step && q.step == 4 && q.k.m.p.magnitude < My.m.p.magnitude)); if (r.step == 0 && r.n == null && r.t < 60 && notes.All(n => !n.used)) hud.Tag("쪽지 줍기", "아무거나 하나"); else if (r.step == 2) hud.Tag(w, r.t < 6 || pl == 1 ? "어디 있나 둘러보기" : $"{pl}등"); else if (r.step == 3) hud.Tag(w, "휙 당겨서 데려가기"); else if (r.step == 4) hud.Tag($"{pl}등, {Mathf.Max(0, Mathf.CeilToInt(My.m.p.magnitude - Hub))}걸음 남음", r.stretch > .40f ? "손 놓칠 듯" : r.stretch > .12f ? "" : "더 빨리");
    }

    // ── 다른 애들 ──
    void Other(Run r, float dt)
    {
        var k = r.k; float s = k.skill, fast = Mathf.Lerp(2.7f, 3.55f, s); if (r.step == Read_ || r.wait > 0) { k.want = Vector2.zero; return; } if (r.step == 0) { var n = notes.Where(q => q.by == null && !q.used).OrderBy(q => (q.p - k.m.p).sqrMagnitude).FirstOrDefault(); if (n == null) { k.want = Vector2.zero; return; } k.want = (n.p - k.m.p).normalized * fast; if ((n.p - k.m.p).magnitude < .55f) StartCoroutine(Grab_(r, n)); return; }
        if (r.step == 2)
        {
            var g = r.n.g; if (g == null) { g = men.Where(q => q.k == null && q.by == null && q != eom).OrderBy(q => (q.p - k.m.p).magnitude + (Us.n != null && Us.n.g == q && hard < .5f ? 14 : 0)).FirstOrDefault(); if (g == null) { r.n = null; r.step = 0; return; } } else if (g.by != null && g.by != r) { r.n.used = true; r.n = null; r.step = 0; return; }
            Vector2 to = g.p; if (r.lost) { if (r.plan <= 0) { r.plan = 1; r.off = Spot[Random.Range(0, 6)]; } to = r.off; if (r.t > Mathf.Lerp(3.2f, 1.2f, s) || (to - k.m.p).magnitude < 2) { r.lost = false; if (k == Deok && sayIn < 0) { sayIn = 3; Tell(Deok, "없잖아! 어디 간 거야!", "아 저기 있네!"); } } } k.want = (Route(k.m.p, to) * fast); if ((g.p - k.m.p).magnitude < .95f) Ask(r, g); return;
        }
        if (r.step == 3) { k.want = Vector2.zero; if (r.yank <= -Mathf.Lerp(.55f, .12f, s)) Yank(r, R(.1f, .4f + .5f * s)); return; } if (r.step == 4) { float lim = Mathf.Lerp(.18f, .34f, s) + .10f * Mathf.Sin(clock * 2 + r.lane); bool go = r.stretch < lim || Random.value < .004f * (1 - s); k.want = Route(k.m.p, Vector2.zero) * (go ? fast : Mathf.Min(fast, r.g.v.magnitude * .8f)); if (r.yank < -Mathf.Lerp(2.2f, .9f, s)) Yank(r, R(.1f, .3f + .4f * s)); }
    }
    float bt; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kE = false; if (!live || Us == null) return; var r = Us; var k = My; float dt = Mathf.Max(.004f, Time.deltaTime); bt -= dt; Vector2 to = Vector2.zero; if (r.step == 0) { var n = notes.Where(q => q.by == null && !q.used).OrderBy(q => (q.p - k.m.p).sqrMagnitude).FirstOrDefault(); if (n == null) return; to = n.p - k.m.p; if (to.magnitude < .8f && bt < 0) { kE = true; bt = .3f; } } else if (r.step == 2) { var g = r.n.g ?? men.Where(q => q.k == null && q.by == null).OrderBy(q => (q.p - k.m.p).magnitude).FirstOrDefault(); if (g == null) return; to = r.t < Mathf.Lerp(3, .6f, skill) && slips == 0 ? Dir(clock * 2.4f) : g.p - k.m.p; if ((g.p - k.m.p).magnitude < 1.2f && bt < 0) { kE = true; bt = .4f; } } else if (r.step == 3) { float cyc = Mathf.Lerp(.8f, .45f, skill), u = Mathf.Repeat(clock, cyc); if (u < .09f) mv.y = -Mathf.Lerp(1.4f, 3.0f, skill) * dt / .0004f; return; } else if (r.step == 4) { to = -k.m.p; float u = Mathf.Repeat(clock, 1.6f); if (u < .08f && skill > .5f) { mv.x = 2.2f * dt / .0004f; } if (r.stretch > Mathf.Lerp(.52f, .32f, skill)) return; mv = u < .4f ? mv : LookTo(to) * .4f; }
        if (to.sqrMagnitude > .01f) { Press(Route(k.m.p, k.m.p + to)); if (r.step != 4) mv = LookTo(to) * .5f; }
    }
}
