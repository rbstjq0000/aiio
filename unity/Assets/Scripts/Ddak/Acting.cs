using UnityEngine;

// 놀이할 때 쓰는 큰 몸짓. FolkAnim이 잡은 자세 위에 덮어씀.
// 골반, 등, 고개, 손, 발 자리를 적은 자세를 주면 부위마다 다른 용수철로 따라감. 그래서 멈출 때 한 번 출렁이고 팔이 몸보다 늦게 옴
[DefaultExecutionOrder(50)]
public class Acting : MonoBehaviour
{
    // ── 자세 ── 전부 몸 기준(x 자기 오른쪽, y 위, z 앞). 손은 자리, 발은 선 자리에서 옮긴 만큼, 각도는 도
    public class Pose
    {
        public readonly float[] v = new float[N];
        public Pose() { Hand(.17f, .61f, .04f, -.17f, .61f, .04f); Elbow(.7f, .7f); }
        Pose Put(int i, params float[] a) { a.CopyTo(v, i); return this; }
        public Pose Hip(float x, float y, float z, float rx = 0, float ry = 0, float rz = 0) => Put(0, x, y, z, rx, ry, rz);
        public Pose Back(float x, float y, float z, float x2, float y2, float z2) => Put(6, x, y, z, x2, y2, z2);
        public Pose Head(float x, float y = 0, float z = 0) => Put(12, x, y, z);
        public Pose Hand(float x, float y, float z, float x2, float y2, float z2) => Put(15, x, y, z, x2, y2, z2);
        public Pose Elbow(float r, float l, float br = .45f, float bl = .45f) => Put(21, r, l, br, bl);
        public Pose Roll(float r, float l) => Put(25, r, l);
        public Pose Foot(float x, float y, float z, float x2, float y2, float z2) => Put(27, x, y, z, x2, y2, z2);
        public Pose Tip(float r, float l, float yr = 0, float yl = 0) => Put(33, r, l, yr, yl);
        public static Pose Mix(Pose a, Pose b, float t) { var p = new Pose(); for (int i = 0; i < N; i++) p.v[i] = Mathf.Lerp(a.v[i], b.v[i], t); return p; }
        public Pose Add(Pose b, float k) { var p = new Pose(); for (int i = 0; i < N; i++) p.v[i] = v[i] + b.v[i] * k; return p; }
    }
    const int N = 37;

    public static readonly Pose
        Stand = new Pose().Hip(0, -.015f, 0, 3).Back(2, 0, 0, 2, 0, 0).Foot(.02f, 0, 0, -.02f, 0, .02f).Tip(0, 0, 8, -8),
        Watch = new Pose().Hip(0, -.085f, -.075f, 27).Back(14, 0, 0, 10, 0, 0).Head(-18).Hand(.090f, .395f, .125f, -.090f, .395f, .125f).Elbow(1.3f, 1.3f).Foot(.035f, 0, .02f, -.035f, 0, .02f).Tip(0, 0, 10, -10),
        Squat = new Pose().Hip(0, -.325f, -.055f, 10).Back(12, 0, 0, 8, 0, 0).Head(-4).Hand(.055f, .345f, .275f, -.055f, .330f, .275f).Elbow(1.5f, 1.5f, .1f, .1f).Foot(.055f, 0, .015f, -.055f, 0, .015f).Tip(0, 0, 24, -24),
        Aim = new Pose().Hip(.01f, -.105f, -.04f, 27, 8).Back(15, 5, 0, 12, 5, 0).Head(-8).Hand(.095f, .500f, .325f, -.095f, .385f, .165f).Elbow(.9f, 1.2f).Foot(.035f, 0, -.09f, -.035f, 0, .10f).Tip(10, 0, 14, -6),
        Wind1 = new Pose().Hip(.02f, -.085f, -.065f, 6, 32).Back(-2, 12, 0, -4, 14, 0).Hand(.250f, .950f, -.120f, -.115f, .700f, .300f).Elbow(1.4f, .7f, .9f, .1f).Foot(.045f, 0, -.13f, -.030f, 0, .11f).Tip(6, 0, 34, -4),
        Wind2 = new Pose().Hip(.03f, -.020f, -.105f, -9, 42, -3).Back(-12, 15, -3, -13, 17, -5).Head(6).Hand(.170f, 1.165f, -.165f, -.105f, .880f, .290f).Elbow(1.2f, .7f, .7f, .1f).Foot(.050f, 0, -.145f, -.020f, .125f, .17f).Tip(4, -14, 40, 0),
        Slam = new Pose().Hip(-.03f, -.205f, .135f, 36, -24, 4).Back(24, -12, 0, 20, -14, 5).Head(-22).Hand(-.01f, .230f, .470f, -.300f, .640f, -.150f).Elbow(.5f, 1.2f, .2f, 1).Foot(.045f, .01f, -.165f, -.060f, 0, .125f).Tip(48, 0, 10, 0),
        Low = new Pose().Hip(-.02f, -.215f, .100f, 32, -14, 2).Back(20, -8, 0, 16, -8, 2).Head(-20).Hand(.105f, .330f, .330f, -.115f, .330f, .300f).Elbow(1.1f, 1.2f).Foot(.045f, .01f, -.150f, -.060f, 0, .115f).Tip(42, 0, 10, 0),
        Cheer = new Pose().Hip(0, .012f, .01f, -7).Back(-9, 0, 0, -10, 0, 0).Head(-12).Hand(.300f, 1.110f, .06f, -.300f, 1.110f, .06f).Elbow(2.2f, 2.2f, 0, 0).Foot(.045f, 0, 0, -.045f, 0, 0).Tip(12, 12, 12, -12),
        Coil = new Pose().Hip(0, -.150f, -.05f, 20).Back(12, 0, 0, 10, 0, 0).Head(-8).Hand(.185f, .700f, .130f, -.185f, .700f, .130f).Elbow(1.6f, 1.6f).Foot(.045f, 0, 0, -.045f, 0, 0).Tip(0, 0, 12, -12),
        Shock = new Pose().Hip(0, -.050f, -.04f, -4).Back(-8, 0, 0, -9, 0, 0).Head(-6).Hand(.205f, 1.030f, .120f, -.205f, 1.030f, .120f).Elbow(2.6f, 2.6f, 0, 0).Foot(.050f, 0, 0, -.050f, 0, .02f).Tip(0, 0, 14, -14),
        Fold = new Pose().Hip(0, -.235f, -.10f, 50).Back(30, 0, 0, 20, 0, 0).Head(-14).Hand(.12f, .14f, .62f, -.10f, .10f, .56f).Elbow(1.3f, 1.3f, .1f, .1f).Foot(.055f, 0, .015f, -.055f, 0, .015f).Tip(8, 8, 22, -22),
        Sulk = new Pose().Hip(0, -.055f, 0, 8).Back(15, 0, 0, 14, 0, 0).Head(14).Hand(.150f, .560f, .060f, -.150f, .560f, .060f).Foot(.015f, 0, 0, -.015f, 0, 0).Tip(0, 0, 4, -4),
        Pick = new Pose().Hip(0, -.300f, -.03f, 34, -6).Back(24, -4, 0, 16, -4, 0).Head(-10).Hand(.060f, .200f, .340f, -.100f, .360f, .200f).Elbow(1, 1.3f).Foot(.040f, 0, -.05f, -.040f, 0, .08f).Tip(18, 0, 12, -10),
        Side = new Pose().Hip(-.03f, -.300f, -.05f, 28, -40).Back(22, -18, 4, 16, -16, 4).Head(-6).Hand(-.16f, .10f, .34f, -.20f, .33f, .12f).Elbow(1, 1.4f, .1f, .1f).Foot(.045f, 0, .015f, -.045f, 0, .015f).Tip(12, 0, 6, -24),
        Lean = new Pose().Hip(0, -.265f, -.07f, 44).Back(28, 0, 0, 18, 0, 0).Head(-16).Hand(.10f, .13f, .52f, -.075f, .30f, .30f).Elbow(1.2f, 1.4f, .1f, .1f).Foot(.050f, 0, .015f, -.050f, 0, .015f).Tip(8, 8, 20, -20),
        SideR = new Pose().Hip(.03f, -.300f, -.05f, 28, 34).Back(22, 14, -4, 16, 12, -4).Head(-6).Hand(.26f, .10f, .28f, -.10f, .36f, .20f).Elbow(1, 1.4f, .1f, .1f).Foot(.045f, 0, .015f, -.045f, 0, .015f).Tip(0, 12, 24, -6),
        Show = new Pose().Hip(0, -.010f, 0, -3).Back(-3, -4, 0, -4, -6, 0).Head(4).Hand(.075f, .860f, .270f, -.170f, .640f, .050f).Elbow(1, .7f).Foot(.030f, 0, 0, -.030f, 0, .03f).Tip(0, 0, 10, -10),
        Point = new Pose().Hip(0, -.020f, .02f, 4, -14).Back(3, -10, 0, 3, -12, 2).Head(-2, 24).Hand(.075f, .880f, .400f, -.165f, .600f, -.040f).Elbow(.7f, 1.2f, .1f, .8f).Foot(.030f, 0, -.04f, -.030f, 0, .06f).Tip(0, 0, 14, -4),
        Hips = new Pose().Hip(0, -.010f, .01f, -4).Back(-3, 0, 0, -4, 0, 0).Head(-3).Hand(.165f, .625f, .040f, -.165f, .625f, .040f).Elbow(3, 3, .5f, .5f).Foot(.045f, 0, 0, -.045f, 0, .02f).Tip(0, 0, 14, -14);

    public FolkAnim folk; public Texture2D[] faces;        // 보통, 눈 감음, 함박웃음, 깜짝, 시무룩, 노려봄, 기합
    [HideInInspector] public float w, want, hz = 2.6f, damp = .72f, hop, shake;    // w는 덮어쓰는 정도, hop은 뛴 높이
    [HideInInspector] public Vector3 reach, reach2; [HideInInspector] public float reachW, reachW2; [System.NonSerialized] public int grip; // 오른손을 세계 자리에 갖다 대기. grip은 지금 손을 움직이는 쪽이 누군지
    [HideInInspector] public float tall = 1;      // 자세는 애들 키로 적혀 있음. 어른은 이만큼 늘려 씀
    [HideInInspector] public float shrug;      // 매달릴 때 어깨가 귀까지 올라가고 팔이 쭉 펴짐(0~1). 안 하면 팔이 머리보다 짧아서 봉이 머리를 뚫음
    [HideInInspector] public Vector3 look; [HideInInspector] public float lookW;
    Pose to = Stand; readonly float[] x = new float[N], vel = new float[N]; bool fresh = true; Vector3 seen; float lw;
    public readonly float[] Lack = new float[2];      // 손이 가야 할 데에 팔이 모자란 길이. 시험할 때 봄
    public int Mood { get; private set; } = -1; public Transform Head => head.t; public Vector3 Palm => folk.palm.position;

    class Bone { public Transform t; public Quaternion rest, inv, was; public Vector3 pos, at; }
    Bone hips, spine, chest, head; readonly Bone[] au = new Bone[2], al = new Bone[2], lu = new Bone[2], ll = new Bone[2], ft = new Bone[2]; Bone[] all;
    readonly Vector3[] aUp = new Vector3[2], aFore = new Vector3[2], lUp = new Vector3[2], lFore = new Vector3[2], ankle = new Vector3[2]; float aU, aF, lU, lF;

    void Awake()
    {
        folk.Bind(); hips = Get("Hips"); spine = Get("Spine"); chest = Get("Chest"); head = Get("Head"); Vector3 L(Transform t) => transform.InverseTransformPoint(t.position);
        for (int i = 0; i < 2; i++)
        {
            var s = i == 0 ? "L" : "R"; au[i] = Get("ArmU" + s); al[i] = Get("ArmL" + s); lu[i] = Get("LegU" + s); ll[i] = Get("LegL" + s); ft[i] = Get("Foot" + s);
            Vector3 u = L(au[i].t), e = L(al[i].t), h = new Vector3(folk.wrist.x * (i == 0 ? 1 : -1), folk.wrist.y, folk.wrist.z); aUp[i] = (e - u).normalized; aFore[i] = (h - e).normalized; aU = (e - u).magnitude; aF = (h - e).magnitude + .03f;
            u = L(lu[i].t); e = L(ll[i].t); h = L(ft[i].t); ankle[i] = h; lUp[i] = (e - u).normalized; lFore[i] = (h - e).normalized; lU = (e - u).magnitude; lF = (h - e).magnitude;
        }
        all = new[] { hips, spine, chest, head, au[0], au[1], al[0], al[1], lu[0], lu[1], ll[0], ll[1], ft[0], ft[1] };
    }

    Bone Get(string n)
    {
        foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name == n) { var q = Quaternion.Inverse(transform.rotation); return new Bone { t = t, rest = q * t.rotation, inv = Quaternion.Inverse(q * t.parent.rotation), pos = t.localPosition, at = transform.InverseTransformPoint(t.position) }; }
        Debug.LogError("뼈 없음: " + n, this); return null;
    }

    // 관절 몸(Mulli)이 씀. 뼈, 처음 각도, 처음 자리
    public void Parts(out Transform[] t, out Quaternion[] rest, out Vector3[] at) { t = System.Array.ConvertAll(all, b => b.t); rest = System.Array.ConvertAll(all, b => b.rest); at = System.Array.ConvertAll(all, b => b.at); }
    public Vector3 Ankle(int i) => ankle[i]; public Vector3 HandRest(int i) => al[i].at + aFore[i] * aF;
    public void Go(Pose p, float hz = 2.6f, float damp = .72f) { if (w > .5f && hz < 4.5f && Time.time > brewed + .14f) Brew(p, hz); to = p; this.hz = hz; this.damp = damp; want = 1; }
    public System.Action Keep() { var p = to; float g = want, h = hz, d = damp; return () => { reachW = reachW2 = lookW = 0; if (g > 0) Go(p, h, d); else Off(); }; }      // 하던 자세를 적어 뒀다가 돌려놓음
    // 크게 움직이기 전에 반대로 살짝 움츠림. 자세가 확 바뀔 때만
    float brewed; void Brew(Pose p, float hz)
    {
        float far = 0; for (int i = 0; i < 3; i++) far += Mathf.Abs(p.v[i] - to.v[i]) * 2 + Mathf.Abs(p.v[i + 3] - to.v[i + 3]) * .006f + Mathf.Abs(p.v[i + 6] + p.v[i + 9] - to.v[i + 6] - to.v[i + 9]) * .004f; for (int i = 15; i < 21; i++) far += Mathf.Abs(p.v[i] - to.v[i]) * .35f;
        if (far < .12f) return; brewed = Time.time; float k = Mathf.Clamp01(far / .5f), o = hz * 2 * Mathf.PI; for (int i = 0; i < 21; i++) vel[i] -= Mathf.Clamp((p.v[i] - x[i]) * o * .45f, -Top(i), Top(i)) * k; vel[1] -= .30f * k;
    }
    // 손이 가면 몸도 따라감. 뻗는 쪽 어깨가 나가고, 낮으면 숙이고, 높으면 그쪽 어깨를 올림. x 숙임, y 비틀림, z 기울기
    Vector3 pull, pullV; public Pose Now => to;
    public static Vector3 Follow(Vector3 p, float s)
    {
        float f = Mathf.Clamp01((p.z - .14f) / .24f), hi = Mathf.Clamp01((p.y - .88f) / .28f), low = Mathf.Clamp01((.66f - p.y) / .45f), cross = Mathf.Clamp01((-s * p.x + .02f) / .16f), wide = Mathf.Clamp01((s * p.x - .20f) / .18f);
        return new Vector3(8 * f * (1 - hi) + 13 * low - 5 * hi, s * (-11 * f - 8 * cross + 13 * wide), s * (7 * hi - 4 * low * wide));
    }
    void Pull(float dt)
    {
        var a = Follow(transform.InverseTransformPoint(reach), 1) * reachW; var b = Follow(transform.InverseTransformPoint(reach2), -1) * reachW2; float down = (1 - Mathf.Clamp01(-x[1] / .22f)) * (1 - Mathf.Clamp01((x[3] + x[6] + x[9]) / 34f));      // 앉았거나 벌써 숙였으면 더 안 숙임
         if (a.x + b.x > 0) { a.x *= down; b.x *= down; } var go = (a + b) * (reachW > .1f && reachW2 > .1f ? .42f : .9f); go.x = Mathf.Min(go.x, 15); float o = 2.9f * 2 * Mathf.PI; int n = Mathf.CeilToInt(dt * o / .25f); float h = dt / Mathf.Max(1, n);
        for (int k = 0; k < n; k++) { pullV += ((go - pull) * o * o - 2 * .62f * o * pullV) * h; pull += pullV * h; }
    }
    // ── 등 뒤로는 손이 안 감 ── 손 자리는 세상의 한 점이라 몸이 돌거나 지나쳐 가면 등 뒤에 남음. 그러면 붙잡고 있지 않고 놓음. o는 어깨에서 손 자리까지(몸 기준, x는 바깥쪽이 +)
    readonly float[] dwi = { 1, 1 }; public static float Ap(Vector3 o)
    {
        float h = new Vector2(o.x, o.z).magnitude, a = Mathf.Atan2(o.x, o.z) * Mathf.Rad2Deg, over = a >= 0 ? Mathf.InverseLerp(108, 140, a) : Mathf.InverseLerp(78, 108, -a); return 1 - over * Mathf.InverseLerp(.10f, .17f, h);
    }
    void Notda(int i, float dt)
    {
        float r = i == 0 ? reachW : reachW2; if (r <= 0) { dwi[i] = 1; return; } var q = Quaternion.Inverse(transform.rotation * Quaternion.Euler(0, folk.bitul * folk.bitulW, 0)) * ((i == 0 ? reach : reach2) - au[i].t.position); q.x *= i == 0 ? 1 : -1; float k = Ap(q); dwi[i] = Mathf.MoveTowards(dwi[i], k, dt * 5); if (dwi[i] > .995f) return;
        if (i == 0) { reachW = r * dwi[i]; float now = reachW; SonmatAp.Dwitda(() => { if (this && reachW == now) reachW = r; }); } else { reachW2 = r * dwi[i]; float now = reachW2; SonmatAp.Dwitda(() => { if (this && reachW2 == now) reachW2 = r; }); }
    }
    static float Top(int i) => i < 3 ? .9f : i < 15 ? 150 : 1.5f;
    public void Snap(Pose p) { to = p; want = w = 1; fresh = true; }
    public void Off() { want = 0; reachW = reachW2 = 0; lookW = 0; }
    public void Kick(int i, float v) => vel[i] += v;          // 한 군데를 툭 침. 0~2 골반 자리, 3~5 골반 각도, 6~ 등
    public void Face(int m) { if (m == Mood) return; Mood = m; folk.Mood(faces[m], m == 0 || m == 4 ? faces[1] : null); }
    public void See(Vector3 p, float k = 1) { look = p; lookW = k; }

    static float Rate(int i) => i < 3 ? 1.10f : i < 6 ? 1.04f : i < 9 ? .97f : i < 12 ? .90f : i < 15 ? .96f : i < 21 ? .88f : i >= 27 ? 1.5f : 1;

    static void Turn(Bone b, float x, float y, float z) => b.t.localRotation = b.inv * Quaternion.Euler(x, y, z) * b.rest;

    void LateUpdate() => Step_(Mathf.Min(Time.deltaTime, .05f));
    public void Step_(float dt)
    {
        // 앉고 일어나는 건 천천히. 급하게 부른 자세(hz 4.5부터)는 그대로
        float na = hz >= 4.5f ? 0 : Mathf.InverseLerp(.12f, .22f, -(fresh ? to.v[1] : x[1])); w = Mathf.MoveTowards(w, want, dt * Mathf.Lerp(3.2f, want > w ? 2.3f : 2.6f, na)); if (w <= 0) { fresh = true; if (shrug == 0) for (int i = 0; i < 2; i++) al[i].t.localPosition = al[i].pos; if (reachW > 0 || reachW2 > 0) { Notda(0, dt); Notda(1, dt); Arms(); } return; }
        foreach (var b in all) b.was = b.t.localRotation; var hipWas = hips.t.localPosition; if (w < 1) for (int i = 0; i < 2; i++) { fw[i] = ft[i].t.position; fwR[i] = ft[i].t.rotation; }
        if (fresh) { for (int i = 0; i < N; i++) { x[i] = to.v[i]; vel[i] = 0; } fresh = false; foot[0] = Spot(0); foot[1] = Spot(1); bodyWas = transform.position; footT[0] = footT[1] = 1; }
        else if (dt > 0)
            for (int i = 0; i < N; i++)
            {
                float o = hz * Rate(i) * 2 * Mathf.PI, d = i >= 27 ? 1 : i >= 15 && i < 21 ? damp * .90f : i >= 9 && i < 12 ? damp * .94f : damp; int n = Mathf.CeilToInt(dt * o / .25f); float h = dt / n;
                for (int k = 0; k < n; k++) { vel[i] += ((to.v[i] - x[i]) * o * o - 2 * d * o * vel[i]) * h; x[i] += vel[i] * h; }
            }
        var body = transform.rotation; float t = Time.time, br = Mathf.Sin(t * 2.1f + folk.seed * 9);
        Pull(dt); float calm = hop > .001f ? 0 : 1 - Mathf.Clamp01(Mathf.Abs(x[1]) / .10f), st = folk.Stance * calm;      // 가만히 서 있을 땐 짝다리
        // 쪼그린 채 발을 떼면 디딘 발에 몸이 실림. 발이 뜬 만큼에서 바로 뽑아서 따로 안 출렁거림
        float U(int i) => footT[i] < 1 ? Mathf.Sin(footT[i] * Mathf.PI) : 0; float jo = Najeum, u0 = U(0) * jo, u1 = U(1) * jo;
        hips.t.localPosition = hips.pos + hips.t.parent.InverseTransformVector(transform.TransformVector(new Vector3(x[0] * tall + .014f * st + .015f * (u1 - u0), x[1] * tall + hop + br * .002f + .008f * Mathf.Max(u0, u1), x[2] * tall - Mathf.Max(0, pull.x) * .0012f)));
        Turn(hips, x[3], x[4] + pull.y * .15f, x[5] + 2.2f * st + 3 * (u0 - u1)); Turn(spine, x[6] + br * .6f + pull.x * .45f, x[7] + pull.y * .35f, x[8] - 1.9f * st + pull.z * .4f); Turn(chest, x[9] + br * 1.0f + pull.x * .55f, x[10] + pull.y * .50f, x[11] - 1.8f * st + pull.z * .6f); Turn(head, x[12] - br * .8f - pull.x * .5f, x[13] - pull.y * .8f, x[14] + 1.8f * st - pull.z * .6f);
        // 볼 데를 안 정해 줬으면 손 가는 데를 봄. 입에 넣을 때는 빼고
        var eye = look; float lk = lookW; if (lk <= 0 && (reachW > .2f || reachW2 > .2f)) { eye = reachW >= reachW2 ? reachW2 > .5f ? (reach + reach2) / 2 : reach : reach2; lk = .55f * Mathf.Max(reachW, reachW2) * Mathf.Clamp01(((eye - head.t.position).magnitude - .22f) / .12f); }
        seen = lw < .02f ? eye : Vector3.Lerp(seen, eye, 1 - Mathf.Exp(-13 * dt)); lw = Mathf.MoveTowards(lw, lk, dt * 5);
        if (lw > 0)
        {
            // 고개는 가슴에서 너무 안 꺾이게. 나머지는 눈이 있다 치고 봐줌
            var q = head.t.rotation * Quaternion.Inverse(head.rest); var c = chest.t.rotation * Quaternion.Inverse(chest.rest); var dir = seen - head.t.TransformPoint(Vector3.zero) - body * new Vector3(0, .11f, 0); var loc = Quaternion.Inverse(c) * dir.normalized;
            float yaw = Mathf.Clamp(Mathf.Atan2(loc.x, loc.z) * Mathf.Rad2Deg, -72, 72), pit = Mathf.Clamp(-Mathf.Asin(Mathf.Clamp(loc.y, -1, 1)) * Mathf.Rad2Deg, -48, 42);
            head.t.rotation = Quaternion.Slerp(q, c * Quaternion.Euler(pit, yaw, 0), lw) * head.rest;
        }
        Feet(dt); for (int i = 0; i < 2; i++)
        {
            if (shrug > 0) au[i].t.position += body * new Vector3(0, .045f * shrug, 0); al[i].t.localPosition = al[i].pos * (1 + .28f * shrug);
            float s = i == 0 ? 1 : -1; int h = 15 + i * 3, f = 27 + i * 3;
            Notda(i, dt); var at = transform.TransformPoint(Quaternion.Euler(0, pull.y * (1 - (i == 0 ? reachW : reachW2)), 0) * new Vector3(x[h] * tall, x[h + 1] * tall + hop, x[h + 2] * tall));      // 어깨가 비틀리면 노는 손도 같이 감
            if (i == 0) { if (shake > 0) at += body * new Vector3(Mathf.PerlinNoise(t * 21, 0) - .5f, Mathf.PerlinNoise(0, t * 24) - .5f, Mathf.PerlinNoise(t * 19, 7) - .5f) * shake; at = Vector3.Lerp(at, reach, reachW); } else at = Vector3.Lerp(at, reach2, reachW2);
            Lack[i] = Mathf.Max(0, (at - au[i].t.position).magnitude - aU - aF);
            Two(au[i], al[i], aUp[i], aFore[i], aU * (1 + .28f * shrug), aF, at, body * new Vector3(s * x[21 + i], -1, -x[23 + i]), x[25 + i] * s);
            // 발. 뒤꿈치를 들면 발끝으로 버팀
            float up = Mathf.Sin(footT[i] * Mathf.PI); float tip = x[33 + i] + 16 * up * (footT[i] < .5f ? 1 : .3f) + 24 * jo * Mathf.Clamp01(Vector3.Dot(Spot(i) - foot[i], transform.forward) / .12f), r = Mathf.Max(0, tip) * Mathf.Deg2Rad, toe = Mathf.Lerp(.088f, .116f, jo); var a = ankle[i] + new Vector3(x[f], x[f + 1] + hop, x[f + 2]); a.z += toe - toe * Mathf.Cos(r) + ankle[i].y * Mathf.Sin(r) ; a.y += toe * Mathf.Sin(r) + ankle[i].y * (Mathf.Cos(r) - 1);
            Two(lu[i], ll[i], lUp[i], lFore[i], lU, lF, transform.TransformPoint(a) + foot[i] - Spot(i) + Vector3.up * footH[i] * up, body * new Vector3(s * .16f + Mathf.Sin(x[35 + i] * Mathf.Deg2Rad) * .7f, .1f, 1), 0);
            ft[i].t.rotation = body * Quaternion.Euler(tip, x[35 + i] + s * 7 * Mathf.Max(0, -s * st), 0) * ft[i].rest;
        }
        if (w < 1)
        {
            // 앉을 땐 윗몸이 먼저 숙고 엉덩이가 내려감. 일어날 땐 엉덩이가 먼저 뜨고 등이 나중에 펴짐
            float k = Mathf.SmoothStep(0, 1, w), ku = Mathf.Lerp(k, Mathf.SmoothStep(0, 1, w / .78f), na), kn = Mathf.Lerp(w, Mathf.Clamp01((w - .14f) / .86f), na), kl = Mathf.SmoothStep(0, 1, kn); for (int i = 0; i < 2; i++) { fn[i] = ft[i].t.position; fnR[i] = ft[i].t.rotation; }
            for (int i = 0; i < all.Length; i++) { var b = all[i]; b.t.localRotation = Quaternion.Slerp(b.was, b.t.localRotation, i > 0 && i < 8 ? ku : kl); } hips.t.localPosition = Vector3.Lerp(hipWas, hips.t.localPosition, kl); Butim(kn, kl);
        }
    }

    // 자세를 섞는 동안 발 붙이기. 관절 각도만 섞으면 발목이 앞으로 밀리고 땅에 박혀서, 발 자리를 섞고 다리를 거기 다시 맞춤. 멀리 옮겨 딛는 발은 한 발씩 들어서
    readonly Vector3[] fw = new Vector3[2], fn = new Vector3[2]; readonly Quaternion[] fwR = new Quaternion[2], fnR = new Quaternion[2];
    void Butim(float kn, float kl)
    {
        var body = transform.rotation; float sc = transform.lossyScale.x, y0 = transform.position.y; float Far(int i) { var d = fn[i] - fw[i]; d.y = 0; return d.magnitude / sc; } float Badak(int i, Vector3 p, Quaternion r) { var q = r * Quaternion.Inverse(ft[i].rest); return p.y - y0 + sc * Mathf.Min((q * new Vector3(0, -ankle[i].y, .125f)).y, (q * new Vector3(0, -ankle[i].y, -.035f)).y); }      // 발바닥 제일 낮은 데
        int first = Far(0) >= Far(1) ? 0 : 1; for (int i = 0; i < 2; i++)
        {
            float a = Badak(i, fw[i], fwR[i]), b = Badak(i, fn[i], fnR[i]), one = hop < .01f && a < .03f && b < .03f ? Mathf.InverseLerp(.012f, .04f, Far(i)) : 0, u = Mathf.Clamp01(i == first ? kn / .58f : (kn - .42f) / .58f), k = Mathf.Lerp(kl, Mathf.SmoothStep(0, 1, u), one);
            var r = Quaternion.Slerp(fwR[i], fnR[i], k); var p = Vector3.Lerp(fw[i], fn[i], k); p.y += one * Mathf.Min(.035f, .008f + Far(i) * .3f) * sc * Mathf.Sin(u * Mathf.PI); float c = Badak(i, p, r), lo = Mathf.Min(0, Mathf.Lerp(a, b, k)); if (c < lo) p.y += lo - c;
            Vector3 h = lu[i].t.position, e = (p - h).normalized, pole = Vector3.ProjectOnPlane(ll[i].t.position - h, e) + body * new Vector3((i == 0 ? 1 : -1) * .004f, 0, .02f) * sc; Two(lu[i], ll[i], lUp[i], lFore[i], lU, lF, p, pole, 0); ft[i].t.rotation = r;
        }
    }

    // 발은 디딘 데 붙어 있다가, 몸이 멀어지면 한 발씩 떼서 따라옴. 서서 미끄러지지 않게
    readonly Vector3[] foot = new Vector3[2], footA = new Vector3[2]; readonly float[] footT = { 1, 1 }, footS = { .2f, .2f }, footH = new float[2]; Vector3 bodyWas; public event System.Action Step;
    [HideInInspector] public float quick = 4;      // 든 발이 따라가는 빠르기. 공 찰 때는 마우스를 그대로 따라가야 해서 올림
    public bool Down(int i) => footT[i] >= 1 && x[28 + i * 3] <= .06f && hop < .01f;
    Vector3 gv; float Najeum => hop > .01f ? 0 : Mathf.InverseLerp(.12f, .22f, -x[1]);      // 몸이 가는 빠르기, 쪼그린 정도
    // 몸이 가는 중이면 발은 그만큼 앞에 디딤. 지금 자리에 디디면 닿는 순간 벌써 뒤처져서 끌려가는 것처럼 보임
    Vector3 Ap_(int i) => gv.sqrMagnitude < .0064f || quick > 4 || hop > .01f ? default : Vector3.ClampMagnitude(gv * ((1 - footT[i]) * footS[i] + .10f), .10f) * Mathf.Lerp(.5f, 1, Najeum);
    Vector3 Spot(int i) { var p = transform.TransformPoint(new Vector3(ankle[i].x + x[27 + i * 3], 0, ankle[i].z + x[29 + i * 3])); p.y = transform.position.y; return p; }      // 자세대로면 발이 있을 자리
    void Feet(float dt)
    {
        float jo = Najeum; float Lag(int i) => (foot[i] - Spot(i) - Ap_(i)).magnitude; bool Up(int i) => x[28 + i * 3] > .06f;
        var at = transform.position; var go = at - bodyWas; go.y = 0; bodyWas = at; float speed = dt > 0 ? go.magnitude / dt : 0; if (speed > 6) gv = default; else if (dt > 0) gv = Vector3.Lerp(gv, go / dt, 1 - Mathf.Exp(-10 * dt));
        for (int i = 0; i < 2; i++)
        {
            foot[i].y = at.y; var to = Spot(i); if (hop > .01f || Lag(i) > .7f) { foot[i] = to; footT[i] = 1; continue; }
            if (Up(i)) { foot[i] = Vector3.MoveTowards(foot[i], to, dt * quick); footT[i] = 1; continue; }      // 자세가 들고 있는 발은 그냥 따라옴
            if (footT[i] < 1) { footT[i] = Mathf.Min(1, footT[i] + dt / footS[i]); foot[i] = Vector3.Lerp(footA[i], to + Ap_(i), Mathf.SmoothStep(0, 1, footT[i])); if (footT[i] >= 1 && footH[i] > .026f) Step?.Invoke(); }
        }
        int k; if (footT[0] < 1 && footT[1] < 1) return;
        if (footT[0] >= 1 && footT[1] >= 1) { float a = Lag(0), b = Lag(1); k = Mathf.Abs(a - b) < .01f ? Vector3.Dot(Spot(0) - foot[0], transform.right) >= 0 ? 0 : 1 : a > b ? 0 : 1; if (Lag(k) < (speed > .10f ? Mathf.Lerp(.055f, .085f, jo) : .03f)) return; }      // 가는 쪽 발부터
        else { k = footT[0] < 1 ? 1 : 0; if (Lag(k) < .17f || footT[1 - k] < Mathf.Lerp(.5f, .85f, jo)) return; }
        if (Up(k)) return; footA[k] = foot[k]; footT[k] = 0; footS[k] = Mathf.Lerp(Mathf.Clamp(.21f - Lag(k) * .35f, .12f, .20f), Mathf.Lerp(.24f, .17f, Mathf.InverseLerp(.2f, .8f, speed)), jo); footH[k] = Mathf.Lerp(Mathf.Clamp(.015f + Lag(k) * .22f, .02f, .055f), Mathf.Clamp(.018f + Lag(k) * .12f, .025f, .04f), jo);
    }

    // 마디 둘짜리(팔, 다리)를 to에 갖다 댐. pole은 팔꿈치나 무릎이 나갈 쪽
    // 걷거나 뛰는 도중에 손만 뻗기
    public Vector3 Eokkae(int i) => au[i].t.position; public float Pal => aU + aF;      // 어깨 자리, 어깨에서 손목까지
    public void Arms()
    {
        for (int i = 0; i < 2; i++) { float k = i == 0 ? reachW : reachW2; if (k <= 0) continue; float s = i == 0 ? 1 : -1; var now = al[i].t.position + al[i].t.rotation * Quaternion.Inverse(al[i].rest) * aFore[i] * aF; Two(au[i], al[i], aUp[i], aFore[i], aU * (1 + .28f * shrug), aF, Vector3.Lerp(now, i == 0 ? reach : reach2, Mathf.SmoothStep(0, 1, k)), transform.rotation * (w > .5f ? new Vector3(s * x[21 + i], -1, -x[23 + i]) : new Vector3(s * .7f, -1, -.35f)), 0); }
    }
    void Two(Bone u, Bone l, Vector3 uDir, Vector3 lDir, float a, float b, Vector3 to, Vector3 pole, float roll)
    {
        var body = transform.rotation; var from = u.t.position; var v = to - from; float d = Mathf.Clamp(v.magnitude, Mathf.Abs(a - b) + .02f, (a + b) * .997f); var dir = v.normalized; pole = Vector3.ProjectOnPlane(pole, dir).normalized;
        float c = Mathf.Clamp((a * a + d * d - b * b) / (2 * a * d), -1, 1); var mid = from + dir * (a * c) + pole * (a * Mathf.Sqrt(1 - c * c)); var end = from + dir * d;
        var q = Quaternion.FromToRotation(body * uDir, mid - from) * body; u.t.rotation = q * u.rest;
        var p = Quaternion.FromToRotation(q * lDir, end - mid) * q; l.t.rotation = Quaternion.AngleAxis(roll, (end - mid).normalized) * p * l.rest;
    }
}
