using UnityEngine;

// 균형 잡는 몸. 떼로 뛰는 놀이가 다 이걸로 움직임. 화면이랑 상관없이 숫자만 다룸
// 몸은 거꾸로 세운 막대기라서, 갑자기 서거나 밀리면 가던 쪽으로 쏠리고 가만두면 점점 더 기움. 두 발이면 조금은 저절로 버티고 한 발이면 못 버팀
public class Mom
{
    public Vector2 p, v, lean, leanV;      // 자리, 빠르기, 발에서 몸이 쏠린 만큼(미터쯤), 쏠리는 빠르기
    public float yaw, top = 3.4f, push = 9, grip = 11, air; public bool one, down; public float wind = 1, sway = .24f, calm = 1.9f, topple;      // yaw는 라디안(판에서 x가 0), top 제일 빠르게, push 발로 미는 힘, grip 서는 힘, one 한 발, down 넘어짐, wind 숨(0~1), topple 0보다 크면 저절로 못 버티고 이만큼 빨리 기울어 감(얼음), sway 급히 설 때 몸이 앞으로 쏠리는 만큼
    public const float Fall = .30f, Own = .085f;
    public Vector2 Fore => new Vector2(Mathf.Cos(yaw), Mathf.Sin(yaw)); public float Speed => v.magnitude; public float Wobble => leanV.magnitude + v.magnitude * .8f; public float Tilt => lean.magnitude / Fall;

    // want는 가고 싶은 빠르기, help는 균형 잡으려고 몸을 옮기는 힘
    public void Step(float dt, Vector2 want, Vector2 help)
    {
        if (down) { v = Vector2.MoveTowards(v, Vector2.zero, 7 * dt); p += v * dt; return; }
        int n = Mathf.Max(1, Mathf.CeilToInt(dt / .008f)); float h = dt / n; for (int i = 0; i < n; i++)
        {
            // 빠를 때는 방향을 확 못 꺾음. 그래서 쫓는 애는 휘청 지나치고 쫓기는 애는 그 틈에 샘
            float lim = want.sqrMagnitude < v.sqrMagnitude * .8f ? grip : push; if (air > 0) { air -= h; lim = 0; } var a = Vector2.ClampMagnitude((want - v) * 9, lim); v += a * h; p += v * h;
            float tall = one ? 10 : lean.magnitude < Own ? -46 : 7.5f; bool moving = want.sqrMagnitude > .2f; if (moving && !one) tall = -60; if (topple > 0) tall = one ? 8 : topple; leanV += (lean * tall - a * (moving ? .10f : sway) + help - leanV * (topple > 0 ? 2.2f : moving ? 9 : one ? 1.2f : calm)) * h; lean += leanV * h;
            if (lean.magnitude > Fall) { down = true; v += lean.normalized * .8f; break; }
        }
    }
    public void Hit(Vector2 by) { v += by * .55f; leanV += by * .42f; }
    public void Stand(Vector2 at, float yaw) { p = at; this.yaw = yaw; v = lean = leanV = Vector2.zero; air = 0; down = one = false; }

    // 시험이랑 다른 애들이 균형 잡는 손. 늦게 알아채고 조금씩 틀림
    public class Nerve { public Vector2 seen, hand; float t; public Vector2 Of(Mom m, float skill, float dt, float noise) { t -= dt; if (t < 0) { t = Mathf.Lerp(.24f, .05f, skill); seen = m.lean * 26 + m.leanV * 7; hand = new Vector2(noise, Mathf.Sin(noise * 9)) * Mathf.Lerp(1.5f, .15f, skill); } return Vector2.ClampMagnitude(-seen * Mathf.Lerp(.55f, 1, skill) + hand, 7); } }
}
