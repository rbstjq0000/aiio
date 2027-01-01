using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

// 칠판(2027-01-01 사용자: "칠판 분필낙서가능, 분필지우개 사용가능, 드르륵거리면서 그리는거도 구현"). 칠판 전체에 그리고 지움. 적혀 있던 알림장 글씨도 지워짐
// 왼쪽 단추는 긋기. 오른쪽 단추는 분필을 세워서 밀기: 걸렸다 튀었다 해서 드르르륵 점선이 됨(stick-slip). 빠를수록 점이 벌어짐
// 그은 것은 토막(Geut) 하나하나로 적어 둠. 같은 토막이면 어느 컴퓨터에서든 똑같이 그려져서 동네에서는 이것만 주고받음(Iyagi/DongChil.cs)
public struct Geut { public byte mo, sae, him, hae; public ushort x0, y0, x1, y1; }      // mo 0 긋기, 1 드르륵 한 번, 2 지우개, 3 끼익(소리만), 4 그만. 자리는 칠판을 65535로 나눈 것

public static class BunpilPan
{
    public const float X0 = -1.95f, Z0 = .755f, NW = 3.70f, NH = 1.19f, Y0 = 4.1605f; public const int W = 2800, H = 900, TW = 200, TH = 450, NX = W / TW, NY = H / TH; const float K = W / NW; const int GR = 512;
    public static readonly Color32[] Col = { new Color32(244, 242, 234, 255), new Color32(246, 222, 96, 255), new Color32(240, 142, 166, 255), new Color32(136, 196, 236, 255) };
    public static Color32[] px; static byte[] gr; public static readonly bool[] deo = new bool[NX * NY]; public static readonly List<Geut> jeok = new List<Geut>(); static int geurin; static readonly List<Rect> bin = new List<Rect>();
    public static ushort Qx(float x) => (ushort)Mathf.RoundToInt(Mathf.Clamp01((x - X0) / NW) * 65535); public static ushort Qy(float z) => (ushort)Mathf.RoundToInt(Mathf.Clamp01((z - Z0) / NH) * 65535); public static Vector2 Jari(ushort x, ushort y) => new Vector2(X0 + x / 65535f * NW, Z0 + y / 65535f * NH);
    public static void Biugi() { px = null; jeok.Clear(); geurin = 0; }      // 새 판. 다시 열 때 처음 글씨부터
    // 이야기에서 날짜를 덮어 쓸 때처럼 처음부터 지워져 있을 데
    public static void Jiul(Rect r) { if (!bin.Contains(r)) bin.Add(r); if (px != null) Bichul(r); } public static void JiulEopsi() => bin.Clear();
    static void Bichul(Rect r) { int a = Mathf.Max(0, (int)((r.xMin - X0) * K)), b = Mathf.Min(W, (int)((r.xMax - X0) * K)), c = Mathf.Max(0, (int)((r.yMin - Z0) * K)), d = Mathf.Min(H, (int)((r.yMax - Z0) * K)); for (int y = c; y < d; y++) for (int x = a; x < b; x++) px[y * W + x].a = 0; for (int i = 0; i < deo.Length; i++) deo[i] = true; }
    public static void Yeolgi()
    {
        if (gr == null) { gr = new byte[GR * GR]; var r = new System.Random(7); for (int y = 0; y < GR; y++) for (int x = 0; x < GR; x++) gr[y * GR + x] = (byte)(255 * Mathf.Clamp01((float)r.NextDouble() * .62f + Mathf.PerlinNoise(x * .34f + 3, y * .34f + 9) * .52f - .08f)); }
        for (int i = 0; i < deo.Length; i++) deo[i] = true; if (px != null) return; px = new Color32[W * H]; geurin = 0; var b = Resources.Load<TextAsset>("Chilpan/geul");
        if (b) { var t = new Texture2D(2, 2, TextureFormat.RGBA32, false); if (t.LoadImage(b.bytes) && t.width == W && t.height == H) { var s = t.GetPixels32(); for (int i = 0; i < s.Length; i++) { int m = Mathf.Max(s[i].r, s[i].g, s[i].b); if (m < 14) continue; px[i] = new Color32((byte)(s[i].r * 244 / m), (byte)(s[i].g * 242 / m), (byte)(s[i].b * 236 / m), (byte)(m * 225 / 255)); } } UnityEngine.Object.Destroy(t); }
        foreach (var r in bin) Bichul(r);
    }
    // 적고 그림. 장면이 안 열려 있으면 적어만 둠
    public static void Neotgi(Geut g) { if (g.mo > 2) return; jeok.Add(g); if (jeok.Count > 90000) { int n = 20000; jeok.RemoveRange(0, n); geurin = Mathf.Max(0, geurin - n); } }
    // 밀린 것을 조금씩 그림. 늦게 들어와서 한꺼번에 몇천 토막이 와도 안 멈춤
    public static float Mireotdeon(float ms = 5) { if (px == null) return 0; float j = 0, t0 = Time.realtimeSinceStartup; while (geurin < jeok.Count) { j += Geurigi(jeok[geurin++]); if ((geurin & 7) == 0 && (Time.realtimeSinceStartup - t0) * 1000 > ms) break; } return j; }
    static float Geurigi(Geut g) { float a = g.x0 / 65535f * W, b = g.y0 / 65535f * H, c = g.x1 / 65535f * W, d = g.y1 / 65535f * H; if (g.mo == 2) return Munji(a, b, c, d, g.him / 255f); Jul(a, b, c, d, g.mo == 1 ? 3.9f : 3.5f, g.him / 255f, Col[g.sae & 3], g.hae); return 0; }
    static void Deo(int x0, int y0, int x1, int y1) { for (int y = Mathf.Max(0, y0) / TH; y <= Mathf.Min(H - 1, y1) / TH; y++) for (int x = Mathf.Max(0, x0) / TW; x <= Mathf.Min(W - 1, x1) / TW; x++) deo[y * NX + x] = true; }
    // 분필 한 줄. 칠판 결(gr)의 솟은 데부터 묻고, 세게 누를수록 골까지 참. 분필 끝이 고르지 않아서 줄 따라 결이 남
    static void Jul(float ax, float ay, float bx, float by, float r, float him, Color32 c, int hae)
    {
        float dx = bx - ax, dy = by - ay, L2 = dx * dx + dy * dy, L = Mathf.Sqrt(L2), ux = L > .01f ? dx / L : 1, uy = L > .01f ? dy / L : 0; int x0 = Mathf.Max(0, (int)(Mathf.Min(ax, bx) - r - 1)), x1 = Mathf.Min(W - 1, (int)(Mathf.Max(ax, bx) + r + 2)), y0 = Mathf.Max(0, (int)(Mathf.Min(ay, by) - r - 1)), y1 = Mathf.Min(H - 1, (int)(Mathf.Max(ay, by) + r + 2));
        for (int y = y0; y <= y1; y++) for (int x = x0; x <= x1; x++)
        {
            float px_ = x - ax, py = y - ay, t = L2 > .01f ? Mathf.Clamp01((px_ * dx + py * dy) / L2) : 0, ex = px_ - dx * t, ey = py - dy * t, d = Mathf.Sqrt(ex * ex + ey * ey) / r; if (d > 1.1f) continue;
            float s = py * ux - px_ * uy, h = gr[(y & GR - 1) * GR + (x & GR - 1)] / 255f, p = him * (1.10f - d * d * .5f) * (.86f + .14f * Mathf.Sin(s * 2.3f + hae * .41f)), a = Mathf.Clamp01((p - h) * 4.5f + .25f) * Mathf.Clamp01((1.1f - d) * 3.2f); int A = (int)(a * 240); if (A < 6) continue;
            ref var q = ref px[y * W + x]; if (A > q.a) { if (q.a < 30) { q = c; } else { float k = A / 255f; q.r = (byte)Mathf.Lerp(q.r, c.r, k); q.g = (byte)Mathf.Lerp(q.g, c.g, k); q.b = (byte)Mathf.Lerp(q.b, c.b, k); } q.a = (byte)A; } else if (A > 60) { float k = A / 255f * .6f; q.r = (byte)Mathf.Lerp(q.r, c.r, k); q.g = (byte)Mathf.Lerp(q.g, c.g, k); q.b = (byte)Mathf.Lerp(q.b, c.b, k); }
        }
        Deo(x0, y0, x1, y1);
    }
    // 지우개. 조금 기울여 세워 쥔 네모가 지나감. 한 번에는 흐려지기만 하고 두어 번 문질러야 깨끗함. 지우개가 더러우면 허옇게 번짐(meok)
    public const float GiL = .065f, GiS = .023f, GiGak = 68; static float Munji(float ax, float ay, float bx, float by, float meok)
    {
        float c = Mathf.Cos(GiGak * Mathf.Deg2Rad), s = Mathf.Sin(GiGak * Mathf.Deg2Rad), l = GiL * K, w = GiS * K, L = Mathf.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay)); int n = Mathf.Max(1, Mathf.CeilToInt(L / 4.5f)), ex = Mathf.CeilToInt(c * l + s * w), ey = Mathf.CeilToInt(s * l + c * w); long ppae = 0; float hz = meok * 34;
        for (int k = 1; k <= n; k++)
        {
            float cx = Mathf.Lerp(ax, bx, k / (float)n), cy = Mathf.Lerp(ay, by, k / (float)n); for (int y = Mathf.Max(0, (int)cy - ey); y <= Mathf.Min(H - 1, (int)cy + ey); y++) for (int x = Mathf.Max(0, (int)cx - ex); x <= Mathf.Min(W - 1, (int)cx + ex); x++)
            {
                float u = x - cx, v = y - cy, p = u * c + v * s, q = v * c - u * s; if (p > l || p < -l || q > w || q < -w) continue; ref var e = ref px[y * W + x]; int g = gr[(y & GR - 1) * GR + (x & GR - 1)]; if (e.a > 0) { int a = Mathf.Max(0, (int)(e.a * (g < 34 ? .93f : .79f) - .4f)); ppae += e.a - a; e.a = (byte)a; }
                if (hz > 2) { float t = hz * (.35f + .65f * (g / 255f)) * (.6f + .4f * Mathf.Sin(p * .31f + 1.3f)); if (e.a < t) { if (e.a < 12) { e.r = 214; e.g = 219; e.b = 210; } e.a = (byte)Mathf.Min(t, e.a + 3); } }
            }
        }
        Deo((int)Mathf.Min(ax, bx) - ex, (int)Mathf.Min(ay, by) - ey, (int)Mathf.Max(ax, bx) + ex, (int)Mathf.Max(ay, by) + ey); return ppae / 255f;
    }
}

// 분필 소리. 진짜 녹음(docs/소리출처.md)을 조각내서 씀. 긋는 소리는 이어 틀고, 톡은 드르륵 튈 때마다 제때 하나씩 얹음(화면 장 수랑 상관없이 고르게)
public class BunpilSori : MonoBehaviour
{
    static float[][] geut, tok, kki; static float[] jiu; static float bi = 1;
    static float[] Deu(string n) { var c = Resources.Load<AudioClip>("sori/Chilpan/" + n); if (!c) return new float[64]; var d = new float[c.samples * c.channels]; c.GetData(d, 0); bi = c.frequency / (float)AudioSettings.outputSampleRate; if (c.channels == 1) return d; var m = new float[c.samples]; for (int i = 0; i < m.Length; i++) m[i] = d[i * c.channels]; return m; }
    public static BunpilSori New(Transform up) { if (geut == null) { geut = new[] { Deu("긋기0"), Deu("긋기1") }; jiu = Deu("지우개"); tok = Array.ConvertAll(new[] { "톡0", "톡1", "톡3", "톡4", "톡6", "톡8" }, Deu); kki = new[] { Deu("끼익0"), Deu("끼익1") }; } var g = new GameObject("분필 소리"); g.transform.SetParent(up, false); var s = g.AddComponent<BunpilSori>(); var a = g.AddComponent<AudioSource>(); a.spatialBlend = 0; a.Play(); return s; }
    struct Mok { public float[] d; public double p; public float st, g; public long t; }
    readonly Mok[] v = new Mok[20]; readonly ConcurrentQueue<Mok> ham = new ConcurrentQueue<Mok>(); long n; volatile float gl, gr, keu, st = 1; volatile int mo; float cl, cr, ck, cs = 1; double pg; long iT; int sr = 48000;
    void Awake() => sr = AudioSettings.outputSampleRate;
    // 매 장. keu는 긋는 소리 크기, pal은 빠르기
    public void Haneun(Vector3 at, int mo, float keu, float pal) { this.mo = mo; this.keu = keu; st = pal; var c = Camera.main; float g = 1, p = 0; if (c) { var d = at - c.transform.position; float f = d.magnitude; g = Mathf.Clamp01(1.25f / Mathf.Max(1.25f, f)) * Mathf.Clamp01((15 - f) / 5); p = f > .1f ? Vector3.Dot(d / f, c.transform.right) * .55f : 0; } gl = g * Mathf.Min(1, 1 - p); gr = g * Mathf.Min(1, 1 + p); }
    public void Tok(float g, float pal = 1, double dwi = 0) { var d = tok[Random.Range(0, tok.Length)]; ham.Enqueue(new Mok { d = d, st = pal * Random.Range(.94f, 1.07f) * bi, g = g, t = System.Threading.Interlocked.Read(ref n) + (long)(dwi * sr) }); }
    // 드르륵. t는 밀기 시작하고 몇 초째에 튀었나. 시작할 때 Deureuk0
    public void Deureuk0() => iT = System.Threading.Interlocked.Read(ref n) + sr / 40; public void Deureuk(double t, float g) { var d = tok[Random.Range(0, tok.Length)]; ham.Enqueue(new Mok { d = d, st = Random.Range(.96f, 1.16f) * bi, g = g * Random.Range(.75f, 1.1f), t = iT + (long)(t * sr) }); }
    public void Kkiik(float g) { var d = kki[Random.Range(0, kki.Length)]; float p = Random.Range(.92f, 1.1f) * bi; for (int i = 0; i < 2; i++) ham.Enqueue(new Mok { d = d, st = p * (1 + i * .03f), g = g, t = System.Threading.Interlocked.Read(ref n) + i * (long)(d.Length / p * .8f) }); }
    void OnAudioFilterRead(float[] o, int ch)
    {
        while (ham.TryDequeue(out var q)) for (int i = 0; i < v.Length; i++) if (v[i].d == null) { v[i] = q; break; }
        var g = mo == 2 ? jiu : geut[mo == 1 ? 1 : 0]; if (g == null || g.Length < 100) return; long t = n; int N = o.Length / ch; float TL = gl, TR = gr, TK = keu, TS = st * bi;
        for (int k = 0; k < N; k++)
        {
            cl += (TL - cl) * .002f; cr += (TR - cr) * .002f; ck += (TK - ck) * (TK > ck ? .004f : .0015f); cs += (TS - cs) * .002f; pg += cs; if (pg >= g.Length - 1) pg %= g.Length - 1; int a = (int)pg; float f = (float)(pg - a), s = (g[a] + (g[a + 1] - g[a]) * f) * ck;
            for (int i = 0; i < v.Length; i++) { if (v[i].d == null || v[i].t > t + k) continue; int b = (int)v[i].p; if (b >= v[i].d.Length - 1) { v[i].d = null; continue; } f = (float)(v[i].p - b); s += (v[i].d[b] + (v[i].d[b + 1] - v[i].d[b]) * f) * v[i].g; v[i].p += v[i].st; }
            if (s > .9f || s < -.9f) s = Mathf.Sign(s) * (.9f + .1f * (1 - 1 / (1 + (Mathf.Abs(s) - .9f) * 10))); o[k * ch] += s * cl; if (ch > 1) o[k * ch + 1] += s * cr;
        }
        System.Threading.Interlocked.Add(ref n, N);
    }
}

// 한 사람이 쥔 분필이랑 지우개. 나는 직접 움직이고, 남 것은 온 토막대로 보여 줌
public class BunpilJwi : MonoBehaviour
{
    public Transform stick, er; public BunpilSori sori; public float gil = .07f; public Vector2 jari; public float t; int col = -1; public static readonly Dictionary<int, BunpilJwi> nam = new Dictionary<int, BunpilJwi>(); Vector2 was; float hopT; int mo;
    public static BunpilJwi New(Transform up) { var b = new GameObject("분필 쥔 것").AddComponent<BunpilJwi>(); b.transform.SetParent(up, false); b.stick = Stuff.One.Make("chalk", b.transform, 1); b.er = Stuff.One.Make("eras", b.transform, 1); b.stick.gameObject.SetActive(false); b.er.gameObject.SetActive(false); b.sori = BunpilSori.New(b.transform); return b; }
    public void Sae(int c) { if (c == col) return; col = c; foreach (var r in stick.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = Stuff.One.Plain(BunpilPan.Col[c], .1f); } public void Keugi() => stick.localScale = new Vector3(1, gil / .07f, 1);
    public static Vector3 At(Vector2 p, float off = 0) => Ch.V(p.x, BunpilPan.Y0 - off, p.y);
    public static Quaternion GiRot => Quaternion.AngleAxis(-BunpilPan.GiGak, Vector3.forward) * Quaternion.LookRotation(Vector3.up, Vector3.forward);
    // 남이 그은 것이 옴
    public void Watda(Geut g, Transform mom)
    {
        if (g.mo == 4) { t = -1; return; } var p = BunpilPan.Jari(g.x1, g.y1); if (g.mo == 3) { sori.Kkiik(.8f); return; } was = BunpilPan.Jari(g.x0, g.y0); jari = p; t = 1.2f; mo = g.mo; Sae(g.sae & 3); if (g.mo == 1) { sori.Tok(.55f, 1, Random.Range(0, .05f)); hopT = .05f; } pal = Mathf.Max(pal, (p - was).magnitude / .016f);
    }
    float pal; void Update() { if (nae) return; t -= Time.deltaTime; bool on = t > 0; if (stick.gameObject.activeSelf != (on && mo < 2)) stick.gameObject.SetActive(on && mo < 2); if (er.gameObject.activeSelf != (on && mo == 2)) er.gameObject.SetActive(on && mo == 2); var a = At(jari, .002f); if (on) { if (mo == 2) er.SetPositionAndRotation(a, GiRot); else stick.SetPositionAndRotation(a, Quaternion.FromToRotation(Vector3.up, new Vector3(-.34f, -.5f, .72f))); } pal = Mathf.Lerp(pal, 0, Time.deltaTime * 7); sori.Haneun(a, mo, t > .9f ? Chilpan.Keugi_(mo, pal) : 0, Chilpan.Pal_(mo, pal)); }
    [NonSerialized] public bool nae;
}

public class Chilpan : Ch
{
    const float XA = BunpilPan.X0 + .03f, XB = BunpilPan.X0 + BunpilPan.NW - .03f, YS = 3.93f; static readonly string[] Cn = { "하얀 분필", "노란 분필", "분홍 분필", "파란 분필" };
    public static Action<Geut> bonae; public static Action<float> uijaBonae; public static Action kkiik; public static Func<bool> uijaWi; public static float uija = -1.25f; public static float meok; public static Chilpan one;      // meok 지우개가 얼마나 더러운가. 털면 깨끗해짐
    readonly Texture2D[] tex = new Texture2D[BunpilPan.NX * BunpilPan.NY]; readonly Color32[] tb = new Color32[BunpilPan.TW * BunpilPan.TH]; Material mat; Transform chair; BoxCollider mak; BunpilJwi na; bool wiE, seot; float whoX; Vector2 pen; int col; bool gi;
    public static float Keugi_(int mo, float v) => mo == 2 ? Mathf.Min(.55f, v * .55f) : mo == 1 ? Mathf.Min(.10f, v * .08f) : Mathf.Min(.50f, .03f + v * .42f) * Mathf.Clamp01(v * 12); public static float Pal_(int mo, float v) => mo == 2 ? .8f + Mathf.Min(.4f, v * .25f) : .82f + Mathf.Min(.45f, v * .28f);
    static Vector3 At(Vector2 p, float off = 0) => BunpilJwi.At(p, off);

    void Start()
    {
        one = this; BunpilPan.Yeolgi(); mat = new Material(IyArt.One && IyArt.One.tape ? IyArt.One.tape : Stuff.One.puffMat) { renderQueue = 3001 }; mat.SetFloat("_Smoothness", 0); mat.SetColor("_BaseColor", new Color(1.3f, 1.3f, 1.27f, 1)); var root = new GameObject("낙서").transform; root.SetParent(transform, true); float w = BunpilPan.NW / BunpilPan.NX, h = BunpilPan.NH / BunpilPan.NY;
        for (int i = 0; i < tex.Length; i++)
        {
            tex[i] = new Texture2D(BunpilPan.TW, BunpilPan.TH, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp, anisoLevel = 4 }; var q = GameObject.CreatePrimitive(PrimitiveType.Quad); Destroy(q.GetComponent<Collider>()); q.name = "낙서" + i; q.transform.SetParent(root, true); q.transform.SetPositionAndRotation(V(BunpilPan.X0 + (i % BunpilPan.NX + .5f) * w, BunpilPan.Y0, BunpilPan.Z0 + (i / BunpilPan.NX + .5f) * h), Quaternion.LookRotation(Vector3.back)); q.transform.localScale = new Vector3(w, h, 1);
            var r = q.GetComponent<Renderer>(); r.material = mat; r.material.SetTexture("_BaseMap", tex[i]); r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; BunpilPan.deo[i] = true;
        }
        Olligi(99); var c = Chueok.Find("chair"); if (c) { chair = Instantiate(c.gameObject).transform; chair.name = "올라설 의자"; chair.SetParent(null); chair.localScale = c.transform.lossyScale; foreach (var m in chair.GetComponentsInChildren<MeshRenderer>()) { m.lightmapIndex = -1; m.gameObject.isStatic = false; } var g = new GameObject("막힘"); mak = g.AddComponent<BoxCollider>(); mak.size = new Vector3(.34f, .4f, .34f); Uija(uija); }
        na = BunpilJwi.New(transform); na.nae = true; na.er.gameObject.SetActive(true); ErJip();
    }
    void OnDestroy() { foreach (var x in tex) if (x) Destroy(x); if (one == this) one = null; BunpilJwi.nam.Clear(); }
    public void Uija(float x) { uija = x; if (!chair) return; chair.SetPositionAndRotation(V(x, 3.86f), Quaternion.Euler(0, 180, 0)); mak.transform.position = V(x, 3.86f, .2f); }
    void ErJip() { na.er.SetPositionAndRotation(V(-.62f, 4.10f, .728f), Quaternion.identity); }
    void Olligi(int n) { for (int i = 0; i < tex.Length && n > 0; i++) { if (!BunpilPan.deo[i]) continue; BunpilPan.deo[i] = false; n--; int x = i % BunpilPan.NX * BunpilPan.TW, y = i / BunpilPan.NX * BunpilPan.TH; for (int k = 0; k < BunpilPan.TH; k++) Array.Copy(BunpilPan.px, (y + k) * BunpilPan.W + x, tb, k * BunpilPan.TW, BunpilPan.TW); tex[i].SetPixels32(tb); tex[i].Apply(true); } }
    void Update() { float j = BunpilPan.Mireotdeon(); if (gi && j > 0) meok = Mathf.Min(1, meok + j * .000045f); Olligi(5); }

    // 칠판 앞이면 어디서든. 의자 옆이면 올라감
    public override float Far(Vector3 who) { if (off) return 99; float x = -who.x, y = -who.z; whoX = Mathf.Clamp(x, XA + .12f, XB - .25f); wiE = Mathf.Abs(x - uija) < .46f; word = wiE ? "의자에 올라가기" : "칠판에 낙서"; float dx = x - whoX, dy = Mathf.Max(0, YS - .30f - y); return .12f + Mathf.Sqrt(dx * dx + dy * dy); }
    public override Vector3 Mark => V(whoX, 4.16f, 1.05f);
    public override IEnumerator Use(Toucher t) { Far(t.transform.position); face = 180; stand = V(wiE ? uija : whoX, wiE ? 3.45f : YS - .10f); return base.Use(t); }

    static readonly Acting.Pose Up_ = new Acting.Pose().Hip(0, -.01f, .02f, 2).Back(-2, 0, 0, -2, 0, 0).Head(-4).Hand(.14f, 1.0f, .22f, -.16f, .60f, .06f).Elbow(1, .8f).Foot(.01f, 0, .01f, -.01f, 0, -.01f).Tip(6, 6),
        Kkachi = new Acting.Pose().Hip(0, .0f, .03f, 0).Back(-4, 0, 0, -4, 0, 0).Head(-10).Hand(.14f, 1.1f, .22f, -.16f, .62f, .04f).Elbow(1, .8f).Foot(.01f, .055f, .02f, -.01f, .050f, -.01f).Tip(40, 40),
        Yeop = new Acting.Pose().Hip(0, -.03f, .02f, 3).Back(-2, 0, 0, -2, 0, 0).Head(-4).Hand(.14f, 1.0f, .22f, -.18f, .62f, .06f).Elbow(1, .8f).Foot(.07f, .02f, .01f, -.07f, 0, -.01f).Tip(10, 4);
    protected override IEnumerator Do()
    {
        bool wi = seot = wiE; float ba = wi ? .405f : 0, bx = wi ? uija : whoX, cx = bx, lo = wi ? .98f : BunpilPan.Z0 + .03f, hi = wi ? 1.63f : 1.23f; var a = T.position; var look = Quaternion.LookRotation(Vector3.back); Vector3 Seon(float x, float up = 0) => V(x, wi ? 3.90f : YS, 0) + Vector3.up * (ba + up + (wi ? 0 : a.y));
        if (wi) { me.Go(Dip, 4); yield return W(.16f); me.Go(Up_, 3); Snd("hwik", .3f, 1.3f); var up = Seon(bx); yield return Over(.36f, u => { T.position = Vector3.Lerp(a, up, Ease(u)) + Vector3.up * Mathf.Sin(u * Mathf.PI) * .13f; T.rotation = Quaternion.Slerp(T.rotation, look, u); }); Snd("teok", .4f, .7f); me.Kick(1, -.5f); }
        else { me.Go(Up_, 3); var p0 = T.position; var p1 = Seon(bx); yield return Over(.25f, u => { T.position = Vector3.Lerp(p0, p1, Ease(u)); T.rotation = Quaternion.Slerp(T.rotation, look, u); }); }
        pen = new Vector2(Mathf.Min(XB, bx + .18f), wi ? 1.46f : 1.06f); col = 0; gi = false; na.stick.gameObject.SetActive(true); na.Sae(col); na.Keugi(); Hint(); float s = 0, geuT = -1, drew = 0, wiped = 0, v = 0, left = 0, hopN = 0, kkT = -9, stepT = 0, stX = bx, stF = bx, was = 0; double dT = 0; var old = pen; int mo0 = -1; Vector3 hand = me.Palm, eh = na.er.position; var bang = Vector2.right; bool kka = false; var mp = pen; var bon = Robot ? Bon(bx, wi).GetEnumerator() : null; int hae = Random.Range(0, 255);
        void Kam(float k) { cx = Mathf.Lerp(cx, bx, k); float z = wi ? .36f : 0; var e = V(cx + .80f, 2.72f, 1.34f + z + a.y); var m = V(cx + .17f, 4.17f, 1.05f + z + (pen.y - 1.03f - z) * .25f); t.cam.shot = new Pose(e, Quaternion.LookRotation(m - e)); t.cam.shotFov = 37; } Kam(1); t.cam.shooting = true; t.talk.low = true;
        void Bo(int mo, Vector2 p, Vector2 q, float him) { var g = new Geut { mo = (byte)mo, sae = (byte)col, him = (byte)(Mathf.Clamp01(him) * 255), hae = (byte)hae, x0 = BunpilPan.Qx(p.x), y0 = BunpilPan.Qy(p.y), x1 = BunpilPan.Qx(q.x), y1 = BunpilPan.Qy(q.y) }; BunpilPan.Neotgi(g); bonae?.Invoke(g); }
        void Seup(bool on) { if (gi == on) return; gi = on; na.stick.gameObject.SetActive(!on); na.sori.Tok(.30f, .8f); Hint(); }
        while (true)
        {
            yield return null; float h = Mathf.Max(.0001f, dt); s += h; var ms = Pad.Ms; bool on = ms != null && ms.leftButton.isPressed, deu = ms != null && ms.rightButton.isPressed && !gi; var d = Two_(Drag(At(pen), Vector3.forward), V(1, 0), Vector3.up); float mv = Pad.Move.x;
            if (Robot) { d = Vector2.zero; on = deu = false; mv = 0; if (s > .5f) { if (!bon.MoveNext()) break; var (p, m, c) = bon.Current; d = p - pen; on = m == 0 || m == 2; deu = m == 1; Seup(m == 2); if (c != col) { col = c; na.Sae(c); } } } else { if (Pad.Tap) Seup(!gi); if (Pad.Again) { col = (col + 1) % 4; na.Sae(col); na.gil = .07f; na.Keugi(); na.sori.Tok(.25f, 1.3f); Hint(); } if (s > .4f && (Pad.Use || Pad.Back)) break; }
            // 팔이 닿는 데까지만 그려짐. 옆으로는 A D로 옆걸음(2027-01-02 사용자: "팔닿는부분까지만 그려지게"). 의자가 걸리면 밀고 감. 의자 위에서는 의자째 쿵쿵 뛰어서 옮김
            stepT -= h; if (wi) { if (Mathf.Abs(mv) > .5f && stepT < -.16f) { float nx = Mathf.Clamp(bx + Mathf.Sign(mv) * .13f, XA + .25f, 1.25f); if (Mathf.Abs(nx - bx) > .02f) { stF = bx; stX = nx; stepT = .22f; me.Kick(1, -.6f); Snd("hwik", .12f, 1.5f); } } }
            else if (!Robot)
            {
                if (Mathf.Abs(mv) > .5f && stepT <= 0) { float si = Mathf.Sign(mv), nx = Mathf.Clamp(bx + si * .20f, XA + .08f, XB - .12f); if ((uija - bx) * si > 0 && Mathf.Abs(uija - nx) < .36f) { float ux = nx + si * .36f; if (ux < XA + .2f || ux > 1.3f || uijaWi != null && uijaWi()) nx = uija - si * .36f; else { Uija(ux); uijaBonae?.Invoke(ux); Snd("creak", .22f, 1.2f); } } if ((nx - bx) * si > .02f) { stF = bx; stX = nx; stepT = .20f; me.Go(Yeop, 5); } }
            }
            else { float w = Mathf.Clamp(stepT > 0 ? stX : bx, pen.x - .42f, pen.x + .02f); w = Mathf.Clamp(w, XA + .08f, XB - .12f); if (Mathf.Abs(uija - w) < .36f) w = uija + (w > uija ? .36f : -.36f); if (stepT <= 0 && (Mathf.Abs(w - bx) > .03f)) { stF = bx; stX = w + Mathf.Sign(w - bx) * .10f; if (Mathf.Abs(uija - stX) < .36f) stX = w; stX = Mathf.Clamp(stX, XA + .08f, XB - .12f); stepT = Mathf.Clamp(.14f + Mathf.Abs(stX - bx) * .5f, .16f, .34f); me.Go(Yeop, 5); } }
            float hop = 0; if (stepT > 0) { float len = wi ? .22f : !Robot ? .20f : Mathf.Clamp(.14f + Mathf.Abs(stX - stF) * .5f, .16f, .34f), u = 1 - stepT / len; bx = Mathf.Lerp(stF, stX, Ease(u)); hop = Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI) * (wi ? .055f : .012f); if (wi && chair) { chair.position = V(bx, 3.86f) + Vector3.up * hop * .8f; chair.rotation = Quaternion.Euler(0, 180, Mathf.Sin(u * Mathf.PI) * (stX > stF ? -7 : 7)); } if (stepT - h <= 0) { bx = stX; hop = 0; if (wi) { Uija(bx); uijaBonae?.Invoke(bx); Snd("kung", .26f, 1.5f); Snd("creak", .2f, 1.1f); me.Kick(1, -1.1f); me.Kick(6, 50); Dust(V(bx, 3.86f), 5); } else { Snd("step", .10f, 1.1f); if (!kka) me.Go(Up_, 3); } } }
            if (wi || !Robot) d.x += bx - was; was = bx; pen += d; if (!Robot) { var gc = new Vector2(bx + .15f, (lo + hi) * .5f - .02f); var gq = pen - gc; gq.x /= .36f; gq.y /= (hi - lo) * .60f; if (gq.sqrMagnitude > 1) { gq.Normalize(); pen = gc + new Vector2(gq.x * .36f, gq.y * (hi - lo) * .60f); } } pen.x = Mathf.Clamp(pen.x, Mathf.Max(XA, wi ? bx - .42f : XA), Mathf.Min(XB, wi ? bx + .56f : XB)); pen.y = Mathf.Clamp(pen.y, lo, hi); if (!wi && stepT <= 0 && kka != pen.y > (kka ? 1.11f : 1.14f)) { kka = !kka; me.Go(kka ? Kkachi : Up_, 3.4f); }
            var mvv = pen - old; float len_ = mvv.magnitude; v = Mathf.Lerp(v, len_ / h, 1 - Mathf.Exp(-26 * h)); if (len_ > .0015f) bang = Vector2.Lerp(bang, mvv / len_, Mathf.Min(1, len_ * 40)).normalized; int mo = gi ? 2 : deu ? 1 : 0; bool geu = gi ? on : on || deu;
            if (geu && mo0 != mo) { if (mo != 2) { na.sori.Tok(.42f); hae = Random.Range(0, 255); } geuT = 0; left = 0; dT = 0; hopN = 0; if (mo == 1) na.sori.Deureuk0(); if (mo == 0) { Bo(0, pen, pen, .7f); mp = pen; } } if (mo0 == 0 && !(geu && mo == 0) && (mp - old).sqrMagnitude > 1e-7f) Bo(0, mp, old, .7f); if (!geu) geuT = -1; else geuT += h; mo0 = geu ? mo : -1; float pv = Mathf.Min(1, v);
            // 마우스가 빨리 꺾여도 각지지 않게, 지나온 점 사이 가운데끼리 둥글게 이음
            if (geu && mo == 0 && len_ > .0004f) { float hm = Mathf.Clamp(.86f - v * .13f, .52f, .84f); var md = (old + pen) * .5f; int nb = Mathf.Clamp(Mathf.CeilToInt((md - mp).magnitude / .010f), 1, 8); var b0 = mp; for (int k = 1; k <= nb; k++) { float u = k / (float)nb; var b1 = Vector2.Lerp(Vector2.Lerp(mp, old, u), Vector2.Lerp(old, md, u), u); Bo(0, b0, b1, hm); b0 = b1; } mp = md; drew += len_; na.gil -= len_ * .0011f; }
            if (geu && mo == 2 && len_ > .0004f) { Bo(2, old, pen, meok); wiped += len_; }
            // 드르륵. 천천히 밀면 안 튀고 그냥 그어짐
            if (geu && mo == 1)
            {
                if (v < .10f) { if (len_ > .0004f) Bo(0, old, pen, .62f); left = 0; dT += h; }
                else { float sp = Mathf.Lerp(.0115f, .027f, Mathf.Clamp01((v - .1f) / 1.9f)), go = 0; while (go + left < len_ && len_ > 1e-5f) { go += left; float u = go / len_; var p = Vector2.Lerp(old, pen, u) + new Vector2(-bang.y, bang.x) * Random.Range(-.0008f, .0008f); float f = sp * Random.Range(.36f, .50f); Bo(1, p, p + bang * f, Random.Range(.72f, .98f)); na.sori.Deureuk(dT + u * h, Mathf.Lerp(.42f, .85f, Mathf.Clamp01(v / 1.6f))); hopN++; left = sp * Random.Range(.90f, 1.10f); } left -= len_ - go; dT += h; drew += len_; na.gil -= len_ * .0016f; me.Kick(12, Random.Range(-16, 16) * pv); }
            }
            if (geu && len_ > .002f && Random.value < len_ * (mo == 1 ? 34 : mo == 2 ? 20 + meok * 40 : 16)) Spray(At(pen, .012f), Vector3.down * .14f + Vector3.forward * .03f, .03f, 1, .010f, .9f, new Color(1, 1, 1, mo == 2 ? .22f : .35f), false); if (geu && mo != 2 && Random.value < len_ * 9) Spray(At(pen, .006f), Vector3.down * .2f, .05f, 1, .0035f, .6f, BunpilPan.Col[col], true);
            // 세게 그으면 가끔 끼익, 더 세게 그으면 뚝 부러짐
            if (geu && mo == 0 && v > .55f && geuT > .25f && s - kkT > 9 && Random.value < h * .5f) { kkT = s; na.sori.Kkiik(.85f); bonae?.Invoke(new Geut { mo = 3 }); me.Kick(12, -120); me.Kick(1, .3f); me.Kick(3, 40); if (kkiik != null) kkiik(); else Say("으으, 소름 돋아.", "으, 이 시려."); }
            if (geu && mo != 2 && na.gil > .030f && v > 2.3f && Random.value < h * .9f) { float q = na.gil * Random.Range(.4f, .55f); na.gil -= q; na.sori.Tok(.9f, .8f); StartCoroutine(Ttuk(na.stick.position, q)); } if (na.gil < .016f) { na.gil = .07f; na.sori.Tok(.25f, 1.3f); } na.Keugi();
            na.sori.Haneun(At(pen), mo, geu ? Keugi_(mo, v) : 0, Pal_(mo, v)); Kam(1 - Mathf.Exp(-5 * h)); Garim.Bom(At(pen));
            // 손
            T.position = Seon(bx, hop + (kka ? .035f : 0)); Momjit.Nip(me, 0, !gi); if (gi) { Kkida.Mil(me, 0); Kkida.Jwi(me, 0, .30f); } bool dat = geu && !(mo == 1 && v > .1f && Time.frameCount % 2 == 0); var tip = At(pen, dat ? .001f : geu ? .004f : .020f); var b3 = new Vector3(-bang.x, bang.y, 0); var sd = mo == 1 && !gi ? (Vector3.forward * .62f + Vector3.down * .22f - b3 * .62f).normalized : (Vector3.forward * .72f + Vector3.down * .50f + T.right * .34f).normalized; if (!gi && mo0 == 1 && v > .1f) tip += Random.insideUnitSphere * .0016f;
            hand = Vector3.Lerp(hand, gi ? At(pen, on ? .060f : .078f) + Vector3.down * .034f + T.right * .036f : tip + sd * Mathf.Max(.024f, na.gil * .58f), 1 - Mathf.Exp(-40 * h)); me.reach = hand; me.reachW = Mathf.Min(1, s * 4); me.See(At(pen)); me.lookW = .7f; old = pen;
            // 지우개는 왼손에 들고 있다가 쓸 때만 오른손으로
            me.reach2 = T.position + T.right * -.19f + T.forward * .10f + Vector3.up * .66f; me.reachW2 = Mathf.Min(1, s * 3); Kkida.Jwi(me, 1, gi ? .35f : .62f); eh = Vector3.Lerp(eh, gi ? At(pen, on ? .002f : .020f) : Kkida.Jip(me, 1), 1 - Mathf.Exp(-(gi ? 34 : 24) * h)); na.er.position = eh; na.er.rotation = Quaternion.Slerp(na.er.rotation, gi ? BunpilJwi.GiRot : T.rotation * Quaternion.Euler(0, 90, 70), 1 - Mathf.Exp(-16 * h));
            if (!gi) { na.stick.position = tip; na.stick.rotation = Quaternion.FromToRotation(Vector3.up, sd); if (geu) Kkida.Makdae(me, 0, na.stick, tip, sd, 0); else Kkida.Butim(me, 0, na.stick, Vector3.up * na.gil * .58f); }
        }
        na.sori.Haneun(At(pen), 0, 0, 1); bonae?.Invoke(new Geut { mo = 4 }); gi = false; me.lookW = 0; na.stick.gameObject.SetActive(false); Unshot(); var r0 = na.er.position; var q0 = na.er.rotation; StartCoroutine(Over(.3f, u => { na.er.position = Vector3.Lerp(r0, V(-.62f, 4.10f, .728f), Ease(u)); na.er.rotation = Quaternion.Slerp(q0, Quaternion.identity, u); })); yield return Drop(.2f); if (bonae == null) { if (wiped > 2.5f && wiped > drew) Say("이거 주번이 하는 건데."); else if (drew > 2) Say("누가 그렸냐고 하면 덕배라고 해야지.", "이거 선생님 오기 전에 지워야 되나."); }
        var e_ = V(bx, wi ? 3.42f : YS - .10f); e_.y = a.y; if (wi) { me.Go(Dip, 4); yield return W(.12f); var p2 = T.position; Snd("hwik", .3f, 1.1f); yield return Over(.34f, u => T.position = Vector3.Lerp(p2, e_, u) + Vector3.up * Mathf.Sin(u * Mathf.PI) * .10f * (1 - u * .4f)); yield return Land(e_, .35f); } else { me.Off(); var p2 = T.position; yield return Over(.16f, u => T.position = Vector3.Lerp(p2, e_, u)); }
        if (bonae == null && drew > 4 && Random.value < .6f) { var pal = FindAnyObjectByType<Hak>(); if (pal && pal.him) Tell(pal.him.folk, "야, 그거 나 그린 거냐?", "나와 봐, 내가 더 잘 그려."); }
    }
    void Hint() { if (gi) t.talk.Hint("왼쪽 단추", "문지르기", "Space", "분필 들기", "E", "그만"); else if (seot) t.talk.Hint("왼쪽 단추", "긋기", "오른쪽 단추", "드르륵", "Space", "지우개", "Q", Cn[(col + 1) % 4], "A D", "의자째 옮기기", "E", "그만"); else t.talk.Hint("왼쪽 단추", "긋기", "오른쪽 단추", "드르륵", "Space", "지우개", "Q", Cn[(col + 1) % 4], "A D", "옆으로", "E", "그만"); }
    // 부러진 토막이 떨어져 바닥에 구름
    IEnumerator Ttuk(Vector3 p, float q) { var o = Chu("chalk", null); foreach (var r in o.GetComponentsInChildren<MeshRenderer>()) r.sharedMaterial = Stuff.One.Plain(BunpilPan.Col[col], .1f); o.localScale = new Vector3(1, q / .07f, 1); var v = new Vector3(Random.Range(-.3f, .3f), .5f, Random.Range(.4f, .7f)); float w = Random.Range(500, 900), ba = T.position.y - (seot ? .405f : 0) + .006f; var ro = Random.rotation; int tu = 0; for (float t = 0; t < 2 && tu < 3; t += dt) { v.y -= 9.8f * dt; p += v * dt; ro = Quaternion.AngleAxis(w * dt, Vector3.right) * ro; if (p.y < ba) { p.y = ba; v.y = -v.y * .28f; v.x *= .5f; v.z *= .5f; w *= .4f; tu++; na.sori.Tok(.30f / tu, 1.25f); } o.SetPositionAndRotation(p, ro); yield return null; } o.SetPositionAndRotation(p, Quaternion.Euler(90, Random.Range(0, 360), 0)); yield return W(40); if (o) Destroy(o.gameObject); }

    // 시험할 때 그리는 것. 웃는 얼굴, 드르륵 점선, 해, 지우기. (자리, 무엇, 색). 무엇이 -1이면 떼고 옮기는 중
    static IEnumerable<(Vector2, int, int)> Bon(float bx, bool wi)
    {
        float zz = wi ? .42f : 0; var at = new Vector2(bx + .18f, 1.06f + zz); IEnumerable<(Vector2, int, int)> Ga(Vector2 to, int m, int c, float v) { while ((to - at).magnitude > .0005f) { at = Vector2.MoveTowards(at, to, v * dt); yield return (at, m, c); } } Vector2 P(float x, float z) => new Vector2(bx + x, z - .28f + zz); Vector2 C(float x, float z, float r, float a) => P(x + Mathf.Cos(a) * r, z + Mathf.Sin(a) * r);
        IEnumerable<(Vector2, int, int)> Won(float x, float z, float r, float a, float b, int m, int c, float v) { foreach (var q in Ga(C(x, z, r, a), -1, c, 1.6f)) yield return q; float u = 0, n = Mathf.Abs(b - a) * r / v; while (u < 1) { u += dt / n; at = C(x, z, r, Mathf.Lerp(a, b, u)); yield return (at, m, c); } }
        foreach (var q in Won(.12f, 1.36f, .11f, 1.5f, 8.0f, 0, 0, .55f)) yield return q; foreach (var q in Won(.08f, 1.39f, .012f, 0, 6.3f, 0, 0, .1f)) yield return q; foreach (var q in Won(.16f, 1.39f, .012f, 0, 6.3f, 0, 0, .1f)) yield return q; foreach (var q in Won(.12f, 1.35f, .055f, 3.5f, 5.9f, 0, 0, .3f)) yield return q;
        foreach (var q in Ga(P(-.10f, 1.17f), -1, 1, 1.5f)) yield return q; foreach (var q in Ga(P(.62f, 1.17f), 1, 1, .8f)) yield return q; foreach (var q in Ga(P(-.05f, 1.11f), -1, 1, 2)) yield return q; foreach (var q in Ga(P(.66f, 1.11f), 1, 1, 1.7f)) yield return q; foreach (var q in Won(.45f, 1.36f, .09f, 0, 6.4f, 1, 2, .7f)) yield return q; foreach (var q in Won(.45f, 1.36f, .045f, 0, 6.4f, 0, 3, .35f)) yield return q;
        foreach (var q in Ga(P(.02f, 1.30f), -1, 0, 1)) yield return q; for (int i = 0; i < 4; i++) { foreach (var q in Ga(P(.24f, 1.28f + i * .05f), 2, 0, .8f)) yield return q; foreach (var q in Ga(P(.02f, 1.30f + i * .05f), 2, 0, .8f)) yield return q; } for (float w = 0; w < 1.2f; w += dt) yield return (at, -1, 0);
    }
}
