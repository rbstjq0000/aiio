using System.Collections.Generic;
using UnityEngine;

// 끼임 풀기(2027-01-01 사용자: "오락실 레이싱겜같은거 하고 나올때 갖히는 일이있던데"). 물건을 만지고 나온 자리에서 걸어 나갈 수 있는 넓이를 재고, 좁으면 들어오기 전에 서 있던 자리로 돌려놓음
// 걷다가 어디에 끼어도(글쇠를 누르는데 안 움직임) 같은 셈으로 빼 줌. 어느 장면이든 됨
public static class Kkim
{
    const float Kan = .16f; public const float Jop = 2.2f;      // 한 칸, 이만큼(제곱미터)보다 좁으면 갇힌 것
    static readonly Collider[] buf = new Collider[24];
    static bool Bin(Vector3 p, CharacterController cc, float r) { float sc = cc.transform.lossyScale.y, h = cc.height * sc; int n = Physics.OverlapCapsuleNonAlloc(p + Vector3.up * (.30f + r), p + Vector3.up * Mathf.Max(.31f + r, h - r), r, buf, ~0, QueryTriggerInteraction.Ignore); for (int i = 0; i < n; i++) { var c = buf[i]; if (c == cc || c.transform.IsChildOf(cc.transform) || c is CharacterController || c.attachedRigidbody && !c.attachedRigidbody.isKinematic || Saram(c)) continue; return false; } return true; }
    // 딴 사람 몸은 비켜 주니까 벽으로 안 침. 여럿이 둘러싸면 갇힌 줄 알았음
    static bool Saram(Collider c)
    {
#if EOL
        return c.GetComponentInParent<NamMom>();
#else
        return false;
#endif
    }
    // p에서 걸어서 갈 수 있는 넓이. 넉넉하면 바로 그만 셈
    public static float Neolbi(Vector3 p, CharacterController cc)
    {
        float r = cc.radius * cc.transform.lossyScale.x * .92f; var q = new Queue<(int, int)>(); var bon = new HashSet<(int, int)>(); if (!Bin(p, cc, r)) { bool got = false; for (int k = 0; k < 8 && !got; k++) { var o = p + Quaternion.Euler(0, k * 45, 0) * Vector3.forward * .07f; if (Bin(o, cc, r)) { p = o; got = true; } } if (!got) return 0; }
        q.Enqueue((0, 0)); bon.Add((0, 0)); while (q.Count > 0 && bon.Count * Kan * Kan < Jop + .5f) { var (x, z) = q.Dequeue(); foreach (var (dx, dz) in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) { var n = (x + dx, z + dz); if (bon.Contains(n)) continue; var a = p + new Vector3(x + dx * .5f, 0, z + dz * .5f) * Kan; var b = p + new Vector3(x + dx, 0, z + dz) * Kan; if (!Bin(a, cc, r) || !Bin(b, cc, r)) continue; bon.Add(n); q.Enqueue(n); } } return bon.Count * Kan * Kan;
    }
    // 둘레에서 트인 제일 가까운 자리
    public static bool Chatgi(Vector3 p, CharacterController cc, out Vector3 to) { for (float d = .25f; d < 3.6f; d += .2f) for (int k = 0; k < 16; k++) { var o = p + Quaternion.Euler(0, k * 22.5f, 0) * Vector3.forward * d; if (Gil.Floor(o, p.y) is float f && f > -50 && Mathf.Abs(f - p.y) < .35f) { o.y = f; if (Neolbi(o, cc) >= Jop) { to = o; return true; } } } to = p; return false; }
    // 갇혔고 갈 데가 있으면 true. was는 전에 잘 걸어 다니던 자리
    public static bool Ppaegi(CharacterController cc, Vector3? was, string eodi, out Vector3 to)
    {
        to = default; if (!cc) return false; var p = cc.transform.position; float n = Neolbi(p, cc);
#if MAKCHA_TEST
        Debug.Log($"[이야기] 끼임 재기 {eodi} 넓이 {n:0.0} {(n < Jop ? "갇힘" : "괜찮음")} ({p.x:0.00} {p.z:0.00})");
#endif
        if (n >= Jop) return false; if (was is Vector3 w && Mathf.Abs(w.y - p.y) < .6f && Neolbi(w, cc) >= Jop) to = w; else if (!Chatgi(p, cc, out to)) return false; return true;
    }
}
