using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

// 공책 RPG 광산(2027-01-02 사용자: "광맥을 그려놓고 지우개로 골라서 지우는 식으로"). 덕배가 땅속을 색연필로 칠해 두고 지우개를 빌려줌.
// 철, 금, 다이아 광맥이 처음부터 보임. 그중에 세 개만 골라서 지움("지우개 닳으면 끝나는게 아니라 몇개만 골라서"). 긴 철이 짧은 다이아보다 나을 때도 있어서 보고 골라야 함.
// 끝이 뚝 끊긴 광맥은 흙 밑으로 더 이어짐. 깊을수록 꾹꾹 눌러 칠해서 잘 안 지워짐. 박힌 돌은 흔들어 빼고, 옆에서 자는 박쥐를 건드리면 한 덩어리 물고 감
public partial class Gongchaek
{
    static readonly string[] GwN = { "", "철", "금", "다이아" }, GwArt = { "", "r4", "r5", "r6" }; static readonly float[] GwG = { 0, 1, 2.4f, 5 }, GwW = { 0, 15, 12.5f, 10.5f }; static readonly Color[] GwC = { Color.black, new Color(.40f, .48f, .64f), new Color(.98f, .78f, .16f), new Color(.38f, .74f, .95f) };
    public static float[] Gw = { 6.2f, 3, .42f, 34, 1.0f };      // 지우개 반지름(mm), 고르는 개수, 값, 한 번에 지워지는 만큼, 마우스
    // 광맥 한 토막. 거의 다 지우면 덩어리가 튀어나옴
    class Tomak { public int k, ving; public Vector2 p, d; public float left, all; public bool done, hid; }
    readonly List<Tomak> tomak = new List<Tomak>(); byte[] gwK, gwL; short[] gwT; float[] gwH, gwA; Color32[] gwU; readonly List<int> gwPick = new List<int>(); readonly List<(Vector2 p, int v)> gwKan = new List<(Vector2, int)>(); Vector2 gwLean; float gwPress, gwJit;
    class Dol { public Vector2 p; public float r, hp = 1; public Nak d; } readonly List<Dol> dol = new List<Dol>(); readonly List<(Vector2 p, Nak d, TextMeshPro w)> bak = new List<(Vector2, Nak, TextMeshPro)>(); readonly List<(TextMeshPro w, int v)> gwName = new List<(TextMeshPro, int)>(); readonly Dictionary<TextMeshPro, Vector2> nameAt = new Dictionary<TextMeshPro, Vector2>();
    float Px => over.w / (W2 * 2); Vector2 Ja(Vector2 t) => new Vector2((t.x / over.w - .5f) * 2 * W2, (t.y / over.h - .5f) * 2 * H2);
    static float Pn(float x, float y) => Mathf.PerlinNoise(x + 71.3f, y + 19.7f);

    // ── 땅속 그리기 ──
    static readonly Color[] GwO = { new Color32(196, 150, 100, 255), new Color32(158, 110, 70, 255), new Color32(112, 78, 58, 255) };
    const float GwL = -.160f, GwR = .160f, GwT = .070f, GwB = -.108f;
    void Ttang()
    {
        int w = over.w, h = over.h; gwK = new byte[w * h]; gwL = new byte[w * h]; gwT = new short[w * h]; gwH = new float[w * h]; gwA = new float[w * h]; gwU = new Color32[w * h]; gwPick.Clear(); var deep = new float[w * h]; tomak.Clear(); float mm = Px * .001f; float sd = Random.value * 50;
        float l = over.T(new Vector2(GwL, 0)).x, r = over.T(new Vector2(GwR, 0)).x, t = over.T(new Vector2(0, GwT)).y, b = over.T(new Vector2(0, GwB)).y; Color c0 = GwO[0], c1 = GwO[1], c2 = GwO[2], lead = Lead;
        // 광맥. 얕은 데는 철, 가운데는 금, 밑에는 다이아. 가끔 하나씩 엉뚱한 층에 있음
        var ways = new List<(int k, List<Vector2> p)>(); bool Free(Vector2 q, float gap) { if (q.x < GwL + .012f || q.x > GwR - .012f || q.y > GwT - .012f || q.y < GwB + .010f) return false; foreach (var o in ways) foreach (var z in o.p) if ((z - q).sqrMagnitude < gap * gap) return false; return true; }
        void Maek(int k, float hi, float lo, float len, float bend)
        {
            for (int tr = 0; tr < 80; tr++)
            {
                var p = new Vector2(Random.Range(GwL + .015f, GwR - .015f), Random.Range(lo, hi)); float a = (Random.value < .5f ? 0 : 180) + Random.Range(-26f, 26f), v = 0; var q = new List<Vector2>(); float gap = tr < 50 ? .025f : .020f; bool ok = true; for (float s = 0; s < len; s += .001f) { var c = p; if (!Free(c, gap) || c.y > hi + .008f || c.y < lo - .008f) { ok = false; break; } q.Add(c); v += Random.Range(-1f, 1f) * bend; v *= .93f; a += v; float back = Mathf.DeltaAngle(a, Mathf.Abs(Mathf.DeltaAngle(a, 0)) < 90 ? 0 : 180); a += back * .035f; p += new Vector2(Mathf.Cos(a * Mathf.Deg2Rad), Mathf.Sin(a * Mathf.Deg2Rad)) * .001f; }
                if (ok || q.Count > len * 650) { ways.Add((k, q)); return; }
            }
        }
        float Gi(float a, float b_) => Random.Range(a, b_); Maek(3, -.064f, -.092f, Gi(.040f, .066f), 2.1f); Maek(3, -.060f, -.092f, Gi(.026f, .046f), 2.3f); Maek(2, -.004f, -.046f, Gi(.060f, .095f), 1.5f); Maek(2, .004f, -.048f, Gi(.040f, .065f), 1.7f); Maek(1, .052f, .026f, Gi(.100f, .140f), .9f); Maek(1, .052f, .020f, Gi(.060f, .100f), 1.0f); if (Random.value < .5f) Maek(2, .046f, .024f, .030f, 1.5f); else Maek(3, -.012f, -.036f, .024f, 2);
        for (int i = 0; i < ways.Count; i++)
        {
            var (k, q) = ways[i]; float half = GwW[k] * .5f * mm; int n = Mathf.Max(1, Mathf.RoundToInt(q.Count / 12f)), at0 = tomak.Count; for (int j = 0; j < n; j++) { int m = Mathf.Clamp((int)((j + .5f) * q.Count / n), 0, q.Count - 1), e = Mathf.Min(q.Count - 1, m + 4), s = Mathf.Max(0, m - 4); tomak.Add(new Tomak { k = k, ving = i, p = q[m], d = (q[e] - q[s]).normalized }); } if (n > 2 && Random.value < .55f) { int hn = Mathf.Clamp(Mathf.RoundToInt(n * Random.Range(.25f, .5f)), 1, n - 2); bool fr = Random.value < .5f; for (int j = 0; j < hn; j++) tomak[at0 + (fr ? j : n - 1 - j)].hid = true; }
            for (int j = 0; j < q.Count; j++) { var c = over.T(q[j]); float end = Mathf.Min(j, q.Count - 1 - j) * .001f, rad = half * Mathf.Lerp(.55f, 1, Mathf.Clamp01(end / .008f)) * (.80f + .44f * Pn(j * .11f + i * 9, 3)); int R = Mathf.CeilToInt(rad) + 1, id = at0 + Mathf.Min(n - 1, j * n / q.Count); for (int y = -R; y <= R; y++) for (int x = -R; x <= R; x++) { int X = (int)c.x + x, Y = (int)c.y + y; if (X < 0 || Y < 0 || X >= w || Y >= h) continue; float d = rad - new Vector2(X + .5f - c.x, Y + .5f - c.y).magnitude; int o = Y * w + X; if (d <= 0 || d <= deep[o]) continue; deep[o] = d; gwK[o] = (byte)k; gwT[o] = (short)id; } }
        }
        // 옆으로 눕힌 색연필로 쓱쓱. 가로로 눌러 그은 자국이랑 종이 결이 비침
        for (int y = Mathf.Max(0, (int)b - 8); y < Mathf.Min(h, (int)t + 8); y++) for (int x = Mathf.Max(0, (int)l - 8); x < Mathf.Min(w, (int)r + 8); x++)
            {
                int o = y * w + x; float s = (y + x * .34f) / 6.2f + Pn(x * .013f + sd, y * .02f) * 2.2f, id = Mathf.Floor(s), f = Mathf.Abs(s - id - .5f) * 2, rnd = Pn(id * .73f, sd), ex = Pn(id * .9f + sd, 7) * 13; if (x < l + ex - 4 || x > r - ex + 4 || y > t + Pn(x * .05f, sd) * 7 - 4 || y < b + ex * .5f - 3) continue; float de = (t - y) / (t - b) + (Pn(x * .012f, sd + 30) - .5f) * .12f; int o_ = de < .34f ? 0 : de < .68f ? 1 : 2; float edge = Mathf.Min(Mathf.Abs(de - .34f), Mathf.Abs(de - .68f)) * (t - b);
                var c = o_ == 0 ? c0 : o_ == 1 ? c1 : c2; float a = Mathf.Lerp(.60f + .16f * o_, .97f, Mathf.SmoothStep(0, 1, (1 - f) * 1.9f)); c *= .92f + .16f * rnd; float hard = o_ == 0 ? 1 : o_ == 1 ? 1.5f : 2.3f; float gr = Hash(x, y); a *= gr < .22f ? .84f : 1; if (gwK[o] == 0) { gwK[o] = 9; if (edge < 1.1f) { c = Color.Lerp(c, lead, .55f); a = .9f; } }
                else { int k = gwK[o]; float e = deep[o]; var g = GwC[k]; float s2 = (x * .9f - y) / 4.6f + Pn(x * .05f, y * .05f), f2 = Mathf.Abs(s2 - Mathf.Floor(s2) - .5f) * 2; g *= .90f + .16f * Pn(Mathf.Floor(s2) * .8f, k); if (k == 3 && f2 > .86f) g = Color.Lerp(g, Color.white, .7f); if (k == 2 && f2 > .9f) g = Color.Lerp(g, new Color(1, .95f, .6f), .6f); c = e < 1.9f + .7f * Pn(x * .2f, y * .2f) ? lead : g; a = e < 2 ? .95f : Mathf.Lerp(.90f, 1, 1 - f2); hard *= k == 3 ? 1.15f : 1; var m = tomak[gwT[o]]; m.all++; if (m.hid) { c.a = a; gwU[o] = c; gwK[o] = 9; c = o_ == 0 ? c0 : o_ == 1 ? c1 : c2; c *= .92f + .16f * rnd; a = Mathf.Lerp(.60f + .16f * o_, .97f, Mathf.SmoothStep(0, 1, (1 - f) * 1.9f)) * (gr < .22f ? .84f : 1); } }
                gwL[o] = 255; gwH[o] = hard; gwA[o] = a; c.a = a; over.px[o] = c;
            }
        foreach (var m in tomak) m.left = m.all; over.Jjik();
    }
    static float Hash(int x, int y) => ((x * 73856093 ^ y * 19349663) & 255) / 255f;

    // ── 지우개 ── 덕배가 빌려준 것. 파란 종이집에 이름이 적힘
    Transform jiu_, jiuW, jiuT; static Mesh jiuM; Material jiuMat, jipMat, tteMat; const float JiuL = .019f;
    static Mesh Mojun(float w, float d, float c) { var s = new[] { new Vector2(w - c, d), new Vector2(w, d - c), new Vector2(w, c - d), new Vector2(w - c, -d), new Vector2(c - w, -d), new Vector2(-w, c - d), new Vector2(-w, d - c), new Vector2(c - w, d) }; var v = new List<Vector3>(); var f = new List<int>(); var uv = new List<Vector2>(); void Q(Vector3 a, Vector3 b, Vector3 e, Vector3 g, float u0, float u1) { if (Vector3.Dot(Vector3.Cross(b - a, e - a), a + b + e - new Vector3(0, 1.5f, 0)) < 0) { (b, g) = (g, b); } int n = v.Count; v.AddRange(new[] { a, b, e, g }); uv.AddRange(new[] { new Vector2(u0, 0), new Vector2(u1, 0), new Vector2(u1, 1), new Vector2(u0, 1) }); f.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); } for (int i = 0; i < 8; i++) { var a = s[i]; var b = s[(i + 1) % 8]; Q(new Vector3(a.x, 0, a.y), new Vector3(b.x, 0, b.y), new Vector3(b.x, 1, b.y), new Vector3(a.x, 1, a.y), i / 8f, (i + 1) / 8f); } foreach (float y in new[] { 0f, 1f }) for (int i = 1; i < 7; i++) Q(new Vector3(s[0].x, y, s[0].y), new Vector3(s[i].x, y, s[i].y), new Vector3(s[i + 1].x, y, s[i + 1].y), new Vector3(s[0].x, y, s[0].y), 0, 1); var m = new Mesh { name = "지우개" }; m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(f, 0); m.RecalculateNormals(); m.RecalculateBounds(); return m; }
    void Jiu_()
    {
        if (jiu_) return; Material M(Color c, float s) { var m = new Material(woodMat); m.SetTexture("_BaseMap", Texture2D.whiteTexture); m.SetTexture("_BumpMap", null); m.SetColor("_BaseColor", c); m.SetFloat("_Smoothness", s); return m; } jiuMat = M(new Color(.93f, .92f, .88f), .22f); jipMat = M(new Color(.14f, .26f, .62f), .35f); tteMat = M(new Color(.95f, .95f, .93f), .30f);
        jiuM = Mojun(.5f, .5f, .13f); jiu_ = new GameObject("덕배 지우개").transform; jiu_.SetParent(stage, false); jiuW = Put("하얀 데", jiuM, jiuMat, Vector3.zero, jiu_); jiuT = new GameObject("종이집").transform; jiuT.SetParent(jiu_, false); var a = Put("파란 종이", jiuM, jipMat, Vector3.zero, jiuT); a.localScale = new Vector3(.0186f, .0240f, .0116f); var b = Put("흰 줄", jiuM, tteMat, new Vector3(0, .0065f, 0), jiuT); b.localScale = new Vector3(.0188f, .0100f, .0118f); var c = Put("남은 끝", jiuM, jiuMat, new Vector3(0, .0230f, 0), jiuT); c.localScale = new Vector3(.0170f, .0040f, .0102f);
        var x = Word("덕배", Vector2.zero, .075f, new Color32(40, 40, 50, 255)); words.Remove(x); x.transform.SetParent(jiuT, false); x.transform.localPosition = new Vector3(0, .0115f, .0061f); x.transform.localRotation = Quaternion.LookRotation(Vector3.back, Vector3.right); x.renderer.sortingOrder = 0;
    }
    // 마우스 자리에 모서리를 대고, 미는 쪽 반대로 기울음
    void Jiu_(bool down, float dt)
    {
        gwPress = Mathf.MoveTowards(gwPress, down ? 1 : 0, dt * 14); float up = Mathf.Lerp(.010f, 0, gwPress); var ax = new Vector3(-.50f - gwLean.y * .30f, .80f, -.46f + gwLean.x * .30f).normalized; var at = At(cur, up + .0042f * (1 - .25f * gwPress)) + new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)) * gwJit * .0008f; const float len = JiuL;
        jiu_.localPosition = at - ax * .002f; var face = Vector3.ProjectOnPlane(new Vector3(-.55f, .62f, .55f), ax); jiu_.localRotation = Quaternion.LookRotation(face, ax); jiuW.localScale = new Vector3(.0170f, len + .004f, .0102f); jiuT.localPosition = Vector3.up * len; var g = jiu_.localPosition + ax * (len + .013f) + jiu_.localRotation * new Vector3(0, 0, .0062f);
        son.Put(W(g + new Vector3(Gs[0], Gs[1], Gs[2])), stage.TransformDirection(new Vector3(Gs[3], Gs[4], Gs[5])), Son.Pinch, Gs[6], Gs[7], Son.Pinch); gwJit = Mathf.MoveTowards(gwJit, 0, dt * 8);
    }
    public static float[] Gs = { 0, 0, 0, .8f, -.30f, .5f, -45, 20 };

    // ── 지우개똥 ── 문지르는 쪽으로 밀려 나와서 굴러다니다가 끝에 후 불어서 날림
    class Ttong { public Transform t; public Vector3 p, v, w; public float r; public bool on; } readonly List<Ttong> ttong = new List<Ttong>(); int ttongI; static Mesh ttongM; readonly Material[] ttongMat = new Material[4];
    void Ttong_(Vector2 p, Vector2 d, int k, float big = 1)
    {
        if (!ttongM) ttongM = Tube((.0001f, -.5f), (.42f, -.42f), (.5f, 0), (.40f, .42f), (.0001f, .5f)); if (!ttongMat[0]) { var c = new[] { new Color(.42f, .31f, .24f), new Color(.34f, .38f, .48f), new Color(.72f, .58f, .22f), new Color(.42f, .62f, .74f) }; for (int i = 0; i < 4; i++) { ttongMat[i] = new Material(woodMat); ttongMat[i].SetTexture("_BaseMap", Texture2D.whiteTexture); ttongMat[i].SetColor("_BaseColor", c[i]); ttongMat[i].SetFloat("_Smoothness", .1f); } }
        Ttong x; if (ttong.Count < 110) { x = new Ttong { t = Put("지우개똥", ttongM, ttongMat[k], Vector3.zero) }; x.t.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; ttong.Add(x); } else x = ttong[ttongI++ % ttong.Count]; x.t.GetComponent<MeshRenderer>().sharedMaterial = ttongMat[k]; x.on = true; x.t.gameObject.SetActive(true); x.r = Random.Range(.0005f, .0009f) * big; x.t.localScale = new Vector3(x.r * 2, Random.Range(.0022f, .0052f) * big, x.r * 2); var q = p + Random.insideUnitCircle * .004f; x.p = At(q, .001f); var v = d * Random.Range(.02f, .16f) + Random.insideUnitCircle * .05f; x.v = new Vector3(v.y, Random.Range(.02f, .20f), -v.x); x.w = Random.onUnitSphere * 700; x.t.localRotation = Quaternion.Euler(Random.Range(70, 110), Random.value * 360, 0);
    }
    void Ttongs(float dt, bool down, Vector2 d)
    {
        var jp = At(cur); foreach (var x in ttong) { if (!x.on) continue; bool fly = x.p.y > Top + x.r + .0002f || x.v.y > .01f; if (fly) { x.v.y -= 3.2f * dt; x.t.localRotation = Quaternion.AngleAxis(x.w.magnitude * dt, x.w) * x.t.localRotation; } else if (x.v.sqrMagnitude > 0) { x.v *= Mathf.Exp(-16 * dt); if (x.v.magnitude < .004f) x.v = Vector3.zero; var e = x.t.localEulerAngles; x.t.localRotation = Quaternion.Euler(90, e.y + x.v.magnitude * 900 * dt, 0); }
            if (down) { var f = x.p - jp; f.y = 0; if (f.magnitude < .0075f) { x.v = new Vector3(d.y, 0, -d.x) * .8f + f.normalized * .05f; x.v.y = 0; } } x.p += x.v * dt; bool on = Mathf.Abs(x.p.z) < W2 && Mathf.Abs(x.p.x) < H2; if (on && x.p.y < Top + x.r) { x.p.y = Top + x.r; if (x.v.y < 0) x.v.y = x.v.y < -.12f ? -x.v.y * .25f : 0; } if (x.p.y < -.02f || x.p.magnitude > .6f) { x.on = false; x.t.gameObject.SetActive(false); } x.t.localPosition = x.p; }
    }
    void Ttongkkeut() { foreach (var x in ttong) if (x.t) { x.on = false; x.t.gameObject.SetActive(false); } if (jiu_) jiu_.gameObject.SetActive(false); }

    // ── 한 판 ──
    float gwSum; TextMeshPro gwTot; Nak gwMe; int gwFly; int Gap_(float s) => Don(1) == 0 ? 0 : Mathf.RoundToInt(s * Gw[2] * GongGi.Sc(Dd) * Woni);
    IEnumerator Mine_dig()
    {
        phase = "광산"; where = "광산"; fading = false; gwSum = 0; gwFly = 0; gwShow = 0; dol.Clear(); bak.Clear(); gwName.Clear(); nameAt.Clear(); gwKan.Clear(); gwLean = Vector2.zero; gwPress = 0; Ttongkkeut(); int N = (int)Gw[1];
        yield return Flip(() =>
        {
            Ttang(); Word("광산", new Vector2(-.135f, .108f), .14f, Red); for (float x = GwL + .002f; x < GwR - .002f; x += .0042f) { var a = new Vector2(x, GwT + .0005f + Random.Range(-.0006f, .0006f)); page_.Line(a, a + new Vector2(Random.Range(-.0022f, .0030f), Random.Range(.0036f, .0068f)), .0012f, new Color32(70, 140, 60, 255), .9f, true); }
            // 돌이랑 자는 박쥐는 비싼 광맥 바로 옆에
            bool Bin(Vector2 q, float g) { if (q.x < GwL + .014f || q.x > GwR - .014f || q.y < GwB + .012f || q.y > GwT - .016f) return false; foreach (var m in tomak) if ((m.p - q).magnitude < g) return false; foreach (var d in dol) if ((d.p - q).magnitude < .030f) return false; foreach (var d in bak) if ((d.p - q).magnitude < .034f) return false; return true; }
            bool Gyeot(int k, float g, out Vector2 q) { var c = tomak.Where(m => m.k == k).ToList(); q = default; if (c.Count == 0) return false; for (int i = 0; i < 90; i++) { var m = c[Random.Range(0, c.Count)]; q = m.p + new Vector2(-m.d.y, m.d.x) * (Random.value < .5f ? -1 : 1) * g * Random.Range(1f, 1.25f) + m.d * Random.Range(-.006f, .006f); if (Bin(q, g * .97f)) return true; } return false; }
            for (int i = 0; i < 2 + Mathf.Min(2, Dn / 2); i++) if (Gyeot(i % 2 == 0 ? 3 : 2, .0165f, out var q)) bak.Add((q, Flat("bat", q, .027f), Word("쿨쿨", q + new Vector2(.013f, .008f), .050f, new Color32(245, 242, 232, 255)))); foreach (var g in tomak.Where(m => !m.hid).GroupBy(m => m.ving).OrderBy(_ => Random.value).Take(4)) { if (g.Count() < 2) continue; var m = g.ElementAt(Random.Range(0, g.Count())); if (bak.Any(x => (x.p - m.p).magnitude < .022f)) continue; dol.Add(new Dol { p = m.p, r = .0090f, d = Flat("r3", m.p, .026f) }); }
            foreach (var g in tomak.Where(m => !m.hid).GroupBy(m => m.ving)) { var m = g.First(); Vector2 q = default; float bs = 1e9f; foreach (var c in g) for (int i = 0; i < 4; i++) { var n = i < 2 ? new Vector2(-c.d.y, c.d.x) * (i * 2 - 1) * .0155f : c.d * (i * 2 - 5) * (m.k == 3 ? .026f : .019f); var z = c.p + n; float s = -z.y * 5; if (Mathf.Abs(z.x) > GwR - .018f || z.y > GwT - .009f || z.y < GwB + .009f) s += 40; void Mi(Vector2 a, float w) { var e = a - z; e.x *= .62f; s += 30 * Mathf.Clamp01(1 - e.magnitude / w); } foreach (var e in bak) Mi(e.p, .018f); foreach (var e in dol) Mi(e.p, .015f); foreach (var e in gwName) Mi(nameAt[e.w], .018f); foreach (var e in tomak) if (!e.hid) Mi(e.p, .0125f); if (s < bs) { bs = s; q = z; } } var x = Word(GwN[m.k], q, .105f, m.k == 1 ? new Color32(232, 238, 250, 255) : m.k == 2 ? new Color32(255, 226, 90, 255) : new Color32(170, 228, 255, 255)); x.outlineWidth = .26f; x.outlineColor = new Color32(40, 34, 38, 255); gwName.Add((x, g.Key)); nameAt[x] = q; }
            gwMe = Me(new Vector2(-.060f, GwT + .0030f), .034f, false); Hold(gwMe, "pick", .8f).roll = -30; gwMe.Up(.72f); gwTot = Word(Uk(0), new Vector2(.120f, .108f), .14f, Red);
            for (int i = 0; i < N; i++) { var c = new Vector2(.010f + i * .024f, .096f); Vector2 o = c + new Vector2(.0098f, 0); for (int j = 1; j <= 22; j++) { float a = j * 17.2f * Mathf.Deg2Rad; var e = c + new Vector2(Mathf.Cos(a) * 1.02f, Mathf.Sin(a) * .94f) * (.0098f + Random.Range(-.0004f, .0004f)); page_.Line(o, e, .0012f, Red, .85f, true); o = e; } gwKan.Add((c, -1)); }
        });
        Read_(.4f); Jiu_(); jiu_.gameObject.SetActive(true); cur = new Vector2(.03f, .02f); var loop = Resources.Load<AudioClip>("sori/Gongchaek/문지르기"); Malhae(1, "광산", true); talk.Hint("왼쪽 단추", "누른 채 문지르기"); Sibeom.Jjokji(hud, "Gongchaek 광산"); now = "캐기"; botI = -1;
        float mm = Px * .001f, rad = Gw[0] * mm, hot = 0, rush_ = 0, low = 0; bool eh = false; while (true)
        {
            float dt = Time.deltaTime; var was = cur; Move_(Gw[4] * (Held ? Mathf.Lerp(1, .78f, hot) : 1)); var mv = cur - was; float far = mv.magnitude, v = far / Mathf.Max(1e-4f, dt); gwLean = Vector2.Lerp(gwLean, Held ? Vector2.ClampMagnitude(mv / Mathf.Max(1e-4f, dt) * 5, 1) : Vector2.zero, 1 - Mathf.Exp(-18 * dt)); float got = 0, seen = 0; int kind = 0; bool stone = false;
            if (Held && far > 0) { var a = over.T(was); var b = over.T(cur); float step = 2; rush_ += (b - a).magnitude; int n = Mathf.Min(60, (int)(rush_ / step)); rush_ -= n * step; for (int i = 1; i <= n; i++) { var p = Vector2.Lerp(a, b, i / (float)n); var u = Ja(p); Jiut(p, rad, ref got, ref seen, ref kind, ref stone); Dol gone = null; foreach (var d in dol) if ((d.p - u).magnitude < d.r + Gw[0] * .0005f) { stone = true; d.hp -= .0125f; if (Time.time > low) { low = Time.time + .07f; d.d.punch = .35f; d.d.roll = Random.Range(-1f, 1f) * Mathf.Lerp(16, 4, d.hp); d.d.p = d.p + new Vector2(0, -.0115f) + Random.insideUnitCircle * .0012f * (1.3f - d.hp); gwJit = 1; Snd("tok", .35f, Mathf.Lerp(1.1f, 1.6f, d.hp)); cam.Shake(.05f); if (Random.value < .5f) Ttong_(u, mv.normalized, 0, .8f); } if (d.hp <= 0) gone = d; } if (gone != null) Ppop(gone, mv); Bakjwi(u); } over.Jjik(); }
            hot = Mathf.MoveTowards(hot, Held && (got > 0 || stone) ? 1 : 0, dt * 9); if (got > 0 && !stone) { float k = Mathf.Clamp01(got / 260); if (Random.value < .25f + k * .6f) Ttong_(cur + mv.normalized * .005f, mv.normalized, kind == 9 || kind == 0 ? 0 : kind); gwJit = Mathf.Max(gwJit, .25f * k); }
            float vol = Held ? Mathf.Clamp01(v / .32f) * Mathf.Lerp(.25f, 1, hot) : 0; if (loop) Hum(loop, vol * .55f, Mathf.Lerp(.86f, 1.16f, Mathf.Clamp01(v / .7f))); else if (vol > .3f && Time.time > hotAt) { hotAt = Time.time + .09f; Snd("sabak", vol * .5f, Random.Range(.9f, 1.2f)); }
            Jiu_(Held, dt); Ttongs(dt, Held, mv / Mathf.Max(1e-4f, dt)); for (int i = 0; i < tomak.Count; i++) { var m = tomak[i]; if (m.done || m.hid) continue; if (!gwPick.Contains(m.ving) && m.left < m.all * .84f) Goreum(m); if (m.left < m.all * .30f && !dol.Any(d => (d.p - m.p).magnitude < .006f)) Nawa(m); } if (gwPick.Count >= N) { if (tomak.All(m => m.done || !gwPick.Contains(m.ving))) break; if (!eh) { eh = true; talk.Hint("왼쪽 단추", "누른 채 문지르기", "E", "그만 캐기"); } if (Pad.Use) break; } yield return null;
        }
        now = ""; talk.Hint(); for (float t = 0; t < .35f || gwFly > 0; t += Time.deltaTime) { Hush(); Jiu_(false, Time.deltaTime); Ttongs(Time.deltaTime, false, Vector2.zero); yield return null; }
        // 후 불면 지우개똥이 날아가고 캔 자리만 하얗게 남음
        son.Hide(); jiu_.gameObject.SetActive(false); Snd("soom", .5f, 1.2f); yield return Hu(.18f); Snd("blow", .5f, .9f); foreach (var x in ttong) if (x.on) { x.v = new Vector3(Random.Range(.5f, 1.5f), Random.Range(.15f, .7f), Random.Range(-.35f, .35f) - x.p.z * 2); x.w = Random.onUnitSphere * 1400; } yield return Hu(.55f);
        int sum = Gap_(gwSum); G.gold += sum; gwTot.fontSize *= 1.2f; hud.Big(Uk(sum), 1.2f, Gold); Snd("coin", .8f); gwMe.leanV += 6; gwMe.sqV += 10; last = $"광산 {sum}억, 토막 {tomak.Count(m => m.done)}/{tomak.Count}, 다이아 {tomak.Count(m => m.done && m.k == 3)}"; Bogo(last); yield return Hu(1.2f); Ttongkkeut(); fading = true; if (sum >= 200) yield return Done("mine");
    }
    float hotAt; IEnumerator Hu(float s) { for (float t = 0; t < s; t += Time.deltaTime) { Ttongs(Time.deltaTime, false, Vector2.zero); yield return null; } }
    // 지우개 바닥이 닿은 데를 한 겹 걷어 냄. 종이 결 사이에 낀 건 더 늦게 지워지고 흐린 자국이 남음
    void Jiut(Vector2 p, float rad, ref float got, ref float seen, ref int kind, ref bool stone)
    {
        int w = over.w, h = over.h, R = Mathf.CeilToInt(rad); float wear = 0; for (int y = -R; y <= R; y++) for (int x = -R; x <= R; x++) { int X = (int)p.x + x, Y = (int)p.y + y; if (X < 0 || Y < 0 || X >= w || Y >= h) continue; int o = Y * w + X; int l = gwL[o]; if (l == 0 || gwK[o] != 9 && Mot(tomak[gwT[o]].ving)) continue; float d = new Vector2(X + .5f - p.x, Y + .5f - p.y).magnitude; if (d > rad) continue; float by = Gw[3] * (d < rad * .6f ? 1 : Mathf.InverseLerp(rad * 1.06f, rad * .6f, d)) / gwH[o] * (Hash(Y, X) < .30f ? .62f : 1.1f); int to = Mathf.Max(0, l - Mathf.Max(1, (int)(by + Hash(X + Time.frameCount, Y)))); float gone = (l - to) / 255f; gwL[o] = (byte)to; wear += gone * gwH[o]; var k = gwK[o]; if (k != 9) { tomak[gwT[o]].left -= gone; kind = k; } if (to == 0 && gwU[o].a > 0) { Deureo(o); continue; } float a = gwA[o] * (to / 255f); over.px[o].a = (byte)Mathf.Max(a * 255, k == 9 ? 9 : 14); } got += wear;
    }
    bool Mot(int ving) => gwPick.Count >= (int)Gw[1] && !gwPick.Contains(ving);
    // 흙 밑에 있던 광맥 한 점이 드러남
    void Deureo(int o) { over.px[o] = gwU[o]; gwA[o] = gwU[o].a / 255f; gwU[o].a = 0; gwK[o] = (byte)tomak[gwT[o]].k; gwL[o] = 255; tomak[gwT[o]].hid = false; }
    // 하나 고름. 빨간 동그라미에 그 덩어리가 그려지고, 다 고르면 나머지 광맥은 흙빛으로 묻힘
    void Goreum(Tomak m)
    {
        int i = gwPick.Count; gwPick.Add(m.ving); gwKan[i] = (gwKan[i].p, m.ving); var d = Flat(GwArt[m.k], gwKan[i].p, .0155f); d.punch = 2; Snd("tok", .6f, 1.1f); if (gwPick.Count < (int)Gw[1]) return; for (int o = 0; o < gwT.Length; o++) { if (gwK[o] == 9 || gwK[o] == 0) continue; var t = tomak[gwT[o]]; if (!t.done && !gwPick.Contains(t.ving)) { var c = (Color)over.px[o]; float a = c.a; c = Color.Lerp(c, GwO[gwH[o] < 1.3f ? 0 : gwH[o] < 2 ? 1 : 2], .74f); c.a = a; over.px[o] = c; } } over.Jjik(); foreach (var x in gwName.Where(x => !gwPick.Contains(x.v)).ToArray()) { Unword(x.w); gwName.Remove(x); } foreach (var b in bak) b.w.alpha = .5f;
    }
    // 박힌 돌이 흔들리다가 쏙 빠짐
    void Ppop(Dol d, Vector2 mv) { dol.Remove(d); Snd("pop", .6f, .8f); Snd("tak", .5f, .7f); cam.Punch(.2f); for (int i = 0; i < 5; i++) Ttong_(d.p, Random.insideUnitCircle, 0, 1.5f); var x = d.d; x.still = false; x.p = d.p + new Vector2(0, -.010f); x.Up(.8f); x.punch = .8f; StartCoroutine(Gulleo(x, mv.sqrMagnitude > 0 ? mv.normalized : Vector2.right)); }
    IEnumerator Gulleo(Nak x, Vector2 d) { var p = x.p; for (float t = 0; t < .7f && x.t; t += Time.deltaTime) { float u = t / .7f; x.p = p + d * .055f * u; x.high = .035f * Mathf.Abs(Mathf.Sin(u * Mathf.PI * 1.5f)) * (1 - u * .6f); x.roll = -360 * u * Mathf.Sign(d.x + .01f); yield return null; } if (x.t) x.Out(6); }
    void Bakjwi(Vector2 u)
    {
        for (int i = bak.Count - 1; i >= 0; i--) { var (p, d, w) = bak[i]; if ((p - u).magnitude > .0108f) continue; bak.RemoveAt(i); Unword(w); d.still = false; d.p = p + new Vector2(0, -.013f); d.Up(.85f); d.walk = 1.6f; d.punch = 1; gwJit = 1; var near = tomak.Where(m => !m.done && !m.hid && (m.p - p).magnitude < .034f).OrderBy(m => (m.p - p).sqrMagnitude).FirstOrDefault(); if (near != null) { near.done = true; Ssak(near); Ieo(near); Hold(d, GwArt[near.k], .62f); if (!gwPick.Contains(near.ving) && gwPick.Count < (int)Gw[1]) Goreum(near); } Snd("flap", .7f); Snd("와작", .5f, 1.3f); cam.Shake(.35f); Rumble(.5f, .12f); for (int k = 0; k < 7; k++) Ttong_(u, Random.insideUnitCircle, 0, 1.4f); Malhae(1, "광산박쥐", true); StartCoroutine(Nalla(d)); }
    }
    IEnumerator Nalla(Nak d) { var p = d.p; float s = p.x > 0 ? -1 : 1; for (float t = 0; t < 1.1f && d.t; t += Time.deltaTime) { float u = t / 1.1f; d.p = p + new Vector2(s * .16f * u + Mathf.Sin(t * 11) * .012f, .06f * u); d.high = .012f + .10f * u * u; d.flip = s > 0 ? 1 : -1; yield return null; } if (d.t) d.Out(8); }
    // 토막 하나가 다 드러남. 덩어리가 벌떡 일어났다가 합계로 날아감
    void Nawa(Tomak m)
    {
        m.done = true; gwFly++; Ssak(m); Ieo(m); float g = GwG[m.k]; gwSum += g; if (m.k == 3) Thud(.05f); cam.Punch(m.k == 3 ? .45f : m.k == 2 ? .25f : .12f); Snd(m.k > 1 ? "ting" : "tak", m.k > 1 ? .6f : .7f, .9f + .12f * m.k + Random.Range(0, .08f)); for (int i = 0; i < 2 + m.k * 2; i++) Ttong_(m.p, Random.insideUnitCircle, m.k, 1.1f); if (tomak.All(x => x.ving != m.ving || x.done)) foreach (var x in gwName.Where(x => x.v == m.ving).ToArray()) { Unword(x.w); gwName.Remove(x); } if (m.k == 3 && tomak.Count(x => x.done && x.k == 3) == 1) Malhae(1, "다이아", true); StartCoroutine(Deong(m, g)); if (gwMe != null) { gwMe.sqV += 9; gwMe.leanV += Random.Range(-4f, 4f); }
    }
    // 옆에 묻혀 있던 같은 광맥이 드러남
    void Ieo(Tomak m) { foreach (int i in new[] { tomak.IndexOf(m) - 1, tomak.IndexOf(m) + 1 }) if (i >= 0 && i < tomak.Count && tomak[i].hid && tomak[i].ving == m.ving) { var z = tomak[i]; for (int o = 0; o < gwT.Length; o++) if (gwU[o].a > 0 && gwT[o] == i) Deureo(o); z.hid = false; for (int j = 0; j < 8; j++) Ttong_(z.p, Random.insideUnitCircle, 0, 1.2f); Snd("rustle", .35f, 1.3f); if (!deoMal) { deoMal = true; Malhae(1, "광산더있음", true); } } }
    bool deoMal; void Ssak(Tomak m) { for (int o = 0; o < gwT.Length; o++) if (gwK[o] == m.k && gwL[o] > 0 && tomak[gwT[o]] == m) { gwL[o] = 0; over.px[o].a = 14; } over.Jjik(); }
    IEnumerator Deong(Tomak m, float g)
    {
        var p0 = m.p + new Vector2(0, -.010f); var o = Draw_(GwArt[m.k], p0, m.k == 3 ? .030f : .027f); o.Up(.9f); o.stand = .55f; o.mix = o.mixTo = 1; o.punch = 1.4f; for (float t = 0; t < .34f; t += Time.deltaTime) { float u = t / .34f; o.high = .020f * Mathf.Sin(u * Mathf.PI); yield return null; } var p1 = new Vector2(.120f, .092f); for (float t = 0; t < .36f; t += Time.deltaTime) { float u = t / .36f; u *= u; o.p = Vector2.Lerp(p0, p1, u); o.high = .05f * Mathf.Sin(u * Mathf.PI); o.size = Mathf.Lerp(.027f, .014f, u); o.roll = -200 * u; yield return null; } o.Out(14); gwShow += g; Text(gwTot, Uk(Gap_(gwShow))); Snd("coin", .45f, 1 + .07f * m.k); StartCoroutine(Kong(gwTot)); gwFly--;
    }
    float gwShow; IEnumerator Kong(TextMeshPro x) { for (float t = 0; t < .16f && x; t += Time.deltaTime) { x.transform.localScale = Vector3.one * (1 + .25f * Mathf.Sin(t / .16f * Mathf.PI)); yield return null; } if (x) x.transform.localScale = Vector3.one; }

    // 시험 손. 솜씨가 좋으면 비싼 것부터 결대로, 나쁘면 가까운 것부터 대충
    int gwB = -1; float gwBt; void Kaegi(float skill, ref Vector2 mv, ref bool press)
    {
        if (gwB < 0 || gwB >= tomak.Count || tomak[gwB].done) { gwB = -1; float bs = -99; for (int i = 0; i < tomak.Count; i++) { var m = tomak[i]; if (m.done || m.hid || Mot(m.ving)) continue; float s = (gwPick.Contains(m.ving) ? 20 : 0) + skill * .5f * tomak.Where(x => x.ving == m.ving && !x.hid).Sum(x => GwG[x.k]) - (m.p - cur).magnitude * 60 + Random.value * (1 - skill) * 4; if (bak.Any(x => (x.p - m.p).magnitude < .016f)) s -= skill * 4; if (s > bs) { bs = s; gwB = i; } } gwBt = Time.time; } if (gwB < 0) return; var q = tomak[gwB]; var n = new Vector2(-q.d.y, q.d.x); float u = Time.time * Mathf.Lerp(15, 21, skill), off = Mathf.Lerp(.0095f, .0016f, skill); var to = q.p + q.d * Mathf.Sin(u) * .0075f + n * (Mathf.Sin(u * .37f) * off + (Mathf.PerlinNoise(Time.time * 2, 3) - .5f) * off); bool near = (cur - q.p).magnitude < .016f; mv = M_(cur, near ? to : q.p, near ? .55f : .3f, 60); press = near;
    }
}
