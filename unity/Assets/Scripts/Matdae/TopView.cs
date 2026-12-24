using UnityEngine;

// 팽이 하나의 겉모습. 세 조각이 따로라 갈아 끼울 때 하나씩 얹히고, 빨리 돌면 날이 뭉개져 둥근 띠로 보임
public class TopView : MonoBehaviour
{
    Paeng g; public Paengi top; readonly GameObject[] part = new GameObject[3]; Transform spin; Renderer haze; MaterialPropertyBlock b; public float w;
    static readonly Color[] Tint = { new Color(.93f, .30f, .12f), new Color(.16f, .62f, .30f), new Color(.22f, .42f, .88f) }, Rim = { new Color(1, .80f, .16f), new Color(.90f, .95f, .88f), new Color(.82f, .87f, .93f) };

    public static TopView Make(Paeng g, Transform parent, Paengi t) { var v = new GameObject("팽이").AddComponent<TopView>(); v.g = g; v.transform.SetParent(parent, false); v.spin = new GameObject("도는 것").transform; v.spin.SetParent(v.transform, false); v.Set(t); return v; }

    public void Set(Paengi t)
    {
        top = t; for (int i = 0; i < 3; i++) if (part[i]) Destroy(part[i]); part[0] = g.Part("bs" + t.tip, spin); part[1] = g.Part("dk" + t.disk, spin); part[2] = g.Part("rg" + t.ring, spin);
        if (haze) Destroy(haze.gameObject); var o = new GameObject("흐린 띠"); o.transform.SetParent(transform, false); o.AddComponent<MeshFilter>().sharedMesh = Disc(t.R, Tint[t.ring], Rim[t.ring]); haze = o.AddComponent<MeshRenderer>(); haze.sharedMaterial = g.puffMat; haze.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; b = new MaterialPropertyBlock(); b.SetTexture("_BaseMap", Texture2D.whiteTexture); Haze(0);
    }
    public Transform Piece(int i) => part[i].transform;
    void Haze(float a) { b.SetColor("_BaseColor", new Color(1, 1, 1, a)); haze.SetPropertyBlock(b); haze.enabled = a > .01f; }

    // 가운데 그림 자리는 비치고 날 자리는 진한 원판
    static Mesh Disc(float R, Color a, Color rim)
    {
        const int N = 40; float[] r = { .30f, .55f, .80f, .93f, 1.02f }, al = { 0, .75f, .85f, .55f, 0 }, y = { .0436f, .0432f, .0420f, .0400f, .0385f }; var v = new Vector3[N * 5]; var c = new Color[N * 5]; var t = new int[N * 4 * 6]; int k = 0;
        for (int j = 0; j < 5; j++) for (int i = 0; i < N; i++) { float q = i * 2 * Mathf.PI / N; v[j * N + i] = new Vector3(Mathf.Cos(q) * r[j] * R, y[j], Mathf.Sin(q) * r[j] * R); var h = j >= 3 ? rim : a; h.a = al[j]; c[j * N + i] = h; if (j < 4) { int n = (i + 1) % N, p = j * N + i, u = j * N + n; t[k++] = p; t[k++] = u; t[k++] = p + N; t[k++] = u; t[k++] = u + N; t[k++] = p + N; } }
        var m = new Mesh { vertices = v, colors = c, triangles = t, uv = new Vector2[v.Length] }; m.RecalculateBounds(); return m;
    }

    // 계산에서 온 모양 그대로 세움
    public void Follow(PaengRule.S s, float lift)
    {
        float r = s.p.magnitude; w = s.w; var n = new Vector3(-2 * PaengRule.Deep / (PaengRule.R * PaengRule.R) * s.p.x, 1, -2 * PaengRule.Deep / (PaengRule.R * PaengRule.R) * s.p.y).normalized; var tilt = Quaternion.AngleAxis(s.lean, new Vector3(Mathf.Cos(s.turn * Mathf.Deg2Rad), 0, Mathf.Sin(s.turn * Mathf.Deg2Rad)));
        transform.localPosition = new Vector3(s.p.x, PaengRule.High(r) + lift + Mathf.Sin(s.lean * Mathf.Deg2Rad) * .004f, s.p.y); transform.localRotation = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(Vector3.up, n), .6f) * tilt; spin.localRotation = Quaternion.Euler(0, s.angle, 0); Haze(Mathf.Clamp01((s.w - .22f) * 2.6f) * .72f);
    }
    public void Still() { Haze(0); w = 0; }
}
