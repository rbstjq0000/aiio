using System; using UnityEngine;
class Lab
{
    static void Main()
    {
        foreach (float ru in new[] { 0f, 1, 2 }) foreach (float el in new[] { -2f, -1, 0, 1, 2 }) foreach (float sp in new[] { 8.8f }) foreach (float up in new[] { 5f, 11.5f })
        {
            if (ru > 0 && false) continue; float a = up * Mathf.Deg2Rad; var d = new Vector3(0, Mathf.Sin(a), Mathf.Cos(a)); var v = d * sp; var q = Look(d, Vector3.up); var w = Vector3.zero; var p = new Vector3(0, 1.15f, 0); float t = 0, top = 1.15f, far = 0, near = 99, h = 1 / 120f, pit = 0, loop = 0, mv = 0; bool inv = false; int loops = 0; float path = 0;
            while (p.y > .05f && t < 20) { v += Vector3.down * 9.81f * h; BiMom.Step(ref v, q, ref w, el, ru, h); p += v * h; path += v.magnitude * h; float m = w.magnitude; if (m > 1e-5f) { float an = m * h / 2; var ax = w / m * (float)Math.Sin(an); q = Norm(Mul(new Quaternion(ax.x, ax.y, ax.z, (float)Math.Cos(an)), q)); } t += h; if (p.y > top) top = p.y; float g = new Vector2(p.x, p.z).magnitude; if (g > far) far = g; if (t > 1 && g < near) near = g; bool i = (q * Vector3.up).y < -.3f; if (i && !inv) loops++; inv = i; mv = v.magnitude; }
            Console.WriteLine($"비틀기 {ru} 꼬리 {el,2} 던짐 {sp:0.0} 위 {up,2} | {t:0.0}초 높이 {top:0.0} 제일 멀리 {far:0.0} 떨어진 데 {new Vector2(p.x, p.z).magnitude:0.0} (옆 {p.x:0.0}) 공중제비 {loops} 길 {path:0.0} 끝 빠르기 {mv:0.0} 내려감 {-v.y:0.0}");
        }
    }
    static Quaternion Mul(Quaternion a, Quaternion b) => a * b;
    static Quaternion Norm(Quaternion q) { float m = (float)Math.Sqrt(q.x * q.x + q.y * q.y + q.z * q.z + q.w * q.w); return new Quaternion(q.x / m, q.y / m, q.z / m, q.w / m); }
    static Quaternion Look(Vector3 d, Vector3 up) { float a = (float)Math.Asin(d.y); return new Quaternion((float)Math.Sin(-a / 2), 0, 0, (float)Math.Cos(a / 2)); }
}
