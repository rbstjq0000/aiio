using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 카드 대결. 교실 뒤에 쪼그려 앉아 다섯 장씩. "하나, 둘, 셋!"에 한꺼번에 내려침. 불이 풀을, 풀이 물을, 물이 불을 이기고, 이기는 쪽은 힘이 두 배. 셋에 딱 맞춰 세게 치면 기합으로 하나 더
// 지면 필살기 있다고 우길 수 있음. 진짜 있는 카드는 넷뿐이라 대개 뻥. 뻥이면 카드를 안 뺏기고 버텨야 하고, 걸리면 한 장 더 뺏김. 덕배가 우길 땐 뺏어서 읽어 보면 됨
public class Kadeu : Noli
{
    public Material cardMat; public static float hard = .3f; const float CW = .074f, CH = .1036f; static readonly string[] Name_ = { "화염 드래곤", "용암 거인", "불꽃 검사", "해골 폭탄", "심해 상어왕", "얼음 마왕", "강철 거북", "먹물 문어", "가시 괴수", "고목 거인", "사마귀 자객", "독버섯 마녀" }, Skill_ = { "", "", "부활", "자폭", "", "", "방어", "", "", "", "두 번 베기", "" }, Type_ = { "불", "물", "풀" };
    static readonly int[] Pw = { 9, 7, 5, 3, 8, 7, 6, 4, 8, 6, 5, 4 }; static int Ty(int k) => k / 4; static bool Over_(int a, int b) => Ty(a) == 0 && Ty(b) == 2 || Ty(a) == 2 && Ty(b) == 1 || Ty(a) == 1 && Ty(b) == 0;
    class Card { public int k; public Transform t; public Vector3 p; public Quaternion q = Quaternion.identity; public float w = 14; public bool used; public int at; }      // at 0 내 손, 1 덕배 손, 2 바닥, 3 내가 딴 것, 4 덕배가 딴 것, 5 쥐고 있음
    readonly List<Card> all = new List<Card>(); readonly Mesh[] face = new Mesh[12]; Card mine, his, hover; Vector3 H, F0, N0, U0; readonly Hwik hw = new Hwik(); int round, lies, caught, hisLies, baeN; readonly int[] pile = new int[2]; float clock, hisUp, tell_; bool chase; Vector3 hisHand, hv; bool holdFan, hisHold; static readonly Vector3 R0 = new Vector3(0, 0, -1), Slot0 = new Vector3(-.062f, .0016f, 0), Slot1 = new Vector3(.062f, .0016f, 0);
    protected override string[] Hello => new[] { "야, 나 화염 드래곤 뽑았다. 구경할래?", "너 카드 몇 장 갖고 왔냐?" }; protected override string[] Again => new[] { "드래곤 걸고 한 판 더 하자.", "야, 아까 그 카드 도로 걸어." };
    protected override Acting.Pose Rest => Acting.Squat; protected override float Big => .86f; protected override int Goal => 5; protected override Vector3 Arm => new Vector3(.17f, -.20f, .02f);
    protected override void Side(float sec) => cam.To(new Vector3(-.05f, 1.02f, -.60f), new Vector3(0, .42f, .10f), 66, sec);
    protected override void Keep() { if (fp) return; Dot(W(new Vector3(0, .12f, 0)), .20f, .85f); Who(0); Who(1); }
    static AudioClip Chak => Sfx.New("카드 착", .16f, (t, r) => ((float)r.NextDouble() - .5f) * (1.5f * Mathf.Exp(-t * 130) + .35f * Mathf.Exp(-t * 34)) + Mathf.Sin(6.2832f * 128 * t) * .62f * Mathf.Exp(-t * 38)); static AudioClip Sak => Sfx.New("카드 삭", .10f, (t, r) => ((float)r.NextDouble() - .5f) * .7f * Mathf.Sin(Mathf.Clamp01(t / .10f) * Mathf.PI) * (.5f + .5f * Mathf.Sin(6.2832f * 210 * t)));

    // 카드 한 장. 앞면은 위(+y), 윗변은 +z
    static Mesh Make(int k)
    {
        Vector2 U(int i, float x, float y) => new Vector2((4 + i % 5 * 408 + 6 + x * 388) / 2048f, 1 - (4 + i / 5 * 568 + 6 + (1 - y) * 548) / 2048f); float a = CW / 2, b = CH / 2, e = .0007f; var v = new List<Vector3>(); var u = new List<Vector2>(); var n = new List<Vector3>(); var t = new List<int>();
        void Q(Vector3 p0, Vector3 p1, Vector3 p2, Vector3 p3, Vector3 m, Vector2 a0, Vector2 a1, Vector2 a2, Vector2 a3) { int i = v.Count; v.AddRange(new[] { p0, p1, p2, p3 }); u.AddRange(new[] { a0, a1, a2, a3 }); for (int j = 0; j < 4; j++) n.Add(m); t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); }
        Q(new Vector3(-a, e, -b), new Vector3(-a, e, b), new Vector3(a, e, b), new Vector3(a, e, -b), Vector3.up, U(k, 0, 0), U(k, 0, 1), U(k, 1, 1), U(k, 1, 0)); Q(new Vector3(a, -e, -b), new Vector3(a, -e, b), new Vector3(-a, -e, b), new Vector3(-a, -e, -b), Vector3.down, U(12, 0, 0), U(12, 0, 1), U(12, 1, 1), U(12, 1, 0)); var w = new Vector2(.8f, .1f);
        Q(new Vector3(a, -e, -b), new Vector3(a, e, -b), new Vector3(a, e, b), new Vector3(a, -e, b), Vector3.right, w, w, w, w); Q(new Vector3(-a, -e, b), new Vector3(-a, e, b), new Vector3(-a, e, -b), new Vector3(-a, -e, -b), Vector3.left, w, w, w, w); Q(new Vector3(-a, -e, -b), new Vector3(-a, e, -b), new Vector3(a, e, -b), new Vector3(a, -e, -b), Vector3.back, w, w, w, w); Q(new Vector3(a, -e, b), new Vector3(a, e, b), new Vector3(-a, e, b), new Vector3(-a, -e, b), Vector3.forward, w, w, w, w);
        var m_ = new Mesh { name = "카드" + k }; m_.SetVertices(v); m_.SetUVs(0, u); m_.SetNormals(n); m_.SetTriangles(t, 0); m_.RecalculateBounds(); m_.RecalculateTangents(); return m_;
    }
    protected override void Set() { for (int i = 0; i < 12; i++) face[i] = Make(i); for (int i = 0; i < 2; i++) { var c = Put("딱지 더미", face[i], cardMat, new Vector3(.03f - i * .05f, .001f + i * .0016f, i * .02f)); c.localRotation = Quaternion.Euler(180, 70 + i * 40, 0); idle.Add(c); } } readonly List<Transform> idle = new List<Transform>();
    protected override void Wipe() { foreach (var c in all) if (c.t) Destroy(c.t.gameObject); all.Clear(); ppaet = false; mine = his = hover = null; holdFan = hisHold = chase = false; him.reachW = him.reachW2 = 0; foreach (var i in idle) i.gameObject.SetActive(true); }

    static Quaternion Up_(Vector3 top, Vector3 n) => Quaternion.LookRotation(top, n);
    static readonly Vector3 CamP = new Vector3(-.47f, .76f, 0); void CamA(float s = .35f) { Sh_(Arm, Elbow); cam.To(CamP, new Vector3(.10f, .505f, 0), 60, s); } void CamB(float s = .3f) { Sh_(new Vector3(.13f, -.30f, -.10f), .12f); cam.To(new Vector3(-.40f, .60f, 0), new Vector3(.00f, .145f, 0), 60, s); }
    // 내려다볼 땐 어깨를 낮추고 팔꿈치를 붙임. 안 그러면 팔뚝이 옆으로 눕고 소매가 기둥처럼 섬
    void Sh_(Vector3 b, float e) { if (son) { son.body = b; son.elbow = e; } }
    float Low => phase == "고르기" || phase == "나눔" ? 0 : phase == "치기" || phase == "늦음" ? .20f : .42f;
    protected override void Tick(float dt)
    {
        if (phase == "" || all.Count == 0) return; Vector3 eye = L(cam.transform.position);
        F0 = new Vector3(-.185f, .445f, .03f); N0 = (CamP - F0).normalized; U0 = Vector3.ProjectOnPlane(Vector3.up, N0).normalized;
        var a = all.Where(c => c.at == 0).ToList(); float low = Low; for (int i = 0; i < a.Count; i++) { float s = i - (a.Count - 1) / 2f; bool on = a[i] == hover; var c = a[i]; var U = Quaternion.AngleAxis(-s * 5, N0) * U0; c.p = F0 + R0 * s * .054f - U0 * (s * s * .0022f + low) + N0 * (.0022f * i + (on ? .055f : 0)) + (on ? U0 * .030f : Vector3.zero); c.q = Up_(on ? U0 : U, N0); }
        var b = all.Where(c => c.at == 1).ToList(); var F1 = new Vector3(.265f, .385f, -.085f); var N1 = new Vector3(.93f, .36f, 0).normalized; var U1 = Vector3.ProjectOnPlane(Vector3.up, N1).normalized; for (int i = 0; i < b.Count; i++) { float s = i - (b.Count - 1) / 2f; b[i].p = F1 - R0 * s * .022f + N1 * .0022f * i - U1 * s * s * .003f; b[i].q = Up_(Quaternion.AngleAxis(-s * 11, N1) * U1, N1); }
        foreach (var c in all) { float k = 1 - Mathf.Exp(-c.w * dt); c.t.localPosition = Vector3.Lerp(c.t.localPosition, c.p, k); c.t.localRotation = Quaternion.Slerp(c.t.localRotation, c.q, k); }
        him.reachW2 = Mathf.MoveTowards(him.reachW2, b.Count > 0 && hisHold ? 1 : 0, dt * 5); him.reach2 = W(F1 - U1 * .046f); Jwigi(b, F1 - U1 * .046f, N1); if (left && fp) { if (holdFan && a.Count > 0 && low < .4f) left.Palm(W(F0 - U0 * (.062f + low) - N0 * .016f + new Vector3(0, 0, .02f)), stage.TransformDirection((U0 * .75f - R0 * -.45f).normalized), stage.TransformDirection(-N0), Son.Grab); else left.Hide(); }
    }
    // 덕배가 쥔 카드. 엄지는 앞면, 나머지 손가락은 뒷면에
    bool ppaet; void Jwigi(List<Card> b, Vector3 g, Vector3 n)
    {
        bool fan = hisHold && b.Count > 0 && him.reachW2 > .1f; if (fan) { Momjit.Nip(him, 1); foreach (var c in b) Mulim.Jip(c.t, him, 1, W(g), him.reachW2 * (1 - Mathf.Clamp01((c.t.localPosition - c.p).magnitude / .06f))); } Mulim.Badak(him, 1, stage.TransformDirection(n), fan ? him.reachW2 : 0);
        var o = ppaet ? mine : phase == "치기" && his != null && his.at == 5 || phase == "뻥잡기" ? his : null; if (o != null && him.reachW > .1f) { Momjit.Nip(him, 0); Mulim.Jip(o.t, him, 0, W(o.t.localPosition - o.t.localRotation * Vector3.forward * CH * .40f), him.reachW * (1 - Mathf.Clamp01((o.t.localPosition - o.p).magnitude / .08f))); Mulim.Badak(him, 0, stage.TransformDirection(o.q * Vector3.up), him.reachW); } else Mulim.Badak(him, 0, Vector3.down, 0);
    }
    // 마우스가 간 만큼 손이 감. 손은 나를 보는 얇은 판 위에서 움직임
    Vector2 su_; void Move_(Vector3 mid, float wide, float tall) { var n = (L(cam.transform.position) - H).normalized; su_ = Pad.Stroke(); H += Slide(H, n, su_); H = new Vector3(Mathf.Clamp(H.x, mid.x - .16f, mid.x + .16f), Mathf.Clamp(H.y, mid.y - tall, mid.y + tall), Mathf.Clamp(H.z, mid.z - wide, mid.z + wide)); }
    void Fingers(Son.Pose p, float roll = -34, float pitch = 34) => son.Put(W(H), stage.TransformDirection(new Vector3(.82f, .15f, .50f).normalized), p, roll, pitch, p);
    void Hold_(Card c, float back = 0) { var n = (L(cam.transform.position) - H).normalized; var u = Vector3.ProjectOnPlane(Vector3.up, n).normalized; c.p = H + u * (CH * .40f) - R0 * CW * .32f; c.q = Up_(Quaternion.AngleAxis(-8, n) * u, Quaternion.AngleAxis(back, R0) * n); c.w = 30; }
    Card New(int k) { var c = new Card { k = k, t = Put("카드", face[k], cardMat, new Vector3(0, .02f, 0)), p = new Vector3(0, .002f, 0), q = Quaternion.Euler(180, 90, 0) }; c.t.localRotation = c.q; all.Add(c); return c; }
    void Tag_() => hud.Tag($"나 {pile[0]} : {pile[1]} {foe}");

    protected override IEnumerator Match()
    {
        Wipe(); foreach (var i in idle) i.gameObject.SetActive(false); lies = caught = hisLies = 0; pile[0] = pile[1] = bit[0] = bit[1] = 0; round = 1; pot.Clear(); phase = "나눔"; me.Go(Acting.Squat); him.Go(Acting.Squat); Eye(true); son.Hide(); CamA(0); Tag_(); hud.Set(0, 0, 0, null); hud.Set(1, 0, 0, null);
        var ks = Enumerable.Range(0, 12).OrderBy(_ => Random.value).Take(10).ToList(); holdFan = hisHold = true; for (int i = 0; i < 10; i++) { var c = New(ks[i]); yield return new WaitForSeconds(.09f); c.at = i % 2; Sfx.Play(ear, Sak, .5f, Random.Range(.9f, 1.15f)); } yield return new WaitForSeconds(.4f);
        met = true; Malhae(1, "받음");
        for (round = 1; round <= 5; round++) { Tag_(); yield return Round_(); } holdFan = hisHold = false; round = 5; int w = pile[0] > pile[1] ? 0 : pile[1] > pile[0] ? 1 : -1; score[0] = w == 0 ? 1 : 0; score[1] = w == 1 ? 1 : 0; last = $"카드 {pile[0]} 대 {pile[1]}, 내 뻥 {lies}번 걸린 것 {caught}, 덕배 뻥 {hisLies}"; Debug.Log("[카드] " + last); hud.Tag(); hard = Mathf.Clamp(hard + (w == 0 ? .12f : w == 1 ? -.12f : 0), .05f, .95f);
        yield return Result(w, $"{pile[0]} 대 {pile[1]}", w >= 0 ? null : Malssi.Itda(foe, "비김", Nori_) ? Malssi.All(foe, "비김", Nori_) : new[] { "똑같네. 자기 거 도로 가져가." });
    }
    readonly List<Card> pot = new List<Card>();

    // 덕배가 고르는 카드. 솜씨가 좋으면 내가 자주 내는 쪽을 이기는 걸로
    readonly int[] myTypes = new int[3]; Card Choose()
    {
        var b = all.Where(c => c.at == 1).ToList(); if (known != null && Random.value < .5f + .5f * hard) { var q = b.OrderByDescending(c => Score_(c.k, known.k)).First(); return q; } if (Random.value < hard) { int t = System.Array.IndexOf(myTypes, myTypes.Max()); return b.OrderByDescending(c => Pw[c.k] * ((Ty(c.k) == 0 && t == 2 || Ty(c.k) == 2 && t == 1 || Ty(c.k) == 1 && t == 0) ? 2 : 1) + Random.value * 4).First(); } return b[Random.Range(0, b.Count)];
    }
    static float Score_(int a, int b) { float x = Pw[a] * (Over_(a, b) ? 2 : 1), y = Pw[b] * (Over_(b, a) ? 2 : 1); return x > y ? 100 - x : x - y; } Card known;

    IEnumerator Count_(string s, int i) { talk.Tell(him.Head, s, false, true); Voice.Say(mouth1, s, .94f, .4f); Snd("tok", .25f, 1 + i * .12f); him.Kick(1, .4f); yield break; }
    IEnumerator Round_()
    {
        known = null; mine = null; bool again = true; float e = 0, pow = 0; while (again)
        {
            again = false; phase = "고르기"; hover = null; CamA(); hisHold = holdFan = true; him.See(cam.transform.position); if (all.Count(c => c.at == 1) == 0) yield break; his = Choose(); H = F0 + N0 * .05f + R0 * .05f - U0 * .02f; botT = 0; plan = null; talk.Hint("마우스", "카드 고르기", "왼쪽 단추", "이걸로");
            // 덕배 얼굴. 센 걸 골랐으면 입꼬리가 올라감. 잘하게 되면 가끔 거꾸로 함
            { int v = Pw[his.k]; bool fake = Random.value < hard * .45f; int m = v >= 7 ? 2 : v <= 4 ? 4 : 0; if (fake) m = m == 2 ? 4 : m == 4 ? 2 : 0; tell_ = 1.3f; StartCoroutine(After(.35f, () => { if (phase == "고르기") him.Face(m); })); }
            while (mine == null)
            {
                float dt = Time.deltaTime; botT += dt; tell_ -= dt; if (tell_ < 0 && tell_ > -9) { tell_ = -10; him.Face(0); } Move_(F0 + N0 * .05f, .22f, .13f); Card near = null; float nd = .040f; foreach (var c in all) if (c.at == 0) { var d = H - (F0 + R0 * Mathf.Round(0)); float x = Mathf.Abs(Vector3.Dot(H - c.p, R0)), y = Vector3.Dot(H - c.p, U0); if (c == hover) x -= .010f; if (x < nd && y > -.085f && y < .085f) { nd = x; near = c; } } if (near != hover) { hover = near; if (near != null) Sfx.Play(ear, Sak, .32f, 1.3f); } Fingers(Son.Pinch); if (Click && hover != null) { mine = hover; mine.at = 5; hover = null; Sfx.Play(ear, Sak, .7f, .9f); } yield return null;
            }
            // 하나, 둘, 셋!
            phase = "치기"; him.Face(5); talk.Hint("마우스", "내려치기"); CamB(); hw.Clear(); clock = -.45f; int said = 0; float slam = -9, hisAt = 1.0f + (Random.value - .5f) * .06f; bool his_ = false; hisUp = 0; his.at = 5; botMiss = 9; int early = 0; float both = 0;
            while (true)
            {
                float dt = Time.deltaTime; clock += dt; if (said < 3 && clock >= said * .5f) { StartCoroutine(Count_(new[] { "하나!", "둘!", "셋!" }[said], said)); said++; }
                if (slam < -5) { Move_(new Vector3(-.10f, .31f, -.04f), .12f, .13f); Fingers(Son.Pinch); Hold_(mine); if (clock > -.2f && hw.Step(su_, Vector2.down, dt)) { slam = clock; pow = hw.power; e = slam - 1.03f; Slam_(mine, Slot0, 0, pow); if (e < -.17f && !his_) early = 1; } }
                else After_(clock - slam);
                // 덕배
                if (early == 1 && clock > slam + .22f) { early = 2; if (Random.value < .55f + .45f * hard) { his.at = 1; his = all.Where(c => c.at == 1).OrderByDescending(c => Score_(c.k, mine.k)).First(); his.at = 5; } Malhae(1, "먼저냄", true); him.Face(2); hisAt = Mathf.Max(hisAt, clock + .5f); }
                if (!his_) { float beat = Mathf.Abs(Mathf.Sin(Mathf.Clamp(clock, 0, 1) * Mathf.PI * 2)); hisHand = Vector3.Lerp(hisHand, new Vector3(.27f, .44f + .05f * beat, .12f), 1 - Mathf.Exp(-14 * dt)); him.reach = W(hisHand); him.reachW = Mathf.MoveTowards(him.reachW, 1, dt * 6); his.p = hisHand + new Vector3(-.01f, .045f, 0); his.q = Up_(Vector3.up, new Vector3(1, .1f, .2f).normalized); his.w = 30; if (clock >= hisAt) { his_ = true; Slam_(his, Slot1, 1, .5f + .3f * hard); } }
                else { hisHand = Vector3.Lerp(hisHand, clock < hisAt + .16f ? Slot1 + new Vector3(.02f, .03f, .02f) : new Vector3(.30f, .20f, .14f), 1 - Mathf.Exp(-(clock < hisAt + .16f ? 34 : 7) * dt)); him.reach = W(hisHand); }
                if (slam < -5 && clock > 1.26f) { again = true; break; } if (slam > -5 && his_) { both += dt; if (both > .40f) break; } yield return null;
            }
            if (again) { phase = "늦음"; known = mine; Malhae(1, "늦게냄", true); him.Face(3); Snd("aww", .3f); mine.at = 0; mine = null; yield return Pause_(1.1f); his.at = 1; StartCoroutine(Let(him)); }
        }
        myTypes[Ty(mine.k)]++; phase = "봄"; talk.Hint(); him.Face(0); StartCoroutine(Let(him)); bool gi = pow > .22f && Mathf.Abs(e) < .10f, hisGi = Random.value < .12f + .5f * hard, up0 = Over_(mine.k, his.k), up1 = Over_(his.k, mine.k); int pm = Pw[mine.k] * (up0 ? 2 : 1) + (gi ? 1 : 0), ph = Pw[his.k] * (up1 ? 2 : 1) + (hisGi ? 1 : 0); son.Hide();
        cam.To(new Vector3(-.30f, .42f, 0), new Vector3(.005f, .02f, 0), 50, .3f); if (up0 || up1) { if (baeN++ < 2 || Random.value < .4f) Malhae(up0 ? 0 : 1, "두배" + Type_[Ty(up0 ? mine.k : his.k)], true); puffs.Spark((up0 ? Slot1 : Slot0) + Vector3.up * .02f, Vector3.up, 12); Snd("whoosh", .3f, 1.2f); } else if ((gi || hisGi) && Random.value < .6f) Malhae(gi ? 0 : 1, "기합", true); string plus(bool g) => g ? "+기합" : ""; yield return Pause_(.45f); int w = pm > ph ? 0 : ph > pm ? 1 : -1; hud.Big($"{pm} 대 {ph}", 1.1f, w == 0 ? Gold : w == 1 ? Pale : Cream); Snd(w == 0 ? "ting" : w == 1 ? "aww" : "tok", .5f); last = $"{round}번 {Name_[mine.k]} {pm}{plus(gi)} 대 {Name_[his.k]} {ph}{plus(hisGi)}"; if (w >= 0) StartCoroutine(Beaten(w == 0 ? his : mine)); yield return Pause_(.9f); int extra = -1;
        if (w == 1) yield return Mine_(r => { if (r == 0) w = 0; else if (r == 2) extra = 1; }); else if (w == 0) yield return His_(r => { if (r == 0) w = 1; else if (r == 2) extra = 0; else if (r == 3) { w = 1; extra = 1; } });
        // 걷기
        phase = "걷기"; CamB(.3f); Tag_(); if (w < 0) { Malhae(1, "똑같음", true); foreach (var c in new[] { mine, his }) { c.at = 2; c.p = new Vector3((c == mine ? -.05f : .05f) + pot.Count * .006f, .002f + pot.Count * .002f, .20f); c.q = Quaternion.Euler(180, 60 + pot.Count * 17, 0); c.w = 10; pot.Add(c); } Sfx.Play(ear, Sak, .5f, .8f); yield return Pause_(1); yield break; }
        var got = new List<Card> { mine, his }; got.AddRange(pot); pot.Clear(); pile[w] += got.Count; if (extra >= 0) { int from = 1 - extra; var x = all.LastOrDefault(c => c.at == 3 + from); if (x != null) { pile[from]--; pile[extra]++; got.Add(x); } else bit[from]++; }      /* 줄 카드가 없으면 빚. 다음에 딸 때 한 장 내놓음 */
        Card na_ = null; if (bit[w] > 0) { bit[w]--; na_ = mine; pile[w]--; pile[1 - w]++; }
        foreach (var c in got) { int ja = c == na_ ? 1 - w : w, n = all.Count(q => q.at == 3 + ja); c.at = 3 + ja; c.w = 9; c.p = new Vector3(ja == 0 ? -.10f : .16f, .0016f + n * .0018f, ja == 0 ? -.20f : .20f); c.q = Quaternion.Euler(180, 90 + Random.Range(-16, 16), 0); Sfx.Play(ear, Sak, .5f, Random.Range(.85f, 1.1f)); if (w == 1) StartCoroutine(Pat_(c.p)); yield return Pause_(.12f); } Tag_(); if (round < 5 && Random.value < .6f) { bool na = Random.value < .4f; Malhae(na ? 0 : 1, na == (w == 0) ? "땀" : "뺏김"); } yield return Pause_(.8f);
    }
    readonly int[] bit = new int[2];
    IEnumerator Pat_(Vector3 p) { yield return Reach(him, W(p + Vector3.up * .03f), .14f, .2f); yield return Let(him); }
    IEnumerator Beaten(Card c) { yield return new WaitForSeconds(.12f); c.w = 12; var p = c.p; c.p = p + new Vector3(c == mine ? -.012f : .012f, .035f, .01f); c.q *= Quaternion.Euler(c == mine ? 24 : -24, 0, 10); yield return new WaitForSeconds(.13f); c.p = p + new Vector3(0, 0, .012f); c.q = Up_(Quaternion.Euler(0, 14, 0) * Vector3.right, Vector3.up); Sfx.Play(ear, Chak, .3f, 1.4f); }
    IEnumerator Pause_(float s) { for (float x = 0; x < s; x += Time.deltaTime) yield return null; }
    Vector3 from_; void Slam_(Card c, Vector3 to, int w, float p) { c.at = 2; c.w = 42; c.p = to; c.q = Up_(Quaternion.Euler(0, Random.Range(-7, 7), 0) * Vector3.right, Vector3.up); from_ = H; StartCoroutine(After(.055f, () => { Sfx.Play(ear, Chak, .5f + .5f * p, 1.12f - .22f * p); cam.Shake(.12f + .3f * p); puffs.Dust(new Vector2(to.x, to.z), .3f + .5f * p, 4 + (int)(8 * p)); if (w == 0) { Rumble(.3f + .6f * p, .08f); Thud(.03f + .05f * p); } })); }
    void After_(float t) { var to = Slot0 + new Vector3(-.012f, .016f, -.004f); H = t < .20f ? Vector3.Lerp(from_, to, Mathf.Clamp01(t / .06f)) : Vector3.Lerp(H, new Vector3(-.24f, .20f, -.14f), 1 - Mathf.Exp(-8 * Time.deltaTime)); if (t < .20f) son.Palm(W(H), stage.TransformDirection(new Vector3(.9f, -.05f, .3f).normalized), stage.up, Son.Flat); else son.Palm(W(H), stage.TransformDirection(new Vector3(.9f, .1f, .3f).normalized), stage.up, Son.Cup); }

    // ── 내가 졌을 때 우기기 ── 0이면 이긴 걸로, 1이면 그대로, 2면 한 장 더 뺏김
    IEnumerator Mine_(System.Action<int> end)
    {
        phase = "우기기"; bool real = Skill_[mine.k] != "" && !mine.used; talk.Hint("R", real ? "필살기 쓰기" : "우기기", "왼쪽 단추", "그냥 주기"); Malhae(1, "내놔"); bool go = false; botT = 0; botR = false; for (float t = 0; t < 2.4f; t += Time.deltaTime) { botT += Time.deltaTime; if (Pad.Sneak) { go = true; break; } if (t > .35f && Click) break; yield return null; } talk.Hint(); if (!go) { end(1); yield break; }
        phase = "뺏기지 마"; CamA(.25f); mine.at = 5; H = new Vector3(-.14f, .44f, -.03f); him.Face(3); him.See(W(H));
        if (real) { mine.used = true; Say(0, Skill_[mine.k] + "!"); hud.Big(Skill_[mine.k] + "!", 1.1f, Gold); for (float t = 0; t < 1.5f; t += Time.deltaTime) { Fingers(Son.Pinch); Hold_(mine, 160 * Mathf.Clamp01(t * 3 - .3f)); yield return null; } him.Face(4); bool boom = Skill_[mine.k] == "자폭"; Malhae(1, "필살기당함", true); Snd("win", .5f); cam.Shake(.4f); last += ", 내 필살기"; yield return Pause_(1.0f); son.Hide(); end(0); yield break; }
        lies++; Malhae(0, "우김", true); yield return Pause_(1.0f); Malhae(1, "의심", true); talk.Hint("마우스", "카드 피하기"); chase = true; hisHand = new Vector3(.24f, .44f, .12f); hv = Vector3.zero; float sp = .27f + .10f * lies + .26f * hard, lunge = .5f; bool got = false; for (float t = 0; t < 2.6f; t += Time.deltaTime)
        {
            float dt = Time.deltaTime; Move_(new Vector3(-.03f, .46f, 0), .22f, .13f); Fingers(Son.Pinch); Hold_(mine); var at = mine.t.localPosition; lunge -= dt; if (lunge < -.22f) lunge = Random.Range(.35f, .8f); var d = at + mine_v * .10f - hisHand; hv = Vector3.Lerp(hv, d.normalized * sp * (lunge < 0 ? 2.4f : 1), 1 - Mathf.Exp(-6 * dt)); hisHand += Vector3.ClampMagnitude(hv * dt, Mathf.Max(.0001f, d.magnitude)); hisHand = new Vector3(Mathf.Clamp(hisHand.x, -.19f, .35f), Mathf.Clamp(hisHand.y, .24f, .66f), Mathf.Clamp(hisHand.z, -.26f, .26f)); him.reach = W(hisHand); him.reachW = Mathf.MoveTowards(him.reachW, 1, dt * 6); him.See(W(at)); mine_v = Vector3.Lerp(mine_v, (at - was_) / Mathf.Max(.001f, dt), dt * 12); was_ = at; if (t > .35f && (at - hisHand).magnitude < .037f) { got = true; break; } yield return null;
        }
        chase = false; talk.Hint(); if (got) { caught++; Snd("hwak", .6f, 1.2f); cam.Shake(.35f); Rumble(.7f, .1f); son.Hide(); mine.p = new Vector3(.24f, .52f, .06f); mine.q = Up_(Vector3.up, new Vector3(1, .2f, 0)); mine.w = 18; ppaet = true; him.reach = W(mine.p - Vector3.up * .042f); him.See(W(mine.p)); yield return Pause_(.8f); him.Face(3); Malhae(1, "뻥걸림", true); Snd("lose", .4f, 1.2f); last += ", 뻥 걸림"; yield return Pause_(1.3f); ppaet = false; StartCoroutine(Let(him)); him.Face(0); end(2); }
        else { him.Face(4); Malhae(1, "우김통함", true); Snd("ting", .6f); last += ", 우겨서 이김"; StartCoroutine(Let(him)); yield return Pause_(1.2f); son.Hide(); him.Face(0); end(0); }
    }
    Vector3 mine_v, was_;

    // ── 덕배가 우길 때 ── 0 덕배가 이긴 걸로, 1 그대로, 2 덕배가 한 장 더, 3 덕배가 이기고 나한테서 한 장 더
    IEnumerator His_(System.Action<int> end)
    {
        bool real = Skill_[his.k] != "" && !his.used; float p = hisLies > 0 ? .22f + .2f * hard : .55f; if (!real && Random.value > p) { him.Face(4); yield return Pause_(.3f); him.Face(0); end(1); yield break; }
        phase = "뻥잡기"; CamA(.25f); botT = 0; his.at = 5; his.used = true; hisHand = new Vector3(.20f, .36f, .10f); if (!real) hisLies++; StartCoroutine(After(.1f, () => Malhae(1, real ? "필살기" : "우김", true, Skill_[his.k]))); bool shy = !real && Random.value > hard * .5f; him.Face(real ? 5 : shy ? 1 : 2); talk.Hint("왼쪽 단추", "뺏어서 읽기"); H = new Vector3(-.12f, .40f, -.08f); float ph = Random.value * 9, sp = Mathf.Lerp(1.5f, 2.9f, hard), miss = 0; bool got = false; botGo = Random.value < (real ? .25f : .85f);
        for (float t = 0; t < 3.6f; t += Time.deltaTime)
        {
            float dt = Time.deltaTime; botT += dt; miss -= dt; ph += dt * sp; var c = new Vector3(.06f + .05f * Mathf.Sin(ph * .7f), .46f + .055f * Mathf.Sin(ph * 1.3f), .13f * Mathf.Sin(ph)); hisHand = Vector3.Lerp(hisHand, c, 1 - Mathf.Exp(-9 * dt)); him.reach = W(hisHand - Vector3.up * .035f); him.reachW = Mathf.MoveTowards(him.reachW, 1, dt * 6); his.p = hisHand; his.q = Up_(Quaternion.AngleAxis(12 * Mathf.Sin(ph * 1.7f), Vector3.right) * Vector3.up, new Vector3(1, .25f, 0).normalized); his.w = 26; if (shy) him.See(W(new Vector3(-.2f, .6f, Mathf.Sin(t * 5) > 0 ? .42f : -.42f))); else him.See(cam.transform.position);
            Move_(new Vector3(-.02f, .45f, 0), .22f, .15f); Fingers(miss > 0 ? Son.Grab : Son.Pinch); if (Click && miss <= 0 && t > .3f) { var a = Lens.WorldToViewportPoint(W(H)); var b = Lens.WorldToViewportPoint(his.t.position); var g = new Vector2((a.x - b.x) * Lens.aspect, a.y - b.y); if (g.magnitude < .105f) { got = true; break; } miss = .35f; Snd("whoosh", .3f, 1.4f); hisHand += new Vector3(.03f, .04f, Random.Range(-.08f, .08f)); if (Random.value < .5f) Malhae(1, "안줌", true); } yield return null;
        }
        talk.Hint(); if (!got) { him.Face(2); Malhae(1, real ? "믿어줌" : "속음", true); Snd("aww", .4f); last += real ? ", 덕배 필살기" : ", 덕배 뻥에 속음"; StartCoroutine(Let(him)); son.Hide(); yield return Pause_(1.3f); him.Face(0); end(0); yield break; }
        // 뺏어서 읽기
        phase = "읽기"; Snd("hwak", .6f, 1.2f); Rumble(.5f, .08f); StartCoroutine(Let(him)); him.Face(real ? 2 : 4); him.See(cam.transform.position); H = new Vector3(-.322f, .640f, -.048f); for (float t = 0; t < 1.25f; t += Time.deltaTime) { Fingers(Son.Pinch); Hold_(his); his.w = 16; yield return null; }
        if (real) { Malhae(1, "진짜였음", true); Snd("lose", .4f, 1.2f); last += ", 의심했다 손해"; yield return Pause_(1.3f); end(3); } else { Malhae(0, "뻥잡음", true); Snd("win", .5f); last += ", 덕배 뻥 잡음"; yield return Pause_(1.4f); Malhae(1, "뻥들킴", true); yield return Pause_(1.1f); end(2); } son.Hide(); him.Face(0);
    }

    // ── 두는 손 ──
    float botT, botMiss; bool botGo; Card plan; Vector2 To_(Vector3 p) { var a = Lens.WorldToScreenPoint(W(H)); var b = Lens.WorldToScreenPoint(W(p)); return Vector2.ClampMagnitude(new Vector2(b.x - a.x, b.y - a.y) * 1080f / Screen.height * .30f, 46); }
    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        press = false; mv = Vector2.zero; if (phase == "고르기") { if (plan == null || plan.at != 0) { var b = all.Where(c => c.at == 0).ToList(); if (b.Count == 0) return; plan = b[Random.Range(0, b.Count)]; } var to = plan.p - U0 * .02f; mv = To_(to); press = botT > .8f && hover == plan && mv.magnitude < 5 && Mathf.Repeat(botT, .3f) < .1f; }
        else if (phase == "치기") { if (botMiss > 5) botMiss = Bell() * Mathf.Lerp(.16f, .035f, skill); if (clock > .95f + botMiss && clock < 1.12f + botMiss) mv = Vector2.down * (Hwik.Speed(Mathf.Lerp(.35f, .8f, skill)) / .0004f * Time.deltaTime); else if (clock < .9f) mv = Vector2.up * 2 * Mathf.Sin(clock * 12); }
        else if (phase == "우기기") { if (botT > .7f && !botR && (Skill_[mine.k] != "" && !mine.used || Random.value < .012f)) botR = true; }
        else if (phase == "뺏기지 마") { var d = H - hisHand; d.x = 0; var q = d.magnitude < .13f ? new Vector3(0, -d.z, d.y).normalized * .11f : Vector3.zero; if (d.magnitude < .13f) { var c0 = new Vector3(-.12f, .46f, 0) - H; c0.x = 0; if (Vector3.Dot(q, c0) < 0) q = -q; } var go = H + q + (d.magnitude < .10f ? d.normalized * .05f : Vector3.zero); mv = To_(go) * Mathf.Lerp(.5f, 1.3f, skill); }
        else if (phase == "뻥잡기" && botGo && botT > Mathf.Lerp(1.4f, .5f, skill)) { mv = To_(his.t.localPosition); press = mv.magnitude < 9 && Mathf.Repeat(botT, .3f) < .1f; }
    }
}
