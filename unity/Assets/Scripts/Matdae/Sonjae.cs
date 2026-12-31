#if MAKCHA_TEST || DEVELOPMENT_BUILD
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 시험용. 손이 물건에 얼마나 박혔고 얼마나 떠 있나를 진짜 살갗 점이랑 진짜 모양으로 잼(밀리미터). 고치는 쪽(Sonmat)이 쓰는 통은 안 씀
// -sonjae 폴더 : 끝나면 폴더에 son.txt랑, 물건마다 제일 심한 순간을 코앞에서 찍은 사진. -sonmat 0이면 고치는 걸 끄고 잼(전후 비교)
[DefaultExecutionOrder(160)]
public class Sonjae : MonoBehaviour
{
    static bool han; public static void Cheot() { if (han) return; han = true; var ar = System.Environment.GetCommandLineArgs(); int j = System.Array.IndexOf(ar, "-sonmat"); if (j > 0) Sonmat.kkeo = ar[j + 1] == "0"; int i = System.Array.IndexOf(ar, "-sonjae"); if (i < 0) return; var o = new GameObject("손재기").AddComponent<Sonjae>(); DontDestroyOnLoad(o.gameObject); o.dir = ar[i + 1]; Directory.CreateDirectory(o.dir); int k = System.Array.IndexOf(ar, "-sonsec"); if (k > 0) o.gap = float.Parse(ar[k + 1], System.Globalization.CultureInfo.InvariantCulture); }
    class Sal { public SkinnedMeshRenderer s; public Transform[] b; public Matrix4x4[] bp; public Vector3[] v; public int[] side; public int[] seg; public Transform[] h = new Transform[2], l = new Transform[2]; public Vector3[] put; }      // seg는 그 점이 붙은 마디(뼈)
    class Gi { public int n, bak, tteum, jwi; public float mx, sum, tt; public string pic = "", who = ""; public readonly Dictionary<string, int> md = new Dictionary<string, int>(); }
    string dir; string kkeut = ""; float gap = .15f, t, saveT; readonly Dictionary<FolkAnim, Sal> sal = new Dictionary<FolkAnim, Sal>(); readonly Dictionary<string, Gi> log = new Dictionary<string, Gi>(); readonly Dictionary<Mesh, (Vector3[], int[])> mo = new Dictionary<Mesh, (Vector3[], int[])>(); readonly Dictionary<(int, int), (Vector3, Vector3, float)> ap = new Dictionary<(int, int), (Vector3, Vector3, float)>(); Camera cam; RenderTexture rt; int pics;

    // 살갗 점. 사람 모델은 게임 안에서 못 읽어서, 손을 만든 치수(blender/doll.py의 hand)대로 겉에 점을 찍음
    Sal Get(FolkAnim f)
    {
        if (sal.TryGetValue(f, out var q)) return q; SkinnedMeshRenderer s = null; foreach (var x in f.GetComponentsInChildren<SkinnedMeshRenderer>()) if (x.sharedMesh && System.Array.Exists(x.bones, b => b && b.name == "HandL")) s = x; if (!s) return sal[f] = null; q = new Sal { s = s, b = s.bones, bp = s.sharedMesh.bindposes }; var lv = new List<Vector3>(); var ls = new List<int>(); var lg = new List<int>();
        int I(string n) => System.Array.FindIndex(q.b, b => b && b.name == n); for (int h = 0; h < 2; h++)
        {
            var e = h == 0 ? "L" : "R"; Vector3 A(string n) => q.bp[I(n + e)].inverse.MultiplyPoint3x4(Vector3.zero); q.h[h] = q.b[I("Hand" + e)]; q.l[h] = q.b[I("ArmL" + e)]; Vector3 w = A("Hand"), ia = A("IdxA"), ib = A("IdxB"), fa = A("FinA"), fb = A("FinB"); var z = ((ia + fa * 3) / 4 - w).normalized; var sd = Vector3.ProjectOnPlane(ia - fa, z).normalized; var pa = Vector3.Cross(sd, z); if (Vector3.Dot(fb - fa, pa) < 0) pa = -pa; float k = (ia - ib).magnitude / .0187f;
            void Tong(string n, Vector3 a, Vector3 b, float r0, float r1) { int g = I(n + e); var d = (b - a).normalized; var u = Vector3.Cross(d, Mathf.Abs(Vector3.Dot(d, z)) > .9f ? pa : z).normalized; var v = Vector3.Cross(d, u); for (int m = 0; m <= 4; m++) for (int c = 0; c < 10; c++) { float t = c * .6283f + m * .3f, r = Mathf.Lerp(r0, r1, m / 4f); lv.Add(q.bp[g].MultiplyPoint3x4(Vector3.Lerp(a, b, m / 4f) + (u * Mathf.Cos(t) + v * Mathf.Sin(t)) * r)); ls.Add(h); lg.Add(g); } lv.Add(q.bp[g].MultiplyPoint3x4(b + d * r1)); ls.Add(h); lg.Add(g); }
            Tong("Hand", w - z * .010f * k, w + z * .040f * k, .0185f * k, .0205f * k); float An(Vector3 v) => Mathf.Atan2(Vector3.Dot(v, pa), Vector3.Dot(v, z)) * 1.7f / .7f; float ti = An(ib - ia), tf = An(fb - fa); if (h == 0) kkeut = $"검지 {ti * 57.3f:0}도 나머지 {tf * 57.3f:0}도 크기 {k:0.00}"; Vector3 D(float a) => z * Mathf.Cos(a) + pa * Mathf.Sin(a); Tong("IdxA", ia, ib, .0092f * k, .0087f * k); Tong("IdxB", ib, ib + D(ti) * .0187f * k, .0087f * k, .0078f * k); for (int m = -1; m < 2; m++) { var o = sd * (.013f * k * m); Tong("FinA", fa + o, fb + o, .0092f * k, .0087f * k); Tong("FinB", fb + o, fb + o + D(tf) * .0185f * k, .0087f * k, .0078f * k); } var th = A("Thumb"); var m1 = th + (sd * .75f + z * .65f + pa * .25f) * .022f * k; Tong("Thumb", th, m1, .0098f * k, .009f * k); Tong("Thumb", m1, m1 + (sd * .35f + z * .9f + pa * .35f) * .021f * k, .009f * k, .0076f * k);
        }
        q.v = lv.ToArray(); q.side = ls.ToArray(); q.seg = lg.ToArray(); q.put = new Vector3[q.v.Length]; return sal[f] = q;
    }
    void LateUpdate()
    {
        t -= Real.Dt; saveT += Real.Dt; if (saveT > 3) { saveT = 0; Jeok(); } if (t > 0) return; float dt = Mathf.Max(.001f, gap - t); t = gap; Sonmat.Chatgi(true); var mc = Camera.main; if (!mc) return;
        foreach (var f in FindObjectsByType<FolkAnim>(FindObjectsSortMode.None))
        {
            if ((f.transform.position - mc.transform.position).sqrMagnitude > 60) continue; var s = Get(f); if (s == null) continue; bool did = false; for (int h = 0; h < 2; h++)
            {
                var P = s.h[h].position; foreach (var q in Sonmat.All)
                {
                    if (!q.t || !q.r.enabled || !q.t.gameObject.activeInHierarchy || q.soft || (q.r.bounds.center - P).magnitude > q.rad + .13f) continue; var L = Quaternion.Inverse(s.h[h].rotation) * (q.t.position - P); var key = (q.t.GetHashCode(), s.h[h].GetHashCode()); bool jwi = q.ppyeo && q.t.IsChildOf(s.l[h]); if (ap.TryGetValue(key, out var o) && Time.time - o.Item3 < gap * 2.5f) { float vw = (q.t.position - o.Item1).magnitude, vl = (L - o.Item2).magnitude; jwi |= vw > .008f && vl < vw * .4f; } ap[key] = (q.t.position, L, Time.time);
                    if (!did) { Sal_(s); did = true; } Jae(s, h, q, out float bak, out float tt, out var at, out var md); if (bak <= 0 && tt > .06f) continue; string nm = f.name + (h == 0 ? " 오른손 " : " 왼손 ") + Ireum(q); if (!log.TryGetValue(nm, out var g)) log[nm] = g = new Gi(); g.n++; bak *= 1000; tt *= 1000; if (bak > 4) { g.bak++; g.sum += bak; } if (tt > 30) jwi = false; if (jwi) { g.jwi++; if (tt > 7) { g.tteum++; g.tt = Mathf.Max(g.tt, tt); } } bool more = bak > g.mx + 2 && bak > 6 || jwi && tt > 9 && g.mx < 6 && g.pic == ""; if (bak > g.mx) { g.mx = bak; g.who = md; } if (bak > 4) { g.md.TryGetValue(md, out int c_); g.md[md] = c_ + 1; } if (more && pics < 400) { if (g.pic == "") g.pic = $"{++pics:000}_{Mal(nm)}.jpg"; var hh = s.h[h]; var lo = hh.InverseTransformPoint(at == default ? P : at); jjik.RemoveAll(x => x.g == g); jjik.Add((g, hh, lo, mc)); }
                }
            }
        }
    }
    static string Ireum(Sonmat.Mulgeon q) { var r = q.root ? q.root.name : ""; return q.t.name == r || r == "" ? q.t.name + "(" + q.m.name + ")" : r + "/" + q.t.name; }
    void Sal_(Sal s) { for (int i = 0; i < s.v.Length; i++) s.put[i] = s.b[s.seg[i]].TransformPoint(s.v[i]); }
    // 살갗 점마다: 마디 속에서 점까지 그은 금이 물건 겉을 지나면 그만큼 박힌 것, 통째로 속에 든 점은 겉까지 거리. 안 박혔으면 제일 가까운 거리
    void Jae(Sal s, int h, Sonmat.Mulgeon q, out float bak, out float tt, out Vector3 at, out string md)
    {
        if (!mo.TryGetValue(q.m, out var g)) mo[q.m] = g = (q.m.vertices, q.m.triangles); var W = q.t.localToWorldMatrix; var v = new Vector3[g.Item1.Length]; for (int i = 0; i < v.Length; i++) v[i] = W.MultiplyPoint3x4(g.Item1[i]); var tr = g.Item2; var tri = new List<int>(); var c = s.h[h].position; for (int i = 0; i < tr.Length; i += 3) { var a = v[tr[i]]; float r = Mathf.Max((v[tr[i + 1]] - a).magnitude, (v[tr[i + 2]] - a).magnitude) + .13f; if ((a - c).sqrMagnitude < r * r) tri.Add(i); }
        bak = 0; tt = 9; at = default; md = ""; int step = Mathf.Max(1, s.v.Length / 260), al = tr.Length / 3; bool full = al <= 3000; for (int k = 0; k < s.v.Length; k += step)
        {
            if (s.side[k] != h) continue; var p = s.put[k]; var b = s.b[s.seg[k]]; var x = b.position; Vector3 dir = b.childCount > 0 && b.name.StartsWith("Hand") == false && b.GetChild(0).name.Length > 4 ? b.GetChild(0).position - x : default; var o = x; if (dir.sqrMagnitude > 1e-8f) o = x + dir * Mathf.Clamp01(Vector3.Dot(p - x, dir) / dir.sqrMagnitude); float near = 9, pd = 0, om = 0; var d = p - o; float dl = d.magnitude;
            foreach (int i in tri) { Vector3 A = v[tr[i]], B = v[tr[i + 1]], C = v[tr[i + 2]]; near = Mathf.Min(near, Vector3.Distance(p, Ga(p, A, B, C))); if (dl > 1e-4f && Jina(o, d, A, B, C, out float u)) pd = Mathf.Max(pd, (1 - u) * dl); }
            if (full && near < .06f) for (int i = 0; i < tr.Length; i += 3) om += Mo(v[tr[i]] - p, v[tr[i + 1]] - p, v[tr[i + 2]] - p); if (Mathf.Abs(om) > 8.8f) pd = Mathf.Max(pd, near); if (pd > bak) { bak = pd; at = p; md = b.name; } tt = Mathf.Min(tt, near);
        }
        if (bak > 0) tt = 0;
    }
    static float Mo(Vector3 a, Vector3 b, Vector3 c) { float x = a.magnitude, y = b.magnitude, z = c.magnitude; return 2 * Mathf.Atan2(Vector3.Dot(a, Vector3.Cross(b, c)), x * y * z + Vector3.Dot(a, b) * z + Vector3.Dot(b, c) * x + Vector3.Dot(c, a) * y); }
    static bool Jina(Vector3 o, Vector3 d, Vector3 a, Vector3 b, Vector3 c, out float u) { u = 0; Vector3 e1 = b - a, e2 = c - a, p = Vector3.Cross(d, e2); float k = Vector3.Dot(e1, p); if (Mathf.Abs(k) < 1e-12f) return false; float f = 1 / k; var s = o - a; float x = f * Vector3.Dot(s, p); if (x < 0 || x > 1) return false; var q = Vector3.Cross(s, e1); float y = f * Vector3.Dot(d, q); if (y < 0 || x + y > 1) return false; u = f * Vector3.Dot(e2, q); return u > 0 && u < 1; }
    static Vector3 Ga(Vector3 p, Vector3 a, Vector3 b, Vector3 c)
    {
        Vector3 ab = b - a, ac = c - a, x = p - a; float d1 = Vector3.Dot(ab, x), d2 = Vector3.Dot(ac, x); if (d1 <= 0 && d2 <= 0) return a; var y = p - b; float d3 = Vector3.Dot(ab, y), d4 = Vector3.Dot(ac, y); if (d3 >= 0 && d4 <= d3) return b; float vc = d1 * d4 - d3 * d2; if (vc <= 0 && d1 >= 0 && d3 <= 0) return a + ab * (d1 / (d1 - d3)); var z = p - c; float d5 = Vector3.Dot(ab, z), d6 = Vector3.Dot(ac, z); if (d6 >= 0 && d5 <= d6) return c; float vb = d5 * d2 - d1 * d6; if (vb <= 0 && d2 >= 0 && d6 <= 0) return a + ac * (d2 / (d2 - d6)); float va = d3 * d6 - d5 * d4; if (va <= 0 && d4 - d3 >= 0 && d5 - d6 >= 0) return b + (c - b) * ((d4 - d3) / (d4 - d3 + d5 - d6)); float n = 1 / (va + vb + vc); return a + ab * (vb * n) + ac * (vc * n);
    }
    // 손 코앞에서 찍음. 보던 쪽에서
    readonly List<(Gi g, Transform h, Vector3 at, Camera mc)> jjik = new List<(Gi, Transform, Vector3, Camera)>(); System.Collections.IEnumerator Start() { var e = new WaitForEndOfFrame(); while (true) { yield return e; foreach (var q in jjik) if (q.h && q.mc) Jjik(q.g, q.h.TransformPoint(q.at), q.h.position, q.mc); jjik.Clear(); } }
    void Jjik(Gi g, Vector3 at, Vector3 hand, Camera mc)
    {
        if (!cam) { cam = new GameObject("손 사진기").AddComponent<Camera>(); DontDestroyOnLoad(cam.gameObject); cam.enabled = false; rt = new RenderTexture(420, 420, 24); } cam.CopyFrom(mc); cam.targetTexture = rt; cam.fieldOfView = 30; cam.nearClipPlane = .02f; cam.rect = new Rect(0, 0, 1, 1); var m = Vector3.Lerp(at, hand, .5f); var d = (mc.transform.position - m).normalized; cam.transform.position = m + d * Mathf.Min(.50f, (mc.transform.position - m).magnitude); cam.transform.LookAt(m); cam.nearClipPlane = Mathf.Max(.02f, (cam.transform.position - m).magnitude - .14f); cam.Render(); var was = RenderTexture.active; RenderTexture.active = rt; var x = new Texture2D(420, 420, TextureFormat.RGB24, false); x.ReadPixels(new Rect(0, 0, 420, 420), 0, 0); RenderTexture.active = was; File.WriteAllBytes(Path.Combine(dir, g.pic), x.EncodeToJPG(88)); Destroy(x);
    }
    static string Mal(string s) { foreach (var c in Path.GetInvalidFileNameChars()) s = s.Replace(c, '_'); return s.Replace(' ', '_'); }
    void OnApplicationQuit() => Jeok(); void OnDestroy() => Jeok();
    void Jeok()
    {
        var l = new List<KeyValuePair<string, Gi>>(log); l.Sort((a, b) => (b.Value.mx * Mathf.Min(1, b.Value.bak * .2f)).CompareTo(a.Value.mx * Mathf.Min(1, a.Value.bak * .2f))); int n = 0, bk = 0, jw = 0, te = 0; foreach (var q in l) { n += q.Value.n; bk += q.Value.bak; jw += q.Value.jwi; te += q.Value.tteum; } var w = new System.Text.StringBuilder(); w.AppendLine($"{kkeut} 드는 시간 평균 {Sonmat.Ms / Mathf.Max(1, Sonmat.MsN):0.00}ms 제일 {Sonmat.MsMax:0.0}ms\n모두 {n}번 잼, 박힘(4mm 넘게) {100f * bk / Mathf.Max(1, n):0}%, 쥔 {jw}번 가운데 뜸(7mm 넘게) {100f * te / Mathf.Max(1, jw):0}%"); foreach (var q in l) { var g = q.Value; if (g.bak + g.tteum == 0) continue; w.AppendLine($"{q.Key} | 잼 {g.n} 박힘 {g.bak} 제일 {g.mx:0}mm 평균 {(g.bak > 0 ? g.sum / g.bak : 0):0}mm | 쥠 {g.jwi} 뜸 {g.tteum} 제일 {g.tt:0}mm | {string.Join(" ", System.Linq.Enumerable.Select(g.md, x => x.Key + x.Value))} | {g.pic}"); } if (Sonmat.motIk.Count > 0) w.AppendLine("모양을 못 읽음: " + string.Join(", ", Sonmat.motIk)); File.WriteAllText(Path.Combine(dir, "son.txt"), w.ToString());
    }
}
#endif
