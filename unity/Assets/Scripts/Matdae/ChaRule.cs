using UnityEngine;

// 승부차기 공. 축구공 하나를 진짜 단위로 굴림(미터, 초). 화면이랑 상관없음
// x는 차는 데서 골대 쪽, y 위, z 옆. 골대는 책가방 두 개라서 윗기둥이 없음
public class ChaRule
{
    public const float R = .105f, M = .37f, Goal = 5.0f, Half = 1.15f, Top = 1.35f, Bag = .15f, Dt = 1f / 480; const float Air = 1.2f * .0346f * .5f;
    public Vector3 p, v, w; public bool live, passed, bag; public float over, age; public int bounces; public float knock;      // over: 골대를 지날 때 옆 자리, knock: 방금 부딪힌 세기
    public void Put() { p = new Vector3(0, R, 0); v = w = Vector3.zero; live = passed = bag = false; age = over = 0; bounces = 0; }

    // 발이 공에 닿음. foot은 발에서 공으로 가는 쪽, fv는 발 빠르기. 가운데를 차면 곧게, 옆을 차면 휘어짐
    public void Kick(Vector2 foot, Vector2 fv, bool chip)
    {
        var d = fv.normalized; var n = foot.normalized; float off = d.x * n.y - d.y * n.x, s = Mathf.Max(3.2f, 20 * (1 - Mathf.Exp(-fv.magnitude / 8.5f))) * Mathf.Lerp(1, .72f, Mathf.Abs(off)); d = (d * .82f + n * .18f).normalized; float up = Mathf.Lerp(2, 13.5f, Mathf.InverseLerp(4, 16, s)) + (chip ? 11 : 0); up *= Mathf.Deg2Rad;
        v = new Vector3(d.x * Mathf.Cos(up), Mathf.Sin(up), d.y * Mathf.Cos(up)) * s; w = new Vector3(0, off * s * 5.5f, 0); live = true;
    }
    public void Step(float dt)
    {
        if (!live) return; age += dt; float s = v.magnitude; var a = Vector3.down * 9.81f; if (s > .01f) { a -= v * (s * Air * .22f / M); a += Vector3.Cross(w, v) * (Air * .22f * R / M * 2.2f); } if (p.y <= R + .002f && Mathf.Abs(v.y) < .25f) { a.y = 0; v.y = 0; var h = new Vector3(v.x, 0, v.z); a -= h.normalized * Mathf.Min(1.1f, h.magnitude / dt); } v += a * dt; w *= 1 - .25f * dt; var was = p; p += v * dt;
        if (p.y < R) { p.y = R; if (v.y < 0) { knock = Mathf.Max(knock, -v.y); if (v.y < -.3f) bounces++; v.y = v.y < -.5f ? -v.y * .52f : 0; v.x *= .93f; v.z = v.z * .93f + w.y * R * .10f; w *= .8f; } }
        // 책가방
        foreach (int k in new[] { -1, 1 }) { var c = new Vector3(Goal, 0, k * (Half + Bag)); var q = new Vector3(Mathf.Clamp(p.x, c.x - .10f, c.x + .10f), Mathf.Clamp(p.y, 0, .36f), Mathf.Clamp(p.z, c.z - Bag, c.z + Bag)); var o = p - q; float l = o.magnitude; if (l < R && l > 1e-5f) { o /= l; p = q + o * R; float vn = Vector3.Dot(v, o); if (vn < 0) { v -= o * vn * 1.35f; bag = true; knock = Mathf.Max(knock, -vn); } } }
        if (!passed && was.x < Goal && p.x >= Goal) { passed = true; over = p.z; height = p.y; }
    }
    public float height;
    // 동그란 것(손, 몸)이 막음
    public bool Hit(Vector3 c, float r, Vector3 cv, float bounce) { var o = p - c; float l = o.magnitude; if (l > r + R || l < 1e-5f) return false; o /= l; p = c + o * (r + R); float vn = Vector3.Dot(v - cv, o); if (vn >= 0) return false; v -= o * vn * (1 + bounce); w *= .5f; knock = Mathf.Max(knock, -vn); return true; }
    // 골대 앞을 언제 어디로 지나나
    public bool Guess(float x, out float t, out Vector3 at) { var r = new ChaRule { p = p, v = v, w = w, live = true }; for (t = 0; t < 2.5f; t += 1f / 120) { if (r.p.x >= x) { at = r.p; return true; } r.Step(1f / 120); } at = r.p; return false; }
    // 0 노골, 1 골, 2 애매하게 높음
    public int Call() => !passed || Mathf.Abs(over) > Half + .02f ? 0 : height < Top - .12f ? 1 : height < Top + .14f ? 2 : 0;
}
