using System.Collections.Generic;
using UnityEngine;

// 책상에 앉아서 하는 놀이에서 팔이 책상 속으로 안 들어가게. 팔꿈치를 바깥으로 돌려 들고, 손이 판에 박히면 그만큼 올림
// 관절 막기(94), 손 맞춤(95)보다 먼저
[DefaultExecutionOrder(93)]
public class Chaeksang : MonoBehaviour
{
    class Pal { public Transform u, l, h, ib, fb; public float a, y; }
    Duel d; float hx, hz; readonly Dictionary<Acting, Pal[]> pal = new Dictionary<Acting, Pal[]>();
    public static void On(Duel d, float hx = .20f, float hz = .30f) { if (d.GetComponent<Chaeksang>()) return; var c = d.gameObject.AddComponent<Chaeksang>(); c.d = d; c.hx = hx; c.hz = hz; }
    Pal[] Get(Acting a)
    {
        if (pal.TryGetValue(a, out var p)) return p; p = new Pal[2]; var all = a.GetComponentsInChildren<Transform>(true); Transform G(string n) { foreach (var t in all) if (t.name == n) return t; return null; }
        for (int i = 0; i < 2; i++) { var q = i == 0 ? "L" : "R"; p[i] = new Pal { u = G("ArmU" + q), l = G("ArmL" + q), h = G("Hand" + q), ib = G("IdxB" + q), fb = G("FinB" + q) }; } return pal[a] = p;
    }
    void LateUpdate() { float dt = Mathf.Min(Time.deltaTime, .05f); if (dt <= 0 || d.phase == "" || d.phase == "걸어감" || !d.stage) return; for (int w = 0; w < 2; w++) { var b = w == 0 ? d.me : d.him; if (!b) continue; var p = Get(b); for (int i = 0; i < 2; i++) if (p[i].u && p[i].h) Hana(b.transform, p[i], i == 0 ? 1 : -1, dt); } }
    // 판 위에서 p가 얼마나 모자라게 떠 있나. 책상 밖이면 0
    float Mojara(Vector3 p, float r) { var q = d.stage.InverseTransformPoint(p); return Mathf.Abs(q.x) > hx + r || Mathf.Abs(q.z) > hz + r ? 0 : Mathf.Max(0, r - q.y); }
    void Hana(Transform body, Pal a, float s, float dt)
    {
        Vector3 S = a.u.position, E = a.l.position, H = a.h.position; if (d.stage.InverseTransformPoint(H).y < -.055f) { a.a = Mathf.MoveTowards(a.a, 0, dt * 300); a.y = 0; return; }      // 무릎에 둔 손
        float up = 0; var fw = (a.fb.position - H) * .7f; up = Mathf.Max(up, Mojara(H, .019f)); up = Mathf.Max(up, Mojara(H + fw, .017f)); up = Mathf.Max(up, Mojara(a.fb.position, .012f)); up = Mathf.Max(up, Mojara(a.ib.position, .012f)); a.y = Mathf.Lerp(a.y, Mathf.Min(up, .09f), 1 - Mathf.Exp(-(up > a.y ? 50 : 16) * dt));
        var W = H + d.stage.up * a.y; float U = (E - S).magnitude, F = (H - E).magnitude; var t = W - S; float m = Mathf.Clamp(t.magnitude, Mathf.Abs(U - F) + .01f, (U + F) * .998f); var td = t.normalized; var pp = Vector3.ProjectOnPlane(E - S, td); if (pp.sqrMagnitude < 1e-8f) return; pp.Normalize();
        float c = Mathf.Clamp((U * U + m * m - F * F) / (2 * U * m), -1, 1), rr = U * Mathf.Sqrt(1 - c * c); var C = S + td * (U * c); W = S + td * m; var side = body.right * s; float dir = Vector3.Dot(Quaternion.AngleAxis(60, td) * pp - pp, side) > 0 ? 1 : -1;
        float Nappeum(float g) { var e = C + Quaternion.AngleAxis(g, td) * pp * rr; return Mojara(e, .030f) + Mojara((e + W) * .5f, .025f) + Mojara((e * .7f + S * .3f), .028f); }
        float best = 1e9f, want = 0; for (int k = 0; k <= 26; k++) { float g = (k <= 18 ? k * 7 : (k - 18) * -7) * dir; float cost = Nappeum(g) * 6000 + Mathf.Abs(g) * (k > 18 ? 1.5f : 1); if (cost < best) { best = cost; want = g; } if (k == 0 && cost < .001f) break; }
        a.a = Mathf.Lerp(a.a, want, 1 - Mathf.Exp(-18 * dt)); if (Mathf.Abs(a.a) < .2f && a.y < .0004f) return; var el = C + Quaternion.AngleAxis(a.a, td) * pp * rr; var hr = a.h.rotation; a.u.rotation = Quaternion.FromToRotation(E - S, el - S) * a.u.rotation; a.l.rotation = Quaternion.FromToRotation(a.h.position - a.l.position, W - a.l.position) * a.l.rotation; a.h.rotation = hr;
    }
}

// 쥔 물건을 마지막에 진짜 손끝에 물림. 손은 관절이랑 손 맞춤을 거치면서 시킨 자리에서 몇 센티씩 벗어나서. 옮긴 건 다음 장 처음에 저절로 되돌아감
[DefaultExecutionOrder(98)]
public class Mulim : MonoBehaviour
{
    struct Ga { public Transform t; public Momjit m; public int i; public Vector3 g; public float k, son; public bool pen; }
    static Mulim one; readonly List<Ga> l = new List<Ga>(); static readonly HashSet<Transform> ppaem = new HashSet<Transform>();
    static void Neo(Ga g) { if (!g.m || !g.t) return; if (!one) one = new GameObject("손에 물림").AddComponent<Mulim>(); if (ppaem.Count > 200) ppaem.RemoveWhere(x => !x); ppaem.Add(g.t); one.l.Add(g); }
    static Momjit Mj(Component who) => who ? who.GetComponentInChildren<Momjit>() : null;
    // 물건 t의 g 자리(세계)가 손 i의 두 손가락 사이에 오게. 매 장 부를 것. k는 물리는 정도
    public static void Jip(Transform t, Component who, int i, Vector3 g, float k = 1) => Neo(new Ga { t = t, m = Mj(who), i = i, g = g, k = k });
    // 연필. 끝(g)은 종이에 두고 몸이 두 손가락 사이를 지나가게. 물건의 끝이 원점, 몸이 +y
    public static void Yeonpil(Transform t, Component who, int i, Vector3 g) => Neo(new Ga { t = t, m = Mj(who), i = i, g = g, k = 1, pen = true });
    // 손바닥에 담김. up은 손바닥에서 뜬 만큼, 빼기면 손등
    public static void Dam(Transform t, Component who, int i, Vector3 g, float up) => Neo(new Ga { t = t, m = Mj(who), i = i, g = g, k = 1, son = up });
    // 손바닥이 볼 쪽(세계). w가 0이면 풀림
    public static void Badak(Component who, int i, Vector3 n, float w = 1) { var m = Mj(who); if (!m) return; m.Son[i] = Quaternion.Inverse(m.transform.rotation) * n; m.SonW[i] = w; }
    void LateUpdate()
    {
        foreach (var q in Sonmat.All) if (!q.soft && q.t && (ppaem.Contains(q.t) || ppaem.Contains(q.t.parent))) q.soft = true;      // 물건이 손을 따라오니 손을 또 밀면 안 됨
        foreach (var g in l) { if (!g.t || !g.m) continue; if (g.son != 0) { var sm = g.m.GetComponent<Sonmat>(); if (sm && sm.son[g.i] != null) SonmatAp.Milgi(g.t, g.m.Hand(g.i) + sm.son[g.i].N * g.son - g.g); continue; } var P = g.m.Pinch(g.i); if (g.pen) { var v = P - g.g; float d = v.magnitude; if (d < .004f) continue; var ax = v / d; var at = d > .062f ? P - ax * .062f : g.g; g.t.rotation = Quaternion.FromToRotation(Vector3.up, ax); SonmatAp.Milgi(g.t, at - g.t.position); } else SonmatAp.Milgi(g.t, (P - g.g) * g.k); } l.Clear();
    }
}
