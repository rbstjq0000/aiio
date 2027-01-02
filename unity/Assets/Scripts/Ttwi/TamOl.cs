using UnityEngine;

// 기어오르기. 위로 올라타기(TamOlla), 위에서 걷고 앉기(TamWi), 사다리랑 정글짐 옆면(TamByeok)
public partial class Ttwigi
{
    // 초마다 적어 둔 값 여러 개를 부드럽게 이음. 줄마다 [초, 값, 값, …]
    public class Yeol
    {
        readonly float[][] r; readonly float[] o; public float End => r[r.Length - 1][0]; public Yeol(params float[][] rows) { r = rows; o = new float[rows[0].Length]; }
        float Slope(int i, int c) { if (i == 0 || i == r.Length - 1) return 0; float a = r[i][c] - r[i - 1][c], b = r[i + 1][c] - r[i][c]; return a * b <= 0 ? 0 : (a + b) / (r[i + 1][0] - r[i - 1][0]); }
        public float[] At(float t)
        {
            int n = r.Length; if (t <= r[0][0]) return r[0]; if (t >= End) return r[n - 1]; int i = 0; while (r[i + 1][0] < t) i++; float h = r[i + 1][0] - r[i][0], u = (t - r[i][0]) / h, u2 = u * u, u3 = u2 * u; for (int c = 0; c < o.Length; c++) o[c] = (2 * u3 - 3 * u2 + 1) * r[i][c] + (u3 - 2 * u2 + u) * h * Slope(i, c) + (3 * u2 - 2 * u3) * r[i + 1][c] + (u3 - u2) * h * Slope(i + 1, c); return o;
        }
        // c번째 값이 v가 되는 초
        public float When(int c, float v) { for (float t = r[0][0]; t < End; t += .02f) if (At(t)[c] >= v) return t; return End; }
    }

    // ── 위로 올라타기 ── 매달린 데서 다리를 뒤로 뺐다 차면서 당기고, 배를 걸치고, 무릎, 반대 발, 웅크렸다 섬. back이면 거꾸로 내려옴
    public class TamOlla : Tam
    {
        public static readonly Yeol Y = new Yeol(      // 초, 안쪽, 위, 허리, 등, 가슴, 고개, 오른다리 앞, 무릎, 왼다리 앞, 무릎, 옆 기울기
            new[] { 0, -.10f, -.72f, -8, -6, -8, -16, 12, 30, 12, 30, 0 }, new[] { .20f, -.17f, -.75f, 4, 6, 4, -14, -16, 62, -8, 70, 0 }, new[] { .46f, -.20f, -.36f, 18, 20, 18, -8, 62, 88, 14, 40, 5 },
            new[] { .70f, -.13f, .03f, 44, 52, 54, 12, -22, 22, -30, 34, 0 }, new[] { .92f, -.05f, .20f, 50, 58, 60, 14, 70, 110, -26, 40, -8 }, new[] { 1.14f, .06f, .24f, 46, 54, 56, 12, 96, 130, 60, 100, 4 }, new[] { 1.40f, .14f, .36f, 22, 26, 28, 8, 60, 100, 60, 100, 0 });
        public static float When(float v) => Y.When(2, v);
        public Vector3 g, n; public float rad = .02f, from; public Gigu.Wi w; public bool back; public Gigu.Byeok by; public Gigu.Bar bar; float u, yaw, kkaji = -1, apt, ppa; float[] v; readonly bool[] put = new bool[2], hop = new bool[2]; Vector3 d; bool shoved;

        public override void Begin()
        {
            d = Vector3.Cross(Up1, n); u = back ? Y.End : from; yaw = T.eulerAngles.y; for (int i = 0; i < 2; i++) { var h = H(i); h.rad = rad; h.pole = Vector3.zero; h.speed = 9; F(i).speed = 8; if (!back) { h.bar = d; if (h.w < .5f || (h.at - Hold(i)).magnitude > .12f) h.Go(Hold(i), .16f, Vector3.zero); put[i] = false; } else put[i] = true; } if (!back && from < .2f) Sfx.Play(t.Ear, "hwik", .12f, .9f);
        }
        // 손 한 번에 반씩. 무릎 하나 걸친 데서 한 번 쉼. 미끄러지면 그 앞으로
        bool Jip(In i, float dt)
        {
            if (kkaji < 0) { kkaji = apt = u; ppa = 0; } if (t.sonMi > 0) { t.sonQ = 0; u = Mathf.MoveTowards(u, kkaji = apt, dt * 2.4f); } else if (u >= kkaji - .002f) { u = kkaji; if (kkaji >= Y.End) return true; if (t.sonQ > 0) { t.sonQ--; apt = kkaji; kkaji = kkaji < 1 ? 1.04f : Y.End; ppa = (kkaji - apt) / t.sonD; } else if (i.press || i.down) { t.Naeri(-n * .9f + Up1 * .8f); t.japT = .4f; return false; } } u = Mathf.MoveTowards(u, kkaji, dt * ppa); return true;
        }
        public string Mal => $"u {u:0.000} 까지 {kkaji:0.00} 앞 {apt:0.00} 빠 {ppa:0.0} 뒤 {back}";
        Vector3 Hold(int i) => g + d * (Sd(i) * .145f); Vector3 Foot(int i) => w.Snap(g + n * .17f + d * (Sd(i) * .15f), out _);

        public override void Tick(In i, float dt)
        {
            if (t.son && !back) { if (!Jip(i, dt)) return; } else u += dt * (i.run ? 1.55f : 1.18f) * (back ? -1 : 1); v = Y.At(u); yaw = Mathf.MoveTowardsAngle(yaw, Flat(n), dt * 520); Hips(g + n * v[1] + Up1 * v[2], Quaternion.Euler(0, yaw, 0)); t.vel = Vector3.zero;
            if (!shoved && !back && u > .30f) { shoved = true; Tong(4, .16f); }
            for (int k = 0; k < 2; k++)
            {
                var h = H(k); float off = k == 0 ? 0 : .08f; bool fore = u > .88f + off; Press(k, d, n, Ease((u - .54f) / .16f)); if (fore != hop[k]) { hop[k] = fore; if (fore) { var at = w.Snap(g + n * .40f + d * (Sd(k) * .17f), out var ln); h.Go(at, .18f, Up1 * .08f); } else h.Go(Hold(k), .18f, Up1 * .06f); } if (fore) { w.Snap(g + n * .40f + d * (Sd(k) * .17f), out var ln); Press(k, ln, n, 1); }
                if (!back) h.want = u > 1.27f + off ? 0 : 1; else h.want = u > 1.30f ? 0 : 1; if (back && h.want > 0 && h.w < .05f) h.Put(fore ? w.Snap(g + n * .40f + d * (Sd(k) * .17f), out _) : Hold(k));
                var f = F(k); bool on = u > (k == 0 ? .80f : 1.02f); f.foot = Quaternion.Euler(0, yaw + 12 * Sd(k), 0); f.toe = false; f.pole = T.rotation * new Vector3(.45f * Sd(k), .35f, 1); if (on != put[k]) { put[k] = on; if (on) { f.Go(Foot(k), .19f, Up1 * .13f - n * .10f); Tong(3 + k * 2, .12f); } else f.Off(); } else if (on && f.want <= 0) { f.Put(Foot(k)); }
            }
            if (!back && u >= Y.End) t.Ta(Wiro(w)); else if (back && u <= from) { if (by != null) t.Ta(new TamByeok { y = by, k = 99 }); else if (bar != null) t.Ta(new TamBar { b = bar, n = n }); else t.Naeri(-n * .4f); }
        }
        public override void Pose(Jase p, float dt)
        {
            if (v == null) v = Y.At(u); p.q[0] = Q(v[3], 0, v[11]); p.q[1] = Q(v[4], 0, v[11] * .5f); p.q[2] = Q(v[5], 0, -v[11] * .4f); p.q[3] = Q(v[6]); t.Dari(p, 0, v[7] + v[3], v[8], 6, 30); t.Dari(p, 1, v[9] + v[3], v[10], 6, 30); float k = Ease((u - 1.15f) / .2f);
            for (int i = 0; i < 2; i++) t.Arm(p, i, Vector3.Slerp(new Vector3(.30f * Sd(i), .92f, .26f), new Vector3(.86f * Sd(i), -.28f, .20f), k).normalized, Vector3.Slerp(new Vector3(.08f * Sd(i), .95f, .22f), new Vector3(.80f * Sd(i), .10f, .42f), k).normalized, 1, 1);
        }
    }

    // ── 위에서 ── 줄 위만 디디며 살금살금 걷고, 가장자리에서 휘청하고, Ctrl로 앉거나 매달려 내려감
    public class TamWi : Tam
    {
        public Gigu.Wi w; Vector3 pos, v; float yaw, low, lowV, edge, sit, sitT, tick, hipY; Spr rol, pit, up; int foot; bool sitting; public bool Sitting => sitting; Vector3 seat, sf; float push;
        public override Vector3 Nun => pos + Up1 * (sitting ? -.25f * Ease(sit) : 0);
        public override void Begin()
        {
            hipY = t.b[0].t.position.y; pos = t.b[0].t.position; pos.y = w.o.y; Keep(); yaw = T.eulerAngles.y; low = Mathf.Clamp(w.o.y + HipY - hipY, 0, .30f); for (int i = 0; i < 2; i++) { H(i).Off(); H(i).speed = 6; var f = F(i); f.speed = 9; f.toe = false; f.pole = Vector3.zero; if (f.want < .5f) f.Go(Want(i, 0), .16f, Up1 * .05f); }
        }
        // 안쪽에 더 높은 단이 있으면 그 자리엔 못 섬
        void Keep() { var q = w.In(pos); q.x = Mathf.Clamp(q.x, -w.hx + .02f, w.hx - .02f); q.y = Mathf.Clamp(q.y, -w.hz + .02f, w.hz - .02f); if (w.hole > 0) { float h = w.hole + .15f; if (Mathf.Abs(q.x) < h && Mathf.Abs(q.y) < h) { if (Mathf.Abs(q.x) > Mathf.Abs(q.y)) q.x = h * Mathf.Sign(q.x); else q.y = h * Mathf.Sign(q.y); } } float y = pos.y; pos = w.Out(q); pos.y = y; }
        Vector3 Want(int i, float ahead) { var f = Quaternion.Euler(0, yaw, 0); return w.Snap(pos + f * new Vector3(.085f * Sd(i), 0, 0) + v * ahead, out _); }

        public override void Tick(In i, float dt)
        {
            if (sitting) { Sit(i, dt); return; } bool go = i.dir.sqrMagnitude > .1f; float sp = (i.run ? 2.0f : 1.15f) * t.wiV; v = Vector3.MoveTowards(v, go ? i.dir.normalized * sp : Vector3.zero, dt * 6.5f); if (t.push.sqrMagnitude > .1f) { v = t.push; yaw = Mathf.MoveTowardsAngle(yaw, Flat(t.push), dt * 900); go = false; } else if (milchi != null) v = milchi(t, pos, v); if (t.japS >= 0) { var j = t.japAt - pos; j.y = 0; yaw = Mathf.MoveTowardsAngle(yaw, Flat(j), dt * 560); var q = t.japAt - j.normalized * .22f; q.y = pos.y; v = Vector3.ClampMagnitude((q - pos) * 7, 1.3f); } if (go) yaw = Mathf.MoveTowardsAngle(yaw, Flat(i.dir), dt * 330);
            var was = pos; pos += v * dt; var free = pos; Keep(); float over = (new Vector3(free.x - pos.x, 0, free.z - pos.z)).magnitude; push = over > .0005f && go ? push + dt : 0; edge = Mathf.MoveTowards(edge, push > .04f ? 1 : 0, dt * (push > 0 ? 4 : 2.2f)); if (t.hwi > 0) edge = Mathf.Max(edge, t.hwi); if (over > .0005f) v = Vector3.Lerp(v, (pos - was) / dt, .5f);
            float far = w.Edge(pos, out var e, out var n);
            if (i.press) { var d = go ? i.dir.normalized : Vector3.zero; t.Naeri(go ? d * (i.run ? 3.3f : 2.5f) + Up1 * 2.5f : Up1 * 2.9f + v); t.japT = .45f; return; }
            if (i.downP && age > .1f) { if (far < .36f && go && Vector3.Dot(i.dir, n) < -.2f) { Down(e, n); return; } if (!go) { SitAt(); return; } }
            // 더 높은 단에 막히면 그 벽을 탐
            if (go && !t.son && w.hole > 0 && over > .0005f && push > .10f && far > .2f) { foreach (var b in Gigu.byeoks) if (b.wi != w && Mathf.Abs(b.o.y - w.o.y) < .06f && Vector3.Dot(b.n, i.dir.normalized) < -.6f && Vector3.Dot(pos - b.o, b.n) > 0 && Vector3.Dot(pos - b.o, b.n) < .4f && Mathf.Abs(Vector3.Dot(pos - b.o, b.R)) < b.half + .2f) { t.Ta(new TamByeok { y = b }); return; } }
            // 발. 더 뒤처진 발부터 다음 줄로
            var f0 = F(0); var f1 = F(1); if (!f0.Busy && !f1.Busy) { float s = v.magnitude; int k = -1; float most = s > .2f ? .13f : .07f; for (int j = 0; j < 2; j++) { var a = Want(j, s > .2f ? .24f : 0); float d = (a - F(j).at).magnitude; if (d > most) { most = d; k = j; } } if (k >= 0) { var a = Want(k, s > .2f ? .24f : 0); F(k).Go(a, Mathf.Lerp(.30f, .19f, s / 2), Up1 * Mathf.Lerp(.05f, .10f, s)); foot = k; Tong(6 + k * 2, .07f); rol.v += (k == 0 ? -1 : 1) * 34; } }
            for (int j = 0; j < 2; j++) F(j).foot = Quaternion.Slerp(F(j).foot, Quaternion.Euler(F(j).Busy ? 14 : 0, yaw + 13 * Sd(j), 0), 1 - Mathf.Exp(-14 * dt));
            // 엉덩이는 두 발이 다 닿는 높이까지만
            float want = w.o.y + HipY - .075f - .03f * Mathf.Clamp01(v.magnitude) - .05f * edge; foreach (var f in new[] { f0, f1 }) if (!f.Busy) { var q = f.at - pos; q.y = 0; want = Mathf.Min(want, w.o.y + .05f + Mathf.Sqrt(Mathf.Max(.01f, t.L * t.L * .97f - q.sqrMagnitude))); } hipY = Mathf.Lerp(hipY, want, 1 - Mathf.Exp(-(age < .4f ? 9 : 13) * dt)); At(pos, Quaternion.Euler(0, yaw, 0)); t.vel = v; tick += dt;
        }
        void Down(Vector3 e, Vector3 n)
        {
            Gigu.Byeok by = null; Gigu.Bar bar = null; foreach (var b in Gigu.byeoks) if (b.wi == w && Vector3.Dot(b.n, n) < -.9f) by = b; if (by == null) foreach (var b in Gigu.bars) if (b.wi == w && Mathf.Abs(Vector3.Dot(b.a - e, n)) < .1f) bar = b; float x = by != null ? Mathf.Clamp(Vector3.Dot(e - by.o, by.R), -by.half, by.half) : 0; var g = by != null ? by.o + by.R * x : bar != null ? bar.At(Vector3.Dot(e - bar.a, bar.D)) : e; g.y = w.o.y - .017f;
            t.Ta(new TamOlla { g = g, n = n, w = w, back = true, by = by, bar = by != null ? null : bar, rad = by != null ? by.r : .031f, from = by != null ? TamOlla.When(TamByeok.TopHip(by) - g.y) : 0 });
        }
        // 앉기. 가장자리면 다리를 밖으로, 아니면 살 사이로 내림
        void SitAt()
        {
            float far = w.Edge(pos, out var e, out var n); var f = Quaternion.Euler(0, yaw, 0) * Vector3.forward; if (far < .42f && w.hx > .5f) { seat = e; sf = -n; } else { sf = Mathf.Abs(Vector3.Dot(f, w.f)) > .5f || w.hx < .5f ? w.f * Mathf.Sign(Vector3.Dot(f, w.f)) : w.R * Mathf.Sign(Vector3.Dot(f, w.R)); seat = w.Snap(pos, out _); var q = w.In(seat); if (w.az > 0) q.y = Mathf.Round((q.y + w.hz) / w.az) * w.az - w.hz; if (Vector3.Dot(sf, w.f) > 0 && q.y > w.hz - .3f) q.y -= w.az; if (Vector3.Dot(sf, w.f) < 0 && q.y < -w.hz + .3f) q.y += w.az; if (w.hx < .5f) q.x = 0; seat = w.Out(q); }
            sitting = true; sit = 0; sitT = 0; v = Vector3.zero; for (int i = 0; i < 2; i++) { F(i).Off(); F(i).speed = 4.5f; var h = H(i); h.speed = 5; h.rad = .017f; h.Go(seat + Vector3.Cross(Up1, sf) * (Sd(i) * .165f) - sf * .01f, .3f, Up1 * .05f); h.pole = -sf + Vector3.Cross(Up1, sf) * (Sd(i) * .5f); }
        }
        void Sit(In i, float dt)
        {
            sitT += dt; sit = Mathf.MoveTowards(sit, 1, dt / .55f); var side = Vector3.Cross(Up1, sf); for (int k = 0; k < 2; k++) Press(k, side, sf, 1); var to = seat + Up1 * .075f; var from = new Vector3(pos.x, hipY, pos.z); float u = Ease(sit); yaw = Mathf.MoveTowardsAngle(yaw, Flat(sf), dt * 420); Hips(Vector3.Lerp(from, to, u) + Up1 * .06f * Mathf.Sin(u * Mathf.PI), Quaternion.Euler(0, yaw, 0)); t.vel = Vector3.zero;
            if (sit >= 1 && i.downP) { float q = w.Edge(seat, out var e, out var en); if (q < .36f) { H(0).Off(); H(1).Off(); t.Ieo(.36f); Down(e, en); return; } }
            if (sit >= 1 && (i.dir.sqrMagnitude > .1f && !i.down || i.press)) { if (i.press && w.Edge(seat, out _, out _) < .05f) { t.Naeri(sf * 2.1f + Up1 * 1.6f); t.japT = .5f; return; } sitting = false; t.Ieo(.4f); pos = seat; pos.y = w.o.y; Keep(); hipY = w.o.y + HipY - .22f; for (int k = 0; k < 2; k++) { H(k).Off(); F(k).Go(Want(k, 0), .28f, Up1 * .12f); F(k).speed = 6; } }
        }
        public override void Pose(Jase p, float dt)
        {
            float s = v.magnitude; if (sitting)
            {
                float k = Ease(sit), w1 = Mathf.Sin(sitT * 3.4f), w2 = Mathf.Sin(sitT * 3.4f + 2.3f); p.q[0] = Q(-6 * k); p.q[1] = Q(2 + 4 * k); p.q[2] = Q(8 * k + 1.2f * Mathf.Sin(t.idleT * 2)); p.q[3] = Q(4, 26 * Mathf.Sin(sitT * .7f) * k, 5 * Mathf.Sin(sitT * .9f) * k); t.Dari(p, 0, Mathf.Lerp(40, 80 + 5 * w1, k), Mathf.Lerp(60, 78 - 24 * w1, k), 7, 20 + 10 * w1); t.Dari(p, 1, Mathf.Lerp(40, 80 + 5 * w2, k), Mathf.Lerp(60, 78 - 24 * w2, k), 7, 20 + 10 * w2); return;
            }
            float n = Mathf.PerlinNoise(tick * .9f, 2.3f) - .5f, r = rol.To(n * 9, 1.5f, .30f, dt), q = pit.To(edge * (9 + 13 * Mathf.Sin(tick * 7.5f)) + (Mathf.PerlinNoise(tick * .8f, 7) - .5f) * 6, 1.8f, .35f, dt); p.hip = new Vector3(0, (hipY - w.o.y - HipY) / t.L, -.03f); p.q[0] = Q(3 + q * .4f, 0, r * .5f); p.q[1] = Q(8 + q * .7f, 0, r * .2f); p.q[2] = Q(9 + q, 0, -r * .5f); p.q[3] = Q(17 - q * .5f, 0, -r * .7f);
            for (int i = 0; i < 2; i++) { float sd = Sd(i), a = r * sd * .022f + .10f * Mathf.Sin(tick * 2.6f + i * 1.7f), wm = edge * Mathf.Sin(tick * 15 + i * 2.4f), wc = edge * Mathf.Cos(tick * 15 + i * 2.4f); t.Arm(p, i, new Vector3(.90f * sd, -.22f + a + wm * .6f, .06f + wc * .6f).normalized, new Vector3(.86f * sd, .06f + a * 1.6f + wm * .8f, .30f + wc * .7f).normalized, 1, 1); p.pole[i] = new Vector3(.28f * sd, 0, 1).normalized; } t.Deotpal(p);
        }
    }

    // ── 옆면 타기 ── 발 하나를 다음 살에 올리고, 손으로 당기며 일어서고, 남은 발이 따라옴. W S로 오르내리고 A D로 옆으로
    public class TamByeok : Tam
    {
        public Gigu.Byeok y; public int k = -1; float u, x, sway; int lead; float[] fs; readonly float[] lx = new float[4], lt = { 1, 1, 1, 1 }, l0 = new float[4]; Spr tw; bool rest; float up, kkaji, apt, ppa, sT; readonly bool[] jj = new bool[2];
        public const float Stand = .43f; public static float[] Feet(Gigu.Byeok y) => System.Array.FindAll(y.ys, q => q > .2f && q < y.Top - .2f); public static float TopHip(Gigu.Byeok y) { var f = Feet(y); return y.o.y + (f.Length > 0 ? f[f.Length - 1] + Stand : .47f); }
        float FY(int n) => n < 0 ? 0 : fs[n]; float HY(int n) => n < 0 ? .47f : fs[n] + Stand; float Grab(int n) { float r = y.ys[0]; foreach (float q in y.ys) if (q <= HY(n) + .72f) r = q; return r; }
        Vector3 P(float a, float h, float outd) => y.o + y.R * a + y.up * h + y.n * outd; public override Vector3 Nun => P(x, Mathf.Lerp(HY(k), HY(Mathf.Min(k + 1, fs.Length - 1)), Ease(u)) - .47f, .2f);
        public override void Begin()
        {
            fs = Feet(y); if (k > fs.Length - 1) k = fs.Length - 1; x = Mathf.Clamp(Vector3.Dot(T.position - y.o, y.R), -y.half, y.half); for (int i = 0; i < 4; i++) { lx[i] = l0[i] = x + Sd(i % 2) * (i < 2 ? .15f : .095f); lt[i] = 1; } for (int i = 0; i < 2; i++) { var h = H(i); h.rad = y.r; h.bar = y.R; h.palm = -y.n; h.lay = 0; h.pole = Vector3.zero; h.speed = 9; F(i).speed = 9; if (h.w < .3f) { h.at = t.b[6 + 3 * i].t.position; h.w = .2f; } if (F(i).w < .3f) F(i).at = t.b[Jase.Foot + i].t.position; } tw = default; up = 0; Limbs(1);
        }
        static float Win(float u, float a, float b) => Ease((u - a) / (b - a)); static float Arc(float u, float a, float b) => Mathf.Sin(Mathf.Clamp01((u - a) / (b - a)) * Mathf.PI);
        // k에서 k+1로 가는 동안(u) 손발이 있을 자리
        void Limbs(float snap)
        {
            int nk = Mathf.Min(k + 1, fs.Length - 1); for (int i = 0; i < 2; i++)
            {
                float a = i == lead ? .06f : .58f, b = i == lead ? .40f : .92f, h = Mathf.Lerp(FY(k), FY(nk), Win(u, a, b)), o = Arc(u, a, b), g = k < 0 ? (1 - Win(u, a, b)) * .20f : 0, sx = Mathf.Lerp(l0[2 + i], lx[2 + i], Ease(lt[2 + i])); var at = P(sx, h + .05f * o, g + .11f * o + .05f * Mathf.Sin(lt[2 + i] * Mathf.PI)); var f = F(i); f.toe = true; f.foot = Look(-y.n) * Quaternion.Euler(-6 + 26 * o, 10 * Sd(i), 0); f.pole = -y.n + y.R * (Sd(i) * Mathf.Lerp(.5f, 1.5f, o)) + Up1 * .4f; f.Set(at);
                float ga = Grab(k), gb = Grab(nk); bool late = gb > HY(k) + .66f; int hn = i == lead ? 1 : 0; a = hn == 0 ? (late ? .66f : 0) : (late ? .82f : .42f); b = a + (hn == 0 ? .26f : .22f); if (b > 1) b = 1; o = ga == gb ? 0 : Arc(u, a, b); h = Mathf.Lerp(ga, gb, Win(u, a, b)); sx = Mathf.Lerp(l0[i], lx[i], Ease(lt[i])); at = P(sx, h, .10f * o + .06f * Mathf.Sin(lt[i] * Mathf.PI)); var q = H(i); if (t.son) { if (!jj[i]) { q.Off(); continue; } q.rad = y.r; q.bar = y.R; q.palm = -y.n; q.lay = 0; q.pole = Vector3.zero; if (gb == ga) { ga = gb - (k < 0 ? .42f : .2f); a = hn == 0 ? 0 : .42f; b = hn == 0 ? .36f : .86f; h = Mathf.Lerp(ga, gb, k < 0 ? Win(u, a, b) : 1); o = k < 0 ? Arc(u, a, b) : 0; at = P(sx, h, .10f * o + .06f * Mathf.Sin(lt[i] * Mathf.PI)); } } q.Set(q.w < .9f && age < .3f ? Vector3.Lerp(q.at, at, .4f) : at, o > .1f);
            }
        }
        public override void Tick(In i, float dt)
        {
            float fwd = Vector3.Dot(i.dir, -y.n), sd = Vector3.Dot(i.dir, y.R); if (Mathf.Abs(fwd) < Mathf.Abs(sd) * .8f) fwd = 0; else sd = 0; if (t.son) { if (!Jip(fwd, dt)) return; fwd = 0; } float gap = k + 1 < fs.Length ? fs[k + 1] - FY(k) : .4f, D = Mathf.Lerp(.58f, .92f, gap / .45f) * (i.run ? .64f : 1);
            if (i.press) { if (y.sal != null && HY(k) > .8f) { t.Ta(new TamGureum { s = y.sal, dn = Vector3.Dot(y.sal.f, -y.n) > 0 ? 1 : -1, fromSadari = true }); return; } t.Naeri(y.n * 1.7f + Up1 * 1.9f); t.japT = .4f; T.rotation = Look(-y.n); return; } if (i.down) { t.Naeri(y.n * .5f, false); t.japT = .4f; return; }
            if (fwd > .3f) { if (k >= fs.Length - 1 && u <= 0) { if (y.wi != null && age > .12f && (maka == null || !maka(t, y.wi))) { var g = P(x, y.Top, 0); t.Ta(new TamOlla { g = g, n = -y.n, w = y.wi, rad = y.r, from = TamOlla.When(HY(k) + y.o.y - g.y) }); return; } } else { if (u <= 0) { Tong(5 + k * 2, .16f); } u += dt / D; if (u >= 1) { u = 0; k++; lead = 1 - lead; } } }
            else if (fwd < -.3f) { if (u > 0) { u -= dt / D; if (u < 0) u = 0; } else if (k >= 0) { k--; lead = 1 - lead; u = .999f; Tong(4 + k * 2, .12f); } else if (age > .3f) { var a = P(x, 0, .30f); t.Naeri(y.n * .6f, true); if (y.o.y > .5f) { foreach (var w in Gigu.wis) if (Mathf.Abs(w.o.y - y.o.y) < .06f) { t.Ta(new TamWi { w = w }); break; } } return; } }
            else if (u > 0 && !t.son) { u = u > .45f ? u + dt / D : u - dt / D; if (u >= 1) { u = 0; k++; lead = 1 - lead; } if (u < 0) u = 0; }
            // 옆으로
            if ((u <= 0 || t.son && u >= kkaji - .001f) && Mathf.Abs(sd) > .3f) { x += Mathf.Sign(sd) * dt * (i.run ? .85f : .55f); if (Mathf.Abs(x) > y.half) { float s = Mathf.Sign(x); x = y.half * s; foreach (var b in Gigu.byeoks) if (b != y && b.wi == y.wi && y.sal == null && Vector3.Dot(b.n, y.R * s) > .9f) { var c = P(y.half * s, 0, 0); int kk = k; t.Ieo(.4f); t.Ta(new TamByeok { y = b, k = kk }); if (t.tam is TamByeok m) { m.x = Mathf.Clamp(Vector3.Dot(c - b.o, b.R), -b.half, b.half); if (t.son) { m.u = u; m.kkaji = kkaji; m.apt = apt; m.lead = lead; jj.CopyTo(m.jj, 0); } } return; } } }
            bool busy = false; for (int j = 0; j < 4; j++) { if (lt[j] < 1) { lt[j] = Mathf.Min(1, lt[j] + dt / .20f); busy |= lt[j] < .6f; } } if (!busy && (u <= 0 || t.son && u >= kkaji - .001f)) { int far = -1; float most = .085f; for (int j = 0; j < 4; j++) { float want = x + Mathf.Sign(sd) * (Mathf.Abs(sd) > .3f ? .07f : 0) + Sd(j % 2) * (j < 2 ? .15f : .095f), q = Mathf.Abs(want - lx[j]) * (j < 2 ? 1.05f : 1); if (q > most) { most = q; far = j; } } if (far >= 0) { l0[far] = lx[far]; lx[far] = x + Mathf.Sign(sd) * (Mathf.Abs(sd) > .3f ? .07f : 0) + Sd(far % 2) * (far < 2 ? .15f : .095f); lt[far] = 0; if (far < 2) Tong(6, .10f); } }
            Limbs(0); int nk = Mathf.Min(k + 1, fs.Length - 1); float s0 = lead == 0 ? 1 : -1; sway = -s0 * .055f * Arc(u, 0, .46f) + s0 * .045f * Arc(u, .46f, 1); float hy = Mathf.Lerp(HY(k), HY(nk), Win(u, .30f, .88f)) - .03f * Arc(u, .05f, .40f), od = .225f - .035f * Arc(u, .25f, .75f); Hips(P(x + sway, hy, od), Look(-y.n)); t.vel = Vector3.zero;
        }
        // 손 한 번에 반 칸. 맨 위 살에서는 올라타기로 넘어감. 거기 누가 있으면 못 감. 미끄러지면 그 앞 자리로
        bool Jip(float fwd, float dt)
        {
            if (t.sonMi > 0) { t.sonQ = 0; if (kkaji > apt) { kkaji = apt; jj[t.sonH] = apt > 0 || k >= 0; } u = Mathf.MoveTowards(u, kkaji, dt * 2.2f); return true; } sT = fwd < -.3f ? sT + dt : 0; if (sT > .14f) { t.Naeri(y.n * .9f + Up1 * .3f); t.japT = .4f; return false; } if (u >= kkaji - .002f) u = kkaji; if (u >= kkaji && u < 1 && t.sonQ > 0)
            {
                if (k >= fs.Length - 1) { if (y.wi == null || maka != null && maka(t, y.wi)) { t.sonQ = 0; return true; } var g = P(x, y.Top, 0); t.Ta(new TamOlla { g = g, n = -y.n, w = y.wi, rad = y.r, from = TamOlla.When(HY(k) + y.o.y - g.y) }); return false; }
                t.sonQ--; if (kkaji <= 0) { lead = 1 - t.sonH; } jj[t.sonH] = true; apt = kkaji; kkaji = kkaji <= 0 ? .41f : 1; ppa = (kkaji - apt) / t.sonD;
            }
            u = Mathf.MoveTowards(u, kkaji, dt * ppa); if (u >= 1) { u = kkaji = apt = 0; k++; } return true;
        }
        public override void Pose(Jase p, float dt)
        {
            float s0 = lead == 0 ? 1 : -1, a = Arc(u, .02f, .46f), b = Arc(u, .4f, .95f), r = -sway * 70; p.q[0] = Q(6 + 8 * a, s0 * 12 * a - s0 * 7 * b, r * .8f); p.q[1] = Q(5 + 6 * a, s0 * 5 * a, r * .3f); p.q[2] = Q(3 + 5 * a, -s0 * 8 * a + s0 * 5 * b, -r * .4f); p.q[3] = Q(-14 + 22 * a - 6 * b, s0 * 14 * a, -r * .4f); for (int i = 0; i < 2; i++) t.Arm(p, i, new Vector3(.35f * Sd(i), .60f, .7f).normalized, new Vector3(.05f * Sd(i), .80f, .55f).normalized, 1, 1);
        }
    }

    // ── 봉 하나에 매달리기 ── 철봉이나 옆 난간. W S로 흔들고, A D로 옆으로 옮기고, 앞으로 흔들릴 때 Space로 멀리 뜀
    public class TamBar : Tam
    {
        public float th_ => th; public float om_ => om;
        public Gigu.Bar b; public Vector3 n; float x, th, om, side; readonly float[] hx = new float[2]; Spr kick, bob, rol; int last; Vector3 D; float tuck; const float Ell = .64f;
        public override Vector3 Nun => b.At(x) + Vector3.down * 1.22f; Vector3 G(float a) => b.At(a);
        public override void Begin()
        {
            var me = T.position; if (n == Vector3.zero) { n = b.N; if (Vector3.Dot(n, t.vel.magnitude > .5f ? t.vel : T.forward) < 0) n = -n; } D = Vector3.Cross(Up1, n); float s = Vector3.Dot(D, b.D) > 0 ? 1 : -1; side = s; x = Mathf.Clamp(Vector3.Dot(me - b.a, b.D), .22f, b.Len - .22f); om = Mathf.Clamp(Vector3.Dot(t.vel, n) / Ell, -3, 3); th = Mathf.Clamp(Vector3.Dot(me + Up1 * .5f - b.At(x), n) / .75f, -.6f, .6f); bob.v = Mathf.Clamp(t.vy * .4f, -1.8f, 1); for (int i = 0; i < 2; i++) { hx[i] = x + side * Sd(i) * .13f; var h = H(i); h.rad = b.r; h.bar = b.D; h.palm = n; h.lay = 0; h.pole = Vector3.zero; h.speed = 11; if (h.w < .3f) { h.at = t.b[6 + 3 * i].t.position; h.w = .3f; } h.Go(G(hx[i]), .10f + .04f * i, Vector3.zero); F(i).Off(); } if (age <= 0) Tong(b.r > .024f ? 0 : 5, .28f);
        }
        public override void Tick(In i, float dt)
        {
            float f = Vector3.Dot(i.dir, n), s = Vector3.Dot(i.dir, D); if (Mathf.Abs(f) < Mathf.Abs(s)) f = 0; else s = 0; if (i.down && age > .15f) { t.Naeri(n * om * Ell * .8f); t.japT = .4f; return; }
            if (i.press) { if (f > .3f) { var v = n * Mathf.Max(1.5f, om * Ell * 1.25f * Mathf.Cos(th)) + Up1 * Mathf.Clamp(om * Ell * Mathf.Sin(th) + 1.1f, .6f, 2.6f); t.Naeri(v); t.japT = .4f; return; } if (b.wi != null && Mathf.Abs(f) < .3f) { var g = G(x); bool inw = Vector3.Dot(b.wi.o - g, n) > 0; t.Ta(new TamOlla { g = g, n = inw ? n : -n, w = b.wi, rad = b.r }); return; } }
            // 흔들기. 누른 쪽으로 가는 동안 다리를 참
            float A = -15.8f * Mathf.Sin(th) - .55f * om; if (Mathf.Abs(f) > .3f) A += Mathf.Sign(f) * (om * f > -.2f ? 4.6f : 1.2f) * Mathf.Clamp01(1.25f - Mathf.Abs(th) / .95f); om += A * dt; th += om * dt; th = Mathf.Clamp(th, -1.15f, 1.15f);
            // 난간에서 안쪽으로 밀면 살로 옮겨 잡음
            if (Mathf.Abs(f) > .3f && age > .35f && b.wi != null) foreach (var q in Gigu.sals) if (Mathf.Abs(Vector3.Dot(G(x) - q.o, q.R)) < q.half + .03f && Vector3.Dot(q.At(0) - G(x), n * Mathf.Sign(f)) > 0 && Mathf.Abs(Vector3.Dot(b.D, q.f)) > .9f && om * f > .4f) { t.Ta(new TamGureum { s = q, dn = Vector3.Dot(D, q.f) > 0 ? 1 : -1 }); return; }
            bool busy = H(0).Busy || H(1).Busy; if (Mathf.Abs(s) > .3f && !busy) { int k = s > 0 == (hx[0] - hx[1]) * side > .32f ? 1 : 0; if (s < 0) k = 1 - k; float w = side * Mathf.Sign(s); k = last = 1 - last; if (Mathf.Abs(hx[0] - hx[1]) < .2f) k = s > 0 ? 0 : 1; else if (Mathf.Abs(hx[0] - hx[1]) > .32f) k = s > 0 ? 1 : 0; float to = Mathf.Clamp(hx[k] + w * .14f, .09f, b.Len - .09f); if (Mathf.Abs(to - hx[k]) > .02f) { hx[k] = to; H(k).Go(G(to), .20f, Vector3.down * .05f); rol.v += -Mathf.Sign(s) * 60; kick.v += 30; Tong(b.r > .024f ? 1 : 6, .12f); } }
            x = Mathf.Lerp(x, (hx[0] + hx[1]) / 2, 1 - Mathf.Exp(-9 * dt)); float root = b.a.y - 1.25f; tuck = Mathf.Clamp01((.16f - root) / .45f); bob.To(0, 2.9f, .42f, dt); rol.To(0, 1.9f, .35f, dt); float deg = th * Mathf.Rad2Deg; kick.To(-om * 7, 1.35f, .28f, dt); var qn = Quaternion.LookRotation(n) * Quaternion.Euler(-10 - deg * 1.05f, 0, rol.x); var Hl = new Vector3(0, 1.246f, .112f); At(G(x) - qn * Hl + Up1 * bob.x, qn); t.vel = n * om * Ell;
        }
        public override void Pose(Jase p, float dt)
        {
            for (int i = 0; i < 2; i++) t.Arm(p, i, new Vector3(.30f * Sd(i), .92f, .26f).normalized, new Vector3(.08f * Sd(i), .95f, .22f).normalized, 1, 1); float kk = Mathf.Clamp(kick.x, -34, 44), deg = th * Mathf.Rad2Deg; p.q[0] = Q(2 - kk * .12f, 0, -rol.x * .3f); p.q[1] = Q(-3, 0, -rol.x * .5f); p.q[2] = Q(-6, 0, -rol.x * .8f); p.q[3] = Q(-12 + deg * .3f, 8 * Mathf.Sin(t.idleT * .8f), -rol.x * .5f);
            for (int i = 0; i < 2; i++) { float w = Mathf.Abs(om) < .5f ? 7 * Mathf.Sin(t.idleT * 3.1f + i * Mathf.PI) : 0; t.Dari(p, i, Mathf.Lerp(12 + kk + w, 26 + kk * .5f + w, tuck), Mathf.Lerp(32 + Mathf.Max(0, -kk) * .9f, 112, tuck), 5, 32); }
        }
    }
}
