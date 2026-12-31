using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;

// 줄다리기. 다섯이서 "영차"에 맞춰 당김. 마우스를 아래로 휙 하면 그만큼 뒤로 눕고, 박자에 맞으면 우리 줄 다섯이 한꺼번에 먹힘
// 덕배네는 우리 사이 박자에 당기고, 가끔 "하나 둘" 하고 크게 당김. Space로 버티거나, 당기는 순간 W로 확 늦추면 우르르 엉덩방아
public class Juldari : Undong
{
    public static float hard = .3f; const float End = 2.0f, Limit = 32, Damp = 5;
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

    float X, Vx, ph, P, sync, wind, mine_, since, brace, slack, slackCool, slipA, slipB, wary, twang, clock; int beatN, halfN, heavyIn, heavy; bool restB, live, didBeat; int won_ = -1, hits, perfect, slips, malB; bool sumMal; string call = ""; readonly Hwik pull = new Hwik(); Cord[] rope; readonly Vector3[] rp = new Vector3[260]; Transform flag; float flagA, flagV;
    float Frac => Mathf.Repeat(ph, 1); float Half_ => Mathf.Repeat(ph - .5f, 1);

    protected override IEnumerator Rounds()
    {
        score[0] = score[1] = 0; Count(); hits = perfect = slips = 0; Eye(false); while (score[0] < Goal && score[1] < Goal) yield return Bout(score[0] + score[1] + 1); bool win = score[0] > score[1]; hard = Mathf.Clamp(hard + (win ? .13f : -.13f), .05f, .95f);
        foreach (var c in rope) c?.Hide(); yield return Team(win, win ? "청군 승!" : "백군 승!", null);
    }

    IEnumerator Bout(int n)
    {
        phase = "모임"; talk.Hint(); Fresh_(); Rig(); X = Vx = 0; ph = -2.5f; P = 1.06f; sync = .45f; wind = 1; mine_ = 0; since = 9; brace = slack = slackCool = slipA = slipB = twang = clock = 0; wary = 0; beatN = halfN = 0; heavyIn = Random.Range(4, 7); heavy = 0; malB = 0; sumMal = false; restB = false; live = false; won_ = -1; call = ""; pull.Clear(); gwan.led = true; gwan.beat = 0; gwan.clap[0] = gwan.clap[1] = 0; SamAt(new Vector2(.1f, 1.7f), Vector2.down); if (n > 1) SamAt(new Vector2(-.1f, 1.7f), Vector2.down);
        hud.Tag(Goal > 1 ? $"{n}번째 판" : "줄다리기"); for (int i = 0; i < 5; i++) { Put_(kid[A[i]], i, 1); Put_(kid[B[i]], i, -1); } foreach (var k in kid) k.a.Go(Acting.Stand); Draw(0); cam.To(new Vector3(.3f, 1.75f, -6.6f), new Vector3(0, .55f, .2f), 50, 0, .4f); cam.Cut();
        phase = "준비"; Sam("줄 잡아!"); bool mal = false; for (float t = 0; t < 1.5f; t += Time.deltaTime) { if (!mal && t > .95f) { mal = true; Malhae(Amu(Random.value < .5f ? A : B), "준비", true); } if (t > .4f) foreach (var k in kid) if (k.a.Now == Acting.Stand) k.a.Go(Yeong, 2.4f); Step_(Time.deltaTime, true, t > .5f ? Mathf.Clamp01((t - .5f) * 3) : 0); yield return null; }
        Annae(); for (float t = 0; t < .9f; t += Time.deltaTime) { Step_(Time.deltaTime, true, 1); Cam_(.5f); yield return null; } Play(Whistle, .55f); Voice.Say(mouth1, "시작!", .60f, .30f); hud.Big("시작!", .6f, Gold); live = true; phase = "당김"; gwan.Up(0, .7f, 1.4f); gwan.Up(1, .7f, 1.4f); ph = -.55f;
        while (won_ < 0) { float dt = Time.deltaTime; clock += dt; Mine(dt); Beat(dt); Step_(dt, false, 1); Cam_(.32f); if (X < -End) won_ = 0; else if (X > End) won_ = 1; else if (clock > Limit) won_ = X < 0 ? 0 : 1; yield return null; }
        live = false; score[won_]++; Count(); last = $"{n}판 {(won_ == 0 ? "이김" : "짐")} {score[0]}:{score[1]} {clock:0}초 깃발 {X:0.00} 맞춤 {hits} 딱 {perfect} 늦춤 {slips} 합 {sync:0.00} 숨 {wind:0.00}"; phase = "쉼"; talk.Hint(); gwan.led = false; gwan.clap[0] = gwan.clap[1] = 0; Play(Whistle, .5f); gwan.Up(won_, 1, 2.4f); yield return Fall(won_);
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
    void Put_(Kid k, int i, int side, bool face = true) { var p = new Vector2(X - side * (1.18f + .80f * i), (i % 2 == 0 ? 1 : -1) * .130f); k.m.p = p; k.m.v = Vector2.zero; k.m.yaw = side > 0 ? 0 : Mathf.PI; if (!face) k.m.lean = Vector2.zero; }
    float RopeY(float x) { float d = Mathf.Abs(x - X), a = x < X ? leanA : leanB, h = .515f - .085f * a; float mid = Mathf.Lerp(.55f, h, Mathf.Clamp01(d / 1.0f)), end = d - 4.75f; if (end > 0) return Mathf.Max(.018f, h - end * end * 1.6f - end * .25f); return mid; }
    float leanA, leanB; void Draw(float held)
    {
        float r = .0115f; for (int s = 0; s < 3; s++) { for (int i = 0; i < rp.Length; i++) { float u = i / (float)(rp.Length - 1), x = X + (u - .5f) * 12.4f, d = Mathf.Abs(x - X), y = Mathf.Lerp(.018f + .004f * s, RopeY(x), held), w = d < 1.2f ? Mathf.Cos(d / 1.2f * Mathf.PI / 2) : 0, a = x * 24 + s * 2.0944f; float z = Mathf.Max(0, d - 5.1f) * .35f * Mathf.Sin(d * 1.7f); rp[i] = new Vector3(x, y + Mathf.Sin(a) * r + w * twang * .030f * Mathf.Sin(Time.time * 62), z + Mathf.Cos(a) * r); } rope[s].Draw(rp, _ => .0125f); }
        float dt = Time.deltaTime; flagV += (-flagA * 60 - flagV * 5 - Vx * 26 * dt * 60 * .12f) * dt; flagA += flagV * dt; flag.localPosition = new Vector3(X, Mathf.Lerp(.02f, RopeY(X), held) - .010f, -.016f); flag.localRotation = Quaternion.Euler(12 * Mathf.Sin(Time.time * 2.3f) * .4f, 0, Mathf.Clamp(flagA * 60, -50, 50)); flag.localScale = new Vector3(1, held < .5f ? .2f : 1, 1);
    }

    // ── 내 손 ── 마우스가 내려간 만큼 몸이 눕는다
    void Mine(float dt)
    {
        stroke = Pad.Stroke(); since += dt; slackCool -= dt; bool sp = On(Key.Space) && wind > .04f && slipA <= 0; brace = Mathf.MoveTowards(brace, sp ? 1 : 0, dt * 8); if (sp) wind = Mathf.Max(0, wind - dt * .26f); else wind = Mathf.Clamp01(wind + dt * (since > .5f ? .16f : .05f)); if (wind < .3f && !sumMal) sumMal = Malhae(My, "힘빠짐");
        if (stroke.y < 0) mine_ = Mathf.Min(1.1f, mine_ - stroke.y * 3.4f); else mine_ = Mathf.Max(-.15f, mine_ - stroke.y * 2.0f); if (since > .26f) mine_ = Mathf.MoveTowards(mine_, 0, dt * 2.6f);
        if (Down(Key.W) && slackCool <= 0 && slipA <= 0) { slackCool = 2.2f; slack = .27f; Vx += .55f; Play(Zip, .5f, 1.1f); }
        if (slack > 0) { slack -= dt; if (slack <= 0 && slipB <= 0) { slipA = .55f; Vx += .8f; sync = Mathf.Max(.1f, sync - .2f); Snd("sabak", .5f, .8f); foreach (int i in A) puffs.Dust(kid[i].m.p, .4f, 4); } }
        if (slipA > 0) { slipA -= dt; pull.Clear(); return; } if (!pull.Step(stroke, Vector2.down, dt) || brace > .5f) return;
        // 휙이 끝난 때라 조금 전으로 침
        float e = Mathf.Repeat(ph - .045f / P + .5f, 1) - .5f, off = Mathf.Abs(e) * P, q = off < .075f ? 1 : off < .19f ? Mathf.Lerp(.95f, .45f, (off - .075f) / .115f) : .14f; since = 0; float pw = (.40f + .60f * pull.power) * q * Mathf.Lerp(.45f, 1, wind); wind = Mathf.Max(0, wind - .035f - .045f * pull.power); Vx -= pw * .66f * (slipB > 0 || restB ? 1.55f : 1); twang = Mathf.Max(twang, pw); My.a.Kick(3, -160 * pw); My.a.Kick(2, -.9f * pw); Play(Zip, .25f + .35f * pw, 1.25f); if (q > .4f) { hits++; didBeat = true; sync = Mathf.Min(1, sync + .10f * q); cam.Punch(.25f + .45f * pw); cam.Shake(.06f + .16f * pw); Rumble(.35f + .4f * pw, .07f); puffs.Dust(My.m.p + new Vector2(.12f, 0), .4f, 4); if (q > .97f) { perfect++; Thud(.035f); } } else sync = Mathf.Max(.05f, sync - .16f);
    }

    // ── 박자 ── 정수에서 우리가, 반에서 덕배네가 당김
    void Beat(float dt)
    {
        P = Mathf.MoveTowards(P, .86f, dt * .0055f); float was = ph; ph += dt / P; gwan.beat = ph; gwan.clap[0] = .55f + .45f * sync; gwan.clap[1] = .5f; slipB -= dt; wary -= dt; var lead = kid[2];
        if (Mathf.Floor(was + .42f) != Mathf.Floor(ph + .42f)) { Voice.Say(lead.mouth, "여엉", High[2], .34f); if (!talk.Telling(false) || call == "영") { } }
        if (Mathf.Floor(was) != Mathf.Floor(ph) && ph > -.5f)
        {
            beatN++; Play(Drum, .55f); Voice.Say(lead.mouth, "차!", High[2] * 1.05f, .42f); Voice.Say(kid[3].mouth, "차!", High[3], .22f); if (heavy == 0 && heavyIn > 2 && beatN - malB > 5 && (beatN > 6 || Mathf.Abs(X) > .5f)) { malB = beatN; bool cheong = Random.value < .5f; Malhae(cheong ? Amu(A, 4) : Amu(B), Mathf.Abs(X) <= .5f ? "팽팽" : X < 0 == cheong ? "끌어옴" : "끌려감"); } if (beatN % 3 == 1 && !talk.Telling(false)) talk.Tell(lead.a.Head, "영차!", false, true); if (!didBeat && beatN > 1 && since > P * .4f) sync = Mathf.Max(.10f, sync - .07f); didBeat = false; if (slipA <= 0) { float f = (.30f + .44f * sync) * (slipB > 0 || restB ? 1.5f : 1); Vx -= f * .92f; Play(Taut, .30f + .3f * sync, 1); foreach (int i in A) if (i != 0) { kid[i].a.Kick(3, -90); if (Random.value < .5f) puffs.Dust(kid[i].m.p + new Vector2(.12f, 0), .3f, 2); } } restB = false;
        }
        if (Mathf.Floor(was - .5f) != Mathf.Floor(ph - .5f) && ph > 0)
        {
            halfN++; if (slipB > 0) return; if (heavy == 0 && --heavyIn <= 0) { heavy = 1; talk.Tell(Deok.a.Head, "하나, 둘,", false, true); Voice.Say(mouth1, "하나 둘", .94f, .5f); foreach (int i in B) { kid[i].a.Kick(1, -.8f); kid[i].a.Face(6); } return; }
            bool big = heavy == 1; float f = (.80f + .60f * hard) * R(.88f, 1.10f) * (big ? 2.15f : 1);
            if (slack > 0 && wary <= 0) { slack = 0; slipB = 1.75f; wary = 9; slips++; heavy = 0; heavyIn = Random.Range(4, 7); Vx = .15f; foreach (int i in B) { kid[i].a.Go(Flop, 3.8f, .55f); kid[i].a.Face(3); puffs.Dust(kid[i].m.p, .8f, 8); } Snd("kung", .8f, .8f); StartCoroutine(After(.09f, () => Snd("kung", .5f, 1.1f))); cam.Shake(.35f); Thud(.09f); malB = beatN; Malhae(Random.value < .5f ? Deok : Amu(B), "놓음당함", true); gwan.Up(0, 1, 1.6f); talk.Hint("마우스", "마구 당기기"); StartCoroutine(After(1.75f, () => { if (live) Annae(); })); return; }
            if (slack > 0) { slack = 0; f *= 1.25f; malB = beatN; Malhae(Random.value < .5f ? Deok : Amu(B), "안속음", true); }
            f *= Mathf.Lerp(1, big ? .24f : .42f, brace); if (brace > .5f) { Play(Foot_, .6f, big ? .8f : 1.1f); puffs.Dust(My.m.p + new Vector2(.2f, 0), big ? .8f : .4f, big ? 9 : 4); if (big) { cam.Shake(.2f); sync = Mathf.Min(1, sync + .12f); } } Vx += f * .92f; twang = Mathf.Max(twang, .4f * f); foreach (int i in B) kid[i].a.Kick(3, big ? -190 : -80); Play(Taut, big ? .75f : .30f, big ? .8f : .92f);
            if (big) { heavy = 0; heavyIn = Random.Range(4, 8); restB = true; talk.Tell(Deok.a.Head, "셋!", false, true); Voice.Say(mouth1, "셋!", .94f, .6f); if (brace < .5f) { cam.Shake(.4f); Rumble(.7f, .14f); foreach (int i in A) puffs.Dust(kid[i].m.p, .6f, 5); My.a.Face(3); } } else if (halfN % 4 == 0) Voice.Say(mouth1, "영차!", .94f, .30f);
        }
    }

    void Step_(float dt, bool calm, float held)
    {
        if (!calm) { Vx *= Mathf.Exp(-Damp * dt); X += Vx * dt; twang *= Mathf.Exp(-6 * dt); if (Mathf.Abs(Vx) > .22f && Time.frameCount % 7 == 0) { int i = Random.Range(0, 5); puffs.Dust(kid[(Vx > 0 ? A : B)[i]].m.p, .35f, 2); } }
        float f = Frac, h = Half_; float ourLean = calm ? .1f : slipA > 0 ? -.2f : f < .40f ? 1 : f < .55f ? .45f : 0, hisLean = calm ? .1f : heavy == 1 ? 0 : restB ? .1f : h < .40f ? 1 : h < .55f ? .45f : 0; leanA = Mathf.Lerp(leanA, Mathf.Max(ourLean * .8f, brace), 1 - Mathf.Exp(-9 * dt)); leanB = Mathf.Lerp(leanB, slipB > 0 ? 1.6f : hisLean, 1 - Mathf.Exp(-9 * dt));
        for (int i = 0; i < 5; i++) for (int s = 0; s < 2; s++)
        {
            var k = kid[(s == 0 ? A : B)[i]]; int side = s == 0 ? 1 : -1; Put_(k, i, side); float want = s == 0 ? k.id == 0 ? Mathf.Clamp01(mine_) : ourLean : hisLean; bool down = s == 1 && slipB > 0; if (!calm && !down) { var p = s == 0 && brace > .3f && (k.id == 0 || brace > .6f) ? Beot : s == 1 && restB ? Gulp : Acting.Pose.Mix(Yeong, Cha_, want); k.a.Go(p, k.id == 0 ? 6.5f : 4.4f + .3f * i, .62f); if (s == 1 && k.a.Mood == 3) k.a.Face(6); }
            if (!eokkae.TryGetValue(k, out var eo)) { Transform a = null, b = null; foreach (var q in k.a.GetComponentsInChildren<Transform>()) if (q.name == "ArmUL") a = q; else if (q.name == "ArmUR") b = q; eokkae[k] = eo = (a, b); } float ex = L((eo.a.position + eo.b.position) / 2).x; Vector3 G(float o) { float x = ex + o; return W(new Vector3(x, RopeY(x) + .004f, 0)); } float w = held * (down ? 0 : 1); k.a.reach = G(side * .155f); k.a.reach2 = G(side * .070f); k.a.reachW = Mathf.MoveTowards(k.a.reachW, w, dt * 7); k.a.reachW2 = Mathf.MoveTowards(k.a.reachW2, w, dt * 7);
            if (!calm) { float red = Mathf.Clamp01(k.id == 0 ? 1.05f - wind + (brace > .5f ? .25f : 0) : .25f + clock * .014f + (want > .8f ? .2f : 0)); k.f.Flush(red * .8f); if (k.a.Mood != 3 && !down) k.a.Face(restB && s == 1 ? 4 : 6); } Pose(k, dt);
        }
        Draw(held); if (!calm) hud.Tag(Mathf.Abs(X) < .05f ? "0.0 m" : $"{(X < 0 ? "청군" : "백군")} {Mathf.Abs(X):0.0} m", clock > Limit - 10 ? $"{Mathf.CeilToInt(Limit - clock)}초" : "");
    }
    void Annae() => talk.Hint("마우스", "아래로 당기기", "Space", "버티기", "W", "줄 늦추기");
    void Cam_(float sec) { float l = Mathf.Clamp01(mine_); Glide(new Vector3(X - 2.85f - .12f * l, 1.34f - .05f * brace, -1.95f), new Vector3(X + .50f, .62f, .05f), 54 - 3 * brace, sec); }
    protected override void Wipe() { rope = null; flag = null; base.Wipe(); }

    int plan = -99; float off_; bool did; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        kW = kSpace = false; if (phase != "당김") return; int b = Mathf.RoundToInt(ph); if (b != plan) { plan = b; did = false; off_ = Bell() * Mathf.Lerp(.16f, .028f, skill) + .01f; } float dt = Mathf.Max(.004f, Time.deltaTime); bool heavyNow = heavy == 1; if (heavyNow && skill > .35f) { float left_ = (1 - Half_) * P; if (skill > .7f && wary <= 0 && slackCool <= 0 && left_ < .15f) kW = true; else if (left_ < .5f && (wary > 0 || slackCool > 0 || skill <= .7f)) kSpace = true; }
        float due = (ph - b) * P - off_; if (!did && due > -.05f && !(kSpace)) { mv = new Vector2(0, -Hwik.Speed(Mathf.Lerp(.25f, .85f, skill)) * dt / .0004f); if (due > .03f) did = true; } else if (did && since > .1f) mv = new Vector2(0, 14);
    }
}
