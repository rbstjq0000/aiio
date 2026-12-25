using UnityEngine;

// 종이비행기가 나는 계산. 뜨는 힘, 버티는 힘, 코가 들리고 숙는 것, 기울어 도는 것까지. 화면이랑 상관없음(미터, 초)
// x가 던지는 쪽, y 위, z 옆(왼쪽이 +). 뒷날개를 많이 세우면 천천히 뜨고, 세게 던지면 치솟다 떨어짐. 눕히면 세게 던져야 뜸
public class BiRule
{
    public class Kind { public string name, tip; public float S, lift, stall, cd, k, bias, wob; }
    public static readonly Kind[] Kinds = {
        new Kind { name = "뾰족 비행기", tip = "세게 던질 때", S = .0165f, lift = 2.0f, stall = .50f, cd = .034f, k = .34f, bias = -.012f, wob = .55f },
        new Kind { name = "배꼽 비행기", tip = "골고루", S = .0215f, lift = 2.3f, stall = .42f, cd = .040f, k = .29f, bias = .004f, wob = .80f },
        new Kind { name = "넓적 비행기", tip = "살살 던질 때", S = .0290f, lift = 2.7f, stall = .40f, cd = .036f, k = .170f, bias = .010f, wob = 1.25f } };
    public const float M = .0045f, Dt = 1f / 240, Pace = .55f; public const int Trims = 5;
    public Vector3 p, v, f, u; public Vector2 wind; public Kind kind = Kinds[0]; public int trim = 2; public float asym, age; public bool live, down; float pr, yr, rr; public float roll => Mathf.Asin(Mathf.Clamp(Vector3.Dot(Side, Vector3.up), -1, 1)); Vector3 Side => Vector3.Cross(u, f);
    public static float Alpha(Kind k, int trim) => .045f + .033f * trim + k.bias;
    public void Throw(Vector3 at, float speed, float yaw, float up, float bank) { p = at; f = new Vector3(Mathf.Cos(yaw) * Mathf.Cos(up), Mathf.Sin(up), Mathf.Sin(yaw) * Mathf.Cos(up)); v = f * speed; u = (Vector3.up - f * f.y).normalized; Turn(ref u, f, bank); pr = yr = rr = age = 0; live = true; down = false; }
    static void Turn(ref Vector3 a, Vector3 n, float r) { float c = Mathf.Cos(r), s = Mathf.Sin(r); a = a * c + Vector3.Cross(n, a) * s + n * (Vector3.Dot(n, a) * (1 - c)); }
    public void Step(float dt)
    {
        if (!live) return; age += dt; var s = Side; var w = v - new Vector3(wind.x, 0, wind.y); float V = Mathf.Max(.2f, w.magnitude); var h = w / V; float c = Vector3.Dot(h, f), al = Mathf.Atan2(-Vector3.Dot(h, u), c), be = Mathf.Asin(Mathf.Clamp(Vector3.Dot(h, s), -1, 1)), q = .6f * V * V * kind.S;
        float r = al / kind.stall, cl = kind.lift * al / (1 + r * r * r * r), cd = kind.cd + kind.k * cl * cl + 1.2f * Mathf.Sin(al) * Mathf.Sin(al) * Mathf.Clamp01(Mathf.Abs(r) - .7f), l = (u - h * Vector3.Dot(u, h)).magnitude; var L = l > .01f ? (u - h * Vector3.Dot(u, h)) / l : u;
        v += (Vector3.down * 9.81f + (L * cl - h * cd - s * (be * .9f)) * (q / M)) * dt; p += v * dt;
        // 코는 바람을 맞는 쪽으로 돌아가려 하고, 뒷날개만큼 살짝 들림
        const float C = .16f, I = 1.7e-5f; float k = q * C / I, d = .6f * V * kind.S * C * C / I; pr += (k * .22f * (Alpha(kind, trim) - al) - d * .75f * pr) * dt; yr += (k * .10f * be - d * .45f * yr) * dt; rr += (k * (.0085f * asym * kind.wob + .034f * be) - d * .55f * rr) * dt;
        var ax = s * -pr + u * yr + f * rr; float a = ax.magnitude; if (a > 1e-4f) { ax /= a; Turn(ref f, ax, a * dt); Turn(ref u, ax, a * dt); } f.Normalize(); u = (u - f * Vector3.Dot(u, f)).normalized;
        if (p.y < .025f) { p.y = .025f; if (v.y < 0) v.y = v.y < -.8f ? -v.y * .15f : 0; float g = Mathf.Sqrt(v.x * v.x + v.z * v.z), n = Mathf.Max(0, g - 9 * dt); if (g > 1e-3f) { v.x *= n / g; v.z *= n / g; } f = Vector3.Lerp(f, new Vector3(f.x, 0, f.z).normalized, 14 * dt).normalized; u = Vector3.Lerp(u, Vector3.up, 14 * dt); u = (u - f * Vector3.Dot(u, f)).normalized; pr = yr = rr = 0; if (n < .02f) { v = Vector3.zero; live = false; down = true; } }
        if (age > 14) { live = false; down = true; }
    }
    public float Far => new Vector2(p.x, p.z).magnitude; public static int Steps(float far) => Mathf.FloorToInt(far / Pace);
    public static float Fly(Kind k, int trim, float speed, Vector2 wind, float asym, float yaw = 0, float up = .10f, float bank = 0) { var r = new BiRule { kind = k, trim = trim, wind = wind, asym = asym }; r.Throw(new Vector3(.15f, 1.15f, 0), speed, yaw, up, bank); while (r.live) r.Step(1f / 120); return Mathf.Min(r.Far, 21); }
    // 이 비행기랑 바람에 제일 멀리 가는 뒷날개랑 빠르기
    public static (int trim, float speed, float far) Best(Kind k, Vector2 wind, int only = -1) { (int, float, float) b = (2, 6, 0); for (int t = 0; t < Trims; t++) if (only < 0 || only == t) for (float s = 3; s < 11.1f; s += .5f) { float d = Fly(k, t, s, wind, 0); if (d > b.Item3) b = (t, s, d); } return b; }
}
