using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 공기놀이. 교실 뒤 마룻바닥에 쪼그려 앉아 다섯 알로. 한 단부터 네 단까지 집고, 꺾기에서 받은 만큼 나이를 먹음. 열 살 먼저
// 마우스가 손. 단추를 누른 채 위로 탁 치면 한 알이 뜨고, 떠 있는 동안 단추를 누르고 쓸면 집힘. 떨어지는 알 밑으로 돌아오면 받음
public class Gong : Noli
{
    class Stone { public Vector3 p, v; public Quaternion q = Quaternion.identity; public int at; public Transform o; public Vector2 off; public float spin; }      // at: 0 바닥, 1 손, 2 공중, 3 손등
    readonly Stone[] st = new Stone[5]; [HideInInspector] public int dan, left; public const int Years = 10; const float Low = .046f; float G => 2.7f + .16f * Mathf.Min(score[who], 9);      // 나이 먹을수록 빨리 떨어짐
     Ring ring; Vector2 h; bool back; float flip, flipTo, lift; int who; [HideInInspector] public string now = ""; int need, got, spare; Stone up; bool foul; readonly int[] stage_ = { 1, 1 }; float miss = .45f; float airT;
    protected override string[] Hello => new[] { "야, 공기 할래? 나 우리 반 남자 중에 제일 잘한다.", "이거 지혜 공깃돌이다. 잃어버리면 큰일 난다." }; protected override string[] Again => new[] { "야, 지혜 오기 전에 한 판 더 하자.", "나 집에서 연습하고 왔다. 앉아." };
    protected override int Goal => Years; protected override float Big => .92f; protected override Acting.Pose Rest => Acting.Squat;
    protected override void Set() { ring = new Ring(stage, ringMat, (x, z) => .002f, 1); for (int i = 0; i < 5; i++) st[i] = new Stone { o = Part("gg" + i, Vector3.zero), p = new Vector3(Mathf.Cos(i * 1.3f) * .05f, .0080f, Mathf.Sin(i * 1.3f) * .05f) }; foreach (var s in st) s.o.localScale *= 1.3f; Place(); }
    Vector3 near_;      // 덕배 차례엔 덕배 손이 닿는 데로 알을 당겨 놓음
    void Place() { near_ = Vector3.MoveTowards(near_, new Vector3(who == 1 && on ? Dang : 0, 0, 0), Time.deltaTime * .5f); bool his = who == 1 && on && near_.x > Dang * .9f; foreach (var s in st) { s.o.localPosition = Bon(s.p); s.o.localRotation = s.q; if (his && s.at is 1 or 3) Mulim.Dam(s.o, him, 0, W(Bon(new Vector3(h.x, .034f + lift, h.y))), s.at == 3 ? -.020f : .018f); } }
    // 덕배 차례에 보이는 자리. 배 밑으로 안 들어가게 조금 멀리, 대신 흩어진 폭은 팔이 닿게 좁힘(규칙은 그대로)
    const float Dang = .155f; Vector3 Bon(Vector3 p) { float k = Mathf.Lerp(1, .72f, near_.x / Dang); return new Vector3(p.x * k, p.y, p.z * k) + near_; }
    float Sg => who == 0 ? 1 : -1; Vector3 Home => new Vector3(-.115f * Sg, 0, 0);
    protected override void Side(float sec) => cam.To(new Vector3(-.05f, 1.02f, -.60f), new Vector3(0, .42f, .10f), 66, sec);
    protected override void Keep() { if (fp) return; Dot(W(new Vector3(0, .12f, 0)), .20f, .85f); Who(0); Who(1); }

    // ── 손 ── 사람이든 덕배든 같은 길로 들어옴
    Vector2 move; bool grip, gripWas; float seenT, toss = -1; readonly Hwik hw = new Hwik(); bool hot;
    void Read(float dt)
    {
        gripWas = grip; Vector2 a; if (who == 0) { a = Pad.Stroke(); grip = Held; } else { var mv = Vector2.zero; bool pr = false; float wh = 0; seenT += dt; Brain(1 - miss, seenT, ref mv, ref pr, ref wh); a = mv * .0004f * (dt * 60); grip = pr; }
        move = who == 0 ? Slide2(h, .03f, a) : Turned(a) * Sg; toss = -1; if (!hot) hw.Clear(); else if (hw.Step(a, Vector2.up, dt)) toss = hw.power; hot = false; up_ = Mathf.Clamp01(up_ * Mathf.Exp(-9 * dt) + Mathf.Max(0, a.y) * 6);
    }
    float up_; void Flicked() => hot = true;      // 이번 화면부터 위로 치는 걸 봄
    void Hold(float dt)
    {
        flip = Mathf.MoveTowards(flip, flipTo, dt * 9); var at = new Vector3(h.x, .034f + lift, h.y); if (who == 0)
        {
            var f = stage.TransformDirection(Vector3.right); var b = Quaternion.AngleAxis(180 * flip, f) * Vector3.down; bool down = flip > .5f; var pose = back ? Son.Flat : down ? grip ? Son.Grab : Son.Cup : Son.Cup; son.Palm(W(at), f + Vector3.down * (down && !back ? .35f : 0), b, pose);
        }
        else { him.reachW = Mathf.MoveTowards(him.reachW, 1, dt * 6); him.reach = W(Bon(at) + Vector3.up * .01f); Kkulh(Bon(at).x); var mj = him.GetComponentInChildren<Momjit>(); if (mj) mj.Cup[0] = 1 - flip; }
        int n = 0; foreach (var s in st) { if (s.at == 1) { float a = n++ * 2.4f; var to = at + new Vector3(Mathf.Cos(a) * .011f, flip > .5f ? -.012f : .008f, Mathf.Sin(a) * .011f); s.p = Vector3.Lerp(s.p, to, 1 - Mathf.Exp(-40 * dt)); } else if (s.at == 3) s.p = at + new Vector3(s.off.x, .020f, s.off.y); }
    }
    void Fly(float dt) { foreach (var s in st) if (s.at == 2) { s.v.y -= G * dt; s.p += s.v * dt; s.q = Quaternion.AngleAxis(s.spin * dt, new Vector3(.6f, .3f, .7f)) * s.q; } Place(); }
    void Up(Stone s, float pow, float wide) { float hi = Mathf.Lerp(.11f, .30f, pow); s.at = 2; s.v = new Vector3(Bell() * wide, Mathf.Sqrt(2 * G * hi), Bell() * wide); s.spin = Random.Range(200, 620); airT = 2 * s.v.y / G; }
    IEnumerable<Stone> Floor => st.Where(s => s.at == 0); static Vector2 F(Vector3 p) => new Vector2(p.x, p.z);

    protected override IEnumerator Match()
    {
        tough = 0; stage_[0] = stage_[1] = 1; me.Go(Acting.Squat); Guk(); phase = "준비"; met = true; who = Random.Range(0, 2); Malhae(1, who == 0 ? "너먼저" : "나먼저", true); yield return new WaitForSeconds(.9f);
        while (score[0] < Years && score[1] < Years) { yield return Turn_(); who = 1 - who; } int w = score[0] >= Years ? 0 : 1; yield return Result(w, null, null); miss = Mathf.Clamp(miss + (w == 0 ? -.10f : .10f), .10f, .85f);
    }
    void Years_() { for (int s = 0; s < 2; s++) { int w = s; hud.Set(s, Years, s, i => new Color(1, 1, 1, i < score[w] ? 1 : .18f), 40); } }

    static readonly Acting.Pose Crouch = new Acting.Pose().Hip(0, -.405f, .02f, 20).Back(12, 0, 0, 8, 0, 0).Head(-4).Hand(.08f, .16f, .30f, -.12f, .20f, .16f).Elbow(1.2f, 1.4f, .1f, .1f).Foot(.02f, .04f, -.20f, -.02f, .04f, -.20f).Tip(80, 80, 14, -14);      // 무릎 꿇고 앉아 바닥을 봄. 쪼그리면 손이 바닥에 안 닿음
    // 먼 알을 집을 땐 몸을 더 숙임. 발은 살짝 든 걸로 둬야 디딘 데 안 남고 바로 따라옴
    static readonly Acting.Pose Deep = new Acting.Pose().Hip(0, -.405f, .05f, 34).Back(18, 0, 0, 12, 0, 0).Head(-16).Hand(.08f, .16f, .34f, -.13f, .16f, .20f).Elbow(1.2f, 1.4f, .1f, .1f).Tip(80, 80, 14, -14);
    static readonly Acting.Pose Bogi = new Acting.Pose().Hip(0, -.395f, -.05f, 12).Back(12, 0, 0, 9, 0, 0).Head(-6).Hand(.13f, .27f, .10f, -.13f, .27f, .10f).Elbow(1.3f, 1.3f, .3f, .3f).Tip(80, 80, 26, -26);      // 내 차례엔 무릎 꿇은 채 구경함. 쪼그렸다 꿇었다 하면 바뀔 때마다 다리가 뒤집힘
    void Kkulh(float x) => him.Go(Acting.Pose.Mix(Crouch, Deep, Mathf.Clamp01((.24f - x) / .20f)).Foot(.02f, .065f, -.20f, -.02f, .065f, -.20f).Tip(80, 80, 26, -26), 2.6f, .85f); void Guk() => him.Go(Acting.Pose.Mix(Bogi, Bogi, 0).Foot(.02f, .065f, -.27f, -.02f, .065f, -.27f), 2.2f, .95f);
    // 구경만 하면 심심하니까. 덕배 차례에 한 번, 알이 꼭대기에 떴을 때 놀래키면 손이 엇나감. 자꾸 하면 안 속음
    bool scared, teased; float tough, gaze, jolt; int fooled;
    void Scare()
    {
        if (who == 1 && Time.time > gaze) him.See(W(new Vector3(.10f, .02f, 0)));
        if (who != 1 || scared || !Click || now == "뿌리기" || now == "고르기") return; scared = true; talk.Hint(); bool fly = now == "공중" && up != null && up.at == 2 || now == "손등"; var o = now == "손등" ? st[0] : up; float q = fly ? Mathf.Abs(o.v.y) / G : 9; bool hit = q < Mathf.Lerp(.12f, .045f, tough); Malhae(0, "놀래키기", true); Snd("desk", .45f, 1.2f); cam.Shake(.25f); Rumble(.4f, .1f);
        if (hit) { fooled++; tough = Mathf.Min(1, tough + .34f); him.Face(3); gaze = jolt = Time.time + 1.4f; him.See(cam.transform.position); him.Kick(3, -1.1f); him.Kick(12, -1.3f); off_ = Random.insideUnitCircle.normalized * .075f; plan.Clear(); last = "놀래킴"; } else { last = $"안 통함 {q:0.00}"; him.Face(2); gaze = Time.time + .9f; him.See(cam.transform.position); StartCoroutine(After(.55f, () => { if (on) { if (!foul) Malhae(1, "안속음", true); him.Face(0); } })); }
    }
    public bool His => who == 1; float dare; public bool ScareNow(float skill) { if (now != "공중" || up == null) { dare = -1; return false; } if (dare < 0) dare = Random.value < .5f ? Mathf.Abs(Bell()) * Mathf.Lerp(.25f, .04f, skill) : 9; return dare < 8 && up.v.y / G < dare && up.v.y / G > -.2f; }      // 시험 손
    void Tease() { if (who == 0 && !teased && Random.value < .22f) { teased = true; Malhae(1, "방해", true); } }

    // 한 사람 차례. 놓칠 때까지 이어서 함
    IEnumerator Turn_()
    {
        scared = teased = false; dan = stage_[who]; back = false; flipTo = flip = 0; lift = 0; h = F(Home); hw.Clear(); seenT = 0; Years_();
        hud.low = who == 1; if (who == 0) { Eye(true); Guk(); cam.To(new Vector3(-.335f, .365f, 0), new Vector3(.010f, .045f, 0), 54, .5f, .1f); } else { Eye(true); son.Hide(); Kkulh(.24f); talk.Hint("왼쪽 단추", "놀래키기"); cam.To(new Vector3(-.52f, .36f, .31f), new Vector3(.26f, .335f, -.02f), 55, .5f); }
        while (true)
        {
            foreach (var s in st) s.at = 1; hud.Tag(dan == 5 ? "꺾기" : new[] { "", "한 단", "두 단", "세 단", "네 단" }[dan], who == 0 ? "나" : foe); bool ok; if (dan == 5) { ring.Hide(); yield return Kkeok(); ok = !foul; if (ok) { Years_(); if (score[who] >= Years) break; dan = 1; } } else { yield return Dan(); ok = !foul; if (ok) dan++; } stage_[who] = dan; if (!ok) break;
        }
        hud.Tag(); ring.Hide(); talk.Hint(); phase = who + "끝"; for (float x = 0; x < 1.1f; x += Time.deltaTime) { Fly(Time.deltaTime); Land(); yield return null; } foreach (var s in st) if (s.at != 0) { s.at = 0; s.p.y = .0080f; } Place(); if (who == 1) { StartCoroutine(Let(him)); Son_(0); } else son.Hide();
    }
    void Son_(float v) { var m = him.GetComponentInChildren<Momjit>(); if (m) m.Cup[0] = v; }
    void Land() { foreach (var s in st) if (s.at == 2 && s.p.y < .0080f && s.v.y < 0) { s.p.y = .0080f; if (s.v.y < -.35f) { s.v = new Vector3(s.v.x * .5f, -s.v.y * .32f, s.v.z * .5f); Snd("tok", .4f, Random.Range(1.5f, 1.9f)); } else { s.v = Vector3.zero; s.at = 0; } } }
    static string Al(int n) => new[] { "", "한 알", "두 알", "세 알", "네 알", "다섯 알" }[Mathf.Clamp(n, 0, 5)];
    void Miss(string why, string when = null, string su = null) { foul = true; last = $"{(who == 0 ? "나" : "덕배")} {dan}단에서 {why}"; hud.Tag(); Snd("aww", .35f, 1.1f); if (who == 0) { int k = when == null && Random.value < .4f ? 0 : 1; Malhae(k, when ?? (k == 0 ? "틀림" : "남틀림"), true, su); } else if (Time.time < jolt) { Malhae(1, "놀람", true); him.Face(6); } else { Malhae(1, "틀림", true); him.Face(4); } }

    IEnumerator Dan()
    {
        foul = false; // 뿌리기. 마우스를 민 빠르기만큼 퍼짐
        phase = who + "뿌리기"; now = "뿌리기"; if (who == 0) talk.Hint("누른 채 밀기", "뿌리기"); float t = 0; seenT = 0; hw.Clear(); while (true) { float dt = Time.deltaTime; t += dt; Read(dt); flipTo = 0; h = Vector2.Lerp(h, F(Home), 1 - Mathf.Exp(-8 * dt)); Hold(dt); Place(); if (grip && t > .3f) Flicked(); if (toss >= 0) break; yield return null; }
        float wide = Mathf.Lerp(.055f, .135f, toss); var put = new List<Vector2>(); foreach (var s in st) { Vector2 q = default; for (int k = 0; k < 60; k++) { q = Random.insideUnitCircle * wide * 1.25f + new Vector2(.035f * Sg, 0); if (put.All(o => (o - q).magnitude > Mathf.Lerp(.017f, .030f, toss))) break; } put.Add(q); s.at = 2; float air = .24f; s.v = new Vector3((q.x - s.p.x) / air, G * air / 2 - s.p.y / air, (q.y - s.p.z) / air); s.spin = 700; }
        Snd("rustle", .3f, 1.6f); flipTo = 1; for (float x = 0; x < .75f; x += Time.deltaTime) { Read(Time.deltaTime); Hold(Time.deltaTime); Fly(Time.deltaTime); Land(); yield return null; } foreach (var s in st) { s.at = 0; s.p.y = .0080f; }
        // 던질 알 고르기
        phase = who + "고르기"; now = "고르기"; if (who == 0) talk.Hint("마우스", "알 고르기", "왼쪽 단추", "집기"); seenT = 0; grip = true; up = null;
        while (up == null) { float dt = Time.deltaTime; Read(dt); Go(dt, 1.3f); Hold(dt); var near = st.OrderBy(s => (F(s.p) - h).sqrMagnitude).First(); if ((F(near.p) - h).magnitude < .030f) { if (who == 0) ring.Set(F(near.p), .014f, Gold); if (grip && !gripWas) { up = near; near.at = 1; Snd("tok", .4f, 1.8f); } } else ring.Hide(); Place(); yield return null; }
        ring.Hide(); left = 4; while (left > 0) { need = dan == 3 ? left == 4 ? 3 : left : dan; yield return Throw(); if (foul) yield break; }
        last = $"{(who == 0 ? "나" : "덕배")} {dan}단 넘김"; Snd("ting", .5f, 1 + .1f * dan); yield return new WaitForSeconds(.25f);
    }
    void Go(float dt, float fast) { h += Vector2.ClampMagnitude(move, fast * dt); h = Vector2.ClampMagnitude(h, .24f); }

    IEnumerator Throw()
    {
        phase = who + "던지기"; now = "던지기"; seenT = 0; hw.Clear(); flipTo = 0; got = 0; spare = 0; if (who == 0) talk.Hint("마우스", "위로 던지기", "왼쪽 단추 꾹", "쓸어 담기"); foreach (var s in st) if (s != up && s.at == 1) s.at = 1;
        float t = 0; while (true) { float dt = Time.deltaTime; t += dt; Read(dt); h = Vector2.Lerp(h, F(Home) * .55f, 1 - Mathf.Exp(-9 * dt)); Hold(dt); Place(); if (t > .22f) Flicked(); lift = .03f * up_; if (toss >= 0) break; yield return null; }
        now = "공중"; phase = who + "공중"; up.p = new Vector3(h.x, .055f, h.y); Up(up, toss, .012f + .030f * toss); Snd("whoosh", .18f, 1.7f); Tease(); lift = 0; flipTo = 1; var tk = new List<Stone>(); bool armed = false; seenT = 0; int maxi = dan == 3 && left == 4 ? 3 : need;
        while (true)
        {
            float dt = Time.deltaTime; Read(dt); Scare(); Go(dt, 2.1f); if (!grip) armed = true; bool sweep = grip && armed; float fall = up.v.y < 0 ? (up.v.y + Mathf.Sqrt(up.v.y * up.v.y + 2 * G * Mathf.Max(0, up.p.y - Low))) / G : 9; flipTo = sweep || fall > .20f ? 1 : 0; lift = sweep ? -.016f : 0;
            if (sweep) foreach (var s in Floor.ToArray()) if ((F(s.p) - h).magnitude < .023f) { s.at = 1; tk.Add(s); Snd("tok", .45f, 1.7f + .1f * tk.Count); if (tk.Count > maxi) spare++; }
            Hold(dt); Fly(dt); if (who == 0) { ring.Set(F(up.p), .020f + .05f * Mathf.Clamp01(up.p.y / .4f), up.v.y < 0 ? Gold : Cream); cam.Focus(new Vector3(0, .05f, 0)); }
            if (up.v.y < 0 && up.p.y < Low) break; yield return null;
        }
        ring.Hide(); got = tk.Count; bool caught = (F(up.p) - h).magnitude < .043f; bool right = dan == 3 && left == 4 ? got == 3 || got == 1 : got == need; if (!caught) { Miss("놓쳤다!"); Snd("tok", .6f, 1.4f); yield break; } up.at = 1; Snd("clap", .28f, 1.7f); flipTo = 0; Rumble(.25f, .06f);
        if (!right) { Miss(got > need ? "건드렸다!" : got == 0 ? "못 집었다!" : "덜 집었다!", got > need ? "더집음" : "덜집음", Al(got > need ? got : need)); yield break; } left -= got; foreach (var s in tk) s.at = 1; yield return After(.12f, () => { });
    }

    // 꺾기. 다섯 알을 띄워 손등으로 받고, 다시 띄워 한 번에 채기
    IEnumerator Kkeok()
    {
        foul = false; phase = who + "꺾기"; now = "꺾기"; seenT = 0; hw.Clear(); back = false; flipTo = 0; if (who == 0) talk.Hint("마우스", "살짝 띄우기"); float t = 0; while (true) { float dt = Time.deltaTime; t += dt; Read(dt); h = Vector2.Lerp(h, F(Home) * .4f, 1 - Mathf.Exp(-9 * dt)); Hold(dt); Place(); if (t > .3f) Flicked(); if (toss >= 0) break; yield return null; }
        float wild = .0145f + .055f * Mathf.Abs(toss - .30f); var drift = new Vector2(Bell(), Bell()) * .030f; foreach (var s in st) { s.p = new Vector3(h.x + Bell() * .005f, .055f, h.y + Bell() * .005f); Up(s, Mathf.Clamp01(toss * .7f) + Random.Range(0, .03f), 0); var o = drift + new Vector2(Bell(), Bell()) * wild; s.v.x = o.x / airT; s.v.z = o.y / airT; } Snd("whoosh", .2f, 1.5f); now = "손등"; phase = who + "손등"; seenT = 0; back = true; flipTo = 1; int n = 0;
        while (st.Any(s => s.at == 2 && s.p.y > .02f)) { float dt = Time.deltaTime; Read(dt); Scare(); Go(dt, 1.2f); Hold(dt); foreach (var s in st) if (s.at == 2 && s.v.y < 0 && s.p.y < Low + .012f && s.p.y > Low - .02f && (F(s.p) - h).magnitude < .031f) { s.at = 3; s.off = F(s.p) - h; n++; Snd("tok", .4f, 1.5f + .1f * n); } Fly(dt); Land(); yield return null; }
        if (n == 0) { back = false; Miss("하나도 못 받음!"); yield break; } hud.Tag("꺾기", n + "알"); phase = who + "채기"; now = "올리기"; seenT = 0; hw.Clear(); if (who == 0) talk.Hint("마우스", "위로 띄우기", "왼쪽 단추", "채기"); t = 0;
        while (true) { float dt = Time.deltaTime; t += dt; Read(dt); Hold(dt); Fly(dt); Land(); if (t > .35f) Flicked(); if (toss >= 0) break; yield return null; }
        var fl = st.Where(s => s.at == 3).ToList(); foreach (var s in fl) { s.p = new Vector3(h.x + s.off.x, .06f, h.y + s.off.y); Up(s, .15f + .6f * toss, .008f + .02f * toss); s.v.y += Bell() * (.02f + .05f * toss); } Snd("whoosh", .25f, 1.5f); now = "채기"; seenT = 0; bool armed = false; back = false; flipTo = 1; lift = .05f; int c = 0; bool snap = false; float mid = 0;
        while (fl.Any(s => s.at == 2 && s.p.y > .03f)) { float dt = Time.deltaTime; Read(dt); Go(dt, 1.2f); if (!grip) armed = true; Hold(dt); Fly(dt); Land(); mid = fl.Average(s => s.p.y); if (grip && armed && !snap) { snap = true; Snd("whoosh", .3f, 2); foreach (var s in fl) if (s.at == 2 && Mathf.Abs(s.p.y - .092f) < .046f && (F(s.p) - h).magnitude < .055f) { s.at = 1; c++; } if (c == n) break; } yield return null; }
        lift = 0; if (c < n) { Miss(!snap ? "못 챘다!" : c == 0 ? "헛손질!" : (n - c) + "알 흘림!"); yield break; }
        Snd("clap", .7f, 1.3f); cam.Punch(.5f); Rumble(.6f, .1f); score[who] += n; last = $"{(who == 0 ? "나" : "덕배")} 꺾기 {n}살, 이제 {score[who]}살"; hud.Big(n == 5 ? "다섯 살" : "+" + n + "살", 1.0f, who == 0 ? Gold : Pale); if (who == 0 && n >= 4) { int k = Random.value < .4f ? 0 : 1; Malhae(k, k == 0 ? "많이받음" : "남많이받음", true, Al(n)); } else if (who == 1) him.Face(2); for (float x = 0; x < .7f; x += Time.deltaTime) { Hold(Time.deltaTime); Place(); yield return null; } him.Face(0);
    }
    protected override void Wipe() { hud.low = false; Son_(0); ring.Hide(); hud.Tag(); back = false; lift = 0; for (int i = 0; i < 5; i++) { st[i].at = 0; st[i].p = new Vector3(Mathf.Cos(i * 1.3f) * .05f, .0080f, Mathf.Sin(i * 1.3f) * .05f); } Place(); }

    // 두는 손. 가까운 알끼리 묶어서 쓸고, 떨어지는 데로 돌아옴
    float slip, pow; Vector2 off_; readonly List<Stone> plan = new List<Stone>(); string was = ""; bool pressing;
    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        if (now != was || t < .02f) { was = now; slip = Bell() * Mathf.Lerp(.30f, .02f, skill); off_ = new Vector2(Bell(), Bell()) * Mathf.Lerp(.055f, .004f, skill); plan.Clear(); pressing = false; float want = now == "뿌리기" ? dan <= 2 ? .75f : .15f : now == "던지기" ? Mathf.Lerp(.45f, .75f, Random.value) : now == "꺾기" ? .30f : .35f; pow = Mathf.Clamp01(want + Bell() * Mathf.Lerp(.25f, .05f, skill)); if (now == "공중") { int k = dan == 3 && left == 4 ? 3 : need; var fl = Floor.ToList(); float best = 99; foreach (var a in fl) { var g = fl.OrderBy(s => (s.p - a.p).sqrMagnitude).Take(k).ToList(); float far = g.Max(s => (s.p - a.p).magnitude) + g.Sum(s => F(s.p).magnitude) * .1f; if (dan == 2 && left == 4) { var o = fl.Except(g).ToList(); if (o.Count == 2) far += (o[0].p - o[1].p).magnitude; } if (far < best) { best = far; plan.Clear(); plan.AddRange(g); } } } }
        float v = Hwik.Speed(pow) / .0004f / 60; Vector2 To(Vector2 to, float k = .35f, float max = 60) => Px((to - h) * Sg, k, max);
        switch (now)
        {
            case "뿌리기": press = t > .5f; if (t > .8f) mv = new Vector2(0, v); break;
            case "고르기": var pick = dan >= 3 ? st.OrderByDescending(s => st.Sum(o => (o.p - s.p).magnitude)).First() : dan == 2 ? Odd() : st.OrderBy(s => (F(s.p) - F(Home)).magnitude).First(); mv = To(F(pick.p)); press = t > .5f && (F(pick.p) - h).magnitude < .006f; break;
            case "던지기": case "꺾기": case "올리기": if (t > (who == 1 ? .75f : .6f)) mv = new Vector2(0, v); break;
            case "공중":
                plan.RemoveAll(s => s.at != 0); float rest = up.v.y < 0 || up.v.y > 0 ? (up.v.y + Mathf.Sqrt(Mathf.Max(0, up.v.y * up.v.y + 2 * G * (up.p.y - Low)))) / G : 0; if (t < .10f + Mathf.Abs(slip) * .4f) break; if (plan.Count > 0 && rest > .16f) { var a = plan.OrderBy(s => (F(s.p) - h).magnitude).First(); mv = To(F(a.p) + off_ * .5f, .5f, 90); press = (F(a.p) - h).magnitude < .030f || pressing && !Floor.Any(s => !plan.Contains(s) && (F(s.p) - h).magnitude < .034f); pressing = press; } else mv = To(new Vector2(up.p.x + up.v.x * rest, up.p.z + up.v.z * rest) + off_, .5f, 90); break;
            case "손등": var fly = st.Where(s => s.at == 2 && s.p.y > .04f).ToList(); if (fly.Count > 0 && t > .12f) { var c = Vector2.zero; foreach (var s in fl_(fly)) c += s; mv = To(c / fly.Count + off_ * .6f, .3f); } break;
            case "채기": var g2 = st.Where(s => s.at == 2 && s.p.y > .04f).ToList(); if (g2.Count > 0) { float y = g2.Average(s => s.p.y), vy = g2.Average(s => s.v.y); press = vy < 0 && y + vy * slip * .35f < .100f; } break;
        }
        if (who == 0 && Time.deltaTime > 0 && (now == "뿌리기" || now == "던지기" || now == "꺾기" || now == "올리기")) mv *= Time.deltaTime * 60;
    }
    IEnumerable<Vector2> fl_(List<Stone> a) { foreach (var s in a) { float r = (s.v.y + Mathf.Sqrt(Mathf.Max(0, s.v.y * s.v.y + 2 * G * (s.p.y - Low)))) / G; yield return new Vector2(s.p.x + s.v.x * r, s.p.z + s.v.z * r); } }
    Stone Odd() { float best = 99; Stone b = st[0]; foreach (var s in st) { var o = st.Where(q => q != s).ToList(); foreach (var (i, j, k, l) in new[] { (0, 1, 2, 3), (0, 2, 1, 3), (0, 3, 1, 2) }) { float d = (o[i].p - o[j].p).magnitude + (o[k].p - o[l].p).magnitude; if (d < best) { best = d; b = s; } } } return b; }
}
