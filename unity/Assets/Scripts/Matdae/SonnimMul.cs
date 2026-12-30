using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using Q = Ttwigi.TamNol;

// 손님 찾기에 나오는 물건. 신발, 쪽지, 돗자리, 부채, 사진기, 김밥, 결승 끈, 갈아입힌 옷
// 새로 구운 모델 없이 코드로 빚음. 색 한 칸씩 든 작은 그림을 사람 살갗 재질에 끼워 쓰니까 테두리랑 그늘이 사람이랑 똑같이 나옴
public partial class Sonnim
{
    // ── 색 ── 밝은 데, 그늘
    const int WA = 0, KEU = 1, GEUM = 2, STA = 3, GUP = 4, GEOM = 5, YANG = 6, EUN = 7, PA = 8, GIM = 9, BAP = 10, NO = 11, JU = 12, NA = 13, HA = 14, PPAL = 15, GAL = 16, ALAN = 17, CHO = 18, NAM = 19;
    static readonly Color32[] Lit_ = { C(125, 48, 64), C(236, 224, 204), C(226, 193, 90), C(224, 170, 130), C(92, 36, 48), C(58, 51, 50), C(242, 239, 232), C(208, 213, 220), C(66, 106, 178), C(44, 52, 46), C(250, 248, 240), C(246, 204, 66), C(238, 132, 62), C(208, 172, 112), C(122, 188, 222), C(214, 68, 58), C(120, 78, 54), C(150, 158, 170), C(86, 150, 92), C(42, 62, 110) };
    static readonly Color32[] Dim_ = { C(83, 32, 51), C(180, 165, 170), C(164, 130, 60), C(186, 126, 100), C(60, 24, 40), C(40, 33, 39), C(186, 180, 192), C(152, 157, 176), C(44, 68, 128), C(30, 34, 38), C(198, 192, 200), C(188, 144, 54), C(178, 90, 62), C(152, 118, 86), C(84, 132, 176), C(148, 44, 58), C(80, 50, 44), C(104, 110, 132), C(56, 100, 78), C(28, 40, 78) };
    static Color32 C(byte r, byte g, byte b) => new Color32(r, g, b, 255); static Texture2D sae0, sae1; Material sae_;
    static Texture2D Kan(Color32[] c) { var t = new Texture2D(32, 1, TextureFormat.RGBA32, false, false) { filterMode = FilterMode.Point, wrapMode = TextureWrapMode.Clamp, name = "색 칸" }; for (int i = 0; i < 32; i++) t.SetPixel(i, 0, c[Mathf.Min(i, c.Length - 1)]); t.Apply(); return t; }
    Material Sae { get { if (!sae0) { sae0 = Kan(Lit_); sae1 = Kan(Dim_); } if (!sae_) { sae_ = new Material(My.f.GetComponentInChildren<SkinnedMeshRenderer>().sharedMaterial) { name = "빚은 것" }; sae_.SetTexture("_BaseMap", sae0); sae_.SetTexture("_ShadeMap", sae1); sae_.SetTexture("_FaceMap", null); sae_.SetTexture("_BlinkMap", null); } return sae_; } }

    // ── 빚기 ──
    class Bit
    {
        readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); readonly List<Vector2> u = new List<Vector2>(), o = new List<Vector2>(); readonly List<int> t = new List<int>(); public float tte = .7f, geu = .3f;      // 테두리 굵기, 그늘 문턱
        int J(Vector3 p, Vector3 q, int c, float k = 1) { v.Add(p); n.Add(q); u.Add(new Vector2((c + .5f) / 32, .5f)); o.Add(new Vector2(tte * k, geu)); return v.Count - 1; }
        void Ne(int a, int b, int c, int d) { t.Add(a); t.Add(c); t.Add(b); t.Add(b); t.Add(c); t.Add(d); }
        // 공. e가 2보다 크면 네모에 가까운 공. min 밑으로는 납작
        public Bit Gong(Vector3 c, Vector3 r, int col, float e = 2, float min = -9, int nx = 16, int ny = 10)
        {
            float P(float x) => Mathf.Sign(x) * Mathf.Pow(Mathf.Abs(x), 2 / e); int o0 = v.Count; for (int i = 0; i <= ny; i++) for (int j = 0; j <= nx; j++) { float a = Mathf.PI * i / ny, b = 2 * Mathf.PI * j / nx; var d = new Vector3(P(Mathf.Sin(a)) * P(Mathf.Cos(b)), P(Mathf.Cos(a)), P(Mathf.Sin(a)) * P(Mathf.Sin(b))); var p = c + Vector3.Scale(d, r); p.y = Mathf.Max(p.y, min); var q = new Vector3(P1(d.x, e) / r.x, P1(d.y, e) / r.y, P1(d.z, e) / r.z); J(p, q.sqrMagnitude > 1e-9f ? q.normalized : Vector3.up * Mathf.Sign(d.y), col); }
            for (int i = 0; i < ny; i++) for (int j = 0; j < nx; j++) { int a = o0 + i * (nx + 1) + j; Ne(a, a + nx + 1, a + 1, a + nx + 2); } return this;
        }
        static float P1(float x, float e) => Mathf.Sign(x) * Mathf.Pow(Mathf.Abs(x), e - 1);
        // 상자
        public Bit Sangja_(Vector3 c, Vector3 h, int col, Quaternion? rot = null)
        {
            var r = rot ?? Quaternion.identity; for (int f = 0; f < 6; f++) { int ax = f / 2; float s = f % 2 == 0 ? 1 : -1; Vector3 q = Vector3.zero, a = Vector3.zero, b = Vector3.zero; q[ax] = s; a[(ax + 1) % 3] = 1; b[(ax + 2) % 3] = s; int o0 = v.Count; for (int k = 0; k < 4; k++) { var p = q + a * (k % 2 * 2 - 1) + b * (k / 2 * 2 - 1); J(c + r * Vector3.Scale(p, h), r * Vector3.Lerp(q, p, .35f).normalized, col); } Ne(o0, o0 + 2, o0 + 1, o0 + 3); } return this;
        }
        // 길 따라 간 통
        public Bit Tong(Vector3[] p, float r, int col, int side = 8)
        {
            var up = Vector3.up; int o0 = v.Count; for (int i = 0; i < p.Length; i++) { var d = (p[Mathf.Min(i + 1, p.Length - 1)] - p[Mathf.Max(i - 1, 0)]).normalized; up -= d * Vector3.Dot(up, d); if (up.sqrMagnitude < 1e-4f) up = Vector3.Cross(d, Mathf.Abs(d.x) < .8f ? Vector3.right : Vector3.forward); up.Normalize(); var s = Vector3.Cross(d, up); for (int j = 0; j <= side; j++) { float a = j * Mathf.PI * 2 / side; var q = up * Mathf.Cos(a) + s * Mathf.Sin(a); J(p[i] + q * r, q, col); } }
            for (int i = 0; i < p.Length - 1; i++) for (int j = 0; j < side; j++) { int a = o0 + i * (side + 1) + j; Ne(a, a + side + 1, a + 1, a + side + 2); } return this;
        }
        // 둥근 판(앞뒤). z를 봄
        public Bit Pan(Vector3 c, float r, float du, int col, int rim = -1, int n_ = 24)
        {
            for (int s = 1; s >= -1; s -= 2) { int m = J(c + Vector3.forward * du * s, Vector3.forward * s, col), o0 = v.Count; for (int j = 0; j <= n_; j++) { float a = j * Mathf.PI * 2 / n_; var d = new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0); J(c + d * r + Vector3.forward * du * s, (Vector3.forward * s + d * .6f).normalized, col); } for (int j = 0; j < n_; j++) { t.Add(m); t.Add(o0 + (s > 0 ? j : j + 1)); t.Add(o0 + (s > 0 ? j + 1 : j)); } }
            if (rim >= 0) { var p = new Vector3[n_ + 1]; for (int j = 0; j <= n_; j++) { float a = j * Mathf.PI * 2 / n_; p[j] = c + new Vector3(Mathf.Cos(a), Mathf.Sin(a), 0) * r; } Tong(p, du * 1.8f, rim, 6); } return this;
        }
        public Bit Pan2(Vector3 c, Quaternion r, float ra, float du, int col, int n_ = 14)
        {
            for (int s = 1; s >= -1; s -= 2) { var q = r * Vector3.forward * s; int m = J(c + q * du, q, col, 0), o0 = v.Count; for (int j = 0; j <= n_; j++) { float a = j * Mathf.PI * 2 / n_; J(c + r * new Vector3(Mathf.Cos(a) * ra, Mathf.Sin(a) * ra, 0) + q * du, q, col, 0); } for (int j = 0; j < n_; j++) { t.Add(m); t.Add(o0 + (s > 0 ? j : j + 1)); t.Add(o0 + (s > 0 ? j + 1 : j)); } } return this;
        }
        // 신발. 발목 바로 밑 땅이 0, 앞코가 z. 겉이랑 안을 따로 만들고 위를 터놓음. yeol은 앞뒤(-1~1)마다 덮인 각도(180이면 다 덮음)
        public Bit Sin(Vector3 c, Vector3 r, int col, int an, System.Func<float, float> yeol, float e = 2)
        {
            const int nz = 22, na = 20; int[] o0 = new int[2]; for (int k = 0; k < 2; k++)
            {
                o0[k] = v.Count; var h = k == 0 ? r : r - new Vector3(.0035f, .0035f, .0055f); for (int i = 0; i <= nz; i++) { float s = -Mathf.Cos(Mathf.PI * i / nz), w = Mathf.Pow(Mathf.Max(0, 1 - Mathf.Pow(Mathf.Abs(s), e)), 1 / e), th = yeol(s) * Mathf.Deg2Rad; for (int j = 0; j <= na; j++) { float a = Mathf.Lerp(-th, th, j / (float)na); var d = new Vector3(Mathf.Sin(a) * w, -Mathf.Cos(a) * w, s); var p = c + Vector3.Scale(d, h); p.y = Mathf.Max(p.y, k == 0 ? .002f : .006f); var q = new Vector3(d.x / r.x, d.y / r.y, P1(d.z, e) / r.z).normalized; J(p, k == 0 ? q : -q, k == 0 ? col : an, k == 0 ? 1 : 0); } }
                for (int i = 0; i < nz; i++) for (int j = 0; j < na; j++) { int a = o0[k] + i * (na + 1) + j; if (k == 0) Ne(a, a + na + 1, a + 1, a + na + 2); else Ne(a, a + 1, a + na + 1, a + na + 2); }
            }
            // 테
            for (int i = 0; i < nz; i++) for (int j = 0; j <= na; j += na) { int a = o0[0] + i * (na + 1) + j, b = o0[1] + i * (na + 1) + j, m = v.Count; J(v[a], Vector3.up, col, 0); J(v[b], Vector3.up, col, 0); J(v[a + na + 1], Vector3.up, col, 0); J(v[b + na + 1], Vector3.up, col, 0); Ne(m, m + 1, m + 2, m + 3); } return this;
        }
        public Mesh Mesh(string name) { var m = new Mesh { name = name }; m.SetVertices(v); m.SetNormals(n); m.SetUVs(0, u); m.SetUVs(1, v.Select(_ => Vector2.zero).ToList()); m.SetUVs(2, o); m.SetUVs(3, v.Select(_ => Vector4.zero).ToList()); m.SetTriangles(t, 0); m.RecalculateBounds(); return m; }
    }
    static readonly Dictionary<string, Mesh> bit_ = new Dictionary<string, Mesh>(); static Mesh Bi(string n, System.Func<Bit> f) { if (!bit_.TryGetValue(n, out var m) || !m) bit_[n] = m = f().Mesh(n); return m; }
    Transform Mu(string n, System.Func<Bit> f, Vector3 at, Transform up = null) { var t = Put(n, Bi(n, f), Sae, at, up); if (!up) set_.Add(t.gameObject); return t; }

    // ── 신발 ── 모델에 붙어 있는 신발은 발 뼈째로 오므려 바짓단 속에 감추고, 맨발이랑 벗겨지는 신발을 따로 신김. 뒤꿈치가 빠지면 앞코를 두고 뒤가 덜렁거림
    class Sin { public NolMom m; public Transform[] sin = new Transform[2], bal = new Transform[2], ppyeo = new Transform[2]; public Vector3[] keugi = new Vector3[2]; public bool off, nal; public float slip, t, kk, was; public Chul heel; public Vector3 a, b, w; public Quaternion q0, q1; public int tong; public bool gudu; public readonly bool[] up = new bool[2]; }
    readonly List<Sin> sins = new List<Sin>(); const float Apko = .150f;
    static Bit Gudu() => new Bit().Sin(new Vector3(0, .040f, .055f), new Vector3(.054f, .044f, .122f), WA, KEU, s => s < -.80f ? 180 : s < -.10f ? Mathf.Lerp(128, 96, S(-.80f, -.35f, s)) : Mathf.Lerp(96, 180, S(-.10f, .52f, s)), 2.35f).Sangja_(new Vector3(0, .0195f, -.032f), new Vector3(.031f, .0195f, .028f), GUP).Sangja_(new Vector3(0, .0815f, .098f), new Vector3(.014f, .004f, .008f), GEUM, Quaternion.Euler(12, 0, 0));
    static Bit Danhwa() => new Bit().Sin(new Vector3(0, .046f, .058f), new Vector3(.070f, .052f, .132f), GEOM, GAL, s => s < -.86f ? 180 : s < -.20f ? Mathf.Lerp(150, 132, S(-.86f, -.5f, s)) : Mathf.Lerp(132, 180, S(-.20f, .16f, s)), 2.5f);
    // 발. 가운데가 발등, 앞이 발볼이랑 발가락, 뒤가 뒤꿈치, 위가 바짓단에 들어가는 발목. 엄지는 안쪽
    static Bit Bal_(bool gudu, int i)
    {
        int c = gudu ? STA : YANG; float an = i == 0 ? -1 : 1; if (!gudu) return new Bit().Gong(new Vector3(0, .044f, .058f), new Vector3(.0640f, .044f, .1220f), c, 2.6f, .0015f).Gong(new Vector3(0, .070f, -.004f), new Vector3(.044f, .056f, .046f), c);
        var b = new Bit().Gong(new Vector3(0, .040f, .030f), new Vector3(.0400f, .040f, .080f), c, 2, .0025f).Gong(new Vector3(0, .026f, .098f), new Vector3(.0415f, .0240f, .050f), c, 2, .0030f).Gong(new Vector3(0, .028f, -.024f), new Vector3(.0300f, .028f, .034f), c, 2, .0025f).Gong(new Vector3(0, .072f, -.006f), new Vector3(.035f, .050f, .039f), c); float[] x = { .013f, -.004f, -.015f, -.0235f }, z = { .138f, .140f, .133f, .124f }, r = { .0122f, .0088f, .0082f, .0075f }; for (int k = 0; k < 4; k++) b.Gong(new Vector3(x[k] * an, .0205f, z[k]), new Vector3(r[k], r[k], r[k] * 1.35f), c, 2, -9, 10, 7); return b;
    }
    Sin SinGi(Saram s, bool gudu)
    {
        var n = new Sin { m = s.m, gudu = gudu }; var l = s.f.GetComponentsInChildren<Transform>(true); for (int i = 0; i < 2; i++) { int q = i; n.sin[i] = Mu(gudu ? "구두" : "단화", gudu ? Gudu : Danhwa, Vector3.zero); n.bal[i] = Mu((gudu ? "맨발" : "양말 발") + i, () => Bal_(gudu, q), Vector3.zero); n.ppyeo[i] = l.FirstOrDefault(x => x.name == (q == 0 ? "FootL" : "FootR")); if (n.ppyeo[i]) { n.keugi[i] = n.ppyeo[i].localScale; n.ppyeo[i].localScale = n.keugi[i] * .02f; } } sins.Add(n); s.sin = n; return n;
    }
    void SinBeot() { foreach (var n in sins) for (int i = 0; i < 2; i++) if (n.ppyeo[i]) n.ppyeo[i].localScale = n.keugi[i]; sins.Clear(); }
    void SinNoh()
    {
        float dt = Time.deltaTime; foreach (var s in sins) if (s.m && s.m.nol != null) for (int i = 0; i < 2; i++)
        {
            var q = s.m.nol; var R = q.Turn(Jase.Foot + i) * Quaternion.Euler(0, i == 0 ? 6.9f : -6.9f, 0); var p = q.Spot(Jase.Foot + i, new Vector3(0, -.070f, 0)); s.bal[i].SetPositionAndRotation(p, R); if (i == 0 && s.off) { Nallim(s, dt); continue; }
            if (i == 0 && s.slip > .01f || i == 0 && Mathf.Abs(s.heel.x) > .4f)
            {
                // 앞코를 붙잡고 뒤가 처짐. 땅에 닿으면 더 못 내려감
                float up = Mathf.Max(0, L(p).y), lift = Mathf.Clamp01(up / .10f), to = s.slip * Mathf.Lerp(5, 40, lift); if (dt > 0) s.heel.To(to, 6.5f, .22f, dt); float g = Mathf.Max(0, s.heel.x); var toe = p + R * new Vector3(0, .012f, Apko); float free = Mathf.Asin(Mathf.Clamp(L(toe).y / Apko, -.99f, .99f)) * Mathf.Rad2Deg + Vector3.SignedAngle(Vector3.ProjectOnPlane(R * Vector3.forward, Vector3.up), R * Vector3.forward, R * Vector3.right); g = Mathf.Min(g, Mathf.Max(0, free + 6)); if (dt > 0 && g < 2 && s.was > 9 && s.slip > .15f) s.kk = 1; s.was = g;
                var r = R * Quaternion.Euler(-g, 0, 0); s.sin[0].SetPositionAndRotation(toe - r * new Vector3(0, .012f, Apko) - r * Vector3.forward * .020f * s.slip * Mathf.Clamp01(g / 14), r);
            }
            else s.sin[i].SetPositionAndRotation(p, R);
            float fy = L(p).y; if (fy > .055f) s.up[i] = true; else if (fy < .022f && s.up[i]) { s.up[i] = false; if (s.m.t.vel.magnitude > .5f) Sfx.Play(ear, s.gudu ? Ttogak : Tabak, (s.gudu ? .20f : .13f) * Mathf.Clamp(1.25f - (L(p) - V3(Me.p, 0)).magnitude / 6, 0, 1), R_(.94f, 1.06f)); }
        }
    }
    // 벗겨져서 날아가는 신발. 돌면서 떠올랐다가 두 번 튀고 앉음
    void Nallim(Sin s, float dt)
    {
        s.t += dt; const float A = .52f, B = .20f, D = .11f; float t = s.t, y, u; if (t < A) { u = t / A; y = 4 * .84f * u * (1 - u) + Mathf.Lerp(L(s.a).y, 0, u); u *= .74f; } else if (t < A + B) { float x = (t - A) / B; y = 4 * .085f * x * (1 - x); u = Mathf.Lerp(.74f, .93f, x); if (s.tong == 0) { s.tong = 1; Tuk(s, .5f); } } else { float x = Mathf.Clamp01((t - A - B) / D); y = 4 * .022f * x * (1 - x); u = Mathf.Lerp(.93f, 1, x); if (s.tong == 1) { s.tong = 2; Tuk(s, .25f); } }
        var p = Vector3.Lerp(L(s.a), L(s.b), u); p.y = y; float k = Mathf.Clamp01(t / (A + B)); var q = Quaternion.Slerp(s.q0, s.q1, S(k)) * Quaternion.Euler(720 - 720 * (1 - Mathf.Pow(1 - k, 1.5f)), 0, 0); if (k >= 1) q = s.q1; s.sin[0].localScale = Vector3.one * (1 + .30f * Mathf.Sin(k * Mathf.PI)); var mid = new Vector3(0, .035f, .055f); s.sin[0].SetPositionAndRotation(W(p) + q * -mid + s.q1 * mid + Vector3.up * .02f * Mathf.Sin(k * Mathf.PI), q);
    }
    void Tuk(Sin s, float v) { var p = L(s.sin[0].position); Sfx.Play(ear, "tok", v * Mathf.Clamp(1.3f - (new Vector2(p.x, p.z) - Me.p).magnitude / 7, .1f, 1), .72f); puffs.Dust(new Vector2(p.x, p.z), .22f, 4); }
    static float R_(float a, float b) => Random.Range(a, b);
    static AudioClip Ttogak => Sfx.New("구두 또각", .09f, (t, r) => (Mathf.Sin(t * 2 * Mathf.PI * 860) * .30f + Mathf.Sin(t * 2 * Mathf.PI * 1540) * .16f) * Mathf.Exp(-t * 80) + ((float)r.NextDouble() - .5f) * .34f * Mathf.Exp(-t * 210)); static AudioClip Tabak => Sfx.New("운동화 타박", .10f, (t, r) => ((float)r.NextDouble() - .5f) * .55f * Mathf.Exp(-t * 62) * Mathf.Clamp01(t * 260) + Mathf.Sin(t * 2 * Mathf.PI * 120) * .22f * Mathf.Exp(-t * 60));
    static AudioClip Ttalkkak => Sfx.New("구두 딸깍", .07f, (t, r) => (Mathf.Sin(t * 2 * Mathf.PI * 1180) * .30f + Mathf.Sin(t * 2 * Mathf.PI * 2650) * .14f + ((float)r.NextDouble() - .5f) * .30f * Mathf.Exp(-t * 420)) * Mathf.Exp(-t * 95)); static AudioClip Kkeum_ => Sfx.New("구두 신음", .12f, (t, r) => (Mathf.Sin(t * 2 * Mathf.PI * (150 - 380 * t)) * .5f * Mathf.Exp(-t * 34) + ((float)r.NextDouble() - .5f) * .22f * Mathf.Exp(-t * 150)));

    // ── 쪽지 ── 접힌 종이를 주워 폄. 글씨는 선생님이 매직으로 큼직하게 쓴 것
    class Note { public Vector2 p; public Transform t; public Mesh m; public string word; public Saram by; public TextMeshPro txt; public float open; }
    readonly List<Note> notes = new List<Note>(); int Dap_; Late late_;
    static readonly string[] Mal_ = { "우리 엄마", "안경 쓴\n아저씨", "머리 하얀\n할머니", "빨간 모자\n쓴 사람" };
    void JjokjiNoh_(int i, string word, Saram s)
    {
        var n = new Note { p = new Vector2(s.p.x - .02f, -7.35f - .06f * (i % 2)), word = word }; n.m = new Mesh(); n.m.MarkDynamic(); n.t = Put("쪽지", n.m, paperMat, V3(n.p, .012f)); set_.Add(n.t.gameObject); n.t.localRotation = Quaternion.Euler(0, R(150, 210), 0);
        var x = new GameObject("글씨").AddComponent<TextMeshPro>(); x.transform.SetParent(n.t, false); x.font = talk.font; x.text = n.word; x.fontStyle = FontStyles.Bold; x.enableAutoSizing = true; x.fontSizeMin = .2f; x.fontSizeMax = .84f; x.lineSpacing = -22; x.characterSpacing = -4; x.renderer.sortingOrder = 3; x.color = new Color(.10f, .10f, .13f); x.alignment = TextAlignmentOptions.Center; x.textWrappingMode = TextWrappingModes.NoWrap; x.rectTransform.sizeDelta = new Vector2(.236f, .150f); x.transform.localPosition = new Vector3(0, .0018f, 0); x.transform.localRotation = Quaternion.Euler(90, 0, 0); n.txt = x; Jeop(n, 0); notes.Add(n);
    }
    // 접힌 만큼. 0이면 반으로 접힘, 1이면 다 폄
    void Jeop(Note n, float u)
    {
        const float w = .134f, h = .090f; float a = Mathf.Lerp(12, 177, u) * Mathf.Deg2Rad * .5f, c = Mathf.Sin(a) * h, y = Mathf.Cos(a) * h; var v = new[] { new Vector3(-w, 0, -c), new Vector3(w, 0, -c), new Vector3(-w, y, 0), new Vector3(w, y, 0), new Vector3(-w, 0, c), new Vector3(w, 0, c) }; if (u > .02f) for (int i = 0; i < 6; i++) v[i].y -= y; const float U = .3535f, V0 = .1504f, V1 = .3848f, M = (V0 + V1) / 2; var q = new[] { new Vector2(.004f, V0), new Vector2(U, V0), new Vector2(.004f, M), new Vector2(U, M), new Vector2(.004f, V1), new Vector2(U, V1) };
        n.m.Clear(); n.m.vertices = v.Concat(v).ToArray(); n.m.uv = q.Concat(q).ToArray(); n.m.triangles = new[] { 0, 2, 1, 1, 2, 3, 2, 4, 3, 3, 4, 5, 7, 8, 6, 9, 8, 7, 9, 10, 8, 11, 10, 9 }; n.m.RecalculateNormals(); n.m.RecalculateBounds();
    }
    static AudioClip Baseurak => Sfx.New("쪽지 바스락", .34f, (t, r) => { float g = Mathf.Repeat(t * 23 + .3f * Mathf.Sin(t * 60), 1) < .4f ? 1 : .25f; return ((float)r.NextDouble() * 2 - 1) * .34f * g * Mathf.Clamp01(t * 40) * Mathf.Clamp01((.34f - t) * 9); }); static AudioClip Ppodeuk => Sfx.New("손 뽀드득", .16f, (t, r) => (Mathf.Repeat(t * (190 + 260 * t), 1) - .5f) * .26f * Mathf.Sin(Mathf.PI * Mathf.Min(1, t / .16f)) + ((float)r.NextDouble() - .5f) * .05f);

    // ── 차려 놓기 ── 쪽지 넷, 돗자리, 결승선
    void Mulgeon()
    {
        notes.Clear(); for (int i = 0; i < 4; i++) JjokjiNoh_(i, i == 0 ? Mal_[Dap_] : i == 1 ? "할아버지" : i == 2 ? "파마한\n아줌마" : "모자 쓴\n아저씨", all[i].a);
        // 은박 돗자리. 앉은 사람 둘에 한 장
        foreach (float x in new[] { 11.38f, 13.48f }) { var m = Mu("돗자리", () => { var b = new Bit { tte = .3f, geu = .1f }; for (int i = 0; i < 9; i++) b.Sangja_(new Vector3(-1.0f + .25f * i, .004f + .003f * (i % 2), 0), new Vector3(.1245f, .004f, .62f), i == 0 || i == 8 ? PA : i % 2 == 0 ? EUN : ALAN); return b; }, new Vector3(x, 0, -11.02f)); m.localRotation = Quaternion.Euler(0, R(-3, 3), 0); m.localScale = new Vector3(.94f, 1, 1); }
        Mu("보온병", () => new Bit().Gong(new Vector3(0, .13f, 0), new Vector3(.048f, .13f, .048f), PPAL, 5, .001f).Gong(new Vector3(0, .275f, 0), new Vector3(.043f, .035f, .043f), KEU, 4), new Vector3(12.43f, .008f, -10.62f)); Mu("찬합", () => new Bit().Gong(new Vector3(0, .045f, 0), new Vector3(.12f, .045f, .09f), HA, 7, .001f).Gong(new Vector3(0, .105f, 0), new Vector3(.122f, .016f, .092f), KEU, 7), new Vector3(14.40f, .008f, -10.58f)).localRotation = Quaternion.Euler(0, 24, 0);
        // 결승선. 땅에 그은 흰 줄, 양쪽 막대, 가슴 높이 끈
        var g = Mu("흰 줄", () => new Bit { tte = 0, geu = -1 }.Sangja_(Vector3.zero, new Vector3(.045f, .003f, 2.05f), YANG), new Vector3(Kkeut_, .004f, -9.05f)); foreach (float z in new[] { -6.98f, -11.12f }) Mu("막대", () => new Bit().Gong(new Vector3(0, .55f, 0), new Vector3(.022f, .55f, .022f), PPAL, 6, .001f).Gong(new Vector3(0, .04f, 0), new Vector3(.16f, .045f, .16f), YANG, 3, .001f), new Vector3(Kkeut_, 0, z)); ddi = new Cord(stage, goalMat, 26, 6); set_.Add(ddi.go); ddiT = 0; ddiZ = 0; Ddi(0, null);
        if (!late_) { late_ = new GameObject("손님 뒷손질").AddComponent<Late>(); late_.transform.SetParent(stage, false); late_.go = Dwi_; }
    }
    Cord ddi; float ddiT, ddiZ; readonly Vector3[] dp = new Vector3[26];
    // 결승 끈. 끊은 사람 가슴에 걸려서 끌려가다 떨어짐
    void Ddi(float dt, Vector2? cut)
    {
        if (ddi == null || !ddi.go) return; if (cut is Vector2 c && ddiT == 0) { ddiT = .001f; ddiZ = c.y; Snd("tak", .5f, .7f); } if (ddiT > 0) ddiT += dt; if (ddiT > 1.9f) { ddi.Hide(); return; } float k = Mathf.Clamp01(ddiT * 1.5f); for (int i = 0; i < 26; i++) { float u = i / 25f, z = Mathf.Lerp(-6.98f, -11.12f, u), near = Mathf.Exp(-Mathf.Pow((z - ddiZ) / .55f, 2)), h = .92f - .22f * u * (1 - u); dp[i] = new Vector3(Kkeut_ - (ddiT > 0 ? near * Mathf.Min(1.5f, ddiT * 2.4f) + .4f * k * Mathf.Sin(u * Mathf.PI) : 0) + .012f * Mathf.Sin(u * 11 + Time.time * 5), Mathf.Max(.015f, h - (ddiT > 0 ? ddiT * ddiT * Mathf.Lerp(1.6f, .8f, near) : 0)), z); } ddi.Draw(dp, i => .011f);
    }
    // 뼈가 다 놓인 다음에 하는 일. 신발이 발을 따라가고, 고른 사람 테두리, 가리키는 손가락
    void Dwi_() { if (all.Count == 0) return; if (Na != null && Na.b != null && Na.b.m && Na.b.m.nol != null) MojaMat(Na); foreach (var n in notes) if (n.t && n.txt) n.txt.enabled = n.open > .8f && Vector3.Dot(n.t.up, Lens.transform.position - n.t.position) > 0; foreach (var j in all) { Jeogeo(j.a); Jeogeo(j.b); } if (Dap != null && Dap.an_ && Dap.m && Dap.m.nol != null) Dap.an_.SetPositionAndRotation(Dap.m.nol.Spot(Jase.Head, V(0, .132f, .142f)), Dap.m.nol.Turn(Jase.Head)); SinNoh(); Tteuri(); if (Me != null && Me.jse == "가리킴") Geomji(); }

    // ── 고른 사람 ── 테두리를 노랗게
    Renderer[] tti; Color tti0; float tti1; readonly List<(Renderer r, Color c, float w)> ttiWas = new List<(Renderer, Color, float)>(); MaterialPropertyBlock tb_; static readonly Color Norang = new Color(1.9f, 1.45f, .18f, 1);
    void Boyeo(Hubo h) { tb_ = tb_ ?? new MaterialPropertyBlock(); foreach (var (r, c, w) in ttiWas) if (r) Tteu(r, c, w); ttiWas.Clear(); tti = null; if (h == null || !h.f) return; tti = h.f.GetComponentsInChildren<Renderer>(); foreach (var r in tti) if (r.sharedMaterial && r.sharedMaterial.HasProperty("_LineColor")) ttiWas.Add((r, r.sharedMaterial.GetColor("_LineColor"), r.sharedMaterial.GetFloat("_LinePixels"))); }
    void Tteu(Renderer r, Color c, float w) { r.GetPropertyBlock(tb_); tb_.SetColor("_LineColor", c); tb_.SetFloat("_LinePixels", w); r.SetPropertyBlock(tb_); }
    void Tteuri() { if (tti == null) return; float w = 3.2f + .5f * Mathf.Sin(Time.time * 9); foreach (var (r, _, _) in ttiWas) if (r) Tteu(r, Norang, w); }

    // ── 밝기 ── 해를 등지고 뛰니 얼굴이 그늘에 묻힘. 모래밭에서 되비치는 빛만큼 그늘을 밝힘
    readonly List<(Renderer r, Color a, Color b)> balg = new List<(Renderer, Color, Color)>(); public static float balgi = 1.24f;
    void Balgge(FolkAnim f, float k) { tb_ = tb_ ?? new MaterialPropertyBlock(); foreach (var r in f.GetComponentsInChildren<Renderer>()) { var m = r.sharedMaterial; if (!m || !m.HasProperty("_ShadeTint") || !m.HasProperty("_FaceShade")) continue; Color a = m.GetColor("_ShadeTint"), b = m.GetColor("_FaceShade"); balg.Add((r, a, b)); Balg(r, a * k, b * Mathf.Lerp(1, k, .8f)); } }
    void Balg(Renderer r, Color a, Color b) { r.GetPropertyBlock(tb_); tb_.SetVector("_ShadeTint", a); tb_.SetColor("_FaceShade", b); r.SetPropertyBlock(tb_); }
    void Balg0() { foreach (var (r, a, b) in balg) if (r) Balg(r, a, b); balg.Clear(); }

    // ── 검지 펴기 ── 주먹 쥔 왼손에서 검지만 처음 뼈 자리로
    Transform[] gj; Quaternion[] gjQ; FolkAnim gjF;
    void Geomji()
    {
        if (gjF != My.f) { gjF = My.f; var s = My.f.GetComponentInChildren<SkinnedMeshRenderer>(); var bs = s.bones; var bp = s.sharedMesh.bindposes; int I(string n) => System.Array.FindIndex(bs, t => t && t.name == n); var l = new[] { "HandR", "IdxAR", "IdxBR" }; gj = new Transform[2]; gjQ = new Quaternion[2]; for (int k = 1; k < 3; k++) { int a = I(l[k - 1]), b = I(l[k]); if (a < 0 || b < 0) { gj = null; return; } gj[k - 1] = bs[b]; gjQ[k - 1] = (bp[a] * bp[b].inverse).rotation; } }
        if (gj == null) return; for (int k = 0; k < 2; k++) gj[k].localRotation = gjQ[k];
    }

    // ── 손에 든 것 ── 부채, 사진기, 김밥
    Transform Buchae() => Mu("부채", () => new Bit().Pan(new Vector3(0, .185f, 0), .100f, .002f, HA, PA).Pan(new Vector3(0, .185f, 0), .058f, .0035f, KEU).Tong(new[] { new Vector3(0, -.055f, 0), new Vector3(0, .02f, 0), new Vector3(0, .10f, 0) }, .0075f, NA), Vector3.down * 9);
    Transform Sajin() => Mu("사진기", () => new Bit().Gong(Vector3.zero, new Vector3(.060f, .036f, .019f), GEOM, 7).Gong(new Vector3(0, .012f, 0), new Vector3(.0605f, .014f, .0195f), EUN, 7).Gong(new Vector3(.012f, -.004f, .026f), new Vector3(.024f, .024f, .014f), GEOM, 3).Pan(new Vector3(.012f, -.004f, .0405f), .015f, .001f, NAM).Gong(new Vector3(-.036f, .030f, .008f), new Vector3(.014f, .009f, .014f), KEU, 5), Vector3.down * 9);
    static Bit GimBit(Bit b, Vector3 at, Quaternion r) => b.Tong(new[] { at + r * new Vector3(0, 0, -.011f), at + r * new Vector3(0, 0, .011f) }, .0205f, GIM, 14).Pan2(at, r, .0195f, .0114f, BAP).Pan2(at, r, .0085f, .0120f, NO);
    Transform Gimbap() => Mu("은박 김밥", () => { var b = new Bit().Gong(new Vector3(0, .006f, 0), new Vector3(.105f, .012f, .055f), EUN, 5); for (int i = 0; i < 5; i++) GimBit(b, new Vector3(-.066f + .033f * i, .030f, .004f * (i % 2)), Quaternion.Euler(0, 78, 0)); return b; }, Vector3.down * 9);
    Transform Hana_() => Mu("김밥 하나", () => GimBit(new Bit(), Vector3.zero, Quaternion.identity), Vector3.down * 9);
    Transform Angyeong() => Mu("안경", () => { var b = new Bit { tte = .3f }; for (int s = -1; s <= 1; s += 2) { var p = new Vector3[21]; for (int i = 0; i <= 20; i++) { float a = i * Mathf.PI * 2 / 20; p[i] = new Vector3(s * .046f + .036f * Mathf.Cos(a), .030f * Mathf.Sin(a), -.006f * Mathf.Abs(Mathf.Cos(a)) * 0); } b.Tong(p, .0032f, GEOM, 6); b.Tong(new[] { new Vector3(s * .082f, .006f, 0), new Vector3(s * .112f, .006f, -.020f), new Vector3(s * .128f, .004f, -.080f) }, .0028f, GEOM, 6); } return b.Tong(new[] { new Vector3(-.011f, .004f, 0), new Vector3(0, .010f, .003f), new Vector3(.011f, .004f, 0) }, .0030f, GEOM, 6); }, Vector3.down * 9);

    // ── 옷 갈아입히기 ── 같은 사람이 둘로 안 보이게 물빛만 바꿈. 색 표를 먼저 만들어서 한 번에 갈아 끼움
    static readonly Dictionary<string, Texture2D> mul_ = new Dictionary<string, Texture2D>(); static bool Muchang => SystemInfo.graphicsDeviceType == UnityEngine.Rendering.GraphicsDeviceType.Null;
    // g는 (색상 0~360, 진하기, 밝기)를 받아 새 값을 돌려줌. x가 음수면 그대로
    static Texture2D Mulgam(string n, Texture src, System.Func<float, float, float, Vector3> g, int max = 1024)
    {
        if (mul_.TryGetValue(n, out var t) && t) return t; int w = Mathf.Min(max, src.width); var rt = RenderTexture.GetTemporary(w, w, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB); Graphics.Blit(src, rt); var was = RenderTexture.active; RenderTexture.active = rt; t = new Texture2D(w, w, TextureFormat.RGBA32, true, false) { name = n, wrapMode = src.wrapMode }; t.ReadPixels(new Rect(0, 0, w, w), 0, 0, false); RenderTexture.active = was; RenderTexture.ReleaseTemporary(rt);
        var d = new int[32768 * 3]; for (int i = 0; i < 32768; i++) { var c = new Color(((i >> 10) * 8 + 4) / 255f, ((i >> 5 & 31) * 8 + 4) / 255f, ((i & 31) * 8 + 4) / 255f); Color.RGBToHSV(c, out var h, out var s, out var v); var q = g(h * 360, s, v); if (q.x < 0) continue; var e = Color.HSVToRGB(Mathf.Repeat(q.x / 360, 1), Mathf.Clamp01(q.y), Mathf.Clamp01(q.z)); d[i * 3] = Mathf.RoundToInt((e.r - c.r) * 255); d[i * 3 + 1] = Mathf.RoundToInt((e.g - c.g) * 255); d[i * 3 + 2] = Mathf.RoundToInt((e.b - c.b) * 255); }
        var px = t.GetPixels32(0); for (int i = 0; i < px.Length; i++) { var p = px[i]; int k = ((p.r >> 3) << 10 | (p.g >> 3) << 5 | p.b >> 3) * 3; if (d[k] == 0 && d[k + 1] == 0 && d[k + 2] == 0) continue; px[i] = new Color32((byte)Mathf.Clamp(p.r + d[k], 0, 255), (byte)Mathf.Clamp(p.g + d[k + 1], 0, 255), (byte)Mathf.Clamp(p.b + d[k + 2], 0, 255), p.a); } t.SetPixels32(px, 0); t.Apply(true, true); return mul_[n] = t;
    }
    void Ip(FolkAnim f, string n, System.Func<float, float, float, Vector3> g) { if (Muchang) return; var a = Mulgam(n, f.Lit, g); var b = Mulgam(n + "_그늘", f.Dim, g); foreach (var r in f.GetComponentsInChildren<Renderer>()) foreach (var m in r.sharedMaterials) if (m && m.HasProperty("_ShadeMap")) { m.SetTexture("_BaseMap", a); m.SetTexture("_ShadeMap", b); } }
    // 얼굴 바꾸기. from은 얼굴을 빌려 올 사람. g를 주면 눈썹이랑 수염 빛깔도 바꿈
    void Eolgul(FolkAnim f, string from, System.Func<float, float, float, Vector3> g = null) { var a = f.GetComponent<Acting>(); if (!a || Muchang) return; var p = Resources.Load<GameObject>("Baeu/" + from); var l = p ? p.GetComponent<Acting>().faces : a.faces; if (g != null) { var done = new Dictionary<Texture2D, Texture2D>(); l = l.Select(t => { if (!t) return t; if (!done.TryGetValue(t, out var o)) done[t] = o = Mulgam("얼굴_" + f.name + "_" + t.name, t, g); return o; }).ToArray(); } a.faces = l; f.Mood(l[0], l[1]); }
    static readonly Vector3 Geudae = new Vector3(-1, 0, 0); static bool Sa_(float x, float a, float b) => x >= a && x <= b;
}
