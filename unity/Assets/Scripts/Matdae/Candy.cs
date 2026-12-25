using System.Collections.Generic;
using UnityEngine;

// 달고나 한 판. 찍힌 금을 바늘로 콕콕 파서 바깥을 떼어 냄. 오래 누르거나 빨리 긋거나 금에서 벗어나면 금이 가다가 쪼개짐
// 모양은 가운데서 바깥이 한 번에 보이는 것만. 파인 깊이랑 버티는 힘은 화면이랑 상관없이 셈
public class Candy
{
    public static readonly string[] Names = { "세모", "하트", "별", "우산" }; public const int N = 168, Cuts = 8; public const float R = .044f, Thick = .0042f;
    public readonly int shape; public readonly Vector2[] line = new Vector2[N]; readonly float[] weak = new float[N]; public readonly float[] deep = new float[N]; public float hurt, wet; public bool broke; public Vector2 where; public readonly bool[] off = new bool[Cuts]; public float Done { get { float s = 0; foreach (var d in deep) s += d; return s / N; } } public bool Clean { get { foreach (var o in off) if (!o) return false; return true; } }
    float Hard => shape switch { 0 => .82f, 1 => .90f, 2 => 1.12f, _ => 1.22f };
    readonly Transform root; readonly Transform[] waste = new Transform[Cuts]; Transform body, body2; readonly Mesh groove, crack; readonly Material mat, ink; readonly System.Random rnd; readonly List<List<Vector2>> cracks = new List<List<Vector2>>();

    static List<Vector2> Outline(int k)
    {
        var p = new List<Vector2>(); void Arc(Vector2 c, float r, float a, float b, int n) { for (int i = 0; i <= n; i++) { float t = Mathf.Lerp(a, b, i / (float)n) * Mathf.Deg2Rad; p.Add(c + new Vector2(Mathf.Cos(t), Mathf.Sin(t)) * r); } }
        if (k == 0) for (int i = 0; i < 3; i++) Arc(new Vector2(Mathf.Cos((90 + i * 120) * Mathf.Deg2Rad), Mathf.Sin((90 + i * 120) * Mathf.Deg2Rad)) * .0265f, .0020f, 30 + i * 120, 150 + i * 120, 5);
        else if (k == 1) for (int i = 0; i < 60; i++) { float a = i * Mathf.PI / 30; p.Add(new Vector2(16 * Mathf.Pow(Mathf.Sin(a), 3), 13 * Mathf.Cos(a) - 5 * Mathf.Cos(2 * a) - 2 * Mathf.Cos(3 * a) - Mathf.Cos(4 * a) + 2) * .00152f); }
        else if (k == 2) for (int i = 0; i < 10; i++) { float a = (90 + i * 36) * Mathf.Deg2Rad; p.Add(new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (i % 2 == 0 ? .0290f : .0132f)); }
        else { Arc(new Vector2(0, .0010f), .0255f, 0, 180, 26); Arc(new Vector2(-.0170f, .0010f), .0085f, 180, 60, 5); p.Add(new Vector2(-.0026f, .0025f)); p.Add(new Vector2(-.0026f, -.0240f)); Arc(new Vector2(0, -.0240f), .0026f, 180, 360, 5); p.Add(new Vector2(.0026f, .0025f)); Arc(new Vector2(.0170f, .0010f), .0085f, 120, 0, 5); }
        for (int i = 0; i < p.Count; i++) p[i] = new Vector2(p[i].y, -p[i].x); return p;      // 위쪽이 화면 위(+x)로 가게
    }

    // 모양틀. 얇은 쇠 띠를 모양대로 구부린 것
    public static Mesh Cutter(int k)
    {
        var o = Outline(k); if (Area(o) < 0) o.Reverse(); int n = o.Count; var v = new List<Vector3>(); var f = new List<int>(); const float H = .015f, W = .0007f; Vector2 Out(int i) { var a = (o[(i + 1) % n] - o[(i + n - 1) % n]).normalized; return new Vector2(a.y, -a.x) * W; }
        for (int i = 0; i < n; i++) { int j = (i + 1) % n; Vector2 a = o[i], b = o[j], x = Out(i), y = Out(j); Vector3 V(Vector2 p, float h) => new Vector3(p.x, h, p.y); void Q(Vector3 p, Vector3 q, Vector3 s, Vector3 u) { int c = v.Count; v.AddRange(new[] { p, q, s, u }); f.AddRange(new[] { c, c + 1, c + 2, c, c + 2, c + 3 }); } Q(V(a + x, 0), V(a + x, H), V(b + y, H), V(b + y, 0)); Q(V(b - y, 0), V(b - y, H), V(a - x, H), V(a - x, 0)); Q(V(a - x, H), V(b - y, H), V(b + y, H), V(a + x, H)); }
        var m = new Mesh(); m.SetVertices(v); m.SetTriangles(f, 0); m.uv = new Vector2[v.Count]; m.RecalculateNormals(); m.RecalculateBounds(); return m;
    }
    // 틀로 찍기 전에는 금이 안 보임
    bool marked = true; public void Mark(bool on) { marked = on; Draw(); if (!on) { groove.Clear(); crack.Clear(); } }
    // 엄지로 눌러도 되는 자리. 그쪽 바깥이 떨어졌으면 안쪽 모양 위로 옮김
    Vector2 safe; public Vector2 Safe(Vector2 p) { int near = 0; float best = 9; for (int i = 0; i < N; i++) { float d = Vector2.Angle(line[i], p); if (d < best || best == 9) { best = d; near = i; } } var to = off[Sector(near)] || broke ? line[near] * .62f : p; safe = safe == default ? to : Vector2.Lerp(safe, to, .12f); return safe; }
    // 콕 찍을 때 튀는 부스러기
    readonly List<(Transform t, Vector3 v)> dust = new List<(Transform, Vector3)>(); static Mesh cube; public void Crumb(Vector2 p) { if (dust.Count > 26) return; if (!cube) { var q = GameObject.CreatePrimitive(PrimitiveType.Cube); cube = q.GetComponent<MeshFilter>().sharedMesh; Object.Destroy(q); } for (int i = 0; i < 2; i++) { var g = new GameObject("부스러기"); g.transform.SetParent(root, false); g.transform.localPosition = new Vector3(p.x, Thick, p.y); g.transform.localRotation = Random.rotationUniform; g.transform.localScale = Vector3.one * Random.Range(.0005f, .0013f); g.AddComponent<MeshFilter>().sharedMesh = cube; g.AddComponent<MeshRenderer>().sharedMaterial = mat; dust.Add((g.transform, new Vector3(Random.Range(-.08f, .08f), Random.Range(.10f, .28f), Random.Range(-.08f, .08f)))); } }

    public Candy(Transform at, int shape, Material mat, Material ink, int seed)
    {
        this.shape = shape; this.mat = mat; this.ink = ink; rnd = new System.Random(seed); root = new GameObject("달고나").transform; root.SetParent(at, false); var o = Outline(shape); if (Area(o) < 0) o.Reverse(); float all = 0; for (int i = 0; i < o.Count; i++) all += (o[(i + 1) % o.Count] - o[i]).magnitude; int j = 0; float acc = 0, seg = (o[1] - o[0]).magnitude; for (int i = 0; i < N; i++) { float s = all * i / N; while (acc + seg < s) { acc += seg; j++; seg = (o[(j + 1) % o.Count] - o[j % o.Count]).magnitude; } line[i] = Vector2.Lerp(o[j % o.Count], o[(j + 1) % o.Count], (s - acc) / seg); }
        for (int i = 0; i < N; i++) { var a = (line[(i + N - 4) % N] - line[i]).normalized; var b = (line[(i + 4) % N] - line[i]).normalized; float bend = 1 + Vector2.Dot(a, b); weak[i] = 1 + bend * .9f; if (shape == 3 && Mathf.Abs(line[i].y) < .004f && line[i].x < 0) weak[i] += .55f; }
        body = Slab("속", Tris(-1)); for (int c = 0; c < Cuts; c++) waste[c] = Slab("겉" + c, Tris(c)); groove = Line("금"); crack = Line("실금"); Draw();
    }
    static float Area(List<Vector2> p) { float s = 0; for (int i = 0; i < p.Count; i++) { var a = p[i]; var b = p[(i + 1) % p.Count]; s += a.x * b.y - a.y * b.x; } return s; }
    static Vector2 Rim(Vector2 v, int i) { float a = Mathf.Atan2(v.y, v.x); return new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * R * (1 + .012f * Mathf.Sin(3 * a + 1) + .008f * Mathf.Sin(7 * a)); }
    int Sector(int i) => i * Cuts / N;

    // 안쪽은 -1, 바깥은 조각 번호. 세모들을 겹으로 쌓음
    List<Vector2[]> Tris(int c)
    {
        var t = new List<Vector2[]>(); void Quad(Vector2 a, Vector2 b, Vector2 p, Vector2 q) { t.Add(new[] { a, b, q }); t.Add(new[] { a, q, p }); }
        for (int i = 0; i < N; i++) { if (c >= 0 && Sector(i) != c) continue; var a = line[i]; var b = line[(i + 1) % N]; if (c < 0) { const int K = 5; for (int k = 0; k < K; k++) { float u = k / (float)K, w = (k + 1f) / K; if (k == 0) t.Add(new[] { Vector2.zero, a * w, b * w }); else Quad(a * u, b * u, a * w, b * w); } } else { Vector2 ra = Rim(a, i), rb = Rim(b, i + 1); const int K = 3; for (int k = 0; k < K; k++) Quad(Vector2.Lerp(a, ra, k / (float)K), Vector2.Lerp(b, rb, k / (float)K), Vector2.Lerp(a, ra, (k + 1f) / K), Vector2.Lerp(b, rb, (k + 1f) / K)); } }
        return t;
    }
    // 납작한 조각. 둘레 벽은 한 번만 나오는 모서리에 세움
    Transform Slab(string n, List<Vector2[]> tris)
    {
        var v = new List<Vector3>(); var uv = new List<Vector2>(); var nn = new List<Vector3>(); var f = new List<int>(); var edge = new Dictionary<(long, long), (Vector2 a, Vector2 b)>(); long K(Vector2 p) => (long)Mathf.Round((p.x + 1) * 2e6f) * 10000000L + (long)Mathf.Round((p.y + 1) * 2e6f); void V(Vector2 p, float y, Vector3 q) { v.Add(new Vector3(p.x, y, p.y)); uv.Add(p / (R * 2.06f) + Vector2.one * .5f); nn.Add(q); f.Add(f.Count); } float Top(Vector2 p) => Thick - Mathf.Max(0, p.magnitude - R * .90f) * .26f;
        foreach (var t in tris) { var a = t[0]; var b = t[1]; var c = t[2]; if ((b.x - a.x) * (c.y - a.y) - (b.y - a.y) * (c.x - a.x) < 0) (b, c) = (c, b); foreach (var p in new[] { a, c, b }) V(p, Top(p), Vector3.up); foreach (var (p, q) in new[] { (a, b), (b, c), (c, a) }) { if (!edge.Remove((K(q), K(p)))) edge[(K(p), K(q))] = (p, q); } }
        foreach (var e in edge.Values) { var d = e.b - e.a; if (d.sqrMagnitude < 1e-12f) continue; var o = new Vector3(d.y, 0, -d.x).normalized; V(e.a, 0, o); V(e.a, Top(e.a), o); V(e.b, Top(e.b), o); V(e.a, 0, o); V(e.b, Top(e.b), o); V(e.b, 0, o); }
        var m = new Mesh(); m.SetVertices(v); m.SetNormals(nn); m.SetUVs(0, uv); m.SetTriangles(f, 0); m.RecalculateTangents(); var g = new GameObject(n); g.transform.SetParent(root, false); g.AddComponent<MeshFilter>().sharedMesh = m; g.AddComponent<MeshRenderer>().sharedMaterial = mat; return g.transform;
    }
    Mesh Line(string n) { var m = new Mesh(); m.MarkDynamic(); var g = new GameObject(n); g.transform.SetParent(root, false); g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = ink; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; return m; }

    public void Draw()
    {
        if (!marked) return;
        var v = new List<Vector3>(); var c = new List<Color>(); var f = new List<int>(); void Seg(Vector2 a, Vector2 b, float w0, float w1, Color p, Color q, float y) { var d = (b - a).normalized; var s = new Vector2(-d.y, d.x); int k = v.Count; foreach (var (o, w, z) in new[] { (a, w0, p), (b, w1, q) }) for (int i = -1; i <= 1; i++) { v.Add(new Vector3(o.x + s.x * w * i, y, o.y + s.y * w * i)); var e = z; if (i != 0) e.a = 0; c.Add(e); } for (int i = 0; i < 2; i++) f.AddRange(new[] { k + i, k + i + 1, k + i + 3, k + i + 1, k + i + 4, k + i + 3 }); }
        for (int i = 0; i < N; i++) { int j = (i + 1) % N; float a = deep[i], b = deep[j]; Color C(float d) => Color.Lerp(new Color(.30f, .12f, .02f, .85f), new Color(.10f, .035f, .005f, 1), d); Seg(line[i], line[j], .00085f + .00055f * a, .00085f + .00055f * b, C(a), C(b), Thick + .00012f); var o = new Vector2(line[j].y - line[i].y, line[i].x - line[j].x).normalized * .00105f; var hi = new Color(1, .90f, .62f, .55f); Seg(line[i] + o, line[j] + o, .00045f, .00045f, hi, hi, Thick + .00010f); }
        groove.Clear(); groove.SetVertices(v); groove.SetColors(c); groove.uv = new Vector2[v.Count]; groove.SetTriangles(f, 0); groove.RecalculateBounds(); v.Clear(); c.Clear(); f.Clear();
        for (int k = 0; k < cracks.Count; k++) { float on = Mathf.Clamp01(hurt * 1.6f - .35f - k * .16f); var q = cracks[k]; for (int i = 0; i + 1 < q.Count; i++) { float u = i / (float)q.Count; if (u > on) break; Seg(q[i], q[i + 1], .00042f * (1 - u), .00042f * (1 - u - 1f / q.Count), new Color(1, .93f, .74f, on), new Color(1, .93f, .74f, on), Thick + .00016f); } }
        crack.Clear(); if (v.Count > 0) { crack.SetVertices(v); crack.SetColors(c); crack.uv = new Vector2[v.Count]; crack.SetTriangles(f, 0); crack.RecalculateBounds(); }
    }

    // 바늘 끝 p에서 dt만큼. 소리 낼 일이 있으면 돌려줌: 0 없음, 1 콕, 2 바깥 조각이 떨어짐, 3 쪼개짐
    public int Poke(Vector2 p, bool push, float speed, float dt)
    {
        if (broke || Clean) return 0; wet = Mathf.Max(0, wet - dt); if (!push) { hurt = Mathf.Max(0, hurt - dt * .62f); return 0; } int near = 0; float best = 9; for (int i = 0; i < N; i++) { float d = (line[i] - p).sqrMagnitude; if (d < best) { best = d; near = i; } } best = Mathf.Sqrt(best); float soft = wet > 0 ? .45f : 1, dig = wet > 0 ? 1.5f : 1; bool got = false; if (hurt < .05f) { cracks.Clear(); where = p; }
        for (int k = -3; k <= 3; k++) { int i = (near + k + N) % N; float d = (line[i] - p).magnitude; if (d < .0021f && deep[i] < 1) { deep[i] = Mathf.Min(1, deep[i] + dt * dig * 4.6f * (1 - d / .0026f)); got = true; } }
        bool inside = p.magnitude < line[near].magnitude; float off_ = Mathf.Clamp01((best - .0015f) / .0022f); hurt += dt * Hard * soft * ((.17f + Mathf.Clamp01((speed - .011f) / .02f) * 1.0f) * weak[near] + off_ * (inside ? 1.7f : .55f) + (got ? 0 : .16f)); where = Vector2.Lerp(where, p, dt * 4);
        while (cracks.Count < Mathf.CeilToInt((hurt - .2f) * 5)) { float a = (float)rnd.NextDouble() * 6.28f; var q = new List<Vector2> { p }; for (int i = 0; i < 9; i++) { a += ((float)rnd.NextDouble() - .5f) * 1.1f; q.Add(q[q.Count - 1] + new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * .0017f); } cracks.Add(q); }
        if (hurt >= 1) { Snap(p); return 3; } for (int c = 0; c < Cuts; c++) if (!off[c]) { bool all = true; for (int i = c * N / Cuts; i < (c + 1) * N / Cuts && all; i++) all = deep[i] > .97f; if (all) { off[c] = true; hurt *= .4f; drop.Add((waste[c], Vector2.zero, 0)); return 2; } }
        return got ? 1 : 0;
    }
    readonly List<(Transform t, Vector2 d, float x)> drop = new List<(Transform, Vector2, float)>();
    // 떨어진 조각 치우기, 쪼개진 두 쪽 벌리기
    public void Tick(float dt)
    {
        var g = root.InverseTransformDirection(Vector3.down); for (int i = drop.Count - 1; i >= 0; i--) { var (t, d, x) = drop[i]; if (x == 0) { var c = t.GetComponent<MeshFilter>().sharedMesh.bounds.center; d = new Vector2(c.x, c.z).normalized; } x += dt; t.localPosition = new Vector3(d.x, .6f, d.y) * (.09f * x) + g * (2.6f * x * x); t.localRotation = Quaternion.AngleAxis(260 * x, new Vector3(d.y, .3f, -d.x)); drop[i] = (t, d, x); if (x > .6f) { t.gameObject.SetActive(false); drop.RemoveAt(i); } }
        for (int i = dust.Count - 1; i >= 0; i--) { var (t, v) = dust[i]; v += g * (3.2f * dt); t.localPosition += v * dt; dust[i] = (t, v); if (t.localPosition.sqrMagnitude > .012f) { Object.Destroy(t.gameObject); dust.RemoveAt(i); } }
        if (broke && body2) { fall += dt; if (fall > .16f) { float x = fall - .16f; body2.localPosition = -new Vector3(gap.x, 0, gap.y) * (.0055f + .05f * x) + g * (2.6f * x * x); body2.localRotation = Quaternion.AngleAxis(200 * x, new Vector3(gap.y, .2f, -gap.x)); if (x > .7f) body2.gameObject.SetActive(false); } }
        if (broke && split < 1) { split = Mathf.Min(1, split + dt * 5); var s = new Vector3(gap.x, 0, gap.y) * .0035f * split; body.localPosition = s; if (fall < .16f) body2.localPosition = -s; body.localRotation = Quaternion.Euler(0, 4 * split, 0); }
    }
    float split, fall; Vector2 gap;
    void Snap(Vector2 p)
    {
        broke = true; hurt = 1; float a = (float)rnd.NextDouble() * 3.14f; if (p.magnitude > .012f) a = Mathf.Atan2(p.y, p.x) + 1.57f; gap = new Vector2(Mathf.Cos(a), Mathf.Sin(a)); var mid = p * .55f; var A = new List<Vector2[]>(); var B = new List<Vector2[]>(); foreach (var t in Tris(-1)) { var c = (t[0] + t[1] + t[2]) / 3 - mid; float s = Vector2.Dot(c, gap) + Mathf.Sin(Vector2.Dot(c, new Vector2(-gap.y, gap.x)) * 520) * .0016f; (s > 0 ? A : B).Add(t); } if (A.Count < B.Count) { (A, B) = (B, A); gap = -gap; }
        Object.Destroy(body.gameObject); body = Slab("쪽1", A); body2 = Slab("쪽2", B); groove.Clear(); crack.Clear();
    }
    public void Gone() { if (root) Object.Destroy(root.gameObject); }
}
