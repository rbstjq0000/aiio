using System.Collections.Generic;
using UnityEngine;

// 왼쪽 단추를 누른 채 마우스를 뒤로 당겼다가 앞으로 탁 미는 것. 내 눈 시점 놀이들이 같이 씀
// 당긴 만큼이 draw, 다 밀고 나면 fast(민 빠르기 0~1), off(비스듬히 밀어서 쏠린 각도, 오른쪽이 +)가 정해짐
public class Flick
{
    public float draw, hold, go = -1, d0, fast, off; readonly float pull; float sf, sl, began; readonly Queue<(float t, float dt, Vector2 v)> path = new Queue<(float, float, Vector2)>();
    public Flick(float pull = .072f) { this.pull = pull; }
    public void Begin() { draw = hold = d0 = sf = sl = 0; go = -1; path.Clear(); Pad.Stroke(); }
    // 아직이면 0, 다 밀었으면 1, 그냥 놓아서 그만두면 -1
    public int Step(bool held, float dt)
    {
        var st = Pad.Stroke(); hold += dt; float now = Time.unscaledTime; path.Enqueue((now, Time.unscaledDeltaTime, st)); while (path.Count > 0 && now - path.Peek().t > .030f) path.Dequeue();
        if (go >= 0) { go += Time.unscaledDeltaTime; sf += Mathf.Max(0, st.y); sl += st.x; if (go < .040f) return 0; go = now - began; fast = Mathf.InverseLerp(Mathf.Log(.30f), Mathf.Log(1.2f), Mathf.Log(Mathf.Max(.01f, sf / Mathf.Max(.02f, go)))); float slant = Mathf.Atan2(sl, sf) * Mathf.Rad2Deg; off = Mathf.Clamp(Mathf.Sign(slant) * Mathf.Max(0, Mathf.Abs(slant) - 4) * .40f, -13, 13); return 1; }
        var sum = Vector2.zero; foreach (var q in path) sum += q.v;
        if (sum.y > .0072f) { go = 0; sf = sl = 0; began = now; d0 = Mathf.Max(d0, draw); foreach (var q in path) if (q.v.y > 0) { began = Mathf.Min(began, q.t - q.dt); sf += q.v.y; sl += q.v.x; } return 0; }      // 앞으로 확 밀기 시작함
        draw = Mathf.Clamp01(draw - st.y / pull); d0 = st.y > 0 ? Mathf.Max(draw, Mathf.MoveTowards(d0, draw, dt * 2)) : draw; if (held) return 0; draw = 0; return -1;
    }
    public float Release => go >= 0 ? 1 - go / .05f : 1;      // 밀기 시작하면 1에서 0으로
    // 세기는 당긴 만큼 x 민 빠르기. low는 아주 느리게 밀었을 때 남는 몫
    public float Power(float low = .62f) => Mathf.Clamp(d0, .10f, 1) * Mathf.Lerp(low, 1, fast);
    // 오래 쥐고 있거나 끝까지 당기면 손이 떨림(도)
    public float Wobble() => (Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.3f, 4.5f, hold)) * 3.4f + Mathf.InverseLerp(.8f, 1, draw) * 1.1f) * (Mathf.PerlinNoise(Time.time * 5.5f, 3) - .5f) * 2;
    public Vector3 Shake() => (Vector3)Random.insideUnitCircle * (.0005f * Mathf.InverseLerp(.7f, 1, draw) + .0005f * Mathf.InverseLerp(1.3f, 4, hold));
    public static string Strong(float p) => p < .3f ? "살살" : p < .6f ? "적당히" : p < .88f ? "세게" : "있는 힘껏";
    public string Bias(float wob) => off > .8f ? "오른쪽으로 쏠림" : off < -.8f ? "왼쪽으로 쏠림" : Mathf.Abs(wob) > .9f ? "손이 떨림" : "똑바로 맞음";
}
