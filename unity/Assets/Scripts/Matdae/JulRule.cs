using System;
using System.Collections.Generic;
using UnityEngine;

// 줄다리기 규칙. 화면이랑 떼어 둠(사람끼리 할 때도 이걸 씀)
//   누운 만큼(L) 버티고, 눕는 동안(V)에만 당겨짐. 다 누웠으면 일어서야 또 당길 수 있는데, 일어선 동안은 못 버팀
//   저쪽이 누워 있으면 확 당겨도 안 오고, 일어서는 틈에 당기면 쭉 옴. 저쪽이 확 당기는 순간 줄을 놓으면 저쪽이 엉덩방아
public class JulRule
{
    public class Mom { public float want, L, V, him = 1, noh, neom; public bool kkwak, nohda, han; public float F; }
    public const float Keut = 2f; public readonly List<Mom>[] pyeon = { new List<Mom>(), new List<Mom>() }; readonly float[] jeo_ = new float[2]; public float X, Vx, paeng, t; readonly float[] myeon = new float[2]; public readonly List<(int kind, int pyeon)> il = new List<(int, int)>();      // X는 깃발. -면 0번 편이 끌어온 것. 일: 0 엉덩방아, 1 헛놓음, 2 확 당겨짐
    public static float Beot(float L) => 1 - (1 - L) * (1 - L);      // 반만 누워도 꽤 버팀. 그래서 반쯤 누워 있다가 틈이 나면 마저 눕는 게 좋음
    public float Nuun(int s) { float a = 0; foreach (var m in pyeon[s]) a += m.neom > 0 || m.noh > 0 ? 0 : Beot(m.L); return a / Mathf.Max(1, pyeon[s].Count); }
    public float Dang(int s) { float a = 0; foreach (var m in pyeon[s]) a += m.neom > 0 || m.noh > 0 ? 0 : Mathf.Max(0, m.V); return a / Mathf.Max(1, pyeon[s].Count); }
    public void Step(float dt)
    {
        il.Clear(); for (; dt > 0; dt -= .01f) Step_(Mathf.Min(dt, .01f));
    }
    void Step_(float dt)
    {
        t += dt; jeo_[0] = Nuun(1); jeo_[1] = Nuun(0); for (int s = 0; s < 2; s++) { myeon[s] -= dt; foreach (var m in pyeon[s]) { if (m.neom > 0) { m.neom -= dt; m.L = Mathf.MoveTowards(m.L, 0, dt * 2); m.V = 0; continue; } float ppa = Mathf.Lerp(1.3f, 4.2f, m.him) * (1 - .30f * Mathf.Clamp01(paeng)), was = m.L; m.L = Mathf.Clamp01(Mathf.MoveTowards(m.L, Mathf.Clamp01(m.want), dt * (m.want > m.L ? ppa : 2.3f))); float v = (m.L - was) / dt; m.V = Mathf.Lerp(m.V, v, 1 - Mathf.Exp(-22 * dt)); float d = Mathf.Max(0, m.V); m.him = Mathf.Clamp01(m.him + dt * (.34f * (1 - m.L) - (.022f + .060f * jeo_[s]) * d * d - (m.kkwak ? .20f : .055f) * m.L)); if (m.noh > 0) m.noh -= dt; } }
        float na = Nuun(0), ne = Nuun(1), da = Dang(0), de = Dang(1); for (int s = 0; s < 2; s++)
        {
            int n = 0; foreach (var m in pyeon[s]) if (m.nohda && m.neom <= 0 && m.noh <= 0) n++; if (n == 0 || n * 2 < pyeon[s].Count) continue; float jeo = s == 0 ? de : da; foreach (var m in pyeon[s]) { m.nohda = false; m.noh = .42f; } if (jeo > 1.1f && myeon[1 - s] <= 0) { myeon[1 - s] = 7; foreach (var m in pyeon[1 - s]) { m.neom = 1.55f; m.V = 0; } foreach (var m in pyeon[s]) m.noh = .12f; Vx *= .2f; il.Add((0, 1 - s)); } else { Vx += s == 0 ? .8f : -.8f; il.Add((1, s)); }
        }
        float H(int s, float jeoL) { float a = 0; foreach (var m in pyeon[s]) { if (m.neom > 0 || m.noh > 0) { m.F = 0; continue; } m.F = (.95f * Beot(m.L) * (m.kkwak ? 1.35f : m.han ? .70f : 1) + 1.30f * Mathf.Max(0, m.V) * (1 - .92f * jeoL)) * Mathf.Lerp(.42f, 1, m.him); a += m.F; } return a / Mathf.Max(1, pyeon[s].Count); }
        float fa = H(0, ne), fb = H(1, na), f = fb - fa; paeng = Mathf.Lerp(paeng, Mathf.Min(fa, fb) + .35f * Mathf.Abs(f), 1 - Mathf.Exp(-10 * dt)); float him = Mathf.Max(0, Mathf.Abs(f) - .20f) * Mathf.Sign(f); if (Mathf.Abs(him) > 1.6f && Mathf.Abs(Vx) < .5f) il.Add((2, him > 0 ? 1 : 0)); Vx += him * 3.0f * dt; Vx *= Mathf.Exp(-3.6f * dt); X += Vx * dt;
    }
}

// 컴퓨터 머리. 사람처럼 조금 늦게 보고, 눕고 버티다가 틈을 봐서 일어섰다 확 눕는다
public class JulMeori
{
    readonly System.Random r; readonly float s; readonly Queue<(float t, float L, float V)> bon = new Queue<(float, float, float)>(); float t, d, gil, L, V, bun; int ga; public int Ga => ga; public JulMeori(float somssi, int ssi) { s = somssi; r = new System.Random(ssi); gil = R(.4f, 1); } float R(float a, float b) => a + (float)r.NextDouble() * (b - a);
    public void Haru(JulRule.Mom m, float jeoL, float jeoV, bool jeoNeom, float dt)
    {
        t += dt; d += dt; bon.Enqueue((t, jeoL, jeoV)); float neut = Mathf.Lerp(.44f, .19f, s); while (bon.Count > 1 && bon.Peek().t < t - neut) { var q = bon.Dequeue(); L = q.L; V = q.V; } void Ga_(int n, float g) { ga = n; d = 0; gil = g; } m.nohda = false; m.kkwak = ga == 0 && V > .9f && m.him > .25f && s > .25f;
        if (m.neom > 0) { Ga_(1, .1f); m.want = 0; return; }
        if (jeoNeom && ga == 0 && d > .1f) Ga_(1, R(.12f, .2f));
        switch (ga)
        {
            case 0:      // 버팀
                if (V > .8f) bun = Mathf.Min(1, bun + dt * 1.6f); else bun = Mathf.Max(0, bun - dt * .25f); m.want = Mathf.Lerp(.95f, .50f, s * s * .4f + s * .6f) + bun * .34f * s; if (L < .62f && V < .1f && m.L < .8f) { Ga_(2, 1); break; }
                if (V > 1.3f && m.L > .3f && r.NextDouble() < s * .5f * dt && m.him > .2f) { m.nohda = true; Ga_(1, .3f); break; }
                // 저쪽도 일어서거나 지쳐 보이면 나도 일어섬. 못하는 애는 아무 때나
                float na = jeoNeom ? Mathf.Lerp(2, 16, s) : d > gil ? Mathf.Lerp(1.8f, .75f, s) : m.him < .15f ? 1 : 0; if (r.NextDouble() < na * dt) Ga_(1, L < .7f || jeoNeom ? R(.20f, .30f) : R(.26f, .42f) + (m.him < .4f ? .3f : 0) + (1 - s) * .2f); break;
            case 1: m.want = .04f; if (d > gil || V > 1 && d > .06f || L < .5f && V < .1f && m.L < .5f && s > .3f) Ga_(2, 1); break;      // 일어섬. 저쪽이 확 당기면 얼른 도로 누움
            case 2: m.want = 1; if (m.L > .93f || d > 1.2f) Ga_(0, R(.3f, 1.1f)); break;
        }
    }
}
