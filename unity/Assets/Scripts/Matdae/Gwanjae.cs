#if MAKCHA_TEST || DEVELOPMENT_BUILD
using System.Collections.Generic;
using System.IO;
using UnityEngine;

// 시험용. 온몸 관절이 사람 몸으로 안 되게 꺾인 데랑 한 장 사이에 툭 튄 데를 잼. -gwanjae 폴더 : gwan.txt랑 제일 심한 순간 사진. -momgwan 0|1로 고치는 층 끄고 켬
[DefaultExecutionOrder(155)]
public partial class Gwanjae : MonoBehaviour
{
    static bool han; public static void Cheot() { if (han) return; han = true; var ar = System.Environment.GetCommandLineArgs(); int j = System.Array.IndexOf(ar, "-momgwan"); if (j > 0) Momgwan.kkeo = ar[j + 1] == "0"; int pp = System.Array.IndexOf(ar, "-ppalli"); if (pp > 0 && pp + 1 < ar.Length && int.TryParse(ar[pp + 1], out int pv)) Real.Cap(1f / pv); int i = System.Array.IndexOf(ar, "-gwanjae"); if (i < 0) return; var o = new GameObject("관절재기").AddComponent<Gwanjae>(); DontDestroyOnLoad(o.gameObject); o.dir = ar[i + 1]; Directory.CreateDirectory(o.dir); }
    class Gi { public float cho, mx; public int n; public string pic = ""; public Vector3 g; }
    // ── 몸만 돌고 팔은 그대로 ── .4초 사이를 봄. 손 남음: 가슴이 돌았는데 손은 세상 그 자리. 팔 굳음: 온몸이 돌았는데 팔이 몸에 붙은 채 하나도 안 움직임. 허리만: 가슴만 비틀리고 손은 그대로
    class Dol { public readonly List<(float t, float c, float r, Vector3 a, Vector3 b, Vector3 wa, Vector3 wb)> l = new List<(float, float, float, Vector3, Vector3, Vector3, Vector3)>(); public Acting act; public Momjit mj; }
    readonly Dictionary<Momgwan, Dol> dol = new Dictionary<Momgwan, Dol>(); float dolCho;
    static float Yo(Quaternion q) { var f = q * Vector3.forward; f.y = 0; return f.sqrMagnitude < .05f ? float.NaN : Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg; }
    void Dolda(Momgwan m, float dt)
    {
        if (!dol.TryGetValue(m, out var o)) dol[m] = o = new Dol { act = m.GetComponent<Acting>(), mj = m.GetComponent<Momjit>() }; var R = m.transform; float c = Yo(m.b[2].rotation * Quaternion.Inverse(m.r[2])), r = Yo(R.rotation); if (float.IsNaN(c) || float.IsNaN(r) || R.up.y < .8f) { o.l.Clear(); return; } if (o.l.Count > 0) { var z = o.l[o.l.Count - 1]; c = z.c + Mathf.DeltaAngle(z.c, c); r = z.r + Mathf.DeltaAngle(z.r, r); if (Mathf.Abs(r - z.r) > 50 || (m.H[0].position - z.wa).magnitude > .5f) o.l.Clear(); }
        o.l.Add((Time.time, c, r, R.InverseTransformPoint(m.H[0].position), R.InverseTransformPoint(m.H[1].position), m.H[0].position, m.H[1].position)); while (o.l.Count > 2 && Time.time - o.l[1].t > .4f) o.l.RemoveAt(0); var A = o.l[0]; var B = o.l[o.l.Count - 1]; if (B.t - A.t < .3f) return; float dc = B.c - A.c, dr = B.r - A.r; if (Mathf.Abs(dc) > 25) dolCho += dt; string how = o.act && Mathf.Max(o.act.reachW, o.act.reachW2) > .4f ? "뻗음" : m.folk.grip[0].w > .4f || m.folk.grip[1].w > .4f ? "잡음" : o.act && o.act.w > .4f ? "자세" : "맨몸";
        var axis = m.b[2].position; for (int i = 0; i < 2; i++)
        {
            Vector3 p = i == 0 ? A.wa : A.wb, q = i == 0 ? B.wa : B.wb; float Az(Vector3 v) { v -= axis; return Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; } float ra = new Vector2(p.x - axis.x, p.z - axis.z).magnitude, rb = new Vector2(q.x - axis.x, q.z - axis.z).magnitude, dh = Mathf.DeltaAngle(Az(p), Az(q)); if (Mathf.Abs(dc) > 25 && ra > .13f && rb > .13f && dh / dc < .35f && (q - p).magnitude < .10f) Neo(m, $"손 남음 {how} {(i == 0 ? "오른" : "왼")}", Mathf.Abs(dc - dh), m.H[i], default, dt);
            float path = 0; for (int k = 1; k < o.l.Count; k++) path += ((i == 0 ? o.l[k].a : o.l[k].b) - (i == 0 ? o.l[k - 1].a : o.l[k - 1].b)).magnitude; if (Mathf.Abs(dr) > 25 && path < .025f) Neo(m, $"팔 굳음 {how}", Mathf.Abs(dr), m.H[i], default, dt / 2); if (Mathf.Abs(dc - dr) > 14 && ((i == 0 ? B.a - A.a : B.b - A.b).magnitude < .03f)) Neo(m, $"허리만 {how} {(i == 0 ? "오른" : "왼")}", Mathf.Abs(dc - dr), m.H[i], default, dt);
        }
    }
    class Jeon { public Quaternion[] q; public float[] v; public int f; public Vector3 at; }
    string dir; float saveT, cho; int pics, jang; readonly Dictionary<string, Gi> log = new Dictionary<string, Gi>(); readonly Dictionary<Momgwan, Jeon> was = new Dictionary<Momgwan, Jeon>(); readonly List<(Gi g, Momgwan m, Transform at)> jjik = new List<(Gi, Momgwan, Transform)>(); Camera cam; RenderTexture rt; readonly List<Momgwan> all = new List<Momgwan>(); float mo;
    void LateUpdate()
    {
        mo -= Real.Dt; if (mo <= 0) { mo = .5f; all.Clear(); all.AddRange(FindObjectsByType<Momgwan>(FindObjectsSortMode.None)); } saveT += Real.Dt; if (saveT > 3) { saveT = 0; Jeok(); } var mc = Camera.main; float dt = Time.deltaTime; if (!mc || dt <= 0) return; jang++; Jarida(mc);
        foreach (var m in all)
        {
            if (!m || !m.isActiveAndEnabled || (m.transform.position - mc.transform.position).sqrMagnitude > 80) continue; cho += dt; Dolda(m, dt); void Na(string n, float over, Transform at, Vector3 g) { if (over > 6) Neo(m, n, over, at, g, dt); }
            for (int i = 0; i < 9; i++) { var g = m.Gak(i); Na(Momgwan.Ireum[i], i is 3 or 4 ? m.Eongdeong(i - 3) : Momgwan.Neom(i, g), m.b[i + 1], g); } for (int i = 0; i < 2; i++) { m.Pal(i, out float a, out float b, out float c, out float d, out float e); Na("어깨 뒤로", a, m.U[i], default); Na("팔꿈치 너무 접힘", b, m.L[i], default); Na("팔꿈치 거꾸로", c, m.L[i], default); Na("손목 꺾임", d, m.H[i], default); Na("손목 비틀림", e, m.H[i], default); }
            // 튀기: 앞 장까지 얌전하다가 한 장에 확 돌아간 관절
            var T = new[] { m.b[0], m.b[1], m.b[2], m.b[3], m.b[4], m.b[5], m.b[6], m.b[7], m.b[8], m.b[9], m.U[0], m.U[1], m.L[0], m.L[1], m.H[0], m.H[1] }; if (!was.TryGetValue(m, out var o)) was[m] = o = new Jeon { q = new Quaternion[16], v = new float[16], f = -9 }; bool ok = o.f == Time.frameCount - 1 && (m.transform.position - o.at).magnitude < .5f; float d_ = Mathf.Max(dt, 1 / 60f); for (int i = 0; i < 16; i++) { var q = T[i].localRotation; float a = Quaternion.Angle(q, o.q[i]), v = a / d_; if (ok && a > 24 && v > 900 && o.v[i] < v * .35f) Neo(m, "튐 " + (i < 10 ? i == 0 ? "골반" : Momgwan.Ireum[i - 1] : i < 12 ? "어깨" : i < 14 ? "팔꿈치" : "손목"), a, T[i], default, 0); o.q[i] = q; o.v[i] = v; } o.f = Time.frameCount; o.at = m.transform.position;
        }
    }
    void Neo(Momgwan m, string n, float over, Transform at, Vector3 g, float dt) { string k = m.name + " " + n; if (!log.TryGetValue(k, out var q)) log[k] = q = new Gi(); q.cho += dt; q.n++; if (over > q.mx + 3) { q.mx = over; q.g = g; if (pics < 500) { if (q.pic == "") q.pic = $"{++pics:000}_{k.Replace(' ', '_')}.jpg"; jjik.RemoveAll(x => x.g == q); jjik.Add((q, m, at)); } } }
    System.Collections.IEnumerator Start() { var e = new WaitForEndOfFrame(); while (true) { yield return e; foreach (var q in jjik) if (q.m && q.at) Jjik(q.g, q.m, q.at); jjik.Clear(); } }
    void Jjik(Gi g, Momgwan m, Transform at)
    {
        var mc = Camera.main; if (!mc) return; if (!cam) { cam = new GameObject("관절 사진기").AddComponent<Camera>(); DontDestroyOnLoad(cam.gameObject); cam.enabled = false; rt = new RenderTexture(420, 420, 24); } cam.CopyFrom(mc); cam.targetTexture = rt; cam.fieldOfView = 34; cam.rect = new Rect(0, 0, 1, 1); var c = Vector3.Lerp(m.b[1].position, at.position, .35f); var d = (mc.transform.position - c).normalized; cam.transform.position = c + d * Mathf.Min(1.9f, (mc.transform.position - c).magnitude); cam.transform.LookAt(c); cam.nearClipPlane = Mathf.Max(.02f, (cam.transform.position - c).magnitude - .7f); cam.Render(); var was = RenderTexture.active; RenderTexture.active = rt; var x = new Texture2D(420, 420, TextureFormat.RGB24, false); x.ReadPixels(new Rect(0, 0, 420, 420), 0, 0);
        var p = cam.WorldToViewportPoint(at.position); int X = (int)(p.x * 420), Y = (int)(p.y * 420); for (int i = -16; i <= 16; i++) foreach (var (a, b) in new[] { (i, -16), (i, 16), (-16, i), (16, i) }) if (X + a >= 0 && X + a < 420 && Y + b >= 0 && Y + b < 420) x.SetPixel(X + a, Y + b, Color.red); RenderTexture.active = was; File.WriteAllBytes(Path.Combine(dir, g.pic), x.EncodeToJPG(88)); Destroy(x);
    }
    static bool Dol_(string k) => k.Contains("허공") || k.Contains("파묻힘") || k.Contains("물건 속") || k.Contains("손 남음") || k.Contains("팔 굳음") || k.Contains("허리만");
    void OnApplicationQuit() => Jeok(); void OnDestroy() => Jeok();
    void Jeok() { var l = new List<KeyValuePair<string, Gi>>(log); l.Sort((a, b) => (b.Value.mx * (b.Value.cho + .02f * b.Value.n)).CompareTo(a.Value.mx * (a.Value.cho + .02f * a.Value.n))); float s = 0; int t = 0; foreach (var q in l) if (q.Key.Contains("튐")) t += q.Value.n; else if (!Dol_(q.Key)) s += q.Value.cho; var w = new System.Text.StringBuilder(); w.Append($"사람마다 더한 {cho:0}초 가운데 꺾인 관절 {s:0.0}초, 튄 것 {t}번"); float dn = 0, dg = 0, dw = 0; foreach (var q in l) if (q.Key.Contains("손 남음")) dn += q.Value.cho; else if (q.Key.Contains("팔 굳음")) dg += q.Value.cho; else if (q.Key.Contains("허리만")) dw += q.Value.cho; w.AppendLine($" / 몸 돈 {dolCho:0.0}초: 손 남음 {dn:0.0} 팔 굳음 {dg:0.0} 허리만 {dw:0.0}"); foreach (var q in l) w.AppendLine($"{q.Key} | {(q.Value.cho > 0 ? $"{q.Value.cho:0.0}초" : $"{q.Value.n}번")} 제일 {q.Value.mx:0}도 {(q.Value.g == default ? "" : Dol_(q.Key) ? $"{q.Value.g.x:0.00} {q.Value.g.y:0.00} {q.Value.g.z:0.00}" : $"앞뒤 {q.Value.g.x:0} 비틈 {q.Value.g.y:0} 옆 {q.Value.g.z:0}")} | {q.Value.pic}"); File.WriteAllText(Path.Combine(dir, "gwan.txt"), w.ToString()); }
}
#endif
