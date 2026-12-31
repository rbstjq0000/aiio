using System.Collections.Generic;
using UnityEngine;

// 물건을 진짜로 쥔 손. 뼈가 다 놓인 다음(순서 58) 불러서 손바닥을 물건에 대고, 팔을 거기 맞춰 다시 접음
// 0번이 자기 오른손. 자세나 reach가 대충 데려다 놓은 손을 마지막 몇 cm만 맞추는 데 씀
public static class JipSon
{
    class P { public Transform u, l, h, ia, fa; } static readonly Dictionary<Component, P[]> all = new Dictionary<Component, P[]>();
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)] static void Cheoeum() => all.Clear();
    static P Get(Component who, int i)
    {
        if (!all.TryGetValue(who, out var p) || !p[0].h) { p = new P[2]; for (int k = 0; k < 2; k++) { var s = k == 0 ? "L" : "R"; p[k] = new P(); foreach (var t in who.GetComponentsInChildren<Transform>(true)) { if (t.name == "ArmU" + s) p[k].u = t; else if (t.name == "ArmL" + s) p[k].l = t; else if (t.name == "Hand" + s) p[k].h = t; else if (t.name == "IdxA" + s) p[k].ia = t; else if (t.name == "FinA" + s) p[k].fa = t; } } all[who] = p; }
        return p[i];
    }
    // 손끝 쪽 z, 손바닥이 보는 쪽 n
    public static void Chuk(Component who, int i, out Vector3 z, out Vector3 n) { var p = Get(who, i); z = ((p.ia.position + p.fa.position * 3) / 4 - p.h.position).normalized; n = Vector3.Cross(Vector3.ProjectOnPlane(p.ia.position - p.fa.position, z), z).normalized * (i == 0 ? -1 : 1); }
    // 주먹 속 가운데. r은 쥔 것의 반지름
    public static Vector3 Jung(Component who, int i, float r = .008f) { Chuk(who, i, out var z, out var n); return Get(who, i).h.position + z * .058f + n * (.017f + r); }
    // 손바닥 가운데가 c에 닿게. z는 손끝 쪽, n은 손바닥이 볼 쪽, r은 c에서 물건 겉까지, pole은 팔꿈치가 나갈 쪽(0이면 하던 대로)
    public static void Daegi(Component who, int i, Vector3 c, Vector3 z, Vector3 n, float r = 0, float w = 1, Vector3 pole = default)
    {
        if (w <= 0) return; var p = Get(who, i); z.Normalize(); n = Vector3.ProjectOnPlane(n, z).normalized; Chuk(who, i, out var z0, out var n0); var want = Quaternion.LookRotation(z, n) * Quaternion.Inverse(Quaternion.LookRotation(z0, n0)) * p.h.rotation; want = Quaternion.Slerp(p.h.rotation, want, w);
        Vector3 S = p.u.position, E = p.l.position, W = p.h.position, to = Vector3.Lerp(W, c - z * .058f - n * (.017f + r), w); float U = (E - S).magnitude, F = (W - E).magnitude, m = Mathf.Clamp((to - S).magnitude, Mathf.Abs(U - F) + .02f, (U + F) * .995f); var d = (to - S).normalized;
        var pl = Vector3.ProjectOnPlane(E - S, d).normalized; if (pole != default) pl = Vector3.Slerp(pl, Vector3.ProjectOnPlane(pole, d).normalized, w); float k = Mathf.Clamp((U * U + m * m - F * F) / (2 * U * m), -1, 1); var e = S + d * (U * k) + pl * (U * Mathf.Sqrt(1 - k * k)); var wr = S + d * m;
        p.u.rotation = Quaternion.FromToRotation(E - S, e - S) * p.u.rotation; p.l.rotation = Quaternion.FromToRotation(p.h.position - p.l.position, wr - e) * p.l.rotation; p.h.rotation = want;
    }
    // 가슴 기준. o는 두 어깨 가운데, q는 몸이 숙은 만큼 돌아간 방향
    public static void Gaseum(Component who, out Vector3 o, out Quaternion q) { Vector3 a = Get(who, 0).u.position, b = Get(who, 1).u.position; o = (a + b) / 2; var x = (a - b).normalized; var up = Vector3.ProjectOnPlane(o - Ppyeo(who, "Hips").position, x).normalized; q = Quaternion.LookRotation(Vector3.Cross(x, up), up); }
    // 뼈가 놓인 다음에 매 장 부를 것. 다 쓰면 지울 것
    public static Late Dwi(System.Action go) { var l = new GameObject("쥔 손").AddComponent<Late>(); l.go = go; return l; }
    public static Transform Ppyeo(Component who, string n) { foreach (var t in who.GetComponentsInChildren<Transform>(true)) if (t.name == n) return t; return null; }
    public static void Jwi(Component who, int i, float v) { var m = who.GetComponentInChildren<Momjit>(); if (m) m.Want[i] = v; }      // 손가락 쥔 정도. 다 쓰면 Momjit.Auto
}
