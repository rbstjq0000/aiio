using UnityEngine;

// 왼쪽 단추를 누르면 손가락이 걸리고, 누른 채 마우스를 치려는 쪽으로 탁 밀면 튕김. 뒤로 당길 필요 없음. 내 눈 시점 놀이들이 같이 씀
// 세기는 민 빠르기 그대로(fast 0~1), off는 비스듬히 밀어서 쏠린 각도(오른쪽이 +). 누른 채 천천히 움직이는 건 겨누기(aim)로 씀
// 천천히 밀면 손가락이 걸린 데서 버티면서 휘어 있다가(lead) 돌아옴
public class Flick
{
    public float draw, hold, go = -1, fast, off, lead, aim; public Vector2 dir = Vector2.up; readonly Hwik hw = new Hwik();
    public void Begin() { draw = hold = lead = aim = 0; go = -1; hw.Clear(); Pad.Stroke(); }
    // 아직이면 0, 다 밀었으면 1, 그냥 놓아서 그만두면 -1
    public int Step(bool held, float dt)
    {
        var st = Pad.Stroke(); hold += dt; aim = 0; if (hold < .05f) return held ? 0 : -1; bool done = hw.Step(st, dir, Real.Dt);
        if (done) { fast = hw.power; float slant = Mathf.Atan(hw.side) * Mathf.Rad2Deg * (dir.y < 0 ? -1 : 1); off = Mathf.Clamp(Mathf.Sign(slant) * Mathf.Max(0, Mathf.Abs(slant) - 4) * .40f, -13, 13); return 1; }
        if (hw.Going) { go = Mathf.Max(0, go) + Real.Dt; return 0; } go = -1; aim = st.x; draw = Mathf.MoveTowards(draw, 1, dt * 6); lead = Mathf.Clamp(lead * Mathf.Exp(-9 * dt) + Vector2.Dot(st, dir) * 12 * Jjon.Heavy(lead * 3), 0, 1); if (held) return 0; draw = 0; return -1;
    }
    public float Release => (go >= 0 ? Mathf.Clamp01(1 - go / .05f) : 1) * (1 - .45f * lead);      // 밀기 시작하면 1에서 0으로
    public float Power(float low = 0) => Mathf.Lerp(.08f, 1, fast);
    // 오래 쥐고 있으면 손이 떨림(도)
    public float Wobble() => Mathf.SmoothStep(0, 1, Mathf.InverseLerp(1.6f, 5, hold)) * 3.4f * (Mathf.PerlinNoise(Time.time * 5.5f, 3) - .5f) * 2;
    public Vector3 Shake() => (Vector3)Random.insideUnitCircle * (.0004f * lead + .0005f * Mathf.InverseLerp(1.6f, 4.5f, hold));
    public static string Strong(float p) => p < .3f ? "살살" : p < .6f ? "적당히" : p < .88f ? "세게" : "있는 힘껏";
    public string Bias(float wob) => off > .8f ? "오른쪽으로 쏠림" : off < -.8f ? "왼쪽으로 쏠림" : Mathf.Abs(wob) > .9f ? "손이 떨림" : "똑바로 맞음";
    // 시험하는 손: 그 세기가 나오게 미는 마우스 움직임
    public static Vector2 Hand(float power, float side, Vector2 dir) { float v = Hwik.Speed(Mathf.InverseLerp(.08f, 1, power)) / .0004f * Real.Dt; return dir * v + new Vector2(side * v, 0); }
}
