using UnityEngine;

// 오징어 몸짓. 자리랑 빠르기는 규칙(OjRule)이 정하고 여기서는 자세만 얹음
public partial class Ttwigi
{
    public bool lead, one, wob, down; public int leg; public float hopU = -1, comp, shaky, tug, reel, man, sulk; public Vector3 to;      // lead는 자리를 밖에서 줌, one은 깽깽이, wob은 금 위에서 휘청, down은 엉덩방아, to는 밀려가는 쪽
    float oneK, wobK, downK, reelK, manK, sulkK, wobT;
    public void Lead(Vector3 at, float yaw, Vector3 v) { if (!lead) { lead = true; cc.enabled = false; } transform.SetPositionAndRotation(at, Quaternion.Euler(0, yaw, 0)); lastY = at.y; vel = v; ground = true; vy = 0; braking = turning = rising = false; }
    void Calm() { one = wob = down = false; hopU = -1; comp = shaky = tug = reel = man = sulk = 0; oneK = wobK = downK = reelK = manK = sulkK = 0; }

    void Oj_(float dt)
    {
        float Go(float k, bool on, float up, float dn) => Mathf.MoveTowards(k, on ? 1 : 0, dt / (on ? up : dn)); oneK = Go(oneK, one && !down, .10f, .16f); if (oneK > 0) { Kkaeng(t0); p.To(t0, Ease(oneK)); }
        manK = Mathf.MoveTowards(manK, man, dt * 7); sulkK = Mathf.MoveTowards(sulkK, sulk, dt * 4); if (sulkK > 0) { p.q[1] = Quaternion.Euler(10 * sulkK, 0, 0) * p.q[1]; p.q[2] = Quaternion.Euler(20 * sulkK, 0, 0) * p.q[2]; p.q[3] = Quaternion.Slerp(p.q[3], Quaternion.Euler(38, 0, 0), sulkK); }
        if (manK > 0) for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1, w = .08f * Mathf.Sin(idleT * 13 + i); Arm(p, i, new Vector3(.52f * sd, .86f + w, .10f).normalized, new Vector3(.28f * sd, .96f, .12f).normalized, manK, manK); }
        // 당기기. 뒤로 몸을 눕히면서 팔꿈치를 끌어당김
        if (tug > 0) { float k = Ease(tug); p.hip.y -= .10f * k; p.hip.z -= .08f * k; for (int i = 0; i < 3; i++) p.q[i] = Quaternion.Euler(-9 * k, 0, 0) * p.q[i]; for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1; Arm(p, i, new Vector3(.42f * sd, -.50f, -.55f).normalized, new Vector3(-.10f * sd, .10f, 1).normalized, k, k); } }
        // 밀려남. 몸통이 먼저 넘어가고 팔은 앞에 남음. 두 발이면 뒷발로 버팀
        reelK = Mathf.MoveTowards(reelK, reel, dt * (reel > 0 ? 14 : 6)); if (reelK > 0)
        {
            float k = Ease(reelK); var l = transform.InverseTransformDirection(to); l.y = 0; l = l.sqrMagnitude > .01f ? l.normalized : Vector3.back; if (oneK < .5f) { t0.Set(brake); for (int i = 0; i < 4; i++) t0.q[i] = p.q[i]; t0.ankle[0] = new Vector3(.08f, .03f, 0) - l * .34f; t0.ankle[1] = new Vector3(-.08f, .03f, 0) + l * .30f; t0.hip = l * .10f + Vector3.down * .13f; for (int i = 4; i < 10; i++) t0.q[i] = p.q[i]; p.To(t0, k); }
            var tilt = Quaternion.AngleAxis(17 * k, Vector3.Cross(Vector3.up, l)); for (int i = 0; i < 3; i++) p.q[i] = (i == 0 ? tilt : i == 1 ? tilt : Quaternion.Slerp(Quaternion.identity, tilt, .5f)) * p.q[i]; for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1; Arm(p, i, (new Vector3(.62f * sd, .10f, 0) - l * .75f).normalized, (new Vector3(.30f * sd, .40f, 0) - l * .80f).normalized, k, k); }
        }
        // 금 위에서 휘청. 발끝으로 서서 두 팔을 마구 돌림
        wobT = wob ? wobT + dt : 0; wobK = Go(wobK, wob, .07f, .14f); if (wobK > 0)
        {
            float k = Ease(wobK), a = Time.time * 17; var l = transform.InverseTransformDirection(to); l.y = 0; l.Normalize(); var tilt = Quaternion.AngleAxis((13 + 8 * Mathf.Sin(Time.time * 11)) * k, Vector3.Cross(Vector3.up, l)); for (int i = 0; i < 3; i++) p.q[i] = tilt * p.q[i]; p.hip += -l * .10f * k;
            for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1, u = a + i * 2.4f; var v = new Vector3(.75f * sd, .85f * Mathf.Sin(u), .70f * Mathf.Cos(u)).normalized; Arm(p, i, v, (v + new Vector3(.2f * sd, .25f, .1f)).normalized, k, k); if (oneK < .5f) { p.ankle[i] = Vector3.Lerp(p.ankle[i], new Vector3(.02f * sd, .07f, .02f * sd), k); p.q[10 + i] = Quaternion.Slerp(p.q[10 + i], Quaternion.Euler(30, 8 * sd, 0), k); } }
        }
        downK = Go(downK, down, .20f, .34f); if (downK > 0) { Kkung(t0); p.To(t0, Ease(downK)); }
    }

    // 깽깽이. 한쪽 무릎을 접어 뒤로 들고 팔을 벌려 균형 잡음. 뜰 때 팔이 올라가고 디딜 때 무릎이 눌림. 다리가 풀리면 팔을 더 크게 휘저음
    void Kkaeng(Jase a)
    {
        int s = leg, r = 1 - leg; float sd = s == 0 ? 1 : -1, air = hopU < 0 ? 0 : Mathf.Sin(Mathf.Clamp01(hopU) * Mathf.PI), run = Mathf.Clamp01(speed / 2.6f), idle_ = 1 - run, sway = Mathf.Sin(idleT * 5.2f) * idle_, sh = shaky * Mathf.Sin(Time.time * 23);
        a.hip = new Vector3(.01f * sd + .015f * sway, -.045f - .13f * comp + .02f * air, .02f * run); a.q[0] = Quaternion.Euler(4 + 6 * run + 5 * comp, 0, -4 * sd + 2 * sway + 3 * sh); a.q[1] = Quaternion.Euler(6 + 6 * run + 6 * comp - 4 * air, 0, 2 * sd - 2 * sway + 4 * sh); a.q[2] = Quaternion.Euler(7 + 5 * run + 6 * comp - 5 * air, 0, 3 * sd - 2 * sway); a.q[3] = Quaternion.Euler(2, 0, 0);
        a.ankle[s] = new Vector3(-.055f * sd, .02f + .07f * air, -.02f + .10f * run * ((hopU < 0 ? .5f : hopU) - .4f)); a.q[10 + s] = Quaternion.Euler(26 * air, 6 * sd, 0); a.pole[s] = new Vector3(.10f * sd, 0, 1).normalized;
        a.ankle[r] = new Vector3(.03f * sd, .50f + .05f * air, -.36f - .05f * air); a.q[10 + r] = Quaternion.Euler(74, -8 * sd, 0); a.pole[r] = new Vector3(-.16f * sd, -.25f, 1).normalized;
        for (int i = 0; i < 2; i++) { float d = i == 0 ? 1 : -1, f = air * .42f - comp * .25f + sway * .10f * d + shaky * .5f * Mathf.Sin(Time.time * 15 + i * 2.2f); Arm(a, i, new Vector3(.82f * d, -.34f + f, .08f).normalized, new Vector3(.52f * d, .30f + f * .8f, .42f).normalized, 1, 1); }
    }
    // 엉덩방아
    void Kkung(Jase a)
    {
        a.hip = new Vector3(0, -.84f, -.12f); a.q[0] = Quaternion.Euler(-16, 0, 0); a.q[1] = Quaternion.Euler(-10, 0, 0); a.q[2] = Quaternion.Euler(6, 0, 0); a.q[3] = Quaternion.Euler(14, 0, 0);
        for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1; a.ankle[i] = new Vector3(.09f * sd, .03f, .50f + .06f * sd); a.q[10 + i] = Quaternion.Euler(-28, 16 * sd, 0); a.pole[i] = new Vector3(.25f * sd, 1, .35f).normalized; Arm(a, i, new Vector3(.40f * sd, -.70f, -.48f).normalized, new Vector3(.12f * sd, -.86f, -.30f).normalized, 1, 1); }
    }
}
