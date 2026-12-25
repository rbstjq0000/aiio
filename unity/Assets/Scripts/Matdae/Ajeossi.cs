using UnityEngine;

// 달고나 아저씨. 앉은 채로 두 손을 연장 자루에 갖다 대고, 고개로 하는 일을 따라 봄. 손 자리(grip)는 장면 짤 때 잼
public class Ajeossi : MonoBehaviour
{
    public Vector3 gripL, gripR; public Texture2D[] faces; [HideInInspector] public Vector3 left, right, look; [HideInInspector] public float leftW, rightW, lookW; Transform chest, head, spine; readonly Transform[] up = new Transform[2], low = new Transform[2]; Quaternion[] r0; Transform[] all; Renderer[] skin; MaterialPropertyBlock b; int mood = -1; float blink; float lw, rw, kw; Vector3 l_, r_, k_; public Transform Head => head;
    void Awake()
    {
        Transform F(string n) { foreach (var t in GetComponentsInChildren<Transform>(true)) if (t.name == n) return t; return null; } spine = F("Spine"); chest = F("Chest"); head = F("Head"); up[0] = F("ArmUL"); up[1] = F("ArmUR"); low[0] = F("ArmLL"); low[1] = F("ArmLR"); all = new[] { spine, chest, head, up[0], up[1], low[0], low[1] }; r0 = System.Array.ConvertAll(all, t => t.localRotation); skin = GetComponentsInChildren<Renderer>(); b = new MaterialPropertyBlock();
    }
    public void Face(int m) { if (m == mood || faces == null || faces.Length <= m) return; mood = m; foreach (var r in skin) { r.GetPropertyBlock(b); b.SetTexture("_FaceMap", faces[m]); r.SetPropertyBlock(b); } }
    void LateUpdate()
    {
        float dt = Time.deltaTime, t = Time.time; for (int i = 0; i < all.Length; i++) all[i].localRotation = r0[i]; float s = 1 - Mathf.Exp(-9 * dt); lw = Mathf.Lerp(lw, leftW, s); rw = Mathf.Lerp(rw, rightW, s); kw = Mathf.Lerp(kw, lookW, s * .7f); l_ = leftW > 0 ? Vector3.Lerp(l_, left, lw < .05f ? 1 : 1 - Mathf.Exp(-22 * dt)) : l_; r_ = rightW > 0 ? Vector3.Lerp(r_, right, rw < .05f ? 1 : 1 - Mathf.Exp(-22 * dt)) : r_; k_ = Vector3.Lerp(k_, look, s * .8f);
        var side = transform.right; spine.rotation = Quaternion.AngleAxis(1.2f * Mathf.Sin(t * 1.7f), side) * spine.rotation; float reach = 0; foreach (var (w, p) in new[] { (lw, l_), (rw, r_) }) reach = Mathf.Max(reach, w * Mathf.Clamp01((Vector3.Distance(p, chest.position) - .34f) / .34f)); chest.rotation = Quaternion.AngleAxis(30 * reach, side) * chest.rotation;
        if (kw > .01f) { var d = k_ - head.position - Vector3.up * .11f; var f = transform.InverseTransformDirection(d.normalized); float yaw = Mathf.Clamp(Mathf.Atan2(f.x, f.z) * Mathf.Rad2Deg, -55, 55), pit = Mathf.Clamp(-Mathf.Asin(f.y) * Mathf.Rad2Deg, -20, 34); head.rotation = Quaternion.Slerp(Quaternion.identity, Quaternion.AngleAxis(yaw, Vector3.up) * Quaternion.AngleAxis(pit * .8f, side), kw) * head.rotation; }
        Arm(0, l_, lw, gripL); Arm(1, r_, rw, gripR); if ((blink -= dt) < 0) blink = Random.Range(2, 5f); int m = mood; if (blink < .12f && m <= 0) { Face(1); mood = 0; } else if (blink < .2f && m == 0) { mood = -1; Face(0); }
    }
    void Arm(int i, Vector3 to, float w, Vector3 grip)
    {
        if (w < .01f) return; var u = up[i]; var l = low[i]; Vector3 s = u.position, e = l.position, g = l.TransformPoint(grip); to = Vector3.Lerp(g, to, Mathf.SmoothStep(0, 1, w)); float a = (e - s).magnitude, c = (g - e).magnitude; var d = to - s; float L = Mathf.Clamp(d.magnitude, Mathf.Abs(a - c) + .01f, (a + c) * .998f); d.Normalize(); float x = (a * a - c * c + L * L) / (2 * L), h = Mathf.Sqrt(Mathf.Max(0, a * a - x * x));
        var pole = Vector3.ProjectOnPlane(Vector3.down + transform.right * (i == 0 ? -1.1f : 1.1f), d).normalized; var el = s + d * x + pole * h; u.rotation = Quaternion.FromToRotation(e - s, el - s) * u.rotation; var g1 = l.TransformPoint(grip); l.rotation = Quaternion.FromToRotation(g1 - l.position, s + d * L - l.position) * l.rotation;
    }
}
