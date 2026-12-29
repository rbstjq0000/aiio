using UnityEngine;

// 팽이 하나의 겉모습. 촉, 쇠, 날 세 조각을 따로 쌓아서 부품을 갈아도 그대로 보임. 빨리 돌면 날이 뭉개져 둥근 띠로 보임
public class TopView : MonoBehaviour
{
    Paeng g; public Paengi top; readonly GameObject[] part = new GameObject[3]; Transform spin; Renderer haze; MaterialPropertyBlock b; float was, show;
    static readonly Color[] Tint = { new Color(.12f, .38f, .86f), new Color(.82f, .15f, .10f), new Color(.92f, .90f, .85f), new Color(.10f, .48f, .27f) }, Rim = { new Color(.80f, .93f, 1), new Color(1, .70f, .16f), new Color(.30f, .30f, .34f), new Color(.55f, .86f, .42f) };

    public static TopView Make(Paeng g, Transform parent, Paengi t) { var v = new GameObject("팽이").AddComponent<TopView>(); v.g = g; v.transform.SetParent(parent, false); v.spin = new GameObject("도는 것").transform; v.spin.SetParent(v.transform, false); v.Set(t); return v; }

    public void Set(Paengi t)
    {
        top = t; for (int i = 0; i < 3; i++) if (part[i]) Destroy(part[i]); part[0] = g.Part("bs" + t.tip, spin); part[1] = g.Part("dk" + t.disk, spin); part[2] = g.Part("rg" + t.ring, spin);
        if (haze) Destroy(haze.gameObject); var o = new GameObject("흐린 띠"); o.transform.SetParent(transform, false); o.AddComponent<MeshFilter>().sharedMesh = Disc(t.A.R + t.A.h, Tint[t.ring], Rim[t.ring]); haze = o.AddComponent<MeshRenderer>(); haze.sharedMaterial = g.puffMat; haze.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; b = new MaterialPropertyBlock(); b.SetTexture("_BaseMap", Texture2D.whiteTexture); Haze(0);
    }
    void Haze(float a) { b.SetColor("_BaseColor", new Color(1, 1, 1, a)); haze.SetPropertyBlock(b); haze.enabled = a > .01f; }

    // 가운데 사신 그림이랑 쇠는 비치고 날 자리는 진한 원판
    static Mesh Disc(float R, Color a, Color rim)
    {
        const int N = 48; float[] r = { .50f, .66f, .80f, .93f, 1.01f }, al = { 0, .62f, .80f, .62f, 0 }, y = { .0294f, .0293f, .0291f, .0288f, .0276f }; var v = new Vector3[N * 5]; var c = new Color[N * 5]; var t = new int[N * 4 * 6]; int k = 0;
        for (int j = 0; j < 5; j++) for (int i = 0; i < N; i++) { float q = i * 2 * Mathf.PI / N; v[j * N + i] = new Vector3(Mathf.Cos(q) * r[j] * R, y[j], Mathf.Sin(q) * r[j] * R); var h = j >= 3 ? rim : j == 2 ? Color.Lerp(a, rim, .35f) : a; h.a = al[j]; c[j * N + i] = h; if (j < 4) { int n = (i + 1) % N, p = j * N + i, u = j * N + n; t[k++] = p; t[k++] = u; t[k++] = p + N; t[k++] = u; t[k++] = u + N; t[k++] = p + N; } }
        var m = new Mesh { vertices = v, colors = c, triangles = t, uv = new Vector2[v.Length] }; m.RecalculateBounds(); return m;
    }

    // 계산에서 온 모양 그대로 세움. 너무 빨리 돌면 화면에서는 거꾸로 도는 것처럼 보여서, 보이는 각도는 한 장에 날 하나의 3분의 1까지만
    public void Follow(PaengRule.S s, float lift)
    {
        float r = s.p.magnitude, sl = 2 * PaengRule.Deep / (PaengRule.R * PaengRule.R) * .7f, d = s.th - was; was = s.th; show += Mathf.Clamp(d, 0, 6.2832f / top.A.n * .34f); var n = new Vector3(-sl * s.p.x, 1, -sl * s.p.y).normalized; var ax = new Vector3(Mathf.Sin(s.pre), 0, -Mathf.Cos(s.pre));
        transform.localPosition = new Vector3(s.p.x, PaengRule.High(r) + lift + Mathf.Sin(s.lean) * .003f, s.p.y); transform.localRotation = Quaternion.AngleAxis(s.lean * Mathf.Rad2Deg, ax) * Quaternion.FromToRotation(Vector3.up, n); spin.localRotation = Quaternion.Euler(0, -show * Mathf.Rad2Deg, 0); Haze(Mathf.Clamp01((s.w - 90) / 200) * .80f);
    }
    public void Turn(float deg) => spin.localRotation = Quaternion.Euler(0, deg, 0);
    public void Roll(float d) { show += d; spin.localRotation = Quaternion.Euler(0, -show * Mathf.Rad2Deg, 0); }
    public void Still() => Haze(0);
}
