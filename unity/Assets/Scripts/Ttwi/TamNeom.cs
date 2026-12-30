using UnityEngine;

// 낮은 것 넘기(TamNeom)랑 높은 데서 뛰어내려 받기(구르기 TamGureugi, 쪼그려 손 짚기 chak)
public partial class Ttwigi
{
    // ── 넘기 ── 타이어는 뜀틀처럼 두 손 짚고 다리 벌려서, 긴 의자랑 시소는 한 발로 밟고 뛰어서
    public class TamNeom : Tam
    {
        static readonly Yeol Y = new Yeol(      // 초(몫), 엉덩이 들림, 허리, 등, 가슴, 고개, 다리 앞, 무릎, 벌림
            new[] { 0f, 0, 18, 22, 26, 2, 0, 24, 5 }, new[] { .16f, .02f, 46, 56, 66, 18, -26, 30, 8 }, new[] { .34f, .30f, 52, 62, 72, 24, 6, 28, 40 }, new[] { .52f, .37f, 34, 42, 50, 12, 52, 14, 54 }, new[] { .74f, .27f, 14, 18, 22, 4, 56, 12, 34 }, new[] { 1f, 0, 14, 18, 20, 2, 26, 34, 8 });
        public Vector3 dir, mid; public float h; public bool step; Vector3 from; float u, D, sec, v0; int f; float[] v; readonly bool[] on = new bool[2]; bool hit;
        public override void Begin()
        {
            from = T.position; v0 = Mathf.Max(2.7f, Vector3.Dot(t.vel, dir)); float a = Vector3.Dot(mid - from, dir); D = step ? a - .02f : a + .78f; sec = D / v0 * (step ? .9f : 1.05f); T.rotation = Look(dir); f = Mathf.Repeat(t.phase, 1) < .5f ? 1 : 0;
            for (int i = 0; i < 2; i++) { H(i).Off(); F(i).Off(); } if (step) { var l = F(f); l.foot = Look(dir) * Quaternion.Euler(6, 6 * Sd(f), 0); l.toe = false; l.speed = 14; l.pole = Vector3.zero; l.at = t.b[Jase.Foot + f].t.position; l.w = .2f; l.Go(mid + Up1 * h + Look(dir) * Vector3.right * (Sd(f) * .05f) - dir * .02f, sec * .52f, Up1 * .16f); } Sfx.Play(t.Ear, "hwik", .16f, 1.05f);
        }
        public override void Tick(In i, float dt)
        {
            u += dt / sec; float k = Mathf.Clamp01(u); v = Y.At(k); var p = Vector3.LerpUnclamped(from, from + dir * D, u); p.y = from.y + (step ? h * Ease(k * 1.05f) + .03f * Mathf.Sin(k * Mathf.PI) : v[1]); At(p, Look(dir)); t.vel = dir * v0;
            if (step) { if (!hit && u > .5f) { hit = true; Sfx.Play(t.Ear, "tok", .35f, .9f); } if (u >= 1) { F(f).Off(); t.foot = f; t.Naeri(dir * Mathf.Min(v0 * 1.12f, Dash) + Up1 * 3.35f); t.squash.v += 1.4f; t.japT = .3f; t.phase = f == 0 ? .1f : .6f; } return; }
            for (int s = 0; s < 2; s++) { bool w = u > .13f && u < .44f; var l = H(s); if (w && !on[s]) { l.bar = Vector3.zero; l.flat = (dir - Look(dir) * Vector3.right * (.35f * Sd(s))).normalized; l.palm = Vector3.down; l.rad = .003f; l.hold = .15f; l.lay = 0; l.speed = 13; l.pole = Look(dir) * new Vector3(.8f * Sd(s), .1f, -.5f); l.at = t.b[6 + 3 * s].t.position; l.w = .3f; l.Go(mid + Up1 * h + Look(dir) * Vector3.right * (.12f * Sd(s)), .06f, Vector3.zero); if (s == 0) Sfx.Play(t.Ear, "tong", .34f, .8f); } if (!w && on[s]) l.Off(); on[s] = w; }
            if (u >= 1) { t.Naeri(dir * v0 * .92f - Up1 * 2.4f); t.phase = f == 0 ? .1f : .6f; }
        }
        public override void Pose(Jase p, float dt)
        {
            if (v == null) v = Y.At(0); float k = Mathf.Clamp01(u);
            if (step) { float w = Mathf.Sin(k * Mathf.PI); p.hip = Vector3.up * (-.10f * w); p.q[0] = Q(12 - 6 * k); p.q[1] = Q(14 - 6 * k); p.q[2] = Q(14 - 8 * k); p.q[3] = Q(4); int o = 1 - f; t.Dari(p, f, 60 * w + 10, 60 * w + 14, 4, 6); t.Dari(p, o, Mathf.Lerp(-24, 74, Ease(k * 1.15f - .15f)), Mathf.Lerp(30, 96, Mathf.Sin(k * 2.4f)), 4, 24); t.Arm(p, o, new Vector3(.22f * Sd(o), -.55f + .5f * w, -.6f + .3f * k).normalized, new Vector3(.1f * Sd(o), .1f, .6f - 1.0f * k).normalized, 1, 1); t.Arm(p, f, new Vector3(.25f * Sd(f), -.5f + .7f * k, .5f + .4f * k).normalized, new Vector3(-.1f * Sd(f), .7f, .6f).normalized, 1, 1); return; }
            p.q[0] = Q(v[2]); p.q[1] = Q(v[3]); p.q[2] = Q(v[4]); p.q[3] = Q(v[5]); for (int i = 0; i < 2; i++) { t.Dari(p, i, v[6] + v[2], v[7], v[8], 26); float a = Ease((k - .42f) / .3f), b = Ease(k / .14f); t.Arm(p, i, Vector3.Slerp(Vector3.Slerp(new Vector3(.4f * Sd(i), -.6f, -.7f), new Vector3(.25f * Sd(i), -.75f, .65f), b), new Vector3(.86f * Sd(i), .10f, .1f), a).normalized, Vector3.Slerp(Vector3.Slerp(new Vector3(.3f * Sd(i), -.7f, -.4f), new Vector3(.05f * Sd(i), -.9f, .45f), b), new Vector3(.72f * Sd(i), .45f, .4f), a).normalized, 1, 1); }
        }
    }

    // ── 구르기 ── 높은 데서 뛰면서 떨어지면 앞으로 한 바퀴. 사람이 만든 동작을 빨리 돌림
    public class TamGureugi : Tam
    {
        public Vector3 dir; public float v; float u; static Dongjak roll; const float Sec = .82f; bool q; public override Vector3 Nun => T.position;
        public override void Begin() { if (roll == null) roll = Dongjak.Get("Roll"); T.rotation = Look(dir); for (int i = 0; i < 4; i++) t.limb[i].Off(); Sfx.Play(t.Ear, "tok", .4f, .7f); t.Puff(14); }
        public override void Tick(In i, float dt) { u += dt / Sec; At(T.position + dir * (v * Mathf.Lerp(1, .85f, u)) * dt, Look(dir)); t.vel = dir * v; if (!q && u > .42f) { q = true; t.Puff(10); Sfx.Play(t.Ear, "sabak", .3f, .8f); } if (u >= 1) { t.Naeri(dir * v * .9f, true); } }
        public override void Pose(Jase p, float dt) => roll.At(Mathf.Lerp(3, 41, u), p);
    }

    float chakV;
    // 높은 데서 닿았을 때. 가던 길이면 구르고, 아니면 쪼그려 앉으며 손까지 짚음
    void Nopi(In i, float v) { var h = vel; h.y = 0; if (h.magnitude > 1.5f && i.dir.sqrMagnitude > .1f && Vector3.Dot(h.normalized, i.dir.normalized) > .5f && tam == null && !Physics.CheckCapsule(transform.position + Vector3.up * .4f + h.normalized * .5f, transform.position + Vector3.up * .4f + h.normalized * 1.6f, .2f, ~0, QueryTriggerInteraction.Ignore)) { Ta(new TamGureugi { dir = h.normalized, v = Mathf.Clamp(h.magnitude, 2.2f, 3.4f) }); return; } chak = .60f; chakV = Mathf.Clamp01((v - 5) / 3); landHit = 0; Puff(16); Sfx.Play(ear, "tok", .45f, .75f); squash.v -= 2.5f; }
    void ChakPose()
    {
        if (chak <= 0) return; float k = Ease((.60f - chak) / .07f) * Ease(chak / .36f) * Mathf.Lerp(.7f, 1, chakV); Jjogeu(t0); t0.hip = new Vector3(0, -.62f, -.18f); t0.q[0] = Quaternion.Euler(34, 0, 0); t0.q[1] = Quaternion.Euler(44, 0, 0); t0.q[2] = Quaternion.Euler(52, 0, 0); t0.q[3] = Quaternion.Euler(8, 0, 0); for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1; t0.pole[i] = new Vector3(.55f * sd, .2f, 1).normalized; t0.ankle[i].x = .06f * sd; Arm(t0, i, new Vector3(.30f * sd, -.85f, .42f).normalized, new Vector3(.02f * sd, -.95f, .32f).normalized, 1, 1); } p.To(t0, k);
    }
}
