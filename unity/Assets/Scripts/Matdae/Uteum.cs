using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

// 웃음 참기. 번갈아 얼굴로 웃기고, 웃으면 딱밤 한 대. 먼저 두 번 웃긴 쪽이 이김
// 웃기는 쪽: 마우스가 손. 볼, 입꼬리, 눈 밑, 코를 잡고 늘림(두 손이 거울처럼). A랑 D는 눈, W랑 S는 입, Space는 얼굴 가리기. 한 번 본 얼굴은 안 웃기고, 갑자기 바뀔수록 웃김
// 참는 쪽: 누르고 있으면 숨을 참고 버팀. 숨은 오래 못 참고, 숨 들이쉬는 순간에 보면 크게 터짐. 딴 데를 봐도 되는데 오래 보면 반칙
public class Uteum : Noli
{
    public static float hard = .3f; const int Cheek = 0, Lip = 1, Lid = 2, Nose = 3; static readonly Vector2[] Mm = { new Vector2(64, 48), new Vector2(23, 35), new Vector2(40, 69), new Vector2(0, 62) }; static readonly float[] Rad = { .066f, .046f, .036f, .038f }, Most = { .060f, .046f, .026f, .030f };

    // 얼굴 하나
    class Eol
    {
        public int w; public string who; public Acting b; public Transform head; public Nyam ny; public Momjit mj; public float K; public readonly Vector3[] pull = new Vector3[4], vel = new Vector3[4]; public int grab = -1; public Vector2 h = new Vector2(.10f, .03f), h0; public bool cover, making, hold, burst; public float cov, reachW, F, slow, still, laugh, breath = 1, gasp, away, awayT, red, blow, jolt; public int eyes, lips, shown = -9, warned; public readonly List<float[]> seen = new List<float[]>(); public readonly float[] now = new float[12];
        public Quaternion Turn => b.folk.HeadTurn; public Vector2 At(int g) => new Vector2(Mm[g].x * K / 1000, .064f + (Mm[g].y - 34) * K / 1000);
        public static float Deep(Vector2 p) => .137f - 4.6f * p.x * p.x - 3.0f * (p.y - .075f) * (p.y - .075f);      // 얼굴 겉이 얼마나 앞에 있나
        public Vector3 P(Vector2 p, float s, float up = 0) => head.position + Turn * new Vector3(p.x * s, p.y, Deep(p) + up); public float Amt(int g) => Mathf.Clamp01(pull[g].magnitude / Most[g]);
        public void Clear() { for (int i = 0; i < 4; i++) pull[i] = vel[i] = Vector3.zero; grab = -1; cover = making = hold = burst = false; cov = F = slow = still = laugh = gasp = away = awayT = red = blow = jolt = 0; breath = 1; eyes = lips = warned = 0; h = new Vector2(.10f, .03f); }
        public float New() { float m = 9; foreach (var s in seen) { float d = 0; for (int i = 0; i < 12; i++) d += (s[i] - now[i]) * (s[i] - now[i]); m = Mathf.Min(m, Mathf.Sqrt(d)); } return Mathf.Clamp(m / .72f, .12f, 1); }
    }
    readonly Eol[] e = new Eol[2]; int maker = -1; float left, tight = 1; Vector2 gaze; RawImage shot; RectTransform panel; Image rim; Camera eye2; RenderTexture rt; CanvasGroup pg; float punch, rimmed; readonly int[] laughs = new int[2];

    protected override string[] Hello => new[] { "웃음 참기 할래? 웃으면 딱밤.", "야, 나 보고 안 웃으면 인정." }; protected override string[] Again => new[] { "이마 괜찮냐? 또 할래?", "이번엔 진짜 안 웃는다." };
    protected override Acting.Pose Rest => Acting.Stand; protected override int Goal => 2; protected override void Side(float sec) => Both(sec); void Both(float sec) => cam.To(new Vector3(.02f, 1.14f, -1.50f), new Vector3(0, .98f, 0), 38, sec);
    bool two; protected override void Keep() { if (phase == "터짐" && two || phase == "딱밤" || phase == "끝남") { Who(0); Who(1); } }
    static readonly Acting.Pose Cham = new Acting.Pose().Hip(0, -.02f, -.01f, -2).Back(-3, 0, 0, -3, 0, 0).Head(4).Hand(.150f, .560f, -.010f, -.150f, .560f, -.010f).Elbow(.6f, .6f, .6f, .6f).Foot(.02f, 0, 0, -.02f, 0, .02f).Tip(0, 0, 8, -8), Belly = new Acting.Pose().Hip(0, -.075f, -.05f, 24).Back(20, 0, 0, 16, 0, 0).Head(-12).Hand(.050f, .600f, .190f, -.050f, .560f, .190f).Elbow(1.8f, 1.8f, .1f, .1f).Foot(.045f, 0, 0, -.045f, 0, .03f).Tip(0, 0, 10, -12), Haha = new Acting.Pose().Hip(0, -.01f, -.01f, -7).Back(-7, 0, 0, -6, 0, 0).Head(-7).Hand(.060f, .680f, .150f, -.060f, .640f, .150f).Elbow(1.8f, 1.8f, .1f, .1f).Foot(.04f, 0, 0, -.04f, 0, .03f).Tip(0, 0, 10, -12), Near_ = new Acting.Pose().Hip(0, -.01f, .01f, 0).Back(0, 0, 0, -2, 0, 0).Head(-4).Hand(.13f, .80f, .20f, -.13f, .66f, .06f).Elbow(1, .7f, .1f, .1f).Foot(.03f, 0, .06f, -.03f, 0, -.06f).Tip(0, 8, 8, -8);

    // ── 소리 ──
    const float Tau = 6.2832f; static AudioClip Boing => Sfx.New("얼굴 뽀잉", .42f, (t, r) => { float w = Mathf.Exp(-t * 7), f = 190 + 150 * t; return Mathf.Sin(Tau * f * t + 3.4f * w * Mathf.Sin(Tau * 13 * t)) * .5f * Mathf.Exp(-t * 7.5f) * Mathf.Clamp01(t * 300); });
    static AudioClip Rubber => Sfx.New("얼굴 쭈욱", .60f, (t, r) => { float g = Mathf.Repeat(t * 45, 1), x = Mathf.Exp(-g * 7) * Mathf.Sin(Tau * 420 * g / 45f); return (x * .42f + ((float)r.NextDouble() - .5f) * .05f) * .8f; });
    static AudioClip Heup => Sfx.New("숨 후읍", .42f, (t, r) => { float u = t / .42f, n = (float)r.NextDouble() * 2 - 1; float a = Mathf.Pow(Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI), 1.3f); return n * a * (.16f + .20f * Mathf.Sin(Tau * (700 + 900 * u) * t) * n); });
    static AudioClip Ttak => Sfx.New("딱밤 딱", .14f, (t, r) => ((float)r.NextDouble() - .5f) * 1.6f * Mathf.Exp(-t * 520) + Mathf.Sin(Tau * 1180 * t) * .55f * Mathf.Exp(-t * 85) + Mathf.Sin(Tau * (260 - 700 * t) * t) * .75f * Mathf.Exp(-t * 34));
    static AudioClip Pp => Sfx.New("풉", .13f, (t, r) => ((float)r.NextDouble() - .5f) * (1.3f * Mathf.Exp(-t * 34)) * Mathf.Clamp01(t * 500) + Mathf.Sin(Tau * (190 - 500 * t) * t) * .4f * Mathf.Exp(-t * 26));

    protected override void Set()
    {
        for (int i = 0; i < 2; i++) { var b = Body(i); e[i] = new Eol { w = i, who = i == 0 ? "boy" : "deok", b = b, head = b.folk.HeadBone, ny = Nyam.Of(b.folk), mj = b.GetComponentInChildren<Momjit>(), K = i == 0 ? 1.23f : 1.27f }; }
        marks = Enumerable.Range(0, 2).Select(i => { var x = Resources.Load<Texture2D>("Uteum/i" + i); return Sprite.Create(x, new Rect(0, 0, x.width, x.height), new Vector2(.5f, .5f), x.width); }).ToArray(); gameObject.AddComponent<Eolgul>().u = this;
    }
    void Panel_()
    {
        if (panel) return; var c = new GameObject("참는 얼굴").AddComponent<Canvas>(); c.transform.SetParent(transform, false); c.renderMode = RenderMode.ScreenSpaceOverlay; c.sortingOrder = 7; var s = c.gameObject.AddComponent<CanvasScaler>(); s.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize; s.referenceResolution = new Vector2(1920, 1080); s.matchWidthOrHeight = 1; pg = c.gameObject.AddComponent<CanvasGroup>(); pg.alpha = 0;
        RectTransform R(string n, Transform p, Vector2 size) { var r = new GameObject(n).AddComponent<RectTransform>(); r.SetParent(p, false); r.sizeDelta = size; return r; } panel = R("칸", c.transform, new Vector2(500, 420)); panel.anchorMin = panel.anchorMax = new Vector2(1, .5f); rim = panel.gameObject.AddComponent<Image>(); rim.raycastTarget = false; var w = R("흰 테", panel, new Vector2(482, 402)).gameObject.AddComponent<Image>(); w.color = new Color32(255, 250, 238, 255); w.raycastTarget = false; shot = R("그림", panel, new Vector2(462, 382)).gameObject.AddComponent<RawImage>(); shot.raycastTarget = false;
        rt = new RenderTexture(924, 764, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB) { antiAliasing = 2 }; shot.texture = rt; eye2 = new GameObject("참는 얼굴 카메라").AddComponent<Camera>(); eye2.transform.SetParent(transform, false); eye2.targetTexture = rt; eye2.fieldOfView = 38; eye2.nearClipPlane = .08f; eye2.farClipPlane = 14; eye2.depth = -5; eye2.enabled = false; var u = eye2.gameObject.AddComponent<UniversalAdditionalCameraData>(); u.renderPostProcessing = true;
    }
    protected override void Wipe()
    {
        maker = -1; talk.pinned = null; foreach (var q in e) if (q != null) { q.Clear(); q.seen.Clear(); q.b.folk.Over(null); q.shown = -9; q.b.folk.Flush(0); q.b.shake = 0; q.b.reachW = q.b.reachW2 = 0; q.ny.blow = 0; Momjit.Crisp(q.b, 0); Momjit.Nip(q.b, 0, false); Momjit.Nip(q.b, 1, false); if (q.mj) q.mj.Want[0] = q.mj.Want[1] = Momjit.Auto; }
        if (pg) pg.alpha = 0; if (eye2) eye2.enabled = false; Hush(); cam.clear = false; botK = null;
    }

    // ── 얼굴 보는 자리 ──
    static Vector3 F_(int w) => new Vector3(w == 0 ? 1 : -1, 0, 0); Vector3 Face_(int w) => new Vector3(w == 0 ? -stand : stand, w == 0 ? 1.062f : 1.075f, 0) + F_(w) * .06f; static Vector3 R_(int w) => Vector3.Cross(Vector3.up, -F_(w));      // R_는 그 얼굴을 마주 볼 때 화면 오른쪽
    void Front(int w, float sec) { var c = Face_(w); if (w == 0) cam.To(c + F_(0) * .60f + R_(0) * .035f + Vector3.up * .02f, c + R_(0) * .105f, 43, sec); else cam.To(c + F_(1) * .66f, c + R_(1) * .085f, 43, sec); }

    protected override void Tick(float dt)
    {
        if (phase == "" || e[0] == null || !panel) return; bool play = phase == "웃기기" || phase == "참기"; pg.alpha = Mathf.MoveTowards(pg.alpha, play && maker >= 0 ? 1 : 0, Real.Dt * 6); eye2.enabled = pg.alpha > 0;
        if (maker >= 0) { var h = e[1 - maker]; punch = Mathf.MoveTowards(punch, h.gasp > 0 ? 1 : 0, Real.Dt * 7); float j = h.laugh > .45f ? (h.laugh - .45f) * 13 : 0, n = Real.Now; float sc = 1 + .14f * punch; panel.localScale = new Vector3(sc, sc, 1); panel.anchoredPosition = new Vector2(-316 + j * (Mathf.PerlinNoise(n * 19, 0) - .5f) * 2, 60 + j * (Mathf.PerlinNoise(0, n * 21) - .5f) * 2); panel.localEulerAngles = new Vector3(0, 0, -2.2f + 2 * punch); rim.color = Color.Lerp(new Color32(44, 26, 23, 255), new Color32(255, 206, 60, 255), punch * (.6f + .4f * Mathf.Sin(n * 26))); talk.pinned = e[1 - maker].b.Head; talk.pinAt = new Vector2(960 - 316, 60 + 200) * new Vector2(talk.Half.x / 960f, 1); }
        foreach (var q in e) Look(q, dt);
        if (e[0].b.folk) { var m = maker >= 0 ? e[maker] : null; float v = m != null && m.grab >= 0 ? m.vel[m.grab].magnitude : 0; Hum(Rubber, m != null && m.grab >= 0 ? Mathf.Clamp01(v * 2.6f) * .30f : 0, .8f + (m != null && m.grab >= 0 ? m.Amt(m.grab) * .9f : 0)); }
    }

    // 얼굴이랑 손을 지금 상태대로
    void Look(Eol q, float dt)
    {
        // 늘어난 살. 잡고 있으면 손을 따라가고, 놓으면 출렁이며 돌아옴
        for (int g = 0; g < 4; g++)
        {
            if (q.grab == g) { var d = q.h - q.h0; if (g == Lid) d = new Vector2(Mathf.Clamp(d.x, -.008f, .008f), Mathf.Min(d.y, .002f)); if (g == Nose) d = new Vector2(0, Mathf.Clamp(d.y, -.012f, .06f)); if (g == Lip) d.x = Mathf.Max(d.x, -.018f); float m = d.magnitude; if (m > 1e-4f) d *= Most[g] * 1.12f * (1 - Mathf.Exp(-m / Most[g] * 1.25f)) / m; var to = new Vector3(d.x, d.y, g == Cheek ? .34f * d.magnitude : g == Nose ? -.10f * d.magnitude : g == Lip ? .10f * d.magnitude : 0); if (dt > 0) q.vel[g] = Vector3.Lerp(q.vel[g], (to - q.pull[g]) / dt, .5f); q.pull[g] = to; }
            else { float o = Tau * 6.4f; int n = Mathf.Max(1, Mathf.CeilToInt(dt / .006f)); float hh = dt / n; for (int i = 0; i < n; i++) { q.vel[g] += (-q.pull[g] * o * o - 2 * .17f * o * q.vel[g]) * hh; q.pull[g] += q.vel[g] * hh; } }
        }
        q.cov = Mathf.MoveTowards(q.cov, q.cover ? 1 : 0, dt * (q.cover ? 7 : 11));
        // 얼마나 웃긴 얼굴인가
        float f = .80f * q.Amt(Cheek) + .72f * q.Amt(Lip) + .50f * q.Amt(Lid) + .66f * q.Amt(Nose) + (q.eyes > 0 ? .42f : 0) + (q.lips > 0 ? .46f : 0); if (!q.making || q.cov > .55f) f = 0; q.F = f; System.Array.Clear(q.now, 0, 12); for (int g = 0; g < 4; g++) q.now[g] = q.Amt(g); if (q.grab >= 0) { var d = q.pull[q.grab] / Most[q.grab]; q.now[4] = d.x * .6f; q.now[5] = d.y * .6f; } if (q.eyes > 0) q.now[5 + q.eyes] = .55f; if (q.lips > 0) q.now[8 + q.lips] = .55f;
        // 그림
        int k = -1; if (q.burst) k = 105; else if (q.making) k = q.eyes * 4 + q.lips; else if (maker == 1 - q.w) k = q.gasp > 0 ? 104 : q.laugh > .74f ? 103 : q.hold ? (q.breath < .55f ? 101 : 100) : q.laugh > .34f ? 102 : -1; if (q.making && k == 0) k = -1; if (k != q.shown) { q.shown = k; q.b.folk.Over(k < 0 ? null : Resources.Load<Texture2D>("Uteum/" + (k >= 100 ? $"cham_{q.who}_{k - 100}" : $"pul_{q.who}_{k / 4}{k % 4}"))); }
        bool hold = maker == 1 - q.w; q.red = Mathf.MoveTowards(q.red, q.burst ? .75f : hold ? Mathf.Clamp01(Mathf.Max(q.hold ? 1.15f - q.breath * 1.15f : 0, q.laugh * .75f)) : 0, dt * 1.6f); q.b.folk.Flush(q.red, true); q.blow = Mathf.MoveTowards(q.blow, hold && q.hold ? Mathf.Lerp(.25f, 1.2f, 1 - q.breath) : 0, dt * 5); q.ny.blow = q.blow; q.b.shake = hold ? .055f * Mathf.Clamp01((q.laugh - .35f) / .6f) + (q.hold && q.breath < .3f ? .02f : 0) : q.burst ? .05f : 0;
        // 손. 두 손이 거울처럼
        if (q.making)
        {
            q.reachW = Mathf.MoveTowards(q.reachW, 1, dt * 5); Vector3 S(float s) { Vector3 a; if (q.grab >= 0) { var p = q.At(q.grab); a = q.P(p - (q.grab == Nose ? new Vector2(0, .012f) : Vector2.zero), s, q.grab == Nose ? .004f : .010f) + q.Turn * new Vector3(q.pull[q.grab].x * s, q.pull[q.grab].y, q.pull[q.grab].z); } else a = q.P(q.h, s, .030f); var c = q.head.position + q.Turn * new Vector3(.054f * s, .108f, .168f); return Vector3.Lerp(a, c, Mathf.SmoothStep(0, 1, q.cov)); }
            q.b.reach = S(1); q.b.reach2 = q.grab == Nose ? q.head.position + q.Turn * new Vector3(-.16f, -.10f, .10f) : S(-1); q.b.reachW = q.b.reachW2 = Mathf.SmoothStep(0, 1, q.reachW); bool nip = q.cov < .3f; Momjit.Nip(q.b, 0, nip && q.grab != Nose); Momjit.Nip(q.b, 1, nip && q.grab != Nose); if (q.grab == Nose) Momjit.Poke(q.b, 0); else if (q.mj) q.mj.Point[0] = false; if (q.mj) { q.mj.Want[0] = q.mj.Want[1] = q.cov > .3f ? Momjit.Open : Momjit.Auto; q.mj.crisp = Mathf.MoveTowards(q.mj.crisp, .85f, dt * 4); }
        }
        else if (q.reachW > 0) { q.reachW = Mathf.MoveTowards(q.reachW, 0, dt * 5); q.b.reachW = q.b.reachW2 = Mathf.SmoothStep(0, 1, q.reachW); if (q.reachW <= 0) { Momjit.Crisp(q.b, 0); Momjit.Nip(q.b, 0, false); Momjit.Nip(q.b, 1, false); if (q.mj) { q.mj.Want[0] = q.mj.Want[1] = Momjit.Auto; q.mj.Point[0] = false; } } }
    }
    // 두 얼굴이 늘어난 만큼 셰이더에. 몸이 다 움직인 다음에
    static readonly Vector4[] at_ = new Vector4[14], by_ = new Vector4[14];
    public void Push()
    {
        bool any = on && maker >= -1 && phase != "" && e[0] != null; if (!any) { Shader.SetGlobalFloat("_EolN", 0); return; } int n = 0; foreach (var q in e) for (int g = 0; g < 4; g++) for (int s = 1; s >= -1; s -= 2) { if (g == Nose && s < 0) break; var p = q.P(q.At(g), s); at_[n] = new Vector4(p.x, p.y, p.z, Rad[g]); by_[n++] = q.Turn * new Vector3(q.pull[g].x * s, q.pull[g].y, q.pull[g].z); }
        Shader.SetGlobalVectorArray("_EolAt", at_); Shader.SetGlobalVectorArray("_EolBy", by_); Shader.SetGlobalFloat("_EolN", n); if (eye2 && eye2.enabled && maker >= 0) { int w = 1 - maker; var c = Vector3.Lerp(W(Face_(w)), e[w].head.position + Vector3.up * .10f + stage.TransformDirection(F_(w)) * .06f, .6f); eye2.transform.position = c + stage.TransformDirection(F_(w)) * .50f + Vector3.up * .01f; eye2.transform.LookAt(c + Vector3.up * .006f); }
    }

    // ── 판 ──
    protected override IEnumerator Match()
    {
        Panel_(); Wipe(); phase = "준비"; cam.clear = true; me.Go(Acting.Stand); him.Go(Acting.Stand); me.See(him.Head.position); him.See(me.Head.position); Both(0); tight = 1; laughs[0] = laughs[1] = 0; int turn = 0, mk = bouts > 0 ? 1 - lastWin : 0; if (!met) { met = true; foreach (var s in new[] { "웃으면 지는 거다. 딱밤 한 대.", "눈 돌리기 없기. 너부터 해 봐." }) { Say(1, s); for (float x = 0; x < 1.9f && !(x > .4f && Click); x += Time.deltaTime) yield return null; } } else { Say(1, mk == 0 ? new[] { "너부터 해.", "해 봐, 하나도 안 웃기니까." } : new[] { "나부터 한다.", "내가 먼저. 각오해라." }); yield return Pause_(1.1f); }
        while (score[0] < Goal && score[1] < Goal && turn < 24)
        {
            yield return Turn_(mk, turn < 2 ? 10 : 8); if (e[1 - mk].burst) { score[mk]++; laughs[1 - mk]++; yield return Burst(mk); yield return Ttakbam(mk); foreach (var q in e) q.laugh = 0; Count(); } else { e[1 - mk].laugh *= .55f; tight += .16f; } mk = 1 - mk; turn++;
        }
        int w = score[0] > score[1] ? 0 : score[1] > score[0] ? 1 : -1; if (w >= 0) lastWin = w; last = $"웃음 참기 {score[0]}:{score[1]}, {turn}차례, 덕배 솜씨 {hard:0.00}"; Debug.Log("[웃음] " + last); hard = Mathf.Clamp(hard + (w == 0 ? .13f : -.12f), .05f, .95f); maker = -1; talk.pinned = null; foreach (var q in e) { q.b.folk.Over(null); q.shown = -9; q.b.folk.Flush(0); }
        yield return Result(w, null, w == 0 ? new[] { "그 얼굴로 학교 다니지 마.", "아, 이마에 불난다." } : new[] { "이마 빨간 거 봐. 크크.", "너 웃음보가 너무 싸." });
    }
    int lastWin = 1; IEnumerator Pause_(float s) { for (float x = 0; x < s; x += Time.deltaTime) yield return null; }

    IEnumerator Turn_(int mk, float sec)
    {
        var m = e[mk]; var h = e[1 - mk]; float keep = h.laugh; m.Clear(); h.Clear(); h.laugh = keep; m.making = true; maker = mk; phase = mk == 0 ? "웃기기" : "참기"; gaze = Vector2.zero; act = null; actT = 0; think = .5f; botT = 0; plan = -1; said = 0; left = sec; h.b.Go(Cham, 3); m.b.Go(Acting.Stand, 3); me.See(him.Head.position); him.See(me.Head.position); Front(mk, turnFast ? .35f : .5f); Hush();
        if (mk == 0) talk.Hint("마우스", "얼굴 잡아 늘리기", "A D", "눈", "W S", "입", "Space", "가리기"); else talk.Hint("왼쪽 단추 꾹", "숨 참기", "마우스", "딴 데 보기"); hud.Big(mk == 0 ? "웃겨 봐!" : "참아!", .8f, Cream); for (float x = 0; x < .55f; x += Time.deltaTime) yield return null;
        while (left > 0 && !h.burst)
        {
            float dt = Time.deltaTime; left -= dt; hud.Tag(mk == 0 ? "내가 웃기는 차례" : "덕배가 웃기는 차례", $"{Mathf.CeilToInt(Mathf.Max(0, left))}초"); if (mk == 0) { MyMake(m, dt); HisHold(h, m, dt); } else { HisMake(m, h, dt); MyHold(h, m, dt); } Tickle(h, m, dt); yield return null;
        }
        hud.Tag(); talk.Hint(); m.making = false; m.cover = false; if (m.grab >= 0) Drop(m); m.eyes = m.lips = 0; h.hold = false; if (!h.burst) { Snd("ting", .35f); if (mk == 0) { Say(1, "하나도 안 웃겨.", "끝? 시시해.", "흥, 내 차례다."); } else Say(0, "안 웃었다!", "봐, 참았지?", "내 차례!"); yield return Pause_(.75f); } maker = h.burst ? maker : -1; botK = null;
    }
    readonly bool turnFast = false; int said;

    // 숨이랑 웃음
    void Tickle(Eol h, Eol m, float dt)
    {
        m.slow += (m.F - m.slow) * (1 - Mathf.Exp(-5 * dt)); float rise = Mathf.Max(0, m.F - m.slow), nov = m.New(), open = h.gasp > 0 ? 2.3f : h.hold ? .30f : 1.0f; if (h.away > .5f) open *= .15f; float was = h.laugh; h.laugh += (rise * 1.5f + m.F * .07f) * nov * open * (1 + .5f * h.laugh) * tight * dt; h.laugh = Mathf.Max(0, h.laugh - (h.hold ? .050f : .030f) * dt);
        if (m.F > .42f && rise < .25f * m.F) { m.still += dt; if (m.still > .35f && nov > .3f) { m.seen.Add((float[])m.now.Clone()); m.still = 0; } } else if (m.F < .3f) m.still = 0;
        if (h.gasp > 0) { h.gasp -= dt; h.breath = Mathf.Min(1, h.breath + dt * .85f); h.hold = false; } else if (h.hold) { h.breath -= dt / 3.3f * (h.laugh > .5f ? 1.45f : 1); if (h.breath <= 0) { h.gasp = .8f; h.breath = .05f; Sfx.Play(ear, Heup, .8f, h.w == 0 ? 1.05f : .92f); h.b.Kick(4, h.w == 0 ? 8 : -8); h.b.Kick(9, -60); } } else h.breath = Mathf.Min(1, h.breath + dt / 1.05f);
        float[] step = { .36f, .62f, .84f }; for (int i = 0; i < 3; i++) if (was < step[i] && h.laugh >= step[i] && said <= i) { said = i + 1; Sfx.Play(ear, Pp, .25f + .2f * i, 1.15f - .1f * i); h.b.Kick(9, 40 + 40 * i); if (h.w == 1) Say(1, i == 0 ? new[] { "흥.", "안 웃겨." } : i == 1 ? new[] { "크흡.", "아, 잠깐만." } : new[] { "하지 마, 하지 마!", "코 그만, 그만!" }); else Say(0, i == 0 ? new[] { "으음.", "안 웃겨." } : i == 1 ? new[] { "크흡.", "참아, 참아." } : new[] { "아 진짜!", "으으으읍." }); }
        if (h.laugh >= 1) { h.laugh = 1; h.burst = true; }
    }
    void Grab(Eol q) { float best = .060f; int g = -1; for (int i = 0; i < 4; i++) { float d = (q.h - q.At(i)).magnitude - (i == Cheek ? .012f : 0); if (d < best) { best = d; g = i; } } if (g < 0) return; q.grab = g; q.h0 = q.h; q.vel[g] = Vector3.zero; Snd("press", .3f, 1.4f); }
    void Drop(Eol q) { int g = q.grab; q.grab = -1; float a = q.Amt(g); q.h = Vector2.Max(q.At(g) + (Vector2)q.pull[g], new Vector2(0, -.03f)); if (a > .2f) { Sfx.Play(ear, Boing, .25f + .5f * a, 1.35f - .35f * a - (g == Cheek ? .15f : 0)); if (q.w == 0) Rumble(.3f * a, .06f); } }

    // ── 내가 웃길 때 ──
    static bool Key_(Key k) => Pad.Kb != null && Pad.Kb[k].isPressed; static bool Press_ => Pad.Ms != null && Pad.Ms.leftButton.isPressed || Pad.Gm != null && Pad.Gm.rightTrigger.isPressed; bool was_;
    void MyMake(Eol q, float dt)
    {
        var d = Pad.Stroke(); bool p = Press_; var at = q.P(q.grab >= 0 ? q.At(q.grab) + (Vector2)q.pull[q.grab] : q.h, -1); var v = Quaternion.Inverse(q.Turn) * Ttara.On(Lens, at, q.Turn * Vector3.forward, d); var to = new Vector2(-v.x, v.y); if (q.grab >= 0 && Vector2.Dot(to, q.h - q.h0) > 0) to *= Jjon.Heavy(1.5f * q.Amt(q.grab)); q.h += to; q.h = new Vector2(Mathf.Clamp(q.h.x, -.004f, .19f), Mathf.Clamp(q.h.y, -.05f, .20f));
        var g = Pad.Gm; bool A = Key_(Key.A) || g != null && g.dpad.left.isPressed, D = Key_(Key.D) || g != null && g.dpad.right.isPressed, U = Key_(Key.W) || g != null && g.dpad.up.isPressed, S = Key_(Key.S) || g != null && g.dpad.down.isPressed; int e0 = q.eyes, l0 = q.lips; q.eyes = A && D ? 3 : A ? 1 : D ? 2 : 0; q.lips = U && S ? 3 : U ? 2 : S ? 1 : 0; if (q.eyes != e0 && q.eyes > 0 || q.lips != l0 && q.lips > 0) Snd("tok", .22f, 1.2f + .12f * q.eyes + .2f * q.lips);
        bool c = Key_(Key.Space) || g != null && g.buttonSouth.isPressed; if (c != q.cover) { q.cover = c; Snd("press", .3f, c ? .9f : 1.3f); } if (p && !was_ && q.grab < 0 && !c) Grab(q); if (q.grab >= 0 && (!p || c)) Drop(q); was_ = p;
    }
    // ── 내가 참을 때 ── 마우스는 눈길. 얼굴이 화면에서 벗어나면 덜 웃기는데 오래 그러면 반칙
    void MyHold(Eol h, Eol m, float dt)
    {
        h.hold = Press_ && h.gasp <= 0; float px = 43f / 1080 / Ttara.Px; gaze += Pad.Stroke() * px; gaze = new Vector2(Mathf.Clamp(gaze.x, -52, 52), Mathf.Clamp(gaze.y, -34, 30)); float l = h.laugh > .4f ? h.laugh - .4f : 0; var w = gaze + new Vector2(Mathf.PerlinNoise(Time.time * 17, 0) - .5f, Mathf.PerlinNoise(0, Time.time * 19) - .5f) * l * 5; var c = Face_(1); var p = c + F_(1) * .66f; var f = (c + R_(1) * .085f - p).normalized; var up = Vector3.up; var r = Vector3.Cross(up, f); var q = Quaternion.AngleAxis(w.x, up) * Quaternion.AngleAxis(-w.y, r); if (left < 9.4f || gaze != Vector2.zero) cam.Move(p, p + q * f * .66f);
        bool off = new Vector2(gaze.x, gaze.y * 1.3f).magnitude > 20; h.away = off ? 1 : 0; if (off) { h.awayT += dt; if (h.awayT > .95f) { h.awayT = -.6f; h.warned++; if (h.warned == 1) Say(1, "어디 봐? 여기 봐.", "눈 돌리기 없다니까?"); else { Say(1, "야, 눈 돌리면 반칙이지!"); h.laugh = Mathf.Min(.97f, h.laugh + .22f); } } } else h.awayT = Mathf.Max(0, h.awayT - dt * .6f);
    }

    // ── 덕배가 웃길 때 ──
    class Act { public int g; public Vector2 pull; public int e, m; public bool cover; public float amt, hold; } Act act; float actT, think, coverFor; int stage_;
    static readonly (int g, float x, float y)[] Way_ = { (Cheek, 1, .1f), (Cheek, .3f, 1), (Cheek, .3f, -1), (Lip, 1, .1f), (Lip, .5f, 1), (Lip, .4f, -1), (Lid, 0, -1), (Nose, 0, 1) };
    void HisMake(Eol q, Eol h, float dt)
    {
        actT += dt; if (act == null) { think -= dt; q.h = Vector2.Lerp(q.h, new Vector2(.115f, .02f), 1 - Mathf.Exp(-5 * dt)); bool ripe = !h.hold || h.gasp > 0; if (think > 0 || !ripe && think > -1.3f && wait) return; Act best = null; float bs = -1; int n = 1 + Mathf.RoundToInt(hard * 5); for (int i = 0; i < n; i++) { var y = Way_[Random.Range(0, Way_.Length)]; var a = new Act { g = y.g, pull = new Vector2(y.x, y.y).normalized, e = Random.value < .45f + .4f * hard ? Random.Range(1, 4) : 0, m = Random.value < .45f + .4f * hard ? Random.Range(1, 4) : 0, cover = Random.value < .42f, amt = Mathf.Lerp(.62f, 1.05f, hard) + Random.Range(-.1f, .2f), hold = Random.Range(.65f, 1.05f) }; if (a.g == Lip && a.m == 3) a.g = Cheek; var v = new float[12]; v[a.g] = Mathf.Min(1, a.amt); v[4] = a.pull.x * .6f; v[5] = a.pull.y * .6f; if (a.e > 0) v[5 + a.e] = .55f; if (a.m > 0) v[8 + a.m] = .55f; float s = 9; foreach (var o in q.seen) { float d = 0; for (int k = 0; k < 12; k++) d += (o[k] - v[k]) * (o[k] - v[k]); s = Mathf.Min(s, Mathf.Sqrt(d)); } s = Mathf.Min(1, s) * (.7f * a.amt + (a.e > 0 ? .4f : 0) + (a.m > 0 ? .45f : 0)) + Random.value * .2f; if (s > bs) { bs = s; best = a; } } act = best; actT = 0; stage_ = 0; coverFor = Random.Range(.40f, 1.15f); }
        var home_ = q.At(act.g); if (stage_ == 0)
        {
            if (act.cover) { if (!q.cover) { q.cover = true; Snd("press", .3f, .9f); } if (actT > .16f) { q.eyes = act.e; q.lips = act.m; } if (actT > coverFor && (h.hold == false || actT > coverFor + .5f * hard)) { q.cover = false; Snd("whoosh", .35f, 1.5f); q.h = home_; Grab(q); stage_ = 1; actT = 0; if (Random.value < .5f) Say(1, "까꿍!", "짠!", "우웨에.", "에베베베."); } }
            else { q.h = Vector2.Lerp(q.h, home_, 1 - Mathf.Exp(-16 * dt)); if (actT > .24f) { q.h = home_; Grab(q); stage_ = 1; actT = 0; q.eyes = act.e; q.lips = act.m; if (Random.value < .25f) Say(1, "이래도?", "봐 봐, 봐 봐.", "우우우."); } } return;
        }
        if (stage_ == 1) { float u = Mathf.Clamp01(actT / .13f), wob = actT > .3f ? .16f * Mathf.Sin(actT * 17) : 0; q.h = q.h0 + act.pull * (Most[act.g] * 1.5f * act.amt * (u + wob)); if (actT > act.hold) { stage_ = 2; if (q.grab >= 0) Drop(q); q.eyes = q.lips = 0; act = null; think = Random.Range(.18f, .75f) * Mathf.Lerp(1.25f, .7f, hard); wait = Random.value < .25f + .65f * hard; } }
    }
    bool wait;

    // ── 덕배가 참을 때 ── 웃긴 얼굴이면 숨을 참고, 가리고 있거나 잠잠하면 얼른 쉼
    float mind; bool wants; void HisHold(Eol h, Eol m, float dt)
    {
        mind -= dt; bool quiet = m.cov > .5f || m.F < .22f; bool w = !quiet; if (m.cov > .5f && h.breath < .97f && Random.value < .5f) w = false; if (quiet && h.breath > .8f) w = Random.value < .25f + .6f * hard; if (h.breath < .22f && Random.value < .4f + .5f * hard && quiet) w = false; if (w != wants && mind <= 0) { wants = w; mind = Mathf.Lerp(.40f, .16f, hard) * Random.Range(.8f, 1.3f); } if (mind <= 0 || h.hold) h.hold = wants && h.gasp <= 0 || h.hold && mind > 0 && h.gasp <= 0;
        // 못 참겠으면 눈을 돌림
        h.away = h.laugh > .7f && Mathf.Repeat(Time.time, 2.6f) < Mathf.Lerp(.35f, .8f, hard) ? 1 : 0; var at = me.Head.position + (h.away > .5f ? stage.TransformDirection(new Vector3(0, .25f, -.6f)) : Vector3.zero); him.See(at);
    }

    // ── 터짐 ──
    IEnumerator Burst(int mk)
    {
        phase = "터짐"; var h = e[1 - mk]; int w = 1 - mk; Hush(); Sfx.Play(ear, Pp, 1, .9f); var lip = h.ny.Lips; Ch.Spray(lip, h.Turn * new Vector3(0, .35f, 1.5f), .8f, 16, .006f, .5f, new Color(.86f, .95f, 1, .85f), true); Thud(.07f); Rumble(.7f, .14f); h.b.Go(Haha, 4.2f, .45f); h.b.Kick(9, 160); talk.pinned = null; talk.Hush(); if (pg) pg.alpha = 0; two = false; cam.Cut(); { var c = Face_(w); cam.To(c + F_(w) * .74f + Vector3.up * .01f, c + Vector3.up * .03f, 43, 0); } cam.Shake(.5f); hud.Big(w == 1 ? "터졌다!" : "웃어 버렸다", 1.3f, w == 1 ? Gold : Pale); Body(mk).Face(2); Body(mk).Go(Acting.Hips, 3); yield return Pause_(.10f);
        for (int i = 0; i < 3; i++) { Voice.Say(w == 0 ? mouth0 : mouth1, i == 0 ? "푸하하하하!" : i == 1 ? "아하하하!" : "크크크크!", (w == 0 ? 1.10f : .94f) * (1.12f - .06f * i), .42f); if (i == 0) talk.Tell(h.b.Head, "푸하하하!", w == 0, true); if (i == 2) { two = true; cam.Cut(); Both(0); h.b.Go(Belly, 3.4f, .5f); } for (float t = 0; t < .52f; t += Time.deltaTime) { h.b.Kick(9, 420 * Time.deltaTime * Mathf.Sin(t * 42)); h.b.Kick(1, 2.2f * Time.deltaTime * Mathf.Sin(t * 42)); yield return null; } }
        if (mk == 0) Say(0, "웃었지? 이마 대.", "딱밤! 이마 까.", "봤어, 이 보였어."); else Say(1, "웃었다! 이마 대.", "봤지? 이마 까.", "크크, 딱밤이다."); yield return Pause_(.75f); h.burst = false; maker = -1;
    }

    // ── 딱밤 ── 누르고 있으면 손가락에 힘이 모이고, 놓으면 딱. 너무 오래 모으면 손가락이 미끄러짐
    IEnumerator Ttakbam(int mk)
    {
        phase = "딱밤"; var a = e[mk]; var b = e[1 - mk]; float s = mk == 0 ? 1 : -1; b.b.Go(Acting.Stand, 3); b.b.Face(1); b.b.See(a.b.Head.position); step[mk] = stand - .02f; a.b.Go(Near_, 3); a.b.Face(mk == 0 ? 5 : 2); a.b.See(b.b.Head.position + Vector3.up * .12f); var c = new Vector3(s * (stand - .20f), 1.08f, 0); cam.To(c + new Vector3(-s * .20f, .03f, -.98f), c + new Vector3(-s * .02f, 0, 0), 38, .4f); Momjit.Nip(a.b); float pw = 0; bool down = false, slip = false; botT = 0;
        Vector3 Brow(float back) => b.head.position + b.Turn * new Vector3(0, .176f, .125f + back); if (mk == 0) talk.Hint("왼쪽 단추", "꾹 눌렀다가 놓기"); else Say(1, "간다. 움직이지 마.", "하나, 둘."); for (float t = 0; t < .45f; t += Time.deltaTime) { a.b.See(Brow(0)); b.b.See(a.b.Head.position + Vector3.up * .10f); a.b.reach = Brow(.05f); a.b.reachW = Mathf.SmoothStep(0, 1, t / .45f); yield return null; }
        for (float t = 0; t < 3.2f; t += Time.deltaTime)
        {
            float dt = Time.deltaTime; a.b.See(Brow(0)); b.b.See(a.b.Head.position + Vector3.up * .10f); bool p = mk == 0 ? Press_ : t < .95f; if (p) { if (!down) { down = true; Snd("press", .3f, 1.2f); } pw += dt / .95f; if (pw > 1.5f) { slip = true; break; } } else if (down) break; float k = Mathf.Min(1, pw); Hum(Rubber, down ? .10f + .12f * k : 0, .7f + .8f * k); cam.Near(k * .5f); float j = .004f * k + (pw > 1 ? .010f * (pw - 1) * 2 : 0); a.b.reach = Brow(.050f + .012f * k) + new Vector3(Mathf.PerlinNoise(t * 31, 0) - .5f, Mathf.PerlinNoise(0, t * 33) - .5f, Mathf.PerlinNoise(t * 29, 4) - .5f) * j; b.b.Kick(12, -26 * k * dt * 10); if (mk == 0 && down && pw > .5f && said != 9) { said = 9; Say(1, "살살 해, 살살!", "야, 힘주지 마!"); } if (mk == 0 && t > 2.4f && !down) break; yield return null;
        }
        Hush(); cam.Near(0); talk.Hint(); float hit = slip ? .15f : down ? Mathf.Clamp01(pw) : .3f; Momjit.Nip(a.b, 0, false); if (a.mj) a.mj.Want[0] = Momjit.Open; Momjit.Crisp(a.b, 1); a.b.reach = Brow(.004f); yield return null; Sfx.Play(ear, Ttak, .35f + .65f * hit, 1.35f - .4f * hit); Thud(.04f + .07f * hit); cam.Shake(.15f + .5f * hit); Rumble(.3f + .7f * hit, .12f); puffs.Spark(L(Brow(.02f)), Vector3.up, 4 + (int)(10 * hit)); b.b.Kick(12, -520 * hit); b.b.Kick(6, -160 * hit); b.b.Face(5); hud.Big(slip ? "미끄러졌다" : hit > .85f ? "딱!" : "톡", .8f, slip ? Pale : Gold); yield return Pause_(.16f);
        a.b.reach = Brow(.10f); yield return Pause_(.12f); StartCoroutine(Let(a.b)); if (a.mj) a.mj.Want[0] = Momjit.Auto; Momjit.Crisp(a.b, 0); a.b.Face(2); b.b.Face(hit > .5f ? 4 : 0); if (hit > .4f) { Momjit m2 = b.mj; if (m2) m2.Want[0] = Momjit.Open; StartCoroutine(Rub(b, 1.15f)); } int bw = 1 - mk; if (slip) Say(bw, "크크, 뭐냐 지금."); else if (hit > .7f) Say(bw, bw == 1 ? new[] { "아야! 살살 하라며!", "아, 머리 울려." } : new[] { "아야야.", "아, 진짜 세게 때리네." }); else Say(bw, "안 아프지롱.", "뭐야, 모기냐?"); yield return Pause_(1.35f); step[0] = step[1] = 0; a.b.Go(Acting.Stand); a.b.Face(0); b.b.Face(0); b.b.folk.Over(null); b.shown = -9; Both(.5f); yield return Pause_(.45f); said = 0;
    }
    IEnumerator Rub(Eol b, float sec) { for (float t = 0; t < sec; t += Time.deltaTime) { b.b.reach = b.head.position + b.Turn * new Vector3(.012f + .012f * Mathf.Sin(t * 17), .172f, .145f); b.b.reachW = Mathf.SmoothStep(0, 1, Mathf.Min(t / .18f, (sec - t) / .2f)); yield return null; } b.b.reachW = 0; if (b.mj) b.mj.Want[0] = Momjit.Auto; }

    // ── 두는 손 ──
    float botT, planT; int plan = -1, pe, pm; Vector2 py; bool pc;
    public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        press = false; mv = Vector2.zero; float dt = Time.deltaTime; if (phase == "웃기기" && maker == 0)
        {
            var q = e[0]; var h = e[1]; planT += dt; var ks = new List<Key>(); if (plan < 0) { bool ripe = h.gasp > 0 || !h.hold; if (planT > 1.2f - .5f * skill && (ripe || Random.value > skill || planT > 2.6f)) { var y = Way_[Random.Range(0, Way_.Length)]; if (skill < .3f) y = Way_[Random.Range(0, 2)]; plan = y.g; py = new Vector2(y.x, y.y).normalized; pe = Random.value < skill ? Random.Range(1, 4) : 0; pm = Random.value < skill ? Random.Range(1, 4) : 0; pc = Random.value < .35f * skill; planT = 0; } }
            else
            {
                void K() { if (pe == 1 || pe == 3) ks.Add(Key.A); if (pe > 1) ks.Add(Key.D); if (pm == 2 || pm == 3) ks.Add(Key.W); if (pm == 1 || pm == 3) ks.Add(Key.S); } if (pc) { K(); ks.Add(Key.Space); if (planT > .9f && (!h.hold || planT > 1.5f)) { pc = false; planT = 0; } }
                else if (q.grab < 0 && planT < .7f) { var d = q.At(plan) - q.h; mv = Vector2.ClampMagnitude(new Vector2(d.x, d.y) * 1400, 46); if (pe + pm > 0 && planT < .02f) { } press = d.magnitude < .012f && !was_; if (planT > .02f && q.cov > .3f) K(); if (pe > 0 && q.cov > 0) K(); }
                else if (planT < 1.5f) { press = true; K(); if ((q.h - q.h0).magnitude < Most[plan] * 1.6f) mv = py * 42 * Mathf.Lerp(.5f, 1, skill); } else { plan = -1; planT = 0; }
            }
            botK = ks.ToArray();
        }
        else if (phase == "참기") { botK = new Key[0]; var m = e[1]; var h = e[0]; botT += dt; bool danger = m.F > .3f || m.cov > .5f && botT > .5f; if (m.cov < .5f) botT = 0; if (skill > .4f) press = danger && h.breath > .06f || h.breath > .85f && Random.value < .5f; else press = Mathf.Repeat(Time.time, 4.2f) < 2.8f; }
        else if (phase == "딱밤") { botK = new Key[0]; botT += dt; press = botT > .7f && botT < 1.65f; }
        else botK = new Key[0];
    }
}

// 몸이 다 움직인 다음에 얼굴 늘어난 것을 셰이더에 넘김
[DefaultExecutionOrder(58)]
public class Eolgul : MonoBehaviour { [System.NonSerialized] public Uteum u; void LateUpdate() { if (u) u.Push(); } void OnDisable() { Shader.SetGlobalFloat("_EolN", 0); } }
