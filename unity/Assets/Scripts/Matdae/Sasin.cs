using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// 필살기 때 솟는 사신. 팽이에서 솟아 한 번 울부짖고 상대 팽이로 내리꽂음. 다 해서 1초가 안 걸림
// 여기는 보여 주기만 함. 도는 힘이 살아나는 건 PaengRule이 함
public class Sasin : MonoBehaviour
{
    public static readonly Color[] Tint = { new Color(.22f, .78f, 1.0f), new Color(1.0f, .30f, .08f), new Color(1.0f, .62f, .14f), new Color(.20f, 1.0f, .52f) };      // 청룡, 주작, 백호, 현무
    static readonly float[] Wash = { 1, .40f, .45f, .55f }, Size = { 1.22f, .62f, .92f, .92f }, High = { 0, .30f, .07f, .06f };
    Yong yong; readonly Baekho[] beast = new Baekho[4]; readonly Material[][] mat = new Material[4][]; Material sky, beam, glow; Renderer skyR, rA; Light la; Camera eye; Transform st; Texture2D hoop; MaterialPropertyBlock white; readonly List<(GameObject g, float t, float life, int kind, Color c)> bits = new List<(GameObject, float, float, int, Color)>();
    float open, clock, rush, ink, flash, cut, on, glitch; Vector3 from; public Vector3 Him, Me; [System.NonSerialized] public bool diving; int now, who_; public Vector3 Head => now == 0 ? yong.Head : beast[now].Head; Vector3 Mouth => now == 0 ? yong.Mouth : beast[now].Mouth; Vector3 Eye_ => now == 0 ? yong.Eye(eye.transform.position) : beast[now].Eye(eye.transform.position); Renderer Body => now == 0 ? yong.body : beast[now].body;

    public static Renderer Skin(GameObject g, Mesh m, Material[] a, int order) { g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterials = a; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; r.sortingOrder = order; return r; }
    // 재질 둘. 하나는 깊이만 먼저 찍어서 비쳐도 속이 안 보이게
    static Material[] Holo(Material m, int k) { var z = new Material(m) { renderQueue = 3010 }; z.SetFloat("_ZOut", 1); z.SetFloat("_ColorOut", 0); var p = new Material(m) { renderQueue = 3011 }; p.SetFloat("_ZOut", 0); p.SetFloat("_ColorOut", 15); foreach (var q in new[] { z, p }) { q.SetColor("_Tint", Tint[k]); q.SetFloat("_Wash", Wash[k]); } return new[] { z, p }; }

    public static Sasin Make(Transform stage, Mesh yMesh, GameObject[] model, Material[] mats, Material storm, Material beam, Material glow, Camera eye)
    {
        var s = new GameObject("상상").AddComponent<Sasin>(); s.transform.SetParent(stage, false); s.st = stage; s.eye = eye; s.glow = glow; for (int i = 0; i < 4; i++) s.mat[i] = Holo(mats[i], i); s.yong = Yong.Make(stage, yMesh, s.mat[0], Size[0]); for (int i = 1; i < 4; i++) s.beast[i] = Baekho.Make(stage, model[i], s.mat[i], Size[i], i); s.white = new MaterialPropertyBlock(); s.white.SetTexture("_BaseMap", Texture2D.whiteTexture);
        var q = new GameObject("먹구름"); q.transform.SetParent(stage, false); s.sky = new Material(storm); s.skyR = Skin(q, Quad(.5f), new[] { s.sky }, 0); s.skyR.localBounds = new Bounds(Vector3.zero, Vector3.one * 20); s.rA = Beam(stage, s.beam = new Material(beam), Tint[0]); s.la = Lamp(stage, Tint[0]); s.Show(false); return s;
    }
    static Mesh Quad(float k) => new Mesh { vertices = new[] { new Vector3(-k, -k, 0), new Vector3(-k, k, 0), new Vector3(k, k, 0), new Vector3(k, -k, 0) }, uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, colors = new[] { Color.white, Color.white, Color.white, Color.white } };
    static Light Lamp(Transform st, Color c) { var l = new GameObject("팽이 빛").AddComponent<Light>(); l.transform.SetParent(st, false); l.type = LightType.Point; l.color = c; l.range = 1.6f; l.intensity = 0; l.shadows = LightShadows.None; return l; }
    static Renderer Beam(Transform st, Material m, Color c)
    {
        const int A = 48, B = 10; var v = new List<Vector3>(); var n = new List<Vector3>(); var uv = new List<Vector2>(); var t = new List<int>(); for (int j = 0; j <= B; j++) for (int i = 0; i <= A; i++) { float q = j / (float)B, a = i * Mathf.PI * 2 / A, r = .022f + .34f * Mathf.Pow(q, 1.25f); v.Add(new Vector3(Mathf.Cos(a) * r, q * 1.35f, Mathf.Sin(a) * r)); n.Add(new Vector3(Mathf.Cos(a), 0, Mathf.Sin(a))); uv.Add(new Vector2(i / (float)A, q)); if (i < A && j < B) { int k = j * (A + 1) + i; t.AddRange(new[] { k, k + A + 1, k + 1, k + 1, k + A + 1, k + A + 2 }); } }
        var e = new Mesh(); e.SetVertices(v); e.SetNormals(n); e.SetUVs(0, uv); e.SetTriangles(t, 0); m.SetColor("_Tint", c); var g = new GameObject("빛기둥"); g.transform.SetParent(st, false); return Skin(g, e, new[] { m }, 1);
    }
    void Show(bool on) { skyR.enabled = rA.enabled = la.enabled = on; if (!on) { yong.body.enabled = false; for (int i = 1; i < 4; i++) beast[i].body.enabled = false; foreach (var b in bits) Destroy(b.g); bits.Clear(); } }
    public void Gone() { StopAllCoroutines(); Show(false); }

    void Draw(float dt)
    {
        clock += dt; if (now == 0) { yong.clock = clock; yong.Lay(); } else { beast[now].clock = clock; beast[now].Lay(); } flash = Mathf.MoveTowards(flash, 0, dt * 6); glitch = Mathf.MoveTowards(glitch, 0, dt * 3.2f); float low = st.position.y;
        foreach (var q in mat[now]) { q.SetFloat("_Clock", clock); q.SetFloat("_Cut", low + cut); q.SetFloat("_Low", low + .05f); q.SetFloat("_Ink", ink); q.SetFloat("_Glitch", glitch); }
        beam.SetFloat("_On", on * (ink > 0 ? 0 : 1)); beam.SetFloat("_Clock", clock); rA.transform.localPosition = from; la.transform.localPosition = from + Vector3.up * .16f; la.intensity = on * 1.5f * (.85f + .15f * Mathf.Sin(clock * 31));
        sky.SetVector("_From", eye.WorldToViewportPoint(st.TransformPoint(from))); sky.SetVector("_Pan", st.position); sky.SetVector("_Him", new Vector4(Him.x, Him.y, Him.z, who_ == 0 ? 1 : 0)); sky.SetVector("_Me", new Vector4(Me.x, Me.y, Me.z, who_ == 1 ? 1 : 0)); var c = Tint[now]; sky.SetColor("_ColA", new Color(c.r * .9f, c.g * .7f, c.b * .9f)); sky.SetFloat("_On", open); sky.SetFloat("_Clock", clock); sky.SetFloat("_Flash", flash); sky.SetFloat("_Split", 0); sky.SetFloat("_Rush", rush); sky.SetFloat("_Ink", ink);
        for (int i = bits.Count - 1; i >= 0; i--) { var b = bits[i]; b.t += dt; if (b.t >= b.life) { Destroy(b.g); bits.RemoveAt(i); continue; } bits[i] = b; float q = b.t / b.life; b.g.SetActive(ink <= 0 && (b.kind > 0 || b.t < .05f || b.t > .075f)); if (b.kind > 0 && b.kind < 3) { b.g.transform.rotation = eye.transform.rotation; b.g.transform.localScale = Vector3.one * Mathf.Lerp(.05f, b.kind == 2 ? 2.0f : .75f, 1 - (1 - q) * (1 - q)); var m = new MaterialPropertyBlock(); m.SetTexture("_BaseMap", hoop); m.SetColor("_BaseColor", new Color(b.c.r * 1.8f, b.c.g * 1.8f, b.c.b * 1.8f, .9f * (1 - q))); b.g.GetComponent<Renderer>().SetPropertyBlock(m); } }
    }

    // 번개랑 퍼지는 고리
    void Bolt(Vector3 a, Vector3 b, Color c, float w = .016f)
    {
        var d = Vector3.Cross(b - a, eye.transform.forward).normalized; float L = (b - a).magnitude; var pt = new List<Vector3>(); for (int i = 0; i <= 9; i++) pt.Add(Vector3.Lerp(a, b, i / 9f) + d * (i % 9 == 0 ? 0 : Random.Range(-.085f, .085f) * L)); var g = new GameObject("번개"); g.transform.SetParent(st, false); Strip(g, pt, w, new Color(c.r * 2.2f, c.g * 2.2f, c.b * 2.2f, .95f), 0, d); Strip(g, pt, w * .4f, new Color(5, 5, 5), -.004f, d); bits.Add((g, 0, .13f, 0, c));
    }
    void Strip(GameObject g, List<Vector3> pt, float w, Color c, float near, Vector3 r)
    {
        var o = new GameObject("줄기"); o.transform.SetParent(g.transform, false); var v = new List<Vector3>(); var t = new List<int>(); var k = new List<Color>(); for (int i = 0; i < pt.Count; i++) { float q = w * (1 - .75f * i / (pt.Count - 1f)); var z = pt[i] + eye.transform.forward * near; v.Add(o.transform.InverseTransformPoint(z - r * q)); v.Add(o.transform.InverseTransformPoint(z + r * q)); k.Add(c); k.Add(c); if (i > 0) { int j = i * 2; t.AddRange(new[] { j - 2, j, j - 1, j - 1, j, j + 1, j - 2, j - 1, j, j - 1, j + 1, j }); } }
        var m = new Mesh(); m.SetVertices(v); m.SetColors(k); m.SetTriangles(t, 0); m.uv = new Vector2[v.Count]; m.RecalculateBounds(); var e = Skin(o, m, new[] { glow }, near < 0 ? 4 : 3); white.SetColor("_BaseColor", Color.white); e.SetPropertyBlock(white);
    }
    // 눈이 번쩍. 가로로 긴 빛줄기
    IEnumerator Glint_(System.Func<Vector3> at, Color c)
    {
        var g = new GameObject("눈빛"); g.transform.SetParent(st, false); var v = new List<Vector3>(); var k = new List<Color>(); var t = new List<int>(); void Star(float w, float h, Color q) { int n = v.Count; v.AddRange(new[] { new Vector3(-w, 0, 0), new Vector3(0, h, 0), new Vector3(w, 0, 0), new Vector3(0, -h, 0) }); for (int i = 0; i < 4; i++) k.Add(q); t.AddRange(new[] { n, n + 1, n + 2, n, n + 2, n + 3 }); } Star(1, .030f, new Color(c.r * 2.5f, c.g * 2.5f, c.b * 2.5f, .9f)); Star(.10f, .34f, new Color(c.r * 2, c.g * 2, c.b * 2, .8f)); Star(.55f, .016f, new Color(6, 6, 6)); Star(.09f, .09f, new Color(6, 6, 6));
        var m = new Mesh(); m.SetVertices(v); m.SetColors(k); m.SetTriangles(t, 0); m.uv = new Vector2[v.Count]; var r = Skin(g, m, new[] { glow }, 6); white.SetColor("_BaseColor", Color.white); r.SetPropertyBlock(white); bits.Add((g, 0, .28f, 3, c)); for (float x = 0; x < .28f && g; x += Real.Dt) { float q = x / .28f, s = Mathf.Max(0, Mathf.Sin(Mathf.Clamp01(q * 1.02f) * Mathf.PI)); g.transform.position = at() - eye.transform.forward * .06f; g.transform.rotation = eye.transform.rotation * Quaternion.Euler(0, 0, -8); g.transform.localScale = new Vector3(.50f * s, .50f * Mathf.Sqrt(s), 1); yield return null; }
    }
    void Wave(Vector3 at, Color c, bool big = false)
    {
        if (!hoop) { const int Z = 256; hoop = new Texture2D(Z, Z, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; var px = new Color32[Z * Z]; for (int y = 0; y < Z; y++) for (int x = 0; x < Z; x++) { float a = (x - 127.5f) / 128, b = (y - 127.5f) / 128, q = Mathf.Sqrt(a * a + b * b), k = Mathf.Clamp01((.030f - Mathf.Abs(q - .92f)) / .014f); px[y * Z + x] = new Color32(255, 255, 255, (byte)(255 * k)); } hoop.SetPixels32(px); hoop.Apply(); }
        var g = new GameObject("고리"); g.transform.SetParent(st, false); g.transform.position = at; Skin(g, Quad(1), new[] { glow }, 5); bits.Add((g, 0, big ? .5f : .42f, big ? 2 : 1, c));
    }

    // ── 차례 ── 솟음 → 울부짖음 → 내리꽂음 → 꺼짐. a는 부른 쪽 팽이, b는 상대 팽이
    public enum Cue { Up, Roar, Dive, Slam, End }
    static float E(float u) { u = Mathf.Clamp01(u); return 1 - Mathf.Pow(1 - u, 3); } static float Smooth(float u) => Mathf.SmoothStep(0, 1, Mathf.Clamp01(u));
    public IEnumerator Rise(int kind, int who, Vector3 a, Vector3 b, System.Action<Cue> cue, System.Action<float> each)
    {
        now = kind; who_ = who; diving = false; from = a; open = rush = ink = flash = glitch = on = 0; clock = Random.value * 9; cut = 99; Show(true); float s = who == 0 ? 1 : -1, bolt = .05f, size = Size[kind]; var q = kind > 0 ? beast[kind] : null; var act = Baekho.Acts[kind]; Body.enabled = false;
        IEnumerator Run(float sec, System.Action<float, float> f) { for (float t = 0; t < sec;) { float dt = Mathf.Min(.034f, Real.Dt); t += dt; open = Mathf.MoveTowards(open, 1, dt * 6); f(Mathf.Clamp01(t / sec), dt); bolt -= dt; if (bolt < 0) { bolt = Random.Range(.10f, .22f); var r = eye.transform.right; var p = eye.transform.position + eye.transform.forward * 2.6f + r * Random.Range(-1.6f, 1.6f) + Vector3.up * 1.4f; Bolt(p, p + r * Random.Range(-.4f, .4f) - Vector3.up * Random.Range(.8f, 1.5f), Tint[kind]); } Draw(dt); each(dt); yield return null; } }

        Vector3 home = a + new Vector3(-.10f * s, High[Mathf.Max(0, kind)], .06f), look = new Vector3(.66f * s, 0, -.58f);
        if (kind == 0)
        {
            var c = new List<Vector3> { a }; for (int i = 1; i <= 7; i++) { float t = i / 7f, w = (150 + t * 330) * Mathf.Deg2Rad, r = Mathf.Lerp(.03f, .28f, Mathf.Pow(t, .7f)); c.Add(a + new Vector3((Mathf.Cos(w) * r - .12f * t) * s, .05f + .56f * t, Mathf.Sin(w) * r + .06f * t)); } c.Add(a + new Vector3(-.34f * s, .80f, .12f)); c.Add(a + new Vector3(-.20f * s, .90f, .02f)); int hold = c.Count; c.Add(a + new Vector3(-.02f * s, .80f, -.10f)); c.Add(Vector3.Lerp(a, b, .7f) + new Vector3(.02f * s, .46f, -.10f)); c.Add(b + new Vector3(0, .12f, -.02f)); c.Add(b + Vector3.down * .30f); yong.Path(c, hold, Vector3.up); yong.now = 0; yong.jaw = 6;
        }
        else { q.transform.localPosition = home; q.transform.localRotation = Quaternion.LookRotation(look); q.Set(act[0], 1); q.flap = 0; q.tremble = 0; }
        cue(Cue.Up); bool roar = false; glitch = .25f; Wave(st.TransformPoint(a), Tint[kind], true);
        yield return Run(.50f, (u, dt) =>
        {
            on = Mathf.MoveTowards(on, 1, dt * 9); Body.enabled = true; float g = E(u / .52f); if (!roar && u > .44f) { roar = true; glitch = .3f; cue(Cue.Roar); StartCoroutine(Glint_(() => Eye_, Tint[kind])); Wave(Mouth, Tint[kind]); StartCoroutine(Waves(() => Mouth, Tint[kind])); }
            if (kind == 0) { yong.now = yong.Stop * g; yong.jaw = Mathf.Lerp(yong.jaw, roar ? 38 + 3 * Mathf.Sin(clock * 55) : 6, 1 - Mathf.Exp(-26 * dt)); }
            else { q.transform.localScale = Vector3.one * size * Mathf.Lerp(.22f, 1, g); q.transform.localPosition = Vector3.Lerp(a, home, g); cut = roar ? 99 : Mathf.Lerp(.05f, 1.9f, g); q.Set(act[u > .30f ? 1 : 0], 1 - Mathf.Exp(-22 * dt)); q.flap = roar ? .8f : .3f; q.tremble = roar ? .5f : 0; }
        });
        // 내리꽂음
        diving = true; cue(Cue.Dive); cut = 99; float n0 = yong.now; var flat = b - home; flat.y = 0; flat = flat.sqrMagnitude > 1e-4f ? flat.normalized : new Vector3(s, 0, 0); var end = b - flat * (.34f * size) + Vector3.down * .04f; if (kind == 1) end = b - flat * .05f + Vector3.up * .02f; float far = kind == 0 ? yong.Stop + 1.2f : 0;
        yield return Run(.20f, (u, dt) => { float g = u * u * (1.8f - .8f * u); rush = g; if (kind == 0) { yong.now = Mathf.Lerp(n0, far, g); yong.jaw = 40; } else { q.Set(act[2], 1 - Mathf.Exp(-34 * dt)); q.flap = 0; q.tremble = 0; q.transform.localPosition = Vector3.Lerp(home, end, g) + Vector3.up * .16f * 4 * u * (1 - u) * (kind == 1 ? .5f : 1); q.transform.localRotation = Quaternion.Slerp(q.transform.localRotation, Quaternion.LookRotation(flat), 1 - Mathf.Exp(-18 * dt)); } });
        // 맞는 순간 한 장만 색을 뒤집음
        ink = 1; Draw(0); cue(Cue.Slam); for (float t = 0; t < .045f; t += Real.Dt) { each(0); yield return null; } ink = 0; from = b; Wave(st.TransformPoint(b), Color.white, true); Wave(st.TransformPoint(b), Tint[kind]); flash = 1; glitch = .8f; Bolt(st.TransformPoint(b) + Vector3.up * .9f, st.TransformPoint(b), Tint[kind], .022f);
        yield return Run(.13f, (u, dt) => { cut = Mathf.Lerp(1.4f, -.05f, u); glitch = Mathf.Max(glitch, .4f); on = 1.8f * (1 - u); open = 1 - Smooth(u); rush = 0; if (kind == 0) yong.now += dt * 2; });
        cue(Cue.End); Show(false);
    }
    IEnumerator Waves(System.Func<Vector3> at, Color c) { for (int i = 0; i < 2; i++) { yield return new RealWait(.09f); if (skyR.enabled) Wave(at(), c); } }
}
