using System.Collections.Generic;
using UnityEngine;

// 딱딱이. 손이 위아래로 간 만큼 고리가 가고, 줄에 달린 공 둘은 진짜 진자로 돎. 까딱이면 아래에서 딱딱, 고른 박자가 이어지면 점점 벌어져 위에서도 딱
// 박자가 흐트러지면 공이 힘을 잃고, 높이 돌다 흐트러지면 손등에 맞음(아야). 짧게 마구 흔들면 줄이 꼬여서 돌돌 풀릴 때까지 기다림
// 애들은 소리에 맞춰 고개를 까딱이고, 오래 시끄러우면 현우가 귀를 막고, 덕배는 손을 넣었다가 맞음
public partial class Jangnan
{
    // ── 공 둘 ── 고리에서 줄이 나오는 데가 (0,0)인 판 위에서만 셈. 화면이랑 뗌
    public class Ttakgong
    {
        public const float L = .163f, R = .017f, A = .0035f, G = 9.81f; public readonly Vector2[] p = new Vector2[2], v = new Vector2[2]; public Vector2 son = new Vector2(0, .048f); public float hr = .035f;      // son은 쥔 손 한가운데, hr은 손 굵기
        public float jang, him, heung, eo, tang, twist, phi, phiV, vy, vx, ip; float y, sw, lu = 9, pi = .5f, swi, wiT, swiK, tv, sx, k0; bool up; public int arae, wi, yeon; public float ttak, sonM; public bool ttakWi, ttakYeop, eongkim; public Vector2 sonAt; readonly System.Random rn = new System.Random(38); float Rn(float a, float b) => a + (float)rn.NextDouble() * (b - a);
        public Ttakgong() => Dasi(); void Dasi() { for (int i = 0; i < 2; i++) { p[i] = new Vector2(Sg(i) * R, -Mathf.Sqrt(L * L - (R - A) * (R - A))); v[i] = Vector2.zero; } } static float Sg(int i) => i == 0 ? -1 : 1;
        // ny는 손 높이, nx는 손이 옆으로 가는 빠르기. ttak은 이번 장에 부딪힌 세기, sonM은 손에 맞은 세기
        public void Step(float ny, float nx, float dt) { ttak = sonM = 0; ttakWi = ttakYeop = eongkim = false; int n = Mathf.Clamp(Mathf.CeilToInt(dt / .001f), 1, 60); float h = dt / n, y0 = k0; k0 = ny; for (int i = 1; i <= n; i++) One(Mathf.Lerp(y0, ny, (float)i / n), nx, h); }
        void One(float ty, float nx, float h)
        {
            float o = vy, ox = vx, a = 1 - Mathf.Exp(-h / .010f), ny = y + (ty - y) * (1 - Mathf.Exp(-h / .012f)); sw += ((ny - y) / h - sw) * a; vy = Mathf.Clamp(sw, -1.6f, 1.6f); y = ny; sx += (nx - sx) * a; vx = Mathf.Clamp(sx, -1.2f, 1.2f); float ay = Mathf.Clamp((vy - o) / h, -45, 45), ax = Mathf.Clamp((vx - ox) / h, -20, 20); him += (Mathf.Min(Mathf.Abs(vy), 1) - him) * (1 - Mathf.Exp(-h / .22f)); lu += h;
            // 박자. 손이 올라가기 시작할 때마다 앞 간격이랑 견줌
            if (vy > .09f && !up)
            {
                up = true; float g = lu; lu = 0; if (g > 1.1f) jang *= .6f; else { float q = g / pi; bool ok = q > .78f && q < 1.28f && g > .2f && g < .78f; jang = ok ? Mathf.Min(1, jang + .17f) : Mathf.Max(0, jang - .34f); if (g < .23f && him > .25f) eo += .42f; pi += (g - pi) * .6f; if (!ok && heung > .35f) Heut(); } heung = jang > .55f ? Mathf.Min(1, heung + .075f) : Mathf.Max(0, heung - .18f);
            }
            if (vy < -.05f) up = false; if (lu > .9f) { jang = Mathf.Max(0, jang - h * .8f); heung = Mathf.Max(0, heung - h * .5f); } eo = Mathf.Max(0, eo - h * .17f + h * .8f * Mathf.Max(0, Mathf.Abs(vx) - .35f) * (1 - jang)); if ((swiK -= h) > 0) eo = Mathf.Min(eo, .2f);
            if (tang > 0) { Kkoim(ay, ax, h); return; }
            swi += h; wiT += h; if (wiT > 1.2f) yeon = 0; float jan = Mathf.Clamp01((swi - .50f) / .30f), ge = G + (.45f + .95f * heung) * (1 - .9f * jan) * ay, t0 = Gak(0), t1 = Gak(1), m = (W(0, t0) + W(1, t1)) / 2 * (1 - Mathf.Exp(-(4 + 5 * jang) * h));
            if (t1 < .4f && t0 > -.4f && vy > .09f && Mathf.Abs(v[1].x - v[0].x) < .22f && p[1].x - p[0].x < 2 * R + .002f) { float q = .10f + .55f * Mathf.Min(him, .7f); v[0].x = -q * Rn(.9f, 1.1f); v[1].x = q * Rn(.9f, 1.1f); }      // 쉬고 있던 공은 손이 올라가면 벌어짐
            for (int i = 0; i < 2; i++)
            {
                float t = i == 0 ? t0 : t1, c = Mathf.Cos(t), s = Mathf.Sin(t); v[i].x -= m * c + ax * h * .7f; v[i].y -= m * s; float en = v[i].sqrMagnitude / 2 / G / L + 1 - c, k = c > 0 ? 1 - Mathf.Clamp01((en - .3f) / .6f) : 0; v[i].y -= Mathf.Lerp(ge, Mathf.Max(ge, 2.5f), k) * h; v[i] *= Mathf.Exp(-(.35f + 2.5f * jan) * h); if (v[i].magnitude > 4.6f) v[i] = v[i].normalized * 4.6f; p[i] += v[i] * h;
                // 줄. 팽팽하면 더 못 나가고, 힘이 없으면 느슨해져서 툭 떨어짐
                var b = new Vector2(Sg(i) * A, 0); var d = p[i] - b; float l = d.magnitude; if (l > L) { d /= l; p[i] = b + d * L; float r = Vector2.Dot(v[i], d); if (r > 0) v[i] -= r * d; }
                d = p[i] - son; l = d.magnitude; if (l < hr + R) { d = l > .001f ? d / l : Vector2.up; p[i] = son + d * (hr + R); float r = Vector2.Dot(v[i], d); if (r < 0) { if (-r > sonM) { sonM = -r; sonAt = p[i] - d * R; } v[i] -= 1.3f * r * d; } }
            }
            var e = p[1] - p[0]; float ll = e.magnitude; if (e.x < R && p[0].y * p[1].y > 0 && Mathf.Abs(p[0].y + p[1].y) > .08f) { e = Vector2.right; ll = R + p[1].x - p[0].x; }      // 느슨한 공이 짝을 넘어가서 줄이 엇갈리는 것 막음
            if (ll < 2 * R)
            {
                e = ll > .0005f ? e / ll : Vector2.right; float x = (2 * R - ll) / 2; p[0] -= e * x; p[1] += e * x; float r = Vector2.Dot(v[1] - v[0], e); if (r < 0)
                {
                    float my = (p[0].y + p[1].y) / 2, u = r < -.2f ? -r * .93f : 0; if (my < -.13f && him > .05f && r < -.12f) u = Mathf.Max(u, 2 * (.42f * Mathf.Min(1, him * 5) + .35f * Mathf.Min(him, .6f)));
                    if (my < -.12f) u += (.5f + 3.6f * heung) * jang * him * Mathf.Max(.7f, Mathf.Min(1, vy / .15f + .4f)); if (my > .05f) u += 1.2f * heung * him; u = (-r + u) / 2; v[0] -= e * u; v[1] += e * u;
                    if (r < -.3f) { swi = 0; ttak = Mathf.Max(ttak, -r); ttakWi = my > .05f; ttakYeop = my <= .05f && my > -.09f; if (ttakWi) { wi++; yeon++; wiT = 0; } else if (!ttakYeop) arae++; else eo += .25f; }
                }
            }
            if (Mathf.Abs(t0 + t1) > 1.5f) eo += h * 1.2f; if (lu > .1f && him < .1f) yeon = 0; if (eo > 1) { eongkim = true; tang = 1.5f; eo = 0; phi = Mathf.Clamp((t0 + t1) / 2, -.6f, .6f); phiV = m * 20; twist = 17 * (rn.NextDouble() < .5 ? -1 : 1); jang = heung = 0; yeon = 0; }
        }
        // 높이 돌던 중에 박자가 깨짐. 한쪽 공이 힘을 잃고 손으로 떨어짐
        void Heut() { heung *= .4f; yeon = 0; int i = rn.Next(2); if (p[i].y > -.02f) v[i] *= .35f; else v[i] *= .7f; }
        // 꼬인 채 한 덩이로 흔들리면서 돌돌 풀림
        void Kkoim(float ay, float ax, float h) { tang -= h; phiV -= ((G + ay * .5f) / .15f * Mathf.Sin(phi) + ax / .15f * Mathf.Cos(phi) + phiV * 1.6f) * h; phi += phiV * h; float w = Mathf.Sign(twist) * (3 + 14 * Mathf.Clamp01(1.5f - tang)); twist = Mathf.Abs(twist) < Mathf.Abs(w * h) ? 0 : twist - w * h; if (tang <= 0) { swiK = 2.5f; Dasi(); float c = Mathf.Cos(phi), s = Mathf.Sin(phi); for (int i = 0; i < 2; i++) { p[i] = new Vector2(p[i].x * c - p[i].y * s, p[i].x * s + p[i].y * c); v[i] = new Vector2(c, s) * (phiV * .15f); } } }
        public float Gak(int i) => Mathf.Atan2(p[i].x - Sg(i) * A, -p[i].y); float W(int i, float t) => v[i].x * Mathf.Cos(t) + v[i].y * Mathf.Sin(t);
        public void Teong(int i, Vector2 d) { v[i] = d * .5f; jang *= .4f; heung *= .3f; yeon = 0; }      // 딴 애 손에 맞음
        public void Himppaegi() { jang = heung = 0; yeon = 0; }
    }

    public class NolTtak : Nol
    {
        class Sok { public int dan; public float t, next, gil; public Vector3 jari; public Chul go; public bool gwi, bi; }
        readonly Dictionary<Ae, Sok> sok = new Dictionary<Ae, Sok>(); readonly Transform[] gong = new Transform[2]; readonly LineRenderer[] jul = new LineRenderer[2]; readonly Vector3[] was = new Vector3[2], wiD = new Vector3[2]; readonly Vector3[] pt = new Vector3[JN]; const int JN = 14; Transform mul, sonjabi; Ttakgong g; float hx, hy, vx, heun, gaT, floor, aya, ayaS = -9, geotT, kkoT, gwiT, utT, pulT = 9, sik, dT = 7, ttakT; int son, best, eongN; bool wiHaen, orae; Vector3 ga, A; Chul mok, neo; AudioClip[] so; bool kam = true;
        static readonly Vector2[] ja = { new Vector2(-.86f, .42f), new Vector2(.68f, .44f), new Vector2(.36f, 1.12f), new Vector2(-.52f, 1.14f) }; Vector3 Jari(Ae e) => j.Teulan(ga + j.CamR * ja[e.Beon].x + j.CamF * ja[e.Beon].y); bool Sotgu => sok.Count > 0;
        public override string Dan => aya > 0 ? "딱딱이맞음" : g != null && g.tang > 0 ? "딱딱이꼬임" : g != null && g.yeon > 1 ? "딱딱이위아래" : "딱딱이아래"; public override bool Swim => aya <= 0 && (g == null || g.tang <= 0);

        // 단단한 플라스틱 공. 짧고 높게 딱
        static AudioClip So(int k) => Sfx.New("딱딱이 딱" + k, .11f, (x, r) => { float f = 1 + .035f * k, n = (float)r.NextDouble() * 2 - 1; return (Mathf.Sin(x * 6.2832f * 2140 * f) * .34f * Mathf.Exp(-x * 88) + Mathf.Sin(x * 6.2832f * 3710 * f) * .30f * Mathf.Exp(-x * 125) + Mathf.Sin(x * 6.2832f * 5930 * f) * .14f * Mathf.Exp(-x * 190) + Mathf.Sin(x * 6.2832f * 760) * .16f * Mathf.Exp(-x * 150) + n * .34f * Mathf.Exp(-x * 720)) * Mathf.Clamp01(x * 6000); });

        public override void Sijak()
        {
            floor = na.P.y; ga = na.P; g = new Ttakgong(); so = new[] { So(0), So(1), So(2) }; mul = new GameObject("딱딱이").transform; sonjabi = j.Mul("tkh", mul); var m = St.Plain(new Color32(238, 234, 222, 255), .3f); for (int i = 0; i < 2; i++) { gong[i] = j.Mul(i == 0 ? "tkb0" : "tkb1", mul); var l = jul[i] = new GameObject("줄").AddComponent<LineRenderer>(); l.transform.SetParent(mul, false); l.sharedMaterial = m; l.widthMultiplier = .0019f; l.positionCount = JN; l.numCornerVertices = 2; wiD[i] = Vector3.up; }
            na.Jit("딱딱이", Mom, .3f); j.Snd(so[0], na.P, .10f, .9f); foreach (var e in ae) { if (e.na) continue; sok[e] = new Sok { jari = Jari(e), next = R(.5f, 1.5f) }; e.v = 1.8f; e.meot = .10f; e.gada = Jari(e); e.Eol(0); Bogi(e); }
        }
        public override void Kkeut() { if (mul) Destroy(mul.gameObject); j.KamKkeut(); foreach (var e in ae) { e.bora = null; e.jit = ""; e.gada = null; e.Pyo(null); e.Eol(0); } }

        // ── 내 몸 ── 팔꿈치를 옆구리에 두고 아래팔이 까딱. 손목은 조금 늦게 따라 꺾임. 신이 나면 무릎이랑 고개도 같이
        void Mom(Ttwigi.TamJang q, float dt)
        {
            var e = na; float k = S(aya / .12f) * S((1.0f - aya) / .15f), jn = g.jang, he = g.heung, w = q.Sec; float ey = e.ey.To(-.016f - hy * (.10f + .40f * jn) - .02f * he, 4.2f, .5f, dt), ex = e.ex.To(-.012f - hx * .12f, 2.4f, .6f, dt), dp = e.dp.To(4 - hy * 26 * jn + 7 * k, 3.4f, .5f, dt), dy = e.dy.To(6 + hx * 40, 2.6f, .6f, dt), nod = mok.To(0, 4.4f, .38f, dt); q.Eong(ex, Mathf.Min(ey, .004f), 0); q.Deung(dp, dy, -1.5f + ex * 40); q.Gogae(2 + nod - dp * .3f, -dy * .4f + 5, 2 * Mathf.Sin(w * 1.1f)); q.Bal(0, .042f, 0, .016f, 0, 13, .35f); q.Bal(1, .042f, 0, -.016f, Mathf.Max(0, ey + .02f) * 300 * he, 13, .35f);
            // 오른손. 손등이 위, 손가락이 앞
            float fl = neo.To(-g.vy * .34f + hy * 1.1f, 7, .55f, dt); var at = new Vector3(.196f + hx + heun, .712f + hy + q.Bak * .006f, .232f); var na_ = new Vector3(-.10f, -1, .12f); var so_ = new Vector3(-.10f, Mathf.Clamp(fl, -.42f, .42f) - .06f, 1);
            if (k > 0) { float s = Mathf.Sin(aya * 44); at = Vector3.Lerp(at, new Vector3(.070f, .715f + .010f * s, .212f), k); so_ = Vector3.Lerp(so_, new Vector3(-.30f + .12f * s, -.05f + .30f * s, 1), k); }
            e.Son(0, at, na_.normalized, so_.normalized, .90f, .006f, new Vector3(.62f, -.80f, -.25f));
            // 왼손. 맞으면 오른쪽 손목을 감싸고, 아니면 허리에. 신나면 주먹 쥐고 같이 까딱
            pulT = k > .3f ? 0 : pulT + dt;      // 감싼 손을 풀 땐 배 앞으로 돌아 나옴. 허리로 바로 보내면 배를 뚫음
            if (k > .3f) e.Son(1, at + new Vector3(-.030f, .020f, -.004f), new Vector3(.90f, -.42f, .05f), new Vector3(.34f, .22f, .90f), .45f, .010f, new Vector3(-.75f, -.65f, -.2f));
            else if (pulT < .34f) e.Son(1, Vector3.Lerp(new Vector3(-.13f, .70f, .25f), new Vector3(-.245f, .640f, .150f), S(pulT / .26f)), new Vector3(.95f, -.25f, -.1f), new Vector3(.15f, .05f, 1), .3f, .008f, new Vector3(-.80f, -.55f, -.3f));
            else if (he > .30f || q.geot > .3f) e.Son(1, new Vector3(-.185f, .590f + .045f * he - hy * .35f * he, .135f), new Vector3(1, -.15f, .1f), new Vector3(.18f, .15f, 1), .85f, .008f, new Vector3(-.55f, -.75f, -.4f)); else e.Heori(1);
        }

        public override void Haru()
        {
            gaT = na.b.gal == Vector3.zero ? gaT + dt : 0; if (gaT > .5f && na.Far(ga) > .6f) { ga = na.P; foreach (var x in sok) { x.Value.jari = Jari(x.Key); x.Value.gil = 0; } }
            // 걸을 때는 평소 카메라, 서면 가까이
            geotT = j.geot.sqrMagnitude > .04f ? geotT + dt : Mathf.Min(0, geotT - dt); if (geotT > .30f && kam) { kam = false; j.KamKkeut(); } if (geotT < -.35f || T < .1f) { kam = true; geotT = Mathf.Max(geotT, -.5f); } if (geotT > .30f) geotT = .5f; else if (geotT > 0 && j.geot.sqrMagnitude <= .04f) geotT = 0;
            if (kam) { const float D = 1.88f; var c = na.P - j.CamR * .085f; var p = j.Teulan(c - j.CamF * D); p.y = floor + .92f; var l = c; l.y = floor + .800f; j.Kamera(p, l, 33.5f, 2.0f); }
            float h = j.Nopi(na.P + Vector3.up * .8f), ox = hx, k = aya > .15f ? .25f : 1; hy = Mathf.Clamp(hy * Mathf.Exp(-.7f * dt) + j.gan.y * h * k, -.085f, .085f); hx = Mathf.Clamp(hx * Mathf.Exp(-1.2f * dt) + j.gan.x * h * k * .8f, -.060f, .070f); vx = (hx - ox) / dt; float sr = 1 - Mathf.Clamp01(g.him * 6), t0 = T * 1.9f; heun = .007f * Mathf.Sin(t0) * sr; vx += .0133f * Mathf.Cos(t0) * sr; j.Geotda(1.4f, 14); na.bora = A + Vector3.up * .02f;
            if (aya > 0) { aya -= dt; if (aya <= 0) { na.Pyo(null); na.Eol(0); } } else if (g.tang > 0) na.Pyo("eo", .3f); else if (g.yeon > 5) { na.Pyo(null); na.Eol(2); } else { na.Eol(0); na.Pyo(g.jang > .5f ? "jip" : null, .3f); }
            gwiT = g.heung > .5f ? gwiT + dt : Mathf.Max(0, gwiT - dt * .6f); dT -= dt; if (utT > 0 && (utT -= dt) <= 0) foreach (var x in sok) if (x.Value.dan == 0 && !x.Value.gwi) x.Key.Eol(0); foreach (var x in sok) Ae_(x.Key, x.Value); j.last = $"딱딱이 아래 {g.arae}번 위 {g.wi}번 이어서 {best}번, 손에 맞음 {son}번, 꼬임 {eongN}번";
        }

        // ── 물건 ── 진짜 손바닥 자리에 고리를 끼우고, 거기서 공을 돌림
        public override void Late()
        {
            na.b.Sonba(0, out var c, out var z, out var n); var F = na.T.forward; var Rr = na.T.right; var hz = Vector3.ProjectOnPlane(z, Rr).normalized; var up = Vector3.Slerp(Vector3.up, -Vector3.ProjectOnPlane(n, Rr).normalized, .7f).normalized; var r = Quaternion.LookRotation(Vector3.Cross(Rr, up), up); A = c + n * .006f + z * .006f - up * .038f; sonjabi.SetPositionAndRotation(A, r);
            g.son = new Vector2(Vector3.Dot(c - A, Rr), Vector3.Dot(c - A, Vector3.up) + .012f); g.Step(hy, vx + Vector3.Dot(na.b.Vel, Rr) * .4f, dt); if (g.sonM > .25f && Time.time - ttakT > .08f) Sonmat(); if (g.ttak > 0) Ttak_(); if (g.eongkim) { eongN++; kkoT = 0; j.Snd("tagak", A, .5f, .8f); na.b.Kkuk(-.5f); var w = j.Malae(); j.Hae(w, 0, "딱딱이엉킴"); w?.Eol(2); utT = 1.6f; } best = Mathf.Max(best, g.yeon);
            kkoT = g.tang > 0 ? Mathf.Min(1, kkoT + dt / .13f) : Mathf.Max(0, kkoT - dt / .10f); for (int i = 0; i < 2; i++)
            {
                float s = i == 0 ? -1 : 1; var b = A + r * new Vector3(s * Ttakgong.A, .001f, 0); var p = A + Rr * g.p[i].x + Vector3.up * g.p[i].y; float tw = g.twist; var dir = Rr * Mathf.Sin(g.phi) - Vector3.up * Mathf.Cos(g.phi);
                if (kkoT > 0) { var yo = Rr * Mathf.Cos(g.phi) + Vector3.up * Mathf.Sin(g.phi); p = Vector3.Lerp(p, A + dir * .150f + (yo * Mathf.Cos(tw) + F * Mathf.Sin(tw)) * (s * Ttakgong.R), g.tang > 0 ? S(kkoT) : 0); }
                // 공은 줄 쪽으로 꼭지가 감. 줄이 느슨할 땐 덜 돎
                var hol = b; bool ggeok = kkoT <= 0 && Meom_(b, p, s, Rr, F, out hol); var to = ((ggeok ? hol : b) - p).normalized; if (kkoT > 0) to = Vector3.Slerp(to, -dir, .7f * S(kkoT)).normalized; float sl = 1 - Mathf.Clamp01((Ttakgong.L - (p - b).magnitude) / .05f); wiD[i] = Vector3.Slerp(wiD[i], to, Mathf.Max(Ex(9, dt), sl)).normalized; var u = wiD[i]; var fw = Vector3.Cross(Rr, u); if (Mathf.Abs(u.x * Rr.x + u.y * Rr.y + u.z * Rr.z) > .001f || true) fw = Vector3.ProjectOnPlane(kkoT > 0 ? Quaternion.AngleAxis(-tw * Mathf.Rad2Deg * S(kkoT), u) * F : F, u).normalized; gong[i].SetPositionAndRotation(p + u * .023f, Quaternion.LookRotation(fw, u)); Jul_(i, b, p + u * .0205f, ggeok, hol, dir, tw, s);
            }
        }
        // 위에서 만날 때 줄이 손을 뚫지 않게 손 옆으로 돌아가는 자리
        bool Meom_(Vector3 b, Vector3 p, float s, Vector3 Rr, Vector3 F, out Vector3 o)
        {
            var c = A + Rr * g.son.x + Vector3.up * g.son.y; var d = p - b; float t = Mathf.Clamp01(Vector3.Dot(c - b, d) / Mathf.Max(1e-6f, d.sqrMagnitude)); var q = b + d * t; var e = q - c; float r = g.hr + .001f; o = b; if (t <= .02f || e.magnitude >= r) return false; e = e.magnitude < .004f || Vector3.Dot(e, Rr) * s < 0 ? Rr * s : e.normalized; o = c + e * r; return true;
        }
        void Jul_(int i, Vector3 b, Vector3 q, bool ggeok, Vector3 mid, Vector3 dir, float tw, float s)
        {
            float slack = Mathf.Max(0, .1425f - (q - b).magnitude), sag = ggeok || kkoT > 0 ? 0 : Mathf.Min(.05f, Mathf.Sqrt(slack * .1425f) * .5f); var Rr = na.T.right; var F = na.T.forward; for (int k = 0; k < JN; k++)
            {
                float x = k / (JN - 1f); Vector3 p; if (ggeok) { p = x < .4f ? Vector3.Lerp(b, mid, x / .4f) : Vector3.Lerp(mid, q, (x - .4f) / .6f); } else p = Vector3.Lerp(b, q, x) + (Vector3.down * .8f + Rr * s * .6f) * (sag * 4 * x * (1 - x)); if (kkoT > 0) { float a = tw * x, w = Mathf.Lerp(.0030f, .0050f, x) + (x > .8f ? (x - .8f) * .05f : 0); var h = Vector3.Lerp(b, A + dir * .127f, x); h = A + dir * (.127f * x) + (Rr * Mathf.Cos(a) + F * Mathf.Sin(a)) * (s * w); p = Vector3.Lerp(p, Vector3.Lerp(h, q, S((x - .82f) / .18f)), S(kkoT)); } pt[k] = p;
            }
            jul[i].SetPositions(pt);
        }

        void Ttak_()
        {
            float v = Mathf.Clamp01(g.ttak / 5.5f); bool wi = g.ttakWi; j.Snd(so[Random.Range(0, 3)], A, (.16f + .34f * v) * (1 - .3f * Mathf.Clamp01(gwiT / 6)), (wi ? 1.13f : 1) * R(.98f, 1.02f)); if (g.arae > 2) haem = true; mok.v += (wi ? 24 : 40) * g.jang; foreach (var x in sok) if (!wi) x.Value.go.v += (26 + 50 * g.jang) * (x.Key.Beon == 3 ? .6f : 1);
            if (!wi) return; if (!wiHaen) { wiHaen = true; j.Hae(j.Malae(), 1, "딱딱이위"); utT = 2.2f; foreach (var x in sok) { x.Key.Eol(2); x.Key.b.Kkuk(1); } } if (g.yeon == 14 && !orae) { orae = true; j.Hae(j.Malae(), 0, "딱딱이오래"); } if (g.yeon > 6 && g.yeon % 2 == 0) foreach (var x in sok) if (x.Value.dan == 0 && !x.Value.gwi) x.Key.b.Kkuk(-.5f);
        }
        // 손등에 맞음
        void Sonmat()
        {
            ttakT = Time.time; float v = g.sonM; j.Snd("tok", A, .16f + .2f * Mathf.Clamp01(v / 2), 1.5f); if (v < .9f || Time.time - ayaS < 9 || aya > 0) return; ayaS = Time.time; son++; aya = 1.0f; g.Himppaegi(); j.Thud(.05f, .008f); j.Snd("tok", A, .6f, .85f); na.Pyo("aya", 1.0f); na.b.Kkuk(-1); var w = j.Malae(); j.Hae(w, 1, "딱딱이손맞음"); utT = 1.8f; foreach (var x in sok) x.Key.Eol(2);
        }

        // ── 애들 ── 소리에 맞춰 고개를 까딱
        void Bogi(Ae e) => e.Jit("딱딱이 구경", (q, dt) =>
        {
            var s = sok[e]; float w = q.Sec + e.seed, n = s.go.To(0, 3.8f, .36f, dt), x = Mathf.Sin(w * 1.3f); q.Eong(.018f * x, -.014f - Mathf.Max(0, n) * .0016f, 0); q.Deung(5 + n * .35f, 0, -1.5f * x); q.Gogae(n - 1, 0, 2 * Mathf.Sin(w * .9f)); q.Bal(0, .036f, 0, .02f, 0, 12); q.Bal(1, .036f, 0, -.02f, 0, 13); if (e.Beon == 0) { e.Heori(0); e.Heori(1); } else if (e.Beon == 1) q.Dwitjim(); else { q.Nwa(); q.Pal2(.14f, -1, .04f, .06f, -1, .22f); }
        }, .28f);
        // 시끄럽다고 귀를 막음
        void Gwi(Ae e) => e.Jit("딱딱이 귀막기", (q, dt) =>
        {
            float w = q.Sec; q.Eong(0, -.03f, -.02f); q.Deung(9, 0, 0); q.Gogae(6, 0, 7 * Mathf.Sin(w * 3.2f)); q.Bal(0, .03f, 0, .01f, 0, 10); q.Bal(1, .03f, 0, -.01f, 0, 10); var h = q.Turn(Jase.Head); for (int i = 0; i < 2; i++) { float s = Sd(i); e.SonW(i, q.Spot(Jase.Head, new Vector3(s * .132f, .078f, .004f)), h * new Vector3(-s, 0, -.05f), h * new Vector3(-s * .05f, .9f, -.42f), .05f, .004f, new Vector3(s * .95f, -.25f, .15f)); q.Pyeo(i); }
        }, .2f);
        // 자리가 내 건너편이면 카메라 앞을 안 가로지르고 다른 애들 바깥으로 돌아감. 오래 걸리면 있던 쪽에 섬
        Vector3 Gil(Ae e, Sok s)
        {
            var d = e.P - ga; var o = s.jari - ga; float x = Vector3.Dot(d, j.CamR), z = Vector3.Dot(d, j.CamF), tx = Vector3.Dot(o, j.CamR), tz = Vector3.Dot(o, j.CamF), a = x < 0 ? -1 : 1, b = tx < 0 ? -1 : 1; Vector3 Ga(float u, float w) => j.Teulan(ga + j.CamR * u + j.CamF * w);
            if ((s.gil += dt) > 5) { s.gil = 0; s.jari = Ga(a * Mathf.Max(Mathf.Abs(x), .95f), Mathf.Max(z, .25f)); return s.jari; } if (a != b && z < 1.45f) return z < .2f && Mathf.Abs(x) < .8f ? Ga(a * 1.15f, z + .1f) : Ga(a * 1.25f, 1.75f); if (tz < .8f && z > 1.2f && x * b < .95f) return Ga(b * 1.15f, 1.6f); return s.jari;
        }
        void Ae_(Ae e, Sok s)
        {
            s.t += dt; s.next -= dt; if (s.dan == 0)
            {
                e.bora = A; if (e.gada == null) { s.bi = false; e.Yaw(e.P + (na.P - e.P).normalized * .9f - j.CamF * .55f); if (e.Far(s.jari) > .35f && geotT <= 0) { e.v = 1.5f; e.gada = Gil(e, s); } else s.gil = 0; } else if (!s.bi) e.gada = e.Far(s.jari) > .35f ? Gil(e, s) : s.jari; if (geotT > 0 && !s.bi && e.gada != null && e.Far(na.P) < .9f) e.gada = null; if (e.Bikyeo(geotT > 0 ? .95f : .6f)) s.bi = true; if (T > 1.6f && s.next < 0 && e.Beon == 3 && s.next > -50) { s.next = -99; j.Hae(e, 0, "딱딱이봄"); }
                if (e.Beon == 2) { if (!s.gwi && gwiT > 3) { s.gwi = true; s.t = 0; Gwi(e); e.Pyo("him", 9); j.Hae(e, 0, "딱딱이시끄"); } else if (s.gwi && (gwiT < 1.5f && s.t > 1.2f)) { s.gwi = false; e.Pyo(null); e.Eol(0); Bogi(e); } }
                if (e.Beon == 0 && dT < 0 && g.jang > .5f && aya <= 0 && kam) { s.dan = 1; s.t = 0; e.v = 1.9f; e.meot = .05f; e.Eol(2); j.Hae(e, 0, "딱딱이달라"); }
                return;
            }
            // 덕배가 슬쩍 손을 넣음
            var ap = j.CamR * -1; var mok_ = A + (ap * .175f + Vector3.down * .045f); var geon = na.P + ap * .60f - j.CamF * .10f; geon.y = e.P.y; e.bora = A; if (s.dan < 3 && !kam) { Dora(e, s, 6); return; } switch (s.dan)
            {
                case 1: e.gada = e.Far(geon) > .07f ? geon : (Vector3?)null; e.Yaw(A); if (e.gada == null || s.t > 2.2f) { if (e.Far(geon) > .3f) { Dora(e, s, 5); return; } e.gada = null; s.dan = 2; s.t = 0; e.Pyo("heh", 3); Neoki(e); } return;
                case 2:
                    e.gada = null; e.Yaw(A); if (s.t > .28f) { int i = e.Far(A) > 0 ? Sone(e) : -1; if (i >= 0) { g.Teong(i, new Vector2(Vector3.Dot(-ap, na.T.right), .6f) * 1.6f); s.dan = 3; s.t = 0; j.Thud(.045f, .006f); j.Snd("tok", A, .6f, 1.0f); e.Pyo("aya", 1.1f); e.b.Millim(ap * 1.0f); e.b.Kkuk(-.8f); Teolgi(e); j.Hae(e, 1, "딱딱이덕배맞음"); utT = 1.8f; foreach (var x in sok) if (x.Key != e) x.Key.Eol(2); na.Eol(2); return; } } if (s.t > 2.6f) Dora(e, s, 6); return;
                case 3: e.gada = null; if (s.t > 1.15f) Dora(e, s, 22); return;
            }
        }
        void Dora(Ae e, Sok s, float swi) { dT = swi; s.dan = 0; s.t = 0; e.Pyo(null); e.Eol(0); e.v = 1.7f; e.meot = .10f; e.gada = s.jari; Bogi(e); }
        // 덕배 손끝에 닿은 공
        int Sone(Ae e) { e.b.Sonba(0, out var c, out var z, out _); e.b.Sonba(1, out var c1, out var z1, out _); for (int i = 0; i < 2; i++) { var q = gong[i].position - wiD[i] * .023f; if (((c + z * .045f) - q).magnitude < .055f) return i; } return -1; }
        void Neoki(Ae e) => e.Jit("딱딱이 손넣기", (q, dt) =>
        {
            float k = S(q.Sec / .3f), w = .008f * Mathf.Sin(q.Sec * 9); q.Eong(0, -.02f * k, .03f * k); q.Deung(15 * k, -10 * k, 0); q.Gogae(-6 * k, 0, 0); q.Bal(0, .04f, 0, .05f * k, 0, 12); q.Bal(1, .04f, 0, -.04f * k, 0, 14); var to = A - j.CamR * .170f + Vector3.down * (.030f + w); var from = e.L(.10f, .70f, .16f); var d = to - e.P; d.y = 0; d.Normalize(); e.SonW(0, Vector3.Lerp(from, to - d * .05f, k), Vector3.Slerp(Vector3.down, Vector3.Cross(Vector3.up, d), .2f), d, 0, .004f, new Vector3(.7f, -.7f, -.1f)); q.Pyeo(0); e.Heori(1);
        }, .2f);
        // 맞은 손을 털면서 감쌈
        void Teolgi(Ae e) => e.Jit("딱딱이 손털기", (q, dt) =>
        {
            float w = Mathf.Sin(q.Sec * 40) * (1 - S((q.Sec - .7f) / .3f)); q.Eong(0, -.03f, -.03f); q.Deung(16, 0, 0); q.Gogae(8, 0, 4 * w); q.Bal(0, .04f, 0, -.02f, 0, 12); q.Bal(1, .04f, 0, .03f, 0, 14); e.Son(0, new Vector3(.055f, .735f + .012f * w, .200f), new Vector3(-.2f, -.9f, .1f), new Vector3(-.45f + .15f * w, .15f + .35f * w, .85f), .1f, .004f, new Vector3(.75f, -.65f, -.1f)); q.Pyeo(0); e.Son(1, new Vector3(-.045f, .690f, .175f), new Vector3(.75f, .3f, .3f), new Vector3(.4f, .45f, .8f), .4f, .008f, new Vector3(-.75f, -.65f, -.1f));
        }, .08f);

        // 시험 손. 박자기처럼 까딱. 솜씨가 나쁘면 박자가 들쭉날쭉하고 자꾸 쉼
        float mp, mf = 2.7f, ma = .05f, mr; public override void Meori(float skill, ref Vector2 mv, ref Vector2 go)
        {
            if (T > 9 && T < 10.6f) go = new Vector2(.8f, .6f);      // 한 번은 걸으면서
            if (aya > 0 || g.tang > 0 || T < .5f) { mr = .3f; return; } if ((mr -= dt) > 0) return; float o = mp; mp += dt * mf; if ((int)mp != (int)o) { mf = Mathf.Lerp(2.0f, 2.75f, skill) * (1 + R(-1, 1) * Mathf.Lerp(.42f, .05f, skill)); ma = Mathf.Lerp(.030f, .058f, skill) * R(.85f, 1.15f); if (R(0, 1) > .86f + skill * .15f) mr = R(.4f, 1); }
            mv = new Vector2(R(-.02f, .02f) * dt, ma * (Mathf.Sin(mp * 6.2832f) - Mathf.Sin(o * 6.2832f)) / j.Nopi(na.P + Vector3.up * .8f));
        }
    }
}
