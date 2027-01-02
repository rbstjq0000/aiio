using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 꾸미는 것들(2027-01-02 사용자: "커스터마이징도 다양하게좀 짜줘 개성있는거도 좀 넣고"). 모자, 안경, 얼굴 장난, 등에 메는 것, 뒷머리
// 모양이랑 그림은 blender/kku.py가 Resources/Kku에 적음. 자리는 머리뼈랑 가슴뼈 기준 미터(X 오른쪽, Y 위, Z 앞). 고르는 건 Moseup.cs
public static class Kku
{
    public class Got { public string n; public int ppyeo; public Vector3 jari; public float r, h, g; public Mesh m; public (int j, int s, int n)[] kk; }      // ppyeo 0 머리 1 가슴. r이 있으면 머리카락을 그 안으로 누름
    // 이름, 모형, 처음 빛깔(Moseup.Saek 번호. -1이면 빛깔을 못 바꿈)
    public static readonly (string n, string mo, int saek)[]
        Moja = { ("없음", "", -1), ("야구모자", "야구모자", 3), ("거꾸로 쓴 모자", "거꾸로모자", 2), ("벙거지", "벙거지", 8), ("털모자", "털모자", 4), ("두건", "두건", 2), ("왕리본", "왕리본", 8), ("꽃핀", "꽃핀", 2), ("물안경", "물안경", 4), ("왕관", "왕관", -1), ("신문지 모자", "신문지모자", -1), ("양은냄비", "양은냄비", -1), ("고깔", "고깔", 7), ("수박", "수박", -1) },
        Angyeong = { ("없음", "", -1), ("뿔테", "뿔테", -1), ("동그란 안경", "동그란안경", -1), ("색안경", "색안경", -1), ("셀로판 안경", "셀로판안경", -1), ("뱅글뱅글", "뱅글안경", -1), ("코주부", "코주부", -1) },
        Deung = { ("없음", "", -1), ("책가방", "책가방", 2), ("보자기 망토", "망토매듭", 8), ("잠자리채", "잠자리채", -1), ("집 열쇠", "집열쇠", 2) };
    // 머리 모양. 얼굴이랑 따로 고름. 모형은 머리_이름이랑 흔들리는 꼬리_이름
    public static readonly (string n, string mo)[] Meori = { ("그대로", ""), ("더벅머리", "더벅"), ("바가지머리", "바가지"), ("가르마머리", "가르마"), ("스포츠머리", "스포츠"), ("빡빡머리", "빡빡"), ("삐죽머리", "삐죽"), ("닭벼슬머리", "닭벼슬"), ("앞머리만", "앞머리만"), ("뽀글머리", "뽀글"), ("단발머리", "단발"), ("양갈래", "양갈래"), ("땋은 머리", "땋은"), ("하나로 묶기", "묶은"), ("사과머리", "사과") };
    public static string MeoriOf(Moseup m) => m.mh > 0 ? Meori[m.mh].mo : m.Model switch { "dong" => "삐죽", "soon" => "사과", "yun" => "묶은", _ => "" };      // 모자가 머리를 어떻게 누를지 보려고
    public static readonly string[] Nakseo = { "없음", "코반창고", "볼반창고", "앞니", "주근깨", "콧물", "고양이수염", "콧수염", "매직안경", "바보" }, Nakseo_ = { "없음", "코 반창고", "볼 반창고", "앞니 빠짐", "주근깨", "콧물", "고양이 수염", "콧수염", "매직 안경", "바보" };

    static Dictionary<string, Got> da; public static Got Of(string n) { if (da == null) Ilgi(); return n != "" && da.TryGetValue(n, out var g) ? g : null; }
    static void Ilgi()
    {
        da = new Dictionary<string, Got>(); byte[] b = null; if (Geurim.Dir is { } d && File.Exists(d + "/Kku/kku.bytes")) b = File.ReadAllBytes(d + "/Kku/kku.bytes"); else { var t = Resources.Load<TextAsset>("Kku/kku"); if (t) b = t.bytes; } if (b == null) return;
        using var r = new BinaryReader(new MemoryStream(b)); for (int k = r.ReadInt32(); k > 0; k--)
        {
            var g = new Got { n = System.Text.Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32())), ppyeo = r.ReadInt32() }; g.jari = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); g.r = r.ReadSingle(); g.h = r.ReadSingle(); g.g = r.ReadSingle(); int v = r.ReadInt32(), t = r.ReadInt32(); g.kk = new (int, int, int)[r.ReadInt32()]; for (int i = 0; i < g.kk.Length; i++) g.kk[i] = (r.ReadInt32(), r.ReadInt32(), r.ReadInt32());
            var p = new Vector3[v]; var n = new Vector3[v]; var u = new Vector2[v]; var o = new Vector2[v]; bool an = System.Array.Exists(Angyeong, x => x.mo == g.n); for (int i = 0; i < v; i++) { p[i] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); n[i] = new Vector3(r.ReadSingle(), r.ReadSingle(), r.ReadSingle()); u[i] = new Vector2(r.ReadSingle(), r.ReadSingle()); o[i] = new Vector2(an ? .45f : .85f, .42f); }
            var x3 = new int[t * 3]; for (int i = 0; i < x3.Length; i++) x3[i] = r.ReadUInt16(); g.m = new Mesh { name = g.n, hideFlags = HideFlags.HideAndDontSave, vertices = p, normals = n, uv = u, uv2 = new Vector2[v], uv3 = o, triangles = x3 }; g.m.RecalculateBounds(); da[g.n] = g;
        }
        for (int k = r.ReadInt32(); k > 0; k--) { var q = new Mom { n = System.Text.Encoding.UTF8.GetString(r.ReadBytes(r.ReadInt32())), ny = r.ReadInt32(), na = r.ReadInt32() }; q.R = new float[q.ny * q.na]; for (int i = 0; i < q.R.Length; i++) q.R[i] = r.ReadInt16() / 10000f; q.ng = r.ReadInt32(); q.T = new float[q.ng * q.ng]; for (int i = 0; i < q.T.Length; i++) q.T[i] = r.ReadInt16() / 10000f; mom[q.n] = q; }
    }
    // 몸통이 얼마나 굵은가. 높이랑 방향마다 둘레(R), 위에서 본 어깨 높이(T). blender/kku_mom.py가 잼
    public class Mom
    {
        public string n; public int ny, na, ng; public float[] R, T;
        public float Dul(float y, float x, float z) { float i = Mathf.Clamp((y + .30f) / .018f, 0, ny - 1.001f), a = Mathf.Repeat(Mathf.Atan2(x, z) / (2 * Mathf.PI), 1) * na; int i0 = (int)i, a0 = (int)a % na, a1 = (a0 + 1) % na; float u = i - i0, w = a - (int)a; return Mathf.Lerp(Mathf.Lerp(R[i0 * na + a0], R[i0 * na + a1], w), Mathf.Lerp(R[(i0 + 1) * na + a0], R[(i0 + 1) * na + a1], w), u); }
        public float Wi(float x, float z) { float i = x / .010f + ng / 2, k = z / .010f + ng / 2; int i0 = Mathf.FloorToInt(i), k0 = Mathf.FloorToInt(k); if (i0 < 0 || k0 < 0 || i0 > ng - 2 || k0 > ng - 2) return -1; float a = -1; for (int q = 0; q < 2; q++) for (int w = 0; w < 2; w++) a = Mathf.Max(a, T[(k0 + q) * ng + i0 + w]); return a; }
        public float Dwi { get { float a = 0; for (int i = 6; i < 20; i++) for (int k = -3; k <= 3; k++) a = Mathf.Max(a, R[i * na + na / 2 + k] * Mathf.Cos(k * 2 * Mathf.PI / na)); return a; } }      // 등이 얼마나 뒤로 나왔나
    }
    static readonly Dictionary<string, Mom> mom = new Dictionary<string, Mom>(); static readonly Dictionary<string, Mesh> majeun = new Dictionary<string, Mesh>(); public static Mom MomOf(string n) { if (da == null) Ilgi(); return mom.TryGetValue(n, out var m) ? m : null; }
    // 그 몸에 맞춘 것. 끈은 옷에 착 감기게, 가방이랑 열쇠는 통째로 몸 바로 바깥에
    public static Mesh Mat(Got g, string nu)
    {
        var mo = g.ppyeo == 1 && g.kk.Length > 0 ? MomOf(nu) : null; if (mo == null) return g.m; if (majeun.TryGetValue(g.n + nu, out var m) && m) return m; var p = g.m.vertices; var o = new Vector3[p.Length]; float dz = 0;
        foreach (var (j, s, n) in g.kk) if (j == 3) { dz = -(mo.Dwi + .004f) + .096f; for (int i = s; i < s + n; i++) o[i].z = dz; } else if (j == 2) { var c = Vector3.zero; float z0 = 9; for (int i = s; i < s + n; i++) { c += p[i] / n; z0 = Mathf.Min(z0, p[i].z); } var d = new Vector3(0, 0, mo.Dul(c.y, 0, 1) + .002f - z0); for (int i = s; i < s + n; i++) o[i] = d; }
        foreach (var (j, s, n) in g.kk)
        {
            if (j != 1) continue; var d = new Vector3[n]; for (int i = 0; i < n; i++) { var v = p[s + i]; float w = Mathf.SmoothStep(0, 1, Mathf.InverseLerp(-.097f, -.060f, v.z)), r = new Vector2(v.x, v.z).magnitude, r1 = mo.Dul(v.y, v.x, v.z) + .005f, t = mo.Wi(v.x, v.z); var a = new Vector3(v.x, 0, v.z) / Mathf.Max(r, .001f) * (r1 - r); var b = new Vector3(0, t + .005f - v.y, 0); var q = v.y < .06f || t < 0 ? a : v.y > .135f ? b : Mathf.Abs(r1 - r) < Mathf.Abs(b.y) ? a : b; d[i] = Vector3.Lerp(new Vector3(0, 0, dz), q, w); }
            for (int i = 0; i < n; i++) { var c = Vector3.zero; float su = 0; for (int k = 0; k < n; k++) { float e = (p[s + k] - p[s + i]).sqrMagnitude; if (e > .0009f) continue; e = Mathf.Exp(-e / .00022f); c += d[k] * e; su += e; } o[s + i] = c / su; }
        }
        for (int i = 0; i < p.Length; i++) p[i] += o[i]; m = Object.Instantiate(g.m); m.name = g.n; m.hideFlags = HideFlags.HideAndDontSave; m.vertices = p; m.RecalculateBounds(); return majeun[g.n + nu] = m;
    }
    // 보자기는 그림에서 여기. blender/kku.py의 bojagi 자리
    public static Rect Bojagi = new Rect(.6328f, .6562f, .25f, .25f);

    static readonly int M_ = Shader.PropertyToID("_OtM"), A_ = Shader.PropertyToID("_OtA");
    // 몸에서 쓰는 재질을 그대로 베껴서 빛깔이랑 그늘이 몸이랑 맞음
    public static Material Jaejil(Material mom, Color c)
    {
        var m = new Material(mom) { name = "꾸민 것" }; m.SetTexture("_BaseMap", Geurim.Get("Kku/kku_C")); m.SetTexture("_ShadeMap", Geurim.Get("Kku/kku_S")); m.SetTexture("_FaceMap", Texture2D.blackTexture); m.SetTexture("_BlinkMap", Texture2D.blackTexture); m.SetTexture(M_, Geurim.Get("Kku/kku_M")); m.SetTexture("_OtP", Texture2D.blackTexture); c.a = 1; m.SetColor(A_, c); foreach (var k in new[] { "_OtB", "_OtC", "_OtH" }) m.SetColor(k, Color.clear); m.SetVector("_Sum", Vector4.zero); return m;
    }
    public static Transform Chatgi(Transform g, string n) { foreach (var t in g.GetComponentsInChildren<Transform>(true)) if (t.name == n) return t; return null; }
}

// 몸에 붙은 것들을 데리고 다님. 몸이 안 보이면 같이 안 보이고, 비쳐 보이거나 젖는 것도 같이
[DefaultExecutionOrder(99)]
public class KkuMom : MonoBehaviour
{
    SkinnedMeshRenderer s; FolkAnim f; Transform head, chest, tuft; readonly List<(MeshRenderer r, int mu)> l = new List<(MeshRenderer, int)>(); /* 1 모자, 2 머리카락 */ Kku.Got mo; string nu = "boy"; Transform kkori; Quaternion kq; Vector3 bj; float br, bh, bg; Quaternion hq; float hk = 1; Mangto mang; MaterialPropertyBlock b; Texture2D nat; bool ip, gyeop, nul; int dol; public string jeok = "";
    static readonly int Bag_ = Shader.PropertyToID("_BagA"), Face_ = Shader.PropertyToID("_FaceMap");
    public static void Ipda(GameObject g, Moseup m) { if (!g.TryGetComponent<KkuMom>(out var k)) { if (m.Maen) return; k = g.AddComponent<KkuMom>(); } k.Ip(m); }
    void Chiwo() { foreach (var (r, _) in l) if (r) { Destroy(r.sharedMaterial); r.enabled = false; Destroy(r.gameObject); } l.Clear(); if (mang != null) mang.Chiwo(); mang = null; if (nul && f) f.Bagaji(Vector3.zero, Vector3.up, 0); nul = false; mo = null; if (tuft) tuft.localScale = Vector3.one; if (kkori) Destroy(kkori.gameObject); tuft = kkori = null; }
    void OnDestroy() => Chiwo();
    void Ip(Moseup m)
    {
        Chiwo(); s = GetComponentInChildren<SkinnedMeshRenderer>(true); f = GetComponent<FolkAnim>(); head = Kku.Chatgi(transform, "Head"); chest = Kku.Chatgi(transform, "Chest"); if (!s || !head || !chest) return; b ??= new MaterialPropertyBlock(); nu = m.Model; hk = nu == "deok" ? 1.033f : 1; hq = Bon(head);
        var mj = Kku.Moja[m.mj]; mo = Butyeo(mj.mo, m.mjC, mj.saek, 1); string mh = Kku.MeoriOf(m); br = 0; if (mo != null) { bj = mo.jari; br = mo.r; bh = mo.h; bg = mo.g; if (mh is "삐죽" or "닭벼슬" or "뽀글" && mo.n is "왕리본" or "고깔" || mh == "사과" && mo.n == "고깔") { bj = new Vector3(0, .206f, .004f); br = .1290f; bh = 1.06f; bg = 0; } if (mh == "묶은") bh = -bh; }      /* 삐죽머리는 머리띠에도 눌리고, 하나로 묶은 머리는 모자 밑으로 나옴 */ Butyeo(Kku.Angyeong[m.an].mo, -1, -1, 0); var d = Kku.Deung[m.de]; Butyeo(d.mo, m.deC, d.saek, 0); if (m.kk > 0) Butyeo("꽁지머리", -1, -1, 0, m.Meoripit); if (m.mh > 0)
        {
            string n = Kku.Meori[m.mh].mo; Butyeo("머리_" + n, -1, -1, 2, m.Meoripit); var g = Kku.Of("꼬리_" + n); tuft = Kku.Chatgi(transform, "Tuft"); if (tuft) { int ti = System.Array.IndexOf(s.bones, tuft); kq = (ti < 0 ? tuft.localRotation : Quaternion.Inverse(head.rotation) * s.transform.rotation * s.sharedMesh.bindposes[ti].inverse.rotation); tuft.localScale = Vector3.one * .001f; }
            if (g != null) { kkori = new GameObject("꾸민 것").transform; kkori.SetParent(head, false); Butyeo("꼬리_" + n, -1, -1, 2, m.Meoripit); var x = l[^1].r.transform; kkori.localPosition = x.localRotation * (g.jari * x.localScale.y); x.SetParent(kkori, false); }
        } if (d.mo == "망토매듭") mang = new Mangto(this, chest, Bon(chest), Bon(Kku.Chatgi(transform, "Hips")), Jaejil_(m.deC, d.saek), Kku.MomOf(nu), Kdae);
        nat = null; ip = Kku.Nakseo[m.na] == "앞니"; if (m.na > 0) nat = Geurim.Get("Kku/nat_" + Kku.Nakseo[m.na]); if (f) f.Paint(ip ? null : nat); Dasi();
    }
    // 그 뼈가 가만히 섰을 때 돌아가 있는 만큼
    Quaternion Bon(Transform t) { int i = System.Array.IndexOf(s.bones, t); return i < 0 ? Quaternion.identity : Quaternion.Inverse(Quaternion.Inverse(transform.rotation) * s.transform.rotation * s.sharedMesh.bindposes[i].inverse.rotation); }
    Material Jaejil_(int c, int c0, Color? pit = null) => Kku.Jaejil(s.sharedMaterial, pit ?? Moseup.Saek[c >= 0 ? c : Mathf.Max(0, c0)].c);
    Kku.Got Butyeo(string n, int c, int c0, int mu, Color? pit = null)
    {
        var g = Kku.Of(n); if (g == null) return null; var t = g.ppyeo == 0 ? head : chest; var q = g.ppyeo == 0 ? hq : Bon(t); var o = new GameObject("꾸민 것"); o.layer = s.gameObject.layer; o.transform.SetParent(t, false); o.transform.localRotation = q; o.transform.localScale = Vector3.one * ((g.ppyeo == 0 ? hk : 1) / Mathf.Max(1e-4f, t.lossyScale.x / Kdae)); if (mu == 2 && nu == "deok") o.transform.localScale = Vector3.Scale(o.transform.localScale, new Vector3(1.07f, 1, 1)); /* 덕배는 머리통이 넓음 */ o.AddComponent<MeshFilter>().sharedMesh = Kku.Mat(g, nu); var r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = Jaejil_(c, c0, pit); l.Add((r, mu)); return g;
    }
    float Kdae => Mathf.Max(1e-4f, transform.lossyScale.x);      // 덕순이처럼 통째로 작은 몸
    void LateUpdate() { if (!s) return; if (mang != null) mang.Dol(Time.deltaTime); Dasi(); }
    // 사진 찍기 바로 앞에도 부름
    public void Dasi(bool gara = false)
    {
        if (!s || b == null) return; s.forceMatrixRecalculationPerRender = gara; /* 같은 장에 갈아입고 찍을 때만 */ if (gara && mang != null) mang.Naerim(); if (dol++ % 12 == 0 || gara) gyeop = Sseum("바가지") || Sseum("머리띠"); bool sum = gyeop && mo != null && (mo.r > .1f || mo.n == "왕관"), on = s.enabled && s.gameObject.activeInHierarchy; if (kkori && tuft) kkori.localRotation = tuft.localRotation * Quaternion.Inverse(kq);
        if (br > 0 && f && !(gyeop && Sseum("바가지"))) { var q = head.rotation * hq; if (sum) { if (nul) f.Bagaji(Vector3.zero, Vector3.up, 0); nul = false; } else { f.Bagaji(head.position + q * bj * (hk * Kdae), q * Quaternion.Euler(bg, 0, 0) * Vector3.up, br * hk * Kdae, bh); nul = true; } }
        s.GetPropertyBlock(b); var ge = b.GetTexture(Face_); foreach (var (r, mu) in l) if (r && mu == 2) { r.enabled = on; r.shadowCastingMode = s.shadowCastingMode; r.SetPropertyBlock(b); }      // 머리카락은 모자에 같이 눌림
        b.SetVector(Bag_, Vector4.zero); foreach (var (r, mu) in l) { if (!r || mu == 2) continue; r.enabled = on && !(mu == 1 && sum); r.shadowCastingMode = s.shadowCastingMode; r.SetPropertyBlock(b); } if (mang != null) mang.Bom(on, s.shadowCastingMode, b);
        if (ip && f) { bool w = ge == null || ge.name.EndsWith("_F"); f.Paint(w ? nat : null); }
    }
    bool Sseum(string n) { var t = head.Find(n); return t && t.gameObject.activeSelf; }
    // 등에 쪽지를 붙일 때 가방이나 망토만큼 뒤로
    public float Deungkke => mang != null ? .035f : l.Exists(x => x.r && x.r.GetComponent<MeshFilter>().sharedMesh.name == "책가방") ? .128f + (Kku.MomOf(nu)?.Dwi ?? .096f) - .096f : 0;
}

// 보자기 망토. 어깨에 윗줄만 붙고 나머지는 늘어져서 뛰면 펄럭임. 등이랑 다리는 못 뚫음
public class Mangto
{
    const int W = 8, H = 10; const float Gil = .44f, Wi = .25f, Arae = .44f; readonly Vector3[] p = new Vector3[W * H], was = new Vector3[W * H]; readonly Vector3[] v = new Vector3[W * H * 2], n = new Vector3[W * H * 2]; readonly float[] ga = new float[H]; readonly Mesh m; readonly GameObject o; readonly MeshRenderer r; readonly Transform chest, hips, me; readonly Quaternion q, qh; readonly Kku.Mom mom; readonly float k, dwi; readonly Transform[] leg = new Transform[6]; float nam; bool cheo = true; Vector3 jn;
    public Mangto(KkuMom km, Transform c, Quaternion q, Quaternion qh, Material mat, Kku.Mom mo, float k)
    {
        me = km.transform; chest = c; this.q = q; this.qh = qh; mom = mo; this.k = k; dwi = mo != null ? mo.Dwi : .097f; hips = Kku.Chatgi(me, "Hips"); int i = 0; foreach (var s in new[] { "LegUL", "LegLL", "FootL", "LegUR", "LegLR", "FootR" }) leg[i++] = Kku.Chatgi(me, s); for (int j = 0; j < H; j++) ga[j] = Mathf.Lerp(Wi, Arae, Mathf.Pow(j / (H - 1f), .8f));
        o = new GameObject("꾸민 것"); o.transform.SetParent(me, false); o.layer = c.gameObject.layer; m = new Mesh { name = "망토", hideFlags = HideFlags.HideAndDontSave }; m.MarkDynamic(); var u = new Vector2[v.Length]; var ol = new Vector2[v.Length]; var t = new List<int>(); var z = Kku.Bojagi;
        for (int j = 0; j < H; j++) for (int a = 0; a < W; a++) for (int s = 0; s < 2; s++) { int x = s * W * H + j * W + a; u[x] = new Vector2(z.x + z.width * (.02f + .96f * a / (W - 1f)), z.yMax - z.height * (.02f + .96f * j / (H - 1f))); ol[x] = new Vector2(.8f, .42f); }
        for (int j = 0; j < H - 1; j++) for (int a = 0; a < W - 1; a++) { int x = j * W + a, y = x + W * H; t.AddRange(new[] { x, x + 1, x + W + 1, x, x + W + 1, x + W, y, y + W + 1, y + 1, y, y + W, y + W + 1 }); }
        void Gyeot(int a, int c1) { int y = W * H; t.AddRange(new[] { a, c1 + y, c1, a, a + y, c1 + y }); } for (int a = 0; a < W - 1; a++) Gyeot((H - 1) * W + a, (H - 1) * W + a + 1); for (int a = W - 1; a > 0; a--) Gyeot(a, a - 1); for (int j = H - 1; j > 0; j--) Gyeot(j * W + W - 1, (j - 1) * W + W - 1); for (int j = 0; j < H - 1; j++) Gyeot(j * W, (j + 1) * W);
        m.vertices = v; m.uv = u; m.uv2 = new Vector2[v.Length]; m.uv3 = ol; m.SetTriangles(t, 0); o.AddComponent<MeshFilter>().sharedMesh = m; r = o.AddComponent<MeshRenderer>(); r.sharedMaterial = mat;
    }
    public void Chiwo() { if (r) Object.Destroy(r.sharedMaterial); if (o) { r.enabled = false; Object.Destroy(o); } Object.Destroy(m); }
    public void Bom(bool on, UnityEngine.Rendering.ShadowCastingMode s, MaterialPropertyBlock b) { if (!r) return; r.enabled = on; r.shadowCastingMode = s; r.SetPropertyBlock(b); }
    // 어깨 위로 둥글게 얹힌 윗줄. 가슴뼈 기준
    Vector3 Wit(int a) { float u = a / (W - 1f) * 2 - 1, k = Mathf.Abs(u); var v = new Vector3(u * .088f, .158f + .006f * Mathf.Sin(k * 3.1f) - .006f * k, Mathf.Lerp(-.083f, -.004f, k * k * k)); if (mom != null) { float t = mom.Wi(v.x, v.z); if (t > .08f) v.y = Mathf.Max(v.y - .012f, t + .008f); } return v; }
    Vector3 C(Vector3 x) => chest.position + chest.rotation * q * (x * k);
    // 처음이나 딴 데로 옮겨졌을 때. 늘어뜨린 채로 다시
    public void Naerim() { for (int j = 0; j < H; j++) for (int a = 0; a < W; a++) { float u = a / (W - 1f) * 2 - 1; var w = Wit(a); p[j * W + a] = was[j * W + a] = C(j == 0 ? w : new Vector3(Mathf.Lerp(w.x, u * ga[j] / 2, Mathf.Min(1, j / 3f)), w.y - Gil * j / (H - 1f), Mathf.Min(w.z, -dwi - .016f) - .03f * j / (H - 1f) - .015f * (1 - u * u))); } cheo = false; for (int i = 0; i < 50; i++) Hae(1 / 60f); Geurigi(); }
    public void Dol(float dt) { if (cheo || (C(Wit(3)) - p[3]).sqrMagnitude > .6f) { Naerim(); return; } nam = Mathf.Min(nam + dt, .07f); while (nam >= 1 / 60f) { nam -= 1 / 60f; Hae(1 / 60f); } for (int a = 0; a < W; a++) p[a] = C(Wit(a)); Geurigi(); }
    void Hae(float h)
    {
        float t = Time.time; var g = new Vector3(Mathf.Sin(t * 1.3f) * .5f, -7.5f, Mathf.Cos(t * .9f) * .5f) * (h * h); var wi = (chest.position - (hips ? hips.position : me.position)).normalized; float gu = Vector3.Dot(g, wi) / (h * h); if (gu > -4.5f) g += wi * ((-4.5f - gu) * h * h); /* 허리를 숙여도 머리 쪽으로 안 쏟아지고 등에 붙어 있음 */ for (int i = W; i < p.Length; i++) { var d = (p[i] - was[i]) * .955f; if (d.sqrMagnitude > .01f) d = d.normalized * .1f; was[i] = p[i]; p[i] += d + g; } for (int a = 0; a < W; a++) was[a] = p[a] = C(Wit(a));
        float y0 = this.k * Gil / (H - 1); for (int k = 0; k < 7; k++)
        {
            for (int j = 0; j < H; j++) for (int a = 0; a < W; a++) { int i = j * W + a; if (j > 0) Mae(i - W, i, y0, j == 1); if (a > 0 && j > 0) Mae(i - 1, i, this.k * ga[j] / (W - 1), false); if (a > 1 && j > 0) Mae(i - 2, i, this.k * ga[j] * 1.9f / (W - 1), false, .35f); if (j > 1) Mae(i - W - W, i, y0 * 1.9f, j == 2, .25f); }
            if (k % 2 == 0) Makgi();
        }
    }
    void Mae(int a, int b, float l, bool got, float k = 1) { var d = p[b] - p[a]; float x = d.magnitude; if (x < 1e-5f || k < 1 && x > l) return; d *= (x - l) / x * k; if (got) p[b] -= d; else { p[a] += d * .5f; p[b] -= d * .5f; } }
    void Makgi()
    {
        Deungjjok(); var c = chest.position + chest.rotation * q * new Vector3(0, .07f, .116f - dwi - .018f) * k; var hp = (hips ? hips.position : c + Vector3.down * .2f) + chest.rotation * q * new Vector3(0, 0, .116f - dwi - .018f) * k; var x = chest.rotation * q * new Vector3(.048f * k, 0, 0); float rm = .116f * k; float ba = me.position.y + .012f; for (int i = W; i < p.Length; i++) { Mil(ref p[i], c + x, hp + x, rm); Mil(ref p[i], c - x, hp - x, rm); Mil(ref p[i], c, hp, rm); for (int l = 0; l < 6; l += 3) if (leg[l] && leg[l + 2]) { Mil(ref p[i], leg[l].position, leg[l + 1].position, .092f * k); Mil(ref p[i], leg[l + 1].position, leg[l + 2].position, .058f * k); } if (p[i].y < ba) p[i].y = ba; }
    }
    // 몸 가운데보다 앞으로는 못 넘어옴. 숙였다 펴거나 홱 돌 때 몸을 지나 가슴 앞에 걸리던 것
    void Deungjjok()
    {
        var c = chest.position + chest.rotation * q * new Vector3(0, .158f, 0) * k; var hp = hips ? hips.position : c + Vector3.down * .3f; Vector3 bc = chest.rotation * q * Vector3.back, bh = hips ? hips.rotation * qh * Vector3.back : bc, d = hp - c, wi = -d.normalized; float dd = Mathf.Max(1e-5f, d.sqrMagnitude);
        for (int i = W; i < p.Length; i++) { float t = Mathf.Clamp01(Vector3.Dot(p[i] - c, d) / dd); var n = Vector3.Lerp(bc, bh, t).normalized; float s = .022f * k - Vector3.Dot(p[i] - c - d * t, n); if (s > 0) { p[i] += n * s; was[i] += n * s; } float o = Vector3.Dot(p[i] - c, wi) - (.012f - .012f * (i / W)) * k; if (o > 0) { p[i] -= wi * o; was[i] -= wi * o; } /* 내려치며 숙일 때 머리 위로 뒤집히지 않게 */ }
    }
    static void Mil(ref Vector3 v, Vector3 a, Vector3 b, float r) { var d = b - a; float t = Mathf.Clamp01(Vector3.Dot(v - a, d) / Mathf.Max(1e-5f, d.sqrMagnitude)); var e = v - a - d * t; float l = e.sqrMagnitude; if (l < r * r && l > 1e-8f) v = a + d * t + e * (r / Mathf.Sqrt(l)); }
    void Geurigi()
    {
        var w = me.worldToLocalMatrix; for (int j = 0; j < H; j++) for (int a = 0; a < W; a++) { int i = j * W + a; var d = Vector3.Cross(p[j * W + Mathf.Min(W - 1, a + 1)] - p[j * W + Mathf.Max(0, a - 1)], p[Mathf.Min(H - 1, j + 1) * W + a] - p[Mathf.Max(0, j - 1) * W + a]).normalized; v[i] = w.MultiplyPoint3x4(p[i] + d * .0022f); v[i + W * H] = w.MultiplyPoint3x4(p[i] - d * .0022f); d = w.MultiplyVector(d).normalized; n[i] = d; n[i + W * H] = -d; }
        m.vertices = v; m.normals = n; m.RecalculateBounds();
    }
}
