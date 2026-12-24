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
    [HideInInspector] public bool busy;   // 물건 만지는 중. 이때는 물건이 몸을 움직임

    CharacterController cc;
    Vector3 vel; float fall;

    void Awake()
    {
        cc = GetComponent<CharacterController>();
        if (anim && feet && steps.Length > 0)
            anim.Step += () => { feet.pitch = Random.Range(.92f, 1.1f); feet.PlayOneShot(steps[Random.Range(0, steps.Length)], Random.Range(.35f, .5f)); };
    }

    void Update()
    {
        if (busy) { vel = Vector3.zero; fall = 0; return; }
        var m = Vector2.zero; bool run = false;
        var k = Keyboard.current;
        if (k != null)
        {
            if (k.wKey.isPressed || k.upArrowKey.isPressed) m.y += 1;
            if (k.sKey.isPressed || k.downArrowKey.isPressed) m.y -= 1;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) m.x += 1;
            if (k.aKey.isPressed || k.leftArrowKey.isPressed) m.x -= 1;
            run = k.shiftKey.isPressed;
        }
        var g = Gamepad.current;
        if (g != null) { var s = g.leftStick.ReadValue(); if (s.magnitude > .15f) m += s; run |= g.buttonSouth.isPressed; }
        m = Vector2.ClampMagnitude(m, 1);

        var f = cam ? Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized : Vector3.forward;
        var want = (f * m.y + Vector3.Cross(Vector3.up, f) * m.x) * (run ? runSpeed : walkSpeed);
        vel = Vector3.MoveTowards(vel, want, (want.sqrMagnitude > vel.sqrMagnitude ? 9 : 13) * Time.deltaTime);
        if (vel.sqrMagnitude > .02f)
            transform.rotation = Quaternion.RotateTowards(transform.rotation, Quaternion.LookRotation(vel), 560 * Time.deltaTime);

        fall = cc.isGrounded ? -1 : fall - 14 * Time.deltaTime;
        var was = transform.position;
        cc.Move((vel + Vector3.up * fall) * Time.deltaTime);
        // 벽에 막히면 발도 멈춤
        var moved = Vector3.ProjectOnPlane(transform.position - was, Vector3.up).magnitude / Mathf.Max(Time.deltaTime, 1e-4f);
        if (anim) anim.speed = Mathf.Min(vel.magnitude, moved * 1.05f);
    }
}
