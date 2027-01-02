using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

// 딱지치기 카메라. 자리는 전부 판 기준(x 주인공에서 덕배 쪽, y 위, z 가게 쪽). 느린 화면이어도 카메라는 제 속도로 움직임
[DefaultExecutionOrder(100)]
public class DdakCam : MonoBehaviour
{
    public Transform stage; public Volume blur; Camera cam; Vector3 p0, l0, p1, l1, fp, lp; float f0, f1, t = 1, sec = 1, shake, push, pushV, want, focus = 2, clock, drift = 1; Vector3 at; DepthOfField dof;

    void OnEnable() { hard = false; cam = GetComponent<Camera>(); if (blur && blur.profile.TryGet(out dof)) { } p0 = p1 = fp = stage.InverseTransformPoint(transform.position); l0 = l1 = lp = stage.InverseTransformPoint(transform.position + transform.forward * 2.5f); f0 = f1 = cam.fieldOfView; t = 1; ku = kuV = shake = push = pushV = back = sx = sy = 0; keep.Clear(); o = off = ov = Vector3.zero; at = l1; focus = 2.5f; }

    [System.NonSerialized] public bool fp1; [System.NonSerialized] public float roll;      // 몸이 기운 만큼 화면도 기움
    [System.NonSerialized] public bool clear;      // 뒤 흐림 끄기. 홀로그램은 깊이를 안 남겨서 같이 흐려짐
    bool hard; public void Cut() => hard = true;      // 바로 다음 To는 끊어서 넘어감
    public void To(Vector3 p, Vector3 look, float fov, float sec = .8f, float drift = 1) { if (hard) { hard = false; sec = 0; } p0 = fp; l0 = lp; f0 = Mathf.Lerp(f0, f1, S(t)); p1 = p; l1 = look; f1 = fov; this.sec = Mathf.Max(sec, .001f); t = sec <= 0 ? 1 : 0; if (sec <= 0) { cut = true; p0 = fp = p; l0 = lp = look; f0 = fov; } at = look; this.drift = drift; }
    public void Move(Vector3 p, Vector3 look) { p1 = p; l1 = look; at = look; }      // 가던 길이면 끝자리만, 다 왔으면 바로 그 자리로. 내 눈 시점에서 매 화면마다 부름
    [System.NonSerialized] public Vector3 off; Vector3 o, ov;   // 노는 자리가 옮겨 간 만큼 카메라도 따라감
    public void Shake(float k) { shake = Mathf.Min(1.2f, shake + k); }
    public void Punch(float k) { pushV -= k; }             // 화면이 확 당겨졌다 돌아옴
    float ku, kuV; public void Kung(float k) { kuV -= k; }      // 바닥이 쿵. 화면이 아래로 뚝 떨어졌다 튀어 오름
    public void Near(float k) { want = k; }                // 힘 모으는 동안 조금씩 다가감
    public void Focus(Vector3 p) { at = p; }
    // 화면 안에 꼭 들어와야 하는 자리들(세계). w는 화면 한가운데서 아래로 어디까지 내려가도 되는지(0~1). 벗어나려고 하면 옆으로 비키고, 그래도 안 되면 뒤로 물러남
    public readonly System.Collections.Generic.List<Vector4> keep = new System.Collections.Generic.List<Vector4>(); float back, sx, sy; bool cut;   // sec을 0으로 주면 장면을 딱 끊음
    void Frame(ref Vector3 p, Quaternion q, float fov, float dt, bool snap)
    {
        float ky = Mathf.Tan(fov * .5f * Mathf.Deg2Rad), kx = ky * cam.aspect * .94f, up = ky * .88f, ax = -99, bx = -99, ay = -99, b = 0, wx = 0, wy = 0; var inv = Quaternion.Inverse(q); var o = stage.TransformPoint(p);
        if (keep.Count > 0)
        {
            foreach (var k in keep) { var v = inv * ((Vector3)k - o); ax = Mathf.Max(ax, v.x / kx - v.z); bx = Mathf.Max(bx, -v.x / kx - v.z); ay = Mathf.Max(ay, v.y / up - v.z); } b = Mathf.Max(0, (ax + bx) / 2);
            foreach (var k in keep) { var v = inv * ((Vector3)k - o); float dn = ky * k.w; b = Mathf.Max(b, (up * ay - v.y - dn * v.z) / (up + dn)); }
            float ly = 99; foreach (var k in keep) { var v = inv * ((Vector3)k - o); ly = Mathf.Min(ly, v.y + ky * k.w * (v.z + b)); }
            float hx = kx * (ax - b), lx = kx * (b - bx), hy = up * (ay - b); wx = Mathf.Clamp(0, Mathf.Min(hx, lx), Mathf.Max(hx, lx)); wy = Mathf.Clamp(0, Mathf.Min(hy, ly), Mathf.Max(hy, ly));
        }
        float e = snap ? 1 : 1 - Mathf.Exp(-(b > back ? 14 : 4) * dt), f = snap ? 1 : 1 - Mathf.Exp(-10 * dt); back = Mathf.Lerp(back, b, e); sx = Mathf.Lerp(sx, wx, f); sy = Mathf.Lerp(sy, wy, f); p += Quaternion.Inverse(stage.rotation) * (q * new Vector3(sx, sy, -back));
    }

    static float S(float u) { u = Mathf.Clamp01(u); return u * u * u * (u * (6 * u - 15) + 10); }

    Vector2 turn; float idle, open_;
    void LateUpdate()
    {
        float dt = Mathf.Min(Real.Dt, .05f); clock += dt; t = Mathf.Min(1, t + dt / sec); float u = S(t); fp = Vector3.Lerp(p0, p1, u); lp = Vector3.Lerp(l0, l1, u); shake = Mathf.Max(0, shake - dt * 2.6f);
        pushV += ((want - push) * 90 - pushV * 13) * dt; push += pushV * dt; for (int i = 0; i < 3; i++) { kuV += (-ku * 1100 - kuV * 24) * dt / 3; ku += kuV * dt / 3; }
        float N(float a, float s) => Mathf.PerlinNoise(clock * s, a) - .5f;
        var p = Vector3.Lerp(fp, lp, push * .16f) + new Vector3(N(1, .35f), N(2, .3f) * .6f, N(3, .33f)) * .045f * drift; p.y += ku; o = cut ? off : Vector3.SmoothDamp(o, off, ref ov, .38f, 99, dt); var q = stage.rotation * Quaternion.LookRotation(lp - p); float k = shake * shake, view = Mathf.Lerp(f0, f1, u) * (1 - push * .05f); p += o; Frame(ref p, q, view, dt, cut); if (cut) { focus = Vector3.Dot(stage.TransformPoint(at) - stage.TransformPoint(p), q * Vector3.forward); cut = false; turn = Vector2.zero; }
        // 마우스로 손을 쓰는 동안이 아니면 제자리에서 둘러봄. 손을 쓰는 중에는 휠이나 왼쪽 Alt를 누르고 있을 때만. 손을 다시 쓰거나 한참 가만두면 돌아옴
        bool free = !Pad.Busy || Pad.Peek; open_ = free ? open_ + dt : 0; var look = free && (open_ > .55f || Pad.Peek) ? Pad.Look(dt) : Pad.LookStick(dt);      // 치던 손이 덜 멎은 걸로 화면이 휙 돌지 않게 잠깐 뒤에
        idle = look == Vector2.zero ? idle + dt : 0; if (look != Vector2.zero) turn += look; else if (!free || idle > 1.4f) turn = Vector2.Lerp(turn, Vector2.zero, 1 - Mathf.Exp(-(free ? 3 : 9) * dt)); if (Mathf.Abs(turn.x) > 180) turn.x -= 360 * Mathf.Sign(turn.x);
        if (turn.sqrMagnitude > .01f) { var e = q.eulerAngles; float up = Mathf.DeltaAngle(0, e.x); turn.y = Mathf.Clamp(turn.y, -28 - up, 72 - up); q = Quaternion.Euler(up + turn.y, e.y + turn.x, 0); }
        if (roll != 0) q *= Quaternion.Euler(0, 0, roll); q *= Quaternion.Euler(N(4, 26) * 5.5f * k, N(5, 26) * 5.5f * k, N(6, 22) * 7 * k); if (fp1) { var w = Son.sukF >= Time.frameCount - 1 ? Vector3.ClampMagnitude((Son.sukW - transform.right * Vector3.Dot(Son.sukW, transform.right) * .75f) * .7f, .11f) : Vector3.zero; Son.sukim = Vector3.Lerp(Son.sukim, w, 1 - Mathf.Exp(-7 * dt)); var bo = stage.TransformPoint(lp + o) - stage.TransformPoint(p); if (bo.magnitude > .25f && Son.sukim != Vector3.zero) q = Quaternion.LookRotation(bo - Son.sukim) * Quaternion.Inverse(Quaternion.LookRotation(bo)) * q; } transform.SetPositionAndRotation(stage.TransformPoint(p) + (fp1 ? Son.sukim : Vector3.zero), q); cam.fieldOfView = view;
        focus = Mathf.Lerp(focus, Vector3.Dot(stage.TransformPoint(at) - transform.position, transform.forward), 1 - Mathf.Exp(-9 * dt)); if (dof) { dof.focusDistance.Override(Mathf.Max(.2f, focus)); dof.aperture.Override(Mathf.Clamp(30 / (focus * focus), 4, 32)); } if (blur) blur.weight = clear ? 0 : Mathf.MoveTowards(blur.weight, turn.sqrMagnitude > 140 ? 0 : 1, dt * (turn.sqrMagnitude > 140 ? 5 : 2));
    }

    void OnDisable() { if (blur) blur.weight = 0; }
}
