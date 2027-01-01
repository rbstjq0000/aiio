using System.Collections.Generic;
using UnityEngine;

// 사람 하나를 가두는 얼음덩어리. Freeze로 밑에서부터 얼어 올라오고, Crack을 부르면 손 댄 자리부터 쩌적 금이 가다가 터져서 조각이 튐
public class Eoleum : MonoBehaviour
{
    public const float Hold = .19f;      // 금이 번지다 터질 때까지. 그동안은 아직 못 움직임
    static Shader sh; static readonly Mesh[] block = new Mesh[4], chip = new Mesh[6]; Material mat; MeshRenderer r; float grow = -1, crack = -1; Vector3 from; System.Action done; const float Tall = 1.5f;
    public bool Busy => crack >= 0;
    class Bit { public Transform t; public Vector3 v, spin; public float age, life, size; } static readonly List<Bit> bits = new List<Bit>(); static readonly Stack<Bit> spare = new Stack<Bit>(); static Material bitMat;

    public static Eoleum Make(Transform who)
    {
        if (!sh) sh = Resources.Load<Shader>("Eol/Ice"); if (!block[0]) { for (int i = 0; i < block.Length; i++) block[i] = Block(new System.Random(i * 7 + 3)); for (int i = 0; i < chip.Length; i++) chip[i] = Chip(new System.Random(i + 40)); } if (!bitMat) { bitMat = new Material(sh); bitMat.SetFloat("_Tall", 9); bitMat.SetFloat("_Fade", 1.9f); bits.Clear(); spare.Clear(); }
        var g = new GameObject("얼음덩어리"); g.AddComponent<MeshFilter>(); var e = g.AddComponent<Eoleum>(); e.r = g.AddComponent<MeshRenderer>(); e.r.sharedMaterial = e.mat = new Material(sh); e.mat.SetFloat("_Tall", Tall); e.r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; e.r.enabled = false; e.who = who; return e;
    }
    Transform who;

    public void Freeze() { GetComponent<MeshFilter>().sharedMesh = block[Random.Range(0, block.Length)]; transform.SetPositionAndRotation(who.position, Quaternion.Euler(0, Random.Range(0, 360f), 0)); grow = 0; crack = -1; done = null; mat.SetFloat("_Crack", 0); mat.SetFloat("_Grow", 0); r.enabled = true; }
    public void Crack(Vector3 hand, System.Action then) { from = hand; done = then; crack = 0; grow = 1; mat.SetFloat("_Grow", 1); mat.SetVector("_Hit", transform.InverseTransformPoint(hand)); }
    public void Strain(float k) { mat.SetFloat("_Crack", k * .5f); mat.SetVector("_Hit", new Vector4(0, .7f, .5f, 0)); if (k > 0) transform.localScale = new Vector3(1 + Mathf.Sin(Time.time * 60) * .012f * k, 1, 1); }      // 안에서 꼼지락거릴 때
    public void Clear() { r.enabled = false; grow = crack = -1; done = null; }

    void LateUpdate()
    {
        float dt = Time.deltaTime; if (!r.enabled) return; if (crack < 0) transform.position = who.position; if (Camera.main is { } cm) mat.SetFloat("_Fade", Mathf.Lerp(.16f, 1, Mathf.InverseLerp(.9f, 2.5f, (cm.transform.position - who.position - Vector3.up * .8f).magnitude)));      /* 카메라가 얼음 속에 들어가면 화면이 뿌예짐 */
        if (grow >= 0) { grow = Mathf.Min(1, grow + dt / .13f); mat.SetFloat("_Grow", grow); age = grow < 1 ? 0 : age + dt; float w = 1 + .07f * Mathf.Exp(-age * 16) * Mathf.Cos(age * 44); transform.localScale = new Vector3(w, 2 - w, w); }
        if (crack >= 0)
        {
            crack += dt; float u = crack / Hold; mat.SetFloat("_Crack", u < .25f ? .22f : u < .55f ? .50f : 1);      // 쩍, 쩌적. 세 번에 나눠서 번짐
            transform.position = who.position + new Vector3(Mathf.Sin(crack * 190), 0, Mathf.Cos(crack * 230)) * .012f * u; if (u >= 1) { Burst(); var d = done; Clear(); d?.Invoke(); }
        }
    }
    float age;

    void Burst()
    {
        for (int i = 0; i < 46; i++)
        {
            Bit b; if (spare.Count > 0) b = spare.Pop(); else { var g = new GameObject("얼음 조각"); g.AddComponent<MeshFilter>(); var q = g.AddComponent<MeshRenderer>(); q.sharedMaterial = bitMat; q.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; b = new Bit { t = g.transform }; }
            b.t.GetComponent<MeshFilter>().sharedMesh = chip[Random.Range(0, chip.Length)]; float a = Random.value * 6.2832f, h = Random.Range(.08f, Tall * .97f); var o = new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a)); b.t.SetPositionAndRotation(who.position + o * Random.Range(.30f, .52f) + Vector3.up * h, Random.rotation); var away = who.position - from; away.y = 0;
            b.size = i < 14 ? Random.Range(.30f, .48f) : Random.Range(.10f, .22f); b.v = o * Random.Range(1.2f, 3.4f) + away.normalized * 1.1f + Vector3.up * Random.Range(.4f, 3.4f); b.spin = Random.insideUnitSphere * 900; b.age = 0; b.life = Random.Range(.65f, 1.15f); b.t.localScale = Vector3.one * b.size; b.t.gameObject.SetActive(true); bits.Add(b);
        }
    }
    // 조각은 떨어져서 한 번 튀고 작아지며 녹음
    public static void Fly(float dt, System.Func<Vector2, float> floor = null)
    {
        for (int i = bits.Count - 1; i >= 0; i--)
        {
            var b = bits[i]; if (!b.t) { bits.RemoveAt(i); continue; } b.age += dt; b.v.y -= 13 * dt; var p = b.t.position + b.v * dt; float low = b.size * .3f; if (floor != null) { float f = floor(new Vector2(p.x, p.z)); if (b.t.position.y > f) low += f; } if (p.y < low) { p.y = low; b.v = new Vector3(b.v.x * .5f, -b.v.y * .32f, b.v.z * .5f); b.spin *= .4f; } b.t.position = p; b.t.Rotate(b.spin * dt, Space.World); float left = 1 - b.age / b.life; b.t.localScale = Vector3.one * b.size * Mathf.Clamp01(left * 3); if (left <= 0) { b.t.gameObject.SetActive(false); bits.RemoveAt(i); spare.Push(b); }
        }
    }

    // ── 모양. 면마다 따로 떼서 각이 지고, uv.x는 면 가운데 0, 모서리 1 ──
    class Sew { public readonly List<Vector3> v = new List<Vector3>(), n = new List<Vector3>(); public readonly List<Vector2> u = new List<Vector2>(); public readonly List<int> t = new List<int>(); }
    static void Face(Sew s, Vector3 heart, params Vector3[] p)
    {
        var c = Vector3.zero; foreach (var q in p) c += q / p.Length; var n = Vector3.zero; for (int i = 0; i < p.Length; i++) n += Vector3.Cross(p[i] - c, p[(i + 1) % p.Length] - c); if (Vector3.Dot(n, c - heart) < 0) { System.Array.Reverse(p); n = -n; } n.Normalize();
        int o = s.v.Count; s.v.Add(c); s.n.Add(n); s.u.Add(Vector2.zero); foreach (var q in p) { s.v.Add(q); s.n.Add(n); s.u.Add(Vector2.right); } for (int i = 0; i < p.Length; i++) { s.t.Add(o); s.t.Add(o + 1 + i); s.t.Add(o + 1 + (i + 1) % p.Length); }
    }
    static Mesh Done(Sew s, string n) { var m = new Mesh { name = n }; m.SetVertices(s.v); m.SetNormals(s.n); m.SetUVs(0, s.u); m.SetTriangles(s.t, 0); m.RecalculateBounds(); return m; }
    static Mesh Block(System.Random q)
    {
        float R(float a, float b) => a + (b - a) * (float)q.NextDouble(); const int N = 7; float[] h = { 0, .34f, 1.12f, 1.40f }, w = { .60f, .66f, .60f, .42f }; var p = new Vector3[4, N]; for (int k = 0; k < 4; k++) for (int i = 0; i < N; i++) { float a = (i + (k & 1) * .28f + R(-.16f, .16f)) / N * 6.2832f, r = w[k] * R(.92f, 1.07f); p[k, i] = new Vector3(Mathf.Cos(a) * r, h[k] + (k == 0 ? 0 : R(-.07f, .09f)), Mathf.Sin(a) * r); }
        var s = new Sew(); var heart = new Vector3(0, .7f, 0); for (int k = 0; k < 3; k++) for (int i = 0; i < N; i++) { int j = (i + 1) % N; if (q.NextDouble() < .45) { Face(s, heart, p[k, i], p[k, j], p[k + 1, j]); Face(s, heart, p[k, i], p[k + 1, j], p[k + 1, i]); } else Face(s, heart, p[k, i], p[k, j], p[k + 1, j], p[k + 1, i]); }
        var top = new Vector3[N]; for (int i = 0; i < N; i++) top[i] = p[3, i]; Face(s, heart, top); return Done(s, "얼음덩어리");
    }
    static Mesh Chip(System.Random q)
    {
        float R(float a, float b) => a + (b - a) * (float)q.NextDouble(); int n = 3 + q.Next(2); var a = new Vector3[n]; for (int i = 0; i < n; i++) { float t = (i + R(-.2f, .2f)) / n * 6.2832f; a[i] = new Vector3(Mathf.Cos(t) * R(.35f, .6f), R(-.08f, .08f), Mathf.Sin(t) * R(.35f, .6f)); } var up = new Vector3(R(-.2f, .2f), R(.18f, .4f), R(-.2f, .2f)); var dn = new Vector3(R(-.2f, .2f), -R(.15f, .35f), R(-.2f, .2f));
        var s = new Sew(); for (int i = 0; i < n; i++) { Face(s, Vector3.zero, a[i], a[(i + 1) % n], up); Face(s, Vector3.zero, a[i], a[(i + 1) % n], dn); } return Done(s, "얼음 조각");
    }

    // ── 소리. 어는 건 사각사각 올라오다 쨍, 깨지는 건 쩍 쩌적 하고 와르르 ──
    static float N(System.Random r) => (float)r.NextDouble() * 2 - 1;
    public static AudioClip Froze => Sfx.New("eol_eol", .42f, (t, r) => { float a = N(r) * (r.NextDouble() < .05 + t * 1.2 ? 1 : .08f) * Mathf.Clamp01(t / .05f) * Mathf.Clamp01((.15f - t) / .03f) * .30f, x = 0; if (t > .11f) { float u = t - .11f; for (int i = 0; i < 4; i++) x += Mathf.Sin(6.2832f * (1480 + 730 * i + 53 * i * i) * u) * Mathf.Exp(-u * (15 + 6 * i)) / (1 + i * .7f); x *= .22f; } return a + x; });
    public static AudioClip Split => Sfx.New("eol_jjeok", .20f, (t, r) => { float x = 0; foreach (var (at, g) in new[] { (0f, .8f), (.050f, .5f), (.085f, .6f), (.108f, .5f), (.128f, .7f), (.150f, .6f) }) if (t >= at) { float u = t - at; x += g * (N(r) * Mathf.Exp(-u * 260) + .7f * Mathf.Sin(6.2832f * (900 - 1800 * u) * u) * Mathf.Exp(-u * 120)); } return x * .42f; });
    public static AudioClip Broke => Sfx.New("eol_wareu", .85f, (t, r) => { float x = N(r) * Mathf.Exp(-t * 30) * .42f + Mathf.Sin(6.2832f * 170 * t) * Mathf.Exp(-t * 38) * .30f; for (int i = 0; i < 16; i++) { float at = i * i * .0024f + .004f * i; if (t < at) break; float u = t - at, f = 2100 + (i * 1637 % 3300); x += Mathf.Sin(6.2832f * f * u) * Mathf.Exp(-u * (34 + i * 2)) * .13f * (1 - i / 20f); } return x; });
}
