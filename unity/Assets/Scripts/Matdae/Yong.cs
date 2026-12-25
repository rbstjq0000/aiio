using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;

// 상상 속 청룡. 제대로 당겼을 때 팽이에서 솟아올라 울부짖고 다시 팽이 속으로 빨려 들어감
// 길을 하나 정해 두고 몸이 그 길을 따라 흘러감. 휘는 건 Yong.shader가 하고 여기서는 뼈대 점 96개만 넣음
public class Yong : MonoBehaviour
{
    const int N = 96; const float Long = 1.80f, K = .74f, Thin = .22f;      // 목까지 길이(모델), 크기, 팽이 앞에서 가늘어지는 거리
    readonly Vector4[] p = new Vector4[N], f = new Vector4[N], u = new Vector4[N]; readonly List<Vector3> P = new List<Vector3>(), F = new List<Vector3>(), U = new List<Vector3>(); readonly List<float> S = new List<float>();
    Renderer body, sky; Material skyMat; MaterialPropertyBlock white; float sign, end, stop, now, clock, open, jaw; Camera eye; Vector3 from; readonly List<(GameObject g, float t, float life, int kind)> bits = new List<(GameObject, float, float, int)>(); Material glow; Texture2D hoop;
    public Vector3 Head { get; private set; } public Vector3 Mouth { get; private set; } public Vector3 Him;

    public static Yong Make(Transform stage, Mesh mesh, Material mat, Material storm, Material glow, Camera eye)
    {
        var y = new GameObject("청룡").AddComponent<Yong>(); y.transform.SetParent(stage, false); y.transform.localScale = Vector3.one * K; y.glow = glow; y.eye = eye; y.sign = Mathf.Sign(mesh.bounds.center.x); y.body = Skin(y.gameObject, mesh, mat); y.body.localBounds = new Bounds(Vector3.zero, Vector3.one * 9);
        var q = new GameObject("먹구름"); q.transform.SetParent(stage, false); var m = new Mesh { vertices = new[] { new Vector3(-.5f, -.5f, 0), new Vector3(-.5f, .5f, 0), new Vector3(.5f, .5f, 0), new Vector3(.5f, -.5f, 0) }, triangles = new[] { 0, 1, 2, 0, 2, 3 } }; y.skyMat = new Material(storm); y.sky = Skin(q, m, y.skyMat); y.sky.localBounds = new Bounds(Vector3.zero, Vector3.one * 20); y.white = new MaterialPropertyBlock(); y.white.SetTexture("_BaseMap", Texture2D.whiteTexture); y.Show(false); return y;
    }
    static Renderer Skin(GameObject g, Mesh m, Material a) { g.AddComponent<MeshFilter>().sharedMesh = m; var r = g.AddComponent<MeshRenderer>(); r.sharedMaterial = a; r.shadowCastingMode = ShadowCastingMode.Off; r.receiveShadows = false; r.lightProbeUsage = LightProbeUsage.Off; return r; }
    void Show(bool on) { body.enabled = on; sky.enabled = on; if (!on) foreach (var b in bits) Destroy(b.g); if (!on) bits.Clear(); }
    public void Gone() { StopAllCoroutines(); Show(false); }

    // 팽이 자리에서 한 바퀴 감아 오르고, 왼쪽 위로 돌아 나와 오른쪽을 보며 멈췄다가, 한 바퀴 돌아 팽이로 내리꽂힘
    void Path(Vector3 top)
    {
        var c = new List<Vector3> { top }; for (int i = 1; i <= 12; i++) { float t = i / 12f, a = -25 + t * 405, r = Mathf.Lerp(.030f, .150f, Mathf.Pow(t, .7f)); var o = Vector3.Lerp(top, new Vector3(.02f, 0, .02f), t); c.Add(new Vector3(o.x + Mathf.Cos(a * Mathf.Deg2Rad) * r, top.y + .04f + .19f * t, o.z + Mathf.Sin(a * Mathf.Deg2Rad) * r)); }
        c.Add(new Vector3(.13f, .30f, .25f)); c.Add(new Vector3(.06f, .39f, .38f)); c.Add(new Vector3(-.02f, .46f, .39f)); c.Add(new Vector3(-.05f, .475f, .31f)); int hold = c.Count; c.Add(new Vector3(-.05f, .455f, .22f)); c.Add(new Vector3(-.04f, .425f, .10f)); c.Add(new Vector3(-.01f, .42f, -.04f)); c.Add(new Vector3(.04f, .40f, -.16f)); c.Add(new Vector3(.08f, .33f, -.21f)); c.Add(new Vector3(.08f, .27f, -.12f)); c.Add(top + new Vector3(.02f, .15f, -.02f)); c.Add(top);
        P.Clear(); F.Clear(); U.Clear(); S.Clear(); const int M = 24; int mid = 0; float s = 0; for (int i = 0; i < c.Count - 1; i++) for (int k = 0; k < M; k++) { if (i == hold && k == 0) mid = P.Count; Vector3 a = c[Mathf.Max(0, i - 1)], b = c[i], d = c[i + 1], e = c[Mathf.Min(c.Count - 1, i + 2)]; float t = k / (float)M; var q = .5f * (2 * b + (d - a) * t + (2 * a - 5 * b + 4 * d - e) * t * t + (3 * b - a - 3 * d + e) * t * t * t) / K; if (P.Count > 0) s += (q - P[P.Count - 1]).magnitude; P.Add(q); S.Add(s); }
        int n = P.Count; end = s; stop = S[mid]; for (int i = 0; i < n; i++) { F.Add((P[Mathf.Min(n - 1, i + 1)] - P[Mathf.Max(0, i - 1)]).normalized); U.Add(Vector3.zero); }
        // 울부짖는 자리에서 머리가 똑바로 서고, 거기서부터 앞뒤로 덜 꼬이게 이어 감
        U[mid] = Vector3.ProjectOnPlane(Vector3.up, F[mid]).normalized; for (int i = mid + 1; i < n; i++) U[i] = Vector3.ProjectOnPlane(Quaternion.FromToRotation(F[i - 1], F[i]) * U[i - 1], F[i]).normalized; for (int i = mid - 1; i >= 0; i--) U[i] = Vector3.ProjectOnPlane(Quaternion.FromToRotation(F[i + 1], F[i]) * U[i + 1], F[i]).normalized;
    }
    void At(float s, out Vector3 a, out Vector3 b, out Vector3 c) { s = Mathf.Clamp(s, 0, end); int lo = 0, hi = S.Count - 1; while (hi - lo > 1) { int m = (lo + hi) / 2; if (S[m] > s) hi = m; else lo = m; } float t = Mathf.InverseLerp(S[lo], S[hi], s); a = Vector3.Lerp(P[lo], P[hi], t); b = Vector3.Slerp(F[lo], F[hi], t); c = Vector3.Slerp(U[lo], U[hi], t); }

    void Lay()
    {
        for (int i = 0; i < N; i++)
        {
            float s = now - Long * (1 - i / (N - 1f)); At(s, out var a, out var b, out var c); float w = Mathf.SmoothStep(0, 1, s / Thin) * Mathf.SmoothStep(0, 1, (end - s) / Thin), sway = w * Mathf.Clamp01((now - s) * 3 + .25f); a += Vector3.Cross(c, b) * (Mathf.Sin(s * 5.2f - clock * 7) * .026f * sway) + c * (Mathf.Cos(s * 4.1f - clock * 5.6f) * .018f * sway);
            p[i] = new Vector4(a.x, a.y, a.z, w); f[i] = b; u[i] = c;
        }
        Shader.SetGlobalVectorArray("_P", p); Shader.SetGlobalVectorArray("_F", f); Shader.SetGlobalVectorArray("_U", u); Shader.SetGlobalVector("_Body", new Vector4(sign, Long, jaw * Mathf.Deg2Rad, clock)); var h = (Vector3)p[N - 1]; Head = transform.TransformPoint(h + (Vector3)f[N - 1] * .10f); Mouth = transform.TransformPoint(h + (Vector3)f[N - 1] * .24f - (Vector3)u[N - 1] * .02f);
        var v = eye.WorldToViewportPoint(transform.parent.TransformPoint(from)); skyMat.SetVector("_From", v); skyMat.SetVector("_Pan", transform.parent.position); skyMat.SetVector("_Him", Him); skyMat.SetFloat("_On", open); skyMat.SetFloat("_Clock", clock); skyMat.SetFloat("_Flash", Mathf.Clamp01(flash)); flash = Mathf.MoveTowards(flash, 0, Time.unscaledDeltaTime * 5);
    }
    float flash;

    // 번개랑 울부짖는 고리. 몇 장면만 번쩍 나왔다 사라짐
    void Bolt()
    {
        var r = eye.transform.right; var a = transform.parent.TransformPoint(new Vector3(Random.Range(.35f, .7f), 1.0f, 0)) + r * Random.Range(-.85f, .85f); var b = a + r * Random.Range(-.25f, .25f) - Vector3.up * Random.Range(.55f, .9f); var pt = new List<Vector3>(); for (int i = 0; i <= 8; i++) pt.Add(Vector3.Lerp(a, b, i / 8f) + r * (i % 8 == 0 ? 0 : Random.Range(-.055f, .055f)) + Vector3.up * Random.Range(-.02f, .02f)); var g = new GameObject("번개"); g.transform.SetParent(transform.parent, false); Strip(g, pt, .020f, new Color(.9f, 2.4f, 4f, .95f)); Strip(g, pt, .008f, new Color(6, 6, 6), -.004f); bits.Add((g, 0, .13f, 0)); flash = Mathf.Max(flash, .5f);
    }
    void Strip(GameObject g, List<Vector3> pt, float w, Color c, float near = 0)
    {
        var o = new GameObject("줄기"); o.transform.SetParent(g.transform, false); var v = new List<Vector3>(); var t = new List<int>(); var k = new List<Color>(); var r = eye.transform.right; for (int i = 0; i < pt.Count; i++) { float q = w * (1 - .75f * i / (pt.Count - 1f)); var z = pt[i] + eye.transform.forward * near; v.Add(o.transform.InverseTransformPoint(z - r * q)); v.Add(o.transform.InverseTransformPoint(z + r * q)); k.Add(c); k.Add(c); if (i > 0) { int j = i * 2; t.AddRange(new[] { j - 2, j, j - 1, j - 1, j, j + 1, j - 2, j - 1, j, j - 1, j + 1, j }); } }
        var m = new Mesh(); m.SetVertices(v); m.SetColors(k); m.SetTriangles(t, 0); m.uv = new Vector2[v.Count]; m.RecalculateBounds(); var e = Skin(o, m, glow); white.SetColor("_BaseColor", Color.white); e.SetPropertyBlock(white); e.sortingOrder = near < 0 ? 2 : 1;
    }
    void Wave()
    {
        if (!hoop) { const int Z = 256; hoop = new Texture2D(Z, Z, TextureFormat.RGBA32, true) { wrapMode = TextureWrapMode.Clamp }; var px = new Color32[Z * Z]; for (int y = 0; y < Z; y++) for (int x = 0; x < Z; x++) { float a = (x - 127.5f) / 128, b = (y - 127.5f) / 128, q = Mathf.Sqrt(a * a + b * b), k = Mathf.Clamp01((.030f - Mathf.Abs(q - .92f)) / .014f); px[y * Z + x] = new Color32(255, 255, 255, (byte)(255 * k)); } hoop.SetPixels32(px); hoop.Apply(); }
        var g = new GameObject("고리"); g.transform.SetParent(transform.parent, false); g.transform.position = Mouth; var m = new Mesh { vertices = new[] { new Vector3(-1, -1, 0), new Vector3(-1, 1, 0), new Vector3(1, 1, 0), new Vector3(1, -1, 0) }, uv = new[] { Vector2.zero, Vector2.up, Vector2.one, Vector2.right }, triangles = new[] { 0, 1, 2, 0, 2, 3 }, colors = new[] { Color.white, Color.white, Color.white, Color.white } }; Skin(g, m, glow).sortingOrder = 3; bits.Add((g, 0, .42f, 1));
    }
    void Live(float dt)
    {
        for (int i = bits.Count - 1; i >= 0; i--)
        {
            var b = bits[i]; b.t += dt; if (b.t >= b.life) { Destroy(b.g); bits.RemoveAt(i); continue; } bits[i] = b; float q = b.t / b.life; if (b.kind == 0) b.g.SetActive(b.t < .05f || b.t > .075f);
            else { b.g.transform.rotation = eye.transform.rotation; b.g.transform.localScale = Vector3.one * Mathf.Lerp(.05f, .52f, 1 - (1 - q) * (1 - q)); var m = new MaterialPropertyBlock(); m.SetTexture("_BaseMap", hoop); m.SetColor("_BaseColor", new Color(.75f, 1.35f, 1.7f, .75f * (1 - q))); b.g.GetComponent<Renderer>().SetPropertyBlock(m); }
        }
    }

    // 솟음 → 울부짖음 → 팽이로 빨려 듦. fast는 두 번째부터 짧게. cue로 소리랑 카메라를 맞춤
    public enum Cue { Rise, Roar, Dive, Hit }
    public IEnumerator Fly(Vector3 top, System.Func<float> fast, System.Action<Cue> cue, System.Action<float> each)
    {
        from = top; Path(top); now = 0; open = jaw = flash = 0; clock = Random.value * 9; Show(true); cue(Cue.Rise); float bolt = .25f, t = 0; bool roar = false, dive = false; const float A = 1.15f, B = 2.15f, C = 2.90f;
        while (t < C)
        {
            float dt = Mathf.Min(.04f, Time.unscaledDeltaTime) * fast(); t += dt; clock += dt; open = Mathf.MoveTowards(open, 1, dt * 1.9f);
            if (t < A) { float q = t / A; now = stop * (1 - Mathf.Pow(1 - q, 2.2f)); jaw = 6; }
            else if (t < B) { if (!roar) { roar = true; cue(Cue.Roar); Wave(); StartCoroutine(Waves()); } float q = (t - A) / (B - A); now = stop + .07f * q; jaw = Mathf.Lerp(jaw, q < .82f ? 34 + 3 * Mathf.Sin(clock * 55) : 4, 1 - Mathf.Exp(-22 * dt)); }
            else { if (!dive) { dive = true; cue(Cue.Dive); } float q = (t - B) / (C - B); now = stop + .07f + (end + Long + .1f - stop - .07f) * q * q * (.55f + .45f * q); jaw = Mathf.Lerp(jaw, 8, 1 - Mathf.Exp(-12 * dt)); }
            bolt -= dt; if (bolt < 0) { bolt = Random.Range(.10f, .30f); Bolt(); } Live(dt); Lay(); each(t); yield return null;
        }
        cue(Cue.Hit); body.enabled = false; for (float x = 0; x < .32f; x += Time.unscaledDeltaTime) { open = 1 - Mathf.SmoothStep(0, 1, x / .32f); clock += Time.unscaledDeltaTime; Live(Time.unscaledDeltaTime); Lay(); each(C); yield return null; }
        Show(false);
    }
    IEnumerator Waves() { for (int i = 0; i < 3; i++) { yield return new WaitForSecondsRealtime(.21f); if (body.enabled) Wave(); } }
}
