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

    // 물건 만질 때 카메라가 가 있을 자리. 비우면 다시 따라다님. near는 앉았을 때처럼 조금 다가가기(0~1)
    [HideInInspector] public Pose shot; [HideInInspector] public float shotFov = 40, near, snug = 3.1f, roll; [HideInInspector] public bool shooting, still, locked, ghost, tilt;
    Vector3 at; float d, mix, close, fov; Camera cam;

    // 놀이 카메라한테 넘겨줬다가 그 자리에서부터 다시 따라감
    public void Back(Vector3 p, Quaternion r, float f) { shot = new Pose(p, r); shotFov = f; mix = 1; shooting = false; enabled = true; }

    void Awake() { cam = GetComponent<Camera>(); fov = cam.fieldOfView; }
    void Start() { cam = GetComponent<Camera>(); fov = cam.fieldOfView; if (target) at = target.position + aim; d = dist; Lock(true); Place(1000); }

    // 새 자리로 옮겨졌을 때 미끄러지지 않고 바로 붙음
    public void Jump() { yaw = Mathf.Clamp(yaw, yawLimit.x, yawLimit.y); at = target.position + aim; d = dist; mix = 0; Place(1000); }

    static void Lock(bool on) { Cursor.lockState = on ? CursorLockMode.Locked : CursorLockMode.None; Cursor.visible = !on; }

    void LateUpdate()
    {
        var m = Mouse.current; var g = Gamepad.current; var k = Keyboard.current;
        if (k != null && k.escapeKey.wasPressedThisFrame && !still) { if (Cursor.lockState == CursorLockMode.Locked) Lock(false); else Application.Quit(); }
        if (m != null)
        {
            if (m.leftButton.wasPressedThisFrame) Lock(true);
            if (Cursor.lockState == CursorLockMode.Locked && !shooting && !locked) { var v = m.delta.ReadValue(); yaw += v.x * .09f; pitch -= v.y * .07f; }
            dist -= Mathf.Clamp(m.scroll.ReadValue().y, -1, 1) * .45f;
        }
        if (g != null) { var v = g.rightStick.ReadValue(); yaw += v.x * 130 * Time.deltaTime; pitch -= v.y * 80 * Time.deltaTime; }
        yaw = Mathf.Clamp(yaw, yawLimit.x, yawLimit.y); pitch = Mathf.Clamp(pitch, pitchLimit.x, pitchLimit.y); dist = Mathf.Clamp(dist, distLimit.x, distLimit.y);
        Place(Time.deltaTime);
    }

    void Place(float dt)
    {
        if (!target) return;
        close = Mathf.MoveTowards(close, near, dt * 1.3f); float c = Mathf.SmoothStep(0, 1, close), far = Mathf.Lerp(dist, Mathf.Min(dist, snug), c);
        at = Vector3.Lerp(at, target.position + (tilt ? target.rotation * aim : aim) - Vector3.up * .22f * c, 1 - Mathf.Exp(-9 * dt));
        var back = Quaternion.Euler(pitch, yaw, 0) * Vector3.back;
        float want = far;
        if (!ghost && Physics.SphereCast(at, .16f, back, out var h, far, walls, QueryTriggerInteraction.Ignore)) want = Mathf.Max(.9f, h.distance);
        d = want < d ? Mathf.Lerp(d, want, 1 - Mathf.Exp(-20 * dt)) : Mathf.Lerp(d, want, 1 - Mathf.Exp(-3 * dt));
        mix = Mathf.MoveTowards(mix, shooting ? 1 : 0, dt * 1.6f); float s = Mathf.SmoothStep(0, 1, mix);
        transform.SetPositionAndRotation(Vector3.Lerp(at + back * d, shot.position, s), Quaternion.Slerp(Quaternion.Euler(pitch, yaw, 0), shot.rotation, s) * Quaternion.Euler(0, 0, roll));
        cam.fieldOfView = Mathf.Lerp(fov, shotFov, s);
    }
}
