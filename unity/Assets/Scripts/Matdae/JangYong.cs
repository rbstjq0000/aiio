using System.Collections.Generic;
using UnityEngine;

// 무지개 용수철. 마우스 좌우가 곧 두 손의 높이 차이. 고리가 다 넘어간 다음에 뒤집으면 활이 점점 커지고, 넘어가는 중에 뒤집으면 가운데서 출렁이다 엉킴
// 잘 이어지면 애들이 홀린 것처럼 같이 흔들고 박자에 손뼉. 조금 있으면 지혜가 한쪽 끝을 잡아서 둘이 오르락내리락, 활이 사람만 해짐
public partial class Jangnan
{
    public class NolYong : Nol
    {
        const int N = Yongsu.N; Yongsu y; AudioSource gi_; float gi = -.7f, gi0, s, v, jal, hu, eong, eongT, arc, dul, dulT, wasT, pal; int jjok = -1, beon, yeon, best, gori, eongN; float cheot = 1; int chin; Ae jjak; bool jina; int jinaK; float jinaT; Vector3 A, B, A0; Chul mu0, mu1; float floor; readonly Dictionary<Ae, Chul[]> hon = new Dictionary<Ae, Chul[]>(); Vector3 ga; float gaT;
        public override string Dan => eongT > 0 ? "용수철엉킴" : chin == 3 ? "용수철둘이" : chin > 0 ? "용수철받기" : "용수철혼자"; public override bool Swim => eongT <= 0;
        static readonly Vector2[] ja = { new Vector2(-1.02f, .26f), new Vector2(1.04f, .28f), new Vector2(.66f, 1.10f), new Vector2(-.62f, 1.12f) }; Vector3 Jari(Ae e) => j.Teulan(ga + j.CamR * (ja[e.Beon].x + (chin == 3 && e != jjak ? e.Beon == 2 ? 1.34f : .10f : 0)) + j.CamF * ja[e.Beon].y); float Do => jjok > 0 ? s : 1 - s;

        public override void Sijak()
        {
            floor = na.P.y; ga = na.P; foreach (var e in ae) if (!e.na) hon[e] = new Chul[3]; y = new Yongsu(null, 1.6f, sotgu() ? 4.2f : 2.6f); gi_ = new GameObject("용수철 소리").AddComponent<AudioSource>(); gi_.clip = Yongsu.Rat; gi_.loop = true; gi_.spatialBlend = 0; gi_.volume = 0; na.Jit("용수철 들기", Mom, .3f); j.Snd("tagak", na.P, .3f, 1.6f); foreach (var e in ae) { if (e.na) continue; e.v = 1.8f; e.meot = .10f; e.gada = Jari(e); e.Eol(0); Hollim(e); }
        }
        public override void Kkeut() { if (y != null && y.go) Destroy(y.go); if (gi_) Destroy(gi_.gameObject); foreach (var e in ae) { e.bora = null; e.jit = ""; e.gada = null; e.Pyo(null); } }

        // ── 몸 ── 높은 손 쪽으로 어깨가 들리고 낮은 손 쪽으로 엉덩이가 감. 고리가 닿는 손은 무게로 살짝 처짐
        void Mom(Ttwigi.TamJang q, float dt)
        {
            var e = na; float g = Mathf.Clamp(gi, -1, 1), d = dul, big = Mathf.Lerp(.055f, .115f, arc), ex = e.ex.To(-g * .062f * (1 - d), 3.6f, .42f, dt), dr = e.dr.To(g * 15 * (1 - d * .6f), 3.4f, .40f, dt), dp = e.dp.To(Mathf.Lerp(7, 7 - g * 11, d), 3.2f, .45f, dt), ey = e.ey.To(Mathf.Lerp(-.022f, -.055f + g * .085f, d) - (eongT > 0 ? .03f : 0), 3.8f, .45f, dt);
            q.Eong(ex, ey, 0); q.Deung(dp, e.dy.To(g * -7 * (1 - d), 3, .5f, dt), dr); q.Gogae(-dp * .3f + 3, 0, -dr * .75f); float up = Mathf.Max(0, ey) * 460; q.Bal(0, .052f, 0, .015f, up + Mathf.Max(0, g) * 20 * (1 - d), 13, .4f); q.Bal(1, .052f, 0, -.015f, up + Mathf.Max(0, -g) * 20 * (1 - d), 13, .4f);
            float w = Mathf.Lerp(.150f, .235f, arc), h = .605f - .085f * arc, sh = eongT > 0 ? .020f * Mathf.Sin(eongT * 46) : 0; if (eongT > 0) w = .105f;
            for (int i = 0; i < 2; i++)
            {
                float sd = Sd(i), hi = i == 0 ? g : -g; var at = new Vector3(sd * w + ex * .7f, h + hi * (.085f + big) - (i == 0 ? mu0.x : mu1.x) + ey * .6f + q.Bak * .005f + sh * sd, .235f - .03f * arc); var p = e.T.TransformPoint(at); if (d > 0) p = Vector3.Lerp(p, Kkeut_(e, 1, g) + j.CamF * (.036f * sd), S(d)); var fw = Vector3.Slerp(e.T.TransformDirection(-sd * .50f, .05f, .86f), (j.CamR * .8f - j.CamF * .3f + Vector3.up * .1f).normalized, S(d)); e.SonW(i, p, (Vector3.up + e.T.TransformDirection(-sd * .12f, 0, -.05f)).normalized, fw, .10f, .006f, new Vector3(sd * .75f, -.7f, -.25f)); q.Pyeo(i);
            }
        }
        // 둘이 할 때 제 쪽 끝. ap은 상대가 있는 쪽(1 화면 오른쪽), g는 1이면 높이 듦
        Vector3 Kkeut_(Ae e, float ap, float g) => e.P + j.CamR * (ap * .275f) - j.CamF * .10f + Vector3.up * (.640f + g * .205f);
        // 같이 잡은 애
        void Jjak(Ttwigi.TamJang q, float dt)
        {
            var e = jjak; float g = -Mathf.Clamp(gi, -1, 1) * dul, ey = e.ey.To(-.055f + g * .085f, 3.4f, .42f, dt), dp = e.dp.To(8 - g * 11, 3, .45f, dt); q.Eong(0, ey, 0); q.Deung(dp, 0, 0); q.Gogae(-dp * .3f, 0, 0); float up = Mathf.Max(0, ey) * 460; q.Bal(0, .05f, 0, .015f, up, 13, .4f); q.Bal(1, .05f, 0, -.015f, up, 13, .4f); for (int i = 0; i < 2; i++) { float sd = Sd(i); var p = Kkeut_(e, -1, g) - j.CamF * (.036f * sd); if (chin == 2) p = Vector3.Lerp(e.T.TransformPoint(sd * .10f, .62f, .26f), A0 + j.CamR * .03f - j.CamF * (.03f * sd), S(q.Sec / .25f) * (1 - dul)); else if (dul < 1) p = Vector3.Lerp(A0 + j.CamR * .03f - j.CamF * (.03f * sd), p, S(dul)); e.SonW(i, p, Vector3.up, (-j.CamR * .8f - j.CamF * .3f + Vector3.up * .1f).normalized, .10f, .006f, new Vector3(sd * .75f, -.7f, -.25f)); q.Pyeo(i); }
        }
        // 구경하는 애. 활이 커질수록 고리를 따라 몸이 흔들리고, 더 커지면 넘어갈 때마다 손뼉
        void Hollim(Ae e) => e.Jit("용수철 구경", (q, dt) =>
        {
            var h = hon[e]; float lag = 2.1f + .5f * e.Beon, x = h[0].To((s - .5f) * 2 * S(jal * 1.7f), lag, .5f, dt), am = S(jal * 1.5f), t = q.Sec + e.seed; var a = e.T.InverseTransformDirection(j.CamR); q.Eong(a.x * x * .085f, -.016f - .018f * Mathf.Abs(x) * am, 0); q.Deung(5 + 1.2f * Mathf.Sin(t * 2.2f), 0, -a.x * x * 15); q.Gogae(0, 0, -a.x * x * 9); q.Bal(0, .05f, 0, .02f, Mathf.Max(0, -a.x * x) * 16, 12, .3f); q.Bal(1, .05f, 0, -.02f, Mathf.Max(0, a.x * x) * 16, 12, .3f);
            float c = h[1].To(jal > .52f && eongT <= 0 ? 1 : 0, 2.4f, .7f, dt); if (c > .02f) { float o = S(Mathf.Clamp01((1 - Do) * 1.5f)); for (int i = 0; i < 2; i++) { float sd = Sd(i); var up = new Vector3(sd * (.012f + .105f * o), .770f + .02f * o, .225f); e.Son(i, Vector3.Lerp(new Vector3(sd * .155f, .50f, .07f), up, S(c)), new Vector3(-sd, .02f, .05f), new Vector3(-sd * .08f, .75f, .65f), .05f, .003f, new Vector3(sd * .8f, -.6f, 0)); q.Pyeo(i); } } else if (e.Beon == 0) { e.Heori(0); e.Heori(1); } else if (e.Beon == 1) q.Dwitjim(); else if (e.Beon == 3) { var hd = q.Turn(Jase.Head); for (int i = 0; i < 2; i++) { float sd = Sd(i); e.SonW(i, q.Spot(Jase.Head, new Vector3(sd * .052f, .050f, -.165f)), hd * new Vector3(sd * .15f, 0, 1), hd * new Vector3(-sd, .35f, .1f), 0, .004f, new Vector3(sd, .25f, .30f)); } } else { b0(q); }
        }, .3f);
        static void b0(Ttwigi.TamJang q) { q.Nwa(); q.Pal2(.14f, -1, .04f, .06f, -1, .22f); }

        public override void Haru()
        {
            gaT = na.b.gal == Vector3.zero ? gaT + dt : 0; if (gaT > .5f && na.Far(ga) > .6f && chin == 0) { ga = na.P; foreach (var e in ae) if (!e.na) { e.v = 1.6f; e.gada = Jari(e); } }
            { var c = na.P + j.CamR * (.62f * S(dul)); float D = Mathf.Lerp(sotgu() ? 2.95f : 2.6f, 3.35f, S(dul)); if (sotgu()) { var p = j.Teulan(c - j.CamF * D); p.y = floor + Mathf.Lerp(.90f, .94f, dul); j.Kamera(p, p + j.CamF * D, 34, 2.0f); } }
            // 손. 마우스 좌우가 그대로 기울기
            gi0 = gi; gi = Mathf.Clamp(gi + j.gan.x / .155f, -1.05f, 1.05f); j.Geotda(chin > 0 ? 0 : 1.5f, 0); if (na.b.gal == Vector3.zero) na.b.bo = j.Lens.transform.eulerAngles.y + 180 - 44 * S(dul); if (chin > 0) na.b.gal = Vector3.zero;
            if (eongT > 0) { eongT -= dt; y.tangle = Mathf.MoveTowards(y.tangle, eongT > .25f ? .8f : 0, dt * (eongT > .25f ? 6 : 4)); s = Mathf.Lerp(s, .5f, Ex(6, dt)); v = 0; jal = Mathf.Max(0, jal - dt); if ((int)(eongT * 9) != (int)((eongT + dt) * 9)) j.Snd("tagak", na.P, .22f, R(1.3f, 1.9f)); if (eongT <= 0) { y.tangle = 0; na.Pyo(null); na.Eol(0); eong = 0; jjok = gi > 0 ? 1 : -1; cheot = hu = pal = 0; } }
            else Neom();
            arc = Mathf.Lerp(arc, jal, Ex(3.5f, dt)); mu0.To(0, 5, .3f, dt); mu1.To(0, 5, .3f, dt); float fl = Mathf.Abs(v); gi_.volume = Mathf.Lerp(gi_.volume, Mathf.Clamp01(fl * .085f), Ex(22, dt)); gi_.pitch = .85f + .10f * Mathf.Min(4, fl) + .12f * jal; if (gi_.volume > .003f && !gi_.isPlaying) gi_.Play(); na.bora = Vector3.Lerp(B, A, s) + Vector3.up * (.12f + .25f * arc); if (eongT <= 0) na.Pyo(jal > .60f ? null : yeon > 1 ? "jip" : null, .2f);
            Chingu(); foreach (var e in ae) if (!e.na && e != jjak && !(jina && e.Beon == 0)) { e.bora = Vector3.Lerp(B, A, s) + Vector3.up * .15f; if (e.gada == null) { e.Yaw(e.P + (Vector3.Lerp(B, A, .5f) - e.P).normalized * .8f - j.CamF * .55f); if (e.Far(Jari(e)) > .40f) { e.v = 1.5f; e.gada = Jari(e); } } e.Bikyeo(.6f); } j.last = $"용수철 {beon}번 넘김, 이어서 {best}번, 엉킴 {eongN}번";
        }
        bool sotgu() => hon.Count > 0;
        // 고리가 넘어감
        void Neom()
        {
            pal += dt; float g = Mathf.Abs(gi) < .10f ? 0 : gi, G = Mathf.Lerp(9.5f, 6.4f, jal); v += (g * G - v * 1.1f) * dt; float o = s; s += v * dt; if (s >= 1) { s = 1; v = v > .8f ? -v * .06f : 0; } if (s <= 0) { s = 0; v = v < -.8f ? -v * .06f : 0; } int k = (int)(s * 17); if (k != gori) { gori = k; j.Snd("ting", na.P, .035f + .05f * jal, 1.15f + .05f * (jjok > 0 ? k : 17 - k)); }
            int nj = gi > .22f ? 1 : gi < -.22f ? -1 : jjok; if (nj != jjok)
            {
                // 뒤집음. 다 넘어갔나, 얼마나 있다 뒤집었나
                float d = Do; if (d > .90f && d - cheot > .5f) { beon++; float late = Mathf.Max(0, hu); if (late < .34f) { yeon++; jal = Mathf.Min(1, jal + (yeon < 3 ? .10f : .15f) * (1 - late)); } else { yeon = 1; jal *= late > .8f ? .45f : .75f; } best = Mathf.Max(best, yeon); if (beon >= 2) haem = true; eong *= .5f; }
                else if (d > .18f && d < .90f) { yeon = 0; eong += (1 - d) * (1.0f + jal * .5f); jal = Mathf.Max(0, jal - (1 - d) * .5f); if (eong > 1.05f) { Eongkim(); return; } }
                else if (pal < .30f) { yeon = 0; eong += .26f; jal = Mathf.Max(0, jal - .12f); if (eong > 1.05f) { Eongkim(); return; } }      // 고리가 가기도 전에 도로 뒤집음. 파르르 흔들면 엉킴. 안 떠난 것은 넘긴 걸로 안 셈
                else if (d > .90f) eong *= .5f;      // 넘긴 건 아니어도 가만히 기다려 줬으면 가라앉음
                jjok = nj; hu = 0; pal = 0; cheot = Do;
            }
            if (Do > .97f) { if (hu == 0) { ref var m = ref (jjok > 0 ? ref mu1 : ref mu0); m.v += .50f + .3f * jal; j.Snd("tagak", na.P, .13f + .12f * jal, jjok > 0 ? 1.5f : 1.3f); if (jal > .52f && sotgu()) { j.Snd("clap", na.P + j.CamF, .16f + .16f * jal, 1.1f); foreach (var e in ae) if (!e.na && e != jjak) e.b.Kkuk(-.35f); } if (jal > .72f && beon % 3 == 0) j.Hae(j.Malae(jjak), 0, "용수철잘됨"); if (jal > .6f) na.Eol(2); } hu += dt; if (hu > .9f) { jal = Mathf.Max(0, jal - dt * .5f); if (hu > 1.2f) { yeon = 0; na.Eol(0); } } } eong = Mathf.Max(0, eong - dt * .30f);
        }
        void Eongkim()
        {
            eongN++; eongT = 1.05f; yeon = 0; jal *= .25f; eong = 0; j.Thud(.05f, .010f); j.Snd("tagak", na.P, .7f, .8f); na.Eol(0); na.Pyo("him", 1.1f); na.b.Kkuk(-1); var w = j.Malae(jjak); j.Hae(w, 1, "용수철엉킴"); foreach (var e in ae) if (!e.na) { e.Eol(e == w ? 3 : 2); }
        }

        // ── 같이 잡기 ── 지혜가 와서 한쪽 끝을 받고 폴짝폴짝 물러남. 활이 커지면 덕배가 밑으로 지나감
        float geoT, T0; void Chingu()
        {
            if (!sotgu()) return; if (chin == 0) { dul = Mathf.MoveTowards(dul, 0, dt * 4); if (T - T0 > 9.5f && jal > .30f || T - T0 > 12.5f) { foreach (var e in ae) if (e.Beon == 1 && !e.na) jjak = e; if (jjak == null) return; chin = 1; dulT = 0; jjak.v = 2.0f; jjak.meot = .08f; j.Hae(jjak, 1, "용수철잡기"); jjak.Eol(2); } return; }
            geoT = j.geot.sqrMagnitude > .2f ? geoT + dt : 0; if (geoT > .22f) { chin = 0; T0 = T; geoT = 0; jina = false; j.Snd("tagak", na.P, .35f, 1.2f); foreach (var e in ae) if (!e.na) { e.jit = ""; e.gada = Jari(e); } Hollim(jjak); return; }      // 걸어가면 잡고 있던 애가 놓음
            dulT += dt; var h = jjak; h.bora = chin < 3 ? A : Vector3.Lerp(B, A, .6f) + Vector3.up * .3f; if (chin == 1) { var p = na.P + j.CamR * .66f - j.CamF * .02f; if (h.Far(p) > .12f) { if (h.gada == null || dulT > .3f) h.gada = p; if (dulT > 3) chin = 2; return; } h.gada = null; h.Yaw(h.P - j.CamR * .75f - j.CamF * .65f); if (s > .85f && dulT > .4f || dulT > 2.2f) { chin = 2; dulT = 0; h.Jit("용수철 받기", Jjak, .15f); } return; }
            h.Yaw(h.P - j.CamR * .75f - j.CamF * .65f); if (chin == 2) { if (dulT > .30f) { dul = Mathf.MoveTowards(dul, 1, dt / .75f); if (dul > 0 && !h.b.Tteo && h.Far(na.P) < 1.18f && dulT - wasT > .30f) { wasT = dulT; h.b.Ttwio(1.35f); h.b.Millim(j.CamR * 1.9f); j.Snd("tok", h.P, .2f, .9f); } if (dul >= 1 && (h.Far(na.P) >= 1.18f || dulT > 2.4f)) { chin = 3; dulT = 0; foreach (var e in ae) if (!e.na && e != h) { e.v = 1.7f; e.gada = Jari(e); } } } return; }
            if (!jina && dulT > 3.2f && jal > .50f) { foreach (var e in ae) if (e.Beon == 0 && !e.na) { jina = true; jinaK = 0; jinaT = 0; e.v = 2.4f; e.gada = Ga() + j.CamF * 1.0f; e.meot = .14f; e.jit = ""; e.Seo("용수철 지나갈"); } }
            if (jina && jinaK < 4) foreach (var e in ae) if (e.Beon == 0 && !e.na)
            {
                jinaT += dt; e.bora = Ga() - j.CamF * 2; float z = Vector3.Dot(e.P - Ga(), j.CamF); if (jinaK == 0 && e.gada == null) { e.Yaw(Ga() - j.CamF * 2); if (jinaT > .4f && Do > .3f) { jinaK = 1; jinaT = 0; e.v = 2.7f; e.gada = Ga() - j.CamF * .72f; e.Eol(2); j.Hae(e, 1, "용수철지나감"); e.Jit("용수철 밑으로", (q, d2) => { float zz = Vector3.Dot(e.P - Ga(), j.CamF), k = 1 - S((Mathf.Abs(zz) - .35f) / .35f); q.Eong(0, -.10f * k, 0); q.Deung(8 + 40 * k, 0, 0); q.Gogae(-16 * k, 0, 0); for (int i = 0; i < 2; i++) { float sd = Sd(i); if (k > .1f) e.Son(i, new Vector3(sd * .11f, .90f, .20f), new Vector3(0, -1, .1f), new Vector3(-sd * .6f, .3f, .8f), .1f, 0, new Vector3(sd, -.2f, 0)); else q.Nwa(i); } }, .12f); } }
                else if (jinaK == 1 && e.gada == null) { jinaK = 2; e.v = 2.2f; e.gada = na.P - j.CamR * .95f - j.CamF * .35f; e.Seo("용수철 지나감", .2f); } else if (jinaK == 2 && e.gada == null) { jinaK = 4; jina = false; dulT = -7; e.jit = ""; e.gada = Jari(e); Hollim(e); }
            }
        }
        Vector3 Ga() => (na.P + (jjak != null ? jjak.P : na.P)) / 2;

        // ── 용수철 그리기 ──
        public override void Late()
        {
            na.b.Sonba(0, out var r, out _, out var nr); na.b.Sonba(1, out var l, out _, out var nl); r += nr * .016f; l += nl * .016f; A0 = l; B = Vector3.Lerp(r, (r + l) / 2, S(dul)); A = l; if (jjak != null && chin >= 2) { jjak.b.Sonba(0, out var c0, out _, out var m0); jjak.b.Sonba(1, out var c1, out _, out var m1); A = Vector3.Lerp(l, (c0 + c1) / 2 + (m0 + m1) * .008f, S(Mathf.Clamp01(dul * 3))); }
            float span = (A - B).magnitude, c = Mathf.Lerp(Mathf.Lerp(11, 17, arc), 23, S(dul)), k = N - 3 - c, fl = Mathf.Abs(v), bend = Mathf.Lerp(.045f + .24f * span + .17f * arc, .24f + .58f * arc, S(dul)) + Mathf.Min(.05f, fl * .012f); if (eongT > 0) bend *= .6f; var ax = (A - B).normalized; ax.y = 0; float g = Mathf.Lerp(.30f, .42f, dul); var side = Vector3.Cross(ax, Vector3.up).normalized; if (Vector3.Dot(side, j.CamF) > 0) side = -side; y.Pose(A, (Vector3.up - ax * g).normalized, 1.5f + k * s, B, (Vector3.up + ax * g).normalized, 1.5f + k * (1 - s), side, bend, false);
        }

        // 시험 손. 고리가 다 넘어간 걸 보고 뒤집음. 솜씨가 나쁘면 자꾸 일찍 뒤집음
        float md, mn = .1f; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go)
        {
            if (md == 0) md = 1; if (eongT > 0) { return; } if (jjok == (int)md && (Do > .97f && hu > mn || Do > .35f && Do < .8f && mn < 0)) { md = -md; mn = R(0, 1) > .35f + skill * .7f ? -1 : R(.02f, .12f + .25f * (1 - skill)); } mv = new Vector2(Mathf.Clamp(md * .98f - gi, -1, 1) * Mathf.Min(1, dt * 26) * .155f, 0);
        }
    }
}
