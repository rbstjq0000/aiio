using UnityEngine;

// 그네 둘째 벌. 배로 타기랑 뒤에서 등 밀어 주기
public partial class Ttwigi
{
    // ── 배로 타기 ── 달려와서 배를 걸치고 팔다리를 벌림. 밑을 지날 때 발끝으로 땅을 차서 더 감. 높이는 못 올라감
    public class TamEop : Tam
    {
        public Gigu.Geune g; public float s = 1; public float th_ => g.th * s; public float om_ => g.om * s; float fly, run, ph, scr, off; bool out_, wasF; Spr bend, leg, neck; Vector3 Fw => Vector3.forward * s; Quaternion Rq => g.Rot * Look(Fw); public override Vector3 Nun => Vector3.Lerp(g.at + Vector3.down * 2.21f, g.Seat + Vector3.down * .30f, .5f);
        public override void Begin() { s = Vector3.Dot(T.forward, Vector3.forward) >= 0 ? 1 : -1; g.who = t; g.tw = g.twV = 0; g.om = Mathf.Clamp(Vector3.Dot(t.vel, Vector3.forward) / 1.9f * .92f, -2.4f, 2.4f); t.Ieo(.26f); for (int i = 0; i < 2; i++) { H(i).Off(); F(i).Off(); } Sfx.Play(t.Ear, "creak", .26f, .9f); Sfx.Play(t.Ear, "pusi", .12f, 1.1f); }
        public override void Tick(In i, float dt)
        {
            float th = th_, om = om_, f = i.m.y, amp = g.Amp; bool low = Mathf.Abs(th) < .36f; out_ |= (i.press || i.down) && age > .4f; float A = 0;
            if (!out_ && Mathf.Abs(f) > .3f && low && f * om > -.12f) A = Mathf.Sign(f) * 2.9f * Mathf.Clamp01((.86f - amp) * 4) * Mathf.Clamp01(age * 3); if (out_ && low) A = -Mathf.Sign(om) * Mathf.Min(4.5f, Mathf.Abs(om) * 7); g.push += A * s; g.Go(dt, .09f); th = th_; om = om_;
            run = Mathf.MoveTowards(run, low && (A != 0 || amp < .12f) ? 1 : 0, dt * 7); fly = Mathf.MoveTowards(fly, !low || amp > .42f && A == 0 ? 1 : 0, dt * 4.2f); ph += (Mathf.Abs(om) * 1.9f / .52f + (A != 0 ? .6f : 0)) * dt * (om >= 0 ? 1 : -1); if (run > .5f && amp > .15f) { scr -= Mathf.Abs(om) * 1.9f * dt; if (scr <= 0) { scr = .30f; Sfx.Play(t.Ear, "sabak", .18f, Random.Range(.85f, 1f)); t.Puff(2); } }
            if (om > 0 != wasF && amp > .12f) { wasF = om > 0; Sfx.Play(t.Ear, "creak", Mathf.Lerp(.06f, .20f, amp), Mathf.Lerp(1.2f, .92f, amp)); } t.vel = Vector3.zero;
            if (out_ && Mathf.Abs(om) < .5f && Mathf.Abs(th) < .22f) { off += dt; if (off > .12f) { var at = g.Seat - Fw * .30f; t.Naeri(Vector3.zero, true); T.SetPositionAndRotation(new Vector3(at.x, g.at.y - 2.21f, at.z), Look(Fw)); if (g.who == t) g.who = null; return; } } Jari();
        }
        void Jari() { var R = Rq; Hips(g.Seat + R * new Vector3(0, .112f, -.115f), R); }
        public override void Pose(Jase p, float dt)
        {
            if (dt > 0) Jari(); float th = th_ * Mathf.Rad2Deg, om = om_, F_ = Ease(fly), r = Ease(run), b = bend.To(om * 6 * F_, 1.6f, .5f, dt), l = leg.To(-om * 13 + 6 * F_, 1.3f, .4f, dt), hd = neck.To(Mathf.Clamp(th * .35f, -10, 22), 1.6f, .55f, dt); p.q[0] = Q(88 + b * .4f); p.q[1] = Q(82 - b * .4f - 3 * F_); p.q[2] = Q(74 - b - 8 * F_, 0, 4 * Mathf.Sin(t.idleT * 1.7f)); p.q[3] = Q(30 + hd - 6 * F_, 9 * Mathf.Sin(t.idleT * .8f));
            // 땅을 찰 땐 두 발로 번갈아 뛰고, 뜨면 다리가 뒤로 늘어짐
            for (int i = 0; i < 2; i++) { float a = ph * 6.2832f + i * Mathf.PI, sn = Mathf.Sin(a), cs = Mathf.Cos(a), fl = 5 * Mathf.Sin(t.idleT * 7 + i * 2.4f) * F_, still = Mathf.Clamp01(g.Amp * 6); t.Dari(p, i, Mathf.Lerp(14 - l + fl, 76 + 27 * sn * still, r) + 88, Mathf.Lerp(26 + 10 * Sd(i) * F_ + fl, 46 + 24 * cs * still, r), Mathf.Lerp(11, 5, r), Mathf.Lerp(48, 30, r)); }
            // 팔. 뜨면 비행기처럼 벌리고, 밑에서는 늘어뜨림
            for (int i = 0; i < 2; i++) { float w = Mathf.Sin(t.idleT * 5.2f + i * 1.3f) * .07f; var up = Vector3.Slerp(new Vector3(.42f * Sd(i), -.80f, .42f), new Vector3(.92f * Sd(i), .06f + w, .22f), F_).normalized; var fo = Vector3.Slerp(new Vector3(.10f * Sd(i), -.66f, .75f), new Vector3(.95f * Sd(i), .16f + w * 1.6f, .30f), F_).normalized; t.Arm(p, i, up, fo, 1, 1); }
        }
        public override void End() { if (g.who == t) g.who = null; }
    }

    // ── 등 밀어 주기 ── 뒤에 한 발을 빼고 서서, 돌아오는 등을 두 손으로 받아 팔을 접었다가 몸무게를 실어 밀어 냄. 그네가 커지면 한 발씩 물러섬. W를 누르면 세게, Ctrl이면 그만
    public class TamDeung : Tam
    {
        public Gigu.Geune g; public float s = 1; float B, lean_, pow, hand, touch, wait, quit, amp; bool on, hit; Spr le, sq; readonly float[] pin = new float[2]; Vector3 Fw => Vector3.forward * s; public override Vector3 Nun => Vector3.Lerp(T.position, new Vector3(g.at.x, T.position.y, g.at.z), .35f);
        Vector3 Ground(float z, float x = 0) => new Vector3(g.at.x, g.at.y - 2.21f, g.at.z) + Fw * z + Vector3.Cross(Up1, Fw) * x;
        // 탄 애 등. 높이 올라가면 허리나 엉덩이 쪽을 밂
        Vector3 Deung(float x) { var R = g.Rot * Look(Fw); var p = g.Seat; float want = g.at.y - 2.21f + .90f, h = Mathf.Clamp((want - p.y) / Mathf.Max(.4f, (R * Vector3.up).y), .06f, .40f); return p + R * new Vector3(x, h + .02f, -.165f - .03f * h); }
        public override void Begin()
        {
            s = g.nam >= 0 ? g.namS : g.who && g.who.tam is TamGeune q ? q.s : 1; g.mil = t; var d = T.position - Ground(0); B = Mathf.Min(-.50f, Vector3.Dot(d, Fw)); t.Ieo(.3f); for (int i = 0; i < 2; i++) { var h = H(i); h.Off(); h.speed = 8; h.pole = Vector3.zero; h.bar = Vector3.zero; var f = F(i); f.toe = false; f.pole = Vector3.zero; f.speed = 9; f.foot = Look(Fw); f.at = t.b[Jase.Foot + i].t.position; f.at.y = T.position.y; f.w = .4f; pin[i] = B + (i == 0 ? -.13f : .11f); f.Go(Ground(pin[i], Sd(i) * .085f), .22f, Up1 * .05f); }
        }
        public override void Tick(In i, float dt)
        {
            if (g.nam >= 0 ? g.namMot : !g.who || g.duo || g.who.tam is TamGeune { Dol: true } || g.who.tam is TamEop) quit = 1; if (i.downP || i.press && age > .6f) quit = 1; if (quit > 0) { for (int k = 0; k < 2; k++) { H(k).Off(); F(k).Off(); } t.Naeri(Vector3.zero, true); t.japT = .5f; return; }
            float th = g.th * s, om = g.om * s; amp = Mathf.Lerp(amp, g.Amp, 1 - Mathf.Exp(-2.5f * dt)); float back = -1.905f * Mathf.Sin(Mathf.Min(1.1f, amp)), to = back - .40f; if (amp < .10f) to = -.44f; bool hard = i.m.y > .3f; B = Mathf.MoveTowards(B, to, dt * .55f); var chest = Ground(B) + Up1 * .86f; var pt = Deung(0); float gap = Vector3.Dot(pt - chest, Fw);
            // 손이 닿았다가, 앞으로 가기 시작하면 밂
            if (!on && gap < .40f && (om <= .05f || amp < .12f)) { on = true; hit = false; touch = 0; if (om < -.5f) Sfx.Play(t.Ear, "tok", .16f, .8f); } if (on) { touch += dt; if (om > -.15f) { float v = (hard ? 4.4f : 2.5f) * Mathf.Clamp01((1.02f - amp) * 3) * Mathf.Clamp01(touch * 5); if (g.nam >= 0) g.namMil += v * s * dt; else g.push += v * s; if (!hit && om > .1f) { hit = true; Sfx.Play(t.Ear, "hwik", hard ? .16f : .08f, .9f); } } if (gap > .47f || touch > 1.6f && amp > .15f) { on = false; wait = .36f; } } wait -= dt;
            lean_ = le.To(on ? om < -.15f ? -5 : hard ? 16 : 11 : wait > 0 ? 9 : 1, 2.0f, .6f, dt); hand = Mathf.MoveTowards(hand, on ? 1 : wait > 0 ? .55f : gap < .95f && om < .2f ? .8f : .22f, dt * 5); pow = sq.To(on ? om < -.15f ? .8f : -.1f : .15f, 1.9f, .6f, dt);
            for (int k = 0; k < 2; k++) { var h = H(k); if (on || wait > .24f) { h.palm = Fw; h.flat = Up1; h.hold = .1f; h.rad = .006f; h.Set(Vector3.Lerp(h.w < .5f ? t.b[6 + 3 * k].t.position : h.at, Deung(Sd(k) * .078f), h.w < .5f ? .55f : 1)); } else h.Off(); }
            // 발. 한 발씩 물러나거나 다가섬. 밀 때는 뒤꿈치가 들림
            for (int k = 0; k < 2; k++) { var f = F(k); float w = B + (k == 0 ? -.13f : .11f); if (!f.Busy && !F(1 - k).Busy && Mathf.Abs(w - pin[k]) > .10f) { pin[k] = w + Mathf.Clamp(to - B, -.10f, .10f); f.Go(Ground(pin[k], Sd(k) * .085f), .20f, Up1 * .05f); Sfx.Play(t.Ear, "sabak", .07f, 1); } f.toe = k == 0 && lean_ > 5; f.foot = Look(Fw) * Quaternion.Euler(f.toe ? Mathf.Min(30, (lean_ - 5) * 3) : 0, 7 * Sd(k), 0); }
            t.vel = Vector3.zero; At(Ground(B), Look(Fw));
        }
        public override void Pose(Jase p, float dt)
        {
            float a = lean_; p.hip = new Vector3(0, -.075f - .10f * Mathf.Max(0, pow), .011f * a - .04f * pow); p.q[0] = Q(a * .55f); p.q[1] = Q(a * .85f); p.q[2] = Q(a * 1.05f + 2); p.q[3] = Q(a * .25f - Mathf.Clamp((g.Seat.y - .35f) * 26, 0, 26)); float h = Ease(hand); for (int i = 0; i < 2; i++) t.Arm(p, i, Vector3.Slerp(new Vector3(.30f * Sd(i), -.92f, .10f), new Vector3(.42f * Sd(i), -.52f, .62f), h).normalized, Vector3.Slerp(new Vector3(.08f * Sd(i), -.80f, .55f), new Vector3(-.10f * Sd(i), .55f, .80f), h).normalized, 1, 1);
        }
        public override void End() { if (g.mil == t) g.mil = null; }
    }
}
