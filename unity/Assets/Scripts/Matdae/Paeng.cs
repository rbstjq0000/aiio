using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 줄 당겨 쏘는 팽이. 부품을 골라 끼우고, 구호에 맞춰 톱니 줄을 확 뽑아 판에 쏨. 먼저 멈추면 1점, 밖으로 나가면 2점, 3점 먼저
// 놀 때는 내 눈으로 봄. 왼손은 틀, 오른손은 줄 고리. 쏴 소리에 마우스를 내 쪽으로 똑바로 확 당기면 줄이 뽑힘. 빠르고 곧을수록 셈
// 규칙은 PaengRule. 여기는 손, 카메라, 불똥, 소리
public class Paeng : Duel
{
    public Mesh yongMesh; public GameObject hoModel; public Material yongMat, hoMat, stormMat, beamMat; Sasin sasin; bool nice_; float pw0, pw1; public int yongs; int shown;      // 상상 속 청룡
    public Material topMat; public Mesh[] parts; public Transform pan; public Sprite[] marks; readonly Dictionary<string, Mesh> mesh = new Dictionary<string, Mesh>();
    public PaengRule rule; public readonly int[] score = new int[2]; public readonly Paengi[] top = { new Paengi(0, 0, 0), new Paengi(1, 1, 1) }; readonly TopView[] view = new TopView[2]; readonly Transform[] gun = new Transform[2], cord = new Transform[2]; Ring ring; AudioSource hum0, hum1; public const int Goal = 3;

    protected override string[] Hello => new[] { "야, 팽이 있냐? 판도 있다. 붙자." }; protected override string[] Again => new[] { "또 붙게? 부품 갈고 와라.", "나 링 바꿔 끼웠다." };
    protected override void Start()
    {
        foreach (var m in parts) mesh[m.name] = m; ring = new Ring(stage, ringMat, (x, z) => { float r = Mathf.Sqrt(x * x + z * z); return PaengRule.High(Mathf.Min(r, PaengRule.R)); }); hum0 = Hum(); hum1 = Hum(); base.Start(); Lay();
    }
    AudioSource Hum() { var a = gameObject.AddComponent<AudioSource>(); a.loop = true; a.playOnAwake = false; a.spatialBlend = 0; a.volume = 0; const int R = 32000; var d = new float[R]; float lo = 0; var q = new System.Random(4); for (int i = 0; i < R; i++) { float t = i / (float)R; lo += ((float)q.NextDouble() * 2 - 1 - lo) * .12f; d[i] = (Mathf.Sin(t * 2 * Mathf.PI * 110) * .35f + Mathf.Sin(t * 2 * Mathf.PI * 220) * .22f + Mathf.Sin(t * 2 * Mathf.PI * 331) * .10f + lo * .8f * Mathf.Min(1, Mathf.Min(i, R - i) / 800f)) * (.8f + .2f * Mathf.Sin(t * 2 * Mathf.PI * 22)); } a.clip = AudioClip.Create("웅", R, 1, R, false); a.clip.SetData(d, 0); return a; }

    public GameObject Part(string n, Transform p) { var o = new GameObject(n); o.transform.SetParent(p, false); o.AddComponent<MeshFilter>().sharedMesh = mesh[n]; o.AddComponent<MeshRenderer>().sharedMaterial = topMat; return o; }

    // 쏘는 틀이랑 줄. 안 쓸 때는 바닥에 놓여 있음
    void Lay()
    {
        for (int w = 0; w < 2; w++)
        {
            if (gun[w]) Destroy(gun[w].gameObject); if (view[w]) Destroy(view[w].gameObject); var g = new GameObject("쏘는 틀").transform; g.SetParent(stage, false); g.localScale = new Vector3(1, 1, -1); Part("lun" + w, g); cord[w] = Part("cord", g).transform; cord[w].localPosition = Rack; gun[w] = g; Down(w, out var p, out var q); g.localPosition = p; g.localRotation = q; view[w] = TopView.Make(this, stage, top[w]); view[w].transform.localPosition = Spot(w); view[w].Still();
        }
        view[0].gameObject.SetActive(false); gun[0].gameObject.SetActive(on);
    }
    void Down(int w, out Vector3 p, out Quaternion q) { float s = w == 0 ? -1 : 1; p = new Vector3(s * .37f, .006f, .20f); q = Quaternion.Euler(0, w == 0 ? 205 : 25, 0); }
    static readonly Vector3 Rack = new Vector3(.0135f, .013f, -.045f);      // 다 꽂힌 줄 자리. 고리가 틀 바로 옆에 옴
    static Vector3 Spot(int w) => new Vector3(w == 0 ? -.285f : .285f, .002f, w == 0 ? 0 : -.10f);     // 다 끼운 팽이를 놓는 자리

    static readonly Acting.Pose Set_ = new Acting.Pose().Hip(0, -.290f, -.03f, 15).Back(6, 0, 0, 7, 0, 0).Head(-2).Hand(.12f, .42f, .34f, -.10f, .42f, .34f).Elbow(1.5f, 1.3f, .2f, .1f).Foot(.055f, 0, -.05f, -.055f, 0, .08f).Tip(8, 0, 16, -14),
        Rip = new Acting.Pose().Hip(.02f, -.275f, -.05f, 12, 18).Back(3, 10, -3, 3, 10, -3).Head(4, -10).Hand(.36f, .56f, -.12f, -.10f, .40f, .36f).Elbow(1.8f, 1.3f, .8f, .1f).Foot(.055f, 0, -.05f, -.055f, 0, .08f).Tip(12, 0, 22, -14),
        Peer = new Acting.Pose().Hip(0, -.300f, -.05f, 34).Back(24, 0, 0, 18, 0, 0).Head(-12).Hand(.150f, .420f, .200f, -.150f, .420f, .200f).Elbow(1.6f, 1.6f, .2f, .2f).Foot(.055f, 0, .015f, -.055f, 0, .015f).Tip(8, 8, 20, -20),
        Boot = new Acting.Pose().Hip(-.04f, -.10f, -.06f, 4, 0, 3).Back(4, 0, -3, 4, 0, -3).Head(4).Hand(.24f, .66f, .02f, -.24f, .66f, .02f).Elbow(1.7f, 1.7f).Foot(.03f, .07f, .30f, -.02f, 0, -.02f).Tip(-20, 0, 6, -10);
    static readonly Acting.Pose Wow = new Acting.Pose().Hip(0, -.300f, -.07f, -8).Back(-5, 0, 0, -5, 0, 0).Head(-4).Hand(.25f, .80f, .20f, -.25f, .80f, .20f).Elbow(1.5f, 1.5f, .3f, .3f).Foot(.07f, 0, .02f, -.07f, 0, .02f).Tip(10, 10, 24, -24);      // 청룡 보고 뒤로 넘어갈 듯
    protected override Acting.Pose Rest => Acting.Squat;

    bool near; Vector3 hot; int bench = -1;
    protected override void Keep()
    {
        if (fp || phase == "청룡") return; if (phase == "부품") { Dot(W(Spot(0)), .05f, .62f); for (int i = 0; i < 3; i++) Dot(W(Fan(i)), .05f, .62f); return; }
        if ((phase == "싸움" || phase == "수") && near) { foreach (var v in view) if (v) Dot(v.transform.position, .05f, .80f); return; }
        for (int i = 0; i < 4; i++) Add(W(new Vector3((i % 2 * 2 - 1) * .19f, 0, (i / 2 * 2 - 1) * .19f)), phase == "겨누기" ? .60f : .88f); if (phase != "싸움") { Who(0, phase == "쏘기"); Who(1, phase == "쏘기"); }
    }

    protected override IEnumerator Play()
    {
        while (true)
        {
            Eye(false); score[0] = score[1] = 0; if (hud.icons != marks) { icons = hud.icons; hud.icons = marks; } Marks(); Lay(); view[1].gameObject.SetActive(true); him.Go(Acting.Hips); me.Go(Acting.Watch); Look(W(Vector3.zero)); cam.To(new Vector3(0, .95f, -2.7f), new Vector3(0, .58f, 0), 36, 0); phase = "인사"; yield return new WaitForSeconds(.4f);
            if (!met) { Say(1, "규칙은 알지? 먼저 멈추면 1점, 밖으로 나가면 2점."); yield return new WaitForSeconds(2.2f); met = true; } yield return Build();
            while (score[0] < Goal && score[1] < Goal)
            {
                yield return Round(); if (score[0] >= Goal || score[1] >= Goal) break;
                phase = "사이"; talk.Hint("왼쪽 단추", "바로 쏘기", "Q", "부품 갈기"); bool armed = false; float t = 0; while (true) { t += Time.deltaTime; if (!Held) armed = true; if (armed && Click || Pad.Use) break; if (Pad.Again) { yield return Build(); break; } yield return null; } talk.Hint();
            }
            foxy = Mathf.Clamp(foxy + (score[0] >= Goal ? .14f : -.10f), .05f, .55f); yield return Finish(score[0] >= Goal ? 0 : 1); phase = "끝"; talk.Hint("E", "한 판 더", "Esc", "그만하기"); while (!Pad.Use) yield return null; talk.Hint(); me.Face(0); him.Face(0);
        }
    }
    void Marks() { for (int s = 0; s < 2; s++) { int w = s; hud.Set(s, Goal, w, i => new Color(1, 1, 1, i < score[w] ? 1 : .26f), 86); } }

    // ── 부품 끼우기 ── 밑에서부터 쌓음: 촉, 쇠, 날
    static Vector3 Fan(int i) => new Vector3(-.385f, .004f, (1 - i) * .105f);
    IEnumerator Build()
    {
        phase = "부품"; var t = new Paengi(top[0].ring, top[0].disk, top[0].tip); view[0].gameObject.SetActive(false); gun[0].gameObject.SetActive(true); Down(0, out var gp, out var gq); gun[0].localPosition = gp; gun[0].localRotation = gq; me.Go(Acting.Lean, 2.6f, .8f); him.Go(Acting.Squat); him.Face(0); step[0] = -.02f; Eye(true); cam.To(new Vector3(-.60f, .36f, 0), new Vector3(-.325f, .0f, 0), 50, .7f, .10f); var tip = new Vector3(-.45f, .14f, -.12f); var done = new List<GameObject>(); var pile = Spot(0); float[] up = { -.021f, -.0285f, -.034f };
        string[] pre = { "bs", "dk", "rg" }; string[][] name = { Paengi.Tips, Paengi.Disks, Paengi.Rings }, say = { Paengi.TipSay, Paengi.DiskSay, Paengi.RingSay }; string[] what = { "촉 고르기", "쇠 고르기", "날 고르기" }; yield return new WaitForSeconds(.35f);
        for (int k = 0; k < 3; k++)
        {
            var o = new GameObject[3]; float low = k == 0 ? 0 : k == 1 ? -.0205f : -.028f; for (int i = 0; i < 3; i++) { o[i] = Part(pre[k] + i, stage); StartCoroutine(Fly(o[i].transform, new Vector3(-.75f, .10f, -.10f), Fan(i) + Vector3.up * low, .26f, .06f)); Snd("click", .3f, 1.2f + .1f * i); yield return new WaitForSeconds(.06f); }
            yield return new WaitForSeconds(.24f); talk.Hint("마우스", what[k], "왼쪽 단추", "끼우기"); int[] now = { t.tip, t.disk, t.ring }; me.grip++; me.reach = me.Palm; int kk = k;
            yield return Pick(3, now[k], .13f, (at, dt) =>
            {
                for (int i = 0; i < 3; i++) { var q = o[i].transform; q.localPosition = Vector3.Lerp(q.localPosition, Fan(i) + Vector3.up * (low + (i == at ? .030f : 0)), 1 - Mathf.Exp(-14 * dt)); q.localRotation = Quaternion.Slerp(q.localRotation, i == at ? Quaternion.Euler(-24, Time.time * 60 % 360, 0) : Quaternion.identity, 1 - Mathf.Exp(-10 * dt)); }
                me.reach = Vector3.Lerp(me.reach, W(Fan(at) + new Vector3(-.045f, .085f, .012f)), 1 - Mathf.Exp(-10 * dt)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 3.5f); tip = Vector3.Lerp(tip, o[at].transform.localPosition + new Vector3(-.012f, .030f - low, -.004f), 1 - Mathf.Exp(-13 * dt)); Tip(tip); me.See(o[at].transform.position); him.See(o[at].transform.position); cam.Focus(Fan(at));
            }, at => hud.Tag(name[kk][at], say[kk][at]));
            int c = picked; if (k == 0) t.tip = c; else if (k == 1) t.disk = c; else t.ring = c; var hand = o[c].transform; for (int i = 0; i < 3; i++) if (i != c) StartCoroutine(Gone(o[i], new Vector3(-.75f, .06f, -.10f)));
            var from = hand.localPosition; var fr = hand.localRotation; for (float x = 0; x < .24f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .24f); hand.localPosition = Vector3.Lerp(from, pile, u) + Vector3.up * .06f * 4 * u * (1 - u); hand.localRotation = Quaternion.Slerp(fr, Quaternion.identity, u); me.reach = W(hand.localPosition + new Vector3(-.03f, .075f, 0)); me.reachW = 1; tip = hand.localPosition + new Vector3(-.012f, .030f - low, -.004f); Tip(tip); yield return null; }
            hand.localPosition = pile; hand.localRotation = Quaternion.identity; Snd(k == 1 ? "coin" : "click", .8f, k == 1 ? .8f : 1); if (k > 0) { cam.Punch(.5f); puffs.Dust(new Vector2(pile.x, pile.z), .1f, 3); } done.Add(o[c]);
            for (float x = 0; x < .12f; x += Time.deltaTime) { float q = 1 + .16f * Mathf.Sin(x / .12f * Mathf.PI); foreach (var g in done) g.transform.localScale = new Vector3(q, 2 - q, q); yield return null; } foreach (var g in done) g.transform.localScale = Vector3.one;
        }
        foreach (var g in done) Destroy(g); top[0] = t; view[0].gameObject.SetActive(true); view[0].Set(t); view[0].transform.localPosition = pile; view[0].transform.localRotation = Quaternion.identity; view[0].Still(); talk.Hint(); hud.Tag(Paengi.Rings[t.ring] + " 팽이", Paengi.Disks[t.disk] + " · " + Paengi.Tips[t.tip]); Snd("ting", .4f); me.Face(2); yield return new WaitForSeconds(.7f); hud.Tag(); me.Face(0); son.Hide(); StartCoroutine(Let(me));
        // 덕배도 가끔 갈아 끼움
        if (Random.value < .6f || score[0] + score[1] == 0 || top[1].ring == top[0].ring) { top[1] = new Paengi((top[0].ring + Random.Range(1, 3)) % 3, Random.Range(0, 3), Random.Range(0, 3)); view[1].Set(top[1]); view[1].Still(); Snd("click", .4f, .9f); }
    }
    void Tip(Vector3 p) { son.bend = 6; son.Put(W(p), Wd(new Vector2(1, .2f)), Son.Pinch, -18, 20, Son.Pinch); }
    IEnumerator Fly(Transform t, Vector3 a, Vector3 b, float sec, float high) { for (float x = 0; x < sec; x += Time.deltaTime) { if (!t) yield break; float u = 1 - Mathf.Pow(1 - x / sec, 3); t.localPosition = Vector3.Lerp(a, b, u) + Vector3.up * high * 4 * u * (1 - u); yield return null; } if (t) t.localPosition = b; }
    IEnumerator Gone(GameObject o, Vector3 to) { yield return Fly(o.transform, o.transform.localPosition, to, .26f, .05f); Destroy(o); }

    // ── 한 번 붙기 ──
    [HideInInspector] public Vector2 aim; [HideInInspector] public float go = -9, pulled; [HideInInspector] public string last = "";
    IEnumerator Round()
    {
        rule = new PaengRule((uint)Random.Range(1, int.MaxValue)); near = false; float gone0 = 0, gone1 = 0; bool again = true; nice_ = false; Eye(true);
        while (again)
        {
            // 팽이를 틀에 걸고 판 위로 듦
            phase = "겨누기"; again = false; me.Face(5); him.Face(5); me.Go(Set_, 3); him.Go(Set_, 2.8f); step[0] = step[1] = .160f; cam.To(new Vector3(-.50f, .60f, 0), new Vector3(.0f, .10f, 0), 52, .6f, .10f); StartCoroutine(Hook(0)); StartCoroutine(Hook(1)); aim = new Vector2(-.10f, -.03f); var his = new Vector2(Random.Range(.075f, .13f), Random.Range(-.05f, .06f)); talk.Hint("마우스", "쏠 자리 겨누기", "왼쪽 단추", "준비"); bool armed = false; yield return new WaitForSeconds(.45f);
            while (true) { float dt = Time.deltaTime; var mv = Pad.Aim(dt); aim += Slide2(aim, .02f, mv); aim = new Vector2(Mathf.Clamp(aim.x, -.140f, -.05f), aim.y); aim = Vector2.ClampMagnitude(aim, .145f); Aim(0, aim, 0); Aim(1, his, 0); ring.Set(aim, .034f, new Color(1, 1, 1, .85f)); Look(W(new Vector3(aim.x, 0, aim.y))); cam.Focus(new Vector3(aim.x, .03f, aim.y)); if (!Held) armed = true; if (armed && Click) break; yield return null; }
            // 구호. 쏴 소리에 맞춰 확 당김
            phase = "쏘기"; ring.Hide(); talk.Hint("왼쪽 단추", "누르고 있다가", "마우스", "쏴 하면 내 쪽으로 확 당기기"); cam.To(new Vector3(-.50f, .56f, 0), new Vector3(.05f, .19f, 0), 54, .5f, .10f); float side = 0, sum = 0; float beat = .62f, t = -3 * beat, p0 = 0, a0 = -9, need = .15f; go = -9; pulled = 0; int said = 0; bool space = false, fired = false, foul = false; float hisAt = Random.Range(-.02f, .16f), hisP = Random.Range(.45f, .92f), hp = 0; string[] cry = { "셋!", "둘!", "하나!", "쏴!" };
            while (true)
            {
                float dt = Time.deltaTime; t += dt; int s = Mathf.Clamp((int)((t + 3 * beat) / beat) + 1, 0, 4); if (s > said) { said = s; hud.Big(cry[s - 1], s == 4 ? .7f : .38f, s == 4 ? Gold : Cream); Voice.Say(mouth1, cry[s - 1], .94f); Voice.Say(mouth0, cry[s - 1], 1.10f); Snd(s == 4 ? "ttakbig" : "tok", s == 4 ? .5f : .6f); cam.Shake(s == 4 ? .35f : .12f); me.Face(s == 4 ? 6 : 5); him.Face(s == 4 ? 6 : 5); }
                if (!fired) { if (Pad.Tap) space = true; var st = Pad.Stroke(); float d = space ? dt * 1.35f : Held && (t > -beat * 2.4f) ? Mathf.Max(0, -st.y) * 1.15f : 0; if (d > 0 && !space) { side += st.x; sum -= st.y; } bool yank = space || d > Mathf.Max(.0008f, .45f * dt); if (yank || p0 > 0) { if (p0 <= 0 && yank) { a0 = t; Snd("zip", .7f); } p0 += d; if (!space && t - a0 > .10f && d < .0006f) p0 = Mathf.MoveTowards(p0, 0, dt * .25f); } pulled = Mathf.Clamp01(p0 / need); }
                Aim(0, aim, pulled); Aim(1, his, hp); me.Go(pulled > .15f ? Rip : Set_, pulled > .15f ? 6 : 3, .75f); if (t > hisAt) { if (hp <= 0) Snd("zip", .45f, .9f); hp = Mathf.Min(1, hp + dt / .13f); him.Go(Rip, 6, .75f); }
                if (!fired && pulled >= 1) { fired = true; go = t; if (a0 < -.16f) { foul = true; break; } float fast = Mathf.InverseLerp(.42f, .09f, t - a0), late = Mathf.Max(0, a0), off = Mathf.Abs(a0); float pw = space ? Mathf.Clamp01(1 - Mathf.Max(0, off - .05f) * 2.2f) : Mathf.Clamp01(.40f + .60f * fast - Mathf.Max(0, off - .10f) * .9f); float slant = space ? 0 : Mathf.Atan2(side, Mathf.Max(.001f, sum)) * Mathf.Rad2Deg, skew = Mathf.Clamp01((Mathf.Abs(slant) - 7) / 28); pw *= 1 - .40f * skew; var at = Vector2.ClampMagnitude(aim + new Vector2(0, -Mathf.Sign(slant) * skew * .05f), .150f); string ta = pw > .86f ? "제대로 걸림" : fast < .35f ? "줄을 살살 당김" : late > .16f ? "늦게 당김" : pw < .5f ? "힘이 빠짐" : "잘 걸림", tb = skew > .15f ? "줄이 비스듬히 뽑혀서 팽이가 기울음" : off > .10f && a0 < 0 ? "조금 빨리 당김" : "줄이 똑바로 뽑힘"; nice_ = pw > .86f; pw0 = pw; pw1 = hisP; if (!nice_) StartCoroutine(After(.5f, () => { hud.Tag(ta, tb); StartCoroutine(After(1.4f, () => hud.Tag())); })); Shot(0, at, pw, late); gone0 = .001f; last = $"세기 {pw:0.00}, 당긴 때 {a0:0.00}, 걸린 시간 {t - a0:0.00}, 비스듬한 각도 {slant:0}"; if (nice_) Snd("ting", .5f); Rumble(pw, .12f); cam.Shake(.4f + .4f * pw); }
                if (gone1 <= 0 && hp >= 1) { gone1 = .001f; Shot(1, his, hisP, Mathf.Max(0, hisAt)); }
                if (gone0 > 0 || gone1 > 0) Run(dt); if (gone0 > 0 && gone1 > 0) break;
                // 안 당기면 1.6초 뒤에 저절로 툭 떨어짐
                if (!fired && t > 1.6f) { fired = true; go = t; Snd("zip", .4f, .7f); Shot(0, aim, .05f, 0); gone0 = .001f; last = "안 당김"; } yield return null;
            }
            if (foul) { hud.Big("너무 빨랐다!", 1.0f, Pale); Snd("lose", .3f, 1.3f); him.Face(5); Say(1, "야, 쏴 하면 쏴야지. 다시.", "먼저 쏘는 게 어딨냐. 다시 해."); me.Face(3); rule = new PaengRule((uint)Random.Range(1, int.MaxValue)); gone0 = gone1 = 0; yield return new WaitForSeconds(1.2f); again = true; }
        }
        talk.Hint(); if (nice_) yield return Dragon(); yield return Battle();
    }

    // ── 상상 ── 제대로 당기면 청룡이 솟고, 덕배도 지기 싫어서 백호를 부름. 그동안 싸움 계산은 멈춰 있고 결과도 안 바꿈. 두 번째부터는 짧게, 누르면 빨리 넘김
    IEnumerator Dragon()
    {
        while (drop[0] > 0 || drop[1] > 0) { Run(Time.deltaTime); yield return null; }
        phase = "청룡"; yongs++; if (!sasin) sasin = Sasin.Make(stage, yongMesh, yongMat, hoModel, hoMat, stormMat, beamMat, puffMat, cam.GetComponent<Camera>()); bool full = shown++ == 0; float speed = 1, t0 = Real.Now; Vector3 a = view[0].transform.localPosition + Vector3.up * .03f, b = view[1].transform.localPosition + Vector3.up * .03f; if (rule.s[1].gone || rule.s[1].dead) b = new Vector3(.11f, .04f, 0); sasin.clash = Mathf.Clamp((pw0 - pw1) * 2.2f, -1, 1); cam.clear = true; hud.Dim(true); Color bl = new Color32(150, 226, 255, 255), gd = new Color32(255, 206, 110, 255);
        void Shot_(Vector3 p, Vector3 l, float fov) { cam.Cut(); cam.To(p, l, fov, 0, .25f); }
        yield return sasin.Fight(a, b, full, () => { if (Click && Real.Now - t0 > .4f) speed = 3.2f; return speed; }, c =>
        {
            switch (c)
            {
                case Sasin.Cue.Dragon: Eye(false); Shot_(new Vector3(.34f, .12f, -.80f), new Vector3(-.12f, .34f, -.02f), 58); cam.To(new Vector3(.46f, .46f, -.98f), new Vector3(-.14f, .84f, -.06f), 54, 1.0f, .25f); hud.Big("가라, 청룡!", .72f, bl); Voice.Say(mouth0, "가라, 청룡!", 1.12f, .5f); Snd("gust", 1, .7f); Snd("thunder", .7f); cam.Shake(.6f); me.Go(Cry, 6, .9f); me.Face(6); him.Go(Wow, 4, .8f); him.Face(3); step[0] = step[1] = 0; puffs.Spark(a, Vector3.up, 26); Rumble(.6f, .4f); break;
                case Sasin.Cue.DragonRoar: cam.Punch(2.6f); cam.Shake(1); Snd("roar", 1, .82f); Rumble(1, .6f); break;
                case Sasin.Cue.Tiger: Shot_(new Vector3(-.70f, .14f, -.92f), new Vector3(.20f, .44f, -.02f), 58); cam.To(new Vector3(-.66f, .30f, -1.04f), new Vector3(.16f, .82f, -.06f), 54, 1.0f, .25f); hud.Big("나와라, 백호!", .62f, gd); Voice.Say(mouth1, "나와라, 백호!", .94f, .5f); Snd("gust", 1, .8f); Snd("thunder", .7f, 1.1f); cam.Shake(.6f); him.Go(Cry, 8, .9f); him.Face(6); puffs.Spark(b, Vector3.up, 26); Rumble(.6f, .4f); break;
                case Sasin.Cue.TigerRoar: cam.Punch(2.6f); cam.Shake(1); Snd("roar", 1, 1.12f); Rumble(1, .6f); break;
                case Sasin.Cue.Face: Eye(false); Shot_(new Vector3(-.06f, .24f, -2.40f), new Vector3(.04f, .78f, 0), 56); cam.To(new Vector3(.08f, .26f, -2.22f), new Vector3(.04f, .80f, 0), 55, 1.1f, .2f); Snd("ttakbig", .8f, .8f); Snd("thunder", .6f, .9f); me.Go(Cry, 8, .9f); him.Go(Cry, 8, .9f); me.Face(6); him.Face(6); step[0] = step[1] = 0; hud.Big(full ? "붙어라!" : "가라, 청룡!", .8f, full ? Cream : bl); if (!full) Voice.Say(mouth0, "가라, 청룡!", 1.12f, .5f); break;
                case Sasin.Cue.Charge: cam.To(new Vector3(.08f, .52f, -1.80f), new Vector3(.06f, .92f, 0), 58, .42f, .1f); Snd("gust", 1, 1.25f); Voice.Say(mouth0, "으아아!", 1.15f, .5f); Voice.Say(mouth1, "이야아!", .92f, .5f); break;
                case Sasin.Cue.Hit: cam.Punch(3); Snd("ttakbig", 1, .7f); Snd("clang", 1, .7f); Snd("thunder", 1, .8f); Rumble(1, .5f); break;
                case Sasin.Cue.Push: cam.Shake(1.2f); cam.To(new Vector3(-.14f, .60f, -1.42f), new Vector3(.06f + sasin.clash * .10f, .96f, 0), 54, 1.1f, .1f); Snd("roar", .8f, sasin.clash >= 0 ? .85f : 1.15f); break;
                case Sasin.Cue.Back: cam.Shake(1); cam.Punch(2); Snd("ttakbig", .9f); Snd("gust", 1, .9f); cam.To(new Vector3(-.34f, .60f, -.95f), new Vector3(0, .10f, 0), 52, .55f, .1f); break;
                default: cam.Shake(.7f); Snd("ttakbig", .7f, 1.2f); puffs.Spark(a, Vector3.up, 22); puffs.Spark(b, Vector3.up, 22); StartCoroutine(Flash(new Vector2(a.x, a.z), 1)); Rumble(1, .2f); break;
            }
        }, dt =>
        {
            for (int w = 0; w < 2; w++) { var s = rule.s[w]; if (s.live || !s.gone && !s.dead) { s.angle += 4000 * Real.Dt; view[w].Follow(s, 0); } } me.reachW = me.reachW2 = him.reachW = him.reachW2 = 0; sasin.Him = him.transform.position; sasin.Me = me.transform.position; him.See(sasin.ho.body.enabled && !sasin.yong.body.enabled ? cam.transform.position : sasin.yong.Head); me.See(sasin.yong.body.enabled ? sasin.ho.body.enabled ? sasin.ho.Head : cam.transform.position : sasin.ho.Head);
        });
        cam.clear = false; hud.Dim(false); Eye(true); me.Go(Peer, 3, .8f); him.Go(Peer, 2.4f, .8f); me.Face(5); him.Face(5); if (yongs == 1) Say(1, "내 백호가 이겼다!", "청룡 좀 치네?"); else if (Random.value < .5f) Say(1, "내 백호가 이겼어!", "같이 멈췄잖아!", "용이 뭐 그렇게 세냐!");
    }
    static readonly Acting.Pose Cry = new Acting.Pose().Hip(0, -.26f, .02f, 10).Back(6, 0, 0, 4, 0, 0).Head(-4).Hand(.16f, .60f, .60f, -.30f, .50f, .06f).Elbow(1.5f, 1.5f, .3f, .3f).Foot(.13f, 0, .10f, -.13f, 0, -.06f).Tip(6, 6, 20, -20);      // 팔 뻗고 소리침

    // 틀을 집어 팽이를 끼우고 판 위로
    readonly float[] lift = new float[2]; readonly bool[] loaded = new bool[2]; readonly Vector3[] gp0 = new Vector3[2]; readonly Quaternion[] gq0 = new Quaternion[2];
    IEnumerator Hook(int w) { loaded[w] = true; lift[w] = 0; gp0[w] = gun[w].localPosition; gq0[w] = gun[w].localRotation; view[w].Still(); view[w].gameObject.SetActive(true); Snd("click", w == 0 ? .7f : .4f, w == 0 ? 1 : .85f); for (float x = 0; x < .4f; x += Time.deltaTime) { lift[w] = x / .4f; yield return null; } lift[w] = 1; }
    void Aim(int w, Vector2 at, float pull)
    {
        var b = Body(w); float s = w == 0 ? -1 : 1, u = Mathf.SmoothStep(0, 1, lift[w]); var hold = new Vector3(at.x, .300f + .008f * Mathf.Sin(Time.time * 2 + w), at.y); var rot = Quaternion.Euler(0, w == 0 ? 255 : 0, 0) * Quaternion.Euler(0, 0, 4 - 6 * pull);
        var g = gun[w]; g.localPosition = Vector3.Lerp(gp0[w], hold, u); g.localRotation = Quaternion.Slerp(gq0[w], rot, u); cord[w].localPosition = Rack + new Vector3(0, 0, -.20f * pull); if (loaded[w]) { view[w].transform.localPosition = Vector3.Lerp(view[w].transform.localPosition, g.localPosition + Vector3.down * .052f, u); view[w].transform.localRotation = Quaternion.Slerp(view[w].transform.localRotation, Quaternion.Euler(0, 0, 4 - 6 * pull), u); }
        // 왼손은 손잡이, 오른손은 줄 고리
        b.reach2 = g.TransformPoint(new Vector3(.066f, .030f, .004f)); b.reachW2 = u; b.reach = g.TransformPoint(Rack + new Vector3(0, .028f, -.018f - .20f * pull)); b.reachW = u; b.grip++; if (w == 0 && fp) Hold(new Vector3(-.10f, -.16f, 0) * (1 - u) + (pull > .02f && pull < 1 ? (Vector3)Random.insideUnitCircle * .0015f : Vector3.zero));
    }
    // 왼손은 손잡이를 감아쥐고, 오른손은 줄 고리를 쥠
    void Hold(Vector3 more)
    {
        var g = gun[0]; var m = stage.TransformDirection(more); var pullTo = stage.TransformDirection(new Vector3(-.97f, 0, -.26f)); var grip = stage.TransformDirection(new Vector3(-.26f, 0, .97f)); left.bend = 10; left.Palm(g.TransformPoint(new Vector3(.066f, .020f, .004f)) + grip * .022f + m, (-pullTo - grip * .35f + Vector3.up * .10f).normalized, (grip + Vector3.up * .55f).normalized, Son.Grab);
        son.bend = 8; son.Palm(g.TransformPoint(new Vector3(cord[0].localPosition.x, .026f, cord[0].localPosition.z - .030f)) + Vector3.up * .012f + m, (-pullTo + Vector3.down * .20f).normalized, Vector3.up, Son.Fist);
    }
    public float Slip(int w) => Mathf.Max(Body(w).Lack[0], Body(w).Lack[1]);      // 시험용. 손이 틀에서 얼마나 떨어졌나
    void Shot(int w, Vector2 at, float power, float late) { loaded[w] = false; rule.Shoot(w, top[w], at, power, rule.t + Fall, new Vector2(w == 0 ? 1 : -1, 0) * .5f); drop[w] = Fall; StartCoroutine(Off(w)); }
    readonly float[] drop = new float[2]; const float Fall = .18f;
    IEnumerator Off(int w) { if (w == 0 && fp) { yield return new WaitForSeconds(.12f); for (float x = 0; x < .23f; x += Time.deltaTime) { float u = x / .23f; Hold(new Vector3(-.16f, -.20f, 0) * u * u); yield return null; } son.Hide(); left.Hide(); } else yield return new WaitForSeconds(.35f); var b = Body(w); StartCoroutine(Let(b, .3f)); Down(w, out var p, out var q); var a = gun[w].localPosition; var r = gun[w].localRotation; for (float x = 0; x < .3f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .3f); gun[w].localPosition = Vector3.Lerp(a, p, u); gun[w].localRotation = Quaternion.Slerp(r, q, u); cord[w].localPosition = Vector3.Lerp(cord[w].localPosition, Rack, u); yield return null; } gun[w].localPosition = p; gun[w].localRotation = q; cord[w].localPosition = Rack; Snd("tok", .3f, 1.3f); if (phase != "청룡") { b.Go(Peer, 2.4f, .8f); b.Face(3); } }

    // 계산을 화면 시간만큼 돌리고 그대로 그림
    float debt, slowT; int bumpAt; public int bumps; public float biggest;
    void Run(float dt)
    {
        debt += dt; while (debt >= PaengRule.Step) { debt -= PaengRule.Step; if (!rule.Over) rule.Tick(); }
        for (int w = 0; w < 2; w++) { var s = rule.s[w]; if (s.top == null || s.gone || loaded[w]) continue; if (drop[w] > 0) { drop[w] = Mathf.Max(0, drop[w] - dt); if (drop[w] <= 0) { Snd("clack", .7f, 1.1f); puffs.Bits(s.p, 3); } } float k = drop[w] / Fall; view[w].Follow(s, .237f * k * (2 - k)); }
        for (; bumpAt < rule.bumps.Count; bumpAt++) Hit(rule.bumps[bumpAt]);
    }
    float hush; int edge;
    void Hit(PaengRule.Bump b)
    {
        var at = new Vector3(b.at.x, PaengRule.High(b.at.magnitude) + .034f, b.at.y); var way = new Vector3(b.way.x, .3f, b.way.y); if (b.rim) { if (Time.time > hush) { hush = Time.time + .07f; Snd("clack", .25f + .5f * b.power, Random.Range(.8f, 1.1f)); if (b.power > .4f) { Snd("scrape", .3f); puffs.Spark(at, way, 3); } } return; }
        bumps++; biggest = Mathf.Max(biggest, b.power); Snd("clang", .30f + .70f * b.power, Random.Range(.88f, 1.12f) * (1.15f - .25f * b.power)); puffs.Spark(at, way, (int)(4 + 20 * b.power)); puffs.Spark(at, -way, (int)(3 + 12 * b.power)); cam.Shake(.10f + .45f * b.power); if (b.power > .45f) { cam.Punch(1.6f * b.power); Rumble(b.power, .1f); } hot = at;
        if (b.power > .62f && slowT <= -.9f) { slowT = .26f + .20f * b.power; Snd("ttakbig", .5f); StartCoroutine(Flash(b.at, b.power)); foreach (var a in new[] { me, him }) { a.Kick(3, -30); a.Face(3); } if (Random.value < .5f) Say(Random.Range(0, 2), "우와!", "으악!", "박았다!", "불꽃 튄다!"); }
    }
    IEnumerator Flash(Vector2 at, float k) { for (float t = 0; t < .18f; t += Real.Dt) { float u = t / .18f; ring.Set(at, Mathf.Lerp(.03f, .07f + .07f * k, 1 - (1 - u) * (1 - u)), new Color(1, .95f, .7f, .9f * (1 - u))); yield return null; } ring.Hide(); }

    // ── 싸움 ── 덕배가 딴 데 볼 때 R로 판을 툭 찰 수 있음
    bool away; float awayT; public int kicks; [HideInInspector] public bool caught;
    IEnumerator Battle()
    {
        phase = "싸움"; near = true; slowT = -1; bumpAt = Mathf.Min(bumpAt, rule.bumps.Count); hum0.Play(); hum1.Play(); cam.To(new Vector3(-.37f, .37f, 0), new Vector3(.025f, .01f, 0), 44, .8f, .15f); step[0] = step[1] = .05f; away = false; awayT = Random.Range(3.5f, 6); float talkT = 2.4f, t = 0; caught = false; bool closeCall = false; clashes = 0; clashT = 1.1f; int seen = rule.bumps.Count;
        while (!rule.Over)
        {
            float dt = Time.deltaTime, ut = Real.Dt; t += dt; slowT -= ut; bool dying = rule.s.Any(s => s.live && s.w < .13f); float want = slowT > 0 ? .16f : dying ? .55f : 1; pace = Mathf.MoveTowards(pace, want, ut * (want < pace ? 14 : 4)); Run(dt);
            var c = (rule.s[0].p + rule.s[1].p) / 2; cam.Focus(new Vector3(c.x, .04f, c.y)); hud.Bar(0, rule.s[0].w / top[0].Spin); hud.Bar(1, rule.s[1].w / top[1].Spin); Buzz(hum0, 0); Buzz(hum1, 1); me.See(view[0].transform.position); if (!away) him.See(view[1].transform.position);
            // 세게 맞부딪히면 시간이 느려지고, 둘이 한꺼번에 수를 냄
            clashT -= dt; if (rule.bumps.Count > seen) { bool big = false; for (; seen < rule.bumps.Count; seen++) big |= !rule.bumps[seen].rim && rule.bumps[seen].power > .16f; if (big && clashT <= 0 && clashes < 4 && !rule.Over && rule.s.All(q => q.live && q.w > .16f)) { yield return Clash(); seen = rule.bumps.Count; } }
            if (!closeCall && dying) { closeCall = true; me.Face(3); him.Face(3); Say(rule.s[0].w < rule.s[1].w ? 0 : 1, "버텨라, 버텨!", "안 돼, 조금만 더!", "돌아라, 돌아!"); }
            talkT -= dt; if (talkT < 0) { talkT = Random.Range(2.6f, 4.2f); int who = Random.Range(0, 2); if (!Talking(0) && !Talking(1)) Say(who, "가라!", "박아, 박아!", "밀어 버려!", "그렇지!", "돌아, 계속 돌아!"); me.Kick(1, -.4f); }
            // 몰래 차기
            awayT -= dt; if (awayT < 0) { away = !away; awayT = away ? Random.Range(1.6f, 2.4f) : Random.Range(3.5f, 6); if (away) { him.See(W(new Vector3(1.5f, .8f, 1.8f))); him.Go(Acting.Hips, 2.4f); Say(1, "어, 저거 새로 나온 거네?", "아저씨 뭐 하시지?", "저 형 간다."); } else him.Go(Peer, 2.4f, .8f); }
            talk.Hint("R", away ? "판 툭 차기 (지금 안 본다)" : "판 툭 차기"); if (Pad.Sneak && t > .8f && kickT <= 0) { yield return Kick(); if (caught) break; } kickT -= dt; yield return null;
        }
        hud.Bar(0, -1); hud.Bar(1, -1); talk.Hint(); if (caught) yield return Busted(); else yield return Settle(); StartCoroutine(Quiet());
    }
    // ── 수 싸움 ── 위로 휙은 들이받기, 아래로 휙은 버티기, 옆으로 휙은 흘리기. 들이받기는 버티는 걸 밀어내고, 버티기는 흘리는 걸 막고, 흘리기는 들이받는 걸 헛돌게 함
    // 덕배는 얼굴에 티가 남. 지고 나면 가끔 딴 얼굴을 함
    public static readonly string[] Su = { "들이받기", "버티기", "흘리기" }; [HideInInspector] public int clashes, tell = -1, mine_ = -1, his_ = -1, bluff; public int wins; float clashT; readonly Hwik[] way = { new Hwik(), new Hwik(), new Hwik(), new Hwik() }; static readonly Vector2[] Dir = { Vector2.up, Vector2.down, Vector2.left, Vector2.right }; public static float foxy = .10f;
    IEnumerator Clash()
    {
        clashes++; phase = "수"; mine_ = -1; his_ = Random.Range(0, 3); tell = Random.value < foxy ? (his_ + Random.Range(1, 3)) % 3 : his_; foreach (var h in way) h.Clear(); hud.Big("지금!", .5f, Gold); Snd("simjang", .5f, 1.5f); Snd("stretch", .3f, .6f); him.Face(tell == 0 ? 6 : tell == 1 ? 5 : 3); him.Go(tell == 0 ? Peer : tell == 1 ? Acting.Hips : Wow, 7, .5f); Say(1, tell == 0 ? new[] { "박는다!", "부딪혀!" } : tell == 1 ? new[] { "안 비켜!", "으읏!" } : new[] { "어어, 온다!", "피해, 피해!" });
        talk.Hint("위로 휙", "들이받기", "아래로 휙", "버티기", "옆으로 휙", "흘리기"); cam.Punch(1.2f); float x = 0; const float Wait = 1.5f; while (x < Wait && mine_ < 0) { float ut = Real.Dt; x += ut; pace = Mathf.MoveTowards(pace, .035f, ut * 12); Run(Time.deltaTime); var c0 = (rule.s[0].p + rule.s[1].p) / 2; cam.Focus(new Vector3(c0.x, .04f, c0.y)); var d = Pad.Stroke(); for (int i = 0; i < 4; i++) if (way[i].Step(d, Dir[i], ut) && x > .10f) mine_ = Mathf.Min(i, 2); hud.Bar(0, rule.s[0].w / top[0].Spin); hud.Bar(1, rule.s[1].w / top[1].Spin); yield return null; }
        talk.Hint(); int r = mine_ < 0 ? -1 : mine_ == his_ ? 0 : (mine_ + 1) % 3 == his_ ? 1 : -1; var a = rule.s[0]; var b = rule.s[1]; var n = (b.p - a.p).sqrMagnitude > 1e-6f ? (b.p - a.p).normalized : Vector2.right; var side = new Vector2(-n.y, n.x) * (Random.value < .5f ? 1 : -1); var at = new Vector3((a.p.x + b.p.x) / 2, .05f, (a.p.y + b.p.y) / 2);
        // 낸 수가 팽이 움직임으로 보임
        void Go(PaengRule.S q, int k, Vector2 to, float good) { if (k == 0) q.v = to * (.55f + .35f * good); else if (k == 1) q.v *= .15f; else q.v = side * (q == a ? 1 : -1) * .45f - to * .15f; } Go(a, mine_ < 0 ? 1 : mine_, n, r > 0 ? 1 : 0); Go(b, his_, -n, r < 0 ? 1 : 0); void Hurt(PaengRule.S q, float w, Vector2 to) { q.w = Mathf.Max(.10f, q.w - w); q.v = to; }
        float quick = mine_ < 0 ? 0 : 1 - x / Wait; if (r > 0) { wins++; Hurt(b, .11f + .05f * quick, n * (.75f + .25f * quick)); a.w = Mathf.Min(a.w + .02f, 1); } else if (r < 0) Hurt(a, mine_ < 0 ? .08f : .12f, -n * .75f); else { a.w -= .035f; b.w -= .035f; }
        last = $"수 싸움 나 {(mine_ < 0 ? "못 냄" : Su[mine_])}, 덕배 {Su[his_]}{(tell != his_ ? "(속임)" : "")} -> {(r > 0 ? "이김" : r < 0 ? "밀림" : "비김")} {x:0.00}초"; hud.Big(mine_ < 0 ? "늦었다!" : Su[mine_] + (r > 0 ? "!" : r == 0 ? "..." : ""), .7f, r > 0 ? Gold : Pale); Snd(r == 0 ? "clang" : "ttakbig", 1, r > 0 ? 1.15f : .85f); puffs.Spark(at, Vector3.up, r == 0 ? 14 : 34); StartCoroutine(Flash(new Vector2(at.x, at.z), r == 0 ? .4f : 1)); cam.Shake(r == 0 ? .3f : .7f); Rumble(r == 0 ? .4f : 1, .18f); me.Kick(1, r < 0 ? .5f : -.5f); him.Kick(1, r > 0 ? .5f : -.5f); him.Face(r > 0 ? 4 : r < 0 ? 2 : 5); me.Face(r > 0 ? 6 : r < 0 ? 3 : 5);
        for (x = 0; x < .42f; x += Real.Dt) { pace = Mathf.MoveTowards(pace, x < .10f ? .02f : .22f, Real.Dt * 14); Run(Time.deltaTime); yield return null; } if (r != 0) Say(r > 0 ? 1 : 0, r > 0 ? new[] { "어, 어, 야!", "아 그걸 읽냐." } : new[] { "으악, 밀린다!", "아, 잘못 냈다." }); him.Go(Peer, 2.4f, .8f); him.Face(0); me.Face(0); clashT = 1.7f; phase = "싸움"; tell = -1;
    }
    float kickT;
    void Buzz(AudioSource a, int i) { var s = rule.s[i]; float k = s.live ? Mathf.Clamp01(s.w) : 0; a.volume = Mathf.MoveTowards(a.volume, .16f * k, Real.Dt * 2); a.pitch = Mathf.Max(.1f, (.55f + 1.25f * k) * (1 + .05f * i) * Mathf.Lerp(.6f, 1, pace)); }
    IEnumerator Quiet() { while (hum0.volume > .001f || hum1.volume > .001f) { hum0.volume = Mathf.MoveTowards(hum0.volume, 0, Time.deltaTime); hum1.volume = Mathf.MoveTowards(hum1.volume, 0, Time.deltaTime); yield return null; } hum0.Stop(); hum1.Stop(); }

    IEnumerator Kick()
    {
        kickT = 1.2f; kicks++; me.Go(Boot, 6, .8f); me.Face(5); bool seen = !away; for (float x = 0; x < .13f; x += Time.deltaTime) { Run(Time.deltaTime); yield return null; }
        var d = rule.s[1].p.sqrMagnitude > 1e-4f ? rule.s[1].p.normalized : Vector2.right; rule.Nudge((d * .8f + Vector2.right * .5f).normalized * .62f); Snd("kick", .6f, 1.2f); Snd("clack", .7f, .7f); cam.Shake(.6f); StartCoroutine(Jolt()); for (float x = 0; x < .22f; x += Time.deltaTime) { Run(Time.deltaTime); yield return null; } me.Go(Peer, 3, .8f); me.Face(2); if (seen && !rule.Over) caught = true;
    }
    IEnumerator Jolt() { var p = pan.localPosition; for (float x = 0; x < .3f; x += Time.deltaTime) { pan.localPosition = p + new Vector3(Mathf.Sin(x * 60) * .010f, 0, 0) * (1 - x / .3f); yield return null; } pan.localPosition = p; }
    IEnumerator Busted()
    {
        pace = 1; phase = "걸림"; near = false; Eye(false); hud.Big("반칙!", 1.1f, Gold); Snd("tok", 1, .7f); him.Face(6); him.Go(Acting.Point, 4, .55f); me.Face(3); me.Go(Acting.Shock, 3.4f, .5f); him.See(me.Head.position); me.See(him.Head.position); cam.To(new Vector3(0, .86f, -2.3f), new Vector3(0, .66f, 0), 37, .22f); StartCoroutine(After(.6f, () => Say(1, "야! 방금 판 찼지! 반칙이야!", "너 발로 찼잖아! 다 봤다!"))); yield return new WaitForSeconds(2.2f); me.Face(4); Say(0, "줄이 덜 감겼나...", "안 찼는데...", "판이 기울었나?"); yield return new WaitForSeconds(1.2f); Give(1, 1); yield return new WaitForSeconds(.6f); Back();
    }

    void Give(int w, int n) { score[w] = Mathf.Min(Goal, score[w] + n); Marks(); Snd("ting", .5f, w == 0 ? 1.1f : .85f); hud.Big($"{(w == 0 ? "나" : "덕배")} {n}점!", 1.0f, w == 0 ? Gold : Cream); }
    void Back() { step[0] = step[1] = -.03f; for (int w = 0; w < 2; w++) StartCoroutine(Grab(w)); }
    IEnumerator Grab(int w) { var b = Body(w); b.Go(Acting.Pick, 3.2f, .8f); b.See(view[w].transform.position); yield return Reach(b, view[w].transform.position + Vector3.up * .05f, .25f); var t = view[w].transform; var a = t.localPosition; var r = t.localRotation; t.localScale = Vector3.one; view[w].Still(); for (float x = 0; x < .3f; x += Time.deltaTime) { float u = x / .3f; t.localPosition = Vector3.Lerp(a, Spot(w), u) + Vector3.up * .08f * 4 * u * (1 - u); t.localRotation = Quaternion.Slerp(r, Quaternion.identity, u); b.reach = t.position + Vector3.up * .05f; yield return null; } t.localPosition = Spot(w); t.localRotation = Quaternion.identity; Snd("tok", .4f, 1.2f); StartCoroutine(Let(b)); b.Go(Acting.Squat); b.Face(0); }

    // 진 팽이가 쓰러지거나 날아감
    IEnumerator Settle()
    {
        int l = rule.loser, w = 1 - l; var s = rule.s[l]; var v = view[l].transform; pace = .22f; v.localScale = Vector3.one; bool rang = rule.rang; cam.Focus(v.localPosition); me.Face(3); him.Face(3);
        if (rang)
        {
            hud.Big("나갔다!", 1.0f, Gold); Snd("gust", .5f, 1.3f); var p = v.localPosition; var u = new Vector3(s.p.normalized.x, 0, s.p.normalized.y) * Mathf.Clamp(s.v.magnitude, .7f, 1.3f) + Vector3.up * 1.0f; var q = v.localRotation; var ax = Vector3.Cross(Vector3.up, u).normalized; float a = 0, y0 = .004f; int hop = 0; near = false; cam.To(new Vector3(-.50f, .50f, 0), new Vector3(s.p.x * .8f, .08f, s.p.y * .8f), 58, .35f, .10f);
            for (float x = 0; x < 1.6f; x += Time.deltaTime) { float dt = Time.deltaTime; u.y -= 8.5f * dt; p += u * dt; a += (hop == 0 ? 520 : 260) * dt; if (p.y < y0 + .015f && u.y < 0) { p.y = y0 + .015f; u.y *= -.34f; u.x *= .55f; u.z *= .55f; if (hop++ < 4) { Snd("clack", .7f / hop, 1.1f); puffs.Dust(new Vector2(p.x, p.z), .12f, 4); cam.Shake(.2f / hop); } if (hop > 3) break; } v.localPosition = p; v.localRotation = Quaternion.AngleAxis(a, ax) * q; pace = Mathf.MoveTowards(pace, 1, Real.Dt * 1.4f); if (view[w]) Spin(w, dt); yield return null; } view[l].Still();
        }
        else
        {
            hud.Big("멈췄다!", 1.0f, Gold); Snd("wob", .8f); var q0 = v.localRotation; var p = v.localPosition; float turn = s.turn; view[l].Still();
            for (float x = 0; x < .9f; x += Time.deltaTime) { float u = x / .9f, lean = Mathf.Lerp(s.lean, 62, Mathf.SmoothStep(0, 1, u * 1.5f)); turn += (900 - 700 * u) * Time.deltaTime; var to = Quaternion.AngleAxis(lean + 3 * Mathf.Sin(x * 60) * (1 - u), new Vector3(Mathf.Cos(turn * Mathf.Deg2Rad), 0, Mathf.Sin(turn * Mathf.Deg2Rad))); v.localRotation = Quaternion.Slerp(q0, to, Mathf.Clamp01(x * 9)); v.localPosition = p + Vector3.up * .012f * Mathf.Clamp01(u * 2); pace = Mathf.MoveTowards(pace, 1, Real.Dt * 1.2f); Spin(w, Time.deltaTime); yield return null; }
        }
        pace = 1; near = false; phase = "점수"; Eye(false); cam.To(new Vector3(0, .86f, -2.45f), new Vector3(0, .68f, 0), 37, .35f); var win = Body(w); var lose = Body(l); win.Go(Acting.Cheer, 3.2f, .5f); win.Face(2); lose.Go(Acting.Shock, 3, .5f); lose.Face(3); StartCoroutine(Hop(win, 2)); Look(v.position); Give(w, rule.Point); if (w == 0) Say(0, "아싸!", "밀어냈다!", rang ? "날려 버렸다!" : "내가 더 오래 돌았다!"); else Say(1, "네 거 튕겨 나갔다!", rang ? "저기까지 날아갔네!" : "내 건 아직도 돈다!", "아직도 도네, 내 거.");
        for (float x = 0; x < 1.2f; x += Time.deltaTime) { Spin(w, Time.deltaTime); yield return null; } lose.Face(4); lose.Go(Acting.Sulk); if (l == 0) Say(0, "아, 진짜.", "아깝다.", "촉을 바꿔 볼까."); else Say(1, "어? 이럴 리가 없는데.", "바닥이 이상해.", "야, 아직 안 끝났어."); for (float x = 0; x < .9f; x += Time.deltaTime) { Spin(w, Time.deltaTime); yield return null; } Back(); yield return new WaitForSeconds(.7f);
    }
    // 이긴 팽이는 계속 돎
    void Spin(int w, float dt) { var s = rule.s[w]; if (s.gone || s.top == null) return; s.angle += (900 + 3300 * Mathf.Clamp01(s.w)) * dt; s.turn += 200 * dt; s.w = Mathf.Max(.05f, s.w - .02f * dt); s.p = Vector2.Lerp(s.p, Vector2.zero, dt * .8f); view[w].Follow(s, 0); Buzz(w == 0 ? hum0 : hum1, w); }

    IEnumerator Finish(int w)
    {
        phase = "끝남"; Eye(false); var b = Body(w); var o = Body(1 - w); hud.Big(w == 0 ? "이겼다!" : "졌다", 2.0f, w == 0 ? Gold : Pale); Snd(w == 0 ? "win" : "lose", .8f); cam.To(new Vector3(0, .88f, -2.75f), new Vector3(0, .76f, 0), 36, .6f); b.See(o.Head.position); o.See(b.Head.position); b.Face(2); o.Face(4); b.Go(Acting.Cheer, 3.2f, .5f); o.Go(Acting.Sulk); StartCoroutine(Hop(b, 4)); for (int i = 0; i < 3; i++) { puffs.Bits(new Vector2(Random.Range(-.3f, .3f), 0), 14); yield return new WaitForSeconds(.5f); }
        if (w == 0) { Say(1, "아, 촉이 닳아서 그래. 다시 해, 다시!", "너 그거 어디서 샀어? 나도 살래."); him.Face(4); me.Go(Acting.Hips); } else { Say(1, "너 무거운 링 써 봐.", "세 판 다 내가 이겼다."); him.Go(Acting.Hips); } yield return new WaitForSeconds(.9f);
    }
    Sprite[] icons; protected override void Clean() { if (icons != null) { hud.icons = icons; icons = null; } if (sasin) sasin.Gone(); cam.clear = false; hud.Dim(false); ring.Hide(); hum0.Stop(); hum1.Stop(); foreach (var v in FindObjectsByType<TopView>(FindObjectsSortMode.None)) if (v != view[0] && v != view[1]) Destroy(v.gameObject); foreach (Transform t in stage) if (t.name.Length == 3 && char.IsDigit(t.name[2])) Destroy(t.gameObject); loaded[0] = loaded[1] = false; Lay(); }
}
