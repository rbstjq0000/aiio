using UnityEngine;

// 그네. 앞으로 갈 때 W로 젖히고 뒤로 갈 때 S로 접으면 높이 올라감. Shift로 일어서고 앉음, A D를 누르고 있으면 발로 땅을 밀면서 줄을 꼬고 놓으면 풀리면서 돎, Space 뛰어내리기, Ctrl 발 끌어 멈추기
// 앞이나 옆에서 Space면 마주 보고 올라서서 같이 타기(TamDul), 뒤에서 Space면 등 밀어 주기(TamDeung), 달려오면서 Space면 배로 타기(TamEop)
public partial class Ttwigi
{
    public class TamGeune : Tam
    {
        public Gigu.Geune g; public float s = 1, stand; public bool seo; public float th_ => g.th * s; public float om_ => g.om * s; public bool Dol => Mathf.Abs(g.tw) > 1.2f || Mathf.Abs(g.twV) > 1.6f;
        float u, lg, drag, scr, cr, gam, spin, pyeo, fw, bk, turn, duK; Spr lean, calf, bob, mok; bool wasF, runWas, gamOn; Vector3 Fw => Vector3.forward * s;
        Quaternion Rq => g.Rot * Quaternion.Euler(0, g.tw * Mathf.Rad2Deg, 0) * Look(Fw); public override Vector3 Nun => Vector3.Lerp(g.at + Vector3.down * 2.21f, g.Seat + Vector3.down * .30f, .45f);
        public override void Begin()
        {
            if (stand <= 0) s = Vector3.Dot(T.forward, Vector3.forward) >= 0 ? 1 : -1; g.who = t; float v = Vector3.Dot(t.vel, Vector3.forward); g.om = Mathf.Clamp(g.om * (stand > 0 ? 1 : .4f) + v / 1.9f * .55f, -1.4f, 1.4f); t.Ieo(.42f); t.hoe = 0; cr = stand > 0 ? .3f : 0; seo = stand > 0; runWas = true;
            for (int i = 0; i < 2; i++) { var h = H(i); h.rad = .010f; h.lay = 0; h.speed = 7; h.pole = Vector3.zero; h.at = t.b[6 + 3 * i].t.position; h.w = .1f; if (stand <= 0) F(i).Off(); F(i).speed = 7; } Sfx.Play(t.Ear, "creak", .2f, 1.1f);
        }
        public override void Tick(In i, float dt)
        {
            float th = th_, om = om_, f = i.m.y, big = Mathf.Clamp01(Mathf.Abs(g.th) / .8f), amp = g.Amp; bool two = g.duo; if (i.press && age > .3f) { Jump(th, om); return; }
            if (i.run && !runWas && age > .35f && !Dol && drag <= 0) seo = !seo; runWas = i.run; drag = Mathf.MoveTowards(drag, i.down && !gamOn && spin < .2f ? 1 : 0, dt * 5); if (drag > .3f) seo = false; stand = Mathf.MoveTowards(stand, seo ? 1 : 0, dt / .62f);
            // 줄 꼬기. 발로 땅을 밀면서 제자리에서 돎. 세 바퀴 넘게 꼬면 발이 안 닿아서 더 못 꼼
            float tx = Mathf.Abs(i.m.x) > .3f ? Mathf.Sign(i.m.x) : 0; bool was = gamOn; gamOn = tx != 0 && stand <= 0 && !two && amp < .30f && age > .5f && (Mathf.Abs(g.twV) < 3.4f || gamOn); gam = Mathf.MoveTowards(gam, gamOn ? 1 : 0, dt * 5);
            if (gamOn) { bool full = g.tw * tx > 20.5f; g.twV = Mathf.MoveTowards(g.twV, full ? 0 : tx * 3.0f, dt * 16); if (full) g.twV = Mathf.Min(0, g.twV * tx) * tx + 5.4f * dt * tx; g.om *= Mathf.Exp(-3.5f * dt); om = om_; turn += Mathf.Abs(g.twV) * dt; if (turn > 2.6f) { turn = 0; Sfx.Play(t.Ear, "creak", .16f + .006f * Mathf.Abs(g.tw), 1.25f - .018f * Mathf.Abs(g.tw)); } }
            else if (was) { for (int k = 0; k < 2; k++) F(k).Off(); if (Mathf.Abs(g.tw) > 3) Sfx.Play(t.Ear, "hwik", .16f, .8f); }
            float v_ = Mathf.Abs(g.twV); spin = Mathf.Lerp(spin, gamOn ? 0 : Mathf.Clamp01((v_ - 1.2f) / 5), 1 - Mathf.Exp(-6 * dt)); if (!gamOn && v_ > 1.5f) { t.hoe += v_ * dt; t.eojiS = Mathf.Sign(g.twV); turn += v_ * dt; if (turn > 6.28f) { turn -= 6.28f; Sfx.Play(t.Ear, "hwik", Mathf.Clamp01(v_ / 12) * .22f, .75f + v_ * .035f); } } else t.hoe = Mathf.Max(0, t.hoe - dt * 3);
            // 풀릴 때 다리를 뻗고 뒤로 누우면 느려지고, 다시 오므리면 빨라짐
            { float to = spin > .15f && f > .3f ? 1 : 0, m0 = g.moi; pyeo = Mathf.MoveTowards(pyeo, to, dt * 3.2f); g.moi = Mathf.Lerp(1, 2.1f, pyeo); g.twV *= m0 / g.moi; }
            // 구르기. 움직이는 쪽으로 눌러야 힘이 실림
            float with = Mathf.Abs(f) > .3f && !Dol && !gamOn ? (f * om > -.05f ? 1 : -.25f) : 0, A = 0; if (with != 0) A += Mathf.Sign(f) * (with > 0 ? Mathf.Lerp(1.05f, .55f, amp) * (1 + .35f * stand) * Mathf.Clamp01((1.30f - amp) * 3) : -.1f);
            if (i.down && !gamOn && Mathf.Abs(th) < .40f) { A -= Mathf.Sign(om) * Mathf.Min(3.4f, Mathf.Abs(om) * 6); scr -= Mathf.Abs(om) * dt; if (scr <= 0 && Mathf.Abs(om) > .3f) { scr = .34f; Sfx.Play(t.Ear, "sabak", .20f, .8f); t.Puff(3); } }
            g.push += A * s; g.Go(dt, .045f + .10f * spin); th = th_; om = om_;
            float ut = Dol || gamOn ? 0 : Mathf.Abs(f) > .3f ? f : Mathf.Abs(om) > .4f ? .25f * Mathf.Sign(om) * big : 0; if (two) ut *= .45f; u = lean.To(ut, 1.5f, .85f, dt); lg = calf.To(ut, 1.9f, .75f, dt); if (om > 0 != wasF && amp > .12f) { wasF = om > 0; Sfx.Play(t.Ear, "creak", Mathf.Lerp(.05f, .20f, amp), Mathf.Lerp(1.25f, .95f, amp) * Random.Range(.97f, 1.03f)); }
            // 서서 구를 때 무릎. 맨 뒤에서 제일 깊이 앉았다가 맨 밑에서 다 펴고, 뒤로 갈 땐 팔을 펴고 실려 가면서 천천히 다시 접음
            { float a = Mathf.Max(.10f, amp), sn = th / a, cs = om / (a * 2.3f), pump = Mathf.Abs(f) > .3f ? 1 : .35f, c = Gup(sn, cs) * pump * Mathf.Clamp01(amp * 5) + .06f; bk = Mathf.Lerp(bk, Mathf.Clamp01(-cs) * Mathf.Clamp01(amp * 2.4f), 1 - Mathf.Exp(-6 * dt)); cr = Mathf.Lerp(cr, two ? c * .6f : c, 1 - Mathf.Exp(-9 * dt)); fw = Mathf.Lerp(fw, Mathf.Clamp01(.45f * sn + .75f * cs) * Mathf.Clamp01(amp * 2.4f) * pump, 1 - Mathf.Exp(-7 * dt)); }
            if (i.down && !gamOn && Mathf.Abs(om) < .12f && Mathf.Abs(th) < .05f && age > .6f && Mathf.Abs(g.twV) < .6f && Mathf.Abs(g.tw) < .5f) { Off(); return; }
            t.vel = Vector3.zero; if (gamOn) Bal(); Jari(); 
        }
        // 한 번 오가는 동안 무릎. sn은 자리(-1이 맨 뒤), cs는 가는 쪽
        public static float Gup(float sn, float cs) { float a = Mathf.Repeat(Mathf.Atan2(sn, cs) * Mathf.Rad2Deg + 90, 360); return a < 90 ? 1 - Ease(a / 84) : a < 180 ? 0 : Mathf.Pow((a - 180) / 180, 1.4f); }
        // 땅을 밀며 도는 발. 하나씩 옮겨 디딤
        void Bal()
        {
            var q = Quaternion.Euler(0, g.tw * Mathf.Rad2Deg, 0) * Look(Fw); float d = Mathf.Sign(g.twV); var c = new Vector3(g.Seat.x, g.at.y - 2.21f, g.Seat.z); for (int k = 0; k < 2; k++)
            {
                var ft = F(k); Vector3 P(float lead) => c + Quaternion.Euler(0, lead, 0) * q * new Vector3(Sd(k) * .080f, 0, .215f); if (ft.want <= 0) { ft.at = t.b[Jase.Foot + k].t.position; ft.toe = false; ft.pole = Vector3.zero; ft.foot = q; ft.speed = 9; ft.w = Mathf.Max(ft.w, .1f); ft.Go(P(0), .16f, Up1 * .03f); }
                else if (!ft.Busy && !F(1 - k).Busy && (ft.at - P(0)).magnitude > (Mathf.Abs(g.twV) > .4f ? .085f : .05f)) { ft.Go(P(Mathf.Abs(g.twV) > .4f ? d * 26 : 0), .15f, Up1 * .055f); ft.foot = Quaternion.Euler(0, d * 22, 0) * q; if (k == 0) Sfx.Play(t.Ear, "sabak", .10f, Random.Range(.9f, 1.05f)); }
            }
        }
        // 앉거나 선 자리랑 손발. 같이 탄 애랑 어긋나지 않게 그네가 다 움직인 다음(Pose)에 한 번 더 부름
        void Jari()
        {
            var R = Rq; var seat = g.Seat; float S = Ease(stand), c = cr, hop = Mathf.Sin(S * Mathf.PI); bool two = g.duo; var sit = new Vector3(0, .088f, -.03f - .03f * spin * (1 - pyeo) + .03f * pyeo); var up = new Vector3(0, Mathf.Lerp(.553f, .350f, c), Mathf.Lerp(.085f * fw - .075f * bk - (two ? .15f : 0), two ? -.24f : -.165f, c)); Hips(seat + R * (Vector3.Lerp(sit, up, S) + new Vector3(0, .02f, -.07f) * hop), R);
            for (int k = 0; k < 2; k++)
            {
                var h = H(k); h.bar = R * Vector3.up; h.palm = R * new Vector3(-Sd(k), 0, .35f).normalized; h.hold = 1; h.pole = R * new Vector3(Sd(k) * .85f, Mathf.Lerp(-.6f, -.45f, S), Mathf.Lerp(-.35f, -.75f, S)); var at = g.Jul(Sd(k) * s, Mathf.Lerp(.50f, two ? .70f : .80f, S)); h.Set(h.w < .95f ? Vector3.Lerp(h.at, at, .3f) : at); var ft = F(k); if (gamOn) continue;
                if (stand > .12f) { ft.foot = R * Quaternion.Euler(Mathf.Lerp(26, 0, Ease(stand * 1.4f)), 7 * Sd(k), 0); ft.toe = false; ft.pole = R * new Vector3(.32f * Sd(k), 0, 1); if (ft.want <= 0) { ft.at = t.b[Jase.Foot + k].t.position; ft.w = .1f; ft.speed = 9; } float e = Ease((stand - .12f - .12f * k) / .5f); var fp = seat + R * new Vector3(Sd(k) * (two ? .062f : .078f), .014f + .10f * Mathf.Sin(e * Mathf.PI), .012f + .10f * (1 - e)); ft.Set(ft.w < .95f ? Vector3.Lerp(ft.at, fp, .35f) : fp); } else ft.Off();
            }
        }
        void Off() { for (int k = 0; k < 2; k++) { H(k).Off(); F(k).Off(); } var at = g.Seat + Rq * Vector3.forward * .16f; var f = Rq * Vector3.forward; t.Naeri(f * .6f, true); T.SetPositionAndRotation(new Vector3(at.x, g.at.y - 2.21f, at.z), Look(new Vector3(f.x, 0, f.z).normalized)); Eoji(); g.om = 0; Gone(); }
        // 돌다가 내리면 어지러움
        void Eoji() { if (t.hoe < 5) return; t.eoji = Mathf.Max(t.eoji, Mathf.Clamp01((t.hoe - 3) / 18)); t.ejDone = false; t.hoe = 0; }
        void Gone() { if (g.who == t) g.who = null; }
        void Jump(float th, float om)
        {
            for (int k = 0; k < 2; k++) { H(k).Off(); F(k).Off(); } if (Mathf.Abs(g.twV) > 1.6f || Mathf.Abs(g.tw) > 1.2f) { var o = Rq * Vector3.forward; o.y = 0; var side = Vector3.Cross(Up1, o) * Mathf.Sign(g.twV) * Mathf.Min(1.2f, Mathf.Abs(g.twV) * .12f); var p0 = g.Seat; t.Naeri(o * 1.1f + side + Up1 * 1.3f); T.SetPositionAndRotation(new Vector3(p0.x, Mathf.Max(g.at.y - 2.21f, p0.y - .22f), p0.z) + o * .1f, Look(o)); t.ssol = .5f; t.japT = .6f; Eoji(); Gone(); Sfx.Play(t.Ear, "hwik", .18f, .9f); return; }
            var v = Fw * (om * 1.9f * Mathf.Cos(th)) + Up1 * (om * 1.9f * Mathf.Sin(th)); v += Fw * .5f + Up1 * 1.5f; if (Vector3.Dot(v, Fw) < .8f) v = Fw * .8f + Up1 * 1.6f; if (g.duo) v = -Fw * .9f + Up1 * 1.5f; t.Naeri(v); T.rotation = Look(Fw); t.ssol = .85f; t.japT = .6f; g.om -= s * 1.1f; g.twV += .8f; Gone(); Sfx.Play(t.Ear, "hwik", .22f, .95f);
        }
        public override void Pose(Jase p, float dt)
        {
            if (dt > 0) Jari(); float th = g.th * s * Mathf.Rad2Deg, big = Mathf.Clamp01(Mathf.Abs(g.th) / .75f), a = u > 0 ? Mathf.Lerp(13, 30, big) : Mathf.Lerp(20, 7, big), S = Ease(stand), k = drag, w = 5 * Mathf.Sin(t.idleT * 2.4f) * (1 - big) * (1 - Mathf.Abs(u)); duK = Mathf.MoveTowards(duK, g.duo ? 1 : 0, dt * 2); float dk = Ease(duK); a *= 1 - .45f * dk; float b0 = -4 - u * a * .55f - 9 * dk, b1 = 2 - u * a * .85f - 9 * dk, b2 = 6 - u * a - 8 * dk, hd = Mathf.Clamp(th * .42f - u * a * .35f + 4 - 16 * dk, -34, 24);
            // 앉은 자세
            p.q[0] = Q(b0); p.q[1] = Q(b1); p.q[2] = Q(b2); p.q[3] = Q(hd, 0, 0); for (int i = 0; i < 2; i++) { float kn = lg > 0 ? Mathf.Lerp(66, 6, Mathf.Clamp01(lg * 1.05f)) : Mathf.Lerp(66, 122, -lg), fw_ = 84 + 7 * Mathf.Max(0, lg) - 6 * Mathf.Max(0, -lg); kn = Mathf.Lerp(kn + w * Sd(i), 58, k); fw_ = Mathf.Lerp(fw_, 52, k); t.Dari(p, i, fw_ + b0, kn, g.duo ? 2 : 5, Mathf.Lerp(24, 8, k)); }
            // 줄을 꼬는 동안은 발밑을 보고, 풀릴 때는 몸을 오므리거나(빠름) 다리를 뻗고 뒤로 누움(느림). 고개는 도는 것보다 늦게 따라옴
            float d = Mathf.Sign(g.twV), L_ = mok.To(-d * 20 * spin, 1.6f, .5f, dt); if (gam > 0) { float q = Ease(gam); p.q[0] = Quaternion.Slerp(p.q[0], Q(4, 5 * d), q); p.q[1] = Quaternion.Slerp(p.q[1], Q(9, 9 * d), q); p.q[2] = Quaternion.Slerp(p.q[2], Q(12, 14 * d, -4 * d), q); p.q[3] = Quaternion.Slerp(p.q[3], Q(Mathf.Abs(g.tw) > 14 ? -14 : 24, 20 * d), q); for (int i = 0; i < 2; i++) t.Dari(p, i, 66, 62, 6, 4); }
            float sp = Mathf.Max(spin, gamOn ? 0 : Mathf.Clamp01(Mathf.Abs(g.tw) / 3) * .6f); if (sp > .01f && gam < 1)
            {
                float q = Ease(sp) * (1 - gam), o = Ease(pyeo), fly = 14 * spin; p.q[0] = Quaternion.Slerp(p.q[0], Quaternion.Slerp(Q(6, -4 * d * spin), Q(-24), o), q); p.q[1] = Quaternion.Slerp(p.q[1], Quaternion.Slerp(Q(16, -6 * d * spin), Q(-29), o), q); p.q[2] = Quaternion.Slerp(p.q[2], Quaternion.Slerp(Q(22, -6 * d * spin), Q(-34), o), q); p.q[3] = Quaternion.Slerp(p.q[3], Quaternion.Slerp(Q(20, L_, L_ * .4f), Q(-46, L_ * .5f), o), q);
                for (int i = 0; i < 2; i++) { t.t0.Set(p); t.t0.hip = Vector3.zero; t.Dari(t.t0, i, Mathf.Lerp(98, 74, o), Mathf.Lerp(124 - fly, 5, o), Mathf.Lerp(3, 7, o), 26); p.ankle[i] = Vector3.Lerp(p.ankle[i], t.t0.ankle[i], q); p.pole[i] = Vector3.Slerp(p.pole[i], t.t0.pole[i], q); p.q[10 + i] = Quaternion.Slerp(p.q[10 + i], t.t0.q[10 + i], q); }
            }
            // 선 자세. 뒤에서는 엉덩이를 빼고 앉고, 앞으로 나가면서 배를 내밀고 몸을 활처럼 폄
            if (S > 0) { float c = cr, o = fw, y = g.duo ? 5 : 0; p.q[0] = Quaternion.Slerp(p.q[0], Q(Mathf.Lerp(-3 - 13 * o - 4 * bk - y, 24, c)), S); p.q[1] = Quaternion.Slerp(p.q[1], Q(Mathf.Lerp(-2 - 4 * o - 9 * bk - y, 27, c)), S); p.q[2] = Quaternion.Slerp(p.q[2], Q(Mathf.Lerp(3 + 7 * o - 13 * bk - y, 26, c)), S); p.q[3] = Quaternion.Slerp(p.q[3], Q(Mathf.Clamp(th * .55f, -26, 30) + Mathf.Lerp(-8 * o, 4, c)), S); for (int i = 0; i < 2; i++) { t.t0.Set(p); t.t0.hip = Vector3.zero; t.Dari(t.t0, i, 10 + 58 * c, 14 + 84 * c, 5, 4); p.ankle[i] = Vector3.Lerp(p.ankle[i], t.t0.ankle[i], S); p.pole[i] = Vector3.Slerp(p.pole[i], t.t0.pole[i], S); p.q[10 + i] = Quaternion.Slerp(p.q[10 + i], t.t0.q[10 + i], S); } }
            for (int i = 0; i < 2; i++) t.Arm(p, i, new Vector3(.4f * Sd(i), -.5f, .6f).normalized, new Vector3(.1f * Sd(i), .7f, .6f).normalized, 1, 1);
        }
        public override void End() { Gone(); g.moi = 1; }
    }

    // ── 같이 타기 ── 앉은(선) 애랑 마주 보고, 그 애 엉덩이 양옆을 디디고 섬. 둘이 서로 뒤로 누워서 버팀. 앉은 애가 뒤로 갈 때 이쪽이 앞으로 가는 거라 구르는 때가 엇갈림
    public class TamDul : Tam
    {
        public Gigu.Geune g; public float s = 1; public float th_ => g.th * s; public float om_ => g.om * s; float cr, fw, mo; Vector3 p0, h0; Quaternion r0; Vector3[] f0 = new Vector3[2]; Vector3 Fw => Vector3.forward * s; Quaternion Rq => g.Rot * Quaternion.Euler(0, g.tw * Mathf.Rad2Deg, 0) * Look(Fw); public override Vector3 Nun => Vector3.Lerp(g.at + Vector3.down * 2.21f, g.Seat + Vector3.down * .30f, .45f);
        public override void Begin()
        {
            s = g.who && g.who.tam is TamGeune q ? -q.s : 1; g.duo = t; p0 = T.position; r0 = T.rotation; h0 = t.b[0].t.position; for (int i = 0; i < 2; i++) { f0[i] = t.b[Jase.Foot + i].t.position; var h = H(i); h.rad = .010f; h.lay = 0; h.speed = 6; h.pole = Vector3.zero; h.at = t.b[6 + 3 * i].t.position; h.w = .1f; var ft = F(i); ft.Set(f0[i]); ft.w = 1; ft.speed = 9; ft.toe = false; } t.Ieo(.3f); Sfx.Play(t.Ear, "creak", .22f, .95f);
        }
        public override void Tick(In i, float dt)
        {
            if (!g.who) { g.duo = null; t.Ta(new TamGeune { g = g, s = s, stand = 1 }); return; } mo = Mathf.MoveTowards(mo, 1, dt / .78f); float th = g.th * s, om = g.om * s, amp = g.Amp, f = i.m.y; if (i.press && age > .8f) { Jump(); return; }
            if (mo >= 1 && Mathf.Abs(f) > .3f && f * om > -.05f) g.push += Mathf.Sign(f) * s * Mathf.Lerp(1.15f, .60f, amp) * Mathf.Clamp01((1.18f - amp) * 3); float a = Mathf.Max(.10f, amp), sn = th / a, cs = om / (a * 2.3f), pump = Mathf.Abs(f) > .3f ? 1 : .3f; cr = Mathf.Lerp(cr, TamGeune.Gup(sn, cs) * pump * Mathf.Clamp01(amp * 5) * .72f + .05f, 1 - Mathf.Exp(-9 * dt)); fw = Mathf.Lerp(fw, Mathf.Clamp01(.45f * sn + .75f * cs) * Mathf.Clamp01(amp * 2.4f) * pump, 1 - Mathf.Exp(-7 * dt)); if (i.down && mo >= 1) { g.seul = Time.time; g.push -= Mathf.Sign(g.om) * Mathf.Min(1.5f, Mathf.Abs(g.om) * 3); if (amp < .26f) { Jump(); return; } } t.vel = Vector3.zero; Jari();
        }
        // 한 발 올리고, 줄을 당기면서 나머지 발을 올림
        void Jari()
        {
            var R = Rq; var seat = g.Seat; float e = Ease((mo - .22f) / .70f); var to = seat + R * new Vector3(0, Mathf.Lerp(.452f, .335f, cr), Mathf.Lerp(-.285f + .03f * fw, -.335f, cr)); var hp = Vector3.Lerp(h0, to, e) + R * new Vector3(0, .015f, -.05f) * Mathf.Sin(e * Mathf.PI); Hips(hp, Quaternion.Slerp(r0, R, Ease(mo * 1.6f)));
            for (int k = 0; k < 2; k++)
            {
                var h = H(k); h.bar = R * Vector3.up; h.palm = R * new Vector3(-Sd(k), 0, .5f).normalized; h.hold = 1; h.pole = R * new Vector3(Sd(k) * .9f, -.65f, -.1f); var at = g.Jul(Sd(k) * s, .86f); h.Set(h.w < .95f ? Vector3.Lerp(h.at, at, .3f) : at);
                float q = Ease((mo - (k == 0 ? .02f : .48f)) / .42f); var ft = F(k); ft.foot = Quaternion.Slerp(r0, R * Quaternion.Euler(0, 6 * Sd(k), 0), q) * Quaternion.Euler(22 * Mathf.Sin(q * Mathf.PI), 0, 0); ft.pole = R * new Vector3(.75f * Sd(k), 0, 1); var fp = seat + R * new Vector3(Sd(k) * .172f, .044f, -.012f); ft.Set(Vector3.Lerp(f0[k], fp, q) + R * new Vector3(.03f * Sd(k), .17f, -.05f) * Mathf.Sin(q * Mathf.PI));
            }
        }
        void Jump() { for (int k = 0; k < 2; k++) { H(k).Off(); F(k).Off(); } var v = -Fw * (.95f + Mathf.Max(0, -g.om * s) * 1.2f) + Up1 * 1.5f; var at = g.Seat - Fw * .22f; t.Naeri(v); T.SetPositionAndRotation(new Vector3(at.x, Mathf.Max(g.at.y - 2.21f, g.Seat.y - .05f), at.z), Look(Fw)); t.ssol = .35f; t.japT = .7f; Sfx.Play(t.Ear, "hwik", .16f, 1); }
        public override void Pose(Jase p, float dt)
        {
            if (dt > 0) Jari(); float th = g.th * s * Mathf.Rad2Deg, c = cr, o = fw, e = Ease(mo), b = 14 * Mathf.Sin(e * Mathf.PI); p.q[0] = Q(Mathf.Lerp(-7 - 6 * o, 10, c) + b); p.q[1] = Q(Mathf.Lerp(-6 - 3 * o, 13, c) + b); p.q[2] = Q(Mathf.Lerp(-3 + 3 * o, 14, c) + b); p.q[3] = Q(Mathf.Clamp(th * .35f, -18, 20) + 16 - 6 * o, 6 * Mathf.Sin(t.idleT * .9f)); for (int i = 0; i < 2; i++) { t.Dari(p, i, 14 + 50 * c, 16 + 70 * c, 14, 4); t.Arm(p, i, new Vector3(.4f * Sd(i), -.1f, .9f).normalized, new Vector3(.25f * Sd(i), .15f, .95f).normalized, 1, 1); }
        }
        public override void End() { if (g.duo == t) g.duo = null; }
    }
}
