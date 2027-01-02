using UnityEngine;

// 걷기, 뛰기, 서기, 말하기를 사람이 만든 동작(Dongjak)으로. FolkAnim.real을 켜면 이쪽이고 이야기에서는 늘 켜 둠
// 앉기나 깽깽이처럼 자료에 없는 것은 FolkAnim이 계산한 자세 그대로 둠. 셈은 Ttwigi에서 가져옴(사용자가 괜찮다고 한 움직임)
public partial class FolkAnim
{
    public static bool real; [HideInInspector] public float say;      // say는 말하는 정도 0~1. 손짓이 붙음
    const float StepW = 1.02f, StepR = .60f, StepD = .73f;
    Jase rp, ra, rq; Dongjak dIdle, dTalk, dWalk, dJog, dDash, dJjo, dJjoI; bool jjoG; Bone[] rAll; Quaternion[] rWas; Vector3 rHip; readonly Vector3[] rAnkle = new Vector3[2], rLeg = new Vector3[2], rThigh = new Vector3[2], rShin = new Vector3[2]; float rL, rPh, rV, rId, rSay, rOn; bool big;

    void RealBind()
    {
        Vector3 P(Transform t) => transform.InverseTransformPoint(t.position); rHip = P(hips.t); big = wrist.y > .75f; rId = seed * 7.7f;
        for (int i = 0; i < 2; i++) { var u = P(legU[i].t); var l = P(legL[i].t); rAnkle[i] = P(foot[i].t); rLeg[i] = u - rHip; rThigh[i] = l - u; rShin[i] = rAnkle[i] - l; }
        rL = rThigh[0].magnitude + rShin[0].magnitude; rAll = new[] { hips, spine, chest, head, armU[0], armL[0], armU[1], armL[1], legU[0], legL[0], foot[0], legU[1], legL[1], foot[1] }; rWas = new Quaternion[rAll.Length]; jAt = new[] { P(hips.t), P(spine.t), P(chest.t), P(head.t), P(armU[0].t), P(armU[1].t) };
    }

    static float E01(float x) { x = Mathf.Clamp01(x); return x * x * (3 - 2 * x); }
    static Quaternion Un(Quaternion q, float k) { var u = q * Vector3.up; return Quaternion.Euler(-Mathf.Atan2(u.z, u.y) * Mathf.Rad2Deg * k, 0, 0) * q; }
    static void Pyeo(Jase a, float hip, float up) { a.q[0] = Un(a.q[0], hip); a.q[1] = Un(a.q[1], hip); a.q[2] = Un(a.q[2], up); }      // 가져온 동작이 어른 것이라 윗등을 폄
    static void Bopok(Jase a, float z, float y) { a.ankle[0].z *= z; a.ankle[1].z *= z; a.hip.y *= y; a.hip.z *= z; }
    void Pal(Jase a, int i, Vector3 up, Vector3 fore, float ku, float kf)
    {
        int o = 4 + 3 * i; var r = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(a.q[o] * upDir[i], up), ku); for (int k = 0; k < 3; k++) a.q[o + k] = r * a.q[o + k];
        r = Quaternion.Slerp(Quaternion.identity, Quaternion.FromToRotation(a.q[o + 1] * foreDir[i], fore), kf); a.q[o + 1] = r * a.q[o + 1]; a.q[o + 2] = r * a.q[o + 2];
    }
    // 허리부터(1) 또는 가슴부터(2) 윗몸을 통째로 돌림. 팔이랑 머리도 같이 감
    static void Gup(Jase a, int from, Quaternion r) { for (int i = from; i < Jase.Foot; i++) a.q[i] = r * a.q[i]; }

    // 가만히 서기. 발은 조금만 벌리고 팔은 툭 늘어뜨리고, 가끔 짝다리를 바꿈
    void Seo(Jase a)
    {
        float w = (float)System.Math.Tanh(3.2f * Mathf.Sin(rId * .62f + seed * 5)), side = big ? .7f : 1; a.hip = new Vector3(.050f * w * side, a.hip.y * .3f - .012f, -.01f); for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1; a.ankle[i] = new Vector3(.055f * sd, 0, .045f * sd * (seed % 1 > .5f ? 1 : -1)); a.q[10 + i] = Quaternion.Euler(0, 13 * sd, 0); a.pole[i] = new Vector3(.2f * sd, 0, 1).normalized; }
        a.q[0] = Quaternion.Euler(0, 3 * w, 4.6f * w * side); a.q[1] = Quaternion.Euler(-2, 1 * w, -1 * w); a.q[2] = Quaternion.Euler(3 + 1.2f * Mathf.Sin(rId * 2.4f), -2 * w, -3.6f * w * side);
        for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1; if (big) { a.q[4 + 3 * i] = Quaternion.Euler(-1 + 1.5f * Mathf.Sin(rId * 1.1f + i), 0, 1.5f * sd); a.q[5 + 3 * i] = Quaternion.Euler(-9, 0, 1.5f * sd); } else Pal(a, i, new Vector3(.17f * sd, -1, -.04f + .02f * Mathf.Sin(rId * 1.1f + i)).normalized, new Vector3(.07f * sd, -1, .17f).normalized, 1, 1); }
    }

    // 사람이 만든 동작 하나를 윗몸에 얹음. 도는 것(Loop)은 sec만큼, 아니면 한 번. 끝나면 스르르 풀림
    string dong = ""; float dgT, dgL, dgK, dgW, dgM; bool dgF; Dongjak dg; public bool Donging => dong != ""; public string DongN => dong;
    public void Dong(string n, float sec = 0, float from = 0, float w = 1, bool flip = false, float pace = 1) { var d = Dongjak.Get(n); if (d == null) return; if (dong == n) { dgL = Mathf.Max(dgL, dgK + sec); return; } dg = d; dong = n; dgT = from * d.time; dgK = 0; dgL = sec > 0 ? sec : d.time * (1 - from) / pace; dgM = w; dgF = flip; dgP = pace; } float dgP = 1;
    public void DongEnd() { if (dong != "") dgL = Mathf.Min(dgL, dgK + .25f); }
    void Dong_(Jase a, float dt)
    {
        bool on = dong != "" && dgK < dgL - .25f; dgW = Mathf.MoveTowards(dgW, on ? 1 : 0, dt * (on ? 4.2f : 3.2f)); if (dg == null) return; dgK += dt; dgT += dt * dgP; if (!on && dgW <= 0) { dong = ""; dg = null; return; }
        float u = dgT / dg.time; if (dong.EndsWith("Loop")) dg.Loop(u, ra); else dg.At(Mathf.Clamp01(u) * dg.Jang, ra); if (dgF) { rq.Flip(ra); ra.Set(rq); } Pyeo(ra, .2f, .72f); float q = E01(dgW) * dgM;
        for (int i = 1; i < Jase.Foot; i++) a.q[i] = Quaternion.Slerp(a.q[i], ra.q[i], i < 4 ? q * .7f : q); a.hip.y += (ra.hip.y - dIdle0) * q * .6f; dgHead = q; dgTurn = ra.q[3];
    }
    float dIdle0 = -.055f, dgHead; Quaternion dgTurn = Quaternion.identity;

    void Real_(float dt, float surgeX, float bankX)
    {
        bool can = real && !hold && beat < 0 && arms <= 0 && fold[0] <= 0 && fold[1] <= 0 && (jjoG = crouch <= 0 || jjoR || speed > (jjoG ? .15f : .30f)); /* 쪼그리고 가만히 있을 땐 계산한 자세 */ rOn = dt > 0 ? Mathf.MoveTowards(rOn, can ? 1 : 0, dt * 5) : can ? 1 : 0; float k = E01(rOn) * (1 - E01(sit)) * (1 - Mathf.Clamp01(tiptoe)); if (k <= .001f) return;
        if (rp == null) { rp = new Jase(); ra = new Jase(); rq = new Jase(); dIdle = Dongjak.Get("Idle_Loop"); dTalk = Dongjak.Get("Idle_Talking_Loop"); dWalk = Dongjak.Get("Walk_Loop"); dJog = Dongjak.Get("Jog_Fwd_Loop"); dDash = Dongjak.Get("Sprint_Loop"); dJjo = Dongjak.Get("Crouch_Fwd_Loop"); dJjoI = Dongjak.Get("Crouch_Idle_Loop"); }
        float step = still ? 0 : dt, was = rPh; rV = dt > 0 ? Mathf.Lerp(rV, speed, 1 - Mathf.Exp(-13 * dt)) : speed; rId += step; rSay = dt > 0 ? Mathf.MoveTowards(rSay, say, dt * 3.2f) : say; float v = rV, kw = E01(v / .7f), kr = E01((v - 1.35f) / 1.3f), kd = E01((v - 3.4f) / 1.3f);
        float len = Mathf.Lerp(Mathf.Lerp(dWalk.pace * dWalk.time * StepW, dJog.pace * dJog.time * StepR, kr), dDash.pace * dDash.time * StepD, kd) * rL * transform.lossyScale.x;
        // 쪼그려 걷기. 동작이 다리 길이의 반쯤 낮아진 것이라 crouch .5가 다 쪼그린 것. 빨리 가면 보폭이랑 박자를 반씩 늘림
        float jj = Mathf.Clamp01(crouch / .50f), sj = 1; if (jj > 0) { sj = Mathf.Clamp(Mathf.Sqrt(v / (dJjo.pace * rL * transform.lossyScale.x)), .85f, Mathf.Lerp(1.25f, 1.50f, (v - 1.5f) / 1.5f)); len = Mathf.Lerp(len, dJjo.pace * dJjo.time * sj * 1.15f * rL * transform.lossyScale.x, jj); }
        if (speed < .12f) { if (v < .15f) rPh = Mathf.Repeat(rPh, 1) < .5f ? 0 : .5f; } else rPh += (backward ? -1 : 1) * speed / len * step; if (speed > .3f && Mathf.Floor((rPh - .10f) * 2) != Mathf.Floor((was - .10f) * 2)) Step?.Invoke();

        dIdle.Loop(rId / dIdle.time, rp); Seo(rp); if (jj > 0) { dJjoI.Loop(rId / dJjoI.time, rq); if (Mathf.Abs(Mathf.Repeat(rPh, 1) - .5f) < .25f) { ra.Flip(rq); rq.Set(ra); } Pyeo(rq, .15f, .60f); rp.To(rq, jj); }
        Jit_(rp, 1);
        if (rSay > 0) { float q = E01(rSay) * .80f; dTalk.Loop((rId + seed * 3) / dTalk.time, ra); Pyeo(ra, 0, .75f); for (int i = 1; i < Jase.Foot; i++) rp.q[i] = Quaternion.Slerp(rp.q[i], ra.q[i], i < 4 ? q * .6f : q); if (big) for (int i = 0; i < 2; i++) for (int j = 0; j < 3; j++) rp.q[4 + 3 * i + j] = Quaternion.Euler(0, 0, (i == 0 ? 6 : -6) * q) * rp.q[4 + 3 * i + j]; }
        dgHead = 0; Dong_(rp, step);
        if (kw > 0)
        {
            dWalk.Loop(rPh, ra); Bopok(ra, StepW, 1); Pyeo(ra, 0, .6f); for (int i = 0; i < 2; i++) { var u = ra.q[4 + 3 * i] * upDir[i]; Pal(ra, i, u, (u + new Vector3(0, -.12f, .22f)).normalized, 0, .7f); }
            if (kr > 0) { dJog.Loop(rPh, rq); Bopok(rq, StepR, .85f); Pyeo(rq, .35f, .66f); ra.To(rq, kr); } if (kd > 0) { dDash.Loop(rPh, rq); Bopok(rq, StepD, .9f); Pyeo(rq, .30f, .50f); ra.To(rq, kd); }
            if (jj > 0) { dJjo.Loop(rPh, rq); Bopok(rq, sj, 1); Pyeo(rq, .15f, .60f); ra.To(rq, jj); }
            if (big) for (int i = 0; i < 2; i++) for (int j = 0; j < 3; j++) ra.q[4 + 3 * i + j] = Quaternion.Euler(0, 0, i == 0 ? 9 : -9) * ra.q[4 + 3 * i + j]; rp.To(ra, kw);
            for (int i = 0; i < 2; i++) { var q = rp.q[4 + 3 * i]; var bend = q * Quaternion.Euler(-16 * kr, 0, 0) * Quaternion.Inverse(q); rp.q[5 + 3 * i] = bend * rp.q[5 + 3 * i]; rp.q[6 + 3 * i] = bend * rp.q[6 + 3 * i]; }      // 애들은 뛸 때 팔꿈치를 더 접음
        }
        Ko_(rp, kw, step); if (gide != 0 || eop > 0) Gun_(rp, step); else eopPh = 0;
        // 숙임, 굽은 등, 손 뻗을 때 따라가는 몸
        float b = (stoop + lean) * .5f; if (b != 0 || pull.sqrMagnitude > .01f) { Gup(rp, 1, Quaternion.Euler(b + pull.x * .45f, pull.y * .45f, pull.z * .4f)); Gup(rp, 2, Quaternion.Euler(b + pull.x * .55f, pull.y * .55f, pull.z * .6f)); }
        if (bitulW > 0) { float y = Mathf.Clamp(bitul, -66, 66) * bitulW, p_ = bitulP * bitulW; Gup(rp, 1, Quaternion.Euler(p_ * .5f, y * .48f, 0)); Gup(rp, 2, Quaternion.Euler(p_ * .5f, y * .52f, 0)); }      // 허리 반, 가슴 반
        var body = transform.rotation; var tilt = Quaternion.Euler(surgeX * .45f, 0, bankX * Mathf.Clamp01(v / 2.2f)); var hip = tilt * (rHip + rp.hip * rL) + Vector3.up * climb; for (int i = 0; i < Jase.Foot; i++) rp.q[i] = tilt * rp.q[i]; sonQ = body * rp.q[6]; sonF = Time.frameCount;
        // 달릴 때 두 발이 다 뜨는 높이를 반으로
        float Low(int i, Quaternion f) => Mathf.Min((f * new Vector3(0, -rAnkle[i].y, .125f)).y, (f * new Vector3(0, -rAnkle[i].y, -.035f)).y); float air = 9; for (int i = 0; i < 2; i++) air = Mathf.Min(air, rAnkle[i].y + rp.ankle[i].y * rL + Low(i, rp.q[Jase.Foot + i])); air = koR && koW > 0 || eop > 0 ? 0 : Mathf.Max(0, air) * .55f; hip.y -= air; rp.ankle[0].y -= air / rL; rp.ankle[1].y -= air / rL;

        for (int i = 0; i < rAll.Length; i++) rWas[i] = rAll[i].t.localRotation; var hipWas = hips.t.localPosition; for (int i = 0; i < 2; i++) { rFw[i] = foot[i].t.position; rFr[i] = foot[i].t.rotation; } var up = Vector3.up * hop;
        hips.t.SetPositionAndRotation(transform.TransformPoint(hip + up), body * rp.q[0] * hips.rest); spine.t.rotation = body * rp.q[1] * spine.rest; chest.t.rotation = body * rp.q[2] * chest.rest;
        head.t.rotation = body * Quaternion.Euler(gaze.y + (stoop + lean) * .12f + 1.6f * Mathf.Sin(rPh * 12.566f + 1.2f) * kr, gaze.x + Mathf.Clamp(rate * .05f, -18, 18), gaze.x * .05f + stance * 1.2f + 2 * Mathf.Sin(rPh * 6.283f) * kr) * head.rest; if (bitulW > 0) head.t.rotation = Quaternion.Slerp(head.t.rotation, body * Quaternion.Euler(bitulP * -.6f, Mathf.Clamp(bitulH, -92, 92), 0) * head.rest, bitulW); if (koR && koW > 0) head.t.rotation = Quaternion.Slerp(head.t.rotation, body * rp.q[3] * head.rest, E01(koW));
        for (int i = 0; i < 2; i++)
        {
            armU[i].t.rotation = body * rp.q[4 + 3 * i] * armU[i].rest; armL[i].t.rotation = body * rp.q[5 + 3 * i] * armL[i].rest;
            var root = hip + rp.q[0] * rLeg[i]; var f = rp.q[Jase.Foot + i]; var an = rAnkle[i] + rp.ankle[i] * rL; float low = Low(i, f) + an.y; if (low < 0) an.y -= low; float th = rThigh[i].magnitude, sh = rShin[i].magnitude;
            var d = an - root; float far = Mathf.Clamp(d.magnitude, Mathf.Abs(th - sh) + .03f, (th + sh) * .998f); var e = d.normalized; var pole = Vector3.ProjectOnPlane(rp.pole[i], e).normalized; float c = Mathf.Clamp((th * th + far * far - sh * sh) / (2 * th * far), -1, 1); var knee = root + e * (th * c) + pole * (th * Mathf.Sqrt(1 - c * c)); an = root + e * far;
            Quaternion Aim(Vector3 to, Vector3 from) => Quaternion.LookRotation(to, pole) * Quaternion.Inverse(Quaternion.LookRotation(from, Vector3.forward));
            legU[i].t.rotation = body * Aim(knee - root, rThigh[i]) * legU[i].rest; legL[i].t.rotation = body * Aim(an - knee, rShin[i]) * legL[i].rest; foot[i].t.rotation = body * f * foot[i].rest;
        }
        if (k < 1)
        {
            // 관절 각도만 섞으면 발이 밀리고 땅에 박힘. 발 자리를 섞고 다리를 거기 다시 맞춤(Acting.Butim이랑 같음)
            var fn = (foot[0].t.position, foot[1].t.position); var fr = (foot[0].t.rotation, foot[1].t.rotation); for (int i = 0; i < rAll.Length; i++) rAll[i].t.localRotation = Quaternion.Slerp(rWas[i], rAll[i].t.localRotation, k); hips.t.localPosition = Vector3.Lerp(hipWas, hips.t.localPosition, k);
            for (int i = 0; i < 2; i++) { Dachim(i, Vector3.Lerp(rFw[i], i == 0 ? fn.Item1 : fn.Item2, k)); foot[i].t.rotation = Quaternion.Slerp(rFr[i], i == 0 ? fr.Item1 : fr.Item2, k); }
        }
    }
    readonly Vector3[] rFw = new Vector3[2]; readonly Quaternion[] rFr = new Quaternion[2];
    // 발목을 p에. 무릎은 지금 보는 쪽 그대로
    void Dachim(int i, Vector3 p)
    {
        Vector3 h = legU[i].t.position, n = legL[i].t.position, f = foot[i].t.position; float a = (n - h).magnitude, b = (f - n).magnitude; var d = p - h; float m = Mathf.Clamp(d.magnitude, Mathf.Abs(a - b) + .02f, (a + b) * .999f); var e = d.normalized; var o = (Vector3.ProjectOnPlane(n - h, e) + Vector3.ProjectOnPlane(transform.forward, e) * .02f).normalized; float c = Mathf.Clamp((a * a + m * m - b * b) / (2 * a * m), -1, 1); var g = h + e * (a * c) + o * (a * Mathf.Sqrt(1 - c * c));
        legU[i].t.rotation = Quaternion.FromToRotation(n - h, g - h) * legU[i].t.rotation; legL[i].t.rotation = Quaternion.FromToRotation(foot[i].t.position - legL[i].t.position, h + e * m - legL[i].t.position) * legL[i].t.rotation;
    }
}
