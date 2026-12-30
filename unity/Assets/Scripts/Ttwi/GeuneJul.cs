using UnityEngine;

// 그네 줄. 꼬면 두 줄이 서로 감기고 앉는 데가 조금 올라감. 앉은 애가 머리 옆까지는 손으로 벌려 잡고 있어서 거기부터 위로만 감김. 그네 모양(geune)의 꼭짓점을 직접 옮김
public class GeuneJul
{
    public const float W = .225f, Low = .60f, Len = 1.79f, Bot = -1.84f, Rc = .013f; const int N = 56;      // 매단 데에서 줄까지, 벌려 잡은 높이, 줄 길이, 앉는 데 끝, 감긴 데 굵기
    readonly Mesh m; readonly Matrix4x4 to, back; readonly Vector3[] v, n, w, k; readonly float[] h; readonly sbyte[] side; readonly Vector3[] c = new Vector3[N + 2]; float was;

    // 꼬인 만큼 올라간 높이
    public static float Up(float tw) { float a = Mathf.Abs(tw), s = Mathf.Sin(Mathf.Min(a, Mathf.PI) * .5f); return .065f * s * s + Mathf.Max(0, a - Mathf.PI) * .0041f; }
    static Vector3 Dol(float a, float r) => new Vector3(Mathf.Cos(a) * r, 0, -Mathf.Sin(a) * r);
    // 줄 가운데 자리. 매단 데가 원점, x가 옆, z가 앞. side는 어느 줄(+x면 1), hh는 앉는 데에서 잰 높이. a에는 고리가 돈 각도
    public static Vector3 At(float tw, float side, float hh, out float a)
    {
        float up = Up(tw), t = Mathf.Abs(tw), s = Mathf.Sign(tw); a = tw; if (hh <= Low) return Dol(tw, side * W) + Vector3.up * (Bot + up + hh);
        float q = (hh - Low) / (Len - Low); var y = Vector3.up * (Bot + up + Low + (hh - Low) * (Len - Low - up) / (Len - Low)); if (t <= Mathf.PI) { a = tw * (1 - q); return Vector3.Lerp(Dol(tw, side * W), Dol(0, side * W), q) + y; }
        float l = Mathf.Min(.72f, (t - Mathf.PI) / 6.2832f * .13f / (Len - Low)), q1 = .5f - l / 2, q2 = .5f + l / 2, h = Mathf.PI / 2;
        if (q < q1) { a = tw - s * h * q / q1; return Vector3.Lerp(Dol(tw, side * W), Dol(tw - s * h, side * Rc), q / q1) + y; }
        if (q < q2) { a = tw - s * h - s * (t - Mathf.PI) * (q - q1) / (q2 - q1); return Dol(a, side * Rc) + y; }
        a = s * h * (1 - q) / (1 - q2); return Vector3.Lerp(Dol(s * h, side * Rc), Dol(0, side * W), (q - q2) / (1 - q2)) + y;
    }

    public GeuneJul(Transform t)
    {
        var f = t.GetComponentInChildren<MeshFilter>(); if (!f || !f.sharedMesh || !f.sharedMesh.isReadable) return; to = t.worldToLocalMatrix * f.transform.localToWorldMatrix; back = to.inverse; m = Object.Instantiate(f.sharedMesh); m.MarkDynamic(); f.sharedMesh = m; v = m.vertices; n = m.normals; w = new Vector3[v.Length]; k = new Vector3[v.Length]; h = new float[v.Length]; side = new sbyte[v.Length];
        for (int i = 0; i < v.Length; i++) { v[i] = to.MultiplyPoint3x4(v[i]); n[i] = to.MultiplyVector(n[i]); h[i] = v[i].y - Bot; side[i] = (sbyte)(Mathf.Abs(v[i].x) > .19f && h[i] > .035f ? v[i].x > 0 ? 1 : -1 : 0); }
    }
    public void Go(float tw)
    {
        if (m == null || Mathf.Abs(tw - was) < .002f) return; was = tw; float up = Up(tw), cs = Mathf.Cos(tw), sn = Mathf.Sin(tw); for (int i = 0; i <= N; i++) { var q = At(tw, 1, Len * i / N, out float a); c[i] = new Vector3(q.x, a, q.z); } c[N + 1] = c[N];
        for (int i = 0; i < v.Length; i++)
        {
            var p = v[i]; var o = n[i]; if (side[i] == 0) { w[i] = back.MultiplyPoint3x4(new Vector3(p.x * cs + p.z * sn, p.y + up, -p.x * sn + p.z * cs)); k[i] = back.MultiplyVector(new Vector3(o.x * cs + o.z * sn, o.y, -o.x * sn + o.z * cs)); continue; }
            float u = Mathf.Clamp(h[i] / Len, 0, 1) * N, s = side[i]; int j = (int)u; u -= j; float cx = (c[j].x + (c[j + 1].x - c[j].x) * u) * s, cz = (c[j].z + (c[j + 1].z - c[j].z) * u) * s, a = c[j].y + (c[j + 1].y - c[j].y) * u, ca = Mathf.Cos(a), sa = Mathf.Sin(a), x = p.x - s * W; float hh = h[i], y = hh <= Low ? Bot + up + hh : Bot + up + Low + (hh - Low) * (Len - Low - up) / (Len - Low);
            w[i] = back.MultiplyPoint3x4(new Vector3(cx + x * ca + p.z * sa, y, cz - x * sa + p.z * ca)); k[i] = back.MultiplyVector(new Vector3(o.x * ca + o.z * sa, o.y, -o.x * sa + o.z * ca));
        }
        m.vertices = w; m.normals = k;
    }
}
