using UnityEngine;

// 문방구 앞 세 줄 트랙 자리. 숫자는 blender/toys2.py의 track()이랑 맞출 것. x는 둘 사이, y는 안쪽(가게 쪽), 달리는 쪽은 위에서 봐서 시계 반대 방향
// 한 바퀴 돌 때마다 줄이 하나씩 바뀜. 바깥(0) -> 가운데(1) -> 안쪽(2) -> 다리 타고 다시 바깥. 세 바퀴면 셋 다 똑같은 거리를 달림
public static class MiniTrack
{
    public static readonly float[] TR = { .6585f, .5395f, .4205f }; public const float TX = .81f, TA = .81f, TB = -.45f, HB = .080f, X0 = -.60f;
    const float A = TX + X0, C = TX * 2, E = TA - TB, F = TB - X0; static float Pi(int k) => Mathf.PI * TR[k];
    public static float Lap(int k) => A + Pi(k) + C + Pi(k) + E + F; public static float SwapAt(int k) => A + Pi(k) + C + Pi(k); public static float Sweet(int k) => SwapAt(k) + (k == 2 ? .60f : .52f);      // 눌러 줘야 하는 자리
    static float Sm(float t) { t = Mathf.Clamp01(t); return t * t * (3 - 2 * t); }
    static float Side(int k, float d) => TR[k] + (TR[(k + 1) % 3] - TR[k]) * Sm((d - .30f) / .66f); static float High(int k, float d) => k == 2 ? HB * Mathf.Min(Sm(d / .32f), Sm((E - d) / .32f)) : 0;

    // s만큼 간 자리. 지금 어떤 데인지(0 곧은 길, 1 굽은 길, 2 줄 바꾸는 데)도 알려 줌
    public static Vector3 At(int k, float s, out int kind)
    {
        kind = 0; if (s < A) return new Vector3(X0 - s, 0, TR[k]); s -= A; float p = Pi(k);
        if (s < p) { kind = 1; float a = Mathf.PI / 2 + s / TR[k]; return new Vector3(-TX + Mathf.Cos(a) * TR[k], 0, Mathf.Sin(a) * TR[k]); } s -= p; if (s < C) return new Vector3(-TX + s, 0, -TR[k]); s -= C;
        if (s < p) { kind = 1; float a = -Mathf.PI / 2 + s / TR[k]; return new Vector3(TX + Mathf.Cos(a) * TR[k], 0, Mathf.Sin(a) * TR[k]); } s -= p; if (s < E) { kind = 2; return new Vector3(TA - s, High(k, s), Side(k, s)); } s -= E; return new Vector3(TB - s, 0, TR[(k + 1) % 3]);
    }
}

// 미니카 한 대. 몸통, 모터, 바퀴. 이름은 다 지어낸 것
public class Mini4
{
    public int body, motor, wheel; public bool weak; public Mini4(int b, int m, int w) { body = b; motor = m; wheel = w; }
    public static readonly string[] Bodies = { "흰제비", "불여우", "먹구름" }, Motors = { "그냥 모터", "검은 모터", "금색 모터" }, Wheels = { "고무 바퀴", "스펀지 바퀴", "큰 바퀴" };
    public static readonly string[] BodySay = { "빠르기도 버티기도 보통", "가벼워서 빠름. 다리에서 잘 날아감", "묵직해서 잘 안 날아감. 조금 느림" }, MotorSay = { "살 때 들어 있던 것. 무난함", "끝까지 빠름. 느려지면 다시 붙는 데 오래 걸림", "힘이 세서 금방 붙고 다리도 잘 오름" }, WheelSay = { "바닥을 꽉 잡음", "굽은 길에서 덜 느려짐", "곧은 길에서 빠름. 붙는 데 오래 걸림" };
    public float Top => 3.30f * new[] { 1, 1.035f, .982f }[body] * new[] { .985f, 1.045f, .975f }[motor] * new[] { 1, 1.005f, 1.035f }[wheel] * (weak ? .93f : 1);
    public float Lag => new[] { .60f, .92f, .38f }[motor] * new[] { 1, 1, 1.22f }[wheel] * (weak ? 1.2f : 1);      // 제 속도로 붙는 데 걸리는 시간
    public float Hold => new[] { 1, .945f, 1.075f }[body] * new[] { 1.03f, 1, .97f }[wheel];                       // 다리에서 버티는 정도
    public float Bend => wheel == 1 ? .912f : .885f; public float Climb => motor == 2 ? .86f : .78f;
}

// 미니카 경주 규칙이랑 판정. 화면은 모름. 들어오는 건 (언제 놓았나, 다리에서 언제 눌러 줬나)뿐이고 씨앗이 같으면 결과도 같음
public class MiniRule
{
    public class Car { public Mini4 m; public int start, lane, lap; public float s, v, wait, done = -1, press = -1, q, shift; public bool off, passed, bump; public Vector3 p, was, offV; public int kind; }
    public struct Note { public float t; public int who, what; public float k; }      // what 0 살짝 튐, 1 날아감, 2 잘 넘김, 3 결승
    public const float Step = 1 / 240f; public const int Laps = 6; public const float Good = .085f, Okay = .19f; public readonly Car[] car = new Car[2]; public readonly System.Collections.Generic.List<Note> notes = new System.Collections.Generic.List<Note>(); public float t; uint seed;

    public MiniRule(uint seed, Mini4 a, Mini4 b, int la, int lb) { this.seed = seed == 0 ? 1 : seed; car[0] = new Car { m = a, lane = la, start = la, wait = 99 }; car[1] = new Car { m = b, lane = lb, start = lb, wait = 99 }; for (int i = 0; i < 3; i++) Rnd(); foreach (var c in car) { c.shift = Move(c.lane); } foreach (var c in car) c.p = c.was = MiniTrack.At(c.lane, 0, out _); }
    float Rnd() { seed ^= seed << 13; seed ^= seed >> 17; seed ^= seed << 5; return (seed & 0xffffff) / 16777216f; } float Rnd(float a, float b) => a + (b - a) * Rnd();

    // 신호에서 late초 뒤에 놓음. 딱 맞추면 조금 밀어 준 것처럼 나감
    public void Drop(int w, float late, float push = .5f) { car[w].wait = Mathf.Max(0, late); car[w].v = (late < .10f ? .9f : late < .22f ? .4f : .1f) * (.5f + push); }
    // 들썩이는 이음매. 바퀴마다 조금씩 딴 데라 손을 옮겨야 함
    public float Spot(int w) { var c = car[w]; return MiniTrack.Sweet(c.lane) + c.shift; }
    // 트랙을 손으로 눌러 잡아 줌. 차가 그 자리를 지날 때랑 가까울수록 좋음
    public void Press(int w) { var c = car[w]; if (c.press < 0 && !c.passed && c.s > Spot(w) - c.v * .45f) c.press = t; }
    public float ToGo(int w) { var c = car[w]; return (Spot(w) - c.s) / Mathf.Max(.6f, c.v); }      // 눌러야 할 때까지 남은 시간
    public float Far(int w) { var c = car[w]; float d = c.s; for (int i = 0; i < c.lap; i++) d += MiniTrack.Lap((c.start + i) % 3); return d; }
    float Move(int lane) => lane == 2 ? Rnd(-.06f, .06f) : Rnd(-.30f, .28f);
    public bool Over { get { bool a = car[0].off || car[0].done >= 0, b = car[1].off || car[1].done >= 0; return a && b || car[0].done >= 0 || car[1].done >= 0; } }
    public int Winner => car[0].done >= 0 && car[1].done >= 0 ? car[0].done <= car[1].done ? 0 : 1 : car[0].done >= 0 ? 0 : car[1].done >= 0 ? 1 : -1;

    public void Tick() { t += Step; for (int w = 0; w < 2; w++) Go(w); }
    void Go(int w)
    {
        var c = car[w]; if (c.off) return; if (c.wait > 0) { c.wait -= Step; return; } var m = c.m; float top = m.Top, want = top; c.was = c.p; int k = c.kind; if (c.done >= 0) want = 0;
        else if (k == 1) want = top * (m.Bend - .02f * c.lane); else if (k == 2 && c.lane == 2) { float d = c.s - MiniTrack.SwapAt(2); want = top * (d < .36f ? m.Climb : d > .94f ? 1.06f : .96f); } else if (k == 2) want = top * .95f;
        c.v += (want - c.v) * Step / (c.done >= 0 ? .5f : want < c.v ? .34f : m.Lag); c.s += c.v * Step;
        float sw = Spot(w); if (c.passed && c.press < 0) { } if (!c.passed && c.s >= sw + c.v * .10f && c.done < 0)
        {
            // 눌러 준 때를 보고 넘어가는 걸 정함. 조금 늦게 눌러도 봐줌
            c.passed = true; float at = t - (c.s - sw) / Mathf.Max(.6f, c.v), e = c.press < 0 ? 9 : Mathf.Abs(c.press - at); c.q = e < Good ? 1 : e < Okay ? .5f : 0; float luck = Rnd(-1, 1);
            if (c.lane == 2) { float lim = 2.70f * m.Hold * (1 + .24f * c.q) * (1 + .035f * luck), over = c.v / lim - 1; if (over > .055f) { c.off = true; var a = MiniTrack.At(c.lane, c.s, out _); var b = MiniTrack.At(c.lane, c.s + .01f, out _); c.p = a; c.offV = (b - a).normalized * c.v; notes.Add(new Note { t = t, who = w, what = 1, k = over }); return; } if (over > 0) { c.v *= .84f; c.bump = true; notes.Add(new Note { t = t, who = w, what = 0, k = .5f + over * 8 }); } else { c.v *= .97f + .03f * c.q; notes.Add(new Note { t = t, who = w, what = c.q > 0 ? 2 : 0, k = c.q > 0 ? c.q : .3f }); } }
            else { c.v *= .885f + .115f * c.q; notes.Add(new Note { t = t, who = w, what = c.q > 0 ? 2 : 0, k = c.q > 0 ? c.q : .4f }); }
        }
        float l = MiniTrack.Lap(c.lane); if (c.s >= l) { c.s -= l; c.lane = (c.lane + 1) % 3; c.lap++; c.passed = false; c.press = -1; c.bump = false; c.shift = Move(c.lane); if (c.lap >= Laps && c.done < 0) { c.done = t - c.s / Mathf.Max(.1f, c.v); notes.Add(new Note { t = t, who = w, what = 3 }); } } c.p = MiniTrack.At(c.lane, c.s, out c.kind);
    }
}
