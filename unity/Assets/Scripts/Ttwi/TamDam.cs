using UnityEngine;

// 거리에서 담 넘고 올라가기. 놀이터 기구처럼 자리를 적어 두지 않고, 코앞에 뭐가 얼마나 높은지 재서 고름
// 낮고 얇은 것은 뜀틀처럼(TamNeom), 난간만 한 것은 한 손 짚고 옆으로(TamNan), 두꺼운 것은 손 짚고 올라감(TamDam)
public partial class Ttwigi
{
    public static bool dam;      // 맵이 켬(Gigu.Dams)
    public const float NeomH = 1.16f, OreuH = 1.80f;      // 넘을 수 있는 높이, 올라갈 수 있는 높이
    public static int damKyeo = ~0;      // 재어 볼 켜. 시험에서만 바꿈
    static readonly RaycastHit[] dh = new RaycastHit[12];
    static bool Sae(Vector3 p, Vector3 d, float l, out RaycastHit h) { int n = Physics.RaycastNonAlloc(p, d, dh, l, damKyeo, QueryTriggerInteraction.Ignore); h = default; float b = 1e9f; for (int i = 0; i < n; i++) if (dh[i].distance < b && dh[i].collider is not CharacterController && !dh[i].collider.GetComponentInParent<FolkAnim>()) { b = dh[i].distance; h = dh[i]; } return b < 1e8f; }
    static bool Bieo(Vector3 a, Vector3 b, float r) { foreach (var c in Physics.OverlapCapsule(a, b, r, damKyeo, QueryTriggerInteraction.Ignore)) if (c is not CharacterController && !c.GetComponentInParent<FolkAnim>()) return false; return true; }
    static bool Andwae(Collider c) => c.name is "차" or "맵 밖" or "막힌 데" or "stand" or "물건" || c.name.StartsWith("dcar");      // 상자가 겉모양이랑 많이 다른 것, 장사하는 것

    // f 쪽에 넘거나 올라갈 것이 있나. g는 윗모서리, n은 안쪽, h는 높이, gip은 두께
    static bool Dam_(Vector3 me, Vector3 f, float far, out Vector3 g, out Vector3 n, out float h, out float gip, out bool neom)
    {
        g = n = default; h = gip = 0; neom = false; RaycastHit b = default; float best = 1e9f; for (float y = .22f; y < 1.75f; y += .24f) if (Sae(me + Vector3.up * y - f * .05f, f, far + .05f, out var q) && q.distance < best - .01f && Mathf.Abs(q.normal.y) < .35f && Vector3.Dot(q.normal, -f) > .45f) { best = q.distance; b = q; }
        if (!b.collider || Andwae(b.collider)) return false; n = -b.normal; n.y = 0; n.Normalize(); g = b.point; g.y = me.y; if (!Sae(g + n * .05f + Vector3.up * 2.1f, Vector3.down, 2.1f, out var t) || t.normal.y < .8f || Andwae(t.collider)) return false; h = t.point.y - me.y; if (h < .27f || h > OreuH) return false; g.y = t.point.y;
        gip = .06f; for (float x = .12f; x < 1.5f; x += .08f) { if (!Sae(g + n * x + Vector3.up * .3f, Vector3.down, .5f, out var q) || q.point.y > g.y + .24f) break; gip = x; }
        if (gip < .62f && h < NeomH)
        {
            var at = g + n * (gip + .55f); if (Sae(at + Vector3.up * .1f, Vector3.down, h + 1.5f, out var e) && e.point.y < g.y - .15f && !Andwae(e.collider)) { at.y = e.point.y; neom = Bieo(at + Vector3.up * .30f, at + Vector3.up * 1.0f, .17f) && Bieo(g + n * (gip / 2) + Vector3.up * .26f, g + n * (gip / 2) + Vector3.up * .80f, .13f); }
        }
        if (neom) return true;
        // 바로 위에 화분 같은 것이 있으면 반 미터까지 옆으로 비켜서 오름. 그리로 비키는 길도 비어 있어야 함
        var yp = Vector3.Cross(Vector3.up, n); for (int i = 0; i < 5; i++)
        {
            float w = (i + 1) / 2 * .25f * (i % 2 == 0 ? 1 : -1); var e = g + yp * w; float th = gip; if (i > 0)
            {
                if (!Sae(e + n * .05f + Vector3.up * .3f, Vector3.down, .5f, out var q) || Mathf.Abs(q.point.y - g.y) > .06f || q.normal.y < .8f || Andwae(q.collider) || Sae(me + Vector3.up * .5f, yp * Mathf.Sign(w), Mathf.Abs(w) + .15f, out _)) continue;
                th = .06f; for (float x = .12f; x < .6f; x += .08f) { if (!Sae(e + n * x + Vector3.up * .3f, Vector3.down, .5f, out q) || q.point.y > g.y + .24f) break; th = x; }
            }
            var s = e + n * Mathf.Min(.26f, th * .5f); if (th > .26f && Bieo(s + Vector3.up * .24f, s + Vector3.up * 1.05f, .15f)) { g = e; gip = th; return true; }
        }
        return false;
    }
    // 동네에서 평소 몸으로 걷다가 넘을 데 앞인지
    public static string DamBol(Transform t, Vector3 v) => dam && Dam_(t.position, v.magnitude > .5f ? v.normalized : t.forward, v.magnitude > .5f ? Mathf.Clamp(.36f + v.magnitude * .15f, .62f, 1.1f) : .62f, out _, out _, out float h, out _, out bool neom) && (neom || h >= .52f) ? neom ? "넘기" : "올라가기" : null;
    // 시험에서 훑을 때. 넘으면 어디에 내려서나까지
    public static string DamJae(Vector3 p, Vector3 f, out Vector3 to, out float h) { to = p; if (!Dam_(p, f, .9f, out var g, out var n, out h, out float gip, out bool neom) || !neom && h < .52f) return null; to = g + n * (neom ? gip + .55f : Mathf.Min(.26f, gip * .5f)); return neom ? "넘기" : "올라가기"; }
    string DamMwo(Vector3 me, Vector3 f, bool go, float v, out System.Action todo)
    {
        todo = null; if (!Dam_(me, f, go ? Mathf.Clamp(.36f + v * .15f, .62f, 1.1f) : .62f, out var g, out var n, out float h, out float gip, out bool neom)) return null;
        if (!neom && h < .52f) return null;      // 무릎 높이는 그냥 폴짝 올라감
        if (!neom) { todo = () => Ta(new TamDam { g = g, n = n, h = h, gip = gip }); return "올라가기"; }
        if (h > .56f) todo = () => Ta(new TamNan { g = g, n = n, h = h, gip = gip }); else todo = () => Ta(new TamNeom { dir = n, mid = g + n * (gip / 2) - Vector3.up * h, h = h, step = gip > .22f }); return "넘기";
    }

    // ── 난간 짚고 넘기 ── 한 손으로 윗모서리를 짚고 두 다리를 반대쪽으로 모아 넘김
    public class TamNan : Tam
    {
        static readonly Yeol Y = new Yeol(      // 몫, 엉덩이(1이면 난간 위), 숙임, 옆으로 눕기, 앞다리 앞, 무릎, 벌림, 뒷다리 앞, 무릎, 벌림
            new[] { 0f, 0, 14, 0, 4, 26, 5, 4, 26, 5 }, new[] { .15f, -.10f, 30, 6, 34, 58, 6, -22, 30, 5 }, new[] { .36f, .70f, 24, 44, 62, 66, 16, 10, 62, 8 }, new[] { .54f, 1.0f, 14, 60, 58, 40, 20, 44, 66, 10 }, new[] { .74f, .72f, 10, 34, 54, 20, 12, 46, 52, 8 }, new[] { 1f, 0, 14, 0, 30, 34, 6, -10, 40, 5 });
        public Vector3 g, n; public float h, gip; Vector3 from; float u, D, sec, v0, y1; int s; float[] v; bool on, off;
        public override void Begin()
        {
            from = T.position; v0 = Mathf.Clamp(Vector3.Dot(t.vel, n), 2.9f, 4.6f); D = Vector3.Dot(g - from, n) + gip + .52f; sec = Mathf.Max(.46f, D / v0); v0 = D / sec; var d = g - from; s = Vector3.Dot(t.vel, Vector3.Cross(Up1, n)) < -.3f ? 1 : 0; for (int i = 0; i < 2; i++) { H(i).Off(); F(i).Off(); }
            y1 = from.y; if (Sae(from + n * D + Up1 * (h + .1f), Vector3.down, h + 1.5f, out var q)) y1 = q.point.y; T.rotation = Quaternion.Slerp(T.rotation, Look(n), .5f); Sfx.Play(t.Ear, "hwik", .16f, 1.05f); t.Puff(5);
        }
        public override void Tick(In i, float dt)
        {
            u += dt / sec; float k = Mathf.Clamp01(u); v = Y.At(k); var p = from + n * (D * k); float top = h + .25f - HipY * t.Ki; p.y = Mathf.Lerp(from.y, y1, Ease((k - .5f) * 2)) + v[1] * Mathf.Max(.22f, top + (from.y - Mathf.Lerp(from.y, y1, Ease((k - .5f) * 2)))); At(p, Quaternion.RotateTowards(T.rotation, Look(n), dt * 700)); t.vel = n * v0;
            var l = H(s); if (!on && u > .12f) { on = true; l.bar = Vector3.zero; l.flat = (n - Side * (.5f * Sd(s))).normalized; l.palm = Vector3.down; l.rad = .004f; l.hold = .25f; l.lay = 0; l.speed = 12; l.pole = Side * (.9f * Sd(s)) - n * .5f; l.at = t.b[6 + 3 * s].t.position; l.w = .25f; l.Go(g + n * (gip * .5f) + Side * (.27f * Sd(s)), .10f, Up1 * .05f); } if (!off && u > .30f) { off = true; Sfx.Play(t.Ear, "tong", .26f, .9f); } if (u > .66f) l.Off();
            if (u >= 1) { t.Naeri(n * v0 * .96f - Up1 * 1.6f); t.phase = .1f; }
        }
        Vector3 Side => Vector3.Cross(Up1, n);
        public override void Pose(Jase p, float dt)
        {
            if (v == null) v = Y.At(0); float z = -Sd(s) * v[3], k = Mathf.Clamp01(u); p.q[0] = Q(v[2], 0, z); p.q[1] = Q(v[2] * 1.1f, 0, z * .72f); p.q[2] = Q(v[2] * 1.15f, 0, z * .46f); p.q[3] = Q(4, 0, z * .12f); int a = 1 - s; t.Dari(p, a, v[4] + v[2], v[5], v[6], 22); t.Dari(p, s, v[7] + v[2], v[8], v[9], 22); float e = Mathf.Sin(k * Mathf.PI);
            t.Arm(p, a, Vector3.Slerp(new Vector3(.25f * Sd(a), -.75f, .45f), new Vector3(.80f * Sd(a), .30f, .25f), e).normalized, Vector3.Slerp(new Vector3(.05f * Sd(a), -.45f, .8f), new Vector3(.55f * Sd(a), .65f, .35f), e).normalized, 1, 1); t.Arm(p, s, new Vector3(.35f * Sd(s), -.85f, .15f).normalized, new Vector3(.10f * Sd(s), -.9f, .3f).normalized, 1, 1);
        }
    }

    // ── 올라가기 ── 높으면 뛰어서 윗모서리를 잡고 당겨 올라감. 낮으면 손 짚고 한 발부터
    public class TamDam : Tam
    {
        public Vector3 g, n; public float h, gip; float u, q, tl, yaw; Vector3 h0, d; float[] v; readonly bool[] put = new bool[2], hop = new bool[2]; bool tok;
        public override void Begin()
        {
            d = Vector3.Cross(Up1, n); yaw = T.eulerAngles.y; h0 = T.position + Up1 * HipY * t.Ki; u = TamOlla.When(Mathf.Min(.02f, HipY * t.Ki - h)); tl = (h > 1.25f ? .24f + (h - 1.25f) * .2f : h > .7f ? .16f : .12f) + Mathf.Abs(Vector3.Dot(g - T.position, d)) * .22f; for (int i = 0; i < 2; i++) { var l = H(i); l.bar = Vector3.zero; l.lay = 0; l.palm = Vector3.down; l.flat = n; l.rad = .004f; l.hold = .35f; l.pole = Vector3.zero; l.speed = 11; l.at = t.b[6 + 3 * i].t.position; l.w = .2f; l.Go(Hold(i), tl, -n * .05f); F(i).Off(); F(i).speed = 9; }
            Sfx.Play(t.Ear, "hwik", h > 1 ? .18f : .10f, .95f); if (h > 1) t.Puff(6);
        }
        Vector3 Hold(int i) => g + n * .045f + d * (Sd(i) * .15f); Vector3 Fore(int i) => g + n * Mathf.Min(.34f, gip * .8f) + d * (Sd(i) * .18f); Vector3 Bal(int i) => g + n * Mathf.Min(.17f, gip * .6f) + d * (Sd(i) * .11f);
        public override void Tick(In i, float dt)
        {
            t.vel = Vector3.zero; yaw = Mathf.MoveTowardsAngle(yaw, Flat(n), dt * 620); if (q < 1) q = Mathf.Min(1, q + dt / tl); else u += dt * (i.run ? 1.9f : 1.5f); v = TamOlla.Y.At(u); float ap = v[1] - .09f * (1 - Ease((v[2] + .30f) / .35f)); var p = g + n * ap + Up1 * v[2]; if (q < 1) { float k = Ease(q); p = Vector3.Lerp(h0, p, k) + Up1 * (.05f * Mathf.Sin(q * Mathf.PI)); } Hips(p, Quaternion.Euler(0, yaw, 0));
            if (!tok && q >= 1) { tok = true; Sfx.Play(t.Ear, "tok", .28f, 1.1f); }
            for (int k = 0; k < 2; k++)
            {
                var l = H(k); float o = k == 0 ? 0 : .08f; bool fore = u > .86f + o; if (fore != hop[k]) { hop[k] = fore; l.Go(Fore(k), .15f, Up1 * .06f); } l.want = u > 1.24f + o ? 0 : 1;
                var f = F(k); bool on = u > (k == 0 ? .78f : 1.0f); f.foot = Quaternion.Euler(0, yaw + 10 * Sd(k), 0); f.toe = false; f.pole = T.rotation * new Vector3(.45f * Sd(k), .35f, 1); if (on && !put[k]) { put[k] = true; f.at = t.b[Jase.Foot + k].t.position; f.Go(Bal(k), .17f, Up1 * .12f - n * .08f); Sfx.Play(t.Ear, "sabak", .16f, 1.1f); }
            }
            if (u >= 1.38f) { At(g + n * Mathf.Min(.24f, gip * .5f) + Up1 * .01f, Quaternion.Euler(0, Flat(n), 0)); t.Naeri(i.dir * 1.8f, true); }
        }
        public override void Pose(Jase p, float dt)
        {
            if (v == null) v = TamOlla.Y.At(u); float b = 1 - Ease((v[2] + .30f) / .35f); p.q[0] = Q(v[3], 0, v[11]); p.q[1] = Q(v[4], 0, v[11] * .5f); p.q[2] = Q(v[5], 0, -v[11] * .4f); p.q[3] = Q(v[6]); t.Dari(p, 0, Mathf.Min(v[7], Mathf.Lerp(200, 8, b)) + v[3], v[8], 6, 30); t.Dari(p, 1, Mathf.Min(v[9], Mathf.Lerp(200, 2, b)) + v[3], v[10], 6, 30); float k = Ease((u - 1.15f) / .2f);
            for (int i = 0; i < 2; i++) t.Arm(p, i, Vector3.Slerp(new Vector3(.30f * Sd(i), .92f, .26f), new Vector3(.86f * Sd(i), -.28f, .20f), k).normalized, Vector3.Slerp(new Vector3(.08f * Sd(i), .95f, .22f), new Vector3(.80f * Sd(i), .10f, .42f), k).normalized, 1, 1);
        }
    }
}
