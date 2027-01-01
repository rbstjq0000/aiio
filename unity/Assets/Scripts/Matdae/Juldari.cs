using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 줄다리기. 줄을 쥐고 줄 뻗은 쪽으로 끌면 몸이 뒤로 눕고, 눕는 동안에만 당겨짐. 다 누웠으면 일어서야 또 당김
// 저쪽이 누워 있으면 안 오고 일어서는 틈에 당기면 쭉 옴. 저쪽이 확 당길 때 Space로 놓으면 우르르 엉덩방아. 셈은 JulRule.cs
public class Juldari : Undong
{
    public static float hard = .3f; const float Limit = 40;
    protected override string[] Hello => new[] { "야, 청군 다 나오라 그래. 줄 잡게.", "너 맨 앞에 서라. 내가 바로 끌고 올 거니까." }; protected override string[] Again => new[] { "야, 줄 치우기 전에 한 판 더 해.", "너 팔 안 아프지? 그럼 또 해." };
    static readonly Acting.Pose Yeong = new Acting.Pose().Hip(0, -.075f, .05f, 18).Back(11, 0, 0, 9, 0, 0).Head(-18).Hand(.05f, .60f, .34f, -.05f, .60f, .20f).Elbow(.9f, 1.1f, .3f, .3f).Foot(.04f, 0, .11f, -.05f, 0, -.17f).Tip(0, 18, 14, -10),
        Cha_ = new Acting.Pose().Hip(0, -.135f, -.20f, -27).Back(-4, 0, 0, -3, 0, 0).Head(6).Hand(.05f, .56f, .24f, -.05f, .56f, .08f).Elbow(.8f, 1.1f, .4f, .4f).Foot(.05f, .005f, .22f, -.05f, 0, .04f).Tip(-20, -8, 16, -12),
        Beot = new Acting.Pose().Hip(0, -.235f, -.25f, -30).Back(-2, 0, 0, 0, 0, 0).Head(10).Hand(.05f, .47f, .20f, -.05f, .47f, .06f).Elbow(1, 1.2f, .5f, .5f).Foot(.07f, .005f, .28f, -.07f, .005f, .16f).Tip(-24, -18, 20, -16),
        Gulp = new Acting.Pose().Hip(0, -.12f, .02f, 24).Back(16, 0, 0, 12, 0, 0).Head(-4).Hand(.06f, .50f, .28f, -.06f, .50f, .16f).Elbow(1, 1.1f, .3f, .3f).Foot(.05f, 0, .06f, -.05f, 0, -.08f).Tip(0, 6, 14, -12);
    // 장갑 낀 손에 줄이 쓸리는 소리, 줄이 팽팽해지는 소리
    static AudioClip Zip => Sfx.New("줄 쓸림", .30f, (t, r) => ((float)r.NextDouble() - .5f) * .9f * Mathf.Exp(-t * 9) * (.55f + .45f * Mathf.Sin(t * 420 * (1 - t)))); static AudioClip Taut => Sfx.New("줄 팽팽", .5f, (t, r) => (Mathf.Sin(6.2832f * (58 * t + 26 * t * t)) * .55f + Mathf.Sin(6.2832f * (131 * t + 40 * t * t)) * .22f) * Mathf.Exp(-t * 6) + ((float)r.NextDouble() - .5f) * .25f * Mathf.Exp(-t * 26)); static AudioClip Foot_ => Sfx.New("발 버팀", .28f, (t, r) => ((float)r.NextDouble() - .5f) * .8f * Mathf.Exp(-t * 11) * Mathf.Clamp01(t * 60));
    static readonly int[] A = { 0, 2, 3, 7, 6 }, B = { 1, 5, 8, 4, 9 };
    // 말은 안 한 지 오래된 애부터 돌아가며 함
    readonly int[] mal_ = new int[10]; int malN; Kid Amu(int[] t, int n = 5) { int b = t[0]; float low = 1e9f; for (int i = 0; i < n; i++) { float q = mal_[t[i]] + Random.value * .9f; if (q < low) { low = q; b = t[i]; } } mal_[b] = ++malN; return kid[b]; }

    JulRule rule = new JulRule(); readonly JulRule.Mom[] mom = new JulRule.Mom[10]; JulRule.Mom na => mom[0]; readonly JulRule.Mom him_ = new JulRule.Mom(); JulMeori jeo, uri; readonly Queue<(float t, float a, float b, bool ka, bool kb)> gil = new Queue<(float, float, float, bool, bool)>();
    float X, Vx, ga_, since, twang, clock, ssol, ssi, cheo, dangA, dangB, creak, mal_t, ssl; bool live, jwim; int won_ = -1, hits, dang, slips; bool sumMal; Cord[] rope; readonly Vector3[] rp = new Vector3[260]; Transform flag; float flagA, flagV;

    protected override IEnumerator Rounds()
    {
        score[0] = score[1] = 0; Count(); hits = dang = slips = 0; Eye(false); while (score[0] < Goal && score[1] < Goal) yield return Bout(score[0] + score[1] + 1); bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f);
        foreach (var c in rope) c?.Hide(); yield return Team(win, win ? "청군 승!" : "백군 승!", null);
    }

    IEnumerator Bout(int n)
    {
        phase = "모임"; talk.Hint(); Fresh_(); Rig(); X = Vx = 0; Garda(); gwan.led = true; gwan.beat = 0; gwan.clap[0] = gwan.clap[1] = 0; SamAt(new Vector2(.9f, 3.4f), Vector2.down); if (n > 1) SamAt(new Vector2(.8f, 3.4f), Vector2.down);
        hud.Tag(Goal > 1 ? $"{n}번째 판" : "줄다리기"); for (int i = 0; i < 5; i++) { Put_(kid[A[i]], i, 1); Put_(kid[B[i]], i, -1); } foreach (var k in kid) k.a.Go(Acting.Stand); Draw(0); cam.To(new Vector3(.3f, 1.75f, -6.6f), new Vector3(0, .55f, .2f), 50, 0, .4f); cam.Cut();
        phase = "준비"; Sam("줄 잡아!"); bool mal = false; for (float t = 0; t < 1.5f; t += Time.deltaTime) { if (!mal && t > .95f) { mal = true; Malhae(Amu(Random.value < .5f ? A : B), "준비", true); } if (t > .4f) foreach (var k in kid) if (k.a.Now == Acting.Stand) k.a.Go(Yeong, 2.4f); Step_(Time.deltaTime, true, t > .5f ? Mathf.Clamp01((t - .5f) * 3) : 0); yield return null; }
        Annae(); for (float t = 0; t < .9f; t += Time.deltaTime) { Step_(Time.deltaTime, true, 1); Cam_(.5f); yield return null; } Play(Whistle, .55f); Voice.Say(mouth1, "시작!", .60f, .30f); hud.Big("시작!", .6f, Gold); live = true; phase = "당김"; gwan.Up(0, .7f, 1.4f); gwan.Up(1, .7f, 1.4f);
        while (won_ < 0) { float dt = Time.deltaTime; clock += dt; Mine(dt); Beat(dt); Step_(dt, false, 1); Cam_(.32f); if (X < -JulRule.Keut) won_ = 0; else if (X > JulRule.Keut) won_ = 1; else if (clock > Limit) won_ = X < 0 ? 0 : 1; yield return null; }
        live = false; score[won_]++; Count(); last = $"{n}판 {(won_ == 0 ? "이김" : "짐")} {score[0]}:{score[1]} {clock:0}초 깃발 {X:0.00} 당김 {dang} 먹힘 {hits} 놓음 {slips} 숨 {na.him:0.00}"; phase = "쉼"; talk.Hint(); gwan.led = false; gwan.clap[0] = gwan.clap[1] = 0; Play(Whistle, .5f); gwan.Up(won_, 1, 2.4f); yield return Fall(won_);
    }
    // 진 편은 앞으로 우르르 끌려가고, 이긴 편은 힘이 남아서 엉덩방아
    IEnumerator Fall(int w)
    {
        Snd("kung", .7f, .8f); cam.Shake(.45f); Rumble(.8f, .15f); var win = w == 0 ? A : B; var lose = w == 0 ? B : A; float s = w == 0 ? -1 : 1; var fell = new bool[10]; float v = 1.5f; for (int i = 0; i < 5; i++) { kid[win[i]].a.Face(2); kid[lose[i]].a.Face(3); }
        for (float t = 0; t < 2.0f; t += Time.deltaTime) { float dt = Time.deltaTime; v = Mathf.MoveTowards(v, 0, 2.2f * dt); X += s * v * dt; for (int i = 0; i < 5; i++) { if (!fell[i] && t > .10f + .09f * i) { fell[i] = true; var k = kid[win[i]]; k.a.Go(Flop, 3.6f, .6f); Snd("kung", .28f, R(.9f, 1.2f)); puffs.Dust(k.m.p, .7f, 7); } if (!fell[5 + i] && t > .16f + .08f * i) { fell[5 + i] = true; var k = kid[lose[i]]; k.a.Go(i % 2 == 0 ? Knee_ : Trip_, 3.4f, .6f); puffs.Dust(k.m.p, .8f, 8); Snd("sabak", .35f, R(.8f, 1.1f)); } Put_(kid[win[i]], i, -(int)s, false); Put_(kid[lose[i]], i, (int)s, false); } foreach (var k in kid) { k.a.reachW = Mathf.MoveTowards(k.a.reachW, 0, dt * 4); k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, 0, dt * 4); Pose(k, dt); } twang = 0; Draw(Mathf.Clamp01(1 - t * 2)); Glide(new Vector3(X - .2f, 1.7f, -4.4f), new Vector3(X, .45f, .1f), 50, .5f); if (t > .9f && t - dt <= .9f) { bool jin = score[0] >= Goal || score[1] >= Goal || Random.value < .6f; Malhae(Amu(jin ? lose : win), jin ? "끌려옴" : "끌고옴", true); } yield return null; }
    }
    static readonly Acting.Pose Knee_ = new Acting.Pose().Hip(0, -.27f, .02f, 44).Back(14, 0, 0, 8, 0, 0).Head(-24).Hand(.16f, .06f, .44f, -.16f, .08f, .40f).Elbow(.6f, .6f, .5f, .5f).Foot(.03f, .035f, -.28f, -.03f, .035f, -.22f).Tip(80, 80), Trip_ = new Acting.Pose().Hip(0, -.13f, .06f, 34).Back(18, 0, 0, 12, 0, 0).Head(-18).Hand(.20f, .52f, .42f, -.20f, .48f, .40f).Elbow(.8f, .8f, .6f, .6f).Foot(.04f, 0, .24f, -.04f, .02f, -.20f).Tip(0, 40, 8, -8);

    void Rig()
    {
        if (rope == null || !rope[0].go) { rope = new Cord[3]; for (int i = 0; i < 3; i++) { rope[i] = new Cord(stage, ropeMat, rp.Length, 6); rope[i].go.GetComponent<MeshFilter>().sharedMesh.bounds = new Bounds(Vector3.zero, new Vector3(24, 6, 6)); set_.Add(rope[i].go); } }
        if (!flag) { flag = Put("깃발", Flag_(), goalMat, Vector3.zero); set_.Add(flag.gameObject); }
    }
    static Mesh flag_; static Mesh Flag_() { if (flag_) return flag_; var v = new Vector3[32]; var u = new Vector2[32]; var t = new System.Collections.Generic.List<int>(); for (int i = 0; i < 8; i++) for (int j = 0; j < 4; j++) { v[i * 4 + j] = new Vector3((j / 3f - .5f) * (.10f + .06f * i / 7f), -.24f * i / 7f, .012f * Mathf.Sin(j * 2.1f + i * .8f) * i / 7f); u[i * 4 + j] = new Vector2(j / 3f, i / 7f); if (i < 7 && j < 3) { int a = i * 4 + j; t.AddRange(new[] { a, a + 1, a + 4, a + 1, a + 5, a + 4 }); } } int n = t.Count; var w = v.Concat(v).ToArray(); for (int i = 0; i < n; i += 3) { t.Add(t[i] + 32); t.Add(t[i + 2] + 32); t.Add(t[i + 1] + 32); } flag_ = new Mesh { vertices = w, uv = u.Concat(u).ToArray(), triangles = t.ToArray() }; flag_.RecalculateNormals(); return flag_; }
    // i번째로 줄 선 애. side 1이 청군(깃발 왼쪽)
    // 줄은 어깨 앞 팔이 닿는 데서 잡음. 몸을 뒤로 눕히면 잡는 자리도 같이 옴
    readonly Dictionary<Kid, (Transform a, Transform b)> eokkae = new Dictionary<Kid, (Transform, Transform)>();
    void Put_(Kid k, int i, int side, bool face = true) { var p = new Vector2(X - side * (1.18f + .80f * i), (i % 2 == 0 ? 1 : -1) * .140f); k.m.p = p; k.m.v = Vector2.zero; k.m.yaw = side > 0 ? 0 : Mathf.PI; if (!face) k.m.lean = Vector2.zero; }
    float RopeY(float x) { float d = Mathf.Abs(x - X), a = x < X ? leanA : leanB, h = .555f - .125f * Mathf.Clamp01(a * 1.25f); float mid = Mathf.Lerp(.55f - .17f * cheo, h, Mathf.Clamp01(d / 1.0f)), end = d - 4.75f; if (end > 0) return Mathf.Max(.018f, h - end * end * 1.6f - end * .25f); return mid; }
    float RopeZ(float x) { float d = Mathf.Clamp(x - X, -1.2f, 1.2f); return ssol * .55f * Mathf.Cos(d / 1.2f * Mathf.PI / 2) * (1 - .5f * Mathf.Abs(d)); }
    void Garda() { rule = new JulRule(); foreach (int i in A) { mom[i] = new JulRule.Mom { L = .35f, want = .35f }; rule.pyeon[0].Add(mom[i]); } foreach (int i in B) { mom[i] = new JulRule.Mom { L = .35f, want = .35f }; rule.pyeon[1].Add(mom[i]); } jeo = new JulMeori(hard, Random.Range(0, 99999)); uri = new JulMeori(.35f, Random.Range(0, 99999)); gil.Clear(); ga_ = .35f; since = twang = clock = ssol = dangA = dangB = creak = 0; cheo = 1; ssi = R(0, 6); mal_t = 4; jwim = sumMal = live = false; won_ = -1; }
    float leanA, leanB; void Draw(float held)
    {
        float r = .0115f; for (int s = 0; s < 3; s++) { for (int i = 0; i < rp.Length; i++) { float u = i / (float)(rp.Length - 1), x = X + (u - .5f) * 12.4f, d = Mathf.Abs(x - X), y = Mathf.Lerp(.018f + .004f * s, RopeY(x), held), w = d < 1.2f ? Mathf.Cos(d / 1.2f * Mathf.PI / 2) : 0, a = x * 24 + s * 2.0944f; float z = Mathf.Max(0, d - 5.1f) * .35f * Mathf.Sin(d * 1.7f) + RopeZ(x) * held; rp[i] = new Vector3(x, y + Mathf.Sin(a) * r + w * twang * .030f * Mathf.Sin(Time.time * 62), z + Mathf.Cos(a) * r); } rope[s].Draw(rp, _ => .0125f); }
        float dt = Time.deltaTime; flagV += (-flagA * 60 - flagV * 5 - Vx * 26 * dt * 60 * .12f) * dt; flagA += flagV * dt; flag.localPosition = new Vector3(X, Mathf.Lerp(.02f, RopeY(X), held) - .010f, RopeZ(X) * held - .016f); flag.localRotation = Quaternion.Euler(12 * Mathf.Sin(Time.time * 2.3f) * .4f, 0, Mathf.Clamp(flagA * 60, -50, 50)); flag.localScale = new Vector3(1, held < .5f ? .2f : 1, 1);
    }

    // ── 내 손 ── 왼쪽 단추로 줄을 쥐고, 줄이 뻗은 쪽을 따라 내 쪽으로 끌면 그만큼 눕는다. 떼고 앞으로 밀면 일어서며 앞을 다시 쥠
    bool Jwim => Pad.Ms != null && Pad.Ms.leftButton.isPressed || Pad.Gm != null && Pad.Gm.buttonSouth.isPressed;
    Vector2 Gil() { var c = Camera.main; if (!c) return Vector2.left; float x = My.m.p.x + .35f; Vector3 a = c.WorldToScreenPoint(W(new Vector3(x, RopeY(x), RopeZ(x)))), b = c.WorldToScreenPoint(W(new Vector3(x + .5f, RopeY(x + .5f), RopeZ(x + .5f)))); return ((Vector2)(a - b)).normalized; }
    void Mine(float dt)
    {
        stroke = Pad.Stroke(); since += dt; na.nohda = false; bool jw = Jwim; if (jw != jwim) { jwim = jw; if (jw) Play(Zip, .20f, 1.3f); } var g = Gil(); float a = Vector2.Dot(stroke, g), b = Mathf.Abs(stroke.x * g.y - stroke.y * g.x); na.kkwak = jw && On(Key.S); na.han = !jw;
        if (na.neom > 0 || na.noh > 0) { ga_ = 0; return; }
        if (stroke.sqrMagnitude > 1e-8f) since = 0;
        // 줄에서 빗나가게 끌면 손만 미끄러짐. 팽팽할수록 손이 덜 감
        if (jw) { float o = a > 0 && b > a * .7f ? .25f : 1; if (a > 0) ga_ += a * 3.3f * o / (1 + .45f * rule.paeng); else ga_ += a * 1.1f; if (o < 1 && a > .002f && Time.time > ssl) { ssl = Time.time + .25f; Play(Zip, .25f, .9f); } } else ga_ += Mathf.Min(0, a) * 3.6f - dt * .22f;
        ga_ = Mathf.Clamp01(ga_); if (Down(Key.Space)) foreach (int i in A) { var m = mom[i]; m.nohda = true; }
    }

    // ── 애들 ── 맨 앞에 선 애가 하는 대로 뒤에 넷이 조금씩 늦게 따라 함. 내가 가만히 있으면 우리 편끼리 알아서 당김
    void Beat(float dt)
    {
        float la = rule.Nuun(0), lb = rule.Nuun(1), da = rule.Dang(0), db = rule.Dang(1); bool nd = mom[1].neom > 0; jeo.Haru(mom[1], la, da, na.neom > 0, dt); uri.Haru(him_, lb, db, nd, dt); if (since < 2.5f) na.want = ga_; else ga_ = na.want = Mathf.MoveTowards(ga_, 0, dt * .3f);
        gil.Enqueue((clock, since < 2.5f ? na.want : him_.want, mom[1].want, na.kkwak && since < 2.5f, mom[1].kkwak)); while (gil.Count > 1 && gil.Peek().t < clock - .30f) gil.Dequeue(); var q = gil.ToArray();
        for (int i = 1; i < 5; i++) { float at = clock - .035f * i - .02f; var w = q[0]; foreach (var e in q) if (e.t <= at) w = e; var m = mom[A[i]]; m.want = w.a; m.kkwak = w.ka; var n = mom[B[i]]; n.want = w.b; n.kkwak = w.kb; if (mom[1].nohda) n.nohda = true; }
        // 줄이 천천히 옆으로 쏠림. 끄는 길이 같이 기욺
        ssol = Mathf.Lerp(ssol, .30f * Mathf.Sin(clock * .83f + ssi) * Mathf.Clamp01(clock * .3f), 1 - Mathf.Exp(-3 * dt)); rule.Step(dt); X = rule.X; Vx = rule.Vx; foreach (var e in rule.il) Il(e.kind, e.pyeon);
        float pa = rule.Dang(0), pb = rule.Dang(1); gwan.beat += dt * .9f; gwan.clap[0] = Mathf.Lerp(gwan.clap[0], .4f + .6f * Mathf.Clamp01(la), dt * 3); gwan.clap[1] = Mathf.Lerp(gwan.clap[1], .4f + .6f * Mathf.Clamp01(lb), dt * 3);
        if (pa > 1.1f && dangA <= 0) { dangA = .7f; Cha(0, lb); } else if (pa < .3f) dangA -= dt; if (pb > 1.1f && dangB <= 0) { dangB = .7f; Cha(1, la); } else if (pb < .3f) dangB -= dt;
        creak -= dt; if (rule.paeng > .75f && creak < 0) { creak = R(.5f, 1.1f); Play(Taut, .22f * rule.paeng, R(.75f, 1)); twang = Mathf.Max(twang, .25f); } if (na.him < .22f && !sumMal) sumMal = Malhae(My, "힘빠짐");
        mal_t -= dt; if (mal_t < 0 && clock > 3) { mal_t = R(5, 8); bool cheong = Random.value < .5f; Malhae(cheong ? Amu(A, 4) : Amu(B), Mathf.Abs(X) <= .4f ? "팽팽" : X < 0 == cheong ? "끌어옴" : "끌려감"); }
        if (mom[1].neom > 0 && mom[1].neom - dt <= 0 || na.neom > 0 && na.neom - dt <= 0) foreach (var k in kid) k.a.Face(6);
    }
    // 한 편이 확 눕는 순간. 저쪽이 누워 있으면 줄만 팽 하고, 서 있으면 주르륵 딸려 옴
    void Cha(int s, float jeoL)
    {
        bool mek = jeoL < .45f; var t = s == 0 ? A : B; Voice.Say(kid[t[1]].mouth, "영차!", High[t[1]], .4f); if (Random.value < .4f && !talk.Telling(false)) talk.Tell(kid[t[1 + Random.Range(0, 3)]].a.Head, "영차!", false, true); Play(Taut, mek ? .35f : .6f, mek ? 1.1f : .85f); Play(Foot_, .45f, R(.9f, 1.1f)); twang = Mathf.Max(twang, mek ? .5f : 1); foreach (int i in t) { kid[i].a.Kick(3, -70); puffs.Dust(kid[i].m.p + new Vector2(s == 0 ? .14f : -.14f, 0), .35f, 3); } if (mek) { foreach (int i in s == 0 ? B : A) { puffs.Dust(kid[i].m.p, .6f, 5); kid[i].a.Kick(3, 120); } Snd("sabak", .5f, .8f); cam.Shake(s == 0 ? .14f : .30f); Rumble(.5f, .12f); } if (s == 0) { dang++; if (mek) hits++; cam.Punch(mek ? .7f : .2f); if (mek) Thud(.045f); }
    }
    void Il(int kind, int s)
    {
        var t = s == 0 ? A : B; if (kind == 2) return; mal_t = R(4, 6); Play(Zip, .6f, 1.1f);
        if (kind == 0) { if (s == 1) slips++; foreach (int i in t) { kid[i].a.Go(Flop, 3.8f, .55f); kid[i].a.Face(3); puffs.Dust(kid[i].m.p, .8f, 8); } Snd("kung", .8f, .8f); StartCoroutine(After(.09f, () => Snd("kung", .5f, 1.1f))); cam.Shake(.35f); Thud(.09f); Malhae(s == 1 && Random.value < .5f ? Deok : Amu(t), "놓음당함", true); gwan.Up(1 - s, 1, 1.6f); }
        else { foreach (int i in t) puffs.Dust(kid[i].m.p, .4f, 4); Snd("sabak", .5f, .8f); if (s == 0) Malhae(Random.value < .5f ? Deok : Amu(B), "안속음", true); }
    }

    void Step_(float dt, bool calm, float held)
    {
        twang *= Mathf.Exp(-6 * dt); if (!calm && Mathf.Abs(Vx) > .22f && Time.frameCount % 7 == 0) { int i = Random.Range(0, 5); puffs.Dust(kid[(Vx > 0 ? A : B)[i]].m.p, .35f, 2); }
        leanA = Mathf.Lerp(leanA, calm ? .1f : rule.Nuun(0), 1 - Mathf.Exp(-12 * dt)); leanB = Mathf.Lerp(leanB, calm ? .1f : rule.Nuun(1), 1 - Mathf.Exp(-12 * dt)); cheo = Mathf.Lerp(cheo, calm ? .6f : 1 - Mathf.Clamp01(Mathf.Max(leanA, leanB) * 1.3f), 1 - Mathf.Exp(-7 * dt));
        for (int i = 0; i < 5; i++) for (int s = 0; s < 2; s++)
        {
            var k = kid[(s == 0 ? A : B)[i]]; var m = mom[k.id]; int side = s == 0 ? 1 : -1; Put_(k, i, side); bool down = m.neom > 0, noh = m.noh > 0; if (!calm && !down) { float l = m.L; k.a.Go(l < .6f ? Acting.Pose.Mix(Yeong, Cha_, l / .6f) : Acting.Pose.Mix(Cha_, Beot, (l - .6f) / .4f), k.id == 0 ? 8 : 6 + .3f * i, .66f); }
            if (!eokkae.TryGetValue(k, out var eo)) { Transform a = null, b = null; foreach (var q in k.a.GetComponentsInChildren<Transform>()) if (q.name == "ArmUL") a = q; else if (q.name == "ArmUR") b = q; eokkae[k] = eo = (a, b); } float ex = L((eo.a.position + eo.b.position) / 2).x; Vector3 G(float o) { float x = ex + o; return W(new Vector3(x, RopeY(x) - .022f - .020f * (1 - Mathf.Clamp01(calm ? .3f : m.L)), RopeZ(x) - (i % 2 == 0 ? .030f : -.030f))); } float w = held * (down || noh ? 0 : 1), ap = k.id == 0 && !calm && !jwim ? .05f + .05f * Mathf.Clamp01(1 - m.L) : 0; float su = .075f * (1 - Mathf.Clamp01(calm ? .3f : m.L)); k.a.reach = G(side * (.155f + ap + su)); k.a.reach2 = G(side * (.070f + su)); k.a.reachW = Mathf.MoveTowards(k.a.reachW, w * (k.id == 0 && !calm && !jwim ? .8f : 1), dt * 9); k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, w, dt * 9);
            if (!calm) { k.f.Flush(Mathf.Clamp01(1.1f - m.him) * .8f); if (k.a.Mood != 3 && !down) k.a.Face(6); if (!down && m.him < .3f) k.a.Kick(3, R(-14, 14)); } Pose(k, dt);
        }
        Draw(held); if (!calm) hud.Tag(Mathf.Abs(X) < .05f ? "0.0 m" : $"{(X < 0 ? "청군" : "백군")} {Mathf.Abs(X):0.0} m", clock > Limit - 10 ? $"{Mathf.CeilToInt(Limit - clock)}초" : "");
    }
    void Annae() => talk.Hint("누른 채 끌기", "당기기", "떼고 밀기", "일어서기", "S", "버티기", "Space", "놓기");
    // 옆에서 나랑 덕배가 한 화면에 들어오게. 저쪽이 일어서는지 눕는지가 보여야 함
    void Cam_(float sec) { float l = na.L; Glide(new Vector3(X - .95f - .10f * l, 1.02f - .06f * l, -2.75f), new Vector3(X - .05f, .52f, .05f), 50 - 2 * rule.paeng, sec); }
    protected override void Wipe() { rope = null; flag = null; base.Wipe(); }

    JulRule.Mom son_; JulMeori meo_; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kS = kSpace = false; if (phase != "당김") { meo_ = null; return; } if (meo_ == null) { meo_ = new JulMeori(skill, Random.Range(0, 9999)); son_ = new JulRule.Mom(); } son_.L = na.L; son_.him = na.him; son_.neom = na.neom; son_.want = ga_; meo_.Haru(son_, rule.Nuun(1), rule.Dang(1), mom[1].neom > 0, Time.deltaTime);
        float e = son_.want - ga_; kS = son_.kkwak; kSpace = son_.nohda; press = e > -.06f; if (Mathf.Abs(e) > .03f) mv = Gil() * Mathf.Clamp(e * 9, -4, 4) * Time.deltaTime / 3.3f / .0004f;
    }
}
