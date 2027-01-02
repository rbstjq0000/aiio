using UnityEngine;

// 뺑뺑이. 밖에서 손잡이를 한 손으로 잡고 뛰면서 돌리기(TamMilgi), 뛰다가 올라타기(TamTagi). 내리면 돌던 쪽으로 튕겨 나와 휘청거림(어지러움)
public partial class Ttwigi
{
    static Vector3 Hat(float a) { a *= Mathf.Deg2Rad; return new Vector3(Mathf.Sin(a), 0, Mathf.Cos(a)); }

    // ── 돌리기 ── 안쪽 손으로 손잡이를 밀면서 둘레를 뜀. 발은 판이 도는 빠르기 그대로. 빨라질수록 안쪽으로 눕고, 더 빨라지면 못 따라가고 놓침
    public class TamMilgi : Tam
    {
        public Gigu.Baeng b; public float s = 1; float a, R, push, drag, v; int hand, k; bool on; Spr tw; public TamMilgi() { over = true; } public override Vector3 Nun => Vector3.Lerp(T.position, b.at, .12f);
        Vector3 Grip => b.at + Hat(b.Son(k)) * b.grip + Up1 * .80f;
        public override void Begin()
        {
            var d = T.position - b.at; d.y = 0; a = Flat(d); R = d.magnitude; var tan = Vector3.Cross(Up1, d.normalized); float q = Vector3.Dot(t.vel, tan), f = Vector3.Dot(T.forward, tan); s = Mathf.Abs(b.w) > .35f ? Mathf.Sign(b.w) : Mathf.Abs(q) > .4f ? Mathf.Sign(q) : f >= 0 ? 1 : -1; b.by = t; b.w = Mathf.MoveTowards(b.w, q / 1.4f, .8f); Take();
        }
        void Take() { hand = s > 0 ? 0 : 1; k = b.Near(a + s * 6); var h = H(hand); h.rad = .0185f; h.bar = Up1; h.lay = 0; h.speed = 9; h.pole = Vector3.zero; if (h.w < .3f) { h.at = t.b[6 + 3 * hand].t.position; h.w = .15f; } on = false; age = 0; H(1 - hand).Off(); Tong(3, .22f); }
        public override void Tick(In i, float dt)
        {
            var d = Hat(a); var tan = Vector3.Cross(Up1, d); float f = t.cam && Mathf.Abs(i.m.y) > .3f ? Mathf.Sign(i.m.y) : Vector3.Dot(i.dir, tan) * s, o = t.cam ? 0 : Vector3.Dot(i.dir, d); v = b.w * s * R; float top = i.run ? 4.8f : 3.4f;
            if (i.press) { t.Ta(new TamTagi { b = b, s = s }); return; }
            if (i.downP || o > .80f && age > .35f || Mathf.Abs(v) > 4.3f) { bool lost = v > 4.3f;      /* 저항까지 치면 혼자 밀어서 나는 끝이 4.46. 4초쯤 내달리면 못 따라감 */
                H(hand).Off(); t.Naeri(tan * s * v + d * .4f, true); if (lost) t.ssol = .6f; t.japT = .3f; return; }
            push = Mathf.MoveTowards(push, f > .2f ? 1 : 0, dt * 5); drag = Mathf.MoveTowards(drag, f < -.3f ? 1 : 0, dt * 6);
            if (f > .2f) b.w += s * 2.5f * Mathf.Clamp01(1.08f - v / top) * Mathf.Clamp01(age * 4) * dt; else if (f < -.3f) { b.w -= s * 3.4f * dt; if (b.w * s < .04f) { b.w = 0; s = -s; t.Ieo(.3f); Take(); return; } }
            // 손잡이가 늘 조금 앞. 처음엔 따라잡으며 붙음
            float want = b.Son(k) - s * 5, e = Mathf.DeltaAngle(a, want); a += e * (1 - Mathf.Exp(-(on ? 26 : 9) * dt)); if (Mathf.Abs(e) < 2.5f) on = true; R = Mathf.Lerp(R, 1.375f, 1 - Mathf.Exp(-7 * dt)); d = Hat(a); tan = Vector3.Cross(Up1, d) * s; At(new Vector3(b.at.x, 0, b.at.z) + d * R + Up1 * T.position.y, Quaternion.RotateTowards(T.rotation, Look(tan - d * .16f), dt * 560)); t.vel = tan * Mathf.Abs(v);
            bank = -s * (3 + Mathf.Min(21, 3.6f * b.w * b.w)); var h = H(hand); h.palm = tan; h.hold = 1; h.Set(age < .16f ? Vector3.Lerp(h.at, Grip, .35f) : Grip);
        }
        public override void Pose(Jase p, float dt)
        {
            float slow = 1 - Mathf.Clamp01(v / 3), le = push * (6 + 16 * slow) - drag * 16, y = tw.To(s * (10 + 8 * push), 2, .7f, dt); if (drag > 0) p.To(hand == 0 ? t.brake : t.brakeF, drag * .7f * Mathf.Clamp01(v / 1.2f)); p.hip.z -= .05f * push * slow; p.hip.y -= .04f * push; for (int i = 0; i < 3; i++) p.q[i] = Q(le * (i == 0 ? .5f : i == 1 ? .8f : 1), y * (i == 2 ? .9f : .3f), 0) * p.q[i]; p.q[3] = Q(0, y * .4f, 0) * p.q[3];
            // 바깥팔은 크게 저음
            int o = 1 - hand; float w = Mathf.Sin(t.phase * 6.2832f + (o == 0 ? 0 : Mathf.PI)); t.Arm(p, o, new Vector3(.55f * Sd(o), -.55f, .55f * w).normalized, new Vector3(.25f * Sd(o), .25f + .3f * w, .8f).normalized, .5f * Mathf.Clamp01(v / 2), .4f * Mathf.Clamp01(v / 2));
        }
        public override void End() { if (b.by == t) b.by = null; }
    }

    // ── 타기 ── 살대 둘을 양손에 잡고 가운데를 보고 섬. 빨라지면 엉덩이가 밖으로 빠지고 고개가 젖혀짐. W 가운데로(빨라짐), S 가장자리로, A D 옆 칸, Space 뛰어내리기, Ctrl 앉기
    public class TamTagi : Tam
    {
        public Gigu.Baeng b; public float s = 1; float rel, relTo, rho, y, hop, le, side, wait, sit; bool down; Vector3 g0, g1; float r0, rel0, yaw0; Spr hd, sway; public override Vector3 Nun => Vector3.Lerp(b.at + Up1 * b.floor * .8f, T.position, .30f);
        const float Out = .62f;
        public override void Begin()
        {
            var d = T.position - b.at; d.y = 0; rel0 = rel = Mathf.DeltaAngle(b.Yaw, Flat(d)); r0 = rho = d.magnitude; relTo = Mathf.Round(rel / 60) * 60; yaw0 = Mathf.DeltaAngle(b.Yaw, T.eulerAngles.y); b.on.Add(t); hop = 0; for (int i = 0; i < 2; i++) { F(i).speed = 9; F(i).toe = false; F(i).pole = Vector3.zero; } Sfx.Play(t.Ear, "hwik", .14f, 1);
        }
        public override void Tick(In i, float dt)
        {
            float was = rho; hop = Mathf.MoveTowards(hop, 1, dt / .42f); bool up = hop >= 1; if (Mathf.Abs(b.w) > .3f) s = Mathf.Sign(b.w); t.hoe += Mathf.Abs(b.w) * dt; t.eojiS = s;
            if (up)
            {
                if (i.press) { Off(i); return; } if (i.downP) down = !down; if (i.m.sqrMagnitude > .3f && down) { down = false; }
                float to = i.m.y > .3f ? .30f : i.m.y < -.3f ? .74f : Mathf.Abs(rho - .30f) < .1f ? rho : Out; rho = Mathf.MoveTowards(rho, down ? .56f : to, dt * .9f); wait -= dt; if (Mathf.Abs(i.m.x) > .5f && wait <= 0) { relTo -= Mathf.Sign(i.m.x) * 60; wait = .55f; } rel = Mathf.MoveTowardsAngle(rel, relTo, dt * 135);
                // 가운데로 모이면 빨라짐
                b.w *= (1.5f + was * was) / (1.5f + rho * rho);
            }
            else { float k = Ease(hop); rel = Mathf.LerpAngle(rel0, relTo, k); rho = Mathf.Lerp(r0, Out, k); }
            sit = Mathf.MoveTowards(sit, down ? 1 : 0, dt / .45f); y = Mathf.Lerp(0, b.floor, Ease(hop * 1.25f)) + .10f * Mathf.Sin(hop * Mathf.PI); float w2 = b.w * b.w; le = Mathf.Lerp(le, Mathf.Min(16, w2 * rho * 2.6f) * (1 - sit), 1 - Mathf.Exp(-4 * dt)); var pos = b.P(rel, rho, y); float face = b.Yaw + rel + 180; At(pos, Quaternion.Euler(0, Mathf.LerpAngle(b.Yaw + yaw0, face, Ease(hop * 1.1f)), 0)); t.vel = Vector3.zero;
            // 발. 안쪽 발이 먼저 올라감
            int in_ = s > 0 ? 0 : 1; for (int j = 0; j < 2; j++)
            {
                float u = Mathf.Clamp01((hop - (j == in_ ? 0 : .38f)) / .60f), k = Ease(u); var f = F(j); float dg = rho > .2f ? Sd(j) * -.10f / rho * Mathf.Rad2Deg : 0; var to = b.P(rel + dg, rho + .03f * Sd(j), b.floor); var from = b.P(rel0 + s * (j == in_ ? 6 : -4), r0 - (j == in_ ? .12f : -.02f), 0); if (up) to += Vector3.zero; f.foot = Quaternion.Euler(18 * Mathf.Sin(u * Mathf.PI), T.eulerAngles.y + 14 * Sd(j), 0); f.Set(Vector3.Lerp(from, to, k) + Up1 * .16f * Mathf.Sin(u * Mathf.PI)); f.want = sit > .5f ? 0 : 1;
            }
            // 손. 양옆 살대. 뒤로 누울수록 가운데 쪽을 잡음
            for (int j = 0; j < 2; j++)
            {
                var h = H(j); float at = relTo - 30 * Sd(j); at = rel + Mathf.DeltaAngle(rel, Mathf.Round((rel - 30 * Sd(j) - 30) / 60) * 60 + 30); float r = Mathf.Lerp(.60f, .50f, le / 16) + (rho - Out) * .7f, hy = 1.05f + (.87f - r) * .044f; if (r < .22f) r = .22f; var g = b.P(at, r, hy); h.rad = .0185f; h.bar = (b.P(at, 1, 0) - b.P(at, 0, 0)).normalized; h.palm = Vector3.down; h.flat = Vector3.zero; h.lay = 0; h.hold = 1; h.speed = 7; h.pole = T.rotation * new Vector3(.8f * Sd(j), -.55f, -.2f); bool go = hop > (j == in_ ? .1f : .45f); if (go) { if (h.want <= 0) { h.at = t.b[6 + 3 * j].t.position; h.w = Mathf.Max(h.w, .1f); } h.Set(h.w < .9f ? Vector3.Lerp(h.at, g, .35f) : g); if (sit > .2f) h.Off(); }
            }
            side = b.w;
        }
        void Off(In i)
        {
            var d = Hat(b.Yaw + rel); var tan = Vector3.Cross(Up1, d); float v = b.w * rho; t.eoji = Mathf.Clamp01((t.hoe - 2) / 8); t.eojiS = s; t.hoe = 0; t.ejDone = false; var go = tan * v + d * 1.7f; t.Naeri(go + Up1 * 1.9f); T.rotation = Look(go.normalized); T.position = b.P(rel, Mathf.Max(rho, .95f), b.floor); t.ssol = .45f + Mathf.Min(.7f, Mathf.Abs(v) * .25f); t.japT = .5f;
        }
        public override void Pose(Jase p, float dt)
        {
            float a = le * Mathf.Deg2Rad, k = 1 - Ease(hop * 1.3f), z = sway.To(Mathf.Clamp(-s * Mathf.Abs(b.w) * 1.6f, -8, 8), 1.4f, .5f, dt), n = hd.To(-le * .9f - (Mathf.Abs(b.w) > 2.4f ? 10 : 0), 1.2f, .6f, dt); float S = Ease(sit), nod = 3 * Mathf.Sin(t.idleT * 2.2f);
            p.hip = new Vector3(0, -.05f - .35f * k * Mathf.Sin(hop * Mathf.PI) + .47f * (Mathf.Cos(a) - 1) / t.L, -.44f * Mathf.Sin(a) / t.L); p.q[0] = Q(-le * .6f + 16 * k, 0, z * .5f); p.q[1] = Q(-le * .8f + 14 * k, 0, z * .8f); p.q[2] = Q(-le + 14 * k + 2, 0, z); p.q[3] = Q(4 + n * .6f + nod, 14 * Mathf.Sin(t.idleT * .8f) * (1 - le / 16), z * .6f);
            if (S > 0) { p.hip = Vector3.Lerp(p.hip, new Vector3(0, (.09f - t.hipRest.y) / t.L, 0), S); p.q[0] = Quaternion.Slerp(p.q[0], Q(-6), S); p.q[1] = Quaternion.Slerp(p.q[1], Q(6, 0, z * .5f), S); p.q[2] = Quaternion.Slerp(p.q[2], Q(12, 0, z), S); for (int i = 0; i < 2; i++) { t.t0.Set(p); t.t0.hip = p.hip; t.Dari(t.t0, i, 62, 104, 22, 10); p.ankle[i] = Vector3.Lerp(p.ankle[i], t.t0.ankle[i], S); p.pole[i] = Vector3.Slerp(p.pole[i], t.t0.pole[i], S); p.q[10 + i] = Quaternion.Slerp(p.q[10 + i], t.t0.q[10 + i], S); t.Arm(p, i, new Vector3(.38f * Sd(i), -.62f, .60f).normalized, new Vector3(-.35f * Sd(i), -.15f, .8f).normalized, S, S); } }
        }
        public override void End() { b.on.Remove(t); }
    }

    // ── 어지러움 ── eoji가 세기(0~1), eojiS가 돌던 쪽(+면 제 오른쪽). 갈지자가 아니라 돌던 쪽으로 휘면서 걷고, 몸이 먼저 쏠리고 고개가 늦게 따라감. 심하면 엉덩방아
    public float eoji, eojiS = 1, hoe, ssol, bibi, chak; const float Eop = 1.45f; float ejT, ejWait, ejSit; bool ejDone; Spr ejX, ejZ, ejHx, ejHz; public bool Hwicheong => eoji > .15f; public bool Kkungdeong => ejSit > 0;      // hoe는 여태 돈 양, ssol은 튕겨 나와 못 서는 동안, bibi는 손바닥 비비기
    void Eojil(float dt, ref Vector3 want, ref bool go, ref Vector3 dir)
    {
        ssol -= dt; bibi -= dt; if (chak > 0) { chak = Mathf.Max(0, chak - dt); if (chak > .26f) want *= .1f; } if (eoji <= 0) return; eoji = Mathf.MoveTowards(eoji, 0, dt / 8.5f); if (ssol > 0 || !ground) return; ejT += dt;
        float e = Ease(Mathf.Min(1, eoji * 1.3f)), slow = 1 - .5f * Mathf.Clamp01(vel.magnitude / Run), n = Mathf.PerlinNoise(ejT * 1.15f, 4.1f) * 2 - 1;
        if (ejSit > 0) { ejSit -= dt; if (go && ejSit < .7f) ejSit = 0; want = Vector3.zero; go = false; if (ejSit <= 0) down = false; return; }
        if (go) { float la = Mathf.Sin(ejT * 6.2832f / Eop); var q = Quaternion.Euler(0, e * (eojiS * 24 + la * 42 + n * 12), 0); want = q * Vector3.ClampMagnitude(want, Mathf.Lerp(3.6f, 1.75f + .5f * n, e)); dir = q * dir; ejWait = 0; }
        else { want = transform.right * (eojiS * e * .75f * Mathf.Max(0, Mathf.Sin(ejT * 4.1f + n)) * Mathf.Clamp01(eoji * 2)); if (!ejDone && eoji > .62f && vel.magnitude < .9f) { ejWait += dt; if (ejWait > .75f) { ejDone = true; ejSit = 1.6f; down = true; Sfx.Play(ear, "tok", .4f, .7f); Puff(10); } } }
    }
    void EojiPose(float dt)
    {
        ChakPose(); if (bibi > 0 && speed < .8f && ground) { float k = Ease(bibi * 4) * Ease((1.5f - bibi) * 6), w = Mathf.Sin(Time.time * 21) * .10f; p.q[3] = Quaternion.Slerp(p.q[3], Quaternion.Euler(20, 0, 0), k); for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1; Arm(p, i, new Vector3(.34f * sd, -.80f, .42f + w * sd * .5f).normalized, new Vector3(-.52f * sd, .22f + w * sd, .82f).normalized, k, k); } }
        float e = ejSit > 0 || ssol > 0 && ground == false ? .3f * eoji : Ease(Mathf.Min(1, eoji * 1.3f)); if (eoji <= 0 && Mathf.Abs(ejX.x) + Mathf.Abs(ejZ.x) < .2f) { ejX = ejZ = ejHx = ejHz = default; return; }
        float a = ejT * 6.2832f / Eop + .75f, sl = Mathf.Sin(a), tx = (Mathf.Sin(a * 1.31f) * .6f + Mathf.Sin(a * 2.1f + 1) * .4f) * 12 * e + 6 * e, tz = -(eojiS * 6 + sl * 19 + Mathf.Sin(a * 1.9f + 2) * 5) * e; ejX.To(tx, 1.5f, .45f, dt); ejZ.To(tz, 1.5f, .45f, dt); ejHx.To(ejX.x * 1.4f, 1.0f, .30f, dt); ejHz.To(ejZ.x * 1.8f, 1.0f, .30f, dt);
        for (int i = 0; i < 3; i++) { float k = i == 0 ? .55f : i == 1 ? .9f : 1.15f; p.q[i] = Quaternion.Euler(ejX.x * k, 0, ejZ.x * k) * p.q[i]; } p.q[3] = Quaternion.Euler(ejHx.x + 6 * e, Mathf.Sin(a * .5f) * 12 * e, ejHz.x) * p.q[3]; p.hip.y -= .12f * e; p.hip.x += -ejZ.x * .008f; for (int i = 0; i < 2; i++) { float sd = i == 0 ? 1 : -1, w = Mathf.Sin(a * 1.3f + i * 2.1f); p.ankle[i].x += .075f * e * sd; Arm(p, i, new Vector3(.82f * sd, -.42f + .22f * w, .16f).normalized, new Vector3(.74f * sd, -.02f + .30f * w, .42f).normalized, .85f * e, .85f * e); }
    }
}
