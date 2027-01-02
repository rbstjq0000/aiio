using UnityEngine;

// 주인공이 뛰어다니는 것만. 누르면 그 순간 몸이 가고, 자세는 사람이 만든 동작을 섞어서 따라감
// WASD 뛰기, Shift 전력 질주, Ctrl 걷기, Space 점프
[DefaultExecutionOrder(20)]
public partial class Ttwigi : MonoBehaviour
{
    public Transform cam; public AudioClip step;
    // 만지면서 맞출 숫자. 빠르기는 미터/초
    const float Walk = 1.25f, Run = 3.2f, Dash = 4.9f, Go = 24, Brake = 17, Back = 30, Air = 10;
    const float High = .58f, Up = 15, Top = 8.5f, Down = 21, Late = .10f, Early = .13f;      // 점프 높이, 오를 때랑 꼭대기랑 내릴 때 당기는 힘, 떨어지고도 뛸 수 있는 시간, 닿기 전에 미리 눌러도 되는 시간
    const float StepW = 1.02f, StepR = .60f, StepD = .73f;      // 보폭. 애라서 어른보다 짧고 잦게

    // 시험에서 손 대신 넣는 것
    public System.Func<(Vector2 m, bool dash, bool walk, bool jump)> bot; bool jumpWas, slowWas;

    // 놀이에서 얹는 것. 다 0이면 뛰기 판이랑 똑같음
    public bool low; const float LowV = 1.35f; float lowK, lowP; Dongjak crawl;      // low는 쪼그려 앉기. 움직이면 숙이고 살금살금
    public bool ice, tired, hold; public float wind, lunge, tap, pant, cover; public Vector3 tapAt, push; public float mud = 1;      // 얼음(그 자세 그대로), 숨차서 질주 안 됨, 덮치기 전에 팔 젖힘, 덮침, 한 손 뻗기, 헐떡임, 손 갈 자리. hold는 못 움직이게, cover는 눈 가리기, push는 몸 날리기
    [System.NonSerialized] public float hwi; [System.NonSerialized] public float? bom; [System.NonSerialized] public Vector2? ppa; /* 떼 놀이 중에는 놀이가 정한 빠르기(걷기, 뛰기) */ public static System.Func<Ttwigi, Gigu.Wi, bool> maka; public static System.Func<Ttwigi, Vector3, Vector3, Vector3> milchi;      // 기구 위에서 떠밀려 휘청(0~1), 그동안 볼 쪽. maka는 거기 못 올라감(자리가 참), milchi는 기구 위에서 서로 막기
    public void Face(Texture f, Texture shut) { block.SetTexture("_FaceMap", f); block.SetTexture("_BlinkMap", shut ? shut : f); }
    public void Around(float far) { ear.spatialBlend = 1; ear.rolloffMode = AudioRolloffMode.Linear; ear.minDistance = 1.2f; ear.maxDistance = far; }      // 멀면 작게, 온 쪽에서 들리게
    public void Put(Vector3 at, float yaw) { if (tam != null) { tam.End(); tam = null; foreach (var l in limb) { l.want = l.w = l.grip = 0; } ieoT = 9; } eoji = hoe = ssol = bibi = chak = 0; cc.enabled = false; transform.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0)); cc.enabled = true; vel = Vector3.zero; vy = 0; lastY = at.y; lastYaw = yaw; lead = false; Calm(); ice = tired = false; push = Vector3.zero; low = false; wind = lunge = tap = pant = cover = 0; stop = airK = 0; braking = turning = false; }

    CharacterController cc; public Vector3 vel; float vy, offGround, asked = 9, took, v0, landAt = 9, landHit, groundT; public bool ground = true; bool rising;
    float phase, speed, stop, turn, stopAt, yawRate, airK, idleT, fall0; bool braking, turning; int foot;
    struct Spr { public float x, v; public float To(float want, float hz, float damp, float dt) { float w = hz * 6.2832f; int n = Mathf.Max(1, Mathf.CeilToInt(dt / .006f)); float h = dt / n; for (int i = 0; i < n; i++) { v += ((want - x) * w * w - 2 * damp * w * v) * h; x += v * h; } return x; } }
    float still, digAt = 2.6f, dig, glance; int digFoot; Spr lean, bank, squash, headY, armY, tuftX; float climb, lastY, lastYaw, lastSpeed;

    // 뼈
    class B { public Transform t; public Quaternion rest; public Vector3 pos; } readonly B[] b = new B[Jase.N], legU = new B[2], legL = new B[2]; B tuft; readonly B[,] fin = new B[2, 5]; readonly Vector3[] curl = new Vector3[2], thumbD = new Vector3[2], thumbIn = new Vector3[2], thumbOut = new Vector3[2], armD = new Vector3[2], foreD = new Vector3[2];
    Vector3 hipRest; readonly Vector3[] ankleRest = new Vector3[2], legRest = new Vector3[2], thighDir = new Vector3[2], shinDir = new Vector3[2]; float thigh, shin, L; Transform model; Vector3 scale0; Renderer skin; MaterialPropertyBlock block; float blinkAt = 2;
    readonly Jase p = new Jase(), t0 = new Jase(), t1 = new Jase(), brake = new Jase(), brakeF = new Jase(); Dongjak idle, walk, jog, dash, up, land; AudioSource ear; ParticleSystem dust;

    void Awake()
    {
        cc = GetComponent<CharacterController>(); var inv = Quaternion.Inverse(transform.rotation); B G(string n) { foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name == n) return new B { t = t, rest = inv * t.rotation, pos = transform.InverseTransformPoint(t.position) }; return null; }
        string[] ns = { "Hips", "Spine", "Chest", "Head", "ArmUL", "ArmLL", "HandL", "ArmUR", "ArmLR", "HandR", "FootL", "FootR" }; for (int i = 0; i < Jase.N; i++) b[i] = G(ns[i]); tuft = G("Tuft"); hipRest = b[0].pos;
        for (int i = 0; i < 2; i++)
        {
            var s = i == 0 ? "L" : "R"; legU[i] = G("LegU" + s); legL[i] = G("LegL" + s); ankleRest[i] = b[Jase.Foot + i].pos; legRest[i] = legU[i].pos - hipRest; thighDir[i] = (legL[i].pos - legU[i].pos); shinDir[i] = ankleRest[i] - legL[i].pos; thigh = thighDir[i].magnitude; shin = shinDir[i].magnitude;
            var f = new[] { "IdxA", "IdxB", "FinA", "FinB", "Thumb" }; for (int k = 0; k < 5; k++) fin[i, k] = G(f[k] + s); var z = (fin[i, 2].pos - b[6 + 3 * i].pos).normalized; var side = Vector3.ProjectOnPlane(fin[i, 0].pos - fin[i, 2].pos, z).normalized; var palm = Vector3.Cross(side, z); if (Vector3.Dot(fin[i, 3].pos - fin[i, 2].pos, palm) < 0) palm = -palm; curl[i] = Vector3.Cross(z, palm);
            // 엄지. 다른 손가락이랑 같은 축이 뻗은 쪽. 쥐면 검지 위로 덮고, 풀면 손 옆에 붙임
            thumbD[i] = fin[i, 4].rest * (Quaternion.Inverse(fin[i, 2].rest) * (fin[i, 3].pos - fin[i, 2].pos)).normalized; thumbIn[i] = (z * .45f + palm * .65f - side * .45f).normalized; thumbOut[i] = (z * .85f + palm * .35f + side * .22f).normalized; armD[i] = (b[5 + 3 * i].pos - b[4 + 3 * i].pos).normalized; foreD[i] = (b[6 + 3 * i].pos - b[5 + 3 * i].pos).normalized;
        }
        L = thigh + shin; model = transform.GetChild(0); scale0 = model.localScale; skin = GetComponentInChildren<SkinnedMeshRenderer>(); block = new MaterialPropertyBlock();
        idle = Dongjak.Get("Idle_Loop"); walk = Dongjak.Get("Walk_Loop"); jog = Dongjak.Get("Jog_Fwd_Loop"); dash = Dongjak.Get("Sprint_Loop"); up = Dongjak.Get("Jump_Start"); land = Dongjak.Get("Jump_Land"); crawl = Dongjak.Get("Crouch_Fwd_Loop");
        ear = gameObject.AddComponent<AudioSource>(); ear.spatialBlend = 0; lastY = transform.position.y; lastYaw = transform.eulerAngles.y; Skid(brake); brakeF.Flip(brake);
    }

    // 급정거. 앞발 뒤꿈치로 버티고 엉덩이는 조금 빠지고 윗몸이랑 팔은 앞으로 쏠림. 자료에 없어서 직접 잡은 자세
    static void Skid(Jase a)
    {
        Quaternion E(float x, float y = 0, float z = 0) => Quaternion.Euler(x, y, z);
        a.hip = new Vector3(0, -.20f, -.13f); a.q[0] = E(-2, -20); a.q[1] = E(2, -12); a.q[2] = E(8, -4); a.q[3] = E(8, 0);
        a.q[4] = E(-38, 0, 40); a.q[5] = E(-38, 0, 40) * E(-52); a.q[6] = a.q[5] * E(12); a.q[7] = E(14, 0, -48); a.q[8] = E(14, 0, -48) * E(-58); a.q[9] = a.q[8] * E(14);
        a.ankle[0] = new Vector3(.05f, .03f, .46f); a.q[10] = E(-20, 6); a.ankle[1] = new Vector3(-.09f, .08f, -.26f); a.q[11] = E(28, -12); a.pole[0] = new Vector3(.12f, 0, 1).normalized; a.pole[1] = new Vector3(-.25f, 0, 1).normalized;
    }

    // ── 이야기 배우한테 얹기 ── 걷는 건 배우가 하고, 기구에 붙어 있는 동안만 이걸 켬. 얼굴이랑 말은 그대로 둠
    [System.NonSerialized] public bool mom; [System.NonSerialized] public Vector3? bogi; float boX, boY;      // mom이면 뼈만 움직임. bogi는 볼 데
    public void Kyeogi() { if (loc == null) Pal0(); Last(); enabled = true; cc.enabled = true; vel = Vector3.zero; vy = 0; ground = true; offGround = 0; lead = false; braking = turning = rising = false; stop = airK = 0; eoji = hoe = ssol = bibi = chak = 0; lastY = transform.position.y; lastYaw = transform.eulerAngles.y; jumpWas = slowWas = false; Ieo(.30f); }
    public void Kkeugi() { if (tam != null) { tam.End(); tam = null; } foreach (var l in limb) { l.want = l.w = l.grip = 0; } Deul_(); enabled = false; cc.enabled = false; if (loc != null) for (int i = 4; i < 10; i++) b[i].t.localPosition = loc[i]; model.localScale = scale0; transform.rotation = Quaternion.Euler(0, transform.eulerAngles.y, 0); }
    // 끄고 나서 배우 자세로 넘어갈 때 튀지 않게, 끄기 바로 앞 자세에서 짧게 섞음
    void Deul_() { var t = new Transform[16]; var q = new Quaternion[16]; for (int i = 0; i < 16; i++) { t[i] = Bone(i); q[i] = t[i].localRotation; } var late = new GameObject("자세 섞기").AddComponent<Late>(); float u = 0; late.go = () => { u += Time.deltaTime / .22f; if (u >= 1 || !this || enabled) { Destroy(late.gameObject); return; } float k = 1 - Ease(u); for (int i = 0; i < 16; i++) if (t[i]) t[i].localRotation = Quaternion.Slerp(t[i].localRotation, q[i], k); }; }
    // 화면이 캄캄할 때 앞부분을 미리 돌려 둠
    public static float Ppal; public void Ppalli(float sec) { bool m = ear.mute; ear.mute = true; Ppal = 1 / 30f; for (float a = 0; a < sec; a += Ppal) { Haru(Ppal); Kkul(Ppal); } Ppal = 0; ear.mute = m; ear.Stop(); }
    // 고개를 돌려서 봄. 뒤쪽이면 안 봄
    void Bogi_(float dt)
    {
        float x = 0, y = 0; var h = b[3].t; var R = h.rotation * Quaternion.Inverse(b[3].rest); if (bogi is Vector3 w) { var d = Quaternion.Inverse(R) * (w - h.position); y = Mathf.Atan2(d.x, d.z) * Mathf.Rad2Deg; x = -Mathf.Atan2(d.y, new Vector2(d.x, d.z).magnitude) * Mathf.Rad2Deg; if (Mathf.Abs(y) > 125) x = y = 0; y = Mathf.Clamp(y, -68, 68); x = Mathf.Clamp(x, -34, 40); }
        float k = 1 - Mathf.Exp(-6.5f * dt); boX = Mathf.Lerp(boX, x, k); boY = Mathf.Lerp(boY, y, k); if (Mathf.Abs(boX) + Mathf.Abs(boY) > .2f) h.rotation = R * Quaternion.Euler(boX, boY, 0) * b[3].rest;
    }

    void Update() => Haru(Mathf.Min(Time.deltaTime, .05f));
    void Haru(float dt)
    {
        if (dt <= 0) return; if (lead) { landAt += dt; offGround = 0; return; } Vector2 m; bool run, slow, held, press; if (tam != null && ice) return;
        if (bot != null) { var q = bot(); m = q.m; run = q.dash; slow = q.walk; held = q.jump; press = held && !jumpWas; jumpWas = held; }
        else
        {
            m = Pad.Move; var k = Pad.Kb; var g = Pad.Gm; run = k != null && k.shiftKey.isPressed || g != null && g.rightTrigger.isPressed; slow = k != null && k.ctrlKey.isPressed;
            press = k != null && k.spaceKey.wasPressedThisFrame || g != null && g.buttonSouth.wasPressedThisFrame; held = k != null && k.spaceKey.isPressed || g != null && g.buttonSouth.isPressed;
        }
        if (mijjik > 0) { mijjik = 0; press = held = true; } if (ice) { m = Vector2.zero; press = held = false; vel = Vector3.zero; } if (hold) { m = Vector2.zero; press = held = false; } if (tired) run = false;
        var f = cam ? Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized : Vector3.forward; var dir = f * m.y + Vector3.Cross(Vector3.up, f) * m.x; bool go = m.sqrMagnitude > .04f; var want = dir * (ppa is { } pp ? run ? pp.y : slow ? Mathf.Min(Walk, pp.x) : pp.x : run ? Dash : slow ? Walk : Run) * mud; if (low) want = dir.normalized * (go ? LowV : 0); Eojil(dt, ref want, ref go, ref dir); if (push.sqrMagnitude > .1f) { go = true; want = push; dir = push.normalized; }
        float s = vel.magnitude, face = go ? Vector3.Dot(vel, dir.normalized) : 0;

        // 놀이터 기구. 붙어 있는 동안은 그쪽이 몸을 옮김
        var gi = new In { dir = m.sqrMagnitude > .04f ? Vector3.ClampMagnitude(dir, 1) : Vector3.zero, m = m, run = run, down = slow, downP = slow && !slowWas, press = press, held = held }; slowWas = slow; if (hold) gi.press = false;
        if (tam != null) { var w = tam; w.age += dt; w.Tick(gi, dt); foreach (var l in limb) l.Tick(dt); if (tam != null) { offGround = 0; landAt += dt; return; } } else foreach (var l in limb) l.Tick(dt);
        if (tam == null && (press && ground && Jap(gi) || !ground && JapGong(gi, dt))) return;

        if (japW > 0) held = true;
        // 땅에서는 바로 붙고, 하늘에서는 조금만 틀 수 있음
        if (ground)
        {
            bool was = turning; turning = go && s > 1.6f && face < -.35f * s || turning && go && face < 0; if (turning && !was) { Plant(.9f); }
            if (!go && s > 2.2f && !braking && ssol <= 0) { braking = true; Plant(.55f); } if (go || s < .05f) braking = false;
            vel = Vector3.MoveTowards(vel, want, (ssol > 0 ? 3.6f + 4 * (go ? 1 : 0) : turning ? Back : go ? Go : Brake) * dt);
        }
        else vel = Vector3.MoveTowards(vel, go ? want : vel, Air * dt);

        // 점프. 떨어진 직후에도 되고, 닿기 조금 전에 눌러도 됨. 오래 누르면 높이 뜸
        asked = press ? 0 : asked + dt; offGround = ground ? 0 : offGround + dt;
        if (asked < Early && (ground || offGround < Late && !rising)) { v0 = vy = Mathf.Sqrt(2 * Up * High); asked = 9; ground = false; rising = true; offGround = Late; took = 0; squash.v += 1.6f; foot = Mathf.Repeat(phase, 1) < .5f ? 0 : 1; Puff(6); Sound(.30f, 1.25f); turning = braking = false; }
        took += dt; if (!ground) { float g = vy > 1.1f ? held || !rising ? Up : Up * 2.4f : vy > -1.1f && held ? Top : Down; vy -= g * dt; if (vy < 0) rising = false; } else vy = -3;
        var at = transform.position; cc.Move((vel + Vector3.up * vy) * dt); bool hit = cc.isGrounded && vy <= 0; if (!ground && vy < 0 && Gigu.Any && !ice && Dasi(at.y, gi)) return; if ((cc.collisionFlags & CollisionFlags.Above) != 0 && vy > 0) vy = 0;
        if (hit && !ground) { landHit = Mathf.Clamp01(-vy / 6f); landAt = 0; if (-vy > 6.6f) Nopi(gi, -vy); if (tam != null) return; if (landHit > .35f) { Puff((int)(4 + 10 * landHit)); Sound(.25f + .4f * landHit, .85f); squash.v -= 2.2f * landHit; } }
        if (!hit && ground && vy <= 0) vy = 0;      // 턱에서 걸어 내려감
        ground = hit; landAt += dt; var moved = Vector3.ProjectOnPlane(transform.position - at, Vector3.up) / dt; if (moved.magnitude < vel.magnitude * .7f) vel = Vector3.Lerp(vel, moved, 1 - Mathf.Exp(-20 * dt));      // 벽에 막히면 발도 멈춤

        // 몸은 가려는 쪽으로 돎. 많이 돌수록 빨리
        if (go && !(turning && face < -1.4f)) { float a = Mathf.DeltaAngle(transform.eulerAngles.y, Mathf.Atan2(dir.x, dir.z) * Mathf.Rad2Deg); float r = (ground ? 260 + Mathf.Abs(a) * 9 : 240) * dt; transform.Rotate(0, Mathf.Clamp(a, -r, r), 0); }
        if (transform.position.y < -5) { cc.enabled = false; transform.position = Vector3.up; cc.enabled = true; vel = Vector3.zero; }
    }

    void Plant(float loud) { foot = Mathf.Repeat(phase + .08f, 1) < .5f ? 0 : 1; stopAt = 0; Puff((int)(14 * loud)); Sfx.Play(ear, "sabak", .35f * loud, .85f); }
    void Sound(float v, float pitch) { if (step) { ear.pitch = pitch * Random.Range(.94f, 1.06f); ear.PlayOneShot(step, v); } }

    // 앞으로 굽은 것을 k만큼 폄. 가져온 동작이 어른 것이라 윗등이 너무 굽어 있음
    static Quaternion Up_(Quaternion q, float k) { var u = q * Vector3.up; return Quaternion.Euler(-Mathf.Atan2(u.z, u.y) * Mathf.Rad2Deg * k, 0, 0) * q; }
    static void Straight(Jase a, float hips, float chest) { a.q[0] = Up_(a.q[0], hips); a.q[1] = Up_(a.q[1], hips); a.q[2] = Up_(a.q[2], chest); }
    // 팔을 정한 쪽으로 돌림. 손은 팔뚝을 따라감
    void Arm(Jase a, int i, Vector3 up, Vector3 fore, float ku, float kf)
    {
        int o = 4 + 3 * i; var r = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(a.q[o] * armD[i], up), ku); for (int k = 0; k < 3; k++) a.q[o + k] = r * a.q[o + k];
        r = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(a.q[o + 1] * foreD[i], fore), kf); a.q[o + 1] = r * a.q[o + 1]; a.q[o + 2] = r * a.q[o + 2];
    }

    static float Ease(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); }

    void LateUpdate() => Kkul(Mathf.Min(Time.deltaTime, .05f));
    void Kkul(float dt)
    {
        if (dt <= 0) return; if (ice && ground) { if (!mom) skin.SetPropertyBlock(block); return; } if (tam != null && !tam.over) { TamLate(dt); return; } if (loc != null) for (int i = 4; i < 10; i++) b[i].t.localPosition = loc[i];      // 매달릴 때 으쓱한 어깨랑 늘인 팔을 제자리로
        speed = vel.magnitude; float fwd = Vector3.Dot(vel, transform.forward), v = ground ? speed : Mathf.Max(speed, .1f);
        // 걷기, 뛰기, 질주를 빠르기대로 섞음. 셋 다 0에서 같은 발이 나가 있어서 그대로 섞임
        float kw = Ease(v / .7f), kr = Ease((v - 1.35f) / 1.3f), kd = Ease((v - 3.4f) / 1.3f); float before = phase;
        float len = Mathf.Lerp(Mathf.Lerp(walk.pace * walk.time * StepW, jog.pace * jog.time * StepR, kr), dash.pace * dash.time * StepD, kd) * L;
        if (speed < .15f) phase = Mathf.Repeat(phase, 1) < .5f ? 0 : .5f; else if (ground) phase += speed / len * dt; 
        if (ground && speed > .5f && Mathf.Floor((phase - .10f) * 2) != Mathf.Floor((before - .10f) * 2)) { Sound(Mathf.Lerp(.12f, .34f, speed / Dash), Mathf.Lerp(.95f, 1.1f, speed / Dash)); if (speed > 4) Puff(3); }

        idleT += dt; idle.Loop(idleT / idle.time, p); Stand(p);
        walk.Loop(phase, t0); Wide(t0, StepW, 1); Straight(t0, 0, .6f); for (int i = 0; i < 2; i++) { var u = t0.q[4 + 3 * i] * armD[i]; Arm(t0, i, u, (u + new Vector3(0, -.12f, .22f)).normalized, 0, .7f); }
        jog.Loop(phase, t1); Wide(t1, StepR, .85f); Straight(t1, .35f, .66f); t0.To(t1, kr); dash.Loop(phase, t1); Wide(t1, StepD, .9f); Straight(t1, .30f, .50f); t0.To(t1, kd); p.To(t0, kw);
        // 애들은 뛸 때 팔꿈치를 더 접음
        for (int i = 0; i < 2; i++) { var q = p.q[4 + 3 * i]; var e = Quaternion.Inverse(q) * Quaternion.identity; var bend = q * Quaternion.Euler(-16 * kr, 0, 0) * Quaternion.Inverse(q); p.q[5 + 3 * i] = bend * p.q[5 + 3 * i]; p.q[6 + 3 * i] = bend * p.q[6 + 3 * i]; }

        // 가만히 못 있음. 두리번거리다가 가끔 발끝으로 땅을 팜
        still = speed < .1f && ground && landAt > .6f ? still + dt : 0; if (still <= 0) { digAt = 2.6f; } if (still > digAt + 1.9f) { digAt = still + Random.Range(3.5f, 7f); digFoot = 1 - digFoot; }
        dig = Mathf.MoveTowards(dig, still > digAt && still < digAt + 1.6f ? 1 : 0, dt / (still > 0 ? .28f : .08f)); glance = Mathf.MoveTowards(glance, still > .8f ? 1 : 0, dt / (still > 0 ? .5f : .1f));
        if (dig > 0) { float k = Ease(dig), w = Mathf.Sin((still - digAt) * 11); var o = Jase.Foot + digFoot; int o_ = digFoot; float sd = o_ == 0 ? 1 : -1; p.ankle[o_] = Vector3.Lerp(p.ankle[o_], new Vector3(.02f * sd, .15f + .03f * Mathf.Max(0, w), .10f + .13f * w), k); p.q[o] = Quaternion.Slerp(p.q[o], Quaternion.Euler(44 - 8 * w, 12 * sd, 0), k); p.hip.x -= .05f * sd * k; p.q[2] = Quaternion.Euler(7 * k, 0, 0) * p.q[2]; }

        // 급정거랑 뒤돌기
        bool st = ground && (braking && speed > .35f || turning); stopAt += dt; stop = Mathf.MoveTowards(stop, st ? 1 : 0, dt / (st ? .11f : .26f)); if (stop > 0) p.To(foot == 0 ? brake : brakeF, Ease(stop) * (turning ? 1 : .92f)); if (!st && stop > 0) p.ankle[1 - foot].y += .11f * Mathf.Sin(Ease(stop) * Mathf.PI);      // 다 서면 뒷발을 들어서 모음

        // 공중. 솟을 때 무릎을 끌어올리고 떨어질 때 다리를 뻗어 땅을 찾음
        airK = Mathf.MoveTowards(airK, ground || !rising && offGround < .07f && took > 1 ? 0 : 1, dt / (ground ? .09f : .06f));
        if (airK > 0) { float n = vy > 0 ? Mathf.Lerp(12, 4.5f, vy / Mathf.Max(v0, .1f)) : Mathf.Lerp(12, 40, -vy / 4.2f); up.At(n, t0); if (foot == 1) { t1.Flip(t0); t0.Set(t1); }
            // 달리다 뛰면 다리를 앞뒤로 쫙 벌림. 디딘 발이 뒤에 남음
            Straight(t0, 0, .6f); float leap = Mathf.Clamp01((speed - 1.2f) / 1.6f) * .9f, go = Mathf.Clamp01(.5f - .5f * vy / Mathf.Max(v0, .1f)), wide = Mathf.Sin(go * Mathf.PI);
            // 제자리 점프. 만세 하듯 두 팔을 던지고 발뒤꿈치를 뒤로 접었다가, 내려올 때 다리를 뻗음
            for (int i = 0; i < 2; i++)
            {
                float sd = i == 0 ? 1 : -1, tuck = Mathf.Sin(Mathf.Clamp01(go * 1.15f) * Mathf.PI), arm = Ease(go / .28f); t0.ankle[i] = new Vector3(.075f * sd, .04f + .36f * tuck, -.05f - .22f * tuck + .10f * Ease((go - .6f) / .4f)); t0.q[10 + i] = Quaternion.Euler(Mathf.Lerp(38, 12, Ease((go - .5f) / .5f)) + 16 * tuck, 10 * sd, 0); t0.pole[i] = new Vector3(.22f * sd, 0, 1).normalized;
                var hi = new Vector3(.72f * sd, .42f, .38f).normalized; var lo = new Vector3(.80f * sd, -.42f, .22f).normalized; float d = Ease((go - .45f) / .5f); Arm(t0, i, Vector3.Slerp(hi, lo, d), Vector3.Slerp(new Vector3(.40f * sd, .88f, .25f).normalized, new Vector3(.72f * sd, .12f, .55f).normalized, d), arm, arm);
            }
            t0.hip = new Vector3(0, -.02f, 0); t0.q[0] = Quaternion.Euler(Mathf.Lerp(-7, 9, go), 0, 0); t0.q[1] = Quaternion.Euler(Mathf.Lerp(-9, 11, go), 0, 0); t0.q[2] = Quaternion.Euler(Mathf.Lerp(-8, 14, go), 0, 0); t0.q[3] = Quaternion.Euler(Mathf.Lerp(-12, 16, go), 0, 0);
            if (leap > 0)
            {
                // 차고 나감 → 꼭대기에서 제일 크게 벌림 → 앞발을 내려 땅을 찾음. 한 자세로 굳어 있지 않게 내내 움직임
                float u = foot == 0 ? .5f : 0; int lead = 1 - foot; dash.Loop(u - .16f * (1 - go), t1); Wide(t1, .62f + .66f * wide, 0); Straight(t1, .3f, .5f); t1.hip.y = -.04f; t1.ankle[lead].y += .30f * Mathf.Sin(Mathf.Clamp01(go * 1.35f) * Mathf.PI); t1.ankle[foot].y += .16f * wide; var tip = Quaternion.Euler(Mathf.Lerp(-10, 9, go), 0, 0); for (int i = 0; i < 4; i++) t1.q[i] = tip * t1.q[i];
                float ls = lead == 0 ? 1 : -1; Arm(t1, lead, new Vector3(.80f * ls, .30f, -.35f).normalized, new Vector3(.75f * ls, .45f, .15f).normalized, .75f * wide, .6f * wide); Arm(t1, foot, new Vector3(-.45f * ls, .28f, .80f).normalized, new Vector3(-.15f * ls, .55f, .80f).normalized, .65f * wide, .5f * wide);
                t0.To(t1, leap); if (!ground) phase = u;
            }
            p.To(t0, Ease(airK)); }
        // 내려앉기. 뛰면서 닿으면 살짝만
        if (ground && landAt < .55f) { float n = 1 + landAt * 46; land.At(n, t0); if (foot == 1) { t1.Flip(t0); t0.Set(t1); } Straight(t0, .3f, .55f); p.To(t0, landHit * Mathf.Lerp(.72f, .18f, speed / 2.2f) * (1 - Ease((landAt - .09f) / .30f)) * Ease(landAt / .05f + .3f)); }

        lowK = Mathf.MoveTowards(lowK, low && ground ? 1 : 0, dt / .20f); if (lowK > 0) { lowP += speed / (crawl.pace * crawl.time * L) * dt; Jjogeu(t0); crawl.Loop(lowP, t1); Straight(t1, .1f, .35f); t1.hip.y -= .10f; t0.To(t1, Ease(speed / .6f)); p.To(t0, Ease(lowK)); }
        Oj_(dt); Deot(); EojiPose(dt); tam?.Pose(p, dt); Body(dt, fwd, kr); Bogi_(dt); Sonbal(dt); Blink();
    }

    // 가만히 서기. 발은 조금만 벌리고 팔은 툭 늘어뜨리고, 가끔 짝다리를 바꿈
    void Stand(Jase a)
    {
        float w = (float)System.Math.Tanh(3.2f * Mathf.Sin(idleT * .75f + .9f)); a.hip = new Vector3(.055f * w, a.hip.y * .3f - .012f, -.01f); a.ankle[0] = new Vector3(.055f, 0, .05f); a.ankle[1] = new Vector3(-.055f, 0, -.04f); a.q[10] = Quaternion.Euler(0, 12, 0); a.q[11] = Quaternion.Euler(0, -14, 0); a.pole[0] = new Vector3(.2f, 0, 1).normalized; a.pole[1] = new Vector3(-.2f, 0, 1).normalized;
        a.q[0] = Quaternion.Euler(0, 3 * w, 5 * w); a.q[1] = Quaternion.Euler(-2, 1 * w, -1 * w); a.q[2] = Quaternion.Euler(3 + 1.2f * Mathf.Sin(idleT * 2.4f), -2 * w, -4 * w); for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1; Arm(a, i, new Vector3(.17f * sd, -1, -.04f + .02f * Mathf.Sin(idleT * 1.1f + i)).normalized, new Vector3(.07f * sd, -1, .17f).normalized, 1, 1); }
    }

    // 쪼그려 앉기. 무릎을 끌어안고 고개만 내밀어 봄
    void Jjogeu(Jase a)
    {
        float w = Mathf.Sin(idleT * 2.1f); a.hip = new Vector3(0, -.66f + .006f * w, -.16f); a.q[0] = Quaternion.Euler(10, 0, 0); a.q[1] = Quaternion.Euler(24, 0, 0); a.q[2] = Quaternion.Euler(30 + w, 0, 0); a.q[3] = Quaternion.Euler(4, 0, 0);
        for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1; a.ankle[i] = new Vector3(.04f * sd, .05f, .03f + .05f * sd); a.q[10 + i] = Quaternion.Euler(14, 12 * sd, 0); a.pole[i] = new Vector3(.20f * sd, .25f, 1).normalized; Arm(a, i, new Vector3(.34f * sd, -.62f, .72f).normalized, new Vector3(-.62f * sd, -.12f, .66f).normalized, 1, 1); }
    }

    // 기구 위에서 손 뻗기랑 휘청. 팔이랑 윗몸만
    void Deotpal(Jase p)
    {
        if (hwi > 0) { float k = Ease(hwi), a = Mathf.Sin(Time.time * 17) * k; p.q[1] = Quaternion.Euler(16 * k, 0, 12 * a) * p.q[1]; p.q[2] = Quaternion.Euler(12 * k, 0, 10 * a) * p.q[2]; for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1, w = Mathf.Sin(Time.time * 19 + i * 2.6f); Arm(p, i, new Vector3(.86f * sd, .25f + .55f * w, .25f).normalized, new Vector3(.80f * sd, .35f + .6f * w, .40f).normalized, k, k); } }
        if (lunge > 0) { float k = Ease(lunge); p.q[1] = Quaternion.Euler(20 * k, 0, 0) * p.q[1]; p.q[2] = Quaternion.Euler(18 * k, 0, 0) * p.q[2]; p.q[3] = Quaternion.Euler(-16 * k, 0, 0) * p.q[3]; for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1; Arm(p, i, new Vector3(.16f * sd, .05f, 1).normalized, new Vector3(.02f * sd, .12f, 1).normalized, k, k); } }
    }
    // 놀이 몸짓을 위에 얹음
    void Deot()
    {
        if (pant > 0) { float w = Mathf.Sin(Time.time * 13); p.q[1] = Quaternion.Euler((7 + 2 * w) * pant, 0, 0) * p.q[1]; p.q[2] = Quaternion.Euler((13 + 5 * w) * pant, 0, 0) * p.q[2]; }
        if (wind > 0) { float k = Ease(wind); p.hip.y -= .13f * k; for (int i = 0; i < 4; i++) p.q[i] = Quaternion.Euler((i == 0 ? 5 : i == 3 ? -4 : 9) * k, 0, 0) * p.q[i]; for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1; Arm(p, i, new Vector3(.80f * sd, .10f, -.50f).normalized, new Vector3(.55f * sd, .72f, .10f).normalized, k, k); } }
        if (lunge > 0) { float k = Ease(lunge); p.hip.y -= .10f * k; for (int i = 0; i < 4; i++) p.q[i] = Quaternion.Euler((i == 0 ? 12 : i == 3 ? 6 : 24) * k, 0, 0) * p.q[i]; for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1; Arm(p, i, new Vector3(.20f * sd, .02f, 1).normalized, new Vector3(.02f * sd, .10f, 1).normalized, k, k); } }
        if (cover > 0) { float k = Ease(cover); p.q[3] = Quaternion.Slerp(p.q[3], Quaternion.Euler(24, 0, 0), k); p.q[2] = Quaternion.Euler(12 * k, 0, 0) * p.q[2]; for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1; Arm(p, i, new Vector3(.32f * sd, -.12f, .90f).normalized, new Vector3(-.42f * sd, .86f, -.12f).normalized, k, k); } }
        if (tap > 0) { var d = transform.InverseTransformPoint(tapAt) - b[4].pos; int i = transform.InverseTransformPoint(tapAt).x > 0 ? 0 : 1; d = transform.InverseTransformPoint(tapAt) - b[4 + 3 * i].pos; d.Normalize(); float k = Ease(tap); p.q[2] = Quaternion.Euler(0, (i == 0 ? -20 : 20) * k, 0) * p.q[2]; Arm(p, i, d, d, k, k); }
    }

    // 보폭이랑 몸이 오르내리는 폭
    static void Wide(Jase a, float z, float y) { a.ankle[0].z *= z; a.ankle[1].z *= z; a.hip.y *= y; a.hip.z *= z; }

    void Body(float dt, float fwd, float kr)
    {
        // 속도가 붙으면 앞으로, 멈추면 뒤로. 돌 때는 안쪽으로 기울고, 끝에서 한 번 출렁
        float yaw = transform.eulerAngles.y, acc = Mathf.Clamp((fwd - lastSpeed) / dt, -26, 26); lastSpeed = fwd; yawRate = Mathf.Lerp(yawRate, Mathf.DeltaAngle(lastYaw, yaw) / dt, 1 - Mathf.Exp(-16 * dt)); lastYaw = yaw;
        float le = lean.To(ground ? acc * (acc < 0 ? .30f : .50f) : 0, 2.3f, .55f, dt), ba = tam != null && tam.bank < 90 ? bank.x = tam.bank : bank.To(ground ? Mathf.Clamp(-yawRate * .035f * Mathf.Clamp01(speed / 2.5f), -17, 17) : 0, 2.4f, .55f, dt), sq = squash.To(0, 4.2f, .38f, dt);
        float y = transform.position.y; if (ground && Mathf.Abs(y - lastY) < .3f) climb += lastY - y; climb *= Mathf.Exp(-14 * dt); lastY = y;
        model.localScale = Vector3.Scale(scale0, new Vector3(1 - sq * .5f, 1 + sq, 1 - sq * .5f));

        var body = transform.rotation; var tilt = Quaternion.Euler(le, 0, ba); var hip = hipRest + p.hip * L; hip = tilt * hip + Vector3.up * climb; for (int i = 0; i < Jase.Foot; i++) p.q[i] = tilt * p.q[i];
        float run_ = ground ? kr * (1 - stop) : 0;
        // 고개는 앞을 봄. 돌 때는 몸보다 먼저 감
        float hy = headY.To(Mathf.Clamp(yawRate * .10f, -38, 38), 3.2f, .7f, dt); p.q[3] = Quaternion.Slerp(p.q[3], Quaternion.Euler(4 + 3.5f * Mathf.Sin(phase * 12.566f + 1.2f) * run_ + dig * 24 + (Mathf.PerlinNoise(Time.time * .4f, 3) - .5f) * 16 * glance, hy + Look_() * glance * (1 - dig), ba * .3f + 3.5f * Mathf.Sin(phase * 6.283f) * run_), .72f);

        // 달릴 때 두 발이 다 뜨는 높이를 반으로 줄임. 안 그러면 달에서 뛰는 것처럼 붕 뜸
        float up_ = 9; for (int i = 0; i < 2; i++) up_ = Mathf.Min(up_, ankleRest[i].y + p.ankle[i].y * L + Mathf.Min((p.q[10 + i] * new Vector3(0, -ankleRest[i].y, .125f)).y, (p.q[10 + i] * new Vector3(0, -ankleRest[i].y, -.035f)).y)); up_ = ground ? Mathf.Max(0, up_) * .55f : 0; hip.y -= up_; p.ankle[0].y -= up_ / L; p.ankle[1].y -= up_ / L;

        b[0].t.SetPositionAndRotation(transform.TransformPoint(hip), body * p.q[0] * b[0].rest); for (int i = 1; i < Jase.Foot; i++) b[i].t.rotation = body * p.q[i] * b[i].rest;
        for (int i = 0; i < 2; i++)
        {
            // 다리. 발목 자리를 정하고 무릎을 거기 맞춤. 발바닥은 땅을 안 뚫음
            var root = hip + p.q[0] * legRest[i]; var foot = p.q[Jase.Foot + i]; var an = ankleRest[i] + p.ankle[i] * L; float low = Mathf.Min((foot * new Vector3(0, -ankleRest[i].y, .125f)).y, (foot * new Vector3(0, -ankleRest[i].y, -.035f)).y) + an.y; if (ground && low < 0) an.y -= low;
            var d = an - root; float far = Mathf.Clamp(d.magnitude, Mathf.Abs(thigh - shin) + .03f, L * .998f); var e = d.normalized; var pole = Vector3.ProjectOnPlane(p.pole[i], e).normalized; float c = Mathf.Clamp((thigh * thigh + far * far - shin * shin) / (2 * thigh * far), -1, 1); var knee = root + e * (thigh * c) + pole * (thigh * Mathf.Sqrt(1 - c * c)); an = root + e * far;
            Quaternion Aim(Vector3 to, Vector3 from) => Quaternion.LookRotation(to, pole) * Quaternion.Inverse(Quaternion.LookRotation(from, Vector3.forward));
            legU[i].t.rotation = body * Aim(knee - root, thighDir[i]) * legU[i].rest; legL[i].t.rotation = body * Aim(an - knee, shinDir[i]) * legL[i].rest; b[Jase.Foot + i].t.rotation = body * foot * b[Jase.Foot + i].rest;
            // 손가락. 뛸 땐 주먹을 가볍게 쥐고 공중에선 폄
            float k = Mathf.Lerp(Mathf.Lerp(15, 60, kr), 10, Mathf.Max(Mathf.Max(airK, stop), Mathf.Max(lunge, tap))); var h = body * p.q[6 + 3 * i]; for (int n = 0; n < 5; n++) { if (n == 4) { fin[i, 4].t.rotation = h * Quaternion.FromToRotation(thumbD[i], Vector3.Slerp(thumbOut[i], thumbIn[i], (k - 15) / 45)) * fin[i, 4].rest; continue; } float a = (n & 1) == 1 ? k * 1.5f : k; fin[i, n].t.rotation = h * Quaternion.AngleAxis(a, curl[i]) * fin[i, n].rest; }
        }
        if (tuft != null) tuft.t.rotation = body * p.q[3] * Quaternion.Euler(tuftX.To(Mathf.Clamp(-vy * (ground ? 0 : 7) - acc * 1.2f - speed * 5, -50, 40), 3.6f, .18f, dt), 0, ba) * tuft.rest;
    }

    // 두리번. 한 곳을 잠깐 보다가 휙 옮김
    float Look_() { float u = Time.time / 1.7f, n = Mathf.Floor(u); float At(float k) => (Mathf.Repeat(Mathf.Sin(k * 12.99f) * 437.5f, 1) - .5f) * 96; return Mathf.Lerp(At(n - 1), At(n), Ease((u - n) / .16f)); }

    void Puff(int n)
    {
        if (!Stuff.One) return; if (!dust)
        {
            dust = new GameObject("발먼지").AddComponent<ParticleSystem>(); dust.Stop(); var m = dust.main; m.playOnAwake = false; m.loop = false; m.startLifetime = .5f; m.startSpeed = .6f; m.startSize = new ParticleSystem.MinMaxCurve(.05f, .14f); m.startColor = new Color(.86f, .80f, .70f, .36f); m.simulationSpace = ParticleSystemSimulationSpace.World; m.gravityModifier = -.02f; var e = dust.emission; e.enabled = false; var sh = dust.shape; sh.shapeType = ParticleSystemShapeType.Circle; sh.radius = .08f; sh.rotation = new Vector3(-90, 0, 0);
            var z = dust.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, .5f, 1, 1.7f)); var c = dust.colorOverLifetime; c.enabled = true; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) }); c.color = g; dust.GetComponent<ParticleSystemRenderer>().sharedMaterial = Stuff.One.puffMat;
        }
        dust.transform.position = transform.position + Vector3.up * .03f + vel.normalized * .10f; dust.Emit(n);
    }
}
