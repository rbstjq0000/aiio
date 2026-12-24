using UnityEngine;

// 접기 전 종이. 네모난 낱장이거나, 띠 두 장을 십자로 겹쳐 놓은 것(가운데 네모에 세모 날개 넷)
public class Sheet : MonoBehaviour
{
    public int print, back; public float half = .066f, curl; public readonly float[] fold = new float[4]; public bool cross; public int stuff; bool was; float seen = -1; Mesh mesh; int n; readonly Vector3[] v = new Vector3[2400], nr = new Vector3[2400]; readonly Vector2[] uv = new Vector2[2400]; int[] tri = new int[7200]; int k;
    const int Rows = 9;

    public static Sheet Make(Transform stage, int print, Material m)
    {
        var g = new GameObject("종이"); g.transform.SetParent(stage, false); var s = g.AddComponent<Sheet>(); s.print = print; s.back = print == 1 || print == 3 || print == 4 ? 7 : 6; s.half = Rule.Halves[print]; s.mesh = new Mesh(); s.mesh.MarkDynamic(); g.AddComponent<MeshFilter>().sharedMesh = s.mesh; g.AddComponent<MeshRenderer>().sharedMaterial = m; return s;
    }

    static Vector2 Cell(int c, float x, float y) => new Vector2((c % 8 + Mathf.Lerp(.012f, .988f, x)) / 8, (3 - c / 8 + Mathf.Lerp(.012f, .988f, y)) / 4);   // 0~4 낱장, 5 신문지, 6 7 뒷면, 8~ 띠 가, 16~ 띠 나

    // 점 네 개짜리 조각을 앞뒤로
    void Quad(Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 ua, Vector2 ub, Vector2 uc, Vector2 ud, int top, int bottom)
    {
        var m = Vector3.Cross(b - a, d - a) + Vector3.Cross(d - c, b - c); m.Normalize(); if (n + 8 > v.Length) return;
        for (int s = 0; s < 2; s++)
        {
            int c0 = s == 0 ? top : bottom; var nn = s == 0 ? m : -m; v[n] = a; v[n + 1] = b; v[n + 2] = c; v[n + 3] = d; uv[n] = Cell(c0, ua.x, ua.y); uv[n + 1] = Cell(c0, ub.x, ub.y); uv[n + 2] = Cell(c0, uc.x, uc.y); uv[n + 3] = Cell(c0, ud.x, ud.y); for (int i = 0; i < 4; i++) nr[n + i] = nn;
            if (s == 0) { tri[k++] = n; tri[k++] = n + 1; tri[k++] = n + 2; tri[k++] = n; tri[k++] = n + 2; tri[k++] = n + 3; } else { tri[k++] = n; tri[k++] = n + 2; tri[k++] = n + 1; tri[k++] = n; tri[k++] = n + 3; tri[k++] = n + 2; } n += 4;
        }
    }

    // 앞면이랑 뒷면 그림이 다른 조각
    void Both(int cell, Vector3 a, Vector3 b, Vector3 c, Vector3 d, Vector2 a0, Vector2 b0, Vector2 c0, Vector2 d0, Vector2 a1, Vector2 b1, Vector2 c1, Vector2 d1)
    {
        int m = n; Quad(a, b, c, d, a0, b0, c0, d0, cell, cell); if (n == m) return; uv[m + 4] = Cell(cell, a1.x, a1.y); uv[m + 5] = Cell(cell, b1.x, b1.y); uv[m + 6] = Cell(cell, c1.x, c1.y); uv[m + 7] = Cell(cell, d1.x, d1.y);
    }

    void LateUpdate() => Draw();

    public void Draw()
    {
        float key = curl * 7 + fold[0] + fold[1] * 3 + fold[2] * 5 + fold[3] * 11 + stuff * 100 + half * 1000; if (key == seen && was == cross) return; seen = key; was = cross; n = k = 0;
        if (!cross)
        {
            const int N = 8; float h = half * 1.35f; Vector3 P(int i, int j) { float x = i / (float)N * 2 - 1, z = j / (float)N * 2 - 1, r = Mathf.Max(0, x * .7f + z * .7f - .55f), l = Mathf.Max(0, -x * .8f + z * .3f - .6f); return new Vector3(x * h, .001f + curl * (r * r * .035f + l * l * .05f) + .0012f * Mathf.Sin(x * 5 + print) * curl, z * h); }
            for (int j = 0; j < N; j++) for (int i = 0; i < N; i++) Quad(P(i, j), P(i, j + 1), P(i + 1, j + 1), P(i + 1, j), new Vector2(i, j) / N, new Vector2(i, j + 1) / N, new Vector2(i + 1, j + 1) / N, new Vector2(i + 1, j) / N, print, back);
        }
        else
        {
            float h = half; Vector2 U(Vector3 p) => new Vector2(.5f + p.x / h * .455f, .5f + p.z / h * .455f); void Sq(float r, float y, int c, float turn) { var q = Quaternion.Euler(0, turn, 0); Vector3 a = q * new Vector3(-r, 0, -r), b = q * new Vector3(-r, 0, r), e = q * new Vector3(r, 0, r), d = q * new Vector3(r, 0, -r); var o = Vector3.up * y; Quad(a + o, b + o, e + o, d + o, new Vector2(0, 0), new Vector2(0, 1), new Vector2(1, 1), new Vector2(1, 0), c, c); }
            Quad(new Vector3(-h, .002f, -h), new Vector3(-h, .002f, h), new Vector3(h, .002f, h), new Vector3(h, .002f, -h), Vector2.one * .045f, new Vector2(.045f, .955f), Vector2.one * .955f, new Vector2(.955f, .045f), 8 + print, 8 + print); for (int i = 0; i < stuff; i++) Sq(h * .90f, .0045f + i * .003f, 5, i * 90 + 4);
            for (int f = 0; f < 4; f++)
            {
                var q = Quaternion.Euler(0, 90 - f * 90, 0); float a = fold[f] * Mathf.PI, bend = Mathf.Sin(a) * 1.1f, base_ = .002f + (.0016f * (f + 1) + stuff * .003f) * fold[f]; var pos = new Vector2(h, base_); float seg = 2 * h / Rows; var was_ = pos;   // 앞(+z)이 바깥쪽
                Vector3 At(Vector2 c, float s, float u) => q * new Vector3(-h + u * 2 * h * (1 - s), c.y, c.x); Vector3 Flat(float s, float u) => q * new Vector3(-h + u * 2 * h * (1 - s), 0, h - s * 2 * h);
                for (int r = 0; r < Rows; r++)
                {
                    float s0 = r / (float)Rows, s1 = (r + 1f) / Rows, th = a - bend * (.5f - s0); pos += new Vector2(Mathf.Cos(th), Mathf.Sin(th)) * seg; if (pos.y < base_) pos.y = base_;
                    Vector3 Open(float s, float u) => q * new Vector3(-h + u * 2 * h * (1 - s), 0, -h + s * 2 * h);
                    Both(f % 2 == 1 ? 8 + print : 16 + print, At(was_, s0, 0), At(pos, s1, 0), At(pos, s1, 1), At(was_, s0, 1), U(Open(s0, 0)), U(Open(s1, 0)), U(Open(s1, 1)), U(Open(s0, 1)), U(Flat(s0, 0)), U(Flat(s1, 0)), U(Flat(s1, 1)), U(Flat(s0, 1))); was_ = pos;
                }
            }
        }
        mesh.Clear(); mesh.SetVertices(v, 0, n); mesh.SetNormals(nr, 0, n); mesh.SetUVs(0, uv, 0, n); mesh.SetTriangles(tri, 0, k, 0);
    }

    void OnDestroy() { Destroy(mesh); }
}
