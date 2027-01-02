using UnityEngine;

// 손짓(Iyagi/Sonjit.cs)이 몸에 얹는 것. 서 있을 때 골반이랑 발은 여기서 섞고, 팔이랑 고개는 Sonjit이 자세가 다 잡힌 다음에 돌림
public partial class FolkAnim
{
    [System.NonSerialized] public Vector3 jHip, jTilt;                                             // 골반 자리(다리 길이를 1로), 골반 각도
    [System.NonSerialized] public readonly Vector3[] jAnk = new Vector3[2], jTip = new Vector3[2];  // 발목 자리, 발끝 각도(위아래, 안팎)
    [System.NonSerialized] public float jDig, jDigW; [System.NonSerialized] public int jDigF;       // 발끝으로 땅 파기. 뛰기 판에서 쓰던 것
    [System.NonSerialized] public float bitul, bitulP, bitulH, bitulW;      // 윗몸만 비틀기(도, 오른쪽이 +), 젖히기, 고개가 볼 쪽, 세기 0~1. 겨누는 몸(Walker.gyeo)이 씀
    // 사람이 만든 동작 하나를 온몸에 얹음. 부르는 쪽이 매 장 이름이랑 몇 초째인지를 적음. 걷는 중이면 다리는 걸음 그대로. 이름이 바뀌면 koS초 동안 섞임
    [System.NonSerialized] public string ko = ""; [System.NonSerialized] public float koU, koW, koS = .09f; [System.NonSerialized] public Quaternion sonQ = Quaternion.identity; [System.NonSerialized] public int sonF = -9;      // sonQ는 걸음이랑 동작이 시킨 오른손 방향
    string koWas = ""; Jase koA, koZ; float koT = 1; Dongjak koD; public Vector3 SonF => sonQ * foreDir[0];
    void Ko_(Jase a, float kw, float dt)
    {
        if (koW <= 0 || ko == "") { koWas = ""; return; } koA ??= new Jase(); koZ ??= new Jase(); if (ko != koWas) { koT = koWas == "" ? 1 : 0; koZ.Set(koA); koD = Dongjak.Get(ko); koWas = ko; } if (koD == null) return;
        koD.At(Mathf.Clamp01(koU / koD.time) * koD.Jang, ra); if (koR) { if (nuwoB != 0) { ra.q[2] = Quaternion.Euler(nuwoB, 0, 0) * ra.q[2]; ra.q[1] = Quaternion.Euler(nuwoB * .5f, 0, 0) * ra.q[1]; } } else { Pyeo(ra, .15f, .35f); ra.hip = new Vector3(ra.hip.x * .8f, ra.hip.y * .62f, ra.hip.z * .7f); for (int i = 0; i < 2; i++) { ra.ankle[i].x *= .8f; ra.ankle[i].z *= .8f; } } if (koT < 1) { koT = Mathf.Min(1, koT + dt / Mathf.Max(.01f, koS)); rq.Set(koZ); rq.To(ra, E01(koT)); ra.Set(rq); } koA.Set(ra);
        float w = E01(koW), lw = koR ? w : w * (1 - kw); for (int i = 1; i < Jase.Foot; i++) a.q[i] = Quaternion.Slerp(a.q[i], ra.q[i], w); a.q[0] = Quaternion.Slerp(a.q[0], ra.q[0], koR ? w : w * (1 - kw * .75f)); a.hip = Vector3.Lerp(a.hip, ra.hip, lw); for (int i = 0; i < 2; i++) { a.ankle[i] = Vector3.Lerp(a.ankle[i], ra.ankle[i], lw); a.pole[i] = Vector3.Slerp(a.pole[i], ra.pole[i], lw); a.q[Jase.Foot + i] = Quaternion.Slerp(a.q[Jase.Foot + i], ra.q[Jase.Foot + i], lw); }
    }
    [System.NonSerialized] public bool backward;                                                    // 뒤로 걷기

    void Jit_(Jase a, float k)
    {
        if (k <= 0) return; a.hip += jHip * k; a.q[0] = Quaternion.Euler(jTilt * k) * a.q[0];
        for (int i = 0; i < 2; i++) { a.ankle[i] += jAnk[i] * k; a.q[Jase.Foot + i] = a.q[Jase.Foot + i] * Quaternion.Euler(jTip[i] * k); }
        if (jDig > 0) { float d = E01(jDig) * k, w = Mathf.Sin(jDigW), s = jDigF == 0 ? 1 : -1; int o = Jase.Foot + jDigF; a.ankle[jDigF] = Vector3.Lerp(a.ankle[jDigF], new Vector3(.02f * s, .15f + .03f * Mathf.Max(0, w), .10f + .13f * w), d); a.q[o] = Quaternion.Slerp(a.q[o], Quaternion.Euler(44 - 8 * w, 12 * s, 0), d); a.hip.x -= .05f * s * d; a.q[2] = Quaternion.Euler(7 * d, 0, 0) * a.q[2]; }
    }

    // 뼈 여덟 개(골반, 허리, 가슴, 머리, 오른팔 위아래, 왼팔 위아래)랑 처음 각도
    Vector3[] jAt; public void Ppyeo(out Transform[] t, out Quaternion[] r, out Vector3[] at) { Bind(); at = jAt; var b = new[] { hips, spine, chest, head, armU[0], armL[0], armU[1], armL[1] }; t = System.Array.ConvertAll(b, x => x.t); r = System.Array.ConvertAll(b, x => x.rest); }
    public void Palbang(int i, out Vector3 u, out Vector3 f) { Bind(); u = upDir[i]; f = foreDir[i]; }      // 처음 자세에서 위팔이랑 아래팔이 보는 쪽
    // 사람이 만든 동작에서 한쪽 팔이 가는 쪽만 꺼냄(몸 기준). flip이면 반대쪽 팔 것을 뒤집어서
    Jase rj; public void Clip(string n, float sec, int i, bool flip, out Vector3 u, out Vector3 f)
    {
        rj ??= new Jase(); var d = Dongjak.Get(n); if (n.EndsWith("Loop")) d.Loop(sec / d.time, rj); else d.At(Mathf.Clamp01(sec / d.time) * Mathf.Round(d.time * 30), rj); Pyeo(rj, 0, .75f);
        int j = flip ? 1 - i : i; u = rj.q[4 + 3 * j] * upDir[j]; f = rj.q[5 + 3 * j] * foreDir[j]; if (flip) { u.x = -u.x; f.x = -f.x; }
    }
}
