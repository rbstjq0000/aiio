using System.Collections.Generic;
using UnityEngine;

// 콩알탄. 손을 들었다가 아래로 휙 내리치면 발밑에서 딱. 손이 간 쪽에 있는 애 발밑으로 감
// 애들은 나를 보다 말다 함. 보고 있으면 움츠려서 조금만 놀라고, 딴짓할 때 던지면 크게 놀람. 놀란 애는 와서 몇 개 집어 가서 내 발밑에도 던짐. 뛰어서 피할 수 있음
public partial class Jangnan
{
    public System.Action<Vector3> ttak; public System.Func<List<Transform>> gyeot; public System.Action<int> sseo; public System.Func<bool> mot; public bool botG;      // 터질 때마다, 옆에 있는 딴 사람들, 하나 쓸 때마다. 주머니에서 꺼냈을 때 Meok이 채움

    public class NolKong : Nol
    {
        class Al { public Transform g; public Vector3 p, v; public Ae who; public bool bal; }
        // 애 하나의 속. bo는 나를 보는 중, al은 가진 콩알, dan은 하는 짓(0 딴짓, 1 놀람, 2 던지려는 중, 3 남이 놀란 걸 보고 웃음)
        class Sok { public bool bo; public float boT, t, iT, up, next = 3; public int dan, al, nol, ieo; public Vector3 look, jari; public float hop; public bool jup; public Vector3 geo; }
        readonly List<Al> al = new List<Al>(); readonly Dictionary<Ae, Sok> sok = new Dictionary<Ae, Sok>(); readonly Hwi hwi = new Hwi(); Transform box, kong; float jip = 1, sinceT = 9, aim, myT, usT, floor; int all, keun, mine; readonly Dictionary<Ae, Transform> son = new Dictionary<Ae, Transform>();
        public override string Dan => myT > 0 ? "콩알맞음" : sinceT < .30f ? "콩알던짐" : "콩알들고"; public override bool Swim => al.Count == 0 && sinceT > .5f;
        Transform Kong() { var g = j.Mul("kong"); g.localScale = Vector3.one * 2.9f; return g; }
        public override void Sijak()
        {
            floor = na.P.y; box = j.Mul("kongb"); box.localScale = Vector3.one * 1.5f; kong = Kong(); na.u = .55f; na.Jit("콩알 들기", (q, d) => Deonjim(na, q, d), .3f); j.Snd("rustle", na.P, .3f, 1.6f); ga = na.P;
            foreach (var e in ae) { if (e.na) continue; var s = new Sok { boT = R(.4f, 1.4f), jari = Jari(e) }; sok[e] = s; e.v = 1.8f; e.meot = .08f; e.gada = s.jari; e.Eol(0); Ttan(e, s); }
        }
        // 애들이 둘러선 자리. 내가 딴 데로 가서 서면 다들 따라옴
        static readonly Vector2[] ja = { new Vector2(-1.12f, -.36f), new Vector2(1.14f, -.34f), new Vector2(1.98f, .46f), new Vector2(-1.98f, .50f) }; Vector3 ga; float gaT, dolT; Vector3 Jari(Ae e) => j.Teulan(ga + j.CamR * ja[e.Beon].x + j.CamF * ja[e.Beon].y);
        void Kam() { var c = Vector3.Lerp(ga, na.P, .55f); var p = j.Teulan(c - j.CamF * 4.75f); p.y = floor + 1.06f; j.Kamera(p, p + (j.CamF * 4.75f + Vector3.down * .10f), 33.5f, 2.4f); }
        public override void Kkeut() { foreach (var a in al) if (a.g) Destroy(a.g.gameObject); if (box) Destroy(box.gameObject); if (kong) Destroy(kong.gameObject); foreach (var g in son.Values) if (g) Destroy(g.gameObject); foreach (var e in ae) { e.bora = null; e.jit = ""; e.gada = null; e.Pyo(null); } }

        // ── 던지는 몸 ── u는 손 높이(0 아래로 다 내리침, 1 머리 옆으로 치켜듦). 나도 애들도 이걸로 던짐
        void Deonjim(Ae e, Ttwigi.TamJang q, float dt)
        {
            float u = Mathf.Clamp(e.u, -.06f, 1.06f), d = 1 - u, s = S(u), dp = e.dp.To(Mathf.Lerp(33, -9, s), 5, .42f, dt), dy = e.dy.To(Mathf.Lerp(-15, 20, s) + e.ux * 60, 4.6f, .45f, dt), ey = e.ey.To(Mathf.Lerp(-.105f, .004f, s), 5, .45f, dt);
            q.Eong(.012f, ey, Mathf.Lerp(.020f, -.020f, u)); q.Deung(dp, dy, Mathf.Lerp(-5, 6, u)); q.Gogae(-dp * .5f, -dy * .5f, 0); if (d > .55f) q.Kkachi(0, .045f, -.055f, .05f * S((d - .55f) / .4f), 14); else q.Bal(0, .045f, 0, -.055f, 0, 16, .35f); q.Bal(1, .045f, 0, .060f, 0, 10, .35f + .2f * d);
            float a = Mathf.Lerp(-55, 86, u) * Mathf.Deg2Rad; e.Son(0, new Vector3(.245f - .080f * d + e.ux * .5f, Mathf.Lerp(.46f, 1.165f, u) + q.Bak * .008f, -.030f + .210f * d + .130f * Mathf.Sin(Mathf.Clamp01(d) * Mathf.PI)), new Vector3(0, -Mathf.Cos(a), Mathf.Sin(a)), new Vector3(-.10f, Mathf.Sin(a), Mathf.Cos(a)), .62f, .008f, new Vector3(1, .1f - .3f * u, -.42f));
            e.Son(1, new Vector3(-.112f, .715f + .02f * u + q.Bak * .008f, .225f), new Vector3(.30f, .90f, -.15f), new Vector3(.38f, .15f, .92f), .30f, .012f, new Vector3(-.5f, -.85f, -.3f));
        }
        // ── 딴짓 ── 덕배는 발로 흙 파기, 지혜는 쪼그려 앉아 땅에 그림, 현우는 안경, 동수는 머리 뒤에 깍지
        void Ttan(Ae e, Sok s)
        {
            s.dan = 0; if (e.Beon > 1) { e.Seo("콩알 딴짓"); return; } e.Jit("콩알 딴짓", (q, dt) =>
            {
                float x = q.Sec + e.seed, k = S(q.Sec / .4f); if (e.Beon == 0) { float w = Mathf.Sin(x * 5.4f); q.Eong(-.028f * k, -.016f, 0); q.Deung(9, 4 * w, 3); q.Gogae(6, 0, 0); q.Bal(1, .030f, 0, .02f); q.Bal(0, .055f + .012f * w, .018f, .085f + .045f * w, 26, 18 + 14 * w, .35f); e.Heori(0); e.Heori(1); return; }
                float c = x * 2.6f; q.Eong(0, -.275f * k, -.035f * k); q.Deung(33 * k, 0, 0); q.Gogae(10 * k, 0, 0); for (int i = 0; i < 2; i++) q.Kkachi(i, .040f, i == 0 ? .015f : -.015f, .055f * k, 16); var g = e.T.InverseTransformPoint(new Vector3(e.P.x, floor, e.P.z)); if (k > .7f) { e.Son(0, new Vector3(.055f + .055f * Mathf.Sin(c), g.y + .045f, .285f + .040f * Mathf.Cos(c * 1.3f)), new Vector3(-.2f, -.6f, -.75f), new Vector3(0, -.92f, .35f), .5f, 0, new Vector3(.8f, .1f, -.3f)); e.Son(1, new Vector3(-.075f, .330f, .200f), new Vector3(0, -1, 0), new Vector3(.6f, 0, .8f), .1f, .02f, new Vector3(-.7f, -.4f, 0)); }
            }, .3f);
        }
        // ── 움츠림 ── 내가 손을 치켜든 걸 봤음. 지혜랑 동수는 귀를 막고, 덕배랑 현우는 손바닥을 내밈
        void Umcheu(Ae e) => e.Jit("콩알 움츠림", (q, dt) =>
        {
            float k = S(q.Sec / .13f), w = Mathf.Sin((q.Sec + e.seed) * 33) * .5f; var a = e.T.InverseTransformDirection((e.P - na.P).normalized); q.Eong(a.x * .050f * k, (-.055f + .003f * w) * k, a.z * .045f * k); q.Deung((10 - 14 * a.z) * k, 0, -a.x * 13 * k); q.Gogae(9 * k, 0, a.x * 8 * k); float dd = (q.Sec + e.seed * .3f) * 3.1f; for (int i = 0; i < 2; i++) { float up = Mathf.Max(0, Mathf.Sin((dd + i * .5f) * 6.2832f)); q.Bal(i, .030f, .095f * up * k, .025f * up * k, 22 * up * k, 11, .4f); }
            if (e.Beon is 1 or 3) Gwi(e, k); else for (int i = 0; i < 2; i++) { float s = Sd(i); e.Son(i, new Vector3(s * .125f, .900f + .02f * i, .250f + .006f * w), new Vector3(-s * .1f, .15f, 1), new Vector3(s * .10f, 1, -.05f), 0, 0, new Vector3(.8f * s, -.7f, 0)); q.Pyeo(i); }
        }, .10f);
        void Gwi(Ae e, float k) { var h = e.b.Turn(Jase.Head); for (int i = 0; i < 2; i++) { float s = Sd(i); e.SonW(i, e.b.Spot(Jase.Head, new Vector3(s * .172f, .085f, .005f)), h * new Vector3(-s, 0, 0), h * new Vector3(-s * .05f, .95f, -.30f), 0, .002f, new Vector3(s, -.15f, .35f)); } }
        // ── 깜짝 ── 팔다리를 내던지며 튀어 오름. 내려오면 가슴을 쓸어내림
        void Kkamjjak(Ae e, float him)
        {
            float al_ = 0; e.Jit("콩알 깜짝", (q, dt) =>
            {
                float x = q.Sec, a = al_ = Mathf.MoveTowards(al_, q.Tteo || x < .16f ? 1 : 0, dt / (q.Tteo || x < .16f ? .045f : .12f)), dn = q.Tteo ? 0 : Mathf.Exp(-Mathf.Pow((x - .62f) / .16f, 2)), w = Mathf.Sin(x * 40 + e.seed); q.Eong(0, -.030f - .055f * dn, -.01f); q.Deung(Mathf.Lerp(10, -13 * him, a), 0, 5 * w * a); q.Gogae(Mathf.Lerp(4, -15 * him, a), 0, 0);
                for (int i = 0; i < 2; i++) { float s = Sd(i), f = i == 0 ? 1 : -1; q.Bal(i, Mathf.Lerp(.050f, .115f * him, a), .085f * a * him, .085f * f * a, 34 * a, 14 + 16 * a, .30f + .5f * a); if (a > .05f) { q.Nwa(i); q.Pal(i, new Vector3(.82f * s, .50f + .10f * w * s, .05f * f), new Vector3((.42f + .16f * w) * s, .90f, .12f), 1); } else { e.Son(i, new Vector3(s * .036f, .775f - .030f * i, .168f + .016f * i), new Vector3(-s * .15f, 0, -1), new Vector3(-s, .55f, .10f), 0, .010f, new Vector3(.8f * s, -.6f, .05f)); q.Pyeo(i); } }
            }, .045f, true);
        }
        // ── 웃음 ── 놀란 애 쪽으로 손을 내밀고 배를 잡음
        void Utda(Ae e, Vector3 p) => e.Jit("콩알 웃음", (q, dt) =>
        {
            float x = q.Sec, k = S(x / .18f), b = Mathf.Abs(Mathf.Sin((x + e.seed) * 9.5f)); var a = e.T.InverseTransformDirection(p - e.P); a.y = 0; a = a.normalized; int i = a.x > 0 ? 0 : 1; float s = Sd(i); q.Eong(-a.x * .02f * k, (-.030f - .014f * b) * k, -.015f * k); q.Deung((9 + 7 * b) * k, a.x * 8 * k, 0); q.Gogae((-4 - 6 * b) * k, 0, a.x * 5 * k); q.Bal(0, .035f, 0, .02f); q.Bal(1, .035f, 0, -.02f);
            e.Son(i, new Vector3(s * .175f + a.x * .110f, .775f + .012f * b, .080f + Mathf.Max(0, a.z) * .19f), new Vector3(-s * .3f, .75f, .1f), new Vector3(a.x, .22f, Mathf.Max(.1f, a.z)), 0, .006f, new Vector3(.7f * s, -.7f, 0)); q.Pyeo(i); e.Son(1 - i, new Vector3(-s * .035f, .600f, .172f), new Vector3(0, .1f, -1), new Vector3(s, .12f, .05f), 0, .012f, new Vector3(-.85f * s, -.45f, -.1f)); q.Pyeo(1 - i);
        }, .12f, true);
        // ── 엉덩방아 ──
        void Eongbang(Ae e) => e.Jit("콩알 엉덩방아", (q, dt) =>
        {
            float x = q.Sec, k = S(x / .24f) * (1 - S((x - 1.30f) / .42f)), b = Mathf.Exp(-Mathf.Pow((x - .27f) / .05f, 2)); q.nul = -.05f * b; q.Eong(0, -.428f * k + .015f * b, -.150f * k); q.Deung(-17 * k + 8 * b, 0, 0); q.Gogae(12 * k, 0, 0); for (int i = 0; i < 2; i++) { float s = Sd(i); q.Bal(i, .055f + .050f * k, .02f * k, .195f * k, -30 * k, 14 + 14 * k, .4f); q.Pal(i, new Vector3(.46f * s, -.80f + 1.1f * (1 - k) * S(x / .1f) * (x < .4f ? 1 : 0), -.55f * k), new Vector3(.22f * s, -1, -.30f * k + .15f), 1); }
        }, .09f, true);

        // ── 터짐 ──
        void Teojim(Vector3 p, Vector3 n, Ae who)
        {
            Meok.Ttak(j, p, n, 1.35f); j.Snd(Meok.Crack, p, 1, R(.88f, 1.15f)); j.ttak?.Invoke(p); bool near = false; Ae big = null;
            foreach (var e in ae) { float d = e.Far(p); if (e.na) { if (who != na && d < .52f) Na_(p); continue; } if (e == who || d > .72f) continue; near = true; if (Nolla(e, sok[e], p, who)) big = e; }
            foreach (var e in ae)
            {
                if (e.na || e == who || e == big) continue; var s = sok[e]; if (s.dan is 1 or 2 || e.Far(p) > 3.2f) continue; if (big != null) { s.dan = 3; s.t = 0; s.bo = true; s.boT = R(1.5f, 2.3f); s.look = big.P; e.gada = null; e.Eol(2); s.iT = 1.4f; Utda(e, big.P); continue; }
                if (s.dan == 0 && !s.bo) { s.bo = true; s.boT = R(1.3f, 2.1f); if (e.jit == "콩알 딴짓" && e.Beon == 1) e.Seo("콩알 봄"); e.b.Kkuk(-.9f); e.Eol(3); s.iT = .5f; }
            }
            j.Thud(big != null ? .07f : near ? .035f : 0, big != null ? .024f : near ? .014f : .008f); if (who == na && near) { usT = big != null ? 1.5f : .8f; na.Pyo(null); na.Eol(2); }
        }
        bool Nolla(Ae e, Sok s, Vector3 p, Ae who)
        {
            bool bang = !s.bo && s.dan == 0; if (s.dan == 1 && s.t < 1.0f) s.ieo++; else s.ieo = 0; float v = bang ? 2.75f : s.ieo > 0 ? 2.1f : 1.65f; s.nol++; s.dan = 1; s.t = 0; s.bo = true; s.boT = R(2.0f, 3.2f); s.up = 0; if (who == na) mine++; e.Pyo(null); e.Eol(3); e.gada = null; e.u = .4f;
            if (bang && e.Beon == 3 && s.nol >= 2 && !s.jup) { s.jup = true; keun++; Eongbang(e); e.Pyo("aya", 1.3f); j.Hae(e, 1, "콩알엉덩방아"); return true; } if (e.b.Tteo) s.hop = 1.9f; else e.b.Ttwio(v); Kkamjjak(e, bang ? 1.15f : .75f); if (bang) keun++; var a = e.P - p; a.y = 0; e.b.Millim(a.normalized * (bang ? .9f : .5f));
            if (bang) j.Hae(e, 1, "콩알놀람"); else if (s.ieo > 1) j.Hae(e, 0, "콩알그만"); else j.Hae(e, 0, "콩알안놀람"); return bang;
        }
        // 내 발밑에서 터짐. 나도 펄쩍 뜀
        void Na_(Vector3 p) { myT = .62f; na.b.Ttwio(2.3f); Kkamjjak(na, 1.05f); na.Pyo("aya", .7f); na.Eol(3); jip = 0; hwi.Clear(); foreach (var e in ae) if (!e.na && sok[e].dan == 0) { e.Eol(2); sok[e].iT = 1.2f; } }

        void Nallim(Ae e, Vector3 to) { e.b.Sonba(0, out var c, out var z, out _); var p = c + z * .05f; float T = Mathf.Clamp(Vector3.Distance(p, to) / 10.5f, .07f, .22f); al.Add(new Al { g = Kong(), p = p, v = (to - p) / T + Vector3.up * 4.9f * T, who = e }); j.Snd("whoosh", p, .30f, 1.6f); }
        // 손이 간 쪽. 그쪽에 누가 있으면 그 애 발밑
        Vector3 Kkot(float slant, out Ae who)
        {
            float a = Mathf.Clamp(aim * 104 + slant * 30, -112, 112); var f = Quaternion.Euler(0, -a, 0) * -j.CamF; who = null; float best = 34; Vector3 to = na.P + f * 1.0f; void Bo(Transform q, Ae o) { var d = q.position - na.P; d.y = 0; float l = d.magnitude; if (l > 2.7f || l < .3f) return; float g = Vector3.Angle(d, f) + l * 2; if (g < best) { best = g; to2 = q.position - d / l * .24f; o2 = o; } }
            to2 = to; o2 = null; foreach (var e in ae) if (!e.na) Bo(e.T, e); if (j.gyeot != null) foreach (var q in j.gyeot()) Bo(q, null); who = o2; to = to2; to.y = floor; return to + new Vector3(R(-.05f, .05f), 0, R(-.05f, .05f));
        }
        Vector3 to2; Ae o2;

        public override void Haru()
        {
            gaT = na.b.gal == Vector3.zero ? gaT + dt : 0; if (gaT > .35f && na.Far(ga) > .45f) { ga = na.P; foreach (var x in sok) x.Value.jari = Jari(x.Key); } dolT -= dt; if (sok.Count > 0) Kam();
            sinceT += dt; float w = j.gan.y * j.Nopi(na.P + Vector3.up) / .705f; if (myT > 0) { myT -= dt; if (myT <= 0) { na.u = .5f; na.Pyo(null); na.Eol(0); na.Jit("콩알 들기", (q, d) => Deonjim(na, q, d), .16f); } } else na.u = Mathf.Clamp(na.u + w, -.08f, 1.08f); aim = Mathf.Clamp(aim + j.gan.x * 3.4f, -1, 1); na.ux = Mathf.Lerp(na.ux, aim * .10f, Ex(22, dt)); if (usT > 0 && (usT -= dt) <= 0) na.Eol(0);
            j.Geotda(2.4f, 0); if (na.b.gal == Vector3.zero) na.b.bo = j.Lens.transform.eulerAngles.y + 180 - aim * 52; na.bora = al.Count > 0 && al[0].who == na ? al[0].p : na.P + Quaternion.Euler(0, -aim * 100, 0) * -j.CamF * 1.6f + Vector3.up * .35f;
            // 손이 상자를 지나 올라오면 한 알 집음
            if (jip < 1 && myT <= 0) { bool was = jip > .5f; jip = sinceT > .10f && na.u > .36f || sinceT > .34f ? 1 : Mathf.Min(jip, .4f); if (!was && jip >= 1) j.Snd("tagak", na.P, .14f, 2.2f); } na.Pyo(myT > 0 ? "aya" : na.u > .80f && usT <= 0 ? "heh" : null, .2f);
            if (myT <= 0 && hwi.Step(j.gan, dt, Vector2.down, 64, 1.5f, 6.5f) && jip >= 1) { jip = 0; sinceT = 0; haem = true; all++; j.sseo?.Invoke(1); Nallim(na, Kkot(hwi.jjok.x, out _)); na.b.Kkuk(-.8f); } if (sinceT < .12f) na.u = Mathf.Max(-.06f, na.u - dt * 7);
            for (int i = al.Count - 1; i >= 0; i--) { var a = al[i]; a.v += Vector3.down * 9.8f * dt; var m = a.v * dt; bool hit = Physics.Raycast(a.p, m, out var h, m.magnitude + .01f, ~(1 << 2 | 1 << 4), QueryTriggerInteraction.Ignore); if (hit || a.p.y < floor - .05f) { Destroy(a.g.gameObject); al.RemoveAt(i); Teojim(hit ? h.point : new Vector3(a.p.x, floor, a.p.z), hit ? h.normal : Vector3.up, a.who); continue; } a.p += m; a.g.position = a.p; a.g.Rotate(700 * dt, 300 * dt, 0); }
            foreach (var e in ae) if (!e.na) Ae_(e, sok[e]); j.last = $"콩알탄 {all}알, 애들 놀람 {mine}번(크게 {keun}번)";
        }
        void Ae_(Ae e, Sok s)
        {
            s.t += dt; s.boT -= dt; if (s.iT > 0 && (s.iT -= dt) <= 0) e.Eol(0); if (s.hop > 0 && !e.b.Tteo) { e.b.Ttwio(s.hop); s.hop = 0; }
            if (s.dan == 1)
            {
                e.bora = na.m.Head; if (s.t < (e.jit == "콩알 엉덩방아" ? 1.85f : .95f)) return; e.Eol(0); s.dan = 0; e.Seo("콩알 봄"); s.iT = 0;
                // 두 번 놀란 애는 와서 몇 개 집어 감
                if (s.nol >= 2 && s.al == 0 && T > 5 && !Muneon()) { s.dan = 2; s.up = -1; s.t = 0; e.v = 2.5f; j.Hae(e, 0, "콩알달라"); return; } return;
            }
            if (s.dan == 2) { Deonjil(e, s); return; }
            if (s.dan == 3) { e.bora = s.look + Vector3.up * .9f; e.Yaw(e.P + (Vector3.Lerp(s.look, na.P, .4f) - e.P).normalized * .8f - j.CamF * .7f); if (s.t > 1.35f) { s.dan = 0; e.Eol(0); e.Seo("콩알 봄"); } return; }
            // 눈치챈 애는 내가 바짝 오면 물러남
            float nd = e.Far(na.P); if (s.bo && nd < .80f && e.gada == null) { var d = e.P - na.P; d.y = 0; d = Vector3.Slerp(d.normalized, (s.jari - e.P).normalized, .35f); e.v = 2.4f; e.gada = j.Teulan(e.P + d * .75f); if (e.jit != "콩알 봄") e.Seo("콩알 봄"); }
            // 나를 보다 말다 함
            if (s.boT < 0) { s.bo = !s.bo; s.boT = s.bo ? R(1.1f, 2.0f) : R(2.0f, 3.4f); if (!s.bo) s.look = e.P + Quaternion.Euler(0, R(-70f, 70f), 0) * (e.Beon == 0 ? -j.CamF : (e.P - na.P).normalized) * 2 + Vector3.up * (e.Beon switch { 0 => .1f, 1 => .0f, 2 => 2.6f, _ => 1.6f }); if (s.bo) { if (e.jit == "콩알 딴짓") e.Seo("콩알 봄"); } else Ttan(e, s); }
            bool gub = s.bo && na.u > .72f && myT <= 0 && e.Far(na.P) < 2.4f; if (gub && e.gada == null) Umcheu(e); else if (e.jit == "콩알 움츠림" && !gub) e.Seo("콩알 봄", .25f);
            e.bora = s.bo ? na.m.Head : e.Beon == 1 ? e.P + e.T.forward * .32f : s.look; if (e.gada == null) { e.Yaw(e.P + (na.P - e.P).normalized * (e.Beon == 1 && !s.bo ? .4f : .8f) - j.CamF * .7f); if (e.Far(s.jari) > .45f && s.t > .9f && na.Far(s.jari) > .85f) { e.v = 1.6f; e.gada = s.jari; } } if (s.al > 0 && (s.next -= dt) < 0 && dolT <= 0 && !Deon()) { s.dan = 2; s.up = 0; s.t = 0; }
        }
        bool Muneon() { foreach (var x in sok.Values) if (x.dan == 2 && x.up < 0) return true; return false; } bool Deon() { foreach (var x in sok.Values) if (x.dan == 2) return true; return false; }
        // 콩알을 집으러 왔다가, 제자리에서 손을 치켜들고(이때 피하면 됨) 내 발밑에 던짐
        void Deonjil(Ae e, Sok s)
        {
            e.bora = na.m.Head; if (s.up < 0)
            {
                var d = e.P - na.P; d.y = 0; var side = na.P + (Vector3.Dot(d, j.CamR) >= 0 ? 1 : -1) * j.CamR * .50f + j.CamF * .20f; if (e.Far(side) > .16f) { e.gada = side; e.meot = .10f; s.t = 0; if (e.jit != "콩알 옴") e.Seo("콩알 옴"); return; } e.gada = null; e.Yaw(na.P);
                if (e.jit != "콩알 집음") { e.Jit("콩알 집음", (q, dt2) => { float k = S(q.Sec / .16f) * (1 - S((q.Sec - .34f) / .2f)); q.Eong(0, -.02f, .03f * k); q.Deung(12 * k, 0, 0); q.Bal(0, .04f, 0, .02f); q.Bal(1, .04f, 0, -.02f); na.b.Sonba(1, out var c, out _, out var n); e.SonW(0, Vector3.Lerp(e.L(.15f, .66f, .14f), c + Vector3.up * .055f, k), Vector3.down, (c - e.P).normalized, .5f * k, .01f); }, .14f); } if (s.t > .24f && s.t - dt <= .24f) { j.Snd("rustle", e.P, .35f, 1.5f); na.b.Kkuk(-.5f); s.al = 2; if (!son.ContainsKey(e)) son[e] = Kong(); } if (s.t > .55f) { s.dan = 0; s.t = 0; s.next = R(.7f, 1.2f); e.Seo("콩알 봄"); e.v = 2.6f; e.gada = s.jari; s.bo = true; s.boT = 9; } return;
            }
            // 치켜들고 .45초에 자리를 정함. .8초에 내리치니 그 사이에 비키거나 먼저 던지면 됨
            e.gada = null; e.Yaw(na.P); if (e.jit != "콩알 던짐") { e.u = .4f; e.ux = 0; s.geo = default; e.Pyo("heh", .8f); e.Jit("콩알 던짐", (q, d) => Deonjim(e, q, d), .14f); } float x = s.t; e.u = x < .765f ? Mathf.Lerp(.4f, 1.02f, S(x / .28f)) + .02f * Mathf.Sin(x * 21) : Mathf.Lerp(1.02f, -.05f, (x - .765f) / .085f); if (x >= .45f && s.geo == default) s.geo = new Vector3(na.P.x, floor, na.P.z) + (e.P - na.P).normalized * .16f;
            if (x >= .80f && s.up == 0) { s.up = 1; s.al--; Nallim(e, s.geo); } if (x > 1.2f) { s.dan = 0; s.next = R(1.4f, 2.6f); dolT = 1.1f; s.t = 0; s.boT = R(.8f, 1.6f); e.Seo("콩알 봄"); if (s.al == 0) Bin(e, s); }
        }
        void Bin(Ae e, Sok s) { s.nol = 0; if (son.TryGetValue(e, out var g)) { Destroy(g.gameObject); son.Remove(e); } }

        public override void Late()
        {
            na.b.Sonba(1, out var c, out _, out var n); var up = (n * .55f + na.T.forward * .85f).normalized; box.SetPositionAndRotation(c + n * .016f, Quaternion.LookRotation(Vector3.ProjectOnPlane(Vector3.down, up).normalized, up)); na.b.Sonba(0, out var c0, out var z0, out var n0); kong.gameObject.SetActive(jip >= 1 && myT <= 0); kong.position = c0 + z0 * .048f + n0 * .014f; foreach (var x in son) { x.Key.b.Sonba(0, out var a, out var b, out var d); x.Value.position = a + b * .048f + d * .014f; x.Value.gameObject.SetActive(sok[x.Key].up <= 0 || sok[x.Key].t > 1.1f); }
        }

        // 시험 손. 솜씨만큼은 딴 데 보는 애를 기다리고, 아니면 보고 있어도 던짐
        float mt, mw, mx; int mk; Ae mo; bool mg; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go)
        {
            mt += dt; if (myT > 0) { mt = 0; mk = 0; return; } foreach (var x in sok) if (x.Value.dan == 2 && x.Value.up == 0 && x.Value.t > Mathf.Lerp(1.1f, .42f, skill)) { go = new Vector2(Vector3.Dot(na.P - x.Key.P, j.CamR) > 0 ? 1 : -1, 0); return; } var ho = na.home - na.P; ho.y = 0; if (ho.magnitude > .45f && mk != 2) go = new Vector2(Vector3.Dot(ho, j.CamR), Vector3.Dot(ho, j.CamF)).normalized;
            if (mk == 0) { mo = null; float b = 9; foreach (var x in sok) { float s = (x.Value.bo ? 2 : 0) + R(0, 1); if (x.Value.dan is 0 or 3 && s < b) { b = s; mo = x.Key; } } mk = 1; mt = 0; mw = R(.10f, .45f); mg = R(0, 1) < skill; if (sok.Count == 0) { var l = j.gyeot?.Invoke(); var v = l != null && l.Count > 0 ? l[Random.Range(0, l.Count)].position - na.P : Vector3.zero; v.y = 0; mx = v.magnitude > .1f ? Mathf.Clamp(-Vector3.SignedAngle(-j.CamF, v, Vector3.up) / 104, -1, 1) : R(-.7f, .7f); } } if (mo == null && sok.Count > 0) { mk = 0; return; }
            float w = mx; if (mo != null) { var d = mo.P - na.P; w = Mathf.Clamp(-Vector3.SignedAngle(-j.CamF, new Vector3(d.x, 0, d.z), Vector3.up) / 104, -1, 1); } if (mk == 1) { mv.x = Mathf.Clamp((w - aim) / 3.4f, -1.4f * dt, 1.4f * dt); bool bo = mo != null && (sok[mo].bo || sok[mo].dan != 0), joeun = !mg || !bo; if (na.u < (joeun ? .92f : .55f)) mv.y = 1.5f * dt; else if (Mathf.Abs(w - aim) < .1f && mt > .3f + mw && joeun) { mk = 2; mt = 0; } else if (mt > 2.6f) mk = 0; } else { mv.y = -Mathf.Lerp(2.6f, 5.5f, skill) * dt; if (mt > .13f) { mk = 0; mt = 0; } }
        }
    }
}
