using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 손가락 축구. 검지랑 중지가 두 다리. 책상 위를 걸어 다니면서 뭉친 종이공을 차서 지우개 골대에 넣음. 다섯 골 먼저, 길어야 90초. 차례 없이 둘이 한꺼번에
// 마우스가 곧 손가락 사람. 왼쪽 단추 차기(마우스가 간 쪽으로, 빠를수록 세게, 휘어 그으면 휨), 오른쪽 단추 누르고 있으면 밟고 끌기, Space 쭉 뻗어 뺏기, W 누른 채 차면 띄우기
public partial class Chuk : Chaek
{
    public Material rubberMat; public Mesh[] gum; public static float hard = .3f; public readonly ChukRule r = new ChukRule(); ChukMind him_, me_; Transform gong, geurim; readonly List<Transform> nori = new List<Transform>(); readonly Dari[] dari = { new Dari(), new Dari() }; DariSon dsMe, dsHim; float acc, clock, shownT; bool live; const int Da = 5; public static float Sigan = 90;
    protected override string[] Hello => new[] { "야, 손가락 축구 할래? 종이 뭉쳐 놨다.", "30센티 자 두 개 빌렸다. 손가락 축구하자." }; protected override string[] Again => new[] { "야, 골대 아직 안 치웠다. 와 봐.", "종이공 새로 뭉쳤다. 아까보다 잘 굴러가." }; protected override int Goal => Da; protected override float Big => .84f; protected override Vector2 Bent => new Vector2(14, 48); protected override Vector3 Arm => new Vector3(.100f, -.400f, -.035f); protected override float Elbow => .9f;
    static Vector3 On(Vector2 p, float y = .001f) => new Vector3(p.x, y, p.y);

    // ── 판 차리기 ──
    protected override void Set()
    {
        base.Set(); Chaeksang.On(this); marks = null; var om = FindAnyObjectByType<Omok>(FindObjectsInactive.Include); Material M(Material m) => m ? m : rubberMat;
        // 지우개 골대. 세워 놓음
        for (int k = 0; k < 4; k++) { var m = gum[(k * 2 + k / 2) % gum.Length]; var b = m.bounds; var o = Put("골대" + k, m, rubberMat, Vector3.zero); int up = b.size.x > b.size.y && b.size.x > b.size.z ? 0 : b.size.z > b.size.y ? 2 : 1; o.localRotation = up == 0 ? Quaternion.Euler(0, k % 2 * 180, 90) : up == 2 ? Quaternion.Euler(90, k * 90, 0) : Quaternion.identity; float len = up == 0 ? b.size.x : up == 2 ? b.size.z : b.size.y; float s = .046f / len; o.localScale = Vector3.one * s; o.localPosition = On(ChukRule.Gidung(k), .0005f + len * .5f * s) - o.localRotation * b.center * s; nori.Add(o); }
        // 옆줄은 30센티 자. 모로 세우고 바깥에 지우개를 괴어 둠
        var ja = new Material(rubberMat); ja.SetTexture("_BaseMap", Ja()); ja.SetColor("_BaseColor", Color.white); var box = JaMesh(); for (int k = 0; k < 2; k++) { float z = (k == 0 ? 1 : -1) * (ChukRule.Hz + .0013f); var o = Put("자" + k, box, ja, new Vector3(0, .0155f, z)); o.localRotation = Quaternion.Euler(k == 0 ? -4 : 4, k * 180, 0); nori.Add(o); for (int j = 0; j < 2; j++) { var m = gum[(k + j * 3 + 1) % gum.Length]; var b = m.bounds; var e = Put("받침", m, rubberMat, Vector3.zero); e.localRotation = Quaternion.Euler(0, 12 * (j * 2 - 1) + k * 9, 0); float d = Mathf.Min(b.size.x, b.size.z) * .5f; e.localPosition = new Vector3((j * 2 - 1) * .095f, .001f + b.extents.y, z + (k == 0 ? 1 : -1) * (d + .006f)) - e.localRotation * b.center; nori.Add(e); } }
        // 골대 옆은 몽당연필
        for (int k = 0; k < 4; k++) { float sx = k < 2 ? -1 : 1, sz = k % 2 == 0 ? 1 : -1, len = .060f, r0 = .0038f; var o = new GameObject("몽당연필" + k).transform; o.SetParent(stage, false); Put("심", Gongchaek.Tube((.0001f, 0), (r0 * .3f, .0045f)), M(om ? om.leadMat : null), Vector3.zero, o); Put("나무", Gongchaek.Tube((r0 * .3f, .0045f), (r0, .014f)), M(om ? om.woodMat : null), Vector3.zero, o); Put("몸", Gongchaek.Tube((r0, .014f), (r0, len), (0, len)), M(om ? k % 3 == 0 ? om.redMat : om.pencilMat : null), Vector3.zero, o); o.localPosition = new Vector3(sx * (ChukRule.Hx + .003f), .0042f, sz * (ChukRule.Gw + ChukRule.Pr * 2 + .0005f + (k % 2 == 1 ? len : 0))); o.localRotation = Quaternion.Euler(sz > 0 == (k % 2 == 1) ? -90 : 90, 0, 0); nori.Add(o); }
        var jm = new Material(rubberMat); jm.SetColor("_BaseColor", new Color(1, .985f, .94f)); if (om && om.blank) jm.SetTexture("_BaseMap", om.blank); else jm.SetTexture("_BaseMap", Texture2D.whiteTexture); jm.SetFloat("_Smoothness", .05f); gong = Put("종이공", Jongi(), jm, Vector3.zero); nori.Add(gong); Show_(false);
    }
    static Mesh JaMesh() { const float x = .15f, y = .015f, z = .0012f; var v = new List<Vector3>(); var n = new List<Vector3>(); var u = new List<Vector2>(); var t = new List<int>(); void Q(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector3 m, float u0, float v0, float u1, float v1) { int i = v.Count; v.AddRange(new[] { a, b, c, d }); for (int k = 0; k < 4; k++) n.Add((m + Vector3.up * 1.6f).normalized); u.AddRange(new[] { new Vector2(u0, v0), new Vector2(u0, v1), new Vector2(u1, v1), new Vector2(u1, v0) }); t.AddRange(new[] { i, i + 1, i + 2, i, i + 2, i + 3 }); } Vector3 P(float a, float b, float c) => new Vector3(a * x, b * y, c * z); Q(P(-1, -1, -1), P(-1, 1, -1), P(1, 1, -1), P(1, -1, -1), Vector3.back, 0, 0, 1, 1); Q(P(1, -1, 1), P(1, 1, 1), P(-1, 1, 1), P(-1, -1, 1), Vector3.forward, 1, 0, 0, 1); Q(P(-1, 1, -1), P(-1, 1, 1), P(1, 1, 1), P(1, 1, -1), Vector3.up, 0, .02f, 1, .06f); Q(P(-1, -1, 1), P(-1, 1, 1), P(-1, 1, -1), P(-1, -1, -1), Vector3.left, 0, 0, .004f, 1); Q(P(1, -1, -1), P(1, 1, -1), P(1, 1, 1), P(1, -1, 1), Vector3.right, 0, 0, .004f, 1); var g = new Mesh { name = "자" }; g.SetVertices(v); g.SetNormals(n); g.SetUVs(0, u); g.SetTriangles(t, 0); g.RecalculateTangents(); return g; }
    static Texture2D Ja()
    {
        const int W = 1800, H = 180; var px = new Color32[W * H]; var bg = new Color32(244, 226, 150, 255); var ink = new Color32(52, 44, 40, 255); var rn = new System.Random(4); for (int i = 0; i < px.Length; i++) { int d = rn.Next(-3, 4); px[i] = new Color32((byte)(bg.r + d), (byte)(bg.g + d), (byte)(bg.b + d), 255); } void B(int x0, int y0, int w, int h, Color32 c) { for (int y = Mathf.Max(0, y0); y < Mathf.Min(H, y0 + h); y++) for (int x = Mathf.Max(0, x0); x < Mathf.Min(W, x0 + w); x++) px[y * W + x] = c; }
        string[] num = { "111101101101111", "010110010010111", "111001111100111", "111001111001111", "101101111001001", "111100111001111", "111100111101111", "111001001001001", "111101111101111", "111101111001111" }; for (int m = 0; m <= 300; m++) { int x = 2 + Mathf.RoundToInt(m * (W - 4) / 300f); int h = m % 10 == 0 ? 52 : m % 5 == 0 ? 40 : 26; B(x - 1, H - h, 2, h, ink); } for (int c = 1; c < 30; c++) { var s = c.ToString(); int x = 2 + c * (W - 4) / 30 - (s.Length * 16 - 4) / 2; foreach (char ch in s) { var g = num[ch - '0']; for (int i = 0; i < 15; i++) if (g[i] == '1') B(x + i % 3 * 4, H - 66 - i / 3 * 4, 4, 4, ink); x += 16; } }
        for (int k = 0; k < 70; k++) { int x = rn.Next(W), y = rn.Next(H), l = rn.Next(10, 90); float a = (float)rn.NextDouble() - .5f; for (int i = 0; i < l; i++) B(x + i, y + (int)(i * a), 1, 1, new Color32(222, 202, 128, 255)); } B(260, 26, 330, 5, new Color32(60, 84, 150, 255)); B(W - 560, 20, 420, 4, new Color32(210, 96, 84, 255)); var t = new Texture2D(W, H, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, anisoLevel = 8 }; t.SetPixels32(px); t.Apply(true, true); return t;
    }
    // 공책 한 장을 구겨 뭉친 공
    static Mesh Jongi()
    {
        var rn = new System.Random(11); var v = new List<Vector3>(); var f = new List<int>(); float q = (1 + Mathf.Sqrt(5)) / 2; foreach (var p in new[] { new Vector3(-1, q, 0), new Vector3(1, q, 0), new Vector3(-1, -q, 0), new Vector3(1, -q, 0), new Vector3(0, -1, q), new Vector3(0, 1, q), new Vector3(0, -1, -q), new Vector3(0, 1, -q), new Vector3(q, 0, -1), new Vector3(q, 0, 1), new Vector3(-q, 0, -1), new Vector3(-q, 0, 1) }) v.Add(p.normalized); f.AddRange(new[] { 0, 11, 5, 0, 5, 1, 0, 1, 7, 0, 7, 10, 0, 10, 11, 1, 5, 9, 5, 11, 4, 11, 10, 2, 10, 7, 6, 7, 1, 8, 3, 9, 4, 3, 4, 2, 3, 2, 6, 3, 6, 8, 3, 8, 9, 4, 9, 5, 2, 4, 11, 6, 2, 10, 8, 6, 7, 9, 8, 1 });
        for (int k = 0; k < 3; k++) { var mid = new Dictionary<long, int>(); int Mid(int a, int b) { long key = a < b ? (long)a << 32 | (uint)b : (long)b << 32 | (uint)a; if (!mid.TryGetValue(key, out int i)) { i = v.Count; v.Add(((v[a] + v[b]) / 2).normalized); mid[key] = i; } return i; } var g = new List<int>(); for (int i = 0; i < f.Count; i += 3) { int a = f[i], b = f[i + 1], c = f[i + 2], x = Mid(a, b), y = Mid(b, c), z = Mid(c, a); g.AddRange(new[] { a, x, z, b, y, x, c, z, y, x, y, z }); } f = g; }
        // 접힌 금: 아무 면으로나 잘라서 그쪽은 살짝 꺼지게
        var cut = new List<(Vector3 n, float d, float k)>(); for (int i = 0; i < 46; i++) { var n = new Vector3((float)rn.NextDouble() - .5f, (float)rn.NextDouble() - .5f, (float)rn.NextDouble() - .5f).normalized; cut.Add((n, .62f + .32f * (float)rn.NextDouble(), .35f + .5f * (float)rn.NextDouble())); } for (int i = 0; i < v.Count; i++) { var p = v[i]; foreach (var (n, d, k) in cut) { float o = Vector3.Dot(p, n) - d; if (o > 0) p -= n * o * k; } v[i] = p * (1 + .025f * ((float)rn.NextDouble() - .5f)); } float big = 0; foreach (var p in v) big = Mathf.Max(big, p.magnitude);
        var V = new List<Vector3>(); var U = new List<Vector2>(); var T = new List<int>(); for (int i = 0; i < f.Count; i += 3) { var n = Vector3.Cross(v[f[i + 1]] - v[f[i]], v[f[i + 2]] - v[f[i]]).normalized; var ax = Mathf.Abs(n.y) > .6f ? Vector3.right : Vector3.up; var ux = Vector3.Cross(ax, n).normalized; var uy = Vector3.Cross(n, ux); for (int k = 0; k < 3; k++) { var p = v[f[i + k]]; T.Add(V.Count); V.Add(p / big * ChukRule.R * 1.06f); U.Add(new Vector2(.5f, .45f) + new Vector2(Vector3.Dot(p, ux), Vector3.Dot(p, uy)) * .07f); } } var m = new Mesh { name = "종이공" }; m.SetVertices(V); m.SetUVs(0, U); m.SetTriangles(T, 0); m.RecalculateNormals(); m.RecalculateTangents(); return m;
    }
    void Show_(bool on) { foreach (var p in nori) if (p) p.gameObject.SetActive(on); }

    // ── 한 판 ──
    Vector2 garyeo, mal, malGo; readonly Queue<(float t, Vector2 d)> gil = new Queue<(float, Vector2)>(); int goln; float chaBo;      // garyeo 가려는 자리, mal 요사이 마우스 빠르기
    protected override IEnumerator Match()
    {
        Wipe(); dsMe = DariSon.On(me); dsHim = DariSon.On(him); score[0] = score[1] = goln = 0; yield return SitDown(); Eye(true); float sk = Mathf.Clamp01(.05f + hard * .95f); him_ = new ChukMind(1, sk, () => Random.value); me_ = null; Show_(true); Snd("teok", .4f, 1.3f); Nun(.5f); clock = Sigan; shownT = -1; int who = nam != null ? nam.sun : Random.Range(0, 2); if (nam != null) NamSae(); talk.Hint("마우스", "걷기", "왼쪽 단추", "차기", "오른쪽 단추", "밟기", "Space", "뺏기", "W", "띄우기"); Malhae(1, who == 0 ? "너먼저" : "나먼저", true); bool yeon = false;
        while (true)
        {
            yield return Sijak(who); while (r.gol < 0 && clock > 0) { Pan_(Time.deltaTime); yield return null; }
            if (r.gol >= 0) { int g = r.gol; score[g]++; yield return Gol(g); who = 1 - g; if (score[g] >= Da || yeon) break; if (clock <= 0) { if (score[0] != score[1]) break; } } if (clock <= 0) { if (score[0] != score[1] || yeon) break; yeon = true; live = false; clock = 30; who = -1; hud.Big("한 골 내기!", 1.1f, Cream); Snd("ting", .5f); yield return Shwim(1.0f); }
        }
        live = false; bool bi = score[0] == score[1], win = score[0] > score[1]; if (!bi) hard = Mathf.Clamp(hard + (win ? .12f : -.12f), .05f, .95f); last = $"손가락 축구 {score[0]} 대 {score[1]}, 찬 것 {r.chan[0]}/{r.chan[1]}, 뺏음 {r.ppae[0]}/{r.ppae[1]}, 남은 {clock:0}초"; son.Hide(); talk.Hint(); hud.Tag(); dsMe.on = dsHim.on = false; him.reachW = me.reachW = 0; Show_(false); yield return Result(bi ? -1 : win ? 0 : 1, $"{score[0]} 대 {score[1]}", null);
    }
    void Nun(float sec) => cam.To(new Vector3(-.335f, .560f, 0), new Vector3(-.006f, 0, 0), 35, sec, .06f);
    void Tag_() { int s = Mathf.Max(0, Mathf.CeilToInt(clock)); if (s == (int)shownT) return; shownT = s; hud.Tag($"나 {score[0]} : {score[1]} {foe}", $"{s / 60}:{s % 60:00}"); }
    IEnumerator Sijak(int who)
    {
        phase = "준비"; live = false; r.Lay(who); garyeo = r.s[0].p; gong.localRotation = Random.rotation; shownT = -1; Tag_(); him.Face(0); him.Go(Hak.Sit(12, .62f, .18f), 3, .8f); namJun = false; if (nam != null) nam.Il(4); for (float t = 0; t < .75f || nam != null && !namJun; t += Time.deltaTime) { Geurim(Time.deltaTime); NamBom(); yield return null; } hud.Big("시작!", .5f, Gold); Snd("tok", .6f, 1.3f); phase = "축구"; live = true; gil.Clear(); acc = 0;
    }
    IEnumerator Shwim(float sec) { for (float t = 0; t < sec; t += Time.deltaTime) { Pan_(Time.deltaTime, false); yield return null; } }
    IEnumerator Gol(int g)
    {
        phase = "골"; shownT = -1; Tag_(); hud.Big("골!", 1.1f, g == 0 ? Gold : Pale); Snd(g == 0 ? "win" : "aww", .35f, g == 0 ? 1.15f : 1); cam.Shake(.3f); Rumble(.7f, .14f); Thud(.07f); him.Face(g == 0 ? 2 : 4); goln++; Malhae(Random.value < .7f ? 1 : 0, g == 0 ? Random.value < .5f ? "골넣음" : "골먹음" : "골넣음", false); int who = Random.value < .6f ? 1 : 0; Malhae(who, who == g ? "골넣음" : "골먹음", true); yield return Shwim(1.25f); him.Face(0);
    }

    void Pan_(float dt, bool nul = true)
    {
        if (nul) { if (!Kkok) clock -= dt; Tag_(); Nae(dt); if (nam != null) NamHaru(dt); else { him_.Step(r, dt); var q = r.s[1]; q.to = q.p + Vector2.ClampMagnitude(him_.to - q.p, .05f); q.balb = him_.balb; if (him_.cha && r.Cha(1, him_.way, him_.se, him_.ttui)) dari[1].Cha(him_.way, r.b); if (him_.ppeot) r.Ppeotgi(1, him_.way); } } else garyeo = r.s[0].p; acc += dt; int n = 0; while (acc >= ChukRule.Step && n++ < 30) { acc -= ChukRule.Step; if (!Kkok) r.Tick(); else r.TickNae(); } Sori(); Geurim(dt); if (nam != null) NamBonae();
    }
    // 내 손가락. 마우스가 화면에서 간 만큼 그대로 가되 사람 손가락 빠르기까지만
    void Nae(float dt)
    {
        var d = Slide2(garyeo, .004f, Pad.Stroke(), .95f); var q = r.s[0]; garyeo = q.p + Vector2.ClampMagnitude(garyeo + d - q.p, .05f); garyeo = new Vector2(Mathf.Clamp(garyeo.x, -ChukRule.Hx, ChukRule.Kkeut), Mathf.Clamp(garyeo.y, -ChukRule.Hz, ChukRule.Hz)); q.to = garyeo; gil.Enqueue((Time.time, d)); while (gil.Count > 0 && Time.time - gil.Peek().t > .12f) gil.Dequeue(); Vector2 a = Vector2.zero, b = Vector2.zero; foreach (var (t, v) in gil) if (Time.time - t > .06f) a += v; else b += v; mal = (a + b) / .12f; var kb = Pad.Kb; bool ttui = kb != null && kb.wKey.isPressed || Pad.Gm != null && Pad.Gm.rightShoulder.isPressed; q.balb = Pad.Ms != null && Pad.Ms.rightButton.isPressed || Pad.Gm != null && Pad.Gm.leftTrigger.ReadValue() > .5f;
        bool cha = Pad.Ms != null && Pad.Ms.leftButton.wasPressedThisFrame || Pad.Gm != null && Pad.Gm.rightTrigger.wasPressedThisFrame; if (cha) chaBo = .16f; if (chaBo > 0) { chaBo -= dt; if (r.Dat(0) && q.nul <= 0) { chaBo = 0; var gong_ = (r.b - q.p).normalized; var way = mal.magnitude > .10f ? (mal.normalized * 1.0f + gong_ * .25f).normalized : gong_; float se = Mathf.Clamp01(.30f + mal.magnitude / 1.1f), hw = a.magnitude > .004f && b.magnitude > .004f ? Mathf.Clamp(-Vector2.SignedAngle(b, a) / 55, -1, 1) : 0; if (Mathf.Abs(hw) < .25f) hw = 0; way = Dowa(way); if (r.Cha(0, way, se, ttui, hw)) { dari[0].Cha(way, r.b); Thud(.012f); Rumble(.25f + se * .4f, .05f); NamCha(way, se, ttui, hw); } } else if (chaBo <= 0) dari[0].Cha(mal, q.p + q.way * .03f); }
        if (Pad.Tap) { var way = mal.magnitude > .15f ? mal : r.b - q.p; if (r.Ppeotgi(0, way)) NamPpeot(way); }
    }
    // 골대 쪽으로 찼으면 아주 조금만 거들어 줌
    Vector2 Dowa(Vector2 way) { var g = new Vector2(ChukRule.Hx, 0) - r.b; if (way.x < .2f) return way; float y = r.b.y + way.y / way.x * g.x, lim = ChukRule.Gw - ChukRule.R; if (Mathf.Abs(y) < lim || Mathf.Abs(y) > lim + .035f) return way; var to = (new Vector2(ChukRule.Hx, Mathf.Sign(y) * lim) - r.b).normalized; return Vector2.Lerp(way, to, .55f).normalized; }

    void Sori()
    {
        foreach (var e in r.evs) { if (nam != null && !Kkok) namOn.Add(e); float v = e.se; switch (e.k) { case ChukRule.Kind.Cha: Snd("tok", .25f + .45f * v, 1.35f + .2f * v); Snd("sabak", .15f + .35f * v, 1.2f); break; case ChukRule.Kind.Byeok: Snd("tak", .10f + .35f * v, 1.5f); break; case ChukRule.Kind.Gidung: Snd("teok", .25f + .5f * v, 1.35f); cam.Shake(.10f * v); break; case ChukRule.Kind.Bal: Snd("slap", .15f + .4f * v, 1.25f); Thud(.02f + .04f * v); cam.Shake(.14f * v); Rumble(.5f * v, .07f); puffs.Spark(On(e.at, .010f), Vector3.up, 3); if (e.w == 1 && Random.value < .3f) Malhae(0, "발밟힘"); else if (e.w == 0 && Random.value < .3f) Malhae(1, "발밟힘"); break; case ChukRule.Kind.Ppae: Snd("press", .4f, 1.3f); if (Random.value < .16f) Malhae(1 - e.w, "뺏김"); break; case ChukRule.Kind.Ttang: Snd("tok", .2f * v, 1.7f); break; case ChukRule.Kind.Balb: Snd("press", .25f, 1.6f); break; case ChukRule.Kind.Ppeot: Snd("whoosh", .22f, 1.5f); break; } } r.evs.Clear();
    }
    // ── 그리기 ──
    Vector2 b0; void Geurim(float dt)
    {
        if (!Kkok || !live) b1 = r.b; var d = b1 - b0; b0 = b1; if (d.magnitude < .1f && d.sqrMagnitude > 1e-10f) gong.localRotation = Quaternion.AngleAxis(d.magnitude / ChukRule.R * Mathf.Rad2Deg, new Vector3(d.y, 0, -d.x).normalized) * gong.localRotation; gong.localPosition = On(b1, ChukRule.R * .97f + r.bh);
        for (int w = 0; w < 2; w++) { var q = r.s[w]; dari[w].Step(q, b1, r.mine == w, dt); } Son0(dt); Son1(dt);
    }
    Vector2 b1; Vector3 sonAt, sonV; float giul;
    static readonly Son.Pose Dari_ = new Son.Pose { mo = 0, i = new Vector3(20, 14, 8), m = new Vector3(18, 16, 9), r = new Vector3(68, 92, 48), p = new Vector3(70, 90, 48), t1 = new Vector3(8, 2, 14), t2 = new Vector3(16, -18, -34), t3 = new Vector3(0, -16, -28) };
    void Son0(float dt)
    {
        var q = r.s[0]; var da = dari[0]; if (!fp) return; var c = (da.f[0] + da.f[1]) * .5f; var at = On(Vector2.Lerp(q.p, c, .35f) + new Vector2(0, .0085f), .010f + da.tong); sonAt = (sonAt - at).sqrMagnitude > .01f ? at : Vector3.SmoothDamp(sonAt, at, ref sonV, .035f, 9, dt); giul = Mathf.Lerp(giul, Mathf.Clamp(-q.v.y * 26, -12, 12), 1 - Mathf.Exp(-10 * dt)); var ap = new Vector2(1, Mathf.Clamp(-q.p.y * .9f + q.way.y * .12f, -.5f, .5f)).normalized; float noop = q.pp > 0 || q.swim > .2f ? 8 : 20 - Mathf.Clamp(q.v.x * 24, -8, 8); son.Put(W(sonAt), Wd(ap), Dari_, -8 + giul, noop, Dari_); var side = new Vector2(ap.y, -ap.x) * .002f; son.Touch(0, W(On(da.f[0] - side, .0055f + da.up[0]))); son.Touch(1, W(On(da.f[1] + side, .0055f + da.up[1])));
        me.reach = W(On(q.p - ap * .030f, .052f)); me.reachW = 1; me.grip++; Momjit.Crisp(me, 1); dsMe.Nae(W(On(da.f[0], .006f + da.up[0])), W(On(da.f[1], .006f + da.up[1])), Wd(ap));
    }
    void Son1(float dt) { var q = r.s[1]; var da = dari[1]; var ap = new Vector2(-1, Mathf.Clamp(-q.p.y * .9f, -.5f, .5f)).normalized; him.reach = W(On(q.p - ap * .030f, .052f + da.tong)); him.reachW = Mathf.MoveTowards(him.reachW, 1, dt * 5); him.grip++; Momjit.Crisp(him, .9f); dsHim.Nae(W(On(da.f[1], .006f + da.up[1])), W(On(da.f[0], .006f + da.up[0])), Wd(ap)); him.Go(Hak.Sit(13 + Mathf.Clamp(-q.p.x * 60, -4, 8), .58f, .16f), 3, .85f); him.See(W(On(b1, .01f))); }

    // ── 두는 손 ──
    bool botW; public override void Brain(float skill, float t, ref Vector2 mv, ref bool press, ref float wheel)
    {
        press = false; botR = false; botK = new UnityEngine.InputSystem.Key[0]; if (!live || phase != "축구") return; me_ ??= new ChukMind(0, skill, () => Random.value); me_.Step(r, Time.deltaTime); var d = Vector2.ClampMagnitude(me_.to - garyeo, .05f); if (me_.cha) { chaMal = me_.way; chaT = .10f; } if (chaT > 0) { chaT -= Time.deltaTime; d = chaMal.normalized * .016f; press = chaT < .05f; } if (me_.ppeot) botK = new[] { UnityEngine.InputSystem.Key.Space }; else if (me_.ttui || botW && chaT > 0) { botW = true; botK = new[] { UnityEngine.InputSystem.Key.W }; } if (chaT <= 0) botW = false; if (d.magnitude < .0008f) return; var ox = Slide2(garyeo, .004f, new Vector2(Ttara.Px, 0), .95f); var oy = Slide2(garyeo, .004f, new Vector2(0, Ttara.Px), .95f); mv = new Vector2(Mathf.Clamp(Vector2.Dot(d, ox) / ox.sqrMagnitude, -60, 60), Mathf.Clamp(Vector2.Dot(d, oy) / oy.sqrMagnitude, -60, 60));
    }
    Vector2 chaMal; float chaT;
    protected override void Wipe() { base.Wipe(); live = false; Show_(false); if (dsMe) dsMe.on = false; if (dsHim) dsHim.on = false; Momjit.Crisp(me, 0); Momjit.Crisp(him, 0); Fingers(him, -1, -1); talk.Hint(); me_ = null; }

    // ── 두 다리 ── 발은 땅에 붙어 있다가 몸이 앞서가면 한 발씩 떼서 옮김
    class Dari
    {
        public readonly Vector2[] f = new Vector2[2]; public readonly float[] up = new float[2]; readonly float[] u = { 1, 1 }; readonly Vector2[] a = new Vector2[2], z = new Vector2[2]; public float tong; float chaT; Vector2 chaZ; int chaI, last;
        public void Cha(Vector2 way, Vector2 b) { chaT = .16f; chaI = (f[0] - b).sqrMagnitude < (f[1] - b).sqrMagnitude ? 1 : 0; a[chaI] = f[chaI]; chaZ = b + (way.sqrMagnitude > 1e-6f ? way.normalized : Vector2.zero) * .012f; }
        public void Step(ChukRule.Son_ q, Vector2 b, bool mine, float dt)
        {
            float v = q.v.magnitude; var side = new Vector2(0, -1); for (int i = 0; i < 2; i++) { if (i == chaI && chaT > 0) continue; var home = q.p + side * ((i == 0 ? -1 : 1) * .0078f); if ((f[i] - home).sqrMagnitude > .0064f) { f[i] = home; u[i] = 1; } if (q.pp > 0 || q.swim > .22f) { var want = home + q.way * (i == last ? .020f : -.012f); f[i] = Vector2.Lerp(f[i], want, 1 - Mathf.Exp(-40 * dt)); up[i] = Mathf.Lerp(up[i], 0, 1 - Mathf.Exp(-20 * dt)); u[i] = 1; continue; } if (q.balb && mine && i == 1 - last) { f[i] = Vector2.Lerp(f[i], b, 1 - Mathf.Exp(-30 * dt)); up[i] = Mathf.Lerp(up[i], ChukRule.R * 1.75f, 1 - Mathf.Exp(-30 * dt)); u[i] = 1; continue; } float len = Mathf.Lerp(.006f, .017f, v / .4f); if (u[i] >= 1) { var o = f[i] - home; up[i] = 0; if (o.magnitude > len && (u[1 - i] >= .75f || o.magnitude > len * 1.8f) && (i != last || o.magnitude > len * 1.5f || v < .05f)) { u[i] = 0; a[i] = f[i]; last = i; } else continue; } float T = Mathf.Lerp(.15f, .062f, v / .35f); u[i] = Mathf.Min(1, u[i] + dt / T); z[i] = home + q.v * (T * (1 - u[i])) + (v > .03f ? q.v / v * len * .75f : Vector2.zero); float e = u[i] * u[i] * (3 - 2 * u[i]); f[i] = Vector2.Lerp(a[i], z[i], e); up[i] = Mathf.Sin(u[i] * Mathf.PI) * (.006f + .008f * Mathf.Clamp01(v / .35f)); }
            if (chaT > 0) { chaT -= dt; float e = 1 - chaT / .16f; int i = chaI; var back = a[i] - (chaZ - a[i]) * .35f; f[i] = e < .25f ? Vector2.Lerp(a[i], back, e / .25f) : e < .55f ? Vector2.Lerp(back, chaZ, (e - .25f) / .3f) : chaZ; up[i] = .006f + .012f * Mathf.Clamp01((e - .4f) / .4f); if (chaT <= 0) { u[i] = 0; a[i] = f[i]; } }
            tong = Mathf.Lerp(tong, (up[0] + up[1]) * .16f, 1 - Mathf.Exp(-24 * dt));
        }
    }
}

// 3인칭 몸의 오른손 검지랑 나머지 손가락을 두 다리로. 손등을 위로 하고 손목을 들어서 손가락만 책상에 세움. 팔꿈치는 자에 안 걸리게 들림
[DefaultExecutionOrder(97)]
public class DariSon : MonoBehaviour
{
    [System.NonSerialized] public bool on; [System.NonSerialized] public float mojar, se; readonly Transform[] A = new Transform[2], B = new Transform[2]; Transform U, L, H; readonly Vector3[] at = new Vector3[2]; Vector3 ap; int f = -9; float l0, son; readonly Quaternion[] gyeol = new Quaternion[2];
    public static DariSon On(Component who) { var d = who.GetComponent<DariSon>(); if (d) return d; d = who.gameObject.AddComponent<DariSon>(); foreach (var t in who.GetComponentsInChildren<Transform>(true)) switch (t.name) { case "IdxAL": d.A[0] = t; break; case "IdxBL": d.B[0] = t; break; case "FinAL": d.A[1] = t; break; case "FinBL": d.B[1] = t; break; case "ArmUL": d.U = t; break; case "ArmLL": d.L = t; break; case "HandL": d.H = t; break; } for (int i = 0; i < 2; i++) if (d.A[i] && d.B[i]) { var b0 = who.GetComponentInChildren<Momjit>(); d.gyeol[i] = b0 ? b0.Gyeol(i) : Quaternion.Inverse(d.A[i].rotation) * d.B[i].rotation; } return d; }
    // a는 검지 발, b는 나머지 손가락 발, dir는 팔이 뻗은 쪽
    public void Nae(Vector3 a, Vector3 b, Vector3 dir) { at[0] = a; at[1] = b; ap = dir; ap.y = 0; ap.Normalize(); on = true; f = Time.frameCount; }
    static void Do(Transform t, Vector3 a, Vector3 b) => t.rotation = Quaternion.FromToRotation(a, b) * t.rotation;
    void LateUpdate()
    {
        if (!on || Time.frameCount - f > 2 || !H || !A[1]) { se = 0; return; } se = Mathf.MoveTowards(se, 1, Time.deltaTime * 4); var qU = U.rotation; var qL = L.rotation; var qH = H.rotation; l0 = (B[0].position - A[0].position).magnitude; float len = l0 * 1.95f; var mid0 = (A[0].position + A[1].position) * .5f; son = (mid0 - H.position).magnitude;
        var c = (at[0] + at[1]) * .5f; var k = c - ap * len * .86f + Vector3.up * (len * .46f); var z = (ap * .90f + Vector3.down * .30f).normalized; var w = k - z * son; var s = U.position; float a = (L.position - s).magnitude, b = (H.position - L.position).magnitude; var d = w - s; float D = d.magnitude; mojar = Mathf.Max(0, D - (a + b) * .99f); D = Mathf.Clamp(D, Mathf.Abs(a - b) + .01f, (a + b) * .99f); d.Normalize(); var pole = Vector3.ProjectOnPlane(Vector3.up * .55f + transform.right * .9f - transform.forward * .1f, d).normalized; float cs = Mathf.Clamp((a * a + D * D - b * b) / (2 * a * D), -1, 1); var e = s + (d * cs + pole * Mathf.Sqrt(1 - cs * cs)) * a; Do(U, L.position - s, e - s); Do(L, H.position - L.position, s + d * D - L.position);
        JipSon.Chuk(this, 0, out var z0, out var n0); var n = Vector3.ProjectOnPlane(Vector3.down - ap * .2f, z).normalized; H.rotation = Quaternion.LookRotation(z, n) * Quaternion.Inverse(Quaternion.LookRotation(z0, n0)) * H.rotation; if (se < 1) { U.rotation = Quaternion.Slerp(qU, U.rotation, se); L.rotation = Quaternion.Slerp(qL, L.rotation, se); H.rotation = Quaternion.Slerp(qH, H.rotation, se); }
        for (int i = 0; i < 2; i++) { var o = A[i].position; var d0 = B[i].position - o; float l = d0.magnitude, m = l * .95f; var g = at[i] - o; float G = Mathf.Clamp(g.magnitude, .01f, (l + m) * .99f); g.Normalize(); float q = Mathf.Clamp((l * l + G * G - m * m) / (2 * l * G), -1, 1); var pl = Vector3.ProjectOnPlane(ap + Vector3.up * .3f, g).normalized; var kn = o + (g * q + pl * Mathf.Sqrt(1 - q * q)) * l; A[i].rotation = Quaternion.FromToRotation(d0, kn - o) * A[i].rotation; B[i].rotation = Quaternion.FromToRotation(kn - o, at[i] - B[i].position) * (A[i].rotation * gyeol[i]); }
    }
}
