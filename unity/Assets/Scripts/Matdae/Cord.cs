using UnityEngine;

// 점을 잇는 줄 하나. 고무줄은 늘어난 만큼 가늘어짐
public class Cord
{
    readonly Mesh mesh = new Mesh { name = "줄" }; readonly Vector3[] v, n; readonly int count, side; public readonly GameObject go; Vector3 up = Vector3.up;
    public Cord(Transform p, Material m, int count, int side = 8)
    {
        this.count = count; this.side = side; v = new Vector3[count * side]; n = new Vector3[count * side]; var t = new int[(count - 1) * side * 6]; int k = 0; for (int i = 0; i < count - 1; i++) for (int j = 0; j < side; j++) { int a = i * side + j, b = i * side + (j + 1) % side; t[k++] = a; t[k++] = a + side; t[k++] = b; t[k++] = b; t[k++] = a + side; t[k++] = b + side; }
        mesh.vertices = v; mesh.uv = new Vector2[v.Length]; mesh.triangles = t; mesh.MarkDynamic(); mesh.bounds = new Bounds(Vector3.zero, Vector3.one * 8); go = new GameObject("줄"); go.transform.SetParent(p, false); go.AddComponent<MeshFilter>().sharedMesh = mesh; go.AddComponent<MeshRenderer>().sharedMaterial = m; go.SetActive(false);
    }
    public void Draw(Vector3[] p, System.Func<int, float> r)
    {
        go.SetActive(true); for (int i = 0; i < count; i++)
        {
            var d = p[Mathf.Min(i + 1, count - 1)] - p[Mathf.Max(i - 1, 0)]; d = d.sqrMagnitude > 1e-12f ? d.normalized : Vector3.down; up -= d * Vector3.Dot(up, d); if (up.sqrMagnitude < 1e-4f) up = Vector3.Cross(d, Mathf.Abs(d.x) < .8f ? Vector3.right : Vector3.forward); up.Normalize(); var s = Vector3.Cross(d, up); float q = r(i);
            for (int j = 0; j < side; j++) { float a = j * Mathf.PI * 2 / side; var o = up * Mathf.Cos(a) + s * Mathf.Sin(a); v[i * side + j] = p[i] + o * q; n[i * side + j] = o; }
        }
        mesh.vertices = v; mesh.normals = n;
    }
    public void Hide() => go.SetActive(false);
}
