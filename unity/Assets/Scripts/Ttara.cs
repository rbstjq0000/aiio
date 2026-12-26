using System.Collections.Generic;
using UnityEngine;

// 마우스에 묶인 손. 놀이마다 숫자를 따로 정하지 않고 여기 것을 같이 씀
//  ① 빈손은 화면에서 마우스가 간 만큼 그대로 감. 늦게 따라오게 다듬지 않음 (On)
//  ② 뭐가 걸리면 마우스를 똑같이 움직여도 손이 덜 감. 그게 무게로 느껴짐. 풀리면 모자란 만큼 툭 튕겨 나감 (Jjon)
//  ③ 휙은 빠르기로만 가림. 1초에 화면 높이의 두 배 반을 가는 빠르기부터 휙이고, 그냥 옮기는 건 절대 휙으로 안 침 (Hwik)
//  ④ 세기는 마우스가 아니라 화면 속 손이 물건에 닿는 순간의 빠르기로
public static class Ttara
{
    public const float Px = .00040f;      // Pad.Stroke가 주는 값에서 마우스 한 칸
    // at에 있는 손이 면(n)을 따라 얼마나 가야 화면에서 마우스 간 만큼인지. d는 Pad.Stroke나 Pad.Aim
    public static Vector3 On(Vector3 eye, Quaternion look, float fov, Vector3 at, Vector3 n, Vector2 d, float gain = 1)
    {
        if (d == Vector2.zero) return Vector3.zero; var v = Quaternion.Inverse(look) * (at - eye); float z = Mathf.Max(.15f, v.z), k = 2 * Mathf.Tan(fov * .5f * Mathf.Deg2Rad) / 1080 / Px * gain; var flat = look * new Vector3(d.x, d.y, 0) * (k * z); var ray = look * new Vector3(v.x / z + d.x * k, v.y / z + d.y * k, 1);
        float a = Vector3.Dot(at - eye, n), b = Vector3.Dot(ray, n); if (Mathf.Abs(b) < .16f * ray.magnitude || a * b <= 0) return Vector3.ProjectOnPlane(flat, n); return Vector3.ClampMagnitude(eye + ray * (a / b) - at, flat.magnitude * 2.4f);
    }
    // 서랍이나 뚜껑처럼 한쪽(dir)으로만 가는 것. 마우스가 화면에서 그쪽으로 간 만큼(m). 화면 안쪽으로 뻗어서 짧아 보이는 쪽은 너무 빨라지지 않게 막음
    public static float Along(Vector3 eye, Quaternion look, float fov, Vector3 at, Vector3 dir, Vector2 d, float gain = 1)
    {
        if (d == Vector2.zero) return 0; var q = Quaternion.Inverse(look); var v = q * (at - eye); var u = q * dir.normalized; float z = Mathf.Max(.15f, v.z), f = 1080 / (2 * Mathf.Tan(fov * .5f * Mathf.Deg2Rad)), full = f / z; var s = new Vector2(u.x - v.x / z * u.z, u.y - v.y / z * u.z) * full; float l = s.magnitude; if (l < 1e-3f) return 0; return Vector2.Dot(d / Px, s / l) / Mathf.Max(l, full * .5f) * gain;
    }
    public static Vector3 On(Camera c, Vector3 at, Vector3 n, Vector2 d, float gain = 1) => On(c.transform.position, c.transform.rotation, c.fieldOfView, at, n, d, gain);
}

// 쫀쫀함. 손에 걸린 힘(pull)만큼 손이 끌려가 있고, 힘이 풀리면 출렁이며 돌아옴. 마우스가 간 자리는 그대로 두고 어긋난 만큼(off)만 용수철로 움직여서, 빈손일 때는 하나도 안 늦음
public class Jjon
{
    public Vector3 off, v; public float hard, hz, damp, most; float peak;
    public Jjon(float hard = 40, float hz = 7.5f, float damp = .42f, float most = .10f) { this.hard = hard; this.hz = hz; this.damp = damp; this.most = most; }
    public float Strain => Mathf.Clamp01(off.magnitude / most);      // 얼마나 버티는 중인지 0~1. 떨림, 소리, 화면 당김에 씀
    public void Step(Vector3 pull, float dt)
    {
        var to = pull / hard; float m = to.magnitude; if (m > 1e-5f) to *= most * (1 - Mathf.Exp(-m / most)) / m;      // 많이 걸릴수록 더 뻣뻣하게
        float o = hz * 2 * Mathf.PI; int n = Mathf.Max(1, Mathf.CeilToInt(dt * o / .2f)); float h = dt / n; for (int i = 0; i < n; i++) { v += ((to - off) * o * o - 2 * damp * o * v) * h; off += v * h; } off = Vector3.ClampMagnitude(off, most * 1.5f);
    }
    public void Hit(Vector3 dv) => v += dv;      // 툭 걸리는 순간
    public void Clear() { off = v = Vector3.zero; }
    // 걸린 것에서 멀어지려고 할 때 손이 가는 몫. 1이면 그대로, 셀수록 0에 가까움
    public static float Heavy(float load) => 1 / (1 + Mathf.Max(0, load));
}

// 휙. dir 쪽으로 빠르게 움직였는지 봄. 걸리면 조금 더 지켜보다가(제일 빠른 순간까지) 세기를 정함
public class Hwik
{
    public const float Least = 1.04f, Full = 3.40f;      // 바탕화면 화살표로 치면 1초에 2,600칸부터 휙, 8,500칸이면 있는 힘껏. 그냥 옮길 때는 1,000~2,000칸
    public static float Speed(float power) => Mathf.Lerp(Least, Full, Mathf.Pow(Mathf.Clamp01(power), 1.25f));      // 그 세기가 나오는 마우스 빠르기. 두는 손이 씀
    readonly Queue<(float t, float dt, Vector2 d)> path = new Queue<(float, float, Vector2)>(); float left = -1, peak; Vector2 sum; public float power, side; public bool Going => left > 0;
    public void Clear() { path.Clear(); left = -1; peak = 0; sum = Vector2.zero; }
    // 매 화면 부름. 휙이 끝나면 true. power 0~1, side는 옆으로 비낀 만큼 -1~1
    public bool Step(Vector2 move, Vector2 dir, float dt)
    {
        float now = Real.Now; path.Enqueue((now, dt, move)); while (path.Count > 1 && now - path.Peek().t > .055f) path.Dequeue(); var s = Vector2.zero; float w = 0; foreach (var q in path) { s += q.d; w += q.dt; } float along = Vector2.Dot(s, dir), v = along / Mathf.Max(w, .025f), off = Vector2.Dot(s, new Vector2(dir.y, -dir.x));
        if (left < 0) { if (v < Least || along < .034f || along < Mathf.Abs(off) * .8f) return false; left = .050f; peak = v; sum = Vector2.zero; foreach (var q in path) sum += q.d; return false; }
        peak = Mathf.Max(peak, v); sum += move; left -= dt; if (left > 0 && v > peak * .7f) return false; power = Mathf.Pow(Mathf.InverseLerp(Least, Full, peak), .8f); float a = Mathf.Max(.001f, Vector2.Dot(sum, dir)); side = Mathf.Clamp(Vector2.Dot(sum, new Vector2(dir.y, -dir.x)) / a, -1, 1); Clear(); return true;
    }
}
