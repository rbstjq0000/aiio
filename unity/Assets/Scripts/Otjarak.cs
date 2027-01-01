using UnityEngine;

// 옷이 몸을 따라 비키게, 팔다리가 지금 어디 있나를 셰이더(Cartoon의 Mil)에 알려 줌. 자세가 다 정해진 다음에 돎. FolkAnim이 알아서 붙임
// 다리를 들면 윗옷 자락이 허벅지 위로(Jarak), 팔이랑 무릎을 접으면 소매랑 바지 밑단이 팔뚝이랑 종아리에 밀려 올라가고(Soja), 앉으면 반바지가 허벅지에 얹히고(Eonda), 숙이면 배에 접힌 줄이 생김(_Jeop)
[DefaultExecutionOrder(97)]
public class Otjarak : MonoBehaviour
{
    public static float kkeum;      // 1이면 새로 넣은 것(소매, 바지, 결, 줄)을 다 끔. 시험에 -jeong "Otjarak.kkeum=1"
    static int Id(string n) => Shader.PropertyToID(n); static readonly int[] J_ = { Id("_Dari0"), Id("_Dari1") }, D_ = { Id("_DariD0"), Id("_DariD1") }, N_ = { Id("_DariN0"), Id("_DariN1") }, M_ = { Id("_MadiA0"), Id("_MadiA1"), Id("_MadiA2"), Id("_MadiA3") }, MD_ = { Id("_MadiD0"), Id("_MadiD1"), Id("_MadiD2"), Id("_MadiD3") }, MN_ = { Id("_MadiN0"), Id("_MadiN1"), Id("_MadiN2"), Id("_MadiN3") }; static readonly int Jeop_ = Id("_Jeop"), Kkeum_ = Id("_OtKkeum");
    SkinnedMeshRenderer skin; Transform hips, chest; readonly Transform[] u = new Transform[2], l = new Transform[2], au = new Transform[2], al = new Transform[2], ft = new Transform[2]; Vector3 hd, hf, cd, cf; readonly Vector3[] fore = new Vector3[2]; float pal; MaterialPropertyBlock b; bool was, ok, arm;

    public static Otjarak On(GameObject g) { if (g.TryGetComponent<Otjarak>(out var o)) return o; o = g.AddComponent<Otjarak>(); o.Jae(); return o; }
    // 처음 선 자세에서 재 두기
    void Jae()
    {
        if (b != null) return; b = new MaterialPropertyBlock(); skin = GetComponentInChildren<SkinnedMeshRenderer>(true); if (!skin) return; Transform h0 = null, h1 = null; foreach (var t in skin.bones) if (t) switch (t.name) { case "Hips": hips = t; break; case "Chest": chest = t; break; case "LegUL": u[0] = t; break; case "LegUR": u[1] = t; break; case "LegLL": l[0] = t; break; case "LegLR": l[1] = t; break; case "FootL": ft[0] = t; break; case "FootR": ft[1] = t; break; case "ArmUL": au[0] = t; break; case "ArmUR": au[1] = t; break; case "ArmLL": al[0] = t; break; case "ArmLR": al[1] = t; break; case "HandL": h0 = t; break; case "HandR": h1 = t; break; }
        if (!hips || !chest || !u[0] || !u[1] || !l[0] || !l[1] || !ft[0] || !ft[1]) return; var bp = skin.sharedMesh.bindposes; var bn = skin.bones; Vector3 At(Transform t) => bp[System.Array.IndexOf(bn, t)].inverse.GetColumn(3); Vector3 In(Transform t, Vector3 d) => bp[System.Array.IndexOf(bn, t)].MultiplyVector(d).normalized;
        // 옷본 자세에서의 앞이랑 아래. 옷본 자리는 발끝이 앞, 엉덩이에서 무릎이 아래
        var a0 = At(u[0]); var dn = ((At(l[0]) + At(l[1])) - (a0 + At(u[1]))).normalized; var side = (a0 - At(u[1])).normalized; var fw = Vector3.Cross(side, -dn).normalized; hd = In(hips, dn); hf = In(hips, fw); cd = In(chest, dn); cf = In(chest, fw); ok = true;
        // 팔뚝이 뻗은 쪽. 손 뼈가 옷에 안 묶여 있으면 팔은 안 봄
        arm = au[0] && au[1] && al[0] && al[1] && h0 && h1; if (arm) { fore[0] = In(al[0], At(h0) - At(al[0])); fore[1] = In(al[1], At(h1) - At(al[1])); pal = (At(h0) - At(al[0])).magnitude / Mathf.Max(1e-5f, (At(l[0]) - a0).magnitude); }
    }
    public void Dasi() { if (skin) skin.SetPropertyBlock(null); b = null; was = ok = false; Jae(); }      // 몸을 갈아입은 다음
    void LateUpdate() => Geo();
    public void Geo()
    {
        if (b == null) Jae(); if (!ok || !skin.isVisible && Application.isPlaying) return; var r = (u[0].position - u[1].position).normalized; float sc = (l[0].position - u[0].position).magnitude, k = sc / .195f; bool any = false, eo = sc > .30f; var on = new Vector2(); Vector3 hu = hips.TransformDirection(hd), hw = hips.TransformDirection(hf); var jup = new Vector4(); float bae = 0;
        for (int i = 0; i < 2; i++)
        {
            var d = (l[i].position - u[i].position).normalized; float g0 = Gak(d, hu, hw); on[i] = Mathf.Max(Up(g0, eo), Up(Gak(d, chest.TransformDirection(cd), chest.TransformDirection(cf)), eo)); any |= on[i] > 0; bae += Mathf.Max(0, g0 - 50) * .5f;
            jup[2 + i] = Jeop(Vector3.Angle(d, ft[i].position - l[i].position)); if (arm) jup[i] = Jeop(Vector3.Angle(al[i].position - au[i].position, al[i].TransformDirection(fore[i])));
        }
        // 배가 접힌 정도. 골반에서 본 가슴의 숙임 + 허벅지가 올라온 만큼. 어른은 옷이 달라서 안 함
        { var cu = -chest.TransformDirection(cd); bae = eo ? 0 : Mathf.SmoothStep(0, 1, (Mathf.Atan2(Vector3.Dot(cu, hw), Vector3.Dot(cu, -hu)) * Mathf.Rad2Deg + .35f * bae - 25) / 50); } any |= bae > 0 || jup != Vector4.zero; Shader.SetGlobalFloat(Kkeum_, kkeum);
        if (!any && !was) return; was = any; skin.GetPropertyBlock(b); b.SetVector(Jeop_, new Vector4(bae, 0, 0, 0));
        for (int i = 0; i < 2; i++) { Vector3 p = u[i].position, d = (l[i].position - p).normalized, n = Vector3.Cross(d, r).normalized; b.SetVector(J_[i], new Vector4(p.x, p.y, p.z, on[i])); b.SetVector(D_[i], new Vector4(d.x, d.y, d.z, sc)); b.SetVector(N_[i], new Vector4(n.x, n.y, n.z, k)); if (arm) Madi(i, al[i].position, al[i].TransformDirection(fore[i]), au[i].position, pal * sc, jup[i], k); Madi(2 + i, l[i].position, ft[i].position - l[i].position, p, (ft[i].position - l[i].position).magnitude, jup[2 + i], k); }
        skin.SetPropertyBlock(b);
    }
    // 접히는 마디 하나: 관절 자리랑 접힌 정도, 아래 마디가 뻗은 쪽이랑 길이, 옷이 밀려날 쪽(위 마디로 되돌아가는 쪽)이랑 사람 크기
    void Madi(int i, Vector3 p, Vector3 d, Vector3 up, float len, float on, float k) { d.Normalize(); var n = Vector3.ProjectOnPlane(up - p, d).normalized; b.SetVector(M_[i], new Vector4(p.x, p.y, p.z, on)); b.SetVector(MD_[i], new Vector4(d.x, d.y, d.z, len)); b.SetVector(MN_[i], new Vector4(n.x, n.y, n.z, k)); }
    static float Jeop(float a) => Mathf.SmoothStep(0, 1, (a - 45) / 30);
    static float Gak(Vector3 d, Vector3 down, Vector3 fwd) => Mathf.Atan2(Vector3.Dot(d, fwd), Vector3.Dot(d, down)) * Mathf.Rad2Deg;
    // 다리를 앞으로 얼마나 들었나. 38도부터 62도 사이에서 켜짐. 어른(eo)은 옷이 엉덩이를 덮어서 조금만 들어도 켜짐
    static float Up(float a, bool eo) => Mathf.SmoothStep(0, 1, (a - (eo ? 14 : 38)) / 24);
}
