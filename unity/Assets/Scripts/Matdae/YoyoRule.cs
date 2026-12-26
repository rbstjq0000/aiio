using UnityEngine;

// 요요. 줄에 감겼다 풀렸다 하면서 도는 것만 계산함. 화면이랑 상관없음
// 자리는 던지는 사람 기준: x 앞, y 위, z 옆. 힘은 도는 시간(초)으로 셈
public class YoyoRule
{
    public enum At { Hand, Down, Sleep, Up, Dead } public const float Len = .56f, R = .034f, Dt = 1f / 480, Grav = 7.2f, Near = .045f;
    public At at = At.Hand; public Vector3 hand, p, v; public float L, vL, spin, turn, slept, rolled, round, missT = -1; public bool floor, loop; float ang0, lazy; Vector3 dir = Vector3.down; public int ends, falls; public bool Slack => at == At.Sleep && (p - hand).magnitude < Len * .97f;

    // 세기 0~1. up이면 앞으로 크게 던져서 한 바퀴 돌리기
    public void Throw(float pow, float side, bool up) { loop = up; at = At.Down; L = Near; vL = Mathf.Lerp(1.2f, 4.6f, pow); dir = up ? new Vector3(.96f, .28f, side * .2f).normalized : new Vector3(.05f, -1, side * .12f).normalized; p = hand + dir * L; v = dir * vL; slept = rolled = round = 0; floor = false; missT = -1; lazy = 0; spin = 0; ang0 = Angle; }
    float Angle => Mathf.Atan2(p.y - hand.y, p.x - hand.x) * Mathf.Rad2Deg;
    // 손을 탁 채기. 힘이 남아 있어야 감겨 올라옴
    public bool Tug(float pow) { if (at != At.Sleep || spin < Mathf.Lerp(.70f, .16f, pow)) return false; at = At.Up; L = Mathf.Min(L, (p - hand).magnitude); vL = 1.35f + .25f * Mathf.Min(spin, 5) + .8f * pow; floor = false; return true; }
    public float Eta => at == At.Up ? (L - Near) / Mathf.Max(.3f, vL) : 9;
    public bool Catch(float early) { if (at == At.Up && L < Near + vL * early || at == At.Hand) { at = At.Hand; v = Vector3.zero; return true; } return false; }

    public void Step(Vector3 h)
    {
        const float dt = Dt; var hv = (h - hand) / dt; hand = h; turn += (at == At.Hand ? 0 : at == At.Sleep ? 9 + spin * 9 : vL * 34) * (at == At.Up ? -1 : 1) * dt * Mathf.Rad2Deg; if (at == At.Hand) { p = h; return; }
        v.y -= Grav * dt; v *= 1 - .12f * dt; var q = p + v * dt; switch (at)
        {
            case At.Down: vL += Mathf.Max(0, -dir.y) * 1.6f * dt; L += vL * dt; if (L >= Len) { L = Len; ends++; spin = Mathf.Clamp((vL - .9f) * 1.75f, .2f, 6.5f); at = At.Sleep; if (loop) { var u = (q - h).normalized; v = new Vector3(-u.y, u.x, 0) * vL * 1.32f + hv * .2f; q = h + u * L; p = q - v * dt; ang0 = Angle; } } break;
            case At.Up: vL -= (.55f + Mathf.Max(0, -(p - h).normalized.y) * .5f) * dt; L -= Mathf.Max(.25f, vL) * dt; if (L <= Near) { L = Near; if (missT < 0) missT = 0; missT += dt; if (missT > .13f) { at = At.Down; falls++; vL = .5f; spin = 0; loop = false; } } break;
            case At.Sleep: slept += dt; float tilt = loop ? .25f : 0; spin -= (1 + tilt + (floor ? .55f : 0)) * dt; if (spin <= 0) { spin = 0; at = At.Dead; } break;
        }
        var d = q - h; float l = d.magnitude; if (l < 1e-5f) { d = Vector3.down; l = 1; } bool taut = at == At.Down || at == At.Up || l > L; if (taut) { q = h + d / l * L; dir = d / l; }
        bool was = floor; floor = false; if (q.y < R) { q.y = R; floor = true; if (at == At.Sleep && !loop) { float want = .95f, vx = Mathf.MoveTowards((q.x - p.x) / dt, want, 3.2f * dt); q.x = p.x + vx * dt; rolled += Mathf.Max(0, q.x - p.x); lazy = (h - q).magnitude < Len * .80f ? lazy + dt : 0; if (lazy > .5f) { spin = Mathf.Min(spin, .1f); } } }
        var nv = (q - p) / dt; if (at == At.Sleep || at == At.Dead) v = Vector3.ClampMagnitude(nv, 9); else { var u = (q - h).normalized; v = nv; v -= u * Vector3.Dot(v, u) * .02f; } p = q; if (at == At.Sleep && loop) { float a = Angle; round += Mathf.DeltaAngle(ang0, a); ang0 = a; if (round > 330 && v.magnitude < 1.5f) loop = false; }
    }
}
