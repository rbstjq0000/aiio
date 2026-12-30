using UnityEngine;

// 손놀림. 놀이마다 마우스 짓 하나씩. 길이는 다 화면 높이를 1로 친 값이라 모니터가 달라도 같음. 기준은 docs/손짓.md
// 누르면 쥐고 떼면 놓음. 짓을 알아본 다음에 동작을 트는 게 아니라, 손이 간 만큼을 장마다 내주고 몸은 그걸 바로 따라감
// 휙 휘두르는 것은 Ttara.cs의 Hwik, 끌리는 느낌은 Jjon을 그대로 씀
public static class Sonnol
{
    static int at = -1; static Vector2 v;
    // 이번 장에 손이 간 만큼. 패드는 왼쪽 스틱이 움직인 만큼
    public static Vector2 Gan { get { if (at != Time.frameCount) { at = Time.frameCount; v = Pad.Stroke() / .432f; } return v; } }
    public static bool Jwi => Pad.Hit;      // 쥐고 있음(왼쪽 단추, Space, A)
    // 카메라에서 far만큼 떨어진 데서는 화면 높이가 몇 미터인가. 손이랑 물건이 화면에서 똑같이 가게 할 때 곱함
    public static float Nopi(float far, float fov) => 2 * far * Mathf.Tan(fov * .5f * Mathf.Deg2Rad);
}

// 시험 손. 놀이가 스스로 마우스를 어떻게 움직일지 말해 줌(mv는 화소). dan은 지금 단계, t는 그 단계가 된 지 몇 초. Noli는 Brain이 같은 일을 함
public interface ISiheom { string Dan { get; } void Siheom(float skill, float t, ref Vector2 mv, ref bool press); }

// 돌리기. 손잡이를 끈으로 끌고 다니듯이 해서 동그라미가 찌그러져도 그대로 돎. gak은 여태 돈 각도(시계 반대가 +), ppa는 1초에 도는 각도
public class Dolligi
{
    public float gak, ppa; public Vector2 r; readonly float len; public Dolligi(float len = .06f, float start = 90) { this.len = len; r = new Vector2(Mathf.Cos(start * Mathf.Deg2Rad), Mathf.Sin(start * Mathf.Deg2Rad)) * len; gak = start; }
    public float Step(Vector2 d, float dt)
    {
        var q = r + d; float a = 0; if (q.magnitude > len * .35f) { a = Vector2.SignedAngle(r, q); r = q.normalized * Mathf.Min(q.magnitude, len); if (r.magnitude < len) r = Vector2.MoveTowards(r, r.normalized * len, dt * .1f); } gak += a; ppa = Mathf.Lerp(ppa, a / Mathf.Max(dt, .001f), 1 - Mathf.Exp(-dt / .05f)); return a;
    }
}

// 흔들기, 문지르기. 방향이 바뀔 때마다 한 번. 덜덜 떨기만 한 건 안 셈. pok은 방금 그은 길이, ju는 한 번에 걸린 시간
public class Heundeul
{
    public float x, ppa, pok, ju = 1; public int beon, jjok; float far, back, t; readonly float least; public Heundeul(float least = .03f) { this.least = least; }
    public bool Step(float d, float dt)
    {
        x += d; t += dt; ppa = Mathf.Lerp(ppa, d / Mathf.Max(dt, .001f), 1 - Mathf.Exp(-dt / .03f)); if (d == 0) return false; int s = d > 0 ? 1 : -1; if (jjok == 0) jjok = s; if (s == jjok) { far += Mathf.Abs(d); back = 0; return false; }
        back += Mathf.Abs(d); if (back < least) return false; pok = far; far = back; back = 0; jjok = s; beon++; ju = t; t = 0; return pok >= least;
    }
}

// 펌프. 끝까지 내렸다 끝까지 올려야 한 번
public class Peompeu { public float u; bool down; readonly float len; public Peompeu(float len = .12f) { this.len = len; } public int Step(float dy) { u = Mathf.Clamp01(u - dy / len); if (!down && u > .8f) { down = true; return 1; } if (down && u < .2f) { down = false; return -1; } return 0; } }      // 1 다 눌렀음, -1 다 올렸음

// 균형. 거꾸로 선 막대. 손으로 밀어 준 쪽으로 버팀. gi는 기운 각도(도. +가 오른쪽)
public class Gyunhyeong
{
    public float gi, ppa; readonly float fall, hold; public Gyunhyeong(float fall = 5.5f, float hold = 520) { this.fall = fall; this.hold = hold; }
    public void Step(float d, float wind, float dt) { ppa += (gi * fall + wind) * dt; ppa += d * hold; ppa *= Mathf.Exp(-dt * (Mathf.Abs(gi) < 5 ? 2.6f : 1.1f)); gi += ppa * dt; }
}
