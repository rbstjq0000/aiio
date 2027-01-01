using UnityEngine;

// 사람 움직임. 미리 만든 동작 없이 뼈를 그때그때 돌림.
// 뼈 축이 어디를 보든 상관없게, 전부 몸 기준(앞 z, 위 y, 옆 x)으로 돌리고 뼈에 맞춰 넣음
public partial class FolkAnim : MonoBehaviour
{
    readonly float[] dwi = { 1, 1 }; public float speed;            // 지금 걷는 빠르기. Walker가 넣어 줌
    public float seed;
    public float stoop;            // 등 굽은 정도
    public bool hold;              // 앞에 두 손을 포갬. 모델이 이미 그 자세라 팔을 안 흔듦
    public Transform look;         // 쳐다볼 것
    public float lookRange = 5f;
    [HideInInspector] public float phase, beat = -1;      // beat가 0보다 크면 걸음을 이걸로 맞춤(발맞춰 걷기)

    // 물건 만질 때 쓰는 것. Toucher랑 물건들이 넣어 줌
    [HideInInspector] public float sit, seat = .52f, kick, flat;     // 앉은 정도, 앉았을 때 골반 높이, 다리 흔드는 정도, 바닥에 다리 뻗은 정도
    [HideInInspector] public float lean, tiptoe, hop;          // 앞으로 숙인 각도, 까치발(0~1), 붕 뜬 높이
    // 떼로 뛰는 놀이. dash 전력 달리기(0~1), still이면 걸음 도중 그대로 얼어붙음, fold는 접어 든 다리(깽깽이. 0이 자기 오른쪽), arms는 균형 잡느라 벌린 팔
    [HideInInspector] public float dash, arms, crouch; [HideInInspector] public bool still; [HideInInspector] public readonly float[] fold = new float[2]; float skipWas;
    [HideInInspector] public float lookWide = 100; [HideInInspector] public float lookTilt = 24;              // 고개를 위아래로 돌릴 수 있는 만큼
    public Vector3 wrist = new Vector3(.170f, .612f, .018f);   // 처음 자세에서 손목 자리. 손에 뼈가 없어서 적어 둠

    // 손 뻗기. w가 1이면 at에 손이 닿음. ext는 손목에서 더 나간 길이, spread는 팔꿈치를 벌린 정도, roll은 손목 비튼 각도
    public class Grip { public float w, ext = .05f, spread = .7f, roll; public Vector3 at; }
    public readonly Grip[] grip = { new Grip(), new Grip() };  // 0이 자기 오른손, 1이 왼손
    [HideInInspector] public Transform palm;                   // 오른손에 쥔 것이 붙는 자리. 위쪽이 엄지 쪽
    readonly Vector3[] upDir = new Vector3[2], foreDir = new Vector3[2]; float upLen, foreLen, hipY;

    class Bone { public Transform t; public Quaternion rest, parentInv; public Vector3 pos; }
    Bone hips, spine, chest, head, tuft;   // tuft는 정수리에 삐친 머리. 없는 사람도 있음
    readonly Bone[] armU = new Bone[2], armL = new Bone[2], legU = new Bone[2], legL = new Bone[2], foot = new Bone[2];
    Vector2 gaze; float walk, blinkAt, clock, leg, ankle, back, thigh, shin, thighRest, shinRest;
    bool bound, shut; Renderer skin; MaterialPropertyBlock block;
    static readonly int Blink = Shader.PropertyToID("_Blink"), FaceMap = Shader.PropertyToID("_FaceMap"), BlinkMap = Shader.PropertyToID("_BlinkMap");

    public event System.Action Step;

    // 표정 바꾸기. shutEyes를 안 주면 눈을 안 깜빡임(웃는 눈, 질끈 감은 눈)
    public void Mood(Texture2D face, Texture2D shutEyes) { Bind(); face_ = face; shut_ = shutEyes ? shutEyes : face; if (!over) Paint(face_, shut_); }
    // 먹는 동안처럼 잠깐 딴 얼굴로. null이면 원래 얼굴로
    public Texture2D Deopin => over; public void Over(Texture2D f) { Bind(); if (!face_) { face_ = (Texture2D)skin.sharedMaterial.GetTexture(FaceMap); shut_ = (Texture2D)skin.sharedMaterial.GetTexture(BlinkMap); } over = f; if (f) Paint(f, f); else Paint(face_, shut_); }
    static readonly int Ga_ = Shader.PropertyToID("_Ga"); public void Bichim(float k) { Bind(); block.SetFloat(Ga_, k); skin.SetPropertyBlock(block); }      // 화면을 가릴 때 비쳐 보이는 정도(Garim)
    static readonly int Flush_ = Shader.PropertyToID("_Flush"); static readonly int FaceShade_ = Shader.PropertyToID("_FaceShade"); public void Flush(float k, bool near = false) { Bind(); block.SetFloat(Flush_, k); block.SetColor(FaceShade_, near ? new Color(.94f, .88f, .86f) : skin.sharedMaterial.GetColor(FaceShade_)); skin.SetPropertyBlock(block); }      // 얼굴 빨개짐 0~1. near는 얼굴을 코앞에서 볼 때. 그늘에서도 눈 흰자가 하얗게
    // 옷 갈아입기. 밝은 데 그림이랑 그늘 그림
    static readonly int BaseMap_ = Shader.PropertyToID("_BaseMap"), ShadeMap_ = Shader.PropertyToID("_ShadeMap"); public Texture Lit { get { Bind(); return skin.sharedMaterial.GetTexture(BaseMap_); } } public Texture Dim { get { Bind(); return skin.sharedMaterial.GetTexture(ShadeMap_); } } public void Wear(Texture c, Texture s) { Bind(); block.SetTexture(BaseMap_, c); block.SetTexture(ShadeMap_, s); skin.SetPropertyBlock(block); }
    static readonly int Powder_ = Shader.PropertyToID("_Powder"); public void Powder(float k) { Bind(); block.SetFloat(Powder_, k); skin.SetPropertyBlock(block); }      // 밀가루 묻은 만큼 0~1
    static readonly int UyuA_ = Shader.PropertyToID("_UyuA"), UyuB_ = Shader.PropertyToID("_UyuB"), UyuC_ = Shader.PropertyToID("_UyuC"); public void Uyu(float k) { Bind(); var q = HeadTurn; Vector4 a = head.t.position; a.w = k; block.SetVector(UyuA_, a); block.SetVector(UyuB_, q * Vector3.up); block.SetVector(UyuC_, q * Vector3.forward); skin.SetPropertyBlock(block); }      // 우유 뒤집어쓴 만큼 0~1. 매 장 맨 뒤에 부를 것(UyuMut)
    static readonly int PaintMap_ = Shader.PropertyToID("_PaintMap"), Paint_ = Shader.PropertyToID("_Paint"); public void Paint(Texture2D t) { Bind(); if (!t && !painted) return; painted = t; if (t) block.SetTexture(PaintMap_, t); block.SetFloat(Paint_, t ? 1 : 0); skin.SetPropertyBlock(block); } bool painted;      // 볼에 그린 그림(Bolgrim). 얼굴 그림이랑 같은 자리
    Texture2D face_, shut_, over; void Paint(Texture2D f, Texture2D b) { block.SetTexture(FaceMap, f); block.SetTexture(BlinkMap, b); skin.SetPropertyBlock(block); }
    public float HipRest => hipY; public Transform HeadBone { get { Bind(); return head.t; } } public Quaternion HeadTurn => head.t.rotation * Quaternion.Inverse(head.rest);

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
        thighRest = Mathf.Atan2(a.z - b.z, a.y - b.y); shinRest = Mathf.Atan2(b.z - c.z, b.y - c.y); lastY = transform.position.y; lastYaw = transform.eulerAngles.y; hipY = transform.InverseTransformPoint(hips.t.position).y;
        for (int i = 0; i < 2; i++)
        {
            Vector3 u = transform.InverseTransformPoint(armU[i].t.position), e = transform.InverseTransformPoint(armL[i].t.position), w = new Vector3(wrist.x * (i == 0 ? 1 : -1), wrist.y, wrist.z);
            upDir[i] = (e - u).normalized; foreDir[i] = (w - e).normalized; upLen = (e - u).magnitude; foreLen = (w - e).magnitude;
        }
        if (!hold && !palm)
        {
            palm = new GameObject("Palm").transform; palm.SetParent(armL[0].t, false); var thumb = Vector3.ProjectOnPlane(Vector3.forward, foreDir[0]).normalized;
            palm.SetPositionAndRotation(armL[0].t.position + transform.TransformVector(foreDir[0] * (foreLen + .040f)), transform.rotation * Quaternion.LookRotation(foreDir[0], thumb)); palm.position += palm.up * .012f;
        }
        RealBind(); bound = true; if (Application.isPlaying) Otjarak.On(gameObject); Momjit.On(this); Sonmat.On(this);
    }

    // 입 자리
    public Vector3 Mouth => head.t.position + head.t.rotation * Quaternion.Inverse(head.rest) * new Vector3(0, .078f, .165f);

    // 어깨랑 팔꿈치를 돌려서 손을 at에 갖다 댐
    void Reach(int i)
    {
        var g = grip[i]; if (g.w <= .001f) return;
        float a = upLen, b = foreLen + g.ext, side = i == 0 ? 1 : -1; var body = transform.rotation; var from = armU[i].t.position; var to = g.at - from;
        float d = Mathf.Clamp(to.magnitude, Mathf.Abs(a - b) + .01f, (a + b) * .998f); var dir = to.normalized;
        var pole = body * new Vector3(side * g.spread, -1, -.45f); pole = Vector3.ProjectOnPlane(pole, dir).normalized;
        float c = Mathf.Clamp((a * a + d * d - b * b) / (2 * a * d), -1, 1); var elbow = from + dir * (a * c) + pole * (a * Mathf.Sqrt(1 - c * c)); var hand = from + dir * d;
        var u = Quaternion.FromToRotation(body * upDir[i], elbow - from) * body * armU[i].rest; var foreFK = armL[i].t.localRotation;
        armU[i].t.rotation = Quaternion.Slerp(armU[i].t.rotation, u, g.w);
        // 아래팔은 위팔을 따라 돈 다음에 모자란 만큼만 더 돌림. 그래야 손목이 안 꼬임
        var q = Quaternion.FromToRotation(body * upDir[i], elbow - from) * body; var l = Quaternion.AngleAxis(g.roll * side, (hand - elbow).normalized) * Quaternion.FromToRotation(q * foreDir[i], hand - elbow) * q * armL[i].rest;
        armL[i].t.localRotation = Quaternion.Slerp(foreFK, Quaternion.Inverse(armU[i].t.rotation) * l, g.w);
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
    const float RunPlant = .34f, RunTravel = .92f; float run;      // 달리기: 발이 붙어 있는 몫, 그동안 나아가는 거리
    static readonly AnimationCurve RunZ = Curve(0, -.52f, .22f, -.66f, .55f, .10f, .84f, .56f, 1, .40f), RunY = Curve(0, 0, .24f, .44f, .50f, .52f, .80f, .22f, 1, 0), RunTip = Curve(0, 58, .3f, 66, .6f, 24, .9f, -8, 1, -4);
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
        if (run > 0)
        {
            // 달리기. 발은 몸 밑에 짧게 닿았다 뒤로 차고, 뒤꿈치가 엉덩이까지 올라왔다 무릎부터 앞으로 나옴
            float z3, y3 = 0, tip3; if (at < RunPlant) { float u = at / RunPlant; z3 = .40f - RunTravel * u; tip3 = Roll(u, -4, 58); }
            else { float u = (at - RunPlant) / (1 - RunPlant); z3 = RunZ.Evaluate(u); y3 = RunY.Evaluate(u); tip3 = RunTip.Evaluate(u); }
            z = Mathf.Lerp(z, z3, run); y = Mathf.Lerp(y, y3, run); tip = Mathf.Lerp(tip, tip3, run);
        }
        z *= leg; y *= leg;
        float r = tip * Mathf.Deg2Rad, toe = .2f * leg;
        if (r > 0) { z += toe * (1 - Mathf.Cos(r)) + ankle * Mathf.Sin(r); y += toe * Mathf.Sin(r) + ankle * (Mathf.Cos(r) - 1); }   // 뒤꿈치 들 땐 발끝으로 버팀
        else y -= .07f * leg * Mathf.Sin(r);
        float dwiro = crouch * .22f * leg, gup = crouch * 32 - 7 * sit; z = z * walk + back + dwiro; y = leg - drop - y * walk * Mathf.Clamp01((.64f * leg - drop) / (.5f * leg)); tip *= walk; float ease = Mathf.Max(0, stance * (i == 0 ? -1 : 1)) * (1 - sit), toes = (7 * (1 - walk) + 9 * ease) * (i == 0 ? 1 : -1) * (1 - sit); z += .16f * leg * ease; y -= .020f * leg * ease;      // 힘 뺀 발은 조금 앞에, 무릎을 굽히고 발끝을 벌림
        float own = fold[i], other = fold[1 - i]; if (own > 0 || other > 0) { z = Mathf.Lerp(z, back - .30f * leg, own); y = Mathf.Lerp(y, leg * .60f, own); tip = Mathf.Lerp(tip, 62, own); z = Mathf.Lerp(z, back, other); y = Mathf.Lerp(y, leg - drop, other); tip = Mathf.Lerp(tip, 0, other); slip = Mathf.Lerp(slip, (i == 0 ? 1 : -1) * .055f * leg, other); }
        if (tiptoe > 0) { float t = tiptoe * 32 * Mathf.Deg2Rad; z += toe * (1 - Mathf.Cos(t)) + ankle * Mathf.Sin(t); y += Heel(tiptoe) - (toe * Mathf.Sin(t) + ankle * (Mathf.Cos(t) - 1)); tip += tiptoe * 32; }
        float d = Mathf.Min(Mathf.Sqrt(z * z + y * y), (thigh + shin) * .9995f);
        float up = -Mathf.Atan2(z, y) - Mathf.Acos(Mathf.Clamp((thigh * thigh + d * d - shin * shin) / (2 * thigh * d), -1, 1));
        float down = up + Mathf.PI - Mathf.Acos(Mathf.Clamp((thigh * thigh + shin * shin - d * d) / (2 * thigh * shin), -1, 1));
        float hip = (up - thighRest) * Mathf.Rad2Deg, knee = (down - shinRest) * Mathf.Rad2Deg - hip;
        slip += (i == 0 ? -1 : 1) * .016f * leg * (1 - walk) * (1 - own) * (1 - other); float side = Mathf.Atan(slip / leg) * Mathf.Rad2Deg, open = 0;   // 골반이 비틀리고 옆으로 가도 발은 제자리
        if (sit > 0)
        {
            // 앉으면 허벅지는 앞으로, 종아리는 늘어뜨리고 번갈아 흔듦
            float k = i == 0 ? 1 : -1, beat = Mathf.Sin(swingAt + (k > 0 ? 0 : 2.7f)), hipS = -78 - thighRest * Mathf.Rad2Deg - beat * 1.5f * kick, shinS = (k > 0 ? 5 : 1) - beat * 21 * kick - shinRest * Mathf.Rad2Deg, tipS = 14 - beat * 26 * kick;
            if (flat > 0)      // 바닥에 다리 뻗고. 한쪽 무릎은 조금 세움. 발뒤꿈치가 바닥에 닿게 각도를 잼
            {
                float hy = seat + leg + ankle - hipY, lay = Mathf.Asin(Mathf.Clamp((hy - ankle * .8f) / (thigh + shin), -.2f, .5f)) * Mathf.Rad2Deg, bend = Mathf.Asin(Mathf.Clamp((hy + thigh * .29f - ankle) / shin, 0, .97f)) * Mathf.Rad2Deg;
                hipS = Mathf.Lerp(hipS, (k > 0 ? lay - 83 : -100) - thighRest * Mathf.Rad2Deg, flat); shinS = Mathf.Lerp(shinS, (k > 0 ? lay : bend) - 83 - shinRest * Mathf.Rad2Deg, flat); tipS = Mathf.Lerp(tipS, k > 0 ? -58 : -4, flat);
            }
            if (sit >= 1) { hip = hipS - 7; knee = shinS - hipS; tip = tipS - 7; }
            else
            {
                // 앉는 중. 각도를 섞으면 발이 끌려서, 발 자리를 섞고 무릎을 거기 맞춤. 한 발씩 옮겨 디딤
                float u = Mathf.Clamp01(k > 0 ? sit / .62f : (sit - .38f) / .62f), q = Mathf.SmoothStep(0, 1, u), s0 = climb - drop + Heel(tiptoe), s1 = seat - hipY, now = Mathf.Lerp(s0, s1, sit), uS = (hipS - 7) * Mathf.Deg2Rad + thighRest, dS = (shinS - 7) * Mathf.Deg2Rad + shinRest, zS = -thigh * Mathf.Sin(uS) - shin * Mathf.Sin(dS), yS = thigh * Mathf.Cos(uS) + shin * Mathf.Cos(dS);
                float zz = Mathf.Lerp(z, zS, q), yy = Mathf.Lerp(y - s0 + now, yS + now - s1, q) - .030f * Mathf.Sin(u * Mathf.PI) * Mathf.Clamp01(Mathf.Abs(zS - z) / .10f); d = Mathf.Clamp(Mathf.Sqrt(zz * zz + yy * yy), Mathf.Abs(thigh - shin) + .02f, (thigh + shin) * .9995f);
                up = -Mathf.Atan2(zz, yy) - Mathf.Acos(Mathf.Clamp((thigh * thigh + d * d - shin * shin) / (2 * thigh * d), -1, 1)); down = up + Mathf.PI - Mathf.Acos(Mathf.Clamp((thigh * thigh + shin * shin - d * d) / (2 * thigh * shin), -1, 1)); hip = (up - thighRest) * Mathf.Rad2Deg; knee = (down - shinRest) * Mathf.Rad2Deg - hip; tip = Mathf.Lerp(tip, tipS - 7, q);
            }
            open = k * (5 + 7 * flat) * sit; side *= 1 - sit;
        }
        Turn(legU[i], hip - gup, -hipYaw,      // 골반이 숙은 만큼은 도로 뺌
             -hipRoll - side + open); Turn(legL[i], knee); Turn(foot[i], tip - hip - knee, toes, side - open);
    }

    // 까치발 들었을 때 몸이 올라간 높이
    float Heel(float k) { float t = k * 32 * Mathf.Deg2Rad; return .2f * leg * Mathf.Sin(t) + ankle * (Mathf.Cos(t) - 1); }
    float swingAt, stance; public float Stance { get; private set; } Vector3 pull;
    // 어느 발에 무게를 실었는지. 1이면 0번 발
    float Weight(float time) { float u = time / 5.7f, n = Mathf.Floor(u), k = Mathf.SmoothStep(0, 1, (u - n - .86f) / .14f); float At(float q) => (Mathf.Repeat(q, 2) < 1 ? 1 : -1) * (.62f + .38f * Mathf.Repeat(Mathf.Sin(q * 12.9898f + seed) * 43.7f, 1)); return Mathf.Lerp(At(n), At(n + 1), k); }

    // 닿아서 발바닥을 붙이고, 반쯤 지나면 뒤꿈치를 듦
    static float Roll(float u, float land, float push) => u < .15f ? Mathf.Lerp(land, 0, u / .15f) : push * Mathf.SmoothStep(0, 1, (u - .5f) / .5f);

    void LateUpdate() { Pose(Time.time, Time.deltaTime); }

    public void Pose(float time, float dt)
    {
        time += seed * 17.3f;
        // 걸음. phase가 2파이 돌면 왼발 오른발 한 번씩. 빨라지면 투스텝으로 넘어감
        if (!still) run = dt > 0 ? Mathf.MoveTowards(run, dash, dt * 6) : dash; float skip = still ? skipWas : Mathf.SmoothStep(0, 1, (speed - 1.7f) / .9f) * (1 - run), before = phase / (2 * Mathf.PI); skipWas = skip;
        if (beat >= 0) phase = beat; else phase += speed / (Mathf.Lerp(Mathf.Lerp(WalkTravel / WalkPlant, 2 * Hop, skip), RunTravel / RunPlant, run) * leg * transform.lossyScale.x) * 2 * Mathf.PI * dt;
        float turn = phase / (2 * Mathf.PI);
        if (speed > .2f && rOn < .5f && (Tick(before, turn, 0) || skip > .5f && Tick(before, turn, HopLand * .5f))) Step?.Invoke();
        if (!still) walk = dt > 0 ? Mathf.Lerp(walk, Mathf.Clamp01(speed / 1.2f), 1 - Mathf.Exp(-9 * dt)) : Mathf.Clamp01(speed / 1.2f);
        float s = Mathf.Cos(phase), idle = 1 - walk, h = Mathf.Cos(phase - .52f * Mathf.PI);   // h는 투스텝에서 0번 발로 뛰어오른 순간이 1, 반대 발이 -1
        float breath = Mathf.Sin(time * 1.9f), sway = (Mathf.Sin(time * .53f) * .6f + Mathf.Sin(time * .31f + 2) * .4f) * .30f + Weight(time) * 1.45f; stance = sway * idle; Stance = sway;

        // 빨라지면 앞으로 쏠리고, 멈추면 뒤로 젖혀졌다 돌아오고, 돌 때는 안쪽으로 기움
        float yawNow = transform.eulerAngles.y, push = 0, y = transform.position.y;
        if (dt > 0)
        {
            push = Mathf.Clamp((speed - lastSpeed) / dt, -14, 10); rate = Mathf.Lerp(rate, Mathf.DeltaAngle(lastYaw, yawNow) / dt, 1 - Mathf.Exp(-18 * dt));
            // 턱을 오르내릴 때 몸은 천천히 따라감
            if (Mathf.Abs(y - lastY) < .3f) climb += lastY - y; climb *= Mathf.Exp(-11 * dt);
        }
        lastSpeed = speed; lastYaw = yawNow; lastY = y;
        float surgeX = surge.To(push * 1.5f, 1.7f, .42f, dt), bankX = bank.To(Mathf.Clamp(-rate * .035f, -12, 12), 2, .5f, dt), twistX = twist.To(Mathf.Clamp(rate * Mathf.Lerp(.055f, -.05f, Mathf.InverseLerp(.6f, 1.1f, speed)), -20, 20), 2.6f, .6f, dt);      // 제자리에서 돌 땐 어깨가 먼저, 걸을 땐 엉덩이가 먼저

        // 투스텝에서 몸 높이. 뒤로 갈수록 한 박자씩 늦은 값
        float Rise(float late) => HopBody.Evaluate(Mathf.Repeat(turn * 2 - late, 1));
        float Swing(float late) => Mathf.Cos(phase - .52f * Mathf.PI - late);      // h가 늦게 온 것
        float over = Mathf.Cos(phase - .58f * Mathf.PI);                            // 걸을 때 0번 발로 서 있으면 1

        // 걸을 땐 두 발을 벌렸을 때 제일 낮고, 투스텝은 한 발로 콩 뛸 때 붕 뜸
        float drop = leg * walk * Mathf.Lerp(.115f + .022f * Mathf.Cos(4 * Mathf.PI * (turn - .04f)), -Rise(0), skip) + .002f * idle * (1 - breath);
        drop = Mathf.Lerp(drop, leg * walk * (.105f - .055f * Mathf.Cos(4 * Mathf.PI * (turn - .42f))), run) + crouch * leg; float slip = sway * .012f * idle + Mathf.Lerp(over * .013f, h * .020f, skip) * walk;   // 디딘 발 쪽으로 몸이 실림
        float hipYaw = Mathf.Lerp(-s * 8, h * 10, skip) * walk, hipRoll = sway * 1.8f * idle + Mathf.Lerp(over * 2.8f, -h * 6, skip) * walk;
        swingAt += dt * 3.4f; if (dt <= 0) swingAt = time * 3.4f;
        Shift(hips, new Vector3(slip * (1 - sit), Mathf.Lerp(climb - drop + Heel(tiptoe), seat - hipY, sit) + hop, -crouch * .22f * leg));      // 쪼그리면 엉덩이가 뒤로 빠짐
        Turn(hips, -7 * sit + crouch * 32, hipYaw, hipRoll * (1 - sit * .7f));

        // 허리랑 가슴. 골반이랑 반대로 비틀고, 가슴은 허리보다 늦게. 디딜 땐 웅크리고 뜰 땐 펴짐
        float late1 = .30f, late2 = .62f, s1 = Mathf.Cos(phase - late1 * .6f), s2 = Mathf.Cos(phase - late2 * .6f);
        float bendA = stoop * .5f + breath * .5f * idle + Mathf.Lerp(1.5f, 3 - Rise(.05f) * 34, skip) * walk + surgeX * .45f + lean * .5f + 3 * sit;
        float bendB = stoop * .5f + breath * 1.1f * idle + Mathf.Lerp(2f + Mathf.Cos(2 * phase - .5f) * 1.4f, 3 - Rise(.12f) * 40, skip) * walk + surgeX * .55f + lean * .5f + 5 * sit;
        float yawA = Mathf.Lerp(s1 * 8, -Swing(late1) * 12, skip) * walk + twistX * .4f, yawB = Mathf.Lerp(s2 * 10, -Swing(late2) * 17, skip) * walk + twistX * .6f;
        float rollA = -sway * 1.4f * idle + Mathf.Lerp(-over * 2.6f, Swing(late1) * 6, skip) * walk + bankX * .5f, rollB = -sway * 1.2f * idle + Mathf.Lerp(-Mathf.Cos(phase - .70f * Mathf.PI) * 2.6f, Swing(late2) * 6, skip) * walk + bankX * .5f;
        if (run > 0) { bendA = Mathf.Lerp(bendA, 9 + lean * .5f, run * walk); bendB = Mathf.Lerp(bendB, 8 + lean * .5f, run * walk); yawA = Mathf.Lerp(yawA, s * 9, run * walk); yawB = Mathf.Lerp(yawB, s * 15, run * walk); }
        bendA += crouch * 40; bendB += crouch * 28; if (sit > 0 && sit < 1 && lean <= 1) { float g = Mathf.Sin(sit * Mathf.PI); bendA += 20 * g; bendB += 16 * g; }      // 앉고 일어설 땐 윗몸이 먼저 숙음
        // 손을 뻗으면 몸도 따라감. 등 뒤에 남은 자리는 놓음(Acting.Ap)
        for (int i = 0; i < 2; i++) { var g = grip[i]; if (g.w <= 0) { dwi[i] = 1; continue; } var o = Quaternion.Inverse(transform.rotation) * (g.at - armU[i].t.position); o.x *= i == 0 ? 1 : -1; dwi[i] = Mathf.MoveTowards(dwi[i], Acting.Ap(o), dt * 5); if (dwi[i] > .995f) continue; float r = g.w, put = g.w = r * dwi[i]; SonmatAp.Dwitda(() => { if (g.w == put) g.w = r; }); }
        var pl = Vector3.zero; for (int i = 0; i < 2; i++) if (grip[i].w > 0) pl += Acting.Follow(transform.InverseTransformPoint(grip[i].at), i == 0 ? 1 : -1) * grip[i].w * .7f; pl *= 1 - .9f * sit; pl.x *= 1 - Mathf.Clamp01((stoop + lean) / 34f); pull = dt > 0 ? Vector3.Lerp(pull, pl, 1 - Mathf.Exp(-9 * dt)) : pl; bendA += pull.x * .45f; bendB += pull.x * .55f; yawA += pull.y * .45f; yawB += pull.y * .55f; rollA += pull.z * .4f; rollB += pull.z * .6f;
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
            float ax = Mathf.Lerp(w1 * 58 - 4, 0, arms), rz = run * walk;
            Turn(armU[i], Mathf.Lerp(Mathf.Lerp(w1 * 27, -hop1 * 45 - 5, skip) * walk + tilt * 1.6f * idle - surgeX * .8f, ax, Mathf.Max(rz, arms)),
                          -side * Mathf.Lerp(Mathf.Max(0, -w1) * 8, fore * 9, skip) * walk,
                          side * Mathf.Lerp((2.5f + breath * .8f) * idle + Mathf.Lerp(3, 12 + 10 * Mathf.Max(0, -hop1), skip) * walk, 74, arms) - bankX * .5f);
            Turn(armL[i], Mathf.Lerp(Mathf.Lerp(-Mathf.Lerp(15 - w2 * 11, 40 + 22 * hop2, skip) * walk - (13 + tilt * 2.5f) * idle, -88 + w2 * 14, rz), -12, arms), -side * Mathf.Lerp(4, 14, skip) * walk);
        }

        // 고개. 가까이 온 걸 쳐다보고, 없으면 두리번거림
        var want = new Vector2(Mathf.PerlinNoise(time * .16f, seed) - .5f, (Mathf.PerlinNoise(seed, time * .13f) - .5f) * .35f) * 62 * idle;
        if (look)
        {
            var d = transform.InverseTransformPoint(look.position) - transform.InverseTransformPoint(head.t.position);
            float yaw = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg;
            if (d.magnitude < lookRange && Mathf.Abs(yaw) < lookWide)
                want = new Vector2(Mathf.Clamp(yaw, -62 - (lookWide - 100) * .25f, 62 + (lookWide - 100) * .25f), Mathf.Clamp(-Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg, -lookTilt, lookTilt));
        }
        gaze = dt > 0 ? Vector2.Lerp(gaze, want, 1 - Mathf.Exp(-4.5f * dt)) : want;
        // 몸이 어떻게 비틀려도 눈은 앞을 봄. 대신 통통 뛸 때 한 박자 늦게 끄덕임
        float nod = Mathf.Lerp(Mathf.Cos(2 * phase - 1.2f) * 1.6f, (Rise(.02f) - Rise(.16f)) * 48, skip) * walk, bend = bendA + bendB + crouch * 32;
        Turn(head, gaze.y - bend * .82f + nod - breath * .5f * idle, gaze.x - (hipYaw + yawA + yawB) * .92f + Mathf.Clamp(rate * .03f, -14, 14), sway * 1.6f * idle - (hipRoll + rollA + rollB) * .55f + Swing(1.1f) * 5 * skip * walk + gaze.x * .04f);

        Real_(dt, surgeX, bankX); Reach(0); Reach(1);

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
