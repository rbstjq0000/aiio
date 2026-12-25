using System.Collections.Generic;
using UnityEngine;

// 청룡 몸. 정해 준 길을 따라 몸이 흘러감. 휘는 건 Holo.shader가 하고 여기서는 뼈대 점 96개만 넣음. 연출은 Sasin.cs
public class Yong : MonoBehaviour
{
    const int N = 96; const float Long = 1.80f, Thin = .16f;      // 목까지 길이(모델), 팽이 앞에서 가늘어지는 거리
    readonly Vector4[] p = new Vector4[N], f = new Vector4[N], u = new Vector4[N]; readonly List<Vector3> P = new List<Vector3>(), F = new List<Vector3>(), U = new List<Vector3>(); readonly List<float> S = new List<float>(); float sign, end;
    [System.NonSerialized] public Renderer body; [System.NonSerialized] public float now, jaw, sway = 1, clock; public Vector3 Head { get; private set; } public Vector3 Mouth { get; private set; } public float Stop { get; private set; }      // 여기까지 가면 버티는 자리

    public static Yong Make(Transform stage, Mesh mesh, Material[] mats, float size)
    {
        var y = new GameObject("청룡").AddComponent<Yong>(); y.transform.SetParent(stage, false); y.transform.localScale = Vector3.one * size; y.sign = Mathf.Sign(mesh.bounds.center.x); y.body = Sasin.Skin(y.gameObject, mesh, mats, 1); y.body.localBounds = new Bounds(Vector3.zero, Vector3.one * 9); y.body.enabled = false; return y;
    }

    // c는 판 기준 자리들, 첫 자리가 팽이. hold번째에서 머리가 똑바로 섬(up이 위쪽)
    public void Path(List<Vector3> c, int hold, Vector3 up)
    {
        float K = transform.localScale.x; P.Clear(); F.Clear(); U.Clear(); S.Clear(); const int M = 24; int mid = 0; float s = 0; for (int i = 0; i < c.Count - 1; i++) for (int k = 0; k < M; k++) { if (i == hold && k == 0) mid = P.Count; Vector3 a = c[Mathf.Max(0, i - 1)], b = c[i], d = c[i + 1], e = c[Mathf.Min(c.Count - 1, i + 2)]; float t = k / (float)M; var q = .5f * (2 * b + (d - a) * t + (2 * a - 5 * b + 4 * d - e) * t * t + (3 * b - a - 3 * d + e) * t * t * t) / K; if (P.Count > 0) s += (q - P[P.Count - 1]).magnitude; P.Add(q); S.Add(s); }
        int n = P.Count; end = s; Stop = S[mid]; for (int i = 0; i < n; i++) { F.Add((P[Mathf.Min(n - 1, i + 1)] - P[Mathf.Max(0, i - 1)]).normalized); U.Add(Vector3.zero); }
        U[mid] = Vector3.ProjectOnPlane(up, F[mid]).normalized; for (int i = mid + 1; i < n; i++) U[i] = Vector3.ProjectOnPlane(Quaternion.FromToRotation(F[i - 1], F[i]) * U[i - 1], F[i]).normalized; for (int i = mid - 1; i >= 0; i--) U[i] = Vector3.ProjectOnPlane(Quaternion.FromToRotation(F[i + 1], F[i]) * U[i + 1], F[i]).normalized;
    }
    void At(float s, out Vector3 a, out Vector3 b, out Vector3 c) { s = Mathf.Clamp(s, 0, end); int lo = 0, hi = S.Count - 1; while (hi - lo > 1) { int m = (lo + hi) / 2; if (S[m] > s) hi = m; else lo = m; } float t = Mathf.InverseLerp(S[lo], S[hi], s); a = Vector3.Lerp(P[lo], P[hi], t); b = Vector3.Slerp(F[lo], F[hi], t); c = Vector3.Slerp(U[lo], U[hi], t); }

    // 보는 쪽 눈 자리
    public Vector3 Eye(Vector3 from) { Vector3 h = p[N - 1], a = f[N - 1], b = u[N - 1], r = Vector3.Cross(b, a), q = transform.TransformPoint(h + a * .140f + b * .055f); float s = Vector3.Dot(from - q, transform.TransformDirection(r)) > 0 ? 1 : -1; return transform.TransformPoint(h + a * .140f + b * .055f + r * s * .062f); }
    public void Lay()
    {
        for (int i = 0; i < N; i++)
        {
            float s = now - Long * (1 - i / (N - 1f)); At(s, out var a, out var b, out var c); float w = Mathf.SmoothStep(0, 1, s / Thin), k = w * sway * Mathf.Clamp01((now - s) * 3 + .2f); a += Vector3.Cross(c, b) * (Mathf.Sin(s * 5.2f - clock * 6) * .030f * k) + c * (Mathf.Cos(s * 4.1f - clock * 4.6f) * .022f * k);
            p[i] = new Vector4(a.x, a.y, a.z, w); f[i] = b; u[i] = c;
        }
        Shader.SetGlobalVectorArray("_P", p); Shader.SetGlobalVectorArray("_F", f); Shader.SetGlobalVectorArray("_U", u); Shader.SetGlobalVector("_Body", new Vector4(sign, Long, jaw * Mathf.Deg2Rad, 0)); var h = (Vector3)p[N - 1]; Head = transform.TransformPoint(h + (Vector3)f[N - 1] * .12f); Mouth = transform.TransformPoint(h + (Vector3)f[N - 1] * .30f - (Vector3)u[N - 1] * .03f);
    }
}
