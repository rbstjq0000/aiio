using UnityEngine;

// 세로 봉. 타고 오르내리기(TamBong), 뛰다가 한 손으로 잡고 휙 돌기(TamDol)
public partial class Ttwigi
{
    static float Win_(float u, float a, float b) => Ease((u - a) / (b - a)); static float Arc_(float u, float a, float b) => Mathf.Sin(Mathf.Clamp01((u - a) / (b - a)) * Mathf.PI);

    // ── 봉 타기 ── 무릎을 끌어올려 발로 봉을 물고, 다리를 펴며 몸을 밀어 올리고, 손을 하나씩 위로. 봉은 뺨 옆에 둠(머리가 커서)
    // W 오르기, S 내려오기, A D 봉 둘레로 돌기, Ctrl 미끄러져 내려오기, Space 뛰어내리기(꼭대기에서 위로 누르면 가로대를 침)
    public class TamBong : Tam
    {
        public Gigu.Bong b; public float y = .22f; float u, yaw, v, tch = -1, seuk, dn; bool sl; Spr rol, lk; const float St = .20f, Hi = .36f, Px = .06f, Pz = .165f; float Max => b.top - 1.16f;
        Quaternion Yq => Quaternion.Euler(0, yaw, 0); Vector3 Fw => Yq * Vector3.forward; Vector3 Rt => Yq * Vector3.right; float HipH => y + Hi + St * Win_(u, .34f, .72f); public override Vector3 Nun => b.at - Fw * .2f + Up1 * Mathf.Max(0, HipH - .47f);
        public override void Begin()
        {
            var d = b.at - T.position; d.y = 0; yaw = d.sqrMagnitude > .001f ? Flat(d) : T.eulerAngles.y; if (T.position.y - b.at.y > .25f) y = Mathf.Clamp(T.position.y - b.at.y, .22f, Max);
            for (int i = 0; i < 2; i++) { var h = H(i); h.rad = b.r; h.bar = Up1; h.lay = 0; h.speed = 10; h.pole = Vector3.zero; if (h.w < .3f) { h.at = t.b[6 + 3 * i].t.position; h.w = .2f; } var f = F(i); f.speed = 8; f.toe = false; if (f.w < .3f) f.at = t.b[Jase.Foot + i].t.position; } Tong(-4, .30f); Limbs();
        }
        void Limbs()
        {
            for (int i = 0; i < 2; i++)
            {
                float a = i == 0 ? .68f : .84f, e = a + .16f, o = sl ? 0 : Arc_(u, a, e), sd = Sd(i), hy = y + Hi + (i == 0 ? .62f : .50f) + St * (sl ? 0 : Win_(u, a, e)); var at = b.at + Up1 * hy + (Rt * (sd * .8f) - Fw * .4f) * (.08f * o); var h = H(i); h.palm = -Rt * sd; h.hold = sl ? .7f : 1; h.pole = Rt * (sd * .85f) - Up1 * (.55f - .3f * o) - Fw * .15f;
                if (i == 0 && tch >= 0 && b.bar != null) { float k = Arc_(tch, 0, 1); at = Vector3.Lerp(at, b.at + Up1 * (b.top - .02f) + b.bar.D * .09f, k); o = Mathf.Max(o, k); } Go(h, at, o > .15f);
                float fa = i == 0 ? 0 : .05f, fo = sl ? 0 : Arc_(u, fa, fa + .30f); at = b.at + Up1 * (y + (i == 0 ? .03f : 0) + St * (sl ? 0 : Win_(u, fa, fa + .30f))) + Rt * (sd * (b.r + .004f + .06f * fo)) - Fw * (.05f * fo); var f = F(i); f.foot = Yq * Quaternion.Euler(24 + 16 * fo, -8 * sd, -62 * sd); f.pole = Rt * (sd * .95f) + Fw * .45f + Up1 * .25f; Go(f, at, false);
            }
        }
        void Go(Limb l, Vector3 at, bool move) => l.Set(age < .22f ? Vector3.Lerp(l.at, at, .28f) : at, move);
        public override void Tick(In i, float dt)
        {
            float up = i.m.y, sd = i.m.x; if (Mathf.Abs(up) < Mathf.Abs(sd)) up = 0; else sd = 0;
            if (i.press) { if (up > .3f && y > Max - .1f && tch < 0) tch = 0; else { var o = i.dir.sqrMagnitude > .1f && Vector3.Dot(i.dir, Fw) < .5f ? i.dir.normalized : -Fw; t.Naeri(o * 2.3f + Up1 * 1.9f); t.japT = .45f; T.rotation = Look(o); return; } }
            bool want = i.down && age > .2f; if (want && !sl) { y += St * Win_(u, .34f, .72f); u = 0; t.Ieo(.18f); v = .3f; } if (!want && sl && v < .15f) sl = false; if (want) sl = true;
            if (sl)
            {
                // 다리를 풀면 주르륵. 땅 앞에서 다시 죔
                float top = Mathf.Min(want ? 2.2f : .1f, .55f + Mathf.Sqrt(Mathf.Max(0, 7 * (y - .05f)))); v = Mathf.MoveTowards(v, top, dt * (v < top ? 4.2f : 9)); y -= v * dt; seuk -= dt * v; if (seuk <= 0) { seuk = .30f; t.Ear.pitch = .8f + v * .25f; t.Ear.PlayOneShot(Gigu.Seuk, .10f + .12f * v); } dn = Mathf.MoveTowards(dn, 1, dt * 5);
                if (y <= .03f) { t.Naeri(-Fw * .25f - Up1 * v * .8f); T.rotation = Yq; t.bibi = 1.5f; t.japT = .4f; return; }
            }
            else
            {
                dn = Mathf.MoveTowards(dn, up < -.3f ? 1 : 0, dt * 4); float D = i.run ? .50f : .74f;
                if (up > .3f && tch < 0) { if (y >= Max - .01f && u <= 0) { if (age > .3f) tch = 0; } else { if (u <= 0) { t.Ear.pitch = 1.1f; t.Ear.PlayOneShot(Gigu.Seuk, .10f); } float w = u; u += dt / D; if (w < .84f && u >= .84f || w < 1 && u >= 1) Tong(-3 + (int)(y * 5), .13f); if (u >= 1) { u -= 1; y += St; } } }
                else if (up < -.3f) { if (u <= 0) { if (y <= .23f) { t.Naeri(-Fw * .5f, true); T.position = new Vector3(T.position.x, b.at.y, T.position.z); T.rotation = Yq; return; } y -= St; u = .999f; } u -= dt / (D * .85f); if (u < 0) u = 0; }
                else if (u > 0) { u = u > .4f ? u + dt / D : u - dt / D; if (u >= 1) { u = 0; y += St; } if (u < 0) u = 0; }
                if (Mathf.Abs(sd) > .3f) yaw -= sd * dt * 150;
            }
            if (tch >= 0) { float w = tch; tch += dt / .55f; if (w < .5f && tch >= .5f) Tong(-9, .5f); if (tch >= 1) tch = -1; }
            Limbs(); float fo = sl ? .1f : Win_(u, 0, .30f) * (1 - Win_(u, .36f, .72f)); Hips(b.at - Rt * Px - Fw * (Pz + .05f * fo) + Up1 * (sl ? y + Hi : HipH), Yq); t.vel = Vector3.zero;
        }
        public override void Pose(Jase p, float dt)
        {
            float f = sl ? .1f : Win_(u, 0, .30f) * (1 - Win_(u, .36f, .72f)), h = sl ? 0 : Arc_(u, .66f, .84f) - Arc_(u, .84f, 1.02f), r = rol.To(h * 8, 2.4f, .6f, dt), up = tch >= 0 ? Arc_(tch, 0, 1) : 0, k = lk.To(Mathf.Lerp(-17 - 12 * up, 16, dn), 1.8f, .8f, dt);
            p.q[0] = Q(-8 - 9 * f - (sl ? 4 : 0), 0, r * .6f); p.q[1] = Q(-4 + 9 * f, -3, r * .4f); p.q[2] = Q(-6 + 8 * f, -5 + 7 * h, -r * .2f); p.q[3] = Q(k, -24, 9); for (int i = 0; i < 2; i++) { t.Dari(p, i, 40 + 60 * f, 60 + 60 * f, 24, 20); t.Arm(p, i, new Vector3(.4f * Sd(i), .4f, .8f).normalized, new Vector3(-.1f * Sd(i), .8f, .5f).normalized, 1, 1); }
        }
    }

    // ── 봉 잡고 휙 ── 뛰던 빠르기 그대로 봉을 축으로 돎. 몸은 바깥으로 눕고 팔은 쭉 펴짐. 누른 쪽을 보게 되거나 Space를 떼면 놓고 튀어 나감
    public class TamDol : Tam
    {
        public Gigu.Bong b; float a, R, v, s, gone; int h; public TamDol() { over = true; }
        public override void Begin()
        {
            var d = T.position - b.at; d.y = 0; a = Flat(d); R = Mathf.Clamp(d.magnitude, .30f, .62f); var tan = Vector3.Cross(Up1, d.normalized); s = Vector3.Dot(t.vel, tan) >= 0 ? 1 : -1; v = Mathf.Max(t.vel.magnitude, 2.7f); h = s > 0 ? 0 : 1; var q = H(h); q.rad = b.r; q.bar = Up1; q.lay = 0; q.speed = 12; q.pole = Vector3.zero; q.at = t.b[6 + 3 * h].t.position; q.w = .2f; H(1 - h).Off(); Tong(-4, .4f); t.Ear.PlayOneShot(Gigu.Seuk, .2f);
        }
        public override void Tick(In i, float dt)
        {
            R = Mathf.Lerp(R, .42f, 1 - Mathf.Exp(-10 * dt)); float q = v / R * Mathf.Rad2Deg * dt * .82f; a += s * q; gone += q; var d = Quaternion.Euler(0, a, 0) * Vector3.forward; var tan = Vector3.Cross(Up1, d) * s; At(new Vector3(b.at.x, T.position.y, b.at.z) + d * R, Quaternion.RotateTowards(T.rotation, Look(tan), dt * 1400)); t.vel = tan * v; bank = s * Mathf.Min(26, gone * .5f);
            var l = H(h); l.palm = Vector3.Cross(Up1, -d) * s; l.Set(age < .12f ? Vector3.Lerp(l.at, b.at + Up1 * 1.0f, .4f) : b.at + Up1 * 1.0f); bool aim = i.dir.sqrMagnitude > .1f && Vector3.Dot(i.dir.normalized, tan) > .93f && gone > 70; if (!i.held && (aim || gone > 160 || i.dir.sqrMagnitude < .1f && gone > 70) || gone > 560) { l.Off(); t.Naeri(tan * Mathf.Min(v * 1.08f, Dash), true); t.japT = .3f; }
        }
        public override void Pose(Jase p, float dt) { p.hip.x += s * -.10f; p.hip.y -= .05f; p.q[2] = Q(0, s * 14, 0) * p.q[2]; p.q[3] = Q(0, s * 26, 0) * p.q[3]; int o = 1 - h; t.Arm(p, o, new Vector3(.88f * Sd(o), .05f, -.1f).normalized, new Vector3(.80f * Sd(o), .35f, .2f).normalized, .8f, .8f); }
    }
}
