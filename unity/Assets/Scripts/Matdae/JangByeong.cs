using System.Collections.Generic;
using UnityEngine;

// 낙하산 병정. 위로 휙 던지면 꼭대기에서 비닐 낙하산이 팍 펴지고, 바람에 밀리며 떠내려옴. 밑으로 뛰어가면 손은 알아서 뻗음. 옆에 있던 애도 받으러 뛰어옴. 받은 사람이 또 던짐
public partial class Jangnan
{
    // ── 병정이랑 낙하산 모양 ── lift는 낙하산이 병정 위로 올라간 정도, wide는 벌어진 정도, flat은 땅에 널브러진 정도, gam은 감긴 줄
    public class Byeong
    {
        public readonly Transform root, can, veil; readonly LineRenderer[] jul = new LineRenderer[6]; readonly Transform[] tti = new Transform[8]; readonly Transform man; public float lift, wide, flat, gam = 8, keu = 1, sil; public Vector3 p, v, wd; public Quaternion rot = Quaternion.identity; const float H = .285f; Jangnan j;
        public Byeong(Jangnan j)
        {
            this.j = j; root = j.Mul("낙하산 병정", null, null); man = j.Mul("sold", root); man.localScale = Vector3.one * 2.2f; can = j.Mul("chute", root); for (int i = 0; i < 6; i++) { var l = j.Mul("실", null, null, root).gameObject.AddComponent<LineRenderer>(); l.sharedMaterial = St.Plain(new Color32(240, 238, 228, 255), .2f); l.widthMultiplier = .0034f; l.positionCount = 2; l.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off; jul[i] = l; }
            for (int i = 0; i < 8; i++) { tti[i] = j.Mul("감은 실", St.Rod, St.Plain(new Color32(244, 242, 232, 255), .2f), root); tti[i].localRotation = Quaternion.Euler(8 * (i % 3 - 1), i * 40, 7 * (i % 2 * 2 - 1)); tti[i].localPosition = Vector3.up * (.030f + .0078f * i); }
            var vm = new Material(St.filmMat); vm.SetColor("_BaseColor", new Color(.05f, .05f, .08f, .34f)); if (vm.HasProperty("_Smoothness")) vm.SetFloat("_Smoothness", 0); veil = j.Mul("그림자", St.Rod, vm); Geurimja(veil, false); veil.localScale = Vector3.zero;
        }
        public Vector3 Gaun => root.TransformPoint(new Vector3(0, .050f, 0)); public Vector3 Wi => can.position;      // 병정 한가운데, 낙하산
        public void Geuri()
        {
            root.localScale = Vector3.one * keu; can.localPosition = Vector3.Lerp(new Vector3(0, Mathf.Lerp(.020f, H, lift), 0), new Vector3(.20f, .010f, .03f), flat); float w = wide; can.localScale = Vector3.Lerp(new Vector3(Mathf.Lerp(.52f, 3.1f, w), Mathf.Lerp(1.3f, 3.1f, Mathf.Max(w, lift * .8f)), Mathf.Lerp(.52f, 3.1f, w)), new Vector3(3.0f, .8f, 2.7f), flat);
            for (int i = 0; i < 6; i++) { float a = i * Mathf.PI / 3; jul[i].enabled = lift > .06f || flat > .1f; jul[i].widthMultiplier = .0034f * keu; jul[i].SetPosition(0, can.TransformPoint(new Vector3(Mathf.Cos(a) * .071f, 0, Mathf.Sin(a) * .071f))); jul[i].SetPosition(1, root.TransformPoint(new Vector3(0, .090f, 0))); } for (int i = 0; i < 8; i++) { float k = Mathf.Clamp01(gam - i); tti[i].localScale = new Vector3(.084f, .0019f, .084f) * k; }
        }
        // 떠 있을 때. 낙하산은 그 자리고 병정이 밑에서 흔들림
        public void Tteun(Quaternion r, float k) { var h = Vector3.up * (H * keu * lift * k); root.SetPositionAndRotation(p + h - r * h, r); rot = r; }
        public void Geuneul(float floor) { float g = Badak(p + Vector3.up * .05f, floor), k = Mathf.InverseLerp(9, .4f, p.y - g); veil.SetPositionAndRotation(new Vector3(p.x, g + .010f, p.z), Quaternion.identity); veil.localScale = new Vector3(.46f, .0004f, .46f) * (keu * (.45f + .55f * k) * Mathf.Clamp01(wide + .35f)); }
        public void Eopsae() { if (root) Destroy(root.gameObject); if (veil) Destroy(veil.gameObject); }
    }
    static AudioClip Pak => Sfx.New("낙하산 팍", .34f, (t, r) => Nz(r) * (Mathf.Exp(-t * 34) * .85f + Mathf.Exp(-t * 9) * .18f * (1 + Mathf.Sin(t * 190))) + Mathf.Sin(6.2832f * (150 - 190 * t) * t) * Mathf.Exp(-t * 26) * .5f);
    static AudioClip Gamgi => Sfx.New("실 감기", .11f, (t, r) => Nz(r) * Mathf.Sin(Mathf.Clamp01(t / .11f) * Mathf.PI) * .22f * (.6f + .4f * Mathf.Sin(t * 420)));

    public class NolByeong : Nol
    {
        // 손에 듦, 올라감, 떠내려옴, 받음, 도로 감음, 땅에 떨어짐, 주움
        enum K { Son, Wi, Tte, Bat, Gam, Badak, Jup } K k; Byeong b; Ae ju, jupga; readonly Hwi hwi = new Hwi(); float t, sway, spin, gust, gustIn, gustT, floor, top, apex, ground, bigT; Vector3 at0, wdb; Quaternion q0; int throws, got; public int nopi; readonly List<(Ae e, float late, Vector3 off)> jjo = new List<(Ae, float, Vector3)>(); readonly HashSet<Ae> son = new HashSet<Ae>();
        public override string Dan => k switch { K.Son => ju == na ? "병정들고" : "병정딴애", K.Wi => "병정위로", K.Tte => "병정떠", K.Bat => "병정받음", K.Gam => "병정감기", K.Badak => "병정바닥", _ => "병정줍기" }; public override bool Swim => k == K.Son && ju == na && t > .3f || k == K.Gam && ju == na;
        public override void Sijak() { b = new Byeong(j) { gam = 8 }; ju = na; na.u = .28f; na.ux = 0; K_(K.Son); floor = na.P.y; na.Jit("병정 들기", (m, d) => Deul(na, m, d), .28f); j.Snd("rustle", na.P, .3f, 1.3f); foreach (var e in ae) if (!e.na) Gugyeong(e); inT = .55f; }
        float inT;
        public override void Kkeut() { j.KamKkeut(); b.Eopsae(); foreach (var e in ae) { e.bora = null; e.jit = ""; } }
        void K_(K n) { k = n; t = 0; }

        // ── 던지는 몸 ── u는 손 높이(0 무릎께, 1 머리 위). 손은 마우스 그대로, 엉덩이랑 등은 용수철이라 조금 늦게 와서 지나침
        void Deul(Ae e, Ttwigi.TamJang q, float dt)
        {
            float u = Mathf.Clamp(e.u, -.05f, 1.14f), s = S(u), ey = e.ey.To(Mathf.Lerp(-.120f, .010f, S(u * 1.5f)), 4.2f, .48f, dt), dp = e.dp.To(Mathf.Lerp(27, -11, s), 3.6f, .50f, dt), dy = e.dy.To(Mathf.Lerp(-13, 10, s), 3.4f, .55f, dt); q.Eong(.012f, ey, Mathf.Lerp(-.055f, .018f, s)); q.Deung(dp, dy, Mathf.Lerp(5, -6, s)); q.Gogae(-dp * .3f, 0, 0);
            float up = Mathf.Clamp01((u - .78f) / .22f) * .055f; for (int i = 0; i < 2; i++) { float z = i == 0 ? -.035f : .055f; if (up > .004f) q.Kkachi(i, .040f, z, up); else q.Bal(i, .040f + .018f * (1 - s), 0, z, 0, 13, .30f + .3f * (1 - s)); }
            Paljit(e, u, 1); var l = Vector3.Slerp(new Vector3(-.50f, -.72f, -.48f), new Vector3(-.72f, -.62f, .18f), s); q.Pal(1, l, Vector3.Slerp(new Vector3(-.30f, -.80f, .30f), new Vector3(-.62f, -.10f, .75f), s));
        }
        // 던지는 팔. 밑에서 손바닥을 위로 하고 앞으로 둥글게 올라감
        void Paljit(Ae e, float u, float jwi)
        {
            float a = Mathf.Lerp(-52, 84, u) * Mathf.Deg2Rad, c = Mathf.Cos(a), n = Mathf.Sin(a); var h = new Vector3(.205f + .055f * S(u * 1.4f) + e.ux, Mathf.Lerp(.50f, 1.270f, u) + e.b.Bak * .008f, .085f * (1 - u) + .190f * Mathf.Sin(Mathf.Clamp01(u * .92f + .04f) * Mathf.PI) - .010f + e.uz);
            e.Son(0, h, new Vector3(0, c, -n), new Vector3(-.12f * (1 - u) + .06f * u, n, c), .55f * jwi, .040f, Vector3.Slerp(new Vector3(.75f, -.55f, -.45f), new Vector3(1, -.10f, .35f), S(u)));
        }
        // 손바닥 위에 얹힌 병정
        void Eonjgi(Ae e, float k = 1) { e.b.Sonba(0, out var c, out var z, out var n); var up = (Vector3.up * 1.1f + z * .22f + n * .12f).normalized; var r = Quaternion.LookRotation(Vector3.ProjectOnPlane(-e.T.forward, up).normalized, up); var p = c + n * .034f + z * .012f - up * .030f; b.root.SetPositionAndRotation(Vector3.Lerp(b.root.position, p, k), Quaternion.Slerp(b.root.rotation, r, k)); b.p = b.root.position; b.rot = b.root.rotation; }

        // ── 올려다보며 기다림 ── 병정이 가까워지면 두 손이 나감
        void Bogi(Ae e, Ttwigi.TamJang q, float dt)
        {
            var d = b.p - e.P; float y = d.y; d.y = 0; bool near = k == K.Tte && y < 2.35f && d.magnitude < 1.15f; e.gi = Mathf.MoveTowards(e.gi, near ? 1 : 0, dt / (near ? .22f : .30f)); float g = S(e.gi), w = Mathf.Sin((q.Sec + e.seed) * 5.2f), up = near ? Mathf.Clamp01((1.62f - y) / .1f) * 0 + Mathf.Clamp01((y - 1.15f) / .4f) * .05f * g : 0;
            q.Eong(0, e.ey.To(-.035f + .012f * w * (1 - g) + .02f * g, 4, .5f, dt), .01f); q.Deung(e.dp.To(Mathf.Lerp(-3, -10, g), 3.5f, .55f, dt), 0, 2 * w * (1 - g)); q.Gogae(-20, 0, 0); for (int i = 0; i < 2; i++) { float s = Sd(i); if (up > .006f) q.Kkachi(i, .050f, i == 0 ? .02f : -.03f, up); else q.Bal(i, .055f, Mathf.Max(0, w * s) * .012f * (1 - g), i == 0 ? .03f : -.03f, 0, 14, .32f); }
            if (e.b.geot > .45f && e.gi < .05f) { q.Nwa(); return; }
            for (int i = 0; i < 2; i++)
            {
                float s = Sd(i); var l = new Vector3(s * (.185f + .008f * w), .800f + .016f * w * s, .205f) + (e.na ? new Vector3(e.ux * .5f, Mathf.Clamp(e.u - .35f, -.3f, .5f) * .16f, 0) : Vector3.zero); var to = e.T.InverseTransformPoint(b.p + Vector3.up * .03f) + new Vector3(s * .058f, 0, 0); var sh = new Vector3(s * .112f, .90f, 0); to = sh + Vector3.ClampMagnitude(to - sh, .39f); var h = Vector3.Lerp(l, to, g);
                e.Son(i, h, Vector3.Slerp(new Vector3(-s * .45f, .85f, -.25f), new Vector3(-s * .75f, .55f, -.1f), g), Vector3.Slerp(new Vector3(s * .12f, .55f, .82f), new Vector3(-s * .1f, 1, .45f), g), 0, 0, Vector3.Slerp(new Vector3(.30f * s, -.90f, -.42f), new Vector3(.9f * s, -.35f, .15f), g)); q.Pyeo(i);
            }
        }
        // ── 받음 ── 두 손으로 덥석. 무릎이 접혔다가 폴짝
        void Badeum(Ae e, Ttwigi.TamJang q, float dt)
        {
            float x = q.Sec, a = S(x / .20f), dn = Mathf.Exp(-Mathf.Pow((x - .15f) / .11f, 2)); q.Eong(0, -.030f - .085f * dn, 0); q.Deung(4 + 16 * dn, 0, 0); q.Gogae(8 * dn, 0, 0); for (int i = 0; i < 2; i++) q.Bal(i, .055f, 0, i == 0 ? .03f : -.03f, 0, 14, .45f);
            var c = Vector3.Lerp(at0, new Vector3(0, .735f - .05f * dn, .275f), a); for (int i = 0; i < 2; i++) { float s = Sd(i); e.Son(i, c + new Vector3(s * .046f, 0, 0), new Vector3(-s, .15f, -.1f), new Vector3(-s * .12f, .55f, .8f), .35f, .01f, new Vector3(.55f * s, -.80f, -.2f)); }
        }
        // ── 도로 감기 ── 왼손으로 밑을 잡고 오른손으로 돌돌
        void Gamneun(Ae e, Ttwigi.TamJang q, float dt)
        {
            float x = q.Sec, a = x * 6.2832f * 3.6f, k = S(x / .16f); q.Eong(0, -.030f + .008f * Mathf.Sin(a), 0); q.Deung(13, 0, 2 * Mathf.Sin(a)); q.Gogae(12, 0, 0); q.Bal(0, .05f, 0, .03f); q.Bal(1, .05f, 0, -.03f); e.Son(1, new Vector3(-.034f, .690f, .272f), new Vector3(1, .3f, 0), new Vector3(.2f, .3f, 1), .5f, .02f, new Vector3(-.5f, -.85f, -.2f)); e.Son(0, new Vector3(.040f + .040f * Mathf.Cos(a) * k, .760f, .272f + .040f * Mathf.Sin(a) * k), new Vector3(-1, -.2f, 0), new Vector3(-.3f, -.1f, 1), .35f, .02f, new Vector3(.7f, -.7f, -.2f));
        }
        // ── 줍기 ──
        void Jupgi(Ae e, Ttwigi.TamJang q, float dt)
        {
            float x = q.Sec, d = S(x / .24f) * (1 - S((x - .34f) / .26f)); q.Eong(0, -.03f - .20f * d, -.02f - .06f * d); q.Deung(6 + 52 * d, 0, -6 * d); q.Gogae(-14 * d, 0, 0); q.Bal(0, .05f, 0, .10f * d, 0, 12, .3f + .3f * d); q.Bal(1, .05f, 0, -.08f * d, 14 * d, 12, .3f + .3f * d); var g = e.T.InverseTransformPoint(b.p + Vector3.up * .04f); g = new Vector3(Mathf.Clamp(g.x, -.05f, .25f), Mathf.Max(g.y, .04f), Mathf.Clamp(g.z, .15f, .38f)); var h = Vector3.Lerp(new Vector3(.17f, .62f, .16f), g, x < .34f ? d : 1); if (x >= .34f) h = Vector3.Lerp(at0, new Vector3(.19f, .72f, .24f), S((x - .34f) / .26f)); else at0 = h; e.Son(0, h, new Vector3(0, -1 + 1.8f * S((x - .34f) / .26f), .3f), new Vector3(-.1f, -.3f, 1), .5f, .03f); q.Pal(1, new Vector3(-.4f, -.85f, .3f * d), new Vector3(-.1f, -.7f, .6f));
        }

        void Deonjida(Ae e, float h, Vector3 side)
        {
            e.b.Sonba(0, out var c, out _, out _); throws++; b.root.SetParent(j.transform, true); b.p = b.root.position; float from = b.p.y - floor; b.v = Vector3.up * Mathf.Sqrt(2 * 9.8f * Mathf.Max(1.2f, h - from)) + side; b.lift = b.wide = b.flat = 0; b.gam = 8; top = h; K_(K.Wi); ju = null; spin = R(-1f, 1f); apex = 0; wdb = j.CamR * (Mathf.Sign(R(-1f, 1f)) * R(.18f, .42f)) + j.CamF * R(-.12f, .10f); gust = 0; gustT = 0; gustIn = R(1.5f, 2.6f); gakd = dul = false;
            e.b.Ttwio(1.0f + 1.5f * Mathf.InverseLerp(4, 9, h)); j.Snd("whoosh", b.p, .42f + .03f * h, .8f + .05f * h); if (e.na) j.Thud(.03f, .012f); deonjin = e; jjuk = .34f; foreach (var o in ae) { o.gi = 0; if (o != e) { Olryeo(o); o.Eol(3); } else o.Eol(0); o.Pyo(null); } jjo.Clear(); jupga = null; son.Clear(); nopi = 0;
        }
        bool gakd, dul; Ae deonjin; float jjuk;
        // 떨어질 데. 애들은 여기를 조금 틀리게 봄
        Vector3 Tteol(float y = 1.35f) { float s = Mathf.Max(0, b.p.y - floor - y) / 1.25f; var w = b.v; w.y = 0; return new Vector3(b.p.x, floor, b.p.z) + Vector3.Lerp(w, b.wd, .6f) * s; }

        public override void Haru()
        {
            t += dt; if (jjuk > 0) { jjuk -= dt; deonjin.u = Mathf.MoveTowards(deonjin.u, 1.13f, dt * 8); if (jjuk <= 0 && k is K.Wi or K.Tte) { Olryeo(deonjin); deonjin.u = .3f; } } if (jjuk <= 0) na.u = Mathf.Clamp(na.u + j.gan.y * j.Nopi(na.P + Vector3.up) / .785f, -.08f, 1.10f); { var s = na.T.InverseTransformDirection(j.CamR * (j.gan.x * j.Nopi(na.P + Vector3.up))); na.ux = Mathf.Clamp(na.ux + s.x, -.09f, .09f); na.uz = Mathf.Clamp(na.uz + s.z, -.05f, .06f); }
            j.Geotda(k is K.Wi or K.Tte || ju != na ? 3.05f : 1.75f); if (k is K.Bat && ju == na || k is K.Jup && jupga == na) na.b.gal = Vector3.zero; if (k is K.Tte or K.Wi or K.Badak) na.Yaw(k == K.Badak ? b.p : na.P - j.CamF + j.CamR * .22f); bigT -= dt;
            if (inT > 0 && (inT -= dt) <= 0) j.Hae(j.Malae(), 0, "병정봄");
            switch (k)
            {
                case K.Son: Deulgo(); break;
                case K.Wi: Orugi(); break;
                case K.Tte: Tteogi(); break;
                case K.Bat: b.wide = Mathf.MoveTowards(b.wide, .30f, dt * 5); b.lift = Mathf.MoveTowards(b.lift, .55f, dt * 3); b.keu = Mathf.MoveTowards(b.keu, 1, dt * 3); if (t > .24f && t - dt <= .24f) { ju.b.Ttwio(1.75f); ju.Pyo("heh", 1.1f); if (ju.na) ju.Eol(2); } if (t > .58f) { K_(K.Gam); var q = ju; ju.Jit("병정 감기", (m, dt) => Gamneun(q, m, dt), .16f); j.Snd("rustle", ju.P, .3f, 1.2f); } break;
                case K.Gam: { float u = Mathf.Clamp01(t / .56f); b.lift = Mathf.MoveTowards(b.lift, 0, dt * 5); b.wide = Mathf.MoveTowards(b.wide, 0, dt * 4); b.flat = 0; int w0 = (int)b.gam; b.gam = Mathf.Max(b.gam, Mathf.Lerp(0, 8, (u - .1f) / .8f)); if ((int)b.gam != w0) j.Snd(Gamgi, ju.P, .5f, 1 + .05f * w0); if (u >= 1) Deunda(ju); break; }
                case K.Badak: Badake(); break;
                case K.Jup: if (t > .34f && t - dt <= .34f) { ju = jupga; j.Snd("rustle", b.p, .3f, 1.3f); } if (t > .60f) { K_(K.Gam); ju = jupga; b.gam = 0; var q = ju; ju.Jit("병정 감기", (m, dt) => Gamneun(q, m, dt), .16f); } break;
            }
            Aedeul();
        }
        void Deunda(Ae e) { ju = e; K_(K.Son); b.gam = 8; b.lift = b.wide = b.flat = 0; b.keu = 1; hwi.Clear(); e.u = Mathf.Clamp(e.u, .1f, .6f); e.Jit("병정 들기", (m, d) => Deul(e, m, d), .18f, true); wait = e.na ? 0 : R(.35f, .6f); if (!e.na) { e.Yaw(na.P + j.CamF * -.4f); e.u = .35f; } }
        float wait, uv;
        // 들고 있음. 위로 휙이면 던짐. 살살 끝까지 올려도 조금은 나감
        void Deulgo()
        {
            float h = 0; if (ju == na) { bool hw = hwi.Step(j.gan, dt, Vector2.up, 58); uv = Mathf.Lerp(uv, j.gan.y / dt, Ex(20, dt)); if (hw) { h = Mathf.Lerp(4.2f, 9, hwi.him); hside = j.CamR * (hwi.jjok.x * 1.1f); go_ = .10f; pend = h; na.haem_(this); } else if (pend <= 0 && na.u > 1.06f && uv > .25f && t > .15f) { pend = 3.6f; hside = Vector3.zero; go_ = .10f; na.haem_(this); } }
            else
            {
                // 딴 애 차례. 내 쪽으로 던져 줌
                wait -= dt; if (wait > 0) return; float x = -wait; ju.u = x < .34f ? Mathf.Lerp(.35f, -.02f, S(x / .34f)) : x < .52f ? -.02f : Mathf.Lerp(-.02f, 1.05f, Mathf.Pow(Mathf.Clamp01((x - .52f) / .13f), 1.6f)); if (x > .22f && x - dt <= .22f) j.Hae(ju, 0, "병정던짐"); if (x >= .64f) { var d = na.P - ju.P; d.y = 0; float hh = R(4.4f, 6.4f); aeNa = d; Deonjida(ju, hh, d * .10f); wdb = Vector3.ClampMagnitude(d / Mathf.Max(1.5f, (hh - 1.4f) / 1.25f), .55f); } return;
            }
            if (pend > 0) { go_ -= dt; na.u = Mathf.Min(1.10f, na.u + dt * 13); if (na.u >= .97f || go_ <= 0) { h = pend; pend = 0; Deonjida(na, h, hside); } }
        }
        float pend, go_; Vector3 hside, aeNa;
        // 저마다 올려다보는 모양. 덕배는 손가락질, 지혜랑 현우는 손차양, 동수는 입 벌리고 뒤로 젖힘. 나는 받을 준비
        void Olryeo(Ae e)
        {
            if (e.na) { e.Jit("병정 보기", (m, dt) => Bogi(e, m, dt), .26f); return; } int n = e.Beon, side = e.T.InverseTransformPoint(na.P + j.CamR * .01f).x >= 0 ? 0 : 1; e.Jit("병정 올려다봄", (q, dt) =>
            {
                float x = q.Sec + e.seed, k = S(q.Sec / .3f), w = Mathf.Sin(x * 2.1f); q.Eong(.018f * w, -.010f, .012f); q.Deung(n == 3 ? -11 : -5, 0, 2 * w); q.Gogae(-22, 0, 0); q.Bal(0, .045f, 0, n == 3 ? .07f : .03f, 0, 13); q.Bal(1, .045f, 0, -.04f, 0, 15);
                if (n == 0) { var d = e.T.InverseTransformPoint(b.p); int i = side; float sg = Sd(i); d = (d - new Vector3(.112f * sg, .87f, 0)).normalized; d.x = Mathf.Max(d.x * sg, .30f) * sg; d = Vector3.Slerp(new Vector3(.4f * sg, -.8f, .4f), d.normalized, k); q.Pal(i, d + new Vector3(.05f * sg, .03f * w, 0), d); e.Heori(1 - i); } else if (n == 3) e.Meorison(w); else if (n == 1) e.Moeum(w); else q.Pal2(.46f + .04f * w, -1, -.12f, .34f, -1, .28f);
            }, .22f);
        }
        void Orugi()
        {
            b.v.y -= 9.8f * dt; b.v.x *= 1 - .5f * dt; b.v.z *= 1 - .5f * dt; Naagi(b.v * dt); b.keu = Mathf.MoveTowards(b.keu, 1.45f, dt * 1.2f); b.gam = Mathf.Max(0, b.gam - dt * 5); b.root.SetPositionAndRotation(b.p, b.rot = Quaternion.AngleAxis(520 * dt, new Vector3(1, .3f, spin).normalized) * b.rot); apex = Mathf.Max(apex, b.p.y - floor); if (b.v.y < .9f || k == K.Tte) Pyeojim(); Kam();
        }
        void Pyeojim()
        {
            K_(K.Tte); b.gam = 0; b.wd = Vector3.zero; sway = R(0, 6.28f); j.Snd(Pak, b.p, 1f, 1.05f); j.Thud(0, .010f); Ch.Spray(b.p + Vector3.up * .2f, Vector3.up * .3f, 1.1f, 9, .016f, .5f, new Color(.97f, .96f, .92f, 1), true); foreach (var z in ae) if (!z.na) z.Pyo("a", 1.2f); int ch = 1 + (int)(apex / 2.6f); if (apex > choego + .4f && throws > 1) j.Hae(j.Malae(), 0, "병정더높이", ch); else if (apex > 6.2f) j.Hae(j.Malae(), 0, "병정높음", ch); else if (apex < 4.6f && throws > 2) j.Hae(j.Malae(), 0, "병정낮음"); choego = Mathf.Max(choego, apex); jjo.Clear();
            // 받으러 뛰는 애. 하나나 둘
            var l = new List<Ae>(); foreach (var z in ae) if (!z.na) l.Add(z); if (l.Count == 0) return; int n = throws % 3 == 0 ? 2 : 1; for (int i = 0; i < n && l.Count > 0; i++) { int q = i == 0 ? (throws * 2 + 1) % l.Count : Random.Range(0, l.Count); var g = l[q]; l.RemoveAt(q); var o2 = Random.insideUnitCircle * .16f; jjo.Add((g, R(.35f, .95f) + i * .4f, new Vector3(o2.x, 0, o2.y))); }
        }
        // 부딪히는 것. 천장, 지붕, 벽
        void Naagi(Vector3 s)
        {
            if (s.sqrMagnitude > 0 && Matmap.Raycast(b.p, s, out var h, s.magnitude + .03f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore) && !h.collider.GetComponentInParent<FolkAnim>())
            {
                if (h.normal.y < -.5f) { j.Snd("tok", b.p, .5f, 1.3f); b.v = new Vector3(b.v.x * .3f, -.2f, b.v.z * .3f); if (k == K.Wi) K_(K.Tte); } else if (h.normal.y > .5f) { if (k == K.Tte && b.v.y < 0) { b.p = h.point; ground = h.point.y; if (ground > floor + 1.6f) { b.v = Vector3.ProjectOnPlane(na.P - b.p, Vector3.up).normalized * .9f + Vector3.up * .1f; b.p += Vector3.up * .05f; b.wd = b.v; } else Tteoreojyeo(); return; } } else { b.v = Vector3.Reflect(b.v, h.normal) * .3f; b.wd = -b.wd; } s = Vector3.zero;
            }
            b.p += s; if (b.p.y < floor + .01f && k == K.Tte) { b.p.y = floor; ground = floor; Tteoreojyeo(); }
        }
        void Tteogi()
        {
            b.lift = Mathf.MoveTowards(b.lift, 1, dt * 7); b.wide = t < .16f ? Mathf.Lerp(.05f, 1.22f, S(t / .16f)) : 1 + .22f * Mathf.Exp(-(t - .16f) * 7) * Mathf.Cos((t - .16f) * 22) + .035f * Mathf.Sin(t * 6.4f); float pim = Mathf.Clamp01(t / .22f);
            // 바람. 가끔 확 불어서 옆으로 쓸려 감
            gustIn -= dt; if (gustIn < 0 && gustT <= 0 && b.p.y - floor > 2.2f && !gakd) { gakd = apex < 6.6f || dul; dul = true; gustIn = 1.9f; gustT = 1.15f; var g = na.P + (na.P - b.p) * .2f - b.p; float s = Mathf.Abs(Vector3.Dot(b.p - home, j.CamR)) > .8f ? -Mathf.Sign(Vector3.Dot(b.p - home, j.CamR)) : Mathf.Sign(R(-1f, 1f)); gd = (j.CamR * s + j.CamF * R(-.15f, .20f)).normalized * R(1.15f, 1.65f); j.Snd("gust", b.p, .8f, .8f); j.Snd("flap", b.p, .5f, 1.2f); for (int i = 0; i < 3; i++) Ch.Spray(na.P - gd * (1.4f + i * .5f) + Vector3.up * (.15f + .2f * i), gd * 2.6f + Vector3.up * .3f, .8f, 7, .035f, 1.0f, new Color(.80f, .70f, .52f, .5f), false); if (jjo.Count > 0) j.Hae(jjo[0].e, 0, "병정바람"); }
            gustT -= dt; gust = Mathf.MoveTowards(gust, gustT > 0 ? 1 : 0, dt * 2.6f); var want = wdb + gd * gust; { float zf = Vector3.Dot(b.p - home, j.CamF), xr = Vector3.Dot(b.p - home, j.CamR); if (zf < -.45f) want += j.CamF * Mathf.Min(.9f, -.45f - zf) * 1.6f; if (zf > 1.1f) want -= j.CamF * .5f; if (xr < -1.4f) want += j.CamR * Mathf.Min(2.4f, (-1.4f - xr) * 4); if (xr > 1.9f) want -= j.CamR * Mathf.Min(2.4f, (xr - 1.9f) * 4); } b.wd = Vector3.Lerp(b.wd, want, Ex(2.6f, dt)); b.v = new Vector3(Mathf.Lerp(b.v.x, b.wd.x, Ex(2.6f, dt)), Mathf.Lerp(b.v.y, -1.25f - .18f * Mathf.Sin(t * 1.7f), Ex(5 * pim, dt)), Mathf.Lerp(b.v.z, b.wd.z, Ex(2.6f, dt))); Naagi(b.v * dt); if (k != K.Tte) return;
            sway += dt * 2.7f; float am = 13 + 9 * gust; var tilt = Quaternion.FromToRotation(Vector3.up, (Vector3.up + new Vector3(b.v.x, 0, b.v.z) * .16f).normalized); b.Tteun(tilt * Quaternion.Euler(am * Mathf.Sin(sway), t * 34 * spin, am * .8f * Mathf.Cos(sway * .83f)), 1); b.Geuneul(floor); Kam();
            // 받기. 손이 닿은 애가 임자. 내 손이 아주 조금 더 길음
            Ae who = null; float best = 9; foreach (var o in ae) { if (t < .4f) break; float y = b.p.y - o.P.y, f = o.Far(b.p), ny = o.na ? 1.42f : 1.32f, nf = o.na ? .46f : .34f; if (y > ny || y < .35f || f > nf || o.na == false && !son.Contains(o)) continue; f -= o.na ? .16f : 0; if (f < best) { best = f; who = o; } } if (who != null) Bada(who);
        }
        Vector3 gd; Vector3 home => na.home; float choego; int ieo_;
        void Bada(Ae e)
        {
            ju = e; at0 = e.T.InverseTransformPoint(b.p + Vector3.up * .05f); at0 = new Vector3(Mathf.Clamp(at0.x, -.2f, .2f), Mathf.Clamp(at0.y, .5f, 1.30f), Mathf.Clamp(at0.z, .02f, .32f)); e.gada = null; e.b.gal = Vector3.zero; K_(K.Bat); b.veil.localScale = Vector3.zero; e.Jit("병정 받음", (m, dt) => Badeum(e, m, dt), .09f); j.Snd("tok", b.p, .55f, 1.4f); j.Snd("rustle", b.p, .55f, 1.15f); if (e.na) { got++; ieo_++; j.Thud(.055f, .022f); } else ieo_ = 0; if (e.na) { } else e.Eol(2);
            foreach (var o in ae) { if (o == e) continue; o.gada = null; o.Pyo(null); if (e.na && !o.na) { bool jj = jjo.Exists(x => x.e == o) && o.Far(b.p) < 2; o.Eol(jj ? 4 : 2); if (jj) o.Po("병정 놓침", () => o.m.Simuruk(o.seed, .3f)); else if (R(0, 1) < .55f) o.Po("병정 손뼉", () => o.m.Baksu(o.seed)); else Gugyeong(o); } else { if (o.na && !e.na) o.Pyo("eo", .9f); Gugyeong(o); } } if (e.na) { var r = Jjochadeon(); var o3 = j.Malae(r); if (ieo_ >= 2) j.Mal(o3, 1, (ieo_ < 11 ? new[] { "두", "세", "네", "다섯", "여섯", "일곱", "여덟", "아홉", "열" }[ieo_ - 2] : ieo_.ToString()) + " 번!"); else if (r != null) j.Hae(r, 0, "병정뺏김"); else j.Mal(na, 0, "잡았다!"); } else j.Hae(e, 0, "병정잡음"); j.last = $"병정 {throws}번 던짐, {got}번 받음, {apex:0.0}미터";
        }
        Ae Jjochadeon() { foreach (var x in jjo) if (x.e.Far(na.P) < 1.3f) return x.e; return null; }
        void Tteoreojyeo() { K_(K.Badak); ieo_ = 0; b.p.y = ground; b.veil.localScale = Vector3.zero; q0 = b.rot; b.v = Vector3.zero; j.Snd("tok", b.p, .45f, 1.5f); j.Snd("rustle", b.p, .35f, 1.0f); foreach (var o in ae) { o.Eol(0); if (jjo.Exists(x => x.e == o)) o.Pyo("eo", .7f); o.gada = null; } if (jjo.Count > 0) j.Hae(jjo[0].e, 0, "병정놓침"); j.last = $"병정 {throws}번 던짐, {got}번 받음, {apex:0.0}미터"; }
        void Badake()
        {
            float u = S(t / .32f); b.flat = u; b.lift = 1; b.keu = Mathf.MoveTowards(b.keu, 1.1f, dt); b.root.SetPositionAndRotation(b.p + Vector3.up * (.012f + .04f * Mathf.Sin(Mathf.Clamp01(t / .25f) * Mathf.PI)), Quaternion.Slerp(q0, Quaternion.Euler(78, q0.eulerAngles.y, 0), u)); if (t < .7f) Kam(); else j.KamKkeut(); foreach (var o in ae) o.bora = b.p;
            // 가까이 간 애가 주움. 내가 안 가면 딴 애가 감
            if (t > 1.5f && jupga == null) { jupga = Gakkaun(null, b.p); if (jupga != null) { jupga.v = 1.9f; jupga.gada = b.p; jupga.meot = .36f; } } foreach (var o in ae) if (t > .3f && (o.na || o == jupga) && o.Far(b.p) < (o.na ? .56f + Mathf.Max(0, t - 4) * .6f : .42f)) { jupga = o; o.gada = null; o.b.gal = Vector3.zero; o.Yaw(b.p); K_(K.Jup); o.Jit("병정 줍기", (m, dt) => Jupgi(o, m, dt), .14f); foreach (var z in ae) if (z != o) Gugyeong(z); return; }
        }
        Ae Gakkaun(Ae not, Vector3? p = null) { Ae o = null; float f = 99; foreach (var e in ae) { if (e.na || e == not) continue; float d = p is Vector3 q ? e.Far(q) : R(0, 1f); if (d < f) { f = d; o = e; } } return o; }

        // ── 구경하는 애들 ── 던지기 전에는 병정이나 나를 보고, 던지면 다 올려다봄
        void Gugyeong(Ae e) { if (e.na) e.Jit("병정 구경", (m, dt) => Bogi(e, m, dt), .25f); else e.Seo("병정 구경"); }
        void Aedeul()
        {
            foreach (var e in ae)
            {
                if (k is K.Wi or K.Tte) e.bora = b.p + Vector3.up * .1f; else if (ju != null && ju != e) e.bora = ju.na && k == K.Son && ju.u > .6f ? b.p : ju.m.Head; else if (ju == e) e.bora = k == K.Son ? e.u < .22f ? e.P + e.T.forward * 1.4f + Vector3.up * 4.2f : b.Gaun + Vector3.up * .1f : k == K.Gam ? e.P + e.T.forward * 1.0f + Vector3.up * .82f : b.Gaun; if (e.na) continue; if (ju != e && !jjo.Exists(x => x.e == e)) e.Bikyeo();
                if (k == K.Son && ju == na && e.gada == null && e.Far(e.home) > .5f && t > .5f) { e.v = 1.5f; e.meot = .1f; e.gada = e.home; } if ((k == K.Son && t > .25f || k == K.Gam && t > .3f) && ju != e && e.gada == null && e.jit is not "병정 구경") { Gugyeong(e); e.Eol(0); } if (ju != e && e.gada == null) e.Yaw(k is K.Wi or K.Tte ? e.P - j.CamF * .8f + (b.p - e.P) * .35f : ju != null ? ju.P - j.CamF * .55f : b.p);
            }
            if (k != K.Tte) return; for (int i = 0; i < jjo.Count; i++) { var (e, late, off) = jjo[i]; if (t < late) continue; if (!son.Contains(e)) { son.Add(e); e.Pyo("a", 9); { var z = e; z.Jit("병정 쫓기", (m, dt) => Bogi(z, m, dt), .2f); } j.Hae(e, 0, "병정쫓기"); } var c = Tteol(); float sd = Vector3.Dot(e.P - na.P, j.CamR) >= 0 ? 1 : -1; var p = c + off + j.CamF * .14f; { var g = c - na.P; g.y = 0; if (g.magnitude < .85f) p = na.P + j.CamR * (sd * .48f) + j.CamF * .15f; else { var w = p - na.P; if (Vector3.Dot(w, j.CamF) < .1f && Mathf.Abs(Vector3.Dot(w, j.CamR)) < .55f) p += j.CamR * (sd * .5f); } } if (e.Far(p) > .13f) { e.v = 2.45f; e.meot = .06f; e.gada = p; } else { e.gada = null; e.Yaw(e.P - j.CamF); } if (b.p.y - floor < 1.62f && e.Far(b.p) < .5f && !e.b.Tteo && b.p.y - floor > 1.30f && !hopped.Contains(e)) { hopped.Add(e); e.b.Ttwio(1.5f); } }
        }
        readonly HashSet<Ae> hopped = new HashSet<Ae>();

        // ── 카메라 ── 낮은 데서 올려다봄. 높이 갈수록 뒤로 빠지고, 가까이 내려오면 도로 다가옴
        void Kam()
        {
            float h = Mathf.Max(1.7f, b.p.y - floor + .55f), D = Mathf.Lerp(3.3f, 4.9f, Mathf.InverseLerp(2, 7.5f, h)); var f = j.CamF; var g = na.P; var q = new Vector3(b.p.x, floor, b.p.z); var mid = Vector3.Lerp(g, q, .42f); D += Mathf.Abs(Vector3.Dot(q - g, j.CamR)) * .35f; var c = j.Teulan(mid - f * D); c.y = floor + .62f; float dg = Vector3.Dot(g - c, f), dq = Mathf.Max(1.2f, Vector3.Dot(q - c, f)), a = Mathf.Atan2(-.62f + .02f, dg), z = Mathf.Atan2(h - .62f, dq), m = (a + z) / 2; float fov = Mathf.Clamp((z - a) * Mathf.Rad2Deg + 7, 36, 72); if ((z - a) * Mathf.Rad2Deg + 7 > 72) m = Mathf.Min(z - 32 * Mathf.Deg2Rad, 33 * Mathf.Deg2Rad); j.Kamera(c, c + (f * Mathf.Cos(m) + Vector3.up * Mathf.Sin(m)) * 5, fov, 1.15f);
        }

        public override void Late()
        {
            if (k is K.Son) Eonjgi(ju, Mathf.Clamp01(t * 6 + .2f)); else if (k is K.Bat or K.Gam) { ju.b.Sonba(0, out var c0, out _, out _); ju.b.Sonba(1, out var c1, out _, out _); var p = (c0 + c1) / 2 - Vector3.up * .045f; b.root.SetPositionAndRotation(Vector3.Lerp(b.root.position, p, k == K.Bat ? Mathf.Clamp01(t * 9) : 1), Quaternion.Slerp(b.root.rotation, Quaternion.LookRotation(-ju.T.forward), Ex(12, dt))); b.p = b.root.position; b.rot = b.root.rotation; } else if (k == K.Jup && ju != null) Eonjgi(ju, .5f);
            b.Geuri(); if (k == K.Son && t > .4f) j.KamKkeut(); if (k is K.Bat && t > .35f) j.KamKkeut();
        }

        // 시험 손. 무릎까지 내렸다가 휙. 떠내려오면 밑으로 뜀
        float mt, neut; int mk; float mv0; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go)
        {
            if (k == K.Son && ju == na) { mt += dt; if (mt < .35f) return; if (na.u > .06f && mk == 0) mv.y = -1.1f * dt; else { mk = 1; if (mt < 1.1f) return; if (mk == 1) mv0 = Mathf.Lerp(2.4f, 7.5f, Mathf.Clamp01(skill + R(-.2f, .2f))) * (throws % 3 == 1 ? .6f : 1); mk = 2; mv.y = mv0 * dt; } }
            else { mt = 0; mk = 0; }
            if (k == K.Wi) neut = R(0, 1) > skill + .45f ? 2.6f : 0; if (k == K.Tte && t > Mathf.Lerp(1.1f, .25f, skill) + neut) { var p = Tteol() - na.P; p.y = 0; if (p.magnitude > .12f) { p = Vector3.ClampMagnitude(p * 3, 1); go = new Vector2(Vector3.Dot(p, j.CamR), Vector3.Dot(p, j.CamF)); } } if (k == K.Badak && t > .5f) { var p = b.p - na.P; p.y = 0; p.Normalize(); go = new Vector2(Vector3.Dot(p, j.CamR), Vector3.Dot(p, j.CamF)); }
        }
    }
}
public static class JangDo { public static void haem_(this Jangnan.Ae e, Jangnan.Nol n) => n.haem = true; }
