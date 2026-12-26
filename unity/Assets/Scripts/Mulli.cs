using UnityEngine;

// 살짝 늦게 따라오는 몸. 엉덩이랑 손발 자리는 Acting이 잡은 자세 그대로고, 고개랑 다리만 관절 물리로 조금 흔들림
// 온몸을 물리에 맡기는 건 해 보고 뺌(2026-12-26 사용자: 동작은 깔끔하게, 게임성으로 승부)
[DefaultExecutionOrder(60)]
public class Mulli : MonoBehaviour
{
    public static Mulli Of(Acting a) { var m = a.GetComponent<Mulli>(); if (!m) { m = a.gameObject.AddComponent<Mulli>(); m.me = a; m.Make(); } return m; }
    const int N = 7; static readonly int[] Up = { -1, 0, 1, 0, 0, 3, 4 }, BoneOf = { 0, 2, 3, 8, 9, 10, 11 };      // 골반, 윗몸, 머리, 허벅지 둘, 종아리 둘
    static readonly float[] Mass = { 6, 7, 3.6f, 3.2f, 3.2f, 2.2f, 2.2f }, Stiff = { 0, 900, 110, 420, 420, 150, 150 }, Heft = { 1, .42f, .06f, .17f, .17f, .05f, .05f }, Mid = { 0, .14f, .17f, -.10f, -.10f, -.13f, -.13f };
    Acting me; Transform[] bone; Quaternion[] rest; Vector3[] at; readonly Rigidbody[] rb = new Rigidbody[N]; readonly ConfigurableJoint[] jo = new ConfigurableJoint[N]; readonly Quaternion[] A = new Quaternion[N], rel = new Quaternion[N], held = new Quaternion[N]; readonly float[] amt = new float[N];
    bool on; float w, power = .5f; Vector3 p0, p1; Quaternion q0, q1; float t0, t1; static int busy; static float step0;

    void Make()
    {
        me.Parts(out bone, out rest, out at); var root = new GameObject("늦게 오는 몸").transform; float k = transform.lossyScale.x; for (int i = 0; i < N; i++)
        {
            var g = new GameObject("몸" + i); g.transform.SetParent(root); g.transform.SetPositionAndRotation(transform.TransformPoint(Bind(i)), transform.rotation); var r = rb[i] = g.AddComponent<Rigidbody>(); r.mass = Mass[i]; r.centerOfMass = new Vector3(0, Mid[i] * k, 0); r.inertiaTensor = Vector3.one * (Heft[i] * .6f); r.interpolation = RigidbodyInterpolation.Interpolate; r.solverIterations = 16; r.maxAngularVelocity = 20; r.isKinematic = true; if (i == 0) continue;
            var j = jo[i] = g.AddComponent<ConfigurableJoint>(); j.connectedBody = rb[Up[i]]; j.anchor = Vector3.zero; j.axis = Vector3.right; j.secondaryAxis = Vector3.up; j.autoConfigureConnectedAnchor = false; j.connectedAnchor = (Bind(i) - Bind(Up[i])) * k; j.xMotion = j.yMotion = j.zMotion = ConfigurableJointMotion.Locked; j.enablePreprocessing = false; j.rotationDriveMode = RotationDriveMode.Slerp;
        }
    }
    Vector3 Bind(int i) => at[i == 1 ? 1 : BoneOf[i]];      // 윗몸은 허리뼈에서 꺾임
    void Read() { for (int i = 0; i < N; i++) A[i] = bone[BoneOf[i]].rotation * Quaternion.Inverse(rest[BoneOf[i]]); for (int i = 1; i < N; i++) rel[i] = Quaternion.Inverse(A[Up[i]]) * A[i]; }
    void Place()
    {
        Read(); float k = transform.lossyScale.x; var p = new Vector3[N]; p[0] = bone[0].position; for (int i = 0; i < N; i++) { if (i > 0) p[i] = p[Up[i]] + A[Up[i]] * (Bind(i) - Bind(Up[i])) * k; rb[i].isKinematic = i == 0; rb[i].transform.SetPositionAndRotation(p[i], A[i]); rb[i].position = p[i]; rb[i].rotation = A[i]; if (i > 0) rb[i].linearVelocity = rb[i].angularVelocity = Vector3.zero; } p0 = p1 = p[0]; q0 = q1 = A[0]; t0 = t1 = Time.time;
    }
    // 윗몸, 고개, 다리가 얼마나 따라 흔들릴지(0~1)랑 버티는 힘. 매 프레임 불러도 됨
    public void Soft(float torso, float head, float legs, float pw = .5f) { amt[1] = torso; amt[2] = head; amt[3] = amt[4] = amt[5] = amt[6] = legs; power = pw; if (on) return; if (busy++ == 0) { step0 = Time.fixedDeltaTime; Time.fixedDeltaTime = .01f; } on = true; w = 1; Place(); }
    public void Stop() { if (!on) return; on = false; for (int i = 1; i < N; i++) held[i] = Quaternion.Inverse(rb[Up[i]].transform.rotation) * rb[i].transform.rotation; foreach (var r in rb) { if (!r.isKinematic) r.linearVelocity = r.angularVelocity = Vector3.zero; r.isKinematic = true; } if (--busy == 0) Time.fixedDeltaTime = step0; }
    void OnDestroy() { if (on && --busy == 0) Time.fixedDeltaTime = step0; }

    void FixedUpdate()
    {
        if (!on) return; float u = t1 > t0 ? Mathf.Clamp((Time.fixedTime - Time.fixedDeltaTime - t0) / (t1 - t0), 0, 1.5f) : 1; rb[0].MovePosition(Vector3.LerpUnclamped(p0, p1, u)); rb[0].MoveRotation(Quaternion.SlerpUnclamped(q0, q1, u));
        for (int i = 1; i < N; i++) { float k = Stiff[i] * power; jo[i].targetRotation = Quaternion.Inverse(rel[i]); jo[i].slerpDrive = new JointDrive { positionSpring = k, positionDamper = 1.1f * Mathf.Sqrt(k * Heft[i]), maximumForce = 4000 }; }
    }

    void LateUpdate()
    {
        if (!on) { if (w <= 0) return; w = Mathf.Max(0, w - Time.deltaTime / .25f); }
        Read(); if (on) { p0 = p1; q0 = q1; t0 = t1; p1 = bone[0].position; q1 = A[0]; t1 = Time.time; if (t0 == t1) t0 = t1 - .001f; if ((p1 - p0).sqrMagnitude > .16f) Place(); }
        float s = Mathf.SmoothStep(0, 1, w); var F = new Quaternion[N]; F[0] = A[0]; var spine = Quaternion.Inverse(A[0]) * (bone[1].rotation * Quaternion.Inverse(rest[1])); var t2 = new[] { Quaternion.Inverse(bone[10].rotation) * bone[12].rotation, Quaternion.Inverse(bone[11].rotation) * bone[13].rotation };
        for (int i = 1; i < N; i++) { var P = on ? Quaternion.Inverse(rb[Up[i]].transform.rotation) * rb[i].transform.rotation : held[i]; F[i] = F[Up[i]] * Quaternion.Slerp(rel[i], P, amt[i] * s); }
        bone[1].rotation = F[0] * Quaternion.Slerp(spine, Quaternion.Slerp(Quaternion.identity, Quaternion.Inverse(F[0]) * F[1], .5f), amt[1] * s) * rest[1]; for (int i = 1; i < N; i++) bone[BoneOf[i]].rotation = F[i] * rest[BoneOf[i]]; for (int i = 0; i < 2; i++) bone[12 + i].rotation = bone[10 + i].rotation * t2[i];
        if (me.reachW > 0 || me.reachW2 > 0) me.Arms();
    }
}
