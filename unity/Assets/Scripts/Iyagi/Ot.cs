using UnityEngine;

// 칠한 티 한 장. 바닥에 펴 놓거나, 집게로 널거나, 두 손으로 어깨를 잡고 들고 있음. 원점은 어깨선 가운데, 앞은 -z
[DefaultExecutionOrder(59)] public class Ot : MonoBehaviour
{
    public const float Top = .487f, Grip = .150f; const int NX = 26, NY = 20;
    public Ti ti; public float k = .92f, dry; public Leaf leaf; Material mat; int mode; Vector3 at, from, last, vel; Quaternion rot = Quaternion.identity, rot0; Baeu by; Momjit hands; bool one; float mix = 1, sec = .35f, sw, sv, t, seed, limp, limpTo; Transform[] peg = new Transform[2];
    public bool Held => mode == 2; public Baeu By => by;

    public static Ot Make(Ti t, float k)
    {
        var g = new GameObject("칠한 티"); var o = g.AddComponent<Ot>(); o.k = k; o.seed = Random.value * 20; o.mat = new Material(IyArt.One.cut ? IyArt.One.cut : IyArt.One.plain); o.mat.SetColor("_BaseColor", new Color(.95f, .95f, .95f)); o.mat.SetFloat("_Smoothness", .06f); o.leaf = Leaf.Make("천", o.mat, o.mat, NX, NY, o.Shape); o.leaf.transform.SetParent(g.transform, false); o.leaf.GetComponent<MeshRenderer>().shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.TwoSided; o.Wear(t); return o;
    }
    public void Wear(Ti t) { ti = t; mat.SetTexture("_BaseMap", t.tex); }
    void Start_(int m, float s) { mode = m; from = transform.position; rot0 = transform.rotation; mix = s > 0 ? 0 : 1; sec = Mathf.Max(.01f, s); foreach (var p in peg) if (p) p.gameObject.SetActive(m == 1); }
    public void Floor(Vector3 p, Quaternion r, float s = 0) { at = p; rot = r; by = null; limpTo = 0; if (s <= 0) limp = 0; Start_(0, s); t = 0; LateUpdate(); }
    public void Hang(Vector3 p, Quaternion r, float s = 0) { at = p; rot = r; by = null; limpTo = 1; if (s <= 0) limp = 1; Start_(1, s); LateUpdate(); }
    public void Hold(Baeu b, float s = .35f, bool oneHand = false) { by = b; hands = b.GetComponentInChildren<Momjit>(); one = oneHand; limpTo = 1; Start_(2, s); }
    public void OneHand(bool on) { if (one == on) return; one = on; from = transform.position; rot0 = transform.rotation; mix = 0; sec = .16f; }
    public void Pegs(Material m) { for (int i = 0; i < 2; i++) { var g = GameObject.CreatePrimitive(PrimitiveType.Cube); Destroy(g.GetComponent<Collider>()); g.name = "집게"; peg[i] = g.transform; peg[i].SetParent(transform, false); peg[i].localScale = new Vector3(.012f, .062f, .017f); peg[i].localPosition = new Vector3((i * 2 - 1) * Grip * k, .006f, 0); peg[i].localRotation = Quaternion.Euler(0, 0, (i * 2 - 1) * 4); g.GetComponent<MeshRenderer>().sharedMaterial = m; } }

    Vector3 Shape(float u, float v)
    {
        float x = (u - .5f) * Ti.SX, y = (1 - v) * Ti.SY - Top, z, s = Mathf.Sign(x), a = Mathf.Abs(x), d = Mathf.Clamp01(-y / Top); var p = new Vector3(x, y, 0);
        if (limp > 0)
        {
            // 소매가 처지고 자락이 접혀 내려옴
            if (a > .196f) { float e = a - .196f; p.x = s * (.196f + e * Mathf.Lerp(1, .50f, limp)); p.y -= e * .78f * limp; p.z += e * .20f * limp; } float g = Mathf.Clamp01(1 - a / Grip); p.y -= .016f * limp * (1 - (1 - g) * (1 - g)) * (1 - d); p.x *= 1 - .055f * limp * d;
            z = Mathf.Sin(x * 34 + seed) * .010f + Mathf.Sin(x * 61 + seed * 2 + d * 2) * .005f; p.z += limp * (z * (.25f + d) + sw * Mathf.Pow(d, 1.25f) * Top + .006f * d * Mathf.Sin(t * 2.6f + x * 9 + seed));
        }
        if (limp < 1) { z = -.004f - .0055f * Mathf.PerlinNoise(x * 9 + seed, y * 9 + 3) - .003f * Mathf.PerlinNoise(x * 23, y * 23 + seed); z -= dry * (.014f + .016f * Mathf.Sin(t * 31 + x * 26 + y * 11) * Mathf.PerlinNoise(x * 6 + t * 5, y * 6)); p.z += z * (1 - limp); } return p * k;
    }
    void LateUpdate()
    {
        float dt = Time.deltaTime; t += dt; bool still = mode == 0 && mix >= 1 && limp <= 0 && dry <= 0 && t > .2f; if (still) return; mix = Mathf.MoveTowards(mix, 1, dt / sec); limp = Mathf.MoveTowards(limp, limpTo, dt * 4); var p = at; var r = rot;
        if (mode == 2 && by)
        {
            var q = by.transform; Vector3 b = hands ? hands.Pinch(1) : q.TransformPoint(-.14f, .8f, .22f), a = one || !hands ? b + q.right * (Grip * 2 * k) : hands.Pinch(0); var x = b - a; if (x.sqrMagnitude < .0004f) x = -q.right; x.Normalize(); p = one ? b - x * (Grip * k) : (a + b) / 2; p += q.forward * .012f - Vector3.up * .004f; r = Quaternion.LookRotation(Vector3.Cross(x, Vector3.up), Vector3.up);
        }
        float e = Mathf.SmoothStep(0, 1, mix); if (mix < 1) { p = Vector3.Lerp(from, p, e) + Vector3.up * (.07f * Mathf.Sin(e * Mathf.PI)); r = Quaternion.Slerp(rot0, r, e); }
        if (dt > 1e-4f) { var v = (p - last) / dt; var ac = Vector3.ClampMagnitude((v - vel) / dt, 30); vel = v; last = p; float push = -Vector3.Dot(ac, r * Vector3.forward) * .10f + (mode == 1 ? .28f * (Mathf.PerlinNoise(t * .45f, seed) - .42f) : 0); for (float left = dt; left > 0; left -= .012f) { float h = Mathf.Min(left, .012f); sv += (push * 9 - sw * 42 - sv * 4.2f) * h; sw = Mathf.Clamp(sw + sv * h, -.55f, .55f); } }
        transform.SetPositionAndRotation(p, r); leaf.Draw();
    }
    void OnDestroy() { if (mat) Destroy(mat); }
}
