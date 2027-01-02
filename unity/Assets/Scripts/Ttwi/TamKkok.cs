using UnityEngine;

// 정글짐 꼭대기. 뾰족한 지붕을 다리 사이에 두고 양옆 살을 딛고 섬. 막 올라서면 만세를 하고, 가만히 있으면 손차양을 하고 둘러봄. 아무 쪽이나 누르면 돌아서서 그쪽으로 내려감, Space는 뛰어내리기. 꼭대기 대장(son)에서는 A D가 균형이라 Ctrl로만 내려가고 늘 카메라 보는 쪽을 봄
public partial class Ttwigi
{
    static Tam Wiro(Gigu.Wi w) => w.hx < .3f ? new TamKkok { w = w } : new TamWi { w = w };
    public class TamKkok : Tam
    {
        public Gigu.Wi w; float yaw, to, man, look, tick, hop; bool fresh, down; Vector3 c, h0; Spr rol, pit, hi; public void Manse(float s) => man = s; public Vector3 Fw => Quaternion.Euler(0, to, 0) * Vector3.forward; public override Vector3 Nun => c;
        static float Nae_(float a) => Mathf.Round(a / 90) * 90;
        Vector3 Bal(int i) => c + Quaternion.Euler(0, to, 0) * new Vector3(Sd(i) * .24f, 0, .015f);
        public override void Begin() { c = w.o; h0 = t.b[0].t.position; yaw = T.eulerAngles.y; to = Nae_(yaw); man = 1.7f; for (int i = 0; i < 2; i++) { H(i).Off(); H(i).speed = 7; var f = F(i); f.speed = 9; f.toe = false; f.pole = Vector3.zero; if (f.want < .5f) { f.at = t.b[Jase.Foot + i].t.position; f.w = Mathf.Max(f.w, .1f); } f.Go(Bal(i), .22f + .14f * i, Up1 * .10f); } }
        public override void Tick(In i, float dt)
        {
            tick += dt; man -= dt; hop = Mathf.MoveTowards(hop, 1, dt / .42f); bool go = i.dir.sqrMagnitude > .1f, mil = go; if (t.son) { go = false; if (t.cam && !t.hold && !down && age > .5f && Mathf.Abs(Mathf.DeltaAngle(to, t.cam.eulerAngles.y)) > 62) { to = Nae_(t.cam.eulerAngles.y); for (int k = 0; k < 2; k++) F(k).Go(Bal(k), .20f + .12f * k, Up1 * .12f); } } if (!go) fresh = true; look = go ? 0 : look + dt;
            if (i.press && age > .3f) { var d = mil ? i.dir.normalized : Fw; for (int k = 0; k < 2; k++) F(k).Off(); t.Naeri(d * (i.run ? 3.2f : 2.5f) + Up1 * 2.4f); t.japT = .45f; return; }
            // 내려갈 쪽을 등지고 돌아선 다음 내려감
            if ((go && fresh || i.downP) && !down && age > .45f) { down = true; to = Nae_(go ? Flat(-i.dir) : to + 180); if (Mathf.Abs(Mathf.DeltaAngle(yaw, to)) > 20) for (int k = 0; k < 2; k++) F(k).Go(Bal(k), .24f + .16f * k, Up1 * .15f); man = 0; }
            yaw = Mathf.MoveTowardsAngle(yaw, to, dt * 340); if (down && !F(0).Busy && !F(1).Busy && Mathf.Abs(Mathf.DeltaAngle(yaw, to)) < 3) { Down(); return; }
            for (int k = 0; k < 2; k++) F(k).foot = Quaternion.Slerp(F(k).foot, Quaternion.Euler(0, yaw + 20 * Sd(k), 0), 1 - Mathf.Exp(-14 * dt)); float y = w.o.y + HipY - .055f - .03f * (down ? 1 : 0) - .02f * Mathf.Max(0, man > 1.2f ? 1 : 0); Hips(Vector3.Lerp(h0, new Vector3(c.x, y, c.z), Ease(hop)), Quaternion.Euler(0, yaw, 0)); t.vel = Vector3.zero;
        }
        void Down()
        {
            var o = -Fw; Gigu.Byeok by = null; foreach (var b in Gigu.byeoks) if (b.wi == w && Vector3.Dot(b.n, o) > .9f) by = b; if (by == null) { down = false; return; } var g = by.o; g.y = w.o.y - .017f; t.Ta(new TamOlla { g = g, n = -o, w = w, back = true, by = by, rad = by.r, from = TamOlla.When(TamByeok.TopHip(by) - g.y) });
        }
        public override void Pose(Jase p, float dt)
        {
            float m = Ease(Mathf.Min(1, man * 2.4f)) * Ease((age - .25f) * 4), v = Ease((look - 3.2f) * 2) * (1 - m), n = Mathf.PerlinNoise(tick * .8f, 5.1f) - .5f, r = rol.To(n * 10 + 5 * m * Mathf.Sin(tick * 9), 1.5f, .35f, dt), q = pit.To((Mathf.PerlinNoise(tick * .7f, 9) - .5f) * 8 - 7 * m, 1.7f, .4f, dt), s = 30 * Mathf.Sin(tick * .75f) * v; p.q[0] = Q(2 + q * .3f, 0, r * .3f); p.q[1] = Q(3 + q * .7f, s * .3f, r * .1f); p.q[2] = Q(4 + q, s * .5f, -r * .5f); p.q[3] = Q(2 - 9 * m + 5 * v - q * .4f, s * 1.3f, -r * .6f);
            for (int i = 0; i < 2; i++)
            {
                float sd = Sd(i), a = r * sd * .020f + .08f * Mathf.Sin(tick * 2.3f + i * 1.7f), w_ = .10f * Mathf.Sin(tick * 9 + i * .5f); var up = Vector3.Slerp(new Vector3(.80f * sd, -.55f + a, .12f), new Vector3(.50f * sd, .86f, .10f + w_ * .4f), m); var fo = Vector3.Slerp(new Vector3(.80f * sd, -.10f + a * 1.6f, .32f), new Vector3((.34f + w_) * sd, .93f, .08f), m);
                if (i == 0) { up = Vector3.Slerp(up, new Vector3(.62f, .02f, .78f), v); fo = Vector3.Slerp(fo, new Vector3(-.62f, .76f, .20f), v); } t.Arm(p, i, up.normalized, fo.normalized, 1, 1); p.pole[i] = new Vector3(.42f * sd, 0, 1).normalized;
            } t.Deotpal(p);
        }
    }
}
