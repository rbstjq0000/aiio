using UnityEngine;

// 둥근 것(막대, 병, 고깔, 손잡이)을 쥔 손. 물건 자리는 놀이가 정하고 손이 거기 맞춰 감
// 엄지가 물건 축을 따라가게 손을 돌리고, 손바닥 한가운데가 물건 겉에 닿게 팔을 다시 접음. 팔이 짧아서 모자라면 그만큼 물건이 손으로 옴
[DefaultExecutionOrder(60)]
public class Jwin : MonoBehaviour
{
    class Jw { public Transform q; public Vector3 at, ax; public float rad, w; public bool ttara, on; public Vector3 lp; public Quaternion lr; }
    readonly Jw[] j = new Jw[2]; Sonmat sm; Acting act; Momjit mj;

    // i는 0 오른손, 1 왼손. at은 물건에서 쥘 자리, ax는 엄지가 갈 쪽(둘 다 물건 기준), rad는 그 자리 굵기의 반(미터). ttara를 끄면 물건은 안 움직임(땅에 박힌 것)
    public static void Jap(Component who, int i, Transform q, Vector3 at, Vector3 ax, float rad, bool ttara = true)
    {
        var s = who ? who.GetComponentInChildren<Sonmat>() : null; if (!s) return; var m = s.GetComponent<Jwin>(); if (!m) { m = s.gameObject.AddComponent<Jwin>(); m.gameObject.AddComponent<JwinDwi>().m = m; m.sm = s; m.act = s.GetComponent<Acting>(); m.mj = s.GetComponent<Momjit>(); }
        var o = m.j[i]; if (o == null || o.q != q) o = m.j[i] = new Jw { q = q }; o.at = at; o.ax = ax; o.rad = rad; o.ttara = ttara;
    }
    public static void No(Component who, int i = -1) { var m = who ? who.GetComponentInChildren<Jwin>() : null; if (!m) return; for (int k = 0; k < 2; k++) if (i < 0 || i == k) m.Puri(k); }
    void Puri(int i) { if (j[i] == null) return; j[i] = null; if (mj) mj.Want[i] = Momjit.Auto; }

    void LateUpdate()
    {
        float dt = Mathf.Min(Time.deltaTime, .06f); if (dt <= 0 || !act) return; for (int i = 0; i < 2; i++)
        {
            var o = j[i]; if (o == null) continue; o.on = false; if (!o.q) { Puri(i); continue; } float rw = i == 0 ? act.reachW : act.reachW2; if (!o.q.gameObject.activeInHierarchy || rw < .02f) { o.w = 0; if (mj) mj.Want[i] = Momjit.Auto; continue; }
            o.w = Mathf.MoveTowards(o.w, 1, dt * 9); float w = Mathf.SmoothStep(0, 1, o.w) * rw; if (mj) mj.Want[i] = o.rad > .022f ? .48f : .70f; var a = sm.son[i]; float s = a.s * transform.lossyScale.x; Vector3 G = o.q.TransformPoint(o.at), ax = (o.q.rotation * o.ax).normalized, S = a.u.position, W0 = a.h.position; var R0 = a.h.rotation * Quaternion.Inverse(a.rh); var fore = (W0 - a.l.position).normalized; var R = R0; var W = W0;
            for (int n = 0; n < 3; n++)
            {
                var flat = Vector3.ProjectOnPlane(fore, ax); var z = flat.magnitude > .08f ? Vector3.Slerp(flat.normalized, fore, .22f) : (R0 * a.z); var side = Vector3.ProjectOnPlane(ax, z).normalized; R = Quaternion.LookRotation(z, side) * Quaternion.Inverse(Quaternion.LookRotation(a.z, a.side)); W = G - R * a.palm * (.0205f * s + o.rad) - R * a.z * (.040f * s); fore = (W - Palkkum(a, W)).normalized;
            }
            var hq = Quaternion.Slerp(a.h.rotation, R * a.rh, w); Pyeo(a, Vector3.Lerp(W0, W, w), hq); if (o.ttara && o.w >= 1) { var m = a.h.position - Vector3.Lerp(W0, W, w); if (m.sqrMagnitude > 1e-6f) SonmatAp.Milgi(o.q, Vector3.ClampMagnitude(m, .12f)); }
            if (o.ttara && o.w >= 1) { o.on = true; o.lp = a.h.InverseTransformPoint(o.q.position); o.lr = Quaternion.Inverse(a.h.rotation) * o.q.rotation; }
        }
    }
    // 관절이랑 손끝을 다 다듬은 다음 한 번 더. 그사이 손이 움직였으면 쥔 물건도 같이 감
    public void Dwi() { for (int i = 0; i < 2; i++) { var o = j[i]; if (o == null || !o.on || !o.q) continue; var h = sm.son[i].h; JwinAp.Jeok(o.q); o.q.SetPositionAndRotation(h.TransformPoint(o.lp), h.rotation * o.lr); JwinAp.Kkeut(); } }
    // 손목을 W에 두면 팔꿈치가 올 자리
    static Vector3 Palkkum(Sonmat.Son a, Vector3 W)
    {
        Vector3 S = a.u.position, E = a.l.position; float U = (E - S).magnitude, F = (a.h.position - E).magnitude; var t = W - S; float m = Mathf.Clamp(t.magnitude, Mathf.Abs(U - F) + .01f, (U + F) * .998f); var td = t.normalized; var pp = Vector3.ProjectOnPlane(E - S, td); pp = pp.sqrMagnitude < 1e-8f ? Vector3.ProjectOnPlane(Vector3.down, td).normalized : pp.normalized; float c = Mathf.Clamp((U * U + m * m - F * F) / (2 * U * m), -1, 1); return S + td * (U * c) + pp * (U * Mathf.Sqrt(1 - c * c));
    }
    static void Pyeo(Sonmat.Son a, Vector3 W, Quaternion hr)
    {
        Vector3 S = a.u.position, E = a.l.position; float len = (E - S).magnitude + (a.h.position - E).magnitude; var el = Palkkum(a, W); var end = S + Vector3.ClampMagnitude(W - S, len * .998f); a.u.rotation = Quaternion.FromToRotation(E - S, el - S) * a.u.rotation; a.l.rotation = Quaternion.FromToRotation(a.h.position - a.l.position, end - a.l.position) * a.l.rotation;
        // 손만 비틀면 손목이 꼬이니 팔뚝이 절반 같이 돎
        var ax = (a.h.position - a.l.position).normalized; var d = hr * Quaternion.Inverse(a.h.rotation); float tw = 2 * Mathf.Rad2Deg * Mathf.Atan2(Vector3.Dot(new Vector3(d.x, d.y, d.z), ax), d.w); tw = Mathf.DeltaAngle(0, tw); a.l.rotation = Quaternion.AngleAxis(Mathf.Clamp(tw * .55f, -60, 60), ax) * a.l.rotation; a.h.rotation = hr;
    }
}
[DefaultExecutionOrder(97)]
public class JwinDwi : MonoBehaviour { [System.NonSerialized] public Jwin m; void LateUpdate() { if (m && Time.deltaTime > 0) m.Dwi(); } }
// 손을 따라 옮긴 물건을 다음 장 처음에 놀이가 둔 자리로 되돌림
[DefaultExecutionOrder(-1001)]
public class JwinAp : MonoBehaviour
{
    static JwinAp one; readonly System.Collections.Generic.List<(Transform t, Vector3 p, Quaternion q, Vector3 put)> l = new System.Collections.Generic.List<(Transform, Vector3, Quaternion, Vector3)>();
    public static void Jeok(Transform t) { if (!one) { one = new GameObject("쥔 것 제자리").AddComponent<JwinAp>(); DontDestroyOnLoad(one.gameObject); } one.l.Add((t, t.localPosition, t.localRotation, Vector3.zero)); }
    public static void Kkeut() { int n = one.l.Count - 1; var a = one.l[n]; a.put = a.t.localPosition; one.l[n] = a; }
    void Update() { for (int i = l.Count - 1; i >= 0; i--) { var a = l[i]; if (a.t && a.t.localPosition == a.put) { a.t.localPosition = a.p; a.t.localRotation = a.q; } } l.Clear(); }
}
