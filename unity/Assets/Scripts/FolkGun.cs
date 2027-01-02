using UnityEngine;

// 군대놀이 몸(Iyagi/DongGun.cs). 걷기, 쪼그리기는 사람이 만든 동작 그대로 두고 그 위에 엎드리기랑 옆으로 기울여 내다보기를 얹음. 쓰러지기는 Death01을 통째로
public partial class FolkAnim
{
    [System.NonSerialized] public bool koR, jjoR;      // koR은 얹은 동작을 어른 것 그대로(드러눕는 데까지), jjoR은 쪼그려 가만히 있어도 사람이 만든 동작으로
    [System.NonSerialized] public float eop, gide, nuwoB;      // 엎드린 만큼 0~1, 옆으로 내민 만큼 -1~1(자기 오른쪽이 +), 누운 채로 들썩이는 만큼
    static readonly int BagA_ = Shader.PropertyToID("_BagA"), BagB_ = Shader.PropertyToID("_BagB");
    // 바가지 안으로 머리를 누름. 자리는 테두리 한가운데, 반지름 0이면 벗은 것. 매 장 맨 뒤에
    public void Bagaji(Vector3 p, Vector3 up, float r, float h = 1.21f) { Bind(); block.SetVector(BagA_, new Vector4(p.x, p.y, p.z, r)); block.SetVector(BagB_, new Vector4(up.x, up.y, up.z, h)); skin.SetPropertyBlock(block); }
    float eopPh; Jase eo; public float EopPh => eopPh;
    void Gun_(Jase a, float dt)
    {
        if (gide != 0)
        {
            // 발은 두고 허리부터 옆으로. 오른쪽으로 기울면 z가 -
            float g = gide; a.hip.x += .09f * g / rL; a.q[0] = Quaternion.Euler(0, 0, -7 * g) * a.q[0]; Gup(a, 1, Quaternion.Euler(0, 0, -12 * g)); Gup(a, 2, Quaternion.Euler(0, 0, -14 * g));
        }
        if (eop <= 0) { eopPh = 0; return; } eo ??= new Jase(); float k = E01(eop), v = rV, w = E01(v / .35f); eopPh += (backward ? -1 : 1) * v * dt / .62f; float s = Mathf.Sin(eopPh * 6.2832f);
        // 배를 깔고 가슴만 팔꿈치로 세움. 기어갈 땐 무릎을 번갈아 옆으로 당겨 올림
        eo.Set(a); eo.hip = new Vector3(.018f * s * w, .128f - rHip.y, -.06f) / rL; eo.q[0] = Quaternion.Euler(84, 0, 7 * s * w); eo.q[1] = Quaternion.Euler(70, 0, 5 * s * w); eo.q[2] = Quaternion.Euler(47, 0, -6 * s * w);
        for (int i = 0; i < 2; i++)
        {
            float sd = i == 0 ? 1 : -1, u = Mathf.Max(0, s * sd) * w; var an = new Vector3((.115f + .085f * u) * sd, .050f, -.06f - (rThigh[i].magnitude + rShin[i].magnitude) * Mathf.Lerp(.965f, .70f, u) - .02f); eo.ankle[i] = (an - rAnkle[i]) / rL; eo.pole[i] = Vector3.Slerp(new Vector3(.35f * sd, -1, .1f), new Vector3(sd, -.15f, .25f), u).normalized; eo.q[Jase.Foot + i] = Quaternion.Euler(0, 34 * sd, 0) * Quaternion.Euler(122, 0, 0);
        }
        // 팔이랑 머리 각도는 그대로 두고(팔은 총을 쥔 손이 끌고 감) 몸이랑 다리만 섞음
        for (int i = 0; i < 3; i++) a.q[i] = Quaternion.Slerp(a.q[i], eo.q[i], k); a.hip = Vector3.Lerp(a.hip, eo.hip, k); a.hip.y += .10f * Mathf.Sin(k * 3.1416f) * (1 - k); for (int i = 0; i < 2; i++) { a.ankle[i] = Vector3.Lerp(a.ankle[i], eo.ankle[i], k); a.ankle[i].y += .10f * Mathf.Sin(k * 3.1416f); a.pole[i] = Vector3.Slerp(a.pole[i], eo.pole[i], k); a.q[Jase.Foot + i] = Quaternion.Slerp(a.q[Jase.Foot + i], eo.q[Jase.Foot + i], k); }
        for (int i = 4; i < Jase.Foot; i++) a.q[i] = Quaternion.Slerp(Quaternion.identity, Quaternion.Euler(-38, 0, 0), k) * a.q[i];
    }
}
