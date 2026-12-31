using System.Collections.Generic;
using UnityEngine;

// 팔꿈치랑 손목이 사람 팔로 안 되는 쪽으로는 안 꺾이게 막음. 몸짓이 다 끝난 맨 나중에 돎
// 팔을 늘어뜨리면 팔꿈치는 앞으로만 접힘. 위팔이 어디를 보든 그 "앞"을 따라가서, 접힌 쪽이 거기서 너무 벗어났으면 돌려놓음
[DefaultExecutionOrder(59)]
public class Gwanjeol : MonoBehaviour
{
    const float An = 100, Bak = 62, Jeop = 142, Son = 48, Dwi = -.82f;      // 안으로, 바깥으로 돌아가는 만큼, 제일 많이 접힌 각도, 손목이 꺾이는 만큼, 위팔이 등 뒤로 가는 만큼
    Transform[] t; Quaternion[] r; readonly Transform[] h = new Transform[2]; readonly Quaternion[] hr = new Quaternion[2]; readonly Vector3[] u0 = new Vector3[2], f0 = new Vector3[2]; [System.NonSerialized] public Baeu b; FolkAnim folk; readonly float[] k = new float[2]; public static bool gugyeong;      // 재기만 하고 안 고침

    public static void On(Baeu b) { if (!b.folk) return; var g = b.GetComponent<Gwanjeol>(); if (!g) { g = b.gameObject.AddComponent<Gwanjeol>(); g.Init(b); } g.b = b; }
    void Init(Baeu b)
    {
        folk = b.folk; folk.Ppyeo(out t, out r, out var at); var inv = Quaternion.Inverse(folk.transform.rotation);
        for (int i = 0; i < 2; i++) { foreach (var x in t[5 + 2 * i].GetComponentsInChildren<Transform>(true)) if (x.name == (i == 0 ? "HandL" : "HandR")) h[i] = x; if (!h[i]) { t = null; return; } folk.Palbang(i, out u0[i], out f0[i]); hr[i] = r[5 + 2 * i] * (Quaternion.Inverse(t[5 + 2 * i].rotation) * h[i].rotation); }
    }
    static Quaternion Aim(Vector3 a, Vector3 b) => Quaternion.FromToRotation(a, b);

    void LateUpdate()
    {
        if (!Momgwan.kkeo || t == null || folk.hold || !b) return; var C = t[2].rotation * Quaternion.Inverse(r[2]); var Ci = Quaternion.Inverse(C);
        for (int i = 0; i < 2; i++)
        {
            float s = i == 0 ? 1 : -1; Transform U = t[4 + 2 * i], L = t[5 + 2 * i], H = h[i]; var u = Ci * (L.position - U.position).normalized; var f = Ci * (H.position - L.position).normalized; string why = "";
            // 위팔이 등 뒤로 너무 넘어감
            if (u.z < Dwi) { var w = new Vector3(u.x, u.y, 0).normalized * Mathf.Sqrt(1 - Dwi * Dwi) + Vector3.forward * Dwi; why = "어깨"; if (!gugyeong) { var q = Aim(C * u, C * w); U.rotation = q * U.rotation; u = w; f = Ci * (H.position - L.position).normalized; } }
            float bend = Vector3.Angle(u, f);
            if (bend > Jeop) { var ax = Vector3.Cross(u, f).normalized; f = Quaternion.AngleAxis(Jeop, ax) * u; why = "접힘"; Put(L, H, C * f); }
            // 접힌 쪽
            if (bend > 16 && u.y < .80f)
            {
                var S = Aim(Vector3.down, u); Vector3 fw = S * Vector3.forward, md = S * new Vector3(-s, 0, 0), p = Vector3.ProjectOnPlane(f, u); float a = Mathf.Atan2(Vector3.Dot(p, md), Vector3.Dot(p, fw)) * Mathf.Rad2Deg, ok = Mathf.Clamp(a, -Bak, An), over = Mathf.Abs(a - ok);
                if (over > 1) { float soft = Mathf.Clamp01((bend - 16) / 14); if (over * soft > 6) why = "팔꿈치"; var to = (Mathf.Cos(ok * Mathf.Deg2Rad) * fw + Mathf.Sin(ok * Mathf.Deg2Rad) * md) * p.magnitude + u * Vector3.Dot(f, u); f = Vector3.Slerp(f, to.normalized, soft); Put(L, H, C * f); }
            }
            // 손목
            var fore = (H.position - L.position).normalized; var hd = H.rotation * Quaternion.Inverse(hr[i]) * f0[i]; float w_ = Vector3.Angle(fore, hd); if (w_ > Son) { if (w_ > Son + 14) why = why == "" ? "손목" : why; if (!gugyeong) H.rotation = Quaternion.Slerp(Quaternion.identity, Aim(hd, fore), (w_ - Son) / w_) * H.rotation; }
            if (why != "") Jeok(why, i, bend);
        }
    }
    void Put(Transform L, Transform H, Vector3 to) { if (gugyeong) return; L.rotation = Aim((H.position - L.position).normalized, to) * L.rotation; }

    // 어디서 꺾였는지 적어 둠. 시험이 끝에 적음
    public static readonly Dictionary<string, float> Mok = new Dictionary<string, float>();
    void Jeok(string why, int i, float bend)
    {
#if DEVELOPMENT_BUILD || MAKCHA_TEST
        string how = b.frozen ? "놀이" : b.Tago ? "기구" : b.doing != "" ? "자세 " + b.doing : b.body != "" ? "몸 " + b.body : b.act && b.act.reachW > .05f ? "뻗음" : folk.grip[i].w > .05f ? "잡음" : b.jit && b.jit.Now != "" ? "손짓 " + b.jit.Now : folk.Donging ? "동작 " + folk.DongN : folk.speed > .3f ? "걷기" : "서기"; string key = $"{why} | {how}"; Mok.TryGetValue(key, out float v); Mok[key] = v + Time.deltaTime;
#endif
    }
    public static string Da() { var l = new List<KeyValuePair<string, float>>(Mok); l.Sort((a, b) => b.Value.CompareTo(a.Value)); var s = ""; foreach (var q in l) if (q.Value > .1f) s += $"\n   {q.Value:0.0}초 {q.Key}"; return s == "" ? " 없음" : s; }
}
