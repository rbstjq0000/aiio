using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;

// 공책 RPG의 종이 쪽. 종합장, 연필, 낙서가 눕고 일어서고 걷는 것, 종이에 긋고 지우기, 글씨, 장 넘기기, 연필 끝으로 고르기
// 종이 자리는 (u 오른쪽, v 위쪽) 미터. 판에서는 x가 v, -z가 u
public partial class Gongchaek
{
    public Material flatMat, cutMat, pageMat, coverMat, steelMat, pencilMat, woodMat, leadMat, redMat; public Texture2D blank; public Texture2D[] grounds; public string names; public Mesh quad; public Transform chair0, chair1; Vector3 c0;
    const float W2 = .1765f, H2 = .1255f, Top = .0122f; static Vector3 At(Vector2 p, float y = 0) => new Vector3(p.y, Top + y, -p.x); static Quaternion Rise(float s) => Quaternion.LookRotation(Vector3.Slerp(Vector3.down, Vector3.right, s), Vector3.Slerp(Vector3.right, Vector3.up, s));
    static readonly Color32 Lead = new Color32(58, 58, 64, 255), Red = new Color32(210, 40, 44, 255), Blue = new Color32(46, 70, 170, 255), Dirt = new Color32(142, 98, 60, 255);

    // ── 종이 한 겹 ── 바탕이 있으면 종이, 없으면 그 위에 얹는 투명한 겹
    public class Jong
    {
        public readonly int w, h; public readonly Color32[] px, clean; public readonly Texture2D tex; readonly float hw, hh; readonly bool open; bool dirty; public bool live;
        public Jong(int w, int h, Color32[] from, float hw = W2, float hh = H2) { this.w = w; this.h = h; this.hw = hw; this.hh = hh; open = from == null; clean = from ?? new Color32[w * h]; px = (Color32[])clean.Clone(); tex = new Texture2D(w, h, TextureFormat.RGBA32, true) { anisoLevel = 8, wrapMode = TextureWrapMode.Clamp }; tex.SetPixels32(px); tex.Apply(); }
        public Vector2 T(Vector2 p) => new Vector2((p.x / hw * .5f + .5f) * w, (p.y / hh * .5f + .5f) * h);
        public void Line(Vector2 a, Vector2 c, float wide, Color32 k, float dark = .9f, bool rough = false) { Vector2 s = T(a), e = T(c); float r = wide / (hw * 2) * w; int n = Mathf.Max(1, (int)((e - s).magnitude / Mathf.Max(.8f, r * .4f))); for (int i = 0; i <= n; i++) Dab_(Vector2.Lerp(s, e, i / (float)n), r, k, dark, rough); dirty = live = true; }
        void Dab_(Vector2 p, float r, Color32 k, float dark, bool rough)
        {
            int R = Mathf.CeilToInt(r); for (int y = -R; y <= R; y++) for (int x = -R; x <= R; x++)
                {
                    int X = (int)p.x + x, Y = (int)p.y + y; if (X < 0 || Y < 0 || X >= w || Y >= h) continue; float m = Mathf.Clamp01(r + .5f - new Vector2(X + .5f - p.x, Y + .5f - p.y).magnitude) * dark; if (rough) { int g = (X * 73856093 ^ Y * 19349663) & 255; m *= g < 80 ? .12f : .75f; } ref var o = ref px[Y * w + X];
                    if (open) { byte q = (byte)(m * 255); if (q > o.a || q > 100) { o.r = k.r; o.g = k.g; o.b = k.b; if (q > o.a) o.a = q; } } else { o.r = (byte)(o.r + (k.r - o.r) * m); o.g = (byte)(o.g + (k.g - o.g) * m); o.b = (byte)(o.b + (k.b - o.b) * m); }
                }
        }
        public int Rub(Vector2 at, float r) { var p = T(at); r = r / (hw * 2) * w; int R = Mathf.CeilToInt(r), n = 0; for (int y = -R; y <= R; y++) for (int x = -R; x <= R; x++) { int X = (int)p.x + x, Y = (int)p.y + y; if (X < 0 || Y < 0 || X >= w || Y >= h || x * x + y * y > r * r) continue; ref var o = ref px[Y * w + X]; if (open && o.a > 0) n++; o = clean[Y * w + X]; } dirty = true; return n; }
        public void Jjik() => dirty = live = true;
        public void Wipe() { System.Array.Copy(clean, px, px.Length); dirty = true; live = false; }
        public void Fade(int by) { if (!live) return; live = false; for (int i = 0; i < px.Length; i++) if (px[i].a > 0) { px[i].a = (byte)Mathf.Max(0, px[i].a - by); live = true; } dirty = true; }
        public void Send() { if (!dirty) return; dirty = false; tex.SetPixels32(px); tex.Apply(true); }
    }

    // ── 낙서 하나 ──
    class Nak
    {
        public Transform t; public MeshRenderer r; public int cell; public bool mine, still; public Nak on, arm; public Transform shade; public bool ot, ip; public Vector2 off; public float hold; public Color hue; public Vector2 p; public float size = .05f, high, stand, standTo, mix, mixTo, flash, fade = 1, fadeTo = 1, walk, phase, lean, leanV, leanTo, sq = 1, sqV, punch, yaw, roll, flip = 1, dark, seed, fadeBy = 4; public Color tone = Color.white; public System.Action<Nak> gone;
        public void Hit(float k) { leanV += 9 * k; sqV -= 7 * Mathf.Abs(k); } public Nak Up(float s = 1) { standTo = s; mixTo = 1; return this; } public Nak Now() { stand = standTo; mix = mixTo; fade = fadeTo; return this; } public void Out(float by = 4) { fadeTo = 0; fadeBy = by; gone = x => { }; }
    }
    readonly List<Nak> all = new List<Nak>(); readonly List<TextMeshPro> words = new List<TextMeshPro>(); Dictionary<string, int> cells; MaterialPropertyBlock mpb; Mesh card; Material myFlat, myCut, shadeMat, sheetMat; Jong page_, over; Transform page, overT, groundT, sheet, pencil, pen, dice; Transform[] diceTxt; Material groundMat; float groundMix, groundTo, fadeT; int Cell(string n) => cells[n];
    Nak Draw_(string n, Vector2 p, float size) { var o = Put("낙서", card, flatMat, Vector3.zero); var r = o.GetComponent<MeshRenderer>(); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.lightProbeUsage = UnityEngine.Rendering.LightProbeUsage.Off; var x = new Nak { t = o, r = r, mine = n == "나" && GongGi.Mine(out _, out _), p = p, size = size, seed = Random.value * 9 }; int e = System.Array.IndexOf(Ots, n); if (e >= 0) { x.ot = true; x.cell = e; } else x.cell = Cell(n == "나" ? "me0" : n); all.Add(x); return x; }
    // 입는 것이랑 무기점 무기는 그림판이 따로 있음(blender/nakseo.py ot. 차례가 같아야 함)
    static readonly string[] Ots = "nbow staff dagger gsword wbow tstaff surik ysword mbow sstaff claw boxv batc bonev firev kingv band potm mask whood crown jbone jwing jlace inkb".Split(' '); Material otFlat, otCut;
    // 색만 바꾼 놈. 번쩍일 때 말고는 늘 그 색이 돎
    static Nak Hue_(Nak x, Color? c, float k = .55f) { if (c is Color h) { x.hold = h.maxColorComponent < .2f ? .74f : k; x.hue = h; } return x; }
    // 나. 든 무기랑 입은 갑옷, 모자까지. 내가 그린 그림 위에 얹음
    Nak Me(Vector2 p, float size, bool mu = true) { var x = Draw_("나", p, size); if (mu) Hold(x, GongGi.Now.art, .82f).roll = -24; Dress(x); return x; }
    void Dress(Nak x)
    {
        foreach (var o in all.Where(o => o.on == x && o.ip).ToArray()) Rub_(o); Nak Put_(string art, float size, Vector2 off) { var a = Draw_(art, x.p, x.size * size); a.on = x; a.ip = true; a.off = off; a.mix = a.mixTo = 1; return a; } var k = GongGi.Mine(out _, out _) ? GongGi.Kkok : new Vector2(0, .90f);
        if (G.wear > 0) Put_(GongGi.W.art, .44f, new Vector2(k.x * .5f, .17f)); if (G.hat > 0) { var m = GongGi.M; Put_(m.art, .42f, new Vector2(k.x, k.y - m.eop - m.cb * .42f)); }
    }
    Nak Hold(Nak on, string n, float size = .75f) { if (on.arm != null) { Rub_(on.arm); on.arm = null; } if (n == null) return null; var a = Draw_(n, on.p, on.size * size); a.on = on; a.mix = a.mixTo = 1; on.arm = a; return a; }
    void Rub_(Nak x) { if (x == null) return; if (x.arm != null) Rub_(x.arm); foreach (var o in all.Where(o => o.on == x && o.ip).ToArray()) Rub_(o); if (x.t) Destroy(x.t.gameObject); if (x.shade) Destroy(x.shade.gameObject); all.Remove(x); }
    Nak Pop(string n, Vector2 p, float high, float size, float sec = .5f, float stand = 1) { var x = Draw_(n, p, size); x.standTo = stand; x.mixTo = 1; x.Now(); x.high = high; x.punch = 1.2f; StartCoroutine(After(sec, () => { if (x.t) x.Out(6); })); return x; }
    void Pose_(Nak x, float dt, int i)
    {
        x.stand = Mathf.MoveTowards(x.stand, x.standTo, dt * 5.5f); x.mix = Mathf.MoveTowards(x.mix, x.mixTo, dt * 2.6f); x.fade = Mathf.MoveTowards(x.fade, x.fadeTo, dt * x.fadeBy); x.flash = Mathf.MoveTowards(x.flash, 0, dt * 5); if (x.flash < x.hold) { x.flash = x.hold; x.tone = x.hue; } x.punch = Mathf.MoveTowards(x.punch, 0, dt * 6); int n = Mathf.Max(1, Mathf.CeilToInt(dt / .008f)); float h = dt / n; for (int k = 0; k < n; k++) { x.leanV += ((x.leanTo - x.lean) * 520 - 13 * x.leanV) * h; x.lean += x.leanV * h; x.sqV += ((1 - x.sq) * 620 - 15 * x.sqV) * h; x.sq += x.sqV * h; } x.phase += dt * 15 * Mathf.Max(.3f, x.walk);
        Quaternion q; Vector3 at; float s = x.size * (1 + .30f * x.punch); if (x.on != null) { var o = x.on; q = o.t.localRotation * Quaternion.Euler(0, 0, x.roll); float wag = Mathf.Sin(o.phase + 1.2f * o.flip) * .085f * o.walk; if (x.ip) { x.flip = o.flip; at = o.t.localPosition + o.t.localRotation * new Vector3((o.flip * x.off.x + o.lean * x.off.y * x.off.y) * o.size, x.off.y * o.size * o.sq, -.0003f); x.sq = o.sq; } else at = o.t.localPosition + o.t.localRotation * new Vector3(o.flip * .30f * o.size + o.lean * .17f * o.size, (.42f + wag) * o.size * o.sq, -.0006f); x.stand = o.stand; x.fadeTo = o.fadeTo; x.fade = o.fade; } else { float u = Mathf.SmoothStep(0, 1, x.stand) * .94f; q = Quaternion.Euler(0, x.yaw, 0) * Rise(u); var c = At(x.p, .0004f + i * .000006f + x.high); q = q * Quaternion.Euler(0, 0, x.roll); var up = Quaternion.Euler(0, x.yaw, 0) * Rise(u) * Vector3.up * (s * .5f); at = x.still ? c : u > .02f ? c + up - q * Vector3.up * (s * .5f) : c - q * Vector3.up * (s * .5f); if (u > .02f && !x.still) at = Vector3.Lerp(c - q * Vector3.up * (s * .5f), at, Mathf.Clamp01(u * 1.2f)); }
        x.t.localPosition = at; x.t.localRotation = q; x.t.localScale = new Vector3(s * x.flip, s, s); bool up_ = x.stand > .02f; x.r.sharedMaterial = x.mine ? (up_ ? myCut : myFlat) : x.ot ? (up_ ? otCut : otFlat) : up_ ? cutMat : flatMat; x.r.sortingOrder = up_ ? 0 : 4 + Mathf.Min(i, 60);
        mpb.SetVector("_Cell", x.mine ? new Vector4(0, 0, 1, 0) : x.ot ? new Vector4(x.cell % 5 / 5f, 1 - (x.cell / 5 + 1) / 5f, 1 / 5f, 0) : new Vector4(x.cell % 8 / 8f, 1 - (x.cell / 8 + 1) / 8f, 1 / 8f, 0)); mpb.SetVector("_A", new Vector4(x.mix, x.flash, x.fade, x.seed)); mpb.SetVector("_B", new Vector4(x.lean, x.sq, x.walk, x.phase)); mpb.SetVector("_T", new Vector4(x.tone.r, x.tone.g, x.tone.b, .90f - x.dark)); x.r.SetPropertyBlock(mpb);
        bool sh = up_ && x.on == null && !x.still; if (sh && !x.shade) { x.shade = Put("그늘", quad, shadeMat, Vector3.zero); x.shade.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; x.shade.GetComponent<MeshRenderer>().sortingOrder = 3; } if (x.shade) { x.shade.gameObject.SetActive(sh); float k = Mathf.Clamp01(1 - x.high / .16f); x.shade.localPosition = At(x.p, .0003f); x.shade.localRotation = Rise(0); x.shade.localScale = new Vector3(x.size * Mathf.Lerp(1.1f, .72f, k), x.size * Mathf.Lerp(.5f, .34f, k), 1); mpb.SetVector("_Cell", new Vector4(0, 0, 1, 0)); mpb.SetVector("_A", new Vector4(0, 0, x.fade * Mathf.Lerp(.35f, 1, k) * x.stand, 0)); mpb.SetVector("_B", new Vector4(0, 1, 0, 0)); mpb.SetVector("_T", new Vector4(0, 0, 0, 1)); x.shade.GetComponent<MeshRenderer>().SetPropertyBlock(mpb); }
    }

    // ── 만들어 두는 것 ──
    public static Mesh Tube(params (float r, float y)[] s) { const int N = 6; var v = new List<Vector3>(); var f = new List<int>(); for (int k = 0; k + 1 < s.Length; k++) for (int i = 0; i < N; i++) { float a = i * Mathf.PI / 3, c = (i + 1) * Mathf.PI / 3; Vector3 P(float g, (float r, float y) q) => new Vector3(Mathf.Cos(g) * q.r, q.y, Mathf.Sin(g) * q.r); int n = v.Count; v.AddRange(new[] { P(a, s[k]), P(a, s[k + 1]), P(c, s[k + 1]), P(c, s[k]) }); f.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); } var m = new Mesh(); m.SetVertices(v); m.SetTriangles(f, 0); m.uv = new Vector2[v.Count]; m.RecalculateNormals(); m.RecalculateBounds(); return m; }
    static Mesh Loop() { const int A = 18, B = 6; var v = new List<Vector3>(); var f = new List<int>(); for (int i = 0; i <= A; i++) for (int j = 0; j <= B; j++) { float a = i * 2 * Mathf.PI / A, c = j * 2 * Mathf.PI / B, r = .0085f + .0007f * Mathf.Cos(c); v.Add(new Vector3(Mathf.Cos(a) * r, Mathf.Sin(a) * r, Mathf.Sin(c) * .0007f)); if (i < A && j < B) { int k = i * (B + 1) + j; f.AddRange(new[] { k, k + B + 1, k + 1, k + 1, k + B + 1, k + B + 2 }); } } var m = new Mesh(); m.SetVertices(v); m.SetTriangles(f, 0); m.uv = new Vector2[v.Count]; m.RecalculateNormals(); m.RecalculateBounds(); return m; }
    static Mesh Card() { const int A = 8, B = 10; var v = new List<Vector3>(); var uv = new List<Vector2>(); var f = new List<int>(); for (int j = 0; j <= B; j++) for (int i = 0; i <= A; i++) { v.Add(new Vector3(i / (float)A - .5f, j / (float)B, 0)); uv.Add(new Vector2(i / (float)A, j / (float)B)); if (i < A && j < B) { int k = j * (A + 1) + i; f.AddRange(new[] { k, k + A + 1, k + 1, k + 1, k + A + 1, k + A + 2 }); } } var m = new Mesh { name = "낙서" }; m.SetVertices(v); m.SetUVs(0, uv); m.SetTriangles(f, 0); m.RecalculateNormals(); m.bounds = new Bounds(new Vector3(0, .5f, 0), Vector3.one * 2.4f); return m; }
    Transform Stick(string n, float len, Material body, float r, Transform up = null) { var o = new GameObject(n).transform; o.SetParent(up ? up : stage, false); Put("심", Tube((.0001f, 0), (r * .30f, .0045f)), leadMat, Vector3.zero, o); Put("나무", Tube((r * .30f, .0045f), (r, .015f)), woodMat, Vector3.zero, o); Put("몸", Tube((r, .015f), (r, len), (0, len)), body, Vector3.zero, o); return o; }
    Transform Layer(string n, Material m, float y, int order, bool all_ = true) { var o = Put(n, card, m, At(new Vector2(0, -H2), y)); o.localRotation = Rise(0); o.localScale = new Vector3(W2 * 2, H2 * 2, 1); var r = o.GetComponent<MeshRenderer>(); r.sortingOrder = order; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return o; }
    void Tint(Transform o, float mix, float fade, float bright = .90f) { mpb.SetVector("_Cell", new Vector4(0, 0, 1, 0)); mpb.SetVector("_A", new Vector4(mix, 0, fade, 0)); mpb.SetVector("_B", new Vector4(0, 1, 0, 0)); mpb.SetVector("_T", new Vector4(1, 1, 1, bright)); o.GetComponent<MeshRenderer>().SetPropertyBlock(mpb); }
    protected override void Set()
    {
        mpb = new MaterialPropertyBlock(); var ns = names.Split((char[])null, System.StringSplitOptions.RemoveEmptyEntries); cells = new Dictionary<string, int>(); for (int i = 0; i < ns.Length; i++) cells[ns[i]] = i; card = Card(); var cube = GameObject.CreatePrimitive(PrimitiveType.Cube); var cm = cube.GetComponent<MeshFilter>().sharedMesh; Destroy(cube); void Box(string n, Vector3 at, Vector3 s, Material m) { var o = Put(n, cm, m, at); o.localScale = s; } Box("겉장", new Vector3(0, .0012f, 0), new Vector3(.258f, .0020f, .360f), coverMat); Box("종이 뭉치", new Vector3(0, .0070f, 0), new Vector3(.251f, .0098f, .353f), woodMat);
        page_ = new Jong(blank.width, blank.height, blank.GetPixels32()); over = new Jong(640, 456, null); var pm = new Material(pageMat); pm.SetTexture("_BaseMap", page_.tex); page = Put("펼친 장", quad, pm, new Vector3(0, .0121f, 0)); page.localRotation = Rise(0); page.localScale = new Vector3(W2 * 2, H2 * 2, 1);
        groundMat = new Material(flatMat); groundMat.SetTexture("_Line", Texture2D.blackTexture); groundMat.SetFloat("_Boil", 0); groundT = Layer("바닥 칠", groundMat, .0001f, 1); var om = new Material(flatMat); om.SetTexture("_Line", over.tex); om.SetFloat("_Boil", .12f); overT = Layer("얹은 겹", om, .0002f, 2);
        var soft = new Texture2D(64, 64, TextureFormat.RGBA32, false) { wrapMode = TextureWrapMode.Clamp }; for (int y = 0; y < 64; y++) for (int x = 0; x < 64; x++) { float d = new Vector2(x - 31.5f, y - 31.5f).magnitude / 32; soft.SetPixel(x, y, new Color(0, 0, 0, .46f * Mathf.SmoothStep(1, 0, d))); } soft.Apply(); shadeMat = new Material(flatMat); shadeMat.SetTexture("_Line", soft); shadeMat.SetFloat("_Boil", 0);
        sheetMat = new Material(flatMat); sheetMat.SetFloat("_Boil", 0); sheetMat.SetFloat("_Solid", 1); sheetMat.SetFloat("_ZW", 1); sheet = new GameObject("넘기는 장").transform; sheet.SetParent(stage, false); sheet.localPosition = new Vector3(H2, Top + .0009f, 0); var s_ = Put("종이", card, sheetMat, new Vector3(-H2 * 2, 0, 0), sheet); s_.localRotation = Rise(0); s_.localScale = new Vector3(W2 * 2, H2 * 2, 1); s_.GetComponent<MeshRenderer>().sortingOrder = 80; Tint(s_, 0, 1, 1); sheet.gameObject.SetActive(false);
        var lo = Loop(); for (int i = 0; i < 26; i++) Put("스프링", lo, steelMat, new Vector3(H2 - .001f, .0085f, (i - 12.5f) * .0134f)); pencil = Stick("연필", .150f, pencilMat, .0040f); pen = Stick("빨간 볼펜", .130f, redMat, .0042f);
        dice = new GameObject("대왕연필").transform; dice.SetParent(stage, false); var body = Stick("몸", .150f, pencilMat, DR, dice); body.localRotation = Quaternion.Euler(-90, 0, 0); body.localPosition = new Vector3(0, 0, .072f); diceTxt = new Transform[6]; for (int k = 0; k < 6; k++) { var q = Quaternion.Euler(0, 0, 60 * k); var x = Word("", Vector2.zero, .150f, new Color32(150, 26, 30, 255)); words.Remove(x); x.transform.SetParent(dice, false); x.transform.localRotation = q * Rise(0); x.transform.localPosition = q * Vector3.up * (DR * .866f + .00025f) + Vector3.forward * (k % 2 == 0 ? .013f : -.021f); diceTxt[k] = x.transform; }
        otFlat = new Material(flatMat); otCut = new Material(cutMat); foreach (var m in new[] { otFlat, otCut }) { m.SetTexture("_Line", Geurim.Get("Gong/otL")); m.SetTexture("_Col", Geurim.Get("Gong/otC")); }
        Mine_(); Bed(); c0 = chair0.localPosition; Cover();
    }
    void Mine_() { if (!GongGi.Mine(out var l, out var c)) return; if (!myFlat) { myFlat = new Material(flatMat); myCut = new Material(cutMat); } foreach (var m in new[] { myFlat, myCut }) { m.SetTexture("_Line", l); m.SetTexture("_Col", c); } }
    void Bed() { pencil.localPosition = new Vector3(-.05f, .0040f, -.222f); pencil.localRotation = Quaternion.Euler(0, 8, 90); pen.localPosition = new Vector3(.10f, .0042f, .225f); pen.localRotation = Quaternion.Euler(0, -14, 90); dice.localPosition = new Vector3(.045f, DR, .235f); dice.localRotation = Quaternion.Euler(0, 74, 0); }
    void Cover() { Wash(); Draw_("king", new Vector2(0, .022f), .115f); Draw_("나", new Vector2(-.105f, -.050f), .070f); Draw_("bat", new Vector2(.115f, .045f), .055f); Draw_("ddong", new Vector2(.115f, -.055f), .055f); Word("마왕 잡기", new Vector2(0, .103f), .16f, Red); }

    // ── 글씨 ── 한 자씩 삐뚤게
    TextMeshPro Word(string s, Vector2 p, float size, Color c, bool left_ = false, float stand = 0, float high = 0)
    {
        var x = new GameObject("글씨").AddComponent<TextMeshPro>(); x.font = hud.font ? hud.font : talk.font; x.fontSize = size; x.color = c; x.alignment = left_ ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center; x.textWrappingMode = TextWrappingModes.NoWrap; x.rectTransform.sizeDelta = new Vector2(.3f, .03f); x.rectTransform.pivot = new Vector2(left_ ? 0 : .5f, .5f); x.transform.SetParent(stage, false); x.transform.localPosition = At(p, .0009f + high); x.transform.localRotation = Rise(stand); x.renderer.sortingOrder = stand > 0 ? 1 : 70; x.fontStyle = FontStyles.Bold; if (stand > 0) { x.outlineWidth = .28f; x.outlineColor = new Color32(255, 252, 240, 255); } words.Add(x); Text(x, s); return x;
    }
    static void Text(TextMeshPro x, string s)
    {
        if (!x || x.text == s && s != "") return; x.text = s; x.ForceMeshUpdate(); var inf = x.textInfo; for (int i = 0; i < inf.characterCount; i++) { var c = inf.characterInfo[i]; if (!c.isVisible) continue; var v = inf.meshInfo[c.materialReferenceIndex].vertices; int k = c.vertexIndex; var mid = (v[k] + v[k + 2]) / 2; float h = (v[k + 1] - v[k]).magnitude; var q = Quaternion.Euler(0, 0, Random.Range(-6f, 6f)); float g = Random.Range(.93f, 1.10f); var o = new Vector3(0, Random.Range(-.06f, .06f) * h, 0); for (int j = 0; j < 4; j++) v[k + j] = mid + o + q * (v[k + j] - mid) * g; } x.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices);
    }
    Material tagMat; Transform Tag_(TextMeshPro x, float w, float h)
    {
        if (!tagMat) { const int A = 128, B = 64; var g = new Texture2D(A, B, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; for (int y = 0; y < B; y++) for (int i = 0; i < A; i++) { float e = Mathf.Min(Mathf.Min(i, A - 1 - i), Mathf.Min(y, B - 1 - y)) + Mathf.PerlinNoise(i * .13f, y * .13f) * 3; g.SetPixel(i, y, e < 5 ? new Color(0, 0, 0, 0) : e < 8.5f ? new Color(.17f, .16f, .19f, 1) : new Color(.99f, .98f, .94f, 1)); } g.Apply(); tagMat = new Material(cutMat); tagMat.SetTexture("_Line", g); tagMat.SetTexture("_Col", g); tagMat.SetFloat("_Boil", .25f); }
        var o = Put("쪽지", card, tagMat, Vector3.zero); o.SetParent(x.transform, false); o.localRotation = Quaternion.identity; o.localPosition = new Vector3(0, -h * .5f, .0004f); o.localScale = new Vector3(w, h, 1); o.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; Tint(o, 1, 1, .92f); return o;
    }
    void Unword(TextMeshPro x) { words.Remove(x); if (x) Destroy(x.gameObject); }
    void Wash() { foreach (var x in all.ToArray()) Rub_(x); all.Clear(); foreach (var x in words) if (x) Destroy(x.gameObject); words.Clear(); page_.Wipe(); over.Wipe(); groundMix = groundTo = 0; hero = null; foreach (var o in junk) if (o) Destroy(o); junk.Clear(); }
    readonly List<GameObject> junk = new List<GameObject>();
    void Ground(int k) { groundMat.SetTexture("_Col", grounds[k]); groundTo = 1; }

    protected override void Idle() => Paper_(Time.deltaTime);
    void Paper_(float dt)
    {
        if (mpb == null || !page) return; Lean_(); int i = 0; for (int k = all.Count - 1; k >= 0; k--) if (all[k].gone != null && all[k].fade <= 0) Rub_(all[k]); foreach (var x in all) if (x.on == null) Pose_(x, dt, i++); foreach (var x in all) if (x.on != null) Pose_(x, dt, i++);
        groundMix = Mathf.MoveTowards(groundMix, groundTo, dt * 1.1f); Tint(groundT, groundMix, .70f); groundT.gameObject.SetActive(groundMix > 0); if (fading && (fadeT += dt) > .05f) { fadeT = 0; over.Fade(fadeBy); } Tint(overT, 0, 1); overT.gameObject.SetActive(over.live); page_.Send(); over.Send();
    }
    bool fading; int fadeBy = 14;

    // ── 눈 ── 읽을 때는 위에서, 싸울 때는 종이 바닥 가까이
    static readonly Vector3 E0 = new Vector3(-.205f, .345f, 0), E1 = new Vector3(-.004f, .012f, 0); float lean_; Vector2 leanTo_; bool read; void Read_(float sec) { read = true; cam.To(E0, E1, 46, sec, .3f); lean_ = Time.time + sec; }
    void Lean_() { if (!read || Time.time < lean_ || now == "") return; leanTo_ = Vector2.Lerp(leanTo_, cur, 1 - Mathf.Exp(-7 * Time.deltaTime)); var d = new Vector3(leanTo_.y * .22f, 0, -leanTo_.x * .34f); cam.Move(E0 + d, E1 + d * .72f); }
    void Low(float sec) { read = false; cam.To(new Vector3(-.340f, .192f, 0), new Vector3(.036f, .036f, 0), 42, sec, .3f); }
    void Near_(float sec) { read = false; cam.To(new Vector3(-.225f, .215f, 0), new Vector3(-.012f, .006f, 0), 42, sec, .3f); }

    // ── 장 넘기기 ── 지금 종이를 사진 찍어서 그 장을 넘김. 넘어가는 동안 밑에 새 장을 그림
    Camera shot; RenderTexture rt; void Snap()
    {
        if (SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null) return;
        if (!shot) { shot = new GameObject("종이 사진").AddComponent<Camera>(); shot.transform.SetParent(stage, false); shot.transform.localPosition = new Vector3(0, .14f, 0); shot.transform.localRotation = Rise(0); shot.orthographic = true; shot.orthographicSize = H2 * stage.lossyScale.x; shot.nearClipPlane = .01f; shot.farClipPlane = 60; shot.clearFlags = CameraClearFlags.SolidColor; shot.backgroundColor = Color.white; shot.enabled = false; rt = new RenderTexture(1024, 728, 24, RenderTextureFormat.ARGBHalf); shot.targetTexture = rt; shot.aspect = W2 / H2; } shot.Render(); sheetMat.SetTexture("_Line", rt);
    }
    IEnumerator Flip(System.Action build)
    {
        string was = phase; now = ""; son.Hide(); Bed(); foreach (var x in all) { x.standTo = 0; x.walk = 0; x.high = 0; } if (all.Any(x => x.stand > .1f)) { Snd("fold", .3f, 1.4f); yield return new WaitForSeconds(.2f); } phase = "넘기기"; Snap(); sheet.localRotation = Quaternion.identity; sheet.gameObject.SetActive(true); Wash(); build(); var seo = all.Select(x => (x, x.standTo)).ToList(); foreach (var (x, _) in seo) x.standTo = 0;      // 새 그림은 앞 장이 다 넘어간 다음에 일어남. 먼저 서면 종이를 뚫고 나옴
        bool dwi = false; Snd("chak", .5f, .8f); Snd("rustle", .5f, .9f); StartCoroutine(Reach(him, W(new Vector3(-.02f, .05f, .10f)), .16f));
        for (float x = 0; x < .5f; x += Time.deltaTime) { float u = Mathf.SmoothStep(0, 1, x / .5f); sheet.localRotation = Quaternion.Euler(0, 0, -188 * u); if (!dwi && Vector3.Dot(sheet.up, Lens.transform.position - sheet.position) < 0) { dwi = true; sheetMat.SetTexture("_Line", blank); }      // 뒷면은 빈 종이
            if (seo != null && u > .62f) { foreach (var (n, to) in seo) if (n.standTo == 0) n.standTo = to; seo = null; } him.reach = sheet.GetChild(0).TransformPoint(new Vector3(-.3f, .08f, 0)); yield return null; } if (seo != null) foreach (var (n, to) in seo) if (n.standTo == 0) n.standTo = to; sheet.gameObject.SetActive(false); StartCoroutine(Let(him)); phase = was;
    }

    // ── 연필 끝 ── 마우스가 간 만큼 그대로 감
    public static float[] T_ = { -.40f, .82f, -.58f, .022f, .8f, -.30f, .5f, -45, 20, 0, 0, 0, .70f, .22f, -.17f, -.03f, 0 }; Vector2 cur; float nibY; void Move_(float gain = 1) { var m = Slide2(new Vector2(cur.y, -cur.x), Top, Pad.Stroke(), gain); cur += new Vector2(-m.y, m.x); cur = new Vector2(Mathf.Clamp(cur.x, -W2 + .003f, W2 - .003f), Mathf.Clamp(cur.y, -H2 + .003f, H2 - .010f)); }
    void Nib(bool down, bool hand = true) { nibY = Mathf.MoveTowards(nibY, down ? 0 : .007f, Time.deltaTime * .12f); var at = At(cur, nibY); var ax = new Vector3(T_[0], T_[1], T_[2]).normalized; pencil.localPosition = at; pencil.localRotation = Quaternion.FromToRotation(Vector3.up, ax); if (!hand) { son.Hide(); return; } var g = at + ax * T_[3]; son.Put(W(g + new Vector3(T_[9], T_[10], T_[11])), stage.TransformDirection(new Vector3(T_[4], T_[5], T_[6])), Son.Pinch, T_[7], T_[8], Son.Pinch); }
    void Pen_(Vector2 p, float lean = .5f, float up = 0) { var ax = new Vector3(lean, 1, .30f).normalized; pen.localPosition = At(p, up); pen.localRotation = Quaternion.FromToRotation(Vector3.up, ax); him.reachW = Mathf.MoveTowards(him.reachW, 1, Time.deltaTime * 8); him.reach = W(At(p, up) + ax * .058f); }

    class Spot { public Vector2 p; public float r = .024f; public Nak d; public TextMeshPro t; public string a, b; public bool off; }
    readonly List<Spot> spots = new List<Spot>(); int over_ = -1;
    Spot Place(string art, string word, Vector2 p, float size, string a, string b, bool off = false) { var s = new Spot { p = p, a = a, b = b, off = off, r = size * .5f + .004f }; if (art != null) { s.d = Draw_(art, p + new Vector2(0, -size * .5f), size); s.d.mix = s.d.mixTo = off ? 0 : 1; s.d.standTo = .55f; s.d.still = true; if (off) s.d.fade = s.d.fadeTo = .4f; } if (word != null) s.t = Word(word, p + new Vector2(0, art != null ? -size * .5f - .009f : 0), .085f, off ? new Color(.5f, .5f, .55f, .8f) : new Color32(44, 42, 50, 255)); spots.Add(s); return s; }
    // 연필로 하나 골라 동그라미 치기
    IEnumerator Choose(string what)
    {
        now = "고르기"; over_ = -1; bool armed = false; Read_(.4f); talk.Hint("마우스", "연필 옮기기", "왼쪽 단추", what); while (true)
        {
            Move_(); Nib(false); int best = -1; float bd = 9; for (int i = 0; i < spots.Count; i++) { float d = (spots[i].p - cur).magnitude - spots[i].r; if (d < .004f && d < bd) { bd = d; best = i; } } if (best != over_) { over_ = best; if (best >= 0) { Snd("sagak", .22f, 1.5f); hud.Tag(spots[best].a, spots[best].b); if (spots[best].d != null) spots[best].d.sqV += 3; } else hud.Tag(); } for (int i = 0; i < spots.Count; i++) if (spots[i].d != null) { spots[i].d.leanTo = i == best ? .06f * Mathf.Sin(Time.time * 7) : 0; spots[i].d.walk = i == best ? .7f : 0; }
            Peek(Time.deltaTime); if (!Held) armed = true; if (armed && Click) { if (best >= 0 && !spots[best].off) { picked = best; break; } if (best >= 0) { Snd("tuk", .3f, .7f); Malhae(1, Mot(spots[best].a)); } } yield return null;
        }
        now = ""; talk.Hint(); var s = spots[picked]; var c = s.p; Bogo($"고름 {where}: {s.a}"); Snd("sagak", .6f); fading = false; for (float t = 0; t < .26f; t += Time.deltaTime) { float a = t / .26f * 7.2f, a0 = Mathf.Max(0, a - .9f); Vector2 P(float g) => c + new Vector2(Mathf.Cos(g + 1.8f), Mathf.Sin(g + 1.8f)) * (s.r * (1.04f + .02f * g)); over.Line(P(a0), P(a), .0011f, Lead, .85f, true); cur = P(a); Nib(true); yield return null; } hud.Tag(); if (s.d != null) { s.d.punch = 1; s.d.walk = 0; s.d.leanTo = 0; } yield return new WaitForSeconds(.12f);
    }
    // 못 고르는 데를 눌렀을 때. 까닭마다 딴 말
    string Mot(string a) => where is "무기점" or "방어구점" ? "아직못삼" : where == "캐쉬샵" ? "샀음" : where == "전직" ? "전직모자람" : where == "오늘" ? "안그린데" : a == J.boss ? "잠김" : "종치겠다";
    void Clear_() { spots.Clear(); hud.Tag(); }

    // 덕배가 볼펜으로 그려 넣음. 선이 먼저 그어지고, 색이 칠해지고, 벌떡 일어남
    IEnumerator Born(Nak x, float sec = .5f, float stand = 1)
    {
        x.fade = 0; x.fadeTo = 1; x.fadeBy = 1 / sec; Snd("sagak", .5f, 1.1f); for (float t = 0; t < sec; t += Time.deltaTime) { Pen_(x.p + new Vector2(Mathf.Cos(t * 34), Mathf.Sin(t * 29)) * x.size * .32f); if (Random.value < .1f) Snd("sagak", .25f, Random.Range(1, 1.4f)); yield return null; } x.fadeBy = 4; StartCoroutine(Let(him)); Bed(); x.mixTo = 1; Snd("rustle", .35f, 1.7f); yield return new WaitForSeconds(.28f); x.p += new Vector2(0, -x.size * .5f * 0); x.standTo = stand; x.sqV += 9; Snd("fold", .6f, 1.1f); yield return new WaitForSeconds(.22f);
    }
}
