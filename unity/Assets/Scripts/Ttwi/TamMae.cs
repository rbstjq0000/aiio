using UnityEngine;

// 매달리기. 구름사다리 건너기, 철봉이나 난간에 매달려 흔들기
// 박자는 어른 아홉을 잰 값(손 하나 .60초, 붙어 있는 시간 71%, 두 손이 다 떨어지는 때 없음)을 팔 길이만큼 줄인 것. 매달린 손을 축으로 몸통이 좌우로 비틀려야 진짜 같음
public partial class Ttwigi
{
    public class TamGureum : Tam
    {
        // 만지면서 맞출 숫자. 몸 길이(봉에서 배꼽까지), 당기는 힘, 뒷손을 떼는 때, 손 옮기는 초, 두 손 겹치는 초, 비트는 각도
        const float Ell = .64f, W2 = 15.8f, Trig = .10f, MoveT = .29f, Both = .08f, Turn = 36, Lean = 10, X_ = .13f;
        public Gigu.Sal s; public int dn; public readonly int[] k = { -1, -1 }; public bool fromSadari; public float X, V, tuck, him = 14; float both, yaw, fly = -1, flyV, slip, still; int goal; Vector3 root; readonly float[] sup = { 1, 1 }; Spr twist, kick, bob, rol; bool first;
        float Yaw => Mathf.Atan2(s.f.x * dn, s.f.z * dn) * Mathf.Rad2Deg; float Z(int i) => Vector3.Dot(H(i).at - s.o, s.f); Vector3 Grip(int i) => s.At(k[i], Sd(i) * X_ * dn);
        public override Vector3 Nun => s.o + s.f * X + Vector3.down * 1.22f + Vector3.up * bob.x * .5f;

        public override void Begin()
        {
            var me = T.position; if (dn == 0) { float v = Vector3.Dot(t.vel, s.f), f = Vector3.Dot(T.forward, s.f); dn = (Mathf.Abs(v) > .4f ? v : f) >= 0 ? 1 : -1; }
            if (fromSadari) { int c = dn > 0 ? 1 : s.n - 2; k[0] = k[1] = c; X = (c - dn * .75f) * s.gap; V = dn * 1.1f; } if (k[0] < 0) { X = Vector3.Dot(me - s.o, s.f); V = Mathf.Clamp(Vector3.Dot(t.vel, s.f), -2.4f, 2.4f); int c = Mathf.Clamp(Mathf.RoundToInt((X + V * .07f) / s.gap), 1, s.n - 2); k[0] = k[1] = c; bob.v = Mathf.Clamp(t.vy * .5f, -2.2f, 1); }
            yaw = T.eulerAngles.y; first = true; for (int i = 0; i < 2; i++) { var h = H(i); h.at = t.b[6 + 3 * i].t.position; h.rad = s.r; h.bar = s.R; h.palm = s.f * dn; h.lay = 0; h.pole = Vector3.zero; h.Go(Grip(i), .09f + .05f * i, Vector3.zero); h.w = .3f; F(i).Off(); sup[i] = 1; } both = 0; Tong(3); t.ground = true;
        }

        void Reach(int i, int to, float sec) { var h = H(i); k[i] = to; h.palm = s.f * dn; h.Go(Grip(i), sec, Vector3.down * .13f + s.R * (Sd(i) * dn * .05f)); both = 0; kick.v += 95; snd = i; }
        int snd = -1;

        public override void Tick(In i, float dt)
        {
            float want = Vector3.Dot(i.dir, s.f); bool go = Mathf.Abs(want) > .35f; him -= dt; if (fly >= 0) { Fly(dt); return; }
            if (i.down && age > .15f) { t.Naeri(s.f * V * .8f); t.japT = .4f; return; }
            if (go && Mathf.Sign(want) != dn) { dn = -dn; both = 9; }
            int fr = (k[0] - k[1]) * dn > 0 ? 0 : (k[1] - k[0]) * dn > 0 ? 1 : first ? 1 : 0, bk = 1 - fr; bool busy = H(0).Busy || H(1).Busy; float fast = i.run ? 1 : 0;
            if (snd >= 0 && !H(snd).Busy) { Tong(2 + k[snd] % 5, .20f); bob.v -= .22f; snd = -1; }
            if (!busy)
            {
                both += dt; float ahead = (X - k[fr] * s.gap) * dn; int next = k[fr] + dn; bool room = next >= 0 && next < s.n;
                if (i.press && !go && age > .2f) { Out(); return; } if (i.press) { if (go && next + dn >= 1 && next + dn < s.n - 1) { Jump_(k[fr] + 2 * dn); return; } if (go) { t.Naeri(s.f * dn * Mathf.Max(1.6f, V * dn + .6f) + Vector3.up * 1.2f); t.japT = .35f; return; } }
                if (go && both > Mathf.Lerp(Both, .05f, fast) && ahead > -Mathf.Lerp(Trig, .13f, fast)) { if (room) { Reach(bk, next, Mathf.Lerp(MoveT, .23f, fast)); first = false; } }
                // 끝. 다리부터 빼고 뛰어나감
                if (go && !room && k[bk] != k[fr] && both > .04f) { k[bk] = k[fr]; Reach(bk, k[fr], .22f); }
            }
            bool last = go && (k[fr] == 0 || k[fr] == s.n - 1) && (dn > 0) == (k[fr] > 0); tuck = Mathf.MoveTowards(tuck, last || (k[fr] + dn == 0 || k[fr] + dn == s.n - 1) && go ? 1 : 0, dt * (last ? 6 : 4)); if (last && !busy && (X - k[fr] * s.gap) * dn > .10f) { t.Naeri(s.f * dn * Mathf.Max(1.9f, V * dn) + Vector3.up * .5f); t.japT = .5f; return; }

            // 몸은 잡은 손 밑에서 흔들리는 추. 앞손보다 뒤에 있을 때 팔로 더 당김
            for (int n = 0; n < 2; n++) sup[n] = Mathf.MoveTowards(sup[n], H(n).Busy && H(n).u < .92f ? 0 : 1, dt / (H(n).Busy ? .07f : .09f)); float w = Mathf.Max(.001f, sup[0] + sup[1]), S = (sup[0] * k[0] + sup[1] * k[1]) * s.gap / w; if (sup[0] + sup[1] < .01f) S = X;
            float vm = Mathf.Lerp(.95f, 1.30f, fast) * (last ? 1.7f : 1), A = -W2 * (X - S) - (go ? .7f : 1.1f) * V; if (go) A += (dn * vm - V) * ((X - S) * dn < .04f ? 4.6f : 1.4f); V += A * dt; X += V * dt; still = go ? 0 : still + dt; Root(S, dt);
        }

        // 옆대로 옮겨 잡고 몸을 밖으로 빼서 위로 올라탐
        void Out()
        {
            var side = Vector3.Cross(Vector3.up, s.f * dn); Gigu.Bar bar = null; float best = 9; foreach (var b in Gigu.bars) { if (b.wi == null || Mathf.Abs(Vector3.Dot(b.D, s.f)) < .9f) continue; float q = Vector3.Dot(b.a - s.o, side); if (Mathf.Abs(Mathf.Abs(q) - s.half) < .03f && -q < best) { best = -q; bar = b; } } if (bar == null) return;
            float z = Mathf.Clamp((Mathf.Floor(X / s.gap) + .5f) * s.gap, .5f * s.gap, s.Len - .5f * s.gap); var g = s.o + s.f * z; g += side * Vector3.Dot(bar.a - g, side); g.y = bar.a.y; t.Ta(new TamBakk { g = g, n = -side, bar = bar, w = bar.wi });
        }

        void Root(float S, float dt)
        {
            yaw = Mathf.MoveTowardsAngle(yaw, Yaw, dt * 430); float ps = Tw(), tw = twist.To(ps * .62f, 2.6f, .62f, dt), ro = rol.To((sup[0] - sup[1]) * 6.5f, 2.2f, .5f, dt); bob.To(0, 2.9f, .42f, dt); float th = Mathf.Asin(Mathf.Clamp((X - S) / Ell, -.85f, .85f)) * Mathf.Rad2Deg * dn; float w = Mathf.Max(.001f, sup[0] + sup[1]);
            Vector3 G = Vector3.zero, Hl = Vector3.zero; for (int n = 0; n < 2; n++) { float one = 1 - sup[1 - n]; G += sup[n] * Grip(n); Hl += sup[n] * new Vector3(Sd(n) * Mathf.Lerp(X_, .095f, one), Mathf.Lerp(1.243f, 1.283f, one), .112f); } G /= w; Hl /= w;
            var q = Quaternion.Euler(0, yaw + tw, 0) * Quaternion.Euler(-Lean - th * 1.15f, 0, 0) * Quaternion.Euler(0, 0, ro); root = G - q * Hl + Vector3.up * bob.x; kick.To(-th * .55f, 1.35f, .26f, dt); At(root, q); t.vel = s.f * V;
        }
        float Tw() => -Turn * Mathf.Clamp((Z(0) - Z(1)) * dn / s.gap, -1.25f, 1.25f);

        // 두 칸 건너뛰기. 두 손을 다 놓고 날아가서 한 봉을 같이 잡음
        void Jump_(int to) { goal = to; fly = 0; V = dn * Mathf.Max(2.15f, V * dn); flyV = .75f; for (int n = 0; n < 2; n++) { k[n] = to; var h = H(n); h.palm = s.f * dn; h.Go(Grip(n), .27f, Vector3.down * .10f); sup[n] = 0; } kick.v += 260; Sfx.Play(t.Ear, "hwik", .3f, 1.2f); }
        void Fly(float dt)
        {
            fly += dt; flyV -= 9.8f * dt; X += V * dt; root += s.f * V * dt + Vector3.up * flyV * dt; yaw = Mathf.MoveTowardsAngle(yaw, Yaw, dt * 430); twist.To(0, 2.6f, .6f, dt); kick.To(16, 1.6f, .3f, dt); At(root, Quaternion.Euler(0, yaw + twist.x, 0) * Quaternion.Euler(-Lean - 8, 0, 0));
            if (fly > .27f) { fly = -1; sup[0] = sup[1] = 1; both = 0; var was = root; bob.x = bob.v = 0; Root(k[0] * s.gap, 0); bob.x = Mathf.Clamp(was.y - root.y, -.06f, .06f); bob.v = -1.15f; Root(k[0] * s.gap, 0); Tong(1, .34f); first = true; }
        }

        public override void Pose(Jase p, float dt)
        {
            float ps = Tw(), rest = ps - twist.x, ro = rol.x, al = Mathf.Clamp((Z(0) - Z(1)) * dn / s.gap, -1.2f, 1.2f), idle = Mathf.Clamp01(still - .6f); for (int i = 0; i < 2; i++) t.Arm(p, i, new Vector3(.30f * Sd(i), .92f, .26f).normalized, new Vector3(.08f * Sd(i), .95f, .22f).normalized, 1, 1);
            p.q[0] = Q(2 - tuck * 14, 0, 0); p.q[1] = Q(-3 + tuck * 6, rest * .45f, -ro * .3f); p.q[2] = Q(-6 + tuck * 4, rest * .95f, -ro * .55f); p.q[3] = Q(-13 - 4 * (1 - tuck), -ps * .34f, -ro * .5f);
            for (int i = 0; i < 2; i++) { float a = -Sd(i) * al * 13 + idle * 9 * Mathf.Sin(t.idleT * 3.1f + i * Mathf.PI), kk = Mathf.Clamp(kick.x, -38, 46); t.Dari(p, i, Mathf.Lerp(13 + kk + a, 104, tuck), Mathf.Lerp(36 + Mathf.Abs(kk) * .35f + (i == 0 ? al : -al) * 10, 112, tuck), 5, 30); }
        }
    }

    // 구름사다리 살에서 옆대로. 손을 하나씩 옮기는 동안 몸이 밑으로 돌아 밖으로 나옴. 다 나오면 올라타기로 이어짐
    public class TamBakk : Tam
    {
        public Vector3 g, n; public Gigu.Bar bar; public Gigu.Wi w; float u; Vector3 h0, d; float y0; const float Sec = .46f; bool a, b;
        public override void Begin() { h0 = t.b[0].t.position; y0 = T.eulerAngles.y; d = Vector3.Cross(Vector3.up, n); }
        public override void Tick(In i, float dt)
        {
            u += dt / Sec * (i.run ? 1.3f : 1); if (!a) { a = true; Set(0, .20f); } if (!b && u > .42f) { b = true; Set(1, .22f); } var to = g - n * .10f + Vector3.up * -.72f; float k = Ease(u); var p = Vector3.Lerp(h0, to, k) + Vector3.down * .05f * Mathf.Sin(u * Mathf.PI); Hips(p, Quaternion.Euler(-8, Mathf.LerpAngle(y0, Flat(n), k), 0)); t.vel = Vector3.zero; if (u >= 1) t.Ta(new TamOlla { g = g, n = n, w = w, rad = bar.r });
        }
        void Set(int i, float sec) { var h = H(i); h.rad = bar.r; h.bar = d; h.palm = n; h.Go(g + d * (Sd(i) * .145f), sec, Vector3.down * .10f - n * .06f); Tong(1, .16f); }
        public override void Pose(Jase p, float dt) { float s = Mathf.Sin(Mathf.Clamp01(u) * Mathf.PI); for (int i = 0; i < 2; i++) t.Arm(p, i, new Vector3(.30f * Sd(i), .92f, .26f).normalized, new Vector3(.08f * Sd(i), .95f, .22f).normalized, 1, 1); p.q[0] = Q(2); p.q[1] = Q(-3); p.q[2] = Q(-6); p.q[3] = Q(-13); t.Dari(p, 0, 14 + 40 * s, 32 + 40 * s, 5, 30); t.Dari(p, 1, 14 + 18 * s, 32 + 30 * s, 5, 30); }
    }
}
