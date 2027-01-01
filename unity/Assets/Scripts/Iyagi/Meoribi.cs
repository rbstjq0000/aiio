#if EOL
using System.Collections.Generic;
using UnityEngine;

// 둘이 숙여서 같은 데를 들여다보면 머리끼리 몇 cm씩 겹침. 겹친 만큼 서로 허리를 뒤로 비킴.
// 놀이마다 따로 손보지 않게 동네에 있는 몸 전부를 여기서 봄. 친구 몸을 세운(92, 93) 다음, 관절 막기(94) 앞
[DefaultExecutionOrder(93)] public class Meoribi : MonoBehaviour
{
    const float Ji = .362f, Ga = .172f;      // 머리카락까지 친 머리 지름이랑 목뼈에서 머리 가운데까지(모델에서 잰 것)
    class M { public Baeu b; public Transform s; public Transform[] p; public Vector3 c, mil; }
    readonly List<M> l = new List<M>(); readonly Dictionary<Baeu, Transform[]> heo = new Dictionary<Baeu, Transform[]>(); public static int kkeo, su; public static float gipi;      // 시험: 겹친 번수랑 제일 깊던 것
    void LateUpdate()
    {
        if (!Iyagi.dong || kkeo > 0) return; l.Clear(); foreach (var b in Iyagi.All)
        {
            if (!b || !b.folk || !b.gameObject.activeInHierarchy) continue; if (!heo.TryGetValue(b, out var s) || !s[0]) { s = new Transform[7]; foreach (var t in b.GetComponentsInChildren<Transform>(true)) { int i = System.Array.IndexOf(Ppyeo, t.name); if (i >= 0 && !s[i]) s[i] = t; } if (System.Array.IndexOf(s, null) >= 0) continue; heo[b] = s; }
            l.Add(new M { b = b, p = s, s = s[0], c = b.folk.HeadBone.position + b.folk.HeadTurn * Vector3.up * Ga });
        }
        for (int i = 0; i < l.Count; i++) for (int j = i + 1; j < l.Count; j++)
            {
                var d = l[i].c - l[j].c; float m = d.magnitude; if (m >= Ji) continue; su++; gipi = Mathf.Max(gipi, Ji - m); d.y *= .3f; if (d.sqrMagnitude < 1e-5f) d = l[i].b.transform.position - l[j].b.transform.position + Vector3.right * .001f; d = d.normalized * ((Ji - m) * .5f); l[i].mil += d; l[j].mil -= d;
            }
        foreach (var q in l) { if (q.mil == Vector3.zero) continue; var L = q.c - q.s.position; float g = L.sqrMagnitude; if (g < .01f) continue; var w = Vector3.Cross(L, q.mil) / g; float a = Mathf.Min(w.magnitude * Mathf.Rad2Deg, 22); if (a < .01f) continue;
            /* 몸은 비켜도 손은 쥔 것에 그대로 둠 */
            var h0 = q.p[3].position; var h1 = q.p[6].position; var r0 = q.p[3].rotation; var r1 = q.p[6].rotation; q.s.rotation = Quaternion.AngleAxis(a, w.normalized) * q.s.rotation; Pal(q.p[1], q.p[2], q.p[3], h0, r0); Pal(q.p[4], q.p[5], q.p[6], h1, r1); }
    }
    static readonly string[] Ppyeo = { "Spine", "ArmUL", "ArmLL", "HandL", "ArmUR", "ArmLR", "HandR" };
    static void Pal(Transform u, Transform l, Transform h, Vector3 to, Quaternion r)
    {
        float a = (l.position - u.position).magnitude, b = (h.position - l.position).magnitude; var d = to - u.position; float m = Mathf.Clamp(d.magnitude, Mathf.Abs(a - b) + .005f, a + b - .002f); var ax = Vector3.Cross(l.position - u.position, h.position - l.position); if (ax.sqrMagnitude < 1e-8f) return; ax.Normalize();
        float want = Mathf.Acos(Mathf.Clamp((a * a + b * b - m * m) / (2 * a * b), -1, 1)) * Mathf.Rad2Deg, now = Vector3.Angle(u.position - l.position, h.position - l.position); l.rotation = Quaternion.AngleAxis(now - want, ax) * l.rotation; u.rotation = Quaternion.FromToRotation(h.position - u.position, d) * u.rotation; h.rotation = r;
    }
}
#endif
