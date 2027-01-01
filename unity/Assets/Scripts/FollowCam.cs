using UnityEngine;

// 뒤따라가는 카메라. 마우스나 패드 오른쪽 막대로 사방을 다 둘러보고 휠로 당김
// 물건을 만지는 동안에도 둘러볼 수 있음. 마우스로 손을 움직이는 중이면 휠(또는 왼쪽 Alt)을 누르고 있는 동안만 둘러보고, 떼면 제자리로 돌아옴
public class FollowCam : MonoBehaviour
{
    public Transform target;
    public Vector3 aim = new Vector3(0, 1.05f, 0);
    public float yaw = 180, pitch = 17, dist = 4.6f;
    public Vector2 yawLimit = new Vector2(-9999, 9999), pitchLimit = new Vector2(3, 48), distLimit = new Vector2(2.2f, 9);
    public LayerMask walls = ~0;

    // 물건 만질 때 카메라가 가 있을 자리. 비우면 다시 따라다님. near는 앉았을 때처럼 조금 다가가기(0~1)
    [HideInInspector] public Pose shot; [HideInInspector] public float shotFov = 40, near, snug = 3.1f, roll; [HideInInspector] public bool shooting, still, locked, ghost, tilt;
    Vector3 at; float d, mix, close, fov, deep, lift, swing; Camera cam; Vector2 turn; Pose eye; bool shot_;      // turn은 만지는 동안 둘러본 만큼, eye는 거기서 본 자리

    // 놀이 카메라한테 넘겨줬다가 그 자리에서부터 다시 따라감
    public void Back(Vector3 p, Quaternion r, float f) { eye = shot = new Pose(p, r); shotFov = f; mix = 1; turn = Vector2.zero; shooting = shot_ = false; enabled = true; }

    // 옛 장면에 적혀 있는 좁은 범위는 안 씀. 사방이 다 보이고, 올려다보고 내려다보는 것도 됨
    public float Mix => mix;
    void Awake() { walls &= ~(1 << 4); /* 맵 끝을 막아 둔 안 보이는 벽(Gilkkeut)은 카메라가 지나감 */ cam = GetComponent<Camera>(); fov = cam.fieldOfView; yawLimit = new Vector2(-9999, 9999); pitchLimit = new Vector2(-26, 66); }
    void Start() { cam = GetComponent<Camera>(); fov = cam.fieldOfView; if (target) at = target.position + aim; d = dist; Meomchum.Lock(true); Place(1000); }

    // 새 자리로 옮겨졌을 때 미끄러지지 않고 바로 붙음
    public void Jump() { at = target.position + aim; d = dist; mix = 0; Place(1000); }

    // 만지는 자리로 끊어서 넘어감
    public void Cut() => mix = shooting ? 1 : 0;

    static float Wrap(float a) => Mathf.DeltaAngle(0, a); public float Swing => swing;

    void LateUpdate()
    {
        float dt = Time.deltaTime; bool hand = (Pad.Busy || locked) && !Pad.Peek; var v = hand ? Pad.LookStick(Real.Dt) : Pad.Look(Real.Dt); if (!locked && !shooting) dist -= Pad.Zoom * .45f;
        if (shooting) { if (hand && v == Vector2.zero) turn = Vector2.Lerp(turn, Vector2.zero, 1 - Mathf.Exp(-7 * dt)); else { turn += v; float p0 = Wrap(shot.rotation.eulerAngles.x); turn.y = Mathf.Clamp(turn.y, -32 - p0, 74 - p0); } }
        else
        {
            if (shot_ && turn.magnitude > 5) { var e = eye.rotation.eulerAngles; yaw = e.y; pitch = Wrap(e.x); } turn = Vector2.zero;      // 둘러보던 쪽을 그대로 보면서 끝남
            yaw += v.x; pitch += v.y;
        }
        shot_ = shooting; yaw = Mathf.Clamp(yaw, yawLimit.x, yawLimit.y); pitch = Mathf.Clamp(pitch, pitchLimit.x, pitchLimit.y); dist = Mathf.Clamp(dist, distLimit.x, distLimit.y);
        Place(dt);
    }

    // 벽에 막히면 그 앞까지. 사람은 벽으로 안 침. 카메라가 사람 몸속에 들어갈 때만 그 앞으로 조금 당김
    static readonly RaycastHit[] hits = new RaycastHit[24]; public static readonly System.Collections.Generic.List<Bounds> gari = new System.Collections.Generic.List<Bounds>();      // 매달린 봉지처럼 몸은 지나가도 카메라는 그 앞에서 멈출 것
    public static System.Func<Vector3, bool> tight;      // 카메라 코앞에 뭐가 있나. 기구를 타는 동안 나무 기둥이 화면을 덮으면 조금 다가감
    public static System.Func<Vector3, Vector3, float, float> thin;      // 천막이나 나뭇잎처럼 안 부딪히는 것 앞에서 멈출 거리. 이야기에서 씀
    // 그 자리에서 뒤로 얼마나 물러날 수 있나
    public float Jari(Vector3 from, Vector3 back, float far) { float w = Clear(from, back, far); return thin != null ? Mathf.Min(w, thin(from, back, w)) : w; }
    float Clear(Vector3 from, Vector3 back, float far, float fat = .16f)
    {
        int n = Physics.SphereCastNonAlloc(from, fat, back, hits, far, walls, QueryTriggerInteraction.Ignore); float o = far, man = far;
        for (int i = 0; i < n; i++) { var h = hits[i]; if (h.distance <= 0) continue; if (h.collider is CapsuleCollider && h.collider.GetComponentInParent<FolkAnim>()) man = Mathf.Min(man, h.distance); else o = Mathf.Min(o, h.distance); }
        foreach (var q in gari) if (!q.Contains(from) && q.IntersectRay(new Ray(from, back), out float g) && g < far) o = Mathf.Min(o, Mathf.Max(.9f, g - .14f));
        return o - man < .62f ? Mathf.Min(o, man) : o;
    }

    // 만지는 자리에서 둘러보기. 내 몸이 앞에 있으면 몸을 가운데 두고 빙 돌고, 벽보처럼 물건만 보는 자리면 고개만 돌림
    Pose Around(float dt)
    {
        if (turn.sqrMagnitude < .04f) { deep = 0; return shot; } var e = shot.rotation.eulerAngles; var q = Quaternion.Euler(Mathf.Clamp(Wrap(e.x) + turn.y, -32, 74), e.y + turn.x, 0); var f = shot.rotation * Vector3.forward; float far = Vector3.Dot(target.position + Vector3.up * .92f - shot.position, f);
        if (far < .34f) return new Pose(shot.position, q); far = Mathf.Min(far, 4.5f); var piv = shot.position + f * far; float k = Mathf.Clamp01(turn.magnitude / 70), wide = Mathf.Max(far, Mathf.Lerp(far, 1.7f, k)); piv = Vector3.Lerp(piv, target.position + Vector3.up * .92f, k * .8f); float want = ghost ? wide : Mathf.Max(.55f, Clear(piv, q * Vector3.back, wide, .10f)); if (turn.magnitude < 8) want = Mathf.Lerp(wide, want, turn.magnitude / 8);
        deep = deep <= 0 ? wide : Mathf.Lerp(deep, want, 1 - Mathf.Exp(-(want < deep ? 22 : 5) * dt)); return new Pose(piv + q * Vector3.back * deep, q);
    }

    void Place(float dt)
    {
        if (!target) return;
        close = Mathf.MoveTowards(close, near, dt * 1.3f); float c = Mathf.SmoothStep(0, 1, close), far = Mathf.Lerp(dist, Mathf.Min(dist, snug), c) * (1 - .40f * Mathf.InverseLerp(0, -26, pitch));      // 올려다볼 때는 바짝. 바닥 가까이서 가구 밑으로 안 들어가게
       
        at = Vector3.Lerp(at, target.position + (tilt ? target.rotation * aim : aim) - Vector3.up * .22f * c, 1 - Mathf.Exp(-9 * dt));
        // 등 뒤가 막혔으면 바짝 붙는 대신 위로 올라가서 내려다봄. 좁은 데서 기계나 벽 속으로 안 들어가게
        float Yal(Vector3 a, Vector3 b, float w) => thin != null ? thin(a, b, w) : w;
        if (!ghost && mix < .5f) { float best = -1, e = 0, need = Mathf.Min(far, lift > 4 ? 2.1f : 1.8f); for (int up = 0; up <= 40 && pitch + up <= 66; up += 8) { var b = Quaternion.Euler(pitch + up, yaw, 0) * Vector3.back; float w = Clear(at, b, far); w = Mathf.Min(w, Yal(at, b, w)); if (w > best + .12f) { best = w; e = up; } if (w >= need) break; }
            float side = 0, top = best + .4f; if (best < 1.45f) for (int i = 0; i < (best < .95f ? 24 : 8); i++) { float o = (i / 2 + 1) * 13 * (i % 2 == 0 == swing >= 0 ? 1 : -1); var b = Quaternion.Euler(pitch, yaw + o, 0) * Vector3.back; float w = Mathf.Min(Clear(at, b, far), Yal(at, b, far)); if (w >= Mathf.Min(far, 2.1f)) { side = o; e = 0; break; } if (Mathf.Abs(o - swing) < 20) w += .3f; if (best < .95f && w > top) { top = w; side = o; e = 0; } }      // 나무 기둥처럼 좁은 것이면 옆으로 비켜서 봄. 장롱이 바로 등 뒤면 트인 쪽으로 돌아감
            swing = Mathf.Abs(swing - side) < .05f ? side : Mathf.Lerp(swing, side, 1 - Mathf.Exp(-5 * dt)); lift = Mathf.Lerp(lift, e, 1 - Mathf.Exp(-7 * dt)); }
        else { swing = Mathf.Lerp(swing, 0, 1 - Mathf.Exp(-7 * dt)); lift = Mathf.Lerp(lift, 0, 1 - Mathf.Exp(-7 * dt)); }
        var look = Quaternion.Euler(pitch + lift, yaw + swing, 0); var back = look * Vector3.back;
        float want = far;
        if (!ghost) want = Mathf.Max(.9f, Clear(at, back, far)); if (thin != null && !ghost) want = Mathf.Min(want, Mathf.Max(lift > 4 ? 1.0f : 1.5f, thin(at, back, want)));
        if (ghost && tight != null && mix < .5f) { float w = far; while (w > 1.5f && tight(at + back * w)) w -= .25f; if (w > 1.5f) want = w; }
        d = want < d ? Mathf.Lerp(d, want, 1 - Mathf.Exp(-20 * dt)) : Mathf.Lerp(d, want, 1 - Mathf.Exp(-3 * dt));
        if (shooting) eye = Around(dt); mix = Mathf.MoveTowards(mix, shooting ? 1 : 0, dt * 1.6f); float s = Mathf.SmoothStep(0, 1, mix);
        transform.SetPositionAndRotation(Vector3.Lerp(at + back * d, eye.position, s), Quaternion.Slerp(look, eye.rotation, s) * Quaternion.Euler(0, 0, roll));
        cam.fieldOfView = Mathf.Lerp(fov, shotFov, s);
    }
}
