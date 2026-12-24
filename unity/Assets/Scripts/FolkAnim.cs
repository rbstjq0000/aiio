using UnityEngine;

// 사람 움직임. 미리 만든 동작 없이 뼈를 그때그때 돌림.
// 뼈 축이 어디를 보든 상관없게, 전부 몸 기준(앞 z, 위 y, 옆 x)으로 돌리고 뼈에 맞춰 넣음
public class FolkAnim : MonoBehaviour
{
    public float speed;            // 지금 걷는 빠르기. Walker가 넣어 줌
    public float seed;
    public float stoop;            // 등 굽은 정도
    public bool hold;              // 앞에 두 손을 포갬. 모델이 이미 그 자세라 팔을 안 흔듦
    public Transform look;         // 쳐다볼 것
    public float lookRange = 5f;
    [HideInInspector] public float phase;

    class Bone { public Transform t; public Quaternion rest, parentInv; public Vector3 pos; }
    Bone hips, spine, chest, head, tuft;   // tuft는 정수리에 삐친 머리. 없는 사람도 있음
    readonly Bone[] armU = new Bone[2], armL = new Bone[2], legU = new Bone[2], legL = new Bone[2], foot = new Bone[2];
    Vector2 gaze; float walk, blinkAt, clock, leg, ankle, back, thigh, shin, thighRest, shinRest;
    bool bound, shut; Renderer skin; MaterialPropertyBlock block;
    static readonly int Blink = Shader.PropertyToID("_Blink");

    public event System.Action Step;

    void Awake() { Bind(); }

    public void Bind()
    {
        if (bound) return;
        hips = Get("Hips"); spine = Get("Spine"); chest = Get("Chest"); head = Get("Head"); tuft = Get("Tuft", false); skin = GetComponentInChildren<SkinnedMeshRenderer>(); block = new MaterialPropertyBlock();
        for (int i = 0; i < 2; i++)
        {
            var s = i == 0 ? "L" : "R";
            armU[i] = Get("ArmU" + s); armL[i] = Get("ArmL" + s);
            legU[i] = Get("LegU" + s); legL[i] = Get("LegL" + s); foot[i] = Get("Foot" + s);
        }
        Vector3 a = transform.InverseTransformPoint(legU[0].t.position), b = transform.InverseTransformPoint(legL[0].t.position), c = transform.InverseTransformPoint(foot[0].t.position);
        leg = a.y - c.y; ankle = c.y; back = c.z - a.z; a.x = b.x = c.x = 0; thigh = Vector3.Distance(a, b); shin = Vector3.Distance(b, c);
        thighRest = Mathf.Atan2(a.z - b.z, a.y - b.y); shinRest = Mathf.Atan2(b.z - c.z, b.y - c.y); lastY = transform.position.y; lastYaw = transform.eulerAngles.y; bound = true;
    }

    Bone Get(string n, bool must = true)
    {
        foreach (var t in GetComponentsInChildren<Transform>(true))
        {
            if (t.name != n) continue;
            var inv = Quaternion.Inverse(transform.rotation);
            return new Bone { t = t, rest = inv * t.rotation, parentInv = Quaternion.Inverse(inv * t.parent.rotation), pos = t.localPosition };
        }
        if (must) Debug.LogError("뼈 없음: " + n, this);
        return null;
    }

    // 용수철. 멈추거나 돌 때 윗몸이 한 번 더 출렁이고 제자리로 옴
    struct Spring
    {
        public float x, v;
        public float To(float want, float hz, float damp, float dt)
        {
            if (dt <= 0) { v = 0; return x = want; }
            float w = hz * 2 * Mathf.PI; int n = Mathf.CeilToInt(dt / .008f); float h = Mathf.Min(dt, .1f) / n;
            for (int i = 0; i < n; i++) { v += ((want - x) * w * w - 2 * damp * w * v) * h; x += v * h; }
            return x;
        }
    }
    Spring surge, bank, twist, flick; float lastSpeed, lastYaw, lastDrop, lastY, climb, rate;

    static void Turn(Bone b, float x, float y = 0, float z = 0) => b.t.localRotation = b.parentInv * Quaternion.Euler(x, y, z) * b.rest;

    void Shift(Bone b, Vector3 d) => b.t.localPosition = b.pos + b.t.parent.InverseTransformVector(transform.TransformVector(d));

    // 길이는 다 다리 길이를 1로 본 값
    const float WalkPlant = .58f, WalkTravel = 1.21f;                            // 걷기: 한 발이 땅에 붙어 있는 몫, 그동안 나아가는 거리
    const float Hop = 2.8f, HopOff = .34f, HopLand = .70f, HopEnd = .92f;        // 투스텝: 한 발 몫에 나아가는 거리, 뛰어오름, 같은 발로 내려옴, 발 바꿈
    static readonly AnimationCurve HopBody = Curve(0, -.10f, .14f, -.15f, .34f, -.03f, .52f, .19f, .70f, -.04f, .80f, -.13f, .92f, -.07f, 1, -.10f);
    static readonly AnimationCurve FreeZ = Curve(0, -.336f, .2f, -.42f, .55f, .40f, .8f, .52f, 1, .42f), FreeY = Curve(0, 0, .2f, .30f, .55f, .62f, .8f, .40f, 1, 0), FreeTip = Curve(0, 50, .25f, 35, .55f, 15, .85f, -10, 1, -10);

    static AnimationCurve Curve(params float[] v)
    {
        var c = new AnimationCurve(); for (int i = 0; i < v.Length; i += 2) c.AddKey(v[i], v[i + 1]);
        for (int i = 0; i < c.length; i++) c.SmoothTangents(i, 0); return c;
    }

    // 반 바퀴마다 at 자리를 지나는 순간
    static bool Tick(float a, float b, float at) => Mathf.Floor((b - at) * 2) != Mathf.Floor((a - at) * 2);

    // 다리 하나. 발 놓을 자리를 먼저 정하고 허벅지랑 무릎을 거기 맞춤. 디딘 발은 몸이 나아간 만큼 뒤로 가서 안 미끄러짐
    // at은 이 발이 닿은 순간이 0인 한 바퀴 자리(0~1). z 앞뒤, y 뜬 높이, tip 발끝이 숙은 각도
    void Leg(int i, float at, float skip, float drop, float slip, float hipYaw, float hipRoll)
    {
        float z, y = 0, tip;
        if (at < WalkPlant) { float u = at / WalkPlant; z = .47f - WalkTravel * u; tip = Roll(u, -14, 48); }
        else { float u = (at - WalkPlant) / (1 - WalkPlant); z = Mathf.SmoothStep(.47f - WalkTravel, .47f, u); tip = Mathf.SmoothStep(48, -14, u / .85f); y = Mathf.Sin(Mathf.Pow(u, .8f) * Mathf.PI) * .10f; }
        if (skip > 0)
        {
            float q = at * 2, z2, y2 = 0, tip2;
            if (q < HopOff) { z2 = .42f - Hop * q; tip2 = Roll(q / HopOff, -10, 55); }
            else if (q < HopLand) { float u = (q - HopOff) / (HopLand - HopOff); z2 = Mathf.SmoothStep(.42f - Hop * HopOff, .28f, u); tip2 = Mathf.SmoothStep(55, 12, u); y2 = .26f * Mathf.Sin(u * Mathf.PI); }
            else if (q < HopEnd) { z2 = .28f - Hop * (q - HopLand); tip2 = Roll((q - HopLand) / (HopEnd - HopLand), 12, 50); }
            else { float u = (q - HopEnd) / (2 - HopEnd); z2 = FreeZ.Evaluate(u); y2 = FreeY.Evaluate(u); tip2 = FreeTip.Evaluate(u); }
            z = Mathf.Lerp(z, z2, skip); y = Mathf.Lerp(y, y2, skip); tip = Mathf.Lerp(tip, tip2, skip);
        }
        z *= leg; y *= leg;
        float r = tip * Mathf.Deg2Rad, toe = .2f * leg;
        if (r > 0) { z += toe * (1 - Mathf.Cos(r)) + ankle * Mathf.Sin(r); y += toe * Mathf.Sin(r) + ankle * (Mathf.Cos(r) - 1); }   // 뒤꿈치 들 땐 발끝으로 버팀
        else y -= .07f * leg * Mathf.Sin(r);
        z = z * walk + back; y = leg - drop - y * walk; tip *= walk;
        float d = Mathf.Min(Mathf.Sqrt(z * z + y * y), (thigh + shin) * .9995f);
        float up = -Mathf.Atan2(z, y) - Mathf.Acos(Mathf.Clamp((thigh * thigh + d * d - shin * shin) / (2 * thigh * d), -1, 1));
        float down = up + Mathf.PI - Mathf.Acos(Mathf.Clamp((thigh * thigh + shin * shin - d * d) / (2 * thigh * shin), -1, 1));
        float hip = (up - thighRest) * Mathf.Rad2Deg, knee = (down - shinRest) * Mathf.Rad2Deg - hip;
        float side = Mathf.Atan(slip / leg) * Mathf.Rad2Deg;   // 골반이 비틀리고 옆으로 가도 발은 제자리
        Turn(legU[i], hip, -hipYaw, -hipRoll - side); Turn(legL[i], knee); Turn(foot[i], tip - hip - knee, 0, side);
    }

    // 닿아서 발바닥을 붙이고, 반쯤 지나면 뒤꿈치를 듦
    static float Roll(float u, float land, float push) => u < .15f ? Mathf.Lerp(land, 0, u / .15f) : push * Mathf.SmoothStep(0, 1, (u - .5f) / .5f);

    void LateUpdate() { Pose(Time.time, Time.deltaTime); }

    public void Pose(float time, float dt)
    {
        time += seed * 17.3f;
        // 걸음. phase가 2파이 돌면 왼발 오른발 한 번씩. 빨라지면 투스텝으로 넘어감
        float skip = Mathf.SmoothStep(0, 1, (speed - 1.7f) / .9f), before = phase / (2 * Mathf.PI);
        phase += speed / (Mathf.Lerp(WalkTravel / WalkPlant, 2 * Hop, skip) * leg) * 2 * Mathf.PI * dt;
        float turn = phase / (2 * Mathf.PI);
        if (speed > .2f && (Tick(before, turn, 0) || skip > .5f && Tick(before, turn, HopLand * .5f))) Step?.Invoke();
        walk = dt > 0 ? Mathf.Lerp(walk, Mathf.Clamp01(speed / 1.2f), 1 - Mathf.Exp(-9 * dt)) : Mathf.Clamp01(speed / 1.2f);
        float s = Mathf.Cos(phase), idle = 1 - walk, h = Mathf.Cos(phase - .52f * Mathf.PI);   // h는 투스텝에서 0번 발로 뛰어오른 순간이 1, 반대 발이 -1
        float breath = Mathf.Sin(time * 1.9f), sway = Mathf.Sin(time * .53f) * .6f + Mathf.Sin(time * .31f + 2) * .4f;

        // 빨라지면 앞으로 쏠리고, 멈추면 뒤로 젖혀졌다 돌아오고, 돌 때는 안쪽으로 기움
        float yawNow = transform.eulerAngles.y, push = 0, y = transform.position.y;
        if (dt > 0)
        {
            push = Mathf.Clamp((speed - lastSpeed) / dt, -14, 10); rate = Mathf.Lerp(rate, Mathf.DeltaAngle(lastYaw, yawNow) / dt, 1 - Mathf.Exp(-18 * dt));
            // 턱을 오르내릴 때 몸은 천천히 따라감
            if (Mathf.Abs(y - lastY) < .3f) climb += lastY - y; climb *= Mathf.Exp(-11 * dt);
        }
        lastSpeed = speed; lastYaw = yawNow; lastY = y;
        float surgeX = surge.To(push * 1.5f, 1.7f, .42f, dt), bankX = bank.To(Mathf.Clamp(-rate * .035f, -12, 12), 2, .5f, dt), twistX = twist.To(Mathf.Clamp(-rate * .05f, -20, 20), 2.2f, .5f, dt);

        // 투스텝에서 몸 높이. 뒤로 갈수록 한 박자씩 늦은 값
        float Rise(float late) => HopBody.Evaluate(Mathf.Repeat(turn * 2 - late, 1));
        float Swing(float late) => Mathf.Cos(phase - .52f * Mathf.PI - late);      // h가 늦게 온 것
        float over = Mathf.Cos(phase - .58f * Mathf.PI);                            // 걸을 때 0번 발로 서 있으면 1

        // 걸을 땐 두 발을 벌렸을 때 제일 낮고, 투스텝은 한 발로 콩 뛸 때 붕 뜸
        float drop = leg * walk * Mathf.Lerp(.115f + .022f * Mathf.Cos(4 * Mathf.PI * (turn - .04f)), -Rise(0), skip) + .002f * idle * (1 - breath);
        float slip = sway * .012f * idle + Mathf.Lerp(over * .013f, h * .020f, skip) * walk;   // 디딘 발 쪽으로 몸이 실림
        float hipYaw = Mathf.Lerp(-s * 8, h * 10, skip) * walk, hipRoll = sway * 1.8f * idle + Mathf.Lerp(over * 2.8f, -h * 6, skip) * walk;
        Shift(hips, new Vector3(slip, climb - drop, 0));
        Turn(hips, 0, hipYaw, hipRoll);

        // 허리랑 가슴. 골반이랑 반대로 비틀고, 가슴은 허리보다 늦게. 디딜 땐 웅크리고 뜰 땐 펴짐
        float late1 = .30f, late2 = .62f, s1 = Mathf.Cos(phase - late1 * .6f), s2 = Mathf.Cos(phase - late2 * .6f);
        float bendA = stoop * .5f + breath * .5f * idle + Mathf.Lerp(1.5f, 3 - Rise(.05f) * 34, skip) * walk + surgeX * .45f;
        float bendB = stoop * .5f + breath * 1.1f * idle + Mathf.Lerp(2f + Mathf.Cos(2 * phase - .5f) * 1.4f, 3 - Rise(.12f) * 40, skip) * walk + surgeX * .55f;
        float yawA = Mathf.Lerp(s1 * 8, -Swing(late1) * 12, skip) * walk + twistX * .4f, yawB = Mathf.Lerp(s2 * 10, -Swing(late2) * 17, skip) * walk + twistX * .6f;
        float rollA = -sway * 1.4f * idle + Mathf.Lerp(-over * 2.6f, Swing(late1) * 6, skip) * walk + bankX * .5f, rollB = -sway * 1.2f * idle + Mathf.Lerp(-Mathf.Cos(phase - .70f * Mathf.PI) * 2.6f, Swing(late2) * 6, skip) * walk + bankX * .5f;
        Turn(spine, bendA, yawA, rollA);
        Turn(chest, bendB, yawB, rollB);

        for (int i = 0; i < 2; i++)
        {
            float k = i == 0 ? 1 : -1, side = k, tilt = Mathf.Sin(time * .8f + i * 1.7f);
            Leg(i, Mathf.Repeat(turn + .5f * i, 1), skip, drop, slip, hipYaw, hipRoll);

            // 팔
            if (hold)
            {
                // 두 팔을 똑같이 움직여야 포갠 손이 안 떨어짐
                Shift(armU[i], new Vector3(0, breath * .003f, 0));
                Turn(armU[i], -breath * .8f - s * 1.5f * walk);
                Turn(armL[i], 0);
                continue;
            }
            // 어깨가 먼저 나가고, 위팔, 아래팔 차례로 늦게 따라옴. 투스텝 땐 뛰어오른 발 쪽 팔이 앞으로 크게 올라감
            float hop0 = Swing(.10f) * k, hop1 = Swing(.38f) * k, hop2 = Swing(.95f) * k, w1 = Mathf.Cos(phase - .22f) * k, w2 = Mathf.Cos(phase - .85f) * k, fore = Mathf.Max(0, hop1);
            Shift(armU[i], new Vector3(0, Mathf.Lerp(0, .006f + .013f * hop0, skip) * walk + breath * .003f * idle, Mathf.Lerp(-w1 * .008f, hop0 * .016f, skip) * walk));
            Turn(armU[i], Mathf.Lerp(w1 * 27, -hop1 * 66 - 8, skip) * walk + tilt * 1.6f * idle - surgeX * .8f,
                          -side * Mathf.Lerp(Mathf.Max(0, -w1) * 8, fore * 24, skip) * walk,
                          side * ((2.5f + breath * .8f) * idle + Mathf.Lerp(3, 12 + 10 * Mathf.Max(0, -hop1), skip) * walk) - bankX * .5f);
            Turn(armL[i], -Mathf.Lerp(15 - w2 * 11, 44 + 30 * hop2, skip) * walk - (7 + tilt * 2) * idle, -side * Mathf.Lerp(4, 14, skip) * walk);
        }

        // 고개. 가까이 온 걸 쳐다보고, 없으면 두리번거림
        var want = new Vector2(Mathf.PerlinNoise(time * .16f, seed) - .5f, (Mathf.PerlinNoise(seed, time * .13f) - .5f) * .35f) * 62 * idle;
        if (look)
        {
            var d = transform.InverseTransformPoint(look.position) - transform.InverseTransformPoint(head.t.position);
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            if (d.magnitude < lookRange && Mathf.Abs(yaw) < 100)
                want = new Vector2(Mathf.Clamp(yaw, -62, 62), Mathf.Clamp(-Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -24, 24));
        }
        gaze = dt > 0 ? Vector2.Lerp(gaze, want, 1 - Mathf.Exp(-4.5f * dt)) : want;
        // 몸이 어떻게 비틀려도 눈은 앞을 봄. 대신 통통 뛸 때 한 박자 늦게 끄덕임
        float nod = Mathf.Lerp(Mathf.Cos(2 * phase - 1.2f) * 1.6f, (Rise(.02f) - Rise(.16f)) * 48, skip) * walk, bend = bendA + bendB;
        Turn(head, gaze.y - bend * .82f + nod - breath * .5f * idle, gaze.x - (hipYaw + yawA + yawB) * .92f + Mathf.Clamp(rate * .03f, -14, 14), sway * 1.6f * idle - (hipRoll + rollA + rollB) * .55f + Swing(1.1f) * 5 * skip * walk + gaze.x * .04f);

        if (tuft != null)
        {
            float vy = dt > 0 ? (lastDrop - drop) / dt : 0; float f = flick.To(Mathf.Clamp(vy * 42 - push * 1.5f - speed * 5, -48, 40), 4.2f, .16f, dt);
            Turn(tuft, f, 0, bankX * 1.5f + Swing(1.4f) * 10 * skip * walk);
        }
        lastDrop = drop;

        // 눈 깜빡임
        clock += dt;
        if (clock > blinkAt + .16f) blinkAt = clock + (Random.value < .15f ? .12f : Random.Range(1.8f, 5.2f));
        bool now = clock > blinkAt && clock < blinkAt + .11f;
        if (now != shut) { shut = now; block.SetFloat(Blink, shut ? 1 : 0); skin.SetPropertyBlock(block); }
    }
}
