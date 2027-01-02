using UnityEngine;

// 큰 스티로폼 비행기(물건 51)가 나는 셈. GongPan이 1초에 120번 부르고, 벽이나 사람에 부딪히는 것은 거기서 함
// 날개 80센티에 30그램 남짓. 손으로 살짝 밀어 던지면 걷는 것보다 조금 빠르게 미끄러짐
// el 뒷날개(-2 숙임 ~ 2 들림). 들면 천천히 뜨고 세게 던지면 한 바퀴 돎. 숙이면 빠르게 내리꽂음
// ru 뒷날개 비틀기(-2 왼쪽 ~ 2 오른쪽). 그쪽으로 기울어 돌다가 던진 데로 돌아옴
public static class BiMom
{
    const float K = 1.15f;      // 빠르기의 제곱에 곱하면 날개가 받는 힘(무게로 나눈 것)
    // 스티로폼 날개는 세게 던지면 휘어서 덜 뜸. 그래서 그냥 던지면 치솟았다 떨어지지 않고 멀리 미끄러짐. 뒷날개를 들수록 덜 봐줌. deo는 내리꽂힐 때랑 기울었을 때 더 떠야 하는 만큼
    public static float Alpha(float el, float V, float deo) { float a = .135f + .050f * el, n = el <= 0 ? 1.06f + .10f * el : el < 1 ? Mathf.Lerp(1.06f, 1.75f, el) : Mathf.Lerp(1.75f, 9, el - 1); n += deo; return Mathf.Min(a, n * 9.81f / (K * V * V * 4.3f)); }
    public static void Step(ref Vector3 v, Quaternion q, ref Vector3 w, float el, float ru, float h)
    {
        float V = v.magnitude; if (V < .4f) return; Vector3 f = q * Vector3.forward, u = q * Vector3.up, r = q * Vector3.right, hv = v / V; float al = Mathf.Atan2(-Vector3.Dot(hv, u), Vector3.Dot(hv, f)), be = Mathf.Asin(Mathf.Clamp(Vector3.Dot(hv, r), -1, 1)), x = al / .36f, cl = 4.3f * al / (1 + x * x * x * x), s = Mathf.Sin(al), cd = .066f + .050f * cl * cl + 1.15f * s * s * Mathf.Clamp01(Mathf.Abs(x) - .8f), k = K * V * V;
        // 뜨는 힘은 바람에 직각으로, 버티는 힘은 거꾸로. 옆바람은 몸통이 받음
        var L = u - hv * Vector3.Dot(u, hv); float l = L.magnitude; if (l > .01f) L /= l; var a = L * (cl * k) - hv * (cd * k) - r * (.8f * be * k); v += Vector3.ClampMagnitude(a, 90) * h;
        // 코는 바람을 맞는 쪽으로 돌아가고 뒷날개만큼 들림. 기울기는 비튼 만큼만 기울었다가 도로 섬
        Vector3 P = -r, Y = u; float V2 = V * V, pr = Vector3.Dot(w, P), yr = Vector3.Dot(w, Y), rr = Vector3.Dot(w, f); float phi = Mathf.Asin(Mathf.Clamp(r.y, -1, 1)), pt = -ru * .50f; float deo = (1 / Mathf.Max(.45f, Mathf.Cos(phi)) - 1) * 1.1f + Mathf.Max(0, -v.y / V - .2f) * 2.6f, gil = l > .01f ? Mathf.Clamp(Vector3.Dot(a + Vector3.down * 9.81f, L) / V, -3, 14) : 0; float ap = Mathf.Clamp01(1 - Mathf.Abs(f.y) * .8f);
        pr += (V2 * 2.5f * (Alpha(el, V, deo) - al) - 2.3f * V * (pr - gil)) * h; yr += (V2 * 2.0f * be - 2.0f * V * yr) * h; rr += (V2 * .9f * (pt - phi) * ap - 1.9f * V * rr) * h; w = P * pr + Y * yr + f * rr;
    }
}
