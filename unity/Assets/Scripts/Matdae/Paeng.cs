using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// 줄 당겨 쏘는 팽이. 실력은 당기는 손 하나: 슛 소리에 톱니 줄을 드르르륵 뽑는데, 빠르고 똑바르고 끝까지 갈수록 셈. 그다음은 오목한 판이랑 날이 알아서 승부를 냄(PaengRule)
// 도는 동안 할 일은 필살기 하나. 쏠 때마다 한 번, 부딪히는 순간에 맞춰 누르면 내 팽이의 사신이 솟아(Sasin) 도는 힘이 살아남. 먼저 멈추면 1점, 밖으로 나가면 2점, 3점 먼저
// 당길 때는 내 눈으로 봄. 왼손은 틀, 오른손은 줄 고리. 부품은 Paengi 표에 있고 지금은 다 끼운 것 넷 가운데서 고름
public partial class Paeng : Duel
{
    public Mesh yongMesh; public GameObject[] beast; public Material[] beastMat; public Material stormMat, beamMat, topMat; public Mesh[] parts; public Transform pan; public Sprite[] marks; Sasin sasin; readonly Dictionary<string, Mesh> mesh = new Dictionary<string, Mesh>();
    public PaengRule rule; public readonly int[] score = new int[2]; public readonly Paengi[] top = { Paengi.Of(0), Paengi.Of(2) }; readonly TopView[] view = new TopView[2]; readonly Transform[] gun = new Transform[2], cord = new Transform[2]; Ring ring; Bulkkot bul; AudioSource hum0, hum1; public static int Goal = 3; public static int mine = -1, his = -1;      // 시험용. 팽이 정해 두기

    protected override string[] Hello => new[] { "야 팽이 있냐?" }; protected override string[] Again => new[] { "또?", "야 이번엔 안 봐줘." };
    protected override void Start()
    {
        foreach (var m in parts) mesh[m.name] = m; float Low(float r) => PaengRule.High(Mathf.Min(r, PaengRule.R)); ring = new Ring(stage, ringMat, (x, z) => Low(Mathf.Sqrt(x * x + z * z))); bul = new Bulkkot(stage, puffMat, p => p.magnitude < PaengRule.R + .02f ? Low(p.magnitude) : 0); hum0 = Hum(); hum1 = Hum(); for (int i = 0; i < ticks.Length; i++) { ticks[i] = gameObject.AddComponent<AudioSource>(); ticks[i].playOnAwake = false; ticks[i].spatialBlend = 0; ticks[i].clip = Ttok; } top[0] = Paengi.Of(PlayerPrefs.GetInt("팽이고른것", 0)); top[1] = Paengi.Of((top[0].kind + 2) % 4); base.Start(); Lay();
    }
    AudioSource Hum() { var a = gameObject.AddComponent<AudioSource>(); a.loop = true; a.playOnAwake = false; a.spatialBlend = 0; a.volume = 0; a.clip = Sfx.Clip("spin"); return a; }      // 뽑아 둔 소리는 음이 162라 Buzz에서 .68을 곱해 110으로 낮춤

    public GameObject Part(string n, Transform p) { var o = new GameObject(n); o.transform.SetParent(p, false); o.AddComponent<MeshFilter>().sharedMesh = mesh[n]; o.AddComponent<MeshRenderer>().sharedMaterial = topMat; return o; }

    // 쏘는 틀이랑 줄. 안 쓸 때는 바닥에 놓여 있음
    void Lay()
    {
        for (int w = 0; w < 2; w++)
        {
            if (gun[w]) Destroy(gun[w].gameObject); if (view[w]) Destroy(view[w].gameObject); var g = new GameObject("쏘는 틀").transform; g.SetParent(stage, false); g.localScale = new Vector3(1, 1, -1); Part("lun" + w, g); cord[w] = Part("cord", g).transform; cord[w].localPosition = Rack; cord[w].localRotation = Quaternion.Euler(0, 180, 0); gun[w] = g; Down(w, out var p, out var q); g.localPosition = p; g.localRotation = q; view[w] = TopView.Make(this, stage, top[w]); view[w].transform.localPosition = Spot(w); view[w].Still();
        }
        view[0].gameObject.SetActive(false); gun[0].gameObject.SetActive(on);
    }
    void Down(int w, out Vector3 p, out Quaternion q) { float s = w == 0 ? -1 : 1; p = new Vector3(s * .33f, .006f, .20f); q = Quaternion.Euler(0, w == 0 ? 205 : 25, 0); }
    static readonly Vector3 Rack = new Vector3(.0135f, .013f, -.045f);      // 다 꽂힌 줄 자리. 고리가 틀 바로 옆에 옴
    static Vector3 Spot(int w) => new Vector3(w == 0 ? -.245f : .245f, .002f, w == 0 ? 0 : -.08f);     // 다 끼운 팽이를 놓는 자리
    const float Hang = .041f;      // 틀에 걸린 팽이가 틀 가운데보다 내려온 만큼

    static readonly Acting.Pose Set_ = new Acting.Pose().Hip(0, -.290f, -.03f, 22).Back(12, 0, 0, 10, 0, 0).Head(-14).Hand(.12f, .42f, .34f, -.10f, .42f, .34f).Elbow(1.5f, 1.3f, .2f, .1f).Foot(.055f, 0, -.05f, -.055f, 0, .08f).Tip(8, 0, 16, -14),
        // 덕배가 당길 때. Rip은 몸이 뒤로 빠지면서 두 손이 틀이랑 고리에서 떨어짐
        Dang = new Acting.Pose().Hip(.01f, -.290f, -.02f, 23, 5).Back(13, 3, -1, 10, 3, -1).Head(-12, -4).Hand(.12f, .42f, .34f, -.10f, .42f, .34f).Elbow(1.7f, 1.3f, .5f, .1f).Foot(.055f, 0, -.05f, -.055f, 0, .08f).Tip(8, 0, 16, -14),
        Rip = new Acting.Pose().Hip(.02f, -.275f, -.04f, 20, 14).Back(9, 7, -3, 7, 7, -3).Head(-8, -10).Hand(.36f, .56f, -.12f, -.10f, .40f, .36f).Elbow(1.8f, 1.3f, .8f, .1f).Foot(.055f, 0, -.05f, -.055f, 0, .08f).Tip(12, 0, 22, -14),
        Peer = new Acting.Pose().Hip(0, -.300f, -.05f, 30).Back(20, 0, 0, 14, 0, 0).Head(-10).Hand(.085f, .255f, .255f, -.085f, .255f, .255f).Elbow(1.3f, 1.3f, .1f, .1f).Foot(.055f, 0, .015f, -.055f, 0, .015f).Tip(8, 8, 20, -20);
    static readonly Acting.Pose Wow = new Acting.Pose().Hip(0, -.300f, -.07f, -8).Back(-5, 0, 0, -5, 0, 0).Head(-4).Hand(.25f, .80f, .20f, -.25f, .80f, .20f).Elbow(1.5f, 1.5f, .3f, .3f).Foot(.07f, 0, .02f, -.07f, 0, .02f).Tip(10, 10, 24, -24);      // 청룡 보고 뒤로 넘어갈 듯
    protected override Acting.Pose Rest => Acting.Squat;

    bool near;
    protected override void Keep()
    {
        if (fp) return; if (phase == "필살기") { if (sasin && !sasin.diving) { var h = sasin.Head; var r = cam.transform.right; Add(h + Vector3.up * .20f, .95f); Add(h + r * .20f, .95f); Add(h - r * .20f, .95f); Add(W(new Vector3(0, 0, -.20f)), .95f); } return; }      // 머리가 화면 위로 안 나가게
        if (phase == "고르기") { for (int i = 0; i < 4; i++) Dot(W(Fan(i)), .05f, .62f); return; }
        if (phase == "싸움" && near) { foreach (var v in view) if (v) Dot(v.transform.position, .05f, .80f); return; }
        for (int i = 0; i < 4; i++) Add(W(new Vector3((i % 2 * 2 - 1) * .17f, 0, (i / 2 * 2 - 1) * .17f)), .88f); if (phase != "싸움") { Who(0); Who(1); }
    }
    protected override void Tick(float dt) => bul.Tick(Lens, dt);

    protected override IEnumerator Play()
    {
        while (true)
        {
            Eye(false); score[0] = score[1] = 0; if (hud.icons != marks) { icons = hud.icons; hud.icons = marks; } Marks(); Lay(); view[1].gameObject.SetActive(true); him.Go(Acting.Hips); me.Go(Acting.Watch); Look(W(Vector3.zero)); cam.To(new Vector3(0, .95f, -2.7f), new Vector3(0, .58f, 0), 36, 0); phase = "인사"; yield return new WaitForSeconds(.4f);
            { if (Malhae(1, "시작", true)) yield return new WaitForSeconds(1.3f); met = true; } if (story && mine >= 0 && nam == null) { for (int w = 0; w < 2; w++) { top[w] = Paengi.Of(w == 0 ? mine : his); view[w].gameObject.SetActive(true); view[w].Set(top[w]); view[w].transform.localPosition = Spot(w); view[w].transform.localRotation = Quaternion.identity; view[w].Still(); } Marks(); } else { yield return Choose(); if (nam != null) yield return NamGoreum(); }
            while (score[0] < Goal && score[1] < Goal)
            {
                yield return Round(); if (score[0] >= Goal || score[1] >= Goal) break;
                phase = "사이"; if (story || nam != null) { yield return new WaitForSeconds(.7f); continue; } talk.Hint("왼쪽 단추", "한 번 더", "Q", "팽이 바꾸기"); bool armed = false; while (true) { if (!Held) armed = true; if (armed && Click || Pad.Use) break; if (Pad.Again) { yield return Choose(); break; } yield return null; } talk.Hint();
            }
            bool won = score[0] >= Goal; Skill = Mathf.Clamp(Skill + (won ? .14f : -.12f), .05f, 1); yield return Finish(won ? 0 : 1); if (story) { winner = won ? 0 : 1; yield break; } phase = "끝"; talk.Hint("E", "한 판 더", "Esc", "그만"); while (!Pad.Use) yield return null; talk.Hint(); NolSeong.Geodwo(); me.Face(0); him.Face(0);
        }
    }
    void Marks() { for (int s = 0; s < 2; s++) { int w = s; hud.Set(s, Goal, top[w].kind, i => new Color(1, 1, 1, i < score[w] ? 1 : .26f), 86); } }
    static float Skill { get => PlayerPrefs.GetFloat("팽이솜씨", .30f); set { if (!Boot.Test) PlayerPrefs.SetFloat("팽이솜씨", value); } }      // 덕배 솜씨. 지면 세지고 이기면 약해짐

    // ── 팽이 고르기 ──
    static Vector3 Fan(int i) => new Vector3(-.350f, .004f, (1.5f - i) * .078f);
    IEnumerator Choose()
    {
        phase = "고르기"; view[0].gameObject.SetActive(false); gun[0].gameObject.SetActive(true); Down(0, out var gp, out var gq); gun[0].localPosition = gp; gun[0].localRotation = gq; me.Go(Acting.Lean, 2.6f, .8f); him.Go(Acting.Squat); him.Face(0); step[0] = -.02f; Eye(true); cam.To(new Vector3(-.545f, .260f, 0), new Vector3(-.325f, .010f, 0), 52, .6f, .10f); yield return new WaitForSeconds(.25f);
        var o = new TopView[4]; for (int i = 0; i < 4; i++) { o[i] = TopView.Make(this, stage, Paengi.Of(i)); o[i].name = "고를 팽이"; StartCoroutine(Fly(o[i].transform, new Vector3(-.70f, .10f, -.10f), Fan(i), .26f, .06f)); Snd("click", .3f, 1.1f + .1f * i); yield return new WaitForSeconds(.06f); }
        yield return new WaitForSeconds(.22f); talk.Hint("마우스", "팽이 고르기", "왼쪽 단추", "이걸로"); var tip = Fan(top[0].kind) + new Vector3(-.03f, .08f, 0); me.grip++; me.reach = me.Palm; float a = 0;
        yield return Pick(4, top[0].kind, .11f, (at, dt) =>
        {
            a += dt * 150; for (int i = 0; i < 4; i++) { var q = o[i].transform; q.localPosition = Vector3.Lerp(q.localPosition, Fan(i) + Vector3.up * (i == at ? .034f : 0), 1 - Mathf.Exp(-14 * dt)); q.localRotation = Quaternion.Slerp(q.localRotation, i == at ? Quaternion.Euler(0, 0, -34) : Quaternion.identity, 1 - Mathf.Exp(-10 * dt)); if (i == at) o[i].Turn(a); }
            me.reach = W(Fan(at) + new Vector3(-.045f, .085f, .012f)); me.reachW = Mathf.MoveTowards(me.reachW, 1, dt * 3.5f); tip = Vector3.Lerp(tip, o[at].transform.localPosition + new Vector3(-.024f, .012f, -.006f), 1 - Mathf.Exp(-15 * dt)); Tip(tip); me.See(o[at].transform.position); him.See(o[at].transform.position); cam.Focus(Fan(at));
        }, at => hud.Tag(Paengi.Names[at], Paengi.Say[at]));
        int c = mine >= 0 ? mine : picked; for (int i = 0; i < 4; i++) if (i != c) StartCoroutine(Gone(o[i].gameObject, new Vector3(-.75f, .06f, -.10f))); var t = o[c].transform; var from = t.localPosition; var fr = t.localRotation; for (float x = 0; x < .24f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .24f); t.localPosition = Vector3.Lerp(from, Spot(0), u) + Vector3.up * .05f * 4 * u * (1 - u); t.localRotation = Quaternion.Slerp(fr, Quaternion.identity, u); Tip(t.localPosition + new Vector3(-.022f, .022f, -.006f)); yield return null; }
        Destroy(t.gameObject); top[0] = Paengi.Of(c); PlayerPrefs.SetInt("팽이고른것", c); view[0].gameObject.SetActive(true); view[0].Set(top[0]); view[0].transform.localPosition = Spot(0); view[0].transform.localRotation = Quaternion.identity; view[0].Still(); Snd("click", .8f); Snd("coin", .4f, .8f); talk.Hint(); me.Face(2); yield return new WaitForSeconds(.35f); hud.Tag(); me.Face(0); son.Hide(); StartCoroutine(Let(me));
        if (top[1].kind == c || score[0] + score[1] == 0 || Random.value < .4f) { top[1] = Paengi.Of(his >= 0 ? his : (c + Random.Range(1, 4)) % 4); view[1].Set(top[1]); view[1].Still(); Snd("click", .4f, .9f); } Marks();
    }
    void Tip(Vector3 p) { son.bend = 6; son.Put(W(p), Wd(new Vector2(1, .2f)), Son.Pinch, -18, 20, Son.Pinch); }
    IEnumerator Fly(Transform t, Vector3 a, Vector3 b, float sec, float high) { for (float x = 0; x < sec; x += Time.deltaTime) { if (!t) yield break; float u = 1 - Mathf.Pow(1 - x / sec, 3); t.localPosition = Vector3.Lerp(a, b, u) + Vector3.up * high * 4 * u * (1 - u); yield return null; } if (t) t.localPosition = b; }
    IEnumerator Gone(GameObject o, Vector3 to) { yield return Fly(o.transform, o.transform.localPosition, to, .26f, .05f); Destroy(o); }

    // ── 줄 당기기 ── 처음은 뻑뻑하게 걸려 있다가 확 채면 풀리고, 톱니가 한 칸씩 걸릴 때마다 드르르륵. 소리랑 떨림은 톱니에 맞고, 세기는 마우스가 진짜로 간 빠르기로만 셈
    // 슛 전에 살살 당겨 팽팽하게 벼르고 있는 건 괜찮음. 확 채면 반칙
    const float Stiff = .020f, Long = .130f; const int Teeth = 28; [HideInInspector] public float clock = -9, power0, power1; [HideInInspector] public string last = "";
    float drag, line, u_, peak, bad, sum, side, rest, buzz, kick, kickV, over; bool free_, full; int tooth; readonly Queue<(float dt, Vector2 d)> path = new Queue<(float, Vector2)>(); readonly AudioSource[] ticks = new AudioSource[10]; int tk;
    static AudioClip Ttok => Sfx.New("팽이 톱니", .040f, (t, r) => ((float)r.NextDouble() * 2 - 1) * .60f * Mathf.Exp(-t * 520) + Mathf.Sin(t * 6.2832f * 2350) * .34f * Mathf.Exp(-t * 260) + Mathf.Sin(t * 6.2832f * 840) * .50f * Mathf.Exp(-t * 150));      // 플라스틱 톱니 한 칸
    static AudioClip Tak => Sfx.New("팽이 줄 빠짐", .16f, (t, r) => ((float)r.NextDouble() * 2 - 1) * .7f * Mathf.Exp(-t * 130) + Mathf.Sin(t * 6.2832f * (210 - 500 * t)) * .85f * Mathf.Exp(-t * 26) + Mathf.Sin(t * 6.2832f * 1720) * .22f * Mathf.Exp(-t * 60));      // 줄이 끝까지 빠지면서 틀이 튐
    static AudioClip Kung => Sfx.New("팽이 떨어짐", .22f, (t, r) => ((float)r.NextDouble() * 2 - 1) * .5f * Mathf.Exp(-t * 90) + Mathf.Sin(t * 6.2832f * (128 - 180 * t)) * .95f * Mathf.Exp(-t * 20));
    static List<float> recs; static float Ref      // 사람마다 마우스가 달라서, 요즘 당긴 것 가운데 셋째로 셌던 빠르기를 기준으로 삼음
    {
        get { if (Boot.Test) return 2.2f; if (recs == null) { recs = new List<float>(); foreach (var q in PlayerPrefs.GetString("팽이손", "").Split(' ')) if (float.TryParse(q, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v)) recs.Add(v); } if (choe < 0) choe = PlayerPrefs.GetFloat("팽이손힘", 0); return recs.Count < 3 ? Mathf.Max(1.9f, choe * .85f) : Mathf.Clamp(Mathf.Max(recs.OrderByDescending(x => x).ElementAt(2) * 1.06f, choe * .85f), .7f, 6); }
    }
    static float choe = -1;      // 여태 제일 세게 당긴 것. 마우스가 바뀔 수도 있어서 아주 조금씩만 잊음
    static void Rec(float v) { if (Boot.Test) return; _ = Ref; choe = Mathf.Max(v, choe * .992f); PlayerPrefs.SetFloat("팽이손힘", choe); recs.Add(v); if (recs.Count > 9) recs.RemoveAt(0); PlayerPrefs.SetString("팽이손", string.Join(" ", recs.Select(x => x.ToString("0.000", System.Globalization.CultureInfo.InvariantCulture)))); }
    void Reset_() { drag = line = u_ = peak = bad = sum = side = rest = buzz = kick = kickV = over = was_ = 0; free_ = full = false; tooth = 0; path.Clear(); }
    // 줄이 걸린 만큼(0~1)이 돌아옴. 1이면 다 뽑힘. foul이면 아직 채면 안 되는 때
    float Pull(float dt, bool wait, out bool foul)
    {
        foul = false; var st = Pad.Stroke(); path.Enqueue((dt, st)); float T = 0; var s = Vector2.zero; foreach (var q in path) { T += q.dt; s += q.d; } while (path.Count > 1 && T - path.Peek().dt > .020f) { var q = path.Dequeue(); T -= q.dt; s -= q.d; } float v = -s.y > 0 ? s.magnitude / Mathf.Max(T, .012f) : 0, off = -s.y > 1e-5f ? Mathf.Abs(Mathf.Atan2(s.x, -s.y)) : 0; drag = Mathf.Max(0, drag - st.y);
        if (!free_) { if (drag > Stiff && v > (wait ? .55f : .16f)) { if (wait) { foul = true; return line; } free_ = true; Tooth(0, 0); Snd("click", .5f, .8f); cam.Shake(.12f); } else { drag = Mathf.Min(drag, Stiff * 1.02f); if ((int)(tight * 4) > (int)(was_ * 4)) Tooth(0, -.4f); was_ = tight; cam.Near(tight * .5f); return line; } }
        cam.Near(0); float to = Mathf.Clamp01((drag - Stiff) / Long); if (!full && st.y < 0) { float b = Mathf.Clamp01((off - .12f) / .75f); u_ = Mathf.Max(u_ * Mathf.Exp(-dt * 3), v * (1 - .6f * b)); peak = Mathf.Max(peak, v); bad += b * -st.y; sum -= st.y; side += st.x; } if (to >= 1) full = true; if (full) to = 1; rest = st.y < -1e-4f ? 0 : rest + dt;
        line = Mathf.MoveTowards(line, Mathf.Max(line, to), dt * Mathf.Lerp(2.9f, 7.6f, line)); int n = (int)(line * Teeth); for (int i = tooth; i < n; i++) Tooth(dt * (i - tooth) / (n - tooth), i / (float)Teeth); if (n > tooth) Rumble(.25f + .5f * line, .03f); tooth = n; return line;
    }
    float was_; float tight => Mathf.Clamp01(drag / Stiff);
    void Tooth(float late, float u) { var a = ticks[tk++ % ticks.Length]; a.pitch = 1 + .45f * u + Random.Range(-.03f, .03f); a.volume = .40f + .45f * u; a.PlayScheduled(AudioSettings.dspTime + .010 + late); buzz = Mathf.Max(buzz, .55f + .45f * u); if (u >= 0) cam.Shake(.030f); }

    // ── 한 번 붙기 ──
    [HideInInspector] public Vector2 aim;
    IEnumerator Round()
    {
        near = false; bool again = true; Eye(true); land.Clear(); surge[0] = surge[1] = 0;
        while (again)
        {
            // 팽이를 틀에 걸고 판 위로 듦
            rule = new PaengRule(nam != null ? (uint)(nam.ssi + namPan * 7919) : (uint)Random.Range(1, int.MaxValue)); if (nam != null) NamSae(); evAt = 0; debt = 0; phase = "겨누기"; clock = -9; again = false; Reset_(); me.Face(5); him.Face(5); me.Go(Set_, 3); him.Go(Set_, 2.8f); step[0] = .160f; step[1] = .205f; /* 덕배는 팔이 판 가운데까지 안 닿아서 더 다가앉음 */ cam.To(new Vector3(-.47f, .57f, 0), new Vector3(.0f, .11f, 0), 50, .5f, .10f); StartCoroutine(Hook(0)); StartCoroutine(Hook(1)); aim = new Vector2(-.060f, 0); float ha = Random.Range(-.7f, .7f), hr = Paengi.Spot[top[1].kind]; var his = new Vector2(Mathf.Cos(ha), Mathf.Sin(ha)) * hr; talk.Hint("마우스", "자리 고르기", "왼쪽 단추", "여기로"); bool armed = false; yield return new WaitForSeconds(.40f);
            float js = 0; while (true) { float dt = Time.deltaTime; aim += Slide2(aim, .02f, Pad.Aim(dt)); aim = Vector2.ClampMagnitude(new Vector2(Mathf.Min(aim.x, .02f), aim.y), .105f); Aim(0, aim, 0); Aim(1, his, 0); ring.Set(aim, .030f, new Color(1, 1, 1, .85f)); Look(W(new Vector3(aim.x, 0, aim.y))); cam.Focus(new Vector3(aim.x, .03f, aim.y)); if (nam != null) nam.Son(aim, 0, 0, dt); if (!Held) armed = true; if (armed && Click || nam != null && (js += dt) > 10) break; yield return null; }
            if (nam != null) { yield return NamSsogi(); break; }
            // 구호. 슛 소리에 맞춰 확 당김
            phase = "쏘기"; ring.Hide(); talk.Hint("마우스", "슛에 확 당기기"); cam.To(new Vector3(-.47f, .53f, 0), new Vector3(.02f, .205f, 0), 52, .5f, .08f); const float beat = .56f; float t = -4 * beat, hp = 0; int said = 0; bool fired = false, hisDone = false, foul = false; var se = Seonggyeok.Of(foe); float hisAt = Random.Range(.02f, .20f) - .06f * Skill + Mathf.Lerp(.14f, -.10f, se.geup), hisP = Mathf.Clamp(.60f + .30f * Skill + .10f * (se.him - .5f) + Random.Range(-1f, 1f) * Mathf.Lerp(.05f, .13f, se.geup), .2f, .98f); string[] cry = { "셋!", "둘!", "하나!", "고~", "슛!" }, loud = { "셋!", "두울!", "하나!", "고오오", "슛!" };
            while (true)
            {
                float dt = Time.deltaTime; t += dt; clock = t; int s = Mathf.Clamp((int)((t + 4 * beat) / beat) + 1, 0, 5); if (s > said) { said = s; hud.Big(cry[s - 1], s == 5 ? .6f : .36f, s == 5 ? Gold : Cream); Voice.Say(mouth1, loud[s - 1], .94f); Voice.Say(mouth0, loud[s - 1], 1.10f); Snd(s == 5 ? "ttakbig" : "tok", s == 5 ? .5f : .6f); cam.Shake(s == 5 ? .30f : .10f); me.Face(s == 5 ? 6 : 5); him.Face(s == 5 ? 6 : 5); }
                if (!fired) Pull(dt, t < -.05f, out foul); else over = Mathf.MoveTowards(over, .35f, dt * 5); if (foul) break;
                Aim(0, aim, line + over); Aim(1, his, hp); me.Go(line > .10f ? Rip : Set_, line > .10f ? 7 : 3, .75f); if (t > hisAt && !hisDone) { hp = Mathf.Min(1, hp + dt / .20f); int n = (int)(hp * 12); if (n > (int)((hp - dt / .20f) * 12)) { var a = ticks[tk++ % ticks.Length]; a.pitch = .82f; a.volume = .16f; a.Play(); } him.Go(Dang, 6, .9f); Momjit.Crisp(him, 1); if (hp >= 1) { hisDone = true; power1 = hisP; Shot(1, his, hisP, .05f + .25f * Random.value * (1 - Skill), Random.insideUnitCircle); } }
                if (!fired && free_ && (line >= 1 || rest > .22f && line >= Mathf.Clamp01((drag - Stiff) / Long) - .01f && line > .12f)) { fired = true; Fire(line); }
                if (fired || hisDone) Run(dt); if (fired && hisDone) break; if (!fired && t > 1.5f && !(free_ && rest < .22f)) break; yield return null;
            }
            if (!fired)
            {
                Snd("lose", .3f, 1.3f); him.Face(foul ? 5 : 2); Malhae(1, foul ? "따짐" : "재촉", true); me.Face(3); talk.Hint(); cam.Near(0); float x = 0; while (x < 1.0f) { x += Time.deltaTime; drag = Mathf.MoveTowards(drag, 0, Time.deltaTime * .1f); line = Mathf.MoveTowards(line, 0, Time.deltaTime * 2); Aim(0, aim, line); if (!hisDone) Aim(1, his, hp = Mathf.MoveTowards(hp, 0, Time.deltaTime * 2)); else Run(Time.deltaTime); yield return null; } again = true;
            }
        }
        talk.Hint(); yield return Battle();
    }
    void Fire(float done)
    {
        float skew = sum > 0 ? Mathf.Clamp01(bad / sum * 1.5f) : 0, pw = Mathf.Clamp01(u_ * (.55f + .45f * done) / Ref); if (done > .95f) Rec(u_); power0 = pw; int n = Mathf.RoundToInt(pw * 100), best = PlayerPrefs.GetInt("팽이힘", 0); bool top1 = n > best && !Boot.Test; if (top1) PlayerPrefs.SetInt("팽이힘", n);
        last = $"세기 {pw:0.00}, 빠르기 {u_:0.00}, 삐뚠 정도 {skew:0.00}, 뽑힌 만큼 {done:0.00}, 슛 하고 {clock:0.00}초"; StartCoroutine(After(.30f, () => { hud.Tag($"{n}", $"{foe} {Mathf.RoundToInt(power1 * 100)}"); if (skew > .42f) Malhae(1, "삐뚤"); else if (pw < .55f) Malhae(1, "약함"); else if (top1 && best > 0 || pw > .95f && Random.value < .4f) Malhae(1, "남잘함"); StartCoroutine(After(1.5f, () => hud.Tag())); }));
        var wy = new Vector2(0, side > 0 ? -1 : 1); if (nam != null) NamSsem(aim, pw, skew, wy); Shot(0, aim, pw, skew, wy); Sfx.Play(ear, Tak, .9f, .92f + .16f * pw); if (pw > .9f) Snd("gust", .35f, 1.6f); kickV = 1.5f + 1.3f * pw; buzz = 1.6f; cam.Shake(.35f + .35f * pw); cam.Punch(1.2f * pw); Thud(.045f); Rumble(pw, .12f);
    }
    static readonly Acting.Pose Cry = new Acting.Pose().Hip(0, -.26f, .02f, 10).Back(6, 0, 0, 4, 0, 0).Head(-4).Hand(.16f, .60f, .60f, -.30f, .50f, .06f).Elbow(1.5f, 1.5f, .3f, .3f).Foot(.13f, 0, .10f, -.13f, 0, -.06f).Tip(6, 6, 20, -20);      // 팔 뻗고 소리침


    // 틀을 집어 팽이를 끼우고 판 위로
    readonly float[] lift = new float[2]; readonly bool[] loaded = new bool[2]; readonly Vector3[] gp0 = new Vector3[2]; readonly Quaternion[] gq0 = new Quaternion[2]; readonly int[] turn_ = new int[2];
    IEnumerator Hook(int w) { turn_[w]++; loaded[w] = true; lift[w] = 0; gp0[w] = gun[w].localPosition; gq0[w] = gun[w].localRotation; view[w].Still(); view[w].gameObject.SetActive(true); Snd("click", w == 0 ? .7f : .4f, w == 0 ? 1 : .85f); for (float x = 0; x < .36f; x += Time.deltaTime) { lift[w] = x / .36f; yield return null; } lift[w] = 1; }
    void Aim(int w, Vector2 at, float pull)
    {
        var b = Body(w); float u = Mathf.SmoothStep(0, 1, lift[w]), dt = Time.deltaTime, tg = w == 0 && !free_ ? tight : 0; var hold = new Vector3(at.x, .300f + .006f * Mathf.Sin(Time.time * 2 + w), at.y); float yaw = w == 0 ? 270 + Mathf.Clamp(side * 160, -14, 14) : 0, tip = 3 - 5 * Mathf.Min(pull, 1) - 2 * tg; Vector3 jig = Vector3.zero; float twist = 0; if (w == 0) { buzz = Mathf.MoveTowards(buzz, 0, dt * 9); kickV += (-kick * 900 - kickV * 22) * dt; kick += kickV * dt; jig = Random.insideUnitSphere * (.0016f * buzz) + Vector3.up * kick * .5f; twist = Random.Range(-1f, 1) * 1.4f * buzz - kick * 220; }
        var rot = Quaternion.Euler(0, yaw, 0) * Quaternion.Euler(twist, twist * .4f, tip); var g = gun[w]; g.localPosition = Vector3.Lerp(gp0[w], hold + jig, u); g.localRotation = Quaternion.Slerp(gq0[w], rot, u); float z = -.20f * pull - .007f * tg; cord[w].localPosition = Rack + new Vector3(0, 0, z); if (loaded[w]) { view[w].transform.localPosition = Vector3.Lerp(view[w].transform.localPosition, g.localPosition + Vector3.down * Hang, u); view[w].transform.localRotation = Quaternion.Slerp(view[w].transform.localRotation, Quaternion.Euler(twist, 0, tip), u); if (pull > 0) view[w].Turn(-pull * pull * 2600); }
        // 왼손은 손잡이, 오른손은 줄 고리
        b.reach2 = g.TransformPoint(w == 0 ? new Vector3(.066f, .030f, .004f) : new Vector3(.086f, .008f, .004f)); b.reachW2 = u; b.reach = g.TransformPoint(Rack + (w == 0 ? new Vector3(0, .028f, -.018f + z) : new Vector3(.032f, .004f, -.024f + z))); b.reachW = u; b.grip++; if (w == 0 && fp) Hold(new Vector3(-.10f, -.16f, 0) * (1 - u) + jig * .6f + Random.insideUnitSphere * (.0011f * buzz + .0005f * tg));
    }
    // 왼손은 위에서 손잡이를 감아쥐고, 오른손은 줄 고리를 쥠
    static readonly Son.Pose Jwim_ = Son.Pose.Mix(Son.Grab, Son.Fist, .45f); protected override Vector2 Bent => new Vector2(26, 30);
    void Hold(Vector3 more)
    {
        var g = gun[0]; var m = stage.TransformDirection(more); var pullTo = Vector3.ProjectOnPlane(g.TransformVector(0, 0, -1), Vector3.up).normalized; var grip = Vector3.ProjectOnPlane(g.TransformVector(1, 0, 0), Vector3.up).normalized; left.Palm(g.TransformPoint(new Vector3(.068f, .013f, .004f)) + Vector3.up * .024f + pullTo * .006f + m, (-pullTo - grip * .15f + Vector3.down * .10f).normalized, (Vector3.up + pullTo * .15f).normalized, Jwim_);
        son.bend = 8; son.Palm(g.TransformPoint(new Vector3(cord[0].localPosition.x, .026f, cord[0].localPosition.z - .030f)) + Vector3.up * .012f + m, (-pullTo + Vector3.down * .20f).normalized, Vector3.up, Son.Full);
    }
    public float Slip(int w) => Mathf.Max(Body(w).Lack[0], Body(w).Lack[1]);      // 시험용. 손이 틀에서 얼마나 떨어졌나
    void Shot(int w, Vector2 at, float power, float skew, Vector2 way) { loaded[w] = false; rule.Shoot(w, top[w], at, power, skew, way, rule.t + Fall); drop[w] = Fall; StartCoroutine(Off(w)); }
    readonly float[] drop = new float[2]; const float Fall = .17f;
    IEnumerator Off(int w)
    {
        int no = turn_[w]; if (w == 0 && fp) { yield return new WaitForSeconds(.10f); var h0 = gun[0].localPosition; for (float x = 0; x < .24f; x += Time.deltaTime) { float u = x / .24f; gun[0].localPosition = h0 + new Vector3(-.30f, -.10f, .22f) * u * u; Hold(Vector3.zero); yield return null; } son.Hide(); left.Hide(); gun[0].localPosition = new Vector3(-.75f, .1f, .5f); } else yield return new WaitForSeconds(.35f); if (turn_[w] != no) yield break;
        var b = Body(w); StartCoroutine(Let(b, .3f)); if (w == 1) Momjit.Crisp(him, 0); Down(w, out var p, out var q); var a = gun[w].localPosition; var r = gun[w].localRotation; for (float x = 0; x < .3f; x += Time.deltaTime) { if (turn_[w] != no) yield break; float u = Mathf.SmoothStep(0, 1, x / .3f); gun[w].localPosition = Vector3.Lerp(a, p, u); gun[w].localRotation = Quaternion.Slerp(r, q, u); cord[w].localPosition = Vector3.Lerp(cord[w].localPosition, Rack, u); yield return null; } gun[w].localPosition = p; gun[w].localRotation = q; cord[w].localPosition = Rack; Snd("tok", .3f, 1.3f); if (phase == "싸움" || phase == "쏘기") { b.Go(Peer, 2.4f, .8f); b.Face(3); }
    }

    // 계산을 화면 시간만큼 돌리고 그대로 그림
    float debt, slowT; int evAt; public int bumps, gods; public float biggest; readonly Queue<int> land = new Queue<int>(); readonly float[] surge = new float[2];
    void Run(float dt)
    {
        if (Kkok) { debt = 0; NamBatgi(dt); } else debt += dt; while (debt >= PaengRule.Step) { debt -= PaengRule.Step; if (!rule.Over) rule.Tick(); for (; evAt < rule.evs.Count; evAt++) See_(rule.evs[evAt]); if (land.Count > 0) debt = 0; } if (nam != null) NamBonae();
        for (int w = 0; w < 2; w++)
        {
            var s = rule.s[w]; if (s.top == null || s.gone || loaded[w]) continue; if (drop[w] > 0) { drop[w] = Mathf.Max(0, drop[w] - dt); if (drop[w] <= 0) { Sfx.Play(ear, Kung, .5f + .5f * s.pull, 1.1f - .2f * s.pull); Snd("clack", .5f, 1.1f); puffs.Bits(s.p, 3); cam.Shake(.15f + .3f * s.pull); bul.Hit(At(s.p, .004f), new Vector3(s.v.x + .01f, 0, s.v.y), .12f + .2f * s.pull); } } float k = drop[w] / Fall; view[w].Follow(s, (.300f - Hang) * k * (2 - k)); surge[w] = Mathf.Max(0, surge[w] - dt);
            var c = Sasin.Tint[top[w].kind]; if (s.pil == 1) bul.Glow(At(s.p, .022f), .062f + .008f * Mathf.Sin(Time.time * 60), new Color(c.r * 2.4f, c.g * 2.4f, c.b * 2.4f, .75f)); else if (surge[w] > 0) bul.Glow(At(s.p, .022f), .055f, new Color(c.r * 2, c.g * 2, c.b * 2, .50f * Mathf.Min(1, surge[w])));
        }
    }
    static Vector3 At(Vector2 p, float up) => new Vector3(p.x, PaengRule.High(p.magnitude) + up, p.y);
    float hush;
    void See_(PaengRule.Ev e)
    {
        float p = e.power; var way = new Vector3(e.way.x, 0, e.way.y); var at = At(e.at, .025f); if (e.kind == PaengRule.Kind.Land) { land.Enqueue(e.who); return; }
        if (e.kind == PaengRule.Kind.Miss) { var c = Sasin.Tint[top[e.who].kind]; bul.Burst(at, new Color(c.r * .5f, c.g * .5f, c.b * .5f), .6f); Snd("gust", .4f, .7f); return; }
        if (e.kind == PaengRule.Kind.Rim) { if (Time.time > hush) { hush = Time.time + .06f; Snd("clack", Mathf.Clamp(.15f + .5f * p, .1f, .7f), Random.Range(.75f, .95f)); if (p > .5f) { Snd("scrape", .3f); cam.Shake(.12f); } } return; }
        bumps++; biggest = Mathf.Max(biggest, p); if (Time.time > hush || p > .5f) { hush = Time.time + .03f; Snd("clang", Mathf.Clamp(.22f + .62f * p, .2f, 1), Random.Range(.90f, 1.12f) * (1.18f - .22f * Mathf.Min(p, 1.3f))); } bul.Hit(at, way, p); cam.Shake(.05f + .34f * Mathf.Min(p, 1.4f)); if (p > .45f) { cam.Punch(1.3f * Mathf.Min(p, 1.3f)); Rumble(Mathf.Min(1, p), .08f); }
        if (p > .85f && slowT < -1.4f && phase == "싸움") { Thud(.05f); slowT = .26f; Snd("ttakbig", .6f); StartCoroutine(Flash(e.at, Mathf.Min(1, p))); foreach (var a in new[] { me, him }) { a.Kick(3, -30); a.Face(3); } if (Random.value < .45f) Malhae(Random.Range(0, 2), "부딪힘"); }
    }
    IEnumerator Flash(Vector2 at, float k) { for (float t = 0; t < .18f; t += Real.Dt) { float u = t / .18f; ring.Set(at, Mathf.Lerp(.03f, .07f + .06f * k, 1 - (1 - u) * (1 - u)), new Color(1, .95f, .7f, .9f * (1 - u))); yield return null; } ring.Hide(); }

    // ── 싸움 ──
    void Watch(float sec) => cam.To(new Vector3(-.300f, .335f, 0), new Vector3(.014f, .010f, 0), 43, sec, .12f);
    IEnumerator Battle()
    {
        phase = "싸움"; near = true; slowT = -1; hum0.Play(); hum1.Play(); Watch(.45f); step[0] = step[1] = .05f; float talkT = 2.4f; bool close = false, ok = false; me.Go(Peer, 3, .8f);
        while (!rule.Over)
        {
            float dt = Time.deltaTime, ut = Real.Dt; slowT -= ut; bool dying = rule.s.Any(s => s.live && s.w < PaengRule.Die * 1.45f); float want = slowT > 0 ? .20f : dying ? .6f : 1; pace = Mathf.MoveTowards(pace, want, ut * (want < pace ? 14 : 4));
            if (!Held) ok = true; if (nam != null) NamBom(); if (ok && Click && Kkok) { var q0 = rule.s[0]; if (q0.pil == 0 && q0.live) { q0.pil = 1; nam.Il(6); Arm(0); } } else if (ok && Click && rule.Pil(0)) Arm(0); if (nam == null && rule.Mind(1, Mathf.Clamp01(Skill + .5f * (Seonggyeok.Of(foe).nun - .5f)), dt) && rule.Pil(1)) Arm(1); Run(dt); while (land.Count > 0) { yield return God(land.Dequeue()); ok = false; }
            var c = (rule.s[0].p + rule.s[1].p) / 2; cam.Focus(new Vector3(c.x, .03f, c.y)); hud.Bar(0, rule.s[0].K); hud.Bar(1, rule.s[1].K); Buzz(hum0, 0); Buzz(hum1, 1); me.See(view[0].transform.position); him.See(view[1].transform.position); if (rule.s[0].pil == 0) talk.Hint("왼쪽 단추", "필살기"); else talk.Hint();
            if (!close && dying) { close = true; me.Face(3); him.Face(3); Malhae(rule.s[0].w < rule.s[1].w ? 0 : 1, "밀림"); }
            talkT -= dt; if (talkT < 0) { talkT = Random.Range(2.6f, 4.2f); Malhae(Random.Range(0, 2), "몰아"); me.Kick(1, -.4f); } yield return null;
        }
        hud.Bar(0, -1); hud.Bar(1, -1); talk.Hint(); yield return Settle(); StartCoroutine(Quiet());
    }
    void Arm(int w) { bul.Burst(At(rule.s[w].p, .022f), Sasin.Tint[top[w].kind], .5f); Snd("gust", .5f, 1.7f); if (w == 0) { me.Kick(1, -.5f); Rumble(.4f, .08f); } }

    // ── 필살기 ── 맞춰 누른 쪽 팽이에서 사신이 솟아 상대 팽이로 내리꽂음. 그동안 계산은 멈춰 있음
    static readonly float[] Cry_ = { .84f, 1.55f, 1.14f, .62f };
    IEnumerator God(int w)
    {
        phase = "필살기"; gods++; if (!sasin) sasin = Sasin.Make(stage, yongMesh, beast, beastMat, stormMat, beamMat, puffMat, Lens); int k = top[w].kind; string n = Paengi.Names[k]; float s = w == 0 ? 1 : -1; var c = Color.Lerp(Sasin.Tint[k], Color.white, .35f); var a = view[w].transform.localPosition + Vector3.up * .02f; var o = rule.s[1 - w]; var b = o.gone ? -a : view[1 - w].transform.localPosition + Vector3.up * .02f; var p = Body(w); var q = Body(1 - w); hud.Dim(true); cam.clear = true; pace = 1; talk.Hint();
        yield return sasin.Rise(k, w, a, b, e =>
        {
            switch (e)
            {
                case Sasin.Cue.Up: Eye(false); cam.Cut(); cam.To(new Vector3(.32f * s, .10f, -.72f), new Vector3(-.08f * s, .27f, 0), 60, 0, .2f); cam.To(new Vector3(.46f * s, .22f, k == 0 ? -1.30f : k == 1 ? -1.18f : -1.40f), new Vector3(-.03f * s, k == 1 ? .56f : .64f, 0), 58, .26f, .2f); hud.low = true; hud.bigX = 470 * s; hud.Big("필살기!", .55f, c); hud.low = false; hud.bigX = 0; Voice.Say(w == 0 ? mouth0 : mouth1, $"가라 {n}!", w == 0 ? 1.12f : .94f, .5f); Snd("gust", 1, .8f); Snd("thunder", .7f); cam.Shake(.6f); step[0] = step[1] = 0; p.Go(Cry, 9, .9f); p.Face(6); q.Go(Wow, 7, .8f); q.Face(3); bul.Burst(a, c, 1.4f); Rumble(.6f, .3f); break;
                case Sasin.Cue.Roar: cam.Punch(2.4f); cam.Shake(.9f); Snd("roar", 1, Cry_[k]); Rumble(1, .3f); break;
                case Sasin.Cue.Dive: cam.To(new Vector3(.30f * s, .24f, -.70f), new Vector3(b.x * .8f, .08f, b.z * .8f), 58, .17f, .1f); Snd("gust", 1, 1.4f); break;
                case Sasin.Cue.Slam: cam.Shake(1.2f); cam.Punch(3); Snd("ttakbig", 1, .8f); Snd("clang", 1, .75f); Snd("thunder", .9f, .85f); Rumble(1, .3f); bul.Hit(b + Vector3.up * .01f, b - a, 1.5f); bul.Burst(b, c, 1.6f); break;
            }
        }, dt => { for (int i = 0; i < 2; i++) if (!rule.s[i].gone) view[i].Roll(dt * 28); me.reachW = me.reachW2 = him.reachW = him.reachW2 = 0; sasin.Him = him.transform.position; sasin.Me = me.transform.position; him.See(sasin.Head); me.See(sasin.Head); });
        cam.clear = false; hud.Dim(false); Eye(true); Watch(0); surge[w] = 1.6f; slowT = .22f; step[0] = step[1] = .05f; me.Go(Peer, 4, .8f); him.Go(Peer, 4, .8f); me.Face(w == 0 ? 6 : 3); him.Face(w == 0 ? 3 : 6); if (Random.value < .6f) Malhae(1 - w, "필살기당함", true); phase = "싸움";
    }
    void Buzz(AudioSource a, int i) { var s = rule.s[i]; float k = s.live ? s.K : 0; a.volume = Mathf.MoveTowards(a.volume, .23f * k, Real.Dt * 2); a.pitch = Mathf.Max(.1f, .68f * (.55f + 1.25f * k) * (1 + .05f * i) * Mathf.Lerp(.6f, 1, pace)); }
    IEnumerator Quiet() { while (hum0.volume > .001f || hum1.volume > .001f) { hum0.volume = Mathf.MoveTowards(hum0.volume, 0, Time.deltaTime); hum1.volume = Mathf.MoveTowards(hum1.volume, 0, Time.deltaTime); yield return null; } hum0.Stop(); hum1.Stop(); }

    void Give(int w, int n) { score[w] = Mathf.Min(Goal, score[w] + n); Marks(); Snd("ting", .5f, w == 0 ? 1.1f : .85f); hud.Big($"{score[0]} 대 {score[1]}", 1.0f); }
    void Back() { step[0] = step[1] = -.03f; for (int w = 0; w < 2; w++) StartCoroutine(Grab(w)); }
    IEnumerator Grab(int w) { var b = Body(w); b.Go(Acting.Pick, 3.2f, .8f); b.See(view[w].transform.position); yield return Reach(b, view[w].transform.position + Vector3.up * .05f, .25f); var t = view[w].transform; var a = t.localPosition; var r = t.localRotation; t.localScale = Vector3.one; view[w].Still(); for (float x = 0; x < .3f; x += Time.deltaTime) { float u = x / .3f; t.localPosition = Vector3.Lerp(a, Spot(w), u) + Vector3.up * .08f * 4 * u * (1 - u); t.localRotation = Quaternion.Slerp(r, Quaternion.identity, u); b.reach = t.position + Vector3.up * .05f; yield return null; } t.localPosition = Spot(w); t.localRotation = Quaternion.identity; Snd("tok", .4f, 1.2f); StartCoroutine(Let(b)); b.Go(Acting.Squat); b.Face(0); }

    // 진 팽이가 쓰러지거나 날아감
    IEnumerator Settle()
    {
        int l = rule.loser, w = 1 - l; var s = rule.s[l]; var v = view[l].transform; pace = .22f; v.localScale = Vector3.one; bool rang = rule.rang; cam.Focus(v.localPosition); me.Face(3); him.Face(3);
        if (rang)
        {
             Snd("gust", .5f, 1.3f); var p = v.localPosition; var u = new Vector3(s.p.normalized.x, 0, s.p.normalized.y) * Mathf.Clamp(s.v.magnitude, .7f, 1.3f) + Vector3.up * 1.0f; var q = v.localRotation; var ax = Vector3.Cross(Vector3.up, u).normalized; float a = 0, y0 = .004f; int hop = 0; near = false; bul.Burst(p, new Color(1, .8f, .5f), .8f); cam.To(new Vector3(-.44f, .46f, 0), new Vector3(s.p.x * .8f, .06f, s.p.y * .8f), 58, .35f, .10f);
            for (float x = 0; x < 1.6f; x += Time.deltaTime) { float dt = Time.deltaTime; u.y -= 8.5f * dt; p += u * dt; a += (hop == 0 ? 520 : 260) * dt; if (p.y < y0 + .015f && u.y < 0) { p.y = y0 + .015f; u.y *= -.34f; u.x *= .55f; u.z *= .55f; if (hop++ < 4) { Snd("clack", .7f / hop, 1.1f); puffs.Dust(new Vector2(p.x, p.z), .12f, 4); cam.Shake(.2f / hop); } if (hop > 3) break; } v.localPosition = p; v.localRotation = Quaternion.AngleAxis(a, ax) * q; pace = Mathf.MoveTowards(pace, 1, Real.Dt * 1.4f); if (view[w]) Spin(w, dt); yield return null; } view[l].Still();
        }
        else
        {
             Snd("wob", .8f); var q0 = v.localRotation; var p = v.localPosition; float turn = s.pre * Mathf.Rad2Deg; view[l].Still();
            for (float x = 0; x < .9f; x += Time.deltaTime) { float u = x / .9f, lean = Mathf.Lerp(s.lean * Mathf.Rad2Deg, 62, Mathf.SmoothStep(0, 1, u * 1.5f)); turn += (900 - 700 * u) * Time.deltaTime; var to = Quaternion.AngleAxis(lean + 3 * Mathf.Sin(x * 60) * (1 - u), new Vector3(Mathf.Sin(turn * Mathf.Deg2Rad), 0, -Mathf.Cos(turn * Mathf.Deg2Rad))); v.localRotation = Quaternion.Slerp(q0, to, Mathf.Clamp01(x * 9)); v.localPosition = p + Vector3.up * .008f * Mathf.Clamp01(u * 2); pace = Mathf.MoveTowards(pace, 1, Real.Dt * 1.2f); Spin(w, Time.deltaTime); yield return null; }
        }
        pace = 1; near = false; phase = "점수"; Eye(false); cam.To(new Vector3(0, .86f, -2.45f), new Vector3(0, .68f, 0), 37, .35f); var win = Body(w); var lose = Body(l); win.Go(Acting.Cheer, 3.2f, .5f); win.Face(2); lose.Go(Acting.Shock, 3, .5f); lose.Face(3); StartCoroutine(Hop(win, 2)); Look(v.position); Give(w, rule.Point); Malhae(w, "잘함", true);
        for (float x = 0; x < 1.2f; x += Time.deltaTime) { Spin(w, Time.deltaTime); yield return null; } if (story && score[w] >= Goal) yield break; lose.Face(4); lose.Go(Acting.Sulk); Malhae(l, "아까움", true); for (float x = 0; x < .9f; x += Time.deltaTime) { Spin(w, Time.deltaTime); yield return null; } Back(); yield return new WaitForSeconds(.7f);
    }
    // 이긴 팽이는 계속 돎
    void Spin(int w, float dt) { var s = rule.s[w]; if (s.gone || s.top == null) return; s.w = Mathf.Max(120, s.w - 14 * dt); s.th += s.w * dt; s.pre += 6 * dt; s.lean = Mathf.Lerp(s.lean, .05f, dt); s.p = Vector2.Lerp(s.p, Vector2.zero, dt * .8f); view[w].Follow(s, 0); Buzz(w == 0 ? hum0 : hum1, w); }

    IEnumerator Finish(int w)
    {
        phase = "끝남"; Eye(false); var b = Body(w); var o = Body(1 - w);  Snd(w == 0 ? "win" : "lose", .8f); cam.To(new Vector3(0, .88f, -2.75f), new Vector3(0, .76f, 0), 36, .6f); Igijim(w); StartCoroutine(Kkeutmal(w, null, .6f)); for (int i = 0; i < (story ? 1 : 3); i++) { puffs.Bits(new Vector2(Random.Range(-.3f, .3f), 0), 14); yield return new WaitForSeconds(.5f); }
        yield return new WaitForSeconds(story ? 1.4f : 1.7f);
    }
    Sprite[] icons; protected override void Clean() { if (icons != null) { hud.icons = icons; icons = null; } if (sasin) sasin.Gone(); cam.clear = false; cam.Near(0); hud.Dim(false); ring.Hide(); bul.Clear(); hum0.Stop(); hum1.Stop(); foreach (var v in stage.GetComponentsInChildren<TopView>(true)) if (v != view[0] && v != view[1]) Destroy(v.gameObject); loaded[0] = loaded[1] = false; Lay(); }
}
