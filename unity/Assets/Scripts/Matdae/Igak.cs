using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 이인삼각. 내 오른발이랑 현우 왼발이 묶여 있음. A가 바깥 발, D가 묶은 발. 박자를 똑같이 맞추면 저절로 조금씩 빨라지고, 엇나가면 비틀거리다 같이 엎어짐
// 쏠리는 건 마우스로 반대쪽에 몸을 실어서 잡음. W를 누르고 맞추면 확 빨라지는데 그만큼 넘어지기 쉬움. 고깔에서는 천천히
public class Igak : Undong
{
    public static float hard = .3f; const float Xs = -9.4f, Xc = 7.4f, Rt = .50f, Wide = .172f; static float Lane(int i) => -4.9f - 1.8f * i; static float Len => 2 * (Xc - Xs) + Mathf.PI * Rt;
    protected override string[] Hello => new[] { "야, 발 묶는 끈 하나 남았다. 빨리 와.", "너 현우랑 해라. 나는 보라랑 어제 연습했다." }; protected override string[] Again => new[] { "야, 끈 풀지 마. 한 판 더 해.", "너 아직 다리 안 풀렸지? 또 하자." };
    protected override bool Ttwin(Kid k) => duo.Exists(d => d.a == k || d.b == k); protected override int Goal => 1; protected override Vector3 Behind => new Vector3(2.45f, 1.02f, -.24f); protected override float Shoulder_ => .20f;
    static readonly Acting.Pose Knee_ = new Acting.Pose().Hip(0, -.27f, .02f, 44).Back(14, 0, 0, 8, 0, 0).Head(-24).Hand(.16f, .06f, .44f, -.16f, .08f, .40f).Elbow(.6f, .6f, .5f, .5f).Foot(.03f, .035f, -.28f, -.03f, .035f, -.22f).Tip(80, 80), Reel = new Acting.Pose().Hip(0, -.09f, .05f, 22).Back(10, 0, 0, 8, 0, 0).Head(-14).Hand(.34f, .78f, .10f, -.34f, .78f, .10f).Elbow(.8f, .8f, .8f, .8f).Foot(.04f, 0, .16f, -.04f, .02f, -.14f).Tip(0, 26, 8, -8);
    // 발이 묶여서 남들처럼 다리를 벌리고 숙이면 머리가 서로 박힘. 바깥 발만 뒤로 빼고 살짝 바깥으로 숙임
    static readonly Acting.Pose JunA = new Acting.Pose().Hip(0, -.075f, .02f, 15).Back(9, 0, 3, 7, 0, 3).Head(-14, 0, 5).Hand(.17f, .61f, .04f, -.19f, .60f, .12f).Elbow(1.2f, 1.2f, .5f, .5f).Foot(.02f, 0, 0, -.02f, 0, -.15f).Tip(0, 26, 4, -6),
        JunB = new Acting.Pose().Hip(0, -.075f, .02f, 15).Back(9, 0, -3, 7, 0, -3).Head(-14, 0, -5).Hand(.19f, .60f, .12f, -.17f, .61f, .04f).Elbow(1.2f, 1.2f, .5f, .5f).Foot(.02f, 0, -.15f, -.02f, 0, 0).Tip(26, 0, 6, -4);
    static AudioClip Cham(bool tied) => Sfx.New(tied ? "묶은 발 턱" : "바깥 발 탁", .16f, (t, r) => ((float)r.NextDouble() - .5f) * (tied ? 1.1f : .8f) * Mathf.Exp(-t * (tied ? 38 : 60)) + Mathf.Sin(6.2832f * (tied ? 120 : 175) * t) * .42f * Mathf.Exp(-t * 34)); static AudioClip Kkeun => Sfx.New("끈 뿌득", .3f, (t, r) => ((float)r.NextDouble() - .5f) * Mathf.Exp(-t * 12) * Mathf.Max(0, Mathf.Sin(t * 6.2832f * (46 - 60 * t))) * 1.5f);

    class Duo { public Kid a, b; public int lane, n, rank, chain, falls, good; public float s, q = 1, T = .54f, since, v, tip, tipV, wob, fall, ease, next, time, noise; public bool done, warned; public Cord band; public Vector3[] pts = new Vector3[17]; public Transform fa, fb; }      // n 디딘 발 수(짝수면 다음이 바깥 발), q 지금 발이 간 몫, T 짝이 기다리는 사이, tip 쏠린 만큼(1이면 넘어짐), wob 엇박 쌓인 것
    readonly List<Duo> duo = new List<Duo>(); Duo Us => duo[0]; float clock, shoutIn, sayIn, teulT, anT; int ranks, jal, ppalN; static int tgN; bool live, gok, yak; string an3; readonly HashSet<int> tg = new HashSet<int>();      // tg 벌써 티격태격한 조, an3 안내 셋째 칸
    static readonly (int, int)[] Pairs = { (0, 2), (1, 4), (3, 7), (8, 5) };
    Vector2 Path(Duo d, float s, out Vector2 way) { float y = Lane(d.lane), L1 = Xc - Xs, arc = Mathf.PI * Rt; if (s < L1) { way = Vector2.right; return new Vector2(Xs + s, y); } s -= L1; if (s < arc) { float a = -Mathf.PI / 2 + s / Rt; way = new Vector2(-Mathf.Sin(a), Mathf.Cos(a)); return new Vector2(Xc + Mathf.Cos(a) * Rt, y + Rt + Mathf.Sin(a) * Rt); } s -= arc; way = Vector2.left; return new Vector2(Xc - s, y + 2 * Rt); }
    bool Bend(Duo d) => d.s > Xc - Xs - .25f && d.s < Xc - Xs + Mathf.PI * Rt - .1f; float Want(Duo d) => d.T * (Bend(d) ? 1.32f : 1);

    protected override IEnumerator Rounds()
    {
        score[0] = score[1] = 0; hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null); phase = "모임"; talk.Hint(); Fresh_(); duo.Clear(); clock = 0; ranks = 0; live = gok = yak = false; shoutIn = sayIn = teulT = anT = 0; jal = ppalN = 0; an3 = ""; tg.Clear(); close = 1;
        for (int i = 0; i < 4; i++) { var d = new Duo { a = kid[Pairs[i].Item1], b = kid[Pairs[i].Item2], lane = i }; duo.Add(d); d.band = new Cord(stage, goalMat, 17, 6); set_.Add(d.band.go); d.fa = Foot_(d.a, "FootL"); d.fb = Foot_(d.b, "FootR"); d.a.set = d.b.set = true; d.noise = R(0, 50); Prop("cone", new Vector3(Xc, 0, Lane(i) + Rt)); }
        duo[1].a.skill = Mathf.Clamp01(.14f + hard * .84f); duo[2].a.skill = Mathf.Clamp01(.08f + hard * .7f); duo[3].a.skill = Mathf.Clamp01(.02f + hard * .62f); { int q = 0; foreach (int i in new[] { 6, 9 }) { kid[i].m.Stand(new Vector2(-4 + 5.5f * q++, -3.0f), -Mathf.PI / 2); Pose(kid[i], .1f); } }
        lookY = 0; lookP = 0; foreach (var d in duo) Place(d, .1f); Eye(true); cam.Cut(); hud.Tag("이인삼각"); phase = "준비"; My.a.Face(2); Malhae(kid[2], "준비", true); for (float t = 0; t < 1.7f; t += Time.deltaTime) { foreach (var d in duo) Place(d, Time.deltaTime); View(Time.deltaTime, 0); yield return null; }
        yield return Ready(new Vector2(Xs + .7f, Lane(0) + 2.0f), new Vector2(.5f, -1), new[] { My, kid[2], Deok, kid[4], kid[3], kid[7], kid[8], kid[5] }, false); live = true; phase = "달리기"; foreach (var d in duo) { d.since = .4f; d.next = R(.05f, .35f); }
        while (!Us.done && !(ranks >= 3 && clock > duo.Where(d => d.done).Max(d => d.time) + 4) && clock < 75) { float dt = Time.deltaTime; clock += dt; stroke = Pad.Stroke(); Mine(dt); for (int i = 1; i < 4; i++) Other(duo[i], dt); foreach (var d in duo) { Move(d, dt); Place(d, dt); } Rest_(dt); Annae(dt); View(dt, 0); Tag_(); if (Us.s > Len - 2.5f || Us.done) Tape(Xs, Lane(0) + 2 * Rt - .75f, Lane(0) + 2 * Rt + .75f, dt, Us.done && Us.rank == 1 ? Vector2.zero : (Vector2?)null); yield return null; }
        live = false; int rank = Us.done ? Us.rank : 4; bool win = rank == 1; score[duo[1].done && (!Us.done || duo[1].rank < rank) ? 1 : 0] = 1; hard = Mathf.Clamp(hard + (rank == 1 ? .12f : rank == 2 ? .03f : -.12f), .05f, .95f); last = $"{bouts + 1}판 {(win ? "이김" : "짐")} {rank}등 {clock:0.0}초, 딱 맞은 발 {Us.good}/{Us.n} 넘어짐 {Us.falls}, 덕배 {(duo[1].done ? duo[1].time.ToString("0.0") : $"{duo[1].s:0}m")} 넘어짐 {duo[1].falls}, 제일 빠른 박자 {Us.T:0.00}"; phase = "들어옴"; talk.Hint(); hud.Big(rank == 4 ? "꼴찌" : rank + "등", 1.3f, rank == 1 ? Gold : rank < 4 ? Cream : Pale); gwan.Up(0, rank < 3 ? 1 : .5f, 2.5f); Play(Whistle, .4f);
        for (float t = 0; t < 1.5f; t += Time.deltaTime) { float dt = Time.deltaTime; foreach (var d in duo) { if (d.v > 0) { d.v = Mathf.MoveTowards(d.v, 0, 1.5f * dt); d.s += d.v * dt; } d.q = 1; d.tipV -= (d.tip * 30 + d.tipV * 6) * dt; d.tip += d.tipV * dt; Place(d, dt); } if (win) Tape(Xs, Lane(0) + 2 * Rt - .75f, Lane(0) + 2 * Rt + .75f, dt, Vector2.zero); View(dt, 0); yield return null; }
        Loose(); if (rank < 4) yield return Stamp(rank); else place_ = 4; var first = duo.FirstOrDefault(d => d.rank == 1) ?? Us; yield return Finale(win, "", k => k == first.a || k == first.b || rank < 3 && (k == My || k.id == 2), null);
    }
    void Loose() { foreach (var d in duo) { if (d.band != null) d.band.Hide(); foreach (var k in new[] { d.a, d.b }) { k.f.beat = -1; k.set = false; k.m.lean = Vector2.zero; k.m.v = Vector2.zero; k.a.reachW = k.a.reachW2 = 0; k.a.Off(); } } }
    protected override void Wipe() { foreach (var k in kid) { k.f.beat = -1; k.set = false; } duo.Clear(); base.Wipe(); }
    static Transform Foot_(Kid k, string n) { foreach (var t in k.a.GetComponentsInChildren<Transform>()) if (t.name == n) return t; return k.a.transform; }
    void Tag_() => hud.Tag($"{duo.Count(d => d != Us && (d.done || d.s > Us.s)) + 1}등");
    // 셋째 칸은 그때 쓸 것만. 비틀거리면 구호, 잘 맞고 있으면 빨리, 아니면 균형
    void Annae(float dt) { anT -= dt; var d = Us; string k = d.wob > .5f ? "Space" : ppalN < 2 && d.chain > 5 && d.T > .33f && !Bend(d) ? "W" : "마우스"; if (k == an3 || anT > 0) return; if (an3 == "W") ppalN++; an3 = k; anT = 3; talk.Hint("A", "바깥 발", "D", "묶은 발", k, k == "Space" ? "구호 외치기" : k == "W" ? "빨리 뛰기" : "균형 잡기"); }
    static readonly string[] Su = { "", "열", "스무", "서른", "마흔", "쉰", "예순", "일흔" };

    // ── 발 디디기 ── tied는 묶은 발. 한 번 디딜 때마다 짝이 기다리던 때랑 견줌
    void StepIn(Duo d, bool tied, bool fast, bool slow)
    {
        if (d.fall > 0 || d.done) return; bool mine = d == Us; bool want = d.n % 2 == 1; float w = Want(d), e = (d.since - w) / w, ease = d.ease > 0 ? 1.6f : 1; if (tied != want) { d.wob += .42f / ease; d.tipV += (tied ? 1 : -1) * 1.3f; d.chain = 0; if (mine) { Sfx.Play(ear, Kkeun, .5f); cam.Shake(.12f); Rumble(.5f, .08f); Teul("발틀림", want ? "묶은" : "바깥"); } return; }
        if (d.q < .42f) { d.wob += .30f / ease; d.chain = 0; if (mine) { Sfx.Play(ear, Kkeun, .4f, 1.2f); Rumble(.3f, .05f); } return; }
        bool cold = d.since > 1.05f || d.n == 0; float good = .15f * ease, ok = .34f * ease; if (cold) { d.T = .52f; d.wob = Mathf.Max(0, d.wob - .3f); d.chain = 0; }
        else if (Mathf.Abs(e) < good) { d.good++; d.chain++; d.wob = Mathf.Max(0, d.wob - .16f); d.T = slow ? Mathf.Min(.50f, d.T * 1.05f) : Mathf.Max(fast ? .265f : .30f, d.T * (fast ? .935f : .978f)); if (fast) { d.tipV += Bell() * .75f; d.wob += .05f; } }
        else if (Mathf.Abs(e) < ok) { d.chain = 0; d.wob += .07f / ease; d.T = Mathf.Clamp(Mathf.Lerp(d.T, d.since / (Bend(d) ? 1.32f : 1), .55f), .28f, .60f); d.tipV += Bell() * .5f; }
        else { d.chain = 0; d.wob += (e < 0 ? .36f : .14f) / ease; d.T = Mathf.Clamp(Mathf.Lerp(d.T, d.since, .6f), .30f, .60f); d.tipV += (Random.value < .5f ? -1 : 1) * (.5f + .9f * Mathf.Min(1, Mathf.Abs(e))); if (mine) { Sfx.Play(ear, Kkeun, .35f, .9f); if (d.wob > .5f) Teul(e < 0 ? "빠름" : "느림"); } }
        d.tipV += (tied ? -.16f : .16f) * (1 + d.wob * 2) + (Bend(d) ? .35f : 0); d.n++; d.q = 0; d.since = 0; d.ease--; Sfx.Play(ear, Cham(tied), (mine ? .55f : .22f * Near(d.a)), R(.94f, 1.06f)); if (mine) { Rumble(.12f, .03f); if (d.chain > 0 && d.chain % 10 == 0) { gwan.Up(0, .5f + .05f * d.chain, 1.2f); if (d.chain > jal && (d.chain == 10 || d.chain % 20 == 0) && Malhae(kid[2], "잘맞음", false, Su[Mathf.Min(7, d.chain / 10)])) jal = d.chain; } if (d.ease > 0 || d.T > .42f) Voice.Say(kid[2].mouth, tied ? "둘" : "하나", kid[2].high, .26f); }
    }
    void Move(Duo d, float dt)
    {
        d.since += dt; if (d.fall > 0) { d.v = Mathf.MoveTowards(d.v, 0, 5 * dt); d.s += d.v * dt; float f = d.fall; d.fall -= dt; if (d.fall <= .35f && f > .35f) { foreach (var k in new[] { d.a, d.b }) { k.a.Off(); k.a.Face(0); } } if (d.fall <= 0) { d.tip = d.tipV = d.wob = 0; d.T = .52f; d.since = 0; d.next = R(.1f, .4f); if (d.n % 2 == 1) d.n++; d.q = 1; } return; }
        float D = Mathf.Clamp(Want(d) * .96f, .26f, .7f), len = Mathf.Lerp(.66f, .52f, Mathf.InverseLerp(.28f, .54f, d.T)) * (Bend(d) ? .52f : 1) * (1 - .3f * Mathf.Clamp01(d.wob)); d.q = Mathf.Min(1, d.q + dt / D); float to = d.q < 1 ? len / D : 0; d.v = Mathf.Lerp(d.v, to, 1 - Mathf.Exp(-(to > d.v ? 12 : 7) * dt)); d.s += d.v * dt; if (d.since > Want(d) * 1.9f) d.wob = Mathf.Max(0, d.wob - dt * .8f);
        int n = Mathf.Max(1, Mathf.CeilToInt(dt / .008f)); float h = dt / n; for (int i = 0; i < n; i++) { float go = Mathf.Clamp01(d.v / 1.0f), push = (Mathf.PerlinNoise(d.noise, clock * 1.4f) - .5f) * (1.0f + 5.5f * d.wob) * go; d.tipV += (d.tip * (1.2f + 4.2f * go) - d.tipV * 2.0f + push - (go < .2f ? d.tip * 14 : 0)) * h; d.tip += d.tipV * h; }
        if (live && !d.done && (Mathf.Abs(d.tip) > 1 || d.wob > 1.15f)) Fall_(d); if (d.s >= Len && !d.done && live) { d.done = true; d.rank = ++ranks; d.time = clock; if (d != Us) Malhae(d.a, "들어옴", d.a == Deok); }
    }
    void Fall_(Duo d)
    {
        d.fall = 1.55f; d.falls++; d.chain = 0; d.v *= .8f; bool mine = d == Us; foreach (var k in new[] { d.a, d.b }) { k.a.reachW = k.a.reachW2 = 0; k.a.Go(Knee_, 4.2f, .55f); k.a.Face(3); k.a.Kick(3, 90); puffs.Dust(k.m.p + new Vector2(.2f, 0), .8f, 8); } Snd("kung", .7f * Near(d.a), 1.1f); Snd("sabak", .5f * Near(d.a), .8f); if (mine) { cam.Shake(.35f); Thud(.07f); Rumble(.9f, .14f); sayIn = 2.5f; Malhae(Random.value < .7f ? kid[2] : My, "넘어짐", true); } else if (Near(d.a) > .5f && sayIn < 0) { sayIn = 3; Malhae(Random.value < .5f ? d.a : d.b, "넘어짐"); }
    }
    readonly Dictionary<Kid, Transform[]> bbyeo = new Dictionary<Kid, Transform[]>();
    // 짝 등에서 손 얹을 자리. 숙인 등을 따라감. 왼쪽 애는 어깨 뒤, 오른쪽 애는 허리께라 두 팔이 안 엇갈림
    Vector3 Deung(Kid o, bool eokkae)
    {
        if (!bbyeo.TryGetValue(o, out var b)) { b = new Transform[3]; foreach (var q in o.a.GetComponentsInChildren<Transform>()) if (q.name == "ArmUL") b[0] = q; else if (q.name == "ArmUR") b[1] = q; else if (q.name == "Hips") b[2] = q; bbyeo[o] = b; }
        var c = (b[0].position + b[1].position) / 2; var x = (b[0].position - b[1].position).normalized; var u = Vector3.ProjectOnPlane(c - b[2].position, x).normalized; var bak = -Vector3.Cross(x, u);
        return c + (eokkae ? x * -.022f - u * .015f + bak * .118f : x * .082f - u * .13f + bak * .118f) * o.scale;
    }
    // 두 몸을 나란히 세우고 발을 맞춤. 묶은 발은 둘이 같이 나감
    void Place(Duo d, float dt)
    {
        var p = Path(d, d.s, out var w); var right = new Vector2(w.y, -w.x); float ph = Mathf.PI * (d.n - 1 + Mathf.SmoothStep(0, 1, d.q)) + 6.2832f * 50; if (d.n == 0) ph = 0; var side = right * d.tip; float yaw = Mathf.Atan2(w.y, w.x); bool walk = d.fall <= .3f; for (int i = 0; i < 2; i++)
        {
            var k = i == 0 ? d.a : d.b; k.m.p = p + right * (i == 0 ? -Wide : Wide) + side * .05f; k.m.yaw = yaw; k.m.v = w * d.v; k.m.lean = side * .17f; k.m.down = false; Pose(k, dt); k.f.beat = d.n > 0 ? ph + (i == 0 ? 0 : Mathf.PI) : -1; k.f.speed = d.n > 0 && walk ? Mathf.Max(.9f, d.v) * Mathf.Clamp01(1.6f - (d.since - Want(d)) * 1.5f) : 0; k.f.dash = Mathf.Clamp01((d.v - 1.25f) / .45f); k.f.lean = 4 + 5 * d.v; k.f.look = null;
            if (d.fall <= 0) { bool reel = Mathf.Abs(d.tip) > .55f || d.wob > .8f; if (reel) { if (k.a.Now != Reel) { k.a.Go(Reel, 4, .5f); k.a.Face(3); } } else if (k.a.Now == Reel || k.a.want > 0 && live) { k.a.Off(); k.a.Face(live ? 6 : 0); } if (k.a.Now == SetGo) k.a.Go(i == 0 ? JunA : JunB, 3.4f); if (!live && phase != "들어옴") k.a.See(W(new Vector3(k.m.p.x + w.x * 5, .80f, k.m.p.y + w.y * 5))); var o = i == 0 ? d.b : d.a; var at = Deung(o, i == 0); float rw = reel ? .5f : 1; if (i == 0) { k.a.reach = at; k.a.reachW = Mathf.MoveTowards(k.a.reachW, rw, dt * 5); } else { k.a.reach2 = at; k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, rw, dt * 5); } }
        }
        Vector3 A = L(d.fa.position), B = L(d.fb.position); A.y += .045f; B.y += .045f; var c = (A + B) / 2; var al = B - A; float half = al.magnitude / 2; al /= Mathf.Max(1e-4f, half * 2); var pr = Vector3.Cross(Vector3.up, al).normalized; for (int i = 0; i < 17; i++) { float a = i / 16f * 6.2832f; d.pts[i] = c + al * (half + .044f) * Mathf.Cos(a) + pr * .050f * Mathf.Sin(a) + Vector3.up * .008f * Mathf.Sin(a * 2); } d.band.Draw(d.pts, _ => .011f);
    }
    void Rest_(float dt) { shoutIn -= dt; sayIn -= dt; teulT -= dt; foreach (int i in new[] { 6, 9 }) { var k = kid[i]; k.m.v = Vector2.zero; Aim(k.m, (i == 6 ? Us : duo[1]).a.m.p - k.m.p, dt, 4); if (Random.value < dt * .4f) StartCoroutine(Hop(k.a, 2)); Pose(k, dt); } if (!gok && Us.s > Xc - Xs - 1.6f) { gok = true; sayIn = 4; Malhae(kid[2], "고깔", true); } if (sayIn < -.8f && Random.value < dt * .35f) Jap(); }
    // 내가 발을 틀리면 옆 조 잡담보다 먼저 나옴. 그래도 5초에 한 번만
    void Teul(string when, string bal = null) { if (teulT > 0 || sayIn > 2.2f || !Malhae(kid[2], when, true, bal)) return; teulT = 5.5f; sayIn = 2.5f; }
    // 옆에서 뛰는 조는 저희끼리 한마디씩 티격태격하고, 구경하는 애는 한 번만
    void Jap()
    {
        sayIn = .5f; var l = duo.Where(d => d != Us && !d.done && d.fall <= 0 && Mathf.Abs(d.s - Us.s) < 3.5f && !tg.Contains(d.lane)).ToList(); if (l.Count > 0) { var d = l[Random.Range(0, l.Count)]; bool min = d.lane == 2; string q = tgN++ % 2 == 0 ? "" : "2"; if (Malhae(min ? d.b : d.a, "티격" + q)) { tg.Add(d.lane); sayIn = 3.4f; var s = talk.Last; StartCoroutine(After(1.7f, () => { if (live && d.fall <= 0 && (talk.Last == s || talk.Last == "")) Malhae(min ? d.a : d.b, "대꾸" + q, true); })); } return; }
        if (!yak && tg.Contains(1) && !duo[1].done && Mathf.Abs(duo[1].s - Us.s) < 3.5f && Malhae(Deok, "약올림")) { yak = true; sayIn = 3; } else if (Us.T < .34f && Malhae(kid[2], "빠를때")) sayIn = 6; else { int g = Random.value < .5f ? 6 : 9; if (!tg.Contains(g) && Malhae(kid[g], "응원")) { tg.Add(g); sayIn = 2; } }
    }
    void Mine(float dt)
    {
        var d = Us; { var p = Path(d, d.s, out var w); float to = -Mathf.Atan2(w.y, w.x); lookY += Mathf.DeltaAngle(lookY * Mathf.Rad2Deg, to * Mathf.Rad2Deg) * Mathf.Deg2Rad * (1 - Mathf.Exp(-5 * dt)); lookP = Mathf.Clamp(lookP + stroke.y * .6f, -.18f, .22f); } My.want = Vector2.zero; if (d.fall > 0) return; d.tipV += stroke.x * 5.2f; bool a = Down(Key.A) || Down(Key.LeftArrow), b = Down(Key.D) || Down(Key.RightArrow); if (a) StepIn(d, false, On(Key.W), On(Key.S)); if (b) StepIn(d, true, On(Key.W), On(Key.S)); if (Down(Key.Space) && shoutIn <= 0) { shoutIn = 3.2f; d.ease = 5; d.wob = Mathf.Max(0, d.wob - .40f); d.tipV *= .4f; Tell(My, "하나! 둘!", "하나, 둘! 하나, 둘!"); My.a.Face(2); StartCoroutine(After(.7f, () => { if (live) My.a.Face(6); })); }
    }
    // 다른 조. 솜씨가 좋을수록 박자가 고르고 쏠린 걸 빨리 잡음
    void Other(Duo d, float dt) { if (d.done || d.fall > 0) return; float k = d.a.skill; d.tipV -= (d.tip * Mathf.Lerp(4.5f, 11, k) + d.tipV * Mathf.Lerp(.4f, 2.4f, k)) * dt; d.next -= dt; if (d.next > 0) return; float w = Want(d); StepIn(d, d.n % 2 == 1 != (Random.value < .012f * (1 - k)), k > .45f && d.T > Mathf.Lerp(.44f, .29f, k) && Random.value < .5f * k, d.T < Mathf.Lerp(.44f, .285f, k)); d.next = Want(d) * (1 + Bell() * Mathf.Lerp(.22f, .085f, k)); }

    float plan = -1; bool ka, kd; int planN = -1; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kA = kS = kD = kSpace = false; if (phase != "달리기" || duo.Count == 0) { planN = -1; return; } var d = Us; if (d.fall > 0) { planN = -1; return; } float dt = Mathf.Max(.004f, Time.deltaTime); mv.x = Mathf.Clamp(-(d.tip * Mathf.Lerp(3, 9, skill) + d.tipV * Mathf.Lerp(.4f, 2.0f, skill)) * dt / 5.2f / .0004f, -40, 40); if (d.wob > .55f && shoutIn <= 0) kSpace = Time.frameCount % 4 < 2; kW = skill > .75f && d.T > .32f && d.wob < .3f && !Bend(d); kS = d.T < Mathf.Lerp(.46f, .29f, skill);
        if (planN != d.n) { planN = d.n; plan = Want(d) * (1 + Bell() * Mathf.Lerp(.24f, .07f, skill)); if (d.n == 0) plan = d.since + .2f; } if (d.since >= plan && d.since < plan + .07f) { if (d.n % 2 == 1) kD = true; else kA = true; } else if (d.since > plan + .12f) plan = d.since + .06f;
    }
}
