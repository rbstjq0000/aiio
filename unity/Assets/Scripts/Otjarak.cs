using UnityEngine;

// 다리를 들 때 윗옷 자락이 허벅지 위로 올라가게, 다리가 지금 어디 있나를 셰이더(Cartoon의 Jarak)에 알려 줌. 자세가 다 정해진 다음에 돎. FolkAnim이 알아서 붙임
[DefaultExecutionOrder(97)]
public class Otjarak : MonoBehaviour
{
    static readonly int[] J_ = { Shader.PropertyToID("_Dari0"), Shader.PropertyToID("_Dari1") }, D_ = { Shader.PropertyToID("_DariD0"), Shader.PropertyToID("_DariD1") }, N_ = { Shader.PropertyToID("_DariN0"), Shader.PropertyToID("_DariN1") };
    SkinnedMeshRenderer skin; Transform hips, chest; readonly Transform[] u = new Transform[2], l = new Transform[2]; Vector3 hd, hf, cd, cf; float far, sgn; MaterialPropertyBlock b; bool was, ok;

    public static Otjarak On(GameObject g) { if (g.TryGetComponent<Otjarak>(out var o)) return o; o = g.AddComponent<Otjarak>(); o.Jae(); return o; }
    // 처음 선 자세에서 재 두기
    void Jae()
    {
        if (b != null) return; b = new MaterialPropertyBlock(); skin = GetComponentInChildren<SkinnedMeshRenderer>(true); if (!skin) return; foreach (var t in skin.bones) if (t) switch (t.name) { case "Hips": hips = t; break; case "Chest": chest = t; break; case "LegUL": u[0] = t; break; case "LegUR": u[1] = t; break; case "LegLL": l[0] = t; break; case "LegLR": l[1] = t; break; }
        if (!hips || !chest || !u[0] || !u[1] || !l[0] || !l[1]) return; var bp = skin.sharedMesh.bindposes; var bn = skin.bones; Vector3 At(Transform t) => bp[System.Array.IndexOf(bn, t)].inverse.GetColumn(3); Vector3 In(Transform t, Vector3 d) => bp[System.Array.IndexOf(bn, t)].MultiplyVector(d).normalized;
        // 옷본 자세에서의 앞이랑 아래. 옷본 자리는 발끝이 앞, 엉덩이에서 무릎이 아래
        var a0 = At(u[0]); var dn = ((At(l[0]) + At(l[1])) - (a0 + At(u[1]))).normalized; var side = (a0 - At(u[1])).normalized; var fw = Vector3.Cross(side, -dn).normalized; far = (At(l[0]) - a0).magnitude; hd = In(hips, dn); hf = In(hips, fw); cd = In(chest, dn); cf = In(chest, fw); ok = true;
    }
    void LateUpdate() => Geo();
    public void Geo()
    {
        if (b == null) Jae(); if (!ok || !skin.isVisible && Application.isPlaying) return; var r = (u[0].position - u[1].position).normalized; float sc = (l[0].position - u[0].position).magnitude; bool any = false; var on = new Vector2();
        for (int i = 0; i < 2; i++) { var d = (l[i].position - u[i].position).normalized; on[i] = Mathf.Max(Up(d, hips.TransformDirection(hd), hips.TransformDirection(hf), sc > .30f), Up(d, chest.TransformDirection(cd), chest.TransformDirection(cf), sc > .30f)); any |= on[i] > 0; }
        if (!any && !was) return; was = any; skin.GetPropertyBlock(b);
        for (int i = 0; i < 2; i++) { Vector3 p = u[i].position, d = (l[i].position - p).normalized, n = Vector3.Cross(d, r).normalized; b.SetVector(J_[i], new Vector4(p.x, p.y, p.z, on[i])); b.SetVector(D_[i], new Vector4(d.x, d.y, d.z, sc)); b.SetVector(N_[i], new Vector4(n.x, n.y, n.z, sc / .195f)); }
        skin.SetPropertyBlock(b);
    }
    // 다리를 앞으로 얼마나 들었나. 38도부터 62도 사이에서 켜짐. 어른(eo)은 옷이 엉덩이를 덮어서 조금만 들어도 켜짐
    static float Up(Vector3 d, Vector3 down, Vector3 fwd, bool eo) => Mathf.SmoothStep(0, 1, (Mathf.Atan2(Vector3.Dot(d, fwd), Vector3.Dot(d, down)) * Mathf.Rad2Deg - (eo ? 14 : 38)) / 24);
}
