using System.Collections.Generic;
using UnityEngine;

// 솜이불 한 장. 점을 바둑판으로 이어 놓고 중력이랑 부딪힘만 계산함. 건조대, 소파, 바닥, 사람 머리 위에 걸쳐짐. 가만히 있으면 계산을 멈춤
public class Cheon
{
    public readonly int nu, nv; public readonly float lu, lv, du, dv; public readonly Vector3[] p, q; readonly float[] inv; public readonly List<(Vector3 c, Vector3 h, float grip)> box = new List<(Vector3, Vector3, float)>(); public readonly List<(Vector3 a, float r)> ball = new List<(Vector3, float)>(); public float still; const float Skin = .020f;
    readonly int[] ca, cb; readonly float[] cl, ck; readonly Mesh mesh = new Mesh { name = "이불" }; readonly int mu, mv; readonly Vector3[] fine, nor, vert, nrm; readonly float[] puff; public readonly GameObject go;
    public int At(int i, int j) => i * nv + j;
    public Cheon(int nu, int nv, float lu, float lv, Material m)
    {
        this.nu = nu; this.nv = nv; this.lu = lu; this.lv = lv; du = lu / (nu - 1); dv = lv / (nv - 1); p = new Vector3[nu * nv]; q = new Vector3[nu * nv]; inv = new float[nu * nv]; for (int i = 0; i < inv.Length; i++) inv[i] = 1; var a = new List<int>(); var b = new List<int>(); var l = new List<float>(); var k = new List<float>();
        void C(int i, int j, int i2, int j2, float s) { if (i2 < 0 || j2 < 0 || i2 >= nu || j2 >= nv) return; a.Add(At(i, j)); b.Add(At(i2, j2)); l.Add(new Vector2((i2 - i) * du, (j2 - j) * dv).magnitude); k.Add(s); }
        for (int i = 0; i < nu; i++) for (int j = 0; j < nv; j++) { C(i, j, i + 1, j, 1); C(i, j, i, j + 1, 1); C(i, j, i + 1, j + 1, .45f); C(i, j, i + 1, j - 1, .45f); C(i, j, i + 2, j, .22f); C(i, j, i, j + 2, .22f); } ca = a.ToArray(); cb = b.ToArray(); cl = l.ToArray(); ck = k.ToArray();
        mu = nu * 2 - 1; mv = nv * 2 - 1; int n = mu * mv; fine = new Vector3[n]; nor = new Vector3[n]; puff = new float[n]; int rim = 2 * (mu + mv) - 4; vert = new Vector3[n * 2 + rim * 2]; nrm = new Vector3[vert.Length]; var uv = new Vector2[vert.Length]; var tr = new List<int>();
        for (int i = 0; i < mu; i++) for (int j = 0; j < mv; j++) { int g = i * mv + j; float x = i / (mu - 1f), y = j / (mv - 1f); var w = new Vector2((y - .5f) * lv / lu + .5f, x); uv[n + g] = new Vector2(.002f + w.x * .496f, .502f + w.y * .496f); uv[g] = new Vector2(.502f + w.x * .496f, .502f + w.y * .496f); float Q(float z) => Mathf.Pow(Mathf.Abs(Mathf.Sin(z * 8 * Mathf.PI)), .55f); puff[g] = .30f + .70f * Q(w.x) * Q(w.y); if (i < mu - 1 && j < mv - 1) { int A = g, B = g + 1, D = g + mv, E = g + mv + 1; tr.AddRange(new[] { A, B, D, B, E, D, n + A, n + D, n + B, n + B, n + D, n + E }); } }
        edge = new int[rim]; int z0 = 0; for (int j = 0; j < mv - 1; j++) edge[z0++] = j; for (int i = 0; i < mu - 1; i++) edge[z0++] = i * mv + mv - 1; for (int j = mv - 1; j > 0; j--) edge[z0++] = (mu - 1) * mv + j; for (int i = mu - 1; i > 0; i--) edge[z0++] = i * mv; for (int i = 0; i < rim; i++) { int A = n * 2 + i * 2, B = n * 2 + (i + 1) % rim * 2; uv[A] = uv[edge[i]]; uv[A + 1] = uv[n + edge[i]]; tr.AddRange(new[] { A, A + 1, B, B, A + 1, B + 1 }); }
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; mesh.vertices = vert; mesh.uv = uv; mesh.triangles = tr.ToArray(); mesh.MarkDynamic(); go = new GameObject("솜이불"); go.AddComponent<MeshFilter>().sharedMesh = mesh; go.AddComponent<MeshRenderer>().sharedMaterial = m;
    }
    readonly int[] edge; public void Pin(int i, Vector3 at) { inv[i] = 0; p[i] = q[i] = at; } public void Free() { for (int i = 0; i < inv.Length; i++) inv[i] = 1; still = 0; }

    public void Step(float dt, int sub = 2)
    {
        float h = Mathf.Min(dt, .034f) / sub, most = 0; if (h <= 0) return; var g = Vector3.down * 7.6f * h * h; float keep = Mathf.Exp(-1.9f * h); for (int s = 0; s < sub; s++)
        {
            for (int i = 0; i < p.Length; i++) { if (inv[i] == 0) continue; var v = (p[i] - q[i]) * keep; float m = v.magnitude; if (m > .11f) v *= .11f / m; q[i] = p[i]; p[i] += v + g; }
            for (int c = 0; c < 6; c++) { for (int i = 0; i < ca.Length; i++) { int a = ca[i], b = cb[i]; float wa = inv[a], wb = inv[b], w = wa + wb; if (w == 0) continue; float x = p[b].x - p[a].x, y = p[b].y - p[a].y, z = p[b].z - p[a].z, m = Mathf.Sqrt(x * x + y * y + z * z); if (m < 1e-6f) continue; float k = (m - cl[i]) / m / w * ck[i]; if (ck[i] < .3f && m > cl[i]) continue; float ka = k * wa, kb = k * wb; p[a].x += x * ka; p[a].y += y * ka; p[a].z += z * ka; p[b].x -= x * kb; p[b].y -= y * kb; p[b].z -= z * kb; } if (c % 2 == 1) Hit(); }
        }
        for (int i = 0; i < p.Length; i += 7) most = Mathf.Max(most, (p[i] - q[i]).sqrMagnitude); still = most < 1.6e-7f ? still + dt : 0;
    }
    // 부딪힘. 상자는 제일 가까운 면으로 밀어내고, 닿은 데는 덜 미끄러짐
    void Hit()
    {
        for (int i = 0; i < p.Length; i++)
        {
            if (inv[i] == 0) continue; var a = p[i]; if (a.y < Skin) { a.y = Skin; Rub(ref a, i, .55f, Vector3.up); }
            for (int b = 0; b < box.Count; b++)
            {
                var (c, h, grip) = box[b]; float x = a.x - c.x, y = a.y - c.y, z = a.z - c.z, hx = h.x + Skin - Mathf.Abs(x), hy = h.y + Skin - Mathf.Abs(y), hz = h.z + Skin - Mathf.Abs(z); if (hx <= 0 || hy <= 0 || hz <= 0) continue; Vector3 n; if (y > 0 && hy < hx + .03f && hy < hz + .03f) { a.y += hy; n = Vector3.up; } else if (hx < hz) { a.x += x > 0 ? hx : -hx; n = Vector3.right; } else { a.z += z > 0 ? hz : -hz; n = Vector3.forward; } Rub(ref a, i, grip, n);
            }
            for (int b = 0; b < ball.Count; b++) { var (c, r) = ball[b]; var e = a - c; float m = e.magnitude; if (m < r + Skin && m > 1e-4f) { a = c + e * ((r + Skin) / m); Rub(ref a, i, .2f, e / m); } } p[i] = a;
        }
    }
    void Rub(ref Vector3 a, int i, float k, Vector3 n) { var v = a - q[i]; v -= n * Vector3.Dot(v, n); a -= v * k; q[i] = a - (a - q[i] - n * Vector3.Dot(a - q[i], n)); }

    // 그리기. 점 사이를 부드럽게 채우고 누빈 만큼 부풀림
    static Vector3 Mid(Vector3 a, Vector3 b, Vector3 c, Vector3 d) => (b + c) * .5625f - (a + d) * .0625f;
    public void Draw()
    {
        for (int i = 0; i < nu; i++) for (int j = 0; j < nv; j++) { fine[i * 2 * mv + j * 2] = p[At(i, j)]; if (j < nv - 1) fine[i * 2 * mv + j * 2 + 1] = Mid(p[At(i, Mathf.Max(0, j - 1))], p[At(i, j)], p[At(i, j + 1)], p[At(i, Mathf.Min(nv - 1, j + 2))]); } for (int i = 0; i < nu - 1; i++) for (int j = 0; j < mv; j++) fine[(i * 2 + 1) * mv + j] = Mid(fine[Mathf.Max(0, i - 1) * 2 * mv + j], fine[i * 2 * mv + j], fine[(i + 1) * 2 * mv + j], fine[Mathf.Min(nu - 1, i + 2) * 2 * mv + j]);
        int n = mu * mv; for (int i = 0; i < mu; i++) for (int j = 0; j < mv; j++) { var a = fine[Mathf.Min(mu - 1, i + 1) * mv + j] - fine[Mathf.Max(0, i - 1) * mv + j]; var b = fine[i * mv + Mathf.Min(mv - 1, j + 1)] - fine[i * mv + Mathf.Max(0, j - 1)]; var c = Vector3.Cross(b, a).normalized; nor[i * mv + j] = c; }
        for (int g = 0; g < n; g++) { vert[g] = fine[g] + nor[g] * (.009f * puff[g]); vert[n + g] = fine[g] - nor[g] * (.017f * puff[g]); }
        // 부풀린 다음 겉이랑 속의 방향을 다시 잼
        for (int i = 0; i < mu; i++) for (int j = 0; j < mv; j++) { int g = i * mv + j, i1 = Mathf.Min(mu - 1, i + 1) * mv + j, i0 = Mathf.Max(0, i - 1) * mv + j, j1 = i * mv + Mathf.Min(mv - 1, j + 1), j0 = i * mv + Mathf.Max(0, j - 1); nrm[g] = Vector3.Cross(vert[j1] - vert[j0], vert[i1] - vert[i0]).normalized; nrm[n + g] = Vector3.Cross(vert[n + i1] - vert[n + i0], vert[n + j1] - vert[n + j0]).normalized; }
        for (int i = 0; i < edge.Length; i++) { int A = n * 2 + i * 2; vert[A] = vert[edge[i]]; vert[A + 1] = vert[n + edge[i]]; var o = fine[edge[i]] - fine[n / 2]; var d = (fine[edge[(i + 1) % edge.Length]] - fine[edge[(i + edge.Length - 1) % edge.Length]]); var s = Vector3.Cross(d, nor[edge[i]]).normalized; if (Vector3.Dot(s, o) < 0) s = -s; nrm[A] = nrm[A + 1] = s; }
        mesh.vertices = vert; mesh.normals = nrm; mesh.RecalculateBounds();
    }
    // 어떤 자리 바로 위에 이불이 얼마나 높이 있나
    public float Roof(Vector3 at) { float best = 9, y = -1; for (int i = 0; i < p.Length; i++) { float d = (p[i].x - at.x) * (p[i].x - at.x) + (p[i].z - at.z) * (p[i].z - at.z); if (d < best) { best = d; y = p[i].y; } } return best < .02f ? y : -1; }
}
