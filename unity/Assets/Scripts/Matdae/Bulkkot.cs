using System.Collections.Generic;
using UnityEngine;

// 팽이 날끼리 맞물릴 때 튀는 불꽃. 날이 긁힌 쪽으로 길게 늘어나며 튀고, 판에 떨어지면 한 번 더 튐. 전부 한 덩어리 그물로 그림
public class Bulkkot
{
    struct B { public Vector3 p, v; public float t, life, w; } struct F { public Vector3 p; public float t, k; public Color c; }
    readonly List<B> all = new List<B>(); readonly List<F> flash = new List<F>(); readonly List<(Vector3 p, float r, Color c)> glow = new List<(Vector3, float, Color)>(); readonly Mesh mesh = new Mesh(); readonly List<Vector3> v = new List<Vector3>(); readonly List<Color> c = new List<Color>(); readonly List<int> t = new List<int>();
    readonly Transform stage; readonly System.Func<Vector2, float> floor; readonly Light lamp; float lit; Color lc; readonly Renderer r;

    public Bulkkot(Transform stage, Material m, System.Func<Vector2, float> floor)
    {
        this.stage = stage; this.floor = floor; mesh.MarkDynamic(); var g = new GameObject("불꽃"); g.transform.SetParent(stage, false); g.AddComponent<MeshFilter>().sharedMesh = mesh; r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = m; r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; r.sortingOrder = 5; var b = new MaterialPropertyBlock(); b.SetTexture("_BaseMap", Texture2D.whiteTexture); b.SetColor("_BaseColor", Color.white); r.SetPropertyBlock(b);
        lamp = new GameObject("불꽃 빛").AddComponent<Light>(); lamp.transform.SetParent(stage, false); lamp.type = LightType.Point; lamp.range = .7f; lamp.shadows = LightShadows.None; lamp.intensity = 0;
    }
    static float U(float a, float b) => Random.Range(a, b);
    // k는 세기. 1이면 꽤 세게 박은 것
    public void Hit(Vector3 at, Vector3 way, float k)
    {
        int n = Mathf.Min(80, (int)(8 + 48 * k)); way.y = 0; way.Normalize(); for (int i = 0; i < n; i++) { float s = i % 5 == 0 ? -1 : 1, a = (Random.value + Random.value - 1) * 48; var d = Quaternion.Euler(0, a, 0) * way * s * (U(.30f, 1.7f) * (.5f + .65f * Mathf.Min(k, 1.4f))); d.y = U(.12f, 1) * (.45f + .55f * Mathf.Min(k, 1.3f)); all.Add(new B { p = at, v = d, life = U(.16f, .52f), w = U(.0006f, .0015f) }); }
        if (k > .2f) { flash.Add(new F { p = at, k = Mathf.Min(k, 1.5f), c = new Color(1, .78f, .42f) }); Lamp(at, new Color(1, .72f, .38f), 1.6f * Mathf.Min(k, 1.3f)); }
    }
    public void Burst(Vector3 at, Color q, float k) { flash.Add(new F { p = at, k = k, c = q }); Lamp(at, q, 2.2f * k); }
    void Lamp(Vector3 at, Color q, float k) { if (k < lit) return; lit = k; lc = q; lamp.transform.localPosition = at + Vector3.up * .06f; }
    public void Glow(Vector3 at, float rad, Color q) => glow.Add((at, rad, q));      // 이번 장에만

    public void Tick(Camera eye, float dt)
    {
        v.Clear(); c.Clear(); t.Clear(); var f = stage.InverseTransformDirection(eye.transform.forward); Vector3 rt = stage.InverseTransformDirection(eye.transform.right), up = stage.InverseTransformDirection(eye.transform.up); lit = Mathf.MoveTowards(lit, 0, dt * 14 * Mathf.Max(.3f, lit)); lamp.intensity = lit * .022f; lamp.color = lc;
        for (int i = all.Count - 1; i >= 0; i--)
        {
            var b = all[i]; b.t += dt; if (b.t >= b.life) { all.RemoveAt(i); continue; } b.v.y -= 6.5f * dt; b.v.x *= Mathf.Exp(-3.6f * dt); b.v.z *= Mathf.Exp(-3.6f * dt); b.p += b.v * dt; float y = floor(new Vector2(b.p.x, b.p.z)) + .001f; if (b.p.y < y) { b.p.y = y; b.v.y *= -.38f; } all[i] = b;
            float k = 1 - b.t / b.life; var tail = b.v * .020f; var sd = Vector3.Cross(tail, f); if (sd.sqrMagnitude < 1e-12f) sd = rt; sd = sd.normalized * (b.w * (.4f + .8f * k)); var h = k > .8f ? new Color(6, 5.2f, 3.4f) : k > .5f ? new Color(4.6f, 2.9f, .8f) : k > .25f ? new Color(3.2f, 1.2f, .22f) : new Color(1.6f, .34f, .06f); h.a = Mathf.Min(1, k * 3); var e = h; e.a = 0; int n = v.Count;
            v.Add(b.p - sd); v.Add(b.p + sd); v.Add(b.p - tail); c.Add(h); c.Add(h); c.Add(e); t.Add(n); t.Add(n + 1); t.Add(n + 2); t.Add(n); t.Add(n + 2); t.Add(n + 1);
        }
        void Disc(Vector3 p, float rad, Color q) { const int N = 18; int n = v.Count; v.Add(p); c.Add(q); var o = q; o.a = 0; var mid = q; mid.a *= .28f; for (int j = 0; j < 2; j++) for (int i = 0; i < N; i++) { float a = i * 6.2832f / N, z = j == 0 ? rad * .34f : rad; v.Add(p + rt * (Mathf.Cos(a) * z) + up * (Mathf.Sin(a) * z)); c.Add(j == 0 ? mid : o); } for (int i = 0; i < N; i++) { int a = n + 1 + i, b = n + 1 + (i + 1) % N; t.Add(n); t.Add(b); t.Add(a); t.Add(a); t.Add(b); t.Add(a + N); t.Add(b); t.Add(b + N); t.Add(a + N); } }
        for (int i = flash.Count - 1; i >= 0; i--) { var q = flash[i]; q.t += dt; float u = q.t / .15f; if (u >= 1) { flash.RemoveAt(i); continue; } flash[i] = q; var h = q.c * 3.6f; h.a = (1 - u) * .95f; Disc(q.p - f * .02f, (.024f + .050f * q.k) * (.75f + .5f * u), h); } foreach (var (p, rad, q) in glow) Disc(p - f * .03f, rad, q); glow.Clear();
        mesh.Clear(); mesh.SetVertices(v); mesh.SetColors(c); mesh.SetUVs(0, v); mesh.SetTriangles(t, 0); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 6); r.enabled = v.Count > 0;
    }
    public void Clear() { all.Clear(); flash.Clear(); glow.Clear(); lit = 0; lamp.intensity = 0; r.enabled = false; }
}
