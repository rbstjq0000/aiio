using UnityEngine;
using UnityEngine.InputSystem;

// 뒤따라가는 카메라. 마우스나 패드 오른쪽 막대로 돌리고 휠로 당김. Esc 누르면 마우스가 풀리고, 한 번 더 누르면 꺼짐
public class FollowCam : MonoBehaviour
{
    public Transform target;
    public Vector3 aim = new Vector3(0, 1.05f, 0);
    public float yaw = 180, pitch = 17, dist = 4.6f;
    public Vector2 yawLimit = new Vector2(132, 228), pitchLimit = new Vector2(3, 48), distLimit = new Vector2(2.2f, 9);
    public LayerMask walls = ~0;

    Vector3 at; float d;

    void Start() { if (target) at = target.position + aim; d = dist; Lock(true); Place(1000); }

    static void Lock(bool on) { Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None; Cursor.visible = !on; }

    void LateUpdate()
    {
        var m = Mouse.current; var g = Gamepad.current; var k = Keyboard.current;
        if (k != null && k.escapeKey.wasPressedThisFrame) { if (Cursor.lockState == CursorLockMode.Locked) Lock(false); else Application.Quit(); }
        if (m != null)
        {
            if (m.leftButton.wasPressedThisFrame) Lock(true);
            if (Cursor.lockState == CursorLockMode.Locked) { var v = m.delta.ReadValue(); yaw += v.x * .09f; pitch -= v.y * .07f; }
            dist -= Mathf.Clamp(m.scroll.ReadValue().y, -1, 1) * .45f;
        }
        if (g != null) { var v = g.rightStick.ReadValue(); yaw += v.x * 130 * Time.deltaTime; pitch -= v.y * 80 * Time.deltaTime; }
        yaw = Mathf.Clamp(yaw, yawLimit.x, yawLimit.y); pitch = Mathf.Clamp(pitch, pitchLimit.x, pitchLimit.y); dist = Mathf.Clamp(dist, distLimit.x, distLimit.y);
        Place(Time.deltaTime);
    }

    void Place(float dt)
    {
        if (!target) return;
        at = Vector3.Lerp(at, target.position + aim, 1 - Mathf.Exp(-9 * dt));
        var back = Quaternion.Euler(pitch, yaw, 0) * Vector3.back;
        float want = dist;
        if (Physics.SphereCast(at, .16f, back, out var h, dist, walls, QueryTriggerInteraction.Ignore)) want = Mathf.Max(.9f, h.distance);
        d = want < d ? Mathf.Lerp(d, want, 1 - Mathf.Exp(-20 * dt)) : Mathf.Lerp(d, want, 1 - Mathf.Exp(-3 * dt));
        transform.SetPositionAndRotation(at + back * d, Quaternion.Euler(pitch, yaw, 0));
    }
}
