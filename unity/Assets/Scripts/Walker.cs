using UnityEngine;
using UnityEngine.InputSystem;

// 주인공 걷기. WASD나 화살표, 패드 왼쪽 막대. Shift나 패드 A를 누르면 투스텝
[RequireComponent(typeof(CharacterController))]
public class Walker : MonoBehaviour
{
    public FolkAnim anim;
    public Transform cam;
    public float walkSpeed = 1.35f, runSpeed = 2.9f;
    public AudioClip[] steps;
    public AudioSource feet;
    [HideInInspector] public Vector2 drift; [HideInInspector] public float slip;      // 어지러울 때 옆으로 쏠리는 만큼, 바닥이 미끄러운 만큼
    [System.NonSerialized] public Vector3 gati; [System.NonSerialized] public float dolM = 560;      // 어깨동무나 기차로 붙은 애들이 끄는 쪽, 도는 빠르기
    [System.NonSerialized] public System.Func<bool> tada;      // 인라인처럼 다른 것을 타는 중이면 거기서 움직이고 true
    [HideInInspector] public bool busy;   // 물건 만지는 중. 이때는 물건이 몸을 움직임

    CharacterController cc; float kkin;
    [System.NonSerialized] public Vector3 vel; float fall, skid; ParticleSystem dust;

    // 발밑에 먼지 조금. 집 안에서는 안 남
    void Puff()
    {
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name is "Jip" or "Gyo" || !Stuff.One) return;
        if (!dust)
        {
            dust = new GameObject("발먼지").AddComponent<ParticleSystem>(); dust.Stop(); var m = dust.main; m.playOnAwake = false; m.loop = false; m.startLifetime = .55f; m.startSpeed = .5f; m.startSize = new ParticleSystem.MinMaxCurve(.05f, .13f); m.startColor = new Color(.86f, .80f, .70f, .34f); m.simulationSpace = ParticleSystemSimulationSpace.World; m.gravityModifier = -.02f; var e = dust.emission; e.enabled = false; var sh = dust.shape; sh.shapeType = ParticleSystemShapeType.Circle; sh.radius = .07f; sh.rotation = new Vector3(-90, 0, 0);
            var z = dust.sizeOverLifetime; z.enabled = true; z.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, .5f, 1, 1.7f)); var c = dust.colorOverLifetime; c.enabled = true; var g = new Gradient(); g.SetKeys(new[] { new GradientColorKey(Color.white, 0) }, new[] { new GradientAlphaKey(1, 0), new GradientAlphaKey(0, 1) }); c.color = g; dust.GetComponent<ParticleSystemRenderer>().sharedMaterial = Stuff.One.puffMat;
        }
        dust.transform.position = transform.position + Vector3.up * .03f + vel.normalized * .06f; dust.Emit(9);
    }

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (anim && feet && steps.Length > 0)
            anim.Step += () => { feet.pitch = Random.Range(.92f, 1.1f); feet.PlayOneShot(steps[Random.Range(0, steps.Length)], Random.Range(.35f, .5f)); };
    }

    void Update()
    {
        if (tada != null && tada()) { fall = 0; return; }
        if (busy) { vel = Vector3.zero; fall = 0; return; }
        var m = Vector2.zero; bool run = false;
        var k = Pad.Kb;
        if (k != null)
        {
            if (k.wKey.isPressed || k.upArrowKey.isPressed) m.y += 1;
            if (k.sKey.isPressed || k.downArrowKey.isPressed) m.y -= 1;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) m.x += 1;
            if (k.aKey.isPressed || k.leftArrowKey.isPressed) m.x -= 1;
            run = k.shiftKey.isPressed;
        }
        var g = Pad.Gm;
        if (g != null) { var s = g.leftStick.ReadValue(); if (s.magnitude > .15f) m += s; run |= g.buttonSouth.isPressed; }
        if (m.sqrMagnitude > .04f) m += drift; m = Vector2.ClampMagnitude(m, 1);

        var f = cam ? Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized : Vector3.forward;
        var want = f * m.y + Vector3.Cross(Vector3.up, f) * m.x; if (dolM < 560) { want = Vector3.ClampMagnitude(want + gati, 1.12f); if (want.magnitude > .05f) { float y = transform.eulerAngles.y, d = Mathf.Clamp(Mathf.DeltaAngle(y, Mathf.Atan2(want.x, want.z) * Mathf.Rad2Deg), -34, 34); want = Quaternion.Euler(0, y + d, 0) * Vector3.forward * want.magnitude; } } want *= run ? runSpeed : walkSpeed;
        // 뛰다가 멈추거나 확 돌면 발이 조금 밀림
        float was_ = vel.magnitude; bool turn = was_ > 2f && Vector3.Dot(vel, want) < -.2f * was_ * want.magnitude, brake = was_ > 2.2f && want.sqrMagnitude < .01f; if ((turn || brake) && skid <= 0) { skid = .30f; if (feet) Sfx.Play(feet, "sabak", brake ? .30f : .42f, .8f); if (anim) Puff(); } skid = Mathf.MoveTowards(skid, 0, Time.deltaTime);
        vel = Vector3.MoveTowards(vel, want, (skid > 0 ? 9.5f : want.sqrMagnitude > vel.sqrMagnitude ? 9 : 13) * (1 - .86f * slip) * Time.deltaTime);
        if (vel.sqrMagnitude > .02f && !(skid > .12f && Vector3.Dot(vel, transform.forward) > .5f && want.sqrMagnitude < .01f))
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(vel), dolM * Time.deltaTime);

        fall = cc.isGrounded ? -1 : fall - 14 * Time.deltaTime;
        var was = transform.position;
        cc.Move((vel + Vector3.up * fall) * Time.deltaTime);
        // 글쇠를 누르는데 한참 안 움직이면 어디 낀 것
        if (want.magnitude > .5f && Vector3.ProjectOnPlane(transform.position - was, Vector3.up).magnitude < .1f * Time.deltaTime) { if ((kkin += Time.deltaTime) > .9f) { kkin = -1.5f; if (Kkim.Ppaegi(cc, null, "걷다가", out var ppa)) { cc.enabled = false; transform.position = ppa; cc.enabled = true; } } } else kkin = Mathf.Min(0, kkin + Time.deltaTime);
        // 벽에 막히면 발도 멈춤
        var moved = Vector3.ProjectOnPlane(transform.position - was, Vector3.up).magnitude / Mathf.Max(Time.deltaTime, 1e-4f);
        if (anim) anim.speed = Mathf.Min(vel.magnitude, moved * 1.05f);
    }
}
